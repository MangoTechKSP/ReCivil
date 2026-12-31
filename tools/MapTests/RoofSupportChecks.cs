#if ROOF_SUPPORT_OFFLINE
using System;
using System.Collections.Generic;
namespace ReCivil.MapTests {
    public sealed class RoofSupportChecks {
        // Rectangle fixtures use x/y for plan coordinates and x/y/z for 3D.
        struct Vector3 {
            public float x,y,z;
            public Vector3(float a,float b,float c=0){x=a;y=b;z=c;}
            public static Vector3 down=>new Vector3(0,-1);
            public static Vector3 operator -(Vector3 a,Vector3 b)=>new Vector3(a.x-b.x,a.y-b.y,a.z-b.z);
            public static Vector3 operator *(Vector3 a,float b)=>new Vector3(a.x*b,a.y*b,a.z*b);
            public float magnitude=>(float)Math.Sqrt(x*x+y*y+z*z);
            public Vector3 normalized=>magnitude>0?this*(1/magnitude):this;
        }
        static class Batch { public static Vector3 P(Vector3 xy,float h)=>new Vector3(xy.x,h,xy.y); }
        static class Mathf {
            public static float Max(float a,float b)=>Math.Max(a,b);
            public static float Sqrt(float a)=>(float)Math.Sqrt(a);
            public static float Clamp(float a,float min,float max)=>Math.Max(min,Math.Min(max,a));
        }
        static class Time {public const float time=20;}
        static class StructureHealth {public static float Capacity(Lot lot)=>11000;}
        static class CollapseReach { /* EMITS */ }
        sealed class Lot {
            public int Stamp;
            public object Shell;
            public float Base=25,Floor,Top;
            public Vector3 Min,Max;
            public Vector3 Centre=>Max-(Max-Min)*.5f;
            public bool Contains(Vector3 q)=>q.x>=Min.x && q.x<=Max.x && q.y>=Min.y && q.y<=Max.y;
        }
        sealed class Housing {
            public readonly List<Lot> All=new List<Lot>();
            public void Nearby(Vector3 p,float radius,bool ordinary,List<Lot> output){
                foreach(var lot in All){
                    var nearest=new Vector3(Mathf.Clamp(p.x,lot.Min.x,lot.Max.x),
                        Mathf.Clamp(p.y,lot.Floor,lot.Top),Mathf.Clamp(p.z,lot.Min.y,lot.Max.y));
                    if((nearest-p).magnitude<=radius)output.Add(lot);
                }
            }
            public Lot Add(float x,float radius,float floor,float top){
                var l=new Lot{Stamp=All.Count+1,Floor=floor,Top=top,
                    Min=new Vector3(x-radius,-radius),Max=new Vector3(x+radius,radius)};
                All.Add(l);
                return l;
            }
        }
        sealed class Area {
            public bool IsFacility;
            public readonly HashSet<int> Destroyed=new HashSet<int>();
            public readonly Housing Housing=new Housing();
            public Area G=>this;
            public float Size=>500;
        }
        struct Hit {public bool Secondary;public Vector3 Velocity;}
        readonly List<Fall> falls=new List<Fall>();
        readonly List<Lot> nearbyLots=new List<Lot>();
        readonly List<Lot> pending=new List<Lot>();
        bool Ordinary=true;
        int Quality=2;
        Hit queued;
        /* FALL_METHODS */
        static void Check(bool ok,string why){if(!ok)throw new Exception(why);}
        void Strike(Area area,Lot lot,Vector3 point,Vector3 velocity,float energy,bool lite,
                    bool directDamage=false,Guid craft=default(Guid),bool secondary=false){
            Check(directDamage && energy==StructureHealth.Capacity(lot),"incomplete queued support failure");
            var hit=new Hit{Velocity=velocity};
            /* SECONDARY */
            queued=hit;
            pending.Add(lot);
        }
        void Generate(Area a,Lot l,Hit h,bool play,bool total){
            var sim=new {Total=total};
            /* GENERATE_GATE */
        }
        void Test(){
            var a=new Area();var b=a.Housing;
            var parent=b.Add(0,12,22,151);
            var cap=b.Add(0,4,136,152);
            var next=b.Add(0,1,151.95f,153);
            var neighbour=b.Add(41,6,24,152);
            var spare=new List<Lot>();
            bool Falls(Lot x,Lot y,float half=250)=>LosesRoofSupport(b,x,y,half,spare);
            Check(Falls(parent,cap) && Falls(cap,next) && !Falls(parent,next),"invalid stacked control");
            Check(!Falls(parent,cap,4) && !Falls(parent,neighbour),"seam or separate neighbour");
            var second=b.Add(0,2,25,135.6f);
            Check(!Falls(parent,cap),"alternative support");b.All.Remove(second);
            var bridge=b.Add(0,17,136,152);
            Check(!Falls(parent,bridge),"broad projecting link");
            bridge.Shell=new object();
            var h=new Hit();
            Generate(a,parent,h,true,false);
            Check(a.Destroyed.Count==0 && pending.Count==0 && falls.Count==0,"partial hit propagated");
            Generate(a,parent,h,true,true);
            Check(falls.Count==1 && pending.Count==1 && pending[0]==cap && queued.Secondary,"first generation");
            Generate(a,cap,queued,true,true);
            Check(falls.Count==1 && pending.Count==1 && a.Destroyed.SetEquals(new[]{parent.Stamp,cap.Stamp}),"second wave or wrong owner");
            Generate(a,parent,h,false,true);
            Check(falls.Count==1 && pending.Count==1,"replay emitted damage");
            ReleaseRoof(a,parent);
            Check(pending.Count==1,"repeat failure");
            var c=new Area();c.Housing.All.AddRange(b.All);
            Ordinary=false;Generate(c,parent,h,true,true);
            Check(pending.Count==1,"ordinary damage switched off");
            Ordinary=true;c.IsFacility=true;Generate(c,parent,h,true,true);
            Check(pending.Count==1,"facility propagation");
            c.IsFacility=false;parent.Shell=new object();Generate(c,parent,h,true,true);
            Check(pending.Count==1,"landmark propagation");
            Console.WriteLine("PASS single-generation crown failure, partial hit, replay, alternate supports, boundaries and independent neighbours");
        }
        public static void Run(){new RoofSupportChecks().Test();}
    }
}
#endif
