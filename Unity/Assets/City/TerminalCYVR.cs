using UnityEngine;

namespace ReCivil
{
    // Vancouver International. Coordinates are in metres east and north of the public
    // anchor. Survey data © OpenStreetMap contributors, ODbL. See docs/vancouver.md.
    public sealed class TerminalCYVR : Form
    {
        public const double Lat=49.195,Lon=-123.18;
        public const double SouthLat=49.1805415,SouthLon=-123.1703216;
        const float SouthX=703.276f,SouthZ=-1607.713f;
        const int Pearl=0xe6e8e6,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x36626a,Ice=0x88a4a7,Pane=0x354353,Night=0x283b47;
        const int Limestone=0xbcb9b2,Concrete=0xaaa79e,Apron=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalCYVR(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var site=new TerminalCYVR(target,origin,radians,detail);
            site.Halls();
            site.International();
            site.Domestic();
            site.Control();
            site.Link();
            site.Parking();
            site.Boarding();
        }
        public static void BuildSouth(Batch target,Vector3 origin,float radians,bool detail)
        {
            new TerminalCYVR(target,origin,radians,detail).South();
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
        static readonly float[] CheckIn={-26,-18,41,6,112,32,148,24,247,7,358,-12};
        void Halls()
        {
            // Narrow branches within the survey outline are bridges with
            // a free underside. The cut line follows the permanent concourse.
            foreach(var p in Ground)Storey(p,-3.72f,5.59f,0xa9a8a3,43,false,true);
            for(int j=0;j<Shell.Length;j++){
                Plan p=Shell[j];
                float h=j==0?14.22f:12.43f;
                Cap(p,5.57f,Shadow,43,true);
                if(high){
                    Storey(p,5.57f,6.76f,0xb9b5ac,43);
                    Storey(p,6.76f,h-1.19f,j==0?0x365c61:0x364f5c,18,true);
                    Storey(p,h-1.19f,h,Pearl,41);
                    StoreyBand(p,h-.62f,h+.18f,Zinc);
                }else Storey(p,5.57f,h,j==0?0x41676c:Pane,18);
                Cap(p,h,0x8b9393,40);
            }
            foreach(var p in Fingers){
                Cap(p,5.59f,Shadow,41,true);
                Storey(p,5.59f,9.98f,0x53717c,18,high);
                Layer(p,9.98f,10.56f,Aluminium,41);
            }
            // Paired survey pieces at the acute ends of gates w1160237599
            // and w1284455820 form very thin returns. Their measured chords
            // carry the two extra fixed links all the way to the pier wall.
            foreach(var line in new[]{new float[]{438.71f,339.85f,449.21f,353.81f,453.19f,352.64f},
                                      new float[]{223.11f,202.16f,232.46f,172.44f}}){
                Course(line,3.78f,5.61f,10.04f,Pane,18,true,true);
                Course(line,4.19f,9.94f,10.61f,Pearl,41);
            }
            // Irregular exterior canopies, including columns that diverge
            // around the curb and the pair of canopies beside the control tower.
            for(int i=2;i<Eaves.Length;i++){
                Plan p=Eaves[i];
                float y=i<3?9.35f:i<11?10.44f:i==11?13.34f:i<14?8.91f:i<=15?14.8f:6.93f;
                Layer(p,y-.52f,y,Pearl,41);
                Cap(p,y-.52f,Seam,41,true);
            }
        }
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
        static readonly float[] West={45,340,-25,397,-100,410};
        static readonly float[] East={136,253,223,240,279,248,419,298};
        void International()
        {
            // The western expansion steps down past an open planted oculus.
            Course(new float[]{-296,449,-166,428},42.71f,14.14f,16.43f,Aqua,18);
            Course(new float[]{-296,449,-166,428},44.25f,16.38f,17.33f,Aluminium,40);
            Course(new float[]{-166,430,-111,420},5.3f,14.19f,16.92f,Zinc,40,true,false,17.8f);
            Course(West,33.65f,14.19f,16.91f,Aqua,18);
            Course(West,35.34f,16.8f,17.47f,Silver,41);
            Course(East,37.79f,14.09f,17.34f,Pane,18);
            Course(East,39.02f,17.27f,17.79f,Zinc,40);
            Course(new float[]{77,318,160,246,191,207,155,79},37.8f,14.09f,17.23f,0x47707a,18);
            Course(new float[]{77,318,160,246,191,207,155,79},39.27f,16.91f,17.91f,Zinc,40);
            // Corner pavilion and the rounded head of the eastern international pier.
            Drum(high?36:16,32.7f,32.7f,14.12f,18.39f,0x3b636f,18,82.92f,301.65f);
            Drum(high?36:16,34.2f,33.78f,18.22f,19.02f,Pearl,41,82.92f,301.65f);
            Drum(high?36:16,26.6f,26.6f,14.07f,17.99f,Aqua,18,427,304);
            Drum(high?36:16,28.21f,28.21f,17.78f,18.48f,Silver,40,427,304);
            Monitors(Pt(-290,448),Pt(-167,427),7,15.62f,7.78f,17.31f);
            Monitors(Pt(291,252),Pt(399,291),7,16.91f,7.51f,17.77f);
            Monitors(Pt(125,279),Pt(5,380),8,15.4f,6.63f,19.16f);
            Course(new float[]{-13,393,117,284},18.11f,16.27f,19.19f,Silver,40);
            Monitors(Pt(180,188),Pt(155,84),6,21.3f,6.22f,17.89f);
            Course(CheckIn,42.83f,14.15f,17.61f,0x375c66,18);
            Course(CheckIn,44.6f,17.55f,18.55f,0x939695,40);
            Monitors(Pt(-21,-15),Pt(109,32),8,18,6.4f,18.53f);
            Monitors(Pt(135,17),Pt(366,-23),13,13.64f,6.4f,18.53f);
            // The two frontages meet at the tower, above the raised kerb.
            foreach(int k in Both){
                Vector3 a=k<0?Pt(115,-1.75f):Pt(276,-28.36f);
                Vector3 b=k<0?Pt(-19.51f,-51.63f):Pt(126,-1.67f);
                Vector3 dir=(b-a).normalized;
                Facade(a,b,9.79f,19.18f,0x44666c,3.11f);
                Girder(a+Y(19.49f),b+Y(19.49f),13.97f,.68f,Pearl,41);
                for(int i=0;i<(high?17:7);i++){
                    Vector3 o=Vector3.Lerp(a,b,(i+.5f)/(high?17:7))-Right(dir)*3.88f;
                    foreach(int sign in Both)Beam(o+Y(10.07f),o+dir*sign*3.55f+Y(19.26f),.235f,Pearl,41,high?7:4);
                }
            }
            Forest();
            Hotel();
        }
        static Vector3 Leaf(float r,float y,float theta)
        {
            return V(-138.52f+r*Mathf.Cos(theta),y,430.32f+r*Mathf.Sin(theta));
        }
        void Forest()
        {
            // Ten 15 m glulam trees supporting a raised roof around Pier D's
            // open-air garden. Five individual branches carry each bearing.
            int n=high?60:20;
            for(int i=0;i<n;i++){
                float t=i*2*Mathf.PI/n,u=(i+1)*2*Mathf.PI/n;
                Vector3 a=Leaf(9.43f,22.39f,t),b=Leaf(9.43f,22.39f,u),c=Leaf(27.8f,21.46f,u),d=Leaf(27.8f,21.46f,t);
                Quad(a,b,c,d,Crown,40);
                Quad(d-Y(.91f),c-Y(.91f),b-Y(.91f),a-Y(.91f),0xb69a78,40);
                Quad(a-Y(8.29f),b-Y(8.29f),b,a,Spruce,18);
                if(!high||i%6!=0&&i%6!=5)
                    Quad(c-Y(7.4f),d-Y(7.4f),d,c,0x52777b,18);
                else{
                    Quad(c-Y(7.4f),d-Y(7.4f),d-Y(6.65f),c-Y(6.65f),Spruce,18);
                    Quad(c-Y(1.17f),d-Y(1.17f),d,c,Seam,41);
                }
                if(!high)continue;
                Beam(a,b,.225f,Aluminium,41,6);
                Beam(d,c,.29f,Silver,41,5);
                if(i%2==1)Beam(a,d,.083f,Zinc,41,4);
                Beam(a-Y(8.25f),a,.113f,Pearl,41,5);
                Beam(d-Y(7.34f),d,.13f,Zinc,41,5);
                Beam(d-Y(6.71f),c-Y(6.71f),.13f,Zinc,41,5);
                if(i%6==0){
                    Vector3 root=Leaf(19.16f,6.19f,t),hub=Leaf(19.16f,15.74f,t);
                    Beam(root,hub,.73f,0x965b3b,40,12);
                    Drum(12,.76f,1.03f,15.6f,16.39f,Seam,41,hub.x,hub.z);
                    for(int j=0;j<5;j++){
                        float w=t+2*Mathf.PI*j/5;
                        Vector3 tip=hub+Pt(Mathf.Cos(w),Mathf.Sin(w))*6.1f+Y(5.47f);
                        Beam(hub,tip,.31f,0xbd875c,40,8);
                        Beam(Vector3.Lerp(hub,tip,.9f),tip,.337f,Aluminium,41,7);
                    }
                }
            }
            // Recessed, densely planted inner court. Keep the narrow sky
            // opening clear. The trunks rise from the upper garden, not the ramp.
            Drum(high?24:10,8.48f,8.45f,5.7f,6.4f,0x435b41,38,-138.52f,430.32f);
            if(!high)return;
            for(int i=0;i<9;i++){
                Vector3 p=Leaf(i==0?0:5.05f,6.37f,i*2.34f);
                float h=7.64f+i%4*2.43f;
                Beam(p,p+Y(h*.86f),.29f,0x664b35,38,6);
                for(int j=0;j<4;j++)Drum(9,2.21f-.39f*j,.079f,6.42f+h*(.26f+j*.16f),6.41f+h*(.73f+j*.121f),
                    (i+j)%3==0?0x44654a:0x345c4d,38,p.x,p.z);
            }
        }
        void Hotel()
        {
            Plan hotel=Aux[1];
            // The Fairmont has glazed end bays between projecting solid cores,
            // a bowed centre bay, two tones of curtain wall and a silver lid.
            Layer(hotel,14.09f,19.24f,0x8f908e,40);
            Storey(hotel,19.22f,42.58f,0x265265,18,true);
            Storey(hotel,42.58f,50.43f,0x477d7c,18,true);
            Layer(hotel,50.43f,51.31f,Pearl,41);
            // Spandrels follow the actual long faces, including the offsets
            // beside the end cores. The hotel floor pitch differs from the terminal.
            for(int level=0;level<=(high?8:3);level++){
                float top=19.37f+(high?3.86f:10.29f)*level;
                StoreyBand(hotel,top-(level%3==0?.83f:.38f),top,level%3==0?Zinc:0x8ba5aa);
            }
            Vector3 a=Pt(278.85f,30.47f),b=Pt(387.91f,11.41f),d=(b-a).normalized,r=Right(d);
            Arch(a+Y(51.49f),b+Y(51.49f),16.31f,1.31f);
            if(high)foreach(int sign in Both){
                Vector3 start=sign<0?Pt(280.58f,45.97f):Pt(275.02f,15.02f);
                Vector3 stop=sign<0?Pt(390.59f,26.77f):Pt(376.98f,-2.59f);
                for(int i=0;i<41;i++){
                    Vector3 f=Vector3.Lerp(start,stop,(i+.5f)/41f);
                    Beam(f+Y(19.22f),f+Y(50.72f),.13f,0x67858a,41,5);
                }
            }
            foreach(int sign in Both){
                Vector3 end=sign<0?a:b;
                Girder(end-d*6+Y(54.11f),end+d*6+Y(54.11f),7.45f,36.35f,0xa79587,43);
                Girder(end+d*sign*5.98f+Y(52.57f),end+d*sign*6.39f+Y(52.57f),4.64f,32.22f,Evergreen,18);
                Vector3 p=(a+b)*.5f+r*14.31f*sign;
                for(int i=0;i<9;i++){
                    float f=i/9f,t=(i+1)/9f;
                    Vector3 u=p+d*(f-.5f)*19+r*sign*(Mathf.Sin(f*Mathf.PI)*3.81f+.6f);
                    Vector3 v=p+d*(t-.5f)*19+r*sign*(Mathf.Sin(t*Mathf.PI)*3.81f+.6f);
                    Girder(u+Y(45.76f),v+Y(45.76f),.84f,26.58f,0x204d65,18);
                    if(high)for(int j=0;j<6;j++)Girder(u+Y(21.41f+j*4.82f),v+Y(21.41f+j*4.82f),1.02f,.28f,Zinc,41);
                }
            }
            Equipment(a+d*11,b-d*11,52.69f,7,4.32f);
        }
        void Domestic()
        {
            // Domestic hall. A long top-lit spine ends in the circular gate
            // fan, with smaller, lower-loading arms beyond its glazed gate rooms.
            Course(new float[]{-80,-38,-97,-100,-119,-227},53.09f,12.26f,17.49f,0x455d65,18);
            Course(new float[]{-80,-38,-97,-100,-119,-227},54.53f,17.42f,18.18f,0x9ca3a1,40);
            Arch(V(-80,18.38f,-42),V(-116.19f,18.38f,-224),13.23f,1.89f,Silver);
            Monitors(Pt(-63,-73),Pt(-91,-224),11,13.97f,8.79f,18.16f);
            Equipment(Pt(-113,-77),Pt(-140,-215),17.98f,11,7.2f);
            Drum(high?36:16,18.84f,19.12f,12.21f,21.34f,0x41676b,18,-76.83f,-22.69f,.97f);
            Drum(high?36:16,21.43f,20.81f,21.27f,22.42f,Zinc,41,-76.83f,-22.69f,.99f);
            // Curved glass at the south end of the main domestic concourse.
            Vector3 origin=Pt(-87,-216);
            int n=high?23:11;
            for(int i=0;i<n;i++){
                float p=-2.6f+1.53f*i/n,q=-2.6f+1.53f*(i+1)/n;
                Vector3 a=origin+Pt(87*Mathf.Cos(p),84*Mathf.Sin(p));
                Vector3 b=origin+Pt(87*Mathf.Cos(q),84*Mathf.Sin(q));
                Facade(b,a,12.18f,17.44f,0x36595f,4.07f);
                Girder(a+Y(17.92f),b+Y(17.92f),1.69f,.74f,Pearl,41);
                Triangle(origin+Y(15.14f),b+Y(17.89f),a+Y(17.89f),0xa4a7a2,40);
                if(high&&i%2==1)Beam(origin+Y(15.19f),b+Y(17.96f),.11f,Silver,41,5);
            }
            // Short west and east wings beside the apron cut-outs.
            Course(new float[]{-218,-274,-146,-251},20.1f,12.33f,15.17f,Aqua,18);
            Course(new float[]{-219,-274,-146,-251},21.78f,15.09f,15.89f,Zinc,40);
            Course(new float[]{-53,-268,21,-326},18.3f,12.21f,15.94f,Aqua,18);
            Arch(V(-51,16.02f,-270),V(21,16.02f,-326),10.93f,1.76f);
            Arch(V(-214,16.04f,-272),V(-163,16.04f,-257),8.81f,1.16f);
            // The north-west pier and the pair of short rotundas at its joint.
            Course(new float[]{-390,84,-259,62},25.69f,12.14f,14.69f,Pane,18);
            Course(new float[]{-390,84,-259,62},27.6f,14.36f,15.06f,Silver,40);
            Monitors(Pt(-385,83),Pt(-264,62),8,12.64f,6.97f,15.04f);
            foreach(Vector3 o in new[]{Pt(-392,84),Pt(-236,67)}){
                Drum(high?20:10,12.49f,12.49f,12.34f,15.87f,0x3a6168,18,o.x,o.z);
                Drum(high?20:10,13.89f,12.94f,15.81f,16.84f,Zinc,41,o.x,o.z);
            }
            Arch(V(-217,13.84f,48),V(-123,13.84f,-37),6.62f,1.03f);
            Course(new float[]{-217,48,-123,-37},11.17f,11.92f,13.43f,Silver,41);
            // Graham Clarke Atrium and the short entry from the station bridge.
            Layer(Aux[7],6.27f,15.83f,Aqua,18);
            Cap(Aux[7],6.27f,Concrete,43,true);
            Arch(V(-49.3f,16.03f,-74.41f),V(-22.36f,16.03f,-68.61f),8.1f,2.1f,0x719493);
            Course(new float[]{-38,-67,-41,-52},14.48f,7.66f,14.69f,0x4a7175,18,true,true);
            Course(new float[]{-38,-67,-41,-52},15.08f,14.66f,15.29f,Pearl,41);
        }
        void Control()
        {
            // Vancouver International tower. The 1994 capacity study specifies
            // 76 m. The much taller control room at Vancouver Harbour is remote.
            const float x=120.99f,z=-7.19f;
            int n=high?32:16;
            Drum(10,6.32f,6.31f,-3.77f,37.11f,0xc6bdaa,43,x,z);
            Drum(16,6.31f,8.65f,37.11f,38.34f,Limestone,43,x,z);
            Drum(16,8.65f,8.63f,38.34f,38.9f,Pearl,41,x,z);
            Drum(16,5.92f,5.92f,38.89f,44.12f,Limestone,43,x,z);
            Drum(16,5.92f,8.6f,44.12f,45.71f,Zinc,41,x,z);
            Drum(n,8.6f,11.64f,45.71f,46.69f,Shadow,41,x,z);
            int bands=high?10:5;
            for(int i=0;i<bands;i++){
                float lo=46.69f+22.12f*i/bands;
                float hi=46.69f+22.12f*(i+1)/bands;
                int tone=i%2==0?0x214c56:i<bands/2?0x245460:0x386c75;
                Drum(n,11.64f,11.64f,lo,hi,tone,18,x,z);
                if(high)Drum(n,11.67f,11.67f,hi-.082f,hi+.045f,0x5e7a7e,41,x,z);
            }
            Drum(n,11.64f,10.62f,68.81f,69.78f,Aluminium,41,x,z);
            Drum(16,7.19f,7.19f,69.77f,70.56f,Seam,41,x,z);
            Drum(16,7.19f,8.88f,70.56f,74.67f,Night,18,x,z);
            Drum(16,9.23f,8.99f,74.67f,75.56f,Pearl,41,x,z);
            Drum(16,8.99f,7.45f,75.56f,76.02f,Aluminium,40,x,z);
            if(!high)return;
            Vector3 p=Pt(x,z);
            for(int i=0;i<32;i++){
                float a=i*Mathf.PI/16;
                Vector3 r=Pt(Mathf.Cos(a),Mathf.Sin(a)),s=Pt(Mathf.Cos(a+Mathf.PI/16),Mathf.Sin(a+Mathf.PI/16));
                Beam(p+r*11.67f+Y(46.71f),p+r*11.67f+Y(68.9f),.087f,0x639093,41,5);
                Beam(p+r*8.32f+Y(38.86f),p+r*8.32f+Y(40.17f),.064f,Pearl,41,4);
                Beam(p+r*8.32f+Y(40.17f),p+s*8.32f+Y(40.17f),.073f,Pearl,41,4);
                if(i%2==0)Beam(p+r*7.18f+Y(70.43f),p+r*8.9f+Y(74.78f),.187f,Silver,41,5);
                if(i%4==0)Beam(p+r*6.25f+Y(75.9f),p+r*6.25f+Y(i%3==1?79.56f:78.07f),.098f,Aluminium,41,5);
                if(i%4==0)Beam(p+r*6.25f+Y(76.02f),p+r*4.34f+Y(77.32f),.081f,Zinc,41,5);
            }
            for(int i=0;i<7;i++)Drum(10,6.342f,6.342f,5.08f+4.42f*i,5.18f+4.42f*i,0xa7a194,43,x,z);
            Drum(8,.19f,.131f,76.01f,82.31f,Pearl,41,x,z);
            Drum(8,.18f,.17f,82.28f,82.76f,Ruby,42,x,z);
        }
        static readonly float[] Walk={-28,-78,-10,-71,8,-66,20,-64.57f,38,-67.22f,74,-73.73f};
        static readonly float[] ParkLink={-51,-161.46f,-26,-166.09f,15,-173.59f,55,-180.85f,121,-191.91f};
        void Passage(float[] path,float y,float w)
        {
            Course(path,w,y-1.14f,y+.16f,Silver,43,false,true);
            Course(path,w-.32f,y+.11f,y+3.51f,0x3e6c73,18);
            Course(path,w+.43f,y+3.48f,y+3.94f,Pearl,41);
            if(!high)return;
            for(int i=2;i<path.Length;i+=2){
                Vector3 a=At(path,i-2),b=At(path,i),p=Side(path,i-2),q=Side(path,i);
                int n=Mathf.CeilToInt((b-a).magnitude/3.75f);
                foreach(int sign in Both)for(int j=0;j<n;j++){
                    Vector3 s=Vector3.Lerp(a+p*sign*(w*.5f-.11f),b+q*sign*(w*.5f-.11f),(j+.5f)/n);
                    Beam(s+Y(y),s+Y(y+3.62f),.116f,Pearl,41,5);
                }
            }
        }
        // At the airport end there is a single elevated track with a side
        // platform. The roof edge flares out and curves up above the road.
        static Vector3 StationRoof(float t,float v)
        {
            Vector3 a=Pt(46.4f,-76.96f),b=Pt(159.7f,-96.73f);
            float wave=Mathf.Sin(Mathf.PI*t);
            return Vector3.Lerp(a,b,t)+Right(b-a)*(4.41f-v*(13.91f+10.62f*wave))
                +Y(20.83f+1.13f*wave+v*2.42f*wave+1.44f*Mathf.Sin(v*Mathf.PI));
        }
        void Link()
        {
            Course(Rail,5.41f,11.89f,13.31f,Concrete,43,true,true);
            Course(Rail,2.89f,10.76f,12.01f,Limestone,43,false,true);
            if(high)Course(Rail,3.66f,13.28f,13.41f,Slate,43);
            foreach(int k in Both){
                Course(Rail,.34f,13.27f,14.08f,Silver,43,true,false,k*2.59f);
                if(high)Course(Rail,.13f,13.37f,13.54f,Aluminium,41,true,false,k*.72f);
            }
            for(int i=0;i<Bents.Length;i+=2){
                Vector3 p=At(Bents,i),r=Right(p-At(Bents,i>0?i-2:2));
                Beam(p-Y(3.07f),p+Y(10.39f),1.01f,Limestone,43,high?10:5);
                Girder(p-r*2.39f+Y(11.01f),p+r*2.39f+Y(11.01f),2.08f,1.06f,Concrete,43);
                if(high)foreach(int k in Both)Beam(p+Y(7.29f),p+r*k*1.93f+Y(10.34f),.59f,Concrete,43,6);
            }
            Plan station=Aux[2];
            Cap(station,12.14f,Seam,43,true);
            Layer(station,12.14f,13.19f,Limestone,43);
            Passage(Walk,11.82f,7.1f);
            Vector3 a=Pt(65,-73.82f),b=Pt(147,-88.11f),r1=Right(b-a),d=(b-a).normalized;
            Girder(a+Y(14.52f),b+Y(14.52f),7.6f,1.44f,Silver,43);
            Girder(a+r1*3.51f+Y(14.56f),b+r1*3.51f+Y(14.56f),.47f,.14f,0xc79f59,42);
            Girder(a-d*24+Y(13.94f),a+d*9+Y(14.47f),6.42f,1.47f,Limestone,43);
            int n=high?30:12,nv=high?8:4;
            for(int i=0;i<n;i++){
                float t=(float)i/n,u=(float)(i+1)/n;
                for(int j=0;j<nv;j++){
                    float v=(float)j/nv,w=(float)(j+1)/nv;
                    Vector3 p=StationRoof(t,v),q=StationRoof(u,v),g=StationRoof(t,w),h=StationRoof(u,w);
                    Quad(p,g,h,q,0x97b6bb,18);
                    Quad(q-Y(.25f),h-Y(.25f),g-Y(.25f),p-Y(.25f),Ice,18);
                    if(high){
                        Beam(p,g,.064f,Pearl,41,4);
                        Beam(p,q,.07f,Aluminium,41,5);
                        if(i%3==1)Beam(p-Y(.32f),g-Y(.32f),.18f,Pearl,41,6);
                    }
                }
                Vector3 x=StationRoof(t,1),y=StationRoof(u,1);
                Girder(x+Y(.22f),y+Y(.22f),.67f,.84f,Silver,41);
                Girder(StationRoof(t,0),StationRoof(u,0),.74f,.54f,Zinc,41);
                Vector3 m=Vector3.Lerp(a,b,t)-r1*3.83f,p1=Vector3.Lerp(a,b,u)-r1*3.83f;
                Quad(m+Y(14.4f),p1+Y(14.4f),p1+Y(19.62f),m+Y(19.62f),0x547b84,18);
                if(!high&&i%2!=0)continue;
                if(high&&i%3!=1)continue;
                Vector3 foot=Vector3.Lerp(a,b,t)-r1*1.29f;
                Beam(foot+Y(13.19f),foot+Y(19.43f),.238f,Pearl,41,high?8:5);
                Beam(foot+Y(18.41f),StationRoof(t,.92f)-Y(.17f),.197f,Pearl,41,high?7:4);
                Beam(foot+Y(18.79f),StationRoof(t,.14f)-Y(.08f),.197f,Pearl,41,high?7:4);
            }
            // The terminal end of the rail is capped below a shelter, leaving
            // the glazed transfer bridge free to cross the road just north of it.
            Girder(V(35.48f,15.29f,-75.13f),V(36.41f,15.29f,-75.29f),4.74f,2.04f,Seam,41);
        }
        void Parking()
        {
            foreach(var p in Walls)Storey(p,-3.89f,5.88f,0x465055,43);
            for(int i=4;i<=6;i++){
                Plan p=Aux[i];
                bool east=i==6;
                float height=east?17.41f:9.87f;
                Cap(p,5.78f,0x494f50,43,true);
                Storey(p,5.78f,height,0x43494a,43);
                Cap(p,height,east?0xa4a297:0x818483,43);
                for(int j=0;j<p.End[0];j+=2){
                    Vector3 a=At(p.Rim,j),b=At(p.Rim,j+2==p.End[0]?0:j+2);
                    Vector3 d=-Right(b-a);
                    int levels=east?5:2;
                    for(int f=0;f<levels;f+=high?1:levels-1){
                        float y=Mathf.Lerp(6.08f,height,(float)f/(levels-1));
                        Vector3 s=Y(y+.33f)+d*.53f;
                        Quad(a+s-Y(.97f),b+s-Y(.97f),b+s,a+s,east?Silver:Concrete,43);
                        Quad(a+s,b+s,b+Y(y+.33f),a+Y(y+.33f),Limestone,43);
                    }
                    if(!high)continue;
                    int n=Mathf.FloorToInt((a-b).magnitude/7.25f);
                    for(int f=0;f<n;f++){
                        Vector3 post=Vector3.Lerp(a,b,(f+.5f)/n)+d*.27f;
                        Beam(post+Y(5.86f),post+Y(height+(east?1.81f:.36f)),.46f,Silver,43,5);
                    }
                }
            }
            Passage(ParkLink,8.21f,6.41f);
            Passage(new float[]{1.29f,-166.02f,7.48f,-129.73f},7.16f,6.89f);
            // Stair and elevator core on the station side of the original parkade.
            Box(7.13f,10.41f,8.54f,14.42f,Pane,18,103,-105,-.169f);
            Box(7.86f,11.14f,14.37f,15.07f,Pearl,41,103,-105,-.169f);
            if(!high)return;
            // Mark the operational roof only. The second structure is an
            // unoccupied concrete frame in the photographic reference.
            Vector3 origin=Pt(89.87f,-190.93f),axis=Pt(.169f,.986f).normalized,r=Right(axis);
            for(int i=-2;i<=2;i++){
                Vector3 v=origin+r*i*15.22f;
                for(int j=-26;j<=26;j++){
                    Vector3 q=v+axis*(j*2.79f);
                    if(!Aux[4].Has(q.x,q.z))continue;
                    Vector3 a=q-r*4.69f+Y(9.93f),b=q+r*4.69f+Y(9.93f);
                    Quad(a+axis*.064f,b+axis*.064f,b-axis*.064f,a-axis*.064f,0xdcd7be,42);
                    if(j%16==6){
                        Beam(q+Y(9.84f),q+Y(14.94f),.09f,Seam,41,5);
                        Girder(q-r*1.21f+Y(15.12f),q+r*1.21f+Y(15.12f),.48f,.37f,Zinc,41);
                    }
                }
            }
            for(int i=-2;i<=2;i++)for(int j=-3;j<=3;j++){
                Vector3 p=Pt(229,-201)+axis*(j*16.49f)+r*i*17.83f;
                Beam(p+Y(17.33f),p+Y(18.82f),.39f,Silver,43,4);
            }
        }
        void South()
        {
            // Airport South uses a separate datum. Its 40 by 88 m footprint
            // follows the slightly skew apron face. The two public entrances
            // are on the east, under an overhanging timber soffit.
            const float angle=-.0034f;
            Box(39.81f,88.28f,-3.31f,4.22f,0x95867a,35,0,0,angle);
            Box(39.65f,88.01f,4.19f,8.91f,0xb7a695,35,0,0,angle);
            Box(40.18f,88.68f,8.89f,9.47f,Zinc,41,0,0,angle);
            Box(9.64f,21.41f,9.32f,11.64f,0xb7b4a7,40,-4.14f,14.63f,angle);
            Box(10.07f,21.81f,11.58f,12.04f,Silver,41,-4.14f,14.63f,angle);
            foreach(int k in Both){
                float x=k*19.91f;
                for(int j=0;j<=11;j++){
                    float z=-39.78f+j*7.24f;
                    float offset=x+z*.0034f;
                    Box(.43f,4.69f,5.14f,7.97f,0xd0c9bb,41,offset,z,angle);
                    Box(.49f,4.28f,5.37f,7.78f,0x46616c,18,offset,z,angle);
                    if(high){
                        for(int i=-1;i<=1;i++)Box(.56f,.086f,5.31f,7.86f,Silver,41,offset,z+i*1.09f,angle);
                        Box(.58f,4.33f,6.95f,7.09f,Pearl,41,offset,z,angle);
                    }
                }
                for(int j=0;j<4;j++){
                    float z=-31.4f+20.79f*j+(k>0?3.72f:0);
                    Box(.58f,8.74f,.03f,3.76f,Shadow,18,x,z,angle);
                    Box(1.24f,9.23f,3.65f,4.23f,k>0?0x486579:0x38558c,42,x,z,angle);
                    if(!high)continue;
                    for(int i=-2;i<=2;i++)Box(.74f,.155f,.09f,3.69f,Pearl,41,x,z+i*1.69f,angle);
                    Box(.62f,2.94f,.02f,3.25f,0x326964,42,x,z-5.78f,angle);
                }
                for(int i=0;i<4;i++){
                    float z=44.09f*k;
                    Box(5.51f,.49f,5.11f,7.82f,Pane,18,-14.4f+9.52f*i,z);
                }
            }
            Box(5.93f,70.41f,4.19f,4.68f,0x99744e,40,22.23f,1.22f,angle);
            Box(6.17f,70.73f,4.66f,5.08f,0x5c6969,41,22.23f,1.22f,angle);
            for(int j=0;j<11;j++){
                Vector3 p=Pt(24.14f,-32.34f+j*6.78f);
                Beam(p-Y(2.79f),p+Y(4.31f),.21f,0x93806e,41,high?8:4);
                if(high){
                    Beam(p+Y(3.38f),p+Pt(-1.07f,1.61f)+Y(4.46f),.136f,0x956a43,40,5);
                    Beam(p+Y(3.38f),p+Pt(-1.07f,-1.61f)+Y(4.46f),.136f,0x956a43,40,5);
                }
            }
            // The small terminal has a stepped parapet and a narrow stair
            // window on the apron side, framed by red spandrels.
            Box(39.93f,34.64f,9.44f,10.21f,Limestone,35,0,26.63f,angle);
            Box(40.1f,35.04f,10.11f,10.42f,Slate,41,0,26.63f,angle);
            Box(.78f,4.57f,.56f,9.36f,Pane,18,-19.89f,16.72f,angle);
            for(int j=0;j<2;j++)Box(.84f,4.6f,2.31f+j*3.57f,3.79f+j*3.57f,0x944035,42,-19.92f,16.72f,angle);
            if(high){
                for(int i=0;i<6;i++)Box(.97f,.11f,.49f,9.49f,Silver,41,-19.93f,14.49f+i*.88f,angle);
                for(int i=0;i<24;i++){
                    float z=-32.64f+i*2.91f;
                    Box(5.61f,.21f,3.92f,4.41f,0xad8157,40,22.12f,z);
                    Box(.31f,.46f,4.91f,5.27f,Silver,41,24.99f,z);
                }
                for(int i=0;i<6;i++){
                    float z=-38.25f+i*14.81f;
                    Box(.64f,3.09f,1.07f,3.01f,Pane,18,-20.02f,z);
                    Box(.69f,3.42f,3,3.21f,Silver,41,-20.02f,z);
                }
            }
            Equipment(Pt(8,-33),Pt(8,6),9.43f,3,4.1f);
            Equipment(Pt(8,12),Pt(8,35),10.41f,2,4.1f);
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
            if(east>660&&east<748&&north> -1667&&north< -1547)
                return Mathf.Abs(east-SouthX)<20.84f&&Mathf.Abs(north-SouthZ)<44.63f
                    ||east>723.1f&&east<729.04f&&Mathf.Abs(north-SouthZ-1.22f)<35.7f;
            if(east< -493||east>685||north< -552||north>537)return false;
            foreach(var p in Plans)if(p.Has(east,north))return true;
            foreach(var p in Aux)if(p.Has(east,north))return true;
            foreach(var p in Eaves)if(p.Has(east,north))return true;
            if(NearPath(Rail,east,north,3.11f))return true;
            if(NearPath(Walk,east,north,5.13f))return true;
            if(NearPath(ParkLink,east,north,4.59f))return true;
            if((east+138.5f)*(east+138.5f)+(north-430.33f)*(north-430.33f)<73)return true;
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
            new float[]{-67.02f,27.90f,-67.72f,29.60f},
            new float[]{16.73f,57.27f,16.23f,58.67f},
            new float[]{-53.24f,349.69f,-52.58f,349.14f,-51.28f,348.14f},
            new float[]{-127.38f,377.89f,-126.49f,377.73f,-124.78f,377.12f},
            new float[]{-232.01f,394.24f,-231.52f,393.56f,-230.42f,392.26f},
            new float[]{-303.58f,409.47f,-302.69f,409.31f,-300.97f,408.76f},
            new float[]{-243.57f,482.37f,-244.52f,482.53f,-245.92f,482.73f},
            new float[]{-166.57f,468.75f,-167.41f,468.91f,-169.20f,469.18f},
            new float[]{435.26f,79.14f,436.16f,79.12f,439.16f,79.12f},
            new float[]{465.86f,78.48f,466.72f,78.46f,469.02f,78.46f},
            new float[]{-75.59f,458.03f,-76.40f,458.18f,-78.20f,458.38f},
            new float[]{-77.47f,447.51f,-78.30f,447.66f,-80.05f,448.12f},
            new float[]{8.32f,433.09f,7.65f,433.64f,6.18f,434.69f},
            new float[]{1.28f,424.53f,0.62f,425.08f,-0.79f,426.21f},
            new float[]{452.56f,352.79f,453.12f,353.46f,454.12f,354.76f},
            new float[]{482.57f,320.45f,483.38f,320.78f,484.68f,321.28f},
            new float[]{477.67f,276.08f,477.52f,275.26f,477.42f,274.06f},
            new float[]{300.09f,202.66f,300.93f,202.96f,302.53f,203.46f},
            new float[]{84.44f,102.63f,80.54f,102.63f},
            new float[]{85.48f,108.73f,83.86f,108.73f},
            new float[]{-307.49f,397.49f,-307.65f,396.67f,-306.85f,393.77f},
            new float[]{58.37f,250.76f,57.98f,249.96f,57.18f,248.36f},
            new float[]{0.39f,302.63f,-0.18f,301.96f,-0.98f,301.06f},
            new float[]{-55.28f,349.18f,-55.84f,348.52f,-56.54f,347.82f},
            new float[]{-128.88f,376.77f,-129.02f,375.96f,-129.22f,374.46f},
            new float[]{-241.22f,387.62f,-240.72f,386.94f,-239.72f,385.74f},
            new float[]{-241.88f,492.20f,-242.76f,492.35f,-244.57f,492.24f},
            new float[]{-163.01f,479.27f,-162.85f,480.12f,-162.95f,481.52f},
            new float[]{60.69f,411.19f,61.27f,411.88f,62.27f,412.98f},
            new float[]{105.35f,366.82f,105.64f,367.63f,106.14f,369.13f},
            new float[]{177.91f,319.97f,177.47f,320.72f,176.47f,322.52f},
            new float[]{264.06f,304.05f,263.76f,304.87f,263.26f,306.07f},
            new float[]{347.69f,333,347.39f,333.80f,346.89f,335},
            new float[]{418.48f,359.65f,418.21f,360.47f,417.81f,361.77f},
            new float[]{472.45f,339.03f,472.98f,339.69f,474.13f,341.08f},
            new float[]{467.55f,291.87f,468.46f,291.72f,471.46f,291.12f},
            new float[]{470.91f,260.19f,471.72f,260.51f,473.02f,261.01f},
            new float[]{418.51f,253.87f,418.82f,253.02f,419.92f,250.12f},
            new float[]{384.91f,233.45f,385.23f,232.65f,385.63f,231.35f},
            new float[]{343.48f,218.46f,343.81f,217.62f,344.31f,216.32f},
            new float[]{261.09f,183.46f,261.37f,182.65f,261.87f,181.25f},
            new float[]{232.67f,172.99f,232.98f,172.17f,233.38f,171.17f},
            new float[]{15.53f,56.81f,14.77f,56.53f,13.17f,56.03f},
            new float[]{414.88f,76.57f,414.04f,76.54f,412.64f,76.64f},
            new float[]{-68.17f,27.47f,-69.02f,27.16f,-70.83f,27.10f},
            new float[]{-1.47f,-346.18f,-0.78f,-346.73f,-0.08f,-347.53f},
            new float[]{-268.85f,-317.16f,-268.52f,-317.95f,-267.40f,-319.37f},
            new float[]{-302.05f,-309.40f,-303.31f,-310.19f,-304.01f,-315.09f},
            new float[]{-311.44f,-294.44f,-312.17f,-294.89f,-313.76f,-295.74f},
            new float[]{-317.69f,-284.49f,-318.40f,-284.94f,-320.21f,-284.81f},
            new float[]{-249.04f,-266.05f,-249.34f,-265.30f,-249.90f,-263.58f},
            new float[]{-418.10f,-1.73f,-418.93f,-1.57f,-420.33f,-1.57f},
            new float[]{-419.64f,10.91f,-420.41f,11.04f,-422.11f,11.34f},
            new float[]{-417.16f,67.15f,-417.31f,66.32f,-417.71f,64.82f},
            new float[]{-410.95f,108.48f,-411.72f,108.60f,-413.42f,108.90f},
            new float[]{-388.85f,113.84f,-389.84f,114.01f,-391.24f,114.41f},
            new float[]{-383.45f,114.18f,-383.30f,115.01f,-383,116.51f},
            new float[]{-373.68f,112.39f,-373.52f,113.23f,-373.42f,115.03f},
            new float[]{-217.02f,16.79f,-217.61f,16.11f,-218.41f,15.31f},
            new float[]{-191.34f,47.34f,-190.53f,48.23f,-189.26f,49.52f},
            new float[]{-200.01f,-242.18f,-200.34f,-241.35f,-200.84f,-240.15f},
            new float[]{-225.85f,-318.66f,-225.10f,-319.03f,-223.34f,-319.47f},
            new float[]{-161.92f,-305.50f,-162.38f,-306.25f,-163.08f,-307.55f},
            new float[]{-53.48f,-321.54f,-53.36f,-322.37f,-53.04f,-324.15f},
            new float[]{-131.36f,-325.07f,-130.50f,-325.32f,-129.30f,-325.72f},
            new float[]{-77.96f,-324.59f,-77.81f,-325.45f,-77.51f,-327.35f},
            new float[]{-251.22f,106.09f,-251.75f,106.74f,-252.75f,107.64f},
            new float[]{-163.37f,-59.97f,-163.93f,-60.65f,-164.83f,-61.75f},
            new float[]{-200.78f,-30.64f,-201.32f,-31.25f,-202.22f,-32.35f},
            new float[]{-333.19f,115.23f,-333.06f,116.04f,-332.86f,117.34f},
            new float[]{-218.01f,86.03f,-217.85f,86.81f,-217.63f,88.61f}
        };
        static readonly float[][] Arms={
            new float[]{-67.72f,29.60f,-68.62f,31.40f,-91.32f,40.80f},
            new float[]{16.23f,58.67f,15.03f,60.77f,-9.67f,71.77f},
            new float[]{-51.28f,348.14f,-45.18f,334.34f},
            new float[]{-124.78f,377.12f,-105.99f,370.43f},
            new float[]{-230.42f,392.26f,-215.62f,391.06f},
            new float[]{-300.97f,408.76f,-285.09f,403.71f},
            new float[]{-245.92f,482.73f,-263.42f,481.43f},
            new float[]{-169.20f,469.18f,-186.41f,471.81f},
            new float[]{439.16f,79.12f,439.36f,83.52f,428.46f,97.62f},
            new float[]{469.02f,78.46f,472.92f,93.76f,472.42f,96.96f},
            new float[]{-78.20f,458.38f,-98.40f,460.58f},
            new float[]{-80.05f,448.12f,-98.70f,452.96f},
            new float[]{6.18f,434.69f,-9.65f,446.04f},
            new float[]{-0.79f,426.21f,-13.58f,436.48f},
            new float[]{454.12f,354.76f,450.42f,378.66f,448.12f,378.86f},
            new float[]{484.68f,321.28f,506.68f,341.48f},
            new float[]{477.42f,274.06f,499.32f,259.46f},
            new float[]{302.53f,203.46f,329.93f,194.76f},
            new float[]{80.54f,102.63f,73.34f,92.53f},
            new float[]{83.86f,108.73f,80.28f,108.73f,57.38f,108.93f},
            new float[]{-306.85f,393.77f,-287.95f,392.47f},
            new float[]{57.18f,248.36f,68.38f,233.36f},
            new float[]{-0.98f,301.06f,5.42f,283.26f},
            new float[]{-56.54f,347.82f,-51.94f,325.62f},
            new float[]{-129.22f,374.46f,-118.02f,352.86f},
            new float[]{-239.72f,385.74f,-217.52f,379.94f},
            new float[]{-244.57f,492.24f,-261.16f,491.25f},
            new float[]{-162.95f,481.52f,-163.35f,483.32f,-183.05f,480.42f,-184.75f,480.92f},
            new float[]{62.27f,412.98f,59.07f,432.78f},
            new float[]{106.14f,369.13f,100.44f,388.23f},
            new float[]{176.47f,322.52f,158.17f,339.72f},
            new float[]{263.26f,306.07f,247.66f,316.17f},
            new float[]{346.89f,335,332.49f,342.50f},
            new float[]{417.81f,361.77f,401.11f,369.97f},
            new float[]{474.13f,341.08f,488.78f,358.79f},
            new float[]{471.46f,291.12f,495.86f,289.02f},
            new float[]{473.02f,261.01f,482.52f,235.91f},
            new float[]{419.92f,250.12f,444.22f,241.02f},
            new float[]{385.63f,231.35f,403.63f,229.95f},
            new float[]{344.31f,216.32f,361.21f,215.82f},
            new float[]{261.87f,181.25f,291.57f,173.05f},
            new float[]{233.38f,171.17f,246.78f,158.47f},
            new float[]{13.17f,56.03f,-0.43f,58.23f},
            new float[]{412.64f,76.64f,399.54f,85.74f},
            new float[]{-70.83f,27.10f,-84.82f,26.56f},
            new float[]{-0.08f,-347.53f,16.52f,-373.83f},
            new float[]{-267.40f,-319.37f,-256.72f,-332.75f},
            new float[]{-304.01f,-315.09f,-302.01f,-331.59f},
            new float[]{-313.76f,-295.74f,-330.07f,-304.49f},
            new float[]{-320.21f,-284.81f,-345.80f,-282.94f},
            new float[]{-249.90f,-263.58f,-255.84f,-245.40f},
            new float[]{-420.33f,-1.57f,-445.93f,-21.17f},
            new float[]{-422.11f,11.34f,-451.31f,3.04f},
            new float[]{-417.71f,64.82f,-438.51f,45.62f},
            new float[]{-413.42f,108.90f,-430.72f,88},
            new float[]{-391.24f,114.41f,-413.14f,122.51f},
            new float[]{-383,116.51f,-406.70f,144.21f},
            new float[]{-373.42f,115.03f,-378.42f,135.83f},
            new float[]{-218.41f,15.31f,-229.31f,-0.39f},
            new float[]{-189.26f,49.52f,-176.33f,62.73f},
            new float[]{-200.84f,-240.15f,-217.44f,-228.65f},
            new float[]{-223.34f,-319.47f,-208.80f,-323.13f},
            new float[]{-163.08f,-307.55f,-154.68f,-333.05f},
            new float[]{-53.04f,-324.15f,-49.36f,-344.27f},
            new float[]{-129.30f,-325.72f,-114.70f,-346.42f},
            new float[]{-77.51f,-327.35f,-76.51f,-349.65f},
            new float[]{-252.75f,107.64f,-278.25f,118.44f},
            new float[]{-164.83f,-61.75f,-178.43f,-94.05f},
            new float[]{-202.22f,-32.35f,-195.82f,-53.55f},
            new float[]{-332.86f,117.34f,-333.96f,133.04f},
            new float[]{-217.63f,88.61f,-214.65f,112.71f}
        };
        static readonly Plan[] Plans={
            new Plan(new float[]{-305.13f,422.47f,-309.03f,423.17f,-299.63f,478.47f,-246.73f,469.17f,-242.43f,494.07f,-237.93f,493.27f,-242.43f,468.37f,-169.93f,455.57f,-165.23f,480.57f,-160.53f,479.67f,-165.33f,454.77f,-162.23f,454.27f,-158.63f,456.97f,-151.03f,460.17f,-146.93f,460.57f,-142.33f,460.37f,-137.63f,459.37f,-128.63f,454.97f,-125.13f,452.37f,-119.83f,446.77f,-79.73f,439.77f,-76.03f,460.47f,-71.73f,459.77f,-75.43f,439.07f,-62.73f,436.77f,-62.53f,437.97f,-42.13f,434.47f,-30.53f,431.37f,-19.73f,426.47f,-15.33f,423.77f,-6.23f,416.77f,9.07f,435.37f,12.47f,432.57f,-2.93f,414.17f,34.67f,382.97f,59.67f,413.17f,62.87f,410.47f,37.87f,380.27f,77.27f,347.17f,87.27f,347.27f,95.77f,345.67f,103.57f,368.37f,107.77f,366.87f,99.97f,344.37f,105.47f,341.97f,110.37f,338.77f,118.17f,331.27f,121.67f,326.17f,124.67f,320.57f,126.37f,315.67f,128.17f,307.07f,128.17f,300.77f,137.67f,292.97f,176.67f,286.67f,181.17f,311.87f,176.37f,320.07f,178.77f,321.47f,184.17f,312.07f,179.47f,286.07f,263.17f,272.07f,272.77f,275.57f,262.37f,304.37f,265.17f,305.37f,275.47f,276.57f,355.97f,305.87f,345.97f,333.27f,348.87f,334.37f,358.87f,306.97f,400.97f,322.27f,394.97f,338.67f,421.17f,348.27f,416.67f,359.97f,419.77f,360.97f,424.27f,349.37f,433.87f,352.87f,439.37f,348.37f,447.57f,358.07f,454.17f,352.57f,452.37f,350.37f,448.07f,353.87f,441.77f,346.37f,462.27f,329.37f,471.77f,340.67f,474.27f,338.67f,464.67f,327.37f,465.27f,326.87f,468.97f,316.97f,482.77f,322.27f,483.97f,319.27f,469.97f,314.07f,471.47f,309.97f,466.47f,280.37f,479.47f,278.07f,478.97f,274.97f,470.67f,276.47f,469.67f,271.07f,464.97f,271.87f,468.67f,260.97f,471.17f,261.87f,472.27f,259.07f,466.87f,257.17f,462.47f,269.07f,416.37f,252.17f,410.27f,268.27f,378.07f,256.47f,386.77f,233.27f,383.77f,232.07f,375.07f,255.47f,336.47f,241.37f,345.07f,218.17f,342.27f,217.07f,333.87f,240.37f,284.27f,222.17f,291.77f,201.17f,300.37f,204.37f,301.37f,201.67f,290.17f,197.57f,281.67f,221.27f,252.77f,210.47f,262.87f,183.17f,259.97f,182.17f,249.87f,209.37f,224.67f,200.07f,234.27f,172.67f,231.57f,171.67f,221.97f,199.07f,216.17f,196.97f,209.57f,158.67f,231.77f,126.87f,233.67f,128.27f,251.87f,101.97f,254.37f,103.67f,267.47f,85.87f,268.37f,86.47f,270.87f,83.57f,359.17f,69.67f,359.37f,70.87f,369.77f,69.27f,369.57f,68.07f,397.07f,63.67f,415.17f,69.67f,415.37f,75.27f,414.07f,75.27f,413.97f,77.87f,429.37f,77.57f,429.37f,81.07f,436.17f,81.07f,436.07f,77.37f,445.47f,77.17f,445.47f,79.07f,454.37f,78.97f,454.27f,77.07f,459.47f,76.97f,459.57f,80.57f,466.77f,80.47f,466.67f,76.87f,472.37f,76.77f,472.37f,70.87f,479.97f,70.87f,479.97f,68.27f,475.67f,68.17f,475.67f,63.27f,472.07f,63.17f,472.07f,58.27f,435.97f,58.67f,435.87f,56.77f,426.97f,56.97f,426.97f,58.87f,417.17f,58.97f,418.37f,55.97f,400.67f,50.47f,399.07f,54.57f,368.17f,59.57f,367.97f,58.17f,357.67f,59.77f,357.77f,61.27f,325.27f,66.57f,322.27f,50.17f,326.77f,49.27f,326.17f,46.17f,321.67f,47.07f,320.07f,38.97f,390.57f,26.77f,388.97f,18.17f,392.67f,14.57f,387.97f,12.37f,385.97f,2.07f,377.77f,3.17f,368.67f,-50.73f,304.27f,-39.63f,304.37f,-39.03f,298.97f,-31.43f,290.87f,-37.13f,285.27f,-28.93f,120.47f,0.17f,-19.93f,-51.53f,-46.23f,20.17f,-42.93f,21.37f,-47.43f,33.27f,-64.73f,26.97f,-64.53f,26.47f,-68.23f,25.07f,-69.73f,29.27f,-48.53f,36.47f,-49.73f,39.57f,-46.53f,40.67f,-39.63f,22.67f,31.97f,49.27f,28.17f,59.67f,19.07f,56.37f,19.27f,55.77f,15.47f,54.47f,13.97f,58.57f,27.07f,62.87f,25.87f,65.97f,29.17f,67.07f,35.47f,50.47f,76.17f,65.67f,84.67f,114.87f,88.47f,114.27f,80.37f,67.27f,84.97f,68.97f,92.47f,77.57f,104.77f,146.27f,114.07f,144.57f,148.77f,169.17f,155.17f,207.67f,128.07f,230.37f,126.87f,228.97f,126.37f,229.27f,115.67f,216.17f,111.27f,219.67f,112.97f,221.77f,115.17f,220.07f,124.17f,231.17f,90.97f,258.77f,87.97f,258.37f,77.57f,258.57f,72.67f,259.47f,65.67f,261.97f,59.87f,249.07f,55.97f,250.97f,62.27f,263.57f,57.07f,266.67f,49.87f,273.17f,44.07f,281.67f,40.37f,291.07f,38.97f,297.57f,38.67f,303.37f,39.17f,308.07f,20.67f,323.47f,1.47f,300.57f,-1.93f,303.47f,17.27f,326.37f,-35.03f,370.17f,-54.23f,347.17f,-57.43f,349.87f,-38.23f,372.77f,-42.93f,376.77f,-124.13f,390.97f,-126.93f,375.57f,-131.03f,376.27f,-128.33f,391.67f,-224.33f,408.37f,-226.33f,397.27f,-242.33f,385.77f,-245.03f,389.27f,-231.13f,399.17f,-230.53f,398.97f,-228.83f,409.17f,-301.33f,421.87f,-303.23f,411.77f,-302.33f,411.57f,-305.13f,396.17f,-309.83f,397.07f,-145.93f,430.27f,-144.83f,427.77f,-140.73f,423.77f,-137.93f,422.67f,-135.13f,422.47f,-133.13f,423.07f,-131.63f,424.27f,-130.73f,426.47f,-130.63f,428.87f,-132.63f,433.77f,-134.93f,436.17f,-137.93f,438.07f,-141.13f,438.57f,-144.93f,437.27f,-146.03f,435.67f,-146.53f,433.07f,234.57f,80.97f,234.77f,82.27f,257.07f,78.37f,253.97f,82.97f,250.57f,80.57f,246.97f,85.87f,249.87f,87.97f,249.47f,88.57f,248.87f,88.07f,245.57f,92.47f,248.67f,94.47f,232.67f,117.47f,226.27f,82.47f},new int[]{550,582,608},new int[]{0,1,2,3,4,5,10,8,9,288,12,13,288,13,14,11,289,290,287,16,286,286,18,285,23,21,22,24,25,26,258,28,29,258,29,30,33,31,32,34,35,36,239,40,51,43,41,42,43,44,45,43,46,47,47,48,49,49,50,51,54,55,56,63,61,62,67,65,66,68,69,70,70,71,72,73,74,75,79,77,78,84,82,83,84,85,86,86,87,88,89,90,91,94,92,93,94,95,96,97,98,99,101,102,103,104,105,106,111,109,110,113,114,115,118,119,120,125,123,124,291,292,293,297,295,296,298,299,300,302,303,127,302,129,130,301,131,132,132,133,134,138,136,137,141,142,143,144,145,146,151,149,150,155,153,154,155,156,157,160,158,159,160,161,162,151,163,164,167,165,166,168,169,170,172,173,174,180,178,179,187,182,183,183,184,185,185,186,187,190,188,189,191,192,193,197,195,196,199,200,201,199,202,203,203,204,205,209,210,211,209,212,213,213,214,215,220,218,219,222,223,224,227,228,229,233,231,232,239,236,237,237,238,239,239,240,241,242,243,244,239,245,246,249,247,248,250,251,252,257,255,256,262,260,261,267,265,266,265,267,268,271,272,273,271,274,0,270,2,3,3,5,6,8,10,7,288,11,12,11,288,289,18,286,17,21,23,20,28,258,27,31,33,30,34,36,37,41,43,40,46,43,45,47,49,51,54,56,57,61,63,60,65,67,64,70,72,73,77,79,76,82,84,81,86,88,89,92,94,91,97,99,100,104,106,107,109,111,108,113,115,116,118,120,121,123,125,122,295,297,294,298,300,301,128,302,127,136,138,135,141,143,144,144,146,147,149,151,148,153,155,152,158,160,157,163,151,162,165,167,164,168,170,171,172,174,175,178,180,177,187,183,185,188,190,187,206,195,197,202,199,201,198,205,206,212,209,211,208,215,216,218,220,217,303,225,127,231,233,230,236,239,235,239,241,242,245,242,244,247,249,246,250,252,253,255,257,254,260,262,259,265,268,264,274,271,273,269,3,6,10,11,290,287,288,14,285,19,284,26,258,24,27,258,26,254,33,34,47,40,43,40,47,51,58,54,57,104,67,103,91,103,68,80,73,75,75,76,79,86,81,84,68,89,91,91,94,96,101,97,100,64,111,63,118,59,117,117,113,116,59,122,58,58,226,53,301,297,298,129,302,128,172,138,139,140,141,144,162,152,157,152,155,157,162,157,160,139,171,172,134,181,293,182,187,181,198,199,203,208,209,213,222,194,221,229,230,233,245,239,242,239,246,249,37,250,253,30,257,258,276,262,263,263,264,268,270,271,0,263,6,7,7,10,290,15,287,14,24,258,23,257,30,33,239,51,235,54,58,53,107,67,104,73,80,70,75,79,80,89,68,86,101,91,96,97,101,96,113,117,112,226,58,126,132,297,301,302,130,301,172,135,138,164,144,147,152,162,151,144,164,167,135,172,175,193,293,181,191,187,190,205,198,203,215,208,213,229,233,234,40,249,39,34,253,254,263,268,269,2,270,0,7,290,275,16,287,15,253,34,37,39,249,38,122,59,121,70,80,68,86,68,81,91,101,103,121,59,118,126,58,125,297,132,294,131,301,130,164,147,148,164,148,151,135,175,176,187,191,181,198,206,197,208,216,207,227,229,234,249,40,239,6,263,269,3,269,270,263,275,276,17,286,16,259,23,258,63,112,60,81,68,80,294,132,293,144,167,140,171,139,168,193,181,191,207,195,206,194,207,216,52,234,235,275,263,7,19,285,18,250,37,38,68,103,67,293,132,134,168,140,167,303,193,194,207,194,195,234,52,227,262,276,277,283,284,19,235,51,52,67,107,64,176,134,135,140,168,139,181,134,180,194,216,217,278,262,277,282,283,19,108,64,107,177,134,176,220,194,217,279,262,278,20,282,19,111,64,108,180,134,177,221,194,220,280,262,279,259,282,20,112,63,111,193,291,293,262,280,259,23,259,20,60,112,59,193,303,291,281,259,280,117,59,112,194,222,303,282,259,281,125,58,122,224,303,222,33,254,257,225,303,224,38,249,250,127,225,126,53,227,52,126,225,226,227,53,226}),
            new Plan(new float[]{-410.94f,65.13f,-419.04f,66.63f,-418.34f,70.33f,-407.34f,68.43f,-407.14f,83.03f,-406.14f,88.83f,-404.44f,95.53f,-401.24f,103.03f,-400.94f,105.13f,-412.04f,107.13f,-411.54f,110.23f,-390.94f,106.63f,-389.34f,116.13f,-371.84f,112.93f,-374.04f,100.33f,-338.54f,94.13f,-334.54f,116.33f,-331.54f,115.83f,-335.44f,93.63f,-246.94f,78.13f,-237.84f,88.13f,-252.64f,106.03f,-250.84f,107.53f,-236.34f,89.83f,-235.84f,90.53f,-216.14f,86.53f,-215.84f,85.33f,-222.64f,52.23f,-213.74f,44.23f,-201.34f,57.73f,-188.54f,45.93f,-200.74f,32.53f,-173.04f,7.63f,-160.74f,21.33f,-147.94f,9.73f,-146.74f,11.33f,-131.54f,-0.07f,-119.74f,-11.27f,-110.44f,-21.67f,-119.74f,-31.77f,-110.24f,-40.37f,-99.44f,-28.27f,-93.84f,2.63f,-46.24f,20.23f,-17.44f,-58.67f,-20.94f,-59.97f,-21.64f,-61.97f,-18.24f,-63.57f,-17.34f,-65.27f,-17.34f,-67.27f,-18.64f,-69.87f,-25.34f,-75.57f,-23.44f,-81.27f,-28.94f,-85.87f,-31.54f,-88.87f,-35.04f,-95.27f,-37.24f,-94.77f,-60.54f,-229.27f,-58.14f,-229.67f,-57.94f,-233.57f,-55.94f,-240.67f,-51.24f,-246.97f,-50.74f,-246.27f,-48.64f,-248.67f,-38.64f,-257.17f,-35.94f,-256.87f,-26.54f,-264.87f,-27.84f,-266.67f,31.76f,-316.77f,26.66f,-326.37f,45.66f,-342.17f,38.56f,-349.87f,46.76f,-356.67f,43.86f,-360.07f,49.06f,-364.17f,47.06f,-366.47f,108.46f,-417.87f,99.96f,-466.07f,104.86f,-466.87f,103.56f,-475.37f,98.66f,-474.57f,93.86f,-501.97f,99.26f,-502.87f,97.66f,-512.07f,83.46f,-509.37f,86.76f,-491.17f,91.26f,-491.97f,95.86f,-465.07f,91.36f,-464.37f,93.06f,-455.27f,97.56f,-455.87f,103.66f,-419.67f,82.96f,-402.57f,79.76f,-406.27f,72.46f,-400.47f,74.96f,-397.47f,63.66f,-388.27f,64.66f,-386.97f,60.86f,-383.87f,58.26f,-386.77f,51.06f,-380.67f,53.66f,-377.57f,40.86f,-367.07f,42.76f,-364.77f,36.76f,-359.57f,36.96f,-356.97f,37.86f,-355.97f,16.86f,-338.07f,17.46f,-337.37f,9.36f,-330.57f,-1.74f,-343.57f,0.26f,-345.37f,-1.94f,-348.17f,-6.24f,-344.67f,7.16f,-328.77f,-8.44f,-315.97f,-11.14f,-319.27f,-29.44f,-303.67f,-26.74f,-300.47f,-27.04f,-300.27f,-30.14f,-303.17f,-32.64f,-302.57f,-33.54f,-300.17f,-31.14f,-296.87f,-36.04f,-292.77f,-34.44f,-290.77f,-35.14f,-290.07f,-44.14f,-293.37f,-59.24f,-297.57f,-57.14f,-307.57f,-58.04f,-307.77f,-52.74f,-315.77f,-51.74f,-322.17f,-54.74f,-322.57f,-55.64f,-316.47f,-61.34f,-308.37f,-73.14f,-310.07f,-87.04f,-310.67f,-87.14f,-311.07f,-76.84f,-321.67f,-76.24f,-325.17f,-79.14f,-325.67f,-79.64f,-322.97f,-91.04f,-310.67f,-97.54f,-310.07f,-97.14f,-301.07f,-105.24f,-300.07f,-120.14f,-296.87f,-122.44f,-305.97f,-124.54f,-305.37f,-130.94f,-326.67f,-133.84f,-325.77f,-127.44f,-304.47f,-136.44f,-301.17f,-153.44f,-293.47f,-161.14f,-306.97f,-163.64f,-305.47f,-155.94f,-291.97f,-159.64f,-289.77f,-154.54f,-281.17f,-162.34f,-276.07f,-216.24f,-297.97f,-215.54f,-299.67f,-225.64f,-320.17f,-228.34f,-318.87f,-218.74f,-299.57f,-218.94f,-299.07f,-220.54f,-299.77f,-227.44f,-283.07f,-226.74f,-282.87f,-227.34f,-281.57f,-263.84f,-296.47f,-256.84f,-313.17f,-271.74f,-319.27f,-278.64f,-302.47f,-301.64f,-311.67f,-326.24f,-272.47f,-313.04f,-264.07f,-328.24f,-240.07f,-328.74f,-240.37f,-316.44f,-259.87f,-321.84f,-263.17f,-333.94f,-243.67f,-331.64f,-242.27f,-321.14f,-259.07f,-320.44f,-258.97f,-332.54f,-239.57f,-327.54f,-236.37f,-310.74f,-262.57f,-310.24f,-262.27f,-300.54f,-277.87f,-296.54f,-275.57f,-282.14f,-298.27f,-256.24f,-287.47f,-263.04f,-270.67f,-248.14f,-264.77f,-241.24f,-281.37f,-229.24f,-276.87f,-231.34f,-271.87f,-202.34f,-260.07f,-208.64f,-244.67f,-199.04f,-240.87f,-197.94f,-243.57f,-204.94f,-246.47f,-199.64f,-258.97f,-174.74f,-248.87f,-183.84f,-226.47f,-176.34f,-223.37f,-175.24f,-226.17f,-180.04f,-228.17f,-172.14f,-247.77f,-157.74f,-241.97f,-145.24f,-169.27f,-151.34f,-168.27f,-143.24f,-121.57f,-137.14f,-122.77f,-128.34f,-70.47f,-138.84f,-68.77f,-142.44f,-66.67f,-143.64f,-64.77f,-143.64f,-60.57f,-143.04f,-58.97f,-139.04f,-54.17f,-148.94f,-45.27f,-163.04f,-61.37f,-164.94f,-59.77f,-150.64f,-43.67f,-175.84f,-21.37f,-192.04f,-39.57f,-202.04f,-30.67f,-200.74f,-29.27f,-192.64f,-36.47f,-177.54f,-19.87f,-180.64f,-16.97f,-168.24f,-3.47f,-195.94f,21.53f,-208.14f,7.93f,-221.24f,19.33f,-209.04f,33.23f,-226.34f,48.93f,-259.34f,38.23f,-270.14f,30.33f,-269.04f,30.13f,-296.34f,-0.37f,-300.94f,-26.47f,-303.94f,-25.97f,-311.34f,-68.47f,-328.44f,-65.47f,-315.14f,11.93f,-310.94f,11.23f,-291.94f,32.33f,-286.64f,27.43f,-281.74f,32.83f,-279.04f,32.23f,-263.14f,43.63f,-394.44f,66.33f,-403.64f,56.43f,-414.04f,-3.87f,-419.24f,-3.07f,-418.64f,-0.07f,-416.64f,-0.47f,-415.04f,8.63f,-420.74f,9.63f},new int[]{526},new int[]{0,1,2,6,14,5,11,6,7,8,9,10,11,12,13,18,16,17,23,21,22,23,24,25,19,26,27,31,29,30,32,33,34,34,35,36,39,37,38,41,42,43,43,44,45,49,47,48,46,49,50,51,52,53,54,55,56,57,58,59,61,62,63,67,65,66,114,68,69,69,70,71,106,72,73,103,74,75,80,78,79,81,82,83,81,84,85,87,88,89,95,93,94,95,96,97,101,99,100,75,102,103,106,104,105,71,107,108,110,111,112,115,116,117,122,120,121,120,122,123,123,124,125,60,145,146,128,129,130,134,131,132,132,133,134,145,136,137,142,139,140,140,141,142,143,144,145,211,147,159,147,148,149,149,150,151,159,154,157,154,155,156,157,158,159,165,162,163,163,164,165,169,167,168,171,172,173,190,176,177,184,182,183,188,189,190,190,191,192,193,194,195,197,198,199,203,201,202,209,207,208,215,213,214,220,217,218,218,219,220,217,222,216,223,224,225,231,229,230,232,233,234,238,236,237,241,242,243,243,244,245,245,246,247,245,248,249,249,250,251,251,252,253,260,258,259,256,262,0,0,2,3,255,5,14,8,10,11,11,13,14,16,18,15,21,23,20,26,23,25,29,31,28,226,36,39,37,39,36,45,41,43,41,45,46,47,49,46,51,53,54,57,59,60,127,64,126,65,67,64,107,71,106,74,103,73,78,80,77,84,81,83,87,89,90,93,95,92,99,101,98,73,104,106,110,112,113,115,117,118,120,123,119,131,134,130,139,142,138,137,143,145,149,151,152,154,156,157,162,165,161,167,169,166,171,173,174,176,190,175,182,184,181,193,195,196,201,203,200,207,209,206,213,215,212,221,217,220,223,225,226,229,231,228,236,238,235,248,245,247,243,249,251,258,260,257,256,0,3,7,8,11,239,19,27,26,20,23,32,235,31,223,39,222,51,41,46,46,50,51,51,54,56,71,108,69,72,106,71,86,80,81,81,85,86,77,90,76,92,95,97,102,75,101,104,73,103,114,110,113,67,118,125,125,119,123,130,134,135,143,138,142,147,149,152,154,159,153,161,165,166,199,169,170,192,171,174,185,181,184,170,196,197,199,200,203,205,206,209,216,56,215,222,217,221,36,226,234,227,228,231,28,239,27,245,249,243,261,257,260,4,255,3,6,11,14,19,254,18,26,19,20,222,40,216,56,41,51,109,69,108,87,80,86,76,97,75,101,75,98,110,114,109,119,125,118,128,130,135,143,137,138,153,147,152,169,161,166,181,185,180,171,196,170,199,203,204,205,209,210,227,231,232,241,243,251,257,261,256,255,14,15,41,56,40,80,87,77,118,67,115,136,128,135,153,159,147,199,161,169,179,180,185,161,199,204,160,210,211,227,232,234,253,241,251,262,256,261,255,18,254,215,57,212,90,77,87,126,67,125,136,145,128,57,146,147,179,185,186,160,204,205,226,227,234,254,241,253,3,255,256,76,90,91,67,126,64,145,61,128,211,159,160,187,179,186,160,205,210,226,39,223,241,254,240,5,255,4,92,76,91,128,64,127,145,60,61,179,187,178,34,234,32,240,254,239,18,255,15,97,76,92,188,178,187,19,239,254,98,75,97,178,188,177,239,28,238,114,69,109,177,188,190,31,238,28,68,114,115,192,175,190,238,31,235,68,115,67,175,192,174,235,32,234,64,128,63,193,171,192,36,234,34,63,128,61,196,171,193,40,222,39,57,147,211,199,170,197,56,216,40,146,57,60,161,204,160,57,215,56,212,57,211})
        };
        static readonly Plan[] Aux={
            new Plan(new float[]{113.73f,-7.49f,114.24f,-5.10f,115.50f,-3.01f,117.37f,-1.43f,119.66f,-0.57f,122.10f,-0.48f,124.44f,-1.19f,126.42f,-2.62f,127.82f,-4.63f,128.50f,-6.97f,128.38f,-9.40f,127.48f,-11.66f,125.89f,-13.51f,123.79f,-14.76f,121.41f,-15.23f,118.99f,-14.92f,116.80f,-13.84f,115.09f,-12.12f,114.03f,-9.92f},new int[]{38},new int[]{18,1,2,2,3,4,8,5,6,6,7,8,8,9,10,10,11,12,12,13,14,18,15,16,16,17,18,1,18,0,5,8,4,12,8,10,4,12,14,15,18,14,4,18,2,4,14,18,12,4,8}),
            new Plan(new float[]{390.57f,26.73f,388.97f,18.20f,385.40f,18.69f,383.65f,18.28f,380.98f,16.72f,382.85f,14.04f,386.04f,12.45f,387.94f,12.35f,386.02f,2.08f,377.77f,3.14f,377.04f,-2.49f,275.03f,15.10f,278.06f,31.69f,281.58f,30.97f,283.49f,31.50f,286.36f,33.17f,284.15f,35.74f,282.61f,36.82f,279.04f,37.29f,280.54f,45.89f},new int[]{40},new int[]{0,1,2,6,7,8,14,11,13,11,12,13,17,18,19,3,0,2,9,6,8,15,11,14,16,17,19,4,0,3,6,9,5,11,15,10,15,16,19,15,0,4,5,9,4,0,15,19,10,15,9,9,15,4}),
            new Plan(new float[]{147.23f,-90.07f,145.49f,-99.13f,74.48f,-86.21f,70.78f,-76.90f,61.95f,-75.32f,63.31f,-68.03f,68.62f,-68.84f,74.95f,-68.03f,85.38f,-67.53f,96.14f,-67.58f,107.38f,-68.13f,129.16f,-70.32f,140.51f,-72.65f,159.67f,-78.33f},new int[]{28},new int[]{10,1,2,6,4,5,3,7,8,2,9,10,0,11,12,12,13,0,8,2,3,4,6,3,2,8,9,1,11,0,7,3,6,11,1,10}),
            new Plan(new float[]{10.45f,-62.70f,14.57f,-61.46f,19,-60.93f,23.19f,-60.89f,63.31f,-68.03f,61.95f,-75.32f,23.16f,-68.57f,19.45f,-68.47f,15.54f,-68.87f,12,-69.99f,-20.03f,-81.56f,-20.45f,-80.27f,-23.40f,-81.28f,-25.37f,-75.53f},new int[]{28},new int[]{7,1,2,6,3,4,4,5,6,9,10,11,11,12,13,1,8,0,7,3,6,0,11,13,3,7,2,11,0,9,1,7,8,9,0,8}),
            new Plan(new float[]{60.40f,-277.51f,61.71f,-270.09f,52.75f,-268.40f,54.62f,-258.06f,32.61f,-254.26f,34.71f,-242.18f,33.52f,-241.99f,32.01f,-239.83f,34.09f,-238.30f,35.36f,-238.49f,59.02f,-102.63f,80.71f,-106.44f,82.67f,-96.08f,91.71f,-97.65f,92.98f,-90.19f,151.69f,-100.38f,139.70f,-168.35f,136.13f,-191.46f,136.85f,-190.87f,138.77f,-193.60f,142.16f,-191.29f,145.51f,-195.88f,140.77f,-199.19f,138.51f,-196.19f,135.74f,-197.95f,134.67f,-196.51f,130.72f,-219.35f,127.97f,-238.09f,118.99f,-287.79f},new int[]{58},new int[]{1,2,3,3,4,5,8,6,7,5,8,9,9,10,11,11,12,13,13,14,15,17,18,19,19,20,21,21,22,23,23,24,25,1,27,28,28,0,1,8,5,6,16,11,13,13,15,16,19,21,23,3,27,1,5,9,3,17,11,16,25,19,23,27,3,26,25,11,17,19,25,17,9,26,3,11,25,9,26,9,25}),
            new Plan(new float[]{45.34f,-181.41f,36.15f,-233.95f,22.25f,-231.69f,31.51f,-178.98f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{197.07f,-132.60f,200.58f,-114.68f,295.69f,-131.04f,274.26f,-265.53f,269.58f,-264.35f,267.63f,-277.61f,162.78f,-257.73f,183.82f,-130.65f},new int[]{16},new int[]{0,1,2,2,3,4,4,5,6,6,7,0,0,2,4,4,6,0}),
            new Plan(new float[]{-18.28f,-63.58f,-17.35f,-65.28f,-17.40f,-67.30f,-18.64f,-69.83f,-22.16f,-72.94f,-25.37f,-75.53f,-29.04f,-77.50f,-32.95f,-79.35f,-38.61f,-80.99f,-43.65f,-81.77f,-51.54f,-81.88f,-53.66f,-80.78f,-54.75f,-79.57f,-55.50f,-77.89f,-55.50f,-75.61f,-54.37f,-73.64f,-51.80f,-71.11f,-43.79f,-65.88f,-39.08f,-63.89f,-33.60f,-62.52f,-27.26f,-61.66f,-21.62f,-61.99f},new int[]{44},new int[]{0,1,2,21,3,4,19,5,6,17,9,16,15,10,11,15,11,12,15,13,14,10,15,16,6,18,19,5,19,20,2,21,0,21,2,3,9,17,8,10,16,9,13,15,12,7,18,6,21,4,20,18,8,17,8,18,7,5,20,4})
        };
        static readonly Plan[] Eaves={
            new Plan(new float[]{122.41f,-188.66f,121.53f,-194.82f,-22.82f,-169.42f,-23.07f,-170.92f,-40.66f,-167.77f,-39.18f,-159.24f,-21.49f,-162.43f,-21.80f,-164.02f},new int[]{16},new int[]{0,1,2,2,3,4,7,5,6,7,0,2,5,7,4,7,2,4}),
            new Plan(new float[]{12.03f,-129.14f,5.24f,-168.40f,-2.94f,-166.98f,3.85f,-127.73f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{417.01f,-40.61f,416.20f,-45.87f,371,-38.04f,371.94f,-32.81f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-113.20f,-298.64f,-105.23f,-300.12f,-97.09f,-301.07f,-97.36f,-306.64f,-105.45f,-305.81f,-114.53f,-304.10f,-121.57f,-302.38f,-120.14f,-296.85f},new int[]{16},new int[]{4,2,3,6,0,5,0,6,7,2,4,1,1,5,0,5,1,4}),
            new Plan(new float[]{-154.58f,-281.18f,-157.64f,-286.44f,-163.28f,-281.46f,-162.34f,-276.06f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-135.53f,-69.30f,-128.30f,-70.52f,-137.13f,-122.73f,-143.19f,-121.55f,-151.37f,-168.23f,-145.22f,-169.31f,-153.52f,-217.70f,-168.20f,-215.03f,-143.93f,-75.35f},new int[]{18},new int[]{8,2,3,4,5,6,1,8,0,2,8,1,4,6,7,4,8,3,8,4,7}),
            new Plan(new float[]{-139.01f,-54.22f,-143.07f,-58.97f,-143.66f,-60.56f,-143.89f,-62.59f,-143.59f,-64.74f,-142.47f,-66.63f,-140.85f,-67.86f,-138.87f,-68.74f,-135.53f,-69.30f,-143.93f,-75.35f,-154.37f,-65.76f,-141.77f,-51.72f},new int[]{24},new int[]{7,8,9,1,11,0,6,7,9,11,1,10,5,6,9,10,1,2,10,5,9,10,2,3,5,10,4,4,10,3}),
            new Plan(new float[]{-226.39f,48.88f,-209.07f,33.23f,-221.27f,19.28f,-246.66f,42.33f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-201.35f,57.69f,-213.78f,44.27f,-222.69f,52.27f,-218.72f,73.19f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-162.96f,18.86f,-173.07f,7.66f,-200.70f,32.49f,-190.56f,43.76f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-128.68f,1.85f,-102.04f,-22.72f,-97.63f,-18.24f,-99.45f,-28.25f,-110.21f,-40.35f,-119.71f,-31.77f,-110.43f,-21.66f,-114.52f,-16.82f,-119.77f,-11.30f,-126.31f,-4.79f,-130.95f,-0.56f},new int[]{22},new int[]{1,2,3,6,4,5,9,10,0,6,1,3,4,6,3,8,9,0,7,1,6,1,8,0,8,1,7}),
            new Plan(new float[]{-28.30f,-96.39f,-28.86f,-99.83f,-29.96f,-99.64f,-30.18f,-101.05f,-29.11f,-101.23f,-30.29f,-108.26f,-31.40f,-108.07f,-31.65f,-109.48f,-30.53f,-109.65f,-31.75f,-116.62f,-32.86f,-116.47f,-33.11f,-117.90f,-32,-118.08f,-33.21f,-125.02f,-34.31f,-124.86f,-34.55f,-126.24f,-33.45f,-126.41f,-34.68f,-133.48f,-35.77f,-133.28f,-36.03f,-134.77f,-34.94f,-134.95f,-36.14f,-141.83f,-37.23f,-141.63f,-37.49f,-143.14f,-36.39f,-143.31f,-37.60f,-150.25f,-38.69f,-150.07f,-38.95f,-151.58f,-37.86f,-151.71f,-39.06f,-158.63f,-40.15f,-158.45f,-40.42f,-160,-39.33f,-160.17f,-40.50f,-167.03f,-41.61f,-166.87f,-41.86f,-168.34f,-40.75f,-168.53f,-41.95f,-175.47f,-43.07f,-175.32f,-43.32f,-176.74f,-42.20f,-176.91f,-43.42f,-183.93f,-44.54f,-183.77f,-44.78f,-185.17f,-43.66f,-185.36f,-44.86f,-192.25f,-45.97f,-192.07f,-46.23f,-193.52f,-45.12f,-193.75f,-46.32f,-200.68f,-47.44f,-200.50f,-47.71f,-202.06f,-46.59f,-202.24f,-47.78f,-209.08f,-48.90f,-208.88f,-49.16f,-210.44f,-48.05f,-210.63f,-49.24f,-217.52f,-50.36f,-217.34f,-50.63f,-218.84f,-49.49f,-219.01f,-50.71f,-225.98f,-51.83f,-225.79f,-52.08f,-227.19f,-50.95f,-227.39f,-51.56f,-230.70f,-60.57f,-229.25f,-44.06f,-132.47f,-39.50f,-108.46f,-37.27f,-94.79f},new int[]{140},new int[]{0,1,2,3,4,5,7,8,9,11,12,13,15,16,17,19,20,21,23,24,25,27,28,29,31,32,33,35,36,37,39,40,41,43,44,45,50,48,49,51,52,53,55,56,57,59,60,61,63,64,65,14,67,68,2,69,0,3,5,6,7,9,10,11,13,14,15,17,18,19,21,22,23,25,26,27,29,30,31,33,34,35,37,38,39,41,42,43,45,46,48,50,47,51,53,54,55,57,58,59,61,62,63,65,66,3,69,2,68,3,6,68,10,11,67,14,15,67,18,19,67,23,26,67,27,30,67,35,38,66,46,47,66,51,54,66,55,58,66,62,63,42,66,67,69,3,68,67,19,22,67,26,27,67,38,39,66,43,46,51,66,50,66,58,59,62,66,59,68,6,7,67,15,18,67,30,31,67,39,42,50,66,47,55,66,54,10,68,7,67,22,23,67,34,35,66,42,43,14,68,11,67,31,34}),
            new Plan(new float[]{299.43f,-34.16f,294.46f,-37.71f,292.97f,-35.65f,297.98f,-32.12f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{289.55f,-35.12f,287.49f,-36.55f,283.81f,-31.33f,285.91f,-29.88f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{113.94f,-10.21f,-17.43f,-58.68f,-19.90f,-51.51f,12,-39.52f,50.75f,-25.43f,111.37f,-2.95f},new int[]{12},new int[]{3,1,2,1,3,4,4,5,0,1,4,0}),
            new Plan(new float[]{198.91f,-13.48f,238.09f,-20.78f,285.24f,-28.92f,277.40f,-34.03f,277.21f,-34.87f,128.79f,-9.01f,129.82f,-1.33f},new int[]{14},new int[]{1,2,3,0,4,5,5,6,0,4,1,3,1,4,0}),
            new Plan(new float[]{171.01f,-56.71f,174.92f,-56.66f,178.25f,-56.30f,188.10f,-54.01f,193.02f,-53.30f,192.51f,-55.83f,188.64f,-56.34f,178.56f,-58.79f,174.95f,-59.17f,170.84f,-59.17f,144.57f,-54.56f,144.96f,-52.53f},new int[]{24},new int[]{5,3,4,3,5,6,1,7,8,0,9,10,10,11,0,3,6,2,9,0,8,7,2,6,8,0,1,2,7,1}),
            new Plan(new float[]{254.65f,-64.29f,254.01f,-67.15f,192.38f,-56.38f,193.02f,-53.30f},new int[]{8},new int[]{3,1,2,1,3,0})
        };
        static readonly Plan[] Shell={
            new Plan(new float[]{-299.65f,478.45f,-162.25f,454.25f,-158.65f,456.95f,-151.05f,460.15f,-146.95f,460.55f,-142.35f,460.35f,-137.65f,459.35f,-128.65f,454.95f,-125.10f,452.35f,-119.85f,446.75f,-62.75f,436.75f,-62.55f,437.95f,-42.15f,434.45f,-30.55f,431.35f,-19.75f,426.45f,-15.35f,423.75f,-6.15f,416.85f,77.25f,347.15f,87.25f,347.25f,97.90f,345.25f,105.45f,341.95f,110.40f,338.75f,118.20f,331.25f,121.65f,326.15f,124.65f,320.55f,126.35f,315.65f,128.15f,307.05f,128.15f,300.75f,137.65f,292.95f,263.15f,272.05f,400.95f,322.25f,394.95f,338.65f,433.85f,352.85f,465.25f,326.85f,471.45f,309.95f,466.45f,280.35f,471.25f,279.50f,469.65f,271.05f,464.95f,271.85f,465.55f,270.20f,416.35f,252.15f,410.25f,268.25f,216.15f,196.95f,209.60f,158.65f,231.75f,126.85f,233.65f,128.25f,251.85f,101.95f,254.35f,103.65f,267.45f,85.85f,268.35f,86.45f,270.85f,83.55f,359.15f,69.65f,359.35f,70.85f,369.75f,69.25f,369.55f,68.05f,397.05f,63.65f,415.15f,69.65f,415.45f,77.85f,429.35f,77.55f,429.35f,81.05f,436.15f,81.05f,436.05f,77.35f,445.45f,77.15f,445.45f,79.05f,454.35f,78.95f,454.25f,77.05f,459.45f,76.95f,459.55f,80.55f,466.75f,80.45f,466.65f,76.85f,472.35f,76.75f,472.35f,70.85f,475.70f,70.85f,475.65f,63.25f,472.05f,63.15f,472.05f,58.25f,435.95f,58.65f,435.85f,56.75f,426.95f,56.95f,426.95f,58.85f,417.15f,58.95f,418.35f,55.95f,400.65f,50.45f,399.05f,54.55f,368.15f,59.55f,367.95f,58.15f,357.65f,59.75f,357.75f,61.25f,325.25f,66.55f,320.05f,38.95f,390.55f,26.75f,389,18.15f,392.65f,14.55f,387.95f,12.35f,385.95f,2.05f,377.75f,3.15f,368.65f,-50.75f,304.85f,-39.75f,298.95f,-31.45f,290.85f,-37.15f,285.25f,-28.95f,120.45f,0.15f,-19.95f,-51.55f,-46.25f,20.15f,84.95f,68.95f,92.45f,77.55f,104.75f,146.25f,114.05f,144.55f,148.75f,169.15f,155.15f,207.65f,128.05f,230.35f,126.60f,229.10f,90.95f,258.75f,87.95f,258.35f,77.55f,258.55f,72.65f,259.45f,63.90f,262.60f,57.05f,266.65f,49.85f,273.15f,44.05f,281.65f,40.35f,291.05f,38.95f,297.55f,38.65f,303.35f,39.15f,308.05f,-42.95f,376.75f,-309.05f,423.15f,232.65f,117.45f,226.25f,82.45f,234.55f,80.95f,234.75f,82.25f,257.05f,78.35f,253.95f,82.95f,250.55f,80.55f,246.95f,85.85f,249.85f,87.95f,246.45f,93.05f,248.65f,94.45f,-140.75f,423.75f,-137.95f,422.65f,-135.15f,422.45f,-133.15f,423.05f,-131.65f,424.25f,-130.75f,426.45f,-130.65f,428.85f,-132.65f,433.75f,-134.95f,436.15f,-137.95f,438.05f,-141.15f,438.55f,-144.95f,437.25f,-146.05f,435.65f,-146.50f,433.05f,-145.95f,430.25f,-144.85f,427.75f},new int[]{252,274,306},new int[]{148,2,3,148,3,4,1,149,150,147,5,6,145,8,9,10,11,12,124,14,15,13,124,12,20,18,19,23,20,21,21,22,23,23,24,25,25,26,27,30,31,32,30,33,34,35,36,37,38,39,40,128,129,130,134,132,133,134,135,136,126,127,43,126,45,46,136,48,134,48,49,50,54,52,53,56,57,58,58,59,60,65,63,64,69,67,68,69,70,71,71,72,73,65,75,76,79,77,78,80,81,82,84,85,86,95,90,91,91,92,93,93,94,95,95,96,97,98,99,100,104,102,103,105,106,107,110,111,112,112,113,114,114,115,116,119,117,118,116,119,120,123,121,122,1,125,0,148,1,2,1,148,149,146,6,7,14,124,13,12,124,10,20,23,18,27,23,25,33,30,32,35,37,38,38,40,41,132,134,131,44,126,43,52,54,51,61,58,60,63,65,62,67,69,66,74,71,73,77,79,76,80,82,83,84,86,87,95,91,93,98,95,97,102,104,101,127,107,108,120,114,116,119,116,117,121,123,120,151,1,150,147,148,4,146,8,145,124,15,16,23,27,18,35,30,34,41,35,38,47,136,46,45,126,44,84,54,55,76,58,61,71,74,66,71,66,69,58,79,56,55,83,84,90,95,89,105,101,104,123,114,120,152,1,151,5,147,4,123,16,17,114,27,112,35,41,30,48,136,47,126,46,136,84,51,54,76,61,62,66,74,65,56,79,80,51,84,87,95,98,89,127,101,105,18,114,123,125,1,152,147,6,146,18,123,17,30,41,29,134,48,131,65,76,62,75,65,74,83,55,80,100,89,98,127,100,101,27,114,18,125,152,137,8,146,7,141,10,124,29,41,42,131,48,130,58,76,79,128,100,127,28,112,27,138,125,137,145,9,144,28,29,42,130,48,50,56,80,55,125,138,124,9,143,144,108,42,43,88,50,51,51,87,88,124,138,139,9,142,143,42,109,28,89,50,88,124,139,140,10,142,9,108,43,127,50,89,130,124,140,141,100,130,89,10,141,142,130,100,128,16,123,124,107,127,105,112,28,110,42,108,109,110,28,109}),
            new Plan(new float[]{86.75f,-491.15f,95.50f,-492.70f,93.85f,-501.95f,99.25f,-502.85f,97.65f,-512.05f,83.45f,-509.35f},new int[]{12},new int[]{0,1,2,2,3,4,2,5,0,5,2,4}),
            new Plan(new float[]{95.80f,-465.40f,104.85f,-466.85f,103.55f,-475.35f,94.35f,-473.90f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{101.65f,-456.40f,100,-465.75f,91.35f,-464.35f,93.05f,-455.25f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{63.65f,-388.25f,67.35f,-383.45f,86,-399.05f,79.75f,-406.25f,72.45f,-400.45f,74.95f,-397.45f},new int[]{12},new int[]{5,1,2,5,3,4,1,5,0,3,5,2}),
            new Plan(new float[]{56.40f,-374.30f,63.85f,-380.55f,58.25f,-386.75f,51.05f,-380.65f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-263.05f,-270.65f,-248.15f,-264.75f,-241.25f,-281.35f,-229.60f,-277,-227.75f,-281.75f,-263.85f,-296.45f,-256.85f,-313.15f,-271.75f,-319.25f,-278.65f,-302.50f,-301.65f,-311.65f,-326.25f,-272.45f,-310.25f,-262.30f,-300.55f,-277.85f,-296.55f,-275.55f,-282.15f,-298.25f,-256.25f,-287.45f},new int[]{32},new int[]{15,1,2,2,3,4,5,6,7,12,9,10,10,11,12,12,13,14,1,15,0,2,4,5,5,7,8,14,9,12,5,15,2,14,5,8,9,14,8,5,14,15}),
            new Plan(new float[]{-145.25f,-169.25f,-151.35f,-168.25f,-143.25f,-121.55f,-137.15f,-122.75f,-128.35f,-70.45f,-138.85f,-68.75f,-142.45f,-66.65f,-143.65f,-64.75f,-143.65f,-60.55f,-143.05f,-58.95f,-139.05f,-54.15f,-180.65f,-16.95f,-168.25f,-3.45f,-176.40f,3.90f,-160.75f,21.35f,-147.95f,9.75f,-146.75f,11.35f,-131.55f,-0.05f,-119.75f,-11.25f,-110.45f,-21.65f,-119.75f,-31.75f,-110.25f,-40.35f,-99.45f,-28.25f,-93.85f,2.65f,-46.25f,20.25f,-17.45f,-58.65f,-20.95f,-59.95f,-21.65f,-61.95f,-18.25f,-63.55f,-17.35f,-65.25f,-17.35f,-67.25f,-18.65f,-69.85f,-25.35f,-75.55f,-23.45f,-81.25f,-28.95f,-85.85f,-31.55f,-88.85f,-35.05f,-95.25f,-37.25f,-94.80f,-60.55f,-229.25f,-58.15f,-229.65f,-57.95f,-233.55f,-55.95f,-240.65f,-51.25f,-246.95f,-50.75f,-246.25f,-48.65f,-248.65f,-38.65f,-257.15f,-35.95f,-256.85f,-26.55f,-264.85f,-27.85f,-266.65f,31.75f,-316.75f,26.65f,-326.35f,45.65f,-342.15f,35.10f,-353.65f,16.85f,-338.05f,17.45f,-337.35f,-8.45f,-315.95f,-11.15f,-319.25f,-29.45f,-303.65f,-26.75f,-300.45f,-27.05f,-300.30f,-30.15f,-303.15f,-32.65f,-302.55f,-33.55f,-300.15f,-31.15f,-296.85f,-36.05f,-292.75f,-34.45f,-290.75f,-35.15f,-290.10f,-44.15f,-293.35f,-59.25f,-297.55f,-57.15f,-307.55f,-73.15f,-310.05f,-87.05f,-310.65f,-87.90f,-314.10f,-91.05f,-310.65f,-97.55f,-310.05f,-97.15f,-301.05f,-105.25f,-300.05f,-120.15f,-296.90f,-122.45f,-305.95f,-136.45f,-301.15f,-156.10f,-292.25f,-155.95f,-291.95f,-159.65f,-289.75f,-154.55f,-281.15f,-162.35f,-276.10f,-220.55f,-299.75f,-227.45f,-283.05f,-226.75f,-282.85f,-231.35f,-271.85f,-157.75f,-241.95f},new int[]{180},new int[]{3,1,2,8,5,6,6,7,8,5,10,4,10,11,12,12,13,14,15,16,17,20,18,19,22,23,24,24,25,26,30,28,29,27,30,31,32,33,34,35,36,37,38,39,40,42,43,44,48,46,47,55,49,50,54,51,52,52,53,54,55,56,57,62,60,61,60,62,63,63,64,65,38,76,77,68,69,70,71,72,73,73,74,75,89,77,83,77,78,79,79,80,81,81,82,83,87,85,86,84,88,89,1,3,0,9,5,8,15,12,14,20,17,18,26,22,24,22,26,27,28,30,27,32,34,35,38,40,41,66,48,65,46,48,45,51,54,50,55,57,58,60,63,59,75,70,71,71,73,75,83,79,81,85,87,84,38,0,3,10,5,9,17,12,15,12,17,20,32,22,27,27,31,32,32,35,37,49,55,48,55,50,54,48,66,45,58,59,63,70,75,68,79,83,77,88,84,87,12,20,10,37,22,32,58,48,55,58,63,65,38,77,89,76,41,75,83,84,89,21,10,20,22,37,21,65,48,58,38,89,0,42,75,41,10,21,4,3,37,38,67,45,66,75,42,68,37,4,21,68,45,67,44,68,42,4,37,3,45,68,44,76,38,41}),
            new Plan(new float[]{-400.50f,108.30f,-390.95f,106.65f,-389.35f,116.15f,-371.85f,112.95f,-374.05f,100.35f,-246.95f,78.15f,-235.85f,90.55f,-216.15f,86.55f,-215.85f,85.35f,-223.80f,46.60f,-226.35f,48.90f,-259.35f,38.25f,-270.10f,30.35f,-269.05f,30.15f,-296.35f,-0.35f,-300.95f,-26.45f,-303.95f,-25.95f,-311.35f,-68.45f,-328.45f,-65.45f,-315.15f,11.95f,-310.95f,11.25f,-291.95f,32.35f,-286.65f,27.45f,-281.75f,32.85f,-279.05f,32.25f,-263.15f,43.65f,-394.45f,66.35f,-403.65f,56.45f,-412,8.10f,-420.75f,9.65f,-410.30f,68.95f,-407.35f,68.45f,-407.15f,83.05f,-406.15f,88.85f,-404.45f,95.55f,-401.25f,103.05f},new int[]{72},new int[]{1,2,3,8,6,7,10,8,9,12,13,14,14,15,16,16,17,18,16,19,20,20,21,22,22,23,24,27,28,29,27,30,31,4,34,1,1,34,35,35,0,1,1,3,4,6,8,5,19,16,18,14,20,22,30,27,29,34,4,33,26,33,4,8,10,5,16,20,14,26,27,31,33,26,32,25,5,10,12,14,22,32,26,31,24,12,22,25,26,4,25,12,24,5,25,4,12,25,11,11,25,10}),
            new Plan(new float[]{-208.15f,7.95f,-221.25f,19.35f,-209.05f,33.25f,-217.10f,40.55f,-201.35f,57.75f,-188.55f,45.95f,-200.75f,32.55f,-192.60f,25.20f},new int[]{16},new int[]{0,1,2,2,3,4,4,5,6,6,7,0,6,2,4,2,6,0})
        };
        static readonly Plan[] Ground={
            new Plan(new float[]{-162.25f,454.25f,-158.65f,456.95f,-151.05f,460.15f,-146.95f,460.55f,-142.35f,460.35f,-137.65f,459.35f,-128.65f,454.95f,-125.10f,452.35f,-119.85f,446.75f,-62.75f,436.75f,-62.55f,437.95f,-42.15f,434.45f,-30.55f,431.35f,-19.75f,426.45f,-15.35f,423.75f,-6.15f,416.85f,77.25f,347.15f,87.25f,347.25f,97.90f,345.25f,105.45f,341.95f,110.40f,338.75f,118.20f,331.25f,121.65f,326.15f,124.65f,320.55f,126.35f,315.65f,128.15f,307.05f,128.15f,300.75f,137.65f,292.95f,263.15f,272.05f,400.95f,322.25f,394.95f,338.65f,433.85f,352.85f,465.25f,326.85f,471.45f,309.95f,466.45f,280.35f,471.25f,279.50f,469.65f,271.05f,464.95f,271.85f,465.55f,270.20f,416.35f,252.15f,410.25f,268.25f,216.15f,196.95f,209.60f,158.65f,231.75f,126.85f,233.65f,128.25f,251.85f,101.95f,254.35f,103.65f,267.45f,85.85f,268.35f,86.45f,270.85f,83.55f,359.15f,69.65f,359.35f,70.85f,369.75f,69.25f,369.55f,68.05f,397.05f,63.65f,415.15f,69.65f,415.45f,77.85f,429.35f,77.55f,429.35f,81.05f,436.15f,81.05f,436.05f,77.35f,445.45f,77.15f,445.45f,79.05f,454.35f,78.95f,454.25f,77.05f,459.45f,76.95f,459.55f,80.55f,466.75f,80.45f,466.65f,76.85f,472.35f,76.75f,472.35f,70.85f,475.70f,70.85f,475.65f,63.25f,472.05f,63.15f,472.05f,58.25f,435.95f,58.65f,435.85f,56.75f,426.95f,56.95f,426.95f,58.85f,417.15f,58.95f,418.35f,55.95f,400.65f,50.45f,399.05f,54.55f,368.15f,59.55f,367.95f,58.15f,357.65f,59.75f,357.75f,61.25f,325.25f,66.55f,320.05f,38.95f,390.55f,26.75f,389,18.15f,392.65f,14.55f,387.95f,12.35f,385.95f,2.05f,377.75f,3.15f,368.65f,-50.75f,304.85f,-39.75f,298.95f,-31.45f,290.85f,-37.15f,285.25f,-28.95f,120.45f,0.15f,-19.95f,-51.55f,-46.25f,20.15f,84.95f,68.95f,92.45f,77.55f,104.75f,146.25f,114.05f,144.55f,148.75f,169.15f,155.15f,207.65f,128.05f,230.35f,126.60f,229.10f,90.95f,258.75f,87.95f,258.35f,77.55f,258.55f,72.65f,259.45f,63.90f,262.60f,57.05f,266.65f,49.85f,273.15f,44.05f,281.65f,40.35f,291.05f,38.95f,297.55f,38.65f,303.35f,39.15f,308.05f,-42.95f,376.75f,-309.05f,423.15f,-299.65f,478.45f,226.25f,82.45f,234.55f,80.95f,234.75f,82.25f,257.05f,78.35f,253.95f,82.95f,250.55f,80.55f,246.95f,85.85f,249.85f,87.95f,246.45f,93.05f,248.65f,94.45f,232.65f,117.45f,-137.95f,422.65f,-135.15f,422.45f,-133.15f,423.05f,-131.65f,424.25f,-130.75f,426.45f,-130.65f,428.85f,-132.65f,433.75f,-134.95f,436.15f,-137.95f,438.05f,-141.15f,438.55f,-144.95f,437.25f,-146.05f,435.65f,-146.50f,433.05f,-145.95f,430.25f,-144.85f,427.75f,-140.75f,423.75f},new int[]{252,274,306},new int[]{147,1,2,147,2,3,0,148,149,146,4,5,144,7,8,9,10,11,123,13,14,12,123,11,19,17,18,22,19,20,20,21,22,22,23,24,24,25,26,29,30,31,29,32,33,34,35,36,37,38,39,127,128,129,133,131,132,133,134,135,136,126,42,136,44,45,135,47,133,47,48,49,53,51,52,55,56,57,57,58,59,64,62,63,68,66,67,68,69,70,70,71,72,64,74,75,78,76,77,79,80,81,83,84,85,94,89,90,90,91,92,92,93,94,94,95,96,97,98,99,103,101,102,104,105,106,109,110,111,111,112,113,113,114,115,118,116,117,115,118,119,122,120,121,0,124,125,147,0,1,0,147,148,145,5,6,13,123,12,11,123,9,19,22,17,26,22,24,32,29,31,34,36,37,37,39,40,131,133,130,43,136,42,51,53,50,60,57,59,62,64,61,66,68,65,73,70,72,76,78,75,79,81,82,83,85,86,94,90,92,97,94,96,101,103,100,126,106,107,119,113,115,118,115,116,120,122,119,150,0,149,146,147,3,145,7,144,123,14,15,22,26,17,34,29,33,40,34,37,46,135,45,44,136,43,83,53,54,75,57,60,70,73,65,70,65,68,57,78,55,54,82,83,89,94,88,104,100,103,122,113,119,151,0,150,4,146,3,122,15,16,113,26,111,34,40,29,47,135,46,136,45,135,83,50,53,75,60,61,65,73,64,55,78,79,50,83,86,94,97,88,126,100,104,17,113,122,124,0,151,146,5,145,17,122,16,29,40,28,133,47,130,64,75,61,74,64,73,82,54,79,99,88,97,126,99,100,26,113,17,124,151,152,7,145,6,140,9,123,28,40,41,130,47,129,57,75,78,127,99,126,27,111,26,137,124,152,144,8,143,27,28,41,129,47,49,55,79,54,124,137,123,8,142,143,107,41,42,87,49,50,50,86,87,123,137,138,8,141,142,41,108,27,88,49,87,123,138,139,9,141,8,107,42,126,49,88,129,123,139,140,99,129,88,9,140,141,129,99,127,15,122,123,106,126,104,111,27,109,41,107,108,109,27,108}),
            new Plan(new float[]{95.50f,-492.70f,93.85f,-501.95f,99.25f,-502.85f,97.65f,-512.05f,83.45f,-509.35f,86.75f,-491.15f},new int[]{12},new int[]{1,2,3,1,4,5,5,0,1,4,1,3}),
            new Plan(new float[]{104.85f,-466.85f,103.55f,-475.35f,94.35f,-473.90f,95.80f,-465.40f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{100,-465.75f,91.35f,-464.35f,93.05f,-455.25f,101.65f,-456.40f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{67.35f,-383.45f,86,-399.05f,79.75f,-406.25f,72.45f,-400.45f,74.95f,-397.45f,63.65f,-388.25f},new int[]{12},new int[]{4,1,2,2,3,4,4,5,0,1,4,0}),
            new Plan(new float[]{63.85f,-380.55f,58.25f,-386.75f,51.05f,-380.65f,56.40f,-374.30f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-248.15f,-264.75f,-241.25f,-281.35f,-229.60f,-277,-227.75f,-281.75f,-263.85f,-296.45f,-256.85f,-313.15f,-271.75f,-319.25f,-278.65f,-302.50f,-301.65f,-311.65f,-326.25f,-272.45f,-310.25f,-262.30f,-300.55f,-277.85f,-296.55f,-275.55f,-282.15f,-298.25f,-256.25f,-287.45f,-263.05f,-270.65f},new int[]{32},new int[]{1,2,3,4,5,6,11,8,9,9,10,11,11,12,13,14,15,0,1,3,4,4,6,7,13,8,11,14,0,1,13,4,7,8,13,7,4,14,1,14,4,13}),
            new Plan(new float[]{-151.35f,-168.25f,-143.25f,-121.55f,-137.15f,-122.75f,-128.35f,-70.45f,-138.85f,-68.75f,-142.45f,-66.65f,-143.65f,-64.75f,-143.65f,-60.55f,-143.05f,-58.95f,-139.05f,-54.15f,-180.65f,-16.95f,-168.25f,-3.45f,-176.40f,3.90f,-160.75f,21.35f,-147.95f,9.75f,-146.75f,11.35f,-131.55f,-0.05f,-119.75f,-11.25f,-110.45f,-21.65f,-119.75f,-31.75f,-110.25f,-40.35f,-99.45f,-28.25f,-93.85f,2.65f,-46.25f,20.25f,-17.45f,-58.65f,-20.95f,-59.95f,-21.65f,-61.95f,-18.25f,-63.55f,-17.35f,-65.25f,-17.35f,-67.25f,-18.65f,-69.85f,-25.35f,-75.55f,-23.45f,-81.25f,-28.95f,-85.85f,-31.55f,-88.85f,-35.05f,-95.25f,-37.25f,-94.80f,-60.55f,-229.25f,-58.15f,-229.65f,-57.95f,-233.55f,-55.95f,-240.65f,-51.25f,-246.95f,-50.75f,-246.25f,-48.65f,-248.65f,-38.65f,-257.15f,-35.95f,-256.85f,-26.55f,-264.85f,-27.85f,-266.65f,31.75f,-316.75f,26.65f,-326.35f,45.65f,-342.15f,35.10f,-353.65f,16.85f,-338.05f,17.45f,-337.35f,-8.45f,-315.95f,-11.15f,-319.25f,-29.45f,-303.65f,-26.75f,-300.45f,-27.05f,-300.30f,-30.15f,-303.15f,-32.65f,-302.55f,-33.55f,-300.15f,-31.15f,-296.85f,-36.05f,-292.75f,-34.45f,-290.75f,-35.15f,-290.10f,-44.15f,-293.35f,-59.25f,-297.55f,-57.15f,-307.55f,-73.15f,-310.05f,-87.05f,-310.65f,-87.90f,-314.10f,-91.05f,-310.65f,-97.55f,-310.05f,-97.15f,-301.05f,-105.25f,-300.05f,-120.15f,-296.90f,-122.45f,-305.95f,-136.45f,-301.15f,-156.10f,-292.25f,-155.95f,-291.95f,-159.65f,-289.75f,-154.55f,-281.15f,-162.35f,-276.10f,-220.55f,-299.75f,-227.45f,-283.05f,-226.75f,-282.85f,-231.35f,-271.85f,-157.75f,-241.95f,-145.25f,-169.25f},new int[]{180},new int[]{0,1,2,7,4,5,5,6,7,4,9,3,9,10,11,11,12,13,14,15,16,19,17,18,21,22,23,23,24,25,29,27,28,26,29,30,31,32,33,34,35,36,37,38,39,41,42,43,47,45,46,54,48,49,53,50,51,51,52,53,54,55,56,61,59,60,59,61,62,62,63,64,37,75,76,67,68,69,70,71,72,72,73,74,88,76,82,76,77,78,78,79,80,80,81,82,86,84,85,83,87,88,89,0,2,8,4,7,14,11,13,19,16,17,25,21,23,21,25,26,27,29,26,31,33,34,37,39,40,65,47,64,45,47,44,50,53,49,54,56,57,59,62,58,74,69,70,70,72,74,82,78,80,84,86,83,37,89,2,9,4,8,16,11,14,11,16,19,31,21,26,26,30,31,31,34,36,48,54,47,54,49,53,47,65,44,57,58,62,69,74,67,78,82,76,87,83,86,11,19,9,36,21,31,57,47,54,57,62,64,37,76,88,75,40,74,82,83,88,20,9,19,21,36,20,64,47,57,37,88,89,41,74,40,9,20,3,2,36,37,66,44,65,74,41,67,36,3,20,67,44,66,43,67,41,3,36,2,44,67,43,75,37,40}),
            new Plan(new float[]{-390.95f,106.65f,-389.35f,116.15f,-371.85f,112.95f,-374.05f,100.35f,-246.95f,78.15f,-235.85f,90.55f,-216.15f,86.55f,-215.85f,85.35f,-223.80f,46.60f,-226.35f,48.90f,-259.35f,38.25f,-270.10f,30.35f,-269.05f,30.15f,-296.35f,-0.35f,-300.95f,-26.45f,-303.95f,-25.95f,-311.35f,-68.45f,-328.45f,-65.45f,-315.15f,11.95f,-310.95f,11.25f,-291.95f,32.35f,-286.65f,27.45f,-281.75f,32.85f,-279.05f,32.25f,-263.15f,43.65f,-394.45f,66.35f,-403.65f,56.45f,-412,8.10f,-420.75f,9.65f,-410.30f,68.95f,-407.35f,68.45f,-407.15f,83.05f,-406.15f,88.85f,-404.45f,95.55f,-401.25f,103.05f,-400.50f,108.30f},new int[]{72},new int[]{0,1,2,7,5,6,9,7,8,11,12,13,13,14,15,15,16,17,15,18,19,19,20,21,21,22,23,26,27,28,26,29,30,3,33,0,0,33,34,34,35,0,0,2,3,5,7,4,18,15,17,13,19,21,29,26,28,33,3,32,25,32,3,7,9,4,15,19,13,25,26,30,32,25,31,24,4,9,11,13,21,31,25,30,23,11,21,24,25,3,24,11,23,4,24,3,11,24,10,10,24,9}),
            new Plan(new float[]{-221.25f,19.35f,-209.05f,33.25f,-217.10f,40.55f,-201.35f,57.75f,-188.55f,45.95f,-200.75f,32.55f,-192.60f,25.20f,-208.15f,7.95f},new int[]{16},new int[]{1,2,3,3,4,5,5,6,7,7,0,1,1,3,5,5,7,1})
        };
        static readonly Plan[] Fingers={
            new Plan(new float[]{-303.20f,411.75f,-302.30f,411.55f,-305.10f,396.15f,-309.80f,397.05f,-305.10f,422.45f,-301.35f,421.80f},new int[]{12},new int[]{0,1,2,0,3,4,4,5,0,3,0,2}),
            new Plan(new float[]{-237.90f,493.25f,-242.40f,468.40f,-246.70f,469.15f,-242.40f,494.05f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-165.30f,454.80f,-169.90f,455.60f,-165.20f,480.55f,-160.50f,479.65f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-71.70f,459.75f,-75.40f,439.05f,-62.75f,436.75f,-79.70f,439.75f,-76,460.45f},new int[]{10},new int[]{1,2,3,1,4,0,4,1,3}),
            new Plan(new float[]{-2.90f,414.15f,-6.15f,416.85f,9.10f,435.35f,12.50f,432.55f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{62.90f,410.45f,37.90f,380.25f,77.30f,347.15f,-2.90f,414.15f,34.70f,382.95f,59.70f,413.15f},new int[]{12},new int[]{1,2,3,4,5,0,1,3,4,4,0,1}),
            new Plan(new float[]{100,344.35f,97.90f,345.25f,95.80f,345.65f,103.60f,368.35f,107.80f,366.85f},new int[]{10},new int[]{1,2,3,1,4,0,4,1,3}),
            new Plan(new float[]{181.20f,311.85f,176.40f,320.05f,178.80f,321.45f,184.20f,312.05f,179.50f,286.05f,263.20f,272.05f,137.70f,292.95f,176.70f,286.65f},new int[]{16},new int[]{0,1,2,4,5,6,0,2,3,4,6,7,4,0,3,0,4,7}),
            new Plan(new float[]{275.50f,276.55f,272.80f,275.55f,262.40f,304.35f,265.20f,305.35f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{358.90f,306.95f,356,305.85f,346,333.25f,348.90f,334.35f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{419.80f,360.95f,424.30f,349.35f,421.20f,348.25f,416.70f,359.95f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{474.30f,338.65f,464.70f,327.35f,462.30f,329.35f,471.80f,340.65f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{469,316.95f,482.80f,322.25f,484,319.25f,470,314.05f,471.45f,309.95f,465.25f,326.85f,465.30f,326.85f},new int[]{14},new int[]{0,1,2,3,4,5,5,6,0,0,2,3,3,5,0}),
            new Plan(new float[]{479,274.95f,470.70f,276.45f,471.25f,279.50f,479.50f,278.05f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{472.30f,259.05f,466.90f,257.15f,462.50f,269.05f,465.55f,270.20f,468.70f,260.95f,471.20f,261.85f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{375.10f,255.35f,378.10f,256.45f,386.80f,233.25f,383.80f,232.05f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{333.90f,240.20f,336.55f,241.20f,345.10f,218.15f,342.30f,217.05f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{301.40f,201.65f,290.20f,197.55f,281.75f,221.05f,284.35f,222,291.80f,201.15f,300.40f,204.35f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{249.90f,209.35f,252.80f,210.40f,262.90f,183.15f,260,182.15f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{415.45f,77.85f,415.35f,75.25f,414.10f,75.25f,414,77.85f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{480,68.25f,475.70f,68.15f,475.70f,70.85f,480,70.85f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{326.20f,46.15f,321.70f,47.05f,320.10f,38.95f,320.05f,38.95f,325.25f,66.55f,322.30f,50.15f,326.80f,49.25f},new int[]{14},new int[]{1,2,3,3,4,5,1,6,0,1,3,5,6,1,5}),
            new Plan(new float[]{-64.50f,26.45f,-68.20f,25.05f,-69.70f,29.25f,-48.50f,36.45f,-49.70f,39.55f,-46.50f,40.65f,-39.60f,22.65f,-42.95f,21.40f,-47.40f,33.25f,-64.70f,26.95f},new int[]{20},new int[]{9,1,2,3,4,5,8,6,7,1,9,0,8,5,6,3,9,2,5,8,3,9,3,8}),
            new Plan(new float[]{19.30f,55.75f,15.50f,54.45f,14,58.55f,27.10f,62.85f,25.90f,65.95f,29.20f,67.05f,35.45f,50.55f,32,49.25f,28.20f,59.65f,19.10f,56.35f},new int[]{20},new int[]{9,1,2,3,4,5,8,6,7,1,9,0,8,5,6,3,9,2,5,8,3,9,3,8}),
            new Plan(new float[]{80.40f,67.25f,76.20f,65.70f,84.70f,114.85f,88.50f,114.25f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{111.30f,219.65f,113,221.75f,115.20f,220.05f,124.15f,231.15f,126.40f,229.25f,115.70f,216.15f},new int[]{12},new int[]{0,1,2,2,3,4,5,0,2,2,4,5}),
            new Plan(new float[]{62.30f,263.55f,63.90f,262.60f,65.70f,261.95f,59.90f,249.05f,56,250.95f},new int[]{10},new int[]{1,2,3,1,4,0,4,1,3}),
            new Plan(new float[]{-1.90f,303.45f,17.25f,326.35f,20.70f,323.45f,1.50f,300.55f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-38.20f,372.75f,-35.05f,370.15f,-54.20f,347.15f,-57.40f,349.85f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-128.35f,391.65f,-124.15f,390.90f,-126.90f,375.55f,-131,376.25f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-242.30f,385.75f,-245,389.25f,-231.10f,399.15f,-230.50f,398.95f,-228.80f,409.15f,-224.30f,408.35f,-226.30f,397.25f},new int[]{14},new int[]{0,1,2,3,4,5,3,0,2,3,5,6,0,3,6}),
            new Plan(new float[]{246.45f,93.05f,249.45f,88.55f,248.90f,88.05f,245.60f,92.45f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-414.05f,-3.90f,-419.25f,-3.10f,-418.65f,-0.10f,-416.65f,-0.50f,-415.05f,8.60f,-420.75f,9.65f,-412,8.10f},new int[]{14},new int[]{3,1,2,4,5,6,1,3,0,3,4,6,6,0,3}),
            new Plan(new float[]{-263.15f,43.65f,-394.45f,66.30f,-394.45f,66.35f},new int[]{6},new int[]{0,1,2}),
            new Plan(new float[]{-410.30f,68.95f,-411,65.15f,-419.05f,66.60f,-418.35f,70.30f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-400.50f,108.30f,-400.95f,105.15f,-412.05f,107.10f,-411.55f,110.20f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-335.45f,93.60f,-338.55f,94.15f,-334.55f,116.30f,-331.55f,115.80f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-236.40f,89.90f,-237.90f,88.25f,-252.65f,106,-250.85f,107.50f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-223.80f,46.60f,-222.65f,52.20f,-213.75f,44.20f,-217.10f,40.55f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-195.90f,21.50f,-192.60f,25.20f,-173.05f,7.65f,-176.40f,3.90f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{49.05f,-364.20f,47.05f,-366.50f,56.40f,-374.30f,53.65f,-377.55f,40.85f,-367.10f,42.75f,-364.80f,36.75f,-359.60f,36.95f,-357,37.85f,-356,35.10f,-353.65f,38.55f,-349.90f,46.75f,-356.70f,43.85f,-360.10f},new int[]{26},new int[]{1,2,3,1,4,5,8,6,7,8,9,10,8,11,12,5,0,1,4,1,3,12,6,8,11,8,10,0,5,12,6,12,5}),
            new Plan(new float[]{60.85f,-383.90f,63.85f,-380.55f,67.35f,-383.45f,64.65f,-386.95f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{97.55f,-455.85f,103.65f,-419.70f,82.95f,-402.60f,86,-399.05f,108.45f,-417.90f,101.65f,-456.40f},new int[]{12},new int[]{1,2,3,1,5,0,1,3,4,5,1,4}),
            new Plan(new float[]{94.35f,-473.90f,98.65f,-474.60f,95.50f,-492.70f,91.25f,-491.95f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-1.95f,-348.20f,-6.25f,-344.70f,7.10f,-328.80f,9.30f,-330.60f,-1.75f,-343.60f,0.25f,-345.40f},new int[]{12},new int[]{4,2,3,4,5,0,2,4,1,4,0,1}),
            new Plan(new float[]{-52.75f,-315.80f,-51.75f,-322.20f,-54.75f,-322.60f,-55.65f,-316.50f,-61.35f,-308.40f,-73.15f,-310.10f,-87.05f,-310.70f,-87.05f,-310.65f,-73.15f,-310.05f,-57.15f,-307.60f,-58.05f,-307.80f},new int[]{22},new int[]{3,1,2,5,6,7,4,9,10,1,3,0,5,7,8,10,0,3,4,5,8,10,3,4,9,4,8}),
            new Plan(new float[]{-76.25f,-325.20f,-79.15f,-325.70f,-79.65f,-323,-87.90f,-314.05f,-87.15f,-311.10f,-76.85f,-321.70f},new int[]{12},new int[]{0,1,2,5,3,4,2,5,0,3,5,2}),
            new Plan(new float[]{-130.95f,-326.70f,-133.85f,-325.80f,-127.45f,-304.50f,-136.45f,-301.20f,-136.45f,-301.15f,-122.45f,-306,-124.55f,-305.40f},new int[]{14},new int[]{6,1,2,2,3,4,4,5,6,1,6,0,2,4,6}),
            new Plan(new float[]{-161.15f,-307,-163.65f,-305.50f,-156.10f,-292.25f,-136.45f,-301.15f,-153.45f,-293.50f},new int[]{10},new int[]{0,1,2,2,3,4,4,0,2}),
            new Plan(new float[]{-228.35f,-318.90f,-218.75f,-299.60f,-218.95f,-299.10f,-216.25f,-298,-215.55f,-299.70f,-225.65f,-320.20f},new int[]{12},new int[]{1,2,3,1,4,5,5,0,1,4,1,3}),
            new Plan(new float[]{-316.45f,-259.90f,-321.85f,-263.20f,-333.95f,-243.70f,-331.65f,-242.30f,-321.15f,-259.10f,-320.45f,-259,-332.55f,-239.60f,-327.55f,-236.40f,-310.75f,-262.60f,-313.05f,-264.10f,-328.25f,-240.10f,-328.75f,-240.40f},new int[]{24},new int[]{4,2,3,10,8,9,2,4,1,8,10,7,5,1,4,11,7,10,1,5,0,7,11,6,11,0,5,5,6,11}),
            new Plan(new float[]{-197.95f,-243.60f,-204.95f,-246.50f,-199.65f,-259,-202.35f,-260.05f,-208.65f,-244.70f,-199.05f,-240.90f},new int[]{12},new int[]{1,2,3,1,5,0,1,3,4,5,1,4}),
            new Plan(new float[]{-175.25f,-226.20f,-180.05f,-228.20f,-172.15f,-247.80f,-174.75f,-248.85f,-183.85f,-226.50f,-176.35f,-223.40f},new int[]{12},new int[]{1,2,3,1,5,0,1,3,4,5,1,4}),
            new Plan(new float[]{-150.70f,-43.75f,-148.95f,-45.30f,-163.05f,-61.40f,-164.95f,-59.80f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-202.05f,-30.70f,-200.75f,-29.30f,-192.65f,-36.50f,-177.55f,-19.90f,-180.65f,-16.95f,-162.80f,-32.90f,-175.85f,-21.40f,-192.05f,-39.60f},new int[]{16},new int[]{0,1,2,6,4,5,7,0,2,4,6,3,6,7,2,2,3,6})
        };
        static readonly Plan[] Walls={
            new Plan(new float[]{61.71f,-270.09f,52.75f,-268.40f,54.62f,-258.06f,32.61f,-254.26f,34.71f,-242.18f,33.52f,-241.99f,32.01f,-239.83f,34.09f,-238.30f,35.36f,-238.49f,59.02f,-102.63f,80.71f,-106.44f,82.67f,-96.08f,91.71f,-97.65f,92.98f,-90.19f,151.69f,-100.38f,139.70f,-168.35f,136.13f,-191.46f,136.85f,-190.87f,138.77f,-193.60f,142.16f,-191.29f,145.51f,-195.88f,140.77f,-199.19f,138.51f,-196.19f,135.74f,-197.95f,134.67f,-196.51f,130.72f,-219.35f,127.97f,-238.09f,118.99f,-287.79f,60.40f,-277.51f},new int[]{58},new int[]{0,1,2,2,3,4,7,5,6,4,7,8,8,9,10,10,11,12,12,13,14,16,17,18,18,19,20,20,21,22,22,23,24,0,26,27,27,28,0,7,4,5,15,10,12,12,14,15,18,20,22,2,26,0,4,8,2,16,10,15,24,18,22,26,2,25,24,10,16,18,24,16,8,25,2,10,24,8,25,8,24}),
            new Plan(new float[]{36.15f,-233.95f,22.25f,-231.69f,31.51f,-178.98f,45.34f,-181.41f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{200.58f,-114.68f,295.69f,-131.04f,274.26f,-265.53f,269.58f,-264.35f,267.63f,-277.61f,162.78f,-257.73f,183.82f,-130.65f,197.07f,-132.60f},new int[]{16},new int[]{3,1,2,3,4,5,5,6,7,1,7,0,3,5,7,1,3,7})
        };
        static readonly float[] Rail=new float[]{663.35f,-161.63f,624.01f,-155.01f,608.82f,-152.76f,591.44f,-151.08f,574.09f,-150.09f,554.73f,-149.92f,499.15f,-150.55f,486.79f,-150.32f,477.03f,-149.94f,462.77f,-148.76f,449.41f,-147,311.80f,-123.33f,36.47f,-75.30f};
        static readonly float[] Bents=new float[]{658.42f,-160.80f,632.88f,-156.50f,607.27f,-152.61f,581.46f,-150.51f,555.58f,-149.93f,529.68f,-150.20f,503.78f,-150.50f,471.91f,-149.51f,452.13f,-147.36f,426.59f,-143.07f,401.06f,-138.68f,375.54f,-134.29f,350.01f,-129.90f,324.49f,-125.51f,298.97f,-121.09f,273.45f,-116.64f,247.94f,-112.19f,222.42f,-107.74f,196.91f,-103.29f,169.42f,-98.49f,143.91f,-94.04f,120.36f,-89.93f,94.85f,-85.48f,69.34f,-81.03f,41.85f,-76.24f};
    }
}
