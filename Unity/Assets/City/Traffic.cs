using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil
{
    // A driver's public coordinates are in the containing tile's east/up/north frame.
    public sealed class Driver
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public float Travel,Speed;
        // Degrees in model space. A right turn steers towards +X and rolls about -Z.
        public float Steer,Lean;
        public int Kind,Paint;
        internal Traffic.Edge From,On,To;
        internal float Along,Desired,Factor,Lane;
        internal Vector2 Tangent;
        internal int Serial;
        internal Traffic.Impact Hit;
        public bool Fallen=>Hit.Active;
    }

    // Directed road graph, built entirely from the same polylines used by District.
    // Each node has a linked list of outgoing edges, shared by cars and bicycles.
    public sealed partial class Traffic
    {
        internal sealed class Node
        {
            internal Vector2 Position;
            internal Edge First;
            internal int Exits;
        }
        internal sealed class Edge
        {
            internal Node A,B;
            internal Edge Sibling;
            internal Vector2 Dir;
            internal float Length,Width,Lift,Limit;
            internal bool Car,Bike,One,Brooklyn;
            internal BridgeGrade Approach;
        }
        internal Func<Vector3,bool> RoadGap;
        public readonly List<Driver> Drivers=new List<Driver>(60);
        readonly Stack<Driver> pool=new Stack<Driver>(60);
        readonly List<Edge> cars=new List<Edge>(),cycles=new List<Edge>();
        readonly Grid.TrafficArea quiet;
        bool Excluded(Vector3 p)=>quiet!=null && quiet.Contains(new Vector2(p.x,p.z),4);
        readonly Grid grid;
        readonly System.Random random;
        readonly float half,side;
        int serial;
        float clock;
        // Join only the longitudinal carriageways and paths. The FDR, Brooklyn
        // Queens Expressway, ramps and waterfront paths run beneath this span.
        public static bool BrooklynLane(Grid g,Feature f,Vector2 p,Vector2 q){
            if(!g.NearBridge || f.FromImage || f.Bridge=="tunnel" || f.Level<0)return false;
            bool path=f.Class=="path" && (f.Sub=="cycleway" || f.Sub=="footway");
            if(!path && (f.Class!="trunk" || f.Bridge!="bridge"))return false;
            g.BrooklynPoint(p,out float x,out float z);
            g.BrooklynPoint(q,out float u,out float v);
            if(Mathf.Min(x,u)>765 || Mathf.Max(x,u)<-765)return false;
            if(path){
                if(f.Sub=="footway" && f.Bridge=="bridge" && f.Level==4)
                    return Mathf.Max(Mathf.Abs(z),Mathf.Abs(v))<6;
                return Mathf.Max(Mathf.Abs(z),Mathf.Abs(v))<6 && Mathf.Abs(x-u)>4*Mathf.Abs(z-v);
            }
            return Mathf.Abs(x-u)>3*Mathf.Abs(z-v) && Mathf.Max(Mathf.Abs(z),Mathf.Abs(v))<14.6f &&
                Mathf.Min(Mathf.Abs(z),Mathf.Abs(v))>4 && z*v>0;
        }
        // OSM layer describes relative order at individual crossings. It can
        // change several times along one approach, even for a single lane.
        public static float BrooklynLift(Grid g,Feature f,Vector2 p,Vector2 q){
            g.BrooklynPoint((p+q)*.5f,out float x,out _);
            bool path=f.Class=="path";
            int grade=x<0?3:path?0:1;
            return grade*5.5f+.22f+(path?2:11)*.012f;
        }
        static readonly Vector2 bridgeAxis=new Vector2(Mathf.Cos(Landmark.Brooklyn.Angle),Mathf.Sin(Landmark.Brooklyn.Angle));
        static readonly Vector2 bridgeNormal=new Vector2(-bridgeAxis.y,bridgeAxis.x);
        static float ApproachMix(float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(527,615,Mathf.Abs(x)));
        public static Vector2 BrooklynApproach(Grid g,Feature f,Vector2 p){
            if(!g.BrooklynPoint(p,out float x,out float z))return p;
            float lane=f.Class=="path"?(f.Sub=="cycleway"?4.1f:0):z<0?-7.78f:9.255f;
            return p+bridgeNormal*((lane-z)*(1-ApproachMix(x)));
        }
        public Traffic(Grid g,List<Feature> data) {
            grid=g;half=g.Size*.5f;
            random=new System.Random(g.X*16384+g.Y);
            side=LeftHandTraffic(g.Lat,g.Lon)?-1:1;
            quiet=Grid.TrafficArea.Snapshot(g,data);
            var cuts=quiet==null?null:new List<Vector2>(8);
            var crossings=quiet==null?null:new List<float>(8);
            var nodes=new Dictionary<long,Node>();
            foreach(var f in data) {
                if(f.Layer!="transportation" || f.Level<0 || f.Bridge=="tunnel" || f.Sub=="steps")continue;
                float width,limit;
                bool bike=true,car=true;
                switch(f.Class){
                    case "motorway": width=12;limit=28;bike=false;break;
                    case "trunk": width=11;limit=21;bike=false;break;
                    case "primary": width=12;limit=15;break;
                    case "secondary": width=10;limit=13;break;
                    case "tertiary": width=8;limit=11;break;
                    case "minor": width=6.5f;limit=8.5f;break;
                    case "service": width=4;limit=5;break;
                    case "track": width=3;limit=4;car=false;break;
                    case "path":
                        if(f.Sub!="cycleway" && f.Sub!="path")continue;
                        width=2;limit=5;car=false;break;
                    default:continue;
                }
                if(f.Sub=="pedestrian" || f.Sub=="footway" || f.Sub=="parking_aisle")continue;
                int grade=f.Bridge=="bridge"?Math.Max(1,Math.Min(f.Level,100)):0;
                float lift=grade*5.5f+.22f+width*.012f;
                foreach(var path in f.Paths)for(int j=1;j<path.Count;j++){
                    Vector2 p=path[j-1],q=path[j];
                    if(!Clip(ref p,ref q))continue;
                    void Route(Vector2 start,Vector2 end){
                        if((start-end).sqrMagnitude<.08f)return;
                        bool deck=g.NearBridge && BrooklynLane(g,f,start,end);
                        Node a=At(nodes,start,deck?101:grade),b=At(nodes,end,deck?101:grade);
                        if(a==b)return;
                        float elevation=deck?BrooklynLift(g,f,start,end):lift;
                        float speed=deck && car?13.4f:limit;
                        var approach=deck?null:f.Grade(path,j);
                        if(f.Oneway>=0)Connect(a,b,width,elevation,speed,car,bike,f.Oneway!=0,deck,approach);
                        if(f.Oneway<=0)Connect(b,a,width,elevation,speed,car,bike,f.Oneway!=0,deck,approach);
                    }
                    if(quiet==null){Route(p,q);continue;}
                    quiet.Cuts(p,q,width*.5f+5,cuts,crossings);
                    float next=0;
                    foreach(var cut in cuts){
                        if(cut.x>next)Route(Vector2.Lerp(p,q,next),Vector2.Lerp(p,q,cut.x));
                        next=Mathf.Max(next,cut.y);
                        if(next>=1)break;
                    }
                    if(next<1)Route(Vector2.Lerp(p,q,next),q);
                }
            }
        }
        // Approximate drive side in the included regions. Road geometry is WGS84.
        static bool LeftHandTraffic(double lat,double lon) {
            return (lat>49 && lat<61 && lon>-11 && lon<1.8) ||
                   (lat>22 && lat<22.56 && lon>113.8 && lon<114.44) ||
                   (lat>22 && lat<22.23 && lon>113.52 && lon<113.62) ||
                   (lat>30 && lat<46 && lon>129.6 && lon<146) ||
                   (lat>6 && lat<34 && lon>68 && lon<92) ||
                   (lat>0 && lat<19 && lon>98 && lon<105.6) ||
                   (lat<0 && lat>-47 && lon>95 && lon<180) ||
                   (lat<0 && lat>-36 && lon>14 && lon<40);
        }
        static Node At(Dictionary<long,Node> table,Vector2 p,int grade) {
            long x=Mathf.RoundToInt(p.x*4)+8192,y=Mathf.RoundToInt(p.y*4)+8192;
            long key=((long)grade<<30)|(x<<15)|y;
            Node node;
            if(!table.TryGetValue(key,out node))table[key]=node=new Node{Position=p};
            return node;
        }
        bool Clip(ref Vector2 a,ref Vector2 b) {
            Vector2 d=b-a;float lo=0,hi=1;
            for(int k=0;k<2;k++) {
                float v=k==0?d.x:d.y,p=k==0?a.x:a.y;
                if(Mathf.Abs(v)<1e-5f){if(p>half || p< -half)return false;continue;}
                float p0=(-half-p)/v,p1=(half-p)/v;
                lo=Mathf.Max(lo,Mathf.Min(p0,p1));hi=Mathf.Min(hi,Mathf.Max(p0,p1));
                if(lo>=hi)return false;
            }
            b=a+hi*d;a+=lo*d;return (b-a).sqrMagnitude>.08f;
        }
        void Connect(Node a,Node b,float width,float lift,float limit,bool car,bool bike,bool one,bool deck,BridgeGrade approach){
            for(Edge it=a.First;it!=null;it=it.Sibling)if(it.B==b){
                it.Car|=car;it.Bike|=bike;return;
            }
            Vector2 diff=b.Position-a.Position;
            float len=diff.magnitude;
            var e=new Edge{A=a,B=b,Dir=diff/len,Length=len,Width=width,Lift=lift,Limit=limit,
                Car=car,Bike=bike,One=one,Brooklyn=deck,Approach=approach,Sibling=a.First};
            a.First=e;a.Exits++;
            // Weight the spawn pool by segment length and road class. Keep tiny curve
            // segments in the graph but never start a vehicle on them.
            int copies=Mathf.Clamp(Mathf.CeilToInt(len/36),1,10);
            // Long unsplit spans would otherwise receive the same spawn weight as
            // a short city block, despite carrying two or three lanes of traffic.
            if(deck)copies=Mathf.CeilToInt(len/(car?11:23));
            if(car && len>11)for(int i=0;i<copies*(limit>=11?3:1);i++)cars.Add(e);
            if(bike && len>5)for(int i=0;i<copies*(!car?4:1);i++)cycles.Add(e);
        }
        float Unit()=> (float)random.NextDouble();
        Edge Turn(Edge from,bool bike) {
            Edge result=null;
            float sum=0;
            for(Edge e=from.B.First;e!=null;e=e.Sibling) {
                if(from.A==e.B || (bike?!e.Bike:!e.Car))continue;
                float dot=Vector2.Dot(from.Dir,e.Dir);
                if(dot<-.77f)continue;
                float weight=(dot>.82f?4:1)*(e.Width==from.Width?2:1);
                if(bike && !e.Car)weight*=3;
                sum+=weight;if(Unit()*sum<weight)result=e;
            }
            return result;
        }
        float Offset(Edge e,Driver d) {
            if(d.Kind==4)return side*(e.Width*.5f-(e.Width<4?.55f:.87f));
            if(e.One)return side*(e.Width>6?d.Lane*e.Width*.235f:0);
            return side*Mathf.Min(e.Width*.23f,e.Width*.5f-1.05f);
        }
        static float Radius(Edge a,Edge b) {
            return Mathf.Min(Mathf.Min(a.Length,b.Length)*.45f,Mathf.Min(a.Width,b.Width)*.86f);
        }
        Vector2 CrossPoint(Edge a,Edge b,float t,float r,Driver d,out Vector2 forward) {
            // Cubic fillet with tangents along the two lanes. Bound the handle
            // length on the inside of a very tight turn to avoid reversing.
            Vector2 na=new Vector2(a.Dir.y,-a.Dir.x)*Offset(a,d);
            Vector2 nb=new Vector2(b.Dir.y,-b.Dir.x)*Offset(b,d);
            Vector2 p=a.B.Position+na-a.Dir*r,q=b.A.Position+nb+b.Dir*r;
            float handle=Mathf.Min(r*.667f,(q-p).magnitude*.4f);
            Vector2 m=p+a.Dir*handle,n=q-b.Dir*handle;
            Vector2 g=p+(m-p)*t,k=m+(n-m)*t,j=n+(q-n)*t;
            Vector2 l=g+(k-g)*t,h=k+(j-k)*t;
            forward=(h-l).normalized;
            if(forward.sqrMagnitude<.5f || Vector2.Dot(forward,a.Dir+b.Dir)<0)
                forward=Vector2.Lerp(a.Dir,b.Dir,t).normalized;
            return l+(h-l)*t;
        }
        float Ground(Edge e,Vector2 p) {
            // Interpolate along the two edge lines from District.Road, including the
            // same ten-metre subdivision. This avoids floating above sloping streets.
            int n=Mathf.CeilToInt(e.Length/10);float span=e.Length/n;
            float t=Mathf.Clamp(Vector2.Dot(p-e.A.Position,e.Dir)/span,0,n);
            int i=Math.Min((int)t,n-1);
            Vector2 a=e.A.Position+e.Dir*(i*span),b=a+e.Dir*span;
            float overhang=District.RoadExtension(e.Width);
            if(i==0)a-=e.Dir*overhang;
            if(i==n-1)b+=e.Dir*overhang;
            float f=Mathf.Clamp01(Vector2.Dot(p-a,b-a)/(b-a).sqrMagnitude);
            Vector2 s=new Vector2(-e.Dir.y,e.Dir.x)*(e.Width*.5f);
            float u=Mathf.Clamp01(.5f+.5f*Vector2.Dot(p-a,s)/s.sqrMagnitude);
            float h0=grid.H(a-s),h1=grid.H(b+s);
            float lift=e.Approach==null?e.Lift:Mathf.Lerp(e.Approach.At(a),e.Approach.At(b),f);
            return lift+(u>=f?
                h0*(1-u)+grid.H(a+s)*(u-f)+h1*f :
                h0*(1-f)+grid.H(b-s)*(f-u)+h1*u);
        }
        static float BridgeLane(Driver d,float dir){
            // Keep the two-way bike lane and the two Manhattan-bound lanes
            // side by side in the northern opening of each stone tower.
            if(d.Kind==4)return dir>0?3.48f:4.74f;
            if(dir<0)return d.Lane<0?7.43f:11.08f;
            return -7.78f-3.44f*d.Lane;
        }
        void BridgePose(Driver d,ref Vector2 p,ref Vector2 forward){
            if(!grid.BrooklynPoint(p,out float x,out float z) || Mathf.Abs(x)>=615)return;
            float dir=Vector2.Dot(bridgeAxis,forward);
            float lane=BridgeLane(d,dir);
            float mix=ApproachMix(x);
            p+=bridgeNormal*((lane-z)*(1-mix));
            // Differentiate the same lane blend so the front wheels point along
            // the short approach curves instead of sliding across them.
            float t=Mathf.InverseLerp(527,615,Mathf.Abs(x));
            float rate=(z-lane)*Mathf.Sign(x)*dir*6*t*(1-t)/88;
            forward=(bridgeAxis*dir+bridgeNormal*(mix*Vector2.Dot(bridgeNormal,forward)+rate)).normalized;
        }
        float BridgeGround(Edge e,Vector2 p){
            if(grid.BrooklynPoint(p,out float x,out _) && Mathf.Abs(x)<=526.6182f)
                return Landmark.BrooklynRoad(x);
            return grid.Deck(p,Ground(e,p));
        }
        void Pose(Driver d) {
            Edge e=d.On;
            float start=d.From==null?0:Radius(d.From,e),end=d.To==null?0:Radius(e,d.To);
            Vector2 p,forward=e.Dir;
            if(d.Along<start)p=CrossPoint(d.From,e,.5f+.5f*d.Along/start,start,d,out forward);
            else if(e.Length-d.Along<end)p=CrossPoint(e,d.To,.5f-.5f*(e.Length-d.Along)/end,end,d,out forward);
            else p=e.A.Position+e.Dir*d.Along+new Vector2(e.Dir.y,-e.Dir.x)*Offset(e,d);
            if(e.Brooklyn)BridgePose(d,ref p,ref forward);
            d.Tangent=forward;
            float y=e.Brooklyn?BridgeGround(e,p):Ground(e,p);
            float dy=e.Brooklyn?BridgeGround(e,p+forward)-BridgeGround(e,p-forward):
                e.Approach!=null?Ground(e,p+forward)-Ground(e,p-forward):
                grid.H(p+forward)-grid.H(p-forward);
            d.Position=Batch.P(p,y+.012f);
            d.Rotation=Quaternion.LookRotation(new Vector3(forward.x,Mathf.Clamp(dy*.5f,-.42f,.42f),forward.y),Vector3.up);
        }
        static float Cruise(Driver d)=>d.Kind==4?5.2f*d.Factor:d.On.Limit*d.Factor;
        static float Length(Driver d)=>d.Kind==4?1.85f:d.Kind==14 || d.Kind==15?5.25f:4.9f;
        static readonly int[] Fleet={0,0,0,1,1,1,2,2,3,3,11,11,12,12,13,14,15,16};
        bool Spawn(bool bike,Vector3 eye) {
            var list=bike?cycles:cars;if(list.Count==0)return false;
            for(int k=0;k<12;k++) {
                Edge e=list[random.Next(list.Count)];
                float along=Mathf.Lerp(2,e.Length-2,Unit());
                Vector2 p=e.A.Position+e.Dir*along;
                float distance=(eye-Batch.P(p,e.Brooklyn?BridgeGround(e,p):e.Approach!=null?Ground(e,p):grid.H(p)+e.Lift)).sqrMagnitude;
                if(distance<22*22 || distance>(bike?520*520:1100*1100))continue;
                bool free=true;
                for(int i=0;i<Drivers.Count;i++){
                    Vector3 q=Drivers[i].Position;
                    if((p.x-q.x)*(p.x-q.x)+(p.y-q.z)*(p.y-q.z)<100){free=false;break;}
                }
                if(!free)continue;
                var d=pool.Count>0?pool.Pop():new Driver();
                d.Hit=default(Impact);
                d.Kind=bike?4:Fleet[random.Next(Fleet.Length)];d.Serial=++serial;
                d.Paint=d.Kind==16?20:d.Kind==15 && Unit()<.6f?0:random.Next(Unit()<.48f?8:VehicleArt.Paints.Length);
                d.Factor=.8f+.25f*Unit();d.Lane=Unit()>.55f?-1:1;
                if(e.Brooklyn && !bike && Vector2.Dot(e.Dir,bridgeAxis)>0)d.Lane=d.Serial%3-1;
                d.On=e;d.From=null;d.To=Turn(e,bike);
                d.Travel=d.Steer=d.Lean=0;d.Along=along;d.Speed=d.Desired=Cruise(d)*.75f;
                Pose(d);
                if(Excluded(d.Position) || RoadGap!=null && RoadGap(d.Position)){pool.Push(d);continue;}
                Drivers.Add(d);return true;
            }
            return false;
        }
        void Decide(Driver d) {
            Edge e=d.On;
            float left=e.Length-d.Along,target=Cruise(d);
            if(d.To!=null && left<45) {
                float dot=Vector2.Dot(e.Dir,d.To.Dir);
                float turn=Mathf.Lerp(3,target,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,1,dot)));
                target=Mathf.Min(target,Mathf.Sqrt(turn*turn+5*Mathf.Max(0,left-8)));
            }
            Vector2 t=d.Tangent;
            float ahead=9+d.Speed*2.5f;
            for(int i=0;i<Drivers.Count;i++){
                Driver other=Drivers[i];if(other==d)continue;
                Vector3 diff=other.Position-d.Position;
                if(Mathf.Abs(diff.y)>3 || diff.sqrMagnitude>Mathf.Max(900,ahead*ahead))continue;
                float f=diff.x*t.x+diff.z*t.y;
                float separation=Mathf.Abs(diff.x*t.y-diff.z*t.x),dot=Vector2.Dot(other.Tangent,t);
                if(other.Fallen){
                    if(f>0 && f<ahead && separation<(other.Kind==4?1.8f:3.5f))
                        target=Mathf.Min(target,Mathf.Max(0,(f-(Length(d)+Length(other))*.5f-1.7f)*.7f));
                    continue;
                }
                if(f>0 && f<ahead && separation<(d.Kind==4 && other.Kind==4?1:2.1f) && dot>.35f) {
                    float gap=f-(Length(d)+Length(other))*.5f-1.7f;
                    float follow=Mathf.Max(0,(gap+other.Speed*.72f)/(1.25f+.72f));
                    target=Mathf.Min(target,gap<.5f?0:follow);
                }
                if(left>=22 || e.B.Exits<2 || e.B!=other.On.B || Mathf.Abs(dot)>.86f)continue;
                float theirs=other.On.Length-other.Along;
                if(theirs>22)continue;
                // Deterministic priority, so two yielding drivers cannot wait forever.
                if(theirs<4 || other.On.Limit>e.Limit || (other.On.Limit==e.Limit && other.Serial<d.Serial)) {
                    if(left>4)target=Mathf.Min(target,Mathf.Sqrt(5*Mathf.Max(0,left-5)));
                }
            }
            d.Desired=target;
        }
        public void Step(float dt,Vector3 localEye) {
            if(dt<=0 || float.IsNaN(dt)){
                // Paused frames still submit retained driver poses.
                if(quiet!=null)for(int i=Drivers.Count-1;i>=0;i--)
                    if(Excluded(Drivers[i].Position))RecycleImpact(i);
                return;
            }
            dt=Mathf.Min(.15f,dt);
            clock-=dt;
            if(clock<=0) {
                clock=.14f;
                int carCount=0,bikeCount=0;
                for(int i=0;i<Drivers.Count;i++){
                    if(Drivers[i].Kind==4)bikeCount++;else carCount++;
                }
                if(Mathf.Max(Mathf.Abs(localEye.x),Mathf.Abs(localEye.z))<half+1100) {
                    for(int i=0;i<5 && carCount<48;i++)if(Spawn(false,localEye))carCount++;
                    for(int i=0;i<2 && bikeCount<12;i++)if(Spawn(true,localEye))bikeCount++;
                }
                for(int i=0;i<Drivers.Count;i++)if(!Drivers[i].Fallen)Decide(Drivers[i]);
            }
            for(int i=Drivers.Count-1;i>=0;i--) {
                var d=Drivers[i];bool bike=d.Kind==4;
                if(d.Fallen){
                    if((d.Position-localEye).sqrMagnitude>(bike?625*625:1300*1300) || !AdvanceImpact(d,dt) || Excluded(d.Position))
                        RecycleImpact(i);
                    continue;
                }
                d.Speed=Mathf.MoveTowards(d.Speed,d.Desired,dt*(d.Desired<d.Speed?5.4f:bike?1.2f:2.7f));
                float ds=d.Speed*dt;d.Along+=ds;d.Travel+=ds;
                while(d.Along>=d.On.Length && d.To!=null){
                    d.Along-=d.On.Length;d.From=d.On;d.On=d.To;d.To=Turn(d.On,bike);
                }
                if(d.Along>=d.On.Length || (d.Position-localEye).sqrMagnitude>(bike?625*625:1300*1300)){
                    Drivers.RemoveAt(i);pool.Push(d);continue;
                }
                Vector2 previous=d.Tangent;
                Pose(d);
                if(Excluded(d.Position) || RoadGap!=null && RoadGap(d.Position)){Drivers.RemoveAt(i);pool.Push(d);continue;}
                Vector2 next=d.Tangent;
                float yawRate=Mathf.Atan2(previous.y*next.x-previous.x*next.y,Vector2.Dot(previous,next))/dt;
                float steering=Mathf.Atan2(yawRate*(bike?1.07f:2.66f),Mathf.Max(.8f,d.Speed))*Mathf.Rad2Deg;
                float lean=bike?-Mathf.Atan(yawRate*d.Speed/9.81f)*Mathf.Rad2Deg:0;
                float response=1-Mathf.Exp(-dt*8);
                d.Steer+=response*(Mathf.Clamp(steering,-34,34)-d.Steer);
                d.Lean+=response*(Mathf.Clamp(lean,-20,20)-d.Lean);
            }
        }
    }
}
