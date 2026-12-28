using UnityEngine;

namespace ReCivil
{
    // Toronto Pearson. Coordinates are in metres east and north of the public
    // anchor. Survey data © OpenStreetMap contributors, ODbL. See docs/toronto.md.
    public sealed class TerminalCYYZ : Form
    {
        public const double Lat=43.682,Lon=-79.617;
        public const double InfieldLat=43.6801858,InfieldLon=-79.6358071;
        const float InfieldX=-1512.363f,InfieldZ=-201.73f;
        const int Pearl=0xe6e8e6,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x36626a,Ice=0x88a4a7,Pane=0x354353,Night=0x283b47;
        const int Limestone=0xbcb9b2,Concrete=0xaaa79e,Apron=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalCYYZ(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var site=new TerminalCYYZ(target,origin,radians,detail);
            site.Halls();
            site.Crescent();
            site.PierF();
            site.Three();
            site.Towers();
            site.Garages();
            site.Trains();
            site.Boarding();
        }
        public static void BuildInfield(Batch target,Vector3 origin,float radians,bool detail)
        {
            var site=new TerminalCYYZ(target,origin,radians,detail);
            site.Infield();
            site.Boarding(true);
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
        // The lower Sheraton and its parking structure share a run of
        // perimeter walls. Leave the facade to the hotel, including its
        // mullions and windows. The parking floor edges remain independent.
        static bool HotelFront(Vector3 a,Vector3 b){
            foreach(var panel in Hotel){
                int first=0;
                foreach(int end in panel.End){
                    for(int i=first;i<end;i+=2){
                        if(a.x!=panel.Rim[i] || a.z!=panel.Rim[i+1])continue;
                        int next=i+2==end?first:i+2;
                        if(b.x==panel.Rim[next] && b.z==panel.Rim[next+1])return true;
                    }
                    first=end;
                }
            }
            return false;
        }
        void Storey(Plan plan,float lo,float hi,int col,int kind,bool glazing=false,bool detail=false,bool garage=false)
        {
            int first=0;
            float[] p=plan.Rim;
            foreach(int end in plan.End){
                for(int i=first;i<end;i+=2){
                    Vector3 a=At(p,i),b=At(p,i+2==end?first:i+2);
                    if(garage && HotelFront(a,b))continue;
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
        void Halls()
        {
            // Use the surveyed central buildings independently from the
            // outboard slips. Service vehicles travel beneath the narrower arms.
            foreach(var p in Ground)Storey(p,-3.88f,5.72f,0xaeaead,43,false,true);
            for(int i=0;i<Shell.Length;i++){
                Plan p=Shell[i];
                float h=i==0?13.97f:i==3?13.02f:i==5?10.17f:9.81f;
                Cap(p,5.68f,Shadow,43,true);
                if(high){
                    Storey(p,5.68f,6.57f,Silver,41);
                    Storey(p,6.57f,h-1.18f,i<3?0x455760:0x2e5f62,18,true);
                    Storey(p,h-1.18f,h,i<3?Pearl:0x87a1a2,41);
                    if(i==0||i==3)StoreyBand(p,h-.49f,h+.13f,Silver);
                }else Storey(p,5.68f,h,i<3?Pane:Aqua,18);
                Cap(p,h,i<3?0xb4b7b6:0x92938f,40);
            }
            foreach(var p in Fingers){
                Cap(p,5.6f,Shadow,41,true);
                Storey(p,5.6f,9.92f,0x56636c,18,high);
                Layer(p,9.92f,10.65f,Silver,41);
            }
        }
        static Vector3 Radial(float degrees)
        {
            float p=degrees*Mathf.Deg2Rad;
            return Pt(Mathf.Cos(p),Mathf.Sin(p));
        }
        static float Ridge(float t,float rise)=>4*rise*t*(1-t);
        // Crown, perimeter and end surfaces use a single radial section.
        // The low mesh removes the secondary purlins, retaining the main vault.
        void CurvedHall(Vector3 centre,float r,float span,float lo,float hi,float loY,float spring,float rise,int bays,int lights,int roof,int glass,bool glazedEdge)
        {
            int n=high?bays*4:bays*2,m=high?20:8;
            for(int i=0;i<n;i++){
                Vector3 p=Radial(Mathf.Lerp(lo,hi,(float)i/n)),q=Radial(Mathf.Lerp(lo,hi,(float)(i+1)/n));
                Vector3 a=centre+p*r,b=centre+q*r,c=centre+q*(r+span),d=centre+p*(r+span);
                Vector3 normal=(p+q).normalized;
                foreach(int k in Both){
                    Vector3 e=k<0?a:c,end=k<0?b:d;
                    Quad(e+Y(loY),end+Y(loY),end+Y(spring-.72f),e+Y(spring-.72f),glass,18);
                    Quad(e+Y(spring-.72f),end+Y(spring-.72f),end+Y(spring),e+Y(spring),Silver,41);
                    if(!high)continue;
                    Vector3 s=e+normal*(k*.07f);
                    Beam(s+Y(loY),s+Y(spring),.119f,Zinc,41,5);
                    if(i%4==1&&glazedEdge){
                        Vector3 foot=e+Y(loY+.55f);
                        Vector3 head=e+normal*(k*2.4f)+Y(spring-.31f);
                        Girder(foot,head,.93f,.86f,Limestone,43);
                    }
                }
                for(int j=0;j<m;j++){
                    float f=(float)j/m,g=(float)(j+1)/m;
                    Vector3 u=Y(spring+Ridge(f,rise)),v=Y(spring+Ridge(g,rise));
                    Vector3 x=Vector3.Lerp(a,d,f)+u,z=Vector3.Lerp(b,c,f)+u,w=Vector3.Lerp(b,c,g)+v,t=Vector3.Lerp(a,d,g)+v;
                    Vector3 e=(Y(1)-normal*(4*rise*(1-2*f)/span)).normalized;
                    Vector3 h=(Y(1)-normal*(4*rise*(1-2*g)/span)).normalized;
                    bool band=glazedEdge&&j>=m-(high?3:1);
                    QuadNormal(x,z,w,t,e,h,band?0x78959f:roof,band?18:40);
                    if(i==0)Quad(t-Y(t.y-loY),x-Y(x.y-loY),x,t,glass,18);
                    if(i==n-1)Quad(z-Y(z.y-loY),w-Y(w.y-loY),w,z,glass,18);
                    if(high&&band&&i%2==0)Beam(x,t,.071f,Silver,41,4);
                    if(high&&j==m-3)Beam(x,z,.18f,Pearl,41,6);
                }
            }
            for(int i=0;i<lights;i++){
                float t=Mathf.Lerp(lo,hi,(i+.5f)/lights);
                Vector3 v=Radial(t),side=Right(v);
                for(int j=0;j<m;j++){
                    float f=.03f+.92f*j/m,g=.03f+.92f*(j+1)/m;
                    Vector3 a=centre+v*(r+span*f)+Y(spring+Ridge(f,rise)+.54f);
                    Vector3 b=centre+v*(r+span*g)+Y(spring+Ridge(g,rise)+.54f);
                    Vector3 edge=side*(glazedEdge?1.28f:.74f);
                    Quad(a-edge,b-edge,b+edge,a+edge,0x71949b,18);
                    if(high){
                        foreach(int k in Both)Beam(a+edge*k,b+edge*k,.213f,Pearl,41,5);
                        if(j%2==0)Beam(a-edge,a+edge,.077f,Zinc,41,4);
                    }
                }
            }
        }
        static readonly float[] MainConcourse={15,-284,81,-224,193,-124,249,-111,305,-130,363,-159,391,-184,429,-218,470,-178,513,-153,566,-134,612,-96};
        void Crescent()
        {
            // The 61 m clear span has an 18 m rise. Ten linear roof lights
            // subdivide the shell above the check-in islands and buttresses.
            Vector3 p=Pt(438.91f,122.02f);
            CurvedHall(p,193.16f,61,-138.97f,-44.19f,13.47f,16.26f,18.0f,26,10,Crown,0x3d626d,true);
            for(int i=0;i<(high?48:20);i++){
                int n=high?48:20;
                Vector3 a=Radial(Mathf.Lerp(-138.97f,-44.19f,(float)i/n)),b=Radial(Mathf.Lerp(-138.97f,-44.19f,(float)(i+1)/n));
                Vector3 s=p+a*187.64f,t=p+b*187.64f;
                Quad(s+Y(11.39f),t+Y(11.39f),p+b*195.27f+Y(15.92f),p+a*195.27f+Y(15.92f),Ice,18);
                Girder(s+Y(11.47f),t+Y(11.47f),2.51f,.79f,Pearl,41);
                if(!high||i%2==0)continue;
                Vector3 o=p+a*192.04f;
                Beam(o+Y(5.78f),s+Y(11.58f),.411f,Limestone,43,7);
                Beam(s+Y(11.53f),p+a*196.43f+Y(17.5f),.304f,Pearl,41,6);
            }
            // A lower roof follows two reverse curves beside the apron.
            Course(MainConcourse,20.94f,13.63f,16.46f,0x67757d,40);
            Course(MainConcourse,21.81f,16.38f,16.92f,Pearl,41);
            Course(MainConcourse,2.21f,16.81f,17.38f,Ice,18,true,false,1.74f);
            Course(new float[]{178,-113,181,-31,65,91},13.24f,11.62f,15.51f,Silver,40);
            Arch(V(169,15.76f,-16),V(66,15.76f,91),7.39f,1.54f);
            Arch(V(6,16.88f,-287),V(182,16.88f,-130),15.26f,2.91f);
            Monitors(Pt(30,-265),Pt(172,-138),6,7.31f,9.13f,19.52f);
            // The satellite strip to the southeast has an independent, much
            // narrower boarding apron and a long inclined connector to the main body.
            Course(new float[]{567,-174,596,-175,644,-245,666,-249,789,-360},6.17f,5.57f,9.97f,Pane,18,true,true);
            Course(new float[]{567,-174,596,-175,644,-245,666,-249,789,-360},6.82f,9.88f,10.58f,Silver,41);
            Arch(V(682,10.16f,-251),V(790,10.16f,-358),9.61f,1.03f);
            Equipment(Pt(279,-122),Pt(381,-164),13.96f,8,5.65f);
            Equipment(Pt(488,-156),Pt(573,-117),13.96f,7,6.49f);
        }
        void PierF()
        {
            // A 300 m spine leads to the curved hammerhead. The endpoint
            // lounge has a radial array of glass slots above its concave side.
            Vector3 a=Pt(432.65f,-247.38f),b=Pt(424.67f,-550.03f),axis=(b-a).normalized;
            Girder(a+Y(16.82f),b+Y(16.82f),39.9f,3.07f,0x405862,18);
            Arch(a+Y(16.91f),b+Y(16.91f),21.66f,4.07f);
            Vector3 r=Right(axis);
            foreach(int k in Both){
                Vector3 s=r*k*16.87f;
                Girder(a+s+Y(18.72f),b+s+Y(18.72f),1.36f,.52f,Ice,18);
                if(!high)continue;
                for(int j=0;j<54;j++){
                    Vector3 m=Vector3.Lerp(a,b,(j+.5f)/54);
                    Beam(m+r*k*19.98f+Y(13.64f),m+r*k*19.98f+Y(17.31f),.122f,Silver,41,5);
                    if(j%3==2)Girder(m+s-axis*.103f+Y(18.83f),m+s+axis*.103f+Y(18.83f),1.82f,.71f,Pearl,41);
                }
            }
            for(int i=0;i<3;i++){
                Vector3 m=Vector3.Lerp(a,b,(i+.5f)/3);
                Girder(m-axis*10.57f+Y(21.67f),m+axis*10.57f+Y(21.67f),7.68f,1.19f,Zinc,41);
                Girder(m-axis*8.36f+Y(22.45f),m+axis*8.36f+Y(22.45f),5.23f,.91f,Ice,18);
            }
            CurvedHall(Pt(426.92f,-476.06f),79.58f,75.26f,-136.25f,-47.02f,13.72f,17.02f,4.08f,24,0,0xced2d2,Aqua,false);
            for(int i=0;i<11;i++){
                Vector3 v=Radial(-109.61f+i*3.54f),p=Pt(426.92f,-476.06f);
                for(int j=0;j<(high?9:3);j++){
                    float t=.38f*j/(high?9:3)+.13f,u=.38f*(j+1)/(high?9:3)+.13f;
                    Vector3 x=p+v*(79.58f+75.26f*t)+Y(17.55f+Ridge(t,4.08f));
                    Vector3 z=p+v*(79.58f+75.26f*u)+Y(17.55f+Ridge(u,4.08f));
                    Girder(x,z,2.57f,.73f,0x899c9f,18);
                    if(high)foreach(int k in Both)Beam(x+Right(v)*k*1.23f,z+Right(v)*k*1.23f,.154f,Silver,41,5);
                }
            }
        }
        void Three()
        {
            Vector3 centre=Pt(-106.04f,648.03f);
            CurvedHall(centre,264.46f,57.71f,-157.8f,-85.6f,12.73f,15.37f,4.43f,22,0,0x9eaba9,0x275157,false);
            // The repeated green standing-seam joints turn with the T3 roof.
            foreach(int k in Both){
                float r=k==1?269.76f:316.53f;
                int bays=high?54:16;
                for(int i=0;i<bays;i++){
                    Vector3 a=centre+Radial(-157.8f+72.2f*i/bays)*r;
                    Vector3 b=centre+Radial(-157.8f+72.2f*(i+1)/bays)*r;
                    Girder(a+Y(17.18f),b+Y(17.18f),1.07f,.46f,0x5b9193,41);
                    if(!high)continue;
                    Beam(a+Y(13.23f),a+Y(16.13f),.18f,0x416364,41,5);
                }
            }
            Vector3 v=Pt(-207,302),q=Pt(-262,112);
            Girder(v+Y(15.18f),q+Y(15.18f),29.08f,2.37f,0x36717b,18);
            Arch(v+Y(15.39f),q+Y(15.39f),15.11f,1.72f,0x9ca9a5);
            Course(new float[]{-268,113,-300,82,-275,39,-247,27},21.74f,12.9f,15.69f,0x437376,18);
            Course(new float[]{-268,113,-300,82,-275,39,-247,27},23.2f,15.6f,16.27f,Zinc,41);
            // Faceted rounded end of Pier B. The broad apron side has green
            // transoms with taller mullions instead of the T1 silver box edge.
            int n=high?30:10;
            for(int i=0;i<n;i++){
                Vector3 o=Pt(-238.66f,103.46f);
                Vector3 a=o+Radial(181+i*84f/n)*80.9f,b=o+Radial(181+(i+1)*84f/n)*80.9f;
                Facade(b,a,12.78f,16.74f,0x366168,4.07f);
                Girder(a+Y(17.36f),b+Y(17.36f),1.53f,.78f,0x689492,41);
                Triangle(o+Y(17.38f),b+Y(17.35f),a+Y(17.35f),0x93928b,40);
            }
            Arch(V(-399,13.83f,448),V(-571,13.83f,328),9.87f,1.69f,0xa0aca8);
            Course(new float[]{-399,448,-571,328},18.02f,12.76f,13.48f,Spruce,41);
            Monitors(Pt(-220,258),Pt(-254,132),6,7.83f,7.94f,16.99f);
            // Satellite A is linked by tunnel. The gap to the main terminal
            // must remain fully open to aircraft.
            Vector3 s=Pt(-834,479),e=Pt(-708,588);
            Girder(s+Y(11.32f),e+Y(11.32f),15.61f,1.33f,0x526e74,41);
            Arch(s+Y(11.64f),e+Y(11.64f),8.51f,1.03f,0xa5afab);
            Equipment(Pt(-818,495),Pt(-727,572),12.54f,7,5.13f);
            Equipment(Pt(-424,511),Pt(-402,482),13,4,4.59f);
        }
        void Towers()
        {
            // The apron tower is integral with the terminal roof. The steel
            // structure rises 49 m above level four to 68.5 m above grade.
            const float x=430.12f,z=-166.71f;
            int n=high?32:16;
            Drum(n,46.63f,46.63f,13.64f,18.79f,0x536a74,18,x,z,.423f);
            Drum(n,47.89f,47.67f,18.64f,19.5f,Crown,41,x,z,.437f);
            Drum(n,5.81f,5.84f,19.5f,43.58f,0xd2d2cd,43,x,z);
            Drum(n,5.84f,10.53f,43.58f,45.17f,Silver,41,x,z);
            Drum(n,10.53f,10.53f,45.17f,49.53f,Zinc,41,x,z);
            Drum(n,10.53f,10.53f,49.53f,51.68f,Night,18,x,z);
            Drum(n,10.53f,10.53f,51.68f,54.49f,Silver,41,x,z);
            Drum(n,7.38f,7.47f,54.49f,61.19f,Pearl,41,x,z);
            Drum(n,7.51f,8.8f,61.19f,62.02f,Seam,41,x,z);
            Drum(16,8.8f,10.69f,62.02f,66.73f,Night,18,x,z);
            Drum(16,10.72f,10.48f,66.73f,67.71f,Pearl,41,x,z);
            Drum(16,10.48f,8.37f,67.71f,68.5f,Aluminium,41,x,z);
            if(high)CrownRail(Pt(x,z),62.02f,66.73f,8.8f,10.69f,68.5f,16);
            Drum(24,7.54f,7.54f,13.92f,17.71f,Silver,41,430.01f,-209.21f);
            Drum(24,6.94f,6.94f,17.71f,17.78f,Aqua,18,430.01f,-209.21f);
            // The separate NAV CANADA cab sits between two flared volumes.
            // An angled glazed skirt, recessed band and louvred cap distinguish
            // it from the much wider, pale apron tower.
            const float a=-984.97f,b=-768.81f;
            var p=Aux[5];
            Cap(p,5.57f,Shadow,43,true);
            Storey(p,5.57f,7.48f,Pane,18,true);
            Layer(p,7.48f,8.28f,Silver,41);
            Drum(n,5.68f,5.39f,8.17f,41.11f,0xbdb9ad,43,a,b);
            Drum(n,5.39f,6.14f,41.11f,43.1f,Concrete,43,a,b);
            Drum(n,6.57f,6.59f,43.1f,44.02f,Aluminium,41,a,b);
            Drum(16,5.65f,10.52f,44.02f,52.46f,0x376676,18,a,b);
            Drum(16,10.52f,12.49f,52.46f,57.18f,0x2a4759,18,a,b);
            Drum(16,12.49f,12.49f,57.18f,58.08f,0x466271,41,a,b);
            Drum(16,12.49f,7.52f,58.08f,61.34f,0x467680,41,a,b);
            Drum(16,6.54f,7.81f,61.34f,64.69f,0x233b50,18,a,b);
            Drum(16,7.85f,7.61f,64.69f,65.51f,Aluminium,41,a,b);
            if(!high)return;
            CrownRail(Pt(a,b),61.34f,64.69f,6.54f,7.81f,65.52f,16);
            for(int i=0;i<16;i++){
                Vector3 v=Pt(a,b),u=Radial(i*22.5f);
                Beam(v+u*5.65f+Y(44.02f),v+u*10.57f+Y(52.46f),.17f,Silver,41,5);
                Beam(v+u*10.56f+Y(52.46f),v+u*12.53f+Y(57.26f),.16f,Seam,41,5);
                Beam(v+u*12.49f+Y(58.08f),v+u*7.51f+Y(61.34f),.12f,Slate,41,5);
            }
            for(int i=1;i<4;i++)Drum(16,12.56f-1.24f*i,12.49f-1.24f*i,58.08f+.814f*i,58.16f+.814f*i,Shadow,41,a,b);
            Edges(p,8.57f,.55f,.51f,Silver);
            for(int j=0;j<p.End[0];j+=2){
                Vector3 g=At(p.Rim,j),q=At(p.Rim,j+2==p.End[0]?0:j+2);
                int posts=Mathf.FloorToInt((g-q).magnitude/5.4f);
                for(int i=0;i<posts;i++){
                    Vector3 f=Vector3.Lerp(g,q,(i+.5f)/posts)-Right(q-g)*.19f;
                    Beam(f-Y(1.34f),f+Y(7.49f),.24f,Concrete,43,5);
                }
            }
            Equipment(Pt(-1008,-749),Pt(-992,-732),8.26f,3,5.81f);
            Equipment(Pt(-974,-774),Pt(-954,-756),8.26f,3,5.44f);
        }
        void CrownRail(Vector3 o,float h,float top,float r,float end,float roof,int count)
        {
            for(int i=0;i<count;i++){
                Vector3 v=Radial(i*360f/count),w=Radial((i+1)*360f/count);
                Beam(o+v*r+Y(h),o+v*end+Y(top),.148f,Seam,41,5);
                Beam(o+v*(end*.74f)+Y(roof),o+v*(end*.74f)+Y(roof+(i%3==0?3.16f:1.21f)),.088f,Aluminium,41,5);
                Beam(o+v*(end*.74f)+Y(roof+1.13f),o+w*(end*.74f)+Y(roof+1.13f),.064f,Pearl,41,4);
            }
            Beam(o+Y(roof-.06f),o+Y(roof+5.84f),.122f,Silver,41,7);
            Drum(8,.21f,.19f,roof+5.81f,roof+6.22f,Ruby,42,o.x,o.z);
        }
        void Garages()
        {
            foreach(var p in Walls)Storey(p,-3.81f,5.68f,0x50585c,43);
            foreach(var p in LowDeck){
                Storey(p,5.66f,19.27f,0x424e54,43,garage:true);
                for(int i=2;i<=6;i+=high?1:2)Edges(p,i*3.15f,.81f,.35f,Limestone);
            }
            for(int j=0;j<2;j++){
                Plan p=Aux[j];
                float y=j==0?22.19f:19.84f;
                Cap(p,5.63f,Shadow,43,true);
                Cap(p,19.27f,0x697479,43,true);
                Layer(p,19.27f,y,0x737d81,43);
                Edges(p,y,1.13f,.54f,Pearl);
                if(high)Stalls(p,y,j==0?Pt(.725f,.688f):Pt(.857f,-.515f));
            }
            // Terminal 1's perforated screen wraps around the curved
            // garage front. The ramp and stair penthouses sit back from it.
            Layer(Aux[7],22.17f,28.32f,Zinc,40);
            Layer(Aux[8],22.14f,25.72f,0x9ca8a8,40);
            if(high){
                StoreyBand(Aux[7],27.91f,28.59f,Silver);
                StoreyBand(Aux[8],25.46f,25.99f,Silver);
                for(int j=0;j<Aux[0].End[0];j+=2){
                    float[] rim=Aux[0].Rim;
                    Vector3 a=At(rim,j),b=At(rim,j+2==Aux[0].End[0]?0:j+2);
                    if((a+b).x<727||((a+b).z>290&&(a+b).x<1031))continue;
                    Vector3 d=-Right(b-a)*.66f;
                    for(int i=0;i<13;i++){
                        Vector3 x=a+d+Y(6.14f+1.19f*i),v=b+d+Y(6.14f+1.19f*i);
                        Quad(x,v,v+Y(.94f),x+Y(.94f),i%3==0?0xbcc4c7:0xd0d3d0,41);
                    }
                }
            }
            Plan hotel=Aux[2];
            // The Sheraton occupies part of the garage. The open slots in the
            // lower wall are aligned to the two Terminal Link running channels.
            foreach(Plan lower in Hotel)Storey(lower,5.66f,19.27f,0x538086,18,high);
            Cap(hotel,19.31f,Shadow,43,true);
            Storey(hotel,19.31f,37.11f,0x44767c,18,true);
            Layer(hotel,37.11f,38.08f,Silver,41);
            for(int i=0;i<6;i+=high?1:2)Edges(hotel,20.61f+i*3.28f,.97f,.43f,0xb8b4a5);
            if(high){
                Equipment(Pt(-242,500),Pt(-198,472),38.02f,5,4.51f);
                Edges(hotel,38.47f,.57f,.52f,Silver);
                for(int j=0;j<hotel.End[0];j+=2){
                    Vector3 a=At(hotel.Rim,j),b=At(hotel.Rim,j+2==hotel.End[0]?0:j+2),d=-Right(b-a);
                    int n=Mathf.FloorToInt((b-a).magnitude/4.01f);
                    for(int i=0;i<n;i++){
                        Vector3 o=Vector3.Lerp(a,b,(i+.51f)/n)+d*.19f;
                        Girder(o-d*.38f+Y(37.26f),o+d*.43f+Y(37.26f),.42f,17.72f,0xa49883,43);
                    }
                }
            }
            Cap(Aux[6],5.64f,Seam,43,true);
            Storey(Aux[6],5.64f,10.2f,Aqua,18,true);
            Layer(Aux[6],10.19f,11.11f,Zinc,40);
            for(int i=0;i<Walks.Length;i++){
                float[] path=Walks[i];
                float h=i<4?10.32f:i==6?8.13f:i==7?8.39f:8.63f;
                float w=i==7?7.44f:i<4?6.2f:6.18f;
                Course(path,w,h-1.08f,h+.08f,Concrete,43,false,true);
                Course(path,w-.28f,h+.06f,h+3.92f,0x395e69,18);
                Course(path,w+.52f,h+3.8f,h+4.41f,Pearl,41);
                if(!high)continue;
                for(int j=2;j<path.Length;j+=2){
                    Vector3 a=At(path,j-2),b=At(path,j),r=Right(b-a);
                    int n=Mathf.CeilToInt((a-b).magnitude/4.02f);
                    for(int q=0;q<n;q++)foreach(int sign in Both){
                        Vector3 p=Vector3.Lerp(a,b,(q+.5f)/n)+r*sign*(w*.5f-.06f);
                        Beam(p+Y(h),p+Y(h+3.93f),.131f,Pearl,41,5);
                    }
                }
            }
        }
        void Edges(Plan p,float y,float h,float off,int tint)
        {
            int end=p.End[0];
            for(int j=0;j<end;j+=2){
                Vector3 a=At(p.Rim,j),b=At(p.Rim,j+2==end?0:j+2);
                Vector3 e=-Right(b-a)*off+Y(y);
                Quad(a+e-Y(h),b+e-Y(h),b+e,a+e,tint,43);
                Quad(a+e,b+e,b+Y(y),a+Y(y),Silver,43);
            }
        }
        void Stalls(Plan p,float y,Vector3 axis)
        {
            Vector3 v=Right(axis),o=p==Aux[0]?Pt(391,122):Pt(-155,513);
            for(int i=-13;i<=13;i++)for(int j=-66;j<=66;j++){
                Vector3 point=o+v*(15.9f*i)+axis*(j*2.91f);
                Vector3 a=point+v*5.17f,b=point-v*5.17f;
                if(!p.Has(a.x,a.z)||!p.Has(b.x,b.z)||!p.Has(point.x,point.z))continue;
                if(p==Aux[1]&&Aux[2].Has(point.x,point.z))continue;
                if(p==Aux[0]&&(Aux[7].Has(point.x,point.z)||Aux[8].Has(point.x,point.z)))continue;
                Vector3 e=axis*.088f;
                a+=Y(y+.079f);b+=Y(y+.079f);
                Quad(b+e,a+e,a-e,b-e,0xd8c789,42);
                if(j%15!=4||i%2==1)continue;
                Beam(point+Y(y),point+Y(y+5.59f),.11f,Seam,41,5);
                Girder(point-v*.93f+Y(y+5.68f),point+v*.93f+Y(y+5.68f),.38f,.24f,Zinc,41);
            }
        }
        void Trains()
        {
            // Independently mapped tracks spread around the island platforms.
            // A second, higher deck carries the two UP Express approaches over
            // the cable lines before turning north along the access motorway.
            for(int i=0;i<Lines.Length;i++){
                float[] railway=Lines[i];
                bool up=i>=2;
                float h=up?22.68f:14.62f,width=up?4.09f:3.02f;
                Course(railway,width,h-1.04f,h,Concrete,43,true,true);
                Course(railway,width*.61f,h-2.08f,h-.99f,Limestone,43,false,true);
                if(high)foreach(int k in Both){
                    Course(railway,.132f,h-.03f,h+.14f,0x747572,41,true,false,k*.72f);
                    Course(railway,.17f,h-.24f,h+.21f,Silver,41,true,false,k*(width*.49f));
                }
                float[] path=Bents[i];
                for(int j=0;j<path.Length;j+=4){
                    Vector3 p=At(path,j),axis=Right(At(path,j+2)-p);
                    Beam(p-Y(3.19f),p+Y(h-2.23f),.91f,Limestone,43,high?10:5);
                    Girder(p-axis*1.95f+Y(h-1.62f),p+axis*1.95f+Y(h-1.62f),1.96f,1.25f,Concrete,43);
                    if(high)foreach(int k in Both)Beam(p+Y(h-5.79f),p+axis*k*1.44f+Y(h-2.32f),.42f,Concrete,43,6);
                }
            }
            for(int i=3;i<=4;i++){
                var platform=Aux[i];
                Layer(platform,13.86f,15.43f,Silver,43);
                Cap(platform,13.86f,Seam,43,true);
            }
            CablePlatform(Pt(309.84f,90.59f),Pt(349.79f,48.11f),10.47f);
            CablePlatform(Pt(-255.16f,477.91f),Pt(-207.49f,445.11f),9.53f);
            // The terminal end has solid vertical circulation beside the
            // existing garage. Its glass lift joins both stacked transit decks.
            Vector3 a=Pt(238.54f,166.14f),b=Pt(306.82f,94.12f);
            Vector3 d=(b-a).normalized,r=Right(d);
            Girder(a+Y(23.86f),b+Y(23.86f),7.63f,1.68f,Silver,43);
            Girder(b+Y(24.04f),b+d*19.15f+Y(24.04f),6.92f,2.11f,Seam,41);
            Girder(b+d*9+Y(30.39f),b+d*21+Y(30.39f),6.87f,15.14f,Aqua,18);
            Girder(b+d*8.58f+Y(30.92f),b+d*21.41f+Y(30.92f),7.73f,.79f,Pearl,41);
            foreach(int k in Both){
                Vector3 s=r*k;
                Girder(a+s*3.54f+Y(23.93f),b+s*3.54f+Y(23.93f),.29f,.12f,0xd6b26b,42);
                // Black metal upper fascia over the exposed timber soffit.
                Girder(a+s*7.12f-d*6.22f+Y(32.61f),b+s*7.12f+d*4.61f+Y(32.61f),.52f,4.25f,Shadow,41);
                Girder(a+s*4.14f-d*6.24f+Y(32.61f),b+s*4.14f+d*4.62f+Y(32.61f),6.38f,.64f,Slate,41);
                Girder(a+s*4.14f-d*5.81f+Y(31.95f),b+s*4.14f+d*4.35f+Y(31.95f),6.28f,.23f,0xb08a61,40);
                if(!high)continue;
                Letters(a+s*7.43f+d*12.71f+Y(30.55f),s);
                // The UP Express transfer deck is a triangulated steel truss
                // with a clear separation above the lower cable guideways.
                Vector3 x=a+s*7.89f,y=b+s*7.89f;
                Girder(x+Y(19.83f),y+Y(19.83f),.33f,.36f,Slate,41);
                Girder(x+Y(21.69f),y+Y(21.69f),.37f,.34f,Aluminium,41);
                for(int j=0;j<26;j++){
                    Vector3 q=Vector3.Lerp(x,y,j/26f),v=Vector3.Lerp(x,y,(j+1)/26f);
                    Beam(q+Y(19.73f),v+Y(21.55f),.121f,Silver,41,5);
                    Beam(q+Y(21.55f),v+Y(19.73f),.121f,Silver,41,5);
                    Beam(q+Y(19.76f),q+Y(21.53f),.095f,Aluminium,41,5);
                }
                for(int j=0;j<19;j++){
                    Vector3 q=Vector3.Lerp(a,b,(j+.5f)/19)+s*3.71f;
                    Beam(q+Y(24.03f),q-s*.74f+Y(30.53f),.086f,Silver,41,5);
                }
                Girder(a+s*3.71f+Y(25.57f),b+s*3.71f+Y(25.57f),.14f,1.66f,0x466471,18);
                Girder(a+s*2.67f+Y(30.52f),b+s*2.67f+Y(30.52f),.29f,1.36f,0x324d54,18);
            }
            Girder(a-d*5.66f+Y(32.36f),b+d*4.28f+Y(32.36f),2.14f,.53f,Ice,18);
            for(int i=0;i<11;i++){
                Vector3 p=Vector3.Lerp(a,b,(i+.36f)/11);
                Beam(p+Y(23.71f),p+Y(31.96f),.23f,Zinc,41,high?8:4);
                foreach(int k in Both)Beam(p+Y(27.32f),p+r*k*5.21f+Y(31.95f),.178f,Silver,41,high?6:4);
                if(!high)continue;
                foreach(int sign in Both)Girder(p+r*7.41f*sign-d*.05f+Y(32.52f),p+r*7.41f*sign+d*.05f+Y(32.52f),.092f,4.12f,Seam,41);
            }
        }
        void CablePlatform(Vector3 a,Vector3 b,float width)
        {
            Vector3 axis=(b-a).normalized,r=Right(axis);
            Girder(a+Y(20.09f),b+Y(20.09f),width,.68f,Pearl,41);
            foreach(int k in Both){
                Vector3 d=r*k*(width*.5f-.31f);
                Girder(a+d+Y(19.52f),b+d+Y(19.52f),.38f,4.31f,Aqua,18);
                if(!high)continue;
                for(int j=0;j<12;j++){
                    Vector3 p=Vector3.Lerp(a,b,(j+.5f)/12)+d;
                    Beam(p+Y(15.29f),p+Y(19.66f),.103f,Aluminium,41,5);
                }
            }
        }
        // Plain UP station initials. A viewer on +Z reads from +X towards
        // -X. Construct an exterior basis separately for each side.
        void Letters(Vector3 centre,Vector3 outward)
        {
            Vector3 right=-Right(outward),up=Y(1);
            int[] mask={17,17,17,17,17,17,14,30,17,17,30,16,16,16};
            for(int i=0;i<14;i++)for(int j=0;j<5;j++){
                if((mask[i]&(16>>j))==0)continue;
                Vector3 c=centre+right*((i/7*6+j-5)*.42f)+up*((3-i%7)*.41f);
                Vector3 w=right*.213f,h=up*.209f;
                Quad(c-w-h,c-w+h,c+w+h,c+w-h,Pearl,42);
            }
        }
        void Infield()
        {
            foreach(Plan p in WestBase)Storey(p,-3.76f,5.65f,Concrete,43,false,true);
            var shell=Remote[0];
            Cap(shell,5.63f,Seam,43,true);
            Storey(shell,5.63f,10.48f,0x51646b,18,true);
            Layer(shell,10.48f,12.06f,Zinc,40);
            // The three legs of the U form an apron-facing gallery around a
            // service yard. All coordinates here are relative to the Infield.
            Vector3 a=Pt(-90.2f,-26.15f),b=Pt(32.41f,89.37f),v=Right(b-a);
            Girder(a+Y(14.36f),b+Y(14.36f),17.54f,2.39f,0x737d7e,40);
            Girder(a+Y(14.86f),b+Y(14.86f),18.51f,.59f,Silver,41);
            Girder(a+Y(13.51f),a+v*92+Y(13.51f),11.68f,1.49f,Limestone,43);
            Girder(b+Y(13.51f),b+v*95+Y(13.51f),11.68f,1.49f,Limestone,43);
            if(!high)return;
            StoreyBand(shell,10.23f,10.84f,Pearl);
            Equipment(a,b,14.81f,13,5.43f);
            foreach(Vector3 o in new[]{a,b})Equipment(o+v*23,o+v*87,13.48f,5,4.5f);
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
        void Boarding(bool infield=false)
        {
            foreach(var path in (infield?WestStems:Fixed)){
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
            foreach(var path in (infield?WestArms:Arms)){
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
            if(east< -1681||east>864||north< -828||north>759)return false;
            if(east< -1231){
                east-=InfieldX;
                north-=InfieldZ;
                if(Remote[0].Has(east,north))return true;
                foreach(var p in WestStems)if(NearPath(p,east,north,3.3f))return true;
                foreach(var p in WestArms)if(NearPath(p,east,north,2.45f))return true;
                return false;
            }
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
        static readonly float[][] Fixed={
            new float[]{388.34f,-273.85f,386.87f,-273.82f,382.17f,-273.92f},
            new float[]{374.27f,-331.33f,372.86f,-331.29f,371.46f,-331.29f},
            new float[]{375.27f,-357.28f,373.81f,-357.28f,372.11f,-357.28f},
            new float[]{27.90f,123.86f,26.89f,122.87f,25.49f,121.47f},
            new float[]{37.86f,101.06f,38.14f,99.63f,38.64f,97.33f},
            new float[]{66.52f,33.96f,68.83f,33.26f,69.83f,32.16f},
            new float[]{66.01f,34.10f,65.22f,33.34f,64.92f,32.44f},
            new float[]{108.74f,-7.23f,107.70f,-8.20f,104.90f,-10.60f},
            new float[]{137.88f,-72.40f,137.98f,-73.80f,138.08f,-75.70f},
            new float[]{101.09f,-129.16f,99.67f,-128.94f,97.27f,-128.54f},
            new float[]{61.77f,-163.37f,60.83f,-162.34f,57.83f,-159.74f},
            new float[]{27.59f,-183.24f,25.89f,-182.63f,22.99f,-180.03f},
            new float[]{-12.32f,-223.62f,-13.55f,-224.36f,-15.26f,-225.05f},
            new float[]{-37.36f,-256.84f,-38.68f,-256.33f,-43.98f,-254.43f},
            new float[]{-25.12f,-310.11f,-25.85f,-311.48f,-26.05f,-312.68f},
            new float[]{-25.76f,-309.30f,-27.17f,-309.80f,-30.47f,-310.10f},
            new float[]{35.02f,-343.45f,35.46f,-343.28f,37.36f,-343.48f},
            new float[]{30.25f,-347.84f,30.62f,-348.89f,32.45f,-349.11f},
            new float[]{-0.56f,-356.15f,-1.18f,-357.44f,-1.35f,-359.27f},
            new float[]{2.61f,-357.68f,3.80f,-358.48f,5.40f,-359.38f},
            new float[]{-31.15f,-293.92f,-32.33f,-294.73f,-34.03f,-295.44f},
            new float[]{79.36f,-307.69f,79.96f,-309.09f,81.46f,-310.79f},
            new float[]{120.66f,-279.05f,121.65f,-280.08f,123.11f,-281.20f},
            new float[]{134.92f,-251.87f,135.84f,-252.96f,137.68f,-253.03f},
            new float[]{157.88f,-229.98f,159.16f,-229.30f,159.73f,-227.55f},
            new float[]{194.24f,-182.79f,195.04f,-183.78f,196.83f,-183.37f},
            new float[]{243.40f,-178.87f,244.79f,-179.46f,246.60f,-179.80f},
            new float[]{293.06f,-195.01f,293.74f,-197.14f,295.55f,-197.47f},
            new float[]{335.52f,-219.14f,336.21f,-220.56f,337.88f,-221.34f},
            new float[]{384.37f,-424.35f,382.90f,-424.35f,377.40f,-424.35f},
            new float[]{346.07f,-500.34f,344.67f,-500.02f,341.17f,-499.92f},
            new float[]{299.27f,-525.51f,297.83f,-525.16f,294.13f,-525.06f},
            new float[]{251.17f,-552.01f,249.71f,-551.94f,245.01f,-551.94f},
            new float[]{260.81f,-552.37f,260.81f,-553.81f,260.81f,-555.51f},
            new float[]{272.92f,-579.06f,271.50f,-579.01f,266.10f,-579.01f},
            new float[]{287.26f,-613.14f,287.73f,-614.51f,288.39f,-616.22f},
            new float[]{291.52f,-611.68f,291.98f,-613.05f,293.01f,-614.58f},
            new float[]{334.06f,-651.56f,334.71f,-653.49f,334.74f,-655.33f},
            new float[]{336.27f,-646.85f,337.56f,-647.46f,338.62f,-648.96f},
            new float[]{403.32f,-667.08f,404.72f,-667.26f,406.04f,-668.54f},
            new float[]{404.25f,-659.73f,405.66f,-659.91f,407.33f,-660.67f},
            new float[]{458.88f,-662.66f,458.42f,-664.27f,459.22f,-666.27f},
            new float[]{508.66f,-643.39f,509.96f,-642.74f,511.76f,-641.94f},
            new float[]{509.61f,-646.18f,508.84f,-647.57f,507.64f,-648.07f},
            new float[]{554.81f,-627.38f,556.21f,-627.73f,557.90f,-627},
            new float[]{589.91f,-583.58f,591.35f,-583.25f,593.19f,-583.27f},
            new float[]{581.47f,-562.48f,581.49f,-561.07f,580.61f,-559.45f},
            new float[]{545.80f,-530.18f,545.81f,-528.73f,546.13f,-526.92f},
            new float[]{488.20f,-493.08f,488.24f,-491.65f,488.34f,-489.15f},
            new float[]{472.39f,-414.61f,472.39f,-413.18f,472.49f,-409.08f},
            new float[]{476.76f,-439.13f,478.16f,-439.15f,479.70f,-438.14f},
            new float[]{479.18f,-342.41f,480.67f,-341.02f,482.39f,-340.37f},
            new float[]{473.86f,-367.24f,475.30f,-367.27f,477.10f,-366.91f},
            new float[]{475.91f,-312.31f,477.32f,-312.34f,478.83f,-311.28f},
            new float[]{476.66f,-263.01f,478.05f,-261.60f,479.83f,-261.13f},
            new float[]{525.59f,-226.87f,527.19f,-226.67f,528.94f,-226.10f},
            new float[]{574.65f,-197.49f,576.07f,-197.19f,577.27f,-197.29f},
            new float[]{725.01f,-244.61f,726.04f,-243.63f,725.91f,-241.79f},
            new float[]{752.92f,-274.14f,753.95f,-273.19f,753.70f,-271.37f},
            new float[]{780.68f,-303.51f,781.70f,-302.55f,781.56f,-300.72f},
            new float[]{808.29f,-332.76f,809.32f,-331.81f,809.46f,-329.97f},
            new float[]{-327.45f,89.90f,-328.65f,89.10f,-330.06f,87.92f},
            new float[]{-298.94f,118.23f,-299.99f,119.25f,-301.36f,120.48f},
            new float[]{-311.05f,31.44f,-311.94f,30.31f,-312.34f,29.21f},
            new float[]{-277.07f,8.17f,-277.61f,6.85f,-278.04f,5.06f},
            new float[]{-250.13f,-22.03f,-248.71f,-22.15f,-245.71f,-23.25f},
            new float[]{-247.52f,8.04f,-246.09f,7.92f,-243.99f,7.62f},
            new float[]{-225.23f,10.90f,-222.31f,2.07f,-220.49f,1.80f},
            new float[]{-225.78f,48.64f,-224.36f,48.88f,-223.11f,50.23f},
            new float[]{-222.75f,128.88f,-221.38f,128.45f,-219.64f,127.85f},
            new float[]{-270.30f,190.51f,-271.66f,190.99f,-275.46f,192.19f},
            new float[]{-212.41f,163.51f,-211.02f,163.11f,-209.21f,162.77f},
            new float[]{-205.50f,186.45f,-204.13f,186.10f,-202.73f,185.70f},
            new float[]{-189.11f,241.01f,-187.70f,240.57f,-186.08f,241.44f},
            new float[]{-173.48f,273.98f,-172.08f,273.50f,-170.24f,273.54f},
            new float[]{-245.29f,273.74f,-246.60f,274.25f,-250.40f,275.65f},
            new float[]{-262.63f,216.16f,-264.04f,216.40f,-267.14f,217.70f},
            new float[]{-295.30f,363.79f,-296.10f,362.61f,-297.08f,361.05f},
            new float[]{-324.46f,384.72f,-325.42f,383.51f,-326.58f,382.08f},
            new float[]{-357.47f,414.98f,-358.55f,413.87f,-359.93f,412.65f},
            new float[]{-440.88f,500.88f,-442.22f,500.28f,-446.72f,497.98f},
            new float[]{-460.66f,420.93f,-461.52f,422.21f,-462.54f,423.74f},
            new float[]{-495.15f,397.51f,-496.08f,398.88f,-497.12f,400.39f},
            new float[]{-537.05f,369.05f,-538.06f,370.54f,-539.30f,371.90f},
            new float[]{-573.55f,347.60f,-574.39f,348.81f,-575.38f,350.36f},
            new float[]{-586.55f,333.06f,-588.01f,333.24f,-589.85f,333.20f},
            new float[]{-582.89f,322.26f,-584.02f,321.46f,-585.41f,320.27f},
            new float[]{-574.16f,309.94f,-575.35f,309.10f,-576.92f,308.15f},
            new float[]{-564.94f,305.54f,-565.17f,304.11f,-565.58f,302.31f},
            new float[]{-546.75f,315.30f,-545.94f,314.14f,-545,312.56f},
            new float[]{-519.41f,349.67f,-518.58f,348.52f,-517.53f,347.01f},
            new float[]{-460.59f,391.78f,-459.75f,390.62f,-458.66f,389.14f},
            new float[]{-437.43f,570.37f,-438.84f,570.14f,-443.74f,571.04f},
            new float[]{-416.57f,597.06f,-417.95f,596.86f,-419.77f,596.56f},
            new float[]{-298.94f,118.23f,-299.99f,119.25f,-301.83f,119.28f},
            new float[]{-699.81f,583.63f,-698.85f,582.58f,-695.45f,579.08f},
            new float[]{-746.12f,544.34f,-745.16f,543.34f,-741.96f,539.64f},
            new float[]{-780.70f,511.03f,-779.75f,510.04f,-775.85f,506.74f},
            new float[]{-825.62f,467.75f,-824.67f,466.76f,-820.87f,463.46f},
            new float[]{-835.36f,466.02f,-835.99f,464.57f,-835.69f,458.97f}
        };
        static readonly float[][] Arms={
            new float[]{382.17f,-273.92f,368.67f,-294.42f,367.87f,-298.42f},
            new float[]{371.46f,-331.29f,362.96f,-348.29f,363.26f,-352.69f},
            new float[]{372.11f,-357.28f,372.21f,-382.58f},
            new float[]{25.49f,121.47f,22.39f,105.37f,23.19f,101.07f},
            new float[]{38.64f,97.33f,22.74f,73.93f,24.54f,71.53f},
            new float[]{69.83f,32.16f,71.83f,10.96f,73.43f,7.86f},
            new float[]{64.92f,32.44f,63.42f,6.34f,65.42f,3.44f},
            new float[]{104.90f,-10.60f,118.50f,-33.10f},
            new float[]{138.08f,-75.70f,126.18f,-84.90f,124.58f,-88},
            new float[]{97.27f,-128.54f,82.97f,-149.34f,79.87f,-150.84f},
            new float[]{57.83f,-159.74f,30.23f,-159.94f,26.23f,-162.84f},
            new float[]{22.99f,-180.03f,-9.91f,-188.13f,-12.41f,-190.33f},
            new float[]{-15.26f,-225.05f,-34.15f,-232.66f,-36.25f,-234.96f},
            new float[]{-43.98f,-254.43f,-63.88f,-256.33f,-65.18f,-259.53f},
            new float[]{-26.05f,-312.68f,-21.15f,-330.08f,-17.95f,-333.78f},
            new float[]{-30.47f,-310.10f,-28.97f,-340.20f,-25.87f,-343.20f},
            new float[]{37.36f,-343.48f,55.16f,-344.28f,58.96f,-342.78f},
            new float[]{32.45f,-349.11f,59.62f,-352.39f,63.62f,-350.29f},
            new float[]{-1.35f,-359.27f,-4.48f,-393.14f,-1.08f,-394.44f},
            new float[]{5.40f,-359.38f,9.90f,-380.68f,12.90f,-381.28f},
            new float[]{-34.03f,-295.44f,-64.23f,-307.93f,-63.33f,-312.03f},
            new float[]{81.46f,-310.79f,98.76f,-321.39f,102.46f,-319.79f},
            new float[]{123.11f,-281.20f,132.35f,-288.28f,135.95f,-287.08f},
            new float[]{137.68f,-253.03f,154.94f,-253.76f,157.74f,-251.66f},
            new float[]{159.73f,-227.55f,165.16f,-210.90f,168.06f,-207.60f},
            new float[]{196.83f,-183.37f,215.64f,-179.08f},
            new float[]{246.60f,-179.80f,266.39f,-183.56f},
            new float[]{295.55f,-197.47f,307.54f,-199.64f,311.24f,-201.44f},
            new float[]{337.88f,-221.34f,354.11f,-228.96f,357.11f,-232.16f},
            new float[]{377.40f,-424.35f,368.30f,-447.55f,366.30f,-449.85f},
            new float[]{341.17f,-499.92f,322.07f,-486.12f,319.27f,-487.72f},
            new float[]{294.13f,-525.06f,275.43f,-519.46f,272.73f,-523.16f},
            new float[]{245.01f,-551.94f,224.41f,-554.84f,223.31f,-557.34f},
            new float[]{260.81f,-555.51f,231.61f,-566.41f,229.41f,-569.61f},
            new float[]{266.10f,-579.01f,255,-597.11f,255.80f,-600.61f},
            new float[]{288.39f,-616.22f,296.43f,-637.01f,298.23f,-638.61f},
            new float[]{293.01f,-614.58f,305.48f,-633.15f,306.98f,-634.85f},
            new float[]{334.74f,-655.33f,335.01f,-673.59f,338.41f,-674.49f},
            new float[]{338.62f,-648.96f,347.86f,-661.96f,350.96f,-663.06f},
            new float[]{406.04f,-668.54f,416.42f,-678.66f,420.72f,-680.26f},
            new float[]{407.33f,-660.67f,417.46f,-665.31f,421.76f,-665.41f},
            new float[]{459.22f,-666.27f,474.82f,-679.97f,478.72f,-679.77f},
            new float[]{511.76f,-641.94f,525.86f,-645.14f,528.86f,-643.44f},
            new float[]{507.64f,-648.07f,527.44f,-658.27f,530.44f,-656.87f},
            new float[]{557.90f,-627,577.61f,-618.53f,580.31f,-614.53f},
            new float[]{593.19f,-583.27f,614.05f,-583.45f,614.85f,-580.35f},
            new float[]{580.61f,-559.45f,573.19f,-545.67f,568.89f,-542.97f},
            new float[]{546.13f,-526.92f,549.81f,-506.03f,547.21f,-503.23f},
            new float[]{488.34f,-489.15f,502.34f,-472.35f,500.74f,-469.05f},
            new float[]{472.49f,-409.08f,491.29f,-401.88f,491.69f,-397.58f},
            new float[]{479.70f,-438.14f,495.16f,-427.95f,495.26f,-423.85f},
            new float[]{482.39f,-340.37f,507.17f,-331.02f,507.37f,-327.52f},
            new float[]{477.10f,-366.91f,506.80f,-361.07f,506.80f,-357.87f},
            new float[]{478.83f,-311.28f,503.12f,-294.34f,503.22f,-290.74f},
            new float[]{479.83f,-261.13f,499.05f,-256.10f,500.85f,-252.10f},
            new float[]{528.94f,-226.10f,550.99f,-218.97f,553.49f,-217.17f},
            new float[]{577.27f,-197.29f,587.57f,-208.39f,590.87f,-208.79f},
            new float[]{725.91f,-241.79f,723.74f,-209.93f,720.84f,-207.43f},
            new float[]{753.70f,-271.37f,750.95f,-251.39f,748.35f,-248.69f},
            new float[]{781.56f,-300.72f,779.70f,-277.25f,776.80f,-274.45f},
            new float[]{809.46f,-329.97f,810.52f,-315.61f,807.72f,-313.01f},
            new float[]{-330.06f,87.92f,-348.75f,72.40f,-347.55f,69.80f},
            new float[]{-301.36f,120.48f,-313.19f,131.25f,-331.49f,134.85f,-332.99f,130.85f},
            new float[]{-312.34f,29.21f,-306.54f,14.61f},
            new float[]{-278.04f,5.06f,-281.71f,-10.25f,-277.91f,-12.65f},
            new float[]{-245.71f,-23.25f,-236.41f,-34.35f,-232.71f,-32.55f},
            new float[]{-243.99f,7.62f,-238.39f,-13.68f,-234.69f,-13.78f},
            new float[]{-220.49f,1.80f,-205.51f,-0.43f,-202.91f,2.67f},
            new float[]{-223.11f,50.23f,-213.56f,60.48f,-213.56f,64.48f},
            new float[]{-219.64f,127.85f,-206.98f,123.45f,-205.48f,127.35f},
            new float[]{-275.46f,192.19f,-291.96f,168.59f},
            new float[]{-209.21f,162.77f,-190.82f,159.31f,-189.32f,162.41f},
            new float[]{-202.73f,185.70f,-184.93f,213.20f},
            new float[]{-186.08f,241.44f,-169.50f,250.37f,-168.10f,254.37f},
            new float[]{-170.24f,273.54f,-138.28f,274.30f,-137.18f,277.60f},
            new float[]{-250.40f,275.65f,-269,275.75f,-270.90f,272.35f},
            new float[]{-267.14f,217.70f,-288.54f,227.60f,-290.14f,225.40f},
            new float[]{-297.08f,361.05f,-304.60f,349.01f,-282.30f,320.41f},
            new float[]{-326.58f,382.08f,-336.62f,369.71f,-320.62f,349.91f},
            new float[]{-359.93f,412.65f,-372.15f,401.87f,-359.85f,382.57f},
            new float[]{-446.72f,497.98f,-452.22f,482.18f},
            new float[]{-462.54f,423.74f,-466.62f,429.91f,-490.32f,435.31f,-493.72f,433.01f},
            new float[]{-497.12f,400.39f,-501.18f,406.28f,-524.48f,411.08f,-527.18f,408.98f},
            new float[]{-539.30f,371.90f,-542.96f,375.94f,-566.16f,384.44f,-569.26f,382.44f},
            new float[]{-575.38f,350.36f,-578.19f,354.81f,-607.09f,358.81f,-610.49f,355.91f},
            new float[]{-589.85f,333.20f,-596.81f,333.04f,-620.51f,328.94f,-620.71f,325.04f},
            new float[]{-585.41f,320.27f,-602.42f,305.66f,-601.22f,302.66f},
            new float[]{-576.92f,308.15f,-581.95f,305.10f,-583.85f,280.70f,-581.35f,278.60f},
            new float[]{-565.58f,302.31f,-566.87f,296.61f,-555.17f,269.21f,-552.07f,268.61f},
            new float[]{-545,312.56f,-542.24f,307.94f,-518.64f,297.34f,-514.64f,299.24f},
            new float[]{-517.53f,347.01f,-514.08f,342.12f,-486.18f,339.82f,-483.68f,342.22f},
            new float[]{-458.66f,389.14f,-455.15f,384.42f,-423.55f,386.22f},
            new float[]{-443.74f,571.04f,-473.64f,569.74f,-473.74f,566.34f},
            new float[]{-419.77f,596.56f,-424.55f,595.76f,-445.05f,602.06f,-446.85f,599.46f},
            new float[]{-301.83f,119.28f,-325.59f,119.75f,-326.79f,116.05f},
            new float[]{-695.45f,579.08f,-674.15f,578.28f,-671.85f,580.38f},
            new float[]{-741.96f,539.64f,-715.36f,536.34f,-712.66f,539.14f},
            new float[]{-775.85f,506.74f,-749.15f,515.34f,-744.15f,515.54f},
            new float[]{-820.87f,463.46f,-797.27f,472.76f,-794.37f,475.46f},
            new float[]{-835.69f,458.97f,-824.49f,440.47f,-821.89f,441.87f}
        };
        static readonly float[][] WestArms={
            new float[]{108.01f,30.74f,132.41f,51.83f},
            new float[]{69.94f,76.69f,72.84f,94.79f,70.44f,99.09f},
            new float[]{42,105.32f,41.70f,125.12f,38,126.42f},
            new float[]{21.90f,105.34f,1.30f,100.74f},
            new float[]{-16.03f,63.40f,-34.89f,81.14f,-38.79f,80.54f},
            new float[]{-45.02f,41.57f,-66.62f,32.67f,-66.92f,28.27f},
            new float[]{-71.10f,16.73f,-88.40f,19.83f,-92.40f,18.13f},
            new float[]{-98.46f,-10.92f,-101.36f,-10.42f},
            new float[]{-106.30f,-36.36f,-105.10f,-57.16f,-101.10f,-57.96f},
            new float[]{-79.58f,-64.96f,-69.28f,-78.96f,-69.08f,-83.26f},
            new float[]{-35.53f,-106.19f,-37.70f,-108.36f}
        };
        static readonly float[][] WestStems={
            new float[]{105.56f,28.54f,106.61f,29.53f,108.01f,30.74f},
            new float[]{64.68f,72.19f,65.74f,73.19f,69.94f,76.69f},
            new float[]{37.54f,100.92f,38.60f,101.92f,42,105.32f},
            new float[]{27.46f,100.02f,26.50f,101.04f,21.90f,105.34f},
            new float[]{-13.73f,61.12f,-14.69f,62.14f,-16.03f,63.40f},
            new float[]{-40.16f,36.15f,-41.12f,37.17f,-45.02f,41.57f},
            new float[]{-66.04f,11.71f,-67,12.73f,-71.10f,16.73f},
            new float[]{-94.59f,-15.25f,-95.56f,-14.22f,-98.46f,-10.92f},
            new float[]{-101.85f,-31.97f,-102.90f,-32.96f,-106.30f,-36.36f},
            new float[]{-74.84f,-60.58f,-75.88f,-61.56f,-79.58f,-64.96f},
            new float[]{-33.57f,-104.28f,-34.60f,-105.26f,-35.53f,-106.19f}
        };
        static readonly float[][] Lines={
            new float[]{358.83f,53.92f,316.74f,96.94f,294.72f,120.84f,186.40f,235.43f,133.25f,278.58f,114.24f,298.11f,93.72f,323.51f,49.27f,382.11f,39.46f,392.43f,27.66f,402.29f,16.66f,409.40f,5.66f,414.45f,-4.70f,418.03f,-15.42f,420.04f,-26.82f,421.15f,-39.54f,421.41f,-115.79f,420.06f,-143.30f,422.01f,-155.12f,424.83f,-168.53f,429.86f,-179.17f,435.25f,-203.68f,450.88f,-231.20f,470.56f,-245.39f,481.06f,-269.21f,497.76f,-289.86f,513.31f,-298.88f,522.11f,-308.13f,533.06f,-317.82f,548.55f,-327.41f,568.83f,-332.26f,583.51f,-334.65f,594.45f,-337.11f,609.03f,-337.81f,620.69f,-337,638.56f,-335.14f,651.10f,-333.09f,658.98f},
            new float[]{344.39f,40.02f,302.48f,84.66f,232.88f,156.90f,212.22f,175.54f,193.11f,194.75f,150.90f,239.86f,128.97f,271.88f,110.77f,295.17f,92.93f,319.50f,47.55f,378.83f,37.74f,389.50f,25.71f,399.77f,17.68f,405.29f,9.88f,409.14f,-0.87f,413.42f,-7.87f,415.40f,-17.80f,417.09f,-31.39f,418.49f,-57.22f,418.09f,-82.88f,417.14f,-117.31f,416.65f,-144.78f,416.71f,-165.45f,418.29f,-182.03f,422.09f,-200.75f,430.08f,-260.25f,472.16f,-278.11f,485.13f,-289.40f,495.30f,-299.01f,506.42f,-306.06f,515.40f,-313.83f,530.30f,-321.80f,546.57f,-330.75f,567.88f,-335.39f,582.70f,-338.63f,595.25f,-340.19f,609.38f,-340.93f,620.49f,-340.68f,631.04f,-338.32f,651.64f,-336.03f,659.72f},
            new float[]{312.39f,96.81f,232.83f,180.04f,201.93f,205.58f,189.47f,217.59f,135.49f,273.98f,123.99f,284.03f,120.17f,289.04f,114.90f,296.90f,110.96f,303.92f,105.36f,315.78f,103.46f,325.49f,100.37f,335.49f,98.68f,343.84f,97.36f,353.57f,96.86f,366.71f,97.33f,377.96f,98.42f,386.65f,102.12f,402.50f,105.01f,411.44f,108.76f,420.11f,115.23f,432.70f,134.31f,465.15f},
            new float[]{302.82f,88.74f,287.78f,104.38f,217.49f,179.90f,155.59f,244.96f,132.14f,267.22f,124.95f,275.35f,113.70f,289.52f,103.28f,307.44f,93.98f,338.77f,92.22f,349.94f,91.32f,360.55f,91.33f,370.35f,91.92f,379.35f,93.23f,388.50f,96.21f,401.96f,99.99f,413.40f,103.30f,421.41f,109.85f,433.76f,129.06f,466.24f}
        };
        static readonly float[][] Bents={
            new float[]{353.23f,59.64f,351.83f,61.07f,337.50f,75.72f,336.10f,77.15f,320.37f,93.24f,318.97f,94.67f,302.30f,112.62f,300.94f,114.09f,286.94f,129.06f,285.57f,130.52f,270.11f,146.87f,268.74f,148.32f,253.28f,164.67f,251.91f,166.13f,236.45f,182.48f,235.08f,183.93f,219.62f,200.28f,218.25f,201.74f,202.79f,218.09f,201.42f,219.54f,185.91f,235.83f,184.36f,237.09f,165.33f,252.53f,163.78f,253.79f,147.86f,266.71f,146.31f,267.97f,133.50f,278.37f,132.08f,279.78f,112.41f,300.39f,111.15f,301.94f,97.01f,319.44f,95.75f,321,82.08f,338.86f,80.87f,340.46f,67.27f,358.38f,66.06f,359.97f,52.46f,377.90f,51.25f,379.49f,35.64f,395.62f,34.11f,396.91f,12.11f,411.49f,10.30f,412.32f,-7.10f,418.48f,-9.06f,418.84f,-55.89f,421.12f,-57.89f,421.08f,-80.39f,420.69f,-82.39f,420.65f,-108.88f,420.18f,-110.88f,420.15f,-181.37f,436.65f,-183.06f,437.73f,-196.97f,446.60f,-198.66f,447.68f,-217.14f,460.50f,-218.76f,461.67f,-237,474.85f,-238.60f,476.04f,-276.77f,503.46f,-278.37f,504.66f,-292.81f,516.18f,-294.24f,517.58f,-313.27f,541.26f,-314.33f,542.96f,-322.91f,559.32f,-323.77f,561.12f,-331.80f,582.10f,-332.37f,584.01f,-336.61f,606.10f,-336.95f,608.07f,-337.36f,630.53f,-337.27f,632.53f,-334.19f,654.76f,-333.68f,656.70f},
            new float[]{341.65f,42.94f,340.28f,44.39f,323.52f,62.26f,322.15f,63.71f,306.75f,80.12f,305.38f,81.58f,292.58f,94.94f,291.19f,96.38f,272.81f,115.46f,271.42f,116.90f,255.81f,133.10f,254.42f,134.54f,238.81f,150.74f,237.42f,152.18f,226.97f,162.23f,225.49f,163.57f,203.31f,184.49f,201.90f,185.91f,186.25f,202.07f,184.89f,203.53f,169.51f,219.96f,168.15f,221.42f,152.77f,237.85f,151.41f,239.31f,138.61f,257.81f,137.48f,259.46f,124.39f,277.75f,123.16f,279.32f,94.87f,316.85f,93.69f,318.46f,80.04f,336.35f,78.82f,337.94f,65.15f,355.81f,63.94f,357.40f,50.27f,375.27f,49.06f,376.86f,33.54f,393.09f,32.02f,394.39f,18.95f,404.42f,17.27f,405.50f,-9.27f,415.64f,-11.24f,415.98f,-66.06f,417.76f,-68.06f,417.69f,-82.55f,417.15f,-84.55f,417.11f,-107.05f,416.79f,-109.05f,416.77f,-125.55f,416.67f,-127.55f,416.67f,-156.02f,417.57f,-158.01f,417.73f,-180.11f,421.65f,-182.06f,422.10f,-202.53f,431.34f,-204.16f,432.49f,-281.99f,488.63f,-283.48f,489.97f,-296.29f,503.27f,-297.60f,504.78f,-312.03f,526.85f,-312.96f,528.63f,-322.77f,548.87f,-323.54f,550.71f,-331.91f,571.59f,-332.51f,573.49f,-338.60f,595.15f,-338.83f,597.13f,-340.87f,619.53f,-340.91f,621.53f,-338.52f,649.91f,-338.25f,651.88f},
            new float[]{240.53f,171.98f,239.15f,173.43f,222.53f,188.55f,220.99f,189.82f,208.27f,200.33f,206.73f,201.61f,162.18f,246.10f,160.80f,247.54f,152.16f,256.57f,150.77f,258.02f,104.75f,318.92f,104.36f,320.88f,100.11f,336.80f,99.71f,338.76f,97.07f,361.06f,97,363.06f,98.27f,385.49f,98.61f,387.46f,104.29f,409.21f,104.91f,411.11f,114.57f,431.41f,115.51f,433.18f,126.92f,452.58f,127.93f,454.30f},
            new float[]{244.31f,151.08f,242.95f,152.55f,231.71f,164.63f,230.34f,166.09f,220.47f,176.70f,219.10f,178.17f,198.10f,200.28f,196.72f,201.73f,182.59f,216.58f,181.21f,218.03f,95.36f,334.11f,94.79f,336.03f,91.51f,358.24f,91.35f,360.24f,92.40f,382.68f,92.68f,384.66f,97.73f,406.55f,98.35f,408.45f,107.34f,429.03f,108.27f,430.79f,120.61f,451.96f,121.63f,453.68f}
        };
        static readonly float[][] Walks={
            new float[]{353.63f,-53.73f,362.81f,-37.07f,395.60f,27.32f},
            new float[]{386.89f,32.30f,351.86f,-31.59f,342.92f,-47.83f},
            new float[]{478.81f,24.49f,505.97f,-40.06f,515.29f,-58.32f},
            new float[]{488.61f,29.36f,500.03f,6.20f,517.64f,-35.05f,526.58f,-52.55f},
            new float[]{-285.37f,525.21f,-314.24f,503.37f,-324,492},
            new float[]{-169.63f,445.61f,-177.67f,414.31f,-180,391},
            new float[]{-246.69f,461.46f,-266.08f,433.91f,-275,426},
            new float[]{328,61,315,46,300,21,311,-3,329,-37,327.66f,-39.43f}
        };
        static readonly Plan[] Plans={
            new Plan(new float[]{-38.06f,-254.68f,-11.96f,-264.58f,-8.66f,-267.98f,20.24f,-240.38f,5.14f,-224.48f,0.74f,-228.68f,-1.56f,-226.18f,2.84f,-221.98f,0.04f,-219.48f,-12.56f,-225.48f,-14.66f,-223.18f,0.64f,-215.68f,22.54f,-238.28f,51.54f,-210.58f,36.44f,-194.78f,31.94f,-199.08f,28.24f,-195.08f,32.84f,-190.78f,25.54f,-183.18f,27.84f,-181.08f,35.04f,-188.68f,37.64f,-186.18f,41.44f,-190.08f,38.74f,-192.58f,64.24f,-217.38f,88.64f,-194.08f,74.14f,-178.78f,69.64f,-182.98f,65.94f,-179.08f,70.44f,-174.88f,59.64f,-163.38f,61.94f,-161.28f,72.74f,-172.68f,75.34f,-170.18f,79.04f,-174.08f,76.44f,-176.58f,90.94f,-191.98f,133.94f,-151.08f,119.34f,-135.78f,114.84f,-139.98f,112.44f,-137.48f,116.64f,-133.08f,99.44f,-130.48f,99.94f,-127.28f,119.74f,-130.78f,136.14f,-148.98f,168.34f,-118.38f,169.64f,-108.48f,170.34f,-61.38f,144.54f,-62.78f,144.84f,-68.78f,140.24f,-68.98f,138.94f,-62.88f,139.54f,-73.68f,136.54f,-73.98f,135.74f,-59.98f,139.54f,-59.88f,139.44f,-56.38f,143.74f,-56.28f,143.94f,-59.48f,170.14f,-58.48f,166.74f,-34.98f,127.54f,7.62f,111.74f,-7.48f,116.04f,-11.98f,113.44f,-14.38f,106.64f,-7.08f,125.24f,9.92f,85.14f,52.42f,67.44f,35.12f,68.84f,33.22f,65.84f,32.22f,58.44f,39.82f,60.64f,41.92f,64.74f,37.92f,82.34f,55.42f,55.04f,84.32f,65.34f,94.22f,38.84f,122.22f,34.94f,122.32f,40.04f,100.02f,36.44f,99.32f,31.54f,120.52f,30.24f,119.42f,25.24f,124.52f,30.54f,130.02f,20.64f,141.62f,24.14f,144.82f,122.04f,42.12f,132.24f,51.72f,233.44f,-57.28f,237.54f,-56.08f,291.24f,-4.78f,306.04f,-20.08f,328.44f,-37.58f,360.94f,-55.48f,396.94f,-67.88f,434.64f,-72.58f,466.44f,-70.88f,507.64f,-59.98f,545.84f,-40.48f,578.04f,-13.68f,580.74f,-16.38f,581.74f,-15.28f,634.94f,-67.38f,632.54f,-69.78f,638.54f,-75.68f,642.64f,-71.58f,645.84f,-74.58f,638.54f,-82.28f,642.54f,-86.58f,620.84f,-105.98f,591.94f,-126.28f,571.94f,-137.48f,575.54f,-144.68f,570.54f,-146.08f,576.54f,-167.38f,574.74f,-168.08f,575.64f,-170.88f,600.24f,-166.58f,603.24f,-169.98f,601.14f,-176.38f,599.54f,-176.68f,602.54f,-196.28f,645.74f,-242.58f,662.94f,-246.18f,685.14f,-225.08f,681.94f,-221.78f,684.54f,-219.38f,685.74f,-220.68f,694.94f,-211.88f,687.94f,-204.58f,688.34f,-195.48f,700.34f,-137.48f,736.34f,-87.88f,738.74f,-90.28f,702.84f,-141.28f,690.84f,-201.98f,697.64f,-206.58f,695.94f,-207.88f,704.64f,-216.48f,702.44f,-218.78f,706.34f,-222.88f,696.34f,-232.28f,713.44f,-249.98f,723.24f,-240.68f,732.94f,-250.88f,723.04f,-260.28f,741.24f,-279.48f,751.14f,-270.08f,762.24f,-282.18f,752.44f,-291.68f,768.94f,-308.88f,778.84f,-299.48f,788.54f,-309.78f,778.54f,-319.28f,796.74f,-338.28f,806.64f,-328.88f,817.54f,-340.68f,782.94f,-373.18f,777.14f,-367.08f,775.54f,-368.78f,773.74f,-367.88f,772.74f,-366.78f,774.84f,-364.68f,753.84f,-342.38f,752.04f,-344.08f,750.24f,-343.08f,749.34f,-341.98f,751.64f,-339.98f,730.04f,-316.98f,728.24f,-318.78f,726.44f,-317.88f,725.44f,-316.68f,727.74f,-314.68f,705.34f,-290.88f,703.64f,-292.58f,700.74f,-290.78f,703.14f,-288.48f,682.74f,-266.98f,681.04f,-268.88f,678.14f,-266.88f,680.44f,-264.58f,670.54f,-254.08f,641.14f,-246.68f,596.24f,-199.08f,593.44f,-179.48f,568.14f,-183.48f,564.14f,-171.48f,561.84f,-172.28f,568.84f,-192.18f,575.44f,-189.78f,576.74f,-193.78f,570.44f,-197.08f,575.44f,-195.28f,576.44f,-198.38f,568.54f,-201.18f,558.84f,-173.28f,550.64f,-176.28f,512.24f,-195.98f,523.64f,-213.78f,529.54f,-209.98f,531.84f,-213.48f,525.84f,-217.48f,527.44f,-230.08f,524.44f,-230.28f,523.54f,-219.48f,509.74f,-197.58f,487.54f,-213.68f,458.84f,-241.98f,471.94f,-253.38f,474.54f,-250.38f,478.44f,-253.88f,473.34f,-259.68f,456.34f,-244.78f,453.64f,-247.98f,452.94f,-274.38f,473.94f,-274.88f,474.84f,-261.58f,478.04f,-261.58f,478.44f,-274.38f,478.14f,-284.28f,473.74f,-284.28f,473.94f,-278.08f,452.84f,-277.58f,451.94f,-312.78f,472.94f,-313.18f,473.14f,-307.18f,477.44f,-307.18f,477.24f,-317.08f,451.84f,-315.88f,451.04f,-346.38f,472.04f,-346.78f,472.24f,-340.78f,476.44f,-340.78f,477.44f,-347.08f,477.54f,-340.98f,480.64f,-340.98f,480.44f,-350.28f,475.64f,-350.68f,475.24f,-369.78f,472.14f,-369.78f,471.94f,-349.98f,450.94f,-349.48f,448.74f,-428.08f,469.94f,-428.58f,470.94f,-413.18f,474.04f,-413.18f,473.74f,-428.08f,478.34f,-428.78f,478.14f,-442.18f,474.84f,-442.08f,475.14f,-431.88f,474.04f,-438.08f,469.64f,-437.88f,469.84f,-431.68f,448.64f,-430.98f,447.14f,-490.48f,492.64f,-491.78f,492.54f,-494.88f,471.54f,-494.28f,471.44f,-500.38f,468.04f,-500.28f,468.14f,-494.18f,447.14f,-493.58f,445.74f,-547.58f,443.64f,-547.78f,443.64f,-550.38f,461.14f,-544.28f,483.04f,-527.78f,516.24f,-557.88f,529.94f,-543.68f,526.04f,-539.78f,536.84f,-528.68f,549.74f,-528.78f,549.74f,-531.88f,539.74f,-531.68f,530.54f,-539.68f,532.14f,-541.28f,537.04f,-536.28f,545.94f,-544.98f,541.04f,-550.08f,553.44f,-560.68f,583.74f,-561.08f,583.74f,-564.28f,550.54f,-563.68f,538.94f,-552.38f,525.24f,-566.68f,540.14f,-581.28f,529.04f,-592.08f,545.54f,-598.68f,547.04f,-594.98f,561.04f,-581.68f,591.34f,-582.18f,591.34f,-585.28f,563.74f,-584.88f,549.84f,-596.58f,548.64f,-599.88f,555.24f,-602.48f,550.54f,-614.08f,543.94f,-611.58f,540.64f,-620.18f,556.64f,-626.58f,555.54f,-629.48f,536.44f,-621.88f,540.94f,-610.38f,518.14f,-600.68f,499.54f,-612.58f,469.04f,-624.88f,473.04f,-642.28f,505.84f,-634.48f,511.84f,-646.58f,509.14f,-648.08f,502.84f,-638.48f,473.84f,-645.38f,475.44f,-652.38f,463.34f,-655.28f,461.64f,-648.48f,457.54f,-649.38f,460.74f,-663.58f,457.84f,-664.48f,453.64f,-646.98f,460.84f,-645.28f,456.74f,-627.88f,426.24f,-630.78f,406.24f,-629.48f,388.84f,-625.98f,383.74f,-642.88f,406.94f,-649.88f,404.34f,-670.38f,400.24f,-669.98f,402.24f,-654.08f,401.04f,-652.38f,382.54f,-646.88f,380.54f,-652.98f,368.64f,-649.48f,370.64f,-642.68f,351.94f,-637.08f,349.94f,-637.98f,345.04f,-648.38f,338.54f,-645.38f,334.74f,-653.48f,331.84f,-652.08f,336.94f,-641.08f,343.64f,-644.18f,348.74f,-632.78f,371.54f,-639.58f,376.84f,-622.38f,356.14f,-613.78f,328.84f,-595.78f,305.34f,-603.98f,306.74f,-607.98f,285.74f,-615.18f,284.34f,-611.18f,295.64f,-607.28f,291.74f,-595.38f,298.34f,-593.18f,297.44f,-589.88f,289.44f,-581.48f,271.44f,-580.58f,271.54f,-577.48f,289.74f,-577.18f,300.34f,-588.38f,301.44f,-592.08f,318.34f,-586.48f,307.84f,-574.88f,323.44f,-561.18f,310.54f,-546.18f,301.74f,-553.88f,249.74f,-553.78f,249.74f,-550.58f,298.94f,-550.68f,308.44f,-543.78f,303.84f,-538.38f,313.34f,-530.18f,317.94f,-535.58f,319.64f,-534.08f,312.34f,-527.38f,297.84f,-527.18f,297.84f,-524.08f,315.34f,-524.08f,324.24f,-534.38f,320.14f,-538.08f,333.04f,-552.88f,367.84f,-524.68f,384.34f,-539.48f,406.14f,-549.48f,406.14f,-546.88f,404.14f,-546.78f,405.34f,-503.68f,384.14f,-503.18f,383.94f,-509.18f,380.54f,-509.18f,380.74f,-502.98f,344.64f,-502.08f,344.64f,-498.88f,405.44f,-500.48f,407.24f,-426.78f,386.24f,-426.28f,386.14f,-432.38f,382.74f,-432.28f,382.94f,-424.38f,382.94f,-422.48f,407.34f,-423.58f,409.04f,-359.58f,387.94f,-359.08f,387.84f,-365.18f,384.54f,-365.08f,384.64f,-358.98f,373.84f,-358.68f,373.84f,-355.58f,409.14f,-356.38f,409.74f,-333.98f,388.64f,-333.48f,388.54f,-339.58f,383.14f,-339.48f,383.24f,-333.28f,372.84f,-333.08f,372.84f,-331.28f,372.94f,-329.88f,383.34f,-330.08f,383.44f,-326.58f,388.74f,-326.58f,388.74f,-330.38f,409.84f,-330.68f,411.34f,-276.18f,390.24f,-275.78f,390.14f,-281.88f,386.74f,-281.78f,386.94f,-272.08f,411.34f,-273.28f,412.24f,-246.78f,395.94f,-226.78f,370.64f,-202.58f,356.34f,-191.68f,344.14f,-209.08f,350.14f,-213.28f,347.64f,-216.68f,341.84f,-212.58f,335.84f,-221.18f,333.44f,-219.38f,353.84f,-189.88f,328.04f,-174.48f,306.84f,-164.88f,298.94f,-184.48f,305.64f,-187.18f,303.94f,-191.18f,297.34f,-188.38f,293.34f,-198.08f,290.74f,-196.98f,303.94f,-163.68f,273.64f,-154.28f,255.44f,-150.78f,252.24f,-171.68f,259.24f,-172.78f,258.64f,-176.88f,245.44f,-174.18f,244.64f,-180.48f,241.64f,-180.08f,242.94f,-170.88f,249.14f,-171.18f,252.34f,-150.18f,221.74f,-147.88f,195.74f,-148.78f,185.24f,-158.98f,199.64f,-174.28f,204.04f,-170.18f,207.14f,-173.28f,199.94f,-180.08f,193.54f,-185.18f,191.44f,-182.88f,197.34f,-176.48f,182.84f,-161.18f,136.44f,-205.28f,151.04f,-220.58f,155.44f,-216.48f,159.04f,-220.28f,154.74f,-224.58f,159.94f,-230.08f,157.54f,-232.18f,152.44f,-226.78f,149.74f,-229.18f,146.14f,-225.28f,148.74f,-222.78f,134.14f,-207.48f,119.14f,-221.88f,133.64f,-237.08f,138.14f,-232.98f,141.04f,-236.08f,130.84f,-244.98f,137.14f,-251.78f,134.84f,-253.88f,126.34f,-244.88f,131.34f,-239.38f,116.74f,-224.08f,92.34f,-247.28f,99.64f,-254.88f,88.14f,-265.88f,103.24f,-281.78f,107.74f,-277.58f,111.44f,-281.48f,106.94f,-285.68f,108.94f,-287.88f,121.54f,-275.88f,123.74f,-278.08f,108.84f,-292.38f,104.64f,-287.98f,102.04f,-290.38f,98.34f,-286.48f,100.94f,-283.98f,85.84f,-267.98f,67.34f,-285.68f,82.34f,-301.58f,86.84f,-297.38f,89.84f,-300.58f,79.24f,-309.68f,77.14f,-307.38f,80.04f,-303.78f,65.04f,-287.98f,28.74f,-322.48f,37.74f,-346.68f,25.44f,-351.08f,24.24f,-347.88f,30.14f,-345.78f,21.54f,-321.48f,22.74f,-320.08f,14.04f,-313.98f,13.84f,-339.08f,17.84f,-340.98f,15.24f,-346.28f,11.14f,-344.38f,3.24f,-359.58f,-2.76f,-356.68f,7.74f,-336.08f,7.34f,-311.58f,9.74f,-309.08f,-4.36f,-294.28f,-19.46f,-306.48f,-15.56f,-311.28f,-18.26f,-313.48f,-22.06f,-308.68f,-25.16f,-312.38f,-27.76f,-309.08f,-6.46f,-291.78f,-12.26f,-283.88f,-30.66f,-297.18f,-36.26f,-288.98f,-33.46f,-287.08f,-30.06f,-292.08f,-14.06f,-281.18f,-17.26f,-276.18f,-10.96f,-270.18f,-13.66f,-267.38f,-30.56f,-260.98f,-32.86f,-266.78f,-35.86f,-265.48f,-33.76f,-259.78f,-39.26f,-257.78f},new int[]{1116},new int[]{552,1,2,4,5,6,8,9,10,14,15,16,17,18,19,23,21,22,29,27,28,29,30,31,32,33,34,38,39,40,41,42,43,49,50,51,52,53,54,52,55,56,59,57,58,63,64,65,69,70,71,74,72,73,75,76,77,82,80,81,82,83,84,85,86,87,61,89,90,91,92,93,100,101,102,102,103,104,106,107,108,109,110,111,198,99,113,113,114,115,115,116,117,122,119,120,120,121,122,129,127,128,136,132,133,133,134,135,137,138,139,130,140,141,141,142,143,144,145,146,148,149,150,152,153,154,156,157,158,156,159,160,160,161,162,162,163,164,165,166,167,167,168,169,170,171,172,172,173,174,178,176,177,182,180,181,118,187,188,190,191,192,193,194,195,200,201,202,206,204,205,210,211,212,220,218,219,223,220,221,221,222,223,226,227,228,232,233,234,235,236,237,235,238,239,239,240,241,248,246,247,252,250,251,255,253,254,260,258,259,260,261,262,264,265,266,268,269,270,276,274,275,278,279,280,282,283,284,287,288,289,296,292,295,295,293,294,297,298,299,301,302,303,268,308,267,313,311,312,317,315,316,318,319,320,386,325,326,331,329,330,333,334,335,340,341,342,383,348,349,354,351,352,352,353,354,354,355,356,358,359,360,357,362,363,364,365,366,371,369,370,375,373,374,377,378,379,383,384,385,387,388,389,393,391,392,393,394,395,398,399,400,398,402,403,405,406,407,408,409,410,413,414,415,416,417,418,418,419,420,420,421,422,426,427,428,438,436,437,438,439,440,444,445,446,447,448,449,453,454,455,456,457,458,465,466,467,470,468,469,468,470,471,474,475,476,477,478,479,480,481,482,486,487,488,489,490,491,495,496,497,501,499,500,502,503,504,506,507,508,512,513,514,517,515,516,523,521,522,519,524,525,527,528,529,530,531,532,526,534,535,540,538,539,540,541,542,548,546,547,549,550,551,553,554,555,556,557,0,4,6,7,8,10,11,14,16,17,17,19,20,21,23,20,27,29,26,29,31,32,32,34,35,38,40,41,41,43,44,49,51,52,55,52,54,57,59,56,63,65,66,74,71,72,80,82,79,82,84,85,91,93,94,105,102,104,106,108,109,100,111,112,186,119,122,127,129,126,133,135,136,140,130,139,144,146,147,148,150,151,152,154,155,159,156,158,160,162,164,165,167,169,170,172,174,176,178,175,180,182,179,190,192,193,193,195,196,200,202,203,204,206,203,210,212,213,218,220,217,226,228,229,232,234,235,238,235,237,239,241,242,246,248,245,250,252,249,253,255,252,263,258,260,260,262,263,307,268,270,274,276,273,278,280,281,282,284,285,293,295,292,297,299,300,301,303,304,311,313,310,315,317,314,318,320,321,386,324,325,329,331,328,333,335,336,340,342,343,351,354,350,358,360,361,369,371,368,373,375,372,377,379,380,348,386,347,391,393,390,393,395,396,398,400,401,405,407,408,405,410,411,413,415,416,416,418,420,420,422,423,426,428,429,436,438,435,435,440,441,444,446,447,444,449,450,453,455,456,456,458,459,468,465,467,474,476,477,477,479,480,480,482,483,486,488,489,489,491,492,499,501,498,502,504,505,506,508,509,515,512,514,521,523,520,527,529,530,530,532,533,538,540,537,537,542,543,546,548,545,553,555,556,553,0,1,11,4,7,7,8,11,23,14,17,17,20,23,35,29,32,25,35,36,38,41,44,56,49,52,49,56,59,67,63,66,71,74,69,79,82,85,450,94,95,102,105,100,105,106,109,141,129,130,137,132,136,178,144,147,169,155,165,165,156,164,164,156,160,152,170,151,148,175,147,143,182,183,196,190,193,190,196,197,206,200,203,200,206,207,214,210,213,220,223,217,230,226,229,239,232,235,232,239,242,252,248,249,248,252,255,258,263,257,277,273,276,281,282,285,292,296,291,301,305,300,305,301,304,309,310,313,322,317,318,318,321,322,328,331,332,327,333,336,344,340,343,356,350,354,362,358,361,372,368,371,376,377,380,396,390,393,402,398,401,410,405,408,423,413,416,416,420,423,430,426,429,440,435,438,449,444,447,460,456,459,468,471,465,483,474,477,477,480,483,493,489,492,502,506,501,506,502,505,498,509,497,515,517,512,519,520,523,533,527,530,534,526,533,542,537,540,544,545,548,0,553,556,12,4,11,14,23,13,29,35,26,45,38,44,60,49,59,63,67,62,68,69,74,78,79,85,451,94,450,111,100,105,111,105,109,132,137,131,155,169,152,156,165,155,170,152,169,144,178,179,144,182,143,190,197,189,200,207,199,210,214,209,224,217,223,226,230,225,232,242,231,248,255,245,244,255,256,257,263,264,273,277,272,286,281,285,291,296,290,290,300,305,309,313,314,309,317,322,327,328,332,340,344,339,363,350,356,358,362,357,368,372,367,376,380,381,390,396,389,398,403,397,405,411,404,413,423,412,426,430,425,434,435,441,444,450,443,456,460,453,464,465,471,484,474,483,489,493,486,509,501,506,518,512,517,524,519,523,533,526,527,536,537,543,544,548,549,1,552,553,4,12,3,13,23,24,26,35,25,38,45,37,49,60,48,75,88,68,68,74,75,78,85,87,442,95,96,113,100,112,139,131,137,174,151,170,151,174,148,99,198,98,217,224,216,424,225,230,231,242,243,255,244,245,387,266,386,271,272,277,271,281,286,297,290,296,317,309,314,333,327,332,338,339,344,356,357,363,367,372,375,382,376,381,257,397,256,404,244,403,243,404,411,412,423,424,216,431,215,452,453,460,464,471,472,474,484,473,494,486,493,501,509,498,512,518,511,518,519,525,518,526,535,544,2,543,551,544,549,551,552,2,511,3,12,12,13,24,484,36,473,472,45,46,88,75,77,77,78,87,188,115,117,100,113,99,131,139,130,175,148,174,425,216,224,411,231,243,396,264,389,389,266,387,281,271,278,300,290,297,323,309,322,346,327,336,338,344,345,364,350,363,382,367,375,376,382,375,403,244,397,231,412,424,431,216,430,452,460,461,46,464,472,486,494,485,497,509,510,526,518,525,3,535,536,2,544,551,510,12,24,472,37,45,68,88,67,77,87,88,198,113,115,143,129,141,178,147,175,264,396,257,266,389,264,278,271,277,289,290,305,309,323,308,337,338,345,350,364,349,367,382,366,244,404,243,231,424,230,90,462,47,37,472,473,36,485,494,495,497,510,3,511,518,543,2,536,3,536,2,464,46,463,89,67,88,189,115,188,129,143,126,182,144,179,397,257,396,270,271,286,289,305,306,267,323,324,346,337,345,366,349,364,366,382,383,256,397,244,485,36,484,12,510,511,518,535,3,67,89,62,188,117,118,183,126,143,231,411,412,270,286,287,287,289,306,323,267,308,337,346,336,383,349,366,348,383,385,225,424,425,24,494,495,510,24,495,62,89,61,197,115,189,126,183,125,306,270,287,270,306,307,347,327,346,386,348,385,36,494,25,494,24,25,60,61,90,198,115,197,184,125,183,308,268,307,327,347,326,37,473,36,48,60,90,125,184,124,324,386,267,326,347,386,47,463,46,47,48,90,123,124,184,267,386,266,463,47,462,461,91,452,123,184,185,225,425,224,462,90,461,94,451,91,186,123,185,430,216,425,91,461,90,123,186,122,214,215,431,452,91,451,119,186,118,209,214,431,95,443,450,187,118,186,432,209,431,95,442,443,209,432,208,208,98,207,433,208,432,96,441,442,97,208,433,96,434,441,98,208,97,97,434,96,207,98,199,434,97,433,199,98,198}),
            new Plan(new float[]{-587.14f,339.80f,-551.54f,364.80f,-549.54f,362.30f,-436.74f,438.90f,-438.44f,441.50f,-431.64f,481.80f,-430.94f,482.30f,-432.64f,485.60f,-435.04f,484.40f,-444.54f,505.50f,-458.94f,539.90f,-455.84f,540.90f,-457.84f,546,-451.94f,557.50f,-450.54f,559.20f,-449.14f,559.70f,-447.24f,558.80f,-442.64f,569,-438.84f,570.10f,-439.34f,573.20f,-427.04f,576.40f,-427.24f,579.30f,-425.24f,583.40f,-423.94f,584.90f,-421.64f,586.20f,-422.94f,592.90f,-417.64f,594.40f,-422.94f,631.50f,-408.74f,648.20f,-408.84f,671.50f,-410.84f,671.70f,-413.94f,675.80f,-403.64f,684.80f,-400.24f,684.40f,-402.94f,671.70f,-403.04f,660.30f,-400.64f,623.20f,-396.54f,592.40f,-370.64f,597.70f,-364.94f,576.60f,-358.94f,557.90f,-354.44f,559.50f,-347.94f,543.60f,-336.84f,521.90f,-325.24f,503.70f,-329.84f,500.20f,-324.64f,493.40f,-320.64f,496.50f,-306.84f,478.90f,-294.74f,465.50f,-282.14f,453.60f,-269.44f,443.20f,-272.84f,438.60f,-250.74f,422.90f,-247.74f,427.60f,-232.74f,418.90f,-216.54f,410.50f,-185.94f,398.70f,-186.94f,395.90f,-177.84f,393,-176.94f,396.30f,-160.64f,391.70f,-130.84f,387.20f,-101.14f,386.20f,-101.04f,383.60f,-70.34f,384.90f,-69.44f,380.60f,-67.64f,380.90f,-65.84f,364.60f,-68.34f,364.80f,-68.34f,363.60f,-67.14f,363.50f,-64.54f,341.70f,-58.14f,338.50f,-55.74f,334.50f,-55.44f,329.90f,-56.94f,326.50f,-59.44f,323.70f,-57.44f,310.70f,-66.64f,309.60f,-66.44f,307.10f,-81.14f,305.70f,-105.54f,305.10f,-119.54f,305.40f,-119.54f,306.60f,-144.74f,308.80f,-144.34f,312.90f,-154.04f,314.20f,-154.34f,310.40f,-181.24f,296,-182.24f,292.90f,-187.94f,294.60f,-187.54f,296.10f,-188.24f,296.30f,-190.24f,290,-188.64f,289.50f,-191.34f,280.90f,-171.64f,275.10f,-172.54f,272.20f,-192.14f,278,-201.54f,246.40f,-187.24f,242.10f,-187.74f,240.60f,-188.14f,239.20f,-202.44f,243.60f,-217.94f,191.80f,-203.74f,187.40f,-204.54f,184.60f,-218.84f,188.90f,-224.74f,168.80f,-210.64f,164.50f,-211.44f,161.70f,-225.74f,165.90f,-235.24f,134.20f,-220.94f,129.90f,-221.84f,127,-236.14f,131.40f,-240.74f,114.30f,-228.44f,117.10f,-229.14f,120.30f,-219.74f,122.50f,-219.04f,119.40f,-215.34f,120.30f,-207.24f,116.40f,-202.44f,96.20f,-228.04f,90.10f,-226.54f,84.40f,-237.64f,81.70f,-234.64f,68.30f,-232.54f,68.90f,-227.54f,49.90f,-224.74f,50.20f,-223.94f,47.40f,-231.14f,46.60f,-222.74f,16.90f,-225.34f,17,-224.64f,13.50f,-221.64f,12.20f,-220.54f,10.80f,-223.84f,10.60f,-222.04f,0.50f,-224.84f,0.10f,-226.54f,10.30f,-245.94f,9.70f,-248.84f,-23.60f,-251.94f,-23.30f,-248.94f,10.30f,-257.24f,11.90f,-272.34f,16.30f,-276.04f,6.20f,-279.24f,7.50f,-275.34f,17.60f,-288.84f,25,-298.24f,31.80f,-303.94f,36.70f,-311.04f,29.40f,-313.14f,31.50f,-306.14f,38.90f,-313.84f,47.40f,-321.94f,58.90f,-327.94f,70.50f,-330.64f,77.20f,-325.84f,81.80f,-324.04f,77.40f,-322.54f,78.70f,-323.54f,83.10f,-318.14f,88.30f,-322.24f,92.80f,-327.54f,87.80f,-329.44f,90,-322.14f,96.80f,-315.84f,90.40f,-294.14f,110.80f,-300.94f,118.30f,-298.84f,120.30f,-291.84f,113.10f,-286.24f,118.40f,-279.64f,116.40f,-277.94f,122.10f,-279.34f,122.50f,-260.44f,185.80f,-272.14f,189.40f,-271.24f,192.30f,-259.54f,188.60f,-252.74f,211.70f,-264.44f,215.20f,-263.54f,218,-251.84f,214.60f,-235.44f,269.20f,-247.14f,272.60f,-246.24f,275.50f,-234.64f,272.10f,-225.94f,300.70f,-224.54f,300.30f,-222.14f,308.20f,-223.84f,308.70f,-240.64f,340.10f,-242.24f,340.80f,-244.84f,335.30f,-262.84f,343.60f,-278.94f,352.20f,-293.44f,360.80f,-315.04f,375.40f,-329.64f,387,-343.64f,399.50f,-367.14f,422.40f,-363.64f,425.10f,-365.44f,426.60f,-397.74f,431.90f,-399.04f,434.10f,-532.54f,338.50f,-525.24f,328.50f,-561.24f,303.50f,-572.64f,305.30f,-588.64f,327.90f},new int[]{430},new int[]{0,1,2,209,5,6,7,8,9,9,10,11,16,12,13,16,14,15,16,17,18,18,19,20,20,21,22,22,23,24,24,25,26,36,27,28,29,30,31,34,32,33,37,38,39,40,41,42,43,44,45,46,47,48,50,51,52,53,54,55,56,57,58,59,60,61,62,63,64,64,65,66,69,67,68,70,71,72,76,73,74,74,75,76,77,78,79,79,80,81,84,82,83,84,85,86,87,88,89,92,90,91,94,95,96,99,97,98,100,101,102,102,103,104,108,106,107,109,110,111,113,114,115,121,119,120,121,122,123,121,124,125,125,126,127,128,129,130,130,131,132,133,134,135,139,137,138,139,140,141,143,144,145,133,148,151,148,149,150,127,157,171,154,155,156,163,159,160,163,160,161,161,162,163,164,165,166,167,168,169,175,173,174,175,176,177,178,179,180,180,181,182,184,185,186,188,189,190,191,192,193,194,195,196,197,198,199,53,200,201,207,48,206,206,204,205,207,208,209,210,211,212,212,213,214,210,0,2,5,209,4,16,9,11,14,16,13,16,18,20,20,22,24,32,29,31,37,39,40,45,6,43,52,204,50,203,52,202,197,56,196,70,64,69,67,69,66,73,76,72,77,79,81,64,82,84,90,92,89,97,99,96,100,102,104,106,108,105,109,111,112,113,115,116,119,121,118,124,121,123,130,132,133,137,139,136,139,141,142,143,145,146,148,150,151,171,158,164,154,156,157,164,159,163,167,169,170,173,175,172,180,182,183,184,186,187,188,190,191,53,199,200,48,207,46,0,212,214,210,3,209,20,9,16,12,16,11,32,34,29,209,45,207,55,199,53,194,87,93,66,69,64,72,76,77,72,81,82,93,89,92,193,96,99,188,100,104,112,180,109,180,113,178,117,178,116,118,121,125,128,130,133,136,139,142,133,143,146,154,128,153,158,171,157,159,164,158,171,167,170,172,175,177,108,184,105,105,187,104,99,191,193,53,201,202,212,0,210,40,9,20,35,29,34,7,43,6,72,64,70,81,72,77,89,93,87,191,99,100,113,180,112,117,118,125,148,133,147,135,136,142,133,146,147,157,127,154,167,171,166,127,172,177,187,105,184,100,188,191,49,206,48,3,210,2,9,40,7,29,35,28,64,84,62,64,72,82,183,109,180,117,125,127,143,135,142,133,152,128,164,166,171,96,193,94,206,49,204,4,209,3,37,20,24,36,28,35,87,62,86,62,84,86,116,178,113,143,133,135,152,133,151,127,177,117,93,193,194,46,207,45,45,209,6,37,24,26,27,36,26,62,87,61,153,128,152,193,93,94,42,7,40,37,26,36,61,87,59,128,154,127,40,20,37,87,194,59,172,127,171,43,7,42,196,59,194,178,117,177,50,204,49,58,196,56,109,183,108,204,52,203,56,197,55,184,108,183,53,202,52,199,55,197,188,104,187,59,196,58}),
            new Plan(new float[]{-816.15f,518.57f,-811.55f,513.87f,-801.55f,522.87f,-798.35f,523.07f,-794.65f,519.27f,-776.25f,537.07f,-779.55f,540.07f,-775.65f,543.67f,-776.55f,544.97f,-775.15f,546.47f,-797.45f,568.77f,-794.65f,571.77f,-772.85f,548.37f,-771.85f,549.47f,-767.55f,545.47f,-709.65f,601.37f,-705.65f,600.97f,-695.35f,590.47f,-695.25f,585.87f,-704.75f,577.17f,-697.85f,568.87f,-697.55f,565.97f,-701.25f,562.37f,-704.45f,563.17f,-711.05f,571.57f,-712.65f,570.07f,-717.15f,570.27f,-826.55f,464.87f,-835.95f,464.57f,-845.85f,474.87f,-845.55f,483.57f,-846.85f,483.67f,-862.75f,468.17f,-865.05f,469.77f,-865.25f,471.77f},new int[]{70},new int[]{4,2,3,5,6,7,7,8,9,9,10,11,12,13,14,17,19,16,19,17,18,23,20,21,21,22,23,24,25,26,29,27,28,27,29,30,34,32,33,31,34,0,2,4,1,14,9,12,9,11,12,16,19,15,24,20,23,1,27,30,32,34,31,9,14,7,26,15,19,20,24,19,0,30,31,30,0,1,7,14,5,19,24,26,27,1,4,26,5,14,15,26,14,5,27,4,27,5,26})
        };
        static readonly Plan[] Aux={
            new Plan(new float[]{538,134.67f,539.42f,123.88f,539.65f,112.20f,538.61f,101.63f,536.23f,89.80f,532.30f,78.75f,527.93f,68.76f,522.30f,59.57f,516.31f,51.54f,505.56f,40.81f,488.61f,29.36f,472.56f,21.76f,454.25f,16.71f,432.29f,16.61f,427.07f,17.22f,405.32f,23.02f,395.60f,27.32f,386.89f,32.30f,376.21f,39.50f,375.14f,38.61f,359.84f,54.47f,360.53f,55.20f,320.14f,98.69f,255.96f,166.10f,361.58f,265.82f,425.59f,198.19f,466.05f,235.83f,491.28f,209.16f,501.55f,197.83f,518.83f,177.81f,525.12f,168.44f,531.48f,156.77f,535.58f,144.55f},new int[]{66},new int[]{25,2,3,5,3,4,7,5,6,9,7,8,25,9,10,13,11,12,25,14,15,25,15,16,19,21,18,21,19,20,22,23,24,25,26,27,25,28,29,32,30,31,25,32,0,25,3,5,9,25,7,25,11,13,25,13,14,25,18,21,25,22,24,28,25,27,25,30,32,2,25,1,11,25,10,18,25,17,22,25,21,30,25,29,7,25,5,17,25,16,1,25,0}),
            new Plan(new float[]{-211.70f,595.96f,-210.43f,595.40f,-210.23f,594.04f,-212.04f,592.64f,-208.10f,585.72f,-194.50f,570.35f,-180.67f,557.61f,-169.37f,549.55f,-156.82f,543.48f,-145.24f,538.85f,-133.14f,535.05f,-129.01f,534.27f,-128.24f,535.75f,-126.60f,535.97f,-125.70f,535.27f,-125.54f,533.61f,-112.62f,532.12f,-102.11f,531.93f,-91,532.36f,-91.05f,533.05f,-90.49f,534.30f,-89.27f,534.93f,-87.93f,534.64f,-87.39f,534.18f,-86.94f,532.89f,-81.41f,533.61f,-71.89f,535.97f,-54.57f,541.59f,-53.52f,539.42f,-49.95f,540.67f,-48.23f,540.24f,-47.63f,539.20f,-47.78f,537.99f,-48.62f,537.12f,-49.81f,536.93f,-13.98f,455.02f,-19.50f,452.73f,-18.52f,450.72f,-13.42f,452.93f,-11.95f,452.75f,-11.12f,451.67f,-11.56f,450.16f,-15.60f,447.95f,-14.49f,445.58f,-29.25f,439.34f,-46.62f,433.97f,-67.27f,431,-67.13f,428.57f,-84.93f,426.87f,-85.73f,436.77f,-83.74f,437.11f,-84.06f,439.48f,-92.20f,438.46f,-108.11f,438.25f,-125.31f,439.75f,-135.09f,441.29f,-135.93f,436.69f,-137.11f,435.34f,-138.84f,434.96f,-140.36f,435.93f,-141.11f,437.17f,-140.59f,441.93f,-143.82f,442.42f,-145.02f,436.90f,-153.94f,439.65f,-158.54f,440.72f,-166.55f,443.61f,-169.63f,445.61f,-186.79f,452.27f,-203.70f,459.56f,-218.37f,467.03f,-217.58f,468.96f,-231.95f,477.76f,-237.05f,481.59f,-238.61f,480.56f,-245.01f,485.91f,-246.23f,485.33f,-263.58f,498.60f,-274.57f,510.26f,-281.47f,519.29f,-285.37f,525.21f,-295.51f,542.30f,-290.72f,545,-293.16f,549.78f,-296.89f,547.86f,-298.72f,548.02f,-299.91f,549.27f,-300.50f,550.83f,-299.70f,552.45f,-295.69f,554.77f,-301.16f,565.36f,-304.30f,572.27f,-307.87f,581.52f,-311.58f,591.85f,-317.86f,613.23f,-249.36f,627.52f,-246.90f,617.37f,-230.09f,622.49f,-228.54f,619.02f,-224.59f,620.50f,-217.84f,602.83f,-213.52f,595.23f},new int[]{204},new int[]{0,1,2,15,12,13,13,14,15,22,19,20,20,21,22,22,23,24,26,27,28,32,29,30,30,31,32,32,33,34,34,35,36,41,38,39,39,40,41,42,43,44,51,46,50,46,47,48,48,49,50,55,16,54,62,15,61,59,56,57,57,58,59,56,61,55,62,63,64,62,65,66,7,69,71,69,70,71,6,72,73,73,74,75,75,76,77,82,79,80,82,80,81,86,84,85,88,86,87,84,89,83,96,91,92,96,92,93,96,94,95,96,97,98,98,99,100,3,0,2,12,15,11,24,19,22,29,34,28,34,29,32,42,38,41,36,44,45,46,48,50,61,15,55,60,56,59,65,62,64,8,69,7,79,5,78,4,79,82,86,88,84,91,96,90,94,96,93,96,98,100,0,3,101,53,17,52,19,24,18,28,34,26,38,42,37,46,51,45,61,56,60,62,66,67,75,6,73,78,5,77,89,84,88,90,96,89,96,100,101,82,3,4,51,26,36,36,26,34,44,37,42,11,62,10,69,8,68,5,75,77,96,83,89,83,96,101,26,51,25,44,36,37,9,68,8,72,7,71,3,83,101,25,51,24,45,51,36,68,9,67,83,3,82,24,51,18,10,67,9,79,4,5,52,18,51,75,5,6,18,52,17,72,6,7,17,53,16,67,10,62,54,16,53,15,62,11,16,55,15}),
            new Plan(new float[]{-278.85f,551.69f,-265.97f,533.02f,-247.29f,511.45f,-243.91f,510.99f,-229.26f,525.77f,-204.53f,506.75f,-191.74f,498.15f,-179.62f,491.93f,-189.54f,471.58f,-186.37f,467.44f,-172.59f,462.03f,-142.85f,455.17f,-145.37f,442.65f,-143.82f,442.42f,-145.02f,436.90f,-153.94f,439.65f,-158.54f,440.72f,-166.55f,443.61f,-169.63f,445.61f,-186.79f,452.27f,-203.70f,459.56f,-218.37f,467.03f,-217.58f,468.96f,-231.95f,477.76f,-237.05f,481.59f,-238.61f,480.56f,-245.01f,485.91f,-246.23f,485.33f,-263.58f,498.60f,-274.57f,510.26f,-281.47f,519.29f,-285.37f,525.21f,-295.51f,542.30f},new int[]{66},new int[]{3,4,5,6,7,8,15,11,12,12,13,14,10,17,18,8,20,22,20,21,22,5,24,3,24,25,26,26,27,28,1,30,31,0,31,32,31,0,1,22,6,8,16,11,15,12,14,15,17,11,16,9,20,8,2,28,29,1,29,30,29,1,2,6,22,5,17,10,11,10,19,9,28,2,26,24,5,23,19,10,18,3,26,2,26,3,24,20,9,19,5,22,23}),
            new Plan(new float[]{241.50f,169.10f,313.15f,93.75f,315.30f,95.85f,357.55f,52.65f,358.10f,52.25f,358.80f,52.15f,359.50f,52.25f,360.10f,52.65f,360.60f,53.70f,375.15f,38.60f,371.70f,35.25f,374.95f,31.90f,365.05f,22.30f,361.70f,25.80f,358.35f,22.55f,343.10f,38.35f,343.40f,38.60f,344.35f,38.25f,345,38.35f,345.60f,38.70f,346,39.30f,346.20f,39.95f,346.05f,40.65f,345.70f,41.25f,304.30f,85.30f,306.65f,87.55f,235.45f,163.30f},new int[]{54},new int[]{1,2,3,7,8,9,10,11,12,17,14,15,15,16,17,23,24,25,1,26,0,10,7,9,10,12,13,18,14,17,26,1,25,7,10,6,14,19,13,19,14,18,3,25,1,6,10,5,20,13,19,25,3,23,21,13,20,13,21,10,4,23,3,10,21,5,23,4,22,5,21,4,22,4,21}),
            new Plan(new float[]{-246.45f,479.60f,-232.25f,469.10f,-204.70f,449.40f,-211.45f,439.85f,-254.05f,469.95f,-253.80f,470.40f,-258.50f,473.70f,-252.05f,482.80f,-247.50f,479.60f,-247.15f,480.10f},new int[]{20},new int[]{1,2,3,1,4,5,8,6,7,8,9,0,4,1,3,6,8,5,5,0,1,0,5,8}),
            new Plan(new float[]{-979.23f,-775.15f,-980.67f,-776.36f,-982.73f,-777.10f,-982.04f,-779.10f,-984.72f,-779.68f,-987.34f,-779.62f,-987.97f,-780.77f,-990.90f,-779.45f,-993.07f,-777.23f,-1001.17f,-784.46f,-1026.44f,-758.06f,-1010.27f,-742.92f,-1015.55f,-737.78f,-995.51f,-718.20f,-964.50f,-749.69f,-957.82f,-743.71f,-942.18f,-759.66f,-969.41f,-785.73f},new int[]{36},new int[]{0,1,2,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,14,17,0,2,4,5,5,7,8,8,10,11,11,13,14,17,14,16,8,2,5,0,8,11,11,14,0,8,0,2}),
            new Plan(new float[]{220.01f,10.49f,206.54f,25.04f,204.42f,22.68f,200.07f,27.52f,235.78f,61.59f,245.80f,51.26f,247.80f,53.37f,253.11f,47.76f,250.94f,45.35f,262.30f,33.74f,228.89f,2.57f,212.91f,-35.12f,204.34f,-25.85f},new int[]{26},new int[]{1,2,3,1,4,5,5,6,7,8,9,10,10,11,12,4,1,3,5,7,8,0,10,12,0,1,5,0,8,10,8,0,5}),
            new Plan(new float[]{465.45f,101.15f,469.22f,102.98f,480.28f,90.85f,477.46f,85.68f,473.52f,81.41f,468.72f,77.83f,463.70f,75.13f,452.69f,86.92f,454.33f,90.48f,427.27f,118.99f,439.13f,130.48f},new int[]{22},new int[]{0,1,2,0,3,4,7,5,6,5,7,8,0,9,10,3,0,2,5,8,4,9,0,8,0,4,8}),
            new Plan(new float[]{431.56f,138.16f,418.90f,126.33f,376.61f,171.60f,389.27f,183.43f},new int[]{8},new int[]{0,1,2,2,3,0})
        };
        static readonly Plan[] Shell={
            new Plan(new float[]{90.95f,-191.95f,168.35f,-118.35f,169.65f,-108.50f,170.35f,-61.35f,170.15f,-58.50f,166.75f,-34.95f,127.55f,7.65f,127.45f,7.50f,125.20f,9.90f,55.05f,84.30f,68.95f,97.80f,122.05f,42.10f,132.25f,51.70f,233.45f,-57.30f,237.55f,-56.10f,291.25f,-4.75f,306.05f,-20.10f,328.45f,-37.55f,360.95f,-55.50f,396.95f,-67.90f,434.65f,-72.55f,466.45f,-70.90f,507.65f,-59.95f,545.85f,-40.50f,578.05f,-13.70f,580.75f,-16.35f,581.75f,-15.30f,634.95f,-67.35f,632.55f,-69.75f,641.80f,-78.85f,638.55f,-82.30f,642.55f,-86.55f,620.85f,-105.95f,591.95f,-126.30f,571.95f,-137.50f,575.55f,-144.70f,570.55f,-146.10f,576.55f,-167.35f,574.75f,-168.10f,575.65f,-170.90f,600.25f,-166.55f,603.25f,-169.95f,601.15f,-176.35f,599.55f,-176.70f,602.55f,-196.30f,649.55f,-246.60f,648.45f,-248.50f,641.15f,-246.70f,596.25f,-199.10f,593.45f,-179.50f,568.15f,-183.50f,564.15f,-171.50f,550.65f,-176.30f,512.25f,-195.95f,509.75f,-197.55f,487.55f,-213.70f,458.85f,-241.95f,453.65f,-247.95f,451.90f,-315.90f,448.65f,-430.95f,445.75f,-547.55f,443.65f,-547.75f,443.65f,-550.35f,461.15f,-544.30f,483.05f,-527.75f,516.25f,-557.90f,529.95f,-543.70f,529.85f,-543.55f,537.05f,-536.30f,545.95f,-544.95f,525.25f,-566.70f,540.15f,-581.30f,529.05f,-592.10f,555.25f,-602.50f,550.55f,-614.10f,540.90f,-610.45f,518.15f,-600.70f,499.55f,-612.55f,469.05f,-624.90f,475.45f,-652.35f,463.35f,-655.30f,461.55f,-648.50f,456.75f,-627.90f,426.25f,-630.75f,406.25f,-629.50f,388.85f,-625.95f,383.75f,-642.90f,383.90f,-642.90f,380.55f,-652.95f,368.65f,-649.50f,371.50f,-639.55f,376.85f,-622.35f,356.15f,-613.75f,328.85f,-595.75f,305.35f,-603.95f,306.75f,-607.95f,296.90f,-611.35f,291.75f,-595.35f,318.35f,-586.50f,307.85f,-574.90f,323.45f,-561.15f,303.85f,-538.35f,313.35f,-530.15f,333.05f,-552.90f,367.85f,-524.70f,384.35f,-539.50f,406.15f,-549.50f,406.15f,-546.90f,404.15f,-546.75f,407.30f,-423.55f,411.35f,-276.15f,411.20f,-276.15f,412.25f,-246.75f,395.95f,-226.75f,370.65f,-202.55f,353.85f,-189.90f,328.05f,-174.50f,304.70f,-163.95f,273.65f,-154.30f,252.35f,-150.15f,221.75f,-147.90f,195.75f,-148.75f,182.95f,-161.30f,182.85f,-161.15f,136.45f,-205.30f,116.85f,-224.15f,92.35f,-247.30f,99.65f,-254.90f,67.45f,-285.75f,28.75f,-322.50f,37.75f,-346.70f,31.25f,-349,21.55f,-321.50f,22.75f,-320.10f,14.05f,-313.95f,13.85f,-345.65f,11.15f,-344.35f,3.25f,-359.55f,-2.75f,-356.70f,7.75f,-336.10f,7.35f,-311.55f,9.75f,-309.10f,-5.55f,-293.10f,-12.90f,-283.10f,-17.25f,-276.15f,54.40f,-207.80f,64.25f,-217.35f,90.85f,-191.90f},new int[]{296},new int[]{6,7,8,11,9,10,5,12,13,14,15,16,23,24,25,25,26,27,28,29,30,30,31,32,52,22,34,34,35,36,36,37,38,43,40,41,41,42,43,47,45,46,44,47,48,39,50,51,107,61,106,59,60,61,63,64,65,66,67,68,66,69,70,70,71,72,75,73,74,72,75,76,63,77,78,81,79,80,78,81,82,106,84,85,86,87,88,88,89,90,103,92,93,94,95,96,94,97,98,98,99,100,100,101,102,103,104,105,107,108,109,110,111,112,121,122,123,142,128,141,126,127,128,129,130,131,129,132,133,139,135,136,136,137,138,134,140,141,144,146,143,146,144,145,146,147,0,9,11,8,14,16,17,28,25,27,28,30,32,49,40,43,45,47,44,61,107,59,76,65,70,69,66,68,73,75,72,81,78,79,106,85,91,90,86,88,86,90,91,97,94,96,100,102,103,92,105,106,59,107,109,57,110,112,1,123,124,133,128,129,132,129,131,136,138,139,128,143,146,124,0,1,8,11,6,117,17,18,25,28,23,23,32,33,49,44,48,65,66,70,70,72,76,62,78,82,86,91,85,93,94,98,93,100,103,58,109,110,128,146,126,134,128,133,135,139,134,143,128,142,12,6,11,17,118,14,32,23,28,44,49,43,77,65,76,65,77,63,84,106,83,100,93,98,92,103,105,141,128,134,140,134,139,125,0,124,6,12,5,116,18,19,34,23,33,40,49,39,78,62,63,106,91,92,126,146,125,0,125,146,4,5,13,22,52,21,23,34,22,50,39,49,83,62,82,123,1,121,3,4,13,52,34,36,38,39,51,83,106,62,2,121,1,2,3,13,54,21,53,36,38,51,62,106,61,121,2,120,120,2,13,55,21,54,36,51,52,109,58,59,13,119,120,119,13,14,21,52,53,110,57,58,14,118,119,20,114,19,56,57,112,17,117,118,113,56,112,18,116,117,56,113,55,19,115,116,114,55,113,19,114,115,20,55,114,21,55,20}),
            new Plan(new float[]{697.50f,-209.40f,704.65f,-216.50f,702.45f,-218.75f,706.35f,-222.90f,696.35f,-232.30f,713.45f,-249.95f,723.25f,-240.70f,732.95f,-250.90f,723.05f,-260.30f,741.25f,-279.50f,751.15f,-270.10f,762.25f,-282.15f,752.45f,-291.70f,768.95f,-308.90f,778.85f,-299.50f,788.55f,-309.75f,778.55f,-319.30f,796.75f,-338.30f,806.65f,-328.90f,817.55f,-340.70f,782.95f,-373.15f,774.80f,-364.70f,730.05f,-316.95f,729.90f,-317.10f,703.15f,-288.50f,682.70f,-267.05f,670.55f,-254.10f,657.90f,-250.90f,685.15f,-225.10f,683.20f,-223.05f},new int[]{60},new int[]{0,1,2,2,3,4,5,6,7,9,10,11,13,14,15,17,18,19,17,20,21,22,23,24,4,26,28,26,27,28,28,29,0,28,2,4,5,7,8,9,11,12,13,15,16,20,17,19,26,4,25,2,28,0,24,5,8,22,9,12,22,16,21,16,17,21,5,24,25,25,4,5,16,22,13,24,9,22,24,8,9,13,22,12}),
            new Plan(new float[]{34.40f,134.10f,45.20f,122.70f,44.90f,122,33.70f,122.30f,30.25f,119.45f,25.25f,124.50f},new int[]{12},new int[]{3,1,2,3,4,5,1,3,0,0,3,5}),
            new Plan(new float[]{-436.70f,438.90f,-438.45f,441.50f,-431.65f,481.80f,-430.90f,482.30f,-432.65f,485.60f,-435.05f,484.40f,-444.50f,505.50f,-458.90f,539.90f,-455.85f,540.90f,-457.85f,546,-451.90f,557.50f,-450.50f,559.20f,-449.10f,559.70f,-447.25f,558.80f,-442.65f,569,-438.85f,570.10f,-439.30f,573.20f,-427.05f,576.40f,-427.25f,579.30f,-425.25f,583.40f,-423.90f,584.90f,-421.65f,586.20f,-422.90f,592.90f,-417.65f,594.40f,-422.90f,631.50f,-408.70f,648.20f,-408.80f,660.50f,-403.05f,660.70f,-400.65f,623.20f,-396.50f,592.40f,-370.65f,597.70f,-364.90f,576.60f,-358.90f,557.90f,-354.45f,559.50f,-347.90f,543.60f,-336.85f,521.90f,-325.25f,503.70f,-329.85f,500.20f,-324.65f,493.40f,-320.65f,496.50f,-306.85f,478.90f,-294.70f,465.50f,-282.10f,453.60f,-269.45f,443.20f,-272.85f,438.60f,-250.70f,422.90f,-247.70f,427.60f,-232.70f,418.90f,-216.50f,410.50f,-185.90f,398.70f,-186.90f,395.90f,-177.85f,393,-176.90f,396.30f,-160.65f,391.70f,-130.85f,387.20f,-101.10f,386.20f,-101.05f,383.60f,-70.30f,384.90f,-69.45f,380.60f,-67.65f,380.90f,-65.85f,364.60f,-68.30f,364.80f,-68.30f,363.60f,-67.10f,363.50f,-64.50f,341.70f,-58.10f,338.50f,-55.70f,334.50f,-55.45f,329.90f,-56.90f,326.50f,-59.45f,323.70f,-57.45f,310.70f,-66.65f,309.60f,-66.45f,307.10f,-81.10f,305.70f,-105.50f,305.10f,-119.50f,305.40f,-119.50f,306.60f,-144.70f,308.80f,-144.30f,312.90f,-154.05f,314.20f,-154.30f,310.40f,-181.25f,296,-182.25f,292.90f,-187.90f,294.60f,-187.50f,296.10f,-188.25f,296.30f,-190.25f,290,-188.65f,289.50f,-218.85f,188.90f,-225.55f,165.85f,-225.70f,165.90f,-236.10f,131.40f,-240.70f,114.30f,-228.45f,117.10f,-229.10f,120.30f,-219.70f,122.50f,-219.05f,119.40f,-215.30f,120.30f,-207.25f,116.40f,-202.45f,96.20f,-228.05f,90.10f,-226.50f,84.40f,-237.65f,81.70f,-234.65f,68.30f,-232.50f,68.90f,-226.75f,47.10f,-231.10f,46.60f,-222.70f,16.90f,-225.30f,17,-223.95f,10.30f,-245.90f,9.70f,-257.25f,11.90f,-273.70f,16.65f,-288.85f,25,-298.25f,31.80f,-304.90f,37.50f,-313.85f,47.40f,-321.90f,58.90f,-327.90f,70.50f,-330.65f,77.20f,-325.85f,81.80f,-324.05f,77.40f,-322.50f,78.70f,-323.50f,83.10f,-315.90f,90.50f,-294.10f,110.80f,-294.25f,110.90f,-286.25f,118.40f,-279.65f,116.40f,-277.90f,122.10f,-279.30f,122.50f,-259.65f,188.65f,-259.50f,188.60f,-252.80f,211.70f,-235.45f,269.20f,-235.55f,269.25f,-225.90f,300.70f,-224.50f,300.30f,-222.10f,308.20f,-223.85f,308.70f,-240.65f,340.10f,-242.25f,340.80f,-244.85f,335.30f,-262.85f,343.60f,-278.90f,352.20f,-293.45f,360.80f,-315.05f,375.40f,-329.65f,387,-343.65f,399.50f,-367.10f,422.40f,-363.65f,425.10f,-365.45f,426.60f,-397.70f,431.90f,-399.05f,434.10f,-532.50f,338.50f,-525.25f,328.50f,-561.25f,303.50f,-572.65f,305.30f,-588.65f,327.90f,-587.10f,339.80f,-551.50f,364.80f,-549.50f,362.30f},new int[]{324},new int[]{3,1,2,4,5,6,6,7,8,8,9,10,13,11,12,13,14,15,15,16,17,17,18,19,19,20,21,21,22,23,28,24,25,25,26,27,29,30,31,32,33,34,35,36,37,38,39,40,42,43,44,45,46,47,48,49,50,51,52,53,54,55,56,56,57,58,61,59,60,62,63,64,68,65,66,66,67,68,69,70,71,71,72,73,76,74,75,76,77,78,79,80,81,84,82,83,134,87,88,88,89,90,96,94,95,96,97,98,96,99,100,100,101,102,106,104,105,106,107,108,108,109,110,106,112,113,103,113,114,102,115,116,121,117,118,121,119,120,122,123,124,125,126,127,132,130,131,86,134,137,137,135,136,138,139,140,141,142,143,45,144,145,151,40,150,150,148,149,151,152,153,154,155,156,156,157,158,161,159,160,153,1,3,13,6,8,11,13,10,13,15,17,17,19,21,28,25,27,29,31,32,4,35,3,44,148,42,147,44,146,141,47,48,62,56,61,59,61,58,69,65,68,69,71,73,56,74,76,82,84,81,132,91,129,94,96,93,99,96,98,104,106,103,106,108,110,112,106,111,122,117,121,119,121,118,102,125,128,125,127,128,130,132,129,135,137,134,45,143,144,40,151,38,159,156,158,154,159,161,17,6,13,10,13,8,24,28,23,3,35,37,47,143,45,138,51,79,58,61,56,65,69,64,64,73,74,85,81,84,92,129,91,93,96,100,113,103,106,111,106,110,117,122,116,102,128,92,134,88,133,45,145,146,156,159,154,154,161,0,32,6,17,29,23,28,35,4,34,64,56,62,73,64,69,81,85,79,92,93,100,115,103,114,124,116,122,87,134,86,41,150,40,154,0,153,6,32,4,23,29,21,56,76,54,56,64,74,92,100,102,103,115,102,85,137,138,150,41,148,1,153,0,29,17,21,79,54,78,54,76,78,116,124,102,38,151,37,37,153,3,17,29,32,54,79,53,125,102,124,153,37,151,34,4,32,53,79,51,129,92,128,42,148,41,140,51,138,91,132,90,148,44,147,50,140,48,90,132,88,45,146,44,138,79,85,133,88,132,143,47,141,141,48,140,86,137,85,51,140,50}),
            new Plan(new float[]{-403.65f,684.80f,-400.25f,684.40f,-404.10f,665.80f,-408.80f,666.30f,-408.85f,671.50f,-410.85f,671.70f,-413.90f,675.80f},new int[]{14},new int[]{4,1,2,2,3,4,4,5,6,1,4,0,4,6,0}),
            new Plan(new float[]{-801.55f,522.90f,-798.35f,523.10f,-794.65f,519.30f,-776.25f,537.10f,-779.55f,540.10f,-775.65f,543.70f,-776.30f,544.65f,-771.85f,549.50f,-767.55f,545.50f,-709.65f,601.35f,-705.65f,600.95f,-695.35f,590.50f,-695.25f,585.90f,-704.75f,577.15f,-697.85f,568.90f,-697.55f,565.95f,-701.25f,562.35f,-704.45f,563.15f,-711.05f,571.55f,-712.65f,570.10f,-717.15f,570.30f,-826.55f,464.90f,-835.95f,464.55f,-845.85f,474.90f,-845.55f,483.55f,-851.90f,484,-852.05f,484.35f,-816.15f,518.55f,-811.55f,513.90f},new int[]{58},new int[]{0,1,2,3,4,5,5,6,7,11,13,10,13,11,12,17,14,15,15,16,17,18,19,20,23,21,22,21,23,24,24,25,26,24,27,28,28,0,2,8,5,7,10,13,9,18,14,17,28,21,24,27,24,26,5,8,3,20,9,13,14,18,13,21,28,2,20,3,8,13,18,20,3,21,2,9,20,8,21,3,20})
        };
        static readonly Plan[] Ground={
            new Plan(new float[]{704.65f,-216.50f,702.45f,-218.75f,706.35f,-222.90f,696.35f,-232.30f,713.45f,-249.95f,723.25f,-240.70f,732.95f,-250.90f,723.05f,-260.30f,741.25f,-279.50f,751.15f,-270.10f,762.25f,-282.15f,752.45f,-291.70f,768.95f,-308.90f,778.85f,-299.50f,788.55f,-309.75f,778.55f,-319.30f,796.75f,-338.30f,806.65f,-328.90f,817.55f,-340.70f,782.95f,-373.15f,774.80f,-364.70f,730.05f,-316.95f,729.90f,-317.10f,703.15f,-288.50f,670.55f,-254.10f,657.90f,-250.90f,685.15f,-225.10f,683.20f,-223.05f,697.50f,-209.40f},new int[]{58},new int[]{1,2,3,4,5,6,8,9,10,12,13,14,16,17,18,16,19,20,21,22,23,24,25,26,26,27,28,28,0,1,4,6,7,8,10,11,12,14,15,19,16,18,3,24,26,26,28,1,23,4,7,21,8,11,21,15,20,15,16,20,4,23,24,26,1,3,23,7,8,15,21,12,8,21,23,24,3,4,12,21,11}),
            new Plan(new float[]{168.35f,-118.35f,169.65f,-108.50f,170.35f,-61.35f,170.15f,-58.50f,166.75f,-34.95f,127.55f,7.65f,127.45f,7.50f,55.05f,84.30f,68.95f,97.80f,122.05f,42.10f,132.25f,51.70f,233.45f,-57.30f,237.55f,-56.10f,291.25f,-4.75f,306.05f,-20.10f,328.45f,-37.55f,360.95f,-55.50f,396.95f,-67.90f,434.65f,-72.55f,466.45f,-70.90f,507.65f,-59.95f,545.85f,-40.50f,578.05f,-13.70f,580.75f,-16.35f,581.75f,-15.30f,634.95f,-67.35f,632.55f,-69.75f,641.80f,-78.85f,638.55f,-82.30f,642.55f,-86.55f,620.85f,-105.95f,591.95f,-126.30f,571.95f,-137.50f,575.55f,-144.70f,570.55f,-146.10f,576.55f,-167.35f,574.75f,-168.10f,575.65f,-170.90f,600.25f,-166.55f,603.25f,-169.95f,601.15f,-176.35f,599.55f,-176.70f,602.55f,-196.30f,649.55f,-246.60f,648.45f,-248.50f,641.15f,-246.70f,596.25f,-199.10f,593.45f,-179.50f,568.15f,-183.50f,564.15f,-171.50f,550.65f,-176.30f,512.25f,-195.95f,509.75f,-197.55f,487.55f,-213.70f,458.85f,-241.95f,453.65f,-247.95f,448.65f,-430.95f,445.75f,-547.55f,443.65f,-547.75f,443.65f,-550.35f,461.15f,-544.30f,483.05f,-527.75f,516.25f,-557.90f,529.95f,-543.70f,529.85f,-543.55f,537.05f,-536.30f,545.95f,-544.95f,525.25f,-566.70f,540.15f,-581.30f,529.05f,-592.10f,555.25f,-602.50f,550.55f,-614.10f,540.90f,-610.45f,518.15f,-600.70f,499.55f,-612.55f,469.05f,-624.90f,475.45f,-652.35f,463.35f,-655.30f,461.55f,-648.50f,456.75f,-627.90f,426.25f,-630.75f,406.25f,-629.50f,388.85f,-625.95f,383.75f,-642.90f,383.90f,-642.90f,380.55f,-652.95f,368.65f,-649.50f,371.50f,-639.55f,376.85f,-622.35f,356.15f,-613.75f,328.85f,-595.75f,305.35f,-603.95f,306.75f,-607.95f,296.90f,-611.35f,291.75f,-595.35f,318.35f,-586.50f,307.85f,-574.90f,323.45f,-561.15f,303.85f,-538.35f,313.35f,-530.15f,333.05f,-552.90f,367.85f,-524.70f,384.35f,-539.50f,406.15f,-549.50f,406.15f,-546.90f,404.15f,-546.75f,407.30f,-423.55f,411.35f,-276.15f,411.20f,-276.15f,412.25f,-246.75f,395.95f,-226.75f,370.65f,-202.55f,353.85f,-189.90f,328.05f,-174.50f,304.70f,-163.95f,273.65f,-154.30f,252.35f,-150.15f,221.75f,-147.90f,195.75f,-148.75f,182.95f,-161.30f,182.85f,-161.15f,116.85f,-224.15f,92.35f,-247.30f,99.65f,-254.90f,28.75f,-322.50f,37.75f,-346.70f,31.25f,-349,21.55f,-321.50f,22.75f,-320.10f,14.05f,-313.95f,13.85f,-345.65f,11.15f,-344.35f,3.25f,-359.55f,-2.75f,-356.70f,7.75f,-336.10f,7.35f,-311.55f,9.75f,-309.10f,-5.55f,-293.10f,-12.90f,-283.10f,-17.25f,-276.15f,54.40f,-207.80f,64.25f,-217.35f},new int[]{284},new int[]{9,6,7,7,8,9,4,10,11,12,13,14,21,22,23,23,24,25,26,27,28,28,29,30,50,20,32,32,33,34,34,35,36,41,38,39,39,40,41,45,43,44,42,45,46,37,48,49,56,57,58,60,61,62,63,64,65,63,66,67,67,68,69,72,70,71,69,72,73,60,74,75,78,76,77,75,78,79,103,81,82,83,84,85,85,86,87,100,89,90,91,92,93,91,94,95,95,96,97,97,98,99,100,101,102,104,105,106,107,108,109,118,119,120,124,136,122,122,123,124,124,125,126,124,127,128,134,130,131,131,132,133,129,135,136,139,141,138,141,139,140,6,9,5,12,14,15,26,23,25,26,28,30,47,38,41,43,45,42,104,58,103,73,62,67,66,63,65,70,72,69,78,75,76,103,82,88,87,83,85,83,87,88,94,91,93,97,99,100,89,102,103,56,104,106,55,107,109,122,141,121,127,124,126,131,133,134,138,141,137,10,5,9,114,15,16,23,26,21,21,30,31,47,42,46,62,63,67,67,69,73,59,75,79,83,88,82,90,91,95,90,97,100,56,106,107,129,124,128,130,134,129,137,141,136,5,10,4,15,115,12,30,21,26,42,47,41,74,62,73,62,74,60,81,103,80,97,90,95,89,100,102,136,124,129,135,129,134,121,0,120,3,4,11,113,16,17,32,21,31,38,47,37,75,59,60,103,88,89,0,121,141,122,136,141,2,3,11,50,34,49,21,32,20,48,37,47,80,59,79,120,0,118,1,2,11,50,32,34,36,37,49,80,103,59,1,118,0,117,1,11,20,50,19,34,36,49,59,103,58,118,1,117,116,11,12,51,19,50,58,104,56,11,116,117,52,19,51,107,55,56,12,115,116,19,53,18,54,55,109,15,114,115,110,54,109,16,113,114,54,110,53,17,112,113,111,53,110,17,111,112,18,53,111,18,111,17,53,19,52}),
            new Plan(new float[]{45.20f,122.70f,44.90f,122,33.70f,122.30f,30.25f,119.45f,25.25f,124.50f,34.40f,134.10f},new int[]{12},new int[]{0,1,2,2,3,4,2,5,0,5,2,4}),
            new Plan(new float[]{-438.45f,441.50f,-431.65f,481.80f,-430.90f,482.30f,-432.65f,485.60f,-435.05f,484.40f,-444.50f,505.50f,-458.90f,539.90f,-455.85f,540.90f,-457.85f,546,-451.90f,557.50f,-450.50f,559.20f,-449.10f,559.70f,-447.25f,558.80f,-442.65f,569,-438.85f,570.10f,-439.30f,573.20f,-427.05f,576.40f,-427.25f,579.30f,-425.25f,583.40f,-423.90f,584.90f,-421.65f,586.20f,-422.90f,592.90f,-417.65f,594.40f,-422.90f,631.50f,-408.70f,648.20f,-408.80f,660.50f,-403.05f,660.70f,-400.65f,623.20f,-396.50f,592.40f,-370.65f,597.70f,-364.90f,576.60f,-358.90f,557.90f,-354.45f,559.50f,-347.90f,543.60f,-336.85f,521.90f,-325.25f,503.70f,-329.85f,500.20f,-324.65f,493.40f,-320.65f,496.50f,-306.85f,478.90f,-294.70f,465.50f,-282.10f,453.60f,-269.45f,443.20f,-272.85f,438.60f,-250.70f,422.90f,-247.70f,427.60f,-232.70f,418.90f,-216.50f,410.50f,-185.90f,398.70f,-186.90f,395.90f,-177.85f,393,-176.90f,396.30f,-160.65f,391.70f,-130.85f,387.20f,-101.10f,386.20f,-101.05f,383.60f,-70.30f,384.90f,-69.45f,380.60f,-67.65f,380.90f,-65.85f,364.60f,-68.30f,364.80f,-68.30f,363.60f,-67.10f,363.50f,-64.50f,341.70f,-58.10f,338.50f,-55.70f,334.50f,-55.45f,329.90f,-56.90f,326.50f,-59.45f,323.70f,-57.45f,310.70f,-66.65f,309.60f,-66.45f,307.10f,-81.10f,305.70f,-105.50f,305.10f,-119.50f,305.40f,-119.50f,306.60f,-144.70f,308.80f,-144.30f,312.90f,-154.05f,314.20f,-154.30f,310.40f,-181.25f,296,-182.25f,292.90f,-187.90f,294.60f,-187.50f,296.10f,-188.25f,296.30f,-190.25f,290,-188.65f,289.50f,-218.85f,188.90f,-225.55f,165.85f,-225.70f,165.90f,-236.10f,131.40f,-240.70f,114.30f,-228.45f,117.10f,-229.10f,120.30f,-219.70f,122.50f,-219.05f,119.40f,-215.30f,120.30f,-207.25f,116.40f,-202.45f,96.20f,-228.05f,90.10f,-226.50f,84.40f,-237.65f,81.70f,-234.65f,68.30f,-232.50f,68.90f,-226.75f,47.10f,-231.10f,46.60f,-222.70f,16.90f,-225.30f,17,-223.95f,10.30f,-245.90f,9.70f,-257.25f,11.90f,-273.70f,16.65f,-288.85f,25,-298.25f,31.80f,-304.90f,37.50f,-313.85f,47.40f,-321.90f,58.90f,-327.90f,70.50f,-330.65f,77.20f,-325.85f,81.80f,-324.05f,77.40f,-322.50f,78.70f,-323.50f,83.10f,-315.90f,90.50f,-294.10f,110.80f,-294.25f,110.90f,-286.25f,118.40f,-279.65f,116.40f,-277.90f,122.10f,-279.30f,122.50f,-235.55f,269.25f,-225.90f,300.70f,-224.50f,300.30f,-222.10f,308.20f,-223.85f,308.70f,-240.65f,340.10f,-242.25f,340.80f,-244.85f,335.30f,-262.85f,343.60f,-278.90f,352.20f,-293.45f,360.80f,-315.05f,375.40f,-329.65f,387,-343.65f,399.50f,-367.10f,422.40f,-363.65f,425.10f,-365.45f,426.60f,-397.70f,431.90f,-399.05f,434.10f,-532.50f,338.50f,-525.25f,328.50f,-561.25f,303.50f,-572.65f,305.30f,-588.65f,327.90f,-587.10f,339.80f,-551.50f,364.80f,-549.50f,362.30f,-436.70f,438.90f},new int[]{316},new int[]{0,1,2,3,4,5,5,6,7,7,8,9,12,10,11,12,13,14,14,15,16,16,17,18,18,19,20,20,21,22,27,23,24,24,25,26,28,29,30,31,32,33,34,35,36,37,38,39,41,42,43,44,45,46,47,48,49,50,51,52,53,54,55,55,56,57,60,58,59,61,62,63,67,64,65,65,66,67,68,69,70,70,71,72,75,73,74,75,76,77,78,79,80,83,81,82,130,86,87,87,88,89,95,93,94,95,96,97,95,98,99,99,100,101,105,103,104,105,106,107,107,108,109,105,111,112,102,112,113,101,114,115,120,116,117,120,118,119,121,122,123,124,125,126,87,129,130,130,131,132,133,134,135,136,137,138,44,139,140,146,39,145,145,143,144,146,147,148,149,150,151,151,152,153,156,154,155,148,0,2,12,5,7,10,12,9,12,14,16,16,18,20,27,24,26,28,30,31,3,34,2,43,143,41,142,43,141,136,46,47,61,55,60,58,60,57,68,64,67,68,70,72,55,73,75,81,83,80,90,128,89,93,95,92,98,95,97,103,105,102,105,107,109,111,105,110,121,116,120,118,120,117,101,124,127,124,126,127,85,130,132,44,138,139,39,146,37,154,151,153,149,154,156,16,5,12,9,12,7,23,27,22,2,34,36,46,138,44,133,50,78,57,60,55,64,68,63,63,72,73,84,80,83,91,128,90,92,95,99,112,102,105,110,105,109,116,121,115,101,127,91,84,132,133,44,140,141,151,154,149,149,156,157,31,5,16,28,22,27,34,3,33,63,55,61,72,63,68,80,84,78,91,92,99,114,102,113,123,115,121,40,145,39,149,157,148,5,31,3,22,28,20,55,75,53,55,63,73,91,99,101,102,114,101,145,40,143,0,148,157,28,16,20,78,53,77,53,75,77,115,123,101,37,146,36,36,148,2,16,28,31,53,78,52,124,101,123,148,36,146,33,3,31,52,78,50,128,91,127,41,143,40,135,50,133,129,89,128,143,43,142,49,135,47,89,129,87,44,141,43,133,78,84,86,130,85,138,46,136,136,47,135,85,132,84,50,135,49}),
            new Plan(new float[]{-400.25f,684.40f,-404.10f,665.80f,-408.80f,666.30f,-408.85f,671.50f,-410.85f,671.70f,-413.90f,675.80f,-403.65f,684.80f},new int[]{14},new int[]{3,1,2,3,4,5,3,6,0,1,3,0,6,3,5}),
            new Plan(new float[]{-798.35f,523.10f,-794.65f,519.30f,-776.25f,537.10f,-779.55f,540.10f,-775.65f,543.70f,-776.30f,544.65f,-771.85f,549.50f,-767.55f,545.50f,-709.65f,601.35f,-705.65f,600.95f,-695.35f,590.50f,-695.25f,585.90f,-704.75f,577.15f,-697.85f,568.90f,-697.55f,565.95f,-701.25f,562.35f,-704.45f,563.15f,-711.05f,571.55f,-712.65f,570.10f,-717.15f,570.30f,-826.55f,464.90f,-835.95f,464.55f,-845.85f,474.90f,-845.55f,483.55f,-851.90f,484,-852.05f,484.35f,-816.15f,518.55f,-811.55f,513.90f,-801.55f,522.90f},new int[]{58},new int[]{2,3,4,4,5,6,10,12,9,12,10,11,16,13,14,14,15,16,17,18,19,22,20,21,20,22,23,23,24,25,23,26,27,1,28,0,7,4,6,9,12,8,17,13,16,27,20,23,26,23,25,28,1,27,4,7,2,19,8,12,13,17,12,20,27,1,19,2,7,12,17,19,2,20,1,8,19,7,20,2,19})
        };
        static readonly Plan[] Fingers={
            new Plan(new float[]{-8.65f,-267.95f,-11,-270.15f,-13.65f,-267.40f,-30.55f,-261,-32.85f,-266.80f,-35.85f,-265.50f,-33.75f,-259.80f,-39.25f,-257.80f,-38.05f,-254.70f,-11.95f,-264.60f},new int[]{20},new int[]{0,1,2,3,4,5,6,7,8,2,9,0,9,2,3,3,5,6,3,8,9,8,3,6}),
            new Plan(new float[]{-1.55f,-226.20f,2.85f,-222,0.05f,-219.50f,-12.55f,-225.50f,-14.65f,-223.20f,0.65f,-215.70f,22.50f,-238.25f,20.25f,-240.40f,5.15f,-224.50f,0.75f,-228.70f},new int[]{20},new int[]{2,3,4,8,6,7,8,9,0,2,4,5,6,8,5,8,0,1,1,2,5,5,8,1}),
            new Plan(new float[]{28.25f,-195.10f,32.85f,-190.80f,25.55f,-183.20f,27.85f,-181.10f,35.05f,-188.70f,37.65f,-186.20f,41.45f,-190.10f,38.75f,-192.60f,54.40f,-207.80f,51.50f,-210.55f,36.45f,-194.80f,31.95f,-199.10f},new int[]{24},new int[]{1,2,3,7,5,6,7,8,9,10,11,0,1,3,4,5,7,4,7,9,10,10,0,1,1,4,7,7,10,1}),
            new Plan(new float[]{65.95f,-179.10f,70.45f,-174.90f,59.65f,-163.40f,61.95f,-161.30f,72.75f,-172.70f,75.35f,-170.20f,79.05f,-174.10f,76.45f,-176.60f,90.85f,-191.90f,88.60f,-194.05f,74.15f,-178.80f,69.65f,-183},new int[]{24},new int[]{1,2,3,4,5,6,10,8,9,1,11,0,1,3,4,4,6,7,8,10,7,11,1,10,1,4,7,7,10,1}),
            new Plan(new float[]{112.45f,-137.50f,116.65f,-133.10f,99.45f,-130.50f,99.95f,-127.30f,119.75f,-130.80f,136.15f,-149,133.95f,-151.10f,119.35f,-135.80f,114.85f,-140},new int[]{18},new int[]{1,2,3,7,5,6,7,8,0,1,3,4,5,7,4,7,0,1,1,4,7}),
            new Plan(new float[]{140.25f,-69,138.95f,-62.90f,139.55f,-73.70f,136.55f,-74,135.75f,-60,139.55f,-59.90f,139.45f,-56.40f,143.75f,-56.30f,143.95f,-59.50f,170.15f,-58.50f,170.35f,-61.40f,144.55f,-62.80f,144.85f,-68.80f},new int[]{26},new int[]{1,2,3,1,4,5,8,6,7,11,9,10,11,12,0,4,1,3,6,8,5,9,11,8,11,0,1,11,5,8,5,11,1}),
            new Plan(new float[]{113.45f,-14.40f,106.65f,-7.10f,125.20f,9.90f,127.45f,7.50f,111.75f,-7.50f,116.05f,-12},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{65.85f,32.20f,58.45f,39.80f,60.65f,41.90f,64.75f,37.90f,82.30f,55.40f,85.10f,52.40f,67.45f,35.10f,68.85f,33.20f},new int[]{16},new int[]{3,1,2,3,4,5,6,7,0,1,3,0,3,5,6,6,0,3}),
            new Plan(new float[]{45.20f,122.70f,68.95f,97.80f,65.30f,94.25f,38.90f,122.15f,44.90f,122},new int[]{10},new int[]{4,1,2,2,3,4,1,4,0}),
            new Plan(new float[]{31.55f,120.50f,33.70f,122.30f,34.95f,122.25f,40.05f,100,36.45f,99.30f},new int[]{10},new int[]{0,1,2,0,3,4,3,0,2}),
            new Plan(new float[]{34.40f,134.10f,30.50f,130.05f,20.65f,141.60f,24.15f,144.80f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{641.80f,-78.85f,638.55f,-75.65f,642.65f,-71.60f,645.85f,-74.60f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{648.45f,-248.50f,649.55f,-246.60f,645.80f,-242.60f,662.90f,-246.15f,657.90f,-250.90f},new int[]{10},new int[]{1,2,3,1,4,0,4,1,3}),
            new Plan(new float[]{685.70f,-220.65f,683.20f,-223.05f,681.95f,-221.80f,684.55f,-219.40f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{700.35f,-137.50f,736.35f,-87.90f,738.75f,-90.30f,702.85f,-141.30f,690.85f,-202,697.65f,-206.60f,695.95f,-207.90f,697.50f,-209.40f,694.90f,-211.85f,687.95f,-204.60f,688.35f,-195.50f},new int[]{22},new int[]{0,1,2,4,5,6,6,7,8,3,10,0,0,2,3,9,6,8,4,10,3,6,9,4,10,4,9}),
            new Plan(new float[]{772.75f,-366.80f,774.80f,-364.70f,777.10f,-367.10f,775.55f,-368.80f,773.75f,-367.90f},new int[]{10},new int[]{4,1,2,2,3,4,1,4,0}),
            new Plan(new float[]{750.25f,-343.10f,749.35f,-342,751.65f,-340,761.50f,-350.50f,753.85f,-342.40f,752.05f,-344.10f},new int[]{12},new int[]{0,1,2,2,3,4,4,5,0,0,2,4}),
            new Plan(new float[]{725.45f,-316.70f,727.70f,-314.70f,729.90f,-317.10f,728.25f,-318.80f,726.45f,-317.90f},new int[]{10},new int[]{4,1,2,2,3,4,1,4,0}),
            new Plan(new float[]{700.75f,-290.80f,703.15f,-288.50f,710.25f,-296.10f,705.35f,-290.90f,703.65f,-292.60f},new int[]{10},new int[]{1,2,3,1,4,0,4,1,3}),
            new Plan(new float[]{680.40f,-264.60f,682.70f,-267.05f,681.05f,-268.90f,678.15f,-266.90f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{576.75f,-193.80f,570.45f,-197.10f,575.45f,-195.30f,576.45f,-198.40f,568.55f,-201.20f,558.90f,-173.40f,561.85f,-172.30f,568.85f,-192.20f,575.45f,-189.80f},new int[]{18},new int[]{1,2,3,7,5,6,7,8,0,1,3,4,5,7,4,7,0,1,1,4,7}),
            new Plan(new float[]{529.55f,-210,531.85f,-213.50f,525.85f,-217.50f,527.45f,-230.10f,524.45f,-230.30f,523.55f,-219.50f,509.75f,-197.60f,500.90f,-204,509.75f,-197.55f,512.25f,-195.95f,512.25f,-196,523.65f,-213.80f},new int[]{24},new int[]{11,1,2,5,3,4,6,7,8,8,9,10,1,11,0,3,5,2,10,6,8,6,10,11,11,2,5,6,11,5}),
            new Plan(new float[]{478.45f,-253.90f,473.35f,-259.70f,456.40f,-244.80f,458.85f,-242,471.95f,-253.40f,474.55f,-250.40f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{478.05f,-261.60f,478.45f,-274.40f,478.15f,-284.30f,473.75f,-284.30f,473.95f,-278.10f,452.90f,-277.60f,452.95f,-274.40f,473.95f,-274.90f,474.85f,-261.60f},new int[]{18},new int[]{4,1,2,2,3,4,7,5,6,1,8,0,7,1,4,5,7,4,8,1,7}),
            new Plan(new float[]{477.45f,-307.20f,477.25f,-317.10f,451.90f,-315.90f,452,-312.80f,472.95f,-313.20f,473.15f,-307.20f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{476.45f,-340.80f,477.45f,-347.10f,477.55f,-341,480.65f,-341,480.45f,-350.30f,475.65f,-350.70f,475.25f,-369.80f,472.15f,-369.80f,471.95f,-350,450.95f,-349.50f,451.05f,-346.40f,472.05f,-346.80f,472.25f,-340.80f},new int[]{26},new int[]{1,2,3,1,4,5,5,6,7,8,9,10,11,12,0,4,1,3,5,7,8,8,10,11,11,0,1,11,5,8,5,11,1}),
            new Plan(new float[]{474.05f,-413.20f,473.75f,-428.10f,478.35f,-428.80f,478.15f,-442.20f,474.85f,-442.10f,475.15f,-431.90f,474.05f,-438.10f,469.65f,-437.90f,469.85f,-431.70f,448.65f,-431,448.75f,-428.10f,469.95f,-428.60f,470.95f,-413.20f},new int[]{26},new int[]{5,3,4,8,6,7,8,9,10,1,12,0,3,5,2,6,8,5,8,10,11,12,1,11,1,2,5,1,8,11,8,1,5}),
            new Plan(new float[]{471.55f,-494.30f,471.45f,-500.40f,468.05f,-500.30f,468.15f,-494.20f,447.15f,-493.60f,445.95f,-540.30f,447.15f,-490.50f,492.65f,-491.80f,492.55f,-494.90f},new int[]{18},new int[]{0,1,2,4,5,6,0,7,8,0,2,3,3,4,6,3,7,0,7,3,6}),
            new Plan(new float[]{549.75f,-528.80f,549.75f,-531.90f,539.75f,-531.70f,530.55f,-539.70f,532.10f,-541.25f,529.85f,-543.55f,526.05f,-539.80f,536.85f,-528.70f},new int[]{16},new int[]{0,1,2,3,4,5,7,0,2,3,5,6,3,7,2,7,3,6}),
            new Plan(new float[]{583.75f,-564.30f,550.55f,-563.70f,538.95f,-552.40f,529.95f,-561.75f,541.05f,-550.10f,553.45f,-560.70f,583.75f,-561.10f},new int[]{14},new int[]{2,3,4,5,6,0,1,2,4,5,0,1,1,4,5}),
            new Plan(new float[]{591.35f,-582.20f,591.35f,-585.30f,563.75f,-584.90f,549.85f,-596.60f,548.65f,-599.90f,545.55f,-598.65f,547.05f,-595,561.05f,-581.70f},new int[]{16},new int[]{0,1,2,3,4,5,3,7,2,7,0,2,6,3,5,7,3,6}),
            new Plan(new float[]{555.55f,-629.50f,536.45f,-621.90f,540.90f,-610.45f,543.95f,-611.60f,540.65f,-620.20f,556.65f,-626.60f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{509.15f,-648.10f,502.85f,-638.50f,473.85f,-645.40f,473.10f,-642.25f,505.85f,-634.50f,511.85f,-646.60f},new int[]{12},new int[]{1,2,3,1,5,0,1,3,4,5,1,4}),
            new Plan(new float[]{457.85f,-664.50f,453.65f,-647,460.80f,-645.30f,461.55f,-648.50f,457.55f,-649.40f,460.75f,-663.60f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{400.25f,-670,402.25f,-654.10f,401.05f,-652.40f,382.60f,-646.90f,383.90f,-642.90f,406.95f,-649.90f,404.35f,-670.40f},new int[]{14},new int[]{2,3,4,1,6,0,2,4,5,6,1,5,1,2,5}),
            new Plan(new float[]{345.05f,-648.40f,338.55f,-645.40f,334.75f,-653.50f,331.85f,-652.10f,336.95f,-641.10f,343.65f,-644.20f,348.75f,-632.80f,371.50f,-639.55f,370.60f,-642.65f,351.95f,-637.10f,349.95f,-638},new int[]{22},new int[]{1,2,3,9,7,8,1,3,4,7,9,6,5,1,4,6,9,10,1,5,0,5,6,10,10,0,5}),
            new Plan(new float[]{295.60f,-607.30f,296.90f,-611.35f,285.75f,-615.20f,284.35f,-611.20f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{271.45f,-580.60f,271.55f,-577.50f,289.75f,-577.20f,300.35f,-588.40f,301.45f,-592.10f,298.35f,-593.15f,297.45f,-589.90f,289.45f,-581.50f},new int[]{16},new int[]{7,1,2,6,3,4,4,5,6,1,7,0,7,3,6,3,7,2}),
            new Plan(new float[]{249.75f,-553.80f,249.75f,-550.60f,298.95f,-550.70f,308.45f,-543.80f,303.85f,-538.35f,310.55f,-546.20f,301.75f,-553.90f},new int[]{14},new int[]{0,1,2,3,4,5,6,0,2,6,3,5,3,6,2}),
            new Plan(new float[]{297.85f,-527.20f,297.85f,-524.10f,315.35f,-524.10f,324.25f,-534.40f,320.20f,-538.05f,318,-535.50f,319.65f,-534.10f,312.35f,-527.40f},new int[]{16},new int[]{7,1,2,6,4,5,1,7,0,4,6,3,6,7,2,2,3,6}),
            new Plan(new float[]{380.55f,-509.20f,380.75f,-503,344.65f,-502.10f,344.65f,-498.90f,405.35f,-500.50f,405.25f,-503.70f,384.15f,-503.20f,383.95f,-509.20f},new int[]{16},new int[]{1,2,3,6,4,5,1,7,0,4,1,3,7,1,6,4,6,1}),
            new Plan(new float[]{382.75f,-432.30f,382.95f,-422.50f,407.30f,-423.60f,407.20f,-426.80f,386.25f,-426.30f,386.15f,-432.40f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{387.85f,-365.20f,384.55f,-365.10f,384.65f,-359,373.85f,-358.70f,373.85f,-355.60f,409.15f,-356.40f,409.05f,-359.60f,387.95f,-359.10f},new int[]{16},new int[]{7,1,2,2,3,4,7,5,6,1,7,0,7,4,5,4,7,2}),
            new Plan(new float[]{388.55f,-339.60f,383.15f,-339.50f,383.25f,-333.30f,372.85f,-333.10f,372.85f,-331.30f,372.95f,-329.90f,383.35f,-330.10f,383.45f,-326.60f,388.75f,-326.60f,388.75f,-330.40f,409.85f,-330.70f,409.75f,-334,388.65f,-333.50f},new int[]{26},new int[]{12,1,2,2,3,4,4,5,6,6,7,8,9,10,11,1,12,0,2,4,6,6,8,9,9,11,12,9,2,6,2,9,12}),
            new Plan(new float[]{386.75f,-281.80f,386.95f,-272.10f,411.30f,-273.30f,411.20f,-276.15f,411.35f,-276.20f,390.25f,-275.80f,390.15f,-281.90f},new int[]{14},new int[]{5,2,3,3,4,5,5,6,0,2,5,1,5,0,1}),
            new Plan(new float[]{347.65f,-216.70f,341.85f,-212.60f,335.85f,-221.20f,333.45f,-219.40f,353.85f,-189.90f,356.30f,-191.75f,344.15f,-209.10f,350.15f,-213.30f},new int[]{16},new int[]{1,2,3,6,4,5,1,7,0,4,6,3,7,1,6,1,3,6}),
            new Plan(new float[]{303.95f,-191.20f,297.35f,-188.40f,293.35f,-198.10f,290.75f,-197,303.90f,-163.70f,306.80f,-164.90f,298.95f,-184.50f,305.65f,-187.20f},new int[]{16},new int[]{1,2,3,6,4,5,6,7,0,6,3,4,6,0,1,3,6,1}),
            new Plan(new float[]{259.25f,-172.80f,258.65f,-176.90f,245.45f,-174.20f,244.65f,-180.50f,241.65f,-180.10f,242.95f,-170.90f,249.15f,-171.20f,252.35f,-150.20f,236.05f,-148.95f,252.35f,-150.15f,264.80f,-152.60f,255.45f,-150.80f,252.25f,-171.70f},new int[]{26},new int[]{12,1,2,2,3,4,7,8,9,9,10,11,1,12,0,2,4,5,7,9,11,6,2,5,6,7,11,2,6,12,6,11,12}),
            new Plan(new float[]{207.15f,-173.30f,199.95f,-180.10f,193.55f,-185.20f,191.45f,-182.90f,197.35f,-176.50f,182.95f,-161.30f,185.30f,-159,199.65f,-174.30f,204.05f,-170.20f},new int[]{18},new int[]{3,1,2,1,3,4,7,5,6,7,8,0,7,1,4,5,7,4,1,7,0}),
            new Plan(new float[]{159.05f,-220.30f,154.75f,-224.60f,159.95f,-230.10f,157.55f,-232.20f,152.45f,-226.80f,149.75f,-229.20f,146.15f,-225.30f,148.75f,-222.80f,134.15f,-207.50f,136.45f,-205.30f,151.05f,-220.60f,155.45f,-216.50f},new int[]{24},new int[]{1,2,3,4,5,6,10,8,9,10,11,0,1,3,4,4,6,7,8,10,7,10,0,1,1,4,7,7,10,1}),
            new Plan(new float[]{141.05f,-236.10f,130.85f,-245,137.15f,-251.80f,134.85f,-253.90f,126.35f,-244.90f,131.35f,-239.40f,116.85f,-224.15f,119.20f,-221.90f,133.65f,-237.10f,138.15f,-233},new int[]{20},new int[]{1,2,3,8,6,7,8,9,0,1,3,4,6,8,5,8,0,1,1,4,5,5,8,1}),
            new Plan(new float[]{111.45f,-281.50f,106.95f,-285.70f,108.95f,-287.90f,121.55f,-275.90f,123.75f,-278.10f,108.85f,-292.40f,104.65f,-288,102.05f,-290.40f,98.35f,-286.50f,100.95f,-284,85.90f,-268.05f,88.15f,-265.90f,103.25f,-281.80f,107.75f,-277.60f},new int[]{28},new int[]{2,3,4,6,7,8,12,10,11,1,13,0,2,4,5,6,8,9,10,12,9,13,1,12,6,2,5,1,6,9,9,12,1,2,6,1}),
            new Plan(new float[]{89.85f,-300.60f,79.25f,-309.70f,77.15f,-307.40f,80.05f,-303.80f,65.10f,-288,67.40f,-285.75f,82.35f,-301.60f,86.85f,-297.40f},new int[]{16},new int[]{3,1,2,6,4,5,6,7,0,6,1,3,4,6,3,1,6,0}),
            new Plan(new float[]{30.10f,-345.80f,31.25f,-349,25.45f,-351.10f,24.25f,-347.90f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{13.85f,-345.65f,13.90f,-339.10f,17.85f,-341,15.25f,-346.30f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-18.25f,-313.50f,-22.05f,-308.70f,-25.15f,-312.40f,-27.75f,-309.10f,-6.50f,-291.80f,-4.40f,-294.30f,-19.45f,-306.50f,-15.55f,-311.30f},new int[]{16},new int[]{1,2,3,6,4,5,1,7,0,4,6,3,7,1,6,1,3,6}),
            new Plan(new float[]{-33.45f,-287.10f,-30.05f,-292.10f,-14.10f,-281.20f,-12.30f,-283.90f,-30.65f,-297.20f,-36.25f,-289},new int[]{12},new int[]{1,2,3,1,5,0,1,3,4,5,1,4}),
            new Plan(new float[]{-402.95f,671.40f,-403.05f,660.70f,-408.80f,660.50f,-408.80f,666.30f,-404.10f,665.80f},new int[]{10},new int[]{4,2,3,4,0,1,2,4,1}),
            new Plan(new float[]{-192.10f,278,-191.25f,280.90f,-171.65f,275.10f,-172.55f,272.20f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-188.15f,239.20f,-202.40f,243.60f,-201.55f,246.40f,-187.25f,242.10f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-204.55f,184.60f,-218.85f,188.90f,-217.95f,191.80f,-203.75f,187.40f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-225.55f,165.85f,-224.70f,168.80f,-210.65f,164.50f,-211.45f,161.70f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-221.85f,127,-236.10f,131.40f,-235.25f,134.20f,-220.95f,129.90f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-226.75f,47.10f,-227.50f,49.90f,-224.75f,50.20f,-223.95f,47.40f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-223.85f,10.60f,-222.05f,0.50f,-224.85f,0.10f,-226.50f,10.20f,-223.95f,10.30f,-224.60f,13.50f,-221.65f,12.20f,-220.55f,10.80f},new int[]{16},new int[]{4,1,2,2,3,4,0,6,7,1,4,0,6,0,5,0,4,5}),
            new Plan(new float[]{-248.95f,10.30f,-245.95f,9.70f,-248.85f,-23.60f,-251.95f,-23.30f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-275.35f,17.55f,-273.70f,16.65f,-272.35f,16.25f,-276.05f,6.20f,-279.25f,7.50f},new int[]{10},new int[]{1,2,3,1,4,0,4,1,3}),
            new Plan(new float[]{-306.15f,38.90f,-303.95f,36.70f,-311.05f,29.40f,-313.15f,31.50f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-329.45f,90,-322.15f,96.80f,-315.90f,90.50f,-318.15f,88.30f,-322.25f,92.80f,-327.55f,87.80f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{-291.85f,113.15f,-294.25f,110.90f,-300.95f,118.30f,-298.85f,120.30f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-259.65f,188.65f,-260.50f,185.80f,-272.15f,189.40f,-271.25f,192.30f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-251.90f,214.60f,-252.80f,211.70f,-264.45f,215.20f,-263.55f,218},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-234.70f,272.10f,-235.50f,269.20f,-247.15f,272.60f,-246.25f,275.50f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-846.90f,483.65f,-862.75f,468.15f,-865.05f,469.75f,-865.25f,471.75f,-852.05f,484.35f,-851.90f,484},new int[]{12},new int[]{3,1,2,5,3,4,1,5,0,1,3,5}),
            new Plan(new float[]{-797.45f,568.75f,-794.65f,571.75f,-772.85f,548.40f,-776.30f,544.65f,-776.55f,544.95f,-775.15f,546.45f},new int[]{12},new int[]{5,1,2,5,3,4,1,5,0,3,5,2})
        };
        static readonly Plan[] Walls={
            new Plan(new float[]{539.65f,112.20f,538.60f,101.65f,536.25f,89.80f,532.30f,78.75f,527.95f,68.75f,522.30f,59.55f,516.30f,51.55f,505.55f,40.80f,488.60f,29.35f,472.55f,21.75f,454.25f,16.70f,432.30f,16.60f,427.05f,17.20f,405.30f,23,395.60f,27.30f,386.90f,32.30f,376.20f,39.50f,375.15f,38.60f,359.85f,54.45f,360.55f,55.20f,320.15f,98.70f,310.20f,109.10f,311.20f,110.60f,311.30f,112.65f,310.40f,114.50f,308.65f,115.65f,306.60f,115.75f,304.80f,114.80f,304.40f,115.20f,305.35f,116.85f,305.40f,118.90f,304.40f,120.70f,302.65f,121.75f,300.60f,121.80f,299,120.90f,255.95f,166.10f,361.60f,265.80f,364.80f,262.45f,364.55f,262.30f,363.60f,260.45f,363.70f,258.40f,364.80f,256.65f,366.60f,255.70f,368.70f,255.80f,370.50f,256.40f,425.60f,198.20f,466.05f,235.85f,488.55f,212.05f,487.45f,210.10f,487.45f,208.05f,488.55f,206.30f,489.65f,205.70f,489.95f,204.70f,491.45f,203.30f,493.45f,202.80f,495.40f,203.40f,496.10f,203.85f,499.85f,199.70f,499.30f,199.25f,498.45f,197.40f,498.65f,195.35f,499.85f,193.70f,501.70f,192.85f,503.75f,193.05f,505.20f,193.60f,518.85f,177.80f,525.10f,168.45f,531.50f,156.75f,535.60f,144.55f,538,134.65f,539.40f,123.90f},new int[]{142},new int[]{3,1,2,5,3,4,7,5,6,45,7,8,11,9,10,45,12,13,45,14,15,45,16,19,19,17,18,20,21,22,29,27,28,33,34,35,36,37,38,43,44,45,48,46,47,50,51,52,58,56,57,63,64,65,68,66,67,45,69,70,45,0,1,45,1,3,7,45,5,45,9,11,45,13,14,17,19,16,23,20,22,27,29,26,32,33,35,39,36,38,42,43,45,49,46,48,56,58,55,62,63,65,0,45,70,45,68,69,12,45,11,16,45,15,45,23,24,30,26,29,36,40,35,40,36,39,24,31,45,46,49,45,59,55,58,61,62,65,45,66,68,9,45,8,23,45,20,26,30,25,41,35,40,45,49,50,55,59,54,66,61,65,45,19,20,31,25,30,35,41,32,45,50,52,60,54,59,5,45,3,25,31,24,42,32,41,45,52,53,54,60,53,66,45,61,32,42,31,45,53,60,45,31,42,61,45,60}),
            new Plan(new float[]{-210.25f,594.05f,-212.05f,592.65f,-208.10f,585.70f,-194.50f,570.35f,-180.65f,557.60f,-169.35f,549.55f,-156.80f,543.50f,-145.25f,538.85f,-133.15f,535.05f,-129,534.25f,-128.25f,535.75f,-126.60f,535.95f,-125.70f,535.25f,-125.55f,533.60f,-112.60f,532.10f,-102.10f,531.95f,-91,532.35f,-91.05f,533.05f,-90.50f,534.30f,-89.25f,534.95f,-87.95f,534.65f,-87.40f,534.20f,-86.95f,532.90f,-81.40f,533.60f,-71.90f,535.95f,-54.55f,541.60f,-53.50f,539.40f,-49.95f,540.65f,-48.25f,540.25f,-47.65f,539.20f,-47.80f,538,-48.60f,537.10f,-49.80f,536.95f,-14,455,-19.50f,452.75f,-18.50f,450.70f,-13.40f,452.95f,-11.95f,452.75f,-11.10f,451.65f,-11.55f,450.15f,-15.60f,447.95f,-14.50f,445.60f,-29.25f,439.35f,-46.60f,433.95f,-67.25f,431,-67.20f,429.75f,-78.20f,428.60f,-85.05f,428.20f,-85.75f,436.75f,-83.75f,437.10f,-84.05f,439.50f,-92.20f,438.45f,-108.10f,438.25f,-125.30f,439.75f,-135.10f,441.30f,-135.95f,436.70f,-137.10f,435.35f,-138.85f,434.95f,-140.35f,435.95f,-141.10f,437.15f,-140.60f,441.95f,-143.80f,442.40f,-145,436.90f,-153.95f,439.65f,-158.55f,440.70f,-166.55f,443.60f,-169.65f,445.60f,-186.80f,452.25f,-203.70f,459.55f,-218.35f,467.05f,-217.60f,468.95f,-231.95f,477.75f,-237.05f,481.60f,-238.60f,480.55f,-245,485.90f,-246.25f,485.35f,-263.60f,498.60f,-274.55f,510.25f,-281.45f,519.30f,-285.35f,525.20f,-295.50f,542.30f,-290.70f,545,-293.15f,549.80f,-296.90f,547.85f,-298.70f,548,-299.90f,549.25f,-300.50f,550.85f,-299.70f,552.45f,-295.70f,554.75f,-301.15f,565.35f,-304.30f,572.25f,-307.85f,581.50f,-311.60f,591.85f,-317.85f,613.25f,-249.35f,627.50f,-246.90f,617.35f,-230.10f,622.50f,-228.55f,619,-224.60f,620.50f,-217.85f,602.85f,-213.50f,595.25f,-211.70f,595.95f,-210.45f,595.40f},new int[]{206},new int[]{9,10,11,11,12,13,20,17,18,18,19,20,20,21,22,24,25,26,29,27,28,27,29,30,30,31,32,32,33,34,39,36,37,37,38,39,40,41,42,46,49,44,44,45,46,49,47,48,14,54,13,66,8,61,58,55,56,56,57,58,55,60,54,61,62,63,61,64,65,5,68,70,68,69,70,4,71,72,72,73,74,74,75,76,3,78,2,81,79,80,85,83,84,87,85,86,83,88,82,95,90,91,95,91,92,95,93,94,95,96,97,97,98,99,0,101,102,101,0,1,9,11,13,22,17,20,27,32,26,32,27,30,40,36,39,34,42,43,47,49,46,9,61,8,59,55,58,64,61,63,6,68,5,78,3,77,81,78,79,85,87,83,90,95,89,93,95,92,95,97,99,101,1,100,17,22,16,26,32,24,36,40,35,50,44,49,60,55,59,61,65,66,76,3,74,2,78,81,88,83,87,89,95,88,95,99,100,24,50,23,34,24,32,44,50,43,67,7,66,68,6,67,77,3,76,82,88,95,82,100,1,50,24,34,42,35,40,7,67,6,4,74,3,100,82,95,81,1,2,23,50,22,42,34,35,74,4,72,1,81,82,22,50,16,43,50,34,71,4,5,51,16,50,71,5,70,16,51,15,8,66,7,52,15,51,13,61,9,15,52,14,61,13,60,53,14,52,60,13,54,54,14,53}),
            new Plan(new float[]{-982.75f,-777.10f,-982.05f,-779.10f,-984.70f,-779.70f,-987.35f,-779.60f,-987.95f,-780.75f,-990.90f,-779.45f,-993.05f,-777.25f,-1001.15f,-784.45f,-1026.45f,-758.05f,-1010.25f,-742.90f,-1015.55f,-737.80f,-995.50f,-718.20f,-964.50f,-749.70f,-957.80f,-743.70f,-942.20f,-759.65f,-969.40f,-785.75f,-979.25f,-775.15f,-980.65f,-776.35f},new int[]{36},new int[]{0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,12,15,16,16,17,0,0,2,3,3,5,6,6,8,9,9,11,12,15,12,14,6,0,3,16,6,9,9,12,16,6,16,0}),
            new Plan(new float[]{204.40f,22.70f,200.05f,27.50f,235.80f,61.60f,245.80f,51.25f,247.80f,53.35f,253.10f,47.75f,250.95f,45.35f,262.30f,33.75f,228.90f,2.55f,212.90f,-35.10f,204.35f,-25.85f,220,10.50f,206.55f,25.05f},new int[]{26},new int[]{12,1,2,3,4,5,6,7,8,8,9,10,1,12,0,3,5,6,11,8,10,3,12,2,11,3,6,8,11,6,3,11,12})
        };
        static readonly Plan[] LowDeck={
            new Plan(new float[]{539.65f,112.20f,538.60f,101.65f,536.25f,89.80f,532.30f,78.75f,527.95f,68.75f,522.30f,59.55f,516.30f,51.55f,505.55f,40.80f,488.60f,29.35f,472.55f,21.75f,454.25f,16.70f,432.30f,16.60f,427.05f,17.20f,405.30f,23,395.60f,27.30f,386.90f,32.30f,376.20f,39.50f,375.15f,38.60f,361.35f,52.90f,361.50f,53.15f,361.50f,54.60f,360.80f,55.85f,343.50f,73.55f,320.15f,98.70f,255.95f,166.10f,361.60f,265.80f,425.60f,198.20f,466.05f,235.85f,491.30f,209.15f,501.55f,197.85f,518.85f,177.80f,525.10f,168.45f,531.50f,156.75f,535.60f,144.55f,538,134.65f,539.40f,123.90f},new int[]{72},new int[]{3,1,2,5,3,4,7,5,6,26,7,8,11,9,10,26,11,12,26,14,15,20,16,19,16,17,18,26,23,25,23,24,25,26,27,28,26,29,30,33,31,32,26,33,34,26,0,1,26,1,3,7,26,5,26,9,11,14,26,13,16,18,19,23,26,22,29,26,28,33,26,31,3,5,26,9,26,8,21,16,20,22,26,21,31,26,30,0,26,35,16,21,15,15,21,26,35,26,34,13,26,12}),
            new Plan(new float[]{-210.25f,594.05f,-212.05f,592.65f,-208.10f,585.70f,-194.50f,570.35f,-180.65f,557.60f,-169.35f,549.55f,-156.80f,543.50f,-145.25f,538.85f,-133.15f,535.05f,-129,534.25f,-128.25f,535.75f,-126.60f,535.95f,-125.70f,535.25f,-125.55f,533.60f,-112.60f,532.10f,-102.10f,531.95f,-91,532.35f,-91.05f,533.05f,-90.50f,534.30f,-89.25f,534.95f,-87.95f,534.65f,-87.40f,534.20f,-86.95f,532.90f,-81.40f,533.60f,-71.90f,535.95f,-54.55f,541.60f,-53.50f,539.40f,-49.95f,540.65f,-48.25f,540.25f,-47.65f,539.20f,-47.80f,538,-48.60f,537.10f,-49.80f,536.95f,-14,455,-19.50f,452.75f,-18.50f,450.70f,-13.40f,452.95f,-11.95f,452.75f,-11.10f,451.65f,-11.55f,450.15f,-15.60f,447.95f,-14.50f,445.60f,-29.25f,439.35f,-46.60f,433.95f,-67.25f,431,-67.15f,428.55f,-84.95f,426.85f,-85.75f,436.75f,-83.75f,437.10f,-84.05f,439.50f,-92.20f,438.45f,-108.10f,438.25f,-125.30f,439.75f,-135.10f,441.30f,-135.95f,436.70f,-137.10f,435.35f,-138.85f,434.95f,-140.35f,435.95f,-141.10f,437.15f,-140.60f,441.95f,-143.80f,442.40f,-145,436.90f,-153.95f,439.65f,-158.55f,440.70f,-166.55f,443.60f,-169.65f,445.60f,-186.80f,452.25f,-203.70f,459.55f,-218.35f,467.05f,-217.60f,468.95f,-231.95f,477.75f,-237.05f,481.60f,-238.60f,480.55f,-245,485.90f,-246.25f,485.35f,-263.60f,498.60f,-274.55f,510.25f,-281.45f,519.30f,-285.35f,525.20f,-295.50f,542.30f,-290.70f,545,-293.15f,549.80f,-296.90f,547.85f,-298.70f,548,-299.90f,549.25f,-300.50f,550.85f,-299.70f,552.45f,-295.70f,554.75f,-301.15f,565.35f,-304.30f,572.25f,-307.85f,581.50f,-311.60f,591.85f,-317.85f,613.25f,-249.35f,627.50f,-246.90f,617.35f,-230.10f,622.50f,-228.55f,619,-224.60f,620.50f,-217.85f,602.85f,-213.50f,595.25f,-211.70f,595.95f,-210.45f,595.40f},new int[]{204},new int[]{9,10,11,11,12,13,20,17,18,18,19,20,20,21,22,24,25,26,29,27,28,27,29,30,30,31,32,32,33,34,39,36,37,37,38,39,40,41,42,49,44,48,44,45,46,46,47,48,52,14,51,59,13,53,57,54,55,55,56,57,54,59,53,60,61,62,60,63,64,5,67,69,67,68,69,4,70,71,71,72,73,73,74,75,2,77,80,80,78,79,84,82,83,86,84,85,82,87,81,94,89,90,94,90,91,94,92,93,94,95,96,96,97,98,0,100,101,100,0,1,9,11,13,22,17,20,27,32,26,32,27,30,40,36,39,34,42,43,44,46,48,14,53,13,58,54,57,63,60,62,67,6,66,77,3,76,80,77,78,84,86,82,89,94,88,92,94,91,94,96,98,100,1,99,17,22,16,26,32,24,36,40,35,44,49,43,59,54,58,60,64,65,73,4,71,76,3,75,87,82,86,88,94,87,94,98,99,24,49,23,34,24,32,42,35,40,9,60,8,7,65,66,3,73,75,81,87,94,81,99,1,49,24,34,42,34,35,8,65,7,70,4,5,99,81,94,80,1,2,23,49,22,43,49,34,67,5,6,1,80,81,22,49,16,66,6,7,77,2,3,50,16,49,73,3,4,16,50,15,70,5,69,51,15,50,65,8,60,15,51,14,13,60,9,53,14,52,60,13,59})
        };
        static readonly Plan[] Hotel={
            new Plan(new float[]{-247.30f,511.45f,-243.90f,511,-229.25f,525.75f,-204.55f,506.75f,-191.75f,498.15f,-179.60f,491.95f,-189.55f,471.60f,-186.35f,467.45f,-172.60f,462.05f,-142.85f,455.15f,-145.35f,442.65f,-143.80f,442.40f,-145,436.90f,-153.95f,439.65f,-158.55f,440.70f,-166.55f,443.60f,-169.65f,445.60f,-186.80f,452.25f,-203.70f,459.55f,-218.35f,467.05f,-217.60f,468.95f,-231.95f,477.75f,-237.05f,481.60f,-238.60f,480.55f,-245,485.90f,-246.25f,485.35f,-263.60f,498.60f,-274.55f,510.25f,-281.45f,519.30f,-285.35f,525.20f,-295.50f,542.30f,-278.85f,551.70f,-265.95f,533},new int[]{66},new int[]{1,2,3,4,5,6,13,9,10,10,11,12,8,15,16,6,18,20,18,19,20,3,22,1,22,23,24,24,25,26,32,27,28,31,29,30,29,31,32,20,4,6,14,9,13,10,12,13,15,9,14,7,18,6,0,26,27,32,28,29,27,32,0,4,20,3,15,8,9,8,17,7,26,0,24,22,3,21,17,8,16,1,24,0,24,1,22,18,7,17,3,20,21})
        };
        static readonly Plan[] Remote={
            new Plan(new float[]{33.30f,107.50f,77.30f,60.90f,79.80f,63.30f,98.60f,43.40f,95.90f,40.80f,108.80f,27.20f,100.10f,19,103.10f,15.90f,90.80f,4.20f,41.30f,56.50f,38.90f,54.70f,36.50f,56.30f,36.50f,54.30f,27.10f,54.50f,27.10f,56.30f,25.60f,56.40f,23.90f,58,-35.10f,3,-58.70f,-19.90f,-56.90f,-22.20f,-57,-23.60f,-55.50f,-23.80f,-55.50f,-33.30f,-57.10f,-33.20f,-57,-34.90f,-58.70f,-36.30f,-10.80f,-87,-32.50f,-107.50f,-108.80f,-26.70f},new int[]{58},new int[]{1,2,3,4,5,6,6,7,8,9,10,11,11,12,13,14,15,16,18,19,20,23,21,22,23,24,25,25,26,27,1,3,4,4,6,8,11,13,14,21,23,20,25,27,28,9,1,4,4,8,9,16,11,14,25,20,23,18,25,28,1,9,0,0,11,16,20,25,18,11,0,9,17,18,28,17,0,16,0,17,28})
        };
        static readonly Plan[] WestBase={
            new Plan(new float[]{79.81f,63.28f,98.61f,43.38f,95.91f,40.78f,108.81f,27.18f,100.11f,18.98f,103.11f,15.88f,90.81f,4.18f,41.31f,56.48f,38.91f,54.68f,36.51f,56.28f,36.51f,54.28f,27.11f,54.48f,27.11f,56.28f,25.61f,56.38f,23.91f,57.98f,-35.09f,2.98f,-58.69f,-19.92f,-56.89f,-22.22f,-56.99f,-23.62f,-55.49f,-23.82f,-55.49f,-33.32f,-57.09f,-33.22f,-56.99f,-34.92f,-58.69f,-36.32f,-10.79f,-87.02f,-32.49f,-107.52f,-108.79f,-26.72f,33.31f,107.48f,77.31f,60.88f},new int[]{58},new int[]{28,1,2,2,3,4,4,5,6,7,8,9,9,10,11,12,13,14,16,17,18,21,19,20,21,22,23,23,24,25,1,28,0,2,4,6,9,11,12,19,21,18,23,25,26,7,28,2,2,6,7,14,9,12,23,18,21,16,23,26,28,7,27,27,9,14,18,23,16,9,27,7,15,16,26,15,27,14,27,15,26})
        };
    }
}
