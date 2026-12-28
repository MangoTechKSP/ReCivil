using System;
using UnityEngine;

namespace ReCivil {
    public static partial class Geology {
        public const double Year=365.2422*86400;
        public struct Eruption {
            public Site Vent;
            public double Start,Duration;
            public float Height,Speed;
            public Vector3 Wind;
            public double End=>Start+Duration;
        }
        static uint Hash(int seed){
            unchecked{
                uint x=(uint)seed+0x9e3779b9U;
                x=(x^(x>>16))*0x7feb352dU;
                x=(x^(x>>15))*0x846ca68bU;
                return x^(x>>16);
            }
        }
        static float U(int seed)=>(Hash(seed)>>8)*(1f/16777216);
        public static int Count(int year)=>13+(int)(Hash(year)%6);
        public static Eruption Event(int year,int slot){
            int seed=unchecked(year*1063+slot*13);
            double interval=Year/Count(year);
            float angle=6.283185f*U(seed+1);
            return new Eruption{
                Vent=Vents[Hash(seed+2)%Vents.Length],
                Start=year*Year+interval*(slot+.04+.68*U(seed+3)),
                Duration=86400*(1.2+3.8*U(seed+4)),Height=1100+3100*U(seed+5),Speed=6+9*U(seed+6),
                Wind=new Vector3(Mathf.Cos(angle),0,Sin(angle))
            };
        }
        public static Eruption CurrentOrNext(double ut){
            int year=(int)Math.Floor(ut/Year);
            for(int i=0;i<Count(year);i++){
                var e=Event(year,i);
                if(ut<e.End)return e;
            }
            return Event(year+1,0);
        }
        public static float Pressure(double ut){
            int cycle=(int)Math.Floor(ut/5400);
            double t=ut-cycle*5400-300-1300*U(cycle);
            float dur=94+198*U(cycle+43);
            return Sat((float)Math.Min(t/14,(dur-t)/25))*(31+22*U(cycle+73));
        }
        static void Deposit(Batch b,Eruption e,bool lite,Func<float,float,float> terrain){
            int n=lite?24:56;
            var side=new Vector3(-e.Wind.z,0,e.Wind.x);
            Vector3[] prev=new Vector3[n+1],row=new Vector3[n+1];
            for(int j=0;j<=n;j++){
                float t=j/(float)n;
                float width=125+475*t;
                for(int i=0;i<=n;i++){
                    float z=2*i/(float)n-1;
                    Vector3 p=e.Wind*(2160*t-120)+side*(z*width+width*.12f*Sin(t*10));
                    p.y=terrain(p.x,p.z)+.49f;row[i]=p;
                    if(i>0 && j>0)b.Face(prev[i-1],prev[i],row[i],row[i-1],0x726b67,8,1f/n,2f/n,z-2f/n,t-1f/n);
                }
                var a=prev;prev=row;row=a;
            }
        }
        public struct Puff {
            public Vector3 Center;
            public float Size,Opacity;
            public int Style,Color;
        }
        public static int Budget(int kind,bool far)=>kind==4?(far?168:448):(kind==2 || kind==3)?(far?40:112):0;
        // Analytic trajectories depend on emission time. Rewinding, fast-forwarding
        // and entering the local scenery volume all reconstruct the same cloud.
        public static Puff Particle(int kind,Eruption e,double ut,int i){
            int id=17*i;
            float a=U(id),b=U(id+1),c=U(id+2),phi=6.283185f*c;
            var p=new Puff{Style=5,Color=0xe2edef};
            var radial=new Vector3(Mathf.Cos(phi),0,Sin(phi));
            if(kind<4){
                bool jet=kind==3 && i%3!=0;
                float period=jet?6:19;
                float f=(float)((ut/period+a)-Math.Floor(ut/period+a));
                float pressure=jet?Pressure(ut-f*period):0;
                float y=jet?pressure*4*f*(1-f):f*(9+10*c);
                p.Center=radial*(kind==2?Mathf.Sqrt(b)*29:1+f*(jet?4:8))+
                    new Vector3(f*f*(jet?3:14),y+(kind==3?2.54f:.7f),Sin(f*4+phi)*f*3);
                p.Size=jet?.91f+3.2f*f:2+5*f;
                p.Opacity=(jet?.84f*Sat(pressure/8):.26f)*Sat((1-f)*4);
                return p;
            }
            bool jetCore=i<26,bomb=!jetCore && i%13==0,fall=!jetCore && !bomb && i%3==0;
            float life=jetCore?15:bomb?9:fall?330+350*b:350+120*b;
            double phase=ut/life+(jetCore?i/26.0:a);
            float age=(float)(phase-Math.Floor(phase))*life;
            float elapsed=(float)(ut-e.Start)-age;
            float pulse=.82f+.16f*Sin(elapsed*.028f)+.06f*Sin(elapsed*.113f);
            float strength=Sat(elapsed/100)*Sat(((float)e.Duration-elapsed-720)/420);
            float fage=age/life;
            if(bomb){
                p.Center=age*radial*(8+17*b)+Vector3.up*(4+44*age-4.905f*age*age);
                p.Size=2+5*(1-fage);p.Style=6;p.Color=0xff741d;
                p.Opacity=strength*(1-fage);return p;
            }
            float rise=Sat(age/106);
            float high=e.Height*pulse*strength*(2-rise)*rise;
            float drift=age*e.Speed*(.23f+.77f*rise);
            float width=24+.105f*high+.16f*Math.Max(0,drift-880);
            float y0=high*(.88f+.16f*c);
            if(fall)y0-=Sat((age-106)/(life-106))*(y0+380);
            p.Center=e.Wind*drift+radial*width*(b+.18f*Sin(age*.054f+phi))+
                Vector3.up*(y0+width*.15f*Sin(age*.084f+phi));
            p.Size=width*(jetCore?1.34f:fall?.15f+.29f*b:.73f+.72f*b);
            p.Opacity=strength*Sat((1-fage)*4)*(fall?.33f:.8f);
            p.Color=Mix(0x433b36,0xacaaa4,rise*.49f+b*.35f);p.Style=fall?7:4;
            return p;
        }
        // Torus in the moving wind frame. Parcels wrap only at the invisible
        // edge of a 36 m neighbourhood, remaining world-stable as the camera moves.
        public static Puff Flake(Eruption e,double ut,Vector3 eye,int i){
            double speed=.68+U(7*i+9)*2.2;
            double dx=ut*e.Wind.x*e.Speed*.42+36*U(i*7)-eye.x;
            double dy=-ut*speed+36*U(i*7+1)-eye.y;
            double dz=ut*e.Wind.z*e.Speed*.42+36*U(i*7+2)-eye.z;
            var delta=new Vector3((float)(dx-36*Math.Round(dx/36)),(float)(dy-36*Math.Round(dy/36)),(float)(dz-36*Math.Round(dz/36)));
            float along=Vector3.Dot(eye,e.Wind);
            float cross=Math.Abs(eye.x*e.Wind.z-eye.z*e.Wind.x);
            float gain=Sat((125+along*.28f-cross)/95)*Sat((along+90)/90)*Sat((7600-along)/1600);
            gain*=Sat((e.Height-eye.y)/330)*Sat((float)((ut-e.Start)-along/e.Speed)/440)*Sat((float)(e.End-ut)/420);
            return new Puff{Center=eye+delta,Size=.009f+.021f*U(i*7+3),Style=9,Color=0x625e59,
                Opacity=gain*Sat((17-delta.magnitude)*.45f)};
        }
        public static Batch Preview(string id){
            var s=id=="Eruption"?Vents[1]:Array.Find(Parks,p=>p.Name==id);
            if(s==null)throw new ArgumentException(id);
            var e=Event(0,0);
            e.Wind=new Vector3(.95f,0,.312f);e.Height=2630;e.Speed=9;
            Func<float,float,float> terrain=(x,z)=>s.Kind==4?-.35f*Mathf.Sqrt(x*x+z*z):0;
            if(s.Kind==SummitKind)terrain=SummitPreviewGround();
            var b=Build(s,false,terrain,e);
            double t=s.Kind==4?e.Start+1200:350+1300*U(0);
            for(int i=0;i<Budget(s.Kind,false);i++){
                var p=Particle(s.Kind,e,t,i);
                if(p.Opacity<.09f || (p.Style==5 && p.Opacity<.33f && (i&3)!=0))continue;
                float r=p.Size*Mathf.Sqrt(p.Opacity)*.81f;
                for(int j=0;j<8;j++){
                    float l=j*Mathf.PI/4+i,h=(j+1)*Mathf.PI/4+i;
                    Vector3 a=p.Center+r*.845f*new Vector3(Mathf.Cos(l),0,Sin(l)),d=p.Center+r*.845f*new Vector3(Mathf.Cos(h),0,Sin(h));
                    var lift=Vector3.up*(r*.438f);
                    b.Tri(p.Center+Vector3.up*r,d+lift,a+lift,p.Color);
                    b.Face(a-lift,a+lift,d+lift,d-lift,p.Color);
                    b.Tri(p.Center-Vector3.up*r,a-lift,d-lift,p.Color);
                }
            }
            return b;
        }
        public static void Check(){
            CheckTerrainFit();
            for(int y=-10;y<=90;y++){
                double last=y*Year;
                if(Count(y)<13 || Count(y)>18)throw new Exception("Annual frequency");
                for(int i=0;i<Count(y);i++){
                    var e=Event(y,i);
                    if(e.Start<last || e.End>(y+1)*Year || CurrentOrNext(e.Start).Vent!=e.Vent ||
                        CurrentOrNext(e.End).Start<=e.End)throw new Exception("Event chronology");
                    last=e.End;
                }
            }
            var ex=Event(6,1);
            var eye=ex.Wind*500;
            var p0=Flake(ex,ex.Start+1800,eye,3);
            var p1=Flake(ex,ex.Start+1800.01,eye,3);
            if(!(p1.Center.y<p0.Center.y && Vector3.Dot(ex.Wind,p1.Center-p0.Center)>0))
                throw new Exception("Ash drift");
            foreach(var id in new[]{"ElCapitan","YellowstoneRim","GrandPrismatic","OldFaithful","Everest","Eruption"}){
                var b=Preview(id);
                if(b.Triangles<500)throw new Exception(id+" incomplete geology");
                foreach(var p in b.V)if(!(p.sqrMagnitude<1e8f))throw new Exception(id+" bounds");
            }
        }
    }
}
