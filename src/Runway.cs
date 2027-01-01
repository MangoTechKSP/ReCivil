using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ReCivil {
    // Coordinates and distances stay in doubles until conversion to runway-local metres.
    internal sealed class Runway {
        public string Code,Name,Low,High,Iata="",Municipality="",Country="";
        public int SearchRank(string query){
            const StringComparison cmp=StringComparison.OrdinalIgnoreCase;
            if(string.Equals(Code,query,cmp) || string.Equals(Iata,query,cmp))return 0;
            return Code.IndexOf(query,cmp)>=0 || Iata.IndexOf(query,cmp)>=0 ||
                Name.IndexOf(query,cmp)>=0 || Municipality.IndexOf(query,cmp)>=0 ? 1 : -1;
        }
        public double A,B,C,D,Lat,Lon,Length,Heading;
        public float Width,LowOffset,HighOffset;
        public bool Concrete;
        public bool Lit,Primary;
        const double Rad=Math.PI/180;
        internal static double Delta(double lon)=>lon-360*Math.Floor((lon+180)/360);
        static double Number(string field){
            double v=double.Parse(field,NumberStyles.Float,CultureInfo.InvariantCulture);
            if(double.IsNaN(v)||double.IsInfinity(v))throw new InvalidDataException("Invalid runway coordinate");
            return v;
        }
        internal static List<Runway> Read(string file){
            var rows=new List<Runway>();
            var ids=new HashSet<string>();
            foreach(string line in File.ReadLines(file)){
                if(string.IsNullOrWhiteSpace(line))continue;
                var f=line.Split('\t');
                if(f.Length!=14 && f.Length!=16 && f.Length!=19)throw new InvalidDataException("Invalid airport row");
                var r=new Runway{Code=f[0],Name=f[1],Country=f[2],Low=f[6],High=f[9],A=Number(f[7]),B=Number(f[8]),
                    C=Number(f[10]),D=Number(f[11]),Width=(float)Number(f[12]),Lit=f[13]=="1",Primary=ids.Add(f[0])};
                if(f.Length>=16){
                    r.Iata=f[14]=="-"?"":f[14];
                    r.Municipality=f[15]=="-"?"":f[15];
                }
                r.Lat=(r.A+r.C)*.5;
                r.Lon=Delta(r.B+Delta(r.D-r.B)*.5);
                r.Length=Coordinates.Distance(r.A,r.B,r.C,r.D,6371010);
                r.Heading=(Math.Atan2(Delta(r.D-r.B)*Math.Cos(r.Lat*Rad),r.C-r.A)/Rad+360)%360;
                if(Math.Max(Math.Abs(r.A),Math.Abs(r.C))>=90 || Math.Max(Math.Abs(r.B),Math.Abs(r.D))>180 ||
                    r.Length<100 || r.Length>10000 || !(r.Width>0 && r.Width<=500))throw new InvalidDataException("Invalid runway "+r.Code);
                if(f.Length==19){
                    r.LowOffset=(float)Number(f[16]);r.HighOffset=(float)Number(f[17]);
                    r.Concrete=f[18]=="CON";
                    if((!r.Concrete && f[18]!="PAV") || Math.Min(r.LowOffset,r.HighOffset)<0 ||
                        Math.Max(r.LowOffset,r.HighOffset)>=r.Length/2 || r.Length-r.LowOffset-r.HighOffset<400)
                        throw new InvalidDataException("Invalid landing thresholds "+r.Code);
                }
                rows.Add(r);
            }
            return rows;
        }
        // The visual mesh places a parallel taxiway and two exits on the
        // selected side. These rectangles stay in the mesh's local frame.
        public const string ApronChoice="apron";
        public static bool Eligible(string choice,bool taxi)=>choice!=ApronChoice || taxi;
        // ApronChecks verifies these primary origins against the retained
        // terminal walls offline. Keep the terminal, taxi deck and runway ends.
        internal bool ApronObstructed=>Code=="KHHR" || Code=="MYCA" || Code=="PHHN" ||
            Code=="RJKI" || Code=="RPUY" || Code=="VTCH";
        // Metres along the painted apron, in the terminal-side frame.
        // Keep the route to the parallel taxiway clear of surveyed bridges.
        internal int ApronAlong {
            get {
                switch(Code){
                    case "EGJJ":return 44;
                    case "FASS":return -52;
                    case "KCRQ":return -60;
                    case "KMGW":return 28;
                    case "NTMN":return -24;
                    case "NTTM":return -56;
                    case "NTTP":return -24;
                    case "NZAP":return 28;
                    case "RPUH":return 16;
                    case "RPVA":return -24;
                    case "SKBS":return 48;
                    case "SKMD":return 40;
                    case "SPJJ":return -36;
                    case "TJIG":return -36;
                    case "VEGT":return 104;
                    case "WASK":return -48;
                    case "WIOK":return -60;
                    default:return 0;
                }
            }
        }
        // Conservative whole-metre bounds from the planar terminal survey.
        // Only meaningful with a surveyed terminal and a published side.
        internal int ApronSurveyRadius {
            get {
                switch(Code){
                    case "WIOK":return 33;
                    case "VEGT":return 43;
                    case "NTTM":return 45;
                    case "SBNF":return 50;
                    default:return 55;
                }
            }
        }
        public const double ApronOffset=137;
        public double ApronSpawn(int side,out double lat,out double lon){
            if(!Primary || (side!=1 && side!=-1))throw new ArgumentException("No terminal on this side");
            double heading=Heading*Rad;
            if(Code=="KTTS"){
                const double x=-358,z=2166;
                lat=Lat+(z*Math.Cos(heading)-x*Math.Sin(heading))/111195;
                lon=Delta(Lon+(z*Math.Sin(heading)+x*Math.Cos(heading))/(111195*Math.Cos(Lat*Rad)));
                return (Heading+90)%360;
            }
            double along=ApronAlong;
            lat=Lat+side*(along*Math.Cos(heading)-ApronOffset*Math.Sin(heading))/111195;
            lon=Delta(Lon+side*(along*Math.Sin(heading)+ApronOffset*Math.Cos(heading))/(111195*Math.Cos(Lat*Rad)));
            return (Heading-side*90+360)%360;
        }
        public void TaxiRectangle(int part,out double x,out double z,out double width,out double length){
            switch(part){
                case 0:x=105;z=0;width=24;length=Length-80;return;
                case 1:case 2:
                    x=(Width*.5+93)*.5;z=(part==1?-1:1)*(Length*.5-53);
                    width=93-Width*.5;length=26;return;
                // Stop one metre short of the terminal wall at x=236.
                case 3:x=176;z=0;width=118;length=(Length>=3000?8:Length>=1900?6:4)*44+32;return;
                default:throw new ArgumentOutOfRangeException("part");
            }
        }
        public string Choice(bool reverse)=>Low+"/"+High+"/"+(reverse?High:Low);
        public bool IsChoice(string choice,out bool reverse){
            reverse=choice==Choice(true);
            return reverse || choice==Choice(false);
        }
        public double Bearing(bool reverse)=>(Heading+(reverse?180:0))%360;
        public void Spawn(bool reverse,out double lat,out double lon){
            // Keep wheels beyond the landing bar and clear of the opposite threshold.
            double usable=Length-LowOffset-HighOffset;
            double inset=((reverse?HighOffset:LowOffset)+Math.Min(usable*.25,105))/Length;
            At(reverse?1-inset:inset,out lat,out lon);
        }
        public void At(double fraction,out double lat,out double lon){
            lat=A+(C-A)*fraction;lon=Delta(B+Delta(D-B)*fraction);
        }
        // Project onto the same plane as the local mesh and wheel collider.
        // Include the true along-track component at off-centre spawn points.
        public struct Profile {
            public double Height,Slope;
            public Profile(double height,double slope=0){Height=height;Slope=slope;}
        }
        internal const double Clearance=.24;
        internal static bool ValidTerrain(double height)=>height>=-12000 && height<20000;
        public Profile Fit(double radius,double[] terrain,double publishedRise=0){
            if(terrain==null || terrain.Length<2 || !(radius>0))throw new ArgumentException("Runway samples");
            int last=terrain.Length-1;
            for(int i=0;i<=last;i++)
                if(!ValidTerrain(terrain[i]))throw new InvalidDataException("Terrain unavailable at "+Code);
            // Do not impose a grade on a flattened airport or follow an
            // inverted heightfield. The surveyed rise also caps endpoint noise.
            double rise=Math.Max(0,terrain[last])-Math.Max(0,terrain[0]);
            bool seattle=Code=="KSEA" && rise*publishedRise>0;
            if(Code!="KVBG" && !seattle){
                double flat=0;
                for(int i=0;i<=last;i++)flat=Math.Max(flat,terrain[i]);
                return new Profile(flat+Clearance);
            }
            // Vandenberg rises by about 40 metres. Fit to the installed
            // terrain, preserving the sign of the climb in either orientation.
            if(seattle && Math.Abs(rise)>Math.Abs(publishedRise))rise=publishedRise;
            double slope=rise/Length;
            slope=Math.Max(-.02,Math.Min(.02,slope));
            double height=0;
            for(int i=0;i<=last;i++){
                At((double)i/last,out double lat,out double lon);
                double h=(radius+Math.Max(0,terrain[i]))*Projection(lat,lon,slope)-radius;
                height=Math.Max(height,h);
            }
            return new Profile(height+Clearance,slope);
        }
        // Invert the same pitched tangent frame used by Strip.Rebase. The
        // along and across distances are local metres before terminal reversal.
        internal void DeckPoint(double radius,Profile plane,double x,double z,out double lat,out double lon){
            double along=z/Math.Sqrt(1+plane.Slope*plane.Slope);
            double h=Heading*Rad,phi=Lat*Rad,r=radius+plane.Height+along*plane.Slope;
            double e=along*Math.Sin(h)+x*Math.Cos(h),n=along*Math.Cos(h)-x*Math.Sin(h);
            double a=r*Math.Cos(phi)-n*Math.Sin(phi),b=r*Math.Sin(phi)+n*Math.Cos(phi);
            lat=Math.Atan2(b,Math.Sqrt(a*a+e*e))/Rad;
            lon=Delta(Lon+Math.Atan2(e,a)/Rad);
        }
        internal void ClearTerrain(double radius,ref Profile plane,double lat,double lon,double terrain){
            if(!ValidTerrain(terrain))return;
            double height=(radius+Math.Max(0,terrain))*Projection(lat,lon,plane.Slope)-radius;
            plane.Height=Math.Max(plane.Height,height+Clearance);
        }
        double Projection(double lat,double lon,double slope){
            double d=Delta(lon-Lon)*Rad,phi=lat*Rad,refLat=Lat*Rad,h=Heading*Rad;
            double east=Math.Cos(phi)*Math.Sin(d);
            double north=Math.Cos(refLat)*Math.Sin(phi)-Math.Sin(refLat)*Math.Cos(phi)*Math.Cos(d);
            double normal=Math.Cos(Coordinates.Distance(Lat,Lon,lat,lon,1));
            return normal-slope*(north*Math.Cos(h)+east*Math.Sin(h));
        }
        public double DeckAltitude(double radius,double datum,double lat,double lon){
            return DeckAltitude(radius,new Profile(datum),lat,lon);
        }
        public double DeckAltitude(double radius,Profile datum,double lat,double lon){
            return (radius+datum.Height)/Projection(lat,lon,datum.Slope)-radius;
        }
        public double Range2(double lat,double lon){
            double y=(lat-Lat)*111195,x=Delta(lon-Lon)*111195*Math.Cos(Lat*Rad);
            return x*x+y*y;
        }
    }

    // One-degree buckets keep flight scans local even in dense aviation regions.
    internal sealed class RunwayIndex {
        readonly Dictionary<int,List<Runway>> buckets=new Dictionary<int,List<Runway>>();
        static int Cell(int lat,int lon)=>(lat+90)*360+(lon%360+360)%360;
        public RunwayIndex(List<Runway> rows){
            foreach(var row in rows){
                int id=Cell((int)Math.Floor(row.Lat),(int)Math.Floor(row.Lon));
                if(!buckets.TryGetValue(id,out var cell))buckets.Add(id,cell=new List<Runway>());
                cell.Add(row);
            }
        }
        public void Query(double lat,double lon,double metres,List<Runway> result){
            result.Clear();
            double dy=metres/111195,dx=Math.Min(179,dy/Math.Max(.0001,Math.Cos(lat*Math.PI/180)));
            lon=Runway.Delta(lon);
            for(int y=(int)Math.Floor(lat-dy);y<=Math.Floor(lat+dy);y++)
                for(int x=(int)Math.Floor(lon-dx);x<=Math.Floor(lon+dx);x++){
                    if(!buckets.TryGetValue(Cell(y,x),out var cell))continue;
                    foreach(var row in cell)if(row.Range2(lat,lon)<=metres*metres)result.Add(row);
                }
        }
    }
}
