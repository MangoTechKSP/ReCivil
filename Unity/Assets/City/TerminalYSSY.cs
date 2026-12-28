using UnityEngine;

namespace ReCivil {
    // Sydney International, Domestic 2 and 3, and the Sydney 5 control tower.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalYSSY : Form {
        public const double Lat=-33.9373408,Lon=151.1670320;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalYSSY(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var syd=new TerminalYSSY(target,origin,radians,detail);
            syd.International();
            syd.Domestic();
            syd.origin=syd.World(V(1285.21f,0,-901.96f));
            syd.Tower();
        }
        public static bool Covers(float east,float north){
            if(north< -840){
                float dx=east-1284.11f,dz=north+902.96f;
                return dx*dx+dz*dz<=225;
            }
            if(east>800)return north<432?T2.Has(east,north):T3.Has(east,north);
            if(east< -308 || east>308 || north< -333 || north>333)return false;
            return T1.Has(east,north) || Forecourt.Has(east,north) || Walk.Has(east,north);
        }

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
        void Rod(Vector3 a,Vector3 b,float r,int c=Alloy,int n=4)=>Beam(a,b,r,c,Metal,n);

        const float Apron=5.25f,Top=10.2f;
        static readonly Vector3 U=Vector3.up;
        static Vector3 P(float x,float z)=>V(x,0,z);
        static Vector3 Left(Vector3 v)=>V(-v.z,0,v.x);
        static Vector3 At(Vector3 a,float y)=>a+U*y;

        // Only the broad parts of a pier are enclosed at apron level. Narrow
        // fingers are overhead galleries. Their shaded soffits leave open air below.
        void Pier(Plan outline,int[] foot,int trim){
            Cover(outline,Top,Seam);
            for(int j=0;j<outline.Count;j++){
                var a=outline.At(j);var b=outline.At(outline.Next(j));
                var u=b-a;float len=u.magnitude;
                if(!near){Skin(a,b,Apron,Top,Blue,Window);continue;}
                Skin(a,b,Apron,6.2f,Light,Rib);
                Skin(a,b,6.2f,9.37f,Blue,Window);
                Skin(a,b,9.37f,9.68f,Charcoal,Paint);
                Skin(a,b,9.68f,Top,trim,Metal);
                if(len<5)continue;
                var normal=Left(u.normalized);
                var p=At(a,9.62f);var q=At(b,9.62f);
                Roof(p,q,q+normal*.82f,p+normal*.82f,Light,Metal,true);
                Skin(a+normal*.82f,b+normal*.82f,9.53f,9.71f,trim,Paint);
                int count=Mathf.CeilToInt(len/6.8f);
                for(int i=0;i<count;i++){
                    var x=a+u*((i+.5f)/count);
                    var v=u.normalized*.09f;
                    Skin(x-v+normal*.11f,x+v+normal*.11f,6,9.6f,Light,Metal);
                    if(len>23 && (i&1)==1)Rod(At(x,7.89f),At(x+normal*.8f,9.6f),.052f);
                }
            }
            if(near){
                var t=outline.Top;
                for(int j=0;j<t.Length;j+=3)
                    m.Tri(World(outline.At(t[j],Apron)),World(outline.At(t[j+2],Apron)),World(outline.At(t[j+1],Apron)),Slate,Metal);
            }
            for(int i=0;i<foot.Length;i+=2){
                int k=(i+2)%foot.Length;
                var a=P(foot[i]*.01f,foot[i+1]*.01f);var b=P(foot[k]*.01f,foot[k+1]*.01f);
                if(!near){Skin(a,b,-1.2f,Apron,Warm,Stone);continue;}
                Skin(a,b,-1.2f,.75f,Concrete,Stone);
                Skin(a,b,.75f,4.83f,Warm,Rib);
                Skin(a,b,4.83f,Apron,Charcoal,Metal);
                var v=(b-a).normalized;var n=Left(v);int count=Mathf.FloorToInt((b-a).magnitude/18);
                for(int j=0;j<count;j++){
                    var x=Vector3.Lerp(a,b,(j+.5f)/count)+n*.12f;
                    Skin(x-v*2,x+v*2,.15f,3.52f,Slate,Rib);
                    Skin(x-v*2.1f,x+v*2.1f,3.52f,3.91f,trim,Paint);
                    Rod(x-v*2.38f,At(x-v*2.38f,4.92f),.25f,Concrete,6);
                }
            }
        }
        void Link(float x,float z,float r){
            Drum(near?20:9,r,r,Apron-.35f,Top+.15f,Blue,Window,x,z);
            if(!near)return;
            Drum(20,r+.24f,r+.24f,Top-.57f,Top+.35f,Light,Metal,x,z);
            Drum(20,r+.03f,r+.03f,Apron-.41f,Apron+.45f,Warm,Rib,x,z);
            Rod(V(x,-1,z),V(x,Apron,z),.57f,Concrete,12);
        }
        // Roof section between two end points. The two eaves are independently
        // pitched. Alternating splayed frames expose the clerestory around the edge.
        void Gallery(Vector3 a,Vector3 b,float depth,float h1,float h2,float lip,int tint,bool fan=false){
            var u=(b-a).normalized;var n=Left(u);float len=(b-a).magnitude;
            float over=fan?2.7f:1.3f;
            var first=a-u*over;var last=b+u*over;
            var bl=a+n*.5f;var br=b+n*.5f;var fl=a+n*(depth-.5f);var fr=b+n*(depth-.5f);
            var start=At(a,h1);var end=At(b,h1);
            var far=At(a+n*depth,h2);var final=At(b+n*depth,h2);
            Quad(At(br,Top-.05f),At(bl,Top-.05f),start,end,tint,Wall);
            Quad(At(fl,Top-.05f),At(fr,Top-.05f),final,far,tint,Wall);
            Quad(At(bl,Top-.05f),At(fl,Top-.05f),far,start,tint,Wall);
            Quad(At(fr,Top-.05f),At(br,Top-.05f),end,final,tint,Wall);
            var p=At(first-n*over,h1);var q=At(last-n*over,h1);
            var r=At(last+n*(depth+over),h2);var s=At(first+n*(depth+over),h2);
            Roof(p,q,r,s,Slate,Metal,true);
            Roof(p+U*lip,q+U*lip,r+U*lip,s+U*lip,Light,Rib);
            Quad(q,p,p+U*lip,q+U*lip,Shell,Paint);
            Quad(s,r,r+U*lip,s+U*lip,Shell,Paint);
            Quad(p,s,s+U*lip,p+U*lip,Seam,Paint);
            Quad(r,q,q+U*lip,r+U*lip,Seam,Paint);
            if(!near)return;
            int bays=Mathf.CeilToInt(len/(fan?10.5f:8.7f));
            for(int i=0;i<=bays;i++){
                var x=Vector3.Lerp(a,b,(float)i/bays);
                var v=x+n*depth;
                Rod(At(x+n*.38f,Top),At(x-n*.27f,h1),.125f,Shell);
                Rod(At(v-n*.38f,Top),At(v+n*.27f,h2),.125f,Shell);
                Rod(At(x-n*over,h1+lip),At(v+n*over,h2+lip),.095f,Shell);
                if(fan){
                    var leg=At(v+n*.12f,Top);
                    for(int sign=-1;sign<=1;sign+=2){
                        if((i==0 && sign<0)||(i==bays && sign>0))continue;
                        Rod(leg,At(v+u*(sign*3.1f)+n*1.88f,h2),.19f,Shell,6);
                    }
                }
            }
            if(depth>24){
                for(int sign=1;sign<=2;sign++){
                    float k=sign/3f;
                    float y=Mathf.Lerp(h1,h2,k)+lip+.27f;
                    var head=a+n*(depth*k);var tail=b+n*(depth*k);
                    Roof(At(head-n*1.15f,y),At(tail-n*1.15f,y),At(tail+n*1.15f,y),At(head+n*1.15f,y),Ice,Wall);
                    for(int d=-1;d<=1;d+=2)Rod(At(head+n*(d*1.15f),y),At(tail+n*(d*1.15f),y),.17f,Shell);
                    for(int k1=0;k1<=bays*2;k1++){
                        var hinge=Vector3.Lerp(head,tail,(float)k1/(2*bays));
                        Rod(At(hinge-n*1.18f,y),At(hinge+n*1.18f,y),.068f,Shell);
                    }
                }
            }
        }
        // A shell measuring about 2,900 m² above the bifurcation between piers.
        // A shallow crown and four corner supports distinguish the upper steelwork.
        void Bifurcation(Vector3 center,Vector3 axis){
            var normal=Left(axis);
            const float w=29,h=25;
            int div=near?8:2;
            for(int i=0;i<div;i++)for(int j=0;j<div;j++){
                var a=Crown(center,axis,normal,i,j,div);
                var b=Crown(center,axis,normal,i+1,j,div);
                var c=Crown(center,axis,normal,i+1,j+1,div);
                var d=Crown(center,axis,normal,i,j+1,div);
                Roof(a,b,c,d,(i+j)%4==0?Ice:Light,(i+j)%4==0?Wall:Metal);
                if(!near)continue;
                Rod(a,b,.133f,Shell);Rod(a,d,.133f,Shell);
                if((i+j)%2==0)Rod(a,c,.142f,Shell);else Rod(b,d,.142f,Shell);
            }
            for(int k=0;k<4;k++){
                float side=k<2?1:-1;var u=(k%2==0?axis:normal)*side;var v=Left(u);
                float reach=k%2==0?w:h,half=k%2==0?h:w;
                var a=center-u*reach-v*half;var b=center+u*reach-v*half;
                Skin(b,a,15.65f,25.65f,Smoke,Wall);
                Skin(b,a,25.65f,26.24f,Shell,Metal);
                if(!near)continue;
                var pivot=a+u*3+v*2;
                Rod(At(pivot,Top),At(pivot,21),.62f,Light,12);
                for(int z=-1;z<=1;z++)Rod(At(pivot,21),At(a+u*(6+4*z)-v*.44f,26),.26f,Shell,7);
                Rod(At(a-v*.34f,25.91f),At(b-v*.34f,25.91f),.38f,Shell,8);
                for(int j=0;j<12;j++){
                    var mid=Vector3.Lerp(a,b,j/12f);
                    Rod(At(mid-v*.16f,15.65f),At(mid-v*.16f,25.7f),.119f,Light);
                }
            }
        }
        static Vector3 Crown(Vector3 c,Vector3 u,Vector3 n,int i,int j,int max){
            float a=2f*i/max-1,b=2f*j/max-1;
            return c+u*(29*a)+n*(25*b)+U*(26.2f+1.8f*(1-a*a)*(1-b*b));
        }

        // Landside roofs retain their own survey outlines, open underneath.
        void Porch(Plan p,float h){
            Cover(p,h,Shell);
            for(int i=0;i<p.Count;i++){
                var a=p.At(i);var b=p.At(p.Next(i));
                Skin(a,b,h-.69f,h,Seam,Paint);
                if(!near)continue;
                int segments=Mathf.CeilToInt((b-a).magnitude/14);
                for(int j=0;j<segments;j++){
                    var x=Vector3.Lerp(a,b,(j+.5f)/segments);
                    if(j==0 && (b-a).magnitude<6)continue;
                    var inward=-Left((b-a).normalized);
                    var basePt=x+inward*1.4f;
                    Rod(At(basePt,-1),At(basePt,h-2.4f),.195f,Light,8);
                    for(int k=-1;k<=1;k+=2)Rod(At(basePt,h-2.4f),At(x+(b-a).normalized*k*2.35f,h-.38f),.148f,Shell,6);
                }
            }
            if(near)for(int j=0;j<p.Top.Length;j+=3)
                m.Tri(World(p.At(p.Top[j],h-.69f)),World(p.At(p.Top[j+2],h-.69f)),World(p.At(p.Top[j+1],h-.69f)),Seam,Metal);
        }
        // Centres sampled on the narrow sections of the international galleries.
        // Keep the freestanding supports outside the mapped bridge centre lines.
        static readonly int[] Supports={
            -2961,-3208,-2842,-3182,-2722,-3179,-1740,-2033,-1820,-2153,-1900,-2273,
            -2479,-504,171,2018,622,2334,1056,1206,1066,1346,965,1448,2234,899,
            2924,766,2984,822,1768,-363,1876,-361,1983,-359,2045,-1196,2126,-1112,
            2206,-1028,2220,-1687,2335,-1749,1631,-1261,1533,-1361,1385,-561,1282,-656,
            1056,32,-985,-1313,-950,-1439,-788,-2013,-753,-2140,-649,-2360,-549,-2272,
            -449,-2185,-1133,-2810,-1147,-2961,-1124,-2705,-1811,-2956,-1882,-3083,-1756,-2858
        };
        void International(){
            Pier(T1,T1Base,Shell);
            if(near)for(int i=0;i<Supports.Length;i+=2){
                var p=P(Supports[i]*.1f,Supports[i+1]*.1f);
                Rod(At(p,-.66f),At(p,Apron),.334f,Alloy,8);
                Rod(At(p,-.25f),At(p,.68f),.53f,Warm,8);
            }
            Link(204.86f,-32.7f,2.46f);
            var u=P(.368f,.93f).normalized;
            var v=-Left(u);
            var a=P(-142.25f,30.49f);
            // Long front hall and the separately mapped western extension.
            Gallery(a+u*213+v*5,a-u*12+v*5,86,17.6f,18.3f,1,Blue,true);
            Gallery(P(-80,132.6f),P(-126.8f,11.5f),49,19.5f,19.1f,.84f,Smoke);
            Gallery(a+u*147+v*91,a+u*42+v*91,57,16,17.5f,.82f,Blue);
            Gallery(P(-150,10),P(-216,-35),38,14.65f,15.7f,.83f,Smoke);
            // Approaches to the international piers.
            Gallery(P(13,15),P(125,25),47,14.38f,14.1f,.75f,Blue);
            Gallery(P(-146,-110),P(-116,-76),14,14,14.75f,.68f,Blue);
            Gallery(P(-137,-154),P(-115,-231),24,14.15f,14.7f,.65f,Smoke);
            Gallery(P(-169,-244),P(-98,-226),22,14.7f,15.25f,.74f,Blue);
            Gallery(P(137,7),P(186,-174),17,12.9f,12.6f,.51f,Smoke);
            Gallery(P(170,51),P(277,73),19,13.2f,13.8f,.47f,Blue);
            Bifurcation(a+u*97+v*118,u);
            Porch(Forecourt,12.65f);
            Porch(Walk,5.4f);
            Front(a,u,v);
            if(near){
                Plant(P(-98.7f,-35),u,4);
                Plant(P(37,151.4f),v,3);
                Plant(P(79.7f,97),v,3);
                Plant(P(149.3f,36.5f),u,4);
                Plant(P(-149,-261.4f),u,2);
                Plant(P(-166.7f,-76.2f),v,4);
            }
        }
        // Small roof plant refuges, kept low and clustered around service risers.
        void Plant(Vector3 point,Vector3 axis,int bays){
            var side=Left(axis);float angle=Mathf.Atan2(axis.z,axis.x);
            for(int i=0;i<bays;i++){
                var p=point+axis*(5.4f*(i-(bays-1)*.5f));
                Box(5.22f,7.03f,Top,Top+.51f,Slate,Metal,p.x,p.z,angle);
                Loft(Rect(4.9f,6.7f,Top+.51f,p.x,p.z,angle),Rect(4.56f,6.39f,Top+2.38f,p.x,p.z,angle),Seam,Rib);
                for(int j=-1;j<=1;j+=2){
                    var c=p+side*(j*1.58f);
                    Drum(12,1.21f,1.31f,Top+2.38f,Top+2.77f,Slate,Metal,c.x,c.z);
                    Rod(At(c-side*1.27f,Top+2.84f),At(c+side*1.27f,Top+2.84f),.06f,Light);
                    Rod(At(c-axis*1.27f,Top+2.84f),At(c+axis*1.27f,Top+2.84f),.06f,Light);
                }
            }
        }
        void Front(Vector3 a,Vector3 u,Vector3 v){
            // Horizontal sun shades over the check-in wall, with bracing on the
            // taller fascia. The raised departures pavement stays open below.
            var first=a+u*58+v*2.78f;var last=a+u*226+v*2.78f;
            if(!near){
                Deck(first,last,-v,15.35f,5.75f);
                return;
            }
            for(int i=0;i<5;i++){
                float h=12.25f+i*1.12f;
                var p=At(first,h);var q=At(last,h);
                Roof(p,q,q-v*1.17f+U*.17f,p-v*1.17f+U*.17f,Light,Metal,true);
                Rod(p-v*1.17f+U*.17f,q-v*1.17f+U*.17f,.085f,Light);
            }
            for(int j=0;j<=28;j++){
                var b=Vector3.Lerp(first,last,j/28f);
                Rod(At(b,5.7f),At(b-v*1.19f,17.6f),.137f,Light,6);
                if((j%2)==0)Rod(At(b-v*1.1f,13.2f),At(b-v*8,12.8f),.087f,Light);
            }
            Deck(first,last,-v,15.35f,5.75f);
            var c=At(first,12.36f);var d=At(last,12.36f);
            Roof(c,d,d-v*8.4f+U*.55f,c-v*8.4f+U*.55f,Shell,Metal,true);
            Rod(c-v*8.4f+U*.55f,d-v*8.4f+U*.55f,.31f,Light,8);
            for(int j=0;j<14;j++){
                var x=Vector3.Lerp(first,last,(j+.5f)/14f);
                Rod(At(x-v*6.25f,5.73f),At(x-v*6.25f,11.1f),.22f,Light,8);
                for(int k=-1;k<=1;k+=2)
                    Rod(At(x-v*6.25f,11.1f),At(x-v*8.4f+u*(k*3.6f),12.93f),.159f,Light,6);
            }
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            void Lane(Vector3 a,Vector3 b,Vector3 n,float width){
                deck.Quad(a,b,b+n*width,a+n*width);
            }
            var u=P(.368f,.93f).normalized;var v=-Left(u);var p=P(-142.25f,30.49f);
            Lane(p+u*58+v*2.78f,p+u*226+v*2.78f,-v,15.35f);
            var edge=P(1060,399.15f);var tip=P(1305,355.9f);
            var normal=Left((tip-edge).normalized);
            Lane(edge,tip,normal,22.4f);
            Lane(P(1086,514.9f),P(1200,494.9f),-normal,17.9f);
            return deck.Build(origin,RoadFloor.Levels.First);
        }
        void Deck(Vector3 a,Vector3 b,Vector3 n,float width,float h){
            var c=a+n*width;var d=b+n*width;
            Roof(At(a,h),At(b,h),At(d,h),At(c,h),Road,Stone);
            Roof(At(a,h-.77f),At(b,h-.77f),At(d,h-.77f),At(c,h-.77f),Concrete,Stone,true);
            var normal=Left((b-a).normalized);
            if(Vector3.Dot(n,normal)>0)Skin(c,d,h-.77f,h+.78f,Light,Stone);
            else Skin(d,c,h-.77f,h+.78f,Light,Stone);
            if(!near)return;
            int count=Mathf.CeilToInt((b-a).magnitude/18);
            for(int i=0;i<count;i++){
                var p=Vector3.Lerp(a,b,(i+.5f)/count)+n*(width*.67f);
                Rod(At(p,-1),At(p,h-.72f),.63f,Concrete,10);
                Rod(At(p-n*4.15f,h-1.04f),At(p+n*4.15f,h-1.04f),.58f,Warm);
            }
            for(int j=0;j<3;j++){
                var back=n*(width*(.23f+.31f*j));
                Roof(At(a+back,h+.028f),At(b+back,h+.028f),At(b+back+n*.14f,h+.028f),At(a+back+n*.14f,h+.028f),Shell,Paint);
            }
        }
        void Domestic(){
            Pier(T2,T2Base,Shell);
            // BVN's departures hall slopes up toward the apron, with the opposite
            // pitch on the roadway canopy. The two cable pylons sit outside the roof.
            var edge=P(1060,399.15f);var tip=P(1305,355.9f);
            var u=(tip-edge).normalized;var v=Left(u);
            Gallery(tip-v*1.18f,edge-v*1.18f,40.5f,18.3f,21.76f,.87f,Blue,true);
            CableBridge(edge,tip,u,v);
            Gallery(P(1133,48),P(1175,282),14,12.7f,13.88f,.68f,Blue);
            Gallery(P(940,191),P(966,333),11,13.4f,13.1f,.71f,Smoke);
            Gallery(P(978,354),P(1067,337),16,14.1f,14.68f,.67f,Smoke);
            Gallery(P(1147,304),P(1200,295),17,14.85f,15,.59f,Blue);
            Gallery(P(1015,385),P(1009,418),9,12,12.47f,.72f,Smoke);
            Rotunda(933.5f,176.91f,10.8f,12.71f,15);
            if(near){
                Plant(P(1104.2f,332.2f),u,3);
                Plant(P(982.2f,336.2f),u,2);
                for(int j=0;j<12;j++){
                    var pt=P(1127.5f,54)+P(3.58f,20.21f)*j;
                    for(int sign=-1;sign<=1;sign+=2){
                        var foot=pt+u*(sign*6.8f);
                        Rod(At(foot,Top),At(foot+v*1.54f,11.57f),.162f,Light);
                        Rod(At(foot+v*1.54f,11.57f),At(foot+v*4.2f,11.57f),.172f,Light);
                    }
                }
            }
            Pier(T3,T3Base,Light);
            Link(887.72f,611.59f,2.75f);Link(894.3f,610.65f,2.32f);
            Rotunda(921.58f,620.3f,28.75f,14.3f,38);
            Gallery(P(1000,574),P(1234,533),39,18.2f,17.2f,.98f,Smoke);
            Gallery(P(1025,557),P(1222,522.6f),16,15.8f,15.68f,.66f,Blue);
            Gallery(P(1090,517),P(1196,498.5f),17,14.8f,15.4f,.67f,Ice);
            Gallery(P(967,605),P(1174,569),16,13.75f,14.3f,.87f,Blue);
            Gallery(P(1013,445),P(1021,498),19,13.48f,14.2f,.55f,Smoke);
            Gallery(P(945,497),P(1002,487),12,12.6f,12.96f,.47f,Blue);
            if(near){
                Plant(P(996.9f,530.8f),u,3);
                Plant(P(1250.1f,547.6f),u,3);
                Plant(P(982.6f,583.3f),u,4);
            }
            var a=P(1086,514.9f);var b=P(1200,494.9f);
            Deck(a,b,-v,17.9f,5.92f);
            var c=At(a,11.76f);var d=At(b,11.76f);
            Roof(c,d,d-v*11+U*1.13f,c-v*11+U*1.13f,Shell,Metal,true);
            Rod(c-v*11+U*1.13f,d-v*11+U*1.13f,.41f,Light,near?10:5);
            for(int j=0;j<8;j++){
                var root=Vector3.Lerp(a,b,(j+.5f)/8)-v*7;
                Rod(At(root,5.85f),At(root,12.56f),.29f,Light,near?10:4);
                if(!near)continue;
                for(int k=-1;k<=1;k+=2)Rod(At(root,10.05f),At(root-v*4.05f+u*(4.25f*k),12.95f),.143f,Shell,6);
            }
        }

        void Rotunda(float x,float z,float r,float y,int panels){
            int count=near?panels*2:panels;
            Drum(count,r*.953f,r,Top-.05f,y,Blue,Wall,x,z);
            Drum(count,r+.85f,r+1.26f,y,y+.78f,Light,Metal,x,z);
            Drum(count,r*.836f,r*.703f,y+.78f,y+2.64f,Seam,Rib,x,z);
            if(!near)return;
            Drum(count,r*.535f,r*.535f,y+2.64f,y+3.01f,Slate,Metal,x,z);
            Drum(count,r*.538f,r*.48f,y+3.01f,y+3.62f,Ice,Wall,x,z);
            var c=P(x,z);
            for(int i=0;i<panels;i++){
                float t=i*2*Mathf.PI/panels;
                Rod(c+Polar(r*.96f,Top,t),c+Polar(r+.28f,y,t),.176f,Light,6);
                Rod(c+Polar(r*.844f,y+.78f,t),c+Polar(r*.705f,y+2.68f,t),.113f,Shell);
                if((i%2)==0){
                    Rod(c+Polar(r-.23f,y-2.05f,t),c+Polar(r+1.13f,y+.15f,t),.124f,Light,6);
                }
            }
        }
        void CableBridge(Vector3 a,Vector3 b,Vector3 u,Vector3 v){
            const float deck=5.97f;
            Deck(a,b,v,22.4f,deck);
            var p=At(a,12.36f);var q=At(b,12.36f);
            var c=p+v*3.8f+U*.27f;var d=q+v*3.8f+U*.27f;
            var tip=c+v*12.9f+U*1.63f;var end=d+v*12.9f+U*1.63f;
            Roof(p,q,d,c,Ice,Wall,true);
            Roof(c,d,end,tip,Shell,Rib,true);
            Rod(tip,end,.32f,Shell,near?10:5);
            if(near){
                for(int j=0;j<=32;j++){
                    float f=j/32f;var pt=Vector3.Lerp(a,b,f);
                    var back=Vector3.Lerp(p,q,f);var top=Vector3.Lerp(tip,end,f);
                    Rod(back,top,.14f,Light,6);
                    Rod(back,back-U*1.02f,.127f,Light);
                    Rod(back-U*1.02f,top-U*.24f,.129f,Light);
                    for(int k=0;k<6;k++){
                        var first=Vector3.Lerp(back,top,k/6f);var last=Vector3.Lerp(back,top,(k+1)/6f);
                        Rod(first-U*((k%2==0)?.88f:0),last-U*((k%2==0)?0:.84f),.069f,Light);
                    }
                    var leg=At(pt+v*4.92f,deck);
                    Rod(leg,back+v*3.96f+U*.23f,.217f,Light,8);
                    Rod(At(pt+v*.03f,10),At(pt+v*.08f,18),.146f,Light);
                }
            }
            for(int j=0;j<2;j++){
                var mid=Vector3.Lerp(a,b,(1+2*j)*.25f);
                for(int side=-1;side<=1;side+=2){
                    var pier=mid+v*(13.3f+side*10.7f);
                    var peak=At(mid+v*(13.3f+side*1.04f),33.8f);
                    for(int k=-1;k<=1;k+=2){
                        Rod(At(pier+u*(k*1.21f),-1),peak+u*(k*1.17f),.48f,Light,near?10:5);
                        if(near){
                            Rod(peak+u*(k*1.17f),peak+u*(k*1.17f)-U*4.2f,.53f,Slate,8);
                            Rod(At(pier+u*(k*1.21f),-.45f),At(pier+u*(k*1.21f),4.05f),.88f,Concrete,9);
                        }
                        for(int n=1;n<=4;n++){
                            var anchor=At(pier+u*(k*(12.7f*n+5)),deck+.4f);
                            var head=peak+u*(k*1.17f)-U*(3.67f-.74f*n);
                            Rod(anchor,head,.126f,Alloy,near?6:3);
                            if(near)Rod(anchor,Vector3.Lerp(anchor,head,.052f),.242f,Shell,7);
                        }
                    }
                    if(!near)continue;
                    for(int n=0;n<5;n++)Rod(peak-u*1.27f-U*n*.88f,peak+u*1.27f-U*n*.88f,.206f,Slate,6);
                }
            }
        }
        // Sydney 5. The shaft itself is vertical. Three post-tensioned stays,
        // the northern lift and a separate open spiral give it an asymmetric profile.
        const int Ocean=0x305774, Amber=0xe6ae3b, Clear=0x75a1ac;
        void Tower(){
            float pi=Mathf.PI;
            var shift=P(-1.1f,-1);
            int steps=near?72:24;
            for(int i=0;i<steps;i++){
                float a=(402-304f*i/steps)*pi/180,b=(402-304f*(i+1)/steps)*pi/180;
                var x=shift+Polar(14.81f,0,a);var y=shift+Polar(14.81f,0,b);
                var p=shift+Polar(7.38f,0,a);var q=shift+Polar(7.38f,0,b);
                if(near){
                    Skin(x,y,-1,1.13f,Concrete,Stone);
                    Skin(x,y,1.13f,3.74f,Blue,Window);
                    Skin(x,y,3.74f,4.35f,Light,Metal);
                    Rod(At(x,1.05f),At(x,3.91f),.12f,Light);
                }else Skin(x,y,-1,4.35f,Blue,Metal);
                Skin(q,p,-1,4.35f,Warm,Stone);
                if(i==0)Skin(p,x,-1,4.35f,Seam,Metal);
                if(i+1==steps)Skin(y,q,-1,4.35f,Light,Metal);
                Roof(At(x,4.35f),At(y,4.35f),At(q,4.35f),At(p,4.35f),Light,Metal);
            }
            var stair=Polar(7.1f,0,.64f);
            Drum(near?30:12,2.46f,2.46f,-.8f,5.1f,Light,Stone,stair.x,stair.z);
            // Glazed reception projects into the courtyard from the south.
            for(int i=0;i<(near?16:5);i++){
                float a=-.58f-i*1.97f/(near?16:5),b=-.58f-(i+1)*1.97f/(near?16:5);
                var p=shift+Polar(4.39f,0,a);var q=shift+Polar(4.39f,0,b);
                var x=shift+Polar(7.41f,0,a);var y=shift+Polar(7.41f,0,b);
                Skin(q,p,-.35f,3.92f,Smoke,Wall);
                Roof(At(x,3.92f),At(y,3.92f),At(q,3.92f),At(p,3.92f),Seam,Metal);
                if(i==0)Skin(p,x,-.35f,3.92f,Blue,Window);
                if(i+1==(near?16:5))Skin(y,q,-.35f,3.92f,Blue,Window);
                if(near)Rod(p,At(p,3.92f),.088f,Light);
            }
            Drum(near?36:12,1.25f,1.25f,-.6f,20,Shell,Stone);
            Drum(near?32:10,1.23f,1.05f,20,31.46f,Light,Metal);
            Box(2.08f,2.28f,-.54f,31.19f,Clear,Wall,0,2.42f);
            if(near){
                for(int side=-1;side<=1;side+=2)for(int j=0;j<2;j++)
                    Rod(V(side*1.08f,0,1.31f+j*2.28f),V(side*1.08f,31.26f,1.31f+j*2.28f),.139f,Amber,7);
                for(int j=1;j<16;j++){
                    float h=j*1.95f;
                    Box(2.27f,2.49f,h,h+.113f,Amber,Paint,0,2.42f);
                    if(j<11)Drum(28,1.266f,1.266f,h,h+.066f,Alloy,Metal);
                }
            }
            Spiral();
            for(int k=0;k<3;k++){
                float a=pi*.5f+k*2*pi/3;
                var dir=Polar(1,0,a);var side=Left(dir);
                var root=shift+dir*14.48f;
                var tip=dir*7.18f;
                Rod(At(root,-.34f),At(root,4.87f),.56f,Warm,near?14:6);
                for(int j=-1;j<=1;j+=2){
                    var start=At(root+side*(j*.28f),4.69f);
                    var end=At(tip+side*(j*2.07f),30.56f);
                    Rod(start,end,.097f,Steel,near?7:3);
                    Rod(At(dir*.84f,20.1f),end,.24f,Light,near?9:4);
                    if(near){
                        Rod(start,Vector3.Lerp(start,end,.092f),.171f,Alloy,8);
                        Rod(end,Vector3.Lerp(start,end,.901f),.176f,Alloy,8);
                        Rod(At(dir*.94f+side*(j*.4f),25.63f),end,.15f,Shell,7);
                        Rod(At(dir*1.17f,29.92f),end,.39f,Alloy,9);
                    }
                    // Paired cylindrical plant, staff and equipment bays.
                    var centre=dir*4.88f+side*(2.64f*j);
                    int sides=near?32:10;
                    Drum(sides,2.94f,2.94f,30.55f,36.48f,Ocean,Wall,centre.x,centre.z);
                    if(near){
                        Drum(sides,2.75f,3.02f,30.23f,30.78f,Alloy,Metal,centre.x,centre.z);
                        Drum(sides,3,2.93f,36.49f,36.77f,Light,Metal,centre.x,centre.z);
                        for(int ring=0;ring<4;ring++){
                            float h=31.78f+ring*1.29f;
                            Loft(Ring(24,2.965f,h,0,1,centre.x,centre.z),Ring(24,2.965f,h+.074f,0,1,centre.x,centre.z),Alloy,Metal,false);
                        }
                        for(int t=-4;t<=4;t++){
                            float theta=a+(t*.311f+.31f*j);
                            Rod(centre+Polar(2.97f,30.72f,theta),centre+Polar(2.97f,36.53f,theta),.044f,Steel);
                        }
                    }
                }
            }
            Drum(near?36:15,3.81f,4.13f,29.94f,36.71f,Alloy,Metal);
            Drum(near?36:18,4.66f,4.66f,36.71f,37.92f,Slate,Metal);
            Drum(near?36:18,4.78f,5.13f,37.92f,38.5f,Light,Metal);
            Drum(18,4.88f,5.88f,38.5f,42.58f,Smoke,Wall);
            Drum(near?54:18,6,6,42.58f,42.85f,Light,Metal);
            if(near)for(int i=0;i<18;i++){
                float a=-i*pi/9;
                var p=Polar(4.94f,38.5f,a);var q=Polar(5.94f,42.61f,a);
                Rod(p,q,.055f,Light,6);
                Rod(Polar(5.13f,37.99f,a),Polar(5.25f,38.62f,a),.065f,Alloy);
                if(i%3==0){
                    Rod(Polar(5.55f,42.85f,a),Polar(5.55f,43.31f,a),.077f,Alloy);
                    var pos=Polar(5.55f,43.35f,a);
                    Drum(10,.117f,.1f,43.28f,43.58f,0xdb4537,Paint,pos.x,pos.z);
                }
            }
            Drum(near?36:12,2.48f,2.14f,42.85f,43.67f,Slate,Metal);
            Rod(V(0,43,0),V(0,51.86f,0),.124f,Steel,near?10:4);
            Drum(near?16:8,.54f,.39f,43.65f,45.61f,Shell,Paint);
            Box(3.72f,.54f,45.42f,45.99f,Shell,Metal,0,0,-.36f);
            if(!near)return;
            for(int i=0;i<9;i++){
                float angle=(i*.68f+.61f);var mast=Polar(4.63f,42.83f,angle);
                var top=mast+U*(1.2f+(i%4)*1.58f);
                Rod(mast,top,.057f,Light,6);
                Rod(mast,mast+U*.68f,.12f,Slate,6);
                if(i%3==1)Rod(top-U*.65f,top+Polar(.61f,-.65f,angle),.068f,Shell,5);
            }
        }

        void Spiral(){
            // Slab, risers, separate edge stringers, hand rails and suspension ties.
            int count=near?132:27;
            for(int i=0;i<count;i++){
                float a=.64f-i*6.59f/count,b=.64f-(i+1)*6.59f/count;
                float h=5.06f+24.88f*i/count,k=5.06f+24.88f*(i+1)/count;
                var p=Polar(5.93f,h,a);var q=Polar(5.93f,k,b);
                var x=Polar(8.13f,h,a);var y=Polar(8.13f,k,b);
                var in1=p-U*.35f;var in2=q-U*.35f;
                var out1=x-U*.35f;var out2=y-U*.35f;
                Roof(in1,in2,out2,out1,Warm,Metal,true);
                Quad(out1,out2,y+U*.51f,x+U*.51f,Light,Rib);
                Quad(in2,in1,p+U*.29f,q+U*.29f,Seam,Metal);
                if(!near)continue;
                float rise=k-h;
                Roof(p+U*rise,q,y,x+U*rise,Light,Metal);
                Quad(x,p,p+U*rise,x+U*rise,Slate,Metal);
                for(int j=0;j<2;j++){
                    var s=j==0?x:p;var e=j==0?y:q;
                    Rod(s+U*1.29f,e+U*1.29f,.063f,Shell,5);
                    if(i%3==0)Rod(s,s+U*1.29f,.051f,Light);
                    if(j==0)Rod(s+U*.91f,e+U*.91f,.043f,Steel);
                }
                if(i%12==0 && i>0 && i<count-8){
                    Rod(out1,Polar(7.29f,30.56f,a),.055f,Light,5);
                    Rod(in1,out1,.112f,Alloy,6);
                }
            }
            var bottom=Polar(6.82f,29.94f,.64f-6.59f);
            Rod(bottom,Polar(2.47f,29.94f,.64f-6.59f),.96f,Steel,near?8:4);
        }
        // r13594723 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan T1=new Plan(347,new int[]{
            -30710, -32110, -30200, -32090, -30220, -31640, -26620, -31560, -26430, -31390, -26250, -31630, -20920,
            -27260, -20910, -26950, -20770, -26390, -23570, -27390, -23770, -27370, -23960, -27220, -24090, -26810,
            -24040, -26640, -23930, -26470, -19330, -24900, -19450, -24290, -18880, -24130, -18660, -23750, -18670,
            -23550, -15960, -18700, -19150, -23490, -19210, -23700, -19480, -23780, -19910, -23560, -16260, -18100,
            -15440, -17800, -14230, -15600, -14120, -15650, -13790, -15040, -14770, -11650, -15100, -11740, -15010,
            -11980, -15250, -12050, -15410, -11510, -15290, -11480, -15420, -10980, -16310, -11220, -16410, -10820,
            -17770, -11180, -17910, -10660, -15410, -9930, -14990, -11380, -14860, -11350, -15380, -9540, -16310,
            -10140, -16490, -9880, -17370, -10460, -18150, -9310, -18260, -9370, -20730, -5700, -21180, -5990, -21740,
            -5120, -21890, -5230, -21710, -5480, -24170, -7140, -25080, -5830, -23880, -5050, -23980, -4880, -25260,
            -5720, -24820, -4320, -24180, -4060, -24180, -4220, -23070, -3510, -21720, -2900, -21930, -2780, -16420,
            980, -15620, 1570, -14870, 2280, -14230, 3050, -13680, 3950, -12650, 6260, -7650, 18780, -5710, 23480,
            -6140, 23660, -5560, 25060, -3500, 24190, -3600, 23920, -3220, 23770, -3150, 23930, -2560, 23700, -2520,
            23800, -1690, 23450, -1580, 23730, -1070, 23530, -770, 24280, -690, 24250, -520, 24680, 230, 24380, 200,
            24310, 480, 24200, 240, 23580, -80, 23700, 20, 23950, -240, 24050, -370, 23720, 1380, 22970, 530, 20880,
            2200, 20190, 2290, 22320, 2810, 22260, 2810, 22030, 3370, 22160, 3160, 23390, 3300, 23420, 3280, 23520,
            3810, 23650, 2710, 28890, 4800, 32450, 3970, 32930, 4080, 33110, 4650, 33260, 5590, 32720, 5700, 32600,
            5800, 32320, 5700, 32150, 5580, 32100, 3620, 28740, 4640, 24060, 4810, 24100, 4860, 23870, 4690, 23830,
            4720, 23680, 4860, 23710, 5170, 22450, 6170, 23910, 5790, 24210, 6480, 25200, 7490, 24500, 5540, 21740,
            5610, 21380, 5400, 21320, 6840, 14730, 8200, 14230, 9310, 12260, 10160, 11380, 10360, 14180, 9180, 14290,
            9190, 14750, 11100, 14620, 10840, 11000, 10720, 10900, 10830, 10720, 10720, 10650, 11120, 10090, 11820,
            8860, 13620, 9980, 14360, 9690, 14040, 7940, 14140, 7880, 14040, 7590, 15260, 7080, 15220, 6970, 15620,
            6830, 15820, 7120, 16380, 6720, 21020, 7730, 20910, 8170, 22510, 9610, 22160, 9980, 23190, 10920, 24010,
            10050, 21670, 7900, 22130, 7980, 22120, 8090, 22270, 8120, 22720, 8670, 27940, 9800, 28350, 7760, 28650,
            7820, 28720, 7630, 29960, 8710, 30060, 8920, 30190, 8940, 30500, 8850, 30710, 8640, 29010, 7010, 28440,
            6890, 28460, 6830, 23540, 5770, 23620, 5410, 23010, 5280, 23100, 4750, 19510, 3940, 19640, 3810, 17780,
            850, 16920, -360, 16720, -310, 17110, -1740, 18260, -1400, 18670, -2810, 17110, -3260, 17140, -3340,
            20360, -3280, 20580, -3240, 20700, -3300, 20830, -3590, 20810, -3880, 17310, -3930, 18410, -7910, 18340,
            -7920, 18630, -8930, 18360, -9000, 18490, -9430, 18720, -9370, 18900, -10040, 19020, -10000, 19600,
            -12050, 19780, -12000, 19830, -12170, 22240, -9650, 22540, -9650, 22830, -9920, 19870, -13020, 20620,
            -15670, 24070, -17540, 24280, -17580, 24370, -17660, 24390, -17980, 24210, -18290, 20870, -16510, 21320,
            -18090, 20560, -18290, 21540, -22350, 21290, -22610, 21150, -22670, 20960, -22690, 20610, -22600, 20310,
            -22660, 20240, -22360, 20330, -22340, 20180, -21730, 20390, -21680, 19700, -18850, 19530, -18870, 19470,
            -18620, 18860, -18770, 17020, -12330, 15050, -14320, 14980, -14480, 14890, -14540, 14610, -14510, 14300,
            -14240, 16680, -11770, 16540, -11630, 16780, -11430, 16540, -10680, 16640, -10660, 16400, -9760, 16280,
            -9790, 15410, -6640, 14970, -6770, 14570, -5360, 12500, -7240, 12350, -7470, 12230, -7480, 11960, -7380,
            11780, -7150, 14370, -4700, 14320, -4510, 14770, -4400, 14000, -1680, 13570, -1800, 12920, 490, 12760,
            450, 12720, 640, 9950, -170, 9750, -300, 9490, -150, 9320, 260, 12780, 1270, 12300, 1530, 12370, 1690,
            740, 730, 840, 230, -630, -60, -730, 450, -4770, -710, -6480, -5010, -10820, -7970, -11560, -9790, -10720,
            -12690, -9750, -12420, -9050, -14940, -9590, -15090, -10200, -12970, -10590, -13090, -8730, -19680, -7770,
            -19420, -7070, -21950, -7630, -22120, -8250, -19910, -8640, -20030, -7680, -23580, -7300, -23460, -7180,
            -23820, -4180, -21200, -3800, -21630, -5870, -23430, -5590, -23750, -5880, -24020, -6190, -23710, -7330,
            -24740, -7310, -24830, -8430, -25170, -7190, -26070, -7040, -25870, -5560, -26970, -5970, -27510, -5430,
            -27890, -5750, -28310, -9630, -25490, -10770, -25790, -10750, -25850, -10820, -25870, -11250, -30390,
            -11190, -30630, -11240, -30740, -11370, -30820, -11550, -30870, -11870, -30830, -11470, -26260, -12070,
            -26430, -11820, -27380, -16110, -28600, -16360, -27660, -16780, -27780, -18930, -31610, -18920, -31750,
            -19080, -31910, -19450, -31870, -19640, -31740, -17450, -27780, -18320, -28030, -18440, -28200, -18930,
            -28620, -19510, -28850, -19930, -28900, -20220, -28860, -20620, -28590, -25520, -32530, -25200, -32920,
            -25580, -33260, -26660, -31990, -29530, -32060, -29520, -32530, -30700, -32570, -460, 18170, 420, 17810,
            400, 16700, 510, 16650, 1390, 18870, 2090, 18840, 2170, 19780, 1180, 20180, 460, 18370, -250, 18670
        },new int[]{
            0, 1, 346, 1, 2, 344, 1, 344, 345, 1, 345, 346, 2, 3, 344, 3, 4, 5, 3, 5, 343, 3, 343, 344, 5, 6, 339, 5,
            339, 340, 5, 340, 343, 6, 7, 333, 6, 333, 334, 6, 334, 335, 6, 335, 336, 6, 336, 339, 7, 8, 333, 8, 9, 14,
            8, 14, 15, 8, 15, 333, 9, 10, 11, 9, 11, 12, 9, 12, 13, 9, 13, 14, 15, 16, 17, 15, 17, 332, 15, 332, 333,
            17, 18, 325, 17, 325, 332, 18, 19, 322, 18, 322, 325, 19, 20, 322, 20, 21, 25, 20, 25, 26, 20, 26, 287,
            20, 287, 292, 20, 292, 312, 20, 312, 322, 21, 22, 23, 21, 23, 24, 21, 24, 25, 26, 27, 28, 26, 28, 287, 28,
            29, 287, 29, 30, 281, 29, 281, 286, 29, 286, 287, 30, 31, 42, 30, 42, 43, 30, 43, 280, 30, 280, 281, 31,
            32, 33, 31, 33, 34, 31, 34, 35, 31, 35, 42, 35, 36, 42, 36, 37, 38, 36, 38, 41, 36, 41, 42, 38, 39, 40,
            38, 40, 41, 43, 44, 280, 44, 45, 46, 44, 46, 48, 44, 48, 50, 44, 50, 66, 44, 66, 279, 44, 279, 280, 46,
            47, 48, 48, 49, 50, 50, 51, 52, 50, 52, 64, 50, 64, 66, 52, 53, 63, 52, 63, 64, 53, 54, 57, 53, 57, 63,
            54, 55, 57, 55, 56, 57, 57, 58, 63, 58, 59, 60, 58, 60, 62, 58, 62, 63, 60, 61, 62, 64, 65, 66, 66, 67,
            279, 67, 68, 278, 67, 278, 279, 68, 69, 277, 68, 277, 278, 69, 70, 277, 70, 71, 277, 71, 72, 349, 71, 276,
            277, 71, 349, 276, 72, 73, 78, 72, 78, 356, 72, 347, 349, 72, 356, 347, 73, 74, 75, 73, 75, 77, 73, 77,
            78, 75, 76, 77, 78, 79, 80, 78, 80, 356, 80, 81, 82, 80, 82, 356, 82, 83, 84, 82, 84, 97, 82, 97, 356, 84,
            85, 86, 84, 86, 95, 84, 95, 97, 86, 87, 94, 86, 94, 95, 87, 88, 89, 87, 89, 94, 89, 90, 93, 89, 93, 94,
            90, 91, 93, 91, 92, 93, 95, 96, 97, 97, 98, 354, 97, 354, 356, 98, 99, 101, 98, 101, 102, 98, 102, 131,
            98, 131, 353, 98, 353, 354, 99, 100, 101, 102, 103, 104, 102, 104, 106, 102, 106, 124, 102, 124, 131, 104,
            105, 106, 106, 107, 117, 106, 117, 118, 106, 118, 121, 106, 121, 122, 106, 122, 124, 107, 108, 117, 108,
            109, 110, 108, 110, 111, 108, 111, 112, 108, 112, 116, 108, 116, 117, 112, 113, 116, 113, 114, 116, 114,
            115, 116, 118, 119, 120, 118, 120, 121, 122, 123, 124, 124, 125, 129, 124, 129, 131, 125, 126, 127, 125,
            127, 128, 125, 128, 129, 129, 130, 131, 131, 132, 352, 131, 352, 353, 132, 133, 134, 132, 134, 273, 132,
            273, 350, 132, 350, 352, 134, 135, 273, 135, 136, 140, 135, 140, 141, 135, 141, 143, 135, 143, 273, 136,
            137, 138, 136, 138, 139, 136, 139, 140, 141, 142, 143, 143, 144, 273, 144, 145, 273, 145, 146, 148, 145,
            148, 150, 145, 150, 272, 145, 272, 273, 146, 147, 148, 148, 149, 150, 150, 151, 152, 150, 152, 272, 152,
            153, 272, 153, 154, 155, 153, 155, 185, 153, 185, 270, 153, 270, 272, 155, 156, 183, 155, 183, 185, 156,
            157, 162, 156, 162, 181, 156, 181, 183, 157, 158, 162, 158, 159, 160, 158, 160, 161, 158, 161, 162, 162,
            163, 181, 163, 164, 165, 163, 165, 179, 163, 179, 181, 165, 166, 179, 166, 167, 168, 166, 168, 179, 168,
            169, 170, 168, 170, 177, 168, 177, 179, 170, 171, 176, 170, 176, 177, 171, 172, 173, 171, 173, 174, 171,
            174, 175, 171, 175, 176, 177, 178, 179, 179, 180, 181, 181, 182, 183, 183, 184, 185, 185, 186, 187, 185,
            187, 270, 187, 188, 261, 187, 261, 263, 187, 263, 270, 188, 189, 190, 188, 190, 191, 188, 191, 261, 191,
            192, 260, 191, 260, 261, 192, 193, 198, 192, 198, 260, 193, 194, 195, 193, 195, 196, 193, 196, 197, 193,
            197, 198, 198, 199, 200, 198, 200, 250, 198, 250, 260, 200, 201, 202, 200, 202, 248, 200, 248, 250, 202,
            203, 248, 203, 204, 205, 203, 205, 247, 203, 247, 248, 205, 206, 207, 205, 207, 245, 205, 245, 247, 207,
            208, 209, 207, 209, 213, 207, 213, 237, 207, 237, 245, 209, 210, 212, 209, 212, 213, 210, 211, 212, 213,
            214, 237, 214, 215, 220, 214, 220, 235, 214, 235, 236, 214, 236, 237, 215, 216, 218, 215, 218, 219, 215,
            219, 220, 216, 217, 218, 220, 221, 222, 220, 222, 235, 222, 223, 232, 222, 232, 233, 222, 233, 235, 223,
            224, 226, 223, 226, 232, 224, 225, 226, 226, 227, 232, 227, 228, 230, 227, 230, 232, 228, 229, 230, 230,
            231, 232, 233, 234, 235, 237, 238, 243, 237, 243, 245, 238, 239, 240, 238, 240, 241, 238, 241, 242, 238,
            242, 243, 243, 244, 245, 245, 246, 247, 248, 249, 250, 250, 251, 252, 250, 252, 260, 252, 253, 258, 252,
            258, 260, 253, 254, 255, 253, 255, 256, 253, 256, 257, 253, 257, 258, 258, 259, 260, 261, 262, 263, 263,
            264, 265, 263, 265, 270, 265, 266, 270, 266, 267, 268, 266, 268, 269, 266, 269, 270, 270, 271, 272, 273,
            274, 275, 273, 275, 276, 273, 276, 350, 276, 349, 350, 281, 282, 285, 281, 285, 286, 282, 283, 285, 283,
            284, 285, 287, 288, 291, 287, 291, 292, 288, 289, 291, 289, 290, 291, 292, 293, 311, 292, 311, 312, 293,
            294, 295, 293, 295, 302, 293, 302, 304, 293, 304, 311, 295, 296, 298, 295, 298, 301, 295, 301, 302, 296,
            297, 298, 298, 299, 300, 298, 300, 301, 302, 303, 304, 304, 305, 311, 305, 306, 307, 305, 307, 308, 305,
            308, 310, 305, 310, 311, 308, 309, 310, 312, 313, 314, 312, 314, 321, 312, 321, 322, 314, 315, 321, 315,
            316, 318, 315, 318, 319, 315, 319, 320, 315, 320, 321, 316, 317, 318, 322, 323, 325, 323, 324, 325, 325,
            326, 332, 326, 327, 332, 327, 328, 329, 327, 329, 330, 327, 330, 331, 327, 331, 332, 336, 337, 339, 337,
            338, 339, 340, 341, 342, 340, 342, 343, 347, 348, 349, 350, 351, 352, 354, 355, 356
        });
        static readonly int[] T1Base=new int[]{
            -20871, -27284, -20860, -26957, -20699, -26311, -23686, -27378, -23890, -27275, -24055, -26755, -23897,
            -26512, -19273, -24933, -19392, -24326, -18847, -24173, -18609, -23762, -18619, -23562, -14209, -15665,
            -14098, -15715, -13736, -15046, -15351, -9461, -16296, -10072, -16477, -9811, -17356, -10391, -18134,
            -9244, -18244, -9304, -20716, -5631, -21165, -5921, -21727, -5048, -21960, -5219, -21781, -5467, -24157,
            -7071, -25010, -5844, -23813, -5066, -24249, -4324, -23046, -3554, -21610, -2905, -21836, -2776, -15588,
            1532, -14833, 2246, -14189, 3021, -13636, 3927, -12604, 6241, -7604, 18761, -5645, 23507, -6075, 23687,
            -5533, 24994, -3563, 24163, -3664, 23891, -3194, 23706, -3123, 23866, -2532, 23635, -2492, 23734, -1662,
            23384, -1552, 23665, -1042, 23465, -875, 23882, 1315, 22943, 465, 20853, 1263, 20523, 432, 18436, -277,
            18736, -526, 18143, 369, 17777, 349, 16668, 537, 16583, 1423, 18819, 2136, 18788, 2321, 21865, 3427,
            22122, 3217, 23351, 3359, 23381, 3338, 23483, 3869, 23613, 2763, 28881, 5136, 32923, 5700, 32599, 5800,
            32320, 5742, 32222, 5545, 32140, 3567, 28748, 4681, 23620, 4823, 23651, 5148, 22330, 5324, 22587, 5552,
            21415, 5341, 21355, 6797, 14693, 8165, 14189, 9270, 12230, 10731, 10716, 10649, 10664, 11078, 10063,
            11802, 8790, 13625, 9924, 14303, 9658, 13985, 7915, 14080, 7858, 13977, 7562, 15197, 7052, 15156, 6940,
            15639, 6770, 15832, 7050, 16369, 6666, 21081, 7692, 21068, 7745, 22187, 7939, 22748, 8625, 27901, 9740,
            28311, 7701, 28618, 7763, 28886, 7035, 28375, 6927, 28395, 6867, 23480, 5808, 23560, 5448, 22953, 5319,
            23043, 4788, 19410, 3969, 19576, 3803, 17738, 878, 16899, -303, 16649, -241, 17075, -1802, 18226, -1462,
            18608, -2776, 17044, -3227, 18347, -7869, 18276, -7879, 18568, -8894, 18297, -8965, 18456, -9491, 18685,
            -9431, 18865, -10104, 18986, -10064, 19565, -12111, 19746, -12061, 19974, -12838, 19814, -13006, 21258,
            -18055, 20500, -18254, 21485, -22335, 21137, -22621, 20964, -22639, 20421, -22500, 20241, -21767, 20450,
            -21717, 19738, -18795, 19568, -18815, 19507, -18559, 18895, -18710, 16605, -10718, 16702, -10699, 16436,
            -9700, 16315, -9730, 15445, -6578, 15004, -6708, 14391, -4544, 14832, -4436, 14035, -1618, 13605, -1738,
            12955, 550, 12750, 499, 12720, 640, 11483, 278, 11342, 798, 12911, 1256, 12364, 1552, 12449, 1747, 680,
            775, 781, 269, -591, -1, -691, 513, -4807, -669, -6521, -4977, -10861, -7937, -11613, -9787, -8693,
            -19994, -7715, -23643, -7332, -23522, -7037, -24408, -7515, -24840, -8541, -25151, -7180, -26139, -7030,
            -25940, -5630, -26980, -6293, -27853, -9620, -25436, -10860, -25762, -10887, -26043, -12131, -26395,
            -11881, -27345, -16075, -28538, -16325, -27598, -17474, -27926, -17348, -27699, -18351, -27987, -18956,
            -28577, -19522, -28801, -20202, -28812, -20623, -28528, -25918, -32786, -26601, -31982
        };
        // w57010954 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan T2=new Plan(224,new int[]{
            92086, 17631, 92126, 18021, 92256, 18351, 92466, 18621, 92716, 18821, 92986, 18911, 93036, 19181, 92676,
            19251, 92696, 19861, 92356, 20901, 92326, 21221, 92376, 21601, 93046, 21491, 93076, 21721, 93466, 21651,
            93916, 24161, 93336, 24271, 93366, 24581, 93296, 25111, 92996, 25991, 92976, 26341, 93026, 26631, 93916,
            26471, 93966, 26751, 94356, 26681, 94906, 29881, 94316, 29981, 94326, 30581, 93956, 31741, 93996, 32361,
            94106, 32351, 94136, 32541, 95316, 32371, 95506, 33421, 95106, 33491, 95196, 33901, 95066, 34261, 95056,
            34501, 95186, 34981, 95446, 35301, 95496, 35641, 95296, 35671, 95286, 36381, 94986, 37321, 94956, 37751,
            95036, 38161, 96566, 37891, 96506, 37431, 97176, 37311, 97266, 37781, 98446, 37591, 98606, 37521, 99076,
            37091, 99496, 36501, 99676, 36131, 102886, 37031, 102936, 37241, 100246, 37731, 99476, 41491, 99716,
            41551, 99386, 42991, 101136, 42711, 101906, 42081, 102446, 39511, 103916, 39261, 103776, 38341, 104686,
            38181, 104776, 38681, 103976, 38821, 104196, 40111, 105726, 39851, 105726, 40021, 106686, 39861, 108176,
            39471, 131366, 35411, 130996, 32731, 130676, 31011, 125886, 31861, 125826, 31511, 122026, 32181, 121836,
            31031, 120916, 30401, 120366, 30491, 119996, 28281, 118766, 28481, 118656, 27871, 119016, 27811, 118876,
            27001, 118516, 27051, 118286, 25741, 118056, 25781, 117896, 24871, 118146, 24841, 117886, 23401, 118246,
            23351, 118106, 22541, 117746, 22601, 117496, 21091, 116906, 21191, 116646, 19761, 117216, 19651, 116976,
            18191, 117346, 18131, 117206, 17341, 116846, 17401, 116716, 16611, 115916, 16761, 115626, 14981, 116356,
            14851, 115926, 12271, 115696, 12311, 115566, 11591, 114936, 11721, 114956, 11201, 115126, 10711, 115386,
            10191, 115696, 10151, 115276, 7611, 114626, 7721, 113976, 4001, 113526, 4071, 113516, 4021, 113846, 3961,
            113686, 3051, 113356, 3121, 113446, 3651, 112996, 3741, 113086, 4141, 111576, 4381, 111406, 3531, 110996,
            3611, 111156, 4451, 110646, 4531, 111696, 10791, 111766, 10781, 111806, 10971, 112026, 11351, 112236,
            11511, 112466, 11481, 112886, 13911, 112826, 13921, 112526, 12281, 112296, 12131, 111966, 12181, 112046,
            12621, 111886, 12651, 111966, 13111, 112126, 13091, 112146, 13201, 112366, 13161, 112536, 14221, 112936,
            14161, 113756, 18981, 113536, 19021, 113266, 17261, 112506, 17391, 112646, 18201, 112886, 18171, 112906,
            18261, 113126, 18231, 113176, 18491, 112686, 18591, 112856, 19531, 113026, 19511, 113346, 21231, 113496,
            21351, 113796, 21471, 114016, 21731, 114256, 21721, 114706, 24231, 113746, 24391, 113716, 24291, 113346,
            24361, 113566, 25491, 114876, 25251, 115536, 29031, 114526, 29221, 114656, 29961, 113586, 30141, 113626,
            30341, 112766, 30491, 112896, 31141, 110076, 31621, 109656, 31731, 108766, 32091, 108376, 32311, 107776,
            32711, 107286, 33111, 101386, 34421, 100006, 34001, 99606, 32941, 99066, 32231, 98356, 31521, 97966,
            31271, 97186, 30941, 96766, 31041, 96306, 28271, 96456, 28251, 96496, 27591, 96806, 26761, 96806, 26251,
            95986, 26391, 95556, 23991, 95706, 23971, 95716, 23471, 96006, 22711, 96086, 22191, 96046, 21971, 95226,
            22121, 94806, 19731, 94976, 19701, 94976, 19171, 95266, 18441, 95346, 17951, 95306, 17691, 94486, 17841,
            94406, 17331, 94096, 16861, 93766, 16621, 93386, 16531, 92926, 16571, 92596, 16741, 92326, 17001, 92176,
            17291
        },new int[]{
            0, 1, 223, 1, 2, 216, 1, 216, 217, 1, 217, 223, 2, 3, 5, 2, 5, 216, 3, 4, 5, 5, 6, 211, 5, 211, 215, 5,
            215, 216, 6, 7, 8, 6, 8, 209, 6, 209, 211, 8, 9, 12, 8, 12, 14, 8, 14, 209, 9, 10, 12, 10, 11, 12, 12, 13,
            14, 14, 15, 208, 14, 208, 209, 15, 16, 17, 15, 17, 18, 15, 18, 22, 15, 22, 24, 15, 24, 202, 15, 202, 204,
            15, 204, 208, 18, 19, 22, 19, 20, 22, 20, 21, 22, 22, 23, 24, 24, 25, 196, 24, 196, 198, 24, 198, 201, 24,
            201, 202, 25, 26, 27, 25, 27, 195, 25, 195, 196, 27, 28, 32, 27, 32, 195, 28, 29, 30, 28, 30, 32, 30, 31,
            32, 32, 33, 195, 33, 34, 35, 33, 35, 39, 33, 39, 189, 33, 189, 190, 33, 190, 191, 33, 191, 192, 33, 192,
            193, 33, 193, 195, 35, 36, 37, 35, 37, 39, 37, 38, 39, 39, 40, 48, 39, 48, 54, 39, 54, 189, 40, 41, 42,
            40, 42, 47, 40, 47, 48, 42, 43, 47, 43, 44, 47, 44, 45, 46, 44, 46, 47, 48, 49, 50, 48, 50, 51, 48, 51,
            52, 48, 52, 53, 48, 53, 54, 54, 55, 188, 54, 188, 189, 55, 56, 66, 55, 66, 187, 55, 187, 188, 56, 57, 63,
            56, 63, 65, 56, 65, 66, 57, 58, 59, 57, 59, 63, 59, 60, 61, 59, 61, 62, 59, 62, 63, 63, 64, 65, 66, 67,
            72, 66, 72, 73, 66, 73, 187, 67, 68, 69, 67, 69, 70, 67, 70, 72, 70, 71, 72, 73, 74, 79, 73, 79, 181, 73,
            181, 182, 73, 182, 183, 73, 183, 184, 73, 184, 185, 73, 185, 186, 73, 186, 187, 74, 75, 77, 74, 77, 79,
            75, 76, 77, 77, 78, 79, 79, 80, 82, 79, 82, 181, 80, 81, 82, 82, 83, 84, 82, 84, 175, 82, 175, 177, 82,
            177, 181, 84, 85, 175, 85, 86, 87, 85, 87, 88, 85, 88, 175, 88, 89, 90, 88, 90, 175, 90, 91, 174, 90, 174,
            175, 91, 92, 93, 91, 93, 169, 91, 169, 174, 93, 94, 95, 93, 95, 96, 93, 96, 169, 96, 97, 98, 96, 98, 169,
            98, 99, 168, 98, 168, 169, 99, 100, 101, 99, 101, 152, 99, 152, 168, 101, 102, 103, 101, 103, 104, 101,
            104, 106, 101, 106, 152, 104, 105, 106, 106, 107, 151, 106, 151, 152, 107, 108, 110, 107, 110, 139, 107,
            139, 151, 108, 109, 110, 110, 111, 112, 110, 112, 139, 112, 113, 138, 112, 138, 139, 113, 114, 138, 114,
            115, 134, 114, 134, 138, 115, 116, 117, 115, 117, 118, 115, 118, 134, 118, 119, 120, 118, 120, 127, 118,
            127, 128, 118, 128, 131, 118, 131, 134, 120, 121, 127, 121, 122, 125, 121, 125, 126, 121, 126, 127, 122,
            123, 125, 123, 124, 125, 128, 129, 131, 129, 130, 131, 131, 132, 134, 132, 133, 134, 134, 135, 138, 135,
            136, 138, 136, 137, 138, 139, 140, 151, 140, 141, 149, 140, 149, 150, 140, 150, 151, 141, 142, 144, 141,
            144, 149, 142, 143, 144, 144, 145, 146, 144, 146, 147, 144, 147, 149, 147, 148, 149, 152, 153, 163, 152,
            163, 164, 152, 164, 166, 152, 166, 168, 153, 154, 159, 153, 159, 160, 153, 160, 161, 153, 161, 163, 154,
            155, 157, 154, 157, 159, 155, 156, 157, 157, 158, 159, 161, 162, 163, 164, 165, 166, 166, 167, 168, 169,
            170, 174, 170, 171, 172, 170, 172, 173, 170, 173, 174, 175, 176, 177, 177, 178, 179, 177, 179, 181, 179,
            180, 181, 193, 194, 195, 196, 197, 198, 198, 199, 201, 199, 200, 201, 202, 203, 204, 204, 205, 208, 205,
            206, 208, 206, 207, 208, 209, 210, 211, 211, 212, 215, 212, 213, 215, 213, 214, 215, 217, 218, 219, 217,
            219, 223, 219, 220, 221, 219, 221, 223, 221, 222, 223
        });
        static readonly int[] T2Base=new int[]{
            92175, 18009, 92300, 18326, 92502, 18585, 92741, 18776, 93030, 18873, 93095, 19220, 92728, 19292, 92747,
            19868, 92406, 20911, 92370, 21551, 93089, 21433, 93119, 21662, 93507, 21593, 93974, 24201, 93454, 24299,
            93345, 25122, 93046, 26000, 93018, 26581, 93957, 26413, 94007, 26693, 94397, 26623, 94964, 29922, 94367,
            30023, 94377, 30588, 94007, 31747, 94043, 32306, 94149, 32297, 94178, 32484, 95357, 32314, 95565, 33461,
            95166, 33531, 95248, 33904, 95116, 34270, 95107, 34495, 95232, 34957, 95494, 35280, 95553, 35683, 95346,
            35714, 95336, 36389, 95036, 37330, 95027, 38112, 96511, 37850, 96451, 37390, 97216, 37253, 97306, 37724,
            98579, 37478, 99039, 37057, 99453, 36475, 99650, 36071, 102928, 36990, 102997, 37280, 100289, 37774,
            99535, 41454, 99776, 41514, 99452, 42930, 101115, 42663, 101861, 42053, 102404, 39467, 103860, 39220,
            103720, 38300, 104727, 38123, 104835, 38721, 104034, 38861, 104237, 40053, 105776, 39791, 105776, 39962,
            106676, 39812, 108166, 39422, 131310, 35370, 130947, 32739, 130636, 31069, 125846, 31919, 125786, 31569,
            121985, 32239, 121791, 31060, 120905, 30453, 120325, 30548, 119955, 28338, 118726, 28538, 118598, 27830,
            118959, 27770, 118835, 27057, 118476, 27107, 118246, 25799, 118016, 25839, 117838, 24827, 118088, 24797,
            117828, 23358, 118188, 23308, 118066, 22598, 117705, 22658, 117455, 21148, 116866, 21248, 116588, 19721,
            117159, 19611, 116919, 18149, 117288, 18089, 117166, 17398, 116805, 17458, 116675, 16669, 115875, 16819,
            115569, 14940, 116299, 14810, 115885, 12329, 115656, 12368, 115526, 11650, 114884, 11783, 114907, 11191,
            115080, 10691, 115354, 10145, 115639, 10108, 115235, 7668, 114586, 7778, 113936, 4058, 110704, 4572,
            111738, 10734, 111806, 10725, 111854, 10953, 112065, 11317, 112250, 11458, 112508, 11425, 113814, 19021,
            113013, 19167, 113403, 21259, 113827, 21429, 114039, 21680, 114298, 21669, 114765, 24272, 113424, 24495,
            113606, 25433, 114917, 25192, 115594, 29071, 114584, 29261, 114714, 30002, 113646, 30181, 113685, 30381,
            112825, 30531, 112956, 31181, 109672, 31778, 108403, 32353, 107309, 33157, 101384, 34472, 99968, 34041,
            99562, 32965, 99029, 32264, 98325, 31560, 97943, 31315, 97182, 30993, 96726, 31102, 96249, 28228, 96409,
            28207, 96447, 27580, 96806, 26618, 96806, 26301, 95946, 26448, 95498, 23948, 95657, 23927, 95667, 23461,
            95958, 22698, 96059, 22040, 95186, 22179, 94749, 19690, 94926, 19659, 94926, 19161, 95218, 18427, 95314,
            17740, 94445, 17899, 94359, 17349, 94060, 16896, 93745, 16667, 93383, 16581, 92941, 16620, 92626, 16782,
            92367, 17031, 92137, 17635
        };
        // w57010958 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan T3=new Plan(167,new int[]{
            87104, 65979, 87114, 66299, 87294, 66649, 87534, 66829, 87984, 66889, 87984, 66849, 88254, 66749, 88474,
            66549, 88594, 66289, 88624, 66069, 89124, 65369, 90274, 64289, 90884, 64689, 91734, 64919, 91604, 65169,
            91324, 65429, 91274, 65729, 91404, 65999, 91724, 66149, 92004, 66089, 92204, 65879, 92244, 65759, 92244,
            65499, 92114, 65289, 92054, 64979, 92904, 64899, 93334, 64749, 93914, 64419, 94014, 64629, 93974, 64749,
            93984, 65009, 94134, 65239, 94404, 65349, 94724, 65309, 94964, 65009, 94934, 64629, 94714, 64409, 94454,
            64349, 94174, 64199, 94564, 63769, 94864, 63289, 95074, 62689, 95144, 62119, 96774, 62239, 96934, 63149,
            102254, 62249, 102294, 62539, 116544, 60059, 116484, 59699, 126364, 57969, 125934, 55479, 126354, 55399,
            126404, 55679, 126934, 55579, 126884, 55319, 127034, 55289, 126864, 54269, 127524, 54159, 127344, 53149,
            123704, 53779, 123444, 52319, 124264, 52189, 123974, 50529, 120314, 51149, 120024, 49469, 108604, 51469,
            108924, 53339, 103334, 54339, 103234, 53799, 101384, 54049, 101194, 53709, 101554, 53549, 101364, 52969,
            101054, 51179, 102594, 50879, 101774, 46199, 101374, 46319, 101324, 45829, 101964, 45659, 101664, 43549,
            101064, 43669, 101024, 43469, 98984, 43829, 98884, 44279, 98934, 44579, 98784, 44609, 99084, 46349, 98584,
            46439, 98824, 47849, 98464, 47849, 98424, 47679, 95444, 48189, 95574, 48619, 93704, 48949, 94034, 50729,
            95884, 50399, 96074, 51619, 97664, 51329, 97964, 51539, 98784, 51399, 99054, 51569, 95444, 52229, 95764,
            53999, 95984, 54439, 96224, 54689, 96704, 54959, 97304, 55029, 97594, 54989, 98444, 54729, 98524, 54899,
            99094, 54619, 99414, 55199, 98494, 55159, 98464, 55749, 98364, 55829, 98154, 55779, 97434, 56169, 97364,
            56379, 97504, 56659, 95734, 58409, 95354, 58059, 94064, 59709, 93434, 59309, 92874, 59109, 92334, 59039,
            91564, 59089, 91554, 58769, 91664, 58569, 91614, 58219, 91524, 58099, 91294, 57959, 91084, 57949, 90874,
            58039, 90694, 58289, 90684, 58599, 90804, 58799, 91034, 58929, 91204, 59189, 90574, 59509, 89944, 60029,
            89664, 60399, 89494, 60739, 89254, 61519, 89014, 61399, 88844, 61169, 88544, 61069, 88534, 60999, 88194,
            61129, 88084, 61239, 87984, 61549, 88004, 61719, 88184, 61999, 88234, 61949, 88494, 62069, 88794, 62009,
            88964, 61789, 89224, 61759, 89214, 62239, 89354, 62899, 89554, 63399, 89814, 63799, 88674, 64899, 87964,
            65379, 87604, 65429, 87464, 65509, 87264, 65729, 87164, 65979
        },new int[]{
            0, 1, 166, 1, 2, 166, 2, 3, 5, 2, 5, 166, 3, 4, 5, 5, 6, 166, 6, 7, 165, 6, 165, 166, 7, 8, 165, 8, 9,
            162, 8, 162, 165, 9, 10, 162, 10, 11, 161, 10, 161, 162, 11, 12, 13, 11, 13, 160, 11, 160, 161, 13, 14,
            24, 13, 24, 25, 13, 25, 26, 13, 26, 38, 13, 38, 39, 13, 39, 42, 13, 42, 121, 13, 121, 124, 13, 124, 138,
            13, 138, 142, 13, 142, 158, 13, 158, 160, 14, 15, 23, 14, 23, 24, 15, 16, 21, 15, 21, 23, 16, 17, 18, 16,
            18, 21, 18, 19, 21, 19, 20, 21, 21, 22, 23, 26, 27, 38, 27, 28, 38, 28, 29, 37, 28, 37, 38, 29, 30, 32,
            29, 32, 37, 30, 31, 32, 32, 33, 34, 32, 34, 36, 32, 36, 37, 34, 35, 36, 39, 40, 41, 39, 41, 42, 42, 43,
            119, 42, 119, 121, 43, 44, 45, 43, 45, 118, 43, 118, 119, 45, 46, 47, 45, 47, 48, 45, 48, 66, 45, 66, 67,
            45, 67, 111, 45, 111, 113, 45, 113, 114, 45, 114, 118, 48, 49, 59, 48, 59, 63, 48, 63, 66, 49, 50, 59, 50,
            51, 56, 50, 56, 59, 51, 52, 54, 51, 54, 56, 52, 53, 54, 54, 55, 56, 56, 57, 58, 56, 58, 59, 59, 60, 63,
            60, 61, 62, 60, 62, 63, 63, 64, 65, 63, 65, 66, 67, 68, 69, 67, 69, 111, 69, 70, 111, 70, 71, 72, 70, 72,
            100, 70, 100, 110, 70, 110, 111, 72, 73, 100, 73, 74, 76, 73, 76, 88, 73, 88, 99, 73, 99, 100, 74, 75, 76,
            76, 77, 86, 76, 86, 88, 77, 78, 80, 77, 80, 84, 77, 84, 86, 78, 79, 80, 80, 81, 82, 80, 82, 84, 82, 83,
            84, 84, 85, 86, 86, 87, 88, 88, 89, 99, 89, 90, 92, 89, 92, 95, 89, 95, 97, 89, 97, 99, 90, 91, 92, 92,
            93, 94, 92, 94, 95, 95, 96, 97, 97, 98, 99, 100, 101, 102, 100, 102, 108, 100, 108, 110, 102, 103, 104,
            102, 104, 106, 102, 106, 107, 102, 107, 108, 104, 105, 106, 108, 109, 110, 111, 112, 113, 114, 115, 118,
            115, 116, 118, 116, 117, 118, 119, 120, 121, 121, 122, 124, 122, 123, 124, 124, 125, 138, 125, 126, 137,
            125, 137, 138, 126, 127, 128, 126, 128, 129, 126, 129, 136, 126, 136, 137, 129, 130, 131, 129, 131, 132,
            129, 132, 133, 129, 133, 136, 133, 134, 135, 133, 135, 136, 138, 139, 141, 138, 141, 142, 139, 140, 141,
            142, 143, 155, 142, 155, 156, 142, 156, 158, 143, 144, 155, 144, 145, 155, 145, 146, 147, 145, 147, 148,
            145, 148, 149, 145, 149, 152, 145, 152, 155, 149, 150, 152, 150, 151, 152, 152, 153, 155, 153, 154, 155,
            156, 157, 158, 158, 159, 160, 162, 163, 164, 162, 164, 165
        });
        static readonly int[] T3Base=new int[]{
            90905, 64643, 91985, 64936, 92893, 64850, 93313, 64704, 94007, 64309, 94524, 63739, 94819, 63268, 95025,
            62678, 95100, 62066, 96816, 62192, 96975, 63092, 102296, 62192, 102336, 62481, 116486, 60019, 116426,
            59659, 126306, 57929, 125876, 55439, 126973, 55231, 126806, 54228, 127466, 54118, 127303, 53207, 123663,
            53837, 123386, 52278, 124206, 52148, 123933, 50587, 120273, 51207, 119983, 49527, 108662, 51510, 108982,
            53380, 103294, 54397, 103193, 53855, 101357, 54104, 101124, 53686, 101492, 53522, 101315, 52982, 100996,
            51140, 102536, 50840, 101734, 46263, 101330, 46385, 101270, 45792, 101908, 45622, 101622, 43609, 101025,
            43728, 100985, 43527, 99026, 43873, 98935, 44281, 98991, 44619, 98842, 44649, 99142, 46390, 98642, 46480,
            98883, 47899, 98424, 47899, 98386, 47737, 95508, 48229, 95638, 48659, 93762, 48990, 94074, 50671, 95926,
            50341, 96115, 51561, 97676, 51276, 97976, 51487, 98794, 51347, 99189, 51596, 95502, 52270, 95812, 53983,
            96025, 54410, 96255, 54649, 96720, 54911, 97303, 54979, 98471, 54669, 98548, 54832, 99115, 54554, 99501,
            55253, 98541, 55212, 98513, 55774, 98376, 55884, 98161, 55832, 97411, 56239, 97386, 56312, 97565, 56669,
            95735, 58479, 95360, 58133, 94075, 59776, 93412, 59355, 92862, 59158, 92332, 59090, 91390, 59151, 90602,
            59551, 89980, 60064, 89541, 60758, 89277, 61615, 89264, 62235, 89402, 62885, 89599, 63376, 90064, 64092
        };
        // w640173573 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Forecourt=new Plan(21,new int[]{
            -13350, 9040, -11750, 8450, -12130, 7510, -12650, 6260, -13240, 4890, -13400, 4540, -13680, 3950, -14230,
            3050, -14870, 2280, -15620, 1570, -16420, 980, -19740, -1310, -21490, -2510, -22360, -1180, -17310, 2300,
            -16650, 2810, -16030, 3410, -15560, 4000, -15090, 4750, -14750, 5480, -14410, 6340
        },new int[]{
            0, 1, 2, 7, 17, 6, 16, 7, 8, 15, 8, 9, 14, 11, 13, 11, 12, 13, 20, 0, 2, 18, 6, 17, 17, 7, 16, 11, 14, 10,
            3, 20, 2, 6, 18, 5, 10, 14, 9, 4, 20, 3, 9, 14, 15, 20, 4, 19, 8, 15, 16, 5, 19, 4, 19, 5, 18
        });
        // w784760117 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Walk=new Plan(23,new int[]{
            -17270, 16870, -12950, 20240, -12770, 20520, -12540, 21120, -12560, 21260, -10200, 27130, -9560, 26860,
            -10620, 24170, -10800, 23730, -11150, 22900, -11290, 22580, -11650, 21690, -10850, 21390, -11400, 19990,
            -12000, 18450, -12930, 16100, -13300, 15160, -14270, 12830, -15470, 9880, -16130, 10010, -16270, 10040,
            -12350, 19930, -16850, 16330
        },new int[]{
            8, 5, 7, 5, 6, 7, 4, 11, 3, 11, 12, 13, 21, 14, 15, 20, 17, 19, 17, 18, 19, 16, 20, 21, 1, 22, 0, 5, 8, 4,
            21, 13, 14, 17, 20, 16, 22, 1, 21, 9, 4, 8, 21, 15, 16, 21, 1, 2, 10, 4, 9, 3, 21, 2, 11, 4, 10, 21, 3,
            13, 13, 3, 11
        });
    }
}
