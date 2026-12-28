using UnityEngine;

namespace ReCivil
{
    // Kennedy Space Center, Shuttle Landing Facility. Local +Z runs from
    // threshold 15 to threshold 33. Negative X is the SLF apron side.
    // Survey attribution and the historical lighting profile are in docs/shuttle-landing.md.
    public sealed class ShuttleLanding : Form
    {
        const float Foot=.3048f, Overrun=1000*Foot, Shoulder=50*Foot;
        const int Ink=0x292c30, Bone=0xf0eee5, Chrome=0xa5afb3, Coal=0x3b4649;
        const int Sun=0xe8b23a, Frame=0x889698, Grate=0x667276, WhitePaint=0xd4d9d7;
        const int Clad=0xc9cdcf, Light=0xfff6dd, Alga=0x536c73, Fog=0x7d8586, Road=0x515557;
        const int Red=0xff3725, Green=0x61ff90, Signal=0xffa128;
        static readonly int[] Both={-1,1};
        readonly bool near;
        readonly float end,edge;
        ShuttleLanding(Batch batch,float length,float width,bool detail,bool reverse)
            :base(batch,Vector3.zero,reverse?Mathf.PI:0)
        {
            near=detail;
            end=length*.5f;
            edge=width*.5f;
        }
        public static void Build(Batch batch,float length,float width,bool near,bool reverse)
        {
            var slf=new ShuttleLanding(batch,length,width,near,reverse);
            float seed=batch.Seed;
            slf.Pavement();
            slf.Taxi();
            slf.Grounds();
            slf.Guidance();
            batch.Seed=seed;
            batch.BuildingStart=batch.Triangles;
            slf.Campus();
            slf.Gantry();
            slf.Control();
        }

        static Vector3 Y(float y)=>V(0,y,0);
        void Tile(float x,float z,float w,float d,int colour,float y=0,int kind=0)
        {
            float a=x-w*.5f,b=x+w*.5f,c=z-d*.5f,f=z+d*.5f;
            Quad(V(a,y,c),V(a,y,f),V(b,y,f),V(b,y,c),colour,kind);
        }
        void Tape(Vector3 a,Vector3 b,float w,int col,int kind=0)
        {
            Vector3 v=V(b.z-a.z,0,a.x-b.x).normalized*(.5f*w);
            Quad(a-v,b-v,b+v,a+v,col,kind);
        }
        // Most stripes have contrasting edge paint because the concrete is pale.
        void Mark(float x,float z,float w,float d)
        {
            Tile(x,z,w+.51f,d+.51f,Ink,.027f);
            Tile(x,z,w,d,Bone,.042f);
        }
        void Pavement()
        {
            Box(edge*2,end*2+2*Overrun,-2,-.055f,0x696963,43);
            Tile(0,0,edge*2,end*2,0x9e9e96);
            // The central 8,500 ft is grooved for drainage. Vary the tone in
            // broad bands. Individual high-frequency grooves shimmer at speed.
            Tile(0,0,edge*2,8500*Foot,0x969790,.004f);
            if(near){
                for(int j=-5;j<=5;j++)
                    Tile(j*25*Foot,0,.068f,2*end,0x777870,.009f);
                for(int j=-249;j<=249;j++)
                    Tile(0,j*30*Foot,edge*2,.082f,0x787a73,.011f);
            }
            foreach(int s in Both){
                float missing=s<0?340*Foot:0;
                Tile(s*(edge+Shoulder*.5f),-missing*.5f,Shoulder,2*end-missing,0x666964);
                // A pair of shoulder lines delineates a vehicle lane.
                foreach(int k in Both)
                    Tile(s*(edge+Shoulder*.5f+k*12.5f*Foot),-missing*.5f,.25f,2*end-missing,Bone,.02f);
                Mark(s*edge*.5f,0,.54f,2*end);
                Tile(0,s*(end+Overrun*.5f),2*edge,Overrun,0x838480);
                Tile(0,s*(end+Overrun+310.896f),8*Foot,2040*Foot,Road);
                // Overruns carry broad black chevrons and narrower yellow arms.
                for(int i=0;i<8;i++){
                    float z=s*(end+3.2f+i*37.3f);
                    foreach(int t in Both){
                        Vector3 p=V(0,.022f,z),q=V(t*edge,.022f,z+s*23);
                        Vector3 h=V(0,0,s*4.15f);
                        if(s*t<0)Quad(p,q,q+h,p+h,Ink);
                        else Quad(p,p+h,q+h,q,Ink);
                        Vector3 a=p+V(0,.014f,11.5f*s),b=a+(q-p)*.5f;
                        if(s*t<0)Quad(a,b,b+h,a+h,Sun);
                        else Quad(a,a+h,b+h,b,Sun);
                    }
                }
                Mark(0,s*(end-1.18f),150*Foot,1.9f);
                foreach(int t in Both){
                    for(int j=0;j<6;j++)
                        Mark(t*(9.5f+10*j)*Foot,s*(end-95*Foot),7*Foot,150*Foot);
                    for(int j=1;j<=6;j++){
                        float station=500*j*Foot;
                        if(j==2){
                            Mark(t*65*Foot,s*(end-station-75*Foot),30*Foot,150*Foot);
                            continue;
                        }
                        int count=j==1?3:j<=4?2:1;
                        for(int k=0;k<count;k++)
                            Mark(t*(38.5f+12*k)*Foot,s*(end-station-37.5f*Foot),7*Foot,75*Foot);
                    }
                    // The black orbiter aiming pair sits outside the conventional bars.
                    Tile(t*75*Foot,s*(end-2600*Foot),40*Foot,200*Foot,Ink,.053f);
                }
                Numbers(s);
            }
            // Equal terminal white sections with black intermediate segments.
            float start=end-315*Foot;
            const float white=120*Foot;
            int n=Mathf.RoundToInt((2*start-white)/(195*Foot));
            float pitch=(2*start-white)/n;
            Tile(0,0,.96f,2*start,Ink,.024f);
            for(int j=0;j<=n;j++)Tile(0,-start+white*.5f+j*pitch,.91f,white,Bone,.043f);
        }

        // Chamfered runway lettering, drawn as pen strokes in the pilot's view.
        // The painted field is 60 ft deep and 40 ft or 55 ft wide.
        void Numbers(int s)
        {
            int dir=-s;
            float z=s*(end-240*Foot);
            for(int layer=0;layer<2;layer++){
                float y=.026f+layer*.022f;
                int ink=layer==0?Ink:Bone;
                float w=layer==0?2.47f:1.90f;
                void Pen(float x,float v,float a,float b){
                    Vector3 p=V(dir*x,y,z+dir*v),q=V(dir*a,y,z+dir*b),d=(q-p).normalized*w*.49f;
                    Tape(p-d,q+d,w,ink);
                }
                void Three(float x){
                    Pen(x-2.65f,8.19f,x+2.65f,8.19f);
                    Pen(x+2.65f,8.19f,x+2.65f,1.37f);
                    Pen(x+2.65f,1.37f,x+.86f,0);
                    Pen(x+.86f,0,x+2.65f,-1.37f);
                    Pen(x-1.85f,0,x+.91f,0);
                    Pen(x+2.65f,-1.37f,x+2.65f,-8.19f);
                    Pen(x+2.65f,-8.19f,x-2.65f,-8.19f);
                    Pen(x-2.65f,-8.19f,x-2.65f,-6.04f);
                }
                if(s>0){Three(-4.72f);Three(4.72f);}
                else{
                    Pen(-4.49f,-8.19f,-4.49f,8.19f);Pen(-5.58f,6.46f,-4.49f,8.19f);
                    Pen(5.17f,8.19f,-.23f,8.19f);Pen(-.23f,8.19f,-.23f,.44f);
                    Pen(-.23f,.44f,3.94f,.44f);Pen(3.94f,.44f,5.17f,-.8f);
                    Pen(5.17f,-.8f,5.17f,-8.19f);Pen(5.17f,-8.19f,-.23f,-8.19f);
                    Pen(-.23f,-8.19f,-.23f,-6.02f);
                }
            }
        }

        // Each centreline starts with its paved width. The spur at the southwest
        // end is the outgoing tow route, which continues beyond the model.
        static readonly float[][] Ways={
            new float[]{34,0,2197,-53,2243,-79,2266,-117,2300,-128,2307,-137,2311,-145,2314,
                        -155,2316,-162,2316.6f,-175,2315,-185,2313,-193,2311,-201,2306,-211,2298,-306,2213},
            new float[]{24,-117,2300,-186,2364,-351,2517,-480,2635,-516,2667,-610,2752},
            new float[]{23,-516,2667,-544,2634,-596,2571},
            new float[]{21,-545,2693,-537,2677,-534.7f,2658,-544,2634},
            new float[]{21,-544,2634,-523,2645,-503,2645,-488,2640,-480,2635},
            new float[]{20,-211,2298,-185,2325,-181,2334,-180,2344,-186,2364}
        };
        static Vector3 Point(float[] p,int j)=>V(p[1+2*j],0,p[2+2*j]);
        static Vector3 Outside(Vector3 d)=>V(d.z,0,-d.x).normalized;
        static Vector3 Offset(float[] p,int i,int last)
        {
            if(i==0)return Outside(Point(p,1)-Point(p,0));
            if(i==last)return Outside(Point(p,last)-Point(p,last-1));
            Vector3 a=Outside(Point(p,i)-Point(p,i-1)),b=Outside(Point(p,i+1)-Point(p,i));
            return (a+b)/Mathf.Max(.7f,1+Vector3.Dot(a,b));
        }

        // Six rectangles plus 14 + 5 + 2 + 3 + 4 + 4 centreline segments.
        // Rotation is a Unity local Y angle. The flat contact plane is exactly
        // y=0, identical to the caller's main deck. Coordinates are canonical.
        public const int TaxiCount=38;
        public static void TaxiPart(int i,float length,float width,out Vector3 centre,out Vector3 size,out float yawDegrees)
        {
            if(i<0 || i>=TaxiCount)throw new System.ArgumentOutOfRangeException("i");
            yawDegrees=0;
            const float y=-.225f;
            if(i<2){
                centre=V((i==0?-1:1)*(width+Shoulder)*.5f,y,0);
                size=V(Shoulder,.45f,length);
                return;
            }
            if(i<4){
                centre=V(0,y,(i==2?-1:1)*(length+Overrun)*.5f);
                size=V(width,.45f,Overrun);
                return;
            }
            if(i==4){
                centre=V(-389.7f,y,2164.4f);
                size=V(169,.45f,149.8f);
                return;
            }
            if(i==5){
                centre=V(-446.9f,y,2244);
                size=V(32,.45f,10.5f);
                return;
            }
            i-=6;
            foreach(var p in Ways){
                int n=(p.Length-3)/2;
                if(i>=n){i-=n;continue;}
                Vector3 a=Point(p,i),b=Point(p,i+1);
                centre=(a+b)*.5f+Y(y);
                size=V(p[0],.45f,(b-a).magnitude+2.25f);
                yawDegrees=Mathf.Atan2(b.x-a.x,b.z-a.z)*Mathf.Rad2Deg;
                return;
            }
            throw new System.InvalidOperationException("SLF taxi path table mismatch");
        }
        void Taxi()
        {
            Tile(-edge-.5f*Shoulder,end-170*Foot,Shoulder,340*Foot,0x85867e);
            Tile(-389.7f,2164.4f,169,149.8f,0xaaa79b,.016f);
            Tile(-446.9f,2244,32,10.5f,0x999890,.015f);
            if(near){
                for(int i=-10;i<=10;i++)Tile(-389.7f+7.5f*i,2164.4f,.061f,149.8f,0x797a73,.021f);
                for(int i=-8;i<=8;i++)Tile(-389.7f,2164.4f+8.8f*i,169,.075f,0x7a7d76,.022f);
            }
            for(int k=0;k<Ways.Length;k++){
                var p=Ways[k];
                int n=(p.Length-3)/2;
                for(int i=0;i<n;i++){
                    Vector3 a=Point(p,i),b=Point(p,i+1);
                    Vector3 u=Offset(p,i,n)*(p[0]*.5f),v=Offset(p,i+1,n)*(p[0]*.5f);
                    if(k>0||i>0){
                        float h=.007f+k*.0016f;
                        Quad(a-u+Y(h),b-v+Y(h),b+v+Y(h),a+u+Y(h),k==0?0x898982:0x9a9a91);
                    }else{
                        // Flared exit cut into the east shoulder.
                        m.Tri(World(V(-edge,.008f,2207)),World(b-v+Y(.008f)),World(V(-edge,.008f,2253)),0x898982);
                    }
                    Tape(a+Y(.061f),b+Y(.061f),.81f,Ink);
                    Tape(a+Y(.075f),b+Y(.075f),.37f,Sun);
                    if(!near)continue;
                    if(k==0 && i>0 || k==1 && i>1 || k==2 && i==1){
                        foreach(int side in Both){
                            Vector3 w=a+u*(side*.95f),q=b+v*(side*.95f);
                            Tape(w+Y(.031f),q+Y(.031f),.26f,Bone);
                            if(k!=0||i==1||i%3==0){
                                Vector3 d=a+u*side;
                                Tile(d.x,d.z,.55f,.55f,0x559bff,.17f,5);
                            }
                        }
                    }
                }
            }
            // Painted centre lines on the parking apron and its open shelter.
            float[][] paths={
                new float[]{0,-306,2213,-394.6f,2137.7f,-397.5f,2130.7f,-393.3f,2123,-383.7f,2118.6f,-331,2118.5f},
                new float[]{0,-394.6f,2137.7f,-404.1f,2136.2f,-418.7f,2139.1f,-432.7f,2147.4f,-443.7f,2162.1f,-448.8f,2195.9f,-446.9f,2248.4f}
            };
            foreach(var path in paths)
                for(int i=0;i<(path.Length-3)/2;i++){
                    Vector3 a=Point(path,i),b=Point(path,i+1);
                    Tape(a+Y(.045f),b+Y(.045f),.68f,Ink);
                    Tape(a+Y(.059f),b+Y(.059f),.34f,Sun);
                }
            // TTS H1 and H2 share the taxi spur into the RLV hangar.
            foreach(Vector3 c in new[]{V(-546.6f,.043f,2632.3f),V(-566.8f,.043f,2609.7f)}){
                Vector3 a=V(.672f,0,-.74f),d=V(.74f,0,.672f);
                for(int i=0;i<24;i++){
                    Vector3 v=Polar(8.85f,.028f,Mathf.PI*i/12),w=Polar(8.85f,.028f,Mathf.PI*(i+1)/12);
                    Tape(c+v,c+w,.57f,Bone);
                }
                foreach(int s in Both)Tape(c+a*(2*s)-d*2.8f+Y(.036f),c+a*(2*s)+d*2.8f+Y(.036f),.77f,Bone);
                Tape(c-a*2+Y(.038f),c+a*2+Y(.038f),.71f,Bone);
            }
            // At the ends, the shoulder lanes reconnect in a broad U turn.
            foreach(int s in Both){
                float x=s<0?53.34f:51.5f;
                for(int i=0;i<16;i++){
                    float a=Mathf.PI*i/16,b=Mathf.PI*(i+1)/16;
                    Vector3 p=V(x*Mathf.Cos(a),.019f,s*(end-9+6*Mathf.Sin(a)));
                    Vector3 q=V(x*Mathf.Cos(b),.019f,s*(end-9+6*Mathf.Sin(b)));
                    if(Mathf.Abs(p.x)>edge+1 && Mathf.Abs(q.x)>edge+1)
                        Tape(p,q,2.35f,Road);
                }
            }
        }

        // Service roads end at the scene boundary. They carry no aircraft
        // collider. The two bounded turnarounds are the short hangar fork and
        // the rounded pocket at the elbow of the southern tow route.
        void Grounds()
        {
            float[][] access={
                new float[]{6.2f,-706,2134,-569,2134,-545,2141,-510,2162,-474,2164},
                new float[]{5.8f,-355,2520,-519,2337,-525,2320,-528,2246,-547,2229,-553,2219,-555,2146,-561,2134},
                new float[]{4.6f,-538,2414,-497,2461,-494,2480,-500,2506,-496,2514,-488,2520,-437,2527,-421,2534,-394,2556},
                new float[]{4.8f,-476,2357,-670,2535},
                new float[]{4.6f,-500,2162,-522,2125,-522,2112,-516,2112},
                new float[]{4.4f,-464,2368,-476,2357,-488,2333,-461,2305},
                new float[]{4.4f,-547,2229,-542,2222,-542,2173,-538,2168,-529,2174,-529,2227,-535,2240},
                new float[]{5.3f,-690,2324,-664,2332,-641,2335,-519,2337},
                new float[]{5.2f,-394,0,-412,62,-410,93},
                new float[]{5.2f,-260,138,-283,145,-322,159,-372,150,-390,121,-410,93}
            };
            foreach(var p in access){
                int n=(p.Length-3)/2;
                for(int j=0;j<n;j++){
                    Vector3 a=Point(p,j),b=Point(p,j+1),d=(b-a).normalized*.74f;
                    Tape(a-d-Y(.018f),b+d-Y(.018f),p[0]+1.2f,0x858478);
                    Tape(a-d,b+d,p[0],Road);
                }
            }
            Tile(-532,2199,27,62,0x848580,.007f);
            Tile(-494,2114,44,37,0x96968e,.01f);
            Tile(-490,2211,31,39,0x91918c,.008f);
            Tile(-518,2202,24,56,0x9e9d94,.011f);
            if(near){
                for(int i=-5;i<=5;i++){
                    Tile(-534,2198+4.2f*i,7.6f,.17f,Bone,.024f);
                    Tile(-517,2198+4.2f*i,6.64f,.17f,Bone,.024f);
                }
                for(int i=0;i<5;i++)Box(1.48f,3.94f,0,1.58f,Chrome,40,-512,2101+i*5.75f);
            }
            // Large-radius returns between the tow road and gate to the RLV.
            Fillet(V(-306,0,2189),V(-306,0,2220),V(-274,0,2221),.012f);
            Fillet(V(-303,0,2239),V(-296,0,2224),V(-277,0,2220),.011f);
            Fillet(V(-61,0,2191),V(-61,0,2229),V(-89,0,2252),.013f);
            Fillet(V(-61,0,2289),V(-61,0,2272),V(-74,0,2285),.013f);
            Fillet(V(-568,0,2590),V(-592,0,2563),V(-617,0,2585),.012f);
            Fillet(V(-557,0,2596),V(-577,0,2574),V(-568,0,2558),.012f);
        }
        void Fillet(Vector3 a,Vector3 c,Vector3 b,float h)
        {
            a+=Y(h);b+=Y(h);c+=Y(h);
            if(Vector3.Cross(a-c,b-c).y<0){Vector3 t=a;a=b;b=t;}
            int n=near?10:4;
            Vector3 last=a;
            for(int k=1;k<=n;k++){
                float t=(float)k/n;
                Vector3 p=Vector3.Lerp(Vector3.Lerp(a,c,t),Vector3.Lerp(c,b,t),t);
                m.Tri(World(c),World(last),World(p),0x93938b);
                last=p;
            }
        }

        // A vertical aperture with a slight upward cant. Positive face points to
        // threshold 33. The two sides of one fixture can therefore show different colours.
        void Lens(int face,float x,float y,float z,float w,float h,int rgb,int style=5)
        {
            Vector3 u=V(face*w*.5f,0,0),t=V(0,h,-face*h*.42f),v=V(x,y,z);
            Quad(v-u,v+u,v+u+t,v-u+t,rgb,style);
        }
        void Guidance()
        {
            float saved=m.Seed;
            foreach(int s in Both){
                // SLF's 3,000 ft historical approach. Flashers advance from the
                // outermost bar towards the overrun twice per second.
                for(int i=0;i<20;i++){
                    float z=s*(end+(3000-i*100)*Foot);
                    if(near){
                        Box(6.9f,.21f,.46f,.62f,Chrome,41,0,z);
                        foreach(int k in Both)
                            Box(.14f,.14f,-2,.47f,Chrome,41,k*2.49f,z);
                    }
                    for(int j=-2;j<=2;j++){
                        if(near)Box(.52f,.42f,.61f,.98f,Coal,42,j*1.49f,z);
                        Lens(s,j*1.49f,.63f,z+s*.41f,.58f,.33f,Light);
                    }
                    m.Seed=i/20f;
                    Lens(s,0,1,z+s*.41f,.85f,.48f,0xf8fdff,46);
                    m.Seed=saved;
                }
                for(int j=-10;j<=10;j++)
                    Lens(s,j*1.52f,.06f,s*(end+Overrun),.56f,.11f,Light);
                for(int i=1;i<=8;i++){
                    float z=s*(end+100*i*Foot);
                    for(int j=-2;j<=2;j++)Lens(s,j*1.49f,.06f,z,.54f,.11f,Light);
                    foreach(int k in Both)
                        for(int j=0;j<3;j++)Lens(s,k*(9.35f+j*1.49f),.06f,z,.54f,.11f,Red);
                }
                // The 79 inset fixtures straddle both shoulders. A pilot crossing
                // the runway sees the red reverse face of the opposite threshold.
                for(int j=-39;j<=39;j++){
                    float x=j*(edge+45*Foot)/39;
                    Lens(s,x,.075f,s*(end+.18f),.67f,.12f,Green);
                    Lens(-s,x,.075f,s*(end-.18f),.67f,.12f,Red);
                }
                for(int i=1;i<=10;i++)
                    foreach(int k in Both)
                        for(int j=0;j<3;j++)
                            Lens(s,k*(8.3f+j*1.21f),.054f,s*(end-100*i*Foot),.52f,.135f,Light);
                // Bar-over-ball aid retained as an historic feature next to
                // the touchdown zone. The independent PAPI uses the FAA table.
                float side=s*(edge+22.87f);
                for(int i=0;i<24;i++){
                    float x=side+s*i*.46f;
                    Lens(s,x,.64f,s*(end-2500*Foot),.31f,.25f,Red);
                }
                for(int j=0;j<3;j++)Lens(s,side+s*(4.62f+j*.6f),.71f,s*(end-5),.46f,.31f,Light);
                if(near){
                    Box(11.62f,.49f,.48f,.93f,Coal,42,side+s*5.29f,s*(end-2500*Foot-.19f));
                    Box(2.2f,.46f,.56f,1.09f,Coal,42,side+s*5.22f,s*(end-5.19f));
                    foreach(int k in Both){
                        Box(.12f,.12f,-.8f,.57f,Chrome,41,side+s*5.29f+4.82f*k,s*(end-2500*Foot-.19f));
                        Box(.12f,.12f,-.8f,.6f,Chrome,41,side+s*5.22f+.87f*k,s*(end-5.19f));
                    }
                }
                foreach(int k in Both){
                    // Two four-lamp xenon trailers point along the landing path.
                    float x=10.6f*k,z=s*(end+1300*Foot);
                    Box(6.63f,2.42f,.52f,1.06f,Coal,41,x,z);
                    for(int j=0;j<4;j++){
                        float u=x+1.52f*(j-1.5f);
                        if(near){
                            Box(1.28f,1.54f,1.04f,2.19f,Chrome,41,u,z);
                            foreach(int wheel in Both)Box(.45f,.78f,-.14f,.86f,Ink,42,u,z+wheel*1.04f);
                        }
                        Lens(-s,u,1.21f,z-1.19f*s,1.02f,.86f,Light);
                    }
                }
            }
            // Nominal 50 ft spacing. Exclude both threshold rows. The final
            // 3,000 ft alternate white/red and finish solid red for 1,000 ft.
            for(int i=-149;i<=149;i++){
                float z=end*i/150;
                foreach(int s in Both){
                    float left=end+s*z;
                    int tone=left<1000*Foot || left<3000*Foot && i%2==0?Red:Light;
                    Lens(s,.59f,.058f,z+s*.063f,.46f,.115f,tone);
                }
            }
            for(int i=1;i<75;i++){
                float z=end*(i/37.5f-1);
                foreach(int k in Both){
                    if(k<0&&z>end-340*Foot)continue;
                    foreach(int s in Both)
                        Lens(s,k*(edge+.6f),.09f,z+.21f*s,.65f,.26f,end+s*z<2000*Foot?0xffbc47:Light);
                    if(near)Box(.42f,.32f,-.16f,.24f,Coal,41,k*(edge+.6f),z);
                }
            }
            for(int i=0;i<=15;i++){
                float z=end*(2*i/15f-1);
                foreach(int k in Both){
                    float x=k*(edge+27);
                    Box(2.42f,.35f,.23f,1.83f,Ink,42,x,z);
                    if(!near)continue;
                    foreach(int s in Both){
                        int n=s>0?i:15-i;
                        if(n>0)Sign(s,x,z,n);
                        Box(.1f,.11f,-.53f,.35f,Grate,41,x+s*.81f,z);
                    }
                }
            }
        }
        static readonly int[] Numerals={63,6,91,79,102,109,125,7,127,111};
        void Sign(int s,float x,float z,int count)
        {
            int n=count>9?2:1;
            for(int i=0;i<n;i++){
                int mask=Numerals[i==n-1?count%10:1];
                float centre=x-(i-(n-1)*.5f)*s*.86f;
                for(int j=0;j<7;j++){
                    if((mask&(1<<j))==0)continue;
                    bool h=j==0||j==3||j==6;
                    float dx=h?0:j<3?.26f:-.26f;
                    float dy=j==0?.53f:j==3?-.53f:j==6?0:j==1||j==5?.265f:-.265f;
                    Vector3 a=V(centre-dx*s,1.04f+dy,z+.192f*s);
                    Vector3 u=V(s*(h?.31f:.065f),0,0),v=Y(h?.064f:.25f);
                    Quad(a-u-v,a+u-v,a+u+v,a-u+v,Bone,5);
                }
            }
        }

        // HAER FL-8-11-J, pp. 27–29. Full-depth trusses, 30 ft square towers,
        // five access levels, personnel cages and a separate suspended slingback.
        void Member(Vector3 a,Vector3 b,float w,float h,int tint,int kind=41)
        {
            Vector3 d=(b-a).normalized;
            Vector3 u=Vector3.Cross(d,Mathf.Abs(d.y)>.995f?Vector3.right:Vector3.up).normalized;
            Vector3 v=Vector3.Cross(d,u)*(h*.5f);
            u*=w*.5f;
            Quad(a-u-v,a+u-v,b+u-v,b-u-v,tint,kind);
            Quad(a+u-v,a+u+v,b+u+v,b+u-v,tint,kind);
            Quad(a+u+v,a-u+v,b-u+v,b+u+v,tint,kind);
            Quad(a-u+v,a-u-v,b-u-v,b-u+v,tint,kind);
        }
        void Flange(Vector3 a,Vector3 b,float width,float height)
        {
            if(!near){Member(a,b,width,height,Frame);return;}
            Vector3 d=(b-a).normalized;
            Vector3 u=Vector3.Cross(d,Mathf.Abs(d.y)>.995f?Vector3.right:Vector3.up).normalized;
            Vector3 v=Vector3.Cross(d,u)*(height*.5f-.027f);
            Member(a,b,.085f,height-.06f,Grate);
            foreach(int s in Both)Member(a+v*s,b+v*s,width,.056f,Chrome);
        }
        void Rails(Vector3 a,Vector3 b,int bays,bool safety=false)
        {
            if(!near)return;
            int tint=safety?Sun:Chrome;
            for(int i=0;i<=bays;i++){
                Vector3 v=Vector3.Lerp(a,b,(float)i/bays);
                Member(v,v+Y(1.06f),.051f,.051f,Frame);
            }
            Member(a+Y(1.05f),b+Y(1.05f),.064f,.064f,tint);
            Member(a+Y(.54f),b+Y(.54f),.045f,.045f,tint);
        }
        void Gantry()
        {
            Vector3 saved=origin;
            origin=World(V(-484.1f,0,2114.4f));
            float[] levels={4*Foot,20*Foot,40*Foot,60*Foot,80*Foot,100*Foot};
            const float inner=5.04f,outer=14.18f;
            foreach(int s in Both){
                float z=s*9.61f;
                Box(10.44f,10.19f,-3,.21f,0x9f9b94,43,-3.66f,z);
                foreach(int i in Both)foreach(int j in Both){
                    Vector3 p=V(-3.66f+4.57f*i,.2f,z+4.57f*j);
                    Box(.94f,.94f,.18f,.69f,Grate,41,p.x,p.z);
                    Flange(p,p+Y(j*s<0?30.55f:24.4f),.48f,.53f);
                }
                for(int k=0;k<5;k++){
                    float h=levels[k],prev=k==0?.26f:levels[k-1];
                    if(k<3)Box(9.48f,9.45f,h-.26f,h,Grate,41,-3.66f,z);
                    else foreach(int j in Both){
                        Box(9.4f,1.23f,h-.24f,h,Grate,41,-3.66f,z+j*4);
                        Box(1.2f,7.16f,h-.24f,h,Grate,41,-3.66f+j*4,z);
                    }
                    foreach(int j in Both){
                        Vector3 a=V(-8.23f,0,z+j*4.57f),b=V(.91f,0,z+j*4.57f);
                        Vector3 c=V(-3.66f+j*4.57f,0,z-4.57f),d=c+V(0,0,9.14f);
                        if(near){
                            Member(a+Y(h-.13f),b+Y(h-.13f),.32f,.36f,Frame);
                            Member(c+Y(h-.13f),d+Y(h-.13f),.32f,.36f,Frame);
                            Rails(a+Y(h),b+Y(h),5);
                            if(j>0)Rails(c+Y(h),d+Y(h),5);
                        }
                        if(k==0)continue;
                        Member(a+Y(prev),b+Y(h),.22f,.24f,Frame);
                        if(near)Member(a+Y(h),b+Y(prev),.22f,.24f,Chrome);
                        if(j>0||!near){
                            Member(c+Y(prev),d+Y(h),.22f,.23f,Frame);
                            if(near)Member(c+Y(h),d+Y(prev),.22f,.23f,Chrome);
                        }
                    }
                    if(k>0&&near)Stairs(z,prev,h);
                }
                foreach(int j in Both){
                    float x=-3.66f+4.57f*j;
                    Flange(V(x,24.38f,s*outer),V(x,30.48f,s*inner),.37f,.4f);
                }
                Flange(V(-8.24f,30.48f,s*inner),V(.91f,30.48f,s*inner),.46f,.48f);
                if(near){
                    Box(1.62f,.84f,30.54f,30.85f,Grate,41,-7.5f,s*inner);
                    Rails(V(-8.25f,30.85f,s*inner),V(-6.68f,30.85f,s*inner),1);
                    foreach(int j in Both)
                        Member(V(-7.65f+j*.31f,24.45f,s*5.58f),V(-7.65f+j*.31f,31.61f,s*5.58f),.063f,.068f,Chrome);
                    for(int j=0;j<19;j++)
                        Member(V(-7.99f,24.57f+j*.33f,s*5.58f),V(-7.31f,24.57f+j*.33f,s*5.58f),.057f,.057f,Sun,42);
                }
                // Low-level hoists and control cabin. There are two cable runs
                // on the north tower and one on the south tower.
                if(near){
                    for(int j=0;j<(s<0?2:1);j++){
                        float axle=z+s*(j*2.84f-1.24f);
                        Box(4.7f,2.4f,1.22f,1.66f,Coal,41,-3.1f,axle);
                        Beam(V(-4.12f,2.27f,axle),V(-1.8f,2.27f,axle),.69f,Sun,42,12);
                        foreach(int k in Both)
                            Beam(V(-3+k*1.14f,2.27f,axle),V(-3+k*1.26f,2.27f,axle),.83f,Grate,41,12);
                        Beam(V(-4.14f,2.27f,axle),V(-6.6f,29.46f,s*(3.8f+j*.52f)),.05f,Coal,41,5);
                    }
                    if(s<0){
                        Box(2.78f,3.1f,1.22f,3.89f,WhitePaint,40,-.32f,z-2.59f);
                        Box(2.82f,3.16f,2.28f,3.49f,Alga,16,-.32f,z-2.59f);
                        Box(3.16f,3.48f,3.89f,4.07f,Grate,41,-.32f,z-2.59f);
                    }
                }
            }
            // Cantilever. A clear throat is left between the two towers.
            const float x0=-6.72f,x1=23.3028f,y0=24.384f,y1=30.48f;
            foreach(int s in Both){
                float z=s*5.18f;
                Flange(V(x0,y0,z),V(x1,y0,z),.46f,.64f);
                Flange(V(x0,y1,z),V(x1,y1,z),.54f,.74f);
                for(int i=0;i<=5;i++){
                    float x=Mathf.Lerp(x0,x1,i/5f);
                    Member(V(x,y0,z),V(x,y1,z),.32f,.31f,Frame);
                    if(i==5)continue;
                    float b=Mathf.Lerp(x0,x1,(i+1)/5f);
                    Member(V(x,y0,z),V(b,y1,z),.25f,.29f,Frame);
                    if(near)Member(V(x,y1,z),V(b,y0,z),.19f,.22f,Chrome);
                }
                foreach(float y in new[]{y0,y1}){
                    Box(30.34f,.82f,y+.22f,y+.36f,Grate,41,8.31f,z-s*.37f);
                    Rails(V(x0,y+.36f,z),V(x1,y+.36f,z),14);
                }
                if(near)Platform(s);
                else {
                    Box(23.8f,2.72f,17.81f,18.24f,Grate,41,11.52f,s*4.81f);
                    foreach(float x in new[]{3.23f,19.46f})
                        Member(V(x,18.21f,s*4.81f),V(x,25,s*4.81f),.48f,.48f,Chrome);
                }
            }
            for(int i=0;i<=5;i++){
                float x=Mathf.Lerp(x0,x1,i/5f);
                foreach(float y in new[]{y0,y1}){
                    Member(V(x,y,-5.18f),V(x,y,5.18f),.4f,.44f,Chrome);
                    if(i<5&&near){
                        int side=i%2==0?1:-1;
                        Member(V(x,y,5.18f*side),V(x+6,y,-5.18f*side),.15f,.2f,Frame);
                    }
                }
            }
            if(near){
                foreach(float x in new[]{x0,x1}){
                    Box(.89f,9.44f,y1+.24f,y1+.36f,Grate,41,x);
                    Rails(V(x,y1+.36f,-5.11f),V(x,y1+.36f,5.11f),5);
                    foreach(int s in Both)Box(.31f,.34f,y1,32.59f,Chrome,41,x,5.12f*s);
                }
            }
            Sling();
            origin=saved;
        }
        void Stairs(float z,float lo,float hi)
        {
            float mid=(lo+hi)*.5f;
            Box(2.74f,1.29f,mid-.19f,mid,Grate,41,-8.89f,z+3.4f);
            Box(2.74f,1.29f,hi-.19f,hi,Grate,41,-8.89f,z-3.4f);
            foreach(int k in Both){
                float x=-8.89f+k*.69f,h0=k>0?lo:mid,h1=k>0?mid:hi;
                Vector3 a=V(x,h0,z-2.79f*k),b=V(x,h1,z+2.79f*k);
                foreach(int s in Both){
                    Vector3 off=V(s*.59f,-.07f,0);
                    Member(a+off,b+off,.12f,.24f,Grate);
                    if(s<0)Rails(a+off,b+off,4,true);
                }
                for(int i=0;i<15;i++){
                    Vector3 v=Vector3.Lerp(a,b,(i+.5f)/15);
                    Box(1.16f,.382f,v.y-.09f,v.y,Chrome,41,x,v.z);
                }
            }
        }
        void Platform(int side)
        {
            // The two service cages are suspended, clear of the load.
            float z=side*4.81f;
            Box(23.78f,2.74f,17.95f,18.2f,Grate,41,11.52f,z);
            foreach(int k in Both){
                float t=z+k*1.33f;
                Rails(V(-.34f,18.2f,t),V(23.41f,18.2f,t),14,true);
                Member(V(-.34f,17.91f,t),V(23.41f,17.91f,t),.14f,.29f,Frame);
                Member(V(-.34f,20.94f,t),V(23.41f,20.94f,t),.11f,.13f,Frame);
                for(int i=0;i<=6;i++){
                    float x=-.34f+23.75f*i/6;
                    Member(V(x,18.2f,t),V(x,20.94f,t),.092f,.1f,Frame);
                }
            }
            foreach(float x in new[]{3.23f,19.46f}){
                Beam(V(x,18.19f,z),V(x,26.6f,z),.21f,Chrome,41,8);
                Beam(V(x,23.9f,z),V(x,30.91f,z),.34f,Grate,41,8);
                Box(1.47f,1.22f,30.91f,31.59f,Chrome,41,x,z);
                Member(V(x,18.21f,z-1.34f),V(x,18.21f,z+1.34f),.24f,.24f,Frame);
            }
        }
        void Sling()
        {
            // Parked at the servicing level. Its three hooks have independent
            // wire ropes. The fourth corner is picked up by the forward truss.
            const float a=2.5f,b=21.09f,h=7.02f,w=3.35f;
            foreach(int s in Both){
                Member(V(a,h,s*w),V(b,h,s*w),.38f,.46f,Sun,42);
                foreach(float x in new[]{a,b}){
                    Member(V(x,h,s*w),V(x,1.16f,s*w),.37f,.4f,Sun,42);
                    if(near){
                        Box(.6f,.74f,.8f,1.24f,Coal,41,x,s*w);
                        Member(V(x,h-1.1f,s*w),V(x+(x==a?1:-1),h,s*w),.22f,.27f,Sun,42);
                    }
                }
            }
            foreach(float x in new[]{a,b})Member(V(x,h,-w),V(x,h,w),.45f,.48f,Sun,42);
            if(near)for(int i=0;i<3;i++){
                float x=Mathf.Lerp(a,b,i/3f),q=Mathf.Lerp(a,b,(i+1)/3f);
                foreach(int s in Both)Member(V(x,h,w*s),V(q,h,-w*s),.15f,.18f,Sun,42);
            }
            foreach(int i in new[]{-1,0,1}){
                float x=i==0?a:b,z=w*i;
                Member(V(x,h+.15f,z),V(x,9.04f,z),.25f,.24f,Ink);
                Beam(V(x,9.53f,z-.25f),V(x,9.53f,z+.25f),.66f,Sun,42,near?12:5);
                foreach(int s in Both){
                    float u=x+s*.41f;
                    Member(V(u,9.62f,z),V(u,29.36f,z),.065f,.065f,Coal);
                    if(near)Member(V(u,29.36f,z),V(-6.62f,29.36f,z),.065f,.065f,Coal);
                }
                if(near){
                    foreach(float t in new[]{x,-6.62f}){
                        Beam(V(t,29.41f,z-.34f),V(t,29.41f,z+.34f),.54f,Grate,41,12);
                        Member(V(t,29.45f,z),V(t,30.5f,z),.34f,.32f,Chrome);
                    }
                }
            }
        }

        // Reusable Launch Vehicle hangar. The head of the high tail slot is
        // built into the arched gable. The doors slide into pockets beyond it.
        void Hangar()
        {
            const float w=31.6f,d=31.35f,h=10.56f,r=14.79f;
            Vector3 Arch(float f,float z)=>V(w*f,h+r*(1-f*f),z);
            Box(w*2,d*2,-2,.034f,0xa5a299,43);
            Box(2*w,.4f,0,h,Clad,40,0,d);
            int n=near?32:16;
            for(int i=0;i<n;i++){
                float u=2f*i/n-1,v=2f*(i+1)/n-1;
                Vector3 a=Arch(u,-d),b=Arch(v,-d),c=Arch(v,d),q=Arch(u,d);
                Quad(a,q,c,b,i%5==1?0xe2e5e5:0xededeb,40);
                if(near){
                    Quad(b-Y(.43f),c-Y(.43f),q-Y(.43f),a-Y(.43f),Grate,41);
                    if(i%2==0)Member(a+Y(.05f),q+Y(.05f),.115f,.13f,Clad);
                    Member(a,b,.54f,.51f,WhitePaint);
                    Member(c,q,.5f,.48f,WhitePaint);
                }
                if(i>0&&i<n-1){
                    float sill=i>=n/2-n/16&&i<n/2+n/16?19.61f:h;
                    Vector3 p=V(a.x,sill,-d),t=V(b.x,sill,-d);
                    Quad(p,a,b,t,WhitePaint,40);
                    Quad(V(q.x,h,d),V(c.x,h,d),c,q,WhitePaint,40);
                }else{
                    // A triangular return closes the last arc bay without a
                    // collapsed fourth vertex at the spring line.
                    if(i==0){
                        m.Tri(World(a),World(b),World(V(b.x,h,-d)),WhitePaint,40);
                        m.Tri(World(q),World(V(c.x,h,d)),World(c),WhitePaint,40);
                    }else{
                        m.Tri(World(V(a.x,h,-d)),World(a),World(b),WhitePaint,40);
                        m.Tri(World(V(q.x,h,d)),World(c),World(q),WhitePaint,40);
                    }
                }
            }
            float slot=w/8;
            Box(slot*2,.24f,h,19.61f,Coal,41,0,-d+2.3f);
            Box(7.62f,.51f,19.48f,20.02f,Chrome,41,0,-d);
            if(slot>3.82f)foreach(int s in Both)
                Box(slot-3.82f,.21f,h,19.68f,Clad,40,s*(slot+3.82f)*.5f,-d);
            foreach(int s in Both){
                Box(.46f,d*2,-.32f,h+.26f,WhitePaint,40,s*w);
                Box(.56f,d*2+.28f,h-.21f,h+.12f,Chrome,41,s*w);
                Box(36.68f,1.03f,-.3f,h,Clad,40,s*21.72f,-d);
                Box(36.97f,1.38f,h-.18f,h+.47f,WhitePaint,42,s*21.71f,-d);
                Box(.51f,1.45f,-.21f,19.59f,Chrome,41,s*3.55f,-d+.11f);
                if(!near)continue;
                for(int j=0;j<5;j++){
                    float x=s*(7.12f+7.29f*j);
                    Box(7.19f,.35f,.18f,h-.45f,j%2==0?WhitePaint:0xe6e6e0,40,x,-d-.59f);
                    Box(.13f,.4f,.18f,h-.29f,x*s<36?Chrome:Grate,41,x+s*3.56f,-d-.75f);
                }
                Box(1.36f,.27f,.14f,2.53f,Alga,42,s*24.9f,-d-.85f);
                for(int j=0;j<8;j++){
                    float z=-d+4+j*7.81f;
                    Box(.36f,.27f,0,h+.13f,Clad,41,s*(w+.22f),z);
                    Box(.34f,2.15f,6.7f,8.28f,Alga,16,s*(w+.13f),z+1.32f);
                }
                // Raised circular plaques on either side of the tail slot.
                Beam(V(s*12,16.2f,-d-.07f),V(s*12,16.2f,-d-.33f),3.14f,Chrome,41,20);
                DrumFront(s*12,16.2f,-d-.36f,2.79f,s>0?0x396781:0x5c7a8e);
                // Small abstract mission badges in place of agency wordmarks.
                foreach(int k in Both){
                    Member(V(s*12+k*1.49f,14.68f,-d-.48f),V(s*12,18.02f,-d-.48f),.36f,.52f,Bone,42);
                    Member(V(s*12+k*1.49f,14.68f,-d-.48f),V(s*12,15.56f,-d-.48f),.34f,.39f,Bone,42);
                }
                Member(V(s*12-1.94f,15.7f,-d-.69f),V(s*12+2.01f,16.86f,-d-.69f),.23f,.31f,s<0?0xc35d44:Sun,42);
            }
            if(near)for(int k=1;k<6;k++){
                float z=d*(k/3f-1);
                for(int i=0;i<16;i++){
                    float u=i/8f-1,v=(i+1)/8f-1;
                    Member(Arch(u,z)-Y(.74f),Arch(v,z)-Y(.74f),.39f,.43f,Grate);
                }
            }
        }
        void DrumFront(float x,float h,float z,float r,int colour)
        {
            Vector3 o=V(x,h,z);
            for(int j=0;j<20;j++){
                float a=-j*Mathf.PI/10,b=-(j+1)*Mathf.PI/10;
                m.Tri(World(o),World(o+V(r*Mathf.Cos(a),r*Mathf.Sin(a),0)),
                      World(o+V(r*Mathf.Cos(b),r*Mathf.Sin(b),0)),colour,42);
            }
        }
        void Campus()
        {
            Vector3 saved=origin;
            float y0=yaw;
            origin=World(V(-622.7f,0,2549.5f));
            yaw+=2.4084f;
            Hangar();
            origin=saved;yaw=y0;
            Shed(-524.9f,2552.7f,41.5f,56.44f,9.62f,2.4084f,4,false);
            Shed(-568.4f,2486.9f,47.3f,19.13f,5.36f,-.7332f,6,false);
            Shed(-543.3f,2468.8f,37.51f,22.24f,5.47f,-.7332f,5,false);
            Shed(-545.9f,2495.4f,21.91f,23.45f,5.39f,-.7332f,2,false);
            Shed(-429.5f,2345.1f,28.32f,58.26f,7.44f,2.4084f,3,false);
            Shed(-443.1f,2334.6f,19.88f,29.72f,5.1f,2.4084f,2,false);
            Shed(-446.9f,2264.76f,32.34f,33,9.87f,0,4,true);
            origin=World(V(-497.94f,0,2210.49f));
            // Landing Aids Control Building, with its lower service wing,
            // recessed entry porch and observation room facing the runway.
            Box(17.72f,24.4f,-2,.43f,0x9e9b92,43);
            Box(17.68f,24.36f,.43f,5.05f,0xd8d4c5,35);
            Box(18.39f,24.94f,5.05f,5.4f,Clad,41);
            Box(17.77f,24.45f,5.4f,5.62f,Grate,40);
            Box(4.15f,13.27f,-1.4f,3.79f,Clad,40,-10.73f,2.26f);
            if(near){
                foreach(int s in Both){
                    for(int i=0;i<5;i++){
                        float z=-9.49f+4.71f*i;
                        Box(.36f,3.29f,1.49f,3.84f,WhitePaint,41,8.82f*s,z);
                        Box(.26f,2.98f,1.66f,3.64f,Alga,16,8.95f*s,z);
                        Box(.53f,3.43f,1.42f,1.64f,Chrome,41,8.95f*s,z);
                    }
                    Box(2.62f,.23f,.45f,3.28f,Alga,16,0,s*12.22f);
                    Box(4.49f,2.17f,3.22f,3.52f,Clad,42,0,s*13.05f);
                    for(int j=0;j<3;j++)Box(4.3f,2.58f-j*.36f,.06f+j*.13f,.19f+j*.13f,0xb5b09e,43,0,s*12.84f);
                    Box(.24f,.15f,.43f,3.37f,Grate,41,0,s*12.35f);
                }
                for(int j=0;j<4;j++)Box(2.33f,1.51f,5.62f,6.38f,Chrome,40,-4.49f,-6+j*3.6f);
                Drum(6,.16f,.081f,5.55f,11.14f,Chrome,41,6,-9.51f);
                for(int j=0;j<3;j++)Box(2.35f,.15f,8+j,8.13f+j,Chrome,41,6,-9.51f);
            }
            origin=saved;
            // Apron floodlighting and utility cabinets stand beyond the taxi lanes.
            foreach(float x in new[]{-479f,-337f}){
                foreach(float z in new[]{2085f,2245f}){
                    Drum(near?7:4,.31f,.13f,-3,16.9f,Chrome,41,x,z);
                    Box(3.92f,.38f,16.32f,16.81f,Grate,41,x,z);
                    if(near)for(int j=0;j<4;j++){
                        Box(.77f,.65f,16.72f,17.54f,Frame,41,x-1.45f+j*.95f,z);
                        Lens(z<2150?1:-1,x-1.45f+j*.95f,16.81f,z+(z<2150?.66f:-.66f),.67f,.56f,Light);
                    }
                }
            }
        }
        // A roofed shelter has a genuinely open floor. Closed service buildings
        // use overlapping doors recessed between side returns, with roof monitors.
        void Shed(float x,float z,float w,float d,float height,float angle,int bays,bool open)
        {
            Vector3 saved=origin;
            float old=yaw;
            origin=World(V(x,0,z));yaw+=angle;
            float h=height,w2=w*.5f,d2=d*.5f,rise=Mathf.Min(2.78f,.105f*w);
            Box(w,d,-2,.029f,0x9a9991,43);
            if(!open){
                Box(w-.83f,d-1.8f,.029f,h,Clad,40,0,.43f);
                Box(w+.14f,d+.1f,h-.36f,h,Grate,41);
            }
            foreach(int side in Both){
                float u=side*(w2+.55f);
                Vector3 a=V(u,h,-d2-.57f),b=V(0,h+rise,-d2-.57f),v=V(0,0,d+1.14f);
                if(side<0){
                    Quad(a,a+v,b+v,b,Clad,40);
                    Quad(a-Y(.33f),b-Y(.33f),b+v-Y(.33f),a+v-Y(.33f),Grate,41);
                }else{
                    Quad(a,b,b+v,a+v,Clad,40);
                    Quad(a-Y(.33f),a+v-Y(.33f),b+v-Y(.33f),b-Y(.33f),Grate,41);
                }
                Member(a,b,.35f,.54f,WhitePaint);
                Member(a+v,b+v,.35f,.54f,WhitePaint);
                Member(a,a+v,.35f,.54f,Grate);
                if(!open){
                    float p=d2*side;
                    m.Tri(World(V(-w2*side,h,p)),World(V(w2*side,h,p)),World(V(0,h+rise,p)),WhitePaint,40);
                }
                int n=near?6:3;
                for(int j=0;j<=n;j++){
                    float p=Mathf.Lerp(-d2,d2,(float)j/n);
                    Box(.48f,.55f,-1,h+.01f,Frame,41,side*(w2-.25f),p);
                    if(near){
                        Member(V(side*w2,h+.09f,p),V(0,h+rise+.11f,p),.12f,.17f,Chrome);
                        if(open){
                            Member(V(side*w2,h-2.81f,p),V(side*(w2-3.12f),h+.28f,p),.31f,.27f,Chrome);
                            Member(V(side*w2,h-.31f,p),V(0,h-.31f,p),.31f,.35f,Chrome);
                            for(int k=1;k<=4;k++)
                                Member(V(side*w2*k/5,h-.31f,p),V(side*w2*(k-1)/5,h+rise*(1.1f-k/5f),p),.13f,.12f,Frame);
                        }else if(j<n)
                            Box(.51f,d/n*.64f,h*.63f,h*.85f,Alga,16,side*(w2-.28f),p+d/n*.49f);
                    }
                }
            }
            if(!open)for(int i=0;i<bays;i++){
                float pitch=(w-1)/bays,p=-w2+.5f+pitch*(i+.5f);
                Box(pitch*.96f,.24f,.06f,h-.64f,Grate,41,p,-d2+.96f);
                Box(pitch*.89f,.29f,.09f,h-.92f,0xacb6b8,40,p,-d2+.77f);
                if(near){
                    Box(pitch*.83f,.14f,h*.5f,h*.66f,Alga,16,p,-d2+.57f);
                    Box(.34f,1.43f,.06f,h,WhitePaint,41,p-pitch*.48f,-d2+.62f);
                    for(int j=0;j<3;j++)Box(.12f,.17f,h*.5f,h*.67f,Clad,41,p+(j-1)*pitch*.22f,-d2+.47f);
                }
            }
            origin=saved;yaw=old;
        }

        // Octagonal midfield control tower. The pale wall facets alternate with
        // recessed service strips. Two protected galleries wrap the shaft and cab.
        void Control()
        {
            Vector3 saved=origin;
            origin=World(V(-410,0,93));
            Box(31,29,-2,.1f,0x99988c,43);
            Drum(8,5.27f,5.18f,.1f,24.59f,WhitePaint,35);
            for(int j=0;j<8;j+=2){
                float a=Mathf.PI*j/4,b=a+Mathf.PI/4;
                Vector3 u=Polar(5.33f,0,a),v=Polar(5.33f,0,b);
                Vector3 p=Vector3.Lerp(u,v,.11f),q=Vector3.Lerp(u,v,.89f);
                Quad(q+Y(.2f),p+Y(.2f),p+Y(24.5f),q+Y(24.5f),0x8f9699,40);
                if(!near)continue;
                foreach(float h in new[]{1.45f,9.5f,12.78f,20.43f}){
                    float tall=h==12.78f?2.13f:1.52f;
                    Vector3 c=Vector3.Lerp(u,v,.34f)*1.02f,d=Vector3.Lerp(u,v,.66f)*1.02f;
                    Quad(d+Y(h),c+Y(h),c+Y(h+tall),d+Y(h+tall),Alga,16);
                    foreach(float y in new[]{h,h+tall})Member(c+Y(y),d+Y(y),.13f,.11f,Chrome);
                }
            }
            Drum(8,6.92f,6.92f,12.19f,12.57f,Chrome,41);
            Drum(8,6.86f,6.86f,24.36f,24.94f,Chrome,41);
            Drum(8,4.86f,5.12f,24.9f,25.65f,Frame,41);
            Drum(16,4.93f,5.76f,25.65f,28.37f,0x334853,18);
            Drum(16,5.98f,5.89f,28.37f,28.93f,Chrome,41);
            Drum(12,2.84f,2.84f,28.93f,29.54f,Grate,40);
            for(int i=0;i<16;i++){
                float a=Mathf.PI*i/8;
                if(near)Member(Polar(5.03f,25.57f,a),Polar(5.85f,28.43f,a),.13f,.12f,Frame);
                if(i%2!=0)continue;
                foreach(float h in new[]{12.57f,24.94f,28.93f}){
                    float r=h>28?5.74f:6.76f;
                    Rails(Polar(r,h,a),Polar(r,h,a+Mathf.PI*.25f),4);
                }
                if(near)Member(Polar(5.07f,10.92f,a),Polar(6.58f,12.17f,a),.18f,.15f,Grate);
            }
            Drum(6,.14f,.09f,29.54f,32.9f,Frame,41);
            Drum(6,.19f,.19f,32.9f,33.29f,Red,5);
            if(near){
                foreach(int i in Both){
                    Box(1.91f,1.17f,28.93f,29.92f,Clad,40,i*3.49f,1.64f);
                    Drum(6,.061f,.056f,28.82f,31.24f,Chrome,41,i*3.1f,-2.85f);
                }
                for(int i=0;i<4;i++){
                    float z=-2.5f+i*3;
                    Box(1.21f,2.67f,.13f,2.23f,Clad,40,-8.2f,z);
                    Box(1.25f,2.71f,2.23f,2.37f,Grate,41,-8.2f,z);
                }
            }
            origin=saved;
            Shed(-389.2f,104.61f,14.87f,10.25f,4.22f,0,3,false);
        }
    }
}
