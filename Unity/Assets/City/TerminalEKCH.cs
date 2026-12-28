using UnityEngine;

namespace ReCivil {
    // København Kastrup. Plans and gate positions adapted from
    // © OpenStreetMap contributors, ODbL 1.0. East and north in metres.
    public sealed class TerminalEKCH : Form {
        public const double Lat=55.6287325,Lon=12.6510164;
        public const double HistoricLat=55.6214460,HistoricLon=12.6296393;
        public const double TowerLat=55.611799034,TowerLon=12.657599966;
        const int Shell=0xe4e3da,Seam=0xb6baba,Alloy=0x828c91,Light=0xd9deda,
            Charcoal=0x263337,Ice=0xa5c6ce,Blue=0x417381,Smoke=0x34515b,Slate=0x515d64,
            Warm=0xc6b49b,Concrete=0xb5b0a5,Studio=0xf4e9cc,Graphite=0x263743,
            Ink=0x1f363e,Marine=0x386379,Zinc=0x778388,Tar=0x51565b,Ash=0xb99e7c,
            WayYellow=0xffcb37,Green=0x5b8587,StationGlass=0x548c9c,Teal=0x3f646a,Sand=0xd7cbb3,
            JetWhite=0xdfe5e1,Amber=0xec9630,Iron=0x495052;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalEKCH(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var k=new TerminalEKCH(target,origin,radians,detail);
            foreach(var p in new[]{Plinth0, Plinth1, Plinth2, Plinth3, Plinth4, Plinth5, Plinth6, Plinth7, Plinth8, Plinth9, Plinth10, Plinth11, Plinth12, Plinth13, Plinth14, Plinth15, Plinth16, Plinth17, Plinth18, Plinth19, Plinth20, Plinth21})k.Plinth(p,5.42f);
            k.Processors();
            k.Wings();
            k.Station();
            k.Piers();
        }
        public static void BuildHistoric(Batch target,Vector3 origin,float radians,bool detail){
            var k=new TerminalEKCH(target,origin,radians,detail);
            k.Plinth(Plinth22,4.31f);
            k.Lauritzen();
        }
        public static void BuildTower(Batch target,Vector3 origin,float radians,bool detail){
            var k=new TerminalEKCH(target,origin,radians,detail);
            k.Plinth(Plinth23,4.17f);
            k.Tower();
        }
        public static bool Covers(float east,float north){
            if(north< -1700){
                float x=east-413.287f,z=north+1882.917f;
                return x*x+z*z<35||Atc.Has(x,z);
            }
            if(north< -660)return PlanHistoric.Has(east+1341.958f,north+810.222f);
            if(east< -1325||east>475||north< -596||north>271)return false;
            foreach(var q in Footprints)if(q.Has(east,north))return true;
            return false;
        }
        static readonly Vector3 E=Vector3.right,N=Vector3.forward;
        static readonly Vector3 U=Vector3.up;
        static Vector3 P(float x,float z)=>V(x,0,z);
        static Vector3 Left(Vector3 v)=>V(-v.z,0,v.x);
        static Vector3 At(Vector3 p,float h)=>p+U*h;

        sealed class Plan{
            internal readonly int Outer,Inner,Third;
            internal readonly int[] P,Top;
            internal int Count=>P.Length/2;
            internal Plan(int outer,int inner,int third,int[] p,int[] triangles){Outer=outer;Inner=inner;Third=third;P=p;Top=triangles;}
            internal Vector3 At(int i,float y=0)=>V(P[i*2]*.01f,y,P[2*i+1]*.01f);
            internal int Next(int i)=>i==Outer-1?0:i==Inner-1?Outer:i==Third-1?Inner:i==Count-1?Third:i+1;
            internal bool Has(float x,float z){
                bool inside=false;
                for(int i=0;i<Count;i++){
                    var a=At(i);var b=At(Next(i));
                    if((a.z>z)!=(b.z>z) && x<a.x+(b.x-a.x)*(z-a.z)/(b.z-a.z))inside=!inside;
                }
                return inside;
            }
        }
        void Cover(Plan plan,float y,int colour){
            var t=plan.Top;
            for(int j=0;j<t.Length;j+=3)
                m.Tri(World(plan.At(t[j],y)),World(plan.At(t[j+1],y)),World(plan.At(t[j+2],y)),colour,Metal);
        }
        void Soffit(Plan plan,float y,int colour){
            var t=plan.Top;
            for(int j=0;j<t.Length;j+=3)
                m.Tri(World(plan.At(t[j+2],y)),World(plan.At(t[j+1],y)),World(plan.At(t[j],y)),colour,Metal);
        }
        void Skin(Vector3 a,Vector3 b,float bottom,float top,int c,int style){
            var u=Vector3.up;
            Quad(a+u*bottom,b+u*bottom,b+u*top,a+u*top,c,style,bottom);
        }
        void Roof(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int style=Metal,bool both=false){
            if(Vector3.Cross(b-a,d-a).y>0){
                Quad(a,b,c,d,col,style);
                if(both)Quad(d,c,b,a,col,style);
            }else{
                Quad(d,c,b,a,col,style);
                if(both)Quad(a,b,c,d,col,style);
            }
        }
        void Rod(Vector3 a,Vector3 b,float r,int c=Alloy,int n=3)=>Beam(a,b,r,c,Metal,n);


        void ClipView(Plan plan,float lo,float hi,int c,int style){
            for(int i=0;i<plan.Count;i++)Skin(plan.At(i),plan.At(plan.Next(i)),lo,hi,c,style);
        }
        void Ribbon(Plan plan,float low,float top,int c,int style,int roofColour){
            ClipView(plan,low,top,c,style);Cover(plan,top,roofColour);
        }
        void Edge(Vector3 a,Vector3 b,float h,float width,int c,int style=Metal){
            var outDir=Left((b-a).normalized)*width*.5f;
            Roof(At(a-outDir,h),At(b-outDir,h),At(b+outDir,h),At(a+outDir,h),c,style);
        }
        void Frieze(Vector3 a,Vector3 b,float lo,float hi,int c,int style=Wall,float step=4.32f){
            var ax=(b-a).normalized;var outDir=Left(ax);float run=(b-a).magnitude;
            Skin(a,b,lo,hi,c,style);
            if(!near||run<2.8f)return;
            int count=Mathf.Max(1,Mathf.RoundToInt(run/step));
            for(int j=1;j<count;j++){
                var p=Vector3.Lerp(a,b,j/(float)count)+outDir*.058f;
                Rod(At(p,lo),At(p,hi),.127f,Charcoal,4);
            }
        }
        void Slab(Vector3 a,Vector3 b,float width,float bottom,float top,int colour,int kind=Metal){
            var dir=b-a;var p=(a+b)*.5f;
            Box(width,dir.magnitude,bottom,top,colour,kind,p.x,p.z,Mathf.Atan2(-dir.x,dir.z));
        }
        void Rails(Vector3 a,Vector3 b,float y,int c=Light,bool omitLast=false){
            if(!near)return;
            int count=Mathf.CeilToInt((b-a).magnitude/4.72f);
            for(int j=0;j<=(omitLast?count-1:count);j++){
                var p=Vector3.Lerp(a,b,j/(float)count);
                Rod(At(p,y),At(p,y+.94f),.061f,c,4);
            }
            Rod(At(a,y+.93f),At(b,y+.93f),.064f,c,4);
            Rod(At(a,y+.49f),At(b,y+.49f),.048f,c,4);
        }
        void Services(float x,float z,float w,float d,float y,float h,float angle=0){
            Box(w,d,y-.09f,y+h,Alloy,Rib,x,z,angle);
            Box(w+.23f,d+.23f,y+h-.12f,y+h+.14f,Light,Metal,x,z,angle);
            if(!near)return;
            int count=w>9?3:1;
            for(int i=0;i<count;i++){
                var p=P(x,z)+Rotate(P(w*(i-(count-1)*.5f)/(count+.5f),0),angle);
                float r=Mathf.Min(1.22f,d*.35f);
                Drum(16,r,r,y+h+.11f,y+h+.21f,Charcoal,Metal,p.x,p.z);
                Drum(8,r*.22f,r*.19f,y+h+.21f,y+h+.33f,Alloy,Metal,p.x,p.z);
            }
        }
        void Plinth(Plan p,float top){
            ClipView(p,-3.2f,.84f,Slate,Stone);
            ClipView(p,.84f,top-.83f,Smoke,Wall);
            ClipView(p,top-.83f,top,Iron,Metal);
            if(!near)return;
            for(int i=0;i<p.Count;i++){
                var a=p.At(i);var b=p.At(p.Next(i));float len=(b-a).magnitude;
                if(len<9)continue;
                int count=Mathf.CeilToInt(len/8.59f);
                for(int j=0;j<count;j++){
                    var u=Vector3.Lerp(a,b,(j+.41f)/count);
                    Rod(u-U*.89f,At(u,top),.23f,Concrete,4);
                }
            }
        }
        void Hall(Plan p,float h,int skin,int fascia,int roof,bool doubleHeight=false){
            Soffit(p,5.31f,Iron);
            for(int i=0;i<p.Count;i++){
                var a=p.At(i);var b=p.At(p.Next(i));float len=(b-a).magnitude;
                Skin(a,b,5.31f,6.19f,fascia,Metal);
                Frieze(a,b,6.19f,h-1.05f,skin,Wall,doubleHeight?3.3f:4.53f);
                Skin(a,b,h-1.05f,h,fascia,Metal);
                if(!near||len<2.7f)continue;
                var n=Left((b-a).normalized);
                Edge(a,b,h+.09f,.36f,Seam);
                if(doubleHeight){
                    Skin(a+n*.084f,b+n*.084f,10.42f,11.24f,fascia,Metal);
                    Skin(a+n*.055f,b+n*.055f,h-2.41f,h-2.24f,Alloy,Metal);
                    Edge(a+n*.39f,b+n*.39f,11.27f,.84f,Seam);
                }
            }
            Cover(p,h,roof);
        }
        const float TwoAngle=-.1993166f;
        static Vector3 Two(float x,float z)=>P(-330,0)+Rotate(P(x,z),TwoAngle);
        void Processors(){
            Hall(Processor,14.57f,Smoke,Light,Tar,true);
            Hall(PlanT2,15.32f,Marine,Seam,Iron,true);
            Hall(Concourse,13.14f,Ink,Alloy,Slate,true);
            Hall(Turn,12.88f,Green,Seam,Zinc);
            Hall(PlanLink,10.24f,Smoke,Light,Slate);
            // The high side of T2 carries three rows of folded north lights.
            for(int i=0;i<8;i++)for(int j=0;j<3;j++){
                var q=Two(26.61f+i*12.83f,35.29f+j*12.8f);
                var f=Rect(12.69f,12.65f,15.31f,q.x,q.z,TwoAngle);
                var apex=At(q,22.06f);
                for(int a=0;a<4;a++){
                    m.Tri(World(f[a]),World(f[(a+1)%4]),World(apex),a==0?StationGlass:a==1?Slate:a==2?Zinc:Alloy,Metal);
                    if(near)Rod(f[a],apex,.124f,Seam,4);
                }
            }
            // Low pyramids form the larger western check-in roof's fine grid.
            for(int i=0;i<17;i++)for(int j=0;j<9;j++){
                var p=Two(-140.68f+i*9.33f,-35.09f+j*9.37f);
                if(near){
                    Loft(Rect(3.74f,3.74f,15.31f,p.x,p.z,TwoAngle),Rect(2.36f,2.36f,16.64f,p.x,p.z,TwoAngle),Seam,Metal);
                    Box(2.27f,2.27f,16.63f,16.79f,Ice,Metal,p.x,p.z,TwoAngle);
                }else if(i%2==0&&j%2==0)Box(3.14f,3.14f,15.3f,16.68f,Seam,Metal,p.x,p.z,TwoAngle);
            }
            for(int i=0;i<2;i++){
                var p=Two(56.8f,6.65f+i*12.62f);
                Box(65.34f,9.89f,15.28f,16.44f,Zinc,Rib,p.x,p.z,TwoAngle);
                if(near)for(int j=-3;j<4;j++){
                    var q=p+Rotate(E*(j*8.72f),TwoAngle);
                    Box(8.18f,3.37f,16.4f,16.77f,Blue,Metal,q.x,q.z,TwoAngle);
                }
            }
            // An oval glazed clerestory marks the C pier junction.
            var hub=P(-158.1f,-84.68f);
            for(int i=0;i<2;i++){
                int n=near?40:14;
                Vector3[] Oval(float width,float depth,float h){
                    var s=Ring(n,width,h,0,depth/width);
                    for(int j=0;j<n;j++)s[j]=hub+Rotate(s[j],TwoAngle);
                    return s;
                }
                if(i==0)Loft(Oval(25.43f,10.16f,13.1f),Oval(24.8f,9.67f,16.06f),Green,Wall);
                else Loft(Oval(25.42f,10.24f,16.04f),Oval(25.42f,10.24f,16.5f),Light,Metal);
                if(near&&i==1)Loft(Oval(23.79f,8.52f,16.48f),Oval(23.79f,8.52f,16.59f),Slate,Metal);
            }
            for(int j=0;j<3;j++)for(int i=0;i<8;i++){
                var p=P(4,-47)+Rotate(P(22.91f*i,14.88f*(j-1)),TwoAngle);
                if(near||j==1)Services(p.x,p.z,13.6f,6.62f,14.55f,1.29f,TwoAngle);
            }
            if(!near)return;
            for(int j=0;j<11;j++){
                var v=Two(-140.42f+14.74f*j,47.41f);
                var ax=Rotate(E,TwoAngle);
                Slab(v-ax*4.68f,v+ax*4.68f,1.2f,4.57f,5.12f,Alloy);
                Box(5.68f,2.69f,.1f,4.74f,Ink,Window,v.x,v.z,TwoAngle);
            }
        }
        // Terminal 3. A narrow ribbon of glass separates the two cambered
        // roof leaves. The pointed end meets the upper station concourse.
        static Vector3 Wing(float t,float u){
            float w=45.42f-41.88f*t;
            float y=25.72f-10.68f*t+4.58f*Mathf.Sin(t*Mathf.PI);
            float v=Mathf.Abs(u);
            float camber=(1-t)*(2.54f*Mathf.Sin(v*2.84f)-1.73f*v);
            return V(-105.12f+2.8f*t+u*w,y+camber,-44.3f+202.52f*t);
        }
        void Wings(){
            int steps=near?80:16,div=near?8:4;
            const float slot=.084f;
            for(int i=0;i<steps;i++){
                float t=i/(float)steps,k=(i+1f)/steps;
                var c=Wing(t,-slot);var d=Wing(t,slot);var e=Wing(k,slot);var f=Wing(k,-slot);
                Roof(c,d,e,f,Ice);
                if(near)Rod(c,d,.096f,Light,4);
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<div;j++){
                        float u=slot+(1-slot)*j/div,v=slot+(1-slot)*(j+1)/div;
                        var p=Wing(t,s*u);var q=Wing(t,s*v);
                        var r=Wing(k,s*v);var h=Wing(k,s*u);
                        Roof(p,q,r,h,near&&(i&1)==0?0x59666d:Slate);
                        if(near){
                            Rod(p,q,.068f,Alloy,3);
                            if(j==0)Rod(p,h,.18f,Light,5);
                        }
                        if(i==0){
                            var west=s>0?p:q;var east=s>0?q:p;
                            Quad(west,east,At(east,-.89f),At(west,-.89f),Shell,Metal);
                            Quad(V(east.x,13.32f,east.z),V(west.x,13.32f,west.z),At(west,-.89f),At(east,-.89f),Marine,Wall);
                            if(near)Rod(V(p.x,14.51f,p.z-.09f),At(p,-.88f),.122f,Seam,4);
                        }
                    }
                    var a=Wing(t,s);var b=Wing(k,s);
                    var m0=Wing(t,s*.965f);var m1=Wing(k,s*.965f);
                    var a0=V(m0.x,6.89f,m0.z);var b0=V(m1.x,6.89f,m1.z);
                    if(s>0){Quad(b0,a0,m0,m1,Smoke,Wall);Quad(a,b,At(b,-.77f),At(a,-.77f),Light,Metal);}
                    else {Quad(a0,b0,m1,m0,Smoke,Wall);Quad(b,a,At(a,-.77f),At(b,-.77f),Light,Metal);}
                    if(near){
                        Rod(a0,m0,.135f,Charcoal,4);
                        foreach(float level in new[]{11.7f,16.45f,21.2f}){
                            if(Mathf.Min(a.y,b.y)<level+.36f)continue;
                            var offset=U*(level-6.89f)+E*(s*.054f);
                            Rod(a0+offset,b0+offset,.094f,Alloy,4);
                        }
                    }
                }
                var g0=Wing(t,-.968f);var g1=Wing(t,.968f);
                var g2=Wing(k,.968f);var g3=Wing(k,-.968f);
                g0.y=g1.y=g2.y=g3.y=6.93f;
                Quad(g0,g1,g2,g3,Iron,Metal);
                for(int s=-1;s<=1;s+=2){
                    var a=s<0?g0:g2;var b=s<0?g3:g1;
                    Quad(a,b,At(b,1.01f),At(a,1.01f),Charcoal,Metal);
                }
            }
            // The outer fins grow away from the glazed surface at the foot.
            // Omit grade supports over the two lanes of Lufthavnsboulevarden.
            for(int i=0;i<=16;i++){
                float t=i/16f;
                for(int s=-1;s<=1;s+=2){
                    var head=Wing(t,s*.966f);var foot=V(head.x,6.77f,head.z);
                    if(i!=13&&i!=14)Rod(At(foot,-9.5f),head,.438f,Graphite,near?8:4);
                    if(near){
                        var h=foot+E*(s*1.42f);
                        Rod(h,head,.243f,Charcoal,5);
                        Rod(h,foot,.35f,Seam,4);
                        for(int n=1;n<4;n++)Rod(Vector3.Lerp(h,head,n*.23f),Vector3.Lerp(foot,head,n*.23f),.101f,Alloy,4);
                    }
                }
                if(i<6||i>12)continue;
                float z=-44.3f+202.52f*t;
                float x=-105.12f+2.8f*t;
                for(int s=-1;s<=1;s+=2){
                    float q=x+s*Mathf.Min(12,(45.42f-41.88f*t)*.71f);
                    Rod(V(q,-2.41f,z),V(q,7.31f,z),.57f,Concrete,near?9:5);
                }
            }
            // Glazed check-in doors face both sides of the forecourt.
            // End the ground enclosure before the rail trench, leaving
            // the northern concourse open above the road and station.
            for(int s=-1;s<=1;s+=2){
                var a=Wing(.286f,s*.91f);var b=Wing(.611f,s*.91f);
                a.y=b.y=0;
                var d=(b-a).normalized;var n=Left(d)*(-s);
                Frieze(s>0?b:a,s>0?a:b,-2.7f,6.97f,Marine,Wall,2.19f);
                if(!near)continue;
                for(int j=0;j<5;j++){
                    var q=Vector3.Lerp(a,b,(j+.55f)/5);
                    float width=j%2==0?4.13f:3.42f;
                    Slab(q-d*width+n*1.15f,q+d*width+n*1.15f,3.21f,4.43f,4.92f,Alloy);
                    Slab(q-d*2.9f+n*.27f,q+d*2.9f+n*.27f,.84f,-.22f,4.44f,Ink,Window);
                    Slab(q-d*2.93f+n*.72f,q+d*2.93f+n*.72f,.1f,3.32f,3.49f,WayYellow);
                    for(int k=-1;k<=1;k++){
                        var v=q+n*.77f+d*(2.69f*k);
                        Rod(At(v,-.46f),At(v,4.44f),.084f,Seam,4);
                    }
                }
            }
            var endWest=Wing(.611f,-.91f);var endEast=Wing(.611f,.91f);
            endWest.y=endEast.y=0;
            Frieze(endWest,endEast,-2.32f,6.99f,Smoke,Wall,2.88f);
            if(near)Wayfinding();
            // Deep south gable, glazed station end and the rounded roof tip.
            var w=Wing(0,-slot);var r0=Wing(0,slot);
            Quad(V(r0.x,13.32f,r0.z),V(w.x,13.32f,w.z),w,r0,Marine,Wall);
            Drum(near?20:8,3.54f,3.54f,7.06f,14.71f,Smoke,Wall,-102.32f,158.22f);
            Drum(near?20:8,3.71f,3.71f,14.7f,15.09f,Light,Metal,-102.32f,158.22f);
            // The four short lateral galleries frame the two station entrances.
            Passage(P(-142.09f,77.84f),P(-63.86f,77.65f),4.63f,6.32f,10.79f);
            Passage(P(-136.35f,107.25f),P(-69.85f,107.21f),4.42f,6.33f,10.73f);
        }

        void Sign(Vector3 p,Vector3 axis,float y,float h,string label,int c){
            float spacing=.908f*h;
            for(int i=0;i<label.Length;i++){
                var q=p+axis*((i-(label.Length-1)*.5f)*spacing)+U*y;
                void Mark(float a,float b,float d,float e){
                    Rod(q+axis*(h*a)+U*(h*b),q+axis*(h*d)+U*(h*e),.073f*h,c,6);
                }
                switch(label[i]){
                    case 'C':Mark(.29f,1,-.29f,1);Mark(-.29f,1,-.29f,0);Mark(-.29f,0,.29f,0);break;
                      case 'H':Mark(-.29f,1,-.29f,0);Mark(-.29f,.5f,.29f,.5f);Mark(.29f,1,.29f,0);break;
                      case 'M':Mark(-.33f,0,-.33f,1);Mark(-.33f,1,0,.49f);Mark(0,.49f,.33f,1);Mark(.33f,1,.33f,0);break;
                    case 'L':Mark(-.27f,1,-.27f,0);Mark(-.27f,0,.31f,0);break;
                    case 'P':Mark(-.27f,0,-.27f,1);Mark(-.27f,1,.27f,1);Mark(.27f,1,.27f,.52f);Mark(.27f,.52f,-.27f,.52f);break;
                    case 'E':Mark(-.27f,0,-.27f,1);Mark(-.27f,1,.27f,1);Mark(-.27f,.5f,.21f,.5f);Mark(-.27f,0,.27f,0);break;
                    case 'N':Mark(-.31f,0,-.31f,1);Mark(-.31f,1,.31f,0);Mark(.31f,0,.31f,1);break;
                    case 'A':Mark(-.33f,0,0,1);Mark(0,1,.33f,0);Mark(-.21f,.36f,.21f,.36f);break;
                    case 'R':Mark(-.3f,0,-.3f,1);Mark(-.3f,1,.27f,1);Mark(.27f,1,.27f,.54f);Mark(.27f,.54f,-.3f,.54f);Mark(-.09f,.54f,.31f,0);break;
                    case 'I':Mark(0,0,0,1);break;
                    case 'T':Mark(0,0,0,1);Mark(-.34f,1,.34f,1);break;
                    case '2':Mark(-.28f,1,.28f,1);Mark(.28f,1,.28f,.62f);Mark(.28f,.62f,-.28f,0);Mark(-.28f,0,.31f,0);break;
                    case '3':Mark(-.28f,1,.28f,1);Mark(.28f,1,.28f,0);Mark(-.22f,.51f,.28f,.51f);Mark(-.28f,0,.28f,0);break;
                }
            }
        }
        void Wayfinding(){
            // Three signs use the right direction as seen from the apron,
            // the T2 north entrance and the eastern station forecourt.
            Slab(P(-122.4f,-44.77f),P(-87.6f,-44.77f),.79f,16.13f,23.89f,Ink);
            Sign(P(-105,-45.36f),E,17.32f,5.49f,"CPH",Shell);
            var axis=Rotate(E,TwoAngle);
            var point=Two(-62.54f,47.86f);
            Slab(point-axis*18.2f,point+axis*18.2f,.89f,9.52f,13.95f,Ink);
            Sign(point+Left(axis)*.68f,-axis,10.25f,2.89f,"TERMINAL 2",Studio);
            var a=Wing(.356f,1.02f);var b=Wing(.543f,1.02f);
            a.y=b.y=0;
            axis=(b-a).normalized;
            Slab(a,b,.83f,10.19f,14.53f,Ink);
            Sign((a+b)*.5f-Left(axis)*.63f,axis,10.87f,2.95f,"TERMINAL 3",WayYellow);
            for(int j=0;j<3;j++){
                var q=Vector3.Lerp(a,b,j*.5f);
                Rod(At(q,12.2f),At(q+Left(axis)*2.5f,12.2f),.207f,Iron,4);
            }
        }
        void Passage(Vector3 a,Vector3 b,float width,float lo,float hi){
            Slab(a,b,width,lo,lo+.43f,Alloy);
            Slab(a,b,width-.21f,lo+.43f,hi-.47f,Marine,Wall);
            Slab(a,b,width+.18f,hi-.47f,hi,Seam);
            var dir=(b-a).normalized;var n=Left(dir)*(width*.5f);
            Quad(At(a-n,lo),At(b-n,lo),At(b+n,lo),At(a+n,lo),Iron,Metal);
            if(!near)return;
            int bays=Mathf.Max(1,Mathf.CeilToInt((b-a).magnitude/4.94f));
            for(int j=0;j<bays;j++){
                var p=Vector3.Lerp(a,b,(j+.5f)/bays);
                Rod(At(p-n,lo),At(p-n,hi),.118f,Graphite,4);
                Rod(At(p+n,lo),At(p+n,hi),.118f,Graphite,4);
            }
        }
        void Station(){
            // The glazing covers the railway trench. Its two higher sections
            // leave room for the mapped service bridges and their traffic.
            foreach(var p in new[]{Rail5,Rail6,Rail7,Rail8,Rail9,Rail10}){
                bool high=p==Rail6||p==Rail9;
                float y=high?11.29f:6.81f;
                Soffit(p,y,Blue);Ribbon(p,y,y+.36f,Seam,Metal,high?Slate:StationGlass);
                if(!near)continue;
                for(int i=0;i<p.Count;i++){
                    var a=p.At(i);var b=p.At(p.Next(i));Rod(At(a,y+.39f),At(b,y+.39f),.112f,Alloy,4);
                }
            }
            var xset=new[]{-232f,-220f,-208f,-196f,-184f,-172f,-145f,-133f,-79f,-67f,-55f,-32f,-20f,-8f,4f,16f,28f};
            foreach(float x in xset){
                float z=93.08f+Mathf.Max(0,-x-170)*.069f+Mathf.Max(0,x+36)*.09f;
                for(int s=-1;s<=1;s+=2){
                    var a=V(x,-1.34f,z+s*2.41f);
                    var b=V(x,6.9f,z+s*6.54f);
                    Rod(a,b,.236f,Alloy,near?7:4);
                    if(near)Rod(V(x,.53f,z+s*3.24f),V(x,6.89f,z+s*2.31f),.129f,Seam,4);
                }
                if(near)for(int i=-1;i<=1;i++){
                    var q=V(x+i*3.31f,7.23f,z);
                    Rod(q-N*7.9f,q+N*7.9f,.097f,Graphite,4);
                }
            }
            foreach(float x in new[]{-168.14f,-152.27f,-54.28f,-36.82f})
                for(int s=-1;s<=1;s+=2)Rod(V(x,6.9f,94+s*6.7f),V(x,11.54f,94+s*6.7f),.207f,Alloy,5);
            foreach(var p in new[]{Porch2,Porch3,Porch4,TwoPorch}){
                Soffit(p,5.74f,Slate);Ribbon(p,5.74f,6.28f,Shell,Metal,StationGlass);
                for(int i=0;i<p.Count;i++){
                    var a=p.At(i);var b=p.At(p.Next(i));
                    var d=b-a;
                    if(d.magnitude<11||(p==TwoPorch&&d.magnitude<70))continue;
                    int bays=Mathf.CeilToInt(d.magnitude/13.21f);
                    for(int j=0;j<bays;j++){
                        var q=Vector3.Lerp(a,b,(j+.5f)/bays)-Left(d.normalized)*.68f;
                        Rod(At(q,-1.81f),At(q,5.88f),.183f,Alloy,near?7:4);
                        if(!near)continue;
                        Rod(At(q,3.86f),At(q+d.normalized*2.13f,5.79f),.119f,Seam,5);
                        Rod(At(q,3.86f),At(q-d.normalized*2.13f,5.79f),.119f,Seam,5);
                    }
                }
            }
            // Each arm crosses three parallel bus lanes. The four paired
            // struts stand on the two intermediate platforms.
            foreach(var q in new[]{P(-409.05f,82.06f),P(-407.01f,93.07f),P(-348.29f,69.05f),P(-346.11f,80.04f)}){
                Rod(At(q,-1.84f),At(q,5.87f),.337f,Concrete,near?8:4);
                var w=Rotate(E,TwoAngle)*3.69f;
                Rod(At(q,4.21f),At(q+w,5.88f),.178f,Light,5);
                Rod(At(q,4.21f),At(q-w,5.88f),.178f,Light,5);
            }
            // P7 has a through station on the upper level, with the train
            // shed continuing into the open on the north side.
            Soffit(Platform,5.31f,Iron);
            for(int i=0;i<3;i++){
                float h=5.31f+i*1.64f;
                ClipView(Platform,h,h+.38f,Light,Metal);
                ClipView(Platform,h+.38f,h+1.64f,Slate,Rib);
            }
            Ribbon(Platform,10.23f,10.76f,Alloy,Metal,Tar);

            var a1=P(-102.85f,150.7f);var b1=P(-116.59f,266.54f);
            var u=(b1-a1).normalized;var v=Left(u);
            for(int j=-1;j<=1;j+=2){
                var d=v*(j*9.13f);
                Slab(a1+d,b1+d,.47f,10.65f,17.42f,Marine,Wall);
                Slab(a1+d,b1+d,.78f,17.42f,17.92f,Shell,Metal);
                if(near)for(int i=0;i<30;i++){
                    var p=Vector3.Lerp(a1,b1,i/30f)+d;
                    Rod(At(p,10.28f),At(p,17.65f),.115f,Charcoal,4);
                }
            }
            Slab(a1,b1,18.58f,10.32f,10.86f,Slate);
            Slab(a1,b1,19.04f,17.42f,17.78f,StationGlass);
            for(int i=0;i<15;i++){
                var q=Vector3.Lerp(a1,b1,i/14f);
                Rod(At(q-v*9.57f,17.85f),At(q+v*9.57f,17.85f),.147f,Alloy,5);
                if(i==10||i==13)Rod(At(q,-2.78f),At(q,10.54f),.87f,Concrete,near?10:5);
            }
            if(near)for(int i=0;i<7;i++)Services(-137.31f,164.2f+i*7.7f,8.59f,4.31f,10.68f,.99f);
        }
        void Piers(){
            Hall(PlanWest,10.57f,Marine,Shell,Slate);
            Hall(PlanA,10.98f,Smoke,Seam,Zinc);
            Hall(PierB,12.89f,Ink,Alloy,Slate);
            Hall(PierC,14.34f,Smoke,Seam,Tar,true);
            Hall(EastHall,17.16f,Teal,Shell,Slate,true);
            Hall(PlanGo,12.38f,Marine,Alloy,Zinc);
            Hall(Join,10.82f,Blue,Seam,Zinc);
            // Small overlaps connect the two independently mapped west halls.
            Passage(P(-480.21f,-2.52f),P(-474.37f,-3.23f),8.12f,5.57f,9.89f);
            Passage(P(-626.5f,38.9f),P(-617.9f,29.1f),7.4f,5.61f,9.96f);
            // Roof monitors along the three passenger spines. The two runs
            // at C turn independently at the change of apron alignment.
            void Monitor(Vector3 from,Vector3 to,float y,float w){
                var n=Left((to-from).normalized);float length=(to-from).magnitude;
                Slab(from,to,w,y-.1f,y+.58f,Light);
                int count=Mathf.CeilToInt(length/10.78f);
                for(int i=0;i<count;i++){
                    var a=Vector3.Lerp(from,to,(i+.06f)/count);
                    var b=Vector3.Lerp(from,to,(i+.94f)/count);
                    var d=n*(w*.46f);
                    Roof(At(a-d,y+.56f),At(b-d,y+.56f),At(b,y+1.52f),At(a,y+1.52f),Ice);
                    Roof(At(a+d,y+.56f),At(b+d,y+.56f),At(b,y+1.52f),At(a,y+1.52f),StationGlass);
                    if(near)Rod(At(a,y+1.53f),At(b,y+1.53f),.093f,Seam,4);
                }
            }
            Monitor(P(-1098,65.8f),P(-834,81.4f),10.57f,3.94f);
            Monitor(P(-801,82),P(-647,50.65f),10.57f,4.53f);
            Monitor(P(-477,-23.84f),P(-562.54f,-154.1f),10.98f,3.38f);
            Monitor(P(-339.31f,-65.1f),P(-386,-281.18f),12.89f,3.71f);
            Monitor(P(-43.45f,-89.62f),P(-85.27f,-335.15f),14.34f,3.42f);
            Monitor(P(-80.31f,-382),P(-78.4f,-481),14.34f,3.73f);
            Monitor(P(238.61f,-144.41f),P(307.28f,-204.26f),17.16f,7.36f);
            Monitor(P(315.5f,-222.45f),P(317.67f,-296.71f),17.16f,6.35f);
            Monitor(P(269.1f,-334.51f),P(449.72f,-330.3f),12.38f,4.43f);
            // North-light roof of the wide east departure lounge.
            for(int i=-2;i<=2;i++){
                var p=P(295,-149)+Rotate(E*(i*13.14f),-.722f);
                var v=Rotate(N*13.38f,-.722f);
                Monitor(p-v,p+v,17.16f,6.01f);
            }
            // The open roof terrace and oval lantern above the junction of C.
            if(near){
                for(int i=0;i<5;i++){
                    Services(-42.74f+7.81f*i,-104.77f,5.16f,4.11f,14.31f,.89f,TwoAngle);
                    Services(-199.2f+i*21.93f,-69.58f-i*4.59f,12.67f,5.27f,13.1f,1.31f,TwoAngle);
                }
                for(int i=0;i<10;i++){
                    var q=P(-1091.31f+26.19f*i,77.29f+1.58f*i);
                    Services(q.x,q.z,11.49f,4.42f,10.55f,.86f,.06f);
                }
                for(int i=0;i<7;i++){
                    var p=P(281.4f+i*24.18f,-343.42f+i*.59f);
                    Services(p.x,p.z,9.28f,4.23f,12.35f,.94f,.023f);
                }
            }
            // Fixed covered links and independent swivelling terminal cabs.
            Passage(P(-72f,-569f),P(-52f,-586f),3.58f,5.45f,9.68f);
            Passage(P(18f,-96f),P(14f,-123f),3.58f,5.45f,9.68f);
            Passage(P(14f,-123f),P(24f,-127f),3.58f,5.45f,9.68f);
            Passage(P(66f,-107f),P(62f,-132f),3.58f,5.45f,9.68f);
            Passage(P(62f,-132f),P(73f,-136f),3.58f,5.45f,9.68f);
            Passage(P(113f,-117f),P(108f,-142f),3.58f,5.45f,9.68f);
            Passage(P(108f,-142f),P(119f,-144f),3.58f,5.45f,9.68f);
            Passage(P(159f,-111f),P(160f,-126f),3.58f,5.45f,9.68f);
            Passage(P(160f,-126f),P(155f,-151f),3.58f,5.45f,9.68f);
            Passage(P(155f,-151f),P(167f,-157f),3.58f,5.45f,9.68f);
            Passage(P(337f,-205f),P(358f,-186f),3.58f,5.45f,9.68f);
            Passage(P(358f,-186f),P(365f,-169f),3.58f,5.45f,9.68f);
            Passage(P(358f,-186f),P(388f,-186f),3.58f,5.45f,9.68f);
            Passage(P(342f,-275f),P(365f,-257f),3.58f,5.45f,9.68f);
            Passage(P(342f,-276f),P(390f,-276f),3.58f,5.45f,9.68f);
            Passage(P(304f,-232f),P(265f,-231f),3.58f,5.45f,9.68f);
            Passage(P(265f,-231f),P(264f,-250f),3.58f,5.45f,9.68f);
            Passage(P(275f,-231f),P(275f,-250f),3.58f,5.45f,9.68f);
            Passage(P(265f,-231f),P(264f,-222f),3.58f,5.45f,9.68f);
            Passage(P(307f,-305f),P(277f,-313f),3.58f,5.45f,9.68f);
            Passage(P(277f,-313f),P(247f,-320f),3.58f,5.45f,9.68f);
            Passage(P(-353.32f,-214.05f),P(-349.29f,-214.92f),3.58f,5.45f,9.68f);
            Passage(P(-363.91f,-271.27f),P(-360.65f,-272.05f),3.58f,5.45f,9.68f);
            Passage(P(-360.58f,-297.74f),P(-355.32f,-298.56f),3.58f,5.45f,9.68f);
            Passage(P(-370.65f,-313.95f),P(-368.27f,-317.7f),3.58f,5.45f,9.68f);
            Passage(P(-386.66f,-249.32f),P(-400.53f,-246.54f),3.58f,5.45f,9.68f);
            Passage(P(-376.76f,-202.29f),P(-390.49f,-199.63f),3.58f,5.45f,9.68f);
            Passage(P(-367.07f,-155.87f),P(-380.98f,-152.69f),3.58f,5.45f,9.68f);
            Passage(P(-356.95f,-107.81f),P(-370.93f,-105.19f),3.58f,5.45f,9.68f);
            Jet(P(-498.42f,-35.39f),P(-534f,-35f),true,false); // A4
            Jet(P(-533.69f,-88.19f),P(-555f,-77f),true,false); // A6
            Jet(P(-547.58f,-111.31f),P(-570f,-104f),true,false); // A8
            Jet(P(-506.45f,-94.64f),P(-491f,-78f),false,true); // A7
            Jet(P(-526.11f,-124.93f),P(-509f,-111f),false,true); // A9
            Jet(P(-547.62f,-146.21f),P(-529f,-145f),false,true); // A11
            Jet(P(-545.2f,-188.4f),P(-551f,-208f),false,true); // A12
            Jet(P(-589.59f,-159.43f),P(-593f,-178f),false,true); // A14
            Jet(P(-621.15f,-138.76f),P(-625f,-155f),false,true); // A15
            Jet(P(-652.02f,-118.55f),P(-665f,-130f),false,true); // A17
            Jet(P(-34.41f,-188.64f),P(-16f,-201f),false,true); // C27
            Jet(P(-96.47f,-222.65f),P(-109f,-242f),true,false); // C28
            Jet(P(-55.66f,-272.37f),P(-39f,-260f),true,false); // C29
            Jet(P(-104.85f,-288.93f),P(-126f,-306f),true,false); // C30
            Jet(P(-108.24f,-343.85f),P(-125f,-365f),true,false); // C32
            Jet(P(-68.01f,-349.07f),P(-48f,-332f),true,false); // C33
            Jet(P(-102.07f,-401f),P(-118f,-414f),true,false); // C34
            Jet(P(-68.42f,-412.01f),P(-45f,-402f),false,true); // C35
            Jet(P(-91.71f,-482.99f),P(-110f,-501f),true,false); // C36
            Jet(P(-57.58f,-477.99f),P(-35f,-485f),true,false); // C37
            Jet(P(-52f,-586f),P(-35f,-570f),true,false); // C39
            Jet(P(24f,-127f),P(45f,-131f),true,true); // D1
            Jet(P(73f,-136f),P(89f,-146f),true,false); // D2
            Jet(P(119f,-144f),P(138f,-155f),true,false); // D3
            Jet(P(167f,-157f),P(185f,-168f),true,false); // D4
            Jet(P(264f,-222f),P(240f,-229f),true,false); // E20
            Jet(P(264f,-250f),P(247f,-263f),true,false); // E22
            Jet(P(275f,-250f),P(259f,-278f),true,false); // E24
            Jet(P(365f,-169f),P(385f,-140f),true,false); // E27
            Jet(P(388f,-186f),P(409f,-176f),true,false); // E29
            Jet(P(365f,-257f),P(382f,-233f),true,false); // E33
            Jet(P(390f,-276f),P(412f,-270f),true,false); // E35
            Jet(P(247f,-320f),P(224f,-337f),true,false); // E36
            Jet(P(-349.29f,-214.92f),P(-339.08f,-201.43f),true,false); // w1417495333
            Jet(P(-360.65f,-272.05f),P(-346.02f,-255f),true,false); // w1417495334
            Jet(P(-355.32f,-298.56f),P(-350.78f,-317.34f),true,false); // w1417495335
            Jet(P(-368.27f,-317.7f),P(-369.42f,-335.49f),true,false); // w1417495336
            Jet(P(-400.53f,-246.54f),P(-414.93f,-261.4f),true,false); // w1417495337
            Jet(P(-390.49f,-199.63f),P(-404.99f,-219.43f),true,false); // w1417495338
            Jet(P(-380.98f,-152.69f),P(-389.71f,-175.35f),true,false); // w1417495339
            Jet(P(-370.93f,-105.19f),P(-384.12f,-133.09f),true,false); // w1417495340
        }
        void Jet(Vector3 root,Vector3 end,bool support,bool crossing){
            var d=(end-root).normalized;var n=Left(d);
            float az=Mathf.Atan2(d.z,d.x);
            int sections=near?12:6;
            if(support)Drum(sections,1.1f,1.23f,-2.3f,5.94f,Concrete,Stone,root.x,root.z);
            Drum(sections,2.01f,2.01f,5.32f,9.29f,Smoke,Wall,root.x,root.z);
            Drum(sections,2.18f,2.18f,9.26f,9.69f,JetWhite,Metal,root.x,root.z);
            float low=crossing?5.25f:3.63f;
            float Height(float s)=>5.65f+(low-5.65f)*s;
            var a=At(root,Height(0));var b=At(end,low);
            int count=near?3:1;
            for(int i=0;i<count;i++){
                var p=Vector3.Lerp(a,b,i/(float)count);var q=Vector3.Lerp(a,b,(i+1f)/count);
                var v=n*(1.47f-i*.094f);
                var u=U*(3.1f-i*.12f);
                Quad(p-v,q-v,q+v,p+v,Iron,Metal);
                Roof(p-v+u,p+v+u,q+v+u,q-v+u,JetWhite);
                for(int j=-1;j<=1;j+=2){
                    var f=j>0?p+v:q-v;var g=j>0?q+v:p-v;
                    var y=U*.81f;var m1=u-U*.53f;
                    Quad(f,g,g+y,f+y,Seam,Metal);
                    Quad(f+y,g+y,g+m1,f+m1,i==2?Marine:Smoke,Wall);
                    Quad(f+m1,g+m1,g+u,f+u,Light,Metal);
                    if(!near)continue;
                    int bays=Mathf.CeilToInt((q-p).magnitude/2.4f);
                    for(int k=0;k<bays;k++){
                        var h=Vector3.Lerp(f,g,(k+.29f)/bays);
                        Rod(h+y,h+m1,.075f,JetWhite,4);
                    }
                    Rod(g,g+u,.13f,JetWhite,4);
                }
            }
            Drum(sections,1.86f,1.86f,low-.1f,low+3.02f,JetWhite,Metal,end.x,end.z);
            var nose=end+d*1.63f;
            Box(1.43f,3.47f,low-.06f,low+2.82f,Graphite,Rib,nose.x,nose.z,az);
            var leg=Vector3.Lerp(root,end,.8f);
            Rod(At(leg,.18f),At(leg,Height(.8f)+.21f),.391f,Alloy,near?8:4);
            if(!near)return;
            for(int j=-1;j<=1;j+=2){
                var v0=At(leg+n*(j*1.12f),.46f);
                Rod(v0-n*.24f,v0+n*.24f,.478f,Charcoal,9);
                Rod(At(leg+n*(j*.68f),.52f),At(leg+n*(j*.68f),Height(.8f)+.14f),.158f,WayYellow,6);
            }
            Rod(At(leg-n*1.13f,.52f),At(leg+n*1.13f,.52f),.22f,Alloy,5);
            Box(1.73f,1.54f,low+2.97f,low+3.53f,Seam,Metal,end.x,end.z,az);
            Rod(At(nose,low+2.89f),At(nose,low+3.3f),.146f,Amber,6);
        }
        // Tower Syd. The windscreen is broad on the runway side, with its
        // narrow return looking southeast. The cab overhangs the slipform stem.
        void Tower(){
            Soffit(Atc,4.06f,Iron);Ribbon(Atc,4.06f,4.63f,Shell,Stone,Slate);
            int segments=near?36:15;
            Drum(segments,5.32f,4.69f,-2.89f,59.29f,Concrete,Stone);
            Vector3[] Cab(float size,float y){
                var a=new Vector3[segments];
                for(int i=0;i<segments;i++){
                    float t=-2*Mathf.PI*i/segments;
                    float r=size*(1-.104f*Mathf.Sin(3*t));
                    var q=V(Mathf.Cos(t)*r*1.18f,y,Mathf.Sin(t)*r+3.74f);
                    a[i]=Rotate(q,.61f);
                }
                return a;
            }
            var bottom=Cab(7.31f,53.62f);var mid=Cab(7.94f,61.65f);
            var pane=Cab(8.12f,62.1f);var lip=Cab(9.01f,70.86f);
            Loft(bottom,mid,Graphite,Wall,false);
            for(int i=0;i<segments;i++){
                int k=(i+1)%segments;
                m.Tri(World(At(P(-2.13f,3.05f),53.62f)),World(bottom[k]),World(bottom[i]),Iron,Metal);
                if(!near)continue;
                Rod(bottom[i],mid[i],.069f,Alloy,5);
                Rod(pane[i],lip[i],.096f,Charcoal,4);
            }
            Loft(mid,Cab(8.47f,61.91f),Seam,Metal);
            Loft(pane,lip,Smoke,Window,false);
            Loft(Cab(8.1f,61.85f),pane,Charcoal,Metal,false);
            Loft(lip,Cab(9.07f,71.62f),Charcoal,Metal);
            Loft(Cab(8.96f,71.62f),Cab(8.69f,72),Alloy,Metal);
            if(!near)return;
            for(int j=0;j<17;j++){
                float h=4.74f+j*2.89f,r=5.32f-.63f*(h+2.89f)/62.18f+.019f;
                Loft(Ring(segments,r,h),Ring(segments,r,h+.066f),Alloy,Metal,false);
            }
            for(int i=0;i<segments;i++){
                int k=(i+1)%segments;
                var a=Vector3.Lerp(pane[i],lip[i],.272f);
                var b=Vector3.Lerp(pane[k],lip[k],.272f);
                Rod(a,b,.084f,Iron,4);
                Rod(At(mid[i],.72f),At(mid[k],.72f),.057f,Seam,4);
                if(i%2==0)Rod(mid[i],At(mid[i],.72f),.047f,Seam,4);
            }
            for(int j=0;j<4;j++)Services(-14.73f+j*13.64f,10.24f,7.52f,4.56f,4.59f,.76f,-.024f);
        }
        // The relocated 1939 terminal. Preserve the light well in the west
        // curve, the small angled rooftop control room and the wavy canopy.
        void Lauritzen(){
            const float angle=-.31415927f;
            Vector3 Old(float x,float z)=>Rotate(P(x,z),angle);
            var p=PlanHistoric;
            Soffit(p,4.18f,Concrete);
            ClipView(p,4.18f,5.84f,Shell,Stone);
            ClipView(p,5.84f,7.39f,Green,Window);
            ClipView(p,7.39f,8.54f,Shell,Stone);
            Ribbon(p,8.54f,8.81f,Teal,Metal,Seam);
            for(int i=0;i<p.Count;i++){
                var a=p.At(i);var b=p.At(p.Next(i));var n=Left((b-a).normalized);
                if(i<p.Outer){
                    Skin(a,b,-2.5f,1.32f,Shell,Stone);
                    Skin(a,b,1.32f,2.98f,Green,Window);
                    Skin(a,b,2.98f,4.18f,Shell,Stone);
                }
                if(!near)continue;
                int bays=Mathf.CeilToInt((b-a).magnitude/2.94f);
                for(int k=0;k<bays;k++){
                    var q=Vector3.Lerp(a,b,(k+.4f)/bays)+n*.035f;
                    Rod(At(q,1.22f),At(q,3.09f),.077f,Light,4);
                    Rod(At(q,5.74f),At(q,7.48f),.074f,Light,4);
                }
                if((b-a).magnitude>8)Rails(a,b,8.77f,Shell,true);
            }
            var c=Old(-9.84f,-15.31f);
            Box(18.64f,6.94f,3.66f,4.02f,Shell,Metal,c.x,c.z,angle);
            for(int j=-1;j<=1;j+=2){
                var q=Old(-9.84f+j*3.48f,-17.55f);
                Rod(At(q,-1.56f),At(q,3.82f),.188f,Shell,near?8:4);
            }
            Slab(Old(-32,13.71f),Old(31,13.71f),4.32f,3.67f,4.01f,Teal);
            int sheets=near?56:28;
            for(int j=0;j<sheets;j++){
                float a=j/(float)sheets,b=(j+1f)/sheets;
                Vector3 Curve(float t,float z)=>At(Old(-21.17f+25.9f*t,z),9.39f-.37f*Mathf.Cos(14*t*Mathf.PI));
                var u=Curve(a,-12.67f);var v=Curve(b,-12.67f);
                Roof(u,v,Curve(b,12.43f),Curve(a,12.43f),Shell);
                Quad(v,u,At(u,-.26f),At(v,-.26f),Alloy,Metal);
            }
            var cab=Old(-34.7f,6.87f);
            Box(12.94f,11.51f,8.78f,9.59f,Shell,Stone,cab.x,cab.z,angle);
            var q1=cab+Rotate(N*.81f,angle);
            Loft(Rect(12.55f,11.17f,9.55f,cab.x,cab.z,angle),Rect(13.99f,12.89f,12.75f,q1.x,q1.z,angle),Blue,Window);
            Box(14.36f,13.06f,12.68f,13.31f,Shell,Metal,q1.x,q1.z,angle);
            var pole=Old(13.6f,10.09f);
            Rod(At(pole,8.76f),At(pole,15.18f),.091f,Alloy,6);
            for(int j=0;j<5;j++){
                var a=At(pole-E*(.62f*j),15.01f-.16f*j);
                Rod(a,a-E*.62f-U*.16f,.289f-j*.034f,(j&1)==0?0xc34d43:Shell,near?9:5);
            }
        }
        // r12750718. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanWest=new Plan(77,83,83,new int[]{
            -116518, 3103, -116548, 3393, -116928, 3393, -117018, 3423, -117038, 3533, -114308, 6573, -112958, 6623,
            -112978, 7433, -110648, 7583, -110678, 8003, -83058, 9713, -83028, 9223, -82368, 9263, -82168, 9523, -81898,
            9713, -81528, 9873, -80968, 9893, -80638, 9743, -80198, 10683, -63168, 7073, -63028, 5123, -62438, 4963,
            -62068, 4713, -61818, 4413, -61638, 4003, -61628, 3483, -62478, 2373, -62958, 2303, -63498, 2413, -63888,
            2763, -64168, 3473, -64178, 3873, -64918, 4063, -65258, 2793, -73538, 4533, -73578, 5093, -73418, 5863,
            -74628, 6123, -74778, 5343, -74968, 4863, -80528, 6023, -80528, 6583, -80348, 7353, -80678, 7433, -81138,
            7313, -81388, 7313, -81908, 7533, -82068, 7693, -82208, 7713, -82298, 7703, -82268, 7303, -82178, 7303,
            -82148, 6813, -88268, 6483, -88268, 7243, -89298, 7183, -89288, 6873, -89198, 6883, -89168, 6403, -111298,
            5073, -111328, 5613, -111238, 5623, -111278, 6203, -111568, 6183, -111538, 5773, -112508, 5713, -112278, 2033,
            -113048, 1983, -112978, 883, -112738, 893, -112688, -17, -118428, -367, -118488, 613, -118288, 623, -118338,
            1583, -131728, 793, -131808, 2203, -115538, 3193, -113028, 3343, -113098, 5703, -113308, 5683, -115188, 3563,
            -115568, 3533
        },new int[]{
            1, 77, 0, 5, 81, 82, 77, 1, 82, 4, 2, 3, 82, 4, 5, 63, 7, 8, 55, 9, 10, 12, 13, 14, 17, 15, 16, 36, 18, 19,
            31, 22, 23, 25, 23, 24, 30, 26, 27, 29, 27, 28, 27, 29, 30, 32, 33, 34, 34, 35, 36, 40, 38, 39, 42, 40, 41,
            46, 44, 45, 44, 46, 47, 50, 51, 52, 50, 53, 54, 56, 57, 58, 61, 59, 60, 63, 64, 65, 78, 66, 67, 68, 69, 70,
            73, 71, 72, 74, 75, 76, 67, 77, 78, 4, 82, 1, 2, 4, 1, 54, 10, 11, 15, 17, 14, 32, 19, 20, 22, 31, 21, 26, 30,
            25, 25, 30, 31, 32, 34, 36, 40, 37, 38, 44, 47, 43, 53, 50, 52, 8, 58, 59, 71, 68, 70, 74, 76, 0, 81, 5, 80,
            9, 55, 8, 47, 14, 17, 21, 31, 20, 23, 25, 31, 18, 36, 37, 40, 42, 37, 11, 50, 54, 8, 59, 61, 71, 73, 68, 73,
            74, 0, 6, 80, 5, 49, 12, 48, 18, 42, 17, 20, 31, 32, 47, 17, 43, 50, 11, 49, 8, 61, 62, 77, 68, 73, 77, 73, 0,
            80, 6, 79, 19, 32, 36, 18, 37, 42, 10, 54, 55, 58, 8, 56, 68, 77, 67, 65, 79, 6, 43, 17, 42, 63, 8, 62, 66,
            78, 65, 14, 47, 12, 79, 65, 78, 12, 47, 48, 63, 65, 6, 12, 49, 11, 7, 63, 6, 56, 8, 55
        });
        // r21036257. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanC=new Plan(71,71,71,new int[]{
            -10981, -31190, -9781, -31380, -9491, -29030, -10651, -28870, -10241, -26540, -8181, -26800, -7611, -23230,
            -9741, -22920, -9351, -20210, -8131, -20400, -7761, -17970, -8981, -17770, -8631, -15810, -6771, -16120,
            -6601, -13740, -5461, -7860, -771, -8880, -2091, -17750, -3251, -17590, -3721, -20750, -4541, -20620, -4701,
            -21910, -4861, -21900, -5051, -23370, -5961, -23220, -6061, -24120, -6701, -24380, -6921, -25920, -6701,
            -26360, -5461, -26570, -5851, -29040, -6891, -28870, -7151, -30630, -7961, -30500, -8601, -34590, -6671,
            -34930, -7061, -37470, -7041, -38650, -6891, -38650, -6771, -44950, -5811, -44940, -5741, -48750, -6601,
            -48760, -6891, -50110, -6441, -51670, -5601, -51660, -5651, -54230, -7301, -54310, -7001, -57100, -6291,
            -57550, -6411, -57780, -5181, -58570, -5271, -58780, -7971, -57140, -8241, -54310, -9071, -54320, -9071,
            -51680, -8211, -51630, -7931, -50200, -8291, -48800, -9161, -48810, -9321, -40360, -10201, -40370, -10241,
            -38510, -9351, -38490, -9391, -37820, -9801, -37760, -9361, -34820, -10851, -34610, -10661, -33020, -11211,
            -32920
        },new int[]{
            2, 3, 4, 9, 7, 8, 10, 11, 12, 16, 14, 15, 18, 16, 17, 18, 19, 20, 20, 21, 22, 22, 23, 24, 24, 25, 26, 31, 29,
            30, 31, 32, 33, 34, 35, 36, 61, 38, 39, 42, 40, 41, 44, 45, 46, 48, 49, 50, 50, 51, 52, 54, 55, 56, 39, 60,
            61, 64, 62, 63, 65, 66, 67, 67, 68, 69, 69, 70, 0, 2, 4, 5, 7, 9, 6, 10, 12, 13, 16, 18, 14, 9, 22, 24, 29,
            31, 28, 64, 37, 61, 40, 42, 39, 44, 46, 47, 50, 52, 53, 54, 56, 57, 60, 39, 59, 62, 64, 61, 34, 65, 67, 1, 69,
            0, 31, 2, 5, 18, 10, 13, 14, 18, 13, 22, 9, 20, 5, 28, 31, 38, 61, 37, 59, 42, 43, 57, 44, 47, 48, 50, 53, 43,
            57, 58, 37, 65, 36, 34, 69, 1, 10, 20, 9, 10, 18, 20, 2, 31, 33, 59, 39, 42, 47, 48, 53, 57, 47, 54, 36, 65,
            34, 2, 33, 1, 9, 24, 6, 28, 5, 27, 57, 43, 44, 54, 47, 53, 27, 6, 26, 6, 24, 26, 59, 43, 58, 6, 27, 5, 65, 37,
            64, 34, 1, 33, 69, 34, 67
        });
        // r21036258. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanT3=new Plan(78,78,78,new int[]{
            -18430, 4030, -13770, 3040, -12850, 7550, -14210, 7570, -14200, 8020, -12290, 8020, -11760, 10480, -13610,
            10490, -13600, 10950, -11680, 10930, -10670, 15590, -10520, 15830, -10220, 15870, -9950, 15800, -9780, 15650,
            -8940, 10930, -7010, 10940, -6990, 10480, -8840, 10430, -8340, 7960, -6420, 8000, -6400, 7540, -8240, 7490,
            -7270, 2520, -2470, 1530, -2800, -250, -500, -760, -720, -1830, 20250, -6210, 19160, -11760, 16000, -11170,
            15760, -12350, 15330, -12260, 15300, -12440, 16170, -12620, 15670, -15080, 16760, -15650, 16650, -15870,
            15360, -15190, 15850, -12820, 15000, -12620, 15080, -12200, 13480, -11860, 13360, -12320, 11410, -11910,
            10950, -14140, 11740, -14580, 11790, -14240, 12110, -14320, 11990, -14930, 11690, -14860, 10650, -14280,
            11160, -11860, 10960, -11820, 11070, -11380, 8850, -10910, 8760, -11350, 6730, -10930, 6270, -13130, 7150,
            -13620, 7220, -13270, 7520, -13330, 7400, -13960, 7090, -13890, 5970, -13270, 6450, -10880, 6310, -10840,
            6410, -10410, 4400, -9990, 4280, -10430, 2020, -9960, 1570, -12170, 2420, -12620, 2360, -12910, 1260, -12310,
            1810, -9430, -5460, -7860, -20250, -4960
        },new int[]{
            2, 3, 4, 6, 7, 8, 12, 10, 11, 10, 12, 13, 10, 15, 9, 18, 16, 17, 22, 20, 21, 23, 24, 25, 25, 26, 27, 30, 28,
            29, 30, 31, 32, 35, 36, 37, 42, 43, 44, 46, 47, 48, 46, 49, 50, 52, 53, 54, 55, 56, 57, 59, 60, 61, 59, 62,
            63, 65, 66, 67, 68, 69, 70, 71, 72, 73, 1, 77, 0, 2, 4, 5, 6, 8, 9, 14, 10, 13, 16, 18, 15, 20, 22, 19, 68,
            27, 67, 54, 28, 30, 35, 37, 38, 49, 46, 48, 62, 59, 61, 71, 73, 74, 77, 1, 76, 22, 2, 5, 15, 10, 14, 6, 15,
            18, 1, 22, 23, 41, 30, 32, 39, 35, 38, 45, 46, 50, 58, 59, 63, 70, 71, 74, 22, 1, 2, 15, 6, 9, 5, 18, 19, 35,
            39, 34, 45, 50, 51, 58, 63, 64, 70, 74, 75, 1, 23, 76, 18, 5, 6, 33, 34, 39, 52, 45, 51, 65, 58, 64, 68, 70,
            75, 22, 5, 19, 33, 39, 40, 45, 52, 44, 58, 65, 57, 27, 76, 25, 25, 76, 23, 41, 33, 40, 54, 44, 52, 67, 57, 65,
            76, 27, 75, 33, 41, 32, 44, 54, 42, 57, 67, 55, 75, 27, 68, 42, 30, 41, 28, 55, 27, 55, 67, 27, 54, 30, 42,
            55, 28, 54
        });
        // r2956891. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanHistoric=new Plan(40,44,44,new int[]{
            -5080, 1730, -4820, 1640, -4550, 2470, -4840, 2730, -3780, 3640, -3460, 3750, -3120, 3710, -2830, 3530, -2600,
            3150, -2190, 3010, -2100, 2900, -2000, 2630, -2030, 1950, 2520, 470, 2680, 700, 3120, 550, 3130, 270, 5360,
            -460, 5110, -1210, 5500, -1340, 4870, -3260, 4940, -3280, 4790, -3750, 3960, -3480, 4080, -3110, 4390, -3210,
            4490, -2890, 4180, -2790, 4740, -1090, 4240, -930, 4070, -1460, 2270, -870, 1920, -1950, -820, -1060, -850,
            -1460, -950, -1530, -1990, -1180, -2010, -1080, -1770, -750, -5500, 470, -3180, 1110, -2950, 1820, -3890,
            2130, -4120, 1410
        },new int[]{
            42, 1, 2, 1, 42, 43, 2, 3, 4, 4, 5, 6, 4, 7, 8, 8, 9, 10, 41, 11, 12, 13, 14, 15, 28, 17, 18, 26, 19, 20, 20,
            21, 22, 25, 23, 24, 26, 27, 28, 29, 30, 31, 31, 32, 33, 33, 34, 35, 38, 36, 37, 1, 39, 0, 4, 42, 2, 7, 4, 6,
            11, 8, 10, 13, 15, 16, 25, 20, 22, 23, 25, 22, 38, 35, 36, 43, 39, 1, 4, 8, 42, 11, 41, 8, 29, 17, 28, 26, 20,
            25, 35, 38, 33, 40, 39, 43, 42, 8, 41, 17, 29, 16, 19, 26, 18, 12, 38, 40, 39, 40, 38, 40, 41, 12, 18, 26, 28,
            38, 12, 33, 31, 16, 29, 13, 33, 12, 16, 31, 13, 33, 13, 31
        });
        // w242422294. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanA=new Plan(61,61,61,new int[]{
            -66378, -10511, -65968, -10261, -65698, -10421, -65598, -10251, -65178, -9971, -57658, -14831, -57368, -14651,
            -56978, -14911, -56288, -14471, -55768, -13741, -55648, -13731, -55408, -13881, -53918, -11551, -54758,
            -11131, -53298, -8701, -52418, -9271, -51308, -7531, -52158, -6981, -50678, -4701, -49818, -5261, -49288,
            -4431, -50088, -3941, -48648, -1591, -47808, -2131, -47328, -1411, -46728, -1531, -47318, -2471, -47208,
            -2531, -47188, -2471, -46988, -2521, -47198, -3661, -48088, -5051, -48778, -4611, -51318, -8571, -50438,
            -9141, -51648, -11031, -52578, -10451, -53228, -11481, -52328, -12051, -53798, -14351, -54718, -13761, -54978,
            -14171, -54748, -14321, -54718, -14541, -55168, -15361, -55278, -16031, -54878, -16281, -54958, -16691,
            -52678, -18151, -52738, -18641, -52848, -18831, -52618, -18981, -52688, -19481, -52928, -19871, -56448,
            -17591, -56328, -16901, -56258, -16791, -57298, -16121, -57338, -16201, -57938, -16611, -66628, -10921
        },new int[]{
            0, 1, 2, 2, 3, 4, 5, 6, 7, 11, 9, 10, 36, 13, 14, 16, 17, 18, 20, 21, 22, 26, 24, 25, 27, 28, 29, 32, 30, 31,
            15, 34, 35, 12, 38, 39, 41, 42, 43, 45, 46, 47, 50, 48, 49, 50, 51, 52, 50, 53, 54, 47, 55, 56, 57, 58, 59, 2,
            60, 0, 2, 4, 5, 9, 11, 8, 36, 14, 15, 16, 18, 19, 20, 22, 23, 24, 26, 23, 30, 27, 29, 15, 35, 36, 12, 39, 40,
            41, 43, 44, 48, 50, 47, 53, 50, 52, 60, 2, 59, 59, 2, 5, 19, 33, 16, 20, 32, 19, 30, 23, 26, 30, 26, 27, 37,
            12, 36, 12, 40, 11, 47, 56, 45, 47, 50, 54, 59, 5, 57, 23, 32, 20, 23, 30, 32, 55, 47, 54, 7, 57, 5, 33, 19,
            32, 7, 45, 56, 57, 7, 56, 16, 33, 15, 45, 7, 44, 44, 7, 8, 34, 15, 33, 44, 8, 41, 13, 36, 12, 11, 41, 8, 38,
            12, 37, 41, 11, 40
        });
        // w242422295. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanB=new Plan(66,66,66,new int[]{
            -39870, -24453, -38620, -24703, -37690, -20303, -38980, -20063, -39110, -19863, -38890, -19753, -37630,
            -19993, -36720, -15643, -38010, -15373, -38100, -15273, -37930, -15033, -36640, -15293, -35720, -10913,
            -37000, -10673, -37140, -10443, -36950, -10323, -35660, -10593, -34480, -4993, -32960, -5303, -34720, -14093,
            -33870, -14263, -34540, -17633, -35450, -17443, -35940, -19863, -35030, -20023, -35310, -21303, -34950,
            -21373, -34930, -21493, -34830, -21613, -35040, -21643, -35370, -21583, -35780, -23493, -36660, -23303,
            -37110, -25573, -36130, -25743, -36390, -27123, -36080, -27153, -35940, -27253, -36080, -27413, -36450,
            -27373, -36620, -28183, -36190, -28863, -36080, -29163, -36030, -29593, -35630, -29593, -35430, -29773,
            -35650, -29913, -36080, -29913, -36140, -30283, -36420, -30733, -36810, -31233, -36920, -31303, -36700,
            -31703, -36960, -31763, -37140, -31443, -37420, -31613, -38290, -31693, -38980, -31523, -39520, -31123,
            -39980, -30323, -40040, -29873, -39990, -29303, -39550, -29133, -38680, -25003, -39940, -24743, -40080, -24583
        },new int[]{
            5, 3, 4, 2, 5, 6, 10, 8, 9, 7, 10, 11, 15, 13, 14, 13, 15, 16, 16, 17, 18, 19, 20, 21, 23, 24, 25, 29, 26, 27,
            27, 28, 29, 30, 31, 32, 33, 34, 35, 38, 36, 37, 35, 38, 39, 47, 42, 43, 46, 44, 45, 43, 46, 47, 47, 48, 49,
            49, 50, 51, 51, 52, 53, 54, 55, 56, 62, 57, 58, 62, 59, 60, 60, 61, 62, 0, 64, 65, 63, 0, 1, 5, 2, 3, 10, 7,
            8, 13, 16, 12, 16, 18, 19, 19, 21, 22, 26, 29, 25, 38, 35, 36, 42, 47, 41, 46, 43, 44, 62, 51, 54, 51, 53, 54,
            57, 62, 56, 59, 62, 58, 0, 63, 64, 22, 11, 19, 12, 16, 19, 25, 29, 30, 33, 35, 39, 62, 47, 49, 51, 62, 49, 56,
            62, 54, 32, 1, 2, 11, 22, 7, 11, 12, 19, 2, 25, 30, 62, 39, 40, 47, 62, 41, 39, 63, 33, 7, 22, 6, 2, 30, 32,
            41, 62, 40, 33, 63, 1, 23, 6, 22, 2, 23, 25, 63, 39, 62, 23, 2, 6, 1, 32, 33
        });
        // w242422297. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanGo=new Plan(4,4,4,new int[]{
            26501, -31938, 45471, -31508, 46521, -34548, 25521, -35018
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w242422307. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanLink=new Plan(10,10,10,new int[]{
            -61628, 3480, -52268, 1550, -52188, 1960, -48038, 1100, -48088, 850, -47718, 770, -47958, -410, -48278, -340,
            -48328, -580, -62478, 2370
        },new int[]{
            4, 2, 3, 7, 5, 6, 1, 8, 9, 9, 0, 1, 2, 4, 1, 5, 7, 4, 8, 1, 7, 1, 4, 7
        });
        // w616277328. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanE=new Plan(61,61,61,new int[]{
            23892, -11619, 25612, -13209, 28062, -10489, 34432, -16099, 32062, -18789, 33812, -20429, 35652, -18359,
            36282, -16679, 36552, -16759, 35942, -18449, 38852, -18489, 38862, -18809, 36022, -18749, 34212, -20809,
            34402, -27399, 36422, -25599, 36612, -25849, 34802, -27449, 39052, -27479, 39032, -27759, 34412, -27779,
            34422, -28059, 35412, -28059, 35472, -29519, 36802, -29499, 36842, -31729, 35302, -31749, 35252, -30329,
            33572, -30399, 33672, -30929, 34422, -31769, 33722, -31779, 32962, -30899, 32832, -30419, 31872, -30459,
            31882, -30689, 30302, -30719, 27812, -31499, 24742, -32129, 24692, -31849, 27652, -31229, 30232, -30419,
            30452, -30409, 30252, -23559, 27672, -23619, 27702, -24979, 27372, -24989, 27332, -23369, 26592, -23389,
            26612, -25049, 26312, -25059, 26272, -22439, 26182, -22439, 26192, -22139, 26562, -22149, 26562, -22779,
            28692, -22769, 28692, -23019, 30232, -22999, 30212, -22669, 21192, -14679
        },new int[]{
            4, 2, 3, 9, 7, 8, 12, 10, 11, 17, 15, 16, 17, 18, 19, 21, 22, 23, 27, 24, 25, 25, 26, 27, 29, 30, 31, 28, 32,
            33, 42, 35, 36, 40, 37, 38, 38, 39, 40, 36, 41, 42, 44, 45, 46, 48, 49, 50, 51, 52, 53, 51, 54, 55, 47, 56,
            57, 1, 60, 0, 2, 4, 1, 7, 9, 6, 10, 12, 9, 15, 17, 14, 17, 19, 20, 24, 27, 23, 32, 29, 31, 41, 37, 40, 44, 46,
            47, 48, 50, 51, 54, 51, 53, 60, 1, 59, 59, 4, 5, 12, 6, 9, 5, 12, 13, 14, 17, 20, 28, 23, 27, 29, 32, 28, 37,
            41, 36, 57, 44, 47, 48, 51, 55, 4, 59, 1, 12, 5, 6, 21, 34, 20, 23, 28, 21, 35, 42, 34, 47, 48, 55, 13, 59, 5,
            43, 13, 14, 33, 21, 28, 14, 42, 43, 56, 47, 55, 59, 13, 58, 34, 21, 33, 42, 14, 34, 44, 57, 43, 20, 34, 14,
            43, 57, 58, 13, 43, 58
        });
        // w702120960. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PlanT2=new Plan(16,16,16,new int[]{
            -47674, 824, -47814, 854, -46464, 7534, -30274, 4264, -29854, 6334, -18434, 4024, -20244, -4956, -17444,
            -5526, -17634, -6466, -29964, -3976, -29694, -2626, -31954, -2166, -32604, -5376, -45734, -2716, -45544,
            -1776, -48124, -1246
        },new int[]{
            0, 1, 2, 3, 4, 5, 6, 7, 8, 6, 9, 10, 14, 12, 13, 14, 15, 0, 14, 2, 3, 10, 5, 6, 9, 6, 8, 12, 14, 11, 2, 14, 0,
            5, 10, 3, 11, 14, 3, 3, 10, 11
        });
        // w1464154864. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Concourse=new Plan(12,12,12,new int[]{
            -17632, -6469, -17600, -6308, -17442, -5524, -5463, -7858, -5761, -9390, -6606, -13737, -24192, -10319,
            -23681, -7688, -24130, -7600, -23803, -5922, -23371, -6006, -23240, -5337
        },new int[]{
            3, 1, 2, 1, 3, 4, 0, 6, 7, 10, 8, 9, 10, 11, 0, 1, 4, 0, 6, 0, 5, 8, 10, 7, 5, 0, 4, 0, 7, 10
        });
        // w233835155. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Turn=new Plan(24,24,24,new int[]{
            -61605, 3689, -61637, 4003, -61814, 4414, -62069, 4712, -62435, 4965, -61883, 7714, -61548, 7780, -55029,
            6427, -54895, 7073, -54997, 7254, -55231, 7670, -55264, 8464, -55122, 8950, -54861, 9396, -54507, 9742,
            -53935, 10035, -53202, 10103, -52509, 9956, -52568, 9677, -47688, 8644, -48350, 5521, -53109, 6528, -53227,
            5969, -54049, 2089
        },new int[]{
            6, 4, 5, 2, 7, 1, 11, 9, 10, 18, 11, 12, 15, 18, 14, 18, 15, 16, 16, 17, 18, 21, 19, 20, 0, 7, 23, 7, 0, 1, 4,
            6, 3, 13, 18, 12, 14, 18, 13, 19, 21, 18, 23, 7, 22, 3, 6, 2, 11, 18, 21, 11, 21, 9, 7, 2, 6, 9, 21, 8, 22, 7,
            21, 8, 21, 7
        });
        // w690194124. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Join=new Plan(8,8,8,new int[]{
            20605, -11111, 22388, -13351, 22124, -13633, 21860, -13914, 20158, -11878, 19163, -11758, 19236, -11350,
            19323, -10857
        },new int[]{
            4, 1, 2, 2, 3, 4, 4, 5, 6, 6, 7, 0, 1, 4, 0, 4, 6, 0
        });
        // w28134507. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Platform=new Plan(17,17,17,new int[]{
            -11698, 22239, -11538, 22256, -11043, 22305, -10693, 22335, -10637, 22348, -10505, 22364, -9232, 22519, -7099,
            22781, -6205, 15819, -6143, 15337, -9565, 14938, -9657, 14940, -10800, 14972, -15077, 15475, -14971, 17535,
            -14797, 20936, -14760, 21903
        },new int[]{
            5, 11, 3, 3, 4, 5, 6, 7, 8, 8, 9, 10, 0, 12, 14, 12, 13, 14, 15, 16, 0, 12, 3, 11, 10, 5, 6, 6, 8, 10, 1, 12,
            0, 14, 15, 0, 11, 5, 10, 2, 12, 1, 3, 12, 2
        });
        // w148886117. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Metro=new Plan(6,6,6,new int[]{
            -12038, 26633, -11118, 26742, -10637, 22348, -10693, 22335, -11043, 22305, -11538, 22256
        },new int[]{
            4, 1, 2, 2, 3, 4, 4, 5, 0, 1, 4, 0
        });
        // w1080247627. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan TwoPorch=new Plan(13,13,13,new int[]{
            -33929, 8874, -34559, 5757, -33141, 5470, -32381, 5316, -32454, 4954, -45621, 7618, -45536, 8043, -41667,
            7260, -41047, 10322, -40048, 10121, -40675, 7021, -35550, 5985, -34925, 9076
        },new int[]{
            4, 2, 3, 10, 4, 5, 5, 6, 7, 7, 8, 9, 11, 12, 0, 4, 1, 2, 7, 9, 10, 11, 0, 1, 5, 7, 10, 4, 11, 1, 4, 10, 11
        });
        // w1165610105. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Rail5=new Plan(8,8,8,new int[]{
            -21654, 10479, -19096, 10274, -16676, 10135, -16749, 8520, -18730, 8644, -21398, 8841, -24453, 9229, -24263,
            10735
        },new int[]{
            4, 2, 3, 6, 0, 5, 0, 6, 7, 2, 4, 1, 1, 5, 0, 5, 1, 4
        });
        // w1165610106. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Rail6=new Plan(4,4,4,new int[]{
            -15295, 10084, -15368, 8491, -16749, 8520, -16676, 10135
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1165610107. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Rail7=new Plan(4,4,4,new int[]{
            -11858, 10025, -12204, 8407, -15368, 8491, -15295, 10084
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1165610108. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Rail8=new Plan(8,8,8,new int[]{
            1660, 8889, -335, 8758, -3602, 8571, -3670, 10227, -1205, 10343, 1280, 10503, 3577, 10761, 3787, 9109
        },new int[]{
            4, 1, 2, 2, 3, 4, 0, 6, 7, 5, 1, 4, 6, 0, 5, 1, 5, 0
        });
        // w1165610109. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Rail9=new Plan(4,4,4,new int[]{
            -3602, 8571, -5330, 8500, -5397, 10157, -3670, 10227
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w1165610110. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Rail10=new Plan(4,4,4,new int[]{
            -5330, 8500, -8430, 8410, -8779, 10117, -5397, 10157
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1165610102. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Porch2=new Plan(4,4,4,new int[]{
            -21671, 5940, -21791, 5389, -23457, 5749, -23338, 6299
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1165610103. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Porch3=new Plan(4,4,4,new int[]{
            -19029, 5385, -19147, 4834, -20814, 5194, -20695, 5745
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w1165610104. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Porch4=new Plan(4,4,4,new int[]{
            -16726, 4903, -16845, 4352, -18512, 4711, -18393, 5263
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w288759993. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Atc=new Plan(4,4,4,new int[]{
            3615, 1691, 3572, -140, -2191, -3, -2147, 1829
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // r21036258 main hall. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Processor=new Plan(28,28,28,new int[]{
            -18430, 4030, -13770, 3040, -7270, 2520, -2470, 1530, -2800, -250, -500, -760, -720, -1830, 20250, -6210,
            19160, -11760, 16000, -11170, 15760, -12350, 15330, -12260, 13480, -11860, 13360, -12320, 11410, -11910,
            10960, -11820, 11070, -11380, 8850, -10910, 8760, -11350, 6730, -10930, 6310, -10840, 6410, -10410, 4400,
            -9990, 4280, -10430, 2020, -9960, 1810, -9430, -5460, -7860, -20250, -4960
        },new int[]{
            4, 2, 3, 4, 5, 6, 9, 7, 8, 9, 10, 11, 12, 13, 14, 14, 15, 16, 17, 18, 19, 19, 20, 21, 22, 23, 24, 1, 27, 0,
            26, 2, 4, 16, 9, 12, 9, 11, 12, 12, 14, 16, 17, 19, 21, 22, 24, 25, 27, 1, 26, 25, 6, 22, 9, 16, 7, 7, 16, 17,
            6, 26, 4, 2, 26, 1, 21, 6, 17, 7, 17, 6, 26, 6, 25, 22, 6, 21
        });
        // w616277328 pier halls. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan EastHall=new Plan(26,26,26,new int[]{
            23892, -11619, 25612, -13209, 28062, -10489, 34432, -16099, 32062, -18789, 33812, -20429, 34212, -20809,
            34402, -27399, 34412, -27779, 34422, -28059, 35412, -28059, 35472, -29519, 36802, -29499, 36842, -31729,
            35302, -31749, 35252, -30329, 33572, -30399, 32832, -30419, 31872, -30459, 31882, -30689, 30302, -30719,
            30452, -30409, 30252, -23559, 30232, -22999, 30212, -22669, 21192, -14679
        },new int[]{
            4, 2, 3, 22, 6, 7, 18, 7, 8, 9, 10, 11, 15, 12, 13, 13, 14, 15, 9, 16, 17, 21, 19, 20, 1, 25, 0, 2, 4, 1, 24,
            6, 23, 12, 15, 11, 19, 21, 18, 25, 1, 24, 6, 24, 5, 16, 11, 15, 7, 21, 22, 4, 24, 1, 11, 16, 9, 21, 7, 18, 5,
            24, 4, 18, 9, 17, 6, 22, 23, 9, 18, 8
        });
        // w242422295 pier hall. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PierB=new Plan(42,42,42,new int[]{
            -37690, -20303, -37630, -19993, -36720, -15643, -36640, -15293, -35720, -10913, -35660, -10593, -34480, -4993,
            -32960, -5303, -34720, -14093, -33870, -14263, -34540, -17633, -35450, -17443, -35940, -19863, -35030, -20023,
            -35310, -21303, -35370, -21583, -35780, -23493, -36660, -23303, -37110, -25573, -36130, -25743, -36390,
            -27123, -36450, -27373, -36620, -28183, -36190, -28863, -36080, -29163, -36030, -29593, -36080, -29913,
            -36140, -30283, -36420, -30733, -36810, -31233, -36920, -31303, -37140, -31443, -37420, -31613, -38290,
            -31693, -38980, -31523, -39520, -31123, -39980, -30323, -40040, -29873, -39990, -29303, -39550, -29133,
            -38680, -25003, -38620, -24703
        },new int[]{
            11, 2, 3, 7, 5, 6, 5, 7, 8, 8, 9, 10, 12, 13, 14, 17, 15, 16, 18, 19, 20, 26, 23, 24, 24, 25, 26, 26, 27, 28,
            28, 29, 30, 33, 31, 32, 35, 39, 34, 39, 36, 37, 39, 37, 38, 1, 12, 0, 2, 11, 1, 5, 8, 4, 8, 10, 11, 0, 14, 15,
            18, 20, 21, 39, 26, 28, 39, 28, 30, 39, 31, 33, 36, 39, 35, 8, 3, 4, 3, 8, 11, 0, 15, 17, 39, 21, 22, 26, 39,
            23, 34, 39, 33, 12, 1, 11, 41, 18, 40, 23, 39, 22, 31, 39, 30, 14, 0, 12, 40, 21, 39, 0, 17, 41, 21, 40, 18,
            18, 41, 17
        });
        // r21036257 main pier. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PierC=new Plan(67,67,67,new int[]{
            -10981, -31190, -9781, -31380, -9491, -29030, -10651, -28870, -10241, -26540, -8181, -26800, -7611, -23230,
            -9741, -22920, -9351, -20210, -8131, -20400, -7761, -17970, -8981, -17770, -8631, -15810, -6771, -16120,
            -6601, -13740, -5461, -7860, -771, -8880, -2091, -17750, -3251, -17590, -3721, -20750, -4541, -20620, -4701,
            -21910, -4861, -21900, -5051, -23370, -5961, -23220, -6061, -24120, -6701, -24380, -6921, -25920, -6701,
            -26360, -5461, -26570, -5851, -29040, -6891, -28870, -7151, -30630, -7961, -30500, -8601, -34590, -6671,
            -34930, -7061, -37470, -7041, -38650, -6891, -38650, -6771, -44950, -5811, -44940, -5741, -48750, -6601,
            -48760, -6891, -50110, -6441, -51670, -5601, -51660, -5651, -54230, -7301, -54310, -7001, -57100, -7971,
            -57140, -8241, -54310, -9071, -54320, -9071, -51680, -8211, -51630, -7931, -50200, -8291, -48800, -9161,
            -48810, -9321, -40360, -10201, -40370, -10241, -38510, -9351, -38490, -9391, -37820, -9801, -37760, -9361,
            -34820, -10851, -34610, -10661, -33020, -11211, -32920
        },new int[]{
            2, 3, 4, 9, 7, 8, 10, 11, 12, 16, 14, 15, 18, 16, 17, 18, 19, 20, 20, 21, 22, 22, 23, 24, 24, 25, 26, 31, 29,
            30, 31, 32, 33, 34, 35, 36, 57, 38, 39, 42, 40, 41, 44, 45, 46, 47, 48, 49, 50, 51, 52, 39, 56, 57, 60, 58,
            59, 61, 62, 63, 63, 64, 65, 65, 66, 0, 2, 4, 5, 7, 9, 6, 10, 12, 13, 16, 18, 14, 9, 22, 24, 29, 31, 28, 61,
            37, 60, 40, 42, 39, 44, 46, 47, 47, 49, 50, 50, 52, 53, 56, 39, 55, 58, 60, 57, 34, 61, 63, 1, 65, 0, 31, 2,
            5, 18, 10, 13, 14, 18, 13, 22, 9, 20, 5, 28, 31, 38, 57, 37, 55, 43, 54, 53, 44, 47, 47, 50, 53, 37, 57, 60,
            34, 65, 1, 10, 20, 9, 10, 18, 20, 2, 31, 33, 43, 55, 42, 44, 53, 43, 36, 61, 34, 2, 33, 1, 9, 24, 6, 28, 5,
            27, 43, 53, 54, 27, 6, 26, 6, 24, 26, 42, 55, 39, 6, 27, 5, 37, 61, 36, 34, 1, 33, 65, 34, 63
        });
        // r21036258 main hall recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth0=new Plan(30,30,30,new int[]{
            -7302, 2297, -6200, 2070, -6200, -1700, -923, -1700, -986, -2004, 19986, -6385, 18982, -11498, 15824, -10908,
            15585, -12083, 15074, -11974, 15058, -11891, 14790, -11711, 14473, -11773, 14431, -11835, 13317, -11594,
            13196, -12056, 11236, -11646, 11345, -11208, 8675, -10643, 8585, -11084, 6581, -10668, 6681, -10237, 4239,
            -9726, 4119, -10167, 2185, -9764, 1975, -9235, -5415, -7640, -19985, -4783, -18255, 3763, -13802, 2817
        },new int[]{
            0, 1, 2, 2, 3, 4, 7, 5, 6, 10, 8, 9, 12, 13, 14, 17, 15, 16, 21, 19, 20, 22, 23, 24, 29, 27, 28, 29, 0, 2, 17,
            5, 7, 8, 10, 7, 7, 12, 14, 15, 17, 14, 19, 21, 18, 22, 24, 25, 27, 2, 26, 27, 29, 2, 12, 7, 11, 7, 10, 11, 7,
            14, 17, 26, 4, 25, 4, 26, 2, 5, 17, 18, 5, 18, 4, 25, 4, 22, 21, 4, 18, 22, 4, 21
        });
        // w702120960 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth1=new Plan(22,22,22,new int[]{
            -46288, 7269, -30098, 3999, -29678, 6069, -18699, 3848, -20509, -5132, -17709, -5702, -17810, -6201, -29699,
            -3800, -29429, -2450, -32130, -1901, -32780, -5111, -39623, -3725, -39633, -3659, -39896, -3471, -40215,
            -3524, -40265, -3594, -45347, -2565, -45441, -2399, -45279, -1601, -47856, -1071, -47406, 997, -47549, 1027
        },new int[]{
            1, 2, 3, 4, 5, 6, 4, 7, 8, 12, 10, 11, 18, 15, 16, 16, 17, 18, 18, 19, 20, 20, 21, 0, 8, 3, 4, 7, 4, 6, 10,
            12, 9, 15, 18, 14, 18, 20, 0, 3, 8, 1, 9, 12, 13, 14, 18, 13, 9, 1, 8, 0, 13, 18, 13, 1, 9, 1, 13, 0
        });
        // w242422307 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth2=new Plan(13,13,13,new int[]{
            -52167, 1399, -52087, 1808, -48188, 1000, -48238, 752, -47869, 672, -48058, -257, -48377, -187, -48427, -429,
            -56370, 1227, -56625, 1385, -56860, 1330, -62253, 2454, -61575, 3338
        },new int[]{
            3, 1, 2, 6, 4, 5, 0, 7, 8, 12, 10, 11, 9, 12, 0, 1, 3, 0, 4, 6, 3, 0, 8, 9, 10, 12, 9, 0, 3, 6, 7, 0, 6
        });
        // w233835155 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth3=new Plan(33,33,33,new int[]{
            -61512, 4036, -61704, 4482, -61983, 4808, -62293, 5022, -61774, 7605, -61549, 7649, -55570, 6409, -55349,
            6152, -55060, 6006, -54754, 6107, -54608, 6396, -54709, 6702, -54816, 6826, -54760, 7094, -55104, 7706,
            -55135, 8448, -55004, 8899, -54759, 9316, -54431, 9637, -53899, 9910, -53210, 9974, -52661, 9857, -52720,
            9578, -47840, 8545, -48449, 5673, -53208, 6680, -53276, 6359, -53389, 6359, -53617, 6130, -53617, 5807,
            -53431, 5621, -54148, 2241, -61487, 3795
        },new int[]{
            5, 3, 4, 32, 6, 7, 11, 12, 13, 25, 14, 15, 22, 16, 17, 22, 19, 20, 22, 20, 21, 25, 23, 24, 25, 26, 27, 8, 30,
            31, 6, 32, 0, 3, 5, 2, 6, 1, 5, 25, 11, 13, 22, 15, 16, 19, 22, 18, 23, 25, 22, 10, 28, 9, 7, 31, 32, 6, 0, 1,
            2, 5, 1, 25, 15, 22, 18, 22, 17, 28, 10, 27, 30, 8, 29, 31, 7, 8, 14, 25, 13, 9, 29, 8, 11, 25, 27, 29, 9, 28,
            11, 27, 10
        });
        // w1464154864 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth4=new Plan(10,10,10,new int[]{
            -17455, -6734, -17266, -5788, -5727, -8036, -6784, -13473, -23928, -10141, -23417, -7510, -23866, -7422,
            -23625, -6186, -23193, -6270, -23063, -5602
        },new int[]{
            0, 1, 2, 0, 3, 4, 8, 6, 7, 8, 9, 0, 3, 0, 2, 6, 8, 5, 0, 4, 5, 5, 8, 0
        });
        // w242422297 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth5=new Plan(4,4,4,new int[]{
            45312, -31737, 46208, -34330, 25831, -34786, 26667, -32159
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth6=new Plan(10,10,10,new int[]{
            -9670, -31527, -9349, -28920, -10502, -28761, -10136, -26682, -8602, -26876, -9418, -34683, -10709, -34501,
            -10520, -32916, -11068, -32816, -10871, -31337
        },new int[]{
            1, 2, 3, 5, 6, 7, 7, 8, 9, 1, 3, 4, 0, 7, 9, 0, 1, 4, 7, 0, 5, 0, 4, 5
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth7=new Plan(5,5,5,new int[]{
            -9596, -22812, -9243, -20356, -8024, -20546, -7762, -18829, -8199, -23015
        },new int[]{
            0, 1, 2, 2, 3, 4, 4, 0, 2
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth8=new Plan(4,4,4,new int[]{
            -8832, -17665, -8527, -15957, -7480, -16131, -7661, -17857
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth9=new Plan(5,5,5,new int[]{
            -6474, -13757, -5360, -8013, -915, -8980, -1853, -15280, -6531, -14561
        },new int[]{
            0, 1, 2, 0, 3, 4, 3, 0, 2
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth10=new Plan(13,13,13,new int[]{
            -2169, -17401, -2625, -17547, -3359, -17446, -3416, -17827, -4467, -18200, -4638, -18314, -6506, -20371,
            -6612, -20594, -8029, -30359, -8068, -30353, -8215, -31292, -6557, -15411, -1977, -16115
        },new int[]{
            12, 1, 2, 2, 3, 4, 7, 8, 9, 9, 10, 11, 1, 12, 0, 11, 4, 5, 7, 9, 11, 12, 2, 11, 6, 7, 11, 4, 11, 2, 5, 6, 11
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth11=new Plan(11,11,11,new int[]{
            -3829, -20603, -4652, -20473, -4813, -21775, -4973, -21765, -5161, -23222, -6073, -23072, -6180, -24030,
            -6263, -24064, -5795, -20843, -4085, -18960, -3556, -18773
        },new int[]{
            1, 2, 3, 3, 4, 5, 5, 6, 7, 0, 9, 10, 9, 0, 1, 8, 3, 5, 5, 7, 8, 9, 1, 8, 3, 8, 1
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth12=new Plan(4,4,4,new int[]{
            -5607, -26675, -5957, -28893, -6940, -28733, -6617, -26504
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth13=new Plan(6,6,6,new int[]{
            -6817, -35034, -7189, -37461, -7185, -37699, -8027, -37477, -8061, -36622, -7829, -34856
        },new int[]{
            1, 2, 3, 0, 4, 5, 4, 0, 1, 4, 1, 3
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth14=new Plan(18,18,18,new int[]{
            -5871, -48624, -6705, -48633, -7023, -50115, -6537, -51799, -5732, -51790, -5777, -54108, -7443, -54189,
            -7143, -56978, -7855, -57007, -8125, -54181, -8943, -54190, -8943, -51801, -8104, -51752, -7800, -50196,
            -8192, -48671, -9035, -48681, -9080, -46288, -5915, -46273
        },new int[]{
            3, 4, 5, 6, 7, 8, 9, 10, 11, 14, 15, 16, 1, 17, 0, 3, 5, 6, 6, 8, 9, 9, 11, 12, 14, 17, 1, 12, 3, 6, 6, 9, 12,
            17, 14, 16, 3, 12, 2, 2, 14, 1, 13, 2, 12, 14, 2, 13
        });
        // r21036257 main pier recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth15=new Plan(8,8,8,new int[]{
            -9188, -40610, -8868, -37551, -8857, -37827, -8763, -38076, -8538, -38219, -7172, -38581, -7045, -45435,
            -9096, -45444
        },new int[]{
            0, 1, 2, 0, 5, 6, 6, 7, 0, 0, 2, 3, 5, 0, 4, 4, 0, 3
        });
        // w242422295 pier hall recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth16=new Plan(27,27,27,new int[]{
            -39439, -29227, -35248, -9262, -33945, -9567, -34871, -14193, -34020, -14363, -34640, -17481, -35550, -17291,
            -36092, -19966, -35184, -20126, -35878, -23341, -36760, -23150, -37261, -25677, -36280, -25847, -36756,
            -28208, -36305, -28920, -36205, -29193, -36159, -29590, -36262, -30237, -36525, -30660, -36897, -31137,
            -37461, -31488, -38280, -31564, -38924, -31405, -39422, -31036, -39856, -30281, -39911, -29870, -39869, -29394
        },new int[]{
            3, 1, 2, 3, 4, 5, 7, 8, 9, 11, 12, 13, 16, 14, 15, 18, 16, 17, 20, 0, 19, 0, 20, 21, 0, 22, 23, 0, 24, 25, 25,
            26, 0, 6, 1, 3, 3, 5, 6, 7, 9, 10, 0, 16, 18, 19, 0, 18, 24, 0, 23, 7, 1, 6, 0, 7, 10, 16, 0, 14, 22, 0, 21,
            1, 7, 0, 14, 0, 13, 0, 10, 11, 13, 0, 11
        });
        // w242422295 pier hall recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth17=new Plan(4,4,4,new int[]{
            -34381, -5144, -33111, -5403, -33779, -8739, -35074, -8436
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w242422294 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth18=new Plan(73,73,73,new int[]{
            -65967, -10410, -65653, -10597, -65503, -10341, -65177, -10124, -57659, -14983, -57379, -14809, -56980,
            -15064, -56892, -15008, -56808, -15023, -56544, -14836, -56535, -14781, -56198, -14566, -55698, -13864,
            -55368, -14057, -53734, -11500, -54577, -11078, -53256, -8880, -52379, -9449, -51132, -7493, -51981, -6943,
            -50640, -4878, -49780, -5439, -49110, -4390, -49912, -3899, -48607, -1769, -47771, -2307, -47269, -1553,
            -46935, -1620, -47499, -2518, -47153, -2707, -47319, -3613, -48127, -4874, -48817, -4434, -51495, -8609,
            -51152, -8831, -52254, -10502, -52618, -10275, -53404, -11521, -53066, -11735, -54461, -13774, -54757, -13584,
            -55154, -14209, -54867, -14396, -54851, -14516, -55291, -15319, -55418, -16094, -55315, -16159, -55345,
            -16347, -55155, -16608, -55074, -16621, -55100, -16752, -52815, -18215, -52862, -18599, -53020, -18872,
            -52756, -19044, -52811, -19437, -52968, -19692, -55574, -18004, -55544, -17811, -55734, -17550, -56053,
            -17500, -56195, -17603, -56197, -17148, -56230, -17085, -56206, -16948, -56082, -16752, -57349, -15936,
            -57438, -16114, -57576, -16209, -58062, -16377, -66454, -10882, -66355, -10719, -66125, -10507
        },new int[]{
            1, 2, 3, 4, 5, 6, 6, 7, 8, 9, 10, 11, 11, 12, 13, 36, 15, 16, 18, 19, 20, 25, 23, 24, 28, 26, 27, 28, 29, 30,
            30, 31, 32, 17, 34, 35, 14, 38, 39, 41, 42, 43, 45, 46, 47, 48, 49, 50, 53, 51, 52, 53, 54, 55, 53, 56, 57,
            60, 61, 62, 62, 63, 64, 66, 67, 68, 1, 69, 70, 1, 71, 72, 72, 0, 1, 1, 3, 4, 41, 11, 13, 36, 16, 17, 18, 20,
            21, 23, 25, 22, 26, 28, 25, 25, 30, 32, 17, 35, 36, 14, 39, 40, 41, 43, 44, 65, 48, 50, 57, 51, 53, 56, 53,
            55, 59, 60, 62, 62, 64, 65, 4, 68, 69, 71, 1, 70, 11, 44, 9, 18, 33, 17, 33, 21, 32, 32, 22, 25, 30, 25, 28,
            37, 14, 36, 14, 40, 13, 8, 45, 65, 58, 51, 57, 59, 62, 65, 4, 69, 1, 22, 32, 21, 51, 58, 50, 47, 65, 45, 68,
            4, 66, 21, 33, 18, 59, 50, 58, 6, 66, 4, 34, 17, 33, 65, 50, 59, 8, 66, 6, 15, 36, 14, 48, 65, 47, 66, 8, 65,
            38, 14, 37, 9, 45, 8, 45, 9, 44, 13, 40, 41, 11, 41, 44
        });
        // r12750718 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth19=new Plan(95,101,101,new int[]{
            -114249, 6447, -112827, 6500, -112847, 7313, -110511, 7464, -110541, 7883, -83178, 9577, -83148, 9087, -82302,
            9139, -82078, 9430, -81835, 9601, -81499, 9746, -80994, 9764, -80576, 9574, -80125, 10537, -63289, 6968,
            -63149, 5023, -62492, 4845, -62155, 4617, -61928, 4345, -61765, 3975, -61757, 3525, -62548, 2492, -62954,
            2433, -63438, 2531, -63772, 2831, -63620, 3057, -63682, 3374, -63951, 3554, -64043, 3572, -64052, 3973,
            -65009, 4218, -65135, 3747, -65344, 3706, -65523, 3437, -65460, 3120, -65327, 3031, -65350, 2943, -73417,
            4638, -73423, 4728, -73349, 4742, -73168, 5010, -73229, 5327, -73378, 5428, -73267, 5961, -74729, 6276,
            -74834, 5726, -75005, 5693, -75186, 5426, -75126, 5109, -75033, 5046, -75047, 5010, -80400, 6127, -80400,
            6214, -80213, 6307, -80109, 6613, -80253, 6903, -80316, 6924, -80194, 7447, -80679, 7565, -81154, 7441,
            -81362, 7441, -81835, 7641, -82008, 7814, -82206, 7842, -82435, 7817, -82387, 7175, -82299, 7175, -82284,
            6934, -88140, 6618, -88140, 7379, -89430, 7304, -89411, 6730, -89318, 6741, -89304, 6523, -111177, 5208,
            -111193, 5499, -111102, 5509, -111159, 6340, -111705, 6302, -111675, 5893, -112644, 5833, -112414, 2152,
            -113184, 2102, -113098, 750, -112859, 760, -112823, 103, -118308, -231, -118352, 492, -118154, 502, -118217,
            1718, -131607, 928, -131673, 2083, -116377, 2983, -116433, 3521, -116877, 3521, -112896, 3223, -112974, 5843,
            -113370, 5806, -115250, 3687, -115707, 3650, -115655, 3058
        },new int[]{
            78, 2, 3, 70, 4, 5, 62, 8, 9, 12, 10, 11, 43, 13, 14, 18, 26, 17, 26, 18, 19, 25, 21, 22, 25, 22, 23, 23, 24,
            25, 27, 28, 29, 30, 31, 32, 34, 35, 36, 39, 37, 38, 41, 42, 43, 44, 45, 46, 48, 49, 50, 53, 51, 52, 55, 56,
            57, 61, 59, 60, 59, 61, 62, 65, 66, 67, 65, 68, 69, 71, 72, 73, 76, 74, 75, 78, 79, 80, 83, 84, 85, 88, 86,
            87, 89, 90, 91, 93, 100, 92, 0, 98, 99, 100, 93, 99, 93, 94, 0, 69, 5, 6, 10, 12, 9, 30, 14, 15, 17, 26, 16,
            26, 21, 25, 21, 26, 20, 26, 27, 29, 34, 39, 33, 37, 34, 36, 40, 41, 43, 48, 53, 47, 51, 48, 50, 54, 55, 57,
            59, 62, 58, 68, 65, 67, 74, 71, 73, 86, 83, 85, 89, 91, 92, 82, 100, 95, 0, 99, 93, 97, 0, 1, 4, 70, 3, 62, 9,
            12, 26, 15, 16, 20, 26, 19, 39, 34, 37, 53, 48, 51, 6, 65, 69, 74, 76, 71, 86, 88, 83, 88, 89, 92, 98, 0, 97,
            64, 7, 63, 44, 13, 43, 15, 26, 29, 40, 33, 39, 54, 47, 53, 65, 6, 64, 3, 71, 76, 100, 83, 88, 100, 88, 92, 96,
            97, 1, 30, 15, 29, 43, 33, 40, 47, 54, 46, 5, 69, 70, 3, 76, 77, 83, 100, 82, 80, 96, 1, 14, 30, 43, 33, 43,
            32, 46, 54, 44, 78, 3, 77, 81, 82, 95, 32, 43, 30, 44, 54, 57, 80, 81, 95, 57, 13, 44, 62, 12, 58, 96, 80, 95,
            13, 57, 12, 78, 80, 1, 58, 12, 57, 2, 78, 1, 8, 62, 7, 71, 3, 70, 7, 62, 63, 7, 64, 6
        });
        // w616277328 pier halls recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth20=new Plan(28,28,28,new int[]{
            25627, -13529, 26496, -12564, 26571, -12590, 26862, -12450, 26968, -12145, 26935, -12076, 28080, -10805,
            34114, -16119, 33017, -17364, 32895, -17339, 32625, -17515, 32558, -17831, 32578, -17862, 31749, -18804,
            33990, -20908, 34205, -28284, 35196, -28284, 35256, -29747, 36581, -29727, 36613, -31507, 35519, -31521,
            35469, -30095, 31637, -30244, 31647, -30468, 30664, -30487, 30431, -22562, 21509, -14659, 23908, -11941
        },new int[]{
            0, 1, 2, 4, 5, 6, 9, 7, 8, 11, 12, 13, 25, 15, 22, 15, 16, 17, 21, 18, 19, 19, 20, 21, 22, 23, 24, 0, 26, 27,
            0, 2, 3, 3, 4, 6, 7, 9, 6, 10, 11, 13, 18, 21, 17, 22, 24, 25, 26, 0, 25, 3, 6, 9, 22, 17, 21, 13, 0, 3, 3, 9,
            10, 17, 22, 15, 3, 10, 13, 15, 25, 14, 0, 13, 25, 14, 25, 13
        });
        // w28134507 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth21=new Plan(16,16,16,new int[]{
            -14636, 21788, -7210, 22638, -6286, 15449, -9571, 15066, -10791, 15100, -14943, 15588, -14864, 17130, -14610,
            17318, -14562, 17638, -14754, 17897, -14824, 17908, -14688, 20549, -14464, 20676, -14378, 20988, -14537,
            21269, -14655, 21301
        },new int[]{
            3, 1, 2, 1, 3, 4, 7, 5, 6, 9, 10, 11, 14, 15, 0, 12, 1, 4, 5, 7, 4, 12, 9, 11, 13, 14, 0, 4, 7, 8, 9, 12, 8,
            1, 13, 0, 4, 8, 12, 1, 12, 13
        });
        // r2956891 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth22=new Plan(39,43,43,new int[]{
            -4763, 1526, -4447, 2498, -4705, 2729, -3735, 3561, -3450, 3659, -3150, 3624, -2895, 3466, -2659, 3076, -2243,
            2934, -2178, 2855, -2090, 2616, -2122, 1886, 2555, 365, 2715, 594, 3033, 486, 3043, 205, 5247, -517, 4997,
            -1266, 5388, -1396, 4757, -3320, 4827, -3340, 4732, -3638, 4072, -3423, 4137, -3222, 4448, -3322, 4601, -2832,
            4293, -2733, 4853, -1033, 4182, -818, 4013, -1348, 2213, -758, 1863, -1838, -900, -940, -936, -1411, -964,
            -1431, -1913, -1112, -1626, -703, -5387, 527, -5024, 1616, -2838, 1877, -3947, 2243, -4232, 1352, -3123, 998
        },new int[]{
            40, 0, 1, 0, 40, 41, 1, 2, 3, 3, 4, 5, 3, 7, 40, 7, 8, 9, 39, 10, 11, 12, 13, 14, 25, 18, 19, 19, 20, 21, 24,
            22, 23, 17, 26, 27, 28, 29, 30, 30, 31, 32, 32, 33, 34, 34, 35, 36, 0, 37, 38, 3, 40, 1, 6, 3, 5, 10, 7, 9,
            12, 14, 15, 22, 24, 21, 32, 34, 36, 41, 37, 0, 7, 3, 6, 10, 39, 7, 30, 12, 15, 19, 21, 24, 11, 36, 42, 42, 37,
            41, 40, 7, 39, 28, 15, 16, 19, 24, 25, 37, 42, 36, 42, 39, 11, 18, 25, 17, 36, 11, 32, 32, 11, 12, 26, 17, 25,
            12, 30, 32, 16, 17, 27, 15, 28, 30, 16, 27, 28
        });
        // w288759993 recessed base. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plinth23=new Plan(4,4,4,new int[]{
            3485, -49, -2100, 84, -2060, 1738, 3524, 1604
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        static readonly Plan[] Footprints={
            PlanWest, PlanC, PlanT3, PlanA, PlanB, PlanGo, PlanLink, PlanE, PlanT2, Concourse, Turn, Join, Platform,
            Metro, TwoPorch, Rail5, Rail6, Rail7, Rail8, Rail9, Rail10, Porch2, Porch3, Porch4
        };
    }
}
