using UnityEngine;

namespace ReCivil
{
    // Chicago O'Hare. Coordinates are in metres east and north of the public
    // anchor. Survey data © OpenStreetMap contributors, ODbL. See docs/chicago.md.
    public sealed class TerminalKORD : Form
    {
        public const double Lat=41.978,Lon=-87.899;
        const int Pearl=0xe6e8e6,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x4b7981,Ice=0x88a4a7,Pane=0x345361,Night=0x283b47;
        const int Limestone=0xbcb9b2,Concrete=0xaaa79e,Apron=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalKORD(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var ord=new TerminalKORD(target,origin,radians,detail);
            ord.Halls();
            ord.United();
            ord.Central();
            ord.International();
            ord.Towers();
            ord.Railway();
            ord.Departures();
            ord.Boarding();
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
        void Halls()
        {
            // Terminal 1, B, C, 2, E, E/F, F, 3, G, H, H/K, K, L, L extension,
            // H/K link, T1–T2 link, T5. The Rotunda has its own annular structure.
            float[] height={14.75f,10.41f,10.16f,14.78f,10.85f,11.13f,10.55f,15.32f,11.08f,
                11.42f,13.21f,11.37f,11.42f,10.56f,12.42f,10.78f,12.15f};
            for(int i=0;i<height.Length;i++){
                Plan shape=Plans[i];
                float h=height[i];
                bool old=i==3||i==7;
                bool raised=i==13||i==15;
                if(!high){
                    if(!raised)Storey(shape,-3.81f,5.63f,Concrete,43);
                    else Cap(shape,5.63f,Shadow,43,true);
                    Storey(shape,5.63f,h,i==16?Aqua:Pane,18);
                    Cap(shape,h,i==16?0xaebaba:old?0x868b89:0xa2a9aa,40);
                    continue;
                }
                if(!raised)Storey(shape,-3.81f,5.64f,old?Limestone:Concrete,43,false,true);
                else Cap(shape,5.63f,Shadow,43,true);
                Storey(shape,5.63f,6.49f,Zinc,41);
                Storey(shape,6.49f,h-1.06f,old?Night:i==16?Aqua:Pane,old?16:18,true);
                if(high&&old)
                    StoreyBand(shape,9.66f,10.27f,Aluminium);
                Storey(shape,h-1.06f,h,old?Limestone:Zinc,41);
                Cap(shape,h,i==16?0xaebaba:old?0x868b89:0xa2a9aa,40);
            }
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
        // The Jahn vaults have curved transverse ribs. The direction across the
        // arch is Right(run), so both normals and panel ends follow the section.
        void Vault(Vector3 a,Vector3 b,float radius,float y,float rise,int bays,int col,bool glass=false)
        {
            int n=high?16:6;
            Vector3 v=b-a,r=Right(v),o=a+Y(y),p=b+Y(y),u=o-r*radius,w=p-r*radius,prev=-r;
            for(int i=1;i<=n;i++){
                float t=Mathf.PI*((float)i/n-.5f),s=Mathf.Sin(t),c=Mathf.Cos(t);
                Vector3 d=r*(radius*s)+Y(rise*c);
                Vector3 normal=(r*(rise*s)+Y(radius*c)).normalized;
                bool middle=i>n/4&&i<=n-n/4;
                int tiles=middle?(high?bays:bays>40?12:1):1;
                for(int j=0;j<tiles;j++){
                    float f=(float)j/tiles,g=(float)(j+1)/tiles;
                    bool window=middle&&(glass||tiles>1&&j%4<2);
                    int tone=window?(j%2==0?Aqua:Ice):col;
                    QuadNormal(u+v*f,u+v*g,o+d+v*g,o+d+v*f,prev,normal,tone,window?18:40);
                }
                Triangle(o,u,o+d,Pane,16);Triangle(p,p+d,w,Pane,16);
                if(high){
                    for(int j=0;j<=bays;j+=2){
                        Vector3 step=v*((float)j/bays);
                        Beam(u+step,o+d+step,.133f,Pearl,41,4);
                    }
                    if(i%4==0)Beam(o+d,p+d,.146f,Zinc,41,5);
                }
                u=o+d;w=p+d;prev=normal;
            }
            foreach(int k in Both)
                Girder(o+r*radius*k+Y(.16f),p+r*radius*k+Y(.16f),.53f,.48f,Aluminium,41);
        }
        static Vector3 Axis(float x,float z)=>Pt(x*.986744f+z*.162284f,z*.986744f-x*.162284f);
        void United()
        {
            Vector3 bx=Pt(-632,108),cx=Pt(-931,93),tx=Pt(-618,101);
            Vault(bx+Axis(-16.3f,-223),bx+Axis(-16.3f,281),9.8f,10.4f,7.25f,52,Zinc);
            Vault(cx+Axis(.85f,-233),cx+Axis(.85f,233),11.86f,10.15f,7.8f,50,Zinc);
            Vault(bx+Axis(1,262),bx+Axis(37,259),8.4f,10.4f,4.48f,6,Zinc,true);
            Vault(bx+Axis(35,257),bx+Axis(61,298),7.7f,10.4f,4.36f,6,Zinc);
            Vault(bx+Axis(60,298),bx+Axis(115,335),5.25f,10.4f,4.24f,8,Zinc,true);
            Vector3 side=Axis(1,0),run=Axis(0,1);
            foreach(int k in Both){
                Vector3 p=cx+run*(k*231.31f)+side*.85f;
                Drum(high?24:10,11.76f,11.76f,10.11f,11.45f,Pane,18,p.x,p.z);
                Drum(high?24:10,11.93f,4.67f,11.45f,15.86f,Zinc,40,p.x,p.z);
            }
            // Folded metal plates over the long ticketing hall. The clerestory
            // triangles are recessed behind the white east-facing truss.
            int count=16;
            float pitch=247.2f/count;
            for(int j=0;j<count;j++){
                Vector3 a=tx+run*(-114.1f+j*pitch)-side*19.5f+Y(14.72f);
                Vector3 b=a+run*pitch,c=a+run*(pitch*.5f)+Y(6.93f),span=side*43.91f;
                Quad(a,c,c+span,a+span,Pearl,40);
                Quad(c,b,b+span,c+span,0xc5cfcf,40);
                Triangle(a,b,c,Pane,18);Triangle(a+span,c+span,b+span,Aqua,18);
                if(!high)continue;
                Vector3 frame=span+side*.51f;
                Beam(a+frame,c+frame,.41f,Pearl,41,6);
                Beam(c+frame,b+frame,.41f,Pearl,41,6);
                Beam((a+b)*.5f+frame,c+frame,.175f,Pearl,41,5);
                Beam(a+frame,b+frame,.42f,Pearl,41,5);
                Beam(c,c+frame,.235f,Pearl,41,6);
                for(int f=1;f<6;f++){
                    float t=f/6f;
                    Vector3 shoulder=Vector3.Lerp(a,b,t)+frame;
                    Beam(shoulder,shoulder+Y(6.93f*(1-Mathf.Abs(2*t-1))),.085f,Zinc,41,4);
                }
                Beam(a+frame-Y(8.52f),a+frame+side*2.66f,.22f,Pearl,41,5);
                Beam(a+frame+side*2.66f,a+frame,.2f,Pearl,41,5);
            }
            if(!high)return;
            foreach(int i in new[]{-105,-78,-49,-22,8,38,65,92,114}){
                Vector3 p=cx+Axis(-21,i);
                if(i>73||i< -73)continue;
                Girder(p-run*9+Y(11.48f),p+run*9+Y(11.48f),8.48f,1.45f,Slate,40);
                for(int j=-1;j<=1;j++)
                    Drum(10,2.05f,2.14f,11.43f,11.97f,Aluminium,41,p.x+j*run.x*5,p.z+j*run.z*5);
            }
        }
        // Light monitors on the older fingers alternate with mechanical bays.
        void Monitor(float x,float z,float ex,float ez,float y,float w,int count)
        {
            Vector3 a=Pt(x,z),b=Pt(ex,ez),s=(b-a).normalized,t=Right(s);
            Girder(a+Y(y+1.12f),b+Y(y+1.12f),w,1.23f,Shadow,16);
            Girder(a+Y(y+1.53f),b+Y(y+1.53f),w+.65f,.51f,Zinc,40);
            if(!high)return;
            for(int j=0;j<count;j++){
                Vector3 v=Vector3.Lerp(a,b,(j+.5f)/count)+Y(y+1.61f);
                if(j%3==1){
                    Girder(v-s*4.27f+Y(.92f),v+s*4.27f+Y(.92f),w*.76f,1.24f,Slate,40);
                    foreach(int k in Both){
                        Vector3 p=v+s*2.1f*k;
                        Drum(10,1.6f,1.6f,p.y+.89f,p.y+1.26f,Aluminium,41,p.x,p.z);
                        Drum(10,1.32f,1.32f,p.y+1.25f,p.y+1.31f,Shadow,41,p.x,p.z);
                    }
                    continue;
                }
                Girder(v-s*4.25f,v+s*4.25f,w*.76f,.4f,Aqua,18);
                for(int i=-1;i<=1;i++)Beam(v+s*i*2.18f-t*w*.4f,v+s*i*2.18f+t*w*.4f,.088f,Zinc,41,4);
                foreach(int k in Both){
                    Vector3 p=v+t*k*(w*.5f+1.22f);
                    Girder(p-s*4.97f-Y(.77f),p+s*4.97f-Y(.77f),.68f,.87f,Seam,41);
                }
            }
        }
        void OldHall(Vector3 a,Vector3 b,float y,float w)
        {
            Vector3 u=(b-a).normalized,r=Right(u);
            Girder(a+Y(y+2.08f),b+Y(y+2.08f),w,2.19f,Slate,16);
            Girder(a+Y(y+2.53f),b+Y(y+2.53f),w+1.21f,.65f,Limestone,40);
            Vector3 back=r*w*.345f;
            Vault(a+back,b+back,2.28f,y+2.5f,1.08f,high?24:6,Ice,true);
            if(!high)return;
            int count=Mathf.FloorToInt((b-a).magnitude/14);
            for(int i=0;i<count;i++){
                Vector3 p=Vector3.Lerp(a,b,(i+.5f)/count)+Y(y+2.54f);
                Beam(p-r*w*.51f,p+r*w*.51f,.12f,Zinc,41,4);
                if(i%5!=2)continue;
                Girder(p-u*4+Y(1.62f),p+u*4+Y(1.62f),5.5f,1.74f,Seam,40);
                for(int j=-1;j<=1;j++)
                    Drum(10,1.16f,1.14f,p.y+1.6f,p.y+1.92f,Concrete,41,p.x+u.x*2.5f*j,p.z+u.z*2.5f*j);
            }
        }
        void Central()
        {
            OldHall(Pt(-589,-101),Pt(-410,-226),14.78f,24);
            OldHall(Pt(-293,-228),Pt(-23,-40),15.32f,22.8f);
            Monitor(-827,-378,-680,-321,10.85f,5.8f,11);
            Monitor(-676,-320,-588,-287,11.13f,6,7);
            Monitor(-587,-288,-529,-201,11.13f,6.6f,8);
            Monitor(-583,-294,-582,-389,11.13f,6.3f,7);
            Monitor(-583,-389,-584,-542,10.55f,5.6f,12);
            Monitor(-352,-298,-352,-541,11.08f,6.6f,18);
            Monitor(-119,-374,-119,-567,11.42f,6.7f,14);
            Vault(Pt(-180,-197),Pt(-120,-284),7.4f,13.2f,3.58f,12,Ice,true);
            Monitor(-119,-285,-119,-375,12.42f,6.66f,7);
            Monitor(-113,-288,-34,-316,12.42f,6.66f,6);
            Monitor(-34,-316,205,-405,11.37f,6.66f,16);
            Monitor(147,-389,141,-444,11.37f,6.66f,4);
            Monitor(-10,-68,139,-122,11.42f,5.46f,10);
            Monitor(139,-122,199,-122,11.42f,5.46f,4);
            Vault(Pt(89,63),Pt(239,63),3.25f,10.55f,1.86f,18,Aqua,true);
            if(high){
                foreach(int k in Both)
                    for(int i=0;i<16;i++){
                        Vector3 p=Pt(93+i*9.32f,63+7.66f*k);
                        Beam(p-Y(3),p+Y(5.81f),.41f,Concrete,43,7);
                        Beam(p+Y(3.63f),p+Pt(2.1f,0)+Y(5.77f),.23f,Concrete,43,5);
                    }
            }
            Rotunda();
        }
        void Rotunda()
        {
            const float x=-352.15f,z=-269.6f;
            Vector3 pos=Pt(x,z);
            int n=high?72:24;
            Storey(Plans[17],5.78f,10.53f,Pane,16,true);
            Cap(Plans[17],5.78f,Slate,43,true);
            Layer(Plans[17],10.53f,11.08f,Aluminium,41);
            Drum(n,27.83f,27.83f,-3.5f,6.1f,Limestone,43,x,z);
            Drum(n,30.35f,30.36f,5.55f,6.49f,Concrete,43,x,z);
            Drum(n,29.3f,29.3f,6.42f,11.89f,Night,16,x,z);
            Loft(Ring(n,30.38f,11.83f,0,1,x,z),Ring(n,30.97f,12.72f,0,1,x,z),Limestone,41,false);
            // Annular cable roof with the high point on the perimeter.
            for(int i=0;i<n;i++){
                float a=i*2*Mathf.PI/n,b=(i+1)*2*Mathf.PI/n;
                Vector3 A=pos+Polar(30.96f,12.72f,a),B=pos+Polar(30.96f,12.72f,b);
                Vector3 C=pos+Polar(13.7f,11.97f,b),D=pos+Polar(13.7f,11.97f,a);
                Vector3 E=pos+Polar(4.2f,11.77f,a),F=pos+Polar(4.2f,11.77f,b);
                Quad(B,A,D,C,0x5e6163,40);Quad(C,D,E,F,0x686969,40);
                if(!high)continue;
                if(i%2==0){
                    Beam(A,D,.069f,Seam,41,4);Beam(D,E,.069f,Seam,41,4);
                    Beam(pos+Polar(29.71f,6.03f,a),pos+Polar(30.4f,12.4f,a),.3f,Limestone,43,5);
                }
            }
            Drum(n/2,4.24f,4.24f,11.55f,12.49f,Concrete,41,x,z);
            Drum(n/2,3.65f,3.65f,12.46f,12.57f,Ice,18,x,z);
        }
        // The original crescent forms a low arc between two junction drums.
        // A separate arched check-in hall follows the straight departures curb.
        static Vector3 Crescent(float t)
        {
            return Pt(612+199*t, -237-202*t)-Pt(1,1)*(147.1f*t*(1-t));
        }
        void International()
        {
            Vector3 start=Pt(627,-260),end=Pt(789,-422),normal=Right(end-start);
            int segments=high?34:12;
            var arc=new float[(segments+1)*2];
            var plant=new float[arc.Length];
            for(int i=0;i<=segments;i++){
                float t=(float)i/segments;
                Vector3 a=Crescent(t);
                arc[i*2]=a.x;arc[i*2+1]=a.z;
                plant[i*2]=602+141*t;plant[i*2+1]=-356-83*t-102*t*(1-t);
            }
            Course(arc,14.9f,12.04f,15.51f,Pane,18);
            Course(arc,16.13f,15.39f,16.06f,Pearl,40,true,true);
            Course(plant,29.3f,12.08f,13.47f,Pearl,40,true,true);
            for(int i=0;i<segments;i++){
                float a=(float)i/segments,b=(float)(i+1)/segments;
                Vector3 p=Crescent(a),q=Crescent(b);
                if(high)Beam(p+Y(16.09f),q+Y(16.09f),.19f,Zinc,41,5);
            }
            for(int i=0;i<=1;i++){
                Vector3 p=Crescent(i);
                Drum(high?36:14,10.64f,10.64f,12.08f,17.49f,Aqua,18,p.x,p.z);
                Drum(high?36:14,11.22f,11.34f,17.41f,18.52f,Pearl,41,p.x,p.z);
                Drum(high?36:14,8.91f,9.27f,18.52f,18.71f,Ice,18,p.x,p.z);
            }
            Girder(start+Y(19.11f),end+Y(19.11f),21,7.03f,Ice,18);
            Vault(start,end,10.76f,19.1f,2.42f,30,Pearl,true);
            Vault(Pt(710,-343),Pt(650,-403),5.12f,15.91f,1.62f,8,Pearl,true);
            Girder(V(710,15.97f,-343),V(650,15.97f,-403),10.7f,3.93f,Pane,18);
            if(high)for(int i=0;i<56;i++){
                Vector3 p=Vector3.Lerp(start,end,i/55f);
                foreach(int k in Both)Beam(p+normal*10.6f*k+Y(12.11f),p+normal*10.6f*k+Y(19.23f),.126f,Zinc,41,4);
                if(i%4==2&&i>=10&&i<46){
                    Vector3 q=p+normal*13;
                    Girder(q+Y(13.94f),q+normal*9+Y(13.94f),3.84f,1.84f,Aluminium,40);
                }
            }
            // Airside baggage hall and staggered banks of skylights west of M.
            Vector3 previous=V(602,13.47f,-356);
            for(int i=1;i<=segments;i++){
                Vector3 next=At(plant,2*i)+Y(13.47f);
                if(high&&i%3==0){
                    Vector3 u=(next-previous).normalized,r=Right(u);
                    Girder(previous-r*8+Y(.44f),previous+r*8+Y(.44f),2.9f,.61f,Seam,41);
                    if(i%2==0)Girder(previous-r*6+Y(.52f),previous+r*6+Y(.52f),2.28f,.18f,Ice,18);
                    else foreach(int k in Both){
                        Vector3 p=previous+r*k*3;
                        Drum(10,1.19f,1.14f,13.88f,14.44f,Aluminium,41,p.x,p.z);
                        Drum(10,.91f,.91f,14.38f,14.52f,Shadow,41,p.x,p.z);
                    }
                }
                previous=next;
            }
            Monitor(529,-62,606,-232,12.15f,5.36f,15);
            Monitor(824,-443,1088,-443,12.15f,5.44f,19);
            // HOK expansion. A rising white sheet curls through the elbow.
            // Two trailing points taper over the long airside glass walls.
            Vector3[] front={
                V(1165,12.39f,-452),V(1300,14.82f,-451.7f),V(1379,18.73f,-451.4f),
                V(1385,19.08f,-450),V(1389.4f,19.26f,-446.5f),V(1391,19.29f,-442),
                V(1390.7f,19.13f,-437),V(1371,15.77f,-347),V(1356,12.4f,-281)};
            Vector3[] back={
                V(1165,12.39f,-451.7f),V(1288,18.35f,-431.6f),V(1301.3f,18.88f,-429.1f),
                V(1306,19.11f,-427.3f),V(1310.6f,19.18f,-424.8f),V(1313.7f,19.32f,-421.1f),
                V(1318,19.24f,-415.8f),V(1350,17.42f,-374),V(1355.7f,12.4f,-281)};
            for(int i=1;i<front.Length;i++){
                Vector3 a=front[i-1],b=front[i],c=back[i],d=back[i-1];
                Quad(b,a,d,c,0xf0f0ed,40);
                Quad(a,b,V(b.x,12.11f,b.z),V(a.x,12.11f,a.z),Aqua,18);
                Quad(c,d,V(d.x,12.11f,d.z),V(c.x,12.11f,c.z),Pane,18);
                Girder(a,b,.47f,.55f,Pearl,41);Girder(d,c,.44f,.58f,Pearl,41);
                if(!high)continue;
                int count=Mathf.CeilToInt(Mathf.Max((b-a).magnitude,(d-c).magnitude)/4.92f);
                for(int j=0;j<count;j++){
                    float t=(j+.5f)/count;
                    Vector3 edge=Vector3.Lerp(a,b,t),clerestory=Vector3.Lerp(d,c,t);
                    Beam(edge,V(edge.x,12.03f,edge.z),.077f,Zinc,41,4);
                    Beam(clerestory,V(clerestory.x,12.05f,clerestory.z),.081f,Pearl,41,4);
                }
            }
        }
        // The blue-glass control tower has an outward-curving, gridded throat.
        // Its two cab tiers are deliberately separate from the five-sided old tower.
        void Towers()
        {
            const float x=-352.51f,z=-225.95f;
            Storey(Aux[0],-3.75f,6.61f,Concrete,43);
            Storey(Aux[0],6.61f,11.57f,Pane,18,true);
            Layer(Aux[0],11.57f,12.4f,Concrete,43);
            Vector3 tower=Pt(x,z);
            int n=high?32:12;
            Drum(n,6.53f,6.53f,-4,50.71f,Ice,18,x,z);
            int count=high?10:4;
            for(int i=0;i<count;i++){
                float a=(float)i/count,b=(float)(i+1)/count;
                Drum(n,6.53f+4.28f*a*a,6.53f+4.28f*b*b,50.71f+12.88f*a,50.71f+12.88f*b,Ice,18,x,z);
            }
            if(high){
                for(int j=1;j<=37;j++){
                    float y=12.23f+1.38f*j,a=Mathf.Max(0,(y-50.71f)/12.88f),r=6.645f+4.28f*a*a;
                    Loft(Ring(n,r,y-.085f,0,1,x,z),Ring(n,r+.04f,y+.085f,0,1,x,z),Zinc,41,false);
                }
                for(int j=0;j<n;j++){
                    float a=j*2*Mathf.PI/n;
                    Vector3 p=tower+Polar(6.57f,50.72f,a);
                    Beam(p-Y(38.45f),p,.078f,Pearl,41,4);
                    for(int i=1;i<=5;i++){
                        float t=i*.2f;
                        Vector3 q=tower+Polar(6.58f+t*t*4.28f,50.71f+t*12.88f,a);
                        Beam(p,q,.088f,Pearl,41,4);p=q;
                    }
                }
            }
            Drum(8,11.52f,11.57f,63.57f,64.65f,Aluminium,41,x,z);
            Drum(8,10.92f,11.49f,64.64f,68.22f,Night,16,x,z);
            Drum(8,11.72f,11.75f,68.18f,69.19f,Zinc,41,x,z);
            Drum(8,8.26f,6.11f,69.12f,70.96f,Slate,41,x,z);
            Drum(8,5.5f,6.99f,70.89f,75.26f,Pane,18,x,z);
            Drum(8,7.48f,7.48f,75.17f,76.04f,Pearl,41,x,z);
            Drum(12,5.37f,2.96f,76.03f,77.93f,Aluminium,41,x,z);
            Drum(12,2.65f,2.57f,77.92f,79.25f,Pearl,41,x,z);
            if(high){
                for(int i=0;i<8;i++){
                    float a=i*Mathf.PI*.25f;
                    Beam(tower+Polar(5.53f,70.83f,a),tower+Polar(6.99f,75.36f,a),.13f,Aluminium,41,5);
                    Beam(tower+Polar(11,64.63f,a),tower+Polar(11.56f,68.27f,a),.14f,Aluminium,41,5);
                    Beam(tower+Polar(4.73f,76,a),tower+Polar(4.73f,78.66f+i%3,a),.065f,Pearl,41,4);
                }
            }
            Drum(5,5.68f,5.69f,-3.76f,49.5f,Limestone,43,-444,-81);
            Drum(5,6.01f,7.68f,49.49f,53.29f,0x5a4848,16,-444,-81);
            Drum(5,7.9f,7.89f,53.25f,54.07f,Slate,41,-444,-81);
            Drum(8,3.14f,2.98f,54.07f,55.22f,Pearl,41,-444,-81);
            // The hotel wall takes the surveyed curve through the landscaped island.
            Storey(Aux[1],-3.4f,6.37f,Concrete,43);
            Storey(Aux[1],6.37f,32.83f,0x303845,16,true);
            Layer(Aux[1],32.83f,34.51f,Pearl,41);
            if(high){
                for(int i=0;i<8;i++)StoreyBand(Aux[1],6.33f+i*3.3f,6.63f+i*3.3f,Slate);
                StoreyBand(Aux[1],5.47f,6.01f,Ruby);
            }
            Ramp(-940.45f,82.18f,26.36f);
            Ramp(-354,-426.1f,23.51f);
            Ramp(-605.9f,-313.5f,24.65f);
            Ramp(-98.67f,-312.83f,25.42f);
            Ramp(90,-104.43f,22.42f);
            Ramp(658.73f,-399.49f,25.94f);
            Ramp(1152.96f,-457.42f,26.61f);
        }
        void Ramp(float x,float z,float h)
        {
            int n=high?16:8;
            Drum(n,3.39f,3.39f,9.78f,h-3.5f,Limestone,41,x,z,.81f);
            Drum(n,3.57f,4.15f,h-3.55f,h-.59f,Pane,18,x,z,.81f);
            Drum(n,4.46f,4.46f,h-.61f,h,Zinc,41,x,z,.81f);
            if(high)for(int i=0;i<8;i++){
                Vector3 r=Polar(1,0,i*Mathf.PI*.25f);r.z*=.81f;
                Beam(Pt(x,z)+r*3.61f+Y(h-3.5f),Pt(x,z)+r*4.19f+Y(h-.56f),.082f,Zinc,41,4);
            }
        }
        // A through opening is left over both guideways at each ATS station.
        // Support locations clear the mapped road centrelines below the structure.
        void Railway()
        {
            const float deck=15.6f;
            Course(Rail,8.15f,deck-1.2f,deck,Concrete,43,true,true);
            foreach(int k in Both){
                if(high)Course(Rail,.37f,deck-.18f,deck+.81f,Zinc,41,true,false,3.96f*k);
                if(high)foreach(int j in Both)
                    Course(Rail,.27f,deck-.11f,deck+.23f,Seam,41,true,false,k*2.05f+j*.78f);
            }
            for(int i=0;i<Piers.Length;i+=2){
                float drop=PierDrop[i/2];
                if(drop< -13f)continue;
                Vector3 v=At(Piers,i);
                if(!high){Beam(v-Y(3),v+Y(deck-1+drop),.84f,Concrete,43,4);continue;}
                Drum(high?9:5,.78f,.86f,-3.1f,deck-2.37f+drop,Concrete,43,v.x,v.z);
                Drum(high?10:5,.86f,2.98f,deck-2.37f+drop,deck-1.13f+drop,Concrete,43,v.x,v.z);
            }
            Vector3[] start={Pt(-546.8f,117.8f),Pt(-511.9f,-61.8f),Pt(-254.6f,-111),Pt(687,-299)};
            Vector3[] end={Pt(-537.4f,165.6f),Pt(-472,-89.5f),Pt(-214.3f,-84.1f),Pt(759,-370.6f)};
            for(int i=0;i<4;i++){
                Vector3 a=start[i],b=end[i],r=Right(b-a);
                Girder(a+Y(deck),b+Y(deck),17.5f,2.29f,Slate,41);
                foreach(int k in Both){
                    Vector3 q=r*7.85f*k;
                    Girder(a+q+Y(20.63f),b+q+Y(20.63f),.42f,5.12f,Pane,18);
                    int n=i==3?16:8;
                    if(high)for(int j=0;j<=n;j++){
                        Vector3 p=Vector3.Lerp(a,b,(float)j/n)+q;
                        Beam(p+Y(15.22f),p+Y(20.8f),.24f,Pearl,41,5);
                    }
                }
                Girder(a+Y(21.18f),b+Y(21.18f),18.84f,.78f,Pearl,41);
                Vault(a,b,4.68f,21.17f,1.41f,i==3?12:6,Ice,true);
            }
        }
        void Departures()
        {
            // Three glazed overpasses from the curbside halls to the ATS.
            for(int i=6;i<=8;i++){
                Plan p=Aux[i];
                Cap(p,6.47f,Seam,41,true);
                Storey(p,6.47f,7.13f,Zinc,41);
                Storey(p,7.13f,11.43f,Aqua,18,true);
                Layer(p,11.43f,12.21f,Pearl,40);
            }
            for(int i=9;i<=12;i++){
                Plan p=Aux[i];
                Cap(p,11.37f,Aluminium,41,true);
                Layer(p,11.37f,11.98f,Pearl,40);
                if(!high)continue;
                for(int j=0;j<p.Rim.Length;j+=2){
                    Vector3 a=At(p.Rim,j),b=At(p.Rim,(j+2)%p.Rim.Length);
                    Girder(a+Y(12.15f),b+Y(12.15f),.35f,.73f,Zinc,41);
                    float len=(a-b).magnitude;
                    if(len<12)continue;
                    int n=Mathf.CeilToInt(len/8);
                    Vector3 d=Right(b-a)*Mathf.Min(4.65f,i==12?2.5f:4.65f);
                    for(int k=0;k<n;k++){
                        Vector3 x=Vector3.Lerp(a,b,(k+.5f)/n);
                        if(p.Has(x.x+d.x,x.z+d.z))
                            Girder(x+Y(12.09f),x+Y(12.09f)+d,.45f,.2f,Ice,18);
                    }
                }
            }
            // The lift shafts stop at the station soffits.
            foreach(Vector3 p in new[]{Pt(-547.48f,115.86f),Pt(-469.5f,-91.38f),Pt(-213,-83.8f),Pt(729,-338)})
                Box(7.3f,7.1f,6.24f,14.16f,Aluminium,40,p.x,p.z);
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
        public static bool Covers(float east,float north)
        {
            if(east< -1135||east>1480||north< -625||north>485)return false;
            foreach(var shape in Plans)if(shape.Has(east,north))return true;
            foreach(var shape in Aux)if(shape.Has(east,north))return true;
            if((east+352.51f)*(east+352.51f)+(north+225.95f)*(north+225.95f)<144||
               (east+444)*(east+444)+(north+81)*(north+81)<68)return true;
            if(NearPath(Rail,east,north,5.1f))return true;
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
            Vector3 a=At(path,0)+Y(path==Rail?RailDrop[0]:0),u=Side(path,0);
            Vector3 l=a+u*(offset-w*.5f),r=a+u*(offset+w*.5f),b=Y(lo),t=Y(hi);
            Quad(r+b,l+b,l+t,r+t,col,kind);
            for(int k=2;k<path.Length;k+=2){
                a=At(path,k)+Y(path==Rail?RailDrop[k/2]:0);u=Side(path,k);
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
            new float[]{-950.21f,-127.01f,-947.22f,-127.51f,-942.03f,-128.89f},
            new float[]{-945.58f,-99.19f,-942.62f,-99.69f,-940.22f,-99.79f,-938.71f,-98.31f},
            new float[]{-936.40f,-44.47f,-933.44f,-44.93f,-931.04f,-45.53f,-929.18f,-43.60f},
            new float[]{-927.04f,11.29f,-924.11f,10.80f,-921.31f,10.60f,-920.89f,11.04f},
            new float[]{-919.93f,52.27f,-916.95f,51.77f,-911.35f,50.63f},
            new float[]{-907.26f,128.71f,-904.31f,128.21f,-901.61f,127.71f,-900.29f,128.74f},
            new float[]{-898.22f,180.50f,-895.26f,180.04f,-894.36f,179.74f,-892.93f,181.51f},
            new float[]{-889.18f,234.42f,-886.22f,233.93f,-883.62f,234.73f,-882.65f,235.63f},
            new float[]{-881.39f,281.67f,-878.41f,281.19f,-876.71f,280.99f,-874.60f,282.15f},
            new float[]{-876.99f,308.86f,-874.02f,308.38f,-871.12f,307.78f,-869.09f,309.72f},
            new float[]{-878.82f,328.96f,-877.13f,331.45f,-869.59f,338.66f},
            new float[]{-886.77f,332.79f,-886.59f,335.82f,-884.29f,349.32f,-883.02f,353.72f},
            new float[]{-900.90f,325.43f,-903.54f,326.94f,-906.74f,328.24f,-906.41f,329.89f},
            new float[]{-903.64f,313.28f,-906.62f,313.77f,-910.02f,314.77f,-911.16f,315.73f},
            new float[]{-908.06f,286.34f,-911.02f,286.83f,-916.64f,288.05f},
            new float[]{-914.48f,247.28f,-917.45f,247.76f,-922.11f,248.67f},
            new float[]{-919.91f,214.21f,-922.84f,214.70f,-926.74f,215.80f,-928.13f,214.71f},
            new float[]{-947.87f,169.17f,-950.80f,170.13f,-962.50f,176.07f},
            new float[]{-948.56f,164.93f,-951.56f,165.42f,-955.54f,166.46f},
            new float[]{-954.72f,127.30f,-957.64f,127.77f,-967.28f,129.74f},
            new float[]{-957.64f,109.43f,-960.56f,109.91f,-966.02f,111.38f},
            new float[]{-968.70f,41.87f,-971.74f,42.28f,-983.88f,45.61f},
            new float[]{-969.12f,38.74f,-972.26f,39.16f,-977.98f,40.31f},
            new float[]{-960.85f,-29.17f,-963.86f,-28.58f,-986.26f,-24.88f,-992.95f,-21.66f},
            new float[]{-962.79f,-39,-967.27f,-38.18f},
            new float[]{-969.72f,-80.01f,-972.75f,-79.49f,-991.55f,-76.29f,-1022.85f,-82.99f,-1096.59f,-70.46f},
            new float[]{1387.82f,-438.97f,1390.84f,-438.29f,1400.44f,-436.19f,1416.57f,-449.24f},
            new float[]{1386.33f,-432.42f,1389.54f,-431.69f,1402.24f,-428.79f,1403.94f,-435.49f,1406.84f,-434.59f,1412.69f,-432.93f},
            new float[]{1383.62f,-390.78f,1386.68f,-390.78f,1394.78f,-389.28f,1405.29f,-396.26f},
            new float[]{1380.52f,-447.45f,1380.54f,-450.61f,1380.62f,-460.83f},
            new float[]{1373.63f,-447.50f,1373.64f,-450.64f,1373.83f,-463.43f},
            new float[]{1321.76f,-454.85f,1321.79f,-457.85f,1321.66f,-463.74f},
            new float[]{531.01f,-83.35f,528.29f,-84.49f,527.29f,-84.79f,516.96f,-60.85f},
            new float[]{543.99f,-99.27f,541.36f,-100.46f,531.36f,-104.06f,527.22f,-93.95f},
            new float[]{526.41f,-55.15f,523.71f,-56.44f,522.41f,-57.04f,504.52f,-17.75f},
            new float[]{511.97f,-18.98f,510.50f,-16.23f,506.60f,-7.33f,486.20f,20.07f,483.61f,18.16f},
            new float[]{1158.31f,-456.74f,1160.02f,-459.48f,1161.10f,-464.32f},
            new float[]{1080.61f,-454.95f,1080.56f,-458.01f,1080.56f,-459.01f,1085.46f,-459.08f},
            new float[]{1250.42f,-454.97f,1251.49f,-458.02f,1252.02f,-462.18f},
            new float[]{1016.81f,-455.05f,1016.74f,-458.07f,1019.95f,-460.91f},
            new float[]{952.93f,-455.23f,952.93f,-458.21f,954.63f,-462.96f},
            new float[]{889.19f,-455.28f,889.14f,-458.31f,890.14f,-464.13f},
            new float[]{801.74f,-455.04f,802.03f,-458,805.33f,-461.83f},
            new float[]{649.86f,-447.65f,651.74f,-449.94f,652.94f,-450.94f,650.44f,-462.14f,643.79f,-468.84f},
            new float[]{631.50f,-456.23f,629.41f,-458.42f,626.71f,-460.72f,619.42f,-459.27f},
            new float[]{602.53f,-427.35f,600.49f,-429.59f,595.68f,-434.94f},
            new float[]{611.08f,-408.24f,608.78f,-406.44f,603.58f,-404.44f},
            new float[]{604.73f,-298.66f,601.74f,-298.99f,587.25f,-292.63f},
            new float[]{605.20f,-301.52f,602.30f,-302.07f,596.73f,-299.55f},
            new float[]{582.93f,-186.70f,580.17f,-187.92f,574.57f,-190.32f,573.09f,-187.13f},
            new float[]{553.33f,-133.31f,550.52f,-134.45f,550.38f,-140.34f},
            new float[]{545.79f,-103.24f,543.13f,-104.45f,537.87f,-107.12f},
            new float[]{735.86f,-455.82f,737.79f,-457.82f,738.99f,-461.22f,739.51f,-463.41f},
            new float[]{1233.90f,-455.20f,1233.95f,-458.22f,1232.73f,-465.86f},
            new float[]{1383.15f,-388.67f,1386.08f,-388.03f,1391.38f,-386.83f,1392,-385.83f},
            new float[]{1364.34f,-305.57f,1367.44f,-304.84f,1373.18f,-303.48f},
            new float[]{1362.96f,-299.69f,1366.02f,-298.97f,1371.43f,-297.54f},
            new float[]{1353.27f,-286.90f,1355.80f,-285.23f,1356.70f,-284.63f,1368.10f,-262.63f,1369.10f,-231.17f},
            new float[]{1153.98f,-458.48f,1154.80f,-461.36f,1155.84f,-467.17f},
            new float[]{652.20f,-445.73f,654.13f,-448.09f,656.43f,-450.49f,654.63f,-458.09f,656.53f,-462.74f},
            new float[]{597.62f,-219.88f,594.89f,-221.09f,590.63f,-227.50f},
            new float[]{-254.06f,-237.53f,-253.63f,-240.95f,-252.53f,-242.75f,-279.41f,-262.13f},
            new float[]{-243.35f,-229.80f,-241.59f,-232.24f,-238.40f,-236.89f},
            new float[]{-118.36f,-142.82f,-116.69f,-145.24f,-115.95f,-146.41f},
            new float[]{-460.56f,421.76f,-457.53f,421.47f,-446.03f,423.07f,-403.76f,434.91f},
            new float[]{-461.44f,423.94f,-458.55f,425.23f,-453.39f,426.87f},
            new float[]{-492.12f,417.25f,-493.13f,420.08f,-495.59f,425.45f},
            new float[]{-534.93f,394.68f,-536.91f,397.17f,-538.11f,399.17f,-541.81f,410.77f,-542.16f,416.71f},
            new float[]{-586.11f,385.63f,-583.42f,386.66f,-581.92f,387.46f,-581.72f,389.26f,-581.55f,391.64f},
            new float[]{-598.53f,393.44f,-599.11f,396.35f,-600.58f,405.50f},
            new float[]{-601.40f,392.87f,-601.98f,395.79f,-602.38f,397.39f,-604.14f,399.09f},
            new float[]{-606.84f,388.69f,-609.38f,390.52f,-611.98f,392.72f,-614.45f,393.10f},
            new float[]{-608.76f,386.02f,-611.41f,387.93f,-613.41f,389.03f,-615.73f,388.56f},
            new float[]{-618.29f,330.59f,-621.37f,331.12f,-626.30f,329.93f},
            new float[]{-628.52f,270.15f,-631.61f,270.67f,-635.74f,271.15f},
            new float[]{-633.58f,240.25f,-636.63f,240.77f,-642.27f,239.08f},
            new float[]{-638.59f,210.72f,-641.60f,211.23f,-646.59f,208.07f},
            new float[]{-647.34f,159.01f,-650.31f,159.51f,-655.66f,158.34f},
            new float[]{-657.92f,96.01f,-660.89f,96.51f,-665.79f,97.12f},
            new float[]{-666,47.93f,-669.04f,48.44f,-674.69f,47.18f},
            new float[]{-675.68f,-9.64f,-678.65f,-9.14f,-682.15f,-8.64f,-684.10f,-8.41f},
            new float[]{-682.32f,-49.14f,-685.30f,-48.64f,-688.70f,-47.64f,-691.04f,-47.37f},
            new float[]{-687.26f,-78.54f,-690.23f,-78.04f,-693.63f,-77.64f,-696,-78.35f},
            new float[]{-691.29f,-102.52f,-694.27f,-102.22f,-697.67f,-101.72f,-699.92f,-102.73f},
            new float[]{-685.85f,-116.82f,-687.15f,-119.56f,-688.15f,-121.26f,-688.91f,-122.66f},
            new float[]{-667.87f,-107.51f,-664.96f,-108.20f,-662.76f,-110.60f,-662.84f,-111.61f},
            new float[]{-703.93f,-323.80f,-702.74f,-320.11f,-706.68f,-317.78f},
            new float[]{-752.85f,-342.11f,-753.85f,-339.44f,-756.36f,-335.70f},
            new float[]{-791.43f,-356.54f,-792.50f,-353.67f,-794.18f,-348.01f},
            new float[]{-813.81f,-364.92f,-814.88f,-362.05f,-818.49f,-357.87f},
            new float[]{-831.30f,-374.31f,-833.56f,-371.91f,-836.75f,-368.79f},
            new float[]{-828.66f,-380.47f,-829.75f,-384.05f,-829.25f,-385.95f,-840.96f,-390.01f},
            new float[]{-811.48f,-377.31f,-810.48f,-379.96f,-809.78f,-381.26f,-806.99f,-383.20f},
            new float[]{-778.62f,-364.98f,-777.58f,-367.73f,-777.18f,-369.13f,-780.78f,-370.53f,-780.50f,-371.04f},
            new float[]{-751.58f,-354.83f,-750.52f,-357.66f,-750.02f,-358.66f,-745.26f,-359.16f},
            new float[]{-717.52f,-342.05f,-716.46f,-344.87f,-715.86f,-346.67f,-711.86f,-346.61f},
            new float[]{-540.57f,-207.05f,-543.11f,-205.31f,-546.65f,-202.49f},
            new float[]{-563.69f,-240.83f,-566.18f,-239.12f,-569.92f,-236.84f},
            new float[]{-590.15f,-279.48f,-592.70f,-277.73f,-597.99f,-275.12f},
            new float[]{-627.08f,-295.18f,-628.18f,-292.23f,-630.49f,-288.03f},
            new float[]{-665.73f,-309.59f,-666.74f,-306.88f,-670.72f,-302.52f},
            new float[]{-578.37f,-375.09f,-575.29f,-375.12f,-567.84f,-375.19f},
            new float[]{-577.89f,-310.29f,-574.88f,-310.31f,-572.18f,-310.41f,-570.66f,-324.48f},
            new float[]{-570.29f,-280.53f,-567.93f,-282.03f,-563.91f,-286.35f},
            new float[]{-564.71f,-271.89f,-562.28f,-273.58f,-556.08f,-277.78f,-551.02f,-270.64f},
            new float[]{-532.21f,-222.03f,-529.78f,-223.69f,-528.38f,-224.69f,-531.19f,-228.69f},
            new float[]{-588.94f,-406.96f,-591.96f,-404.95f,-594.36f,-404.95f,-600.59f,-400.02f},
            new float[]{-591.91f,-416.10f,-594.86f,-416.11f,-598.16f,-416.31f,-598.12f,-413.72f},
            new float[]{-591.81f,-443.34f,-594.64f,-443.35f,-598.73f,-442.82f},
            new float[]{-591.72f,-468.90f,-594.48f,-468.91f,-596.08f,-468.91f,-599.26f,-470.50f},
            new float[]{-591.57f,-510.14f,-594.24f,-510.15f,-600.03f,-510.25f},
            new float[]{-591.52f,-522.42f,-594.20f,-522.43f,-598.60f,-522.53f,-598.40f,-536.93f,-626,-536.93f},
            new float[]{-591.45f,-541.30f,-594.41f,-541.91f,-595.91f,-542.11f,-605.46f,-549.18f},
            new float[]{-590.52f,-541.29f,-590.46f,-544.40f,-590.46f,-552.60f,-591.33f,-552.61f},
            new float[]{-586.30f,-541.20f,-586.24f,-544.30f,-586.04f,-550.10f,-585.39f,-551.38f},
            new float[]{-576.99f,-541.02f,-576.93f,-544.07f},
            new float[]{-577.21f,-516.44f,-574.22f,-516.41f,-570.92f,-516.41f,-570.99f,-534.22f},
            new float[]{-577.28f,-509.16f,-574.29f,-509.13f,-568.39f,-509.06f},
            new float[]{-577.50f,-486.06f,-574.51f,-486.03f,-569.81f,-486.13f,-568.47f,-485.87f},
            new float[]{-577.66f,-469.43f,-574.68f,-469.40f,-569.98f,-469.40f,-568.79f,-469.26f},
            new float[]{-577.79f,-456.66f,-574.79f,-456.63f,-566.39f,-456.83f,-566.56f,-439.08f},
            new float[]{-578.41f,-391.99f,-575.45f,-390.28f,-569.55f,-390.20f},
            new float[]{-357.22f,-540.12f,-357.23f,-543.14f,-357.13f,-545.04f,-367.09f,-560.56f},
            new float[]{-346.79f,-540.17f,-346.80f,-543.18f,-342.62f,-558.34f},
            new float[]{-343.89f,-540.18f,-342.13f,-543.21f,-341.93f,-544.21f,-321.23f,-569.61f,-320.23f,-570.71f,-317,-572.53f},
            new float[]{-343.89f,-540.18f,-340.90f,-541,-340,-542.70f,-331.95f,-551.08f},
            new float[]{-343.94f,-538.35f,-340.94f,-538.35f,-329.36f,-547.95f},
            new float[]{-343.95f,-513.17f,-340.93f,-513.16f,-339.33f,-513.06f,-339.09f,-528.39f},
            new float[]{-359.78f,-501.24f,-362.75f,-501.26f,-365.05f,-501.36f,-366.25f,-501.36f,-367.51f,-502.72f},
            new float[]{-343.99f,-478.12f,-340.98f,-478.12f,-329.50f,-477.97f},
            new float[]{-344.01f,-456.63f,-341.04f,-456.61f,-321.41f,-456.68f},
            new float[]{-344.04f,-450.56f,-341.07f,-450.54f,-336.27f,-452.34f,-334.22f,-445.47f},
            new float[]{-359.74f,-443.20f,-362.66f,-443.21f,-370.16f,-443.31f,-370.11f,-450.80f},
            new float[]{-359.84f,-410.69f,-362.94f,-410.70f,-370.74f,-410.92f},
            new float[]{-359.92f,-386.18f,-362.93f,-386.19f,-365.53f,-386.39f,-368.18f,-387.55f},
            new float[]{-344.30f,-375.87f,-341.30f,-375.86f,-335.90f,-375.77f},
            new float[]{-360.03f,-351.93f,-362.93f,-351.95f,-364.63f,-351.85f,-364.56f,-338.69f},
            new float[]{-344.35f,-333.28f,-341.35f,-333.27f,-335.77f,-331.34f},
            new float[]{-360.28f,-321.17f,-363.28f,-321.20f,-364.88f,-321.30f,-364.58f,-310.20f,-408.55f,-285.10f},
            new float[]{-344.38f,-314.35f,-341.37f,-314.35f,-340.27f,-314.25f,-339.97f,-309.35f,-329.53f,-302.33f},
            new float[]{-344.29f,-384.84f,-341.28f,-384.83f,-337.98f,-384.93f,-333.86f,-388.79f},
            new float[]{-359.60f,-540.11f,-362.61f,-542.13f,-366.16f,-542.04f},
            new float[]{-128.11f,-416.63f,-131.06f,-416.63f,-134.56f,-418.89f},
            new float[]{-128.20f,-456.28f,-130.98f,-456.28f,-133.08f,-456.28f,-135.32f,-458.22f},
            new float[]{-128.30f,-499.90f,-131.10f,-499.92f,-132.70f,-500.22f,-135.42f,-501.98f},
            new float[]{-109.07f,-428,-106.01f,-429.32f,-104.51f,-429.32f,-103.03f,-426.39f},
            new float[]{-110.66f,-476.32f,-107.59f,-476.30f,-102.40f,-473.55f},
            new float[]{-108.38f,-494.91f,-105.39f,-496.54f,-100.58f,-496.19f},
            new float[]{-83.59f,-555.55f,-83.34f,-558.58f,-82.94f,-559.58f,-64.46f,-577.98f},
            new float[]{-89.71f,-560.77f,-86.71f,-560.77f,-54.62f,-592.28f},
            new float[]{-105.38f,-564.29f,-103.92f,-566.91f,-100.32f,-569},
            new float[]{-127.87f,-562.35f,-130.84f,-562.37f,-132.64f,-563.07f,-135.81f,-565.45f},
            new float[]{-128.06f,-534.07f,-131.07f,-534.09f,-136.65f,-534},
            new float[]{-158.87f,-246.81f,-161.43f,-248.57f,-163.99f,-250.28f},
            new float[]{-120.60f,-264.18f,-118.12f,-262.46f,-118.06f,-258.13f},
            new float[]{-153.46f,-216.71f,-150.98f,-215,-149.88f,-214.30f,-147.52f,-210.35f},
            new float[]{-34.99f,-325.87f,-36.30f,-328.56f,-35.90f,-334.45f},
            new float[]{21.43f,-346.92f,20.41f,-349.65f,21.27f,-354.10f},
            new float[]{63.08f,-362.47f,62.11f,-365.05f,61.65f,-369.08f},
            new float[]{129.91f,-390.12f,127.09f,-390.61f,122.43f,-394.22f},
            new float[]{145.83f,-447.26f,144.79f,-450.05f,143.07f,-454.76f},
            new float[]{155.55f,-439.03f,158.31f,-440.03f,164.81f,-442.06f},
            new float[]{195.25f,-411.64f,194.11f,-414.46f,189.91f,-429.06f,184.54f,-433.32f},
            new float[]{204.37f,-407.15f,207.24f,-408.21f,229.34f,-416.41f,244.78f,-413.12f},
            new float[]{166.26f,-380.43f,167.26f,-377.72f,167.46f,-376.62f,165.46f,-372.27f},
            new float[]{124.09f,-364.87f,125.10f,-362.12f,122.78f,-356.69f},
            new float[]{59.49f,-341.04f,60.45f,-338.43f,56.58f,-332.10f},
            new float[]{-607.12f,-115.45f,-609.81f,-117.16f,-616.91f,-127.21f},
            new float[]{-437.99f,-233.19f,-439.53f,-235.39f,-447.43f,-246.19f,-441.83f,-250.16f},
            new float[]{-418.96f,-246.51f,-419.83f,-249.35f,-436.99f,-274.43f},
            new float[]{204.19f,55.74f,207.19f,55.12f,208.99f,55.12f,212.07f,52.60f},
            new float[]{178.55f,55.55f,178.57f,52.66f,178.57f,51.46f,181.84f,49.01f},
            new float[]{147.18f,55.31f,147.20f,52.40f,147.30f,51.40f,150.77f,49},
            new float[]{116.38f,55.08f,116.40f,52.12f,116.50f,51.02f,119.11f,48.73f},
            new float[]{89.63f,54.89f,89.65f,51.88f,89.75f,50.88f,92.25f,49.68f},
            new float[]{238.32f,70.05f,241.38f,70.05f,247.13f,70.14f},
            new float[]{176.78f,70.85f,176.79f,73.87f,177.19f,79.67f},
            new float[]{218.07f,70.67f,218.09f,73.72f,218.09f,75.82f,215.86f,77.34f},
            new float[]{-0.48f,-82.81f,-1.49f,-85.60f,-2.39f,-87.80f,-1.47f,-91.20f},
            new float[]{32.12f,-94.82f,31.06f,-97.70f,29.86f,-101.40f,30.95f,-103.09f},
            new float[]{82.09f,-113.24f,81.02f,-116.02f,78.39f,-123.77f},
            new float[]{100.16f,-120.18f,99.10f,-122.95f,98.20f,-125.45f,98.73f,-127.60f},
            new float[]{124.94f,-129.28f,124.01f,-132.12f,126.73f,-137.36f},
            new float[]{167.24f,-132.65f,167.26f,-135.75f,167.26f,-137.55f,168.14f,-142.31f},
            new float[]{177.94f,-132.59f,177.96f,-135.62f,178.16f,-137.42f,186.74f,-156.12f},
            new float[]{185.78f,-132.55f,185.79f,-135.52f,185.89f,-137.52f,221.29f,-165.92f,222.52f,-169.34f},
            new float[]{198.65f,-112.34f,200.04f,-109.28f,200.34f,-108.08f,212.64f,-108.08f,212.58f,-107.47f},
            new float[]{176.15f,-112.74f,176.16f,-109.77f,172.63f,-105.05f},
            new float[]{127.54f,-107.97f,128.47f,-105.37f,128.67f,-104.17f,126.46f,-101.09f},
            new float[]{81.27f,-91.11f,82.32f,-88.30f,81.02f,-82.54f},
            new float[]{40.66f,-76.03f,41.68f,-73.23f,38.52f,-68.25f},
            new float[]{198.74f,-120.73f,201.77f,-120.69f,248.27f,-120.49f,248.17f,-119.49f,247.32f,-118.41f},
            new float[]{194.66f,-132.50f,194.68f,-135.59f,194.78f,-137.39f,202.43f,-142.27f},
            new float[]{53.62f,-80.88f,54.66f,-78.05f,55.26f,-76.45f,58.08f,-77.57f},
            new float[]{-128.28f,-303.89f,-131.23f,-303.90f,-134.63f,-303.50f,-135.97f,-303.36f},
            new float[]{-128.08f,-345.46f,-131.11f,-345.47f,-134.41f,-345.67f,-136.26f,-345.55f},
            new float[]{-128.02f,-372.03f,-131.01f,-374.03f,-133.21f,-375.03f,-135.22f,-376.22f},
            new float[]{-42.11f,-303.60f,-41.09f,-300.84f,-38.56f,-297.91f},
            new float[]{-70.58f,-293.13f,-69.55f,-290.35f,-71.22f,-286.24f}
        };
        static readonly float[][] Arms={
            new float[]{-942.03f,-128.89f,-923.62f,-133.81f},
            new float[]{-938.71f,-98.31f,-927.32f,-87.09f},
            new float[]{-929.18f,-43.60f,-917.84f,-31.83f,-917.44f,-29.93f},
            new float[]{-920.89f,11.04f,-912.91f,19.40f},
            new float[]{-911.35f,50.63f,-911.05f,50.57f,-900.95f,70.27f},
            new float[]{-900.29f,128.74f,-887.91f,138.41f},
            new float[]{-892.93f,181.51f,-885.76f,190.44f},
            new float[]{-882.65f,235.63f,-872.12f,245.33f},
            new float[]{-874.60f,282.15f,-861.81f,289.19f},
            new float[]{-869.09f,309.72f,-856.22f,322.08f,-856.22f,324.68f},
            new float[]{-869.59f,338.66f,-851.63f,355.85f,-852.73f,358.25f},
            new float[]{-883.02f,353.72f,-876.59f,375.92f,-878.39f,379.92f},
            new float[]{-906.41f,329.89f,-903.44f,344.54f,-905.54f,347.04f},
            new float[]{-911.16f,315.73f,-923.12f,325.77f,-924.92f,324.47f},
            new float[]{-916.64f,288.05f,-922.92f,289.43f,-936.62f,286.93f},
            new float[]{-922.11f,248.67f,-935.95f,251.36f,-937.05f,248.86f},
            new float[]{-928.13f,214.71f,-944.34f,202},
            new float[]{-962.50f,176.07f,-963.60f,176.63f,-989.80f,178.53f},
            new float[]{-955.54f,166.46f,-969.66f,170.12f},
            new float[]{-967.28f,129.74f,-977.74f,131.87f,-993.84f,136.77f},
            new float[]{-966.02f,111.38f,-966.86f,111.61f,-983.46f,112.21f,-985.06f,110.21f},
            new float[]{-983.88f,45.61f,-995.04f,48.68f,-1010.74f,51.38f},
            new float[]{-977.98f,40.31f,-978.76f,40.46f,-998.56f,42.36f},
            new float[]{-992.95f,-21.66f,-1001.66f,-17.48f,-1019.26f,-14.58f},
            new float[]{-967.27f,-38.18f,-967.17f,-37.38f,-968.77f,-37.08f,-982.47f,-32.18f,-1000.87f,-29.48f},
            new float[]{-967.27f,-38.18f,-972.77f,-65.48f,-992.07f,-62.18f,-993.17f,-67.78f,-1025.87f,-62.28f,-1044.97f,-70.58f},
            new float[]{-1096.59f,-70.46f,-1102.25f,-69.49f,-1101.65f,-65.29f,-1102.75f,-65.09f,-1117.85f,-71.49f},
            new float[]{1416.57f,-449.24f,1418.24f,-450.59f,1437.14f,-467.49f},
            new float[]{1412.69f,-432.93f,1439.14f,-425.39f},
            new float[]{1405.29f,-396.26f,1407.58f,-397.78f,1408.68f,-396.38f,1428.38f,-384.58f},
            new float[]{1380.62f,-460.83f,1380.64f,-463.61f,1396.34f,-482.71f},
            new float[]{1373.83f,-463.43f,1373.94f,-471.44f,1386.74f,-486.14f},
            new float[]{1321.66f,-463.74f,1321.59f,-467.05f,1327.39f,-485.95f},
            new float[]{516.96f,-60.85f,514.39f,-54.89f,510.89f,-56.39f,510.99f,-73.59f},
            new float[]{527.22f,-93.95f,524.66f,-87.66f,522.06f,-88.66f,506.86f,-98.16f},
            new float[]{504.52f,-17.75f,502.11f,-12.44f,496.91f,-14.44f,496.81f,-30.54f},
            new float[]{483.61f,18.16f,476.30f,12.77f,477,-5.63f},
            new float[]{1161.10f,-464.32f,1164.92f,-481.48f},
            new float[]{1085.46f,-459.08f,1087.46f,-459.11f,1087.56f,-459.81f,1087.66f,-460.91f,1087.96f,-482.31f},
            new float[]{1252.02f,-462.18f,1253.89f,-476.92f},
            new float[]{1019.95f,-460.91f,1031.34f,-470.97f},
            new float[]{954.63f,-462.96f,960.63f,-479.81f},
            new float[]{890.14f,-464.13f,894.14f,-487.61f},
            new float[]{805.33f,-461.83f,817.03f,-475.40f},
            new float[]{643.79f,-468.84f,637.64f,-475.04f,638.04f,-476.14f,635.44f,-493.54f},
            new float[]{619.42f,-459.27f,612.21f,-457.82f,612.11f,-458.42f,601.81f,-475.02f},
            new float[]{595.68f,-434.94f,577.29f,-455.39f},
            new float[]{603.58f,-404.44f,585.18f,-397.34f},
            new float[]{587.25f,-292.63f,585.34f,-291.79f,560.34f,-296.39f},
            new float[]{596.73f,-299.55f,591.90f,-297.37f,576,-312.87f},
            new float[]{573.09f,-187.13f,570.77f,-182.12f,567.37f,-183.52f,565.47f,-201.72f},
            new float[]{550.38f,-140.34f,549.72f,-167.05f},
            new float[]{537.87f,-107.12f,536.63f,-107.75f,530.43f,-131.75f},
            new float[]{739.51f,-463.41f,744.29f,-483.62f},
            new float[]{1232.73f,-465.86f,1232.25f,-468.92f,1232.05f,-493.32f},
            new float[]{1392,-385.83f,1403.88f,-366.93f},
            new float[]{1373.18f,-303.48f,1375.04f,-303.04f,1396.64f,-305.74f},
            new float[]{1371.43f,-297.54f,1373.22f,-297.07f,1388.12f,-286.97f},
            new float[]{1369.10f,-231.17f,1369.20f,-228.03f,1370.20f,-228.03f,1371.40f,-228.13f,1390.90f,-217.63f},
            new float[]{1155.84f,-467.17f,1156.60f,-471.46f,1147.10f,-488.46f},
            new float[]{656.53f,-462.74f,666.93f,-488.19f},
            new float[]{590.63f,-227.50f,575.39f,-250.39f},
            new float[]{-279.41f,-262.13f,-280.83f,-263.15f,-276.23f,-270.05f,-275.39f,-271.25f,-261.29f,-280.25f},
            new float[]{-238.40f,-236.89f,-236.79f,-239.24f,-219.79f,-237.04f},
            new float[]{-115.95f,-146.41f,-113.29f,-150.54f},
            new float[]{-403.76f,434.91f,-404.66f,438.71f,-405.16f,439.71f,-420.66f,441.31f,-423.06f,441.61f},
            new float[]{-403.76f,434.91f,-376.78f,442.64f},
            new float[]{-453.39f,426.87f,-452.25f,427.23f,-452.55f,428.23f,-453.15f,429.63f,-462.85f,441.63f},
            new float[]{-495.59f,425.45f,-503.13f,441.88f,-506.23f,441.88f},
            new float[]{-542.16f,416.71f,-543.61f,441.07f,-546.71f,440.97f},
            new float[]{-581.55f,391.64f,-581.23f,396.31f,-579.73f,416.61f},
            new float[]{-600.58f,405.50f,-601.41f,410.65f,-619.71f,423.35f},
            new float[]{-604.14f,399.09f,-614.58f,409.19f},
            new float[]{-614.45f,393.10f,-626.28f,394.92f,-638.58f,396.62f},
            new float[]{-615.73f,388.56f,-631.91f,385.33f},
            new float[]{-626.30f,329.93f,-643.77f,325.72f},
            new float[]{-635.74f,271.15f,-650.41f,272.87f},
            new float[]{-642.27f,239.08f,-662.23f,233.07f},
            new float[]{-646.59f,208.07f,-665.80f,195.93f},
            new float[]{-655.66f,158.34f,-674.61f,154.21f},
            new float[]{-665.79f,97.12f,-683.19f,99.31f},
            new float[]{-674.69f,47.18f,-694.74f,42.74f},
            new float[]{-684.10f,-8.41f,-703.45f,-6.14f},
            new float[]{-691.04f,-47.37f,-712.90f,-44.84f},
            new float[]{-696,-78.35f,-717.13f,-84.74f},
            new float[]{-699.92f,-102.73f,-719.77f,-111.62f},
            new float[]{-688.91f,-122.66f,-694.95f,-133.76f},
            new float[]{-662.84f,-111.61f,-663.96f,-126.70f},
            new float[]{-706.68f,-317.78f,-720.64f,-309.51f},
            new float[]{-756.36f,-335.70f,-765.25f,-322.44f},
            new float[]{-794.18f,-348.01f,-801,-324.97f},
            new float[]{-818.49f,-357.87f,-831.28f,-343.05f},
            new float[]{-836.75f,-368.79f,-848.06f,-357.71f},
            new float[]{-840.96f,-390.01f,-843.95f,-391.05f,-843.65f,-391.95f,-832.95f,-412.75f},
            new float[]{-806.99f,-383.20f,-792.78f,-393.06f},
            new float[]{-780.50f,-371.04f,-780.28f,-371.43f,-760.58f,-379.63f},
            new float[]{-745.26f,-359.16f,-720.52f,-361.76f},
            new float[]{-711.86f,-346.61f,-688.96f,-346.27f},
            new float[]{-546.65f,-202.49f,-559.21f,-192.51f},
            new float[]{-569.92f,-236.84f,-583.18f,-228.72f},
            new float[]{-597.99f,-275.12f,-619.50f,-264.53f},
            new float[]{-630.49f,-288.03f,-638.68f,-273.13f},
            new float[]{-670.72f,-302.52f,-687.44f,-284.18f},
            new float[]{-567.84f,-375.19f,-565.69f,-375.22f,-564.19f,-375.12f,-544.89f,-361.12f},
            new float[]{-570.66f,-324.48f,-570.18f,-328.91f,-568.88f,-328.71f,-547.18f,-327.61f},
            new float[]{-563.91f,-286.35f,-560.83f,-289.63f,-542.63f,-290.43f},
            new float[]{-551.02f,-270.64f,-545.38f,-262.68f,-530.58f,-252.88f},
            new float[]{-531.19f,-228.69f,-534.28f,-233.09f,-533.38f,-233.69f,-513.88f,-225.79f},
            new float[]{-600.59f,-400.02f,-603.96f,-397.35f,-605.26f,-396.45f,-626.16f,-390.95f},
            new float[]{-598.12f,-413.72f,-598.06f,-408.61f,-599.26f,-408.61f,-618.26f,-409.51f},
            new float[]{-598.73f,-442.82f,-613.24f,-440.95f},
            new float[]{-599.26f,-470.50f,-615.58f,-478.71f},
            new float[]{-600.03f,-510.25f,-600.34f,-510.25f,-622.84f,-517.35f},
            new float[]{-626,-536.93f,-626.01f,-552.75f,-626.81f,-552.85f,-651.71f,-560.15f},
            new float[]{-626,-536.93f,-626.91f,-537.15f,-654.11f,-537.55f},
            new float[]{-605.46f,-549.18f,-609.01f,-551.81f,-624.51f,-568.91f},
            new float[]{-591.33f,-552.61f,-598.16f,-552.70f,-602.06f,-573},
            new float[]{-585.39f,-551.38f,-572.94f,-575.80f},
            new float[]{-576.93f,-544.07f,-576.73f,-550.37f,-539.23f,-583.37f,-536.13f,-581.77f},
            new float[]{-576.93f,-544.07f,-576.36f,-546.78f,-552.56f,-566.08f,-544.96f,-558.78f},
            new float[]{-570.99f,-534.22f,-571.02f,-540.21f,-569.82f,-540.31f,-550.12f,-535.41f},
            new float[]{-568.39f,-509.06f,-565.59f,-509.03f,-543.59f,-509.33f},
            new float[]{-568.47f,-485.87f,-542.91f,-480.83f},
            new float[]{-568.79f,-469.26f,-568.28f,-469.20f,-543.88f,-458.90f},
            new float[]{-566.56f,-439.08f,-566.59f,-435.03f,-543.59f,-430.43f},
            new float[]{-569.55f,-390.20f,-567.95f,-390.18f,-566.45f,-390.28f,-544.95f,-391.98f},
            new float[]{-367.09f,-560.56f,-370.73f,-566.24f,-371.73f,-567.74f,-379.23f,-585.14f},
            new float[]{-342.62f,-558.34f,-340.10f,-567.48f,-339.80f,-568.78f,-351.40f,-580.78f},
            new float[]{-317,-572.53f,-293.03f,-586.01f},
            new float[]{-331.95f,-551.08f,-327.90f,-555.30f,-327.10f,-556.10f,-307.10f,-560.70f},
            new float[]{-329.36f,-547.95f,-323.44f,-552.85f,-322.34f,-553.45f,-305.74f,-545.15f},
            new float[]{-339.09f,-528.39f,-339.03f,-531.66f,-337.93f,-531.66f,-336.63f,-531.66f,-323.73f,-514.06f},
            new float[]{-367.51f,-502.72f,-380.45f,-516.66f},
            new float[]{-329.50f,-477.97f,-325.58f,-477.92f,-306.98f,-463.42f},
            new float[]{-321.41f,-456.68f,-313.04f,-456.71f,-313.14f,-455.41f,-308.84f,-438.11f},
            new float[]{-334.22f,-445.47f,-332.17f,-438.54f,-331.67f,-437.14f,-322.87f,-420.54f},
            new float[]{-370.11f,-450.80f,-370.06f,-459.71f,-370.06f,-460.91f,-380.76f,-474.61f},
            new float[]{-370.74f,-410.92f,-373.64f,-411,-374.34f,-411,-382.94f,-433.30f},
            new float[]{-368.18f,-387.55f,-386.03f,-395.39f},
            new float[]{-335.90f,-375.77f,-335.60f,-375.76f,-321.90f,-362.86f},
            new float[]{-364.56f,-338.69f,-364.53f,-334.05f,-365.93f,-333.95f,-367.33f,-333.95f,-383.33f,-346.05f},
            new float[]{-335.77f,-331.34f,-318.05f,-325.17f,-316.65f,-322.47f},
            new float[]{-408.55f,-285.10f,-415.38f,-281.20f,-415.98f,-282.40f,-407.48f,-298.60f},
            new float[]{-329.53f,-302.33f,-321.97f,-297.25f,-320.97f,-296.55f,-304.57f,-301.65f},
            new float[]{-333.86f,-388.79f,-328.68f,-393.63f,-326.68f,-393.83f,-310.58f,-384.93f},
            new float[]{-366.16f,-542.04f,-366.41f,-542.03f,-376.51f,-549.13f},
            new float[]{-134.56f,-418.89f,-146.96f,-426.93f},
            new float[]{-135.32f,-458.22f,-148.88f,-469.98f},
            new float[]{-135.42f,-501.98f,-149.90f,-511.32f},
            new float[]{-103.03f,-426.39f,-95.41f,-411.22f},
            new float[]{-102.40f,-473.55f,-83.99f,-463.80f},
            new float[]{-100.58f,-496.19f,-83.49f,-494.94f},
            new float[]{-64.46f,-577.98f,-59.64f,-582.78f,-58.74f,-581.68f,-57.84f,-580.88f,-64.74f,-564.18f},
            new float[]{-54.62f,-592.28f,-48.11f,-598.67f,-29.91f,-596.07f},
            new float[]{-100.32f,-569,-87.52f,-576.41f},
            new float[]{-135.81f,-565.45f,-153.54f,-578.77f},
            new float[]{-136.65f,-534,-137.17f,-533.99f,-138.57f,-533.99f,-145.37f,-550.49f},
            new float[]{-163.99f,-250.28f,-165.89f,-251.68f,-158.19f,-262.98f},
            new float[]{-163.99f,-250.28f,-171.39f,-239.58f,-172.89f,-240.48f,-173.59f,-240.98f,-172.59f,-255.48f},
            new float[]{-118.06f,-258.13f,-117.82f,-242.76f},
            new float[]{-147.52f,-210.35f,-135.58f,-190.40f},
            new float[]{-35.90f,-334.45f,-34.50f,-355.46f},
            new float[]{21.27f,-354.10f,24.31f,-369.85f},
            new float[]{61.65f,-369.08f,60.01f,-383.35f},
            new float[]{122.43f,-394.22f,118.69f,-397.11f,103.99f,-413.71f},
            new float[]{143.07f,-454.76f,142.19f,-457.15f,139.39f,-472.15f},
            new float[]{164.81f,-442.06f,170.51f,-443.83f,184.11f,-460.53f},
            new float[]{184.54f,-433.32f,181.11f,-436.06f,181.91f,-437.06f,202.41f,-444.56f},
            new float[]{244.78f,-413.12f,246.24f,-412.81f,245.84f,-411.61f,233.24f,-390.31f},
            new float[]{165.46f,-372.27f,156.46f,-352.72f},
            new float[]{122.78f,-356.69f,112.50f,-332.62f},
            new float[]{56.58f,-332.10f,42.25f,-308.63f},
            new float[]{-616.91f,-127.21f,-618.71f,-129.76f,-614.01f,-133.06f,-600.01f,-145.36f},
            new float[]{-441.83f,-250.16f,-437.13f,-253.49f,-437.53f,-254.19f,-452.13f,-263.69f,-450.13f,-266.59f},
            new float[]{-436.99f,-274.43f,-438.03f,-275.95f,-441.23f,-273.45f,-442.23f,-272.85f,-454.93f,-288.85f},
            new float[]{212.07f,52.60f,227.89f,39.62f},
            new float[]{181.84f,49.01f,196.87f,37.76f},
            new float[]{150.77f,49,166,38.50f},
            new float[]{119.11f,48.73f,131.30f,38.02f},
            new float[]{92.25f,49.68f,104.35f,43.88f},
            new float[]{247.13f,70.14f,247.98f,70.15f,247.98f,71.05f,247.88f,73.05f,238.78f,86.95f},
            new float[]{177.19f,79.75f,177.19f,80.87f,165.89f,98.77f},
            new float[]{215.86f,77.34f,201.79f,86.92f},
            new float[]{-1.47f,-91.20f,5.21f,-116.10f},
            new float[]{30.95f,-103.09f,44.76f,-124.60f},
            new float[]{78.39f,-123.77f,77.32f,-126.92f,70.82f,-127.92f,70.92f,-129.02f,82.12f,-141.12f},
            new float[]{98.73f,-127.60f,102.90f,-144.35f},
            new float[]{126.73f,-137.36f,136.91f,-156.92f},
            new float[]{168.14f,-142.31f,173.16f,-169.35f},
            new float[]{186.74f,-156.12f,187.76f,-158.32f,201.76f,-179.12f},
            new float[]{222.52f,-169.34f,231.79f,-195.22f},
            new float[]{212.58f,-107.47f,212.54f,-107.08f,198.34f,-83.98f},
            new float[]{172.63f,-105.05f,158.56f,-86.27f},
            new float[]{126.46f,-101.09f,116.07f,-86.67f},
            new float[]{81.02f,-82.54f,76.12f,-60.70f},
            new float[]{38.52f,-68.25f,25.28f,-47.33f},
            new float[]{247.32f,-118.41f,231.07f,-97.79f},
            new float[]{202.43f,-142.27f,204.98f,-143.89f,228.88f,-149.19f},
            new float[]{58.08f,-77.57f,63.56f,-79.75f,63.96f,-78.75f,55.76f,-73.35f},
            new float[]{-135.97f,-303.36f,-152.83f,-301.70f},
            new float[]{-136.26f,-345.55f,-154.51f,-344.37f},
            new float[]{-135.22f,-376.22f,-149.71f,-384.83f},
            new float[]{-38.56f,-297.91f,-29.59f,-287.54f},
            new float[]{-71.22f,-286.24f,-77.15f,-271.65f}
        };
        static readonly Plan[] Plans={
            new Plan(new float[]{-656.34f,-4.65f,-616.44f,235.45f,-572.94f,228.55f,-611.84f,-1.65f,-613.34f,-15.55f,-633.94f,-12.05f,-635.94f,-24.45f,-636.44f,-31.95f,-636.14f,-43.95f,-635.44f,-48.55f,-642.64f,-47.75f,-663.94f,-43.75f},new int[]{24},new int[]{3,1,2,3,4,5,8,9,10,6,0,5,1,3,0,7,8,10,0,3,5,11,7,10,0,6,11,7,11,6}),
            new Plan(new float[]{-694.28f,-102.25f,-658.18f,112.55f,-676.68f,115.35f,-674.98f,126.05f,-656.38f,123.05f,-655.98f,125.55f,-663.38f,126.75f,-662.28f,133.55f,-654.88f,132.45f,-611.78f,386.95f,-608.48f,391.55f,-603.28f,395.55f,-597.78f,396.65f,-592.88f,395.85f,-588.58f,393.55f,-585.78f,390.85f,-583.78f,387.95f,-582.98f,385.85f,-582.98f,379.75f,-548.18f,374.15f,-542.98f,380.85f,-548.38f,385.65f,-537.78f,396.25f,-528.48f,403.65f,-517.28f,410.45f,-503.28f,416.45f,-468.28f,428.95f,-465.48f,429.15f,-462.58f,428.65f,-459.18f,426.25f,-457.48f,422.45f,-457.78f,419.25f,-459.28f,416.25f,-462.18f,414.05f,-489.68f,404.55f,-490.38f,406.05f,-512.08f,397.15f,-519.78f,392.35f,-529.68f,384.35f,-537.48f,376.25f,-544.18f,367.25f,-548.68f,359.75f,-554.18f,344.95f,-555.78f,342.65f,-557.28f,341.85f,-560.98f,342.75f,-561.78f,344.85f,-561.68f,346.45f,-587.48f,350.85f,-594.68f,305.65f,-603.48f,307.15f,-616.48f,235.45f,-656.98f,-7.95f,-665.28f,-51.55f,-655.78f,-53.35f,-664.58f,-106.65f,-666.08f,-112.95f,-669.18f,-117.15f,-672.38f,-119.65f,-676.48f,-121.15f,-680.58f,-121.45f,-684.78f,-120.65f,-688.98f,-118.65f,-692.18f,-114.75f,-693.78f,-111.65f,-694.38f,-109.55f},new int[]{132},new int[]{1,2,3,5,6,7,13,10,12,10,11,12,10,14,18,18,15,16,16,17,18,20,21,22,36,23,24,31,33,27,31,27,28,31,29,30,33,31,32,35,33,34,44,46,43,46,44,45,43,47,42,48,49,50,55,0,53,53,54,55,55,56,57,57,58,59,63,60,61,61,62,63,63,64,65,52,0,1,1,3,4,5,7,8,10,18,9,18,14,15,37,22,23,27,33,26,31,28,29,26,35,25,47,43,46,63,57,60,60,57,59,57,63,65,52,4,51,51,9,50,14,10,13,38,22,37,35,26,33,42,47,41,65,55,57,55,65,0,9,51,8,36,25,35,18,47,48,53,0,52,8,51,5,25,36,24,47,18,41,4,52,1,23,36,37,41,19,40,5,51,4,22,38,20,40,19,39,9,48,50,39,20,38,9,18,48,20,39,19,41,18,19}),
            new Plan(new float[]{-995.14f,22.74f,-974.74f,19.34f,-971.34f,44.74f,-989.74f,47.84f,-981.74f,94.34f,-963.64f,91.34f,-950.34f,172.64f,-930.34f,169.24f,-905.14f,322.64f,-903.54f,326.94f,-898.84f,332.74f,-894.04f,334.94f,-886.54f,335.84f,-881.54f,334.44f,-876.24f,330.84f,-872.94f,325.34f,-872.34f,318.84f,-880.14f,270.64f,-888.74f,272.04f,-893.34f,246.44f,-884.44f,244.84f,-889.04f,216.64f,-897.94f,218.04f,-902.04f,192.44f,-893.54f,190.94f,-898.04f,162.44f,-906.94f,163.84f,-911.14f,138.34f,-902.84f,136.84f,-907.44f,109.74f,-897.94f,108.14f,-899.74f,97.94f,-908.94f,99.44f,-918.14f,44.84f,-927.04f,46.34f,-927.44f,43.54f,-931.24f,20.74f,-922.64f,19.34f,-927.44f,-9.16f,-935.94f,-7.86f,-940.34f,-33.36f,-931.84f,-34.86f,-936.34f,-63.26f,-944.94f,-61.86f,-949.24f,-87.56f,-940.84f,-88.96f,-948.64f,-135.86f,-950.74f,-141.16f,-955.34f,-146.16f,-959.44f,-148.16f,-966.14f,-149.16f,-971.14f,-147.76f,-974.74f,-145.86f,-978.94f,-141.36f,-980.74f,-135.76f,-981.24f,-130.16f,-965.74f,-38.46f,-962.34f,-21.26f,-1001.14f,-14.46f},new int[]{118},new int[]{2,3,4,27,6,7,16,9,11,9,10,11,16,12,13,16,14,15,18,16,17,22,20,21,26,24,25,27,28,29,32,30,31,32,33,34,39,1,36,36,37,38,43,41,42,44,45,46,49,47,48,51,49,50,54,51,52,52,53,54,44,55,56,1,58,0,2,4,5,12,16,11,14,16,13,8,16,18,20,22,19,24,26,23,30,32,29,36,38,39,41,43,40,49,54,47,54,49,51,46,54,55,58,1,57,34,2,5,9,16,8,7,23,26,5,29,32,43,56,40,46,55,44,47,54,46,2,36,1,36,2,35,19,8,18,23,7,22,5,32,34,57,40,56,44,56,43,6,27,5,8,19,7,7,26,27,40,57,39,29,5,27,22,7,19,1,39,57,35,2,34}),
            new Plan(new float[]{-582.42f,-75.49f,-495.52f,-136.79f,-395.62f,-205.89f,-390.32f,-208.89f,-407.72f,-234.79f,-407.62f,-235.49f,-418.22f,-250.69f,-495.92f,-196.29f,-501.12f,-203.69f,-507.82f,-204.39f,-537.32f,-185.19f,-538.32f,-177.49f,-533.62f,-169.99f,-611.32f,-116.19f},new int[]{28},new int[]{2,3,4,4,5,6,7,8,9,12,10,11,12,13,0,7,2,4,4,6,7,12,9,10,12,0,1,2,7,1,9,12,7,12,1,7}),
            new Plan(new float[]{-831.91f,-371.34f,-833.11f,-368.94f,-702.71f,-320.14f,-702.21f,-319.94f,-701.21f,-322.54f,-698.21f,-321.34f,-696.91f,-324.54f,-676.91f,-317.04f,-680.41f,-325.84f,-694.31f,-331.04f,-693.21f,-334.14f,-696.31f,-335.14f,-695.41f,-338.04f,-716.41f,-344.84f,-826.21f,-386.04f,-827.21f,-383.14f,-830.31f,-384.24f,-835.31f,-372.54f},new int[]{36},new int[]{13,1,2,2,3,4,4,5,6,6,7,8,9,10,11,11,12,13,13,14,15,0,16,17,13,2,4,6,8,9,4,11,13,16,0,15,11,4,6,11,6,9,15,0,13,1,13,0}),
            new Plan(new float[]{-676.97f,-317.10f,-679.17f,-311.40f,-593.87f,-279.60f,-539.17f,-199.70f,-534.27f,-203.60f,-526.67f,-192,-519.07f,-197.20f,-526.37f,-208.40f,-521.57f,-211.80f,-536.17f,-233.10f,-538.67f,-231.60f,-539.57f,-233.30f,-542.37f,-231.30f,-544.07f,-234,-536.27f,-239.10f,-540.47f,-246.10f,-538.17f,-248,-540.07f,-250.80f,-541.57f,-250,-542.67f,-251.60f,-545.87f,-250.10f,-562.87f,-274.50f,-574.77f,-293.10f,-575.47f,-388.90f,-588.87f,-389,-593.67f,-385.90f,-680.47f,-325.80f},new int[]{54},new int[]{0,1,2,12,3,4,7,5,6,10,8,9,10,11,12,13,14,15,18,16,17,18,19,20,25,23,24,0,25,26,25,0,2,5,7,4,8,10,7,16,18,15,23,25,22,10,4,7,4,10,12,20,15,18,25,2,22,3,12,13,15,20,13,22,2,21,3,13,2,2,20,21,20,2,13}),
            new Plan(new float[]{-591.94f,-407.56f,-591.94f,-404.06f,-588.94f,-403.96f,-588.84f,-389.06f,-575.44f,-388.96f,-573.94f,-543.96f,-594.44f,-544.36f,-594.94f,-407.66f},new int[]{16},new int[]{0,1,2,2,3,4,0,5,6,6,7,0,5,2,4,2,5,0}),
            new Plan(new float[]{-179.16f,-121.93f,-182.46f,-117.13f,-167.16f,-106.53f,-163.86f,-111.13f,-29.66f,-16.93f,-4.66f,-52.73f,-34.76f,-73.23f,-22.56f,-89.63f,-45.76f,-105.73f,-50.36f,-99.63f,-162.46f,-176.83f,-161.56f,-186.53f,-196.66f,-211.13f,-210.36f,-205.23f,-211.56f,-203.13f,-236.66f,-220.23f,-232.86f,-225.93f,-254.76f,-241.73f,-261.36f,-232.43f,-286.56f,-250.93f,-292.16f,-241.83f,-311.46f,-214.53f},new int[]{44},new int[]{0,1,2,6,4,5,9,7,8,10,11,12,12,13,14,15,16,17,18,19,20,14,21,0,0,2,3,4,6,3,7,9,6,10,12,14,15,17,18,21,18,20,9,3,6,3,9,10,21,15,18,3,10,0,0,10,14,15,21,14}),
            new Plan(new float[]{-362.99f,-356.80f,-363.39f,-307.90f,-361.99f,-307.80f,-361.39f,-298.50f,-356.39f,-299.60f,-347.79f,-299.50f,-342.59f,-298.20f,-342.59f,-307.90f,-341.39f,-307.90f,-341.29f,-387.10f,-340.29f,-387.20f,-337.79f,-393.50f,-335.69f,-406.10f,-337.69f,-406.10f,-335.39f,-419,-335.19f,-424.40f,-337.09f,-424.60f,-337.39f,-431.50f,-338.49f,-437.50f,-339.89f,-442.30f,-341.09f,-442.30f,-340.99f,-460.60f,-337.69f,-460.60f,-337.79f,-466.60f,-340.99f,-466.60f,-340.99f,-490.90f,-338.39f,-490.90f,-338.39f,-494.40f,-340.99f,-494.30f,-340.89f,-543.20f,-362.59f,-543.10f,-362.79f,-498.90f,-366.19f,-498.90f,-366.19f,-491.10f,-362.59f,-491,-362.99f,-364.50f,-366.49f,-364.50f,-366.59f,-356.80f},new int[]{76},new int[]{0,1,2,2,3,4,5,6,7,0,8,9,9,10,11,11,12,13,16,14,15,20,17,18,18,19,20,21,22,23,28,26,27,31,29,30,31,32,33,0,36,37,7,2,4,4,5,7,9,11,13,14,16,13,17,20,16,21,23,24,26,28,25,29,31,28,31,33,34,36,0,35,2,7,0,35,16,20,34,21,24,34,28,31,9,35,0,8,0,7,16,35,13,34,24,25,28,34,25,13,35,9,21,34,20,35,20,34}),
            new Plan(new float[]{-131.01f,-375.10f,-105.91f,-374.70f,-105.81f,-382.20f,-99.71f,-382.20f,-99.81f,-391.60f,-106.01f,-391.70f,-105.91f,-400.20f,-108.11f,-400.30f,-108.51f,-418.30f,-106.51f,-418.30f,-106.01f,-429.30f,-106.01f,-430.90f,-108.31f,-430.90f,-107.91f,-454.80f,-105.71f,-454.70f,-105.71f,-467.40f,-107.71f,-467.40f,-107.61f,-485.30f,-105.31f,-485.30f,-105.41f,-497.70f,-107.61f,-497.80f,-107.71f,-516,-105.61f,-516,-105.61f,-531.90f,-98.91f,-536.10f,-86.71f,-536.20f,-86.51f,-541.40f,-80.51f,-541.40f,-80.61f,-558.60f,-86.71f,-558.50f,-86.71f,-563.90f,-98.71f,-564,-112.51f,-571.70f,-130.81f,-571.50f,-131.31f,-498.80f},new int[]{70},new int[]{0,1,2,2,3,4,5,6,7,8,9,10,10,11,12,13,14,15,17,18,19,21,22,23,24,25,26,26,27,28,29,30,31,23,32,33,8,0,7,5,2,4,8,10,12,13,15,16,17,19,20,29,26,28,32,23,31,2,5,0,34,16,17,34,17,20,26,29,24,0,5,7,16,34,13,31,24,29,12,0,8,34,20,21,24,31,23,0,12,34,13,34,12,34,23,33,23,34,21}),
            new Plan(new float[]{-167.86f,-190.65f,-108.86f,-275.85f,-131.26f,-292.25f,-190.06f,-206.75f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-30.25f,-304.73f,212.35f,-394.23f,203.65f,-417.73f,194.15f,-414.43f,189.65f,-412.43f,158.75f,-439.03f,153.55f,-453.33f,128.85f,-444.13f,133.75f,-429.83f,126.75f,-389.43f,-38.85f,-327.63f},new int[]{22},new int[]{3,1,2,1,3,4,5,6,7,9,10,0,9,1,4,8,5,7,1,9,0,5,8,4,8,9,4}),
            new Plan(new float[]{-12.29f,-58.06f,-2.29f,-61.96f,2.11f,-58.76f,47.01f,-75.16f,48.01f,-72.16f,54.11f,-74.26f,53.01f,-77.46f,86.81f,-89.96f,88.11f,-86.76f,94.01f,-88.96f,92.71f,-92.26f,141.11f,-109.66f,141.11f,-106.26f,147.11f,-105.96f,147.31f,-109.66f,183.81f,-109.76f,183.71f,-106.26f,189.81f,-106.26f,189.81f,-109.56f,201.61f,-109.26f,201.91f,-135.46f,165.51f,-135.66f,165.61f,-139.06f,159.41f,-138.96f,159.41f,-135.66f,135.11f,-135.76f,118.01f,-130.16f,116.91f,-133.16f,111.11f,-131.06f,112.11f,-128.06f,106.31f,-125.76f,78.21f,-114.96f,77.11f,-118.16f,70.91f,-115.96f,72.01f,-112.66f,26.81f,-96.06f,25.61f,-99.16f,19.61f,-96.96f,20.71f,-93.66f,-7.79f,-83.36f,-8.89f,-86.36f,-14.79f,-84.36f,-22.59f,-89.66f,-34.69f,-73.26f},new int[]{88},new int[]{38,2,3,3,4,5,10,8,9,11,12,13,18,16,17,18,19,20,21,22,23,11,25,26,26,27,28,31,32,33,35,36,37,39,40,41,41,42,43,39,0,1,3,5,6,8,10,7,11,13,14,16,18,15,15,20,21,21,23,24,26,28,29,31,33,34,35,37,38,0,41,43,2,38,1,30,10,11,21,14,15,20,15,18,11,26,29,11,29,30,3,35,38,0,39,41,35,3,6,24,14,21,14,25,11,1,38,39,25,14,24,10,30,31,35,6,34,10,31,7,7,31,34,7,34,6}),
            new Plan(new float[]{-9.08f,-35.94f,-0.78f,12.46f,20.32f,44.16f,77.92f,44.06f,78.82f,51.76f,77.72f,51.76f,77.92f,54.76f,81.42f,81.46f,151.32f,70.26f,151.42f,77.06f,174.72f,77.16f,174.72f,73.86f,241.32f,73.56f,241.32f,54.36f,228.52f,54.16f,228.42f,57.36f,207.12f,57.56f,207.32f,52.76f,86.62f,51.86f,83.92f,37.16f,24.02f,37.06f,6.32f,10.06f,-2.48f,-42.34f,6.62f,-55.34f,-2.28f,-61.94f,-12.28f,-58.04f,-4.68f,-52.74f,-13.98f,-39.34f},new int[]{56},new int[]{4,5,6,18,7,8,11,9,10,15,12,13,13,14,15,8,17,18,26,23,24,24,25,26,22,27,0,18,6,7,9,11,8,16,12,15,23,26,22,21,0,1,17,11,16,12,16,11,27,22,26,11,17,8,22,0,21,6,18,4,20,21,1,3,4,18,20,1,2,3,18,19,3,20,2,20,3,19}),
            new Plan(new float[]{-133.21f,-324.98f,-131.21f,-324.98f,-131.31f,-292.28f,-108.81f,-275.88f,-30.21f,-304.78f,-38.81f,-327.58f,-58.71f,-341.98f,-57.31f,-343.68f,-97.71f,-372.08f,-99.01f,-370.18f,-105.91f,-374.68f,-131.01f,-375.08f,-131.11f,-332.48f,-133.21f,-332.48f},new int[]{28},new int[]{1,2,3,6,4,5,6,7,8,12,10,11,1,13,0,4,6,3,6,8,9,10,12,9,13,1,12,3,6,1,6,9,12,12,1,6}),
            new Plan(new float[]{-635.89f,-24.49f,-633.89f,-11.99f,-626.29f,-13.29f,-627.59f,-20.89f,-628.89f,-35.69f,-627.69f,-47.09f,-624.99f,-58.29f,-619.59f,-70.79f,-612.29f,-81.09f,-603.89f,-89.49f,-596.29f,-95.19f,-600.89f,-101.59f,-607.39f,-96.59f,-616.19f,-88.19f,-622.79f,-79.59f,-628.69f,-69.29f,-632.59f,-59.89f,-636.09f,-43.89f,-636.49f,-31.89f},new int[]{38},new int[]{3,1,2,12,10,11,8,13,14,7,14,15,5,16,17,4,18,0,1,3,0,10,12,9,14,7,8,4,17,18,0,3,4,13,9,12,17,4,5,9,13,8,6,16,5,6,7,15,16,6,15}),
            new Plan(new float[]{507.86f,-18.93f,508.56f,-17.53f,511.06f,-16.03f,512.86f,-15.93f,514.26f,-16.33f,516.26f,-17.93f,517.16f,-20.33f,516.76f,-23.33f,527.86f,-47.63f,528.66f,-47.23f,532.26f,-54.83f,540.06f,-51.23f,564.36f,-104.23f,563.16f,-104.83f,616.86f,-227.33f,620.86f,-228.53f,622.56f,-229.83f,624.86f,-233.43f,625.16f,-238.13f,624.26f,-240.53f,815.96f,-431.83f,818.36f,-431.13f,821.26f,-431.03f,823.96f,-431.93f,826.26f,-433.53f,827.96f,-435.83f,1091.56f,-435.23f,1147.96f,-428.23f,1168.06f,-428.23f,1168.06f,-419.73f,1185.26f,-419.53f,1185.26f,-428.23f,1277.56f,-427.83f,1277.26f,-419.43f,1294.66f,-419.43f,1294.56f,-427.53f,1297.86f,-427.23f,1301.56f,-425.73f,1305.76f,-422.43f,1317.16f,-407.43f,1313.06f,-404.23f,1330.16f,-382.83f,1334.36f,-386.23f,1347.96f,-368.93f,1349.36f,-365.13f,1349.06f,-359.13f,1340.36f,-361.53f,1336.56f,-345.03f,1345.36f,-342.83f,1336.06f,-303.73f,1354.66f,-280.33f,1356.66f,-288.03f,1362.96f,-286.63f,1367.86f,-307.43f,1363.06f,-314.33f,1376.36f,-368.93f,1382.36f,-371.13f,1387.16f,-392.93f,1380.86f,-394.63f,1391.56f,-441.93f,1384.36f,-450.43f,1335.96f,-450.73f,1335.96f,-457.73f,1312.96f,-457.93f,1307.96f,-450.53f,1253.36f,-450.93f,1253.46f,-457.93f,1231.56f,-458.23f,1227.26f,-451.33f,1162.46f,-451.73f,1162.56f,-457.63f,1158.06f,-460.43f,1153.86f,-461.63f,1150.16f,-461.13f,1147.66f,-459.83f,1146.36f,-457.23f,1120.26f,-457.23f,1120.26f,-452.43f,1084.16f,-452.53f,1084.16f,-457.23f,1082.56f,-457.23f,1082.56f,-458.03f,1078.66f,-458.03f,1078.66f,-457.23f,1056.46f,-457.33f,1056.36f,-452.53f,1020.26f,-452.73f,1020.26f,-457.33f,1018.76f,-457.33f,1018.76f,-458.13f,1014.76f,-458.03f,1014.86f,-457.33f,992.76f,-457.43f,992.66f,-452.73f,956.46f,-452.73f,956.46f,-457.53f,954.86f,-457.53f,954.86f,-458.23f,950.96f,-458.23f,950.96f,-457.53f,928.86f,-457.43f,928.86f,-452.83f,892.66f,-452.93f,892.66f,-457.53f,891.06f,-457.63f,891.06f,-458.33f,887.06f,-458.23f,887.06f,-457.63f,864.96f,-457.73f,864.86f,-452.93f,832.16f,-453.33f,803.06f,-457.93f,791.86f,-459.03f,781.26f,-458.63f,784.06f,-462.53f,782.96f,-463.33f,784.96f,-466.23f,757.86f,-461.53f,756.56f,-459.13f,739.86f,-456.13f,720.76f,-474.53f,704.36f,-468.23f,686.76f,-460.13f,668.76f,-449.43f,665.96f,-453.33f,656.66f,-446.73f,654.86f,-447.43f,638.86f,-460.53f,637.06f,-459.33f,634.76f,-461.33f,632.66f,-459.33f,631.66f,-460.53f,627.16f,-456.23f,628.06f,-455.33f,604.46f,-431.23f,603.56f,-430.43f,602.56f,-431.43f,598.16f,-427.43f,599.16f,-426.33f,596.96f,-424.43f,599.36f,-421.43f,598.06f,-420.03f,609.46f,-405.43f,612.56f,-402.43f,605.56f,-393.03f,609.06f,-389.83f,602.86f,-379.43f,592.26f,-359.03f,584.46f,-338.53f,605.86f,-316.53f,604.36f,-313.03f,601.86f,-300.03f,599.76f,-280.93f,599.96f,-260.13f,602.56f,-238.43f,579.26f,-185.83f,575.16f,-187.73f,574.36f,-186.13f,573.76f,-186.53f,572.16f,-182.83f,572.76f,-182.53f,563.86f,-162.53f,567.96f,-160.53f,556.96f,-135.53f,552.66f,-137.53f,552.06f,-136.03f,551.26f,-136.33f,549.76f,-132.73f,550.46f,-132.43f,541.36f,-112.23f,545.76f,-110.43f,534.46f,-85.53f,530.36f,-87.33f,529.66f,-86.03f,528.96f,-86.23f,527.46f,-82.63f,528.06f,-82.33f,519.36f,-62.03f,523.16f,-60.23f,523.66f,-61.33f,525.66f,-60.53f,520.96f,-50.73f,522.06f,-50.23f,514.96f,-33.23f,511.16f,-25.13f,509.76f,-24.63f,507.76f,-22.23f},new int[]{374},new int[]{0,1,2,184,3,4,184,5,6,8,9,10,171,12,13,14,15,16,19,17,18,23,21,22,25,23,24,69,27,28,31,29,30,32,33,34,39,40,41,45,46,47,51,49,50,51,52,53,58,56,57,58,59,60,61,62,63,65,66,67,69,70,71,75,72,73,73,74,75,75,76,77,78,79,80,80,81,82,83,84,85,86,87,88,91,89,90,91,92,93,94,95,96,96,97,98,99,100,101,102,103,104,104,105,106,107,108,109,20,112,113,113,114,115,115,116,117,119,120,121,119,122,123,123,124,125,126,127,128,128,129,130,133,131,132,138,136,137,138,139,140,140,141,142,143,144,145,149,146,147,147,148,149,149,150,151,19,152,153,155,156,157,157,158,159,160,161,162,163,164,165,168,166,167,168,169,170,171,172,173,176,174,175,179,177,178,180,181,182,184,185,186,3,0,2,5,184,4,12,171,11,17,19,16,23,25,21,29,31,28,32,34,35,39,41,42,45,47,48,54,49,51,51,53,54,56,58,55,58,60,61,61,63,64,65,67,68,75,71,72,83,80,82,89,91,88,99,96,98,107,104,106,112,20,111,113,115,117,122,119,121,133,128,130,131,133,130,136,138,135,134,140,142,146,149,145,19,151,152,160,157,159,166,168,165,174,176,173,177,179,176,0,184,186,184,6,7,155,13,14,16,19,14,21,25,20,32,68,31,61,42,58,49,54,48,43,55,58,38,64,37,75,27,69,71,75,69,80,83,78,88,91,86,96,99,94,104,107,102,113,117,118,143,123,125,128,133,126,140,135,138,134,142,143,123,145,149,19,154,14,157,160,155,165,168,163,173,176,171,176,179,180,0,3,184,183,8,182,163,13,162,68,32,65,55,48,54,48,55,45,32,64,65,27,75,77,78,83,85,86,91,93,94,99,101,102,107,109,20,118,119,134,126,133,140,134,135,154,19,153,155,160,162,13,168,170,171,176,180,184,7,183,182,10,180,64,32,35,55,44,45,26,77,78,26,86,93,110,25,109,20,113,118,143,126,134,168,13,163,10,171,180,8,183,7,55,43,44,26,78,85,101,25,94,109,25,102,149,119,123,126,143,125,171,13,170,10,182,8,42,43,58,26,94,25,20,110,111,123,143,145,11,171,10,42,61,39,94,26,93,102,25,101,13,155,162,39,61,38,86,26,85,155,14,154,64,38,61,151,19,149,37,64,36,20,149,19,64,35,36,119,149,20,69,31,68,110,20,25,31,69,28,77,26,27}),
            new Plan(new float[]{-404.64f,-230.48f,-375.74f,-250.18f,-373.24f,-247.58f,-367.94f,-243.58f,-358.44f,-239.88f,-348.24f,-239.58f,-338.54f,-242.68f,-331.24f,-247.88f,-329.24f,-250.08f,-300.34f,-230.18f,-292.24f,-241.88f,-322.54f,-262.68f,-322.14f,-268.88f,-323.24f,-277.68f,-324.94f,-282.28f,-327.24f,-286.48f,-334.34f,-293.88f,-342.54f,-298.18f,-347.74f,-299.48f,-356.44f,-299.58f,-366.24f,-296.88f,-372.34f,-292.38f,-378.84f,-284.38f,-381.84f,-276.88f,-382.64f,-270.88f,-382.34f,-264.58f,-380.84f,-259.18f,-378.94f,-254.88f,-407.64f,-234.78f},new int[]{58},new int[]{6,3,5,3,4,5,8,6,7,8,9,10,14,12,13,16,14,15,3,26,2,17,18,19,19,20,21,24,22,23,26,24,25,2,27,1,1,28,0,17,6,14,12,6,8,8,10,11,17,14,16,24,19,21,24,21,22,6,26,3,28,1,27,14,6,12,12,8,11,19,24,17,27,2,26,24,6,17,26,6,24})
        };
        static readonly Plan[] Aux={
            new Plan(new float[]{-393.71f,-237.35f,-392.23f,-235.13f,-390.22f,-231.99f,-381.24f,-218.89f,-370.42f,-221.81f,-362.51f,-223.05f,-362.63f,-230.21f,-356.51f,-236.28f,-348.73f,-236.39f,-342.26f,-230.69f,-342.40f,-223.06f,-333.41f,-221.52f,-324.19f,-219.18f,-316.41f,-230.60f,-311.85f,-237.17f,-311.42f,-237.79f,-329.27f,-250.06f,-331.28f,-247.90f,-338.57f,-242.64f,-348.26f,-239.57f,-358.43f,-239.89f,-367.94f,-243.56f,-373.20f,-247.58f,-375.70f,-250.20f,-393.98f,-237.73f},new int[]{50},new int[]{4,2,3,4,5,6,9,10,11,11,12,13,16,14,15,14,16,17,0,23,24,21,4,6,4,21,2,18,11,13,14,17,13,1,23,0,22,2,21,11,18,9,13,17,18,23,1,22,20,6,7,19,9,18,2,22,1,21,6,20,9,19,8,20,7,19,8,19,7}),
            new Plan(new float[]{-359.95f,-118.52f,-364.85f,-112.69f,-369.77f,-106.83f,-370.72f,-105.69f,-374.49f,-101.47f,-379.42f,-96.02f,-383.40f,-91.98f,-384.48f,-90.88f,-386.68f,-88.64f,-389.84f,-85.49f,-392.32f,-83.25f,-392.80f,-82.83f,-394.27f,-81.52f,-397.15f,-78.76f,-402.75f,-74.01f,-404.10f,-72.84f,-406.05f,-71.16f,-408.21f,-69.46f,-413.15f,-65.57f,-415.59f,-63.65f,-419.45f,-60.77f,-423.34f,-57.87f,-425.28f,-56.42f,-433.35f,-51.05f,-435.43f,-49.66f,-438.10f,-48.03f,-444.60f,-44.02f,-445.73f,-43.35f,-448.68f,-41.69f,-451.25f,-40.24f,-456.35f,-37.35f,-457.67f,-36.68f,-460.93f,-34.87f,-462.98f,-33.96f,-463.95f,-33.47f,-467.11f,-31.96f,-474.34f,-28.63f,-478.18f,-26.86f,-484.42f,-24.28f,-489.40f,-22.23f,-500.79f,-18.06f,-512.32f,-14.33f,-524.01f,-11.08f,-525.68f,-10.76f,-524.44f,-6.49f,-523.92f,-4.55f,-521.03f,6.15f,-516.02f,4.76f,-508.59f,2.58f,-496.30f,-1.60f,-484.31f,-6.24f,-472.33f,-11.33f,-460.65f,-16.73f,-457.79f,-18.11f,-455.85f,-19.05f,-452.24f,-20.84f,-450.21f,-21.98f,-445.34f,-24.74f,-441.69f,-26.85f,-436.16f,-30.06f,-434.42f,-31.06f,-430.85f,-33.31f,-429.24f,-34.31f,-427.99f,-35.10f,-426.52f,-36.02f,-425.13f,-36.91f,-423.66f,-37.82f,-422.40f,-38.71f,-413.63f,-44.86f,-412.47f,-45.70f,-411.11f,-46.68f,-409.77f,-47.67f,-408.35f,-48.71f,-407.09f,-49.68f,-405.74f,-50.67f,-397.52f,-57.12f,-396.87f,-57.58f,-392.02f,-61.64f,-386.65f,-66.08f,-385.28f,-67.22f,-383.22f,-69.07f,-381.07f,-71,-378.35f,-73.44f,-375.70f,-76,-372.55f,-79.22f,-371.44f,-80.35f,-367.33f,-84.57f,-362.36f,-89.70f,-356.96f,-95.65f,-354.39f,-98.49f,-353.75f,-99.20f,-351.70f,-101.54f,-346.26f,-107.78f,-337.73f,-119.27f,-334.87f,-123.25f,-348.90f,-133.86f},new int[]{192},new int[]{88,2,3,82,9,81,78,13,77,77,14,15,75,17,18,68,21,22,65,23,24,60,25,26,57,29,30,55,31,32,54,33,34,51,36,37,42,43,44,47,45,46,45,47,48,40,49,50,36,51,52,32,54,55,31,55,56,29,57,58,25,60,61,25,62,63,24,64,65,23,66,67,21,68,69,20,70,71,20,72,73,18,74,75,15,76,77,10,81,9,85,6,84,87,5,86,3,87,88,1,90,91,0,92,93,95,93,94,93,95,0,89,1,2,12,80,11,79,13,78,76,16,75,70,20,21,58,28,29,53,34,35,41,42,44,41,45,48,38,50,51,30,56,57,27,58,59,22,67,68,23,65,66,20,71,72,19,73,74,11,81,10,6,85,5,86,5,85,2,88,89,0,91,92,91,0,1,14,77,13,45,41,44,41,48,49,34,53,54,24,63,64,21,69,70,8,84,7,7,84,6,1,89,90,87,3,4,49,40,41,35,52,53,25,61,62,84,8,83,5,87,4,50,39,40,26,59,60,9,83,8,50,38,39,83,9,82,51,37,38,81,11,80,52,35,36,80,12,79,54,32,33,13,79,12,56,30,31,16,76,15,58,27,28,17,75,16,59,26,27,74,18,19,63,24,25,73,19,20,67,22,23}),
            new Plan(new float[]{-545.70f,117.58f,-548.57f,118.08f,-549.23f,118.19f,-550.30f,118.37f,-551.38f,118.54f,-543.27f,166.14f,-542.05f,165.93f,-540.48f,165.66f,-534.55f,164.65f,-533.21f,164.42f,-532.39f,164.28f,-540.50f,116.70f,-541.22f,116.82f,-542.56f,117.05f},new int[]{28},new int[]{6,3,5,3,4,5,12,9,11,9,10,11,0,8,13,2,7,1,3,6,2,13,9,12,1,7,0,7,2,6,9,13,8,8,0,7}),
            new Plan(new float[]{-515,-65.96f,-514.49f,-65.25f,-513.52f,-63.71f,-511.87f,-61.19f,-510.18f,-58.96f,-509.45f,-57.90f,-508.81f,-56.98f,-494.49f,-66.89f,-468.99f,-84.74f,-469.54f,-85.56f,-470.28f,-86.61f,-471.80f,-88.86f,-473.54f,-91.46f,-474.33f,-92.63f,-475.12f,-93.77f},new int[]{30},new int[]{7,3,4,7,5,6,9,7,8,12,7,11,0,7,14,7,0,1,7,2,3,7,4,5,14,7,13,7,1,2,13,7,12,10,7,9,11,7,10}),
            new Plan(new float[]{-215.17f,-83.53f,-213.36f,-86.09f,-212.67f,-87.07f,-211.92f,-88.13f,-251.25f,-115.93f,-252.15f,-114.68f,-252.96f,-113.55f,-253.56f,-112.69f,-255.15f,-110.45f,-255.82f,-109.49f,-256.37f,-108.72f,-257.36f,-107.31f,-257.94f,-106.49f,-218.59f,-78.68f,-217.72f,-79.93f,-216.97f,-80.98f},new int[]{32},new int[]{5,2,4,2,3,4,1,6,7,0,9,15,14,11,13,11,12,13,1,7,0,2,5,1,6,1,5,11,14,10,8,0,7,9,0,8,15,10,14,10,15,9}),
            new Plan(new float[]{689.31f,-297.55f,700.09f,-308.18f,709.29f,-317.37f,714.97f,-323,715.75f,-323.72f,721.76f,-317.96f,730.98f,-327.19f,740.17f,-336.41f,734.40f,-342.31f,735.12f,-343.04f,740.95f,-348.99f,750.44f,-358.47f,760.87f,-368.88f,756.66f,-373.04f,736.61f,-353.02f,734.03f,-350.45f,730.81f,-347.24f,710.72f,-327.19f,707.77f,-324.34f,705.08f,-321.41f,685.07f,-301.57f},new int[]{42},new int[]{4,17,3,4,5,6,6,7,8,11,14,10,11,12,13,6,17,4,2,19,1,1,20,0,16,6,8,14,11,13,19,2,18,20,1,19,16,9,15,15,10,14,3,18,2,9,16,8,10,15,9,18,3,17,17,6,16}),
            new Plan(new float[]{-594.09f,103.82f,-593.97f,104.49f,-593.77f,105.69f,-593.56f,106.87f,-593.35f,108.09f,-593.18f,109.07f,-593.03f,109.74f,-592.93f,110.18f,-551.47f,103.33f,-549.23f,118.19f,-548.57f,118.08f,-545.70f,117.58f,-542.56f,117.05f,-545.10f,102.38f,-541.46f,101.70f,-541.98f,98.19f,-542.54f,94.43f,-554.91f,96.65f,-594.19f,103.24f},new int[]{38},new int[]{4,17,3,6,4,5,17,7,8,8,9,10,11,12,13,13,14,15,13,16,17,17,18,0,6,17,4,7,17,6,8,10,11,16,13,15,17,0,1,3,17,2,8,11,13,2,17,1,17,8,13}),
            new Plan(new float[]{-461.31f,-99.83f,-464,-97.97f,-466.39f,-96.27f,-465.42f,-95.02f,-464.66f,-93.96f,-463.92f,-92.88f,-463.51f,-92.29f,-462.94f,-91.46f,-460.52f,-93.14f,-459.78f,-93.65f,-452.13f,-98.93f,-452.75f,-99.88f,-455.38f,-103.70f,-483.68f,-144.82f,-484.75f,-144.15f,-485.44f,-143.68f,-485.87f,-143.33f,-488.01f,-141.81f,-489.75f,-140.62f},new int[]{38},new int[]{3,1,2,8,5,6,6,7,8,11,9,10,0,11,12,16,13,14,14,15,16,17,18,0,4,1,3,5,8,4,11,0,9,13,16,12,16,17,0,8,1,4,1,8,9,12,16,0,1,9,0}),
            new Plan(new float[]{-201.21f,-77.29f,-204.07f,-79.45f,-210.24f,-83.85f,-213.36f,-86.09f,-215.17f,-83.53f,-216.97f,-80.98f,-213.48f,-78.48f,-207.46f,-74.16f,-204.86f,-72.34f,-206.76f,-69.73f,-203.99f,-67.73f,-200.97f,-65.64f,-170.19f,-108.64f,-170.96f,-109.17f,-171.67f,-109.54f,-172.29f,-109.96f,-172.91f,-110.34f,-173.72f,-110.91f,-175.24f,-111.93f,-176.93f,-113.07f},new int[]{40},new int[]{6,2,4,2,3,4,4,5,6,0,7,8,8,9,10,0,11,12,12,13,14,14,15,16,0,17,18,18,19,0,2,6,1,1,6,7,11,8,10,17,0,16,7,0,1,0,12,14,14,16,0,11,0,8}),
            new Plan(new float[]{-213.62f,-145.91f,-216.39f,-147.86f,-218.77f,-149.52f,-231.21f,-158.27f,-233.77f,-160.10f,-236.24f,-161.77f,-238.78f,-163.58f,-240.06f,-164.58f,-241.42f,-165.62f,-242.43f,-166.38f,-243.72f,-167.28f,-245.01f,-168.18f,-246.24f,-169.05f,-247.40f,-169.86f,-248.38f,-170.55f,-249.93f,-171.55f,-251.46f,-172.60f,-253.77f,-174.15f,-271.28f,-186.42f,-273.46f,-187.96f,-275.84f,-189.70f,-278.79f,-191.76f,-281.27f,-193.51f,-283.74f,-195.29f,-301.43f,-207.67f,-310.48f,-212.84f,-324.19f,-219.18f,-333.41f,-221.52f,-342.40f,-223.06f,-362.51f,-223.05f,-370.42f,-221.81f,-381.24f,-218.89f,-389.47f,-215.83f,-395.54f,-212.62f,-404.24f,-207.20f,-483.36f,-151.64f,-480.22f,-147.21f,-483.07f,-145.24f,-475.67f,-134.62f,-417.54f,-175.18f,-386.84f,-196,-379.97f,-199.44f,-370.39f,-202.58f,-361.43f,-204.33f,-356.99f,-204.44f,-348.61f,-204.37f,-340.51f,-203.45f,-330.80f,-200.93f,-325.39f,-198.94f,-320.01f,-196.34f,-315.37f,-193.81f,-291.21f,-176.97f,-185.52f,-102.60f,-177.63f,-113.60f,-182.41f,-117.13f,-179.18f,-121.96f,-181.55f,-123.54f,-183.98f,-125.17f,-187.66f,-127.79f,-211.21f,-144.28f},new int[]{120},new int[]{6,51,5,51,4,5,51,8,10,8,9,10,51,13,15,13,14,15,20,51,19,51,23,50,49,25,48,48,25,26,45,28,29,42,30,31,40,32,33,40,33,34,39,35,36,36,37,38,54,52,53,54,55,56,52,59,0,16,51,15,8,51,7,13,51,12,25,50,24,50,25,49,43,29,30,32,41,31,39,36,38,58,52,54,54,56,57,52,58,59,51,10,11,19,51,18,24,50,23,42,31,41,35,39,34,1,52,0,58,54,57,18,51,17,23,51,22,34,39,40,2,52,1,21,51,20,22,51,21,32,40,41,3,52,2,17,51,16,30,42,43,52,3,51,12,51,11,29,43,44,4,51,3,45,29,44,7,51,6,46,28,45,47,48,26,28,46,27,27,47,26,47,27,46}),
            new Plan(new float[]{-490.65f,-140.09f,-492.80f,-138.66f,-495.53f,-136.78f,-498.83f,-140.77f,-585.87f,-80.22f,-590,-77.38f,-596.66f,-70.88f,-601.49f,-65.61f,-606.39f,-59.02f,-610.26f,-52.81f,-614.14f,-45.12f,-617.07f,-36.86f,-619.27f,-27.28f,-620.22f,-17.70f,-619.85f,-9.14f,-619.41f,-1.98f,-601.58f,103.16f,-582.91f,100.19f,-600.70f,-5.33f,-601.46f,-13.39f,-600.96f,-22.55f,-599.19f,-31.20f,-596.50f,-38.10f,-594.15f,-43.56f,-587.68f,-52.63f,-581.63f,-59.77f,-573.23f,-66.83f,-568.19f,-70.44f,-483.19f,-129.39f},new int[]{58},new int[]{28,1,2,27,3,4,25,5,6,24,7,8,23,9,10,14,19,13,19,14,18,18,15,16,16,17,18,1,28,0,24,6,7,23,8,9,20,13,19,15,18,14,28,2,27,6,24,25,13,20,12,3,27,2,27,4,26,21,12,20,5,26,4,12,21,11,26,5,25,11,21,10,8,23,24,10,21,22,22,23,10}),
            new Plan(new float[]{-600.07f,112.12f,-579.62f,233.08f,-573.09f,231.89f,-561.09f,229.71f,-581.41f,109.03f},new int[]{10},new int[]{0,1,2,2,3,4,4,0,2}),
            new Plan(new float[]{715.50f,-311.61f,695.38f,-291.26f,689.31f,-297.55f,685.07f,-301.57f,682.16f,-298.59f,679.40f,-295.77f,682.27f,-292.88f,689.74f,-285.36f,669.43f,-264.80f,668.81f,-265.42f,659.28f,-275.15f,656.64f,-272.47f,653.98f,-269.71f,663.69f,-259.75f,665,-258.41f,666.38f,-256.98f,731.89f,-322.80f,733.65f,-324.53f,735.61f,-326.45f,800.92f,-391.47f,799.26f,-393.21f,788.59f,-404.28f,785.94f,-401.69f,783.09f,-398.89f,793.11f,-388.63f,772.79f,-368.60f,765.35f,-375.73f,762.35f,-378.61f,759.69f,-375.96f,756.66f,-373.04f,760.87f,-368.88f,766.85f,-362.62f,747,-342.93f,740.95f,-348.99f,735.12f,-343.04f,740.99f,-337.23f,740.17f,-336.41f,730.98f,-327.19f,721.76f,-317.96f,720.87f,-317.06f,714.97f,-323,709.29f,-317.37f},new int[]{84},new int[]{4,2,3,4,5,6,9,10,11,11,12,13,7,15,16,25,19,24,22,20,21,24,22,23,26,27,28,28,29,30,35,33,34,18,36,37,16,38,39,0,40,41,6,2,4,2,6,7,13,9,11,8,13,14,37,16,17,22,24,20,30,26,28,25,30,31,33,35,32,40,0,39,2,7,1,13,8,9,37,17,18,20,24,19,30,25,26,18,35,36,16,39,0,16,1,7,15,8,14,31,19,25,19,31,18,16,37,38,8,15,7,32,18,31,35,18,32,16,0,1})
        };
        static readonly float[] RailDrop=new float[]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,-5.09f,-6.56f,-7.66f,-8.77f,-9.88f,-11.35f,-12.46f,-13.93f,-14.67f,-16.52f,-21.50f,-21.50f,-21.50f,-21.50f,-14.17f,-10.52f,-7.58f,-4.28f,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0};
        static readonly float[] PierDrop=new float[]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,-0.73f,-2.11f,-4.16f,-6.20f,-8.90f,-11.16f,-13.43f,-15.69f,-17.95f,-20.22f,-21.50f,-21.50f,-21.50f,-21.50f,-21.50f,-19.53f,-17.27f,-15,-12.74f,-10.48f,-8.22f,-5.95f,-3.69f,-1.43f,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0};
        static readonly float[] Rail=new float[]{-534.54f,183.43f,-559.98f,35.63f,-562.29f,16.55f,-562.44f,6.82f,-561.31f,-2.39f,-557.16f,-16.18f,-553,-24.51f,-544.56f,-35.62f,-530.61f,-48.45f,-386.84f,-147.65f,-374.13f,-154.57f,-360.95f,-158.92f,-347.20f,-160.26f,-337.75f,-159.50f,-323.88f,-155.81f,-315.29f,-151.87f,-307.37f,-146.96f,-282.49f,-130.38f,-216.84f,-84.62f,-192.71f,-66.92f,-126.85f,-21.40f,-106.87f,-6.67f,-95.56f,2.71f,-85.36f,13.04f,-76.35f,24.45f,-68.77f,36.94f,-61.12f,54.53f,-57.13f,68.83f,-54.72f,83.25f,-53.87f,93.20f,-53.28f,117.99f,-53.50f,233.04f,-52.53f,253.13f,-51,263.20f,-46.63f,278,-39.75f,291.51f,-30.80f,304.01f,-19.80f,314.57f,-15.66f,317.89f,-7.14f,323.11f,2.04f,327.60f,11.77f,331,21.66f,333.27f,31.81f,334.46f,61.91f,335.46f,91.83f,335.44f,161.99f,335.40f,182.19f,334.29f,197.15f,332.36f,211.95f,329.28f,226.53f,324.91f,245.21f,317.45f,258.82f,310.54f,275.66f,299.54f,283.67f,293.31f,302.02f,275.88f,346.58f,224.19f,350.97f,219.09f,431.12f,123.08f,436.98f,115.44f,498.08f,35.73f,527.67f,-4.55f,549.10f,-38.66f,570,-78.72f,594.10f,-132.71f,633.28f,-220.49f,642.08f,-238.31f,654.14f,-259.46f,668.66f,-279.26f,681.95f,-293.72f,738.56f,-350.20f,781.12f,-392.01f,792.52f,-401.74f,804.60f,-409.61f,817.60f,-416.09f,836.11f,-422.18f,845.60f,-424.01f,865.10f,-426.07f,884.96f,-426.33f,1069.92f,-425.99f,1099.67f,-424.63f,1119.43f,-422.16f,1133.96f,-419.36f,1162.75f,-411.26f,1185.41f,-401.73f,1207.10f,-389.67f,1223.52f,-378.43f,1238.92f,-366.03f,1249.91f,-355.83f,1263.53f,-341.51f,1272.81f,-329.90f,1284.05f,-313.48f,1291.70f,-300.83f,1298.52f,-287.68f,1306.21f,-269.32f,1311.19f,-255.35f,1315.22f,-241,1318.38f,-226.39f,1320.51f,-211.65f,1322.29f,-186.99f,1322.40f,-127.03f};
        static readonly float[] Piers=new float[]{-535.05f,180.48f,-540.30f,149.93f,-545.56f,119.37f,-550.82f,88.82f,-556.08f,58.27f,-560.94f,27.66f,-561.08f,-3.15f,-548.11f,-30.95f,-525.53f,-51.96f,-500.01f,-69.56f,-474.50f,-87.17f,-448.98f,-104.78f,-423.47f,-122.38f,-397.95f,-139.99f,-371.25f,-155.52f,-340.88f,-159.75f,-311.84f,-149.74f,-285.95f,-132.69f,-260.47f,-115.04f,-235.04f,-97.31f,-209.73f,-79.41f,-184.57f,-61.30f,-159.07f,-43.67f,-133.57f,-26.05f,-108.48f,-7.85f,-85.50f,12.89f,-68.11f,38.45f,-57.51f,67.50f,-53.75f,98.21f,-53.30f,129.20f,-53.36f,160.20f,-53.42f,191.20f,-53.48f,222.20f,-52.67f,250.18f,-44.16f,282.84f,-26.54f,308.09f,-6.82f,323.26f,28.29f,334.05f,59.25f,335.37f,102.25f,335.43f,121.25f,335.42f,149.25f,335.41f,177.23f,334.56f,213.70f,328.75f,242.89f,318.38f,269.90f,303.30f,293.80f,283.69f,314.86f,260.99f,335.10f,237.51f,355.26f,213.96f,375.12f,190.16f,394.99f,166.36f,414.86f,142.57f,434.54f,118.62f,453.40f,94.02f,472.26f,69.41f,491.12f,44.81f,509.66f,19.97f,527.98f,-5.04f,544.47f,-31.29f,559.41f,-58.42f,573.31f,-86.13f,585.94f,-114.43f,598.58f,-142.74f,611.21f,-171.05f,623.85f,-199.36f,636.76f,-227.54f,651.48f,-254.80f,669.39f,-280.06f,690.76f,-302.51f,712.71f,-324.40f,734.65f,-346.30f,756.74f,-368.05f,778.85f,-389.78f,803.27f,-408.74f,831.74f,-420.74f,862.24f,-425.77f,893.22f,-426.32f,924.22f,-426.26f,955.22f,-426.20f,986.22f,-426.15f,1017.22f,-426.09f,1048.22f,-426.03f,1079.21f,-425.57f,1110.11f,-423.32f,1140.52f,-417.52f,1170.04f,-408.20f,1197.93f,-394.77f,1223.99f,-378.05f,1247.59f,-357.98f,1268.57f,-335.20f,1289.39f,-304.65f,1300.73f,-282.40f,1311.72f,-253.44f,1318.83f,-223.29f,1321.89f,-192.46f,1322.34f,-161.48f,1322.39f,-130.48f};
    }
}
