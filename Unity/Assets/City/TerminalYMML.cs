using UnityEngine;

namespace ReCivil
{
    // Melbourne Airport, Tullamarine. Survey coordinates © OpenStreetMap
    // contributors, ODbL. Evidence and estimated sections in docs/melbourne.md.
    public sealed class TerminalYMML : Form
    {
        public const double Lat=-37.6692923,Lon=144.8477787;
        public const double TowerLat=-37.6691315781,TowerLon=144.8297278207;
        public const double JetLat=-37.6888010,JetLon=144.8542930;
        const float TowerX=-1588.7758f,TowerZ=17.8715f,JetX=573.3661f,JetZ=-2169.2699f;
        static readonly Vector3 Axis=Pt(.98893833f,.14832724f).normalized;
        static readonly Vector3 Across=-Right(Axis);
        static readonly Vector3 Diagonal=Pt(.59468248f,.80396066f).normalized;
        static readonly Vector3 Front=-Right(Diagonal);
        static Vector3 P(float x,float z)=>Axis*x+Across*z;
        static Vector3 B(float x,float z)=>Diagonal*x+Front*z;
        const int Bronze=0x664c45,Sun=0xe4ae23,Silver=0xbfc4c5,Flint=0x474648;
        const int Basalt=0x535453,Porcelain=0xe6e3dc,Ink=0x274579,Cloud=0xf7f5ee;
        const int Chalk=0xd1ccc5,Graphite=0x393d40,Charcoal=0x222b30;
        const int Pearl=0xf1f0e9,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x497b81,Ice=0x88a4a7,Pane=0x304651,Night=0x283b47;
        const int Limestone=0xe2dac8,Concrete=0xaaa79e,Paver=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalYMML(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var s=new TerminalYMML(target,origin,radians,detail);
            s.Halls();
            s.Piers();
            s.Forecourt();
            s.Parking();
            s.Viaducts();
            s.Boarding();
        }
        public static void BuildJet(Batch target,Vector3 origin,float radians,bool detail)
        {
            new TerminalYMML(target,origin,radians,detail).Jet();
        }
        public static void BuildTower(Batch target,Vector3 origin,float radians,bool detail)
        {
            new TerminalYMML(target,origin,radians,detail).Tower();
        }
        static Vector3 Pt(float x,float z)=>V(x,0,z);
        void Triangle(Vector3 a,Vector3 b,Vector3 c,int col,int style)
        {
            m.Tri(World(a),World(b),World(c),col,style);
        }
        void QuadNormal(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 p,Vector3 q,int col,int style)
        {
            int i=m.V.Count;
            Quad(a,b,c,d,col,style);
            m.Normals[i]=m.Normals[i+1]=Rotate(p,yaw);
            m.Normals[i+2]=m.Normals[i+3]=Rotate(q,yaw);
        }
        // The registered outline carries the irregular apron foundations and
        // the recesses at the passenger bridge openings. Caps respect open courts.
        sealed class Plan
        {
            internal readonly float[] Rim;
            internal readonly int[] End,Top;
            internal Plan(float[] rim,int[] end,int[] top){Rim=rim;End=end;Top=top;}
            internal bool Has(float x,float z)
            {
                bool hit=false;
                int f=0;
                foreach(int e in End){
                    for(int i=f,j=e-2;i<e;j=i,i+=2)
                        if((Rim[i+1]>z)!=(Rim[j+1]>z)&&x<(Rim[j]-Rim[i])*(z-Rim[i+1])/(Rim[j+1]-Rim[i+1])+Rim[i])hit=!hit;
                    f=e;
                }
                return hit;
            }
        }
        void Storey(Plan plan,float lo,float hi,int col,int kind,bool glazing=false,bool detail=false)
        {
            int first=0;
            float[] p=plan.Rim;
            foreach(int end in plan.End){
                for(int i=first;i<end;i+=2){
                    Vector3 a=At(p,i),b=At(p,i+2==end?first:i+2);
                    Quad(a+Y(lo),b+Y(lo),b+Y(hi),a+Y(hi),col,kind);
                    if(!high||!glazing&&!detail)continue;
                    float l=(b-a).magnitude;
                    if(l<4.8f)continue;
                    int slots=Mathf.Max(1,Mathf.RoundToInt(l/(glazing?7.65f:13.2f)));
                    Vector3 outward=-Right(b-a);
                    for(int j=0;j<slots;j++){
                        Vector3 point=Vector3.Lerp(a,b,(j+.5f)/slots)+outward*.126f;
                        if(glazing)Beam(point+Y(lo-.08f),point+Y(hi+.12f),.194f,Aluminium,41,4);
                        if(!detail||l/slots<9.6f)continue;
                        float angle=Mathf.Atan2(b.z-a.z,b.x-a.x);
                        Box(4.28f,.31f,lo+.2f,hi-.82f,0x727d7f,40,point.x,point.z,angle);
                        Box(4.71f,1.04f,hi-.81f,hi-.49f,Zinc,41,point.x,point.z,angle);
                    }
                }
                first=end;
            }
        }
        void Cap(Plan plan,float y,int col,int kind,bool down=false)
        {
            int[] t=plan.Top;
            for(int i=0;i<t.Length;i+=3){
                Vector3 a=At(plan.Rim,t[i]*2)+Y(y),b=At(plan.Rim,t[i+1]*2)+Y(y),c=At(plan.Rim,t[i+2]*2)+Y(y);
                if(down)Triangle(a,c,b,col,kind);else Triangle(a,b,c,col,kind);
            }
        }
        void Layer(Plan plan,float lo,float top,int tint,int style,bool close=true)
        {
            Storey(plan,lo,top,tint,style);
            if(close)Cap(plan,top,tint,style);
        }
        void StoreyBand(Plan plan,float lo,float hi,int col)
        {
            int first=0;
            foreach(int end in plan.End){
                for(int i=first;i<end;i+=2){
                    Vector3 a=At(plan.Rim,i),b=At(plan.Rim,i+2==end?first:i+2);
                    if((b-a).sqrMagnitude<4)continue;
                    Girder(a+Y(hi),b+Y(hi),.85f,hi-lo,col,41);
                }
                first=end;
            }
        }
        void Equipment(Vector3 a,Vector3 b,float y,int count,float width)
        {
            if(!high)return;
            Vector3 u=(b-a).normalized;
            float span=Mathf.Min(4.6f,(b-a).magnitude/count*.44f);
            for(int i=0;i<count;i++){
                Vector3 o=Vector3.Lerp(a,b,(i+.5f)/count);
                float h=y+(i%4==0?2.21f:1.43f);
                Girder(o-u*(span+.17f)+Y(y+.52f),o+u*(span+.17f)+Y(y+.52f),width+.49f,.59f,Slate,41);
                Girder(o-u*span+Y(h),o+u*span+Y(h),width,h-y-.48f,i%3==1?Aluminium:Zinc,40);
                foreach(int k in Both){
                    Vector3 v=o+u*k*span*.48f;
                    Drum(8,Mathf.Min(span*.36f,width*.37f),Mathf.Min(span*.36f,width*.37f),h,h+.29f,Shadow,41,v.x,v.z);
                }
            }
        }


        void RoofPlant(Vector3 a,Vector3 b,float w,float y,float height)
        {
            var side=Right(b-a);var d=(b-a).normalized;
            Girder(a+Y(y+height),b+Y(y+height),w,height+.15f,Aluminium,40);
            if(!high)return;
            Girder(a-d*.45f+Y(y+height+.42f),b+d*.45f+Y(y+height+.42f),w+.78f,.54f,Porcelain,41);
            foreach(int sign in Both){
                Vector3 v=side*sign*(w*.5f+.041f)+Y(y+height*.78f);
                Girder(a+d*.62f+v,b-d*.62f+v,.17f,.41f*height,Slate,40);
            }
        }
        void Halls()
        {
            foreach(Plan g in Ground){
                Storey(g,-3.55f,5.76f,0x928f87,43,false,high);
                Cap(g,5.76f,Concrete,43);
            }
            // The shoulder of the international hall cuts across the angle
            // between Qantas and Virgin. Their long front windows follow it.
            for(int i=0;i<4;i++){
                Plan p=Hall[i];
                float h=i==3?16.65f:i==1?20.2f:i==0?19.96f:19.61f;
                Cap(p,5.56f,Seam,41,true);
                Storey(p,5.56f,7.36f,Concrete,43);
                Storey(p,7.36f,11.23f,i==3?Night:Pane,18);
                Storey(p,11.23f,12.95f,i==3?Graphite:Chalk,41);
                Storey(p,12.95f,h-1.81f,i==3?0x566d73:Bronze,16,true);
                Layer(p,h-1.81f,h,i==3?Silver:Graphite,40,false);
                Cap(p,h,i==1?0xbeb6a6:0xaaa9a1,40);
                if(high){
                    StoreyBand(p,h-.09f,h+.27f,Aluminium);
                    StoreyBand(p,12.48f,12.86f,Charcoal);
                }
            }
            Plan arrivals=Extra[5];
            Cap(arrivals,5.62f,Seam,43,true);
            Storey(arrivals,5.62f,7.41f,Pane,18,true);
            Layer(arrivals,7.41f,8.21f,Aluminium,41);
            // The baggage hall has stepped upper plates and a tall service spine.
            RoofPlant(B(-60,-119),B(70,-119),20.7f,20.15f,3.82f);
            RoofPlant(B(-59,-69),B(-2,-69),34.8f,20.12f,5.19f);
            RoofPlant(B(17,-72),B(78,-72),29.12f,20.12f,3.61f);
            RoofPlant(B(51,-20),B(79,-20),18.73f,20.11f,5.68f);
            RoofPlant(P(174,5),P(229,5),24.42f,19.91f,2.67f);
            RoofPlant(P(230,-18),P(329,-18),11.9f,19.91f,1.91f);
            RoofPlant(P(9,-186),P(9,-261),21.22f,19.54f,3.29f);
            RoofPlant(P(-12,-304),P(-12,-363),19.86f,16.55f,2.1f);
            RoofPlant(P(26,-386),P(26,-411),20.5f,16.55f,3.52f);
            Equipment(P(240,16),P(320,16),19.9f,7,6.65f);
            Equipment(P(-9,-183),P(-9,-254),19.53f,7,5.74f);
            Equipment(B(-54,-119),B(-26,-119),23.98f,3,5.64f);
            Equipment(B(-54,-34),B(-17,-34),20.1f,4,5.72f);
            Equipment(P(2,-323),P(2,-383),16.58f,6,5.86f);
            Frontage(P(171,-43.35f),P(341,-43.35f),-Across);
            Frontage(P(53.27f,-279),P(53.67f,-161),Axis);
            Frontage(B(-72,-151.24f),B(89,-151.24f),-Front);
            EntryGlass();
            Fourth();
        }
        void Frontage(Vector3 a,Vector3 b,Vector3 outward)
        {
            Vector3 u=(b-a).normalized;
            float span=(b-a).magnitude;
            Girder(a+outward*2.46f+Y(11.77f),b+outward*2.46f+Y(11.77f),5.8f,.65f,Chalk,40);
            Girder(a+outward*.77f+Y(18.54f),b+outward*.77f+Y(18.54f),2.34f,.84f,Graphite,41);
            foreach(int k in Both){
                Vector3 o=k>0?b:a;
                var p=o-u*k*1.68f;var q=o-u*k*18.6f;
                Girder(p+Y(19.39f),q+Y(19.39f),6.35f,11.33f,Porcelain,40);
                Girder(p+outward*3.18f+Y(17.52f),q+outward*3.18f+Y(17.52f),.34f,3.32f,Shadow,18);
                if(high)for(int j=0;j<=5;j++){
                    Vector3 v=Vector3.Lerp(p,q,j*.2f)+outward*3.43f;
                    Beam(v+Y(13.65f),v+Y(18.51f),.145f,Pearl,41,4);
                }
            }
            if(!high)return;
            int count=Mathf.Max(2,Mathf.RoundToInt((span-40)/3.85f));
            for(int i=0;i<=count;i++){
                var p=a+u*(19.6f+(span-39.2f)*i/count)+outward*.2f;
                Beam(p+Y(12.6f),p+Y(18.28f),i%3==0?.12f:.066f,0xa08c73,41,5);
                if(i%3==0){
                    Beam(p+Y(10.82f),p+outward*4.5f+Y(11.27f),.16f,Shadow,41,4);
                    Beam(p+Y(12.38f),p+outward*1.38f+Y(13.07f),.11f,Seam,41,5);
                }
            }
        }
        // South facade. A hanging, folded stainless brow returns over
        // the black glass. The yellow portal sits well in front of its doors.
        void Fourth()
        {
            var a=P(56.7f,-413.3f);var b=P(56.7f,-282.15f);
            Girder(a+Y(11.53f),b+Y(11.53f),6.12f,5.85f,Night,18);
            Girder(a+Y(16.86f),b+Y(16.86f),8.83f,.75f,Silver,41);
            int n=high?28:7;
            for(int i=0;i<n;i++){
                var p=Vector3.Lerp(a,b,(float)i/n);
                var q=Vector3.Lerp(a,b,(float)(i+1)/n);
                var s=p+Axis*3.09f+Y(10.18f);
                var t=q+Axis*3.09f+Y(10.18f);
                var e=p+Axis*4.36f+Y(16.65f);
                var f=q+Axis*4.36f+Y(16.65f);
                Quad(t,s,e,f,i%5==0?0x84969e:0x99a6ab,16);
                if(i==0)Quad(p+Y(10.18f),p+Y(16.65f),e,s,Silver,41);
                if(i==n-1)Quad(t,f,q+Y(16.65f),q+Y(10.18f),Silver,41);
                if(high){
                    Beam(s,e,.078f,Seam,41,4);
                    Beam(p+Axis*3.17f+Y(5.93f),s,.113f,Graphite,41,5);
                }
            }
            // Recessed entry with a projecting curb canopy and glazed sidelights.
            const float centre=-328.6f;
            var h=P(60.31f,centre);
            Girder(h-Across*14.68f+Y(11.33f),h+Across*14.68f+Y(11.33f),2.24f,5.83f,0x202526,41);
            Girder(h-Across*13.2f+Y(5.72f),h+Across*13.2f+Y(5.72f),8.9f,.91f,Sun,42);
            Girder(h-Across*11.9f+Y(4.83f),h+Across*11.9f+Y(4.83f),1.16f,5.45f,Pane,18);
            foreach(int k in Both){
                var p=h+Across*k*12.73f;
                Girder(p-Axis*4.35f+Y(5.25f),p+Axis*4.46f+Y(5.25f),1.12f,7.61f,Sun,42);
                if(high)for(int j=0;j<6;j++){
                    var v=h+Across*k*(j+.5f)*1.95f+Axis*.65f;
                    Beam(v-Y(.13f),v+Y(5),.1f,Silver,41,4);
                }
            }
            if(high){
                Girder(h-Across*11.73f+Axis*.7f+Y(2),h+Across*11.73f+Axis*.7f+Y(2),.09f,.12f,Silver,41);
                for(int j=0;j<8;j++){
                    var c=P(63.1f,-406+j*15.04f);
                    if(Mathf.Abs(j-5)<2)continue;
                    Girder(c-Axis*1.81f+Y(6.09f),c+Axis*1.28f+Y(6.09f),.47f,.84f,Charcoal,41);
                }
            }
        }


        // Blue-black ground glass sits back from the panelled head.
        // At the east face of T4, an observer reads toward increasing z.
        void EntryGlass()
        {
            const float centre=-328.6f;
            var a=P(56.55f,-411);var b=P(56.55f,-284);
            Girder(a+Y(6.27f),b+Y(6.27f),2.18f,6.59f,Night,18);
            if(!high)return;
            for(int j=0;j<=37;j++){
                var p=Vector3.Lerp(a,b,j/37f)+Axis*1.19f;
                Beam(p,p+Y(6.53f),j%3==0?.118f:.069f,Aluminium,41,4);
            }
            foreach(float h in new[]{.91f,3.03f,5.33f})Girder(a+Axis*1.21f+Y(h),b+Axis*1.21f+Y(h),.13f,.106f,Silver,41);
            foreach(float z in new[]{-395.92f,-372.35f,-349.06f,-307.13f,-289.4f}){
                var v=P(57.78f,z);
                Girder(v-Axis*1.09f+Y(10.8f),v+Axis*.98f+Y(10.8f),.97f,12.79f,Porcelain,35);
            }
            var h0=P(61.61f,centre);
            Girder(h0-Across*3.69f+Y(10.93f),h0+Across*3.69f+Y(10.93f),.42f,4.24f,Sun,42);
            var s=h0+Axis*.29f;
            Girder(s-Across*3.07f+Y(10.52f),s-Across*.35f+Y(10.52f),.24f,.51f,Charcoal,42);
            Girder(s-Across*2.02f+Y(10.36f),s-Across*1.41f+Y(10.36f),.24f,3.26f,Charcoal,42);
            Girder(s+Across*.34f+Y(8.64f),s+Across*3.18f+Y(8.64f),.24f,.52f,Charcoal,42);
            Girder(s+Across*2.07f+Y(10.51f),s+Across*2.64f+Y(10.51f),.24f,3.41f,Charcoal,42);
            Girder(s+Across*.34f+Y(8.65f),s+Across*1.69f+Y(10.52f),.24f,.68f,Charcoal,42);
        }
        void Stripe(Vector3 a,Vector3 b,float w)
        {
            Vector3 t=Right(b-a)*(w*.5f);
            Quad(a-t,b-t,b+t,a+t,Limestone,42);
        }
        void BayRows(Vector3 a,Vector3 run,Vector3 outwards,float length,int count,float y)
        {
            if(!high)return;
            for(int j=0;j<=count;j++){
                var m=a+run*(j*length/count)+Y(y+.045f);
                Stripe(m,m+outwards*5.2f,.114f);
            }
            var p=a+outwards*5.21f+Y(y+.059f);
            Stripe(p,p+run*length,.151f);
        }
        void MarkParking()
        {
            if(!high)return;
            // Exposed roof stalls stop before the transverse circulation
            // aisle, passenger cores and the two open ramp wells.
            for(int j=0;j<4;j++){
                float x=97.23f+14.49f*j;
                foreach(int sign in Both){
                    BayRows(P(x,-670),Across,Axis*sign,61.7f,23,32.98f);
                    BayRows(P(x,-598),Across,Axis*sign,50.55f,19,32.98f);
                }
            }
            for(int j=0;j<4;j++){
                float z=-393.6f-j*16.8f;
                foreach(int k in Both){
                    BayRows(B(-74,z),Diagonal,Front*k,63.08f,24,33);
                    BayRows(B(22,z),Diagonal,Front*k,63.08f,24,33);
                }
            }
            for(int j=0;j<4;j++){
                float z=-293.05f-j*18.4f;
                foreach(int k in Both){
                    BayRows(B(-70,z),Diagonal,Front*k,42.18f,16,25);
                    BayRows(B(54,z),Diagonal,Front*k,37.13f,14,25);
                }
            }
        }


        void Pier(Plan p,float roof,bool twin,int trim,int glass)
        {
            Cap(p,5.54f,Seam,41,true);
            Storey(p,5.54f,6.76f,trim,41);
            float ledge=twin?10.14f:roof-2.26f;
            Storey(p,6.76f,ledge,glass,18,high);
            if(twin){
                Storey(p,ledge,12.2f,trim,40);
                Storey(p,12.2f,roof-2.26f,glass,16,high);
            }
            Storey(p,roof-2.26f,roof,trim,40);
            Cap(p,roof,trim==Graphite?Aluminium:0xc3c2b8,40);
            if(!high)return;
            StoreyBand(p,roof-.27f,roof+.15f,Silver);
            StoreyBand(p,ledge-.23f,ledge+.24f,Seam);
        }
        void Piers()
        {
            Pier(Wing[0],13.37f,false,Chalk,Pane);
            Pier(Wing[1],13.17f,false,Aluminium,Night);
            Pier(Wing[2],16.98f,true,0xc5c3b8,Pane);
            Pier(Wing[3],13.29f,false,0xc0b8a8,Bronze);
            Pier(Wing[4],11.81f,false,Silver,Slate);
            Pier(Wing[5],11.98f,false,0xa7a9a5,Slate);
            Pier(Shell[4],12.78f,false,Silver,Pane);
            Pier(Shell[5],13.7f,false,Porcelain,Pane);
            Pier(Shell[6],17.45f,true,Porcelain,Night);
            Pier(Shell[7],16.82f,true,0xddd9cd,Night);
            Pier(Shell[8],12.32f,false,Slate,Shadow);
            Pier(Shell[9],12.2f,false,Aluminium,Shadow);
            // North and south domestic piers carry different gate modules.
            for(int i=0;i<5;i++){
                float z=49.4f+i*44.24f;
                RoofPlant(P(171,z),P(196,z),9.4f,13.31f,i==2?2.82f:1.1f);
                var e=-53.39f-i*43.78f;
                RoofPlant(P(e,-172),P(e,-152),7.88f,13.21f,1.15f);
                if(high){
                    Equipment(P(178,z+9),P(191,z+9),13.28f,2,5.06f);
                    Equipment(P(e-12,-161),P(e-4,-161),13.2f,1,5.16f);
                }
            }
            RoofPlant(P(398,30),P(398,143),11.5f,13.1f,1.33f);
            Equipment(P(412,31),P(412,146),13.1f,10,6.51f);
            Equipment(P(410,161),P(410,209),13.12f,4,4);
            RoofPlant(P(-206,-404),P(-154,-404),8.3f,12.28f,1.49f);
            RoofPlant(P(-168,-709),P(-145,-709),8.9f,12.15f,1.37f);
            RoofPlant(P(-65,-714),P(-47,-714),10.1f,12.16f,1.39f);
            Equipment(P(-204,-396),P(-145,-396),12.24f,5,3.92f);
            Equipment(P(8,-448),P(34,-448),12.73f,3,5.2f);
            // The square D hub steps up to a recessed plant court with
            // a bevelled outer curb and an exposed pipe and chiller rack.
            var o=P(-112,122.1f);
            var a=P(37.1f,0);var b=P(0,36.35f);
            var p=new[]{o-a-b,o-a+b,o+a+b,o+a-b};
            for(int i=0;i<4;i++){
                Vector3 v=p[i],w=p[(i+1)%4];
                var r=Vector3.Lerp(v,o,.22f);var q=Vector3.Lerp(w,o,.22f);
                Quad(v+Y(16.93f),w+Y(16.93f),q+Y(19.37f),r+Y(19.37f),0xd0ccbc,40);
                Girder(r+Y(19.93f),q+Y(19.93f),1.23f,1.22f,Chalk,41);
            }
            Girder(o-Axis*29.21f+Y(19.27f),o+Axis*29.21f+Y(19.27f),57,2.42f,0xb8b3a5,43);
            Equipment(P(-131,128),P(-99,128),19.22f,4,9.32f);
            RoofPlant(P(-177,124),P(-177,174),12.94f,17.39f,2.72f);
            RoofPlant(P(-149,176),P(-79,176),12.6f,17.38f,2.83f);
            Equipment(P(-149,176),P(-84,176),20.19f,6,8.4f);
            Equipment(B(7,61),B(7,119),16.93f,5,8.1f);
            // Square end fins and navy gable at the west-facing terminal.
            foreach(int k in Both){
                float z=k>0?275.42f:66.54f;
                var c=P(-310.16f,z);
                Girder(c-Axis*11.39f+Y(17.34f),c+Axis*11.39f+Y(17.34f),2.35f,11.03f,Porcelain,41);
                Girder(c-Axis*10.25f+Across*k*1.15f+Y(15.68f),c+Axis*10.25f+Across*k*1.15f+Y(15.68f),.48f,8.35f,Night,18);
                if(high)for(int j=-3;j<=3;j++){
                    var m=c+Axis*j*2.94f+Across*k*1.49f;
                    Beam(m+Y(7.23f),m+Y(15.69f),.106f,Graphite,41,4);
                }
            }
            foreach(float z in new[]{119.4f,137.12f}){
                Girder(P(-298.84f,z)+Y(18.39f),P(-281.31f,z)+Y(18.39f),4.66f,12.85f,Graphite,40);
                Girder(P(-298.78f,z)+Y(18.46f),P(-296.96f,z)+Y(18.46f),5.49f,12.09f,Sun,42);
                Girder(P(-192,z+3.41f)+Y(18.01f),P(-190.68f,z+3.41f)+Y(18.01f),2.66f,11.65f,Sun,42);
            }
            if(!high)return;
            for(int j=0;j<3;j++){
                var q=P(-310.9f,100.28f+68.4f*j);
                Equipment(q-Across*14,q+Across*14,16.75f,3,4.88f);
            }
            for(int j=0;j<2;j++){
                var v=P(-112+j*2.93f,91.29f);
                Beam(v+Y(19.66f),v+Across*33+Y(19.66f),.47f,Seam,41,8);
            }
            // The long glazed link to gates G is finer than the lounge.
            for(int j=0;j<9;j++){
                var m=P(-12.59f,-448.6f-j*25.26f);
                Girder(m-Axis*4.22f+Y(12.04f),m+Axis*4.22f+Y(12.04f),.86f,1.34f,Chalk,41);
            }
        }


        // Three independent covered pedestrian spans. The two cable-stayed
        // walkways flank the 19 m wide transfer bridge to the T123 hub.
        void Forecourt()
        {
            Footbridge(B(7,-147.24f),B(7,-268),19,true);
            Footbridge(B(-75.3f,-149.3f),B(-45.82f,-268),5.82f,false);
            Footbridge(B(89.71f,-149.1f),B(65.06f,-267),5.91f,false);
            // Continuous commercial vehicle shelter along the arrivals curb.
            var a=B(-55,-177.13f);var b=B(62,-177.13f);
            Girder(a+Y(6.43f),b+Y(6.43f),5.89f,.49f,Pearl,40);
            if(high){
                for(int j=0;j<10;j++){
                    var p=Vector3.Lerp(a,b,(j+.5f)/10)-Front*.25f;
                    if(!Free(p,3.68f))continue;
                    Beam(p-Y(1.99f),p+Y(6.11f),.22f,Silver,41,8);
                    Beam(p+Y(4.15f),p-Front*2.35f+Y(6.16f),.13f,Silver,41,5);
                }
            }
        }
        void Footbridge(Vector3 a,Vector3 b,float width,bool main)
        {
            Vector3 side=Right(b-a);var d=(b-a).normalized;
            float h=main?11.2f:8.56f;
            float rise=main?4.6f:3.69f;
            float r=width*.5f;
            Girder(a+Y(h),b+Y(h),width,main?1.21f:.97f,0xc5c5bb,43);
            Girder(a+Y(h+rise-.28f),b+Y(h+rise-.28f),width-.58f,rise-.28f,main?0x576c73:Pane,18);
            // Shallow roof vault and matching end returns, formed along the span.
            int n=high?10:4;
            for(int j=0;j<n;j++){
                float u=2f*j/n-1,v=2f*(j+1)/n-1;
                Vector3 m=side*(r+.34f)*u+Y(h+rise+.79f*(1-u*u));
                Vector3 q=side*(r+.34f)*v+Y(h+rise+.79f*(1-v*v));
                Quad(a+m,b+m,b+q,a+q,Pearl,40);
                Quad(b+m-Y(.33f),a+m-Y(.33f),a+q-Y(.33f),b+q-Y(.33f),Concrete,41);
                foreach(int k in Both){
                    Vector3 p=k==1?b:a;
                    var x=p+m;var z=p+q;
                    var c=x+Y(h+rise-1-x.y);var e=z+Y(h+rise-1-z.y);
                    if(k>0)Quad(c,e,z,x,Chalk,41);else Quad(e,c,x,z,Chalk,41);
                }
            }
            foreach(int k in Both){
                var t=side*k*(r+.16f);
                Girder(a+t+Y(h+rise+.04f),b+t+Y(h+rise+.04f),.51f,.6f,Silver,41);
                if(!high)continue;
                Girder(a+t+Y(h+.29f),b+t+Y(h+.29f),.69f,.69f,Chalk,41);
                Girder(a+t+Y(h+rise*.44f),b+t+Y(h+rise*.44f),.21f,.18f,Pearl,41);
                int bays=main?26:17;
                for(int i=0;i<bays;i++){
                    var e=Vector3.Lerp(a,b,(float)i/bays)+t;
                    var c=Vector3.Lerp(a,b,(float)(i+1)/bays)+t;
                    Beam(e+Y(h),e+Y(h+rise),main?.152f:.108f,Pearl,41,5);
                    if(main&&i%5!=0)continue;
                    Beam(e+Y(h+(i%2==0?0:rise)),c+Y(h+(i%2==0?rise:0)),.126f,Porcelain,41,4);
                }
            }
            // Bearings sit behind the curb. Stays land on the deck edge,
            // leaving the road itself free of towers and intermediate posts.
            if(main){
                for(int j=0;j<3;j++){
                    Vector3 c=Vector3.Lerp(a,b,.26f+.28f*j);
                    foreach(int k in Both){
                        var p=c+side*k*6.37f;
                        if(!Free(p,4.2f))continue;
                        Beam(p-Y(2.5f),p+Y(h-.96f),.92f,Concrete,43,high?10:5);
                        if(high)Girder(p-side*2.7f+Y(h-.93f),p+side*2.7f+Y(h-.93f),2.66f,.92f,Chalk,43);
                    }
                }
                return;
            }
            foreach(float f in new[]{.17f,.83f}){
                var p=Vector3.Lerp(a,b,f);
                foreach(int s in Both){
                    var x=p+side*s*(r+.45f);
                    var tip=x+Y(31.24f);
                    Beam(x+Y(Free(x,3.84f)?-2.13f:h-.95f),tip,.34f,Pearl,41,high?8:4);
                    for(int j=0;j<(high?3:1);j++){
                        float t=(f>.5f?-1:1)*(28.81f+j*5.95f);
                        Beam(tip-Y(2.81f-j*1.05f),x+Y(h+.13f)+d*t,.079f,Pearl,41,5);
                    }
                    Beam(tip-Y(.95f),x+Y(h+.15f)+d*(f>.5f?18:-18),.112f,Porcelain,41,5);
                }
                Beam(p-side*(r+.42f)+Y(28.65f),p+side*(r+.42f)+Y(28.65f),.2f,Silver,41,5);
            }
        }


        void Parking()
        {
            for(int i=0;i<4;i++){
                bool south=i==3;var plan=south?SouthDeck[0]:Extra[i];
                float top=i==0||south?33:25;
                int floors=top==33?8:6;
                // Keep the long slots, entry cut-out, ramp courts and central
                // voids open. The mapped garage boundaries include both rings.
                for(int j=1;j<=floors;j++){
                    if(!high&&j!=1&&j!=3&&j!=floors)continue;
                    float y=south?5.82f+3.88f*(j-1):j==1?5.81f:j==2?8.6f:j==3?11.2f:Mathf.Lerp(11.2f,top,(float)(j-3)/(floors-3));
                    float slab=j==floors?.93f:j==3&&!south?.34f:.61f;
                    Cap(plan,y-slab,0x605f5d,43,true);
                    Storey(plan,y-slab,y,j==floors?Chalk:Concrete,43);
                    Cap(plan,y,j==floors?0x838686:0x706f6b,43);
                }
                int first=0;
                foreach(int end in plan.End){
                    for(int k=first;k<end;k+=2){
                        var a=At(plan.Rim,k);var b=At(plan.Rim,k+2==end?first:k+2);
                        float l=(a-b).magnitude;
                        if(l<4)continue;
                        if(high)Girder(a+Y(top+.7f),b+Y(top+.7f),.44f,.86f,Chalk,43);
                        int count=Mathf.Max(1,Mathf.RoundToInt(l/(high?10.15f:20)));
                        for(int j=0;j<count;j++){
                            Vector3 m=Vector3.Lerp(a,b,(j+.36f)/count)+Right(b-a)*.67f;
                            if(!Free(m,south?4.62f:4.15f)||!OffRoute(m))continue;
                            Beam(m-Y(2.26f),m+Y(top-.28f),high?.66f:.91f,0xc0beb4,43,4);
                        }
                    }
                    first=end;
                }
            }
            // Central transfer concourse and full-height lift and stair banks.
            Girder(B(7,-350)+Y(11.21f),B(7,-257)+Y(11.21f),21.09f,.86f,Concrete,43);
            Girder(B(7,-350)+Y(16.87f),B(7,-259)+Y(16.87f),20.46f,5.68f,Slate,18);
            Girder(B(7,-350)+Y(17.47f),B(7,-259)+Y(17.47f),21.68f,.74f,Pearl,40);
            foreach(int k in Both){
                var a=B(7+12.55f*k,-344);var b=B(7+12.55f*k,-322);
                Girder(a+Y(27.23f),b+Y(27.23f),5.66f,21.64f,Porcelain,40);
                Girder(a+Y(25.88f),b+Y(25.88f),6.3f,17.27f,Pane,18);
                if(high)for(int j=0;j<7;j++){
                    var p=B(7+9.84f*k,-342+8.04f*j);
                    Beam(p+Y(11.15f),p+Y(17.09f),.14f,Silver,41,5);
                }
            }
            MarkParking();
            Hotel();
            // The north and south turnouts serve six and seven parking levels.
            for(int n=1;n<7;n++){
                if(!high&&n%2==0)continue;
                if(n<6)Ramp(Helix[0],5.82f+3.88f*(n-1),5.82f+3.88f*n);
                Ramp(Helix[1],5.82f+3.88f*(n-1),5.82f+3.88f*n);
            }
            foreach(float z in new[]{-558.27f,-637.62f})
                foreach(int k in Both){
                    Vector3 p=P(169.24f+k*8.42f,z);
                    if(Free(p,3.81f))Beam(p-Y(2),p+Y(27.2f),.82f,Concrete,43,6);
                }
            if(!high)return;
            // Broad sun screens on the west elevation of the T4 garage.
            for(int i=0;i<18;i++){
                var p=P(85.4f,-679+i*8.47f);
                Girder(p-Axis*.62f+Y(33.09f),p+Axis*.81f+Y(33.09f),1.04f,22.46f,i%4==0?Silver:Slate,41);
            }
        }
        static bool OffRoute(Vector3 p)
        {
            for(int i=0;i<Drive.Length;i++){
                float[] run=Drive[i];float w=Sizes[i][0]*.5f+1.04f;
                for(int j=3;j<run.Length;j+=3){
                    Vector3 a=At(run,j-3),d=At(run,j)-a;
                    float t=Mathf.Clamp01(Vector3.Dot(p-a,d)/Mathf.Max(d.sqrMagnitude,.01f));
                    if((a+d*t-p).sqrMagnitude<w*w)return false;
                }
            }
            return true;
        }
        void Ramp(float[] trace,float start,float finish)
        {
            float total=0,s=0;
            for(int j=2;j<trace.Length;j+=2)total+=(At(trace,j)-At(trace,j-2)).magnitude;
            for(int j=2;j<trace.Length;j+=2){
                var a=At(trace,j-2);var b=At(trace,j);
                float len=(b-a).magnitude;
                var p=a+Y(Mathf.Lerp(start,finish,s/total));s+=len;
                var q=b+Y(Mathf.Lerp(start,finish,s/total));
                Vector3 u=Side(trace,j-2)*2.82f,v=Side(trace,j)*2.82f;
                Quad(p-u,q-v,q+v,p+u,0x767778,43);
                Quad(p+u-Y(.5f),q+v-Y(.5f),q-v-Y(.5f),p-u-Y(.5f),Slate,43);
                foreach(int k in Both)Girder(p+u*k+Y(.86f),q+v*k+Y(.86f),.53f,1.48f,Chalk,43);
            }
        }
        // The hotel spans the short-term garage on a series of isolated
        // concrete frames. The guest wings leave the outer two bays open below.
        void Hotel()
        {
            Plan p=Extra[4];
            Cap(p,28.42f,Concrete,43,true);
            Storey(p,28.42f,29.77f,Chalk,43);
            Storey(p,29.77f,38.08f,0x43535a,18);
            Layer(p,38.08f,40,Porcelain,40);
            Girder(B(-41,-272)+Y(28.48f),B(57,-272)+Y(28.48f),24.14f,6.88f,0xdad6ca,41);
            Girder(B(14,-249.8f)+Y(41.7f),B(14,-287.2f)+Y(41.7f),15.55f,24.59f,Porcelain,40);
            Girder(B(14,-251.11f)+Y(36.83f),B(14,-251.8f)+Y(36.83f),10.77f,16.2f,Shadow,18);
            foreach(int k in Both){
                float z=k==1?-259.41f:-284.01f;
                var a=B(-66.43f,z);var b=B(90.75f,z);
                Girder(a+Y(34.62f),b+Y(34.62f),2.43f,.94f,Porcelain,40);
                Girder(a+Y(29.84f),b+Y(29.84f),2.16f,.96f,Porcelain,40);
                Girder(a+Y(38.52f),b+Y(38.52f),2.18f,.69f,Porcelain,40);
                for(int j=0;j<=20;j++){
                    var q=Vector3.Lerp(a,b,j*.05f);
                    if(j%2==0&&Free(q)&&OffRoute(q))
                        Beam(q-Y(2.55f),q+Y(29.29f),.82f,Chalk,43,4);
                    if(!high&&j%4!=0)continue;
                    Girder(q-Front*1.48f+Y(39.26f),q+Front*1.48f+Y(39.26f),j%5==0?1.26f:.79f,9.85f,Porcelain,41);
                    if(high&&j!=20){
                        for(int d=1;d<4;d++){
                            var u=q+Diagonal*d*1.961f+Front*k*.32f;
                            Beam(u+Y(29.63f),u+Y(38.54f),.09f,Aluminium,41,4);
                        }
                    }
                }
            }
            Equipment(B(-52,-271),B(-21,-271),39.93f,3,5.77f);
            Equipment(B(52,-271),B(76,-271),39.93f,3,6.51f);
        }


        // The FBO is two unequal hangars wrapped by one returning roof.
        // A broad dip over the lounge rises again above the two lift doors.
        static float JetHeight(float x,float z)
        {
            float s=(z-43)*.023f,t=(x+53)*.031f,u=(z+49)*.029f;
            return 12.6f+6.96f*Mathf.Exp(-s*s)+3.84f*Mathf.Exp(-t*t-u*u)
                +.031f*(x+12)+.045f*Mathf.Max(0,-z-60)+.041f*Mathf.Max(0,z-76);
        }
        static Vector3 Soar(float x,float z)=>P(x,z)+Y(JetHeight(x,z));
        static Vector3 SkinN(float x,float z)
        {
            return (Y(1)-Axis*(JetHeight(x+.5f,z)-JetHeight(x-.5f,z))
                -Across*(JetHeight(x,z+.5f)-JetHeight(x,z-.5f))).normalized;
        }
        void Jet()
        {
            float[] skin=high?SkinFine:SkinWide;int[] tris=high?FacetsFine:FacetsWide;
            var points=new Vector3[skin.Length/2];var norm=new Vector3[points.Length];
            for(int j=0;j<points.Length;j++){
                float x=skin[2*j],z=skin[2*j+1];
                points[j]=Soar(x,z);norm[j]=Rotate(SkinN(x,z),yaw);
            }
            Vector3 t=Y(.71f);
            for(int j=0;j<tris.Length;j+=3){
                int a=tris[j],b=tris[j+1],c=tris[j+2],i=m.V.Count;
                Vector3 p=points[a],q=points[b],r=points[c];
                Triangle(p,q,r,0xd9dfe2,40);
                m.Normals[i]=norm[a];m.Normals[i+1]=norm[b];m.Normals[i+2]=norm[c];
                Triangle(p-t,r-t,q-t,0xb0ada2,41);
                m.Normals[i+3]=-norm[a];m.Normals[i+4]=-norm[c];m.Normals[i+5]=-norm[b];
            }
            float[] eave=Eave[0].Rim;
            for(int i=0;i<eave.Length;i+=2){
                int k=(i+2)%eave.Length;
                Vector3 a=Soar(eave[i],eave[i+1]),b=Soar(eave[k],eave[k+1]);
                Quad(a-t,b-t,b,a,Silver,41);
                if(high)Beam(a-t,b-t,.103f,Shadow,41,5);
            }
            Layer(BasePlan[0],-2.68f,.097f,0x8e8d87,43);
            float[] wall=JetRim[0].Rim;
            for(int i=0;i<wall.Length;i+=2){
                int k=(i+2)%wall.Length;
                float x=(wall[i]+wall[k])*.5f,z=(wall[i+1]+wall[k+1])*.5f;
                Vector3 a=P(wall[i],wall[i+1]),b=P(wall[k],wall[k+1]);
                Vector3 c=Soar(wall[i],wall[i+1])-Y(.49f),d=Soar(wall[k],wall[k+1])-Y(.49f);
                bool main=x<3&&x>-6&&z>6&&z<78;
                bool small=z>-49&&z<-41&&x<-28&&x>-64;
                bool apron=x<4&&z>-50;
                bool lobby=z<-54&&x<34&&x>-45;
                if(main||small){
                    // Clear aperture, lintel and inset lift leaf. Both doors
                    // remain partially open with a structural return visible.
                    float y=main?13.31f:11.94f;
                    Vector3 inboard=Right(b-a);
                    Quad(a+Y(y),b+Y(y),d,c,Silver,40);
                    Girder(a+Y(y+.17f),b+Y(y+.17f),2.07f,.57f,Porcelain,41);
                    if(main&&z<32){
                        Vector3 m=inboard*.38f;
                        Quad(a+m,b+m,b+m+Y(y),a+m+Y(y),0xbfc4c5,40);
                        if(high)Beam(a+m*.58f,a+m*.58f+Y(y),.086f,Graphite,41,5);
                    }
                    if(high){
                        Vector3 m=-inboard*6.62f;
                        Beam(a+m+Y(c.y-.29f),b+Y(d.y-.16f),.099f,Graphite,41,5);
                        Beam(b+m+Y(d.y-.29f),a+Y(c.y-.16f),.099f,Graphite,41,5);
                    }
                    continue;
                }
                bool glass=lobby||apron||z>85||x>45&&z<15;
                float y1=glass?(lobby?1.43f:.69f):4.15f;
                Quad(a,b,b+Y(y1),a+Y(y1),lobby?Flint:Concrete,43);
                Quad(a+Y(y1),b+Y(y1),d,c,glass?(lobby?0x303f43:0x6a8186):0xb8bdbe,glass?18:40);
                if(!high)continue;
                Vector3 outface=-Right(b-a);
                Beam(a+outface*.071f+Y(y1),c+outface*.071f,glass?.114f:.078f,glass?Charcoal:Seam,41,5);
                if(glass)Girder(a+outface*.1f+Y(6.66f),b+outface*.1f+Y(6.66f),.32f,.21f,Graphite,41);
                if(lobby){
                    for(int j=0;j<5;j++){
                        var p=Vector3.Lerp(a,b,j*.2f)+outface*.31f;
                        var v=Vector3.Lerp(c,d,j*.2f)+outface*.45f;
                        Beam(p+Y(6.22f),v,.098f,0x936e4b,41,4);
                    }
                    if(i%4==0){
                        Beam(a+outface*1.36f,c+Across*.77f+Axis*2.45f,.33f,0x694d38,41,6);
                        Beam(a+outface*1.36f,c+Across*.77f-Axis*2.45f,.33f,0x694d38,41,6);
                    }
                }
            }
            // Continuous dark glazed rear truss bay, with a genuinely open
            // apron side. The long-span bracing is above the aircraft envelope.
            Interior(P(44.8f,1),P(44.8f,83),14.18f,10,-Axis);
            Interior(P(-66,-75),P(-19,-77),12.09f,7,Across);
            Interior(P(-13,-54),P(26,-10),10.62f,7,(Across-Axis).normalized);
            if(!high)return;
            for(int i=0;i<7;i++){
                float z=7.6f+11.54f*i;
                for(int j=0;j<4;j++){
                    float x=1.2f+j*10.8f;
                    var a=Soar(x,z)-Y(1.12f);var b=Soar(x+10.8f,z)-Y(1.12f);
                    Beam(a,b,.169f,Aluminium,41,5);
                    Beam(a-Y(1.25f),b-Y(1.25f),.14f,Aluminium,41,5);
                    Beam(a-Y(1.25f),b,.127f,Porcelain,41,5);
                }
            }
        }
        void Interior(Vector3 a,Vector3 b,float h,int bays,Vector3 face)
        {
            Girder(a+Y(h),b+Y(h),.7f,h,Night,18);
            Girder(a+Y(h+.42f),b+Y(h+.42f),1.2f,.57f,Porcelain,41);
            if(!high)return;
            Vector3 c=a+face*.6f;
            for(int j=0;j<bays;j++){
                var d=Vector3.Lerp(a,b,(j+1f)/bays)+face*.6f;
                Beam(c,c+Y(h),.21f,Chalk,41,6);
                Beam(c+Y(h),d,.104f,Seam,41,5);
                Beam(c,d+Y(h),.104f,Seam,41,5);
                c=d;
            }
        }


        void Tower()
        {
            for(int i=0;i<2;i++){
                Plan p=TowerOffice[i];
                float h=i==0?7.02f:5.81f;
                Storey(p,-2.94f,h-2.53f,0xb7b3a9,43);
                Storey(p,h-2.53f,h-.64f,Pane,18,high);
                Layer(p,h-.64f,h,Chalk,40);
            }
            Equipment(Pt(48,-16.45f),Pt(70,-19.31f),5.76f,3,4.41f);
            // Contemporary concrete shaft. The broad flared technical floor
            // is faceted and pierced by slender, recessed dark window strips.
            int n=high?16:8;
            Drum(n,5.63f,5.41f,-3.27f,46.82f,0xaaa9a3,43);
            Drum(n,5.41f,7.51f,46.79f,56.36f,0xb7b8b3,43);
            Drum(8,7.81f,9.58f,56.29f,65.18f,0xc3c1b8,43);
            Drum(8,9.61f,9.77f,65.14f,66.04f,Graphite,41);
            Drum(8,6.45f,6.43f,66.02f,68.49f,Night,18);
            Cab(Vector3.zero,68.31f,7.06f,8.76f,4.93f,75.02f);
            if(high){
                for(int j=0;j<8;j++){
                    float angle=(j+.5f)*Mathf.PI*.25f;
                    var dir=Pt(Mathf.Cos(angle),Mathf.Sin(angle));var lat=Right(dir);
                    Vector3 a=dir*7.58f+Y(57.83f),b=dir*8.67f+Y(63.86f);
                    Quad(a-lat*1.12f,a+lat*1.12f,b+lat*1.4f,b-lat*1.4f,Slate,18);
                    foreach(int k in Both)Beam(a+lat*k*1.14f,b+lat*k*1.48f,.19f,0x898e8d,43,4);
                    Beam(a+Y(-.4f)-lat*1.48f,a+Y(-.4f)+lat*1.48f,.14f,Shadow,41,4);
                    Beam(dir*5.6f,dir*5.44f+Y(46.76f),.114f,0x9c9d98,43,5);
                }
                Rail(Vector3.zero,9.28f,66.05f,8);
            }
            // The smaller retired cab stands to the east on a white post.
            var old=Pt(80.999f,-36.5323f);
            Drum(8,3.14f,3.12f,-3.01f,31.44f,Porcelain,43,old.x,old.z);
            Drum(8,3.17f,7.15f,31.39f,34.19f,Chalk,43,old.x,old.z);
            Drum(8,7.21f,7.21f,34.13f,36.18f,Shadow,18,old.x,old.z);
            Drum(8,7.32f,7.41f,36.14f,39.98f,Pearl,40,old.x,old.z);
            Drum(8,7.13f,7.13f,39.94f,41.01f,Pane,18,old.x,old.z);
            Drum(8,7.43f,7.55f,40.98f,42.05f,Porcelain,41,old.x,old.z);
            Cab(old,41.96f,4.65f,5.58f,3.82f,47.00f);
            if(high)Rail(old,7.38f,42.03f,8);
        }
        void Cab(Vector3 c,float y,float r,float w,float h,float top)
        {
            int n=high?16:8;
            Drum(n,r,w,y,y+h,0x203941,18,c.x,c.z);
            Drum(n,w+.18f,w+.31f,y+h-.08f,y+h+.52f,0x2a333a,41,c.x,c.z);
            Drum(n,w+.31f,w*.81f,y+h+.49f,top,0x767674,41,c.x,c.z);
            if(!high)return;
            for(int i=0;i<n;i++){
                float a=i*Mathf.PI*2/n;
                var d=Pt(Mathf.Sin(a),Mathf.Cos(a));
                Beam(c+d*r+Y(y),c+d*w+Y(y+h),.103f,0x222d33,42,5);
                if(i%3==0){
                    var v=c+d*(w*.74f);
                    Beam(v+Y(top-.4f),v+Y(top+(i%2==0?2.85f:1.36f)),.066f,Shadow,41,5);
                }
            }
            Rail(c,w*.76f,top,n);
            var u=c+Pt(.78f,-.6f);
            Drum(10,.95f,.95f,top-.06f,top+.86f,Chalk,41,u.x,u.z);
            Beam(c+Y(top),c+Y(top+3.25f),.091f,Silver,41,6);
        }
        void Rail(Vector3 centre,float radius,float y,int n)
        {
            var q=Ring(n,radius,y,0,1,centre.x,centre.z);
            for(int i=0;i<n;i++){
                var a=q[i];var b=q[(i+1)%n];
                Beam(a,a+Y(1.15f),.055f,Shadow,41,4);
                Beam(a+Y(1.11f),b+Y(1.11f),.067f,Shadow,41,4);
            }
        }

        // The same three-dimensional road sections drive the rendered mesh
        // and the projection used to trim duplicated elevated traffic.
        static Vector3 Route(float[] lane,int k)=>V(lane[k],lane[k+2],lane[k+1]);
        static Vector3 Edge(float[] lane,int k,float w)
        {
            Vector3 p=Route(lane,k);
            if(k==0)return Right(Route(lane,3)-p)*w;
            if(k==lane.Length-3)return Right(p-Route(lane,k-3))*w;
            Vector3 a=Right(p-Route(lane,k-3)),b=Right(Route(lane,k+3)-p);
            return (a+b)*(w/Mathf.Max(1.18f,1+Vector3.Dot(a,b)));
        }
        public static RoadFloor BridgeFloor(Vector2 origin)
        {
            var deck=new RoadFloor.Deck();
            for(int i=0;i<Drive.Length;i++){
                float[] lane=Drive[i];float r=Sizes[i][0]*.5f;
                for(int j=3;j<lane.Length;j+=3){
                    Vector3 a=Route(lane,j-3),b=Route(lane,j);
                    Vector3 u=Edge(lane,j-3,r),v=Edge(lane,j,r);
                    deck.Quad(a-u,b-v,b+v,a+u);
                }
            }
            return deck.Graded(origin);
        }
        void Viaducts()
        {
            for(int i=0;i<Drive.Length;i++){
                var lane=Drive[i];
                float r=Sizes[i][0]*.5f;
                Vector3 a=Route(lane,0),u=Edge(lane,0,r),h=Y(.86f);
                for(int j=3;j<lane.Length;j+=3){
                    Vector3 b=Route(lane,j),v=Edge(lane,j,r);
                    int deck=0x737472;
                    Quad(a-u,b-v,b+v,a+u,deck,43);
                    Quad(a+u-h,b+v-h,b-v-h,a-u-h,0x777773,43);
                    Quad(a-u-h,b-v-h,b-v,a-u,Concrete,43);
                    Quad(b+v-h,a+u-h,a+u,b+v,Concrete,43);
                    Vector3 d=(b-a).normalized;
                    if(high&&r>3.47f&&(b-a).sqrMagnitude>4.56f){
                        Vector3 c=Vector3.Lerp(a,b,.14f)+Y(.028f),e=Vector3.Lerp(a,b,.73f)+Y(.028f);
                        Girder(c,e,.131f,.054f,0xede4c9,42);
                    }
                    foreach(int k in Both){
                        if(Sizes[i][k<0?1:2]==0)continue;
                        Vector3 x=a+u*k*.961f,z=b+v*k*.961f;
                        // Stop the edge rail before the short transitions.
                        if(Merge[i][(j/3-1)*2+(k==1?1:0)]>0)continue;
                        if(!high){
                            Vector3 p=x+Y(.8f),q=z+Y(.8f);
                            if(k>0)Quad(z,x,p,q,Chalk,43);else Quad(x,z,q,p,Chalk,43);
                            continue;
                        }
                        Girder(x-d*.09f+Y(.61f),z+d*.09f+Y(.61f),.4f,.73f,Chalk,43);
                        Beam(x+Y(.92f),z+Y(.92f),.057f,Silver,41,4);
                        Beam(z+Y(.57f),z+Y(.92f),.057f,Silver,41,4);
                    }
                    a=b;u=v;
                }
            }
            foreach(var post in Supports){
                Vector3 p=At(post,0),q=At(post,2),d=Right(q-p);
                float h=post[4]-.66f,w=post[5]*.45f;
                if(!high){
                    Beam(p-Y(2.73f),p+Y(h),.93f,Concrete,43,4);
                    continue;
                }
                Drum(10,.75f,.74f,-3.21f,h-.47f,0xaba99e,43,p.x,p.z);
                Girder(p-d*w+Y(h),p+d*w+Y(h),1.59f,.85f,Concrete,43);
                if(high)foreach(int s in Both)
                    Beam(p+Y(h-2.26f),p+d*s*w*.74f+Y(h-.59f),.36f,0xbab9ac,43,5);
            }
        }


        void Boarding()
        {
            foreach(var path in Fixed){
                for(int i=2;i<path.Length;i+=2){
                    var a=At(path,i-2);var b=At(path,i);
                    var u=(b-a).normalized;
                    Girder(a-u*.35f+Y(10.6f),b+u*.35f+Y(10.6f),4.83f,4.69f,Chalk,40);
                    if(!high)continue;
                    Girder(a+Y(9.94f),b+Y(9.94f),4.99f,2.07f,Pane,18);
                    Girder(a+Y(10.9f),b+Y(10.9f),5.12f,.43f,Silver,41);
                    int c=Mathf.CeilToInt((b-a).magnitude/18.84f);
                    for(int k=0;k<c;k++){
                        var p=Vector3.Lerp(a,b,(k+.69f)/c);
                        if(!Free(p))continue;
                        Beam(p-Y(2.2f),p+Y(6.5f),.67f,Concrete,43,8);
                        foreach(int sign in Both)Beam(p+Y(3.73f),p+Y(6.04f)+Right(u)*sign*1.79f,.24f,Chalk,43,5);
                    }
                }
            }
            if(high)foreach(var g in Arms){
                Vector3 v=At(g,0);
                Drum(10,2.31f,2.31f,5.79f,10.14f,0xa6a9a8,40,v.x,v.z);
                Drum(10,2.42f,2.42f,10.12f,10.37f,Porcelain,41,v.x,v.z);
            }
            Sleeves();
        }
        static bool Free(Vector3 p,float r=3.82f)
        {
            foreach(float[] line in Service)if(NearPath(line,p.x,p.z,r))return false;
            return true;
        }

        // Only the top and flanks are visible at the distant switch. The
        // final head gets an end plate so the sleeve stays closed in silhouette.
        void DistantSpan(Vector3 a,Vector3 b,float w,float h,bool cap)
        {
            Vector3 s=Right(b-a)*(w*.5f),d=Y(h);
            Quad(a-s,b-s,b+s,a+s,Aluminium,40);
            Quad(a-s-d,b-s-d,b-s,a-s,Seam,41);
            Quad(b+s-d,a+s-d,a+s,b+s,Seam,41);
            if(cap)Quad(b-s-d,b+s-d,b+s,b-s,Night,41);
        }
        void Sleeves()
        {
            foreach(var path in Arms){
                Vector3 end=At(path,path.Length-2);
                float length=0;
                for(int i=2;i<path.Length;i+=2)length+=(At(path,i)-At(path,i-2)).magnitude;
                float top=9.75f;
                for(int i=2;i<path.Length;i+=2){
                    Vector3 a=At(path,i-2),b=At(path,i),u=(b-a).normalized;
                    float l=(b-a).magnitude,next=top-1.44f*l/length;
                    Vector3 c=a-u*.31f+Y(top),d=b+u*.31f+Y(next);
                    float width=3.41f+.37f*(top-8.31f);
                    if(high)Girder(c,d,width,3.24f,Aluminium,40);
                    else DistantSpan(c,d,width,3.24f,i==path.Length-2);
                    top=next;
                    if(!high)continue;
                    Girder(c+Y(.095f),d+Y(.095f),width+.17f,.31f,Pearl,41);
                    if(l<1.21f)continue;
                    Vector3 r=Right(u)*(width*.5f+.051f);
                    Quad(c-r-Y(2.16f),d-r-Y(2.16f),d-r-Y(.83f),c-r-Y(.83f),Pane,18);
                    Quad(d+r-Y(2.16f),c+r-Y(2.16f),c+r-Y(.83f),d+r-Y(.83f),Pane,18);
                    if(l>9){
                        Vector3 m=(c+d)*.5f;
                        Girder(m-u*.46f,m+u*.46f,width+.22f,3.31f,Seam,41);
                        Girder(c-Y(3.07f),d-Y(3.07f),1.33f,.49f,Shadow,41);
                    }
                }
                if(!high)continue;
                Vector3 dir=(end-At(path,path.Length-4)).normalized;
                Girder(end-dir*1.64f+Y(8.17f),end+dir*.63f+Y(8.17f),3.99f,3.69f,Night,40);
                Girder(end-dir*1.44f+Y(8.49f),end+dir*.26f+Y(8.49f),4.23f,.43f,Zinc,41);
                foreach(int k in Both){
                    Vector3 p=end-dir*2.68f+Right(dir)*1.21f*k;
                    if(!Free(p,3.86f))continue;
                    Beam(p+Y(.47f),p+Y(5.44f),.24f,Seam,41,6);
                    Box(1.41f,.73f,-.13f,1.21f,Night,42,p.x,p.z,Mathf.Atan2(dir.z,dir.x));
                }
            }
        }


        // All masks use the hub's east/north frame. The control campus
        // and the southern FBO each have an independent terrain datum.
        public static bool Covers(float east,float north)
        {
            float x=east-TowerX,z=north-TowerZ;
            if(x>-40&&x<134&&z>-52&&z<28){
                if(x*x+z*z<107f)return true;
                float a=x-81f,b=z+36.532f;
                if(a*a+b*b<62.8f)return true;
                foreach(var p in TowerOffice)if(p.Has(x,z))return true;
                return false;
            }
            if(north<-2025&&north>-2310&&east>449&&east<680)
                return BasePlan[0].Has(east-JetX,north-JetZ);
            if(east<-505||east>551||north<-820||north>415)return false;
            foreach(Plan p in Shell)if(p.Has(east,north))return true;
            foreach(Plan p in Extra)if(p.Has(east,north))return true;
            foreach(float[] p in Fixed)if(NearPath(p,east,north,2.61f))return true;
            foreach(float[] p in Arms)if(NearPath(p,east,north,2.29f))return true;
            return false;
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

        static readonly int[] Both={-1,1};

        // Closed rectangular box girder between arbitrary 3D points, including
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
        static readonly float[][] Merge={
            new float[]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1,0,1,0,0,0,0,0,0,0,0,1,0},
            new float[]{1,1,0,0,0,0,0,0,0,0,0,0},
            new float[]{1,1,0,0,0,0,0,0},
            new float[]{1,0,1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1,0,1,0,0,0,0,0,0,0},
            new float[]{0,0,0,0,0,0,0,1,1,1},
            new float[]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
            new float[]{1,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
            new float[]{1,1,0,1,0,1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0}
        };
        static readonly Plan[] SouthDeck={
            new Plan(new float[]{142.56f,-468.11f,161.54f,-465.51f,161.79f,-467.11f,224.40f,-457.71f,254.21f,-656.42f,232.09f,-659.46f,186.62f,-666.44f,163.66f,-510.80f,149.04f,-512.84f},new int[]{18},new int[]{0,1,2,7,3,4,5,6,7,7,8,0,3,7,2,4,5,7,2,7,0})
        };
        static readonly float[][] Helix={
            new float[]{233.99f,-521.37f,257.48f,-518.07f,259.91f,-518.16f,262.10f,-518.86f,263.64f,-520.29f,264.56f,-522.09f,265.27f,-527,264.90f,-528.92f,264.16f,-530.79f,262.61f,-532.28f,260.11f,-533.20f,243.19f,-535.65f,241.35f,-535.37f,239.42f,-534.28f,237.94f,-532.56f,237.44f,-530.81f,236.65f,-525.25f,236.43f,-523.63f,235.78f,-522.26f,234.59f,-520.94f,233.32f,-520.51f,231.78f,-520.48f},
            new float[]{249.99f,-613.18f,249.61f,-610.33f,248.72f,-604.10f,248.97f,-602.77f,249.58f,-601.06f,251.12f,-599.49f,252.78f,-598.82f,269.55f,-596.22f,271.72f,-596.37f,273.25f,-596.95f,274.73f,-598.18f,275.60f,-600,276.35f,-605.29f,276.23f,-607.17f,275.42f,-609.19f,273.93f,-610.59f,272.13f,-611.35f,247.32f,-615.09f}
        };
        static readonly float[][] Arms={
            new float[]{-85.09f,99.84f,-38.39f,65.24f,-37.09f,65.84f,-34.39f,65.44f,-32.99f,65.74f,-32.69f,83.34f,-33.79f,85.84f},
            new float[]{-35.73f,63.94f,-35.43f,64.34f,-42.43f,83.34f},
            new float[]{-87.24f,113.12f,-63.04f,132.82f,-46.64f,149.32f,-52.24f,164.62f},
            new float[]{-91.67f,144.26f,-78.87f,178.06f,-69.77f,186.96f,-63.27f,208.56f,-66.17f,211.16f},
            new float[]{-168.70f,75.47f,-199.30f,51.67f,-212.10f,60.77f,-212.40f,62.77f,-255.20f,59.27f,-255,56.47f,-237.70f,31.77f,-234.80f,30.97f},
            new float[]{-180.90f,17.28f,-173,17.58f,-170.80f,17.28f},
            new float[]{-152.12f,63.23f,-178.42f,45.63f,-177.32f,17.43f},
            new float[]{-110.14f,69.56f,-118.04f,23.56f,-117.54f,21.66f,-96.64f,25.06f,-94.34f,25.06f},
            new float[]{-116.32f,33.93f,-92.82f,31.63f},
            new float[]{-35.67f,7.44f,-41.87f,-0.96f,-28.17f,-10.96f},
            new float[]{-249.44f,153.59f,-250.34f,154.59f,-273.04f,151.69f},
            new float[]{-160.34f,166.89f,-158.04f,178.49f,-160.24f,180.99f,-166.14f,205.89f,-169.24f,205.69f},
            new float[]{-158.77f,174.75f,-162.17f,175.45f,-195.47f,171.25f},
            new float[]{-96.97f,164.94f,-82.87f,184.04f,-77.57f,184.34f,-77.67f,187.14f,-84.67f,211.84f,-87.57f,211.74f},
            new float[]{-85.16f,180.97f,-110.46f,201.17f,-114.06f,200.67f},
            new float[]{-97.63f,169.75f,-92.93f,176.05f,-92.83f,177.45f,-109.03f,179.55f},
            new float[]{-376.33f,220.99f,-377.93f,220.79f,-394.03f,205.59f,-394.03f,202.49f},
            new float[]{-375.10f,212.80f,-376.60f,212.60f,-383.30f,199,-382.90f,195.70f},
            new float[]{-371.42f,165.12f,-374.62f,162.72f,-382.22f,135.12f,-381.62f,132.42f},
            new float[]{-368.25f,155.63f,-364.25f,131.23f},
            new float[]{-358.95f,80.24f,-362.15f,77.94f,-368.55f,52.44f,-368.45f,49.24f},
            new float[]{-355.61f,71.35f,-355.31f,69.65f,-353.81f,47.15f,-353.81f,44.85f},
            new float[]{-341.03f,12.90f,-340.83f,11.50f,-350.33f,7.50f,-349.43f,5.10f,-335.13f,2.20f,-332.23f,3.30f},
            new float[]{-346.71f,19.25f,-347.46f,19.14f,-348.33f,19.92f,-365.37f,0.71f,-370.19f,-11.83f,-367.67f,-13.67f},
            new float[]{-346.71f,19.25f,-346.59f,18.36f,-357.23f,4.47f,-361.04f,-8.83f,-359.07f,-10.94f},
            new float[]{-159.85f,169.36f,-163.46f,170.09f,-195.53f,163.78f},
            new float[]{122.77f,259.28f,125.52f,240.73f},
            new float[]{138.37f,153.20f,135.57f,171.76f,133.27f,171.42f,133.50f,170.05f},
            new float[]{129.22f,214.56f,132.10f,195.94f},
            new float[]{118.58f,301.24f,116.56f,300.92f,119.27f,283.28f},
            new float[]{117.29f,323.15f,108.65f,321.83f},
            new float[]{119.82f,305.07f,116.78f,304.63f,114.04f,322.65f},
            new float[]{150.23f,323.18f,155.85f,316.99f,156.73f,310.35f,159.47f,310.72f,162.97f,326.08f,161.94f,329.10f},
            new float[]{175.44f,303.73f,176.72f,295.17f},
            new float[]{182.37f,256.63f,183.85f,247.11f},
            new float[]{191.38f,86.57f,206.57f,88.91f,204.06f,105.72f,204.16f,107.87f},
            new float[]{174.49f,198.54f,178.25f,199.13f,189.68f,206.91f,189,212.14f},
            new float[]{180.83f,158.15f,197.16f,160.39f,196.63f,164.36f},
            new float[]{361.84f,195.80f,360.60f,195.58f,352.52f,180.32f,352.70f,178.32f},
            new float[]{409.04f,187.29f,410.39f,187.46f,418.81f,204.59f,419.04f,207.65f},
            new float[]{403.31f,188.91f,404.45f,189.63f,405.73f,208.51f,405.44f,211.59f},
            new float[]{368.09f,154.12f,366.72f,153.83f,355.65f,133.91f,355.60f,131.23f},
            new float[]{420.71f,120.27f,421.54f,120.42f,431.96f,134.71f,432.37f,137.74f},
            new float[]{413.90f,121.69f,414.90f,122.65f,413.24f,138.89f,411.95f,141.38f},
            new float[]{387.99f,258.83f,393.61f,260.20f,409.95f,270.58f,409.58f,273.51f},
            new float[]{-23.52f,-152.37f,-23.84f,-150.11f,-43.28f,-152.98f},
            new float[]{-69.38f,-159.03f,-69.67f,-157.09f,-85.68f,-159.43f},
            new float[]{-112.89f,-165.64f,-113.24f,-163.49f,-128.98f,-165.68f},
            new float[]{-156.55f,-172.06f,-156.87f,-169.87f,-173.29f,-172.16f},
            new float[]{-205.44f,-179.44f,-205.27f,-176.57f,-217.48f,-175.85f},
            new float[]{-194.45f,-209.19f,-194.17f,-211.09f,-178.04f,-211.43f},
            new float[]{-148.56f,-202.34f,-148.21f,-204.53f,-132.99f,-202.29f},
            new float[]{-67.82f,-190.38f,-67.57f,-191.82f,-54.09f,-199.02f},
            new float[]{-25.72f,-184.07f,-22.17f,-208,-18.88f,-222.90f,-16.67f,-224.25f},
            new float[]{-8.83f,-396.51f,-9.11f,-394.65f,13.19f,-391.25f,11.14f,-378.11f,-4.44f,-380.46f},
            new float[]{-25.32f,-389.05f,-26.57f,-381.48f,-34.48f,-375.88f,-50.76f,-378.27f},
            new float[]{-13.55f,-419.45f,-12.52f,-426.24f,8.81f,-437.80f}
        };
        static readonly float[][] Fixed={
            new float[]{-240.90f,97.34f,-249.46f,154.02f},
            new float[]{-323.54f,22.66f,-346.98f,19.15f},
            new float[]{-341.74f,19.98f,-340.85f,12.70f},
            new float[]{-205.10f,98.67f,-203.52f,98.91f},
            new float[]{398.58f,186.71f,400.24f,186.97f,403.31f,188.91f},
            new float[]{400.24f,186.97f,403.92f,186.55f,409.04f,187.29f},
            new float[]{411.84f,119.71f,415.09f,119.42f,420.71f,120.27f},
            new float[]{408.50f,119.19f,411.84f,119.71f,413.90f,121.69f},
            new float[]{156.73f,310.35f,141.15f,308.24f},
            new float[]{175.95f,300.26f,160.23f,297.85f},
            new float[]{182.96f,252.86f,167.20f,250.57f},
            new float[]{206.57f,88.91f,208.74f,89.19f,208.56f,90.39f},
            new float[]{120.62f,257.75f,120.46f,258.94f,122.77f,259.28f,124.83f,259.60f},
            new float[]{127.25f,213.05f,127.09f,214.25f,129.22f,214.56f,131.51f,214.90f},
            new float[]{135.57f,171.76f,137.68f,172.05f}
        };
        static readonly float[][] Service={
            new float[]{636.39f,-2014.71f,672.47f,-2263.09f},
            new float[]{-226.89f,-2240.21f,-192.02f,-2237.54f,-169.53f,-2237.60f,-145.28f,-2238.86f,453.28f,-2282.52f,630.33f,-2296.72f},
            new float[]{660.87f,-2183.48f,636.32f,-2186.96f,634.19f,-2186.25f,632.65f,-2184.01f,618.49f,-2089.54f,619.91f,-2085.60f,622.03f,-2084.29f,625.82f,-2083.35f,645.88f,-2080.70f},
            new float[]{667.71f,-2230.43f,627.74f,-2235.63f},
            new float[]{560.75f,-2291.14f,561.56f,-2266.47f},
            new float[]{636.39f,-2234.47f,630.49f,-2239.46f,610.66f,-2260.69f,606.17f,-2264.01f,601.93f,-2264.94f,598.62f,-2264.48f,596.27f,-2262.15f},
            new float[]{569.76f,119.95f,489.75f,107.70f,481.38f,111.26f,475.51f,105.09f,472.78f,103.96f,412.09f,94.42f},
            new float[]{487.13f,27.49f,474.11f,32.41f,457.85f,35.93f,443.42f,35.17f,432.79f,33.64f},
            new float[]{118.12f,-210.91f,116.21f,-208.38f,114.18f,-195.71f,113.34f,-184.28f,114.98f,-175.95f,116.56f,-172.43f,122.70f,-163.12f,210.14f,-45.28f,216.77f,-40.03f,220.94f,-38.08f,226.15f,-36.69f,246.93f,-33.76f},
            new float[]{168.06f,-172.62f,175.80f,-158.70f,184.23f,-146.59f,225.92f,-90.21f},
            new float[]{225.92f,-90.21f,231.90f,-81.16f,233.43f,-65.98f,236.32f,-59.30f,238.93f,-56.02f,242.54f,-52.85f,248.95f,-48.91f,256.19f,-45.39f},
            new float[]{120.34f,-271.97f,116.80f,-267.80f,112.73f,-261.60f,110,-254.08f,108.27f,-246.05f,100.73f,-195.25f,100.30f,-188.56f,100.87f,-182.33f,104.59f,-171.04f,109.39f,-160.95f,153.12f,-101.52f,197.97f,-39.19f,200.97f,-35.82f,212.63f,-27.27f,216.66f,-25.55f,223.15f,-24.03f,236.74f,-22.02f},
            new float[]{-387.50f,-83.95f,-378.71f,-84.70f,-353.98f,-82.31f,-342.32f,-80.23f,-331.80f,-77.02f,-309.62f,-67.93f,-296.70f,-63.53f,-284.65f,-60.18f,-260.60f,-54.96f,-192.64f,-44.63f,-190.05f,-45.08f,-180.99f,-49.16f,-178.02f,-49.60f,-156.66f,-49.68f,-92.26f,-36.25f,-89.21f,-36.03f,-62.43f,-40.03f,-60.05f,-41.74f,-27.19f,-94.56f,-26.15f,-98.05f,-22.07f,-127.06f,-20.89f,-130.10f,-19.25f,-132.62f,-16.95f,-134.18f,-13.17f,-135.15f,-8.79f,-135.67f,-0.11f,-134.39f},
            new float[]{-284.43f,107.66f,-289.64f,112.48f,-312.11f,124.95f,-315.56f,127.47f,-317.48f,129.99f,-318.47f,132.97f,-328.51f,202.80f,-327.25f,207.17f,-323.54f,212.87f,-310.34f,229.75f,-306.42f,231.86f,-300.91f,233.31f,-105.56f,262.35f,-82.02f,266.88f,-31.33f,274.52f,-19.22f,276.84f,-12.06f,279.10f,3.74f,286.22f,10.57f,290.03f,23.40f,298.90f,32.85f,306.94f,44.31f,319.74f,51.49f,329.45f,61.44f,347.25f,68.33f,364.13f,71.16f,368.89f,74.54f,372.60f,77.98f,374.78f,81.86f,375.97f,90.03f,377.30f,164.49f,387.53f,186.91f,389.52f,192.64f,389.13f,196.78f,387.75f,201.53f,384.03f,214.29f,363.29f,221,355.98f,229.87f,347.73f,239.73f,340.85f,250.20f,335.31f,260.49f,331.24f,271.56f,328.47f,279.13f,327.60f,290.06f,328.29f,381.06f,341.89f,391.42f,346.24f,432.73f,352.11f,443.86f,351.34f,559.18f,368.66f},
            new float[]{118.12f,-210.91f,118.96f,-205.29f,121.17f,-199.92f,213.29f,-74.42f,217.36f,-69.86f},
            new float[]{256.52f,-88.86f,232.83f,-71.28f},
            new float[]{254.57f,-87.42f,253.40f,-85.23f,252.59f,-80.36f,255.02f,-69.15f,256.38f,-65.28f,258.77f,-61.38f,265.17f,-53.50f,269.38f,-49.94f,273.63f,-47.61f,281.79f,-45.53f,328.21f,-39.85f,330.87f,-39.81f,337.08f,-41.58f,340.93f,-41.10f},
            new float[]{432.79f,33.64f,438.75f,9.45f},
            new float[]{414.32f,-282.34f,433.44f,-229.40f,447.09f,-187.79f,457.32f,-159.97f},
            new float[]{432.79f,33.64f,366.99f,23.87f,364.41f,39.12f,429.38f,49.33f,432.79f,33.64f},
            new float[]{124.78f,-247.75f,128.67f,-234.92f,131.53f,-227.66f,159.78f,-187.72f,168.06f,-172.62f},
            new float[]{217.36f,-69.86f,224.82f,-61.61f,228.45f,-56.64f,239.53f,-38.80f,242.85f,-35.87f,246.93f,-33.76f,336.88f,-20.89f,345.98f,-20.77f,359.79f,-22.66f,369.34f,-25.61f,378.70f,-30.86f},
            new float[]{256.19f,-45.39f,279.81f,-35.84f,291.59f,-32.32f,308.42f,-24.92f},
            new float[]{-0.60f,-94.72f,-3.63f,-99.95f,-4.59f,-103.13f,-4.66f,-105.72f,-0.55f,-132.46f,3.56f,-150.39f,4.99f,-159.32f},
            new float[]{153.81f,56.22f,116.53f,51.81f},
            new float[]{229.46f,64.94f,195.06f,60.93f},
            new float[]{377.48f,89.25f,352.36f,85.54f,327.77f,79.99f,296.69f,75.10f},
            new float[]{457.32f,-159.97f,465.54f,-138.38f},
            new float[]{307.43f,-95.31f,323.65f,-73.81f,334.07f,-63.64f,347.90f,-46.64f},
            new float[]{421.59f,-262.08f,425.05f,-235.02f,439.46f,-192.72f,439.71f,-189.48f,438.08f,-185.84f,434.56f,-180.81f,427.22f,-173.66f},
            new float[]{-309.37f,46.01f,-304.32f,47.21f,-276.71f,62.46f},
            new float[]{-277.03f,64.68f,-212.52f,73.89f,-157.64f,54.26f,-147.30f,53.46f,-113.88f,58.56f,-103.07f,62.75f,-98.43f,65.56f},
            new float[]{-98.43f,65.56f,-93.39f,69.17f,-88.02f,75.40f,-78.96f,92.18f},
            new float[]{-96.20f,161.82f,-100,162.60f,-106.11f,162.75f,-211.20f,147.36f},
            new float[]{-211.20f,147.36f,-218.07f,144.39f,-237.10f,132.78f,-284.43f,107.66f,-283.24f,104.50f,-281.50f,94.97f},
            new float[]{-78.96f,92.18f,-77.43f,95.72f,-77.03f,102.50f,-83.62f,146.38f,-85.01f,150.96f,-87.46f,155.40f,-90.90f,158.98f,-96.20f,161.82f},
            new float[]{61.44f,347.25f,61.31f,338.64f,78.69f,247.93f,83.59f,218.25f,105.27f,69.61f},
            new float[]{-296.54f,413,-277.38f,415.84f,-269.52f,422.26f,-252.36f,424.69f,-243.20f,420.90f,-191.18f,428.59f,-184.14f,434.62f,-165.32f,437.29f,-157.22f,433.60f,-114.93f,439.87f,-104.69f,440.67f,-49.54f,436.36f,-46.13f,435.55f,-43.16f,433.93f,-41.10f,431.96f,-39.31f,428.90f,-38.14f,425.40f,-35.44f,407.89f,-30.56f,389.64f,-18.18f,286.87f,-17.08f,282.30f,-11.42f,270.63f,-9.70f,265.77f,-4.19f,237.40f,-1.58f,228.37f,12.59f,189.10f,14.17f,182.24f,21.16f,134.41f,24.59f,123.99f,33.16f,104.37f,37.79f,99.42f,66.13f,78.46f,73.93f,74.71f,82.13f,72.23f,105.27f,69.61f,114.26f,69.44f,131.92f,72.11f,134.90f,71.85f,143.48f,67.73f,145.51f,65.95f,147.10f,63.66f,148.34f,55.59f},
            new float[]{239.66f,85.38f,222.06f,82.28f,204.91f,78.50f,196.07f,74.12f,193.53f,73.72f},
            new float[]{-83.06f,142.80f,-68.87f,141.72f,-53.69f,137.26f,-43.88f,136.20f,-37.91f,137.11f,-23.48f,143.45f,-18.88f,144.29f,19.25f,147.46f},
            new float[]{-279.20f,79.16f,-277.03f,64.68f},
            new float[]{-221.63f,142.21f,-216.44f,132.83f,-212.73f,122.18f,-209.04f,106.35f},
            new float[]{-206.85f,90.01f,-205.42f,78.34f,-205.70f,75.70f,-207,72.18f},
            new float[]{-248.62f,-138.45f,-237.31f,-137.79f,-227.31f,-135.94f,-203.66f,-134.70f,-149.02f,-128.10f,-24.90f,-108.52f},
            new float[]{-151.29f,53.52f,-150.66f,49.19f,-137.25f,13.54f,-129.93f,-10.63f,-122.90f,-42.78f},
            new float[]{-213.90f,-357.02f,-223.81f,-290.34f,-231.21f,-254.29f,-254.84f,-97.03f,-262.73f,-40.27f,-274.77f,2.55f,-276.74f,13.62f,-277.16f,20.76f,-276.79f,28.20f,-274.55f,41.40f,-274.57f,46.27f,-277.03f,64.68f},
            new float[]{475.24f,-161.09f,428.53f,-289.47f},
            new float[]{323.65f,-73.81f,327.83f,-58.38f,340.93f,-41.10f},
            new float[]{-164.81f,68.64f,-170.97f,65.95f,-175.61f,60.79f},
            new float[]{322.69f,100.70f,334.97f,99.36f,341.57f,96.57f,345.81f,93.21f,348.63f,84.70f},
            new float[]{-335.89f,42.31f,-331.75f,42.68f},
            new float[]{1.65f,-142.03f,16.71f,-140.21f},
            new float[]{-180.88f,62.70f,-180.02f,83.17f},
            new float[]{161.17f,48.64f,160.14f,57.03f},
            new float[]{236.74f,-22.02f,354.85f,-4.86f,426.80f,-0.85f,446.91f,-0.29f,460.65f,-1.22f,466.80f,-3.28f},
            new float[]{311.72f,-369.62f,297.08f,-361.87f,274.06f,-346.18f,266.52f,-338.46f,261.61f,-331.35f,256.07f,-320.03f,253.88f,-313.75f,252.23f,-301.77f},
            new float[]{249.88f,-840.75f,231.16f,-842.80f,214.09f,-840.87f,211.36f,-839.96f,204.86f,-836.02f,202.24f,-833.45f,200.13f,-829.75f,198.66f,-824.53f,179.10f,-695.55f},
            new float[]{374.18f,-701.82f,289.63f,-690.59f,279.21f,-689.94f,223.23f,-681.06f},
            new float[]{428.53f,-289.47f,440.63f,-295.13f,515.28f,-339.73f,687.10f,-444.21f},
            new float[]{433.44f,-229.40f,449.08f,-234.01f},
            new float[]{315.01f,-380.30f,311.72f,-369.62f,281.26f,-335.56f,270.07f,-314.95f,269,-307.79f},
            new float[]{368.65f,-407.21f,351.56f,-398.62f},
            new float[]{194.16f,-695.84f,210.81f,-806.65f,215.72f,-825.56f,217,-828.84f,218.81f,-831.32f},
            new float[]{179.10f,-695.55f,178.28f,-690.19f},
            new float[]{359.37f,-430.47f,357.73f,-409.95f,355.67f,-405.39f,351.56f,-398.62f},
            new float[]{351.56f,-398.62f,331.23f,-388.43f},
            new float[]{251.57f,-674.81f,293.82f,-680.75f,335.08f,-685.54f,348.59f,-688.15f,366.51f,-690.05f},
            new float[]{186.01f,-672.55f,189,-669.75f,191.23f,-668.80f,198.57f,-668.02f,251.57f,-674.81f},
            new float[]{219,-670.72f,215.75f,-662.02f},
            new float[]{173.68f,-660.54f,174.64f,-654.15f,168.67f,-613.43f,168.77f,-611.02f,170.25f,-608.38f,177.41f,-603.12f},
            new float[]{315.01f,-380.30f,304.04f,-383.75f,295.16f,-379.63f,289.68f,-378.82f,282.71f,-378.96f,277.97f,-380.08f,274.71f,-381.52f,270,-384.96f,266.01f,-390.89f,262.77f,-399.67f,261.88f,-406.68f},
            new float[]{321.43f,-623.64f,318.06f,-625.22f,305.06f,-634.43f,301.42f,-638.15f,299.74f,-642.25f,298.66f,-647.10f,293.82f,-680.75f},
            new float[]{156.99f,-440.39f,140.91f,-333.01f,140.41f,-326,141.65f,-310.31f,141.30f,-306.42f,138.55f,-291.16f,137.18f,-287.86f,133.20f,-282.24f},
            new float[]{315.01f,-380.30f,251.31f,-347.68f},
            new float[]{238.71f,-452.37f,170.22f,-462.33f,165.66f,-462.54f,158.40f,-461.87f,151.53f,-458.60f,148.68f,-456.14f,144.48f,-451.20f,142.08f,-443.22f,127.47f,-342.83f},
            new float[]{244.62f,-657.66f,245.95f,-668.39f,251.57f,-674.81f},
            new float[]{284.79f,-485.11f,304.90f,-622.54f,304.82f,-623.77f,303.79f,-625.37f,300.07f,-626.72f,296.81f,-625.82f,295.52f,-624.18f,294.83f,-621.90f,272.16f,-470.56f},
            new float[]{223.23f,-681.06f,198.99f,-676.47f,186.01f,-672.55f},
            new float[]{223.23f,-681.06f,220.31f,-683.72f,214.33f,-682.93f,207.16f,-683.02f,201.01f,-685.22f,197.01f,-687.85f,195.59f,-689.44f,194.39f,-691.82f,194.16f,-695.84f},
            new float[]{186.01f,-672.55f,191.40f,-682.82f,193.91f,-694.29f},
            new float[]{173.68f,-660.54f,170.18f,-654.60f,164.10f,-615.26f,163.29f,-613.27f,161.84f,-611.82f,157.81f,-610.77f,148.45f,-612.05f,146.71f,-611.78f,145.10f,-610.95f,143.26f,-608.17f,133.04f,-543.05f},
            new float[]{223.23f,-681.06f,219,-670.72f},
            new float[]{505.97f,-356.01f,505.14f,-350.15f,502.42f,-347.41f,438.65f,-308.96f,423.27f,-302.24f},
            new float[]{133.04f,-543.05f,133.13f,-540.54f,134.13f,-538.33f,137.24f,-536.44f,148.11f,-535.43f,151.60f,-536.98f,152.59f,-538.42f,163.59f,-606.79f,164.92f,-609.90f,168.67f,-613.43f},
            new float[]{210.08f,-306.11f,196.72f,-299.65f,184.11f,-292.52f,181.89f,-290.19f,180.96f,-287.63f,179.32f,-274.66f,177.72f,-269.90f,174.65f,-266.61f,155.04f,-253.19f,148.13f,-250.46f,135.08f,-247.70f,131.42f,-247.18f,124.78f,-247.75f},
            new float[]{381.48f,-371.87f,383.82f,-349.93f,400.97f,-301.13f,401.07f,-296.15f,397.57f,-290.43f},
            new float[]{371.78f,-690.47f,365.40f,-662.73f,347.49f,-575.09f,332.39f,-475.44f,330.34f,-473.30f,325.93f,-472.48f,289.59f,-477.90f,287.58f,-478.69f,285.95f,-480.44f,284.79f,-485.11f},
            new float[]{433.27f,-276.52f,433.09f,-280.24f,433.60f,-282.02f,434.87f,-283.49f,494.93f,-318.77f,496.33f,-320.09f,496.78f,-321.54f,495.12f,-327.97f},
            new float[]{173.85f,-661.42f,126.59f,-668.38f},
            new float[]{287.86f,-679.91f,291.97f,-649.75f,292.28f,-643.65f,288.48f,-616.30f},
            new float[]{291.97f,-649.75f,290.92f,-643.56f,289.67f,-640.96f,287.66f,-638.79f,274.43f,-631.31f,271.91f,-630.50f,266.59f,-630.53f,263.10f,-632.52f,262.13f,-634.30f,262.01f,-636.25f,264.98f,-654.91f},
            new float[]{428.53f,-289.47f,423.27f,-302.24f,389.18f,-398.01f,382.41f,-413.95f},
            new float[]{414.32f,-282.34f,428.53f,-289.47f},
            new float[]{449.08f,-234.01f,471.72f,-240.20f},
            new float[]{368.65f,-407.21f,374.33f,-390.13f,414.32f,-282.34f},
            new float[]{168.67f,-613.43f,171.16f,-616.11f,173.35f,-619.86f,177.19f,-630.09f,183.11f,-664.67f,186.01f,-672.55f},
            new float[]{288.48f,-616.30f,286.88f,-613.41f,283.37f,-610.99f},
            new float[]{288.48f,-616.30f,287.42f,-609.09f,291.80f,-602.74f},
            new float[]{137.24f,-536.44f,140.03f,-537.04f,141.44f,-538.12f,142.75f,-541.59f,152.50f,-607.10f,154.32f,-609.80f,156.11f,-610.55f,163.19f,-610.30f,166.20f,-611.54f},
            new float[]{178.28f,-690.19f,179.01f,-686.27f,186.01f,-672.55f},
            new float[]{178.28f,-690.19f,174.11f,-662.91f},
            new float[]{146.06f,-283.56f,133.20f,-282.24f},
            new float[]{133.20f,-282.24f,120.34f,-271.97f},
            new float[]{228.77f,-324.92f,223.44f,-315.87f,210.08f,-306.11f,208.70f,-303.01f,202.97f,-298.41f,199.12f,-289.70f,198.33f,-283.29f,198.93f,-278.67f,201.24f,-273.71f,208.81f,-263},
            new float[]{80.70f,-682.30f,80.30f,-729.58f,111.30f,-937.85f,115.64f,-944.22f,122.92f,-950.47f,127.82f,-958.89f},
            new float[]{42.36f,-421.77f,49.03f,-464.46f,55.17f,-496.67f,69.89f,-592.34f,79.84f,-668.23f},
            new float[]{127.47f,-342.83f,121.61f,-301.67f,122.74f,-278.20f,120.34f,-271.97f},
            new float[]{268.79f,-447.92f,238.71f,-452.37f},
            new float[]{238.71f,-452.37f,225.05f,-451.02f,174.19f,-458.10f,168.18f,-458.10f,165.55f,-457.31f,161,-453.89f,158.39f,-448.57f,156.99f,-440.39f},
            new float[]{331.21f,-472.36f,326.39f,-469.17f,321.60f,-468.71f,292.05f,-472.95f,288.37f,-473.92f,286.46f,-475.27f,285.29f,-477.28f,284.14f,-481.50f},
            new float[]{282.77f,-468.22f,282.73f,-471.32f,284.79f,-485.11f},
            new float[]{302.15f,-480.43f,287.93f,-482.27f,285.64f,-483.36f,284.79f,-485.11f},
            new float[]{285.44f,-489.22f,287.05f,-492.54f,290.84f,-495.02f,319.60f,-491.49f,321.78f,-492.20f,323.46f,-494.76f,341.47f,-614.62f,340.94f,-618.58f,339.70f,-620.16f,337.86f,-621.12f,301.25f,-626.57f},
            new float[]{264.98f,-654.91f,266.95f,-670.16f,273.18f,-677.77f},
            new float[]{-213.90f,-357.02f,-25.26f,-329.86f,13.72f,-322.93f},
            new float[]{-280.42f,-548.74f,-179.80f,-533.79f,-168.35f,-530.37f,55.17f,-496.67f},
            new float[]{-25.26f,-329.86f,-21.92f,-328.38f,-19.36f,-326.38f,-17,-323.70f,-15.50f,-320.71f,-5.33f,-278.84f,-4.15f,-277.10f,-2.27f,-276.23f,6.78f,-274.61f},
            new float[]{-79.92f,-375.06f,-76.95f,-394.20f,-75.63f,-396.25f,-72.94f,-396.72f,-57.85f,-394.60f,-51.10f,-395.22f,-41.69f,-393.86f},
            new float[]{-51.99f,-414.90f,-51.06f,-419.18f,-48.56f,-420.75f,-47,-420.94f,-30.66f,-418.30f},
            new float[]{-19.55f,-390.66f,-14.14f,-390.31f,-12.06f,-391.12f,-5.80f,-396.08f},
            new float[]{6.53f,-405.92f,12.34f,-411.86f,14.75f,-413.50f,25.09f,-416.66f,33.58f,-415.69f},
            new float[]{-80.70f,-370.02f,-79.92f,-375.06f},
            new float[]{-156.17f,-625.97f,69.89f,-592.34f},
            new float[]{-57.85f,-394.60f,-55.93f,-395.30f,-54.74f,-396.92f,-53.73f,-403.49f},
            new float[]{298.97f,-494.21f,306.78f,-496.17f,308.28f,-497.66f,308.90f,-499.23f,326.31f,-616.82f,325.56f,-620.57f,321.43f,-623.64f},
            new float[]{174.11f,-662.91f,173.68f,-660.54f},
            new float[]{266.89f,-437.62f,169.78f,-451.57f,164.30f,-451.02f,160.45f,-448.84f,158.55f,-446.03f,156.99f,-440.39f},
            new float[]{186.01f,-672.55f,180.60f,-670.03f,174.11f,-662.91f},
            new float[]{146.06f,-283.56f,138.61f,-277.99f,132.27f,-270.15f,129.64f,-265.58f,127.74f,-260.50f,124.78f,-247.75f},
            new float[]{124.78f,-247.75f,121.53f,-236.69f,118.12f,-210.91f},
            new float[]{251.31f,-347.68f,248.15f,-340.32f,235.98f,-329.94f,228.77f,-324.92f},
            new float[]{331.23f,-388.43f,315.01f,-380.30f},
            new float[]{228.77f,-324.92f,165.67f,-294.62f,146.06f,-283.56f},
            new float[]{-1618.78f,-18.91f,-1314.09f,-63.41f},
            new float[]{-1574.07f,-215.87f,-1568.51f,-170.32f,-1571.71f,-158.24f,-1560.84f,-88.04f},
            new float[]{-1560.84f,-88.04f,-1538.13f,-91.68f,-1533.62f,-90.69f,-1530.81f,-88.23f,-1529.56f,-84.72f,-1522.39f,-32.99f},
            new float[]{-1568.89f,-26.20f,-1555.75f,60.16f,-1554.22f,63.27f,-1551.53f,65.26f,-1547.94f,66.56f,-1539.95f,65.97f},
            new float[]{-1559.66f,36.85f,-1567.68f,38.08f,-1576.41f,38.02f,-1584.72f,35.34f},
            new float[]{-1449.10f,11.24f,-1448.91f,20.52f,-1451.08f,24.32f,-1455.02f,27.57f,-1503.15f,35.44f,-1506.89f,34.76f,-1509.79f,32.18f,-1510.88f,28.39f,-1510.88f,24.32f,-1509.10f,20.26f,-1505.59f,18,-1449.10f,11.24f}
        };
        static readonly float[][] Drive={
            new float[]{605.76f,-749.12f,0.07f,508.30f,-735.43f,7.50f,495.70f,-733.18f,8.47f,493.97f,-732.71f,8.60f,485.22f,-730.35f,8.60f,476.63f,-727.08f,8.60f,468.09f,-723.28f,8.60f,455.82f,-714.19f,8.60f,441.16f,-701.46f,8.60f,427.88f,-688,8.60f,419.17f,-676.18f,8.60f,413.60f,-667.68f,8.60f,407.99f,-655.05f,8.60f,403.94f,-638.94f,8.60f,401.69f,-621.56f,8.60f,402.10f,-530.41f,8.60f,398.34f,-474.18f,8.60f,390.55f,-456.04f,8.60f,383.01f,-443.05f,8.60f,376.61f,-436.21f,8.60f,346.79f,-420.63f,8.60f,282.37f,-389,8.60f,279.50f,-386.49f,8.60f,264.98f,-373.79f,9.46f,254.66f,-361.07f,10.20f,251.84f,-338.92f,11.20f,251.08f,-333.02f,11.20f,263.02f,-303.28f,11.20f},
            new float[]{314.39f,-404.63f,8.60f,288.56f,-382.49f,8.60f,276.27f,-366.30f,8.60f,272.47f,-353.72f,8.60f,269.35f,-338.11f,8.60f,271.50f,-326.21f,8.60f,277.82f,-314.75f,8.60f},
            new float[]{251.08f,-333.02f,11.20f,258.28f,-295.57f,11.20f,260.31f,-287.97f,11.20f,258.72f,-279.17f,11.20f,255.30f,-273.21f,11.20f},
            new float[]{295.97f,-86.54f,11.20f,329.09f,-44.53f,11.20f,337.97f,-35.77f,11.20f,379.48f,0.76f,11.20f,386.76f,4.54f,11.20f,398.60f,8.66f,11.20f,401.03f,9.51f,11.11f,432.14f,14.47f,10.01f,453.35f,17.26f,9.27f,458.63f,17.52f,9.08f,464.59f,17.32f,8.88f,469.83f,16.37f,8.69f,474.51f,15.09f,8.52f,479.60f,13.24f,8.33f,483.91f,11.23f,8.17f,487.37f,9.37f,8.03f,495.15f,3.65f,8.03f,498.75f,0.18f,8.03f,503.96f,-6.84f,8.03f,506.64f,-11.46f,8.03f,553.62f,-105.41f,8.03f,562.46f,-128.35f,8.03f,564.20f,-132.89f,7.69f,579.90f,-176.09f,4.44f,587.81f,-202.30f,2.50f,595.04f,-221.23f,1.07f,601.59f,-233.74f,0.07f},
            new float[]{278.48f,-73.58f,11.20f,294.48f,-54,11.20f,298.31f,-51.32f,11.20f,301.21f,-49.67f,11.20f,324.19f,-39.49f,11.20f,337.97f,-35.77f,11.20f},
            new float[]{424.66f,-182.68f,8.60f,427.78f,-179.37f,8.60f,431.51f,-176.73f,8.60f,435.38f,-174.64f,8.60f,439.33f,-173.38f,8.60f,443.74f,-172.65f,8.60f,448.22f,-172.79f,8.60f,453.29f,-173.69f,8.60f,458.07f,-175.25f,8.60f,482.34f,-184.67f,8.60f,495.34f,-190.31f,8.60f,499.10f,-191.93f,8.31f,510.29f,-199.68f,7.34f,588.50f,-265.90f,0.07f},
            new float[]{376.61f,-436.21f,8.60f,347.99f,-406.84f,8.60f,346.05f,-404.85f,8.37f,341.12f,-396.37f,7.57f,341.06f,-389.62f,7.03f,342.38f,-383.26f,6.50f,348.70f,-369.97f,5.30f,352.19f,-364.55f,4.77f,386.24f,-317.85f,0.07f},
            new float[]{553.62f,-105.41f,8.03f,565.89f,-124.94f,8.03f,568.22f,-128.11f,8.03f,569.33f,-129.63f,7.91f,572.19f,-132.96f,7.64f,575.03f,-135.67f,7.40f,580.47f,-139.88f,6.97f,585.46f,-142.69f,6.62f,590.09f,-144.81f,6.31f,595,-146.23f,5.99f,597.56f,-146.97f,5.72f,603.62f,-147.84f,5.11f,607.34f,-148.03f,4.74f,611.05f,-147.87f,4.37f,618.67f,-146.47f,3.60f,626.55f,-143.78f,2.77f,630.81f,-141.80f,2.30f,634.85f,-139.29f,1.83f,638.32f,-136.70f,1.40f,643,-132.36f,0.76f,647.39f,-127.01f,0.07f}
        };
        static readonly float[][] Sizes={
            new float[]{9.90f,1,1},
            new float[]{6.83f,1,1},
            new float[]{7.35f,1,1},
            new float[]{9.60f,1,1},
            new float[]{7.14f,1,1},
            new float[]{8.22f,1,1},
            new float[]{6.89f,1,1},
            new float[]{6.52f,1,1}
        };
        static readonly float[][] Supports={
            new float[]{570.86f,-744.22f,569.08f,-743.97f,2.73f,9.90f},
            new float[]{555.77f,-742.10f,553.98f,-741.85f,3.88f,9.90f},
            new float[]{534.73f,-739.15f,532.95f,-738.90f,5.48f,9.90f},
            new float[]{513.70f,-736.19f,511.92f,-735.94f,7.09f,9.90f},
            new float[]{492.82f,-732.40f,491.08f,-731.93f,8.60f,9.90f},
            new float[]{472.81f,-725.38f,471.17f,-724.65f,8.60f,9.90f},
            new float[]{461.60f,-718.48f,460.16f,-717.40f,8.60f,9.90f},
            new float[]{440.72f,-701.02f,439.45f,-699.73f,8.60f,9.90f},
            new float[]{424.94f,-684.01f,423.87f,-682.56f,8.60f,9.90f},
            new float[]{413.05f,-666.44f,412.32f,-664.80f,8.60f,9.90f},
            new float[]{405.85f,-646.54f,405.41f,-644.79f,8.60f,9.90f},
            new float[]{402.22f,-625.65f,401.99f,-623.86f,8.60f,9.90f},
            new float[]{401.77f,-604.44f,401.78f,-602.64f,8.60f,9.90f},
            new float[]{401.86f,-583.20f,401.87f,-581.40f,8.60f,9.90f},
            new float[]{401.96f,-561.96f,401.97f,-560.16f,8.60f,9.90f},
            new float[]{402.06f,-540.72f,402.06f,-538.92f,8.60f,9.90f},
            new float[]{401.37f,-519.51f,401.25f,-517.71f,8.60f,9.90f},
            new float[]{399.95f,-498.31f,399.83f,-496.52f,8.60f,9.90f},
            new float[]{398.53f,-477.12f,398.41f,-475.33f,8.60f,9.90f},
            new float[]{391.12f,-457.37f,390.37f,-455.74f,8.60f,9.90f},
            new float[]{381.12f,-441.02f,379.89f,-439.71f,8.60f,9.90f},
            new float[]{342.98f,-418.76f,341.37f,-417.97f,8.60f,9.90f},
            new float[]{323.92f,-409.40f,322.30f,-408.61f,8.60f,9.90f},
            new float[]{285.78f,-390.68f,284.17f,-389.89f,8.60f,9.90f},
            new float[]{269.25f,-377.53f,267.89f,-376.34f,9.21f,9.90f},
            new float[]{255.17f,-361.70f,254.53f,-360.09f,10.16f,9.90f},
            new float[]{292.19f,-385.60f,290.82f,-384.42f,8.60f,6.83f},
            new float[]{278.60f,-369.38f,277.52f,-367.94f,8.60f,6.83f},
            new float[]{271.64f,-349.57f,271.29f,-347.80f,8.60f,6.83f},
            new float[]{271.05f,-328.71f,271.37f,-326.93f,8.60f,6.83f},
            new float[]{257.73f,-298.41f,258.07f,-296.64f,11.20f,7.35f},
            new float[]{259.51f,-283.56f,259.19f,-281.79f,11.20f,7.35f},
            new float[]{300.93f,-80.26f,302.04f,-78.85f,11.20f,9.60f},
            new float[]{314.07f,-63.58f,315.19f,-62.17f,11.20f,9.60f},
            new float[]{327.22f,-46.90f,328.34f,-45.48f,11.20f,9.60f},
            new float[]{342.29f,-31.97f,343.64f,-30.79f,11.20f,9.60f},
            new float[]{359.74f,-16.62f,361.09f,-15.43f,11.20f,9.60f},
            new float[]{369.68f,-7.87f,371.03f,-6.69f,11.20f,9.60f},
            new float[]{392.40f,6.50f,394.10f,7.09f,11.20f,9.60f},
            new float[]{412.98f,11.41f,414.76f,11.70f,10.69f,9.60f},
            new float[]{431.98f,14.44f,433.77f,14.68f,10.02f,9.60f},
            new float[]{455.04f,17.34f,456.83f,17.43f,9.21f,9.60f},
            new float[]{475.92f,14.58f,477.61f,13.96f,8.47f,9.60f},
            new float[]{494.33f,4.25f,495.71f,3.11f,8.03f,9.60f},
            new float[]{507.15f,-12.48f,507.95f,-14.09f,8.03f,9.60f},
            new float[]{516.65f,-31.48f,517.45f,-33.09f,8.03f,9.60f},
            new float[]{526.15f,-50.48f,526.95f,-52.09f,8.03f,9.60f},
            new float[]{535.65f,-69.47f,536.45f,-71.08f,8.03f,9.60f},
            new float[]{545.14f,-88.47f,545.95f,-90.08f,8.03f,9.60f},
            new float[]{551.07f,-100.31f,551.87f,-101.92f,8.03f,9.60f},
            new float[]{562.80f,-129.24f,563.45f,-130.92f,7.96f,9.60f},
            new float[]{569.44f,-147.30f,570.05f,-148.99f,6.60f,9.60f},
            new float[]{576.69f,-167.27f,577.31f,-168.96f,5.10f,9.60f},
            new float[]{583.32f,-187.44f,583.84f,-189.16f,3.60f,9.60f},
            new float[]{283.54f,-67.38f,284.68f,-65.99f,11.20f,7.14f},
            new float[]{297.72f,-51.73f,299.25f,-50.78f,11.20f,7.14f},
            new float[]{309.61f,-45.95f,311.25f,-45.22f,11.20f,7.14f},
            new float[]{427.40f,-179.77f,428.80f,-178.65f,8.60f,8.22f},
            new float[]{446.85f,-172.75f,448.64f,-172.86f,8.60f,8.22f},
            new float[]{474.56f,-181.65f,476.24f,-182.30f,8.60f,8.22f},
            new float[]{490.50f,-188.21f,492.15f,-188.92f,8.60f,8.22f},
            new float[]{508.86f,-198.69f,510.33f,-199.72f,7.47f,8.22f},
            new float[]{525.17f,-212.28f,526.54f,-213.44f,5.96f,8.22f},
            new float[]{541.38f,-226,542.75f,-227.17f,4.45f,8.22f},
            new float[]{557.59f,-239.73f,558.96f,-240.89f,2.94f,8.22f},
            new float[]{353.41f,-412.40f,352.15f,-411.11f,8.60f,6.89f},
            new float[]{343.69f,-400.79f,342.78f,-399.23f,7.99f,6.89f},
            new float[]{344.47f,-378.85f,345.24f,-377.22f,6.10f,6.89f},
            new float[]{355.11f,-360.54f,356.17f,-359.09f,4.37f,6.89f},
            new float[]{366.45f,-345,367.51f,-343.54f,2.80f,6.89f},
            new float[]{570.87f,-131.42f,572.04f,-132.79f,7.77f,6.52f},
            new float[]{582.57f,-141.06f,584.14f,-141.94f,6.83f,6.52f},
            new float[]{606.54f,-147.99f,608.34f,-147.99f,4.82f,6.52f},
            new float[]{625.28f,-144.21f,626.96f,-143.58f,2.90f,6.52f}
        };
        static readonly Plan[] Shell={
            new Plan(new float[]{129.42f,321.77f,140.52f,312.37f,141.42f,306.67f,158.62f,308.87f,196.02f,54.87f,230.02f,60.17f,228.82f,70.37f,294.52f,80.67f,296.32f,69.57f,363.82f,79.77f,363.32f,83.67f,377.12f,85.77f,377.82f,87.37f,359.32f,212.47f,371.22f,214.27f,361.22f,280.07f,380.82f,282.77f,379.12f,293.47f,382.52f,293.87f,413.22f,87.87f,423.92f,89.47f,424.92f,82.57f,434.62f,83.97f,438.72f,57.87f,383.82f,49.17f,384.32f,46.17f,366.22f,43.17f,365.62f,46.27f,339.42f,41.67f,344.72f,8.27f,174.52f,-17.63f,164.52f,12.97f,142.02f,9.67f,127.02f,35.77f,142.72f,38.77f,143.72f,40.97f,156.82f,42.97f,156.02f,48.67f,154.52f,49.37f,155.62f,51.77f,154.02f,52.57f,155.12f,55.07f,153.62f,55.67f,154.62f,58.07f,153.02f,58.87f,154.22f,61.27f,152.62f,62.07f,153.72f,64.47f,152.22f,65.17f,153.32f,67.57f,151.72f,68.37f,152.72f,70.57f,149.92f,90.47f,155.62f,91.27f,152.72f,110.47f,146.92f,109.67f,143.22f,133.97f,149.22f,134.87f,146.52f,154.37f,140.52f,153.47f,136.82f,177.77f,142.72f,178.67f,139.82f,197.87f,134.12f,197.17f,130.52f,221.87f,136.22f,222.67f,133.42f,241.87f,127.62f,241.07f,123.92f,265.67f,129.72f,266.57f,126.92f,285.67f,121.12f,284.77f,118.22f,303.37f,120.02f,303.57f,117.42f,320.27f},new int[]{150},new int[]{73,1,2,61,3,4,8,6,7,9,10,11,12,13,14,14,15,16,16,17,18,19,20,21,21,22,23,24,25,26,5,29,30,34,32,33,34,35,36,37,38,39,39,40,41,41,42,43,43,44,45,45,46,47,47,48,49,49,50,51,51,52,53,57,55,56,61,59,60,65,63,64,69,67,68,73,71,72,73,74,0,69,3,66,6,8,5,19,14,16,16,18,19,24,21,23,24,26,27,4,30,31,32,34,31,41,4,39,4,43,45,51,4,49,4,51,53,55,57,54,59,61,58,63,65,62,67,69,66,71,73,70,29,8,28,14,19,12,21,24,19,4,31,36,31,34,36,47,4,45,49,4,47,4,54,57,3,62,65,73,2,70,1,73,0,11,12,19,9,24,27,8,29,5,43,4,41,4,57,58,3,61,62,3,70,2,24,11,19,9,27,28,39,4,37,3,65,66,70,3,69,24,9,11,61,4,58,28,8,9,54,4,53,30,4,5,37,4,36}),
            new Plan(new float[]{-95,150.30f,-94.30f,145.20f,-89.80f,143.60f,-89.60f,142,-88.70f,142.10f,-87.30f,133.30f,-92.20f,132.60f,-89.60f,114.70f,-88.70f,114.90f,-85.60f,111.10f,-84.10f,111.30f,-82.80f,102.50f,-84.10f,102.30f,-83.90f,101.40f,-86.60f,97.80f,-38.50f,62.10f,-36.70f,64.60f,-30.80f,60.40f,-32.50f,57.90f,-26,53,45.70f,87.10f,93.70f,51.60f,108.10f,57.80f,120.40f,48.80f,142.10f,51.80f,143.70f,41,142.80f,38.80f,127.10f,35.80f,142.10f,9.70f,164.60f,13,174.60f,-17.60f,121.10f,-90.70f,76.60f,-150.30f,48.90f,-132.40f,30.50f,-127.70f,3.70f,-131.80f,-0.50f,-103.90f,4,-98.20f,-4.80f,-91.30f,-10.30f,-98.80f,-31.30f,-65.40f,4.40f,-17.20f,-16.30f,-1.40f,-18.90f,-5,-56.50f,22.90f,-50.90f,30.80f,-105.90f,71.70f,-107.80f,69.40f,-113.70f,69.90f,-113.10f,66,-150.20f,60.40f,-153.50f,65.20f,-164.10f,63.50f,-165.60f,74.10f,-167.40f,73.90f,-170.20f,77.50f,-171.20f,77.40f,-173.20f,91.80f,-169.70f,92.30f,-170.10f,93.90f,-168.30f,94.20f,-174.60f,138.30f},new int[]{124},new int[]{1,2,3,3,4,5,7,8,9,12,10,11,12,13,14,15,16,17,41,20,21,21,22,23,27,24,25,25,26,27,28,29,30,33,31,32,34,35,36,38,39,40,42,43,44,46,47,48,48,49,50,51,52,53,53,54,55,55,56,57,58,59,60,1,61,0,6,3,5,10,12,9,15,17,18,27,21,23,24,27,23,31,28,30,37,34,36,41,38,40,42,44,45,48,50,51,58,53,55,55,57,58,6,61,1,3,6,1,14,9,12,20,42,19,28,21,27,41,28,31,34,37,33,38,41,37,46,15,45,53,60,51,60,53,58,61,6,60,60,6,7,9,14,7,28,41,21,31,37,41,51,60,48,48,60,7,42,20,41,37,31,33,14,48,7,45,19,42,48,14,46,19,45,18,15,46,14,18,45,15}),
            new Plan(new float[]{-223.39f,-185.21f,-222.29f,-193.21f,-215.09f,-192.21f,-216.59f,-181.11f,-192.09f,-177.41f,-190.39f,-188.81f,-171.49f,-186.01f,-172.99f,-174.61f,-148.39f,-170.81f,-146.89f,-182.31f,-127.69f,-179.41f,-129.49f,-168.21f,-104.89f,-164.41f,-103.19f,-175.81f,-84.19f,-172.91f,-85.79f,-161.41f,-61.39f,-157.91f,-59.69f,-169.31f,-40.39f,-166.41f,-41.99f,-155.11f,-3.99f,-149.51f,-2.39f,-160.51f,13.51f,-158.11f,14.11f,-162.51f,27.21f,-160.71f,22.51f,-129.01f,30.51f,-127.71f,48.91f,-132.31f,76.61f,-150.31f,94.21f,-270.91f,90.81f,-271.31f,90.31f,-268.41f,8.71f,-281.51f,4.71f,-255.71f,10.91f,-254.81f,7.01f,-223.91f,3.01f,-224.61f,-3.69f,-180.81f,-112.89f,-197.11f,-114.49f,-185.91f,-133.69f,-188.71f,-132.09f,-199.91f,-156.59f,-203.51f,-158.09f,-192.41f,-177.19f,-195.11f,-175.59f,-206.41f,-200.19f,-210.01f,-201.79f,-198.81f,-220.79f,-201.71f,-218.99f,-212.81f,-227.79f,-214.21f,-231.99f,-186.51f},new int[]{104},new int[]{5,3,4,9,7,8,10,11,12,17,15,16,21,19,20,21,22,23,24,25,26,24,27,28,31,29,30,34,32,33,35,36,37,13,38,39,43,41,42,47,45,46,48,49,50,1,51,0,3,5,2,7,9,6,10,12,13,15,17,14,19,21,18,27,24,26,29,31,28,32,34,31,41,43,40,45,47,44,48,51,1,44,6,43,38,13,14,37,17,18,37,21,23,35,28,31,31,34,35,5,47,2,51,48,50,13,39,10,21,37,18,28,35,24,24,35,37,2,48,1,38,14,17,24,37,23,48,2,47,40,10,39,17,37,38,47,5,44,10,40,9,43,9,40,6,44,5,9,43,6}),
            new Plan(new float[]{-48.05f,-402.66f,-39.65f,-391.06f,-22.45f,-388.66f,-10.75f,-396.76f,16.55f,-392.86f,13.55f,-371.76f,21.45f,-370.46f,8.75f,-281.46f,90.35f,-268.46f,90.85f,-271.36f,97.55f,-270.46f,112.45f,-369.26f,116.25f,-400.86f,110.75f,-401.66f,112.65f,-413.96f,62.45f,-421.86f,62.85f,-424.26f,54.95f,-425.36f,60.85f,-465.66f,61.65f,-465.56f,63.15f,-475.76f,62.45f,-475.86f,69.95f,-526.46f,71.45f,-526.26f,72.15f,-530.86f,71.15f,-530.96f,72.05f,-536.56f,71.35f,-536.66f,79.35f,-589.46f,79.85f,-589.36f,81.35f,-599.56f,80.55f,-599.66f,88.45f,-652.76f,89.15f,-652.66f,90.45f,-662.26f,80.65f,-682.26f,69.35f,-707.66f,70.25f,-715.06f,52.25f,-717.86f,50.65f,-706.46f,62.35f,-704.76f,81.65f,-661.56f,73.45f,-600.86f,71.75f,-601.16f,70.25f,-590.86f,71.85f,-590.66f,64.15f,-537.86f,62.45f,-538.06f,60.95f,-527.76f,62.65f,-527.46f,55.25f,-476.96f,53.55f,-477.16f,52.05f,-466.96f,53.65f,-466.66f,47.15f,-424.06f,45.75f,-424.26f,18.35f,-404.26f,-0.85f,-406.86f,-9.45f,-418.76f,-26.45f,-421.46f,-38.05f,-412.86f,-65.05f,-416.86f,-66.75f,-405.46f},new int[]{126},new int[]{60,1,2,4,5,6,9,7,8,9,10,11,11,12,13,13,14,15,15,16,17,21,19,20,25,23,24,25,26,27,28,29,30,32,33,34,40,37,38,38,39,40,45,43,44,46,47,48,50,51,52,54,55,56,3,59,60,0,61,62,60,2,3,7,9,6,15,11,13,19,21,18,23,25,22,28,30,31,41,34,35,37,40,36,43,45,42,46,48,49,50,52,53,59,3,58,61,0,60,57,4,56,11,6,9,6,11,15,31,45,28,46,25,27,32,42,31,36,40,35,22,49,21,17,53,54,1,60,0,6,15,4,46,28,45,41,35,40,50,21,49,58,3,57,54,15,17,45,31,42,34,41,32,53,18,50,4,57,3,42,32,41,54,56,4,28,46,27,15,54,4,25,46,49,18,53,17,25,49,22,21,50,18}),
            new Plan(new float[]{65.89f,-444.47f,62.39f,-421.87f,112.59f,-413.97f,119.49f,-460.07f,99.99f,-463.07f,106.19f,-502.97f,89.09f,-505.57f,84.39f,-474.67f,70.59f,-476.67f,68.69f,-464.07f,61.49f,-465.17f,58.69f,-445.67f},new int[]{24},new int[]{0,1,2,2,3,4,7,5,6,7,8,9,9,10,11,0,2,4,5,7,4,0,9,11,9,0,4,9,4,7}),
            new Plan(new float[]{201.43f,140.57f,203.53f,137.17f,203.73f,135.27f,202.63f,131.07f,201.23f,128.87f,197.83f,126.47f,185.83f,124.47f,181.13f,155.87f},new int[]{16},new int[]{0,1,2,5,3,4,0,5,6,6,7,0,3,0,2,3,5,0}),
            new Plan(new float[]{-98.45f,176.11f,-94.95f,150.31f,-174.55f,138.31f,-168.25f,94.11f,-170.05f,93.91f,-169.75f,92.31f,-202.65f,87.31f,-208.45f,127.11f,-209.55f,126.91f,-211.05f,136.91f,-209.95f,137.01f,-213.15f,159.01f},new int[]{24},new int[]{0,1,2,2,3,4,4,5,6,10,8,9,2,11,0,7,4,6,8,10,7,11,2,10,4,7,2,7,10,2}),
            new Plan(new float[]{-336.23f,228.04f,-316.03f,91.04f,-287.93f,95.34f,-287.63f,94.04f,-205.53f,106.94f,-203.13f,90.54f,-285.43f,78.24f,-284.73f,73.64f,-312.83f,69.44f,-305.73f,21.34f,-328.13f,18.24f,-336.43f,74.14f,-357.63f,71.04f,-359.43f,83.54f,-338.23f,86.54f,-348.83f,158.54f,-370.03f,155.34f,-371.83f,168.04f,-350.73f,171.04f,-356.23f,208.64f,-374.13f,206.04f,-376.53f,222.34f},new int[]{44},new int[]{1,2,3,3,4,5,6,7,8,8,9,10,14,12,13,18,16,17,19,20,21,6,3,5,8,10,11,12,14,11,16,18,15,19,21,0,3,6,1,1,8,11,0,18,19,15,0,1,8,1,6,0,15,18,1,11,14,14,15,1}),
            new Plan(new float[]{-156.50f,-419.10f,-155.50f,-418.10f,-154.70f,-418.80f,-129.60f,-415.10f,-128.50f,-414,-127.60f,-414.80f,-104.70f,-411.30f,-103.60f,-410.20f,-102.80f,-411,-77.10f,-407.20f,-77.80f,-402.60f,-56,-399.30f,-55.30f,-403.70f,-66.80f,-405.50f,-65.10f,-416.90f,-76,-418.60f,-74.20f,-430.40f,-155.10f,-442.30f,-158.50f,-419.40f},new int[]{38},new int[]{0,1,2,3,4,5,6,7,8,13,10,11,11,12,13,9,14,15,5,16,17,17,18,0,17,2,3,15,8,9,10,13,9,8,16,6,2,17,0,16,8,15,14,9,13,17,3,5,16,5,6}),
            new Plan(new float[]{-33.54f,-711.68f,-32.64f,-718.18f,33.46f,-708.28f,32.16f,-699.28f,65.36f,-694.08f,65.76f,-697.18f,62.36f,-704.68f,50.56f,-706.48f,52.26f,-717.88f,68.26f,-715.38f,69.96f,-725.98f,36.66f,-730.78f,35.26f,-720.98f,-30.94f,-730.78f,-29.94f,-737.58f,-69.54f,-743.48f,-73.44f,-717.38f},new int[]{34},new int[]{7,4,6,4,5,6,8,9,10,8,11,12,13,14,15,1,16,0,4,7,3,11,8,10,16,13,15,3,7,2,7,8,12,16,1,13,12,2,7,1,12,13,12,1,2})
        };
        static readonly Plan[] Ground={
            new Plan(new float[]{-282.36f,91.60f,-281,91.52f,-279.72f,91.96f,-278.72f,92.88f,-278.12f,94.12f,-278.08f,95.44f,-212.44f,105.76f,-212.04f,104.60f,-211.12f,103.56f,-209.92f,102.96f,-208.56f,102.92f,-207.28f,103.36f,-206.28f,104.24f,-205.40f,106.84f,-208.36f,127.24f,-209.44f,127.04f,-210.92f,136.80f,-209.84f,136.92f,-210.84f,143.84f,-206.44f,144.84f,-105.92f,159.24f,-100.40f,159.12f,-96.08f,158,-94.40f,145.12f,-89.88f,143.52f,-89.68f,141.88f,-88.80f,142,-87.44f,133.40f,-92.32f,132.68f,-89.68f,114.56f,-88.76f,114.76f,-85.64f,111,-84.20f,111.16f,-82.92f,102.60f,-84.24f,102.40f,-84,101.44f,-86.76f,97.76f,-81.88f,94.16f,-85.08f,87.52f,-90.88f,77.44f,-95.76f,71.76f,-100.92f,68.12f,-105.92f,71.84f,-107.84f,69.52f,-113.84f,70.04f,-113.24f,66.08f,-150.16f,60.52f,-153.44f,65.32f,-164,63.64f,-164.20f,65.12f,-162.32f,66.24f,-161.56f,67.36f,-161.32f,68.72f,-161.64f,70.04f,-162.40f,71.16f,-163.56f,71.88f,-165.20f,72.04f,-165.52f,74.24f,-167.36f,74,-170.16f,77.60f,-171.12f,77.52f,-173.12f,91.92f,-202.56f,87.44f,-203.04f,90.68f,-203.44f,90.60f,-203.84f,91.76f,-204.76f,92.80f,-205.96f,93.36f,-207.32f,93.44f,-208.60f,93,-209.64f,92.12f,-210.20f,90.88f,-210.28f,89.56f,-275.80f,79.80f,-276.20f,80.96f,-277.12f,81.96f,-278.36f,82.52f,-279.72f,82.60f,-281,82.16f,-282,81.24f,-282.56f,80,-282.64f,78.76f,-285.56f,78.32f,-284.84f,73.72f,-312.96f,69.52f,-310,49.44f,-311.40f,48.84f,-312.32f,47.84f,-312.80f,46.56f,-312.76f,45.20f,-312.20f,43.96f,-311.20f,43.04f,-309.92f,42.56f,-309,42.60f,-305.84f,21.44f,-328.04f,18.36f,-331.16f,39.28f,-330.16f,39.60f,-329.08f,40.44f,-328.44f,41.64f,-328.28f,43,-328.68f,44.28f,-329.52f,45.36f,-330.72f,46,-332.16f,46.12f,-336.32f,74.28f,-357.52f,71.16f,-359.32f,83.44f,-338.12f,86.44f,-348.72f,158.68f,-369.92f,155.48f,-371.72f,167.96f,-350.60f,170.96f,-356.12f,208.76f,-374.04f,206.16f,-376.40f,222.24f,-336.32f,227.92f,-316.12f,90.92f,-288,95.20f,-287.72f,93.92f,-284.92f,94.36f,-284.48f,93.20f,-283.60f,92.20f},new int[]{246},new int[]{7,5,6,17,15,16,17,18,19,23,20,21,21,22,23,23,24,25,25,26,27,29,30,31,34,32,33,34,35,36,36,37,38,42,39,40,40,41,42,42,43,44,44,45,46,50,48,49,55,56,57,57,58,59,59,60,61,61,62,63,63,64,65,74,72,73,80,81,82,82,83,84,84,85,86,92,93,94,97,95,96,103,104,105,108,106,107,112,110,111,113,114,115,117,118,119,119,120,121,5,7,4,15,17,14,61,19,20,28,25,27,32,34,31,39,36,38,44,46,47,48,50,47,54,55,57,57,59,61,13,65,12,72,74,71,79,80,82,102,86,87,91,92,94,98,95,97,84,103,105,106,108,105,110,112,109,113,115,116,122,119,121,9,70,8,19,14,17,25,28,23,31,34,29,39,42,36,61,44,47,47,50,51,54,57,61,12,65,66,4,71,74,117,82,84,89,100,88,95,91,94,91,95,98,84,105,117,117,108,109,116,112,113,109,116,117,79,119,122,8,70,7,19,61,14,20,28,61,29,34,36,44,36,42,47,51,52,47,54,61,11,66,67,3,74,75,119,82,117,91,98,90,90,98,99,117,105,108,116,109,112,78,122,0,70,9,69,14,61,13,44,61,29,44,29,36,47,52,53,10,67,68,2,75,76,90,99,89,103,84,102,78,1,77,71,7,70,63,13,61,29,61,28,54,47,53,3,75,2,100,89,99,86,102,84,68,9,10,28,20,23,2,77,1,101,88,100,102,87,101,69,9,68,65,13,63,77,2,76,88,101,87,12,66,11,82,119,79,11,67,10,79,122,78,7,71,4,1,78,0,74,3,4}),
            new Plan(new float[]{-99.92f,166.08f,-106.60f,166.20f,-207.56f,151.72f,-211.84f,150.76f,-213.04f,158.92f,-98.52f,176,-97.12f,165.56f},new int[]{14},new int[]{2,3,4,5,6,0,1,2,4,5,0,1,1,4,5}),
            new Plan(new float[]{-32.64f,57.88f,-26,52.88f,45.68f,86.96f,93.68f,51.48f,108.08f,57.68f,113.60f,53.64f,113.16f,52.72f,113.08f,51.36f,113.48f,50.08f,114.40f,49.04f,115.60f,48.44f,120.36f,48.68f,142.04f,51.44f,143.60f,40.84f,156.96f,42.88f,156.12f,48.76f,154.68f,49.44f,155.76f,51.84f,154.16f,52.64f,155.52f,53.16f,156.92f,54.80f,157.72f,48.20f,158.12f,46.92f,159.04f,45.88f,160.24f,45.28f,161.60f,45.20f,162.88f,45.60f,163.92f,46.48f,164.52f,47.72f,164.64f,49.08f,163.60f,57.44f,163.16f,58.76f,162.28f,59.76f,161.08f,60.40f,159.72f,60.48f,158.44f,60.08f,157.40f,59.16f,156.80f,57.96f,155.96f,58.96f,154.76f,59.56f,153.56f,59.68f,154.36f,61.32f,152.76f,62.12f,153.88f,64.52f,152.36f,65.24f,153.48f,67.64f,151.88f,68.44f,152.84f,70.56f,150.04f,90.36f,155.76f,91.16f,152.80f,110.60f,147,109.80f,143.36f,133.88f,149.36f,134.76f,146.60f,154.48f,140.60f,153.60f,136.96f,177.68f,142.84f,178.56f,139.92f,198,134.20f,197.28f,130.64f,221.76f,136.36f,222.56f,133.52f,242,127.72f,241.20f,124.04f,265.56f,129.84f,266.48f,127,285.80f,121.20f,284.88f,118.36f,303.28f,120.16f,303.48f,117.56f,320.16f,129.40f,321.64f,140.44f,312.32f,141.32f,306.56f,158.52f,308.76f,181.04f,155.80f,201.36f,140.48f,203.44f,137.12f,203.64f,135.28f,202.52f,131.12f,201.16f,128.96f,197.80f,126.56f,185.64f,124.56f,192.64f,77.04f,191.72f,76.68f,190.72f,75.76f,190.16f,74.52f,190.08f,73.20f,190.56f,71.92f,191.48f,70.92f,192.72f,70.32f,193.64f,70.32f,194.52f,64.32f,193.44f,64,192.36f,63.16f,191.72f,61.96f,191.60f,60.60f,192,59.28f,192.84f,58.24f,194.04f,57.60f,195.52f,57.48f,195.92f,54.76f,230.16f,60.08f,229.96f,61.52f,231.20f,61.92f,232.20f,62.80f,232.80f,64.04f,232.92f,65.36f,232.48f,66.68f,231.60f,67.68f,230.36f,68.28f,229.16f,68.36f,228.96f,70.28f,294.44f,80.56f,294.84f,78.04f,293.88f,77.16f,293.32f,75.92f,293.24f,74.56f,293.72f,73.28f,294.64f,72.28f,295.88f,71.72f,296.24f,69.44f,363.96f,79.68f,363.44f,83.56f,378,85.80f,379.28f,86.24f,380.28f,87.16f,380.84f,88.40f,380.92f,89.76f,380.48f,91.04f,379.56f,92.04f,378.32f,92.64f,377.16f,92.68f,359.44f,212.36f,371.36f,214.16f,361.36f,279.96f,380.96f,282.68f,379.24f,293.36f,382.44f,293.76f,411.64f,97.88f,410.28f,97.40f,409.28f,96.48f,408.72f,95.24f,408.64f,93.88f,409.12f,92.60f,410.04f,91.60f,411.28f,91.04f,412.64f,91,413.12f,87.76f,423.84f,89.36f,424.84f,82.44f,434.52f,83.84f,438.60f,57.96f,383.68f,49.28f,384.20f,46.24f,366.32f,43.28f,365.72f,46.40f,339.28f,41.76f,344.60f,8.36f,189.36f,-15.28f,190.04f,-17.32f,177.40f,-19.24f,174.56f,-23.04f,182.56f,-30.60f,171.44f,-46.36f,179.72f,-52.88f,104.92f,-154.60f,99.20f,-150.28f,88.08f,-165.12f,90.36f,-180.96f,81.20f,-182.52f,94.12f,-271.04f,97.44f,-270.60f,112.36f,-369.28f,116.12f,-400.76f,110.64f,-401.56f,119.36f,-459.96f,99.88f,-462.96f,106.08f,-502.88f,89.20f,-505.44f,84.48f,-474.56f,70.68f,-476.56f,68.80f,-463.96f,61.60f,-465.04f,58.80f,-445.76f,66,-444.56f,62.84f,-424.16f,54.84f,-425.28f,60.76f,-465.80f,61.56f,-465.68f,63.04f,-475.68f,62.32f,-475.76f,69.84f,-526.60f,71.36f,-526.40f,72.04f,-530.76f,71.04f,-530.88f,71.92f,-536.48f,71.24f,-536.56f,79.24f,-589.60f,79.76f,-589.48f,81.24f,-599.48f,80.44f,-599.56f,88.36f,-652.88f,89.04f,-652.80f,90.32f,-662.24f,82.08f,-679.12f,80.72f,-678.84f,79.40f,-679.08f,78.28f,-679.84f,77.48f,-680.96f,77.24f,-682.28f,77.16f,-689.84f,69.24f,-707.64f,70.12f,-714.96f,68.12f,-715.28f,69.84f,-725.88f,36.76f,-730.64f,35.36f,-720.84f,-31.08f,-730.68f,-30.08f,-737.48f,-69.44f,-743.36f,-73.32f,-717.48f,-33.64f,-711.80f,-32.72f,-718.28f,33.60f,-708.36f,32.28f,-699.36f,65.28f,-694.20f,65.68f,-697.56f,77.60f,-670.88f,78.92f,-671.60f,80.28f,-671.68f,81.56f,-671.24f,82.60f,-670.36f,83.20f,-669.12f,83.28f,-667.76f,73.32f,-591.84f,58.60f,-496.16f,56.72f,-486.20f,55.36f,-476.84f,54.92f,-476.88f,53.04f,-466.88f,53.76f,-466.76f,47.24f,-423.92f,46.24f,-424.08f,45.80f,-421.24f,45.32f,-419.96f,44.40f,-418.96f,43.20f,-418.40f,41.84f,-418.32f,40.56f,-418.80f,39.64f,-419.64f,36.56f,-417.40f,36.96f,-416.60f,37.04f,-415.24f,36.60f,-413.96f,35.68f,-412.92f,34.48f,-412.32f,33.12f,-412.24f,30.04f,-412.64f,18.36f,-404.16f,10.68f,-405.20f,7.88f,-402.72f,6.56f,-402.44f,5.24f,-402.68f,4.08f,-403.44f,3.32f,-404.56f,3.12f,-406.20f,-0.92f,-406.76f,-9.52f,-418.68f,-26.44f,-421.36f,-27.84f,-420.32f,-27.28f,-419.12f,-27.24f,-417.76f,-27.72f,-416.48f,-28.64f,-415.48f,-29.88f,-414.92f,-34.44f,-415.40f,-38.04f,-412.76f,-48.56f,-414.32f,-49,-413.08f,-49.92f,-412.08f,-51.16f,-411.52f,-52.52f,-411.48f,-53.80f,-411.92f,-54.80f,-412.84f,-55.36f,-414.08f,-55.44f,-415.32f,-76.12f,-418.52f,-74.32f,-430.32f,-155,-442.16f,-158.36f,-419.48f,-156.44f,-419.20f,-155.48f,-418.24f,-154.72f,-418.92f,-129.56f,-415.20f,-128.48f,-414.16f,-127.64f,-414.92f,-104.64f,-411.40f,-103.60f,-410.36f,-102.84f,-411.12f,-76.96f,-407.28f,-77.68f,-402.68f,-57.84f,-399.68f,-56.72f,-405.28f,-55.80f,-406.28f,-54.56f,-406.88f,-53.20f,-406.92f,-51.92f,-406.48f,-50.92f,-405.56f,-50.36f,-404.32f,-50.28f,-403.12f,-48,-402.76f,-44.36f,-397.76f,-41.20f,-397.32f,-39.92f,-396.84f,-38.92f,-395.96f,-38.32f,-394.72f,-38.24f,-393.36f,-38.72f,-392.08f,-39.52f,-391.16f,-22.48f,-388.76f,-22.92f,-389.76f,-23,-391.12f,-22.56f,-392.40f,-21.64f,-393.44f,-20.44f,-394.04f,-19.08f,-394.12f,-15.28f,-393.76f,-10.76f,-396.88f,-10.44f,-396.84f,-7.96f,-398.80f,-6.76f,-399.44f,-5.40f,-399.52f,-4.12f,-399.12f,-3.08f,-398.24f,-2.44f,-397.04f,-2.36f,-395.68f,16.68f,-392.96f,13.68f,-371.84f,21.56f,-370.56f,15.20f,-326,16.56f,-324.92f,17.12f,-323.68f,17.16f,-322.32f,16.64f,-321.04f,15.72f,-320.08f,14.28f,-319.52f,8.24f,-277.72f,9.60f,-276.64f,10.16f,-275.40f,10.20f,-274.04f,9.76f,-272.80f,8.84f,-271.80f,7.24f,-271.20f,4.84f,-255.80f,11.04f,-254.92f,7.12f,-223.80f,3.12f,-224.48f,-3.60f,-180.68f,-112.80f,-197,-114.40f,-185.80f,-133.80f,-188.60f,-132.20f,-199.80f,-156.48f,-203.40f,-158,-192.28f,-177.32f,-195,-175.72f,-206.32f,-200.08f,-209.88f,-201.68f,-198.68f,-220.92f,-201.60f,-219.12f,-212.72f,-227.68f,-214.08f,-231.88f,-186.60f,-223.48f,-185.32f,-222.40f,-193.32f,-214.96f,-192.32f,-216.48f,-181.20f,-192.20f,-177.52f,-190.48f,-188.92f,-171.36f,-186.12f,-172.88f,-174.72f,-148.48f,-170.92f,-147,-182.44f,-127.56f,-179.52f,-129.36f,-168.32f,-105,-164.52f,-103.28f,-175.92f,-84.08f,-173,-85.68f,-161.52f,-61.48f,-158.04f,-59.80f,-169.44f,-40.28f,-166.52f,-41.88f,-155.20f,-4.08f,-149.64f,-2.48f,-160.64f,1.60f,-160,2.04f,-161.16f,2.96f,-162.12f,4.20f,-162.72f,5.52f,-162.76f,6.80f,-162.28f,7.80f,-161.36f,8.36f,-160.12f,8.40f,-159,13.40f,-158.24f,14,-162.64f,27.32f,-160.80f,22.60f,-128.80f,3.80f,-131.68f,-0.40f,-103.92f,4.16f,-98.20f,2.28f,-96.72f,2.84f,-95.16f,2.76f,-93.80f,2.16f,-92.60f,1.16f,-91.72f,-0.16f,-91.28f,-1.48f,-91.36f,-3.16f,-92.44f,-4.84f,-91.16f,-10.28f,-98.60f,-31.16f,-65.40f,4.56f,-17.16f,-16.32f,-1.24f,-18.92f,-4.84f,-56.36f,22.92f,-50.76f,30.84f,-95,63.72f,-90.76f,66.92f,-85.40f,73.12f,-78.96f,84.16f,-76.20f,89.92f,-38.48f,61.96f,-36.68f,64.44f,-30.96f,60.36f},new int[]{870},new int[]{422,2,3,6,4,5,11,12,13,15,16,17,17,18,19,17,20,21,36,37,38,39,40,41,41,42,43,43,44,45,45,46,47,47,48,49,53,51,52,57,55,56,61,59,60,65,63,64,69,67,68,69,70,71,69,72,73,61,74,75,78,76,77,76,78,79,79,80,81,82,83,84,90,91,92,99,100,101,102,103,104,110,111,112,115,113,114,119,120,121,122,123,124,134,132,133,134,135,136,136,137,138,134,139,140,146,147,148,148,149,150,150,151,152,153,154,155,102,158,159,159,160,161,162,163,164,167,165,166,168,169,170,171,172,173,173,174,175,175,176,177,180,178,179,180,181,182,182,183,184,191,189,190,195,193,194,195,196,197,198,199,200,202,203,204,230,205,206,227,211,212,212,213,214,217,215,216,218,219,220,223,221,222,227,225,226,208,228,229,191,238,188,241,239,240,242,243,244,252,250,251,257,258,259,337,260,261,265,266,267,272,269,271,269,270,271,275,276,277,277,278,279,285,286,287,296,288,289,289,290,291,291,292,293,294,295,296,297,298,299,300,301,302,309,310,311,311,312,313,318,319,320,326,327,328,328,329,330,262,336,337,337,338,339,339,340,341,345,346,347,355,353,354,356,357,358,386,359,360,364,362,363,368,366,367,369,370,371,374,372,373,378,376,377,382,380,381,383,384,385,390,388,389,394,392,393,394,395,396,402,403,404,407,408,409,410,411,412,417,418,419,419,420,421,423,424,425,426,427,428,430,431,432,432,433,434,7,4,6,10,11,13,21,15,17,20,17,19,41,36,38,38,39,41,47,33,45,86,47,49,51,53,50,55,57,54,59,61,58,63,65,62,67,69,66,72,69,71,81,76,79,76,81,82,49,84,85,93,90,92,98,99,101,102,104,105,109,110,112,116,113,115,118,119,121,153,124,125,132,134,131,139,136,138,145,146,148,153,150,152,153,155,156,14,159,161,165,167,164,177,185,175,178,180,177,185,182,184,189,191,188,193,195,192,198,200,201,233,205,232,211,227,210,215,217,214,221,218,220,225,227,224,207,229,230,239,241,238,187,244,245,250,252,249,337,257,259,337,261,262,332,267,331,269,272,268,311,279,280,300,285,287,293,289,291,289,293,294,285,300,303,300,302,303,308,309,311,277,313,314,321,318,320,274,326,328,263,336,262,339,341,342,348,345,347,353,355,352,362,364,361,366,368,365,369,372,374,376,378,375,380,382,379,383,385,386,388,390,387,392,394,391,394,396,397,405,402,404,407,409,410,410,412,413,416,417,419,416,421,422,423,425,426,426,428,429,429,430,432,432,434,0,4,7,3,22,15,21,36,41,35,34,45,33,82,50,53,75,57,58,74,66,73,66,69,73,76,82,75,49,85,86,94,90,93,113,109,112,140,131,134,139,134,136,126,148,153,150,153,148,168,407,167,186,175,185,182,177,180,177,182,185,236,197,235,192,195,197,202,235,201,224,214,217,221,223,218,205,230,231,188,238,241,253,249,252,257,337,256,273,268,272,282,306,281,285,303,284,296,289,294,304,284,303,305,284,304,315,277,314,318,321,317,268,328,330,336,263,335,171,342,343,345,348,344,352,355,351,378,368,375,372,369,371,359,386,387,358,390,391,358,397,398,402,405,401,167,410,413,421,416,419,0,426,432,426,429,432,2,423,1,3,7,8,15,22,14,43,35,41,75,53,54,75,58,61,66,74,65,53,75,82,32,87,31,90,94,89,113,108,109,141,131,140,131,141,130,148,126,145,407,168,406,245,186,187,175,186,173,198,235,197,223,217,218,217,223,224,205,231,232,187,241,242,249,253,248,328,273,274,299,288,297,297,288,296,284,305,283,317,323,316,322,317,321,313,277,311,260,337,259,349,344,348,351,355,350,375,369,374,386,360,383,397,358,394,401,405,400,422,413,414,415,416,422,1,426,0,9,3,8,14,22,23,35,43,34,74,61,62,65,74,62,89,94,88,113,116,108,130,141,129,145,126,144,339,186,246,201,235,198,214,224,212,254,248,253,273,328,268,288,299,287,300,287,299,323,317,322,171,344,349,171,350,355,369,375,368,359,387,390,394,358,391,399,400,405,414,415,422,426,1,423,10,3,9,14,23,24,45,34,43,75,54,57,95,88,94,117,108,116,142,129,141,122,153,156,342,173,339,212,224,227,248,254,247,325,274,275,283,305,282,324,316,323,171,349,350,368,378,365,361,383,360,164,3,10,423,2,422,14,24,25,47,32,33,50,82,49,31,88,95,108,117,107,143,129,142,126,153,125,210,227,209,255,247,254,315,275,277,306,282,305,316,324,315,406,358,405,379,365,378,383,361,382,162,10,13,14,25,26,47,86,32,84,49,82,30,95,96,118,107,117,129,143,128,122,156,157,228,209,227,247,255,246,308,280,307,307,281,306,275,324,325,365,379,364,364,382,361,3,164,422,87,32,86,88,31,87,107,118,106,128,143,127,153,122,124,228,208,209,311,280,308,281,307,280,324,275,315,382,364,379,422,164,413,95,30,31,121,106,118,144,127,143,158,121,157,229,207,208,279,311,277,331,268,330,390,358,359,161,13,14,97,30,96,106,121,105,127,144,126,230,206,207,333,267,332,326,274,325,399,358,398,10,162,164,30,97,29,105,121,102,157,121,122,205,233,204,334,267,333,268,331,267,405,358,399,159,14,26,98,29,97,158,102,121,234,204,233,267,334,265,358,406,356,101,28,98,29,98,28,159,101,102,204,234,202,265,334,264,170,356,406,28,101,27,159,27,101,235,202,234,335,264,334,171,356,170,159,26,27,13,161,162,197,236,192,264,335,263,356,171,355,167,413,164,192,236,191,339,256,337,410,167,407,237,191,236,256,339,255,406,168,170,238,191,237,255,339,246,344,171,343,188,241,187,186,339,173,173,342,171,244,187,242,186,245,246})
        };
        static readonly Plan[] Extra={
            new Plan(new float[]{433.36f,-189,396.09f,-294.02f,394.01f,-295.68f,344.58f,-364.10f,277.82f,-314.75f,257.84f,-299.47f,270.18f,-282.29f,259.31f,-274.37f,287.78f,-236.49f,296.03f,-224.68f,303.48f,-230.06f,311.59f,-218.90f,304.25f,-213.39f,333.97f,-173.71f,346.64f,-155.80f,350.21f,-151.25f,359.64f,-158.25f,370.96f,-142.60f,393.84f,-159.20f,367.79f,-258.87f,367.43f,-259.95f,368,-260.77f,378.73f,-268.80f,379.92f,-269.13f,380.80f,-268.52f,382.90f,-265.71f,383.28f,-264.57f,382.54f,-263.65f,371.92f,-255.72f,370.79f,-255.39f,369.82f,-256.16f},new int[]{38,62},new int[]{23,1,2,21,3,4,4,5,6,6,7,8,8,9,10,11,12,13,16,14,15,13,16,29,10,19,20,16,17,18,26,0,1,20,6,10,6,8,10,16,13,14,11,30,19,27,0,26,20,4,6,29,11,13,11,29,30,19,10,11,4,20,21,18,29,16,3,21,2,29,18,28,2,21,22,0,28,18,2,22,23,28,0,27,1,23,24,1,25,26,1,24,25}),
            new Plan(new float[]{359.64f,-158.25f,350.21f,-151.25f,346.64f,-155.80f,333.97f,-173.71f,304.25f,-213.39f,287.78f,-236.49f,259.31f,-274.37f,270.18f,-282.29f,257.84f,-299.47f,255.78f,-298.16f,254.18f,-300.34f,251.02f,-302.39f,247.25f,-302.54f,245.22f,-301.82f,219.64f,-283.01f,218.43f,-281.57f,217.26f,-278.25f,217.76f,-274.40f,219.66f,-271.23f,208.81f,-263,206.63f,-261.45f,201.43f,-268.88f,159.20f,-237.61f,157.67f,-235.84f,156.88f,-233.83f,156.46f,-230.40f,156.84f,-227.97f,158.04f,-224.91f,155.85f,-223.24f,155.57f,-222.13f,156.21f,-221.22f,157.42f,-221.17f,160.33f,-223.35f,170.12f,-208.98f,171.20f,-209.67f,170.04f,-213.38f,170.39f,-215.40f,171.31f,-217.56f,172.64f,-219.09f,174.62f,-219.92f,173.07f,-222.52f,173.61f,-223.80f,175.04f,-223.98f,177.41f,-220.98f,182.83f,-227.84f,187.45f,-221.23f,189.22f,-222.46f,226.85f,-171.21f,287.92f,-216.72f,302.71f,-196.72f,251.26f,-159.22f,269.13f,-134.70f,259.48f,-127.31f,284.33f,-88.54f,280.09f,-86.65f,273.18f,-81.71f,271.42f,-81.16f,268.18f,-81.31f,265.14f,-82.81f,264.19f,-82.10f,273.44f,-69.77f,345.34f,-123.39f,344,-122.81f,342.51f,-122.80f,340.38f,-124.25f,339.32f,-126.65f,340.34f,-129.51f,355.02f,-140.16f,356.71f,-140.71f,357.52f,-140.56f,358.39f,-140.16f,359.81f,-138.20f,369.15f,-145.10f,230.17f,-273.91f,229.46f,-275.45f,229.51f,-276.96f,230.22f,-278.68f,231.52f,-279.88f,245.98f,-290.44f,247.91f,-290.77f,249.61f,-290.30f,250.65f,-289.24f,251.21f,-286.46f,250.66f,-284.79f,249.50f,-283.41f,236.20f,-273.46f,234.56f,-272.58f,232.88f,-272.36f,231.30f,-272.81f},new int[]{146,178},new int[]{49,3,4,86,6,85,9,7,8,79,11,12,79,12,13,75,15,16,75,16,17,44,21,22,22,23,24,32,25,26,31,28,29,29,30,31,35,33,34,38,39,40,42,43,44,44,45,46,48,46,47,18,73,74,49,50,51,51,52,53,60,54,55,57,58,59,60,61,62,70,71,72,68,1,67,5,48,4,82,7,9,11,79,10,74,17,18,25,22,24,32,26,27,28,31,27,33,35,32,37,38,40,22,42,44,87,19,46,18,88,73,65,51,53,57,59,60,53,62,63,69,70,72,80,9,10,75,14,15,25,32,22,27,31,32,32,35,36,32,37,40,17,74,75,18,87,88,56,57,60,53,63,64,0,69,72,41,22,32,37,32,36,14,75,76,48,87,46,55,56,60,53,64,65,1,69,0,21,44,20,32,40,41,87,18,19,87,48,86,54,60,53,51,65,66,69,1,68,46,20,44,42,22,41,5,86,48,62,53,60,66,67,1,20,46,19,6,86,5,3,66,2,66,1,2,77,14,76,85,6,84,66,3,51,14,77,13,84,6,83,51,3,49,13,77,78,83,6,82,49,4,48,13,78,79,7,82,6,10,79,80,82,9,81,9,80,81}),
            new Plan(new float[]{337.05f,-112.85f,338.77f,-111.77f,342.42f,-111.23f,344.58f,-111.64f,346.68f,-112.73f,371.55f,-131.25f,372.55f,-132.96f,373.14f,-135.10f,373.26f,-137.28f,372.87f,-139.23f,371.94f,-141.06f,369.15f,-145.10f,361.04f,-139.09f,361.65f,-138.29f,361.70f,-136.91f,360.30f,-134.68f,334.79f,-115.38f},new int[]{34},new int[]{0,1,2,2,3,4,14,6,7,14,7,8,11,13,10,13,11,12,4,16,0,0,2,4,6,14,5,14,10,13,16,4,15,10,14,9,5,15,4,9,14,8,15,5,14}),
            new Plan(new float[]{149.04f,-512.84f,142.56f,-468.11f,161.54f,-465.51f,161.79f,-467.11f,225.36f,-457.57f,234.56f,-517.80f,268.21f,-513.18f,272.23f,-536.68f,238.30f,-541.64f,246.38f,-596.52f,280.29f,-591.17f,283.96f,-614.61f,249.64f,-619.86f,255.63f,-656.23f,232.09f,-659.46f,186.62f,-666.44f,163.66f,-510.80f,251.87f,-609.62f,252.67f,-610.64f,253.73f,-611.12f,272.31f,-608.58f,273.40f,-607.73f,274.14f,-605.28f,273.63f,-601.54f,273.12f,-600.28f,271.27f,-598.91f,269.95f,-598.83f,253.33f,-601.18f,251.35f,-602.51f,250.99f,-603.50f,240.25f,-531.36f,241.04f,-532.38f,242.11f,-532.87f,260.69f,-530.32f,261.78f,-529.48f,262.51f,-527.02f,262,-523.28f,261.50f,-522.02f,259.64f,-520.65f,258.32f,-520.58f,241.70f,-522.92f,239.72f,-524.25f,239.36f,-525.24f},new int[]{34,60,86},new int[]{3,1,2,16,4,5,5,30,8,9,17,12,12,13,14,9,15,16,1,16,0,8,30,31,12,17,18,15,12,14,1,3,16,8,31,32,12,18,19,9,12,15,4,16,3,33,8,32,20,12,19,17,9,29,8,33,7,12,20,11,7,33,34,11,20,21,35,7,34,22,11,21,7,35,6,11,22,10,6,35,36,10,22,23,6,36,37,10,23,24,6,37,38,10,24,25,39,6,38,26,10,25,6,39,5,10,26,9,40,5,39,9,26,27,41,5,40,9,27,28,42,5,41,29,9,28,30,5,42,8,9,16,5,8,16}),
            new Plan(new float[]{206.64f,-145.87f,206.40f,-144.21f,214.43f,-132.40f,216.32f,-131.81f,221.63f,-135.59f,262.47f,-80.83f,265.14f,-82.81f,266.70f,-81.78f,268.18f,-81.31f,271.42f,-81.16f,273.18f,-81.71f,280.09f,-86.65f,284.33f,-88.54f,259.48f,-127.31f,269.13f,-134.70f,251.26f,-159.22f,240.93f,-151.94f,189.22f,-222.46f,187.45f,-221.23f,182.83f,-227.84f,177.41f,-220.98f,175.69f,-223.45f,175.04f,-223.98f,174.13f,-224.02f,173.19f,-223.34f,173.07f,-222.52f,173.32f,-221.79f,174.62f,-219.92f,172.64f,-219.09f,171.31f,-217.56f,170.39f,-215.40f,170.04f,-213.38f,170.45f,-211.38f,171.20f,-209.67f,170.12f,-208.98f,175.27f,-201.55f,183.79f,-187.56f,209.71f,-152.70f,211.48f,-149.28f},new int[]{78},new int[]{38,1,2,2,3,4,13,5,6,6,7,8,8,9,10,11,12,13,13,14,15,36,17,18,18,19,20,23,21,22,25,23,24,21,25,26,27,28,29,32,30,31,27,32,33,33,34,35,16,36,37,1,38,0,10,6,8,6,10,11,13,15,16,33,18,20,25,21,23,21,26,27,30,27,29,18,33,35,38,2,4,13,6,11,4,13,16,21,27,20,32,27,30,16,38,4,5,13,4,33,20,27,18,35,36,38,16,37,17,36,16}),
            new Plan(new float[]{171.60f,-46.35f,179.86f,-52.85f,104.94f,-154.75f,99.21f,-150.44f,88.20f,-165.14f,90.46f,-181.05f,81.16f,-182.63f,76.57f,-150.32f,121.13f,-90.68f,174.56f,-17.59f,189.49f,-15.33f,190.19f,-17.42f,177.47f,-19.36f,174.72f,-23.04f,182.70f,-30.59f},new int[]{30},new int[]{8,2,3,4,5,6,12,10,11,13,14,0,2,8,1,4,6,7,10,12,9,8,3,7,3,4,7,13,9,12,1,8,0,9,13,8,0,8,13})
        };
        static readonly Plan[] Hall={
            new Plan(new float[]{230.02f,60.17f,228.82f,70.37f,294.52f,80.67f,296.32f,69.57f,336.50f,75.64f,341.54f,42.04f,339.42f,41.67f,344.72f,8.27f,174.52f,-17.63f,164.52f,12.97f,142.02f,9.67f,127.02f,35.77f,142.72f,38.77f,143.72f,40.97f,156.82f,42.97f,156.02f,48.67f,154.52f,49.37f,155.62f,51.77f,154.02f,52.57f,155.12f,55.07f,153.62f,55.67f,154.62f,58.07f,153.02f,58.87f,153.35f,59.51f,194.43f,65.68f,196.02f,54.87f},new int[]{52},new int[]{3,1,2,6,4,5,0,7,8,12,10,11,12,13,14,15,16,17,17,18,19,19,20,21,21,22,23,19,24,25,1,3,0,4,6,3,25,8,9,10,12,9,25,15,17,24,21,23,7,0,3,7,3,6,9,12,14,24,19,21,8,25,0,25,14,15,17,19,25,14,25,9}),
            new Plan(new float[]{45.70f,87.10f,93.70f,51.60f,108.10f,57.80f,120.40f,48.80f,142.10f,51.80f,143.70f,41,142.80f,38.80f,127.10f,35.80f,142.10f,9.70f,164.60f,13,174.60f,-17.60f,121.10f,-90.70f,76.60f,-150.30f,48.90f,-132.40f,30.50f,-127.70f,3.70f,-131.80f,-0.50f,-103.90f,4,-98.20f,-4.80f,-91.30f,-10.30f,-98.80f,-31.30f,-65.40f,4.40f,-17.20f,-16.30f,-1.40f,-18.90f,-5,-51.33f,19.06f,-26,53},new int[]{52},new int[]{1,2,3,7,4,5,5,6,7,8,9,10,13,11,12,14,15,16,18,19,20,22,23,24,22,25,0,4,7,3,11,8,10,17,14,16,21,18,20,25,22,24,3,7,1,21,8,11,14,17,13,18,21,17,21,22,0,8,1,7,11,17,21,1,21,0,17,11,13,8,21,1}),
            new Plan(new float[]{-2.39f,-160.51f,13.51f,-158.11f,14.11f,-162.51f,27.21f,-160.71f,22.51f,-129.01f,30.51f,-127.71f,48.91f,-132.31f,76.61f,-150.31f,94.21f,-270.91f,90.81f,-271.31f,90.31f,-268.41f,8.71f,-281.51f,4.71f,-255.71f,10.91f,-254.81f,7.01f,-223.91f,3.01f,-224.61f,-3.69f,-180.81f,-6.54f,-181.24f,-11.14f,-150.56f,-3.99f,-149.51f},new int[]{40},new int[]{0,1,2,3,4,5,3,6,7,10,8,9,13,11,12,14,15,16,0,17,18,18,19,0,6,3,5,8,10,7,11,13,10,17,0,16,14,7,10,10,13,14,2,16,0,7,14,3,3,14,16,3,16,2}),
            new Plan(new float[]{13.55f,-371.76f,21.45f,-370.46f,8.75f,-281.46f,90.35f,-268.46f,90.85f,-271.36f,97.55f,-270.46f,112.45f,-369.26f,116.25f,-400.86f,110.75f,-401.66f,112.65f,-413.96f,62.46f,-421.92f,45.75f,-424.26f,18.35f,-404.26f,17.18f,-404.42f,15.47f,-393.02f,16.55f,-392.86f},new int[]{32},new int[]{4,2,3,4,5,6,6,7,8,8,9,10,15,11,12,15,13,14,15,0,1,2,4,1,10,6,8,11,15,10,13,15,12,6,1,4,10,1,6,10,15,1})
        };
        static readonly Plan[] Wing={
            new Plan(new float[]{141.44f,306.68f,158.64f,308.88f,194.48f,65.36f,153.16f,59.16f,154.24f,61.28f,152.64f,62.08f,153.72f,64.48f,152.24f,65.16f,153.32f,67.56f,151.72f,68.36f,152.72f,70.56f,149.92f,90.48f,155.64f,91.28f,152.72f,110.48f,146.92f,109.68f,143.24f,133.96f,149.24f,134.88f,146.52f,154.36f,140.52f,153.48f,136.84f,177.76f,142.72f,178.68f,139.84f,197.88f,134.12f,197.16f,130.52f,221.88f,136.24f,222.68f,133.44f,241.88f,127.64f,241.08f,123.92f,265.68f,129.72f,266.56f,126.92f,285.68f,121.12f,284.76f,118.24f,303.36f,120.04f,303.56f,117.44f,320.28f,129.44f,321.76f,140.52f,312.36f},new int[]{72},new int[]{13,2,12,2,3,4,4,5,6,6,7,8,8,9,10,10,11,12,16,14,15,20,18,19,24,22,23,28,26,27,32,30,31,32,33,34,32,35,0,2,4,6,2,10,12,14,16,13,18,20,17,22,24,21,26,28,25,30,32,29,35,32,34,2,6,8,17,2,16,1,20,21,1,29,0,29,32,0,10,2,8,20,1,2,1,21,24,29,1,28,16,2,13,28,1,25,20,2,17,25,1,24}),
            new Plan(new float[]{377.12f,85.76f,377.84f,87.36f,359.32f,212.48f,371.24f,214.28f,361.24f,280.08f,380.84f,282.76f,379.12f,293.48f,382.52f,293.88f,413.24f,87.88f,423.92f,89.48f,424.92f,82.56f,434.64f,83.96f,438.72f,57.88f,383.84f,49.16f,384.32f,46.16f,366.24f,43.16f,365.64f,46.28f,341.20f,42,336.16f,75.60f,363.84f,79.76f,363.32f,83.68f},new int[]{42},new int[]{1,2,3,3,4,5,5,6,7,8,9,10,10,11,12,13,14,15,16,17,18,19,20,0,8,3,5,5,7,8,13,10,12,13,15,16,16,18,19,3,8,1,10,13,8,13,16,19,0,1,8,0,13,19,13,0,8}),
            new Plan(new float[]{-89.80f,143.60f,-89.60f,142,-88.68f,142.12f,-87.28f,133.32f,-92.20f,132.60f,-89.60f,114.72f,-88.68f,114.92f,-85.60f,111.12f,-84.08f,111.32f,-82.80f,102.52f,-84.08f,102.32f,-83.88f,101.40f,-86.60f,97.80f,-38.48f,62.12f,-36.72f,64.60f,-30.80f,60.40f,-32.48f,57.92f,-26,53,-25.72f,53.12f,-51.08f,18.88f,-56.48f,22.92f,-50.88f,30.80f,-105.88f,71.72f,-107.80f,69.40f,-113.68f,69.92f,-113.08f,66,-150.20f,60.40f,-153.48f,65.20f,-164.08f,63.52f,-165.60f,74.08f,-167.40f,73.92f,-170.20f,77.52f,-171.20f,77.40f,-173.20f,91.80f,-169.68f,92.32f,-170.08f,93.92f,-168.28f,94.20f,-174.60f,138.32f,-95,150.32f,-94.28f,145.20f},new int[]{80},new int[]{1,2,3,5,6,7,10,8,9,10,11,12,13,14,15,17,18,19,19,20,21,22,23,24,24,25,26,27,28,29,29,30,31,31,32,33,34,35,36,39,37,38,39,0,1,1,3,4,8,10,7,13,15,16,21,17,19,24,26,27,34,29,31,31,33,34,4,37,39,39,1,4,12,7,10,17,21,16,29,36,27,36,29,34,37,4,36,36,4,5,7,12,5,16,21,13,27,36,24,24,36,5,22,13,21,12,24,5,13,22,12,24,12,22}),
            new Plan(new float[]{-215.08f,-192.20f,-216.60f,-181.12f,-192.08f,-177.40f,-190.40f,-188.80f,-171.48f,-186,-173,-174.60f,-148.40f,-170.80f,-146.88f,-182.32f,-127.68f,-179.40f,-129.48f,-168.20f,-104.88f,-164.40f,-103.20f,-175.80f,-84.20f,-172.92f,-85.80f,-161.40f,-61.40f,-157.92f,-59.68f,-169.32f,-40.40f,-166.40f,-42,-155.12f,-10.80f,-150.52f,-6.20f,-181.20f,-112.88f,-197.12f,-114.48f,-185.92f,-133.68f,-188.72f,-132.08f,-199.92f,-156.60f,-203.52f,-158.08f,-192.40f,-177.20f,-195.12f,-175.60f,-206.40f,-200.20f,-210,-201.80f,-198.80f,-220.80f,-201.72f,-219,-212.80f,-227.80f,-214.20f,-232,-186.52f,-223.40f,-185.20f,-222.28f,-193.20f},new int[]{72},new int[]{3,1,2,7,5,6,8,9,10,12,13,14,16,17,18,11,20,21,25,23,24,29,27,28,30,31,32,35,33,34,1,3,0,5,7,4,8,10,11,12,14,15,16,18,19,23,25,22,27,29,26,30,33,35,7,25,4,20,11,12,20,15,19,15,16,19,3,29,0,33,30,32,11,21,8,15,20,12,0,30,35,22,8,21,30,0,29,8,22,7,29,3,26,25,7,22,4,26,3,26,4,25}),
            new Plan(new float[]{54.96f,-425.36f,60.84f,-465.68f,61.64f,-465.56f,63.16f,-475.76f,62.44f,-475.88f,69.96f,-526.48f,71.44f,-526.28f,72.16f,-530.88f,71.16f,-530.96f,72.04f,-536.56f,71.36f,-536.68f,79.36f,-589.48f,79.84f,-589.36f,81.36f,-599.56f,80.56f,-599.68f,88.44f,-652.76f,89.16f,-652.68f,90.44f,-662.28f,80.64f,-682.28f,69.36f,-707.68f,70.24f,-715.08f,52.24f,-717.88f,50.64f,-706.48f,62.36f,-704.76f,81.64f,-661.56f,73.44f,-600.88f,71.76f,-601.16f,70.24f,-590.88f,71.84f,-590.68f,64.16f,-537.88f,62.44f,-538.08f,60.96f,-527.76f,62.64f,-527.48f,55.24f,-476.96f,53.56f,-477.16f,52.04f,-466.96f,53.64f,-466.68f,47.16f,-424.08f,45.56f,-424.12f,99.08f,-416.08f,62.44f,-421.88f,62.84f,-424.28f},new int[]{84},new int[]{1,2,3,8,6,7,8,9,10,11,12,13,15,16,17,23,20,21,21,22,23,28,26,27,32,30,31,36,34,35,40,38,39,40,41,0,1,3,4,6,8,5,11,13,14,24,17,18,20,23,19,26,28,25,30,32,29,34,36,33,38,40,37,29,11,28,29,8,10,15,25,14,19,23,18,5,32,4,0,36,37,37,40,0,11,29,10,24,18,23,33,4,32,1,36,0,28,14,25,17,24,15,4,33,1,36,1,33,25,15,24,8,32,5,14,28,11,8,29,32}),
            new Plan(new float[]{-22.44f,-388.68f,-10.76f,-396.76f,15.80f,-392.96f,17.52f,-404.36f,-0.84f,-406.88f,-9.44f,-418.76f,-26.44f,-421.48f,-38.04f,-412.88f,-65.04f,-416.88f,-66.76f,-405.48f,-48.04f,-402.68f,-39.64f,-391.08f},new int[]{24},new int[]{4,2,3,1,6,7,10,8,9,7,11,0,2,4,1,6,1,5,8,10,7,7,0,1,5,1,4,11,7,10})
        };
        static readonly Plan[] TowerOffice={
            new Plan(new float[]{-3.52f,-3.18f,-1.79f,-4.02f,0.08f,-4.24f,1.91f,-3.85f,3.53f,-2.90f,4.74f,-1.48f,5.45f,0.26f,5.56f,2.13f,5,4.05f,14.11f,9.43f,7.73f,-25.66f,-8.68f,-22.68f,-4.89f,-1.81f},new int[]{26},new int[]{7,8,9,2,10,11,11,12,0,6,7,9,11,0,1,5,6,9,11,1,2,10,5,9,10,2,3,5,10,4,10,3,4}),
            new Plan(new float[]{125.73f,-16.29f,122.98f,-34.86f,75.09f,-27.77f,72.87f,-42.80f,55.03f,-40.17f,57.22f,-25.41f,31.51f,-21.61f,32.84f,-12.62f,39.82f,-13.66f,42.10f,1.77f,53.67f,0.05f,52.85f,-5.51f},new int[]{24},new int[]{0,1,2,5,3,4,8,6,7,11,9,10,11,0,2,3,5,2,6,8,5,9,11,8,11,2,5,5,8,11})
        };
        static readonly Plan[] BasePlan={
            new Plan(new float[]{-60.20f,-56.20f,-58.50f,-54.20f,-53.70f,-52.50f,-46.90f,-51.70f,-12.30f,-50.60f,-8.50f,-48.80f,-5.50f,-46.60f,-2.20f,-43.30f,-0.40f,-39.50f,0.40f,-35.10f,0.20f,-30.70f,-12.50f,84.60f,-12.50f,87.90f,-11.50f,89.80f,-9.60f,91.10f,33.30f,97.20f,35.30f,97.30f,37.40f,96.80f,39.10f,95.30f,54.40f,6.10f,62,-48.30f,60.90f,-54.20f,55.20f,-65.10f,47,-76.60f,41.50f,-82.40f,34.90f,-86.70f,22.90f,-92.90f,16.40f,-95,5.30f,-96.60f,-15.80f,-97.30f,-58.30f,-95,-62,-92.60f},new int[]{64},new int[]{0,1,2,29,3,4,14,11,12,12,13,14,18,15,16,16,17,18,8,23,7,20,21,22,7,24,25,6,25,26,5,27,28,3,29,30,30,31,0,3,0,2,15,11,14,11,15,18,23,8,22,24,7,23,4,28,29,3,30,0,19,11,18,9,20,8,5,28,4,11,19,10,6,27,5,20,10,19,27,6,26,10,20,9,25,6,7,22,8,20})
        };
        static readonly Plan[] Eave={
            new Plan(new float[]{-78.15f,-61.02f,-77.32f,-57.06f,-76.50f,-53.10f,-75.68f,-49.14f,-74.86f,-45.18f,-73.08f,-41.92f,-71.14f,-40.23f,-69.20f,-38.54f,-65.38f,-37.66f,-61.57f,-36.79f,-57.78f,-36.83f,-53.99f,-36.88f,-49.79f,-37.33f,-45.59f,-37.78f,-41.39f,-38.24f,-37.19f,-38.69f,-32.99f,-39.14f,-28.79f,-39.60f,-24.59f,-40.05f,-20.40f,-40.50f,-18.86f,-40.15f,-15.59f,-38.29f,-14.01f,-36.92f,-12.91f,-35.43f,-11.94f,-32.44f,-11.62f,-29.44f,-11.46f,-25.19f,-11.29f,-20.93f,-11.12f,-16.67f,-10.96f,-12.42f,-10.79f,-8.16f,-10.62f,-3.91f,-10.46f,0.35f,-10.29f,4.60f,-10.12f,8.86f,-9.96f,13.12f,-9.79f,17.37f,-9.62f,21.63f,-9.46f,25.88f,-9.29f,30.14f,-9.12f,34.40f,-8.96f,38.65f,-8.79f,42.91f,-8.62f,47.16f,-8.46f,51.42f,-8.29f,55.67f,-8.12f,59.93f,-7.95f,64.19f,-7.79f,68.44f,-7.62f,72.70f,-7.45f,76.95f,-7.29f,81.21f,-7.12f,85.46f,-6.70f,87.94f,-6.28f,90.41f,-5.24f,92.83f,-4.07f,94.56f,-1.46f,96.75f,-0.77f,96.99f,3.45f,97,7.68f,97,11.90f,97,16.12f,97,20.34f,97,24.56f,97,26.44f,95.78f,28.74f,94.91f,32.39f,94.85f,36.04f,94.80f,39.70f,94.74f,43.35f,94.68f,47,94.62f,50.15f,93.77f,53.30f,92.92f,55.57f,90.12f,56.27f,87.59f,56.35f,83.81f,56.43f,80.04f,56.51f,76.26f,56.09f,73.38f,55.66f,70.50f,55.66f,66.16f,55.66f,61.82f,55.66f,57.48f,55.66f,53.14f,55.66f,48.81f,55.66f,44.47f,55.66f,40.13f,55.66f,35.79f,55.66f,31.45f,55.66f,27.11f,55.66f,22.78f,55.66f,18.44f,55.66f,14.10f,55.66f,9.76f,55.66f,5.42f,55.66f,1.09f,55.66f,-3.25f,55.66f,-7.59f,55.66f,-11.93f,55.66f,-16.27f,55.66f,-20.61f,55.97f,-22.67f,56.92f,-25.89f,57.87f,-29.12f,57.83f,-32.99f,57.79f,-36.85f,57.76f,-40.72f,57.72f,-44.58f,57.68f,-48.45f,57.64f,-52.31f,57.61f,-56.18f,56.48f,-60.02f,55.35f,-63.86f,52.99f,-67.23f,50.62f,-70.60f,49.21f,-71.95f,47.11f,-72.86f,44.99f,-74.57f,44.22f,-75.70f,43,-78.98f,41.92f,-80.14f,38.69f,-82.66f,35.46f,-85.19f,32.22f,-87.71f,28.99f,-90.24f,25.76f,-92.76f,22.23f,-94.08f,18.71f,-95.40f,15.18f,-96.72f,11,-96.72f,8.33f,-97.23f,4.80f,-99.34f,1.37f,-99.44f,-2.07f,-99.54f,-5.50f,-99.65f,-8.93f,-99.75f,-13.06f,-99.27f,-17.18f,-98.79f,-21.31f,-98.31f,-23.53f,-97.40f,-25.75f,-96.49f,-27.11f,-96.29f,-29.83f,-96.59f,-32.55f,-96.89f,-36.58f,-96.04f,-40.61f,-95.20f,-44.65f,-94.35f,-48.68f,-93.51f,-52.71f,-92.66f,-56.75f,-91.81f,-60.78f,-90.97f,-64.81f,-90.12f,-68.85f,-89.28f,-72.88f,-88.43f,-74.86f,-86.88f,-76.84f,-85.33f,-78.01f,-83.36f,-78.19f,-80.50f,-77.61f,-77.09f,-77.04f,-73.68f,-76.46f,-70.27f,-77.04f,-67.58f,-78.97f,-64.99f},new int[]{328},new int[]{6,3,4,4,5,6,6,7,8,3,9,10,1,11,12,149,13,14,137,20,135,125,22,124,37,92,36,91,38,90,40,89,39,42,87,41,86,43,85,84,45,83,47,82,46,62,50,61,59,52,53,59,53,54,59,56,58,56,57,58,52,59,60,63,64,65,71,76,70,76,72,75,72,73,74,70,77,69,80,68,79,69,79,68,105,103,104,25,105,106,118,109,117,112,117,110,110,111,112,112,113,114,117,115,116,119,120,121,131,21,130,127,125,126,130,128,129,131,132,133,137,135,136,146,17,145,138,139,140,143,144,145,148,15,147,14,148,149,160,153,159,155,153,154,158,156,157,155,158,159,152,161,151,162,163,0,9,3,8,3,6,8,11,2,10,134,20,131,92,37,91,39,90,38,89,40,88,87,42,86,44,85,43,46,83,45,82,47,66,51,61,50,60,51,52,56,59,55,51,60,61,66,49,65,72,76,71,75,72,74,79,69,78,105,102,103,110,117,109,117,112,114,115,117,114,119,121,122,130,125,127,128,130,127,131,133,134,18,142,17,138,140,141,142,143,145,15,148,14,159,153,155,156,158,155,1,162,0,3,10,2,161,12,13,38,91,37,85,44,84,63,49,62,50,62,49,59,54,55,48,66,47,77,70,76,68,80,67,24,106,107,23,109,118,21,131,20,123,119,122,22,123,124,145,17,142,20,134,135,16,147,15,153,160,152,161,152,160,12,162,1,11,1,2,43,86,42,65,49,63,49,66,48,78,69,77,66,80,81,108,24,107,22,119,123,19,142,18,13,149,150,151,161,150,12,161,162,41,88,40,83,46,82,80,66,67,25,106,24,22,130,21,142,19,141,147,16,146,13,150,161,90,39,89,82,66,81,105,25,102,141,19,138,17,146,16,93,36,92,45,84,44,26,102,25,20,138,19,36,93,35,88,41,87,102,26,101,138,20,137,94,35,93,27,101,26,130,22,125,35,94,34,28,101,27,23,119,22,95,34,94,101,28,100,119,23,118,34,95,33,29,100,28,109,23,108,96,33,95,100,29,99,24,108,23,30,99,29,33,96,32,99,30,98,97,32,96,31,98,30,32,97,31,98,31,97})
        };
        static readonly Plan[] JetRim={
            new Plan(new float[]{-65.81f,-44.94f,-63.28f,-44.45f,-60.75f,-43.96f,-57.37f,-44.07f,-54,-44.18f,-49.71f,-44.68f,-45.41f,-45.19f,-41.12f,-45.69f,-36.83f,-46.20f,-32.54f,-46.70f,-28.25f,-47.21f,-23.96f,-47.71f,-19.67f,-48.21f,-15.62f,-46.99f,-12.11f,-44.74f,-8.60f,-42.49f,-6.25f,-38.98f,-4.81f,-34.77f,-4.36f,-30.37f,-4.18f,-25.92f,-4.01f,-21.46f,-3.83f,-17.01f,-3.66f,-12.55f,-3.48f,-8.10f,-3.31f,-3.64f,-3.13f,0.81f,-2.96f,5.27f,-2.78f,9.72f,-2.61f,14.18f,-2.43f,18.63f,-2.26f,23.08f,-2.09f,27.54f,-1.91f,31.99f,-1.74f,36.45f,-1.56f,40.90f,-1.39f,45.36f,-1.21f,49.81f,-1.04f,54.27f,-0.86f,58.72f,-0.69f,63.18f,-0.51f,67.63f,-0.34f,72.08f,-0.17f,76.54f,0.01f,80.99f,0.18f,85.45f,0.74f,88.82f,2.02f,90.52f,4.32f,91.51f,8.61f,91.48f,12.91f,91.45f,17.21f,91.42f,21.51f,91.38f,25.80f,91.35f,30.10f,91.32f,34.40f,91.28f,38.70f,91.25f,42.99f,91.22f,47.29f,91.19f,51.37f,90.11f,52.80f,88.12f,52.89f,83.97f,52.98f,79.82f,53.07f,75.67f,52.21f,72.12f,52.21f,67.58f,52.21f,63.04f,52.21f,58.49f,52.21f,53.95f,52.21f,49.40f,52.21f,44.86f,52.21f,40.32f,52.21f,35.77f,52.21f,31.23f,52.21f,26.69f,52.21f,22.14f,52.21f,17.60f,52.21f,13.05f,52.21f,8.51f,52.21f,3.97f,52.21f,-0.58f,52.21f,-5.12f,52.21f,-9.66f,52.21f,-14.21f,52.21f,-18.75f,52.21f,-23.30f,53.32f,-26.06f,54.43f,-28.82f,54.39f,-32.81f,54.35f,-36.80f,54.31f,-40.79f,54.27f,-44.78f,54.23f,-48.77f,54.19f,-52.76f,54.15f,-56.76f,53.15f,-59.72f,52.14f,-62.68f,49.81f,-65.87f,47.48f,-69.07f,44.93f,-69.41f,42.37f,-69.75f,40.98f,-70.65f,39.69f,-73.63f,40.44f,-76.23f,40.14f,-77.15f,37.02f,-79.63f,33.91f,-82.11f,30.79f,-84.59f,27.67f,-87.07f,24.55f,-89.55f,21.03f,-90.88f,17.50f,-92.20f,13.98f,-93.53f,12.91f,-93.42f,11.01f,-91.59f,7.83f,-91.14f,5.25f,-93.06f,4.57f,-95.42f,3.74f,-96.11f,-0.56f,-96.18f,-4.86f,-96.24f,-9.16f,-96.31f,-13.16f,-95.83f,-17.16f,-95.34f,-21.17f,-94.86f,-22.60f,-91.96f,-25.35f,-90.20f,-28.50f,-90.88f,-30.23f,-93.25f,-31.39f,-93.61f,-35.84f,-92.69f,-40.28f,-91.78f,-44.73f,-90.86f,-49.18f,-89.95f,-53.63f,-89.03f,-58.07f,-88.12f,-62.52f,-87.20f,-66.97f,-86.29f,-71.41f,-85.37f,-74.67f,-82.69f,-74.91f,-81.66f,-74.04f,-77.34f,-73.17f,-73.01f,-72.30f,-68.69f,-71.43f,-64.37f,-70.56f,-60.04f,-69.69f,-55.72f,-68.82f,-51.40f,-67.96f,-47.07f},new int[]{296},new int[]{146,2,3,145,4,5,131,7,8,126,9,10,76,29,75,31,74,30,32,73,31,33,72,32,34,71,33,39,66,38,40,65,39,52,40,51,51,41,50,50,42,49,44,48,43,47,44,45,45,46,47,54,63,53,56,61,55,57,60,56,59,57,58,57,59,60,55,63,54,87,85,86,84,87,88,92,99,91,92,93,94,94,95,96,96,97,98,101,102,103,101,105,106,107,108,109,113,111,112,115,116,117,115,118,119,13,121,124,122,123,124,126,127,128,8,130,131,135,142,134,141,136,140,140,137,139,137,138,139,134,143,133,5,144,145,1,147,0,2,146,1,144,5,6,75,30,74,38,67,37,65,40,52,49,43,48,48,44,47,64,53,63,62,55,61,61,56,60,53,64,52,87,84,85,100,91,99,96,99,94,99,96,98,101,103,104,109,113,107,113,109,110,111,113,110,118,115,117,124,121,122,12,124,125,126,128,129,136,141,135,137,140,136,6,133,143,3,145,146,147,1,146,132,6,7,74,31,73,66,39,65,43,49,42,65,52,64,63,55,62,67,38,66,17,88,89,94,99,92,105,101,104,114,107,113,106,15,101,114,115,119,121,13,120,130,126,129,142,135,141,144,6,143,145,3,4,73,32,72,41,51,40,42,50,41,37,68,36,69,36,68,91,100,90,15,106,114,120,114,119,9,126,130,6,132,133,130,8,9,71,34,70,35,70,34,17,90,100,107,114,106,7,131,132,143,134,142,72,33,71,70,35,69,88,17,18,13,114,120,10,125,126,125,10,11,30,75,29,36,69,35,88,18,84,124,12,13,125,11,12,29,76,28,68,37,67,19,84,18,114,13,14,15,114,14,28,76,27,20,84,19,101,15,100,77,27,76,84,20,83,16,100,15,27,77,26,21,83,20,17,100,16,78,26,77,83,21,82,90,17,89,26,78,25,22,82,21,82,22,81,23,81,22,79,25,78,81,23,80,25,79,24,24,80,23,80,24,79})
        };
        static readonly float[] SkinFine=new float[]{-78.19f,-80.50f,-77.94f,-79,-77,-79,-78.01f,-83.36f,-77,-85,-77.03f,-85,-77.04f,-73.68f,-77,-73.47f,-77.61f,-77.09f,-77,-67,-77,-67.76f,-77.04f,-67.58f,-77.47f,-67,-78.97f,-64.99f,-77,-61,-78.15f,-61.02f,-78.14f,-61,-77.32f,-57.06f,-77,-55.50f,-76.84f,-85.33f,-77,-85.05f,-74.86f,-86.88f,-71,-85,-71,-88.83f,-72.88f,-88.43f,-71,-79,-71,-73,-76.92f,-73,-71,-67,-76.46f,-70.27f,-71,-61,-71,-55,-76.90f,-55,-75.68f,-49.14f,-75.65f,-49,-71,-49,-76.50f,-53.10f,-74.86f,-45.18f,-71,-43,-73.67f,-43,-71.14f,-40.23f,-71,-40.11f,-73.08f,-41.92f,-68.85f,-89.28f,-65,-85,-65,-90.08f,-65,-79,-65,-73,-65,-67,-65,-61,-65,-55,-65,-49,-65,-43,-65.38f,-37.66f,-65,-37.57f,-69.20f,-38.54f,-59,-91,-59,-91.34f,-60.63f,-91,-64.81f,-90.12f,-59,-85,-60.78f,-90.97f,-59,-79,-59,-73,-59,-67,-59,-61,-59,-55,-59,-49,-59,-43,-62.50f,-37,-59,-37,-61.57f,-36.79f,-59,-36.82f,-56.75f,-91.81f,-53,-91,-53,-92.60f,-53,-85,-53,-79,-53,-73,-53,-67,-53,-61,-53,-55,-53,-49,-53,-43,-53,-37,-53.99f,-36.88f,-53,-36.98f,-57.78f,-36.83f,-52.71f,-92.66f,-48.68f,-93.51f,-47,-91,-47,-93.86f,-47,-85,-47,-79,-47,-73,-47,-67,-47,-61,-47,-55,-47,-49,-47,-43,-49.79f,-37.33f,-52.86f,-37,-47,-37.63f,-44.65f,-94.35f,-41,-91,-41,-95.12f,-41,-85,-41,-79,-41,-73,-41,-67,-41,-61,-41,-55,-41,-49,-41,-43,-41.39f,-38.24f,-41,-38.28f,-45.59f,-37.78f,-40.61f,-95.20f,-36.58f,-96.04f,-35,-91,-35,-96.37f,-35,-85,-35,-79,-35,-73,-35,-67,-35,-61,-35,-55,-35,-49,-35,-43,-37.19f,-38.69f,-35,-38.93f,-32.55f,-96.89f,-29.83f,-96.59f,-29,-91,-29,-96.50f,-29,-85,-29,-79,-29,-73,-29,-67,-29,-61,-29,-55,-29,-49,-29,-43,-32.99f,-39.14f,-29,-39.57f,-23,-97,-23,-97.62f,-23.53f,-97.40f,-24.50f,-97,-27.11f,-96.29f,-23,-91,-25.75f,-96.49f,-23,-85,-23,-79,-23,-73,-23,-67,-23,-61,-23,-55,-23,-49,-23,-43,-24.59f,-40.05f,-23,-40.22f,-28.79f,-39.60f,-21.31f,-98.31f,-17.18f,-98.79f,-17,-97,-17,-98.81f,-17,-91,-17,-85,-17,-79,-17,-73,-17,-67,-17,-61,-17,-55,-17,-49,-17,-43,-18.86f,-40.15f,-17,-39.09f,-20.40f,-40.50f,-13.06f,-99.27f,-11,-97,-11,-99.51f,-11,-91,-11,-85,-11,-79,-11,-73,-11,-67,-11,-61,-11,-55,-11,-49,-11,-43,-14.10f,-37,-11,-37,-15.59f,-38.29f,-11.94f,-32.44f,-11.79f,-31,-11,-31,-14.01f,-36.92f,-12.91f,-35.43f,-11.46f,-25.19f,-11.45f,-25,-11,-25,-11.62f,-29.44f,-11.29f,-20.93f,-11,-19,-11.22f,-19,-11.12f,-16.67f,-11,-13.51f,-8.93f,-99.75f,-5.50f,-99.65f,-5,-97,-5,-99.63f,-5,-91,-5,-85,-5,-79,-5,-73,-5,-67,-5,-61,-5,-55,-5,-49,-5,-43,-5,-37,-5,-31,-5,-25,-5,-19,-5,-13,-10.98f,-13,-10.79f,-8.16f,-10.74f,-7,-5,-7,-10.96f,-12.42f,-10.62f,-3.91f,-5,-1,-10.51f,-1,-10.29f,4.60f,-10.27f,5,-5,5,-10.46f,0.35f,-10.12f,8.86f,-5,11,-10.04f,11,-9.96f,13.12f,-5,17,-9.80f,17,-9.62f,21.63f,-9.57f,23,-5,23,-9.79f,17.37f,-9.46f,25.88f,-5,29,-9.33f,29,-9.12f,34.40f,-9.10f,35,-5,35,-9.29f,30.14f,-8.96f,38.65f,-5,41,-8.86f,41,-8.79f,42.91f,-5,47,-8.63f,47,-8.46f,51.42f,-8.39f,53,-5,53,-8.62f,47.16f,-8.29f,55.67f,-5,59,-8.16f,59,-7.95f,64.19f,-7.92f,65,-5,65,-8.12f,59.93f,-7.79f,68.44f,-5,71,-7.69f,71,-7.45f,76.95f,-7.45f,77,-5,77,-7.62f,72.70f,-7.29f,81.21f,-5,83,-7.22f,83,-6.70f,87.94f,-6.52f,89,-5,89,-7.12f,85.46f,-5.24f,92.83f,-5,93.19f,-6.28f,90.41f,-2.07f,-99.54f,1,-97,1,-99.45f,1,-91,1,-85,1,-79,1,-73,1,-67,1,-61,1,-55,1,-49,1,-43,1,-37,1,-31,1,-25,1,-19,1,-13,1,-7,1,-1,1,5,1,11,1,17,1,23,1,29,1,35,1,41,1,47,1,53,1,59,1,65,1,71,1,77,1,83,1,89,-3.55f,95,1,95,-4.07f,94.56f,-0.77f,96.99f,1,96.99f,-1.46f,96.75f,1.37f,-99.44f,4.80f,-99.34f,7,-97,7,-98.02f,7,-91,7,-85,7,-79,7,-73,7,-67,7,-61,7,-55,7,-49,7,-43,7,-37,7,-31,7,-25,7,-19,7,-13,7,-7,7,-1,7,5,7,11,7,17,7,23,7,29,7,35,7,41,7,47,7,53,7,59,7,65,7,71,7,77,7,83,7,89,7,95,3.45f,97,7,97,9.53f,-97,8.33f,-97.23f,11,-96.72f,13,-91,13,-96.72f,13,-85,13,-79,13,-73,13,-67,13,-61,13,-55,13,-49,13,-43,13,-37,13,-31,13,-25,13,-19,13,-13,13,-7,13,-1,13,5,13,11,13,17,13,23,13,29,13,35,13,41,13,47,13,53,13,59,13,65,13,71,13,77,13,83,13,89,13,95,11.90f,97,13,97,7.68f,97,15.18f,-96.72f,18.71f,-95.40f,19,-91,19,-95.29f,19,-85,19,-79,19,-73,19,-67,19,-61,19,-55,19,-49,19,-43,19,-37,19,-31,19,-25,19,-19,19,-13,19,-7,19,-1,19,5,19,11,19,17,19,23,19,29,19,35,19,41,19,47,19,53,19,59,19,65,19,71,19,77,19,83,19,89,19,95,16.12f,97,19,97,22.23f,-94.08f,25,-91,25,-93.04f,25,-85,25,-79,25,-73,25,-67,25,-61,25,-55,25,-49,25,-43,25,-37,25,-31,25,-25,25,-19,25,-13,25,-7,25,-1,25,5,25,11,25,17,25,23,25,29,25,35,25,41,25,47,25,53,25,59,25,65,25,71,25,77,25,83,25,89,25,95,24.56f,97,25,96.72f,20.34f,97,25.76f,-92.76f,28.01f,-91,28.99f,-90.24f,31,-85,31,-88.67f,31,-79,31,-73,31,-67,31,-61,31,-55,31,-49,31,-43,31,-37,31,-31,31,-25,31,-19,31,-13,31,-7,31,-1,31,5,31,11,31,17,31,23,31,29,31,35,31,41,31,47,31,53,31,59,31,65,31,71,31,77,31,83,31,89,28.74f,94.91f,28.51f,95,31,94.88f,26.44f,95.78f,32.22f,-87.71f,35.70f,-85,35.46f,-85.19f,37,-83.98f,37,-79,37,-73,37,-67,37,-61,37,-55,37,-49,37,-43,37,-37,37,-31,37,-25,37,-19,37,-13,37,-7,37,-1,37,5,37,11,37,17,37,23,37,29,37,35,37,41,37,47,37,53,37,59,37,65,37,71,37,77,37,83,37,89,36.04f,94.80f,37,94.78f,32.39f,94.85f,38.69f,-82.66f,42.98f,-79,41.92f,-80.14f,43,-78.97f,43,-73,43,-67,43,-61,43,-55,43,-49,43,-43,43,-37,43,-31,43,-25,43,-19,43,-13,43,-7,43,-1,43,5,43,11,43,17,43,23,43,29,43,35,43,41,43,47,43,53,43,59,43,65,43,71,43,77,43,83,43,89,39.70f,94.74f,43,94.68f,44.22f,-75.70f,46.93f,-73,44.99f,-74.57f,47.11f,-72.86f,49,-67,49,-72.04f,49,-61,49,-55,49,-49,49,-43,49,-37,49,-31,49,-25,49,-19,49,-13,49,-7,49,-1,49,5,49,11,49,17,49,23,49,29,49,35,49,41,49,47,49,53,49,59,49,65,49,71,49,77,49,83,49,89,47,94.62f,49,94.08f,43.35f,94.68f,49.21f,-71.95f,52.99f,-67.23f,53.15f,-67,50.62f,-70.60f,55,-64.36f,55,-61,55,-55,55,-49,55,-43,55,-37,55,-31,55,-25,55,-19,55,-13,55,-7,55,-1,55,5,55,11,55,17,55,23,55,29,55,35,55,41,55,47,55,53,55,59,55,65,55,71,55,77,55,83,55,89,55,90.83f,50.15f,93.77f,53.30f,92.92f,55.35f,-63.86f,56.19f,-61,56.48f,-60.02f,57.61f,-56.18f,57.62f,-55,57.64f,-52.31f,57.68f,-49,57.68f,-48.45f,57.72f,-44.58f,57.73f,-43,57.76f,-40.72f,57.79f,-37,57.79f,-36.85f,57.83f,-32.99f,57.85f,-31,57.87f,-29.12f,56.92f,-25.89f,56.65f,-25,55.97f,-22.67f,55.66f,-20.61f,55.66f,-19,55.66f,-16.27f,55.66f,-13,55.66f,-11.93f,55.66f,-7.59f,55.66f,-7,55.66f,-3.25f,55.66f,-1,55.66f,1.09f,55.66f,5,55.66f,5.42f,55.66f,9.76f,55.66f,11,55.66f,14.10f,55.66f,17,55.66f,18.44f,55.66f,22.78f,55.66f,23,55.66f,27.11f,55.66f,29,55.66f,31.45f,55.66f,35,55.66f,35.79f,55.66f,40.13f,55.66f,41,55.66f,44.47f,55.66f,47,55.66f,48.81f,55.66f,53,55.66f,53.14f,55.66f,57.48f,55.66f,59,55.66f,61.82f,55.66f,65,55.66f,66.16f,55.74f,71,55.66f,70.50f,56.09f,73.38f,56.51f,76.26f,56.49f,77,56.43f,80.04f,56.36f,83,56.35f,83.81f,56.27f,87.59f,55.88f,89,55.57f,90.12f};
        static readonly int[] FacetsFine={0,1,2,3,4,5,2,3,0,3,2,4,6,7,2,2,1,8,8,6,2,9,10,11,11,12,9,13,14,9,9,12,13,14,15,16,15,14,13,14,16,17,17,18,14,4,19,20,21,4,22,22,23,24,4,21,19,21,22,24,2,25,22,22,4,2,7,25,2,26,7,27,7,26,25,10,9,28,29,26,27,29,10,28,26,29,28,14,30,28,28,9,14,18,30,14,31,18,32,18,31,30,33,34,35,36,31,32,36,33,35,31,36,35,37,38,35,35,34,37,38,37,39,40,41,38,38,39,42,42,40,38,43,22,44,44,45,43,22,43,23,25,46,44,44,22,25,26,47,46,46,25,26,28,48,47,47,26,28,30,49,48,48,28,30,31,50,49,49,30,31,35,51,50,50,31,35,38,52,51,51,35,38,53,54,52,55,38,41,52,55,53,38,55,52,56,57,58,59,45,44,58,60,56,60,58,61,61,59,44,60,61,44,46,62,60,60,44,46,47,63,62,62,46,47,48,64,63,63,47,48,49,65,64,64,48,49,50,66,65,65,49,50,51,67,66,66,50,51,52,68,67,67,51,52,69,68,52,52,54,69,68,69,70,71,70,69,70,71,72,73,56,74,74,75,73,56,73,57,60,76,74,74,56,60,62,77,76,76,60,62,63,78,77,77,62,63,64,79,78,78,63,64,65,80,79,79,64,65,66,81,80,80,65,66,67,82,81,81,66,67,68,83,82,82,67,68,70,84,83,83,68,70,85,86,84,87,70,72,70,87,85,70,85,84,88,75,74,89,90,91,74,89,88,89,74,90,76,92,90,90,74,76,77,93,92,92,76,77,78,94,93,93,77,78,79,95,94,94,78,79,80,96,95,95,79,80,81,97,96,96,80,81,82,98,97,97,81,82,83,99,98,98,82,83,100,99,83,83,84,101,99,100,102,100,83,101,103,90,104,104,105,103,90,103,91,92,106,104,104,90,92,93,107,106,106,92,93,94,108,107,107,93,94,95,109,108,108,94,95,96,110,109,109,95,96,97,111,110,110,96,97,98,112,111,111,97,98,99,113,112,112,98,99,114,115,113,116,99,102,113,116,114,116,113,99,117,105,104,118,119,120,118,117,104,119,118,104,106,121,119,119,104,106,107,122,121,121,106,107,108,123,122,122,107,108,109,124,123,123,108,109,110,125,124,124,109,110,111,126,125,125,110,111,112,127,126,126,111,112,113,128,127,127,112,113,129,128,113,113,115,129,128,129,130,131,120,119,132,133,134,133,131,119,131,133,132,121,135,133,133,119,121,122,136,135,135,121,122,123,137,136,136,122,123,124,138,137,137,123,124,125,139,138,138,124,125,126,140,139,139,125,126,127,141,140,140,126,127,128,142,141,141,127,128,143,142,128,128,130,143,142,143,144,145,146,147,147,148,145,149,134,133,148,150,145,150,148,151,150,149,133,149,150,151,135,152,150,150,133,135,136,153,152,152,135,136,137,154,153,153,136,137,138,155,154,154,137,138,139,156,155,155,138,139,140,157,156,156,139,140,141,158,157,157,140,141,142,159,158,158,141,142,160,161,159,162,142,144,142,160,159,160,142,162,163,146,145,164,165,166,165,164,163,165,163,145,150,167,165,165,145,150,152,168,167,167,150,152,153,169,168,168,152,153,154,170,169,169,153,154,155,171,170,170,154,155,156,172,171,171,155,156,157,173,172,172,156,157,158,174,173,173,157,158,159,175,174,174,158,159,176,177,175,178,159,161,178,176,175,159,178,175,179,165,180,180,181,179,165,179,166,167,182,180,180,165,167,168,183,182,182,167,168,169,184,183,183,168,169,170,185,184,184,169,170,171,186,185,185,170,171,172,187,186,186,171,172,173,188,187,187,172,173,174,189,188,188,173,174,175,190,189,189,174,175,191,192,190,193,175,177,193,191,190,175,193,190,194,195,196,192,191,197,192,194,196,192,197,198,194,192,198,199,200,201,202,196,195,202,199,201,196,202,201,203,204,201,201,200,203,204,203,205,204,205,206,206,207,204,208,181,180,209,210,211,210,209,208,210,208,180,182,212,210,210,180,182,183,213,212,212,182,183,184,214,213,213,183,184,185,215,214,214,184,185,186,216,215,215,185,186,187,217,216,216,186,187,188,218,217,217,187,188,189,219,218,218,188,189,190,220,219,219,189,190,192,221,220,220,190,192,196,222,221,221,192,196,201,223,222,222,196,201,204,224,223,223,201,204,207,224,204,225,207,226,207,225,224,227,228,229,230,225,226,225,230,227,225,227,229,231,232,229,229,228,231,232,231,233,234,235,236,237,232,233,236,237,234,237,236,232,238,239,236,236,235,238,239,238,240,241,242,239,239,240,241,242,241,243,244,245,246,247,242,243,242,247,244,242,244,246,248,249,246,246,245,248,249,248,250,251,252,253,254,249,250,253,254,251,254,253,249,255,256,253,253,252,255,256,255,257,258,259,256,256,257,258,259,258,260,261,262,263,264,259,260,259,261,263,261,259,264,265,266,263,263,262,265,266,265,267,268,269,270,271,266,267,266,268,270,268,266,271,272,273,270,270,269,272,273,272,274,275,276,277,278,273,274,278,275,277,273,278,277,279,280,277,277,276,279,280,279,281,282,283,284,285,280,281,284,285,282,285,284,280,286,287,284,284,283,288,288,286,284,289,210,290,290,291,289,210,289,211,212,292,290,290,210,212,213,293,292,292,212,213,214,294,293,293,213,214,215,295,294,294,214,215,216,296,295,295,215,216,217,297,296,296,216,217,218,298,297,297,217,218,219,299,298,298,218,219,220,300,299,299,219,220,221,301,300,300,220,221,222,302,301,301,221,222,223,303,302,302,222,223,224,304,303,303,223,224,225,305,304,304,224,225,229,306,305,305,225,229,232,307,306,306,229,232,236,308,307,307,232,236,239,309,308,308,236,239,242,310,309,309,239,242,246,311,310,310,242,246,249,312,311,311,246,249,253,313,312,312,249,253,256,314,313,313,253,256,259,315,314,314,256,259,263,316,315,315,259,263,266,317,316,316,263,266,270,318,317,317,266,270,273,319,318,318,270,273,277,320,319,319,273,277,280,321,320,320,277,280,284,322,321,321,280,284,323,324,322,322,284,287,322,325,323,325,322,287,326,327,324,324,323,328,328,326,324,329,291,290,330,331,332,290,330,329,331,330,290,292,333,331,331,290,292,293,334,333,333,292,293,294,335,334,334,293,294,295,336,335,335,294,295,296,337,336,336,295,296,297,338,337,337,296,297,298,339,338,338,297,298,299,340,339,339,298,299,300,341,340,340,299,300,301,342,341,341,300,301,302,343,342,342,301,302,303,344,343,343,302,303,304,345,344,344,303,304,305,346,345,345,304,305,306,347,346,346,305,306,307,348,347,347,306,307,308,349,348,348,307,308,309,350,349,349,308,309,310,351,350,350,309,310,311,352,351,351,310,311,312,353,352,352,311,312,313,354,353,353,312,313,314,355,354,354,313,314,315,356,355,355,314,315,316,357,356,356,315,316,317,358,357,357,316,317,318,359,358,358,317,318,319,360,359,359,318,319,320,361,360,360,319,320,321,362,361,361,320,321,322,363,362,362,321,322,324,364,363,363,322,324,365,364,324,324,327,365,364,365,366,331,367,368,368,332,331,367,331,333,369,370,371,369,367,333,370,369,333,334,372,370,370,333,334,335,373,372,372,334,335,336,374,373,373,335,336,337,375,374,374,336,337,338,376,375,375,337,338,339,377,376,376,338,339,340,378,377,377,339,340,341,379,378,378,340,341,342,380,379,379,341,342,343,381,380,380,342,343,344,382,381,381,343,344,345,383,382,382,344,345,346,384,383,383,345,346,347,385,384,384,346,347,348,386,385,385,347,348,349,387,386,386,348,349,350,388,387,387,349,350,351,389,388,388,350,351,352,390,389,389,351,352,353,391,390,390,352,353,354,392,391,391,353,354,355,393,392,392,354,355,356,394,393,393,355,356,357,395,394,394,356,357,358,396,395,395,357,358,359,397,396,396,358,359,360,398,397,397,359,360,361,399,398,398,360,361,362,400,399,399,361,362,363,401,400,400,362,363,364,402,401,401,363,364,403,404,402,405,364,366,364,403,402,403,364,405,406,371,370,407,408,409,370,407,406,407,370,408,372,410,408,408,370,372,373,411,410,410,372,373,374,412,411,411,373,374,375,413,412,412,374,375,376,414,413,413,375,376,377,415,414,414,376,377,378,416,415,415,377,378,379,417,416,416,378,379,380,418,417,417,379,380,381,419,418,418,380,381,382,420,419,419,381,382,383,421,420,420,382,383,384,422,421,421,383,384,385,423,422,422,384,385,386,424,423,423,385,386,387,425,424,424,386,387,388,426,425,425,387,388,389,427,426,426,388,389,390,428,427,427,389,390,391,429,428,428,390,391,392,430,429,429,391,392,393,431,430,430,392,393,394,432,431,431,393,394,395,433,432,432,394,395,396,434,433,433,395,396,397,435,434,434,396,397,398,436,435,435,397,398,399,437,436,436,398,399,400,438,437,437,399,400,401,439,438,438,400,401,402,440,439,439,401,402,441,440,402,402,404,441,440,441,442,443,408,444,444,445,443,408,443,409,410,446,444,444,408,410,411,447,446,446,410,411,412,448,447,447,411,412,413,449,448,448,412,413,414,450,449,449,413,414,415,451,450,450,414,415,416,452,451,451,415,416,417,453,452,452,416,417,418,454,453,453,417,418,419,455,454,454,418,419,420,456,455,455,419,420,421,457,456,456,420,421,422,458,457,457,421,422,423,459,458,458,422,423,424,460,459,459,423,424,425,461,460,460,424,425,426,462,461,461,425,426,427,463,462,462,426,427,428,464,463,463,427,428,429,465,464,464,428,429,430,466,465,465,429,430,431,467,466,466,430,431,432,468,467,467,431,432,433,469,468,468,432,433,434,470,469,469,433,434,435,471,470,470,434,435,436,472,471,471,435,436,437,473,472,472,436,437,438,474,473,473,437,438,439,475,474,474,438,439,440,476,475,475,439,440,477,478,476,479,440,442,479,477,476,440,479,476,480,444,481,444,480,445,482,444,446,446,483,484,444,482,481,482,446,484,447,485,483,483,446,447,448,486,485,485,447,448,449,487,486,486,448,449,450,488,487,487,449,450,451,489,488,488,450,451,452,490,489,489,451,452,453,491,490,490,452,453,454,492,491,491,453,454,455,493,492,492,454,455,456,494,493,493,455,456,457,495,494,494,456,457,458,496,495,495,457,458,459,497,496,496,458,459,460,498,497,497,459,460,461,499,498,498,460,461,462,500,499,499,461,462,463,501,500,500,462,463,464,502,501,501,463,464,465,503,502,502,464,465,466,504,503,503,465,466,467,505,504,504,466,467,468,506,505,505,467,468,469,507,506,506,468,469,470,508,507,507,469,470,471,509,508,508,470,471,472,510,509,509,471,472,473,511,510,510,472,473,474,512,511,511,473,474,475,513,512,512,474,475,514,513,475,475,476,515,513,514,516,475,515,514,476,478,517,517,515,476,518,484,483,483,519,520,520,518,483,521,485,522,485,521,519,485,519,483,486,523,522,522,485,486,487,524,523,523,486,487,488,525,524,524,487,488,489,526,525,525,488,489,490,527,526,526,489,490,491,528,527,527,490,491,492,529,528,528,491,492,493,530,529,529,492,493,494,531,530,530,493,494,495,532,531,531,494,495,496,533,532,532,495,496,497,534,533,533,496,497,498,535,534,534,497,498,499,536,535,535,498,499,500,537,536,536,499,500,501,538,537,537,500,501,502,539,538,538,501,502,503,540,539,539,502,503,504,541,540,540,503,504,505,542,541,541,504,505,506,543,542,542,505,506,507,544,543,543,506,507,508,545,544,544,507,508,509,546,545,545,508,509,510,547,546,546,509,510,511,548,547,547,510,511,512,549,548,548,511,512,513,550,549,549,512,513,551,552,550,553,513,516,553,551,550,513,553,550,554,521,522,522,555,556,556,554,522,557,522,523,523,558,557,522,557,555,524,559,558,558,523,524,525,560,559,559,524,525,526,561,560,560,525,526,527,562,561,561,526,527,528,563,562,562,527,528,529,564,563,563,528,529,530,565,564,564,529,530,531,566,565,565,530,531,532,567,566,566,531,532,533,568,567,567,532,533,534,569,568,568,533,534,535,570,569,569,534,535,536,571,570,570,535,536,537,572,571,571,536,537,538,573,572,572,537,538,539,574,573,573,538,539,540,575,574,574,539,540,541,576,575,575,540,541,542,577,576,576,541,542,543,578,577,577,542,543,544,579,578,578,543,544,545,580,579,579,544,545,546,581,580,580,545,546,547,582,581,581,546,547,548,583,582,582,547,548,549,584,583,583,548,549,550,585,584,584,549,550,586,585,550,550,552,586,585,586,587,588,557,558,558,589,590,590,588,558,591,558,559,591,592,593,558,591,589,592,591,559,560,594,592,592,559,560,561,595,594,594,560,561,562,596,595,595,561,562,563,597,596,596,562,563,564,598,597,597,563,564,565,599,598,598,564,565,566,600,599,599,565,566,567,601,600,600,566,567,568,602,601,601,567,568,569,603,602,602,568,569,570,604,603,603,569,570,571,605,604,604,570,571,572,606,605,605,571,572,573,607,606,606,572,573,574,608,607,607,573,574,575,609,608,608,574,575,576,610,609,609,575,576,577,611,610,610,576,577,578,612,611,611,577,578,579,613,612,612,578,579,580,614,613,613,579,580,581,615,614,614,580,581,582,616,615,615,581,582,583,617,616,616,582,583,584,618,617,617,583,584,585,619,618,618,584,585,620,621,619,622,585,587,585,622,620,585,620,619,592,623,593,624,592,625,592,624,626,623,592,626,627,594,628,594,627,625,594,625,592,595,629,628,628,594,595,596,630,629,629,595,596,597,631,630,630,596,597,598,632,631,631,597,598,599,633,632,632,598,599,600,634,633,633,599,600,601,635,634,634,600,601,602,636,635,635,601,602,603,637,636,636,602,603,604,638,637,637,603,604,605,639,638,638,604,605,606,640,639,639,605,606,607,641,640,640,606,607,608,642,641,641,607,608,609,643,642,642,608,609,610,644,643,643,609,610,611,645,644,644,610,611,612,646,645,645,611,612,613,647,646,646,612,613,614,648,647,647,613,614,615,649,648,648,614,615,616,650,649,649,615,616,617,651,650,650,616,617,618,652,651,651,617,618,619,653,652,652,618,619,619,654,653,655,619,621,619,655,656,654,619,656,657,628,658,628,657,627,659,658,628,660,629,661,629,660,659,629,659,628,662,629,630,630,663,662,629,662,661,664,663,630,665,631,666,630,665,664,665,630,631,667,631,632,632,668,667,631,667,666,669,668,632,670,633,671,632,670,669,670,632,633,672,671,633,673,634,674,633,673,672,673,633,634,675,674,634,676,635,677,676,675,634,635,676,634,678,635,636,636,679,678,635,678,677,680,679,636,681,637,682,637,680,636,680,637,681,683,637,638,638,684,683,637,683,682,685,638,639,639,686,685,638,685,684,687,686,639,688,640,689,688,687,639,640,688,639,690,640,641,641,691,690,640,690,689,692,691,641,693,642,694,642,692,641,692,642,693,695,642,643,643,696,695,642,695,694,697,643,644,644,698,697,643,697,696,699,698,644,700,645,701,700,699,644,645,700,644,702,645,646,646,703,702,645,702,701,704,646,647,647,705,704,646,704,703,706,705,647,707,648,708,707,706,647,648,707,647,709,648,649,649,710,709,648,709,708,711,710,649,650,712,713,650,711,649,711,650,713,714,712,650,715,651,716,651,715,714,651,714,650,717,651,652,652,718,717,651,717,716,719,718,652,720,653,721,652,720,719,720,652,653,722,653,654,653,722,721};
        static readonly float[] SkinWide=new float[]{-78.01f,-83.36f,-78.03f,-83,-76,-83,-76,-85.98f,-76.84f,-85.33f,-78.19f,-80.50f,-77.04f,-73.68f,-76.46f,-70.27f,-76,-64,-78.97f,-64.99f,-78.76f,-64,-77.61f,-77.09f,-77.04f,-67.58f,-76.50f,-53.10f,-76,-50.67f,-78.15f,-61.02f,-77.32f,-57.06f,-72.88f,-88.43f,-74.86f,-86.88f,-64.81f,-90.12f,-57,-83,-60.78f,-90.97f,-57,-91.76f,-68.85f,-89.28f,-57,-64,-75.68f,-49.14f,-74.76f,-45,-57,-45,-74.86f,-45.18f,-71.14f,-40.23f,-69.20f,-38.54f,-65.38f,-37.66f,-61.57f,-36.79f,-57.78f,-36.83f,-57,-36.84f,-73.08f,-41.92f,-48.68f,-93.51f,-52.71f,-92.66f,-56.75f,-91.81f,-40.61f,-95.20f,-38,-83,-38,-95.75f,-44.65f,-94.35f,-38,-64,-38,-45,-45.59f,-37.78f,-41.39f,-38.24f,-38,-38.60f,-53.99f,-36.88f,-49.79f,-37.33f,-32.55f,-96.89f,-36.58f,-96.04f,-21.31f,-98.31f,-19,-83,-19,-98.58f,-23.53f,-97.40f,-29.83f,-96.59f,-25.75f,-96.49f,-27.11f,-96.29f,-19,-64,-19,-45,-24.59f,-40.05f,-20.40f,-40.50f,-19,-40.18f,-37.19f,-38.69f,-28.79f,-39.60f,-32.99f,-39.14f,-8.93f,-99.75f,-13.06f,-99.27f,-17.18f,-98.79f,-2.07f,-99.54f,0,-83,0,-99.48f,-5.50f,-99.65f,0,-64,0,-45,-11.62f,-29.44f,-11.49f,-26,0,-26,-15.59f,-38.29f,-18.86f,-40.15f,-11.94f,-32.44f,-14.01f,-36.92f,-12.91f,-35.43f,0,-7,-10.96f,-12.42f,-10.79f,-8.16f,-10.74f,-7,-11.46f,-25.19f,-11.29f,-20.93f,-11.12f,-16.67f,-10.12f,8.86f,-10,12,0,12,-10.62f,-3.91f,-10.29f,4.60f,-10.46f,0.35f,0,31,-9.46f,25.88f,-9.29f,30.14f,-9.26f,31,-9.96f,13.12f,-9.79f,17.37f,-9.62f,21.63f,0,50,-8.79f,42.91f,-8.62f,47.16f,-8.51f,50,-9.12f,34.40f,-8.96f,38.65f,-7.79f,68.44f,-7.77f,69,0,69,-8.46f,51.42f,-8.29f,55.67f,-7.95f,64.19f,-8.12f,59.93f,0,88,-7.12f,85.46f,-6.70f,87.94f,-6.69f,88,-7.62f,72.70f,-7.29f,81.21f,-7.45f,76.95f,-1.46f,96.75f,0,96.99f,-0.77f,96.99f,-6.28f,90.41f,-5.24f,92.83f,-4.07f,94.56f,8.33f,-97.23f,4.80f,-99.34f,1.37f,-99.44f,18.71f,-95.40f,19,-83,19,-95.29f,15.18f,-96.72f,11,-96.72f,19,-64,19,-45,19,-26,19,-7,19,12,19,31,19,50,19,69,19,88,16.12f,97,19,97,3.45f,97,7.68f,97,11.90f,97,25.76f,-92.76f,22.23f,-94.08f,35.46f,-85.19f,38,-83,38,-83.20f,28.99f,-90.24f,32.22f,-87.71f,38,-64,38,-45,38,-26,38,-7,38,12,38,31,38,50,38,69,38,88,36.04f,94.80f,38,94.76f,28.74f,94.91f,20.34f,97,24.56f,97,26.44f,95.78f,32.39f,94.85f,38.26f,-83,50.62f,-70.60f,49.21f,-71.95f,47.11f,-72.86f,44.22f,-75.70f,43,-78.98f,41.92f,-80.14f,38.69f,-82.66f,55.25f,-64,52.99f,-67.23f,44.99f,-74.57f,56.48f,-60.02f,57,-58.25f,57,-45,55.35f,-63.86f,57,-26.18f,56.95f,-26,56.92f,-25.89f,55.66f,-16.27f,55.66f,-7,55.66f,-7.59f,55.97f,-22.67f,55.66f,-11.93f,55.66f,-20.61f,55.66f,-3.25f,55.66f,9.76f,55.66f,12,55.66f,1.09f,55.66f,5.42f,55.66f,14.10f,55.66f,27.11f,55.66f,31,55.66f,18.44f,55.66f,22.78f,55.66f,31.45f,55.66f,48.81f,55.66f,50,55.66f,35.79f,55.66f,44.47f,55.66f,40.13f,55.66f,53.14f,55.66f,66.16f,55.66f,69,55.66f,57.48f,55.66f,61.82f,56.51f,76.26f,56.09f,73.38f,55.66f,70.50f,56.35f,83.81f,56.15f,88,56.27f,87.59f,56.43f,80.04f,47,94.62f,50.15f,93.77f,53.30f,92.92f,55.57f,90.12f,39.70f,94.74f,43.35f,94.68f,57.64f,-52.31f,57.61f,-56.18f,57.68f,-48.45f,57.72f,-45,57.76f,-40.72f,57.72f,-44.58f,57.83f,-32.99f,57.87f,-29.12f,57.79f,-36.85f};
        static readonly int[] FacetsWide={0,1,2,2,3,4,4,0,2,2,1,5,2,6,7,8,9,10,2,5,11,9,8,12,6,2,11,7,12,8,8,2,7,13,14,8,8,10,15,16,13,8,8,15,16,2,17,18,2,18,3,19,20,21,20,22,21,17,2,23,23,20,19,20,23,2,8,24,20,20,2,8,25,26,27,14,24,8,27,14,25,26,25,28,14,27,24,29,30,31,27,32,33,33,34,27,29,26,35,27,29,31,32,27,31,26,29,27,20,36,37,38,22,20,39,40,41,20,37,38,42,40,39,36,20,40,36,40,42,24,43,40,40,20,24,27,44,43,43,24,27,44,45,46,46,47,44,48,27,34,27,48,49,27,45,44,45,27,49,40,50,51,51,41,40,52,53,54,53,52,55,50,40,56,57,53,55,56,40,58,58,53,57,53,58,40,43,59,53,53,40,43,44,60,59,59,43,44,60,61,62,62,63,60,64,44,47,44,65,60,61,60,65,66,44,64,65,44,66,53,67,68,69,54,53,70,71,72,71,67,53,68,69,53,73,71,70,67,71,73,59,74,71,71,53,59,60,75,74,74,59,60,76,77,78,79,75,60,60,63,80,81,76,78,60,80,79,75,81,78,82,75,79,81,75,83,83,75,82,84,85,86,86,87,84,88,78,77,78,88,89,85,84,90,90,78,89,78,90,84,91,92,93,94,84,87,84,95,93,95,91,93,96,84,94,95,84,96,97,98,99,99,100,97,101,93,92,93,101,102,98,97,103,103,93,102,93,103,97,104,105,106,106,107,104,108,97,100,97,109,105,109,97,108,105,104,97,110,111,112,113,104,107,104,113,114,115,110,112,116,104,114,116,115,112,104,116,112,117,118,119,119,120,117,121,112,111,118,117,122,123,112,121,122,117,123,112,123,117,117,124,125,124,126,125,127,117,120,117,127,128,124,117,129,129,117,128,130,131,132,132,72,71,133,134,135,134,133,136,130,132,71,137,134,136,137,130,71,134,137,71,74,138,134,134,71,74,75,139,138,138,74,75,78,140,139,139,75,78,84,141,140,140,78,84,93,142,141,141,84,93,97,143,142,142,93,97,104,144,143,143,97,104,112,145,144,144,104,112,117,146,145,145,112,117,147,148,146,149,117,125,117,149,150,151,147,146,117,150,146,150,151,146,134,152,153,153,135,134,154,155,156,157,134,158,152,134,157,155,154,134,158,134,154,138,159,155,155,134,138,139,160,159,159,138,139,140,161,160,160,139,140,141,162,161,161,140,141,142,163,162,162,141,142,143,164,163,163,142,143,144,165,164,164,143,144,145,166,165,165,144,145,146,167,166,166,145,146,167,168,169,170,167,146,146,148,171,146,172,173,167,174,168,172,146,171,167,170,174,146,173,170,155,175,156,176,177,178,179,180,181,182,175,155,159,183,184,159,176,178,159,181,182,182,155,159,176,159,184,181,159,179,159,178,185,179,159,185,186,183,159,187,160,188,159,187,186,183,186,189,187,159,160,190,160,161,161,191,190,160,190,188,161,192,191,193,161,162,162,194,195,161,196,192,162,195,197,161,198,196,162,197,193,161,193,198,199,194,162,200,163,201,202,199,162,203,163,200,163,202,162,202,163,203,204,201,163,205,164,206,207,204,163,208,164,205,208,207,163,164,208,163,209,206,164,210,165,211,212,209,164,213,165,210,214,212,164,214,165,213,165,214,164,215,211,165,216,166,217,218,215,165,219,166,216,166,218,165,218,166,219,166,220,221,166,221,222,222,217,166,223,167,224,224,225,223,220,166,226,226,166,167,226,167,223,167,227,228,228,229,230,228,224,167,167,169,231,227,167,232,224,228,230,232,167,231,233,234,187,235,188,236,188,233,187,233,188,235,188,237,238,238,236,188,239,190,240,190,239,241,237,188,241,190,241,188};

    }
}
