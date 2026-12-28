using System;
using UnityEngine;

namespace ReCivil {
    // Positions use double precision until the final conversion at the camera.
    // Each corridor has parallel outbound and return legs with tangent end turns.
    public sealed class Flyway : Form {
        const double Metres=Grid.Rad*Grid.R, Bend=310, Arc=Math.PI*Bend;
        readonly double lat,lon,cos,east,north,length,speed;
        public readonly int Count;
        public readonly double Circuit,Height;
        public double Period=>Circuit/speed;
        public struct Point {
            public double Lat,Lon,East,North;
        }
        Flyway(double fromLat,double fromLon,double toLat,double toLon,double height,double metresPerSecond)
            :base(null,Vector3.zero){
            lat=fromLat;lon=fromLon;Height=height;speed=metresPerSecond;
            cos=Math.Cos((lat+toLat)*.5*Grid.Rad);
            double x=(toLon-lon)*Metres*cos,y=(toLat-lat)*Metres;
            length=Math.Sqrt(x*x+y*y);
            east=x/length;north=y/length;
            Circuit=2*(length+Arc);
            Count=Math.Max(2,(int)Math.Round(Circuit/2450));
        }

        // Illustrative waterfowl corridors. No live wildlife tracking.
        public static readonly Flyway[] Routes={
            new Flyway(40.625,-74.060,40.928,-73.953,205,16), // Hudson estuary
            new Flyway(38.722,-77.062,38.972,-77.065,220,17), // Potomac
            new Flyway(37.447,-122.078,37.917,-122.414,170,15), // San Francisco Bay
            new Flyway(41.63,-87.51,42.11,-87.647,185,16), // Lake Michigan
            new Flyway(25.91,-97.16,26.32,-97.28,155,15), // Laguna Madre
            new Flyway(51.416,-.32,51.543,.131,388,16), // Thames
            new Flyway(48.798,2.216,48.916,2.477,390,17), // Paris basin
            new Flyway(52.268,4.788,52.497,5.08,215,15), // IJmeer
            new Flyway(39.797,116.324,40.12,116.478,315,17), // Beijing
            new Flyway(31.083,121.431,31.398,121.575,690,16), // Huangpu
            new Flyway(35.414,139.728,35.658,139.947,185,15), // Tokyo Bay
            new Flyway(22.416,113.856,22.604,114.023,280,17), // Pearl River delta
            new Flyway(-34.093,151.19,-33.774,151.308,310,16), // Sydney coast
            new Flyway(-34.10,18.431,-33.778,18.55,275,16) // Cape wetlands
        };
        public double Distance2(double latitude,double longitude,out double along){
            double x=(longitude-lon)*Metres*cos,y=(latitude-lat)*Metres;
            along=Math.Max(0,Math.Min(length,x*east+y*north));
            x-=east*along;y-=north*along;
            return x*x+y*y;
        }
        public double Station(double time,int flock){
            double d=((time%Period)*speed+flock*(Circuit/Count))%Circuit;
            return d<0?d+Circuit:d;
        }
        public Point Sample(double d){
            d%=Circuit;
            if(d<0)d+=Circuit;
            bool back=d>=length+Arc;
            if(back)d-=length+Arc;
            double x=d,y=-Bend,dx=1,dy=0;
            if(d>length){
                double angle=(d-length)/Bend;
                dx=Math.Cos(angle);dy=Math.Sin(angle);
                x=length+Bend*dy;y=-Bend*dx;
            }
            if(back){x=length-x;y=-y;dx=-dx;dy=-dy;}
            return new Point{
                Lat=lat+(x*north+y*east)/Metres,Lon=lon+(x*east-y*north)/(Metres*cos),
                East=dx*east-dy*north,North=dx*north+dy*east
            };
        }

        public const int Body=0,Arm=1,Hand=2,Silhouette=3;
        const int Brown=0x665c52,Ink=0x26242a,Cream=0xe3dbca;
        Flyway(Batch batch):base(batch,Vector3.zero){}
        public static Batch Model(int id){
            var model=new Flyway(new Batch());
            model.Build(id);
            return model.m;
        }
        void Build(int id){
            if(id==Body){
                Ball(0,0,0,.122f,.123f,Brown,0,6,2.45f);
                Ball(0,-.036f,.052f,.107f,.102f,Cream,0,4,2.13f);
                Beam(V(0,.004f,.168f),V(0,.072f,.375f),.063f,Ink);
                Beam(V(0,.072f,.375f),V(0,.078f,.583f),.041f,Ink);
                Ball(0,.085f,.602f,.062f,.065f,Ink,0,4,1.24f);
                for(int side=-1;side<=1;side+=2){
                    Ball(side*.05f,.068f,.592f,.014f,.026f,Cream,0,4,2.71f);
                    Ball(side*.058f,.104f,.619f,.008f,.008f,0x171615,0,4);
                    Beam(V(side*.047f,-.055f,-.16f),V(side*.053f,-.071f,-.39f),.013f,Ink);
                }
                Beam(V(0,.085f,.644f),V(0,.07f,.734f),.026f,0x342e2b);
                for(int k=-3;k<=3;k++)
                    Quad(V(0,0,-.194f),V(.035f*k,.022f,-.414f),V(.035f*k+.04f,.022f,-.405f),V(.035f,.006f,-.195f),k%2==0?Ink:Cream);
            }else if(id==Arm){
                Quad(V(0,0,.15f),V(.445f,.01f,.19f),V(.445f,0,.037f),V(0,0,-.056f),Brown);
                for(int i=0;i<9;i++){
                    float x=i*.049f;
                    Quad(V(x,0,-.053f+x*.2f),V(x+.056f,0,-.053f+(x+.056f)*.2f),
                        V(x+.091f,-.02f,-.164f),V(x+.027f,-.018f,-.16f),i%2==0?0x524941:Brown);
                }
            }else if(id==Hand){
                Quad(V(0,.01f,.19f),V(.256f,0,.131f),V(.327f,-.012f,-.064f),V(0,0,-.156f),0x514b46);
                for(int i=0;i<8;i++){
                    float f=i/7f;
                    Vector3 root=V(.032f+.167f*f,0,-.132f+.262f*f);
                    Vector3 tip=V(.139f+.375f*f,-.029f,-.255f+.267f*f);
                    Quad(root,root+V(.025f,0,.055f),tip+V(.016f,0,.025f),tip,i%2==0?Ink:0x342f2d);
                }
            }else{
                Quad(V(-.085f,0,-.39f),V(-.035f,0,.69f),V(.035f,0,.69f),V(.085f,0,-.39f),Ink);
                m.Tri(V(0,.11f,0),V(0,-.1f,0),V(0,.07f,.67f),Brown);
                for(int s=-1;s<=1;s+=2)
                    Quad(V(0,0,.14f),V(.99f*s,.113f,.016f),V(.77f*s,.086f,-.233f),V(0,0,-.157f),Brown);
            }
        }
        public static Vector3 Slot(int index,float t){
            int rank=(index+1)/2;
            float phase=t*.74f+index*1.7f;
            return new Vector3(rank*((index&1)==0?2.34f:-2.34f)+.22f*Mathf.Sin(phase),
                .36f*Mathf.Cos(phase),-rank*2.07f+.47f*Mathf.Sin(phase+.7f));
        }
        public static void Check(){
            foreach(var route in Routes){
                double step=route.Circuit/route.Count;
                if(step<2000 || step>3000 || route.length<10000)throw new Exception("Flyway spacing");
                foreach(double d in new[]{0,route.length,route.Circuit*.5,route.Circuit-Arc}){
                    var p=route.Sample(d-.05);var q=route.Sample(d+.05);
                    double x=(q.Lon-p.Lon)*Metres*route.cos,y=(q.Lat-p.Lat)*Metres;
                    if(Math.Abs(x-.1*q.East)+Math.Abs(y-.1*q.North)>.001)throw new Exception("Flyway tangent");
                }
                for(int i=0;i<route.Count;i++){
                    var p=route.Sample(route.Station(12345.67,i));
                    var q=route.Sample(route.Station(12345.67+route.Period,i));
                    if(!(Math.Abs(p.Lat-q.Lat)+Math.Abs(p.Lon-q.Lon)<1e-8 &&
                         route.Distance2(p.Lat,p.Lon,out _)<311*311))throw new Exception("Flyway wrap");
                }
            }
            for(int i=0;i<13;i++)for(int j=0;j<i;j++)for(int k=0;k<32;k++)
                if((Slot(i,k)-Slot(j,k)).sqrMagnitude<4)throw new Exception("Wing clearance");
            for(int i=0;i<=Silhouette;i++){
                var b=Model(i);
                if(b.Triangles<1 || b.Triangles>1200)throw new Exception("Goose triangle budget");
                foreach(var v in b.V)if(!(v.sqrMagnitude<1.25f))throw new Exception("Goose bounds");
            }
        }
    }
}
