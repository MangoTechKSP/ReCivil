using UnityEngine;

namespace ReCivil {
    // Narita International Airport. Three passenger terminals, T1 and T2 galleries,
    // T3 satellite bridge, elevated forecourts and the 1993 control tower.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalRJAA : Form {
        public const double Lat=35.7701000,Lon=140.3870000;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalRJAA(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var nrt=new TerminalRJAA(target,origin,radians,detail);
            nrt.First();
            nrt.Second();
            nrt.Third();
            nrt.Kerbs();
            nrt.Tower();
            nrt.Infill();
        }
        public static bool Covers(float east,float north){
            if(east< -520||east>720||north< -1360||north>1370)return false;
            if((east+102.46f)*(east+102.46f)+(north+17.76f)*(north+17.76f)<81)return true;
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
        void Infill(){
            // Join the geometric gap only. The airport survey continues to own
            // all articulated paths and the terminal grade remains unchanged.
            void Join(Vector3 a,Vector3 b){
                var ax=(b-a).normalized;
                Slab(a-ax*.56f,b+ax*.27f,3.48f,4.13f,7.68f,Smoke,Wall);
                Slab(a-ax*.59f,b+ax*.34f,3.71f,7.68f,8.01f,Seam,Metal);
                if(!near)return;
                Rod(At(b,-1.34f),At(b,4.34f),.315f,Charcoal,7);
            }
            Join(P(-28.63f,-1268.14f),P(-27.81f,-1269.84f)); // w1423515956
            Join(P(-30.53f,-1258.07f),P(-29.14f,-1257.36f)); // w1423515957
            Join(P(-358.57f,-733.52f),P(-357.58f,-735.18f)); // w1423515958
            Join(P(-366.53f,-735.21f),P(-367.31f,-735.66f)); // w1423515959
            Join(P(-161.67f,-959.06f),P(-163.17f,-956.44f)); // w1423515960
            Join(P(-154.82f,-956.48f),P(-153.18f,-955.48f)); // w1423515961
            Join(P(-206.83f,-861.95f),P(-204.75f,-860.73f)); // w1423515962
            Join(P(-208.67f,-858.84f),P(-205.69f,-857.08f)); // w1423515963
            Join(P(44.65f,-806.02f),P(44.70f,-807.59f)); // w1423515964
            Join(P(49.65f,-805.86f),P(49.70f,-807.65f)); // w1423515965
            Join(P(79.36f,-865.21f),P(78.83f,-866.23f)); // w1423515966
            Join(P(85.72f,-858.45f),P(86.35f,-860.39f)); // w1423515967
            Join(P(113.10f,-893.34f),P(113.04f,-895.74f)); // w1423515968
            Join(P(114.87f,-887.43f),P(117.30f,-887.43f)); // w1423515969
            Join(P(142.90f,-892.70f),P(144.73f,-894.78f)); // w1423515970
            Join(P(141.29f,-885.54f),P(142.88f,-885.58f)); // w1423515971
            Join(P(161.56f,-848.59f),P(163.21f,-847.82f)); // w1423515972
            Join(P(166.61f,-855.48f),P(168.29f,-856.21f)); // w1423515973
            Join(P(198.20f,-786.01f),P(200.16f,-786.86f)); // w1423515974
            Join(P(192.25f,-779.92f),P(192.79f,-779.63f)); // w1423515975
            Join(P(268.95f,-645.69f),P(270.34f,-645.11f)); // w1423515976
            Join(P(268.42f,-636.59f),P(268.96f,-634.87f)); // w1423515977
            Join(P(305.00f,-530.45f),P(306.21f,-529.02f)); // w1423515978
            Join(P(307.90f,-536.89f),P(308.60f,-537.48f)); // w1423515979
            Join(P(331.17f,-466.28f),P(332.59f,-466.95f)); // w1423515980
            Join(P(337.36f,-473.59f),P(338.77f,-474.26f)); // w1423515981
            Join(P(455.80f,-190.33f),P(456.48f,-188.81f)); // w1423515983
            Join(P(449.24f,-33.99f),P(451.58f,-34.48f)); // w1423515986
            Join(P(421.80f,27.22f),P(422.56f,27.69f)); // w1423515989
            Join(P(419.48f,31.00f),P(420.31f,31.51f)); // w1423515990
            Join(P(386.11f,88.64f),P(388.97f,90.13f)); // w1423515991
            Join(P(384.44f,91.82f),P(384.78f,91.99f)); // w1423515992
            Join(P(307.16f,222.34f),P(308.13f,222.87f)); // w1423516400
            Join(P(265.18f,294.66f),P(266.02f,295.16f)); // w1423516403
            Join(P(-206.04f,-1010.23f),P(-206.58f,-1010.57f)); // w1424073063
            Join(P(-198.27f,-1007.32f),P(-196.84f,-1009.72f)); // w1424073064
            Join(P(-236.20f,-943.71f),P(-235.38f,-945.08f)); // w1434835683
            Join(P(-311.31f,-814.24f),P(-310.66f,-815.37f)); // w1434835685
            Join(P(-282.22f,-879.84f),P(-282.70f,-880.12f)); // w1434835686
            Join(P(-274.56f,-878.51f),P(-272.80f,-881.65f)); // w1434835687
            Join(P(-296.25f,-324.87f),P(-296.00f,-324.52f)); // w203428837
        }
        // The 1978 circular satellites and the later south complex have
        // different roof geometries. Retain the mapped apron-level fingers
        // below the continuous departure halls.
        void First(){
            Body(One,11.9f,Slate,Ocean);
            Body(SkyCenter,9.82f,Alloy,Deep);
            Upper(SkyCenter,9.77f,23.44f,Ocean,Deck,4);
            Body(MidCourt,6.35f,Seam,Slate,false,2.78f);
            if(near){
                Services(157.44f,-497.49f,9.4f,21.8f,23.44f,1.89f,.33f);
                Services(149.14f,-486.69f,4.16f,11.16f,23.44f,1.74f,.33f);
            }
            // Nested bus islands follow two different curved kerb alignments.
            foreach(var roof in new[]{BusA,BusB,BusC,BusD}){
                Soffit(roof,4.86f,Seam);
                Ribbon(roof,4.86f,5.17f,Alloy,Metal,Sky);
                float advance=0;
                for(int i=0;i<roof.Count;i++){
                    var a=roof.At(i);var b=roof.At(roof.Next(i));
                    float length=(b-a).magnitude;
                    var axis=(b-a).normalized;
                    if(near)Rod(At(a,5.14f),At(b,5.14f),.117f,Light,4);
                    while(advance<length){
                        var p=a+axis*advance-Left(axis)*.28f;
                        Rod(At(p,-1.6f),At(p,4.94f),.17f,Seam,near?6:4);
                        if(near)Rod(At(p,3.74f),At(p-Left(axis)*1.84f,4.89f),.109f,Light,4);
                        advance+=near?13.26f:25.11f;
                    }
                    advance-=length;
                }
            }
            Upper(NorthWing,11.81f,25.15f,Deep,Shell,3);
            Upper(SouthWing,11.83f,15.71f,Deep,Light,1);
            Upper(CentreRoof,15.63f,25.24f,Ocean,Porcelain,2);
            Upper(FifthWest,11.81f,16.31f,Smoke,Shell,1);
            Upper(FifthEast,11.81f,16.31f,Smoke,Shell,1);
            // The south finger terminates in two tall half-roofs separated
            // by a narrow north-south glazed spine.
            Vault(P(-44.57f,-1229.18f),P(-44.57f,-1143.13f),9.12f,15.86f,2.41f,Sky,12);
            Slab(P(-116.36f,-1097.28f),P(-274.06f,-830.52f),26.88f,11.82f,14.64f,Shell,Rib);
            Slab(P(-253.7f,-795.7f),P(-347.7f,-636.8f),22.15f,11.79f,14.42f,Light,Metal);
            if(near){
                for(int i=0;i<13;i++){
                    var p=Vector3.Lerp(P(-117.8f,-1094),P(-267.94f,-836),i/12f);
                    Box(26.43f,.12f,14.57f,14.78f,Seam,Metal,p.x,p.z,.534f);
                }
                for(int i=0;i<4;i++){
                    float z=-639.86f-i*30.16f;
                    Services(-316.4f+17.21f*i,z,9.35f,13.8f,11.9f,2.25f,.534f);
                }
                for(int i=0;i<15;i++)
                    Edge(P(-206.5f+i*17.8f,-782.02f),P(-206.5f+i*17.8f,-706.15f),25.278f,.099f,Seam);
            }
            RoundGate(-262.99f,-352.39f,32.86f,1.183f,.533f,true);
            RoundGate(-402.51f,-613.08f,32.7f,1,0,false);
            // The steel front is recessed behind a projecting trussed eave.
            void Entrance(Vector3 a,Vector3 b,float h,int panels){
                var outDir=Left((b-a).normalized);
                var p=a+outDir*4.93f;var q=b+outDir*4.93f;
                Roof(At(a-outDir*.57f,h),At(b-outDir*.57f,h),At(q,h-.29f),At(p,h-.29f),Shell,Metal,true);
                Truss(p,q,h-2.03f,h-.33f,panels,Light,.134f);
                for(int i=0;i<=panels;i++){
                    var u=Vector3.Lerp(a,b,i/(float)panels);
                    Rod(At(u-outDir*.27f,h-2.04f),At(u+outDir*4.92f,h-.32f),.157f,Light,5);
                    if(i%2!=0)continue;
                    Rod(At(u+outDir*.4f,-2.1f),At(u+outDir*.4f,h-1.84f),.39f,Charcoal,near?7:4);
                }
            }
            Entrance(P(-145.29f,-520.92f),P(-207.51f,-630.32f),25.07f,22);
            Entrance(P(-176.51f,-684.49f),P(18.59f,-681.17f),25.18f,30);
            // In the northeast-facing corner a projecting entry wall links
            // the two oblique wings above the interchange galleries.
            var pos=origin;float angle=yaw;
            origin=pos+Rotate(P(-196.68f,-656.48f),angle);yaw=angle-.521f;
            Box(61.9f,17.51f,11.8f,23.91f,Smoke,Wall);
            Box(54.21f,15.23f,23.9f,28.42f,Light,Metal,0,.91f);
            Box(54.71f,15.66f,28.42f,28.83f,Seam,Metal,0,.91f);
            if(near){
                for(int i=0;i<15;i++)Box(.12f,.21f,11.95f,23.93f,Light,Metal,-30.7f+4.38f*i,8.76f);
                Sign(P(0,8.56f),-E,25.55f,2.09f,"NARITA 1",Deep);
            }
            yaw=angle;origin=pos;
        }
        void RoundGate(float x,float z,float r,float ratio,float angle,bool first){
            var pos=origin;float original=yaw;
            origin=pos+Rotate(P(x,z),original);yaw+=angle;
            int n=near?72:32;
            void Band(float low,float h,float a,float b,int c,int s=Metal,bool cap=false){
                Loft(Ring(n,a,low,0,ratio),Ring(n,b,h,0,ratio),c,s,cap,low);
            }
            Band(8.4f,12.48f,r-.09f,r+.36f,Deep,Window);
            Band(12.48f,13.08f,r+.38f,r+.51f,Light);
            Band(13.08f,13.48f,r+.51f,r-.74f,Porcelain);
            Band(13.48f,14.09f,r-.74f,r-4.73f,Shell);
            Band(14.09f,14.18f,r-4.73f,r-5.16f,Slate);
            Band(14.18f,14.82f,r-5.16f,r*.52f,Shell);
            Band(14.82f,14.98f,r*.52f,r*.47f,Light);
            Band(14.98f,15.1f,r*.47f,r*.44f,Seam,Metal,true);
            if(first){
                Drum(near?36:16,6.69f,6.38f,15.06f,15.77f,Charcoal,Metal,0,0,2.26f);
                Drum(near?36:16,6.54f,5.86f,15.77f,16.74f,Shell,Metal,0,0,2.19f);
            }else{
                Drum(near?32:12,6.56f,6.84f,15.02f,16.38f,Alloy,Metal);
                Drum(near?32:12,5.93f,5.76f,16.38f,16.75f,Sky,Wall);
            }
            if(near){
                for(int i=0;i<n;i++){
                    float t=2*Mathf.PI*i/n;
                    var q=Polar(r+.45f,12.96f,t);q.z*=ratio;
                    var u=Polar(r-.06f,8.54f,t);u.z*=ratio;
                    Rod(q,u,.119f,Alloy,5);
                    if(i%3!=0)continue;
                    var v=Polar(r-4.7f,14.08f,t);v.z*=ratio;
                    var a=Polar(r*.52f,14.84f,t);a.z*=ratio;
                    Rod(q,v,.079f,Seam,4);Rod(v,a,.081f,Light,4);
                }
            }
            origin=pos;yaw=original;
        }
        // Terminal 2 comprises a recessed landside hall, the outer gate
        // fingers, an open-span transfer building and a long mono-pitch wing.
        void Second(){
            Body(Two,10.04f,Deck,Smoke);
            Upper(TwoCore,9.96f,15.82f,Ocean,Slate,1);
            Body(TwoRemote,11.2f,Warm,Smoke,false);
            Body(TwoBridge,11.49f,Light,Blue,false,5.37f);
            Body(Annex,12.36f,Seam,Ocean);
            float angle=yaw;
            yaw=angle+.532f;
            // The main white lid projects beyond a dark trussed front.
            Box(113.54f,313.72f,15.71f,23.98f,Deep,Wall,274.45f,272.54f);
            Box(117.72f,315.83f,23.98f,24.91f,Shell,Metal,273.75f,272.54f);
            Box(16.54f,313.7f,23.35f,24.14f,Graphite,Metal,210.93f,272.5f);
            Box(17.03f,314.2f,24.14f,24.86f,Shell,Metal,210.88f,272.5f);
            Truss(P(202.82f,116),P(202.82f,429),20.26f,23.42f,41,Alloy,.187f);
            for(int i=0;i<=20;i++){
                float z=116.31f+15.61f*i;
                Rod(V(217.33f,20.35f,z),V(202.66f,20.35f,z),.217f,Seam,5);
                Rod(V(217.36f,24.04f,z),V(202.66f,20.35f,z),.181f,Light,4);
                Rod(V(216.95f,-1.68f,z),V(216.95f,23.52f,z),.386f,Charcoal,near?8:4);
                if(near){
                    Edge(P(221.8f,z),P(330.53f,z),24.947f,.122f,Seam);
                    Rod(V(202.66f,20.31f,z),V(217.17f,23.73f,z+6.9f),.128f,Alloy,4);
                }
            }
            // Five tall asymmetric roof returns cast the distinctive wedges
            // seen along the road-facing edge of the departure building.
            foreach(float z in new[]{135.2f,197.1f,258.8f,298.9f,375.4f}){
                var p=V(226.3f,24.8f,z-15.48f);var q=V(226.3f,31.73f,z-15.48f);
                var r=V(226.3f,24.8f,z+15.48f);var u=E*6.09f;
                m.Tri(World(p),World(r),World(q),Shell,Metal);
                m.Tri(World(p+u),World(q+u),World(r+u),Light,Metal);
                Roof(q,q+u,r+u,r,Porcelain,Metal);
                Quad(p+u,p,q,q+u,Seam,Rib);
                if(near){
                    var slot=V(226.25f,25.14f,z-13.04f);
                    for(int k=0;k<9;k++)Rod(slot+N*k*1.63f,slot+N*k*1.63f+U*1.02f,.284f,Charcoal,4);
                }
            }
            Box(.52f,35.47f,20.27f,23.42f,Onyx,Metal,202.46f,272.5f);
            if(near)Sign(P(202.14f,272.5f),-N,20.85f,1.87f,"NARITA 2",Shell);
            for(int j=0;j<2;j++){
                float z=221.54f+j*108.3f;
                Vault(P(322.19f,z-28),P(322.19f,z+28),21.58f,24.72f,3.89f,Sky,12);
                if(near){
                    for(int k=0;k<6;k++)Services(345.56f,z-23.44f+k*9.5f,10.37f,7.34f,15.81f,k%2==0?1.65f:2.05f);
                }
            }
            // The gate corridor and satellite retain their open undercroft.
            Box(171.48f,14.97f,11.42f,13.16f,Seam,Rib,540.96f,267.65f);
            Vault(P(458.66f,267.58f),P(622,267.58f),7.57f,13.09f,1.12f,Sky,20);
            if(near){
                for(int j=0;j<8;j++)Services(469.21f+j*20.61f,280.14f,10.9f,5.21f,11.49f,1.85f);
                Rails(P(443.19f,246.39f),P(640.83f,246.39f),11.47f);
            }
            Vector3 a=V(713.69f,15.19f,12.74f),b=V(748.07f,11.54f,12.74f);
            var d=V(2.63f,0,504.64f);
            var u0=V(a.x,11.11f,a.z);var u1=V(b.x,11.11f,b.z);
            Roof(a,b,b+d,a+d,OldWhite,Rib,true);
            Quad(u0,u0+d,a+d,a,Alloy,Rib);
            Quad(u1+d,u1,b,b+d,Light,Metal);
            Quad(u0,u1,b,a,Light,Metal);
            Quad(u1+d,u0+d,a+d,b+d,Light,Metal);
            for(int j=0;j<11;j++){
                var q=Vector3.Lerp(a,b,.54f)+d*((j+.49f)/11f)+U*.26f;
                var width=V(2.07f,-.219f,0);
                Roof(q-width-N*13.27f,q+width-N*13.27f,q+width+N*13.27f,q-width+N*13.27f,Sky,Wall);
                for(int k=-1;k<=1;k+=2){
                    var edge=q+width*k;
                    var nearEnd=edge-N*13.27f;var farEnd=edge+N*13.27f;
                    if(k>0)Quad(farEnd-U*.34f,nearEnd-U*.34f,nearEnd,farEnd,Alloy,Metal);
                    else Quad(nearEnd-U*.34f,farEnd-U*.34f,farEnd,nearEnd,Alloy,Metal);
                }
                if(!near)continue;
                for(int k=-3;k<=3;k++){
                    var hinge=q+N*(3.79f*k);
                    Rod(hinge-width,hinge+width,.099f,Charcoal,4);
                }
                var x=d*(j/11f);Rod(a+x,b+x,.109f,Seam,4);
            }
            Box(45.54f,57.35f,11.11f,13.52f,Taupe,Metal,687.09f,268.29f);
            if(near)for(int j=0;j<3;j++)Services(676.85f+j*10.12f,269.74f,4.19f,21.77f,13.49f,1.03f);
            yaw=angle;
        }
        void Third(){
            Body(Three,12.79f,OldWhite,Slate);
            Body(ThirdRemote,10.33f,Alloy,Deep);
            float angle=yaw;
            yaw=angle+.532f;
            // Main hall and later southern extension step down independently.
            // A recessed rooftop plant well separates the two long roofs.
            Box(124.1f,148.6f,12.7f,18.98f,Shell,Rib,305.42f,946.04f);
            Box(125.7f,149.48f,18.98f,19.28f,Seam,Metal,305.57f,946.07f);
            Box(38.47f,138.14f,19.19f,20.53f,Shell,Metal,262.72f,945.67f);
            Box(46.15f,141.21f,19.21f,22.34f,Porcelain,Rib,345.41f,945.84f);
            Box(15.71f,91.32f,19.22f,21.22f,Light,Metal,311.59f,923.63f);
            Box(97.93f,94.08f,12.68f,16.22f,Light,Rib,313.11f,821.71f);
            Box(98.75f,94.88f,16.22f,16.69f,OldWhite,Metal,313.11f,821.71f);
            Box(14.45f,108.54f,12.72f,15.23f,Light,Metal,268.48f,794.61f);
            Box(29.01f,60.23f,12.67f,15.28f,Deck,Metal,280.39f,822.33f);
            Box(1.33f,142.61f,17.58f,19.23f,Graphite,Metal,242.76f,946.45f);
            if(near){
                Sign(P(241.99f,944.76f),-N,17.82f,1.23f,"NARITA 3",Shell);
                for(int i=0;i<13;i++){
                    float z=883.65f+i*6.43f;
                    for(int k=0;k<3;k++)Box(1.61f,1.8f,21.17f,21.61f,Slate,Metal,306.59f+k*5,z);
                }
                for(int j=0;j<6;j++){
                    Services(294.56f,881.63f+23.07f*j,13.51f,13.28f,19.28f,1.56f);
                    Services(316.16f,782.96f+15.1f*j,12.76f,9.41f,16.69f,1.61f);
                }
                for(int j=0;j<4;j++)Box(16.07f,6.74f,22.28f,22.82f,Alloy,Metal,343.46f,885.15f+30.5f*j);
            }
            yaw=angle;
            // The pedestrian bridge is an enclosed steel span over a service
            // road. No ground-level wall closes the open vehicle passage.
            Soffit(ThirdBridge,10.51f,Charcoal);
            ClipView(ThirdBridge,10.51f,11.32f,Deep,Metal);
            ClipView(ThirdBridge,11.32f,15.84f,Alloy,Rib);
            Ribbon(ThirdBridge,15.84f,16.55f,Charcoal,Metal,Light);
            yaw=angle-.75f;
            Box(19.71f,3.82f,9.91f,11.65f,Charcoal,Metal,-860.37f,756.96f);
            for(int s=-1;s<=1;s+=2){
                float x=s<0?-864.64f:-854.63f;
                Truss(P(x,674.1f),P(x,740.5f),10.75f,15.98f,10,Onyx,.242f);
                Rod(V(x,10.57f,661.43f),V(x,-2.38f,661.43f),.93f,Slate,near?8:5);
                Rod(V(x,10.59f,751.24f),V(x,-2.38f,751.24f),.93f,Slate,near?8:5);
            }
            Box(14.42f,194.4f,10.21f,12.66f,Seam,Rib,-862.23f,860.52f);
            Box(15.01f,195.26f,12.66f,12.99f,Light,Metal,-862.23f,860.52f);
            if(near)for(int i=0;i<3;i++){
                Box(2.86f,8.4f,16.49f,16.74f,Deck,Metal,-859.61f,684.11f+20.31f*i);
            }
            yaw=angle;
        }
        // Offset centreline sections share their edges and vary in height.
        // Crown strips, crash parapets and undersides stay continuous through
        // the approach curves. Ramps fall to the surrounding roadway datum.
        void Highway(Vector3[] path,float w,float low,float high,int colour=Road,bool walk=false){
            int count=path.Length;float distance=0;
            for(int i=1;i<count;i++)distance+=(path[i]-path[i-1]).magnitude;
            float offset=0;
            for(int i=1;i<count;i++){
                var run=path[i]-path[i-1];
                float y0=Mathf.Lerp(low,high,offset/distance);offset+=run.magnitude;
                float y1=Mathf.Lerp(low,high,offset/distance);
                var a=At(path[i-1],y0);var b=At(path[i],y1);
                var n=HighwayEdge(path,i-1);var q=HighwayEdge(path,i);
                float r=w*.5f;
                void Strip(float x,float end,float h,int c,int style){
                    Roof(At(a+n*x,h),At(b+q*x,h),At(b+q*end,h),At(a+n*end,h),c,style);
                }
                Strip(-r,r,0,colour,walk?Metal:Stone);
                Quad(a-n*r-U*.81f,b-q*r-U*.81f,b+q*r-U*.81f,a+n*r-U*.81f,Concrete,Stone);
                for(int s=-1;s<=1;s+=2){
                    var p=a+n*(r*s);var t=b+q*(r*s);
                    if(s>0)Quad(p-U*.81f,t-U*.81f,t+U*.92f,p+U*.92f,Light,Stone);
                    else Quad(t-U*.81f,p-U*.81f,p+U*.92f,t+U*.92f,Light,Stone);
                    Strip(s*(r-.31f),s*r,.92f,Light,Stone);
                    if(!near)continue;
                    var l=p-n*(s*.31f);var m=t-q*(s*.31f);
                    if(s>0)Quad(m,l,l+U*.92f,m+U*.92f,Warm,Stone);
                    else Quad(l,m,m+U*.92f,l+U*.92f,Warm,Stone);
                    Strip(s*(r-.71f),s*(r-.57f),.033f,walk?Shell:Studio,Paint);
                    Rod(p+U*.93f,t+U*.93f,.098f,Seam,5);
                }
                if(near&&!walk){
                    int d=Mathf.Max(1,Mathf.RoundToInt(run.magnitude/9.6f));
                    for(int k=0;k<d;k++){
                        var x=Vector3.Lerp(a,b,(k+.1f)/d);var y=Vector3.Lerp(a,b,(k+.52f)/d);
                        Edge(x,y,.043f,.162f,Porcelain,Paint);
                    }
                }
                int cols=Mathf.Max(1,Mathf.RoundToInt(run.magnitude/(near?20.2f:27.1f)));
                if(run.magnitude<13.25f && i%2==0)continue;
                for(int k=0;k<cols;k++){
                    var centre=Vector3.Lerp(a,b,(k+.5f)/cols);
                    if(centre.y<1.1f)continue;
                    var v=Left(run.normalized);
                    Rod(V(centre.x,-2.7f,centre.z),centre-U*.65f,walk?.45f:.87f,Light,near?12:6);
                    if(!near)continue;
                    Rod(centre-v*(r-.42f)-U*1.04f,centre+v*(r-.42f)-U*1.04f,.49f,Seam,5);
                    for(int s=-1;s<=1;s+=2)
                        Rod(centre-U*2.65f,centre+v*(s*r*.64f)-U*1.06f,.318f,Light,5);
                }
            }
        }
        void Passage(Vector3[] path,float h,float w){
            Highway(path,w,h,h,Slate,true);
            for(int i=1;i<path.Length;i++){
                var a=path[i-1];var b=path[i];var side=Left((b-a).normalized);
                int n=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/6.14f));
                Vault(a,b,w+.51f,h+3.23f,1.26f,Shell,n);
                for(int s=-1;s<=1;s+=2){
                    var p=a+side*(s*w*.49f);var q=b+side*(s*w*.49f);
                    if(s==1)Skin(p,q,h+.87f,h+3.24f,Blue,Wall);
                    else Skin(q,p,h+.87f,h+3.24f,Blue,Wall);
                    if(near)for(int j=0;j<=n;j++){
                        var t=Vector3.Lerp(p,q,j/(float)n);
                        Rod(At(t,h+.87f),At(t,h+3.26f),.126f,Light,5);
                    }
                }
            }
        }
        static Vector3 HighwayEdge(Vector3[] path,int i){
            if(i==0)return Left((path[1]-path[0]).normalized);
            if(i==path.Length-1)return Left((path[i]-path[i-1]).normalized);
            var a=Left((path[i]-path[i-1]).normalized);var b=Left((path[i+1]-path[i]).normalized);
            var v=(a+b).normalized;
            return v/Mathf.Max(Vector3.Dot(v,a),.78f);
        }
        static void Carriageways(System.Action<Vector3[],float,float,float,int> lane){
            lane(ApproachA,13.04f,.16f,12.22f,Road);
            lane(OneCurve,13.04f,12.22f,12.22f,Road);
            lane(OneDrop,13.04f,12.22f,12.22f,Road);
            lane(OneOuter,8.14f,12.16f,12.16f,Pitch);
            lane(ExitA,13.04f,12.22f,.16f,Road);
            lane(ApproachB,9.68f,.16f,9.56f,Road);
            lane(TwoThrough,9.68f,9.56f,9.56f,Road);
            lane(TwoDrop,10.93f,9.62f,9.62f,Road);
            lane(TwoLoop,10.93f,9.62f,.16f,Road);
            lane(ExitB,9.68f,9.56f,.16f,Road);
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            Carriageways((path,w,low,high,paint)=>{
                float length=0,run=0;
                for(int i=1;i<path.Length;i++)length+=(path[i]-path[i-1]).magnitude;
                for(int i=1;i<path.Length;i++){
                    var a=At(path[i-1],Mathf.Lerp(low,high,run/length));
                    run+=(path[i]-path[i-1]).magnitude;
                    var b=At(path[i],Mathf.Lerp(low,high,run/length));
                    var u=HighwayEdge(path,i-1)*(w*.5f);var v=HighwayEdge(path,i)*(w*.5f);
                    deck.Quad(a-u,b-v,b+v,a+u);
                }
            });
            return deck.Graded(origin,RoadFloor.Levels.Second|RoadFloor.Levels.Third);
        }
        void Kerbs(){
            Carriageways((path,w,low,high,paint)=>Highway(path,w,low,high,paint));
            Passage(OneLinkA,5.38f,5.94f);Passage(OneLinkB,5.42f,6.29f);
            Passage(TwoLinkA,4.42f,5.74f);Passage(TwoLinkB,4.42f,5.74f);
            // Steel arch over the central T1 transfer court, visible below
            // the elevated departure lanes. The web is open at both ends.
            var start=P(-135.64f,-621.23f);var end=P(-110.61f,-606.72f);
            var across=Left((end-start).normalized);
            float arcWidth=44.2f;
            Vault(start,end,arcWidth,8.96f,6.14f,Shell,6);
            for(int j=0;j<=3;j++){
                var p=Vector3.Lerp(start,end,j/3f);
                for(int s=-1;s<=1;s+=2){
                    var a=p+across*(s*(arcWidth*.5f-4.13f));
                    Rod(At(a,-1.15f),At(p+across*(s*arcWidth*.5f),9.04f),.276f,Light,6);
                    Rod(At(a,.42f),At(p+across*(s*13.7f),12.51f),.239f,Light,6);
                }
            }
            void Shelter(Vector3 a,Vector3 b,float y){
                var ax=(b-a).normalized;var side=Left(ax);
                int n=Mathf.Max(2,Mathf.RoundToInt((b-a).magnitude/10.5f));
                Vault(a,b,5.74f,y+3.84f,.49f,Sky,n);
                for(int i=0;i<=n;i++){
                    var p=Vector3.Lerp(a,b,i/(float)n);
                    Rod(At(p,y-.05f),At(p,y+4.31f),.165f,Shell,near?7:4);
                    if(near)for(int s=-1;s<=1;s+=2)
                        Rod(At(p,y+2.74f),At(p+side*(s*2.82f),y+3.86f),.112f,Light,5);
                }
            }
            Shelter(P(-133.31f,-673.93f),P(32.61f,-673.17f),12.22f);
            Shelter(P(-188.5f,-609.18f),P(-152.24f,-540.17f),12.22f);
            float angle=yaw;yaw=angle+.532f;
            for(int i=0;i<4;i++)Shelter(P(211.86f,122+i*77.22f),P(211.86f,190+i*77.22f),9.56f);
            yaw=angle;
            // Red and blue walking lanes sit inside a louvered covered path.
            for(int i=1;i<Trail.Length;i++){
                var a=Trail[i-1];var b=Trail[i];
                var ax=(b-a).normalized;var n=Left(ax);
                float length=(b-a).magnitude;
                var h=4.31f;
                Slab(a-ax*.29f,b+ax*.29f,5.78f,h-.31f,h,Light,Metal);
                Slab(a-ax*.21f,b+ax*.21f,5.61f,-.76f,.095f,Slate,Stone);
                int count=Mathf.Max(1,Mathf.CeilToInt(length/7.46f));
                for(int s=-1;s<=1;s+=2){
                    var left=n*(s*2.59f);
                    Edge(a+n*(s*1.51f),b+n*(s*1.51f),.136f,1.72f,s<0?Russet:Azure,Paint);
                    Slab(a+left,b+left,.17f,.02f,.83f,Alloy,Metal);
                    for(int j=0;j<count;j++){
                        var p=Vector3.Lerp(a,b,(j+.5f)/count)+left;
                        Rod(At(p,-.71f),At(p,h-.24f),.142f,Seam,5);
                    }
                    if(near){
                        Rod(At(a+left,2.03f),At(b+left,2.03f),.094f,Seam,5);
                        for(int j=1;j<count*3;j++){
                            var p=Vector3.Lerp(a,b,j/(count*3f))+left;
                            Rod(At(p,2.01f),At(p,h-.27f),.124f,Shell,4);
                        }
                    }
                }
            }
        }
        // 1993 JCAB tower. The earlier tower and the newer ramp control
        // building are separate facilities. The antenna crown tops at 87.3 m.
        void Tower(){
            Body(TowerBase,8.96f,Alloy,Blue);
            Slab(P(-114.16f,-28.28f),P(-106,-20.31f),5.37f,-1.67f,5.63f,Charcoal,Metal);
            var pos=origin;float angle=yaw;
            origin=pos+Rotate(P(-102.46f,-17.76f),angle);yaw=angle+.524f;
            const int ash=0x676c75,deep=0x283c50;
            Vector3[] Profile(float h,float r){
                float c=.43f*r;
                return new[]{V(-c,h,r),V(c,h,r),V(r,h,c),V(r,h,-c),
                    V(c,h,-r),V(-c,h,-r),V(-r,h,-c),V(-r,h,c)};
            }
            Loft(Profile(-3.87f,8.31f),Profile(69.81f,8.31f),ash,Stone);
            for(int s=-1;s<=1;s+=2){
                Box(4.27f,.31f,.01f,69.78f,deep,Wall,0,8.31f*s);
                if(!near)continue;
                for(int j=0;j<12;j++){
                    float h=4.1f+5.39f*j;
                    for(int k=-1;k<=1;k++)
                        Box(.16f,1.31f,h,h+1.37f,Onyx,Window,8.305f*s,k*1.98f);
                    Box(4.37f,.24f,h,h+.15f,Alloy,Metal,0,8.44f*s);
                }
                for(int j=-1;j<=1;j+=2)Rod(V(j*2.16f,0,s*8.41f),V(j*2.16f,69.73f,s*8.41f),.159f,Slate,6);
            }
            int sides=near?48:20;
            Drum(sides,8.97f,9.66f,69.45f,70.62f,Light,Metal);
            Drum(sides,9.66f,9.66f,70.62f,71.49f,Seam,Metal);
            Drum(sides,7.16f,7.33f,71.49f,72.79f,Dark,Rib);
            Drum(sides,7.35f,8.08f,72.79f,73.24f,Seam,Metal);
            var a=Ring(12,7.86f,73.23f,.23f);var b=Ring(12,9.13f,78.63f,.23f);
            Loft(a,b,0x294357,Window,false);
            for(int j=0;j<12;j++){
                int k=(j+1)%12;
                Rod(a[j],b[j],.124f,Slate,4);
                if(near)Rod((a[j]+a[k])*.5f,(b[j]+b[k])*.5f,.064f,Steel,4);
            }
            Drum(sides,9.25f,9.14f,78.61f,79.34f,Light,Metal);
            Drum(sides,9.08f,6.03f,79.34f,80.24f,Seam,Metal);
            Drum(sides,4,3.91f,80.14f,81.32f,Charcoal,Rib);
            if(near){
                for(int i=0;i<24;i++){
                    var p=Polar(8.92f,79.31f,i*Mathf.PI/12);
                    var q=Polar(8.92f,79.31f,(i+1)*Mathf.PI/12);
                    Rod(p,p+U*.93f,.054f,Seam,4);Rod(p+U*.91f,q+U*.91f,.066f,Light,4);
                }
            }
            int rings=near?11:5;
            Vector3[] last=null;
            for(int j=0;j<rings;j++){
                float phi=-.769f+(.5f*Mathf.PI+.769f)*j/rings;
                var points=Ring(sides,3.61f*Mathf.Cos(phi),83.69f+3.61f*Mathf.Sin(phi));
                if(j>0)Loft(last,points,Shell,Paint,false);
                last=points;
            }
            for(int j=0;j<sides;j++)m.Tri(World(U*87.3f),World(last[j]),World(last[(j+1)%sides]),Shell,Paint);
            origin=pos;yaw=angle;
        }
        // w117802100. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan One=new Plan(361,new int[]{
            -43533, -61288, -43413, -60398, -43223, -59908, -42733, -59148, -43233, -58728, -43243, -58358, -43813,
            -57818, -43503, -57488, -42263, -58698, -41823, -58418, -41353, -58198, -40843, -58068, -40333, -58008,
            -39813, -58038, -39493, -56078, -38973, -56158, -39303, -58148, -38813, -58338, -38363, -58598, -37963,
            -58938, -37623, -59328, -37343, -59768, -37023, -60668, -37013, -59708, -34873, -59688, -34873, -58268,
            -33663, -58258, -33563, -58358, -33533, -58478, -33633, -58778, -34303, -58828, -34293, -59688, -33113,
            -59708, -31933, -57638, -31243, -57608, -30743, -56718, -29773, -56688, -24043, -46468, -24493, -45598,
            -23973, -44798, -24893, -43178, -24163, -41928, -25783, -39138, -27023, -38958, -27593, -38688, -27673,
            -38808, -27663, -39158, -28003, -39168, -28393, -39588, -28683, -39328, -27923, -38438, -28423, -37988,
            -28883, -37428, -29203, -36878, -29603, -36038, -30663, -36448, -30813, -36098, -29733, -35688, -29863,
            -34738, -29803, -34108, -29633, -33468, -29503, -33188, -30813, -32288, -30523, -31868, -29203, -32778,
            -28893, -32378, -28423, -31978, -27283, -31508, -28133, -28578, -27763, -28278, -26863, -31438, -25593,
            -31598, -25073, -31808, -24583, -32138, -23953, -30498, -23533, -30668, -24233, -32478, -23663, -33158,
            -22943, -34488, -21833, -34368, -21763, -34998, -22753, -35088, -22663, -35628, -22733, -36648, -22883,
            -37078, -23323, -37898, -23233, -38058, -22963, -37918, -22023, -39568, -21503, -39268, -21393, -38948,
            -21083, -39038, -20433, -38658, -20143, -39198, -19153, -38678, -18103, -40468, -19453, -41248, -20583,
            -39338, -21763, -40028, -19753, -43558, -18923, -43568, -14243, -51588, -20773, -63458, -17823, -68348, -8653,
            -68338, 2347, -68018, 3007, -69238, 17897, -69028, 18947, -66728, 19337, -66878, 20027, -65238, 19207, -65258,
            19457, -64568, 19737, -64668, 26737, -49238, 26267, -48998, 28077, -44928, 28527, -45128, 28967, -44168,
            31467, -45418, 31367, -45638, 33197, -46458, 33027, -46818, 33817, -47188, 33627, -47588, 32657, -47188,
            32417, -46588, 31207, -46038, 28857, -51128, 30607, -52518, 30327, -52898, 30987, -53458, 30697, -53798,
            29867, -53108, 29787, -52458, 28687, -51498, 28597, -51698, 27927, -51408, 23587, -61248, 24667, -63058,
            23757, -63608, 23017, -62428, 21817, -65128, 20947, -65158, 20697, -65748, 22927, -65278, 22657, -65848,
            26027, -65068, 26777, -63638, 27127, -63748, 26827, -64408, 26957, -64718, 26637, -64818, 26347, -65458,
            22477, -66358, 20857, -69878, 22127, -70458, 22477, -70338, 22627, -70678, 23227, -70948, 23087, -71358,
            22677, -71168, 22527, -71528, 22317, -71448, 22457, -71088, 20637, -70288, 17497, -77348, 18817, -77958,
            19127, -77808, 19297, -78128, 19917, -78378, 19437, -79488, 18797, -79188, 19027, -78538, 17337, -77758,
            14477, -84188, 15747, -84768, 16067, -84668, 16207, -84968, 16797, -85238, 16617, -85648, 14287, -84618,
            13107, -87148, 12847, -87178, 13757, -88248, 14137, -88268, 14127, -88648, 14497, -89088, 14167, -89378,
            12427, -87198, 11497, -87278, 11497, -88198, 11737, -88418, 11487, -88628, 11487, -89338, 11087, -89328,
            11097, -87288, 10597, -87268, 8937, -84578, 8547, -85478, 8687, -85808, 8377, -85908, 8087, -86598, 7697,
            -86398, 8637, -84088, 5577, -78848, 5427, -79078, 5187, -79098, 5227, -80578, 4267, -80608, 4247, -79048,
            -17593, -79528, -18013, -80248, -20373, -80248, -22243, -83558, -20403, -86668, -21653, -88868, -17183,
            -96488, -15543, -95548, -14983, -96468, -14953, -96578, -15043, -96748, -15293, -96818, -15413, -96758,
            -15773, -96168, -16983, -96838, -13543, -102708, -11873, -101748, -11313, -102668, -11283, -102778, -11373,
            -102958, -11623, -103018, -11743, -102968, -12103, -102378, -13333, -103058, -9623, -109378, -7663, -108258,
            -7103, -109178, -7073, -109278, -7163, -109458, -7413, -109518, -7533, -109468, -7893, -108878, -9423,
            -109728, -7483, -113038, -7033, -112238, -1953, -112208, -1343, -113228, 307, -112248, 577, -112728, -1063,
            -113698, 467, -116428, -243, -117698, 697, -118218, 4947, -117148, 5047, -117538, 5617, -117378, 5717,
            -117738, 3007, -118508, 2927, -118148, 617, -118768, -483, -118118, -2423, -121558, -443, -122678, -643,
            -123038, -1283, -122688, -1403, -122898, 297, -123868, 127, -124218, -1963, -123038, -1643, -122488, -2633,
            -121918, -3423, -123368, -3713, -123348, -3783, -124378, -2603, -126688, -2953, -126858, -4193, -124408,
            -4153, -123368, -4753, -123378, -4573, -125718, -6183, -127578, -6513, -127318, -5053, -125598, -5243,
            -123378, -5443, -123378, -6583, -121488, -8403, -122568, -8583, -122258, -6743, -121178, -9463, -116478,
            -9233, -116128, -10053, -114778, -12103, -115938, -12313, -115628, -10253, -114438, -11143, -112898, -11503,
            -113078, -14473, -108088, -16153, -109048, -16383, -108678, -14693, -107718, -19083, -100288, -20523, -101148,
            -20743, -100808, -19293, -99928, -22813, -93888, -24183, -94708, -24393, -94378, -23003, -93538, -26613,
            -87378, -28093, -88208, -28323, -87808, -26853, -87008, -29433, -82648, -26783, -81118, -27543, -79828,
            -29823, -81148, -30023, -80778, -31823, -81828, -32393, -80878, -32343, -80628, -32133, -80528, -32023,
            -80558, -31583, -81208, -27933, -79068, -32243, -71758, -34453, -73018, -34673, -72648, -36523, -73748,
            -37003, -72908, -38073, -73548, -38293, -73138, -36863, -72288, -36333, -73178, -32703, -71008, -36993,
            -63588, -37783, -63458, -38153, -63828, -38583, -64128, -39043, -64358, -39543, -64508, -40063, -64578,
            -40583, -64568, -41213, -64448, -41483, -65598, -42663, -65288, -42743, -65228, -42783, -65028, -42753,
            -64928, -42623, -64808, -41793, -64998, -41603, -64278, -42043, -64048, -42453, -63728, -42813, -63348,
            -43103, -62918, -43323, -62448, -43483, -61758, -44513, -61778, -44543, -61308
        },new int[]{
            358, 1, 2, 8, 4, 5, 5, 6, 7, 11, 9, 10, 13, 11, 12, 13, 14, 15, 19, 17, 18, 11, 19, 20, 337, 21, 22, 22, 23,
            24, 28, 26, 27, 26, 28, 29, 32, 33, 34, 34, 35, 36, 37, 38, 39, 39, 40, 41, 50, 43, 44, 45, 46, 47, 47, 48,
            49, 78, 52, 53, 58, 76, 54, 57, 55, 56, 64, 58, 59, 64, 60, 61, 61, 62, 63, 64, 65, 66, 70, 68, 69, 73, 71,
            72, 73, 74, 75, 50, 84, 42, 81, 79, 80, 84, 82, 83, 42, 84, 85, 86, 87, 88, 89, 90, 91, 97, 92, 93, 93, 94,
            95, 93, 96, 97, 37, 100, 101, 104, 105, 106, 107, 108, 109, 113, 111, 112, 117, 115, 116, 120, 118, 119, 126,
            121, 122, 122, 123, 124, 122, 125, 126, 134, 129, 130, 130, 131, 132, 130, 133, 134, 135, 136, 137, 141, 139,
            140, 141, 142, 143, 144, 145, 146, 150, 148, 149, 150, 151, 152, 156, 157, 158, 161, 159, 160, 164, 162, 163,
            167, 168, 169, 173, 170, 171, 171, 172, 173, 176, 177, 178, 178, 179, 180, 181, 182, 183, 184, 185, 186, 186,
            187, 188, 191, 192, 193, 193, 194, 195, 196, 197, 198, 199, 200, 201, 201, 202, 203, 205, 206, 207, 207, 208,
            209, 211, 212, 213, 214, 215, 216, 221, 219, 220, 219, 221, 222, 219, 223, 224, 230, 228, 229, 228, 230, 231,
            228, 232, 233, 239, 237, 238, 237, 239, 240, 237, 241, 242, 244, 245, 246, 247, 248, 249, 250, 251, 252, 259,
            254, 255, 255, 256, 257, 255, 258, 259, 265, 263, 264, 266, 267, 268, 271, 272, 273, 274, 275, 276, 274, 277,
            278, 283, 281, 282, 284, 285, 286, 286, 287, 288, 289, 290, 291, 295, 293, 294, 296, 297, 298, 301, 299, 300,
            305, 303, 304, 306, 307, 308, 313, 311, 312, 313, 314, 315, 316, 317, 318, 323, 320, 321, 321, 322, 323, 326,
            327, 328, 330, 331, 332, 337, 338, 339, 339, 340, 341, 352, 342, 343, 348, 346, 347, 350, 348, 349, 346, 350,
            351, 352, 353, 354, 358, 355, 356, 356, 357, 358, 0, 359, 360, 9, 2, 3, 8, 5, 7, 16, 11, 13, 13, 15, 16, 19,
            16, 17, 30, 26, 29, 102, 34, 36, 50, 45, 47, 47, 49, 50, 52, 78, 51, 55, 57, 54, 60, 64, 59, 61, 63, 64, 64,
            66, 67, 68, 70, 67, 76, 71, 73, 73, 75, 76, 79, 81, 78, 84, 81, 82, 97, 89, 91, 96, 93, 95, 36, 101, 102, 210,
            106, 205, 111, 113, 110, 115, 117, 114, 118, 120, 117, 125, 122, 124, 133, 130, 132, 139, 141, 138, 148, 150,
            147, 159, 161, 158, 162, 164, 161, 170, 173, 169, 176, 178, 180, 184, 186, 188, 195, 191, 193, 191, 195, 196,
            199, 201, 203, 207, 209, 210, 223, 219, 222, 232, 228, 231, 241, 237, 240, 244, 246, 247, 247, 249, 250, 258,
            255, 257, 270, 263, 265, 266, 268, 269, 277, 274, 276, 281, 283, 280, 286, 288, 289, 293, 295, 292, 299, 301,
            298, 303, 305, 302, 306, 308, 309, 311, 313, 310, 324, 320, 323, 330, 332, 333, 342, 339, 341, 352, 343, 344,
            348, 350, 346, 355, 358, 354, 359, 0, 358, 4, 8, 3, 358, 11, 20, 19, 11, 16, 26, 30, 25, 45, 50, 44, 58, 54,
            57, 76, 58, 64, 71, 67, 70, 64, 71, 76, 84, 50, 81, 92, 97, 91, 100, 37, 99, 138, 114, 137, 127, 117, 120,
            121, 126, 120, 129, 134, 128, 113, 143, 110, 147, 150, 152, 164, 158, 161, 156, 165, 155, 169, 173, 167, 181,
            176, 180, 189, 184, 188, 191, 196, 190, 204, 199, 203, 205, 207, 210, 219, 224, 218, 228, 233, 227, 237, 242,
            236, 244, 247, 250, 254, 259, 253, 270, 266, 269, 273, 274, 278, 279, 280, 283, 262, 286, 289, 244, 292, 295,
            234, 298, 301, 217, 305, 306, 216, 309, 310, 214, 313, 315, 320, 324, 319, 334, 330, 333, 352, 339, 342, 346,
            351, 345, 354, 358, 352, 1, 358, 0, 9, 3, 8, 21, 337, 20, 24, 25, 30, 43, 50, 42, 77, 54, 76, 71, 64, 67, 53,
            77, 78, 98, 89, 97, 120, 126, 127, 128, 134, 135, 144, 110, 143, 147, 152, 153, 158, 164, 156, 174, 167, 173,
            176, 181, 175, 184, 189, 183, 198, 190, 196, 199, 204, 198, 213, 103, 211, 217, 218, 224, 226, 227, 233, 235,
            236, 242, 261, 250, 252, 253, 259, 260, 266, 270, 265, 271, 273, 278, 279, 283, 284, 261, 289, 291, 244, 295,
            296, 226, 301, 302, 313, 214, 310, 318, 319, 324, 330, 334, 329, 344, 345, 351, 2, 9, 358, 11, 358, 9, 24, 30,
            31, 78, 50, 51, 54, 77, 53, 89, 98, 88, 117, 127, 114, 128, 135, 137, 146, 147, 153, 165, 156, 164, 167, 174,
            166, 189, 181, 183, 181, 190, 198, 174, 205, 166, 217, 224, 225, 226, 233, 234, 235, 242, 243, 261, 253, 260,
            263, 270, 262, 271, 278, 279, 286, 279, 284, 216, 306, 309, 325, 318, 324, 328, 329, 334, 344, 351, 352, 20,
            337, 358, 336, 24, 31, 50, 78, 81, 42, 85, 86, 99, 41, 98, 114, 127, 128, 146, 153, 154, 107, 155, 165, 181,
            198, 175, 190, 181, 189, 205, 174, 204, 305, 217, 225, 296, 235, 243, 253, 261, 252, 262, 270, 271, 286, 271,
            279, 305, 225, 302, 318, 325, 316, 335, 328, 334, 339, 352, 337, 24, 336, 22, 88, 42, 86, 39, 99, 37, 114,
            128, 137, 144, 146, 154, 204, 175, 198, 298, 234, 235, 250, 261, 244, 286, 262, 271, 244, 291, 292, 213, 316,
            325, 328, 335, 326, 358, 337, 352, 42, 88, 41, 114, 138, 113, 109, 154, 155, 175, 204, 174, 261, 291, 244,
            289, 261, 262, 235, 296, 298, 32, 335, 336, 22, 336, 337, 98, 41, 88, 141, 113, 138, 107, 165, 166, 296, 243,
            244, 316, 213, 315, 335, 102, 326, 336, 31, 32, 41, 99, 39, 143, 113, 141, 234, 301, 226, 326, 103, 325, 34,
            102, 32, 101, 36, 37, 110, 144, 109, 302, 225, 226, 335, 32, 102, 154, 109, 144, 306, 216, 217, 326, 102, 103,
            109, 155, 107, 310, 214, 216, 205, 107, 166, 315, 213, 214, 107, 205, 106, 103, 213, 325, 106, 210, 104, 104,
            211, 103, 211, 104, 210
        });
        // r12656065 with w457156609. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Two=new Plan(157,new int[]{
            -4770, 76625, -4090, 75485, -3810, 75635, -3770, 75565, -400, 77555, 80, 76765, -310, 76555, -590, 77005,
            -3600, 75275, -860, 70585, -260, 70915, -170, 70775, 1600, 71815, 1970, 71225, 1540, 70965, 1350, 71265, 0,
            70485, 4020, 63665, 5350, 64435, 5070, 64895, 5500, 65135, 5950, 64375, 4230, 63365, 4310, 63225, 3350, 62695,
            6930, 56745, 9560, 58275, 10010, 57525, 9590, 57275, 9310, 57755, 8120, 57005, 12230, 50035, 13450, 50745,
            13240, 51245, 13700, 51485, 14150, 50695, 12440, 49675, 12780, 49095, 20600, 50145, 25080, 42525, 26710,
            43505, 29170, 39075, 25950, 37065, 25110, 37165, 23500, 40075, 23160, 39545, 24570, 36975, 22010, 33435,
            24860, 28605, 26460, 29565, 26880, 28845, 26470, 28595, 26220, 29005, 25060, 28255, 26820, 25285, 28925,
            21390, 30225, 22130, 29985, 22590, 30400, 22810, 30795, 22090, 29090, 21050, 29205, 20830, 28320, 20355,
            31800, 14475, 34430, 15985, 34785, 15365, 34380, 15115, 34185, 15430, 32820, 14625, 36870, 7800, 38135, 8530,
            37885, 9010, 38380, 9305, 38780, 8540, 37040, 7515, 37145, 7320, 36940, 7205, 37300, 6605, 36615, 6225, 39320,
            1660, 41895, 3185, 42330, 2480, 41950, 2230, 41650, 2670, 40350, 1885, 41170, 505, 41550, -420, 41630, -1015,
            41635, -1515, 41555, -2200, 43265, -2115, 43290, -2625, 44470, -2850, 44515, -3255, 44935, -3345, 44865,
            -3680, 42785, -3220, 42745, -2515, 41380, -2575, 40375, -4780, 41050, -4420, 44685, -10635, 47475, -11110,
            47335, -11890, 48155, -12010, 48095, -12435, 46965, -12260, 46570, -11765, 45220, -11550, 46180, -13195,
            43860, -18260, 46085, -19260, 45735, -20095, 46510, -20430, 46390, -20730, 45330, -20290, 45045, -19705,
            43525, -18995, 43350, -19375, 40950, -18295, 42320, -15345, 36620, -5595, 38650, -945, 37590, 1195, 31590,
            10705, 24410, 6615, 17540, 18325, 16620, 17755, 14410, 21515, 13010, 20685, -3790, 49245, -2980, 49725, -3700,
            50945, -2280, 51785, -2640, 52395, 1950, 55095, 3540, 52385, 4630, 53025, 3600, 54775, 5920, 56145, 2360,
            62155, 2170, 62065, 1750, 62785, 2060, 62975, 450, 65795, -60, 65465, -590, 66395, -100, 66695, -1450, 68935,
            -1810, 68725, -3360, 71315, -2930, 71535, -4780, 74565, -5090, 74425, -5800, 75775, -5260, 81315, -4440,
            81785, 23070, 11725, 28040, 14665, 27135, 16300, 28910, 17265, 27360, 19855, 27030, 19675, 26480, 20605,
            26820, 20785, 24800, 24095, 22170, 22545, 21080, 24385, 17950, 22535, 19630, 19645, 18630, 19015
        },new int[]{
            1, 2, 3, 7, 5, 6, 9, 10, 11, 15, 13, 14, 18, 19, 20, 22, 23, 24, 29, 27, 28, 32, 33, 34, 44, 38, 39, 39, 40,
            41, 44, 42, 43, 45, 46, 47, 52, 50, 51, 62, 55, 60, 56, 57, 58, 60, 61, 62, 67, 65, 66, 70, 71, 72, 74, 75,
            76, 76, 77, 78, 83, 81, 82, 122, 86, 87, 122, 87, 88, 97, 90, 91, 91, 92, 93, 93, 94, 95, 91, 96, 97, 99, 100,
            101, 107, 102, 103, 103, 104, 105, 103, 106, 107, 120, 109, 110, 116, 111, 112, 112, 113, 114, 112, 115, 116,
            117, 118, 119, 99, 121, 122, 168, 169, 170, 158, 159, 160, 164, 162, 163, 165, 166, 167, 128, 126, 127, 37,
            130, 131, 131, 132, 133, 133, 134, 135, 137, 138, 139, 140, 141, 142, 144, 145, 146, 151, 149, 150, 152, 153,
            154, 0, 155, 156, 5, 7, 4, 13, 15, 12, 18, 20, 21, 27, 29, 26, 32, 34, 35, 44, 39, 41, 42, 44, 41, 50, 52, 49,
            56, 58, 59, 65, 67, 64, 70, 72, 73, 69, 76, 78, 81, 83, 80, 122, 89, 98, 96, 93, 95, 106, 103, 105, 115, 112,
            114, 110, 119, 120, 126, 168, 170, 162, 164, 161, 126, 128, 168, 130, 37, 129, 136, 133, 135, 140, 142, 143,
            144, 146, 147, 149, 151, 148, 155, 0, 154, 3, 4, 7, 11, 12, 15, 22, 18, 21, 30, 26, 29, 36, 32, 35, 38, 44,
            37, 48, 49, 52, 60, 56, 59, 68, 64, 67, 74, 70, 73, 84, 80, 83, 122, 85, 86, 93, 96, 91, 102, 107, 101, 111,
            116, 110, 101, 121, 99, 157, 126, 170, 62, 161, 164, 47, 168, 128, 133, 136, 131, 24, 140, 143, 8, 152, 1, 1,
            154, 0, 3, 7, 8, 11, 15, 16, 18, 22, 17, 26, 30, 25, 32, 36, 31, 37, 44, 45, 48, 52, 53, 56, 60, 55, 64, 68,
            63, 70, 74, 69, 80, 84, 79, 90, 97, 89, 101, 107, 108, 110, 116, 117, 126, 157, 125, 37, 131, 136, 152, 8,
            151, 154, 1, 152, 1, 3, 8, 9, 11, 16, 17, 22, 24, 137, 30, 31, 37, 45, 47, 54, 165, 53, 164, 55, 62, 124, 68,
            69, 76, 69, 74, 85, 79, 84, 89, 97, 98, 109, 120, 108, 119, 110, 117, 124, 125, 157, 129, 37, 128, 9, 151, 8,
            151, 9, 148, 143, 17, 24, 136, 31, 36, 167, 53, 165, 164, 54, 55, 124, 69, 78, 89, 122, 88, 108, 120, 101,
            124, 157, 158, 31, 136, 137, 16, 148, 9, 144, 17, 143, 136, 36, 37, 53, 167, 48, 123, 79, 122, 85, 122, 79,
            121, 101, 120, 63, 158, 160, 128, 37, 47, 148, 16, 147, 140, 24, 139, 48, 167, 47, 79, 123, 78, 98, 99, 122,
            63, 160, 62, 25, 137, 139, 147, 16, 144, 137, 25, 30, 124, 78, 123, 168, 47, 167, 17, 144, 16, 68, 124, 63,
            54, 164, 165, 25, 139, 24, 158, 63, 124, 161, 62, 160
        });
        // r8900158, w337493754. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Three=new Plan(41,new int[]{
            -15340, 76040, -22405, 88270, -23680, 89320, -24620, 90805, -25220, 90620, -25745, 91090, -27070, 91580,
            -32220, 100115, -23605, 104770, -18655, 107590, -12920, 97520, -12120, 97990, -12455, 98560, -12025, 98810,
            -11315, 97590, -11725, 97350, -11910, 97665, -12725, 97185, -10910, 93995, -10040, 94500, -10385, 95085,
            -9960, 95330, -8865, 93460, -9305, 93200, -9780, 94015, -10635, 93515, -8100, 89065, -7160, 89610, -7335,
            89910, -6950, 90135, -5870, 88290, -6280, 88050, -6365, 88190, -7295, 87650, -6120, 85585, -6520, 85355,
            -4445, 81785, -5260, 81310, -7340, 84890, -14910, 80745, -13020, 77325
        },new int[]{
            1, 2, 3, 3, 4, 5, 8, 6, 7, 8, 9, 10, 11, 12, 13, 16, 14, 15, 19, 20, 21, 24, 22, 23, 27, 28, 29, 32, 30, 31,
            33, 34, 35, 35, 36, 37, 39, 40, 0, 6, 8, 5, 17, 3, 10, 11, 14, 16, 24, 21, 22, 30, 27, 29, 38, 35, 37, 39, 0,
            1, 5, 8, 3, 14, 11, 13, 21, 24, 19, 30, 32, 27, 35, 38, 33, 26, 39, 1, 10, 3, 8, 17, 11, 16, 18, 19, 24, 26,
            27, 32, 26, 38, 39, 11, 17, 10, 18, 24, 25, 26, 32, 33, 3, 17, 1, 1, 17, 18, 1, 25, 26, 38, 26, 33, 25, 1, 18
        });
        // r8900158, w354259288. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ThirdBridge=new Plan(10,new int[]{
            -11240, 112550, -11710, 113005, -17820, 106120, -18655, 107590, -17905, 108125, -17655, 107820, -12340,
            113660, -12785, 114080, -12145, 114750, -10555, 113295
        },new int[]{
            5, 3, 4, 6, 7, 8, 1, 9, 0, 3, 5, 2, 9, 6, 8, 1, 2, 5, 9, 1, 6, 1, 5, 6
        });
        // r8900158, w354259287. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ThirdRemote=new Plan(40,new int[]{
            2330, 129795, 3040, 129175, 2570, 128625, 2880, 128325, -1220, 123940, -840, 123575, -1555, 122840, -1910,
            123210, -4175, 120740, -3825, 120405, -4520, 119670, -4875, 120015, -7175, 117560, -6830, 117220, -7530,
            116470, -7880, 116770, -9675, 114840, -9400, 114590, -10615, 113365, -12145, 114750, -11300, 115565, -11200,
            115485, -9210, 117925, -9570, 118245, -8860, 119010, -8490, 118685, -6245, 121075, -6575, 121410, -5620,
            122415, -5275, 122095, -3285, 124255, -3620, 124550, -2875, 125370, -2525, 125065, -275, 127435, -615, 127765,
            120, 128505, 440, 128200, 1655, 129520, 1905, 129300
        },new int[]{
            39, 1, 2, 34, 3, 4, 7, 5, 6, 11, 9, 10, 15, 13, 14, 16, 17, 18, 21, 19, 20, 22, 23, 24, 29, 27, 28, 30, 31,
            32, 34, 35, 36, 37, 38, 39, 1, 39, 0, 5, 7, 4, 9, 11, 8, 13, 15, 12, 19, 21, 18, 22, 24, 25, 27, 29, 26, 30,
            32, 33, 34, 36, 37, 37, 39, 2, 33, 4, 7, 26, 8, 11, 22, 16, 21, 16, 18, 21, 15, 25, 12, 8, 26, 29, 7, 30, 33,
            3, 37, 2, 29, 7, 8, 16, 22, 15, 12, 26, 11, 4, 33, 34, 37, 3, 34, 25, 15, 22, 7, 29, 30, 26, 12, 25
        });
        // w239663217. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan TwoBridge=new Plan(9,new int[]{
            41384, 57862, 41634, 57432, 41974, 57622, 43514, 54972, 43204, 54792, 43454, 54362, 32894, 47672, 24844,
            42922, 22394, 47032
        },new int[]{
            4, 2, 3, 4, 5, 6, 6, 7, 8, 6, 0, 1, 2, 4, 1, 0, 6, 8, 6, 1, 4
        });
        // w94054874. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan TwoRemote=new Plan(82,new int[]{
            34792, 82562, 35672, 81042, 37412, 82042, 37922, 84112, 38392, 84012, 38002, 82382, 38462, 82652, 38512,
            82562, 40602, 83762, 40842, 83362, 38742, 82152, 41072, 78122, 42462, 78912, 42862, 78232, 41482, 77432,
            44852, 71592, 46262, 72442, 46702, 71712, 45282, 70852, 48632, 65062, 50032, 65892, 50442, 65192, 49032,
            64372, 52402, 58552, 53902, 59422, 54302, 58742, 52792, 57862, 56132, 52092, 57692, 52992, 58122, 52272,
            56552, 51362, 59912, 45552, 61462, 46512, 61842, 45782, 60322, 44852, 63002, 40222, 64642, 41142, 64832,
            40832, 63202, 39872, 63362, 39602, 63242, 39532, 65712, 37942, 65482, 37632, 62832, 39292, 60832, 38132,
            61742, 36572, 61392, 36392, 59632, 39272, 57192, 37922, 57012, 38262, 59442, 39602, 54572, 48042, 52102,
            46622, 51872, 46992, 54342, 48422, 51552, 53252, 49022, 51742, 48842, 52082, 51382, 53542, 50202, 55582,
            48422, 54552, 43452, 54362, 43212, 54792, 43512, 54972, 41972, 57622, 41642, 57432, 41382, 57862, 43142,
            61912, 45562, 63312, 41732, 69872, 40372, 69132, 40152, 69522, 41532, 70282, 39222, 74282, 38322, 73742,
            38092, 74092, 38752, 74472, 38732, 74632, 37762, 74592, 37762, 74962, 38812, 74982, 34492, 82362
        },new int[]{
            5, 3, 4, 5, 6, 7, 10, 8, 9, 14, 12, 13, 15, 16, 17, 19, 20, 21, 23, 24, 25, 30, 28, 29, 31, 32, 33, 38, 36,
            37, 38, 39, 40, 40, 41, 42, 44, 45, 46, 47, 48, 49, 54, 52, 53, 55, 56, 57, 63, 60, 61, 61, 62, 63, 64, 65,
            66, 60, 67, 68, 69, 70, 71, 76, 74, 75, 77, 78, 79, 1, 81, 0, 3, 5, 2, 8, 10, 7, 12, 14, 11, 15, 17, 18, 19,
            21, 22, 23, 25, 26, 28, 30, 27, 31, 33, 34, 36, 38, 35, 40, 42, 43, 44, 46, 47, 47, 49, 50, 52, 54, 51, 55,
            57, 58, 64, 60, 63, 67, 64, 66, 69, 71, 72, 74, 76, 73, 77, 79, 80, 81, 1, 80, 10, 5, 7, 68, 23, 59, 59, 26,
            58, 27, 55, 26, 54, 30, 51, 38, 43, 35, 43, 38, 40, 47, 43, 44, 35, 47, 50, 19, 68, 18, 72, 15, 69, 67, 60,
            64, 80, 14, 73, 73, 76, 77, 11, 1, 2, 5, 10, 2, 58, 26, 55, 34, 50, 31, 35, 50, 34, 47, 35, 43, 18, 69, 15,
            60, 68, 59, 14, 80, 11, 73, 77, 80, 11, 2, 10, 55, 27, 54, 51, 31, 50, 31, 51, 30, 15, 73, 14, 1, 11, 80, 26,
            59, 23, 30, 54, 27, 73, 15, 72, 23, 68, 22, 69, 18, 68, 22, 68, 19
        });
        // w1435258793. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan NorthWing=new Plan(7,new int[]{
            -14240, -51590, -20815, -63115, -30140, -63205, -31880, -60185, -28845, -55040, -22300, -43450, -18925, -43565
        },new int[]{
            4, 1, 2, 2, 3, 4, 0, 5, 6, 4, 0, 1, 5, 0, 4
        });
        // w1435258795. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SouthWing=new Plan(19,new int[]{
            2345, -68020, 9460, -79730, 10695, -79280, 10805, -80210, 10975, -82175, 11565, -82345, 12180, -81920, 12155,
            -79000, 13475, -79620, 19735, -65935, 22925, -65285, 15520, -81840, 12845, -87180, 10485, -87285, 5740,
            -79125, 5425, -79075, -20420, -79185, -22915, -76250, -17820, -68350
        },new int[]{
            1, 2, 3, 6, 7, 8, 11, 9, 10, 6, 11, 12, 4, 13, 14, 18, 16, 17, 16, 18, 0, 1, 3, 4, 9, 11, 8, 16, 0, 15, 8, 11,
            6, 14, 15, 0, 5, 6, 12, 1, 14, 0, 13, 5, 12, 4, 14, 1, 5, 13, 4
        });
        // w937781618. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Annex=new Plan(12,new int[]{
            -2570, 37090, -2765, 36970, -1205, 34335, -6055, 31475, -2495, 25485, 2485, 28465, 4005, 25890, -2220, 22205,
            -8785, 33305, -3565, 36405, -4515, 37995, -3470, 38610
        },new int[]{
            9, 2, 3, 4, 5, 6, 1, 10, 11, 11, 0, 1, 4, 6, 7, 10, 1, 9, 3, 4, 7, 2, 9, 1, 3, 7, 8, 8, 9, 3
        });
        // w937781621. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan TowerBase=new Plan(6,new int[]{
            -10485, -3265, -9750, -2845, -9130, -3925, -11295, -5170, -12970, -2260, -11540, -1435
        },new int[]{
            0, 1, 2, 0, 3, 4, 4, 5, 0, 3, 0, 2
        });
        // w937797655. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan TwoCore=new Plan(25,new int[]{
            -2980, 49725, -3700, 50950, -2280, 51790, -2640, 52395, 1950, 55095, 3540, 52385, 4630, 53030, 3600, 54780,
            7930, 57330, 12785, 49095, 20595, 50150, 22400, 47035, 25085, 42530, 23155, 39545, 24570, 36975, 22005, 33440,
            26820, 25285, 22170, 22545, 21085, 24385, 17950, 22535, 15245, 22005, 13010, 20690, 8170, 28955, 7395, 30230,
            -3795, 49250
        },new int[]{
            0, 1, 2, 2, 3, 4, 6, 7, 8, 9, 10, 11, 11, 12, 13, 13, 14, 15, 18, 16, 17, 22, 19, 20, 20, 21, 22, 0, 23, 24,
            5, 2, 4, 6, 8, 9, 9, 11, 13, 16, 18, 15, 15, 19, 22, 5, 23, 0, 2, 5, 0, 5, 6, 9, 23, 13, 15, 19, 15, 18, 9,
            23, 5, 13, 23, 9, 23, 15, 22
        });
        // South check-in hall roof. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan CentreRoof=new Plan(6,new int[]{
            -18339, -68450, 2240, -68111, 7023, -76193, 5420, -79117, -21148, -79174, -22957, -76249
        },new int[]{
            3, 1, 2, 1, 3, 4, 4, 5, 0, 1, 4, 0
        });
        // w163382939. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan SkyCenter=new Plan(18,new int[]{
            13450, -46595, 14105, -46450, 15750, -46670, 17175, -47005, 18365, -47420, 18555, -47780, 18025, -51820,
            17345, -54245, 16695, -54775, 15920, -55015, 15235, -54935, 14705, -54530, 13980, -53595, 13635, -52880,
            12945, -50770, 12590, -49335, 12435, -47905, 12820, -47005
        },new int[]{
            15, 1, 2, 5, 3, 4, 3, 6, 14, 11, 7, 8, 11, 9, 10, 7, 11, 12, 6, 13, 14, 1, 15, 16, 16, 17, 0, 14, 2, 3, 7, 12,
            6, 9, 11, 8, 2, 14, 15, 1, 16, 0, 13, 6, 12, 6, 3, 5
        });
        // w1180218634. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan MidCourt=new Plan(6,new int[]{
            5270, -52350, 7790, -56585, 95, -61160, -2700, -56455, 1370, -54035, 1650, -54505
        },new int[]{
            5, 1, 2, 5, 3, 4, 1, 5, 0, 3, 5, 2
        });
        // w990900528. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan BusA=new Plan(4,new int[]{
            -1125, -64020, -8330, -64075, -8325, -63575, -1135, -63510
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w990900529. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan BusB=new Plan(5,new int[]{
            -1175, -65050, -1175, -65680, -7360, -65750, -8350, -65740, -8360, -65100
        },new int[]{
            0, 1, 2, 2, 3, 4, 4, 0, 2
        });
        // w990900530. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan BusC=new Plan(25,new int[]{
            -12700, -58445, -12805, -59220, -12750, -60280, -12625, -60855, -12370, -61420, -11775, -62300, -11480,
            -62585, -11050, -62895, -10140, -63380, -9705, -63505, -9090, -63575, -9080, -64055, -9855, -64015, -10640,
            -63775, -11585, -63240, -12155, -62785, -12620, -62235, -12865, -61840, -13065, -61400, -13255, -60770,
            -13430, -59615, -13405, -59080, -13245, -58110, -12985, -57410, -12405, -57760
        },new int[]{
            9, 10, 11, 8, 12, 13, 6, 14, 15, 4, 17, 18, 3, 18, 19, 1, 20, 21, 24, 22, 23, 22, 24, 0, 12, 9, 11, 7, 13, 14,
            17, 4, 16, 22, 0, 21, 21, 0, 1, 12, 8, 9, 20, 1, 2, 13, 7, 8, 20, 2, 19, 14, 6, 7, 19, 2, 3, 5, 6, 15, 4, 18,
            3, 16, 5, 15, 5, 16, 4
        });
        // w990900531. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan BusD=new Plan(28,new int[]{
            -9415, -65725, -10350, -65595, -11255, -65330, -12225, -64750, -12855, -64275, -13735, -63515, -14305, -62630,
            -14620, -61915, -14995, -60450, -15140, -58865, -15080, -58235, -14935, -57595, -14245, -56070, -12770,
            -53565, -12175, -53940, -13290, -55820, -13725, -56435, -14005, -57110, -14365, -58490, -14390, -59885,
            -14065, -61495, -13205, -63090, -12755, -63610, -11365, -64540, -10870, -64760, -9575, -65110, -9065, -65105,
            -9060, -65730
        },new int[]{
            24, 1, 2, 5, 22, 4, 21, 5, 6, 20, 7, 8, 18, 9, 10, 17, 11, 12, 15, 13, 14, 12, 15, 16, 0, 26, 27, 25, 1, 24,
            4, 22, 3, 9, 19, 8, 13, 15, 12, 26, 0, 25, 17, 12, 16, 1, 25, 0, 18, 11, 17, 24, 2, 23, 11, 18, 10, 3, 23, 2,
            9, 18, 19, 23, 3, 22, 20, 8, 19, 5, 21, 22, 7, 20, 6, 20, 21, 6
        });
        // Satellite 5 western half. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan FifthWest=new Plan(5,new int[]{
            -7656, -112277, -4897, -112277, -4850, -123151, -6017, -123151, -9874, -116657
        },new int[]{
            4, 1, 2, 2, 3, 4, 1, 4, 0
        });
        // Satellite 5 eastern half. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan FifthEast=new Plan(5,new int[]{
            -1896, -112277, 612, -116655, -3138, -123162, -4047, -123162, -4043, -112277
        },new int[]{
            3, 1, 2, 1, 3, 4, 1, 4, 0
        });
        static readonly Plan[] Footprints={
            One, Two, Three, ThirdBridge, ThirdRemote, TwoBridge, TwoRemote, NorthWing, SouthWing, Annex, TowerBase,
            TwoCore, CentreRoof, SkyCenter, MidCourt, BusA, BusB, BusC, BusD, FifthWest, FifthEast
        };
        static readonly Vector3[] OneDrop={
            P(-60.00f,-676.54f), P(-143.01f,-677.82f), P(-150.87f,-677.54f), P(-158.96f,-675.61f), P(-165.36f,-672.35f),
            P(-170.56f,-668.30f), P(-188.88f,-641.90f), P(-193.49f,-629.56f), P(-193.13f,-615.31f), P(-190.94f,-608.50f),
            P(-149.75f,-532.77f)
        };
        static readonly Vector3[] OneCurve={
            P(207.36f,-550.20f), P(200.93f,-569.62f), P(195.05f,-583.34f), P(182.96f,-606.67f), P(176.51f,-616.77f),
            P(170.33f,-624.95f), P(162.21f,-633.99f), P(150.57f,-643.94f), P(138.68f,-652.28f), P(124.49f,-660.36f),
            P(109.45f,-666.95f), P(94.22f,-671.27f), P(78.86f,-674.05f), P(61.94f,-675.74f), P(44.46f,-676.28f),
            P(-60.00f,-676.54f)
        };
        static readonly Vector3[] OneOuter={
            P(-60.00f,-676.54f), P(-76.28f,-673.53f), P(-105.36f,-660.36f), P(-110.44f,-659.64f), P(-143.19f,-660.38f),
            P(-151.79f,-659.21f), P(-158.50f,-654.30f), P(-173.07f,-632.59f), P(-175.13f,-623.00f), P(-174.04f,-617.32f),
            P(-151.67f,-576.69f), P(-149.09f,-569.99f), P(-146.58f,-553.91f), P(-147.38f,-541.88f), P(-149.75f,-532.77f)
        };
        static readonly Vector3[] OneLinkA={
            P(-109.18f,-609.78f), P(-193.14f,-659.11f)
        };
        static readonly Vector3[] OneLinkB={
            P(139.79f,-535.93f), P(4.55f,-613.74f), P(2.03f,-618.52f), P(0.96f,-680.86f)
        };
        static readonly Vector3[] TwoThrough={
            P(-75.27f,541.71f), P(-55.33f,517.66f), P(-47.11f,505.68f), P(85.75f,272.77f), P(131.04f,197.13f),
            P(167.94f,132.91f)
        };
        static readonly Vector3[] TwoDrop={
            P(-63.45f,507.91f), P(-56.60f,491.89f), P(-35.58f,450.45f), P(106.49f,212.02f), P(118.05f,189.89f)
        };
        static readonly Vector3[] TwoLoop={
            P(118.05f,189.89f), P(153.30f,128.11f), P(163.17f,107.24f), P(166.09f,96.72f), P(166.73f,87.17f),
            P(162.85f,70.51f), P(158.32f,62.74f), P(151.85f,55.79f), P(144.41f,50.13f), P(134.21f,45.76f),
            P(122.56f,43.98f), P(111.34f,44.28f), P(100.94f,46.94f), P(91.49f,51.77f), P(81.82f,59.52f), P(73.59f,67.98f),
            P(65.60f,78.39f), P(38.51f,120.92f)
        };
        static readonly Vector3[] TwoLinkA={
            P(-17.38f,352.34f), P(24.52f,386.35f)
        };
        static readonly Vector3[] TwoLinkB={
            P(29.52f,276.71f), P(69.78f,309.42f)
        };
        static readonly Vector3[] ApproachA={
            P(219.66f,-456.74f), P(220.14f,-486.53f), P(218.93f,-501.06f), P(212.76f,-532.51f), P(207.36f,-550.20f)
        };
        static readonly Vector3[] ExitA={
            P(-149.75f,-532.77f), P(-129.96f,-497.86f), P(-108.31f,-467.35f), P(-96.69f,-453.16f), P(-72.11f,-427.31f),
            P(-56.73f,-415.37f), P(-47.90f,-410.10f), P(-36.40f,-404.34f), P(-28.37f,-401.53f), P(-8.37f,-398.02f),
            P(9.03f,-399.03f)
        };
        static readonly Vector3[] ApproachB={
            P(-183.71f,748.12f), P(-149.11f,708.92f), P(-130.47f,685.94f), P(-116.44f,661.98f), P(-107.24f,642.63f),
            P(-92.00f,604.63f), P(-75.27f,541.71f)
        };
        static readonly Vector3[] ExitB={
            P(167.94f,132.91f), P(197.19f,83.81f), P(244.01f,18.85f), P(271.75f,-24.18f), P(295.17f,-69.84f),
            P(309.41f,-105.06f), P(313.84f,-120.67f)
        };
        static readonly Vector3[] Trail={
            P(-32.97f,511.90f), P(-37.91f,522.43f), P(-32.47f,554.37f), P(-53.73f,591.69f), P(-67.43f,621.64f),
            P(-106.04f,687.45f), P(-106.04f,702.82f), P(-117.40f,721.21f), P(-141.24f,727.14f), P(-162.54f,750.61f),
            P(-170.77f,774.93f), P(-181.04f,790.41f), P(-227.63f,835.66f), P(-234.53f,844.25f), P(-254.38f,875.71f),
            P(-232.39f,889.57f)
        };
    }
}
