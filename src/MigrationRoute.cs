using System;

namespace ReCivil {
    // A seasonal population front carries many small groups, each with a
    // permanent route, row and lane. Only the neighbourhood of a loaded
    // observer is evaluated. No off-screen animal needs a transform or a tick.
    internal sealed class MigrationRoute {
        internal const double Days=365.2422, Day=86400, Degree=111195.101177;
        internal const double Pitch=315, Lateral=276;
        internal enum Herd { Caribou, Zebra, Pronghorn }
        internal readonly string Id,Name;
        internal readonly Herd Species;
        readonly double departure,arrival,returnStart,returnEnd;
        readonly double[] path;
        internal readonly int Rows,Lanes;
        internal readonly double Reach;
        readonly double sense;

        // Illustrative paths through the wider seasonal ranges. The survey
        // literature describes populations, not the position of any one herd.
        internal static readonly MigrationRoute[] All={
            new MigrationRoute("WesternArctic","Western Arctic caribou",Herd.Caribou,
                89,154,228,325,110,51,
                65.34,-160.19, 66.48,-159.84, 67.11,-159.22, 68.05,-158.68, 68.83,-158.24, 69.55,-157.55),
            new MigrationRoute("ChobeNxai","Chobe to Nxai Pan zebras",Herd.Zebra,
                337,366,418,479,46,18,
                -17.94,24.62, -18.26,24.49, -18.93,24.28, -19.63,24.41, -20.17,24.76),
            new MigrationRoute("Sublette","Sublette pronghorn",Herd.Pronghorn,
                91,144,272,313,34,9,
                42.13,-109.67, 42.71,-109.86, 43.22,-110.03, 43.54,-110.31, 43.78,-110.59)
        };
        MigrationRoute(string id,string name,Herd species,double start,double arrive,double back,double finish,
                       int rows,int lanes,params double[] waypoints){
            Id=id;Name=name;Species=species;
            departure=start;arrival=arrive;returnStart=back;returnEnd=finish;
            path=waypoints;Rows=rows;Lanes=lanes;
            sense=Math.Sign(path[path.Length-2]-path[0]);
            Reach=Station(path[path.Length-2]);
        }
        internal static bool Covers(double lat,double lon,double width){
            foreach(var route in All){
                double s=route.Station(lat),margin=route.Rows*Pitch+2000+width*.5;
                if(s< -margin || s>route.Reach+margin)continue;
                // The lane offset is measured from this latitude along the
                // path. Allow for a diagonal route inside the tile as well.
                double offset=Math.Abs(lon-route.Longitude(s))*Degree*Math.Cos(lat*Math.PI/180);
                if(offset<route.Lanes*Lateral+2000+width)return true;
            }
            return false;
        }
        internal double Station(double latitude)=>(latitude-path[0])*Degree*sense;
        internal double Latitude(double station)=>path[0]+station*sense/Degree;
        internal double Longitude(double station){
            double t=Math.Max(0,Math.Min(Reach,station));
            for(int i=2;i<path.Length;i+=2){
                double to=Station(path[i]);
                if(t>to)continue;
                double from=Station(path[i-2]);
                return path[i-1]+(path[i+1]-path[i-1])*(t-from)/(to-from);
            }
            return path[path.Length-1];
        }
        static double LocalDay(double ut){
            double d=ut/Day%Days;
            return d<0?d+Days:d;
        }
        // Twelve-hour walking and resting cycles. A smooth sinusoidal speed
        // profile avoids abrupt starts and preserves the daily distance.
        static double Progress(double days,double duration){
            const double tau=2*Math.PI;
            double cycles=days*2;
            double f=cycles-Math.Floor(cycles);
            double step=Math.Min(1,f/.68);
            double travel=.5*(Math.Floor(cycles)+step-Math.Sin(tau*step)/tau);
            return Math.Max(0,Math.Min(1,travel/duration));
        }
        internal double Front(double ut,out int direction){
            double d=LocalDay(ut);
            if(d<departure)d+=Days;
            if(d<arrival){
                direction=1;
                return Reach*Progress(d-departure,arrival-departure);
            }
            if(d<returnStart){direction=0;return Reach;}
            if(d<returnEnd){
                direction=-1;
                return Reach*(1-Progress(d-returnStart,returnEnd-returnStart));
            }
            direction=0;return 0;
        }
        internal bool Near(double lat,double lon,double front,out int row,out int lane){
            row=lane=0;
            double station=Station(lat);
            double delta=station-front;
            if(Math.Abs(delta)>Rows*Pitch+1200)return false;
            double across=(lon-Longitude(station))*Degree*Math.Cos(lat*Math.PI/180);
            if(Math.Abs(across)>Lanes*Lateral+1600)return false;
            row=(int)Math.Round(delta/Pitch);
            lane=(int)Math.Round(across/Lateral);
            return true;
        }
        internal double XScale(double station)=>Degree*Math.Cos(Latitude(station)*Math.PI/180);
        internal struct Group {
            internal int Key,Count;
            internal double Lat,Lon,North,East,Station,Scale;
        }
        internal Group At(double front,int row,int lane){
            // Stable IDs across tile boundaries, north/south turns and years.
            int key=(((int)Species+1)*256+row+128)*128+lane+64;
            uint h=unchecked((uint)key*2654435761u);
            h^=h>>16;h=unchecked(h*2246822519u);h^=h>>13;
            double north=front+Pitch*row+((h&255)-127.5)*.78;
            double east=Lateral*lane+(((h>>8)&255)-127.5)*.58;
            double scale=XScale(north);
            return new Group{
                Key=key,Count=4+(int)((h>>16)%4),
                Station=north,Scale=scale,
                Lat=Latitude(north),Lon=Longitude(north)+east/scale,
                North=sense,East=(Longitude(north+2)-Longitude(north-2))*.25*scale
            };
        }
        internal static long MemberKey(int group,int member)=>-1L-(group*8L+member);
    }
}
