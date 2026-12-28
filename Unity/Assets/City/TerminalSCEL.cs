using UnityEngine;

namespace ReCivil
{
    // Arturo Merino Benítez, Santiago. Survey data © OpenStreetMap
    // contributors, ODbL. Cross sections and references in docs/santiago.md.
    public sealed class TerminalSCEL : Form
    {
        public const double Lat=-33.4013925,Lon=-70.7935450;
        public const double TowerLat=-33.3921295731,TowerLon=-70.7939808562;
        const float TowerX=-40.4603f,TowerZ=1029.9912f;
        static readonly Vector3 Axis=Pt(.9989674f,.0454325f).normalized;
        static readonly Vector3 Across=-Right(Axis);
        static Vector3 P(float x,float z)=>Axis*x+Across*z;
        const int Copper=0x834938,RedMetal=0x9a5944;
        const int Ledger=0x797e82,Silver=0xc0c7c9,Burnished=0x725541,Green=0x347475;
        const int Basalt=0x535453,Porcelain=0xe6e3dc,Ink=0x274579,Cloud=0xf7f5ee;
        const int Chalk=0xd1ccc5,Graphite=0x393d40,Charcoal=0x222b30;
        const int Pearl=0xf1f0e9,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x497b81,Ice=0x88a4a7,Pane=0x304651,Night=0x283b47;
        const int Limestone=0xe2dac8,Concrete=0xaaa79e,Paver=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalSCEL(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var s=new TerminalSCEL(target,origin,radians,detail);
            s.Grade();
            s.International();
            s.Hub();
            s.National();
            s.Promenade();
            s.Viaducts();
            s.Boarding();
        }
        public static void BuildTower(Batch target,Vector3 origin,float radians,bool detail)
        {
            new TerminalSCEL(target,origin,radians,detail).Tower();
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

        void Grade()
        {
            foreach(Plan p in Ground){
                Storey(p,-3.29f,.89f,0x706d67,43);
                Storey(p,.89f,5.61f,0x777a77,40,false,true);
                Cap(p,5.61f,0x898b87,43);
            }
            foreach(Plan p in Podium){
                Storey(p,-3.18f,.68f,Ledger,43);
                Storey(p,.68f,5.21f,0x3e4e56,18,true);
                Cap(p,5.21f,Seam,43);
            }
            // The four arms crossing the apron meet the ends of the
            // international piers. G and H run back to the domestic hall.
            for(int j=0;j<Spine.Length;j++){
                Plan p=Spine[j];
                float roof=j<4?15.42f:14.07f;
                Cap(p,5.76f,Shadow,41,true);
                Storey(p,5.76f,6.89f,0x91928e,43);
                Storey(p,6.89f,9.86f,0x445963,18,true);
                Storey(p,9.86f,10.69f,0xa3a7a7,40);
                Storey(p,10.69f,roof-.88f,j<4?0x76483e:0x55696c,j<4?40:18);
                Layer(p,roof-.88f,roof,0xc4c3bd,40);
                if(high)StoreyBand(p,roof-.28f,roof+.46f,Pearl);
                int first=0;
                foreach(int end in p.End){
                    for(int i=first;i<end;i+=2){
                        Vector3 a=At(p.Rim,i),b=At(p.Rim,i+2==end?first:i+2);
                        float l=(b-a).magnitude;
                        if(l<17.21f)continue;
                        Vector3 u=(b-a).normalized,n=Right(u);
                        int bays=Mathf.Max(1,Mathf.RoundToInt(l/18.28f));
                        for(int k=0;k<bays;k++){
                            Vector3 c=a+u*(l*(k+.5f)/bays),v=c+n*2.21f;
                            if((high||k%2==0)&&Free(v,5.29f)){
                                Beam(v-Y(3),v+Y(6.39f),high?.63f:.88f,0xb0b2b1,43,high?7:4);
                                if(high)foreach(int sign in Both)
                                    Beam(v+Y(3.67f),v+u*sign*3.12f+Y(5.91f),.28f,Chalk,43,5);
                            }
                            if(!high)continue;
                            Girder(c-u*.29f+Y(roof+.32f),c+u*.29f+Y(roof+.32f),.91f,roof-5.65f,0xb4b7b3,41);
                            if(j<4&&k%3==1){
                                Vector3 t=v+n*1.57f;
                                Girder(t-u*4.13f+Y(roof+.56f),t+u*4.13f+Y(roof+.56f),4.13f,.66f,0x575e5e,41);
                                for(int m=-2;m<=2;m++){
                                    Vector3 w=t+u*m*1.54f;
                                    Girder(w-n*2.13f+Y(roof+.78f),w+n*2.13f+Y(roof+.78f),.51f,.39f,Aluminium,41);
                                }
                            }
                        }
                    }
                    first=end;
                }
            }
        }

        // C and E share the longer western module. The low points along
        // one edge are opposite the high points on the other. Pitch and
        // phase follow the staggered bridge vestibules, about 84 m apart.
        static float Crest(float x,float z,float align)
        {
            return 19.87f-2.46f*Mathf.Sin(.0491f*z)*Mathf.Cos((x-align)*.07480f)-.00104f*z*z;
        }
        static Vector3 R(float x,float z,float centre,float align,float h=0)=>P(x,z+centre)+Y(Crest(x,z,align)+h);
        static Vector3 CrestNormal(float x,float z,float align)
        {
            float dx=.184008f*Mathf.Sin(.0491f*z)*Mathf.Sin((x-align)*.0748f);
            float dz=-.120786f*Mathf.Cos(.0491f*z)*Mathf.Cos((x-align)*.0748f)-.00208f*z;
            return (Y(1)-Axis*dx-Across*dz).normalized;
        }
        void WaveDeck(float start,float stop,float centre,float align)
        {
            int nx=Mathf.CeilToInt((stop-start)/(high?4.09f:10.53f)),nz=high?10:4;
            const float width=32.19f;
            for(int i=0;i<nx;i++){
                float a=Mathf.Lerp(start,stop,i/(float)nx),b=Mathf.Lerp(start,stop,(i+1f)/nx);
                for(int j=0;j<nz;j++){
                    float u=width*(2f*j/nz-1),v=width*(2f*(j+1)/nz-1);
                    Vector3 p=R(a,u,centre,align),q=R(a,v,centre,align),s=R(b,v,centre,align),t=R(b,u,centre,align);
                    int k=m.V.Count;
                    Quad(p,q,s,t,0xd7dddf,40);
                    m.Normals[k]=Rotate(CrestNormal(a,u,align),yaw);m.Normals[k+1]=Rotate(CrestNormal(a,v,align),yaw);
                    m.Normals[k+2]=Rotate(CrestNormal(b,v,align),yaw);m.Normals[k+3]=Rotate(CrestNormal(b,u,align),yaw);
                    if(j==0||j==nz-1||i==0||i==nx-1)
                        Quad(p-Y(.69f),t-Y(.69f),s-Y(.69f),q-Y(.69f),0xb7b5af,41);
                    if(j==0)Fascia(p,t,Across);
                    if(j==nz-1)Fascia(s,q,-Across);
                    if(i==0)Fascia(q,p,Axis);
                    if(i==nx-1)Fascia(t,s,-Axis);
                    if(high&&i%10==4)Girder(p+Y(.092f),q+Y(.092f),.33f,.17f,Aluminium,41);
                }
            }
            // The outer frame carries the clerestory and folded shade.
            foreach(int sign in Both){
                float z=sign*28.72f;
                for(int i=0;i<nx;i++){
                    float a=Mathf.Lerp(start+1.97f,stop-1.97f,i/(float)nx),b=Mathf.Lerp(start+1.97f,stop-1.97f,(i+1f)/nx);
                    Vector3 p=R(a,z,centre,align,-.49f),q=R(b,z,centre,align,-.49f);
                    Vector3 s=P(a,z+centre)+Y(12.72f),t=P(b,z+centre)+Y(12.72f);
                    if(sign>0)Quad(s,t,q,p,0x314a55,18);else Quad(t,s,p,q,0x314a55,18);
                    if(!high)continue;
                    Beam(s-Y(6.61f),p,.153f,Silver,41,4);
                    Girder(p+Across*sign*.96f,q+Across*sign*.96f,2.43f,.29f,Pearl,41);
                    if(i%3==1){
                        Vector3 o=s-Y(6.58f);
                        // The C-21 frame elevation shows a 15 degree rake.
                        Vector3 tip=p+Across*sign*2.06f;
                        Beam(tip-(Y(1)+Across*sign*.26795f)*(tip.y-o.y),tip,.227f,Zinc,41,6);
                        Beam(p+Across*sign*2.19f,p-Across*sign*1.42f,.182f,Pearl,41,5);
                    }
                }
                float edge=sign<0?start+1.97f:stop-1.97f;
                for(int i=0;i<nz;i++){
                    float u=28.72f*(2f*i/nz-1),v=28.72f*(2f*(i+1)/nz-1);
                    Vector3 c=R(edge,u,centre,align,-.46f),d=R(edge,v,centre,align,-.46f);
                    Vector3 a=P(edge,u+centre)+Y(12.71f),b=P(edge,v+centre)+Y(12.71f);
                    if(sign>0)Quad(b,a,c,d,0x38535e,18);else Quad(a,b,d,c,0x38535e,18);
                    if(high)Beam(a-Y(6.51f),c,.162f,Zinc,41,5);
                }
            }
            if(!high)return;
            for(float x=align-4*84;x<stop-13;x+=42){
                if(x<start+13)continue;
                Vector3 p=P(x,centre);
                Girder(p-Axis*5.18f+Y(20.29f),p+Axis*5.18f+Y(20.29f),3.14f,.54f,0xa9b3b8,41);
                Girder(p-Axis*4.95f+Y(20.46f),p+Axis*4.95f+Y(20.46f),2.71f,.26f,0x667b83,16);
                for(int k=-2;k<=2;k++)Girder(p+Axis*(1.94f*k)-Across*1.47f+Y(20.61f),p+Axis*(1.94f*k)+Across*1.47f+Y(20.61f),.17f,.19f,Silver,41);
            }
        }
        void Fascia(Vector3 p,Vector3 q,Vector3 inward)
        {
            Quad(p,q,q-Y(.69f),p-Y(.69f),0xa6a9aa,41);
            if(high)Girder(p+Y(.069f)-inward*.04f,q+Y(.069f)-inward*.04f,.27f,.27f,Porcelain,41);
        }
        void International()
        {
            WaveDeck(-447.48f,-148.19f,176.74f,-382.03f);
            WaveDeck(151.89f,392.91f,177.69f,210.91f);
            WaveDeck(-446.92f,-147.97f,-180.97f,-380.64f);
            WaveDeck(148.79f,392.45f,-180.45f,210.51f);
            foreach(Plan p in Pier){
                Cap(p,5.59f,Shadow,41,true);
                Storey(p,5.59f,7.19f,0x525f62,40);
                Storey(p,7.19f,12.03f,0x354e59,18,true);
                Storey(p,12.03f,12.96f,0x7b8586,40);
                Cap(p,12.93f,0x58666a,41);
                if(high){
                    StoreyBand(p,7.04f,7.31f,Silver);
                    StoreyBand(p,12.48f,12.89f,0xc6c3ba);
                }
            }
        }

        // The international hall has three broad lobes across its front.
        // An east-west section is continued across the narrower throat.
        static float Summit(float x)
        {
            return 23.84f+2.76f*Mathf.Cos(x*.02817f)+2.15f*Mathf.Exp(-.00137f*(Mathf.Abs(x)-164)*(Mathf.Abs(x)-164));
        }
        static Vector3 SkinPoint(int i)=>P(Skin[i*2],Skin[i*2+1])+Y(Summit(Skin[i*2]));
        static Vector3 SkinNormal(int i)
        {
            float x=Skin[i*2];
            return (Y(1)-Axis*(Summit(x+.5f)-Summit(x-.5f))).normalized;
        }
        void Hub()
        {
            for(int j=0;j<Faces.Length;j+=3){
                int a=Faces[j],b=Faces[j+1],c=Faces[j+2],k=m.V.Count;
                Vector3 p=SkinPoint(a),q=SkinPoint(b),r=SkinPoint(c);
                Triangle(p,q,r,0xd9dfe2,40);
                m.Normals[k]=Rotate(SkinNormal(a),yaw);
                m.Normals[k+1]=Rotate(SkinNormal(b),yaw);
                m.Normals[k+2]=Rotate(SkinNormal(c),yaw);
                Triangle(p-Y(.86f),r-Y(.86f),q-Y(.86f),0xbfc0b9,41);
            }
            Plan shell=Wall[0];
            Cap(shell,5.6f,0x7b8385,41,true);
            Storey(shell,5.6f,6.58f,0x756f69,43);
            Storey(shell,6.58f,10.15f,0x375260,18,true);
            Storey(shell,10.15f,11.17f,0x717575,41);
            RoofEdge(Core[0],true);
            RoofEdge(shell,false);
            foreach(int sign in Both){
                float d=sign*46.1f;
                Girder(P(d,-36.91f)+Y(Summit(d)+.18f),P(d,153.5f)+Y(Summit(d)+.18f),.71f,.35f,0xb5bbbc,41);
                float x=sign*89.63f;
                Girder(P(x,79.84f)+Y(Summit(x)+.19f),P(x,148.25f)+Y(Summit(x)+.19f),.56f,.41f,0xb4b6b4,41);
                // Arrivals and parking transfers emerge at two external
                // lift buildings. Each passage has its own open truss.
                Vector3 v=P(sign*54.4f,-53.9f);
                Girder(v-Axis*5.86f+Y(20.85f),v+Axis*5.86f+Y(20.85f),7.06f,14.96f,0xa2a197,43);
                Girder(v-Axis*2.26f+Y(20.62f)-Across*3.46f,v+Axis*2.26f+Y(20.62f)-Across*3.46f,1.23f,14.69f,0x3c5a60,18);
                Girder(v+Axis*4.92f*sign+Y(20.66f),v+Axis*5.89f*sign+Y(20.66f),7.9f,15.38f,0xbcb9ac,43);
                Walkway(v,v+Across*29.39f,13.12f,6.35f);
                if(high){
                    for(int j=1;j<5;j++)
                        Girder(v-Axis*6.01f+Y(5.83f+j*3.61f),v+Axis*6.01f+Y(5.83f+j*3.61f),8.44f,.39f,0x989b97,41);
                }
                // The garage transfers pass between the ground road and
                // the upper departure viaduct, leaving both lanes open.
                float link=sign<0?-67.93f:79.14f;
                Walkway(P(link,143.46f),P(link,198.42f),5.72f,5.08f,3.51f);
                if(sign==1)Girder(v-Axis*4.87f+Y(6.31f),v+Axis*4.87f+Y(6.31f),2.13f,8.11f,0x807f73,43);
                else{
                    // A local service exit passes diagonally below this side.
                    Vector3 foot=P(-58.08f,-54.26f);
                    Drum(high?10:6,1.02f,.97f,-2.39f,6.14f,Concrete,43,foot.x,foot.z);
                    Beam(foot+Y(4.92f),v+Axis*3.45f+Y(6.18f),.31f,Silver,41,6);
                }
            }
            for(int i=-1;i<=1;i++)Light(i*64.59f,103.32f,13.07f,20.71f,5.57f);
            Light(0,66.67f,12.98f,19.72f,5.36f);
            Light(0,-8.91f,12.93f,19.78f,5.36f);
            foreach(int sign in Both){
                Light(sign*22.9f,15.44f,12.94f,19.81f,5.41f);
                Light(sign*22.9f,40.83f,12.94f,19.81f,5.41f);
            }
            Forecourt();
            if(high)Nameplate();
        }
        void Forecourt()
        {
            // Deep curved glazing across the main entrance. Freestanding
            // portal columns follow the setback behind the road frontage.
            const int n=26;
            for(int i=0;i<n;i++){
                float x=-52.14f+104.28f*i/n,u=x+104.28f/n;
                Vector3 a=P(x,SignZ(x)+.44f),c=P(u,SignZ(u)+.44f);
                Girder(a+Y(5.91f),c+Y(5.91f),.67f,6.76f,0x385259,18);
                if(!high)continue;
                Girder(a+Y(4.09f),c+Y(4.09f),1.09f,.23f,0xa4a9a4,41);
                Beam(a-Across*.45f-Y(1.59f),a-Across*.45f+Y(5.88f),.147f,Silver,41,5);
                if(i%4!=2)continue;
                Vector3 v=(a+c)*.5f-Across*.62f;
                Beam(v-Y(2.11f),v+Y(6.62f),.36f,Pearl,41,7);
                Girder(v-Axis*3.06f+Y(4.21f),v+Axis*3.06f+Y(4.21f),2.28f,.47f,0xb1b4b3,41);
            }
        }
        void RoofEdge(Plan p,bool edge)
        {
            for(int i=0;i<p.End[0];i+=2){
                Vector3 a=At(p.Rim,i),b=At(p.Rim,(i+2)%p.End[0]);
                float l=(b-a).magnitude;
                if(l<.04f)continue;
                Vector3 d=(b-a).normalized,n=-Right(d);
                int bays=Mathf.Max(1,Mathf.CeilToInt(l/(high?4.71f:8.43f)));
                for(int j=0;j<bays;j++){
                    Vector3 u=a+d*(l*j/bays),v=a+d*(l*(j+1)/bays);
                    float x=Vector3.Dot(u,Axis),z=Vector3.Dot(u,Across);
                    Vector3 c=u+Y(Summit(x)),e=v+Y(Summit(Vector3.Dot(v,Axis)));
                    if(edge){
                        Quad(c-Y(.96f),e-Y(.96f),e,c,0xbcc3c6,41);
                        if(high&&l>1.56f)Girder(c+Y(.11f),e+Y(.11f),.29f,.37f,0x777e80,41);
                        continue;
                    }
                    bool shade=Mathf.Abs(x)>54&&z<106;
                    Quad(u+Y(11.17f),v+Y(11.17f),e-Y(.63f),c-Y(.63f),shade?Copper:0x365460,shade?40:18);
                    if(!high||l/bays<1.5f)continue;
                    if(shade){
                        for(int k=0;k<5;k++){
                            float h=12.41f+1.45f*k;
                            Girder(u+n*.27f+Y(h),v+n*.27f+Y(h),.67f,.33f,k%2==0?RedMetal:0x693a32,41);
                        }
                        Beam(u+n*.34f+Y(11.23f),c+n*.34f-Y(.86f),.142f,0x694038,41,5);
                    }else{
                        Beam(u+Y(11.04f),c-Y(.79f),.122f,0x909da1,41,5);
                        for(int k=0;k<3;k++){
                            float y=14.04f+2.82f*k;
                            Girder(u+Y(y),v+Y(y),.41f,.18f,0x72878b,41);
                        }
                        if(z>130||z<-17){
                            Vector3 pole=u+n*.92f;
                            Beam(pole+Y(10.47f),c+n*.84f-Y(.67f),.194f,Porcelain,41,6);
                            if(i%4==0)Beam(pole+Y(10.58f),e+n*.91f-Y(.88f),.149f,Zinc,41,5);
                        }
                    }
                }
            }
        }
        // A hood rises above the south-facing arc of glass and settles
        // back into the roof. A smaller lip remains at the trailing joint.
        static Vector3 Lantern(float x,float z,float w,float depth,float h,float f,float t)
        {
            float dx=w*f*(1-.57f*t*t);
            float height=h*Mathf.Sqrt(Mathf.Max(0,1-f*f))*(1-t*t);
            return P(x+dx,z+depth*t)+Y(Summit(x+dx)+.19f+height);
        }
        void Light(float x,float z,float w,float depth,float h)
        {
            int nx=high?18:8,ns=high?8:3;
            for(int j=0;j<nx;j++){
                float a=Mathf.Sin(Mathf.PI*(j/(float)nx-.5f)),b=Mathf.Sin(Mathf.PI*((j+1f)/nx-.5f));
                Vector3 p=Lantern(x,z,w,depth,h,a,0),q=Lantern(x,z,w,depth,h,b,0);
                Vector3 u=P(x+w*a,z)+Y(Summit(x+w*a)-.12f),v=P(x+w*b,z)+Y(Summit(x+w*b)-.12f);
                Quad(p,q,v,u,0x354b57,18);
                if(high){
                    Girder(p+Y(.169f),q+Y(.169f),.44f,.34f,0xbec6cc,41);
                    if(j%2==1&&p.y-u.y>.69f)Beam(p-Across*.11f,u-Across*.11f,.092f,Slate,41,5);
                }
                for(int k=0;k<ns;k++){
                    float r=(k+1f)/ns;
                    Vector3 s=Lantern(x,z,w,depth,h,a,r),t=Lantern(x,z,w,depth,h,b,r);
                    Quad(p,s,t,q,0xabb9c5,40);
                    if(j==0)Quad(s,p,p-Y(.44f),s-Y(.44f),Silver,41);
                    if(j==nx-1)Quad(q,t,t-Y(.44f),q-Y(.44f),Silver,41);
                    if(k==ns-1)Quad(t,s,s-Y(.44f),t-Y(.44f),Silver,41);
                    if(high&&j==nx/2)Girder(p+Y(.078f),s+Y(.078f),.15f,.17f,Silver,41);
                    p=s;q=t;
                }
            }
        }

        // Strokes are read left to right by a viewer south of the hall.
        // Each pair is a point on a 4 by 6 construction grid, top to bottom.
        static string Letter(char c)
        {
            switch(c){
                case 'A':return "062046 1434";
                case 'B':return "06003041423344453606 0333";
                case 'D':return "06002041452606";
                case 'E':return "40000646 0333";
                case 'G':return "41301001051636454323";
                case 'I':return "0040 2026 0646";
                case 'Í':return "0040 2026 0646";
                case 'M':return "0600244046";
                case 'N':return "06004640";
                case 'O':return "103041453616050110";
                case 'P':return "06003041423303";
                case 'R':return "06003041423303 2346";
                case 'S':return "413010010213334445361605";
                case 'T':return "0040 2026";
                case 'U':return "000516364540";
                case 'Z':return "00400646";
                default:return "";
            }
        }
        static float SignZ(float x)
        {
            float r=Mathf.Abs(x);
            return -44.83f+.00402f*r*r;
        }
        static Vector3 Stroke(float x,float y)=>P(x,SignZ(x))+Y(23.21f-y*.403f);
        void Nameplate()
        {
            const string title="AEROPUERTO ARTURO MERINO BENÍTEZ DE SANTIAGO";
            for(int i=0;i<title.Length;i++){
                if(title[i]==' ')continue;
                float x=(i-title.Length*.5f)*1.93f;
                foreach(string stroke in Letter(title[i]).Split(' ')){
                    for(int j=2;j<stroke.Length;j+=2){
                        Vector3 p=Stroke(x+(stroke[j-2]-'0')*.337f,stroke[j-1]-'0');
                        Vector3 q=Stroke(x+(stroke[j]-'0')*.337f,stroke[j+1]-'0');
                        Beam(p,q,.117f,0xe0e2df,41,5);
                    }
                }
                if(title[i]=='Í')Beam(Stroke(x+.59f,-.83f),Stroke(x+1.07f,-1.61f),.104f,Pearl,41,5);
            }
        }

        // National hall. The two circular ends project towards the forecourt.
        // The narrower end wings have a raised span over the central gallery.
        void National()
        {
            for(int i=0;i<3;i++){
                Plan p=Domestic[i];
                float h=i==2?18.78f:16.14f;
                Cap(p,5.59f,Seam,41,true);
                Storey(p,5.59f,6.58f,0x898a87,40);
                Storey(p,6.58f,10.13f,0x3b5e68,18,true);
                Storey(p,10.13f,11.04f,0xb5b2aa,41);
                Storey(p,11.04f,h-.79f,0x395361,18,true);
                Layer(p,h-.79f,h,0xb4b6b8,40);
                if(high){
                    StoreyBand(p,10.12f,10.47f,0xd5d4cb);
                    StoreyBand(p,h-.79f,h+.36f,0xc6c6c0);
                    StoreyBand(p,14.36f,14.73f,0x86999d);
                }
            }
            Rotunda(-195.71f,512.09f,26.64f);
            Rotunda(201.18f,514.12f,25.78f);
            Barrel(-172.06f,153.79f,509.43f,25.11f,18.54f,4.46f,14);
            Barrel(-443.28f,-246.62f,541.54f,11.82f,16.07f,2.85f,10);
            Barrel(218.71f,392.82f,543.12f,12.28f,16.08f,3.25f,9);
            Girder(P(-165.81f,482.67f)+Y(18.73f),P(153.71f,482.67f)+Y(18.73f),6.31f,1.23f,0xd6d6cd,40);
            // Landside branching posts, with the ground-level through road below.
            for(int i=0;i<=12;i++){
                Vector3 p=P(-154.43f+i*24.47f,481.16f);
                Beam(p+Y(10.41f),p+Y(12.54f),.68f,0xbfbeb7,43,high?8:5);
                foreach(int sign in Both){
                    Vector3 q=p+Axis*sign*7.41f+Y(17.95f);
                    Beam(p+Y(11.74f),q,.42f,Porcelain,41,high?7:4);
                    if(high)Beam(q,p+Y(17.82f),.161f,0xabc1c4,41,5);
                }
            }
            if(high){
                Equipment(P(-154.15f,553.34f),P(141.11f,553.34f),18.79f,14,5.84f);
                Girder(P(-162.42f,541.18f)+Y(19.64f),P(152.72f,541.18f)+Y(19.64f),4.92f,.98f,0x6d898e,16);
                for(int i=0;i<27;i++){
                    float x=-162.12f+i*11.98f;
                    Girder(P(x,538.53f)+Y(19.84f),P(x,543.91f)+Y(19.84f),.36f,.47f,Silver,41);
                }
            }
        }
        void Rotunda(float x,float z,float r)
        {
            Vector3 p=P(x,z);
            int sides=high?44:16;
            Drum(sides,r,r,5.63f,18.93f,0x426171,18,p.x,p.z);
            Drum(sides,r+.91f,r+.91f,18.92f,19.91f,Silver,41,p.x,p.z);
            Drum(sides,r+.79f,r+.79f,19.91f,20.01f,0x858885,40,p.x,p.z);
            float cap=r*.43f;
            Drum(sides,cap,cap*.81f,20.01f,21.12f,0x755d63,16,p.x,p.z);
            Drum(sides,.81f*cap,.42f*cap,21.12f,21.84f,0x8a7479,16,p.x,p.z);
            Drum(sides,.42f*cap,.23f,21.84f,22.06f,0x917f82,16,p.x,p.z);
            if(!high)return;
            for(int j=0;j<3;j++)Drum(sides,r+.63f,r+.63f,7.24f+j*3.78f,8.23f+j*3.78f,0xc0c1b9,40,p.x,p.z);
            for(int i=0;i<24;i++){
                Vector3 v=P(Mathf.Cos(i*Mathf.PI/12),Mathf.Sin(i*Mathf.PI/12));
                Vector3 c=p+v*(r+.19f);
                Beam(c+Y(5.68f),c+Y(19.14f),.219f,Chalk,43,6);
                Beam(p+v*cap+Y(20.14f),p+v*.83f*cap+Y(21.25f),.086f,Aluminium,41,5);
                Beam(p+v*.83f*cap+Y(21.25f),p+v*.41f*cap+Y(21.96f),.086f,Aluminium,41,5);
                Beam(p+v*.41f*cap+Y(21.96f),p+Y(22.16f),.086f,Aluminium,41,5);
            }
        }
        void Barrel(float a,float b,float z,float r,float low,float rise,int spans)
        {
            int n=high?16:6;
            for(int j=0;j<n;j++){
                float t=2f*j/n-1,w=t+2f/n;
                float u=low+rise*(1-t*t),v=low+rise*(1-w*w);
                Vector3 p=P(a,z+r*t)+Y(u),q=P(a,z+r*w)+Y(v);
                Vector3 d=Axis*(b-a);
                Quad(p,q,q+d,p+d,0xd6d8d4,40);
                Quad(p,p-Y(.46f+u-low),q-Y(.46f+v-low),q,0x4c646c,18);
                Quad(q+d,q+d-Y(.46f+v-low),p+d-Y(.46f+u-low),p+d,0x4c646c,18);
                int stride=high?1:spans;
                for(int i=0;i<=spans;i+=stride){
                    Vector3 s=Axis*((b-a)*i/spans)+Y(.19f);
                    Girder(p+s,q+s,i%3==0?1.37f:.48f,.52f,i%3==0?Porcelain:Aluminium,41);
                }
            }
        }

        void Walkway(Vector3 a,Vector3 b,float deck,float w,float height=4.26f)
        {
            Vector3 d=(b-a).normalized,n=Right(d);
            Girder(a+Y(deck+.08f),b+Y(deck+.08f),w,.79f,0xb6b6b3,43);
            Girder(a+Y(deck+height),b+Y(deck+height),w+.19f,.48f,Silver,40);
            if(!high){
                Girder(a+Y(deck+height-.28f),b+Y(deck+height-.28f),w-.48f,height-.28f,Pane,18);
                return;
            }
            int count=Mathf.CeilToInt((b-a).magnitude/4.93f);
            foreach(int sign in Both){
                Vector3 u=n*sign*(w*.5f-.08f);
                Girder(a+u+Y(deck+1.16f),b+u+Y(deck+1.16f),.19f,1.28f,0x49636b,18);
                for(int i=0;i<count;i++){
                    Vector3 p=Vector3.Lerp(a,b,i/(float)count)+u,q=Vector3.Lerp(a,b,(i+1f)/count)+u;
                    Beam(p+Y(deck),p+Y(deck+height-.28f),.119f,Silver,41,5);
                    Beam(p+Y(deck+(i%2==0?.17f:height-.38f)),q+Y(deck+(i%2==0?height-.38f:.17f)),.167f,Pearl,41,5);
                }
            }
        }
        void Promenade()
        {
            // Two long car parks with shop and stair blocks on top.
            // The row of smaller buildings between them remains independent.
            for(int i=1;i<=2;i++){
                Plan p=Extra[i];
                Cap(p,5.19f,0x777974,43,true);
                Storey(p,5.19f,10.08f,0x40515b,18,true);
                Layer(p,10.08f,10.73f,0x928e83,43);

                StoreyBand(p,6.68f,7.42f,0xc1b9a8);
                StoreyBand(p,10.12f,11.38f,0xc1b9a8);
                float x=i==1?-93.48f:103.26f;
                // Clear the mapped grade entrances at both ends. The
                // low belt follows only the uninterrupted side elevations.
                foreach(int side in Both){
                    float xx=x+30.69f*side;
                    int start=-1;
                    for(int j=0;j<=113;j++){
                        bool clear=j<113&&Free(P(xx,203.09f+2*j),4.08f);
                        if(clear&&start<0)start=j;
                        if(clear||start<0)continue;
                        Girder(P(xx,202.09f+2*start)+Y(3.84f),P(xx,202.09f+2*j)+Y(3.84f),1.27f,.71f,0xc1b9a8,43);
                        start=-1;
                    }
                }
                if(high){
                    // Raised planters sit on the roof promenade. Long slots
                    // between them leave an uninterrupted pedestrian axis.
                    for(int j=0;j<6;j++)foreach(int side in Both){
                        float xx=x+side*19.34f,z=209.12f+j*10.98f;
                        Girder(P(xx,z)+Y(11.18f),P(xx,z+7.26f)+Y(11.18f),5.89f,.51f,0xbdb7a5,43);
                        Girder(P(xx,z+.39f)+Y(11.36f),P(xx,z+6.98f)+Y(11.36f),5.09f,.24f,j%2==0?0x687a4a:0x596e46,35);
                    }
                    for(int j=0;j<7;j++){
                        Vector3 a=P(x-6.54f,203.29f+j*11.29f);
                        Girder(a+Y(13.69f),a+Axis*12.87f+Y(13.69f),4.43f,.34f,0xbdb9ac,41);
                        foreach(int k in Both){
                            Vector3 v=a+Axis*(6.42f+5.71f*k);
                            Beam(v+Y(10.7f),v+Y(13.47f),.124f,Porcelain,41,5);
                        }
                    }
                }
                if(high)for(int j=0;j<20;j++){
                    Vector3 v=P(x,194.73f+12.48f*j);
                    foreach(int k in Both){
                        Vector3 u=v+Axis*(k*30.81f);
                        Girder(u-Across*.48f+Y(10.68f),u+Across*.48f+Y(10.68f),1.21f,5.62f,0xaea795,43);
                    }
                    if(j>6)continue;
                    Girder(v-Axis*30.05f+Y(10.81f),v+Axis*30.05f+Y(10.81f),.35f,.095f,0xada798,43);
                }
            }
            for(int j=4;j<=24;j++){
                Plan p=Extra[j];
                float lo=j>=10&&j<24?10.71f:5.14f;
                float h=j<10?11.04f:j>=22&&j!=24?15.91f:j==24?6.51f:14.63f;
                Storey(p,lo,h-.74f,j<10?0x858980:0x80695b,40);
                Layer(p,h-.74f,h,0xa09b90,40);
                if(high&&j<22)StoreyBand(p,h-.23f,h+.33f,0xc3bdb3);
            }
            // Holiday Inn occupies the north end of the public axis.
            Plan hotel=Extra[0];
            Cap(hotel,5.19f,0x9f9789,43,true);
            Storey(hotel,5.19f,22.59f,0x3b505b,18,true);
            Layer(hotel,22.59f,23.27f,0xabada7,40);
            for(int i=0;i<=5;i++){
                float h=5.29f+i*3.52f;
                if(high||i%2==0)StoreyBand(hotel,h-.93f,h+.47f,i==0?Silver:0xc1af96);
            }
            if(high){
                Equipment(P(-36.61f,380.76f),P(33.71f,380.76f),23.27f,6,3.83f);
                Equipment(P(-17.17f,404.17f),P(26.85f,404.17f),23.27f,4,3.68f);
            }
            Plan bus=Extra[3];
            Layer(bus,6.58f,7.21f,0xa5a9a5,40);
            Cap(bus,6.58f,Shadow,41,true);
            for(int i=0;i<10;i++)foreach(int k in Both){
                Vector3 v=P(-184.63f+k*8.68f,269.24f+12.48f*i);
                if(!Free(v))continue;
                Beam(v-Y(3.09f),v+Y(6.84f),high?.29f:.47f,0xd1cbc1,41,high?7:4);
                if(high)foreach(int m in Both)Beam(v+Y(4.48f),v+Across*m*3.15f+Y(6.71f),.181f,Silver,41,5);
            }
            foreach(int sign in Both){
                float x=sign<0?-38.97f:47.81f;
                Walkway(P(x,442.39f),P(x,485.21f),5.69f,3.99f,3.26f);
                Vector3 end=P(x,442.59f);
                Girder(end-Axis*2.53f+Y(9.12f),end+Axis*2.53f+Y(9.12f),4.84f,9.89f,0x566873,18);
                Girder(end-Axis*2.81f+Y(9.42f),end+Axis*2.81f+Y(9.42f),5.12f,.47f,Silver,41);
                if(high)foreach(int k in Both){
                    Vector3 post=end+Axis*k*2.38f-Across*2.38f;
                    Beam(post-Y(1.76f),post+Y(9.22f),.187f,Porcelain,41,6);
                }
            }
            // Raised departure curbs stop at the inside edge of the ramps.
            Girder(P(-111.68f,153.78f)+Y(10.71f),P(117.86f,151.71f)+Y(10.71f),21.49f,.89f,0xaaa797,43);
            Girder(P(-123.61f,476.14f)+Y(10.41f),P(129.61f,476.71f)+Y(10.41f),19.19f,.79f,0xb3ad9e,43);
            if(high)for(int j=0;j<18;j++){
                float x=-105.41f+j*12.91f;
                Vector3 v=P(x,153.18f);
                if(!Free(v,4.8f))continue;
                Beam(v-Y(2.42f),v+Y(10.22f),.478f,0xbbb8af,43,7);
                foreach(int sign in Both)
                    Beam(v+Y(7.06f),v+Axis*sign*3.18f+Y(10.12f),.274f,0xbeb7ac,43,6);
            }
        }

        // The ten-level square shaft is separate from the terminals. Its
        // two smaller glazed stages sit inside a splayed exterior cage.
        void Tower()
        {
            Box(12.17f,12.09f,-3.76f,43.95f,0xb9b0a0,43,0,0,.0217f);
            Box(12.69f,12.63f,41.27f,42.21f,0xa9a191,43,0,0,.0217f);
            if(high){
                for(int j=1;j<10;j++){
                    float h=4.29f*j;
                    Box(12.22f,12.14f,h-.16f,h+.08f,0xa69d8c,43,0,0,.0217f);
                }
                foreach(int k in Both){
                    Vector3 a=P(k*6.15f,1.69f);
                    Girder(a-Across*.43f+Y(42.36f),a+Across*.43f+Y(42.36f),.42f,44.28f,0x938977,43);
                }
            }
            const int sides=8;
            Drum(sides,7.11f,8.86f,42.13f,44.31f,0xa59b8b,43,0,0);
            Drum(sides,9.11f,9.11f,44.29f,45.03f,0x9c9b91,41,0,0);
            Drum(sides,8.61f,8.61f,45.02f,48.23f,0x45555e,18,0,0);
            Drum(sides,8.73f,9.92f,48.23f,49.65f,0x9a978c,43,0,0);
            Drum(sides,12.98f,13.12f,49.65f,50.17f,0xb8b6ab,41,0,0);
            Drum(sides,10.84f,12.31f,50.16f,54.38f,0x2e4554,18,0,0);
            Drum(sides,12.43f,13.47f,54.36f,55.78f,0xb9b6ad,41,0,0);
            Drum(sides,13.48f,13.48f,55.78f,56.32f,0x969589,40,0,0);
            for(int j=0;j<sides;j++){
                float a=Mathf.PI*2*j/sides,b=Mathf.PI*2*(j+1)/sides;
                Vector3 u=Pt(Mathf.Cos(a),Mathf.Sin(a)),v=Pt(Mathf.Cos(b),Mathf.Sin(b));
                Beam(u*6.07f+Y(40.88f),u*12.86f+Y(49.77f),high?.271f:.39f,0xb5b2ab,41,high?7:4);
                if(!high)continue;
                Beam(u*12.86f+Y(49.78f),u*13.28f+Y(55.74f),.161f,Pearl,41,6);
                Beam(u*8.58f+Y(44.92f),u*8.58f+Y(48.35f),.124f,Silver,41,5);
                for(int k=0;k<3;k++){
                    Vector3 m=Vector3.Lerp(u,v,k/3f);
                    Beam(m*10.94f+Y(50.18f),m*12.49f+Y(54.52f),.109f,Aluminium,41,5);
                    Beam(m*12.99f+Y(50.08f),m*12.99f+Y(51.21f),.069f,Pearl,41,4);
                    Beam(m*13.24f+Y(56.25f),m*13.24f+Y(57.41f),.066f,Silver,41,4);
                }
                foreach(float y in new[]{50.61f,51.21f,56.69f,57.41f}){
                    float r=y>53?13.24f:12.99f;
                    Beam(u*r+Y(y),v*r+Y(y),.063f,Pearl,41,4);
                }
            }
            Drum(9,2.12f,1.62f,56.29f,57.53f,0xc3c0ba,41,0,0);
            Beam(Y(57.44f),Y(59.88f),.28f,Ledger,41,6);
            Girder(P(-4.27f,0)+Y(60),P(4.27f,0)+Y(60),.74f,.61f,Porcelain,41);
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
        // The domestic departures frontage is tagged as layer 4. Its
        // ascending and descending approaches are on layer 1. Test those
        // independently so a crossing flyover keeps the correct alignment.
        public static RoadFloor BridgeFloor(Vector2 origin)=>DriveFloor(origin,false);
        public static RoadFloor UpperFloor(Vector2 origin)=>DriveFloor(origin,true);
        static RoadFloor DriveFloor(Vector2 origin,bool upper)
        {
            var deck=new RoadFloor.Deck();
            for(int i=0;i<Drive.Length;i++){
                if((i==4)!=upper)continue;
                float[] lane=Drive[i];float r=Sizes[i][0]*.5f;
                for(int j=3;j<lane.Length;j+=3){
                    Vector3 a=Route(lane,j-3),b=Route(lane,j);
                    Vector3 u=Edge(lane,j-3,r),v=Edge(lane,j,r);
                    deck.Quad(a-u,b-v,b+v,a+u);
                }
            }
            return deck.Build(origin,upper?RoadFloor.Levels.Fourth:RoadFloor.Levels.First);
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
                        if(j==3&&i%3==2||j==lane.Length-3&&i%3==0)continue;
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

        // The fixed half of each bridge is a separate surveyed finger.
        // Paired arms share its head, access cores and floodlighting frame.
        void Boarding()
        {
            foreach(Plan p in Head){
                Cap(p,5.62f,Seam,41,true);
                Storey(p,5.62f,6.97f,0x959991,41);
                Storey(p,6.97f,10.15f,0x435966,18,true);
                Layer(p,10.15f,11.26f,0xb2b7b6,40);
                if(!high)continue;
                Vector3 c=Vector3.zero;
                for(int j=0;j<p.Rim.Length;j+=2)c+=At(p.Rim,j);
                c*=2f/p.Rim.Length;
                float z=Vector3.Dot(c,Across);
                float centre=z>370?544:z>0?177:-181;
                float extent=0,span=0;
                for(int j=0;j<p.Rim.Length;j+=2){
                    Vector3 v=At(p.Rim,j)-c;
                    extent=Mathf.Max(extent,Mathf.Abs(Vector3.Dot(v,Across)));
                    span=Mathf.Max(span,Mathf.Abs(Vector3.Dot(v,Axis)));
                }
                c+=Across*(z>centre?1:-1)*(extent-2.13f);
                if(Free(c,3.69f))Drum(10,1.09f,.94f,-3.04f,5.91f,0x9f9e94,43,c.x,c.z);
                float h=centre>500?21.7f:24.52f;
                if(span>3.09f)Girder(c-Axis*span+Y(11.63f),c+Axis*span+Y(11.63f),4.66f,5.89f,0xa0a49f,40);
                foreach(int sign in Both){
                    Vector3 root=c+Axis*(span-.28f)*sign;
                    Beam(root+Y(5.91f),root+Y(h+.32f),.22f,Pearl,41,6);
                    Beam(root+Y(11.17f),c+Y(13.82f),.119f,Zinc,41,5);
                }
                Girder(c-Axis*span+Y(h-.78f),c+Axis*span+Y(h-.78f),.65f,.4f,0xb1b6b8,41);
                Girder(c-Axis*span+Y(h+.12f),c+Axis*span+Y(h+.12f),.46f,.24f,Porcelain,41);
                for(int j=0;j<5;j++){
                    Vector3 t=c+Axis*((j-2)*span*.36f);
                    Girder(t-Across*.25f+Y(h-.18f),t+Across*.27f+Y(h-.29f),span*.33f,.58f,0x7f9093,41);
                }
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

        // The tower has its own grade. Coordinates for both masks stay
        // in the original east/north frame supplied by the airport loader.
        public static bool Covers(float east,float north)
        {
            float dx=east-TowerX,dz=north-TowerZ;
            if(dx*dx+dz*dz<=13.54f*13.54f)return true;
            if(east<-530||east>460||north<-325||north>698)return false;
            foreach(Plan p in Shell)if(p.Has(east,north))return true;
            foreach(Plan p in Extra)if(p.Has(east,north))return true;
            foreach(float[] p in Arms)if(NearPath(p,east,north,2.23f))return true;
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
        static readonly float[] Skin=new float[]{-182.61f,-9.31f,-180,19.63f,-180,-23.52f,-183.14f,-1.08f,-182.78f,6.71f,-181.63f,14.47f,-180.37f,19.63f,-174,-24.36f,-179.85f,-24.36f,-174,19.63f,-168,-24.36f,-168,19.63f,-162,-24.36f,-162,19.63f,-156,-24.36f,-156,19.63f,-150,-23.38f,-154.66f,-24.20f,-154.66f,-24.36f,-150,19.40f,-151.52f,19.63f,-144.67f,-22.45f,-144,18.48f,-144,-22.42f,-138,17.56f,-138,-22.16f,-133.57f,16.89f,-132,-21.90f,-132,16.72f,-126,16.10f,-126,-21.64f,-120,15.65f,-120,-21.53f,-122.20f,-21.47f,-121.61f,15.64f,-114,15.68f,-114,-21.70f,-113.70f,15.68f,-108,-21.87f,-108,16.10f,-110.20f,150.06f,-108,150.06f,-108,78.75f,-111.85f,78.46f,-102,-22.04f,-102,16.54f,-105.12f,78.96f,-102,150.07f,-102,78.64f,-98.54f,16.79f,-96,-22.47f,-98.81f,-22.13f,-96,17.21f,-96,150.08f,-96,78.02f,-90,-23.19f,-90,18.18f,-93.08f,150.08f,-90,150.35f,-90,77.40f,-87.45f,18.59f,-84,-24.38f,-88.06f,-23.42f,-84,19.49f,-87.78f,77.17f,-84,150.86f,-84,76.31f,-78,-25.79f,-78,21.04f,-78,151.37f,-78,74.79f,-79.46f,75.29f,-72.43f,29.62f,-72,30.70f,-72,-27.21f,-76.61f,21.40f,-72,152.06f,-72,72.73f,-73.98f,151.72f,-66.43f,46.97f,-66,49.02f,-66,-28.91f,-68.05f,-28.14f,-69.04f,38.18f,-66,153.10f,-66,70.08f,-71.38f,72.52f,-60,154.14f,-63.53f,68.96f,-60,-31.18f,-64.90f,54.20f,-54,155.19f,-54,-33.44f,-48,156,-48,-35.71f,-51.58f,155.60f,-42,-37.85f,-43.35f,-37.47f,-42,156.66f,-36,157.32f,-36,-39.54f,-30,157.98f,-30,-41.22f,-24,-42.45f,-28.92f,-41.53f,-24,158.23f,-29.05f,158.08f,-18,-43.54f,-18.30f,-43.51f,-18,158.41f,-12,158.59f,-12,-44.14f,-6,158.77f,-6,-44.73f,0,-44.85f,-3.35f,-44.99f,0,158.95f,6,158.67f,6,-44.59f,0.22f,158.95f,12,158.37f,12,-44.32f,18,-43.65f,13.50f,-44.26f,18,158.07f,24,-42.80f,23.47f,-42.91f,23.79f,157.78f,24,157.76f,30,-41.48f,30,157.10f,36,-39.87f,33.28f,-40.75f,36,156.44f,42,-37.93f,42,155.63f,39.33f,156.07f,47.91f,-36.01f,48,-35.98f,48,154.63f,54,-33.48f,54,153.63f,60,-30.97f,60,152.62f,62.20f,-30.06f,66,42.51f,66,-28.75f,64.21f,60.45f,66,151.62f,66,69.17f,64.44f,52.33f,64.88f,68.62f,65.57f,44.17f,72,72.09f,72,150.62f,72,25.75f,72,-26.68f,67.44f,36.87f,70.02f,29.75f,72.97f,72.56f,78,149.62f,78,74.30f,78,21.61f,78,-25.18f,72.47f,-26.52f,73.42f,22.89f,81.41f,75.48f,84,148.62f,84,76.11f,84,19.95f,83.60f,-23.82f,84,-23.76f,90,77.56f,86.32f,148.23f,90,148.21f,90,18.73f,90,-22.81f,84.19f,19.90f,90.12f,77.59f,96,148.17f,96,78.32f,96,17.59f,96,-21.97f,94.90f,-22.03f,95.10f,17.70f,98.98f,78.68f,102,148.14f,102,78.62f,102,16.88f,102,-21.61f,108,148.10f,108,78.49f,108,16.40f,108,-21.43f,106.34f,-21.35f,106.15f,16.39f,114,148.06f,114,78.36f,114,16.40f,114,-21.70f,116.85f,148.04f,115.98f,78.31f,120,16.40f,120,-21.97f,123.47f,16.41f,126,-22.30f,123.02f,-22.11f,126,16.63f,132,-22.68f,132,17.17f,133.12f,17.27f,138,-23.07f,138,17.95f,139.49f,-23.16f,144,18.78f,144,-23.67f,150,-24.34f,150,19.61f,151,19.63f,156,19.63f,156,-24.36f,151,-24.36f,151,-24.45f,151,19.75f,162,-24.36f,162,19.63f,168,-24.36f,168,19.63f,174,-24.36f,174,19.63f,180,-22.18f,179.54f,-24.36f,180,16.28f,178.87f,19.63f,182.37f,6.12f,183.02f,-1.62f,182.65f,-9.61f,180.90f,13.60f};
        static readonly int[] Faces={0,1,2,1,3,4,1,4,5,1,5,6,3,1,0,7,8,2,2,1,9,9,7,2,10,7,9,9,11,10,12,10,11,11,13,12,14,12,13,13,15,14,15,16,17,17,18,14,19,15,20,15,19,16,15,17,14,21,16,19,21,22,23,22,21,19,24,23,22,23,24,25,26,27,25,25,24,26,27,26,28,29,27,28,27,29,30,31,32,33,34,30,29,34,31,33,30,34,33,35,32,31,32,35,36,37,38,36,36,35,37,38,37,39,40,41,42,42,43,40,44,38,39,39,45,44,46,41,47,47,48,46,41,46,42,49,50,51,51,44,45,50,49,52,51,45,49,48,53,54,53,48,47,55,50,52,52,56,55,57,58,59,57,54,53,54,57,59,60,61,62,62,55,56,61,60,63,62,56,60,64,58,65,65,66,64,58,64,59,67,61,63,63,68,67,66,65,69,69,70,71,71,66,69,72,73,74,75,67,68,75,72,74,67,75,74,70,76,77,78,70,69,76,70,78,79,80,81,82,74,73,83,79,81,81,82,73,73,83,81,77,76,84,84,85,86,86,77,84,87,85,84,88,87,89,89,81,80,85,87,88,89,80,90,90,88,89,91,89,87,89,91,92,93,94,92,93,91,95,91,93,92,96,97,94,94,93,98,98,96,94,99,96,98,96,99,100,101,100,99,100,101,102,102,103,104,105,102,101,101,106,105,103,102,105,107,108,103,103,105,109,109,107,103,110,107,109,107,110,111,112,111,110,111,112,113,114,115,113,114,112,116,112,114,113,117,118,114,117,116,119,116,117,114,120,118,117,118,120,121,122,123,121,122,120,124,120,122,121,122,125,126,125,122,124,124,127,128,125,124,128,129,125,128,128,130,129,131,132,129,131,130,133,130,131,129,133,134,131,135,133,136,133,135,134,135,137,134,138,135,139,135,138,137,140,138,139,139,141,140,142,140,141,141,143,142,144,145,146,147,142,143,143,148,149,142,145,144,150,142,147,143,149,151,145,142,152,143,151,147,152,142,150,153,149,148,148,154,153,146,155,156,157,146,145,155,146,158,158,146,157,159,153,154,154,160,161,161,159,154,162,163,164,165,156,155,165,162,164,156,165,164,166,161,160,160,167,168,168,166,160,169,163,162,170,169,171,163,169,170,167,172,168,172,167,173,172,173,174,175,176,171,171,169,177,177,175,171,178,172,174,174,179,180,180,178,174,181,182,183,184,176,175,184,181,183,176,184,183,185,180,179,185,186,187,186,185,179,188,182,181,182,188,189,190,187,186,187,190,191,192,193,194,195,189,188,195,192,194,189,195,194,196,191,190,191,196,197,198,193,192,193,198,199,200,197,196,197,200,201,202,199,198,199,202,203,204,205,206,204,203,202,205,204,207,203,204,206,208,205,207,207,209,208,210,211,208,208,209,210,211,210,212,213,211,212,213,214,215,214,213,212,216,215,214,214,217,216,218,219,220,221,222,216,218,217,223,218,220,221,217,218,216,218,221,216,224,220,219,219,225,224,226,224,225,225,227,226,228,226,227,227,229,228,228,230,231,232,228,229,229,233,232,228,232,230,234,235,236,236,230,232,232,237,234,234,236,232};
        static readonly float[][] Arms={
            new float[]{-373.51f,484.57f,-373.28f,477.80f,-379.78f,448.50f},
            new float[]{-368.97f,484.58f,-368.35f,452.71f},
            new float[]{-460.70f,481.68f,-460.82f,476.11f,-465.02f,444.41f},
            new float[]{-456.33f,481.36f,-434.65f,464.12f},
            new float[]{-384.83f,563.48f,-384.72f,574.05f,-389.82f,599.45f},
            new float[]{-388.09f,563.46f,-388.20f,570.03f,-398.80f,596.73f},
            new float[]{-300.50f,567.75f,-313.21f,601.06f},
            new float[]{-298.21f,567.77f,-295.44f,601.04f},
            new float[]{165.06f,585.28f,164.81f,589.95f,138.81f,606.55f},
            new float[]{210.04f,589.11f,189.01f,616.10f},
            new float[]{263.01f,590.87f,265.05f,634.14f},
            new float[]{310.08f,592.31f,313.46f,627.58f},
            new float[]{364.62f,594.76f,362.16f,627.93f},
            new float[]{342.95f,517.22f,360.51f,502.26f},
            new float[]{293.24f,514.35f,312.73f,499.42f},
            new float[]{243.93f,498.01f,244.18f,493.64f,264.18f,488.54f},
            new float[]{-395.53f,204.76f,-397.90f,204.60f,-409.80f,216.60f},
            new float[]{-391.61f,208.45f,-380.48f,235.26f},
            new float[]{-310.36f,208.29f,-313.73f,208.42f,-323.33f,224.82f},
            new float[]{-305.16f,212.48f,-308.01f,254.65f},
            new float[]{-432.72f,104.60f,-399.76f,86.28f},
            new float[]{-429.93f,117.12f,-408.98f,104.99f},
            new float[]{-348.25f,108.90f,-350.42f,84.54f},
            new float[]{-345.76f,122.05f,-326.16f,107.54f},
            new float[]{-265.19f,112.72f,-268.52f,89.76f},
            new float[]{-261.55f,124.88f,-236.32f,108.60f},
            new float[]{200.82f,236.49f,210.73f,262.30f},
            new float[]{284.72f,239.99f,262.15f,266.45f},
            new float[]{280.96f,233.92f,263.02f,250.41f},
            new float[]{367.65f,244.08f,375.50f,269.71f},
            new float[]{364.22f,237.34f,355.66f,256.54f},
            new float[]{328.89f,141.37f,328.64f,137.31f,347.74f,129.41f},
            new float[]{332.91f,148.60f,352.64f,142.02f},
            new float[]{246.91f,137.78f,247.28f,133.51f,274.88f,123.01f},
            new float[]{249.25f,145.52f,275.65f,133.98f},
            new float[]{204.64f,136.91f,198.25f,108.86f},
            new float[]{-377.44f,-157.77f,-392.79f,-144.20f},
            new float[]{-374.12f,-150.34f,-366.60f,-122.30f},
            new float[]{-289.93f,-145.18f,-290.17f,-140.41f,-315.97f,-124.41f},
            new float[]{-293.04f,-153.66f,-309.50f,-139.59f},
            new float[]{-210.21f,-149.57f,-231.02f,-134.56f},
            new float[]{-207.82f,-141.58f,-204.42f,-114.02f},
            new float[]{-411.71f,-249.75f,-419.86f,-277.39f},
            new float[]{-409.42f,-240.80f,-391.35f,-255.45f},
            new float[]{-329.46f,-246.88f,-302.15f,-265.58f},
            new float[]{-324.88f,-237.83f,-304.60f,-253.67f},
            new float[]{-245.26f,-242.34f,-248.05f,-269.61f},
            new float[]{-241.62f,-234.24f,-201.23f,-252.09f},
            new float[]{216.69f,-120.91f,221.45f,-96.16f},
            new float[]{298.88f,-118.10f,311.77f,-92.82f},
            new float[]{296.41f,-127.40f,282.94f,-106.16f},
            new float[]{384.21f,-114.30f,381.96f,-78.03f},
            new float[]{379.94f,-122.20f,369.43f,-102.64f},
            new float[]{220.85f,-220.91f,220.43f,-247.28f},
            new float[]{262.30f,-218.95f,260.23f,-245.82f},
            new float[]{264.83f,-211.19f,286.72f,-228.23f},
            new float[]{343.85f,-215.14f,341.98f,-241.81f},
            new float[]{348.49f,-206.23f,371.07f,-224.68f},
            new float[]{-207.14f,572.02f,-225.57f,583.79f},
            new float[]{-135.23f,571.80f,-139.40f,571.80f,-139.50f,575.70f,-169.30f,583.80f},
            new float[]{-60.61f,577.63f,-52.99f,605.57f},
            new float[]{-61,575.95f,-64.17f,575.95f,-75.07f,595.45f},
            new float[]{-133.60f,574.16f,-134.64f,601.83f},
            new float[]{15.46f,580.75f,15.33f,584.42f,-2.97f,589.12f},
            new float[]{90.28f,583.63f,90.14f,586.90f,63.84f,601}
        };
        static readonly float[][] Service={
            new float[]{140.44f,179.48f,143.79f,208.07f,143.51f,217.11f,143.40f,220.22f,143.13f,228.56f,135.88f,400.08f,134.48f,436.42f},
            new float[]{-146.31f,318.77f,-144.09f,275.93f,-141.10f,175.03f},
            new float[]{-141.10f,175.03f,-140.25f,155.76f,-140.04f,121.83f,-139.42f,101.14f,-139.09f,91.22f,-134.19f,10.76f},
            new float[]{-154.08f,294.99f,-148.72f,207.53f,-141.10f,175.03f},
            new float[]{100.52f,-54.99f,10.12f,-58.11f,-42.12f,-59.92f,-66.30f,-60.76f},
            new float[]{396.88f,348.92f,401.58f,362,404.89f,373.07f,404.36f,383.75f,403.33f,404.84f,402.54f,423.12f,397.77f,518.47f,393.39f,527.54f,386.79f,537.27f,383.39f,539.71f},
            new float[]{199.03f,222.48f,190.37f,223.52f,184.77f,227.20f,180.56f,232.55f,177.05f,241.43f,176.35f,251.78f,175.60f,263.75f,172.45f,322.17f,168.94f,410.02f,170.36f,419.24f,175.13f,425.67f,179.96f,429.47f,187.59f,432.53f,219.24f,434.28f,229.06f,434.98f,232.54f,452.77f,234.90f,471.66f,237.40f,509.62f,237.31f,523.64f,238.58f,525.36f,240.61f,526.27f},
            new float[]{-246.18f,132.69f,-204.05f,133.26f,-197.08f,131.75f,-190.85f,128.02f,-186.61f,122.79f,-184.60f,117.56f,-181.66f,40,-180.55f,13.83f},
            new float[]{-457.01f,123.48f,-437.23f,124.16f},
            new float[]{-460.29f,191.08f,-395.86f,193.35f},
            new float[]{344.63f,-358.47f,389.34f,-357.02f,411.76f,-355.48f,417.57f,-353.13f,422.19f,-348.83f,425.37f,-342.47f,426.43f,-336.45f,419.50f,-193.99f,416.53f,-126.80f,413.16f,-33.90f,404.60f,161.61f,400.64f,229.86f},
            new float[]{-345.36f,128.25f,-270.19f,131.68f},
            new float[]{-429.53f,124.35f,-353.58f,127.85f},
            new float[]{-261.18f,132.02f,-246.18f,132.69f},
            new float[]{-302.32f,197.86f,-275.66f,200.80f,-259.66f,204.17f,-261.01f,261.11f,-265.88f,339.68f},
            new float[]{-387.18f,193.68f,-310.85f,197.42f},
            new float[]{-132.08f,-27.83f,-131.55f,-57.43f,-130.01f,-100.28f,-129.15f,-163.32f,-128.05f,-187.07f},
            new float[]{90.05f,-44.08f,9.67f,-48.21f,-38.05f,-50.70f},
            new float[]{145.03f,25.66f,144.55f,41.63f,140.44f,179.48f},
            new float[]{-125.25f,185.18f,-126.37f,230.73f},
            new float[]{-122.20f,10.14f,-124.48f,58.47f},
            new float[]{130.38f,67.04f,132.19f,23.31f},
            new float[]{105,264.50f,112.84f,264.99f,115.71f,264.62f,117.58f,263.50f,119.32f,261.75f,119.78f,258.12f,122.42f,193.80f},
            new float[]{140.44f,179.48f,133.57f,210.43f,131.85f,244.04f,129.81f,283.85f},
            new float[]{-170.92f,449.86f,-173.17f,447.44f,-178.85f,445.01f,-181.99f,444.91f,-185.92f,444.78f,-205.04f,444,-213.35f,442.85f,-218.16f,440.48f,-222.04f,437.27f,-224.64f,432.63f,-225.99f,426.07f,-226.15f,406.26f,-224.83f,378.25f,-217.15f,264.90f,-217.07f,263.20f,-216.43f,249.35f,-214.88f,245.67f,-211.39f,241.22f,-206.93f,238.30f,-202.28f,237.33f,-183,238.09f,-172.98f,238.49f,-168.71f,237.52f,-164.63f,234.45f,-160.34f,229.88f,-157.81f,223.21f,-156.79f,214.47f,-156.40f,209.27f,-156.78f,196.95f,-154.11f,158.35f,-149.50f,142.35f,-146.26f,129.59f,-139.42f,101.14f},
            new float[]{-226.15f,406.26f,-221.87f,400.30f,-217.41f,395.83f,-212.55f,392.73f,-207.32f,390.79f,-200.98f,390.41f,-191.79f,390.21f,-187.91f,389.05f,-184.42f,386.91f,-181.90f,383.42f,-180.54f,378.76f,-176.28f,257.37f,-175.89f,246.25f,-174.72f,243.15f,-172.39f,240.24f,-168.71f,237.52f},
            new float[]{147.98f,-182.60f,145.14f,-84.30f,142.19f,-74.21f,138.85f,-68.32f,134.52f,-63.59f,128.98f,-59.67f,124.83f,-57.30f,120.80f,-55.64f,110.98f,-54.62f,100.52f,-54.99f},
            new float[]{-84.42f,-61.38f,-89.78f,-61.57f,-96.05f,-61.09f,-103.50f,-58.49f,-109.98f,-53.47f,-115.73f,-47.39f,-118.78f,-41.51f,-120.32f,-36.15f,-120.82f,-31.16f,-121.06f,-27.04f},
            new float[]{132.98f,-16.67f,131.27f,-24.40f,129.52f,-29.58f,127.87f,-33.16f,124.34f,-37.42f,119.64f,-41.15f,112.76f,-44.24f,103.06f,-44.76f,90.05f,-44.08f},
            new float[]{-141.41f,448.99f,-147.64f,446.50f,-152.11f,443.77f,-155.35f,439.91f,-158.33f,434.04f,-160.37f,427.49f,-159.58f,418.99f,-158.96f,406.28f,-155.97f,342.79f},
            new float[]{-154.54f,461.90f,-160.06f,461.09f,-164.07f,458.62f,-167.84f,455.78f,-170.92f,449.86f,-170.70f,446.76f,-170.54f,441.90f,-170.17f,430.45f,-169.29f,381.40f,-169.17f,370.56f,-166.81f,357.24f,-163.70f,344.79f,-163.31f,331.72f,-161.95f,321.76f,-158.71f,307.69f,-154.08f,294.99f},
            new float[]{-115.73f,174.74f,-111.67f,176.16f,-106.42f,176.70f,-66.09f,178.39f,-15.89f,180.50f,21.53f,182.12f,54.57f,183.42f,59.86f,183.63f,107.10f,186.03f,113.90f,186.18f,116.14f,185.76f,117.42f,184.94f,118.27f,183.71f,118.72f,182.10f,119.04f,177.79f,119.13f,175.28f},
            new float[]{111.47f,79.66f,97.32f,67.55f,97.84f,44.39f,114.92f,28.49f},
            new float[]{122.47f,23.78f,122.60f,22.04f},
            new float[]{123.85f,-16.53f,123.08f,-23.31f,120.55f,-30.47f,114.73f,-36.54f,109.99f,-39.02f,90.05f,-44.08f},
            new float[]{-114.64f,20.06f,-116.73f,84.41f,-117.97f,150.70f},
            new float[]{-84.42f,-61.38f,-92.33f,-59.09f,-99.23f,-56.04f,-104.10f,-51.09f,-108.63f,-43.54f,-110.64f,-36.64f,-112.14f,-29.24f,-112.59f,-26.59f},
            new float[]{-114.64f,20.06f,-110.12f,23.48f,-107.95f,27.04f,-107.13f,31.37f,-108.16f,73.03f,-108.56f,74.11f},
            new float[]{-42.12f,-59.92f,-47.65f,-57.42f,-52.20f,-54.91f,-55.99f,-52.11f,-57.70f,-50.46f,-58.30f,-48.31f,-58.42f,-42.71f,-59.04f,-38.48f,-60.78f,-35.37f,-62.90f,-33.56f,-65.89f,-32.26f,-70.12f,-30.79f,-75.23f,-29.82f,-84.94f,-29.51f,-94.64f,-29.01f,-112.14f,-29.24f},
            new float[]{-241.24f,-225.80f,-184.98f,-223.16f,-180.48f,-223.42f,-176.59f,-226.33f,-174.15f,-229.22f,-172.45f,-232.10f,-171.31f,-237.87f,-166.12f,-315.73f,-165.55f,-321.29f},
            new float[]{-377.79f,-163.79f,-443.44f,-166.83f},
            new float[]{288.42f,225.44f,364.23f,228.38f},
            new float[]{204.45f,222.73f,280.69f,225.10f},
            new float[]{371.88f,228.79f,400.64f,229.86f},
            new float[]{162.19f,229.71f,171.97f,232.10f,173.90f,234.49f,177.05f,241.43f},
            new float[]{222.38f,-347.75f,216.68f,-343.24f,213.88f,-340.81f,210.15f,-337.39f,207.16f,-332.53f,204.17f,-326.92f,202.55f,-321.20f,200.46f,-280.69f,199.56f,-262.70f,197.70f,-225.47f,198.26f,-221.23f,199.56f,-217.13f,201.31f,-214.70f,203.06f,-212.46f,205.52f,-209.91f,208.50f,-207.73f,215.58f,-204.68f},
            new float[]{348.80f,-198.16f,419.50f,-193.99f},
            new float[]{265.12f,-202.47f,340.93f,-198.68f},
            new float[]{221.93f,-204.29f,257.29f,-202.82f},
            new float[]{-165.55f,-321.29f,-154.54f,-317.72f,-149.32f,-313.61f,-147.07f,-310.62f,-144.45f,-304.27f,-143.83f,-297.56f,-149.48f,-217.39f},
            new float[]{-149.48f,-217.39f,-151.74f,-158.27f,-163.18f,139.47f,-164.91f,185.65f,-165.79f,193.35f,-166.49f,196.65f,-168.20f,199.12f},
            new float[]{-168.20f,199.12f,-172.74f,204.49f,-176.51f,206.82f,-181.16f,207.86f,-229.49f,205.71f},
            new float[]{-242.44f,205.03f,-259.66f,204.17f},
            new float[]{-177.95f,-34.87f,-174.99f,-135.61f,-174.90f,-140.74f,-176.26f,-145.35f,-178.75f,-149.84f,-182.99f,-153.19f,-186.97f,-154.68f,-190.83f,-155.18f,-202.75f,-155.76f},
            new float[]{-210.60f,-155.97f,-285.77f,-159.73f},
            new float[]{-293.38f,-160.05f,-369.72f,-163.42f},
            new float[]{-441.09f,-234.89f,-416.99f,-233.35f},
            new float[]{-409.13f,-233.01f,-332.39f,-229.90f},
            new float[]{-324.61f,-229.50f,-248.96f,-226.16f},
            new float[]{180.53f,-202.11f,183.04f,-239.60f,183.72f,-249.73f,183.69f,-256.35f,184.27f,-267.13f,184.76f,-276.48f},
            new float[]{143.13f,228.56f,149.44f,228.98f},
            new float[]{214.46f,-136.56f,201.87f,-131.69f,194.70f,-120.02f,193.10f,-111.66f,192.68f,-105.06f,192.17f,-97.20f,191.85f,-89.53f,189.78f,-42.94f,183.77f,125.55f,185.01f,136.44f,189.81f,144.35f,195.91f,149.07f,200.08f,150.85f},
            new float[]{416.53f,-126.80f,387.56f,-128.09f},
            new float[]{379.83f,-128.17f,304.01f,-132.13f},
            new float[]{296.18f,-132.31f,220.31f,-136.53f},
            new float[]{249.71f,153.25f,325.53f,156.70f},
            new float[]{205.82f,151.15f,241.78f,152.84f},
            new float[]{333.37f,157.11f,404.60f,161.61f},
            new float[]{-117.32f,169.46f,-116.50f,170.50f,-115.68f,170.87f,-66.09f,173.14f,-15.76f,175.27f,59.96f,178.22f,112.54f,181.14f,115.13f,179.84f,116.82f,178.38f,118.13f,176.94f,119.13f,175.28f},
            new float[]{120.71f,89.17f,122.18f,43.44f,122.47f,23.78f},
            new float[]{-155.97f,342.79f,-154.08f,294.99f},
            new float[]{-436.56f,-334.89f,-441.09f,-234.89f,-443.44f,-166.83f,-454.06f,28.55f,-457.01f,123.48f,-460.29f,191.08f,-464,286.93f,-465.17f,304.71f,-473.93f,359.26f,-477.19f,379.56f,-478.29f,388.43f,-485.69f,448.45f,-487.18f,494.24f,-489.51f,558.77f,-492.66f,642.54f,-493.70f,676.03f},
            new float[]{229.06f,434.98f,379.80f,441.02f,387.12f,437.94f,392,432.29f,393.15f,425.74f,393.33f,422.67f,394.40f,404.41f,395.48f,383.42f,396.28f,361.84f,396.88f,348.92f,397.49f,332.53f,400.64f,229.86f},
            new float[]{397.49f,332.53f,172.45f,322.17f},
            new float[]{189.78f,-42.94f,413.16f,-33.90f},
            new float[]{-181.66f,40,-454.06f,28.55f},
            new float[]{-464,286.93f,-422.46f,288.55f,-410.33f,288.86f,-407.35f,287.73f,-397.38f,275,-386.90f,258.86f,-384.44f,256.18f,-380.33f,255.57f,-261.01f,261.11f,-252.45f,261.53f},
            new float[]{-231.45f,262.52f,-217.07f,263.20f},
            new float[]{119.13f,175.28f,119.04f,144.39f,120.71f,89.17f},
            new float[]{-116.50f,170.50f,-113.30f,174.25f,-111.67f,176.16f},
            new float[]{114.92f,28.49f,122.47f,23.78f},
            new float[]{120.71f,89.17f,111.47f,79.66f},
            new float[]{-114.32f,10.53f,-114.64f,20.06f},
            new float[]{-180.55f,13.83f,-177.95f,-34.87f},
            new float[]{-115.50f,82.96f,-116.73f,84.41f},
            new float[]{-108.56f,74.11f,-111.78f,78.59f,-115.50f,82.96f},
            new float[]{-126.37f,230.73f,-127.19f,248.78f,-126.10f,250.68f,-124.41f,251.41f,-120.98f,251.85f},
            new float[]{147.98f,-182.60f,153.85f,-139.39f,151.80f,-70.49f,149.76f,-56.20f,147.91f,-41.80f,146.72f,-26,146.19f,-17.14f},
            new float[]{-128.05f,-187.07f,-120.84f,-232.04f},
            new float[]{155.57f,-363.50f,154.12f,-329.03f,152.78f,-296.80f,147.98f,-182.60f},
            new float[]{134.48f,436.42f,130.36f,447.13f,126.78f,452.46f,123.19f,456,120.83f,458.15f,118.38f,459.49f,115.75f,460.09f,112.92f,460.37f,99.37f,460.67f,66.02f,459.05f,8.86f,456.90f},
            new float[]{132.47f,464.74f,129.35f,470.93f,125.15f,474.28f,112.47f,473.58f,99.04f,472.90f,65.32f,471.50f,-8.56f,468.28f,-154.54f,461.90f},
            new float[]{241.60f,584.85f,235.31f,673.46f,227.72f,709.32f,225.35f,721.16f,224.03f,731.55f,219.25f,769.09f,214.56f,804.46f,212.90f,814.28f,212.40f,820.13f,211.66f,825.61f,207.92f,854.38f,208.17f,870.06f,205.93f,896.45f,205.43f,915.17f,205.28f,926.95f,199.20f,1069.32f,198.07f,1098.63f,197.72f,1113.83f,196.73f,1124.39f,196.59f,1133.14f,195.10f,1160.41f,192.36f,1230.76f,190.34f,1294.61f},
            new float[]{-198.78f,458.31f,-186.52f,459.21f,-180.31f,459.08f,-175.16f,458.79f,-167.84f,455.78f},
            new float[]{383.39f,539.71f,384.30f,545.37f,384.10f,555.93f,383.43f,581.13f,381.48f,585.01f,378.27f,588.20f,374.95f,589.67f,367.47f,590.01f},
            new float[]{345.42f,529.86f,373.73f,531.38f,377.95f,533.95f,380.41f,535.86f,383.39f,539.71f},
            new float[]{312.57f,587.51f,362.18f,589.82f},
            new float[]{-205.65f,564.53f,-135.91f,568.10f},
            new float[]{-131.03f,568.30f,-61.77f,572.10f},
            new float[]{-56.39f,572.23f,13.24f,575.07f},
            new float[]{18.13f,575.27f,88.09f,578.28f},
            new float[]{93.20f,578.54f,163.08f,581.97f},
            new float[]{167.95f,582.18f,207.76f,583.57f},
            new float[]{212.42f,583.72f,241.60f,584.85f,260.83f,585.74f},
            new float[]{265.60f,585.86f,307.25f,587.38f},
            new float[]{340.17f,529.59f,295.56f,527.78f},
            new float[]{290.77f,527.53f,245.39f,526.46f},
            new float[]{-387.85f,555.75f,-473.08f,552.84f,-476.71f,550.46f,-478.29f,545.58f,-475.94f,494.91f},
            new float[]{383.43f,581.13f,385.95f,586.06f,390.80f,594.04f,393.79f,601.25f,395.29f,614.83f,394.85f,663.87f,394.62f,715.43f,394.63f,717.06f,394.78f,754.24f,395.04f,817.77f,389.56f,826.98f,382.09f,829.73f,260.01f,826.16f,211.66f,825.61f},
            new float[]{384.10f,555.93f,414.46f,556.29f,422.17f,559.49f,427.86f,566,430.40f,570.81f,427.54f,631.93f,426.32f,634.98f,424.23f,637.44f,421.77f,639.63f,418.73f,641.23f,406.98f,645.15f,402.91f,647.46f,400.01f,650.78f,394.85f,663.87f,388.70f,672.21f,382.96f,675.69f,377.98f,677.46f,257.84f,673.84f,235.31f,673.46f,-405.50f,646.07f,-492.66f,642.54f},
            new float[]{-268.51f,409.53f,-269.92f,453.90f,-269.96f,455.02f},
            new float[]{-136.56f,431.36f,-136.96f,437.51f,-139.23f,440.79f,-143.33f,441.70f,-147.03f,441.60f,-151.55f,440.44f,-158.33f,434.04f},
            new float[]{-243.64f,455.94f,-223.98f,456.66f,-201.85f,458.11f,-198.78f,458.31f},
            new float[]{52.65f,446.14f,50.17f,448.38f,47.43f,450.13f,40.95f,450.50f,33.85f,450.50f,22.03f,450.62f,16.18f,451.37f,8.86f,456.90f},
            new float[]{-207.32f,390.79f,-212.46f,389.46f,-215.94f,387.21f,-219.43f,383.86f,-224.83f,378.25f},
            new float[]{-176.56f,490.64f,-175.85f,474.41f,-175.16f,458.79f},
            new float[]{135.88f,400.08f,132.86f,412.14f,131.90f,431.91f,131.44f,433.27f,130.80f,434.34f,129.57f,435.24f,128.06f,435.67f,116.69f,434.94f},
            new float[]{-269.96f,455.02f,-269.99f,455.93f,-271.04f,487.38f,-271.54f,491.86f,-272.04f,493.42f,-272.91f,495.11f,-274,496.63f,-275.46f,498.28f,-277.63f,499.71f,-279.55f,500.53f,-282.44f,501.01f,-286.05f,501.08f,-368.25f,498.25f},
            new float[]{-373.70f,498.12f,-456.56f,495.47f},
            new float[]{-461.91f,495.23f,-475.94f,494.91f,-487.18f,494.24f},
            new float[]{-300.57f,560.08f,-330,558.23f,-383.52f,555.90f},
            new float[]{-478.29f,388.43f,-298.02f,396.05f,-294.27f,399.53f,-292.46f,403.70f,-292.13f,409.39f,-292.80f,425.69f,-289.30f,429.75f,-284.42f,435.68f,-281.37f,439.12f,-279.56f,443.31f,-279.28f,447.40f,-280.42f,450.84f,-282.79f,454,-288.18f,455.74f,-293.48f,455.77f,-297.66f,454.14f,-300.80f,451.60f,-302.72f,447.32f,-302.49f,442.50f,-300.90f,438.54f,-297.76f,435.12f,-295.47f,431.68f,-292.80f,425.69f},
            new float[]{-269.96f,455.02f,-270.69f,454.97f,-282.79f,454},
            new float[]{-295.41f,560.27f,-210.76f,564.33f},
            new float[]{-269.96f,455.02f,-269.47f,455.03f,-269.26f,455.03f},
            new float[]{-263.49f,455.27f,-243.64f,455.94f},
            new float[]{8.86f,456.90f,-13.86f,455.88f,-86.88f,452.60f,-133.93f,450.48f,-141.41f,448.99f},
            new float[]{-269.26f,455.03f,-263.49f,455.27f},
            new float[]{134.48f,436.42f,133.77f,455.55f,132.47f,464.74f}
        };
        static readonly float[][] Drive={
            new float[]{-124.48f,58.47f,0.07f,-128.83f,146.37f,10.58f,-129.26f,155.06f,10.58f,-128.93f,159.15f,10.58f,-126.97f,163.41f,10.58f},
            new float[]{-126.97f,163.41f,10.58f,-124.20f,164.79f,10.58f,-120.94f,165.48f,10.58f,-109.87f,165.86f,10.58f,-91.51f,166.48f,10.58f,-7.36f,170.09f,10.58f,87.24f,173.11f,10.58f,116.56f,173.56f,10.58f},
            new float[]{116.56f,173.56f,10.58f,119.37f,173.38f,10.58f,121.71f,172.52f,10.58f,123.71f,171.17f,10.58f,125.39f,169.51f,10.58f,126.51f,166.67f,10.58f,126.82f,163.86f,10.58f,126.88f,162.33f,10.58f,130.38f,67.04f,0.07f},
            new float[]{129.81f,283.85f,0.07f,120.73f,453.03f,10.01f,119.77f,457.79f,10.29f,119.24f,460.45f,10.29f,117.09f,464.13f,10.29f,113.97f,466.91f,10.29f,111.41f,468.34f,10.29f,108.01f,468.65f,10.29f},
            new float[]{108.01f,468.65f,10.29f,90.52f,468.03f,10.29f,72.82f,467.40f,10.29f,-3.04f,463.25f,10.29f,-98.42f,459.08f,10.29f,-144.15f,456.59f,10.29f},
            new float[]{-144.15f,456.59f,10.29f,-147.39f,456.33f,10.29f,-149.99f,455.65f,10.29f,-151.49f,454.84f,10.29f,-152.98f,453.35f,10.29f,-153.98f,450.98f,10.29f,-153.83f,445.81f,10.29f,-153.60f,438.04f,9.67f,-146.31f,318.77f,0.07f}
        };
        static readonly float[][] Sizes={
            new float[]{7.58f,1,1},
            new float[]{11.29f,1,0},
            new float[]{7.50f,1,1},
            new float[]{7.94f,1,1},
            new float[]{8.01f,1,0},
            new float[]{7.75f,1,1}
        };
        static readonly float[][] Supports={
            new float[]{-125.93f,87.67f,-126.02f,89.47f,3.57f,7.58f},
            new float[]{-126.98f,108.88f,-127.07f,110.68f,6.10f,7.58f},
            new float[]{-128.03f,130.10f,-128.12f,131.90f,8.64f,7.58f},
            new float[]{-129.08f,151.31f,-129.17f,153.11f,10.58f,7.58f},
            new float[]{-119.37f,165.53f,-117.57f,165.59f,10.58f,11.29f},
            new float[]{-98.14f,166.26f,-96.34f,166.32f,10.58f,11.29f},
            new float[]{-76.92f,167.11f,-75.12f,167.19f,10.58f,11.29f},
            new float[]{-55.70f,168.02f,-53.90f,168.10f,10.58f,11.29f},
            new float[]{-34.48f,168.93f,-32.68f,169.01f,10.58f,11.29f},
            new float[]{-13.26f,169.84f,-11.46f,169.92f,10.58f,11.29f},
            new float[]{7.97f,170.58f,9.77f,170.64f,10.58f,11.29f},
            new float[]{29.20f,171.26f,31,171.32f,10.58f,11.29f},
            new float[]{50.43f,171.94f,52.23f,171.99f,10.58f,11.29f},
            new float[]{71.66f,172.61f,73.46f,172.67f,10.58f,11.29f},
            new float[]{92.89f,173.20f,94.69f,173.22f,10.58f,11.29f},
            new float[]{123.91f,170.98f,125.19f,169.71f,10.58f,7.50f},
            new float[]{127.31f,150.60f,127.38f,148.80f,9.29f,7.50f},
            new float[]{128.09f,129.37f,128.16f,127.57f,6.95f,7.50f},
            new float[]{128.87f,108.14f,128.94f,106.35f,4.61f,7.50f},
            new float[]{129.43f,92.91f,129.49f,91.12f,2.93f,7.50f},
            new float[]{127.11f,334.25f,127.01f,336.05f,3.03f,7.94f},
            new float[]{125.97f,355.46f,125.87f,357.26f,4.28f,7.94f},
            new float[]{124.83f,376.67f,124.73f,378.47f,5.52f,7.94f},
            new float[]{123.69f,397.88f,123.60f,399.68f,6.77f,7.94f},
            new float[]{122.56f,419.09f,122.46f,420.89f,8.01f,7.94f},
            new float[]{121.42f,440.30f,121.32f,442.10f,9.26f,7.94f},
            new float[]{115.10f,465.90f,113.72f,467.05f,10.29f,7.94f},
            new float[]{100.01f,468.37f,98.21f,468.30f,10.29f,8.01f},
            new float[]{78.79f,467.61f,76.99f,467.55f,10.29f,8.01f},
            new float[]{57.57f,466.56f,55.77f,466.47f,10.29f,8.01f},
            new float[]{36.36f,465.40f,34.57f,465.31f,10.29f,8.01f},
            new float[]{15.16f,464.24f,13.36f,464.15f,10.29f,8.01f},
            new float[]{-6.05f,463.12f,-7.85f,463.04f,10.29f,8.01f},
            new float[]{-27.27f,462.19f,-29.07f,462.11f,10.29f,8.01f},
            new float[]{-48.49f,461.26f,-50.29f,461.18f,10.29f,8.01f},
            new float[]{-69.71f,460.33f,-71.51f,460.26f,10.29f,8.01f},
            new float[]{-90.93f,459.41f,-92.73f,459.33f,10.29f,8.01f},
            new float[]{-112.15f,458.33f,-113.94f,458.23f,10.29f,8.01f},
            new float[]{-133.35f,457.18f,-135.15f,457.08f,10.29f,8.01f},
            new float[]{-151.74f,454.59f,-153,453.31f,10.29f,7.75f},
            new float[]{-153.24f,432.09f,-153.13f,430.29f,9.19f,7.75f},
            new float[]{-152.07f,412.88f,-151.96f,411.08f,7.64f,7.75f},
            new float[]{-150.77f,391.68f,-150.66f,389.88f,5.94f,7.75f},
            new float[]{-149.47f,370.48f,-149.36f,368.68f,4.23f,7.75f},
            new float[]{-148.42f,353.27f,-148.31f,351.48f,2.85f,7.75f}
        };
        static readonly Plan[] Shell={
            new Plan(new float[]{-387.58f,546.06f,-388.08f,564.36f,-383.78f,564.36f,-383.28f,546.26f,-300.38f,550.26f,-300.78f,568.56f,-295.68f,568.76f,-295.28f,550.46f,-272.38f,551.36f,-271.58f,511.26f,-368.48f,505.96f,-367.88f,488.76f,-366.88f,488.66f,-366.78f,483.76f,-373.48f,483.66f,-373.98f,505.76f,-456.58f,501.96f,-456.38f,484.26f,-455.78f,484.16f,-455.68f,480.86f,-460.68f,480.76f,-460.78f,484.06f,-461.48f,484.16f,-462.08f,501.76f,-468.88f,501.36f,-470.78f,542.46f},new int[]{52},new int[]{0,1,2,7,5,6,7,8,9,11,12,13,11,14,15,17,18,19,17,20,21,21,22,23,23,24,25,0,2,3,5,7,4,4,9,10,14,11,13,20,17,19,16,25,0,9,4,7,10,11,15,16,17,21,15,0,3,4,10,3,16,21,23,3,10,15,25,16,23,16,0,15}),
            new Plan(new float[]{164.07f,553.71f,162.87f,586.11f,167.77f,586.21f,168.17f,575.91f,207.97f,577.61f,207.47f,589.71f,212.17f,589.91f,212.67f,577.91f,260.97f,579.91f,260.67f,591.71f,265.37f,591.81f,265.67f,577.51f,307.37f,579.01f,307.17f,593.11f,312.57f,593.21f,312.57f,579.01f,362.37f,580.71f,361.97f,595.51f,367.27f,595.71f,369.97f,538.51f,345.27f,537.31f,346.07f,516.81f,340.77f,516.51f,339.77f,537.11f,295.27f,535.01f,295.97f,513.91f,291.17f,513.71f,290.27f,534.81f,245.17f,532.71f,246.57f,497.21f,241.77f,497.11f,240.27f,532.41f,219.87f,531.51f,220.07f,525.91f,214.07f,525.91f,213.87f,531.21f,204.07f,530.81f,200.47f,536.91f,196.07f,541.61f,191.37f,544.81f,186.67f,546.81f,180.97f,548.01f,170.47f,546.91f,162.57f,542.81f,160.07f,539.51f,159.57f,553.71f},new int[]{92},new int[]{3,1,2,7,5,6,8,9,10,15,13,14,16,17,18,23,21,22,27,25,26,31,29,30,32,33,34,35,36,37,43,44,45,1,3,0,5,7,4,8,10,11,13,15,12,16,18,19,21,23,20,25,27,24,29,31,28,32,34,35,7,37,38,0,43,45,40,3,4,28,11,27,23,16,20,20,16,19,15,24,12,4,39,40,37,7,32,37,32,35,43,0,42,38,4,7,16,23,15,4,38,39,42,0,41,11,28,8,24,15,23,32,7,31,3,41,0,27,12,24,8,31,7,3,40,41,31,8,28,12,27,11}),
            new Plan(new float[]{-395.67f,188.62f,-396.57f,209.02f,-387.87f,209.42f,-386.97f,189.02f,-310.77f,192.62f,-311.37f,213.12f,-303.07f,213.42f,-302.17f,193.02f,-159.47f,199.42f,-156.57f,139.92f,-261.37f,135.42f,-260.27f,112.12f,-269.27f,111.72f,-270.37f,135.02f,-345.47f,131.52f,-344.47f,108.22f,-352.67f,107.82f,-353.77f,131.22f,-429.67f,127.72f,-428.57f,104.32f,-436.27f,104.02f,-437.37f,127.32f,-451.67f,126.62f,-454.37f,185.92f},new int[]{48},new int[]{3,1,2,7,5,6,10,8,9,10,11,12,14,15,16,18,19,20,21,22,23,1,3,0,5,7,4,8,10,7,10,12,13,14,16,17,18,20,21,18,23,0,13,4,7,7,10,13,3,17,0,23,18,21,14,4,13,17,18,0,4,14,3,17,3,14}),
            new Plan(new float[]{199.35f,216.37f,198.45f,237.17f,203.95f,237.47f,204.75f,216.77f,280.95f,220.07f,280.05f,240.47f,287.95f,240.77f,288.75f,220.77f,364.45f,223.97f,363.65f,244.77f,371.15f,245.07f,372.05f,224.47f,381.15f,224.87f,383.65f,165.57f,333.15f,163.37f,334.05f,140.77f,326.25f,140.37f,325.25f,162.77f,249.45f,159.57f,250.35f,137.07f,242.45f,136.77f,241.55f,158.97f,205.55f,157.47f,206.45f,136.17f,204.45f,136.07f,200.75f,135.87f,199.85f,157.07f,146.95f,154.97f,144.45f,214.07f},new int[]{58},new int[]{3,1,2,7,5,6,11,9,10,11,12,13,17,15,16,21,19,20,22,23,24,24,25,26,26,27,28,1,3,0,5,7,4,9,11,8,8,13,14,15,17,14,19,21,18,22,24,26,26,28,0,7,17,4,14,7,8,13,8,11,21,3,18,3,22,0,22,26,0,17,7,14,22,3,21,18,4,17,4,18,3}),
            new Plan(new float[]{-377.54f,-168.76f,-378.44f,-149.76f,-370.34f,-149.36f,-369.44f,-168.46f,-293.14f,-164.86f,-294.14f,-144.46f,-286.44f,-144.16f,-285.54f,-164.56f,-210.34f,-160.96f,-211.34f,-140.86f,-207.74f,-140.76f,-203.44f,-140.56f,-202.54f,-160.66f,-142.84f,-157.96f,-140.04f,-216.96f,-241.44f,-221.66f,-240.44f,-242.96f,-248.14f,-243.36f,-249.14f,-221.96f,-324.84f,-225.46f,-323.74f,-247.16f,-331.54f,-247.56f,-332.54f,-225.86f,-409.34f,-229.46f,-408.34f,-250.46f,-416.14f,-250.76f,-417.14f,-229.76f,-434.84f,-230.56f,-437.64f,-171.56f},new int[]{58},new int[]{0,1,2,4,5,6,8,9,10,10,11,12,12,13,14,15,16,17,22,20,21,23,24,25,26,27,28,0,2,3,4,6,7,8,10,12,12,14,15,15,17,18,20,22,19,23,25,26,23,28,0,18,4,7,15,8,12,8,15,18,3,23,0,28,23,26,8,18,7,23,3,22,19,4,18,22,3,19,4,19,3}),
            new Plan(new float[]{214.63f,-141.35f,213.73f,-120.15f,219.63f,-119.95f,220.53f,-140.85f,296.43f,-137.55f,295.53f,-117.45f,303.33f,-117.15f,304.23f,-136.95f,380.03f,-133.65f,379.23f,-113.65f,386.93f,-113.35f,387.73f,-133.15f,396.93f,-132.75f,399.43f,-192.15f,348.63f,-194.35f,349.53f,-215.75f,341.73f,-216.05f,340.73f,-194.85f,264.93f,-198.15f,265.83f,-219.65f,258.03f,-220.05f,257.13f,-198.65f,221.73f,-200.15f,222.63f,-221.75f,216.33f,-221.95f,215.43f,-200.65f,160.13f,-203.05f,157.63f,-143.85f},new int[]{56},new int[]{3,1,2,7,5,6,11,9,10,11,12,13,17,15,16,21,19,20,25,23,24,25,26,27,1,3,0,5,7,4,9,11,8,8,13,14,15,17,14,19,21,18,23,25,22,25,27,0,7,17,4,14,7,8,13,8,11,21,3,18,3,22,0,22,25,0,17,7,14,22,3,21,18,4,17,4,18,3}),
            new Plan(new float[]{-245.92f,512.40f,-241.82f,411.70f,-232.62f,412.10f,-229.52f,334.70f,-241.62f,334.20f,-239.12f,272.80f,-232.22f,273.10f,-229.12f,196.20f,-242.02f,195.60f,-244.72f,259.40f,-251.82f,259.20f,-254.92f,334.60f,-264.32f,334.20f,-271.52f,511.30f},new int[]{28},new int[]{1,2,3,9,6,7,7,8,9,5,10,11,1,12,13,13,0,1,1,3,4,6,9,5,12,1,11,11,1,4,10,5,9,5,11,4}),
            new Plan(new float[]{154.23f,510.66f,156.63f,505.96f,161.73f,500.16f,155.23f,485.66f,156.63f,468.06f,162.93f,352.36f,157.83f,352.06f,162.53f,214.86f,149.83f,214.26f,142.53f,364.56f,145.83f,364.66f,139.83f,485.16f,137.53f,487.46f,136.93f,498.26f,134.33f,498.06f,133.93f,509.46f},new int[]{32},new int[]{1,2,3,10,5,6,6,7,8,6,9,10,11,12,13,13,14,15,13,0,1,5,10,4,9,6,8,0,13,15,11,4,10,3,13,1,4,11,3,13,3,11}),
            new Plan(new float[]{-182.90f,-1.60f,-182.10f,6.20f,-180.60f,13.80f,-170.90f,13.80f,-174.10f,138.90f,-162.10f,139.50f,-156.70f,13.20f,-134.20f,10.80f,-122.20f,10.10f,-114.30f,10.50f,-99.20f,12.30f,-88.20f,14.60f,-77.50f,17.90f,-73.70f,26.30f,-70.70f,35,-68.50f,43.90f,-67.30f,51.20f,-66.60f,66,-74.60f,69.20f,-82.80f,71.60f,-91.20f,73.10f,-108.60f,74.10f,-115.30f,73.30f,-116.90f,144.90f,-99.80f,145.70f,-80.80f,148.20f,-58.60f,153.10f,-36.20f,156.60f,-7,158.80f,16.60f,158.70f,32.20f,157.70f,79.50f,152,110,153.20f,112.30f,83.50f,95.30f,83.10f,86.50f,81.60f,77.90f,79.10f,69.60f,75.80f,61.70f,71.50f,61.40f,63.30f,62,55.20f,63.50f,47.10f,65.70f,39.90f,68.60f,32.90f,72.30f,26.20f,83.20f,23.70f,94.20f,22,105.30f,21.20f,122.60f,22,132.20f,23.30f,157,27.90f,151.40f,155,166.40f,155.60f,170.10f,28.70f,177.30f,29,180.10f,21.80f,181.90f,14.40f,182.90f,6.70f,182.90f,-1.30f,179.90f,-19.60f,172.60f,-19.10f,179,-142.90f,166.40f,-143.50f,160.10f,-18.10f,140.40f,-16.80f,123.90f,-16.50f,107.20f,-16.50f,95.80f,-17.70f,84.60f,-20,73.60f,-23.20f,63.50f,-27.20f,49.50f,-33.80f,35.10f,-39.20f,25.40f,-41.80f,15.50f,-43.60f,-1.30f,-45.10f,-16.30f,-44.30f,-27,-42.80f,-41.60f,-39.40f,-66.70f,-31.20f,-86.90f,-27.40f,-97.70f,-26.60f,-121.10f,-27,-143.50f,-29,-153.40f,-31.20f,-150.30f,-158.20f,-165.40f,-158.70f,-166,-145.10f,-163.80f,-145,-169.70f,-33.40f,-178,-34.90f,-182,-17.60f,-182.90f,-9.40f},new int[]{186},new int[]{3,1,2,3,4,5,21,22,23,31,37,30,37,31,36,32,34,31,34,32,33,53,51,52,53,54,55,50,56,57,60,58,59,60,61,62,73,43,72,42,73,74,14,75,76,12,80,11,88,86,87,89,90,91,6,92,0,1,3,0,3,5,6,24,21,23,38,30,37,35,31,34,51,53,50,56,53,55,63,58,60,60,62,63,75,42,74,14,76,77,86,88,85,84,92,6,0,3,6,21,24,20,30,38,29,36,31,35,56,50,53,63,57,58,80,12,79,11,80,10,84,85,88,92,84,91,25,20,24,28,17,27,57,63,50,79,12,78,84,88,89,83,6,7,20,25,19,18,26,17,64,50,63,81,10,80,91,84,89,82,7,8,19,25,18,50,64,49,13,78,12,6,83,84,26,18,25,65,49,64,78,13,77,7,82,83,27,17,26,49,65,48,10,81,9,9,82,8,29,38,28,66,48,65,14,77,13,82,9,81,28,38,17,48,66,47,75,14,15,39,17,38,67,47,66,69,45,68,17,39,16,47,67,46,46,68,45,40,16,39,68,46,67,41,16,40,45,69,44,16,41,15,70,44,69,75,41,42,73,42,43,75,15,41,71,44,70,44,71,43,72,43,71}),
            new Plan(new float[]{-210.54f,558.08f,-211.04f,572.38f,-205.94f,572.58f,-205.34f,557.88f,-135.84f,561.18f,-136.24f,574.88f,-131.14f,575.18f,-130.74f,561.78f,-61.54f,565.38f,-61.94f,578.38f,-56.74f,578.58f,-56.04f,565.78f,13.56f,568.98f,13.06f,581.48f,17.96f,581.68f,18.46f,569.18f,88.36f,572.18f,87.86f,584.38f,92.96f,584.58f,93.46f,572.38f,163.36f,575.58f,164.16f,553.78f,125.86f,552.18f,126.26f,543.38f,136.66f,543.68f,136.86f,538.48f,160.06f,539.48f,162.66f,542.78f,170.46f,546.98f,180.96f,548.08f,186.66f,546.78f,191.36f,544.88f,196.16f,541.58f,200.46f,536.98f,204.16f,530.78f,206.36f,524.68f,207.06f,516.28f,206.16f,511.68f,204.56f,508.08f,200.16f,501.88f,194.06f,497.08f,190.66f,495.28f,183.16f,493.38f,175.46f,493.58f,168.16f,495.88f,164.76f,497.78f,158.96f,502.88f,154.26f,510.68f,133.86f,509.38f,134.66f,490.88f,-61.24f,481.48f,-169.14f,476.88f,-169.74f,491.78f,-189.14f,490.88f,-190.24f,514.18f,-192.94f,514.08f,-191.04f,508.68f,-190.44f,500.98f,-192.04f,493.38f,-195.54f,486.58f,-198.04f,483.58f,-204.04f,478.78f,-211.14f,475.78f,-218.84f,474.98f,-222.64f,475.28f,-230.04f,477.68f,-236.44f,481.88f,-241.44f,487.78f,-244.64f,494.78f,-245.54f,498.48f,-245.54f,506.18f,-244.24f,511.68f,-245.94f,512.38f,-271.54f,511.28f,-272.44f,555.28f},new int[]{150},new int[]{0,1,2,7,5,6,11,9,10,15,13,14,16,17,18,22,20,21,23,24,25,26,27,28,26,29,30,30,31,32,45,33,34,38,35,36,36,37,38,35,39,40,40,41,42,34,43,44,33,46,47,15,50,12,50,51,52,52,53,54,55,56,57,60,58,59,63,60,61,61,62,63,63,64,65,65,66,67,70,68,69,67,70,71,72,73,74,0,2,3,5,7,4,9,11,8,13,15,12,16,18,19,20,22,19,29,26,28,26,32,33,39,35,38,34,40,42,46,33,45,4,52,54,58,55,57,58,63,55,71,65,67,70,67,68,0,72,74,55,0,3,11,50,8,50,15,49,23,16,19,19,22,23,32,26,30,40,34,35,45,34,44,7,52,4,63,58,60,55,65,71,0,71,72,16,48,15,48,16,23,33,47,26,43,34,42,52,7,50,65,55,63,54,3,4,49,15,48,48,23,25,26,47,25,0,55,71,12,50,11,48,25,47,3,54,55,8,50,7})
        };
        static readonly Plan[] Ground={
            new Plan(new float[]{-148.44f,-159.16f,-142.88f,-158.92f,-140.24f,-216.28f,-146.24f,-216.56f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-154.96f,-159.44f,-152.76f,-216.84f,-434.96f,-229.68f,-437.56f,-172.32f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{182.44f,-199.44f,181.56f,-199,180.32f,-198.84f,178.56f,-199.52f,177.88f,-200.20f,177.36f,-201.32f,160.12f,-202.12f,157.48f,-144.72f,396.96f,-133.84f,399.56f,-191.20f,183.60f,-201.04f},new int[]{22},new int[]{4,5,6,0,7,8,8,9,10,3,4,6,8,10,0,7,3,6,7,0,1,3,7,2,7,1,2}),
            new Plan(new float[]{-134.72f,7.04f,-132.88f,7.24f,-131.20f,8.52f,-125.40f,8.16f,-124.12f,6.92f,-122.40f,6.40f,-120.60f,6.76f,-119.04f,8.12f,-117.28f,8.24f,-115.64f,7.04f,-113.84f,6.80f,-112.12f,7.48f,-111.04f,8.76f,-98.84f,10.20f,-87.68f,12.56f,-75.96f,16.16f,-71.72f,25.52f,-68.68f,34.40f,-66.44f,43.48f,-65.20f,50.96f,-64.40f,67.40f,-73.92f,71.20f,-82.32f,73.68f,-90.96f,75.20f,-105.96f,76.08f,-109.28f,80.72f,-113,85.04f,-114.08f,142.92f,-99.60f,143.60f,-80.44f,146.12f,-58.20f,151,-35.96f,154.48f,-6.92f,156.68f,16.52f,156.60f,32,155.60f,79.40f,149.88f,107.96f,151,110.12f,85.56f,95.08f,85.20f,86.04f,83.68f,77.20f,81.12f,68.68f,77.72f,59.64f,72.80f,59.28f,63.28f,59.88f,54.92f,61.44f,46.60f,63.72f,39.20f,66.68f,31.96f,70.92f,24.36f,82.80f,21.60f,93.96f,19.88f,105.28f,19.08f,119.64f,19.76f,121.08f,18.60f,122.88f,18.28f,124.60f,18.88f,125.92f,20.32f,129.40f,20.80f,130.88f,19.80f,132.72f,19.60f,134.40f,20.28f,135.60f,21.76f,142.36f,23.04f,144.04f,22.04f,145.88f,22,147.48f,22.84f,148.44f,24.16f,149.32f,24.32f,176.36f,25.56f,178.08f,21.16f,179.80f,14,180.76f,6.56f,180.80f,-1.12f,178.64f,-14.12f,151.20f,-15.40f,149.44f,-15.28f,148.40f,-14.08f,146.68f,-13.44f,144.88f,-13.60f,143.20f,-14.88f,136.12f,-14.60f,134.80f,-13.40f,133.04f,-12.92f,131.28f,-13.32f,129.92f,-14.48f,126.96f,-14.44f,125.68f,-13.24f,123.92f,-12.80f,122.12f,-13.20f,120.80f,-14.40f,107.08f,-14.40f,95.48f,-15.60f,84.08f,-17.96f,72.92f,-21.20f,62.64f,-25.24f,48.68f,-31.84f,34.44f,-37.16f,24.92f,-39.72f,15.20f,-41.48f,-1.32f,-42.96f,-16.08f,-42.20f,-26.60f,-40.72f,-41.04f,-37.36f,-61.24f,-30.76f,-69.04f,-27.72f,-74.64f,-26.60f,-80.84f,-26.40f,-86.64f,-25.28f,-97.64f,-24.48f,-109.36f,-24.68f,-110.44f,-23.52f,-112.12f,-22.88f,-114.28f,-23.24f,-115.16f,-23.88f,-115.88f,-24.80f,-118.04f,-24.84f,-119.48f,-23.64f,-121.28f,-23.28f,-123,-23.84f,-124.28f,-25.16f,-129.08f,-25.60f,-130.72f,-24.36f,-132.52f,-24.12f,-134.20f,-24.76f,-135.44f,-26.16f,-143.84f,-26.92f,-153.44f,-29.04f,-154.96f,10.48f,-152.32f,10.60f,-137.52f,9.04f,-136.40f,7.72f},new int[]{262},new int[]{4,2,3,9,7,8,11,12,13,23,24,25,28,26,27,20,31,32,41,35,40,36,38,35,38,36,37,51,52,53,58,56,57,63,61,62,65,66,67,67,68,69,72,74,71,74,72,73,76,74,75,81,79,80,86,84,85,88,89,90,97,47,96,46,97,98,17,99,100,16,101,102,15,103,104,14,106,107,108,109,110,113,114,115,121,119,120,123,124,125,125,126,127,130,128,129,2,4,1,7,9,6,106,14,105,26,23,25,23,26,28,35,41,34,39,35,38,60,78,59,56,58,55,61,63,60,70,67,69,65,74,76,74,65,71,79,81,78,84,86,83,91,51,90,46,98,99,17,100,101,9,112,6,116,113,115,119,121,118,128,130,125,128,125,127,117,6,112,11,111,10,49,93,48,29,23,28,42,34,41,40,35,39,59,55,58,64,77,63,67,70,65,71,65,70,87,54,82,82,83,86,96,47,95,15,102,103,5,118,4,113,116,112,1,122,0,125,130,123,10,112,9,111,11,110,23,29,22,31,20,30,81,59,78,77,64,76,65,76,64,88,54,87,82,86,87,48,95,47,117,112,116,123,0,122,0,123,130,22,29,21,21,30,20,78,63,77,110,11,108,4,121,1,122,1,121,30,21,29,63,78,60,13,108,11,121,4,118,34,42,33,82,59,81,108,13,107,118,5,117,33,42,32,59,82,55,14,107,13,6,117,5,32,42,20,55,82,54,15,105,14,112,10,111,43,20,42,54,88,53,105,15,104,20,43,19,90,53,88,102,15,16,44,19,43,53,90,51,50,92,49,45,19,44,92,50,91,19,45,18,51,91,50,99,45,46,101,16,17,45,99,18,93,49,92,97,46,47,95,48,94,18,99,17,94,48,93}),
            new Plan(new float[]{-161.48f,10.20f,-159.96f,-29.52f,-174.92f,-30.20f,-177.04f,9.48f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-161.64f,185.76f,-162.56f,193.72f,-163.64f,198.24f,-160,198.40f,-157.80f,164.36f,-156.72f,141.04f,-159.96f,140.88f},new int[]{14},new int[]{1,2,3,6,4,5,4,6,0,0,1,3,4,0,3}),
            new Plan(new float[]{-171.40f,197.88f,-169.56f,195.32f,-169,192.84f,-168.16f,185.40f,-166.48f,140.60f,-451.80f,127.64f,-454.40f,185},new int[]{14},new int[]{0,1,2,0,4,5,0,5,6,3,0,2,4,0,3}),
            new Plan(new float[]{145.40f,189.56f,147.52f,207.64f,147.36f,213.32f,381.16f,223.96f,383.76f,166.56f,146.92f,155.80f},new int[]{12},new int[]{1,2,3,0,4,5,4,0,1,4,1,3}),
            new Plan(new float[]{-130.76f,562.36f,-130.76f,561.76f,-61.56f,565.48f,367.88f,584.92f,370,538.32f,203.08f,530.76f,204.16f,507.52f,200.16f,501.88f,194.04f,497.08f,190.64f,495.28f,183.16f,493.36f,175.44f,493.56f,168.16f,495.88f,164.76f,497.76f,158.96f,502.88f,154.24f,510.68f,133.84f,509.36f,134.64f,490.88f,-61.24f,481.48f,-169.16f,476.88f,-169.76f,491.76f,-173.44f,491.60f,-174.60f,493.24f,-175.44f,493.72f,-176.72f,493.88f,-177.96f,493.60f,-178.72f,493.08f,-179.76f,491.32f,-189.16f,490.88f,-190.24f,514.16f,-192.96f,514.08f,-191.04f,508.68f,-190.44f,500.96f,-192.04f,493.36f,-195.56f,486.56f,-198.04f,483.56f,-204.04f,478.76f,-211.16f,475.76f,-218.84f,474.96f,-222.64f,475.28f,-230.04f,477.68f,-236.44f,481.88f,-241.44f,487.76f,-244.64f,494.76f,-245.56f,498.48f,-245.56f,506.16f,-244.24f,511.68f,-245.96f,512.36f,-270.60f,511.32f,-270.56f,510.52f,-468.80f,501.52f,-470.64f,542.36f,-272.44f,551.36f,-272.32f,548.96f,-272.44f,555.28f,-210.56f,558.08f,-210.56f,558.72f,-205.40f,558.96f,-205.36f,557.88f,-135.84f,561.16f,-135.88f,562.12f,160.04f,539.48f,162.76f,542.84f,162.28f,553.68f,125.84f,552.16f,126.24f,543.36f,136.64f,543.68f,136.84f,538.48f},new int[]{122,136},new int[]{63,2,3,3,4,5,5,6,7,10,8,9,5,11,12,5,12,13,5,14,15,16,17,18,2,65,18,65,66,67,20,18,19,20,21,22,26,27,28,30,31,32,35,33,34,38,35,36,36,37,38,38,39,40,40,41,42,45,43,44,43,45,46,48,49,50,53,51,52,53,54,55,55,56,57,1,60,0,8,5,7,11,5,10,16,18,65,29,20,23,20,22,23,29,26,28,33,30,32,40,35,38,46,40,42,43,46,42,53,50,51,55,57,58,60,1,59,8,10,5,67,16,65,59,20,29,26,29,25,40,33,35,30,40,46,50,53,48,30,55,58,18,1,2,14,5,13,16,67,15,29,23,24,24,25,29,33,40,30,47,48,53,29,58,59,61,15,67,1,20,59,55,46,47,55,47,53,15,61,5,58,29,30,46,55,30,62,5,61,20,1,18,63,5,62,65,2,64,5,63,3,2,63,64})
        };
        static readonly Plan[] Podium={
            new Plan(new float[]{1.64f,294.76f,3.08f,257.16f,-15.52f,256.44f,-17,294.04f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-32.84f,255.92f,-34.24f,296.20f,-19.16f,296.72f,-17.76f,256.48f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{15.76f,297.84f,17,258.28f,6.92f,257.96f,5.68f,297.52f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-82.36f,433.60f,-79.12f,362.08f,-70.36f,187.04f,-122.04f,185.28f,-123.16f,230.80f,-123.96f,248,-123.56f,248.28f,-120.28f,248.72f,-119.12f,249.24f,-118.12f,250.40f,-117.76f,251.92f,-118.04f,253.16f,-118.76f,254.16f,-119.84f,254.84f,-121.08f,255.04f,-125.12f,254.56f,-127.88f,253.36f,-128.88f,252.28f,-130.36f,249.24f,-129.56f,230.60f,-128.48f,185.16f,-132.80f,185.16f,-144.64f,430.96f,-139.76f,431.24f,-139.56f,430.24f,-138.92f,429.16f,-137.88f,428.44f,-137,428.16f,-135.16f,428.48f,-133.80f,429.76f,-133.36f,431.24f,-133.76f,437.72f,-134,438.72f,-134.88f,440.16f,-135.04f,446.16f,-132.68f,446.56f,-93.44f,448.16f,-92.64f,433.12f},new int[]{76},new int[]{4,2,3,7,5,6,21,19,20,18,21,22,22,23,24,35,33,34,31,36,37,37,0,1,9,2,4,5,7,4,19,21,18,22,24,25,33,35,32,36,31,35,4,7,8,17,18,22,22,25,26,35,31,32,4,8,9,16,17,22,30,31,37,10,2,9,26,16,22,29,30,37,11,2,10,1,16,26,28,29,37,2,11,1,16,1,15,1,28,37,12,1,11,15,1,14,1,27,28,14,1,13,1,26,27,13,1,12}),
            new Plan(new float[]{115.92f,438.04f,115,437.68f,114.08f,436.80f,113.56f,435.68f,113.48f,434.72f,113.68f,433.80f,114.36f,432.76f,115.08f,432.16f,116.20f,431.76f,127.12f,193.96f,125.64f,193.92f,123,258.24f,122.44f,262.44f,121.80f,263.80f,119.84f,265.76f,117.36f,267.36f,116.12f,267.80f,112.64f,268.20f,103.88f,267.52f,102.80f,266.84f,102.24f,266.12f,101.80f,264.28f,102.44f,262.56f,103.40f,261.72f,104.28f,261.36f,112.72f,261.76f,114.64f,261.52f,116.28f,260.28f,116.56f,257.84f,119.20f,193.68f,64.04f,191.80f,54.32f,366.44f,50.88f,441.60f,62.76f,442.08f,62.28f,455.20f,99.44f,456.96f,102.12f,456.92f,102.60f,443.48f,115.64f,444.12f},new int[]{78},new int[]{11,8,9,9,10,11,28,25,26,26,27,28,24,29,30,33,31,32,33,34,35,35,36,37,1,38,0,12,8,11,25,28,24,4,37,3,33,35,37,2,38,1,13,8,12,29,24,28,5,37,4,38,2,37,14,8,13,23,24,30,37,2,3,15,8,14,22,23,30,6,37,5,16,8,15,21,22,30,37,6,33,31,16,17,31,21,30,31,17,18,21,31,20,16,31,8,31,19,20,8,31,7,31,18,19,7,31,6,33,6,31}),
            new Plan(new float[]{1.12f,313.04f,-17.48f,312.36f,-18.28f,333.60f,-17.56f,310.92f,-35.44f,310.36f,-36.76f,352.16f,-33.64f,356,-19,356.44f,-18.92f,353.96f,-0.40f,354.64f},new int[]{20},new int[]{0,1,2,2,3,4,8,5,6,6,7,8,2,9,0,5,2,4,9,2,8,5,8,2}),
            new Plan(new float[]{19.48f,312.80f,6.64f,312.32f,5.08f,355.76f,11.96f,356,14.76f,354.36f,16.72f,352.28f,18.20f,348.44f},new int[]{14},new int[]{6,1,2,2,3,4,4,5,6,1,6,0,2,4,6}),
            new Plan(new float[]{-53.76f,357.52f,-64.72f,356.96f,-65.16f,366.20f,-54.24f,366.76f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{45,389.36f,45.92f,387.64f,46.04f,385.72f,45.40f,383.92f,44.12f,382.48f,42.36f,381.72f,40.48f,381.68f,38.68f,382.44f,39.44f,375.20f,14.80f,372.64f,-10.20f,371.04f,-28.52f,370.52f,-46.84f,370.52f,-64.96f,371.04f,-64.72f,378.28f,-66.52f,377.72f,-68.36f,378,-69.92f,379.04f,-70.88f,380.64f,-71.04f,382.52f,-70.48f,384.12f,-69.36f,385.40f,-67.80f,386.12f,-66.12f,386.16f,-64.52f,385.52f,-46.64f,385,-31.04f,385,-30.88f,393.80f,-34.52f,394.40f,-42,396.28f,-43.56f,400.48f,-44.24f,404.92f,-43.92f,409.36f,-42.72f,413.64f,-35.76f,416.36f,-28.60f,418.40f,-21.28f,419.80f,-13.24f,420.56f,-6.08f,420.52f,1.68f,419.80f,9.32f,418.32f,16.76f,416.12f,18.08f,411.92f,18.64f,407.56f,18.44f,403.12f,17.48f,398.76f,8.08f,395.68f,4.12f,394.84f,4.56f,386.52f,13.60f,387.08f,37.92f,389.64f,39.56f,390.72f,41.52f,391.08f,43.44f,390.60f},new int[]{108},new int[]{0,1,2,5,3,4,7,5,6,7,8,9,12,26,11,14,12,13,14,15,16,19,17,18,16,19,20,20,21,22,20,23,24,30,28,29,28,30,31,34,32,33,27,34,35,47,37,38,47,40,46,42,40,41,40,42,43,46,44,45,39,47,38,0,51,52,52,53,0,3,0,2,51,3,7,48,9,10,25,12,14,19,16,17,23,20,22,34,31,32,31,34,28,37,27,36,46,40,43,46,43,44,3,51,0,7,3,5,26,10,11,16,20,14,34,27,28,40,47,39,51,7,50,49,7,9,20,24,14,36,27,35,37,47,27,7,49,50,14,24,25,48,27,47,9,48,49,12,25,26,27,48,26,10,26,48})
        };
        static readonly Plan[] Pier={
            new Plan(new float[]{-451.78f,127.63f,-454.39f,185.01f,-159.34f,198.43f,-156.73f,141.04f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{146.93f,155.81f,144.32f,213.19f,381.16f,223.96f,383.77f,166.58f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-434.96f,-229.69f,-437.57f,-172.31f,-142.87f,-158.90f,-140.26f,-216.29f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{160.11f,-202.10f,157.50f,-144.72f,396.97f,-133.83f,399.58f,-191.21f},new int[]{8},new int[]{0,1,2,2,3,0})
        };
        static readonly Plan[] Domestic={
            new Plan(new float[]{-468.80f,501.51f,-470.66f,542.35f,-272.42f,551.36f,-270.56f,510.52f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{163.39f,528.94f,161.27f,575.53f,367.89f,584.93f,370.01f,538.34f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-210.56f,558.72f,-205.38f,558.96f,-205.34f,557.88f,-135.84f,561.18f,-135.87f,562.12f,-130.76f,562.35f,-130.74f,561.78f,-61.54f,565.38f,-61.54f,565.50f,34.51f,569.87f,88.36f,572.18f,88.35f,572.32f,93.45f,572.55f,93.46f,572.38f,163.36f,575.58f,164.16f,553.78f,125.86f,552.18f,126.26f,543.38f,136.66f,543.68f,136.86f,538.48f,160.06f,539.48f,162.66f,542.78f,170.46f,546.98f,180.96f,548.08f,186.66f,546.78f,191.36f,544.88f,196.16f,541.58f,200.46f,536.98f,203.01f,532.71f,204.15f,507.51f,200.16f,501.88f,194.06f,497.08f,190.66f,495.28f,183.16f,493.38f,175.46f,493.58f,168.16f,495.88f,164.76f,497.78f,158.96f,502.88f,154.26f,510.68f,133.86f,509.38f,134.66f,490.88f,-61.24f,481.48f,-169.14f,476.88f,-169.74f,491.78f,-189.14f,490.88f,-190.24f,514.18f,-192.94f,514.08f,-191.04f,508.68f,-190.44f,500.98f,-192.04f,493.38f,-195.54f,486.58f,-198.04f,483.58f,-204.04f,478.78f,-211.14f,475.78f,-218.84f,474.98f,-222.64f,475.28f,-230.04f,477.68f,-236.44f,481.88f,-241.44f,487.78f,-244.64f,494.78f,-245.54f,498.48f,-245.54f,506.18f,-244.24f,511.68f,-245.94f,512.38f,-271.54f,511.28f,-272.44f,555.28f,-210.54f,558.08f},new int[]{134},new int[]{66,1,2,6,4,5,7,8,9,10,11,12,16,14,15,17,18,19,20,21,22,20,23,24,24,25,26,20,27,28,28,29,30,33,31,32,28,34,35,28,35,36,28,37,38,9,40,41,41,42,43,43,44,45,46,47,48,51,49,50,54,51,52,52,53,54,54,55,56,56,57,58,61,59,60,58,61,62,63,64,65,1,66,0,4,6,3,40,9,39,10,12,13,14,16,13,23,20,22,27,20,26,31,28,30,34,28,33,3,43,45,49,46,48,49,54,46,62,56,58,61,58,59,66,63,65,46,66,2,9,41,7,17,10,13,13,16,17,26,20,24,31,33,28,6,43,3,54,49,51,46,56,62,66,62,63,39,10,17,38,20,28,37,28,36,43,6,41,56,46,54,45,2,3,39,17,19,20,38,19,66,46,62,10,39,9,39,19,38,2,45,46,7,41,6})
        };
        static readonly Plan[] Core={
            new Plan(new float[]{-182.10f,6.20f,-181.07f,11.42f,-152.25f,12.73f,-134.20f,10.80f,-122.20f,10.10f,-114.30f,10.50f,-99.20f,12.30f,-88.20f,14.60f,-77.50f,17.90f,-73.70f,26.30f,-70.70f,35,-68.50f,43.90f,-67.30f,51.20f,-66.60f,66,-74.60f,69.20f,-82.80f,71.60f,-91.20f,73.10f,-108.60f,74.10f,-115.30f,73.30f,-116.90f,144.90f,-99.80f,145.70f,-80.80f,148.20f,-58.60f,153.10f,-36.20f,156.60f,-7,158.80f,16.60f,158.70f,32.20f,157.70f,79.50f,152,110,153.20f,112.30f,83.50f,95.30f,83.10f,86.50f,81.60f,77.90f,79.10f,69.60f,75.80f,61.70f,71.50f,61.40f,63.30f,62,55.20f,63.50f,47.10f,65.70f,39.90f,68.60f,32.90f,72.30f,26.20f,83.20f,23.70f,94.20f,22,105.30f,21.20f,122.60f,22,132.20f,23.30f,149.95f,26.59f,149.95f,26.47f,177.79f,27.74f,180.10f,21.80f,181.90f,14.40f,182.90f,6.70f,182.90f,-1.30f,180.46f,-16.18f,151.95f,-17.47f,151.95f,-17.56f,140.40f,-16.80f,123.90f,-16.50f,107.20f,-16.50f,95.80f,-17.70f,84.60f,-20,73.60f,-23.20f,63.50f,-27.20f,49.50f,-33.80f,35.10f,-39.20f,25.40f,-41.80f,15.50f,-43.60f,-1.30f,-45.10f,-16.30f,-44.30f,-27,-42.80f,-41.60f,-39.40f,-66.70f,-31.20f,-86.90f,-27.40f,-97.70f,-26.60f,-121.10f,-27,-143.50f,-29,-153.40f,-31.20f,-153.40f,-31.36f,-178.55f,-32.51f,-182,-17.60f,-182.90f,-9.40f,-182.90f,-1.60f},new int[]{164},new int[]{0,1,2,17,18,19,27,33,26,33,27,32,28,30,27,30,28,29,45,46,47,47,48,49,54,51,52,54,52,53,54,55,56,65,39,64,38,65,66,10,67,68,64,39,63,76,77,78,2,80,81,2,81,0,75,3,74,20,17,19,34,26,33,31,27,30,50,47,49,47,51,54,57,45,56,38,66,67,10,68,69,79,76,78,80,76,79,5,74,4,17,20,16,26,34,25,32,27,31,51,47,50,56,47,54,9,69,70,8,70,71,80,2,76,70,8,9,21,16,20,24,13,23,47,56,45,45,57,44,69,9,10,76,2,75,16,21,15,14,22,13,58,44,57,8,72,7,3,75,2,15,21,14,44,58,43,72,8,71,4,74,3,22,14,21,59,43,58,74,5,73,6,73,5,23,13,22,43,59,42,73,6,72,25,34,24,60,42,59,7,72,6,24,34,13,42,60,41,35,13,34,61,41,60,13,35,12,41,61,40,36,12,35,62,40,61,37,12,36,63,40,62,12,37,11,67,10,11,67,37,38,40,63,39,67,11,37,65,38,39})
        };
        static readonly Plan[] Wall={
            new Plan(new float[]{-180,5.89f,-179.31f,9.37f,-152.32f,10.60f,-134.37f,8.69f,-122.21f,7.98f,-114.12f,8.39f,-98.86f,10.21f,-87.67f,12.55f,-75.96f,16.16f,-71.73f,25.52f,-68.66f,34.40f,-66.42f,43.47f,-65.19f,50.98f,-64.41f,67.41f,-73.91f,71.21f,-82.31f,73.67f,-90.95f,75.21f,-108.67f,76.23f,-113.23f,75.68f,-114.73f,142.88f,-99.61f,143.59f,-80.43f,146.11f,-58.21f,151.02f,-35.96f,154.49f,-6.92f,156.68f,16.53f,156.58f,32.01f,155.59f,79.41f,149.87f,107.95f,151,110.11f,85.57f,95.10f,85.22f,86.02f,83.67f,77.21f,81.11f,68.70f,77.72f,59.63f,72.78f,59.28f,63.26f,59.89f,54.93f,61.44f,46.60f,63.70f,39.18f,66.69f,31.98f,70.90f,24.35f,82.80f,21.62f,93.96f,19.89f,105.27f,19.08f,122.79f,19.89f,132.54f,21.21f,149.32f,24.32f,176.37f,25.55f,178.07f,21.16f,179.81f,14.01f,180.78f,6.56f,180.78f,-1.13f,178.65f,-14.14f,151.19f,-15.39f,140.49f,-14.68f,123.92f,-14.38f,107.09f,-14.38f,95.48f,-15.60f,84.09f,-17.94f,72.91f,-21.19f,62.66f,-25.25f,48.67f,-31.85f,34.45f,-37.18f,24.94f,-39.73f,15.22f,-41.50f,-1.34f,-42.97f,-16.10f,-42.19f,-26.61f,-40.71f,-41.03f,-37.36f,-66.17f,-29.14f,-86.62f,-25.29f,-97.64f,-24.48f,-121.21f,-24.88f,-143.83f,-26.90f,-154.60f,-29.29f,-176.89f,-30.31f,-179.91f,-17.24f,-180.78f,-9.28f,-180.78f,-1.71f},new int[]{158},new int[]{0,1,2,17,18,19,27,33,26,33,27,32,28,30,27,30,28,29,48,46,47,46,48,49,50,53,46,51,52,53,63,39,62,38,63,64,10,65,66,62,39,61,76,74,75,74,76,77,2,78,0,73,2,3,20,17,19,34,26,33,31,27,30,50,46,49,53,50,51,55,45,54,38,64,65,10,66,67,2,74,77,2,77,78,17,20,16,26,34,25,32,27,31,54,46,53,56,44,55,9,67,68,8,68,69,74,2,73,72,3,4,21,16,20,25,34,24,46,54,45,57,43,56,63,38,39,3,72,73,72,4,5,16,21,15,14,22,13,45,55,44,58,42,57,61,40,60,72,5,71,71,5,6,15,21,14,44,56,43,41,59,40,71,6,70,22,14,21,43,57,42,59,41,58,7,70,6,23,13,22,42,58,41,8,70,7,13,24,34,60,40,59,70,8,69,24,13,23,40,61,39,68,8,9,35,13,34,67,9,10,65,10,11,13,35,12,65,11,37,36,12,35,65,37,38,37,12,36,12,37,11})
        };
        static readonly Plan[] Spine={
            new Plan(new float[]{-171.33f,14.22f,-174.53f,139.30f,-161.70f,139.94f,-156.30f,13.58f,-150.15f,12.92f,-150.16f,12.40f,-181.59f,10.97f,-180.95f,14.22f},new int[]{16},new int[]{0,1,2,3,4,5,0,6,7,0,2,3,6,3,5,6,0,3}),
            new Plan(new float[]{150.96f,155.40f,166.81f,156.04f,170.51f,29.14f,177.58f,29.43f,178.39f,27.34f,149.55f,26.03f,149.51f,26.94f,156.56f,28.25f},new int[]{16},new int[]{0,1,2,2,3,4,7,5,6,7,0,2,7,4,5,4,7,2}),
            new Plan(new float[]{173.04f,-19.55f,179.44f,-143.30f,166,-143.94f,159.70f,-18.49f,151.55f,-17.96f,151.51f,-17.07f,180.96f,-15.73f,180.25f,-20.05f},new int[]{16},new int[]{0,1,2,3,4,5,0,6,7,0,2,3,6,3,5,6,0,3}),
            new Plan(new float[]{-165.80f,-159.13f,-166.44f,-144.70f,-164.24f,-144.60f,-170.09f,-33.90f,-178.32f,-35.38f,-179.08f,-32.11f,-152.99f,-30.92f,-149.87f,-158.61f},new int[]{16},new int[]{0,1,2,3,4,5,7,0,2,3,5,6,6,7,2,2,3,6}),
            new Plan(new float[]{-245.92f,512.40f,-241.82f,411.70f,-232.62f,412.10f,-229.52f,334.70f,-241.62f,334.20f,-239.12f,272.80f,-232.22f,273.10f,-229.12f,196.20f,-242.02f,195.60f,-244.72f,259.40f,-251.82f,259.20f,-254.92f,334.60f,-264.32f,334.20f,-271.52f,511.30f},new int[]{28},new int[]{1,2,3,9,6,7,7,8,9,5,10,11,1,12,13,13,0,1,1,3,4,6,9,5,12,1,11,11,1,4,10,5,9,5,11,4}),
            new Plan(new float[]{154.23f,510.66f,156.63f,505.96f,161.73f,500.16f,155.23f,485.66f,156.63f,468.06f,162.93f,352.36f,157.83f,352.06f,162.53f,214.86f,149.83f,214.26f,142.53f,364.56f,145.83f,364.66f,139.83f,485.16f,137.53f,487.46f,136.93f,498.26f,134.33f,498.06f,133.93f,509.46f},new int[]{32},new int[]{1,2,3,10,5,6,6,7,8,6,9,10,11,12,13,13,14,15,13,0,1,5,10,4,9,6,8,0,13,15,11,4,10,3,13,1,4,11,3,13,3,11})
        };
        static readonly Plan[] Head={
            new Plan(new float[]{-387.48f,544.08f,-388.40f,564.34f,-383.81f,564.55f,-382.88f,544.29f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-300.25f,548.04f,-301.18f,568.54f,-295.67f,568.79f,-294.73f,548.30f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-373.47f,483.45f,-374.57f,507.70f,-367.74f,508.01f,-366.64f,483.76f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-461.31f,480.62f,-462.36f,503.70f,-456.69f,503.96f,-455.64f,480.88f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{163.34f,573.86f,162.78f,586.12f,167.77f,586.35f,168.33f,574.09f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{208.05f,575.90f,207.42f,589.71f,212.18f,589.93f,212.81f,576.11f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{261.08f,578.31f,260.47f,591.68f,265.38f,591.91f,265.99f,578.53f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{307.43f,580.42f,306.85f,593.11f,312.56f,593.37f,313.14f,580.68f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{362.37f,582.92f,361.80f,595.49f,367.27f,595.74f,367.85f,583.16f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{340.73f,516.49f,339.72f,538.63f,345.19f,538.88f,346.20f,516.74f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{291.16f,513.68f,290.13f,536.38f,295.17f,536.60f,296.20f,513.91f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{241.79f,496.98f,240.10f,534.10f,245.10f,534.33f,246.79f,497.21f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-395.57f,186.63f,-396.59f,209.04f,-387.88f,209.43f,-386.86f,187.03f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-310.66f,190.49f,-311.68f,213.10f,-303.09f,213.49f,-302.06f,190.88f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-269.31f,111.72f,-270.47f,137.04f,-261.43f,137.45f,-260.28f,112.13f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-352.70f,107.81f,-353.86f,133.25f,-345.59f,133.63f,-344.43f,108.18f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-436.29f,103.97f,-437.45f,129.45f,-429.74f,129.80f,-428.58f,104.32f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{199.46f,214.57f,198.43f,237.22f,203.94f,237.47f,204.97f,214.82f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{281.05f,218.28f,280.04f,240.45f,287.96f,240.81f,288.96f,218.64f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{364.57f,222.08f,363.53f,244.77f,371.17f,245.12f,372.20f,222.43f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{326.24f,140.37f,325.12f,164.88f,333.08f,165.24f,334.19f,140.73f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{242.44f,136.72f,241.33f,161.07f,249.36f,161.44f,250.47f,137.08f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{200.75f,135.86f,199.69f,159.18f,205.45f,159.44f,206.51f,136.12f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-377.48f,-170.63f,-378.43f,-149.71f,-370.32f,-149.34f,-369.37f,-170.26f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-293.12f,-166.79f,-294.14f,-144.47f,-286.43f,-144.12f,-285.41f,-166.44f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-210.33f,-163.02f,-211.34f,-140.87f,-203.43f,-140.51f,-202.42f,-162.66f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-248.16f,-243.37f,-249.22f,-220.06f,-241.51f,-219.71f,-240.45f,-243.02f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-331.54f,-247.56f,-332.61f,-223.85f,-324.82f,-223.50f,-323.74f,-247.20f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-416.19f,-250.81f,-417.25f,-227.70f,-409.37f,-227.34f,-408.32f,-250.45f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{214.72f,-143.08f,213.68f,-120.14f,219.63f,-119.87f,220.68f,-142.81f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{296.52f,-139.36f,295.52f,-117.45f,303.31f,-117.10f,304.31f,-139.01f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{380.11f,-135.56f,379.12f,-113.65f,386.95f,-113.30f,387.94f,-135.20f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{341.69f,-216.10f,340.63f,-192.68f,348.54f,-192.32f,349.60f,-215.74f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{258.02f,-220.06f,256.95f,-196.49f,264.82f,-196.13f,265.90f,-219.71f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{216.35f,-222.04f,215.28f,-198.38f,221.63f,-198.10f,222.70f,-221.75f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-210.47f,556.77f,-211.18f,572.36f,-205.95f,572.59f,-205.24f,557.01f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-135.75f,560.17f,-136.42f,574.96f,-131.15f,575.20f,-130.48f,560.41f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-61.43f,563.55f,-62.10f,578.38f,-56.63f,578.62f,-55.95f,563.80f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{13.66f,566.97f,13,581.47f,17.95f,581.70f,18.61f,567.19f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{88.46f,570.37f,87.82f,584.39f,92.97f,584.63f,93.61f,570.60f},new int[]{8},new int[]{0,1,2,2,3,0})
        };
        static readonly Plan[] Extra={
            new Plan(new float[]{4.55f,386.50f,13.58f,387.08f,37.94f,389.63f,39.57f,390.73f,41.51f,391.07f,43.43f,390.59f,44.99f,389.37f,45.90f,387.63f,46.04f,385.72f,45.41f,383.91f,44.12f,382.50f,42.38f,381.71f,40.46f,381.69f,38.69f,382.42f,39.44f,375.22f,14.80f,372.65f,-10.19f,371.05f,-28.54f,370.50f,-46.85f,370.50f,-64.94f,371.04f,-64.73f,378.27f,-66.52f,377.73f,-68.38f,378,-69.94f,379.04f,-70.89f,380.65f,-71.05f,382.52f,-70.49f,384.13f,-69.35f,385.39f,-67.80f,386.10f,-66.10f,386.15f,-64.52f,385.51f,-46.64f,384.99f,-31.03f,384.99f,-30.89f,393.82f,-34.52f,394.41f,-42.01f,396.28f,-43.57f,400.49f,-44.22f,404.94f,-43.94f,409.38f,-42.73f,413.66f,-35.78f,416.35f,-28.61f,418.40f,-21.28f,419.78f,-13.23f,420.56f,-6.07f,420.52f,1.67f,419.78f,9.31f,418.33f,16.77f,416.14f,18.07f,411.92f,18.64f,407.55f,18.45f,403.12f,17.50f,398.77f,8.08f,395.68f,4.13f,394.84f},new int[]{108},new int[]{2,3,4,7,5,6,9,7,8,12,9,10,10,11,12,13,14,15,20,31,18,20,18,19,25,22,24,22,23,24,30,26,28,26,27,28,28,29,30,36,34,35,34,36,37,40,38,39,33,40,41,53,43,44,53,46,52,48,46,47,46,48,49,52,50,51,45,53,44,7,4,5,9,12,7,2,12,13,0,15,16,31,20,30,22,25,21,26,21,25,40,37,38,37,40,34,46,53,45,52,46,49,52,49,50,12,4,7,4,12,2,32,18,31,26,30,21,40,33,34,33,43,53,2,13,1,21,30,20,42,33,41,43,33,42,15,1,13,18,32,17,0,33,53,17,32,16,33,0,32,0,16,32,1,15,0}),
            new Plan(new float[]{-144.65f,430.97f,-134.66f,431.49f,-135.04f,446.17f,-132.68f,446.57f,-93.42f,448.17f,-92.65f,433.13f,-82.36f,433.58f,-79.14f,362.07f,-70.35f,187.03f,-125.25f,185.18f,-132.79f,185.17f},new int[]{22},new int[]{1,2,3,3,4,5,5,6,7,7,8,9,7,0,1,1,3,5,10,7,9,0,7,10,7,1,5}),
            new Plan(new float[]{54.33f,366.44f,50.90f,441.60f,62.74f,442.09f,62.25f,455.91f,102.09f,457.91f,102.60f,443.48f,115.65f,444.12f,127.10f,193.97f,64.02f,191.79f},new int[]{18},new int[]{0,1,2,5,3,4,0,6,7,7,8,0,3,5,2,6,0,5,2,5,0}),
            new Plan(new float[]{-214.24f,377.86f,-189.42f,378.96f,-183.91f,254.89f,-208.75f,253.79f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-17.77f,256.47f,-32.83f,255.94f,-34.24f,296.21f,-19.17f,296.73f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-16.99f,294.03f,1.62f,294.76f,3.08f,257.15f,-15.52f,256.44f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{5.69f,297.50f,15.77f,297.82f,17.01f,258.28f,6.93f,257.97f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{5.08f,355.75f,11.97f,356,14.78f,354.37f,16.71f,352.30f,18.19f,348.44f,19.48f,312.80f,6.66f,312.34f},new int[]{14},new int[]{0,1,2,2,3,4,4,5,6,4,0,2,0,4,6}),
            new Plan(new float[]{-36.74f,352.14f,-33.63f,356,-18.98f,356.45f,-17.57f,310.91f,-35.43f,310.36f},new int[]{10},new int[]{0,1,2,0,3,4,3,0,2}),
            new Plan(new float[]{-19.02f,353.96f,-0.40f,354.63f,1.12f,313.05f,-17.50f,312.37f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-96.68f,303.90f,-95.49f,280.99f,-107.63f,280.36f,-108.81f,303.27f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-97.86f,334.76f,-97.02f,318.56f,-109.34f,317.93f,-110.18f,334.12f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-97.84f,357.73f,-97,341.54f,-109.33f,340.90f,-110.17f,357.09f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-99.28f,380.14f,-98.44f,363.95f,-110.76f,363.32f,-111.60f,379.51f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{87.52f,313.65f,88.36f,297.45f,76.04f,296.81f,75.20f,313},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{84.58f,335.79f,85.42f,319.60f,73.09f,318.96f,72.25f,335.15f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{83.65f,357.87f,84.49f,341.68f,72.17f,341.05f,71.32f,357.24f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{82.14f,387.68f,83.32f,364.78f,71.19f,364.14f,70,387.06f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-84.86f,305.81f,-84.63f,292.43f,-89.73f,292.34f,-89.96f,305.73f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-86.02f,330.76f,-85.79f,317.38f,-90.89f,317.29f,-91.12f,330.67f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{65.88f,337.49f,66.10f,324.10f,61.01f,324.02f,60.78f,337.40f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{66.63f,312.71f,66.87f,299.33f,61.76f,299.25f,61.54f,312.62f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{97.78f,450.52f,98.15f,442.11f,64.85f,440.63f,64.48f,449.02f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-98.81f,442.59f,-98.44f,434.19f,-131.73f,432.70f,-132.11f,441.10f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-65.18f,366.20f,-54.23f,366.74f,-53.78f,357.51f,-64.71f,356.97f},new int[]{8},new int[]{3,1,2,1,3,0})
        };

    }
}
