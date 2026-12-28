using UnityEngine;

namespace ReCivil {
    // Amsterdam Airport Schiphol. Centre tower, historic tower, Plaza and piers A–H.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalEHAM : Form {
        public const double Lat=52.3092501,Lon=4.7616196;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalEHAM(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var ams=new TerminalEHAM(target,origin,radians,detail);
            ams.Centre();
            ams.Plaza();
            ams.Piers();
            ams.NewPier();
            ams.Control();
        }
        public static bool Covers(float east,float north){
            if(east< -620||east>856||north< -846||north>564)return false;
            foreach(var plan in Footprints)if(plan.Has(east,north))return true;
            return false;
        }
        const int Studio=0xf1eedf,Graphite=0x263743,Navy=0x17455f,Sea=0x588a9f,
            Sky=0x9bc6d2,Grass=0x777647,Kelp=0x589782,GoldLine=0xf0b932,Deck=0x777f82;
        static readonly Vector3 E=Vector3.right,N=Vector3.forward;
        static readonly Vector3 U=Vector3.up;
        static Vector3 P(float x,float z)=>V(x,0,z);
        static Vector3 Left(Vector3 v)=>V(-v.z,0,v.x);
        static Vector3 At(Vector3 p,float h)=>p+U*h;

        sealed class Plan{
            internal readonly int Outer;
            internal readonly int[] P,Top;
            internal int Count=>P.Length/2;
            internal Plan(int outer,int[] p,int[] triangles){Outer=outer;P=p;Top=triangles;}
            internal Vector3 At(int i,float y=0)=>V(P[i*2]*.01f,y,P[2*i+1]*.01f);
            internal int Next(int i)=>i==Outer-1?0:i==Count-1?Outer:i+1;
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
        // A single exchange connects three departure halls. The outer
        // uninterrupted glass galleries are banded at the processing floors.
        void Building(Plan plan,float h,int roof,int glass,float split,bool columns){
            ClipView(plan,-3.8f,split,Concrete,Stone);
            if(!near){
                ClipView(plan,split,h-.63f,glass,Wall);
                Ribbon(plan,h-.63f,h,Shell,Metal,roof);return;
            }
            ClipView(plan,split,split+.41f,Charcoal,Metal);
            for(int j=0;j<plan.Count;j++){
                var a=plan.At(j);var b=plan.At(plan.Next(j));
                float length=(b-a).magnitude;
                if(length<.002f)continue;
                var outward=Left((b-a).normalized);
                Frieze(a,b,split+.41f,h-.81f,glass,Wall,columns?3.89f:5.57f);
                if(length<8.1f)continue;
                if(columns){
                    int bays=Mathf.Max(1,Mathf.RoundToInt(length/14.2f));
                    for(int i=0;i<bays;i++){
                        var p=Vector3.Lerp(a,b,(i+.5f)/bays)+outward*.28f;
                        Rod(At(p,-1.22f),At(p,h-.18f),.29f,Light,7);
                        if(i%3==0&&length>19.2f){
                            var side=(b-a).normalized;
                            Skin(p+outward*.04f-side*1.71f,p+outward*.04f+side*1.71f,.14f,split-.12f,Charcoal,Rib);
                            Edge(p-side*1.86f,p+side*1.86f,split-.19f,1.69f,Light);
                        }
                    }
                }
                Edge(a,b,h-.81f,.85f,Light);
                Skin(a+outward*.027f,b+outward*.027f,h-1.17f,h-.86f,Graphite,Metal);
                if(h>12.1f){
                    float mid=(split+h)*.5f;
                    Skin(a+outward*.043f,b+outward*.043f,mid-.22f,mid+.21f,Alloy,Metal);
                }
            }
            Ribbon(plan,h-.81f,h,Shell,Metal,roof);
        }
        void Folded(float x,float z,float width,float depth,int bays,float h,float lift){
            // Repeated roof lights over terminal west. Each span has a long
            // opaque slope, a short glazed return and a folded triangular end.
            float step=width/bays;
            for(int i=0;i<bays;i++){
                float u=x+i*step,v=u+step*.62f,w=u+step;
                var p=V(u,h,z);var q=V(v,h+lift,z);var r=V(w,h,z);
                var d=N*depth;
                Roof(p,q,q+d,p+d,Shell,Rib);
                Roof(q,r,r+d,q+d,near?Sky:Light,Wall);
                m.Tri(World(p),World(q),World(r),Light,Metal);
                m.Tri(World(p+d),World(r+d),World(q+d),Shell,Metal);
                if(!near)continue;
                Rod(q,q+d,.106f,Light,4);Rod(p,q,.089f,Light,4);Rod(q,r,.089f,Light,4);
                for(int j=1;j<4;j++){
                    var off=d*(j*.25f);
                    Rod(q+off,r+off,.093f,Light,4);
                }
            }
        }
        void Centre(){
            Building(Main,13,Deck,Smoke,4.52f,true);
            Building(T1A,10.36f,Light,Blue,3.64f,true);
            Building(T1Old,12.55f,Alloy,Blue,4.12f,true);
            Building(CLink,13,Deck,Smoke,4.32f,false);
            Building(SouthEast,13.13f,Charcoal,Sea,4.52f,false);
            Building(TowerWing,11.68f,Deck,Alloy,3.92f,false);
            Building(WestLink,12.8f,Light,Smoke,4.37f,false);
            var loc=origin;float angle=yaw;
            yaw=angle+.0546f;
            // The paired long fluted roof fields straddle the central systems
            // gallery. Its end bays stop short of the F-pier throat.
            Box(211.12f,34.12f,12.95f,15.31f,Light,Rib,-31.9f,153.42f);
            Box(165.63f,34.9f,12.96f,15.25f,Alloy,Metal,-56.89f,211.05f);
            Folded(-137.44f,136.45f,210.97f,33.94f,34,15.27f,2.82f);
            Folded(-139.5f,193.76f,165.52f,34.6f,27,15.21f,2.41f);
            Box(165.26f,23.45f,12.98f,15.16f,Shell,Metal,-56.71f,182.12f);
            for(int i=0;i<7;i++){
                float x=-132.3f+24.85f*i;
                if(near)Services(x,181.84f,8.63f,14.66f,15.14f,i%2==0?1.05f:1.82f);
            }
            // The four dark office bands are split by three rounded lift cores.
            for(int i=0;i<4;i++){
                float x=-112.53f+50.24f*i;
                Box(44.67f,13.04f,12.91f,31.85f,Graphite,Rib,x,127.27f);
                Box(44.92f,13.41f,31.85f,32.19f,Alloy,Metal,x,127.27f);
                for(int k=0;k<4;k++){
                    float y=14.31f+k*4.31f;
                    Skin(P(x+21.87f,120.68f),P(x-21.87f,120.68f),y,y+2.56f,Smoke,Window);
                    if(!near)continue;
                    Box(44.99f,1.01f,y+2.49f,y+2.74f,Alloy,Metal,x,120.44f);
                    for(int v=0;v<=10;v++)Box(.14f,.33f,y,y+2.5f,Alloy,Metal,x-21.88f+4.376f*v,120.57f);
                }
                if(i<3){
                    float u=x+25.12f;
                    Drum(near?40:14,7.36f,7.36f,12.97f,35.54f,Alloy,Rib,u,127.27f,1.21f);
                    Drum(near?40:14,7.61f,7.61f,35.54f,36.04f,Light,Metal,u,127.27f,1.21f);
                }
            }
            yaw=angle-.573f;
            // Eastern clerestory atop the elbow between terminal two and three.
            origin=loc+Rotate(P(115.25f,125.8f),angle);
            Box(61.7f,48.94f,12.96f,14.46f,Alloy,Metal);
            Folded(-29.61f,-21.44f,59.21f,12.76f,7,14.39f,2.53f);
            Folded(-29.61f,8.76f,59.21f,12.72f,7,14.39f,2.53f);
            origin=loc;yaw=angle;
            // Departure Hall 1 and the services spine over the original terminal.
            yaw=angle-.047f;
            Box(30.06f,199.4f,12.97f,14.37f,Alloy,Metal,168.76f,-6.15f);
            Box(24.18f,170.4f,12.96f,14.13f,Light,Metal,253.22f,6.3f);
            Box(4.86f,103.6f,14.12f,14.36f,Sky,Wall,251.94f,4.85f);
            if(near){
                for(int j=0;j<9;j++){
                    float z=-85.14f+j*20.5f;
                    Services(202.75f,z,10.16f,12,13,j%2==0?2.53f:1.71f);
                    Services(220.23f,z,9.58f,13.02f,13,j%3==0?2.43f:1.86f);
                    Box(9.67f,12.46f,14.36f,14.53f,Steel,Metal,166.1f,z);
                }
                for(int j=0;j<16;j++)Box(5.01f,.17f,14.34f,14.53f,Shell,Metal,251.94f,-46.68f+6.66f*j);
            }
            yaw=angle;
            Edge(P(149,-95),P(159,77),13.07f,2.63f,Light);
        }
        static readonly Vector3[] Departures={P(103,-114),P(105,-101),P(112,32),P(111,48),P(106,59),P(83,76),P(70,81),P(54,81),P(-142,70)};
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            for(int i=1;i<Departures.Length;i++){
                var a=Departures[i-1];var b=Departures[i];var axis=(b-a).normalized;
                deck.Span(a-axis,b+axis,19.1f);
            }
            return deck.Build(origin,RoadFloor.Levels.First);
        }
        void Plaza(){
            // The underground train platforms are below this glazed forecourt.
            // The departure distributor wraps around two sides of the roof.
            ClipView(Station,-3.24f,.78f,Concrete,Stone);
            ClipView(Station,.78f,5.96f,Sea,Wall);
            Ribbon(Station,5.96f,6.25f,Charcoal,Metal,Deck);
            var deck=Departures;
            for(int i=0;i<deck.Length-1;i++){
                var a=deck[i];var b=deck[i+1];var axis=(b-a).normalized;
                var outDir=Left(axis);
                Slab(a-axis,b+axis,19.1f,6.24f,6.37f,Road,Stone);
                Slab(a+outDir*9.55f,b+outDir*9.55f,.42f,6.23f,7.06f,Light,Stone);
                if(!near)continue;
                Edge(a-outDir*2.65f,b-outDir*2.65f,6.395f,.15f,Studio,Paint);
                Edge(a+outDir*6.59f,b+outDir*6.59f,6.396f,.13f,GoldLine,Paint);
                int n=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/11));
                for(int j=0;j<n;j++)Edge(Vector3.Lerp(a,b,(j+.14f)/n)+outDir*1.46f,Vector3.Lerp(a,b,(j+.54f)/n)+outDir*1.46f,6.4f,.16f,Light,Paint);
            }
            var loc=origin;float angle=yaw;
            origin=loc+Rotate(P(-41.7f,57.7f),angle);
            yaw=angle+.0546f;
            // A planted, gently cambered triangular surface. The diagonal edge
            // faces the open plaza. Glazed monitors are raised above the grid.
            int steps=near?13:7;
            Vector3 Locus(int i,int j){
                float u=i/(float)steps,v=j/(float)steps;
                return V(129.8f*u,9.54f+3.54f*Mathf.Sin((u-v)*Mathf.PI),-111.2f*v);
            }
            for(int i=0;i<steps;i++)for(int j=0;j<=i;j++){
                var a=Locus(i,j);var b=Locus(i+1,j);var c=Locus(i+1,j+1);
                bool light=near && i-j>=2&&i-j<=5 && j>=1 && i<=11;
                if(light){
                    var centre=(a+b+c)/3+U*1.41f;
                    m.Tri(World(a),World(b),World(centre),Kelp,Metal);
                    m.Tri(World(b),World(c),World(centre),Sea,Wall);
                    m.Tri(World(c),World(a),World(centre),Smoke,Wall);
                    Rod(a,centre,.109f,Light,4);Rod(c,centre,.109f,Light,4);
                }else m.Tri(World(a),World(b),World(c),i%3==0?0x827e61:Grass,Metal);
                if(i!=j){
                    var d=Locus(i,j+1);
                    m.Tri(World(a),World(c),World(d),Grass,Metal);
                    if(near)Rod(d+U*.04f,c+U*.04f,.088f,Light,4);
                }
                if(near){
                    Rod(a+U*.04f,b+U*.04f,.094f,Light,4);
                    Rod(b+U*.04f,c+U*.04f,.093f,Light,4);
                }
                if(j==0){
                    Quad(At(a,-3.29f-3.54f*Mathf.Sin(i*Mathf.PI/steps)),V(b.x,6.25f,b.z),b,a,Charcoal,Rib);
                    Rod(a,b,.206f,Shell,5);
                }
                if(i==steps-1){
                    Quad(V(b.x,6.25f,b.z),V(c.x,6.25f,c.z),c,b,Charcoal,Rib);
                    Rod(b,c,.203f,Shell,5);
                }
            }
            var left=Locus(0,0);var right=Locus(steps,steps);
            var along=(right-left).normalized;
            var outDir2=-Left(along);
            // The forecourt faces southwest. Extend the glass eaves in front
            // of the planted roof and support them on green branching columns.
            var frontA=left+outDir2*3.07f;var frontB=right+outDir2*3.07f;
            Roof(left,frontA,frontB,right,Sky,Wall,true);
            Rod(frontA,frontB,.316f,Light,near?8:4);
            Rod(frontA-U*1.13f,frontB-U*1.13f,.205f,Shell,near?6:4);
            var edge0=left+outDir2*.89f;
            var edge1=right+outDir2*.89f;
            Quad(edge1-U*9.33f,edge0-U*9.33f,edge0,edge1,Blue,Wall);
            int bays=12;
            for(int i=0;i<bays;i++){
                var a=Vector3.Lerp(frontA,frontB,i/(float)bays);
                var b=Vector3.Lerp(frontA,frontB,(i+1f)/bays);
                var p=(a+b)*.5f;
                var post=p-outDir2*1.28f;
                Rod(post-U*10.34f,post-U*2.53f,.291f,Kelp,near?10:5);
                Rod(post-U*3.13f,p-U*1.23f,.234f,Kelp,near?7:4);
                for(int side=-1;side<=1;side+=2){
                    var top=p+along*(side*3.31f);
                    Rod(post-U*3.26f,top-U*1.08f,.178f,Kelp,near?7:4);
                }
                if(!near)continue;
                Rod(p-U*1.12f,p,.121f,Alloy,6);
                for(int k=0;k<4;k++){
                    var q=Vector3.Lerp(a,b,k*.25f);var e=Vector3.Lerp(a,b,k*.25f+.125f);var r=Vector3.Lerp(a,b,(k+1)*.25f);
                    Rod(q,e-U*1.13f,.082f,Shell);Rod(e-U*1.13f,r,.082f,Shell);
                    Rod(q,q-outDir2*3.67f,.097f,Alloy,4);
                    var mullion=q-outDir2*2.11f;
                    Rod(mullion-U*9.43f,mullion,.088f,Light,5);
                }
                if(i%2==1){
                    var q=p-U*5.62f;
                    Roof(q-along*3.46f-outDir2*2.33f,q-along*3.46f+outDir2*2.14f,q+along*3.46f+outDir2*2.14f,q+along*3.46f-outDir2*2.33f,Sky,Window,true);
                    Rod(q-along*3.46f+outDir2*2.14f,q+along*3.46f+outDir2*2.14f,.14f,Light);
                }
            }
            origin=loc;yaw=angle;
            // Freestanding rail and bus canopies on the landside forecourt.
            var shelters=new[]{Shelter0,Shelter1,Shelter2,Shelter3,Shelter4,Shelter5,Shelter6};
            foreach(var shelter in shelters){
                bool high=shelter==Shelter6;
                float h=high?6.07f:4.31f;
                Soffit(shelter,h-.21f,high?Seam:Sky);
                Ribbon(shelter,h-.21f,h,Alloy,Metal,high?Light:Sky);
                Vector3 a=shelter.At(0),b=shelter.At(1),c=shelter.At(2),d=shelter.At(3);
                if((a-b).sqrMagnitude>(c-b).sqrMagnitude){var swap=a;a=b;b=c;c=d;d=swap;}
                int count=Mathf.CeilToInt((a-d).magnitude/12.94f);
                for(int k=0;k<=count;k++){
                    float f=(k+.12f)/(count+.24f);
                    var p=Vector3.Lerp(a,d,f);var q=Vector3.Lerp(b,c,f);
                    var mid=(p+q)*.5f;
                    Rod(At(mid,-2.32f),At(mid,h-.21f),high?.28f:.159f,Charcoal,near?8:4);
                    Rod(At(p,h-.15f),At(q,h-.15f),.138f,Light,5);
                    if(!near)continue;
                    Rod(At(mid,h-1.34f),At(p,h-.21f),.108f,Alloy,4);
                    Rod(At(mid,h-1.34f),At(q,h-.21f),.108f,Alloy,4);
                }
            }
            // The raised kerb has three shallow glazed roofs on the east,
            // plus four on the north and one on the bend.
            void Kerb(Vector3 a,Vector3 b){
                var side=Left((b-a).normalized);
                var ridge=U*10.72f;
                for(int s=-1;s<=1;s+=2){
                    var edge=U*10.12f+side*(2.41f*s);
                    Roof(a+edge,b+edge,b+ridge,a+ridge,Sky,Wall,true);
                    Rod(a+edge,b+edge,.147f,Light,4);
                }
                for(int j=0;j<=4;j++){
                    var p=Vector3.Lerp(a,b,(j+.11f)/4.22f);
                    Rod(p+U*6.17f,p+ridge,.171f,Seam,near?8:4);
                    if(near)for(int s=-1;s<=1;s+=2){
                        var q=p+U*10.12f+side*(2.41f*s);
                        Rod(q,p+ridge,.089f,Shell,5);Rod(q,p+U*9.32f,.101f,Steel,5);
                    }
                }
                if(near)for(int j=1;j<12;j++){
                    var p=Vector3.Lerp(a,b,j/12f);
                    for(int s=-1;s<=1;s+=2)Rod(p+ridge,p+U*10.12f+side*(2.41f*s),.051f,Steel,4);
                }
            }
            for(int j=0;j<4;j++){
                var a=P(-116.4f+49.49f*j,84.83f+2.71f*j);
                Kerb(a,a+P(42.41f,2.33f));
            }
            Kerb(P(80.04f,91.01f),P(114.75f,66.4f));
            Kerb(P(118.8f,-91.1f),P(120.68f,-53.44f));
            Kerb(P(121.24f,-46.12f),P(123.34f,-3.15f));
            Kerb(P(123.78f,4.49f),P(125.83f,43.24f));
        }
        void Airside(Plan plan,float h,int roof,int sideColour,bool enclosed,bool doubleDeck=false){
            float soffit=enclosed?3.91f:4.46f;
            ClipView(plan,soffit-.49f,soffit+.23f,Charcoal,Metal);
            if(enclosed)ClipView(plan,-3.06f,soffit-.48f,Concrete,Stone);
            if(!enclosed)Soffit(plan,soffit-.49f,Charcoal);
            for(int i=0;i<plan.Count;i++){
                var a=plan.At(i);var b=plan.At(plan.Next(i));
                float span=(b-a).magnitude;var ax=(b-a).normalized;var outDir=Left(ax);
                Frieze(a,b,soffit+.23f,h-.71f,sideColour,Wall,5.17f);
                if(!enclosed && span>8.5f){
                    int cols=Mathf.CeilToInt(span/(near?15.3f:27.2f));
                    for(int k=0;k<cols;k++){
                        var p=Vector3.Lerp(a,b,(k+.5f)/cols)-outDir*1.74f;
                        Rod(At(p,-2.38f),At(p,soffit-.27f),.406f,Alloy,near?7:4);
                        if(near){
                            Rod(At(p,soffit-2.16f),At(p+outDir*1.51f,soffit-.49f),.184f,Charcoal,4);
                            if(k%5==2)Slab(p-ax*3.28f-outDir*1.67f,p+ax*3.28f-outDir*1.67f,3.74f,-2.6f,soffit-.33f,Alloy,Rib);
                        }
                    }
                }
                if(!near||span<3.01f)continue;
                float pY=doubleDeck?(soffit+h)*.5f:soffit+.98f;
                Skin(a+outDir*.039f,b+outDir*.039f,pY-.19f,pY+.29f,Charcoal,Metal);
                Skin(a+outDir*.049f,b+outDir*.049f,h-1.24f,h-.71f,Alloy,Metal);
                Edge(a+outDir*.31f,b+outDir*.31f,h-.73f,1.16f,Shell);
                if(span>18.5f)Edge(a-outDir*1.29f,b-outDir*1.29f,h+.038f,1.34f,Light);
            }
            Ribbon(plan,h-.71f,h,Shell,Metal,roof);
        }
        void Clerestory(Vector3 a,Vector3 b,float w,float h,float rise,int sections,int colour=Sky){
            var axis=(b-a).normalized;var side=Left(axis)*w*.5f;
            var crown=U*rise;
            a+=U*h;b+=U*h;
            for(int s=-1;s<=1;s+=2){
                Roof(a+side*s,a+crown,b+crown,b+side*s,s<0?colour:Light,s<0?Wall:Rib);
                Rod(a+side*s,b+side*s,.143f,Light,4);
                if(!near)continue;
                for(int i=0;i<=sections;i++){
                    var q=Vector3.Lerp(a,b,i/(float)sections);
                    Rod(q+side*s,q+crown,.097f,Shell,4);
                }
            }
            var f=a+side;var g=a-side;
            m.Tri(World(g),World(f),World(a+crown),Alloy,Metal);
            m.Tri(World(b+side),World(b-side),World(b+crown),Alloy,Metal);
            Rod(a+crown,b+crown,.134f,Light,4);
        }
        // The terminal-facing anchor is projected to a mapped stand approach.
        // Leave the parked aircraft line clear. These additional bridges are
        // scenery and do not replace the three existing path-based bridges.
        void Stand(Vector3 a,Vector3 b,float height){
            var axis=(b-a).normalized;var outDir=Left(axis);
            float run=(b-a).magnitude;
            var mid=Vector3.Lerp(a,b,.49f);
            a-=axis*.29f;
            Slab(a,mid+axis*.37f,3.24f,height-.74f,height+1.77f,Light,Rib);
            Slab(mid,b,2.97f,height-.71f,height+1.57f,Alloy,Rib);
            var p=b-axis*1.09f;
            Drum(14,1.87f,1.87f,height-.89f,height+1.89f,Charcoal,Metal,b.x,b.z);
            Drum(14,1.99f,1.99f,height+1.89f,height+2.13f,Shell,Metal,b.x,b.z);
            Rod(At(p,-1.74f),At(p,height-.62f),.35f,Graphite,6);
            Box(2.11f,1.97f,-.22f,.52f,Charcoal,Metal,p.x,p.z);
            for(int s=-1;s<=1;s+=2){
                var n=outDir*s;
                var u=a+n*1.634f;var v=mid+n*1.634f;
                Frieze(s<0?v:u,s<0?u:v,height+.04f,height+1.28f,Sea,Window,4.07f);
                Rod(At(mid+n*1.5f,height-.47f),At(b+n*1.50f,height-.47f),.094f,Charcoal,4);
            }
            if(run>17){
                var foot=Vector3.Lerp(a,b,.29f);
                Rod(At(foot,-2.35f),At(foot,height-.56f),.292f,Alloy,6);
            }
        }
        void Piers(){
            Airside(Bravo,9,Deck,Blue,false);
            Airside(Charlie,9,Deck,Smoke,false);
            Airside(Delta,13,Light,Sea,false,true);
            Airside(Echo,13.16f,Deck,Smoke,false,true);
            Airside(Foxtrot,12.74f,Deck,Navy,false,true);
            Airside(Golf,12.68f,Light,Smoke,false,true);
            Airside(Hotel,11.4f,Light,Blue,true);
            Airside(ABLink,9.94f,Light,Smoke,false);
            Airside(BCLink,9.72f,Light,Blue,false);
            Airside(NorthBC,9,Alloy,Sea,false);
            Airside(NorthLink,11.5f,Light,Blue,false);
            // Distinct roof fields follow each rotated pier. D splits into
            // two long prongs and F ends in a compact three-way lantern.
            Clerestory(P(-10,-452),P(129,-679),6.11f,9.01f,1.32f,22);
            Clerestory(P(211,-247),P(304,-405),4.26f,9.01f,.95f,17);
            Clerestory(P(302,-67),P(494,-77),12.4f,13.01f,1.68f,24);
            Clerestory(P(587,31),P(819,19.9f),7.18f,13.01f,1.56f,23);
            Clerestory(P(574,-183),P(821,-196),8.74f,13.01f,1.68f,24);
            Clerestory(P(592,-11),P(586,-150),14.72f,13.01f,2.26f,20);
            Clerestory(P(239,132),P(348,289),5.17f,13.16f,1.28f,19);
            Clerestory(P(357,305),P(434,422),10.77f,13.16f,1.84f,14);
            Clerestory(P(434,422),P(501,532),6.58f,13.16f,1.31f,12);
            Clerestory(P(27,215),P(19,340),6.32f,12.74f,1.16f,13);
            Clerestory(P(-303,257),P(-316,502),9.15f,12.68f,1.27f,28);
            Clerestory(P(-333,166),P(-595,0),4.53f,11.4f,.94f,33);
            var F=new[]{Arm0,Arm1,Arm2,Arm3,Arm4,Arm5,Arm6};
            foreach(var arm in F){
                Soffit(arm,4.59f,Graphite);
                ClipView(arm,4.59f,5.31f,Graphite,Metal);
                Ribbon(arm,5.31f,8.89f,Sea,Wall,Shell);
                if(!near)continue;
                var p=arm.At(0);var q=arm.At(2);
                Rod(At((p+q)*.5f,-2.54f),At((p+q)*.5f,4.79f),.362f,Alloy,8);
                for(int j=0;j<arm.Count;j++)Rod(arm.At(j,5.22f),arm.At(j,8.9f),.187f,Charcoal,5);
            }
            Slab(P(-18.4f,443),P(-9.21f,454),4.8f,4.68f,8.59f,Sea,Wall);
            if(!near)return;
            for(int j=0;j<8;j++){
                Services(-304.24f-j*1.62f,258.2f+j*31.39f,9.7f,13.81f,12.68f,1.56f,.053f);
                Services(606.1f+j*29.85f,-188.13f-j*1.74f,9.11f,5.19f,13,1.44f,-.047f);
                Services(301.2f+j*23.86f,-80.48f-j*1.06f,7.16f,6.46f,13,1.59f,-.047f);
            }
            for(int j=0;j<6;j++)Services(347.15f+j*15.15f,320.3f+j*22.69f,7.84f,12.63f,13.16f,1.31f,-.578f);
            Box(23.44f,21.67f,12.7f,14.68f,Sky,Wall,16,397,.033f);
            Box(24.4f,22.62f,14.68f,15.06f,Light,Metal,16,397,.033f);
            Stand(P(-291.19f,341.01f),P(-267.16f,337.54f),6.10f); // G4, stand w945179747
            Stand(P(-294.83f,411.94f),P(-269.18f,408.56f),6.10f); // G6, stand w945180558
            Stand(P(-298.61f,485.32f),P(-272.74f,481.95f),6.10f); // G8, stand w945180559
            Stand(P(-288.33f,285.49f),P(-261.66f,282.15f),6.10f); // G2, stand w1095458227
            Stand(P(-337.09f,479.37f),P(-352.79f,482.74f),6.10f); // G9, stand w945180560
            Stand(P(-332.78f,404.77f),P(-358.90f,407.98f),6.10f); // G7, stand w945180561
            Stand(P(-328.98f,331.53f),P(-354.11f,335.11f),6.10f); // G5, stand w945180562
            Stand(P(-325.75f,259.16f),P(-349.69f,262.79f),6.10f); // G3, stand w1095458226
            Stand(P(20.21f,-534.25f),P(-1.02f,-553.10f),5.66f); // B16, stand w1344170304
            Stand(P(59.48f,-596.93f),P(38.24f,-615.78f),5.66f); // B24, stand w1344170306
            Stand(P(78.96f,-628.03f),P(57.72f,-646.87f),5.66f); // B28, stand w1344170307
            Stand(P(96.69f,-656.34f),P(75.46f,-675.18f),5.66f); // B32, stand w1344170308
            Stand(P(117.52f,-689.59f),P(96.29f,-708.44f),5.66f); // B36, stand w1344170309
            Stand(P(94.10f,-598.24f),P(115.34f,-579.40f),5.66f); // B27, stand w1344170312
            Stand(P(70.70f,-561.22f),P(91.77f,-542.19f),5.66f); // B23, stand w1344170313
            Stand(P(47.37f,-524.66f),P(68.44f,-505.64f),5.66f); // B17, stand w1344170314
            Stand(P(23.48f,-487.24f),P(44.55f,-468.22f),5.66f); // B15, stand w1344170315
            Stand(P(338.77f,-419.77f),P(345.96f,-401.67f),5.66f); // C9, stand w1344076905
            Stand(P(285.04f,-356.51f),P(298.38f,-342.63f),5.66f); // C7, stand w1344076906
            Stand(P(254.21f,-307.19f),P(268.30f,-292.85f),5.66f); // C5, stand w1344076907
            Stand(P(534.82f,-191.40f),P(524.51f,-198.88f),6.10f); // D12, stand w1344076911
            Stand(P(551.26f,-206.19f),P(551.95f,-216.37f),6.10f); // D14, stand w1344076912
            Stand(P(587.97f,-200.42f),P(591.31f,-215.80f),6.10f); // D16, stand w1344076913
            Stand(P(631.77f,-202.92f),P(635.17f,-218.73f),6.10f); // D18, stand w1344076914
            Stand(P(304.50f,-453.38f),P(284.05f,-461.62f),5.66f); // C10, stand w1344170318
            Stand(P(302.09f,-502.09f),P(293.37f,-505.63f),5.66f); // C12, stand w1344170319
            Stand(P(319.99f,-506.09f),P(339.61f,-526.61f),5.66f); // C16, stand w1344170321
            Stand(P(345.59f,-470.49f),P(364.00f,-492.10f),5.66f); // C18, stand w1344170322
            Stand(P(389.69f,-462.59f),P(405.40f,-486.24f),5.66f); // C15, stand w1344170323
            Stand(P(392.99f,-445.29f),P(413.10f,-425.24f),5.66f); // C11, stand w1344170325
            Stand(P(297.46f,-96.59f),P(312.71f,-112.01f),6.10f); // D2, stand w1344076908
            Stand(P(389.82f,-101.29f),P(390.11f,-114.47f),6.10f); // D4, stand w1344076909
            Stand(P(506.37f,-133.58f),P(496.16f,-144.67f),6.10f); // D10, stand w1344076910
            Stand(P(636.72f,-179.14f),P(633.88f,-167.52f),6.10f); // D23, stand w1344076923
            Stand(P(524.22f,530.94f),P(549.75f,543.37f),6.10f); // E24, stand w1344076941
            Stand(P(440.20f,469.74f),P(414.19f,481.13f),6.10f); // E19, stand w1344076942
            Stand(P(320.40f,278.94f),P(294.42f,290.40f),6.10f); // E7, stand w1344076945
            Stand(P(281.19f,219.31f),P(261.21f,226.83f),6.10f); // E5, stand w1344076946
            Stand(P(245.29f,164.37f),P(225.56f,171.43f),6.10f); // E3, stand w1344076947
            Stand(P(141.71f,-674.30f),P(162.95f,-655.46f),5.66f); // B35, stand w1344170310
            Stand(P(117.35f,-635.38f),P(138.59f,-616.54f),5.66f); // B31, stand w1344170311
            Stand(P(267.69f,-363.40f),P(246.41f,-382.20f),5.66f); // C6, stand w1344170316
            Stand(P(290.20f,-399.52f),P(268.93f,-418.32f),5.66f); // C8, stand w1344170317
            Stand(P(568.76f,55.71f),P(575.20f,72.64f),6.10f); // D47, stand w766653888
            Stand(P(553.51f,27.87f),P(536.44f,35.30f),6.10f); // D43, stand w1344076929
            Stand(P(503.46f,-26.99f),P(493.90f,-11.04f),6.10f); // D41, stand w1344076930
            Stand(P(425.32f,-50.18f),P(422.37f,-37.68f),6.10f); // D7, stand w1344076931
            Stand(P(357.46f,-39.79f),P(363.81f,-24.62f),6.10f); // D5, stand w1344076932
            Stand(P(308.66f,-37.09f),P(310.62f,-26.07f),6.10f); // D3, stand w1344076933
            Stand(P(263.84f,140.08f),P(281.07f,134.39f),6.10f); // E2, stand w1344076934
            Stand(P(296.28f,189.67f),P(322.28f,178.28f),6.10f); // E4, stand w1344076935
            Stand(P(329.06f,239.79f),P(347.65f,233.25f),6.10f); // E6, stand w1344076936
            Stand(P(378.17f,292.62f),P(401.99f,282.66f),6.10f); // E8, stand w1344076937
            Stand(P(423.23f,361.52f),P(449.24f,350.13f),6.10f); // E18, stand w1344076938
            Stand(P(461.93f,435.62f),P(487.94f,424.24f),6.10f); // E20, stand w1344076939
            Stand(P(502.19f,497.22f),P(528.20f,485.84f),6.10f); // E22, stand w1344076940
            Stand(P(389.14f,406.59f),P(363.14f,417.99f),6.10f); // E17, stand w1344076943
            Stand(P(350.59f,347.70f),P(324.59f,359.10f),6.10f); // E9, stand w1344076944
            Stand(P(676.85f,-205.48f),P(680.34f,-222.01f),6.10f); // D22, stand w1344076915
            Stand(P(718.28f,-207.84f),P(721.87f,-225.12f),6.10f); // D24, stand w1344076916
            Stand(P(760.44f,-210.24f),P(763.69f,-224.91f),6.10f); // D26, stand w1344076917
            Stand(P(804.20f,-212.73f),P(807.55f,-228.21f),6.10f); // D28, stand w1344076918
            Stand(P(813.00f,36.01f),P(809.38f,55.20f),6.10f); // D57, stand w766653883
            Stand(P(772.14f,38.33f),P(769.04f,66.56f),6.10f); // D55, stand w766653884
            Stand(P(688.76f,43.07f),P(685.57f,69.78f),6.10f); // D51, stand w766653885
            Stand(P(729.71f,40.74f),P(726.04f,59.03f),6.10f); // D53, stand w766653886
            Stand(P(647.50f,45.41f),P(643.99f,66.51f),6.10f); // D49, stand w766653887
            Stand(P(808.11f,-188.88f),P(805.20f,-176.81f),6.10f); // D31, stand w1344076919
            Stand(P(764.86f,-186.42f),P(761.90f,-173.90f),6.10f); // D29, stand w1344076920
            Stand(P(721.22f,-183.94f),P(718.10f,-170.24f),6.10f); // D27, stand w1344076921
            Stand(P(680.00f,-181.60f),P(677.28f,-170.99f),6.10f); // D25, stand w1344076922
            Stand(P(647.07f,13.47f),P(650.52f,-8.49f),6.10f); // D44, stand w1344076924
            Stand(P(690.13f,11.02f),P(693.56f,-11.41f),6.10f); // D48, stand w1344076925
            Stand(P(733.58f,8.54f),P(737.13f,-11.77f),6.10f); // D52, stand w1344076926
            Stand(P(777.03f,6.06f),P(780.54f,-15.06f),6.10f); // D54, stand w1344076927
            Stand(P(820.65f,3.58f),P(824.12f,-18.15f),6.10f); // D56, stand w1344076928
        }
        // Schiphol A was handed over in December 2026. Architectural fitout
        // only. Four narrow-body and three wide-body boarding rooms step down
        // from the continuous glass band to the lower loading level.
        void NewPier(){
            var loc=origin;float angle=yaw;
            origin=loc+Rotate(P(-212.03f,-665.51f),angle);yaw=angle+.5579f;
            Box(36.61f,368.6f,-3.62f,4.37f,Navy,Rib,-1.83f,1.9f);
            Box(39.27f,370.16f,4.28f,4.83f,Charcoal,Metal,-1.34f,1.88f);
            Box(38.58f,369.81f,4.83f,17.55f,Sea,Wall,-1.36f,1.88f);
            Box(39.53f,370.08f,17.55f,18.41f,Shell,Metal,-1.41f,1.88f);
            Box(39.23f,370,10.22f,10.58f,Charcoal,Metal,-1.4f,1.88f);
            Box(13.93f,102.91f,4.26f,4.84f,Charcoal,Metal,24.72f,135.4f);
            Box(13.93f,102.91f,4.84f,14.62f,Sky,Wall,24.72f,135.4f);
            Box(14.35f,103.3f,14.62f,15.31f,Light,Metal,24.72f,135.4f);
            Box(14.22f,103.01f,9.56f,9.92f,Charcoal,Metal,24.72f,135.4f);
            Box(1.08f,13.87f,3.94f,9.99f,Alloy,Metal,18.06f,13.78f);
            Box(4.97f,19.75f,4.13f,15.77f,Sea,Wall,-22.56f,134.91f);
            Box(5.19f,19.9f,15.77f,16.43f,Light,Metal,-22.56f,134.91f);
            Rod(V(-24.16f,-2.17f,128.4f),V(-24.16f,4.26f,128.4f),.426f,Navy,near?8:4);
            Rod(V(-24.16f,-2.17f,141.6f),V(-24.16f,4.26f,141.6f),.426f,Navy,near?8:4);
            for(int j=0;j<8;j++){
                float z=90.1f+13.03f*j;
                Rod(V(29.48f,-2.35f,z),V(29.48f,4.43f,z),.447f,Navy,near?9:4);
            }
            for(int s=-1;s<=1;s+=2){
                float x=s<0?-20.74f:18.02f;
                int count=near?97:22;
                for(int k=0;k<=count;k++){
                    float z=-182.9f+369.48f*k/count;
                    if(s>0&&z>=84)x=31.77f;
                    float h=s>0&&z>=84?14.74f:17.61f;
                    Box(.26f,.18f,4.72f,h,Charcoal,Metal,x,z);
                    if(!near||k%3!=0)continue;
                    Box(.56f,.39f,4.79f,h+.12f,Shell,Metal,x+s*.11f,z);
                    if(x<30)Box(.43f,.55f,-.32f,4.4f,Graphite,Metal,x-s*1.43f,z);
                }
                for(int k=0;k<7;k++){
                    float z=-155.53f+48.36f*k;
                    float u=s<0?-10.91f:8.05f;
                    Box(6.74f,42.41f,18.34f,18.88f,Alloy,Metal,u,z);
                    Box(6.59f,42.3f,18.86f,19.03f,0x263f54,Paint,u,z);
                    if(!near)continue;
                    for(int i=0;i<20;i++)Box(6.65f,.054f,19,19.066f,Steel,Metal,u,z-19.96f+i*2.1f);
                    for(int i=-1;i<=1;i++)Box(.063f,42.39f,19,19.079f,Alloy,Metal,u+i*1.61f,z);
                }
                Rails(P(s<0?-20.91f:18.01f,-182.48f),P(s<0?-20.91f:18.01f,186.24f),18.39f);
            }
            var zE=new[]{-38.59f,-80.54f,-125.55f,-168.62f};
            var zW=new[]{45.18f,-42.58f,-131.4f};
            foreach(float z in zE)SlopingGate(1,z,false);
            foreach(float z in zW)SlopingGate(-1,z,true);
            if(near){
                for(int j=0;j<14;j++)Services(-1.49f,-163.8f+25.6f*j,5.67f,10.23f,18.41f,j%3==0?1.51f:1.21f);
                // Rooflight and mullions in the stepped north head.
                for(int j=0;j<8;j++)Box(7.66f,2.64f,15.29f,15.44f,Sky,Wall,24.48f,91.26f+12.44f*j);
                for(int j=0;j<6;j++){
                    Box(.21f,.22f,4.84f,14.62f,Charcoal,Metal,18.09f+j*2.68f,83.88f);
                    Box(.21f,.22f,4.84f,14.62f,Charcoal,Metal,18.09f+j*2.68f,186.92f);
                }
                for(int k=0;k<=9;k++)for(int dir=-1;dir<=1;dir+=2){
                    Box(.19f,.29f,4.79f,17.55f,Charcoal,Metal,-20.11f+4.14f*k,dir<0?-183.04f:186.82f);
                }
            }
            origin=loc;yaw=angle;
        }
        void SlopingGate(int side,float z,bool wide){
            float s=side,foot=wide?-20.5f:17.8f;
            float d=wide?23.83f:(z< -150?21.16f:15.92f);
            float outer=wide?(z< -100?-42.79f:-42.18f):(z< -150?36.76f:37.84f);
            float room=wide?10.26f:(z< -150?10.02f:8.16f);
            float stop=outer-s*(room*.5f-.24f);
            Box(room,d,4.48f,5.25f,Graphite,Metal,outer,z);
            Box(room-.17f,d-.32f,5.25f,9.48f,Smoke,Wall,outer,z);
            Box(room+.25f,d+.26f,9.48f,10.51f,Charcoal,Metal,outer,z);
            // Recess the services bay and let the ramp landings cantilever.
            float core=outer-s*1.21f;
            Box(room-3.08f,d-4.65f,-2.52f,4.63f,Warm,Rib,core,z);
            for(int k=-1;k<=1;k+=2){
                float u=z+k*(d*.5f-1.19f);
                Rod(V(outer,-.98f,u),V(outer,4.76f,u),.417f,Navy,near?8:5);
            }
            float step=wide?6.17f:4.8f;
            void Run(float a,float b,float from,float to,float offset,float w){
                Vector3 A=V(a,from,z+offset);Vector3 B=V(b,to,z+offset);
                void Plane(float low,float top,int colour,int style){
                    for(int j=-1;j<=1;j+=2){
                        var u=A+N*j*w*.5f;var v=B+N*j*w*.5f;
                        if(j*side>0)Quad(At(u,low),At(v,low),At(v,top),At(u,top),colour,style);
                        else Quad(At(v,low),At(u,low),At(u,top),At(v,top),colour,style);
                    }
                }
                Plane(-.41f,.62f,Charcoal,Metal);Plane(.62f,3.54f,Sky,Wall);Plane(3.54f,4.5f,Graphite,Metal);
                var dir=N*w*.5f;
                Roof(At(A-dir,4.5f),At(B-dir,4.5f),At(B+dir,4.5f),At(A+dir,4.5f),Light,Metal);
                Roof(At(A-dir,-.41f),At(B-dir,-.41f),At(B+dir,-.41f),At(A+dir,-.41f),Graphite,Metal,true);
                if(!near)return;
                for(int j=-1;j<=1;j+=2){
                    var off=dir*j+N*j*.055f;
                    Rod(A+off+U*.15f,B+off+U*.15f,.113f,Light,4);
                    Rod(A+off+U*4.21f,B+off+U*4.21f,.118f,Light,4);
                    for(int i=0;i<=6;i++){
                        var p=Vector3.Lerp(A,B,i/6f)+off;
                        Rod(p,p+U*4.33f,.093f,Charcoal,4);
                    }
                }
            }
            Run(foot,stop,11.66f,5.18f,step*.5f,step);
            Run(foot,stop,5.18f,5.18f,-step*.5f,step);
            if(!near)return;
            float g=core+s*(room-3.08f)*.5f;
            for(int k=-1;k<=1;k+=2){
                Box(.18f,2.41f,.15f,3.56f,Slate,Rib,g,z+k*2.77f);
                Box(.52f,2.66f,3.51f,3.76f,Light,Metal,g,z+k*2.77f);
            }
            Box(.19f,d-.32f,9.59f,10.31f,Light,Metal,outer+s*(room*.5f+.093f),z);
            for(int k=0;k<5;k++){
                float x=outer+room*(k*.226f-.45f);
                for(int dir=-1;dir<=1;dir+=2)
                    Box(.148f,.218f,5.19f,9.51f,Alloy,Metal,x,z+dir*(d*.5f-.105f));
            }
            for(int i=0;i<6;i++)Box(.19f,.23f,5.19f,9.53f,Light,Metal,outer+s*room*.49f,z+d*(i/5f-.5f));
            for(int k=-1;k<=1;k+=2){
                var x=outer+s*(room*.5f-1.31f);
                Rod(V(x,-.73f,z+k*d*.21f),V(x,4.6f,z+k*d*.21f),.26f,Alloy,8);
            }
        }
        // Schiphol Centre (1991). There is a separate tower by Polderbaan.
        // The eight-sided cab has a different window rhythm from the wider
        // circular equipment floors. Undercuts between drums remain open.
        void Control(){
            Building(BaseATC,11,Alloy,Blue,3.8f,false);
            var loc=origin;float angle=yaw;
            origin=loc+Rotate(P(55.56f,-192.78f),angle);
            int n=near?72:24;
            void Band(float bottom,float top,float r,float r2,int col,int style=Metal,bool cap=false){
                Loft(Ring(n,r,bottom),Ring(n,r2,top),col,style,cap,bottom);
            }
            // Horizontal return. Larger top radius at equal height faces down.
            void Step(float y,float r1,float r2,int c){
                Loft(Ring(n,r1,y),Ring(n,r2,y),c,Metal,false);
            }
            Band(-2,63.09f,4.74f,4.74f,Light,Stone);
            Step(63.09f,4.74f,6.24f,Seam);
            Band(63.09f,64.94f,6.24f,6.46f,Shell);
            Step(64.94f,6.46f,8.47f,Warm);
            Band(64.94f,69.44f,8.47f,9.51f,Shell,Rib);
            Step(69.44f,9.51f,9.09f,Slate);
            Band(69.44f,69.91f,9.09f,9.21f,Graphite);
            Step(69.91f,9.21f,9.61f,Charcoal);
            Band(69.91f,70.53f,9.61f,9.75f,Seam);
            Band(70.53f,76.88f,9.75f,11.22f,0x235163,Wall);
            Band(76.88f,77.11f,11.22f,11.29f,Light);
            Step(77.11f,11.29f,10.93f,Slate);
            Band(77.11f,77.56f,10.93f,11.03f,Graphite);
            Step(77.56f,11.03f,11.53f,Warm);
            Band(77.56f,83.01f,11.53f,12.79f,Shell,Rib);
            Band(83.01f,84.38f,12.79f,12.91f,Light);
            Band(84.38f,85,12.91f,12.54f,Shell,Metal,true);
            Band(84.99f,85.72f,8.21f,8.21f,Charcoal);
            Band(85.72f,86,8.29f,8.22f,Alloy,Metal,true);
            if(near){
                Band(73.44f,73.59f,10.49f,10.52f,Seam);
                for(int i=0;i<n;i++){
                    float a=2*Mathf.PI*i/n;
                    Rod(Polar(8.47f,64.94f,a),Polar(9.52f,69.44f,a),.057f,Seam,4);
                    Rod(Polar(11.54f,77.6f,a),Polar(12.8f,83.08f,a),.067f,Seam,4);
                    if(i%2==0){
                        Rod(Polar(9.66f,69.98f,a),Polar(11.31f,77.1f,a),.107f,Seam,5);
                        Rod(Polar(4.716f,10.99f,a),Polar(4.716f,63.13f,a),.052f,Seam,4);
                    }
                    if(i%4==0){
                        var p=Polar(5.61f,63.07f,a);
                        Rod(p,p+U*.12f,.25f,Graphite,9);
                    }
                }
                // The maintenance raceway runs up the face and hooks over
                // the upper lip to a pivoting service arm on the roof.
                float arm=-2.47f;
                var side=Polar(1,0,arm+Mathf.PI*.5f);
                var curb=Polar(12.93f,83.98f,arm);
                Rod(Polar(8.64f,64.93f,arm),curb,.308f,Light,10);
                var tip=Polar(12.54f,85.19f,arm);
                Rod(curb,tip,.303f,Light,10);
                var pivot=Polar(9.35f,85.22f,arm);
                Rod(tip,pivot,.284f,Light,10);
                Rod(pivot-U*.27f,pivot+U*.93f,.527f,Seam,16);
                Rod(pivot+U*.79f,pivot+side*5.45f+U*.11f,.165f,Shell,6);
                Rod(pivot+U*.27f,pivot+side*5.45f+U*.11f,.107f,Alloy,5);
                for(int i=0;i<24;i++){
                    float a=2*Mathf.PI*i/24;
                    var p=Polar(12.32f,84.91f,a);var q=Polar(12.32f,84.91f,a+Mathf.PI/12);
                    Rod(p,At(p,.88f),.048f,Alloy,4);Rod(At(p,.88f),At(q,.88f),.054f,Alloy,4);
                }
            }
            void Cab(float y,float top,float r1,float r2,float a){
                var lower=Ring(8,r1,y,a);var upper=Ring(8,r2,top,a);
                Loft(lower,upper,0x2e566c,Window,false);
                Loft(Ring(8,r2+.25f,top-.04f,a),Ring(8,r2+.23f,top+.68f,a),Light,Metal,true);
                if(!near)return;
                float eave=r1+(r2-r1)*.63f;
                Loft(Ring(8,eave+.055f,y+(top-y)*.63f,a),Ring(8,eave+.089f,y+(top-y)*.63f+.104f,a),Seam,Metal,false);
                for(int k=0;k<8;k++){
                    int j=(k+1)%8;
                    Rod(lower[k],upper[k],.146f,Shell,5);
                    for(int f=1;f<=2;f++){
                        var p=Vector3.Lerp(lower[k],lower[j],f/3f);
                        var q=Vector3.Lerp(upper[k],upper[j],f/3f);
                        Rod(p,q,.075f,Seam,5);
                    }
                }
            }
            Cab(86,95.32f,5.30f,7.18f,.341f);
            // Radome. Complete the top with a fan to a single apex at 101 m.
            int rings=near?14:5,segments=near?40:16;
            float start=-.499f;
            Vector3[] last=null;
            for(int j=0;j<rings;j++){
                float a=start+(.5f*Mathf.PI-start)*j/rings;
                var part=Ring(segments,3.39f*Mathf.Cos(a),97.61f+3.39f*Mathf.Sin(a));
                if(j>0)Loft(last,part,Shell,Paint,false);
                last=part;
            }
            for(int j=0;j<segments;j++)m.Tri(World(U*101),World(last[j]),World(last[(j+1)%segments]),Shell,Paint);
            // The airport's former cab survives on the south end of the
            // terminal block. Its small platform overhangs a square pedestal.
            origin=loc+Rotate(P(148.26f,-202.58f),angle);yaw=angle-.055f;
            Box(13.8f,47.6f,9.52f,24.75f,Smoke,Wall);
            Box(14.18f,48.08f,24.75f,25,Light,Metal);
            Box(11.71f,29.1f,24.94f,27,Alloy,Rib,0,7.94f);
            if(near){
                for(int k=0;k<3;k++)Box(14.33f,47.93f,13.19f+k*3.96f,13.76f+k*3.96f,Alloy,Metal);
                for(int k=0;k<3;k++)Services(.32f,15.4f-8.15f*k,5.78f,5.26f,27,1.03f);
            }
            origin=loc+Rotate(P(142.78f,-232.51f),angle);
            Box(5.94f,5.95f,9.57f,26.19f,Light,Rib);
            Loft(Rect(6.42f,6.43f,24.74f),Rect(19.4f,13.8f,26.54f),Seam,Metal);
            Box(19.4f,13.8f,26.54f,28.7f,Smoke,Wall);
            Box(19.55f,13.95f,28.7f,29,Light,Metal);
            Cab(29,34.32f,3.71f,4.47f,Mathf.PI/8);
            if(near){
                var p=Rect(19.18f,13.57f,0);
                for(int i=0;i<4;i++)Rails(p[i],p[(i+1)%4],29,Light,true);
            }
            origin=loc;yaw=angle;
        }
        // w1432738457 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Arm0=new Plan(4,new int[]{
            4498, 39156, 4718, 39996, 8878, 38916, 8658, 38076
        },new int[]{
            0, 1, 3, 1, 2, 3
        });
        // w1432738458 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Arm1=new Plan(4,new int[]{
            1816, 43277, 2826, 46387, 3656, 46117, 2646, 43007
        },new int[]{
            0, 1, 2, 0, 2, 3
        });
        // w1432738459 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Arm2=new Plan(6,new int[]{
            -2872, 46520, -2202, 47260, -1852, 46950, -2122, 46640, -632, 45290, -1022, 44850
        },new int[]{
            0, 1, 3, 0, 3, 5, 1, 2, 3, 3, 4, 5
        });
        // w1432738460 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Arm3=new Plan(4,new int[]{
            -3291, 40344, -1941, 40824, -1751, 40284, -3091, 39794
        },new int[]{
            0, 1, 2, 0, 2, 3
        });
        // w1432738798 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Arm4=new Plan(6,new int[]{
            -1840, 34447, -1400, 34477, -1370, 33987, 500, 34097, 540, 33497, -1770, 33357
        },new int[]{
            0, 1, 2, 0, 2, 5, 2, 3, 4, 2, 4, 5
        });
        // w1432738799 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Arm5=new Plan(4,new int[]{
            3536, 31736, 5656, 31856, 5696, 31096, 3576, 30976
        },new int[]{
            0, 1, 2, 0, 2, 3
        });
        // w1432738800 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Arm6=new Plan(4,new int[]{
            6695, 44482, 7995, 45832, 8655, 45192, 7355, 43852
        },new int[]{
            0, 1, 3, 1, 2, 3
        });
        // w268641326 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Charlie=new Plan(17,new int[]{
            19559, -24799, 19669, -22829, 20909, -22909, 20889, -23469, 31309, -40139, 36589, -43919, 39299, -44529,
            38969, -46259, 35599, -45579, 34559, -47049, 32759, -47349, 31999, -50609, 30209, -50209, 30829, -47569,
            29729, -41089, 23969, -31849, 23129, -30419
        },new int[]{
            0, 1, 3, 0, 3, 16, 1, 2, 3, 3, 4, 15, 3, 15, 16, 4, 5, 8, 4, 8, 10, 4, 10, 14, 4, 14, 15, 5, 6, 7, 5, 7,
            8, 8, 9, 10, 10, 11, 13, 10, 13, 14, 11, 12, 13
        });
        // w268641409 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan CLink=new Plan(16,new int[]{
            20893, -23477, 21483, -12957, 21933, -12977, 21923, -13207, 24133, -13367, 24213, -11737, 23983, -11727,
            24163, -8917, 27393, -9027, 27893, -9087, 26383, -17557, 22633, -17347, 22343, -22637, 25343, -22827,
            24883, -25157, 22773, -26477
        },new int[]{
            0, 1, 11, 0, 11, 12, 0, 12, 15, 1, 2, 3, 1, 3, 11, 3, 4, 11, 4, 5, 9, 4, 9, 10, 4, 10, 11, 5, 6, 7, 5, 7,
            8, 5, 8, 9, 12, 13, 14, 12, 14, 15
        });
        // w1468985448 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan NorthBC=new Plan(9,new int[]{
            1057, -37191, 4967, -34681, 4287, -33631, 8007, -31231, 8717, -32331, 19887, -25321, 21077, -27221, 17847,
            -28031, 1697, -38161
        },new int[]{
            0, 1, 8, 1, 2, 3, 1, 3, 4, 1, 4, 8, 4, 5, 7, 4, 7, 8, 5, 6, 7
        });
        // w268641325 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Bravo=new Plan(7,new int[]{
            -3095, -45257, -685, -43737, -225, -44467, 595, -45977, 8235, -57947, 14745, -68347, 12315, -69857
        },new int[]{
            0, 1, 2, 0, 2, 3, 0, 3, 4, 0, 4, 6, 4, 5, 6
        });
        // w268641330 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Delta=new Plan(79,new int[]{
            27926, -8939, 28246, -5649, 28136, -4199, 29946, -4299, 30216, -3529, 30866, -3709, 30816, -4349, 34786,
            -4569, 34946, -4129, 35126, -3799, 35746, -3979, 35706, -4629, 39746, -4859, 40076, -4079, 40676, -4239,
            40646, -4909, 45496, -5189, 45836, -4439, 46396, -4599, 46356, -5239, 48916, -5389, 50256, -3689, 49886,
            -3099, 50346, -2699, 50776, -3029, 53326, 221, 52926, 791, 53406, 1211, 53846, 871, 56666, 4461, 56246,
            5041, 56876, 5571, 58176, 4581, 58426, 4901, 84126, 3441, 83946, 251, 58496, 1701, 56526, -799, 57636,
            -1749, 57706, -589, 61616, -809, 60726, -16149, 56836, -15919, 56916, -14659, 55636, -15449, 56916,
            -17529, 82236, -18969, 82106, -21369, 56286, -19899, 55126, -20619, 54136, -19029, 53496, -19179, 53286,
            -18579, 53706, -18319, 51986, -15529, 51316, -15689, 51086, -15079, 51526, -14799, 49806, -12009, 49146,
            -12169, 48916, -11549, 49356, -11269, 48656, -10139, 44436, -9899, 44276, -10559, 43576, -10389, 43596,
            -9849, 39506, -9609, 39316, -10219, 38616, -10029, 38646, -9569, 34546, -9329, 34356, -9959, 33726, -9779,
            33766, -9289, 29986, -9069, 29746, -9659, 29126, -9469, 29156, -9029
        },new int[]{
            0, 1, 78, 1, 2, 3, 1, 3, 6, 1, 6, 75, 1, 75, 78, 3, 4, 6, 4, 5, 6, 6, 7, 74, 6, 74, 75, 7, 8, 11, 7, 11,
            71, 7, 71, 74, 8, 9, 10, 8, 10, 11, 11, 12, 70, 11, 70, 71, 12, 13, 15, 12, 15, 67, 12, 67, 70, 13, 14,
            15, 15, 16, 66, 15, 66, 67, 16, 17, 19, 16, 19, 63, 16, 63, 66, 17, 18, 19, 19, 20, 62, 19, 62, 63, 20,
            21, 61, 20, 61, 62, 21, 22, 24, 21, 24, 38, 21, 38, 43, 21, 43, 61, 22, 23, 24, 24, 25, 37, 24, 37, 38,
            25, 26, 28, 25, 28, 37, 26, 27, 28, 28, 29, 36, 28, 36, 37, 29, 30, 31, 29, 31, 32, 29, 32, 36, 32, 33,
            36, 33, 34, 36, 34, 35, 36, 38, 39, 40, 38, 40, 43, 40, 41, 43, 41, 42, 43, 43, 44, 57, 43, 57, 58, 43,
            58, 61, 44, 45, 53, 44, 53, 54, 44, 54, 57, 45, 46, 47, 45, 47, 48, 45, 48, 50, 45, 50, 53, 48, 49, 50,
            50, 51, 53, 51, 52, 53, 54, 55, 57, 55, 56, 57, 58, 59, 61, 59, 60, 61, 63, 64, 65, 63, 65, 66, 67, 68,
            70, 68, 69, 70, 71, 72, 74, 72, 73, 74, 75, 76, 78, 76, 77, 78
        });
        // w268641332 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Echo=new Plan(17,new int[]{
            21762, 11634, 22072, 12604, 25392, 17784, 33302, 29814, 32712, 31184, 41882, 45194, 42862, 45204, 49342,
            55114, 52422, 53094, 44592, 41114, 44972, 40204, 36262, 26884, 34792, 26864, 24582, 11254, 23802, 11774,
            23332, 10994, 21942, 11904
        },new int[]{
            0, 1, 16, 1, 2, 14, 1, 14, 16, 2, 3, 12, 2, 12, 13, 2, 13, 14, 3, 4, 11, 3, 11, 12, 4, 5, 9, 4, 9, 10, 4,
            10, 11, 5, 6, 9, 6, 7, 8, 6, 8, 9, 14, 15, 16
        });
        // w268641334 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Foxtrot=new Plan(19,new int[]{
            -4547, 43262, -2597, 45442, 153, 42972, 1413, 43472, 1813, 43272, 2643, 43002, 5173, 45882, 7353, 43852,
            5103, 41402, 3373, 35022, 3943, 24602, 4113, 20582, 1673, 20462, 1413, 24442, 993, 24422, 503, 33292, 543,
            33492, 473, 34862, -2027, 41002
        },new int[]{
            0, 1, 18, 1, 2, 18, 2, 3, 4, 2, 4, 5, 2, 5, 18, 5, 6, 8, 5, 8, 9, 5, 9, 17, 5, 17, 18, 6, 7, 8, 9, 10, 15,
            9, 15, 16, 9, 16, 17, 10, 11, 13, 10, 13, 15, 11, 12, 13, 13, 14, 15
        });
        // w268641335 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Golf=new Plan(17,new int[]{
            -33913, 51485, -30023, 51685, -28633, 24665, -27763, 24715, -27693, 23615, -28583, 23565, -28523, 22485,
            -28073, 22515, -27863, 18395, -28433, 18365, -28413, 17825, -31893, 17645, -31913, 18205, -32663, 18165,
            -32873, 22285, -32413, 22305, -33043, 36395
        },new int[]{
            0, 1, 16, 1, 2, 16, 2, 3, 4, 2, 4, 5, 2, 5, 15, 2, 15, 16, 5, 6, 15, 6, 7, 8, 6, 8, 9, 6, 9, 12, 6, 12,
            15, 9, 10, 12, 10, 11, 12, 12, 13, 15, 13, 14, 15
        });
        // w268641337 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Hotel=new Plan(39,new int[]{
            -60849, 605, -59639, 1955, -59029, 985, -56839, 2365, -57179, 2915, -55969, 4275, -55359, 3305, -53169,
            4685, -53509, 5235, -52299, 6585, -51689, 5615, -49499, 7005, -49839, 7555, -48639, 8905, -48029, 7935,
            -45829, 9315, -46169, 9865, -44969, 11225, -44359, 10245, -42159, 11635, -42509, 12185, -41299, 13535,
            -40689, 12565, -38489, 13945, -38839, 14505, -37629, 15855, -37309, 15335, -37189, 15415, -37549, 15985,
            -36339, 17355, -35369, 15885, -32539, 17705, -31889, 17645, -28409, 17825, -26939, 17845, -15379, 18465,
            -15289, 17275, -32109, 16295, -59749, -1155
        },new int[]{
            0, 1, 2, 0, 2, 38, 2, 3, 38, 3, 4, 6, 3, 6, 38, 4, 5, 6, 6, 7, 38, 7, 8, 10, 7, 10, 38, 8, 9, 10, 10, 11,
            38, 11, 12, 14, 11, 14, 38, 12, 13, 14, 14, 15, 38, 15, 16, 18, 15, 18, 37, 15, 37, 38, 16, 17, 18, 18,
            19, 37, 19, 20, 22, 19, 22, 37, 20, 21, 22, 22, 23, 37, 23, 24, 26, 23, 26, 30, 23, 30, 37, 24, 25, 26,
            26, 27, 30, 27, 28, 29, 27, 29, 30, 30, 31, 37, 31, 32, 37, 32, 33, 37, 33, 34, 37, 34, 35, 36, 34, 36, 37
        });
        // w268641343 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Station=new Plan(88,new int[]{
            -14880, 7780, -14810, 8000, -14360, 8010, -14230, 8070, -14340, 10060, 6820, 11240, 6800, 11730, 8640,
            11770, 13890, 8330, 14890, 7400, 14560, 1030, 14200, 1050, 13950, -2840, 14320, -2890, 13950, -9790,
            12830, -9740, 12760, -11730, 12100, -11690, 12110, -11470, 11520, -11430, 11550, -10910, 11350, -10900,
            11340, -11120, 10890, -11100, 10900, -10880, 10730, -10870, 10690, -11770, 8870, -11680, 8950, -9770,
            8640, -9800, 8520, -9630, 8590, -9480, 8690, -9430, 8970, -9500, 9260, -4550, 8700, -4520, 7970, -3960,
            7850, -4230, 7630, -4280, 7530, -4200, 7490, -4080, 7530, -3970, 7720, -3770, 6590, -2890, 6250, -3040,
            5920, -3090, 4910, -3160, 4900, -2820, 4630, -2600, 5250, -1850, 4150, -990, 3970, -1290, 3770, -1290,
            3700, -1220, 3700, -1040, 3940, -820, 2970, -60, 2790, -360, 2580, -360, 2500, -150, 2750, 110, 1460,
            1130, 300, 1070, 290, 1270, -1510, 2680, -920, 3020, -1760, 3690, -1950, 3390, -2090, 3370, -2190, 3430,
            -2230, 3610, -1970, 3860, -4100, 5570, -4120, 6180, -5310, 6120, -5320, 6330, -5500, 6120, -5670, 6070,
            -5850, 6110, -6040, 6280, -6200, 6270, -6190, 6060, -14450, 5600, -14550, 7390, -14190, 7410, -14210,
            7680, -14350, 7730, -14750, 7660
        },new int[]{
            0, 1, 87, 1, 2, 87, 2, 3, 85, 2, 85, 86, 2, 86, 87, 3, 4, 80, 3, 80, 85, 4, 5, 75, 4, 75, 79, 4, 79, 80,
            5, 6, 7, 5, 7, 8, 5, 8, 55, 5, 55, 56, 5, 56, 60, 5, 60, 61, 5, 61, 65, 5, 65, 66, 5, 66, 71, 5, 71, 73,
            5, 73, 75, 8, 9, 11, 8, 11, 55, 9, 10, 11, 11, 12, 34, 11, 34, 42, 11, 42, 43, 11, 43, 49, 11, 49, 50, 11,
            50, 55, 12, 13, 14, 12, 14, 15, 12, 15, 34, 15, 16, 18, 15, 18, 20, 15, 20, 21, 15, 21, 24, 15, 24, 33,
            15, 33, 34, 16, 17, 18, 18, 19, 20, 21, 22, 24, 22, 23, 24, 24, 25, 33, 25, 26, 27, 25, 27, 28, 25, 28,
            33, 28, 29, 32, 28, 32, 33, 29, 30, 31, 29, 31, 32, 34, 35, 36, 34, 36, 42, 36, 37, 41, 36, 41, 42, 37,
            38, 39, 37, 39, 41, 39, 40, 41, 43, 44, 49, 44, 45, 49, 45, 46, 47, 45, 47, 49, 47, 48, 49, 50, 51, 54,
            50, 54, 55, 51, 52, 54, 52, 53, 54, 56, 57, 60, 57, 58, 59, 57, 59, 60, 61, 62, 63, 61, 63, 65, 63, 64,
            65, 66, 67, 71, 67, 68, 70, 67, 70, 71, 68, 69, 70, 71, 72, 73, 73, 74, 75, 75, 76, 78, 75, 78, 79, 76,
            77, 78, 80, 81, 84, 80, 84, 85, 81, 82, 84, 82, 83, 84
        });
        // w268641346 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan T1A=new Plan(15,new int[]{
            -1420, -32875, 11530, -24885, 13130, -27445, 16850, -25115, 17050, -25395, 17490, -25115, 17460, -25035,
            19620, -23625, 19560, -24795, 19890, -25315, 8720, -32325, 8010, -31225, 4290, -33625, 4960, -34685, 1210,
            -37105
        },new int[]{
            0, 1, 11, 0, 11, 12, 0, 12, 14, 1, 2, 11, 2, 3, 4, 2, 4, 9, 2, 9, 10, 2, 10, 11, 4, 5, 9, 5, 6, 8, 5, 8,
            9, 6, 7, 8, 12, 13, 14
        });
        // w268641352 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan T1Old=new Plan(15,new int[]{
            13326, -23866, 13406, -22496, 14016, -22516, 14276, -17836, 15656, -17916, 15646, -18056, 15796, -18046,
            15916, -14976, 16146, -12076, 21526, -12386, 20916, -22906, 15396, -22596, 15386, -22686, 15276, -22686,
            15196, -23976
        },new int[]{
            0, 1, 2, 0, 2, 14, 2, 3, 5, 2, 5, 11, 2, 11, 13, 2, 13, 14, 3, 4, 5, 5, 6, 11, 6, 7, 9, 6, 9, 10, 6, 10,
            11, 7, 8, 9, 11, 12, 13
        });
        // w268641362 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan NorthLink=new Plan(15,new int[]{
            -27760, 24826, -9850, 25836, -9850, 25736, -8930, 25796, -8910, 25496, -5040, 25716, -5000, 24966, -8870,
            24746, -8820, 23856, -9430, 23816, -9480, 24646, -9770, 24626, -9760, 24446, -17170, 23966, -27690, 23436
        },new int[]{
            0, 1, 13, 0, 13, 14, 1, 2, 13, 2, 3, 4, 2, 4, 10, 2, 10, 11, 2, 11, 13, 4, 5, 6, 4, 6, 7, 4, 7, 10, 7, 8,
            10, 8, 9, 10, 11, 12, 13
        });
        // w268641398 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Main=new Plan(50,new int[]{
            -15589, 23464, 1421, 24444, 1671, 20464, 4111, 20584, 3951, 24604, 18641, 15024, 20691, 13494, 22071,
            12604, 21761, 11634, 21941, 11904, 23331, 10994, 23801, 11774, 27021, 9584, 27641, 3964, 28251, -5656,
            27891, -9086, 27391, -9026, 24161, -8916, 23981, -11726, 24211, -11736, 24131, -13366, 21921, -13206,
            21931, -12976, 21481, -12956, 21531, -12386, 16041, -12066, 15911, -13746, 12911, -13586, 13021, -11836,
            12751, -11816, 12831, -9736, 13941, -9786, 14321, -2886, 13951, -2836, 14201, 1044, 14561, 1034, 14891,
            7404, 13891, 8334, 8641, 11764, 6801, 11734, 3421, 11554, 3461, 11064, -10879, 10244, -10899, 10734,
            -11509, 10704, -11489, 10194, -14339, 10064, -14429, 11684, -14909, 11664, -15379, 18464
        },new int[]{
            0, 1, 2, 0, 2, 49, 2, 3, 40, 2, 40, 43, 2, 43, 49, 3, 4, 5, 3, 5, 38, 3, 38, 39, 3, 39, 40, 5, 6, 37, 5,
            37, 38, 6, 7, 8, 6, 8, 36, 6, 36, 37, 8, 9, 10, 8, 10, 36, 10, 11, 12, 10, 12, 13, 10, 13, 36, 13, 14, 35,
            13, 35, 36, 14, 15, 16, 14, 16, 17, 14, 17, 32, 14, 32, 35, 17, 18, 24, 17, 24, 25, 17, 25, 31, 17, 31,
            32, 18, 19, 20, 18, 20, 22, 18, 22, 24, 20, 21, 22, 22, 23, 24, 25, 26, 28, 25, 28, 31, 26, 27, 28, 28,
            29, 30, 28, 30, 31, 32, 33, 35, 33, 34, 35, 40, 41, 42, 40, 42, 43, 43, 44, 49, 44, 45, 46, 44, 46, 47,
            44, 47, 49, 47, 48, 49
        });
        // w268641405 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan SouthEast=new Plan(6,new int[]{
            22346, -22641, 22636, -17351, 26426, -17561, 26276, -19221, 26156, -22411, 26076, -22851
        },new int[]{
            0, 1, 3, 0, 3, 4, 0, 4, 5, 1, 2, 3
        });
        // w749201920 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan WestLink=new Plan(8,new int[]{
            -27947, 19998, -22247, 20318, -22427, 23678, -17167, 23968, -16867, 18598, -22137, 18308, -22187, 19348,
            -27897, 19038
        },new int[]{
            0, 1, 7, 1, 2, 3, 1, 3, 4, 1, 4, 6, 1, 6, 7, 4, 5, 6
        });
        // w923134613 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan ABLink=new Plan(5,new int[]{
            -20769, -63849, 191, -50449, 851, -51569, -6259, -55979, -20039, -65009
        },new int[]{
            0, 1, 3, 0, 3, 4, 1, 2, 3
        });
        // w923134614 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan BCLink=new Plan(4,new int[]{
            -217, -44474, 23123, -30414, 23963, -31854, 593, -45974
        },new int[]{
            0, 1, 2, 0, 2, 3
        });
        // w96914796 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan TowerWing=new Plan(21,new int[]{
            10596, -14708, 12146, -13738, 13416, -13808, 13426, -13598, 14756, -13668, 14776, -13878, 15486, -13918,
            15426, -14928, 15916, -14978, 15886, -15788, 15376, -15748, 15326, -16618, 13746, -16528, 13236, -25478,
            12276, -26078, 11956, -25558, 12656, -25128, 13146, -16488, 11986, -16428, 12016, -15818, 11496, -16138
        },new int[]{
            0, 1, 19, 0, 19, 20, 1, 2, 19, 2, 3, 4, 2, 4, 5, 2, 5, 7, 2, 7, 12, 2, 12, 17, 2, 17, 19, 5, 6, 7, 7, 8,
            10, 7, 10, 12, 8, 9, 10, 10, 11, 12, 12, 13, 16, 12, 16, 17, 13, 14, 16, 14, 15, 16, 17, 18, 19
        });
        // w688456458 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Alfa=new Plan(66,new int[]{
            -30560, -55320, -32790, -51750, -28420, -49020, -22970, -57740, -24130, -58460, -17850, -68520, -16630,
            -67760, -16770, -67530, -16500, -67360, -16560, -67260, -16020, -66920, -15170, -68280, -17200, -69550,
            -15630, -72070, -14410, -71310, -14550, -71090, -14280, -70910, -14340, -70820, -13800, -70480, -12950,
            -71840, -14980, -73110, -13250, -75890, -12050, -75140, -12190, -74920, -11910, -74750, -11970, -74650,
            -11440, -74310, -10590, -75670, -12600, -76930, -11150, -79250, -10000, -78530, -10150, -78280, -9290,
            -77740, -8160, -79540, -9020, -80080, -9180, -79840, -10330, -80560, -9980, -81130, -13260, -83180,
            -15540, -79540, -16970, -80430, -16810, -80700, -17680, -81250, -18950, -79220, -18100, -78680, -17960,
            -78920, -16490, -78000, -20230, -72010, -21600, -72870, -21440, -73130, -22320, -73680, -23590, -71650,
            -22730, -71120, -22590, -71350, -21190, -70480, -24880, -64560, -26280, -65430, -26110, -65700, -26990,
            -66250, -28260, -64220, -27410, -63680, -27260, -63910, -25840, -63030, -29580, -57040, -29950, -57270,
            -31000, -55600
        },new int[]{
            0, 1, 2, 63, 3, 4, 6, 7, 8, 8, 9, 10, 6, 11, 12, 14, 15, 16, 16, 17, 18, 14, 19, 20, 22, 23, 24, 24, 25,
            26, 22, 27, 28, 30, 31, 32, 35, 33, 34, 36, 37, 38, 40, 41, 42, 45, 43, 44, 48, 49, 50, 53, 51, 52, 56,
            57, 58, 61, 59, 60, 63, 64, 65, 3, 0, 2, 11, 8, 10, 19, 16, 18, 27, 24, 26, 33, 30, 32, 29, 38, 39, 40,
            43, 45, 51, 53, 50, 59, 56, 58, 63, 65, 0, 55, 4, 5, 8, 11, 6, 16, 19, 14, 24, 27, 22, 33, 35, 30, 38, 29,
            36, 43, 40, 42, 48, 50, 53, 59, 61, 56, 3, 63, 0, 5, 6, 12, 13, 14, 20, 21, 22, 28, 29, 30, 35, 46, 40,
            45, 54, 48, 53, 62, 56, 61, 63, 4, 62, 47, 12, 13, 46, 20, 21, 36, 29, 35, 40, 46, 39, 48, 54, 47, 56, 62,
            55, 54, 5, 12, 28, 29, 39, 5, 54, 55, 4, 55, 62, 46, 28, 39, 12, 47, 54, 47, 13, 20, 28, 46, 21, 20, 46,
            47
        });
        // w516989638 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan BaseATC=new Plan(19,new int[]{
            5320, -21790, 3580, -19000, 5540, -17780, 5520, -18090, 5780, -18140, 6080, -18280, 6330, -18490, 6520,
            -18760, 6600, -18910, 6680, -19220, 6690, -19550, 6660, -19710, 6550, -20020, 6370, -20300, 6250, -20410,
            6120, -20520, 5830, -20670, 5680, -20720, 5380, -20750
        },new int[]{
            1, 2, 3, 3, 4, 5, 3, 6, 7, 7, 8, 9, 9, 10, 11, 14, 12, 13, 16, 14, 15, 18, 16, 17, 18, 0, 1, 6, 3, 5, 11,
            7, 9, 14, 11, 12, 18, 14, 16, 3, 18, 1, 7, 18, 3, 18, 11, 14, 7, 11, 18
        });
        // w1172528203 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Shelter0=new Plan(4,new int[]{
            4270, -7410, 5740, -9740, 5220, -10070, 3760, -7730
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1172528204 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Shelter1=new Plan(4,new int[]{
            1730, -3320, 3950, -6890, 3440, -7210, 1210, -3640
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w1172528205 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Shelter2=new Plan(4,new int[]{
            1400, -2840, 900, -3150, -980, -130, -470, 180
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1172528206 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Shelter3=new Plan(4,new int[]{
            -1990, -820, -140, -3800, -410, -3970, -2260, -980
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w1172528210 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Shelter4=new Plan(4,new int[]{
            2130, -8040, -80, -4490, 210, -4310, 2410, -7870
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w1172528211 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Shelter5=new Plan(4,new int[]{
            2460, -8550, 2740, -8380, 4190, -10710, 3920, -10880
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1450228304 in local centimetres, © OpenStreetMap contributors.
        static readonly Plan Shelter6=new Plan(4,new int[]{
            420, -7720, -990, -8620, -4890, -2490, -3480, -1600
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        static readonly Plan[] Footprints={
            Arm0, Arm1, Arm2, Arm3, Arm4, Arm5, Arm6, Charlie, CLink, NorthBC, Bravo, Delta, Echo, Foxtrot, Golf,
            Hotel, Station, T1A, T1Old, NorthLink, Main, SouthEast, WestLink, ABLink, BCLink, TowerWing, Alfa,
            BaseATC, Shelter0, Shelter1, Shelter2, Shelter3, Shelter4, Shelter5, Shelter6
        };
    }
}
