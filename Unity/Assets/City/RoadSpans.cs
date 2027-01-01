using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Built once on the tile worker. Keep clipped triangles rather than the
    // feature graph or a readable copy of the renderer. Cell lists use only
    // centre ownership. Query padding includes the widest attached ribbon.
    internal sealed class RoadSpans {
        const float Cell=32;
        struct Span {
            public Vector3 A,B,C,D;
            public int First,End,Next,Owner;
            public bool Lamp;
        }
        readonly List<Span> spans;
        readonly int[] heads;
        readonly int side;
        readonly float half;
        float padding=1,low=float.PositiveInfinity,high=float.NegativeInfinity;
        int firstLamp;
        internal int InstancedCount;
        internal byte[] Missing;
        internal int Count=>spans.Count-1;
        internal int Rows=>Math.Max(256,1+(Count>>8));
        internal RoadSpans(Grid g,Batch b) {
            half=g.Size*.5f;side=1+(int)(g.Size/Cell);
            heads=new int[side*side];spans=new List<Span>(1+b.V.Count/4+Math.Min(StreetLights.MaxLamps,Math.Max(48,b.V.Count/8))){default(Span)};
            // The district emits every style-7 span as a standalone Face.
            // Skip unrelated platforms or painted public squares in this batch.
            for(int t=0;t+1<b.Triangles;t++){
                int first=b.Index(t*3);
                if(b.Surface(first)!=7 || b.Index(3*t+3)!=first || b.Index(3*t+5)!=first+3)continue;
                Add(new Span{A=b.V[first],B=b.V[first+1],C=b.V[first+2],D=b.V[first+3],First=first,End=first+4});
                t++;
            }
            firstLamp=spans.Count;
        }
        int Axis(float p)=>Mathf.Clamp((int)((p+half)/Cell),0,side-1);
        void Add(Span p){
            var mid=(p.A+p.B+p.C+p.D)*.25f;
            int key=Axis(mid.x)+side*Axis(mid.z);
            p.Next=heads[key];heads[key]=spans.Count;
            spans.Add(p);
            Include(mid,p.A);Include(mid,p.B);Include(mid,p.C);Include(mid,p.D);
        }
        void Include(Vector3 centre,Vector3 p){
            padding=Mathf.Max(padding,Mathf.Max(Mathf.Abs(p.x-centre.x),Mathf.Abs(p.z-centre.z))+.75f);
            low=Mathf.Min(low,p.y-.5f);high=Mathf.Max(high,p.y+.5f);
        }
        internal int LampId(int lamp)=>lamp<0?0:firstLamp+lamp;
        // Read the original replay anchors. The arm and the finial can
        // change shape without invalidating a saved street damage record.
        internal bool LampPose(int lamp,out Vector3 foot,out Vector3 arm,out bool broad){
            int id=LampId(lamp);
            var s=spans[id];
            foot=s.A+Vector3.up*.55f;
            arm=s.C-foot;
            broad=arm.y>8;
            arm.y=0;
            return !Broken(id);
        }
        internal void Lamp(int start,int end,Vector3 foot,Vector3 head,Vector3 road){
            // The pole and arm are hit separately from the pavement but their
            // ownership follows the road directly beneath this installation.
            Trace(road+Vector3.up*1.5f,road-Vector3.up*1.5f,out _,out int owner,0,true);
            Add(new Span{A=foot-Vector3.up*.55f,B=new Vector3(foot.x,head.y-.55f,foot.z),C=head,D=head+(head-foot).normalized*.1f,
                Lamp=true,First=start,End=end,Owner=owner});
            high=Mathf.Max(high,head.y+.9f);
        }
        internal void Bind(Batch batch){
            for(int i=1;i<spans.Count;i++){
                var s=spans[i];batch.RoadSection(s.First,s.End,i);
            }
        }
        internal bool IsLamp(int id)=>spans[id].Lamp;
        internal bool Broken(int id)=>Missing!=null && Missing[id]!=0;
        internal void Remove(int id){
            if(Missing==null)Missing=new byte[256*Rows];
            Missing[id]=255;
            if(id>=firstLamp)return;
            var s=spans[id];
            var mid=(s.A+s.B+s.C+s.D)*.25f;
            int x0=Axis(mid.x-padding-10),x1=Axis(mid.x+padding+10);
            int z0=Axis(mid.z-padding-10),z1=Axis(mid.z+padding+10);
            for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++)
                for(int i=heads[x+z*side];i!=0;i=spans[i].Next)
                    if(spans[i].Owner==id)Missing[i]=255;
        }
        // The compact texture ID is local to this bake. Replay keys depend
        // on geometry, never on neighbouring feature order or a building ID.
        internal ulong Key(int id){
            var s=spans[id];
            ulong h=s.Lamp?14695981039346656037ul:1099511628211ul;
            void Mix(float f){unchecked{h=(h^(uint)Mathf.RoundToInt(f*8))*1099511628211ul;}}
            void Pos(Vector3 p){Mix(p.x);Mix(p.z);Mix(p.y);}
            Pos(s.A);Pos(s.B);Pos(s.C);Pos(s.D);
            return h;
        }
        internal float Capacity(int id){
            var s=spans[id];
            if(s.Lamp)return 12;
            return 65+2*(s.B-s.A).magnitude*(s.D-s.A).magnitude;
        }
        // Two-sided segment/triangle test, with a downward normal-speed
        // threshold only for craft. Wheels following sloped streets are safe.
        static float Triangle(Vector3 a,Vector3 d,Vector3 p,Vector3 q,Vector3 r,float dt){
            var e=q-p;var f=r-p;var h=Vector3.Cross(d,f);float det=Vector3.Dot(e,h);
            if(Mathf.Abs(det)<1e-7f)return 2;
            if(dt>0){
                var n=Vector3.Cross(e,f);
                if(d.y>=-10*dt || Mathf.Abs(det)<12*dt*n.magnitude)return 2;
            }
            var l=a-p;float u=Vector3.Dot(l,h)/det;
            if(u<0 || u>1)return 2;
            var w=Vector3.Cross(l,e);float v=Vector3.Dot(d,w)/det;
            if(v<0 || u+v>1)return 2;
            float t=Vector3.Dot(f,w)/det;
            return t>=0 && t<=1?t:2;
        }
        static Vector3 Nearest(Vector3 p,Vector3 a,Vector3 b){
            var ab=b-a;
            return a+ab*Mathf.Clamp01(Vector3.Dot(ab,p-a)/Mathf.Max(ab.sqrMagnitude,1e-9f));
        }
        // Narrow proxy for a steel shaft, outreach or housing. Find first
        // entry into the capsule so a pole behind a wall never wins a trace.
        static float Capsule(Vector3 a,Vector3 d,Vector3 p,Vector3 q,float radius){
            var axis=q-p;var off=a-p;
            float at=Vector3.Dot(off,axis),s=axis.sqrMagnitude,k=Vector3.Dot(d,axis);
            float l=d.sqrMagnitude;
            if((a-Nearest(a,p,q)).sqrMagnitude<=radius*radius)return 0;
            if(l<=1e-10f)return 2;
            float Sphere(Vector3 v){
                float b=Vector3.Dot(v,d),disc=b*b-l*(v.sqrMagnitude-radius*radius);
                if(disc<0)return 2;
                float u=(-b-Mathf.Sqrt(disc))/l;
                return u>=0 && u<=1?u:2;
            }
            float best=Mathf.Min(Sphere(off),Sphere(a-q));
            float A=s*l-k*k,B=s*Vector3.Dot(d,off)-k*at,C=s*(off.sqrMagnitude-radius*radius)-at*at;
            float delta=B*B-A*C;
            if(A>1e-9f && delta>=0){
                float t=(-B-Mathf.Sqrt(delta))/A,w=at+t*k;
                if(t>=0 && t<=1 && w>=0 && w<=s)best=Mathf.Min(t,best);
            }
            return best;
        }
        bool Range(Vector3 a,Vector3 b,float radius,out int x0,out int x1,out int z0,out int z1){
            float margin=padding+radius;
            float left=Mathf.Min(a.x,b.x)-margin,right=Mathf.Max(a.x,b.x)+margin;
            float bottom=Mathf.Min(a.z,b.z)-margin,top=Mathf.Max(a.z,b.z)+margin;
            x0=Axis(left);x1=Axis(right);z0=Axis(bottom);z1=Axis(top);
            return left<=half && right>=-half && bottom<=half && top>=-half &&
                Mathf.Min(a.y,b.y)<=high+radius && Mathf.Max(a.y,b.y)>=low-radius;
        }
        internal bool Trace(Vector3 a,Vector3 b,out float fraction,out int id,float dt=0,bool onlyDeck=false){
            fraction=2;id=0;
            if(!Range(a,b,0,out int x0,out int x1,out int z0,out int z1))return false;
            var d=b-a;
            for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++)
                for(int i=heads[x+z*side];i!=0;i=spans[i].Next){
                    if(Broken(i))continue;
                    var s=spans[i];float t;
                    if(s.Lamp){
                        if(onlyDeck)continue;
                        t=LampQuery(a,d,s,false,out _);
                    }else t=Mathf.Min(Triangle(a,d,s.A,s.B,s.C,dt),Triangle(a,d,s.A,s.C,s.D,dt));
                    if(t<fraction){fraction=t;id=i;}
                }
            return id!=0;
        }
        // Use one proxy for a swept part and a blast. Even the short tail,
        // curved shoulder and projecting end of the lens are contactable.
        static float LampQuery(Vector3 a,Vector3 d,Span s,bool nearest,out Vector3 contact){
            float t=2,closest=float.PositiveInfinity;
            Vector3 point=default;
            void Segment(Vector3 from,Vector3 to,float radius){
                if(!nearest){
                    t=Mathf.Min(t,Capsule(a,d,from,to,radius));
                    return;
                }
                var axis=Nearest(a,from,to);
                var offset=a-axis;
                float distance=offset.magnitude;
                float gap=Mathf.Max(0,distance-radius);
                if(gap>=closest)return;
                closest=gap;
                point=gap==0?a:axis+offset*(radius/distance);
            }
            bool broad=s.C.y-s.A.y>8;
            float rise=StreetLantern.Rise(broad),lens=StreetLantern.HalfHead(broad);
            var direction=new Vector3(s.C.x-s.B.x,0,s.C.z-s.B.z).normalized;
            var head=s.C+Vector3.up*.09f;
            var joint=new Vector3(s.B.x,head.y-rise,s.B.z);
            Segment(s.A,joint+Vector3.up*.84f,.119f);
            if(!nearest && Mathf.Max(a.y,a.y+d.y)<joint.y-.135f){contact=default;return t;}
            var neck=head-direction*lens;
            var run=neck-joint-Vector3.up*rise;
            var p=joint-direction*StreetLantern.Tail(broad);
            for(int i=0;i<=4;i++){
                float u=i*.25f;
                var q=joint+run*(.083f+.917f*u)+Vector3.up*(rise*StreetLantern.ArmY(u));
                Segment(p,q,.072f);
                p=q;
            }
            Segment(neck,head+direction*lens,.16f);
            contact=point;
            return t;
        }
        static Vector3 Closest(Vector3 p,Vector3 a,Vector3 b,Vector3 c){
            var ab=b-a;var ac=c-a;var ap=p-a;
            var n=Vector3.Cross(ab,ac);
            if(n.sqrMagnitude>1e-9f && Vector3.Dot(n,Vector3.Cross(ab,ap))>=0 &&
               Vector3.Dot(n,Vector3.Cross(c-b,p-b))>=0 && Vector3.Dot(n,Vector3.Cross(a-c,p-c))>=0)
                return p-n*(Vector3.Dot(ap,n)/n.sqrMagnitude);
            var q=Nearest(p,a,b);var r=Nearest(p,b,c);var t=Nearest(p,c,a);
            if((r-p).sqrMagnitude<(q-p).sqrMagnitude)q=r;
            return (t-p).sqrMagnitude<(q-p).sqrMagnitude?t:q;
        }
        Vector3 Touch(int i,Vector3 p){
            var s=spans[i];
            if(s.Lamp){LampQuery(p,Vector3.zero,s,true,out var point);return point;}
            var left=Closest(p,s.A,s.B,s.C);
            var right=Closest(p,s.A,s.C,s.D);
            return (left-p).sqrMagnitude<(right-p).sqrMagnitude?left:right;
        }
        internal void Nearby(Vector3 p,float radius,List<int> result){
            result.Clear();
            if(!Range(p,p,radius,out int x0,out int x1,out int z0,out int z1))return;
            for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++)
                for(int i=heads[x+z*side];i!=0;i=spans[i].Next)
                    if(!Broken(i) && (Touch(i,p)-p).sqrMagnitude<=radius*radius)result.Add(i);
        }
        internal Vector3 Contact(int i,Vector3 p)=>Touch(i,p);
        internal bool Gap(Vector3 p){
            if(Missing==null || !Range(p,p,1,out int x0,out int x1,out int z0,out int z1))return false;
            for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++)
                for(int i=heads[x+z*side];i!=0;i=spans[i].Next)
                    if(i<firstLamp && Broken(i) && (Touch(i,p)-p).sqrMagnitude<.9f)return true;
            return false;
        }
    }
    public sealed partial class Batch {
        internal void RoadSection(int start,int end,int section){
            if(sections==null)sections=new Vector2[V.Count];
            for(int v=start;v<end;v++)sections[v].x=section;
        }
        internal void RoadEmitter(int vertex,int emitter){
            if(sections!=null)sections[vertex].y=emitter;
        }
    }
}
