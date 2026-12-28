using UnityEngine;

namespace ReCivil {
    // Adolfo Suárez Madrid–Barajas. Terminal 4 and satellite.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalLEMD : Form {
        public const double Lat=40.4930000,Lon=-3.5800000;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalLEMD(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var mad=new TerminalLEMD(target,origin,radians,detail);
            mad.Concourse();
            mad.Transfer();
            mad.Controllers();
        }
        public static bool Covers(float east,float north){
            if(east< -1310||east>1160||north< -775||north>880)return false;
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
                    case '4':Mark(-.29f,1,-.29f,.4f);Mark(-.29f,.4f,.27f,.4f);Mark(.24f,1,.24f,0);break;
                    case '3':Mark(-.28f,1,.28f,1);Mark(.28f,1,.28f,0);Mark(-.22f,.51f,.28f,.51f);Mark(-.28f,0,.28f,0);break;
                }
            }
        }
        const int Aluminium=0xe1e5e4, Bamboo=0xb48855, Saffron=0xedbb2a, Indigo=0x285591;
        const float MadridAngle=.005f;
        static readonly int[] Spectrum={0xc33e33,0xda4e28,0xe37324,0xea9524,0xf1b922,
            0xf4c42c,0xeac331,0xa6b749,0x5baf81,0x378fa6,0x2d729f,Indigo};
        static int Zone(float t){
            return Spectrum[Mathf.Clamp((int)(t*Spectrum.Length),0,Spectrum.Length-1)];
        }
        // The roof is doubly curved. The large forecourt-to-gate section has
        // two crests and a central saddle. The narrow north-south bays bow
        // up independently and draw in at their ends to form scalloped eaves.
        static readonly float[] Full={-36,-29,-25,-22,-18,-14,-11,-9,-7,-4,0,4,7,9,11,14,18,22,25,29,36};
        static readonly float[] Simple={-36,-24,-10,0,10,24,36};
        static readonly float[] Rows={0,.18f,.50f,.82f,1};
        static float Height(float x){
            x=Mathf.Abs(x);
            if(x<=9)return 20.17f+2.83f*(1-Mathf.Cos(x*.34906585f))*.5f;
            if(x<=24)return 23-4.94f*(1-Mathf.Cos((x-9)*.20943951f))*.5f;
            return 18.06f+4.26f*(1-Mathf.Cos((x-24)*.2617994f))*.5f;
        }
        static Vector3 ShellPoint(float x,float z,float u,float t){
            float k=4*t*(1-t);
            float edge=Mathf.Max(0,Mathf.Abs(u)-29)/7;
            return V(x+u-Mathf.Sign(u)*4.75f*edge*Mathf.Sqrt(k),
                Height(u)+.92f*k-1.06f*k*edge,z+9*t);
        }
        // Each bay has two real apertures. Stitch the metal skin into the
        // bevelled curb and crown the opening with a separate glass surface.
        void Lantern(float x,float z,int hand){
            float u=hand*9;
            if(!near){
                // Carry the two blue rooflight rows into the distant tier.
                // Short sloping faces follow the top of the corrugation.
                var a=ShellPoint(x,z,hand*10,.51f)+U*.025f;
                var d=ShellPoint(x,z,hand*10,.99f)+U*.025f;
                var b=a+N*(-2.94f)-U*.64f;
                Roof(a-E*1.72f,a+E*1.72f,b+E*1.72f,b-E*1.72f,Ocean,Window);
                Roof(a-E*1.72f,a+E*1.72f,d+E*1.72f,d-E*1.72f,Ocean,Window);
                return;
            }
            var raw=new[]{
                ShellPoint(x,z,u-2,.82f),ShellPoint(x,z,u,.82f),ShellPoint(x,z,u+2,.82f),
                ShellPoint(x,z,u+2,.5f),ShellPoint(x,z,u+2,.18f),ShellPoint(x,z,u,.18f),
                ShellPoint(x,z,u-2,.18f),ShellPoint(x,z,u-2,.5f)};
            var collar=Ring(8,1.92f,24.03f,2.35619449f,1.376f,x+u,z+4.5f);
            var head=Ring(8,1.68f,24.34f,2.35619449f,1.36f,x+u,z+4.5f);
            for(int k=0;k<8;k++){
                int j=(k+1)%8;
                Roof(raw[k],raw[j],collar[j],collar[k],Alloy);
                Quad(collar[k],collar[j],head[j],head[k],Light,Metal);
                m.Tri(World(V(x+u,24.71f,z+4.5f)),World(head[k]),World(head[j]),0x4d8395,Window);
            }
        }
        // Face the end girder, carry the external tie and splay the legs
        // into the fascia at the adjoining ridges. The steel colour changes
        // continuously by boarding zone, blue north and red south.
        void Fork(float x,float z,int side,int colour,bool raised){
            var a=V(x+side*35.86f,21.78f,z);var b=a+N*9;
            var knee=V(x+side*34.19f,16.54f,z+4.5f);
            var foot=V(x+side*31.22f,raised?9.74f:-1.16f,z+4.5f);
            Rod(foot,knee,.279f,colour,near?6:3);
            Rod(knee,a,.229f,colour,near?5:3);Rod(knee,b,.229f,colour,near?5:3);
            if(!near)return;
            Rod(a,b,.082f,colour,4);
            Rod(knee-U*.19f,knee+U*.24f,.354f,colour,8);
            Rod(foot-U*.16f,foot+U*.61f,.44f,Seam,7);
        }
        void Waves(float x,float z0,int count,bool pier,bool forecourt,int leftFrom=-1,int leftEnd=-1,int rightFrom=-1,int rightEnd=-1){
            var cuts=near?Full:Simple;
            int slices=near?4:2;
            for(int i=0;i<count;i++){
                float z=z0+9*i;int c=pier?Zone((i+.5f)/count):Saffron;
                bool left=i>=leftFrom&&i<leftEnd,right=i>=rightFrom&&i<rightEnd;
                for(int k=0;k<slices;k++){
                    float t0=near?Rows[k]:k*.5f,t1=near?Rows[k+1]:(k+1)*.5f;
                    for(int j=0;j<cuts.Length-1;j++){
                        float u=cuts[j],v=cuts[j+1];
                        if(near&&(k==1||k==2)&&((u>=-11&&v<=-7)||(u>=7&&v<=11)))continue;
                        var a=ShellPoint(x,z,u,t0);var b=ShellPoint(x,z,v,t0);
                        var d=ShellPoint(x,z,u,t1);var e=ShellPoint(x,z,v,t1);
                        Roof(a,d,e,b,Aluminium,Metal);
                        if((near&&(forecourt||u>=18||v<=-18))||i==0||i==count-1)
                            Quad(a-U*.53f,b-U*.53f,e-U*.53f,d-U*.53f,Bamboo,Rib);
                        if(i==0&&k==0)EndGirder(x,z0,u,v,a,b,-1,c);
                        if(i==count-1&&k==slices-1)EndGirder(x,z0+9*count,u,v,d,e,1,c);
                    }
                    for(int side=-1;side<=1;side+=2){
                        var p=ShellPoint(x,z,side*36,t0);var q=ShellPoint(x,z,side*36,t1);
                        if(side>0)Quad(q-U*.61f,p-U*.61f,p,q,Light,Metal);
                        else Quad(p-U*.61f,q-U*.61f,q,p,Light,Metal);
                        if(near){
                            var f=E*(side*.08f);
                            if(side>0)Quad(q-U*.91f-f,p-U*.91f-f,p-U*.59f-f,q-U*.59f-f,c,Paint);
                            else Quad(p-U*.91f-f,q-U*.91f-f,q-U*.59f-f,p-U*.59f-f,c,Paint);
                        }
                    }
                }
                for(int side=-1;side<=1;side+=2){
                    Lantern(x,z,side);
                    bool interior=side<0?left:right;
                    if(!interior&&(near||i%2==0))Fork(x,z,side,c,forecourt);
                    else if(side>0&&i>=rightFrom+3&&i<rightEnd-3)Eye(x,z);
                    // A shaped girder is visible in the projecting portions.
                    if(!near||i==0)continue;
                    float u=side*36;
                    var a=ShellPoint(x,z,u,0)-U*.65f;
                    for(int j=1;j<=4;j++){
                        var b=ShellPoint(x,z,side*(36-j*4.5f),0)-U*.65f;
                        Rod(a,b,.223f,c,4);a=b;
                    }
                }
                if(near&&forecourt&&i%2==1){
                    var p=V(x,13.9f,z);
                    Rod(V(x,-1.31f,z),p,.79f,Light,9);
                    Drum(10,.84f,.63f,13.43f,14.61f,Light,Stone,x,z);
                    for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2)
                        Rod(p,V(x+j*7.19f,24.16f,z+k*4.37f),.318f,Saffron,6);
                }
            }
        }
        // A continuous rolled metal edge follows the exposed transverse
        // section. Blend the curved cap into the first 9 m roof panel.
        void EndGirder(float x,float z,float u,float v,Vector3 a,Vector3 b,int side,int colour){
            if(!near){
                if(side<0)Quad(b-U*.86f,a-U*.86f,a,b,colour,Paint);
                else Quad(a-U*.86f,b-U*.86f,b,a,colour,Paint);
                return;
            }
            int n=Mathf.Max(2,Mathf.CeilToInt((v-u)/.93f));
            for(int j=0;j<n;j++){
                float t0=j/(float)n,t1=(j+1f)/n;
                float x0=Mathf.Lerp(u,v,t0),x1=Mathf.Lerp(u,v,t1);
                var p=V(x+x0,Height(x0)+.045f,z+side*.69f);
                var q=V(x+x1,Height(x1)+.045f,z+side*.69f);
                var l=Vector3.Lerp(a,b,t0);var r=Vector3.Lerp(a,b,t1);
                Roof(l,r,q,p,Aluminium,Metal);
                if(side<0){var tmp=p;p=q;q=tmp;tmp=l;l=r;r=tmp;}
                Quad(p-U*.28f,q-U*.28f,q,p,Light,Metal);
                Quad(p-U*1.11f,q-U*1.11f,q-U*.28f,p-U*.28f,colour,Paint);
                Quad(p-U*1.11f,l-U*.53f,r-U*.53f,q-U*1.11f,colour,Paint);
            }
        }
        // Glazed canyon roof bridges occupy only the middle bays. At each
        // exposed end three scallops open fully to the traffic level below.
        void Eye(float x,float z){
            int n=near?4:2;
            var centre=V(x+36,23.43f,z+4.5f);
            for(int k=0;k<n;k++){
                float t0=near?Rows[k]:k*.5f,t1=near?Rows[k+1]:(k+1)*.5f;
                var a=ShellPoint(x,z,36,t0);var b=ShellPoint(x,z,36,t1);
                var d=ShellPoint(x+72,z,-36,t0);var e=ShellPoint(x+72,z,-36,t1);
                m.Tri(World(centre),World(a),World(b),Sea,Window);
                m.Tri(World(centre),World(e),World(d),Sea,Window);
                if(!near)continue;
                Rod(a,centre,.114f,Shell,5);
                if(k>0)Rod(d,centre,.114f,Shell,5);
            }
            if(near)Rod(centre,ShellPoint(x,z,36,1),.114f,Shell,5);
        }
        // T4 and T4S share the 9 m setting-out grid. Their processing
        // buildings are offset to opposite sides of the boarding piers.
        void Concourse(){
            float angle=yaw;yaw=angle+MadridAngle;
            Waves(-916.5f,-762,130,true,false,43,85);
            Waves(-988.5f,-375,42,false,false,0,42,0,42);
            Waves(-1060.5f,-375,42,false,false,6,36,0,42);
            Waves(-1132.5f,-321,30,false,true,-1,-1,0,30);
            Waves(1050.75f,-312,106,true,false,-1,-1,45,60);
            Waves(1122.75f,93,15,false,false,0,15);
            Hall(-916.5f,-762,130,39,43,85);
            Hall(-988.5f,-375,42,55.6f,0,42,0,42);
            Hall(-1060.5f,-375,42,55.6f,6,36,0,42);
            Hall(1050.75f,-312,106,39,-1,-1,45,60);
            Hall(1122.75f,93,15,57,0,15);
            Crossing(-1060.5f,-375,42,27.8f,27.8f);
            Crossing(-988.5f,-375,42,27.8f,19.5f);
            Crossing(1050.75f,93,15,19.5f,28.5f);
            // The narrow gate bar at T4's north end stands over a service
            // drive, with two crosslinks underneath the main roof edge.
            Gallery(P(-988.4f,420.69f),P(-938.59f,420.69f),7.67f,5.57f,10.74f);
            Gallery(P(-900.97f,420.82f),P(-789.52f,420.82f),7.55f,5.58f,10.71f);
            for(int s=-1;s<=1;s+=2){
                float x=-919.43f+s*22.46f;
                Gallery(P(x,400.1f),P(x,420.75f),5.74f,5.61f,10.46f);
                Gallery(P(-916.5f+s*13.7f,397.12f),P(x,401.1f),5.44f,5.66f,10.51f);
            }
            // The southern gate dogleg turns toward stand 376.
            Gallery(P(-901,-756.67f),P(-899.92f,-792.1f),4.91f,5.36f,10.15f);
            Gallery(P(-900.04f,-791.96f),P(-868.31f,-791.96f),4.98f,5.4f,10.2f);
            Gate(-916.50f,-1,-729.12f,63.62f); // w87196562 stand 382
            Gate(-916.50f,-1,-684.99f,64.58f); // w87196916 stand 384
            Gate(-916.50f,-1,-642.40f,63.67f); // w87196764 stand 386
            Gate(-916.50f,-1,-597.95f,68.00f); // w87196930 stand 388
            Gate(-916.50f,-1,-553.83f,68.00f); // w87196655 stand 390
            Gate(-916.50f,-1,-510.80f,68.00f); // w87196606 stand 392
            Gate(-916.50f,-1,-468.28f,68.00f); // w87196467 stand 394
            Gate(-916.50f,-1,128.86f,68.00f); // w87196574 stand 300
            Gate(-916.50f,-1,171.91f,68.00f); // w87196718 stand 302
            Gate(-916.50f,-1,212.82f,68.00f); // w87196831 stand 304
            Gate(-916.50f,-1,259.02f,63.08f); // w87196472 stand 306
            Gate(-916.50f,-1,304.02f,63.15f); // w87196612 stand 308
            Gate(-916.50f,-1,348.59f,63.15f); // w87196661 stand 310
            Gate(-916.50f,-1,392.70f,60.10f); // w87196775 stand 312
            Gate(-916.50f,1,-741.60f,59.20f); // w87196929 stand 376
            Gate(-916.50f,1,-697.49f,68.00f); // w87196841 stand 374
            Gate(-916.50f,1,-656.50f,58.74f); // w87196572 stand 372
            Gate(-916.50f,1,-591.48f,68.00f); // w87196882 stand 370
            Gate(-916.50f,1,-551.93f,66.34f); // w87196726 stand 368
            Gate(-916.50f,1,-506.51f,65.29f); // w87196618 stand 366
            Gate(-916.50f,1,-462.41f,61.33f); // w87196934 stand 364
            Gate(-916.50f,1,-405.86f,65.72f); // w87196848 stand 362
            Gate(-916.50f,1,-366.32f,61.97f); // w87196676 stand 360
            Gate(-916.50f,1,-323.26f,61.94f); // w87196577 stand 358
            Gate(-916.50f,1,-280.13f,60.51f); // w87196484 stand 356
            Gate(-916.50f,1,-238.76f,61.36f); // w87196890 stand 354
            Gate(-916.50f,1,-193.92f,62.26f); // w87196734 stand 352
            Gate(-916.50f,1,-118.12f,62.19f); // w87196626 stand 350
            Gate(-916.50f,1,-72.89f,65.38f); // w87196858 stand 348
            Gate(-916.50f,1,-27.41f,60.29f); // w87196741 stand 346
            Gate(-916.50f,1,17.25f,57.99f); // w87196596 stand 344
            Gate(-916.50f,1,58.16f,59.28f); // w87196940 stand 342
            Gate(-916.50f,1,117.26f,60.54f); // w87196896 stand 340
            Gate(-916.50f,1,167.38f,60.49f); // w87196790 stand 338
            Gate(-916.50f,1,223.92f,54.09f); // w87196632 stand 336
            Gate(-916.50f,1,285.98f,54.07f); // w87196494 stand 334
            Gate(-916.50f,1,343.44f,60.28f); // w87196646 stand 332
            Gate(-916.50f,1,390.33f,58.74f); // w87196554 stand 330
            Gate(1050.75f,-1,-294.18f,61.51f); // w87201018 stand 584
            Gate(1050.75f,-1,-254.68f,68.00f); // w87201134 stand 586
            Gate(1050.75f,-1,-38.61f,67.19f); // w87200980 stand 500
            Gate(1050.75f,-1,-1.90f,68.00f); // w1058464932 stand 502
            Gate(1050.75f,-1,39.19f,62.95f); // w87200987 stand 504
            Gate(1050.75f,-1,77.97f,68.00f); // w87201149 stand 508
            Gate(1050.75f,-1,117.49f,68.00f); // w87200982 stand 510
            Gate(1050.75f,-1,164.48f,61.25f); // w87200959 stand 512
            Gate(1050.75f,-1,198.44f,68.00f); // w87201017 stand 516
            Gate(1050.75f,-1,241.39f,65.69f); // w87200970 stand 518
            Gate(1050.75f,-1,280.98f,68.00f); // w87200977 stand 520
            Gate(1050.75f,-1,330.54f,68.00f); // w87201019 stand 522
            Gate(1050.75f,-1,386.26f,60.50f); // w87200971 stand 524
            Gate(1050.75f,-1,425.86f,68.00f); // w87200978 stand 526
            Gate(1050.75f,-1,464.44f,60.38f); // w87200998 stand 528
            Gate(1050.75f,-1,503.36f,68.00f); // w87201133 stand 530
            Gate(1050.75f,-1,543.00f,68.00f); // w87200984 stand 532
            Gate(1050.75f,-1,580.58f,68.00f); // w87201001 stand 534
            Gate(1050.75f,1,-280.08f,58.68f); // w1058464963 stand 577
            Gate(1050.75f,1,-243.89f,68.00f); // w87200991 stand 576
            Gate(1050.75f,1,-199.59f,68.00f); // w87201141 stand 574
            Gate(1050.75f,1,-160.07f,58.19f); // w87201148 stand 572
            Gate(1050.75f,1,-120.18f,68.00f); // w87200989 stand 570
            Gate(1050.75f,1,-81.59f,56.53f); // w87200981 stand 568
            Gate(1050.75f,1,-28.08f,68.00f); // w87200965 stand 566
            Gate(1050.75f,1,10.67f,59.34f); // w87200956 stand 564
            Gate(1050.75f,1,53.29f,68.00f); // w87201000 stand 562
            Gate(1050.75f,1,263.69f,68.00f); // w87200995 stand 560
            Gate(1050.75f,1,303.13f,58.43f); // w87200985 stand 558
            Gate(1050.75f,1,414.57f,68.00f); // w87201015 stand 554
            Gate(1050.75f,1,453.83f,57.05f); // w87201007 stand 552
            Gate(1050.75f,1,493.32f,68.00f); // w87200969 stand 550
            Gate(1050.75f,1,527.81f,62.24f); // w87201021 stand 548
            Gate(1050.75f,1,572.83f,68.00f); // w87201002 stand 546
            Gate(1050.75f,1,611.74f,59.08f); // w87201146 stand 544
            yaw=angle;
            Body(Pavilion,6.56f,Seam,Ocean,true,2.13f);
            // State pavilion has a compact, round-ended, ribbed canopy above
            // a glazed central chamber. Leave its independent apron clear.
            for(int s=-1;s<=1;s+=2){
                float z=828.1f+s*30.83f;
                Drum(24,11.83f,11.83f,6.49f,8.68f,Blue,Wall,-554.22f,z);
                Drum(24,12.52f,10.61f,8.63f,9.64f,Shell,Metal,-554.22f,z);
                if(near)for(int i=-1;i<=1;i++)
                    Services(-531.45f,828.25f+s*(18.72f+i*5.57f),4.04f,2.72f,6.47f,1.1f);
            }
            Box(23.58f,61.83f,6.54f,8.77f,Blue,Window,-554.22f,828.1f);
            for(int i=0;i<9;i++){
                float z=797.16f+i*6.89f;
                for(int k=0;k<(near?6:3);k++){
                    float step=1f/(near?6:3),a=k*step,b=(k+1)*step;
                    Vector3 AtEnd(float t,int hand)=>V(-554.22f+hand*(12.67f-1.04f*Mathf.Sin(t*Mathf.PI)),8.73f+1.64f*Mathf.Sin(t*Mathf.PI),z+t*6.89f);
                    Roof(AtEnd(a,-1),AtEnd(b,-1),AtEnd(b,1),AtEnd(a,1),Shell,Metal);
                }
            }
        }
        void Hall(float x,float z0,int count,float width,int leftFrom=-1,int leftEnd=-1,int rightFrom=-1,int rightEnd=-1){
            float length=count*9-8.6f,z=z0+count*4.5f;
            Box(width-.74f,length,-3.26f,4.69f,Warm,Stone,x,z);
            Box(width+.59f,length+.52f,4.62f,5.38f,Seam,Stone,x,z);
            Box(width,length,5.36f,10.21f,Smoke,Wall,x,z);
            Box(width+.76f,length+.78f,10.18f,10.84f,Light,Metal,x,z);
            for(int side=-1;side<=1;side+=2){
                float u=side*width*.5f,px=x+u;
                float roof=Height(u)+.55f;
                var a=P(px,z-side*length*.5f);var b=P(px,z+side*length*.5f);
                Frieze(b,a,10.81f,roof,Ocean,Wall,5.81f);
                for(int i=0;i<count;i++){
                    float p=z0+i*9+4.5f;
                    bool inside=side<0?(i>=leftFrom&&i<leftEnd):(i>=rightFrom&&i<rightEnd);
                    if(near){
                        var g=P(px+.3f*side,p);
                        Rod(At(g,-1.21f),At(g,10.82f),.365f,Seam,8);
                        if(i%2==1){
                            Rod(At(g,10.78f),V(px+.87f*side,roof-.34f,p),.137f,Alloy,4);
                            Rod(V(px+.87f*side,roof-.34f,p),V(px+side*.92f,roof-.07f,p+3.07f),.079f,Light,4);
                        }
                    }
                    if(inside||!near||i==0||i==count-1)continue;
                    // Stand-off sunshade hung from the roof in front of the
                    // tensioned glass, giving the gate facade a real recess.
                    var lower=V(px+side*3.07f,13.77f,p-4.47f);
                    var higher=V(px+side*2.28f,16.18f,p-4.47f);
                    var step=N*8.94f;
                    if(side>0)Quad(lower+step,lower,higher,higher+step,Slate,Rib);
                    else Quad(lower,lower+step,higher+step,higher,Slate,Rib);
                    Rod(lower,lower+step,.126f,Seam,4);
                    Rod(higher,V(higher.x,Height(u+side*2.28f)-.32f,higher.z),.088f,Steel,4);
                }
                // End mullions and glass follow the arched section.
                float pz=z+side*length*.5f;
                int n=near?18:8;
                for(int j=0;j<n;j++){
                    float l=width*side*(j/(float)n-.5f),r=width*side*((j+1f)/n-.5f);
                    var lo=V(x+l,10.82f,pz);var hi=V(x+r,10.82f,pz);
                    var top=V(x+l,Height(l)+.43f,pz);var next=V(x+r,Height(r)+.43f,pz);
                    Quad(lo,hi,next,top,Sea,Window);
                    if(near)Rod(lo,top,.174f,Light,5);
                }
                if(near)for(int i=-1;i<=1;i+=2){
                    var p=V(x+i*1.52f,13.68f,pz+side*.51f);
                    Rod(V(x+i*.57f,10.66f,pz+side*.17f),p,.63f,Light,7);
                    Rod(p,V(x+i*9.12f,22.68f,pz+side*4.32f),.299f,count>100?Zone(side>0?1:0):Saffron,6);
                    Rod(p,V(x+i*9.12f,22.97f,pz-side*4.76f),.299f,count>100?Zone(side>0?1:0):Saffron,6);
                }
            }
        }
        void Crossing(float x,float z0,int count,float w,float d){
            float a=x+w-.11f,b=x+72-d+.11f,mid=(a+b)*.5f;
            for(int i=2;i<count-1;i+=4){
                float z=z0+9*i+4.5f;
                Box(b-a,6.77f,5.52f,6.21f,Light,Metal,mid,z);
                Box(b-a,6.75f,10.21f,10.92f,Alloy,Metal,mid,z);
                if(!near)continue;
                for(int s=-1;s<=1;s+=2){
                    float p=z+s*3.27f;
                    Truss(P(a,p),P(b,p),6.16f,10.28f,4,Seam,.141f);
                    Rails(P(a,p),P(b,p),10.91f,Alloy);
                }
            }
        }
        void Gallery(Vector3 a,Vector3 b,float w,float low,float high){
            Slab(a,b,w,low,high-.42f,Blue,Wall);
            Slab(a,b,w+.27f,high-.49f,high,Seam,Metal);
            int n=Mathf.CeilToInt((b-a).magnitude/18);
            for(int i=0;i<n;i++){
                var p=Vector3.Lerp(a,b,(i+.5f)/n);
                Rod(At(p,-1.53f),At(p,low+.24f),.56f,Light,near?8:4);
            }
        }
        void Gate(float x,int side,float z,float distance){
            var dir=E*side;
            var a=P(x,z)+dir*19.23f;var b=P(x,z)+dir*49.47f;
            Slab(a,b,3.99f,5.25f,9.19f,Seam,Rib);
            Slab(b-N*6.54f,b+N*6.54f,4.54f,5.12f,9.39f,Shell,Metal);
            Rod(At(b,-1.28f),At(b,5.84f),.617f,Concrete,near?7:4);
            if(!near)return;
            float hand=((int)Mathf.Abs(z)%2)==1?1:-1;
            var c=b+N*hand*3.22f;var d=P(x+side*distance,z+hand*11.42f);
            var k=Vector3.Lerp(c,d,.57f);
            Slab(c,k,3.25f,5.48f,8.77f,Graphite,Rib);
            Slab(k,d,3.05f,5.52f,8.54f,Slate,Rib);
            var p=Vector3.Lerp(c,d,.78f);
            Rod(At(p,-.83f),At(p,5.64f),.415f,Alloy,6);
            Drum(12,1.79f,1.79f,5.46f,8.75f,Graphite,Metal,d.x,d.z);
            Drum(12,1.86f,1.86f,8.73f,8.97f,Light,Metal,d.x,d.z);
            for(int s=-1;s<=1;s+=2){
                var u=a+N*(s*2.031f);var v=b+N*(s*2.031f);
                Skin(side*s==1?u:v,side*s==1?v:u,6.37f,8.48f,Blue,Window);
            }
        }
        void Transfer(){
            float angle=yaw;yaw=angle+MadridAngle;
            // Departure traffic uses separate raised kerbs either side of
            // the roof trees. Keep the right of way beneath them free.
            Driveways(RoadDeck);
            // The principal pedestrian gallery links the parking modules
            // beside the kerb and connects to the hall by short crossings.
            Gallery(P(-1178.34f,-468.18f),P(-1178.34f,107.44f),10.48f,4.27f,8.63f);
            for(int i=0;i<6;i++){
                float z=-460.78f+i*111.68f;
                Garage(z,i);
                Gallery(P(-1197.28f,z),P(-1181.33f,z),7.73f,4.39f,8.35f);
            }
            for(int j=0;j<5;j++){
                float z=-295.61f+j*55.54f;
                Gallery(P(-1177.13f,z),P(-1087.13f,z),6.97f,4.73f,8.03f);
                if(near)for(int s=-1;s<=1;s+=2)
                    Truss(P(-1172.63f,z+s*3.53f),P(-1089.11f,z+s*3.53f),4.82f,7.91f,12,Shell,.148f);
            }
            // A recess between the two carriageways takes the concrete
            // roots of the Y-columns. Glazing is set back from each opening.
            Box(9.56f,272.16f,8.38f,9.79f,Seam,Stone,-1162.67f,-185.82f);
            Box(19.14f,272.07f,8.44f,9.81f,Light,Stone,-1109.27f,-185.82f);
            for(int j=0;j<15;j++){
                float z=-311.89f+j*18.02f;
                for(int s=-1;s<=1;s+=2){
                    float x=-1132.5f+s*31.22f;
                    Rod(V(x,-1.6f,z),V(x,9.55f,z),.593f,Light,near?8:4);
                }
                if(j%3!=1)continue;
                Box(19.52f,11.41f,9.75f,14.42f,Sea,Wall,-1096.7f,z);
                Box(20.15f,12.21f,14.34f,14.91f,OldWhite,Metal,-1096.7f,z);
                if(near){
                    Sign(P(-1106.56f,z+3.31f),-N,11.55f,1.57f,"T4",Shell);
                    for(int s=-1;s<=1;s+=2){
                        float p=z+s*5.74f;
                        for(int k=0;k<6;k++){
                            float x=-1106.49f+3.89f*k;
                            Rod(V(x,9.81f,p),V(x,14.42f,p),.138f,Seam,5);
                        }
                        Rod(V(-1106.47f,11.21f,p),V(-1087.11f,11.21f,p),.107f,Alloy,4);
                        Rod(V(-1106.47f,13.34f,p),V(-1087.11f,13.34f,p),.107f,Alloy,4);
                        Rod(V(-1105.8f,9.74f,p),V(-1105.8f,14.71f,p),.209f,Light,7);
                    }
                    Box(1.78f,5.32f,9.74f,13.86f,Deep,Metal,-1107.16f,z-1.19f);
                    for(int k=0;k<3;k++)Box(.25f,1.53f,9.79f,13.21f,Sea,Window,-1108.09f,z-2.87f+k*1.69f);
                    Box(3.11f,5.78f,13.79f,14.09f,Shell,Metal,-1107.52f,z-1.19f);
                }
            }
            yaw=angle;
        }
        static void Driveways(System.Action<Vector3,Vector3,float,float,float> road) {
            road(P(-1153.04f,-317),P(-1153.04f,-50.1f),11.1f,9.31f,9.31f);
            road(P(-1123.58f,-317),P(-1123.58f,-50.1f),10.45f,9.31f,9.31f);
            road(P(-1153.04f,-317),P(-1153.7f,-503.11f),11.1f,9.31f,4.83f);
            road(P(-1153.7f,-503.11f),P(-1157.83f,-553.11f),11.1f,4.83f,2.71f);
            road(P(-1157.83f,-553.11f),P(-1181.86f,-618.32f),11.1f,2.71f,.11f);
            road(P(-1123.58f,-317),P(-1129.29f,-418.62f),10.45f,9.31f,6.31f);
            road(P(-1129.29f,-418.62f),P(-1142.07f,-499.27f),10.45f,6.31f,3.66f);
            road(P(-1142.07f,-499.27f),P(-1153.72f,-542.38f),8.05f,3.66f,2.95f);
            road(P(-1153.04f,-50.1f),P(-1153.52f,122.32f),11.1f,9.31f,4.17f);
            road(P(-1153.52f,122.32f),P(-1161.71f,222.11f),11.1f,4.17f,.12f);
            road(P(-1123.58f,-50.1f),P(-1123.17f,14.52f),10.45f,9.31f,7.72f);
            road(P(-1123.17f,14.52f),P(-1142.23f,149.73f),10.45f,7.72f,2.97f);
            road(P(-1142.23f,149.73f),P(-1153.14f,215.61f),9.37f,2.97f,.11f);
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            Driveways((a,b,w,ya,yb)=>deck.Span(Rotate(At(a,ya),MadridAngle),Rotate(At(b,yb),MadridAngle),w));
            return deck.Graded(origin);
        }
        void RoadDeck(Vector3 a,Vector3 b,float w,float ya,float yb){
            var ax=(b-a).normalized;var lateral=Left(ax);var u=lateral*(w*.5f);
            var p=At(a,ya);var q=At(b,yb);
            Roof(p-u,q-u,q+u,p+u,Road,Stone);
            Quad(p-u-U*.89f,q-u-U*.89f,q+u-U*.89f,p+u-U*.89f,Concrete,Stone);
            for(int s=-1;s<=1;s+=2){
                var v=u*s;
                Rod(p+v-U*.22f,q+v-U*.22f,.561f,Seam,4);
                if(near)Rod(p+v+U*.59f,q+v+U*.59f,.088f,Light,5);
                if(!near)continue;
                int m=Mathf.CeilToInt((b-a).magnitude/6.33f);
                for(int i=0;i<m;i++){
                    var r=Vector3.Lerp(p,q,(i+.4f)/m)+v;
                    Rod(r-U*.27f,r+U*.62f,.088f,Alloy,4);
                }
            }
            int n=Mathf.CeilToInt((b-a).magnitude/19.7f);
            for(int j=0;j<n;j++){
                float t=(j+.5f)/n;var v=Vector3.Lerp(p,q,t);
                var foot=P(v.x,v.z)-U*1.47f;
                if(v.y>1.01f){
                    Rod(foot,v-U*.52f,.83f,Concrete,near?8:4);
                    Rod(v-u*.77f-U*1.07f,v+u*.77f-U*1.07f,.482f,Light,4);
                }
                if(near){
                    var g=Vector3.Lerp(p,q,t-.16f/n)+U*.048f;
                    var h=Vector3.Lerp(p,q,t+.16f/n)+U*.048f;
                    Roof(g-lateral*.11f,h-lateral*.11f,h+lateral*.11f,g+lateral*.11f,Studio,Paint);
                }
            }
        }
        // Each parking block has its own rounded return ramp and two
        // open square light wells. The planted roofs stop at their rims.
        void Garage(float z,int index){
            float x=-1234.72f,d=index==0?114.31f:110.43f;
            const int green=0x777c57;
            Box(77.48f,d-1.63f,-2.35f,3.14f,Concrete,Stone,x,z);
            if(!near)Box(76.71f,d-1.96f,3.03f,17.27f,Slate,Wall,x,z);
            for(int j=1;j<=5;j++){
                float h=3.14f+j*2.88f;
                if(j<5&&near)Box(79.1f,d,h-.47f,h,Seam,Stone,x,z);
                if(j==5){
                    for(int s=-1;s<=1;s+=2){
                        Box(34.41f,d,h-.74f,h,green,Metal,x+22.29f*s,z);
                        float end=d*.25f-14.24f;
                        Box(10.17f,end*2,h-.71f,h-.012f,green,Metal,x,z+s*(d*.5f-end));
                    }
                    Box(10.17f,36.12f,h-.69f,h-.016f,green,Metal,x,z);
                }
                if(!near)continue;
                for(int s=-1;s<=1;s+=2){
                    float px=x+s*39.48f;
                    Skin(P(px,z+s*(d*.5f)),P(px,z-s*(d*.5f)),h-1.11f,h-.45f,Alloy,Metal);
                    if(j>1)continue;
                    for(int k=-5;k<=5;k++)
                        Rod(V(px-s*1.35f,3.1f,z+k*10.13f),V(px-s*1.35f,17.23f,z+k*10.13f),.391f,Light,6);
                }
            }
            // The external return takes a half-turn, tangent, half-turn.
            float mid=-1293.76f;
            int steps=near?14:7;
            for(int s=-1;s<=1;s+=2){
                float center=z+s*20.67f;
                Gallery(P(-1271.58f,center),P(-1285.25f,center),8.11f,6.41f,9.58f);
                for(int i=0;i<steps;i++){
                    float a=i*Mathf.PI/steps,b=(i+1)*Mathf.PI/steps;
                    Vector3 Point(float t,float radius,float y)=>V(mid+radius*Mathf.Cos(t),y,center+s*radius*Mathf.Sin(t));
                    var p=Point(a,11.96f,17.31f);var q=Point(b,11.96f,17.31f);
                    var u=Point(a,5.42f,17.31f);var v=Point(b,5.42f,17.31f);
                    Roof(p,q,v,u,Road,Stone);
                    var l=P(p.x,p.z);var r=P(q.x,q.z);
                    Skin(s>0?r:l,s>0?l:r,-1.37f,17.32f,Concrete,Stone);
                    Skin(s>0?P(u.x,u.z):P(v.x,v.z),s>0?P(v.x,v.z):P(u.x,u.z),-1.37f,17.32f,Slate,Metal);
                    if(near)for(int j=0;j<5;j++){
                        float y=4.96f+j*3.08f;
                        Rod(Point(a,12.04f,y),Point(b,12.04f,y),.27f,Light,4);
                    }
                }
                Box(6.54f,41.39f,-1.76f,17.26f,Road,Stone,mid+s*8.69f,z);
                if(near)for(int j=0;j<5;j++){
                    float y=4.96f+j*3.08f;
                    Rod(V(mid+s*12.04f,y,z-20.67f),V(mid+s*12.04f,y,z+20.67f),.27f,Light,4);
                }
            }
        }
        void Controllers(){
            var pos=origin;float angle=yaw;
            Body(Control,5.48f,0x7e855d,Slate,true,2.21f);
            origin=pos+Rotate(P(925.57f,-129.43f),angle);yaw=angle+.683f;
            // Elliptical campus with a sunken rectangular central court.
            Box(42.06f,12.74f,5.4f,5.88f,Slate,Metal,-28.51f,0);
            for(int s=-1;s<=1;s+=2){
                Box(44.02f,1.56f,5.43f,6.09f,Light,Stone,-28.39f,s*6.69f);
                if(near)for(int i=0;i<6;i++)Box(1.04f,9.2f,5.41f,5.77f,Light,Stone,-47.65f+i*7.1f,s*11.51f);
            }
            if(near)for(int i=0;i<6;i++)Box(.59f,12.34f,5.82f,6.12f,Seam,Metal,-46.59f+i*7.14f,0);
            int n=near?48:24;
            Drum(n,6.92f,4.02f,5.37f,7.94f,Light,Stone);
            Drum(n,3.49f,3.22f,7.83f,49.56f,Deep,Wall);
            // Three light concrete piers spread at the crown. Recessed
            // glazing shows through between the piers and along the lift.
            for(int i=0;i<3;i++){
                float theta=.42f+i*2.0943951f;
                Vector3[] Arc(float h,float inner,float outer,float sweep){
                    return new[]{Polar(inner,h,theta+sweep),Polar(outer,h,theta+sweep),
                        Polar(outer,h,theta-sweep),Polar(inner,h,theta-sweep)};
                }
                var a=Arc(5.97f,2.61f,4.21f,.766f);
                var b=Arc(33.27f,2.58f,4.01f,.728f);
                var c=Arc(39.84f,2.45f,4.74f,.644f);
                var d=Arc(45.61f,2.16f,6.42f,.516f);
                var e=Arc(49.81f,1.48f,8.51f,.437f);
                Loft(a,b,OldWhite,Stone,false);
                Loft(b,c,OldWhite,Stone,false);
                Loft(c,d,OldWhite,Stone,false);
                Loft(d,e,OldWhite,Stone);
            }
            // Rounded equipment ring with louvred underside and a continuous
            // recessed strip of small windows, below the octagonal fanal.
            Drum(n,7.87f,11.11f,49.37f,51.86f,Slate,Metal);
            for(int i=0;i<(near?5:3);i++){
                float r=7.97f+i*(near?.72f:1.32f),y=49.31f+i*(near?.51f:.93f);
                Drum(n,r,r+.28f,y,y+.21f,Light,Metal);
            }
            Drum(n,11.03f,12.76f,51.82f,53.18f,Seam,Metal);
            Drum(n,12.76f,14.02f,53.18f,55.56f,Light,Metal);
            Drum(n,13.92f,14.11f,55.56f,56.63f,Deep,Window);
            Drum(n,14.31f,14.68f,56.6f,58.21f,Light,Metal);
            Drum(n,14.68f,14.17f,58.21f,60.06f,Seam,Metal);
            Drum(n,14.17f,11.19f,60.06f,60.57f,Light,Metal);
            Drum(n,10.66f,10.83f,60.56f,61.71f,Alloy,Metal);
            Drum(n,10.83f,7.72f,61.71f,62.51f,Light,Metal);
            Drum(8,7.22f,7.63f,62.49f,63.57f,Alloy,Rib);
            Drum(8,7.62f,8.83f,63.55f,67.61f,0x2b465c,Window);
            Drum(8,9.04f,9.04f,67.58f,68.34f,Light,Metal);
            Drum(8,9.05f,7.24f,68.32f,68.74f,Alloy,Metal);
            if(near){
                for(int i=0;i<8;i++){
                    float a=i*Mathf.PI*.25f,b=(i+1)*Mathf.PI*.25f;
                    var p=Polar(7.68f,63.54f,a);var q=Polar(8.91f,67.72f,a);
                    Rod(p,q,.139f,Light,5);
                    for(int j=1;j<3;j++)
                        Rod(Vector3.Lerp(p,Polar(7.68f,63.54f,b),j/3f),Vector3.Lerp(q,Polar(8.91f,67.72f,b),j/3f),.072f,Seam,4);
                    Rails(Polar(8.39f,0,a),Polar(8.39f,0,b),68.51f,Alloy,true);
                    Rod(Polar(10.69f,60.18f,a),Polar(10.69f,62.13f,a),.112f,Slate,5);
                    Rod(Polar(6.71f,68.61f,a),Polar(6.71f,70.35f,a),.076f,Alloy,5);
                }
                for(int i=0;i<n;i++){
                    float a=i*Mathf.PI*2/n;
                    Rod(Polar(14.07f,55.46f,a),Polar(14.19f,56.71f,a),i%6==0?.352f:.087f,Light,5);
                    Rails(Polar(10.58f,0,a),Polar(10.58f,0,a+Mathf.PI*2/n),61.68f,Alloy,true);
                }
                for(int j=-1;j<=1;j+=2)Rod(V(j*2.19f,68.68f,0),V(j*2.19f,70.84f,0),.097f,Slate,5);
                Rod(V(-4.25f,70.75f,0),V(4.25f,70.75f,0),.217f,Light,8);
            }
            Drum(8,.18f,.09f,68.63f,72,Slate,Metal,0,1.1f);
            // Small T4S apron controller and its dedicated access spur.
            origin=pos+Rotate(P(1106.59f,346.78f),angle);yaw=angle+MadridAngle;
            Gallery(P(-40.78f,-13.73f),P(-2.28f,-13.73f),4.52f,5.19f,9.36f);
            Gallery(P(-2.19f,-14.55f),P(-2.19f,1.17f),4.76f,5.18f,9.29f);
            Drum(12,3.68f,2.94f,-2.68f,20.31f,Light,Stone);
            Drum(12,2.94f,6.11f,20.3f,22.31f,Alloy,Metal);
            Drum(8,6.37f,6.37f,22.24f,23.16f,Seam,Metal);
            Drum(8,5.04f,6.06f,23.14f,26.51f,Deep,Window);
            Drum(8,6.49f,6.26f,26.46f,27.28f,Light,Metal);
            Drum(8,3.07f,2.94f,27.27f,28.09f,Alloy,Metal);
            if(near)for(int i=0;i<8;i++){
                float a=i*Mathf.PI*.25f;
                Rod(Polar(5.12f,23.04f,a),Polar(6.14f,26.54f,a),.145f,Light,5);
            }
            origin=pos;yaw=angle;
        }
        // w27836635. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Satellite=new Plan(8,8,new int[]{
            108195, 64277, 108405, 23207, 115445, 23237, 115515, 9567, 108565, 9527, 108765, -30643, 101695, -30683,
            101215, 64237
        },new int[]{
            4, 2, 3, 4, 5, 6, 1, 7, 0, 2, 4, 1, 7, 1, 6, 1, 4, 6
        });
        // w287773823. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Pavilion=new Plan(24,24,new int[]{
            -57838, 85867, -56698, 85847, -56518, 86197, -56258, 86537, -55858, 86797, -55448, 86887, -55108, 86837,
            -54708, 86627, -54338, 86207, -54188, 85847, -52758, 85847, -52758, 87457, -51348, 87437, -51308, 77717,
            -52808, 77677, -52808, 79927, -54198, 79907, -54288, 79477, -54728, 78877, -55368, 78667, -55968, 78767,
            -56468, 79197, -56768, 79747, -57838, 79767
        },new int[]{
            4, 7, 3, 6, 4, 5, 4, 6, 7, 2, 8, 9, 10, 11, 12, 15, 13, 14, 19, 17, 18, 21, 19, 20, 16, 21, 22, 1, 23, 0, 3,
            7, 2, 2, 7, 8, 15, 12, 13, 19, 21, 17, 23, 1, 22, 2, 9, 1, 12, 15, 10, 17, 21, 16, 9, 10, 15, 22, 1, 16, 16,
            9, 15, 9, 16, 1
        });
        // w8031397. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Terminal=new Plan(253,253,new int[]{
            -109598, -5657, -109618, -177, -95458, -157, -95578, 9053, -95578, 39863, -94798, 39863, -94778, 41223,
            -99068, 41193, -99068, 41983, -93968, 41993, -93978, 41413, -94378, 41413, -94368, 39863, -89888, 39863,
            -89878, 41433, -90228, 41423, -90248, 42013, -79098, 42053, -79108, 41303, -89468, 41233, -89488, 39863,
            -88438, 39863, -88438, 35283, -86818, 35293, -86828, 36013, -86468, 36013, -86448, 34093, -86818, 34093,
            -86818, 34863, -88438, 34863, -88438, 31383, -86798, 31393, -86798, 32123, -86458, 32113, -86448, 30233,
            -86808, 30233, -86818, 30943, -88438, 30963, -88438, 24783, -86778, 24793, -86768, 25493, -86428, 25493,
            -86418, 23603, -86758, 23603, -86778, 24343, -88438, 24343, -88438, 18743, -86738, 18763, -86748, 19473,
            -86428, 19483, -86408, 17603, -86738, 17613, -86738, 18343, -88438, 18343, -88438, 13653, -86728, 13653,
            -86738, 14383, -86388, 14393, -86388, 12503, -86728, 12493, -86738, 13243, -88438, 13233, -88438, 10063,
            -86708, 10063, -86718, 10793, -86338, 10793, -86328, 8893, -86718, 8893, -86718, 9623, -88438, 9613, -88438,
            2863, -86678, 2843, -86688, 3563, -86318, 3573, -86318, 1673, -86678, 1683, -86688, 2413, -88438, 2413,
            -88438, -1367, -86678, -1357, -86668, -627, -86308, -617, -86308, -2527, -86658, -2527, -86678, -1787, -88438,
            -1817, -88438, -5857, -86638, -5867, -86628, -5137, -86298, -5137, -86298, -7017, -86638, -7017, -86648,
            -6297, -88438, -6327, -88438, -10067, -86628, -10067, -86638, -9357, -86288, -9337, -86288, -11247, -86628,
            -11247, -86628, -10497, -88438, -10507, -88438, -13677, -86608, -13677, -86608, -12947, -86288, -12947,
            -86278, -14847, -86618, -14837, -86628, -14117, -88438, -14137, -88438, -22377, -86568, -22377, -86568,
            -21657, -86218, -21657, -86198, -23527, -86568, -23527, -86568, -22827, -88438, -22827, -88438, -26597,
            -86548, -26587, -86538, -25877, -86178, -25867, -86168, -27777, -86528, -27787, -86528, -27037, -88438,
            -27037, -88438, -31107, -86518, -31097, -86528, -30387, -86178, -30387, -86168, -32287, -86508, -32267,
            -86518, -31527, -88438, -31557, -88438, -35307, -86508, -35297, -86508, -34587, -86158, -34587, -86138,
            -36467, -86498, -36467, -86508, -35747, -88438, -35737, -88438, -41017, -86468, -41007, -86478, -40287,
            -86138, -40287, -86118, -42177, -86468, -42167, -86478, -41447, -88438, -41467, -88438, -49117, -86438,
            -49117, -86428, -48407, -86058, -48407, -86048, -50287, -86438, -50287, -86438, -49557, -88438, -49557,
            -88438, -53627, -86438, -53617, -86428, -52907, -86048, -52907, -86048, -54807, -86428, -54807, -86448,
            -54077, -88438, -54097, -88438, -59297, -86388, -59297, -86398, -58607, -86038, -58607, -86038, -60477,
            -86398, -60477, -86398, -59777, -88438, -59777, -88438, -71037, -86348, -71047, -86348, -70327, -86028,
            -70337, -86028, -72217, -86368, -72207, -86368, -71497, -88438, -71487, -88438, -77057, -95128, -77057,
            -95128, -75427, -96908, -75457, -96888, -76147, -97248, -76147, -97258, -74277, -96898, -74277, -96898,
            -74997, -95128, -74967, -95128, -71207, -96898, -71207, -96908, -71967, -97248, -71967, -97268, -70067,
            -96918, -70077, -96908, -70787, -95128, -70777, -95128, -66727, -96908, -66727, -96908, -67447, -97278,
            -67467, -97288, -65567, -96938, -65557, -96918, -66297, -95128, -66267, -95128, -62497, -96958, -62517,
            -96948, -63217, -97288, -63227, -97298, -61367, -96958, -61357, -96958, -62077, -95128, -62057, -95128,
            -57717, -96958, -57697, -96958, -58437, -97318, -58437, -97338, -56567, -96968, -56557, -96958, -57287,
            -95128, -57267, -95128, -53487, -96978, -53507, -96978, -54217, -97338, -54217, -97328, -52337, -96968,
            -52337, -96978, -53077, -95128, -53077, -95128, -48967, -96988, -48987, -96998, -49717, -97358, -49717,
            -97368, -47857, -97008, -47847, -96998, -48577, -95128, -48547, -95128, -45987, -97018, -45987, -97018,
            -46737, -97368, -46737, -97378, -44847, -97018, -44847, -97018, -45557, -95128, -45537, -95108, -37327,
            -109758, -37487, -109758, -32037, -116598, -32217, -116698, -5717
        },new int[]{
            0, 1, 2, 30, 4, 5, 6, 7, 8, 11, 9, 10, 14, 15, 16, 19, 17, 18, 20, 21, 22, 23, 24, 25, 28, 26, 27, 31, 32, 33,
            36, 34, 35, 39, 40, 41, 44, 42, 43, 47, 48, 49, 52, 50, 51, 55, 56, 57, 60, 58, 59, 63, 64, 65, 68, 66, 67,
            71, 72, 73, 76, 74, 75, 79, 80, 81, 84, 82, 83, 87, 88, 89, 92, 90, 91, 95, 96, 97, 100, 98, 99, 103, 104,
            105, 108, 106, 107, 111, 112, 113, 116, 114, 115, 119, 120, 121, 124, 122, 123, 127, 128, 129, 132, 130, 131,
            135, 136, 137, 140, 138, 139, 143, 144, 145, 148, 146, 147, 151, 152, 153, 156, 154, 155, 159, 160, 161, 164,
            162, 163, 167, 168, 169, 172, 170, 171, 175, 176, 177, 180, 178, 179, 184, 182, 183, 185, 186, 187, 190, 188,
            189, 193, 194, 195, 198, 196, 197, 201, 202, 203, 206, 204, 205, 209, 210, 211, 214, 212, 213, 217, 218, 219,
            222, 220, 221, 225, 226, 227, 230, 228, 229, 233, 234, 235, 238, 236, 237, 241, 242, 243, 246, 244, 245, 248,
            249, 250, 250, 251, 252, 6, 12, 5, 6, 9, 11, 19, 16, 17, 26, 28, 25, 34, 31, 33, 44, 41, 42, 47, 50, 52, 58,
            55, 57, 66, 63, 65, 74, 71, 73, 82, 79, 81, 90, 87, 89, 98, 100, 97, 106, 103, 105, 111, 114, 116, 122, 124,
            121, 132, 129, 130, 138, 135, 137, 146, 143, 145, 154, 156, 153, 162, 159, 161, 170, 167, 169, 178, 175, 177,
            191, 182, 184, 188, 185, 187, 196, 198, 195, 206, 203, 204, 209, 212, 214, 220, 217, 219, 228, 230, 227, 236,
            238, 235, 241, 244, 246, 0, 250, 252, 9, 6, 8, 16, 19, 14, 23, 25, 28, 34, 36, 31, 41, 44, 39, 50, 47, 49, 58,
            60, 55, 66, 68, 63, 74, 76, 71, 82, 84, 79, 90, 92, 87, 95, 97, 100, 106, 108, 103, 114, 111, 113, 119, 121,
            124, 129, 132, 127, 138, 140, 135, 146, 148, 143, 151, 153, 156, 162, 164, 159, 170, 172, 167, 178, 180, 175,
            188, 190, 185, 193, 195, 198, 203, 206, 201, 212, 209, 211, 220, 222, 217, 225, 227, 230, 233, 235, 238, 244,
            241, 243, 110, 250, 0, 12, 6, 11, 13, 14, 19, 22, 23, 28, 30, 31, 36, 38, 39, 44, 46, 47, 52, 54, 55, 60, 62,
            63, 68, 70, 71, 76, 78, 79, 84, 86, 87, 92, 94, 95, 100, 102, 103, 108, 110, 111, 116, 125, 119, 124, 126,
            127, 132, 134, 135, 140, 142, 143, 148, 150, 151, 156, 158, 159, 164, 166, 167, 172, 174, 175, 180, 184, 185,
            190, 199, 193, 198, 207, 201, 206, 208, 209, 214, 216, 217, 222, 224, 225, 230, 232, 233, 238, 240, 241, 246,
            101, 0, 2, 29, 12, 22, 13, 19, 20, 22, 28, 29, 30, 36, 37, 38, 44, 45, 46, 52, 53, 54, 60, 61, 62, 68, 69, 70,
            76, 77, 78, 84, 85, 86, 92, 93, 94, 100, 101, 102, 108, 109, 110, 116, 117, 119, 125, 118, 126, 132, 133, 134,
            140, 141, 142, 148, 149, 150, 156, 157, 158, 164, 165, 166, 172, 173, 174, 180, 181, 184, 190, 191, 193, 199,
            192, 201, 207, 200, 208, 214, 215, 216, 222, 223, 224, 230, 231, 232, 238, 239, 240, 246, 247, 12, 29, 5, 13,
            20, 22, 182, 191, 181, 85, 2, 78, 30, 5, 29, 12, 13, 22, 192, 181, 191, 86, 2, 85, 4, 30, 37, 181, 192, 174,
            93, 2, 86, 4, 37, 38, 199, 174, 192, 94, 2, 93, 45, 4, 38, 200, 174, 199, 101, 2, 94, 4, 45, 3, 207, 174, 200,
            0, 101, 102, 46, 3, 45, 174, 207, 173, 0, 102, 109, 53, 3, 46, 208, 173, 207, 0, 109, 110, 54, 3, 53, 215,
            173, 208, 250, 110, 117, 61, 3, 54, 216, 173, 215, 118, 250, 117, 62, 3, 61, 173, 216, 166, 125, 250, 118, 69,
            3, 62, 223, 166, 216, 250, 125, 248, 70, 3, 69, 166, 223, 165, 126, 248, 125, 3, 70, 2, 224, 165, 223, 133,
            248, 126, 77, 2, 70, 165, 224, 158, 134, 248, 133, 78, 2, 77, 231, 158, 224, 141, 248, 134, 158, 231, 157,
            142, 248, 141, 232, 157, 231, 149, 248, 142, 157, 232, 150, 248, 149, 247, 239, 150, 232, 150, 247, 149, 240,
            150, 239, 247, 150, 240
        });
        // w205769733. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Control=new Plan(45,45,new int[]{
            91280, -9960, 91765, -9775, 92205, -9700, 92695, -9665, 93215, -9710, 93795, -9865, 94235, -10135, 94655,
            -10485, 95090, -10910, 95345, -11310, 95540, -11720, 95720, -12155, 95800, -12650, 95800, -13235, 95650,
            -14000, 95340, -14655, 94915, -15240, 92675, -17115, 92180, -16480, 90685, -17730, 90410, -17430, 89735,
            -18020, 90505, -18915, 89830, -19355, 89300, -19560, 88775, -19645, 88135, -19670, 87540, -19560, 86925,
            -19330, 86395, -19000, 86085, -18715, 85825, -18425, 85550, -17995, 85285, -17495, 85130, -16970, 85090,
            -16490, 85125, -15905, 85295, -15315, 85525, -14855, 85765, -14445, 86065, -14070, 88625, -11945, 89170,
            -12585, 90545, -11425, 90020, -10845
        },new int[]{
            43, 1, 2, 43, 3, 4, 4, 5, 6, 9, 7, 8, 43, 9, 10, 10, 11, 12, 43, 14, 15, 43, 15, 16, 16, 17, 18, 18, 19, 20,
            21, 22, 23, 21, 24, 25, 21, 26, 27, 21, 28, 29, 21, 31, 32, 21, 33, 35, 33, 34, 35, 21, 36, 37, 21, 39, 40,
            42, 40, 41, 43, 44, 0, 3, 43, 2, 43, 6, 7, 43, 12, 13, 14, 43, 13, 24, 21, 23, 28, 21, 27, 36, 21, 35, 21, 37,
            38, 39, 21, 38, 1, 43, 0, 12, 43, 10, 43, 16, 18, 26, 21, 25, 33, 21, 32, 20, 42, 18, 6, 43, 4, 9, 43, 7, 30,
            21, 29, 31, 21, 30, 43, 18, 42, 21, 40, 20, 42, 20, 40
        });
        // w1058537191. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Cab=new Plan(24,24,new int[]{
            91225, -12325, 91420, -12000, 91690, -11745, 92020, -11565, 92385, -11470, 92760, -11475, 93125, -11575,
            93475, -11785, 93750, -12085, 93940, -12445, 94015, -12845, 93980, -13250, 93835, -13635, 93590, -13960,
            93300, -14185, 92960, -14330, 92600, -14385, 92235, -14350, 91890, -14225, 91585, -14020, 91345, -13745,
            91180, -13415, 91100, -13055, 91115, -12680
        },new int[]{
            0, 1, 2, 5, 3, 4, 8, 5, 6, 6, 7, 8, 8, 9, 10, 13, 11, 12, 15, 13, 14, 11, 15, 16, 16, 17, 18, 18, 19, 20, 0,
            21, 22, 22, 23, 0, 3, 0, 2, 3, 8, 0, 11, 8, 10, 15, 11, 13, 21, 18, 20, 18, 21, 0, 8, 3, 5, 11, 16, 8, 18, 0,
            16, 0, 8, 16
        });
        // w205800925. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan Apron=new Plan(8,8,new int[]{
            111260, 34965, 111260, 34445, 110960, 34085, 110370, 34095, 110065, 34380, 110075, 34920, 110370, 35280,
            110900, 35280
        },new int[]{
            3, 1, 2, 5, 3, 4, 7, 5, 6, 1, 7, 0, 3, 5, 1, 7, 1, 5
        });
        // w1216841585. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkingA=new Plan(25,25,new int[]{
            -119210, -40995, -119260, -46770, -119230, -52605, -127280, -52640, -127300, -48955, -128270, -48960, -128665,
            -49265, -129065, -49415, -129555, -49445, -129885, -49265, -130170, -49030, -130450, -48485, -130470, -44555,
            -130390, -44290, -130250, -43990, -130085, -43785, -129835, -43610, -129505, -43500, -129185, -43465, -128845,
            -43535, -128580, -43690, -128370, -43990, -127290, -43965, -127255, -41045, -120895, -41030
        },new int[]{
            4, 2, 3, 9, 6, 7, 7, 8, 9, 6, 10, 11, 21, 12, 13, 16, 14, 15, 14, 16, 17, 21, 18, 19, 19, 20, 21, 22, 23, 24,
            24, 0, 1, 2, 4, 1, 10, 6, 9, 5, 11, 12, 21, 14, 17, 18, 21, 17, 22, 24, 1, 21, 5, 12, 6, 11, 5, 14, 21, 13, 4,
            22, 1, 5, 21, 4, 4, 21, 22
        });
        // w1216841586. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkingB=new Plan(24,24,new int[]{
            -119210, -40995, -120895, -41030, -127255, -41045, -127285, -37670, -128320, -37725, -128715, -38030, -129110,
            -38175, -129600, -38205, -129930, -38030, -130215, -37795, -130500, -37245, -130515, -33315, -130440, -33050,
            -130300, -32755, -130130, -32550, -129880, -32370, -129550, -32265, -129230, -32230, -128890, -32295, -128625,
            -32455, -128415, -32750, -127335, -32730, -127370, -29920, -119340, -29895
        },new int[]{
            3, 1, 2, 9, 6, 8, 6, 7, 8, 5, 10, 4, 20, 11, 12, 16, 13, 14, 14, 15, 16, 20, 17, 18, 18, 19, 20, 21, 22, 23,
            1, 23, 0, 6, 9, 5, 4, 10, 11, 20, 13, 16, 17, 20, 16, 1, 3, 23, 10, 5, 9, 13, 20, 12, 21, 23, 3, 20, 4, 11, 3,
            20, 21, 4, 20, 3
        });
        // w1216841590. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkingC=new Plan(20,20,new int[]{
            -119340, -29895, -127370, -29920, -127395, -26480, -128365, -26490, -128760, -26790, -129160, -26940, -129645,
            -26970, -130180, -26660, -130545, -26010, -130560, -22080, -130445, -21705, -130180, -21310, -129930, -21135,
            -129280, -20995, -128940, -21060, -128670, -21215, -128460, -21515, -127400, -21530, -127420, -18630, -119385,
            -18665
        },new int[]{
            0, 1, 2, 8, 5, 7, 5, 6, 7, 3, 8, 9, 12, 10, 11, 14, 16, 13, 16, 14, 15, 17, 18, 19, 19, 0, 2, 5, 8, 4, 10, 16,
            9, 13, 16, 12, 17, 19, 2, 4, 8, 3, 10, 12, 16, 3, 17, 2, 16, 3, 9, 17, 3, 16
        });
        // w1216841595. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkingD=new Plan(26,26,new int[]{
            -123485, -7610, -119400, -7580, -119385, -18665, -127420, -18630, -127405, -15330, -128285, -15330, -128550,
            -15610, -128845, -15755, -129210, -15810, -129545, -15775, -129960, -15575, -130380, -15125, -130485, -14785,
            -130505, -11255, -130450, -10930, -130315, -10680, -130125, -10485, -129870, -10310, -129540, -10200, -129225,
            -10170, -128880, -10235, -128615, -10390, -128405, -10690, -127460, -10665, -127470, -7965, -123465, -7970
        },new int[]{
            25, 1, 2, 2, 3, 4, 5, 6, 7, 10, 8, 9, 12, 10, 11, 22, 12, 13, 13, 14, 15, 22, 16, 17, 20, 22, 19, 22, 20, 21,
            23, 24, 25, 1, 25, 0, 8, 5, 7, 5, 10, 12, 16, 13, 15, 19, 22, 18, 4, 25, 2, 8, 10, 5, 22, 17, 18, 25, 4, 23,
            12, 22, 5, 16, 22, 13, 5, 23, 4, 23, 5, 22
        });
        // w1216841596. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkingE=new Plan(25,25,new int[]{
            -123475, -7205, -127485, -7235, -127500, -3855, -128535, -3915, -128965, -4290, -129370, -4375, -129830,
            -4345, -130225, -4170, -130520, -3800, -130720, -3280, -130695, 290, -130525, 725, -130300, 965, -129940,
            1170, -129495, 1260, -128930, 1130, -128675, 925, -128535, 765, -127545, 795, -127525, 3275, -123530, 3285,
            -123530, 3670, -119460, 3670, -119400, -7580, -123485, -7610
        },new int[]{
            0, 1, 2, 3, 4, 5, 8, 6, 7, 3, 8, 9, 12, 10, 11, 10, 13, 17, 16, 14, 15, 13, 10, 12, 18, 19, 20, 20, 21, 22, 0,
            23, 24, 8, 5, 6, 17, 9, 10, 14, 16, 13, 0, 20, 22, 23, 0, 22, 8, 3, 5, 17, 13, 16, 2, 20, 0, 9, 17, 3, 20, 2,
            18, 3, 17, 2, 18, 2, 17
        });
        // w1216841597. Local centimetres. Plan data © OpenStreetMap contributors.
        static readonly Plan ParkingF=new Plan(24,24,new int[]{
            -123530, 4030, -127460, 4025, -127475, 7400, -128510, 7340, -128940, 6965, -129345, 6880, -129805, 6910,
            -130200, 7090, -130495, 7455, -130700, 7975, -130670, 11545, -130500, 11980, -130275, 12220, -129915, 12425,
            -129470, 12515, -128905, 12385, -128650, 12180, -128510, 12020, -127545, 12080, -127550, 14920, -123505,
            14925, -119475, 15055, -119460, 3670, -123530, 3670
        },new int[]{
            0, 1, 2, 3, 4, 5, 8, 6, 7, 3, 8, 9, 12, 10, 11, 10, 13, 17, 16, 14, 15, 13, 10, 12, 18, 19, 20, 0, 21, 22, 22,
            23, 0, 6, 8, 5, 17, 9, 10, 14, 16, 13, 21, 0, 20, 20, 0, 2, 5, 8, 3, 17, 13, 16, 20, 2, 18, 9, 17, 3, 18, 2,
            17, 3, 17, 2
        });
        static readonly Plan[] Footprints={
            Satellite, Pavilion, Terminal, Control, Cab, Apron, ParkingA, ParkingB, ParkingC, ParkingD, ParkingE, ParkingF
        };
    }
}
