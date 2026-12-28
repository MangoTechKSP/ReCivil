using UnityEngine;

namespace ReCivil
{
    // Mexico City Benito Juárez. Coordinates are in metres east and north of the public
    // anchor. Survey data © OpenStreetMap contributors, ODbL. See docs/mexico-city.md.
    public sealed class TerminalMMMX : Form
    {
        public const double Lat=19.4352750,Lon=-99.0822643;
        public const double TwoLat=19.42217476,TwoLon=-99.07823840;
        const float TwoX=422.1512f,TwoZ=-1456.6811f;
        public const double TowerLat=19.4309027,TowerLon=-99.0702284;
        const float TowerX=1262.071f,TowerZ=-486.178f;
        const int Basalt=0x535453,Porcelain=0xe6e3dc,Ink=0x274579,Cloud=0xf7f5ee;
        const int Chalk=0xd1ccc5,Graphite=0x393d40,Charcoal=0x222b30;
        static readonly Vector3 X1=Pt(.86190f,.50709f).normalized;
        static readonly Vector3 Z1=-Right(X1);
        static readonly Vector3 X2=Pt(.8571673f,-.5150381f);
        static readonly Vector3 Z2=-Right(X2);
        static Vector3 A(float x,float z)=>X1*x+Z1*z;
        static Vector3 B(float x,float z)=>Pt(358.5f,-1496.6f)+X2*x+Z2*z;
        const int Pearl=0xf1f0e9,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x497b81,Ice=0x88a4a7,Pane=0x304651,Night=0x283b47;
        const int Limestone=0xe2dac8,Concrete=0xaaa79e,Apron=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalMMMX(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var site=new TerminalMMMX(target,origin,radians,detail);
            site.One();
            site.City();
            site.Transit(false);
            site.Boarding();
        }
        public static void BuildTwo(Batch target,Vector3 origin,float radians,bool detail)
        {
            var site=new TerminalMMMX(target,origin-Rotate(Pt(TwoX,TwoZ),radians),radians,detail);
            site.Wings();
            site.Patio();
            site.ApronTower();
            site.Transit(true);
            site.Boarding(true);
        }
        public static void BuildTower(Batch target,Vector3 origin,float radians,bool detail)
        {
            new TerminalMMMX(target,origin,radians,detail).Tower();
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
        const int Crown=0xdde0de,Silver=0xc8c9c5,Evergreen=0x1c5052,Spruce=0x447978;
        static Vector3 ArcPos(Vector3 a,Vector3 r,float u,float half,float rise)
        {
            return a+r*u*half+Y(rise*(1-u*u));
        }
        // A shallow rolled roof with insulated upstands. Curvature extends
        // across the whole cover, including the curved eave visible from below.
        void Arch(Vector3 a,Vector3 b,float half,float rise,int top=Crown,bool ribs=true)
        {
            Vector3 r=Right(b-a);
            int n=high?20:8;
            for(int i=0;i<n;i++){
                float s=2f*i/n-1,t=2f*(i+1)/n-1;
                Vector3 p=ArcPos(a,r,s,half,rise),q=ArcPos(a,r,t,half,rise),u=p+(b-a),v=q+(b-a);
                Vector3 x=(Y(1)+r*(2*s*rise/half)).normalized,y=(Y(1)+r*(2*t*rise/half)).normalized;
                QuadNormal(p,u,v,q,x,y,top,40);
                Quad(p-Y(.49f),q-Y(.49f),v-Y(.49f),u-Y(.49f),Zinc,41);
                Quad(p-Y(.49f),q-Y(.49f),q,p,Silver,41);
                Quad(v-Y(.49f),u-Y(.49f),u,v,Silver,41);
                if(high&&ribs&&i%2==0)Beam(p,u,.078f,Aluminium,41,4);
                if(i==0)Quad(p-Y(.49f),u-Y(.49f),u,p,Silver,41);
                if(i==n-1)Quad(v-Y(.49f),q-Y(.49f),q,v,Silver,41);
            }
        }
        // Repeated tilted roof lights and their shorter solid end housings.
        void Monitors(Vector3 start,Vector3 end,int n,float w,float l,float height)
        {
            Vector3 d=(end-start).normalized,r=Right(d);
            for(int i=0;i<n;i++){
                Vector3 o=Vector3.Lerp(start,end,(i+.5f)/n);
                foreach(int sign in Both){
                    Vector3 a=o-d*(l*.5f)+Y(height+1.95f),p=o-d*(l*.5f)+r*(w*.5f*sign)+Y(height);
                    Vector3 b=a+d*l,q=p+d*l;
                    if(sign==1)Quad(a,b,q,p,0x719298,18);
                    else Quad(p,q,b,a,0x819fa6,18);
                    Triangle(a,sign<0?p:a-Y(1.95f),sign<0?a-Y(1.95f):p,Zinc,41);
                    Triangle(b,sign<0?b-Y(1.95f):q,sign<0?q:b-Y(1.95f),Zinc,41);
                    if(!high)continue;
                    for(int j=0;j<5;j++)Beam(Vector3.Lerp(p,q,j*.25f),Vector3.Lerp(a,b,j*.25f),.088f,Pearl,41,4);
                    Beam(a,b,.097f,Pearl,41,5);
                    Girder(p+Y(.36f),q+Y(.36f),.45f,.62f,Pearl,41);
                }
            }
        }
        void Facade(Vector3 a,Vector3 b,float lo,float hi,int colour,float spacing)
        {
            Vector3 outDir=-Right(b-a);
            Quad(a+Y(lo),b+Y(lo),b+Y(hi),a+Y(hi),colour,18);
            if(!high)return;
            int n=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/spacing));
            for(int i=0;i<n;i++){
                Vector3 p=Vector3.Lerp(a,b,(i+.5f)/n)+outDir*.07f;
                Beam(p+Y(lo),p+Y(hi),.113f,Zinc,41,5);
            }
            Girder(a+Y((hi+lo)*.5f),b+Y((hi+lo)*.5f),.47f,.24f,Aluminium,41);
        }
        // A series of true reveals is cut between the outside face and the
        // glazing plane. All four edges of each panel meet its neighbours.
        void Perforated(Vector3 a,Vector3 b,float lo,float hi,int cols,int rows,int colour,float depth,bool open=false)
        {
            Vector3 d=(b-a).normalized,n=-Right(d);
            if(!high){
                Quad(a+Y(lo),b+Y(lo),b+Y(hi),a+Y(hi),colour,43);
                return;
            }
            if(!open){
                Vector3 p=a-n*depth,q=b-n*depth;
                Quad(p+Y(lo),q+Y(lo),q+Y(hi),p+Y(hi),Pane,18);
            }
            float w=(b-a).magnitude/(2*cols),h=(hi-lo)/(2*rows),r=Mathf.Min(w,h)*.49f;
            const int segments=8;
            for(int k=0;k<segments;k++){
                float f=k*Mathf.PI*2/segments,g=(k+1)*Mathf.PI*2/segments;
                float ca=Mathf.Cos(f),sa=Mathf.Sin(f),cb=Mathf.Cos(g),sb=Mathf.Sin(g);
                float caMax=Mathf.Max(Mathf.Abs(ca),Mathf.Abs(sa)),cbMax=Mathf.Max(Mathf.Abs(cb),Mathf.Abs(sb));
                Vector3 x=d*(w*ca/caMax)+Y(h*sa/caMax),y=d*(w*cb/cbMax)+Y(h*sb/cbMax);
                Vector3 p=d*(ca*r)+Y(sa*r),q=d*(cb*r)+Y(sb*r);
                for(int j=0;j<rows;j++)for(int i=0;i<cols;i++){
                    Vector3 o=a+d*((2*i+1)*w)+Y(lo+(2*j+1)*h);
                    Quad(o+p,o+x,o+y,o+q,colour,43);
                    Quad(o+p,o+q,o+q-n*depth,o+p-n*depth,0xa4a09a,43);
                    if(open)Quad(o+q-n*depth,o+y-n*depth,o+x-n*depth,o+p-n*depth,Chalk,43);
                }
            }
        }
        // Beads above the shallow Airside apertures are deliberately coarser
        // than the deep entrance screens to keep the pattern steady at range.
        void Portholes(Vector3 a,Vector3 b,float lo,float hi,int cols,int rows,float radius)
        {
            if(!high)return;
            Vector3 d=(b-a).normalized,n=-Right(d);
            for(int j=0;j<rows;j++)for(int i=0;i<cols;i++){
                Vector3 o=Vector3.Lerp(a,b,(i+.5f)/cols)+Y(lo+(hi-lo)*(j+.5f)/rows)+n*.071f;
                for(int k=0;k<8;k++){
                    float f=k*Mathf.PI*.25f,g=(k+1)*Mathf.PI*.25f;
                    Vector3 u=o+(d*Mathf.Cos(f)+Y(Mathf.Sin(f)))*radius;
                    Vector3 v=o+(d*Mathf.Cos(g)+Y(Mathf.Sin(g)))*radius;
                    Triangle(o,u,v,0x667173,18);
                }
            }
        }
        // Front vertices are laid out in the sign reader's own coordinates.
        // The face is attached to the slab with a shallow return on each side.
        void Sign(Plan[] shapes,Vector3 origin,Vector3 normal,float scale)
        {
            if(!high)return;
            Vector3 d=-Right(normal),e=normal*.19f;
            foreach(var p in shapes){
                Vector3[] v=new Vector3[p.Rim.Length/2];
                for(int i=0;i<v.Length;i++)v[i]=origin+d*(scale*p.Rim[i*2])+Y(scale*p.Rim[i*2+1]);
                for(int i=0;i<p.Top.Length;i+=3)
                    Triangle(v[p.Top[i]],v[p.Top[i+1]],v[p.Top[i+2]],Ink,42);
                int first=0;
                foreach(int end in p.End){
                    for(int i=first;i<end/2;i++){
                        Vector3 a=v[i],b=v[i+1==end/2?first:i+1];
                        Quad(a-e,b-e,b,a,0x263e59,42);
                    }
                    first=end/2;
                }
            }
        }
        // South apron to north curb. The serrated edge of the older terminal
        // is retained beneath a continuous series of arched roof frames.
        void One()
        {
            foreach(var p in Ground)Storey(p,-3.51f,5.12f,0x9d9d98,43,false,true);
            var shell=Gallery[0];
            // A clear through level opens below the east parking deck.
            Cap(Gallery[1],13.02f,Silver,41,true);
            Layer(Gallery[1],13.02f,13.84f,Porcelain,41);
            foreach(int s in Both){
                float z=104.64f+s*10.28f;
                Girder(A(129,z)+Y(13.22f),A(257,z)+Y(13.22f),.8f,.84f,Cloud,41);
                for(int j=0;j<9;j++){
                    Vector3 p=A(132+j*15.17f,z);
                    Girder(p-X1*.34f+Y(13.29f),p+X1*.34f+Y(13.29f),.73f,4.04f,Aluminium,41);
                }
            }
            Cap(shell,5.12f,Ledger,41,true);
            Storey(shell,5.12f,9.49f,0x31535b,18,true);
            Layer(shell,9.49f,10.07f,0xd8d9d5,41);
            if(high){
                StoreyBand(shell,5.12f,5.78f,Silver);
                StoreyBand(shell,9.12f,9.49f,Cloud);
            }
            // The relief along the curb is asymmetric. A folded panel is
            // broad from the road and opens to a slender dark reveal on foot.
            Vault(-474,-41,64.91f,21.03f,29);
            Vault(-41,119,54.15f,15.87f,11);
            Girder(A(-465,27)+Y(12.99f),A(-35,28.69f)+Y(12.99f),16.24f,3.14f,Silver,40);
            Monitors(A(-457,28.18f),A(-36,29.24f),18,8.24f,11.14f,13.04f);
            for(int j=0;j<9;j++){
                Vector3 o=A(-428+j*46,3.71f);
                Girder(o-X1*12.02f+Y(13.89f),o+X1*12.02f+Y(13.89f),12.33f,4.02f,Porcelain,40);
                Equipment(o-X1*11,o+X1*11,13.89f,2,5.17f);
            }
            // The angled western gate head narrows to covered boarding walks.
            Girder(A(-596,-21.48f)+Y(11.87f),A(-489,-21.48f)+Y(11.87f),12.47f,2.02f,Zinc,41);
            Monitors(A(-591,-21.48f),A(-496,-21.48f),6,7.11f,9.43f,11.87f);
            Girder(A(-462,12)+Y(14.43f),A(-433,12)+Y(14.43f),35.15f,4.5f,0xe1e4de,41);
            Equipment(A(-456,6),A(-442,18),14.43f,2,6.63f);
            // The eastern L-shaped glazed return is separated from the
            // processor by a deep apron for aircraft, open on the south.
            Girder(A(0,19)+Y(14.19f),A(292,19)+Y(14.19f),48.82f,4.43f,Porcelain,43);
            Girder(A(257,8)+Y(17.62f),A(321,8)+Y(17.62f),58.21f,7.63f,Silver,41);
            Girder(A(259,-21.47f)+Y(16.11f),A(321,-21.47f)+Y(16.11f),1.37f,4.74f,Pane,18);
            for(int i=0;i<3;i++){
                Vector3 o=A(9,3+i*14);
                Monitors(o,A(237,3+i*14),8,7.11f,19.41f,14.18f);
            }
            Equipment(A(268,-4),A(313,-4),17.62f,4,5.61f);
            Equipment(A(269,23),A(314,23),17.62f,4,6.01f);
            Girder(A(326,51.6f)+Y(12.3f),A(550,51.6f)+Y(12.3f),17.81f,2.45f,Silver,41);
            Monitors(A(339,51.6f),A(510,51.6f),10,9.67f,8.29f,12.29f);
            Arch(A(539,-58)+Y(10.09f),A(539,52)+Y(10.09f),16.55f,3.09f);
            Girder(A(523,-58.74f)+Y(14.37f),A(555,-58.74f)+Y(14.37f),3.84f,4.74f,Porcelain,41);
            Sign(OneName,A(539,-60.83f)+Y(10.66f),-Z1,1);
            // Individual glazed bays and white pier endplates turn into
            // the inner face of the east gate court.
            for(int i=0;i<9;i++){
                Vector3 o=A(340.2f+i*20.17f,39.14f);
                Girder(o-X1*8.15f+Y(11.98f),o+X1*8.15f+Y(11.98f),1.49f,6.03f,0x237879,18);
                Girder(o-X1*8.91f+Y(12.42f),o+X1*8.91f+Y(12.42f),2.26f,.48f,Cloud,41);
                if(!high)continue;
                for(int k=0;k<5;k++){
                    Vector3 p=o+X1*((k-2)*3.94f)-Z1*.8f;
                    Beam(p+Y(5.93f),p+Y(12.2f),.151f,Pearl,41,4);
                }
            }
            // Recessed frontage set above the international transfer loop.
            Girder(A(127,83)+Y(15.66f),A(253,83)+Y(15.66f),24.42f,5.68f,Pane,18);
            Girder(A(127,83)+Y(16.88f),A(253,83)+Y(16.88f),26.21f,1.31f,Porcelain,41);
            Equipment(A(132,83),A(248,83),16.88f,9,5.48f);
            if(!high)return;
            foreach(int j in new[]{-412,-321,-218,-127,-29,55,138,216}){
                Vector3 p=A(j,j<0?-13.13f:-23.46f);
                Girder(p-X1*6.34f+Y(13.17f),p+X1*6.34f+Y(13.17f),5.18f,3.28f,Chalk,43);
                Girder(p-X1*4.71f+Y(12.56f),p+X1*4.71f+Y(12.56f),5.62f,1.94f,Slate,40);
            }
        }
        const int Ledger=0x838a8e;
        static Vector3 Curve(float x,float z,float r,float t)
        {
            return A(x,z+r*t)+Y(11.17f+(1-t*t)*r*.362f);
        }
        void Vault(float x1,float x2,float z,float r,int bays)
        {
            Arch(A(x1,z)+Y(11.17f),A(x2,z)+Y(11.17f),r,r*.362f,Crown,false);
            Girder(A(x1,z-r*.69f)+Y(11.96f),A(x2,z-r*.69f)+Y(11.96f),r*.27f,2.21f,Aluminium,41);
            Girder(A(x1,z+r*.4f)+Y(13.17f),A(x2,z+r*.4f)+Y(13.17f),r*.22f,3.39f,Graphite,18);
            int n=high?12:6;
            for(int j=0;j<=bays;j+=high?1:2){
                float x=x1+(x2-x1)*j/bays;
                for(int i=0;i<n;i++){
                    float a=-1+2f*i/n,b=-1+2f*(i+1)/n;
                    Vector3 p=Curve(x,z,r,a),q=Curve(x,z,r,b);
                    if(!high){
                        Vector3 u=p+Y(.39f),v=q+Y(.39f);
                        Quad(u-X1*.61f,v-X1*.61f,v+X1*.61f,u+X1*.61f,Aluminium,41);
                        continue;
                    }
                    Beam(p+Y(.45f),q+Y(.45f),.36f,0x87a3a0,41,6);
                    Beam(p-Y(.49f),q-Y(.49f),.24f,Silver,41,5);
                    Beam(p+Y(.43f),q-Y(.43f),.118f,Ledger,41,4);
                }
                Vector3 v0=A(x,z+r*.45f),v1=A(x,z+r*.94f);
                Beam(v0+Y(9.81f),v1+Y(11.19f),.37f,Silver,41,6);
                if(high){
                    Beam(v0+Y(10.9f),v1+Y(11.85f),.19f,Ledger,41,5);
                    Beam(v0+Y(9.93f),v0+Z1*(r*.31f)+Y(13.42f),.24f,Ledger,41,5);
                }
            }
            if(!high)return;
            for(int j=0;j<bays*4;j++){
                Vector3 p=A(x1+j*(x2-x1)/(4*bays),z+r*.65f)+Y(5.21f);
                Vector3 q=p+X1*(x2-x1)/(4*bays);
                Quad(p,q,q+Y(5.98f),p+Y(5.98f)+Z1*.84f,Pearl,41);
                Triangle(p+Y(5.98f),p,p+Y(5.98f)+Z1*.84f,Ledger,41);
            }
        }
        // Parking garage, the landside hotels, bus station and the two
        // independent circulation bridges on either side of the Aerotrén stop.
        void City()
        {
            for(int i=0;i<5;i++){
                var p=Rooms[i];
                float h=5.12f;
                int n=i==0?4:i==1?7:i==4?6:2;
                float step=i==0?2.97f:i==1||i==4?3.54f:3.28f;
                int tint=i==1?0xa98472:i==4?0xbfbab2:0xd9d6cf;
                if(high){
                    for(int j=0;j<n;j++){
                        Storey(p,h,h+step*.66f,i==0?0x5d605e:i==1?0x414748:0x425460,18);
                        Storey(p,h+step*.66f,h+step,tint,43);
                        h+=step;
                    }
                    int start=0;
                    foreach(int last in p.End){
                        for(int j=start;j<last;j+=2){
                            Vector3 a=At(p.Rim,j),b=At(p.Rim,j+2==last?start:j+2);
                            float len=(b-a).magnitude;
                            Vector3 bay=(b-a).normalized;
                            int bays=Mathf.RoundToInt(len/(i==0?8.33f:4.37f));
                            for(int k=0;k<bays;k++){
                                Vector3 x=Vector3.Lerp(a,b,(k+.5f)/bays)-Right(b-a)*.12f;
                                Girder(x-bay*.37f+Y(h+.21f),x+bay*.37f+Y(h+.21f),.62f,h-4.98f,tint,43);
                            }
                        }
                        start=last;
                    }
                }else{
                    h+=n*step;
                    Storey(p,5.12f,h-2.63f,tint,43);
                    Storey(p,h-2.63f,h,Slate,18);
                }
                Layer(p,h,h+.41f,i==0?0x817b72:Porcelain,41);
                if(high)StoreyBand(p,h+.29f,h+.94f,Pearl);
            }
            Vector3 d=(A(-350,116)-A(-462,168)).normalized,r=Right(d);
            for(int j=0;j<2;j++){
                Vector3 p=A(-464,174)+r*(j==0?-11.5f:11.5f),q=p+d*124;
                Girder(p+Y(17.63f),q+Y(17.63f),8.11f,.35f,Ledger,43);
                foreach(int k in Both)Girder(p+r*(k*4.12f)+Y(18.29f),q+r*(k*4.12f)+Y(18.29f),.43f,.93f,Concrete,43);
            }
            Equipment(A(-288,185),A(-244,151),30.32f,5,6.14f);
            Equipment(A(70,156),A(132,154),26.79f,6,6.21f);
            Girder(A(71,163)+Y(30.52f),A(106,185)+Y(30.52f),14.33f,4.06f,Chalk,43);
            Cap(Rooms[6],8.57f,Seam,41,true);
            Layer(Rooms[6],8.57f,9.36f,Pearl,41);
            Cap(Rooms[7],8.23f,Seam,41,true);
            Layer(Rooms[7],8.23f,9.05f,Silver,41);
            for(int i=8;i<10;i++){
                Storey(Rooms[i],5.12f,7.77f,Pane,18,true);
                Layer(Rooms[i],7.77f,8.43f,Silver,41);
            }
            // Paired approaches enter a recessed, open upper circulation court.
            // Hold the high portion over both slip roads, then return to grade.
            Girder(A(129.26f,104.64f)+Y(8.055f),A(257,104.64f)+Y(8.055f),20.37f,1.09f,Apron,43);
            foreach(int k in Both){
                Vector3 a=A(257,104.25f+k*4.94f)+Y(8.05f);
                Vector3 b=A(378.4f,104.65f+k*4.43f)+Y(.071f);
                Vector3 dir=b-a;
                Vector3 u=a+dir*(47/121.4f)+Y(7.979f*47/121.4f);
                Vector3 v=a+dir*(80/121.4f)+Y(7.979f*80/121.4f-2.3f);
                var ramp=new[]{a,u,v,b};
                for(int j=0;j<3;j++){
                    Vector3 start=ramp[j],end=ramp[j+1];
                    Girder(start,end,6.14f,.71f,0x7a7975,43);
                    foreach(int s in Both){
                        Vector3 offset=Z1*(s*2.93f);
                        Girder(start+offset+Y(.97f),end+offset+Y(.97f),.34f,1.17f,Pearl,43);
                        if(high)Girder(start+offset*.81f+Y(.027f),end+offset*.81f+Y(.027f),.145f,.06f,Cloud,42);
                    }
                    if(j==0){
                        Vector3 post=end-Y(8.05f);
                        Girder(post-X1*.84f+Y(7.31f),post+X1*.84f+Y(7.31f),2.12f,10.76f,Concrete,43);
                        Girder(post-X1*1.04f+Y(7.24f),post+X1*1.04f+Y(7.24f),6.6f,.87f,Concrete,43);
                    }
                }
            }
        }
        // The original two trussed gate wings meet at the passenger processor.
        // Dedo L has its own lower boarding level and seven recessed stops.
        void Wings()
        {
            foreach(var p in SouthBase)Storey(p,-3.36f,5.19f,0xaaa69e,43,false,true);
            Plan main=Plots[1];
            Cap(main,5.19f,Ledger,41,true);
            Storey(main,5.19f,7.04f,Porcelain,43);
            foreach(var p in WingsOpen)Storey(p,7.04f,14.38f,0x425a60,18,true);
            Cap(main,14.38f,Ledger,41,true);
            Storey(main,14.38f,17.41f,Porcelain,43);
            Layer(main,17.41f,18.13f,0xd7d7d3,41);
            if(high)foreach(var p in WingsOpen)StoreyBand(p,8.27f,8.71f,Porcelain);
            // East-west and northwest arms have separate continuous roof lights.
            GateLight(B(-210,-22.3f),B(19,-22.3f),10.89f,21);
            GateLight(B(-139.02f,267),B(58.45f,157.75f),11.03f,20);
            Girder(B(47,-42)+Y(21.24f),B(47,151)+Y(21.24f),56.83f,3.3f,Chalk,43);
            GateLight(B(46.41f,-36),B(46.41f,147),13.92f,16,21.22f);
            for(int i=0;i<11;i++){
                Vector3 p=B(83.6f,-37.29f+i*17.63f);
                Girder(p-Z2*6.35f+Y(23.17f),p+Z2*6.35f+Y(23.17f),15.83f,5.24f,Pearl,41);
                if(high)Girder(p-Z2*6.49f+Y(22.46f)+X2*7.74f,p+Z2*6.49f+Y(22.46f)+X2*7.74f,1.15f,2.59f,Ledger,40);
            }
            // Two rows of recessed round windows in the off-white fascia.
            Portholes(B(-199.9f,.57f),B(-.8f,.1f),14.61f,17.12f,79,2,.337f);
            Portholes(B(-7.2f,-46.1f),B(-243.1f,-47.58f),14.61f,17.12f,94,2,.337f);
            // The older extension has its own notched apron footprint.
            var path=Plots[2];
            Cap(path,5.19f,Seam,41,true);
            Storey(path,5.19f,8.94f,Pane,18,true);
            Layer(path,8.94f,9.61f,Silver,41);
            if(high)StoreyBand(path,8.64f,9.3f,Cloud);
            Vector3 x=B(-268,-219.6f),y=B(-52,-226.5f);
            Girder(x+Y(10.45f),y+Y(10.45f),8.22f,1.27f,Pearl,41);
            Equipment(x,y,10.48f,17,3.66f);
            Girder(B(-10,-198)+Y(11.56f),B(-1,-47)+Y(11.56f),9.11f,2.56f,Cloud,41);
            Monitors(B(-8.64f,-182),B(-2.41f,-64),8,7.4f,8,11.57f);
            Girder(B(-7,-205)+Y(14.12f),B(2,-151)+Y(14.12f),17.62f,4.66f,Porcelain,43);
            Girder(B(-7,-205)+Y(13.12f),B(2,-151)+Y(13.12f),17.75f,1.93f,Pane,18);
            // Road-facing section of the diagonal service spine at the back
            // of the hotel and the shorter glazed gate hall beside it.
            Storey(Annex[0],5.19f,14.8f,0x45626b,18,true);
            Layer(Annex[0],14.8f,17.72f,Porcelain,43);
            Monitors(B(85,184),B(256,92),17,11.9f,6.74f,17.72f);
            Equipment(B(99,179),B(258,95),17.76f,12,3.74f);
            if(!high)return;
            Equipment(B(21,-39),B(21,149),21.33f,15,5.81f);
            foreach(int k in Both){
                for(int j=0;j<13;j++){
                    float t=j/12f;
                    Vector3 p=Vector3.Lerp(B(-197,-22.76f),B(-10,-22.76f),t)+Z2*(22.37f*k);
                    Girder(p-X2*.54f+Y(17.19f),p+X2*.54f+Y(17.19f),1.77f,11.94f,Chalk,43);
                }
            }
        }
        void GateLight(Vector3 a,Vector3 b,float half,int bays,float y=18.14f)
        {
            Vector3 u=(b-a).normalized,r=Right(u);
            Girder(a+Y(y+.49f),b+Y(y+.49f),half*2+.8f,.64f,Aluminium,41);
            Girder(a+Y(y+.83f),b+Y(y+.83f),half*2,.43f,0x8fa7a9,18);
            foreach(int s in Both){
                Vector3 side=r*(s*half)+Y(y+1.06f);
                Girder(a+side,b+side,.44f,.53f,Pearl,41);
            }
            if(!high)return;
            for(int j=0;j<bays;j++){
                Vector3 p=Vector3.Lerp(a,b,(j+.5f)/bays);
                Girder(p-r*half+Y(y+1.47f),p+r*half+Y(y+1.47f),.58f,.79f,Porcelain,41);
                foreach(int k in Both){
                    Vector3 q=p+r*k*(half+4.12f);
                    Girder(q-u*.63f+Y(y+1.02f),q+u*.63f+Y(y+1.02f),5.19f,1.11f,Silver,41);
                }
            }
            for(int i=0;i<3;i++){
                Vector3 p=r*half*((i-1)*.5f)+Y(y+.92f);
                Beam(a+p,b+p,.08f,Pearl,41,5);
            }
        }
        // The 65 m roof opening and the smaller surveyed garden are distinct.
        // Arrivals remain at grade while the lane above circles the court.
        void Patio()
        {
            Plan roof=PatioPlan[0];
            foreach(var p in Lower){
                Storey(p,-3.12f,6.89f,Chalk,43,false,true);
                Storey(p,6.89f,15.36f,Aqua,18,true);
            }
            Cap(roof,15.36f,0xb5b5ae,43,true);
            Storey(roof,15.36f,20.63f,Porcelain,43);
            for(int i=0;i<3;i++){
                float h=20.63f+i*4.69f;
                Storey(roof,h,h+3.8f,0x45616a,18,false);
                Storey(roof,h+3.8f,h+4.69f,Porcelain,43);
            }
            Layer(roof,34.7f,37,Cloud,41);
            // Blue lettering reads from the southern approach. Its projection
            // is deliberately clear of the setback in the registered footprint.
            Vector3 a=B(121.34f,-50.01f),b=B(232.12f,-51.57f);
            Girder(a+Y(32.12f),b+Y(32.12f),3.57f,16.78f,Pearl,43);
            Vector3 c=(a+b)*.5f;
            Vector3 outDir=Right(b-a);
            Sign(TwoName,c+outDir*1.946f+Y(21.61f),outDir,1);
            // Central support and the end jambs frame two open approach spans.
            foreach(float x in new[]{121.53f,162.41f,222.83f}){
                Vector3 v=B(x,-48.45f);
                Girder(v-Z2*4.11f+Y(16.53f),v+Z2*4.11f+Y(16.53f),x==162.41f?3.07f:2.68f,19.56f,Chalk,43);
            }
            // Rows of apertures flank the sign and the main portal.
            Perforated(B(121.86f,-53.58f),B(105.36f,-53.58f),1.01f,34.3f,7,15,Porcelain,.25f);
            Perforated(B(104.8f,-53.62f),B(70.33f,-54.01f),3.41f,17.84f,15,7,Pearl,.27f);
            Girder(B(109,-42)+Y(26.51f),B(109,64)+Y(26.51f),7.44f,7.01f,Porcelain,43);
            // The roof is a walkable annulus around the hotel courtyard.
            Vector3 centre=B(165.1375f,14.0164f);
            int n=high?80:32;
            for(int j=0;j<n;j++){
                float f=j*2*Mathf.PI/n,g=(j+1)*2*Mathf.PI/n;
                Vector3 p=Pt(Mathf.Cos(f),Mathf.Sin(f)),q=Pt(Mathf.Cos(g),Mathf.Sin(g));
                Vector3 x=centre+p*32.49f,y=centre+q*32.49f;
                Quad(x+Y(37.31f),y+Y(37.31f),centre+q*40.42f+Y(37.31f),centre+p*40.42f+Y(37.31f),0xd0c9bd,43);
                Quad(y+Y(37),x+Y(37),x+Y(37.31f),y+Y(37.31f),Porcelain,43);
                if(high){
                    Beam(x+Y(20.57f),x+Y(34.92f),.31f,Porcelain,43,6);
                    Beam(x+Y(37.28f),x+Y(38.43f),.07f,Aluminium,41,4);
                    Beam(x+Y(38.42f),y+Y(38.42f),.081f,Aluminium,41,5);
                }
            }
            foreach(int k in Both){
                Vector3 u=centre+X2*(k*50.88f);
                foreach(int s in Both){
                    Vector3 v=u+Z2*(s*37.42f);
                    Girder(v-Z2*12.7f+Y(37.73f),v+Z2*12.7f+Y(37.73f),12.35f,.82f,0x7d9398,18);
                    if(!high)continue;
                    for(int j=0;j<7;j++){
                        Vector3 r=v+Z2*((j-3)*3.84f);
                        Beam(r-X2*6.2f+Y(37.81f),r+X2*6.2f+Y(37.81f),.14f,Silver,41,5);
                    }
                }
            }
            if(high){
                for(int k=0;k<25;k++){
                    Vector3 v=Vector3.Lerp(B(232.76f,-49.99f),B(231.46f,86.22f),(k+.5f)/25);
                    Beam(v+Y(20.46f),v+Y(34.88f),.33f,Porcelain,43,5);
                }
                Equipment(B(125,106),B(164,86),37.07f,5,6.21f);
            }
            Parking();
            DriveLoop();
            Bus();
        }
        public static RoadFloor BridgeFloor(Vector2 origin)
        {
            var deck=new RoadFloor.Deck();
            deck.Span(A(129.26f,104.64f),A(257,104.64f),20.37f);
            foreach(int k in Both)
                deck.Span(A(257,104.25f+k*4.94f),A(378.4f,104.65f+k*4.43f),6.14f);
            // The T2 path is already surveyed in the T1 east/north frame.
            var path=Drive[0];
            for(int i=2;i<path.Length;i+=2){
                var a=At(path,i-2);var b=At(path,i);
                var u=Side(path,i-2)*5.08f;var v=Side(path,i)*5.08f;
                deck.Quad(a-u,b-v,b+v,a+u);
            }
            deck.Span(At(path,0),B(167.9232f,-125.5295f),10.16f);
            deck.Span(At(path,path.Length-2),B(217.9895f,-124.3621f),10.16f);
            return deck.Build(origin);
        }
        void DriveLoop()
        {
            var path=Drive[0];
            Course(path,10.16f,6.52f,7.5f,0x767777,43,true,true);
            foreach(int s in Both){
                Course(path,.49f,7.46f,8.51f,Chalk,43,true,false,s*4.79f);
                if(high)Course(path,.141f,7.5f,7.55f,Pearl,41,true,false,s*3.84f);
                int j=s<0?0:path.Length-2;
                Vector3 p=At(path,j),q=s<0?B(167.9232f,-125.5295f):B(217.9895f,-124.3621f);
                Vector3 side=Right(q-p);
                Girder(p+Y(7.5f),q+Y(.071f),10.16f,.98f,0x767777,43);
                foreach(int k in Both){
                    Vector3 v=side*(4.79f*k);
                    Girder(p+v+Y(8.51f),q+v+Y(.94f),.49f,1.07f,Chalk,43);
                }
            }
            var posts=Curb[0];
            for(int i=0;i<posts.Length;i+=2){
                Vector3 v=At(posts,i);
                Drum(high?12:6,.68f,.68f,-3.13f,5.53f,Chalk,43,v.x,v.z);
                Drum(high?12:6,.68f,1.91f,5.53f,6.64f,Chalk,43,v.x,v.z);
            }
        }
        void Parking()
        {
            Plan p=Annex[1];
            if(high)for(int i=0;i<5;i++){
                float y=5.19f+i*3.24f;
                Storey(p,y,y+2.54f,0xb8bab5,43);
                Storey(p,y+2.54f,y+3.24f,Porcelain,43);
            }else Storey(p,5.19f,21.39f,0xc8c8c2,43);
            Layer(p,21.39f,22,Pearl,43);
            for(int i=0;i<Ramps.Length;i++){
                var plan=Ramps[i];
                float h=i==2?22:27;
                Storey(plan,-3.4f,h-.71f,Porcelain,43);
                Layer(plan,h-.71f,h,Chalk,43);
                if(high){
                    StoreyBand(plan,h-.59f,h+.43f,Cloud);
                    for(int j=0;j<plan.End[0];j+=2){
                        Vector3 a=At(plan.Rim,j),b=At(plan.Rim,j+2==plan.End[0]?0:j+2);
                        Portholes(a,b,2,h-2,Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/1.5f)),12,.283f);
                    }
                }
            }
            for(int j=0;j<5;j++){
                Vector3 v=B(245+j*18,0);
                Girder(v-Z2*39+Y(22.67f),v+Z2*(48-6*j)+Y(22.67f),7.41f,.82f,Ledger,43);
                if(!high)continue;
                foreach(int sign in Both){
                    Vector3 u=v+X2*(sign*3.65f);
                    Girder(u-Z2*39+Y(23.35f),u+Z2*(48-6*j)+Y(23.35f),.51f,1.46f,Porcelain,43);
                }
            }
            Perforated(B(336,-53.12f),B(232.84f,-51.1f),1.21f,21.73f,39,8,Cloud,.21f);
        }
        void Bus()
        {
            for(int i=2;i<5;i++){
                Storey(Annex[i],5.19f,8.87f,Night,18,true);
                Layer(Annex[i],8.87f,10.12f,i==3?0x9e6a62:Chalk,41);
            }
            var p=PatioPlan[2];
            Cap(p,5.64f,Seam,41,true);
            Storey(p,5.64f,12.74f,Pearl,43);
            Layer(p,12.74f,13.18f,Porcelain,43);
            if(high){
                Vector3 o=B(76.84f,-149.32f);
                for(int i=0;i<20;i++){
                    Vector3 v=o+Pt(Mathf.Cos(i*Mathf.PI*.1f),Mathf.Sin(i*Mathf.PI*.1f))*42.04f;
                    Beam(v-Y(1.8f),v+Y(5.93f),.39f,Concrete,43,6);
                }
                Equipment(B(64,-142),B(87,-154),10.12f,3,5.18f);
            }
        }
        // The separate 32 m apron tower has a slot between its concrete
        // legs. The glass control room sits on a perforated bridge.
        void ApronTower()
        {
            Vector3 o=B(-340.47f,-169.42f);
            Vector3 x=Pt(.959f,.283f).normalized,z=-Right(x);
            for(int i=5;i<=6;i++){
                Storey(Annex[i],5.19f,6.36f,Pane,18);
                Layer(Annex[i],6.36f,7.31f,Porcelain,43);
            }
            foreach(int s in Both){
                Vector3 p=o+x*(s*4.06f);
                Vector3 a=p-x*.94f-z*3.56f,b=a+z*7.12f,c=b+x*1.88f,d=a+x*1.88f;
                Perforated(a,b,-.1f,20.97f,6,18,Porcelain,.18f);
                Perforated(c,d,-.1f,20.97f,6,18,Porcelain,.18f);
                Girder(a+Y(21),d+Y(21),.46f,24.12f,Chalk,43);
                Girder(b+Y(21),c+Y(21),.46f,24.12f,Chalk,43);
                Girder(p-z*3.59f+Y(.06f),p+z*3.59f+Y(.06f),1.86f,3.24f,Chalk,43);
            }
            Girder(o-z*5.01f+Y(21.33f),o+z*5.01f+Y(21.33f),9.99f,.63f,Chalk,43);
            for(int j=0;j<4;j++){
                Vector3 a=o-x*5+z*5,b=o+x*5+z*5;
                Perforated(a,b,21.31f,27.64f,9,6,Porcelain,.21f);
                Vector3 t=x;x=z;z=-t;
            }
            Girder(o-z*5.11f+Y(27.97f),o+z*5.11f+Y(27.97f),10.24f,.48f,Chalk,43);
            float angle=Mathf.Atan2(x.z,x.x);
            Loft(Rect(8.72f,8.72f,27.97f,o.x,o.z,angle),Rect(11.11f,11.11f,31.14f,o.x,o.z,angle),0x21424b,18);
            Box(11.61f,11.61f,31.14f,32,0x5d7176,41,o.x,o.z,angle);
            if(high)for(int i=0;i<4;i++){
                for(int j=-2;j<=2;j++){
                    Beam(o+z*4.41f+x*(2.18f*j)+Y(27.94f),o+z*5.59f+x*(2.79f*j)+Y(31.21f),j%2==0?.126f:.071f,Ledger,41,5);
                }
                Beam(o+z*5+x*5+Y(32),o+z*5+x*5+Y(i%2==0?34.09f:33.18f),.063f,Seam,41,6);
                Vector3 t=x;x=z;z=-t;
            }
        }
        // SENEAM uses the separate mapped tower site between the aprons.
        // This is the five-sided, louvred tower, distinct from the open frame at T2.
        void Tower()
        {
            foreach(var p in Control){
                Storey(p,-3.14f,3.52f,0xb1aba2,43,false,true);
                Storey(p,3.52f,4.79f,Pane,18,true);
                Layer(p,4.79f,5.81f,Chalk,43);
            }
            Equipment(Pt(12,-29),Pt(48,-12),5.81f,5,5.34f);
            Drum(5,4.03f,4.03f,-3.11f,23.16f,Slate,40);
            for(int i=0;i<3;i++){
                float a=i*Mathf.PI*2/3+.3f;
                Box(5.18f,3.51f,-3.11f,23.38f,0x565958,40,2.56f*Mathf.Cos(a),2.56f*Mathf.Sin(a),a);
            }
            Drum(5,4.48f,7.43f,23.16f,24.79f,Chalk,43);
            Drum(5,7.43f,8.12f,24.79f,28.57f,0xa1a09d,40);
            Drum(5,8.12f,8.33f,28.57f,29.93f,0x3d4446,18);
            Drum(5,8.33f,8.56f,29.93f,31.46f,Ledger,40);
            Drum(5,6.94f,8.36f,31.46f,35.82f,0x25373d,18);
            Drum(5,8.7f,7.74f,35.82f,37,Silver,41);
            if(!high)return;
            for(int i=0;i<5;i++){
                float a=2*i*Mathf.PI/5,b=2*(i+1)*Mathf.PI/5;
                Vector3 p=Pt(Mathf.Cos(a),Mathf.Sin(a)),q=Pt(Mathf.Cos(b),Mathf.Sin(b));
                for(int j=0;j<5;j++){
                    Vector3 v=Vector3.Lerp(p,q,j/5f);
                    Beam(v*6.96f+Y(31.39f),v*8.43f+Y(35.94f),.112f,Steel,41,5);
                    Beam(v*7.57f+Y(24.66f),v*8.62f+Y(31.49f),.086f,Zinc,41,5);
                }
                for(int j=0;j<14;j++){
                    float h=24.97f+.27f*j,r=7.58f+.046f*j;
                    Girder(p*r+Y(h),q*r+Y(h),.18f,.106f,Silver,41);
                }
                Beam(p*5.4f+Y(36.91f),p*5.4f+Y(38.69f+.58f*(i%3)),.065f,Aluminium,41,6);
            }
            Beam(Y(36.95f),Y(41.38f),.089f,Silver,41,7);
            Drum(8,.19f,.14f,41.36f,41.61f,0x9f4b3a,42);
        }
        void Transit(bool two)
        {
            int route=two?1:0;
            float top=two?8.32f:15.34f;
            var path=Lines[route];
            Course(path,4.6f,top-.87f,top,0x8f8983,43,true,true);
            Course(path,2.31f,top-1.43f,top-.82f,Ledger,41,false,true);
            foreach(int sign in Both){
                if(high){
                    Course(path,.27f,top,top+.13f,Silver,41,true,false,sign*.84f);
                    Course(path,.16f,top-.13f,top+.84f,Silver,41,true,false,sign*2.19f);
                }
                for(int i=2;i<path.Length;i+=2){
                    Vector3 a=At(path,i-2),b=At(path,i);
                    Vector3 p=a+Side(path,i-2)*(sign*2.08f),q=b+Side(path,i)*(sign*2.08f);
                    if(!high)continue;
                    Beam(p+Y(top-2.08f),q+Y(top-2.08f),.139f,Ledger,41,5);
                    int n=Mathf.CeilToInt((b-a).magnitude/4.26f);
                    for(int j=0;j<n;j++){
                        Vector3 x=Vector3.Lerp(p,q,j/(float)n),y=Vector3.Lerp(p,q,(j+1f)/n);
                        Beam(x+Y(top-(j%2==0?2.08f:.59f)),y+Y(top-(j%2==0?.59f:2.08f)),.096f,Aluminium,41,4);
                    }
                }
            }
            var bent=Bents[route];
            for(int j=0;j<bent.Length;j+=4){
                Vector3 p=At(bent,j),r=Right(At(bent,j+2)-p);
                Beam(p-Y(2.41f),p+Y(top-1.41f),.85f,Concrete,43,high?10:6);
                Girder(p-r*2.52f+Y(top-.87f),p+r*2.52f+Y(top-.87f),2.11f,1.48f,Chalk,43);
                if(!high)continue;
                foreach(int k in Both){
                    Beam(p+Y(top-4.58f),p+r*2.13f*k+Y(top-1.56f),.36f,Chalk,43,6);
                }
            }
            Vector3 x0=two?B(34.7f,-56):A(-137,106.85f);
            Vector3 x1=two?B(34.7f,-115.4f):A(-78.31f,106.98f);
            Vector3 normal=two?X2:Z1;
            Girder(x0+Y(top+.13f),x1+Y(top+.13f),7.19f,1.94f,Concrete,43);
            Girder(x0+normal*3.47f+Y(top+5.16f),x1+normal*3.47f+Y(top+5.16f),.49f,5.11f,0x456676,18);
            x0-=normal*4.04f;x1-=normal*4.04f;
            Girder(x0+Y(top+6.78f),x1+Y(top+6.78f),19.64f,.76f,Porcelain,41);
            int count=high?10:4;
            for(int i=0;i<=count;i++){
                Vector3 x=Vector3.Lerp(x0,x1,i/(float)count);
                foreach(int k in Both){
                    Vector3 v=x+normal*(k*8.94f);
                    Beam(v+Y(top-2.27f),v+Y(top+6.25f),.169f,Silver,41,6);
                }
                if(!high)continue;
                Beam(x-normal*9.62f+Y(top+5.14f),x+normal*9.62f+Y(top+5.14f),.119f,Pearl,41,5);
                for(int j=-3;j<3;j++){
                    Vector3 v=x+normal*(j*3.11f);
                    Beam(v+Y(top+(j%2==0?5.14f:6.23f)),v+normal*3.11f+Y(top+(j%2==0?6.23f:5.14f)),.096f,Pearl,41,4);
                }
            }
            foreach(var walk in (two?Cross:Walks)){
                float y=two?12.64f:10.56f;
                Course(walk,4.34f,y-4.31f,y-.58f,Pane,18,false,true);
                Course(walk,4.92f,y-.58f,y,Pearl,41,true);
                if(!high)continue;
                Course(walk,4.52f,y-4.41f,y-3.74f,Silver,41);
                for(int i=2;i<walk.Length;i+=2){
                    Vector3 a=At(walk,i-2),b=At(walk,i);
                    int n=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/5.5f));
                    for(int j=0;j<n;j++)foreach(int k in Both){
                        Vector3 u=Vector3.Lerp(a,b,j/(float)n)+Right(b-a)*2.18f*k,v=Vector3.Lerp(a,b,(j+1f)/n)+Right(b-a)*2.18f*k;
                        Beam(u+Y(y-3.82f),u+Y(y-.51f),.112f,Pearl,41,5);
                        if(j%2==1)Beam(u+Y(y-3.82f),v+Y(y-.51f),.076f,Aluminium,41,4);
                    }
                }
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
        void Boarding(bool two=false)
        {
            foreach(var path in (two?SouthStems:Fixed)){
                Vector3 p=At(path,path.Length-2);
                for(int i=2;i<path.Length;i+=2){
                    Vector3 a=At(path,i-2),b=At(path,i),u=(b-a).normalized;
                    if(!high){DistantSpan(a-u+Y(9.91f),b+u+Y(9.91f),4.56f,4.25f,false);continue;}
                    Girder(a+Y(10.23f)-u*.2f,b+Y(10.23f)+u*.2f,4.8f,4.57f,Pane,18);
                    Girder(a+Y(10.62f)-u*.25f,b+Y(10.62f)+u*.25f,5.24f,.61f,Pearl,41);
                    Girder(a+Y(6.41f)-u*.25f,b+Y(6.41f)+u*.25f,5.11f,.86f,Aluminium,41);
                    int n=Mathf.CeilToInt((b-a).magnitude/3.88f);
                    for(int j=0;j<n;j++){
                        Vector3 v=Vector3.Lerp(a,b,(j+.5f)/n);
                        foreach(int k in Both){
                            Vector3 x=v+Right(u)*2.41f*k;
                            Beam(x+Y(6.34f),x+Y(10.18f),.092f,Zinc,41,4);
                        }
                        if(n>7&&j%6==3)Beam(v-Y(2),v+Y(6),.66f,Concrete,43,6);
                    }
                }
                if(!high)continue;
                Drum(8,1.05f,1.05f,-2.1f,5.93f,Concrete,43,p.x,p.z);
                Drum(12,2.71f,2.71f,5.71f,10.25f,Seam,40,p.x,p.z);
                Drum(12,2.82f,2.78f,10.25f,10.77f,Pearl,41,p.x,p.z);
            }
            foreach(var path in (two?SouthArms:Arms)){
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
                    Beam(p+Y(.47f),p+Y(5.44f),.24f,Seam,41,6);
                    Box(1.41f,.73f,-.13f,1.21f,Night,42,p.x,p.z,Mathf.Atan2(dir.z,dir.x));
                }
            }
        }
        public static bool Covers(float east,float north)
        {
            if(east>1224&&east<1332&&north> -551&&north< -460){
                east-=TowerX;north-=TowerZ;
                if(east*east+north*north<62.5f)return true;
                foreach(var p in Control)if(p.Has(east,north))return true;
                return false;
            }
            if(east< -700||east>775||north< -1832||north>414)return false;
            bool two=north< -710;
            if(two){
                if(Plots[1].Has(east,north)||Plots[2].Has(east,north))return true;
                foreach(var p in Annex)if(p.Has(east,north))return true;
                foreach(var p in PatioPlan)if(p.Has(east,north))return true;
                foreach(var p in Ramps)if(p.Has(east,north))return true;
            }else{
                if(Plots[0].Has(east,north))return true;
                foreach(var p in Rooms)if(p.Has(east,north))return true;
            }
            foreach(var p in (two?Cross:Walks))if(NearPath(p,east,north,2.62f))return true;
            if(NearPath(Lines[two?1:0],east,north,2.5f))return true;
            foreach(var p in (two?SouthStems:Fixed))if(NearPath(p,east,north,3.04f))return true;
            foreach(var p in (two?SouthArms:Arms))if(NearPath(p,east,north,2.27f))return true;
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
        static readonly float[][] Fixed={
            new float[]{507.74f,230.40f,509.70f,229.87f,511.54f,229.90f},
            new float[]{-452.14f,-283.16f,-452.89f,-281.89f,-454.16f,-280.57f},
            new float[]{-487.23f,-303.76f,-487.97f,-302.51f,-489.31f,-301.25f},
            new float[]{-498.82f,-310.57f,-499.56f,-309.32f,-501.38f,-309.03f},
            new float[]{-507.57f,-316.11f,-508.80f,-316.83f,-510.36f,-317.80f},
            new float[]{-501.85f,-325.84f,-503.07f,-326.56f,-503.39f,-328.37f},
            new float[]{-496.96f,-326.07f,-496.21f,-327.34f,-495.26f,-328.91f},
            new float[]{-478.39f,-315.17f,-477.65f,-316.43f,-476.74f,-318.02f},
            new float[]{-445.41f,-295.81f,-444.69f,-297.05f,-443.72f,-298.61f},
            new float[]{-395.13f,-322.09f,-394.38f,-323.33f,-393.48f,-324.63f},
            new float[]{-399.87f,-266.98f,-399.11f,-268.25f,-398.12f,-269.79f},
            new float[]{-341.78f,-232.12f,-341.06f,-233.34f,-340.13f,-234.93f},
            new float[]{-290.57f,-201.82f,-289.85f,-203.04f,-288.97f,-204.66f},
            new float[]{-246.38f,-164.10f,-245.66f,-165.34f,-244.72f,-166.91f},
            new float[]{-201.28f,-148.48f,-200.54f,-149.74f,-199.64f,-151.34f},
            new float[]{-161.86f,-112.61f,-161.16f,-113.81f,-160.22f,-115.39f},
            new float[]{-118.07f,-86.81f,-117.34f,-88.06f,-116.40f,-89.64f},
            new float[]{-65.42f,-67.60f,-64.68f,-68.86f,-63.72f,-70.44f},
            new float[]{31.97f,-53.24f,33.25f,-52.50f,34.84f,-51.56f},
            new float[]{23,-17.07f,23.71f,-18.28f,25.71f,-21.58f},
            new float[]{92.92f,24.04f,93.64f,22.83f,94.62f,21.27f},
            new float[]{144.90f,54.60f,145.62f,53.38f,147.82f,49.38f},
            new float[]{197.80f,85.71f,198.52f,84.49f,200.42f,81.99f},
            new float[]{261.55f,114.68f,262.27f,113.45f,263.26f,111.90f},
            new float[]{291.69f,132.37f,292.40f,131.17f,293.80f,129.47f},
            new float[]{299.63f,137.03f,300.34f,135.82f,302.12f,136.29f},
            new float[]{287.92f,157.69f,289.15f,158.41f,292.25f,160.31f},
            new float[]{436.23f,289.94f,434.94f,289.18f,433.83f,287.72f},
            new float[]{458.32f,252.31f,457.06f,251.57f,455.80f,250.23f},
            new float[]{476.04f,222.14f,474.79f,221.40f,473.68f,219.93f},
            new float[]{481.77f,215.05f,482.47f,213.87f,482.85f,212.07f},
            new float[]{500.61f,226.18f,501.33f,224.96f,502.56f,223.59f},
            new float[]{506.21f,233,507.43f,233.72f,509.27f,233.84f},
            new float[]{491.51f,257.87f,492.79f,258.63f,494.43f,259.48f},
            new float[]{470.27f,293.83f,471.62f,294.63f,476.22f,297.13f},
            new float[]{470.36f,293.67f,476.22f,297.14f,477.20f,295.58f},
            new float[]{470.36f,293.67f,476.22f,297.14f,478.06f,297.18f}
        };
        static readonly float[][] Arms={
            new float[]{511.54f,229.90f,533.30f,230.17f,536.60f,231.37f},
            new float[]{-454.16f,-280.57f,-468.49f,-265.69f,-471.29f,-267.69f},
            new float[]{-489.31f,-301.25f,-504.07f,-287.41f,-507.17f,-289.21f},
            new float[]{-501.38f,-309.03f,-523.96f,-305.42f,-525.56f,-309.42f},
            new float[]{-510.36f,-317.80f,-524.60f,-326.73f,-522.80f,-330.53f},
            new float[]{-503.39f,-328.37f,-507.77f,-353.26f,-505.37f,-354.96f},
            new float[]{-495.26f,-328.91f,-478.41f,-356.94f},
            new float[]{-476.74f,-318.02f,-472.65f,-325.13f},
            new float[]{-443.72f,-298.61f,-431.29f,-318.75f},
            new float[]{-393.48f,-324.63f,-379.18f,-328.93f},
            new float[]{-398.12f,-269.79f,-395.11f,-274.45f,-374.91f,-272.25f,-371.61f,-270.15f},
            new float[]{-340.13f,-234.93f,-337.56f,-239.24f,-323.16f,-250.34f,-318.76f,-248.14f},
            new float[]{-288.97f,-204.66f,-285.75f,-210.54f,-269.65f,-221.44f,-267.45f,-220.34f},
            new float[]{-244.72f,-166.91f,-235.96f,-181.54f,-221.76f,-198.44f,-218.56f,-196.94f},
            new float[]{-199.64f,-151.34f,-196.64f,-156.64f,-183.54f,-172.44f,-178.94f,-170.14f},
            new float[]{-160.22f,-115.39f,-142.06f,-146.21f,-138.76f,-144.61f},
            new float[]{-116.40f,-89.64f,-97.44f,-121.86f,-94.74f,-120.36f},
            new float[]{-63.72f,-70.44f,-47.28f,-97.56f,-42.78f,-95.16f},
            new float[]{34.84f,-51.56f,39.35f,-48.90f,54.35f,-69.10f,57.75f,-70.60f},
            new float[]{25.71f,-21.58f,48.31f,-21.68f,51.91f,-19.78f},
            new float[]{94.62f,21.27f,110.24f,-3.67f,113.84f,-1.87f},
            new float[]{147.82f,49.38f,163.12f,40.98f,166.52f,42.88f},
            new float[]{200.42f,81.99f,222.62f,80.79f,225.42f,82.19f},
            new float[]{263.26f,111.90f,269.47f,102.15f,289.17f,107.85f},
            new float[]{293.80f,129.47f,308.10f,123.17f,334.60f,118.57f,335.90f,121.17f},
            new float[]{302.12f,136.29f,329.64f,143.42f,328.54f,146.92f},
            new float[]{292.25f,160.31f,306.45f,185.51f,304.65f,189.21f},
            new float[]{433.83f,287.72f,424.84f,275.98f,426.94f,272.18f},
            new float[]{455.80f,250.23f,446.96f,240.87f,448.86f,237.57f},
            new float[]{473.68f,219.93f,462.49f,205.10f,464.39f,203.30f},
            new float[]{482.85f,212.07f,485.07f,201.77f,487.57f,202.27f},
            new float[]{502.56f,223.59f,515.93f,208.66f,518.13f,210.86f},
            new float[]{509.27f,233.84f,530.53f,235.22f,530.43f,238.02f},
            new float[]{494.43f,259.48f,516.29f,270.83f,514.39f,274.43f},
            new float[]{476.22f,297.13f,493.92f,306.83f,491.62f,310.23f},
            new float[]{477.20f,295.58f,484.42f,284.14f,503.82f,294.14f},
            new float[]{478.06f,297.18f,495.92f,297.64f,500.72f,299.94f}
        };
        static readonly float[][] SouthStems={
            new float[]{405.28f,-1244.38f,403.69f,-1245.30f},
            new float[]{427.90f,-1283.23f,426.30f,-1284.15f},
            new float[]{450.64f,-1322.30f,449.05f,-1323.22f},
            new float[]{361.88f,-1213.59f,359.08f,-1215.19f},
            new float[]{361.88f,-1213.59f,360.95f,-1212.01f},
            new float[]{370.71f,-1217.57f,369.78f,-1215.98f},
            new float[]{390.11f,-1186.56f,394.51f,-1183.36f},
            new float[]{177.84f,-1396.64f,177.48f,-1395.25f,175.68f,-1389.45f},
            new float[]{133.66f,-1415.15f,132.93f,-1416.38f,132.03f,-1417.99f},
            new float[]{146.60f,-1422.82f,145.87f,-1424.05f,144.89f,-1425.61f},
            new float[]{223.82f,-1468.62f,223.09f,-1469.85f,222.12f,-1471.42f},
            new float[]{390.11f,-1186.56f,388.91f,-1185.06f},
            new float[]{420.11f,-1231.41f,421.41f,-1230.67f,423.11f,-1229.98f},
            new float[]{436.60f,-1260.30f,437.88f,-1259.57f,439.47f,-1258.64f},
            new float[]{465.17f,-1310.38f,466.42f,-1309.67f,468.04f,-1308.80f},
            new float[]{172.11f,-1437.95f,171.38f,-1439.19f,170.43f,-1440.76f},
            new float[]{195.17f,-1399.61f,195.92f,-1398.37f,196.85f,-1396.78f},
            new float[]{243.84f,-1429,244.59f,-1427.75f,245.51f,-1426.16f},
            new float[]{272.33f,-1446.21f,273.08f,-1444.96f,274.01f,-1443.37f},
            new float[]{321.29f,-1475.78f,322.04f,-1474.52f,322.96f,-1472.93f},
            new float[]{347.03f,-1491.32f,347.79f,-1490.07f,348.72f,-1488.48f},
            new float[]{288.72f,-1507.10f,287.98f,-1508.34f,287.06f,-1509.93f},
            new float[]{262.94f,-1491.82f,262.21f,-1493.06f,261.13f,-1494.55f},
            new float[]{29.93f,-1544.73f,30.79f,-1543.55f,32.59f,-1540.95f},
            new float[]{66.15f,-1566.79f,66.95f,-1565.60f,68.65f,-1562.80f},
            new float[]{99.93f,-1589.62f,100.72f,-1588.39f,102.42f,-1585.09f},
            new float[]{236.68f,-1666.83f,236.40f,-1665.47f,235.40f,-1663.07f},
            new float[]{202.60f,-1656.59f,203.33f,-1655.42f,206.43f,-1650.32f},
            new float[]{134.35f,-1611.35f,135.10f,-1610.16f,137.40f,-1606.86f},
            new float[]{168.02f,-1633.85f,168.78f,-1632.67f,171.68f,-1627.67f}
        };
        static readonly float[][] SouthArms={
            new float[]{403.69f,-1245.30f,383.48f,-1256.98f,376.28f,-1261.48f,370.68f,-1276.18f,373.58f,-1280.78f},
            new float[]{426.30f,-1284.15f,406.10f,-1295.73f,399.10f,-1300.13f,395.30f,-1316.53f,397.20f,-1319.53f},
            new float[]{449.05f,-1323.22f,428.94f,-1334.80f,421.84f,-1339.40f,414.94f,-1348.70f,416.64f,-1351.50f},
            new float[]{359.08f,-1215.19f,351.98f,-1219.29f,344.88f,-1233.79f,346.78f,-1236.89f},
            new float[]{360.95f,-1212.01f,356.18f,-1203.89f,354.48f,-1200.89f,335.88f,-1202.49f,333.68f,-1204.99f},
            new float[]{369.78f,-1215.98f,361.11f,-1201.07f,357.11f,-1193.77f,345.11f,-1178.37f,341.51f,-1181.07f},
            new float[]{394.51f,-1183.36f,398.81f,-1166.06f,395.41f,-1164.06f},
            new float[]{175.68f,-1389.45f,149.88f,-1385.05f},
            new float[]{132.03f,-1417.99f,128.23f,-1424.78f,109.23f,-1434.38f},
            new float[]{144.89f,-1425.61f,140.57f,-1432.45f,148.67f,-1451.95f},
            new float[]{222.12f,-1471.42f,217.59f,-1478.75f,213.29f,-1491.05f,214.99f,-1492.35f},
            new float[]{388.91f,-1185.06f,375.31f,-1172.16f,371.31f,-1172.46f},
            new float[]{423.11f,-1229.98f,433.41f,-1225.77f,442.71f,-1212.37f,439.21f,-1209.77f},
            new float[]{439.47f,-1258.64f,459.88f,-1246.67f,458.68f,-1244.37f},
            new float[]{468.04f,-1308.80f,479.12f,-1302.87f,478.22f,-1278.47f},
            new float[]{170.43f,-1440.76f,166.28f,-1447.59f,180.58f,-1463.59f},
            new float[]{196.85f,-1396.78f,200.42f,-1390.67f,197.42f,-1356.37f},
            new float[]{245.51f,-1426.16f,249.19f,-1419.75f,235.19f,-1399.95f},
            new float[]{274.01f,-1443.37f,277.98f,-1436.56f,275.68f,-1425.46f,272.08f,-1417.86f},
            new float[]{322.96f,-1472.93f,326.84f,-1466.22f,307.64f,-1444.82f},
            new float[]{348.72f,-1488.48f,352.49f,-1482.07f,343.99f,-1464.37f},
            new float[]{287.06f,-1509.93f,282.48f,-1517.84f,292.28f,-1536.04f},
            new float[]{261.13f,-1494.55f,255.21f,-1502.76f,256.01f,-1518.46f},
            new float[]{32.59f,-1540.95f,20.39f,-1533.85f},
            new float[]{68.65f,-1562.80f,56.45f,-1555},
            new float[]{102.42f,-1585.09f,103.32f,-1583.39f,89.42f,-1575.49f},
            new float[]{235.40f,-1663.07f,230.10f,-1660.17f},
            new float[]{206.43f,-1650.32f,194.33f,-1643.12f},
            new float[]{137.40f,-1606.86f,123.30f,-1598.26f},
            new float[]{171.68f,-1627.67f,159.58f,-1621.47f}
        };
        static readonly float[][] Lines={
            new float[]{-621.25f,-207.86f,-550.98f,-98.95f,-536.70f,-79.03f,-526.94f,-67.38f,-507.43f,-50.97f,-498.40f,-45.57f,-486.86f,-40.24f,-472.77f,-36.98f,-459.94f,-35.24f,-329.11f,-35.09f,-290,-33.75f,-276.10f,-32.77f,-263.51f,-30.80f,-246.73f,-25.24f,-231.46f,-18.66f,-192.15f,3.80f,-121.52f,46.33f},
            new float[]{355.10f,-1560.14f,303.77f,-1645.22f,297.19f,-1654.61f,290.63f,-1661.52f,284.31f,-1666.65f,276.03f,-1671.77f,267.21f,-1675.90f,257.04f,-1679.50f,249.05f,-1681.75f,238.37f,-1683.35f,227.05f,-1683.27f,216.19f,-1682.47f,205.42f,-1680.13f,190.52f,-1673.72f,175.76f,-1664.84f,155.02f,-1650.73f,15.90f,-1559.13f,-14.29f,-1542.47f}
        };
        static readonly float[][] Bents={
            new float[]{-617.45f,-201.97f,-616.37f,-200.29f,-604.44f,-181.81f,-603.36f,-180.13f,-588.18f,-156.60f,-587.09f,-154.92f,-578.42f,-141.47f,-577.33f,-139.79f,-565.41f,-121.31f,-564.32f,-119.63f,-549,-96.19f,-547.84f,-94.57f,-538.52f,-81.56f,-537.35f,-79.94f,-522.59f,-63.72f,-521.06f,-62.44f,-503.83f,-48.82f,-502.12f,-47.79f,-482.03f,-39.12f,-480.08f,-38.67f,-256.95f,-28.63f,-255.05f,-28,-243.76f,-23.96f,-241.93f,-23.17f,-222.25f,-13.40f,-220.52f,-12.41f,-201.42f,-1.49f,-199.68f,-0.50f,-180.73f,10.68f,-179.02f,11.71f,-160.17f,23.06f,-158.46f,24.09f,-139.61f,35.44f,-137.90f,36.47f},
            new float[]{322.55f,-1614.08f,321.52f,-1615.80f,314.29f,-1627.78f,313.25f,-1629.49f,301.68f,-1648.20f,300.54f,-1649.84f,285.47f,-1665.71f,283.88f,-1666.91f,264.36f,-1676.91f,262.47f,-1677.58f,241.20f,-1682.92f,239.22f,-1683.22f,217.26f,-1682.55f,215.28f,-1682.27f,194.48f,-1675.42f,192.64f,-1674.63f,173.72f,-1663.46f,172.07f,-1662.33f,153.87f,-1649.97f,152.20f,-1648.87f,133.82f,-1636.78f,132.15f,-1635.68f,113.78f,-1623.58f,112.11f,-1622.48f,93.73f,-1610.38f,92.06f,-1609.28f,73.69f,-1597.18f,72.02f,-1596.08f,53.64f,-1583.98f,51.97f,-1582.88f,33.60f,-1570.79f,31.93f,-1569.69f,13.44f,-1557.77f,11.69f,-1556.81f}
        };
        static readonly float[][] Walks={
            new float[]{-344.53f,-71.17f,-325.81f,-67.84f,-294.66f,-89.14f},
            new float[]{-414.88f,-111.48f,-404.33f,-116.37f,-387.31f,-143.06f},
            new float[]{-269.76f,-3.55f,-270.56f,-75.65f},
            new float[]{-153.13f,-5.26f,-187.94f,50.41f},
            new float[]{9.67f,134.94f,-2.21f,155.15f},
            new float[]{-85.94f,104.99f,-76.32f,89.11f},
            new float[]{-154.59f,32.03f,-169.49f,22.45f},
            new float[]{-93.70f,72.50f,24.17f,138.37f,54.49f,153.88f}
        };
        static readonly float[][] Cross={
            new float[]{351.23f,-1607.73f,339.90f,-1626.58f,342.28f,-1647.85f},
            new float[]{391.83f,-1668.29f,401.80f,-1643.94f,430.64f,-1595.94f}
        };
        static readonly float[][] Curb={
            new float[]{459.48f,-1608.17f,462.22f,-1595.26f,465.79f,-1578.43f,539.47f,-1607.22f,531.33f,-1622.37f,523.18f,-1637.52f}
        };
        static readonly float[][] Drive={
            new float[]{458.23f,-1614.04f,470.58f,-1555.87f,476.99f,-1546.28f,483.21f,-1538.76f,488.75f,-1534.61f,500.93f,-1531.28f,513.02f,-1530.44f,524.78f,-1533.10f,536.02f,-1539.58f,544.05f,-1548.22f,549.31f,-1558.56f,551.92f,-1570.27f,550.72f,-1582.35f,547.70f,-1591.90f,516.41f,-1650.13f}
        };
        static readonly Plan[] Gallery={
            new Plan(new float[]{-437.40f,-237.70f,-448.30f,-224.70f,-437.80f,-221.70f,-444.40f,-209.10f,-437.90f,-206.40f,-447.90f,-190.40f,-446.70f,-189.40f,-442.50f,-189.80f,-440.70f,-173.40f,-434.50f,-175.30f,-428,-162.70f,-423.20f,-166.30f,-414.90f,-155.20f,-409.90f,-158.60f,-402,-148.30f,-396.90f,-151.70f,-388.80f,-140.70f,-384.10f,-143.80f,-376.10f,-132.90f,-371.40f,-136,-363.50f,-125.20f,-358.30f,-128.70f,-350.30f,-117.60f,-345.30f,-120.90f,-337.60f,-109.60f,-332.60f,-113,-324.70f,-102.30f,-319.60f,-105.70f,-311.50f,-94.20f,-306.40f,-97.60f,-296.10f,-86.60f,-292.80f,-88.90f,-285.80f,-79.80f,-281.10f,-82.30f,-273,-71.10f,-267.90f,-74.60f,-259.70f,-63.50f,-254.90f,-66.70f,-247.30f,-56.10f,-241.90f,-59,-234.30f,-48.40f,-229.30f,-51,-221.70f,-40.80f,-216.20f,-43.60f,-208.70f,-33.10f,-203.10f,-35.90f,-195.80f,-25.30f,-189.90f,-27.90f,-182.70f,-17.40f,-176.80f,-20.10f,-170,-9.90f,-164.30f,-12.60f,-157,-2.30f,-152,-5.60f,-154.50f,-3,-150.60f,-3.40f,-144.30f,5.90f,-139,2.30f,-131.20f,13.60f,-126.20f,10.60f,-118.40f,21,-113.10f,18,-105.50f,28.60f,-100.80f,25.40f,-72,42.60f,-68.60f,36.70f,70.10f,119.80f,54.50f,147.30f,-62,80,-73,74.60f,-78.30f,74.80f,-88.60f,78.50f,-89.80f,80.30f,-78.50f,87.70f,-79.50f,90,-77.80f,91.50f,8.30f,137.20f,46.30f,159.20f,39.60f,170.80f,157.80f,239,163.40f,229.30f,53.33f,164.54f,63.60f,147.07f,173.54f,211.75f,186.50f,189.30f,338,279.80f,340.60f,274.80f,375.40f,293.60f,378.40f,288.30f,450.50f,330.10f,509.70f,229.90f,480.10f,212.40f,429.60f,298.40f,264.10f,201.10f,301.90f,136.70f,238.50f,99.50f,234.80f,105.80f,15.90f,-22.90f,34.30f,-54.40f,29.70f,-57.10f,40.40f,-75.20f,31.10f,-80.70f,8.80f,-42.80f,5.80f,-44.60f,3.40f,-40.60f,-32.20f,-61.60f,-42.60f,-43.80f,-47.70f,-46.80f,-42.60f,-55.40f,-57.40f,-64.10f,-62.50f,-55.50f,-67.40f,-58.30f,-62.10f,-67.30f,-80.60f,-78.20f,-85.70f,-69.50f,-118.80f,-88.90f,-113.50f,-98,-131.80f,-108.80f,-137,-99.90f,-142.20f,-102.90f,-136.70f,-112.20f,-151.70f,-121.10f,-157.30f,-111.60f,-162.60f,-114.70f,-157,-124.10f,-217.70f,-159.80f,-222.50f,-151.70f,-227.50f,-154.70f,-222.50f,-163.20f,-238,-172.30f,-243,-163.80f,-247.50f,-166.40f,-242.60f,-174.80f,-261.20f,-185.80f,-266.20f,-177.40f,-291.20f,-192.10f,-286,-200.80f,-324.30f,-223.30f,-329.30f,-214.70f,-342.60f,-222.50f,-337.40f,-231.20f,-355.90f,-242.10f,-360.70f,-234,-402.70f,-258.70f,-397.60f,-267.30f,-414.40f,-277.30f,-402.50f,-297.50f,-399.90f,-296,-397,-301.10f,-399.80f,-302.80f,-389.50f,-320.40f,-399.40f,-326.30f,-413.50f,-302.20f,-418.30f,-305.10f,-428.60f,-287.60f,-501,-330.10f,-509.70f,-315.30f,-422,-263.80f},new int[]{316},new int[]{0,1,2,2,3,4,7,5,6,7,8,9,9,10,11,11,12,13,13,14,15,15,16,17,17,18,19,19,20,21,21,22,23,23,24,25,25,26,27,27,28,29,29,30,31,31,32,33,33,34,35,35,36,37,37,38,39,39,40,41,41,42,43,43,44,45,45,46,47,47,48,49,49,50,51,51,52,53,53,54,55,55,56,57,57,58,59,59,60,61,61,62,63,63,64,65,73,69,70,73,70,71,71,72,73,73,74,75,81,79,80,82,83,84,93,85,86,86,87,88,92,90,91,96,94,95,102,98,99,99,100,101,102,103,104,104,105,106,107,108,109,114,112,113,118,116,117,119,120,121,126,124,125,127,128,129,134,132,133,138,136,137,142,140,141,143,144,145,146,147,148,149,150,151,152,153,154,154,155,156,143,0,2,5,7,4,4,9,11,142,2,4,138,19,21,135,25,27,130,31,33,126,37,39,123,41,43,115,49,51,115,51,53,53,55,57,111,59,61,107,63,65,69,73,68,68,75,76,79,81,78,93,88,92,90,92,89,94,96,93,102,99,101,107,109,110,112,114,111,116,118,115,119,121,122,124,126,123,127,129,130,132,134,131,136,138,135,140,142,139,146,148,149,149,151,152,154,156,157,13,4,11,9,4,7,138,17,19,135,23,25,127,33,35,122,45,47,114,53,57,110,61,63,75,68,73,77,78,81,88,89,92,66,96,97,98,102,97,61,110,111,53,114,115,47,118,119,33,127,130,31,130,131,27,134,135,15,139,142,0,143,157,152,146,149,145,152,154,142,13,15,135,21,23,131,29,31,123,43,45,114,57,59,68,76,67,67,81,82,88,93,86,97,102,104,63,107,110,47,119,122,35,126,127,152,145,146,13,142,4,123,39,41,118,47,49,67,76,77,85,93,84,97,104,106,45,122,123,29,131,134,157,145,154,139,15,17,126,35,37,81,67,77,96,84,93,65,97,106,49,115,118,17,138,139,145,157,143,134,27,29,66,67,82,65,106,107,2,142,143,84,96,66,84,66,82,59,111,114,21,135,138,97,65,66,39,123,126}),
            new Plan(new float[]{63.60f,147.07f,53.33f,164.54f,163.40f,229.30f,173.54f,211.75f},new int[]{8},new int[]{3,1,2,1,3,0})
        };
        static readonly Plan[] Control={
            new Plan(new float[]{1.18f,-16.91f,-4.68f,-20.72f,-16.07f,-3.17f,-10.23f,0.66f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{50.67f,-1.79f,59.33f,-16.71f,8.20f,-46.36f,-0.45f,-31.43f},new int[]{8},new int[]{0,1,2,2,3,0})
        };
        static readonly Plan[] Plots={
            new Plan(new float[]{-422,-263.80f,-437.40f,-237.70f,-448.30f,-224.70f,-437.80f,-221.70f,-444.40f,-209.10f,-437.90f,-206.40f,-447.90f,-190.40f,-446.70f,-189.40f,-442.50f,-189.80f,-440.70f,-173.40f,-434.50f,-175.30f,-428,-162.70f,-423.20f,-166.30f,-414.90f,-155.20f,-409.90f,-158.60f,-402,-148.30f,-396.90f,-151.70f,-388.80f,-140.70f,-384.10f,-143.80f,-376.10f,-132.90f,-371.40f,-136,-363.50f,-125.20f,-358.30f,-128.70f,-350.30f,-117.60f,-345.30f,-120.90f,-337.60f,-109.60f,-332.60f,-113,-324.70f,-102.30f,-319.60f,-105.70f,-311.50f,-94.20f,-306.40f,-97.60f,-296.10f,-86.60f,-292.80f,-88.90f,-285.80f,-79.80f,-281.10f,-82.30f,-273,-71.10f,-267.90f,-74.60f,-259.70f,-63.50f,-254.90f,-66.70f,-247.30f,-56.10f,-241.90f,-59,-234.30f,-48.40f,-229.30f,-51,-221.70f,-40.80f,-216.20f,-43.60f,-208.70f,-33.10f,-203.10f,-35.90f,-195.80f,-25.30f,-189.90f,-27.90f,-182.70f,-17.40f,-176.80f,-20.10f,-170,-9.90f,-164.30f,-12.60f,-157,-2.30f,-152,-5.60f,-154.50f,-3,-150.60f,-3.40f,-144.30f,5.90f,-139,2.30f,-131.20f,13.60f,-126.20f,10.60f,-118.40f,21,-113.10f,18,-105.50f,28.60f,-100.80f,25.40f,-72,42.60f,-68.60f,36.70f,70.10f,119.80f,54.50f,147.30f,-62,80,-73,74.60f,-78.30f,74.80f,-88.60f,78.50f,-89.80f,80.30f,-78.50f,87.70f,-79.50f,90,-77.80f,91.50f,8.30f,137.20f,46.30f,159.20f,39.60f,170.80f,157.80f,239,186.50f,189.30f,338,279.80f,340.60f,274.80f,375.40f,293.60f,378.40f,288.30f,450.50f,330.10f,509.70f,229.90f,480.10f,212.40f,429.60f,298.40f,264.10f,201.10f,301.90f,136.70f,238.50f,99.50f,234.80f,105.80f,15.90f,-22.90f,34.30f,-54.40f,29.70f,-57.10f,40.40f,-75.20f,31.10f,-80.70f,8.80f,-42.80f,5.80f,-44.60f,3.40f,-40.60f,-32.20f,-61.60f,-42.60f,-43.80f,-47.70f,-46.80f,-42.60f,-55.40f,-57.40f,-64.10f,-62.50f,-55.50f,-67.40f,-58.30f,-62.10f,-67.30f,-80.60f,-78.20f,-85.70f,-69.50f,-118.80f,-88.90f,-113.50f,-98,-131.80f,-108.80f,-137,-99.90f,-142.20f,-102.90f,-136.70f,-112.20f,-151.70f,-121.10f,-157.30f,-111.60f,-162.60f,-114.70f,-157,-124.10f,-217.70f,-159.80f,-222.50f,-151.70f,-227.50f,-154.70f,-222.50f,-163.20f,-238,-172.30f,-243,-163.80f,-247.50f,-166.40f,-242.60f,-174.80f,-261.20f,-185.80f,-266.20f,-177.40f,-291.20f,-192.10f,-286,-200.80f,-324.30f,-223.30f,-329.30f,-214.70f,-342.60f,-222.50f,-337.40f,-231.20f,-355.90f,-242.10f,-360.70f,-234,-402.70f,-258.70f,-397.60f,-267.30f,-414.40f,-277.30f,-402.50f,-297.50f,-399.90f,-296,-397,-301.10f,-399.80f,-302.80f,-389.50f,-320.40f,-399.40f,-326.30f,-413.50f,-302.20f,-418.30f,-305.10f,-428.60f,-287.60f,-501,-330.10f,-509.70f,-315.30f},new int[]{308},new int[]{1,2,3,3,4,5,8,6,7,8,9,10,10,11,12,12,13,14,14,15,16,16,17,18,18,19,20,20,21,22,22,23,24,24,25,26,26,27,28,28,29,30,30,31,32,32,33,34,34,35,36,36,37,38,38,39,40,40,41,42,42,43,44,44,45,46,46,47,48,48,49,50,50,51,52,52,53,54,54,55,56,56,57,58,58,59,60,60,61,62,62,63,64,64,65,66,74,70,71,74,71,72,72,73,74,74,75,76,78,79,80,90,82,83,83,84,85,89,87,88,93,91,92,99,95,96,96,97,98,99,100,101,101,102,103,104,105,106,111,109,110,115,113,114,116,117,118,123,121,122,124,125,126,131,129,130,135,133,134,139,137,138,140,141,142,143,144,145,146,147,148,149,150,151,151,152,153,140,1,3,6,8,5,5,10,12,139,3,5,135,20,22,132,26,28,127,32,34,123,38,40,120,42,44,112,50,52,112,52,54,54,56,58,108,60,62,104,64,66,70,74,69,69,76,77,68,80,81,90,85,89,87,89,86,91,93,90,99,96,98,104,106,107,109,111,108,113,115,112,116,118,119,121,123,120,124,126,127,129,131,128,133,135,132,137,139,136,143,145,146,146,148,149,151,153,0,14,5,12,10,5,8,135,18,20,132,24,26,124,34,36,48,119,46,111,54,58,107,62,64,76,69,74,80,68,78,85,86,89,67,93,94,95,99,94,62,107,108,54,111,112,48,115,116,34,124,127,32,127,128,22,132,135,16,136,139,1,140,0,149,143,146,142,149,151,139,14,16,132,22,24,128,30,32,120,46,119,111,58,60,69,77,68,85,90,83,94,99,101,64,104,107,48,116,119,36,123,124,149,142,143,14,139,5,120,40,42,115,48,50,78,68,77,82,90,81,94,101,103,46,120,44,28,131,132,0,142,151,136,16,18,123,36,38,67,68,81,93,81,90,50,112,115,18,135,136,142,0,140,131,28,30,93,67,81,66,94,103,3,139,140,94,66,67,66,103,104,30,128,131,60,108,111,40,120,123}),
            new Plan(new float[]{186.81f,-1392.89f,358.51f,-1496.59f,446.11f,-1364.29f,359.11f,-1215.19f,353.21f,-1205.89f,393.61f,-1182.09f,473.61f,-1322.29f,474.41f,-1320.89f,526.71f,-1414.19f,420.81f,-1596.19f,391.11f,-1578.79f,370.61f,-1612.99f,335.41f,-1618.49f,308.81f,-1602.09f,345.51f,-1543.09f,325.51f,-1530.59f,121.31f,-1409.49f},new int[]{34},new int[]{3,4,5,6,7,8,1,9,10,14,11,12,12,13,14,15,16,0,6,3,5,1,10,14,11,14,10,1,15,0,3,6,2,9,1,8,15,1,14,8,2,6,8,1,2}),
            new Plan(new float[]{16.89f,-1535.42f,31.89f,-1544.22f,28.19f,-1550.52f,48.39f,-1563.42f,53.19f,-1556.32f,69.19f,-1567.12f,64.99f,-1573.22f,82.89f,-1585.32f,86.59f,-1579.42f,102.59f,-1589.62f,98.89f,-1595.52f,117.19f,-1607.02f,120.99f,-1601.22f,137.29f,-1611.52f,133.49f,-1617.42f,150.69f,-1629.32f,154.39f,-1623.42f,170.79f,-1633.92f,166.99f,-1639.72f,185.39f,-1652.42f,188.99f,-1646.42f,206.79f,-1657.52f,207.89f,-1655.82f,225.29f,-1666.12f,234.49f,-1665.82f,245.29f,-1663.62f,248.69f,-1662.22f,325.59f,-1530.62f,345.49f,-1543.12f,308.89f,-1602.02f,315.09f,-1605.82f,293.69f,-1642.52f,285.99f,-1652.92f,278.69f,-1653.92f,274.89f,-1660.92f,263.09f,-1667.42f,254.19f,-1671.02f,244.89f,-1674.12f,235.89f,-1675.52f,222.79f,-1675.82f,212.49f,-1674.72f,202.19f,-1672.12f,196.39f,-1669.02f,8.89f,-1549.12f},new int[]{88},new int[]{0,1,2,6,4,5,7,8,9,14,12,13,18,16,17,19,20,21,21,22,23,29,27,28,29,30,31,31,32,33,26,34,35,25,36,37,23,38,39,42,21,41,3,43,2,43,0,2,4,6,3,7,9,10,12,14,11,16,18,15,40,23,39,27,29,26,29,31,33,26,35,36,41,21,40,6,43,3,43,6,7,42,14,15,42,18,19,26,29,33,10,43,7,43,10,42,14,42,11,34,26,33,11,42,10,18,42,15,36,25,26,21,42,19,24,25,37,23,40,21,38,24,37,38,23,24})
        };
        static readonly Plan[] Rooms={
            new Plan(new float[]{-502.33f,-118.26f,-506.98f,-113.91f,-509.45f,-109.09f,-511.21f,-103.78f,-512.31f,-96.57f,-514.83f,-69.33f,-513.83f,-65.05f,-510.90f,-61.10f,-506.96f,-58.13f,-501.27f,-56.40f,-361.98f,-40.41f,-355.82f,-40.89f,-350.73f,-43.77f,-346.46f,-47.20f,-344.46f,-51.25f,-343.02f,-61.21f,-339.67f,-89.20f,-339.89f,-95.18f,-343.99f,-99.69f,-348.78f,-102.58f,-354.82f,-104.88f,-412.47f,-112.60f,-491.91f,-120.47f},new int[]{46},new int[]{22,1,2,22,3,4,7,5,6,5,8,9,12,15,10,10,11,12,12,13,14,19,16,18,16,17,18,16,19,20,9,21,22,1,22,0,9,4,5,8,5,7,15,12,14,16,20,15,10,20,21,3,22,2,20,10,15,10,21,9,4,9,22}),
            new Plan(new float[]{-373.32f,27.81f,-320.78f,21.48f,-321.29f,17.29f,-315.86f,16.65f,-314.14f,30.90f,-318.13f,31.38f,-316.40f,45.78f,-303.66f,44.24f,-304,41.48f,-297.38f,40.68f,-297.10f,43,-288.95f,42.02f,-289.23f,39.70f,-282.84f,38.92f,-282.48f,41.89f,-267.95f,40.13f,-271.32f,-0.99f,-260.90f,-2.55f,-260.93f,-5.10f,-263.59f,-6.68f,-286.72f,-4.89f,-286.95f,-8.64f,-315.68f,-4.83f,-315.24f,-0.73f,-323.73f,0.19f,-324,-2.03f,-376.16f,4.25f},new int[]{54},new int[]{0,1,2,4,5,6,6,7,8,12,10,11,13,14,15,19,17,18,16,19,20,20,21,22,24,25,26,26,0,2,4,6,8,10,12,9,13,15,16,17,19,16,20,22,23,24,26,2,9,4,8,20,12,13,13,16,20,3,24,2,4,9,3,3,12,20,24,3,23,12,3,9,23,3,20}),
            new Plan(new float[]{-224.61f,94.74f,-186.27f,88.24f,-184.25f,47.69f,-228.67f,54.62f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-252,36.79f,-251.84f,41.73f,-245.62f,41.53f,-245.78f,36.59f,-237.48f,36.33f,-232.90f,38.07f,-197.41f,35.87f,-197.48f,32.59f,-260.93f,-5.10f,-260.47f,37.06f},new int[]{20},new int[]{3,1,2,7,5,6,5,7,8,8,9,0,1,3,0,5,8,4,8,0,3,3,4,8}),
            new Plan(new float[]{48.31f,224.01f,48.22f,222.33f,53.23f,222.08f,51.48f,186.20f,55.85f,186.20f,-39.70f,129.65f,-34.86f,228.17f},new int[]{14},new int[]{1,2,3,3,4,5,1,6,0,6,3,5,3,6,1}),
            new Plan(new float[]{-114.99f,48.53f,-121.26f,44.64f,-122.87f,47.25f,-153.44f,28.33f,-152.08f,26.13f,-164.81f,18.27f,-171.76f,29.34f,-135.12f,52.01f,-131.65f,51.29f,-120.84f,57.99f},new int[]{20},new int[]{0,1,2,3,4,5,3,6,7,2,9,0,6,3,5,9,2,8,8,3,7,3,8,2}),
            new Plan(new float[]{-440.76f,-175.58f,-442.48f,-189.79f,-446.74f,-189.43f,-447.93f,-190.37f,-460.81f,-187.65f,-463.36f,-187.40f,-469.98f,-187.34f,-474.37f,-188.11f,-478.87f,-189.90f,-481.30f,-191.90f,-482.77f,-193.59f,-506.54f,-189.90f,-503.52f,-182.66f,-500.56f,-178.22f,-497.01f,-174.36f,-493.89f,-171.93f,-489.03f,-168.63f,-483.16f,-165.81f,-477.43f,-164.62f,-470.10f,-164.49f,-440.12f,-166.93f},new int[]{42},new int[]{0,1,2,2,3,4,12,10,11,15,9,14,9,15,8,7,17,18,6,18,19,19,20,0,0,2,4,13,10,12,16,8,15,7,18,6,19,0,4,10,13,9,17,7,16,19,4,5,14,9,13,19,5,6,8,16,7}),
            new Plan(new float[]{-52.71f,85.42f,-35.82f,56.49f,-45.15f,50.89f,-61.99f,80.05f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-503.39f,-170.33f,-512.42f,-200.36f,-546.95f,-189.97f,-537.91f,-159.93f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-437.92f,-206.38f,-444.43f,-209.06f,-453.62f,-208.90f,-462.52f,-210.77f,-477.36f,-211.07f,-479.13f,-205.87f,-473.33f,-204.12f,-466.22f,-200.93f,-447.93f,-190.37f},new int[]{18},new int[]{8,1,2,6,3,4,4,5,6,1,8,0,7,3,6,3,7,2,8,2,7})
        };
        static readonly Plan[] Annex={
            new Plan(new float[]{618.37f,-1568.18f,601.37f,-1541.93f,526.67f,-1414.22f,507.53f,-1379.44f,529.60f,-1368.53f,641.29f,-1555.84f},new int[]{12},new int[]{5,2,4,2,3,4,1,5,0,2,5,1}),
            new Plan(new float[]{618.37f,-1568.18f,626.12f,-1580.57f,632.30f,-1591.22f,631.31f,-1594.97f,631.80f,-1598.82f,633.70f,-1602.21f,636.78f,-1604.66f,640.64f,-1605.76f,654.16f,-1627.93f,653.27f,-1631.70f,653.85f,-1635.52f,655.83f,-1638.86f,658.96f,-1641.23f,662.75f,-1642.23f,671.03f,-1655.54f,619.57f,-1714.20f,589.90f,-1697.15f,589.52f,-1691.74f,587.39f,-1688.22f,584.01f,-1685.82f,579.96f,-1684.97f,576.14f,-1685.71f,574.14f,-1686.77f,564.43f,-1680.58f,558.04f,-1677.14f,557.48f,-1673.58f,555.42f,-1670.10f,552.13f,-1667.70f,547.13f,-1666.80f,544.44f,-1667.38f,532.04f,-1659.60f,571.02f,-1594.25f,601.37f,-1541.93f},new int[]{66},new int[]{3,1,2,9,7,8,12,13,14,17,15,16,21,22,23,23,24,25,28,29,30,31,32,0,31,3,4,7,9,6,15,12,14,11,15,17,20,21,23,20,25,26,31,28,30,1,31,0,3,31,1,10,6,9,15,11,12,25,20,23,28,31,27,11,18,10,18,11,17,31,20,26,31,26,27,19,10,18,20,31,19,10,19,6,5,31,4,6,19,5,31,5,19}),
            new Plan(new float[]{433.79f,-1603.94f,413.85f,-1637.89f,402.56f,-1631.25f,411.96f,-1615.26f,422.42f,-1596.67f},new int[]{10},new int[]{3,1,2,3,4,0,1,3,0}),
            new Plan(new float[]{316.08f,-1653.83f,320.66f,-1651.03f,314.49f,-1639.33f,339.54f,-1625.54f,346.27f,-1637.76f,351.29f,-1635,378.06f,-1683.64f,343.75f,-1701.86f},new int[]{16},new int[]{1,2,3,4,5,6,1,7,0,1,3,4,7,4,6,7,1,4}),
            new Plan(new float[]{381.72f,-1690.29f,374.28f,-1676.79f,392.32f,-1666.86f,399.74f,-1680.36f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-45.02f,-1502.47f,-28.52f,-1470.62f,-22.52f,-1473.73f,-39.02f,-1505.58f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-25.13f,-1484.15f,-16.20f,-1488.99f,-36.50f,-1526.42f,-45.42f,-1521.57f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-23.75f,-1472.73f,-26.82f,-1463.35f,-17.43f,-1460.26f,-14.33f,-1469.65f},new int[]{8},new int[]{0,1,2,2,3,0})
        };
        static readonly Plan[] Ground={
            new Plan(new float[]{-448.30f,-224.70f,-437.80f,-221.70f,-444.40f,-209.10f,-437.90f,-206.40f,-447.90f,-190.40f,-446.70f,-189.40f,-442.50f,-189.80f,-440.70f,-173.40f,-434.50f,-175.30f,-428,-162.70f,-423.20f,-166.30f,-414.90f,-155.20f,-409.90f,-158.60f,-402,-148.30f,-396.90f,-151.70f,-388.80f,-140.70f,-384.10f,-143.80f,-376.10f,-132.90f,-371.40f,-136,-363.50f,-125.20f,-358.30f,-128.70f,-350.30f,-117.60f,-345.30f,-120.90f,-337.60f,-109.60f,-332.60f,-113,-324.70f,-102.30f,-319.60f,-105.70f,-311.50f,-94.20f,-306.40f,-97.60f,-296.10f,-86.60f,-292.80f,-88.90f,-285.80f,-79.80f,-281.10f,-82.30f,-273,-71.10f,-267.90f,-74.60f,-259.70f,-63.50f,-254.90f,-66.70f,-247.30f,-56.10f,-241.90f,-59,-234.30f,-48.40f,-229.30f,-51,-221.70f,-40.80f,-216.20f,-43.60f,-208.70f,-33.10f,-203.10f,-35.90f,-195.80f,-25.30f,-189.90f,-27.90f,-182.70f,-17.40f,-176.80f,-20.10f,-170,-9.90f,-164.30f,-12.60f,-157,-2.30f,-152,-5.60f,-154.50f,-3,-150.60f,-3.40f,-144.30f,5.90f,-139,2.30f,-131.20f,13.60f,-126.20f,10.60f,-118.40f,21,-113.10f,18,-105.50f,28.60f,-100.80f,25.40f,-72,42.60f,-68.60f,36.70f,70.10f,119.80f,67.15f,124.95f,68.80f,126.55f,69.35f,128.55f,68.80f,130.60f,67.30f,132.05f,65.30f,132.55f,63.20f,131.95f,61.35f,135.25f,62.90f,136.80f,63.45f,138.80f,62.90f,140.80f,61.45f,142.25f,59.45f,142.80f,57.35f,142.25f,54.50f,147.30f,-62,80,-73,74.60f,-78.30f,74.80f,-88.60f,78.50f,-89.80f,80.30f,-78.50f,87.70f,-79.50f,90,-77.80f,91.50f,8.30f,137.20f,46.30f,159.20f,44.15f,162.90f,45.65f,164.40f,46.20f,166.40f,45.65f,168.40f,44.15f,169.85f,42.15f,170.40f,40.15f,169.85f,39.60f,170.80f,128.70f,222.20f,131.30f,218.40f,132.85f,217.05f,134.90f,216.65f,136.90f,217.35f,138.25f,218.95f,138.60f,221,137.95f,222.95f,135.70f,226.25f,139.95f,228.70f,141.95f,225.15f,143.40f,223.65f,145.40f,223.10f,147.40f,223.60f,148.90f,225.05f,149.45f,227.05f,148.95f,229.05f,146.95f,232.75f,157.75f,239,156.35f,237.55f,155.80f,235.55f,156.35f,233.55f,157.85f,232.05f,159.85f,231.55f,161.80f,232.05f,174.90f,209.40f,173.45f,207.95f,172.90f,205.90f,173.45f,203.90f,174.90f,202.45f,176.95f,201.90f,178.90f,202.45f,179.55f,201.30f,178.10f,199.80f,177.55f,197.80f,178.15f,195.80f,179.60f,194.35f,181.65f,193.85f,183.55f,194.40f,186.50f,189.30f,338,279.80f,340.60f,274.80f,375.40f,293.60f,378.40f,288.30f,450.50f,330.10f,509.70f,229.90f,480.10f,212.40f,429.60f,298.40f,264.10f,201.10f,301.90f,136.70f,238.50f,99.50f,234.80f,105.80f,15.90f,-22.90f,34.30f,-54.40f,29.70f,-57.10f,40.40f,-75.20f,31.10f,-80.70f,8.80f,-42.80f,5.80f,-44.60f,3.40f,-40.60f,-32.20f,-61.60f,-42.60f,-43.80f,-47.70f,-46.80f,-42.60f,-55.40f,-57.40f,-64.10f,-62.50f,-55.50f,-67.40f,-58.30f,-62.10f,-67.30f,-80.60f,-78.20f,-85.70f,-69.50f,-118.80f,-88.90f,-113.50f,-98,-131.80f,-108.80f,-137,-99.90f,-142.20f,-102.90f,-136.70f,-112.20f,-151.70f,-121.10f,-157.30f,-111.60f,-162.60f,-114.70f,-157,-124.10f,-217.70f,-159.80f,-222.50f,-151.70f,-227.50f,-154.70f,-222.50f,-163.20f,-238,-172.30f,-243,-163.80f,-247.50f,-166.40f,-242.60f,-174.80f,-261.20f,-185.80f,-266.20f,-177.40f,-291.20f,-192.10f,-286,-200.80f,-324.30f,-223.30f,-329.30f,-214.70f,-342.60f,-222.50f,-337.40f,-231.20f,-355.90f,-242.10f,-360.70f,-234,-402.70f,-258.70f,-397.60f,-267.30f,-414.40f,-277.30f,-402.50f,-297.50f,-399.90f,-296,-397,-301.10f,-399.80f,-302.80f,-389.50f,-320.40f,-399.40f,-326.30f,-413.50f,-302.20f,-418.30f,-305.10f,-428.60f,-287.60f,-501,-330.10f,-509.70f,-315.30f,-422,-263.80f,-437.40f,-237.70f},new int[]{426},new int[]{1,2,3,6,4,5,6,7,8,8,9,10,10,11,12,12,13,14,14,15,16,16,17,18,18,19,20,20,21,22,22,23,24,24,25,26,26,27,28,28,29,30,30,31,32,32,33,34,34,35,36,36,37,38,38,39,40,40,41,42,42,43,44,44,45,46,46,47,48,48,49,50,50,51,52,52,53,54,54,55,56,56,57,58,58,59,60,60,61,62,62,63,64,65,66,67,71,72,73,78,79,80,86,82,83,86,83,84,84,85,86,86,87,88,90,91,92,96,97,98,94,99,100,106,107,108,116,117,118,125,123,124,129,130,131,136,137,138,147,139,140,140,141,142,146,144,145,150,148,149,156,152,153,153,154,155,156,157,158,158,159,160,161,162,163,168,166,167,172,170,171,173,174,175,180,178,179,181,182,183,188,186,187,192,190,191,196,194,195,197,198,199,200,201,202,203,204,205,206,207,208,208,209,210,212,0,1,4,6,3,3,8,10,196,12,14,192,18,20,28,188,26,181,34,180,173,46,172,176,46,173,169,52,168,56,168,52,52,54,56,165,58,60,161,62,64,65,67,68,74,71,73,77,78,80,82,86,81,81,88,89,90,92,93,99,96,98,109,106,108,119,116,118,123,125,122,129,131,132,135,136,138,147,142,146,144,146,143,148,150,147,156,153,155,161,163,164,166,168,165,170,172,169,173,175,176,178,180,177,181,183,184,186,188,185,190,192,189,194,196,193,200,202,203,203,205,206,208,210,211,197,212,1,8,3,6,192,16,18,189,26,188,36,180,34,50,169,48,58,168,56,164,60,62,71,74,70,88,81,86,99,95,96,106,109,105,120,116,119,113,122,125,128,129,132,142,143,146,65,150,151,152,156,151,60,164,165,46,176,44,177,44,176,32,184,30,30,184,185,192,20,189,14,193,196,212,197,211,206,200,203,199,206,208,12,196,3,12,3,10,26,189,24,34,181,32,172,48,169,168,58,165,75,70,74,81,89,80,99,94,95,110,105,109,116,120,115,112,125,126,128,132,133,142,147,140,151,156,158,62,161,164,42,177,40,184,32,181,206,199,200,3,196,1,48,172,46,52,169,50,70,75,69,80,89,90,93,94,100,105,110,104,121,115,120,114,122,113,127,128,133,139,147,138,151,158,160,40,177,38,22,189,20,211,199,208,193,14,16,180,38,177,69,75,76,93,80,90,77,100,101,111,104,110,115,121,114,103,126,127,127,133,134,150,138,147,44,177,42,193,16,192,199,211,197,30,185,28,80,93,77,100,77,93,104,111,103,122,114,121,65,138,150,1,196,197,151,64,65,77,101,76,103,111,112,125,112,113,68,138,65,24,189,22,69,76,101,126,103,112,138,68,135,188,28,185,102,69,101,102,103,127,64,151,160,38,180,36,134,102,127,102,134,69,161,64,160,135,69,134,69,135,68}),
            new Plan(new float[]{-509.45f,-109.10f,-511.20f,-103.80f,-512.30f,-96.55f,-514.85f,-69.35f,-513.85f,-65.05f,-510.90f,-61.10f,-506.95f,-58.15f,-501.25f,-56.40f,-362,-40.40f,-355.80f,-40.90f,-350.75f,-43.75f,-346.45f,-47.20f,-344.45f,-51.25f,-343,-61.20f,-339.65f,-89.20f,-339.90f,-95.20f,-344,-99.70f,-348.80f,-102.60f,-354.80f,-104.90f,-412.45f,-112.60f,-491.90f,-120.45f,-502.35f,-118.25f,-507,-113.90f},new int[]{46},new int[]{20,1,2,5,3,4,3,5,6,13,8,10,8,9,10,10,11,12,18,13,14,14,15,16,14,17,18,0,20,22,20,21,22,20,0,1,7,3,6,13,18,8,13,10,12,17,14,16,3,7,2,2,7,20,8,19,7,8,18,19,20,7,19}),
            new Plan(new float[]{-321.30f,17.30f,-315.85f,16.65f,-314.15f,30.90f,-318.15f,31.40f,-316.40f,45.80f,-303.65f,44.25f,-304,41.50f,-297.40f,40.70f,-297.10f,43,-288.95f,42,-289.25f,39.70f,-282.85f,38.90f,-282.50f,41.90f,-267.95f,40.15f,-271.30f,-1,-260.90f,-2.55f,-260.95f,-5.10f,-262.35f,-5.80f,-264.90f,-6.60f,-286.70f,-4.90f,-286.95f,-8.65f,-315.70f,-4.85f,-315.25f,-0.75f,-323.75f,0.20f,-324,-2.05f,-376.15f,4.25f,-373.30f,27.80f,-320.80f,21.50f},new int[]{56},new int[]{2,3,4,4,5,6,10,8,9,11,12,13,17,15,16,15,17,18,19,20,21,23,24,25,0,26,27,2,4,6,8,10,7,11,13,14,15,18,14,19,21,22,0,25,26,7,2,6,1,7,10,19,11,14,14,18,19,25,0,23,7,1,2,11,19,10,1,23,0,1,10,19,23,1,22,22,1,19}),
            new Plan(new float[]{-184.25f,47.70f,-228.65f,54.60f,-224.60f,94.75f,-186.25f,88.25f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-245.60f,41.55f,-245.80f,36.60f,-237.50f,36.35f,-232.90f,38.05f,-197.40f,35.85f,-197.50f,32.60f,-260.95f,-5.10f,-260.45f,37.05f,-252,36.80f,-251.85f,41.75f},new int[]{20},new int[]{5,3,4,3,5,6,6,7,8,1,9,0,3,6,2,9,1,8,1,2,6,8,1,6}),
            new Plan(new float[]{53.25f,222.10f,51.50f,186.20f,55.85f,186.20f,-39.70f,129.65f,-34.85f,228.15f,48.30f,224,48.20f,222.35f},new int[]{14},new int[]{1,2,3,6,4,5,6,0,1,1,4,6,4,1,3}),
            new Plan(new float[]{-546.95f,-189.95f,-537.90f,-159.95f,-503.40f,-170.35f,-512.40f,-200.35f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-453.60f,-208.90f,-462.50f,-210.75f,-477.35f,-211.05f,-479.15f,-205.85f,-473.35f,-204.10f,-466.20f,-200.95f,-447.95f,-190.35f,-437.90f,-206.40f,-444.45f,-209.05f},new int[]{18},new int[]{4,1,2,2,3,4,8,6,7,6,8,0,5,1,4,6,0,5,1,5,0})
        };
        static readonly Plan[] SouthBase={
            new Plan(new float[]{446.10f,-1364.30f,359.10f,-1215.20f,353.20f,-1205.90f,393.60f,-1182.10f,473.60f,-1322.30f,474.40f,-1320.90f,526.70f,-1414.20f,420.80f,-1596.20f,391.10f,-1578.80f,370.60f,-1613,335.40f,-1618.50f,308.80f,-1602.10f,345.50f,-1543.10f,325.50f,-1530.60f,121.30f,-1409.50f,186.80f,-1392.90f,358.50f,-1496.60f},new int[]{34},new int[]{1,2,3,4,5,6,16,7,8,12,9,10,10,11,12,13,14,15,4,1,3,16,8,12,9,12,8,16,13,15,1,4,0,7,16,6,13,16,12,6,0,4,6,16,0}),
            new Plan(new float[]{28.20f,-1550.50f,48.40f,-1563.40f,53.20f,-1556.30f,69.20f,-1567.10f,65,-1573.20f,82.90f,-1585.30f,86.60f,-1579.40f,102.60f,-1589.60f,98.90f,-1595.50f,117.20f,-1607,121,-1601.20f,137.30f,-1611.50f,133.50f,-1617.40f,150.70f,-1629.30f,154.40f,-1623.40f,170.80f,-1633.90f,167,-1639.70f,185.40f,-1652.40f,189,-1646.40f,206.80f,-1657.50f,207.90f,-1655.80f,225.30f,-1666.10f,234.50f,-1665.80f,245.30f,-1663.60f,248.70f,-1662.20f,325.60f,-1530.60f,345.50f,-1543.10f,308.90f,-1602,315.10f,-1605.80f,293.70f,-1642.50f,286,-1652.90f,278.70f,-1653.90f,274.90f,-1660.90f,263.10f,-1667.40f,254.20f,-1671,244.90f,-1674.10f,235.90f,-1675.50f,222.80f,-1675.80f,212.50f,-1674.70f,202.20f,-1672.10f,196.40f,-1669,8.90f,-1549.10f,16.90f,-1535.40f,31.90f,-1544.20f},new int[]{88},new int[]{4,2,3,5,6,7,12,10,11,16,14,15,17,18,19,19,20,21,27,25,26,27,28,29,29,30,31,24,32,33,23,34,35,21,36,37,40,19,39,1,41,0,0,42,43,2,4,1,5,7,8,10,12,9,14,16,13,38,21,37,25,27,24,27,29,31,24,33,34,39,19,38,42,0,41,41,4,5,40,12,13,19,40,17,24,27,31,4,41,1,9,40,8,12,40,9,32,24,31,8,41,5,41,8,40,34,23,24,16,40,13,22,23,35,17,40,16,36,22,35,21,38,19,22,36,21}),
            new Plan(new float[]{526.65f,-1414.20f,507.55f,-1379.45f,529.60f,-1368.55f,641.30f,-1555.85f,618.35f,-1568.20f,601.35f,-1541.95f},new int[]{12},new int[]{0,1,2,5,3,4,3,5,0,3,0,2}),
            new Plan(new float[]{632.30f,-1591.20f,631.30f,-1594.95f,631.80f,-1598.80f,633.70f,-1602.20f,636.80f,-1604.65f,640.65f,-1605.75f,654.15f,-1627.95f,653.25f,-1631.70f,653.85f,-1635.50f,655.85f,-1638.85f,658.95f,-1641.25f,662.75f,-1642.25f,671.05f,-1655.55f,619.55f,-1714.20f,589.90f,-1697.15f,589.50f,-1691.75f,587.40f,-1688.20f,584,-1685.80f,579.95f,-1684.95f,576.15f,-1685.70f,574.15f,-1686.75f,564.45f,-1680.60f,558.05f,-1677.15f,557.50f,-1673.60f,555.40f,-1670.10f,552.15f,-1667.70f,547.15f,-1666.80f,544.45f,-1667.40f,532.05f,-1659.60f,571,-1594.25f,601.35f,-1541.95f,618.35f,-1568.20f,626.10f,-1580.55f},new int[]{66},new int[]{7,5,6,10,11,12,15,13,14,19,20,21,21,22,23,26,27,28,29,30,31,1,32,0,5,7,4,13,10,12,9,13,15,18,19,21,29,18,24,29,26,28,32,29,31,29,1,2,8,4,7,13,9,10,23,18,21,26,29,25,1,29,32,17,4,8,16,9,15,24,18,23,29,24,25,9,16,8,18,29,17,17,8,16,3,29,2,4,17,3,29,3,17}),
            new Plan(new float[]{402.55f,-1631.25f,411.95f,-1615.25f,422.40f,-1596.65f,433.80f,-1603.95f,413.85f,-1637.90f},new int[]{10},new int[]{1,2,3,1,4,0,4,1,3}),
            new Plan(new float[]{314.50f,-1639.35f,339.55f,-1625.55f,346.25f,-1637.75f,351.30f,-1635,378.05f,-1683.65f,343.75f,-1701.85f,316.10f,-1653.85f,320.65f,-1651.05f},new int[]{16},new int[]{7,1,2,2,3,4,7,5,6,1,7,0,5,2,4,5,7,2}),
            new Plan(new float[]{392.30f,-1666.85f,399.75f,-1680.35f,381.70f,-1690.30f,374.30f,-1676.80f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-22.50f,-1473.75f,-39,-1505.60f,-45,-1502.45f,-28.50f,-1470.60f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-36.50f,-1526.40f,-45.40f,-1521.55f,-25.15f,-1484.15f,-16.20f,-1489},new int[]{8},new int[]{3,1,2,1,3,0})
        };
        static readonly Plan[] WingsOpen={
            new Plan(new float[]{446.10f,-1364.30f,359.10f,-1215.20f,353.20f,-1205.90f,393.60f,-1182.10f,473.60f,-1322.30f,474.40f,-1320.90f,526.70f,-1414.20f,420.80f,-1596.20f,391.10f,-1578.80f,370.60f,-1613,335.40f,-1618.50f,326.65f,-1613.10f,357.65f,-1561.70f,358.05f,-1560.20f,357.70f,-1558.70f,356.65f,-1557.60f,355.15f,-1557.15f,353.65f,-1557.55f,352.55f,-1558.60f,321.60f,-1609.95f,308.80f,-1602.10f,345.50f,-1543.10f,325.50f,-1530.60f,121.30f,-1409.50f,186.80f,-1392.90f,358.50f,-1496.60f},new int[]{52},new int[]{1,2,3,4,5,6,25,7,8,12,9,10,10,11,12,18,19,20,22,23,24,4,1,3,13,8,12,9,12,8,18,20,21,25,22,24,1,4,0,14,8,13,17,18,21,22,25,21,6,0,4,16,17,21,6,25,0,25,8,14,15,16,21,7,25,6,25,15,21,15,25,14})
        };
        static readonly Plan[] Lower={
            new Plan(new float[]{502.75f,-1493.45f,469.30f,-1549.10f,466.30f,-1553.60f,465.85f,-1554.80f,438.35f,-1600.60f,423.80f,-1591.80f,488.15f,-1484.70f,486.35f,-1483.60f,526.65f,-1414.20f,601.35f,-1541.95f,596.75f,-1549.90f,596.15f,-1549.60f,532.15f,-1658.10f,524.40f,-1653.45f,589.30f,-1545.45f},new int[]{30},new int[]{6,1,2,5,3,4,2,5,6,6,7,8,11,9,10,11,12,13,3,5,2,14,9,11,11,13,14,1,6,0,0,9,14,0,6,8,9,0,8})
        };
        static readonly Plan[] PatioPlan={
            new Plan(new float[]{571.02f,-1594.25f,566.35f,-1602.08f,564.80f,-1604.67f,532.04f,-1659.60f,529.74f,-1658.36f,516.41f,-1650.13f,508.82f,-1645.42f,504.87f,-1642.92f,484.16f,-1629.99f,458.23f,-1614.04f,444.37f,-1605.26f,438.50f,-1601.54f,435.90f,-1605.10f,433.79f,-1603.94f,422.42f,-1596.67f,420.82f,-1596.18f,526.67f,-1414.22f,601.37f,-1541.93f,539.37f,-1564.55f,538.87f,-1562.05f,538.18f,-1559.59f,537.30f,-1557.20f,536.23f,-1554.88f,534.98f,-1552.66f,533.56f,-1550.53f,531.98f,-1548.53f,530.25f,-1546.66f,528.38f,-1544.92f,526.37f,-1543.34f,524.25f,-1541.93f,522.02f,-1540.68f,519.71f,-1539.61f,517.31f,-1538.73f,514.86f,-1538.04f,512.35f,-1537.54f,509.82f,-1537.24f,507.27f,-1537.14f,504.72f,-1537.24f,502.19f,-1537.54f,499.68f,-1538.04f,497.23f,-1538.73f,494.83f,-1539.61f,492.51f,-1540.68f,490.29f,-1541.93f,488.17f,-1543.34f,486.16f,-1544.92f,484.29f,-1546.66f,482.56f,-1548.53f,480.98f,-1550.53f,479.56f,-1552.66f,478.31f,-1554.88f,477.24f,-1557.20f,476.36f,-1559.59f,475.67f,-1562.05f,475.17f,-1564.55f,474.87f,-1567.09f,474.77f,-1569.64f,474.87f,-1572.19f,475.17f,-1574.72f,475.67f,-1577.22f,476.36f,-1579.68f,477.24f,-1582.07f,478.31f,-1584.39f,479.56f,-1586.62f,480.98f,-1588.74f,482.56f,-1590.74f,484.29f,-1592.62f,486.16f,-1594.35f,488.17f,-1595.93f,490.29f,-1597.35f,492.51f,-1598.60f,494.83f,-1599.66f,497.23f,-1600.55f,499.68f,-1601.24f,502.19f,-1601.74f,504.72f,-1602.04f,507.27f,-1602.14f,509.82f,-1602.04f,512.35f,-1601.74f,514.86f,-1601.24f,517.31f,-1600.55f,519.71f,-1599.66f,522.02f,-1598.60f,524.25f,-1597.35f,526.37f,-1595.93f,528.38f,-1594.35f,530.25f,-1592.62f,531.98f,-1590.74f,533.56f,-1588.74f,534.98f,-1586.62f,536.23f,-1584.39f,537.30f,-1582.07f,538.18f,-1579.68f,538.87f,-1577.22f,539.37f,-1574.72f,539.67f,-1572.19f,539.77f,-1569.64f,539.67f,-1567.09f},new int[]{36,196},new int[]{5,2,4,2,3,4,83,5,82,59,11,58,58,11,57,15,54,14,11,12,13,47,15,16,18,0,97,80,5,6,79,6,7,11,59,10,57,11,56,11,13,14,75,7,8,60,10,59,56,11,55,48,15,47,79,7,78,61,10,60,14,55,11,62,10,61,55,14,54,10,62,9,54,15,53,63,9,62,53,15,52,64,9,63,52,15,51,65,9,64,51,15,50,66,9,65,50,15,49,67,9,66,49,15,48,68,9,67,46,47,16,9,68,8,45,46,16,8,68,69,44,45,16,8,69,70,43,44,16,8,70,71,42,43,16,8,71,72,41,42,16,8,72,73,40,41,16,8,73,74,39,40,16,8,74,75,38,39,16,7,75,76,37,38,16,7,76,77,36,37,16,7,77,78,35,36,16,6,79,80,34,35,16,5,80,81,33,34,16,5,81,82,32,33,16,5,83,2,31,32,16,84,2,83,30,31,16,85,2,84,29,30,16,86,2,85,17,29,16,87,2,86,29,17,28,88,2,87,28,17,27,89,2,88,27,17,26,2,89,1,26,17,25,90,1,89,25,17,24,91,1,90,24,17,23,1,91,0,23,17,22,0,91,92,22,17,21,0,92,93,21,17,20,0,93,94,20,17,19,0,94,95,19,17,18,0,95,96,0,18,17,0,96,97}),
            new Plan(new float[]{601.37f,-1541.93f,571.02f,-1594.25f,566.35f,-1602.08f,564.80f,-1604.67f,532.04f,-1659.60f,529.74f,-1658.36f,516.41f,-1650.13f,508.82f,-1645.42f,504.87f,-1642.92f,484.16f,-1629.99f,458.23f,-1614.04f,444.37f,-1605.26f,438.50f,-1601.54f,435.90f,-1605.10f,433.79f,-1603.94f,422.42f,-1596.67f,420.82f,-1596.18f,526.67f,-1414.22f,510.45f,-1597.28f,514.96f,-1596.38f,519.25f,-1594.75f,523.22f,-1592.43f,526.75f,-1589.50f,529.76f,-1586.02f,532.14f,-1582.08f,533.86f,-1577.81f,534.84f,-1573.34f,535.07f,-1568.76f,534.55f,-1564.18f,533.28f,-1559.77f,531.31f,-1555.63f,528.67f,-1551.86f,525.46f,-1548.58f,521.74f,-1545.88f,517.63f,-1543.81f,513.23f,-1542.46f,508.68f,-1541.85f,504.10f,-1542,499.58f,-1542.91f,495.28f,-1544.53f,491.32f,-1546.83f,487.78f,-1549.77f,484.78f,-1553.26f,482.39f,-1557.19f,480.68f,-1561.44f,479.70f,-1565.94f,479.47f,-1570.53f,479.99f,-1575.09f,481.26f,-1579.51f,483.23f,-1583.65f,485.87f,-1587.42f,489.09f,-1590.70f,492.81f,-1593.40f,496.91f,-1595.45f,501.30f,-1596.82f,505.86f,-1597.43f},new int[]{36,112},new int[]{24,1,2,3,4,5,19,7,8,48,11,47,12,47,11,45,15,44,12,13,14,41,16,17,28,0,1,6,3,5,20,6,7,49,11,48,47,12,46,12,14,15,55,8,9,11,49,10,46,12,45,42,16,41,18,8,55,50,10,49,15,45,12,51,10,50,16,44,15,52,10,51,44,16,43,10,52,9,43,16,42,9,52,53,40,41,17,9,53,54,39,40,17,9,54,55,38,39,17,19,8,18,37,38,17,7,19,20,36,37,17,6,20,3,35,36,17,21,3,20,34,35,17,22,3,21,33,34,17,23,3,22,0,33,17,24,3,23,33,0,32,3,24,2,32,0,31,1,24,25,31,0,30,1,25,26,30,0,29,1,26,27,29,0,28,1,27,28}),
            new Plan(new float[]{390.77f,-1669.87f,390.30f,-1672.69f,389.65f,-1675.47f,388.82f,-1678.21f,387.81f,-1680.88f,386.63f,-1683.49f,385.29f,-1686.01f,383.78f,-1688.44f,382.11f,-1690.76f,380.30f,-1692.97f,378.35f,-1695.05f,376.26f,-1697.01f,374.05f,-1698.82f,371.73f,-1700.49f,369.30f,-1702,366.78f,-1703.34f,364.17f,-1704.52f,361.50f,-1705.53f,358.76f,-1706.36f,355.98f,-1707.01f,353.16f,-1707.47f,350.32f,-1707.75f,347.46f,-1707.85f,344.60f,-1707.75f,341.76f,-1707.47f,338.94f,-1707.01f,336.15f,-1706.36f,333.42f,-1705.53f,330.74f,-1704.52f,328.14f,-1703.34f,325.62f,-1702,323.19f,-1700.49f,320.87f,-1698.82f,318.66f,-1697.01f,316.57f,-1695.05f,314.62f,-1692.97f,312.81f,-1690.76f,311.14f,-1688.44f,309.63f,-1686.01f,308.28f,-1683.49f,307.10f,-1680.88f,306.10f,-1678.21f,305.27f,-1675.47f,304.62f,-1672.69f,304.15f,-1669.87f,303.87f,-1667.02f,303.78f,-1664.17f,303.87f,-1661.31f,304.15f,-1658.47f,304.62f,-1655.65f,305.27f,-1652.86f,306.10f,-1650.13f,307.10f,-1647.45f,308.28f,-1644.85f,309.63f,-1642.33f,311.14f,-1639.90f,312.81f,-1637.58f,314.62f,-1635.37f,316.57f,-1633.28f,318.66f,-1631.33f,320.87f,-1629.51f,323.19f,-1627.85f,325.62f,-1626.34f,328.14f,-1624.99f,330.74f,-1623.81f,333.42f,-1622.81f,336.15f,-1621.98f,338.94f,-1621.33f,341.76f,-1620.86f,344.60f,-1620.58f,347.46f,-1620.49f,350.32f,-1620.58f,353.16f,-1620.86f,355.98f,-1621.33f,358.76f,-1621.98f,361.50f,-1622.81f,364.17f,-1623.81f,366.78f,-1624.99f,369.30f,-1626.34f,371.73f,-1627.85f,374.05f,-1629.51f,376.26f,-1631.33f,378.35f,-1633.28f,380.30f,-1635.37f,382.11f,-1637.58f,383.78f,-1639.90f,385.29f,-1642.33f,386.63f,-1644.85f,387.81f,-1647.45f,388.82f,-1650.13f,389.65f,-1652.86f,390.30f,-1655.65f,390.77f,-1658.47f,391.05f,-1661.31f,391.14f,-1664.17f,391.05f,-1667.02f,388.10f,-1658.82f,387.66f,-1656.17f,387.05f,-1653.56f,386.27f,-1650.99f,385.33f,-1648.48f,384.22f,-1646.04f,382.96f,-1643.67f,381.54f,-1641.39f,379.98f,-1639.21f,378.28f,-1637.14f,376.44f,-1635.18f,374.49f,-1633.35f,372.41f,-1631.65f,370.23f,-1630.09f,367.95f,-1628.67f,365.59f,-1627.40f,363.15f,-1626.30f,360.64f,-1625.35f,358.07f,-1624.57f,355.46f,-1623.97f,352.81f,-1623.53f,350.14f,-1623.27f,347.46f,-1623.18f,344.78f,-1623.27f,342.11f,-1623.53f,339.46f,-1623.97f,336.85f,-1624.57f,334.28f,-1625.35f,331.77f,-1626.30f,329.33f,-1627.40f,326.96f,-1628.67f,324.69f,-1630.09f,322.51f,-1631.65f,320.43f,-1633.35f,318.47f,-1635.18f,316.64f,-1637.14f,314.94f,-1639.21f,313.38f,-1641.39f,311.96f,-1643.67f,310.70f,-1646.04f,309.59f,-1648.48f,308.64f,-1650.99f,307.87f,-1653.56f,307.26f,-1656.17f,306.82f,-1658.82f,306.56f,-1661.49f,306.47f,-1664.17f,306.56f,-1666.85f,306.82f,-1669.52f,307.26f,-1672.16f,307.87f,-1674.78f,308.64f,-1677.34f,309.59f,-1679.85f,310.70f,-1682.30f,311.96f,-1684.66f,313.38f,-1686.94f,314.94f,-1689.12f,316.64f,-1691.19f,318.47f,-1693.15f,320.43f,-1694.99f,322.51f,-1696.69f,324.69f,-1698.25f,326.96f,-1699.67f,329.33f,-1700.93f,331.77f,-1702.04f,334.28f,-1702.98f,336.85f,-1703.76f,339.46f,-1704.37f,342.11f,-1704.81f,344.78f,-1705.07f,347.46f,-1705.16f,350.14f,-1705.07f,352.81f,-1704.81f,355.46f,-1704.37f,358.07f,-1703.76f,360.64f,-1702.98f,363.15f,-1702.04f,365.59f,-1700.93f,367.95f,-1699.67f,370.23f,-1698.25f,372.41f,-1696.69f,374.49f,-1694.99f,376.44f,-1693.15f,378.28f,-1691.19f,379.98f,-1689.12f,381.54f,-1686.94f,382.96f,-1684.66f,384.22f,-1682.30f,385.33f,-1679.85f,386.27f,-1677.34f,387.05f,-1674.78f,387.66f,-1672.16f,388.10f,-1669.52f,388.36f,-1666.85f,388.45f,-1664.17f,388.36f,-1661.49f},new int[]{192,384},new int[]{3,186,2,184,3,4,182,5,6,180,7,8,179,9,10,177,11,12,175,13,14,169,18,19,170,17,18,168,19,20,166,21,22,162,26,27,163,25,26,160,27,28,158,29,30,156,31,32,155,33,34,153,35,36,151,37,38,148,39,40,147,41,42,143,44,45,142,45,46,140,48,49,139,49,50,137,50,51,46,141,142,54,135,53,134,55,133,58,130,57,130,58,59,128,61,127,64,125,63,123,64,65,122,66,67,70,119,69,72,116,71,116,72,73,114,74,75,111,77,78,80,108,79,108,80,81,105,82,83,102,85,86,102,86,87,100,88,89,97,90,91,94,191,93,0,189,95,188,0,1,183,4,5,177,10,11,176,12,13,168,20,21,18,169,170,160,28,29,27,161,162,35,154,34,37,152,36,148,40,41,44,144,43,140,47,48,45,142,143,47,140,141,55,134,54,131,57,130,126,61,62,123,66,122,118,70,117,115,73,74,111,78,110,82,106,81,88,100,87,98,89,90,95,190,94,187,2,186,9,179,8,17,171,16,26,162,163,35,153,154,145,43,144,141,46,47,49,139,140,133,56,132,63,125,62,117,71,116,109,79,108,101,87,100,44,143,144,50,138,139,43,145,42,50,137,138,146,42,145,52,137,51,147,42,146,137,52,136,41,147,148,53,136,52,39,148,149,136,53,135,39,149,38,135,54,134,38,149,150,56,133,55,38,150,151,57,132,56,37,151,152,132,57,131,36,152,153,129,130,59,155,34,154,128,129,59,33,155,32,60,128,59,156,32,155,61,128,60,31,156,157,127,61,126,158,31,157,126,62,125,31,158,30,64,124,125,29,158,159,64,123,124,29,159,160,66,123,65,27,160,161,121,122,67,164,25,163,120,121,67,25,164,24,68,120,67,24,164,23,69,120,68,165,23,164,120,69,119,166,23,165,119,70,118,23,166,22,71,117,70,21,166,167,73,115,116,21,167,168,74,114,115,19,168,169,113,114,75,171,17,170,76,113,75,172,16,171,113,76,112,16,172,15,77,112,76,173,15,172,112,77,111,174,15,173,110,78,109,15,174,14,79,109,78,14,174,175,81,107,108,13,175,176,81,106,107,12,176,177,82,105,106,10,177,178,104,105,83,10,178,179,84,104,83,180,8,179,104,84,103,7,180,181,85,103,84,7,181,6,103,85,102,6,181,182,102,87,101,5,182,183,89,99,100,4,183,184,89,98,99,3,184,185,90,97,98,3,185,186,96,97,91,2,187,1,92,96,91,188,1,187,93,96,92,189,0,188,96,93,191,190,95,189,191,94,190})
        };
        static readonly Plan[] Ramps={
            new Plan(new float[]{631.80f,-1598.82f,631.31f,-1594.97f,632.30f,-1591.22f,634.70f,-1588.04f,638.14f,-1586.03f,642.08f,-1585.50f,645.93f,-1586.53f,649.09f,-1588.95f,651.07f,-1592.41f,651.57f,-1596.36f,650.51f,-1600.20f,648.06f,-1603.34f,644.59f,-1605.29f,640.64f,-1605.76f,636.78f,-1604.66f,633.70f,-1602.21f,638.19f,-1598.45f,639.62f,-1599.52f,641.35f,-1599.96f,643.12f,-1599.71f,644.66f,-1598.81f,645.73f,-1597.37f,646.17f,-1595.64f,645.92f,-1593.87f,645.01f,-1592.33f,643.58f,-1591.26f,641.85f,-1590.81f,640.08f,-1591.07f,638.54f,-1591.98f,637.47f,-1593.41f,637.03f,-1595.14f,637.28f,-1596.90f},new int[]{32,64},new int[]{30,1,2,27,4,5,26,5,6,23,7,8,21,9,10,19,11,12,17,13,14,16,15,31,0,31,15,30,2,29,5,26,27,9,22,8,18,12,13,15,16,14,1,31,0,14,16,17,31,1,30,13,17,18,3,29,2,12,18,19,29,3,28,11,19,20,4,28,3,11,20,10,28,4,27,10,20,21,25,26,6,9,21,22,24,25,6,23,8,22,7,24,6,7,23,24}),
            new Plan(new float[]{653.85f,-1635.52f,653.27f,-1631.70f,654.16f,-1627.93f,656.48f,-1624.69f,659.88f,-1622.59f,663.82f,-1621.97f,667.69f,-1622.91f,670.90f,-1625.27f,672.95f,-1628.70f,673.53f,-1632.64f,672.54f,-1636.50f,670.14f,-1639.68f,666.70f,-1641.69f,662.75f,-1642.23f,658.96f,-1641.23f,655.83f,-1638.86f,660.10f,-1635.27f,661.52f,-1636.33f,663.25f,-1636.78f,665.03f,-1636.52f,666.57f,-1635.60f,667.64f,-1634.18f,668.08f,-1632.44f,667.81f,-1630.67f,666.90f,-1629.13f,665.47f,-1628.06f,663.74f,-1627.63f,661.96f,-1627.88f,660.43f,-1628.80f,659.36f,-1630.23f,658.92f,-1631.96f,659.17f,-1633.73f},new int[]{32,64},new int[]{30,1,2,29,2,3,2,29,30,27,5,26,25,6,7,22,9,10,20,10,11,17,13,14,16,14,15,30,0,1,0,31,15,28,29,3,26,6,25,22,10,21,13,17,18,31,0,30,4,28,3,15,31,16,28,4,27,14,16,17,5,27,4,13,18,12,6,26,5,19,12,18,24,25,7,12,19,11,8,24,7,11,19,20,24,8,23,10,20,21,9,23,8,23,9,22}),
            new Plan(new float[]{538.73f,-1681.31f,537.80f,-1678.07f,537.99f,-1674.70f,539.27f,-1671.57f,541.50f,-1669.04f,544.44f,-1667.38f,547.13f,-1666.80f,552.13f,-1667.70f,555.42f,-1670.10f,557.48f,-1673.58f,558.04f,-1677.14f,557.41f,-1680.46f,555.72f,-1683.38f,553.17f,-1685.59f,550.04f,-1686.85f,546.66f,-1687.01f,543.43f,-1686.05f,540.68f,-1684.08f,544.99f,-1679.98f,546.43f,-1681.06f,548.16f,-1681.50f,549.92f,-1681.25f,551.46f,-1680.33f,552.53f,-1678.90f,552.98f,-1677.18f,552.73f,-1675.41f,551.82f,-1673.86f,550.39f,-1672.80f,548.65f,-1672.35f,546.89f,-1672.61f,545.35f,-1673.51f,544.28f,-1674.94f,543.83f,-1676.68f,544.08f,-1678.44f},new int[]{36,68},new int[]{32,1,2,30,4,5,29,5,6,26,8,9,25,9,10,23,11,12,15,20,14,19,15,16,0,18,17,18,0,33,32,2,31,4,30,3,27,8,26,22,12,13,17,18,16,1,33,0,31,3,30,21,14,20,16,18,19,33,1,32,15,19,20,3,31,2,14,21,13,5,29,30,22,13,21,28,29,6,12,22,23,7,28,6,24,11,23,28,7,27,11,24,10,8,27,7,10,24,25,9,25,26}),
            new Plan(new float[]{569.97f,-1697.22f,569.93f,-1693.28f,571.40f,-1689.61f,574.14f,-1686.77f,576.14f,-1685.71f,579.96f,-1684.97f,584.01f,-1685.82f,587.39f,-1688.22f,589.52f,-1691.74f,589.90f,-1697.15f,588.39f,-1700.79f,585.59f,-1703.60f,581.95f,-1705.11f,577.99f,-1705.13f,574.33f,-1703.64f,571.52f,-1700.87f,577.01f,-1698.28f,578.43f,-1699.35f,580.17f,-1699.79f,581.94f,-1699.54f,583.48f,-1698.63f,584.55f,-1697.20f,585,-1695.47f,584.74f,-1693.70f,583.83f,-1692.15f,582.40f,-1691.09f,580.67f,-1690.64f,578.89f,-1690.90f,577.36f,-1691.81f,576.28f,-1693.23f,575.84f,-1694.97f,576.09f,-1696.74f},new int[]{32,64},new int[]{29,1,2,28,4,27,26,5,6,22,8,9,21,9,10,19,11,12,17,13,14,16,15,31,0,31,15,1,29,30,27,5,26,24,8,23,18,13,17,15,16,14,31,0,30,14,16,17,1,30,0,13,18,12,28,29,2,19,12,18,3,28,2,11,19,20,4,28,3,11,20,10,5,27,4,10,20,21,25,26,6,9,21,22,7,25,6,8,22,23,25,7,24,8,24,7})
        };
        static readonly Plan[] TwoName={
            new Plan(new float[]{-47.96f,3.70f,-48.90f,3.70f,-48.90f,4.38f,-46.30f,4.38f,-46.30f,3.70f,-47.24f,3.70f,-47.24f,0.98f,-47.96f,0.98f},new int[]{16},new int[]{0,1,2,5,3,4,5,6,7,3,5,2,5,7,0,0,2,5}),
            new Plan(new float[]{-45.96f,3.48f,-45.96f,4.24f,-45.34f,4.40f,-44.64f,4.40f,-44.28f,4.22f,-44.04f,3.94f,-43.92f,3.42f,-44.04f,2.90f,-44.36f,2.44f,-45.16f,1.62f,-43.90f,1.62f,-43.90f,0.98f,-45.96f,0.98f,-45.96f,1.62f,-44.86f,2.78f,-44.70f,3.08f,-44.66f,3.30f,-44.70f,3.56f,-44.82f,3.72f,-45,3.82f,-45.42f,3.78f},new int[]{42},new int[]{20,1,2,5,17,4,17,5,6,15,7,8,9,10,11,9,12,13,1,20,0,18,4,17,14,9,13,12,9,11,19,20,2,9,14,8,3,19,2,15,8,14,19,3,18,16,7,15,4,18,3,7,16,6,16,17,6}),
            new Plan(new float[]{-37.56f,4.38f,-36.52f,0.98f,-37.24f,0.98f,-37.42f,1.60f,-38.56f,1.60f,-38.74f,0.98f,-39.48f,0.98f,-38.44f,4.38f,-38.38f,2.22f,-37.62f,2.22f,-38,3.58f},new int[]{16,22},new int[]{3,1,2,4,5,6,6,7,8,10,8,7,9,1,3,4,6,8,10,7,0,9,4,8,9,10,0,4,9,3,1,9,0}),
            new Plan(new float[]{-34.26f,1.08f,-34.74f,0.94f,-35.10f,0.90f,-35.50f,0.96f,-35.88f,1.14f,-36.18f,1.50f,-36.32f,2.08f,-36.26f,2.74f,-36.06f,3.18f,-35.70f,3.48f,-35.28f,3.58f,-34.80f,3.54f,-34.56f,3.42f,-34.30f,3.18f,-34.14f,2.86f,-34.04f,2.40f,-34.04f,2.02f,-35.64f,2.02f,-35.60f,1.82f,-35.42f,1.56f,-35.12f,1.44f,-34.60f,1.52f,-34.14f,1.76f,-34.14f,1.12f,-34.74f,2.52f,-34.82f,2.86f,-34.96f,2.98f,-35.10f,3.04f,-35.28f,3.02f,-35.44f,2.94f,-35.60f,2.70f,-35.62f,2.52f},new int[]{48,64},new int[]{20,1,2,18,4,5,17,5,6,9,29,8,28,9,10,26,11,12,25,13,14,24,15,16,24,17,31,21,22,23,1,20,21,4,18,19,30,8,29,25,12,13,17,24,16,0,21,23,24,14,15,14,24,25,1,21,0,12,25,26,3,20,2,11,26,27,20,3,19,11,27,10,4,19,3,10,27,28,5,17,18,9,28,29,31,17,6,8,30,7,7,31,6,31,7,30}),
            new Plan(new float[]{-32.86f,3.10f,-32.68f,3.36f,-32.50f,3.50f,-32.20f,3.58f,-31.96f,3.56f,-31.94f,2.82f,-32.22f,2.92f,-32.48f,2.90f,-32.68f,2.78f,-32.80f,2.54f,-32.84f,2.24f,-32.86f,0.98f,-33.52f,0.98f,-33.52f,3.52f,-32.86f,3.52f},new int[]{30},new int[]{6,2,3,6,3,4,4,5,6,10,11,12,0,13,14,7,2,6,2,7,1,13,10,12,9,13,0,1,7,0,13,9,10,0,7,8,8,9,0}),
            new Plan(new float[]{-29.86f,1.14f,-30.06f,1.02f,-30.60f,0.90f,-31.14f,1.02f,-31.50f,1.30f,-31.72f,1.74f,-31.76f,2.40f,-31.62f,2.98f,-31.34f,3.34f,-30.98f,3.54f,-30.46f,3.58f,-30.06f,3.48f,-29.74f,3.22f,-29.54f,2.86f,-29.44f,2.40f,-29.46f,1.88f,-29.64f,1.40f,-30.36f,1.56f,-30.24f,1.74f,-30.16f,2,-30.16f,2.50f,-30.24f,2.76f,-30.36f,2.92f,-30.54f,3,-30.84f,2.92f,-30.98f,2.76f,-31.04f,2.50f,-31.02f,1.86f,-30.84f,1.56f,-30.60f,1.48f},new int[]{34,60},new int[]{29,1,2,28,4,27,5,27,4,27,5,6,25,7,8,23,9,10,22,11,12,20,13,14,18,15,16,17,0,1,4,28,3,27,6,26,26,7,25,23,11,22,19,15,18,29,3,28,7,26,6,3,29,2,24,25,8,17,1,29,9,24,8,18,0,17,9,23,24,0,18,16,11,23,10,15,19,14,21,22,12,20,14,19,13,21,12,21,13,20}),
            new Plan(new float[]{-26.92f,3.20f,-26.76f,2.90f,-26.66f,2.24f,-26.76f,1.60f,-26.92f,1.28f,-27.12f,1.06f,-27.46f,0.92f,-27.90f,0.98f,-28.26f,1.34f,-28.26f,0,-28.94f,0,-28.94f,3.52f,-28.26f,3.52f,-28.26f,3.14f,-27.90f,3.50f,-27.46f,3.58f,-27.12f,3.44f,-27.66f,1.52f,-27.50f,1.64f,-27.40f,1.86f,-27.36f,2.24f,-27.40f,2.64f,-27.50f,2.84f,-27.66f,2.96f,-27.86f,2.98f,-28.04f,2.92f,-28.22f,2.64f,-28.24f,2,-28.12f,1.64f,-27.96f,1.52f},new int[]{34,60},new int[]{21,2,20,18,3,4,17,5,6,29,7,8,8,9,10,13,11,12,11,26,27,16,23,15,22,16,0,3,19,2,17,7,29,26,11,13,25,26,13,15,23,14,27,10,11,24,25,13,10,27,8,14,24,13,8,27,28,24,14,23,8,28,29,16,22,23,7,17,6,21,22,0,5,17,18,1,21,0,5,18,4,2,21,1,3,18,19,20,2,19}),
            new Plan(new float[]{-25.04f,1.54f,-24.88f,1.68f,-24.76f,1.88f,-24.72f,2.18f,-24.72f,3.52f,-24.04f,3.52f,-24.04f,0.98f,-24.72f,0.98f,-24.72f,1.34f,-25.04f,1,-25.42f,0.90f,-25.82f,1.02f,-25.98f,1.18f,-26.10f,1.42f,-26.18f,1.84f,-26.18f,3.52f,-25.50f,3.52f,-25.48f,1.88f,-25.44f,1.68f,-25.34f,1.56f,-25.18f,1.52f},new int[]{42},new int[]{3,4,5,8,6,7,11,19,10,19,11,12,18,13,14,17,15,16,6,3,5,2,6,8,20,10,19,15,17,14,6,2,3,18,14,17,1,2,8,13,18,12,0,1,8,12,18,19,9,0,8,10,20,9,0,9,20}),
            new Plan(new float[]{-21.36f,1.12f,-21.96f,0.94f,-22.48f,0.90f,-23,1.08f,-23.34f,1.40f,-23.52f,1.88f,-23.52f,2.60f,-23.34f,3.08f,-23.02f,3.42f,-22.50f,3.58f,-22.02f,3.54f,-21.68f,3.34f,-21.46f,3.08f,-21.30f,2.68f,-21.26f,2.02f,-22.86f,2.02f,-22.78f,1.72f,-22.56f,1.50f,-22.26f,1.44f,-21.82f,1.52f,-21.36f,1.76f,-21.96f,2.52f,-22,2.78f,-22.18f,2.98f,-22.42f,3.04f,-22.70f,2.90f,-22.84f,2.52f},new int[]{42,54},new int[]{3,17,2,16,3,4,26,7,25,25,7,8,23,10,11,22,11,12,21,13,14,21,15,26,19,20,0,18,2,17,7,26,6,24,10,23,15,21,14,1,19,0,22,13,21,19,1,18,13,22,12,2,18,1,11,22,23,3,16,17,10,24,9,5,16,4,9,24,8,16,5,15,8,24,25,6,15,5,15,6,26}),
            new Plan(new float[]{-20.76f,0.98f,-20.76f,3.52f,-20.08f,3.52f,-20.08f,3.10f,-19.90f,3.36f,-19.72f,3.50f,-19.42f,3.58f,-19.18f,3.56f,-19.18f,2.82f,-19.52f,2.92f,-19.80f,2.84f,-20.02f,2.54f,-20.08f,2.14f,-20.08f,0.98f},new int[]{28},new int[]{3,1,2,9,5,6,9,6,7,7,8,9,12,13,0,11,1,3,5,9,4,4,9,10,1,12,0,4,10,3,12,1,11,3,10,11}),
            new Plan(new float[]{-18.30f,1,-18.56f,1.12f,-18.64f,1.22f,-18.76f,1.74f,-18.76f,2.94f,-19.10f,2.94f,-19.10f,3.52f,-18.76f,3.52f,-18.76f,4.24f,-18.10f,4.24f,-18.10f,3.52f,-17.38f,3.52f,-17.38f,2.94f,-18.10f,2.94f,-18.06f,1.68f,-18.02f,1.60f,-17.88f,1.56f,-17.44f,1.56f,-17.44f,0.98f},new int[]{38},new int[]{15,1,2,13,3,4,4,5,6,7,8,9,10,11,12,16,17,18,1,15,0,4,6,7,7,9,10,10,12,13,0,16,18,13,4,7,7,10,13,16,0,15,3,13,14,14,15,2,3,14,2}),
            new Plan(new float[]{-14.94f,1.50f,-15.22f,1.14f,-15.58f,0.96f,-16.10f,0.90f,-16.50f,1.02f,-16.82f,1.26f,-17.04f,1.62f,-17.14f,2.24f,-17.04f,2.86f,-16.78f,3.28f,-16.34f,3.54f,-15.82f,3.58f,-15.42f,3.48f,-15.22f,3.34f,-14.94f,2.98f,-14.80f,2.40f,-14.82f,1.88f,-15.96f,1.48f,-15.72f,1.56f,-15.60f,1.74f,-15.52f,2,-15.52f,2.50f,-15.62f,2.80f,-15.80f,2.98f,-16.12f,2.98f,-16.34f,2.76f,-16.42f,2.24f,-16.34f,1.74f,-16.20f,1.56f},new int[]{34,58},new int[]{18,1,2,28,3,4,28,5,27,6,27,5,26,6,7,25,8,9,24,10,11,23,12,13,21,14,15,20,16,0,3,17,2,5,28,4,6,26,27,26,8,25,12,23,11,20,15,16,3,28,17,8,26,7,18,2,17,24,25,9,19,1,18,10,24,9,1,19,0,24,11,23,0,19,20,22,23,13,15,20,21,14,22,13,14,21,22}),
            new Plan(new float[]{-12.92f,0.98f,-12.92f,4.38f,-12.18f,4.38f,-12.18f,0.98f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-10.60f,2.90f,-10.78f,2.60f,-10.82f,2.32f,-10.82f,0.98f,-11.50f,0.98f,-11.50f,3.52f,-10.82f,3.52f,-10.82f,3.14f,-10.50f,3.48f,-10.12f,3.58f,-9.72f,3.48f,-9.56f,3.32f,-9.44f,3.08f,-9.36f,2.64f,-9.36f,0.98f,-10.04f,0.98f,-10.06f,2.62f,-10.10f,2.80f,-10.24f,2.94f,-10.42f,2.96f},new int[]{40},new int[]{2,3,4,7,5,6,10,18,9,18,10,11,17,12,13,16,14,15,5,2,4,1,5,7,9,18,8,14,16,13,5,1,2,17,13,16,0,1,7,12,17,11,19,0,7,11,17,18,8,19,7,19,8,18}),
            new Plan(new float[]{-7.34f,0.98f,-8.20f,1,-8.46f,1.12f,-8.60f,1.36f,-8.66f,1.74f,-8.68f,2.94f,-9,2.94f,-9,3.52f,-8.68f,3.52f,-8.68f,4.24f,-8,4.24f,-8,3.52f,-7.28f,3.52f,-7.28f,2.94f,-8,2.94f,-7.96f,1.68f,-7.88f,1.58f,-7.34f,1.56f},new int[]{36},new int[]{15,2,3,15,3,4,5,6,7,8,9,10,11,12,13,16,17,0,2,15,16,5,7,8,8,10,11,11,13,14,1,16,0,14,5,8,8,11,14,2,16,1,5,14,4,14,15,4}),
            new Plan(new float[]{-4.86f,1.76f,-4.86f,1.12f,-5.46f,0.94f,-5.82f,0.90f,-6.22f,0.96f,-6.68f,1.22f,-6.88f,1.50f,-6.98f,1.74f,-7.02f,2.40f,-6.88f,2.98f,-6.60f,3.34f,-6.18f,3.54f,-5.74f,3.58f,-5.26f,3.42f,-4.96f,3.08f,-4.80f,2.68f,-4.76f,2.02f,-6.34f,2.02f,-6.26f,1.72f,-6.12f,1.56f,-5.94f,1.46f,-5.64f,1.46f,-5.20f,1.56f,-6.34f,2.52f,-5.46f,2.52f,-5.50f,2.78f,-5.66f,2.98f,-5.86f,3.04f,-6.08f,2.98f,-6.26f,2.80f},new int[]{46,60},new int[]{22,1,2,5,19,4,18,5,6,17,8,23,29,9,10,13,26,12,25,13,14,24,15,16,24,17,23,1,22,0,20,4,19,23,9,29,27,12,26,17,24,16,21,22,2,25,15,24,3,21,2,15,25,14,21,3,20,13,25,26,4,20,3,12,27,11,5,18,19,28,11,27,7,18,6,11,28,10,18,7,17,10,28,29,8,17,7,9,23,8}),
            new Plan(new float[]{-4.24f,0.98f,-4.24f,3.52f,-3.56f,3.52f,-3.56f,3.10f,-3.38f,3.36f,-3.22f,3.50f,-2.90f,3.58f,-2.66f,3.56f,-2.66f,2.82f,-2.92f,2.92f,-3.20f,2.90f,-3.42f,2.72f,-3.54f,2.40f,-3.56f,0.98f},new int[]{28},new int[]{3,1,2,9,5,6,9,6,7,7,8,9,12,13,0,12,3,11,10,5,9,5,10,4,1,12,0,4,10,3,3,12,1,3,10,11}),
            new Plan(new float[]{-1.34f,2.94f,-1.48f,2.82f,-1.60f,2.60f,-1.64f,2.32f,-1.64f,0.98f,-2.32f,0.98f,-2.32f,3.52f,-1.64f,3.52f,-1.64f,3.14f,-1.32f,3.48f,-0.94f,3.58f,-0.54f,3.48f,-0.38f,3.32f,-0.26f,3.08f,-0.18f,2.64f,-0.18f,0.98f,-0.86f,0.98f,-0.88f,2.62f,-0.92f,2.80f,-1.02f,2.92f,-1.18f,2.96f},new int[]{42},new int[]{3,4,5,8,6,7,11,19,10,19,11,12,18,13,14,17,15,16,6,3,5,2,6,8,20,10,19,15,17,14,6,2,3,18,14,17,1,2,8,13,18,12,0,1,8,12,18,19,9,0,8,10,20,9,0,9,20}),
            new Plan(new float[]{0.44f,1.20f,0.30f,1.64f,0.32f,2.04f,0.48f,2.34f,0.62f,2.44f,0.98f,2.58f,1.76f,2.60f,1.74f,2.80f,1.60f,2.98f,1.30f,3.04f,0.82f,2.98f,0.48f,2.84f,0.48f,3.46f,1.24f,3.58f,1.74f,3.54f,2.16f,3.34f,2.36f,3,2.44f,2.58f,2.44f,0.98f,1.76f,0.98f,1.76f,1.34f,1.44f,1,1.10f,0.90f,0.66f,1,1.52f,1.52f,1.70f,1.74f,1.76f,2.12f,1.30f,2.12f,1.12f,2.06f,1,1.90f,1,1.60f,1.22f,1.46f},new int[]{48,64},new int[]{3,29,2,29,3,4,28,4,5,1,30,0,10,11,12,15,8,14,7,15,16,25,18,20,18,19,20,23,31,22,30,23,0,2,29,1,4,28,29,13,10,12,9,14,8,18,25,17,22,31,21,30,1,29,27,28,5,10,13,9,23,30,31,6,27,5,14,9,13,24,21,31,27,6,26,15,7,8,21,24,20,6,7,16,20,24,25,17,6,16,26,17,25,6,17,26}),
            new Plan(new float[]{3.62f,2.34f,3.64f,2,3.74f,1.74f,3.92f,1.56f,4.22f,1.48f,4.52f,1.54f,4.80f,1.72f,4.80f,1.04f,4.22f,0.90f,3.74f,0.96f,3.36f,1.14f,3.06f,1.50f,2.94f,1.88f,2.92f,2.40f,3.02f,2.86f,3.24f,3.22f,3.58f,3.48f,4,3.58f,4.38f,3.56f,4.80f,3.44f,4.80f,2.78f,4.58f,2.92f,4.30f,3,4.02f,2.98f,3.82f,2.84f,3.68f,2.62f},new int[]{52},new int[]{5,6,7,10,3,9,2,10,11,14,25,13,25,14,15,23,16,17,22,18,19,19,20,21,8,5,7,4,9,3,0,13,25,22,17,18,19,21,22,5,8,4,17,22,23,9,4,8,24,16,23,10,2,3,16,24,15,1,2,11,15,24,25,12,1,11,13,0,12,1,12,0}),
            new Plan(new float[]{6.06f,3.52f,6.06f,0.98f,5.38f,0.98f,5.38f,3.52f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{6.06f,4.52f,6.06f,3.86f,5.38f,3.86f,5.38f,4.52f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{8.88f,2.10f,8.80f,1.62f,8.54f,1.22f,8.26f,1.02f,7.72f,0.90f,7.34f,0.96f,6.90f,1.22f,6.66f,1.62f,6.56f,2.24f,6.66f,2.86f,6.90f,3.28f,7.34f,3.54f,7.86f,3.58f,8.36f,3.42f,8.58f,3.22f,8.74f,2.98f,8.86f,2.62f,7.48f,1.56f,7.78f,1.50f,8.04f,1.64f,8.14f,1.86f,8.18f,2.34f,8.14f,2.64f,7.96f,2.92f,7.72f,3,7.48f,2.92f,7.30f,2.64f,7.26f,2.24f,7.30f,1.86f},new int[]{34,58},new int[]{19,1,2,18,3,4,17,5,6,28,7,8,26,9,10,7,28,6,8,26,27,24,11,12,23,13,14,22,15,16,20,0,1,18,5,17,26,8,9,25,26,10,13,23,12,21,16,0,28,8,27,11,25,10,6,28,17,25,11,24,5,18,4,24,12,23,19,3,18,22,23,14,3,19,2,15,22,14,1,19,20,22,16,21,0,20,21}),
            new Plan(new float[]{10.46f,2.96f,10.28f,2.90f,10.16f,2.72f,10.06f,2.32f,10.06f,0.98f,9.38f,0.98f,9.38f,3.52f,10.06f,3.52f,10.06f,3.14f,10.38f,3.48f,10.78f,3.58f,11.16f,3.48f,11.34f,3.32f,11.44f,3.08f,11.52f,2.64f,11.52f,0.98f,10.84f,0.98f,10.84f,2.44f,10.78f,2.80f,10.64f,2.94f},new int[]{40},new int[]{3,4,5,8,6,7,11,19,10,18,11,12,18,13,14,17,15,16,6,3,5,2,6,8,10,19,9,15,17,14,6,2,3,18,14,17,1,2,8,13,18,12,0,1,8,11,18,19,9,0,8,0,9,19}),
            new Plan(new float[]{12.26f,1.08f,12.02f,1.48f,12.02f,2.04f,12.18f,2.34f,12.32f,2.44f,12.68f,2.58f,13.46f,2.60f,13.44f,2.80f,13.30f,2.98f,13,3.04f,12.52f,2.98f,12.18f,2.84f,12.18f,3.46f,12.94f,3.58f,13.44f,3.54f,13.86f,3.34f,14.06f,3,14.14f,2.58f,14.14f,0.98f,13.46f,0.98f,13.46f,1.34f,13.28f,1.10f,13.10f,0.98f,12.66f,0.90f,12.94f,1.46f,13.14f,1.46f,13.30f,1.58f,13.40f,1.74f,13.46f,2.12f,12.88f,2.08f,12.72f,1.96f,12.68f,1.78f,12.78f,1.52f},new int[]{48,66},new int[]{30,2,3,30,3,4,30,4,5,2,30,31,10,11,12,15,8,14,7,15,16,27,18,20,18,19,20,25,21,22,32,23,0,2,31,1,1,31,32,29,30,5,13,10,12,9,14,8,18,27,17,24,23,32,1,32,0,6,29,5,10,13,9,23,24,22,29,6,28,14,9,13,25,22,24,15,7,8,21,25,20,6,7,16,20,25,26,17,6,16,20,26,27,6,17,28,28,17,27}),
            new Plan(new float[]{15.46f,0.98f,14.78f,0.98f,14.78f,4.52f,15.46f,4.52f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{22.50f,1.62f,22.32f,1.28f,22.18f,1.16f,21.80f,1,21.56f,0.98f,20.20f,0.98f,20.20f,4.38f,21.70f,4.34f,22.16f,4.16f,22.38f,3.78f,22.42f,3.42f,22.30f,3,22.04f,2.80f,22.30f,2.64f,22.48f,2.30f,22.54f,1.94f,21.58f,3.70f,21.38f,3.78f,20.94f,3.78f,20.94f,3.06f,21.42f,3.06f,21.58f,3.12f,21.66f,3.22f,21.68f,3.54f,21.70f,2.34f,21.52f,2.44f,20.94f,2.46f,20.94f,1.56f,21.52f,1.58f,21.72f,1.70f,21.80f,2.06f},new int[]{32,48,62},new int[]{29,1,2,28,3,4,26,5,6,20,26,19,5,26,27,23,8,9,23,9,10,22,11,12,30,13,14,1,29,0,29,2,3,4,5,27,26,20,25,19,26,6,8,16,7,30,14,15,4,27,28,21,25,20,18,19,6,30,0,29,3,28,29,12,25,21,7,18,6,0,30,15,12,21,22,18,7,17,13,30,24,25,12,24,17,7,16,13,24,12,8,23,16,11,22,10,22,23,10}),
            new Plan(new float[]{24.36f,1.46f,24.80f,1.56f,25.16f,1.76f,25.16f,1.12f,24.56f,0.94f,24.20f,0.90f,23.80f,0.96f,23.34f,1.22f,23.12f,1.50f,23.04f,1.74f,22.98f,2.08f,23,2.60f,23.08f,2.86f,23.26f,3.18f,23.50f,3.42f,23.84f,3.54f,24.16f,3.58f,24.50f,3.54f,24.84f,3.34f,25.12f,2.98f,25.22f,2.68f,25.26f,2.02f,23.66f,2.02f,23.80f,1.62f,24.08f,1.46f,23.94f,2.98f,23.76f,2.80f,23.68f,2.52f,24.56f,2.52f,24.52f,2.78f,24.42f,2.94f,24.20f,3.04f},new int[]{50,64},new int[]{1,2,3,6,24,5,23,6,7,22,8,9,27,12,26,14,26,13,25,14,15,30,17,18,29,18,19,28,20,21,28,22,27,4,1,3,0,5,24,22,9,10,13,26,12,17,30,31,22,28,21,1,4,0,12,27,11,29,20,28,5,0,4,20,29,19,6,23,24,18,29,30,8,23,7,17,31,16,8,22,23,16,31,15,22,10,27,15,31,25,11,27,10,14,25,26}),
            new Plan(new float[]{27.10f,2.90f,26.90f,2.96f,26.68f,2.90f,26.54f,2.72f,26.46f,2.46f,26.46f,0.98f,25.78f,0.98f,25.78f,3.52f,26.46f,3.52f,26.46f,3.14f,26.74f,3.44f,27,3.56f,27.42f,3.54f,27.66f,3.38f,27.84f,3.08f,27.90f,2.64f,27.92f,0.98f,27.22f,0.98f,27.18f,2.76f},new int[]{38},new int[]{4,5,6,9,7,8,12,0,11,0,12,13,18,14,15,15,16,17,7,4,6,3,7,9,1,11,0,18,15,17,7,3,4,0,14,18,2,3,9,14,0,13,1,2,9,11,1,10,10,1,9}),
            new Plan(new float[]{28.54f,0.98f,28.54f,3.52f,29.22f,3.52f,29.22f,0.98f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{28.54f,3.86f,28.54f,4.52f,29.22f,4.52f,29.22f,3.86f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{30.70f,1.60f,30.82f,1.56f,31.26f,1.56f,31.26f,0.98f,30.40f,1,30.16f,1.12f,30,1.36f,29.94f,1.74f,29.94f,2.94f,29.60f,2.94f,29.60f,3.52f,29.94f,3.52f,29.94f,4.24f,30.62f,4.24f,30.62f,3.52f,31.32f,3.52f,31.32f,2.94f,30.62f,2.94f,30.64f,1.68f},new int[]{38},new int[]{1,2,3,18,5,6,18,6,7,8,9,10,11,12,13,14,15,16,4,1,3,5,18,0,8,10,11,11,13,14,14,16,17,1,4,0,8,11,14,5,0,4,17,8,14,17,18,7,8,17,7}),
            new Plan(new float[]{33.88f,2.62f,33.90f,2.10f,33.76f,1.50f,33.48f,1.14f,33.12f,0.96f,32.62f,0.90f,32.20f,1.02f,31.84f,1.30f,31.64f,1.74f,31.58f,2.40f,31.72f,2.98f,32,3.34f,32.36f,3.54f,32.88f,3.58f,33.38f,3.42f,33.70f,3.08f,32.32f,1.86f,32.50f,1.56f,32.70f,1.50f,32.90f,1.52f,33.06f,1.64f,33.16f,1.86f,33.20f,2.24f,33.16f,2.64f,33.06f,2.86f,32.90f,2.98f,32.60f,2.98f,32.44f,2.86f,32.30f,2.50f},new int[]{32,58},new int[]{21,1,2,19,3,4,17,5,6,17,7,16,8,16,7,16,8,9,26,11,12,26,12,13,24,14,15,22,0,1,19,4,5,7,17,6,16,9,28,11,26,27,23,15,0,5,17,18,10,28,9,19,5,18,28,10,27,3,19,20,11,27,10,3,20,2,25,26,13,2,20,21,14,25,13,1,21,22,25,14,24,0,22,23,24,15,23}),
            new Plan(new float[]{36.20f,0.32f,35.76f,0.08f,35.22f,0.04f,35.22f,0.70f,35.56f,0.76f,35.70f,0.90f,35.78f,1.10f,35.78f,4.38f,36.52f,4.38f,36.52f,1.14f,36.42f,0.68f},new int[]{22},new int[]{4,1,2,2,3,4,9,7,8,6,9,10,4,0,1,0,5,10,7,9,6,5,0,4,5,6,10}),
            new Plan(new float[]{38,1.58f,38.24f,1.52f,38.48f,1.68f,38.62f,2.02f,38.64f,3.52f,39.32f,3.52f,39.32f,0.98f,38.64f,0.98f,38.64f,1.34f,38.32f,1,37.98f,0.90f,37.68f,0.94f,37.38f,1.18f,37.26f,1.42f,37.18f,1.84f,37.18f,3.52f,37.86f,3.52f,37.88f,1.82f},new int[]{36},new int[]{3,4,5,8,6,7,11,0,10,0,11,12,17,13,14,14,15,16,6,3,5,3,6,8,1,10,0,17,14,16,3,8,2,0,13,17,1,2,8,13,0,12,9,1,8,10,1,9}),
            new Plan(new float[]{40.74f,0.92f,40.32f,0.94f,39.98f,1.20f,39.84f,1.48f,39.82f,1.74f,39.86f,2.04f,40.02f,2.34f,40.14f,2.44f,40.50f,2.58f,41.28f,2.60f,41.24f,2.86f,41.12f,2.98f,40.94f,3.02f,40.44f,3.02f,40,2.84f,40,3.46f,40.76f,3.58f,41.26f,3.54f,41.60f,3.40f,41.80f,3.20f,41.88f,3,41.96f,2.58f,41.96f,0.98f,41.28f,0.98f,41.28f,1.34f,41.02f,1.04f,40.58f,1.54f,40.88f,1.44f,41.12f,1.58f,41.26f,1.86f,41.28f,2.12f,40.82f,2.12f,40.64f,2.06f,40.50f,1.82f},new int[]{52,68},new int[]{26,1,2,33,3,4,32,6,7,32,7,8,6,33,5,13,14,15,18,11,17,10,18,19,9,21,30,24,22,23,27,25,0,26,3,33,6,32,33,31,32,8,16,13,15,12,17,11,29,22,24,5,33,4,9,31,8,13,16,12,22,29,21,3,26,2,31,9,30,17,12,16,1,26,0,18,10,11,0,26,27,20,10,19,25,27,24,10,20,9,24,27,28,21,9,20,24,28,29,30,21,29}),
            new Plan(new float[]{41.22f,4.70f,41.76f,4.70f,41.06f,3.84f,40.70f,3.84f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{43.64f,2.90f,43.46f,2.78f,43.34f,2.54f,43.28f,2.24f,43.28f,0.98f,42.60f,0.98f,42.60f,3.52f,43.28f,3.52f,43.28f,3.10f,43.46f,3.36f,43.62f,3.50f,43.92f,3.58f,44.18f,3.56f,44.18f,2.82f,43.82f,2.92f},new int[]{30},new int[]{3,4,5,8,6,7,14,10,11,14,11,12,12,13,14,6,3,5,2,6,8,10,14,9,9,14,0,6,2,3,9,0,8,1,2,8,8,0,1}),
            new Plan(new float[]{45.18f,1.62f,45.46f,1.46f,45.96f,1.48f,46.54f,1.76f,46.54f,1.12f,46.06f,0.96f,45.70f,0.90f,45.44f,0.90f,45,1.02f,44.64f,1.30f,44.42f,1.74f,44.36f,2.40f,44.46f,2.86f,44.68f,3.22f,45,3.48f,45.40f,3.58f,45.88f,3.54f,46.22f,3.34f,46.50f,2.98f,46.60f,2.68f,46.64f,2.02f,45.06f,2.02f,45.66f,3.02f,45.48f,3.04f,45.32f,2.98f,45.18f,2.88f,45.06f,2.52f,45.94f,2.52f,45.80f,2.94f},new int[]{44,58},new int[]{2,3,4,7,1,6,1,7,8,0,9,10,26,11,12,24,14,15,22,15,16,28,17,18,27,19,20,27,21,26,5,2,4,2,6,1,21,10,11,14,25,13,27,18,19,21,27,20,6,2,5,18,27,28,0,1,8,17,28,16,9,0,8,16,28,22,0,10,21,15,22,23,11,26,21,24,15,23,25,26,12,14,24,25,13,25,12}),
            new Plan(new float[]{48.90f,2.96f,47.78f,1.56f,48.90f,1.56f,48.90f,0.98f,47,0.98f,47,1.54f,48.12f,2.94f,47.04f,2.94f,47.04f,3.52f,48.90f,3.52f},new int[]{20},new int[]{1,2,3,1,4,5,6,7,8,6,9,0,4,1,3,9,6,8,6,1,5,1,6,0})
        };
        static readonly Plan[] OneName={
            new Plan(new float[]{-14.12f,1.78f,-14.12f,2.12f,-12.84f,2.12f,-12.84f,1.78f,-13.30f,1.78f,-13.30f,0.46f,-13.66f,0.46f,-13.66f,1.78f},new int[]{16},new int[]{4,1,2,2,3,4,4,5,6,1,7,0,4,6,7,1,4,7}),
            new Plan(new float[]{-12.62f,1.74f,-12.62f,2.04f,-12.30f,2.12f,-11.96f,2.12f,-11.96f,0.76f,-11.64f,0.76f,-11.64f,0.46f,-12.62f,0.46f,-12.62f,0.76f,-12.30f,0.76f,-12.30f,1.82f},new int[]{22},new int[]{10,1,2,10,3,4,4,5,6,9,7,8,1,10,0,4,7,9,3,10,2,7,4,6,9,10,4}),
            new Plan(new float[]{-8.92f,2.12f,-8.60f,1.22f,-8.28f,2.12f,-7.84f,2.12f,-7.84f,0.46f,-8.16f,0.46f,-8.16f,1.66f,-8.48f,0.78f,-8.72f,0.78f,-9.02f,1.66f,-9.02f,0.46f,-9.36f,0.46f,-9.36f,2.12f},new int[]{26},new int[]{6,2,3,6,4,5,1,7,8,9,10,11,9,12,0,4,6,3,12,9,11,2,6,1,1,9,0,7,1,6,9,1,8}),
            new Plan(new float[]{-6.52f,0.84f,-6.52f,0.54f,-6.74f,0.46f,-6.92f,0.42f,-7.04f,0.42f,-7.26f,0.48f,-7.36f,0.54f,-7.48f,0.66f,-7.54f,0.84f,-7.58f,1,-7.56f,1.26f,-7.48f,1.48f,-7.32f,1.64f,-7.22f,1.70f,-7.06f,1.72f,-6.82f,1.70f,-6.66f,1.62f,-6.54f,1.42f,-6.46f,1.16f,-6.46f,0.96f,-7.24f,0.96f,-7.20f,0.82f,-7.16f,0.76f,-7.04f,0.70f,-6.96f,0.68f,-6.74f,0.72f,-7.24f,1.22f,-6.80f,1.22f,-6.82f,1.34f,-6.88f,1.42f,-6.94f,1.46f,-7.06f,1.46f,-7.18f,1.38f},new int[]{52,66},new int[]{25,1,2,5,23,4,22,5,6,21,8,20,26,9,10,13,31,12,31,13,14,28,16,17,27,17,18,27,19,20,20,26,27,1,25,0,5,22,23,9,26,20,32,12,31,16,29,15,19,27,18,24,25,2,17,27,28,3,24,2,16,28,29,4,24,3,30,15,29,24,4,23,15,30,14,21,22,6,14,30,31,7,21,6,12,32,11,8,21,7,26,11,32,9,20,8,11,26,10}),
            new Plan(new float[]{-6.60f,2.28f,-6.94f,1.86f,-7.12f,1.86f,-6.86f,2.28f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-5.94f,1.10f,-6.32f,1.70f,-5.98f,1.70f,-5.76f,1.32f,-5.54f,1.70f,-5.20f,1.70f,-5.56f,1.10f,-5.18f,0.46f,-5.52f,0.46f,-5.76f,0.84f,-6,0.46f,-6.34f,0.46f},new int[]{24},new int[]{0,1,2,6,4,5,6,7,8,0,10,11,0,2,3,4,6,3,6,8,9,10,0,9,0,3,6,6,9,0}),
            new Plan(new float[]{-4.98f,1.70f,-4.66f,1.70f,-4.66f,0.46f,-4.98f,0.46f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-4.98f,2.18f,-4.66f,2.18f,-4.66f,1.86f,-4.98f,1.86f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-4.04f,1.26f,-4.08f,1.12f,-4.06f,0.96f,-4,0.80f,-3.88f,0.72f,-3.66f,0.72f,-3.50f,0.82f,-3.50f,0.50f,-3.66f,0.44f,-3.88f,0.42f,-4.02f,0.44f,-4.14f,0.50f,-4.32f,0.66f,-4.40f,0.90f,-4.42f,1.16f,-4.38f,1.32f,-4.32f,1.48f,-4.20f,1.62f,-4.02f,1.70f,-3.88f,1.72f,-3.70f,1.72f,-3.50f,1.66f,-3.50f,1.34f,-3.68f,1.42f,-3.88f,1.44f,-3.98f,1.36f},new int[]{52},new int[]{5,6,7,10,4,9,4,10,11,2,12,13,1,14,15,25,17,18,24,18,19,23,20,21,21,22,23,8,5,7,9,4,8,14,1,13,17,25,16,24,20,23,5,8,4,20,24,19,3,4,11,25,18,24,12,3,11,0,16,25,3,12,2,16,0,15,2,13,1,15,0,1}),
            new Plan(new float[]{-2.16f,1,-2.20f,0.78f,-2.32f,0.58f,-2.46f,0.48f,-2.72f,0.42f,-2.90f,0.44f,-3.04f,0.50f,-3.12f,0.58f,-3.24f,0.78f,-3.30f,1.08f,-3.24f,1.38f,-3.12f,1.58f,-3.04f,1.64f,-2.90f,1.70f,-2.66f,1.72f,-2.54f,1.70f,-2.42f,1.64f,-2.26f,1.48f,-2.18f,1.26f,-2.88f,0.78f,-2.76f,0.70f,-2.60f,0.74f,-2.52f,0.88f,-2.50f,1.04f,-2.52f,1.26f,-2.58f,1.38f,-2.70f,1.44f,-2.84f,1.40f,-2.92f,1.26f,-2.94f,1.12f,-2.92f,0.88f},new int[]{38,62},new int[]{22,1,2,21,3,4,19,5,6,19,7,8,29,9,10,27,11,12,9,29,30,10,28,29,26,13,14,25,15,16,24,17,18,22,0,1,5,20,4,30,8,9,28,10,11,11,27,28,15,25,26,23,18,0,19,8,30,13,27,12,7,19,6,27,13,26,5,19,20,15,26,14,21,4,20,17,25,16,3,21,2,25,17,24,2,21,22,24,18,23,0,22,23}),
            new Plan(new float[]{-0.88f,1.04f,-1.22f,1.04f,-1.22f,1.46f,-0.88f,1.46f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{1.26f,0.76f,1.18f,0.60f,1.10f,0.54f,1.02f,0.50f,0.80f,0.46f,0.14f,0.46f,0.14f,2.12f,0.86f,2.10f,1.08f,2,1.16f,1.92f,1.20f,1.82f,1.22f,1.64f,1.16f,1.44f,1.04f,1.34f,1.16f,1.26f,1.26f,1.10f,1.28f,0.94f,0.80f,1.78f,0.72f,1.82f,0.50f,1.82f,0.50f,1.48f,0.74f,1.48f,0.80f,1.50f,0.84f,1.56f,0.86f,1.70f,0.92f,1,0.86f,1.12f,0.78f,1.18f,0.50f,1.18f,0.50f,0.74f,0.78f,0.76f,0.88f,0.82f,0.92f,0.88f},new int[]{34,50,66},new int[]{31,1,2,30,4,29,28,5,6,21,28,20,5,28,29,24,8,9,24,9,10,23,12,13,25,14,15,32,16,0,31,2,3,4,5,29,28,21,27,20,28,6,8,17,7,12,23,11,25,15,16,4,30,3,22,27,21,19,20,6,31,3,30,13,27,22,7,19,6,32,1,31,13,22,23,19,7,18,1,32,0,27,13,26,18,7,17,25,16,32,11,24,10,8,24,17,26,14,25,24,11,23,14,26,13}),
            new Plan(new float[]{2.16f,0.68f,2.38f,0.74f,2.56f,0.84f,2.56f,0.54f,2.26f,0.44f,2.08f,0.42f,1.88f,0.44f,1.76f,0.50f,1.66f,0.58f,1.56f,0.72f,1.52f,0.84f,1.50f,1,1.50f,1.26f,1.56f,1.44f,1.62f,1.54f,1.74f,1.64f,1.90f,1.72f,2.06f,1.72f,2.24f,1.70f,2.40f,1.62f,2.54f,1.42f,2.58f,1.28f,2.60f,0.96f,1.82f,0.96f,1.84f,0.88f,1.90f,0.78f,2.02f,0.70f,1.96f,1.44f,1.86f,1.34f,1.84f,1.22f,2.26f,1.22f,2.24f,1.34f,2.20f,1.42f,2.08f,1.46f},new int[]{54,68},new int[]{1,2,3,6,26,5,26,6,7,24,9,10,23,10,11,14,28,13,28,14,15,27,16,17,31,19,20,33,18,32,30,22,23,23,29,30,4,1,3,0,5,26,24,10,23,29,13,28,19,32,18,22,30,21,1,4,0,12,29,11,31,20,21,21,30,31,5,0,4,19,31,32,25,26,7,18,33,17,8,25,7,27,17,33,9,25,8,16,27,15,25,9,24,15,27,28,23,11,29,13,29,12}),
            new Plan(new float[]{3.50f,1.40f,3.40f,1.42f,3.30f,1.40f,3.22f,1.30f,3.20f,1.18f,3.18f,0.46f,2.86f,0.46f,2.86f,1.70f,3.18f,1.70f,3.18f,1.52f,3.32f,1.66f,3.46f,1.72f,3.66f,1.70f,3.78f,1.62f,3.86f,1.48f,3.90f,1.28f,3.90f,0.46f,3.56f,0.46f,3.54f,1.32f},new int[]{38},new int[]{4,5,6,9,7,8,0,11,12,0,12,13,18,14,15,15,16,17,7,4,6,3,7,9,1,11,0,18,15,17,7,3,4,0,14,18,2,3,9,14,0,13,10,2,9,11,1,10,2,10,1}),
            new Plan(new float[]{4.20f,0.46f,4.20f,1.70f,4.54f,1.70f,4.54f,0.46f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{4.20f,1.86f,4.20f,2.18f,4.54f,2.18f,4.54f,1.86f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{5.24f,0.76f,5.32f,0.74f,5.52f,0.74f,5.52f,0.46f,5.10f,0.46f,4.98f,0.54f,4.92f,0.64f,4.88f,0.84f,4.88f,1.42f,4.72f,1.42f,4.72f,1.70f,4.88f,1.70f,4.88f,2.06f,5.22f,2.06f,5.22f,1.70f,5.56f,1.70f,5.56f,1.42f,5.22f,1.42f,5.22f,0.80f},new int[]{38},new int[]{1,2,3,0,5,6,18,6,7,8,9,10,11,12,13,14,15,16,4,1,3,5,0,4,8,10,11,11,13,14,14,16,17,1,4,0,8,11,14,6,18,0,17,8,14,17,18,7,8,17,7}),
            new Plan(new float[]{6.80f,1.26f,6.82f,1,6.74f,0.72f,6.60f,0.54f,6.44f,0.44f,6.18f,0.42f,5.98f,0.48f,5.82f,0.62f,5.70f,0.84f,5.68f,1.14f,5.74f,1.44f,5.88f,1.62f,6.06f,1.70f,6.32f,1.72f,6.44f,1.70f,6.56f,1.64f,6.72f,1.48f,6.04f,0.88f,6.14f,0.74f,6.22f,0.70f,6.32f,0.72f,6.40f,0.78f,6.44f,0.88f,6.48f,1.08f,6.44f,1.26f,6.40f,1.38f,6.32f,1.44f,6.18f,1.44f,6.10f,1.38f,6.04f,1.20f},new int[]{34,60},new int[]{22,2,21,19,4,5,19,5,6,7,18,6,18,7,17,17,7,8,11,28,10,28,11,12,26,14,15,25,15,16,2,22,1,4,20,3,6,18,19,9,17,8,29,10,28,26,15,25,4,19,20,17,9,29,21,3,20,10,29,9,3,21,2,27,28,12,23,1,22,13,27,12,1,23,0,27,13,26,24,0,23,14,26,13,0,24,16,24,25,16}),
            new Plan(new float[]{7.92f,0.14f,7.84f,0.08f,7.72f,0.02f,7.46f,0,7.46f,0.32f,7.62f,0.36f,7.68f,0.42f,7.72f,0.52f,7.74f,2.12f,8.08f,2.12f,8.08f,0.54f,8.04f,0.32f},new int[]{24},new int[]{5,1,2,2,3,4,10,8,9,7,10,11,5,0,1,2,4,5,8,10,7,0,5,6,6,7,11,0,6,11}),
            new Plan(new float[]{8.80f,0.76f,8.92f,0.72f,9.04f,0.80f,9.12f,0.96f,9.12f,1.70f,9.46f,1.70f,9.46f,0.46f,9.12f,0.46f,9.12f,0.64f,8.96f,0.48f,8.80f,0.42f,8.66f,0.44f,8.50f,0.56f,8.44f,0.68f,8.42f,0.88f,8.40f,1.70f,8.74f,1.70f,8.76f,0.86f},new int[]{36},new int[]{3,4,5,8,6,7,0,10,11,0,11,12,17,13,14,14,15,16,3,6,8,1,10,0,17,14,16,6,3,5,0,13,17,2,3,8,13,0,12,1,2,8,10,1,9,9,1,8}),
            new Plan(new float[]{10.14f,0.42f,9.94f,0.44f,9.88f,0.46f,9.76f,0.56f,9.70f,0.70f,9.70f,0.82f,9.70f,0.98f,9.78f,1.12f,9.86f,1.18f,10.02f,1.24f,10.40f,1.26f,10.38f,1.38f,10.32f,1.44f,10.24f,1.46f,10,1.44f,9.78f,1.36f,9.78f,1.66f,10.16f,1.72f,10.40f,1.70f,10.56f,1.64f,10.66f,1.54f,10.70f,1.44f,10.74f,1.24f,10.74f,0.46f,10.40f,0.46f,10.40f,0.64f,10.28f,0.48f,10.02f,0.86f,10.04f,0.80f,10.06f,0.72f,10.14f,0.68f,10.20f,0.68f,10.32f,0.74f,10.40f,0.88f,10.40f,1.02f,10.18f,1.02f,10.10f,0.98f,10.04f,0.94f},new int[]{54,76},new int[]{29,2,3,29,3,4,37,6,7,36,8,9,4,28,29,6,37,27,14,15,16,19,12,18,11,19,20,10,22,34,25,23,24,30,26,0,2,29,1,6,27,5,37,7,8,8,36,37,17,14,16,13,18,12,33,23,25,30,0,1,28,5,27,35,36,9,14,17,13,23,33,22,5,28,4,10,35,9,18,13,17,1,29,30,35,10,34,19,11,12,26,30,31,21,11,20,26,31,25,11,21,10,25,31,32,22,10,21,25,32,33,34,22,33}),
            new Plan(new float[]{10.38f,2.28f,10.64f,2.28f,10.30f,1.86f,10.12f,1.86f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{11.56f,1.40f,11.46f,1.34f,11.40f,1.22f,11.38f,1.08f,11.38f,0.46f,11.04f,0.46f,11.04f,1.70f,11.38f,1.70f,11.38f,1.50f,11.46f,1.62f,11.54f,1.68f,11.70f,1.72f,11.82f,1.72f,11.82f,1.36f,11.64f,1.40f},new int[]{30},new int[]{3,4,5,8,6,7,14,10,11,14,11,12,12,13,14,6,3,5,2,6,8,10,0,9,10,14,0,6,2,3,9,0,8,1,2,8,8,0,1}),
            new Plan(new float[]{12.26f,0.88f,12.30f,0.78f,12.44f,0.70f,12.68f,0.70f,12.96f,0.84f,12.96f,0.54f,12.74f,0.46f,12.56f,0.42f,12.42f,0.42f,12.22f,0.48f,12.04f,0.62f,11.94f,0.84f,11.90f,1.14f,11.96f,1.38f,12.06f,1.56f,12.22f,1.68f,12.42f,1.72f,12.64f,1.70f,12.82f,1.62f,12.94f,1.42f,13,1.28f,13.02f,0.96f,12.24f,0.96f,12.60f,1.42f,12.54f,1.46f,12.46f,1.46f,12.38f,1.44f,12.30f,1.38f,12.24f,1.22f,12.68f,1.22f,12.66f,1.34f},new int[]{46,62},new int[]{3,4,5,8,2,7,2,8,9,0,10,11,28,12,13,26,15,16,24,16,17,30,18,19,29,20,21,29,22,28,6,3,5,3,7,2,22,11,12,27,15,26,29,19,20,22,29,21,7,3,6,19,29,30,1,2,9,18,30,23,10,1,9,18,23,17,1,10,0,17,23,24,0,11,22,16,24,25,12,28,22,26,16,25,27,28,13,15,27,14,14,27,13}),
            new Plan(new float[]{14.12f,1.42f,13.58f,0.74f,14.12f,0.74f,14.12f,0.46f,13.20f,0.46f,13.20f,0.74f,13.74f,1.42f,13.22f,1.42f,13.22f,1.70f,14.12f,1.70f},new int[]{20},new int[]{1,2,3,1,4,5,6,7,8,6,9,0,4,1,3,9,6,8,6,1,5,1,6,0})
        };
    }
}
