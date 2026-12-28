using UnityEngine;

namespace ReCivil {
    // Frankfurt Main Airport. North campus and south passenger building.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalEDDF : Form {
        public const double Lat=50.0410000,Lon=8.5730000;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalEDDF(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var fra=new TerminalEDDF(target,origin,radians,detail);
            fra.NewSouth();
            fra.Apron();
            fra.NorthHall();
            fra.Railway();
            fra.Towers();
        }
        public static bool Covers(float east,float north){
            if(east< -1240||east>1680||north< -1660||north>1560)return false;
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
            internal readonly int Outer,Inner;
            internal readonly int[] P,Top;
            internal int Count=>P.Length/2;
            internal Plan(int outer,int inner,int[] p,int[] triangles){Outer=outer;Inner=inner;P=p;Top=triangles;}
            internal Vector3 At(int i,float y=0)=>V(P[i*2]*.01f,y,P[2*i+1]*.01f);
            internal int Next(int i)=>i==Outer-1?0:i==Inner-1?Outer:i==Count-1?Inner:i+1;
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
        void Truss(Vector3 a,Vector3 b,float bottom,float top,int count,int c,float gauge){
            Rod(At(a,bottom),At(b,bottom),gauge,c,5);
            Rod(At(a,top),At(b,top),gauge,c,5);
            if(!near){
                Rod(At(a,bottom),At(a,top),gauge,c,4);
                Rod(At(b,bottom),At(b,top),gauge,c,4);
                return;
            }
            for(int j=0;j<count;j++){
                var p=Vector3.Lerp(a,b,j/(float)count);var q=Vector3.Lerp(a,b,(j+1f)/count);
                Rod(At(p,bottom),At((p+q)*.5f,top),gauge*.76f,c,4);
                Rod(At((p+q)*.5f,top),At(q,bottom),gauge*.76f,c,4);
                Rod(At(p,top),At(p,bottom),gauge*.89f,c,4);
            }
            Rod(At(b,top),At(b,bottom),gauge*.89f,c,4);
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
        // The check-in roof occupies a separate 204 by 116 m footprint.
        // Set back the dark glass and the folded white base so that light
        // passes through the covered kerb and both surveyed light wells.
        void NewSouth(){
            Body(South,6.72f,Slate,Charcoal,true,3.21f);
            Upper(SouthMarket,6.62f,19.12f,Smoke,0x969784,3);
            Upper(SouthScreen,6.61f,18.49f,Ocean,Slate,2);
            Body(SkyStation,8.86f,Seam,Smoke,false);
            var pos=origin;float angle=yaw;
            origin=pos+Rotate(P(606.85f,-1320.38f),angle);yaw=angle+.7475f;
            const int fascia=0x3a3c3d,bronze=0x514e49;
            Loft(Rect(149.78f,72,6.57f),Rect(154.08f,77,10.15f),Light,Metal);
            Loft(Rect(154.08f,77,10.15f),Rect(158.76f,81.31f,22.91f),0x386071,Wall);
            // Downward face and deep box girder form the canopy overhang.
            var p0=Rect(203.97f,116.19f,22.83f);
            Quad(p0[3],p0[2],p0[1],p0[0],Onyx,Metal);
            Loft(p0,Rect(203.97f,116.19f,25.48f),fascia,Rib);
            Box(203.34f,115.59f,25.4f,25.78f,Deck,Metal);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<6;i++){
                    float x=-91.16f+36.47f*i;
                    Rod(V(x,6.54f,s*46.7f),V(x,22.98f,s*46.7f),.628f,Onyx,near?16:7);
                    if(near){
                        Drum(16,.89f,.66f,6.61f,7.28f,Graphite,Metal,x,s*46.7f);
                        Rod(V(x,20.84f,s*46.7f),V(x,22.87f,s*49.97f),.252f,Charcoal,5);
                    }
                }
                for(int k=-1;k<=1;k++)Rod(V(s*91.16f,6.59f,k*23.35f),V(s*91.16f,22.91f,k*23.35f),.581f,Onyx,near?12:6);
                if(!near)continue;
                for(int j=0;j<=38;j++){
                    float x=(j-19)*4.05f;
                    Rod(V(x,10.15f,s*38.54f),V(x,22.93f,s*40.7f),.115f,Deep,5);
                }
                for(int j=0;j<=18;j++){
                    float z=(j-9)*4.05f;
                    Rod(V(s*77.11f,10.15f,z),V(s*79.42f,22.93f,z),.122f,Deep,5);
                }
                for(int k=0;k<3;k++)Box(158.81f,.25f,13.25f+3.2f*k,13.36f+3.2f*k,Onyx,Metal,0,s*(39.12f+.55f*k));
                if(s>0)for(int j=0;j<20;j++){
                    float x=(j-9.5f)*10.12f;
                    Box(.28f,114.83f,22.24f,22.87f,bronze,Metal,x,0);
                }
                for(int k=0;k<19;k++){
                    float z=-55.44f+k*6.16f;
                    Box(22.2f,.22f,22.32f,22.85f,bronze,Metal,s*90.1f,z);
                }
                for(int j=0;j<=67;j++)Box(.078f,.18f,22.88f,25.45f,Slate,Metal,-100.31f+j*2.995f,58.09f*s);
            }
            // The roof array is broken by two maintenance streets and a
            // cross-aisle. Cells are grouped in banks to keep a readable LOD.
            for(int i=0;i<9;i++){
                float x=-82.74f+i*20.68f;
                for(int j=0;j<5;j++){
                    if((i==1||i==7)&&j<4)continue;
                    float z=-42.3f+j*21.17f;
                    Box(19.19f,18.83f,25.73f,25.96f,0x304653,Paint,x,z);
                    if(!near)continue;
                    for(int k=1;k<=4;k++)Box(.089f,18.89f,25.91f,26.04f,Seam,Metal,x-9.59f+3.83f*k,z);
                    for(int k=1;k<=4;k++)Box(19.22f,.106f,25.93f,26.026f,Alloy,Metal,x,z-9.4f+3.77f*k);
                }
            }
            // Shallow portal returns at the foot of the inclined curtain wall.
            for(int i=-1;i<=1;i++){
                float x=i*48.6f;
                Loft(Rect(11.25f,2.74f,6.69f,x,-35.9f),Rect(14.84f,3.71f,10.35f,x,-38.13f),Graphite,Metal);
                if(near)for(int k=-2;k<=2;k++)
                    Box(1.83f,.27f,6.76f,9.82f,Sea,Window,x+k*1.97f,-37.45f);
            }
            if(near){
                Sign(P(77,-58.19f),E,23.45f,1.47f,"FRA T3",Shell);
                for(int s=-1;s<=1;s+=2)for(int j=0;j<5;j++)
                    Services(s*62.04f,-42.83f+j*15.51f,5.71f,8.21f,25.78f,1.18f);
            }
            // The passenger distribution deck rests on white V frames.
            Box(303.82f,29.53f,6.04f,7.32f,Light,Stone,4.9f,-64.51f);
            Box(303.25f,28.66f,7.3f,7.48f,Road,Stone,4.9f,-64.51f);
            for(int j=0;j<17;j++){
                float x=-139.62f+18.1f*j;
                for(int a=-1;a<=1;a+=2){
                    float z=-64.51f+12.61f*a;
                    var foot=V(x,-1.69f,z);
                    Rod(foot,V(x-3.45f,6.39f,z),.857f,Light,4);
                    Rod(foot,V(x+3.45f,6.39f,z),.857f,Light,4);
                    if(near)Box(9.41f,.17f,6.27f,7.23f,Charcoal,Metal,x,z+a*2.16f);
                }
                if(near)Edge(P(x-3,-65.13f),P(x+3,-65.13f),7.53f,.144f,Shell,Paint);
            }
            // The people mover station stands beyond the V frames. Two
            // machine rooms flank a central boarding gallery and track bed.
            Box(143.48f,28.65f,8.78f,9.52f,Light,Metal,-9.1f,-122.91f);
            Box(143.47f,15.71f,9.52f,14.26f,0x365d68,Wall,-9.1f,-122.91f);
            Box(144.12f,16.37f,14.26f,15.16f,Charcoal,Metal,-9.1f,-122.91f);
            for(int s=-1;s<=1;s+=2){
                float z=-122.91f+10.7f*s;
                Box(212.33f,4.3f,8.36f,9.26f,Seam,Stone,-9.23f,z);
                for(int i=0;i<8;i++){
                    float x=-108.23f+i*28.3f;
                    Rod(V(x,-1.41f,z),V(x,8.72f,z),.861f,Concrete,near?10:5);
                }
                for(int k=-1;k<=1;k+=2)Box(212.33f,.27f,9.23f,9.66f,Graphite,Metal,-9.23f,z+k*.97f);
            }
            for(int i=-1;i<=1;i+=2){
                float x=i*51.04f;
                Box(9.54f,36.04f,4.13f,7.03f,Smoke,Wall,x,-93.1f);
                Box(9.74f,36.49f,6.95f,7.61f,Shell,Metal,x,-93.1f);
                Rod(V(x,-1.3f,-94),V(x,4.5f,-94),.714f,Light,near?10:5);
            }
            origin=pos;yaw=angle;
            yaw=angle+.7472f;
            for(int j=0;j<4;j++){
                float z=-1291.7f-j*39.12f;
                Box(68.19f,14.3f,6.66f,12.04f,Slate,Rib,-275.9f,z);
                if(near)Services(-274.04f,z,43.94f,7.81f,12.02f,1.21f);
            }
            if(near){
                for(int k=0;k<5;k++){
                    float z=-1311.5f-25.85f*k;
                    Drum(28,5.7f,6.22f,6.69f,12.68f,Shell,Metal,-244.71f,z);
                    Drum(28,5.64f,5.52f,12.68f,13.17f,Alloy,Metal,-244.71f,z);
                }
                for(int i=-3;i<=3;i++)for(int k=0;k<4;k++){
                    float x=-452.74f+i*21.18f,z=-1261.42f+k*16.71f;
                    if(k==2||k==1&&i==0)continue;
                    Box(3.69f,3.69f,19.04f,19.97f,Light,Metal,x,z);
                    Box(3.3f,3.3f,19.97f,20.22f,Sky,Wall,x,z);
                }
            }
            // Raised transverse roof monitor and maintenance walkway
            // over the retail level, based on the visible rooftop layout.
            Box(153.08f,12.82f,19.08f,21.37f,Light,Rib,-452.55f,-1227.89f);
            Box(151.8f,11.52f,21.33f,21.69f,0xada793,Metal,-452.55f,-1227.89f);
            Box(117.63f,4.92f,21.63f,22.37f,Deep,Wall,-452.55f,-1227.89f);
            if(near){
                for(int s=-1;s<=1;s+=2){
                    float z=-1227.89f+s*6.28f;
                    Rails(P(-526.91f,z),P(-377.84f,z),21.34f,Alloy);
                    Services(-452.55f+s*82.97f,-1221.19f,8.76f,13.76f,19.09f,1.61f);
                }
                for(int i=0;i<14;i++)Box(.36f,4.97f,22.29f,22.54f,Alloy,Metal,-508.77f+i*8.65f,-1227.89f);
            }
            yaw=angle;
        }
        void Apron(){
            // The source has the tower's 69 m height on the whole H way.
            // Preserve the perimeter arms as low structures. The occupied
            // galleries use their own mapped building parts and floor steps.
            Body(Hotel,8.55f,Deck,Deep,false);
            Body(Juliet,8.83f,Deck,Deep,false);
            Upper(HotelHall,8.46f,13.79f,Smoke,OldWhite,1);
            Upper(JulietHall,8.74f,16.28f,Smoke,OldWhite,2);
            Body(Golf,9.13f,Alloy,Deep,true);
            float angle=yaw;
            void Spine(float z0,float z1,float x,float y,int count){
                float length=z1-z0,step=length/count;
                Box(7.36f,length,y-.12f,y+1.08f,Slate,Rib,x,(z0+z1)*.5f);
                for(int i=0;i<count;i++){
                    float z=z0+step*(i+.5f);
                    Box(6.32f,step*.46f,y+1,y+1.38f,Sky,Wall,x,z);
                    if(!near)continue;
                    for(int s=-1;s<=1;s+=2){
                        Services(x+s*7.42f,z,3.79f,6.16f,y,1.61f);
                        Box(1.14f,step-.12f,y-.08f,y+.39f,Seam,Metal,x+s*11.26f,z);
                    }
                }
            }
            yaw=angle+.357f;
            Spine(-1178,-834,130.17f,13.79f,15);
            yaw=angle-2.0064f;
            Spine(336,835,964.27f,16.28f,21);
            yaw=angle-.4286f;
            // The bus pier ends on the east apron. Its boarding edge has a
            // long dark canopy and narrow supports between walking gates.
            var a=Rotate(P(766.2f,-1121.1f),.4286f);
            var b=Rotate(P(916.94f,-792.8f),.4286f);
            var p=(a+b)*.5f;
            Box(12.35f,338.12f,9.08f,9.78f,Slate,Rib,p.x,p.z);
            if(near)for(int i=0;i<14;i++){
                float z=p.z-155.86f+i*23.94f;
                Services(p.x,z,5.72f,9.53f,9.76f,1.31f);
                Box(5.21f,18.28f,4.21f,4.78f,Charcoal,Metal,p.x-18.87f,z);
                Rod(V(p.x-20.51f,-1.63f,z),V(p.x-20.51f,4.51f,z),.246f,Light,6);
            }
            yaw=angle;
            if(!near)return;
            Gate(P(-988.91f,656.47f),P(-984.20f,648.89f)); // w883216761 A69
            Gate(P(-936.45f,638.60f),P(-922.39f,639.23f)); // w883216762 A66B
            Gate(P(-913.93f,684.35f),P(-908.56f,675.82f)); // w968749780 A68
            Gate(P(-865.55f,665.80f),P(-883.76f,645.47f)); // w968749781 A68A
            Gate(P(-832.38f,714.68f),P(-827.96f,707.69f)); // w968749784 A62
            Gate(P(-855.85f,669.20f),P(-840.35f,669.97f)); // w968749785 A62B
            Gate(P(-784.54f,695.62f),P(-802.74f,675.28f)); // w1081862650 A62A
            Gate(P(-775.04f,699.32f),P(-759.04f,699.68f)); // w1081862651 A58B
            Gate(P(-143.79f,584.82f),P(-139.73f,573.89f)); // w497996310 B26
            Gate(P(-668.35f,775.48f),P(-663.61f,768.00f)); // w640136485 A54
            Gate(P(-750.81f,744.82f),P(-746.04f,737.26f)); // w837813330 A58
            Gate(P(-703.98f,725.44f),P(-722.01f,705.46f)); // w968749782 A58A
            Gate(P(-694.38f,729.24f),P(-678.53f,732.38f)); // w968749786 A45B
            Gate(P(-593.57f,803.45f),P(-588.29f,795.02f)); // w1081862648 A52
            Gate(P(-623.42f,755.59f),P(-640.90f,736.16f)); // w1081862649 A54A
            Gate(P(-366.99f,791.91f),P(-388.38f,774.96f)); // w305271094 A14
            Gate(P(-90.99f,725.02f),P(-118.17f,722.57f)); // w497996300 B22
            Gate(P(-147.49f,641.32f),P(-168.08f,659.23f)); // w497996303 B24
            Gate(P(-383.60f,727.69f),P(-406.05f,712.17f)); // w498576524 A16
            Gate(P(-176.24f,934.28f),P(-168.31f,921.36f)); // w501749782 A1
            Gate(P(-72.34f,892.57f),P(-93.34f,880.70f)); // w501749783 B10
            Gate(P(-526.27f,828.60f),P(-520.62f,819.72f)); // w501752051 A50
            Gate(P(-70.79f,865.32f),P(-95.96f,854.76f)); // w1082131175 B10
            Gate(P(208.11f,694.12f),P(213.14f,667.29f)); // w497991957 B 47
            Gate(P(194.05f,720.84f),P(189.43f,715.55f)); // w501754457 B48
            Gate(P(252.91f,760.65f),P(256.12f,764.17f)); // w497991744 B 45
            Gate(P(74.50f,1039.42f),P(81.96f,1017.56f)); // w497991750 C2
            Gate(P(125.85f,757.59f),P(118.14f,731.40f)); // w497996289 B 42
            Gate(P(79.03f,849.99f),P(83.77f,853.19f)); // w643511052 B 41
            Gate(P(532.12f,929.42f),P(536.24f,923.07f)); // w497521803 C14
            Gate(P(789.68f,1045.60f),P(802.86f,1021.70f)); // w497521809 D8a
            Gate(P(701.71f,994.54f),P(705.08f,989.53f)); // w1204651463 C 16a
            Gate(P(675.28f,973.91f),P(691.81f,956.42f)); // w1204651464 C 16b
            Gate(P(620.82f,962.25f),P(623.73f,958.06f)); // w1204651465 C 15a
            Gate(P(594.16f,944.16f),P(611.02f,925.76f)); // w1204651466 C15B
            Gate(P(861.48f,1072.37f),P(874.05f,1050.10f)); // w497521808 D5
            Gate(P(408.50f,949.32f),P(421.84f,946.54f)); // w497991756 C11
            Gate(P(932.70f,1072.65f),P(943.53f,1074.62f)); // w307670356 D4
            Gate(P(909.50f,1060.90f),P(893.15f,1039.04f)); // w497521807 D5A
            Gate(P(1003.35f,1100.96f),P(1020.30f,1104.03f)); // w497521811 D1
            Gate(P(1086.10f,1129.55f),P(1102.98f,1130.93f)); // w497521814 E2A
            Gate(P(1158.73f,1155.92f),P(1175.75f,1134.57f)); // w497521816 E5B
            Gate(P(1250.91f,1217.63f),P(1263.56f,1195.16f)); // w497521819 E6
            Gate(P(1310.16f,1239.73f),P(1330.47f,1221.50f)); // w497521804 E9A
        }
        void Gate(Vector3 a,Vector3 b){
            var ax=(b-a).normalized;var mid=Vector3.Lerp(a,b,.48f);var side=Left(ax);
            Slab(a-ax*.43f,mid+ax*.52f,3.55f,4.34f,7.72f,Light,Rib);
            Slab(mid,b,3.24f,4.31f,7.42f,Alloy,Rib);
            for(int s=-1;s<=1;s+=2){
                var x=a+side*(s*1.791f);var y=mid+side*(s*1.791f);
                Frieze(s>0?x:y,s>0?y:x,5.12f,7.21f,Sea,Window,3.8f);
            }
            Drum(16,1.93f,1.93f,4.21f,7.82f,Charcoal,Metal,b.x,b.z);
            Drum(16,2.01f,2.01f,7.82f,8.09f,Shell,Metal,b.x,b.z);
            var p=b-ax*1.32f;
            Rod(At(p,-1.49f),At(p,4.71f),.52f,Alloy,7);
            Box(2.61f,1.97f,-.23f,.52f,Graphite,Metal,p.x,p.z);
        }
        void NorthHall(){
            Body(Bravo,13.05f,Deck,Smoke);
            Body(Alpha,12.83f,Pitch,Ocean,true,4.12f);
            Body(Charlie,12.97f,Deck,Smoke,true,4.17f);
            Body(Extension,16.72f,Deck,Deep,true,4.51f);
            foreach(var bay in new[]{Bay0,Bay1,Bay2,Bay3,Bay4,Bay5,Bay6})
                Body(bay,17.74f,Seam,Smoke,false,4.49f);
            Body(FirstClass,8.02f,Alloy,Smoke);
            Body(Corridor,10.26f,Alloy,Ocean,false,4.31f);
            Body(Office,12.55f,Seam,Smoke,true,4.35f);
            Upper(Offices,12.77f,35.52f,Deep,Alloy,7);
            Body(CD,13.21f,Deck,Ocean,true,4.46f);
            // The T2 wings remain present during the refurbishment. Newer
            // mapping represents them as buildings rather than terminals.
            Body(Crossover,14.08f,Alloy,Smoke,true,4.11f);
            Body(End,14.22f,Alloy,Smoke,true,4.18f);
            Body(D,21.77f,Slate,Ocean,true,4.25f);
            Body(Ewing,21.75f,Slate,Ocean,true,4.34f);
            float angle=yaw;yaw=angle+.357f;
            Satellite(115.32f,615.85f,.247f);
            Satellite(467.93f,615.79f,-.247f);
            // The twin spines of B keep the two mapped light wells open.
            Vault(P(154,656),P(245,749),11.83f,13,2.22f,Sea,9);
            Vault(P(430,656),P(339,749),11.83f,13,2.22f,Sea,9);
            Vault(P(267,767),P(267,932),9.6f,13,2.62f,Light,10);
            Vault(P(332,765),P(332,949),9.6f,13,2.62f,Light,10);
            for(int i=0;i<4;i++){
                float x=204+i*53.59f;
                Box(45.17f,15.08f,35.49f,36.92f,Light,Metal,x,990.58f);
                if(near)Services(x,990.58f,34.88f,7.91f,36.9f,1.4f);
            }
            // A and A+ are separate. The west end of A turns at the
            // remote apron. A+ has a black horizontal visor and seven spurs.
            Vault(P(-655,559),P(-318,559),8.86f,12.8f,1.47f,Alloy,18);
            Vault(P(-286,582),P(31,900),8.35f,12.8f,1.75f,Alloy,23);
            Box(573.41f,14.52f,16.57f,17.43f,Charcoal,Metal,-429,973.29f);
            Box(586.83f,.72f,13.32f,15.87f,Onyx,Rib,-428.6f,960.03f);
            if(near){
                for(int i=0;i<25;i++){
                    float x=-710.24f+i*23.47f;
                    Services(x,973.28f,13.94f,6.35f,17.41f,1.66f);
                    Box(20.53f,2.84f,17.37f,17.81f,Blue,Wall,x,978.04f);
                }
                for(int i=0;i<8;i++)Services(-628.21f+i*41.82f,552.58f,12.22f,4.13f,12.8f,1.24f);
                for(int i=0;i<7;i++)Services(886.52f+i*23.31f,i<2?696.24f:713.47f,10.5f,7.29f,13.13f,1.62f);
            }
            Box(16.17f,4.83f,6.04f,11.73f,Smoke,Wall,815.11f,769.51f,.784f);
            // A slightly raised flight of planted roof trays turns at the
            // entrance and breaks around the transverse office bar.
            for(int i=0;i<12;i++){
                float x=-12.58f+46.08f*i;
                float h=i<5?12.83f:i<10?13.05f:12.97f;
                Box(45.67f,28.64f,h-.18f,13.57f,0x788059,Metal,x,1050.11f);
                if(!near)continue;
                Box(44.32f,1.61f,13.52f,13.68f,OldWhite,Metal,x,1043.72f);
                for(int s=-1;s<=1;s+=2)Box(.49f,27.88f,13.54f,13.73f,Seam,Metal,x+s*21.58f,1050.11f);
                if(i%3==2)Services(x-3.28f,1056.33f,14.11f,3.57f,13.51f,1.22f);
            }
            for(int i=0;i<3;i++){
                float x=19.73f+i*54.59f;
                Vault(P(x,995.87f),P(x,1029.77f),15.86f,12.79f,1.84f,Sea,5);
                if(near)Services(x+17.91f,1015.39f,9.72f,12.6f,12.79f,1.44f);
            }
            Forecourt();
            for(int i=0;i<5;i++){
                bool centre=i==2;float x=1363.06f+(i-2)*(centre?73.8f:i%2==0?70.42f:75.43f);
                SecondVault(x,centre?84.46f:64.98f,centre?848.21f:807.58f,centre?28.98f:26.71f);
            }
            // Stepped annular service cores at the two ends of the hall.
            for(int i=0;i<2;i++){
                float x=i==0?1126.61f:1596.3f,y=i==0?14.08f:14.22f;
                for(int s=-1;s<=1;s+=2){
                    Box(122.37f,15.74f,y-.08f,y+2.62f,Seam,Metal,x,756.73f+s*40.41f);
                    Box(9.15f,64.48f,y-.06f,y+2.53f,Light,Rib,x+s*56.55f,756.73f);
                    if(near)Services(x+30.76f*s,794.54f,19.36f,6.77f,y+2.57f,1.28f);
                }
                Box(15.09f,67.01f,y-.06f,y+2.49f,Seam,Rib,x,756.73f);
            }
            yaw=angle;
        }
        void Satellite(float x,float z,float turn){
            Vector3[] Rim(float r,float y)=>Ring(6,r,y,turn,1,x,z);
            Loft(Rim(35.68f,12.97f),Rim(35.68f,14.57f),Light,Metal);
            Loft(Rim(35.68f,14.57f),Rim(34.38f,14.93f),Shell,Metal);
            Loft(Rim(34.38f,14.93f),Rim(23.07f,15.19f),Deck,Metal);
            Loft(Rim(23.07f,15.19f),Rim(22.95f,18.87f),Charcoal,Wall);
            Loft(Rim(22.95f,18.87f),Rim(9.46f,21.74f),OldWhite,Metal);
            Loft(Rim(9.46f,21.74f),Rim(6.73f,23.62f),Sea,Window);
            Drum(12,4.52f,4.42f,23.59f,24.21f,Light,Metal,x,z);
            if(!near)return;
            var a=Rim(35.71f,0);var b=Rim(23.15f,0);var c=Rim(9.52f,0);
            for(int k=0;k<6;k++){
                int j=(k+1)%6;
                Rails(a[k],a[j],14.62f,Alloy,true);
                Rod(At(b[k],18.94f),At(c[k],21.81f),.184f,Porcelain,4);
                for(int u=0;u<6;u++){
                    var p=Vector3.Lerp(b[k],b[j],u/6f);
                    Rod(At(p,15.02f),At(p,19.07f),.132f,Light,4);
                }
            }
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            void Lane(Vector3 centre,float heading,float length,float width){
                var d=Rotate(E*(length*.5f),heading);
                deck.Span(centre-d,centre+d,width);
            }
            Lane(Rotate(V(243.3f,6.33f,1083.29f),.357f),.357f,561.97f,27.11f);
            Lane(V(606.85f,7.48f,-1320.38f)+Rotate(P(4.9f,-64.51f),.7475f),.7475f,303.25f,28.66f);
            return deck.Graded(origin);
        }
        void Forecourt(){
            Box(562.18f,29.63f,5.1f,6.2f,Seam,Stone,243.3f,1083.29f);
            Box(561.97f,27.11f,6.17f,6.33f,Road,Stone,243.3f,1083.29f);
            // Projecting folded canopy over the old departure kerb.
            for(int i=0;i<12;i++){
                float x=-37.27f+46.79f*i;
                var p=V(x,17.74f,1098.41f);var q=V(x+23.395f,18.37f,1091.16f);var r=V(x+46.79f,17.74f,1098.41f);
                var a=V(x,18.63f,1067.31f);var b=V(x+23.395f,18.63f,1067.31f);var d=V(x+46.79f,18.63f,1067.31f);
                Roof(a,b,q,p,0x77815c,Metal,true);Roof(b,d,r,q,0x7c8767,Metal,true);
                Rod(p,q,.55f,Light,5);Rod(q,r,.55f,Light,5);
                Truss(P(x,1068.5f),P(x,1097.97f),16.23f,17.79f,5,Alloy,.175f);
                for(int s=0;s<2;s++){
                    float u=x+s*23.395f,z=1089.2f;
                    Rod(V(u,-2.18f,z),V(u,6.02f,z),.88f,Concrete,near?10:5);
                    Rod(V(u,6.2f,z),V(u,14.2f,z),.485f,Light,near?10:5);
                    Rod(V(u,14.12f,z),V(u,17.89f,z+6.18f),.311f,Seam,6);
                    Rod(V(u,14.12f,z),V(u,18.16f,z-8.56f),.307f,Seam,6);
                    if(!near)continue;
                    Rod(V(u,-1.92f,1074),V(u,6.21f,1074),.73f,Concrete,8);
                    Edge(P(u+2,1082),P(u+9,1082),6.368f,.15f,Shell,Paint);
                }
            }
            Box(561.94f,3.58f,12.55f,18.71f,Deep,Wall,243.28f,1067.31f);
            Box(562.41f,4.94f,18.69f,19.42f,Alloy,Metal,243.28f,1067.31f);
            if(near)Sign(P(290.2f,1069.16f),-E,13.3f,2.18f,"FRA T1",Shell);
        }
        void SecondVault(float x,float span,float end,float peak){
            float eave=21.69f;int n=near?20:10;
            Vector3 Arc(int i,float z){
                float u=2f*i/n-1;
                return V(x+u*span*.5f,eave+(peak-eave)*(1-u*u),z);
            }
            for(int i=0;i<n;i++){
                var a=Arc(i,703.93f);var b=Arc(i+1,703.93f);
                var c=Arc(i+1,end);var d=Arc(i,end);
                bool glass=i>=n*.4f && i<n*.6f;
                Roof(a,b,c,d,glass?Sea:Shell,glass?Window:Metal);
                // Taper the end walls into the outside curve without an
                // inverted zero-height edge at the spring point.
                Quad(b+U*-.29f,a+U*-.29f,a,b,Light,Metal);
                Quad(d+U*-.29f,c+U*-.29f,c,d,Light,Metal);
                Quad(At(P(b.x,b.z),21.1f),At(P(a.x,a.z),21.1f),a-U*.29f,b-U*.29f,Smoke,Wall);
                Quad(At(P(d.x,d.z),21.1f),At(P(c.x,c.z),21.1f),c-U*.29f,d-U*.29f,Smoke,Wall);
                if(!near)continue;
                if(i%2==0)Rod(a,d,.118f,Alloy,4);
                Rod(a,b,.264f,Light,5);Rod(d,c,.264f,Light,5);
                if(glass)for(int j=1;j<13;j++)Rod(Vector3.Lerp(a,d,j/13f),Vector3.Lerp(b,c,j/13f),.112f,Seam,4);
                for(int k=0;k<2;k++){
                    var p=k==0?a:d;
                    Rod(At(P(p.x,p.z),6.23f),p,.172f,Light,6);
                }
            }
        }
        // The long-distance station sits between carriageways. Model the
        // elevated building, the cut-back lower storeys and the transfer hall.
        void Railway(){
            Body(RailBridge,11.65f,Deck,Smoke,false,6.21f);
            Upper(AirRail,11.53f,17.74f,Ocean,Alloy,1);
            float angle=yaw;var pos=origin;
            yaw=angle+.357f;
            Box(17.91f,53.73f,6.71f,11.07f,Smoke,Wall,246.82f,1095.31f);
            Box(18.7f,54.53f,10.98f,11.77f,Light,Rib,246.82f,1095.31f);
            for(int s=-1;s<=1;s+=2){
                float x=246.82f+s*8.95f;
                Truss(P(x,1070),P(x,1119),6.84f,10.97f,7,Light,.171f);
                Rod(V(x,-1.36f,1117.19f),V(x,6.97f,1117.19f),.69f,Seam,7);
            }
            Vault(P(246.72f,1121.6f),P(246.72f,1209.91f),15.09f,11.59f,2.86f,Sky,12);
            Vault(P(264.46f,1213.63f),P(264.46f,1286.64f),41.23f,11.59f,6.91f,Sky,11);
            Box(73.62f,17.41f,6.14f,12.04f,Smoke,Wall,251.75f,1290.19f);
            Box(74.12f,16.82f,11.97f,12.61f,Light,Metal,251.75f,1290.17f);
            for(int i=0;i<=5;i++){
                float x=216.11f+i*13.96f;
                Rod(V(x,-1.91f,1290.67f),V(x,6.25f,1290.67f),.713f,Alloy,8);
            }
            origin=pos+Rotate(P(-316.58f,1297.30f),angle);yaw=angle+.287f;
            // Vary the west and east radii independently over the rail curve.
            Vector3[] Hull(float r,float y,float length){
                int n=near?16:8;
                var ring=new Vector3[(n+1)*2];
                for(int k=0;k<=n;k++){
                    float t=Mathf.PI*(.5f-k/(float)n);
                    float u=Mathf.Cos(t),v=Mathf.Sin(t);
                    ring[k]=V(length-r*1.38f+r*1.38f*u,y,r*v);
                    ring[k+n+1]=V(-length+r*1.36f-r*1.36f*u,y,1.92f-r*v*.695f);
                }
                return ring;
            }
            var bottom=Hull(23.7f,7.14f,325.1f);
            for(int k=0;k<bottom.Length;k++)
                m.Tri(World(V(0,7.14f,0)),World(bottom[(k+1)%bottom.Length]),World(bottom[k]),Charcoal,Metal);
            Loft(bottom,Hull(26.73f,10.09f,330),Alloy,Metal,false);
            for(int i=0;i<5;i++){
                float z=10.09f+i*6.37f,t=i*.64f;
                float r=26.73f+5.77f*Mathf.Sin(t);
                float r2=26.73f+5.77f*Mathf.Sin(t+.64f);
                float half=330+6.76f*Mathf.Sin(t);
                float half2=330+6.76f*Mathf.Sin(t+.64f);
                var a=Hull(r,z,half);var b=Hull(r2,z+5.25f,half2);
                Loft(a,b,i%2==0?Ocean:Smoke,Wall,false);
                Loft(b,Hull(r2,z+6.37f,half2),Light,Metal,false);
                if(!near)continue;
                for(int k=0;k<a.Length;k++){
                    int j=(k+1)%a.Length;
                    int count=Mathf.CeilToInt((a[j]-a[k]).magnitude/6.41f);
                    for(int m=0;m<count;m++)
                        Rod(Vector3.Lerp(a[k],a[j],m/(float)count),Vector3.Lerp(b[k],b[j],m/(float)count),.159f,Seam,4);
                }
            }
            Loft(Hull(26.39f,41.94f,329.6f),Hull(23.54f,43.46f,325.92f),Seam,Metal);
            for(int i=0;i<2;i++){
                float x0=i==0?-290:127,x1=i==0?36:292;
                Vault(P(x0,1.09f),P(x1,1.09f),21.13f,43.41f,2.31f,Sea,i==0?36:18);
                if(near)for(int j=0;j<(i==0?9:5);j++){
                    float x=x0+13.57f+33.74f*j;
                    Services(x,-13.56f,15.18f,4.52f,43.41f,1.33f);
                }
            }
            // Uninterrupted north/south concourse at the transfer overpass.
            Vault(P(81.3f,-21.14f),P(81.3f,22.41f),71.8f,43.44f,2.62f,Sky,6);
            for(int i=0;i<18;i++){
                float x=-296.63f+i*34.83f;
                for(int s=-1;s<=1;s+=2){
                    var foot=V(x,-1.92f,s*13.73f);
                    Rod(foot,V(x,7.49f,s*15.22f),1.55f,Concrete,near?10:5);
                    for(int d=-1;d<=1;d+=2)Rod(foot,V(x+d*7.22f,7.52f,s*15.64f),.79f,Seam,6);
                }
            }
            origin=pos;yaw=angle;
        }
        void Towers(){
            Body(TowerHouse,10.72f,Alloy,Smoke,true,3.64f);
            var pos=origin;float angle=yaw;
            origin=pos+Rotate(P(-1066.95f,483.35f),angle);yaw=angle+.348f;
            Box(6.83f,8.19f,10.56f,48.47f,Light,Stone);
            Box(1.82f,.16f,11.51f,47.56f,Navy,Wall,0,-4.13f);
            // Offset equipment floor with a rear escape stair, two
            // cantilever braces and a narrower watch deck above it.
            for(int s=-1;s<=1;s+=2){
                Rod(V(2.97f,38.72f,s*2.57f),V(14.26f,48.34f,s*5.27f),.485f,Light,6);
                Rod(V(-3.12f,38.79f,s*2.37f),V(-7.84f,48.3f,s*4.33f),.388f,Seam,6);
            }
            var baseRing=Rect(27.58f,14.68f,48.22f,4.57f,0);
            Quad(baseRing[3],baseRing[2],baseRing[1],baseRing[0],Alloy,Metal);
            Loft(baseRing,Rect(27.58f,14.68f,54.68f,4.57f,0),Shell,Rib);
            Box(19.13f,12.62f,54.62f,59.62f,Deep,Wall,2.93f,0);
            Box(20.93f,13.36f,59.58f,60.03f,Graphite,Metal,3.18f,0);
            Drum(16,5.18f,7.08f,59.86f,61.03f,Steel,Metal);
            Drum(16,7.92f,7.92f,60.98f,61.73f,Light,Metal);
            Drum(16,6.62f,7.48f,61.71f,66.61f,Smoke,Window);
            Drum(16,7.87f,7.87f,66.58f,67.27f,Charcoal,Metal);
            Drum(16,7.86f,6.79f,67.27f,67.62f,Alloy,Metal);
            Rod(V(1.03f,67.5f,1.2f),V(1.03f,69.94f,1.2f),.109f,Light,6);
            Drum(8,.18f,.18f,69.72f,70,Russet,Metal,1.03f,1.2f);
            if(near){
                for(int i=0;i<16;i++){
                    float t=Mathf.PI*i/8f;
                    Rod(Polar(6.73f,61.62f,t),Polar(7.56f,66.75f,t),.125f,Graphite,5);
                    Rails(Polar(7.73f,0,t),Polar(7.73f,0,t+.392699f),61.71f,Steel,true);
                }
                for(int i=0;i<15;i++){
                    float y=10.69f+2.51f*i;int sign=i%2==0?1:-1;
                    var a=V(-4.42f,y,sign*2.16f);var b=V(-4.42f,y+2.51f,-sign*2.16f);
                    Rod(a,b,.321f,Alloy,4);
                    Box(2.38f,1.38f,y-.13f,y+.08f,Alloy,Metal,-4.43f,sign*2.49f);
                    var c=a-E*.73f;var d=b-E*.73f;
                    Rod(c,c+U*.98f,.055f,Steel,4);Rod(c+U*.98f,d+U*.98f,.055f,Steel,4);
                    for(int j=0;j<8;j++){
                        var p=Vector3.Lerp(a,b,j/8f);
                        Box(1.55f,.578f,p.y-.067f,p.y+.056f,Light,Metal,p.x,p.z);
                    }
                }
                var line=Rect(26.99f,14.08f,0,4.57f,0);
                for(int i=0;i<4;i++)Rails(line[i],line[(i+1)%4],54.65f,Seam,true);
                for(int i=-4;i<=4;i++)for(int s=-1;s<=1;s+=2)
                    Rod(V(2.93f+2.13f*i,54.6f,s*6.33f),V(2.93f+2.13f*i,59.75f,s*6.33f),.146f,Charcoal,4);
            }
            origin=pos;yaw=angle;
            // The 69 m apron tower is rectangular. A dark projecting glazed
            // control room wraps the apron-facing side underneath the crown.
            Ribbon(SouthShaft,-3.71f,68.13f,0xacaeac,Rib,Deck);
            origin=pos+Rotate(P(557.17f,-1101.47f),angle);yaw=angle+.349f;
            Box(7.91f,20.02f,67.98f,69,Light,Metal);
            Box(11.21f,14.28f,55.33f,56.73f,Charcoal,Metal,-1.62f,2.94f);
            Loft(Rect(10.43f,13.62f,56.64f,-1.68f,2.91f),Rect(12.44f,15.1f,62.91f,-2.32f,3.37f),Navy,Window);
            Box(13.08f,15.59f,62.85f,63.76f,Onyx,Metal,-2.45f,3.49f);
            if(near){
                for(int j=0;j<15;j++){
                    float y=14.29f+j*3.43f;
                    if(j<12)Box(7.67f,20.03f,y-.12f,y+.09f,Slate,Metal);
                    Box(.82f,.28f,y+.78f,y+1.94f,Charcoal,Window,0,-9.97f);
                }
                for(int i=0;i<=6;i++){
                    float z=i/6f;
                    Rod(V(-6.93f,56.52f,Mathf.Lerp(-3.9f,9.72f,z)),V(-8.57f,62.98f,Mathf.Lerp(-4.17f,10.92f,z)),.139f,Charcoal,5);
                }
                for(int i=-2;i<=2;i++)Rod(V(-1.68f+2.1f*i,56.55f,9.77f),V(-2.32f+2.46f*i,62.97f,10.98f),.139f,Graphite,4);
            }
            origin=pos;yaw=angle;
        }
        // r14397742. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan South=new Plan(19,28,new int[]{
            40893, -124009, 54303, -111729, 56413, -110949, 75003, -111639, 78243, -113119, 76623, -116679, 80383,
            -120759, 73163, -127419, 72253, -126429, 70713, -127859, 72113, -129369, 57153, -143229, 49263, -134709,
            48613, -135309, 46233, -132729, 46903, -132119, 45993, -131129, 47573, -129659, 39903, -126149, 59313,
            -118789, 60923, -117289, 61833, -118279, 61243, -118819, 63633, -121389, 65783, -119399, 61263, -114499,
            59353, -114429, 57903, -114959, 70253, -127359, 71793, -125939, 66613, -120299, 65053, -121739
        },new int[]{
            27, 1, 2, 5, 3, 4, 8, 6, 7, 9, 10, 11, 17, 23, 12, 22, 20, 21, 23, 31, 28, 24, 31, 23, 17, 12, 15, 15, 13, 14,
            15, 16, 17, 17, 18, 0, 30, 3, 5, 29, 6, 8, 28, 11, 12, 20, 22, 19, 31, 24, 30, 13, 15, 12, 19, 0, 1, 19, 22,
            23, 23, 17, 19, 19, 1, 27, 28, 12, 23, 0, 19, 17, 11, 28, 9, 26, 27, 2, 29, 9, 28, 25, 26, 2, 9, 29, 8, 3, 25,
            2, 6, 29, 5, 3, 24, 25, 5, 29, 30, 3, 30, 24
        });
        // r69086. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Bravo=new Plan(169,173,new int[]{
            751, 114452, 4201, 105072, 1611, 104132, 2451, 98992, 791, 98372, 1131, 97472, 1691, 97682, 1841, 97622, 1991,
            97222, 1841, 97042, 1361, 96862, 1491, 96512, 1061, 96032, 2791, 91342, 4241, 91872, 3571, 96402, 5091, 96972,
            7911, 89342, 7741, 89272, 7811, 87242, 7161, 87002, 8461, 83492, 8571, 83432, 8871, 84092, 9421, 83842, 9781,
            84622, 10151, 84452, 10261, 84682, 10751, 84462, 10501, 83902, 12701, 82902, 12821, 82582, 12391, 81622,
            16191, 79672, 16961, 81382, 17831, 80992, 17041, 79242, 20641, 77612, 20511, 77332, 23431, 77572, 23211,
            77682, 23361, 78022, 23701, 77862, 24011, 78532, 24931, 78122, 24531, 77242, 25971, 75012, 26051, 75012,
            26041, 75102, 26401, 75132, 26411, 74772, 27151, 74822, 27201, 73942, 26251, 73902, 25101, 71942, 25371,
            71552, 24991, 71302, 25451, 70652, 24761, 70182, 24151, 71002, 21471, 70452, 21261, 69982, 21101, 70052,
            20811, 69412, 20001, 69772, 20421, 70692, 18881, 72802, 18781, 72582, 16911, 73422, 17031, 73702, 12491,
            75802, 12881, 76832, 10621, 77842, 7011, 76492, 7081, 76292, 6871, 75802, -169, 73172, -669, 73432, -729,
            73592, -4229, 72282, -5249, 70062, -4249, 69602, -5509, 66832, -5099, 66642, -5179, 66472, -4799, 66292,
            -5229, 65342, -5919, 65652, -7149, 62952, -7049, 60652, -6859, 61062, -6509, 60902, -6739, 60402, -6019,
            60082, -6269, 59532, -6419, 59602, -6609, 59182, -7589, 59622, -9609, 58132, -9569, 57692, -9909, 57662,
            -9849, 56982, -10589, 56912, -10629, 57312, -10769, 57302, -10829, 57962, -13149, 58952, -13579, 58652,
            -13769, 58912, -14379, 58482, -14859, 59162, -13989, 59772, -14199, 62612, -14329, 62662, -14389, 62532,
            -14689, 62662, -14479, 63122, -15089, 63392, -14749, 64132, -13949, 63762, -11739, 65242, -12179, 65442,
            -11449, 67062, -10969, 66842, -8919, 71372, -9179, 71482, -9059, 71742, -8859, 71642, -8579, 72272, -9099,
            72502, -8819, 73132, -8319, 72902, -7839, 73952, -8089, 74062, -6999, 76472, -6649, 76312, -4989, 79982,
            -5609, 80262, -4699, 82282, -5629, 82732, -5669, 82952, -5599, 83052, -5509, 83072, -4899, 82832, -5349,
            84062, -6369, 84612, -6359, 84832, -6209, 84952, -6069, 84932, -5589, 84722, -6019, 85902, -6839, 86262,
            -7029, 86402, -7079, 86532, -7069, 86682, -6979, 86772, -6819, 86812, -6279, 86622, -8389, 92442, -9059,
            92462, -9709, 94262, -11609, 93572, -14279, 97642, -16519, 96832, -17769, 100432, -12959, 102242, -13139,
            102752, -18749, 103362, -20019, 106682, -2809, 86962, 831, 88312, 381, 89552, -3269, 88202, 4691, 86212, 5131,
            86372, 5701, 84822, 7721, 83842, 6631, 86802, 6181, 86642, 5311, 88992, 4581, 88722, 3711, 91072, 2991, 90802
        },new int[]{
            0, 1, 2, 2, 3, 4, 9, 6, 7, 7, 8, 9, 10, 11, 12, 170, 182, 173, 173, 174, 175, 177, 178, 179, 179, 180, 181,
            181, 182, 13, 14, 15, 16, 14, 17, 18, 18, 19, 20, 22, 23, 24, 24, 25, 26, 26, 27, 28, 32, 30, 31, 33, 34, 35,
            36, 37, 38, 39, 40, 41, 42, 43, 44, 47, 48, 49, 50, 51, 52, 54, 55, 56, 56, 57, 58, 60, 61, 62, 62, 63, 64,
            66, 67, 68, 69, 70, 71, 73, 74, 75, 78, 76, 77, 135, 78, 79, 131, 79, 80, 80, 81, 82, 82, 83, 84, 84, 85, 86,
            89, 90, 91, 95, 93, 94, 95, 96, 97, 98, 99, 100, 103, 101, 102, 103, 104, 105, 106, 107, 108, 108, 109, 110,
            113, 114, 115, 116, 117, 118, 120, 121, 122, 127, 125, 126, 131, 129, 130, 132, 133, 134, 136, 137, 138, 142,
            139, 140, 140, 141, 142, 148, 145, 146, 146, 147, 148, 156, 152, 153, 155, 153, 154, 153, 155, 156, 158, 159,
            160, 160, 161, 162, 162, 163, 164, 166, 167, 168, 166, 0, 2, 6, 9, 5, 181, 13, 14, 17, 14, 16, 29, 26, 28, 30,
            32, 29, 33, 35, 36, 39, 41, 42, 42, 44, 45, 47, 49, 50, 50, 52, 53, 59, 56, 58, 65, 62, 64, 66, 68, 69, 76,
            73, 75, 173, 169, 170, 87, 84, 86, 89, 91, 92, 93, 95, 92, 101, 103, 100, 111, 108, 110, 113, 115, 116, 116,
            118, 119, 120, 122, 123, 125, 127, 124, 129, 131, 128, 132, 134, 135, 143, 139, 142, 149, 145, 148, 152, 156,
            151, 151, 156, 157, 165, 162, 164, 0, 166, 168, 5, 9, 10, 179, 181, 14, 179, 18, 20, 26, 29, 24, 54, 66, 38,
            39, 42, 45, 46, 47, 50, 46, 53, 54, 56, 59, 54, 62, 65, 60, 33, 71, 32, 136, 73, 78, 84, 87, 82, 97, 92, 95,
            105, 100, 103, 108, 111, 106, 112, 113, 116, 112, 119, 120, 80, 127, 128, 79, 131, 132, 139, 143, 138, 145,
            149, 144, 151, 157, 150, 162, 165, 160, 165, 166, 2, 12, 5, 10, 18, 179, 14, 176, 20, 21, 32, 24, 29, 69, 38,
            66, 46, 39, 45, 53, 46, 50, 66, 59, 60, 60, 65, 66, 76, 78, 73, 123, 82, 87, 92, 97, 89, 100, 105, 98, 112,
            106, 111, 119, 112, 116, 131, 80, 128, 169, 144, 149, 169, 157, 172, 4, 160, 165, 165, 2, 4, 5, 12, 4, 179,
            20, 177, 24, 32, 22, 54, 39, 46, 59, 66, 54, 169, 173, 138, 123, 87, 88, 88, 89, 97, 106, 98, 105, 98, 106,
            112, 79, 132, 135, 157, 169, 150, 160, 4, 158, 20, 176, 177, 38, 69, 36, 54, 38, 39, 136, 175, 73, 82, 123,
            124, 112, 97, 98, 88, 112, 120, 127, 80, 124, 172, 157, 158, 158, 4, 12, 73, 22, 72, 71, 36, 69, 182, 170,
            171, 97, 112, 88, 150, 169, 149, 171, 12, 13, 36, 71, 33, 176, 73, 175, 88, 120, 123, 72, 32, 71, 21, 73, 176,
            82, 124, 80, 32, 72, 22, 78, 135, 136, 22, 73, 21, 175, 136, 138, 138, 173, 175, 143, 169, 138, 182, 171, 13,
            144, 169, 143, 172, 12, 171, 12, 172, 158
        });
        // w124998679. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan FirstClass=new Plan(19,19,new int[]{
            -65814, 100549, -65484, 101019, -64974, 101479, -64594, 101679, -64184, 101789, -63504, 101839, -62924,
            101769, -62404, 101629, -61994, 101439, -61254, 100979, -60844, 100629, -59964, 99549, -59424, 98499, -59204,
            97819, -58934, 96469, -58914, 95329, -63954, 93679, -65764, 98349, -66064, 99649
        },new int[]{
            4, 1, 2, 2, 3, 4, 17, 5, 6, 17, 7, 8, 17, 9, 10, 17, 12, 13, 16, 13, 14, 14, 15, 16, 1, 17, 18, 1, 18, 0, 17,
            4, 5, 17, 8, 9, 17, 11, 12, 13, 16, 17, 17, 1, 4, 17, 10, 11, 17, 6, 7
        });
        // w34851898. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Alpha=new Plan(205,205,new int[]{
            -80630, 30779, -80490, 30419, -79560, 30769, -79710, 31169, -79370, 31479, -78560, 31949, -78440, 31609,
            -76930, 32169, -76790, 31799, -75800, 32169, -75950, 32549, -75590, 32909, -74850, 33369, -74720, 33019,
            -72250, 33939, -71460, 34599, -71090, 34759, -70970, 34429, -68530, 35349, -68150, 35679, -67330, 36139,
            -67220, 35849, -64770, 36759, -64320, 37119, -63610, 37519, -63490, 37219, -61920, 37809, -61760, 37379,
            -60810, 37739, -60970, 38179, -60550, 38539, -59830, 38929, -59710, 38619, -58160, 39209, -58020, 38819,
            -57060, 39179, -57220, 39599, -56840, 39939, -56120, 40349, -56000, 40009, -54470, 40589, -54320, 40199,
            -53340, 40569, -53510, 41019, -52340, 41759, -52190, 41339, -50630, 41919, -50470, 42259, -50800, 42409,
            -47510, 49619, -48000, 49839, -48160, 49499, -48300, 49559, -48150, 49909, -48660, 50139, -48530, 50549,
            -48490, 50529, -48400, 50719, -47250, 50199, -46680, 51439, -45630, 50959, -45070, 52179, -46130, 52659,
            -45170, 54759, -46340, 55289, -46170, 55729, -46050, 55929, -44880, 55399, -43700, 57989, -42640, 57509,
            -42070, 58759, -43130, 59239, -42200, 61279, -43370, 61819, -43170, 62259, -42000, 61719, -41200, 63459,
            -40150, 62979, -39580, 64219, -40640, 64699, -39700, 66759, -40870, 67289, -40640, 67799, -39470, 67259,
            -38720, 68909, -37670, 68429, -37070, 69739, -37790, 70319, -36960, 72139, -38360, 72769, -38160, 73209,
            -36760, 72579, -34450, 77659, -35830, 78279, -35650, 78679, -34270, 78049, -33600, 79519, -32900, 79389,
            -29540, 86769, -29400, 87389, -29350, 88019, -29390, 88629, -29770, 89849, -30140, 90389, -30560, 90869,
            -31040, 91279, -31590, 91609, -32170, 91859, -32800, 92009, -33420, 92059, -34090, 92019, -34670, 91869,
            -42000, 89109, -42160, 89509, -38260, 90989, -38630, 92269, -39340, 94009, -40930, 98579, -32460, 101529,
            -31340, 101969, -31500, 102409, -20030, 106689, -18750, 103359, -13150, 102749, -12970, 102239, -17780,
            100429, -16530, 96839, -14290, 97639, -12740, 95309, -24320, 90849, -24640, 90149, -24750, 90199, -25310,
            88969, -25110, 88879, -25960, 87009, -24830, 86499, -25110, 85889, -26260, 86409, -27050, 84669, -27950,
            85079, -28490, 83899, -27570, 83479, -28450, 81539, -27330, 81029, -27600, 80449, -28740, 80969, -29540,
            79229, -30500, 79659, -31040, 78469, -30090, 78039, -30930, 76189, -29740, 75649, -29950, 75169, -31200,
            75739, -33500, 70679, -32310, 70139, -32570, 69569, -33760, 70109, -34500, 68479, -35530, 68949, -36100,
            67699, -35080, 67229, -35980, 65259, -34770, 64709, -35000, 64219, -36180, 64749, -36980, 62989, -37830,
            63379, -38420, 62089, -37590, 61709, -38460, 59799, -37290, 59269, -37540, 58709, -38700, 59239, -39500,
            57499, -40470, 57939, -41050, 56679, -40110, 56249, -41250, 53729, -40830, 53539, -40250, 54799, -40080,
            54719, -40650, 53459, -40190, 53249, -40450, 52679, -41510, 53159, -42460, 50989, -43620, 51509, -44220,
            50179, -43120, 49679, -43650, 48519, -42470, 47979, -42660, 47559, -42440, 47459, -43220, 45739, -42570,
            45439, -43900, 42529, -44600, 42849, -45140, 41659, -46640, 42339, -47300, 40869, -47830, 41109, -48050,
            40679, -81460, 28199, -82200, 30189
        },new int[]{
            2, 3, 4, 4, 5, 6, 6, 7, 8, 9, 10, 11, 11, 12, 13, 17, 15, 16, 21, 19, 20, 25, 23, 24, 25, 26, 27, 28, 29, 30,
            30, 31, 32, 32, 33, 34, 35, 36, 37, 37, 38, 39, 39, 40, 41, 45, 43, 44, 47, 48, 49, 53, 51, 52, 56, 54, 55,
            53, 57, 58, 58, 59, 60, 61, 62, 63, 63, 64, 65, 65, 66, 67, 67, 68, 69, 70, 71, 72, 75, 73, 74, 75, 76, 77,
            78, 79, 80, 83, 81, 82, 83, 84, 85, 86, 87, 88, 88, 89, 90, 92, 93, 94, 95, 96, 97, 114, 112, 113, 118, 116,
            117, 119, 120, 121, 125, 123, 124, 126, 127, 128, 129, 130, 131, 132, 133, 134, 134, 135, 136, 137, 138, 139,
            140, 141, 142, 142, 143, 144, 145, 146, 147, 148, 149, 150, 150, 151, 152, 154, 155, 156, 157, 158, 159, 160,
            161, 162, 165, 163, 164, 165, 166, 167, 168, 169, 170, 173, 171, 172, 173, 174, 175, 176, 177, 178, 179, 180,
            181, 182, 183, 184, 185, 186, 187, 188, 189, 190, 190, 191, 192, 192, 193, 194, 194, 195, 196, 197, 198, 199,
            199, 200, 201, 2, 203, 1, 1, 204, 0, 2, 4, 6, 9, 11, 13, 15, 17, 14, 19, 21, 18, 23, 25, 22, 28, 30, 32, 35,
            37, 39, 43, 45, 42, 51, 53, 50, 54, 56, 53, 63, 65, 67, 73, 75, 72, 81, 83, 80, 88, 90, 91, 92, 94, 95, 112,
            114, 111, 110, 116, 118, 119, 121, 122, 123, 125, 122, 126, 128, 129, 134, 136, 137, 142, 144, 145, 150, 152,
            153, 154, 156, 157, 163, 165, 162, 171, 173, 170, 179, 181, 182, 182, 184, 185, 190, 192, 194, 194, 196, 197,
            8, 203, 2, 204, 1, 203, 2, 6, 8, 9, 13, 14, 203, 17, 18, 27, 21, 22, 22, 25, 27, 28, 32, 34, 35, 39, 41, 47,
            202, 46, 58, 50, 53, 57, 53, 56, 185, 67, 178, 170, 77, 168, 160, 83, 85, 154, 88, 91, 148, 95, 97, 115, 111,
            114, 116, 111, 115, 125, 119, 122, 125, 126, 129, 99, 137, 139, 147, 142, 145, 92, 150, 153, 86, 157, 159, 78,
            165, 167, 70, 173, 175, 179, 182, 185, 49, 194, 199, 194, 197, 199, 9, 203, 8, 17, 203, 9, 17, 9, 14, 21, 27,
            18, 41, 202, 35, 50, 58, 49, 176, 67, 69, 77, 170, 75, 162, 83, 160, 148, 97, 147, 116, 110, 111, 129, 119,
            125, 137, 99, 134, 142, 147, 140, 86, 159, 85, 80, 165, 78, 72, 173, 70, 178, 179, 185, 201, 47, 199, 203, 27,
            202, 203, 18, 27, 42, 202, 41, 60, 49, 58, 83, 162, 80, 157, 88, 154, 147, 97, 140, 150, 95, 148, 109, 110,
            118, 105, 129, 104, 100, 134, 99, 92, 153, 91, 88, 157, 86, 176, 69, 175, 63, 187, 61, 28, 202, 27, 45, 202,
            42, 188, 60, 187, 154, 91, 153, 140, 98, 139, 108, 109, 118, 103, 129, 131, 75, 170, 72, 178, 67, 176, 187,
            63, 185, 34, 202, 28, 35, 202, 34, 67, 185, 63, 107, 108, 118, 102, 131, 132, 190, 49, 188, 46, 202, 45, 119,
            107, 118, 60, 188, 49, 202, 47, 201, 107, 119, 106, 61, 187, 60, 49, 199, 47, 106, 119, 105, 194, 49, 190,
            129, 105, 119, 70, 175, 69, 104, 129, 103, 173, 72, 170, 103, 131, 102, 168, 77, 167, 132, 101, 102, 78, 167,
            77, 134, 101, 132, 165, 80, 162, 101, 134, 100, 160, 85, 159, 98, 99, 139, 95, 150, 92, 98, 140, 97
        });
        // w34852264. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Charlie=new Plan(71,71,new int[]{
            12130, 118602, 12570, 117422, 15190, 118402, 15160, 118482, 16050, 118822, 19710, 109042, 27420, 111812,
            38530, 106812, 38380, 106462, 42160, 104852, 45370, 103272, 45570, 103692, 49980, 101652, 49120, 99802, 33230,
            107002, 27070, 109852, 23960, 108852, 20260, 107522, 21250, 104902, 29290, 101672, 28870, 100622, 29100,
            100532, 29710, 99962, 41040, 95402, 40850, 94932, 40010, 95272, 39320, 93542, 38960, 93692, 39460, 94932,
            38240, 95422, 38430, 95892, 34790, 97362, 34560, 96802, 33280, 97312, 33010, 96632, 32730, 96742, 33210,
            97922, 29350, 99472, 28750, 100112, 27330, 100682, 27180, 100312, 27460, 100202, 27230, 99622, 25470, 100332,
            25200, 99672, 24850, 99812, 25120, 100492, 24190, 100862, 24530, 101682, 21630, 102852, 21290, 101992, 19940,
            102542, 19680, 101892, 19310, 102042, 19560, 102682, 18720, 103022, 19070, 103892, 16130, 105072, 15870,
            104402, 14440, 104962, 14070, 104022, 13680, 104172, 14050, 105112, 13750, 105232, 12920, 104572, 11610,
            105082, 11490, 105412, 7450, 103942, 6710, 105992, 4200, 105072, 750, 114452
        },new int[]{
            2, 3, 4, 14, 7, 8, 13, 9, 10, 10, 11, 12, 9, 13, 14, 39, 19, 20, 38, 21, 22, 25, 23, 24, 28, 26, 27, 28, 29,
            30, 31, 32, 33, 33, 34, 35, 22, 37, 38, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 54, 52, 53, 54, 55,
            56, 57, 58, 59, 62, 60, 61, 66, 64, 65, 66, 67, 68, 68, 69, 70, 70, 0, 1, 2, 4, 5, 13, 10, 12, 21, 38, 20, 30,
            23, 25, 26, 28, 25, 33, 35, 36, 40, 42, 43, 43, 45, 46, 52, 54, 51, 60, 62, 59, 64, 66, 63, 1, 68, 70, 1, 2,
            5, 9, 14, 8, 25, 28, 30, 31, 33, 36, 39, 40, 43, 43, 46, 48, 56, 51, 54, 57, 59, 62, 68, 1, 66, 63, 1, 5, 7,
            14, 6, 31, 23, 30, 37, 22, 36, 39, 43, 48, 18, 51, 56, 57, 62, 63, 1, 63, 66, 6, 14, 15, 23, 31, 22, 18, 48,
            49, 57, 63, 5, 16, 6, 15, 36, 22, 31, 51, 18, 49, 17, 57, 5, 6, 16, 5, 39, 20, 38, 5, 16, 17, 48, 19, 39, 57,
            17, 56, 19, 48, 18, 56, 17, 18
        });
        // w449557297. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan AirRail=new Plan(4,4,new int[]{
            -22578, 129008, -21078, 124958, -23598, 124128, -25058, 128308
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w50084049. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Extension=new Plan(77,77,new int[]{
            -86279, 73041, -87219, 75561, -85779, 76091, -85979, 76651, -85179, 76951, -84979, 76411, -81969, 77531,
            -82149, 78011, -81029, 78431, -80849, 77941, -77329, 79251, -77499, 79721, -76389, 80141, -76219, 79671,
            -74769, 80211, -73859, 77711, -42169, 89511, -42009, 89111, -34679, 91861, -34099, 92021, -33429, 92061,
            -32799, 92011, -32169, 91861, -31599, 91611, -31049, 91281, -30559, 90871, -29769, 89851, -29399, 88631,
            -29359, 88021, -29409, 87391, -29539, 86761, -32899, 79391, -33769, 79581, -34289, 78441, -36349, 79381,
            -36699, 79191, -37239, 80191, -37819, 81021, -38479, 81781, -39209, 82481, -40009, 83101, -40879, 83621,
            -41789, 84061, -42739, 84401, -43729, 84651, -45209, 84841, -46279, 84821, -47339, 84701, -48629, 84401,
            -55969, 81571, -55409, 79981, -56249, 79701, -56779, 81311, -62729, 79081, -62139, 77511, -62969, 77191,
            -63529, 78781, -70689, 76111, -70099, 74531, -71019, 74201, -71589, 75781, -78769, 73111, -78169, 71541,
            -79059, 71211, -79639, 72791, -86849, 70141, -86269, 68521, -87159, 68181, -87779, 69801, -94919, 67101,
            -94329, 65511, -95239, 65181, -95829, 66761, -101079, 64851, -100479, 63251, -101289, 62941, -102839, 66971
        },new int[]{
            0, 1, 2, 5, 3, 4, 6, 7, 8, 13, 11, 12, 13, 14, 15, 45, 16, 17, 20, 18, 19, 23, 20, 21, 21, 22, 23, 29, 24, 25,
            25, 26, 27, 25, 28, 29, 32, 30, 31, 32, 33, 34, 34, 35, 36, 49, 50, 51, 56, 54, 55, 57, 58, 59, 61, 62, 63,
            68, 66, 67, 69, 70, 71, 73, 74, 75, 3, 5, 2, 6, 8, 9, 11, 13, 10, 20, 23, 18, 24, 29, 23, 28, 25, 27, 37, 32,
            36, 32, 34, 36, 49, 51, 52, 54, 56, 53, 57, 59, 60, 61, 63, 64, 66, 68, 65, 69, 71, 72, 73, 75, 76, 2, 5, 0,
            64, 9, 61, 10, 13, 15, 40, 17, 18, 18, 23, 29, 32, 37, 30, 16, 49, 52, 6, 64, 5, 65, 0, 64, 69, 0, 68, 76, 69,
            72, 72, 73, 76, 9, 64, 6, 61, 10, 15, 18, 29, 30, 15, 52, 53, 10, 61, 9, 68, 0, 65, 0, 69, 76, 61, 15, 60, 38,
            30, 37, 60, 15, 57, 5, 64, 0, 16, 48, 49, 39, 30, 38, 57, 15, 56, 56, 15, 53, 18, 30, 39, 16, 52, 15, 18, 39,
            40, 16, 47, 48, 17, 40, 41, 16, 46, 47, 17, 41, 42, 16, 45, 46, 17, 42, 43, 17, 44, 45, 17, 43, 44
        });
        // w502428878. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Corridor=new Plan(12,12,new int[]{
            42041, 108532, 42541, 108342, 42321, 107762, 42711, 107612, 42761, 107732, 43281, 107562, 42161, 104852,
            41671, 105072, 42531, 107182, 42161, 107332, 41311, 105232, 40821, 105452
        },new int[]{
            0, 1, 2, 3, 4, 5, 8, 6, 7, 9, 10, 11, 9, 0, 2, 8, 5, 6, 0, 9, 11, 5, 8, 3, 8, 9, 2, 2, 3, 8
        });
        // w502428879. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Office=new Plan(19,19,new int[]{
            38291, 110924, 39171, 110574, 39221, 110694, 43371, 109104, 43351, 109054, 44771, 108494, 44731, 108384,
            45601, 108044, 45471, 107704, 44591, 108054, 44541, 107924, 42661, 108634, 42541, 108334, 42041, 108534,
            42151, 108814, 39091, 110094, 38671, 110284, 38711, 110384, 38161, 110604
        },new int[]{
            11, 3, 4, 4, 5, 6, 6, 7, 8, 4, 10, 11, 14, 12, 13, 17, 15, 16, 17, 18, 0, 14, 3, 11, 9, 6, 8, 12, 14, 11, 1,
            15, 17, 17, 0, 1, 6, 9, 4, 15, 2, 14, 2, 15, 1, 10, 4, 9, 3, 14, 2
        });
        // w572153980. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Bay0=new Plan(8,8,new int[]{
            -61972, 77569, -61342, 75929, -61702, 75789, -61532, 75329, -61912, 75189, -62092, 75659, -62342, 75559,
            -62962, 77189
        },new int[]{
            0, 1, 2, 2, 3, 4, 5, 6, 7, 7, 0, 2, 2, 4, 5, 5, 7, 2
        });
        // w572153982. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Bay1=new Plan(8,8,new int[]{
            -55236, 80046, -54626, 78386, -54946, 78276, -54776, 77806, -55156, 77666, -55336, 78146, -55636, 78036,
            -56246, 79696
        },new int[]{
            0, 1, 2, 2, 3, 4, 5, 6, 7, 5, 0, 2, 2, 4, 5, 0, 5, 7
        });
        // w572174939. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Bay2=new Plan(8,8,new int[]{
            -100356, 63289, -99756, 61669, -100076, 61549, -99896, 61059, -100256, 60929, -100436, 61419, -100696, 61319,
            -101296, 62949
        },new int[]{
            0, 1, 2, 2, 3, 4, 5, 6, 7, 7, 0, 2, 2, 4, 5, 5, 7, 2
        });
        // w572174940. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Bay3=new Plan(8,8,new int[]{
            -94255, 65540, -93645, 63860, -94015, 63720, -93855, 63290, -94215, 63160, -94365, 63600, -94635, 63500,
            -95245, 65180
        },new int[]{
            0, 1, 2, 2, 3, 4, 5, 6, 7, 7, 0, 2, 2, 4, 5, 5, 7, 2
        });
        // w572174941. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Bay4=new Plan(8,8,new int[]{
            -86195, 68550, -85585, 66920, -85935, 66790, -85745, 66280, -86085, 66150, -86285, 66680, -86555, 66580,
            -87165, 68180
        },new int[]{
            0, 1, 2, 2, 3, 4, 5, 6, 7, 5, 0, 2, 2, 4, 5, 0, 5, 7
        });
        // w572174942. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Bay5=new Plan(8,8,new int[]{
            -78104, 71562, -77504, 69932, -77864, 69792, -77674, 69292, -78084, 69142, -78264, 69642, -78454, 69562,
            -79064, 71212
        },new int[]{
            0, 1, 2, 5, 3, 4, 5, 6, 7, 7, 0, 2, 3, 5, 2, 5, 7, 2
        });
        // w572174943. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Bay6=new Plan(8,8,new int[]{
            -70048, 74554, -69438, 72924, -69798, 72794, -69628, 72334, -69998, 72194, -70168, 72634, -70398, 72544,
            -71018, 74194
        },new int[]{
            0, 1, 2, 5, 3, 4, 5, 6, 7, 7, 0, 2, 3, 5, 2, 5, 7, 2
        });
        // w942640216. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Juliet=new Plan(93,93,new int[]{
            -16610, -91849, -13800, -99509, -11240, -100689, -10660, -99429, -6450, -101359, -5750, -99839, -6430, -99519,
            -5260, -96959, -4260, -97429, -6120, -101519, 1300, -104939, 2000, -103439, 1290, -103109, 2470, -100559,
            3510, -101039, 1630, -105089, 9990, -108939, 10660, -107479, 10000, -107169, 11170, -104609, 12160, -105069,
            10310, -109089, 18450, -112839, 19100, -111409, 18430, -111089, 19610, -108539, 20600, -108999, 18770,
            -112989, 27150, -116849, 27790, -115449, 27120, -115139, 28310, -112589, 29310, -113049, 27480, -116999,
            33670, -119859, 34310, -118479, 33620, -118169, 34810, -115619, 35810, -116079, 33980, -119999, 37030,
            -121409, 36720, -122079, 40900, -124009, 39910, -126149, 35730, -124219, 35450, -124839, 31320, -122929,
            30670, -124329, 31360, -124659, 30170, -127209, 29150, -126739, 31000, -122789, 25890, -120429, 25260,
            -121809, 25940, -122129, 24760, -124689, 23760, -124229, 25580, -120279, 18530, -117029, 17900, -118389,
            18590, -118709, 17410, -121269, 16400, -120799, 18200, -116889, 8730, -112519, 8130, -113839, 8810, -114159,
            7630, -116719, 6620, -116249, 8410, -112369, 50, -108519, -540, -109799, 120, -110109, -1050, -112679, -2050,
            -112209, -280, -108359, -7700, -104939, -8280, -106199, -7590, -106519, -8770, -109089, -9780, -108609, -8020,
            -104789, -12240, -102849, -11630, -101529, -14080, -100399, -15260, -102949, -14590, -103269, -15770, -105829,
            -16750, -105369, -14120, -99659, -15980, -94599, -16680, -94859, -17640, -92229
        },new int[]{
            2, 3, 4, 5, 6, 7, 11, 12, 13, 17, 18, 19, 23, 24, 25, 29, 30, 31, 35, 36, 37, 39, 40, 41, 41, 42, 43, 44, 45,
            46, 47, 48, 49, 53, 54, 55, 59, 60, 61, 65, 66, 67, 71, 72, 73, 77, 78, 79, 81, 82, 83, 85, 86, 87, 90, 91,
            92, 5, 7, 8, 11, 13, 14, 17, 19, 20, 23, 25, 26, 29, 31, 32, 35, 37, 38, 44, 41, 43, 47, 49, 50, 53, 55, 56,
            59, 61, 62, 65, 67, 68, 71, 73, 74, 77, 79, 80, 85, 87, 88, 90, 92, 0, 9, 5, 8, 15, 11, 14, 21, 17, 20, 27,
            23, 26, 33, 29, 32, 39, 35, 38, 41, 44, 39, 51, 47, 50, 57, 53, 56, 63, 59, 62, 69, 65, 68, 75, 71, 74, 81,
            77, 80, 89, 85, 88, 1, 90, 0, 5, 9, 4, 11, 15, 10, 17, 21, 16, 23, 27, 22, 29, 33, 28, 35, 39, 34, 39, 44, 46,
            47, 51, 46, 53, 57, 52, 59, 63, 58, 65, 69, 64, 71, 75, 70, 77, 81, 76, 85, 89, 84, 90, 1, 89, 81, 9, 76, 69,
            16, 21, 63, 22, 27, 51, 33, 34, 34, 39, 46, 33, 51, 52, 22, 63, 64, 9, 75, 76, 4, 83, 2, 1, 84, 89, 84, 1, 2,
            75, 9, 10, 69, 15, 16, 57, 28, 33, 51, 34, 46, 21, 64, 69, 83, 4, 81, 84, 2, 83, 75, 10, 15, 58, 27, 28, 33,
            52, 57, 15, 70, 75, 9, 81, 4, 64, 21, 22, 28, 57, 58, 15, 69, 70, 27, 58, 63
        });
        // w942640217. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Hotel=new Plan(70,70,new int[]{
            40500, -70528, 41490, -73238, 42970, -72698, 45250, -78898, 46610, -78398, 46500, -78098, 48140, -77498,
            48370, -78118, 45370, -79228, 48260, -87058, 49620, -86548, 49530, -86298, 51170, -85698, 51380, -86278,
            48380, -87378, 51170, -94918, 52520, -94418, 52330, -93898, 53970, -93298, 54290, -94148, 51290, -95248,
            53550, -101388, 54910, -100888, 54720, -100368, 56360, -99768, 56670, -100608, 53670, -101718, 55210, -105888,
            56570, -105388, 56380, -104868, 58020, -104258, 58330, -105108, 55340, -106218, 55730, -107298, 55150,
            -107508, 56420, -110948, 54310, -111728, 53040, -108288, 52460, -108498, 50090, -102088, 48680, -102618,
            48870, -103128, 47230, -103738, 46920, -102888, 49960, -101758, 48000, -96468, 46600, -96988, 46800, -97508,
            45160, -98108, 44840, -97258, 47880, -96138, 45610, -90008, 44220, -90528, 44410, -91048, 42770, -91648,
            42460, -90798, 45490, -89678, 41860, -79888, 40480, -80398, 40560, -80618, 38920, -81218, 38720, -80678,
            41730, -79558, 39640, -73908, 41150, -73358, 40290, -70988, 37440, -72018, 37520, -72228, 35840, -72838,
            35650, -72288
        },new int[]{
            1, 2, 3, 4, 5, 6, 4, 7, 8, 10, 11, 12, 10, 13, 14, 16, 17, 18, 22, 23, 24, 28, 29, 30, 32, 33, 34, 37, 35, 36,
            37, 38, 39, 40, 41, 42, 46, 47, 48, 52, 53, 54, 58, 59, 60, 58, 61, 62, 62, 63, 64, 66, 67, 68, 7, 4, 6, 13,
            10, 12, 16, 18, 19, 22, 24, 25, 28, 30, 31, 35, 37, 34, 40, 42, 43, 46, 48, 49, 52, 54, 55, 61, 58, 60, 66,
            68, 69, 3, 4, 8, 9, 10, 14, 20, 16, 19, 26, 22, 25, 32, 28, 31, 27, 34, 37, 44, 40, 43, 50, 46, 49, 56, 52,
            55, 57, 58, 62, 0, 66, 69, 57, 3, 8, 50, 15, 20, 16, 20, 15, 22, 26, 21, 28, 32, 27, 27, 37, 39, 40, 44, 39,
            46, 50, 45, 52, 56, 51, 1, 62, 64, 66, 0, 65, 57, 8, 9, 51, 14, 15, 39, 21, 26, 34, 27, 32, 20, 44, 45, 3, 57,
            62, 3, 62, 1, 1, 65, 0, 56, 9, 14, 26, 27, 39, 20, 45, 50, 9, 56, 57, 65, 1, 64, 44, 20, 21, 21, 39, 44, 14,
            51, 56, 15, 50, 51
        });
        // w942640218. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Golf=new Plan(4,4,new int[]{
            90058, -78682, 93298, -80162, 78238, -113122, 74998, -111642
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w1574201565. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SouthMarket=new Plan(6,6,new int[]{
            39905, -126150, 40895, -124010, 54305, -111725, 56415, -110950, 59310, -118785, 47575, -129665
        },new int[]{
            4, 1, 2, 2, 3, 4, 1, 5, 0, 5, 1, 4
        });
        // w1574201566. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SouthScreen=new Plan(4,4,new int[]{
            61830, -118275, 46900, -132115, 45990, -131135, 60920, -117295
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1339147186. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SkyStation=new Plan(4,4,new int[]{
            74575, -137840, 64050, -147605, 62115, -145510, 72635, -135755
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w1569535300. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan JulietHall=new Plan(8,8,new int[]{
            35730, -124215, 35445, -124835, -12230, -102850, -10650, -99425, 37025, -121405, 36715, -122075, 40895,
            -124010, 39905, -126150
        },new int[]{
            0, 1, 2, 5, 3, 4, 0, 6, 7, 3, 5, 2, 6, 0, 5, 0, 2, 5
        });
        // w1569570505. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan HotelHall=new Plan(8,8,new int[]{
            52460, -108500, 39640, -73910, 42965, -72700, 55730, -107295, 55145, -107510, 54715, -106340, 52615, -107130,
            53040, -108290
        },new int[]{
            5, 1, 2, 5, 3, 4, 6, 7, 0, 3, 5, 2, 1, 6, 0, 1, 5, 6
        });
        // w942640215. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SouthShaft=new Plan(4,4,new int[]{
            55700, -111210, 55020, -109345, 55730, -109085, 56415, -110950
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w129836215. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan TowerHouse=new Plan(6,6,new int[]{
            -108335, 55610, -105200, 46945, -106985, 46300, -107935, 48875, -109890, 54330, -109440, 55210
        },new int[]{
            3, 1, 2, 0, 3, 4, 4, 5, 0, 3, 0, 1
        });
        // w643536706. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan TowerShaft=new Plan(22,22,new int[]{
            -106770, 49085, -106555, 49075, -106355, 49005, -106180, 48880, -106045, 48715, -105965, 48515, -105945,
            48300, -105985, 48090, -106080, 47900, -106225, 47745, -106410, 47640, -106620, 47585, -106835, 47595,
            -107035, 47665, -107210, 47790, -107345, 47955, -107425, 48155, -107445, 48370, -107405, 48580, -107310,
            48770, -107160, 48925, -106975, 49035
        },new int[]{
            20, 1, 2, 5, 3, 4, 3, 5, 6, 10, 7, 8, 8, 9, 10, 10, 11, 12, 6, 14, 3, 14, 15, 16, 20, 17, 18, 18, 19, 20, 20,
            21, 0, 20, 2, 3, 10, 6, 7, 14, 10, 13, 17, 14, 16, 3, 17, 20, 1, 20, 0, 13, 10, 12, 17, 3, 14, 10, 14, 6
        });
        // w158528588. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Offices=new Plan(7,7,new int[]{
            -12965, 102240, 3135, 107920, 3920, 108275, 4715, 106115, -18715, 97900, -19410, 99850, -17775, 100435
        },new int[]{
            1, 2, 3, 6, 4, 5, 3, 0, 1, 0, 4, 6, 4, 0, 3
        });
        // w1307457494. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan CD=new Plan(49,49,new int[]{
            72810, 102290, 72775, 102380, 72610, 102320, 73200, 100585, 68180, 98710, 68445, 98005, 66115, 96445, 65765,
            97380, 65925, 97440, 65855, 97635, 60180, 95515, 60360, 95035, 57960, 93460, 57615, 94375, 57760, 94430,
            57690, 94620, 52005, 92490, 52230, 91865, 50315, 90565, 50180, 90960, 49735, 90825, 49475, 91545, 49140,
            91450, 48000, 91950, 47695, 91180, 47240, 91330, 46920, 90560, 46035, 89930, 45885, 89970, 46905, 92290,
            47180, 92220, 47605, 93180, 46340, 93770, 47240, 95690, 46625, 95975, 47005, 96785, 47395, 96605, 47165,
            96115, 47360, 96025, 49595, 100800, 50955, 100165, 50670, 99560, 56845, 96670, 62205, 98605, 61055, 101635,
            71380, 105525, 71540, 105095, 74010, 106010, 75135, 103155
        },new int[]{
            2, 3, 4, 8, 5, 6, 6, 7, 8, 14, 11, 12, 12, 13, 14, 19, 17, 18, 19, 20, 21, 21, 22, 23, 23, 24, 25, 28, 26, 27,
            26, 28, 29, 31, 32, 33, 37, 34, 35, 35, 36, 37, 41, 39, 40, 4, 45, 46, 1, 47, 48, 48, 0, 1, 5, 8, 4, 11, 14,
            10, 17, 19, 16, 26, 29, 25, 34, 37, 33, 39, 41, 38, 45, 4, 44, 47, 1, 46, 9, 4, 8, 10, 14, 15, 16, 19, 21, 30,
            25, 29, 33, 37, 38, 16, 41, 42, 2, 46, 1, 44, 4, 9, 42, 10, 15, 31, 16, 21, 25, 30, 23, 16, 33, 38, 4, 46, 2,
            43, 9, 10, 31, 23, 30, 16, 38, 41, 44, 9, 43, 42, 15, 16, 23, 31, 21, 10, 42, 43, 33, 16, 31
        });
        // w34852292. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan D=new Plan(27,27,new int[]{
            83220, 117295, 95440, 121870, 94115, 125665, 98095, 127060, 103115, 113560, 99565, 112270, 100335, 110190,
            100335, 110025, 100280, 109890, 100215, 109795, 100100, 109750, 99975, 109725, 99855, 109740, 99725, 109805,
            99635, 109910, 98845, 112000, 95080, 110575, 92265, 109550, 92995, 107515, 93145, 107575, 93270, 107265,
            90950, 106090, 90725, 106670, 92010, 107165, 91245, 109170, 86865, 107530, 84735, 113080
        },new int[]{
            1, 2, 3, 1, 4, 5, 10, 7, 8, 10, 8, 9, 14, 11, 12, 14, 12, 13, 6, 15, 5, 1, 16, 17, 18, 19, 20, 23, 21, 22, 24,
            25, 26, 26, 0, 1, 4, 1, 3, 11, 7, 10, 7, 14, 6, 23, 20, 21, 17, 26, 1, 15, 6, 14, 14, 7, 11, 20, 23, 18, 5,
            15, 1, 17, 18, 23, 16, 1, 15, 17, 23, 24, 26, 17, 24
        });
        // w34852314. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Ewing=new Plan(32,32,new int[]{
            115250, 118080, 116000, 116065, 116160, 116120, 116275, 115825, 114750, 114940, 114530, 115510, 115030,
            115710, 114275, 117705, 110405, 116290, 107605, 115235, 108345, 113210, 108505, 113270, 108610, 112955,
            106800, 112050, 105830, 111605, 105450, 112645, 106170, 112925, 106200, 112810, 106805, 113030, 106925,
            112685, 107355, 112850, 106605, 114865, 103115, 113560, 98095, 127060, 102080, 128575, 103095, 125745, 103360,
            124950, 103385, 124800, 115185, 129225, 116405, 125910, 116990, 126120, 119410, 119605
        },new int[]{
            1, 2, 3, 6, 4, 5, 10, 11, 12, 17, 13, 14, 17, 15, 16, 17, 18, 19, 27, 22, 23, 23, 24, 25, 25, 26, 27, 27, 28,
            29, 29, 30, 31, 6, 3, 4, 20, 12, 13, 15, 17, 14, 23, 25, 27, 0, 29, 31, 3, 6, 1, 13, 17, 19, 22, 27, 21, 7,
            29, 0, 0, 1, 6, 20, 13, 19, 9, 21, 27, 0, 6, 7, 12, 20, 10, 8, 29, 7, 9, 10, 20, 29, 8, 27, 21, 9, 20, 27, 8,
            9
        });
        // w4742746. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Station=new Plan(54,54,new int[]{
            -61860, 118635, -62550, 118640, -62810, 118735, -63055, 118865, -63320, 119065, -63560, 119310, -63750,
            119585, -63925, 119995, -64010, 120425, -64015, 120660, -64000, 120880, -63940, 121155, -63810, 121490,
            -63685, 121715, -63495, 121965, -63260, 122190, -60680, 123215, -56825, 124670, -47005, 128215, -44165,
            129285, -28520, 134060, -12420, 138815, -11260, 139145, -6825, 140300, -4425, 140845, -1885, 141380, -1260,
            141420, -950, 141380, -640, 141295, -345, 141155, -65, 140940, 220, 140580, 325, 140390, 930, 138370, 965,
            138025, 940, 137655, 875, 137465, 790, 137275, 610, 137005, 265, 136675, -130, 136410, -2255, 135540, -4130,
            134815, -5540, 134295, -9755, 132890, -12575, 132070, -17780, 130480, -20415, 129645, -22580, 129005, -31735,
            126430, -38310, 124505, -48880, 121570, -53865, 120350, -58830, 119205
        },new int[]{
            0, 1, 2, 0, 3, 4, 0, 5, 6, 9, 7, 8, 11, 9, 10, 9, 11, 12, 0, 13, 14, 0, 16, 53, 51, 18, 50, 49, 19, 20, 43,
            22, 23, 27, 32, 26, 32, 27, 31, 31, 28, 30, 28, 29, 30, 26, 32, 25, 38, 33, 34, 34, 35, 36, 34, 37, 38, 33,
            39, 40, 24, 41, 42, 22, 43, 44, 20, 47, 48, 17, 51, 52, 15, 0, 14, 3, 0, 2, 5, 0, 4, 0, 9, 12, 13, 0, 12, 51,
            17, 18, 46, 20, 21, 33, 25, 32, 28, 31, 27, 33, 40, 25, 37, 34, 36, 25, 40, 41, 21, 44, 45, 20, 48, 49, 16, 0,
            15, 7, 0, 6, 9, 0, 7, 19, 50, 18, 25, 41, 24, 39, 33, 38, 23, 42, 43, 20, 46, 47, 17, 53, 16, 53, 17, 52, 42,
            23, 24, 21, 45, 46, 19, 49, 50, 44, 21, 22
        });
        // w1571764456. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan RailBridge=new Plan(10,10,new int[]{
            -22415, 120820, -25060, 128305, -20415, 129645, -17780, 130480, -17315, 129055, -15145, 123345, -18360,
            122260, -15215, 113795, -16780, 113210, -19895, 121715
        },new int[]{
            9, 1, 2, 2, 3, 4, 4, 5, 6, 6, 7, 8, 1, 9, 0, 2, 4, 6, 6, 8, 9, 9, 2, 6
        });
        // w1574201552. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Checkin=new Plan(4,4,new int[]{
            57155, -143230, 49260, -134710, 64220, -120850, 72110, -129370
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // T2 connector outline. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Crossover=new Plan(4,4,new int[]{
            75034, 103093, 71417, 112790, 83307, 117225, 86924, 107527
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // T2 connector outline. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan End=new Plan(4,4,new int[]{
            118817, 119423, 115200, 129121, 127399, 133671, 131016, 123973
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        static readonly Plan[] Footprints={
            South, Bravo, FirstClass, Alpha, Charlie, AirRail, Extension, Corridor, Office, Bay0, Bay1, Bay2, Bay3, Bay4,
            Bay5, Bay6, Juliet, Hotel, Golf, SouthMarket, SouthScreen, SkyStation, JulietHall, HotelHall, SouthShaft,
            TowerHouse, TowerShaft, Offices, CD, D, Ewing, Station, RailBridge, Checkin, Crossover, End
        };
    }
}
