using UnityEngine;

namespace ReCivil {
    // Milano Malpensa. Surveyed plans, roads and passenger links adapted
    // from © OpenStreetMap contributors, ODbL 1.0. Distances in metres.
    public sealed class TerminalLIMC : Form {
        public const double Lat=45.6277487,Lon=8.7143034;
        public const double TwoLat=45.6473668,TwoLon=8.7228171;
        public const double TowerLat=45.62057611655,TowerLon=8.71518209914;
        const float Axis=.195476876f;
        const int Shell=0xe1d7c4,Seam=0xb8c0c1,Alloy=0x899499,Light=0xd7dad6,
            Charcoal=0x28343b,Ice=0x93adbb,Blue=0x36566b,Smoke=0x284858,Slate=0x52636b,
            Warm=0xb6a187,Concrete=0xb4a693,Road=0x555c60,Pewter=0x8a8f8d,Glaze=0x427481,
            Ink=0x1c3445,Zinc=0xb8b6af,Studio=0xf6f0dd,Leaf=0x869067,LeafDark=0x465755,
            Taxi=0xf4c645,Signal=0xc24c36,Jet=0xe7e5e0,Orange=0xed7226,Apron=0x73685d;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalLIMC(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians+Axis){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var form=new TerminalLIMC(target,origin,radians,detail);
            form.Hall();
            form.Satellites();
            form.Frontage();
            form.Interchange();
        }
        public static void BuildTwo(Batch target,Vector3 origin,float radians,bool detail){
            new TerminalLIMC(target,origin,radians,detail).NorthTerminal();
        }
        public static void BuildTower(Batch target,Vector3 origin,float radians,bool detail){
            new TerminalLIMC(target,origin,radians,detail).Control();
        }
        public static bool Covers(float east,float north){
            if(north>1900){
                var q=Rotate(P(east-662.03f,north-2181.435f),-Axis);
                if(CheckIn.Has(q.x,q.z))return true;
                return (q.x>-74&&q.x< -63&&q.z> -205&&q.z<45)||
                       (q.x> -73&&q.x<71&&q.z> -205&&q.z< -195)||
                       (q.x> -22&&q.x< -11&&q.z>4&&q.z<36);
            }
            if(north< -650){
                var q=Rotate(P(east-68.328f,north+797.555f),-Axis);
                return q.x*q.x+q.z*q.z<137 || Office.Has(q.x,q.z) || ServiceWing.Has(q.x,q.z);
            }
            if(east< -400||east>300||north< -513||north>492)return false;
            var p=Rotate(P(east,north),-Axis);
            return OneOutline.Has(p.x,p.z)||Hotel.Has(p.x,p.z)||NorthCanopy.Has(p.x,p.z)||
                SouthCanopy.Has(p.x,p.z)||NorthPavilion.Has(p.x,p.z)||SouthPavilion.Has(p.x,p.z)||
                Station.Has(p.x,p.z);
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
        void Sign(Vector3 p,Vector3 axis,float y,float h,string label,int c){
            float spacing=.908f*h;
            for(int i=0;i<label.Length;i++){
                var q=p+axis*((i-(label.Length-1)*.5f)*spacing)+U*y;
                void Mark(float a,float b,float d,float e){
                    Rod(q+axis*(h*a)+U*(h*b),q+axis*(h*d)+U*(h*e),.073f*h,c,6);
                }
                switch(label[i]){
                    case 'M':Mark(-.33f,0,-.33f,1);Mark(-.33f,1,0,.49f);Mark(0,.49f,.33f,1);Mark(.33f,1,.33f,0);break;
                    case 'L':Mark(-.27f,1,-.27f,0);Mark(-.27f,0,.31f,0);break;
                    case 'P':Mark(-.27f,0,-.27f,1);Mark(-.27f,1,.27f,1);Mark(.27f,1,.27f,.52f);Mark(.27f,.52f,-.27f,.52f);break;
                    case 'E':Mark(-.27f,0,-.27f,1);Mark(-.27f,1,.27f,1);Mark(-.27f,.5f,.21f,.5f);Mark(-.27f,0,.27f,0);break;
                    case 'S':Mark(.28f,1,-.28f,1);Mark(-.28f,1,-.28f,.5f);Mark(-.28f,.5f,.28f,.5f);Mark(.28f,.5f,.28f,0);Mark(.28f,0,-.28f,0);break;
                    case 'Z':Mark(-.3f,1,.3f,1);Mark(.3f,1,-.3f,0);Mark(-.3f,0,.3f,0);break;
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
        // The hall has a deep glazed elevation between double concrete pylons.
        // The three satellite links leave at a lower level than the main roof.
        void Hall(){
            ClipView(GroundHall,-3.8f,4.78f,Warm,Stone);
            Soffit(Processor,4.78f,Concrete);
            ClipView(Processor,4.78f,5.63f,Shell,Stone);
            for(int j=0;j<Processor.Count;j++){
                var a=Processor.At(j);var b=Processor.At(Processor.Next(j));
                var d=(b-a).normalized;var n=Left(d);float length=(b-a).magnitude;
                Frieze(a,b,5.63f,21.8f,Blue,Wall,3.18f);
                if(length<1.2f)continue;
                Skin(a+n*.09f,b+n*.09f,9.92f,10.65f,Charcoal,Metal);
                if(!near)continue;
                for(int k=0;k<4;k++){
                    float h=7.69f+3.36f*k;
                    Skin(a+n*.113f,b+n*.113f,h,h+.11f,Seam,Metal);
                }
                int doors=Mathf.FloorToInt(length/14.6f);
                for(int k=0;k<doors;k++){
                    var t=Vector3.Lerp(a,b,(k+.5f)/doors)-n*4.56f;
                    Skin(t-d*4.74f,t+d*4.74f,.14f,4.08f,Smoke,Window);
                    Edge(t-d*4.79f,t+d*4.79f,4.12f,1.58f,Concrete);
                    for(int s=-1;s<=1;s++)Rod(At(t+d*(s*2.36f),.13f),At(t+d*(s*2.36f),4.1f),.082f,Seam,4);
                }
            }
            Ribbon(Processor,21.8f,22.31f,Alloy,Metal,Pewter);
            // Seven central roof fields terminate in two diagonal bookends.
            for(int i=0;i<7;i++){
                float z=-221.4f+i*57.65f;
                Barrel(z+28.825f,57.65f,i);
                Portal(z);
            }
            Portal(182.15f);
            for(int s=-1;s<=1;s+=2){
                float z=s>0?224.02f:-262.45f;
                float turn=s>0?.794f:-.788f;
                var mid=P(-109.7f,z);
                Box(108.4f,66.47f,22.19f,23.65f,Zinc,Metal,mid.x,mid.z,turn);
                for(int i=-1;i<=1;i++){
                    var p=mid+Rotate(P(0,i*27.5f),turn);
                    Box(111.16f,8.58f,23.54f,25.45f,Light,Metal,p.x,p.z,turn);
                    if(near)for(int j=-3;j<=3;j++){
                        var q=p+Rotate(P(j*13.27f,0),turn);
                        Box(9.5f,5.62f,25.4f,25.63f,Slate,Metal,q.x,q.z,turn);
                    }
                }
                var a=P(-20.5f,s>0?35:-69);var b=P(-18.26f,s>0?208:-250);
                Walkway(a,b,19.6f,4.98f,9.24f,false);
                Slab(a,b,19.46f,9.15f,9.48f,Leaf,Stone);
                if(near)for(int j=0;j<9;j++){
                    var p=Vector3.Lerp(a,b,(j+.5f)/9);
                    Drum(8,.52f,.65f,-2,5.26f,Concrete,Stone,p.x,p.z);
                    Drum(16,3.5f,3.78f,9.39f,9.81f,Light,Metal,p.x,p.z);
                    Drum(16,3.51f,3.28f,9.8f,9.98f,Glaze,Window,p.x,p.z);
                }
            }
            // Airside rotunda at the dog-leg into the northern satellite.
            Drum(near?32:12,16.37f,16.4f,-2.2f,5.1f,Warm,Stone,-44.17f,248.91f);
            Drum(near?32:12,16.45f,16.92f,5.1f,21.9f,Glaze,Wall,-44.17f,248.91f);
            Drum(near?32:12,17.6f,16.94f,21.9f,23.13f,Ice,Metal,-44.17f,248.91f);
            if(near){
                Box(.47f,42.7f,16.41f,21.47f,Ink,Metal,-146.54f,-18.86f);
                Sign(P(-147.09f,-18.86f),-N,17.27f,3.08f,"MALPENSA T1",Studio);
            }
        }
        void Barrel(float z,float span,int bay){
            int n=near?12:4;
            float y=24.28f;
            Vector3 Arc(float x,float t)=>V(x,y+2.32f*(1-t*t),z+span*.5f*t);
            for(int k=0;k<n;k++){
                float a=2f*k/n-1,b=2f*(k+1)/n-1;
                var p=Arc(-151.52f,a);var q=Arc(-151.52f,b);
                var u=Arc(-21.36f,a);var v=Arc(-21.36f,b);
                Roof(p,u,v,q,(bay%3==0?0xaaa79e:0xb9b8ae),Metal);
                Quad(p,q,q-U*.49f,p-U*.49f,Light,Metal);
                Quad(v,u,u-U*.49f,v-U*.49f,Light,Metal);
                if(!near)continue;
                for(int j=0;j<=10;j++){
                    var t=Vector3.Lerp(p,u,j*.1f);var r=Vector3.Lerp(q,v,j*.1f);
                    Rod(At(t,.069f),At(r,.069f),.067f,Light,4);
                }
                Rod(At(p,.054f),At(u,.054f),.062f,Alloy,4);
            }
            foreach(float x in new[]{-150.3f,-22.5f}){
                var p=V(x,21.97f,z-span*.5f);var q=p+N*span;
                Rod(p,q,.28f,Warm,5);
                if(!near)continue;
                for(int j=0;j<20;j++){
                    float a=2f*j/20-1,b=2f*(j+1)/20-1;
                    var l=Arc(x,a);var r=Arc(x,b);
                    var y0=V(x,21.97f,l.z);var y1=V(x,21.97f,r.z);
                    Rod(l,r,.21f,Shell,5);Rod(y0,l,.151f,Shell,5);
                    Rod(j%2==0?y0:l,j%2==0?r:y1,.12f,Studio,5);
                }
            }
            if(!near)return;
            for(int i=0;i<4;i++)Services(-50-i*21.2f,z+15.56f,6.39f,3.58f,25.58f,.93f);
        }
        void Portal(float z){
            Box(135.5f,13.47f,24.15f,28.89f,Shell,Stone,-85.9f,z);
            Box(134.44f,12.39f,28.84f,29.08f,Zinc,Metal,-85.9f,z);
            for(int s=-1;s<=1;s+=2){
                float x=s<0?-151.28f:-20.82f;
                // The deep box girders overhang the kerb. Their feet sit
                // behind the glazed wall so the two traffic levels stay open.
                float foot=s<0?-145.46f:-26.55f;
                for(int j=-1;j<=1;j+=2){
                    Box(5.7f,2.32f,-2.62f,23.26f,Shell,Stone,foot,z+j*5.55f);
                    Loft(Rect(5.7f,2.32f,23.19f,foot,z+j*5.55f),Rect(11.94f,2.32f,25.47f,(foot+x)*.5f,z+j*5.55f),Shell,Stone);
                }
                Box(.26f,10.19f,25.12f,27.84f,Ink,Metal,x+s*2.48f,z);
                if(!near)continue;
                for(int j=0;j<8;j++)Box(.29f,.074f,25.19f,27.77f,Seam,Metal,x+s*2.54f,z+(j-3.5f)*1.18f);
            }
            if(near)for(int k=0;k<9;k++){
                float x=-141.26f+14.13f*k;
                Box(11.44f,7.51f,29.01f,29.28f,Slate,Metal,x,z);
                Box(11.15f,7.22f,29.26f,29.37f,Ice,Window,x,z);
                for(int j=-2;j<=2;j++)Box(.12f,7.31f,29.31f,29.46f,Seam,Metal,x+j*2.02f,z);
            }
        }
        void Satellites(){
            // Two levels in each transfer link. The inner glazing approaches
            // the satellite above the ground service loop.
            Walkway(P(-58.5f,-298.6f),P(35.8f,-376.8f),9.37f,5.48f,15.74f,true);
            Walkway(P(-26.8f,-19.18f),P(39.54f,-18.76f),9.68f,5.4f,15.8f,true);
            Walkway(P(-48.3f,258.72f),P(36.92f,336.68f),11.43f,5.62f,16.13f,true);
            Satellite(South,82.44f,-374.53f,false);
            Satellite(Middle,84.1f,-19.23f,false);
            Satellite(North,87.86f,335.76f,true);
            Finger(P(59.09f,-343.01f),P(59.48f,-312.8f),6.1f,1,0);
            Finger(P(115.43f,-343.8f),P(116.12f,-312.4f),5.8f,1,1);
            Finger(P(125.1f,-348.7f),P(146.04f,-326.5f),8.8f,2,2);
            Finger(P(128.8f,-381f),P(159.53f,-380.6f),5.1f,1,3);
            Finger(P(124.53f,-402.9f),P(145.16f,-423.1f),8.8f,2,4);
            Finger(P(101.7f,-405.18f),P(101.5f,-435.11f),5.24f,1,5);
            Finger(P(61.31f,-404.86f),P(59.14f,-435.21f),5.32f,1,6);
            Finger(P(50.71f,-399.27f),P(29.09f,-421.21f),5.51f,1,7);
            Finger(P(61.08f,11.24f),P(61.77f,43.24f),6.54f,2,8);
            Finger(P(117.68f,11.19f),P(118.45f,42.21f),6.23f,2,9);
            Finger(P(126.97f,7.73f),P(148.74f,30.46f),8.91f,2,10);
            Finger(P(130.41f,-23.94f),P(160.3f,-24.51f),5.37f,1,11);
            Finger(P(126.89f,-45.13f),P(148.27f,-67.59f),8.91f,2,12);
            Finger(P(103.61f,-49.41f),P(103.73f,-76.81f),6.14f,1,13);
            Finger(P(61.48f,-49.34f),P(61.62f,-76.86f),6.62f,1,14);
            Finger(P(50.94f,-42.85f),P(29.67f,-63.45f),5.64f,1,15);
            Finger(P(62.3f,367.12f),P(62.3f,396.12f),6.79f,2,16);
            Finger(P(118.86f,367.32f),P(119.55f,396.78f),5.86f,2,17);
            Finger(P(128.57f,362.08f),P(147.72f,381.78f),9.21f,2,18);
            Finger(P(142.17f,329.51f),P(161.71f,329.76f),5.68f,1,19);
            Finger(P(126.82f,304.73f),P(146.51f,284.41f),8.69f,2,20);
            Finger(P(104.16f,304.02f),P(104.14f,275.11f),6.72f,1,21);
            Finger(P(61.98f,303.99f),P(61.64f,276.23f),6.88f,1,22);
            Finger(P(54.69f,308.62f),P(32.17f,286.23f),5.73f,1,23);
        }
        void Satellite(Plan part,float x,float z,bool north){
            var c=P(x,z);float h=north?16.54f:15.97f;
            // Recess the baggage floor beneath the projecting passenger hall.
            Box(66.83f,43.32f,-3.54f,5.57f,Warm,Stone,x+3.33f,z);
            Soffit(part,5.32f,Apron);
            for(int i=0;i<part.Count;i++){
                var a=part.At(i);var b=part.At(part.Next(i));float span=(b-a).magnitude;
                var n=Left((b-a).normalized);
                Skin(a,b,5.32f,6.83f,Shell,Stone);
                Frieze(a,b,6.83f,h-1.83f,north?Smoke:Ink,Wall,2.36f);
                Skin(a,b,h-1.83f,h,Shell,Metal);
                if(span>10){
                    int bays=Mathf.CeilToInt(span/15.4f);
                    for(int j=0;j<bays;j++){
                        var p=Vector3.Lerp(a,b,(j+.5f)/bays)-n*3.37f;
                        Rod(At(p,-2.35f),At(p,5.46f),.63f,Concrete,near?8:4);
                        if(near)Rod(At(p,3.24f),At(p+n*2.3f,5.43f),.32f,Shell,5);
                    }
                }
                if(!near || span<2)continue;
                Skin(a+n*.062f,b+n*.062f,10.22f,10.61f,Alloy,Metal);
                Edge(a,b,h+.12f,.32f,Light);
                if(span>10)for(int k=0;k<5;k++){
                    var p=Vector3.Lerp(a,b,(k+.37f)/5)+n*.077f;
                    Rod(At(p,h-1.74f),At(p,h-.11f),.056f,Alloy,4);
                }
            }
            Cover(part,h,north?Alloy:Zinc);
            // Two setback lanterns and the circular roof of the stair core.
            void Lantern(float x0,float w,float d,float low,float high){
                Loft(Rect(w,d,low,x0,z),Rect(w-2.24f,d-2.24f,high,x0,z),north?Glaze:Smoke,Window);
                Box(w-1.43f,d-1.43f,high-.13f,high+.48f,Shell,Metal,x0,z);
                Box(w-2.26f,d-2.26f,high+.43f,high+.56f,Zinc,Metal,x0,z);
                if(!near)return;
                for(int s=-1;s<=1;s+=2){
                    for(int k=1;k<13;k++){
                        float t=k/13f-.5f;
                        Rod(V(x0+t*w,low,z+s*d*.5f),V(x0+t*(w-2.24f),high,z+s*(d-2.24f)*.5f),.12f,Seam,4);
                    }
                    for(int k=1;k<8;k++){
                        float t=k/8f-.5f;
                        Rod(V(x0+s*w*.5f,low,z+t*d),V(x0+s*(w-2.24f)*.5f,high,z+t*(d-2.24f)),.117f,Alloy,4);
                    }
                }
            }
            Lantern(x+1.7f,76.7f,46.6f,h-.16f,h+2.41f);
            Lantern(x+9.44f,38.67f,23.19f,h+2.83f,h+4.37f);
            float core=x-19.86f;
            Drum(near?28:12,9.21f,9.21f,h-.23f,h+5.11f,Shell,Stone,core,z-5.55f);
            Drum(near?28:12,9.32f,9.15f,h+5.08f,h+5.58f,Alloy,Metal,core,z-5.55f);
            if(!near)return;
            for(int i=0;i<4;i++)Services(x+1.9f+7.51f*i,z+16.64f,4.89f,3.8f,h+2.89f,.73f);
            // Striped apron masts pick out the four outer corners.
            for(int j=-1;j<=1;j+=2)for(int s=-1;s<=1;s+=2){
                var p=c+P(30.3f*j,24.05f*s);
                for(int i=0;i<7;i++)Rod(At(p,h+2.08f*i),At(p,h+2.08f*(i+1)),.22f,(i&1)==0?Studio:Signal,7);
                Rod(At(p-E*.74f,h+14.51f),At(p+E*.74f,h+14.51f),.17f,Light,4);
            }
        }
        void Walkway(Vector3 a,Vector3 b,float width,float lo,float hi,bool glass){
            var d=(b-a).normalized;var n=Left(d);float w=width*.5f;
            Slab(a,b,width,lo,lo+.6f,Alloy,Metal);
            Slab(a,b,width-.14f,lo+.6f,hi-.44f,glass?Smoke:Shell,glass?Wall:Stone);
            Slab(a,b,width+.29f,hi-.44f,hi,glass?Slate:Light,Metal);
            Quad(At(a-n*w,lo),At(b-n*w,lo),At(b+n*w,lo),At(a+n*w,lo),Apron,Metal);
            if(!near)return;
            int count=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/4.6f));
            for(int k=0;k<count;k++){
                var p=Vector3.Lerp(a,b,(k+.5f)/count);
                for(int s=-1;s<=1;s+=2){
                    var q=p+n*(s*w);
                    Rod(At(q,lo+.36f),At(q,hi-.22f),.115f,glass?Alloy:Seam,4);
                    if(!glass)Skin(q-d*(s*1.21f),q+d*(s*1.21f),lo+1.38f,hi-.92f,Ink,Wall);
                }
                if(glass&&hi-lo>7){
                    var t=At(p,hi+.058f);
                    Rod(t-n*w,t+n*w,.094f,Light,5);
                }
            }
            if(hi-lo>7)for(int s=-1;s<=1;s+=2){
                var v=n*(s*w);
                Rod(At(a+v,lo+4.5f),At(b+v,lo+4.5f),.28f,Shell,4);
            }
        }
        // Each fixed green gallery ends in an independent pivot. A second
        // sleeve on a shared pivot fans to a different aircraft door.
        void Finger(Vector3 root,Vector3 end,float w,int arms,int id){
            var axis=(end-root).normalized;var side=Left(axis);
            Walkway(root-axis*1.82f,end,w,5.1f,9.41f,true);
            Slab(root,end,w+.21f,9.39f,9.69f,LeafDark,Metal);
            for(int k=0;k<arms;k++){
                float s=arms==2?(k==0?-1:1):((id%8)==7?1:-1);
                var pivot=end+side*(arms==2?2.43f*s:0);
                int slices=near?14:6;
                Drum(slices,2.36f,2.36f,-2.12f,8.91f,Warm,Stone,pivot.x,pivot.z);
                Drum(slices,2.49f,2.43f,8.89f,9.44f,Charcoal,Metal,pivot.x,pivot.z);
                Drum(slices,1.43f,1.28f,9.43f,9.72f,Zinc,Metal,pivot.x,pivot.z);
                float turn=(arms==2?(k==0?-.32f:.35f):-.18f)+((id*13)%7)*.037f;
                var dir=(side*s+axis*(.31f+turn)).normalized;
                if(arms==2&&k==0)dir=(axis*.99f-side*.27f).normalized;
                if(arms==2&&k==1)dir=(axis*.41f+side).normalized;
                float len=arms==2?17.74f:16.11f+(id%4)*1.14f;
                var tail=pivot+dir*len;
                var v=Left(dir);var c=At(pivot,6.86f);var d=At(tail,4.76f);
                void Sleeve(float t0,float t1,float width,float height,int tone){
                    var p=Vector3.Lerp(c,d,t0);var q=Vector3.Lerp(c,d,t1);
                    var h=U*(height*.5f);var off=v*(width*.5f);
                    Roof(p-off+h,q-off+h,q+off+h,p+off+h,tone);
                    Quad(p-off-h,q-off-h,q+off-h,p+off-h,Alloy,Metal);
                    for(int j=-1;j<=1;j+=2){
                        var a=(j>0?p:q)+off*j;var b=(j>0?q:p)+off*j;
                        Quad(a-h,b-h,b+h,a+h,tone,Rib);
                        if(!near)continue;
                        Rod(a+h,b+h,.101f,Jet,4);
                        Rod(a-h,b-h,.104f,Alloy,4);
                        for(int u=1;u<=4;u++){
                            var l=Vector3.Lerp(a,b,u*.2f);Rod(l-h,l+h,.064f,Seam,4);
                        }
                    }
                }
                Sleeve(0,.59f,3.28f,3.44f,Jet);
                Sleeve(.58f,1,3.04f,3.22f,Light);
                var foot=Vector3.Lerp(pivot,tail,.81f);
                Drum(slices,1.84f,1.8f,3.02f,6.63f,Jet,Metal,tail.x,tail.z);
                float az=Mathf.Atan2(dir.z,dir.x);
                Box(1.52f,3.5f,3.11f,6.28f,Charcoal,Rib,tail.x+dir.x*1.65f,tail.z+dir.z*1.65f,az);
                Rod(At(foot,.3f),At(foot,3.71f),.43f,Alloy,near?8:4);
                if(!near)continue;
                for(int j=-1;j<=1;j+=2){
                    var p=foot+v*(j*1.1f);
                    Rod(At(p-dir*.31f,.43f),At(p+dir*.31f,.43f),.46f,Charcoal,8);
                }
                Rod(At(foot-v*1.16f,.53f),At(foot+v*1.16f,.53f),.19f,Slate,4);
                var start=At(foot-v*2.36f,3.15f);
                var low=start-dir*5.3f-U*3.08f;
                for(int j=0;j<12;j++){
                    var p=Vector3.Lerp(low,start,(j+.5f)/12);
                    Box(.475f,1.03f,p.y-.12f,p.y,Seam,Metal,p.x,p.z,az);
                }
                for(int j=-1;j<=1;j+=2){
                    var o=v*(j*.5f);Rod(low+o,start+o,.102f,Alloy,4);
                    Rod(low+o+U*.96f,start+o+U*.96f,.062f,Jet,4);
                    for(int a=0;a<4;a++){
                        var p=Vector3.Lerp(low,start,a/3f)+o;Rod(p,p+U*.98f,.054f,Jet,4);
                    }
                }
                Rod(start,At(foot,3.15f),.16f,Alloy,5);
                Box(1.65f,1.47f,6.56f,7.09f,Seam,Metal,tail.x,tail.z,az);
            }
        }
        // A single measured path supplies the pavement, kerbs and bridge
        // clipping. Its north end meets the next, lower layer of the viaduct.
        static Vector3 DriveSide(int i){
            int last=Approach.Length-1;
            var a=Left((Approach[Mathf.Max(1,i)]-Approach[Mathf.Max(0,i-1)]).normalized);
            var b=Left((Approach[Mathf.Min(last,i+1)]-Approach[Mathf.Min(last-1,i)]).normalized);
            float w=4.82f+1.73f*Mathf.Clamp01((250-Mathf.Abs(Approach[i].z))/53);
            return (a+b)*(w/(1+Vector3.Dot(a,b)));
        }
        public static RoadFloor BridgeFloor(Vector2 origin){
            var deck=new RoadFloor.Deck();
            for(int i=1;i<Approach.Length;i++){
                var a=Approach[i-1];var b=Approach[i];
                var p=DriveSide(i-1);var q=DriveSide(i);
                deck.Quad(Rotate(a-p,Axis),Rotate(b-q,Axis),Rotate(b+q,Axis),Rotate(a+p,Axis));
            }
            return deck.Build(origin,RoadFloor.Levels.Second);
        }
        void Frontage(){
            float total=0;
            for(int i=1;i<Approach.Length;i++)total+=(Approach[i]-Approach[i-1]).magnitude;
            float Height(float s){
                float lift=.13f+.132f*Mathf.Min(s,47)+.062f*Mathf.Max(0,s-47);
                return Mathf.Min(11.12f,Mathf.Min(lift,5.64f+.059f*(total-s)));
            }
            float run=0;
            for(int i=1;i<Approach.Length;i++){
                var a=At(Approach[i-1],Height(run));var p=DriveSide(i-1);
                float ds=(Approach[i]-Approach[i-1]).magnitude;run+=ds;
                var b=At(Approach[i],Height(run));var q=DriveSide(i);
                var h=U*.97f;
                Roof(a-p,b-q,b+q,a+p,Road,Stone);
                Quad(a-p-h,b-q-h,b+q-h,a+p-h,Concrete,Stone);
                for(int side=-1;side<=1;side+=2){
                    var c=side>0?a+p:b-q;var d=side>0?b+q:a-p;
                    Quad(c-h,d-h,d,c,Light,Stone);
                    if(side<0 && Mathf.Abs(a.z)<197)continue;
                    Rod(At(c,.38f),At(d,.38f),.434f,Light,near?7:4);
                    if(!near)continue;
                    Rod(At(c,.96f),At(d,.96f),.077f,Alloy,5);
                    int n=Mathf.CeilToInt(ds/4.73f);
                    for(int j=0;j<n;j++){
                        var t=Vector3.Lerp(c,d,j/(float)n);
                        Rod(At(t,.49f),At(t,.99f),.065f,Seam,4);
                    }
                }
                if(!near)continue;
                int ticks=Mathf.Max(1,Mathf.CeilToInt(ds/7.3f));
                for(int j=0;j<ticks;j++){
                    var u=At(Vector3.Lerp(a,b,(j+.09f)/ticks),.048f);var v=At(Vector3.Lerp(a,b,(j+.58f)/ticks),.048f);
                    var w=Left((b-a).normalized)*.084f;
                    Roof(u-w,u+w,v+w,v-w,Studio,Paint);
                }
                var y=U*.061f;
                Rod(a+p*.86f+y,b+q*.86f+y,.086f,Taxi,4);
            }
            RoadPier(P(-348.46f,-339.04f),3.43f);
            RoadPier(P(-333.69f,-343.16f),5.83f);
            RoadPier(P(-307.09f,-344.6f),7.23f);
            RoadPier(P(-294.76f,-342.67f),8.36f);
            RoadPier(P(-277.44f,-337.3f),9.48f);
            RoadPier(P(-261.47f,-328.78f),10.61f);
            RoadPier(P(-247.21f,-317.59f),11.12f);
            RoadPier(P(-234.29f,-304.77f),11.12f);
            RoadPier(P(-221.71f,-291.62f),11.12f);
            RoadPier(P(-210.7f,-277.25f),11.12f);
            RoadPier(P(-199.57f,-259.44f),11.12f);
            RoadPier(P(-189.61f,-247.79f),11.12f);
            RoadPier(P(-176.99f,-234.67f),11.12f);
            RoadPier(P(-164.37f,-221.55f),11.12f);
            RoadPier(P(-156.12f,-206.26f),11.12f);
            RoadPier(P(-156.01f,-188.06f),11.12f);
            RoadPier(P(-155.89f,-169.86f),11.12f);
            RoadPier(P(-155.78f,-151.66f),11.12f);
            RoadPier(P(-155.67f,-133.46f),11.12f);
            RoadPier(P(-155.56f,-115.26f),11.12f);
            RoadPier(P(-155.45f,-97.06f),11.12f);
            RoadPier(P(-155.33f,-78.86f),11.12f);
            RoadPier(P(-155.22f,-60.66f),11.12f);
            RoadPier(P(-155.11f,-42.46f),11.12f);
            RoadPier(P(-155f,-24.26f),11.12f);
            RoadPier(P(-154.82f,-6.06f),11.12f);
            RoadPier(P(-154.61f,12.14f),11.12f);
            RoadPier(P(-154.39f,30.33f),11.12f);
            RoadPier(P(-154.26f,48.53f),11.12f);
            RoadPier(P(-154.19f,66.73f),11.12f);
            RoadPier(P(-154.12f,84.93f),11.12f);
            RoadPier(P(-154.05f,103.13f),11.12f);
            RoadPier(P(-153.98f,121.33f),11.12f);
            RoadPier(P(-153.91f,139.53f),11.12f);
            RoadPier(P(-153.84f,157.73f),11.12f);
            RoadPier(P(-154.32f,175.9f),11.12f);
            RoadPier(P(-163.01f,191.29f),11.12f);
            RoadPier(P(-175.95f,204.09f),11.12f);
            RoadPier(P(-188.88f,216.9f),11.12f);
            RoadPier(P(-201.55f,229.97f),11.12f);
            RoadPier(P(-212.35f,247.81f),11.12f);
            RoadPier(P(-219.09f,261.66f),11.12f);
            RoadPier(P(-231.55f,274.89f),11.12f);
            RoadPier(P(-244.14f,288.03f),10.34f);
            RoadPier(P(-277.24f,308.5f),8.2f);
            RoadPier(P(-292.05f,312.62f),7.12f);
            // Structural return to the passenger doors. Leave the arrival
            // lanes open below the slab and keep its narrow pavement distinct.
            Box(3.38f,395.2f,10.16f,11.27f,Concrete,Stone,-147.22f,-15.3f);
            for(int i=0;i<24;i++){
                float z=-202.86f+16.32f*i;
                Box(1.14f,1.38f,-2.27f,10.26f,Shell,Stone,-148.08f,z);
                if(near){
                    Box(.77f,5.2f,11.25f,14.48f,Ink,Window,-146.99f,z);
                    Box(3.38f,6.06f,14.46f,14.89f,Alloy,Metal,-147.81f,z);
                }
            }
            // Two A frames carry the outsides of the ramps.
            Pylon(15,9.25f);Pylon(58,9.25f);
        }
        void RoadPier(Vector3 p,float h){
            Rod(At(p,-2.7f),At(p,h-.64f),.74f,Shell,near?9:5);
            if(near)Drum(10,.81f,1.51f,h-2.14f,h-.87f,Concrete,Stone,p.x,p.z);
        }
        void Pylon(int i,float reach){
            var p=Approach[i];var d=(Approach[i+1]-Approach[i-1]).normalized;
            var n=Left(d);
            for(int s=-1;s<=1;s+=2){
                var t=At(p+n*(s*2.38f),36.59f);
                Rod(At(p+n*(s*reach),-2.6f),t,1.39f,Light,near?7:4);
                if(near)for(int k=-2;k<=2;k++){
                    if(k==0)continue;
                    int j=i+k;
                    var dest=Approach[j]+DriveSide(j)*s;
                    float rise=0;
                    for(int a=1;a<=j;a++)rise+=(Approach[a]-Approach[a-1]).magnitude;
                    float y=Mathf.Min(11.12f,Mathf.Min(.13f+.132f*Mathf.Min(rise,47)+.062f*Mathf.Max(0,rise-47),5.64f+.059f*(887.31f-rise)));
                    Rod(t-U*.58f,At(dest,y+.21f),.136f,Alloy,5);
                }
            }
            Rod(At(p-n*2.48f,36.51f),At(p+n*2.48f,36.51f),1.28f,Shell,6);
        }
        void Interchange(){
            // The long hotel and rail station span the access and rental routes.
            // Only the service core and arcade columns reach grade.
            Soffit(HotelCore,6.32f,Slate);
            Soffit(Hotel,16.54f,Seam);
            ClipView(HotelCore,6.32f,7.1f,Concrete,Stone);
            ClipView(HotelCore,7.1f,16.54f,Warm,Rib);
            Ribbon(Hotel,16.54f,17.02f,Shell,Metal,Light);
            Box(16.43f,402.53f,-3.73f,6.71f,Smoke,Wall,-252.11f,-12.34f);
            for(int i=0;i<15;i++){
                float z=-206.9f+i*27.63f;
                for(int s=-1;s<=1;s+=2){
                    float x=-256+s*12.52f;
                    Rod(V(x,-2.13f,z),V(x,6.51f,z),.69f,Concrete,near?8:4);
                    if(near)for(int j=0;j<5;j++){
                        float a=z+(j-2)*5.03f;
                        Box(2.07f,3.94f,8.52f,15.25f,Slate,Wall,s>0?-231.99f:-286.43f,a);
                    }
                }
                if(i%3==0)Box(22.16f,13.26f,16.97f,17.57f,Alloy,Metal,-253.53f,z);
                else if(near)Services(-259.12f,z,12.6f,5.4f,16.96f,1.48f);
            }
            foreach(var p in new[]{NorthCanopy,SouthCanopy}){
                Soffit(p,6.79f,Slate);Ribbon(p,6.79f,7.31f,Alloy,Metal,Glaze);
                float z=p==NorthCanopy?119.42f:-150.13f;
                for(int j=-4;j<=4;j++){
                    float q=z+j*9.75f;
                    for(int i=-1;i<=1;i+=2){
                        float x=i<0?-191f:-168f;
                        Rod(V(x,-2.2f,q),V(x,6.91f,q),.328f,Seam,near?7:4);
                    }
                    if(near)Box(29,.34f,7.25f,7.59f,Alloy,Metal,-181.2f,q);
                }
            }
            for(int i=0;i<2;i++){float x=-194.4f+i*8;Rod(V(x,-2.13f,56.5f),V(x,5.02f,56.5f),.33f,Seam,near?8:5);}
            foreach(var p in new[]{NorthPavilion,SouthPavilion,Station}){
                ClipView(p==NorthPavilion?NorthFoot:p==SouthPavilion?SouthFoot:p,-2.47f,4.92f,Glaze,Wall);
                Soffit(p,4.92f,Alloy);
                Ribbon(p,4.92f,5.57f,Seam,Metal,Zinc);
                if(near)for(int i=0;i<p.Count;i++){
                    var a=p.At(i);if(p!=Station)continue;Rod(At(a,-.14f),At(a,5.02f),.152f,Shell,4);
                }
            }
        }
        void NorthTerminal(){
            // T2 retains the low older concrete check-in wing and its
            // perpendicular arrivals block. Dark roofs surround white sheds.
            ClipView(CheckIn,-3.12f,1.86f,Concrete,Stone);
            for(int i=0;i<CheckIn.Count;i++){
                var a=CheckIn.At(i);var b=CheckIn.At(CheckIn.Next(i));var n=Left((b-a).normalized);
                Frieze(a,b,1.86f,7.91f,Smoke,Wall,3.77f);
                if((a-b).magnitude>3)Skin(a+n*.085f,b+n*.085f,4.1f,4.91f,Seam,Metal);
            }
            Ribbon(CheckIn,7.91f,8.68f,Light,Metal,Slate);
            // Check-in skylight monitor strips on the long northern wing.
            Box(81.73f,132.34f,8.62f,9.61f,Apron,Metal,-64.3f,115.83f);
            for(int i=0;i<12;i++){
                float z=57.56f+i*10.61f;
                Box(69.2f,2.57f,9.56f,9.99f,Alloy,Metal,-66.22f,z);
                Loft(Rect(68.89f,2.49f,9.93f,-66.22f,z),Rect(68.89f,1.88f,10.76f,-66.22f,z),Ice,Window);
                if(!near)continue;
                for(int j=0;j<13;j++)Box(.16f,2.58f,9.92f,10.87f,Light,Metal,-98.3f+j*5.34f,z);
            }
            // The low flat porch follows the public drop-off. The yellow
            // roof lettering and orange returns face the station forecourt.
            Box(6.43f,137.59f,4.6f,5.19f,Charcoal,Metal,-19.46f,114.33f);
            for(int j=0;j<=18;j++){
                float z=47.81f+7.39f*j;
                Rod(V(-20.28f,-1.14f,z),V(-20.28f,4.81f,z),.149f,Seam,near?7:4);
                if(!near)continue;
                Box(.52f,3.72f,.16f,4.56f,Ink,Window,-21.37f,z);
                Box(.41f,4.27f,3.64f,4.39f,Orange,Metal,-20.83f,z);
                for(int s=-1;s<=1;s+=2){
                    float t=z+1.66f*s;
                    Drum(8,.23f,.18f,-.26f,1.14f,Taxi,Paint,-19.78f,t);
                }
            }
            Box(.41f,34.11f,5.16f,7.79f,Charcoal,Metal,-16.49f,106.31f);
            if(near)Sign(P(-16.1f,106.31f),N,5.66f,1.68f,"PARTENZE T2",Taxi);
            // Rectangular roof wells and a north-light sawtooth on the ramp.
            Box(142.58f,53.44f,8.55f,12.19f,Blue,Wall,38.96f,-29.63f);
            Box(143.25f,54.2f,12.17f,12.79f,Light,Metal,38.96f,-29.63f);
            Box(141.99f,52.85f,12.72f,13.07f,Pewter,Metal,38.96f,-29.63f);
            for(int i=0;i<7;i++){
                float x=-23.72f+19.63f*i;
                Box(11.48f,25.61f,13.01f,13.41f,Charcoal,Metal,x,-32.8f);
                if(near)for(int j=-3;j<=3;j++)Box(11.5f,.21f,13.36f,13.62f,Alloy,Metal,x,-32.8f+j*3.9f);
            }
            Box(88.4f,76.31f,8.53f,10.29f,Warm,Rib,45,-98.11f);
            for(int k=0;k<6;k++){
                float x=.8f+14.68f*k;
                var a=V(x,10.24f,-136.4f);var b=V(x+11.21f,12.57f,-136.4f);
                var c=V(x+14.67f,10.24f,-136.4f);var d=N*76.37f;
                Roof(a,b,b+d,a+d,k%2==0?Light:Zinc);
                Roof(b,c,c+d,b+d,Glaze,Window);
                m.Tri(World(a),World(b),World(c),Seam,Metal);
                m.Tri(World(a+d),World(c+d),World(b+d),Seam,Metal);
                if(near)for(int j=0;j<=12;j++){
                    var n=d*(j/12f);
                    Rod(b+n,c+n,.113f,Light,4);
                }
            }
            Box(145.45f,19.3f,8.53f,10.11f,Charcoal,Rib,30.05f,-158.84f);
            Box(146.07f,19.97f,10.06f,10.42f,Pewter,Metal,30.05f,-158.84f);
            if(near){
                for(int j=0;j<11;j++)Services(-34.5f+12.56f*j,-156.17f,6.83f,3.71f,10.37f,1.16f);
                for(int j=0;j<6;j++)Services(98.33f,-63.74f-13.77f*j,8.31f,5.02f,8.59f,1.66f);
            }
            // The old apron lookout projects above the low processing block.
            Box(9.22f,10.16f,8.53f,18.16f,Alloy,Rib,-34.25f,-93.3f);
            Loft(Rect(10.49f,11.48f,18.09f,-34.25f,-93.3f),Rect(12.14f,13.11f,21.3f,-34.25f,-93.3f),Ink,Window);
            Box(12.37f,13.44f,21.24f,21.83f,Light,Metal,-34.25f,-93.3f);
            Rod(V(-34.25f,21.78f,-93.3f),V(-34.25f,27.49f,-93.3f),.16f,Charcoal,6);
            Walkway(P(-65.91f,-196.45f),P(-66.48f,-160.38f),3.42f,4.87f,8.28f,true); // w1285366648
            Walkway(P(-47.3f,-170.52f),P(-66.52f,-196.47f),3.42f,4.87f,8.28f,true); // w1285366649
            Walkway(P(-65.72f,-152.65f),P(-66.24f,-116.81f),3.42f,4.87f,8.28f,true); // w1285366650
            Walkway(P(-66.45f,-109.12f),P(-66.39f,-72.88f),3.42f,4.87f,8.28f,true); // w1285366651
            Walkway(P(-66.85f,36.38f),P(-66.58f,-65.18f),3.42f,4.87f,8.28f,true); // w1285366652
            Walkway(P(-65.59f,-157.28f),P(-50.02f,-157.13f),3.42f,4.87f,8.28f,true); // w1285366657
            Walkway(P(-65.15f,-110.7f),P(-58.14f,-110.63f),3.42f,4.87f,8.28f,true); // w1285366658
            Walkway(P(-65.48f,-71.11f),P(-58.09f,-71.1f),3.42f,4.87f,8.28f,true); // w1285366659
            Walkway(P(23f,-170.19f),P(23.49f,-196.1f),3.42f,4.87f,8.28f,true); // w1285366642
            Walkway(P(53.07f,-170.04f),P(67.38f,-196.19f),3.42f,4.87f,8.28f,true); // w1285366643
            Walkway(P(-20.88f,-170.4f),P(-20.35f,-195.97f),3.42f,4.87f,8.28f,true); // w1285366644
            Walkway(P(-18.96f,-199.85f),P(17.67f,-199.49f),3.42f,4.87f,8.28f,true); // w1285366646
            Walkway(P(25.28f,-199.34f),P(61.76f,-199.41f),3.42f,4.87f,8.28f,true); // w1285366647
            Walkway(P(-64.9f,-199.96f),P(-26.57f,-199.79f),3.42f,4.87f,8.28f,true); // w1285366645
            Lobby(P(65.59f,-200.1f),true); // w1285366637
            Lobby(P(21.49f,-200f),true); // w1285366638
            Lobby(P(-22.76f,-199.89f),true); // w1285366639
            Lobby(P(-68.7f,-200.38f),true); // w1285366640
            Lobby(P(-69.41f,-156.61f),false); // w1285366641
            Lobby(P(-68.89f,-113.04f),false); // w1285366653
            Lobby(P(-69.34f,-69.11f),false); // w1285366654
            Lobby(P(-68.77f,40.18f),false); // w1285366655
        }
        void Lobby(Vector3 p,bool south){
            Box(7.79f,7.76f,-2.82f,4.92f,Alloy,Stone,p.x,p.z);
            Box(7.86f,7.83f,4.92f,8.59f,Blue,Wall,p.x,p.z);
            Box(8.25f,8.29f,8.56f,9.03f,Light,Metal,p.x,p.z);
            if(!near)return;
            var d=south?-N:-E;var n=Left(d);
            for(int i=0;i<13;i++){
                var a=p+d*4.22f+n*(i*.31f-2);
                Box(south?.34f:1.53f,south?1.53f:.34f,i*.18f-.17f,i*.18f+.03f,Zinc,Metal,a.x,a.z);
            }
            var q=p+d*4.98f;
            Rod(q-n*2+U*.91f,q+n*1.91f+U*3.12f,.068f,Shell,4);
            Rod(p+U*9,p+U*12.26f,.076f,Alloy,5);
        }
        // ENAV tower w223077213. The two wide control-room bands sit
        // above a rectangular technical block and the flared lower gallery.
        void Control(){
            foreach(var plan in new[]{Office,ServiceWing}){
                float h=plan==Office?12.62f:6.17f;
                ClipView(plan,-3.84f,1.62f,Concrete,Stone);
                ClipView(plan,1.62f,h-.47f,Shell,Rib);
                Ribbon(plan,h-.47f,h,Alloy,Metal,Zinc);
                if(!near)continue;
                for(int i=0;i<plan.Count;i++){
                    var a=plan.At(i);var b=plan.At(plan.Next(i));
                    if((b-a).magnitude<4.3f)continue;
                    var d=Left((b-a).normalized)*.092f;
                    for(int j=0;j<(plan==Office?3:1);j++)
                        Skin(a+d,b+d,2.42f+j*3.52f,4.23f+j*3.52f,Blue,Window);
                }
            }
            int n=near?36:16;
            Drum(n,7.92f,7.74f,-3.86f,36.28f,Concrete,Stone);
            Drum(n,6.52f,6.45f,35.75f,60.23f,Alloy,Metal);
            for(int i=0;i<4;i++){
                float a=i*Mathf.PI*.5f;
                var p=Polar(7.73f,0,a);
                Box(2.64f,3.23f,-2.2f,35.62f,Slate,Metal,p.x,p.z,a);
                var q=Polar(9.11f,0,a);
                Box(.41f,2.87f,1.18f,36.29f,Glaze,Wall,q.x,q.z,a);
                if(near)for(int j=1;j<10;j++)
                    Box(.47f,2.97f,j*3.51f,j*3.51f+.127f,Alloy,Metal,q.x,q.z,a);
            }
            void Band(float lo,float hi,float r,float top,int col,int style){
                var x=Ring(n,r,lo);var y=Ring(n,top,hi);
                Loft(x,y,col,style,false);
                if(!near)return;
                for(int j=0;j<n;j++)Rod(x[j],y[j],.067f,style==Window?Charcoal:Seam,4);
            }
            Drum(n,7.62f,14.32f,33.62f,35.34f,Slate,Metal);
            Band(35.34f,36.26f,14.32f,13.69f,Shell,Metal);
            Band(36.26f,39.03f,13.69f,11.42f,Smoke,Window);
            Band(39.03f,40.12f,11.42f,10.58f,Shell,Metal);
            Drum(n,10.75f,10.84f,40.1f,40.41f,Alloy,Metal);
            Box(24.81f,12.62f,42.14f,57.19f,Light,Rib);
            Box(24.87f,12.69f,41.75f,42.21f,Charcoal,Metal);
            Box(25.1f,12.87f,57.11f,57.54f,Alloy,Metal);
            for(int s=-1;s<=1;s+=2){
                Box(3.37f,2.66f,39.98f,61.03f,Glaze,Wall,0,s*7.11f);
                Box(3.25f,2.42f,56.34f,63.15f,Shell,Metal,s*7.76f,0);
                if(!near)continue;
                for(int j=0;j<3;j++)for(int k=0;k<9;k++){
                    float x=(k-4)*2.64f;
                    Box(.87f,.21f,43+j*4.71f,46.36f+j*4.71f,Smoke,Window,x,s*6.33f);
                }
                if(s>0)for(int j=1;j<=3;j++)Box(24.87f,12.83f,42+j*4.75f,42.17f+j*4.75f,Seam,Metal);
            }
            Band(58.72f,62.41f,6.21f,9.43f,Shell,Metal);
            Band(62.41f,65.54f,9.43f,10.65f,Ink,Window);
            Band(65.54f,67.88f,10.65f,9.76f,Shell,Metal);
            Band(67.88f,71.51f,9.76f,11.46f,Ink,Window);
            Drum(n,11.52f,11.48f,71.49f,72.92f,Shell,Metal);
            Drum(n,11.48f,11.07f,72.92f,73.12f,Slate,Metal);
            Box(1.98f,5.62f,61.39f,72.79f,Glaze,Wall,-10.21f,0);
            Drum(n,4.27f,4.26f,73.02f,73.67f,Alloy,Metal);
            // A compact antenna dome, graduated parapet and lightning rods.
            for(int j=0;j<6;j++){
                float u=j*Mathf.PI/12,v=(j+1)*Mathf.PI/12;
                Drum(n,4.17f*Mathf.Cos(u),Mathf.Max(.04f,4.17f*Mathf.Cos(v)),
                    73.63f+4.1f*Mathf.Sin(u),73.63f+4.1f*Mathf.Sin(v),Light,Metal);
            }
            for(int i=0;i<8;i++){
                float a=i*Mathf.PI*.25f;var p=Polar(9.87f,73.07f,a);
                Rod(p,YTop(p,i==0?80:77.24f+.94f*(i%3)),.092f,Charcoal,6);
            }
            if(!near)return;
            for(int i=0;i<n;i++){
                float a=2*Mathf.PI*i/n,b=2*Mathf.PI*(i+1)/n;
                var p=Polar(11.19f,73.04f,a);var q=Polar(11.19f,73.04f,b);
                Rod(p,p+U*.94f,.056f,Seam,4);
                Rod(p+U*.91f,q+U*.91f,.053f,Seam,4);
                Rod(Polar(7.67f,33.57f,a),Polar(14.03f,35.34f,a),.163f,Charcoal,5);
            }
            Services(-23,-.92f,7.82f,4.77f,12.53f,1.21f);
        }
        static Vector3 YTop(Vector3 p,float y)=>V(p.x,y,p.z);

        // MXP T1 Partenze, w1303202583, w775570813, w138849311, w1303202584.
        static readonly Vector3[] Approach={
            P(-370.76f,-327.92f), P(-362.79f,-332.37f), P(-354.82f,-336.83f), P(-346.67f,-339.66f), P(-338.52f,-342.5f),
            P(-325.15f,-344.34f), P(-311.44f,-344.87f), P(-303.26f,-344.38f), P(-287.48f,-341.21f), P(-278.76f,-337.81f),
            P(-270.04f,-334.42f), P(-261.78f,-328.99f), P(-253.52f,-323.56f), P(-246.96f,-317.36f), P(-240.41f,-311.16f),
            P(-232.23f,-302.62f), P(-224.06f,-294.08f), P(-215.89f,-285.54f), P(-209.67f,-275.6f), P(-203.46f,-265.67f),
            P(-197.25f,-255.73f), P(-187.48f,-245.58f), P(-177.72f,-235.43f), P(-167.96f,-225.28f), P(-158.2f,-215.13f),
            P(-156.14f,-210.29f), P(-156.05f,-194.29f), P(-155.95f,-178.3f), P(-155.85f,-162.3f), P(-155.75f,-146.31f),
            P(-155.65f,-130.32f), P(-155.55f,-114.32f), P(-155.45f,-98.33f), P(-155.36f,-82.33f), P(-155.26f,-66.34f),
            P(-155.16f,-50.34f), P(-155.06f,-34.35f), P(-154.96f,-18.35f), P(-154.8f,-4.17f), P(-154.63f,10.02f),
            P(-154.47f,24.2f), P(-154.3f,38.39f), P(-154.24f,55.08f), P(-154.17f,71.78f), P(-154.11f,88.48f),
            P(-154.04f,105.18f), P(-153.98f,121.88f), P(-153.92f,138.58f), P(-153.85f,155.27f), P(-153.79f,171.97f),
            P(-154.83f,179.64f), P(-158.44f,186.77f), P(-168.3f,196.52f), P(-178.17f,206.28f), P(-188.04f,216.04f),
            P(-196.33f,224.59f), P(-204.62f,233.14f), P(-209.27f,241.97f), P(-212.68f,248.45f), P(-219.31f,262.13f),
            P(-227.87f,271.06f), P(-236.43f,279.98f), P(-237.58f,281.22f), P(-244.61f,288.53f), P(-251.88f,294.51f),
            P(-261.08f,300.92f), P(-273.02f,307.11f), P(-286.06f,311.41f), P(-299.11f,314.03f), P(-308.05f,314.51f),
            P(-316.99f,314.99f)
        };
        // w301069563. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan OneOutline=new Plan(249,249,249,new int[]{
            9224, -34277, 11090, -34303, 11284, -34313, 11295, -33327, 11360, -31098, 11862, -31102, 11856, -34318, 12121,
            -34393, 12264, -34460, 14474, -32118, 15130, -32816, 12901, -35179, 12952, -37525, 12958, -37849, 16069,
            -37810, 16074, -38271, 12955, -38327, 12941, -39407, 12852, -39825, 15005, -42078, 14346, -42776, 12323,
            -40427, 11929, -40626, 10396, -40586, 10368, -43681, 9909, -43658, 9951, -40571, 7986, -40533, 6334, -40518,
            6193, -43673, 5632, -43668, 5853, -40528, 5636, -40549, 5212, -40191, 3009, -42398, 2618, -41997, 4775,
            -39821, 4644, -39633, 3159, -38081, 3106, -37792, 2591, -37708, 1962, -37410, -1845, -33535, -5389, -29930,
            -6275, -30720, -6918, -30102, -7279, -29736, -7592, -29419, -8355, -28639, -9891, -30146, -10864, -29166,
            -11357, -29625, -11782, -30149, -9916, -31971, -8869, -33051, -9469, -33725, -9972, -34256, -10497, -34775,
            -11070, -35388, -12015, -34416, -16640, -29769, -18030, -28334, -19432, -26888, -17510, -24904, -15425,
            -22752, -14696, -21221, -14740, -20569, -14730, -19099, -14697, -14498, -14680, -12064, -14647, -7626, -14611,
            -2579, -14608, -2159, -14607, -2062, -14612, 4689, -14620, 18412, -19107, 22954, -17765, 24191, -16452, 25535,
            -10804, 31235, -6433, 27097, -5765, 27307, -5056, 26406, 2146, 33569, 2552, 33862, 2934, 34085, 3315, 34033,
            2636, 34647, 4761, 36583, 5877, 36794, 5898, 39909, 7269, 40020, 7401, 39770, 7250, 39439, 6582, 39338, 6577,
            36803, 11679, 36797, 11587, 39973, 12951, 39990, 13132, 39721, 12914, 39477, 12337, 39357, 12145, 36792,
            12846, 36557, 12859, 36536, 14384, 38048, 13708, 38820, 13785, 39261, 14089, 39456, 15997, 37495, 15440,
            36935, 14823, 37631, 13203, 35943, 13385, 35634, 14317, 35669, 14322, 33223, 16447, 33324, 16462, 31949,
            15896, 31933, 15859, 32610, 14262, 32650, 14260, 30865, 13137, 30987, 13043, 30766, 12944, 30703, 14475,
            29164, 15363, 29945, 15931, 29269, 14358, 27444, 13740, 27970, 14335, 28565, 12419, 30443, 12158, 30345,
            10782, 30347, 10779, 27196, 9517, 27371, 9326, 27642, 9463, 27957, 10056, 27891, 10066, 30347, 6542, 30342,
            6533, 27335, 5328, 27319, 5060, 27627, 5154, 27938, 5798, 27916, 5861, 30353, 5852, 30354, 5645, 30556, 3294,
            28157, 2458, 29194, 2582, 29606, 2803, 29540, 3292, 29114, 5198, 30961, 5172, 30985, 4546, 30503, 2739, 32195,
            3105, 32774, 2787, 32766, 2457, 32519, -4216, 25635, -3433, 25100, -3761, 24365, -2625, 23244, -2899, -412,
            -2272, -411, -2272, -1552, 1051, -1504, 3378, -1470, 3342, -1235, 5808, 1201, 5855, 4634, 7056, 4631, 7003,
            4098, 6518, 4280, 6445, 1196, 8227, 1186, 11493, 1199, 11477, 4574, 12645, 4566, 12677, 4134, 12483, 3960,
            12155, 4237, 12052, 1165, 12327, 1119, 14623, 3546, 15651, 2568, 15672, 2297, 15333, 2088, 15111, 2578, 13046,
            508, 13144, -23, 13104, -2180, 16272, -2137, 16271, -2733, 16184, -3279, 15730, -3263, 15716, -2702, 13097,
            -2554, 13079, -4200, 15321, -6297, 14304, -7404, 13932, -7245, 13839, -7039, 14060, -6760, 14432, -6813,
            12412, -4891, 12045, -5027, 10668, -5020, 10663, -8023, 9996, -7954, 9383, -7886, 9387, -7377, 9999, -7396,
            10010, -5015, 8163, -5005, 6409, -4994, 6445, -7899, 5194, -7885, 5348, -7427, 5760, -7498, 5814, -4991, 5697,
            -4990, 5259, -4556, 3169, -6624, 2365, -5795, 2757, -5479, 3040, -5928, 4865, -4167, 3263, -2583, 3296, -2294,
            1037, -2274, -2231, -2246, -2255, -3459, -2397, -10479, -2500, -27172, -4826, -29470, -1325, -33019, 2273,
            -36668, 2757, -37004, 3133, -37033, 3141, -36774, 5588, -34332, 5667, -31123, 6228, -31164, 6193, -34332,
            6964, -34303, 8166, -34287
        },new int[]{
            6, 11, 2, 5, 3, 4, 3, 5, 6, 6, 7, 8, 8, 9, 10, 26, 13, 23, 13, 14, 15, 21, 17, 18, 21, 19, 20, 17, 22, 23, 23,
            24, 25, 31, 29, 30, 31, 32, 33, 36, 34, 35, 37, 38, 39, 240, 40, 41, 43, 44, 45, 237, 47, 48, 48, 49, 50, 55,
            53, 54, 53, 55, 56, 57, 58, 59, 63, 60, 61, 61, 62, 63, 236, 67, 235, 71, 234, 70, 80, 163, 75, 78, 80, 75,
            75, 76, 77, 80, 78, 79, 80, 81, 82, 158, 84, 86, 84, 85, 86, 86, 87, 88, 93, 91, 92, 91, 93, 94, 100, 98, 99,
            98, 100, 101, 102, 103, 104, 108, 106, 107, 105, 108, 109, 109, 110, 111, 113, 114, 115, 119, 117, 118, 120,
            121, 122, 122, 123, 124, 125, 126, 127, 130, 128, 129, 122, 132, 133, 137, 135, 136, 135, 137, 138, 144, 142,
            143, 142, 144, 145, 146, 147, 148, 152, 150, 151, 150, 152, 153, 158, 156, 157, 161, 162, 163, 72, 165, 71,
            165, 166, 167, 169, 170, 171, 175, 173, 174, 183, 180, 181, 181, 182, 183, 190, 187, 188, 188, 189, 190, 178,
            192, 193, 198, 194, 195, 198, 196, 197, 206, 202, 203, 203, 204, 205, 199, 208, 209, 214, 210, 211, 214, 212,
            213, 229, 217, 224, 221, 219, 220, 222, 223, 224, 228, 226, 227, 229, 230, 231, 66, 236, 65, 48, 236, 237,
            240, 41, 239, 241, 242, 243, 243, 244, 245, 0, 27, 248, 12, 2, 11, 3, 6, 2, 8, 10, 11, 13, 15, 16, 19, 21, 18,
            23, 25, 26, 29, 31, 28, 34, 36, 33, 239, 41, 42, 43, 45, 46, 59, 53, 56, 56, 57, 59, 50, 63, 64, 69, 235, 68,
            164, 75, 163, 78, 75, 77, 159, 83, 84, 86, 88, 89, 91, 94, 90, 98, 101, 97, 106, 108, 105, 122, 115, 120, 117,
            119, 116, 131, 122, 124, 128, 130, 127, 135, 138, 134, 142, 145, 141, 150, 153, 149, 156, 158, 155, 234, 71,
            165, 173, 175, 172, 180, 183, 179, 187, 190, 186, 196, 198, 195, 203, 205, 206, 212, 214, 211, 219, 221, 218,
            226, 228, 225, 67, 236, 66, 243, 245, 246, 1, 12, 0, 11, 6, 8, 2, 12, 1, 17, 23, 16, 17, 21, 22, 28, 31, 33,
            33, 36, 37, 237, 42, 43, 237, 46, 47, 53, 59, 52, 63, 51, 60, 235, 70, 234, 163, 82, 161, 89, 90, 94, 96, 97,
            101, 105, 109, 111, 115, 116, 119, 125, 127, 130, 133, 134, 138, 140, 141, 145, 148, 149, 153, 171, 172, 175,
            178, 179, 183, 185, 186, 190, 194, 198, 193, 202, 206, 201, 210, 214, 209, 217, 218, 221, 224, 225, 228, 241,
            243, 246, 27, 0, 26, 23, 13, 16, 12, 26, 0, 37, 28, 33, 246, 37, 241, 60, 52, 59, 75, 164, 74, 82, 163, 80,
            89, 94, 95, 96, 101, 102, 104, 105, 111, 115, 119, 120, 131, 125, 130, 133, 138, 139, 140, 145, 146, 148, 153,
            154, 171, 175, 176, 178, 183, 184, 185, 190, 191, 193, 198, 199, 200, 201, 206, 209, 214, 215, 217, 221, 222,
            224, 228, 229, 248, 27, 247, 13, 26, 12, 247, 37, 246, 60, 51, 52, 165, 74, 164, 86, 89, 95, 112, 102, 104,
            104, 111, 112, 115, 122, 113, 125, 131, 124, 96, 133, 139, 148, 140, 146, 140, 155, 95, 169, 171, 176, 185,
            192, 184, 192, 185, 191, 209, 193, 199, 200, 206, 207, 193, 209, 215, 217, 222, 224, 176, 229, 169, 28, 247,
            27, 241, 37, 39, 63, 50, 51, 74, 165, 73, 155, 86, 95, 102, 112, 96, 113, 96, 112, 132, 122, 131, 95, 139,
            140, 216, 176, 177, 184, 192, 178, 208, 199, 200, 208, 200, 207, 176, 217, 229, 37, 247, 28, 48, 50, 64, 122,
            133, 113, 113, 133, 96, 178, 193, 177, 193, 215, 177, 169, 229, 231, 241, 39, 240, 65, 48, 64, 139, 95, 96,
            216, 177, 215, 40, 240, 39, 236, 48, 65, 154, 140, 148, 217, 176, 216, 239, 42, 238, 46, 237, 43, 155, 140,
            154, 168, 169, 231, 42, 237, 238, 86, 155, 158, 232, 168, 231, 68, 235, 67, 84, 158, 159, 233, 168, 232, 83,
            159, 160, 168, 233, 167, 83, 160, 82, 165, 167, 233, 82, 160, 161, 234, 165, 233, 73, 165, 72, 70, 235, 69
        });
        // w301069563. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Processor=new Plan(52,52,52,new int[]{
            -6275, -30720, -6918, -30102, -7279, -29736, -7592, -29419, -8355, -28639, -9891, -30146, -10864, -29166,
            -11357, -29625, -11782, -30149, -9916, -31971, -8869, -33051, -9469, -33725, -9972, -34256, -10497, -34775,
            -11070, -35388, -12015, -34416, -16640, -29769, -18030, -28334, -19432, -26888, -17510, -24904, -15425,
            -22752, -14696, -21221, -14740, -20569, -14730, -19099, -14697, -14498, -14680, -12064, -14647, -7626, -14611,
            -2579, -14608, -2159, -14607, -2062, -14612, 4689, -14620, 18412, -19107, 22954, -17765, 24191, -16452, 25535,
            -10804, 31235, -6433, 27097, -5765, 27307, -5056, 26406, -4216, 25635, -3433, 25100, -3761, 24365, -2625,
            23244, -2899, -412, -2272, -411, -2272, -1552, -2231, -2246, -2255, -3459, -2397, -10479, -2500, -27172,
            -4826, -29470, -5389, -29930
        },new int[]{
            51, 1, 2, 50, 3, 4, 4, 5, 6, 11, 9, 10, 9, 11, 12, 13, 14, 15, 19, 16, 17, 17, 18, 19, 49, 22, 23, 48, 25, 26,
            31, 42, 30, 34, 36, 31, 31, 32, 33, 36, 34, 35, 36, 37, 38, 39, 40, 41, 28, 43, 27, 43, 44, 45, 43, 46, 47, 4,
            49, 50, 1, 51, 0, 15, 9, 12, 12, 13, 15, 6, 19, 20, 48, 23, 24, 43, 30, 42, 34, 31, 33, 41, 38, 39, 47, 27,
            43, 46, 43, 45, 23, 48, 49, 50, 51, 2, 9, 15, 8, 19, 7, 16, 48, 24, 25, 41, 31, 36, 38, 41, 36, 26, 47, 48, 3,
            50, 2, 16, 8, 15, 30, 43, 29, 42, 31, 41, 49, 21, 22, 16, 7, 8, 29, 43, 28, 27, 47, 26, 19, 6, 7, 21, 49, 4,
            4, 6, 20, 20, 21, 4
        });
        // w301069563 recessed ground floor. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan GroundHall=new Plan(34,34,34,new int[]{
            -6263, -30073, -8348, -27967, -9887, -29476, -10851, -28505, -11705, -29300, -12424, -30186, -10253, -32306,
            -9517, -33065, -10311, -33924, -11077, -34700, -16301, -29436, -18771, -26888, -15030, -23027, -14214, -21313,
            -14265, -20555, -14132, -2064, -14145, 18607, -18424, 22938, -17434, 23850, -10793, 30571, -6557, 26560,
            -5935, 26755, -5406, 26082, -4512, 25262, -4028, 24931, -4329, 24258, -3102, 23048, -3380, -888, -2747, -887,
            -2747, -1566, -2706, -2255, -2872, -10473, -2974, -26972, -5144, -29116
        },new int[]{
            1, 2, 3, 8, 6, 7, 6, 8, 9, 12, 10, 11, 16, 27, 15, 16, 17, 18, 18, 19, 20, 20, 21, 22, 23, 24, 25, 16, 26, 27,
            27, 28, 29, 15, 30, 31, 1, 32, 33, 33, 0, 1, 6, 9, 5, 4, 10, 12, 16, 18, 20, 25, 22, 23, 26, 16, 25, 30, 27,
            29, 13, 32, 1, 10, 5, 9, 25, 16, 20, 22, 25, 20, 32, 14, 31, 10, 4, 5, 30, 15, 27, 15, 31, 14, 3, 4, 12, 32,
            13, 14, 13, 3, 12, 3, 13, 1
        });
        // w301069563 A. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan South=new Plan(29,29,29,new int[]{
            11284, -34313, 11856, -34318, 12121, -34393, 12264, -34460, 12901, -35179, 12952, -37525, 12958, -37849,
            12955, -38327, 12941, -39407, 12852, -39825, 12323, -40427, 11929, -40626, 10396, -40586, 9951, -40571, 7986,
            -40533, 6334, -40518, 5853, -40528, 5636, -40549, 5212, -40191, 4775, -39821, 4644, -39633, 3159, -38081,
            3106, -37792, 3133, -37033, 3141, -36774, 5588, -34332, 6193, -34332, 6964, -34303, 8166, -34287
        },new int[]{
            3, 1, 2, 1, 3, 4, 12, 6, 7, 11, 8, 10, 8, 9, 10, 8, 11, 12, 16, 17, 18, 18, 19, 20, 20, 21, 22, 23, 24, 25,
            14, 27, 28, 1, 4, 0, 0, 4, 5, 12, 7, 8, 6, 12, 13, 15, 16, 18, 23, 20, 22, 26, 23, 25, 0, 5, 28, 6, 13, 5, 28,
            13, 14, 20, 15, 18, 23, 26, 20, 15, 27, 14, 28, 5, 13, 27, 20, 26, 20, 27, 15
        });
        // w301069563 B. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Middle=new Plan(25,25,25,new int[]{
            3342, -1235, 5808, 1201, 6445, 1196, 8227, 1186, 11493, 1199, 12052, 1165, 12327, 1119, 13046, 508, 13144,
            -23, 13104, -2180, 13097, -2554, 13079, -4200, 12412, -4891, 12045, -5027, 10668, -5020, 10010, -5015, 8163,
            -5005, 6409, -4994, 5814, -4991, 5697, -4990, 5259, -4556, 4865, -4167, 3263, -2583, 3296, -2294, 3378, -1470
        },new int[]{
            24, 1, 2, 6, 8, 5, 8, 6, 7, 4, 9, 3, 13, 11, 12, 10, 13, 14, 21, 17, 20, 20, 18, 19, 23, 21, 22, 1, 24, 0, 5,
            8, 4, 14, 9, 10, 11, 13, 10, 18, 20, 17, 24, 21, 23, 21, 24, 2, 9, 4, 8, 15, 9, 14, 2, 16, 17, 17, 21, 2, 9,
            15, 3, 16, 3, 15, 16, 2, 3
        });
        // w301069563 C. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan North=new Plan(29,29,29,new int[]{
            2636, 34647, 4761, 36583, 5877, 36794, 6577, 36803, 11679, 36797, 12145, 36792, 12846, 36557, 12859, 36536,
            13203, 35943, 13385, 35634, 14317, 35669, 14322, 33223, 14262, 32650, 14260, 30865, 13137, 30987, 13043,
            30766, 12944, 30703, 12419, 30443, 12158, 30345, 10782, 30347, 10066, 30347, 6542, 30342, 5861, 30353, 5645,
            30556, 5198, 30961, 5172, 30985, 4546, 30503, 2739, 32195, 3315, 34033
        },new int[]{
            28, 1, 2, 5, 8, 4, 7, 5, 6, 5, 7, 8, 9, 10, 11, 12, 13, 14, 14, 15, 16, 14, 17, 18, 23, 21, 22, 3, 25, 28, 25,
            26, 27, 1, 28, 0, 9, 4, 8, 14, 9, 11, 11, 12, 14, 17, 14, 16, 24, 21, 23, 25, 27, 28, 3, 28, 2, 9, 19, 4, 19,
            14, 18, 25, 21, 24, 3, 21, 25, 20, 4, 19, 9, 14, 19, 21, 3, 20, 4, 20, 3
        });
        // w23493404. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan CheckIn=new Plan(54,54,54,new int[]{
            -2145, 1449, -2144, 1184, -2157, 430, -1761, 376, -1288, 714, -1281, 947, -1137, 943, -245, 935, 618, 950,
            1887, 937, 3944, 915, 4594, 922, 6812, 982, 7113, 1088, 9077, 1076, 9068, 1817, 12273, 1809, 12298, -668,
            12148, -672, 12142, -8122, 11525, -8446, 11536, -14042, 10876, -14043, 10882, -16977, 5307, -17004, 2507,
            -17018, 2300, -17019, 2130, -17019, -2088, -17040, -4730, -17052, -4935, -17053, -5002, -15713, -5024, -15270,
            -1274, -15196, -1165, -11260, -4152, -11223, -4183, -12232, -5815, -12195, -5814, -11063, -5809, -7110, -5808,
            -6220, -5791, -4786, -5684, 4511, -10643, 4487, -10652, 9308, -10663, 18449, -2256, 18459, -2167, 18459,
            -2164, 16011, -2160, 12874, -2153, 7734, -2150, 5113, -2147, 3576, -2146, 2844
        },new int[]{
            42, 2, 41, 4, 5, 6, 34, 8, 9, 12, 13, 14, 14, 15, 16, 16, 17, 18, 18, 19, 20, 20, 21, 22, 22, 23, 24, 34, 25,
            26, 31, 28, 29, 29, 30, 31, 31, 32, 33, 35, 36, 37, 35, 38, 39, 34, 40, 41, 42, 43, 44, 48, 45, 46, 46, 47,
            48, 52, 42, 51, 1, 42, 0, 2, 42, 1, 4, 6, 7, 11, 34, 10, 14, 16, 18, 24, 20, 22, 34, 24, 25, 33, 28, 31, 38,
            35, 37, 50, 44, 49, 45, 49, 44, 45, 48, 49, 3, 41, 2, 3, 4, 7, 12, 14, 18, 24, 34, 20, 28, 33, 27, 34, 35, 39,
            44, 50, 42, 51, 42, 50, 8, 3, 7, 20, 12, 18, 34, 27, 33, 53, 42, 52, 34, 11, 20, 12, 20, 11, 27, 34, 26, 0,
            42, 53, 10, 34, 9, 40, 34, 39, 8, 34, 3, 41, 3, 34
        });
        // w138297857. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Hotel=new Plan(21,21,21,new int[]{
            -22412, 15628, -22533, 6928, -22551, 4635, -22603, -1949, -22652, -9978, -22682, -13182, -22709, -18523,
            -22764, -22217, -26373, -22317, -27099, -22344, -28802, -22213, -28679, -8321, -28671, -7376, -28620, -1651,
            -28507, 889, -28641, 14628, -28645, 15013, -28685, 19662, -26116, 19655, -26133, 19362, -22435, 19391
        },new int[]{
            4, 12, 3, 11, 4, 5, 8, 6, 7, 5, 10, 11, 15, 1, 14, 19, 16, 17, 17, 18, 19, 19, 20, 0, 9, 6, 8, 6, 10, 5, 2,
            14, 1, 0, 16, 19, 16, 0, 15, 12, 4, 11, 10, 6, 9, 1, 15, 0, 13, 3, 12, 3, 14, 2, 14, 3, 13
        });
        // w151945547. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan NorthCanopy=new Plan(8,8,8,new int[]{
            -16509, 7243, -18052, 7261, -19248, 7425, -19673, 7484, -19634, 16552, -18933, 16523, -18106, 16487, -16401,
            16467
        },new int[]{
            3, 5, 2, 5, 3, 4, 7, 1, 6, 1, 7, 0, 6, 2, 5, 2, 6, 1
        });
        // w151945548. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SouthCanopy=new Plan(8,8,8,new int[]{
            -16733, -19615, -17376, -19602, -18358, -19582, -19896, -19551, -19710, -10401, -18118, -10433, -17293,
            -10450, -16548, -10465
        },new int[]{
            5, 2, 4, 2, 3, 4, 7, 1, 6, 1, 7, 0, 6, 2, 5, 2, 6, 1
        });
        // w1491175419. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan NorthPavilion=new Plan(10,10,10,new int[]{
            -18290, 1945, -20093, 1979, -20780, 2651, -20831, 4313, -22032, 4385, -22043, 5199, -20867, 5131, -19696,
            6386, -18671, 6357, -18172, 5877
        },new int[]{
            3, 1, 2, 6, 4, 5, 9, 7, 8, 3, 9, 0, 1, 3, 0, 4, 6, 3, 7, 9, 6, 9, 3, 6
        });
        // w1491175418. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SouthPavilion=new Plan(11,11,11,new int[]{
            -18170, -8598, -18634, -9077, -19834, -9097, -20792, -8172, -22057, -8207, -22093, -7398, -20864, -7361,
            -20673, -7016, -20620, -5628, -20019, -4919, -18231, -4905
        },new int[]{
            0, 1, 2, 6, 4, 5, 10, 8, 9, 7, 10, 0, 7, 2, 3, 4, 6, 3, 8, 10, 7, 7, 3, 6, 2, 7, 0
        });
        // w1491175420. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Station=new Plan(4,4,4,new int[]{
            -18403, 749, -18438, -3641, -20829, -3621, -20793, 769
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w138297857 recessed floors. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan HotelCore=new Plan(14,14,14,new int[]{
            -26373, -22317, -27099, -22344, -28802, -22213, -28679, -8321, -28671, -7376, -28620, -1651, -28507, 889,
            -28641, 14628, -28645, 15013, -28685, 19662, -26116, 19655, -26133, 19362, -23200, 19385, -23200, -22229
        },new int[]{
            3, 1, 2, 13, 5, 6, 11, 8, 9, 9, 10, 11, 6, 12, 13, 1, 3, 0, 5, 13, 4, 12, 8, 11, 7, 12, 6, 0, 3, 13, 8, 12, 7,
            4, 13, 3
        });
        // w1491175419 recessed ground floor. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan NorthFoot=new Plan(4,4,4,new int[]{
            -19840, 2920, -19840, 4350, -19000, 4350, -19000, 2920
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w1491175418 recessed ground floor. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SouthFoot=new Plan(6,6,6,new int[]{
            -18634, -9077, -19834, -9097, -19900, -9033, -19900, -4918, -18231, -4905, -18170, -8598
        },new int[]{
            0, 1, 2, 5, 3, 4, 2, 5, 0, 5, 2, 3
        });
        // w940934086. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Office=new Plan(27,27,27,new int[]{
            -189, -780, 147, -789, 456, -660, 590, -542, 790, -536, 756, -3511, 501, -3508, 252, -3641, -167, -3636, -381,
            -3499, -690, -3495, -665, -1274, -1376, -1266, -1367, -550, -3528, -542, -3527, -286, -3661, -39, -3660, 380,
            -3524, 596, -3523, 905, -548, 894, -553, 582, -565, 570, -749, 289, -802, -45, -712, -373, -494, -633
        },new int[]{
            2, 3, 4, 1, 5, 6, 9, 7, 8, 9, 10, 11, 11, 12, 13, 13, 14, 15, 18, 16, 17, 23, 19, 20, 20, 21, 22, 5, 2, 4, 7,
            9, 6, 6, 9, 11, 16, 18, 15, 19, 23, 18, 20, 22, 23, 5, 1, 2, 15, 18, 13, 11, 1, 6, 18, 23, 13, 1, 11, 0, 13,
            23, 24, 0, 11, 26, 25, 13, 24, 13, 26, 11, 26, 13, 25
        });
        // w940934085. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ServiceWing=new Plan(5,5,5,new int[]{
            -4194, -5598, -4200, -2927, -2141, -5030, 747, -5081, 736, -5686
        },new int[]{
            0, 1, 2, 2, 3, 4, 4, 0, 2
        });
    }
}
