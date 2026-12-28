using UnityEngine;

namespace ReCivil
{
    // Miami International. Coordinates are in metres east and north of the public
    // anchor. Survey data © OpenStreetMap contributors, ODbL. See docs/miami.md.
    public sealed class TerminalKMIA : Form
    {
        public const double Lat=25.7945,Lon=-80.278;
        public const double PrivateLat=25.8071427,PrivateLon=-80.2771659;
        public const double TowerLat=25.79355385,TowerLon=-80.29980438;
        const float TowerX=-2182.958f,TowerZ=-105.207f;
        const float PrivateX=83.506f,PrivateZ=1405.805f;
        const int Pearl=0xf1f0e9,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x497b81,Ice=0x88a4a7,Pane=0x304651,Night=0x283b47;
        const int Limestone=0xe2dac8,Concrete=0xaaa79e,Apron=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalKMIA(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var site=new TerminalKMIA(target,origin,radians,detail);
            site.Concourses();
            site.North();
            site.South();
            site.Central();
            site.Garages();
            site.Trains();
            site.Boarding();
        }
        public static void BuildPrivate(Batch target,Vector3 origin,float radians,bool detail)
        {
            var site=new TerminalKMIA(target,origin,radians,detail);
            site.Private();
        }
        public static void BuildTower(Batch target,Vector3 origin,float radians,bool detail)
        {
            new TerminalKMIA(target,origin,radians,detail).Tower();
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
                    if(sign==1)Beam(a,b,.097f,Pearl,41,5);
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
        // Scissor-shaped apron concourses retain their surveyed setbacks.
        // The ground shell is cut back below several projecting boarding docks.
        void Concourses()
        {
            foreach(var p in Ground)Storey(p,-3.18f,5.24f,Limestone,43,false,true);
            foreach(var p in Fingers){
                Cap(p,5.26f,Shadow,41,true);
                Storey(p,5.26f,9.16f,Pane,18,true);
                Layer(p,9.16f,9.92f,Pearl,41);
            }
            for(int i=0;i<7;i++){
                var p=Shell[i];
                float h=(i==0?14.02f:i==1?11.81f:i==2?12.18f:i==3?12.87f:i==4?11.71f:i==5?13.81f:12.49f);
                int colour=i==6?0x275853:i==0?0x3d4f57:i==1?0x314955:0x405561;
                Cap(p,5.24f,Seam,41,true);
                if(high){
                    Storey(p,5.24f,6.07f,Pearl,41);
                    Storey(p,6.07f,h-1.19f,colour,18,true);
                    StoreyBand(p,h-1.34f,h-1.06f,Silver);
                    if(i==0||i==6)StoreyBand(p,9.93f,10.29f,Aluminium);
                }else Storey(p,5.24f,h-1.19f,colour,18);
                Layer(p,h-1.19f,h,i==3||i==4?0xd4d1c9:0xe3e3dd,41);
            }
            // Elevated departure curb and sheltered gallery, including the
            // radiused change of direction at the central processor.
            Plan canopy=Aux[6];
            Layer(canopy,11.78f,12.84f,Zinc,41);
            Cap(canopy,11.78f,Ledger,40,true);
            Layer(canopy,5.34f,6.31f,Concrete,43);
            Cap(canopy,5.34f,Seam,43,true);
            if(high){
                StoreyBand(canopy,12.73f,13.41f,Pearl);
                StoreyBand(canopy,6.19f,7.1f,Slate);
                foreach(var path in CurbPosts){
                    for(int i=0;i<path.Length;i+=2){
                        Vector3 v=At(path,i);
                        Beam(v-Y(2.4f),v+Y(11.85f),.54f,Limestone,43,8);
                        Drum(8,.51f,.94f,10.33f,11.81f,Pearl,43,v.x,v.z);
                    }
                }
            }
        }
        const int Ledger=0x919b9d;
        // D has deep glazed gate bays between pale concrete end walls.
        // The high circular light well at the eastern turn is open at the top.
        void North()
        {
            float[] pods={-620,384,-568,386,-467,390,-376,395,-220,318,-124.7f,321,-46.5f,325.9f,88.6f,332.08f,202,336.9f,308.2f,341.8f};
            Vector3 u=Pt(.999f,.0447f),v=-Right(u);
            for(int i=0;i<pods.Length;i+=2){
                Vector3 c=At(pods,i);
                Girder(c-u*15.01f+Y(19.75f)-v*2.41f,c+u*15.01f+Y(19.75f)-v*2.41f,6.49f,18.43f,0x314951,18);
                Girder(c-u*14.97f+Y(21.12f)-v*2.41f,c+u*14.97f+Y(21.12f)-v*2.41f,6.78f,1.5f,Pearl,41);
                foreach(int k in Both){
                    Vector3 x=c+u*(14.95f*k);
                    Girder(x-v*5.68f+Y(22.61f),x+v*1.46f+Y(22.61f),3.31f,22.83f,Pearl,43);
                }
                if(!high)continue;
                for(int j=0;j<9;j++){
                    Vector3 x=c+u*((j-4)*3.22f)+v*.92f;
                    Beam(x+Y(4.83f),x+Y(19.73f),.135f,Silver,41,5);
                }
                for(int j=0;j<4;j++){
                    Vector3 x=c+v*.94f+Y(7.31f+j*3.21f);
                    Girder(x-u*13.63f,x+u*13.63f,.46f,.36f,Silver,41);
                }
            }
            // Terminal processor facing the road, with a separate air intake
            // screen and pitched roof lights between service cores.
            Vector3 a=Pt(42.8f,254),b=Pt(274,264.36f);
            Girder(a+Y(20.49f),b+Y(20.49f),31.67f,6.54f,Pearl,41);
            Girder(a+Y(19.17f)-v*15.95f,b+Y(19.17f)-v*15.95f,.91f,2.16f,Shadow,40);
            Monitors(a+v*5,b+v*5,10,6.77f,15.36f,20.48f);
            Equipment(a-v*6,b-v*6,20.51f,13,6.54f);
            var ramp=Aux[8];
            Storey(ramp,13.76f,20.38f,0xcdd2d0,40,false,true);
            Storey(ramp,20.38f,24.83f,Pane,18,true);
            Layer(ramp,24.83f,27.43f,Silver,41);
            if(high)StoreyBand(ramp,26.81f,27.58f,Pearl);
            Equipment(Pt(-160,245),Pt(-115,248),27.44f,4,5.02f);
            // A circular two-level rotunda and the rolled rim around its oculus.
            Vector3 hub=Pt(478.65f,433.95f);
            Drum(high?40:18,25.76f,25.76f,13.96f,21.27f,Night,18,hub.x,hub.z);
            Drum(high?40:18,26.4f,26.4f,21.27f,22.93f,Pearl,41,hub.x,hub.z);
            Drum(high?32:16,11.59f,11.59f,22.93f,23.38f,Aqua,18,hub.x,hub.z);
            int n=high?40:16;
            for(int i=0;i<n;i++){
                float h=i*Mathf.PI*2/n,z=(i+1)*Mathf.PI*2/n;
                Vector3 p=Pt(Mathf.Cos(h),Mathf.Sin(h)),q=Pt(Mathf.Cos(z),Mathf.Sin(z));
                Vector3 cp=hub+p*12.19f+Y(22.91f),cq=hub+q*12.19f+Y(22.91f);
                Vector3 x=cp+Y(8.01f+p.z*1.83f),y=cq+Y(8.01f+q.z*1.83f);
                Quad(cp,x,y,cq,Pearl,41);
                Quad(cq-q*.61f,y-q*.61f,x-p*.61f,cp-p*.61f,Seam,41);
                Quad(x,x-p*.61f,y-q*.61f,y,Silver,41);
                if(!high)continue;
                Beam(cp-p*.48f,cq-q*.48f,.127f,Zinc,41,6);
                Beam(hub+p*25.83f+Y(14.02f),hub+p*25.83f+Y(21.44f),.12f,Aluminium,41,5);
                if(i>=n/2)continue;
                Beam(hub+Y(23.42f)+p*11.69f,hub+Y(23.42f)-p*11.69f,.082f,Aluminium,41,5);
            }
            // Roof of the low gate room beyond the rotunda and its sawtooth vents.
            Girder(Pt(505,432)+Y(18.53f),Pt(647,438.4f)+Y(18.53f),22.84f,4.65f,Aluminium,40);
            Monitors(Pt(510,432.2f),Pt(642,438.1f),9,14.21f,8.56f,18.54f);
            Equipment(Pt(525,416.5f),Pt(608,420.3f),14.05f,5,4.27f);
            Equipment(Pt(-340,319),Pt(-90,194),14.05f,15,5.51f);
            Girder(Pt(-739,346)+Y(20.36f),Pt(-742,427)+Y(20.36f),49.81f,6.58f,0xd7d7cf,41);
            Monitors(Pt(-740,351),Pt(-743,418),5,24.15f,8.76f,20.34f);
            // Skylight wells above the check-in lanes and ventilation plinths
            // distinguish the angled hall from the linear train deck.
            Monitors(Pt(-192,240),Pt(-63,173),7,14.88f,12.61f,14.04f);
            Monitors(Pt(-71,226),Pt(-19,259),4,16.87f,9.15f,14.02f);
            Girder(Pt(-55,202)+Y(18.38f),Pt(12,246)+Y(18.38f),12.94f,4.51f,Zinc,40);
            Equipment(Pt(-54,203),Pt(10,245),18.38f,5,5.49f);
            if(!high)return;
            for(int j=0;j<5;j++){
                Vector3 o=Vector3.Lerp(a,b,(j+.5f)*.2f);
                Girder(o-u*4.17f+Y(24.47f),o+u*4.17f+Y(24.47f),14.52f,4.25f,Silver,40);
            }
        }
        // Concourse J is a skewed, rolled shell. The east eave turns down
        // lower than the west. The end glass returns as a rake below the lip.
        static readonly Vector3 Jaxis=Pt(-.0432f,.99907f).normalized;
        static readonly Vector3 Jeast=Right(Jaxis);
        static readonly Vector3 Jtoe=Pt(450.89f,-439.34f);
        static Vector3 Jskin(float a,float distance)
        {
            float s=Mathf.Sin(a),c=Mathf.Cos(a);
            return Jtoe+Jeast*(22.57f*s-1.94f*c*c)+Jaxis*distance+Y(15.92f+9.66f*c-2.53f*s);
        }
        static Vector3 Jnormal(float a)
        {
            float s=Mathf.Sin(a),c=Mathf.Cos(a);
            return (Jeast*(9.66f*s+2.53f*c)+Y(22.57f*c+3.88f*s*c)).normalized;
        }
        void South()
        {
            int n=high?36:14;
            for(int i=0;i<n;i++){
                float a=Mathf.PI*(i/(float)n-.5f),b=Mathf.PI*((i+1f)/n-.5f);
                Vector3 p=Jskin(a,0),q=Jskin(b,0),u=Jskin(a,272),v=Jskin(b,272);
                Vector3 r=Jnormal(a),s=Jnormal(b);
                Vector3 pe=p-Jaxis*(3.7f+5.44f*Mathf.Cos(a)),qe=q-Jaxis*(3.7f+5.44f*Mathf.Cos(b));
                Vector3 l=r*.63f,h=s*.63f;
                QuadNormal(pe,u,v,qe,r,s,Crown,40);
                Quad(pe-l,qe-h,v-h,u-l,Aluminium,41);
                Quad(pe-l,pe,qe,qe-h,Silver,41);
                Quad(u-l,v-h,v,u,Silver,41);
                Vector3 aa=p-Y(p.y-11.34f),bb=q-Y(q.y-11.34f);
                Quad(aa,p,q,bb,0x386769,18);
                if(high){
                    if(i%2==0)Beam(aa-Jaxis*.119f,p-Jaxis*.119f,.126f,Pearl,41,5);
                    Beam(pe,qe,.143f,0xe3e8e5,41,5);
                    for(int j=0;j<12;j++){
                        Vector3 d=Jaxis*(j*22.86f+7.14f);
                        Beam(p+d+r*.056f,q+d+s*.056f,.091f,Aluminium,41,5);
                    }
                }
            }
            foreach(int sign in Both){
                Vector3 p=Jskin(Mathf.PI*.5f*sign,0),q=p+Jaxis*272;
                Vector3 a=p-Y(p.y-11.28f),b=a+Jaxis*272;
                Facade(sign<0?a:b,sign<0?b:a,0,p.y-11.28f,0x2b5554,4.98f);
                Girder(p-Jaxis*3.75f,q,.97f,.77f,Silver,41);
                if(!high)continue;
                for(int j=0;j<4;j++){
                    float h=6.35f+j*2.32f;
                    Girder(p-Y(p.y-h)+Jeast*(sign*.27f),q-Y(p.y-h)+Jeast*(sign*.27f),.42f,.156f,Zinc,41);
                }
                for(int j=0;j<14;j++){
                    Vector3 t=a+Jaxis*(j*19.68f+6.37f);
                    Beam(t-Y(5.92f),t+Y(p.y-11.26f),.241f,Silver,41,6);
                }
            }
            // Transoms follow the curve of the nose glazing. They stop
            // inside the rolled lip instead of cutting across its soffit.
            if(high)for(int j=0;j<6;j++){
                float lintel=13.24f+j*1.99f;
                int first=-1,last=-1;
                for(int k=0;k<=72;k++)if(Jskin(Mathf.PI*(k/72f-.5f),0).y>lintel+.58f){
                    if(first<0)first=k;
                    last=k;
                }
                if(last<=first)continue;
                Vector3 a=Jskin(Mathf.PI*(first/72f-.5f),0)-Jaxis*.141f;
                Vector3 b=Jskin(Mathf.PI*(last/72f-.5f),0)-Jaxis*.141f;
                Beam(a+Y(lintel-a.y),b+Y(lintel-b.y),.102f,Zinc,41,5);
            }
            // Raised arrivals gallery and the curved, silver upper enclosure
            // seen above the glazing on the apron side of the neck.
            Vector3 c=Jtoe+Jaxis*222.7f-Jeast*9.3f;
            Drum(high?24:12,7.12f,8.73f,23.5f,29.18f,Concrete,43,c.x,c.z,1.35f);
            Drum(high?24:12,9.78f,10.67f,29.18f,32.39f,Seam,40,c.x,c.z,1.31f);
            Drum(high?24:12,10.68f,10.98f,32.39f,33.81f,Aqua,18,c.x,c.z,1.31f);
            Drum(high?24:12,10.98f,11.23f,33.81f,36.11f,Zinc,41,c.x,c.z,1.31f);
            if(high)for(int j=0;j<4;j++)Drum(24,10.23f+.28f*j,10.23f+.28f*j,30.08f+.55f*j,30.15f+.55f*j,Aluminium,41,c.x,c.z,1.31f);
            Vector3 x=Pt(225,-121),y=Pt(443,-111.49f);
            Girder(x+Y(20.28f),y+Y(20.28f),46.31f,8.16f,Limestone,43);
            Girder(x+Y(18.46f)-Right(y-x)*23.31f,y+Y(18.46f)-Right(y-x)*23.31f,1.23f,4.9f,Pane,18);
            Arch(x+Y(20.19f),y+Y(20.19f),24.28f,2.17f);
            Monitors(x+Pt(12,1),y-Pt(16,.7f),9,9,14,21.96f);
            Girder(Pt(221,-149)+Y(16.93f),Pt(432,-139.62f)+Y(16.93f),31.42f,4.77f,Silver,41);
            Equipment(Pt(251,-154),Pt(396,-147.5f),16.94f,9,5.31f);
            // Circular connection between H and J holds an angled roof light.
            Drum(20,20.68f,20.68f,12.21f,17.42f,Pane,18,278.34f,-198.21f);
            Drum(20,21.47f,21.13f,17.42f,18.84f,Pearl,41,278.34f,-198.21f);
            Drum(20,15.21f,9.16f,18.84f,22.35f,Aqua,18,278.34f,-198.21f);
            if(high)for(int i=0;i<20;i++){
                Vector3 u=Pt(Mathf.Cos(i*Mathf.PI*.1f),Mathf.Sin(i*Mathf.PI*.1f)),o=Pt(278.34f,-198.21f);
                Beam(o+u*15.24f+Y(18.87f),o+u*9.21f+Y(22.43f),.123f,Pearl,41,5);
            }
        }
        // The central hotel rises above the E processor. Paired ribbons of
        // glass sit in deep reveals between projecting concrete piers.
        void Central()
        {
            Vector3 a=Pt(-116.46f,13.91f),b=Pt(-121.93f,143.46f);
            Vector3 d=(b-a).normalized,r=Right(d);
            Girder(a+Y(16.65f),b+Y(16.65f),27.19f,4.62f,Limestone,43);
            if(high){
                for(int i=0;i<6;i++){
                    float h=16.51f+3.34f*i;
                    Girder(a+Y(h+2.64f),b+Y(h+2.64f),24.39f,2.64f,0x526065,18);
                    Girder(a-d*.32f+Y(h+3.34f),b+d*.32f+Y(h+3.34f),25.25f,.73f,Limestone,43);
                }
                for(int j=0;j<=39;j++){
                    Vector3 o=Vector3.Lerp(a,b,j/39f);
                    foreach(int s in Both){
                        Vector3 p=o+r*(12.51f*s);
                        Girder(p-d*.31f+Y(36.71f),p+d*.31f+Y(36.71f),1.09f,20.28f,0xd6ccb9,43);
                    }
                }
            }else{
                Girder(a+Y(36.56f),b+Y(36.56f),24.58f,20.17f,0xa7a7a1,41);
                Girder(a+Y(28.41f),b+Y(28.41f),24.83f,2.78f,Pane,18);
            }
            Girder(a-d+Y(37.37f),b+d+Y(37.37f),26.73f,1.08f,Pearl,41);
            Equipment(a+d*16,b-d*14,37.38f,7,7.41f);
            Girder(a+d*45+Y(40.41f),a+d*72+Y(40.41f),17.21f,3.07f,0xdddacf,40);
            Layer(Aux[16],12.15f,17.77f,Limestone,43);
            Layer(Aux[17],12.1f,16.4f,Zinc,40);
            // Two low roofs frame the E Train track bed. The triangular
            // satellite arrival hall forms the crosspiece of the shuttle pier.
            Girder(Pt(-172,57)+Y(21.52f),Pt(-197,56.9f)+Y(21.52f),23.77f,1.65f,Pearl,41);
            Girder(Pt(-162.13f,57)+Y(20.11f),Pt(-157.5f,57.1f)+Y(20.11f),24.09f,8.13f,Seam,40);
            Girder(Pt(-564,82.6f)+Y(21.51f),Pt(-527,84.31f)+Y(21.51f),22.11f,1.58f,Pearl,41);
            Girder(Pt(-571,82.3f)+Y(20.13f),Pt(-567.9f,82.48f)+Y(20.13f),23.18f,8.44f,Seam,40);
            for(int k=0;k<2;k++){
                Vector3 p=Pt(-339f,67.77f),q=Pt(-208.7f,52.12f);
                Vector3 side=Right(q-p);
                p+=side*(k==0?-13:13);q+=side*(k==0?-13:13);
                Arch(p+Y(12.12f),q+Y(12.12f),7.15f,1.47f);
            }
            Arch(Pt(-606.48f,8.91f)+Y(11.73f),Pt(-612.39f,154.27f)+Y(11.73f),16.92f,3.74f);
            if(high){
                for(int i=0;i<10;i++){
                    Vector3 p=Pt(-608.12f-i*.56f,18.83f+i*13.68f);
                    Girder(p-Pt(2,.1f)+Y(16.43f),p+Pt(2,.1f)+Y(16.43f),8.43f,1.64f,Silver,41);
                }
            }
            var span=Aux[7];
            Cap(span,6.43f,Slate,41,true);
            Storey(span,6.43f,10.82f,Pane,18,true);
            Layer(span,10.82f,11.43f,Silver,41);
            foreach(Vector3 p in new[]{Pt(-231.7f,117),Pt(-218.38f,144),Pt(-205.28f,169),Pt(-192.94f,193)}){
                Beam(p-Y(2.39f),p+Y(6.59f),.76f,Concrete,43,7);
            }
            // F is the broad diagonal pier with four paired holding bays.
            a=Pt(-138.88f,-82.79f);b=Pt(-311.21f,-192.52f);
            Vector3 u=(b-a).normalized;
            Girder(a+Y(14.15f),b+Y(14.15f),14.86f,1.63f,Silver,41);
            Monitors(a,b,9,7.92f,12.33f,14.12f);
            for(int i=0;i<4;i++){
                Vector3 c=Pt(-158.2f-43.18f*i,-70.25f-27.45f*i);
                Arch(c-u*13.21f+Y(12.8f),c+u*13.21f+Y(12.8f),9.46f,2.35f,Silver);
            }
            Equipment(Pt(-321,-218),Pt(-383,-258),12.89f,6,6.74f);
            Girder(Pt(-112,-51)+Y(17.31f),Pt(-62.4f,-76.84f)+Y(17.31f),35.13f,4.73f,Pearl,41);
            Monitors(Pt(-103,-55),Pt(-72,-70),3,13.31f,6.24f,17.29f);
            Equipment(Pt(-115,-42),Pt(-70,-65),17.32f,3,5.63f);
            Girder(Pt(-47,-86)+Y(16.88f),Pt(34,-126)+Y(16.88f),17.17f,5.22f,Zinc,40);
            Monitors(Pt(-42,-89),Pt(31,-125),5,9.26f,10.63f,16.87f);
            Equipment(Pt(-93,-12),Pt(-77,-46),12.88f,3,5.87f);
            Equipment(Pt(67,-141),Pt(39,-158),13.81f,3,6.01f);
            // The adjoining G and H fingers have very different service spines.
            a=Pt(-2,-154.6f);b=Pt(-132.1f,-400.06f);
            Girder(a+Y(13.42f),b+Y(13.42f),9.91f,1.86f,Silver,41);
            Equipment(a+Right(b-a)*6.2f,b+Right(b-a)*6.2f,11.71f,16,4.39f);
            Monitors(a,b,9,6.24f,15.31f,13.39f);
            Girder(Pt(128,-184)+Y(15.47f),Pt(140,-492)+Y(15.47f),13.6f,1.81f,Pearl,40);
            Equipment(Pt(133,-235),Pt(142,-414),15.51f,11,7.91f);
            Arch(Pt(136,-424)+Y(13.78f),Pt(139,-500)+Y(13.78f),16.07f,3.28f);
            Girder(Pt(65,-134)+Y(18.37f),Pt(216,-127.62f)+Y(18.37f),43.64f,4.91f,0xdddcd5,41);
            Monitors(Pt(74,-138),Pt(212,-132.05f),6,23,13.62f,18.29f);
            Equipment(Pt(79,-118),Pt(203,-112.78f),18.37f,8,6.19f);
        }
        // FAA tower west of the passenger complex. The main shaft ends in
        // a trumpet-shaped collar. An inset gallery separates it from the cab.
        void Shaft(int n,float r,float s,float a,float b,float t,float u,int colour,int style)
        {
            for(int i=0;i<n;i++){
                float x=i*2*Mathf.PI/n,z=(i+1)*2*Mathf.PI/n;
                Vector3 p=Pt(Mathf.Cos(x),Mathf.Sin(x)),q=Pt(Mathf.Cos(z),Mathf.Sin(z));
                int j=m.V.Count;
                Quad(p*r+Y(a),p*s+Y(b),q*s+Y(b),q*r+Y(a),colour,style);
                m.Normals[j]=Rotate((p-Y(t)).normalized,yaw);
                m.Normals[j+1]=Rotate((p-Y(u)).normalized,yaw);
                m.Normals[j+2]=Rotate((q-Y(u)).normalized,yaw);
                m.Normals[j+3]=Rotate((q-Y(t)).normalized,yaw);
            }
        }
        void Tower()
        {
            Plan house=Control[1];
            Storey(house,-3.11f,4.18f,Limestone,43,false,true);
            Storey(house,4.18f,5.91f,Pane,18,high);
            Layer(house,5.91f,7.04f,Pearl,41);
            Equipment(Pt(30,-24),Pt(31,3),7.04f,4,6);
            int n=high?32:12;
            Drum(n,7.34f,7.18f,-3.32f,2.16f,Concrete,43);
            Shaft(n,6.86f,6.86f,2.16f,68.1f,0,0,0xebe8de,43);
            const int taupe=0xc6bfb3;
            int rings=high?8:3;
            for(int i=0;i<rings;i++){
                float a=(float)i/rings,b=(i+1f)/rings;
                Shaft(n,6.86f+4.14f*a*a,6.86f+4.14f*b*b,68.1f+14.07f*a,68.1f+14.07f*b,.5885f*a,.5885f*b,Pearl,41);
            }
            for(int i=0;i<4;i++){
                float angle=i*Mathf.PI*.5f+.36f;
                Vector3 v=Pt(Mathf.Cos(angle),Mathf.Sin(angle));
                Box(1.18f,1.65f,.26f,76.49f,taupe,43,v.x*6.79f,v.z*6.79f,angle);
                if(!high)continue;
                Vector3 a=v*7.39f;
                Girder(a-Right(v)*.53f+Y(74.86f),a+Right(v)*.53f+Y(74.86f),.137f,70.04f,Concrete,43);
            }
            if(high)for(int i=0;i<15;i++)Drum(n,6.89f,6.89f,7.3f+i*4.03f,7.375f+i*4.03f,0xbab6ae,43);
            Drum(n,11.03f,11.02f,82.17f,83.24f,Silver,41);
            Drum(n,10.6f,10.6f,83.24f,86.23f,Night,18);
            Drum(n,11.23f,11.23f,86.23f,90.17f,taupe,41);
            Drum(n,11.15f,9.32f,90.17f,91.07f,Seam,40);
            Drum(12,7.35f,6.11f,91.07f,92.13f,Shadow,41);
            Drum(12,6.11f,7.05f,92.13f,95.54f,0x234753,18);
            Drum(12,7.34f,7.34f,95.54f,96.89f,Slate,41);
            Drum(12,4.35f,4.35f,96.89f,99.24f,Aluminium,40);
            Drum(12,2.36f,2.57f,99.24f,100.28f,Shadow,41);
            Drum(12,2.57f,1.89f,100.28f,101.5f,Slate,41);
            if(!high)return;
            for(int i=0;i<24;i++){
                float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
                Vector3 p=Pt(Mathf.Cos(a),Mathf.Sin(a)),q=Pt(Mathf.Cos(b),Mathf.Sin(b));
                Beam(p*10.61f+Y(83.17f),p*10.61f+Y(86.35f),.094f,Seam,41,5);
                if(i%2==0)Beam(p*6.11f+Y(92),p*7.09f+Y(95.72f),.137f,Shadow,41,6);
                foreach(float h in new[]{90.76f,96.89f,99.24f}){
                    float r=h<93?8.57f:h<98?6.93f:4.13f;
                    Vector3 x=p*r+Y(h-.04f);
                    Beam(x,x+Y(1.04f),.062f,Seam,41,4);
                    for(int j=1;j<=2;j++)Beam(x+Y(.51f*j),q*r+Y(h-.04f+.51f*j),.053f,Seam,41,4);
                }
                if(i%6!=0)continue;
                Beam(p*5.71f+Y(96.82f),p*5.71f+Y(101.46f),.074f,Seam,41,6);
                Drum(6,.19f,.16f,99.91f,100.22f,0xcd5448,42,p.x*4.02f,p.z*4.02f);
            }
        }
        // Interrupted slab ends, ramp cores and the garage-to-terminal bridges
        // preserve the characteristic openings of the landside loop.
        void Garages()
        {
            foreach(var p in Walls)Storey(p,-3.21f,5.13f,0x5b6266,43);
            for(int deck=0;deck<Decks.Length;deck++){
                var p=Decks[deck];
                bool west=deck==3,annex=deck==2;
                int n=west?3:annex?6:5;
                float top=5.13f+n*3.48f;
                Cap(p,5.13f,Seam,43,true);
                if(high)for(int i=0;i<n;i++){
                    float y=5.13f+i*3.48f;
                    Storey(p,y,y+2.42f,annex?0xad9e93:Shadow,annex?40:18);
                    Storey(p,y+2.42f,y+3.48f,Limestone,43);
                    StoreyBand(p,y+3.38f,y+3.61f,Pearl);
                }else{
                    Storey(p,5.13f,top-.91f,0x808383,43);
                    Storey(p,top-.91f,top,Limestone,43);
                }
                Cap(p,top,0xaaa9a4,43);
                int first=0;
                foreach(int end in p.End){
                    for(int j=first;j<end;j+=2){
                        Vector3 a=At(p.Rim,j),b=At(p.Rim,j+2==end?first:j+2);
                        Vector3 d=(b-a).normalized;
                        int count=high?Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/9.31f)):1;
                        if((b-a).sqrMagnitude<4)continue;
                        for(int k=0;k<count;k++){
                            Vector3 x=Vector3.Lerp(a,b,(k+.31f)/count)-Right(d)*.29f;
                            Girder(x-d*.58f+Y(top+.84f),x+d*.58f+Y(top+.84f),.83f,top-4.21f,Pearl,43);
                        }
                    }
                    first=end;
                }
            }
            float[] lift={135.15f,94.74f,128.94f,198.47f,208.51f,100.47f,204.32f,201.51f,141.77f,-53.2f,136.97f,47.44f,221.32f,49.76f,310.37f,-41.98f};
            for(int j=0;j<lift.Length;j+=2){
                Vector3 p=At(lift,j),d=Pt(.999f,.044f),r=Right(d);
                float h=j>=12?29.78f:26.32f;
                Girder(p-d*6.47f+Y(h),p+d*6.47f+Y(h),10.29f,h-4.81f,j>=12?0xb65a43:0xd4d0c4,43);
                Girder(p-d*6.72f+Y(h+.65f),p+d*6.72f+Y(h+.65f),10.82f,.69f,Pearl,41);
                if(!high)continue;
                foreach(int sign in Both){
                    Vector3 a=p+r*(sign*5.21f);
                    Girder(a-d*2.1f+Y(h-1),a+d*2.1f+Y(h-1),.44f,h-6.31f,Pane,18);
                }
            }
            if(high){
                for(int j=0;j<4;j++){
                    Vector3 a=Pt(83+j*52,107+j*2.31f),b=a+Pt(-3.45f,82.01f);
                    Girder(a+Y(22.63f),b+Y(22.63f),12.54f,.31f,0x969997,43);
                    for(int i=0;i<22;i++){
                        Vector3 p=Vector3.Lerp(a,b,i/22f);
                        Beam(p-Pt(6.2f,.28f)+Y(22.73f),p+Pt(6.2f,.28f)+Y(22.73f),.085f,Silver,41,4);
                    }
                }
            }
            RoofParking();
            Plan centre=Aux[4];
            Storey(centre,10.12f,19.57f,0x326067,18,true);
            Layer(centre,19.57f,20.77f,Silver,41);
            Cap(centre,10.12f,Seam,41,true);
            for(int j=0;j<Walks.Length;j++){
                float top=j<2?19.18f:j<7?11.21f:j<10?16.86f:11.13f;
                float width=j<2?8.24f:j<7?4.72f:5.57f;
                var path=Walks[j];
                Course(path,width,top-4.64f,top-.67f,j<2?Aqua:Pane,18,false,true);
                Course(path,width+.56f,top-.67f,top,Pearl,41);
                if(!high)continue;
                Course(path,width+.28f,top-4.79f,top-4.23f,Silver,41);
                for(int k=2;k<path.Length;k+=2){
                    Vector3 a=At(path,k-2),b=At(path,k),r=Right(b-a);
                    int bays=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/7.34f));
                    for(int i=0;i<bays;i++)foreach(int sign in Both){
                        Vector3 p=Vector3.Lerp(a,b,i/(float)bays)+r*(sign*width*.506f);
                        Vector3 q=Vector3.Lerp(a,b,(i+1f)/bays)+r*(sign*width*.506f);
                        Beam(p+Y(top-4.37f),p+Y(top-.62f),.126f,Aluminium,41,5);
                        if(j<2)Beam(p+Y(top-(i%2==0?4.37f:.62f)),q+Y(top-(i%2==0?.62f:4.37f)),.139f,Silver,41,5);
                    }
                }
            }
        }
        // Shallow inclined ramps and roof-level ventilation openings. The
        // service stairs at Garage 6 are red, the Dolphin cores are pale.
        void ParkingRamp(Vector3 a,Vector3 b,float top,float width)
        {
            Vector3 d=(b-a).normalized,r=Right(d);
            Girder(a+Y(top+.13f),b+Y(top+.13f),width,.27f,0x505758,43);
            Girder(a+d*1.39f+Y(top+.64f),b-d*1.59f+Y(top+.24f),width-1.13f,.19f,0x858887,43);
            foreach(int s in Both){
                Vector3 v=r*(s*width*.5f);
                Girder(a+v+Y(top+1.19f),b+v+Y(top+1.19f),.49f,1.25f,Pearl,43);
                if(!high)continue;
                for(int i=0;i<7;i++){
                    Vector3 p=Vector3.Lerp(a,b,(i+.5f)/7)+v;
                    Girder(p-d*.41f+Y(top+1.34f),p+d*.41f+Y(top+1.34f),.83f,1.67f,Concrete,43);
                }
            }
        }
        void RoofParking()
        {
            Vector3 d=Pt(.99905f,.0435f),r=Right(d);
            ParkingRamp(Pt(240.4f,-35.9f),Pt(237.04f,40.7f),26.01f,11.63f);
            ParkingRamp(Pt(274.5f,42.3f),Pt(277.85f,-34.6f),26.01f,11.63f);
            ParkingRamp(Pt(107.7f,-42.51f),Pt(104.42f,32.77f),22.53f,11.17f);
            ParkingRamp(Pt(172.56f,35.86f),Pt(176.04f,-42.52f),22.53f,11.17f);
            ParkingRamp(Pt(105.03f,101.1f),Pt(101.29f,186.31f),22.53f,9.83f);
            ParkingRamp(Pt(260.64f,191.91f),Pt(264.13f,111.02f),22.53f,11.13f);
            Vector3 a=Pt(292.31f,5.72f);
            Girder(a-r*10.63f+Y(30.06f),a+r*10.63f+Y(30.06f),7.13f,4.31f,0xd45137,42);
            Girder(a-r*10.05f+Y(30.21f),a+r*10.05f+Y(30.21f),6.38f,.17f,Silver,41);
            // The long shaded parking aisle has a continuous segmented roof.
            Arch(Pt(180.33f,100.89f)+Y(25.19f),Pt(176.56f,193.29f)+Y(25.19f),6.64f,1.51f,Seam);
            for(int i=0;i<8;i++){
                Vector3 p=Pt(180.21f-i*.51f,101.2f+i*13.1f);
                Beam(p+Y(22.38f),p+Y(26.47f),.21f,Aluminium,41,6);
            }
            if(!high)return;
            for(int j=0;j<6;j++){
                Vector3 p=Pt(227.39f+j*15.41f,-52.11f+j*.67f);
                for(int i=0;i<2;i++){
                    Vector3 c=p-r*(i*107.31f);
                    Beam(c+Y(25.91f),c+Y(31.88f),.087f,Seam,41,5);
                    Girder(c-d*.94f+Y(31.99f),c+d*.94f+Y(31.99f),.59f,.29f,Seam,41);
                }
            }
            for(int j=0;j<3;j++){
                Vector3 p=Pt(89.6f+j*37.4f,-45.72f+j*1.59f);
                for(int i=0;i<29;i++){
                    Vector3 c=p-r*(i*3.02f);
                    Girder(c-d*4.49f+Y(22.58f),c+d*4.49f+Y(22.58f),.16f,.07f,Silver,41);
                }
            }
        }
        // Six separate guideways. Keep their distinct gauges, viaducts and
        // elevations through the three kinds of passenger station.
        static float Running(int i)=>i<2?21.76f:i<4?14.62f:14.19f;
        void Trains()
        {
            for(int i=0;i<Lines.Length;i++){
                var path=Lines[i];
                float h=Running(i);
                Course(path,4.01f,h-1.12f,h,Concrete,43,true,true);
                Course(path,2.43f,h-2.24f,h-1.09f,0x999b96,43,false,true);
                if(high)foreach(int s in Both){
                    Course(path,.28f,h-.2f,h+.67f,Ledger,41,true,false,1.84f*s);
                    Course(path,.31f,h+.67f,h+.81f,Zinc,41,true,false,1.84f*s);
                    Course(path,.37f,h,h+.067f,0x746f65,41,true,false,.81f*s);
                }
                var bends=Bents[i];
                for(int j=0;j<bends.Length;j+=4){
                    Vector3 p=At(bends,j),r=Right(At(bends,j+2)-p);
                    float lo=i<2?13.62f:i<4&&(p.x> -373||p.x< -523)?11.47f:-2.71f;
                    if(i<2&&!high)continue;
                    Beam(p+Y(lo),p+Y(h-1.38f),i<2?.67f:.87f,Concrete,43,high?8:5);
                    if(high){
                        Girder(p-r*2.11f+Y(h-1.1f),p+r*2.11f+Y(h-1.1f),1.67f,.94f,Silver,43);
                        foreach(int s in Both)Beam(p+Y(h-3.23f),p+r*(1.77f*s)+Y(h-1.37f),.33f,Limestone,43,5);
                    }
                }
            }
            foreach(var platform in Stations){
                float x=platform.Rim[0],z=platform.Rim[1];
                float h=z<123?14.19f:21.76f;
                Layer(platform,h-.93f,h+.24f,Silver,41);
                Cap(platform,h-.93f,Shadow,41,true);
                if(high)Storey(platform,h+.24f,h+4.41f,0x345862,18,true);
            }
            // Station ends are pitched towards the approaching trains. Each
            // stairwell carries a narrow flush roof light up the centre.
            Sky(Pt(412.1f,405.54f),Pt(.673f,.74f));
            Sky(Pt(146,310.9f),Pt(.999f,.045f));
            Sky(Pt(-170.8f,296.54f),Pt(.999f,.045f));
            Sky(Pt(-565.11f,362.7f),Pt(.999f,.045f));
            Mover();
        }
        void Sky(Vector3 c,Vector3 d)
        {
            d.Normalize();
            Vector3 r=Right(d);
            float h=Running(0);
            Girder(c-d*34.22f+Y(h+5.99f),c+d*34.22f+Y(h+5.99f),22.97f,1.16f,Pearl,41);
            Girder(c-d*37.12f+Y(h+7.45f),c+d*37.12f+Y(h+7.45f),14.11f,1.53f,0xcccac2,40);
            foreach(int s in Both){
                Vector3 x=c+d*(51.25f*s)+Y(h-1.47f),y=c+d*(31.96f*s)+Y(h+6.87f);
                Girder(x,y,8.08f,.74f,Aluminium,40);
                if(!high)continue;
                Girder(x+Y(.139f),y+Y(.139f),1.87f,.23f,0x6e8789,18);
                for(int j=0;j<8;j++){
                    Vector3 o=Vector3.Lerp(x,y,.056f+j*.121f)+Y(.19f);
                    Beam(o-r,o+r,.087f,Pearl,41,5);
                }
                for(int j=0;j<5;j++){
                    Vector3 o=c+d*((j-2)*14.56f)+r*(s*5.46f);
                    Beam(o+Y(h+4.34f),o+r*(s*5.94f)+Y(h+5.36f),.129f,Silver,41,5);
                    Beam(o+Y(h+.18f),o+Y(h+5.57f),.17f,Pearl,41,6);
                }
            }
        }
        void Mover()
        {
            Vector3 u=Pt(.999f,.045f),r=Right(u);
            Vector3 a=Pt(58.53f,68.14f),b=Pt(143.66f,71.93f);
            const int trim=0x686168;
            Girder(a+Y(14.15f),b+Y(14.15f),20.47f,2.17f,Concrete,43);
            Girder(a+Y(22.93f),b+Y(22.93f),20.92f,4.24f,trim,41);
            Girder(a+Y(23.67f),b+Y(23.67f),21.47f,.8f,Silver,41);
            // Separate side walls and a centre vestibule leave two real portals.
            foreach(int s in Both){
                Vector3 p=a+r*(10.26f*s),q=b+r*(10.26f*s);
                Girder(p+Y(24.96f),q+Y(24.96f),.98f,13.49f,trim,41);
                if(!high)continue;
                for(int j=0;j<8;j++){
                    float h=12.47f+j*1.67f;
                    Girder(p+Y(h),q+u*.13f+Y(h),1.11f,.85f,0xd6d6d6,41);
                }
                for(int j=0;j<5;j++){
                    Vector3 v=Vector3.Lerp(a,b,.1f+j*.2f)+r*(s*7.32f);
                    Beam(v-Y(2.93f),v+Y(12.47f),.79f,Concrete,43,8);
                }
            }
            Girder(b-u*4.88f+Y(22.95f),b+u*.25f+Y(22.95f),7.69f,9.65f,0x23585d,18);
            Girder(a+u*7.43f+Y(27.92f),a+u*22.49f+Y(27.92f),13.43f,4.26f,0x70b2ac,18);
            Girder(a+u*7.23f+Y(28.58f),a+u*22.68f+Y(28.58f),13.93f,.69f,Pearl,41);
            if(!high)return;
            Vector3 front=b+u*.29f;
            for(int j=-2;j<=2;j++){
                Vector3 v=front+r*(j*1.91f);
                Beam(v+Y(14.19f),v+Y(23.06f),.108f,Pearl,41,5);
            }
            for(int i=0;i<7;i++){
                Vector3 v=front+Y(14.43f+i*1.38f);
                Beam(v-r*3.85f,v+r*3.85f,.088f,Silver,41,5);
            }
            for(int i=0;i<12;i++){
                Vector3 x=front+u*(1.61f+.39f*i);
                Girder(x-r*2.28f+Y(15.76f-i*.151f),x+r*2.28f+Y(15.76f-i*.151f),.39f,.23f,Aluminium,41);
            }
            Equipment(a+u*27,b-u*9,23.76f,4,6.44f);
            for(int i=0;i<2;i++){
                Vector3 c=a+u*(30+24*i)+r*6.24f;
                Girder(c+Y(24.73f),c+u*18.54f+Y(24.73f),4.18f,1.11f,Aqua,18);
                for(int j=0;j<7;j++){
                    Vector3 v=c+u*(j*3.09f)+Y(24.78f);
                    Beam(v-r*2.27f,v+r*2.27f,.095f,Silver,41,5);
                }
            }
        }
        // The former Pan American headquarters is a compact court building.
        // Its external breeze-block screen stands clear of the window line.
        void Private()
        {
            Plan p=Remote[1];
            Layer(p,-3.23f,1.11f,0xbfab91,34,false);
            Storey(p,1.11f,10.78f,0x574d42,18);
            Layer(p,10.78f,11.56f,0xe4d7bf,43);
            Vector3 d=Pt(.99946f,.0329f),r=-Right(d);
            Vector3 a=Pt(-.04f,-4.6f);
            for(int i=0;i<4;i++){
                Vector3 begin=a+r*21.59f-d*21.33f;
                const int frame=0xdac9a7,ochre=0xb29975;
                for(int j=0;j<10;j++){
                    Vector3 v=begin+d*(j*4.265f);
                    if(i==0&&(j==4||j==5))continue;
                    Vector3 b=v+d*4.265f;
                    Girder(v+Y(1.96f),b+Y(1.96f),.58f,1.16f,ochre,34);
                    Girder(v+Y(11.43f),b+Y(11.43f),.79f,.42f,frame,34);
                    if(!high){
                        Girder(v+Y(10.93f),b+Y(10.93f),.31f,8.94f,0xab9271,34);
                        continue;
                    }
                    Beam(v+Y(.96f),v+Y(11.33f),.24f,frame,34,4);
                    // Open diamond-shaped cells. Recessed vertical webs tie the
                    // alternating rhombi to projecting horizontal shelf courses.
                    for(int k=0;k<6;k++){
                        float h=1.97f+k*1.51f;
                        Girder(v+Y(h+.16f),b+Y(h+.16f),.46f,.24f,ochre,34);
                        for(int c=0;c<3;c++){
                            Vector3 o=v+d*(c+.5f)*1.42167f+Y(h+.81f)+r*.05f;
                            foreach(int s in Both){
                                Vector3 end=o+d*.68f*s;
                                Beam(o-Y(.7f),end,.129f,frame,34,4);
                                Beam(end,o+Y(.7f),.129f,ochre,34,4);
                            }
                        }
                    }
                }
                Vector3 t=d;d=-r;r=t;
            }
            Vector3 e=a+r*26.72f;
            Girder(e-d*5.2f+Y(5.87f),e+d*5.2f+Y(5.87f),10.82f,.61f,0xe3cfac,41);
            Girder(e-r*3.46f-d*4.59f+Y(1.4f),e-r*3.46f+d*4.59f+Y(1.4f),3.89f,1.57f,0xc5b8a2,34);
            foreach(int s in Both){
                Vector3 v=e+d*(4.61f*s)+r*.16f;
                Beam(v-Y(2),v+Y(5.81f),.24f,0xaf8852,39,6);
                Vector3 side=a+d*4.24f*s+r*21.83f;
                Girder(side-r*1.11f+Y(11.67f),side+r*.24f+Y(11.67f),.59f,10.57f,0xb59b79,34);
            }
            for(int j=0;j<8;j++){
                Vector3 v=e+r*(-1.65f+j*.37f);
                Girder(v-d*3.33f+Y(1.39f-.17f*j),v+d*3.33f+Y(1.39f-.17f*j),.39f,1.58f,0xdad0bd,34);
            }
            Girder(a+r*21.65f-d*4.17f+Y(10.85f),a+r*21.65f+d*4.17f+Y(10.85f),.37f,9.87f,0x365659,18);
            if(!high)return;
            for(int j=0;j<5;j++){
                Vector3 v=a+r*21.89f+Y(2.87f+j*1.78f);
                Beam(v-d*4.11f,v+d*4.11f,.085f,0xc49e65,39,4);
            }
            foreach(int sign in Both){
                Vector3 v=e+d*4.63f*sign;
                Beam(v-r*4.43f+Y(1.32f),v-r*4.43f+Y(5.81f),.173f,0xb19567,39,6);
                Girder(v-r*4.89f+Y(5.47f),v+r*5.39f+Y(5.47f),.41f,.33f,0x8c6744,39);
                Beam(v+r*.08f+Y(1.32f),v+r*.08f+Y(2.31f),.065f,0xd3b67a,39,6);
                Vector3 stair=e+d*sign*3.12f-r*1.67f;
                Beam(stair+Y(2.43f),stair+r*2.79f+Y(1.12f),.088f,0xb99560,39,6);
                Beam(stair+r*2.79f-Y(.15f),stair+r*2.79f+Y(1.12f),.071f,0xbb985b,39,6);
                Beam(stair+Y(1.23f),stair+Y(2.43f),.071f,0xbb985b,39,6);
            }
            StoreyBand(p,11.48f,11.91f,0xe0cfb2);
            for(int i=0;i<6;i++){
                Vector3 v=a+r*21.47f+d*((i-2.5f)*1.39f);
                Beam(v+Y(1.25f),v+Y(10.88f),.106f,0xc8a366,39,6);
            }
            foreach(int s in Both){
                Vector3 c=a+d*15.1f*s;
                Equipment(c-r*10,c+r*9,11.56f,3,4);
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
                    Beam(p+Y(.47f),p+Y(5.44f),.24f,Seam,41,6);
                    Box(1.41f,.73f,-.13f,1.21f,Night,42,p.x,p.z,Mathf.Atan2(dir.z,dir.x));
                }
            }
        }
        // The departure roadway and its soffit use this same triangulation.
        // Restrict only elevated traffic here. Arrivals travel below the deck.
        public static RoadFloor BridgeFloor(Vector2 origin)
        {
            var plan=Aux[6];
            var points=new Vector2[plan.Rim.Length/2];
            for(int i=0;i<points.Length;i++)points[i]=new Vector2(plan.Rim[2*i],plan.Rim[2*i+1]);
            return new RoadFloor(origin,points,plan.Top,RoadFloor.Levels.First);
        }
        public static bool Covers(float east,float north)
        {
            if(east< -2090&&east> -2210&&north> -151&&north< -75){
                east-=TowerX;north-=TowerZ;
                return Control[0].Has(east,north)||Control[1].Has(east,north);
            }
            if(east< -1330||east>1260||north< -880||north>1450)return false;
            if(north>1310)return Remote[0].Has(east-PrivateX,north-PrivateZ);
            foreach(var p in Plans)if(p.Has(east,north))return true;
            foreach(var p in Aux)if(p.Has(east,north))return true;
            foreach(var p in Walks)if(NearPath(p,east,north,4.69f))return true;
            foreach(var p in Lines)if(NearPath(p,east,north,2.49f))return true;
            foreach(var p in Fixed)if(NearPath(p,east,north,3.2f))return true;
            foreach(var p in Arms)if(NearPath(p,east,north,2.33f))return true;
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
        static readonly float[][] CurbPosts={
            new float[]{280.69f,241.05f,52.15f,226.60f,30.25f,216.05f,6.70f,200.91f,-5.08f,193.34f,-16.85f,185.77f,-28.63f,178.20f,-31.31f,173.42f,-37.53f,160.88f,-43.75f,148.33f,-49.96f,135.79f,-52.62f,124.97f,-51.97f,110.99f,-51.31f,97,-50.66f,83.02f,-46.75f,-0.89f,-43.90f,-9.49f,-36.50f,-21.38f,-29.10f,-33.26f,-21.70f,-45.15f,-14.83f,-51.38f,-2.40f,-57.83f,10.02f,-64.29f,22.44f,-70.74f,34.86f,-77.20f,47.29f,-83.66f,59.71f,-90.11f,70.61f,-92.92f,84.59f,-92.18f,98.57f,-91.44f,112.55f,-90.70f,126.53f,-89.96f,140.51f,-89.23f,154.49f,-88.49f,168.47f,-87.75f,182.45f,-87.01f,196.43f,-86.27f,210.41f,-85.53f}
        };
        static readonly float[][] Fixed={
            new float[]{394.77f,312.35f,395.80f,311.31f,397.80f,309.71f},
            new float[]{416.77f,336.55f,417.86f,335.55f,418.86f,335.05f},
            new float[]{453.93f,377.41f,455.01f,376.45f,457.01f,375.85f},
            new float[]{537.24f,408.34f,535.79f,408.29f,532.69f,408.09f},
            new float[]{585.12f,409.63f,585.18f,408.30f,585.38f,406},
            new float[]{624.67f,411.35f,624.73f,409.98f,625.50f,408.31f},
            new float[]{630.59f,419.61f,630.65f,418.15f,630.75f,416.35f},
            new float[]{652.75f,434.92f,654.31f,434.98f,657.51f,435.08f},
            new float[]{651.76f,457.71f,653.26f,457.78f,654.66f,457.88f},
            new float[]{651.33f,467.46f,652.75f,468.93f,653.66f,470.53f},
            new float[]{627.03f,466.32f,626.96f,467.74f,626.96f,469.74f},
            new float[]{586.89f,464.44f,586.82f,465.90f,586.62f,468},
            new float[]{568.53f,463.57f,568.46f,465.04f,568.36f,466.74f},
            new float[]{499.60f,460.44f,499.53f,461.87f,499.44f,463.71f},
            new float[]{454.84f,458.33f,454.79f,459.72f,454.55f,461.55f},
            new float[]{451.09f,458.19f,451.03f,459.59f,449.78f,460.95f},
            new float[]{418.62f,427.20f,417.60f,428.13f,415.80f,427.76f},
            new float[]{323.73f,338.03f,325.20f,338.09f,326.67f,339.19f},
            new float[]{289.56f,332.89f,289.51f,334.36f,288.88f,336.09f},
            new float[]{221.15f,329.98f,221.11f,331.38f,220.98f,333.22f},
            new float[]{171.45f,328.08f,171.38f,329.49f,169.88f,331.79f},
            new float[]{106.72f,324.97f,106.65f,326.42f,106.60f,328.26f},
            new float[]{56.96f,322.64f,56.93f,324.08f,56.91f,325.92f},
            new float[]{-19.39f,319.36f,-19.44f,320.81f,-19.62f,322.64f},
            new float[]{-67.84f,317.15f,-67.91f,318.56f,-68.28f,320.36f},
            new float[]{-106.11f,315.39f,-106.17f,316.77f,-106.25f,318.61f},
            new float[]{-254.37f,310.36f,-253.41f,311.41f,-252.94f,313.19f},
            new float[]{-310.55f,381.88f,-309.59f,382.97f,-308.24f,384.22f},
            new float[]{-317.94f,387.33f,-317.19f,388.59f,-316.99f,390.99f},
            new float[]{-346.08f,393.83f,-346.20f,395.29f,-346.90f,397.09f},
            new float[]{-395.41f,386.02f,-395.49f,387.48f,-395.59f,389.18f},
            new float[]{-439.70f,383.67f,-439.78f,385.10f,-439.85f,386.94f},
            new float[]{-494.41f,381.17f,-494.48f,382.59f,-494.58f,384.59f},
            new float[]{-539.71f,379.06f,-539.78f,380.52f,-539.91f,382.36f},
            new float[]{-586.52f,377.07f,-586.58f,378.52f,-586.78f,380.32f},
            new float[]{-640.99f,374.54f,-641.06f,375.94f,-641.46f,377.64f},
            new float[]{-808.44f,402.22f,-808.73f,408.93f,-804.33f,409.03f},
            new float[]{-808.45f,402.22f,-808.51f,403.64f,-808.71f,408.94f},
            new float[]{-830.83f,401.23f,-830.89f,402.64f,-831.19f,407.74f},
            new float[]{-834.49f,404.27f,-831.17f,407.73f,-833.01f,407.63f},
            new float[]{-843.70f,399.74f,-845.17f,399.67f,-849.87f,399.27f},
            new float[]{-818.75f,399.21f,-818.69f,397.78f,-818.69f,395.78f},
            new float[]{-816.08f,293.38f,-816.14f,294.79f,-816.34f,297.29f},
            new float[]{-862.86f,291.22f,-862.93f,292.67f,-863.03f,295.07f},
            new float[]{-898.85f,289.60f,-898.92f,291.02f,-899.02f,293.72f},
            new float[]{-913.74f,288.94f,-913.81f,290.34f,-913.81f,293.44f},
            new float[]{-913.48f,286.90f,-913.41f,285.46f,-913.21f,282.46f},
            new float[]{-873.03f,288.72f,-872.97f,287.31f,-872.67f,284.31f},
            new float[]{-834.21f,286.93f,-834.15f,285.50f,-833.95f,282.70f},
            new float[]{-803.66f,291.87f,-803.60f,290.46f,-803.50f,287.66f},
            new float[]{-712.01f,340.02f,-711.95f,338.62f,-711.80f,336.79f},
            new float[]{-684.64f,341.57f,-684.56f,340.15f,-684.49f,338.31f},
            new float[]{-671.76f,342.28f,-671.88f,340.85f,-671.75f,339.01f},
            new float[]{-625.01f,344.11f,-624.94f,342.70f,-624.44f,340.70f},
            new float[]{-583.84f,345.98f,-583.77f,344.58f,-583.74f,342.74f},
            new float[]{-535.06f,348.24f,-535,346.77f,-533.60f,344.97f},
            new float[]{-476.58f,350.88f,-476.51f,349.43f,-475.65f,347.80f},
            new float[]{-419.85f,354.10f,-419.78f,352.69f,-419.74f,350.85f},
            new float[]{-377.80f,328.26f,-378.57f,326.72f,-378.52f,324.88f},
            new float[]{-334.23f,285.37f,-334.06f,283.74f,-333.20f,282.11f},
            new float[]{-305.16f,272.32f,-305.92f,270.79f,-305.71f,268.97f},
            new float[]{-256.21f,247.92f,-256.93f,246.49f,-257.23f,241.99f},
            new float[]{-234.95f,237.31f,-235.64f,235.92f,-236.84f,233.32f},
            new float[]{-165.80f,310.99f,-165.85f,312.41f,-166.05f,315.51f},
            new float[]{-581.44f,63.47f,-580.37f,62.50f,-579.73f,60.78f},
            new float[]{-577.13f,3.79f,-575.72f,4.47f,-574.62f,5.37f},
            new float[]{-603.62f,7.82f,-603.65f,6.45f,-600.25f,2.85f},
            new float[]{-608.95f,7.91f,-608.97f,6.56f,-612.17f,2.66f},
            new float[]{-635.70f,1.17f,-637.22f,0.56f,-638.46f,-0.80f},
            new float[]{-638.41f,62.89f,-639.81f,62.18f,-641.71f,59.98f},
            new float[]{-640.03f,95.79f,-641.18f,94.92f,-645.38f,90.42f},
            new float[]{-642.49f,157.56f,-643.50f,156.57f,-646.40f,154.07f},
            new float[]{-581.17f,98.50f,-580.04f,99.35f,-575.54f,104.05f},
            new float[]{-245.63f,72.03f,-246.50f,73.03f,-247.85f,74.28f},
            new float[]{-297.61f,85.54f,-297.41f,86.97f,-297.51f,89.37f},
            new float[]{-333.83f,90.54f,-333.64f,91.98f,-333.84f,93.98f},
            new float[]{-370,77.24f,-371.41f,77.51f,-374.31f,78.31f},
            new float[]{-222.90f,36.90f,-223.06f,35.47f,-223.26f,33.17f},
            new float[]{-304.07f,39.16f,-304.26f,37.66f,-304.36f,35.26f},
            new float[]{-333.58f,42.99f,-333.77f,41.53f,-335.37f,40.63f},
            new float[]{-340.34f,43.87f,-340.53f,42.42f,-343.23f,41.12f},
            new float[]{-372.04f,66.91f,-373.46f,67.20f,-375.14f,66.45f},
            new float[]{-167.20f,-93.25f,-167.93f,-92.02f,-168.73f,-90.92f},
            new float[]{-201.16f,-115.63f,-201.96f,-114.39f,-203.46f,-113.19f},
            new float[]{-245.02f,-143.68f,-245.79f,-142.46f,-247.19f,-141.26f},
            new float[]{-291.17f,-173.38f,-291.94f,-172.20f,-293.84f,-170.60f},
            new float[]{-358,-210.73f,-357.32f,-209.48f,-356.72f,-207.88f},
            new float[]{-361.19f,-212.93f,-362.60f,-212.99f,-364.44f,-213.08f},
            new float[]{-413.09f,-245.41f,-413.84f,-244.17f,-416.04f,-241.37f},
            new float[]{-414.86f,-247.77f,-416.30f,-247.84f,-418.90f,-247.74f},
            new float[]{-412.26f,-273.08f,-412.89f,-274.37f,-413.16f,-276.19f},
            new float[]{-368.62f,-294.14f,-367.91f,-295.41f,-367.43f,-297.19f},
            new float[]{-358.84f,-294.13f,-358.17f,-295.40f,-357.19f,-296.95f},
            new float[]{-356.87f,-292.47f,-355.38f,-292.42f,-353.54f,-292.32f},
            new float[]{-300.51f,-256.03f,-301.20f,-257.33f,-301.40f,-260.83f},
            new float[]{-297.06f,-254.20f,-295.66f,-254.17f,-293.66f,-252.97f},
            new float[]{-249.53f,-169.56f,-248.66f,-170.78f,-247.54f,-172.24f},
            new float[]{-202.86f,-138.28f,-201.86f,-139.27f,-200.58f,-140.59f},
            new float[]{-171.30f,-118.62f,-170.53f,-119.83f,-169.43f,-120.73f},
            new float[]{-371.39f,-294.13f,-372.11f,-295.43f,-373.53f,-296.60f},
            new float[]{-128.37f,-356.68f,-129.64f,-356.02f,-130.54f,-355.72f},
            new float[]{-114.67f,-323.15f,-115.98f,-322.52f,-117.79f,-322.19f},
            new float[]{-96.08f,-287.67f,-97.35f,-287.01f,-98.85f,-286.51f},
            new float[]{-149.76f,-398,-150.40f,-399.28f,-151.80f,-400.88f},
            new float[]{-134.24f,-402.80f,-134.90f,-404.07f,-135.73f,-405.71f},
            new float[]{-124.97f,-410.67f,-123.67f,-411.34f,-122.85f,-412.99f},
            new float[]{-115.21f,-391.83f,-113.92f,-392.50f,-110.22f,-394.60f},
            new float[]{-101.41f,-371.39f,-100.09f,-372.15f,-98.47f,-373.02f},
            new float[]{-82.39f,-329.25f,-81.09f,-329.92f,-79.81f,-331.23f},
            new float[]{-64.51f,-280.75f,-63.30f,-281.37f,-62,-281.97f},
            new float[]{-39.79f,-235.65f,-38.51f,-236.31f,-37.21f,-236.81f},
            new float[]{113.56f,-194.16f,112.07f,-192.76f,110.97f,-190.16f},
            new float[]{115.40f,-234.26f,113.97f,-234.33f,111.67f,-234.63f},
            new float[]{117.76f,-282.86f,116.43f,-282.92f,114.03f,-283.12f},
            new float[]{119.81f,-324.61f,118.42f,-324.68f,116.02f,-324.78f},
            new float[]{122.06f,-373.55f,120.77f,-373.60f,118.47f,-373.70f},
            new float[]{111.49f,-444.62f,111.54f,-446.11f,111.14f,-447.61f},
            new float[]{119.76f,-496.01f,118.25f,-496.07f,116.46f,-496.50f},
            new float[]{153.20f,-441.39f,154.63f,-441.32f,156.83f,-440.42f},
            new float[]{152.95f,-384.94f,154.50f,-384.87f,156.27f,-384.38f},
            new float[]{151.03f,-342.47f,152.54f,-342.40f,154.37f,-342.60f},
            new float[]{149.06f,-299.13f,150.61f,-299.06f,152.40f,-298.63f},
            new float[]{147.20f,-258,148.71f,-257.93f,150.13f,-256.75f},
            new float[]{155.03f,-481.80f,156.38f,-481.74f,161.98f,-482.04f},
            new float[]{417.58f,-189.16f,416.15f,-189.23f,414.31f,-189.27f},
            new float[]{418.95f,-217.46f,417.53f,-217.53f,416.30f,-218.89f},
            new float[]{422.25f,-285.34f,420.73f,-285.42f,418.89f,-285.32f},
            new float[]{423.84f,-318.20f,422.20f,-318.28f,419.40f,-319.88f},
            new float[]{426.58f,-374.68f,425.08f,-374.75f,422.28f,-374.15f},
            new float[]{427.89f,-401.68f,426.46f,-401.75f,422.86f,-400.15f},
            new float[]{430.69f,-437.12f,429.55f,-438.05f,425.75f,-438.35f},
            new float[]{431.70f,-442.01f,430.33f,-441.98f,426.53f,-442.18f},
            new float[]{433.74f,-446.99f,432.62f,-447.99f,431.50f,-449.45f},
            new float[]{439.76f,-447.18f,440.67f,-448.38f,440.87f,-448.98f},
            new float[]{466.10f,-445.17f,466.86f,-446.51f,467.63f,-448.19f},
            new float[]{472.51f,-432.59f,473.89f,-432.57f,475.71f,-432.80f},
            new float[]{468.65f,-393.64f,470.04f,-393.59f,471.54f,-392.89f},
            new float[]{466.14f,-329.32f,467.63f,-329.26f,469.46f,-329.05f},
            new float[]{465.17f,-304.67f,466.61f,-304.62f,468.11f,-303.56f},
            new float[]{457.88f,-234.40f,459.32f,-234.33f,461.16f,-234.30f},
            new float[]{456.58f,-206.97f,457.99f,-206.90f,459.49f,-206.80f}
        };
        static readonly float[][] Arms={
            new float[]{397.80f,309.71f,417,303.51f},
            new float[]{418.86f,335.05f,444.36f,346.55f},
            new float[]{457.01f,375.85f,483.71f,382.15f},
            new float[]{532.69f,408.09f,532.89f,404.49f,551.89f,392.19f},
            new float[]{585.38f,406,598.68f,383.60f},
            new float[]{625.50f,408.31f,636.83f,383.78f},
            new float[]{630.75f,416.35f,662.15f,398.75f},
            new float[]{657.51f,435.08f,680.21f,445.78f},
            new float[]{654.66f,457.88f,656.66f,459.68f,659.66f,459.78f,687.06f,482.68f},
            new float[]{653.66f,470.53f,666.35f,492.93f},
            new float[]{626.96f,469.74f,631.76f,474.64f,632.06f,477.14f,611.06f,484.44f},
            new float[]{586.62f,468,590.42f,474.80f,590.42f,478.20f,576.02f,497},
            new float[]{568.36f,466.74f,561.16f,470.34f,561.06f,472.94f,545.86f,481.94f},
            new float[]{499.44f,463.71f,499.03f,473.07f,488.33f,497.17f},
            new float[]{454.55f,461.55f,450.39f,494.02f},
            new float[]{449.78f,460.95f,416.53f,497.09f},
            new float[]{415.80f,427.76f,395.70f,423.63f},
            new float[]{326.67f,339.19f,338.40f,347.99f,339.30f,374.29f},
            new float[]{288.88f,336.09f,277.41f,367.26f},
            new float[]{220.98f,333.22f,220.41f,341.28f,214.41f,362.68f},
            new float[]{169.88f,331.79f,153.08f,358.39f},
            new float[]{106.60f,328.26f,106.15f,344.12f,93.55f,365.32f},
            new float[]{56.91f,325.92f,56.83f,333.98f,39.93f,353.18f,38.53f,355.48f},
            new float[]{-19.62f,322.64f,-22.94f,357.11f},
            new float[]{-68.28f,320.36f,-74.21f,348.96f},
            new float[]{-106.25f,318.61f,-106.57f,326.57f,-116.77f,326.17f,-147.57f,343.67f},
            new float[]{-252.94f,313.19f,-246.31f,338.01f},
            new float[]{-308.24f,384.22f,-290.29f,400.87f},
            new float[]{-316.99f,390.99f,-320.59f,412.09f},
            new float[]{-346.90f,397.09f,-363.20f,411.29f},
            new float[]{-395.59f,389.18f,-412.39f,407.48f},
            new float[]{-439.85f,386.94f,-440.08f,393.20f,-459.28f,402.80f},
            new float[]{-494.58f,384.59f,-509.88f,395.69f},
            new float[]{-539.91f,382.36f,-540.38f,389.32f,-559.28f,402.52f},
            new float[]{-586.78f,380.32f,-606.78f,398.42f},
            new float[]{-641.46f,377.64f,-652.36f,390.44f},
            new float[]{-804.33f,409.03f,-804.03f,405.53f,-790.03f,405.93f,-791.03f,418.13f,-789.93f,429.43f},
            new float[]{-808.71f,408.94f,-819.71f,408.24f,-820.71f,422.24f,-818.21f,430.44f},
            new float[]{-831.19f,407.74f,-831.29f,410.04f,-835.39f,409.94f,-836.29f,410.24f,-837.09f,410.74f,-849.19f,421.84f,-849.79f,422.74f,-849.99f,423.64f,-850.59f,430.74f,-848.89f,441.94f},
            new float[]{-833.01f,407.63f,-840.17f,407.23f,-841.17f,407.43f,-842.07f,408.23f,-868.47f,432.43f,-874.17f,442.13f},
            new float[]{-849.87f,399.27f,-855.07f,400.27f,-856.37f,400.27f,-860.07f,398.97f,-869.67f,393.97f},
            new float[]{-818.69f,395.78f,-814.69f,395.78f,-814.69f,396.98f,-810.99f,397.28f,-809.69f,395.88f,-808.49f,395.58f,-806.99f,395.88f,-805.79f,397.48f,-798.59f,397.58f,-798.89f,396.48f,-809.59f,391.08f},
            new float[]{-816.34f,297.29f,-812.54f,297.59f,-810.54f,296.89f,-807.94f,296.99f,-805.84f,299.19f,-800.94f,299.39f,-807.84f,312.19f},
            new float[]{-863.03f,295.07f,-859.33f,295.37f,-857.23f,294.47f,-847.73f,294.87f,-849.73f,298.27f,-853.83f,308.67f},
            new float[]{-899.02f,293.72f,-896.02f,293.92f,-893.22f,292.82f,-885.22f,293.42f,-886.82f,296.02f,-890.62f,304.02f},
            new float[]{-913.81f,293.44f,-921.61f,293.34f,-921.51f,290.94f,-922.21f,290.94f,-923.31f,292.34f,-927.61f,302.64f},
            new float[]{-913.21f,282.46f,-909.11f,282.66f,-909.11f,284.06f,-893.61f,285.06f,-893.81f,283.96f,-904.81f,279.26f},
            new float[]{-872.67f,284.31f,-868.67f,284.71f,-868.57f,285.91f,-857.07f,286.71f,-858.27f,285.11f,-866.77f,281.91f},
            new float[]{-833.95f,282.70f,-829.65f,282.90f,-829.65f,284.30f,-826.85f,284.50f,-826.95f,288,-818.95f,288.20f,-819.15f,287.50f,-827.75f,280.60f},
            new float[]{-803.50f,287.66f,-799.10f,287.76f,-799.30f,289.36f,-783,289.86f,-783,288.96f,-791.20f,285.46f},
            new float[]{-711.80f,336.79f,-711.35f,331.32f,-721.65f,330.72f,-727.55f,303.62f},
            new float[]{-684.49f,338.31f,-684.26f,332.65f,-696.46f,331.85f,-699.76f,306.35f},
            new float[]{-671.75f,339.01f,-671.28f,332.25f,-658.58f,321.45f},
            new float[]{-624.44f,340.70f,-612.04f,317},
            new float[]{-583.74f,342.74f,-583.57f,334.08f,-558.17f,325.38f},
            new float[]{-533.60f,344.97f,-513.80f,333.27f},
            new float[]{-475.65f,347.80f,-465.61f,328.83f},
            new float[]{-419.74f,350.85f,-419.58f,344.39f,-407.78f,315.89f},
            new float[]{-378.52f,324.88f,-377.87f,301.42f},
            new float[]{-333.20f,282.11f,-324.96f,266.54f},
            new float[]{-305.71f,268.97f,-303.92f,253.29f},
            new float[]{-257.23f,241.99f,-254.63f,224.49f},
            new float[]{-236.84f,233.32f,-220.24f,224.72f,-227.34f,201.02f},
            new float[]{-166.05f,315.51f,-185.65f,320.51f},
            new float[]{-579.73f,60.78f,-575.37f,49,-555.27f,43.10f},
            new float[]{-574.62f,5.37f,-564.42f,4.07f,-548.02f,-2.33f},
            new float[]{-600.25f,2.85f,-595.25f,-7.35f,-574.75f,-23.25f},
            new float[]{-612.17f,2.66f,-614.07f,-12.04f,-612.67f,-37.04f},
            new float[]{-638.46f,-0.80f,-642.02f,-4.64f,-654.82f,-19.74f},
            new float[]{-641.71f,59.98f,-647.91f,49.68f,-653.81f,40.18f,-665.41f,19.18f},
            new float[]{-645.38f,90.42f,-666.08f,86.92f},
            new float[]{-646.40f,154.07f,-661.90f,128.37f},
            new float[]{-575.54f,104.05f,-561.94f,121.75f},
            new float[]{-247.85f,74.28f,-266,91.13f},
            new float[]{-297.51f,89.37f,-315.41f,110.17f},
            new float[]{-333.84f,93.98f,-339.74f,101.18f,-346.24f,109.28f},
            new float[]{-374.31f,78.31f,-379.61f,100.21f,-391.81f,117.31f,-392.41f,119.91f,-396.41f,119.01f},
            new float[]{-223.26f,33.17f,-205.46f,25.87f},
            new float[]{-304.36f,35.26f,-284.86f,32.56f,-260.76f,34.56f},
            new float[]{-335.37f,40.63f,-342.17f,36.83f,-325.67f,9.83f},
            new float[]{-343.23f,41.12f,-360.23f,40.02f,-367.23f,30.92f,-365.23f,28.72f,-370.03f,3.62f},
            new float[]{-375.14f,66.45f,-382.66f,63.10f,-389.06f,47.70f},
            new float[]{-168.73f,-90.92f,-181.23f,-80.02f},
            new float[]{-203.46f,-113.19f,-221.46f,-105.09f},
            new float[]{-247.19f,-141.26f,-259.69f,-135.66f},
            new float[]{-293.84f,-170.60f,-308.14f,-162.50f},
            new float[]{-356.72f,-207.88f,-356.72f,-189.98f},
            new float[]{-364.44f,-213.08f,-391.60f,-214.39f},
            new float[]{-416.04f,-241.37f,-430.44f,-223.87f},
            new float[]{-418.90f,-247.74f,-429,-251.94f,-444.20f,-252.74f,-463.40f,-257.04f},
            new float[]{-413.16f,-276.19f,-415.79f,-293.57f},
            new float[]{-367.43f,-297.19f,-358.51f,-329.51f},
            new float[]{-357.19f,-296.95f,-345.97f,-314.60f,-328.37f,-333.40f},
            new float[]{-353.54f,-292.32f,-340.48f,-291.62f,-315.28f,-301.12f},
            new float[]{-301.40f,-260.83f,-286.30f,-272.43f},
            new float[]{-293.66f,-252.97f,-275.16f,-235.17f},
            new float[]{-247.54f,-172.24f,-237.46f,-185.38f,-233.36f,-182.68f},
            new float[]{-200.58f,-140.59f,-190.36f,-151.17f,-186.46f,-148.17f},
            new float[]{-169.43f,-120.73f,-143.63f,-120.33f},
            new float[]{-373.53f,-296.60f,-387.41f,-307.93f},
            new float[]{-130.54f,-355.72f,-150.84f,-359.42f,-165.44f,-376.02f},
            new float[]{-117.79f,-322.19f,-128.58f,-320.22f,-148.08f,-329.82f},
            new float[]{-98.85f,-286.51f,-121.35f,-294.71f},
            new float[]{-151.80f,-400.88f,-181.40f,-412.88f},
            new float[]{-135.73f,-405.71f,-139.60f,-413.37f,-138.40f,-434.87f},
            new float[]{-122.85f,-412.99f,-106.07f,-446.74f,-102.27f,-465.54f},
            new float[]{-110.22f,-394.60f,-107.62f,-424.80f,-82.82f,-438.60f},
            new float[]{-98.47f,-373.02f,-83.99f,-380.85f,-62.89f,-386.05f},
            new float[]{-79.81f,-331.23f,-68.29f,-343.02f,-50.39f,-330.92f},
            new float[]{-62,-281.97f,-58.20f,-287.67f,-39.90f,-279.57f},
            new float[]{-37.21f,-236.81f,-25.81f,-228.31f},
            new float[]{110.97f,-190.16f,92.47f,-195.06f},
            new float[]{111.67f,-234.63f,104.27f,-252.43f},
            new float[]{114.03f,-283.12f,110.43f,-300.02f},
            new float[]{116.02f,-324.78f,101.72f,-345.78f},
            new float[]{118.47f,-373.70f,99.07f,-395.80f},
            new float[]{111.14f,-447.61f,104.24f,-454.91f,99.24f,-469.41f},
            new float[]{116.46f,-496.50f,92.25f,-502.27f,67.35f,-494.17f},
            new float[]{156.83f,-440.42f,173.63f,-427.02f},
            new float[]{156.27f,-384.38f,184.20f,-376.77f},
            new float[]{154.37f,-342.60f,175.64f,-344.90f},
            new float[]{152.40f,-298.63f,170.61f,-294.26f},
            new float[]{150.13f,-256.75f,168.51f,-241.53f},
            new float[]{161.98f,-482.04f,181.28f,-478.74f},
            new float[]{414.31f,-189.27f,395.35f,-189.63f},
            new float[]{416.30f,-218.89f,398.33f,-238.73f},
            new float[]{418.89f,-285.32f,403.03f,-284.52f},
            new float[]{419.40f,-319.88f,404.70f,-332.88f},
            new float[]{422.28f,-374.15f,417.68f,-369.85f,397.78f,-381.45f},
            new float[]{422.86f,-400.15f,406.06f,-422.75f},
            new float[]{425.75f,-438.35f,414.85f,-453.95f,402.05f,-454.85f,402.55f,-456.95f,393.45f,-468.55f},
            new float[]{426.53f,-442.18f,414.93f,-458.78f,407.73f,-459.18f,407.83f,-475.38f},
            new float[]{431.50f,-449.45f,418.32f,-466.59f},
            new float[]{440.87f,-448.98f,435.47f,-459.48f,435.67f,-462.98f,451.07f,-473.48f},
            new float[]{467.63f,-448.19f,474.66f,-463.51f,492.86f,-465.81f},
            new float[]{475.71f,-432.80f,494.99f,-435.17f},
            new float[]{471.54f,-392.89f,483.74f,-383.99f},
            new float[]{469.46f,-329.05f,495.83f,-325.96f},
            new float[]{468.11f,-303.56f,490.91f,-287.52f},
            new float[]{461.16f,-234.30f,486.02f,-233.93f},
            new float[]{459.49f,-206.80f,487.89f,-193.60f}
        };
        static readonly float[][] Lines={
            new float[]{448.22f,433.14f,416,398.01f,358.93f,335.10f,353.88f,329.28f,346.28f,321.70f,341.88f,318.46f,335.26f,314.95f,328.87f,312.62f,323.56f,311.36f,316.94f,310.75f,295.73f,309.98f,-227.57f,286.05f,-235.20f,286.45f,-242.47f,287.42f,-248.36f,288.53f,-254.13f,290.04f,-261.55f,292.47f,-269.18f,295.87f,-275.96f,299.95f,-281.60f,303.70f,-287.09f,308.24f,-324.81f,342.35f,-332.17f,347.51f,-339.69f,352.03f,-345.85f,355.22f,-349.98f,356.91f,-356.40f,359.04f,-362.73f,360.66f,-372.21f,362.22f,-381.90f,362.58f,-401.53f,361.80f,-417.11f,361.44f,-518.99f,356.76f,-577.99f,353.77f,-625.34f,351.78f},
            new float[]{-625.56f,368.26f,-578.26f,370.35f,-470.58f,375.71f,-409.67f,378.15f,-392.87f,378.53f,-386.24f,378.02f,-378.90f,377.12f,-368.24f,374.74f,-361.15f,372.46f,-354.34f,369.91f,-342.27f,363.70f,-334.07f,358.26f,-328.82f,354.11f,-321.22f,347.47f,-299.19f,327.27f,-286.39f,317.35f,-278.52f,312.61f,-272.81f,309.93f,-266.97f,307.52f,-261.73f,305.78f,-249.39f,303.12f,-243.92f,302.23f,-225.83f,302.09f,14.94f,313.84f,82.76f,316.85f,136.53f,318.68f,202.05f,322.22f,307.05f,326.90f,314.76f,327.70f,321.73f,329.49f,330.38f,333.30f,339.21f,339.06f,344.46f,343.93f,378.24f,380.44f,435.85f,444.49f},
            new float[]{-163.15f,63.03f,-235.48f,59.98f,-248.18f,59.91f,-255.62f,60.15f,-267.55f,61.14f,-283.23f,62.77f,-492.41f,89.63f,-502.02f,90.40f,-510.17f,90.66f,-523.01f,90.52f,-565.82f,88.86f},
            new float[]{-163.15f,50.95f,-212.86f,49.52f,-223.22f,49.98f,-242.07f,52.08f,-344.73f,65.08f,-373.10f,69,-437.98f,77.37f,-456.10f,79.18f,-474.09f,79.72f,-522.48f,78.35f,-565.81f,76.39f},
            new float[]{60.58f,61.99f,156.32f,66.16f,217.12f,69.53f,269.15f,73.30f,381.46f,78.13f,416.10f,79.32f,440.45f,81.22f,470.44f,84.54f,502.39f,88.96f,521.49f,91.15f,535.16f,92.30f,549.76f,92.75f,574.36f,91.99f,598.04f,89.47f,605.96f,87.81f},
            new float[]{60.07f,74.97f,244.21f,83.70f,251.67f,83.20f,260.74f,81.06f,269.39f,78.54f,273.76f,77.66f,278.69f,77.25f,381.20f,82.21f,422.83f,83.94f,447.61f,85.75f,474.39f,89.53f,520.52f,95.36f,536.91f,96.39f,555.70f,96.60f,581.38f,94.92f,595.33f,93.58f,606.65f,91.43f}
        };
        static readonly float[][] Bents={
            new float[]{442.13f,426.51f,440.78f,425.03f,426.99f,410,425.64f,408.52f,411.88f,393.47f,410.53f,391.98f,396.83f,376.87f,395.48f,375.39f,381.78f,360.28f,380.44f,358.80f,366.73f,343.69f,365.39f,342.21f,351.69f,327.10f,350.28f,325.69f,333.57f,314.33f,331.69f,313.65f,311.65f,310.55f,309.65f,310.48f,289.27f,309.68f,287.27f,309.59f,266.89f,308.66f,264.89f,308.57f,244.52f,307.64f,242.52f,307.54f,222.14f,306.61f,220.14f,306.52f,199.76f,305.59f,197.76f,305.50f,177.39f,304.57f,175.39f,304.48f,155.01f,303.54f,153.01f,303.45f,132.63f,302.52f,130.63f,302.43f,110.26f,301.50f,108.26f,301.41f,87.88f,300.47f,85.88f,300.38f,65.50f,299.45f,63.50f,299.36f,43.13f,298.43f,41.13f,298.34f,20.75f,297.40f,18.75f,297.31f,-1.63f,296.38f,-3.63f,296.29f,-24,295.36f,-26,295.27f,-46.38f,294.33f,-48.38f,294.24f,-68.76f,293.31f,-70.76f,293.22f,-91.13f,292.29f,-93.13f,292.20f,-113.51f,291.26f,-115.51f,291.17f,-135.89f,290.24f,-137.89f,290.15f,-158.26f,289.22f,-160.26f,289.13f,-180.64f,288.20f,-182.64f,288.10f,-203.02f,287.17f,-205.02f,287.08f,-225.39f,286.15f,-227.39f,286.06f,-247.63f,288.39f,-249.57f,288.85f,-268.75f,295.67f,-270.49f,296.66f,-287.18f,308.32f,-288.66f,309.66f,-303.79f,323.34f,-305.27f,324.68f,-320.40f,338.37f,-321.89f,339.71f,-338.57f,351.36f,-340.31f,352.35f,-359.24f,359.77f,-361.18f,360.26f,-381.40f,362.57f,-383.40f,362.52f,-403.78f,361.74f,-405.78f,361.70f,-426.17f,361.02f,-428.17f,360.93f,-448.54f,360,-450.54f,359.90f,-470.92f,358.97f,-472.92f,358.88f,-493.30f,357.94f,-495.29f,357.85f,-515.67f,356.91f,-517.67f,356.82f,-538.04f,355.79f,-540.04f,355.69f,-560.42f,354.66f,-562.41f,354.56f,-582.79f,353.57f,-584.79f,353.48f,-605.17f,352.62f,-607.17f,352.54f},
            new float[]{-616.57f,368.65f,-614.57f,368.74f,-594.19f,369.64f,-592.19f,369.73f,-571.82f,370.67f,-569.82f,370.77f,-549.44f,371.78f,-547.45f,371.88f,-527.07f,372.89f,-525.07f,372.99f,-504.70f,374.01f,-502.70f,374.11f,-482.33f,375.12f,-480.33f,375.22f,-459.95f,376.13f,-457.95f,376.21f,-437.57f,377.03f,-435.57f,377.11f,-415.19f,377.93f,-413.19f,378.01f,-392.80f,378.52f,-390.80f,378.37f,-370.67f,375.28f,-368.72f,374.85f,-349.73f,367.54f,-347.95f,366.62f,-330.79f,355.67f,-329.23f,354.43f,-314,340.86f,-312.53f,339.50f,-297.37f,325.86f,-295.79f,324.64f,-279.10f,312.96f,-277.32f,312.05f,-258.24f,305.02f,-256.28f,304.60f,-236.11f,302.17f,-234.11f,302.16f,-213.73f,302.68f,-211.73f,302.78f,-191.35f,303.78f,-189.36f,303.87f,-168.98f,304.87f,-166.98f,304.96f,-146.61f,305.96f,-144.61f,306.06f,-124.23f,307.05f,-122.24f,307.15f,-101.86f,308.14f,-99.86f,308.24f,-79.49f,309.23f,-77.49f,309.33f,-57.11f,310.32f,-55.12f,310.42f,-34.74f,311.41f,-32.74f,311.51f,-12.37f,312.51f,-10.37f,312.60f,10.01f,313.60f,12,313.69f,32.38f,314.61f,34.38f,314.70f,54.76f,315.61f,56.76f,315.70f,77.14f,316.60f,79.14f,316.69f,99.52f,317.42f,101.52f,317.49f,121.91f,318.19f,123.91f,318.25f,144.29f,319.10f,146.29f,319.21f,166.66f,320.31f,168.66f,320.42f,189.03f,321.52f,191.02f,321.63f,211.40f,322.64f,213.40f,322.73f,233.78f,323.64f,235.77f,323.72f,256.15f,324.63f,258.15f,324.72f,278.53f,325.63f,280.53f,325.72f,300.91f,326.63f,302.91f,326.72f,322.92f,330.02f,324.76f,330.82f,341.93f,341.58f,343.40f,342.94f,357.33f,357.84f,358.69f,359.31f,372.54f,374.28f,373.90f,375.75f,387.61f,390.86f,388.94f,392.34f,402.59f,407.51f,403.92f,409,417.57f,424.16f,418.91f,425.65f,432.55f,440.82f,433.89f,442.30f},
            new float[]{-172.14f,62.65f,-174.14f,62.56f,-194.52f,61.70f,-196.52f,61.62f,-216.90f,60.76f,-218.90f,60.68f,-239.28f,59.96f,-241.28f,59.95f,-261.66f,60.65f,-263.65f,60.81f,-283.95f,62.86f,-285.93f,63.12f,-306.17f,65.72f,-308.15f,65.97f,-328.38f,68.57f,-330.37f,68.82f,-350.60f,71.42f,-352.58f,71.68f,-372.82f,74.28f,-374.80f,74.53f,-395.04f,77.13f,-397.02f,77.38f,-415.27f,79.73f,-417.25f,79.98f,-439.47f,82.84f,-441.45f,83.09f,-461.69f,85.69f,-463.67f,85.94f,-483.91f,88.54f,-485.89f,88.80f,-506.20f,90.53f,-508.20f,90.60f,-528.60f,90.31f,-530.60f,90.23f,-550.98f,89.43f,-552.98f,89.36f},
            new float[]{-172.14f,50.69f,-174.14f,50.63f,-194.54f,50.04f,-196.53f,49.99f,-216.92f,49.70f,-218.92f,49.79f,-239.22f,51.77f,-241.21f,51.99f,-261.45f,54.54f,-263.43f,54.79f,-283.67f,57.35f,-285.65f,57.60f,-305.89f,60.16f,-307.87f,60.42f,-328.11f,62.98f,-330.10f,63.23f,-350.33f,65.85f,-352.31f,66.13f,-372.52f,68.92f,-374.50f,69.18f,-394.73f,71.79f,-396.72f,72.04f,-416.95f,74.66f,-418.93f,74.91f,-439.17f,77.49f,-441.16f,77.69f,-461.48f,79.34f,-463.48f,79.40f,-483.87f,79.44f,-485.87f,79.38f,-506.26f,78.81f,-508.26f,78.75f,-528.65f,78.07f,-530.65f,77.98f,-551.03f,77.06f,-553.03f,76.97f},
            new float[]{466.40f,84.09f,468.39f,84.31f,492.67f,87.61f,494.65f,87.89f,518.97f,90.86f,520.95f,91.08f,549.39f,92.74f,551.39f,92.70f,567.88f,92.19f,569.88f,92.13f,594.27f,89.87f,596.26f,89.66f},
            new float[]{280.13f,77.32f,282.13f,77.41f,465.24f,88.24f,467.22f,88.52f,491.51f,91.70f,493.49f,91.95f,517.80f,95.02f,519.78f,95.27f,544.25f,96.47f,546.25f,96.49f,597.09f,93.25f,599.06f,92.87f}
        };
        static readonly float[][] Walks={
            new float[]{-65,141,-50.50f,133.90f,41,88.30f,49,79.90f},
            new float[]{-65,-21,-44,-8.90f,40,45.60f,48.80f,54.70f},
            new float[]{63,139.90f,-4.10f,170,-17.90f,186.30f,-29.80f,196.60f},
            new float[]{119,-58.50f,121,-64.40f,122.60f,-93.90f,123,-104},
            new float[]{210,-52,211.10f,-55.60f,217.30f,-89.90f,217.90f,-100},
            new float[]{244.40f,208,242.30f,254},
            new float[]{161.80f,202,164,247},
            new float[]{-62,62.70f,-42.30f,63.60f,42.50f,67.50f,64,68.50f},
            new float[]{48,84,68,95.10f},
            new float[]{46,42,77,33.20f},
            new float[]{-65,135,-26.50f,201.50f,44,229.60f,266.30f,240.20f},
            new float[]{-64,134.50f,-47.20f,128.70f,-41.50f,4.90f,-13,-48.20f,62,-87.70f,214,-81.10f,431.80f,-71.90f}
        };
        static readonly Plan[] Plans={
            new Plan(new float[]{-840.50f,293.66f,-840.70f,297.26f,-828.30f,297.76f,-828.20f,294.26f,-788.40f,296.06f,-793.20f,398.96f,-832.20f,397.16f,-832,393.76f,-844.80f,393.16f,-845.40f,405.26f,-833.10f,405.76f,-833,402.56f,-785.70f,404.66f,-783.60f,358.16f,-771.40f,358.66f,-771.90f,370.06f,-765.90f,370.36f,-766.20f,375.46f,-770.10f,375.26f,-772.70f,432.36f,-699.40f,435.66f,-696.90f,381.76f,-690.60f,382.06f,-690.20f,373.66f,-639.20f,376.06f,-639.50f,383.06f,-602.20f,384.76f,-601.90f,377.86f,-585.20f,378.56f,-585.50f,384.86f,-551.30f,386.46f,-551,379.96f,-484.70f,383.06f,-485,390.06f,-450.10f,391.66f,-449.80f,384.56f,-393.40f,387.56f,-393.30f,394.06f,-359.20f,395.46f,-359.10f,392.36f,-352.70f,394.26f,-346.20f,395.26f,-339.60f,395.36f,-333,394.56f,-326.60f,392.96f,-317.20f,388.56f,-309.60f,382.96f,-305,378.16f,-301.10f,372.86f,-297.90f,367.06f,-295.60f,360.86f,-294.10f,354.46f,-293.50f,347.86f,-287.70f,341.66f,-272.70f,342.36f,-272.40f,331.96f,-274.20f,330.36f,-251.70f,309.86f,-236.10f,310.56f,-236.40f,317.06f,-203.10f,318.46f,-202.80f,310.96f,-141.90f,313.36f,-142.20f,321.26f,-107.70f,322.66f,-107.40f,316.76f,-63.90f,318.76f,-64.20f,325.06f,-56.10f,325.36f,-56,323.76f,-35.50f,324.56f,-35.60f,326.16f,-28.80f,326.46f,-28.50f,320.46f,1.70f,321.56f,0.90f,339.16f,44.50f,340.96f,45.30f,323.76f,71.70f,324.46f,71.60f,331.16f,105.50f,332.56f,105.80f,326.36f,184.90f,330.16f,184.60f,335.96f,219.40f,337.36f,219.60f,331.36f,253.40f,332.56f,253.20f,339.66f,259.50f,339.96f,259.90f,333.46f,291,334.36f,291.10f,340.86f,325,342.26f,325.30f,334.46f,328.30f,335.16f,333.90f,338.46f,340.90f,344.76f,427.40f,438.86f,426.70f,458.66f,462.40f,460.06f,468.10f,463.06f,471.60f,464.06f,478.80f,464.96f,486,463.86f,492,461.46f,506.80f,462.26f,507.50f,449.66f,561.80f,451.86f,561.20f,464.66f,652.70f,468.96f,654.70f,422.96f,645.90f,422.46f,645.80f,418.76f,627.50f,418.06f,628,410.06f,535.90f,406.06f,535.60f,413.76f,509.20f,412.16f,509.60f,404.96f,469.20f,402.86f,457.40f,389.46f,462.10f,384.76f,455,376.46f,395.80f,311.36f,387.80f,303.46f,383.10f,307.26f,370.70f,293.66f,380.30f,284.96f,378.10f,282.76f,378.20f,278.46f,365,278.06f,365.10f,267.16f,353.20f,266.66f,352.70f,285.76f,350.60f,286.46f,350.40f,292.06f,294.90f,290.26f,295.20f,277.26f,297.30f,277.46f,303.90f,271.56f,301.80f,268.96f,305.30f,265.36f,305.50f,256.66f,267.80f,255.36f,268.10f,251.36f,175.50f,247.76f,175.90f,242.36f,42,236.16f,28.50f,227.66f,-35.70f,184.06f,-60.50f,132.96f,-159.60f,193.26f,-165.10f,195.86f,-164.70f,196.56f,-183.10f,206.36f,-181.70f,209.16f,-332.10f,284.16f,-335.90f,283.76f,-346.30f,289.86f,-349.10f,290.76f,-350.70f,292.06f,-365.20f,319.06f,-367,320.46f,-371.80f,321.46f,-374.20f,323.46f,-375.90f,326.46f,-377,326.26f,-379.40f,327.46f,-380.10f,329.86f,-378.70f,332.16f,-387.20f,348.16f,-397.10f,347.66f,-397.10f,346.86f,-402.80f,346.66f,-403.10f,353.46f,-430.50f,352.16f,-430.20f,345.46f,-436.60f,345.16f,-436.60f,346.86f,-457.50f,345.96f,-457.50f,344.66f,-462.70f,344.46f,-463,350.06f,-544.90f,346.36f,-544.60f,340.06f,-579,338.46f,-579.20f,344.76f,-636.40f,342.16f,-636.20f,336.26f,-642.90f,335.96f,-643,337.16f,-663.40f,336.16f,-663.30f,335.06f,-670.80f,334.76f,-671.10f,340.76f,-671.90f,340.86f,-687.80f,339.96f,-687.50f,334.56f,-710.10f,333.56f,-710.30f,338.66f,-726.30f,337.96f,-726.20f,335.56f,-737.10f,335.06f,-736.90f,331.16f,-777.50f,329.36f,-775.90f,295.56f,-780.80f,295.36f,-780.70f,291.46f,-828.10f,289.36f,-828,285.76f,-840,285.26f,-840.20f,288.76f,-915.90f,285.36f,-916.10f,290.26f,-782.40f,336.96f,-776.80f,337.26f,-777.30f,346.96f,-783,346.66f},new int[]{428,436},new int[]{3,1,2,6,7,8,11,9,10,216,217,13,14,15,16,17,18,19,17,20,21,21,22,23,27,25,26,28,29,30,35,33,34,39,37,38,43,162,42,162,43,161,161,44,45,161,46,47,161,49,50,161,51,52,56,54,55,58,59,60,65,63,64,69,67,68,70,71,72,74,75,76,81,79,80,82,83,84,89,87,88,93,91,92,97,98,99,99,100,101,101,102,103,104,105,106,107,108,109,109,110,111,111,112,113,107,114,115,117,118,119,120,121,122,125,123,124,126,127,128,128,129,130,130,131,132,133,134,135,140,138,139,140,141,142,143,144,145,145,146,147,149,150,151,151,152,153,153,154,155,156,157,158,158,159,160,162,163,164,165,166,167,165,168,169,171,172,173,178,176,177,179,180,181,186,184,185,190,188,189,191,192,193,199,197,198,200,201,202,215,203,204,204,205,206,4,207,208,211,209,210,0,212,213,1,3,0,9,11,8,216,13,14,20,17,19,25,27,24,28,30,31,33,35,32,37,39,36,42,162,41,46,161,45,49,161,48,54,56,53,58,60,61,63,65,62,67,69,66,70,72,73,74,76,77,79,81,78,82,84,85,87,89,86,91,93,90,101,104,99,104,101,103,119,104,106,113,109,111,107,115,116,96,122,123,126,128,130,130,132,133,138,140,137,140,142,143,155,62,153,65,151,62,161,158,160,162,164,165,168,165,167,171,173,174,176,178,175,179,181,182,184,186,183,188,190,187,191,193,194,197,199,196,215,204,214,209,211,208,212,0,211,208,3,4,6,8,11,202,216,14,16,17,21,31,186,28,156,52,53,44,161,43,48,161,47,156,56,57,155,58,61,73,149,66,73,69,70,147,81,145,86,143,85,136,89,90,104,119,99,109,113,107,114,107,113,96,123,125,126,130,133,137,140,143,153,62,151,52,158,161,162,165,169,170,171,174,35,179,182,23,194,195,24,190,191,16,202,14,0,208,211,208,0,3,5,6,11,23,199,21,199,23,196,32,183,31,51,161,50,69,73,66,145,85,143,136,90,93,99,119,97,107,116,106,126,135,125,135,126,133,136,137,143,62,155,61,52,156,158,39,169,170,179,35,178,24,191,194,216,202,215,207,4,206,5,11,12,200,21,199,186,31,183,41,162,40,77,147,74,89,136,86,120,97,119,106,116,117,96,135,95,85,145,82,156,57,155,39,162,169,32,182,183,190,24,187,204,206,4,13,5,12,194,23,24,39,170,36,78,147,77,143,86,136,106,117,119,93,135,136,149,73,148,187,27,186,217,5,13,174,36,170,81,147,78,122,97,120,135,94,95,21,200,16,5,217,4,36,175,35,82,145,81,97,122,96,196,23,195,4,217,214,135,96,125,204,4,214,135,93,94,203,215,202,148,74,147,202,16,200,74,148,73,187,24,27,66,149,65,28,186,27,151,65,149,35,182,32,58,155,57,178,35,175,156,53,56,175,36,174,40,162,39}),
            new Plan(new float[]{-641.80f,161.17f,-639.10f,161.17f,-629.20f,152.57f,-627.90f,154.07f,-627.90f,156.87f,-624.30f,157.07f,-620.80f,153.87f,-617.10f,153.97f,-617.20f,151.97f,-608.80f,152.27f,-608.80f,154.57f,-605.10f,154.57f,-602.70f,157.97f,-598.70f,158.37f,-598.50f,155.27f,-597.20f,153.97f,-587.70f,164.37f,-586.40f,164.47f,-582.40f,160.67f,-585.50f,156.77f,-588,156.57f,-596.90f,146.57f,-595.10f,110.77f,-596.20f,109.57f,-586.60f,100.07f,-583.90f,103.17f,-579.20f,98.57f,-582.20f,95.17f,-574.60f,89.07f,-567.80f,96.17f,-569.60f,97.87f,-567.70f,99.77f,-561.60f,99.97f,-561.60f,96.47f,-538.30f,97.57f,-538.40f,101.07f,-532.60f,101.17f,-530.90f,99.87f,-530.80f,99.17f,-532.20f,97.67f,-526.50f,92.77f,-524.80f,94.67f,-523.10f,92.97f,-522.40f,76.57f,-524.20f,74.67f,-526.10f,76.47f,-531.20f,70.97f,-529.10f,69.17f,-531,67.07f,-566.10f,65.77f,-576,73.97f,-581.10f,68.57f,-577.70f,65.47f,-582.40f,60.27f,-584,61.67f,-592.60f,51.97f,-590.90f,16.07f,-592,14.57f,-582.30f,5.77f,-579.50f,7.87f,-575.20f,3.97f,-578,0.27f,-580.70f,0.17f,-590.40f,9.17f,-591.90f,7.57f,-591.80f,4.67f,-595.60f,4.57f,-597,6.27f,-614.20f,6.57f,-617.10f,3.57f,-620.90f,3.57f,-621.10f,6.57f,-622.60f,7.87f,-632.50f,-3.33f,-637.70f,0.97f,-634.70f,4.67f,-631.90f,5.07f,-630.40f,3.47f,-621.60f,13.37f,-622.70f,14.67f,-624.50f,50.57f,-635,59.97f,-636.10f,58.87f,-640.40f,62.77f,-637.30f,66.37f,-634.60f,66.57f,-624.80f,57.47f,-626.80f,102.17f,-635.90f,92.17f,-637.50f,91.47f,-642,95.67f,-638.80f,99.47f,-636.10f,99.47f,-634.60f,98.17f,-627,106.87f,-628.80f,145.17f,-638.80f,154.57f,-640.60f,153.57f,-644.60f,157.67f},new int[]{198},new int[]{96,1,2,3,4,5,6,7,8,9,10,11,14,12,13,19,16,17,17,18,19,94,22,23,24,25,26,29,30,31,31,32,33,34,35,36,39,37,38,40,41,42,45,43,44,46,47,48,28,49,50,54,52,53,78,57,68,58,59,60,58,61,62,64,65,66,71,69,70,73,74,75,75,76,77,55,79,80,81,82,83,81,84,85,90,88,89,88,90,91,91,92,93,96,97,98,96,0,1,6,3,5,12,14,11,16,19,20,24,26,27,29,31,33,37,39,36,43,40,42,49,46,48,52,54,51,61,58,60,67,64,66,69,71,68,73,75,77,84,81,83,88,91,93,0,96,98,3,6,2,15,11,14,16,20,15,51,24,27,28,29,33,36,39,34,43,45,40,49,28,33,86,54,55,63,58,62,57,64,67,78,71,72,72,73,77,86,81,85,88,93,87,95,96,2,95,6,8,21,11,15,15,20,21,46,34,45,40,34,39,58,63,57,57,67,68,72,77,78,81,86,80,87,93,94,6,95,2,11,21,9,40,45,34,64,57,63,71,78,68,55,80,86,22,94,95,9,95,8,95,9,21,34,46,33,79,57,78,56,79,55,94,23,87,95,21,22,49,33,46,57,79,56,24,87,23,27,28,50,54,86,51,87,24,86,27,50,51,24,51,86}),
            new Plan(new float[]{-370.98f,79.68f,-349.78f,94.18f,-286.78f,85.48f,-279.18f,74.98f,-249.58f,70.48f,-237.78f,80.78f,-222.48f,79.28f,-222.58f,76.48f,-205.88f,73.68f,-200.58f,66.88f,-192.18f,66.98f,-183.68f,76.08f,-183.78f,82.28f,-178.18f,82.28f,-169.58f,91.78f,-169.58f,95.18f,-171.58f,95.98f,-172.18f,96.98f,-173.18f,122.78f,-172.48f,123.88f,-170.88f,124.48f,-171.08f,128.48f,-165.78f,129.08f,-157.18f,138.78f,-159.58f,190.88f,-161.08f,190.38f,-165.28f,192.48f,-163.88f,195.18f,-159.68f,193.28f,-60.48f,132.98f,-55.38f,-3.92f,-115.28f,-31.62f,-124.08f,-17.42f,-124.58f,-10.52f,-130.28f,-10.92f,-129.48f,-24.72f,-134.18f,-24.82f,-134.18f,-24.22f,-139.78f,-19.02f,-141.38f,-20.62f,-141.18f,-26.92f,-147.88f,-27.02f,-147.98f,-21.32f,-157.58f,-12.62f,-164.38f,-12.62f,-164.38f,-6.42f,-166.88f,-6.32f,-167.58f,-5.52f,-168.78f,17.08f,-168.08f,18.08f,-165.88f,18.18f,-166.08f,24.48f,-175.18f,32.78f,-181.68f,32.68f,-181.78f,39.38f,-190.88f,46.98f,-194.98f,46.98f,-198.18f,42.28f,-209.18f,42.08f,-217.78f,34.88f,-243.68f,37.78f,-250.68f,46.18f,-265.58f,47.78f,-266.38f,42.68f,-274.98f,36.88f,-287.88f,39.18f,-292.28f,36.18f,-359.98f,44.98f,-374.18f,63.48f},new int[]{138},new int[]{65,2,3,7,5,6,7,8,9,11,12,13,15,16,17,20,18,19,20,21,22,27,25,26,25,27,28,14,30,33,33,31,32,37,35,36,42,40,41,43,44,45,45,46,47,50,48,49,52,53,54,56,57,58,7,59,60,62,63,64,1,67,0,67,68,0,2,65,66,5,7,4,51,14,33,20,17,18,25,28,24,31,33,30,35,37,34,40,42,39,47,50,45,50,47,48,13,54,11,7,60,61,62,64,65,67,1,66,62,3,4,58,9,56,17,20,15,29,24,28,30,14,29,34,37,38,39,42,38,45,50,43,59,7,58,2,66,1,15,20,22,29,23,24,43,38,42,34,43,50,4,61,62,65,3,62,23,15,22,15,23,29,43,34,38,9,58,7,61,4,7,29,14,15,51,34,50,10,56,9,52,14,51,34,51,33,56,10,55,14,52,13,54,13,52,55,10,54,11,54,10}),
            new Plan(new float[]{-412.59f,-243.44f,-398.49f,-250.74f,-386.59f,-243.24f,-380.49f,-246.34f,-361.59f,-234.14f,-362.69f,-211.34f,-358.69f,-208.74f,-354.79f,-210.84f,-351.69f,-210.94f,-351.09f,-223.54f,-347.79f,-225.24f,-334.59f,-216.84f,-335.79f,-192.44f,-319.69f,-182.04f,-312.69f,-185.64f,-290.79f,-171.44f,-297.69f,-160.64f,-273.89f,-146.04f,-267.19f,-156.14f,-244.79f,-141.84f,-251.59f,-131.24f,-227.89f,-116.14f,-220.79f,-126.54f,-200.69f,-113.64f,-208.39f,-101.04f,-187.69f,-88.24f,-179.79f,-99.14f,-164.79f,-90.14f,-171.59f,-79.94f,-171.39f,-77.24f,-156.79f,-66.74f,-145.79f,-59.84f,-145.69f,-53.14f,-139.09f,-52.84f,-136.39f,-51.04f,-134.89f,-50.84f,-134.09f,-51.74f,-134.19f,-52.54f,-135.09f,-53.34f,-134.19f,-54.44f,-132.99f,-53.64f,-128.09f,-53.64f,-128.09f,-55.74f,-126.39f,-58.04f,-123.29f,-56.34f,-119.89f,-52.94f,-122.39f,-49.34f,-123.09f,-37.64f,-126.19f,-39.34f,-127.99f,-36.84f,-123.59f,-34.14f,-122.19f,-36.64f,-115.29f,-31.64f,-55.39f,-3.94f,-54.09f,-8.34f,-52.39f,-11.14f,-33.49f,-42.74f,-24.19f,-56.44f,-76.79f,-111.04f,-91.49f,-104.04f,-124.09f,-97.14f,-127.59f,-99.14f,-130.49f,-95.14f,-147.79f,-106.24f,-152.19f,-106.84f,-153.89f,-106.34f,-155.49f,-105.34f,-156.59f,-103.74f,-160.79f,-106.54f,-157.69f,-110.34f,-163.79f,-115.54f,-173.99f,-122.04f,-175.59f,-119.04f,-180.29f,-122.24f,-181.79f,-120.14f,-202.19f,-133.24f,-199.39f,-136.84f,-203.89f,-141.34f,-214.79f,-148.24f,-218.49f,-152.74f,-229.09f,-159.64f,-231.69f,-155.34f,-237.19f,-159.04f,-238.49f,-156.44f,-242.89f,-159.54f,-240.19f,-162.94f,-248.69f,-170.74f,-252.19f,-172.64f,-248.09f,-179.44f,-261.59f,-188.34f,-264.19f,-184.34f,-274.59f,-190.94f,-279.39f,-183.14f,-294.59f,-192.24f,-293.79f,-214.74f,-297.79f,-217.14f,-296.99f,-233.24f,-305.79f,-238.54f,-305.79f,-242.34f,-294.39f,-248.54f,-295.69f,-251.34f,-295.59f,-255.94f,-299.59f,-258.14f,-319.89f,-247.34f,-344.19f,-263.34f,-344.19f,-270.34f,-355.89f,-278.24f,-355.39f,-293.94f,-359.19f,-295.94f,-363.29f,-294.14f,-364.59f,-295.84f,-367.09f,-294.94f,-369.99f,-296.54f,-373.99f,-294.34f,-375.09f,-278.54f,-397.49f,-266.94f,-410.89f,-275.34f,-414.99f,-273.34f,-416.39f,-245.74f},new int[]{238},new int[]{1,2,3,7,5,6,7,8,9,14,12,13,15,16,17,19,20,21,23,24,25,27,28,29,62,30,31,31,32,33,38,34,35,35,36,37,42,40,41,51,46,47,47,48,49,47,50,51,54,52,53,59,56,58,56,57,58,60,61,62,65,67,64,67,65,66,68,69,70,70,71,72,72,73,74,75,76,77,81,79,80,81,82,83,84,85,86,90,88,89,90,91,92,93,94,95,95,96,97,98,99,100,100,101,102,104,105,106,109,107,108,109,110,111,111,112,113,115,116,117,1,118,0,9,5,7,12,14,11,15,17,18,19,21,22,23,25,26,30,27,29,34,38,33,35,37,38,40,42,39,50,47,49,55,52,54,56,52,55,43,60,62,64,67,63,26,70,72,22,77,78,79,81,78,18,86,87,88,90,87,11,97,103,98,100,102,107,109,106,114,111,113,1,117,118,5,9,4,93,14,15,84,19,83,68,27,67,39,33,38,39,42,43,52,46,51,56,45,52,27,63,67,26,72,74,22,78,81,18,90,92,98,102,103,114,109,111,117,1,115,4,9,10,92,15,18,33,39,31,46,52,45,70,26,68,19,81,83,90,18,87,97,98,103,109,114,106,3,115,1,103,10,11,81,19,22,43,31,39,56,59,45,23,74,75,86,18,84,10,104,4,3,106,114,115,3,114,104,10,103,75,22,23,62,31,43,45,59,44,77,22,75,15,92,93,4,104,3,106,3,104,27,68,26,60,44,59,14,95,11,97,11,95,44,60,43,95,14,93,30,62,27,19,84,18,63,27,62,74,23,26}),
            new Plan(new float[]{-113.92f,-325.71f,-116.62f,-323.91f,-113.32f,-317.01f,-110.32f,-318.71f,-97.52f,-293.91f,-100.22f,-292.51f,-96.62f,-285.61f,-94.02f,-287.01f,-85.62f,-270.61f,-75.82f,-275.71f,-62.02f,-249.11f,-69.42f,-245.31f,-66.22f,-239.11f,-64.92f,-239.71f,-59.82f,-229.71f,-60.52f,-229.41f,-56.42f,-221.41f,-54.02f,-222.71f,-40.92f,-197.51f,-42.72f,-196.61f,-37.02f,-185.61f,-30.82f,-188.91f,-17.02f,-162.31f,-24.82f,-158.21f,-21.22f,-151.11f,-24.82f,-149.21f,-28.92f,-136.41f,-76.82f,-111.01f,-24.22f,-56.51f,49.88f,-95.01f,63.68f,-102.91f,53.58f,-147.21f,35.98f,-138.61f,24.58f,-160.01f,8.28f,-165.21f,2.88f,-162.41f,-1.02f,-169.91f,-5.02f,-167.81f,-7.92f,-173.31f,-2.12f,-176.31f,-7.92f,-187.41f,-13.22f,-184.71f,-27.42f,-211.91f,-32.22f,-209.41f,-37.72f,-219.81f,-33.12f,-222.21f,-36.12f,-228.11f,-34.62f,-228.81f,-45.82f,-250.31f,-43.92f,-251.31f,-46.92f,-256.91f,-48.22f,-256.21f,-54.02f,-267.21f,-55.52f,-266.41f,-74.82f,-303.91f,-66.92f,-308.01f,-70.32f,-314.51f,-74.92f,-317.31f,-81.12f,-329.91f,-88.52f,-343.51f,-85.92f,-344.91f,-89.62f,-352.11f,-92.12f,-350.81f,-99.62f,-365.41f,-97.32f,-367.11f,-100.92f,-373.41f,-103.42f,-372.21f,-124.42f,-412.71f,-131.02f,-409.31f,-129.62f,-406.81f,-143.12f,-399.81f,-144.42f,-402.31f,-151.72f,-398.61f},new int[]{146},new int[]{3,1,2,7,5,6,7,8,9,13,11,12,14,15,16,18,19,20,22,23,24,24,25,26,26,27,28,32,29,30,30,31,32,35,33,34,35,36,37,41,39,40,21,42,43,44,45,46,46,47,48,51,49,50,51,52,53,54,55,56,0,58,59,62,60,61,66,64,65,69,67,68,70,71,72,1,3,0,5,7,4,11,13,10,14,16,17,18,20,21,29,26,28,26,29,32,33,35,32,39,41,38,14,46,48,49,51,48,54,56,57,60,62,59,64,66,63,67,69,66,66,72,0,7,54,4,54,7,9,48,13,14,43,18,21,26,32,24,24,32,35,42,21,41,10,53,9,3,57,58,0,62,63,70,66,69,72,66,70,57,4,54,46,14,17,24,35,22,41,22,38,53,10,51,0,59,62,66,0,63,44,18,43,22,35,37,9,53,54,58,0,3,41,21,22,38,22,37,4,57,3,18,44,17,51,10,48,46,17,44,13,48,10}),
            new Plan(new float[]{35.97f,-138.60f,53.57f,-147.20f,63.67f,-102.90f,98.97f,-101.20f,98.77f,-97.50f,213.07f,-92.30f,215.07f,-124.20f,216.27f,-124.10f,217.17f,-145.70f,236.07f,-144.50f,237.17f,-167.50f,271.97f,-166.10f,272.57f,-178.40f,266.17f,-181.70f,261.17f,-186.90f,259.47f,-190.10f,257.67f,-197.10f,155.27f,-191.50f,150.07f,-181.90f,139.47f,-182.30f,141.17f,-217.80f,144.27f,-217.70f,144.67f,-228.10f,147.27f,-228,155.67f,-413.30f,150.27f,-413.50f,150.77f,-424.70f,153.87f,-424.50f,157.37f,-501.90f,118.67f,-503.60f,116.97f,-466.20f,123.37f,-459.20f,123.17f,-455.20f,118.07f,-450.50f,113.37f,-450.70f,113.07f,-446,109.97f,-446.10f,108.87f,-420.60f,121.07f,-420,120.87f,-414.70f,128.17f,-414.40f,127.07f,-389.80f,121.37f,-390.10f,119.67f,-352.10f,121.57f,-352,121.07f,-341.30f,119.17f,-341.40f,117.37f,-303.10f,122.97f,-302.90f,122.47f,-292.20f,116.77f,-292.50f,115.57f,-266.30f,117.57f,-266.20f,117.17f,-255.80f,115.07f,-255.90f,113.97f,-234.30f,113.87f,-229.70f,116.37f,-229.60f,115.87f,-219,113.27f,-219.10f,112.07f,-192.80f,117.97f,-192.50f,116.27f,-157.20f,110.27f,-157.50f,110.87f,-169.30f,25.67f,-173.80f,24.57f,-160},new int[]{134},new int[]{1,2,3,3,4,5,6,7,8,8,9,10,13,11,12,10,16,17,20,21,22,41,24,25,31,27,28,28,29,30,33,34,35,35,36,37,38,39,40,44,42,43,45,46,47,52,50,51,53,54,55,55,56,57,58,59,60,1,64,65,1,66,0,6,3,5,11,13,10,16,10,15,24,48,23,28,30,31,38,35,37,42,44,41,45,47,48,50,52,49,22,55,57,58,60,61,66,1,65,18,6,8,10,13,14,8,17,18,41,25,40,27,31,26,35,38,33,24,44,45,23,53,22,20,61,19,64,1,63,6,62,3,15,10,14,24,41,44,32,26,31,26,33,38,49,23,48,58,20,57,3,63,1,17,8,10,62,18,19,33,26,32,26,38,40,22,57,20,61,20,58,63,3,62,26,40,25,55,22,53,6,18,62,24,45,48,61,62,19,52,23,49,53,23,52}),
            new Plan(new float[]{243.64f,-94.86f,299.44f,-93.06f,443.24f,-86.86f,443.54f,-99.56f,434.74f,-99.66f,435.04f,-106.06f,453.04f,-105.26f,455.24f,-157.86f,446.54f,-158.26f,446.44f,-166.66f,445.34f,-166.66f,445.94f,-192.96f,449.44f,-192.86f,449.04f,-180.16f,456.74f,-179.96f,460.34f,-256.06f,464.84f,-259.36f,470.94f,-415.66f,473.14f,-415.76f,473.94f,-432.56f,473.94f,-434.36f,471.74f,-434.26f,471.94f,-440.36f,468.34f,-445.56f,461.24f,-449.56f,456.54f,-449.86f,450.54f,-448.46f,443.54f,-444.96f,440.64f,-448.36f,438.14f,-449.46f,435.64f,-449.56f,433.14f,-448.46f,431.34f,-446.46f,430.24f,-443.66f,430.34f,-438.96f,428.14f,-436.26f,415.74f,-180.66f,418.24f,-181.46f,417.94f,-171.06f,328.14f,-174.76f,328.04f,-184.56f,317.24f,-185.36f,316.24f,-200.06f,299.84f,-199.46f,299.34f,-203.36f,298.04f,-207.06f,296.14f,-210.46f,293.64f,-213.46f,290.64f,-216.06f,287.14f,-217.96f,283.44f,-219.16f,279.54f,-219.66f,275.64f,-219.46f,271.84f,-218.56f,268.24f,-216.86f,265.04f,-214.56f,262.24f,-211.76f,260.14f,-208.46f,258.64f,-204.86f,257.74f,-201.06f,257.74f,-197.06f,259.44f,-190.06f,261.14f,-186.96f,266.14f,-181.66f,272.54f,-178.46f,272.04f,-166.06f,237.14f,-167.46f,236.14f,-144.46f,217.14f,-145.76f,216.34f,-124.16f,215.14f,-124.16f,213.34f,-96.66f},new int[]{144},new int[]{4,2,3,8,6,7,8,9,10,12,13,14,35,16,17,17,18,19,19,20,21,21,22,23,21,24,25,21,26,27,32,29,31,29,30,31,28,32,33,15,36,37,39,40,41,41,42,43,43,44,45,64,46,47,47,48,49,47,50,51,54,52,53,51,54,55,55,56,57,60,58,59,62,60,61,64,62,63,65,66,67,67,68,69,69,70,71,67,0,1,2,4,1,6,8,5,12,14,15,17,19,21,24,21,23,29,32,28,27,33,34,15,37,11,45,64,43,55,64,47,50,47,49,54,51,52,58,55,57,62,64,60,0,67,69,0,69,71,1,4,5,38,8,10,11,12,15,27,17,21,26,21,25,33,27,28,10,37,38,55,47,51,60,55,58,55,60,64,67,1,65,38,5,8,27,35,17,35,27,34,46,64,45,39,5,38,16,35,15,43,64,41,5,39,1,36,15,35,65,41,64,11,37,10,41,65,39,1,39,65})
        };
        static readonly Plan[] Aux={
            new Plan(new float[]{60.21f,203.01f,84.97f,204.07f,84.90f,205.72f,94.44f,206.12f,94.48f,205.14f,119.48f,206.21f,119.63f,202.73f,140.04f,203.60f,139.88f,207.20f,198.92f,209.71f,199.10f,205.43f,207.98f,205.81f,207.80f,210.06f,266.34f,212.55f,266.58f,206.92f,287.20f,207.80f,291.88f,98.26f,272.53f,97.44f,272.79f,91.26f,213.36f,88.72f,213.06f,95.79f,204.36f,95.43f,204.66f,88.31f,145.43f,85.79f,145.18f,91.59f,124.66f,90.71f,124.91f,84.84f,65.35f,82.31f},new int[]{56},new int[]{4,2,3,4,5,6,7,8,9,11,12,13,17,15,16,17,18,19,24,22,23,25,26,27,27,0,1,2,4,1,7,9,10,11,13,14,15,17,14,17,19,20,22,24,21,25,27,1,25,4,6,21,7,10,20,11,14,14,17,20,7,25,6,4,25,1,21,11,20,11,21,10,25,7,24,7,21,24}),
            new Plan(new float[]{67.40f,54.92f,126.41f,57.51f,126.67f,51.77f,146.91f,52.66f,146.64f,58.66f,205.95f,61.27f,211.29f,-60.22f,152.26f,-62.83f,152.02f,-57.29f,131.46f,-58.19f,131.72f,-63.98f,72.75f,-66.57f},new int[]{24},new int[]{0,1,2,3,4,5,8,6,7,9,10,11,9,0,2,3,6,8,0,9,11,6,3,5,3,9,2,9,3,8}),
            new Plan(new float[]{298.77f,65.22f,298.97f,60.62f,308.69f,61.02f,308.86f,57.12f,314.71f,57.37f,319.14f,-49.48f,317.64f,-49.55f,317.80f,-53.51f,219.39f,-57.57f,219.29f,-54.63f,211.03f,-54.35f,210.62f,-45.06f,218.87f,-44.92f,215.05f,47.69f,206.56f,47.41f,206.15f,56.73f,214.66f,57.11f,214.47f,61.74f},new int[]{36},new int[]{1,2,3,6,4,5,9,7,8,12,10,11,16,14,15,16,17,0,4,6,3,7,9,6,10,12,9,14,16,13,16,0,1,3,6,1,6,9,12,13,16,1,1,6,12,12,13,1}),
            new Plan(new float[]{13.89f,142.94f,13.32f,157.60f,42.42f,158.73f,42.97f,144.55f,52.19f,144.92f,52.67f,132.59f,54.39f,132.66f,59.45f,3.29f,58.56f,3.26f,59.06f,-9.61f,49.77f,-9.96f,50.32f,-24.02f,21.19f,-25.15f,20.61f,-10.31f,9.52f,-10.74f,3.53f,142.54f},new int[]{32},new int[]{3,1,2,3,4,5,8,6,7,8,9,10,10,11,12,0,14,15,1,3,0,6,8,5,13,10,12,14,0,13,5,0,3,10,13,8,13,5,8,5,13,0}),
            new Plan(new float[]{37.52f,89.78f,38.64f,91.41f,40.31f,93.11f,41.75f,94.12f,43.52f,94.93f,45.99f,95.49f,48.44f,95.48f,51.03f,94.84f,53.08f,93.77f,54.64f,92.51f,56.12f,90.74f,57.45f,87.77f,57.84f,85.50f,59.59f,50.53f,59.03f,47.32f,57.46f,44.38f,55.47f,42.45f,52.84f,41,50.19f,40.34f,46.65f,40.51f,43.73f,41.60f,40.90f,43.81f,39.76f,45.30f,38.68f,47.47f,38.06f,50.67f,36.47f,86.37f},new int[]{52},new int[]{5,2,4,2,3,4,8,5,6,6,7,8,11,9,10,5,11,12,16,13,14,14,15,16,13,18,19,13,19,20,13,21,22,22,23,24,1,25,0,2,25,1,11,5,8,11,8,9,17,13,16,18,13,17,13,22,24,2,12,25,2,5,12,21,13,20,25,12,24,13,24,12}),
            new Plan(new float[]{144.06f,61.55f,59.18f,57.70f,58.24f,78.50f,143.12f,82.35f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{278.03f,246,280.42f,246.04f,280.90f,237.11f,46.23f,226.33f,-29.09f,177.90f,-52.85f,129.96f,-46.54f,-5.25f,-19.26f,-49.07f,65.62f,-93.18f,213,-85.40f,213,-82.92f,433.43f,-73.06f,434.08f,-87.31f,299.48f,-93.09f,243.65f,-94.89f,213.34f,-96.64f,213.08f,-92.35f,205.95f,-92.58f,155.13f,-95.14f,98.77f,-97.55f,98.99f,-101.23f,63.66f,-102.88f,49.83f,-94.98f,19.58f,-79.43f,-24.20f,-56.48f,-33.52f,-42.70f,-52.44f,-11.09f,-54.06f,-8.35f,-55.37f,-3.90f,-57.98f,66.24f,-58.76f,80.77f,-60.47f,133,-35.68f,184.11f,-26.84f,189.79f,28.53f,227.63f,42,236.16f,74.92f,237.48f,175.95f,242.35f,175.47f,247.81f,261.13f,251.29f,268.14f,251.40f,267.80f,255.40f,277.92f,255.90f},new int[]{86},new int[]{0,1,2,13,10,11,11,12,13,14,15,16,20,8,19,8,20,21,7,23,24,27,6,26,6,27,28,5,30,31,4,32,33,3,34,35,37,38,39,40,41,42,37,3,36,14,10,13,9,14,16,8,21,22,26,6,25,2,40,0,40,42,0,10,14,9,19,8,18,40,2,39,17,9,16,9,18,8,39,2,37,18,9,17,3,37,2,23,8,22,35,36,3,8,23,7,4,34,3,25,7,24,34,4,33,7,25,6,32,4,31,29,6,28,31,4,5,6,29,5,30,5,29}),
            new Plan(new float[]{-235.95f,118.88f,-188.33f,212.44f,-181.68f,209.15f,-228.30f,116.50f,-226.34f,79.66f,-235.08f,80.53f},new int[]{12},new int[]{3,1,2,3,4,5,1,3,0,3,5,0}),
            new Plan(new float[]{-152.94f,214.62f,-155.82f,216.13f,-156.78f,239.39f,-176.69f,238.57f,-176.84f,242.28f,-177.96f,242.24f,-179.43f,277.82f,-96.65f,281.25f,-95.80f,260.55f,-77.28f,261.32f,-76.60f,244.78f,-93.85f,233.84f,-95.23f,236.02f,-103.49f,230.79f,-102.11f,228.62f,-121.41f,216.37f,-129.76f,220.76f,-132.53f,215.46f},new int[]{36},new int[]{0,1,2,2,3,4,4,5,6,2,7,8,8,9,10,10,11,12,13,14,15,16,17,0,2,4,6,12,8,10,13,15,16,16,0,2,7,2,6,8,13,16,8,16,2,13,8,12}),
            new Plan(new float[]{-218.57f,300.30f,-202.18f,301.10f,-202.38f,304.66f,-140.15f,307.35f,-140.02f,303.93f,-123.50f,304.73f,-115.98f,303.18f,-115.72f,296.68f,-122.43f,292.44f,-139.69f,291.44f,-139.62f,288.48f,-142.30f,288.37f,-142.84f,287.68f,-142.84f,286,-188.76f,283.94f,-188.76f,284.91f,-198.03f,284.41f,-198.09f,285.75f,-201.45f,285.59f,-201.65f,288.95f,-216.96f,288.42f,-225.62f,289.50f,-225.82f,298.29f},new int[]{46},new int[]{15,2,3,7,5,6,5,7,8,9,10,11,15,13,14,15,16,17,17,18,19,0,20,21,21,22,0,15,3,4,9,5,8,13,15,12,1,17,19,1,20,0,11,4,9,5,9,4,4,12,15,20,1,19,2,15,1,12,4,11,17,1,15}),
            new Plan(new float[]{176.64f,321.72f,176.77f,318.30f,192.89f,318.96f,199.87f,317.88f,200.27f,310.30f,194.91f,307.62f,177.24f,305.94f,177.31f,303.32f,173.96f,303.18f,174.02f,300.57f,119.11f,298.08f,118.98f,301.04f,115.75f,300.90f,115.62f,303.58f,99.78f,303.12f,92.60f,303.73f,92.13f,313.13f,98.43f,314.67f,114.95f,315.47f,114.81f,318.83f},new int[]{40},new int[]{4,2,3,2,4,5,6,7,8,11,9,10,11,12,13,17,14,15,15,16,17,1,19,0,6,2,5,9,11,8,18,14,17,19,1,18,2,6,1,18,11,13,14,18,13,8,1,6,1,11,18,11,1,8}),
            new Plan(new float[]{397.93f,376.61f,396.17f,378.31f,390.46f,372.60f,384.21f,367.83f,377.71f,373.87f,381.20f,379.59f,387.17f,386.42f,384.41f,388.98f,426.11f,434.69f,428.32f,432.75f,434.85f,439.01f,440.14f,442.82f,446.33f,437.21f,443.56f,432.01f,437.53f,423.95f,439.34f,422.27f},new int[]{32},new int[]{5,2,3,3,4,5,9,7,8,13,10,11,11,12,13,1,15,0,6,2,5,7,9,6,14,10,13,15,1,14,2,6,1,10,14,9,6,14,1,14,6,9}),
            new Plan(new float[]{-534.03f,373.47f,-533.96f,369.85f,-518.18f,370.39f,-510.80f,369.45f,-510.46f,363.81f,-516.64f,358.64f,-533.63f,357.69f,-533.49f,354.75f,-595.65f,351.92f,-595.72f,355.01f,-611.50f,354.61f,-618.61f,355.61f,-619.14f,364.34f,-612.04f,366.15f,-596.39f,366.90f,-596.53f,370.52f},new int[]{32},new int[]{4,2,3,2,4,5,9,7,8,12,10,11,10,12,13,1,15,0,6,2,5,7,9,6,14,10,13,15,1,14,2,6,1,10,14,9,6,14,1,14,6,9}),
            new Plan(new float[]{495.75f,459,498.51f,456.61f,500.94f,453.89f,487.70f,442.10f,485.95f,443.77f,483.91f,445.06f,481.66f,445.93f,479.28f,446.33f,476.87f,446.26f,474.51f,445.73f,472.31f,444.75f,470.33f,443.35f,468.68f,441.59f,454.11f,451.83f,456.30f,454.75f,458.83f,457.38f,462.39f,460.01f,464.82f,461.49f,468.12f,463.02f,471.58f,464.11f,475.18f,464.75f,478.82f,464.93f,482.47f,464.64f,486.03f,463.89f,489.49f,462.69f,492.02f,461.47f},new int[]{52},new int[]{3,1,2,1,3,4,14,12,13,18,9,17,20,8,19,21,8,20,22,7,21,6,22,23,5,24,25,1,4,0,0,4,5,12,14,11,10,17,9,8,21,7,6,24,5,0,5,25,15,11,14,9,19,8,24,6,23,16,11,15,7,22,6,11,16,10,19,9,18,17,10,16}),
            new Plan(new float[]{500.76f,446.98f,502.92f,442.39f,504.13f,437.47f,504.37f,432.42f,503.62f,427.41f,501.90f,422.64f,499.29f,418.30f,495.87f,414.56f,491.80f,411.55f,487.21f,409.40f,482.30f,408.17f,477.24f,407.94f,472.23f,408.70f,467.46f,410.42f,463.12f,413.03f,459.38f,416.45f,456.38f,420.52f,454.21f,425.11f,453,430.02f,452.76f,435.08f,453.52f,440.09f,455.25f,444.86f,457.86f,449.19f,468.68f,441.59f,467.35f,439.45f,466.49f,437.09f,466.12f,434.59f,466.27f,432.08f,466.93f,429.66f,468.06f,427.41f,469.63f,425.44f,471.57f,423.84f,473.81f,422.66f,476.22f,421.96f,478.73f,421.77f,481.23f,422.11f,483.61f,422.93f,485.77f,424.22f,487.61f,425.93f,489.08f,427.98f,490.10f,430.28f,490.63f,432.74f,490.64f,435.26f,490.14f,437.73f,489.14f,440.04f,487.70f,442.10f,497.75f,451.05f},new int[]{94},new int[]{43,1,2,40,4,5,39,5,6,36,9,35,34,11,33,33,11,12,31,13,14,27,19,26,19,27,18,26,19,20,18,27,17,22,23,24,0,45,46,43,2,42,41,4,40,9,36,8,32,12,13,24,21,22,25,20,21,21,24,25,45,0,44,42,3,41,11,34,10,28,17,27,20,25,26,1,44,0,17,28,16,44,1,43,29,16,28,3,42,2,16,29,15,4,41,3,30,15,29,5,39,40,15,30,14,38,39,6,14,30,31,7,38,6,13,31,32,38,7,37,12,32,33,8,37,7,35,10,34,37,8,36,10,35,9}),
            new Plan(new float[]{466.93f,429.66f,466.27f,432.08f,466.12f,434.59f,466.49f,437.09f,467.35f,439.45f,468.68f,441.59f,470.33f,443.35f,472.31f,444.75f,474.51f,445.73f,476.87f,446.26f,479.28f,446.33f,481.66f,445.93f,483.91f,445.06f,485.95f,443.77f,487.70f,442.10f,489.14f,440.04f,490.14f,437.73f,490.64f,435.26f,490.63f,432.74f,490.10f,430.28f,489.08f,427.98f,487.61f,425.93f,485.77f,424.22f,483.61f,422.93f,481.23f,422.11f,478.73f,421.77f,476.22f,421.96f,473.81f,422.66f,471.57f,423.84f,469.63f,425.44f,468.06f,427.41f},new int[]{62},new int[]{0,1,2,5,3,4,7,5,6,9,7,8,12,9,10,10,11,12,12,13,14,17,15,16,19,17,18,17,19,20,23,21,22,21,23,24,24,25,26,0,28,30,28,29,30,3,0,2,9,3,5,24,3,9,9,12,14,17,20,15,15,20,21,27,24,26,28,0,27,9,5,7,24,9,14,24,15,21,27,0,24,3,24,0,15,24,14}),
            new Plan(new float[]{-60.64f,66.12f,-76.35f,65.38f,-79.50f,132.41f,-63.79f,133.14f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-85.83f,71.49f,-85.70f,69.19f,-78.97f,69.57f,-78.08f,54.15f,-84.81f,53.76f,-84.73f,52.33f,-121.36f,50.20f,-122.46f,69.37f},new int[]{16},new int[]{4,2,3,4,5,6,1,7,0,2,4,1,7,1,6,1,4,6})
        };
        static readonly Plan[] Shell={
            new Plan(new float[]{-785.70f,404.65f,-783.60f,358.15f,-771.40f,358.65f,-771.90f,370.05f,-765.90f,370.35f,-766.20f,375.45f,-770.10f,375.25f,-772.70f,432.35f,-699.40f,435.65f,-696.90f,381.75f,-690.60f,382.05f,-690.20f,373.65f,-639.20f,376.05f,-639.50f,383.05f,-602.20f,384.75f,-601.90f,377.85f,-585.20f,378.55f,-585.50f,384.85f,-551.30f,386.45f,-551,379.95f,-484.70f,383.05f,-485,390.05f,-450.10f,391.65f,-449.80f,384.55f,-393.40f,387.55f,-393.30f,394.05f,-359.20f,395.45f,-359.10f,392.35f,-352.70f,394.25f,-346.20f,395.25f,-339.60f,395.35f,-333,394.55f,-326.60f,392.95f,-317.20f,388.55f,-309.60f,382.95f,-305,378.15f,-301.10f,372.85f,-297.90f,367.05f,-295.60f,360.85f,-294.10f,354.45f,-293.50f,347.85f,-287.70f,341.65f,-272.70f,342.35f,-272.40f,331.95f,-274.20f,330.35f,-251.70f,309.85f,-236.10f,310.55f,-236.40f,317.05f,-203.10f,318.45f,-202.80f,310.95f,-141.90f,313.35f,-142.20f,321.25f,-107.70f,322.65f,-107.40f,316.75f,-63.90f,318.75f,-64.20f,325.05f,-56.10f,325.35f,-56,323.75f,-35.50f,324.55f,-35.60f,326.15f,-28.80f,326.45f,-28.50f,320.45f,1.70f,321.55f,0.90f,339.15f,44.50f,340.95f,45.30f,323.75f,71.70f,324.45f,71.60f,331.15f,105.50f,332.55f,105.80f,326.35f,184.90f,330.15f,184.60f,335.95f,219.40f,337.35f,219.60f,331.35f,253.40f,332.55f,253.20f,339.65f,259.50f,339.95f,259.90f,333.45f,291,334.35f,291.10f,340.85f,325,342.25f,325.30f,334.45f,328.30f,335.15f,333.90f,338.45f,340.90f,344.75f,427.40f,438.85f,426.70f,458.65f,462.40f,460.05f,468.10f,463.05f,471.60f,464.05f,478.80f,464.95f,486,463.85f,492,461.45f,506.80f,462.25f,507.50f,449.65f,561.80f,451.85f,561.20f,464.65f,652.70f,468.95f,654.70f,422.95f,645.90f,422.45f,645.80f,418.75f,627.50f,418.05f,628,410.05f,535.90f,406.05f,535.60f,413.75f,509.20f,412.15f,509.60f,404.95f,469.20f,402.85f,457.40f,389.45f,462.10f,384.75f,455,376.45f,395.80f,311.35f,387.80f,303.45f,383.10f,307.25f,370.70f,293.65f,380.30f,284.95f,378.10f,282.75f,378.20f,278.45f,365,278.05f,365.10f,267.15f,353.20f,266.65f,352.70f,285.75f,350.60f,286.45f,350.40f,292.05f,294.90f,290.25f,295.20f,277.25f,297.30f,277.45f,303.90f,271.55f,301.80f,268.95f,305.30f,265.35f,305.50f,256.65f,267.80f,255.35f,268.10f,251.35f,175.50f,247.75f,175.90f,242.35f,42,236.15f,28.50f,227.65f,-35.70f,184.05f,-60.50f,132.95f,-159.60f,193.25f,-165.10f,195.85f,-164.70f,196.55f,-183.10f,206.35f,-181.70f,209.15f,-332.10f,284.15f,-335.90f,283.75f,-346.30f,289.85f,-349.10f,290.75f,-350.70f,292.05f,-365.20f,319.05f,-367,320.45f,-371.80f,321.45f,-374.20f,323.45f,-375.90f,326.45f,-377,326.25f,-379.40f,327.45f,-380.10f,329.85f,-378.70f,332.15f,-387.20f,348.15f,-402.85f,347.35f,-403.10f,353.45f,-430.50f,352.15f,-430.20f,345.45f,-436.60f,345.15f,-436.60f,346.85f,-462.75f,345.70f,-463,350.05f,-544.90f,346.35f,-544.60f,340.05f,-579,338.45f,-579.20f,344.75f,-636.40f,342.15f,-636.20f,336.25f,-642.90f,335.95f,-643,337.15f,-663.40f,336.15f,-663.30f,335.05f,-670.80f,334.75f,-671.10f,340.75f,-671.90f,340.85f,-687.80f,339.95f,-687.50f,334.55f,-710.10f,333.55f,-710.30f,338.65f,-726.30f,337.95f,-726.20f,335.55f,-737.10f,335.05f,-736.90f,331.15f,-777.50f,329.35f,-775.90f,295.55f,-780.80f,295.35f,-780.70f,291.45f,-788.20f,291.15f,-793.45f,404.30f,-777.30f,346.95f,-783,346.65f,-782.40f,336.95f,-776.80f,337.25f},new int[]{388,396},new int[]{194,195,1,2,3,4,5,6,7,5,8,9,9,10,11,15,13,14,16,17,18,23,21,22,27,25,26,150,29,30,150,30,31,149,32,33,149,34,35,149,37,38,149,39,40,44,42,43,46,47,48,53,51,52,57,55,56,58,59,60,62,63,64,69,67,68,70,71,72,77,75,76,81,79,80,85,86,87,87,88,89,89,90,91,92,93,94,95,96,97,97,98,99,99,100,101,95,102,103,105,106,107,108,109,110,113,111,112,114,115,116,116,117,118,118,119,120,121,122,123,128,126,127,128,129,130,131,132,133,133,134,135,137,138,139,139,140,141,141,142,143,144,145,146,146,147,148,150,151,152,153,154,155,153,156,157,158,159,160,164,162,163,164,165,166,170,168,169,174,172,173,175,176,177,183,181,182,184,185,186,197,187,188,188,189,190,190,191,192,1,193,0,194,1,2,8,5,7,13,15,12,16,18,19,21,23,20,25,27,24,29,150,28,34,149,33,37,149,36,42,44,41,46,48,49,51,53,50,55,57,54,58,60,61,62,64,65,67,69,66,70,72,73,75,77,74,79,81,78,89,92,87,92,89,91,107,92,94,101,97,99,95,103,104,84,110,111,114,116,118,118,120,121,126,128,125,128,130,131,143,50,141,53,139,50,149,146,148,150,152,153,156,153,155,162,164,161,168,170,167,172,174,171,175,177,178,181,183,180,197,188,196,188,190,192,195,193,1,186,194,2,4,5,9,19,170,16,144,40,41,149,31,32,36,149,35,144,44,45,143,46,49,61,137,54,61,57,58,135,69,133,74,131,73,124,77,78,92,107,87,97,101,95,102,95,101,84,111,113,114,118,121,125,128,131,141,50,139,40,146,149,150,153,157,23,164,166,174,12,171,12,174,175,4,186,2,193,195,192,11,183,9,183,11,180,20,167,19,39,149,38,57,61,54,133,73,131,124,78,81,87,107,85,95,104,94,114,123,113,123,114,121,124,125,131,50,143,49,40,144,146,27,157,158,20,166,167,12,175,178,194,186,197,192,195,196,184,9,183,170,19,167,31,149,150,65,135,62,77,124,74,108,85,107,94,104,105,84,123,83,73,133,70,144,45,143,27,150,157,171,15,170,11,178,179,188,192,196,178,11,12,27,158,24,66,135,65,131,74,124,94,105,107,81,123,124,137,61,136,9,184,4,187,197,186,160,24,158,69,135,66,110,85,108,123,82,83,180,11,179,186,4,184,24,161,23,70,133,69,85,110,84,171,12,15,123,84,113,16,170,15,123,81,82,23,166,20,136,62,135,164,23,161,62,136,61,161,24,160,54,137,53,28,150,27,139,53,137,144,41,44,46,143,45}),
            new Plan(new float[]{-641.80f,161.17f,-639.10f,161.17f,-629.20f,152.57f,-627.90f,154.07f,-627.90f,156.87f,-624.30f,157.07f,-620.80f,153.87f,-617.10f,153.97f,-617.20f,151.97f,-608.80f,152.27f,-608.80f,154.57f,-605.10f,154.57f,-602.70f,157.97f,-598.70f,158.37f,-598.50f,155.27f,-597.20f,153.97f,-587.70f,164.37f,-586.40f,164.47f,-582.40f,160.67f,-585.50f,156.77f,-588,156.57f,-596.90f,146.57f,-595.10f,110.77f,-596.20f,109.57f,-586.60f,100.07f,-583.90f,103.17f,-579.20f,98.57f,-582.20f,95.17f,-574.60f,89.07f,-567.80f,96.17f,-569.60f,97.87f,-567.70f,99.77f,-561.60f,99.97f,-561.60f,96.47f,-538.30f,97.57f,-538.40f,101.07f,-532.60f,101.17f,-530.90f,99.87f,-530.80f,99.17f,-532.20f,97.67f,-526.50f,92.77f,-524.80f,94.67f,-523.10f,92.97f,-522.40f,76.57f,-524.20f,74.67f,-526.10f,76.47f,-531.20f,70.97f,-529.10f,69.17f,-531,67.07f,-566.10f,65.77f,-576,73.97f,-581.10f,68.57f,-577.70f,65.47f,-582.40f,60.27f,-584,61.67f,-592.60f,51.97f,-590.90f,16.07f,-592,14.57f,-582.30f,5.77f,-579.50f,7.87f,-575.20f,3.97f,-578,0.27f,-580.70f,0.17f,-590.40f,9.17f,-591.90f,7.57f,-591.80f,4.67f,-595.60f,4.57f,-597,6.27f,-614.20f,6.57f,-617.10f,3.57f,-620.90f,3.57f,-621.10f,6.57f,-622.60f,7.87f,-632.50f,-3.33f,-637.70f,0.97f,-634.70f,4.67f,-631.90f,5.07f,-630.40f,3.47f,-621.60f,13.37f,-622.70f,14.67f,-624.50f,50.57f,-635,59.97f,-636.10f,58.87f,-640.40f,62.77f,-637.30f,66.37f,-634.60f,66.57f,-624.80f,57.47f,-626.80f,102.17f,-635.90f,92.17f,-637.50f,91.47f,-642,95.67f,-638.80f,99.47f,-636.10f,99.47f,-634.60f,98.17f,-627,106.87f,-628.80f,145.17f,-638.80f,154.57f,-640.60f,153.57f,-644.60f,157.67f},new int[]{198},new int[]{96,1,2,3,4,5,6,7,8,9,10,11,14,12,13,19,16,17,17,18,19,94,22,23,24,25,26,29,30,31,31,32,33,34,35,36,39,37,38,40,41,42,45,43,44,46,47,48,28,49,50,54,52,53,78,57,68,58,59,60,58,61,62,64,65,66,71,69,70,73,74,75,75,76,77,55,79,80,81,82,83,81,84,85,90,88,89,88,90,91,91,92,93,96,97,98,96,0,1,6,3,5,12,14,11,16,19,20,24,26,27,29,31,33,37,39,36,43,40,42,49,46,48,52,54,51,61,58,60,67,64,66,69,71,68,73,75,77,84,81,83,88,91,93,0,96,98,3,6,2,15,11,14,16,20,15,51,24,27,28,29,33,36,39,34,43,45,40,49,28,33,86,54,55,63,58,62,57,64,67,78,71,72,72,73,77,86,81,85,88,93,87,95,96,2,95,6,8,21,11,15,15,20,21,46,34,45,40,34,39,58,63,57,57,67,68,72,77,78,81,86,80,87,93,94,6,95,2,11,21,9,40,45,34,64,57,63,71,78,68,55,80,86,22,94,95,9,95,8,95,9,21,34,46,33,79,57,78,56,79,55,94,23,87,95,21,22,49,33,46,57,79,56,24,87,23,27,28,50,54,86,51,87,24,86,27,50,51,24,51,86}),
            new Plan(new float[]{-370.98f,79.68f,-349.78f,94.18f,-286.78f,85.48f,-279.18f,74.98f,-249.58f,70.48f,-237.78f,80.78f,-222.48f,79.28f,-222.58f,76.48f,-205.88f,73.68f,-200.58f,66.88f,-192.18f,66.98f,-183.68f,76.08f,-183.78f,82.28f,-178.18f,82.28f,-169.58f,91.78f,-169.58f,95.18f,-171.58f,95.98f,-172.18f,96.98f,-173.18f,122.78f,-172.48f,123.88f,-170.88f,124.48f,-171.08f,128.48f,-165.78f,129.08f,-157.18f,138.78f,-159.58f,190.88f,-161.08f,190.38f,-165.28f,192.48f,-163.88f,195.18f,-159.68f,193.28f,-60.48f,132.98f,-55.38f,-3.92f,-115.28f,-31.62f,-124.08f,-17.42f,-124.58f,-10.52f,-130.28f,-10.92f,-129.48f,-24.72f,-134.18f,-24.82f,-134.18f,-24.22f,-139.78f,-19.02f,-141.38f,-20.62f,-141.18f,-26.92f,-147.88f,-27.02f,-147.98f,-21.32f,-157.58f,-12.62f,-164.38f,-12.62f,-164.38f,-6.42f,-166.88f,-6.32f,-167.58f,-5.52f,-168.78f,17.08f,-168.08f,18.08f,-165.88f,18.18f,-166.08f,24.48f,-175.18f,32.78f,-181.68f,32.68f,-181.78f,39.38f,-190.88f,46.98f,-194.98f,46.98f,-198.18f,42.28f,-209.18f,42.08f,-217.78f,34.88f,-243.68f,37.78f,-250.68f,46.18f,-265.58f,47.78f,-266.38f,42.68f,-274.98f,36.88f,-287.88f,39.18f,-292.28f,36.18f,-359.98f,44.98f,-374.18f,63.48f},new int[]{138},new int[]{65,2,3,7,5,6,7,8,9,11,12,13,15,16,17,20,18,19,20,21,22,27,25,26,25,27,28,14,30,33,33,31,32,37,35,36,42,40,41,43,44,45,45,46,47,50,48,49,52,53,54,56,57,58,7,59,60,62,63,64,1,67,0,67,68,0,2,65,66,5,7,4,51,14,33,20,17,18,25,28,24,31,33,30,35,37,34,40,42,39,47,50,45,50,47,48,13,54,11,7,60,61,62,64,65,67,1,66,62,3,4,58,9,56,17,20,15,29,24,28,30,14,29,34,37,38,39,42,38,45,50,43,59,7,58,2,66,1,15,20,22,29,23,24,43,38,42,34,43,50,4,61,62,65,3,62,23,15,22,15,23,29,43,34,38,9,58,7,61,4,7,29,14,15,51,34,50,10,56,9,52,14,51,34,51,33,56,10,55,14,52,13,54,13,52,55,10,54,11,54,10}),
            new Plan(new float[]{-412.59f,-243.44f,-398.49f,-250.74f,-386.59f,-243.24f,-380.49f,-246.34f,-361.59f,-234.14f,-362.69f,-211.34f,-358.69f,-208.74f,-354.79f,-210.84f,-351.69f,-210.94f,-351.09f,-223.54f,-347.79f,-225.24f,-334.59f,-216.84f,-335.79f,-192.44f,-319.69f,-182.04f,-312.69f,-185.64f,-290.79f,-171.44f,-297.69f,-160.64f,-273.89f,-146.04f,-267.19f,-156.14f,-244.79f,-141.84f,-251.59f,-131.24f,-227.89f,-116.14f,-220.79f,-126.54f,-200.69f,-113.64f,-208.39f,-101.04f,-187.69f,-88.24f,-179.79f,-99.14f,-164.79f,-90.14f,-171.59f,-79.94f,-171.39f,-77.24f,-156.79f,-66.74f,-145.79f,-59.84f,-145.69f,-53.14f,-139.09f,-52.84f,-136.39f,-51.04f,-134.89f,-50.84f,-134.09f,-51.74f,-134.19f,-52.54f,-135.09f,-53.34f,-134.19f,-54.44f,-132.99f,-53.64f,-128.09f,-53.64f,-128.09f,-55.74f,-126.39f,-58.04f,-123.29f,-56.34f,-119.89f,-52.94f,-122.39f,-49.34f,-123.09f,-37.64f,-126.19f,-39.34f,-127.99f,-36.84f,-123.59f,-34.14f,-122.19f,-36.64f,-115.29f,-31.64f,-55.39f,-3.94f,-54.09f,-8.34f,-52.39f,-11.14f,-33.49f,-42.74f,-24.19f,-56.44f,-76.79f,-111.04f,-91.49f,-104.04f,-124.09f,-97.14f,-127.59f,-99.14f,-130.49f,-95.14f,-147.79f,-106.24f,-152.19f,-106.84f,-153.89f,-106.34f,-155.49f,-105.34f,-156.59f,-103.74f,-160.79f,-106.54f,-157.69f,-110.34f,-163.79f,-115.54f,-173.99f,-122.04f,-175.59f,-119.04f,-180.29f,-122.24f,-181.79f,-120.14f,-202.19f,-133.24f,-199.39f,-136.84f,-203.89f,-141.34f,-214.79f,-148.24f,-218.49f,-152.74f,-229.09f,-159.64f,-231.69f,-155.34f,-237.19f,-159.04f,-238.49f,-156.44f,-242.89f,-159.54f,-240.19f,-162.94f,-248.69f,-170.74f,-252.19f,-172.64f,-248.09f,-179.44f,-261.59f,-188.34f,-264.19f,-184.34f,-274.59f,-190.94f,-279.39f,-183.14f,-294.59f,-192.24f,-293.79f,-214.74f,-297.79f,-217.14f,-296.99f,-233.24f,-305.79f,-238.54f,-305.79f,-242.34f,-294.39f,-248.54f,-295.69f,-251.34f,-295.59f,-255.94f,-299.59f,-258.14f,-319.89f,-247.34f,-344.19f,-263.34f,-344.19f,-270.34f,-355.89f,-278.24f,-355.39f,-293.94f,-359.19f,-295.94f,-363.29f,-294.14f,-364.59f,-295.84f,-367.09f,-294.94f,-369.99f,-296.54f,-373.99f,-294.34f,-375.09f,-278.54f,-397.49f,-266.94f,-410.89f,-275.34f,-414.99f,-273.34f,-416.39f,-245.74f},new int[]{238},new int[]{1,2,3,7,5,6,7,8,9,14,12,13,15,16,17,19,20,21,23,24,25,27,28,29,62,30,31,31,32,33,38,34,35,35,36,37,42,40,41,51,46,47,47,48,49,47,50,51,54,52,53,59,56,58,56,57,58,60,61,62,65,67,64,67,65,66,68,69,70,70,71,72,72,73,74,75,76,77,81,79,80,81,82,83,84,85,86,90,88,89,90,91,92,93,94,95,95,96,97,98,99,100,100,101,102,104,105,106,109,107,108,109,110,111,111,112,113,115,116,117,1,118,0,9,5,7,12,14,11,15,17,18,19,21,22,23,25,26,30,27,29,34,38,33,35,37,38,40,42,39,50,47,49,55,52,54,56,52,55,43,60,62,64,67,63,26,70,72,22,77,78,79,81,78,18,86,87,88,90,87,11,97,103,98,100,102,107,109,106,114,111,113,1,117,118,5,9,4,93,14,15,84,19,83,68,27,67,39,33,38,39,42,43,52,46,51,56,45,52,27,63,67,26,72,74,22,78,81,18,90,92,98,102,103,114,109,111,117,1,115,4,9,10,92,15,18,33,39,31,46,52,45,70,26,68,19,81,83,90,18,87,97,98,103,109,114,106,3,115,1,103,10,11,81,19,22,43,31,39,56,59,45,23,74,75,86,18,84,10,104,4,3,106,114,115,3,114,104,10,103,75,22,23,62,31,43,45,59,44,77,22,75,15,92,93,4,104,3,106,3,104,27,68,26,60,44,59,14,95,11,97,11,95,44,60,43,95,14,93,30,62,27,19,84,18,63,27,62,74,23,26}),
            new Plan(new float[]{-113.92f,-325.71f,-116.62f,-323.91f,-113.32f,-317.01f,-110.32f,-318.71f,-97.52f,-293.91f,-100.22f,-292.51f,-96.62f,-285.61f,-94.02f,-287.01f,-85.62f,-270.61f,-75.82f,-275.71f,-62.02f,-249.11f,-69.42f,-245.31f,-66.22f,-239.11f,-64.92f,-239.71f,-59.82f,-229.71f,-60.52f,-229.41f,-56.42f,-221.41f,-54.02f,-222.71f,-40.92f,-197.51f,-42.72f,-196.61f,-37.02f,-185.61f,-30.82f,-188.91f,-17.02f,-162.31f,-24.82f,-158.21f,-21.22f,-151.11f,-24.82f,-149.21f,-28.92f,-136.41f,-76.82f,-111.01f,-24.22f,-56.51f,49.88f,-95.01f,63.68f,-102.91f,53.58f,-147.21f,35.98f,-138.61f,24.58f,-160.01f,8.28f,-165.21f,2.88f,-162.41f,-1.02f,-169.91f,-5.02f,-167.81f,-7.92f,-173.31f,-2.12f,-176.31f,-7.92f,-187.41f,-13.22f,-184.71f,-27.42f,-211.91f,-32.22f,-209.41f,-37.72f,-219.81f,-33.12f,-222.21f,-36.12f,-228.11f,-34.62f,-228.81f,-45.82f,-250.31f,-43.92f,-251.31f,-46.92f,-256.91f,-48.22f,-256.21f,-54.02f,-267.21f,-55.52f,-266.41f,-74.82f,-303.91f,-66.92f,-308.01f,-70.32f,-314.51f,-74.92f,-317.31f,-81.12f,-329.91f,-88.52f,-343.51f,-85.92f,-344.91f,-89.62f,-352.11f,-92.12f,-350.81f,-99.62f,-365.41f,-97.32f,-367.11f,-100.92f,-373.41f,-103.42f,-372.21f,-124.42f,-412.71f,-131.02f,-409.31f,-129.62f,-406.81f,-143.12f,-399.81f,-144.42f,-402.31f,-151.72f,-398.61f},new int[]{146},new int[]{3,1,2,7,5,6,7,8,9,13,11,12,14,15,16,18,19,20,22,23,24,24,25,26,26,27,28,32,29,30,30,31,32,35,33,34,35,36,37,41,39,40,21,42,43,44,45,46,46,47,48,51,49,50,51,52,53,54,55,56,0,58,59,62,60,61,66,64,65,69,67,68,70,71,72,1,3,0,5,7,4,11,13,10,14,16,17,18,20,21,29,26,28,26,29,32,33,35,32,39,41,38,14,46,48,49,51,48,54,56,57,60,62,59,64,66,63,67,69,66,66,72,0,7,54,4,54,7,9,48,13,14,43,18,21,26,32,24,24,32,35,42,21,41,10,53,9,3,57,58,0,62,63,70,66,69,72,66,70,57,4,54,46,14,17,24,35,22,41,22,38,53,10,51,0,59,62,66,0,63,44,18,43,22,35,37,9,53,54,58,0,3,41,21,22,38,22,37,4,57,3,18,44,17,51,10,48,46,17,44,13,48,10}),
            new Plan(new float[]{35.97f,-138.60f,53.57f,-147.20f,63.67f,-102.90f,98.97f,-101.20f,98.77f,-97.50f,213.07f,-92.30f,215.07f,-124.20f,216.27f,-124.10f,217.17f,-145.70f,236.07f,-144.50f,237.17f,-167.50f,271.97f,-166.10f,272.57f,-178.40f,266.17f,-181.70f,261.17f,-186.90f,259.47f,-190.10f,257.67f,-197.10f,155.27f,-191.50f,150.07f,-181.90f,139.47f,-182.30f,141.17f,-217.80f,144.27f,-217.70f,144.67f,-228.10f,147.27f,-228,155.67f,-413.30f,150.27f,-413.50f,150.77f,-424.70f,153.87f,-424.50f,157.37f,-501.90f,118.67f,-503.60f,116.97f,-466.20f,123.37f,-459.20f,123.17f,-455.20f,118.07f,-450.50f,113.37f,-450.70f,113.07f,-446,109.97f,-446.10f,108.87f,-420.60f,121.07f,-420,120.87f,-414.70f,128.17f,-414.40f,127.07f,-389.80f,121.37f,-390.10f,119.67f,-352.10f,121.57f,-352,121.07f,-341.30f,119.17f,-341.40f,117.37f,-303.10f,122.97f,-302.90f,122.47f,-292.20f,116.77f,-292.50f,115.57f,-266.30f,117.57f,-266.20f,117.17f,-255.80f,115.07f,-255.90f,113.97f,-234.30f,113.87f,-229.70f,116.37f,-229.60f,115.87f,-219,113.27f,-219.10f,112.07f,-192.80f,117.97f,-192.50f,116.27f,-157.20f,110.27f,-157.50f,110.87f,-169.30f,25.67f,-173.80f,24.57f,-160},new int[]{134},new int[]{1,2,3,3,4,5,6,7,8,8,9,10,13,11,12,10,16,17,20,21,22,41,24,25,31,27,28,28,29,30,33,34,35,35,36,37,38,39,40,44,42,43,45,46,47,52,50,51,53,54,55,55,56,57,58,59,60,1,64,65,1,66,0,6,3,5,11,13,10,16,10,15,24,48,23,28,30,31,38,35,37,42,44,41,45,47,48,50,52,49,22,55,57,58,60,61,66,1,65,18,6,8,10,13,14,8,17,18,41,25,40,27,31,26,35,38,33,24,44,45,23,53,22,20,61,19,64,1,63,6,62,3,15,10,14,24,41,44,32,26,31,26,33,38,49,23,48,58,20,57,3,63,1,17,8,10,62,18,19,33,26,32,26,38,40,22,57,20,61,20,58,63,3,62,26,40,25,55,22,53,6,18,62,24,45,48,61,62,19,52,23,49,53,23,52}),
            new Plan(new float[]{243.64f,-94.86f,299.44f,-93.06f,443.24f,-86.86f,443.54f,-99.56f,434.74f,-99.66f,435.04f,-106.06f,453.04f,-105.26f,455.24f,-157.86f,446.54f,-158.26f,446.44f,-166.66f,445.34f,-166.66f,445.94f,-192.96f,449.44f,-192.86f,449.04f,-180.16f,456.74f,-179.96f,460.34f,-256.06f,464.84f,-259.36f,470.94f,-415.66f,473.14f,-415.76f,473.94f,-432.56f,473.94f,-434.36f,471.74f,-434.26f,471.94f,-440.36f,468.34f,-445.56f,461.24f,-449.56f,456.54f,-449.86f,450.54f,-448.46f,443.54f,-444.96f,440.64f,-448.36f,438.14f,-449.46f,435.64f,-449.56f,433.14f,-448.46f,431.34f,-446.46f,430.24f,-443.66f,430.34f,-438.96f,428.14f,-436.26f,415.74f,-180.66f,418.24f,-181.46f,417.94f,-171.06f,328.14f,-174.76f,328.04f,-184.56f,317.24f,-185.36f,316.24f,-200.06f,299.84f,-199.46f,299.34f,-203.36f,298.04f,-207.06f,296.14f,-210.46f,293.64f,-213.46f,290.64f,-216.06f,287.14f,-217.96f,283.44f,-219.16f,279.54f,-219.66f,275.64f,-219.46f,271.84f,-218.56f,268.24f,-216.86f,265.04f,-214.56f,262.24f,-211.76f,260.14f,-208.46f,258.64f,-204.86f,257.74f,-201.06f,257.74f,-197.06f,259.44f,-190.06f,261.14f,-186.96f,266.14f,-181.66f,272.54f,-178.46f,272.04f,-166.06f,237.14f,-167.46f,236.14f,-144.46f,217.14f,-145.76f,216.34f,-124.16f,215.14f,-124.16f,213.34f,-96.66f},new int[]{144},new int[]{4,2,3,8,6,7,8,9,10,12,13,14,35,16,17,17,18,19,19,20,21,21,22,23,21,24,25,21,26,27,32,29,31,29,30,31,28,32,33,15,36,37,39,40,41,41,42,43,43,44,45,64,46,47,47,48,49,47,50,51,54,52,53,51,54,55,55,56,57,60,58,59,62,60,61,64,62,63,65,66,67,67,68,69,69,70,71,67,0,1,2,4,1,6,8,5,12,14,15,17,19,21,24,21,23,29,32,28,27,33,34,15,37,11,45,64,43,55,64,47,50,47,49,54,51,52,58,55,57,62,64,60,0,67,69,0,69,71,1,4,5,38,8,10,11,12,15,27,17,21,26,21,25,33,27,28,10,37,38,55,47,51,60,55,58,55,60,64,67,1,65,38,5,8,27,35,17,35,27,34,46,64,45,39,5,38,16,35,15,43,64,41,5,39,1,36,15,35,65,41,64,11,37,10,41,65,39,1,39,65})
        };
        static readonly Plan[] Ground={
            new Plan(new float[]{-840,285.30f,-840.70f,297.30f,-828.30f,297.75f,-828,285.75f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-771.90f,370.10f,-765.90f,370.35f,-766.20f,375.50f,-770.10f,375.30f,-772.70f,432.35f,-699.40f,435.70f,-696.90f,381.75f,-690.60f,382.10f,-690.20f,373.70f,-639.20f,376.10f,-639.50f,383.10f,-602.20f,384.75f,-601.90f,377.90f,-585.20f,378.55f,-585.50f,384.90f,-551.30f,386.50f,-551,379.95f,-484.70f,383.10f,-485,390.10f,-450.10f,391.70f,-449.80f,384.55f,-393.40f,387.55f,-393.30f,394.10f,-359.20f,395.50f,-359.10f,392.35f,-352.70f,394.30f,-346.20f,395.30f,-339.60f,395.35f,-333,394.55f,-326.60f,392.95f,-317.20f,388.55f,-309.60f,382.95f,-305,378.15f,-301.10f,372.90f,-297.90f,367.10f,-295.60f,360.90f,-294.10f,354.50f,-293.50f,347.90f,-287.70f,341.70f,-272.70f,342.35f,-272.40f,331.95f,-274.20f,330.35f,-251.70f,309.90f,-236.10f,310.55f,-236.40f,317.10f,-203.10f,318.50f,-202.80f,310.95f,-141.90f,313.35f,-142.20f,321.30f,-107.70f,322.70f,-107.40f,316.75f,-63.90f,318.75f,-64.20f,325.10f,-56.10f,325.35f,-56,323.75f,-35.50f,324.55f,-35.60f,326.15f,-28.80f,326.50f,-28.50f,320.50f,1.70f,321.55f,0.90f,339.15f,44.50f,340.95f,45.30f,323.75f,71.70f,324.50f,71.60f,331.15f,105.50f,332.55f,105.80f,326.35f,184.90f,330.15f,184.60f,335.95f,219.40f,337.35f,219.60f,331.35f,253.40f,332.55f,253.20f,339.70f,259.50f,339.95f,259.90f,333.50f,291,334.35f,291.10f,340.90f,325,342.30f,325.30f,334.50f,328.30f,335.15f,333.90f,338.50f,340.90f,344.75f,427.40f,438.90f,426.70f,458.70f,462.40f,460.10f,468.10f,463.10f,471.60f,464.10f,478.80f,464.95f,486,463.90f,492,461.50f,506.80f,462.30f,507.50f,449.70f,561.80f,451.90f,561.20f,464.70f,652.70f,468.95f,654.70f,422.95f,645.90f,422.50f,645.80f,418.75f,627.50f,418.10f,628,410.10f,535.90f,406.10f,535.60f,413.75f,509.20f,412.15f,509.60f,404.95f,469.20f,402.90f,457.40f,389.50f,462.10f,384.75f,455,376.50f,395.80f,311.35f,387.80f,303.50f,383.10f,307.30f,370.70f,293.70f,380.30f,284.95f,378.10f,282.75f,378.20f,278.50f,365,278.10f,365.10f,267.15f,353.20f,266.70f,352.70f,285.75f,350.60f,286.50f,350.40f,292.10f,294.90f,290.30f,295.20f,277.30f,297.30f,277.50f,303.90f,271.55f,301.80f,268.95f,305.30f,265.35f,305.50f,256.70f,267.80f,255.35f,268.05f,252.25f,195.75f,248.80f,48.75f,241.15f,45.30f,240.80f,41.80f,240.05f,38.80f,238.65f,-36.35f,190.60f,-38.80f,188.45f,-40.70f,186.10f,-42.65f,182.95f,-58.75f,139.35f,-61.20f,133.40f,-159.60f,193.30f,-165.10f,195.90f,-164.70f,196.55f,-183.10f,206.35f,-181.70f,209.15f,-332.10f,284.15f,-335.90f,283.75f,-346.30f,289.90f,-349.10f,290.75f,-350.70f,292.10f,-365.20f,319.10f,-367,320.50f,-371.80f,321.50f,-374.20f,323.50f,-375.90f,326.50f,-377,326.30f,-379.40f,327.50f,-380.10f,329.90f,-378.70f,332.15f,-387.20f,348.15f,-402.85f,347.30f,-403.10f,353.50f,-430.50f,352.15f,-430.20f,345.50f,-436.60f,345.15f,-436.60f,346.90f,-462.75f,345.70f,-463,350.10f,-544.90f,346.35f,-544.60f,340.10f,-579,338.50f,-579.20f,344.75f,-636.40f,342.15f,-636.20f,336.30f,-642.90f,335.95f,-643,337.15f,-663.40f,336.15f,-663.30f,335.10f,-670.80f,334.75f,-671.10f,340.75f,-671.90f,340.90f,-687.80f,339.95f,-687.50f,334.55f,-710.10f,333.55f,-710.30f,338.70f,-726.30f,337.95f,-726.20f,335.55f,-737.10f,335.10f,-736.90f,331.15f,-777.50f,329.35f,-775.90f,295.55f,-780.80f,295.35f,-780.70f,291.50f,-788.25f,291.10f,-793.50f,404.30f,-785.70f,404.70f,-783.60f,358.15f,-771.40f,358.70f,-776.80f,337.30f,-777.30f,346.95f,-783,346.70f,-782.40f,336.95f},new int[]{398,406},new int[]{2,3,4,2,5,6,6,7,8,12,10,11,13,14,15,20,18,19,24,22,23,152,26,27,152,27,28,151,29,30,151,31,32,151,34,35,151,36,37,41,39,40,43,44,45,50,48,49,54,52,53,55,56,57,59,60,61,66,64,65,67,68,69,74,72,73,78,76,77,82,83,84,84,85,86,86,87,88,89,90,91,92,93,94,94,95,96,96,97,98,92,99,100,102,103,104,105,106,107,110,108,109,111,112,113,113,114,115,115,116,117,118,119,120,125,123,124,125,126,127,128,129,130,141,139,140,141,142,143,143,144,145,146,147,148,148,149,150,152,153,154,155,156,157,157,158,159,160,161,162,166,164,165,166,167,168,172,170,171,176,174,175,177,178,179,185,183,184,186,187,188,199,189,190,190,191,192,192,193,194,197,195,196,200,201,197,198,0,1,5,2,4,10,12,9,13,15,16,18,20,17,22,24,21,26,152,25,31,151,30,34,151,33,39,41,38,43,45,46,48,50,47,52,54,51,55,57,58,59,61,62,64,66,63,67,69,70,72,74,71,76,78,75,86,89,84,89,86,88,104,89,91,98,94,96,92,100,101,81,107,108,111,113,115,115,117,118,123,125,122,125,127,128,62,133,59,139,141,138,50,141,47,151,148,150,152,154,155,155,157,159,164,166,163,170,172,169,174,176,173,177,179,180,183,185,182,199,190,202,190,192,194,201,195,197,200,197,198,1,2,6,172,12,13,146,37,38,151,28,29,33,151,32,146,42,145,145,43,46,58,135,51,58,54,55,131,66,130,71,128,70,121,74,75,89,104,84,94,98,92,99,92,98,81,108,110,111,115,118,122,125,128,137,138,141,37,148,151,152,155,159,20,166,168,176,9,173,9,176,177,200,188,199,195,201,194,188,200,198,185,8,182,169,17,168,36,151,35,54,58,51,130,70,128,121,75,78,84,104,82,92,101,91,111,120,110,120,111,118,121,122,128,136,137,141,37,146,148,24,159,160,17,169,16,9,177,180,1,188,198,194,201,202,8,185,6,172,16,169,28,151,152,63,131,62,74,121,71,105,82,104,91,101,102,81,120,80,70,130,67,50,136,141,24,152,159,12,172,173,8,180,181,190,194,202,186,6,185,24,160,21,132,62,131,128,71,121,91,102,104,78,120,121,135,58,134,145,47,143,25,152,24,16,172,13,189,199,188,180,8,9,162,21,160,66,131,63,107,82,105,120,79,80,47,145,46,6,186,1,188,1,186,21,163,20,67,130,66,82,107,81,143,47,141,182,8,181,120,81,110,136,50,135,173,9,12,120,78,79,43,145,42,20,168,17,133,62,132,166,20,163,134,59,133,163,21,162,59,134,58,146,38,41,51,135,50,146,41,42}),
            new Plan(new float[]{-833,402.55f,-832.50f,402.60f,-832,393.75f,-844.80f,393.15f,-845.40f,405.30f,-833.10f,405.75f},new int[]{12},new int[]{0,1,2,0,3,4,4,5,0,3,0,2}),
            new Plan(new float[]{-632.50f,-3.30f,-637.70f,0.95f,-634.70f,4.70f,-631.90f,5.10f,-628.35f,1.35f},new int[]{10},new int[]{0,1,2,0,3,4,3,0,2}),
            new Plan(new float[]{-579.50f,7.90f,-575.20f,3.95f,-578,0.30f,-580.70f,0.15f,-584.80f,3.95f},new int[]{10},new int[]{0,1,2,0,3,4,3,0,2}),
            new Plan(new float[]{-617.20f,151.95f,-608.80f,152.30f,-608.80f,154.55f,-605.10f,154.55f,-602.70f,157.95f,-598.70f,158.35f,-598.50f,155.30f,-593.50f,150.35f,-596.90f,146.55f,-595.10f,110.75f,-596.20f,109.55f,-586.60f,100.10f,-583.90f,103.15f,-579.20f,98.55f,-582.20f,95.15f,-574.60f,89.10f,-564.30f,99.90f,-561.60f,99.95f,-561.60f,96.50f,-538.30f,97.55f,-538.40f,101.10f,-536.10f,101.10f,-526.50f,92.75f,-524.80f,94.70f,-523.10f,92.95f,-522.40f,76.55f,-524.20f,74.70f,-526.10f,76.50f,-531.20f,70.95f,-529.10f,69.15f,-531,67.10f,-566.10f,65.75f,-576,73.95f,-581.10f,68.55f,-577.70f,65.50f,-582.40f,60.30f,-584,61.70f,-592.60f,51.95f,-590.90f,16.10f,-592,14.55f,-588.35f,11.30f,-591.90f,7.55f,-591.80f,4.70f,-595.60f,4.55f,-597,6.30f,-614.20f,6.55f,-617.10f,3.55f,-620.90f,3.55f,-621.10f,6.55f,-624.85f,9.70f,-621.60f,13.35f,-622.70f,14.70f,-624.55f,50.60f,-628.80f,145.15f,-632.60f,148.70f,-627.90f,154.10f,-627.90f,156.90f,-624.30f,157.10f,-620.80f,153.90f,-617.10f,153.95f},new int[]{120},new int[]{1,2,3,6,4,5,6,7,8,53,9,10,11,12,13,18,16,17,19,20,21,22,23,24,27,25,26,28,29,30,15,31,32,36,34,35,51,38,39,39,40,41,41,42,43,48,46,47,48,49,50,37,51,52,53,54,55,55,56,57,58,59,0,4,6,3,53,8,9,11,13,14,16,18,15,19,21,22,25,22,24,31,28,30,34,36,33,44,39,41,41,43,44,46,48,45,55,58,53,58,55,57,8,3,6,33,14,32,28,19,27,25,27,22,31,15,18,52,36,37,45,39,44,45,48,50,10,52,53,3,8,1,22,27,19,50,39,45,51,39,50,8,0,1,19,28,18,38,51,37,8,53,0,31,18,28,36,52,33,0,53,58,14,15,32,11,52,10,14,33,11,52,11,33}),
            new Plan(new float[]{-632.25f,96.20f,-635.90f,92.15f,-637.50f,91.50f,-642,95.70f,-638.80f,99.50f,-636.10f,99.50f},new int[]{12},new int[]{3,1,2,1,3,4,1,5,0,5,1,4}),
            new Plan(new float[]{-639.10f,161.15f,-634.30f,157,-640.60f,153.55f,-644.60f,157.70f,-641.80f,161.15f},new int[]{10},new int[]{0,1,2,2,3,4,4,0,2}),
            new Plan(new float[]{-587.70f,164.35f,-586.40f,164.50f,-582.40f,160.70f,-585.50f,156.75f,-594.05f,156.05f,-594.50f,156.90f},new int[]{12},new int[]{3,1,2,5,3,4,3,5,0,1,3,0}),
            new Plan(new float[]{-279.15f,75,-249.55f,70.50f,-237.75f,80.80f,-222.50f,79.30f,-222.55f,76.50f,-205.90f,73.70f,-200.55f,66.90f,-192.15f,67,-183.70f,76.10f,-183.75f,82.30f,-178.15f,82.30f,-169.55f,91.80f,-169.55f,95.20f,-171.55f,96,-172.15f,97,-173.15f,122.80f,-172.50f,123.90f,-170.90f,124.50f,-171.10f,128.50f,-165.75f,129.10f,-157.15f,138.80f,-159.70f,193.30f,-61.20f,133.45f,-61.50f,132.15f,-61.65f,126.30f,-61.10f,122.40f,-60.60f,77.35f,-58.15f,0.75f,-57.95f,-2.45f,-57.45f,-4.90f,-115.30f,-31.60f,-124.10f,-17.40f,-124.55f,-10.50f,-130.30f,-10.90f,-129.50f,-24.70f,-133.60f,-24.80f,-139.75f,-19,-141.35f,-20.60f,-141.15f,-26.90f,-147.90f,-27,-147.95f,-21.30f,-157.55f,-12.60f,-164.35f,-12.60f,-164.35f,-6.40f,-166.90f,-6.30f,-167.55f,-5.50f,-168.75f,17.10f,-168.10f,18.10f,-165.90f,18.20f,-166.10f,24.50f,-175.15f,32.80f,-181.70f,32.70f,-181.75f,39.40f,-190.90f,47,-194.95f,47,-198.15f,42.30f,-209.15f,42.10f,-217.75f,34.90f,-243.70f,37.80f,-250.70f,46.20f,-265.55f,47.80f,-266.35f,42.70f,-274.95f,36.90f,-287.90f,39.20f,-292.30f,36.20f,-359.95f,45,-374.15f,63.50f,-370.95f,79.70f,-349.75f,94.20f,-286.75f,85.50f},new int[]{140},new int[]{4,2,3,4,5,6,8,9,10,12,13,14,17,15,16,17,18,19,20,21,22,27,32,26,28,29,30,30,31,32,33,34,35,40,38,39,41,42,43,43,44,45,48,46,47,50,51,52,54,55,56,4,57,58,60,61,62,68,65,67,65,66,67,63,69,0,2,4,1,25,20,24,17,14,15,23,20,22,32,28,30,33,35,36,38,40,37,45,48,43,48,45,46,10,52,8,4,58,59,60,62,63,65,68,64,69,64,68,56,6,54,14,17,12,20,12,19,28,32,27,37,40,36,43,48,41,57,4,56,69,63,64,60,0,1,19,12,17,49,26,32,41,36,40,33,41,48,1,59,60,0,60,63,24,20,23,11,26,49,41,33,36,6,56,4,59,1,4,20,25,12,50,11,49,49,33,48,7,54,6,26,12,25,12,26,11,33,49,32,54,7,53,11,50,10,52,10,50,53,7,52,8,52,7}),
            new Plan(new float[]{-380.50f,-246.30f,-361.60f,-234.10f,-362.70f,-211.30f,-358.70f,-208.70f,-354.80f,-210.85f,-351.70f,-210.90f,-351.10f,-223.50f,-347.80f,-225.25f,-334.60f,-216.85f,-335.80f,-192.45f,-319.70f,-182.05f,-312.70f,-185.65f,-290.80f,-171.45f,-297.70f,-160.65f,-273.90f,-146.05f,-267.20f,-156.10f,-244.80f,-141.85f,-251.60f,-131.25f,-227.90f,-116.10f,-220.80f,-126.50f,-200.70f,-113.65f,-208.40f,-101.05f,-187.70f,-88.25f,-179.80f,-99.10f,-164.80f,-90.10f,-171.60f,-79.90f,-171.40f,-77.25f,-156.80f,-66.70f,-145.80f,-59.85f,-145.70f,-53.10f,-139.10f,-52.85f,-136.70f,-51.25f,-134.20f,-54.45f,-133,-53.65f,-128.10f,-53.65f,-128.10f,-55.70f,-126.40f,-58.05f,-123.30f,-56.30f,-119.90f,-52.90f,-122.40f,-49.30f,-123.15f,-37.30f,-115.30f,-31.65f,-57.45f,-4.85f,-55.95f,-9.65f,-37.60f,-41.65f,-29.25f,-53.10f,-26.60f,-56.20f,-25.10f,-57.40f,-76.80f,-111.05f,-91.50f,-104.05f,-124.10f,-97.10f,-127.60f,-99.10f,-130.50f,-95.10f,-147.80f,-106.25f,-152.20f,-106.85f,-153.90f,-106.30f,-155.50f,-105.30f,-156.60f,-103.70f,-160.80f,-106.50f,-157.70f,-110.30f,-163.80f,-115.50f,-174,-122.05f,-175.60f,-119.05f,-180.30f,-122.25f,-181.80f,-120.10f,-202.20f,-133.25f,-199.40f,-136.85f,-203.90f,-141.30f,-214.80f,-148.25f,-218.50f,-152.70f,-229.10f,-159.65f,-231.70f,-155.30f,-237.20f,-159.05f,-238.50f,-156.45f,-242.90f,-159.50f,-240.20f,-162.90f,-248.70f,-170.70f,-252.20f,-172.65f,-248.10f,-179.45f,-261.60f,-188.30f,-264.20f,-184.30f,-274.60f,-190.90f,-279.40f,-183.10f,-294.60f,-192.25f,-293.80f,-214.70f,-297.80f,-217.10f,-297,-233.25f,-305.80f,-238.50f,-305.80f,-242.30f,-294.40f,-248.50f,-295.70f,-251.30f,-295.60f,-255.90f,-299.60f,-258.10f,-319.90f,-247.30f,-344.20f,-263.30f,-344.20f,-270.30f,-355.90f,-278.25f,-355.40f,-293.90f,-359.20f,-295.90f,-363.30f,-294.10f,-364.60f,-295.85f,-367.10f,-294.90f,-370,-296.50f,-374,-294.30f,-375.10f,-278.50f,-397.50f,-266.90f,-410.90f,-275.30f,-415,-273.30f,-416.40f,-245.70f,-412.60f,-243.45f,-398.50f,-250.70f,-386.60f,-243.25f},new int[]{224},new int[]{4,2,3,4,5,6,11,9,10,12,13,14,16,17,18,20,21,22,24,25,26,52,27,28,28,29,30,30,31,32,35,33,34,41,39,40,43,41,42,46,47,48,50,51,52,57,54,55,57,55,56,58,59,60,60,61,62,62,63,64,65,66,67,71,69,70,71,72,73,74,75,76,80,78,79,80,81,82,83,84,85,85,86,87,88,89,90,90,91,92,94,95,96,99,97,98,99,100,101,101,102,103,105,106,107,110,108,109,110,111,0,6,2,4,9,11,8,12,14,15,16,18,19,20,22,23,27,24,26,28,30,32,33,35,32,39,41,38,45,46,48,36,50,52,54,57,53,23,60,62,19,67,68,69,71,68,15,76,77,78,80,77,8,87,93,88,90,92,97,99,96,104,101,103,110,107,108,2,6,1,83,11,12,74,16,73,65,19,20,58,24,57,36,28,32,32,35,36,44,41,43,44,45,48,24,53,57,23,62,64,19,68,71,15,80,82,88,92,93,104,99,101,107,110,105,1,6,7,82,12,15,52,28,36,41,44,38,49,44,48,60,23,58,16,71,73,80,15,77,87,88,93,99,104,96,0,105,110,93,7,8,71,16,19,50,36,37,44,49,38,20,64,65,76,15,74,7,94,1,0,96,104,105,0,104,94,7,93,24,58,23,38,49,37,67,19,65,12,82,83,1,94,0,96,0,94,50,37,49,11,85,8,87,8,85,27,52,24,85,11,83,53,24,52,16,74,15,23,64,20}),
            new Plan(new float[]{-110.30f,-318.70f,-97.50f,-293.90f,-100.25f,-292.50f,-96.65f,-285.60f,-94.05f,-287,-85.65f,-270.60f,-75.85f,-275.70f,-62.05f,-249.10f,-69.45f,-245.30f,-66.25f,-239.10f,-64.90f,-239.70f,-59.85f,-229.70f,-60.50f,-229.40f,-56.45f,-221.40f,-54.05f,-222.70f,-40.90f,-197.50f,-42.70f,-196.60f,-37.05f,-185.60f,-30.85f,-188.90f,-17.05f,-162.30f,-24.85f,-158.20f,-21.25f,-151.10f,-24.85f,-149.20f,-28.90f,-136.40f,-76.85f,-111,-25.10f,-57.40f,-22.35f,-59.55f,59.35f,-102.40f,63.55f,-103.65f,53.55f,-147.20f,35.95f,-138.60f,24.55f,-160,8.30f,-165.20f,2.90f,-162.40f,-1.05f,-169.90f,-5.05f,-167.80f,-7.90f,-173.30f,-2.10f,-176.30f,-7.90f,-187.40f,-13.25f,-184.70f,-27.45f,-211.90f,-32.25f,-209.40f,-37.70f,-219.80f,-33.10f,-222.20f,-36.10f,-228.10f,-34.65f,-228.80f,-45.85f,-250.30f,-43.90f,-251.30f,-46.90f,-256.90f,-48.25f,-256.20f,-54.05f,-267.20f,-55.50f,-266.40f,-74.85f,-303.90f,-66.90f,-308,-70.30f,-314.50f,-74.90f,-317.30f,-81.10f,-329.90f,-88.50f,-343.50f,-85.90f,-344.90f,-89.65f,-352.10f,-92.10f,-350.80f,-99.65f,-365.40f,-97.30f,-367.10f,-100.90f,-373.40f,-103.45f,-372.20f,-124.45f,-412.70f,-131.05f,-409.30f,-129.65f,-406.80f,-143.10f,-399.80f,-144.45f,-402.30f,-151.70f,-398.60f,-113.90f,-325.70f,-116.65f,-323.90f,-113.30f,-317},new int[]{148},new int[]{4,2,3,4,5,6,10,8,9,11,12,13,15,16,17,19,20,21,21,22,23,26,24,25,27,28,29,33,31,32,33,34,35,39,37,38,18,40,41,42,43,44,44,45,46,49,47,48,49,50,51,52,53,54,71,56,57,60,58,59,64,62,63,67,65,66,68,69,70,0,72,73,2,4,1,8,10,7,11,13,14,15,17,18,24,26,23,30,27,29,31,33,30,37,39,36,10,46,7,47,49,46,52,54,55,58,60,57,62,64,61,65,67,64,64,70,71,72,0,71,52,4,6,46,10,11,41,15,18,30,23,26,27,30,26,19,33,35,40,18,39,7,51,6,0,55,56,71,60,61,68,64,67,70,64,68,4,52,1,44,11,14,23,30,21,19,39,18,51,7,49,71,57,60,64,71,61,55,1,52,42,15,41,33,21,30,6,51,52,56,71,0,36,19,35,21,33,19,1,55,0,39,19,36,49,7,46,15,42,14,46,11,44,44,14,42}),
            new Plan(new float[]{66.20f,-104.05f,70.10f,-103.85f,78.50f,-102.20f,98.95f,-101.20f,98.90f,-100.10f,211.10f,-94.45f,213.30f,-95.55f,215.10f,-124.20f,216.30f,-124.10f,217.15f,-145.70f,236.10f,-144.50f,237.15f,-167.50f,271.95f,-166.10f,272.55f,-178.40f,266.15f,-181.70f,261.15f,-186.90f,259.50f,-190.10f,257.70f,-197.10f,155.30f,-191.50f,150.10f,-181.90f,139.50f,-182.30f,141.15f,-217.80f,144.30f,-217.70f,144.70f,-228.10f,147.30f,-228,155.70f,-413.30f,150.30f,-413.50f,150.75f,-424.70f,153.90f,-424.50f,157.35f,-501.90f,118.70f,-503.60f,116.95f,-466.20f,123.35f,-459.20f,123.15f,-455.20f,118.10f,-450.50f,113.35f,-450.70f,113.10f,-446,109.95f,-446.10f,108.90f,-420.60f,121.10f,-420,120.90f,-414.70f,128.15f,-414.40f,127.10f,-389.80f,121.35f,-390.10f,119.70f,-352.10f,121.55f,-352,121.10f,-341.30f,119.15f,-341.40f,117.35f,-303.10f,122.95f,-302.90f,122.50f,-292.20f,116.75f,-292.50f,115.55f,-266.30f,117.55f,-266.20f,117.15f,-255.80f,115.10f,-255.90f,113.95f,-234.30f,113.90f,-229.70f,116.35f,-229.60f,115.90f,-219,113.30f,-219.10f,112.10f,-192.80f,117.95f,-192.50f,116.30f,-157.20f,110.30f,-157.50f,110.90f,-169.30f,25.70f,-173.80f,24.55f,-160,35.95f,-138.60f,53.55f,-147.20f,63.55f,-103.65f},new int[]{142},new int[]{64,3,63,3,4,5,5,6,7,7,8,9,9,10,11,14,12,13,11,17,18,21,22,23,42,25,26,32,28,29,29,30,31,34,35,36,36,37,38,39,40,41,45,43,44,46,47,48,53,51,52,54,55,56,56,57,58,59,60,61,69,65,66,69,67,68,69,70,0,63,5,7,19,7,9,12,14,11,17,11,16,25,49,24,29,31,32,39,36,38,43,45,42,46,48,49,51,53,50,23,56,58,59,61,62,67,69,66,69,0,1,5,63,3,11,14,15,9,18,19,50,24,49,33,28,32,36,39,34,25,45,46,24,54,23,21,62,20,65,69,64,2,69,1,16,11,15,41,26,27,28,33,27,27,34,39,25,46,49,23,58,21,2,64,69,18,9,11,63,19,20,42,26,41,34,27,33,54,24,53,62,21,59,3,64,2,27,39,41,59,21,58,7,19,63,25,42,45,62,63,20,53,24,50,56,23,54}),
            new Plan(new float[]{443.50f,-99.55f,434.70f,-99.65f,435.05f,-106.05f,453.05f,-105.25f,455.25f,-157.85f,446.50f,-158.25f,446.45f,-166.65f,445.30f,-166.65f,445.90f,-192.95f,449.45f,-192.85f,449.05f,-180.15f,456.70f,-179.95f,460.30f,-256.05f,464.85f,-259.35f,470.90f,-415.65f,473.10f,-415.75f,473.90f,-432.55f,473.90f,-434.35f,471.70f,-434.25f,471.90f,-440.35f,468.30f,-445.55f,461.25f,-449.55f,456.50f,-449.85f,450.50f,-448.45f,443.50f,-444.95f,440.65f,-448.35f,438.10f,-449.45f,435.65f,-449.55f,433.10f,-448.45f,431.30f,-446.45f,430.25f,-443.65f,430.30f,-438.95f,428.10f,-436.25f,415.70f,-180.65f,418.25f,-181.45f,417.90f,-171.05f,328.10f,-174.75f,328.05f,-184.55f,317.25f,-185.35f,316.25f,-200.05f,299.85f,-199.45f,299.30f,-203.35f,298.05f,-207.05f,296.10f,-210.45f,293.65f,-213.45f,290.65f,-216.05f,287.10f,-217.95f,283.45f,-219.15f,279.50f,-219.65f,275.65f,-219.45f,271.85f,-218.55f,268.25f,-216.85f,265.05f,-214.55f,262.25f,-211.75f,260.10f,-208.45f,258.65f,-204.85f,257.70f,-201.05f,257.70f,-197.05f,259.45f,-190.05f,261.10f,-186.95f,266.10f,-181.65f,272.50f,-178.45f,272.05f,-166.05f,237.10f,-167.45f,236.10f,-144.45f,217.10f,-145.75f,216.30f,-124.15f,215.10f,-124.15f,213.30f,-96.65f,225.85f,-95.90f,272.20f,-95.45f,381.75f,-90.90f,391.50f,-90.15f,406.20f,-88.45f,443.25f,-86.85f},new int[]{150},new int[]{5,3,4,5,6,7,9,10,11,32,13,14,14,15,16,16,17,18,18,19,20,18,21,22,18,23,24,29,26,28,26,27,28,25,29,30,12,33,34,36,37,38,38,39,40,43,41,42,48,43,44,44,45,46,46,47,48,51,49,50,48,51,52,52,53,54,57,55,56,61,58,60,58,59,60,62,63,64,64,65,66,66,67,68,64,69,70,1,73,74,74,0,1,3,5,2,9,11,12,14,16,18,21,18,20,29,25,26,24,30,31,33,12,32,43,61,40,41,43,40,44,46,48,51,48,49,55,52,54,55,58,61,69,64,66,69,66,68,2,73,1,35,5,7,8,9,12,24,14,18,23,18,22,25,30,24,7,34,35,52,43,48,55,43,52,58,55,57,64,70,62,73,2,72,34,7,8,13,32,12,32,24,31,61,43,55,36,70,71,35,72,2,34,8,12,14,24,32,40,61,38,70,36,62,5,35,2,62,38,61,72,35,71,71,35,36,38,62,36})
        };
        static readonly Plan[] Fingers={
            new Plan(new float[]{-828.30f,297.75f,-828.20f,294.25f,-788.45f,296.05f,-788.20f,291.15f,-828.10f,289.35f,-828,285.75f,-840,285.25f,-840.20f,288.75f,-915.90f,285.35f,-916.10f,290.25f,-840.50f,293.65f,-840.70f,297.25f},new int[]{24},new int[]{1,2,3,7,5,6,10,8,9,1,11,0,1,3,4,5,7,4,8,10,7,11,1,10,10,4,7,4,10,1}),
            new Plan(new float[]{-844.80f,393.15f,-845.40f,405.25f,-833.10f,405.75f,-833,402.55f,-793.45f,404.30f,-793.20f,398.95f,-832.20f,397.15f,-832,393.75f},new int[]{16},new int[]{3,1,2,6,4,5,6,7,0,1,3,0,4,6,3,6,0,3}),
            new Plan(new float[]{-402.85f,347.35f,-397.10f,347.65f,-397.10f,346.85f,-402.80f,346.65f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-462.75f,345.70f,-457.50f,345.95f,-457.50f,344.65f,-462.70f,344.45f},new int[]{8},new int[]{0,1,2,2,3,0})
        };
        static readonly Plan[] Walls={
            new Plan(new float[]{84.90f,205.70f,94.45f,206.10f,94.50f,205.15f,119.50f,206.20f,119.65f,202.75f,140.05f,203.60f,139.90f,207.20f,198.90f,209.70f,199.10f,205.45f,208,205.80f,207.80f,210.05f,266.35f,212.55f,266.60f,206.90f,287.20f,207.80f,291.90f,98.25f,272.55f,97.45f,272.80f,91.25f,213.35f,88.70f,213.05f,95.80f,204.35f,95.45f,204.65f,88.30f,145.45f,85.80f,145.20f,91.60f,124.65f,90.70f,124.90f,84.85f,65.35f,82.30f,60.20f,203,84.95f,204.05f},new int[]{56},new int[]{0,1,2,2,3,4,5,6,7,9,10,11,15,13,14,15,16,17,22,20,21,23,24,25,25,26,27,27,0,2,5,7,8,9,11,12,13,15,12,15,17,18,20,22,19,23,25,27,23,2,4,19,5,8,18,9,12,12,15,18,5,23,4,2,23,27,19,9,18,9,19,8,23,5,22,5,19,22}),
            new Plan(new float[]{126.65f,51.75f,146.90f,52.65f,146.65f,58.65f,205.95f,61.25f,211.30f,-60.20f,152.25f,-62.85f,152,-57.30f,131.45f,-58.20f,131.70f,-64,72.75f,-66.55f,67.40f,54.90f,126.40f,57.50f},new int[]{24},new int[]{1,2,3,6,4,5,7,8,9,0,10,11,1,4,6,7,10,0,4,1,3,10,7,9,7,1,6,1,7,0}),
            new Plan(new float[]{308.70f,61,308.85f,57.10f,314.70f,57.35f,319.15f,-49.50f,317.65f,-49.55f,317.80f,-53.50f,219.40f,-57.55f,219.30f,-54.65f,211.05f,-54.35f,210.60f,-45.05f,218.85f,-44.90f,215.05f,47.70f,206.55f,47.40f,206.15f,56.75f,214.65f,57.10f,214.45f,61.75f,298.75f,65.20f,298.95f,60.60f},new int[]{36},new int[]{4,2,3,7,5,6,10,8,9,14,12,13,14,15,16,17,0,1,2,4,1,5,7,4,8,10,7,12,14,11,14,16,17,17,1,4,4,7,10,11,14,17,17,4,10,10,11,17}),
            new Plan(new float[]{42.40f,158.75f,42.95f,144.55f,52.20f,144.90f,52.65f,132.60f,54.40f,132.65f,59.45f,3.30f,58.55f,3.25f,59.05f,-9.60f,49.75f,-9.95f,50.30f,-24,21.20f,-25.15f,20.60f,-10.30f,9.50f,-10.75f,3.55f,142.55f,13.90f,142.95f,13.30f,157.60f},new int[]{32},new int[]{1,2,3,6,4,5,6,7,8,8,9,10,14,12,13,1,15,0,4,6,3,11,8,10,12,14,11,15,1,14,11,3,6,8,11,6,3,14,1,14,3,11})
        };
        static readonly Plan[] Decks={
            new Plan(new float[]{84.90f,205.70f,94.45f,206.10f,94.50f,205.15f,119.50f,206.20f,119.65f,202.75f,140.05f,203.60f,139.90f,207.20f,198.90f,209.70f,199.10f,205.45f,208,205.80f,207.80f,210.05f,266.35f,212.55f,266.60f,206.90f,287.20f,207.80f,291.90f,98.25f,272.55f,97.45f,272.80f,91.25f,213.35f,88.70f,213.05f,95.80f,204.35f,95.45f,204.65f,88.30f,145.45f,85.80f,145.20f,91.60f,124.65f,90.70f,124.90f,84.85f,65.35f,82.30f,60.20f,203,84.95f,204.05f},new int[]{56},new int[]{0,1,2,2,3,4,5,6,7,9,10,11,15,13,14,15,16,17,22,20,21,23,24,25,25,26,27,27,0,2,5,7,8,9,11,12,13,15,12,15,17,18,20,22,19,23,25,27,23,2,4,19,5,8,18,9,12,12,15,18,5,23,4,2,23,27,19,9,18,9,19,8,23,5,22,5,19,22}),
            new Plan(new float[]{126.65f,51.75f,146.90f,52.65f,146.65f,58.65f,205.95f,61.25f,211.30f,-60.20f,152.25f,-62.85f,152,-57.30f,131.45f,-58.20f,131.70f,-64,72.75f,-66.55f,67.40f,54.90f,126.40f,57.50f},new int[]{24},new int[]{1,2,3,6,4,5,7,8,9,0,10,11,1,4,6,7,10,0,4,1,3,10,7,9,7,1,6,1,7,0}),
            new Plan(new float[]{308.70f,61,308.85f,57.10f,314.70f,57.35f,319.15f,-49.50f,317.65f,-49.55f,317.80f,-53.50f,219.40f,-57.55f,219.30f,-54.65f,211.05f,-54.35f,210.60f,-45.05f,218.85f,-44.90f,215.05f,47.70f,206.55f,47.40f,206.15f,56.75f,214.65f,57.10f,214.45f,61.75f,298.75f,65.20f,298.95f,60.60f},new int[]{36},new int[]{4,2,3,7,5,6,10,8,9,14,12,13,14,15,16,17,0,1,2,4,1,5,7,4,8,10,7,12,14,11,14,16,17,17,1,4,4,7,10,11,14,17,17,4,10,10,11,17}),
            new Plan(new float[]{42.40f,158.75f,42.95f,144.55f,52.20f,144.90f,52.65f,132.60f,54.40f,132.65f,59.45f,3.30f,58.55f,3.25f,59.05f,-9.60f,49.75f,-9.95f,50.30f,-24,21.20f,-25.15f,20.60f,-10.30f,9.50f,-10.75f,3.55f,142.55f,13.90f,142.95f,13.30f,157.60f},new int[]{32},new int[]{1,2,3,6,4,5,6,7,8,8,9,10,14,12,13,1,15,0,4,6,3,11,8,10,12,14,11,15,1,14,11,3,6,8,11,6,3,14,1,14,3,11})
        };
        static readonly Plan[] Stations={
            new Plan(new float[]{58.95f,76.70f,58.35f,76.05f,58.25f,78.50f,143.10f,82.35f,143.20f,81,59.95f,77.05f},new int[]{12},new int[]{0,1,2,5,3,4,5,0,2,3,5,2}),
            new Plan(new float[]{59.45f,63.75f,58.95f,63.15f,58.45f,73.70f,59.10f,73.10f,60.15f,72.90f,143.35f,76.85f,143.80f,67.70f,60.50f,64.05f},new int[]{16},new int[]{0,1,2,4,5,6,3,0,2,4,6,7,0,3,7,3,4,7}),
            new Plan(new float[]{59.05f,60.65f,59.60f,60.15f,60.65f,59.90f,143.95f,63.55f,144.05f,61.55f,59.20f,57.70f},new int[]{12},new int[]{2,3,4,5,0,1,2,4,5,5,1,2}),
            new Plan(new float[]{-140,303.95f,-123.50f,304.75f,-116,303.20f,-115.70f,296.70f,-121.60f,293,-218.15f,288.55f,-225.60f,289.50f,-225.80f,298.30f,-218.55f,300.30f,-140.05f,304.20f},new int[]{20},new int[]{3,1,2,1,3,4,7,5,6,5,7,8,8,9,0,1,4,0,0,5,8,5,0,4}),
            new Plan(new float[]{-188.75f,283.95f,-188.75f,284.90f,-198.05f,284.40f,-198.05f,285.30f,-142.70f,287.85f,-142.85f,287.70f,-142.85f,286},new int[]{14},new int[]{1,2,3,1,4,5,1,6,0,4,1,3,6,1,5}),
            new Plan(new float[]{199.85f,317.90f,200.25f,310.30f,194.90f,307.60f,191.45f,307.30f,100.85f,303.15f,92.60f,303.75f,92.15f,313.15f,98.45f,314.65f,114.95f,315.45f,114.95f,315.85f,136.65f,316.60f,176.75f,318.75f,176.75f,318.30f,192.90f,318.95f},new int[]{28},new int[]{13,1,2,10,3,4,7,5,6,4,7,8,8,9,10,10,11,12,1,13,0,13,2,3,5,7,4,3,10,12,13,3,12,10,4,8}),
            new Plan(new float[]{119.05f,299.80f,174,302.35f,174,300.55f,119.10f,298.10f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{381.20f,379.60f,387.15f,386.40f,386.75f,386.80f,428.20f,432.85f,428.30f,432.75f,434.85f,439,440.15f,442.80f,446.35f,437.20f,443.55f,432,440,427.25f,389.45f,371.80f,384.20f,367.85f,377.70f,373.85f},new int[]{26},new int[]{4,2,3,8,5,6,6,7,8,0,10,12,10,11,12,10,0,1,2,4,1,9,5,8,10,1,9,9,1,4,5,9,4}),
            new Plan(new float[]{-510.80f,369.45f,-510.45f,363.80f,-516.25f,358.95f,-578.10f,355.85f,-601.20f,354.85f,-611.50f,354.60f,-618.60f,355.60f,-619.15f,364.35f,-612.05f,366.15f,-596.40f,366.90f,-596.40f,367.45f,-533.95f,370.45f,-533.95f,369.85f,-518.20f,370.40f},new int[]{28},new int[]{13,1,2,9,3,4,8,5,6,6,7,8,3,11,12,1,13,0,12,2,3,5,8,4,11,3,10,13,2,12,4,8,9,10,3,9})
        };
        static readonly Plan[] Remote={
            new Plan(new float[]{-5.20f,16.50f,-5.50f,26.60f,2.70f,26.80f,3,17,20.50f,17.60f,21.90f,-25.40f,-20.60f,-26.80f,-22,15.90f,-6.20f,-16.10f,6,-15.80f,5.40f,7.50f,-6.80f,7.20f},new int[]{16,24},new int[]{3,1,2,9,4,5,7,8,6,8,7,11,1,3,0,9,6,8,0,11,7,6,9,5,11,0,10,4,9,10,10,0,3,4,10,3}),
            new Plan(new float[]{-5.20f,16.50f,3,17,20.50f,17.60f,21.90f,-25.40f,-20.60f,-26.80f,-22,15.90f,-6.20f,-16.10f,6,-15.80f,5.40f,7.50f,-6.80f,7.20f},new int[]{12,20},new int[]{8,1,2,5,6,4,6,5,9,7,4,6,0,9,5,4,7,3,9,0,8,2,3,7,1,8,0,2,7,8})
        };
        static readonly Plan[] Control={
            new Plan(new float[]{-4.07f,9.60f,4.62f,9.21f,9.48f,4.41f,9.64f,-4.74f,7.75f,-6.35f,4.97f,-8.70f,3.93f,-9.59f,-4.90f,-9.08f,-9.82f,-3.95f,-9.31f,4.90f},new int[]{20},new int[]{4,1,2,2,3,4,5,6,7,7,8,9,5,1,4,0,5,9,5,7,9,1,5,0}),
            new Plan(new float[]{20.25f,-14.98f,12.37f,-15.09f,12.42f,-18.75f,8.82f,-18.81f,8.71f,-11.47f,7.44f,-11.49f,4.97f,-8.70f,7.75f,-6.35f,8.71f,-7.43f,19.83f,-7.27f,19.52f,13.43f,51.53f,13.91f,51.64f,6.33f,51.70f,2.71f,52.20f,-30.41f,20.49f,-30.88f},new int[]{32},new int[]{1,2,3,8,5,6,6,7,8,12,10,11,0,13,14,14,15,0,1,3,4,5,8,4,13,10,12,9,13,0,9,1,4,4,8,9,10,13,9,1,9,0})
        };
    }
}
