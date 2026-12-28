using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ReCivil {
    // Coordinates and distances stay in doubles until conversion to runway-local metres.
    internal sealed class Runway {
        public string Code,Name,Low,High,Iata="",Municipality="";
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
                var r=new Runway{Code=f[0],Name=f[1],Low=f[6],High=f[9],A=Number(f[7]),B=Number(f[8]),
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
        public const double ApronOffset=137;
        public double ApronSpawn(int side,out double lat,out double lon){
            if(!Primary || (side!=1 && side!=-1))throw new ArgumentException("No terminal on this side");
            double heading=Heading*Rad;
            lat=Lat-side*ApronOffset*Math.Sin(heading)/111195;
            lon=Delta(Lon+side*ApronOffset*Math.Cos(heading)/(111195*Math.Cos(Lat*Rad)));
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
        // The collider is a single plane tangent at the runway midpoint. Its
        // radial altitude increases toward both thresholds and the apron.
        public double DeckAltitude(double radius,double datum,double lat,double lon){
            double angle=Coordinates.Distance(Lat,Lon,lat,lon,1);
            return (radius+datum)/Math.Cos(angle)-radius;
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
