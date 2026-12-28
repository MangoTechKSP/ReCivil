using UnityEngine;

namespace ReCivil {
    // Munich Airport. Passenger complex.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalEDDM : Form {
        public const double Lat=48.3545000,Lon=11.7895000;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalEDDM(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var airport=new TerminalEDDM(target,origin,radians,detail);
            airport.Centre();
            airport.Transit();
            airport.East();
            airport.West();
            airport.Towers();
        }
        public static bool Covers(float east,float north){
            if(east< -885||east>1000||north< -706||north>580)return false;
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
        const float Axis=.113f;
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
        void Centre(){
            float angle=yaw;yaw=angle+Axis;
            // Two side buildings, with the original public plaza open
            // between them. The lattice continues above their inner edges.
            const float mid=-50.02f;
            for(int s=-1;s<=1;s+=2){
                float z=mid+68.14f*s;
                Box(114.38f,18.43f,-2.92f,4.79f,Graphite,Stone,-119.89f,z);
                Loft(Rect(112.83f,18.36f,4.73f,-119.85f,z),
                     Rect(115.13f,22.53f,27.39f,-119.51f,z-1.98f*s),Smoke,Wall);
                Box(115.97f,23.86f,27.26f,28.14f,Zinc,Metal,-119.56f,z-1.97f*s);
                Box(113.51f,21.31f,28.08f,28.33f,Slate,Metal,-119.57f,z-1.97f*s);
                if(near){
                    for(int j=0;j<=28;j++){
                        float x=-176.11f+j*4.043f;
                        Rod(V(x,3.94f,z-s*9.14f),V(x,27.65f,z-s*13.28f),.184f,Light,5);
                        Rod(V(x,3.94f,z+s*9.17f),V(x,27.65f,z+s*9.32f),.117f,Seam,4);
                        if(j%5==2)Services(x,z+s*4.52f,10.23f,5.81f,28.32f,1.82f);
                    }
                    for(int i=1;i<7;i++){
                        float a=i/7f,h=4.22f+a*23.19f;
                        float pz=z-s*(9.24f+4.11f*a);
                        Rod(V(-176.47f,h,pz),V(-62.45f,h,pz),.132f,Seam,4);
                    }
                }
            }
            // Masts split into two legs at the roof saddle. Fine backstays
            // tie their heads to the glass wing and the central sail.
            for(int i=0;i<7;i++){
                float x=-197.32f+25.16f*i;
                Membrane(x,mid,44.83f,12.58f,28.61f,11.47f,i<6,false);
                for(int s=-1;s<=1;s+=2){
                    float z=mid+s*44.83f;
                    var a=V(x-.54f,-2.27f,z+s*2.21f);
                    var b=V(x+1.07f,28.62f,z+s*2.81f);
                    var d=V(x,28.61f,z);
                    var e=V(x,43.76f,z+s*2.09f);
                    Rod(a,d,.414f,Shell,near?10:5);
                    Rod(a,b,.356f,Zinc,near?10:5);
                    Rod(b,e,.292f,Light,near?8:4);
                    Rod(d,e,.293f,Light,near?8:4);
                    Rod(e,V(x,38.08f,mid+s*22.03f),.12f,Light,5);
                    Rod(e,V(x,29.73f,z+s*20.06f),.128f,Steel,4);
                    if(!near)continue;
                    Rod(d,b,.31f,Zinc,6);
                    for(int j=1;j<=4;j++){
                        float t=.191f*j;
                        Rod(Vector3.Lerp(d,e,t),Vector3.Lerp(b,e,t),.108f,Steel,4);
                    }
                    for(int j=1;j<=3;j++){
                        float t=j*.246f;
                        Rod(Vector3.Lerp(a,b,t),Vector3.Lerp(a,d,t),.123f,Light,5);
                    }
                    if(i==0||i==6){
                        float footX=x+(i==0?4.25f:-12.58f);
                        Rod(b,V(footX,-1.42f,z+1.32f*s),.146f,Steel,5);
                        Rod(d,V(footX,-1.42f,z-1.39f*s),.148f,Steel,5);
                    }
                }
            }
            // Barrel-glazed roof wings continue across the upper galleries.
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<6;j++){
                    float x=-197.32f+25.16f*j;
                    int steps=near?7:3;
                    Vector3 Span(float u,float v)=>V(x+u*25.16f,28.61f+.93f*v+2.12f*Mathf.Sin(v*Mathf.PI),mid+s*(44.83f+22.22f*v));
                    for(int k=0;k<steps;k++){
                        float t=k/(float)steps,r=(k+1f)/steps;
                        var a=Span(0,t);var b=Span(0,r);var c=Span(1,r);var d=Span(1,t);
                        Roof(a,b,c,d,Insulated,Window,true);
                        Rod(a,b,.218f,Steel,5);
                        if(j==5)Rod(c,d,.218f,Steel,5);
                        if(!near)continue;
                        Rod(a,d,.135f,Alloy,4);
                        for(int i=1;i<7;i++)Rod(Span(i/7f,t),Span(i/7f,r),.092f,Alloy,4);
                    }
                }
                // A thin recessed ticket and stair enclosure at ground level.
                float qz=mid+s*33.81f;
                Box(63.15f,5.93f,-1.82f,1.06f,Alloy,Stone,-120.26f,qz);
                Box(56.33f,4.41f,1.03f,1.17f,Smoke,Window,-120.26f,qz);
                Rails(P(-151.32f,qz-s*2.87f),P(-89.06f,qz-s*2.87f),1.04f,Zinc);
            }
            yaw=angle;
            Body(Hotel,23.24f,Deck,Smoke);
            Body(HotelExtension,23.36f,Deck,Smoke,true,4.17f);
            yaw=angle+Axis;
            // Nine smaller transverse sails over the hotel atrium.
            for(int i=0;i<9;i++){
                var pos=origin;
                origin=pos+Rotate(P(-45.59f,75.67f+i*8.06f),yaw);
                yaw+=Mathf.PI*.5f;
                Membrane(0,0,21.03f,4.03f,23.27f,5.69f,i<8,true);
                origin=pos;yaw=angle+Axis;
            }
            if(near)for(int i=0;i<6;i++){
                float z=86.25f+i*17.29f;
                Services(-78.52f,z,9.1f,6.33f,23.22f,1.62f);
                Services(-12.58f,z,7.75f,6.53f,23.22f,1.62f);
            }
            yaw=angle;
        }
        // A parabolic tensile surface. The fabric narrows at each bearing
        // and broadens to a full lens at the crown. The intermediate gaps
        // are separately glazed and braced so the plaza reads from below.
        void Membrane(float x,float z,float run,float half,float y,float rise,bool next,bool small){
            int segments=near?(small?10:20):6;
            int across=near?(small?3:6):2;
            Vector3 Sail(float t,float k){
                float weight=.017f+.966f*(1-Mathf.Pow(Mathf.Abs(t),1.14f));
                return V(x+k*half*weight,y+(1-t*t)*(rise+.91f*(1-k*k)),z+t*run);
            }
            for(int i=0;i<segments;i++){
                float t0=i*2f/segments-1,t1=(i+1f)*2/segments-1;
                for(int j=0;j<across;j++){
                    float k=j*2f/across-1,r=(j+1f)*2/across-1;
                    var a=Sail(t0,k);var b=Sail(t1,k);var c=Sail(t1,r);var d=Sail(t0,r);
                    Roof(a,b,c,d,j%2==0?0xf2efdf:0xeceadd,Paint);
                    Quad(a-U*.18f,d-U*.18f,c-U*.18f,b-U*.18f,0xd7c9b6,Paint);
                }
                var left=Sail(t0,-1);var right=Sail(t0,1);
                var endLeft=Sail(t1,-1);var endRight=Sail(t1,1);
                Rod(left,endLeft,small?.136f:.26f,Seam,5);Rod(right,endRight,small?.136f:.26f,Seam,5);
                if(near&&!small&&i%2==0)Rod(left,right,.098f,Light,4);
                if(!next)continue;
                var a1=left+E*half*2;var b1=endLeft+E*half*2;
                Roof(right,endRight,b1,a1,Insulated,Window,true);
                if(!near||small)continue;
                Rod(right,a1,.104f,Alloy,4);
                for(int j=1;j<5;j++){
                    float v=j*.2f;
                    Rod(Vector3.Lerp(right,a1,v),Vector3.Lerp(endRight,b1,v),.104f,Stripe,4);
                }
            }
        }
        const int Stripe=0x8799a0;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            Vector3 AtLane(float x,float z,float y=6.73f)=>Rotate(V(x,y,z),Axis);
            for(int side=-1;side<=1;side+=2){
                float z=side>0?42.38f:-149.39f,z1=side>0?80.12f:-181.35f,z2=side>0?267.02f:-331.67f;
                deck.Span(AtLane(63.84f-135.91f*.5f,z),AtLane(63.84f+135.91f*.5f,z),19.83f);
                for(int j=0;j<2;j++){
                    float x=j==0?27.41f:103.27f;
                    deck.Span(AtLane(x,z-.365f*side,6.78f),AtLane(x,z1+.365f*side,6.78f),9.37f);
                }
                deck.Span(AtLane(65.28f-42.12f,z1,6.74f),AtLane(65.28f+42.12f,z1,6.74f),8.97f);
                var a=AtLane(26.38f,z1,6.71f);var b=AtLane(24.31f,z2,.06f);var n=Rotate(E*4.43f,Axis);
                deck.Quad(a-n,a+n,b+n,b-n);
            }
            return deck.Graded(origin,RoadFloor.Levels.Second);
        }
        void Transit(){
            Body(Hub,10.52f,Deck,Smoke,true,3.89f);
            float angle=yaw;yaw=angle+Axis;
            // The public rail concourse has a long translucent central
            // roof and two narrower banks separated by maintenance alleys.
            Vault(P(-300.15f,-52.62f),P(-220.39f,-52.62f),15.32f,10.47f,3.31f,Sky,18);
            for(int s=-1;s<=1;s+=2){
                float z=-50.03f+s*17.66f;
                for(int i=0;i<2;i++){
                    float x=-275.91f+i*31.22f;
                    Vault(P(x-13.57f,z),P(x+13.57f,z),10.18f,10.47f,1.81f,Light,6);
                }
                for(int i=0;i<2;i++){
                    float x=-290.74f+i*60.82f;
                    if(near)Services(x,-50.03f+s*29.79f,5.24f,6.98f,10.43f,1.86f);
                }
            }
            for(int j=0;j<2;j++){
                float x=j==0?-313.4f:-210.02f;
                Box(23.92f,5.93f,5.74f,9.72f,Sea,Window,x,-52.72f);
                Box(24.91f,6.56f,9.64f,10.21f,Zinc,Metal,x,-52.72f);
                Rod(V(x,-1.56f,-52.72f),V(x,6.17f,-52.72f),.608f,Seam,8);
                for(int s=-1;s<=1;s+=2)
                    Truss(P(x-11.88f,-52.72f+s*3.07f),P(x+11.88f,-52.72f+s*3.07f),5.84f,9.63f,5,Light,.157f);
            }
            // The S-Bahn platform is below grade. Two descending stair
            // enclosures and ground-level balustrades frame the entrances.
            for(int i=0;i<2;i++){
                float z=-51.72f+(i==0?-12:12);
                Box(20.91f,6.58f,-.95f,.63f,Concrete,Stone,-202.11f,z);
                for(int j=0;j<7;j++)
                    Box(1.6f,5.09f,.53f,.73f+.18f*j,Seam,Stone,-197.73f-j*1.61f,z);
                for(int s=-1;s<=1;s+=2){
                    float t=z+s*3.11f;
                    Rod(V(-212.27f,.57f,t),V(-212.27f,5.57f,t),.16f,Light,6);
                    Rod(V(-192.1f,.57f,t),V(-192.1f,3.92f,t),.16f,Light,6);
                    Rod(V(-212.27f,5.48f,t),V(-192.1f,3.89f,t),.154f,Zinc,5);
                    Rails(P(-211.28f,t),P(-192.7f,t),.61f,Light);
                }
                Roof(V(-212.36f,5.46f,z-3.36f),V(-191.9f,3.88f,z-3.36f),
                     V(-191.9f,3.88f,z+3.36f),V(-212.36f,5.46f,z+3.36f),Sea,Window,true);
            }
            for(int s=-1;s<=1;s+=2){
                float z=s>0?42.38f:-149.39f;
                Box(136.03f,20.23f,5.37f,6.59f,Seam,Stone,63.84f,z);
                Box(135.91f,19.83f,6.51f,6.73f,Road,Stone,63.84f,z);
                Box(137.49f,20.97f,14.59f,15.56f,Shell,Rib,63.84f,z);
                Box(135.64f,20.43f,15.51f,15.79f,Zinc,Metal,63.84f,z);
                for(int i=0;i<=14;i++){
                    float x=-1.73f+i*9.32f;
                    for(int j=-1;j<=1;j+=2){
                        float pz=z+8.07f*j;
                        Rod(V(x,-1.74f,pz),V(x,5.89f,pz),.56f,Concrete,near?8:4);
                        Rod(V(x,6.55f,pz),V(x,14.91f,pz),.312f,Light,near?8:4);
                        if(near&&j==s)Drum(12,.62f,.62f,6.64f,11.46f,Alloy,Metal,x,pz);
                    }
                    if(near){
                        Rod(V(x-3.55f,14.44f,z-9.26f),V(x+3.56f,14.44f,z+9.26f),.109f,Seam,4);
                        Rod(V(x-3.55f,14.41f,z+9.26f),V(x+3.56f,14.41f,z-9.26f),.109f,Seam,4);
                        Edge(P(x,z+1.11f),P(x+2.42f,z+1.11f),6.77f,.16f,Shell,Paint);
                    }
                }
                // Side ramps follow the mapped two-part loop, keeping the
                // inner area under the bridge clear of an opaque plinth.
                float z1=s>0?80.12f:-181.35f;
                for(int k=0;k<2;k++){
                    float x=k==0?27.41f:103.27f;
                    Box(9.64f,Mathf.Abs(z1-z)+1.12f,5.68f,6.62f,Concrete,Stone,x,(z+z1)*.5f);
                    Box(9.37f,Mathf.Abs(z1-z)+.73f,6.59f,6.78f,Road,Stone,x,(z+z1)*.5f);
                    Rod(V(x,-1.45f,z1),V(x,6.08f,z1),.787f,Concrete,8);
                }
                Box(84.92f,9.26f,5.74f,6.54f,Seam,Stone,65.28f,z1);
                Box(84.24f,8.97f,6.48f,6.74f,Road,Stone,65.28f,z1);
                for(int k=0;k<3;k++)Rod(V(44.08f+k*20.96f,-1.43f,z1),V(44.08f+k*20.96f,6.01f,z1),.693f,Light,6);
                float z2=s>0?267.02f:-331.67f;
                var a=V(26.38f,6.71f,z1);var b=V(24.31f,.06f,z2);
                Roof(a-E*4.43f,a+E*4.43f,b+E*4.43f,b-E*4.43f,Road,Stone,true);
                for(int j=-1;j<=1;j+=2){
                    var offset=E*(j*4.51f);
                    Rod(a+offset-U*.31f,b+offset-U*.31f,.56f,Seam,5);
                    if(near){
                        Rod(a+offset+U*.41f,b+offset+U*.41f,.103f,Light,5);
                        int posts=Mathf.CeilToInt((b-a).magnitude/4.84f);
                        for(int k=0;k<=posts;k++){
                            var p=Vector3.Lerp(a,b,k/(float)posts)+offset;
                            Rod(p-U*.21f,p+U*.44f,.081f,Seam,4);
                        }
                    }
                }
                for(int j=1;j<=8;j++){
                    var p=Vector3.Lerp(a,b,j*.11f);
                    Rod(V(p.x,-1.27f,p.z),p,.661f,Seam,6);
                }
            }
            yaw=angle;
        }
        // The principal check-in hall and the two long fingers have
        // separate roofs. Keep the many original gate arms on their own
        // elevated lower contour to retain the open ramp underneath.
        void East(){
            Body(Two,11.84f,Deck,Deep,false,4.76f);
            Body(Satellite,10.36f,Deck,Ocean,false,4.65f);
            Body(Fhall,8.52f,Seam,Smoke,true,3.47f);
            Body(General,7.91f,Light,Ocean,true,3.21f);
            float angle=yaw;yaw=angle+Axis;
            LongHall(182.9f,-519.38f,416.56f,30.43f,11.78f,19.94f);
            LongHall(677.25f,-352.1f,254.36f,51.14f,10.29f,19.36f);
            // The visitor deck is set into the airport-facing connector.
            Box(31.1f,391.56f,11.72f,19.27f,Insulated,Wall,150.88f,-50.09f);
            Box(31.76f,391.85f,19.25f,20.62f,Light,Rib,150.88f,-50.09f);
            Box(15.57f,64.43f,20.55f,22.93f,Seam,Metal,154.82f,-53.71f);
            Box(15.01f,64.16f,22.93f,23,Slate,Stone,154.82f,-53.71f);
            for(int s=-1;s<=1;s+=2)Rails(P(154.82f+s*7.37f,-85.76f),P(154.82f+s*7.37f,-21.7f),23,Light);
            Box(139.53f,172.39f,11.69f,20.17f,Teal,Wall,65.48f,-52.36f);
            Box(140.91f,173.45f,20.14f,21.18f,Warm,Metal,65.48f,-52.36f);
            for(int i=0;i<8;i++){
                float z=-126.89f+21.16f*i;
                // Pinched triangular ends, sloping flanks and a narrow
                // ridge distinguish the eight east-west clerestories.
                var a=V(-3.91f,21.1f,z);var b=V(136,21.1f,z);
                var l=V(6.29f,25.02f,z);var r=V(125.8f,25.02f,z);
                for(int s=-1;s<=1;s+=2){
                    var lo=V(4.37f,21.13f,z+s*7.29f);var hi=V(127.62f,21.13f,z+s*7.29f);
                    Roof(lo,hi,r,l,s>0?Insulated:Sea,Window);
                    TriangleUp(a,lo,l,Seam);TriangleUp(b,r,hi,Seam);
                    Rod(a,lo,.338f,Light,6);Rod(b,hi,.338f,Light,6);
                    Rod(lo,hi,.319f,Zinc,5);
                    if(!near)continue;
                    for(int k=0;k<=27;k++){
                        float t=k/27f;
                        Rod(Vector3.Lerp(lo,hi,t),Vector3.Lerp(l,r,t),.118f,Zinc,4);
                    }
                    for(int j=1;j<=2;j++)Rod(Vector3.Lerp(lo,l,j/3f),Vector3.Lerp(hi,r,j/3f),.071f,Alloy,4);
                }
                Rod(l,r,.386f,Light,6);
                Rod(a,l,.242f,Seam,5);Rod(b,r,.242f,Seam,5);
                // Visible through the projecting western clerestory.
                Truss(P(-4.31f,z-8.81f),P(-4.31f,z+8.81f),17.56f,20.29f,6,Light,.186f);
                for(int k=-3;k<=3;k++)
                    Rod(V(-4.36f,11.82f,z+k*2.72f),V(-4.36f,20.25f,z+k*2.72f),.159f,Zinc,5);
            }
            // Existing apron control room sits above the satellite market.
            Box(34.94f,200.15f,10.21f,19.29f,Smoke,Wall,719.68f,-49.6f);
            Box(35.15f,200.62f,19.21f,19.85f,Olive,Metal,719.68f,-49.6f);
            Box(58.19f,97.46f,19.26f,21.7f,Light,Rib,709.73f,-48.4f);
            for(int i=0;i<6;i++)for(int j=0;j<9;j++){
                if((i==2||i==3)&&(j==3||j==4||j==5))continue;
                float x=686.1f+9.25f*i,z=-90.16f+10.34f*j;
                Box(3.41f,4.6f,21.64f,22.15f,Alloy,Metal,x,z);
                if(near)Box(3.19f,4.29f,22.08f,22.33f,Blue,Window,x,z);
            }
            // Main glazed roof of F, and the separate general aviation hall.
            for(int i=0;i<4;i++){
                float z=294.75f+i*39.17f;
                Box(38.91f,31.05f,8.44f,9.54f,Deck,Rib,123.64f,z);
                if(!near)continue;
                for(int k=0;k<6;k++)Box(37.87f,2.49f,9.47f,9.81f,Light,Metal,123.64f,z-12.63f+k*5.04f);
            }
            Box(34.27f,33.32f,7.87f,9.13f,Seam,Metal,926.03f,244.46f);
            Vault(P(912.57f,244.82f),P(939.98f,244.82f),13.35f,9.09f,1.62f,Sky,6);
            if(near){
                Services(947.95f,271.2f,6.3f,12.55f,7.88f,1.6f);
                Services(943.71f,290.9f,12.58f,4.1f,7.88f,1.31f);
                Sign(P(-4.42f,-50.44f),-N,13.19f,2.86f,"T2",Shell);
            }
            yaw=angle;
        }
        void TriangleUp(Vector3 a,Vector3 b,Vector3 c,int colour){
            if(Vector3.Cross(b-a,c-a).y>=0)m.Tri(World(a),World(b),World(c),colour,Metal);
            else m.Tri(World(a),World(c),World(b),colour,Metal);
        }
        void LongHall(float x,float z0,float z1,float w,float bottom,float y){
            float z=(z0+z1)*.5f,d=z1-z0;
            Box(w,d,bottom,y-.81f,Smoke,Wall,x,z);
            Box(w+.93f,d+.84f,y-.85f,y,Light,Rib,x,z);
            Box(w-1.11f,d-1.35f,y-.03f,y+.23f,Olive,Metal,x,z);
            Box(12.25f,d-15.45f,y+.18f,y+1.56f,Seam,Metal,x,z);
            Box(8.11f,d-21.49f,y+1.54f,y+1.79f,Light,Metal,x,z);
            for(int s=-1;s<=1;s+=2){
                float px=x+s*w*.5f;
                Box(1.71f,d-7.28f,y+.18f,y+.42f,Zinc,Metal,px-s*2.06f,z);
                if(!near)continue;
                for(int j=1;j<=2;j++){
                    float h=Mathf.Lerp(bottom,y,j/3f);
                    Box(.37f,d,h-.28f,h+.26f,Graphite,Metal,px,z);
                    Box(.97f,d,h+.24f,h+.37f,Light,Metal,px,z);
                }
                int count=Mathf.FloorToInt(d/5.11f);
                for(int j=0;j<count;j++){
                    float pos=z0+(j+.5f)*d/count;
                    Rod(V(px,bottom,pos),V(px,y-.52f,pos),.134f,Light,4);
                }
            }
            if(!near)return;
            int units=Mathf.FloorToInt(d/37.92f);
            for(int i=0;i<units;i++){
                float t=z0+(i+.5f)*d/units;
                if(w>42&&t> -93&&t< -3)continue;
                Services(x,t,7.24f,10.06f,y+1.74f,1.39f);
                Box(6.93f,17.58f,y+1.73f,y+2.01f,Insulated,Wall,x,t+14.01f);
            }
        }
        void West(){
            Body(One,10.83f,Deck,Ocean,false,4.42f);
            float angle=yaw;yaw=angle+Axis;
            LongHall(-402.09f,-548.91f,477.7f,40.34f,10.78f,14.18f);
            // Four angled arrivals entrances, each with an inset roof
            // opening and a separate canopy following the kerb line.
            for(int i=0;i<4;i++){
                float z=-368.78f+i*210.94f;
                var e=V(-350.83f,11.52f,z);
                var a=V(-380.71f,10.71f,z-50.11f);var b=V(-380.71f,10.71f,z+50.11f);
                var c=V(-351.21f,11.68f,z+23.17f);var d=V(-351.21f,11.68f,z-23.17f);
                var p=V(-368.57f,15.67f,z);
                TriangleUp(a,b,p,Seam);TriangleUp(b,c,p,Light);
                TriangleUp(c,d,p,Deck);TriangleUp(d,a,p,Light);
                Loft(Rect(6.17f,14.1f,13.72f,-368.11f,z),Rect(3.53f,11.56f,16.02f,-368.11f,z),Sea,Window);
                foreach(var v in new[]{a,b,c,d})Rod(p,v,.241f,Zinc,5);
                for(int k=0;k<3;k++){
                    var l=k==0?a:k==1?d:c;var r=k==0?d:k==1?c:b;
                    var start=P(l.x,l.z);var end=P(r.x,r.z);
                    Slab(start,end,7.55f,4.84f,5.62f,Seam,Metal);
                    Truss(start,end,4.47f,5.55f,6,Light,.142f,k<2);
                    for(int j=0;j<4;j++){
                        var t=Vector3.Lerp(start,end,(j+.5f)/4);
                        Rod(At(t,-1.12f),At(t,5.35f),.317f,Light,6);
                    }
                }
                if(near){
                    Box(2.27f,7.13f,6.19f,9.57f,Logo,Rib,e.x-1.09f,z);
                    Sign(P(e.x+.09f,z),N,6.57f,2.47f,"T1",Zinc);
                }
            }
            // New non-Schengen pier. A roof light sits in the neck, and
            // glass boarding galleries alternate along the projecting arm.
            Box(83.81f,140.61f,10.72f,17.87f,Teal,Wall,-488.72f,160.57f);
            Box(84.83f,141.63f,17.83f,18.48f,Light,Rib,-488.72f,160.57f);
            for(int s=-1;s<=1;s+=2){
                float z=160.03f+s*37.19f;
                Box(50.43f,57.73f,18.43f,20.26f,OldWhite,Metal,-478.08f,z);
                Box(47.07f,54.58f,20.19f,20.53f,Warm,Metal,-478.08f,z);
                if(near){
                    Services(-517.16f,z,13.04f,22.34f,18.43f,1.21f);
                    for(int k=-2;k<=2;k++)Box(39.41f,.16f,20.45f,20.71f,Light,Metal,-478.66f,z+10.03f*k);
                }
            }
            Loft(Ring(8,12.74f,18.39f,.392699f,.82f,-509.01f,159.72f),
                 Ring(8,10.23f,21.45f,.392699f,.82f,-509.01f,159.72f),Sea,Window);
            Box(248.96f,35.45f,10.78f,14.13f,Teal,Wall,-655.67f,159.66f);
            Box(249.31f,36.02f,14.11f,14.74f,Zinc,Metal,-655.67f,159.66f);
            Box(241.63f,31.64f,14.7f,15.02f,Concrete,Stone,-655.67f,159.66f);
            for(int s=-1;s<=1;s+=2){
                float z=159.66f+17.81f*s;
                Truss(P(-779.3f,z),P(-531.23f,z),10.82f,14.18f,29,Light,.152f);
                if(near)for(int i=0;i<13;i++)
                    Box(16.03f,.26f,14.96f,15.21f,OldWhite,Metal,-768.28f+i*18.75f,159.66f+s*13.54f);
                for(int i=0;i<3;i++){
                    float x=s>0?-736.48f+i*87.17f:-796.58f+i*87.12f;
                    float a=s>0?178.47f:141.34f,b=s>0?215.84f:109.39f;
                    if(i==0&&s<0)a=159.98f;
                    float mid=(a+b)*.5f,len=Mathf.Abs(a-b);
                    Box(13.42f,len,10.74f,14.96f,Teal,Wall,x,mid);
                    Box(13.94f,len+.58f,14.92f,15.33f,Shell,Metal,x,mid);
                    Box(9.4f,len-.62f,15.27f,15.59f,Graphite,Metal,x,mid);
                    for(int k=-1;k<=1;k+=2){
                        float px=x+6.74f*k;
                        Truss(P(px,a),P(px,b),5.21f,14.91f,6,Seam,.16f);
                        if(!near)continue;
                        var end=P(x+4.35f*k,b+s*12.62f);
                        Collar(P(x+3.6f*k,b-.36f*s),end+E*(k*3.16f));
                    }
                }
            }
            yaw=angle;
            if(!near)return;
            Collar(P(-384.68f,-626.49f),P(-389.87f,-649.00f)); // w482871323 stand 121
            Collar(P(-391.13f,-542.28f),P(-400.64f,-556.43f)); // w487768269 stand 119
            Collar(P(-397.08f,-525.89f),P(-411.34f,-506.38f)); // w487768271 stand 118
            Collar(P(-404.58f,-458.79f),P(-416.66f,-452.73f)); // w487768272 stand 117B
            Collar(P(-407.40f,-424.47f),P(-414.44f,-436.01f)); // w487768273 stand 117A
            Collar(P(-410.48f,-410.79f),P(-421.66f,-405.13f)); // w487768274 stand 116
            Collar(P(-415.98f,-363.09f),P(-427.10f,-357.26f)); // w487768275 stand 115A
            Collar(P(-439.26f,-123.06f),P(-448.56f,-136.99f)); // w487768283 stand 111A
            Collar(P(-440.08f,-154.49f),P(-449.04f,-153.80f)); // w487768284 stand 111B
            Collar(P(-434.58f,-202.09f),P(-445.77f,-195.28f)); // w487768285 stand 112
            Collar(P(-428.88f,-250.09f),P(-434.25f,-244.04f)); // w487768286 stand 113X
            Collar(P(-471.74f,36.87f),P(-468.05f,29.59f)); // w487768279 stand 108
            Collar(P(-455.79f,-5.23f),P(-462.15f,-15.88f)); // w487768280 stand 109A
            Collar(P(-453.18f,-39.59f),P(-464.28f,-32.48f)); // w487768281 stand 109B
            Collar(P(-445.28f,-106.59f),P(-458.97f,-86.68f)); // w487768282 stand 110
            Collar(P(208.84f,127.94f),P(221.63f,123.20f)); // w511525990 stand 210A
            Collar(P(213.54f,91.64f),P(224.37f,105.47f)); // w511525991 stand 210B
            Collar(P(214.64f,82.34f),P(230.07f,85.28f)); // w511525992 stand 211
            Collar(P(217.84f,52.14f),P(221.17f,54.08f)); // w511525993 stand 212A
            Collar(P(223.14f,9.74f),P(234.15f,8.13f)); // w511525995 stand 213A
            Collar(P(226.54f,-33.96f),P(233.60f,-39.20f)); // w511525997 stand 214
            Collar(P(246.52f,-109.80f),P(249.77f,-113.36f)); // w511525999 stand 215B
            Collar(P(241.64f,-150.66f),P(248.83f,-160.78f)); // w511526000 stand 216
            Collar(P(245.64f,-197.76f),P(256.64f,-197.83f)); // w511526001 stand 217A
            Collar(P(251.34f,-232.16f),P(260.13f,-216.98f)); // w511526002 stand 217B
            Collar(P(252.44f,-241.36f),P(263.04f,-238.30f)); // w511526003 stand 218
            Collar(P(254.74f,-271.16f),P(257.04f,-268.58f)); // w511526004 stand 219A
            Collar(P(259.74f,-313.66f),P(268.96f,-312.54f)); // w511526006 stand 220A
            Collar(P(266.54f,-355.26f),P(276.03f,-351.71f)); // w511526008 stand 221
            Collar(P(272.44f,-409.76f),P(270.41f,-396.68f)); // w511526010 stand 222B
            Collar(P(273.74f,-420.76f),P(284.21f,-426.75f)); // w511526011 stand 223A
            Collar(P(277.94f,-461.66f),P(281.32f,-442.52f)); // w511526012 stand 223B
            Collar(P(279.14f,-472.26f),P(284.89f,-476.88f)); // w511526013 stand 224A
            Collar(P(603.90f,124.62f),P(596.03f,137.81f)); // w509623361 stand 248B
            Collar(P(749.60f,95.82f),P(754.73f,108.38f)); // w509473621 stand 309
            Collar(P(754.70f,48.82f),P(759.92f,60.21f)); // w509473623 stand 310
            Collar(P(755.80f,12.92f),P(763.82f,17.07f)); // w509473625 stand 311
            Collar(P(766.00f,-46.38f),P(770.17f,-32.24f)); // w509473627 stand 312
            Collar(P(758.80f,-71.08f),P(767.36f,-72.92f)); // w509473628 stand 313
            Collar(P(763.30f,-176.78f),P(772.87f,-165.36f)); // w509473632 stand 317B
            Collar(P(749.28f,-101.63f),P(754.58f,-123.82f)); // w509473633 stand 317A
            Collar(P(755.40f,-164.18f),P(757.83f,-147.69f)); // w509473634 stand 317
            Collar(P(765.60f,-251.58f),P(769.61f,-232.78f)); // w509618265 stand 318
            Collar(P(646.10f,-246.58f),P(641.03f,-263.81f)); // w509623349 stand 256
            Collar(P(605.20f,113.02f),P(605.43f,97.12f)); // w509623363 stand 249A
            Collar(P(607.90f,62.02f),P(601.66f,78.81f)); // w509623364 stand 249B
            Collar(P(610.70f,46.32f),P(613.21f,28.94f)); // w509623366 stand 250
            Collar(P(618.10f,-9.68f),P(619.40f,-27.94f)); // w509623367 stand 251A
            Collar(P(622.60f,-58.98f),P(615.96f,-47.22f)); // w509623369 stand 251B
            Collar(P(630.40f,-110.68f),P(623.69f,-103.29f)); // w509623371 stand 252B
            Collar(P(621.69f,-73.33f),P(626.16f,-87.63f)); // w509623373 stand 252A
            Collar(P(642.20f,-193.18f),P(634.04f,-186.48f)); // w509623375 stand 254
            Collar(P(635.30f,-155.88f),P(628.26f,-144.67f)); // w509623377 stand 253
            Collar(P(644.90f,-236.08f),P(637.63f,-227.74f)); // w509623378 stand 255
            Collar(P(-499.88f,396.51f),P(-512.41f,400.13f)); // w487712458 stand 101
            Collar(P(-494.03f,364.21f),P(-503.76f,350.06f)); // w487712461 stand 102
            Collar(P(-488.78f,315.21f),P(-497.64f,296.28f)); // w487712463 stand 103
            Collar(P(-486.38f,253.43f),P(-492.79f,242.55f)); // w487712465 stand 104
            Collar(P(171.84f,460.54f),P(171.09f,484.69f)); // w511525974 stand 201A
            Collar(P(173.24f,448.54f),P(186.63f,446.31f)); // w511525975 stand 202A
            Collar(P(177.34f,414.24f),P(186.08f,431.93f)); // w511525976 stand 202B
            Collar(P(178.44f,405.04f),P(193.94f,407.13f)); // w511525977 stand 203
            Collar(P(180.54f,379.44f),P(186.45f,376.59f)); // w511525978 stand 204A
            Collar(P(186.44f,332.44f),P(200.67f,331.42f)); // w511525980 stand 205A
            Collar(P(190.54f,290.94f),P(207.51f,292.50f)); // w511525982 stand 206
            Collar(P(192.84f,266.54f),P(197.41f,268.16f)); // w511525984 stand 207A
            Collar(P(196.24f,235.64f),P(196.64f,248.11f)); // w511525985 stand 207B
            Collar(P(197.34f,226.14f),P(214.98f,216.64f)); // w511525986 stand 208
            Collar(P(202.74f,180.34f),P(212.59f,168.94f)); // w511525988 stand 209A
            Collar(P(207.74f,137.34f),P(207.95f,155.17f)); // w511525989 stand 209B
            Collar(P(580.90f,323.42f),P(580.81f,316.71f)); // w509623351 stand 244
            Collar(P(587.20f,263.72f),P(580.94f,270.78f)); // w509623352 stand 245
            Collar(P(592.00f,223.52f),P(585.69f,228.47f)); // w509623354 stand 246
            Collar(P(597.00f,178.82f),P(589.76f,187.94f)); // w509623356 stand 247
            Collar(P(702.90f,288.52f),P(704.35f,304.77f)); // w509473613 stand 301
            Collar(P(710.20f,280.42f),P(721.83f,288.00f)); // w509473614 stand 301B
            Collar(P(705.50f,267.42f),P(713.92f,244.77f)); // w509473615 stand 302A
            Collar(P(712.70f,201.72f),P(714.24f,218.31f)); // w509473616 stand 302
            Collar(P(719.60f,189.12f),P(731.24f,198.70f)); // w509473617 stand 302B
            Collar(P(745.20f,138.72f),P(749.98f,150.30f)); // w509473619 stand 308
            Collar(P(598.20f,168.52f),P(599.06f,153.78f)); // w509623358 stand 248A
        }
        void Collar(Vector3 a,Vector3 b){
            var axis=(b-a).normalized;var side=Left(axis);
            var p=Vector3.Lerp(a,b,.55f);
            Slab(a-axis*.83f,p+axis*.17f,3.42f,5.13f,8.65f,Light,Rib);
            Slab(p,b,3.14f,5.1f,8.33f,Slate,Rib);
            for(int s=-1;s<=1;s+=2){
                var l=a+side*(s*1.73f);var r=p+side*(s*1.73f);
                Skin(s>0?l:r,s>0?r:l,6.23f,8.04f,Teal,Window);
            }
            Drum(14,1.84f,1.84f,5.03f,8.62f,Charcoal,Metal,b.x,b.z);
            Drum(14,1.91f,1.91f,8.61f,8.87f,Zinc,Metal,b.x,b.z);
            var shoe=b-axis*1.28f;
            Rod(At(shoe,-.65f),At(shoe,5.32f),.453f,Alloy,6);
        }
        void Towers(){
            var pos=origin;float angle=yaw;
            origin=pos+Rotate(P(-262.68f,-168.05f),angle);yaw=angle+Axis;
            // The 8.4 m concrete stem carries three distinct glazed volumes.
            // Keep the major flared glazing at the measured 25.2 m diameter.
            int n=near?48:24;
            Drum(n,7.71f,6.03f,-3.47f,1.92f,Concrete,Stone);
            Drum(n,6.03f,4.2f,1.92f,5.31f,Light,Metal);
            Drum(n,4.2f,4.2f,5.31f,40.14f,OldWhite,Stone);
            Drum(n,4.2f,5.31f,40.14f,46.25f,OldWhite,Stone);
            Drum(n,5.31f,7.72f,46.25f,47.88f,Seam,Metal);
            for(int i=0;i<4;i++){
                float a=.221f+i*1.5707963f;
                Rod(Polar(4.16f,33.25f,a),Polar(4.22f,40.11f,a),.327f,Graphite,7);
                Rod(Polar(4.22f,40.11f,a),Polar(5.38f,46.24f,a),.336f,Graphite,7);
                if(!near)continue;
                for(int j=0;j<8;j++){
                    float h=33.44f+j*.92f;
                    Rod(Polar(4.46f,h,a-.079f),Polar(4.46f,h,a+.079f),.048f,Alloy,4);
                }
            }
            void Cab(float lo,float hi,float r,float upper,int levels){
                int sides=near?32:16;
                Drum(sides,r,upper,lo,hi,0x233949,Window);
                if(!near)return;
                for(int j=0;j<sides;j++){
                    float a=j*Mathf.PI*2/sides;
                    Rod(Polar(r+.03f,lo,a),Polar(upper+.03f,hi,a),.081f,j%2==0?Alloy:Charcoal,4);
                }
                for(int k=1;k<levels;k++){
                    float h=Mathf.Lerp(lo,hi,k/(float)levels);
                    float u=Mathf.Lerp(r,upper,k/(float)levels);
                    Loft(Ring(sides,u+.018f,h-.058f),Ring(sides,u+.057f,h+.052f),Alloy,Metal,false);
                }
            }
            Cab(47.87f,53.68f,7.74f,9.17f,4);
            Drum(32,9.17f,10.13f,53.68f,54.29f,Light,Metal);
            Cab(54.28f,64.88f,10.14f,12.6f,9);
            Drum(32,12.6f,10.96f,64.88f,65.72f,Alloy,Metal);
            Drum(24,10.96f,6.98f,65.72f,66.16f,Seam,Metal);
            Cab(66.16f,72.37f,6.42f,7.88f,3);
            Drum(32,7.88f,7.32f,72.37f,72.89f,Light,Metal);
            Drum(24,7.32f,6.06f,72.89f,73.15f,Graphite,Metal);
            Rod(V(0,73.06f,0),V(0,77.96f,0),.14f,Steel,6);
            Drum(8,.198f,.198f,77.79f,78,Russet,Metal);
            Rod(V(-2.91f,75.66f,0),V(2.91f,75.66f,0),.153f,Russet,6);
            if(near){
                for(int i=0;i<24;i++){
                    float a=i*Mathf.PI/12;
                    Rails(Polar(10.31f,0,a),Polar(10.31f,0,a+Mathf.PI/12),65.77f,Light,true);
                    if(i%4==0)Rod(Polar(5.85f,73.09f,a),Polar(5.85f,76.11f,a),.072f,Slate,5);
                }
                for(int i=0;i<2;i++){
                    float z=i==0?-.67f:.67f;
                    Rod(V(8.12f,47.62f,z),V(13.33f,64.87f,z),.115f,Alloy,5);
                }
                for(int i=0;i<20;i++){
                    float x=8.12f+5.21f*i/19f,y=47.62f+17.25f*i/19f;
                    Rod(V(x,y,-.67f),V(x,y,.67f),.087f,Light,4);
                }
                Box(2.46f,3.64f,63.72f,64.25f,Slate,Metal,13.13f,0);
            }
            origin=pos+Rotate(P(712.48f,30.45f),angle);
            // A separate square apron control cabin rises through the
            // satellite market. Its foot remains within the central hall.
            Loft(Rect(8.33f,8.56f,21.54f),Rect(8.07f,8.07f,28.84f),Light,Metal);
            Loft(Rect(8.07f,8.07f,28.84f),Rect(14.08f,14.04f,32.07f),Alloy,Metal);
            Loft(Rect(14.08f,14.04f,32.07f),Rect(16.82f,16.81f,41.18f),Teal,Wall);
            Loft(Rect(16.82f,16.81f,41.18f),Rect(18.53f,18.52f,45.34f),Deep,Window);
            Box(18.97f,18.93f,45.31f,46.09f,Shell,Metal);
            Drum(12,1.79f,1.64f,46.02f,47.32f,Alloy,Metal);
            if(near){
                var p=Rect(16.89f,16.86f,41.07f);var q=Rect(18.62f,18.56f,45.43f);
                for(int i=0;i<4;i++){
                    int j=(i+1)%4;
                    for(int k=0;k<6;k++)Rod(Vector3.Lerp(p[i],p[j],k/6f),Vector3.Lerp(q[i],q[j],k/6f),.098f,Seam,4);
                    Rod(p[i],p[j],.151f,Light,5);
                }
            }
            origin=pos;yaw=angle;
        }
        // r20577238. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan One=new Plan(301,305,309,new int[]{
            -79398, 7351, -79588, 8911, -75908, 9341, -76288, 13061, -74898, 13211, -74528, 9501, -67238, 10341, -67648,
            14081, -66298, 14211, -65878, 10501, -58538, 11351, -58978, 15091, -57638, 15221, -57228, 11501, -56908,
            11531, -56348, 11711, -54938, 12951, -55488, 17621, -47008, 18621, -46878, 17561, -44748, 17811, -45078,
            20961, -47628, 20681, -47608, 20531, -46788, 20631, -46738, 20181, -47578, 20091, -48128, 20611, -48258,
            21811, -47798, 21861, -47788, 21771, -45208, 22061, -45628, 25721, -48168, 25441, -48148, 25301, -47328,
            25391, -47278, 24941, -48118, 24851, -48668, 25371, -48798, 26571, -48338, 26621, -48328, 26531, -45748,
            26821, -46388, 32391, -48928, 32111, -48908, 31961, -48088, 32051, -48038, 31611, -48878, 31521, -49428,
            32041, -49558, 33241, -49098, 33291, -49088, 33201, -46518, 33481, -46928, 37151, -49318, 36881, -49308,
            36741, -48488, 36831, -48438, 36391, -49268, 36291, -49818, 36821, -49958, 38011, -49488, 38071, -49478,
            37971, -47058, 38241, -47188, 39381, -48988, 39201, -48978, 39061, -49918, 38961, -49988, 39651, -49048,
            39741, -49038, 39651, -47238, 39841, -47558, 42601, -46968, 42671, -46998, 42871, -50208, 42531, -50188,
            42281, -49448, 42371, -49388, 41861, -50018, 41801, -50678, 42311, -50738, 42911, -50228, 42971, -50218,
            42891, -47048, 43251, -47118, 43681, -46748, 44201, -45908, 44291, -45848, 43851, -46498, 43781, -46398,
            42741, -45848, 42791, -45808, 42401, -44968, 42471, -42798, 40791, -41308, 27231, -38108, 24611, -37588,
            19921, -40158, 16701, -38898, 6161, -35728, 3591, -35218, -1129, -37748, -4299, -36558, -14789, -33378,
            -17399, -33028, -20319, -32818, -22219, -35298, -25269, -34128, -35839, -31128, -38169, -30548, -43129,
            -32858, -46049, -31708, -55939, -33348, -56119, -33128, -58439, -34498, -58589, -34448, -58829, -33478,
            -58699, -33358, -59919, -32318, -59799, -31698, -60159, -31888, -60489, -32558, -60119, -33328, -60229,
            -32898, -64589, -35258, -64909, -35558, -62329, -38468, -62649, -38508, -62099, -35618, -61809, -35888,
            -58999, -35278, -58929, -35438, -57899, -38558, -58279, -38538, -58429, -37718, -58329, -37668, -58779,
            -38508, -58869, -39058, -58349, -39148, -57609, -38648, -57559, -38628, -57669, -36128, -57349, -36578,
            -53439, -39078, -53719, -39058, -53869, -38238, -53779, -38188, -54219, -39028, -54309, -39578, -53789,
            -39708, -52589, -39248, -52539, -39238, -52629, -36698, -52349, -37338, -46739, -39818, -47009, -39808,
            -47159, -38988, -47059, -38938, -47509, -39768, -47599, -40318, -47079, -40458, -45879, -39988, -45829,
            -39978, -45919, -37468, -45639, -37498, -45369, -39278, -45579, -39258, -45729, -39848, -45789, -39918,
            -45129, -39318, -45069, -39308, -45199, -37538, -44989, -37888, -41929, -40418, -42219, -40398, -42359,
            -39578, -42269, -39528, -42709, -40368, -42799, -40918, -42279, -41048, -41079, -40588, -41029, -40578,
            -41129, -38018, -40839, -38438, -37159, -40958, -37449, -40948, -37589, -40128, -37499, -40078, -37939,
            -40908, -38039, -41458, -37509, -41598, -36309, -41128, -36259, -41118, -36359, -38558, -36069, -38858,
            -33459, -41398, -33739, -41378, -33889, -40558, -33799, -40508, -34239, -41348, -34329, -41898, -33809,
            -42028, -32609, -41568, -32559, -41558, -32649, -38988, -32359, -39728, -25859, -42258, -26139, -42238,
            -26279, -41418, -26189, -41368, -26629, -42208, -26729, -42738, -26219, -42178, -31099, -49638, -31779,
            -49988, -29029, -43028, -28269, -43318, -25699, -42818, -25649, -42888, -25009, -42428, -24949, -42418,
            -25049, -39858, -24759, -40278, -21059, -42818, -21349, -42808, -21489, -41988, -21399, -41938, -21839,
            -42768, -21939, -43318, -21409, -43458, -20209, -42988, -20159, -42978, -20259, -40398, -19969, -40818,
            -16299, -43368, -16589, -43358, -16729, -42538, -16639, -42488, -17079, -43318, -17179, -43868, -16649,
            -44008, -15449, -43538, -15399, -43528, -15499, -40948, -15209, -41368, -11509, -43898, -11789, -43878,
            -11939, -43058, -11849, -43008, -12289, -43848, -12379, -44398, -11859, -44528, -10659, -44068, -10609,
            -44058, -10699, -41498, -10419, -42138, -4809, -44678, -5089, -44658, -5239, -43848, -5139, -43798, -5589,
            -44628, -5679, -45178, -5159, -45318, -3959, -44848, -3909, -44838, -3999, -42258, -3709, -42678, -39, -45218,
            -329, -45198, -469, -44378, -379, -44328, -819, -45168, -919, -45718, -389, -45848, 811, -45388, 861, -45378,
            761, -42808, 1051, -43188, 4461, -45318, 4211, -45278, 3911, -53758, 2911, -54168, 6451, -55748, 7701, -56058,
            7841, -56378, 7881, -62778, 7131, -62348, 3941, -63728, 3771, -64118, 6971, -71438, 6101, -71048, 2921,
            -72418, 2761, -72798, 5931, -78218, 5281, -78348, 6431, -80218, 6231, -79688, 1891, -81068, 1721, -81668,
            7071, -46398, 13441, -44258, 13681, -44628, 16801, -46758, 16551, -45968, 9741, -43828, 9991, -44148, 12721,
            -46288, 12471, -45438, 5261, -43308, 5511, -43708, 8981, -45848, 8731
        },new int[]{
            0, 1, 2, 5, 3, 4, 6, 7, 8, 10, 11, 12, 19, 17, 18, 17, 19, 304, 16, 301, 308, 284, 15, 16, 306, 312, 305, 307,
            308, 301, 20, 304, 19, 23, 24, 25, 23, 26, 27, 30, 28, 29, 34, 35, 36, 34, 37, 38, 41, 39, 40, 45, 46, 47, 45,
            48, 49, 52, 50, 51, 56, 57, 58, 56, 59, 60, 63, 61, 62, 66, 67, 68, 71, 69, 70, 72, 73, 74, 80, 78, 79, 77,
            80, 81, 84, 82, 83, 90, 86, 87, 90, 88, 89, 91, 92, 93, 72, 95, 65, 21, 98, 99, 268, 102, 103, 234, 105, 106,
            224, 107, 108, 174, 110, 111, 154, 113, 114, 114, 115, 116, 117, 118, 119, 122, 120, 121, 120, 122, 123, 127,
            125, 126, 127, 128, 129, 130, 131, 132, 135, 136, 137, 135, 138, 139, 142, 140, 141, 146, 147, 148, 146, 149,
            150, 153, 151, 152, 157, 158, 159, 157, 160, 161, 164, 162, 163, 167, 168, 169, 172, 170, 171, 176, 177, 178,
            176, 179, 180, 183, 181, 182, 187, 188, 189, 187, 190, 191, 194, 192, 193, 198, 199, 200, 198, 201, 202, 205,
            203, 204, 209, 210, 211, 209, 212, 213, 217, 215, 216, 213, 218, 219, 222, 220, 221, 226, 227, 228, 226, 229,
            230, 233, 231, 232, 237, 238, 239, 237, 240, 241, 244, 242, 243, 248, 249, 250, 248, 251, 252, 255, 253, 254,
            259, 260, 261, 259, 262, 263, 266, 264, 265, 270, 271, 272, 270, 273, 274, 277, 275, 276, 280, 281, 282, 287,
            288, 289, 291, 292, 293, 294, 295, 296, 297, 298, 299, 3, 5, 2, 6, 8, 9, 10, 12, 13, 17, 304, 16, 16, 304,
            301, 312, 306, 311, 307, 301, 302, 304, 20, 303, 26, 23, 25, 28, 30, 27, 37, 34, 36, 39, 41, 38, 48, 45, 47,
            50, 52, 49, 59, 56, 58, 61, 63, 60, 69, 66, 68, 78, 80, 77, 76, 82, 84, 88, 90, 87, 42, 96, 32, 98, 21, 97,
            268, 101, 102, 107, 224, 106, 174, 111, 112, 133, 116, 132, 120, 123, 119, 125, 127, 124, 127, 129, 130, 138,
            135, 137, 140, 142, 139, 149, 146, 148, 151, 153, 150, 160, 157, 159, 162, 164, 161, 167, 170, 172, 179, 176,
            178, 181, 183, 180, 190, 187, 189, 192, 194, 191, 201, 198, 200, 203, 205, 202, 212, 209, 211, 215, 217, 214,
            220, 222, 219, 229, 226, 228, 231, 233, 230, 240, 237, 239, 242, 244, 241, 251, 248, 250, 253, 255, 252, 262,
            259, 261, 264, 266, 263, 273, 270, 272, 275, 277, 274, 309, 282, 283, 287, 289, 290, 291, 293, 294, 297, 299,
            300, 294, 2, 5, 286, 10, 13, 286, 13, 14, 305, 16, 308, 99, 307, 302, 99, 20, 21, 22, 23, 27, 22, 30, 31, 33,
            34, 38, 33, 41, 42, 44, 45, 49, 44, 52, 53, 55, 56, 60, 55, 63, 64, 69, 71, 66, 76, 77, 81, 86, 90, 85, 43,
            96, 42, 278, 101, 268, 143, 114, 133, 116, 133, 114, 119, 123, 124, 124, 127, 130, 134, 135, 139, 134, 142,
            143, 145, 146, 150, 145, 153, 154, 156, 157, 161, 156, 164, 165, 170, 167, 169, 175, 176, 180, 175, 183, 184,
            186, 187, 191, 186, 194, 195, 197, 198, 202, 197, 205, 206, 208, 209, 213, 213, 214, 217, 208, 223, 207, 225,
            226, 230, 225, 233, 234, 236, 237, 241, 236, 244, 245, 247, 248, 252, 247, 255, 256, 258, 259, 263, 258, 266,
            267, 269, 270, 274, 269, 277, 278, 16, 283, 284, 5, 291, 294, 2, 294, 296, 0, 297, 300, 291, 5, 6, 287, 9, 10,
            283, 16, 305, 307, 99, 306, 20, 99, 303, 30, 22, 27, 41, 33, 38, 52, 44, 49, 63, 55, 60, 72, 66, 71, 82, 76,
            81, 85, 90, 91, 31, 97, 21, 184, 109, 110, 113, 154, 112, 132, 119, 124, 124, 130, 132, 142, 134, 139, 153,
            145, 150, 164, 156, 161, 166, 167, 172, 183, 175, 180, 194, 186, 191, 205, 197, 202, 218, 213, 217, 233, 225,
            230, 244, 236, 241, 255, 247, 252, 266, 258, 263, 277, 269, 274, 282, 309, 280, 291, 6, 290, 297, 0, 296, 290,
            6, 9, 283, 305, 312, 303, 99, 302, 21, 22, 31, 32, 33, 42, 43, 44, 53, 54, 55, 64, 66, 72, 65, 75, 76, 84, 93,
            74, 91, 206, 108, 109, 119, 132, 117, 133, 134, 143, 144, 145, 154, 155, 156, 165, 166, 172, 173, 174, 175,
            184, 185, 186, 195, 196, 197, 206, 208, 213, 219, 224, 225, 234, 235, 236, 245, 246, 247, 256, 257, 258, 267,
            268, 269, 278, 15, 284, 285, 290, 9, 287, 2, 296, 0, 283, 312, 309, 306, 100, 311, 96, 53, 95, 65, 95, 64, 94,
            72, 93, 93, 72, 74, 75, 84, 85, 116, 117, 132, 114, 143, 144, 112, 166, 173, 109, 184, 185, 108, 206, 207,
            222, 208, 219, 106, 224, 234, 256, 104, 246, 103, 256, 257, 100, 278, 279, 10, 286, 287, 53, 96, 43, 64, 95,
            54, 95, 72, 94, 91, 75, 85, 105, 234, 104, 114, 144, 154, 166, 112, 165, 109, 185, 195, 223, 108, 207, 223,
            208, 222, 103, 257, 267, 101, 278, 100, 15, 286, 14, 32, 96, 31, 54, 95, 53, 75, 91, 74, 245, 104, 235, 112,
            154, 155, 110, 174, 184, 108, 223, 224, 104, 256, 103, 286, 15, 285, 97, 31, 96, 306, 99, 100, 165, 112, 155,
            109, 196, 206, 268, 103, 267, 280, 309, 279, 311, 100, 310, 112, 173, 174, 246, 104, 245, 279, 309, 310, 109,
            195, 196, 100, 279, 310, 104, 234, 235
        });
        // r7290182. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Satellite=new Plan(298,302,306,new int[]{
            59230, 33522, 59300, 32942, 62240, 33282, 62300, 32762, 66920, 33302, 67570, 27672, 68960, 27832, 68950,
            27992, 69930, 28102, 69850, 28802, 70290, 28852, 70350, 28262, 70560, 28282, 70630, 27682, 70920, 27712,
            70880, 28022, 71020, 28042, 71150, 26912, 70540, 26832, 70550, 26742, 67710, 26412, 68570, 18952, 69950,
            19112, 69930, 19252, 70970, 19372, 70880, 20132, 71270, 20172, 71340, 19602, 71550, 19632, 71590, 19262,
            71800, 19282, 71850, 18892, 71960, 18912, 72040, 18242, 68760, 17862, 69150, 14472, 73630, 14982, 73740,
            14052, 73820, 14062, 73850, 13792, 74520, 13872, 74700, 12262, 73940, 12172, 73890, 12582, 73710, 12562,
            73570, 13742, 73410, 13722, 73320, 14532, 69200, 14062, 69260, 13532, 72490, 13902, 73140, 8242, 73660, 8302,
            73900, 6262, 74490, 6332, 74130, 9482, 74960, 9582, 75140, 8032, 74540, 7962, 74750, 6162, 73920, 6062, 74400,
            1892, 75200, 1982, 75050, 3262, 74910, 3252, 74740, 4802, 75470, 4882, 75550, 4192, 75680, 4202, 75780, 3362,
            75620, 3342, 75640, 3162, 75510, 3152, 75480, 3352, 75240, 3332, 75430, 1712, 74440, 1592, 74490, 1162, 75580,
            1292, 75720, 112, 76130, 162, 76260, -928, 76410, -908, 76450, -1298, 75420, -1418, 75250, 82, 75570, 122,
            75450, 1112, 74500, 1002, 74720, -938, 74240, -998, 74890, -6648, 71610, -7028, 71630, -7208, 75680, -6738,
            75660, -6528, 75800, -6508, 75730, -5948, 75610, -5968, 75540, -5398, 75830, -5368, 75800, -5148, 75930,
            -5128, 75890, -4788, 76380, -4728, 76370, -4668, 76600, -4638, 76730, -5758, 76090, -5838, 76190, -6688,
            75840, -6728, 75880, -7108, 71660, -7598, 71900, -9678, 73920, -9438, 73890, -9188, 75560, -8988, 75690,
            -10078, 73990, -10268, 73940, -9838, 71960, -10068, 72850, -17788, 74240, -17628, 74220, -17468, 75250,
            -17358, 75150, -16468, 75540, -16418, 75640, -17338, 75900, -17308, 75950, -17718, 76330, -17678, 76430,
            -18528, 73100, -18918, 74060, -27218, 76320, -26958, 76130, -25288, 76370, -25258, 76360, -25188, 76560,
            -25158, 76610, -25598, 77030, -25558, 77060, -25808, 76620, -25858, 76730, -26848, 76860, -26838, 76810,
            -26338, 77000, -26308, 77020, -26478, 77290, -26448, 77340, -26848, 77610, -26808, 77720, -27778, 72650,
            -28358, 72570, -27648, 68730, -28088, 68290, -24238, 64610, -24658, 64490, -23608, 65730, -23408, 65720,
            -23308, 65660, -23308, 65630, -23018, 66070, -22968, 66110, -23358, 65780, -23388, 65850, -23948, 68230,
            -23678, 67800, -19968, 65400, -20248, 65410, -20338, 64090, -20538, 63970, -19458, 64230, -19428, 64220,
            -19318, 64790, -19258, 64780, -19158, 64990, -19128, 65010, -19318, 65310, -19288, 65370, -19818, 67750,
            -19548, 67330, -15878, 63610, -16308, 63530, -15588, 64080, -15518, 64060, -15368, 64340, -15328, 64320,
            -15178, 64480, -15158, 64510, -15348, 64910, -15298, 64970, -15758, 67280, -15488, 66830, -11588, 63050,
            -12058, 63020, -11798, 62880, -11818, 62860, -11648, 63100, -11618, 63040, -11068, 64390, -10918, 64450,
            -11508, 66790, -11238, 66230, -6348, 63810, -6628, 63870, -7138, 61950, -7358, 61820, -6188, 61480, -6228,
            61470, -6088, 62270, -5998, 62260, -5898, 63740, -5738, 63790, -6208, 66180, -5928, 65560, -468, 63220, -738,
            63230, -798, 61810, -968, 61690, 62, 61840, 112, 63090, 252, 63150, -318, 65510, -48, 64810, 6012, 62350,
            5732, 62460, 4792, 61070, 4632, 61020, 5102, 60360, 5022, 60240, 6042, 60800, 6102, 60790, 6202, 62050, 6352,
            62050, 6412, 62370, 6442, 62400, 6182, 64760, 6452, 64150, 11722, 60520, 11302, 60390, 12462, 61550, 12602,
            61530, 12792, 62330, 12892, 62370, 12542, 61720, 12472, 61780, 11962, 64090, 12232, 63500, 17442, 61090,
            17162, 61110, 17002, 59820, 16852, 59700, 17882, 60840, 18072, 60800, 18442, 61300, 18492, 61350, 18112,
            61060, 18082, 61110, 17622, 63440, 17892, 62990, 21872, 59930, 21522, 59950, 21372, 59320, 21302, 59200,
            22352, 60460, 22522, 60440, 22742, 60900, 22792, 60920, 22612, 60600, 22572, 60660, 22052, 62930, 22312,
            62520, 25902, 60160, 25632, 60170, 25532, 58840, 25332, 58720, 26372, 59660, 26482, 59650, 26532, 59900,
            26562, 59880, 26732, 60400, 26792, 60420, 26582, 60060, 26542, 60110, 26062, 62470, 26332, 62020, 30252,
            59570, 29972, 59590, 29822, 58540, 29702, 58420, 30712, 58400, 30852, 59540, 30982, 59610, 30372, 61980,
            30642, 61730, 32792, 58090, 32342, 57980, 33382, 67720, 26912, 69200, 27052, 69160, 27452, 67680, 27312,
            68740, 18302, 70190, 18462, 70150, 18822, 68700, 18672, 72950, -18498, 74390, -18358, 74350, -17998, 72910,
            -18148
        },new int[]{
            295, 2, 3, 286, 4, 5, 5, 301, 298, 6, 301, 5, 6, 7, 8, 11, 9, 10, 11, 12, 13, 14, 15, 16, 299, 19, 20, 21,
            305, 302, 22, 305, 21, 22, 23, 24, 27, 25, 26, 27, 28, 29, 29, 30, 31, 31, 32, 33, 37, 38, 39, 43, 40, 41, 41,
            42, 43, 43, 44, 45, 37, 46, 47, 49, 50, 51, 51, 52, 53, 58, 56, 57, 67, 64, 65, 65, 66, 67, 67, 68, 69, 70,
            71, 72, 79, 80, 81, 81, 82, 83, 86, 84, 85, 88, 89, 90, 90, 91, 92, 94, 95, 96, 97, 98, 99, 100, 101, 102,
            102, 103, 104, 104, 105, 106, 102, 107, 108, 96, 109, 110, 94, 112, 93, 114, 115, 116, 119, 117, 118, 167,
            132, 166, 122, 309, 121, 122, 123, 124, 124, 125, 126, 127, 128, 129, 129, 130, 131, 139, 135, 136, 136, 137,
            138, 139, 140, 141, 147, 145, 146, 147, 148, 149, 149, 150, 151, 133, 152, 153, 153, 154, 155, 165, 157, 158,
            159, 160, 161, 159, 162, 163, 168, 169, 170, 170, 171, 172, 172, 173, 174, 174, 175, 176, 177, 178, 179, 182,
            183, 184, 184, 185, 186, 186, 187, 188, 189, 190, 191, 198, 194, 195, 195, 196, 197, 198, 199, 200, 204, 205,
            206, 207, 208, 209, 210, 211, 212, 216, 217, 218, 218, 219, 220, 220, 221, 222, 228, 226, 227, 231, 229, 230,
            231, 232, 233, 233, 234, 235, 246, 240, 241, 245, 242, 243, 243, 244, 245, 249, 250, 251, 258, 252, 253, 257,
            254, 255, 255, 256, 257, 261, 262, 263, 261, 264, 265, 269, 266, 267, 267, 268, 269, 273, 274, 275, 275, 276,
            277, 277, 278, 279, 283, 280, 281, 281, 282, 283, 287, 288, 289, 290, 291, 292, 1, 297, 0, 285, 20, 272, 301,
            6, 300, 9, 11, 8, 14, 16, 17, 305, 22, 304, 25, 27, 24, 24, 29, 31, 303, 33, 34, 40, 43, 39, 60, 51, 53, 56,
            58, 55, 74, 64, 67, 67, 69, 70, 70, 72, 73, 84, 81, 83, 81, 84, 86, 214, 92, 203, 97, 99, 100, 107, 102, 104,
            107, 104, 106, 119, 116, 117, 309, 122, 308, 124, 126, 127, 307, 129, 131, 139, 136, 138, 139, 141, 142, 145,
            147, 144, 144, 149, 151, 162, 159, 161, 179, 170, 172, 174, 176, 177, 189, 184, 186, 186, 188, 189, 198, 195,
            197, 198, 200, 201, 210, 206, 207, 207, 209, 210, 210, 212, 213, 222, 218, 220, 226, 228, 225, 229, 231, 228,
            233, 235, 236, 242, 245, 241, 258, 251, 252, 254, 257, 253, 264, 261, 263, 266, 269, 265, 284, 275, 277, 280,
            283, 279, 293, 289, 290, 290, 292, 293, 297, 1, 296, 300, 6, 8, 8, 11, 13, 13, 14, 17, 304, 22, 24, 29, 24,
            27, 45, 39, 43, 54, 55, 58, 67, 70, 73, 81, 86, 79, 108, 97, 100, 102, 108, 100, 116, 119, 114, 308, 122, 124,
            129, 124, 127, 135, 139, 142, 149, 144, 147, 159, 163, 164, 179, 172, 174, 174, 177, 179, 191, 184, 189, 194,
            198, 201, 206, 210, 204, 204, 210, 213, 218, 222, 216, 233, 228, 231, 225, 233, 236, 246, 241, 245, 258, 253,
            257, 270, 265, 269, 284, 277, 279, 279, 283, 284, 289, 293, 287, 295, 296, 1, 299, 300, 8, 18, 13, 17, 303,
            304, 24, 39, 45, 37, 54, 58, 59, 67, 73, 74, 87, 79, 86, 97, 108, 96, 113, 114, 119, 307, 308, 124, 135, 142,
            134, 143, 144, 151, 158, 159, 164, 170, 179, 168, 184, 191, 182, 194, 201, 193, 204, 213, 203, 223, 216, 222,
            228, 233, 225, 240, 246, 239, 251, 258, 249, 265, 270, 261, 275, 284, 273, 286, 287, 293, 2, 295, 1, 18, 8,
            13, 303, 24, 31, 46, 37, 45, 60, 54, 59, 64, 74, 63, 79, 87, 78, 109, 96, 108, 113, 119, 120, 129, 307, 124,
            134, 142, 143, 165, 158, 164, 167, 168, 179, 181, 182, 191, 193, 201, 202, 203, 213, 214, 216, 223, 215, 225,
            236, 224, 238, 239, 246, 248, 249, 258, 260, 261, 270, 285, 273, 284, 286, 293, 294, 294, 295, 3, 8, 18, 299,
            33, 303, 31, 37, 47, 36, 54, 60, 53, 62, 63, 74, 77, 78, 87, 94, 96, 110, 180, 306, 167, 132, 307, 131, 134,
            143, 151, 157, 165, 156, 167, 179, 180, 181, 191, 192, 60, 224, 51, 247, 49, 238, 48, 247, 35, 224, 236, 237,
            238, 246, 247, 248, 258, 259, 260, 270, 271, 273, 285, 272, 4, 286, 294, 4, 294, 3, 19, 299, 18, 302, 303, 34,
            35, 36, 47, 88, 223, 77, 62, 74, 75, 77, 87, 88, 111, 94, 110, 307, 132, 306, 133, 134, 151, 155, 156, 165,
            215, 92, 214, 224, 60, 223, 238, 49, 237, 248, 35, 247, 259, 21, 248, 21, 260, 20, 20, 271, 272, 286, 5, 285,
            299, 20, 298, 21, 302, 34, 35, 47, 48, 77, 223, 76, 76, 62, 75, 90, 223, 88, 112, 94, 111, 166, 133, 155, 152,
            133, 151, 155, 165, 166, 112, 203, 93, 237, 51, 224, 34, 248, 21, 298, 285, 5, 20, 285, 298, 51, 237, 49, 61,
            223, 60, 62, 76, 61, 223, 90, 215, 113, 202, 112, 133, 166, 132, 133, 153, 155, 76, 223, 61, 35, 248, 34, 271,
            20, 260, 193, 120, 192, 92, 215, 90, 132, 167, 306, 49, 247, 48, 260, 21, 259, 93, 203, 92, 306, 180, 309,
            203, 112, 202, 181, 121, 180, 309, 180, 121, 120, 202, 113, 192, 121, 181, 202, 120, 193, 121, 192, 120
        });
        // w158982502. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan General=new Plan(16,16,16,new int[]{
            89860, 37038, 89660, 38788, 87970, 38598, 87830, 39878, 92600, 40438, 92750, 39138, 91840, 39028, 92040,
            37348, 92990, 37458, 93140, 36138, 90880, 35878, 91040, 34528, 93320, 34788, 93480, 33408, 87700, 32738,
            87240, 36738
        },new int[]{
            1, 2, 3, 6, 4, 5, 7, 8, 9, 11, 12, 13, 10, 15, 0, 4, 1, 3, 7, 9, 10, 11, 13, 14, 4, 6, 1, 0, 7, 10, 15, 11,
            14, 7, 1, 6, 11, 15, 10, 1, 7, 0
        });
        // w360544293. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Two=new Plan(118,118,118,new int[]{
            13074, 4824, 11174, 21404, 12504, 21554, 13464, 13174, 15194, 13374, 11764, 43304, 14044, 43564, 13804, 45664,
            17184, 46054, 17324, 44854, 15264, 44614, 15654, 41184, 17734, 41424, 17844, 40504, 15764, 40264, 15954,
            38634, 17954, 38864, 18054, 37944, 16054, 37714, 16484, 34004, 18534, 34244, 18644, 33244, 16604, 33004,
            16984, 29774, 18944, 29994, 19054, 29094, 17064, 28864, 17234, 27384, 19184, 27604, 19284, 26654, 17334,
            26434, 17694, 23344, 19624, 23564, 19734, 22614, 17794, 22384, 18204, 18834, 20154, 19054, 20274, 18034,
            18314, 17814, 18834, 13534, 20774, 13734, 20884, 12794, 18874, 12564, 19334, 8944, 21354, 9164, 21464, 8234,
            19424, 8004, 19674, 5874, 21684, 6104, 21784, 5214, 19774, 4984, 20134, 1844, 22184, 2084, 22314, 974, 20224,
            734, 20584, -2426, 22524, -2206, 22654, -3396, 20764, -3616, 21094, -6546, 23084, -6316, 23194, -7236, 20914,
            -7506, 20974, -7986, 24384, -7596, 24774, -10966, 21264, -11376, 21564, -14056, 24014, -13776, 24164, -15066,
            21734, -15336, 22144, -18936, 24444, -18676, 24564, -19776, 22254, -20036, 22654, -23496, 25134, -23216,
            25244, -24136, 22664, -24426, 22904, -26536, 25374, -26246, 25474, -27116, 23034, -27396, 23404, -30626,
            25854, -30336, 25974, -31366, 23454, -31656, 23794, -34606, 23834, -34956, 26554, -34646, 26654, -35526,
            23964, -35836, 24114, -37176, 26724, -36876, 26834, -37836, 24204, -38136, 24564, -41286, 27244, -40976,
            27374, -42076, 24764, -42376, 25224, -46466, 27794, -46166, 27914, -47226, 25384, -47516, 25824, -51326,
            27914, -51086, 28034, -52056, 24994, -52406, 24684, -49746, 22494, -49996, 19054, -20406, 17104, -20636,
            18054, -28846, 16854, -28976, 15854, -20796, 14964, -12246, 1124, -13846, -786, 3344
        },new int[]{
            3, 1, 2, 11, 5, 6, 10, 8, 9, 14, 12, 13, 15, 16, 17, 19, 20, 21, 23, 24, 25, 27, 28, 29, 31, 32, 33, 38, 36,
            37, 39, 40, 41, 43, 44, 45, 47, 48, 49, 51, 52, 53, 58, 56, 57, 59, 60, 61, 63, 64, 65, 70, 68, 69, 71, 72,
            73, 75, 76, 77, 82, 80, 81, 83, 84, 85, 110, 87, 88, 91, 89, 90, 92, 93, 94, 99, 97, 98, 103, 101, 102, 104,
            105, 106, 88, 109, 110, 111, 112, 113, 111, 114, 115, 115, 116, 117, 1, 3, 0, 8, 10, 7, 12, 14, 11, 15, 17,
            18, 19, 21, 22, 23, 25, 26, 27, 29, 30, 31, 33, 34, 36, 38, 35, 39, 41, 42, 43, 45, 46, 47, 49, 50, 51, 53,
            54, 56, 58, 55, 59, 61, 62, 63, 65, 66, 68, 70, 67, 71, 73, 74, 75, 77, 78, 80, 82, 79, 83, 85, 86, 89, 91,
            88, 92, 94, 95, 97, 99, 96, 101, 103, 100, 104, 106, 107, 114, 111, 113, 115, 117, 0, 0, 3, 4, 6, 7, 10, 5,
            15, 18, 5, 26, 4, 4, 27, 30, 4, 31, 34, 4, 35, 38, 4, 39, 42, 0, 43, 46, 0, 47, 50, 0, 51, 54, 115, 59, 62,
            67, 115, 66, 110, 70, 71, 110, 75, 78, 110, 83, 86, 109, 91, 92, 103, 109, 100, 108, 103, 104, 104, 107, 108,
            70, 115, 67, 43, 0, 4, 11, 6, 10, 19, 5, 18, 26, 5, 23, 39, 4, 38, 55, 0, 54, 59, 115, 58, 110, 71, 74, 83,
            110, 82, 109, 92, 95, 109, 103, 108, 99, 109, 96, 55, 115, 0, 14, 5, 11, 23, 5, 22, 35, 4, 34, 51, 0, 50, 115,
            55, 58, 75, 110, 74, 82, 110, 79, 109, 95, 96, 100, 109, 99, 15, 5, 14, 22, 5, 19, 43, 4, 42, 0, 46, 47, 111,
            70, 110, 91, 109, 88, 27, 4, 26, 31, 4, 30, 87, 110, 86, 63, 115, 62, 79, 110, 78, 66, 115, 63, 115, 70, 111
        });
        // w4446890. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Hub=new Plan(24,24,24,new int[]{
            -29264, -8352, -29464, -6612, -28924, -5792, -29044, -4702, -22324, -3972, -22224, -4962, -21554, -5692,
            -21404, -6902, -20364, -6782, -20294, -7392, -19104, -7252, -19054, -7692, -20244, -7832, -20174, -8372,
            -21224, -8492, -21134, -9232, -21684, -9892, -21554, -11102, -28274, -11832, -28414, -10542, -29054, -10152,
            -29194, -8952, -30464, -9102, -30534, -8502
        },new int[]{
            0, 1, 2, 5, 3, 4, 5, 6, 7, 7, 8, 9, 9, 10, 11, 12, 13, 14, 14, 15, 16, 16, 17, 18, 19, 20, 21, 21, 22, 23, 3,
            5, 2, 9, 11, 12, 19, 16, 18, 21, 23, 0, 7, 2, 5, 14, 9, 12, 16, 7, 14, 19, 21, 0, 2, 7, 0, 9, 14, 7, 16, 0, 7,
            0, 16, 19
        });
        // w4447199. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Fhall=new Plan(42,42,42,new int[]{
            6270, 44471, 6220, 45631, 6420, 46171, 6670, 46581, 7130, 46961, 7670, 47221, 8360, 47371, 9590, 47501, 9690,
            46661, 8480, 46541, 7850, 46371, 7440, 46051, 7200, 45631, 7100, 45111, 7170, 44641, 8240, 44741, 8320, 44231,
            9420, 44311, 9800, 43931, 10560, 43971, 12190, 30231, 11450, 30141, 10950, 29611, 10400, 29531, 10470, 28911,
            9050, 28751, 9230, 27861, 9450, 27541, 10090, 27151, 10420, 27121, 11870, 27291, 11960, 26551, 10560, 26401,
            10010, 26421, 9580, 26571, 9210, 26791, 8720, 27311, 8550, 27641, 8330, 28671, 6350, 28451, 4830, 40911, 4470,
            44291
        },new int[]{
            3, 11, 2, 11, 3, 4, 7, 9, 6, 9, 7, 8, 14, 15, 16, 16, 17, 18, 21, 19, 20, 21, 22, 23, 23, 24, 25, 32, 30, 31,
            28, 33, 34, 28, 34, 35, 26, 36, 37, 38, 39, 40, 40, 41, 0, 12, 2, 11, 6, 9, 5, 40, 19, 21, 18, 40, 16, 30, 32,
            29, 29, 33, 28, 26, 37, 38, 14, 0, 13, 10, 5, 9, 19, 40, 18, 33, 29, 32, 16, 0, 14, 5, 10, 4, 40, 21, 23, 27,
            28, 35, 4, 10, 11, 38, 23, 25, 36, 27, 35, 2, 12, 1, 26, 38, 25, 27, 36, 26, 13, 1, 12, 23, 38, 40, 1, 13, 0,
            0, 16, 40
        });
        // w4447181. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan MainShaft=new Plan(19,19,19,new int[]{
            -27235, -17065, -27265, -16740, -27190, -16420, -27015, -16140, -26760, -15935, -26450, -15820, -26120,
            -15815, -25805, -15920, -25545, -16115, -25360, -16390, -25275, -16705, -25295, -17035, -25420, -17340,
            -25640, -17585, -25930, -17745, -26250, -17805, -26580, -17755, -26870, -17605, -27095, -17365
        },new int[]{
            18, 1, 2, 2, 3, 4, 4, 5, 6, 9, 7, 8, 7, 9, 10, 13, 11, 12, 11, 13, 14, 14, 15, 16, 16, 17, 18, 1, 18, 0, 7, 4,
            6, 18, 10, 14, 11, 14, 10, 14, 16, 18, 7, 2, 4, 2, 10, 18, 10, 2, 7
        });
        // w212870801. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ApronShaft=new Plan(4,4,4,new int[]{
            70475, 2085, 70310, 3845, 72020, 4005, 72185, 2245
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w4447196. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Hotel=new Plan(29,29,29,new int[]{
            -4060, 13770, -4620, 18445, -2435, 18695, -1490, 11055, -510, 10640, -1210, 8750, -1055, 7410, -3130, 7160,
            -3050, 6395, -7310, 6655, -9550, 6380, -9745, 8095, -9965, 8080, -10180, 8105, -10400, 8180, -10585, 8300,
            -10845, 8585, -10920, 8790, -10955, 9030, -10965, 9265, -10925, 9490, -10860, 9680, -10620, 10020, -10475,
            10135, -10260, 10235, -10010, 10285, -10920, 17770, -8725, 18035, -8190, 13985
        },new int[]{
            0, 1, 2, 3, 4, 5, 5, 6, 7, 7, 8, 9, 9, 10, 11, 18, 13, 15, 13, 14, 15, 15, 16, 17, 20, 18, 19, 25, 22, 24, 24,
            22, 23, 11, 20, 25, 28, 26, 27, 0, 2, 3, 3, 5, 7, 25, 9, 11, 13, 18, 12, 18, 15, 17, 22, 25, 21, 26, 28, 25,
            7, 0, 3, 0, 7, 9, 18, 11, 12, 21, 25, 20, 0, 25, 28, 20, 11, 18, 0, 9, 25
        });
        // w621091295. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan HotelExtension=new Plan(4,4,4,new int[]{
            -4620, 18445, -4060, 13770, -8190, 13985, -8810, 18740
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w622338720. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ForumRoof=new Plan(13,13,13,new int[]{
            -4500, -1220, -2735, -5330, -3505, -10015, -3240, -12135, -4415, -12290, -18270, -13865, -18475, -11600,
            -19005, -10545, -20370, -7360, -19760, -3795, -19505, -2790, -19745, -560, -4825, 1210
        },new int[]{
            0, 1, 2, 2, 3, 4, 4, 5, 6, 9, 7, 8, 0, 9, 10, 10, 11, 12, 7, 0, 2, 2, 4, 6, 9, 0, 7, 0, 10, 12, 7, 2, 6
        });
        // w360500666. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan NorthRoof=new Plan(4,4,4,new int[]{
            12715, 4800, -780, 3350, -995, 5120, 12525, 6565
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w360500667. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SouthRoof=new Plan(5,5,5,new int[]{
            14925, -14335, 4165, -15680, 1355, -15995, 1125, -13850, 14665, -12285
        },new int[]{
            3, 1, 2, 1, 3, 4, 1, 4, 0
        });
        static readonly Plan[] Footprints={
            One, Satellite, General, Two, Hub, Fhall, MainShaft, ApronShaft, Hotel, HotelExtension, ForumRoof, NorthRoof,
            SouthRoof
        };
    }
}
