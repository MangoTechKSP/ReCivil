using UnityEngine;

namespace ReCivil {
    // Rome Fiumicino. Passenger terminals, flight control and rail interchange.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalLIRF : Form {
        public const double Lat=41.7950000,Lon=12.2470000;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalLIRF(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var airport=new TerminalLIRF(target,origin,radians,detail);
            airport.Centre();
            airport.Transit();
            airport.East();
            airport.West();
            airport.Towers();
        }
        public static bool Covers(float east,float north){
            if(east< -531||east>1070||north< -540||north>516)return false;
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
        const float Front=.626f,EastFront=-.55f,Fingers=-.437f;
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
        // The long public front and the pier axes do not share a bearing.
        // Gerber beam centres follow the published 5 x 37.5 m structural grid.
        void Centre(){
            Body(Three,13.66f,OldWhite,Ocean);
            Upper(WestArc,13.51f,19.14f,Sea,Warm,1);
            Body(OceanHall,14.36f,Seam,Teal);
            Body(Joint,10.21f,Seam,Blue,false);
            Body(Strip,9.96f,Concrete,Slate);
            Body(Shop,11.21f,Light,Alloy);
            Body(WestShop,9.53f,OldWhite,Slate);
            float before=yaw;yaw+=Front;
            GerberHall();Piazza();
            // The western roundhouse is the transfer to the separate E satellite.
            Lantern(104,-60,25.29f,13.51f,17.41f);
            for(int s=-1;s<=1;s+=2)Vault(P(82.7f,-60+8.3f*s),P(125.3f,-60+8.3f*s),7.42f,17.41f,1.92f,Sky,7);
            for(int i=0;i<4;i++){
                float x=342+i*21.6f,z=-154.22f+Mathf.Min(i,2)*5.18f;
                Box(15,18,19.1f,19.4f,Charcoal,Metal,x,z);
                Loft(Rect(13.94f,16.87f,19.36f,x,z),Rect(7,9.46f,22.14f,x,z),Sky,Wall);
                if(near)for(int s=-1;s<=1;s+=2)for(int a=-1;a<=1;a+=2)
                    Rod(V(x+a*7,19.36f,z+s*8.43f),V(x+a*3.5f,22.18f,z+s*4.73f),.13f,Light,4);
            }
            yaw=before;
        }
        void Lantern(float x,float z,float r,float y,float high){
            int n=near?48:24;
            Drum(n,r,r,y-.21f,high-.55f,Ocean,Wall,x,z);
            Drum(n,r+.31f,r+.86f,high-.58f,high,Porcelain,Metal,x,z);
            Drum(n,r-1.38f,r-1.27f,high-.05f,high+.04f,Alloy,Metal,x,z);
            if(near)for(int i=0;i<n;i++){
                var p=Polar(r+.06f,0,i*2*Mathf.PI/n)+P(x,z);
                Rod(At(p,y),At(p,high-.51f),.17f,OldWhite,5);
            }
        }
        void GerberHall(){
            // A profiled steel V with a narrow strip light on every crest.
            // The fascia is open in front of the curtain wall.
            const float rear=-92.8f,front=-202.72f;
            for(int s=-1;s<=1;s+=2){
                float x=s>0?318.35f:119.5f,z=s>0?-96:-190.8f;
                Frieze(P(x,z),P(x,s>0?-190.8f:-96),13.62f,17.92f,Ocean);
            }
            Frieze(P(318.35f,-190.8f),P(119.5f,-190.8f),13.63f,17.92f,Blue);
            Frieze(P(119.5f,-96),P(318.35f,-96),13.62f,17.92f,Ocean);
            float Ridge(float z)=>18.96f+1.98f*Mathf.Sin((z-front)*Mathf.PI/109.92f);
            float[] dx={0,2.82f,3.41f,6.23f,7.10f},dy={0,-1.86f,-1.86f,0,0};
            for(int i=0;i<28;i++){
                float x=119.52f+7.1f*i;
                int count=near?8:4;
                for(int k=0;k<count;k++){
                    float z=Mathf.Lerp(front,rear,k/(float)count),end=Mathf.Lerp(front,rear,(k+1f)/count);
                    for(int j=0;j<4;j++){
                        float a=x+dx[j],b=x+dx[j+1],u=dy[j],v=dy[j+1];
                        int c=j==3?Ice:j==1?Warm:i%4==1?Porcelain:Studio;
                        Roof(V(a,Ridge(z)+u,z),V(b,Ridge(z)+v,z),V(b,Ridge(end)+v,end),V(a,Ridge(end)+u,end),c,j==3?Wall:Rib,near||k==0||k==count-1);
                    }
                    if(near&&i%2==0)Rod(V(x,Ridge(z)+.052f,z),V(x,Ridge(end)+.052f,end),.118f,Seam,4);
                }
                if(!near)continue;
                Rod(V(x,18.93f,front),V(x+3.12f,17.07f,front),.136f,Shell,5);
                Rod(V(x+3.12f,17.07f,front),V(x+6.2f,18.93f,front),.136f,Shell,5);
            }
            for(int i=0;i<=5;i++){
                float x=125.24f+37.5f*i;
                Loft(Rect(1.86f,1.3f,5.7f,x,-191.44f),Rect(3.96f,2.37f,15.08f,x,-191.44f),Warm,Stone);
                Box(4.45f,2.53f,14.98f,17.74f,Light,Stone,x,-191.44f);
                if(i<5){
                    Box(37.52f,1.86f,16.31f,17.69f,OldWhite,Stone,x+18.75f,-191.44f);
                    for(int a=-1;a<=1;a+=2){
                        float ax=x+(a>0?37.5f:0);
                        Loft(Rect(2.23f,2,14.82f,ax,-191.43f),Rect(11.91f,2,16.34f,ax-4.87f*a,-191.43f),Warm,Stone);
                    }
                }
            }
            Pavement(120,317.37f,-207.11f,-206.27f,-190.68f);
            for(int x=128;x<314;x+=12)Rod(V(x,-1.16f,-197.23f),V(x,7.32f,-197.23f),.5f,Light,near?8:5);
            if(near){
                for(int i=0;i<5;i++){
                    float x=143.99f+i*37.5f;
                    Box(10.22f,2.94f,7.56f,10.21f,Ocean,Window,x,-191.85f);
                    Box(10.86f,4.34f,10.18f,10.51f,Shell,Metal,x,-192.43f);
                }
                Box(13.61f,.82f,9.76f,15.01f,Navy,Paint,219,-191.15f);
                Sign(P(219,-191.69f),E,10.53f,3.74f,"T3",Porcelain);
            }
        }
        void Pavement(float x,float end,float z,float zEnd,float rear){
            var a=P(x,z);var b=P(end,zEnd);var c=P(end,rear);var d=P(x,rear);
            Roof(At(a,7.68f),At(b,7.68f),At(c,7.68f),At(d,7.68f),Concrete,Stone);
            Quad(At(a,6.95f),At(b,6.95f),At(c,6.95f),At(d,6.95f),Warm,Stone);
            Skin(b,a,6.95f,7.68f,Light,Stone);Skin(a,d,6.95f,7.68f,Light,Stone);
            Skin(c,b,6.95f,7.68f,Light,Stone);Skin(d,c,6.95f,7.68f,Light,Stone);
            if(!near)return;
            Rails(a+N*.76f,d,7.68f);Rails(b+N*.76f,c,7.68f);
            Edge(a+N*.43f,b+N*.43f,7.72f,.22f,GoldLine,Paint);
            for(int i=0;i<12;i++){
                var p=Vector3.Lerp(a,b,(i+.5f)/12)+N*.84f;
                Rod(At(p,7.65f),At(p,8.44f),.127f,Seam,6);
            }
        }
        void Piazza(){
            // The airside addition is a separate, low saddle with an irregular
            // longitudinal glass river. Each half has its own curved lip.
            int bays=near?72:28;
            Vector3 Corner(int i,int j){
                float t=i/(float)bays,w=Mathf.PI*t,x=151.4f+225.7f*t;
                float q=Mathf.Sin(t*21.6f),r=Mathf.Sin(t*33.62f+.6f),h=1.28f*Mathf.Sin(w);
                if(j==0)return V(x,15.49f,-69.4f);
                if(j==1)return V(x,17.21f+h,-57.8f);
                if(j==2)return V(x,19.38f+h-.76f*q,-47.21f+3.74f*q);
                if(j==3)return V(x,20.38f+h,-38.11f+1.37f*q);
                if(j==4)return V(x,19.31f+h+.74f*r,-29.11f+4.07f*r);
                if(j==5)return V(x,17.46f+h,-19.34f);
                return V(x,15.2f,-10.7f-6.41f*Mathf.Pow(Mathf.Abs(2*t-1),10));
            }
            for(int i=0;i<bays;i++){
                for(int j=0;j<6;j++){
                    var a=Corner(i,j);var b=Corner(i+1,j);var c=Corner(i+1,j+1);var d=Corner(i,j+1);
                    bool clear=j==2||j==3;
                    Roof(a,b,c,d,clear?Sky:Shell,clear?Wall:Rib,true);
                    if(j==2||j==4)Rod(a,b,.26f,OldWhite,5);
                    if(near&&i%2==0&&clear)Rod(a,d,.103f,Seam,4);
                    if(i==0)Quad(At(d,14.32f-d.y),d,a,At(a,14.32f-a.y),Ocean,Wall);
                    if(i==bays-1)Quad(At(c,14.32f-c.y),c,b,At(b,14.32f-b.y),Ocean,Wall);
                }
                for(int j=0;j<=6;j+=6){
                    var a=Corner(i,j);var b=Corner(i+1,j);
                    var c=At(a,14.31f-a.y);var d=At(b,14.31f-b.y);
                    if(j==0)Quad(a,b,d,c,Ocean,Wall);else Quad(b,a,c,d,Ocean,Wall);
                }
            }
            if(!near)return;
            for(int i=0;i<25;i++){
                float x=159.43f+i*7.16f;
                Box(3.45f,8.87f,15.04f,17.03f,i%4==0?Slate:Alloy,Rib,x,-64.07f);
                Drum(10,.92f,.85f,17.02f,17.26f,Charcoal,Metal,x,-63.23f);
            }
        }
        // The three round junctions connect T1 and T3 to four garages and
        // the terminal station. Their high-level walkways clear the drop-off.
        void Transit(){
            Garage(ParkA,5,16.12f);Garage(ParkB,5,16.29f);
            Garage(ParkC,4,13.38f);Garage(ParkD,4,13.46f);
            Garage(InnerPark,4,13.06f);
            Body(EastHotel,11.28f,OldWhite,Ocean);
            Upper(Skywalk,9.62f,14.71f,Teal,Porcelain,1);
            GalleryLink(Walk78,0);GalleryLink(Walk80,1);GalleryLink(Walk81,2);
            GalleryLink(Walk82,3);GalleryLink(Walk83,4);GalleryLink(Walk84,5);
            Hub(457.08f,-1.32f);Hub(529.19f,-5.05f);Hub(491.26f,-52.17f);
            Guideway(WestTrack,false);Guideway(EastTrack,false);Guideway(Access,true);
            ClipView(Station,7.98f,9.38f,Concrete,Stone);
            Soffit(Station,7.98f,Pitch);Cover(Station,9.38f,Slate);
            var a=yaw;yaw+=.625f;
            foreach(float z in new float[]{-646,-593,-563,-538,-510,-457,-428,-396,-362}){
                float x=z< -548?368.42f+(z+548)*.077f:368.31f;
                Rod(V(x,-1.83f,z),V(x,9.68f,z),.66f,Warm,near?8:5);
                for(int s=-1;s<=1;s+=2)Rod(V(x,7.18f,z),V(x+3.55f*s,9.73f,z),.31f,Light,5);
            }
            Lantern(227.15f,-269.96f,10.87f,9.09f,16.41f);
            Drum(near?24:12,3.82f,3.53f,-1.72f,9.22f,Warm,Stone,227.15f,-269.96f);
            Drum(near?24:12,5.93f,4.27f,16.39f,17.86f,Ice,Wall,227.15f,-269.96f);
            if(near){
                Truss(P(236.9f,-272.88f),P(360.83f,-272.88f),13.97f,17.61f,18,Shell,.141f);
                for(int j=0;j<4;j++){
                    float x=261+j*27.4f;
                    Rod(V(x,-1.95f,-269.16f),V(x,13.76f,-269.16f),.55f,Concrete,7);
                }
            }
            TrainShed();
            if(near){
                ParkingRoof(281.24f,-341.43f,13.46f);
                ParkingRoof(336.81f,-407.37f,13.38f);
                ParkingRoof(397.35f,-407.67f,16.29f);
                ParkingRoof(411.26f,-549.81f,16.12f);
            }
            yaw=a;
        }
        void ParkingRoof(float x,float z,float y){
            for(int j=-1;j<=1;j+=2){
                for(int k=-1;k<=1;k+=2){
                    float sx=x+j*(k<0?5.13f:15.25f);
                    for(int i=0;i<=36;i++){
                        if(i>14&&i<22)continue;
                        float t=z+(i-18)*2.71f;
                        Edge(P(sx-2.13f,t),P(sx+2.13f,t),y+.047f,.123f,OldWhite,Paint);
                    }
                }
                float px=x+j*9.9f;
                Edge(P(px,z-53),P(px,z+53),y+.038f,.18f,GoldLine,Paint);
                Box(5.04f,10.39f,y-.14f,y+2.17f,Warm,Stone,px,z);
                Box(5.51f,10.81f,y+2.14f,y+2.53f,Seam,Rib,px,z);
                Services(px,z+1.65f,3.62f,3.18f,y+2.49f,.83f);
                for(int k=-1;k<=1;k+=2){
                    var p=P(px,z+k*28.69f);
                    Rod(At(p,y-.08f),At(p,y+4.06f),.113f,Light,6);
                    Box(1.54f,.41f,y+3.94f,y+4.18f,Seam,Metal,px,p.z);
                }
            }
        }
        void Garage(Plan part,int levels,float high){
            for(int i=0;i<part.Count;i++){
                var a=part.At(i);var b=part.At(part.Next(i));
                var vec=b-a;var n=Left(vec.normalized);
                Skin(a,b,-2.56f,high,Charcoal,Metal);
                if(!near&&vec.magnitude<12.5f)continue;
                for(int k=near?1:levels;k<=levels;k++){
                    float y=k*high/levels;
                    Skin(a+n*.09f,b+n*.09f,y-.93f,y,Light,Stone);
                    if(!near)Edge(a,b,y,.28f,Light);
                    if(near)Edge(a,b,y+.03f,.59f,Seam);
                }
                if(!near||vec.magnitude<5)continue;
                int num=Mathf.CeilToInt(vec.magnitude/8.82f);
                for(int j=0;j<num;j++){
                    var p=Vector3.Lerp(a,b,(j+.5f)/num)+n*.41f;
                    Rod(At(p,-1.01f),At(p,high+.15f),.39f,Warm,6);
                }
            }
            Cover(part,high,0x727574);
        }
        void GalleryLink(Plan plan,int index){
            float y=13.43f+.017f*index;
            Upper(plan,y,17.41f+.029f*index,Ocean,OldWhite,1);
            for(int i=0;i<plan.Count;i++){
                var a=plan.At(i);var b=plan.At(plan.Next(i));
                if((b-a).magnitude<18.4f)continue;
                var p=a+Left((b-a).normalized)*.24f;
                Edge(p,p+b-a,17.45f+.029f*index,1.11f,Shell);
                if(near)Truss(p,p+b-a,y+.21f,y+3.52f,Mathf.CeilToInt((b-a).magnitude/6.21f),Light,.116f);
            }
        }
        void Hub(float x,float z){
            Drum(near?24:12,3.37f,3.39f,-1.86f,12.91f,Warm,Stone,x,z);
            Drum(near?24:12,3.39f,8.97f,12.91f,13.46f,Light,Metal,x,z);
            Lantern(x,z,8.87f,13.39f,18.1f);
            Drum(near?24:12,5.96f,3.88f,18.08f,19.64f,Sky,Wall,x,z);
        }
        void TrainShed(){
            const float x=227.2f;
            foreach(float z in new float[]{-563,-540,-518,-501,-459,-429,-398,-367,-336,-306,-285}){
                Box(3.21f,2.28f,-1.75f,7.56f,Light,Stone,x,z);
                Loft(Rect(3.21f,2.28f,5.03f,x,z),Rect(23.36f,2.46f,8.05f,x,z),Concrete,Stone);
            }
            // A granite platform deck, actual open rail entries and a
            // horseshoe steel train shed with transverse ring frames.
            int count=near?40:10,arc=near?12:6;
            Vector3 Bend(int j,float z){
                float t=j*Mathf.PI/arc;
                return V(x+13.16f*Mathf.Cos(t),13.77f+7.16f*Mathf.Sin(t),z);
            }
            for(int k=0;k<count;k++){
                float z=-606.7f+327.1f*k/count,b=-606.7f+327.1f*(k+1)/count;
                for(int j=0;j<arc;j++){
                    var p=Bend(j,z);var q=Bend(j+1,z);
                    var r=Bend(j+1,b);var u=Bend(j,b);
                    if(k>3||!near)Roof(p,q,r,u,j==arc/2?Ice:k%3==0?Seam:Light,j==arc/2?Wall:Rib,true);
                    Rod(p,q,near?.186f:.27f,near?OldWhite:Seam,5);
                    if(near&&k==count-1)Rod(r,u,.183f,Light,5);
                }
                for(int s=-1;s<=1;s+=2){
                    float px=x+s*13.16f;
                    Rod(V(px,9.32f,z),V(px,13.84f,z),.246f,OldWhite,near?6:4);
                    if(near)Rod(V(px,11.65f,z),V(px,11.65f,b),.144f,Light,4);
                    if(k>5){
                        var p=P(px,z);var q=P(px,b);
                        Skin(s<0?p:q,s<0?q:p,9.34f,13.78f,Ocean,Wall);
                    }
                }
                if(near)Rod(V(x-13.16f,13.72f,z),V(x+13.16f,13.72f,z),.138f,Alloy,4);
            }
            for(int i=-1;i<=1;i++){
                float px=x+i*8.37f;
                Box(3.7f,241.7f,9.31f,9.51f,Deep,Metal,px,-485.87f);
                if(near)for(int s=-1;s<=1;s+=2)
                    Box(.116f,241.7f,9.5f,9.71f,Seam,Metal,px+.72f*s,-485.87f);
            }
            for(int s=-1;s<=1;s+=2)Box(3.91f,221,9.34f,10.07f,Light,Stone,x+s*4.17f,-475.5f);
            Box(25.86f,78.46f,9.29f,15.27f,Ocean,Wall,x,-320.79f);
        }
        // Joined mitres at the changes of direction keep both guideways and
        // the elevated kerb continuous. Only the road has blended ramp ends.
        const float DriveHalf=4.83f;
        static Vector3 GuideEdge(Vector3[] route,int i){
            if(i==0)return Left((route[1]-route[0]).normalized);
            if(i==route.Length-1)return Left((route[i]-route[i-1]).normalized);
            var a=Left((route[i]-route[i-1]).normalized);
            var b=Left((route[i+1]-route[i]).normalized);
            return (a+b)/Mathf.Max(.45f,1+Vector3.Dot(a,b));
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            float length=0,run=0;
            for(int i=1;i<Access.Length;i++)length+=(Access[i]-Access[i-1]).magnitude;
            float H(float d)=>.09f+7.56f*Mathf.Min(1,Mathf.Min(d,length-d)/118f);
            for(int i=1;i<Access.Length;i++){
                var a=At(Access[i-1],H(run));run+=(Access[i]-Access[i-1]).magnitude;
                var b=At(Access[i],H(run));
                var u=GuideEdge(Access,i-1)*DriveHalf;var v=GuideEdge(Access,i)*DriveHalf;
                deck.Quad(a-u,b-v,b+v,a+u);
            }
            return deck.Graded(origin,RoadFloor.Levels.First);
        }
        void Guideway(Vector3[] route,bool car){
            int count=route.Length;
            float width=car?DriveHalf:2.23f;
            float len=0;
            for(int i=1;i<count;i++)len+=(route[i]-route[i-1]).magnitude;
            float H(float distance)=>car?.09f+7.56f*Mathf.Min(1,Mathf.Min(distance,len-distance)/118f):7.12f;
            float run=0;
            for(int i=0;i<count-1;i++){
                var p=route[i];var q=route[i+1];var d=GuideEdge(route,i);var e=GuideEdge(route,i+1);
                if(!car&&i==0)p-=(q-p).normalized*3.96f;
                if(!car&&i==count-2)q+=(q-p).normalized*1.21f;
                float h=H(run);run+=(q-p).magnitude;float end=H(run);
                var a=At(p,h);var b=At(q,end);
                Roof(a-d*width,b-e*width,b+e*width,a+d*width,car?Road:Alloy,car?Stone:Metal);
                Quad(b-e*width-U*.86f,b+e*width-U*.86f,a+d*width-U*.86f,a-d*width-U*.86f,Concrete,Stone);
                for(int s=-1;s<=1;s+=2){
                    var x=a+s*d*width;var y=b+s*e*width;
                    if(s<0)Quad(y-U*.86f,x-U*.86f,x,y,Warm,Stone);
                    else Quad(x-U*.86f,y-U*.86f,y,x,Warm,Stone);
                    // Leave open the side where the two frontage pavements and
                    // the mapped service ramps merge with the one-way road.
                    if(near&&(!car||!((s>0&&i<=7)||(s<0&&((i>=25&&i<=38)||(i>=55&&i<=66)))))){
                        Rod(At(x,.31f),At(y,.31f),.28f,Light,4);
                        Rod(x,At(x,.57f),.13f,Light,4);
                        float w=car?width-.58f:1.26f;
                        var v=a+d*w*s;var u=b+e*w*s;
                        Rod(At(v,.02f),At(u,.02f),car?.077f:.135f,car?Shell:Deep,4);
                    }
                }
                if(near&&car)Rod(At(a,.027f),At(Vector3.Lerp(a,b,.4f),.027f),.086f,Shell,4);
                if(!car)Rod(a,b,.179f,Charcoal,4);
                if((i%2==0||h<1.28f)&&(!car||run<183||run>259)){
                    Rod(At(p,-2.25f),At(p,h-.74f),car?.78f:.49f,Concrete,near?7:4);
                    if(h>3&&near)for(int s=-1;s<=1;s+=2)Rod(At(p,h-2.23f),At(p+d*(s*width*.83f),h-.81f),.28f,Warm,5);
                }
            }
        }
        void East(){
            Body(One,12.47f,OldWhite,Slate);
            Upper(EastCheck,12.39f,19.32f,Ocean,Olive,1);
            Body(Agora,13.49f,Graphite,Teal);
            Body(Gallery,12.19f,Light,Ocean);
            Body(Junction,10.87f,Concrete,Slate);
            Body(PierA,9.59f,Seam,Blue,false,4.92f);
            Body(PierB,10.16f,Zinc,Teal,false,4.85f);
            Body(PierD,9.92f,Concrete,Smoke,false,4.73f);
            float a=yaw;yaw+=EastFront;
            // Longitudinal glazed light, bowed apron soffit and open Warren truss.
            Vault(P(474.7f,379.35f),P(595.4f,379.35f),11.38f,19.32f,2.5f,Sky,near?26:4);
            for(int s=-1;s<=1;s+=2){
                float z=380+s*34.8f;
                Box(168.3f,2.06f,19.28f,19.61f,Slate,Metal,545,z);
                if(near)for(int i=0;i<14;i++)Services(468.5f+i*11.6f,z-s*6.73f,1.64f,1.72f,19.32f,.57f);
            }
            for(int i=0;i<5;i++){
                float z=317.48f+i*5.22f,baseY=19.89f-i*.278f;
                Roof(V(458.45f,baseY,z),V(631.17f,baseY,z),V(631.17f,baseY-.278f,z+5.22f),V(458.45f,baseY-.278f,z+5.22f),OldWhite,Rib,true);
            }
            Truss(P(458.7f,317.71f),P(630.91f,317.71f),16.31f,19.9f,32,Shell,.161f);
            Box(173.2f,.77f,19.58f,20.47f,Slate,Metal,544.8f,317.71f);
            for(int i=0;i<9;i++){
                float x=459.81f+i*21.3f;
                Rod(V(x,5.75f,326.54f),V(x,16.67f,326.54f),.58f,Warm,near?10:5);
                for(int s=-1;s<=1;s+=2)
                    Rod(V(x,13.28f,326.54f),V(x+4.1f*s,19.53f,318.11f),.236f,Light,5);
                if(near)Truss(P(x,318.01f),P(x,342),16.41f,18.55f,5,Shell,.118f);
            }
            Pavement(459.1f,629.7f,318.4f,317.65f,328.62f);
            if(near){
                Box(13.21f,.71f,10.03f,14.25f,Navy,Paint,534.37f,327.73f);
                Sign(P(534.37f,327.23f),E,10.68f,2.81f,"T1",Studio);
                for(int i=0;i<8;i++){
                    float x=470.49f+i*21.3f;
                    Box(6.23f,1.72f,7.61f,10.22f,Teal,Window,x,327.89f);
                    Box(7.12f,2.56f,10.18f,10.47f,Shell,Metal,x,327.65f);
                }
                for(int i=0;i<9;i++)Services(524+i*14.47f,435.46f,10.77f,6.86f,12.47f,1.37f);
            }
            // The curved solar roof behind the older frontage turns toward T3.
            int bays=near?16:8;
            Vector3 Solar(int i,int j){
                float t=i/(float)bays;
                return V(390.72f+t*67.7f,14.19f+3.79f*Mathf.Sin(j*Mathf.PI*.167f)+1.06f*t,337.23f+12.31f*j+3.64f*Mathf.Sin(t*Mathf.PI));
            }
            for(int i=0;i<bays;i++)for(int j=0;j<6;j++){
                var p=Solar(i,j);var q=Solar(i+1,j);var r=Solar(i+1,j+1);var s=Solar(i,j+1);
                Roof(p,q,r,s,j<4?Deep:Pitch,Metal,true);
                if(i%2==0||near)Rod(p,s,.174f,Seam,4);
                if(near)Rod(p,q,.109f,Alloy,4);
                if(j==0&&i%2==0)Rod(At(p,13.28f-p.y),p,.33f,Light,6);
            }
            Vault(P(272.13f,424.35f),P(354.2f,424.35f),13.9f,12.21f,2.06f,Sky,12);
            Loft(Ring(near?28:16,19.61f,12.14f,0,.38f,333.6f,396.81f),Ring(near?28:16,17.65f,13.96f,0,.37f,333.6f,396.81f),Ice,Wall);
            if(near)for(int i=0;i<6;i++)Services(272+i*16.59f,442.73f,10.74f,6.11f,12.19f,1.52f);
            yaw=a+Fingers;
            // The outermost A pier has five lens-shaped roof lights. Each is
            // inset into a white barrel, between two lower photovoltaic strips.
            const float center=818.4f;
            int arcs=near?12:6;
            Vector3 Bow(float z,int j){
                float t=2f*j/arcs-1;
                return V(center+t*16.84f,12.17f+3.42f*(1-t*t),z);
            }
            Box(33.73f,254.32f,9.51f,12.17f,Ocean,Wall,center,508.1f);
            for(int j=0;j<arcs;j++){
                var p=Bow(380.94f,j);var q=Bow(635.26f,j);
                var r=Bow(635.26f,j+1);var s=Bow(380.94f,j+1);
                Roof(p,q,r,s,Porcelain,Rib,true);
                if(near)Rod(p,q,.086f,Light,4);
                Quad(p,s,V(s.x,12.08f,s.z),V(p.x,12.08f,p.z),Shell,Metal);
                Quad(r,q,V(q.x,12.08f,q.z),V(r.x,12.08f,r.z),Shell,Metal);
            }
            for(int i=0;i<5;i++)Lens(center,418.15f+i*44.86f);
            for(int s=-1;s<=1;s+=2){
                float x=center+18.96f*s;
                int pieces=near?43:5;
                for(int i=0;i<pieces;i++)Box(3.31f,249f/pieces-.18f,9.54f,9.91f,Deep,Metal,x,386.34f+(i+.5f)*249/pieces);
            }
            PlantPier(540.93f,407.47f,627.07f,37.91f,10.16f,false);
            PlantPier(260.95f,407.46f,632.61f,53.75f,9.92f,true);
            yaw=a;
        }
        void Lens(float x,float z){
            int n=near?28:14;
            Vector3 Tip(int ring,int i){
                float theta=i*Mathf.PI*2/n,scale=1-.425f*ring,u=Mathf.Cos(theta)*scale;
                float w=8.34f*u*(.62f+.38f*Mathf.Abs(Mathf.Cos(theta)));
                return V(x+w,15.65f-.01206f*w*w+ring*.63f,z+14.91f*scale*Mathf.Sin(theta));
            }
            for(int i=0;i<n;i++){
                var p=Tip(0,i);var q=Tip(0,i+1);
                Quad(At(q,-.54f),At(p,-.54f),p,q,Seam,Metal);
                for(int j=0;j<2;j++)Roof(Tip(j,i),Tip(j,i+1),Tip(j+1,i+1),Tip(j+1,i),Ice,Wall);
                m.Tri(World(Tip(2,i)),World(V(x,16.96f,z)),World(Tip(2,i+1)),Sky,Wall);
                if(near){
                    Rod(p,q,.211f,Seam,5);
                    if(i%7==0)Rod(p,Tip(1,i),.083f,Light,4);
                }
            }
            Rod(V(x,15.53f,z-14.91f),V(x,15.81f,z-14.91f),.26f,Seam,5);
        }
        void PlantPier(float x,float a,float b,float width,float y,bool broad){
            float z=(a+b)*.5f,len=b-a;
            Box(width,len,y-.12f,y+2.87f,broad?Ocean:Teal,Wall,x,z);
            Box(width+.85f,len+.79f,y+2.82f,y+3.27f,OldWhite,Metal,x,z);
            Vault(P(x,a+4),P(x,b-4),broad?8.78f:6.1f,y+3.26f,broad?1.6f:1.29f,Sky,near?24:4);
            for(int s=-1;s<=1;s+=2){
                float xx=x+width*.294f*s;
                Box(width*.23f,len-7.46f,y+3.21f,y+3.58f,Slate,Rib,xx,z);
                if(!near)continue;
                for(int i=0;i<16;i++){
                    float k=Mathf.Lerp(a+9.57f,b-9.57f,i/15f);
                    if(i%4==0)Box(width*.21f,8.18f,y+3.55f,y+3.84f,Pitch,Metal,xx,k);
                    else Services(xx,k,width*.19f,6.32f,y+3.55f,1.16f+i%3*.38f);
                    Rod(V(x+s*width*.5f,y,k),V(x+s*width*.5f,y+3.1f,k),.18f,Light,4);
                }
            }
        }
        void West(){
            Body(Remote,10.23f,Alloy,Blue,false,4.91f);
            Body(PierE,9.97f,Seam,Smoke,false,4.93f);
            Body(Five,8.47f,Warm,Alloy);
            float a=yaw;yaw+=.31f;
            // Three roof levels, a pair of crossing light wells and a
            // rounded arrival pavilion at the east corner of the satellite.
            const float x=-370.73f,z=218.92f;
            Box(123.46f,122.2f,10.1f,13.51f,Ocean,Wall,x,z,.044f);
            Box(124.83f,123.57f,13.45f,13.91f,Concrete,Rib,x,z,.044f);
            Lantern(-318.1f,171.53f,17.51f,10.14f,14.53f);
            for(int i=-1;i<=1;i+=2){
                for(int j=-1;j<=1;j+=2){
                    float px=x+7.9f*i,pz=z+9.66f*j;
                    Box(13.66f,16.51f,13.84f,15.43f,Shell,Metal,px,pz);
                    Vault(P(px,pz-7.66f),P(px,pz+7.66f),10.6f,15.46f,3.1f,Ice,4);
                    if(near)Services(x+19.32f*i,z+10.86f*j,4.38f,8.83f,13.91f,1.27f);
                }
                if(!near)continue;
                for(int j=0;j<9;j++){
                    float px=x-54.1f+j*13.61f;
                    Edge(P(px,z+i*19.5f),P(px,z+i*56.42f),13.96f,.35f,Light);
                    if(j%4==0)Services(px,z+i*42.55f,2.68f,3.72f,13.91f,1.05f);
                }
            }
            yaw=a+.363f;
            // E's stem is substantially wider at the head. Keep the ladder of
            // fixed bridges at their mapped elevation around a full-height core.
            Loft(Rect(59.8f,286.14f,9.82f,103.82f,163.5f),Rect(61.2f,287.16f,14.64f,103.82f,163.5f),Ocean,Wall);
            Box(61.75f,287.91f,14.56f,15.21f,Shell,Rib,103.82f,163.5f);
            Lantern(102,54,27.68f,15.16f,17.38f);
            Drum(near?48:20,23.84f,23.52f,17.39f,17.51f,Deep,Metal,102,54);
            for(int i=-1;i<=1;i+=2){
                Box(9,38,17.46f,18.18f,Light,Metal,102+7.3f*i,54);
                if(near){
                    for(int j=0;j<4;j++)Services(102+7.3f*i,40.51f+9.38f*j,6.69f,7.87f,18.17f,1.95f);
                    for(int j=0;j<12;j++){
                        float pz=95.04f+18.03f*j;
                        Box(8.71f,15.2f,15.16f,15.49f,j==8||j==9?Light:Slate,Metal,103.82f+i*20,pz);
                        if(j%3==0)Services(103.82f+i*8.36f,pz,6.69f,9.41f,15.21f,1.04f);
                    }
                }
                Edge(P(103.8f+i*27.28f,83.1f),P(103.8f+i*27.28f,304),15.25f,.44f,Concrete);
            }
            for(int i=0;i<5;i++){
                float pz=108+i*39.61f;
                Drum(near?24:12,i==3?6.36f:3.73f,i==3?5.89f:3.21f,15.18f,16.11f,Sky,Wall,103.82f,pz,1.23f);
            }
            yaw=a+.11f;
            // T5 is represented by the old landside fabric only. Its disparate
            // industrial roof bays remain independent of operating stand data.
            for(int i=0;i<15;i++){
                float u=-147.31f+10.57f*i;
                float v=i>11?-506.21f:-513.3f,b=i>11?-392.3f:-401.11f;
                var p=V(u,8.39f,v);var q=V(u,8.39f,b);
                var r=E*7.8f+U*(i%3==1?1.96f:1.51f);
                Roof(p,q,q+r,p+r,i>8?OldWhite:Taupe,Rib,true);
                Roof(p+r,q+r,q+10.54f*E,p+10.54f*E,i<9?Ice:Warm,Wall,true);
                if(near)Rod(p+r,q+r,.092f,OldWhite,4);
            }
            Box(90.22f,16.54f,8.41f,13.3f,Slate,Rib,-86.62f,-439.51f);
            Box(90.68f,17.2f,13.22f,13.6f,Light,Metal,-86.62f,-439.51f);
            if(near)for(int i=0;i<6;i++)Services(-124.47f+14.92f*i,-439.51f,9.48f,5.13f,13.58f,1.06f);
            yaw=a;
            if(!near)return;
            Collar(P(-466.19f,37.73f),P(-473.36f,32.58f)); // w572143145 stand 704
            Collar(P(-472.40f,-1.19f),P(-465.25f,-11.74f)); // w572143147 stand 703
            Collar(P(-493.10f,110.82f),P(-500.25f,105.68f)); // w572143142 stand 705
            Collar(P(-435.01f,22.85f),P(-429.62f,15.15f)); // w572143148 stand 702
            Collar(P(-404.65f,169.06f),P(-409.96f,176.60f)); // w572143137 stand 708
            Collar(P(-477.62f,142.03f),P(-483.05f,149.92f)); // w572143138 stand 707
            Collar(P(-520.81f,128.83f),P(-525.30f,130.15f)); // w572143140 stand 706
            Collar(P(1.36f,86.84f),P(9.80f,70.77f)); // w572143133 stand 601
            Collar(P(-355.15f,48.31f),P(-353.09f,35.75f)); // w572143149 stand 701
            Collar(P(134.04f,143.13f),P(126.70f,156.94f)); // w572143118 stand 614
            Collar(P(107.92f,218.35f),P(114.82f,206.22f)); // w572143119 stand 613
            Collar(P(93.01f,258.87f),P(98.75f,249.75f)); // w572143120 stand 612
            Collar(P(77.77f,299.44f),P(82.85f,292.54f)); // w572143123 stand 611
            Collar(P(57.08f,349.45f),P(66.30f,335.19f)); // w572143124 stand 610
            Collar(P(-5.12f,91.45f),P(-12.95f,95.81f)); // w572143132 stand 602
            Collar(P(-45.00f,349.91f),P(-30.59f,358.14f)); // w572143126 stand 608
            Collar(P(-56.46f,257.67f),P(-64.71f,273.84f)); // w572143128 stand 606
            Collar(P(-45.44f,215.37f),P(-52.21f,226.29f)); // w572143129 stand 605
            Collar(P(-33.96f,173.70f),P(-39.11f,180.92f)); // w572143130 stand 604
            Collar(P(-18.74f,133.23f),P(-24.89f,143.10f)); // w572143131 stand 603
            Collar(P(-349.54f,128.25f),P(-347.29f,124.27f)); // w572143134 stand 711
            Collar(P(-373.94f,152.64f),P(-365.89f,158.13f)); // w572143135 stand 710
            Collar(P(-387.61f,198.21f),P(-384.39f,204.83f)); // w572143136 stand 709
            Collar(P(11.41f,370.21f),P(19.67f,372.03f)); // w741773722 stand 609
            Collar(P(-85.39f,321.97f),P(-87.09f,331.87f)); // w786989192 stand 607
            Collar(P(464.88f,313.54f),P(480.44f,308.82f)); // w572143094 stand 502
            Collar(P(488.75f,364.21f),P(505.94f,358.71f)); // w572143096 stand 504
            Collar(P(544.61f,420.28f),P(539.65f,403.61f)); // w572143098 stand 506
            Collar(P(545.06f,429.85f),P(550.63f,447.12f)); // w572143101 stand 518
            Collar(P(529.87f,451.46f),P(544.64f,455.72f)); // w572143103 stand 508
            Collar(P(503.36f,463.96f),P(507.64f,478.57f)); // w572143107 stand 510
            Collar(P(443.81f,468.09f),P(447.60f,485.15f)); // w572143109 stand 509
            Collar(P(454.78f,421.45f),P(437.47f,426.92f)); // w572143112 stand 507
            Collar(P(422.56f,353.01f),P(405.26f,358.53f)); // w572143115 stand 505
            Collar(P(391.00f,286.08f),P(373.76f,291.74f)); // w572143116 stand 503
            Collar(P(347.02f,262.04f),P(342.69f,248.65f)); // w572143117 stand 501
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
        // Morandi's red and white control tower. The displaced equipment
        // floors sit on separate haunches, with the upper cab centred again.
        const int Signal=0xbf302c,Vermilion=0xd94035;
        void Towers(){
            Body(Offices,9.21f,Warm,Ocean);
            var at=origin;float bearing=yaw;
            origin+=Rotate(P(481.12f,103.38f),yaw);yaw-=.548f;
            Loft(Rect(8.91f,8.07f,8.9f),Rect(6.69f,6.22f,12.53f),Light,Stone);
            Box(6.69f,6.22f,12.53f,42.84f,Shell,Stone);
            for(int s=-1;s<=1;s+=2){
                float h=s<0?32.18f:39.64f,shift=s*1.71f;
                Loft(Rect(6.89f,6.39f,h-2.28f),Rect(15.28f,10.01f,h,shift),Light,Stone);
                Box(15.57f,10.28f,h-.08f,h+.32f,OldWhite,Metal,shift);
                Box(14.9f,9.77f,h+.28f,h+3.5f,Signal,Paint,shift);
                if(s>0){
                    // Three true colour courses following all four faces of the cabin.
                    var r=Rect(15.02f,9.89f,0,shift);
                    for(int i=0;i<4;i++){
                        int count=i%2==0?9:6;
                        for(int j=0;j<count;j++){
                            var p=Vector3.Lerp(r[i],r[(i+1)%4],j/(float)count);
                            var q=Vector3.Lerp(r[i],r[(i+1)%4],(j+1f)/count);
                            for(int k=0;k<3;k++)
                                Skin(p,q,h+.31f+k*1.06f,h+.31f+(k+1)*1.06f,(j+k)%2==0?Shell:Vermilion,Paint);
                        }
                    }
                }
                Loft(Rect(14.51f,9.51f,h+3.42f,shift),Rect(14.94f,9.94f,h+4.32f,shift),Deep,Wall);
                Box(15.45f,10.22f,h+4.27f,h+4.67f,Vermilion,Paint,shift);
                var rail=Rect(15.27f,10.08f,0,shift);
                for(int i=0;i<4;i++)Rails(rail[i],rail[(i+1)%4],h+4.67f,Shell,true);
                if(near)for(int j=-1;j<=1;j+=2){
                    Rod(V(j*2.3f,h-2.42f,2.06f*j),V(shift+j*6.83f,h-.11f,j*4.73f),.21f,OldWhite,5);
                    Rod(V(j*2.3f,h-2.42f,-2.06f*j),V(shift+j*6.83f,h-.11f,-j*4.73f),.21f,OldWhite,5);
                }
            }
            const int sides=10;
            Drum(sides,5.78f,5.91f,44.14f,45.14f,Vermilion,Paint);
            Drum(sides,5.91f,6.5f,45.14f,48.32f,Onyx,Window);
            Drum(sides,6.71f,6.51f,48.31f,48.72f,Signal,Paint);
            Drum(sides,5.71f,4.96f,48.72f,49.18f,Shell,Metal);
            for(int i=0;i<sides;i++){
                float theta=i*2*Mathf.PI/sides;
                Rod(Polar(5.95f,45.06f,theta),Polar(6.56f,48.39f,theta),.139f,Vermilion,near?6:4);
                if(i%2==1){
                    var p=Polar(3.71f,0,theta);
                    Box(.43f,.43f,49.12f,49.57f,Charcoal,Metal,p.x,p.z);
                    Drum(near?8:4,.092f,.044f,49.54f,i==1?54:53.12f,Shell,Metal,p.x,p.z);
                }
            }
            if(near){
                Drum(12,.37f,.23f,49.12f,51.4f,Seam,Metal);
                Drum(12,.29f,.24f,51.39f,51.98f,Signal,Paint);
                // Concrete landings and return stairs are separate from the cladding.
                Stair(V(4.16f,30.57f,-5.58f),V(-7.1f,36.85f,-5.58f),3);
                Stair(V(-7.17f,36.85f,-5.58f),V(5.63f,44.31f,-5.58f),3);
                Stair(V(5.61f,44.31f,-5.58f),V(2.16f,45.72f,-5.58f),1);
                Rod(V(3.19f,28.44f,-2.62f),V(4.25f,30.63f,-5.53f),.18f,Light,5);
                for(int i=0;i<7;i++){
                    var p=V(-3.91f,11.92f+i*2.78f,2.16f);
                    Box(1.38f,2.31f,p.y-.19f,p.y,Light,Metal,p.x,p.z);
                    float dir=i%2==0?-1:1;
                    Rod(p+V(-.43f,0,-.74f*dir),p+V(-.43f,2.85f,.74f*dir),.189f,Shell,4);
                    Rod(p+V(-.63f,0,.81f),p+V(-.63f,2.86f,.81f),.075f,Seam,4);
                    Rod(p+V(-.63f,0,-.81f),p+V(-.63f,2.86f,-.81f),.075f,Seam,4);
                    for(int k=0;k<4;k++){
                        var q=p+V(-.63f,.74f*k,.81f);
                        Rod(q,q-N*1.62f,.042f,Shell,4);
                    }
                }
            }
            yaw=bearing;origin=at;
        }
        void Stair(Vector3 a,Vector3 b,int flights){
            float dir=Mathf.Sign(b.x-a.x);
            for(int i=0;i<flights;i++){
                var p=Vector3.Lerp(a,b,i/(float)flights);var q=Vector3.Lerp(a,b,(i+1f)/flights);
                var start=p+E*dir*.42f;var end=q-E*dir*.42f;
                for(int k=0;k<10;k++){
                    var t=Vector3.Lerp(start,end,k/10f);
                    Box(Mathf.Abs(end.x-start.x)*.1f+.05f,1.17f,t.y-.18f,t.y,OldWhite,Metal,t.x,t.z);
                }
                Box(1.21f,1.42f,p.y-.18f,p.y,Shell,Metal,p.x,p.z);
                for(int s=-1;s<=1;s+=2){
                    var off=N*(s*.53f);
                    Rod(start+off,end+off,.13f,Alloy,4);
                    Rod(At(start+off,.97f),At(end+off,.97f),.052f,Shell,4);
                    for(int j=0;j<=5;j++){
                        var t=Vector3.Lerp(start,end,j/5f)+off;
                        Rod(t,At(t,.98f),.042f,Shell,4);
                    }
                }
            }
            Box(1.21f,1.42f,b.y-.18f,b.y,Shell,Metal,b.x,b.z);
        }
        static readonly Vector3[] WestTrack={
            P(-343.24f,52.26f), P(-326.99f,44.62f), P(-310.73f,36.99f), P(-294.48f,29.35f), P(-278.23f,21.71f),
            P(-261.98f,14.07f), P(-245.72f,6.43f), P(-229.47f,-1.20f), P(-213.22f,-8.84f), P(-196.97f,-16.48f),
            P(-180.71f,-24.12f), P(-168.51f,-27.72f), P(-156.31f,-31.32f), P(-144.11f,-34.93f), P(-125.81f,-39.25f),
            P(-107.50f,-43.58f), P(-91.56f,-45.55f), P(-75.63f,-47.53f), P(-59.69f,-49.51f), P(-43.75f,-51.48f),
            P(-28.75f,-50.73f), P(-13.76f,-49.98f), P(1.23f,-49.22f), P(16.22f,-48.47f), P(34.64f,-44.86f),
            P(53.06f,-41.24f), P(67.70f,-35.04f), P(82.34f,-28.83f), P(93.48f,-21.89f), P(104.63f,-14.94f)
        };
        static readonly Vector3[] EastTrack={
            P(-335.01f,64.20f), P(-318.84f,56.98f), P(-302.68f,49.76f), P(-286.51f,42.53f), P(-270.35f,35.31f),
            P(-254.18f,28.09f), P(-238.02f,20.86f), P(-221.85f,13.64f), P(-205.69f,6.42f), P(-189.52f,-0.81f),
            P(-173.36f,-8.03f), P(-156.33f,-13.80f), P(-139.30f,-19.58f), P(-126.89f,-22.65f), P(-114.47f,-25.72f),
            P(-102.05f,-28.79f), P(-86.64f,-31.11f), P(-71.24f,-33.44f), P(-52.33f,-34.21f), P(-33.43f,-34.98f),
            P(-15.60f,-34.17f), P(2.24f,-33.35f), P(20.08f,-32.54f), P(37.58f,-29.15f), P(55.08f,-25.76f),
            P(68.13f,-18.78f), P(81.18f,-11.80f), P(94.21f,-1.95f)
        };
        static readonly Vector3[] Access={
            P(832.04f,-456.33f), P(829.96f,-439.55f), P(827.87f,-422.76f), P(825.79f,-405.97f), P(823.70f,-389.19f),
            P(821.62f,-372.40f), P(819.54f,-355.61f), P(817.64f,-338.59f), P(815.74f,-321.57f), P(813.85f,-304.55f),
            P(811.95f,-287.53f), P(810.05f,-270.52f), P(808.15f,-253.50f), P(806.25f,-236.48f), P(804.36f,-219.46f),
            P(802.46f,-202.44f), P(800.56f,-185.42f), P(796.92f,-169.28f), P(792.17f,-155.63f), P(787.74f,-145.68f),
            P(782.73f,-136.71f), P(777.72f,-127.74f), P(771.51f,-118.59f), P(765.98f,-111.65f), P(755.20f,-100.42f),
            P(748.11f,-94.43f), P(741.02f,-88.43f), P(730.55f,-81.03f), P(716.30f,-72.20f), P(702.06f,-63.38f),
            P(687.81f,-54.55f), P(673.57f,-45.73f), P(659.32f,-36.90f), P(645.08f,-28.08f), P(630.84f,-19.26f),
            P(616.59f,-10.43f), P(602.35f,-1.61f), P(588.10f,7.22f), P(573.86f,16.04f), P(559.62f,24.87f),
            P(545.37f,33.69f), P(534.84f,39.43f), P(524.30f,45.17f), P(515.33f,49.07f), P(506.67f,52.04f),
            P(501.05f,53.61f), P(488.36f,55.40f), P(473.40f,56.32f), P(459.10f,55.78f), P(446.41f,53.50f),
            P(437.25f,50.57f), P(427.65f,46.48f), P(419.04f,41.90f), P(409.97f,36.21f), P(396.13f,26.13f),
            P(382.29f,16.06f), P(368.44f,5.98f), P(354.60f,-4.09f), P(340.76f,-14.17f), P(326.91f,-24.24f),
            P(313.07f,-34.31f), P(299.23f,-44.39f), P(285.46f,-54.47f), P(271.69f,-64.54f), P(257.92f,-74.62f),
            P(244.15f,-84.69f), P(230.39f,-94.77f), P(216.62f,-104.85f), P(209.45f,-110.71f), P(202.28f,-116.58f),
            P(195.44f,-123.54f), P(188.67f,-131.48f), P(180.32f,-143.84f), P(175.44f,-155.14f), P(170.57f,-166.45f),
            P(168.34f,-175.28f), P(166.11f,-184.12f), P(164.52f,-199.93f), P(164.66f,-214.67f), P(165.92f,-224.46f),
            P(168.23f,-235.79f), P(170.83f,-246.36f), P(173.43f,-256.94f)
        };
        // w28583368. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PierB=new Plan(208,208,208,new int[]{
            75534, 27823, 74977, 28085, 73516, 24981, 73495, 24932, 74508, 24447, 75321, 24058, 75347, 24108, 76526,
            23519, 76583, 23442, 76602, 23360, 76592, 23276, 76538, 23218, 76462, 23192, 76374, 23190, 75181, 23761,
            75212, 23818, 74395, 24202, 73374, 24681, 71660, 21023, 72702, 20535, 73692, 20072, 73718, 20122, 74897,
            19533, 74954, 19456, 74973, 19374, 74963, 19290, 74909, 19231, 74833, 19206, 74745, 19203, 73552, 19775,
            73583, 19832, 72596, 20306, 71557, 20806, 71518, 20723, 69732, 16921, 69692, 16837, 70758, 16341, 71760,
            15876, 71785, 15926, 72964, 15337, 73021, 15260, 73040, 15178, 73030, 15095, 72977, 15036, 72900, 15010,
            72812, 15008, 71620, 15580, 71650, 15636, 70652, 16113, 69589, 16620, 68338, 13942, 69152, 12876, 70034,
            11722, 70059, 11772, 71238, 11183, 71295, 11106, 71314, 11024, 71304, 10940, 71251, 10882, 71174, 10856,
            71086, 10854, 69894, 11425, 69924, 11482, 69049, 12654, 68241, 13735, 66951, 14341, 66524, 13457, 66468,
            13324, 67065, 12960, 67027, 12898, 66939, 12754, 67609, 12345, 67505, 12175, 67593, 12121, 67348, 11720,
            65931, 9373, 62758, 11265, 63426, 12388, 63136, 12566, 63365, 12960, 63912, 13849, 64124, 14175, 64261, 14092,
            64382, 14290, 64990, 13919, 65100, 14100, 65482, 13866, 65486, 13874, 65573, 14021, 65957, 14798, 64736,
            15372, 67125, 20469, 65945, 21029, 65033, 21463, 65009, 21413, 63818, 21978, 63759, 22053, 63738, 22134,
            63747, 22219, 63800, 22279, 63875, 22306, 63963, 22310, 65167, 21763, 65138, 21705, 66055, 21267, 67235,
            20703, 68929, 24317, 67740, 24914, 66935, 25318, 66910, 25267, 65720, 25832, 65661, 25907, 65640, 25990,
            65648, 26073, 65701, 26133, 65777, 26160, 65865, 26164, 67069, 25617, 67039, 25560, 67853, 25160, 69051,
            24571, 69074, 24616, 69930, 26421, 69979, 26526, 70902, 28493, 69653, 29092, 68875, 29466, 68850, 29414,
            67659, 29979, 67601, 30055, 67580, 30137, 67588, 30221, 67640, 30281, 67717, 30308, 67804, 30312, 69008,
            29765, 68979, 29708, 69762, 29331, 71008, 28729, 71412, 29597, 70716, 29923, 71682, 31980, 72258, 33213,
            72353, 33411, 71740, 33693, 70844, 34105, 70820, 34055, 69630, 34619, 69571, 34695, 69550, 34776, 69559,
            34860, 69611, 34920, 69686, 34947, 69774, 34951, 70979, 34404, 70950, 34347, 71852, 33939, 72471, 33660,
            73253, 35327, 73599, 35164, 73971, 35963, 74365, 36808, 74292, 36844, 74597, 37485, 74545, 37515, 74515,
            37567, 74493, 37629, 74509, 37704, 74557, 37775, 74634, 37814, 74732, 37805, 75337, 37515, 74876, 36578,
            74800, 36612, 74497, 35936, 74054, 34951, 78008, 33095, 78382, 32920, 79473, 32412, 79510, 32485, 80148,
            32174, 80179, 32227, 80231, 32257, 80293, 32279, 80368, 32262, 80438, 32213, 80477, 32135, 80467, 32038,
            80173, 31435, 79239, 31902, 79274, 31977, 78181, 32479, 77801, 32654, 75979, 28772, 76395, 28575, 77279,
            28159, 77305, 28209, 78484, 27620, 78541, 27543, 78560, 27461, 78550, 27377, 78496, 27318, 78420, 27293,
            78332, 27291, 77139, 27862, 77170, 27919, 76287, 28337, 75868, 28535
        },new int[]{
            5, 6, 7, 12, 8, 9, 9, 10, 11, 8, 12, 13, 13, 14, 15, 20, 21, 22, 27, 23, 24, 24, 25, 26, 23, 27, 28, 28, 29,
            30, 19, 31, 32, 91, 35, 49, 37, 38, 39, 44, 40, 41, 41, 42, 43, 40, 44, 45, 45, 46, 47, 52, 53, 54, 59, 55,
            56, 56, 57, 58, 55, 59, 60, 60, 61, 62, 67, 68, 69, 70, 71, 72, 72, 73, 74, 77, 75, 76, 77, 78, 79, 82, 80,
            81, 82, 83, 84, 84, 85, 86, 66, 88, 65, 89, 90, 91, 95, 103, 93, 93, 94, 95, 100, 96, 97, 97, 98, 99, 96, 100,
            101, 101, 102, 103, 92, 105, 91, 108, 109, 110, 115, 111, 112, 112, 113, 114, 111, 115, 116, 116, 117, 118,
            107, 119, 120, 2, 123, 124, 128, 136, 126, 126, 127, 128, 133, 129, 130, 130, 131, 132, 129, 133, 134, 134,
            135, 136, 125, 138, 124, 139, 140, 141, 160, 175, 159, 145, 146, 147, 152, 148, 149, 149, 150, 151, 148, 152,
            153, 153, 154, 155, 157, 158, 159, 163, 173, 161, 161, 162, 163, 163, 164, 165, 165, 166, 167, 170, 168, 169,
            163, 170, 171, 171, 172, 173, 141, 1, 139, 178, 179, 180, 180, 181, 182, 182, 183, 184, 187, 185, 186, 180,
            187, 188, 188, 189, 190, 176, 192, 175, 195, 196, 197, 202, 198, 199, 199, 200, 201, 198, 202, 203, 203, 204,
            205, 207, 0, 1, 8, 13, 7, 12, 9, 11, 23, 28, 22, 27, 24, 26, 89, 49, 65, 40, 45, 39, 44, 41, 43, 55, 60, 54,
            59, 56, 58, 67, 69, 70, 70, 72, 74, 75, 77, 74, 84, 79, 80, 96, 101, 95, 100, 97, 99, 111, 116, 110, 115, 112,
            114, 129, 134, 128, 133, 130, 132, 192, 142, 143, 148, 153, 147, 152, 149, 151, 170, 165, 167, 168, 170, 167,
            187, 182, 184, 185, 187, 184, 198, 203, 197, 202, 199, 201, 15, 7, 13, 7, 15, 5, 22, 30, 20, 22, 28, 30, 47,
            39, 45, 39, 47, 37, 62, 54, 60, 77, 70, 74, 84, 80, 82, 104, 93, 103, 95, 101, 103, 110, 118, 108, 110, 116,
            118, 137, 126, 136, 128, 134, 136, 155, 147, 153, 147, 155, 145, 165, 170, 163, 182, 187, 180, 205, 197, 203,
            197, 205, 195, 16, 5, 15, 5, 16, 4, 20, 31, 19, 20, 30, 31, 48, 37, 47, 37, 48, 36, 54, 62, 52, 79, 84, 77,
            93, 104, 92, 108, 119, 107, 108, 118, 119, 126, 137, 125, 156, 145, 155, 145, 156, 144, 173, 163, 171, 190,
            180, 188, 206, 195, 205, 195, 206, 194, 17, 4, 16, 19, 32, 18, 49, 36, 48, 63, 52, 62, 77, 67, 70, 105, 92,
            104, 107, 120, 106, 138, 125, 137, 144, 156, 143, 174, 161, 173, 180, 190, 178, 207, 194, 206, 4, 17, 3, 106,
            18, 32, 36, 49, 35, 52, 63, 51, 86, 77, 84, 33, 91, 105, 17, 120, 121, 1, 138, 139, 143, 156, 157, 161, 174,
            160, 191, 178, 190, 194, 207, 193, 122, 3, 17, 105, 32, 33, 64, 51, 63, 77, 86, 67, 32, 105, 106, 175, 157,
            159, 175, 160, 174, 178, 191, 177, 193, 207, 1, 123, 2, 3, 91, 49, 89, 51, 64, 50, 67, 86, 66, 18, 106, 120,
            157, 175, 143, 192, 177, 191, 141, 193, 1, 65, 50, 64, 87, 66, 86, 17, 121, 122, 192, 143, 175, 177, 192, 176,
            50, 65, 49, 88, 66, 87, 3, 122, 123, 193, 141, 142, 142, 192, 193, 91, 34, 35, 65, 88, 89, 1, 124, 138, 124,
            1, 2, 91, 33, 34, 120, 17, 18
        });
        // w28583394. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PierD=new Plan(99,99,99,new int[]{
            44593, 27335, 43886, 25808, 43494, 24983, 43235, 24462, 42102, 24983, 41735, 24262, 41012, 24606, 39789,
            25117, 39590, 24706, 39167, 24861, 38428, 23301, 37329, 23762, 37826, 24812, 35596, 25848, 35564, 25793,
            34702, 26204, 35065, 27010, 35949, 26608, 35726, 26096, 37922, 25014, 38698, 26656, 38261, 26861, 39593,
            29633, 40297, 31131, 38519, 31962, 38487, 31906, 37625, 32318, 37988, 33124, 38872, 32721, 38648, 32210,
            40407, 31366, 43509, 37970, 41664, 38827, 41631, 38771, 40769, 39183, 41132, 39989, 42017, 39587, 41793,
            39075, 43637, 38200, 46722, 44810, 44913, 45647, 44880, 45592, 44018, 46004, 44381, 46809, 45266, 46407,
            45042, 45896, 46840, 45061, 47987, 47503, 48265, 47371, 48603, 48065, 47602, 48528, 47563, 48437, 47123,
            48654, 47898, 50238, 48289, 50042, 47719, 48782, 48995, 48161, 48575, 47226, 52311, 45465, 52708, 46347,
            52504, 46424, 53159, 47760, 53610, 47539, 52588, 45334, 52987, 45146, 52403, 43906, 53927, 43189, 53959,
            43244, 54822, 42835, 54461, 42028, 53576, 42429, 53799, 42940, 52277, 43641, 50213, 39261, 51729, 38524,
            51761, 38579, 52624, 38169, 52262, 37363, 51377, 37763, 51600, 38276, 50079, 38976, 47686, 33899, 49216,
            33169, 49248, 33224, 50111, 32815, 49750, 32009, 48864, 32409, 49087, 32920, 47565, 33640, 45375, 28994,
            46925, 28257, 46946, 28304, 48570, 27550, 48357, 27068, 47499, 27453, 47547, 27556, 46750, 27909, 46792,
            27987, 45244, 28706
        },new int[]{
            4, 1, 2, 2, 3, 4, 4, 5, 6, 7, 8, 9, 12, 10, 11, 13, 14, 15, 18, 16, 17, 20, 21, 22, 24, 25, 26, 29, 27, 28,
            32, 33, 34, 37, 35, 36, 40, 41, 42, 45, 43, 44, 46, 47, 48, 50, 51, 52, 55, 53, 54, 59, 60, 61, 59, 62, 63,
            63, 64, 65, 66, 67, 68, 71, 69, 70, 74, 75, 76, 79, 77, 78, 82, 83, 84, 87, 85, 86, 95, 91, 92, 95, 93, 94,
            95, 96, 97, 1, 4, 0, 4, 6, 7, 10, 12, 9, 18, 15, 16, 98, 22, 23, 29, 26, 27, 37, 34, 35, 45, 42, 43, 55, 52,
            53, 62, 59, 61, 71, 68, 69, 79, 76, 77, 87, 84, 85, 93, 95, 92, 20, 4, 7, 19, 9, 12, 15, 18, 13, 26, 29, 24,
            34, 37, 32, 42, 45, 40, 52, 55, 50, 58, 59, 63, 68, 71, 66, 76, 79, 74, 84, 87, 82, 91, 95, 90, 22, 4, 20, 12,
            13, 18, 23, 24, 29, 31, 32, 37, 39, 40, 45, 49, 50, 55, 65, 58, 63, 65, 66, 71, 73, 74, 79, 81, 82, 87, 97,
            90, 95, 20, 9, 19, 12, 18, 19, 23, 29, 30, 31, 37, 38, 39, 45, 46, 49, 55, 56, 72, 58, 65, 65, 71, 72, 73, 79,
            80, 81, 87, 88, 90, 97, 89, 9, 20, 7, 89, 23, 30, 81, 31, 38, 57, 46, 48, 57, 49, 56, 46, 58, 72, 31, 81, 88,
            23, 89, 98, 89, 97, 98, 4, 22, 0, 88, 30, 31, 58, 46, 57, 49, 57, 48, 39, 72, 73, 22, 98, 0, 46, 72, 39, 39,
            73, 38, 30, 88, 89, 80, 38, 73, 81, 38, 80
        });
        // w33313136. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Remote=new Plan(151,151,151,new int[]{
            -43913, 15630, -43638, 17124, -43670, 17113, -43939, 17853, -43085, 18165, -42816, 17424, -43294, 17250,
            -43567, 15757, -39335, 17325, -39295, 18788, -39346, 18770, -39615, 19510, -38761, 19821, -38492, 19080,
            -38972, 18905, -39013, 17445, -38298, 17710, -38184, 17404, -36884, 19270, -36909, 19338, -36165, 19606,
            -35862, 18767, -36607, 18500, -36757, 18916, -38060, 17067, -36329, 12378, -35234, 13604, -35256, 13664,
            -34512, 13932, -34210, 13093, -34954, 12825, -35115, 13272, -36212, 12062, -35869, 11133, -33451, 10158,
            -33429, 10215, -32697, 9943, -33007, 9112, -33739, 9385, -33561, 9863, -35726, 10744, -34993, 8760, -35192,
            8333, -34797, 8153, -34550, 8020, -34328, 7851, -34136, 7648, -33978, 7417, -33860, 7162, -33782, 6880,
            -33753, 6588, -33772, 6296, -33841, 6010, -33957, 5741, -34117, 5495, -34316, 5280, -34548, 5101, -34808,
            4964, -35086, 4871, -35377, 4828, -35670, 4835, -35958, 4890, -36232, 4993, -36655, 5195, -36861, 4751,
            -38940, 3980, -37318, 3160, -37277, 3176, -37007, 2435, -37861, 2124, -38131, 2865, -37719, 3014, -39339,
            3832, -40152, 3529, -40414, 2040, -40381, 2053, -40111, 1312, -40965, 1001, -41235, 1742, -40756, 1916,
            -40489, 3405, -44750, 1821, -44783, 447, -44752, 458, -44482, -282, -45336, -593, -45606, 148, -45112, 327,
            -45064, 1705, -45762, 1446, -45878, 1761, -47247, -101, -47240, -119, -48816, -702, -48933, -379, -48670,
            -282, -48747, -68, -48144, 150, -48243, 430, -47812, 589, -47835, 653, -48621, 366, -49423, -1424, -49707,
            -1312, -48851, 614, -47936, 943, -47947, 974, -47664, 1074, -47375, 258, -46012, 2125, -47658, 6595, -48465,
            5163, -48448, 5117, -49192, 4849, -49494, 5689, -48750, 5957, -48610, 5566, -47794, 6964, -48064, 7699,
            -49462, 7944, -49455, 7926, -50200, 7658, -50502, 8498, -49758, 8766, -49583, 8281, -48183, 8020, -49763,
            12313, -51047, 12346, -51035, 12313, -51779, 12045, -52081, 12883, -51337, 13151, -51161, 12662, -49876,
            12617, -50135, 13323, -49789, 13451, -51648, 14818, -51719, 14791, -51989, 15532, -51135, 15843, -50866,
            15101, -51308, 14941, -49460, 13574, -44992, 15229, -46493, 16092, -46546, 16073, -46815, 16814, -45961,
            17125, -45692, 16385, -46110, 16232, -44635, 15362
        },new int[]{
            1, 2, 3, 6, 4, 5, 9, 10, 11, 14, 12, 13, 15, 16, 17, 18, 19, 20, 23, 21, 22, 26, 27, 28, 31, 29, 30, 34, 35,
            36, 39, 37, 38, 40, 41, 42, 50, 44, 46, 44, 45, 46, 46, 47, 48, 48, 49, 50, 50, 51, 52, 50, 53, 54, 57, 55,
            56, 59, 57, 58, 57, 59, 60, 60, 61, 62, 63, 64, 65, 66, 67, 68, 71, 69, 70, 74, 75, 76, 79, 77, 78, 82, 83,
            84, 87, 85, 86, 88, 89, 90, 95, 92, 93, 93, 94, 95, 95, 96, 97, 97, 98, 99, 101, 102, 103, 105, 106, 107, 111,
            112, 113, 116, 114, 115, 119, 120, 121, 124, 122, 123, 127, 128, 129, 132, 130, 131, 133, 134, 135, 136, 137,
            138, 141, 139, 140, 144, 145, 146, 149, 147, 148, 4, 6, 3, 14, 11, 12, 23, 18, 20, 21, 23, 20, 31, 26, 28, 29,
            31, 28, 39, 36, 37, 60, 50, 57, 46, 48, 50, 53, 50, 52, 50, 55, 57, 44, 62, 43, 69, 71, 68, 79, 76, 77, 85,
            87, 84, 97, 92, 95, 101, 103, 104, 99, 107, 108, 116, 111, 113, 114, 116, 113, 124, 121, 122, 130, 132, 129,
            141, 136, 138, 139, 141, 138, 149, 144, 146, 147, 149, 146, 1, 3, 6, 11, 14, 9, 18, 23, 17, 26, 31, 25, 36,
            39, 34, 50, 60, 44, 55, 50, 54, 43, 63, 42, 66, 68, 71, 76, 79, 74, 82, 84, 87, 92, 97, 91, 105, 101, 104,
            111, 116, 110, 121, 124, 119, 127, 129, 132, 136, 141, 135, 144, 149, 143, 7, 1, 6, 15, 9, 14, 17, 23, 24, 25,
            31, 32, 40, 34, 39, 62, 44, 60, 65, 66, 71, 80, 74, 79, 88, 82, 87, 108, 97, 99, 101, 105, 100, 110, 116, 117,
            125, 119, 124, 133, 127, 132, 135, 141, 142, 143, 149, 150, 1, 7, 0, 9, 15, 8, 15, 17, 24, 65, 33, 40, 34, 40,
            33, 63, 43, 62, 65, 71, 72, 74, 80, 73, 82, 88, 81, 107, 99, 100, 107, 100, 105, 150, 125, 143, 119, 125, 118,
            127, 133, 126, 133, 135, 142, 8, 25, 7, 8, 15, 24, 33, 72, 32, 42, 63, 40, 33, 65, 72, 110, 80, 81, 109, 88,
            90, 97, 108, 91, 125, 150, 118, 143, 126, 142, 126, 133, 142, 7, 25, 0, 25, 8, 24, 73, 32, 72, 65, 40, 63, 88,
            109, 81, 90, 91, 108, 126, 143, 125, 32, 0, 25, 73, 118, 32, 80, 117, 73, 90, 108, 109, 0, 118, 150, 118, 73,
            117, 117, 80, 110, 32, 118, 0, 110, 81, 109
        });
        // w33313146. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Three=new Plan(87,87,87,new int[]{
            35037, 16234, 35544, 17074, 35865, 17295, 35736, 17374, 36743, 18970, 36876, 18881, 38277, 21193, 39056,
            20770, 39255, 21104, 40345, 20463, 40045, 19814, 40178, 19747, 39056, 17936, 39111, 17776, 39389, 16987,
            39685, 16143, 41045, 16568, 42485, 16928, 43313, 13388, 43580, 13455, 44883, 8207, 45993, 8380, 47233, 8463,
            47277, 7787, 46527, 7740, 45622, 7630, 44694, 7451, 44803, 6740, 43813, 6526, 43177, 6279, 42819, 6140, 42418,
            5942, 41098, 5290, 39956, 4537, 38158, 3286, 37332, 4461, 37161, 4343, 36416, 3878, 36922, 3158, 29614, -2115,
            21158, -8267, 20922, -8424, 20430, -7774, 17757, -4245, 16165, -2144, 15263, -953, 12618, -2898, 9461, -3711,
            11589, -2192, 11481, -2050, 10883, -1754, 10463, -1494, 9860, -931, 9421, -195, 9116, 8, 9032, 302, 8981, 714,
            7924, 667, 7915, 1325, 8045, 1971, 8622, 1864, 8767, 2297, 8586, 2357, 9042, 3199, 9638, 3927, 10391, 4437,
            11484, 4880, 12684, 4978, 13751, 4737, 13685, 4495, 14197, 4272, 14683, 3951, 15394, 4495, 16336, 3115, 16626,
            2642, 16288, 2400, 16705, 1824, 17148, 2141, 17265, 1985, 18174, 2646, 19144, 3349, 26190, 8500, 27139, 9187,
            34350, 14424, 35287, 15125, 35709, 15389, 35871, 15682
        },new int[]{
            86, 1, 2, 5, 3, 4, 5, 6, 7, 7, 8, 9, 10, 11, 12, 83, 35, 36, 18, 16, 17, 18, 19, 20, 24, 21, 22, 22, 23, 24,
            26, 27, 28, 20, 30, 18, 33, 34, 35, 83, 37, 82, 37, 38, 39, 42, 40, 41, 44, 76, 78, 48, 46, 47, 53, 50, 51,
            51, 52, 53, 53, 54, 55, 56, 57, 58, 58, 59, 60, 61, 62, 63, 56, 64, 65, 69, 66, 67, 67, 68, 69, 69, 70, 71,
            71, 72, 73, 73, 74, 75, 76, 77, 78, 81, 39, 80, 39, 81, 82, 18, 84, 85, 1, 86, 0, 3, 5, 2, 10, 7, 9, 7, 10,
            12, 16, 18, 15, 25, 21, 24, 20, 28, 29, 32, 33, 35, 42, 39, 40, 46, 48, 45, 69, 50, 53, 53, 55, 56, 56, 58,
            60, 64, 61, 63, 66, 69, 65, 71, 73, 75, 32, 83, 84, 12, 2, 5, 7, 12, 5, 28, 20, 26, 21, 25, 20, 18, 30, 31,
            83, 32, 35, 39, 42, 43, 45, 48, 49, 69, 53, 56, 56, 60, 61, 56, 65, 69, 45, 71, 75, 15, 86, 14, 13, 2, 12, 20,
            25, 26, 84, 18, 32, 78, 43, 44, 50, 45, 49, 64, 56, 61, 45, 75, 76, 14, 2, 13, 30, 20, 29, 76, 44, 45, 71, 50,
            69, 2, 14, 86, 32, 18, 31, 43, 78, 79, 50, 71, 45, 86, 15, 85, 37, 83, 36, 43, 79, 80, 18, 85, 15, 43, 80, 39,
            39, 82, 37
        });
        // w33313153. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Five=new Plan(9,9,9,new int[]{
            7020, -37542, 7850, -44982, 6348, -45191, 7004, -51079, -9250, -52892, -10212, -44268, -12139, -44482, -12735,
            -39142, 2252, -38115
        },new int[]{
            0, 1, 2, 2, 3, 4, 5, 6, 7, 8, 0, 2, 2, 4, 5, 5, 7, 8, 8, 2, 5
        });
        // w33322809. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan One=new Plan(34,34,34,new int[]{
            70803, -5015, 56277, 4034, 56661, 4649, 57017, 5221, 57212, 5099, 58154, 6575, 60079, 9753, 59912, 9839,
            61291, 12177, 62758, 11265, 65931, 9373, 67348, 11720, 68930, 10736, 70286, 9892, 80424, 5098, 80983, 6157,
            82170, 5595, 81636, 4472, 80698, 2326, 82197, 1429, 81783, 535, 80259, 1447, 79735, 358, 78334, 1203, 76909,
            -1006, 78060, -1688, 77625, -2351, 77816, -2476, 75993, -5436, 75750, -5294, 74417, -7498, 71510, -5740,
            72312, -4389, 71542, -3828
        },new int[]{
            4, 1, 2, 2, 3, 4, 6, 7, 8, 10, 11, 12, 17, 15, 16, 21, 19, 20, 21, 22, 23, 24, 25, 26, 26, 27, 28, 32, 30, 31,
            1, 4, 0, 6, 8, 9, 10, 12, 13, 15, 17, 14, 19, 21, 18, 29, 26, 28, 30, 32, 29, 0, 4, 33, 10, 6, 9, 23, 14, 18,
            14, 17, 18, 18, 21, 23, 26, 29, 24, 24, 32, 33, 10, 4, 5, 6, 10, 5, 14, 23, 13, 32, 24, 29, 4, 10, 33, 24, 13,
            23, 13, 24, 33, 13, 33, 10
        });
        // w43242757. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Agora=new Plan(35,35,35,new int[]{
            47233, 8463, 48689, 8490, 49727, 8406, 50237, 8324, 50623, 8262, 51016, 10098, 51583, 12737, 52054, 15342,
            52397, 17435, 53179, 17301, 54098, 17091, 55865, 16546, 57911, 15656, 59868, 14611, 61803, 13455, 63136,
            12566, 63426, 12388, 62758, 11265, 61291, 12177, 59912, 9839, 60079, 9753, 58154, 6575, 57212, 5099, 57017,
            5221, 56661, 4649, 56547, 4728, 55948, 5141, 55912, 5166, 55071, 5742, 54160, 6268, 52937, 6836, 51746, 7259,
            50518, 7580, 48636, 7785, 47277, 7787
        },new int[]{
            32, 2, 3, 11, 6, 7, 7, 8, 9, 6, 11, 12, 14, 18, 13, 18, 15, 17, 15, 16, 17, 19, 20, 21, 21, 22, 23, 23, 24,
            25, 23, 26, 27, 33, 34, 0, 2, 32, 33, 10, 7, 9, 11, 7, 10, 15, 18, 14, 28, 21, 23, 26, 23, 25, 1, 33, 0, 32,
            4, 31, 13, 19, 12, 19, 13, 18, 29, 21, 28, 23, 27, 28, 2, 33, 1, 12, 19, 6, 21, 29, 19, 4, 32, 3, 29, 6, 19,
            6, 29, 5, 5, 31, 4, 30, 5, 29, 31, 5, 30
        });
        // w43242758. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Strip=new Plan(13,13,13,new int[]{
            16165, -2144, 15326, -2789, 13484, -4116, 10705, -4755, 6702, -5519, -3132, -8102, -3195, -7743, -3479, -6613,
            3662, -5012, 6513, -4372, 9461, -3711, 12618, -2898, 15263, -953
        },new int[]{
            11, 2, 3, 10, 3, 4, 8, 5, 6, 6, 7, 8, 4, 9, 10, 1, 12, 0, 2, 11, 1, 5, 8, 4, 12, 1, 11, 9, 4, 8, 3, 10, 11
        });
        // w43242882. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Gallery=new Plan(26,26,26,new int[]{
            46193, 25210, 54684, 19948, 54945, 20368, 55536, 20017, 55272, 19570, 62136, 15245, 62014, 15034, 63912,
            13849, 63365, 12960, 63003, 13177, 62947, 13049, 62414, 13382, 62486, 13532, 54765, 18214, 54098, 17091,
            53179, 17301, 52397, 17435, 52054, 15342, 51583, 12737, 42423, 18367, 39389, 16987, 39111, 17776, 41611,
            18928, 42668, 20581, 43169, 20275, 45903, 24742
        },new int[]{
            1, 2, 3, 13, 5, 6, 9, 7, 8, 9, 10, 11, 13, 14, 15, 19, 17, 18, 22, 20, 21, 22, 23, 24, 1, 25, 0, 1, 3, 4, 12,
            7, 9, 9, 11, 12, 1, 15, 16, 17, 19, 16, 20, 22, 19, 16, 25, 1, 13, 6, 12, 7, 12, 6, 24, 16, 19, 19, 22, 24, 5,
            13, 4, 25, 16, 24, 4, 13, 1, 15, 1, 13
        });
        // w464946019. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Joint=new Plan(10,10,10,new int[]{
            10412, 10244, 11101, 10025, 12809, 9181, 14175, 8529, 13999, 8230, 13853, 7769, 13794, 7235, 12728, 7838,
            11606, 8385, 11128, 8214
        },new int[]{
            7, 2, 4, 2, 3, 4, 5, 6, 7, 1, 9, 0, 8, 2, 7, 4, 5, 7, 9, 1, 8, 2, 8, 1
        });
        // w464946170. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan OceanHall=new Plan(31,31,31,new int[]{
            34350, 14424, 33513, 15582, 26317, 10358, 27139, 9187, 26190, 8500, 25358, 9663, 18286, 4530, 19144, 3349,
            18174, 2646, 17319, 3828, 16336, 3115, 15394, 4495, 14517, 5730, 13974, 6507, 13841, 6895, 13794, 7235, 13853,
            7769, 13999, 8230, 14175, 8529, 14459, 8949, 14167, 9373, 16699, 11185, 30035, 20731, 30210, 20470, 31171,
            21177, 32441, 19380, 35736, 17374, 35865, 17295, 35544, 17074, 34457, 16322, 35287, 15125
        },new int[]{
            5, 3, 4, 9, 7, 8, 9, 10, 11, 18, 12, 13, 16, 14, 15, 18, 16, 17, 12, 18, 19, 19, 20, 21, 2, 22, 23, 23, 24,
            25, 28, 26, 27, 1, 30, 0, 3, 5, 2, 7, 9, 6, 6, 11, 12, 14, 16, 13, 6, 19, 21, 1, 23, 25, 26, 28, 25, 30, 1,
            29, 6, 21, 5, 11, 6, 9, 16, 18, 13, 29, 25, 28, 22, 2, 21, 19, 6, 12, 1, 25, 29, 5, 21, 2, 2, 23, 1
        });
        // w634135627. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PierE=new Plan(163,163,163,new int[]{
            -12, 33087, 264, 36632, -458, 36679, -302, 39039, 1267, 38936, 1111, 36575, 764, 36599, 456, 33248, 2099,
            33818, 2310, 33220, 5070, 35439, 4763, 35834, 4918, 35945, 4764, 36156, 6521, 37568, 6687, 37390, 6864, 37546,
            7464, 36745, 7320, 36618, 7492, 36379, 5708, 34945, 5475, 35222, 2474, 32756, 3852, 28848, 6457, 29831, 6351,
            30199, 7566, 30612, 7759, 30589, 7910, 30469, 7975, 30235, 7890, 30030, 7777, 29944, 6567, 29526, 3955, 28555,
            5287, 24781, 7939, 25745, 7814, 26115, 9091, 26556, 9284, 26532, 9435, 26412, 9499, 26179, 9414, 25974, 9301,
            25887, 8043, 25451, 5406, 24441, 6723, 20707, 9420, 21684, 9292, 22058, 10580, 22504, 10774, 22480, 10925,
            22359, 10990, 22127, 10905, 21922, 10792, 21835, 9538, 21412, 6827, 20412, 8165, 16619, 10922, 17640, 10799,
            18006, 12070, 18456, 12263, 18433, 12414, 18313, 12479, 18079, 12394, 17875, 12281, 17789, 11028, 17344, 8270,
            16320, 9599, 12552, 12412, 13585, 12295, 13925, 13538, 14360, 13731, 14336, 13882, 14216, 13947, 13983, 13861,
            13778, 13749, 13691, 12524, 13283, 9710, 12237, 10412, 10244, 11128, 8214, 11652, 6728, 6023, 3975, 4678,
            7547, 3774, 9996, 1029, 9013, -184, 8566, -377, 8588, -530, 8708, -596, 8940, -512, 9145, -400, 9233, 805,
            9661, 912, 9336, 3653, 10322, 2263, 14044, -445, 13080, -1657, 12657, -1850, 12680, -2003, 12799, -2069,
            13031, -1985, 13237, -1874, 13323, -667, 13753, -548, 13390, 2136, 14383, 750, 18095, -1951, 17170, -3180,
            16705, -3374, 16726, -3526, 16845, -3593, 17078, -3508, 17283, -3396, 17370, -2163, 17816, -2039, 17461, 624,
            18433, -759, 22136, -3415, 21206, -4664, 20740, -4858, 20761, -5010, 20881, -5077, 21114, -4992, 21318, -4881,
            21406, -3648, 21884, -3525, 21518, -882, 22465, -2297, 26255, -4934, 25292, -6149, 24845, -6343, 24867, -6494,
            24987, -6562, 25219, -6478, 25424, -6366, 25511, -5160, 25940, -5041, 25586, -2407, 26548, -3861, 30442,
            -6254, 30951, -6353, 30451, -8984, 30973, -8789, 31952, -8596, 31913, -8539, 32197, -6283, 31747, -6347,
            31425, -4056, 30963, -4294, 31603, -2717, 32149, -4898, 34276, -5265, 33903, -5413, 34050, -5574, 33888,
            -7206, 35500, -7038, 35670, -7183, 35814, -6489, 36516, -6353, 36382, -6133, 36605, -4500, 34991, -4735,
            34753, -2205, 32327
        },new int[]{
            1, 2, 3, 6, 4, 5, 7, 8, 9, 10, 11, 12, 12, 13, 14, 15, 16, 17, 21, 19, 20, 24, 25, 26, 29, 27, 28, 31, 29, 30,
            24, 31, 32, 35, 36, 37, 40, 38, 39, 42, 40, 41, 35, 42, 43, 46, 47, 48, 53, 49, 50, 50, 51, 52, 46, 53, 54,
            57, 58, 59, 62, 60, 61, 64, 62, 63, 57, 64, 65, 68, 69, 70, 73, 71, 72, 71, 73, 74, 68, 75, 76, 81, 79, 80,
            79, 81, 82, 89, 85, 86, 86, 87, 88, 85, 89, 90, 90, 91, 92, 97, 101, 96, 99, 97, 98, 101, 99, 100, 103, 101,
            102, 111, 107, 108, 111, 109, 110, 107, 111, 112, 112, 113, 114, 120, 118, 119, 122, 120, 121, 118, 122, 123,
            123, 124, 125, 131, 129, 130, 133, 131, 132, 131, 133, 134, 134, 135, 136, 146, 141, 143, 141, 142, 143, 143,
            144, 145, 147, 148, 149, 150, 151, 152, 152, 153, 154, 158, 156, 157, 158, 159, 160, 1, 4, 6, 15, 12, 14, 15,
            17, 18, 19, 21, 18, 29, 26, 27, 26, 29, 31, 38, 42, 37, 38, 40, 42, 49, 53, 48, 53, 50, 52, 60, 64, 59, 60,
            62, 64, 74, 70, 71, 70, 74, 75, 79, 82, 78, 85, 92, 84, 89, 86, 88, 103, 96, 101, 97, 99, 101, 114, 107, 112,
            111, 108, 109, 125, 118, 123, 118, 120, 122, 129, 136, 128, 129, 131, 134, 141, 146, 140, 143, 145, 146, 155,
            152, 154, 156, 158, 155, 158, 160, 161, 4, 1, 3, 21, 12, 15, 15, 18, 21, 31, 24, 26, 42, 35, 37, 53, 46, 48,
            64, 57, 59, 75, 68, 70, 83, 78, 82, 85, 90, 92, 96, 103, 95, 107, 114, 106, 118, 125, 117, 129, 134, 136, 140,
            146, 139, 161, 152, 155, 155, 158, 161, 7, 1, 6, 12, 21, 10, 23, 24, 32, 34, 35, 43, 55, 46, 54, 56, 57, 65,
            67, 68, 76, 78, 83, 77, 93, 84, 92, 95, 103, 94, 106, 114, 105, 126, 117, 125, 137, 128, 136, 147, 139, 146,
            152, 161, 150, 1, 7, 0, 22, 10, 21, 23, 32, 33, 34, 43, 44, 46, 55, 45, 56, 65, 66, 67, 76, 77, 84, 93, 83,
            94, 103, 104, 105, 114, 115, 117, 126, 116, 128, 137, 127, 139, 147, 138, 149, 150, 161, 22, 7, 9, 10, 22, 9,
            137, 23, 33, 126, 34, 44, 115, 45, 55, 104, 66, 94, 93, 67, 77, 83, 93, 77, 115, 55, 105, 33, 127, 137, 162,
            138, 149, 138, 147, 149, 149, 161, 162, 7, 22, 0, 0, 137, 162, 66, 104, 56, 94, 67, 93, 45, 116, 44, 127, 34,
            126, 138, 162, 137, 23, 0, 22, 105, 56, 104, 67, 94, 66, 126, 44, 116, 137, 0, 23, 56, 105, 55, 116, 45, 115,
            127, 33, 34
        });
        // w786981228. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PierA=new Plan(177,177,177,new int[]{
            95432, -496, 95457, -445, 96636, -1035, 96693, -1111, 96712, -1194, 96702, -1277, 96649, -1335, 96572, -1361,
            96484, -1363, 95292, -793, 95322, -736, 92990, 569, 92418, -653, 92128, -1272, 88189, 570, 88497, 1230, 81636,
            4472, 82170, 5595, 89023, 2356, 90914, 6400, 89170, 7198, 89145, 7148, 87962, 7731, 87905, 7807, 87885, 7889,
            87895, 7973, 87949, 8032, 88025, 8058, 88113, 8061, 89309, 7496, 89278, 7439, 91030, 6647, 92734, 10291,
            91077, 11309, 91051, 11258, 89870, 11841, 89812, 11918, 89793, 12000, 89803, 12084, 89856, 12142, 89932,
            12169, 90020, 12171, 91216, 11607, 91185, 11550, 92853, 10545, 94592, 14263, 92984, 15359, 92959, 15309,
            91777, 15893, 91719, 15969, 91699, 16052, 91709, 16134, 91763, 16193, 91839, 16220, 91927, 16222, 93123,
            15658, 93092, 15601, 94711, 14517, 96446, 18228, 94773, 19511, 94747, 19461, 93565, 20045, 93508, 20121,
            93488, 20203, 93498, 20286, 93551, 20345, 93628, 20372, 93716, 20374, 94911, 19809, 94880, 19753, 96572,
            18496, 98284, 22158, 96653, 23581, 96627, 23531, 95445, 24115, 95388, 24190, 95368, 24273, 95378, 24356,
            95431, 24415, 95507, 24442, 95595, 24444, 96791, 23879, 96760, 23822, 98417, 22441, 99177, 24066, 99856,
            23747, 98444, 27682, 97517, 28166, 97459, 28241, 97439, 28325, 97449, 28407, 97502, 28467, 97579, 28493,
            97667, 28495, 98748, 27959, 98713, 27893, 100329, 23523, 102335, 22578, 104175, 24950, 104124, 24976, 104698,
            26162, 104774, 26221, 104856, 26241, 104939, 26231, 104999, 26179, 105026, 26103, 105029, 26014, 104473,
            24814, 104416, 24844, 102595, 22467, 103116, 22223, 102316, 20510, 104609, 19827, 104633, 19878, 105829,
            19322, 105889, 19248, 105909, 19166, 105902, 19083, 105850, 19022, 105774, 18994, 105686, 18990, 104478,
            19526, 104507, 19584, 102190, 20242, 100451, 16519, 102781, 15745, 102806, 15796, 104001, 15240, 104061,
            15166, 104082, 15084, 104074, 15000, 104022, 14940, 103947, 14912, 103858, 14908, 102650, 15444, 102680,
            15502, 100340, 16287, 98621, 12610, 100847, 11642, 100872, 11693, 102064, 11130, 102123, 11055, 102144, 10973,
            102136, 10889, 102083, 10829, 102008, 10801, 101919, 10798, 100714, 11342, 100744, 11400, 98500, 12352, 96770,
            8651, 99020, 7548, 99045, 7598, 100224, 7009, 100281, 6932, 100300, 6850, 100290, 6766, 100236, 6707, 100160,
            6682, 100072, 6679, 98879, 7251, 98910, 7308, 96663, 8423, 94931, 4720, 97121, 3455, 97148, 3505, 98326, 2916,
            98384, 2840, 98403, 2757, 98392, 2674, 98339, 2615, 98263, 2589, 98174, 2588, 96981, 3158, 97013, 3215, 94821,
            4486, 93113, 833
        },new int[]{
            0, 1, 2, 7, 3, 4, 4, 5, 6, 3, 7, 8, 8, 9, 10, 14, 12, 13, 12, 14, 15, 18, 16, 17, 20, 21, 22, 27, 23, 24, 24,
            25, 26, 23, 27, 28, 28, 29, 30, 33, 34, 35, 40, 36, 37, 37, 38, 39, 36, 40, 41, 41, 42, 43, 46, 47, 48, 53,
            49, 50, 50, 51, 52, 49, 53, 54, 54, 55, 56, 59, 60, 61, 66, 62, 63, 63, 64, 65, 62, 66, 67, 67, 68, 69, 72,
            73, 74, 79, 75, 76, 76, 77, 78, 75, 79, 80, 80, 81, 82, 83, 84, 85, 92, 88, 89, 91, 89, 90, 89, 91, 92, 86,
            93, 94, 98, 99, 100, 105, 101, 102, 102, 103, 104, 101, 105, 106, 106, 107, 108, 109, 110, 111, 112, 113, 114,
            119, 116, 118, 116, 117, 118, 115, 119, 120, 120, 121, 122, 125, 126, 127, 132, 129, 131, 129, 130, 131, 128,
            132, 133, 133, 134, 135, 138, 139, 140, 145, 141, 142, 142, 143, 144, 141, 145, 146, 146, 147, 148, 151, 152,
            153, 158, 154, 155, 155, 156, 157, 154, 158, 159, 159, 160, 161, 164, 165, 166, 171, 167, 168, 168, 169, 170,
            167, 171, 172, 172, 173, 174, 3, 8, 2, 7, 4, 6, 0, 11, 176, 18, 12, 15, 16, 18, 15, 23, 28, 22, 27, 24, 26,
            36, 41, 35, 40, 37, 39, 33, 44, 32, 49, 54, 48, 53, 50, 52, 46, 57, 45, 62, 67, 61, 66, 63, 65, 59, 70, 58,
            75, 80, 74, 79, 76, 78, 72, 82, 83, 93, 88, 92, 88, 93, 87, 101, 106, 100, 105, 102, 104, 98, 109, 97, 115,
            120, 114, 119, 115, 116, 114, 122, 112, 128, 133, 127, 132, 128, 129, 127, 135, 125, 141, 146, 140, 145, 142,
            144, 154, 159, 153, 158, 155, 157, 167, 172, 166, 171, 168, 170, 164, 175, 163, 10, 2, 8, 12, 18, 11, 30, 22,
            28, 22, 30, 20, 43, 35, 41, 56, 48, 54, 69, 61, 67, 82, 74, 80, 93, 86, 87, 108, 100, 106, 122, 114, 120, 135,
            127, 133, 148, 140, 146, 140, 148, 138, 161, 153, 159, 153, 161, 151, 174, 166, 172, 2, 10, 0, 176, 18, 19,
            20, 30, 19, 35, 43, 33, 48, 56, 46, 61, 69, 59, 74, 82, 72, 86, 94, 95, 100, 108, 98, 112, 122, 111, 125, 135,
            124, 138, 148, 137, 162, 151, 161, 166, 174, 164, 11, 0, 10, 19, 30, 31, 44, 33, 43, 57, 46, 56, 70, 59, 69,
            71, 72, 83, 85, 86, 95, 109, 98, 108, 111, 122, 123, 124, 135, 136, 137, 148, 149, 151, 162, 150, 175, 164,
            174, 18, 176, 11, 150, 32, 44, 137, 45, 57, 111, 71, 96, 96, 83, 85, 85, 95, 96, 97, 109, 111, 58, 136, 57,
            45, 137, 149, 32, 150, 162, 19, 163, 175, 175, 176, 19, 149, 44, 45, 83, 96, 71, 96, 97, 111, 31, 162, 163,
            163, 19, 31, 123, 71, 111, 71, 123, 70, 44, 149, 150, 162, 31, 32, 124, 70, 123, 137, 57, 136, 70, 124, 58,
            136, 58, 124
        });
        // w998264000. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Junction=new Plan(21,21,21,new int[]{
            43169, 20275, 42668, 20581, 41611, 18928, 40178, 19747, 40045, 19814, 40345, 20463, 40615, 21064, 37961,
            22312, 38428, 23301, 39167, 24861, 39590, 24706, 39789, 25117, 41012, 24606, 40757, 24106, 42002, 23506,
            43870, 23995, 44258, 24606, 43494, 24983, 43886, 25808, 44727, 25435, 45903, 24742
        },new int[]{
            5, 2, 3, 3, 4, 5, 6, 7, 8, 8, 9, 10, 13, 11, 12, 16, 17, 18, 16, 19, 20, 15, 0, 1, 2, 5, 1, 13, 8, 10, 11, 13,
            10, 19, 16, 18, 6, 1, 5, 8, 13, 6, 15, 16, 20, 14, 1, 6, 6, 13, 14, 0, 15, 20, 1, 14, 15
        });
        // w998264002. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Offices=new Plan(14,14,14,new int[]{
            51007, 11421, 50451, 10453, 51016, 10098, 50634, 9475, 50062, 9842, 49651, 9175, 50463, 8674, 50237, 8324,
            49727, 8406, 48689, 8490, 47494, 9219, 47794, 9775, 45237, 11343, 46882, 14022
        },new int[]{
            4, 2, 3, 8, 6, 7, 11, 9, 10, 11, 12, 13, 11, 0, 1, 2, 4, 1, 6, 8, 5, 5, 9, 11, 0, 11, 13, 9, 5, 8, 11, 1, 4,
            4, 5, 11
        });
        // w998264003. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan WestArc=new Plan(19,19,19,new int[]{
            41045, 16568, 42485, 16928, 43313, 13388, 43580, 13455, 44883, 8207, 43702, 7923, 42285, 7513, 40432, 6587,
            38906, 5610, 37332, 4461, 37161, 4343, 34020, 8663, 34175, 8786, 33341, 9998, 35965, 11854, 34831, 13688,
            35798, 14322, 37506, 15237, 39685, 16143
        },new int[]{
            0, 1, 2, 2, 3, 4, 11, 9, 10, 9, 11, 12, 12, 13, 14, 14, 15, 16, 2, 17, 18, 18, 0, 2, 2, 4, 5, 9, 12, 8, 17,
            14, 16, 6, 2, 5, 14, 8, 12, 17, 2, 14, 14, 2, 6, 8, 14, 7, 7, 14, 6
        });
        // w998264001. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan EastCheck=new Plan(14,14,14,new int[]{
            75978, 3082, 71542, -3828, 68312, -1816, 66262, -539, 64054, 836, 60468, 3071, 58846, 4082, 57212, 5099,
            58154, 6575, 60079, 9753, 59912, 9839, 61291, 12177, 62758, 11265, 65931, 9373
        },new int[]{
            0, 1, 2, 13, 4, 5, 6, 7, 8, 9, 10, 11, 3, 13, 0, 0, 2, 3, 8, 5, 6, 5, 8, 9, 9, 11, 12, 4, 13, 3, 13, 5, 9, 13,
            9, 12
        });
        // w33322812. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Station=new Plan(7,7,7,new int[]{
            34763, -9384, 35849, -8602, 36888, -10044, 38331, -12047, 54979, -35154, 52863, -36679, 33733, -10127
        },new int[]{
            0, 1, 2, 3, 4, 5, 2, 6, 0, 6, 2, 3, 6, 3, 5
        });
        // w33322805. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkA=new Plan(37,37,37,new int[]{
            61718, -16098, 61894, -15968, 64599, -13972, 65157, -14728, 65437, -15107, 71517, -23348, 71031, -23706,
            71167, -23890, 71453, -24278, 71667, -24663, 71667, -25092, 71580, -25443, 71316, -25735, 70926, -25871,
            70537, -25881, 70196, -25725, 69876, -25443, 69456, -24872, 69011, -25201, 68102, -23970, 67667, -24292,
            68150, -24945, 68365, -25258, 68414, -25647, 68287, -26095, 68072, -26388, 67693, -26523, 67215, -26476,
            66855, -26349, 66578, -26106, 66236, -25644, 66119, -25485, 65654, -25828, 62937, -22148, 62714, -21844,
            62315, -21304, 59617, -17648
        },new int[]{
            3, 1, 2, 19, 5, 6, 13, 15, 10, 8, 9, 10, 10, 11, 12, 15, 13, 14, 8, 16, 7, 17, 18, 19, 23, 21, 22, 27, 23, 24,
            24, 25, 26, 21, 27, 28, 21, 29, 30, 31, 32, 33, 0, 35, 36, 4, 1, 3, 5, 19, 4, 10, 15, 8, 13, 10, 12, 7, 17, 6,
            23, 27, 21, 27, 24, 26, 20, 30, 31, 35, 4, 34, 1, 35, 0, 35, 1, 4, 16, 8, 15, 29, 21, 28, 4, 33, 34, 17, 7,
            16, 21, 30, 20, 19, 6, 17, 33, 20, 31, 33, 4, 19, 33, 19, 20
        });
        // w33322808. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkB=new Plan(18,18,18,new int[]{
            54434, -3424, 57693, -7915, 57267, -8224, 57570, -8641, 57880, -9069, 58295, -8768, 60804, -12225, 61054,
            -12571, 61596, -13318, 57803, -16069, 55025, -12239, 54958, -12146, 54761, -11876, 54146, -11027, 54067,
            -10918, 53989, -10811, 53860, -10634, 50631, -6182
        },new int[]{
            0, 1, 2, 12, 4, 11, 4, 5, 6, 7, 8, 9, 4, 10, 11, 4, 13, 3, 17, 2, 16, 2, 17, 0, 9, 6, 7, 6, 9, 10, 15, 2, 14,
            16, 2, 15, 10, 4, 6, 3, 14, 2, 13, 4, 12, 14, 3, 13
        });
        // w33322803. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkC=new Plan(14,14,14,new int[]{
            49403, -7039, 52641, -11495, 52835, -11763, 52928, -11891, 53555, -12754, 53726, -12991, 53801, -13093, 56586,
            -16926, 52830, -19442, 49645, -14978, 49983, -14717, 49378, -13897, 48982, -14170, 45741, -9591
        },new int[]{
            11, 1, 2, 10, 4, 5, 8, 6, 7, 10, 8, 9, 11, 12, 13, 11, 0, 1, 4, 10, 3, 8, 10, 6, 0, 11, 13, 6, 10, 5, 3, 11,
            2, 11, 3, 10
        });
        // w33322802. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkD=new Plan(9,9,9,new int[]{
            40593, -5296, 41152, -4887, 44456, -9409, 44089, -9677, 44703, -10518, 45042, -10271, 48316, -14752, 44592,
            -17472, 37401, -7628
        },new int[]{
            3, 1, 2, 4, 5, 6, 3, 7, 8, 1, 3, 0, 7, 4, 6, 0, 3, 8, 7, 3, 4
        });
        // w632896317. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan EastHotel=new Plan(19,19,19,new int[]{
            49443, -758, 49814, -864, 50135, -1080, 50373, -1383, 50507, -1746, 50521, -2132, 50415, -2503, 50200, -2823,
            49858, -3082, 49449, -3208, 49021, -3187, 48626, -3020, 48311, -2729, 48117, -2347, 48063, -1921, 48159,
            -1504, 48391, -1144, 48694, -906, 49058, -773
        },new int[]{
            18, 1, 2, 5, 3, 4, 3, 5, 6, 9, 7, 8, 2, 13, 15, 13, 11, 12, 15, 13, 14, 17, 15, 16, 15, 17, 18, 1, 18, 0, 7,
            3, 6, 13, 7, 9, 9, 11, 13, 2, 15, 18, 3, 7, 2, 11, 9, 10, 13, 2, 7
        });
        // w221348912. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan InnerPark=new Plan(8,8,8,new int[]{
            46403, -2464, 46993, -3350, 46593, -5536, 45693, -6156, 43520, -5758, 42882, -4876, 43285, -2676, 44170, -2054
        },new int[]{
            4, 1, 2, 2, 3, 4, 4, 5, 6, 1, 7, 0, 6, 1, 4, 1, 6, 7
        });
        // w634135619. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Shop=new Plan(23,23,23,new int[]{
            -3195, -7743, -3822, -7916, -9276, -9276, -11312, -9783, -12725, -10135, -12837, -9662, -13033, -8923, -13290,
            -7879, -13496, -7065, -13260, -7013, -12226, -6743, -11228, -6495, -10226, -6231, -9185, -5981, -8900, -5910,
            -8841, -6145, -8268, -6001, -8304, -5859, -5175, -5073, -4757, -6736, -3914, -6525, -3526, -6427, -3479, -6613
        },new int[]{
            19, 1, 2, 3, 4, 5, 10, 7, 9, 7, 8, 9, 3, 10, 11, 15, 12, 13, 13, 14, 15, 16, 17, 18, 20, 21, 22, 1, 22, 0, 6,
            3, 5, 10, 6, 7, 2, 11, 12, 16, 18, 19, 1, 20, 22, 11, 2, 3, 10, 3, 6, 2, 16, 19, 20, 1, 19, 2, 12, 15, 16, 2,
            15
        });
        // w634135621. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan WestShop=new Plan(8,8,8,new int[]{
            16359, -4744, 16612, -5102, 18390, -7478, 13312, -11182, 10760, -7682, 11766, -6949, 12320, -7707, 15071,
            -5719
        },new int[]{
            7, 3, 6, 6, 4, 5, 7, 0, 1, 4, 6, 3, 2, 7, 1, 3, 7, 2
        });
        // w1084436637. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Skywalk=new Plan(43,43,43,new int[]{
            53655, -10788, 53860, -10634, 53989, -10811, 54146, -11027, 53920, -11184, 54542, -12032, 54761, -11876,
            55025, -12239, 54821, -12404, 61641, -21771, 62315, -21304, 62937, -22148, 62295, -22637, 68043, -32014,
            68209, -31905, 68565, -32401, 68405, -32485, 68535, -32635, 67810, -33162, 67692, -33038, 67567, -33146,
            67190, -32650, 67355, -32510, 61666, -23122, 61576, -23189, 61449, -23283, 61076, -22755, 61242, -22620,
            59942, -20819, 59679, -20455, 54172, -12824, 53801, -13093, 53555, -12754, 53902, -12483, 53251, -11644,
            52928, -11891, 52641, -11495, 53008, -11252, 49246, -6091, 49385, -6060, 49639, -5934, 49839, -5733, 49915,
            -5608
        },new int[]{
            0, 1, 2, 2, 3, 4, 5, 6, 7, 12, 10, 11, 16, 14, 15, 16, 17, 18, 19, 20, 21, 26, 24, 25, 24, 26, 27, 8, 30, 5,
            33, 31, 32, 34, 35, 36, 37, 38, 39, 41, 42, 0, 0, 2, 4, 5, 7, 8, 10, 12, 9, 14, 16, 13, 16, 18, 19, 19, 21,
            22, 24, 27, 23, 30, 8, 29, 31, 33, 30, 34, 36, 37, 37, 39, 40, 40, 41, 0, 12, 27, 9, 16, 22, 13, 22, 16, 19,
            27, 12, 23, 9, 27, 28, 4, 34, 37, 37, 40, 0, 29, 9, 28, 23, 13, 22, 34, 4, 33, 37, 0, 4, 13, 23, 12, 5, 33, 4,
            9, 29, 8, 33, 5, 30
        });
        // w1083589475. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk75=new Plan(24,24,24,new int[]{
            46544, -384, 46455, -583, 46418, -638, 46218, -838, 45965, -964, 45826, -995, 45665, -1002, 45506, -980,
            45354, -928, 45150, -803, 44959, -580, 44864, -361, 44833, -128, 44864, 106, 44957, 322, 45105, 506, 45349,
            671, 45635, 744, 45777, 744, 46019, 689, 46236, 569, 46411, 393, 46528, 175, 46582, -103
        },new int[]{
            0, 1, 2, 8, 3, 4, 4, 5, 6, 6, 7, 8, 8, 9, 10, 10, 11, 12, 12, 13, 14, 17, 15, 16, 15, 18, 19, 22, 19, 20, 20,
            21, 22, 22, 23, 0, 19, 2, 3, 4, 6, 8, 19, 10, 12, 15, 12, 14, 18, 15, 17, 2, 22, 0, 10, 3, 8, 19, 12, 15, 22,
            2, 19, 10, 19, 3
        });
        // w1083589476. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk76=new Plan(24,24,24,new int[]{
            53750, -776, 53639, -1003, 53468, -1188, 53251, -1317, 53006, -1378, 52753, -1367, 52616, -1329, 52361, -1182,
            52169, -959, 52122, -872, 52087, -779, 52062, -685, 52051, -390, 52139, -109, 52286, 98, 52487, 254, 52723,
            346, 52977, 366, 53127, 342, 53387, 231, 53599, 42, 53661, -46, 53762, -277, 53793, -527
        },new int[]{
            0, 1, 2, 2, 3, 4, 7, 5, 6, 10, 7, 8, 8, 9, 10, 13, 11, 12, 15, 13, 14, 18, 15, 16, 16, 17, 18, 21, 19, 20, 0,
            21, 22, 22, 23, 0, 0, 2, 4, 7, 4, 5, 0, 10, 11, 11, 13, 15, 19, 21, 18, 18, 21, 0, 10, 4, 7, 15, 18, 11, 11,
            18, 0, 4, 10, 0
        });
        // w1083589477. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk77=new Plan(24,24,24,new int[]{
            49988, -5384, 49915, -5608, 49839, -5733, 49639, -5934, 49385, -6060, 49246, -6091, 48990, -6088, 48746,
            -6011, 48534, -5868, 48374, -5669, 48277, -5431, 48254, -5176, 48305, -4926, 48427, -4700, 48525, -4590,
            48769, -4426, 49009, -4358, 49174, -4350, 49337, -4374, 49597, -4486, 49711, -4571, 49851, -4731, 49949,
            -4921, 49999, -5151
        },new int[]{
            0, 1, 2, 2, 3, 4, 4, 5, 6, 9, 7, 8, 11, 9, 10, 14, 11, 12, 12, 13, 14, 14, 15, 16, 16, 17, 18, 21, 19, 20, 23,
            21, 22, 2, 23, 0, 23, 7, 16, 7, 4, 6, 7, 11, 16, 11, 14, 16, 19, 16, 18, 19, 21, 23, 11, 7, 9, 7, 23, 4, 4,
            23, 2, 23, 16, 19
        });
        // w1083589478. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk78=new Plan(10,10,10,new int[]{
            44959, -580, 45150, -803, 45354, -928, 35154, -8320, 35112, -8163, 34973, -7917, 34761, -7728, 39501, -4208,
            40093, -3810, 44864, -361
        },new int[]{
            8, 2, 3, 5, 6, 7, 8, 9, 0, 7, 3, 4, 4, 5, 7, 1, 8, 0, 2, 8, 1, 3, 7, 8
        });
        // w1083589480. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk80=new Plan(10,10,10,new int[]{
            49189, 40, 50268, -14, 52139, -109, 52051, -390, 52062, -685, 52087, -779, 46455, -583, 46544, -384, 46582,
            -103, 46528, 175
        },new int[]{
            3, 1, 2, 0, 5, 6, 8, 9, 0, 4, 1, 3, 5, 1, 4, 7, 8, 0, 5, 0, 1, 6, 7, 0
        });
        // w1083589481. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk81=new Plan(9,9,9,new int[]{
            49009, -4358, 48769, -4426, 48525, -4590, 48427, -4700, 45826, -995, 45965, -964, 46218, -838, 46418, -638,
            46455, -583
        },new int[]{
            5, 3, 4, 7, 8, 0, 3, 5, 2, 1, 7, 0, 6, 2, 5, 7, 1, 6, 2, 6, 1
        });
        // w1083589482. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk82=new Plan(10,10,10,new int[]{
            52169, -959, 52361, -1182, 52616, -1329, 52753, -1367, 49949, -4921, 49851, -4731, 49711, -4571, 49597, -4486,
            49337, -4374, 52122, -872
        },new int[]{
            5, 3, 4, 0, 8, 9, 3, 5, 2, 8, 0, 7, 6, 2, 5, 1, 7, 0, 2, 6, 1, 7, 1, 6
        });
        // w1083589483. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk83=new Plan(7,7,7,new int[]{
            53599, 42, 53387, 231, 53127, 342, 52977, 366, 55948, 5141, 56547, 4728, 53661, -46
        },new int[]{
            2, 3, 4, 0, 5, 6, 1, 2, 4, 1, 5, 0, 5, 1, 4
        });
        // w1083589484. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk84=new Plan(7,7,7,new int[]{
            45635, 744, 45349, 671, 45105, 506, 42418, 5942, 42819, 6140, 43177, 6279, 45777, 744
        },new int[]{
            1, 2, 3, 1, 5, 0, 5, 6, 0, 4, 1, 3, 5, 1, 4
        });
        static readonly Plan[] Footprints={
            PierB, PierD, Remote, Three, Five, One, Agora, Strip, Gallery, Joint, OceanHall, PierE, PierA, Junction,
            Offices, WestArc, EastCheck, Station, ParkA, ParkB, ParkC, ParkD, EastHotel, InnerPark, Shop, WestShop,
            Skywalk, Walk75, Walk76, Walk77, Walk78, Walk80, Walk81, Walk82, Walk83, Walk84
        };
    }
}
