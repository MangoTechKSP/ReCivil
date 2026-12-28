using UnityEngine;

namespace ReCivil
{
    // Ministro Pistarini, Buenos Aires. Survey data © OpenStreetMap
    // contributors, ODbL. Cross sections and references in docs/ezeiza.md.
    public sealed class TerminalSAEZ : Form
    {
        public const double Lat=-34.8144746,Lon=-58.5402782;
        public const double FboLat=-34.8005161,FboLon=-58.5245215;
        const float FboX=1438.4552f,FboZ=1552.1154f;
        static readonly Vector3 Axis=Pt(.697166f,.716911f).normalized;
        static readonly Vector3 Across=-Right(Axis);
        static readonly Vector3 East=Pt(.997896f,.06484f).normalized;
        static readonly Vector3 North=-Right(East);
        static readonly Vector3 Fx=Pt(.718126f,.695913f).normalized,Fz=-Right(Fx);
        static Vector3 P(float x,float z)=>Axis*x+Across*z;
        static Vector3 Q(float x,float z)=>East*x+North*z;
        static Vector3 F(float x,float z)=>Fx*x+Fz*z;
        const int Ledger=0x797e82,Silver=0xc0c7c9,Burnished=0x725541,Green=0x347475;
        const int Basalt=0x535453,Porcelain=0xe6e3dc,Ink=0x274579,Cloud=0xf7f5ee;
        const int Chalk=0xd1ccc5,Graphite=0x393d40,Charcoal=0x222b30;
        const int Pearl=0xf1f0e9,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x497b81,Ice=0x88a4a7,Pane=0x304651,Night=0x283b47;
        const int Limestone=0xe2dac8,Concrete=0xaaa79e,Paver=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalSAEZ(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var s=new TerminalSAEZ(target,origin,radians,detail);
            s.Apron();
            s.Arrivals();
            s.Departures();
            s.Stone();
            s.Control();
            s.Boarding();
        }
        public static void BuildFbo(Batch target,Vector3 origin,float radians,bool detail)
        {
            new TerminalSAEZ(target,origin,radians,detail).Private();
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

        // The ground survey is clipped to the vehicle routes through the
        // terminals. The boarding level above those openings stays continuous.
        void Apron()
        {
            foreach(Plan p in Base){
                Storey(p,-3.53f,5.21f,0xb3b4b0,43,false,true);
                Cap(p,5.21f,0xb7b9b9,43);
            }
            foreach(Plan p in PierWall){
                Cap(p,5.24f,Seam,41,true);
                Storey(p,5.17f,6.25f,0x737e7d,40);
                Storey(p,6.25f,12.49f,0x3f6266,18,true);
                Storey(p,12.49f,13.64f,0xe9eae6,40);
                Cap(p,13.64f,0xacb0b0,40);
                if(high){
                    StoreyBand(p,12.14f,12.51f,0x45605e);
                    StoreyBand(p,13.64f,13.91f,Silver);
                    for(int i=0;i<p.End[0];i+=2){
                        Vector3 a=At(p.Rim,i),b=At(p.Rim,(i+2)%p.End[0]);
                        float l=(b-a).magnitude;
                        if(l<9.2f)continue;
                        Vector3 d=(b-a).normalized,n=-Right(d);
                        Girder(a+n*.81f+Y(12.71f),b+n*.81f+Y(12.71f),1.94f,.34f,0xebebe8,41);
                        int bays=Mathf.Max(1,Mathf.RoundToInt(l/8.95f));
                        for(int j=0;j<bays;j++){
                            Vector3 centre=a+d*((j+.5f)*l/bays);
                            Beam(centre+Y(10.86f),centre+n*1.62f+Y(12.44f),.116f,Porcelain,41,5);
                            Girder(centre+n*.21f+Y(12.32f),centre+n*1.67f+Y(12.32f),.24f,.28f,Silver,41);
                        }
                    }
                }
            }
            // Mechanical plinths and raised skylight strips sit between
            // the structural bays. Each phase has its own roof height.
            Girder(P(-214.6f,-49.52f)+Y(14.26f),P(109.8f,-49.52f)+Y(14.26f),4.28f,.74f,Silver,40);
            // Broad wedge of the northern gate hall. Raised, translucent
            // ridges step towards the northeast corner of the apron.
            for(int i=0;i<3;i++){
                float x=151.5f+i*29;
                Vector3 c=P(x,-109.1f+13.9f*i),d=P(x+27.46f,-47.15f+11.82f*i);
                Girder(c+Y(14.47f),d+Y(14.47f),6.83f,.91f,0xbec3c1,40);
                if(!high)continue;
                Vector3 n=Right(d-c);
                foreach(int k in Both)Girder(c+n*2.03f*k+Y(14.74f),d+n*2.03f*k+Y(14.74f),1.98f,.34f,0x869b9f,16);
                for(int j=0;j<10;j++){
                    Vector3 p=Vector3.Lerp(c,d,j*.108f);
                    Girder(p-n*3.56f+Y(14.89f),p+n*3.56f+Y(14.89f),.33f,.71f,Aluminium,41);
                }
            }
            if(high){
                for(int i=0;i<35;i++){
                    float x=-213.39f+i*9.16f;
                    Girder(P(x,-49.52f)+Y(14.55f),P(x+7.21f,-49.52f)+Y(14.55f),3.51f,.35f,0x7f9497,16);
                }
                Equipment(P(-211,-62.5f),P(-121,-62.5f),13.65f,6,3.37f);
                Equipment(P(-78,-59),P(96,-59),13.65f,9,4.35f);
                Equipment(P(136,-107),P(154,-42),13.65f,5,3.79f);
            }
        }


        // Two phases of arrivals, with the existing pair of open-sided
        // road roofs kept separate from the central glazed volume.
        void Arrivals()
        {
            Plan hall=Shell[4];
            Storey(hall,5.21f,6.13f,0xc3c7c2,41);
            Storey(hall,6.13f,15.68f,0x446973,18,true);
            Storey(hall,15.68f,16.37f,0xd2d3ce,40);
            Cap(hall,5.22f,Seam,41,true);
            Cap(hall,16.37f,0xb3b3ad,40);
            if(high)StoreyBand(hall,10.81f,11.61f,Silver);
            int count=high?30:12;
            for(int i=0;i<count;i++){
                float a=90.88f+49.01f*i/count,b=90.88f+49.01f*(i+1)/count;
                float ha=20.52f-.0069f*(a-115.42f)*(a-115.42f),hb=20.52f-.0069f*(b-115.42f)*(b-115.42f);
                Vector3 p=Q(a,123.97f)+Y(ha),q=Q(b,123.97f)+Y(hb);
                float l=187.64f;
                Quad(p,p+North*l,q+North*l,q,0xd0d2d0,40);
                Quad(p,q,q+North*l,p+North*l,0x757d80,41);
                foreach(int sign in Both){
                    Vector3 c=sign<0?p:q+North*l,d=sign<0?q:p+North*l;
                    Quad(c,d,d-Y(d.y-15.98f),c-Y(c.y-15.98f),0x5a7176,18);
                    Girder(c+Y(.11f),d+Y(.11f),.81f,.61f,Pearl,41);
                }
                if(high&&i%3==1)Girder(p+Y(.12f),p+North*l+Y(.12f),.37f,.25f,0xabb1b4,41);
            }
            for(int i=0;i<2;i++){
                Plan p=Shell[5+i];
                float h=i==0?8.65f:8.11f;
                Layer(p,h-.43f,h,0xdddcd6,40);
                Cap(p,h-.43f,0xc5c8c4,41,true);
                if(high)StoreyBand(p,h-.46f,h+.12f,0xecece7);
                for(int j=0;j<15;j++){
                    float z=(i==0?130.74f:162.09f)+11.76f*j;
                    float l=i==0?63.29f:139.72f,r=i==0?91.58f:169.85f;
                    Vector3 a=Q(l,z),b=Q(r,z),p0=Q(i==0?80.84f:150.73f,z);
                    if(high){
                        Girder(a+Y(h-.41f),b+Y(h-.41f),.36f,.54f,Silver,41);
                        Girder(a+Y(h-.79f),p0+Y(h-2.13f),.29f,.32f,Pearl,41);
                        Girder(p0+Y(h-2.13f),b+Y(h-.79f),.29f,.32f,Pearl,41);
                        for(int k=1;k<12;k++){
                            float f=k/12f;
                            Vector3 c=Vector3.Lerp(a,b,f),v=f<(i==0?.62f:.36f)?a:b;
                            float w=(c-v).magnitude/(p0-v).magnitude;
                            Beam(c+Y(h-.61f),c+Y(h-.93f-1.28f*w)-East*.73f,.072f,Pearl,41,4);
                        }
                    }
                    if(!high&&j%2==1)continue;
                    foreach(Vector3 p1 in new[]{a+East*2.11f,p0,b-East*1.25f}){
                        if(!Free(p1))continue;
                        Beam(p1-Y(1.93f),p1+Y(h-.52f),.271f,Pearl,41,high?7:4);
                        if(high)foreach(int side in Both)Beam(p1+Y(4.71f),p1+North*side*2.69f+Y(h-.41f),.139f,Silver,41,5);
                    }
                }
            }
            // The C check-in hall has a long raised light, a screened
            // entrance and planted infill below its deep horizontal brow.
            Plan south=Shell[7];
            Storey(south,5.21f,12.95f,0x3b585d,18,true);
            Layer(south,12.95f,14.71f,0xc9cac7,40);
            Cap(south,5.24f,Shadow,41,true);
            Girder(P(-189.79f,-11.12f)+Y(15.77f),P(-119.83f,-11.12f)+Y(15.77f),6.74f,1.27f,0x6f8c91,18);
            Girder(P(-186.99f,-13.36f)+Y(16.09f),P(-120.03f,-13.36f)+Y(16.09f),2.91f,.44f,Zinc,41);
            Girder(P(-173.75f,20.62f)+Y(14.87f),P(-119.36f,20.62f)+Y(14.87f),5.76f,1.03f,Porcelain,41);
            foreach(int k in Both){
                float x=-146.32f+21.31f*k;
                Girder(P(x-3.13f,20.43f)+Y(12.86f),P(x+3.13f,20.43f)+Y(12.86f),1.41f,7.48f,0x517054,35);
            }
            if(high){
                for(int j=0;j<6;j++){
                    float h=9.51f+.71f*j;
                    Girder(P(-173.21f,21.64f)+Y(h),P(-118.64f,20.76f)+Y(h),1.13f,.24f,0xbec7c7,41);
                }
                for(int j=0;j<7;j++){
                    float x=-172.81f+8.94f*j;
                    Girder(P(x,19.87f)+Y(14.19f),P(x,22.49f)+Y(14.19f),.37f,8.98f,0xbdc3c3,41);
                }
                Equipment(P(-185.71f,-28.52f),P(-123.83f,-28.52f),14.71f,5,4.17f);
            }
            Shelter(Extra[2],6.43f,0xe0ded7);
            Storey(Shell[8],5.21f,12.03f,0x45656a,18,true);
            Layer(Shell[8],12.03f,14.12f,0xbbbfbf,40);
            Cap(Shell[8],5.19f,Seam,41,true);
            if(high){
                StoreyBand(Shell[8],11.83f,12.64f,Porcelain);
                Equipment(P(131,-14.72f),P(159.82f,-8.32f),14.12f,3,3.94f);
            }
        }
        void Shelter(Plan p,float h,int tint)
        {
            Layer(p,h-.67f,h,tint,40);
            Cap(p,h-.67f,Silver,41,true);
            if(!high)return;
            for(int i=0;i<p.End[0];i+=2){
                Vector3 a=At(p.Rim,i),b=At(p.Rim,(i+2)%p.End[0]),u=(b-a).normalized;
                float l=(b-a).magnitude;
                if(l<.9f)continue;
                Girder(a+Y(h+.12f),b+Y(h+.12f),.34f,.93f,Porcelain,41);
                int n=Mathf.Max(1,Mathf.RoundToInt(l/9.57f));
                if(l<4.69f)continue;
                for(int j=0;j<n;j++){
                    Vector3 c=a+u*((j+.5f)*l/n)+Right(u)*.85f;
                    if(!Free(c))continue;
                    Beam(c-Y(1.88f),c+Y(h-.44f),.193f,Silver,41,6);
                    foreach(int k in Both)Beam(c+Y(h-2.23f),c+u*k*1.99f+Y(h-.53f),.113f,Pearl,41,5);
                }
            }
        }

        // Section through Hall B. The transverse roof rises behind the
        // projecting curb edge. Its front depth changes along the building.
        static float Lip(float x)
        {
            float a=Mathf.Abs((x-1.5f)/120.3f);
            return 51.67f-16.59f*Mathf.Pow(a,2.49f)-.0076f*x;
        }
        static float Crown(float z)
        {
            float a=z-6.8f;
            return 24.5f-.00464f*a*a;
        }
        static float Truss(float z)
        {
            float a=(z-6.8f)/46f;
            return 3.21f-2.59f*a*a;
        }
        static Vector3 Roof(float x,float z,float lift=0)
        {
            return P(x,z)+Y(Crown(z)+lift);
        }
        static Vector3 Eave(float x,float lift=0)=>Roof(x,Lip(x),lift);
        static Vector3 Normal(float z)=> (Y(1)+Across*(.00928f*(z-6.8f))).normalized;
        void Departures()
        {
            // The glazing is set back from the triangulated curb bracing.
            // Behind it the smaller vault occupies a separate elevated floor.
            int nx=high?76:24,nz=high?29:11;
            const float rear=-28.19f;
            const int skin=0xe2e5e5;
            for(int i=0;i<nx;i++){
                float a=-118.8f+240.36f*i/nx,b=-118.8f+240.36f*(i+1)/nx;
                float u=Lip(a),v=Lip(b);
                for(int j=0;j<nz;j++){
                    float l=Mathf.Lerp(rear,u,j/(float)nz),r=Mathf.Lerp(rear,u,(j+1f)/nz);
                    float s=Mathf.Lerp(rear,v,j/(float)nz),t=Mathf.Lerp(rear,v,(j+1f)/nz);
                    Vector3 p=Roof(a,l),q=Roof(a,r),x=Roof(b,s),y=Roof(b,t);
                    int k=m.V.Count;
                    Quad(p,q,y,x,skin,40);
                    m.Normals[k]=Rotate(Normal(l),yaw);m.Normals[k+1]=Rotate(Normal(r),yaw);
                    m.Normals[k+2]=Rotate(Normal(t),yaw);m.Normals[k+3]=Rotate(Normal(s),yaw);
                    // The solid overhang tapers away from the glazed face.
                    Quad(p-Y(Truss(l)),x-Y(Truss(s)),y-Y(Truss(t)),q-Y(Truss(r)),0xc6c9c8,41);
                    if(i==0||i==nx-1){
                        Vector3 c=i==0?q:x,d=i==0?p:y;
                        float f=i==0?r:s,g=i==0?l:t;
                        Quad(c,d,d-Y(Truss(g)),c-Y(Truss(f)),Porcelain,41);
                        Girder(c+Y(.113f),d+Y(.113f),.34f,.47f,0x494d54,41);
                    }
                }
                Vector3 start=Eave(a),end=Eave(b);
                Quad(end,start,start-Y(Truss(u)),end-Y(Truss(v)),Silver,41);
                Quad(Roof(a,rear),Roof(b,rear),Roof(b,rear,-Truss(rear)),Roof(a,rear,-Truss(rear)),Ledger,41);
                Girder(start+Y(.16f),end+Y(.16f),.46f,.53f,0x434b55,41);
                if(high){
                    Beam(start+Across*.26f-Y(.31f),end+Across*.26f-Y(.31f),.066f,0x405e9b,42,5);
                    Girder(Roof(a,24,.21f),Roof(b,24,.21f),.65f,.31f,Silver,41);
                    Girder(Roof(a,-21,.21f),Roof(b,-21,.21f),.65f,.31f,Silver,41);
                    if(u>43&&v>43)Girder(Roof(a,42,.23f),Roof(b,42,.23f),.62f,.31f,Silver,41);
                }
            }
            // Expansion joints split the trusses into 70, 70 and 80 m runs.
            // Frames start one bay in from the edge of the sheet roof.
            for(int i=0;i<=22;i++){
                float x=-108.6f+10*i;
                bool joint=i==7||i==14;
                if(joint||i==0||i==22)for(int j=0;j<17;j++){
                    float z=Mathf.Lerp(rear+1,Lip(x)-.9f,j/17f),w=Mathf.Lerp(rear+1,Lip(x)-.9f,(j+1f)/17);
                    Girder(Roof(x,z,.19f),Roof(x,w,.19f),joint?.59f:.24f,.25f,joint?Aluminium:Silver,41);
                }
                if(!high)continue;
                for(int k=0;k<(joint?2:1);k++){
                    float dx=x+k*.76f;
                    Vector3 p=P(dx,29.94f);
                    Beam(p+Y(4.07f),p+Y(Crown(29.94f)-2.38f),.305f,Pearl,41,8);
                    for(int j=0;j<12;j++){
                        float z=-26.56f+j*56.5f/12f,w=z+56.5f/12;
                        Vector3 c=Roof(dx,z,-Truss(z)-.09f),d=Roof(dx,w,-Truss(w)-.09f);
                        Beam(c,d,.134f,Chalk,41,5);
                    }
                }
            }
            Girder(P(-118.65f,29.55f)+Y(4.45f),P(121.28f,29.55f)+Y(4.45f),7.29f,.93f,Ledger,41);
            Girder(P(-118.65f,-28.94f)+Y(18.83f),P(121.28f,-28.94f)+Y(18.83f),1.53f,5.94f,Pane,18);
            Girder(P(-118.65f,-31.58f)+Y(14.21f),P(121.28f,-31.58f)+Y(14.21f),7.84f,8.89f,0xb9c0bf,40);
            Front();
            Zeppelin();
        }
        void Front()
        {
            // The near-level clear bays give actual depth behind the
            // exterior tubes. The distant facade carries a single dark band.
            int count=high?117:39;
            const float z=30.37f;
            // The public entrance has continuous ground glazing and a
            // projecting metal sill, unlike the service bays on the apron.
            Girder(P(-117.76f,31.32f)+Y(4.18f),P(120.51f,31.32f)+Y(4.18f),.56f,4.26f,0x355462,18);
            if(high){
                for(int j=0;j<=98;j++){
                    float dx=-116.9f+2.41f*j;
                    Vector3 v=P(dx,31.67f);
                    Girder(v-Axis*.061f+Y(4.03f),v+Axis*.061f+Y(4.03f),.23f,4.09f,Aluminium,41);
                    Vector3 bollard=P(dx,34.57f);
                    if(!Free(bollard,3.21f))continue;
                    Drum(6,.189f,.093f,-.34f,1.02f,0xc6c7bf,41,bollard.x,bollard.z);
                }
            }
            for(int i=0;i<=count;i++){
                float x=-115.93f+235.37f*i/count;
                Vector3 c=P(x,31.41f)+Y(4.48f),d=Eave(x,-Truss(Lip(x))+.09f)-Across*.69f;
                Beam(c,d,high?.178f:.259f,Cloud,41,high?8:5);
                if(high){
                    Beam(P(x,z)+Y(4.29f),P(x,z)+Y(19.94f),.115f,Zinc,41,5);
                    Beam(c-Y(.07f),c+(d-c).normalized*.65f,.253f,Aluminium,41,7);
                }
                if(i==count)continue;
                float xx=x+235.37f/count;
                Vector3 p=P(x,z),q=P(xx,z);
                Quad(p+Y(4.41f),q+Y(4.41f),q+Y(high?6.27f:19.53f),p+Y(high?6.27f:19.53f),0x40565c,18);
                if(high){
                    Quad(p+Y(16.62f),q+Y(16.62f),q+Y(19.68f),p+Y(19.68f),0x345565,18);
                    // Deep, narrow side returns leave a clear view of the
                    // enclosed walkway and its diagonal grid from the curb.
                    Quad(p+Y(6.23f),p+Axis*.34f+Y(6.23f),p+Axis*.34f+Y(16.65f),p+Y(16.65f),0x415e66,18);
                    if(i%4==1)Beam(p+Y(5.1f),p+Y(19.03f),.075f,Silver,41,5);
                }
            }
            if(high){
                for(int i=0;i<4;i++){
                    float y=6.12f+i*3.51f;
                    Girder(P(-116.35f,30.34f)+Y(y),P(120.03f,30.34f)+Y(y),.26f,.127f,Zinc,41);
                }
                for(int i=0;i<7;i++){
                    Vector3 p=P(-99.8f+i*33.48f,32.05f);
                    Girder(p-Axis*4.18f+Y(3.88f),p+Axis*4.18f+Y(3.88f),.61f,3.81f,0x374c53,18);
                    Girder(p-Axis*4.63f+Y(4.47f),p+Axis*4.63f+Y(4.47f),1.82f,.69f,0x625c5a,41);
                    Girder(p-Axis*4.32f+Across*1.23f+Y(4.67f),p+Axis*4.32f+Across*1.23f+Y(4.67f),.49f,1.01f,0x202427,41);
                    Girder(p+Axis*3.32f+Across*1.51f+Y(4.59f),p+Axis*4.11f+Across*1.51f+Y(4.59f),.106f,.87f,0xde8629,42);
                    foreach(int sign in Both){
                        Vector3 a=p+Axis*4.21f*sign;
                        Drum(8,.48f,.51f,-1.51f,4.29f,Chalk,43,a.x,a.z);
                    }
                    for(int j=-2;j<=2;j++){
                        Vector3 q=p+Axis*j*1.59f+Across*.34f;
                        Beam(q,q+Y(3.77f),.072f,Silver,41,5);
                    }
                }
            }
            foreach(int sign in Both){
                float x=sign>0?119.62f:-116.13f;
                for(int j=0;j<29;j++){
                    float a=-27.18f+j*1.989f,b=a+1.989f;
                    Vector3 p=P(x,a),q=P(x,b),c=Roof(x,a,-Truss(a)+.08f),d=Roof(x,b,-Truss(b)+.08f);
                    if(sign>0)Quad(q+Y(4.1f),p+Y(4.1f),c,d,0x335764,18);
                    else Quad(p+Y(4.1f),q+Y(4.1f),d,c,0x335764,18);
                    if(high||j%3==0)Beam(p+Axis*.21f*sign+Y(4.24f),c+Axis*.21f*sign,.181f,Pearl,41,high?7:4);
                }
            }
        }
        // The internal glass vessel is centred on the +6 m transfer floor.
        static Vector3 Pod(float f,float a)
        {
            float k=Mathf.Sqrt(Mathf.Max(.07f,1-.86f*f*f*f*f));
            float t=Mathf.Sin(a);
            return P(1.35f+95*f,-1.51f+20.84f*k*Mathf.Cos(a))+Y(8.04f+(t<0?3.81f:7.91f)*t*k);
        }
        void Zeppelin()
        {
            if(!high)return;
            Girder(P(-96.52f,-1.51f)+Y(6),P(99.12f,-1.51f)+Y(6),30.72f,1.41f,Zinc,43);
            for(int i=0;i<19;i++)foreach(int k in Both){
                Vector3 p=P(-89.1f+i*10,10.05f*k-1.52f);
                Girder(p-Axis*.5f+Y(4.74f),p+Axis*.5f+Y(4.74f),1,6.36f,Chalk,43);
            }
            const int nx=50,nz=20;
            for(int i=0;i<nx;i++){
                float a=2f*i/nx-1,b=2f*(i+1)/nx-1;
                for(int j=0;j<nz;j++){
                    float t=Mathf.PI*2*j/nz,u=Mathf.PI*2*(j+1)/nz;
                    Vector3 p=Pod(a,t),q=Pod(b,t),x=Pod(b,u),y=Pod(a,u);
                    Quad(p,q,x,y,j<7||j>16?0x51686d:0x779395,18);
                    Beam(p,q,.083f,Pearl,41,5);
                    Beam(p,y,.086f,Silver,41,5);
                    if((i+j)%2==0)Beam(p,x,.104f,Pearl,41,5);else Beam(q,y,.104f,Pearl,41,5);
                    if(i==0)Triangle(P(-93.65f,-1.51f)+Y(8.04f),p,y,Pane,18);
                    if(i==nx-1)Triangle(P(96.35f,-1.51f)+Y(8.04f),x,q,Pane,18);
                }
            }
        }

        // Travertine bands and deep paired piers on the original buildings.
        // The perimeter walkways are open and do not occupy the roads below.
        void Wing(Plan p,int floors)
        {
            float h=4.87f;
            for(int i=0;i<floors;i++){
                float t=h+4.02f;
                Storey(p,h,h+1.38f,0xc8bca4,34);
                Storey(p,h+1.38f,t,0x435451,18);
                if(high)StoreyBand(p,h+1.04f,h+1.46f,0xe2dbc7);
                h=t;
            }
            Layer(p,h,h+.58f,0xafa68e,34);
            Cap(p,4.93f,0x968f7c,43,true);
            StoreyBand(p,h-.11f,h+.86f,0xe0d4bd);
            if(!high)return;
            for(int i=0;i<p.End[0];i+=2){
                Vector3 a=At(p.Rim,i),b=At(p.Rim,(i+2)%p.End[0]);
                Vector3 u=(b-a).normalized,d=-Right(u);
                float l=(b-a).magnitude;
                if(l<.7f)continue;
                int n=Mathf.Max(1,Mathf.RoundToInt(l/4.39f));
                for(int j=0;j<n;j++){
                    Vector3 c=a+u*(j*l/n);
                    float r=j==0?.53f:.37f;
                    Girder(c-u*r+Y(h+.25f),c+u*r+Y(h+.25f),1.13f,h-4.36f,0xd7c9ac,34);
                    if(l/n<2.86f)continue;
                    Vector3 mid=c+u*(.5f*l/n)+d*.16f;
                    Girder(mid-u*.098f+Y(h-.08f),mid+u*.098f+Y(h-.08f),.25f,h-5.65f,0xa69e90,41);
                }
            }
        }
        void Stone()
        {
            foreach(Plan p in Old){
                Storey(p,-3.48f,.79f,0xa39d90,43);
                Storey(p,.79f,4.89f,0x45595b,18,true);
                StoreyBand(p,4.19f,4.92f,0xcac6b9);
            }
            Wing(Extra[3],4);
            Wing(Extra[6],3);
            Wing(Extra[16],3);
            Layer(Extra[7],17.48f,20.64f,0xb2aea5,35);
            Layer(Extra[9],17.48f,19.92f,0xc5bba9,35);
            Layer(Extra[10],17.48f,19.92f,0xc5bba9,35);
            Shelter(Extra[8],5.68f,Limestone);
            Shelter(Extra[11],6.04f,0xcbd1ce);
            Shelter(Extra[12],6.04f,0xcbd1ce);
            if(high){
                Girder(P(-42.71f,141.82f)+Y(21.79f),P(45.87f,141.82f)+Y(21.79f),7.54f,.35f,0x647764,35);
                Equipment(P(-41.45f,126.19f),P(-16.38f,126.19f),21.54f,2,3.51f);
                Equipment(P(16.89f,126.23f),P(40.25f,126.23f),21.54f,2,3.51f);
            }
            // E2, across the drop-off lane. The mapped garage is separate
            // from the future second parking block north of the old offices.
            Plan lot=Extra[1];
            Layer(lot,4.87f,5.32f,0x999c99,43);
            Cap(lot,4.84f,0x7e8282,43,true);
            StoreyBand(lot,5.21f,5.91f,Chalk);
            for(int i=0;i<3;i++){
                float z=69.81f+i*14.3f;
                Girder(P(-66.72f,z)+Y(5.44f),P(84.25f,z)+Y(5.44f),.57f,.23f,0xd9d6c6,43);
                if(!high)continue;
                for(int j=0;j<54;j++)foreach(int k in Both){
                    float x=-65.3f+j*2.77f;
                    Girder(P(x,z+.48f*k)+Y(5.38f),P(x,z+5.13f*k)+Y(5.38f),.114f,.08f,0xdbd6c4,42);
                }
            }
            // Roadside technical annex and the canopy over the entrance
            // toll lanes. Keep the lane centres clear under a through truss.
            Layer(Extra[15],-3.1f,4.51f,0xb6bab7,40);
            Plan roof=Extra[14];
            Layer(roof,7.11f,8.16f,0xc3c4bc,40);
            Cap(roof,7.09f,0xa8adad,41,true);
            Vector3 centre=Pt(-279.85f,525.11f),u=Pt(.966f,.2585f),n=-Right(u);
            foreach(int k in Both){
                Vector3 a=centre+n*k*2.81f;
                Girder(a-u*43.94f+Y(7.22f),a+u*43.94f+Y(7.22f),.65f,.95f,0xe2e5df,41);
                if(high)for(int j=0;j<29;j++){
                    Vector3 c=a-u*(43.21f-3*j);
                    Beam(c+Y(6.24f),c+u*1.51f+Y(7.31f),.114f,Silver,41,5);
                    Beam(c+u*1.51f+Y(7.31f),c+u*3+Y(6.24f),.114f,Silver,41,5);
                }
            }
            foreach(float x in new[]{-39f,-31,-17,-7,3,12,24,36,43}){
                Vector3 a=centre+u*x;
                Beam(a-Y(1.83f),a+Y(7.39f),.36f,Ledger,41,high?8:5);
                if(!high)continue;
                foreach(int k in Both)Beam(a+Y(4.61f),a+n*k*2.81f+Y(6.51f),.27f,Zinc,41,6);
                Drum(8,.71f,.52f,-.45f,1.14f,Chalk,43,a.x,a.z);
            }
        }

        void Control()
        {
            // The administration building carries the smaller glazed cab.
            Plan room=Extra[5];
            Layer(Extra[4],21.13f,24.42f,0xcdc5b5,35);
            Layer(room,24.27f,26.42f,0xc0b99f,43);
            StoreyBand(room,26.36f,26.91f,Limestone);
            Layer(room,26.65f,30.71f,0x437773,18);
            StoreyBand(room,30.62f,31.34f,Pearl);
            Cap(room,31.28f,0xc6ccc4,41);
            Vector3 old=P(-2.31f,127.33f);
            Drum(high?14:8,1.86f,1.66f,31.15f,32.61f,Silver,41,old.x,old.z);
            Beam(old+Y(32.42f),old+Y(42.14f),.189f,Ledger,41,6);
            if(high){
                for(int i=0;i<room.Rim.Length;i+=2){
                    Vector3 a=At(room.Rim,i),b=At(room.Rim,(i+2)%room.Rim.Length);
                    Beam(a+Y(26.64f),a+Y(30.77f),.128f,Porcelain,41,5);
                    if((a-b).sqrMagnitude<2.1f)continue;
                    Vector3 c=(a+b)*.5f;
                    Beam(c+Y(26.64f),c+Y(30.77f),.091f,Silver,41,5);
                    Beam(c+Y(31.11f),c+Y(32.89f+i%4),.071f,Seam,41,6);
                }
                for(int i=0;i<3;i++){
                    Vector3 p=old+Y(34.32f+i*2.36f);
                    Beam(p-Axis*1.03f,p+Axis*1.03f,.066f,Silver,41,5);
                }
            }

            // New tower. Technical rooms wrap an elliptical open void.
            // The concrete levels above remain visibly unfinished.
            Plan office=Extra[13];
            Storey(office,4.81f,5.53f,Pearl,35);
            Storey(office,5.53f,8.61f,0x344e53,18);
            Storey(office,8.61f,9.66f,Pearl,35);
            Cap(office,9.66f,0xc9caca,40);
            if(high){
                StoreyBand(office,9.46f,10.01f,Pearl);
                StoreyBand(office,4.65f,5.19f,0xe2e4e3);
            }
            Vector3 tower=Pt(-379.7824f,513.7987f);
            int n=high?48:16;
            Drum(n,5.91f,4.16f,-3.6f,48.3f,0xb5b4ac,43,tower.x,tower.z);
            Drum(n,4.16f,5.47f,48.3f,63.79f,0xb8b8af,43,tower.x,tower.z);
            Drum(n,5.47f,4.71f,63.79f,69.39f,0xcac8c2,43,tower.x,tower.z);
            Drum(n,8.84f,9.49f,52.89f,54.86f,0x94382c,42,tower.x,tower.z);
            float[] levels={47.4f,52.83f,58.39f,63.88f,69.81f};
            float[] radii={8.38f,9.86f,11.38f,12.79f,14.21f};
            for(int j=0;j<levels.Length;j++){
                float r=radii[j],y=levels[j];
                Drum(n,r-.72f,r,y-1.24f,y-.33f,0x85817b,43,tower.x,tower.z);
                Drum(n,r,r,y-.33f,y+.09f,j==4?Zinc:0xbebbb0,j==4?41:43,tower.x,tower.z);
                if(high)Drum(n,r+.11f,r+.11f,y+.09f,y+.27f,j==4?Aluminium:0x817871,41,tower.x,tower.z);
                int count=high?24:10;
                for(int i=0;i<count;i++){
                    float az=i*Mathf.PI*2/count;
                    Vector3 u=Pt(Mathf.Cos(az),Mathf.Sin(az)),p=tower+u*(r-1.58f)+Y(y-.67f);
                    Vector3 q=tower+u*(j==0?4.13f:radii[j-1]-1.59f)+Y(j==0?42.92f:levels[j-1]+.18f);
                    Beam(q,p,high?.203f:.36f,Ledger,41,high?6:4);
                    if(!high)continue;
                    Beam(tower+u*4.27f+Y(y-1.65f),p,.149f,Seam,41,5);
                    if(i%4==0&&j>0)Beam(q,p+Right(u)*1.93f,.119f,0xa8a398,41,4);
                    if(j==4){
                        Vector3 a=tower+u*(r*.59f)+Y(69.91f);
                        Beam(a,tower+Y(71.66f),.125f,Ledger,41,5);
                        if(i%6==0)Beam(a,a+Y(2.89f),.102f,Silver,41,5);
                    }
                }
            }
            Drum(n,10.52f,2.11f,69.98f,71.41f,0x83888b,40,tower.x,tower.z);
            Beam(tower+Y(71.11f),tower+Y(79.98f),.26f,Zinc,41,7);
            if(high){
                Drum(7,.286f,.236f,79.75f,80.19f,Ruby,42,tower.x,tower.z);
                for(int i=0;i<8;i++){
                    float az=i*Mathf.PI*.25f;
                    Vector3 u=Pt(Mathf.Cos(az),Mathf.Sin(az)),p=tower+u*2.88f+Y(71.18f);
                    Vector3 top=tower+Y(79.88f);
                    Beam(p,top,.117f,Porcelain,41,5);
                    for(int j=1;j<=4;j++){
                        Vector3 q=Vector3.Lerp(p,top,j*.19f);
                        Beam(q,q+Right(u)*(2.33f*(1-j*.19f))-u*(.83f*(1-j*.19f)),.067f,Silver,41,4);
                    }
                }
            }
        }

        // Detached general aviation pavilion and its rectangular service wing.
        void Private()
        {
            int n=0;
            foreach(Plan p in Remote){
                float roof=n==0?5.14f:4.32f;
                Storey(p,-3.1f,.59f,Ledger,43);
                Storey(p,.59f,roof-.75f,n==0?0x456372:0xc4c2b4,n==0?18:40);
                Storey(p,roof-.75f,roof,0xd1d1ce,40);
                Cap(p,roof,0xadb3b2,40);
                if(high){
                    for(int i=0;i<p.Rim.Length;i+=2){
                        int j=(i+2)%p.Rim.Length;
                        Vector3 a=Pt(p.Rim[i],p.Rim[i+1]),b=Pt(p.Rim[j],p.Rim[j+1]);
                        Vector3 d=(b-a).normalized;
                        float length=(b-a).magnitude;
                        if(length<.3f)continue;
                        Girder(a-d*.27f+Y(roof+.25f),b+d*.27f+Y(roof+.25f),.67f,.31f,Porcelain,41);
                        if(n!=0)continue;
                        int bays=Mathf.Max(1,Mathf.RoundToInt(length/2.6f));
                        for(int k=0;k<bays;k++){
                            Vector3 t=a+d*(length*k/bays);
                            Girder(t-d*.09f+Y(roof-.44f),t+d*.09f+Y(roof-.44f),.41f,roof-.83f,Silver,41);
                        }
                        Girder(a+Y(3.56f),b+Y(3.56f),.42f,.165f,Zinc,41);
                    }
                }
                n++;
            }
            Girder(F(21.64f,-7.68f)+Y(4.32f),F(21.64f,.71f)+Y(4.32f),5.41f,.52f,Porcelain,41);
            Girder(F(20.27f,-5.68f)+Y(3.37f),F(20.27f,-1.29f)+Y(3.37f),.46f,3.22f,0x2a4147,18);
            if(!high)return;
            foreach(int sign in Both){
                Vector3 p=F(23.61f,-3.49f+sign*3.62f);
                Beam(p-Y(1.77f),p+Y(4.11f),.143f,Silver,41,8);
                Beam(p+Y(2.81f),p-Fx*1.12f+Y(3.97f),.092f,Porcelain,41,6);
            }
            Girder(F(-5.74f,3.35f)+Y(5.59f),F(8.97f,3.35f)+Y(5.59f),2.62f,.66f,Ledger,40);
            for(int k=0;k<5;k++){
                Vector3 v=F(-4.17f+2.76f*k,3.35f);
                Drum(12,.98f,.83f,5.56f,5.85f,Silver,41,v.x,v.z);
                Drum(12,.64f,.64f,5.84f,5.91f,0x38444b,41,v.x,v.z);
            }
        }

        // Fixed galleries include the shared stems of branching gate groups.
        // Each movable arm has a declining roof, nested sleeves and a swivel head.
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
        void Boarding()
        {
            foreach(var path in Fixed){
                Vector3 p=At(path,path.Length-2);
                bool original=Vector3.Dot(p,Axis)>114, south=Vector3.Dot(p,Axis)<-113;
                for(int i=2;i<path.Length;i+=2){
                    Vector3 a=At(path,i-2),b=At(path,i),u=(b-a).normalized;
                    if(!high){DistantSpan(a-u+Y(9.91f),b+u+Y(9.91f),4.56f,4.25f,false);continue;}
                    Girder(a+Y(10.23f)-u*.2f,b+Y(10.23f)+u*.2f,4.8f,4.57f,original?0x403f3e:south?0x65777e:Pane,18);
                    if(south){
                        // Solid, ribbed vestibules at the south pier leave
                        // an eye-level strip of glass inside the sleeves.
                        Girder(a+Y(7.66f)-u*.23f,b+Y(7.66f)+u*.23f,4.91f,1.48f,Silver,40);
                        Girder(a+Y(10.22f)-u*.23f,b+Y(10.22f)+u*.23f,4.91f,1.13f,Porcelain,40);
                    }
                    if(original){
                        Girder(a+Y(9.83f),b+Y(9.83f),4.93f,.59f,0xb1aa9d,40);
                        Girder(a+Y(7.21f),b+Y(7.21f),4.93f,.67f,0xaca699,40);
                    }
                    Girder(a+Y(10.62f)-u*.25f,b+Y(10.62f)+u*.25f,5.24f,.61f,Pearl,41);
                    Girder(a+Y(6.41f)-u*.25f,b+Y(6.41f)+u*.25f,5.11f,.86f,Aluminium,41);
                    int n=Mathf.CeilToInt((b-a).magnitude/3.88f);
                    for(int j=0;j<n;j++){
                        Vector3 v=Vector3.Lerp(a,b,(j+.5f)/n);
                        foreach(int k in Both){
                            Vector3 x=v+Right(u)*2.41f*k;
                            Beam(x+Y(6.34f),x+Y(10.18f),.092f,Zinc,41,4);
                        }
                        if(n>7&&j%6==3){
                            bool available=true;
                            foreach(var drive in Service)
                                if(NearPath(drive,v.x,v.z,5.02f)){available=false;break;}
                            if(!available)continue;
                            foreach(int k in Both){
                                Vector3 corner=v+Right(u)*1.81f*k;
                                Beam(corner-Y(2.61f),corner+Y(6),.46f,Concrete,43,6);
                                Beam(corner+Y(3.61f),v+Y(5.77f),.21f,Chalk,43,5);
                            }
                        }
                    }
                }
                if(!high)continue;
                // The service lane passes immediately below part of the
                // airside gallery. Keep that part cantilevered.
                bool clearance=true;
                foreach(var drive in Service)
                    if(NearPath(drive,p.x,p.z,3.76f)){clearance=false;break;}
                if(clearance)Drum(8,1.05f,1.05f,-2.1f,5.93f,Concrete,43,p.x,p.z);
                // Twin uprights over the rotunda carry the floodlight
                // group above the apron. No additional ground footprint.
                if(!original&&(p-At(path,0)).magnitude>23){
                    Vector3 aim=(p-At(path,path.Length-4)).normalized;
                    foreach(int side in Both){
                        Vector3 u=p+Right(aim)*1.15f*side;
                        Beam(u+Y(10.66f),u+Y(18.72f),.172f,0xd2d9d8,41,6);
                        for(int k=-1;k<=1;k++){
                            Vector3 v=u+Right(aim)*k*.54f;
                            Girder(v-aim*.54f+Y(18.62f),v+aim*.24f+Y(18.21f),.47f,.42f,Pearl,41);
                            Girder(v+aim*.22f+Y(18.21f),v+aim*.27f+Y(18.19f),.41f,.37f,0x9eacb3,16);
                        }
                    }
                    Girder(p-Right(aim)*2.03f+Y(18.34f),p+Right(aim)*2.03f+Y(18.34f),.29f,.29f,Porcelain,41);
                }
                Drum(12,2.71f,2.71f,5.71f,10.25f,Seam,40,p.x,p.z);
                Drum(12,2.82f,2.78f,10.25f,10.77f,Pearl,41,p.x,p.z);
            }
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

        // Masks retain the terminal roofs and both open-sided driveway
        // canopies. No area between the detached pavilion and T1 is claimed.
        public static bool Covers(float east,float north)
        {
            if(east>1320&&east<1550&&north>1440&&north<1650){
                foreach(Plan p in Remote)if(p.Has(east-FboX,north-FboZ))return true;
                return false;
            }
            if(east<-460||east>440||north<-360||north>630)return false;
            float dx=east+379.7824f,dz=north-513.7987f;
            if(dx*dx+dz*dz<14.36f*14.36f)return true;
            foreach(Plan p in Shell)if(p.Has(east,north))return true;
            foreach(Plan p in Extra)if(p.Has(east,north))return true;
            foreach(float[] p in Fixed)if(NearPath(p,east,north,2.92f))return true;
            foreach(float[] p in Arms)if(NearPath(p,east,north,2.31f))return true;
            return false;
        }
        static bool Free(Vector3 p,float r=4.07f)
        {
            foreach(float[] path in Service)
                if(NearPath(path,p.x,p.z,r))return false;
            return true;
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
        static readonly float[][] Fixed={
            new float[]{195.85f,-6.44f,194.93f,-7.77f,194.23f,-25.77f},
            new float[]{204.88f,7.59f,206.31f,6.67f,220.71f,-8.03f},
            new float[]{219.27f,33.25f,220.77f,32.88f,241.07f,27.98f},
            new float[]{238.99f,113.05f,240.60f,112.65f,262.70f,107.55f},
            new float[]{242.03f,137.84f,243.58f,137.95f,266.18f,139.35f},
            new float[]{237.98f,168.30f,237.84f,169.97f,235.54f,191.27f},
            new float[]{205.30f,165.52f,205.17f,167.04f,203.17f,188.04f},
            new float[]{25.40f,-75.68f,26.60f,-76.86f,48.50f,-98.76f},
            new float[]{81.17f,-18.80f,82.29f,-19.89f,104.09f,-41.69f},
            new float[]{-215.82f,-157.05f,-217.42f,-156.67f,-231.92f,-153.57f,-235.02f,-152.87f,-313.62f,-135.87f,-317.22f,-135.07f,-320.52f,-134.37f,-331.12f,-183.37f},
            new float[]{-231.92f,-153.54f,-242.92f,-204.54f,-246.02f,-203.84f,-235.02f,-152.84f},
            new float[]{-217.94f,-166.10f,-219.54f,-165.73f,-231.54f,-163.23f,-240.14f,-205.13f,-242.94f,-204.53f},
            new float[]{-145.34f,-192.71f,-145.67f,-194.19f,-152.97f,-225.69f},
            new float[]{-87.89f,-189.62f,-86.71f,-190.78f,-63.51f,-213.88f},
            new float[]{-36.99f,-137.90f,-35.91f,-138.96f,-13.81f,-160.26f}
        };
        static readonly float[][] Arms={
            new float[]{103.40f,-42.43f,105.80f,-40.03f,153,-35.33f},
            new float[]{103.40f,-42.43f,107.50f,-44.63f,145.10f,-49.53f,155.50f,-48.23f},
            new float[]{194.23f,-25.77f,206.43f,-37.87f,210.93f,-35.57f},
            new float[]{220.71f,-8.03f,248.71f,-13.73f},
            new float[]{241.07f,27.98f,263.37f,37.48f},
            new float[]{262.70f,107.55f,279.30f,112.25f},
            new float[]{266.18f,139.35f,280.18f,149.45f,278.38f,152.95f},
            new float[]{235.54f,191.27f,245.94f,206.27f,243.24f,210.57f},
            new float[]{203.17f,188.04f,190.57f,206.94f},
            new float[]{-13.85f,-160.27f,7.45f,-159.27f,19.45f,-155.07f},
            new float[]{-13.85f,-160.27f,-15.65f,-162.07f,-10.65f,-166.27f,24.55f,-172.77f,30.15f,-166.87f},
            new float[]{48.48f,-98.76f,78.28f,-120.76f,84.18f,-115.56f},
            new float[]{-242.91f,-204.50f,-225.91f,-239.60f,-216.21f,-243.40f},
            new float[]{-152.99f,-225.71f,-133.89f,-253.91f,-126.49f,-256.41f},
            new float[]{-63.51f,-213.87f,-40.41f,-221.27f,-35.81f,-217.97f},
            new float[]{-61.65f,-211.98f,-40.45f,-213.38f},
            new float[]{-150.07f,-226.39f,-123.17f,-241.29f},
            new float[]{-240.10f,-205.08f,-213.40f,-230.68f}
        };
        static readonly float[][] Service={
            new float[]{152.69f,1056.85f,158.93f,1028.03f,168.98f,990.48f,173.39f,971.27f,187.83f,918.49f,201.43f,877.35f,202.90f,867.31f,200.43f,858.73f,194.79f,853.52f,185.49f,849.36f,163.45f,843.24f,152.44f,838.15f,149.42f,834.24f,148.09f,828.75f,151.77f,800.87f,231.94f,518.18f,246.79f,462,283.10f,349.16f,289.08f,338.41f,323.46f,270.28f,333.41f,250.98f,341.30f,233.94f,347,218.89f,350.30f,206.53f,353,193.81f,353.97f,184.85f,353.91f,166.13f,353.58f,152.14f,351.83f,128.31f,348.83f,103.09f,343.27f,71.58f,337.64f,48.04f,328.28f,16.09f,317.90f,-11.91f,310.53f,-28.87f,301.61f,-46.05f,291.81f,-61.18f,290.86f,-62.52f,279.33f,-78.74f,274.27f,-85.38f,259.57f,-102.49f,234.49f,-130.12f,228.50f,-135.09f,222.94f,-138.09f,216.36f,-141.01f,210.45f,-142.99f,205.32f,-144.09f,199.34f,-144.44f,192.98f,-144.25f,185.59f,-144.81f,179.30f,-146.20f,172.36f,-148.25f,166.95f,-150.37f,161.03f,-153.52f,154.52f,-157.76f},
            new float[]{438.53f,-160.29f,385.59f,-129.33f,366.37f,-120.51f,294.37f,-79.23f,291.89f,-75.98f,290.50f,-71.94f,289.86f,-68.57f,289.94f,-65.81f,290.86f,-62.52f},
            new float[]{231.85f,-437.66f,189.90f,-427.54f,187.03f,-427.13f,184.07f,-427.29f,181.32f,-428.47f,177.86f,-431.84f,167.31f,-443.29f,162.96f,-446.36f,158.87f,-447.75f,155.27f,-448.36f,151.03f,-448.27f,147.06f,-447.70f,98.18f,-429.42f,28.69f,-403.65f,25,-402.15f,22.49f,-400.30f,21.02f,-398.28f,19.41f,-395.54f,-7.29f,-330.02f,-9.73f,-327.15f,-12.89f,-324.74f,-17.11f,-323.24f,-21.56f,-323.09f,-26.82f,-323.91f},
            new float[]{24.99f,385.07f,-1.82f,376.61f,-19.68f,370.96f,-23.27f,369.35f,-25.64f,366.90f,-26.92f,363.91f,-27.17f,360.68f,-26.59f,356.86f,-14.26f,314.94f,-12,311.60f,-9.02f,308.83f,-4.78f,306.65f,-0.27f,305.73f,4.33f,305.94f,85.43f,329.63f},
            new float[]{173.45f,327.58f,170.43f,337.68f,166.73f,342.24f,163.03f,345.12f,158.10f,347.15f,152.64f,347.63f,146.74f,347.03f,85.43f,329.63f,80.67f,329.49f,76.85f,330.32f,73.67f,331.95f,71.04f,333.86f,69.34f,336.94f,56.38f,377.60f,53.90f,381.31f,50.45f,384.02f,46.76f,385.94f,42.51f,387.38f,38.92f,387.81f,34.77f,387.61f,24.99f,385.07f},
            new float[]{-347.91f,352.80f,-352.50f,345.62f,-355.29f,340.93f,-358.36f,337.01f,-357.05f,322.68f,-357.57f,320.02f,-358.41f,312.41f,-358.15f,303.30f,-357.06f,293.43f,-355.42f,286.92f,-352.34f,276.62f,-348.31f,265.16f,-343.59f,253.54f,-337.82f,243.03f,-332.72f,235.93f,-329.74f,233.19f,-325.45f,229.23f,-308.76f,218.74f,-292.91f,210.28f,-284.47f,206.02f,-275.66f,199.24f,-268.57f,192.43f,-264.32f,186.64f,-259.05f,176.87f,-256.16f,169.14f,-253.32f,159.35f,-250.02f,145.21f,-247,136.49f,-242.49f,126.66f,-238.23f,120.19f,-233.07f,113.72f,-228.59f,108.95f,-224.90f,105.87f,-219.52f,102.51f,-215.49f,100.74f,-210.53f,99.11f,-195.08f,95.25f},
            new float[]{-91.68f,201.97f,-101.36f,235.89f,-103.07f,246.06f,-103.78f,253.28f,-103.60f,257.45f,-103,261.49f,-101.32f,267.41f,-94.53f,289.38f,-91.97f,298.65f,-87.35f,318.13f,-86.81f,321.50f,-85.43f,330.20f,-85.04f,336.52f,-84.99f,341.38f,-85.47f,345.88f,-85.59f,346.96f,-91.98f,370.39f,-93.68f,375.29f,-96.83f,382.48f,-98.04f,384.60f,-102.92f,391.25f,-110.39f,400.48f,-115.80f,406.07f,-126.32f,413.38f,-133.37f,416.30f,-167.44f,424.02f,-205.81f,432.70f,-211.07f,434.55f,-218.20f,437.43f},
            new float[]{30.28f,280.28f,25.35f,280.51f,-0.68f,281.86f,-9.10f,282.95f,-16.59f,284.65f,-71.76f,297.62f,-74.27f,298.89f,-76.79f,301.26f,-78.90f,303.66f,-81.93f,307.60f,-83.91f,310.51f,-85.91f,314.29f,-87.35f,318.13f},
            new float[]{-121.14f,-41,-92.38f,-13.98f,-79.10f,-0.26f,8.89f,90.35f,17.45f,98.95f,24.54f,108.63f,34.82f,122.96f,37,126.21f,41.67f,133.53f,43.51f,137.48f,44.40f,141.15f,44.80f,145.13f,44.73f,151.45f},
            new float[]{53.52f,143.85f,55.52f,146.05f,56.67f,147.16f,59.98f,150.35f,63.18f,154.11f,64.36f,156.15f,65.37f,157.99f,65.90f,161.09f,66.15f,166.14f,65.13f,188.62f,61.85f,240.07f,59.07f,282.78f,58.67f,285.49f,57.07f,287.93f,54.57f,289.32f,51.07f,289.96f,48.02f,289.44f,45.65f,287.72f,44.10f,285.60f},
            new float[]{-359.07f,185.15f,-359.05f,144.23f,-360,130.75f,-363.25f,101.50f,-366.77f,67.02f,-367.57f,59.23f,-367.80f,50.12f,-367.12f,43.98f,-364.84f,37.24f,-361.55f,32.34f,-356.43f,26.70f,-349.86f,22.41f,-344.95f,20.02f,-337.51f,17.20f,-185.56f,-26.95f},
            new float[]{-346.64f,132.36f,-346.99f,110.79f,-346.50f,104.87f,-344.66f,98.57f,-341.49f,91.98f,-338.06f,86.80f,-334.07f,82.97f,-328.95f,79.94f,-323.49f,77.63f,-284.58f,66.55f,-263.30f,60.51f,-175.82f,35.69f,-170.14f,34.13f,-159.58f,31.02f,-152.66f,29.73f,-146.93f,29.42f,-135.93f,30.08f,-132.56f,30.76f,-128.88f,31.72f,-119.58f,37.68f,-117.73f,39.35f,-112.48f,44.37f,-50.37f,106.48f,-39.47f,117.78f,-34.74f,122.76f,-33.87f,123.68f,-28.38f,131.53f,-25.66f,137.64f,-24.68f,142.11f,-23.60f,148.80f,-23.40f,153.08f,-23.96f,156.67f,-24.82f,159.30f,-41.48f,213.46f,-49.48f,241.42f},
            new float[]{-325.45f,229.23f,-320.70f,220.31f,-318.82f,214.46f,-317.83f,209.82f,-316.23f,200.41f,-315.56f,191.73f,-315.55f,180.57f,-316.93f,166.85f,-322.54f,135.10f,-324.10f,117.59f,-325.51f,99.48f},
            new float[]{-49.48f,241.42f,-58.88f,271.66f,-59.94f,273.23f,-61.32f,274.44f,-62.90f,275.37f,-64.61f,276.07f,-66.31f,276.42f,-68.86f,276.31f,-72.76f,275.55f,-76.07f,274.86f,-79.25f,274.76f,-83.30f,275.26f,-87,276.85f,-90.30f,279.18f,-92.31f,281.75f,-93.49f,284.60f,-94.53f,289.38f},
            new float[]{-49.48f,241.42f,-49.45f,245.70f,-48.39f,249.90f,-47.08f,252.27f,-39.57f,260.17f,-36.92f,262.10f,-34.03f,263.30f,-26.79f,264.30f,-11.29f,264.78f,-5.70f,264.50f,-3.51f,264.08f,-1.83f,263.05f,-0.81f,261.65f,-0.45f,259.45f,-0.09f,254.26f,0.08f,253.16f,0.43f,252.02f,0.96f,251.23f,3.93f,247.68f,4.49f,246.67f,4.88f,245.46f},
            new float[]{-7.29f,-330.02f,-8.36f,-325.76f,-8.43f,-322.44f,-7.70f,-318.31f,-6.51f,-315.29f,-4.61f,-312.44f},
            new float[]{294.37f,-79.23f,290.33f,-77.36f,286.14f,-76.86f,282.78f,-77.19f,279.33f,-78.74f},
            new float[]{-148.79f,-37.34f,-149.04f,-29.84f,-153.11f,-13.29f,-159.33f,13.20f,-160,21.17f,-159.58f,23.25f,-158.62f,23.83f,-154.08f,23.56f,-146.38f,24.56f,-137.71f,26.04f,-132.56f,30.76f},
            new float[]{-400.68f,-62.88f,-387.34f,-70.50f,-371.65f,-74.07f,-358.63f,-75.17f,-349.04f,-83.70f,-343.48f,-91.34f,-338.96f,-100.86f,-336.54f,-112.17f,-336.21f,-123.48f,-337.99f,-140.61f,-342.60f,-169.38f},
            new float[]{-210.18f,282.21f,-210.64f,290.16f,-213.27f,304.55f,-219.57f,325.83f,-226.12f,347.41f,-233.26f,370.45f,-241.60f,397.34f},
            new float[]{-241.06f,165.40f,-240.83f,158.44f,-240.09f,152.90f,-238.70f,147.90f,-236.24f,142.46f,-233.69f,136.81f,-229.43f,129.89f,-224.73f,124.45f,-220.37f,120.29f,-213.26f,114.46f,-203.20f,113.22f,-197.61f,112.17f,-191.06f,111.22f,-185.03f,110.64f,-178.46f,110.38f,-172.43f,110.89f,-166.13f,111.98f,-161.24f,113.41f,-160.23f,113.71f,-154.58f,116.02f,-149.38f,118.67f,-144.66f,121.22f,-137.44f,126.36f,-130.54f,132.07f,-123.76f,139.95f,-115.47f,153.94f,-112.31f,162.47f,-110.71f,169.53f,-109.44f,186.83f,-109.84f,202.41f,-110.04f,209.20f,-110.66f,215.26f,-111.95f,221.88f,-116.09f,235.81f,-117.71f,244.97f,-118.17f,253.05f,-117.27f,257.11f,-114.74f,268.66f,-113.69f,273.23f,-110.95f,285.27f,-106.28f,306.19f,-102.85f,322.20f,-102.42f,325.27f,-102.17f,327.04f},
            new float[]{-203.29f,273.53f,-197.84f,270.15f,-118.17f,253.05f},
            new float[]{-150.07f,99.25f,-139.24f,104.68f,-123.87f,118.85f,-107.94f,136.38f,-103.61f,141.86f,-99.02f,149.90f,-95.68f,157.29f,-93.54f,163.12f,-92.16f,167.85f,-91.20f,172.59f,-90.05f,178.99f,-89.74f,185.82f,-90.09f,192.13f,-91.68f,201.97f},
            new float[]{-228.59f,108.95f,-226.78f,106.05f,-225.45f,103.32f,-223.12f,94.92f,-221.93f,92.47f,-219.30f,89.86f,-216.83f,88.54f,-198.19f,83.37f,-181.33f,78.63f,-174.11f,80.97f,-165.44f,94.80f},
            new float[]{-213.26f,114.46f,-204.63f,110.13f,-201.88f,108.93f,-197.70f,107.56f,-191.91f,106.66f,-184.89f,105.94f,-172.67f,105.19f,-168.72f,103.97f,-160.06f,96.17f},
            new float[]{-241.06f,165.40f,-241.55f,173.42f,-242.39f,182.27f,-242.29f,185.47f,-239.97f,197.83f,-234.98f,213.75f,-229.84f,229.12f,-224.85f,243.65f,-221.45f,252.39f},
            new float[]{-111.12f,112.86f,-105.79f,118.30f},
            new float[]{-94.39f,129.93f,-91.43f,134.85f,-87.35f,144.55f,-85.52f,152.29f,-84.99f,154.84f,-84.68f,162.28f,-84.82f,173.24f,-87.78f,187.16f,-91.68f,201.97f},
            new float[]{-125.20f,99.32f,-117.35f,106.87f},
            new float[]{-368.07f,20.67f,-357.25f,11.39f,-347.89f,4.34f,-336.71f,-2.40f,-327.93f,-9.08f,-321.39f,-15.30f,-316.73f,-21.81f,-315.37f,-23.88f,-305.45f,-39.04f,-292.96f,-50.53f,-278.25f,-59.96f,-264.01f,-68.64f,-249.54f,-78.01f,-235.20f,-87.41f,-220.32f,-96.19f,-212.99f,-100.13f,-204.40f,-102.82f},
            new float[]{45.69f,125.76f,46.62f,131.22f,46.94f,136.26f,46.66f,139.79f,46.04f,144.51f,44.73f,151.45f,42.20f,186.97f,38.46f,234.53f},
            new float[]{37,126.21f,37.92f,129.13f,38.34f,131.79f,38.21f,134.99f,35.79f,149.69f,34.79f,152.75f,33.88f,154.62f,31.29f,159.73f,30.24f,163.75f,29.95f,166.88f,28.99f,180.81f,28.61f,186.06f,24.97f,236.95f,24.58f,240.19f,24.15f,241.76f,20.42f,251.76f,19.95f,254.01f},
            new float[]{29.95f,166.88f,29.29f,169.05f,28.46f,170.35f,24.31f,174.34f,23.15f,175.75f,22.56f,177.23f,18.58f,236.88f,18.36f,239.75f,18.43f,241.40f,19.84f,251.69f,19.95f,254.01f,19.69f,259.77f,19.45f,263.05f,18.88f,266.41f,17.69f,269.80f,16.20f,272.43f,14.51f,274.34f,12.46f,276.01f,9.49f,277.94f},
            new float[]{53.38f,147.60f,54.46f,152.07f,55.14f,157.22f,52.94f,187.67f,49.22f,239.35f,47.34f,265.13f,46.29f,269.41f,44.88f,272.25f},
            new float[]{4.88f,245.46f,9.84f,182},
            new float[]{-9.09f,220.72f,-8.82f,216.27f,-6.29f,175.70f,-5.68f,173.98f,-4.26f,172.95f,-2.36f,172.53f,19.87f,173.76f,21.15f,174.41f,22.15f,175.58f,22.56f,177.23f},
            new float[]{-41.48f,213.46f,-41.24f,216.16f,-40.31f,217.95f,-38.86f,219.08f,-36.87f,219.50f,-16.01f,220.42f,-9.09f,220.72f},
            new float[]{37.07f,306.39f,33.39f,305.27f,29.76f,304,26.78f,302.39f,8.50f,289.23f,3.87f,286.26f,1.27f,285.33f,-2.47f,284.54f,-16.59f,284.65f},
            new float[]{43.96f,288.16f,41.43f,287.94f,38.10f,288.76f,35.80f,290.22f,34.13f,292.13f,33.13f,294.29f,32.82f,297.35f,33.46f,300.97f,35.07f,304.39f,37.07f,306.39f},
            new float[]{37.07f,306.39f,61.76f,313.89f},
            new float[]{-153.30f,-88.47f,-150.29f,-85.96f,-147.03f,-82.35f,-138.84f,-69.11f,-126.01f,-48.36f,-125.31f,-47.21f,-121.14f,-41},
            new float[]{-204.40f,-102.82f,-195.52f,-104.32f,-188.11f,-103.95f,-185.33f,-103.39f,-180.94f,-102.51f,-172.31f,-99.14f,-160.20f,-89.10f,-157.95f,-86.85f,-156.09f,-83.79f,-154.92f,-80.96f,-154.05f,-76.55f,-149.54f,-42.57f,-148.79f,-37.34f},
            new float[]{-110.66f,215.26f,-109.25f,221.02f,-107.51f,225.14f,-105.33f,229.56f,-103.92f,233.13f,-102.93f,237.50f,-103.07f,246.06f},
            new float[]{-542.67f,-233.51f,-100.44f,-326.76f,-89.57f,-328.66f,-78.95f,-330.13f,-67.82f,-330.56f,-56.68f,-330.13f,-47.02f,-328.57f,-35.45f,-326.24f,-26.82f,-323.91f,-14.83f,-318.47f,-4.61f,-312.44f,3.56f,-307.17f,12.88f,-300.26f,22.47f,-290.94f,138.81f,-171.06f,146.58f,-163.98f,154.52f,-157.76f,158.57f,-153.88f,160.82f,-149.48f,161.94f,-144.48f,161.86f,-139.47f,160.81f,-135.64f,158.45f,-131.94f,155.30f,-128.51f},
            new float[]{155.30f,-128.51f,161.46f,-134.31f,166.76f,-137.93f,172.63f,-141.03f,178.61f,-142.92f,185.59f,-144.18f,192.98f,-144.25f},
            new float[]{-153.30f,-88.47f,-135.36f,-77.66f,-133.66f,-76.20f,-109.65f,-52.09f,-99.59f,-34.40f},
            new float[]{-150.10f,67.86f,-148.76f,72.04f},
            new float[]{-172.31f,-99.14f,-165.70f,-95.47f,-159.29f,-92.09f,-153.30f,-88.47f},
            new float[]{-87.35f,318.13f,-87.90f,321.78f,-88.46f,325.08f,-89.53f,328.70f,-91.18f,332.32f,-97.35f,341.71f,-100.16f,344.68f,-103.03f,345.84f},
            new float[]{51.15f,140.24f,53.52f,143.85f},
            new float[]{44.10f,285.60f,41.81f,283.34f,39,281.75f,34.54f,280.68f,30.28f,280.28f},
            new float[]{44.88f,272.25f,41.63f,275.20f,38.28f,277.36f,30.28f,280.28f},
            new float[]{-263.30f,60.51f,-261.29f,66.22f,-259.65f,71.34f,-253.14f,89.38f,-250.10f,98.03f,-249.74f,100.60f,-250.22f,103.29f,-252.18f,105.12f,-257.21f,106.48f,-260.14f,105.75f,-262.47f,104.39f,-272.75f,90.19f},
            new float[]{48.02f,289.44f,43.96f,288.16f},
            new float[]{-16.59f,284.65f,-20.54f,280.96f,-23.73f,277.95f,-27.34f,273.60f,-28.29f,268.68f,-26.79f,264.30f},
            new float[]{-30.15f,120.19f,-33.87f,123.68f},
            new float[]{-119.58f,37.68f,-116.52f,34.30f,-114.97f,32.62f},
            new float[]{-159.58f,31.02f,-157,41.68f,-150.10f,67.86f},
            new float[]{4.88f,245.46f,5.11f,246.71f,5.63f,247.83f,7.79f,251.40f,8.10f,252.19f,8.27f,253.06f,8.31f,253.92f,7.99f,260.46f,7.66f,267.44f,7.39f,270.90f,6.66f,273.23f,5.31f,275.10f,3.38f,276.91f,-9.10f,282.95f},
            new float[]{38.46f,234.53f,38.15f,238.27f,37.81f,243.09f},
            new float[]{37.81f,243.09f,36.55f,261.01f,36.21f,263.45f,35.44f,265.73f,34.28f,267.64f,32.22f,269.36f,29.96f,270.59f,25.70f,272.13f,9.49f,277.94f,-0.68f,281.86f},
            new float[]{-266.64f,-20.85f,-263.81f,-20.73f,-249.92f,-24.95f,-232.05f,-30.16f,-213.31f,-35.43f,-196.48f,-40.39f,-178.67f,-46.13f,-166.18f,-51.16f,-164.46f,-52.63f},
            new float[]{-259.81f,206.99f,-258.44f,203.93f,-251.60f,197.89f,-249.71f,195.21f,-247.98f,192.77f,-244.88f,187.98f,-242.29f,185.47f},
            new float[]{-221.45f,252.39f,-231.37f,242.51f,-244.06f,227.03f,-258.75f,209.69f,-259.81f,206.99f,-261.92f,203.49f,-265.74f,197.48f,-268.57f,192.43f},
            new float[]{-357.57f,320.02f,-354.79f,310.09f,-350.10f,294.33f,-339.79f,268.67f,-335.95f,260.16f,-331.36f,252.08f,-329.54f,249.70f,-326.05f,244.85f,-322.40f,240.85f,-317.73f,238.25f,-312.96f,234.39f,-303.17f,228.41f,-294.48f,224.39f,-281.14f,216.73f,-278.15f,216.02f},
            new float[]{-185.56f,-26.95f,-161.78f,-33.87f,-153.68f,-36.04f,-148.79f,-37.34f},
            new float[]{-148.79f,-37.34f,-141.16f,-38.68f,-121.14f,-41,-117.48f,-41.34f,-113.14f,-41.46f,-109.83f,-41.05f,-107.21f,-40.26f,-104.51f,-38.71f,-99.59f,-34.40f,25.41f,87.55f,31.16f,95.62f,36.40f,104.18f,42.54f,117.82f,45.69f,125.76f,49.32f,134.95f,51.15f,140.24f,53.38f,147.60f},
            new float[]{-213.62f,280.49f,-214.80f,278.93f,-215.45f,277.10f,-215.49f,275.02f,-214.87f,273.04f,-213.64f,271.36f,-211.93f,270.17f,-209.93f,269.59f,-207.87f,269.69f,-205.94f,270.44f,-204.37f,271.76f,-203.29f,273.53f,-202.84f,275.39f,-202.97f,277.30f,-203.66f,279.08f,-204.85f,280.58f,-206.44f,281.66f,-208.26f,282.22f,-210.18f,282.21f,-212.03f,281.61f,-213.62f,280.49f},
            new float[]{-209.93f,269.59f,-217.26f,257.55f,-221.45f,252.39f},
            new float[]{-148.76f,72.04f,-150.07f,99.25f},
            new float[]{-150.07f,99.25f,-138.94f,94.99f,-125.20f,99.32f},
            new float[]{-150.07f,99.25f,-149.44f,112.91f,-144.66f,121.22f},
            new float[]{-102.17f,327.04f,-101.66f,333.30f,-101.65f,341.58f,-102.09f,343.70f,-103.03f,345.84f,-106.82f,348.64f,-216.09f,372.07f,-221.29f,372.35f,-227.34f,372.07f,-233.26f,370.45f},
            new float[]{-195.08f,95.25f,-184.06f,94.03f,-178.24f,93.60f,-171.56f,93.93f,-165.44f,94.80f,-160.06f,96.17f,-158.29f,96.46f,-150.07f,99.25f},
            new float[]{-117.35f,106.87f,-111.12f,112.86f},
            new float[]{-105.79f,118.30f,-94.39f,129.93f},
            new float[]{-85.47f,345.88f,-77.19f,350.10f,-68.24f,354.69f}
        };
        static readonly Plan[] Shell={
            new Plan(new float[]{105.07f,65.24f,120.47f,86.94f,131.17f,124.94f,130.37f,134.64f,129.77f,163.54f,162.87f,165.84f,201.37f,166.74f,241.37f,170.14f,244.27f,127.94f,220.77f,32.84f,219.17f,26.94f,196.27f,-8.66f,134.57f,36.44f,103.87f,54.84f,99.27f,58.14f},new int[]{30},new int[]{5,3,4,2,5,6,6,7,8,1,12,0,10,11,12,0,13,14,5,2,3,2,9,1,0,12,13,8,2,6,12,9,10,9,2,8,12,1,9}),
            new Plan(new float[]{103.85f,54.82f,134.55f,36.42f,84.05f,-18.08f,-0.95f,-104.78f,21.45f,-126.58f,24.45f,-123.58f,26.55f,-125.88f,22.45f,-130.08f,23.95f,-131.68f,20.65f,-135.38f,19.15f,-133.78f,14.95f,-138.18f,12.15f,-135.38f,15.35f,-132.08f,-6.85f,-110.78f,-32.35f,-135.38f,-56.65f,-108.78f},new int[]{34},new int[]{0,1,2,4,5,6,10,8,9,13,11,12,14,15,16,16,0,2,4,6,7,8,10,7,11,13,10,3,16,2,13,4,7,7,10,13,16,3,14,4,13,3,13,14,3}),
            new Plan(new float[]{-214.09f,-142.83f,-150.99f,-156.73f,-106.79f,-162.93f,-56.59f,-108.83f,-32.29f,-135.33f,-100.29f,-204.43f,-222.09f,-177.03f},new int[]{14},new int[]{2,3,4,1,6,0,2,4,5,6,1,5,1,2,5}),
            new Plan(new float[]{62.50f,108.80f,68.50f,104,105,65.20f,99.30f,58.10f,103.90f,54.80f,-56.60f,-108.80f,-105,-63.50f},new int[]{14},new int[]{3,1,2,3,4,5,3,6,0,1,3,0,6,3,5}),
            new Plan(new float[]{118.01f,318.94f,129.71f,163.54f,130.41f,134.64f,83.01f,129.74f,81.31f,183.64f,71.41f,314.54f},new int[]{12},new int[]{3,1,2,1,3,4,4,5,0,1,4,0}),
            new Plan(new float[]{72.06f,306.50f,81.26f,183.70f,83.06f,129.70f,54.66f,127.90f,47.06f,235.30f,43.06f,305.80f},new int[]{12},new int[]{3,1,2,1,3,4,4,5,0,1,4,0}),
            new Plan(new float[]{149.75f,339.87f,162.85f,165.87f,129.75f,163.47f,116.65f,337.27f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-126.63f,-133.44f,-139.23f,-119.84f,-131.73f,-112.74f,-134.93f,-109.34f,-96.73f,-71.34f,-56.63f,-108.84f,-106.73f,-162.94f,-151.03f,-156.64f},new int[]{16},new int[]{0,1,2,2,3,4,0,5,6,6,7,0,5,2,4,2,5,0}),
            new Plan(new float[]{73.03f,116.42f,76.93f,115.12f,78.23f,119.32f,69.73f,122.52f,71.83f,128.72f,130.33f,134.62f,131.13f,124.92f,120.43f,87.02f,105.03f,65.22f,68.53f,104.02f},new int[]{20},new int[]{2,3,4,2,5,6,9,7,8,1,9,0,5,2,4,7,9,1,7,2,6,2,7,1})
        };
        static readonly Plan[] PierWall={
            new Plan(new float[]{-106.80f,-162.92f,-56.64f,-108.76f,103.88f,54.84f,99.28f,58.12f,105.08f,65.24f,120.48f,86.92f,131.16f,124.92f,130.36f,134.64f,129.76f,163.52f,162.88f,165.84f,201.36f,166.72f,241.36f,170.12f,244.28f,127.92f,220.76f,32.84f,219.16f,26.92f,196.28f,-8.68f,134.56f,36.44f,84.04f,-18.08f,-0.96f,-104.76f,21.44f,-126.56f,24.44f,-123.56f,26.56f,-125.88f,22.44f,-130.08f,23.96f,-131.68f,20.64f,-135.36f,19.16f,-133.76f,14.96f,-138.16f,12.16f,-135.36f,15.36f,-132.08f,-6.84f,-110.76f,-32.08f,-135.12f,-100.28f,-204.44f,-222.08f,-177.04f,-214.08f,-142.84f,-151,-156.72f},new int[]{70},new int[]{17,1,2,2,3,4,9,7,8,6,9,10,10,11,12,16,13,14,14,15,16,1,17,18,19,20,21,25,23,24,28,26,27,34,32,33,16,4,5,9,6,7,5,13,16,19,21,22,23,25,22,26,28,25,32,34,31,12,6,10,6,13,5,28,19,22,22,25,28,31,34,0,13,6,12,2,16,17,19,28,18,30,31,0,4,16,2,18,28,29,1,30,0,29,1,18,30,1,29})
        };
        static readonly Plan[] Extra={
            new Plan(new float[]{-107.67f,-61.07f,-101.74f,-49.07f,-95.76f,-37.81f,-90.83f,-29.09f,-84.77f,-19.44f,-76.13f,-6.50f,-68.93f,3.54f,-43.75f,28.93f,-35.32f,37.84f,2.33f,74.50f,22.19f,89.83f,46.49f,106.26f,57.79f,111.26f,62.47f,108.82f,-105.02f,-63.54f},new int[]{30},new int[]{5,14,4,14,3,4,7,5,6,13,9,10,13,10,11,11,12,13,1,14,0,3,14,2,14,5,7,9,13,8,8,13,14,2,14,1,14,7,8}),
            new Plan(new float[]{-114.97f,32.62f,-15.98f,134.80f,13.96f,105.78f,-93.43f,-5.56f,-93.26f,-8.14f,-97.31f,-12.02f,-118.15f,8.17f,-112.65f,14.80f,-122.67f,25.06f},new int[]{18},new int[]{0,1,2,3,4,5,3,6,7,7,8,0,0,2,3,6,3,5,7,0,3}),
            new Plan(new float[]{-134.34f,-108.69f,-134.96f,-109.32f,-131.77f,-112.74f,-139.24f,-119.85f,-138.99f,-120.11f,-147.53f,-127.11f,-153.78f,-130.99f,-160.16f,-134.38f,-165.74f,-136.65f,-172.40f,-138.70f,-176.72f,-139.72f,-176.97f,-139.27f,-187.59f,-140.24f,-194.01f,-140.32f,-200.39f,-139.95f,-207.50f,-138.74f,-206.25f,-132.08f,-196.60f,-133.04f,-190.01f,-133.17f,-184.77f,-133.01f,-178.14f,-132.28f,-178.88f,-128.13f,-174.36f,-127.12f,-169.51f,-125.55f,-161.83f,-121.75f,-153.72f,-116.78f,-150.45f,-114.20f,-144.14f,-107.81f,-139.94f,-103.08f},new int[]{58},new int[]{1,2,3,3,4,5,23,7,8,22,8,9,9,10,11,18,13,17,16,14,15,14,16,17,20,21,22,1,28,0,26,3,5,24,6,7,13,18,12,14,17,13,8,22,23,28,1,27,25,5,6,19,12,18,7,23,24,3,27,1,5,25,26,12,19,11,6,24,25,27,3,26,20,11,19,22,9,20,11,20,9}),
            new Plan(new float[]{-71.40f,138.74f,-50.89f,118.43f,-118.14f,50.16f,-138.22f,70.32f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-104.41f,82.27f,-86.94f,100.15f,-79.42f,92.86f,-96.90f,74.99f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-98.09f,90.27f,-95.84f,92.57f,-93.33f,92.37f,-87.19f,86.35f,-87.53f,83.32f,-89.33f,81.46f,-92.52f,81.71f,-98.18f,87.40f},new int[]{16},new int[]{0,1,2,6,3,4,4,5,6,2,7,0,6,2,3,2,6,7}),
            new Plan(new float[]{-68.40f,264.13f,-41.78f,173.48f,-64.19f,166.49f,-90.69f,257.41f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-70.77f,250.44f,-50.70f,183.82f,-66.72f,178.99f,-86.79f,245.62f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-124.39f,96.16f,-133.28f,104.82f,-104.51f,134.33f,-94.89f,124.95f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-242.77f,85.61f,-240.91f,92.40f,-211.04f,83.87f,-209.88f,84.50f,-189.92f,78.80f,-191.19f,74.38f,-171.93f,68.97f,-172.97f,65.43f},new int[]{16},new int[]{0,1,2,5,3,4,5,6,7,5,0,2,3,5,2,0,5,7}),
            new Plan(new float[]{-240.56f,84.96f,-245.99f,66.29f,-178.59f,46.68f,-179.11f,44.92f,-248.71f,65.17f,-242.77f,85.61f},new int[]{12},new int[]{1,2,3,1,5,0,1,3,4,5,1,4}),
            new Plan(new float[]{-66.53f,159.13f,-64.02f,160.72f,-63.10f,160.04f,-61.69f,159.92f,-59.80f,161.14f,-58.14f,162.61f,-54.53f,161.58f,-51.78f,161.21f,-48.28f,159.68f,-44.19f,159.43f,-42.65f,158.27f,-40.82f,157.60f,-38.80f,157.41f,-37.76f,156.13f,-35.25f,155.03f,-35,149.09f,-36.29f,147.19f,-38.37f,148.05f,-39.59f,147.92f,-48.96f,149.02f,-49.94f,148.85f,-51.47f,147.80f,-55.32f,148.05f,-57.71f,147.50f,-58.82f,147.80f,-64.26f,150.31f,-65.98f,150.61f,-68.06f,151.47f,-69.59f,151.47f,-70.27f,152.20f,-70.71f,155.19f,-70.02f,157.04f,-68.85f,158.76f},new int[]{66},new int[]{0,1,2,4,5,6,20,8,19,8,9,10,11,12,13,17,14,15,15,16,17,10,18,19,20,21,22,22,23,24,0,26,27,27,28,29,27,31,0,31,32,0,25,3,24,22,4,6,13,18,11,14,17,13,13,17,18,3,25,2,2,25,0,30,27,29,31,27,30,8,20,7,11,18,10,24,3,22,26,0,25,22,7,20,10,19,8,4,22,3,7,22,6}),
            new Plan(new float[]{-12.89f,149.61f,-11.54f,149.47f,-9.75f,149.91f,-9.01f,149.33f,-6.06f,148.40f,-1.42f,147.99f,-0.80f,148.15f,0.01f,147.61f,1.56f,147.38f,3.82f,147.59f,4.79f,146.92f,7.52f,145.94f,9.66f,146.13f,9.99f,145.32f,11.82f,144.34f,12.74f,143.04f,14.62f,142.33f,15.81f,140.98f,16.69f,140.54f,17.27f,139.56f,18.69f,138.59f,18.96f,138.02f,20.56f,137.48f,21.14f,136.31f,21.88f,135.74f,23.12f,135.46f,23.67f,134.69f,25.36f,134.35f,25.76f,133.23f,26.59f,132.26f,28.10f,131.40f,27.75f,128.88f,27.01f,127.15f,25.95f,125.65f,24.67f,124.69f,21.05f,124.99f,17.68f,126.42f,16.31f,126.57f,15.39f,126.38f,14.40f,127.23f,12.84f,127.53f,11.37f,128.36f,9.10f,128.45f,8.36f,129.48f,6.66f,130.31f,6.34f,130.93f,5.56f,131.52f,4.51f,131.80f,4.07f,132.58f,2.22f,133.62f,1.03f,135.78f,-0.10f,136.67f,-1.50f,137.36f,-6.53f,138.47f,-8.32f,140.19f,-9.34f,140.73f,-11.36f,140.77f,-12.95f,142.05f,-14.80f,142.46f,-15.65f,144.93f,-15.86f,146.76f,-14.59f,150.27f},new int[]{124},new int[]{1,2,3,5,6,7,8,9,10,11,12,13,13,14,15,15,16,17,17,18,19,19,20,21,21,22,23,24,25,26,26,27,28,29,30,31,35,32,33,33,34,35,37,38,39,39,40,41,41,42,43,43,44,45,46,47,48,48,49,50,5,53,54,55,56,57,57,58,59,0,60,61,55,4,54,52,5,7,50,10,11,50,13,15,43,17,19,29,35,28,32,29,31,29,32,35,23,37,39,17,43,45,15,48,50,57,3,55,1,57,59,1,60,0,57,1,3,10,51,8,13,50,11,41,19,21,28,35,26,26,35,36,21,39,41,15,45,46,4,55,3,60,1,59,52,8,51,26,36,24,23,36,37,15,46,48,5,54,4,53,5,52,36,23,24,19,41,43,8,52,7,39,21,23,10,50,51,45,15,17}),
            new Plan(new float[]{-402.87f,454.18f,-405.19f,457.19f,-409.13f,464.51f,-410.11f,468.31f,-410.95f,474.81f,-410.83f,483.39f,-410.30f,491.83f,-409.08f,497.80f,-406.94f,505.85f,-404.03f,513.38f,-399.96f,521.75f,-394.83f,528.90f,-390.85f,533.24f,-388.40f,535.26f,-382.53f,539,-380.08f,539.85f,-376.99f,540.39f,-373.79f,539.85f,-370.39f,538.25f,-367.93f,536.23f,-365.27f,532.28f,-362.60f,527.16f,-361,522.91f,-359.88f,518.88f,-359.02f,514.29f,-358.53f,508.96f,-358.47f,504.06f,-359.91f,491.40f,-361.25f,485.29f,-363.99f,477.35f,-367.29f,470.10f,-373.98f,461.10f,-380.02f,455.97f,-384.31f,453.22f,-388.11f,451.46f,-392.47f,450.55f,-397.10f,450.65f,-399.92f,451.92f,-375.92f,522.93f,-377.27f,522.46f,-378.72f,521.64f,-380.24f,520.48f,-381.81f,518.99f,-383.43f,517.21f,-385.06f,515.14f,-386.68f,512.81f,-388.28f,510.26f,-389.84f,507.51f,-391.33f,504.60f,-392.73f,501.57f,-394.04f,498.45f,-395.23f,495.28f,-396.29f,492.11f,-397.20f,488.97f,-397.95f,485.90f,-398.54f,482.94f,-398.96f,480.14f,-399.19f,477.51f,-399.24f,475.11f,-399.11f,472.95f,-398.80f,471.06f,-398.31f,469.47f,-397.65f,468.20f,-396.83f,467.26f,-395.86f,466.67f,-394.74f,466.43f,-393.50f,466.55f,-392.15f,467.02f,-390.70f,467.84f,-389.18f,469,-387.61f,470.49f,-385.99f,472.27f,-384.36f,474.34f,-382.74f,476.67f,-381.14f,479.22f,-379.58f,481.97f,-378.09f,484.88f,-376.69f,487.91f,-375.38f,491.03f,-374.19f,494.20f,-373.13f,497.37f,-372.22f,500.51f,-371.47f,503.58f,-370.88f,506.54f,-370.46f,509.34f,-370.23f,511.97f,-370.18f,514.37f,-370.31f,516.53f,-370.62f,518.42f,-371.11f,520.01f,-371.77f,521.28f,-372.59f,522.22f,-373.56f,522.81f,-374.68f,523.05f},new int[]{76,188},new int[]{60,3,59,54,6,53,52,7,51,48,8,9,46,9,10,40,13,39,39,14,38,38,16,17,93,17,18,92,20,91,90,21,22,86,23,24,83,25,26,77,28,29,33,68,32,68,33,67,66,34,35,65,36,37,3,61,2,61,3,60,62,2,61,7,52,6,8,48,49,15,38,14,16,38,15,91,21,90,85,24,25,70,32,69,34,67,33,65,35,36,2,62,1,4,59,3,8,50,7,17,93,38,88,22,23,71,31,70,63,1,62,59,4,58,73,30,72,64,1,63,58,4,57,1,64,0,5,57,4,65,0,64,57,5,56,0,65,37,56,5,55,35,65,66,55,5,54,34,66,67,6,54,5,69,32,68,53,6,52,32,70,31,51,7,50,72,31,71,50,8,49,31,72,30,9,47,48,74,30,73,9,46,47,75,30,74,45,46,10,30,75,29,44,45,10,76,29,75,11,44,10,77,29,76,44,11,43,28,77,78,43,11,42,28,78,27,12,42,11,79,27,78,42,12,41,80,27,79,41,12,40,81,27,80,13,40,12,27,81,26,14,39,13,26,81,82,19,93,18,26,82,83,93,19,92,25,83,84,20,92,19,25,84,85,21,91,20,24,85,86,90,22,89,23,86,87,22,88,89,23,87,88}),
            new Plan(new float[]{-238.61f,543.57f,-234.87f,529.38f,-321.10f,506.66f,-324.84f,520.85f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-315.58f,504.17f,-330.86f,499.80f,-335.93f,519.94f,-325.24f,522.69f,-321.10f,506.66f,-316.59f,507.85f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{-240.56f,84.96f,-172.97f,65.43f,-178.59f,46.68f,-245.99f,66.29f,-199.90f,58.11f,-198.33f,64.35f,-199.37f,64.93f,-200.63f,65.64f,-202.40f,66.39f,-205.10f,67.37f,-207.06f,67.96f,-209.32f,68.36f,-211.16f,68.57f,-213.36f,68.51f,-215.38f,62.48f},new int[]{8,30},new int[]{1,6,7,3,13,14,13,3,0,12,13,0,2,3,14,11,12,0,2,14,4,10,11,0,5,2,4,1,10,0,2,5,1,10,1,9,6,1,5,9,1,8,8,1,7})
        };
        static readonly Plan[] Base={
            new Plan(new float[]{-131.72f,-112.76f,-134.92f,-109.36f,-96.68f,-71.28f,-105,-63.48f,62.52f,108.80f,68.52f,104,73.04f,116.40f,76.92f,115.12f,78.24f,119.32f,69.72f,122.52f,71.84f,128.72f,83,129.84f,81.32f,183.64f,71.40f,314.52f,118,318.92f,129.72f,163.52f,162.88f,165.84f,201.36f,166.72f,241.36f,170.12f,244.28f,127.92f,219.16f,26.92f,196.28f,-8.68f,134.56f,36.44f,84.04f,-18.08f,-0.96f,-104.76f,21.44f,-126.56f,24.44f,-123.56f,26.56f,-125.88f,22.44f,-130.08f,23.96f,-131.68f,20.64f,-135.36f,19.16f,-133.76f,14.96f,-138.16f,12.16f,-135.36f,15.36f,-132.08f,-6.84f,-110.76f,-32.28f,-135.32f,-100.28f,-204.44f,-222.08f,-177.04f,-214.08f,-142.84f,-151.08f,-156.72f,-126.64f,-133.44f,-139.24f,-119.84f},new int[]{86},new int[]{0,1,2,23,3,4,5,6,7,8,9,10,12,13,14,19,16,17,17,18,19,22,20,21,2,23,24,25,26,27,31,29,30,34,32,33,40,37,38,38,39,40,41,42,0,23,4,5,8,10,11,15,12,14,22,16,19,20,22,19,25,27,28,29,31,28,32,34,31,41,37,40,2,41,0,22,8,11,12,15,11,16,22,15,34,25,28,28,31,34,37,41,36,3,23,2,22,11,15,5,22,23,25,34,24,2,36,41,8,22,7,24,34,35,36,2,35,7,22,5,2,24,35})
        };
        static readonly Plan[] Old={
            new Plan(new float[]{-93.28f,-8.12f,-97.32f,-12.04f,-118.16f,8.16f,-112.64f,14.80f,-122.68f,25.08f,-117.24f,30.40f,-115.92f,29.56f,-114.28f,29.48f,-112.80f,30.28f,-111.92f,31.68f,-111.84f,33.32f,-112.72f,34.92f,-32.36f,117.88f,-30.88f,117.08f,-29.24f,117.12f,-27.80f,118,-27.04f,119.44f,-27.08f,121.12f,-27.92f,122.48f,-15.96f,134.80f,13.96f,105.76f,-93.44f,-5.56f},new int[]{44},new int[]{21,1,2,6,4,5,13,11,12,17,18,19,14,20,21,1,21,0,4,6,3,11,13,10,16,17,19,21,2,3,3,6,7,21,13,14,20,16,19,8,3,7,13,21,10,16,20,15,9,3,8,10,21,9,20,14,15,3,9,21}),
            new Plan(new float[]{-240.56f,84.96f,-172.96f,65.44f,-178.60f,46.68f,-246,66.28f,-207.04f,67.96f,-211.16f,68.56f,-213.36f,68.52f,-215.40f,62.48f,-199.92f,58.12f,-198.32f,64.36f,-202.40f,66.40f},new int[]{8,22},new int[]{3,6,7,6,3,0,5,6,0,2,3,7,4,5,0,2,7,8,1,4,0,9,2,8,4,1,10,2,9,1,9,10,1}),
            new Plan(new float[]{-71.40f,138.72f,-50.88f,118.44f,-118.16f,50.16f,-138.20f,70.32f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-41.80f,173.48f,-64.20f,166.48f,-90.68f,257.40f,-68.40f,264.12f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-410.84f,483.40f,-410.32f,491.84f,-409.08f,497.80f,-406.96f,505.84f,-404.04f,513.36f,-399.96f,521.76f,-394.84f,528.88f,-390.84f,533.24f,-388.40f,535.24f,-382.52f,539,-380.08f,539.84f,-377,540.40f,-373.80f,539.84f,-370.40f,538.24f,-367.92f,536.24f,-365.28f,532.28f,-362.60f,527.16f,-361,522.92f,-359.88f,518.88f,-359.04f,514.28f,-358.52f,508.96f,-358.48f,504.04f,-359.92f,491.40f,-361.24f,485.28f,-364,477.36f,-367.28f,470.08f,-373.96f,461.12f,-380,455.96f,-384.32f,453.20f,-388.12f,451.48f,-392.48f,450.56f,-397.12f,450.64f,-399.92f,451.92f,-402.88f,454.16f,-405.20f,457.20f,-409.12f,464.52f,-410.12f,468.32f,-410.96f,474.80f,-385.04f,515.12f,-388.28f,510.24f,-392.72f,501.56f,-396.28f,492.12f,-398.56f,482.96f,-398.96f,480.12f,-399.24f,475.12f,-399.12f,472.96f,-398.32f,469.48f,-397.64f,468.20f,-396.84f,467.28f,-395.84f,466.68f,-394.76f,466.44f,-393.52f,466.56f,-390.72f,467.84f,-387.60f,470.48f,-384.36f,474.36f,-381.12f,479.24f,-378.08f,484.88f,-375.36f,491.04f,-373.12f,497.36f,-371.48f,503.56f,-370.48f,509.36f,-370.24f,511.96f,-370.32f,516.52f,-371.12f,520,-371.76f,521.28f,-372.60f,522.20f,-373.56f,522.80f,-374.68f,523.04f,-375.92f,522.92f,-377.28f,522.44f,-380.24f,520.48f,-381.80f,519},new int[]{76,144},new int[]{41,1,2,40,3,4,38,5,6,69,9,68,11,68,10,68,11,12,67,13,14,64,16,17,63,17,18,60,20,21,58,21,22,56,23,24,53,27,52,51,28,29,51,29,30,50,31,32,35,47,34,47,35,46,46,36,45,45,37,44,3,40,2,39,4,5,68,12,67,67,12,13,17,63,64,61,19,20,27,53,26,28,52,27,48,34,47,36,46,35,37,45,36,41,2,40,15,67,14,62,18,19,54,26,53,49,34,48,44,37,43,43,37,0,34,49,33,43,0,42,50,33,49,1,42,0,33,50,32,42,1,41,31,50,30,4,39,40,30,50,51,5,38,39,28,51,52,71,38,6,26,54,25,7,71,6,55,25,54,71,7,70,25,55,24,8,70,7,56,24,55,70,8,69,23,56,57,9,69,8,23,57,22,10,68,9,22,57,58,67,15,66,21,58,59,66,15,65,21,59,60,16,65,15,20,60,61,65,16,64,19,61,62,63,18,62})
        };
        static readonly Plan[] Remote={
            new Plan(new float[]{-11,22.10f,-2.30f,13.20f,6.50f,21.90f,21.70f,6.50f,11.90f,-3.10f,21.10f,-12.40f,11.30f,-22.10f,1.50f,-12.10f,-4.10f,-17.60f,-18.40f,-3.10f,-12.60f,2.50f,-21.70f,11.70f},new int[]{24},new int[]{1,2,3,4,5,6,10,8,9,1,11,0,1,3,4,4,6,7,8,10,7,11,1,10,10,4,7,4,10,1}),
            new Plan(new float[]{33.96f,38.47f,15.84f,20.62f,8.28f,28.41f,27.30f,45.93f},new int[]{8},new int[]{0,1,2,2,3,0})
        };

    }
}
