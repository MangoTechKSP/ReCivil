using UnityEngine;

namespace ReCivil {
    // Zurich Airport. Passenger complex.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalLSZH : Form {
        public const double Lat=47.4550000,Lon=8.5620000;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalLSZH(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var airport=new TerminalLSZH(target,origin,radians,detail);
            airport.Arch();
            airport.Transit();
            airport.Piers();
            airport.Arrivals();
            airport.Towers();
        }
        public static bool Covers(float east,float north){
            if(east< -885||east>1000||north< -788||north>820)return false;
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
        const float Axis=-.1045f;
        const int Zinc=0xdde3e2,Insulated=0x6d8e9d,Teal=0x2b6372,Olive=0x838770,Logo=0x2077ab;
        const int Porcelain=0xf1f0e8,Taupe=0x918677,Ocean=0x406175,Deep=0x293c48,
            Russet=0xb25744,Azure=0x237da0,Onyx=0x212e36,Pitch=0x525759,OldWhite=0xd8d2c4;
        // The built footprint includes gate vestibules. Keep the band below
        // their floors open on the short arms, with a dark visible soffit.
        void Body(Plan face,float h,int roof,int glass,bool full=true,float sill=4.15f){
            float baseY=sill-.63f;
            if(full)ClipView(face,-3.8f,baseY,Concrete,Stone);
            else Soffit(face,baseY,Charcoal);
            ClipView(face,baseY,sill,Charcoal,Metal);
            for(int i=0;i<face.Count;i++){
                var a=face.At(i);var b=face.At(face.Next(i));
                var ax=(b-a).normalized;var outward=Left(ax);
                float len=(b-a).magnitude;
                Frieze(a,b,sill,h-.62f,glass,Wall,5.23f);
                if(!full && len>9.3f){
                    int num=Mathf.CeilToInt(len/(near?18.3f:37.5f));
                    for(int k=0;k<num;k++){
                        var p=Vector3.Lerp(a,b,(k+.5f)/num)-outward*1.34f;
                        Rod(At(p,-2.23f),At(p,baseY+.21f),.41f,Light,near?7:4);
                        if(near)Rod(At(p,baseY-1.91f),At(p+outward*1.18f,baseY),.192f,Alloy,4);
                    }
                }
                if(!near||len<3.1f)continue;
                Skin(a+outward*.034f,b+outward*.034f,sill+.46f,sill+1.04f,Alloy,Metal);
                if(h-sill>5)Skin(a+outward*.042f,b+outward*.042f,h-1.38f,h-.66f,Charcoal,Metal);
                if(len>9.06f){
                    Edge(a,b,h-.65f,1.65f,Light);
                    if(!full||len<21.4f)continue;
                    int n=Mathf.Max(1,Mathf.RoundToInt(len/15.4f));
                    for(int j=0;j<n;j++){
                        var p=Vector3.Lerp(a,b,(j+.5f)/n)+outward*.23f;
                        Rod(At(p,-1.38f),At(p,h-.57f),.34f,Light,7);
                        if(j%3==1){
                            Skin(p-ax*1.47f,p+ax*1.47f,.13f,baseY-.1f,Deep,Rib);
                            Edge(p-ax*1.73f,p+ax*1.73f,baseY-.14f,1.67f,Seam);
                        }
                    }
                }
            }
            Ribbon(face,h-.62f,h,Light,Metal,roof);
        }
        void Upper(Plan plan,float baseY,float h,int glass,int roof,int levels){
            Soffit(plan,baseY,Charcoal);
            for(int i=0;i<plan.Count;i++){
                var a=plan.At(i);var b=plan.At(plan.Next(i));
                var outDir=Left((b-a).normalized);float len=(b-a).magnitude;
                Frieze(a,b,baseY,h-.95f,glass,Wall,near?3.96f:8);
                if(len>6)Edge(a,b,h-.91f,1.68f,Shell);
                if(near){
                    for(int j=1;j<levels;j++){
                        float mid=Mathf.Lerp(baseY,h-.91f,j/(float)levels);
                        Skin(a+outDir*.046f,b+outDir*.046f,mid-.38f,mid+.42f,Onyx,Metal);
                        Edge(a,b,mid+.43f,1.084f,Seam);
                    }
                    if(len<13)continue;
                    int n=Mathf.Max(1,Mathf.RoundToInt(len/12.7f));
                    for(int j=0;j<n;j++){
                        var p=Vector3.Lerp(a,b,(j+.5f)/n)+outDir*.19f;
                        Rod(At(p,baseY),At(p,h-.92f),.199f,Seam,6);
                    }
                }
            }
            Ribbon(plan,h-.95f,h,Porcelain,Metal,roof);
        }
        void Truss(Vector3 a,Vector3 b,float bottom,float top,int count,int c,float gauge,bool omitEnd=false){
            Rod(At(a,bottom),At(b,bottom),gauge,c,5);
            Rod(At(a,top),At(b,top),gauge,c,5);
            if(!near){
                Rod(At(a,bottom),At(a,top),gauge,c,4);
                if(!omitEnd)Rod(At(b,bottom),At(b,top),gauge,c,4);
                return;
            }
            for(int j=0;j<count;j++){
                var p=Vector3.Lerp(a,b,j/(float)count);var q=Vector3.Lerp(a,b,(j+1f)/count);
                Rod(At(p,bottom),At((p+q)*.5f,top),gauge*.76f,c,4);
                Rod(At((p+q)*.5f,top),At(q,bottom),gauge*.76f,c,4);
                Rod(At(p,top),At(p,bottom),gauge*.89f,c,4);
            }
            if(!omitEnd)Rod(At(b,top),At(b,bottom),gauge*.89f,c,4);
        }
        // A shallow glazed barrel vault for individual spans, with bent ribs
        // and a pair of deep edge rails in place of a solid rectangular lid.
        void Vault(Vector3 a,Vector3 b,float w,float y,float rise,int col,int bays){
            var side=Left((b-a).normalized);int slices=near?8:4;
            Vector3 Off(int j){
                float k=2f*j/slices-1;
                return side*(k*w*.5f)+U*(y+rise*(1-k*k));
            }
            for(int j=0;j<slices;j++){
                var p=Off(j);var q=Off(j+1);
                Roof(a+p,b+p,b+q,a+q,col,col==Sky?Wall:Metal,true);
                if(!near)continue;
                for(int k=0;k<=bays;k++){
                    var t=Vector3.Lerp(a,b,k/(float)bays);
                    Rod(t+p,t+q,.102f,NearSteel,4);
                }
            }
            Rod(a+Off(0),b+Off(0),.204f,Seam,5);
            Rod(a+Off(slices),b+Off(slices),.204f,Seam,5);
        }
        const int NearSteel=0xc6cdca;
        void Sign(Vector3 p,Vector3 axis,float y,float h,string label,int c){
            float spacing=.908f*h;
            for(int i=0;i<label.Length;i++){
                var q=p+axis*((i-(label.Length-1)*.5f)*spacing)+U*y;
                void Mark(float a,float b,float d,float e){
                    Rod(q+axis*(h*a)+U*(h*b),q+axis*(h*d)+U*(h*e),.073f*h,c,6);
                }
                switch(label[i]){
                    case 'F':Mark(-.28f,0,-.28f,1);Mark(-.28f,1,.31f,1);Mark(-.28f,.55f,.23f,.55f);break;
                    case 'N':Mark(-.31f,0,-.31f,1);Mark(-.31f,1,.31f,0);Mark(.31f,0,.31f,1);break;
                    case 'A':Mark(-.33f,0,0,1);Mark(0,1,.33f,0);Mark(-.21f,.36f,.21f,.36f);break;
                    case 'R':Mark(-.3f,0,-.3f,1);Mark(-.3f,1,.27f,1);Mark(.27f,1,.27f,.54f);Mark(.27f,.54f,-.3f,.54f);Mark(-.09f,.54f,.31f,0);break;
                    case 'I':Mark(0,0,0,1);break;
                    case 'T':Mark(0,0,0,1);Mark(-.34f,1,.34f,1);break;
                    case '1':Mark(-.22f,.77f,.05f,1);Mark(.05f,1,.05f,0);Mark(-.2f,0,.28f,0);break;
                    case '2':Mark(-.28f,1,.28f,1);Mark(.28f,1,.28f,.62f);Mark(.28f,.62f,-.28f,0);Mark(-.28f,0,.31f,0);break;
                    case '3':Mark(-.28f,1,.28f,1);Mark(.28f,1,.28f,0);Mark(-.22f,.51f,.28f,.51f);Mark(-.28f,0,.28f,0);break;
                }
            }
        }
        // The main hall curves in plan and in section. Each fan-shaped
        // transverse rib starts on the glazed apron elevation and meets
        // the saw-toothed strip of daylight openings on the inner wall.
        const int Pewter=0x78868c,Silver=0xd1d6d3,Tar=0x353e44,IceBlue=0x688999;
        Vector3 ArchPoint(float t,float u){
            float arc=4*t*(1-t),z=-425.75f+247.9f*t;
            float edge=-78.12f-3.63f*arc,w=5.46f+40.25f*Mathf.Pow(arc,.69f);
            float h=18.47f+3.04f*arc+3.46f*arc*(4*u*(1-u))-2.17f*u;
            return V(edge+w*u,h,z);
        }
        static Vector3 Foot(Vector3 q,float y)=>V(q.x,y,q.z);
        void ApronWall(Vector3 a,Vector3 b,float lo,int c){
            var p=Foot(a,lo);var q=Foot(b,lo);
            Quad(p,q,b,a,c,Window);
        }
        void Arch(){
            Body(Centre,7.83f,Slate,Teal,true,3.09f);
            Body(Security,26.4f,Olive,Deep,true,6.51f);
            float angle=yaw;yaw=angle+Axis;
            int n=near?62:31,d=near?11:5;
            for(int i=0;i<n;i++){
                float t=i/(float)n,w=(i+1f)/n;
                var a=ArchPoint(t,0);var b=ArchPoint(w,0);
                var r=ArchPoint(t,1);var s=ArchPoint(w,1);
                ApronWall(a,b,7.27f,Ocean);
                ApronWall(s,r,7.27f,Smoke);
                for(int j=0;j<d;j++){
                    float p=j/(float)d,q=(j+1f)/d;
                    var f=ArchPoint(t,p);var g=ArchPoint(w,p);
                    var h=ArchPoint(w,q);var k=ArchPoint(t,q);
                    Roof(f,g,h,k,Silver,Metal,true);
                    if(i==0)ApronWall(k,f,7.27f,Deep);
                    if(i==n-1)ApronWall(g,h,7.27f,Deep);
                    if(!near)continue;
                    if(i%2==0){
                        Rod(f+U*.043f,k+U*.043f,.087f,Alloy,4);
                        var low=f-U*(.84f+1.44f*p*(1-p));
                        var high=k-U*(.84f+1.44f*q*(1-q));
                        Rod(low,high,.231f,Light,6);
                        Rod(low,k,.129f,Shell,5);
                        Rod(f,low,.124f,Seam,4);
                    }
                }
                // Double eaves, an inset glass facade and hanging sun screens.
                Rod(a,b,.57f,Shell,near?8:5);
                Rod(a-E*.25f-U*.68f,b-E*.25f-U*.68f,.32f,Seam,6);
                Rod(r,s,.37f,Seam,6);
                if(!near)continue;
                var m=Vector3.Lerp(a,b,.5f);
                var foot=Foot(m,7.77f);
                Rod(foot,m,.164f,Silver,6);
                for(int j=0;j<=6;j++){
                    var l=Vector3.Lerp(Foot(a,7.73f),a,.085f+.133f*j);
                    var h=Vector3.Lerp(Foot(b,7.73f),b,.085f+.133f*j);
                    Rod(l-E*.24f,h-E*.24f,.158f,Seam,5);
                    Rod(l-E*.65f,h-E*.65f,.193f,Alloy,5);
                    Rod(l,l-E*.72f,.125f,Silver,4);
                }
                Rod(a,Foot(a,7.56f),.214f,Light,6);
                if(i%2==0){
                    var x=Foot(a,7.66f)-E*.87f;
                    Rod(x,a-E*.29f,.321f,Shell,7);
                    Rod(x+U*2.36f,Vector3.Lerp(a,b,.88f)-U*.4f,.19f,Zinc,5);
                    Rod(x,Foot(a,7.49f),.261f,Silver,5);
                }
            }
            // Recessed triangular clerestories follow the swept inner edge.
            for(int i=0;i<29;i++){
                float t=(i+1)/31f,w=(i+2)/31f;
                var a=ArchPoint(t,.86f);var b=ArchPoint(w,.86f);
                var c=ArchPoint((t+w)*.5f,1)+U*.62f;
                var l=(a+b)*.5f+U*.88f;
                Cap(a,b,l,Light);Cap(a,l,c,Blue);Cap(l,b,c,Insulated);
                if(near){Rod(a,c,.145f,Seam,5);Rod(b,c,.145f,Seam,5);}
            }
            // A bank of stepped green roof and ventilation bays at security.
            for(int i=-2;i<=2;i++){
                float x=-4.3f+6.59f*i*.926f,z=-307.42f-6.59f*i*.378f;
                Box(5.61f,42.3f,26.32f,26.73f,Grass,Metal,x,z,-.39f);
                if(near)Services(x,z,4.82f,8.04f,26.61f,1.24f,-.39f);
            }
            yaw=angle;
        }
        void Cap(Vector3 a,Vector3 b,Vector3 c,int colour){
            if(Vector3.Cross(b-a,c-a).y>=0)m.Tri(World(a),World(b),World(c),colour,Metal);
            else m.Tri(World(a),World(c),World(b),colour,Metal);
        }
        public static RoadFloor BridgeFloor(Vector2 origin){
            var points=new Vector2[CarDeck.Count];
            for(int i=0;i<points.Length;i++){
                var p=CarDeck.At(i);
                points[i]=new Vector2(p.x,p.z);
            }
            var heights=new float[points.Length];
            for(int i=0;i<heights.Length;i++)heights[i]=6.12f;
            return new RoadFloor(origin,points,CarDeck.Top,RoadFloor.Levels.Pair,heights);
        }
        void Transit(){
            // Three separately rotated car parks enclose the railway and
            // shopping centre. The roof fields are clipped to their actual
            // unequal footprints, with ventilation stacks and service cores.
            Park(ParkOne,37.13f,116.1f,-344.9f,-.74f,0);
            Park(ParkTwo,34.15f,50.32f,-473.01f,-.146f,1);
            Park(ParkThree,34.55f,56.44f,-615.24f,.319f,2);
            Body(Shopping,10,Slate,Ocean,true,4.78f);
            Upper(Prime,5.22f,38.43f,Smoke,Deck,8);
            Upper(SkyS,11.43f,14.12f,Insulated,Silver,1);
            Upper(SkyN,11.43f,14.14f,Insulated,Silver,1);
            // The oval skylight sits above the below-grade station mall.
            // Roof and curb use different aspect ratios, leaving a sill.
            const float x=38.18f,z=-542.92f;
            int n=near?44:20;
            Drum(n,18.49f,18.49f,9.88f,10.84f,Seam,Metal,x,z,.789f);
            Drum(n,17.89f,16.27f,10.79f,12.14f,Insulated,Window,x,z,.774f);
            Drum(n,16.22f,9.67f,12.1f,13.66f,Blue,Window,x,z,.774f);
            Drum(n,9.67f,1.22f,13.61f,14.27f,IceBlue,Window,x,z,.774f);
            if(near){
                var p=Ring(n,18.1f,10.93f,0,.774f,x,z);
                var b=Ring(n,16.29f,12.19f,0,.774f,x,z);
                var c=Ring(n,9.78f,13.71f,0,.774f,x,z);
                for(int i=0;i<n;i++){
                    Rod(p[i],p[(i+1)%n],.153f,Light,5);
                    Rod(b[i],b[(i+1)%n],.12f,Alloy,4);
                    if(i%2!=0)continue;
                    Rod(p[i],b[i],.143f,Light,4);
                    Rod(b[i],c[i],.143f,Light,4);
                    Rod(c[i],V(x,14.32f,z),.115f,Alloy,4);
                }
            }
            Soffit(CarDeck,5.12f,Concrete);
            Ribbon(CarDeck,5.12f,6.12f,Seam,Stone,Road);
            Soffit(LandsideRoof,14.93f,Light);
            Ribbon(LandsideRoof,14.93f,15.8f,Shell,Metal,Silver);
            Soffit(Tram,7.56f,Silver);
            Ribbon(Tram,7.56f,8.34f,Light,Metal,Zinc);
            float angle=yaw;yaw+=Axis;
            // A changing radius carries the forecourt through the apex
            // between the two check-in buildings. Thin columns preserve
            // the clear road beneath the pick-up and departure decks.
            Portal(P(24.68f,-557.77f),P(39.38f,-557.77f));
            Portal(P(24.68f,-545.71f),P(39.73f,-545.71f));
            Portal(P(24.68f,-533.65f),P(39.73f,-533.65f));
            Portal(P(24.68f,-521.59f),P(39.73f,-521.59f));
            Portal(P(24.68f,-509.53f),P(40.08f,-509.53f));
            Portal(P(24.68f,-497.47f),P(40.08f,-497.47f));
            Portal(P(24.68f,-485.41f),P(40.08f,-485.41f));
            Portal(P(23.98f,-473.35f),P(40.43f,-473.35f));
            Portal(P(24.68f,-461.29f),P(40.43f,-461.29f));
            Portal(P(24.68f,-449.23f),P(40.78f,-449.23f));
            Portal(P(23.63f,-437.17f),P(41.83f,-437.17f));
            Portal(P(24.68f,-425.11f),P(43.93f,-425.11f));
            Portal(P(24.68f,-413.05f),P(43.93f,-413.05f));
            Portal(P(24.68f,-400.99f),P(40.78f,-400.99f));
            Portal(P(26.23f,-384.04f),P(44.40f,-393.83f));
            Portal(P(28.81f,-371.76f),P(45.75f,-380.88f));
            Portal(P(32.62f,-360.14f),P(48.95f,-368.94f));
            Portal(P(36.74f,-348.69f),P(54.61f,-358.31f));
            Portal(P(41.17f,-337.41f),P(60.27f,-347.69f));
            Portal(P(47.14f,-326.95f),P(65.62f,-336.90f));
            Portal(P(53.11f,-316.49f),P(71.29f,-326.28f));
            Portal(P(59.08f,-306.04f),P(76.95f,-315.66f));
            Portal(P(65.05f,-295.58f),P(82.61f,-305.04f));
            Portal(P(71.02f,-285.13f),P(88.58f,-294.58f));
            Portal(P(76.99f,-274.67f),P(94.24f,-283.96f));
            Portal(P(82.96f,-264.21f),P(99.90f,-273.34f));
            Portal(P(88.93f,-253.76f),P(104.64f,-262.22f));
            Portal(P(94.90f,-243.30f),P(108.15f,-250.44f));
            // Prime Center spans the passenger pick-up lane.
            Rod(V(94.75f,-1.61f,-350.09f),V(94.75f,5.59f,-350.09f),.81f,Seam,9);
            Rod(V(108.50f,-1.61f,-336.55f),V(108.50f,5.59f,-336.55f),.81f,Seam,9);
            Rod(V(108.25f,-1.61f,-323.01f),V(108.25f,5.59f,-323.01f),.81f,Seam,9);
            Rod(V(116.25f,-1.61f,-309.47f),V(116.25f,5.59f,-309.47f),.81f,Seam,9);
            Rod(V(125.25f,-1.61f,-295.93f),V(125.25f,5.59f,-295.93f),.81f,Seam,9);
            Rod(V(135.25f,-1.61f,-282.39f),V(135.25f,5.59f,-282.39f),.81f,Seam,9);
            Rod(V(146.25f,-1.61f,-268.85f),V(146.25f,5.59f,-268.85f),.81f,Seam,9);
            // Eaves of the bus station above the paired platforms. Each
            // steel tree has a pair of oblique branches and a common shoe.
            for(int j=0;j<11;j++){
                float t=j*.0934f;
                var p=P(169.93f+27.82f*t*t,-481.17f-123.16f*t);
                var axis=P(1,.435f*t).normalized;
                for(int k=-1;k<=1;k+=2){
                    var v=p+axis*(k*4.25f);
                    Rod(At(v,-.7f),At(v,1.04f),.574f,Alloy,near?8:4);
                    Rod(At(v,.74f),At(v+axis*(k*4.17f),7.94f),.381f,Silver,near?8:4);
                    Rod(At(v,.74f),At(v-axis*(k*3.41f),7.94f),.351f,Silver,near?8:4);
                    if(near)Rod(At(v,.77f),At(v+Left(axis)*3.27f,7.83f),.218f,Seam,6);
                }
                var a=p-axis*10.87f;var b=p+axis*10.87f;
                Truss(a,b,7.13f,7.92f,7,Seam,.129f);
            }
            yaw=angle;
        }
        void Portal(Vector3 a,Vector3 b){
            var across=(b-a).normalized;
            for(int k=0;k<2;k++){
                var u=k==0?a:b;
                Rod(At(u,-1.84f),At(u,5.45f),.474f,Concrete,near?8:4);
                Rod(At(u,5.98f),At(u+Left(across)*1.16f,15.23f),.286f,Silver,near?8:4);
                if(near){
                    Rod(At(u+Left(across)*.73f,11.81f),At(Vector3.Lerp(u,k==0?b:a,.197f),15.27f),.199f,Zinc,5);
                    Rod(At(u+Left(across)*.75f,11.93f),At(u+Left(across)*3.28f,15.16f),.168f,Seam,4);
                }
            }
            Truss(a,b,14.18f,15.22f,5,Light,.169f);
            var v=Vector3.Lerp(a,b,.55f);
            if(near)Edge(v-Left(across)*2.08f,v+Left(across)*2.08f,6.16f,.147f,Light);
        }
        void Park(Plan plan,float top,float x,float z,float bearing,int id){
            ClipView(plan,-2.62f,4.51f,Concrete,Stone);
            ClipView(plan,4.51f,top-.87f,Tar,Rib);
            Ribbon(plan,top-.87f,top,Silver,Metal,Olive);
            for(int i=0;i<plan.Count;i++){
                var a=plan.At(i);var b=plan.At(plan.Next(i));
                float d=(b-a).magnitude;
                if(d<1.1f)continue;
                var outDir=Left((b-a).normalized);
                int floors=near?9:4;
                for(int j=1;j<=floors;j++){
                    float y=4.49f+(top-5.4f)*j/(floors+.23f);
                    Skin(a+outDir*.011f,b+outDir*.011f,y-.72f,y,Alloy,Metal);
                    if(near&&d>7)Edge(a,b,y,1.04f,Light);
                }
                if(!near||d<6)continue;
                int n=Mathf.CeilToInt(d/6.32f);
                for(int j=0;j<n;j++){
                    var u=Vector3.Lerp(a,b,(j+.5f)/n)+outDir*.12f;
                    Rod(At(u,3.84f),At(u,top-.43f),.29f,Light,5);
                }
            }
            float angle=yaw;var saved=origin;
            origin+=Rotate(P(x,z),yaw);yaw+=bearing;
            for(int j=-3;j<=3;j++){
                float e=j*8.81f;
                Box(5.64f,58.6f,top-.1f,top+.21f,id==0?Blue:Grass,Metal,e,0);
                if(near){
                    for(int m=-4;m<=4;m++)
                        Box(1.83f,1.87f,top+.17f,top+.51f,id==0?Alloy:Seam,Metal,e,m*6.04f);
                }
            }
            if(id==0){
                for(int i=-2;i<=2;i++)Box(64.15f,.51f,top+.19f,top+.43f,Light,Metal,0,i*13.73f);
            }else{
                Services(24.41f,19.36f,6.76f,9.83f,top+.21f,1.56f);
                Services(-25.28f,-18.92f,7.81f,10.41f,top+.21f,1.37f);
            }
            origin=saved;yaw=angle;
        }
        void Piers(){
            Body(DockA,11.88f,Tar,Smoke,false,5.35f);
            Body(DockB,10.85f,Light,Ocean,false,5.31f);
            Body(Satellite,10.07f,Pewter,Graphite,false,5.98f);
            Upper(Steering,11.74f,17.65f,Onyx,Tar,1);
            float angle=yaw;yaw+=Axis;
            // Dock A. The interruptions in the planted roof line up with
            // roof plant, the elongated steering room and its offset tower.
            Box(449.53f,17.78f,11.82f,12.19f,Olive,Metal,-227.48f,-162);
            for(int i=0;i<14;i++){
                float x=-436.16f+31.94f*i;
                if(i==4||i==5)continue;
                Box(29.74f,15.86f,12.16f,12.31f,i%3==0?Grass:0x79794e,Metal,x,-162);
                if(!near)continue;
                Box(1.14f,16.34f,12.1f,12.48f,Seam,Metal,x-15.58f,-162);
                if(i%4!=1)continue;
                Services(x,-163.24f,7.57f,8.41f,12.24f,1.18f);
            }
            for(int s=-1;s<=1;s+=2){
                float z=-162.02f+s*10.46f;
                Box(451.93f,1.44f,10.87f,11.64f,OldWhite,Metal,-227.41f,z);
                Box(450.86f,.73f,6.25f,6.64f,Graphite,Metal,-227.41f,z);
                if(near)for(int j=0;j<37;j++){
                    float x=-447.03f+12.13f*j;
                    if(s<0&&x> -60)continue;
                    var a=V(x-5.92f,9.54f,z+s*.22f);var b=V(x+5.92f,9.54f,z+s*.22f);
                    Rod(a,b,.149f,Light,4);
                    Rod(a+E*.51f,a+E*.51f-N*(s*.56f),.155f,Silver,5);
                }
            }
            DockTerrace();Midfield();
            yaw=angle;
            if(!near)return;
            Sleeve(P(-467.91f,-113.91f),P(-478.52f,-103.32f)); // DockA
            Sleeve(P(-439.10f,-106.27f),P(-425.30f,-93.88f)); // DockA
            Sleeve(P(-398.41f,-110.54f),P(-384.62f,-98.15f)); // DockA
            Sleeve(P(-356.54f,-114.93f),P(-342.75f,-102.55f)); // DockA
            Sleeve(P(-314.19f,-119.38f),P(-300.39f,-106.99f)); // DockA
            Sleeve(P(-264.05f,-124.64f),P(-250.25f,-112.26f)); // DockA
            Sleeve(P(-206.77f,-130.66f),P(-192.97f,-118.27f)); // DockA
            Sleeve(P(-160.16f,-135.55f),P(-146.37f,-123.16f)); // DockA
            Sleeve(P(-116.89f,-140.09f),P(-103.09f,-127.71f)); // DockA
            Sleeve(P(-75.60f,-144.43f),P(-61.80f,-132.04f)); // DockA
            Sleeve(P(-421.01f,-129.31f),P(-410.09f,-144.29f)); // DockA
            Sleeve(P(-380.88f,-133.53f),P(-369.95f,-148.51f)); // DockA
            Sleeve(P(-341.30f,-137.70f),P(-330.37f,-152.68f)); // DockA
            Sleeve(P(-299.36f,-142.08f),P(-288.44f,-157.06f)); // DockA
            Sleeve(P(-260.79f,-146.12f),P(-249.87f,-161.10f)); // DockA
            Sleeve(P(-198.84f,-152.61f),P(-187.92f,-167.60f)); // DockA
            Sleeve(P(-142.74f,-158.50f),P(-131.81f,-173.48f)); // DockA
            Sleeve(P(-342.87f,-385.89f),P(-353.58f,-371.09f)); // DockB
            Sleeve(P(-328.66f,-387.00f),P(-315.12f,-374.73f)); // DockB
            Sleeve(P(-275.06f,-392.85f),P(-285.76f,-378.05f)); // DockB
            Sleeve(P(-205.16f,-400.80f),P(-215.86f,-385.99f)); // DockB
            Sleeve(P(-188.17f,-402.49f),P(-174.63f,-390.23f)); // DockB
            Sleeve(P(-138.81f,-404.85f),P(-149.51f,-390.04f)); // DockB
            Sleeve(P(-207.87f,-493.05f),P(-197.17f,-507.86f)); // DockB
            Sleeve(P(-227.24f,-491.16f),P(-240.79f,-503.42f)); // DockB
            Sleeve(P(-280.18f,-485.41f),P(-293.72f,-497.67f)); // DockB
            Sleeve(P(-794.07f,705.81f),P(-804.74f,696.73f)); // Satellite
            Sleeve(P(-790.08f,731.61f),P(-798.63f,742.70f)); // Satellite
            Sleeve(P(-789.77f,748.29f),P(-798.32f,759.38f)); // Satellite
            Sleeve(P(-741.32f,745.05f),P(-749.87f,756.14f)); // Satellite
            Sleeve(P(-709.07f,741.65f),P(-717.62f,752.74f)); // Satellite
            Sleeve(P(-666.92f,737.15f),P(-675.47f,748.24f)); // Satellite
            Sleeve(P(-585.27f,728.45f),P(-593.82f,739.54f)); // Satellite
            Sleeve(P(-557.87f,725.55f),P(-566.42f,736.64f)); // Satellite
            Sleeve(P(-510.77f,720.55f),P(-519.32f,731.64f)); // Satellite
            Sleeve(P(-473.42f,716.60f),P(-481.97f,727.69f)); // Satellite
            Sleeve(P(-436.27f,712.65f),P(-444.82f,723.74f)); // Satellite
            Sleeve(P(-369.12f,705.55f),P(-377.67f,716.64f)); // Satellite
            Sleeve(P(-334.67f,701.85f),P(-343.22f,712.94f)); // Satellite
            Sleeve(P(-299.97f,698.15f),P(-308.52f,709.24f)); // Satellite
            Sleeve(P(-310.27f,622.85f),P(-320.94f,613.77f)); // Satellite
            Sleeve(P(-332.62f,625.25f),P(-343.29f,616.17f)); // Satellite
            Sleeve(P(-369.77f,629.15f),P(-380.44f,620.07f)); // Satellite
            Sleeve(P(-451.67f,637.85f),P(-462.34f,628.77f)); // Satellite
            Sleeve(P(-476.37f,640.45f),P(-487.04f,631.37f)); // Satellite
            Sleeve(P(-523.47f,645.45f),P(-534.14f,636.37f)); // Satellite
            Sleeve(P(-555.67f,648.95f),P(-566.34f,639.87f)); // Satellite
            Sleeve(P(-600.32f,653.65f),P(-610.99f,644.57f)); // Satellite
            Sleeve(P(-667.27f,660.75f),P(-677.94f,651.67f)); // Satellite
            Sleeve(P(-694.57f,663.65f),P(-705.24f,654.57f)); // Satellite
            Sleeve(P(-739.37f,668.40f),P(-750.04f,659.32f)); // Satellite
            Sleeve(P(-766.42f,671.25f),P(-777.09f,662.17f)); // Satellite
        }
        void DockTerrace(){
            const float x=-182.24f,z=-456.89f;
            Box(237.92f,45.52f,10.79f,11.19f,Warm,Stone,x,z);
            Box(198.15f,22.61f,11.07f,16.07f,Graphite,Wall,x,z+.57f);
            // An independent elevated observation canopy. The far edge is
            // a narrow bright frame enclosing a translucent overhang.
            Box(210.21f,27.3f,16.04f,16.79f,Charcoal,Metal,x,z);
            Box(209.14f,25.67f,16.67f,16.91f,Seam,Metal,x,z);
            for(int s=-1;s<=1;s+=2){
                var a=P(x-104.71f,z+s*13.62f);var b=P(x+104.71f,z+s*13.62f);
                var c=P(x-112.36f,z+s*19.74f);var d=P(x+112.36f,z+s*19.74f);
                Roof(At(a,16.44f),At(b,16.44f),At(d,17.74f),At(c,17.74f),Ice,Window,true);
                Slab(c,d,.61f,17.39f,17.94f,Shell);
                Truss(a,b,15.56f,16.53f,33,Light,.142f);
                Rails(P(x-118,z+22.54f*s),P(x+118,z+22.54f*s),11.19f,Graphite);
                for(int i=0;i<=28;i++){
                    var p=Vector3.Lerp(a,b,i/28f);var q=Vector3.Lerp(c,d,i/28f);
                    Rod(At(p,16.22f),At(q,17.71f),.227f,Light,6);
                    if(i%2==0){
                        var e=At(p-N*(s*1.74f),11.01f);
                        Rod(e,At(p,16.37f),.263f,OldWhite,7);
                        Rod(e,At(p-E*2.05f,16.37f),.193f,Alloy,5);
                    }
                }
                var end=P(x+104.83f*s,z);
                Slab(end-N*13.65f,end+N*13.65f,.67f,16.14f,16.92f,Light);
                var lip=P(x+112.36f*s,z);
                Roof(At(end-N*13.62f,16.44f),At(end+N*13.62f,16.44f),
                     At(lip+N*19.74f,17.74f),At(lip-N*19.74f,17.74f),Ice,Window,true);
                Slab(lip-N*19.77f,lip+N*19.77f,.6f,17.36f,17.95f,Light);
                if(near)for(int i=-4;i<=4;i++)Rod(At(end+N*(i*2.81f),16.18f),At(lip+N*(i*4.12f),17.7f),.214f,Light,5);
                Rails(P(x+118.44f*s,z-22),P(x+118.44f*s,z+22),11.19f,Graphite);
            }
            for(int i=0;i<5;i++){
                float at=x+(i-2)*39.47f;
                Box(16.17f,11.41f,16.81f,17.17f,Alloy,Metal,at,z);
                Vault(P(at-7.78f,z),P(at+7.78f,z),10.85f,17.11f,.84f,Sky,5);
            }
        }
        // The upper volume of the 500 m midfield dock is shorter than its
        // outer gate level. Keep a clear open viewing deck at the east end.
        void Midfield(){
            const float z=625.83f;
            Box(468.43f,24.16f,9.94f,15.28f,Teal,Wall,-606.91f,z);
            Box(468.34f,25.06f,14.97f,15.57f,Silver,Metal,-606.91f,z);
            Box(466.88f,23.73f,15.53f,15.74f,Tar,Stone,-606.91f,z);
            Box(359.68f,23.81f,15.65f,20.85f,Smoke,Wall,-632.02f,z);
            Box(361.3f,24.46f,20.79f,21.38f,Light,Metal,-632.02f,z);
            Box(345.25f,13.72f,21.31f,21.55f,Olive,Metal,-632.02f,z);
            for(int s=-1;s<=1;s+=2){
                float e=z+s*11.98f;
                // Panel fields run along the edges, cantilevered outward
                // on separate triangular brackets over the glazing.
                var a=V(-814.29f,21.41f,z+s*6.93f);var b=V(-449.52f,21.41f,z+s*6.93f);
                var c=V(-814.29f,22.14f,z+s*18.43f);var d=V(-449.52f,22.14f,z+s*18.43f);
                Roof(a,b,d,c,Seam,Metal,true);
                Rod(c,d,.43f,Zinc,6);
                Slab(P(-840.71f,e),P(-372.95f,e),.71f,12.36f,12.69f,Seam);
                Slab(P(-811.67f,e),P(-452.13f,e),.52f,17.13f,17.51f,Slate);
                for(int i=0;i<=30;i++){
                    float x=-813.48f+12.09f*i;
                    var l=V(x,17.22f,e);var h=V(x,22.07f,z+s*18.19f);
                    Rod(l,h,.224f,Light,near?6:4);
                    if(!near)continue;
                    Rod(V(x,21.31f,z+s*6.94f),h,.168f,OldWhite,4);
                    Rod(V(x,9.79f,e),V(x,21.78f,e),.197f,Silver,5);
                    Rod(V(x,14.04f,e),V(x+4.85f,17.28f,e),.14f,Seam,5);
                }
                if(near){
                    for(int j=1;j<4;j++)Rod(Vector3.Lerp(a,c,.25f*j),Vector3.Lerp(b,d,.25f*j),.139f,Alloy,4);
                    for(int j=1;j<96;j++)Rod(Vector3.Lerp(a,b,j/96f),Vector3.Lerp(c,d,j/96f),.114f,Alloy,4);
                    Rails(P(-451.52f,e),P(-373.7f,e),15.74f);
                    Rails(P(-840.12f,e),P(-812.01f,e),15.74f);
                }
            }
            for(int i=0;i<11;i++){
                float x=-787.2f+30.94f*i;
                if(i%3==1)Services(x,z,10.36f,8.43f,21.51f,.72f);
                else Vault(P(x-7.72f,z),P(x+7.72f,z),7.53f,21.52f,.91f,Sky,5);
            }
            // Observation area and equipment screen at the east end.
            Box(65.73f,8.08f,15.66f,16.42f,Grass,Metal,-411.31f,z);
            Vault(P(-442.13f,z),P(-378.68f,z),4.37f,16.36f,.87f,Sky,12);
            Rails(P(-373.73f,z-11.8f),P(-373.73f,z+11.8f),15.74f);
        }
        void Sleeve(Vector3 a,Vector3 b){
            var ax=(b-a).normalized;var side=Left(ax);
            var c=Vector3.Lerp(a,b,.56f);
            Slab(a-ax*.87f,c+ax*.08f,3.39f,5.64f,8.82f,Light,Rib);
            Slab(c,b,3.07f,5.54f,8.55f,Tar,Rib);
            for(int s=-1;s<=1;s+=2){
                var l=a+side*(s*1.72f);var r=c+side*(s*1.72f);
                Skin(s>0?l:r,s>0?r:l,6.36f,8.15f,Insulated,Window);
                Rod(At(l,8.11f),At(r,8.11f),.098f,Silver,4);
            }
            Drum(16,1.82f,1.86f,5.39f,8.74f,Graphite,Metal,b.x,b.z);
            Drum(16,1.92f,1.92f,8.73f,8.89f,Seam,Metal,b.x,b.z);
            var under=b-ax*1.25f;
            Rod(At(under,-.75f),At(under,5.69f),.423f,Alloy,7);
        }
        void Arrivals(){
            Body(One,5.91f,Silver,Ocean,true,2.93f);
            Upper(Counter,5.86f,17.28f,Insulated,Olive,2);
            Body(Two,16.63f,Light,Smoke,true,5.21f);
            Body(General,8.63f,Deck,Ocean,true,3.86f);
            Body(South,6,Olive,Teal,true,2.89f);
            Body(BusD,14.85f,Seam,Graphite,true,5.24f);
            Body(BusA,6.63f,Warm,Slate,true,3.07f);
            Body(Annex,3.9f,Olive,Smoke,true,2.01f);
            Body(Apron,10.68f,Tar,Ocean,true,4.29f);
            Body(Remote,9.97f,Olive,Smoke,true,4.15f);
            Upper(PassA,6.77f,9.34f,Blue,Seam,1);
            Upper(PassB,6.48f,9.03f,Teal,Silver,1);
            Body(PassC,10.42f,Olive,Smoke);
            Upper(PassD,1.13f,4.4f,Blue,Alloy,1);
            Upper(PassE,3.97f,7.4f,Insulated,Silver,1);
            float angle=yaw;yaw+=Axis;
            // Check-in 2. The long central rooflight has a pair of raised
            // side strips interrupted by square plant wells at each end.
            const float x=-14.87f,z=-496.82f;
            Box(30.74f,152.68f,16.56f,19.62f,Deck,Rib,x,z);
            Box(31.28f,153.22f,19.54f,19.94f,Light,Metal,x,z);
            Vault(P(x,z-66.62f),P(x,z+66.62f),13.68f,19.87f,1.08f,IceBlue,33);
            for(int s=-1;s<=1;s+=2){
                float px=x+s*27.89f;
                Box(12.8f,146.31f,16.57f,17.14f,Slate,Metal,px,z);
                Box(5.2f,145.73f,17.06f,17.46f,Olive,Metal,px,z);
                for(int j=0;j<4;j++){
                    float p=z+(j-1.5f)*34.12f;
                    Box(11.07f,18.19f,17.09f,17.63f,OldWhite,Metal,px,p);
                    if(near)Services(px,p,8.61f,13.64f,17.62f,1.57f);
                }
                if(near)for(int j=-5;j<=5;j++){
                    Box(5.24f,7.69f,19.87f,20.32f,Olive,Metal,x+s*10.68f,z+12.44f*j);
                    Box(4.24f,1.67f,20.19f,20.49f,Alloy,Metal,x+s*10.68f,z+12.44f*j);
                }
            }
            // The narrower angled check-in roof steps away from the curved
            // forecourt. Ventilation banks follow this second building axis.
            for(int i=0;i<8;i++){
                float cx=24.47f+i*7.25f,cz=-341.76f+i*12.46f;

                var l=P(cx,cz);var a=l+P(-6.85f,3.62f);var b=l+P(8.59f,-4.32f);
                Slab(a,b,8.06f,17.25f,17.56f,Grass);
                if(near){
                    Services(cx,cz,7.1f,4.82f,17.51f,1.17f,-.516f);
                    Rod(At(a,17.66f),At(b,17.66f),.281f,Seam,6);
                }
            }
            for(int j=0;j<5;j++){
                float t=-89.57f-10.23f*j;
                Box(12.38f,5.27f,9.91f,10.39f,OldWhite,Metal,-8.63f,t);
                if(near)Services(-8.63f,t,7.21f,3.12f,10.36f,1.14f);
            }
            Vault(P(-38.22f,-630.3f),P(31.62f,-630.3f),11.47f,5.98f,1.42f,Sky,14);
            Box(11.07f,78.61f,14.77f,15.18f,Olive,Metal,-76.55f,-526.76f);
            if(near)for(int i=0;i<5;i++)Services(-76.52f,-495.96f-14.21f*i,8.7f,6.12f,15.16f,1.49f);
            // Standalone general aviation entrance, recessed between two
            // short wings and capped by a shallow canopy over the forecourt.
            Box(21.87f,17.76f,8.57f,9.17f,Seam,Metal,891.41f,-82.56f);
            Vault(P(882.41f,-81.36f),P(900.05f,-81.36f),7.17f,9.12f,.96f,Sky,6);
            Box(18.45f,6.45f,4.74f,5.15f,Shell,Rib,891.52f,-98.14f);
            for(int k=-1;k<=1;k++)Rod(V(891.52f+7.99f*k,-1.45f,-100.91f),V(891.52f+7.99f*k,4.94f,-100.91f),.227f,Silver,7);
            if(near){
                // On east-facing doors the viewer's right runs north.
                // Boards on the angled check-in frontage follow its tangent.
                Door(P(23.28f,-463.84f),N,"2");Door(P(23.35f,-536.67f),N,"2");
                Door(P(58.89f,-318.09f),P(.4707f,.8823f).normalized,"1");
                Door(P(82.04f,-274.66f),P(.4707f,.8823f).normalized,"1");
            }
            yaw=angle;
        }
        void Door(Vector3 p,Vector3 right,string number){
            var normal=-Left(right);
            var a=p-right*3.84f;var b=p+right*3.84f;
            Slab(a,b,.33f,6.14f,10.48f,Silver);
            Slab(a+normal*.342f,b+normal*.342f,.532f,9.24f,10.62f,Tar);
            Sign(p+normal*.626f,right,9.43f,.96f,number,Shell);
            for(int s=-1;s<=1;s+=2){
                var mid=p+right*(s*1.14f)+normal*.185f;
                Slab(mid-right*1.08f,mid+right*1.08f,.091f,6.2f,9.14f,Ocean,Window);
                Rod(At(mid,6.17f),At(mid,9.21f),.073f,Light,4);
            }
        }
        void Towers(){
            float start=yaw;yaw+=Axis;
            // The active tower is eccentric. A rectangular concrete core
            // stands behind the two overhanging, inverted glazed cabs.
            const float x=-295.74f,z=-168.03f;
            Box(6.48f,6.08f,-2.33f,42.68f,0xaea59a,Stone,-287.99f,-168.09f);
            Box(4.77f,5.21f,12.16f,42.81f,0xb5aca3,Stone,-291.67f,-168.09f);
            Box(6.91f,6.49f,42.63f,42.91f,Taupe,Metal,-287.99f,-168.09f);
            Drum(near?32:16,5.59f,5.59f,-2.23f,26.03f,0xb7ae9d,Stone,x,z);
            Drum(near?32:16,5.67f,6.88f,25.91f,27.27f,0x443d42,Metal,x,z);
            Drum(near?32:16,7.29f,7.29f,27.17f,35.04f,0x5e585b,Rib,x,z);
            for(int i=0;i<3;i++){
                float y=27.11f+i*3.87f;
                Drum(near?32:16,7.4f,7.4f,y,y+.18f,0x37333a,Metal,x,z);
            }
            for(int k=0;k<2;k++){
                float lo=35.01f+k*5.62f;
                Drum(16,5.44f,6.77f,lo,lo+4.15f,0x273844,Window,x,z);
                Drum(16,6.88f,7.21f,lo+4.13f,lo+4.43f,Onyx,Metal,x,z);
                Drum(16,7.21f,6.79f,lo+4.4f,lo+5.62f,0x5c5959,Rib,x,z);
                var front=Ring(16,5.47f,lo,0,1,x,z);
                var back=Ring(16,6.84f,lo+4.11f,0,1,x,z);
                for(int i=0;i<16;i++)Rod(front[i],back[i],.146f,Tar,5);
            }
            Drum(16,4.06f,3.67f,46.19f,48.31f,0x6e6a64,Metal,x,z);
            Drum(12,1.27f,.53f,48.27f,49.2f,Seam,Metal,x,z);
            for(int i=-1;i<=1;i++){
                float px=x+i*4.82f;
                Rod(V(px,46.11f,z),V(px,54.69f-1.16f*Mathf.Abs(i),z),.132f,Charcoal,6);
                if(near)Rod(V(px,49.73f,z),V(px,51.42f,z),.183f,0xc45f46,5);
            }
            if(near){
                for(int i=0;i<8;i++){
                    var a=Ring(8,5.32f,46.22f,0,1,x,z);
                    Rod(a[i],a[i]+U*1.43f,.082f,Light,5);
                    Rod(a[i]+U*1.37f,a[(i+1)%8]+U*1.37f,.084f,Light,5);
                }
                for(int j=-1;j<=1;j+=2){
                    Box(1.14f,.18f,15.16f,42.61f,Taupe,Rib,-287.04f,-168.08f+j*3.05f);
                    for(int i=0;i<3;i++)Box(.57f,.22f,40.94f,41.71f,Onyx,Window,-290.03f+i*1.32f,-168.08f+j*3.05f);
                }
            }
            // The historic 1953 tower sits over the older terminal. It has
            // a narrow polygonal watch room and an independent access core.
            const float aX=14.35f,aZ=-231.48f;
            Box(9.45f,6.92f,7.53f,29.52f,OldWhite,Stone,19.38f,-234.77f,-.51f);
            Drum(12,4.15f,3.48f,5.37f,27.37f,Porcelain,Stone,aX,aZ);
            Drum(12,3.57f,4.54f,27.32f,28.51f,Shell,Metal,aX,aZ);
            Drum(12,4.18f,4.18f,28.44f,30.53f,Light,Metal,aX,aZ);
            Drum(12,5.12f,5.12f,30.51f,30.84f,Alloy,Metal,aX,aZ);
            Drum(12,3.71f,4.52f,30.74f,34.19f,Ocean,Window,aX,aZ);
            Drum(12,4.79f,4.23f,34.12f,34.56f,Shell,Metal,aX,aZ);
            Drum(12,4.21f,.84f,34.55f,35.84f,Light,Metal,aX,aZ);
            Rod(V(aX,35.39f,aZ),V(aX,41,aZ),.168f,Charcoal,7);
            if(near){
                var l=Ring(12,3.76f,30.74f,0,1,aX,aZ);
                var h=Ring(12,4.56f,34.21f,0,1,aX,aZ);
                var rail=Ring(12,5.01f,30.76f,0,1,aX,aZ);
                for(int i=0;i<12;i++){
                    Rod(l[i],h[i],.115f,Light,5);
                    Rod(rail[i],rail[i]+U*.91f,.069f,Seam,4);
                    Rod(rail[i]+U*.9f,rail[(i+1)%12]+U*.9f,.07f,Seam,4);
                }
                for(int i=0;i<5;i++){
                    float y=13.67f+i*2.92f;
                    Box(7.03f,.31f,y,y+1.24f,Ocean,Window,21.08f,-231.77f,-.51f);
                }
            }
            yaw=start;
        }
        // w44000076. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PassA=new Plan(8,8,8,new int[]{
            -4842, -13984, -3802, -12524, -3332, -12264, -3392, -12794, -3532, -12864, -4512, -14114, -4572, -14764,
            -4912, -14724
        },new int[]{
            3, 1, 2, 1, 3, 4, 5, 6, 7, 5, 0, 1, 1, 4, 5, 0, 5, 7
        });
        // w665330840. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PassB=new Plan(4,4,4,new int[]{
            -9849, -57382, -9509, -57412, -9669, -59082, -10009, -59052
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w665330841. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PassC=new Plan(4,4,4,new int[]{
            -10513, -58994, -9473, -59104, -9633, -60614, -10673, -60504
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w927823406. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PassD=new Plan(4,4,4,new int[]{
            -2494, -35981, -1924, -36281, -2534, -37561, -3104, -37231
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w927823797. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PassE=new Plan(4,4,4,new int[]{
            -3705, -33338, -3265, -33578, -4745, -36278, -5185, -36018
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1019996850. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan General=new Plan(12,12,12,new int[]{
            86418, -16043, 89268, -16343, 89238, -16643, 89528, -16673, 89318, -18723, 88718, -18663, 88678, -19023,
            86628, -18803, 86668, -18453, 86218, -18403, 86188, -18653, 86148, -18643
        },new int[]{
            0, 1, 2, 2, 3, 4, 8, 6, 7, 9, 10, 11, 5, 2, 4, 6, 8, 5, 9, 11, 0, 8, 2, 5, 0, 8, 9, 2, 8, 0
        });
        // w10676878. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Satellite=new Plan(182,182,182,new int[]{
            -79382, 70820, -78282, 70700, -78312, 70460, -77182, 70340, -77092, 71140, -79172, 72970, -78862, 73330,
            -78022, 72590, -78182, 72400, -77062, 71420, -77022, 71880, -77252, 72190, -77382, 72090, -79082, 74320,
            -78952, 74420, -79162, 74690, -78922, 74870, -78822, 74740, -78612, 74900, -77922, 74010, -78142, 73840,
            -76972, 72310, -76932, 72690, -74582, 72440, -74362, 74530, -73902, 74480, -74022, 73350, -74322, 73390,
            -74422, 72430, -71362, 72100, -71142, 74190, -70672, 74140, -70792, 73010, -71072, 73040, -71172, 72080,
            -67152, 71650, -66932, 73740, -66452, 73690, -66572, 72560, -66822, 72590, -66922, 71630, -58972, 70790,
            -58752, 72870, -58302, 72820, -58422, 71700, -58692, 71730, -58802, 70770, -56242, 70500, -56022, 72580,
            -55552, 72530, -55672, 71410, -55972, 71440, -56072, 70480, -51522, 70000, -51302, 72080, -50852, 72030,
            -50972, 70910, -51232, 70940, -51332, 69980, -47802, 69600, -47572, 71680, -47112, 71640, -47232, 70510,
            -47522, 70540, -47632, 69580, -44082, 69210, -43862, 71290, -43392, 71240, -43512, 70120, -43762, 70140,
            -43862, 69180, -37392, 68500, -37172, 70580, -36652, 70530, -36772, 69400, -37082, 69430, -37192, 68470,
            -33922, 68130, -33702, 70210, -33232, 70160, -33352, 69040, -33622, 69070, -33722, 68110, -30452, 67760,
            -30232, 69840, -29762, 69790, -29882, 68670, -30122, 68700, -30222, 67730, -29122, 67620, -29012, 68580,
            -29122, 68590, -29002, 69710, -28532, 69660, -28652, 68540, -28832, 68560, -28932, 67600, -28562, 67560,
            -28912, 64250, -30562, 64420, -30792, 62260, -31262, 62310, -31152, 63420, -30832, 63390, -30722, 64440,
            -32792, 64660, -33022, 62500, -33502, 62550, -33382, 63660, -33052, 63630, -32942, 64680, -36512, 65060,
            -36742, 62890, -37212, 62940, -37092, 64060, -36762, 64020, -36652, 65070, -44702, 65920, -44932, 63760,
            -45402, 63810, -45282, 64930, -45012, 64900, -44902, 65950, -47172, 66190, -47402, 64020, -47872, 64070,
            -47762, 65190, -47512, 65160, -47402, 66210, -51882, 66690, -52112, 64520, -52582, 64570, -52462, 65690,
            -52232, 65660, -52122, 66710, -55102, 67030, -55332, 64870, -55802, 64920, -55692, 66030, -55472, 66010,
            -55352, 67060, -59562, 67500, -59792, 65340, -60272, 65390, -60152, 66500, -59892, 66480, -59782, 67530,
            -66342, 68220, -66452, 67170, -66382, 67160, -66492, 66050, -66962, 66100, -66842, 67210, -66592, 67190,
            -66482, 68240, -69102, 68510, -69212, 67460, -69102, 67450, -69222, 66340, -69692, 66390, -69572, 67500,
            -69322, 67480, -69202, 68530, -73562, 68990, -73672, 67940, -73572, 67930, -73682, 66810, -74192, 66870,
            -74072, 67980, -73802, 67950, -73692, 69000, -76262, 69270, -76372, 68220, -76292, 68220, -76402, 67100,
            -76882, 67150, -76762, 68270, -76542, 68240, -76432, 69290, -77282, 69380, -77202, 70110, -79432, 70350
        },new int[]{
            0, 1, 2, 8, 6, 7, 20, 12, 13, 17, 15, 16, 14, 18, 19, 21, 22, 23, 27, 25, 26, 33, 31, 32, 39, 36, 37, 37, 38,
            39, 45, 43, 44, 51, 49, 50, 57, 55, 56, 63, 61, 62, 69, 66, 67, 67, 68, 69, 75, 73, 74, 81, 79, 80, 87, 84,
            85, 85, 86, 87, 90, 91, 92, 95, 93, 94, 96, 97, 98, 103, 101, 102, 109, 107, 108, 115, 113, 114, 121, 119,
            120, 127, 125, 126, 133, 130, 131, 131, 132, 133, 139, 136, 137, 137, 138, 139, 145, 143, 144, 148, 149, 150,
            153, 151, 152, 156, 157, 158, 161, 159, 160, 164, 165, 166, 169, 167, 168, 172, 173, 174, 177, 175, 176, 178,
            179, 180, 181, 0, 2, 6, 8, 5, 20, 13, 14, 15, 17, 14, 14, 19, 20, 25, 27, 24, 31, 33, 30, 36, 39, 35, 43, 45,
            42, 49, 51, 48, 55, 57, 54, 61, 63, 60, 66, 69, 65, 73, 75, 72, 79, 81, 78, 84, 87, 83, 93, 95, 92, 89, 98,
            99, 101, 103, 100, 107, 109, 106, 113, 115, 112, 119, 121, 118, 125, 127, 124, 130, 133, 129, 136, 139, 135,
            143, 145, 142, 153, 150, 151, 161, 158, 159, 167, 169, 166, 175, 177, 174, 180, 181, 2, 4, 5, 8, 18, 14, 17,
            23, 24, 27, 29, 30, 33, 35, 39, 40, 41, 42, 45, 47, 48, 51, 53, 54, 57, 59, 60, 63, 65, 69, 70, 71, 72, 75,
            77, 78, 81, 83, 87, 88, 90, 92, 95, 99, 100, 103, 105, 106, 109, 111, 112, 115, 117, 118, 121, 123, 124, 127,
            129, 133, 134, 135, 139, 140, 141, 142, 145, 150, 153, 148, 158, 161, 156, 164, 166, 169, 172, 174, 177, 180,
            2, 3, 4, 8, 9, 12, 20, 11, 23, 27, 28, 29, 33, 34, 147, 40, 41, 41, 45, 46, 47, 51, 52, 53, 57, 58, 59, 63,
            64, 117, 65, 70, 71, 75, 76, 77, 81, 82, 104, 83, 88, 96, 90, 95, 99, 103, 104, 105, 109, 110, 111, 115, 116,
            117, 121, 122, 123, 127, 128, 53, 134, 135, 141, 145, 146, 147, 148, 153, 155, 156, 161, 170, 164, 169, 171,
            172, 177, 178, 180, 3, 21, 11, 20, 170, 23, 28, 155, 35, 154, 141, 41, 46, 140, 47, 52, 128, 59, 64, 116, 71,
            76, 105, 82, 83, 90, 96, 89, 88, 99, 104, 82, 105, 110, 65, 117, 122, 59, 128, 129, 52, 135, 140, 41, 141,
            146, 147, 153, 154, 155, 161, 162, 164, 170, 163, 171, 177, 178, 171, 3, 4, 11, 21, 10, 163, 28, 29, 141, 46,
            47, 129, 58, 59, 117, 70, 71, 82, 110, 77, 98, 89, 96, 83, 104, 105, 71, 116, 117, 64, 123, 128, 40, 147, 154,
            35, 155, 162, 23, 4, 9, 3, 171, 178, 23, 10, 21, 35, 162, 34, 129, 53, 58, 99, 88, 89, 53, 129, 134, 34, 163,
            29, 4, 23, 171, 171, 23, 170, 135, 52, 53, 111, 77, 110, 65, 122, 123, 163, 34, 162, 28, 163, 170, 23, 9, 10,
            123, 64, 65, 77, 111, 76, 40, 154, 35, 147, 41, 146, 116, 76, 111, 47, 140, 141
        });
        // w159512312. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan One=new Plan(18,18,18,new int[]{
            -2208, -24609, -958, -25699, 3242, -20779, 4842, -22159, 4972, -22019, 7942, -24579, 7882, -24639, 8292,
            -25009, 8362, -24949, 9162, -25639, 872, -37779, 142, -37379, 182, -37309, -328, -37039, -378, -37099, -3958,
            -35199, -798, -29229, -4118, -27429
        },new int[]{
            1, 2, 3, 6, 4, 5, 7, 8, 9, 12, 10, 11, 13, 14, 15, 1, 17, 0, 4, 6, 3, 16, 10, 12, 13, 15, 16, 17, 1, 16, 3, 6,
            1, 10, 16, 9, 12, 13, 16, 16, 1, 6, 9, 16, 7, 7, 16, 6
        });
        // w239912294. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan South=new Plan(4,4,4,new int[]{
            -10670, -60501, -2700, -61371, -3090, -64921, -11060, -64051
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w29492352. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan DockA=new Plan(27,27,27,new int[]{
            -46680, -10336, -1720, -15056, -1930, -17136, -3600, -16966, -3620, -17176, -3910, -17146, -3930, -17346,
            -4550, -17286, -4620, -17156, -5310, -17486, -5430, -17246, -6240, -17636, -6390, -17326, -6650, -17446,
            -7060, -16606, -30810, -14116, -30710, -13986, -30110, -14056, -30050, -13446, -30640, -13386, -30750, -13166,
            -31110, -13016, -31470, -13096, -31730, -13366, -31760, -13766, -31600, -14036, -46900, -12426
        },new int[]{
            3, 1, 2, 3, 4, 5, 5, 6, 7, 8, 9, 10, 10, 11, 12, 12, 13, 14, 15, 16, 17, 18, 19, 20, 24, 25, 26, 8, 1, 3, 8,
            5, 7, 14, 10, 12, 14, 15, 17, 18, 20, 21, 23, 24, 26, 5, 8, 3, 10, 14, 8, 14, 17, 18, 0, 23, 26, 1, 8, 14, 1,
            18, 21, 23, 0, 22, 18, 1, 14, 22, 0, 21, 1, 21, 0
        });
        // w29492353. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan DockB=new Plan(42,42,42,new int[]{
            -34740, -39850, -34650, -39860, -34510, -38570, -34050, -38610, -34200, -39910, -33240, -40010, -33090,
            -38680, -32640, -38720, -32780, -40060, -27900, -40570, -27740, -39260, -27280, -39310, -27430, -40620,
            -20870, -41310, -20740, -40060, -20280, -40100, -20420, -41360, -19180, -41490, -19040, -40230, -18580,
            -40270, -18720, -41540, -14300, -42040, -14110, -40460, -13650, -40510, -13830, -42090, -9510, -42530, -9650,
            -43960, -9950, -43940, -10300, -47240, -20250, -46210, -20560, -49330, -21020, -49280, -20700, -46160, -22180,
            -46010, -22500, -49140, -22960, -49090, -22610, -45970, -27490, -45470, -27820, -48560, -28230, -48520,
            -27890, -45430, -35250, -44650
        },new int[]{
            4, 2, 3, 8, 6, 7, 12, 10, 11, 16, 14, 15, 20, 18, 19, 24, 22, 23, 27, 25, 26, 21, 28, 29, 29, 30, 31, 36, 34,
            35, 40, 38, 39, 1, 41, 0, 2, 4, 1, 6, 8, 5, 10, 12, 9, 14, 16, 13, 18, 20, 17, 22, 24, 21, 25, 27, 24, 29, 31,
            32, 34, 36, 33, 38, 40, 37, 4, 41, 1, 9, 40, 8, 40, 9, 12, 32, 13, 16, 29, 17, 20, 28, 24, 27, 16, 29, 32, 12,
            36, 37, 5, 41, 4, 29, 16, 17, 29, 20, 21, 28, 21, 24, 13, 36, 12, 8, 41, 5, 13, 32, 33, 13, 33, 36, 41, 8, 40,
            40, 12, 37
        });
        // w44000065. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan BusD=new Plan(4,4,4,new int[]{
            -13826, -46868, -11316, -47138, -12296, -56608, -14816, -56338
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w44351977. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan BusA=new Plan(12,12,12,new int[]{
            -274, -18806, -664, -18466, -64, -17766, 886, -18576, 1066, -18596, 1996, -19706, -754, -22916, -1114, -22826,
            -1334, -23096, -1204, -23426, -2204, -24606, -2964, -22766
        },new int[]{
            0, 1, 2, 3, 4, 5, 0, 6, 7, 8, 9, 10, 7, 11, 0, 0, 2, 3, 0, 5, 6, 11, 8, 10, 5, 0, 3, 11, 7, 8
        });
        // w4684660. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Centre=new Plan(30,30,30,new int[]{
            -11449, -32764, -10509, -24154, -9599, -17044, -8699, -17524, -8589, -16444, -7059, -16604, -6649, -17444,
            -6389, -17324, -6239, -17634, -5429, -17244, -5309, -17484, -4619, -17154, -4549, -17294, -3929, -17354,
            -3909, -17154, -3619, -17184, -3599, -16964, -3219, -17004, -3669, -21324, -2959, -22764, -2209, -24604,
            -4119, -27424, -6479, -31834, -7339, -36364, -7799, -40794, -9649, -40614, -9839, -42504, -11279, -42354,
            -11139, -41094, -12129, -41374
        },new int[]{
            3, 1, 2, 3, 4, 5, 6, 7, 8, 8, 9, 10, 10, 11, 12, 13, 14, 15, 15, 16, 17, 21, 19, 20, 23, 24, 25, 28, 26, 27,
            28, 29, 0, 18, 3, 8, 3, 5, 6, 10, 12, 13, 18, 15, 17, 1, 19, 21, 0, 25, 28, 26, 28, 25, 3, 18, 1, 3, 6, 8, 18,
            10, 13, 15, 18, 13, 1, 22, 0, 25, 0, 23, 19, 1, 18, 10, 18, 8, 23, 0, 22, 22, 1, 21
        });
        // w634617986. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Two=new Plan(17,17,17,new int[]{
            -9953, -43945, -9653, -43955, -9513, -42535, -9833, -42495, -9653, -40615, -7803, -40795, -7343, -36365,
            -6473, -31835, -4193, -33085, -4393, -33445, -4943, -33155, -5243, -35985, -1973, -37895, -2343, -41405,
            -2013, -41445, -3733, -58035, -11333, -57225
        },new int[]{
            2, 3, 4, 10, 6, 7, 10, 8, 9, 5, 12, 13, 13, 14, 15, 1, 16, 0, 2, 4, 5, 8, 10, 7, 1, 13, 15, 16, 1, 15, 1, 2,
            5, 11, 6, 10, 13, 1, 5, 6, 11, 5, 12, 5, 11
        });
        // w924402828. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Remote=new Plan(4,4,4,new int[]{
            -2857, -7699, -477, -7949, -1097, -13919, -3477, -13669
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w927813296. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Security=new Plan(4,4,4,new int[]{
            -4115, -27425, -795, -29225, -3135, -33645, -6475, -31835
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w929648468. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Annex=new Plan(16,16,16,new int[]{
            -1383, -18759, -943, -19149, -1173, -19489, -903, -19729, -1133, -20079, -1403, -19839, -1963, -20659, -1693,
            -20899, -1923, -21239, -2203, -20999, -2763, -21829, -2493, -22079, -2713, -22399, -2993, -22169, -3153,
            -22379, -3443, -21779
        },new int[]{
            0, 1, 2, 5, 3, 4, 9, 7, 8, 13, 11, 12, 13, 14, 15, 5, 0, 2, 3, 5, 2, 7, 9, 6, 11, 13, 10, 6, 0, 5, 15, 6, 9,
            15, 10, 13, 6, 15, 0, 10, 15, 9
        });
        // w974071187. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Apron=new Plan(8,8,8,new int[]{
            -1195, -23429, -1335, -23099, -1115, -22829, -755, -22919, 1995, -19709, 3235, -20779, -955, -25689, -2205,
            -24609
        },new int[]{
            3, 1, 2, 3, 4, 5, 0, 6, 7, 1, 3, 0, 6, 3, 5, 6, 0, 3
        });
        // w843109726. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Active=new Plan(12,12,12,new int[]{
            -30105, -14050, -30705, -13985, -30855, -14165, -31230, -14245, -31570, -14090, -31760, -13770, -31725,
            -13370, -31470, -13095, -31110, -13020, -30755, -13170, -30635, -13385, -30050, -13445
        },new int[]{
            1, 2, 3, 1, 4, 5, 10, 6, 7, 10, 8, 9, 1, 11, 0, 4, 1, 3, 10, 7, 8, 11, 1, 10, 6, 10, 5, 5, 10, 1
        });
        // w927808698. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Old=new Plan(14,14,14,new int[]{
            -1340, -23100, -1110, -22830, -760, -22915, -675, -22820, -100, -23320, 40, -23720, -5, -23780, 95, -23865,
            -125, -24125, -225, -24045, -265, -24095, -685, -24030, -1275, -23525, -1200, -23425
        },new int[]{
            13, 1, 2, 2, 3, 4, 4, 5, 6, 6, 7, 8, 9, 10, 11, 11, 12, 13, 1, 13, 0, 11, 4, 6, 6, 8, 9, 4, 11, 13, 4, 13, 2,
            11, 6, 9
        });
        // w927753619. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Steering=new Plan(12,12,12,new int[]{
            -26900, -14155, -30085, -13815, -30050, -13445, -30635, -13385, -30755, -13170, -31110, -13020, -31470,
            -13095, -31725, -13370, -31750, -13635, -34395, -13355, -34250, -12005, -26755, -12810
        },new int[]{
            0, 1, 2, 2, 3, 4, 7, 8, 9, 2, 11, 0, 11, 2, 4, 10, 7, 9, 11, 4, 5, 7, 10, 6, 11, 5, 10, 6, 10, 5
        });
        // w974071186. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan UpperOne=new Plan(16,16,16,new int[]{
            7885, -24635, 8295, -25010, 8360, -24945, 9160, -25635, 870, -37775, 140, -37385, 180, -37315, -325, -37040,
            -375, -37105, -3960, -35200, -965, -29555, 415, -30285, 2170, -27730, 965, -26700, 4975, -22015, 7940, -24575
        },new int[]{
            1, 2, 3, 6, 4, 5, 7, 8, 9, 9, 10, 11, 12, 13, 14, 14, 15, 0, 11, 4, 6, 7, 9, 11, 12, 14, 0, 4, 11, 3, 6, 7,
            11, 1, 12, 0, 12, 3, 11, 3, 12, 1
        });
        // w979334949. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan LandsideRoof=new Plan(33,33,33,new int[]{
            -2145, -42780, -2035, -42790, -1765, -40205, -1575, -39035, -1295, -37950, -930, -36935, -335, -35730, -400,
            -35690, 1655, -31840, 2135, -31130, 2365, -31280, 3355, -29830, 3795, -29185, 3575, -29025, 3675, -28875,
            3900, -29035, 4190, -28605, 3970, -28445, 4060, -28310, 6890, -24995, 6935, -25020, 7015, -24905, 9625,
            -24890, 1880, -36235, 1545, -36770, 1175, -37530, 730, -38840, 465, -40225, -1205, -56155, -3615, -57905,
            -3445, -56280, -3550, -56275, -2225, -43310
        },new int[]{
            5, 25, 4, 25, 5, 6, 6, 7, 8, 8, 9, 10, 15, 13, 14, 16, 17, 18, 18, 19, 20, 20, 21, 22, 30, 28, 29, 30, 31, 32,
            32, 0, 1, 26, 4, 25, 23, 6, 8, 13, 15, 12, 16, 18, 20, 15, 22, 23, 32, 28, 30, 27, 32, 1, 27, 3, 26, 23, 12,
            15, 22, 16, 20, 6, 23, 24, 32, 27, 28, 2, 27, 1, 23, 11, 12, 22, 15, 16, 3, 27, 2, 23, 10, 11, 4, 26, 3, 23,
            8, 10, 6, 24, 25
        });
        // w1039284704. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan CarDeck=new Plan(95,95,95,new int[]{
            -1070, -58455, -1040, -58975, -905, -59460, 635, -62790, -80, -63130, -175, -62940, -1820, -62095, -3345,
            -58795, -3515, -58035, -3515, -57235, -3595, -57225, -3430, -55750, -3515, -55740, -3490, -55450, -3425,
            -54870, -3340, -54875, -3030, -51900, -3115, -51885, -3025, -51015, -2940, -51025, -2625, -48025, -2710,
            -48015, -2620, -47160, -2540, -47170, -2225, -44190, -2315, -44175, -2225, -43310, -2135, -43315, -1935,
            -41410, -2165, -41380, -1725, -37105, -2185, -36880, -2005, -36480, -1100, -36955, 1655, -31840, 2135, -31130,
            2365, -31280, 3795, -29185, 3575, -29025, 3675, -28875, 3900, -29035, 4190, -28605, 3970, -28445, 4060,
            -28310, 7550, -24225, 7665, -24325, 9880, -22410, 10535, -21920, 11575, -21315, 12600, -20895, 12705, -21185,
            12770, -21245, 12970, -21175, 13170, -21745, 12195, -22125, 11280, -22620, 10505, -23185, 9775, -23845, 10300,
            -25280, 7965, -28695, 7820, -28410, 7910, -28630, 5220, -32580, 5420, -32720, 5260, -32950, 5155, -32875,
            4970, -33150, 5075, -33220, 4915, -33455, 4550, -33205, 4310, -33560, 4475, -33675, 3625, -34920, 3365,
            -34945, 3345, -34980, 3680, -34985, 1200, -38630, 905, -39885, 770, -40860, 2180, -41350, 1890, -42225, 635,
            -42095, 55, -47675, 620, -47730, 580, -48025, 25, -47970, -190, -50005, -235, -51305, 280, -51360, 265,
            -51885, -385, -51870, -530, -53245, 235, -53235, 375, -55920, -750, -55365
        },new int[]{
            5, 3, 4, 2, 6, 7, 0, 8, 9, 9, 10, 11, 11, 12, 13, 13, 14, 15, 19, 17, 18, 23, 21, 22, 27, 25, 26, 28, 29, 30,
            30, 31, 32, 36, 34, 35, 40, 38, 39, 41, 42, 43, 43, 44, 45, 54, 48, 50, 50, 48, 49, 51, 52, 53, 60, 58, 59,
            40, 61, 62, 65, 63, 64, 66, 67, 68, 70, 71, 72, 74, 75, 76, 81, 79, 80, 82, 83, 84, 87, 88, 89, 94, 92, 93, 3,
            5, 2, 8, 0, 7, 11, 13, 15, 17, 19, 16, 21, 23, 20, 25, 27, 24, 30, 32, 33, 70, 34, 36, 38, 40, 37, 60, 43, 45,
            55, 48, 54, 54, 51, 53, 45, 58, 60, 63, 65, 62, 66, 68, 69, 70, 72, 73, 33, 74, 76, 79, 81, 78, 82, 84, 85,
            87, 89, 90, 92, 94, 91, 6, 2, 5, 94, 9, 11, 86, 20, 85, 85, 23, 82, 28, 81, 27, 30, 77, 28, 77, 30, 33, 62,
            36, 37, 58, 45, 57, 48, 55, 47, 51, 54, 50, 36, 62, 69, 69, 65, 66, 34, 70, 73, 91, 16, 90, 19, 90, 16, 7, 1,
            2, 24, 82, 23, 78, 28, 77, 74, 33, 34, 43, 60, 41, 56, 47, 55, 65, 69, 62, 90, 19, 87, 94, 15, 91, 7, 0, 1,
            27, 81, 24, 62, 37, 40, 47, 56, 46, 41, 61, 40, 16, 91, 15, 9, 94, 0, 57, 46, 56, 36, 69, 70, 15, 94, 11, 46,
            57, 45, 77, 33, 76, 87, 19, 86, 61, 41, 60, 20, 86, 19, 34, 73, 74, 23, 85, 20, 81, 28, 78, 82, 24, 81
        });
        // w28960490. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Tram=new Plan(18,18,18,new int[]{
            13415, -57450, 13695, -58625, 14090, -59930, 14645, -61405, 12350, -62355, 11730, -60705, 11290, -59260,
            10965, -57880, 10595, -55565, 9005, -55745, 8790, -52745, 10450, -52755, 10505, -51100, 10750, -48940, 13200,
            -49355, 12980, -51345, 12950, -53720, 13090, -55505
        },new int[]{
            2, 3, 4, 0, 7, 17, 16, 8, 11, 11, 9, 10, 14, 12, 13, 12, 14, 15, 5, 2, 4, 7, 0, 6, 9, 11, 8, 12, 15, 11, 2, 5,
            1, 17, 8, 16, 11, 15, 16, 6, 1, 5, 8, 17, 7, 1, 6, 0
        });
        // w29109435. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Shopping=new Plan(15,15,15,new int[]{
            6935, -54070, 7850, -54015, 7855, -54065, 7785, -54070, 7800, -54320, 7815, -54570, 7885, -54565, 7885,
            -54615, 6970, -54670, 7150, -56495, 530, -57400, 290, -54805, 240, -53590, 260, -52055, 6905, -52225
        },new int[]{
            3, 1, 2, 5, 6, 7, 8, 9, 10, 0, 11, 12, 12, 13, 14, 1, 3, 0, 5, 7, 8, 11, 8, 10, 12, 14, 0, 0, 3, 4, 4, 5, 8,
            11, 0, 8, 0, 4, 8
        });
        // w28990522. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkTwo=new Plan(81,81,81,new int[]{
            2840, -41505, 2890, -41360, 3535, -41590, 3485, -41735, 6745, -42875, 6905, -42370, 7530, -42605, 7375,
            -43095, 10265, -44095, 9840, -45425, 9960, -45390, 10490, -45530, 10525, -45620, 10175, -46975, 10110, -46960,
            9885, -48085, 9690, -48600, 9640, -48630, 9200, -48550, 9260, -48290, 9175, -48275, 8985, -49525, 9070,
            -49535, 9165, -49430, 9260, -49445, 9340, -49540, 9280, -50150, 9235, -50245, 9105, -50290, 9010, -50225,
            8985, -50110, 8925, -50105, 8855, -50905, 8925, -50905, 9005, -50765, 9145, -50780, 9205, -50925, 9165,
            -51470, 9120, -51595, 8970, -51625, 8820, -51465, 8790, -52270, 260, -52055, 450, -49115, 360, -49145, 120,
            -49085, 190, -48495, 235, -48450, 515, -48530, 715, -47125, 615, -47155, 370, -47075, 450, -46590, 490,
            -46555, 805, -46610, 810, -46575, 470, -46475, 575, -45955, 920, -46015, 580, -45910, 710, -45370, 1040,
            -45430, 705, -45320, 800, -44770, 1160, -44880, 1430, -43790, 1315, -43885, 1195, -43875, 1110, -43700, 1285,
            -43100, 1390, -43040, 1495, -43090, 1535, -43240, 1600, -43250, 1700, -42840, 1410, -42820, 1385, -42755,
            1515, -42310, 1765, -42365, 1825, -42435, 2205, -41285
        },new int[]{
            0, 1, 2, 4, 5, 6, 7, 8, 9, 12, 10, 11, 14, 12, 13, 17, 19, 16, 19, 17, 18, 22, 23, 24, 22, 25, 26, 29, 27, 28,
            27, 29, 30, 33, 34, 35, 33, 36, 37, 37, 38, 39, 40, 41, 42, 43, 44, 45, 48, 46, 47, 52, 50, 51, 54, 52, 53,
            58, 56, 57, 61, 59, 60, 64, 62, 63, 68, 66, 67, 72, 68, 69, 69, 70, 71, 74, 75, 76, 76, 77, 78, 79, 80, 0, 0,
            2, 3, 4, 6, 7, 10, 12, 9, 16, 19, 15, 25, 22, 24, 27, 30, 26, 36, 33, 35, 37, 39, 40, 32, 42, 43, 46, 43, 45,
            50, 52, 49, 56, 58, 55, 59, 61, 58, 62, 64, 61, 66, 68, 65, 69, 71, 72, 79, 76, 78, 79, 0, 3, 20, 9, 14, 12,
            14, 9, 20, 15, 19, 30, 22, 26, 40, 33, 37, 42, 32, 40, 46, 48, 43, 52, 54, 49, 20, 55, 58, 3, 65, 73, 68, 72,
            65, 76, 79, 74, 65, 3, 4, 9, 20, 7, 15, 20, 14, 22, 30, 21, 33, 40, 32, 20, 49, 54, 55, 20, 54, 65, 4, 64, 65,
            72, 73, 3, 74, 79, 7, 20, 4, 21, 30, 31, 31, 32, 43, 21, 49, 20, 64, 4, 61, 3, 73, 74, 21, 31, 43, 61, 4, 58,
            58, 4, 20, 48, 21, 43, 49, 21, 48
        });
        // w29109434. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkThree=new Plan(71,71,71,new int[]{
            10015, -60495, 9970, -60330, 10260, -60255, 10430, -60810, 10080, -60875, 10845, -62940, 10915, -62905, 10930,
            -62765, 11100, -62695, 11180, -62765, 11390, -63270, 11400, -63400, 11315, -63525, 11185, -63530, 11095,
            -63430, 11055, -63445, 11385, -64145, 8540, -65525, 8760, -65865, 8205, -66115, 8090, -65740, 3710, -67860,
            3265, -66855, 3210, -66870, 3120, -67095, 3015, -67105, 2925, -67025, 2695, -66515, 2690, -66390, 2775,
            -66270, 2885, -66265, 2975, -66370, 3040, -66340, 2885, -65980, 2820, -66000, 2840, -66065, 2575, -66175,
            2320, -65635, 2600, -65510, 2630, -65555, 2695, -65535, 1685, -62600, 1625, -62605, 1610, -62755, 1500,
            -62825, 1330, -62720, 1185, -62160, 1210, -62075, 1290, -61980, 1545, -62075, 1445, -61700, 1080, -61845, 945,
            -61250, 1205, -61185, 1305, -61210, 1245, -60955, 635, -61105, 50, -58015, 610, -57905, 530, -57400, 9020,
            -56240, 9395, -58390, 9470, -58370, 9490, -58260, 9585, -58195, 9690, -58205, 9765, -58310, 9885, -58895,
            9770, -59030, 9525, -58920, 9960, -60500
        },new int[]{
            0, 1, 2, 0, 3, 4, 9, 7, 8, 6, 9, 10, 14, 11, 12, 12, 13, 14, 15, 16, 17, 17, 18, 19, 20, 21, 22, 26, 24, 25,
            23, 26, 27, 31, 28, 29, 29, 30, 31, 34, 35, 36, 39, 37, 38, 45, 43, 44, 42, 45, 46, 49, 47, 48, 53, 51, 52,
            50, 53, 54, 55, 56, 57, 58, 59, 60, 62, 63, 64, 64, 65, 66, 69, 67, 68, 3, 0, 2, 7, 9, 6, 11, 14, 10, 17, 19,
            20, 24, 26, 23, 28, 31, 27, 37, 34, 36, 43, 45, 42, 47, 49, 46, 53, 50, 51, 55, 57, 58, 58, 60, 61, 62, 64,
            66, 67, 69, 66, 70, 0, 4, 14, 6, 10, 5, 14, 15, 4, 17, 20, 31, 23, 27, 23, 31, 32, 37, 39, 34, 49, 42, 46, 69,
            55, 61, 55, 58, 61, 69, 62, 66, 14, 5, 6, 32, 20, 22, 23, 32, 22, 40, 34, 39, 42, 49, 41, 55, 69, 54, 62, 69,
            61, 17, 5, 15, 20, 32, 33, 34, 40, 33, 50, 69, 49, 54, 69, 50, 17, 4, 5, 49, 70, 41, 70, 49, 69, 41, 4, 20, 4,
            41, 70, 40, 20, 33, 41, 20, 40
        });
        // w28990534. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkOne=new Plan(63,63,63,new int[]{
            6815, -34905, 7050, -35040, 7055, -35105, 8200, -33420, 7910, -33185, 8090, -32940, 8345, -33125, 8255,
            -33245, 8310, -33285, 8635, -32850, 8310, -32625, 8690, -32175, 8905, -32360, 8955, -32310, 8745, -32100,
            9085, -31680, 9295, -31860, 9335, -31815, 9135, -31615, 9485, -31180, 9715, -31355, 9740, -31435, 9855,
            -31315, 9750, -31285, 9380, -30940, 9585, -30665, 9990, -31035, 10020, -31130, 10920, -30105, 10535, -29720,
            10725, -29520, 10775, -29555, 10880, -29450, 10845, -29410, 11030, -29210, 11420, -29635, 11515, -29530,
            11350, -29085, 12475, -28010, 12985, -28545, 14450, -30315, 14690, -30055, 15605, -30995, 15365, -31205,
            17385, -33435, 16095, -34680, 14870, -36055, 14545, -36500, 14755, -36700, 14435, -37075, 14180, -36860,
            12985, -38620, 11895, -40475, 9045, -38940, 9060, -39030, 8960, -39225, 8900, -39240, 8495, -39025, 8575,
            -38790, 8670, -38735, 5825, -37205, 6800, -35510, 6525, -35345
        },new int[]{
            0, 1, 2, 7, 4, 5, 5, 6, 7, 12, 10, 11, 16, 14, 15, 21, 18, 19, 19, 20, 21, 26, 23, 24, 24, 25, 26, 31, 29, 30,
            32, 33, 34, 39, 37, 38, 36, 39, 40, 43, 41, 42, 43, 44, 45, 47, 48, 49, 51, 52, 53, 56, 54, 55, 59, 56, 57,
            57, 58, 59, 59, 60, 61, 2, 62, 0, 4, 7, 3, 10, 12, 9, 14, 16, 13, 18, 21, 17, 27, 23, 26, 29, 31, 28, 32, 34,
            35, 37, 39, 36, 41, 43, 40, 43, 45, 46, 47, 49, 50, 3, 51, 53, 54, 56, 53, 62, 2, 61, 3, 7, 8, 9, 12, 13, 21,
            16, 17, 23, 27, 22, 35, 31, 32, 35, 36, 40, 27, 43, 46, 46, 47, 50, 56, 59, 53, 61, 2, 59, 50, 3, 8, 46, 16,
            21, 31, 35, 28, 43, 27, 40, 3, 53, 59, 3, 59, 2, 46, 13, 16, 40, 28, 35, 3, 50, 51, 50, 8, 9, 46, 21, 22, 40,
            27, 28, 13, 46, 50, 13, 50, 9, 46, 22, 27
        });
        // w1039096754. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SkyS=new Plan(4,4,4,new int[]{
            240, -52375, -3105, -51815, -3030, -51095, 285, -51240
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1039098362. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SkyN=new Plan(4,4,4,new int[]{
            -2710, -48015, -2620, -47160, 650, -47525, 525, -48370
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w661418698. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Prime=new Plan(31,31,31,new int[]{
            11230, -26715, 11280, -26810, 11350, -26750, 12245, -27740, 12175, -27805, 12270, -27860, 10395, -29710,
            10475, -29730, 10680, -29920, 10005, -30655, 9780, -30390, 8470, -31945, 7440, -33325, 7055, -33880, 7165,
            -33895, 7645, -34210, 7170, -34930, 6910, -34755, 6825, -34780, 6600, -34570, 5265, -36845, 5195, -36765,
            5145, -36850, 3970, -36220, 4015, -36135, 3905, -36110, 4300, -35390, 5810, -32950, 6885, -31455, 8255,
            -29775, 9925, -27960
        },new int[]{
            4, 2, 3, 4, 5, 6, 6, 7, 8, 8, 9, 10, 17, 14, 15, 15, 16, 17, 17, 18, 19, 19, 20, 21, 24, 22, 23, 24, 25, 26,
            12, 27, 28, 4, 30, 1, 30, 0, 1, 2, 4, 1, 6, 8, 10, 14, 17, 13, 22, 24, 21, 13, 27, 12, 30, 6, 29, 30, 4, 6,
            13, 17, 19, 26, 21, 24, 11, 29, 10, 29, 6, 10, 21, 26, 19, 29, 11, 28, 27, 19, 26, 12, 28, 11, 19, 27, 13
        });
        // w974071186. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Counter=new Plan(11,11,11,new int[]{
            415, -30285, 2170, -27730, 965, -26700, 4975, -22015, 7885, -24525, 7265, -25260, 720, -34940, -85, -36250,
            -425, -37080, -3960, -35200, -965, -29555
        },new int[]{
            1, 2, 3, 3, 4, 5, 7, 8, 9, 9, 10, 0, 1, 3, 5, 6, 7, 9, 6, 1, 5, 0, 6, 9, 1, 6, 0
        });
        static readonly Plan[] Footprints={
            PassA, PassB, PassC, PassD, PassE, General, Satellite, One, South, DockA, DockB, BusD, BusA, Centre, Two,
            Remote, Security, Annex, Apron, Active, Old, Steering, UpperOne, LandsideRoof, CarDeck, Tram, Shopping,
            ParkTwo, ParkThree, ParkOne, SkyS, SkyN, Prime, Counter
        };
    }
}
