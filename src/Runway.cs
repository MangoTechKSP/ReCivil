using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ReCivil {
    // Coordinates and distances stay in doubles until conversion to runway-local metres.
    internal sealed class Runway {
        public string Code,Name,Low,High;
        public double A,B,C,D,Lat,Lon,Length,Heading;
        public float Width;
        public bool Lit,Primary;
        const double Rad=Math.PI/180;
        internal static double Delta(double lon)=>(lon+540)%360-180;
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
                if(f.Length!=14)throw new InvalidDataException("Invalid airport row");
                var r=new Runway{Code=f[0],Name=f[1],Low=f[6],High=f[9],A=Number(f[7]),B=Number(f[8]),
                    C=Number(f[10]),D=Number(f[11]),Width=(float)Number(f[12]),Lit=f[13]=="1",Primary=ids.Add(f[0])};
                r.Lat=(r.A+r.C)*.5;
                r.Lon=Delta(r.B+Delta(r.D-r.B)*.5);
                r.Length=Coordinates.Distance(r.A,r.B,r.C,r.D,6371010);
                r.Heading=(Math.Atan2(Delta(r.D-r.B)*Math.Cos(r.Lat*Rad),r.C-r.A)/Rad+360)%360;
                if(Math.Max(Math.Abs(r.A),Math.Abs(r.C))>=90 || Math.Max(Math.Abs(r.B),Math.Abs(r.D))>180 ||
                    r.Length<100 || r.Length>10000 || !(r.Width>0 && r.Width<=500))throw new InvalidDataException("Invalid runway "+r.Code);
                rows.Add(r);
            }
            return rows;
        }
        public void At(double fraction,out double lat,out double lon){
            lat=A+(C-A)*fraction;lon=Delta(B+Delta(D-B)*fraction);
        }
        public double Range2(double lat,double lon){
            double y=(lat-Lat)*111195,x=Delta(lon-Lon)*111195*Math.Cos(Lat*Rad);
            return x*x+y*y;
        }
    }
}
