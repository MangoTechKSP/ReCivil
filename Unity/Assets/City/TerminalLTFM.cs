using UnityEngine;

namespace ReCivil {
    // Istanbul Airport. Passenger complex.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalLTFM : Form {
        public const double Lat=41.2600000,Lon=28.7420000;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalLTFM(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var airport=new TerminalLTFM(target,origin,radians,detail);
            airport.Hall();
            airport.Transit();
            airport.Piers();
            airport.Jetex();
            airport.Tulip();
        }
        public static bool Covers(float east,float north){
            if(east< -740||east>1750||north< -1020||north>1000)return false;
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
        const float Axis=.015f;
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
        const int RoofSilver=0xb6c3c7,RoofSeam=0x95a5ae,Pearl=0xd2dbd9,
            Glaze=0x2f5361,Tint=0x1e3f4d,Cool=0x7ea2ad,Bronze=0x88796a;
        void Hall(){
            // The base follows all fixed galleries, including their narrow
            // heads. A continuous plinth would close off much of the ramp.
            Body(Terminal,12.13f,Slate,Deep,false,6.27f);
            Upper(Main,12.04f,44.72f,Glaze,RoofSilver,4);
            Soffit(Canopy,44.19f,Alloy);
            Ribbon(Canopy,44.19f,44.85f,Pearl,Metal,RoofSilver);
            float angle=yaw;yaw+=Axis;
            // Shallow strips separate steel roof modules. The prominent
            // double curvature belongs to the soffit below the roof deck.
            for(int j=0;j<12;j++){
                float z=-117.61f+36*j;
                float width=j>=7?760.1f:575.4f;
                float x=j>=7?53.14f:53.59f;
                Box(width,15.17f,44.67f,44.99f,RoofSeam,Metal,x,z);
                if(near)for(int i=-1;i<=1;i+=2)
                    Box(width,.32f,44.76f,45.12f,Pearl,Metal,x,z+7.79f*i);
            }
            for(int i=0;i<=16;i++){
                float x=-234.47f+i*36.01f;
                int n=near?12:6;
                float start=(i==0||i==16)?14.59f:-2.11f;
                Drum(n,1.17f,1.12f,start,26.88f,Pearl,Metal,x,-119.06f);
                Drum(n,1.39f,1.16f,14.39f,15.87f,Slate,Metal,x,-119.06f);
                Drum(n,1.12f,1.78f,26.61f,28.23f,Zinc,Metal,x,-119.06f);
                if(i==16)continue;
                VaultedBay(x+18.005f,false);
                VaultedBay(x+18.005f,true);
                // Separate framing of the check-in glass behind the vault.
                for(int j=0;j<=6;j+=near?1:3){
                    float q=j/7f;
                    float px=x+36.01f*q,h=27.71f+14.31f*q*(1-q)*4;
                    Rod(V(px,14.92f,-84.65f),V(px,h,-84.65f),j==0?.47f:.204f,Pearl,near?7:4);
                }
                Truss(P(x,-84.71f),P(x+36.01f,-84.71f),24.07f,25.14f,6,Light,.16f,true);
                if(i%2==1){
                    Box(12.08f,3.83f,14.58f,20.16f,Glaze,Wall,x+18,-85.26f);
                    Box(13.38f,5.26f,19.96f,20.61f,Bronze,Metal,x+18,-85.34f);
                }
            }
            yaw=angle;
            Eye(-198.95f,157.82f,7.40f,44.89f,2.70f); // w1117469681
            Eye(-216.51f,140.25f,7.40f,44.89f,2.70f); // w1271151392
            Eye(-252.12f,139.67f,7.40f,44.89f,2.70f); // w1271151393
            Eye(-288.18f,139.20f,7.40f,44.89f,2.70f); // w1271151394
            Eye(-271.06f,156.88f,7.40f,44.89f,2.70f); // w1271151395
            Eye(-180.41f,140.61f,7.40f,44.89f,2.70f); // w1271151397
            Eye(-162.95f,158.40f,7.40f,44.89f,2.70f); // w1271151398
            Eye(-144.46f,141.03f,7.40f,44.89f,2.70f); // w1271151399
            Eye(-162.74f,121.96f,7.40f,44.89f,2.70f); // w1271151400
            Eye(-180.32f,103.74f,7.40f,44.89f,2.70f); // w1271151401
            Eye(-198.01f,121.87f,7.40f,44.89f,2.70f); // w1271151402
            Eye(-162.26f,85.71f,7.40f,44.89f,2.70f); // w1271151403
            Eye(-198.44f,85.34f,7.40f,44.89f,2.70f); // w1271151404
            Eye(-179.56f,68.35f,7.40f,44.89f,2.70f); // w1271151406
            Eye(-143.73f,68.80f,7.40f,44.89f,2.70f); // w1271151414
            Eye(-126.44f,86.23f,7.40f,44.89f,2.70f); // w1271151415
            Eye(-144.36f,104.41f,7.40f,44.89f,2.70f); // w1271151416
            Eye(-108.74f,104.39f,7.40f,44.89f,2.70f); // w1271151417
            Eye(-90.47f,86.86f,7.40f,44.89f,2.70f); // w1271151418
            Eye(-107.97f,69.54f,7.40f,44.89f,2.70f); // w1271151419
            Eye(-35.51f,-2.18f,7.40f,44.89f,2.70f); // w1271152405
            Eye(0.32f,-1.82f,7.40f,44.89f,2.70f); // w1271152410
            Eye(36.20f,-1.11f,7.40f,44.89f,2.70f); // w1271152414
            Eye(72.71f,-0.36f,7.40f,44.89f,2.70f); // w1271152423
            Eye(304.66f,92.49f,7.40f,44.89f,2.70f); // w1271154126
            Eye(268.84f,91.82f,7.40f,44.89f,2.70f); // w1271154127
            Eye(232.72f,91.63f,7.40f,44.89f,2.70f); // w1271154132
            Eye(196.79f,91.09f,7.40f,44.89f,2.70f); // w1271154133
            Eye(161.09f,90.26f,7.40f,44.89f,2.70f); // w1271154137
            Eye(125.09f,89.96f,7.40f,44.89f,2.70f); // w1271154140
            Eye(-127.40f,158.57f,7.40f,44.89f,2.70f); // w1271156473
            Eye(-91.17f,159.61f,7.40f,44.89f,2.70f); // w1271156474
            Eye(-108.79f,141.49f,7.40f,44.89f,2.70f); // w1271156475
            Eye(-126.49f,122.47f,7.40f,44.89f,2.70f); // w1271156476
            Eye(-91.11f,122.61f,7.40f,44.89f,2.70f); // w1271156477
            Eye(-72.72f,142.38f,7.40f,44.89f,2.70f); // w1271156478
            Eye(-55.38f,159.85f,7.40f,44.89f,2.70f); // w1271156479
            Eye(-36.92f,142.75f,7.40f,44.89f,2.70f); // w1271156480
            Eye(-55.34f,123.02f,7.40f,44.89f,2.70f); // w1271156481
            Eye(-72.63f,105.18f,7.40f,44.89f,2.70f); // w1271156482
            Eye(-54.37f,87.26f,7.40f,44.89f,2.70f); // w1271156483
            Eye(-36.69f,105.51f,7.40f,44.89f,2.70f); // w1271156484
            Eye(-18.72f,123.91f,7.40f,44.89f,2.70f); // w1271156485
            Eye(-0.36f,141.46f,7.40f,44.89f,2.70f); // w1271156486
            Eye(34.99f,142.67f,7.40f,44.89f,2.70f); // w1271156487
            Eye(16.55f,160.82f,7.40f,44.89f,2.70f); // w1271156488
            Eye(52.26f,161.19f,7.40f,44.89f,2.70f); // w1271156489
            Eye(88.01f,161.50f,7.40f,44.89f,2.70f); // w1271156490
            Eye(70.89f,143.18f,7.40f,44.89f,2.70f); // w1271156491
            Eye(52.71f,124.69f,7.40f,44.89f,2.70f); // w1271156492
            Eye(71.08f,107.52f,7.40f,44.89f,2.70f); // w1271156493
            Eye(17.28f,124.19f,7.40f,44.89f,2.70f); // w1271156494
            Eye(-0.92f,106.22f,7.40f,44.89f,2.70f); // w1271156495
            Eye(-18.57f,87.92f,7.40f,44.89f,2.70f); // w1271156496
            Eye(-36.57f,69.84f,7.40f,44.89f,2.70f); // w1271156497
            Eye(-0.35f,70.37f,7.40f,44.89f,2.70f); // w1271156498
            Eye(17.25f,88.39f,7.40f,44.89f,2.70f); // w1271156499
            Eye(35.56f,71.16f,7.40f,44.89f,2.70f); // w1271156500
            Eye(71.44f,71.54f,7.40f,44.89f,2.70f); // w1271156501
            Eye(53.22f,88.97f,7.40f,44.89f,2.70f); // w1271156502
            Eye(89.21f,89.56f,7.40f,44.89f,2.70f); // w1271156503
            Eye(35.32f,106.31f,7.40f,44.89f,2.70f); // w1271156504
            Eye(106.60f,107.68f,7.40f,44.89f,2.70f); // w1271156505
            Eye(88.51f,125.53f,7.40f,44.89f,2.70f); // w1271156506
            Eye(124.73f,125.99f,7.40f,44.89f,2.70f); // w1271156507
            Eye(143.04f,108.24f,7.40f,44.89f,2.70f); // w1271156508
            Eye(161.73f,125.10f,7.40f,44.89f,2.70f); // w1271156509
            Eye(178.79f,144.50f,7.40f,44.89f,2.70f); // w1271156510
            Eye(142.51f,143.80f,7.40f,44.89f,2.70f); // w1271156511
            Eye(106.89f,143.13f,7.40f,44.89f,2.70f); // w1271156512
            Eye(232.79f,127.74f,7.40f,44.89f,2.70f); // w1271156513
            Eye(214.25f,144.97f,7.40f,44.89f,2.70f); // w1271156514
            Eye(250.18f,144.81f,7.40f,44.89f,2.70f); // w1271156515
            Eye(285.90f,146.54f,7.40f,44.89f,2.70f); // w1271156516
            Eye(322.13f,146.77f,7.40f,44.89f,2.70f); // w1271156517
            Eye(304.05f,165.75f,7.40f,44.89f,2.70f); // w1271156518
            Eye(339.71f,164.80f,7.40f,44.89f,2.70f); // w1271156519
            Eye(357.88f,147.29f,7.40f,44.89f,2.70f); // w1271156520
            Eye(375.41f,165.79f,7.40f,44.89f,2.70f); // w1271156521
            Eye(394.05f,148.50f,7.40f,44.89f,2.70f); // w1271156522
            Eye(268.26f,164.61f,7.40f,44.89f,2.70f); // w1271156523
            Eye(232.35f,163.39f,7.40f,44.89f,2.70f); // w1271156524
            Eye(196.27f,164.16f,7.40f,44.89f,2.70f); // w1271156525
            Eye(160.95f,162.23f,7.40f,44.89f,2.70f); // w1271156526
            Eye(124.63f,162.44f,7.40f,44.89f,2.70f); // w1271156527
            Eye(-19.81f,160.32f,7.40f,44.89f,2.70f); // w1271156528
            Eye(-234.88f,157.38f,7.40f,44.89f,2.70f); // w1271156529
            Eye(-271.26f,210.86f,7.40f,44.89f,2.70f); // w1271156530
            Eye(-289.73f,228.69f,7.40f,44.89f,2.70f); // w1271156531
            Eye(-253.69f,228.96f,7.40f,44.89f,2.70f); // w1271156532
            Eye(-235.25f,211.40f,7.40f,44.89f,2.70f); // w1271156533
            Eye(-218.18f,229.55f,7.40f,44.89f,2.70f); // w1271156534
            Eye(-199.83f,211.85f,7.40f,44.89f,2.70f); // w1271156535
            Eye(-163.64f,212.13f,7.40f,44.89f,2.70f); // w1271156536
            Eye(-127.53f,212.06f,7.40f,44.89f,2.70f); // w1271156537
            Eye(-146.05f,230.14f,7.40f,44.89f,2.70f); // w1271156538
            Eye(-163.97f,248.42f,7.40f,44.89f,2.70f); // w1271156539
            Eye(-200.84f,247.39f,7.40f,44.89f,2.70f); // w1271156540
            Eye(-272.17f,247.42f,7.40f,44.89f,2.70f); // w1271156541
            Eye(-290.27f,264.61f,7.40f,44.89f,2.70f); // w1271156542
            Eye(-254.47f,265.28f,7.40f,44.89f,2.70f); // w1271156543
            Eye(-236.06f,247.21f,7.40f,44.89f,2.70f); // w1271156544
            Eye(-218.70f,265.34f,7.40f,44.89f,2.70f); // w1271156545
            Eye(-182.18f,265.81f,7.40f,44.89f,2.70f); // w1271156546
            Eye(-146.64f,266.54f,7.40f,44.89f,2.70f); // w1271156547
            Eye(-181.89f,229.79f,7.40f,44.89f,2.70f); // w1271156548
            Eye(-128.59f,249.19f,7.40f,44.89f,2.70f); // w1271156549
            Eye(-110.37f,231.40f,7.40f,44.89f,2.70f); // w1271156550
            Eye(-92.49f,249.13f,7.40f,44.89f,2.70f); // w1271156551
            Eye(-110.85f,267.01f,7.40f,44.89f,2.70f); // w1271156552
            Eye(-74.38f,267.66f,7.40f,44.89f,2.70f); // w1271156553
            Eye(-74.01f,231.87f,7.40f,44.89f,2.70f); // w1271156554
            Eye(-92.22f,213.34f,7.40f,44.89f,2.70f); // w1271156555
            Eye(-55.99f,213.42f,7.40f,44.89f,2.70f); // w1271156556
            Eye(-55.82f,248.15f,7.40f,44.89f,2.70f); // w1271156557
            Eye(-38.38f,267.48f,7.40f,44.89f,2.70f); // w1271156558
            Eye(-38.07f,232.19f,7.40f,44.89f,2.70f); // w1271156559
            Eye(-19.99f,213.58f,7.40f,44.89f,2.70f); // w1271156560
            Eye(15.76f,213.96f,7.40f,44.89f,2.70f); // w1271156561
            Eye(-2.17f,232.04f,7.40f,44.89f,2.70f); // w1271156562
            Eye(-20.69f,250.18f,7.40f,44.89f,2.70f); // w1271156563
            Eye(15.14f,250.71f,7.40f,44.89f,2.70f); // w1271156564
            Eye(-2.62f,268.16f,7.40f,44.89f,2.70f); // w1271156565
            Eye(33.00f,269.10f,7.40f,44.89f,2.70f); // w1271156566
            Eye(68.95f,269.38f,7.40f,44.89f,2.70f); // w1271156567
            Eye(51.30f,250.91f,7.40f,44.89f,2.70f); // w1271156568
            Eye(33.40f,233.01f,7.40f,44.89f,2.70f); // w1271156569
            Eye(51.60f,215.13f,7.40f,44.89f,2.70f); // w1271156570
            Eye(69.26f,232.89f,7.40f,44.89f,2.70f); // w1271156571
            Eye(87.33f,251.62f,7.40f,44.89f,2.70f); // w1271156572
            Eye(104.87f,269.74f,7.40f,44.89f,2.70f); // w1271156573
            Eye(141.03f,270.41f,7.40f,44.89f,2.70f); // w1271156574
            Eye(123.13f,251.89f,7.40f,44.89f,2.70f); // w1271156575
            Eye(105.84f,233.58f,7.40f,44.89f,2.70f); // w1271156576
            Eye(87.53f,215.05f,7.40f,44.89f,2.70f); // w1271156577
            Eye(123.96f,215.93f,7.40f,44.89f,2.70f); // w1271156578
            Eye(141.44f,234.10f,7.40f,44.89f,2.70f); // w1271156579
            Eye(177.44f,234.68f,7.40f,44.89f,2.70f); // w1271156580
            Eye(159.80f,216.66f,7.40f,44.89f,2.70f); // w1271156581
            Eye(176.92f,270.45f,7.40f,44.89f,2.70f); // w1271156582
            Eye(195.21f,253.03f,7.40f,44.89f,2.70f); // w1271156583
            Eye(213.05f,271.16f,7.40f,44.89f,2.70f); // w1271156584
            Eye(248.72f,271.16f,7.40f,44.89f,2.70f); // w1271156585
            Eye(230.58f,254.10f,7.40f,44.89f,2.70f); // w1271156586
            Eye(213.30f,234.75f,7.40f,44.89f,2.70f); // w1271156587
            Eye(195.47f,217.13f,7.40f,44.89f,2.70f); // w1271156588
            Eye(231.18f,217.91f,7.40f,44.89f,2.70f); // w1271156589
            Eye(249.11f,236.57f,7.40f,44.89f,2.70f); // w1271156590
            Eye(267.32f,218.27f,7.40f,44.89f,2.70f); // w1271156591
            Eye(285.15f,236.66f,7.40f,44.89f,2.70f); // w1271156592
            Eye(267.77f,253.13f,7.40f,44.89f,2.70f); // w1271156593
            Eye(284.85f,272.61f,7.40f,44.89f,2.70f); // w1271156594
            Eye(320.60f,273.83f,7.40f,44.89f,2.70f); // w1271156595
            Eye(355.93f,274.07f,7.40f,44.89f,2.70f); // w1271156596
            Eye(391.54f,274.16f,7.40f,44.89f,2.70f); // w1271156597
            Eye(338.95f,256.24f,7.40f,44.89f,2.70f); // w1271156598
            Eye(302.84f,255.46f,7.40f,44.89f,2.70f); // w1271156599
            Eye(321.24f,237.48f,7.40f,44.89f,2.70f); // w1271156600
            Eye(303.21f,219.09f,7.40f,44.89f,2.70f); // w1271156601
            Eye(339.41f,219.96f,7.40f,44.89f,2.70f); // w1271156602
            Eye(374.39f,220.05f,7.40f,44.89f,2.70f); // w1271156603
            Eye(392.31f,238.63f,7.40f,44.89f,2.70f); // w1271156604
            Eye(356.22f,238.05f,7.40f,44.89f,2.70f); // w1271156605
            Eye(374.21f,256.45f,7.40f,44.89f,2.70f); // w1271156606
            Eye(-289.49f,183.69f,8.97f,44.89f,2.70f); // w1271158010
            Eye(-253.37f,184.47f,8.97f,44.89f,2.70f); // w1271158011
            Eye(-181.45f,185.59f,8.97f,44.89f,2.70f); // w1271158012
            Eye(-217.77f,184.64f,8.97f,44.89f,2.70f); // w1271158013
            Eye(-144.89f,185.78f,8.97f,44.89f,2.70f); // w1271158014
            Eye(-109.74f,186.01f,8.97f,44.89f,2.70f); // w1271158015
            Eye(-73.16f,186.22f,8.97f,44.89f,2.70f); // w1271158016
            Eye(-36.96f,186.66f,8.97f,44.89f,2.70f); // w1271158017
            Eye(-1.50f,187.26f,8.97f,44.89f,2.70f); // w1271158018
            Eye(33.85f,188.06f,8.97f,44.89f,2.70f); // w1271158019
            Eye(70.56f,188.21f,8.97f,44.89f,2.70f); // w1271158020
            Eye(106.18f,189.05f,8.97f,44.89f,2.70f); // w1271158021
            Eye(141.71f,189.13f,8.97f,44.89f,2.70f); // w1271158022
            Eye(178.52f,189.47f,8.97f,44.89f,2.70f); // w1271158023
            Eye(214.04f,190.11f,8.97f,44.89f,2.70f); // w1271158024
            Eye(249.92f,190.04f,8.97f,44.89f,2.70f); // w1271158025
            Eye(285.61f,191.31f,8.97f,44.89f,2.70f); // w1271158026
            Eye(321.81f,192.85f,8.97f,44.89f,2.70f); // w1271158027
            Eye(357.81f,193.18f,8.97f,44.89f,2.70f); // w1271158028
            Eye(393.61f,193.85f,8.97f,44.89f,2.70f); // w1271158029
            Eye(159.72f,251.46f,7.40f,44.89f,2.70f); // w1272698050
            Eye(196.48f,127.16f,7.40f,44.89f,2.70f); // w1282377500
            Eye(268.36f,128.35f,7.40f,44.89f,2.70f); // w1282377501
            Eye(305.72f,127.75f,7.40f,44.89f,2.70f); // w1282377502
            Eye(250.69f,110.12f,7.40f,44.89f,2.70f); // w1282377503
            Eye(286.41f,110.04f,7.40f,44.89f,2.70f); // w1282377504
            Eye(214.75f,108.41f,7.40f,44.89f,2.70f); // w1282377505
            Eye(178.66f,108.27f,7.40f,44.89f,2.70f); // w1282377506
            Eye(-72.21f,69.68f,7.40f,44.89f,2.70f); // w1282385523
            Eye(107.77f,71.70f,7.40f,44.89f,2.70f); // w1282385524
            Eye(143.63f,72.21f,7.40f,44.89f,2.70f); // w1282385525
            Eye(179.43f,72.79f,7.40f,44.89f,2.70f); // w1282385526
            Eye(214.82f,73.62f,7.40f,44.89f,2.70f); // w1282385527
            Eye(251.00f,73.93f,7.40f,44.89f,2.70f); // w1282385528
            Eye(286.93f,74.52f,7.40f,44.89f,2.70f); // w1282385529
            Eye(-197.41f,50.27f,7.40f,44.89f,2.70f); // w1282385530
            Eye(-196.51f,13.95f,7.40f,44.89f,2.70f); // w1282385531
            Eye(-196.29f,-21.47f,7.40f,44.89f,2.70f); // w1282385532
            Eye(-195.72f,-57.96f,7.40f,44.89f,2.70f); // w1282385533
            Eye(-177.55f,-75.78f,7.40f,44.89f,2.70f); // w1282385534
            Eye(-159.73f,-57.29f,7.40f,44.89f,2.70f); // w1282385535
            Eye(-178.34f,-39.58f,7.40f,44.89f,2.70f); // w1282385536
            Eye(-141.69f,-75.11f,7.40f,44.89f,2.70f); // w1282385537
            Eye(-105.81f,-74.67f,7.40f,44.89f,2.70f); // w1282385538
            Eye(-69.83f,-74.32f,7.40f,44.89f,2.70f); // w1282385539
            Eye(-34.07f,-73.77f,7.40f,44.89f,2.70f); // w1282385540
            Eye(2.03f,-73.10f,7.40f,44.89f,2.70f); // w1282385541
            Eye(37.90f,-72.64f,7.40f,44.89f,2.70f); // w1282385542
            Eye(73.55f,-72.20f,7.40f,44.89f,2.70f); // w1282385543
            Eye(109.42f,-71.87f,7.40f,44.89f,2.70f); // w1282385544
            Eye(145.30f,-70.97f,7.40f,44.89f,2.70f); // w1282385545
            Eye(181.50f,-70.41f,7.40f,44.89f,2.70f); // w1282385546
            Eye(217.27f,-70.18f,7.40f,44.89f,2.70f); // w1282385547
            Eye(253.13f,-69.87f,7.40f,44.89f,2.70f); // w1282385548
            Eye(289.21f,-68.98f,7.40f,44.89f,2.70f); // w1282385549
            Eye(306.81f,-50.86f,7.40f,44.89f,2.70f); // w1282385550
            Eye(288.73f,-33.20f,7.40f,44.89f,2.70f); // w1282385551
            Eye(305.94f,-15.30f,7.40f,44.89f,2.70f); // w1282385552
            Eye(287.60f,2.23f,7.40f,44.89f,2.70f); // w1282385553
            Eye(305.20f,20.72f,7.40f,44.89f,2.70f); // w1282385554
            Eye(287.08f,38.25f,7.40f,44.89f,2.70f); // w1282385555
            Eye(304.83f,56.66f,7.40f,44.89f,2.70f); // w1282385556
            Eye(269.48f,19.78f,7.40f,44.89f,2.70f); // w1282385557
            Eye(251.55f,1.94f,7.40f,44.89f,2.70f); // w1282385558
            Eye(269.82f,-15.72f,7.40f,44.89f,2.70f); // w1282385559
            Eye(252.70f,-33.59f,7.40f,44.89f,2.70f); // w1282385560
            Eye(235.15f,-51.59f,7.40f,44.89f,2.70f); // w1282385561
            Eye(270.92f,-51.32f,7.40f,44.89f,2.70f); // w1282385562
            Eye(199.04f,-52.21f,7.40f,44.89f,2.70f); // w1282385563
            Eye(163.09f,-52.95f,7.40f,44.89f,2.70f); // w1282385564
            Eye(127.44f,-53.46f,7.40f,44.89f,2.70f); // w1282385565
            Eye(91.58f,-54.05f,7.40f,44.89f,2.70f); // w1282385566
            Eye(55.56f,-54.35f,7.40f,44.89f,2.70f); // w1282385567
            Eye(19.69f,-55.02f,7.40f,44.89f,2.70f); // w1282385568
            Eye(-16.18f,-55.61f,7.40f,44.89f,2.70f); // w1282385569
            Eye(-52.27f,-55.91f,7.40f,44.89f,2.70f); // w1282385570
            Eye(-88.36f,-56.64f,7.40f,44.89f,2.70f); // w1282385571
            Eye(-123.65f,-56.87f,7.40f,44.89f,2.70f); // w1282385572
            Eye(-142.24f,-39.24f,7.40f,44.89f,2.70f); // w1282385573
            Eye(-106.38f,-38.73f,7.40f,44.89f,2.70f); // w1282385574
            Eye(-70.64f,-38.15f,7.40f,44.89f,2.70f); // w1282385575
            Eye(-34.59f,-37.83f,7.40f,44.89f,2.70f); // w1282385576
            Eye(1.59f,-37.18f,7.40f,44.89f,2.70f); // w1282385577
            Eye(37.52f,-36.80f,7.40f,44.89f,2.70f); // w1282385578
            Eye(73.25f,-36.03f,7.40f,44.89f,2.70f); // w1282385579
            Eye(109.25f,-35.77f,7.40f,44.89f,2.70f); // w1282385580
            Eye(144.98f,-35.13f,7.40f,44.89f,2.70f); // w1282385581
            Eye(180.97f,-34.61f,7.40f,44.89f,2.70f); // w1282385582
            Eye(216.71f,-33.77f,7.40f,44.89f,2.70f); // w1282385583
            Eye(234.06f,-16.36f,7.40f,44.89f,2.70f); // w1282385584
            Eye(198.58f,-16.94f,7.40f,44.89f,2.70f); // w1282385585
            Eye(162.73f,-17.61f,7.40f,44.89f,2.70f); // w1282385586
            Eye(126.71f,-18.30f,7.40f,44.89f,2.70f); // w1282385587
            Eye(90.75f,-18.25f,7.40f,44.89f,2.70f); // w1282385588
            Eye(54.55f,-18.75f,7.40f,44.89f,2.70f); // w1282385589
            Eye(18.62f,-19.35f,7.40f,44.89f,2.70f); // w1282385590
            Eye(-17.23f,-20.03f,7.40f,44.89f,2.70f); // w1282385591
            Eye(-53.08f,-20.45f,7.40f,44.89f,2.70f); // w1282385592
            Eye(-88.93f,-20.79f,7.40f,44.89f,2.70f); // w1282385593
            Eye(-124.43f,-20.85f,7.40f,44.89f,2.70f); // w1282385594
            Eye(-160.38f,-21.62f,7.40f,44.89f,2.70f); // w1282385595
            Eye(108.72f,-0.26f,7.40f,44.89f,2.70f); // w1282385596
            Eye(144.54f,0.04f,7.40f,44.89f,2.70f); // w1282385597
            Eye(180.45f,0.43f,7.40f,44.89f,2.70f); // w1282385598
            Eye(215.34f,1.46f,7.40f,44.89f,2.70f); // w1282385599
            Eye(233.55f,19.79f,7.40f,44.89f,2.70f); // w1282385600
            Eye(198.01f,19.14f,7.40f,44.89f,2.70f); // w1282385601
            Eye(162.14f,18.55f,7.40f,44.89f,2.70f); // w1282385602
            Eye(126.27f,17.81f,7.40f,44.89f,2.70f); // w1282385603
            Eye(90.26f,17.68f,7.40f,44.89f,2.70f); // w1282385604
            Eye(54.03f,17.38f,7.40f,44.89f,2.70f); // w1282385605
            Eye(18.15f,16.49f,7.40f,44.89f,2.70f); // w1282385606
            Eye(-17.87f,15.90f,7.40f,44.89f,2.70f); // w1282385607
            Eye(-71.63f,-2.21f,7.40f,44.89f,2.70f); // w1282385608
            Eye(-107.13f,-3.26f,7.40f,44.89f,2.70f); // w1282385609
            Eye(-142.92f,-3.31f,7.40f,44.89f,2.70f); // w1282385610
            Eye(-178.42f,-3.76f,7.40f,44.89f,2.70f); // w1282385611
            Eye(-53.73f,15.67f,7.40f,44.89f,2.70f); // w1282385612
            Eye(-89.15f,15.15f,7.40f,44.89f,2.70f); // w1282385613
            Eye(-125.76f,14.98f,7.40f,44.89f,2.70f); // w1282385614
            Eye(-160.76f,14.84f,7.40f,44.89f,2.70f); // w1282385615
            Eye(251.44f,37.93f,7.40f,44.89f,2.70f); // w1282385616
            Eye(215.24f,37.34f,7.40f,44.89f,2.70f); // w1282385617
            Eye(180.01f,36.33f,7.40f,44.89f,2.70f); // w1282385618
            Eye(144.08f,36.16f,7.40f,44.89f,2.70f); // w1282385619
            Eye(107.97f,35.56f,7.40f,44.89f,2.70f); // w1282385620
            Eye(72.10f,34.94f,7.40f,44.89f,2.70f); // w1282385621
            Eye(36.08f,35.36f,7.40f,44.89f,2.70f); // w1282385622
            Eye(0.31f,34.26f,7.40f,44.89f,2.70f); // w1282385623
            Eye(-35.54f,33.92f,7.40f,44.89f,2.70f); // w1282385624
            Eye(-71.90f,33.41f,7.40f,44.89f,2.70f); // w1282385625
            Eye(-107.58f,33.16f,7.40f,44.89f,2.70f); // w1282385626
            Eye(-143.86f,32.65f,7.40f,44.89f,2.70f); // w1282385627
            Eye(-179.19f,32.59f,7.40f,44.89f,2.70f); // w1282385628
            Eye(269.12f,56.17f,7.40f,44.89f,2.70f); // w1282385629
            Eye(232.87f,55.46f,7.40f,44.89f,2.70f); // w1282385630
            Eye(197.55f,55.03f,7.40f,44.89f,2.70f); // w1282385631
            Eye(161.17f,54.51f,7.40f,44.89f,2.70f); // w1282385632
            Eye(125.89f,53.93f,7.40f,44.89f,2.70f); // w1282385633
            Eye(89.47f,53.73f,7.40f,44.89f,2.70f); // w1282385634
            Eye(53.54f,53.15f,7.40f,44.89f,2.70f); // w1282385635
            Eye(17.75f,52.57f,7.40f,44.89f,2.70f); // w1282385636
            Eye(-18.18f,51.98f,7.40f,44.89f,2.70f); // w1282385637
            Eye(-54.17f,51.86f,7.40f,44.89f,2.70f); // w1282385638
            Eye(-89.84f,51.54f,7.40f,44.89f,2.70f); // w1282385639
            Eye(-126.16f,51.03f,7.40f,44.89f,2.70f); // w1282385640
            Eye(-161.82f,50.06f,7.40f,44.89f,2.70f); // w1282385641
            Eye(289.75f,-104.87f,7.40f,44.89f,2.70f); // w1282385642
            Eye(253.57f,-105.43f,7.40f,44.89f,2.70f); // w1282385643
            Eye(217.64f,-106.00f,7.40f,44.89f,2.70f); // w1282385644
            Eye(181.87f,-106.51f,7.40f,44.89f,2.70f); // w1282385645
            Eye(145.86f,-107.23f,7.40f,44.89f,2.70f); // w1282385646
            Eye(109.93f,-107.62f,7.40f,44.89f,2.70f); // w1282385647
            Eye(74.46f,-108.13f,7.40f,44.89f,2.70f); // w1282385648
            Eye(38.34f,-108.45f,7.40f,44.89f,2.70f); // w1282385649
            Eye(2.34f,-109.28f,7.40f,44.89f,2.70f); // w1282385650
            Eye(-33.72f,-109.67f,7.40f,44.89f,2.70f); // w1282385651
            Eye(-69.38f,-110.12f,7.40f,44.89f,2.70f); // w1282385652
            Eye(-105.38f,-110.70f,7.40f,44.89f,2.70f); // w1282385653
            Eye(-141.23f,-111.22f,7.40f,44.89f,2.70f); // w1282385654
            Eye(-177.04f,-111.29f,7.40f,44.89f,2.70f); // w1282385655
            Eye(-486.64f,710.61f,9.27f,27.89f,1.70f); // w1282537130
            Eye(-445.45f,-211.72f,9.27f,27.89f,1.70f); // w1282537131
            Eye(552.67f,-191.21f,9.27f,27.89f,1.70f); // w1282537132
            Eye(572.85f,735.26f,9.27f,27.89f,1.70f); // w1282537133
            Eye(-480.80f,675.34f,6.24f,27.89f,0.70f); // w1282537137
            Eye(568.09f,699.78f,6.24f,27.89f,0.70f); // w1282537138
            Eye(546.51f,-155.52f,6.24f,27.89f,0.70f); // w1282537139
            Eye(-440.27f,-176.48f,6.24f,27.89f,0.70f); // w1282537140
            Eye(-476.61f,652.62f,4.40f,27.89f,0.70f); // w1282537141
            Eye(-437.09f,-152.76f,4.40f,27.89f,0.70f); // w1282537142
            Eye(542.45f,-131.64f,4.40f,27.89f,0.70f); // w1282537143
            Eye(564.70f,675.21f,4.40f,27.89f,0.70f); // w1282537144
            Eye(48.43f,309.20f,7.43f,27.89f,1.70f); // w1282537145
            Eye(47.59f,333.12f,4.40f,27.89f,1.70f); // w1282537146
            Eye(40.28f,834.36f,4.40f,27.89f,1.70f); // w1346935167
            Eye(40.53f,781.23f,1.76f,26.89f,0.70f); // w1346935169
            Eye(40.70f,769.28f,1.76f,26.89f,0.70f); // w1346935170
            Eye(41.01f,757.37f,1.76f,26.89f,0.70f); // w1346935171
            Eye(41.12f,745.05f,1.76f,26.89f,0.70f); // w1346935172
            Eye(41.23f,733.11f,1.76f,26.89f,0.70f); // w1346935173
            Eye(41.43f,721.17f,1.76f,26.89f,0.70f); // w1346935174
            Eye(41.54f,709.26f,1.76f,26.89f,0.70f); // w1346935175
            Eye(41.82f,697.18f,1.76f,26.89f,0.70f); // w1346935176
            Eye(41.89f,685.26f,1.76f,26.89f,0.70f); // w1346935177
            Eye(42.00f,673.13f,1.76f,26.89f,0.70f); // w1346935178
            Eye(42.30f,661.18f,1.76f,26.89f,0.70f); // w1346935179
            Eye(42.30f,649.23f,1.76f,26.89f,0.70f); // w1346935180
            Eye(42.44f,637.49f,1.76f,26.89f,0.70f); // w1346935181
            Eye(42.42f,625.45f,1.76f,26.89f,0.70f); // w1346935182
            Eye(42.70f,613.37f,1.76f,26.89f,0.70f); // w1346935183
            Eye(42.84f,601.43f,1.76f,26.89f,0.70f); // w1346935184
            Eye(43.12f,589.35f,1.76f,26.89f,0.70f); // w1346935185
            Eye(43.29f,577.28f,1.76f,26.89f,0.70f); // w1346935186
            Eye(43.40f,565.59f,1.76f,26.89f,0.70f); // w1346935187
            Eye(43.48f,553.34f,1.76f,26.89f,0.70f); // w1346935188
            Eye(43.68f,541.37f,1.76f,26.89f,0.70f); // w1346935189
            Eye(43.85f,529.41f,1.76f,26.89f,0.70f); // w1346935190
            Eye(44.18f,517.25f,1.76f,26.89f,0.70f); // w1346935191
            Eye(44.24f,505.37f,1.76f,26.89f,0.70f); // w1346935192
            Eye(44.41f,493.32f,1.76f,26.89f,0.70f); // w1346935193
            Eye(44.63f,481.27f,1.76f,26.89f,0.70f); // w1346935194
            Eye(44.94f,469.33f,1.76f,26.89f,0.70f); // w1346935195
            Eye(45.00f,457.56f,1.76f,26.89f,0.70f); // w1346935196
            Eye(45.03f,445.17f,1.76f,26.89f,0.70f); // w1346935197
            Eye(45.19f,433.09f,1.76f,26.89f,0.70f); // w1346935198
            Eye(45.39f,421.18f,1.76f,26.89f,0.70f); // w1346935199
            Eye(45.58f,409.42f,1.76f,26.89f,0.70f); // w1346935200
            Eye(-455.03f,541.61f,1.76f,26.89f,0.70f); // w1346935202
            Eye(-451.22f,530.07f,1.76f,26.89f,0.70f); // w1346935203
            Eye(-447.24f,518.41f,1.76f,26.89f,0.70f); // w1346935204
            Eye(-443.32f,507.03f,1.76f,26.89f,0.70f); // w1346935205
            Eye(-439.51f,495.60f,1.76f,26.89f,0.70f); // w1346935206
            Eye(-435.47f,484.28f,1.76f,26.89f,0.70f); // w1346935207
            Eye(-431.99f,473.23f,1.76f,26.89f,0.70f); // w1346935208
            Eye(-428.02f,461.86f,1.76f,26.89f,0.70f); // w1346935209
            Eye(-424.20f,450.43f,1.76f,26.89f,0.70f); // w1346935210
            Eye(-420.11f,438.94f,1.76f,26.89f,0.70f); // w1346935211
            Eye(-416.47f,427.50f,1.76f,26.89f,0.70f); // w1346935212
            Eye(-412.77f,416.51f,1.76f,26.89f,0.70f); // w1346935213
            Eye(-408.85f,405.19f,1.76f,26.89f,0.70f); // w1346935214
            Eye(-404.87f,393.54f,1.76f,26.89f,0.70f); // w1346935215
            Eye(-401.22f,382.50f,1.76f,26.89f,0.70f); // w1346935216
            Eye(-397.35f,371.01f,1.76f,26.89f,0.70f); // w1346935217
            Eye(-393.38f,359.97f,1.76f,26.89f,0.70f); // w1346935218
            Eye(-389.57f,348.19f,1.76f,26.89f,0.70f); // w1346935219
            Eye(-385.92f,336.99f,1.76f,26.89f,0.70f); // w1346935220
            Eye(-381.94f,325.50f,1.76f,26.89f,0.70f); // w1346935221
            Eye(-378.02f,314.17f,1.76f,26.89f,0.70f); // w1346935222
            Eye(-374.21f,302.85f,1.76f,26.89f,0.70f); // w1346935223
            Eye(-370.34f,291.31f,1.76f,26.89f,0.70f); // w1346935224
            Eye(-366.81f,280.10f,1.76f,26.89f,0.70f); // w1346935225
            Eye(-362.77f,268.94f,1.76f,26.89f,0.70f); // w1346935226
            Eye(-358.91f,256.78f,1.76f,26.89f,0.70f); // w1346935227
            Eye(-356.16f,244.39f,1.76f,26.89f,0.70f); // w1346935228
            Eye(-353.86f,231.90f,1.76f,26.89f,0.70f); // w1346935229
            Eye(-352.46f,219.73f,1.76f,26.89f,0.70f); // w1346935230
            Eye(-351.84f,206.67f,1.76f,26.89f,0.70f); // w1346935231
            Eye(-352.18f,194.23f,1.76f,26.89f,0.70f); // w1346935232
            Eye(-353.02f,181.68f,1.76f,26.89f,0.70f); // w1346935233
            Eye(-354.81f,169.46f,1.76f,26.89f,0.70f); // w1346935234
            Eye(-357.56f,157.07f,1.76f,26.89f,0.70f); // w1346935235
            Eye(-360.81f,145.13f,1.76f,26.89f,0.70f); // w1346935236
            Eye(-364.40f,133.31f,1.76f,26.89f,0.70f); // w1346935237
            Eye(-367.98f,121.81f,1.76f,26.89f,0.70f); // w1346935238
            Eye(-371.69f,110.55f,1.76f,26.89f,0.70f); // w1346935239
            Eye(-375.21f,99.00f,1.76f,26.89f,0.70f); // w1346935240
            Eye(-378.69f,87.46f,1.76f,26.89f,0.70f); // w1346935241
            Eye(-381.88f,75.97f,1.76f,26.89f,0.70f); // w1346935242
            Eye(-385.86f,64.70f,1.76f,26.89f,0.70f); // w1346935243
            Eye(-389.23f,53.10f,1.76f,26.89f,0.70f); // w1346935244
            Eye(-392.76f,41.61f,1.76f,26.89f,0.70f); // w1346935245
            Eye(-396.07f,29.95f,1.76f,26.89f,0.70f); // w1346935246
            Eye(-399.82f,18.74f,1.76f,26.89f,0.70f); // w1346935247
            Eye(-403.41f,7.03f,1.76f,26.89f,0.70f); // w1346935248
            Eye(-406.72f,-4.57f,1.76f,26.89f,0.70f); // w1346935249
            Eye(-410.41f,-15.96f,1.76f,26.89f,0.70f); // w1346935250
            Eye(-413.95f,-27.39f,1.76f,26.89f,0.70f); // w1346935251
            Eye(-417.42f,-38.82f,1.76f,26.89f,0.70f); // w1346935252
            Eye(520.91f,-25.91f,1.76f,26.89f,0.70f); // w1346935253
            Eye(517.11f,-14.46f,1.76f,26.89f,0.70f); // w1346935254
            Eye(513.32f,-3.25f,1.76f,26.89f,0.70f); // w1346935255
            Eye(509.33f,8.29f,1.76f,26.89f,0.70f); // w1346935256
            Eye(505.48f,19.51f,1.76f,26.89f,0.70f); // w1346935257
            Eye(501.67f,31.08f,1.76f,26.89f,0.70f); // w1346935258
            Eye(497.87f,42.25f,1.76f,26.89f,0.70f); // w1346935259
            Eye(493.96f,53.67f,1.76f,26.89f,0.70f); // w1346935260
            Eye(489.96f,65.18f,1.76f,26.89f,0.70f); // w1346935261
            Eye(486.25f,76.65f,1.76f,26.89f,0.70f); // w1346935262
            Eye(482.35f,87.92f,1.76f,26.89f,0.70f); // w1346935263
            Eye(478.45f,99.38f,1.76f,26.89f,0.70f); // w1346935264
            Eye(474.54f,110.85f,1.76f,26.89f,0.70f); // w1346935265
            Eye(470.69f,122.27f,1.76f,26.89f,0.70f); // w1346935266
            Eye(466.79f,133.35f,1.76f,26.89f,0.70f); // w1346935267
            Eye(462.93f,144.96f,1.76f,26.89f,0.70f); // w1346935268
            Eye(459.08f,156.43f,1.76f,26.89f,0.70f); // w1346935269
            Eye(455.47f,168.04f,1.76f,26.89f,0.70f); // w1346935270
            Eye(452.63f,180.53f,1.76f,26.89f,0.70f); // w1346935271
            Eye(450.44f,192.73f,1.76f,26.89f,0.70f); // w1346935272
            Eye(449.17f,205.46f,1.76f,26.89f,0.70f); // w1346935273
            Eye(448.58f,218.15f,1.76f,26.89f,0.70f); // w1346935274
            Eye(448.68f,230.64f,1.76f,26.89f,0.70f); // w1346935275
            Eye(449.76f,243.03f,1.76f,26.89f,0.70f); // w1346935276
            Eye(451.46f,255.72f,1.76f,26.89f,0.70f); // w1346935277
            Eye(454.05f,268.02f,1.76f,26.89f,0.70f); // w1346935278
            Eye(457.32f,280.21f,1.76f,26.89f,0.70f); // w1346935279
            Eye(460.93f,291.53f,1.76f,26.89f,0.70f); // w1346935280
            Eye(464.49f,303.15f,1.76f,26.89f,0.70f); // w1346935281
            Eye(468.01f,314.47f,1.76f,26.89f,0.70f); // w1346935282
            Eye(471.71f,325.89f,1.76f,26.89f,0.70f); // w1346935283
            Eye(475.03f,337.50f,1.76f,26.89f,0.70f); // w1346935284
            Eye(478.74f,348.87f,1.76f,26.89f,0.70f); // w1346935285
            Eye(482.20f,360.38f,1.76f,26.89f,0.70f); // w1346935286
            Eye(485.77f,371.85f,1.76f,26.89f,0.70f); // w1346935287
            Eye(489.33f,383.61f,1.76f,26.89f,0.70f); // w1346935288
            Eye(492.79f,394.68f,1.76f,26.89f,0.70f); // w1346935289
            Eye(496.40f,406.49f,1.76f,26.89f,0.70f); // w1346935290
            Eye(499.87f,417.61f,1.76f,26.89f,0.70f); // w1346935291
            Eye(503.43f,429.18f,1.76f,26.89f,0.70f); // w1346935292
            Eye(507.09f,440.64f,1.76f,26.89f,0.70f); // w1346935293
            Eye(510.46f,452.01f,1.76f,26.89f,0.70f); // w1346935294
            Eye(514.12f,463.77f,1.76f,26.89f,0.70f); // w1346935295
            Eye(517.43f,475.23f,1.76f,26.89f,0.70f); // w1346935296
            Eye(521.00f,486.65f,1.76f,26.89f,0.70f); // w1346935297
            Eye(524.70f,498.26f,1.76f,26.89f,0.70f); // w1346935298
            Eye(528.31f,509.58f,1.76f,26.89f,0.70f); // w1346935299
            Eye(531.73f,521.25f,1.76f,26.89f,0.70f); // w1346935300
            Eye(535.25f,532.52f,1.76f,26.89f,0.70f); // w1346935301
            Eye(538.76f,544.18f,1.76f,26.89f,0.70f); // w1346935302
            Eye(542.37f,555.50f,1.76f,26.89f,0.70f); // w1346935303
        }
        // A groin vault has a curved boundary along each half of the
        // intersecting barrels. Sample the diagonals explicitly, retaining
        // the pointed springing at the columns even in the reduced mesh.
        void VaultedBay(float x,bool street){
            int n=near?10:4;
            float z=street?-137.06f:-101.055f;
            Vector3 On(float u,float v){
                float a=Mathf.Min(Mathf.Abs(u),Mathf.Abs(v));
                return V(x+u*18.005f,43.26f-15.61f*a*a,z+v*18.005f);
            }
            for(int j=0;j<4;j++){
                if(street&&j==2)continue;
                Vector3 Radial(float t,float k){
                    if(j==0)return On(k,t);
                    if(j==1)return On(t,-k);
                    if(j==2)return On(-k,-t);
                    return On(-t,k);
                }
                int count=street&&j!=0?n/2:n;
                for(int i=0;i<count;i++){
                    float s=i/(float)n,t=(i+1f)/n;
                    if(street&&j==3){s+=.5f;t+=.5f;}
                    float u=-1+2*s,v=-1+2*t;
                    var a=Radial(1,u);var b=Radial(1,v);
                    // A strip of the barrel extends inward to the diagonal.
                    var c=Radial(Mathf.Abs(v),v);var d=Radial(Mathf.Abs(u),u);
                    if(i==0&&u== -1)TriangleDown(a,b,c,j%2==0?Seam:SilverSoffit);
                    else if(v==1)TriangleDown(a,b,d,j%2==0?Seam:SilverSoffit);
                    else Quad(d,c,b,a,j%2==0?Seam:SilverSoffit,Metal);
                    if(near&&u> -1&&u<1)Rod(a,d,.105f,RoofSeam,4);
                    if(u<0)Rod(d,c,.396f,Zinc,near?7:4);
                    if(street&&(j==1||j==3))continue;
                    if(j==0)Rod(a,b,.349f,Light,near?7:4);
                    if(!street&&j==2)continue;
                    if(!street&&j==0){
                        var e=V(a.x,44.47f,a.z);var f=V(b.x,44.47f,b.z);
                        Quad(a,b,f,e,Smoke,Window);
                    }
                }
            }
            if(street){
                var a=On(-1,0);var b=On(1,0);
                var d=V(a.x,44.51f,a.z);var c=V(b.x,44.51f,b.z);
                Quad(a,d,c,b,Light,Metal);
                Rod(a,b,.38f,Light,near?8:4);
            }
        }
        const int SilverSoffit=0xbfc4c2;
        void TriangleDown(Vector3 a,Vector3 b,Vector3 c,int col){
            if(Vector3.Cross(b-a,c-a).y<0)m.Tri(World(a),World(b),World(c),col,Metal);
            else m.Tri(World(c),World(b),World(a),col,Metal);
        }
        void Eye(float x,float z,float r,float y,float h){
            if(!near){
                Drum(r<3?6:9,r,r*.58f,y-.11f,y+.29f+h,0x385752,Window,x,z);
                return;
            }
            int n=r<3?10:18;
            // Tapered rim with two curved glazing bands and a raised crown.
            Drum(n,r,r*.96f,y-.29f,y+.42f,0x354a48,Metal,x,z);
            var a=Ring(n,r*.96f,y+.41f,0,1,x,z);
            var b=Ring(n,r*.71f,y+.41f+h*.69f,0,1,x,z);
            var c=V(x,y+.41f+h,z);
            for(int i=0;i<n;i++){
                int j=(i+1)%n;
                Roof(a[i],b[i],b[j],a[j],0x335049,Window);
                if(Vector3.Cross(b[j]-b[i],c-b[i]).y>0)m.Tri(World(b[i]),World(b[j]),World(c),0x587a71,Window);
                else m.Tri(World(b[j]),World(b[i]),World(c),0x587a71,Window);
            }
        }
        static readonly Vector3[] Approach={
                V(-273.3f,.11f,-446.72f),V(-272.24f,14.86f,-315.82f),V(-277.18f,14.86f,-271.74f),
                V(-287.33f,14.86f,-224.53f),V(-293.72f,14.86f,-199.12f),V(-293.04f,14.86f,-184.39f),
                V(-288.87f,14.86f,-170.44f),V(-281.81f,14.86f,-160.93f),V(-272.1f,14.86f,-153.41f),
                V(-260.83f,14.86f,-148.91f),V(-246.71f,14.86f,-147.79f),V(-230.08f,14.86f,-147.76f),
                V(337.1f,14.86f,-147.87f),V(350.07f,14.86f,-148.1f),V(363.08f,14.86f,-151.48f),
                V(373.24f,14.86f,-157.94f),V(381.71f,14.86f,-166.54f),V(387.28f,14.86f,-178.41f),
                V(389.15f,14.86f,-190.62f),V(387.28f,14.86f,-201.06f),V(378.63f,14.86f,-239.13f),
                V(369.71f,14.86f,-278.77f),V(366.61f,14.86f,-335.81f),V(365.44f,.11f,-525.38f)};
        static readonly float[] HalfWidths={7.31f,7.8f,10,12,14,14,14,14,15,17,18.69f,18.89f,18.89f,19.14f,18.64f,18.45f,18.11f,17.08f,17.49f,16.91f,14.88f,10,7.92f,7.34f};
        static Vector3 DriveEdge(Vector3[] nodes,float[] radii,int i){
            var p=nodes[i];
            var l=i==0?nodes[1]-p:p-nodes[i-1];
            var r=i==nodes.Length-1?l:nodes[i+1]-p;
            l.y=0;r.y=0;
            return Left((l.normalized+r.normalized).normalized)*radii[i];
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            for(int i=1;i<Approach.Length;i++){
                var a=Approach[i-1];var b=Approach[i];
                var p=DriveEdge(Approach,HalfWidths,i-1);var q=DriveEdge(Approach,HalfWidths,i);
                deck.Quad(Rotate(a+p,Axis),Rotate(b+q,Axis),Rotate(b-q,Axis),Rotate(a-p,Axis));
            }
            return deck.Graded(origin,RoadFloor.Levels.First);
        }
        void Transit(){
            var angle=yaw;yaw+=Axis;
            // Three layers along the accessible frontage. The upper drop
            // off gallery has a clear underside and two nested curved ends.
            Box(576.86f,48.48f,13.64f,14.66f,Light,Stone,53.69f,-106.74f);
            Box(576.91f,48.42f,14.62f,14.86f,Warm,Stone,53.69f,-106.74f);
            Route(Approach,HalfWidths);
            for(int j=0;j<=15;j++){
                float x=-216.62f+j*36.02f;
                Rod(V(x,-1.72f,-143.71f),V(x,13.86f,-143.71f),.84f,Seam,9);
                Rod(V(x,-1.72f,-160.84f),V(x,13.86f,-160.84f),.84f,Seam,9);
                if(!near)continue;
                for(int k=0;k<5;k++){
                    float px=x+(k-2)*6.74f;
                    for(int t=0;t<3;t++)Edge(P(px,-139.4f-9.42f*t),P(px+2.97f,-139.4f-9.42f*t),14.91f,.161f,Light,Paint);
                }
            }
            Parking(-185.56f,0);Parking(-61.37f,1);
            Parking(158.68f,2);Parking(281.9f,3);
            // Central transit path across the landscaped separation between
            // the four car parks. The station itself lies below the surface.
            Box(86.6f,170.37f,-2.64f,11.97f,Tint,Wall,49.8f,-251.94f);
            Box(88.13f,170.79f,11.88f,12.62f,Light,Metal,49.8f,-251.94f);
            Box(87.72f,170.71f,12.57f,12.93f,0xa9a489,Stone,49.8f,-251.94f);
            for(int k=0;k<4;k++)for(int side=-1;side<=1;side+=2){
                float x=51.61f+side*(25.68f+1.7f*(k%2)),z=-186.39f-41.38f*k;
                float ratio=1.38f+.18f*(k%2);
                var a=Ring(near?28:12,12.17f,12.87f,0,ratio,x,z);
                var b=Ring(near?28:12,11.94f,13.18f,0,ratio,x,z);
                for(int i=0;i<a.Length;i++){
                    float v=(a[i].z-z)/18f;
                    float push=side*(1.32f+2.58f*v-4.91f*v*v)*(k%2==1?-1:1);
                    a[i].x+=push;b[i].x+=push;
                }
                Loft(a,b,0x607456,Paint);
            }
            Box(14.84f,126.89f,11.74f,12.96f,Light,Stone,51.21f,-390.28f);
            Vault(P(51.34f,-337.3f),P(51.34f,-415.99f),12.37f,17.71f,2.26f,SilverLight,19);
            for(int i=0;i<=8;i++){
                float z=-338.59f-i*9.51f;
                for(int side=-1;side<=1;side+=2){
                    float x=51.23f+side*5.96f;
                    Rod(V(x,12.82f,z),V(x,17.93f,z),.211f,Light,near?7:4);
                    if(i%3==0)Rod(V(x,-1.28f,z),V(x,12.47f,z),.66f,Concrete,7);
                }
            }
            // Train entrance and glazed escalator housing under a bronze
            // fascia. Keep the long station mouth open on the south side.
            Box(133.29f,18.49f,-2.38f,12.74f,Glaze,Wall,45.85f,-426.31f);
            Box(134.19f,18.89f,12.66f,13.04f,SilverLight,Metal,45.85f,-426.31f);
            for(int j=0;j<12;j++){
                float x=-18.57f+11.61f*j;
                for(int s=-1;s<=1;s+=2){
                    float z=-425.23f+s*8.66f;
                    Rod(V(x,12.92f,z),V(x,18.44f,z),.296f,TarMetal,near?6:4);
                }
            }
            yaw=angle;
            Soffit(MetroRoof,18.06f,Slate);
            Ribbon(MetroRoof,18.06f,19.39f,0x946954,Metal,SilverLight);
            foreach(var p in new[]{Walk0,Walk1,Walk2,Walk3,Walk4,Walk5}){
                bool broad=p==Walk3||p==Walk4||p==Walk5;
                float h=broad?19.73f:18.55f;
                Soffit(p,h-.61f,Seam);
                Ribbon(p,h-.61f,h,broad?Tint:SilverLight,Metal,broad?0x4c615b:Pearl);
                for(int i=0;i<p.Count;i++){
                    var q=Vector3.Lerp(p.At(i),p.At(p.Next(i)),.16f);
                    Rod(At(q,12.74f),At(q,h-.31f),.264f,Alloy,6);
                }
            }
        }
        const int SilverLight=0xd5d8d2;
        void Parking(float x,int id){
            const float z=-254.25f;
            Box(108.32f,162.62f,-2.85f,4.27f,Concrete,Stone,x,z);
            for(int i=0;i<3;i++){
                float y=4.15f+i*3.55f;
                Box(105.67f,159.44f,y,y+3.07f,TarMetal,Rib,x,z);
                Box(109.07f,163.4f,y+3.02f,y+3.58f,Seam,Metal,x,z);
            }
            Box(108.97f,163.11f,14.79f,15.02f,Road,Stone,x,z);
            for(int s=-1;s<=1;s+=2){
                float xc=x+s*43.17f;
                float zz=z-49.22f;
                Box(17.65f,56.53f,14.91f,19.73f,Slate,Rib,xc,zz);
                Box(18.12f,56.91f,19.58f,20.52f,TarMetal,Metal,xc,zz);
                if(near){
                    for(int j=0;j<12;j++)Box(16.9f,.26f,20.47f,20.71f,Alloy,Metal,xc,zz+4.46f*(j-5.5f));
                    for(int k=0;k<20;k++){
                        float p=z-79.56f+8.34f*k;
                        Rod(V(x+s*53.41f,.89f,p),V(x+s*53.41f,15.14f,p),.51f,Light,5);
                    }
                }
            }
            if(!near)return;
            int marker=id==0?0x8d719f:id==1?0xad7051:id==2?0x97734d:0x6e9462;
            for(int j=0;j<6;j++){
                float p=z-14.52f+j*17.21f;
                for(int k=0;k<=28;k++){
                    float px=x+(k-14)*3.26f;
                    Edge(P(px,p-5.27f),P(px,p+5.27f),15.06f,.15f,Light,Paint);
                }
                Edge(P(x-45.62f,p),P(x+45.62f,p),15.07f,.33f,marker,Paint);
            }
            for(int j=0;j<7;j++)for(int k=-1;k<=1;k+=2){
                float p=x+k*52.77f,t=z-78.31f+j*25.39f;
                Rod(V(p,14.82f,t),V(p,20.71f,t),.124f,Light,6);
                Rod(V(p-1.04f,20.67f,t),V(p+1.04f,20.67f,t),.221f,Shell,4);
            }
        }
        void Route(Vector3[] nodes,float[] radii){
            Vector3 lastA=Vector3.zero,lastB=Vector3.zero;
            for(int i=0;i<nodes.Length;i++){
                var p=nodes[i];var edge=DriveEdge(nodes,radii,i);
                var a=p+edge;var b=p-edge;
                if(i>0){
                    Roof(lastA,a,b,lastB,Road,Stone,true);
                    for(int j=0;j<2;j++){
                        var x=j==0?a:b;var y=j==0?lastA:lastB;
                        Rod(y-U*.57f,x-U*.57f,.72f,Seam,5);
                        if(!near||i==12&&j==0)continue;
                        Rod(y+U*.41f,x+U*.41f,.114f,Light,5);
                        int count=Mathf.CeilToInt((x-y).magnitude/5.66f);
                        for(int k=0;k<count;k++){
                            var d=Vector3.Lerp(y,x,k/(float)count);
                            Rod(d-U*.37f,d+U*.52f,.099f,Seam,5);
                        }
                    }
                    if(i==1||i==nodes.Length-1){
                        int count=Mathf.CeilToInt((p-nodes[i-1]).magnitude/22.51f);
                        for(int k=1;k<count;k++){
                            var q=Vector3.Lerp(nodes[i-1],p,k/(float)count);
                            Rod(V(q.x,-1.06f,q.z),q,.873f,Concrete,8);
                        }
                    }
                }
                if(i>0&&i<nodes.Length-1&&i%2!=0)Rod(V(p.x,-1.56f,p.z),p,.94f,Concrete,8);
                lastA=a;lastB=b;
            }
        }
        void Piers(){
            // All three docks retain the surveyed changing widths, inset
            // triangular roof fields and long overhangs at their heads.
            foreach(var p in new[]{West,East,PierD}){
                Upper(p,12.08f,26.99f,Tint,RoofSilver,2);
                for(int i=0;i<p.Count;i++){
                    var a=p.At(i);var b=p.At(p.Next(i));
                    float len=(b-a).magnitude;
                    if(len<2.93f)continue;
                    var outDir=Left((b-a).normalized);
                    var dir=outDir*.89f;
                    Slab(a+dir,b+dir,2.63f,25.91f,26.99f,Pearl);
                    if(!near)continue;
                    Rod(At(a+dir*2.34f,26.48f),At(b+dir*2.34f,26.48f),.235f,Zinc,5);
                    if(len<8.96f)continue;
                    int n=Mathf.CeilToInt(len/9.36f);
                    for(int k=0;k<n;k++){
                        var m=Vector3.Lerp(a,b,(k+.5f)/n);
                        Rod(At(m,22.88f),At(m+dir*2.35f,26.33f),.227f,Seam,5);
                    }
                }
            }
            foreach(var p in new[]{RoomNW,RoomNE,RoomSW,RoomSE,RoomD,RoomEnd}){
                Ribbon(p,26.91f,28,Slate,Metal,0x3d5656);
                if(!near)continue;
                for(int i=0;i<p.Count;i++)
                    Rod(p.At(i,28.13f),p.At(p.Next(i),28.13f),.183f,Seam,4);
            }
            // The one bridge path in the packaged data ends on the west
            // apron. Its position and elbow are retained without inference.
            var root=P(-509.18f,-306.63f);var knee=P(-504.88f,-314.03f);
            Slab(root-(knee-root).normalized*.83f,knee,3.73f,6.31f,10.24f,Seam,Rib);
            Drum(near?16:9,2.17f,2.17f,6.13f,10.53f,Charcoal,Metal,knee.x,knee.z);
            Sleeve(knee,P(-504.98f,-337.93f));
            if(!near)return;
            Sleeve(P(-561.77f,-256.39f),P(-566.06f,-275.53f)); // w918828541 stand A8
            Sleeve(P(-502.71f,-300.50f),P(-484.49f,-307.76f)); // w918836494 stand A10
            Sleeve(P(-415.87f,-313.09f),P(-396.25f,-312.97f)); // w918836495 stand A11
            Sleeve(P(-423.49f,-312.27f),P(-442.94f,-314.75f)); // w1324700370 stand A10R
            Sleeve(P(-531.37f,553.31f),P(-531.99f,533.70f)); // w918834414 stand B7
            Sleeve(P(183.83f,339.61f),P(170.79f,354.27f)); // w918849150 stand E1
            Sleeve(P(114.53f,485.21f),P(123.05f,467.54f)); // w918849151 stand D4
            Sleeve(P(116.73f,421.91f),P(129.28f,408.93f)); // w918849152 stand D2
            Sleeve(P(-557.49f,-249.30f),P(-559.95f,-229.84f)); // w1324700366 stand A7R
            Sleeve(P(-363.97f,486.31f),P(-351.05f,501.07f)); // w1324700610 stand B6L
            Sleeve(P(-535.77f,-179.19f),P(-547.59f,-194.85f)); // w918828544 stand A7
            Sleeve(P(-509.67f,-94.99f),P(-524.22f,-108.14f)); // w918828546 stand A6
            Sleeve(P(-483.37f,-11.09f),P(-496.79f,-25.40f)); // w918828548 stand A5
            Sleeve(P(-454.27f,84.71f),P(-466.91f,69.71f)); // w918832374 stand A3
            Sleeve(P(-428.27f,168.31f),P(-442.33f,154.63f)); // w918832376 stand A2
            Sleeve(P(-442.97f,292.01f),P(-443.82f,272.41f)); // w918832378 stand B1
            Sleeve(P(-471.47f,374.91f),P(-477.65f,356.29f)); // w918833343 stand B3
            Sleeve(P(-502.57f,469.41f),P(-504.22f,449.86f)); // w918833345 stand B5
            Sleeve(P(-452.77f,92.21f),P(-453.69f,111.80f)); // w1324700358 stand A2R
            Sleeve(P(-338.47f,415.61f),P(-346.31f,433.59f)); // w918835323 stand B4
            Sleeve(P(-257.97f,328.91f),P(-268.61f,345.39f)); // w918835324 stand C4
            Sleeve(P(-243.07f,330.71f),P(-236.97f,348.38f)); // w918835326 stand C3
            Sleeve(P(-175.27f,334.81f),P(-184.44f,350.55f)); // w918835327 stand C2
            Sleeve(P(-29.47f,420.91f),P(-45.19f,409.18f)); // w918835328 stand D3
            Sleeve(P(-100.07f,337.61f),P(-90.19f,354.56f)); // w918835329 stand D1
            Sleeve(P(-160.17f,336.81f),P(-146.98f,351.33f)); // w918835330 stand C1
            Sleeve(P(-30.17f,469.31f),P(-46.22f,458.03f)); // w918835331 stand D5
            Sleeve(P(-29.87f,539.21f),P(-29.05f,519.61f)); // w918836133 stand D7
            Sleeve(P(111.05f,492.17f),P(108.68f,511.64f)); // w918849149 stand D6
            Sleeve(P(575.63f,-290.39f),P(595.12f,-288.14f)); // w918851686 stand G10
            Sleeve(P(491.63f,-292.29f),P(511.11f,-290.01f)); // w918851687 stand G11
            Sleeve(P(568.67f,-280.27f),P(549.23f,-282.89f)); // w1324700573 stand G11R
            Sleeve(P(631.70f,-253.93f),P(625.91f,-272.67f)); // w1324700575 stand G10R
            Sleeve(P(645.24f,-244.62f),P(650.96f,-225.86f)); // w918851683 stand G8
            Sleeve(P(641.29f,-176.11f),P(649.88f,-193.75f)); // w1324700579 stand G8R
            Sleeve(P(644.53f,-167.19f),P(658.90f,-153.83f)); // w1324700580 stand G7L
            Sleeve(P(615.47f,-95.69f),P(624.21f,-113.26f)); // w1324700581 stand G7R
            Sleeve(P(617.33f,-87.39f),P(631.63f,-73.96f)); // w1324700582 stand G6L
            Sleeve(P(606.43f,540.51f),P(625.98f,542.14f)); // w1324700596 stand F7L
            Sleeve(P(436.73f,463.41f),P(434.48f,482.90f)); // w1324700607 stand F6R
            Sleeve(P(219.53f,340.41f),P(212.40f,355.25f)); // w918849153 stand E2
            Sleeve(P(279.63f,341.31f),P(264.22f,353.07f)); // w918849154 stand E3
            Sleeve(P(295.03f,343.41f),P(303.47f,361.12f)); // w918849155 stand E4
            Sleeve(P(342.23f,344.01f),P(350.41f,361.84f)); // w918849156 stand F2
            Sleeve(P(459.83f,537.51f),P(450.21f,520.42f)); // w918849160 stand F6
            Sleeve(P(579.93f,456.31f),P(584.71f,475.34f)); // w918850737 stand F5
            Sleeve(P(551.60f,376.82f),P(555.39f,396.06f)); // w918850739 stand F3
            Sleeve(P(526.33f,284.41f),P(530.52f,303.57f)); // w918850741 stand F1
            Sleeve(P(531.07f,161.87f),P(522.75f,179.64f)); // w918850743 stand G2
            Sleeve(P(559.33f,82.71f),P(550.98f,100.46f)); // w918851675 stand G4
            Sleeve(P(590.83f,-7.89f),P(582.58f,9.91f)); // w918851677 stand G5
            Sleeve(P(590.12f,-15.99f),P(598.88f,-33.54f)); // w1324700583 stand G6R
            Sleeve(P(557.15f,74.98f),P(565.93f,57.44f)); // w1324700585 stand G5R
            Sleeve(P(-559.07f,636.51f),P(-560.89f,616.98f)); // w918834416 stand B9
            Sleeve(P(-587.57f,720.01f),P(-588.59f,700.42f)); // w918834418 stand B12
            Sleeve(P(-584.17f,787.31f),P(-598.23f,773.63f)); // w918834420 stand B13
            Sleeve(P(-529.77f,824.31f),P(-549.35f,825.48f)); // w918834425 stand B15
            Sleeve(P(-457.97f,824.71f),P(-477.45f,827.05f)); // w918834427 stand B16
            Sleeve(P(-30.47f,611.11f),P(-28.45f,591.60f)); // w918836135 stand D9
            Sleeve(P(-32.21f,683.41f),P(-29.92f,663.93f)); // w918836137 stand D11
            Sleeve(P(-32.47f,755.51f),P(-32.50f,735.89f)); // w918836139 stand D13
            Sleeve(P(-44.77f,830.41f),P(-42.88f,810.89f)); // w918836141 stand D15
            Sleeve(P(-34.67f,900.41f),P(-33.86f,880.81f)); // w918836143 stand D17
            Sleeve(P(119.33f,851.41f),P(117.13f,870.90f)); // w918837479 stand D16
            Sleeve(P(102.81f,780.36f),P(100.37f,799.82f)); // w918837481 stand D14
            Sleeve(P(108.75f,707.99f),P(106.50f,727.47f)); // w918837483 stand D12
            Sleeve(P(107.73f,636.36f),P(105.45f,655.84f)); // w918849145 stand D10
            Sleeve(P(110.08f,564.18f),P(107.75f,583.65f)); // w918849147 stand D8
            Sleeve(P(-384.17f,586.11f),P(-368.23f,597.54f)); // w1324700612 stand B8L
            Sleeve(P(-385.17f,669.61f),P(-369.16f,680.94f)); // w1324700614 stand B10L
            Sleeve(P(-386.77f,753.91f),P(-370.94f,765.49f)); // w1324700616 stand B18L
            Sleeve(P(-391.86f,747.09f),P(-389.30f,727.65f)); // w918835317 stand B10
            Sleeve(P(-390.37f,662.38f),P(-387.77f,642.94f)); // w918835319 stand B8
            Sleeve(P(466.63f,642.01f),P(465.88f,622.41f)); // w918850715 stand F8
            Sleeve(P(465.63f,725.81f),P(460.21f,706.96f)); // w918850717 stand F12
            Sleeve(P(459.93f,804.51f),P(454.64f,785.62f)); // w918850719 stand F14
            Sleeve(P(461.93f,813.11f),P(450.78f,829.25f)); // w918850721 stand F15
            Sleeve(P(546.83f,847.21f),P(527.33f,845.09f)); // w918850723 stand F16
            Sleeve(P(671.13f,785.61f),P(668.72f,805.08f)); // w918850729 stand F19
            Sleeve(P(654.62f,710.04f),P(658.12f,729.34f)); // w918850731 stand F13
            Sleeve(P(632.23f,624.61f),P(637.02f,643.63f)); // w918850733 stand F9
            Sleeve(P(664.20f,776.90f),P(668.86f,758.74f)); // w1324700601 stand F13R
        }
        void Sleeve(Vector3 a,Vector3 b){
            var axis=(b-a).normalized;var side=Left(axis);
            var c=Vector3.Lerp(a,b,.53f);
            Slab(a-axis*.9f,c+axis*.31f,3.67f,6.26f,10.08f,Seam,Rib);
            Slab(c,b,3.24f,6.19f,9.88f,Slate,Rib);
            if(near)for(int s=-1;s<=1;s+=2){
                var u=a+side*(s*1.87f);var v=c+side*(s*1.87f);
                Skin(s>0?u:v,s>0?v:u,7.26f,9.45f,Tint,Window);
                Rod(At(u,7.27f),At(v,7.27f),.125f,Light,5);
            }
            Drum(near?14:7,1.94f,1.96f,6.09f,10.09f,Charcoal,Metal,b.x,b.z);
            Drum(near?14:7,2.01f,2.01f,10.04f,10.36f,Seam,Metal,b.x,b.z);
            var p=b-axis*1.62f;
            Rod(At(p,-1.23f),At(p,6.36f),.538f,Alloy,near?7:4);
        }
        // The three linked copper petals meet at two low saddles. Their
        // vertical returns narrow to a foot in front of the curved glazing.
        const int Copper=0xb47250,PinkMetal=0xd49468,Umber=0x8c543f;
        void Jetex(){
            Ribbon(Private,-2.57f,.26f,Charcoal,Stone,Concrete);
            int across=near?24:12,depth=near?14:8;
            for(int f=0;f<3;f++){
                bool middle=f==1;
                float cx=1591.38f+33.14f*f,cz=-909.71f-(middle?1.73f:.14f);
                float d=middle?24.72f:21.46f;
                Vector3 Petal(float t,float v,bool eave){
                    float k=Mathf.Cos(t*Mathf.PI*.5f),q=Mathf.Sin(t*Mathf.PI*.5f);
                    float edge=middle?.8f:.72f;
                    float outer=f==0&&t<0||f==2&&t>0?1:0;
                    float run=16.57f+outer*(eave?7.21f:3.39f);
                    float z=d*Mathf.Sqrt(Mathf.Max(.028f,1-q*q*(edge+.239f*outer)));
                    float h=(middle?16.46f:14.87f)-6.41f*q*q+1.36f*q*v-1.25f*v*v;
                    h+=outer*q*q*(5.3f+1.98f*(1-v*v));
                    float wave=(middle?1.43f:1.02f)*Mathf.Sin(3.14f*t-.47f)*v;
                    float end=(1-k)*(1-outer);
                    float row=Mathf.Lerp(cz,-910.53f,end);
                    z=Mathf.Lerp(z,14.36f,end);
                    h=Mathf.Lerp(h+wave,8.94f-2.18f*v*v,end);
                    return V(cx+run*q,h,row+v*z*(eave?1.092f:.934f));
                }
                for(int i=0;i<across;i++){
                    float u=i*2f/across-1,v=(i+1)*2f/across-1;
                    for(int j=0;j<depth;j++){
                        float a=j*2f/depth-1,b=(j+1)*2f/depth-1;
                        var l=Petal(u,a,true);var r=Petal(v,a,true);
                        var p=Petal(u,b,true);var q=Petal(v,b,true);
                        Roof(l,p,q,r,(i+j)%7==1?0xb87856:Copper,Metal,true);
                        if(near&&i%3==0)Rod(l,p,.073f,PinkMetal,4);
                        if(j==depth/2&&i==across/2)
                            Drum(near?18:10,.99f,.86f,l.y-.19f,l.y+.41f,Light,Metal,l.x,l.z);
                        if((f==0&&i==0)||(f==2&&i==across-1)){
                            var x0=f==0?l:r;var x1=f==0?p:q;
                            Rod(x0,x1,.38f,PinkMetal,near?8:4);
                            var a0=Petal(f==0?-1:1,a,false);
                            var a1=Petal(f==0?-1:1,b,false);
                            var o=V(0,.07f,0);
                            Quad(V(a0.x,1.13f,a0.z),V(a1.x,1.13f,a1.z),a1+o,a0+o,Blue,Window);
                            Quad(V(a1.x,1.13f,a1.z),V(a0.x,1.13f,a0.z),a0+o,a1+o,Blue,Window);
                            if(near)Rod(V(a0.x,.31f,a0.z),a0,.144f,TarMetal,5);
                            Roof(x0,x1,a1,a0,Umber,Metal,true);
                        }
                    }
                    for(int s=-1;s<=1;s+=2){
                        var a=Petal(u,s,true);var b=Petal(v,s,true);
                        var p=Petal(u,s,false);var q=Petal(v,s,false);
                        Rod(a,b,.46f,PinkMetal,near?8:5);
                        Rod(a-U*.42f,b-U*.42f,.26f,Umber,5);
                        var c=V(p.x,.12f,p.z);var e=V(q.x,.12f,q.z);
                        if(s==1)Quad(c,e,q,p,Glaze,Wall);else Quad(e,c,p,q,Blue,Wall);
                        if(near)Rod(c,p,.132f,TarMetal,5);
                    }
                }
            }
            for(int i=0;i<=1;i++)for(int s=-1;s<=1;s+=2){
                float x=1607.95f+33.14f*i,z=-910.53f+s*13.54f;
                var p=V(x,-.83f,z+2.13f*s);
                for(int j=0;j<(near?8:4);j++){
                    float t=j/(near?8f:4f),u=(j+1)/(near?8f:4f);
                    Vector3[] AtNeck(float k){
                        float r=1.37f+3.94f*k*k;
                        return Ring(near?18:10,r,p.y+8.49f*k,0,.54f,x,p.z+s*k*k*1.24f);
                    }
                    Loft(AtNeck(t),AtNeck(u),Copper,Metal,false);
                }
            }
            // Main entrance canopy, with two piers just behind its rim.
            Drum(near?28:12,5.83f,6.24f,4.14f,4.82f,Copper,Metal,1623.14f,-935.5f,.87f);
            for(int k=-1;k<=1;k+=2)Rod(V(1623.14f+k*4.32f,-1.32f,-938.55f),V(1623.14f+k*4.32f,4.52f,-938.55f),.284f,Seam,7);
        }
        const int TarMetal=0x384849;
        // The tower has a separate curved outer spar. The gap between the
        // spar and the stem remains open in the distant version as well.
        const int Ruby=0x9e3437,Alabaster=0xe5e5df;
        void Tulip(){
            int n=near?48:24;
            float angle=yaw;var saved=origin;
            origin+=Rotate(P(821.79f,112.32f),yaw);yaw+=.208f;
            Drum(n,15.44f,16.04f,-2.32f,3.19f,Tint,Wall,0,0,1.515f);
            for(int i=0;i<4;i++){
                float y=3.14f+1.09f*i,r=16.91f-i*.71f;
                Drum(n,r,r-.22f,y,y+.89f,i%2==0?Slate:Alloy,Metal,0,0,1.52f);
                Drum(n,r+.18f,r+.12f,y+.78f,y+1.14f,Pearl,Metal,0,0,1.52f);
            }
            Drum(n,14.36f,13.62f,7.46f,8.08f,Warm,Stone,0,0,1.53f);
            var edge=Ring(n,13.54f,8.03f,0,1.53f);
            if(near)for(int i=0;i<n;i++)Rails(edge[i],edge[(i+1)%n],0,Seam,true);
            yaw=angle;
            origin=saved+Rotate(P(816.52f,116.26f),yaw);yaw+=.408f;
            int count=near?26:12;
            Vector3 Profile(float t,float u){
                float bend=t*t*t,waist=4.57f-1.13f*Mathf.Sin(Mathf.PI*t)+2.87f*bend;
                return V(waist*Mathf.Cos(u)+2.57f*t,7.71f+63.32f*t,
                         (waist+.49f)*Mathf.Sin(u)-3.6f*bend);
            }
            for(int i=0;i<count;i++){
                float t=i/(float)count,h=(i+1f)/count;
                for(int j=0;j<n;j++){
                    float a=-j*2*Mathf.PI/n,b=-(j+1)*2*Mathf.PI/n;
                    var p=Profile(t,a);var q=Profile(t,b);
                    var l=Profile(h,a);var r=Profile(h,b);
                    Quad(p,q,r,l,j>n*.62f&&j<n*.78f?0xc2bcb3:Alabaster,Metal);
                    if(!near||i<7||j>21&&j<38)continue;
                    // Pin-size apertures are physical recessed-colour discs
                    // on the cladding, in offset rows around the bell.
                    var mid=Vector3.Lerp((p+l)*.5f,(q+r)*.5f,(i%2==0)?.32f:.68f);
                    var outside=V(Mathf.Cos((a+b)*.5f),0,Mathf.Sin((a+b)*.5f));
                    Rod(mid-outside*.36f,mid+outside*.065f,.077f+.068f*t,Slate,5);
                }
            }
            // Inner return of the swept petal. The paired curved side
            // faces and red reveal broaden near the cab and at the base.
            Vector3 Backbone(float t){
                float k=1-Mathf.Pow(1-t,2.04f);
                return V(3.77f+13.64f*k+2.25f*t*t,7.48f+61.53f*t,1.06f-2.11f*t);
            }
            for(int i=0;i<count;i++){
                float a=i/(float)count,b=(i+1f)/count;
                var p=Backbone(a);var q=Backbone(b);
                float w=5.16f+1.44f*Mathf.Cos(a*2*Mathf.PI);
                float d=5.16f+1.44f*Mathf.Cos(b*2*Mathf.PI);
                Loft(Ring(12,1.72f,p.y,0,w/3.44f,p.x,p.z),
                     Ring(12,1.72f,q.y,0,d/3.44f,q.x,q.z),Alabaster,Metal,false);
                for(int s=-1;s<=1;s+=2){
                    Rod(p+N*(s*w*.49f),q+N*(s*d*.49f),.187f,Seam,6);
                    Rod(p-E*1.69f+N*(s*.51f),q-E*1.69f+N*(s*.51f),.294f,Ruby,6);
                }
            }
            var hook=Backbone(1);
            for(int j=0;j<9;j++){
                float u=j/9f,v=(j+1)/9f;
                Vector3 Curl(float t)=>hook+V(-12.56f*t*t,4.18f*(1-(1-t)*(1-t)),-2.05f*t);
                var p=Curl(u);var q=Curl(v);
                Rod(p,q,1.74f,Alabaster,10);
                Rod(p-U*1.66f,q-U*1.66f,.273f,Ruby,6);
                Rod(p+N*1.94f,q+N*1.94f,1.11f,Light,9);
                Rod(p-N*1.94f,q-N*1.94f,1.11f,Light,9);
            }
            const float x=2.58f,z=-3.62f;
            Drum(n,7.39f,9.56f,70.89f,72.69f,Alabaster,Metal,x,z);
            Drum(n,9.55f,9.79f,72.63f,73.43f,0x963e39,Metal,x,z);
            for(int i=0;i<2;i++){
                float y=73.39f+i*5.62f,r=8.18f-.73f*i;
                Drum(n,r-.41f,r+1.28f,y,y+4.52f,Tint,Window,x,z);
                Drum(n,r+1.36f,r+1.55f,y+4.47f,y+4.94f,Zinc,Metal,x,z);
                Drum(n,r+1.55f,r+.23f,y+4.92f,y+5.67f,Alloy,Metal,x,z);
                if(near){
                    var a=Ring(24,r-.41f,y,0,1,x,z);var b=Ring(24,r+1.34f,y+4.53f,0,1,x,z);
                    for(int j=0;j<24;j++)Rod(a[j],b[j],.141f,Charcoal,5);
                }
            }
            Drum(n,6.74f,5.41f,84.66f,85.63f,Light,Metal,x,z);
            Drum(16,2.81f,2.51f,85.57f,86.73f,Slate,Metal,x,z);
            Rod(V(x,86.58f,z),V(x,90,z),.182f,Light,7);
            if(near)for(int j=0;j<6;j++){
                float a=j*Mathf.PI/3,px=x+4.72f*Mathf.Cos(a),pz=z+4.72f*Mathf.Sin(a);
                Rod(V(px,85.31f,pz),V(px,87.76f,pz),.086f,Slate,6);
            }
            origin=saved;yaw=angle;
        }
        // w687768729. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Terminal=new Plan(452,452,452,new int[]{
            -54787, 74071, -55047, 74881, -54677, 75051, -54827, 75561, -58417, 78731, -57857, 79401, -53997, 76091,
            -53777, 75361, -51437, 76131, -52977, 82431, -52747, 82511, -52697, 82671, -52327, 82761, -50657, 76301,
            -49317, 76521, -47407, 76721, -45747, 76791, -45797, 82471, -44857, 82491, -44757, 76811, -44097, 76801,
            -44077, 75351, -38677, 75391, -38667, 74721, -44067, 74601, -43927, 66941, -38517, 66961, -38517, 66251,
            -43907, 66121, -43857, 58571, -38417, 58611, -38407, 57941, -43837, 57841, -43807, 57271, -43737, 56471,
            -43187, 54511, -40647, 47181, -36397, 48631, -36177, 48001, -40427, 46481, -38297, 40051, -33847, 41561,
            -33597, 40941, -38057, 39341, -36087, 33571, -31507, 35061, -31317, 34431, -35857, 32891, -34707, 29521,
            -25317, 29641, -25327, 32421, -25787, 32421, -25797, 32891, -25167, 32911, -25167, 33091, -24307, 33071,
            -24297, 29661, -21697, 29691, -21747, 32541, -22317, 32541, -22297, 32951, -21567, 32921, -21567, 33131,
            -20767, 33101, -20747, 29701, -16897, 29771, -16947, 32621, -17527, 32611, -17527, 33481, -16877, 33521,
            -16877, 33661, -16017, 33681, -15977, 29771, -10927, 29841, -10957, 32721, -11527, 32711, -11547, 33581,
            -10917, 33601, -10917, 33741, -10007, 33761, -10027, 29851, -797, 29971, 793, 35501, -3837, 36951, -3787,
            37231, -3927, 37251, -3797, 37641, 993, 36261, 1543, 37991, 1923, 39581, 2053, 40871, 2033, 41871, -2817,
            41891, -2837, 42081, -2947, 42091, -2947, 42491, 1963, 42681, 1913, 46711, -2847, 46711, -2857, 46921, -3017,
            46931, -3017, 47341, 1933, 47501, 1813, 53911, -2987, 53921, -2987, 54141, -3117, 54121, -3117, 54561, 1803,
            54681, 1723, 61111, -3047, 61111, -3067, 61321, -3237, 61321, -3227, 61771, 1693, 61881, 1633, 68381, -3227,
            68341, -3227, 68611, -3307, 68601, -3327, 69031, 1603, 69121, 1533, 75561, -3247, 75551, -3247, 75771, -3417,
            75771, -3417, 76201, 1513, 76361, 1413, 80081, 1053, 81541, 443, 83181, 153, 83061, -4477, 83041, -4477,
            83261, -4627, 83271, -4637, 83691, 43, 83801, 233, 83841, -477, 85991, 1433, 86681, 293, 90101, -3467, 90041,
            -3447, 90301, -3637, 90311, -3627, 90701, 833, 90801, 2143, 86901, 3693, 87131, 4563, 87061, 5713, 86801,
            7913, 86091, 7633, 85121, 11933, 85141, 11933, 84921, 12143, 84891, 12143, 84471, 7443, 84391, 6813, 82391,
            6253, 80141, 6203, 77971, 11223, 78051, 11243, 77551, 11143, 77341, 6193, 77241, 6283, 70771, 11283, 70801,
            11283, 70141, 6303, 70031, 6403, 63601, 11383, 63641, 11363, 62981, 6393, 62851, 6503, 56371, 11323, 56421,
            11333, 55751, 6513, 55651, 6603, 49161, 11433, 49221, 11453, 48521, 6593, 48461, 6693, 42801, 11713, 42861,
            11733, 42521, 11673, 42191, 11443, 42081, 6703, 42041, 6683, 41341, 6773, 40371, 7013, 39001, 7973, 36221,
            12483, 37701, 12553, 37501, 12703, 37541, 12823, 37101, 8213, 35491, 10053, 30121, 18983, 30241, 18973, 33141,
            18383, 33121, 18383, 33961, 19043, 33971, 19023, 34181, 19853, 34191, 19913, 30251, 22553, 30291, 22563,
            33221, 21993, 33191, 21953, 34041, 22603, 34091, 22623, 34251, 23443, 34281, 23503, 30301, 28543, 30371,
            28563, 33371, 27963, 33321, 27963, 34131, 28613, 34171, 28623, 34331, 29503, 34341, 29473, 30381, 33323,
            30431, 33343, 33431, 32753, 33411, 32753, 34221, 33403, 34221, 33393, 34381, 34223, 34401, 34243, 30441,
            43693, 30571, 45173, 35461, 40603, 36861, 40693, 37111, 40513, 37171, 40683, 37591, 45383, 36161, 47913,
            44281, 43483, 45671, 43673, 46341, 48103, 44981, 50373, 52301, 45983, 53751, 46153, 54381, 50603, 53041,
            52013, 57661, 52213, 58971, 52153, 64251, 46663, 64201, 46653, 64841, 52133, 64961, 52033, 72651, 46563,
            72581, 46583, 73261, 52003, 73411, 51933, 78741, 45993, 80451, 46193, 81311, 53423, 79231, 53453, 78791,
            54703, 78831, 54683, 84721, 55003, 84721, 55013, 84881, 55363, 84871, 55493, 78781, 57833, 78521, 59243,
            78261, 60913, 77841, 62553, 83051, 63383, 82821, 62043, 78321, 63313, 77921, 67113, 78561, 67143, 78351,
            67323, 78321, 67363, 77821, 63243, 77251, 62553, 77441, 62493, 77301, 62963, 77181, 61423, 72201, 65743,
            70921, 65583, 70271, 61223, 71491, 58843, 63791, 63223, 62461, 62993, 61761, 58613, 63001, 56243, 55441,
            60643, 54051, 60443, 53371, 56023, 54761, 54833, 50951, 53693, 47011, 57993, 45631, 57783, 45001, 53483,
            46321, 51173, 38931, 55513, 37571, 55343, 36991, 50953, 38321, 48353, 29801, 52633, 28441, 52393, 27761,
            48123, 29161, 47643, 27751, 47303, 26271, 47073, 24741, 46983, 22521, 47073, 20611, 47313, 19161, 48693,
            14681, 53293, 16251, 53443, 15941, 53453, 15701, 53383, 15521, 48993, 13851, 51393, 6711, 55933, 8271, 56103,
            7801, 55963, 7751, 55993, 7601, 51653, 5991, 54523, -2389, 59083, -789, 59253, -1319, 59173, -1539, 54763,
            -3169, 57203, -10359, 61733, -8739, 61983, -9409, 57473, -11069, 59903, -18309, 64453, -16719, 64623, -17239,
            64553, -17459, 60143, -19039, 61373, -22669, 60783, -22859, 65193, -24749, 65103, -24929, 65343, -25049,
            65023, -25709, 64783, -25579, 64593, -26009, 59233, -23689, 59153, -23419, 57343, -23959, 57523, -24619,
            57563, -29039, 56893, -29079, 56783, -24679, 56703, -24089, 54923, -24379, 52823, -24499, 50593, -24539,
            50543, -23559, 49103, -23589, 49163, -29229, 48463, -29289, 48383, -22909, 50523, -22869, 50533, -18539,
            50383, -7929, 50293, -5689, 50143, -4449, 49683, -2789, 47873, 2691, 44043, 13921, 43333, 13891, 43333, 12701,
            34043, 12571, 34113, 5181, 34323, -7839, -23337, -8619, -23607, 11421, -33057, 11271, -33067, 12301, -34387,
            12271, -39827, -5259, -40077, -6739, -40157, -17629, -39937, -26099, -41677, -26359, -41587, -31309, -42347,
            -31319, -42437, -26379, -45337, -26179, -48027, -25599, -48227, -26199, -50557, -30589, -50767, -30509,
            -50917, -30659, -51517, -30419, -51467, -30199, -51777, -30029, -49647, -25599, -56177, -25639, -56187,
            -25439, -56257, -25369, -56257, -24939, -50327, -24839, -50727, -24719, -49087, -19369, -53577, -17919,
            -53387, -17219, -48837, -18569, -46507, -10969, -50967, -9499, -50767, -8799, -46257, -10179, -43917, -2559,
            -48337, -1109, -48267, -869, -48297, -789, -48187, -389, -43667, -1729, -40967, 7041, -45427, 8471, -45377,
            8841, -45277, 9221, -40727, 7821, -38397, 15411, -42827, 16831, -42647, 17521, -38157, 16191, -37777, 17941,
            -37627, 19801, -37687, 22021, -37907, 23711, -38347, 25821, -40027, 30591, -44297, 29201, -44517, 29831,
            -40267, 31291, -42867, 38911, -47147, 37491, -47367, 38151, -43097, 39601, -46047, 48371, -50257, 46941,
            -50537, 47631, -46287, 49091, -48877, 56721, -53137, 55331, -53337, 55961, -49117, 57431, -51677, 65021,
            -55907, 63651, -56147, 64301, -51927, 65741, -54537, 73401, -58757, 72001, -58957, 72611
        },new int[]{
            0, 1, 2, 3, 4, 5, 3, 6, 7, 8, 9, 10, 10, 11, 12, 24, 14, 15, 19, 17, 18, 19, 20, 21, 21, 22, 23, 25, 26, 27,
            32, 30, 31, 36, 37, 38, 43, 41, 42, 44, 45, 46, 50, 51, 52, 53, 54, 55, 58, 59, 60, 61, 62, 63, 66, 67, 68,
            69, 70, 71, 74, 75, 76, 77, 78, 79, 87, 83, 84, 84, 85, 86, 96, 92, 93, 93, 94, 95, 97, 98, 99, 99, 100, 101,
            103, 104, 105, 105, 106, 107, 114, 110, 111, 111, 112, 113, 115, 116, 117, 117, 118, 119, 121, 122, 123, 123,
            124, 125, 135, 131, 132, 132, 133, 134, 136, 137, 138, 139, 140, 141, 141, 142, 143, 156, 146, 147, 150, 148,
            149, 150, 151, 152, 152, 153, 154, 161, 159, 160, 158, 161, 162, 163, 164, 165, 167, 168, 169, 171, 172, 173,
            175, 176, 177, 183, 180, 181, 181, 182, 183, 188, 189, 190, 190, 191, 192, 196, 197, 198, 199, 200, 201, 204,
            205, 206, 207, 208, 209, 212, 213, 214, 215, 216, 217, 220, 221, 222, 223, 224, 225, 228, 229, 230, 230, 231,
            232, 237, 235, 236, 241, 239, 240, 247, 245, 246, 248, 249, 250, 252, 253, 254, 252, 255, 256, 257, 258, 259,
            259, 260, 261, 278, 265, 276, 268, 266, 267, 269, 270, 271, 271, 272, 273, 269, 274, 275, 276, 277, 278, 281,
            279, 280, 282, 283, 284, 289, 287, 288, 291, 292, 293, 295, 296, 297, 299, 300, 301, 313, 310, 311, 311, 312,
            313, 318, 316, 317, 315, 319, 320, 324, 322, 323, 321, 324, 325, 329, 327, 328, 333, 331, 332, 330, 333, 334,
            334, 335, 336, 336, 337, 338, 341, 339, 340, 336, 342, 343, 349, 346, 347, 347, 348, 349, 359, 352, 354, 352,
            353, 354, 355, 356, 357, 367, 368, 369, 370, 371, 372, 373, 374, 375, 379, 380, 381, 384, 382, 383, 385, 401,
            379, 389, 387, 388, 392, 390, 391, 392, 393, 394, 399, 395, 396, 396, 397, 398, 399, 400, 401, 404, 402, 403,
            408, 406, 407, 409, 410, 411, 411, 412, 413, 419, 416, 417, 417, 418, 419, 423, 421, 422, 432, 430, 431, 433,
            434, 435, 440, 438, 439, 441, 442, 443, 448, 446, 447, 0, 450, 451, 6, 3, 5, 13, 10, 12, 24, 15, 16, 17, 19,
            16, 21, 23, 24, 25, 27, 28, 30, 32, 29, 36, 38, 39, 41, 43, 40, 44, 46, 47, 50, 52, 53, 50, 55, 56, 58, 60,
            61, 58, 63, 64, 66, 68, 69, 66, 71, 72, 74, 76, 77, 74, 79, 80, 87, 84, 86, 96, 93, 95, 102, 99, 101, 108,
            105, 107, 114, 111, 113, 120, 117, 119, 126, 123, 125, 131, 135, 130, 132, 134, 135, 139, 141, 143, 156, 147,
            148, 155, 152, 154, 159, 161, 158, 163, 165, 166, 167, 169, 170, 171, 173, 174, 175, 177, 178, 180, 183, 179,
            193, 190, 192, 196, 198, 199, 196, 201, 202, 204, 206, 207, 204, 209, 210, 212, 214, 215, 212, 217, 218, 220,
            222, 223, 220, 225, 226, 233, 230, 232, 235, 237, 234, 239, 241, 238, 245, 247, 244, 248, 250, 251, 255, 252,
            254, 262, 259, 261, 278, 264, 265, 266, 268, 265, 274, 271, 273, 279, 281, 278, 282, 284, 285, 287, 289, 286,
            291, 293, 294, 295, 297, 298, 299, 301, 302, 310, 313, 309, 316, 318, 315, 322, 324, 321, 327, 329, 326, 331,
            333, 330, 339, 341, 338, 336, 343, 344, 346, 349, 345, 352, 359, 351, 355, 357, 358, 81, 372, 373, 384, 379,
            381, 382, 384, 381, 394, 389, 392, 390, 392, 389, 399, 396, 398, 402, 404, 401, 406, 408, 405, 414, 411, 413,
            416, 419, 415, 421, 423, 420, 430, 432, 429, 433, 435, 436, 438, 440, 437, 441, 443, 444, 446, 448, 445, 450,
            0, 449, 2, 3, 7, 10, 13, 8, 21, 16, 19, 16, 21, 24, 445, 28, 29, 43, 433, 40, 428, 48, 427, 55, 50, 53, 63,
            58, 61, 71, 66, 69, 79, 74, 77, 83, 87, 82, 92, 96, 91, 99, 102, 97, 105, 108, 103, 110, 114, 109, 117, 120,
            115, 123, 126, 121, 130, 135, 129, 139, 143, 144, 155, 148, 150, 152, 155, 150, 114, 167, 170, 108, 171, 174,
            102, 175, 178, 179, 183, 184, 190, 193, 188, 201, 196, 199, 209, 204, 207, 217, 212, 215, 225, 220, 223, 230,
            233, 228, 241, 290, 238, 263, 251, 262, 256, 251, 252, 251, 256, 257, 259, 262, 257, 275, 268, 269, 271, 274,
            269, 282, 247, 281, 243, 286, 242, 295, 234, 294, 233, 295, 298, 227, 299, 302, 309, 313, 314, 319, 315, 318,
            326, 361, 325, 345, 334, 344, 344, 334, 336, 338, 341, 336, 345, 349, 350, 359, 355, 358, 80, 373, 73, 385,
            379, 384, 389, 394, 387, 395, 399, 394, 379, 401, 404, 409, 378, 408, 411, 414, 409, 376, 420, 423, 433, 43,
            432, 440, 36, 437, 33, 441, 32, 29, 444, 445, 0, 7, 449, 7, 0, 2, 449, 8, 13, 448, 14, 25, 14, 448, 13, 44,
            432, 43, 50, 56, 49, 58, 64, 57, 66, 72, 65, 74, 80, 73, 187, 89, 186, 179, 96, 97, 174, 103, 108, 167, 114,
            115, 163, 120, 121, 129, 135, 136, 145, 139, 144, 156, 148, 155, 167, 115, 166, 103, 174, 175, 91, 185, 90,
            82, 193, 81, 196, 202, 195, 204, 210, 203, 212, 218, 211, 220, 226, 219, 291, 238, 290, 242, 289, 241, 262,
            251, 257, 251, 278, 248, 276, 268, 275, 285, 244, 282, 242, 286, 289, 234, 295, 233, 227, 302, 303, 321, 365,
            320, 362, 325, 361, 350, 334, 345, 342, 336, 341, 360, 351, 359, 355, 359, 354, 65, 373, 64, 401, 385, 386,
            387, 394, 386, 386, 399, 401, 377, 414, 415, 39, 437, 36, 25, 445, 448, 13, 448, 449, 14, 24, 25, 445, 25, 28,
            432, 47, 429, 64, 373, 57, 81, 373, 80, 194, 370, 81, 89, 187, 88, 178, 97, 102, 171, 108, 109, 145, 136, 138,
            139, 145, 138, 129, 146, 156, 109, 170, 171, 185, 91, 184, 226, 369, 219, 369, 306, 367, 367, 306, 307, 227,
            305, 226, 238, 291, 237, 278, 251, 263, 268, 276, 265, 286, 243, 285, 299, 228, 298, 329, 361, 326, 360, 329,
            330, 351, 360, 350, 376, 424, 375, 405, 379, 404, 399, 386, 394, 376, 415, 419, 36, 440, 35, 444, 32, 441, 8,
            449, 7, 73, 373, 72, 372, 81, 370, 96, 179, 91, 170, 109, 114, 136, 145, 129, 146, 129, 145, 184, 91, 179,
            306, 226, 305, 278, 263, 264, 281, 248, 278, 294, 237, 291, 325, 363, 321, 330, 350, 360, 425, 375, 424, 379,
            408, 378, 408, 379, 405, 415, 376, 377, 34, 441, 33, 444, 29, 32, 195, 369, 194, 175, 102, 103, 156, 128, 129,
            128, 156, 157, 97, 178, 179, 305, 227, 304, 248, 281, 247, 237, 294, 234, 364, 321, 363, 334, 350, 330, 378,
            409, 377, 35, 441, 34, 126, 162, 121, 157, 127, 128, 127, 157, 158, 247, 282, 244, 365, 321, 364, 329, 360,
            361, 414, 377, 409, 441, 35, 440, 158, 126, 127, 126, 158, 162, 244, 285, 243, 363, 325, 362, 420, 376, 419,
            437, 39, 436, 163, 121, 162, 166, 120, 163, 290, 241, 289, 320, 365, 315, 424, 376, 423, 40, 436, 39, 120,
            166, 115, 233, 298, 228, 366, 315, 365, 49, 375, 425, 436, 40, 433, 186, 90, 185, 299, 227, 228, 315, 366,
            314, 49, 425, 426, 47, 432, 44, 90, 186, 89, 304, 227, 303, 314, 366, 309, 49, 426, 48, 48, 429, 47, 188, 88,
            187, 306, 369, 226, 309, 366, 308, 375, 49, 373, 429, 48, 428, 88, 188, 87, 219, 369, 218, 367, 308, 366, 427,
            48, 426, 87, 188, 82, 218, 369, 211, 308, 367, 307, 56, 373, 49, 193, 82, 188, 211, 369, 210, 210, 369, 203,
            57, 373, 56, 81, 193, 194, 203, 369, 202, 72, 373, 65, 202, 369, 195, 370, 194, 369
        });
        // w1461816142. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Private=new Plan(26,26,26,new int[]{
            158087, -89476, 159237, -88916, 160227, -88976, 160687, -89736, 161847, -89276, 162897, -88776, 163817,
            -89106, 164147, -89636, 164937, -89146, 165827, -89076, 166817, -89376, 167317, -90226, 167707, -91216,
            167087, -92566, 165967, -93096, 164907, -92926, 164447, -92666, 163457, -93356, 162367, -93396, 161347,
            -92896, 160657, -92336, 159897, -92796, 158847, -92996, 158017, -92606, 157497, -91476, 157167, -90526
        },new int[]{
            3, 1, 2, 7, 5, 6, 7, 8, 9, 9, 10, 11, 11, 12, 13, 11, 14, 15, 16, 17, 18, 4, 19, 20, 24, 21, 22, 22, 23, 24,
            24, 25, 0, 1, 3, 0, 5, 7, 4, 7, 9, 11, 14, 11, 13, 7, 18, 19, 3, 21, 24, 24, 0, 3, 19, 4, 7, 16, 11, 15, 21,
            3, 20, 4, 20, 3, 11, 16, 7, 18, 7, 16
        });
        // w1282537125. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Main=new Plan(11,11,11,new int[]{
            7775, 30060, 10055, 30120, 43110, 30565, 43330, 12695, 34050, 12575, 34320, -7840, -23340, -8615, -23605,
            11420, -33055, 11275, -33305, 29535, -795, 29975
        },new int[]{
            4, 1, 2, 2, 3, 4, 10, 6, 7, 7, 8, 9, 6, 10, 0, 1, 4, 0, 6, 0, 5, 10, 7, 9, 5, 0, 4
        });
        // w1282537126. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan West=new Plan(41,41,41,new int[]{
            -34390, 12275, -39830, -5265, -40085, -6740, -40130, -9960, -40155, -17635, -39935, -26105, -41680, -26355,
            -42440, -26380, -43715, -26305, -45335, -26180, -48025, -25600, -50730, -24715, -38160, 16190, -37780, 17945,
            -37630, 19805, -37690, 22015, -37910, 23710, -38350, 25825, -40025, 30595, -42870, 38915, -51675, 65020,
            -55050, 74880, -54675, 75050, -53775, 75360, -51440, 76130, -50665, 76305, -49320, 76515, -47410, 76720,
            -45750, 76795, -44105, 76800, -43910, 66125, -43855, 58575, -43810, 57270, -43740, 56470, -43600, 55850,
            -42570, 52625, -40650, 47175, -38300, 40055, -34705, 29515, -33305, 29535, -33070, 12305
        },new int[]{
            4, 5, 6, 9, 4, 8, 11, 4, 10, 1, 12, 0, 35, 20, 34, 20, 21, 22, 20, 23, 24, 20, 26, 30, 30, 27, 28, 28, 29, 30,
            16, 39, 15, 14, 39, 40, 7, 4, 6, 4, 11, 3, 25, 20, 24, 23, 20, 22, 30, 26, 27, 20, 30, 31, 13, 40, 0, 8, 4, 7,
            34, 20, 33, 26, 20, 25, 17, 38, 16, 10, 4, 9, 20, 31, 32, 38, 18, 37, 3, 11, 2, 20, 32, 33, 19, 37, 18, 2, 11,
            1, 20, 35, 19, 18, 38, 17, 12, 1, 11, 36, 19, 35, 0, 12, 13, 37, 19, 36, 40, 13, 14, 39, 16, 38, 39, 14, 15
        });
        // w1282537127. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan East=new Plan(47,47,47,new int[]{
            48105, 44985, 51450, 55695, 52020, 57665, 52220, 58970, 51935, 78745, 54705, 78835, 56655, 78675, 57835,
            78525, 59250, 78255, 60915, 77845, 62495, 77300, 62970, 77180, 62550, 75915, 61230, 71490, 58615, 63000,
            54840, 50945, 53485, 46325, 50955, 38315, 48355, 29800, 47645, 27750, 47305, 26270, 47070, 24740, 46980,
            22525, 47075, 20610, 47310, 19160, 47920, 17095, 48695, 14680, 51390, 6705, 54520, -2395, 57205, -10355,
            57480, -11075, 61375, -22670, 59430, -23330, 57345, -23965, 54930, -24375, 52825, -24495, 50595, -24535,
            50525, -22870, 50390, -7925, 50290, -5695, 50150, -4445, 49685, -2790, 47880, 2690, 44045, 13925, 43335,
            13895, 43110, 30565, 43695, 30575
        },new int[]{
            13, 4, 5, 13, 6, 7, 12, 9, 10, 10, 11, 12, 4, 13, 14, 0, 16, 17, 46, 18, 19, 30, 38, 29, 32, 30, 31, 30, 33,
            34, 34, 37, 30, 35, 36, 37, 22, 44, 45, 2, 15, 1, 13, 5, 6, 9, 12, 8, 8, 12, 13, 18, 46, 17, 33, 30, 32, 37,
            34, 35, 30, 37, 38, 23, 44, 22, 4, 14, 3, 13, 7, 8, 29, 38, 28, 28, 38, 39, 25, 43, 24, 3, 14, 2, 40, 28, 39,
            41, 28, 40, 20, 45, 46, 15, 2, 14, 42, 28, 41, 44, 24, 43, 1, 15, 0, 28, 42, 27, 16, 0, 15, 43, 27, 42, 0, 17,
            46, 27, 43, 26, 46, 19, 20, 26, 43, 25, 45, 20, 21, 24, 44, 23, 45, 21, 22
        });
        // w1282537128. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan PierD=new Plan(33,33,33,new int[]{
            1540, 37990, 1920, 39580, 2050, 40870, 2030, 41870, 1965, 42675, 1930, 47500, 1700, 61880, 1485, 78755, 1420,
            80080, 1050, 81545, 440, 83185, -480, 85990, 1430, 86680, 2145, 86900, 2780, 87030, 3695, 87130, 4560, 87060,
            5715, 86800, 7915, 86095, 7445, 84385, 6815, 82395, 6250, 80140, 6195, 77245, 6610, 49165, 6595, 48455, 6690,
            42805, 6685, 41335, 6770, 40370, 7010, 39005, 10055, 30120, 7775, 30060, -795, 29975, 990, 36255
        },new int[]{
            25, 5, 24, 21, 7, 8, 12, 10, 11, 10, 12, 13, 20, 15, 16, 20, 16, 17, 17, 18, 19, 4, 25, 3, 27, 2, 26, 28, 29,
            30, 30, 31, 32, 6, 23, 5, 14, 10, 13, 10, 20, 9, 17, 19, 20, 3, 26, 2, 32, 28, 30, 28, 32, 0, 7, 22, 6, 15,
            10, 14, 20, 10, 15, 1, 28, 0, 21, 8, 9, 9, 20, 21, 28, 1, 27, 23, 6, 22, 7, 21, 22, 2, 27, 1, 24, 5, 23, 26,
            3, 25, 5, 25, 4
        });
        // w1282537129. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan RoomNW=new Plan(10,10,10,new int[]{
            -47835, 74030, -46215, 74145, -46025, 57715, -46050, 57425, -46155, 57320, -46285, 57295, -46445, 57365,
            -46600, 57610, -51870, 73155, -50175, 73665
        },new int[]{
            0, 1, 2, 5, 3, 4, 3, 5, 6, 9, 7, 8, 2, 9, 0, 3, 6, 2, 2, 6, 7, 2, 7, 9
        });
        // w1282537134. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan RoomNE=new Plan(10,10,10,new int[]{
            55375, 59695, 55210, 59620, 55080, 59645, 54975, 59745, 54945, 60035, 54760, 76465, 56385, 76385, 58730,
            76075, 60435, 75600, 55520, 59945
        },new int[]{
            3, 1, 2, 0, 3, 4, 4, 5, 6, 9, 7, 8, 4, 9, 0, 1, 3, 0, 7, 4, 6, 7, 9, 4
        });
        // w1282537135. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan RoomSE=new Plan(9,9,9,new int[]{
            54490, -21820, 52865, -21935, 52685, -5980, 52760, -5785, 52890, -5730, 53095, -5730, 53250, -5855, 58520,
            -20940, 56825, -21455
        },new int[]{
            0, 1, 2, 2, 3, 4, 4, 5, 6, 6, 7, 8, 8, 0, 2, 2, 4, 6, 6, 8, 2
        });
        // w1282537136. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan RoomSW=new Plan(9,9,9,new int[]{
            -42815, -7635, -42600, -7625, -42420, -7730, -42370, -7900, -42030, -23830, -43655, -23750, -46000, -23440,
            -47705, -22965, -43000, -7735
        },new int[]{
            3, 1, 2, 5, 3, 4, 3, 5, 6, 6, 7, 8, 1, 3, 0, 8, 3, 6, 0, 3, 8
        });
        // w1282537147. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan RoomD=new Plan(8,8,8,new int[]{
            4390, 38615, 4495, 38725, 4745, 38735, 4875, 38650, 4950, 38500, 7775, 30060, 2060, 29985, 4325, 38450
        },new int[]{
            0, 1, 2, 0, 3, 4, 7, 5, 6, 4, 7, 0, 3, 0, 2, 5, 7, 4
        });
        // w1346935168. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan RoomEnd=new Plan(10,10,10,new int[]{
            3090, 84780, 3905, 84900, 4700, 84855, 5600, 84630, 4240, 80675, 4135, 80580, 4010, 80545, 3850, 80580, 3750,
            80710, 2430, 84550
        },new int[]{
            4, 1, 2, 2, 3, 4, 8, 5, 6, 6, 7, 8, 8, 9, 0, 8, 1, 4, 5, 8, 4, 1, 8, 0
        });
        // w1116947583. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Canopy=new Plan(4,4,4,new int[]{
            34490, -13305, -23370, -14640, -23340, -8615, 34320, -7840
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w596215848. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan TowerBase=new Plan(19,19,19,new int[]{
            82470, 13595, 83090, 13225, 83465, 12545, 83710, 11550, 83655, 10450, 83350, 9575, 83010, 9135, 82570, 8715,
            82025, 8590, 81600, 8595, 81140, 8890, 81235, 9770, 81215, 10465, 80985, 11100, 80695, 11565, 80420, 11890,
            80775, 12950, 81300, 13480, 81885, 13635
        },new int[]{
            18, 1, 2, 6, 11, 5, 7, 11, 6, 11, 7, 8, 11, 9, 10, 14, 15, 16, 16, 17, 18, 1, 18, 0, 12, 5, 11, 9, 11, 8, 18,
            14, 16, 14, 18, 2, 5, 12, 4, 14, 2, 13, 4, 12, 3, 3, 13, 2, 13, 3, 12
        });
        // w596215849. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan TowerCore=new Plan(17,17,17,new int[]{
            81650, 11170, 81510, 11195, 81385, 11260, 81285, 11360, 81200, 11625, 81285, 11890, 81385, 11995, 81510,
            12060, 81650, 12080, 81810, 12050, 81945, 11975, 82045, 11850, 82100, 11705, 82100, 11545, 82045, 11400,
            81945, 11275, 81810, 11200
        },new int[]{
            16, 1, 2, 2, 3, 4, 8, 5, 6, 6, 7, 8, 11, 9, 10, 14, 11, 12, 12, 13, 14, 14, 15, 16, 1, 16, 0, 11, 4, 5, 5, 8,
            9, 4, 14, 2, 14, 16, 2, 9, 11, 5, 14, 4, 11
        });
        // w1392389847. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan MetroRoof=new Plan(4,4,4,new int[]{
            11940, -43335, -1475, -43535, -1505, -41645, 11910, -41440
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1427723661. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Plaza=new Plan(12,12,12,new int[]{
            170, -25485, 30, -16595, 9800, -16440, 9945, -25475, 12445, -25435, 12465, -26765, 10400, -26795, 10510,
            -33615, -380, -33785, -485, -27025, -1800, -27045, -1825, -25515
        },new int[]{
            0, 1, 2, 6, 4, 5, 9, 7, 8, 9, 10, 11, 0, 2, 3, 4, 6, 3, 7, 9, 6, 9, 11, 0, 0, 3, 6, 6, 9, 0
        });
        // w1136820629. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk0=new Plan(5,5,5,new int[]{
            6335, -28520, 6405, -32225, 5540, -32260, 4790, -32200, 4750, -28525
        },new int[]{
            0, 1, 2, 2, 3, 4, 4, 0, 2
        });
        // w1136820630. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk1=new Plan(6,6,6,new int[]{
            4960, -21505, 5685, -21515, 6215, -21400, 6260, -26120, 4625, -26140, 4585, -21405
        },new int[]{
            1, 2, 3, 0, 4, 5, 4, 1, 3, 1, 4, 0
        });
        // w1136820631. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk2=new Plan(4,4,4,new int[]{
            6270, -16495, 6305, -19155, 4675, -19185, 4635, -16520
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // w1136820632. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk3=new Plan(15,15,15,new int[]{
            4960, -21505, 4585, -21405, 4385, -21250, 4295, -20905, 4265, -20550, 4300, -20115, 4425, -19310, 4675,
            -19185, 6395, -19170, 6615, -19745, 6690, -20225, 6690, -20620, 6605, -21055, 6430, -21335, 5685, -21515
        },new int[]{
            3, 1, 2, 0, 3, 4, 7, 5, 6, 9, 7, 8, 5, 9, 10, 14, 11, 12, 12, 13, 14, 3, 0, 1, 14, 4, 5, 5, 10, 14, 11, 14,
            10, 9, 5, 7, 4, 14, 0
        });
        // w1136820633. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk4=new Plan(16,16,16,new int[]{
            4555, -28400, 4440, -28230, 4370, -27885, 4335, -27455, 4355, -26905, 4450, -26290, 4625, -26140, 6260,
            -26120, 6520, -26170, 6665, -26540, 6730, -26965, 6770, -27665, 6735, -27985, 6590, -28315, 6335, -28520,
            4750, -28525
        },new int[]{
            15, 1, 2, 10, 7, 9, 4, 5, 6, 9, 7, 8, 4, 10, 3, 14, 11, 12, 12, 13, 14, 1, 15, 0, 11, 3, 10, 7, 4, 6, 14, 2,
            11, 2, 14, 15, 7, 10, 4, 3, 11, 2
        });
        // w1136820634. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk5=new Plan(15,15,15,new int[]{
            4480, -32795, 4500, -32435, 4610, -32255, 4790, -32200, 5540, -32260, 6665, -32205, 6755, -32345, 6860,
            -32795, 6825, -33555, 6615, -33680, 6185, -33680, 5595, -33745, 5020, -33700, 4575, -33700, 4475, -33070
        },new int[]{
            3, 1, 2, 0, 3, 4, 4, 5, 6, 9, 7, 8, 7, 9, 10, 4, 14, 0, 12, 13, 14, 1, 3, 0, 7, 4, 6, 4, 7, 10, 14, 4, 12, 12,
            4, 11, 4, 10, 11
        });
        // w1136820635. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Walk6=new Plan(5,5,5,new int[]{
            6185, -33680, 6320, -41515, 5110, -41530, 5020, -33700, 5595, -33745
        },new int[]{
            4, 1, 2, 2, 3, 4, 1, 4, 0
        });
        // aerial garage 0. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Block0=new Plan(4,4,4,new int[]{
            -23500, -33931, -23744, -17633, -12845, -17470, -12601, -33768
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // aerial garage 1. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Block1=new Plan(4,4,4,new int[]{
            -11082, -33745, -11327, -17447, -428, -17283, -183, -33582
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // aerial garage 2. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Block2=new Plan(4,4,4,new int[]{
            10920, -33415, 10676, -17117, 21575, -16953, 21819, -33251
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        // aerial garage 3. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Block3=new Plan(4,4,4,new int[]{
            23241, -33230, 22997, -16932, 33895, -16768, 34140, -33067
        },new int[]{
            3, 1, 2, 1, 3, 0
        });
        static readonly Plan[] Footprints={
            Terminal, Private, Main, West, East, PierD, RoomNW, RoomNE, RoomSE, RoomSW, RoomD, RoomEnd, Canopy, TowerBase,
            TowerCore, MetroRoof, Plaza, Walk0, Walk1, Walk2, Walk3, Walk4, Walk5, Walk6, Block0, Block1, Block2, Block3
        };
    }
}
