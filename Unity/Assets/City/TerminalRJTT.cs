using UnityEngine;

namespace ReCivil
{
    // Haneda, in a survey frame rotated 30 degrees from local east. Metres above the apron.
    // See docs/haneda.md for the construction photographs and attribution of the plan data.
    public sealed class TerminalRJTT : Form
    {
        public const double Lat=35.5507798, Lon=139.7826645;
        const float Axis=.523598776f;
        const int Pearl=0xdee0dc, Aluminium=0xbec7ca, Seam=0x8b989f, Charcoal=0x42545d;
        const int Pane=0x597888, Blue=0x68939f, Smoke=0x405662, Concrete=0x979c9b;
        const int Snow=0xeaeae6, Jade=0x759a9d, Apricot=0xc29b74, Wine=0x9f4545;
        readonly bool high;
        TerminalRJTT(Batch target,Vector3 p,float yaw,bool detail):base(target,p,yaw+Axis){high=detail;}

        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var h=new TerminalRJTT(target,origin,radians,detail);
            h.West();
            h.East();
            h.International();
            h.Interchange();
            h.Gates();
        }

        // Mitered centreline sections. The underside stays closed where service vehicles
        // pass under the floor. Side returns are independent of the upper glazing line.
        static Vector3 At(float[] path,int k)=>V(path[k],0,path[k+1]);
        static Vector3 Right(Vector3 v)=>V(v.z,0,-v.x).normalized;
        static Vector3 Side(float[] path,int k)
        {
            Vector3 a=At(path,k);
            if(k==0)return Right(At(path,2)-a);
            if(k==path.Length-2)return Right(a-At(path,k-2));
            Vector3 p=Right(a-At(path,k-2)),q=Right(At(path,k+2)-a);
            return (p+q)/Mathf.Max(1.04f,1+Vector3.Dot(p,q));
        }
        static Vector3 Y(float h)=>V(0,h,0);
        void Course(float[] path,float w,float lo,float hi,int col,int kind,bool roof=true,bool baseFace=false,float offset=0)
        {
            Vector3 a=At(path,0),u=Side(path,0);
            Vector3 l=a+u*(offset-w*.5f),r=a+u*(offset+w*.5f),b=Y(lo),t=Y(hi);
            Quad(r+b,l+b,l+t,r+t,col,kind);
            for(int k=2;k<path.Length;k+=2){
                a=At(path,k);u=Side(path,k);
                Vector3 p=a+u*(offset-w*.5f),q=a+u*(offset+w*.5f);
                Quad(l+b,p+b,p+t,l+t,col,kind);
                Quad(q+b,r+b,r+t,q+t,col,kind);
                if(roof)Quad(l+t,p+t,q+t,r+t,col,kind);
                if(baseFace)Quad(r+b,q+b,p+b,l+b,Seam,41);
                l=p;r=q;
            }
            Quad(l+b,r+b,r+t,l+t,col,kind);
        }

        // Recessed window ribbons and stepped service levels. Most of the northern
        // domestic link is raised, unlike the original loading halls.
        void Pier(float w,float h,int skin,float baseY,params float[] path)
        {
            int metal=skin==1?Pearl:(skin==2?Aluminium:0xd1dbdd);
            int glass=skin==1?Smoke:(skin==2?Blue:Pane);
            float sill=Mathf.Max(baseY+.72f,5.55f),band=h-1.45f;
            Course(path,w-.6f,baseY,sill,Concrete,43,false,baseY>0);
            Course(path,w,sill,band,glass,16,false);
            Course(path,w+1.6f,band,h,metal,40,true,high);
            if(!high)return;
            Course(path,w+1.15f,sill-.38f,sill+.38f,metal,41,true,true);
            if(h-sill>6)Course(path,w+.86f,sill+3,sill+4.5f,metal,41,true,true);
            for(int j=2;j<path.Length;j+=2){
                Vector3 a=At(path,j-2),b=At(path,j),s=Right(b-a);
                int n=Mathf.FloorToInt((b-a).magnitude/12);
                for(int i=0;i<n;i++){
                    Vector3 p=Vector3.Lerp(a,b,(i+.5f)/n);
                    foreach(int d in Both){
                        Vector3 v=p+s*(d*w*.5f);
                        Beam(v+Y(sill),v+Y(band),.22f,metal,41,4);
                    }
                }
                if(baseY>0){
                    n=Mathf.Max(1,Mathf.CeilToInt((b-a).magnitude/25));
                    for(int i=0;i<n;i++){
                        Vector3 p=Vector3.Lerp(a,b,(i+.5f)/n);
                        foreach(int d in Both){
                            Vector3 v=p+s*(d*w*.3f);
                            Beam(v-Y(3),v+Y(baseY+.2f),.64f,Concrete,43,6);
                        }
                    }
                }
                if((b-a).magnitude<40 || w<20)continue;
                n=Mathf.FloorToInt((b-a).magnitude/37);
                float rot=Mathf.Atan2(b.z-a.z,b.x-a.x);
                for(int i=0;i<n;i++){
                    Vector3 p=Vector3.Lerp(a,b,(i+.5f)/n)+s*(w*.16f);
                    Box(11,4.8f,h-.1f,h+1.2f,Seam,40,p.x,p.z,rot);
                    Box(10,3.9f,h+1.2f,h+1.44f,Charcoal,40,p.x,p.z,rot);
                    if(i%3==1)Box(5,4,h+1.35f,h+2.85f,Aluminium,40,p.x,p.z,rot);
                }
            }
        }

        static readonly int[] Both={-1,1};

        // Projecting ledges let upper floors cast a shadow on the curtain wall.
        void Floors(float x,float z,float w,float d,float bottom,float top,int levels,int glass,int metal)
        {
            Box(w,d,bottom,top,glass,16,x,z);
            int stride=high?1:Mathf.Max(2,levels-1);
            for(int i=1;i<levels;i+=stride){
                float y=Mathf.Lerp(bottom,top,(float)i/levels);
                Box(w+1.38f,d+1.3f,y-1.55f,y+.26f,metal,41,x,z);
            }
            Box(w+2,d+1.8f,top-.55f,top+.55f,metal,40,x,z);
            if(!high)return;
            int n=Mathf.CeilToInt(d/8);
            for(int i=0;i<n;i++){
                float u=z+d*((i+.5f)/n-.5f);
                foreach(int k in Both)Box(.62f,.42f,bottom,top,Aluminium,41,x+k*w*.5f,u);
            }
        }

        // Built-up rectangular box girder between arbitrary 3D points, including
        // a closed soffit. Ends are normal to the horizontal projection of the run.
        void Girder(Vector3 a,Vector3 b,float w,float depth,int colour,int style)
        {
            Vector3 u=Right(b-a)*(w*.5f),d=Y(depth);
            Quad(a-u,b-u,b+u,a+u,colour,style);
            Quad(a+u-d,b+u-d,b-u-d,a-u-d,colour,style);
            Quad(a-u-d,b-u-d,b-u,a-u,colour,style);
            Quad(b+u-d,a+u-d,a+u,b+u,colour,style);
            Quad(a+u-d,a-u-d,a-u,a+u,colour,style);
            Quad(b-u-d,b+u-d,b+u,b-u,colour,style);
        }

        void West()
        {
            // Big Bird's west apron has two projecting, chamfered gate courts.
            Pier(38,14.8f,1,-4,-14,-655,-14,151);
            Pier(33,13.5f,1,-4,-98,-649,52,-649);
            Pier(24,12.8f,1,-4,-17,-609,-65,-609,-91,-635);
            Floors(-53,-249,42,74,-4,12,3,Pane,Aluminium);
            Pier(31,15.4f,1,-4,-24,-288,-54,-288,-82,-257,-82,-242,-53,-209,-24,-209);
            Pier(34,14.4f,1,-4,-19,115,-56,115,-83,140,-83,150);
            Pier(32,13.9f,1,-4,-98,151,52,151);
            Pier(11,11.2f,1,5.4f,23,161,23,336,1,378,1,396);
            Pier(24,12.3f,1,-3,-2,378,-2,704);
            Pier(12,11.7f,1,5.4f,-8,692,-8,755,-26,765);
            // The new north satellite has an exposed timber soffit and dark glazing.
            Course(new float[]{-15,386,-15,702},3.6f,11.25f,12.46f,Pearl,41,true,true);
            if(high)for(int i=0;i<88;i++){
                float z=388+3.58f*i;
                Box(3.5f,.32f,10.59f,11.48f,Apricot,40,-15.3f,z);
                if(i%4==2)Beam(V(-15,5.7f,z),V(-16.2f,11.5f,z),.21f,Charcoal,42,4);
            }

            // Observation terraces step down to horizontal metal ribbons on the apron.
            Floors(4,-249,75,518,-4,21,5,Smoke,Pearl);
            Floors(2,-249,61,491,20.5f,27.5f,2,Pane,Aluminium);
            Floors(-4,-249,57,135,27.5f,33.2f,2,Pane,Pearl);
            Box(42,106,33,34.4f,Seam,40,-7,-249);
            Box(29,61,34.4f,36.2f,Aluminium,40,-7,-249);
            foreach(int sign in Both){
                float z=-249+sign*32;
                Box(22,24,19,34.7f,Aluminium,40,28,z);
                // Curled silver head over each flanking tower.
                int n=high?10:4;
                for(int j=0;j<n;j++){
                    float a=j*Mathf.PI/n,b=(j+1)*Mathf.PI/n;
                    Girder(V(28-11*Mathf.Cos(a),35.4f+4*Mathf.Sin(a),z),
                           V(28-11*Mathf.Cos(b),35.4f+4*Mathf.Sin(b),z),24.2f,.9f,Pearl,41);
                }
                float end=-249+sign*187;
                Box(33,112,27.6f,29.4f,Aluminium,40,3,end);
                Box(23,48,29.4f,31.4f,Seam,40,4,end);
                if(!high)continue;
                for(int i=0;i<12;i++){
                    float p=-249+sign*(72+14.7f*i);
                    Drum(12,3.5f,2.9f,28,30.1f,Aluminium,41,18,p,1.22f);
                    Drum(12,2.7f,2.5f,30.1f,30.55f,Blue,18,18,p,1.21f);
                    Box(7,9.8f,27.7f,29.3f,Seam,40,-18,p);
                    Box(6.6f,8.9f,29.3f,29.6f,Charcoal,40,-18,p);
                }
                for(int j=0;j<3;j++)Beam(V(28,38,z-7+7*j),V(28,41.5f+j,z-7+7*j),.13f,Seam,41,4);
                // The roof terrace has an open rail and an inset public viewing edge.
                Box(.38f,171,28.05f,29.5f,Pane,18,-28.8f,-249+sign*155);
                Box(.5f,171,29.5f,29.67f,Snow,41,-28.8f,-249+sign*155);
            }

            // Central entrance fan. Four sloping panes turn up into the glazed spine.
            Girder(V(29,32.5f,-249),V(48.2f,17.6f,-249),41,1.1f,Blue,18);
            Girder(V(38.8f,25.4f,-249),V(48.55f,17.8f,-249),85,.88f,Pane,18);
            Girder(V(42,16.7f,-249),V(48.7f,18.05f,-249),83,.7f,Blue,18);
            if(high){
                for(int i=-16;i<=16;i++){
                    float z=-249+2.52f*i;
                    Beam(V(48.6f,18.19f,z),V(39,25.73f,z),.115f,Pearl,42,4);
                    if(Mathf.Abs(i)<9)Beam(V(39,25.7f,z),V(29,33.17f,z),.115f,Pearl,42,4);
                }
                for(int j=0;j<6;j++){
                    float x=39+1.9f*j;
                    Box(.19f,84,25.4f-1.46f*j,25.75f-1.46f*j,Pearl,41,x,-249);
                }
                for(int i=-3;i<=3;i++){
                    Vector3 toe=V(44.1f,12.5f,-249+i*11);
                    foreach(int k in Both)Beam(toe,V(48.4f,17.5f,toe.z+5*k),.22f,Snow,42,5);
                }
            }
            foreach(int k in Both){
                float z=-249+k*151;
                Girder(V(41.4f,13.2f,z),V(47.7f,14.35f,z),211,.64f,Pearl,41);
                if(high)for(int i=0;i<17;i++){
                    float p=z-100+12.5f*i;
                    Beam(V(41.8f,10.3f,p),V(47.4f,14,p),.24f,Snow,42,5);
                }
            }
        }

        // Terminal 2. The drum is wider at the foot and flies above the kerbside.
        void East()
        {
            Pier(16,12.6f,2,-4,521,-14,521,116,516,163,513,441,490,522,490,687);
            Pier(36,15.5f,2,-4,505,169,724,169);
            Pier(35,15.3f,2,-4,512,112,566,166);
            Pier(23,12.5f,2,-4,700,174,736,174,752,187);
            Pier(26,15.2f,2,-4,515,-506,515,-571,573,-628);
            Pier(36,14.5f,2,-4,388,-635,724,-635);
            Pier(17,11.9f,2,-4,701,-630,741,-634,767,-614);
            Pier(37,13.2f,2,-4,458,-550,458,-579,392,-648);
            Floors(403,-665,72,50,-4,20,4,Pane,Pearl);
            Floors(475,15,25,57,-4,18,4,Pane,Aluminium);
            Floors(485,-286,79,556,-4,19,4,Blue,Pearl);
            // The fan-shaped hotel shoulders and two smaller lift cores flank the drum.
            Floors(480,-46,53,77,19,32,4,Pane,Pearl);
            Floors(482,-100,38,34,19,27,2,Pane,Aluminium);
            Floors(473,-334,41,49,19,27,2,Pane,Aluminium);
            Floors(476,-539,43,51,19,24,2,Pane,Aluminium);
            foreach(int k in Both)DomesticRoof(-249+k*86,126);
            Drum(high?42:16,27.5f,21.3f,4,29,Blue,18,469,-249,.93f);
            Drum(high?42:16,21.4f,26.1f,29,30.8f,Aluminium,42,469,-249,.93f);
            Drum(high?42:16,26.3f,26.5f,30.8f,31.4f,Pearl,41,469,-249,.93f);
            Drum(high?32:12,11,10.5f,31.4f,32.3f,Pane,18,469,-249);
            if(high){
                for(int i=0;i<18;i++){
                    float a=1.6f+.178f*i;
                    Beam(V(469+27.56f*Mathf.Cos(a),4,-249+25.65f*Mathf.Sin(a)),
                         V(469+21.52f*Mathf.Cos(a),29,-249+19.96f*Mathf.Sin(a)),.155f,Seam,41,5);
                }
                for(int i=1;i<5;i++){
                    float r=27.64f-1.25f*i;
                    Drum(42,r,r,4.12f+5*i,4.33f+5*i,Seam,41,469,-249,.93f);
                }
            }
            // Five linked ETFE shell bays over the southern international check-in.
            for(int j=0;j<5;j++)Shell(-517+j*28);
            if(high)for(int j=0;j<=5;j++){
                float z=-517+28*j;
                foreach(int d in Both){
                    Vector3 a=V(444,11,z+d*8),b=V(444,22,z);
                    Beam(a,b,1.26f,Pearl,42,5);
                }
            }
            Wave(-553,-276,14);
            Wave(-221,-11,11);
        }

        void DomesticRoof(float z,float depth)
        {
            // Shallow convex steel shell with continuous radial roof lights.
            int n=high?24:8;
            for(int i=0;i<n;i++){
                float u=(float)i/n,v=(float)(i+1)/n;
                Vector3 a=V(451+69*u,20+7.7f*Mathf.Sin(u*Mathf.PI),z);
                Vector3 b=V(451+69*v,20+7.7f*Mathf.Sin(v*Mathf.PI),z);
                if(high)Girder(a,b,depth,1.26f,Aluminium,40);
                else{
                    Vector3 v1=V(0,0,depth*.5f);
                    Quad(a+v1,b+v1,b-v1,a-v1,Aluminium,40);
                }
                Vector3 f=V(0,0,depth*.5f);
                Quad(a+f-Y(a.y-19),b+f-Y(b.y-19),b+f,a+f,Pane,16);
                Quad(b-f-Y(b.y-19),a-f-Y(a.y-19),a-f,b-f,Pane,16);
                if(!high)continue;
                for(int j=0;j<7;j++){
                    Vector3 p=V(0,.16f,18*(j-3));
                    Quad(a+p+V(0,0,1),b+p+V(0,0,1),b+p-V(0,0,1),a+p-V(0,0,1),Blue,18);
                }
            }
        }

        // Cushions rise between steel saddles. The sloped triangular glazing at each
        // end follows the valley exactly, leaving room beneath the projecting arches.
        static Vector3 ShellPoint(float z,float u,float v)
        {
            float bow=Mathf.Sin(Mathf.PI*u),rib=Mathf.Sin(Mathf.PI*v);
            return V(444+74*u,21.5f+10.8f*bow+rib*(7.8f-4.7f*bow),z+28*v);
        }
        void Shell(float z)
        {
            int n=high?14:5,mv=high?12:5;
            for(int j=0;j<mv;j++){
                float v=(float)j/mv,q=(float)(j+1)/mv;
                for(int i=0;i<n;i++){
                    float u=(float)i/n,p=(float)(i+1)/n;
                    Vector3 a=ShellPoint(z,u,v),b=ShellPoint(z,u,q),c=ShellPoint(z,p,q),d=ShellPoint(z,p,v);
                    Quad(a,b,c,d,j==0||j==mv-1?0xc5cdd0:0xe6e8e8,41);
                    if(high && j==0)Beam(a,d,.32f,Aluminium,41,5);
                }
                foreach(int k in Both){
                    float end=k<0?0:1;
                    Vector3 a=ShellPoint(z,end,v),b=ShellPoint(z,end,q);
                    if(k>0){Vector3 t=a;a=b;b=t;}
                    Quad(a-Y(a.y-18.8f),b-Y(b.y-18.8f),b,a,Pane,16);
                    if(!high)continue;
                    Beam(a,b,.76f,Pearl,42,7);
                    if(j%3==1)Beam(a-Y(a.y-19),a,.18f,Aluminium,41,4);
                }
            }
            for(int i=0;i<n;i++){
                float u=(float)i/n,p=(float)(i+1)/n;
                foreach(int k in Both){
                    if((k<0 && z> -516)||(k>0 && z< -406))continue;
                    Vector3 a=ShellPoint(z,k>0?u:p,k>0?1:0),b=ShellPoint(z,k>0?p:u,k>0?1:0);
                    Quad(a-Y(a.y-18.9f),b-Y(b.y-18.9f),b,a,Aluminium,40);
                }
            }
            if(high)for(int j=0;j<3;j++){
                float y=20+j*2.25f;
                Box(1.9f,27-j*4,y,y+.69f,Pearl,41,444,z+14);
            }
        }

        void Wave(float lo,float hi,int waves)
        {
            int n=waves*(high?12:4);
            for(int j=0;j<n;j++){
                float u=(float)j/n,v=(float)(j+1)/n;
                Vector3 a=V(443,14.67f+1.18f*Mathf.Cos(2*Mathf.PI*waves*u),Mathf.Lerp(lo,hi,u));
                Vector3 b=V(443,14.67f+1.18f*Mathf.Cos(2*Mathf.PI*waves*v),Mathf.Lerp(lo,hi,v));
                if(!high){
                    Vector3 eave=V(4.31f,0,0);
                    Quad(a-eave,b-eave,b+eave,a+eave,Pearl,41);
                    Quad(a-eave-Y(.8f),b-eave-Y(.8f),b-eave,a-eave,Pearl,41);
                    continue;
                }
                Girder(a,b,8.6f,.58f,Pearl,41);
                if(high){
                    Vector3 f=V(-4.16f,-.49f,0);
                    Quad(b+f,a+f,a+f+V(7.5f,-.42f,0),b+f+V(7.5f,-.42f,0),Jade,42);
                    if(j%6==0)Beam(V(445.5f,11.2f,a.z),a+f,.18f,Aluminium,41,5);
                }
            }
        }

        // The glazed north and south end walls carry the suspended roof edge.
        // The roof light changes direction halfway through the check-in hall.
        static Vector3 Veil(float u,float z)
        {
            float bend=(u*2-1);
            float drop=8.65f*((float)System.Math.Cosh(1.29f*bend)-1);
            return V(-1476+134*u,27.8f+drop,z);
        }
        static float Slit(float z)=>.46f+.115f*Mathf.Sin((z-54)*.026f);
        static float VeilStation(int i,int n,float z)
        {
            int mid=n/2;
            if(i<=mid)return (Slit(z)-.021f)*i/mid;
            return Mathf.Lerp(Slit(z)+.021f,1,(float)(i-mid-1)/mid);
        }
        void VeilRoof()
        {
            int n=high?24:10,mz=high?27:10;
            for(int j=0;j<mz;j++){
                float z=-45+228f*j/mz,q=-45+228f*(j+1)/mz;
                for(int i=0;i<=n;i++){
                    Vector3 a=Veil(VeilStation(i,n,z),z),b=Veil(VeilStation(i,n,q),q);
                    Vector3 c=Veil(VeilStation(i+1,n,q),q),d=Veil(VeilStation(i+1,n,z),z);
                    Vector3 t=Y(1.38f);
                    bool glass=i==n/2;
                    Quad(a,b,c,d,glass?0x537784:0xd3dedd,glass?18:40);
                    if(i<2 || i>n-2 || j==0 || j==mz-1)
                        Quad(d-t,c-t,b-t,a-t,Pearl,41);
                    if(i==0)Quad(a-t,b-t,b,a,Jade,42);
                    if(i==n)Quad(c-t,d-t,d,c,Jade,42);
                    if(j==0)Quad(d-t,a-t,a,d,Jade,42);
                    if(j==mz-1)Quad(b-t,c-t,c,b,Jade,42);
                    if(high&&glass){
                        Beam(a,b,.22f,Aluminium,41,5);Beam(c,d,.22f,Aluminium,41,5);
                        Beam(a,d,.17f,Aluminium,41,4);
                    }
                }
            }
            // End panels are set back from the roof. Clip at the two vertical sides
            // to avoid enclosing any of the access road under the western overhang.
            foreach(int k in Both){
                float z=k<0?-36:175;
                for(int i=0;i<n;i++){
                    float u=.103f+.854f*i/n,v=.103f+.854f*(i+1)/n;
                    Vector3 a=Veil(k<0?v:u,z),b=Veil(k<0?u:v,z);
                    Quad(a-Y(a.y-18.8f),b-Y(b.y-18.8f),b-Y(.9f),a-Y(.9f),Blue,18);
                    if(high)Beam(a-Y(a.y-19),a-Y(1.3f),.16f,Aluminium,41,4);
                }
            }
            foreach(int d in Both){
                Vector3 v=Veil(d<0?.103f:.957f,0);
                float[] wall={v.x,-36,v.x,175};
                Course(wall,.44f,18.9f,v.y-1.04f,Blue,18);
                if(!high)continue;
                for(int j=0;j<20;j++){
                    Vector3 p=V(v.x+d*.3f,18.55f,-31+j*10.48f);
                    foreach(int k in Both)
                        Beam(p,V(v.x+d*.3f,v.y-1,p.z+k*4.5f),.32f,Pearl,42,5);
                }
            }
        }

        void International()
        {
            Pier(34,15.5f,3,-4,-1492,431,-986,431);
            Pier(34,14.4f,3,-4,-1336,420,-1335,171,-1337,-90);
            Pier(28,13.7f,3,-4,-1333,-73,-1333,-210,-1352,-259,-1352,-363);
            Pier(6.8f,10.5f,3,5.2f,-1355,-350,-1355,-411,-1317,-411);
            Pier(20,16.2f,3,-4,-1338,32,-1308,57,-1308,68,-1338,91);
            Floors(-1331,62,37,57,-4,17,3,Blue,Pearl);
            // The small south-facing satellite is elevated above a service route.
            Pier(11,12,3,5.2f,-1037,420,-1037,372);
            Pier(29,13,3,5.2f,-1068,370,-986,370);
            foreach(int k in Both)
                Pier(6,11.6f,3,5.2f,-1031+30*k,364,-1049+30*k,334);
            Floors(-1405,69.5f,114,211,-4,19.6f,4,Blue,Pearl);
            Floors(-1381,-45,50,24,-3,18.2f,3,Pane,Aluminium);
            Floors(-1370,263,29,163,-3,26.2f,7,0x637880,0xc5cece);
            if(high)for(int i=0;i<34;i++){
                float z=184+4.76f*i;
                Box(.9f,1.65f,1.2f,26,0xc2cccc,41,-1384.4f,z);
                if(i%5==0)Box(8,13,26.25f,27.4f,Seam,40,-1371,z);
            }
            VeilRoof();
            // Landside link over the kerb and the elevated Tokyo Monorail station.
            Pier(19,20.2f,3,9,-1454,44,-1483,44,-1488,68);
            Floors(-1488,111,21,103,7,20,3,Blue,Aluminium);
            if(high)for(int i=0;i<6;i++)Box(3,4,-3,7.08f,Concrete,43,-1492,66+i*18);
            float[] rail=Rail;
            Course(rail,19,8.8f,10.4f,Concrete,43,true,true);
            Course(rail,18.6f,10.4f,16.4f,Pane,18,false);
            Course(rail,20.5f,16.4f,17.5f,Aluminium,40,true,true);
            if(high)for(int i=0;i<7;i++){
                float z=-89+19*i;
                Box(2.5f,2.9f,-4,9,Concrete,43,-1486,z);
                Box(13,3.1f,7.2f,9.3f,Concrete,43,-1486,z);
                Box(19.8f,.47f,10.4f,16.5f,Pearl,41,-1486,z);
            }
            // Twin guide beams leave the platform tangentially. The clearance
            // envelope beneath the monorail remains open at the service streets.
            foreach(int d in Both){
                Course(SouthRail,1.05f,9.12f,10.5f,Concrete,43,true,true,d*2.1f);
                Course(NorthRail,1.05f,9.12f,10.5f,Concrete,43,true,true,d*2.1f);
            }
            if(high)foreach(var route in new[]{SouthRail,NorthRail})
                for(int j=2;j<route.Length;j+=2){
                    Vector3 a=At(route,j-2),b=At(route,j),v=Right(b-a);
                    int n=Mathf.CeilToInt((b-a).magnitude/24);
                    for(int i=1;i<=n;i++){
                        Vector3 p=Vector3.Lerp(a,b,(float)i/n);
                        Beam(p-Y(4),p+Y(9.1f),.95f,Concrete,43,8);
                        Girder(p+Y(9.25f)-v*3.9f,p+Y(9.25f)+v*3.9f,2.25f,1.21f,Concrete,43);
                    }
                }
            // Glazed elevated transfer passage to P5, clear of the lower vehicle bays.
            Pier(10,13.8f,3,8,-1484,58,-1513,58,-1547,19);
        }
        static readonly float[] SouthRail={-1488,-92,-1496,-130,-1509,-191,-1513,-235};
        static readonly float[] NorthRail={-1488,32,-1492,49,-1501,67,-1513,87,-1521,97,-1540,116,-1608,172};
        static readonly float[] Rail={-1488,-95,-1484,-48,-1485,0,-1488,36};

        // The parallel 103.4 m crossings hang from one red arch in the central court.
        static Vector3 Arch(float f)=>V(245.6f,46.75f-44.5f*f*f,-248.5f+78*f);
        void Interchange()
        {
            Drive(DepartWest);
            Drive(DepartEast);
            foreach(int k in Both){
                float z=-248.5f+44.5f*k;
                float[] span={193.9f,z,297.3f,z};
                Course(span,11.7f,0.55f,1.55f,0x747b7d,43,true,true);
                foreach(int sign in Both){
                    Box(5.8f,13,-4,.62f,Concrete,43,245.6f+sign*50.7f,z);
                    Course(span,.38f,1.5f,2.62f,Pearl,42,true,false,sign*5.75f);
                    Vector3 a=V(245.6f+sign*51.7f,1.55f,z),b=V(245.6f+sign*87.7f,.1f,z);
                    Girder(a,b,11.7f,1.02f,0x747b7d,43);
                    foreach(int side in Both){
                        Vector3 v=V(0,1.05f,side*5.75f);
                        Girder(a+v,b+v,.38f,1.1f,Pearl,42);
                    }
                    if(high)for(int i=0;i<4;i++){
                        float x=245.6f+sign*(6.6f+10.6f*i);
                        Beam(Arch(k*(.23f+.126f*i)),V(x,1.85f,z-4.88f*k),.145f,Charcoal,41,6);
                    }
                }
                Box(6.4f,8,-4,2.9f,Concrete,43,245.6f,-248.5f+k*78);
            }
            int n=high?48:16;
            for(int i=0;i<n;i++)Girder(Arch(2f*i/n-1),Arch(2f*(i+1)/n-1),3.87f,3.31f,Wine,42);
            // Separate ground-level bus islands with arched translucent canopies.
            if(high)foreach(float x in new[]{68f,420f}){
                for(int bay=0;bay<6;bay++){
                    float z=-458+bay*83;
                    Box(5.4f,49,-.15f,.22f,Concrete,43,x,z);
                    for(int i=0;i<4;i++){
                        float q=z-19+i*12.7f;
                        Beam(V(x,.1f,q),V(x,4.46f,q),.19f,Aluminium,41,6);
                        foreach(int d in Both)Beam(V(x,3.25f,q),V(x+2.4f*d,4.43f,q),.13f,Aluminium,41,4);
                    }
                    for(int i=0;i<5;i++){
                        float u=i*.2f,v=u+.2f;
                        Girder(V(x-2.6f+5.2f*u,4.5f+.57f*Mathf.Sin(u*Mathf.PI),z),
                               V(x-2.6f+5.2f*v,4.5f+.57f*Mathf.Sin(v*Mathf.PI),z),47,.22f,0xcad6d7,41);
                    }
                }
            }
            // Raised transfer bridges across the two departure lanes.
            foreach(int k in Both){
                float z=-249+128*k;
                Walk(40,98,z);
                Walk(385,449,z);
            }
        }
        void Walk(float a,float b,float z)
        {
            float[] link={a,z,b,z};
            Course(link,6.9f,13.65f,14.4f,Concrete,43,true,true);
            Course(link,6.55f,14.4f,18.15f,Blue,18,false);
            Course(link,7.3f,18.15f,18.7f,Pearl,41);
            Box(9,8,-3,18.9f,Aluminium,40,a<50?b-3:a+3,z);
            if(!high)return;
            for(int i=0;i<10;i++){
                foreach(int d in Both){
                    float u=z+3.35f*d;
                    Beam(V(Mathf.Lerp(a,b,i*.1f),i%2==0?14.2f:18.2f,u),
                         V(Mathf.Lerp(a,b,(i+1)*.1f),i%2==0?18.2f:14.2f,u),.19f,Pearl,42,4);
                }
            }
        }
        static readonly float[] DepartWest={191,-626,121,-626,103,-622,85,-614,68,-597,60,-582,55,-552,53,-529,51,-247,53,41,57,74,63,87,72,95,91,99,176,98};
        static readonly float[] DepartEast={313,-550,318,-567,328,-581,345,-591,367,-596,389,-594,408,-586,426,-567,433,-550,437,-245,438,-36,434,-12,433,87,431,98,423,115,407,126,377,129};
        static float DeckHeight(float[] path,int i)
        {
            if(path==DepartWest)return 7.65f*Mathf.Clamp01(Mathf.Min((191-path[i])/118,(176-path[i])/119))+.12f;
            if(i<16)return .12f+7.65f*Mathf.Clamp01((path[i]-313)/120);
            return .12f+7.65f*Mathf.Clamp01((129-path[i+1])/120);
        }
        const float DriveHalf=6;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            void Lane(float[] path) {
                for(int j=2;j<path.Length;j+=2) {
                    var a=At(path,j-2)+Y(DeckHeight(path,j-2));var b=At(path,j)+Y(DeckHeight(path,j));
                    var p=Side(path,j-2)*DriveHalf;var q=Side(path,j)*DriveHalf;
                    deck.Quad(Rotate(a-p,Axis),Rotate(b-q,Axis),Rotate(b+q,Axis),Rotate(a+p,Axis));
                }
            }
            Lane(DepartWest);Lane(DepartEast);
            return deck.Graded(origin,RoadFloor.Levels.First);
        }
        void Drive(float[] path)
        {
            for(int j=2;j<path.Length;j+=2){
                Vector3 a=At(path,j-2)+Y(DeckHeight(path,j-2)),b=At(path,j)+Y(DeckHeight(path,j));
                Vector3 u=Side(path,j-2)*DriveHalf,v=Side(path,j)*DriveHalf,h=Y(1.31f);
                Quad(a-u,b-v,b+v,a+u,0x686f74,43);
                Quad(a+u-h,b+v-h,b-v-h,a-u-h,Concrete,43);
                Quad(a-u-h,b-v-h,b-v,a-u,Pearl,43);
                Quad(b+v-h,a+u-h,a+u,b+v,Pearl,43);
                if(!high)continue;
                foreach(int d in Both){
                    Girder(a+u*(.975f*d)+Y(.86f),b+v*(.975f*d)+Y(.86f),.33f,.98f,Pearl,43);
                    Vector3 p=a+u*(.305f*d)+Y(.06f),q=b+v*(.305f*d)+Y(.06f);
                    Vector3 t=Right(q-p)*.09f;
                    Quad(p-t,q-t,q+t,p+t,0xdad9c9,42);
                }
                int n=Mathf.Max(1,Mathf.CeilToInt((b-a).magnitude/27));
                for(int i=0;i<n;i++){
                    Vector3 p=Vector3.Lerp(a,b,(i+.5f)/n);
                    if(p.y<1.7f)continue;
                    Vector3 t=Right(b-a);
                    foreach(int d in Both){
                        Vector3 toe=p+t*(4.85f*d);
                        Beam(V(toe.x,-4,toe.z),toe-Y(.96f),.54f,Concrete,43,6);
                    }
                }
            }
        }

        // Each stem terminates in a rotunda, sometimes shared by two telescoping
        // tunnels. The lane beneath is open except at the fixed bearings and bogies.
        void Gates()
        {
            foreach(var p in Stems){
                bool wood=p[0]<0 && p[0]>-110 && p[1]>375;
                float w=wood?6.6f:5.4f;
                if(high){
                    Course(p,w,5.34f,6.14f,Charcoal,41,true,true);
                    Course(p,w-.39f,6.14f,10.1f,wood?Smoke:Pane,16,false);
                    Course(p,w+.37f,10.1f,10.79f,Pearl,41,true,true);
                }else Course(p,w,5.3f,10.6f,Aluminium,41,true,false);
                int i=p.Length-2;
                Vector3 a=At(p,i);
                if(!high)continue;
                Drum(10,1.38f,1.35f,-3,5.72f,Concrete,43,a.x,a.z);
                Drum(12,3.3f,3.3f,5.4f,10.81f,wood?Apricot:Aluminium,40,a.x,a.z);
                Drum(12,3.49f,3.37f,10.81f,11.07f,Pearl,41,a.x,a.z);
                Vector3 b=At(p,0),s=Right(a-b);
                for(int j=1;j<5;j++){
                    Vector3 v=Vector3.Lerp(b,a,j*.2f);
                    foreach(int k in Both){
                        Vector3 q=v+s*((w*.5f-.1f)*k);
                        Beam(q+Y(6),q+Y(10.15f),wood?.7f:.17f,wood?Apricot:Pearl,41,4);
                    }
                }
            }
            foreach(var p in Arms){
                Vector3 end=At(p,p.Length-2);
                if(!high){
                    Course(p,3.42f,5.13f,8.39f,Aluminium,40,true,false);
                    continue;
                }
                for(int i=2;i<p.Length;i+=2){
                    Vector3 a=At(p,i-2),b=At(p,i);
                    float width=3.52f-.27f*i/(p.Length-2);
                    float h=9.35f-(i-2)*1.45f/(p.Length-2),y=9.35f-i*1.45f/(p.Length-2);
                    Vector3 n=(b-a).normalized;
                    Vector3 c=a+Y(h)-n*.35f,d=b+Y(y)+n*.35f;
                    Girder(c,d,width,3.15f,Aluminium,40);
                    Girder(c+Y(.07f),d+Y(.07f),width+.16f,.27f,Pearl,41);
                    Vector3 s=Right(n)*(width*.5f+.035f);
                    Quad(c-s-Y(1.7f),d-s-Y(1.7f),d-s-Y(.65f),c-s-Y(.65f),Smoke,18);
                    Quad(d+s-Y(1.7f),c+s-Y(1.7f),c+s-Y(.65f),d+s-Y(.65f),Smoke,18);
                    if((b-a).magnitude>12){
                        Vector3 m=(c+d)*.5f;
                        Girder(m-.52f*n,m+.52f*n,width+.24f,3.39f,Seam,41);
                        Girder(c-Y(3.11f),d-Y(3.11f),1.38f,.38f,Charcoal,41);
                    }
                }
                Vector3 dir=(end-At(p,p.Length-4)).normalized;
                Girder(end+Y(7.88f)-dir*1.47f,end+Y(7.88f)+dir*.37f,3.77f,3.41f,Charcoal,40);
                Vector3 axle=end-dir*2.8f;
                foreach(int k in Both){
                    Vector3 leg=axle+Right(dir)*1.24f*k;
                    Beam(leg+Y(.57f),leg+Y(5.1f),.23f,Seam,41,5);
                    Box(1.46f,.75f,-.2f,1.24f,Charcoal,42,leg.x,leg.z,Mathf.Atan2(dir.z,dir.x));
                }
            }
        }

        static bool NearPath(float[] path,float x,float z,float radius)
        {
            for(int i=2;i<path.Length;i+=2){
                float a=path[i-2],b=path[i-1],u=path[i]-a,v=path[i+1]-b;
                float t=Mathf.Clamp01(((x-a)*u+(z-b)*v)/(u*u+v*v));
                float r=x-a-u*t,q=z-b-v*t;
                if(r*r+q*q<=radius*radius)return true;
            }
            return false;
        }
        static bool Inside(float[] p,float x,float z)
        {
            bool hit=false;
            for(int j=p.Length-2,i=0;i<p.Length;j=i,i+=2)
                if((p[i+1]>z)!=(p[j+1]>z) && x<(p[j]-p[i])*(z-p[i+1])/(p[j+1]-p[i+1])+p[i])hit=!hit;
            return hit;
        }
        public static bool Covers(float east,float north)
        {
            float x=.8660254f*east+.5f*north,z=.8660254f*north-.5f*east;
            if(x< -1620 || x>790 || z< -725 || z>780)return false;
            if(NearPath(SouthRail,x,z,4)||NearPath(NorthRail,x,z,4))return true;
            foreach(var outline in Footprints)if(Inside(outline,x,z))return true;
            if(x> -1504 && x< -1453 && z> -102 && z<167)return true;
            if(x> -1389 && x< -1350 && z>167 && z<352)return true;
            if(x> -1560 && x< -1491 && z>12 && z<69)return true;
            if((Mathf.Abs(x-68)<3.5f||Mathf.Abs(x-420)<3.5f)&&z> -483&&z< -17)return true;
            if(NearPath(DepartWest,x,z,8)||NearPath(DepartEast,x,z,8))return true;
            float v=Mathf.Abs(z+249);
            if((x>36&&x<102||x>380&&x<450)&&Mathf.Abs(v-128)<6)return true;
            if((x>156&&x<336&&Mathf.Abs(v-44.5f)<7)||(x>241&&x<250&&v<83))return true;
            foreach(var stem in Stems)if(NearPath(stem,x,z,4))return true;
            foreach(var arm in Arms)if(NearPath(arm,x,z,2.4f))return true;
            return false;
        }

        // Generalised from OpenStreetMap contributors, ODbL. The satellite rotundas
        // share bearings. The six remote gate ways remain with their original hosts.
        static readonly float[][] Stems={
            new float[]{-59,-207,-84.2f,-177.1f},
            new float[]{-76,-223,-112.8f,-210.6f},
            new float[]{-11,558.7f,-31.4f,558.7f},
            new float[]{-11,482.2f,-31.1f,482.2f},
            new float[]{-11,628,-31.4f,628},
            new float[]{-11,698.1f,-31.6f,698.1f},
            new float[]{-15,753,-29.1f,767.7f},
            new float[]{-68,-614,-102.8f,-600.9f},
            new float[]{-92,-658,-109,-692.2f},
            new float[]{-29,-556.5f,-59.7f,-554.6f},
            new float[]{-92,-658,-124.1f,-678.5f},
            new float[]{-44.7f,-658,-46.6f,-692.8f},
            new float[]{-92,-253,-125.5f,-254.7f},
            new float[]{-79,155,-125.5f,174.2f},
            new float[]{-29,3.1f,-58.7f,3.9f},
            new float[]{48,162,69.3f,192.2f},
            new float[]{-29,-75.2f,-58.8f,-73.1f},
            new float[]{-79,122,-102.9f,98.9f},
            new float[]{-11.2f,162,4.8f,192.5f},
            new float[]{-90.4f,162,-105.5f,193.5f},
            new float[]{-71,-276,-112.6f,-292.8f},
            new float[]{-79,124.1f,-125.9f,125.5f},
            new float[]{-29,-466.4f,-59.4f,-465},
            new float[]{-29,-376.1f,-59.3f,-374.8f},
            new float[]{-95,-642,-126.2f,-643},
            new float[]{17.1f,-658,17.1f,-687.8f},
            new float[]{45,-658,75.9f,-687.2f},
            new float[]{-34.9f,162,-47.9f,194},
            new float[]{-93,162,-125.1f,187.7f},
            new float[]{519,70.4f,546,70.4f},
            new float[]{519,-50.4f,543.3f,-50.3f},
            new float[]{516,286.6f,543.2f,286.6f},
            new float[]{516,345,543.2f,345},
            new float[]{516,355.6f,540.2f,355.6f},
            new float[]{516,430.3f,543.1f,430.3f},
            new float[]{516,440.7f,541,440.7f},
            new float[]{493,533.3f,517.7f,533.3f},
            new float[]{493,608.4f,517.4f,608.4f},
            new float[]{493,678.5f,517.4f,678.5f},
            new float[]{519,-195.8f,546.1f,-195.8f},
            new float[]{519,-267.7f,545.8f,-267.7f},
            new float[]{519,-339.8f,544.7f,-339.8f},
            new float[]{519,-398.9f,546.6f,-398.9f},
            new float[]{519,-472.5f,548.4f,-472.5f},
            new float[]{593.4f,-621,596.4f,-590.6f},
            new float[]{713,-621,717.4f,-591.4f},
            new float[]{713,-621,726.6f,-590.0f},
            new float[]{742,-633,775.1f,-600.5f},
            new float[]{476.4f,-647,479.4f,-675},
            new float[]{547.6f,-647,550.6f,-673.6f},
            new float[]{609.6f,-647,612.6f,-675.2f},
            new float[]{671,-647,674,-673.4f},
            new float[]{519,-122.5f,548.4f,-122.5f},
            new float[]{660.5f,155,660.5f,131.8f},
            new float[]{713,155,731.9f,132.3f},
            new float[]{650.9f,180,650.9f,213.8f},
            new float[]{713,180,716.8f,211.8f},
            new float[]{745,180,773.7f,212.7f},
            new float[]{-1346,-337,-1313.4f,-333.8f},
            new float[]{-1325,287.1f,-1289.4f,287.1f},
            new float[]{-1325,215.5f,-1289.2f,215.5f},
            new float[]{-1325,142.6f,-1289.2f,142.6f},
            new float[]{-1325,-11.6f,-1292.2f,-11.6f},
            new float[]{-1325,-85.1f,-1288.7f,-85.1f},
            new float[]{-1325,-160.3f,-1290.6f,-160.3f},
            new float[]{-1332,-227,-1290.5f,-249.4f},
            new float[]{-1487,437,-1501.1f,467.8f},
            new float[]{-1428.9f,437,-1428.9f,467.4f},
            new float[]{-1364.1f,437,-1364.1f,466.7f},
            new float[]{-1275.5f,437,-1275.5f,468.3f},
            new float[]{-1198.6f,437,-1198.6f,468.5f},
            new float[]{-1123.8f,437,-1123.8f,467.8f},
            new float[]{-1045.6f,437,-1045.6f,467.4f},
            new float[]{-992,437,-970.9f,467.7f}
        };
        static readonly float[][] Arms={
            new float[]{-84.2f,-177.1f,-112.7f,-174.7f},
            new float[]{-112.8f,-210.6f,-139.4f,-202.6f},
            new float[]{-31.4f,558.7f,-35.8f,558.4f,-48.1f,522.8f},
            new float[]{-31.1f,482.2f,-35.2f,482,-47.8f,446.3f},
            new float[]{-31.4f,628,-35.5f,627.6f,-48.1f,592.2f},
            new float[]{-31.6f,698.1f,-35.8f,697.9f,-48.2f,662.3f},
            new float[]{-29.1f,767.7f,-39.1f,759.6f,-46.4f,731.6f},
            new float[]{-102.8f,-600.9f,-134.5f,-613.2f},
            new float[]{-109,-692.2f,-96.9f,-701.2f},
            new float[]{-59.7f,-554.6f,-88.1f,-567.9f},
            new float[]{-124.1f,-678.5f,-137.6f,-701.6f},
            new float[]{-46.6f,-692.8f,-29.2f,-702.1f},
            new float[]{-125.5f,-254.7f,-135.6f,-275.9f},
            new float[]{-125.5f,174.2f,-139.5f,166.6f},
            new float[]{-58.7f,3.9f,-71.4f,-4.5f},
            new float[]{69.3f,192.2f,66.2f,221.2f},
            new float[]{-58.8f,-73.1f,-72.4f,-83.1f},
            new float[]{-102.9f,98.9f,-100.1f,76.9f},
            new float[]{4.8f,192.5f,-6.9f,199.6f},
            new float[]{-105.5f,193.5f,-110.2f,217.5f},
            new float[]{-112.6f,-292.8f,-110.8f,-307.7f},
            new float[]{-112.8f,-210.6f,-130.4f,-211.4f},
            new float[]{-125.9f,125.5f,-134.9f,110.1f},
            new float[]{-59.4f,-465,-70.9f,-478.4f},
            new float[]{-59.3f,-374.8f,-67.2f,-394.6f},
            new float[]{-58.8f,-73.1f,-78,-76,-78.6f,-81.2f},
            new float[]{-125.5f,-254.7f,-148.6f,-264.5f},
            new float[]{-112.6f,-292.8f,-120.4f,-309.4f},
            new float[]{-59.3f,-374.8f,-78.3f,-390.5f,-79.2f,-393.9f},
            new float[]{-59.4f,-465,-81.6f,-481.9f},
            new float[]{-59.7f,-554.6f,-90.8f,-555.6f},
            new float[]{-102.8f,-600.9f,-146.1f,-607.9f},
            new float[]{-126.2f,-643,-150.3f,-650.2f,-152,-653.9f},
            new float[]{-124.1f,-678.5f,-150.9f,-692.6f},
            new float[]{-109,-692.2f,-105.5f,-711.6f,-101.8f,-715.4f},
            new float[]{-46.6f,-692.8f,-41.1f,-714},
            new float[]{17.1f,-687.8f,40.5f,-710.9f,45.3f,-711.2f},
            new float[]{75.9f,-687.2f,104.5f,-708.4f,109.7f,-707.8f},
            new float[]{-47.9f,194,-63.4f,216,-66.7f,215.9f},
            new float[]{-105.5f,193.5f,-116.6f,204.4f},
            new float[]{-125.1f,187.7f,-149.4f,209.6f,-153.3f,209},
            new float[]{-125.5f,174.2f,-152,167.2f,-154.3f,164},
            new float[]{-125.9f,125.5f,-146.7f,106.5f},
            new float[]{-102.9f,98.9f,-111.1f,71.2f},
            new float[]{-58.7f,3.9f,-79.5f,2.2f,-80.7f,-1},
            new float[]{546,70.4f,551.6f,75.5f,572,79.8f},
            new float[]{543.3f,-50.3f,545,-39.3f,560.6f,-27.3f},
            new float[]{543.2f,286.6f,569,318.4f,568.7f,324.4f},
            new float[]{543.2f,345,575.2f,358.9f,577.7f,364.9f},
            new float[]{540.2f,355.6f,565.8f,373.9f,565.9f,380.4f},
            new float[]{543.1f,430.3f,576.7f,443,579.1f,449.1f},
            new float[]{541,440.7f,566.5f,458.9f,566.6f,465.5f},
            new float[]{517.7f,533.3f,544,547.3f,544.2f,551.5f},
            new float[]{517.4f,608.4f,543.8f,620.5f,543.8f,624},
            new float[]{517.4f,678.5f,545,691.8f,545.0f,695.4f},
            new float[]{546.1f,-195.8f,553.7f,-192.3f,579.2f,-169.3f},
            new float[]{545.8f,-267.7f,556.4f,-262.5f,578.6f,-239.7f},
            new float[]{544.7f,-339.8f,554.7f,-335.7f,572.8f,-318.2f},
            new float[]{546.1f,-195.8f,546.8f,-187.4f,569.4f,-166.6f},
            new float[]{545.8f,-267.7f,546.7f,-258.8f,563.0f,-236.8f,568.9f,-236.6f},
            new float[]{544.7f,-339.8f,545.5f,-331,566.4f,-309,572.3f,-308.7f},
            new float[]{546.6f,-398.9f,547.2f,-390.8f,561.5f,-381.6f,564.5f,-376.4f,570.2f,-376.2f},
            new float[]{548.4f,-472.5f,548.7f,-466.8f,565.9f,-454.7f,568.9f,-449.5f,574.8f,-449.3f},
            new float[]{596.4f,-590.6f,595.7f,-565.3f},
            new float[]{717.4f,-591.4f,685.5f,-583.3f},
            new float[]{726.6f,-590.0f,713.9f,-557.2f},
            new float[]{775.1f,-600.5f,766.3f,-580.8f},
            new float[]{479.4f,-675,484.2f,-676.1f,497,-704},
            new float[]{550.6f,-673.6f,554.4f,-674.5f,564.7f,-688.3f},
            new float[]{612.6f,-675.2f,621.8f,-676.7f,639.3f,-702.1f},
            new float[]{674,-673.4f,678.3f,-674.6f,688.1f,-705.4f},
            new float[]{548.4f,-122.5f,548.9f,-115.2f,569.8f,-92.6f,575.7f,-92.3f},
            new float[]{543.3f,-50.3f,554.4f,-51.1f,576.9f,-30.2f},
            new float[]{546,70.4f,546.2f,81.2f,567.8f,91},
            new float[]{660.5f,131.8f,667,130.2f,685.9f,114.8f},
            new float[]{731.9f,132.3f,735.5f,128.7f,760.4f,128.3f},
            new float[]{650.9f,213.8f,646.2f,228.4f,640.4f,229.6f},
            new float[]{716.8f,211.8f,708.1f,230.7f,700.7f,231.5f},
            new float[]{773.7f,212.7f,771.5f,229.1f,766.8f,229.7f},
            new float[]{-1313.4f,-333.8f,-1292.3f,-311.9f},
            new float[]{-1316.6f,-411.1f,-1302.3f,-401.8f,-1294.1f,-392.4f},
            new float[]{-1289.4f,287.1f,-1277.2f,306.2f},
            new float[]{-1289.2f,215.5f,-1276.4f,235.1f},
            new float[]{-1289.2f,142.6f,-1273.6f,160.7f},
            new float[]{-1292.2f,-11.6f,-1272.4f,9.6f},
            new float[]{-1288.7f,-85.1f,-1269.2f,-63.2f},
            new float[]{-1290.6f,-160.3f,-1267.1f,-141.1f},
            new float[]{-1290.5f,-249.4f,-1267.4f,-228.2f},
            new float[]{-1501.1f,467.8f,-1508.9f,469.0f,-1523.1f,478},
            new float[]{-1428.9f,467.4f,-1434,467.2f,-1452.2f,478.5f},
            new float[]{-1364.1f,466.7f,-1370.5f,468,-1378.5f,479.3f},
            new float[]{-1275.5f,468.3f,-1280.2f,468.6f,-1288.8f,475.4f},
            new float[]{-1198.6f,468.5f,-1205.1f,468,-1217.5f,480.5f},
            new float[]{-1123.8f,467.8f,-1127.7f,468.5f,-1140.3f,479.8f},
            new float[]{-1045.6f,467.4f,-1050.6f,468.1f,-1059.2f,474.7f},
            new float[]{-970.9f,467.7f,-975.6f,466.6f,-987.4f,477.2f}
        };
        static readonly float[][] Footprints={
            new float[]{-28.7f,769.1f,0.2f,757.8f,0.1f,703.5f,7.2f,703.5f,7.2f,654.3f,11.9f,654.3f,7.7f,369.7f,28.6f,345.8f,28.5f,167.3f,52.3f,167.4f,52.4f,134.9f,4.5f,134.7f,5.1f,11.4f,40.8f,11.8f,44.1f,-508.8f,5.2f,-509,5.3f,-633,53.0f,-632.9f,53.1f,-665.2f,47.8f,-665.1f,76.4f,-685.8f,70.9f,-689.2f,40.7f,-665.4f,-3.3f,-665.6f,17.3f,-682.1f,14.2f,-688.9f,-8.6f,-665.7f,-21.3f,-666.0f,-48.4f,-693.7f,-51.2f,-687.1f,-27.1f,-665.5f,-92.2f,-665.8f,-111,-693.4f,-114.5f,-687.8f,-97.3f,-665.7f,-121.2f,-678.9f,-126.4f,-673.4f,-99.2f,-659,-99.1f,-643,-123.7f,-644.5f,-126.7f,-638.8f,-99.1f,-638.4f,-73.8f,-608.2f,-100.7f,-603.3f,-102.3f,-596.7f,-70.4f,-605.6f,-61.8f,-597.2f,-32.9f,-597,-33.1f,-555.6f,-57.3f,-557,-60.6f,-552.8f,-56.8f,-549.0f,-33.1f,-551,-33.5f,-465,-57.8f,-466.4f,-61.2f,-462.1f,-57.3f,-458.5f,-33.6f,-460.4f,-33.8f,-374.7f,-57.7f,-376.1f,-61,-371.9f,-57.3f,-368.2f,-33.9f,-370.0f,-34.2f,-304.2f,-62.3f,-304.2f,-82.5f,-284.5f,-112.3f,-293.5f,-112.1f,-286.3f,-86.3f,-280.7f,-99.4f,-268.2f,-99.3f,-254.9f,-123.2f,-256.4f,-126.5f,-252.1f,-122.7f,-248.3f,-99.1f,-250.3f,-98.9f,-229.9f,-86.4f,-217.3f,-111.7f,-212.1f,-113.1f,-205.9f,-82.8f,-213.6f,-67.4f,-198.1f,-84.9f,-182.5f,-84.2f,-177.1f,-78.9f,-177.2f,-64.1f,-194.8f,-33.7f,-193.5f,-33.5f,-73.7f,-57.2f,-75.2f,-60.5f,-71,-56.6f,-67.2f,-33.5f,-69.1f,-33.5f,4.6f,-57.5f,3.2f,-60.8f,7.4f,-57,11.1f,-33.5f,9.2f,-33.6f,97.7f,-62.2f,97.7f,-83,118.1f,-100.2f,99.3f,-105.5f,100.1f,-105.4f,105.4f,-86.3f,121.4f,-126.9f,125.7f,-123.5f,132.1f,-93,128.1f,-99.6f,134.5f,-99.5f,156.8f,-119.6f,175.5f,-126.2f,174.4f,-127.2f,184.5f,-121.3f,187.3f,-99.5f,165.8f,-95.3f,167.1f,-109.5f,188.6f,-106.2f,194.1f,-90.1f,167.1f,-32,167.2f,-49.3f,188.8f,-45.1f,194.6f,-26.4f,167.2f,-7.8f,167.2f,9.5f,195.2f,12.2f,189.4f,-3,167.2f,13.4f,167.2f,16.9f,189.7f,16.9f,330.8f,-6.7f,377.5f,-13.8f,377.6f,-13.8f,385.7f,-33.1f,385.5f,-33.1f,392.4f,-13.8f,392.5f,-13.7f,480.4f,-31.1f,474.7f,-31.1f,484,-13.7f,484,-13.7f,556.9f,-31.5f,551.1f,-31.5f,560.5f,-13.7f,560.4f,-13.7f,625.5f,-31.4f,620.9f,-31.3f,630.3f,-13.7f,630.3f,-13.6f,695.2f,-31.5f,690.6f,-31.6f,700.0f,-2.7f,703.5f,-2.5f,756.0f},
            new float[]{477.9f,687.8f,517.4f,686.6f,517.4f,676.3f,501.5f,676.3f,501.4f,614,517.4f,615.8f,517.4f,606.3f,501.5f,606.3f,501.4f,539.6f,517.7f,541.4f,517.7f,531.2f,500.8f,527.8f,523.4f,440.8f,543.1f,440.7f,543.2f,427.7f,523.5f,427.8f,523.7f,355.5f,543.2f,355.6f,543.2f,345,523.8f,342.5f,524,288.9f,543.2f,288.8f,543.2f,280.5f,524.1f,280.5f,524.3f,202.6f,539.8f,187.5f,651,187.7f,647.3f,213.9f,658.1f,215.2f,659.7f,187.5f,711,187.6f,714.1f,211.8f,725.9f,213.1f,722.7f,180,738.8f,179.8f,776.6f,212.6f,776.5f,199.9f,770,202.7f,743.8f,176.3f,743.5f,170.1f,723.3f,171.8f,722.0f,152.8f,732,129.2f,718.9f,128,718.3f,134.4f,722.4f,134.3f,713.2f,149.9f,665.6f,149.1f,665.6f,135,649.6f,127.1f,649.8f,150.8f,586.3f,149.9f,529.4f,91,529.4f,73.6f,550.4f,77.1f,551.7f,66.5f,529.4f,65.3f,529.2f,-46.4f,549.2f,-42.8f,554.4f,-51.1f,548.7f,-56,529,-54.4f,528.8f,-118.7f,549.6f,-115.2f,550.8f,-125.7f,528.8f,-127.3f,528.7f,-190.9f,549.3f,-187.4f,550.7f,-198,528.7f,-199.6f,528.5f,-262.4f,549.4f,-258.9f,550.8f,-269.5f,528.6f,-271,528.4f,-334.6f,549.4f,-331.1f,550.7f,-341.7f,528.4f,-343.3f,528.3f,-394.5f,549.1f,-390.9f,550.4f,-401.5f,528.2f,-403.1f,528.1f,-467.6f,550.3f,-464,551.6f,-474.6f,528.1f,-476.2f,527.9f,-559.7f,584.5f,-615.9f,595.3f,-616.2f,591.9f,-590.5f,605.1f,-591.1f,603.9f,-616.3f,709.4f,-616.3f,714.4f,-596.3f,707.3f,-596.1f,707.5f,-591.4f,725.6f,-589.9f,724.1f,-629.5f,740.4f,-629.8f,778.2f,-600.7f,779.1f,-612.2f,773,-613.9f,770.3f,-609.4f,746,-632.3f,745.9f,-639.1f,724.1f,-637,723.5f,-649.2f,735.8f,-676.2f,722.5f,-676.3f,724.5f,-669.5f,715.4f,-652.9f,666.7f,-653,674,-676.3f,663.4f,-677.7f,658,-653,607.1f,-653,612.4f,-677.5f,600.9f,-678.4f,598.0f,-653.2f,579.8f,-653.1f,546.4f,-653.5f,550.7f,-676,540.2f,-677.6f,537.8f,-653.7f,480.8f,-654.6f,479.5f,-677.1f,467.6f,-679.4f,473,-654.6f,439.9f,-654.7f,439.4f,-691.6f,366.8f,-691.5f,366.4f,-639.3f,389.8f,-639.2f,445.3f,-576.3f,447.9f,-8.3f,463,-8.3f,463,43.7f,489.2f,43.7f,489.3f,-8.4f,513.5f,-8.5f,513.4f,98.8f,504.1f,98.8f,504,155.5f,499.4f,155.5f,500.2f,268.9f,504.8f,269.2f,499.8f,449.6f,503.3f,450.3f,486.7f,510.2f,477.8f,510.2f},
            new float[]{-1501.2f,471.5f,-1495.1f,469.5f,-1488.8f,447.1f,-1429.3f,448.2f,-1428.9f,471.9f,-1423.1f,469.5f,-1425.9f,448.1f,-1364.4f,448,-1364,471.7f,-1358.3f,469.2f,-1361.1f,448,-1275.9f,447.7f,-1275.5f,472.2f,-1269.7f,469.7f,-1272.5f,447.7f,-1199,447.4f,-1198.6f,472.6f,-1192.8f,470.2f,-1195.6f,447.4f,-1124.1f,447.1f,-1123.7f,472.3f,-1117.9f,469.7f,-1120.8f,447.1f,-1046,446.9f,-1045.6f,472.6f,-1039.8f,470.2f,-1042.7f,446.8f,-985.5f,446.6f,-985.5f,443.3f,-970.8f,469.9f,-965,467.4f,-985.4f,437,-986.1f,414.3f,-1299.8f,414.3f,-1317.4f,378.7f,-1317.2f,290.1f,-1289.4f,287.1f,-1317.2f,283.5f,-1317.1f,218.3f,-1289.5f,218.3f,-1288.8f,212.7f,-1317.1f,211.7f,-1316.8f,146.4f,-1289.5f,145.7f,-1289.1f,140.4f,-1317.2f,140.5f,-1318.1f,90.6f,-1296.5f,72.6f,-1295.3f,52.4f,-1321,31.8f,-1320.3f,-7.5f,-1292.1f,-8.1f,-1292.1f,-15.2f,-1320.1f,-14.7f,-1318.9f,-79.4f,-1288.7f,-79.8f,-1288.7f,-88.2f,-1319,-87.5f,-1318.7f,-152.2f,-1290.5f,-152.9f,-1290.6f,-166.7f,-1318.1f,-166,-1321.9f,-225.8f,-1290.7f,-238.5f,-1290.3f,-256.2f,-1327.8f,-237.4f,-1340.6f,-270.2f,-1339.9f,-329.6f,-1313.5f,-329.7f,-1313.1f,-343.6f,-1339.8f,-343.7f,-1339.5f,-364.7f,-1352.2f,-364.3f,-1351.6f,-409.1f,-1316.6f,-408.7f,-1316.6f,-413.1f,-1357.9f,-413.5f,-1361,-308.6f,-1368.3f,-308.6f,-1368.5f,-253,-1361.5f,-252.9f,-1342.4f,-215.4f,-1350.1f,-215,-1349.9f,-182.1f,-1343,-182.6f,-1343,-136.8f,-1354.1f,-137.3f,-1357.1f,-57.9f,-1406.2f,-58.5f,-1407.9f,-38.2f,-1455.6f,-30.1f,-1455.5f,-63.2f,-1467.5f,-63.3f,-1467.3f,30.8f,-1486.8f,33.9f,-1487,49,-1495.9f,49.6f,-1500.4f,63,-1500.9f,163.2f,-1481.3f,162.7f,-1481.7f,155.1f,-1476.3f,155.0f,-1476.6f,104,-1472.2f,76.3f,-1466.5f,76.2f,-1466.6f,178,-1348.2f,173.7f,-1354.6f,356.4f,-1382.7f,356.6f,-1383,387,-1362,387.3f,-1362.1f,414.3f,-1492.3f,413.4f,-1491.7f,442.3f},
            new float[]{-1068.3f,384.8f,-1052,384.9f,-1042.7f,394.1f,-1042.9f,414.1f,-1032.3f,414.4f,-1032,393.1f,-1021.6f,384.6f,-986.7f,384.8f,-986.5f,355.7f,-1000.3f,355.6f,-1016.2f,327.8f,-1025.3f,328.5f,-1024.7f,336.4f,-1019,336,-1004.9f,355.5f,-1061.6f,355.1f,-1074.1f,327.8f,-1084.9f,328.1f,-1084.7f,336,-1079.3f,335.7f,-1068,355}
        };
    }
}
