using UnityEngine;

namespace ReCivil
{
    // Seattle–Tacoma. Coordinates are in metres east and north of the public
    // anchor. Survey data © OpenStreetMap contributors, ODbL. See docs/seattle.md.
    public sealed class TerminalKSEA : Form
    {
        public const double Lat=47.443,Lon=-122.301;
        const int Pearl=0xe6e8e6,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x36626a,Ice=0x88a4a7,Pane=0x354353,Night=0x283b47;
        const int Limestone=0xbcb9b2,Concrete=0xaaa79e,Apron=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalKSEA(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        // Return the starting vertex of the detached control tower.
        public static int Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var sea=new TerminalKSEA(target,origin,radians,detail);
            sea.Halls();
            sea.SkyBridge();
            sea.Satellites();
            sea.Arrivals();
            sea.Garage();
            sea.Transit();
            sea.Boarding();
            int first=target.V.Count;
            sea.Tower();
            return first;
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
            // The smaller mapped halls include the C joint and the remote
            // gate annex on D. The arrivals bridge and main hall rise separately.
            float[] height={11.96f,12.81f,12.11f,0,10.64f,9.93f,0,0,0,10.72f,10.54f};
            foreach(Plan shape in Base)Storey(shape,-3.82f,5.67f,Concrete,43,false,true);
            for(int i=0;i<height.Length;i++){
                if(height[i]==0)continue;
                Plan shape=Plans[i];
                float h=height[i];
                Cap(shape,5.63f,Shadow,43,true);
                if(high){
                    Storey(shape,5.63f,6.57f,Aluminium,41);
                    Storey(shape,6.57f,h-1.29f,i==1?Aqua:Pane,18,true);
                    Storey(shape,h-1.29f,h,i==1?Slate:Zinc,41);
                }else Storey(shape,5.63f,h,i==1?Aqua:Pane,18);
                Cap(shape,h,i==1?0xb8c0c1:0xa1a39f,40);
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
        // International arrivals aerial walkway. The cladding conceals the
        // main roof structure. White folded edges surround the continuous view band.
        static readonly float[] Cores={5,-462.90f,211.80f,-420.15f};
        static Vector3 Crossing(float x,float y,float side)
        {
            Vector3 a=At(Cores,0),b=At(Cores,2),axis=(b-a).normalized;
            return (a+b)*.5f+axis*x+Y(y)+Right(axis)*side;
        }
        static float HalfWidth(float s)=>5.79f-2.74f*Mathf.Pow(Mathf.Abs(s)/119,1.54f);
        void SkyBridge()
        {
            int n=high?78:20;
            const float bottom=25.96f;
            for(int i=0;i<n;i++){
                float x=-119+238f*i/n,z=-119+238f*(i+1)/n;
                float a=HalfWidth(x),b=HalfWidth(z);
                Vector3 l=Crossing(x,bottom,-a),r=Crossing(x,bottom,a);
                Vector3 p=Crossing(z,bottom,-b),q=Crossing(z,bottom,b);
                Quad(r,q,p,l,0xb8c2c8,41);
                foreach(int k in Both){
                    Vector3 g=k>0?q:l,t=k>0?r:p,d=Right(At(Cores,2)-At(Cores,0))*k;
                    Quad(g,t,t+Y(1.26f),g+Y(1.26f),Pearl,41);
                    Quad(g+Y(1.26f),t+Y(1.26f),t+Y(4.85f),g+Y(4.85f),0x32696f,18);
                    Quad(g+Y(4.85f),t+Y(4.85f),t+Y(6.21f),g+Y(6.21f),Pearl,41);
                    Quad(g+Y(6.21f),t+Y(6.21f),t+Y(7.54f)-d*.97f,g+Y(7.54f)-d*.97f,Zinc,40);
                    if(!high)continue;
                    Beam(g+Y(1.21f)+d*.047f,g+Y(4.96f)+d*.047f,.079f,Aluminium,41,4);
                    Beam(g+Y(6.25f),g+Y(7.57f)-d*.97f,.047f,Pearl,41,4);
                }
                Quad(Crossing(x,33.5f,-a+.97f),Crossing(z,33.5f,-b+.97f),
                    Crossing(z,33.5f,b-.97f),Crossing(x,33.5f,a-.97f),Pearl,40);
                if(high&&i%12==3){
                    Vector3 v=Crossing(x,33.49f,0);
                    Drum(10,.79f,.72f,33.46f,33.96f,Aluminium,41,v.x,v.z);
                }
            }
            foreach(int side in Both){
                float end=side*119;
                Vector3 o=Crossing(end,25.96f,0);
                Vector3 s=Right(At(Cores,2)-At(Cores,0))*(HalfWidth(end)*side);
                Quad(o-s,o+s,o+s+Y(7.54f),o-s+Y(7.54f),Zinc,41);
                Plan p=Plans[side>0?8:7];
                Storey(p,-3.34f,3.48f,Shadow,43);
                Layer(p,3.48f,35.05f,0xe5e5e1,41);
                if(high){
                    StoreyBand(p,34.88f,35.18f,Aluminium);
                    // Pale horizontal joints on the metal-panelled lift shaft.
                    for(int i=0;i<p.End[0];i+=2){
                        Vector3 g=At(p.Rim,i),f=At(p.Rim,i+2==p.End[0]?0:i+2);
                        if((g-f).sqrMagnitude<5)continue;
                        Vector3 outDir=-Right(f-g)*.045f;
                        for(int row=1;row<16;row++){
                            Vector3 u=g+outDir+Y(3.5f+1.97f*row),v=f+outDir+Y(3.5f+1.97f*row);
                            Quad(u,v,v+Y(.06f),u+Y(.06f),Zinc,41);
                        }
                        int bays=Mathf.CeilToInt((g-f).magnitude/4.3f);
                        for(int bay=1;bay<bays;bay++){
                            Vector3 joint=Vector3.Lerp(g,f,(float)bay/bays)+outDir;
                            Beam(joint+Y(3.49f),joint+Y(35.04f),.046f,Zinc,41,4);
                        }
                    }
                }
                float d=(At(Cores,2)-At(Cores,0)).magnitude*.5f;
                Vector3 foot=Crossing(side*(d-8.76f),0,0);
                Vector3 basePt=At(Cores,side>0?2:0);
                Girder(foot+Y(5.88f),basePt+Y(5.88f),8.88f,8.9f,Concrete,43);
                Girder(foot+Y(10.41f),basePt+Y(10.41f),8.55f,4.61f,Pane,18);
                Vector3 landing=Crossing(side*73.71f,15.82f,0);
                Vector3 entry=basePt+Y(15.82f);
                Girder(landing,entry,6.41f,4.13f,Aqua,18);
                Girder(landing+Y(.91f),entry+Y(.91f),6.89f,1.19f,Pearl,41);
                Girder(landing-Y(3.11f),entry-Y(3.11f),6.89f,1.24f,Pearl,41);
                if(high)for(int j=0;j<11;j++){
                    Vector3 post=Vector3.Lerp(landing,entry,j/11f);
                    foreach(int k in Both){
                        Vector3 v=post+Right(entry-landing)*k*3.22f;
                        Beam(v-Y(3.31f),v+Y(.16f),.072f,Zinc,41,4);
                    }
                }
                // Inclined escalator enclosures follow the inside legs of the V.
                Vector3 a=Crossing(side*(d-9.11f),6.21f,0),b=Crossing(side*43.1f,28.37f,0);
                Girder(a,b,7.62f,2.29f,Pearl,41);
                Girder(a+Y(2.81f),b+Y(2.81f),7.38f,2.91f,Aqua,18);
                Girder(a+Y(3.71f),b+Y(3.71f),7.71f,1.13f,Pearl,41);
                Vector3 r=Right(b-a);
                foreach(int k in Both){
                    Vector3 v=Crossing(side*(d-8.76f),3.86f,k*3.1f);
                    Vector3 e=Crossing(side*115,26.43f,k*2.85f);
                    Girder(v+Y(1.32f),e+Y(1.26f),.97f,1.81f,Pearl,41);
                    Beam(v,e,.094f,Seam,41,5);
                    if(!high)continue;
                    for(int j=0;j<17;j++){
                        Vector3 m=Vector3.Lerp(a,b,(j+.51f)/17)+r*k*3.72f;
                        Beam(m,m+Y(2.82f),.082f,Zinc,41,4);
                    }
                    Girder(a+r*3.53f*k,b+r*3.53f*k,.58f,2.49f,Pearl,41);
                }
            }
        }
        // The North Satellite is stepped in both plan and section. Two steel
        // roofs over the main lobby and the lower lounge terminate in exposed
        // glazed lunettes. Each arch uses the same measured station as its wall.
        const int Crown=0xe5e8e5;
        static readonly float[] MainFront={94,-149,-54,-1,-73,24,-82,48,-84,68,-82,89,-74,112,-55,141,43,236};
        static readonly float[] Dining={-143,-13,-158,2,-171,18,-181,36,-186,52,-188,67,-186,84,-181,99,-174,114,-159,135};
        static readonly float[] NorthWing={-201,696,-34,553};
        static readonly float[] SouthWing={-158,-481,-22,-449};
        static readonly float[] ASpine={-73,-40,69,-183,91,-206,206,-320,238,-350,241,-487};
        void Barrel(Vector3 centre,Vector3 along,float length,float half,float spring,float rise,float baseY)
        {
            Vector3 side=Right(along),a=centre-along*length*.5f,b=centre+along*length*.5f;
            Girder(a+Y(spring),b+Y(spring),half*2-.8f,spring-baseY,Aqua,18);
            if(high){
                int bays=Mathf.CeilToInt(length/5.1f);
                for(int j=0;j<=bays;j++){
                    Vector3 o=Vector3.Lerp(a,b,(float)j/bays);
                    foreach(int k in Both){
                        Vector3 v=o+side*k*(half-.36f);
                        Beam(v+Y(baseY),v+Y(spring+.08f),.098f,Zinc,41,5);
                    }
                }
            }
            int n=high?32:10;
            for(int i=0;i<n;i++){
                float s=2f*i/n-1,t=2f*(i+1)/n-1;
                Vector3 p=side*(s*half)+Y(spring+rise*(1-s*s)),q=side*(t*half)+Y(spring+rise*(1-t*t));
                Vector3 u=(Y(1)+side*(s*2*rise/half)).normalized,v=(Y(1)+side*(t*2*rise/half)).normalized;
                QuadNormal(a+p,b+p,b+q,a+q,u,v,Crown,40);
                foreach(int k in Both){
                    Vector3 end=k>0?b:a;
                    Triangle(end+Y(spring),end+(k>0?q:p),end+(k>0?p:q),Ice,18);
                    if(!high)continue;
                    Beam(end+p,end+q,.28f,Pearl,41,6);
                    if(i%2!=0||i==0)continue;
                    Vector3 pt=end+along*(k*.05f)+side*(s*half);
                    Beam(pt+Y(baseY),pt+Y(p.y),.106f,Aluminium,41,5);
                }
                if(high&&i%2==0)Beam(a+p,b+p,.064f,Zinc,41,4);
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
        void Satellites()
        {
            Vector3 n=Pt(-117.5f,624.5f),d=(At(NorthWing,2)-At(NorthWing,0)).normalized,s=Right(d);
            Course(NorthWing,52.3f,12.71f,16.18f,0x496a73,18);
            Course(NorthWing,54.6f,15.94f,16.97f,Pearl,41);
            Vector3 a=n-d*47,b=n+d*15;
            Girder(a+Y(25.36f),b+Y(25.36f),69,8.49f,0x869997,40);
            Girder(a+Y(25.89f),b+Y(25.89f),70,.85f,Pearl,41);
            // The high roof spans the building across its width. Its crest
            // rises above the lower roof that sweeps along the extension.
            Barrel(n-d*16,s,70.9f,20.8f,25.87f,5.42f,24.02f);
            Barrel(n+d*61,d,92,14.9f,17.42f,4.23f,16.51f);
            Vector3 lounge=n-d*77;
            Girder(lounge-d*26+Y(19.19f),lounge+d*22+Y(19.19f),41.73f,2.44f,Aqua,18);
            Girder(lounge-d*27+Y(20.11f),lounge+d*23+Y(20.11f),43.6f,.99f,Pearl,41);
            if(high){
                foreach(int k in Both){
                    Vector3 e=n+s*k*34.57f;
                    Girder(e-d*45+Y(23.76f),e+d*13+Y(23.76f),.26f,9.41f,0x41616b,18);
                    for(int j=0;j<=21;j++){
                        Vector3 v=e+d*(j*2.76f-45)+s*k*.16f;
                        Beam(v+Y(14.06f),v+Y(25.42f),.114f,Pearl,41,5);
                    }
                    for(int j=0;j<4;j++)Girder(e-d*45+Y(15.31f+2.51f*j),e+d*13+Y(15.31f+2.51f*j),.53f,.16f,Zinc,41);
                    Equipment(n+d*21+s*k*20.7f,n+d*91+s*k*20.7f,16.96f,6,4.25f);
                }
                StoreyBand(Plans[1],11.76f,12.89f,Pearl);
            }
            Course(SouthWing,31,12.09f,15.64f,Limestone,43);
            Course(SouthWing,32.1f,15.58f,16.23f,Zinc,41);
            Course(new float[]{-132,-476,-51,-456},19.1f,16.13f,19.48f,0x858988,40);
            Equipment(Pt(-131,-475),Pt(-53,-456),19.46f,9,6.44f);
            Equipment(Pt(-149,-487),Pt(-38,-461),16.21f,10,3.4f);
            // The great hall faces the ramp. Its bowed glass curtain is set
            // back from a fan of sloping silver roof leaves and radial seams.
            for(int i=0;i+2<Dining.Length;i+=2){
                Vector3 p=At(Dining,i),q=At(Dining,i+2),o=Pt(-95.3f,66);
                Vector3 u=Vector3.Lerp(p,o,.733f),v=Vector3.Lerp(q,o,.733f);
                Quad(p+Y(11.91f),q+Y(11.91f),q+Y(21.67f),p+Y(21.67f),0x395f67,18);
                Quad(p+Y(21.67f),q+Y(21.67f),q+Y(22.27f),p+Y(22.27f),Zinc,41);
                Quad(p+Y(22.27f),q+Y(22.27f),v+Y(15.87f),u+Y(15.87f),0xd9ddde,40);
                Quad(v+Y(11.88f),u+Y(11.88f),u+Y(15.87f),v+Y(15.87f),Seam,41);
                if(i==0)Quad(u+Y(11.92f),p+Y(11.92f),p+Y(22.27f),u+Y(15.87f),Aluminium,41);
                if(i==Dining.Length-4)Quad(q+Y(11.92f),v+Y(11.92f),v+Y(15.87f),q+Y(22.27f),Aluminium,41);
                if(!high)continue;
                Beam(p+Y(22.29f),u+Y(15.9f),.22f,Seam,41,5);
                for(int j=0;j<6;j++){
                    Vector3 a1=Vector3.Lerp(p,q,j/6f);
                    Beam(a1+Y(11.88f),a1+Y(21.93f),.13f,Zinc,41,5);
                }
                Girder(p+Y(16.33f),q+Y(16.33f),.58f,.31f,Aluminium,41);
            }
            Course(MainFront,29.4f,11.61f,19.71f,Pane,18);
            Course(MainFront,31.4f,19.46f,20.9f,Pearl,41);
            if(high)for(int k=0;k<MainFront.Length-2;k+=2){
                Vector3 start=At(MainFront,k),end=At(MainFront,k+2);
                Vector3 r1=Side(MainFront,k),r2=Side(MainFront,k+2);
                int nBays=Mathf.CeilToInt((end-start).magnitude/4.03f);
                foreach(int sign in Both){
                    Vector3 g=start+r1*(14.74f*sign),v=end+r2*(14.74f*sign);
                    for(int i=0;i<nBays;i++){
                        Vector3 leaf=Vector3.Lerp(g,v,(i+.5f)/nBays);
                        Beam(leaf+Y(11.88f),leaf+Y(19.68f),.133f,Aluminium,41,5);
                    }
                    Girder(g+Y(15.77f),v+Y(15.77f),.67f,.34f,Aluminium,41);
                }
            }
            Course(MainFront,7.9f,20.82f,21.76f,Ice,18,true,false,-3.4f);
            Course(ASpine,17,11.82f,13.89f,Zinc,40);
            Course(new float[]{-166,153,-81,65,-180,-48},12.4f,11.92f,14.57f,Aluminium,40);
            Course(new float[]{-213,213,-215,351},11.4f,11.86f,14.3f,Zinc,40);
            Course(new float[]{-211,-95,-211,-221},11.7f,11.85f,14.5f,Zinc,40);
            Course(new float[]{-57,170,125,356},24.7f,11.92f,15.79f,Pearl,40);
            Course(new float[]{-48,182,119,352},8.1f,15.71f,16.94f,Ice,18);
            // South office wing has strip glazing and a stepped, rounded end.
            Vector3 st=Pt(-18,-99),en=Pt(50,-168),ax=(en-st).normalized;
            for(int i=0;i<(high?5:1);i++){
                float lo=13.62f+3.64f*i,h=high?lo+3.64f:31.82f;
                Girder(st+ax*(i*1.25f)+Y(h),en-ax*(i*1.25f)+Y(h),21.89f-i*.5f,h-lo,Aqua,18);
                Girder(st+ax*(i*1.25f-.63f)+Y(h+.26f),en-ax*(i*1.25f-.63f)+Y(h+.26f),22.9f-i*.5f,1.76f,Pearl,41);
            }
            Equipment(st+ax*8,en-ax*8,32.08f,7,6.1f);
            Equipment(Pt(-211,-101),Pt(-211,-216),14.49f,10,5.1f);
            Equipment(Pt(-213,217),Pt(-214,345),14.28f,11,5.6f);
            Equipment(Pt(-32,110),Pt(38,184),11.94f,7,6.3f);
            Equipment(Pt(-104,34),Pt(-104,97),11.94f,6,5.95f);
        }
        // International Arrivals. Section lines run from the inward edge to
        // the street wall, widening substantially as the hall turns into A.
        // The entire baggage hall sits above a clear lower service level.
        static readonly float[] IafSections={
            102,-176,120,-154,20.21f, 129,-200,150,-177,20.89f,
            165,-235,191,-208,21.46f, 199,-269,228,-236.6f,22.62f,
            222,-287,271,-269,23.04f, 244,-309,294.5f,-287.6f,23.71f,
            252,-331,306,-308.6f,24.02f, 259.9f,-350,312.3f,-333,23.83f,
            259.5f,-375,312.1f,-370,22.71f, 259.3f,-416,311.1f,-424,20.56f};
        static Vector3 IafPoint(int k,float t)
        {
            return Vector3.LerpUnclamped(At(IafSections,k),At(IafSections,k+2),t)
                +Y(IafSections[k+4]+1.82f*Mathf.Sin(Mathf.PI*t)-3.07f*(1-t));
        }
        void Arrivals()
        {
            Plan p=Plans[3];
            Cap(p,6.31f,Shadow,43,true);
            Storey(p,6.29f,9.76f,Aluminium,40);
            Storey(p,9.76f,14.82f,0xaebec0,41);
            Cap(p,14.82f,Zinc,40);
            for(int i=0;i<Feet.Length;i+=2){
                Vector3 o=At(Feet,i);
                Beam(o-Y(3),o+Y(6.42f),.88f,Concrete,43,high?10:5);
                if(high)Drum(10,.94f,1.86f,5.11f,6.39f,Limestone,43,o.x,o.z);
            }
            int slices=high?16:6;
            for(int i=0;i<IafSections.Length-5;i+=5){
                for(int j=0;j<slices;j++){
                    float t=(float)j/slices,u=(float)(j+1)/slices;
                    Vector3 a=IafPoint(i,t),b=IafPoint(i+5,t),c=IafPoint(i+5,u),d=IafPoint(i,u);
                    Quad(a,d,c,b,Crown,40);
                    if(i==0)Quad(a-Y(a.y-14.72f),d-Y(d.y-14.72f),d,a,Ice,18);
                    if(i==IafSections.Length-10)Quad(c-Y(c.y-14.72f),b-Y(b.y-14.72f),b,c,Ice,18);
                    if(high&&j%5==1)Beam(a,b,.094f,Aluminium,41,4);
                }
                foreach(int sign in Both){
                    float s=sign>0?1:0;
                    Vector3 a=IafPoint(i,s),b=IafPoint(i+5,s);
                    Vector3 k=sign>0?a:b,g=sign>0?b:a;
                    Quad(k-Y(k.y-14.71f),g-Y(g.y-14.71f),g,k,0x43717a,18);
                    Girder(a+Y(.03f),b+Y(.03f),1.36f,.73f,Pearl,41);
                    if(!high||sign<0)continue;
                    Vector3 outDir=-Right(b-a);
                    int n=Mathf.CeilToInt((b-a).magnitude/2.49f);
                    for(int j=0;j<n;j++){
                        Vector3 point=Vector3.Lerp(a,b,(j+.5f)/n)+outDir*.19f;
                        float floor=10.41f+.64f*Mathf.Cos(.19f*point.z);
                        Beam(point-Y(point.y-floor),point-Y(.33f),j%4==0?.21f:.12f,Pearl,41,5);
                        if(j%4==0)Beam(point-Y(3.63f),point+outDir*1.62f-Y(.46f),.135f,Zinc,41,5);
                    }
                    Girder(a+outDir*1.06f,b+outDir*1.06f,1.49f,.47f,Pearl,41);
                }
            }
            // Close the walking route to both concourses at gallery level.
            Course(new float[]{-18,-459,-5,-461,11,-464},9.3f,7.59f,13.99f,Pane,18,true,true);
            Course(new float[]{-18,-459,-5,-461,11,-464},10.37f,13.79f,14.41f,Pearl,41);
            Course(new float[]{209,-417,231,-412,264,-412},9.8f,13.43f,18.47f,Aqua,18,true,true);
            Course(new float[]{209,-417,231,-412,264,-412},10.61f,18.33f,19.11f,Pearl,41);
            if(high)StoreyBand(p,9.4f,10.08f,Pearl);
        }
        void Walkway(float[] line,float w,float y)
        {
            Course(line,w,y-.88f,y+.19f,Concrete,43,false,true);
            Course(line,w-.24f,y+.18f,y+3.76f,0x356074,18);
            Course(line,w+.37f,y+3.68f,y+4.07f,Pearl,41);
            if(!high)return;
            for(int i=2;i<line.Length;i+=2){
                Vector3 a=At(line,i-2),b=At(line,i),q=Right(b-a)*(w*.5f-.09f);
                int n=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/4.33f));
                for(int j=0;j<n;j++)foreach(int k in Both){
                    Vector3 p=Vector3.Lerp(a,b,(j+.5f)/n)+q*k;
                    Beam(p+Y(y+.09f),p+Y(y+3.89f),.114f,Zinc,41,4);
                    Beam(p+Y(y+.09f),p+(b-a)/n*.48f+Y(y+3.89f),.069f,Aluminium,41,4);
                }
            }
        }
        void Garage()
        {
            Plan p=Aux[0];
            foreach(var part in Curtain)Storey(part,-3.61f,5.68f,Shadow,43);
            Cap(p,5.63f,Concrete,43,true);
            Storey(p,5.66f,23.17f,0x485257,43);
            Cap(p,23.17f,0x898e8f,43);
            // Eight open helical cores are actual holes in the parking deck.
            // Floor ribbons follow the stepped outer edge only. The inner
            // parapets descend in continuous turns around the central void.
            for(int j=0;j<p.End[0];j+=2){
                Vector3 a=At(p.Rim,j),b=At(p.Rim,j+2==p.End[0]?0:j+2),v=-Right(b-a);
                for(int level=2;level<=8;level+=high?1:3){
                    float y=2.89625f*level;
                    Vector3 r=v*.22f+Y(y),s=r-Y(level==8?.94f:.61f);
                    Quad(a+s,b+s,b+r,a+r,Limestone,43);
                    Quad(a+r,b+r,b+Y(y),a+Y(y),Concrete,43);
                }
                if(!high)continue;
                int steps=Mathf.FloorToInt((b-a).magnitude/7.94f);
                for(int k=0;k<steps;k++){
                    Vector3 col=Vector3.Lerp(a,b,(k+.5f)/steps)+v*.11f;
                    Beam(col+Y(5.64f),col+Y(23.16f),.31f,Concrete,43,5);
                }
            }
            if(high){
                for(int j=0;j<Wells.Length;j+=2){
                    Vector3 eye=At(Wells,j),prior=eye+Pt(6.71f,0)+Y(.5f);
                    for(int i=1;i<=132;i++){
                        float angle=i*(Mathf.PI/9)*(j<8?1:-1);
                        Vector3 pt=eye+Pt(6.71f*Mathf.Cos(angle),6.71f*Mathf.Sin(angle))+Y(.5f+22.74f*i/132);
                        Vector3 a=j<8?prior:pt,b=j<8?pt:prior;
                        Quad(a-Y(.68f),b-Y(.68f),b,a,Limestone,43);
                        prior=pt;
                    }
                }
                for(int i=0;i<Bays.Length;i+=4){
                    float x=Bays[i],z=Bays[i+1],l=Bays[i+2]-x;
                    Box(l,.218f,23.155f,23.225f,Limestone,42,x+l*.5f,z);
                    int bays=Mathf.FloorToInt(l/2.79f);
                    for(int j=1;j<bays;j++){
                        float u=x+l*j/bays;
                        Quad(V(u-.071f,23.228f,z-5.17f),V(u-.071f,23.228f,z+5.17f),
                            V(u+.071f,23.228f,z+5.17f),V(u+.071f,23.228f,z-5.17f),0xd3d2c6,42);
                        if(j%14!=5)continue;
                        Beam(V(u,23.13f,z),V(u,28.32f,z),.087f,Slate,41,6);
                        Box(.54f,2.31f,28.31f,28.58f,Aluminium,41,u,z);
                    }
                }
            }
            for(int i=0;i<Lifts.Length;i+=2){
                Vector3 lift=At(Lifts,i);
                Box(6.3f,8,23.09f,26.26f,Seam,40,lift.x,lift.z);
                Box(6.88f,8.64f,26.14f,26.69f,Pearl,41,lift.x,lift.z);
            }
            for(int i=0;i<Walks.Length;i+=4){
                Vector3 a=At(Walks,i),b=At(Walks,i+2),v=(b-a).normalized*.64f;
                Walkway(new float[]{a.x-v.x,a.z-v.z,b.x+v.x,b.z+v.z},6.58f,9.14f);
            }
        }
        static readonly float[] ToStation={238.29f,208.32f,286.93f,256.72f,307.71f,261.15f};
        static readonly float[] ToStreet={305.83f,300.19f,315.37f,300.64f,375.8f,303.9f,375.9f,299.6f};
        void Transit()
        {
            // Link's long elevated curve runs independently of the underground
            // passenger shuttle. Bents are moved along the track around roads.
            Course(Rail,16.49f,14.43f,15.75f,Concrete,43,true,true);
            foreach(int k in Both){
                Course(Rail,3.32f,12.99f,14.5f,Concrete,43,false,true,5.88f*k);
                Course(Rail,.49f,15.71f,16.68f,Limestone,43,true,false,8.11f*k);
                if(!high)continue;
                Course(Rail,3.67f,15.74f,15.88f,Apron,43,true,false,5.88f*k);
                foreach(int sign in Both)Course(Rail,.13f,15.84f,15.97f,Aluminium,41,true,false,5.88f*k+sign*.72f);
            }
            for(int i=0;i<Supports.Length;i+=2){
                Vector3 p=At(Supports,i);
                int j=i>0?i-2:2;
                Vector3 d=Right(At(Supports,j)-p);
                Beam(p-Y(3),p+Y(13.31f),1.29f,Concrete,43,high?10:5);
                Girder(p-d*7.31f+Y(13.31f),p+d*7.31f+Y(13.31f),2.48f,1.59f,Limestone,43);
                if(high)foreach(int sign in Both)Beam(p+Y(8.6f),p+d*sign*5.26f+Y(12.21f),.71f,Concrete,43,6);
            }
            Layer(Aux[2],12.54f,13.38f,Concrete,43);
            Cap(Aux[2],12.54f,Shadow,43,true);
            Walkway(ToStation,7.62f,9.1f);
            Walkway(ToStreet,5.27f,9.23f);
            Box(6.2f,7.84f,-3.4f,13.61f,Pane,18,375.94f,301.88f);
            Box(6.99f,8.5f,13.57f,14.09f,Pearl,41,375.94f,301.88f);
            Girder(V(375.3f,9.51f,305.2f),V(374.3f,1.09f,322.37f),4.5f,1.62f,Concrete,43);
            Vector3 a=Pt(310.63f,203.16f),b=Pt(304.96f,320.78f),d1=(b-a).normalized,r=Right(d1);
            Girder(a+Y(16.79f),b+Y(16.79f),7.95f,1.12f,Limestone,43);
            foreach(int k in Both){
                Vector3 e=r*k*3.78f;
                Girder(a+e+Y(16.82f),b+e+Y(16.82f),.34f,.14f,0xc4a662,42);
            }
            for(int i=0;i<=10;i++){
                Vector3 p=Vector3.Lerp(a,b,(i+.44f)/11);
                Beam(p+Y(16.76f),p+Y(22.08f),.36f,Seam,41,high?8:5);
                foreach(int sign in Both)Girder(p+Y(21.64f),p+r*(sign*7.19f)+Y(23.32f),.61f,.46f,Seam,41);
            }
            foreach(int sign in Both){
                Vector3 p=a+r*sign*9.71f,q=b+r*sign*9.71f;
                Vector3 left=sign<0?p:a,right=sign<0?a:p;
                Vector3 u=left+Y(sign<0?24.08f:21.86f),v=right+Y(sign<0?21.86f:24.08f);
                Vector3 step=b-a;
                Quad(u,u+step,v+step,v,Pearl,40);
                Quad(v-Y(.28f),v+step-Y(.28f),u+step-Y(.28f),u-Y(.28f),Aluminium,41);
                Girder(p+Y(24.21f),q+Y(24.21f),.58f,.65f,0x6495a4,41);
            }
        }
        void Tower()
        {
            // Cast concrete continues from a narrow shaft into a flared
            // shoulder with a recessed equipment band below the glazed cab.
            Plan basePlan=Aux[1];
            Storey(basePlan,-3.41f,3.52f,Concrete,43,false,true);
            Storey(basePlan,3.52f,5.58f,0x475b61,18,true);
            Layer(basePlan,5.58f,7.12f,Limestone,43);
            if(high)StoreyBand(basePlan,6.91f,7.37f,Aluminium);
            const float x=-27.91f,z=1414.33f;
            int n=high?20:10;
            Drum(n,5.78f,5.79f,6.96f,40.7f,0xb9b5ac,43,x,z,1.21f);
            Drum(n,5.79f,7.87f,40.7f,57.88f,0xc2bdb1,43,x,z,1.21f);
            Drum(n,7.87f,7.89f,57.88f,60.57f,Aqua,18,x,z,1.21f);
            Drum(n,7.89f,7.33f,60.57f,62.24f,Limestone,43,x,z,1.21f);
            Drum(n,7.33f,6.14f,62.24f,63.11f,Seam,41,x,z,1.21f);
            Drum(12,6.14f,7.36f,63.11f,67.19f,Night,18,x,z,1.21f);
            Drum(12,7.36f,7.18f,67.19f,68.61f,Pearl,41,x,z,1.21f);
            Drum(12,7.18f,6.73f,68.61f,69.19f,Aluminium,41,x,z,1.21f);
            Drum(10,3.82f,3.7f,69.19f,71.01f,Seam,41,x,z);
            if(!high)return;
            for(int i=0;i<12;i++){
                float t=i*Mathf.PI/6;
                Vector3 p=Pt(x,z),e=Pt(Mathf.Cos(t),1.21f*Mathf.Sin(t));
                Beam(p+e*6.14f+Y(63.08f),p+e*7.37f+Y(67.21f),.107f,Pearl,41,5);
                Beam(p+e*7.87f+Y(57.81f),p+e*7.88f+Y(60.67f),.24f,Limestone,43,5);
                Vector3 post=p+e*6.44f;
                Beam(post+Y(68.94f),post+Y(i%3==1?71.96f:70.31f),.088f,Seam,41,5);
                Beam(post+Y(70.21f),p+Pt(6.44f*Mathf.Cos(t+Mathf.PI/6),7.79f*Mathf.Sin(t+Mathf.PI/6))+Y(70.21f),.047f,Slate,41,4);
            }
            for(int i=0;i<11;i++){
                float h=11.68f+i*4.33f,rad=5.81f+Mathf.Max(0,h-40.7f)*.121f;
                Drum(n,rad,rad+.011f,h,h+.079f,0x908d84,43,x,z,1.21f);
            }
            Equipment(Pt(-61,1397),Pt(-32,1397),7.06f,3,4.71f);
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
            // Alternate jambs in the south gate survey meet the same heads.
            // Add the surveyed return only, avoiding duplicating the main stem.
            for(int j=0;j<Parallel.Length;j++){
                var path=Parallel[j];
                Vector3 a=At(path,path.Length-4),b=At(path,path.Length-2);
                float y=9.92f+j*.018f;
                if(j==3){
                    // w439929273 also has a full lateral gallery at S.
                    Vector3 q=At(path,2);
                    if(high)Girder(q+Y(y),a+Y(y),4.02f,3.86f,Aluminium,40);
                    else DistantSpan(q+Y(y),a+Y(y),4.02f,3.86f,false);
                }
                if(high)Girder(a+Y(y),b+Y(y),3.42f,3.86f,Seam,41);
                else DistantSpan(a+Y(y),b+Y(y),3.42f,3.86f,true);
            }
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
            if(east< -390||east>430||north< -659||north>1450)return false;
            foreach(var shape in Plans)if(shape.Has(east,north))return true;
            foreach(var shape in Aux)if(shape.Has(east,north))return true;
            for(int i=0;i<Walks.Length;i+=4){
                float x=Walks[i],z=Walks[i+1],u=Walks[i+2]-x,v=Walks[i+3]-z;
                float t=Mathf.Clamp01(((east-x)*u+(north-z)*v)/(u*u+v*v));
                if((east-x-u*t)*(east-x-u*t)+(north-z-v*t)*(north-z-v*t)<16)return true;
            }
            if(NearPath(ToStation,east,north,4.4f)||NearPath(ToStreet,east,north,4.4f))return true;
            if(NearPath(Rail,east,north,8.68f))return true;
            foreach(var p in Parallel)if(NearPath(p,east,north,1.91f))return true;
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
            new float[]{256.21f,-503.43f,256.21f,-506.39f,257.58f,-518.17f},
            new float[]{227.80f,-503.43f,227.80f,-506.29f,227.05f,-512.45f},
            new float[]{228.01f,-439.14f,225.07f,-439.11f,218.87f,-439.16f},
            new float[]{223.11f,-484.63f,222.70f,-487.48f,222.70f,-489.08f,217.59f,-489.11f,216.15f,-489.78f},
            new float[]{-53.73f,-83.57f,-55.77f,-85.62f,-57.42f,-90.80f},
            new float[]{-85.68f,-51.85f,-88.03f,-53.55f,-88.05f,-59.48f},
            new float[]{-74.64f,189.99f,-76.69f,192.06f,-77.49f,192.96f,-79.38f,196.15f},
            new float[]{-26.77f,237.40f,-28.80f,239.45f,-29.90f,240.15f,-33.97f,240.19f},
            new float[]{21.13f,284.85f,19.03f,286.97f,16.03f,289.77f,2.62f,277.81f},
            new float[]{37.22f,305.20f,36.11f,308.20f,35.71f,308.70f,30.18f,308.12f},
            new float[]{49.45f,318.16f,47.43f,320.20f,42.75f,324.26f},
            new float[]{97.86f,366.06f,95.79f,368.14f,90.35f,371.11f},
            new float[]{117.11f,389.54f,115.12f,391.55f,111.27f,393.78f},
            new float[]{121.05f,389.05f,123.11f,391.07f,127.80f,395.83f},
            new float[]{138.14f,371.73f,140.29f,373.86f,141.09f,374.76f,142.07f,377.87f},
            new float[]{148.34f,354.82f,150.29f,352.88f,154.91f,348.17f},
            new float[]{-227.41f,-231.03f,-228.64f,-233.94f,-228.64f,-234.94f,-231.70f,-239.15f},
            new float[]{-214.71f,-240.26f,-216.33f,-243.17f,-217.68f,-245.92f,-217.68f,-247.85f},
            new float[]{-198.47f,-231.73f,-195.61f,-233.44f,-194.31f,-233.34f,-192.58f,-237.59f},
            new float[]{-197.91f,-218.83f,-194.99f,-216.73f,-193.69f,-216.63f,-190.21f,-218.92f},
            new float[]{-227.31f,-218.63f,-230.20f,-216.47f,-231.50f,-216.47f,-236.05f,-218.29f},
            new float[]{-194.19f,-171.03f,-191.31f,-171.35f,-189.51f,-171.35f,-189.46f,-182.37f},
            new float[]{-221.71f,-171.73f,-224.63f,-172.99f,-225.33f,-172.99f,-230.19f,-175.54f},
            new float[]{-221.75f,-132.35f,-224.59f,-131.91f,-227.78f,-131.96f,-230.60f,-133.40f},
            new float[]{-221.55f,-118.41f,-224.46f,-117.03f,-230.54f,-109.50f},
            new float[]{-194.03f,-149.17f,-191.12f,-149.19f,-189.32f,-149.19f,-185.77f,-148.13f},
            new float[]{-193.73f,-107.93f,-193.27f,-105.01f,-193.27f,-103.71f,-189.45f,-103.77f,-188.29f,-103.58f},
            new float[]{-222.02f,-93.69f,-224.91f,-93.34f,-225.71f,-92.94f,-240.71f,-73.54f,-242.37f,-73.41f},
            new float[]{-214.94f,-86.86f,-216.96f,-84.84f,-233.83f,-67.47f,-241.74f,-62.14f},
            new float[]{-188.32f,-55.39f,-190.29f,-53.41f,-196.07f,-51.16f},
            new float[]{-152.37f,-20.38f,-153.56f,-17.45f,-154.76f,-16.45f,-159.35f,-15.77f},
            new float[]{-198.21f,370.52f,-196.63f,373.26f,-193.90f,376.61f},
            new float[]{-192.64f,346.24f,-189.75f,348.06f,-187.55f,348.16f,-183.91f,349.81f},
            new float[]{-192.71f,337.37f,-189.79f,335.54f,-187.89f,335.64f,-185.35f,334.98f},
            new float[]{-196.29f,304.02f,-195.78f,301.17f,-195.73f,293.53f},
            new float[]{-201.59f,208.60f,-199.62f,210.53f,-198.72f,211.73f,-201.24f,223.36f},
            new float[]{-225.74f,367.48f,-225.72f,370.41f,-225.60f,381.65f},
            new float[]{-224.30f,-212.35f,-227.28f,-212.34f,-245.28f,-212.34f,-259.95f,-217.83f},
            new float[]{-233.26f,367.55f,-233.24f,370.40f,-232.94f,390.10f,-241.24f,402,-241.06f,403.65f},
            new float[]{-100.31f,572.25f,-102.18f,570.06f,-101.16f,562.99f},
            new float[]{-63.23f,540.61f,-65.08f,538.44f,-65.68f,537.74f,-66.58f,532.54f},
            new float[]{-53.26f,534.77f,-51.07f,532.88f,-49.17f,531.28f,-44.57f,536.38f,-43.73f,535.58f},
            new float[]{-42.68f,547.02f,-40.46f,545.10f,-39.36f,544.20f,-34.95f,542.36f},
            new float[]{-29.25f,562.55f,-27.03f,560.63f,-19.38f,554.26f,-17.75f,554.41f},
            new float[]{-18.69f,574.77f,-16.47f,572.85f,-13.27f,570.25f,-11.40f,572.03f,-10.26f,573.21f},
            new float[]{-26.55f,583.62f,-24.68f,585.83f,-21.92f,589.03f,-21.30f,590.91f},
            new float[]{-73.92f,623.69f,-72.03f,625.92f,-66.51f,632.59f,-70.81f,642.62f},
            new float[]{-161.95f,617.50f,-163.87f,615.32f,-168.19f,610.37f,-166.78f,607.59f},
            new float[]{-176.84f,637.79f,-178.71f,635.60f,-181.40f,630.02f},
            new float[]{-206.87f,663.60f,-208.62f,661.57f,-212.96f,657.14f},
            new float[]{-216.29f,673.56f,-218.49f,675.43f,-224.27f,673.20f},
            new float[]{-205.76f,685.97f,-207.98f,687.85f,-211.46f,690.93f,-213.04f,690.78f},
            new float[]{-192.17f,701.65f,-195,704.04f,-200.55f,708.68f,-202.63f,710.07f},
            new float[]{-181.82f,713.93f,-184.13f,715.87f,-187.48f,721.09f},
            new float[]{-171.54f,706.82f,-169.68f,709.01f,-165.60f,713.68f},
            new float[]{-140.52f,680.51f,-138.63f,682.74f,-131.43f,690.84f,-133.13f,692.46f,-135.98f,700.48f},
            new float[]{-130.22f,671.78f,-128.32f,674.02f,-124.35f,678.78f},
            new float[]{-122.46f,582.82f,-124.36f,580.66f,-128.37f,576},
            new float[]{-63.88f,615.20f,-62,617.42f,-60.80f,618.82f,-57.49f,623.82f},
            new float[]{-53.78f,-480.87f,-53.12f,-483.68f,-50.40f,-495.52f},
            new float[]{-52.77f,-480.64f,-52.12f,-483.44f,-49.46f,-494.62f},
            new float[]{-109.82f,-493.89f,-109.19f,-496.61f,-106.45f,-507.62f},
            new float[]{-11.14f,-470.97f,-8.87f,-473.29f,-7.87f,-477.99f,-7.39f,-479.94f},
            new float[]{-43.13f,-430.31f,-43.82f,-427.50f,-47.52f,-411.61f},
            new float[]{-72.82f,-437,-73.47f,-434.23f,-76.87f,-418.26f},
            new float[]{-141.77f,-453.19f,-142.44f,-450.37f,-145.84f,-434.67f,-144.14f,-434.27f,-142.44f,-433.87f,-143.38f,-429.81f,-150.78f,-429.81f},
            new float[]{-167.78f,-459.30f,-170.80f,-459.06f,-186.60f,-462.56f,-188.60f,-463.06f,-198.97f,-453.68f,-213.32f,-448.71f},
            new float[]{-167.13f,-462.03f,-169.93f,-462.69f,-185.83f,-466.39f,-199.42f,-469.54f},
            new float[]{-157.61f,-502.32f,-160.41f,-502.98f,-175.51f,-506.68f,-177.71f,-507.28f,-196.41f,-505.18f,-221.01f,-510.92f,-222.84f,-515.86f},
            new float[]{-157.01f,-504.86f,-159.51f,-506.82f,-174.71f,-510.52f,-177.71f,-511.22f,-181.91f,-517.93f},
            new float[]{-167.59f,-460.09f,-170.40f,-460.75f,-174.37f,-461.65f},
            new float[]{-157.17f,-504.17f,-159.97f,-504.84f,-163.77f,-505.74f},
            new float[]{-15.71f,-451,-12.94f,-450.36f,3.36f,-446.26f},
            new float[]{205.89f,-328.51f,203.85f,-330.53f,198.43f,-335.59f,198.12f,-345.70f},
            new float[]{177.56f,-299.16f,175.52f,-301.16f,171.20f,-305.61f},
            new float[]{53.12f,-191.63f,48.18f,-196.47f,49.54f,-202.52f},
            new float[]{135.54f,-256.35f,133.51f,-258.46f,127.47f,-264.30f,124.55f,-266.50f},
            new float[]{106.30f,-226.69f,104.74f,-229.41f,100.35f,-233.79f},
            new float[]{17.52f,-163.62f,18.40f,-167.52f,12.57f,-173.15f,11.41f,-176.44f},
            new float[]{-11.48f,-136.95f,-14.31f,-134.08f,-20.35f,-139.98f,-22.78f,-145.82f},
            new float[]{145.97f,-266.97f,143.89f,-269.01f,139.46f,-273.35f}
        };
        static readonly float[][] Arms={
            new float[]{257.58f,-518.17f,260.61f,-544.39f},
            new float[]{227.05f,-512.45f,224.20f,-535.69f},
            new float[]{218.87f,-439.16f,217.52f,-439.18f,202.92f,-451.08f},
            new float[]{216.15f,-489.78f,193.49f,-500.21f},
            new float[]{-57.42f,-90.80f,-62.37f,-106.32f},
            new float[]{-88.05f,-59.48f,-88.13f,-77.25f},
            new float[]{-79.38f,196.15f,-86.89f,208.86f},
            new float[]{-33.97f,240.19f,-50.10f,240.35f},
            new float[]{2.62f,277.81f,-0.67f,274.87f,-22.63f,273.80f},
            new float[]{30.18f,308.12f,26.11f,307.70f,7.91f,303.70f},
            new float[]{42.75f,324.26f,27.63f,337.40f},
            new float[]{90.35f,371.11f,72.29f,380.94f},
            new float[]{111.27f,393.78f,99.72f,400.45f},
            new float[]{127.80f,395.83f,133.19f,401.31f,133.69f,420.01f},
            new float[]{142.07f,377.87f,146.09f,390.66f},
            new float[]{154.91f,348.17f,161.29f,341.68f,163.09f,343.38f,170.55f,356.18f},
            new float[]{-231.70f,-239.15f,-246.64f,-259.64f},
            new float[]{-217.68f,-247.85f,-217.68f,-262.82f},
            new float[]{-192.58f,-237.59f,-185.91f,-253.94f},
            new float[]{-190.21f,-218.92f,-176.49f,-227.93f},
            new float[]{-236.05f,-218.29f,-254.30f,-225.57f},
            new float[]{-189.46f,-182.37f,-189.41f,-191.15f,-172.05f,-194.16f},
            new float[]{-230.19f,-175.54f,-246.63f,-184.19f},
            new float[]{-230.60f,-133.40f,-254.08f,-145.46f},
            new float[]{-230.54f,-109.50f,-234.94f,-104.06f,-254.34f,-103.56f},
            new float[]{-185.77f,-148.13f,-169.92f,-143.39f},
            new float[]{-188.29f,-103.58f,-170.05f,-100.67f},
            new float[]{-242.37f,-73.41f,-268.27f,-71.41f},
            new float[]{-241.74f,-62.14f,-263.63f,-47.37f},
            new float[]{-196.07f,-51.16f,-219.09f,-42.21f},
            new float[]{-159.35f,-15.77f,-183.46f,-12.25f},
            new float[]{-193.90f,376.61f,-185.73f,386.66f},
            new float[]{-183.91f,349.81f,-164.75f,358.46f},
            new float[]{-185.35f,334.98f,-172.19f,331.54f},
            new float[]{-195.73f,293.53f,-195.68f,285.27f,-193.58f,285.27f,-178.05f,289.30f},
            new float[]{-201.24f,223.36f,-202.62f,229.73f,-190.68f,245.63f},
            new float[]{-225.60f,381.65f,-225.52f,390.01f,-221.34f,407.56f},
            new float[]{-259.95f,-217.83f,-262.38f,-218.74f,-286.18f,-218.54f},
            new float[]{-241.06f,403.65f,-238.23f,429.39f},
            new float[]{-101.16f,562.99f,-97.38f,536.86f},
            new float[]{-66.58f,532.54f,-70.28f,511.14f},
            new float[]{-43.73f,535.58f,-42.27f,534.18f,-47.37f,528.48f,-41.31f,512.89f},
            new float[]{-34.95f,542.36f,-13.06f,533.20f},
            new float[]{-17.75f,554.41f,7.72f,556.66f},
            new float[]{-10.26f,573.21f,7.60f,591.63f},
            new float[]{-21.30f,590.91f,-13.22f,615.33f},
            new float[]{-70.81f,642.62f,-81.21f,666.89f},
            new float[]{-166.78f,607.59f,-154.79f,584.07f},
            new float[]{-181.40f,630.02f,-191.81f,608.40f},
            new float[]{-212.96f,657.14f,-229.32f,640.47f},
            new float[]{-224.27f,673.20f,-245.39f,665.03f},
            new float[]{-213.04f,690.78f,-237.86f,688.43f},
            new float[]{-202.63f,710.07f,-224.55f,724.78f},
            new float[]{-187.48f,721.09f,-199.63f,739.97f},
            new float[]{-165.60f,713.68f,-164.45f,715.01f,-172.35f,738.01f},
            new float[]{-135.98f,700.48f,-144.83f,725.36f},
            new float[]{-124.35f,678.78f,-110.62f,695.22f},
            new float[]{-128.37f,576,-130.50f,573.53f,-126.70f,558.83f},
            new float[]{-57.49f,623.82f,-42.90f,645.82f},
            new float[]{-50.40f,-495.52f,-50.22f,-496.28f,-51.32f,-496.58f,-50.70f,-498.93f,-50.60f,-503.71f,-51.20f,-521.01f},
            new float[]{-49.46f,-494.62f,-49.12f,-496.04f,-44.33f,-498.75f,-27.73f,-508.85f},
            new float[]{-106.45f,-507.62f,-105.19f,-512.71f,-103.39f,-512.31f,-101.59f,-511.81f,-100.79f,-515.31f,-99.59f,-529.11f},
            new float[]{-7.39f,-479.94f,-7.22f,-480.64f,-13.12f,-482.34f,-12.36f,-484.42f,2.44f,-493.42f},
            new float[]{-47.52f,-411.61f,-49.12f,-412.01f,-49.73f,-409.35f,-54.03f,-400.35f,-60.03f,-376.55f},
            new float[]{-47.52f,-411.61f,-45.72f,-411.31f,-46.49f,-407.99f,-26.69f,-391.69f},
            new float[]{-76.87f,-418.26f,-84.77f,-394.06f},
            new float[]{-76.87f,-418.26f,-78.57f,-418.66f,-80.27f,-419.16f,-81.07f,-416.26f,-110.37f,-404.16f},
            new float[]{-150.78f,-429.81f,-177.18f,-429.81f},
            new float[]{-213.32f,-448.71f,-238.27f,-440.08f},
            new float[]{-199.42f,-469.54f,-205.25f,-470.89f,-223.05f,-480.89f},
            new float[]{-222.84f,-515.86f,-232.01f,-540.62f},
            new float[]{-181.91f,-517.93f,-185.31f,-523.37f,-174.81f,-540.37f},
            new float[]{-174.37f,-461.65f,-186.30f,-464.35f},
            new float[]{-163.77f,-505.74f,-175.17f,-508.44f},
            new float[]{3.36f,-446.26f,2.56f,-443.06f,3.79f,-417.29f},
            new float[]{3.36f,-446.26f,3.88f,-448.07f,4.52f,-450.26f,8.52f,-449.36f,31.13f,-435.34f},
            new float[]{198.12f,-345.70f,197.33f,-372.09f},
            new float[]{171.20f,-305.61f,170.14f,-306.70f,173.74f,-327.10f},
            new float[]{49.54f,-202.52f,53.98f,-222.27f},
            new float[]{124.55f,-266.50f,103.47f,-282.40f},
            new float[]{100.35f,-233.79f,98.92f,-235.22f,87.72f,-253.92f},
            new float[]{11.41f,-176.44f,2.67f,-201.35f},
            new float[]{-22.78f,-145.82f,-32.95f,-170.18f},
            new float[]{139.46f,-273.35f,138.15f,-274.64f,129.45f,-293.44f}
        };
        static readonly float[][] Parallel={
            new float[]{-53.12f,-483.68f,-50.22f,-496.28f,-51.32f,-496.58f,-54.20f,-483.93f},
            new float[]{-109.19f,-496.61f,-105.19f,-512.71f,-103.39f,-512.31f,-101.59f,-511.81f,-105.44f,-495.76f},
            new float[]{-109.19f,-496.61f,-105.19f,-512.71f,-103.39f,-512.31f,-107.26f,-496.17f},
            new float[]{-8.87f,-473.29f,-7.87f,-477.99f,-42.22f,-486.14f,-43.42f,-481.44f},
            new float[]{-43.82f,-427.50f,-47.52f,-411.61f,-49.12f,-412.01f,-45.50f,-427.89f},
            new float[]{-43.82f,-427.50f,-47.52f,-411.61f,-45.72f,-411.31f,-42.11f,-427.11f},
            new float[]{-142.44f,-450.37f,-145.84f,-434.67f,-144.14f,-434.27f,-142.44f,-433.87f,-138.78f,-449.52f},
            new float[]{-142.44f,-450.37f,-145.84f,-434.67f,-144.14f,-434.27f,-140.71f,-449.89f},
            new float[]{-12.94f,-450.36f,3.36f,-446.26f,3.88f,-448.07f,-12.42f,-452.27f},
            new float[]{-12.94f,-450.36f,3.36f,-446.26f,3.88f,-448.07f,4.52f,-450.26f,-11.88f,-454.26f}
        };
        static readonly Plan[] Plans={
            new Plan(new float[]{-248.71f,374.37f,-235.91f,374.17f,-236.01f,370.47f,-224.41f,370.37f,-224.41f,374.17f,-205.81f,374.07f,-205.71f,370.17f,-201.81f,370.17f,-201.91f,373.37f,-195.31f,373.47f,-195.31f,370.27f,-192.91f,370.07f,-193.11f,349.17f,-189.61f,348.97f,-189.91f,342.47f,-193.21f,342.47f,-193.21f,340.97f,-189.81f,340.97f,-189.81f,334.47f,-193.21f,334.47f,-193.41f,301.07f,-205.71f,301.27f,-205.81f,296.87f,-202.01f,296.87f,-202.61f,240.37f,-205.51f,240.37f,-205.41f,216.67f,-197.31f,208.37f,-188.51f,218.17f,-184.11f,213.77f,-168.61f,229.07f,-155.81f,225.87f,-155.61f,227.27f,-138.21f,223.57f,-142.31f,204.07f,-108.41f,169.07f,-102.31f,174.97f,-109.61f,182.57f,-93.61f,198.27f,-82.11f,186.67f,33.89f,301.57f,31.69f,303.77f,36.09f,308.17f,37.19f,309.17f,39.59f,306.97f,43.19f,310.67f,40.59f,313.47f,97.39f,369.67f,94.99f,371.77f,118.89f,395.37f,155.69f,358.07f,141.99f,344.37f,137.69f,348.47f,127.19f,338.07f,118.89f,346.57f,109.89f,337.77f,105.79f,341.87f,85.09f,321.37f,80.39f,325.97f,64.79f,309.87f,68.99f,305.67f,67.49f,304.27f,73.39f,298.37f,73.89f,299.17f,76.89f,295.07f,76.29f,294.37f,79.49f,290.07f,79.69f,290.47f,80.19f,289.87f,145.89f,334.27f,161.99f,317.87f,107.39f,276.37f,78.59f,253.67f,62.59f,243.07f,51.89f,257.07f,75.49f,285.77f,62.99f,298.47f,5.79f,238.87f,6.19f,237.07f,21.89f,252.87f,25.99f,248.87f,36.89f,259.37f,50.59f,245.17f,28.09f,222.87f,48.39f,202.17f,-47.51f,106.37f,-51.71f,99.37f,-54.51f,93.17f,-55.91f,89.57f,-58.51f,79.27f,-59.31f,68.67f,-58.41f,58.07f,-55.81f,47.77f,-51.61f,37.97f,-47.41f,31.27f,-41.81f,24.17f,1.39f,-20.43f,33.09f,-51.53f,75.39f,-95.63f,71.39f,-100.03f,80.79f,-109.63f,89.39f,-121.53f,97.19f,-135.93f,101.19f,-147.53f,102.79f,-154.03f,102.79f,-159.33f,99.49f,-165.73f,96.39f,-170.13f,94.09f,-172.23f,91.19f,-173.93f,93.99f,-177.23f,96.19f,-175.43f,122.89f,-202.03f,166.69f,-247.13f,167.89f,-245.93f,175.29f,-253.33f,173.99f,-254.53f,212.19f,-293.13f,221.69f,-283.73f,259.59f,-322.43f,249.69f,-332.73f,257.69f,-350.53f,260.09f,-350.63f,259.29f,-431.03f,279.09f,-431.33f,278.99f,-441.93f,274.79f,-442.03f,274.69f,-478.73f,260.79f,-478.73f,260.69f,-506.33f,224.69f,-506.33f,225.19f,-487.53f,220.19f,-487.53f,220.49f,-440.63f,225.09f,-440.63f,225.49f,-405.23f,230.39f,-403.73f,230.59f,-358.33f,232.59f,-358.23f,232.89f,-349.83f,227.09f,-344.23f,225.59f,-345.63f,109.09f,-227.43f,110.49f,-226.13f,104.89f,-220.33f,90.49f,-233.93f,-18.21f,-122.93f,-89.61f,-52.03f,-88.31f,-50.63f,-94.11f,-44.83f,-99.01f,-49.43f,-97.01f,-51.53f,-101.01f,-55.43f,-96.51f,-59.73f,-109.41f,-72.63f,-113.81f,-68.13f,-117.21f,-71.63f,-122.31f,-66.43f,-141.41f,-85.43f,-153.41f,-73.73f,-165.71f,-85.83f,-171.71f,-79.33f,-178.71f,-86.43f,-184.31f,-81.13f,-199.41f,-96.23f,-199.61f,-105.03f,-190.81f,-105.03f,-191.31f,-173.93f,-195.81f,-173.93f,-195.81f,-192.03f,-198.31f,-192.03f,-198.41f,-215.93f,-195.01f,-215.93f,-195.01f,-222.43f,-198.51f,-222.43f,-198.51f,-228.23f,-195.51f,-228.33f,-195.61f,-234.63f,-198.61f,-234.63f,-198.71f,-239.83f,-206.21f,-239.73f,-206.21f,-243.23f,-217.61f,-243.13f,-217.61f,-239.63f,-227.31f,-239.63f,-227.31f,-233.93f,-230.31f,-233.93f,-230.31f,-227.93f,-227.31f,-227.93f,-227.31f,-222.13f,-230.21f,-222.13f,-230.21f,-215.73f,-227.21f,-215.73f,-227.11f,-192.13f,-228.71f,-192.13f,-228.61f,-178.43f,-221.21f,-178.43f,-221.11f,-174.63f,-224.61f,-174.63f,-224.61f,-168.03f,-221.11f,-168.03f,-221.01f,-161.53f,-225.01f,-161.53f,-224.61f,-129.53f,-220.91f,-129.43f,-221.01f,-122.53f,-224.51f,-122.43f,-224.41f,-115.43f,-220.71f,-115.53f,-220.81f,-112.83f,-223.41f,-112.83f,-223.41f,-113.53f,-224.61f,-113.43f,-225.51f,-112.73f,-225.51f,-110.03f,-225.01f,-109.73f,-224.91f,-92.23f,-223.71f,-91.33f,-225.91f,-88.93f,-220.81f,-84.03f,-218.51f,-86.33f,-215.91f,-83.73f,-218.41f,-81.23f,-161.11f,-24.23f,-158.41f,-26.83f,-155.71f,-24.13f,-158.01f,-21.73f,-152.31f,-16.33f,-150.01f,-18.63f,-146.21f,-14.63f,-177.61f,16.57f,-172.51f,20.87f,-178.31f,27.77f,-183.71f,36.27f,-187.91f,45.57f,-190.71f,55.27f,-192.11f,65.27f,-192.11f,75.37f,-190.71f,85.37f,-187.91f,95.07f,-183.71f,104.27f,-178.31f,112.87f,-171.71f,120.57f,-174.91f,123.77f,-160.01f,138.77f,-212.61f,192.17f,-215.91f,189.07f,-225.71f,199.67f,-223.11f,202.17f,-225.41f,204.17f,-230.01f,204.27f,-230.01f,210.67f,-229.11f,210.67f,-229.21f,229.37f,-225.71f,229.37f,-225.71f,234.67f,-229.41f,234.77f,-229.31f,248.17f,-225.71f,248.27f,-225.71f,253.17f,-229.61f,253.27f,-229.51f,260.17f,-225.51f,260.27f,-225.41f,265.07f,-233.01f,265.27f,-232.81f,297.07f,-225.41f,297.07f,-225.31f,301.97f,-228.81f,302.07f,-228.91f,308.67f,-225.81f,308.67f,-225.71f,313.67f,-249.11f,314.07f},new int[]{546},new int[]{0,1,2,3,4,5,7,8,9,10,11,12,12,13,14,16,17,18,19,20,21,263,24,262,27,28,29,29,30,31,31,32,33,36,37,38,40,41,42,42,43,44,58,47,56,47,48,49,52,50,51,52,53,54,54,55,56,56,57,58,59,60,61,62,63,64,66,67,68,71,69,70,74,72,73,72,74,75,78,79,80,80,81,82,83,84,85,99,97,98,102,109,101,106,109,103,106,104,105,109,106,107,107,108,109,110,111,112,116,114,115,117,118,119,136,122,123,126,124,125,126,127,128,131,129,130,131,132,133,134,135,136,136,137,138,113,142,143,109,145,146,146,147,148,150,151,152,152,153,154,155,156,157,157,158,159,159,160,161,161,162,163,204,167,168,168,169,170,171,172,173,178,176,177,178,179,180,180,181,182,183,184,185,185,186,187,189,190,191,193,194,195,197,198,199,201,202,203,205,206,207,210,211,212,210,213,214,215,216,217,220,218,219,163,222,223,225,226,227,229,230,231,234,90,233,90,234,235,238,90,237,90,239,240,90,241,242,242,243,244,248,246,247,252,250,251,252,253,254,255,256,257,259,260,261,266,264,265,270,268,269,2,272,0,3,5,6,7,9,10,12,14,15,16,18,19,262,24,25,34,31,33,36,38,39,40,42,44,50,52,49,62,64,65,69,71,68,72,75,71,83,80,82,146,100,109,103,109,102,106,103,104,117,141,116,114,116,113,117,119,120,122,136,121,124,126,123,129,131,128,131,133,134,116,142,113,149,95,148,155,152,154,223,161,163,167,204,166,171,173,174,176,178,175,183,180,182,188,185,187,189,191,192,193,195,196,197,199,200,201,203,204,205,207,208,213,210,212,218,220,217,161,223,224,225,227,228,233,90,232,90,235,236,239,90,238,246,248,245,250,252,249,255,257,258,259,261,262,264,266,263,268,270,267,272,2,271,12,3,6,7,10,12,267,21,266,254,25,26,31,34,29,85,36,39,76,45,59,54,49,52,76,65,75,75,68,71,80,83,78,100,146,99,101,109,100,141,117,140,140,120,139,128,123,126,123,134,136,144,112,143,94,149,93,157,152,155,193,171,192,188,174,175,180,175,178,175,180,183,185,188,183,174,189,192,170,196,168,166,204,165,209,165,208,215,210,214,164,217,220,222,163,221,157,225,228,237,90,236,241,90,240,26,249,252,25,259,262,21,271,19,19,271,16,3,271,2,6,7,12,270,21,267,244,29,34,49,54,47,75,65,66,68,75,66,39,83,85,99,146,97,120,140,117,134,128,131,128,134,123,145,110,144,152,157,150,174,192,171,188,175,183,174,188,189,208,165,205,210,215,209,164,220,221,89,244,88,26,252,254,259,25,258,15,271,3,3,12,15,244,34,35,47,54,56,65,76,62,83,39,78,110,145,109,121,136,138,224,157,159,171,193,170,196,170,193,217,209,215,244,89,242,249,26,248,266,22,263,271,21,270,271,15,16,47,58,46,62,76,61,35,85,86,97,146,96,139,121,138,157,229,150,197,168,196,200,168,197,165,217,164,248,26,245,23,263,22,22,266,21,59,46,58,61,76,59,35,86,87,121,139,120,224,159,161,201,168,200,157,224,225,24,263,23,46,59,45,40,76,77,142,116,141,204,168,201,157,228,229,258,25,255,45,76,44,113,143,112,205,165,204,255,25,254,44,76,40,112,144,110,217,165,209,27,245,26,40,77,39,148,96,146,221,163,164,245,27,244,78,39,77,96,148,95,150,229,149,29,244,27,85,35,36,95,149,94,90,242,89,88,35,87,229,93,149,35,88,244,93,229,92,232,90,231,231,92,229,91,231,90,92,231,91}),
            new Plan(new float[]{-206.78f,689.26f,-208.68f,690.86f,-198.38f,702.76f,-196.38f,701.16f,-181.38f,718.96f,-126.18f,672.16f,-122.78f,675.86f,-114.48f,668.76f,-72.48f,633.06f,-75.78f,629.06f,-13.48f,576.36f,-54.28f,529.16f,-109.48f,576.26f,-113.58f,571.16f,-175.98f,625.96f,-172.18f,629.96f,-221.28f,672.16f},new int[]{34},new int[]{0,1,2,3,4,5,5,6,7,7,8,9,12,10,11,15,13,14,15,16,0,0,2,3,12,7,9,10,12,9,13,15,12,15,0,3,7,15,5,7,12,15,5,15,3}),
            new Plan(new float[]{-70.77f,-433.54f,-74.27f,-418.04f,-50.47f,-412.54f,-46.87f,-428.24f,-19.47f,-421.54f,-7.67f,-473.14f,-159.17f,-508.34f,-171.27f,-457.14f},new int[]{16},new int[]{0,1,2,3,4,5,0,6,7,0,2,3,0,5,6,5,0,3}),
            new Plan(new float[]{98.38f,-167.40f,103.18f,-172.20f,108.68f,-167,107.78f,-166.10f,119.68f,-154.10f,280.88f,-274.80f,290.08f,-282.50f,295.18f,-287.60f,301.48f,-296.70f,306.08f,-305.80f,309.28f,-314.10f,311.38f,-323.70f,312.38f,-333.20f,311.08f,-424.50f,295.08f,-424.40f,295.08f,-431.80f,302.28f,-431.90f,302.18f,-441.90f,278.98f,-441.90f,279.08f,-431.30f,259.28f,-431.10f,260.08f,-350.60f,257.68f,-350.50f,249.78f,-332.70f,259.58f,-322.40f,221.68f,-283.70f,217.18f,-288.20f,128.08f,-197.20f,122.88f,-202,98.18f,-177.50f,100.68f,-175,96.38f,-170.10f},new int[]{64},new int[]{2,3,4,24,5,6,24,7,8,24,10,11,24,11,12,12,13,14,15,16,17,15,18,19,19,20,21,21,22,23,25,26,27,30,28,29,1,31,0,27,4,5,24,8,9,21,14,19,18,15,17,21,23,24,28,30,27,31,1,30,4,27,2,10,24,9,14,15,19,7,24,6,27,30,1,14,21,12,2,27,1,24,12,21,5,25,27,5,24,25}),
            new Plan(new float[]{-10,-131.41f,90.50f,-233.91f,104.90f,-220.31f,110.50f,-226.11f,109.10f,-227.41f,230.40f,-350.51f,230.40f,-403.71f,225.50f,-405.21f,225.70f,-352.71f,202.60f,-329.31f,199.30f,-332.31f,172.70f,-305.41f,176.10f,-301.81f,133.50f,-258.41f,132.40f,-257.41f,128.90f,-260.81f,102.40f,-233.41f,105.60f,-230.31f,103.60f,-228.01f,90.40f,-240.81f,17.40f,-166.51f,13.40f,-170.21f,-17.60f,-138.91f},new int[]{46},new int[]{2,3,4,8,6,7,9,10,11,17,15,16,20,21,22,6,8,5,9,11,12,15,17,14,20,22,0,9,5,8,5,9,12,4,17,18,1,20,0,5,12,4,17,4,14,20,1,19,4,12,13,18,19,1,14,4,13,18,1,2,2,4,18}),
            new Plan(new float[]{-261.89f,408.64f,-261.39f,410.84f,-260.19f,412.64f,-258.19f,413.84f,-256.09f,414.24f,-253.79f,413.74f,-252.09f,412.44f,-250.69f,410.74f,-250.29f,408.54f,-250.29f,403.24f,-255.79f,403.34f,-256.09f,373.24f,-253.29f,373.24f,-253.29f,370.04f,-248.79f,369.94f,-249.09f,315.74f,-256.29f,315.84f,-256.29f,313.64f,-241.49f,313.54f,-241.59f,299.84f,-239.09f,299.84f,-238.99f,296.64f,-238.29f,296.64f,-238.29f,301.04f,-233.69f,301.04f,-233.69f,296.04f,-232.79f,296.04f,-232.89f,288.74f,-233.89f,288.74f,-234.19f,248.74f,-241.89f,248.74f,-241.89f,247.64f,-239.59f,247.64f,-239.69f,244.94f,-238.39f,242.04f,-238.39f,240.34f,-239.59f,237.44f,-242.49f,235.44f,-243.99f,235.24f,-247.49f,236.04f,-248.69f,237.24f,-249.89f,240.24f,-249.39f,243.34f,-248.29f,244.94f,-248.09f,278.14f,-246.09f,278.14f,-246.09f,309.14f,-262.99f,309.14f},new int[]{96},new int[]{3,1,2,6,3,4,4,5,6,6,7,8,8,9,10,11,12,13,13,14,15,19,20,21,22,23,24,25,26,27,45,29,30,31,32,33,43,34,35,38,36,37,40,38,39,42,38,41,38,42,43,30,44,45,1,10,0,10,3,6,6,8,10,16,13,15,22,24,25,25,27,28,41,38,40,43,36,38,34,43,33,1,3,10,13,16,11,28,22,25,29,45,28,36,43,35,44,30,43,11,0,10,22,28,21,33,43,31,0,11,47,28,45,21,31,43,30,47,11,16,21,45,19,47,16,17,46,19,45,46,47,17,19,46,18,46,17,18}),
            new Plan(new float[]{35.64f,-448.52f,74.84f,-440.52f,203.64f,-418.32f,225.44f,-414.02f,225.24f,-422.22f,166.74f,-435.22f,112.64f,-445.92f,47.74f,-457.52f,21.24f,-461.12f,-4.16f,-465.82f,-3.06f,-471.32f,-7.76f,-472.42f,-10.76f,-459.02f},new int[]{26},new int[]{5,1,2,2,3,4,1,5,6,0,8,12,9,10,11,7,0,1,5,2,4,9,11,12,7,1,6,8,9,12,0,7,8}),
            new Plan(new float[]{21.29f,-461.09f,22.79f,-468.99f,-2.71f,-473.69f,-4.21f,-465.89f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{222.58f,-406.50f,224.08f,-414.40f,203.58f,-418.30f,202.08f,-410.40f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-208.10f,187.37f,-171,150.17f,-177.80f,143.37f,-181,146.57f,-183.40f,144.17f,-196.40f,157.17f,-196,157.47f,-200.70f,162.17f,-198.30f,164.47f,-214.60f,180.87f},new int[]{20},new int[]{3,1,2,6,4,5,6,7,8,8,9,0,6,1,3,4,6,3,1,8,0,1,6,8}),
            new Plan(new float[]{-259.64f,107.81f,-258.74f,109.41f,-256.14f,111.31f,-254.24f,111.61f,-201.94f,163.41f,-196.04f,157.51f,-248.44f,105.71f,-249.14f,102.71f,-250.44f,101.41f,-253.74f,100.21f,-257.04f,100.81f,-258.34f,101.81f,-259.84f,104.71f},new int[]{26},new int[]{3,1,2,6,4,5,6,7,8,11,9,10,9,11,12,1,12,0,4,6,3,9,6,8,9,1,3,9,3,6,1,9,12})
        };
        static readonly Plan[] Aux={
            new Plan(new float[]{-18.50f,48.64f,-21.56f,53.03f,-23.49f,57.51f,-24.75f,61.96f,-25.38f,66.58f,-25.37f,71.28f,-24.71f,75.82f,-23.31f,80.35f,-21.37f,84.61f,-18.46f,88.98f,-15.02f,92.91f,107.78f,214.50f,156.11f,214.11f,236.75f,214.04f,254.58f,195.93f,256.83f,193.26f,258.23f,189.72f,258.63f,186.11f,258.11f,182.43f,256.90f,179.64f,254.93f,177.14f,252.07f,175.02f,248.83f,173.75f,245.25f,173.29f,241.25f,173.85f,238.44f,175.07f,235.94f,177.18f,227.60f,185.60f,200.41f,158.58f,208.49f,150.28f,210.83f,147.20f,212.10f,143.92f,212.59f,140.66f,211.95f,136.95f,210.68f,133.88f,208.48f,131.20f,205.80f,129.20f,202.83f,127.96f,199.11f,127.46f,195.48f,128,192.33f,129.40f,181.47f,140.01f,172.71f,131.28f,180.74f,123.37f,183.15f,120.12f,184.34f,117.08f,184.94f,113.20f,184.35f,110.14f,183.14f,107.07f,180.80f,103.97f,178.41f,102.05f,175.16f,100.71f,171.57f,100.19f,167.88f,100.73f,164.47f,102.39f,154.54f,112.69f,146,104.57f,145.88f,99.58f,157.36f,99.60f,160.86f,99.20f,163.80f,97.75f,166.30f,95.69f,168.44f,92.89f,169.80f,89.76f,170.30f,86.06f,169.82f,82.18f,168.56f,79.59f,166.61f,76.88f,164.25f,74.91f,161.23f,73.42f,157.12f,72.90f,145.49f,72.94f,145.38f,62.97f,156.95f,62.77f,160.52f,62.35f,163.64f,60.86f,166.31f,58.71f,167.76f,56.75f,168.95f,54.36f,169.96f,51.29f,170.22f,48.69f,169.72f,45.92f,168.48f,42.91f,166.71f,40.34f,164.06f,38.14f,160.73f,36.74f,157.18f,36.32f,145.09f,36.71f,145.11f,31.87f,153.67f,23.21f,162.11f,31.66f,165.01f,33.66f,167.97f,35.06f,171.43f,35.18f,174.74f,34.73f,177.74f,33.57f,180.12f,31.72f,183.32f,27.33f,184.21f,24.24f,184.55f,21.55f,183.96f,18.55f,183.26f,16.37f,180.47f,12.26f,172.07f,4.29f,180.70f,-4.93f,189.69f,4.24f,192.54f,6.02f,195.46f,7.07f,198.53f,7.37f,201.97f,6.92f,207.31f,4.06f,209.80f,0.88f,211.25f,-2.78f,211.62f,-6.16f,211.04f,-9.65f,209.92f,-12.53f,207.87f,-15.33f,198.97f,-23.64f,226.23f,-51.28f,234.97f,-42.62f,237.62f,-40.51f,240.88f,-39.24f,244.70f,-38.82f,248.50f,-39.80f,251.11f,-40.93f,253.35f,-42.67f,255.44f,-45.45f,256.67f,-48.71f,257.20f,-51.92f,256.58f,-55.93f,255.50f,-58.90f,253.42f,-61.54f,244.88f,-69.80f,289.85f,-114.76f,289.36f,-151.71f,177.97f,-151.51f,144.65f,-115.90f,138.01f,-110.22f,102.80f,-75.15f,-14.98f,44.61f,163,46.12f,163.79f,48.44f,163.76f,50.87f,162.88f,53.16f,161.28f,55,159.15f,56.19f,156.73f,56.58f,154.57f,56.19f,152.62f,55.16f,151.09f,53.57f,150.12f,51.59f,149.81f,49.42f,150.20f,47.25f,151.23f,45.31f,152.81f,43.78f,154.79f,42.81f,156.97f,42.51f,159.36f,42.97f,161.46f,44.22f,176.57f,17.80f,177.61f,19.71f,178.01f,21.86f,177.71f,24.02f,176.75f,25.98f,175.24f,27.54f,173.31f,28.55f,171.16f,28.91f,168.82f,28.52f,166.75f,27.35f,165.20f,25.56f,164.34f,23.35f,164.29f,20.98f,165.04f,18.73f,166.52f,16.87f,168.53f,15.61f,170.85f,15.12f,173.01f,15.39f,174.98f,16.31f,204.10f,-10.01f,205.08f,-8.04f,205.41f,-5.87f,205.05f,-3.69f,204.03f,-1.75f,202.45f,-0.22f,200.47f,0.75f,198.29f,1.05f,195.94f,0.58f,193.88f,-0.66f,192.36f,-2.51f,191.57f,-4.78f,191.59f,-7.18f,192.42f,-9.43f,193.97f,-11.26f,196.04f,-12.46f,198.40f,-12.89f,200.58f,-12.55f,202.54f,-11.56f,249.88f,-55.56f,250.71f,-53.31f,250.71f,-50.91f,249.90f,-48.65f,248.37f,-46.79f,246.30f,-45.57f,243.94f,-45.12f,241.77f,-45.45f,239.82f,-46.42f,238.26f,-47.96f,237.25f,-49.90f,236.90f,-52.06f,237.24f,-54.22f,238.23f,-56.16f,239.77f,-57.71f,241.73f,-58.70f,243.89f,-59.04f,246.25f,-58.61f,248.33f,-57.41f,162.96f,83.03f,163.79f,85.28f,163.80f,87.67f,163,89.93f,161.48f,91.78f,159.42f,93,157.06f,93.45f,154.90f,93.14f,152.96f,92.17f,151.40f,90.65f,150.40f,88.71f,150.04f,86.57f,150.37f,84.41f,151.35f,82.46f,152.88f,80.93f,154.82f,79.93f,156.97f,79.59f,159.33f,80,161.41f,81.19f,177.68f,109.85f,178.52f,112.10f,178.55f,114.51f,177.75f,116.78f,176.23f,118.65f,174.16f,119.88f,171.80f,120.32f,169.64f,120.02f,167.68f,119.06f,166.12f,117.53f,165.11f,115.61f,164.74f,113.46f,165.06f,111.31f,166.03f,109.35f,167.55f,107.79f,169.49f,106.79f,171.64f,106.44f,174.01f,106.84f,176.10f,108.01f,205.02f,136.48f,206.03f,138.45f,206.37f,140.64f,206.03f,142.82f,205.02f,144.79f,203.46f,146.35f,201.48f,147.34f,199.30f,147.69f,196.89f,147.26f,194.78f,146.02f,193.21f,144.15f,192.38f,141.85f,192.38f,139.42f,193.21f,137.11f,194.78f,135.25f,196.89f,134.02f,199.30f,133.59f,201.48f,133.92f,203.46f,134.92f,251.42f,182.99f,252.26f,185.31f,252.26f,187.75f,251.42f,190.07f,249.85f,191.96f,247.73f,193.19f,245.31f,193.63f,243.10f,193.29f,241.11f,192.29f,239.53f,190.72f,238.52f,188.73f,238.16f,186.53f,238.52f,184.33f,239.53f,182.34f,241.11f,180.77f,243.10f,179.77f,245.31f,179.42f,247.73f,179.87f,249.85f,181.10f},new int[]{280,318,356,394,432,470,508,546,584},new int[]{0,1,2,0,3,4,7,5,6,9,7,8,0,10,139,42,11,12,282,27,13,27,283,284,276,15,16,275,16,17,273,20,291,291,20,21,288,25,287,287,25,26,285,26,27,257,30,31,256,31,32,254,34,35,272,35,36,270,39,269,269,39,40,41,267,40,267,41,266,238,44,45,237,45,46,235,48,49,253,49,50,54,250,53,250,54,249,55,247,54,247,55,246,71,227,228,226,227,57,221,59,60,220,60,61,218,63,64,217,64,65,234,67,68,233,68,69,231,71,230,87,151,152,150,151,72,145,74,75,144,75,76,143,78,142,141,80,81,140,82,83,158,83,84,156,86,155,170,89,90,89,170,171,166,92,93,166,93,94,164,96,163,162,97,98,161,100,160,159,101,102,188,104,105,104,188,189,185,107,108,184,108,109,182,110,111,180,112,113,178,115,116,195,116,117,207,118,119,118,207,208,204,121,203,202,122,123,201,125,200,200,127,199,198,128,129,197,130,131,135,133,134,132,135,136,117,137,138,7,9,0,3,0,2,7,4,5,28,12,27,27,284,285,27,282,283,15,276,14,20,273,19,24,288,23,30,257,258,254,35,272,39,270,38,40,267,268,266,41,265,238,45,237,235,49,253,251,53,250,54,247,248,245,246,55,225,226,57,222,59,221,219,63,218,216,67,234,149,150,72,146,74,145,141,79,80,140,81,82,155,87,154,89,171,172,169,170,90,166,94,165,97,162,163,160,101,159,104,189,190,187,188,105,108,184,185,181,111,112,179,115,178,118,208,209,206,207,119,122,202,203,127,200,126,130,197,129,133,135,132,10,0,9,7,0,4,26,285,286,281,282,13,289,23,288,40,268,269,264,265,41,54,248,249,244,245,55,224,225,57,216,65,66,148,149,72,79,141,142,89,172,173,168,169,90,176,102,103,104,190,191,106,187,105,118,209,210,205,206,119,199,128,198,118,132,136,139,88,138,26,286,287,280,281,13,38,270,37,263,264,41,53,251,52,42,244,55,223,224,57,147,148,72,103,173,174,91,168,90,104,191,192,187,106,186,118,210,211,120,205,119,25,288,24,279,280,13,271,37,270,28,263,41,52,251,51,244,42,243,58,223,57,73,147,72,168,91,167,117,192,193,107,186,106,132,211,212,205,120,204,14,279,13,37,271,36,252,51,251,223,58,222,147,73,146,92,167,91,186,107,185,121,204,120,279,14,278,36,271,272,51,252,50,59,222,58,74,146,73,167,92,166,183,184,109,122,203,121,278,14,277,255,34,254,50,252,253,60,220,221,75,144,145,95,165,94,110,183,109,124,202,123,277,14,276,34,255,33,48,235,47,219,220,61,143,144,76,165,95,164,110,182,183,202,124,201,16,275,276,256,33,255,236,47,235,62,219,61,77,143,76,96,164,95,111,181,182,125,201,124,274,275,17,33,256,32,47,236,46,63,219,62,78,143,77,97,163,96,112,180,181,126,200,125,18,274,17,31,256,257,46,236,237,64,217,218,79,142,78,161,162,98,114,180,113,128,199,127,274,18,273,30,258,29,239,44,238,65,216,217,81,140,141,99,161,98,180,114,179,129,197,198,19,273,18,259,29,258,44,239,43,67,216,66,83,158,140,100,161,99,115,179,114,215,197,131,291,21,290,260,29,259,240,43,239,68,233,234,157,158,84,101,160,100,116,196,178,214,215,131,22,290,21,29,260,28,43,240,42,70,233,69,85,157,84,159,102,177,116,195,196,132,214,131,290,22,289,28,260,261,42,240,241,233,70,232,157,85,156,102,176,177,194,195,117,214,132,213,23,289,22,28,261,262,42,241,242,232,70,231,86,156,85,175,176,103,193,194,117,213,132,212,13,27,12,263,28,262,243,42,242,71,231,70,87,155,86,174,175,103,192,117,104,132,118,211,41,12,28,42,12,41,57,10,56,229,230,71,153,154,87,173,103,89,117,118,136,11,42,55,228,229,71,152,153,87,138,103,104,137,117,136,11,55,56,227,71,57,151,87,72,103,138,89,117,138,104,11,56,10,72,139,10,89,138,88,71,10,57,139,87,88,72,10,71,139,72,87}),
            new Plan(new float[]{-27.19f,1424.39f,-22.26f,1424.34f,-19.35f,1421.37f,-18.81f,1417.60f,-20.66f,1410.70f,-22.67f,1407.12f,-25.60f,1404.59f,-25.46f,1393.20f,-24.19f,1393.21f,-22.79f,1383.71f,-55.33f,1383.42f,-55.37f,1381.60f,-58.29f,1381.52f,-58.99f,1383.39f,-67.71f,1383.31f,-67.77f,1405.59f,-33.83f,1405.47f,-36.21f,1408.64f,-36.74f,1413.20f,-34.95f,1418.07f,-31.21f,1422.33f},new int[]{42},new int[]{0,1,2,20,3,4,16,5,6,7,8,9,10,11,12,13,14,15,5,17,18,4,19,20,3,0,2,18,4,5,7,9,10,10,12,13,10,15,16,4,18,19,3,20,0,16,7,10,15,10,13,5,16,17,7,16,6}),
            new Plan(new float[]{315.19f,305.12f,315.40f,300.65f,315.47f,299.26f,321.53f,172.40f,302.57f,171.50f,299.04f,245.31f,291.28f,252.90f,290.21f,253.96f,287.10f,256.88f,283.32f,260.32f,290.74f,269.13f,297.52f,277.32f,295.54f,318.83f,314.49f,319.73f},new int[]{28},new int[]{5,2,3,3,4,5,5,11,2,8,9,10,0,12,13,12,0,1,10,5,6,7,8,10,2,12,1,10,6,7,5,10,11,12,2,11})
        };
        static readonly Plan[] Base={
            new Plan(new float[]{-235.91f,374.17f,-236.01f,370.47f,-224.41f,370.37f,-224.41f,374.17f,-205.81f,374.07f,-205.71f,370.17f,-201.81f,370.17f,-201.91f,373.37f,-195.31f,373.47f,-195.31f,370.27f,-192.91f,370.07f,-193.11f,349.17f,-189.61f,348.97f,-189.91f,342.47f,-193.21f,342.47f,-193.21f,340.97f,-189.81f,340.97f,-189.81f,334.47f,-193.21f,334.47f,-193.41f,301.07f,-205.71f,301.27f,-205.81f,296.87f,-202.01f,296.87f,-202.61f,240.37f,-205.51f,240.37f,-205.41f,216.67f,-197.31f,208.37f,-188.51f,218.17f,-184.11f,213.77f,-168.61f,229.07f,-155.81f,225.87f,-155.61f,227.27f,-138.21f,223.57f,-142.31f,204.07f,-108.41f,169.07f,-102.31f,174.97f,-109.61f,182.57f,-93.61f,198.27f,-82.11f,186.67f,33.89f,301.57f,31.69f,303.77f,36.09f,308.17f,37.19f,309.17f,39.59f,306.97f,43.19f,310.67f,40.59f,313.47f,97.39f,369.67f,94.99f,371.77f,118.89f,395.37f,155.69f,358.07f,141.99f,344.37f,137.69f,348.47f,127.19f,338.07f,118.89f,346.57f,109.89f,337.77f,105.79f,341.87f,85.09f,321.37f,80.39f,325.97f,64.79f,309.87f,68.99f,305.67f,67.49f,304.27f,73.39f,298.37f,73.89f,299.17f,76.89f,295.07f,76.29f,294.37f,79.49f,290.07f,79.69f,290.47f,80.19f,289.87f,145.89f,334.27f,161.99f,317.87f,107.39f,276.37f,78.59f,253.67f,62.59f,243.07f,51.89f,257.07f,75.49f,285.77f,62.99f,298.47f,5.79f,238.87f,6.19f,237.07f,21.89f,252.87f,25.99f,248.87f,36.89f,259.37f,50.59f,245.17f,28.09f,222.87f,48.13f,202.43f,40.16f,194.33f,-5.51f,149.60f,-45.30f,110.98f,-50.85f,103.07f,-55.44f,93.89f,-58.77f,83.33f,-60.34f,72.35f,-60.02f,60.62f,-57.86f,49.74f,-54.22f,39.94f,-48.74f,30.29f,-43.03f,23.06f,0.26f,-21.63f,74.02f,-97.14f,71.39f,-100.03f,80.79f,-109.63f,89.39f,-121.53f,97.19f,-135.93f,101.19f,-147.53f,102.79f,-154.03f,102.79f,-159.33f,99.49f,-165.73f,96.39f,-170.13f,94.09f,-172.23f,91.19f,-173.93f,93.99f,-177.23f,96.19f,-175.43f,122.89f,-202.03f,166.69f,-247.13f,167.89f,-245.93f,175.29f,-253.33f,173.99f,-254.53f,212.19f,-293.13f,221.69f,-283.73f,259.59f,-322.43f,249.69f,-332.73f,257.69f,-350.53f,260.09f,-350.63f,259.29f,-431.03f,279.09f,-431.33f,278.99f,-441.93f,274.79f,-442.03f,274.69f,-478.73f,260.79f,-478.73f,260.69f,-506.33f,224.69f,-506.33f,225.19f,-487.53f,220.19f,-487.53f,220.49f,-440.63f,225.09f,-440.63f,225.49f,-405.23f,230.39f,-403.73f,230.59f,-358.33f,232.59f,-358.23f,232.89f,-349.83f,227.09f,-344.23f,225.59f,-345.63f,109.09f,-227.43f,110.49f,-226.13f,104.89f,-220.33f,90.49f,-233.93f,-18.21f,-122.93f,-89.61f,-52.03f,-88.31f,-50.63f,-94.11f,-44.83f,-99.01f,-49.43f,-97.01f,-51.53f,-101.01f,-55.43f,-96.51f,-59.73f,-109.41f,-72.63f,-113.81f,-68.13f,-117.21f,-71.63f,-122.31f,-66.43f,-141.41f,-85.43f,-153.41f,-73.73f,-165.71f,-85.83f,-171.71f,-79.33f,-178.71f,-86.43f,-184.31f,-81.13f,-199.41f,-96.23f,-199.61f,-105.03f,-190.81f,-105.03f,-191.31f,-173.93f,-195.81f,-173.93f,-195.81f,-192.03f,-198.31f,-192.03f,-198.41f,-215.93f,-195.01f,-215.93f,-195.01f,-222.43f,-198.51f,-222.43f,-198.51f,-228.23f,-195.51f,-228.33f,-195.61f,-234.63f,-198.61f,-234.63f,-198.71f,-239.83f,-206.21f,-239.73f,-206.21f,-243.23f,-217.61f,-243.13f,-217.61f,-239.63f,-227.31f,-239.63f,-227.31f,-233.93f,-230.31f,-233.93f,-230.31f,-227.93f,-227.31f,-227.93f,-227.31f,-222.13f,-230.21f,-222.13f,-230.21f,-215.73f,-227.21f,-215.73f,-227.11f,-192.13f,-228.71f,-192.13f,-228.61f,-178.43f,-221.21f,-178.43f,-221.11f,-174.63f,-224.61f,-174.63f,-224.61f,-168.03f,-221.11f,-168.03f,-221.01f,-161.53f,-225.01f,-161.53f,-224.61f,-129.53f,-220.91f,-129.43f,-221.01f,-122.53f,-224.51f,-122.43f,-224.41f,-115.43f,-220.71f,-115.53f,-220.81f,-112.83f,-223.41f,-112.83f,-223.41f,-113.53f,-224.61f,-113.43f,-225.51f,-112.73f,-225.51f,-110.03f,-225.01f,-109.73f,-224.91f,-92.23f,-223.71f,-91.33f,-225.91f,-88.93f,-220.81f,-84.03f,-218.51f,-86.33f,-215.91f,-83.73f,-218.41f,-81.23f,-161.11f,-24.23f,-158.41f,-26.83f,-155.71f,-24.13f,-158.01f,-21.73f,-152.31f,-16.33f,-150.01f,-18.63f,-146.21f,-14.63f,-177.61f,16.57f,-172.51f,20.87f,-178.31f,27.77f,-183.71f,36.27f,-187.91f,45.57f,-190.71f,55.27f,-192.11f,65.27f,-192.11f,75.37f,-190.71f,85.37f,-187.91f,95.07f,-183.71f,104.27f,-178.31f,112.87f,-171.71f,120.57f,-174.91f,123.77f,-160.01f,138.77f,-212.61f,192.17f,-215.91f,189.07f,-225.71f,199.67f,-223.11f,202.17f,-225.41f,204.17f,-230.01f,204.27f,-230.01f,210.67f,-229.11f,210.67f,-229.21f,229.37f,-225.71f,229.37f,-225.71f,234.67f,-229.41f,234.77f,-229.31f,248.17f,-225.71f,248.27f,-225.71f,253.17f,-229.61f,253.27f,-229.51f,260.17f,-225.51f,260.27f,-225.41f,265.07f,-233.01f,265.27f,-232.81f,297.07f,-225.41f,297.07f,-225.31f,301.97f,-228.81f,302.07f,-228.91f,308.67f,-225.81f,308.67f,-225.71f,313.67f,-249.11f,314.07f,-248.71f,374.37f},new int[]{546},new int[]{2,3,4,6,7,8,9,10,11,11,12,13,15,16,17,18,19,20,262,23,261,26,27,28,28,29,30,30,31,32,35,36,37,39,40,41,41,42,43,57,46,55,46,47,48,51,49,50,51,52,53,53,54,55,55,56,57,58,59,60,61,62,63,65,66,67,70,68,69,73,71,72,71,73,74,77,78,79,79,80,81,82,83,84,38,85,86,96,97,98,108,99,100,108,101,102,105,103,104,108,105,106,106,107,108,109,110,111,115,113,114,116,117,118,135,121,122,125,123,124,125,126,127,130,128,129,130,131,132,133,134,135,135,136,137,112,141,142,108,144,145,145,146,147,149,150,151,151,152,153,154,155,156,156,157,158,158,159,160,160,161,162,203,166,167,167,168,169,170,171,172,177,175,176,177,178,179,179,180,181,182,183,184,184,185,186,188,189,190,192,193,194,196,197,198,200,201,202,204,205,206,209,210,211,209,212,213,214,215,216,219,217,218,162,221,222,224,225,226,228,229,230,233,90,232,90,233,234,237,90,236,90,238,239,90,240,241,241,242,243,247,245,246,251,249,250,251,252,253,254,255,256,258,259,260,265,263,264,269,267,268,1,271,272,272,0,1,2,4,5,6,8,9,11,13,14,15,17,18,261,23,24,33,30,32,35,37,38,39,41,43,49,51,48,61,63,64,68,70,67,71,74,70,82,79,81,85,82,84,145,99,108,101,108,100,105,102,103,116,140,115,113,115,112,116,118,119,121,135,120,123,125,122,128,130,127,130,132,133,115,141,112,96,147,95,154,151,153,222,160,162,166,203,165,170,172,173,175,177,174,182,179,181,187,184,186,188,190,191,192,194,195,196,198,199,200,202,203,204,206,207,212,209,211,217,219,216,160,222,223,224,226,227,232,90,231,90,234,235,238,90,237,245,247,244,249,251,248,254,256,257,258,260,261,263,265,262,267,269,266,271,1,270,11,2,5,6,9,11,266,20,265,253,24,25,30,33,28,86,35,38,75,44,58,53,48,51,75,64,74,74,67,70,79,82,77,34,86,87,99,145,98,105,108,102,140,116,139,139,119,138,127,122,125,122,133,135,143,111,142,95,148,94,156,151,154,192,170,191,187,173,174,179,174,177,174,179,182,184,187,182,173,188,191,169,195,167,165,203,164,208,164,207,214,209,213,163,216,219,221,162,220,156,224,227,236,90,235,240,90,239,25,248,251,24,258,261,20,270,18,18,270,15,2,270,1,5,6,11,269,20,266,243,28,33,48,53,46,74,64,65,67,74,65,85,77,82,109,144,108,119,139,116,133,127,130,127,133,122,144,109,143,151,156,149,173,191,170,187,174,182,173,187,188,207,164,204,209,214,208,163,219,220,89,241,243,25,251,253,258,24,257,14,270,2,2,11,14,243,33,34,46,53,55,64,75,61,85,38,77,98,145,96,120,135,137,223,156,158,170,192,169,195,169,192,216,208,214,90,241,89,248,25,247,265,21,262,270,20,269,270,14,15,46,57,45,61,75,60,34,87,88,138,120,137,156,228,149,196,167,195,199,167,196,164,216,163,247,25,244,22,262,21,21,265,20,58,45,57,60,75,58,120,138,119,223,158,160,200,167,199,156,223,224,23,262,22,45,58,44,39,75,76,141,115,140,203,167,200,156,227,228,257,24,254,44,75,43,112,142,111,204,164,203,254,24,253,43,75,39,111,143,109,216,164,208,26,244,25,39,76,38,147,96,145,220,162,163,244,26,243,77,38,76,148,95,147,149,228,148,28,243,26,86,34,35,228,94,148,231,90,230,243,34,88,94,228,93,243,88,89,93,228,92,91,230,90,230,92,228,92,230,91}),
            new Plan(new float[]{-208.68f,690.86f,-198.38f,702.76f,-196.38f,701.16f,-181.38f,718.96f,-126.18f,672.16f,-122.78f,675.86f,-72.48f,633.06f,-75.78f,629.06f,-13.48f,576.36f,-54.28f,529.16f,-109.48f,576.26f,-113.58f,571.16f,-175.98f,625.96f,-172.18f,629.96f,-221.28f,672.16f,-206.78f,689.26f},new int[]{32},new int[]{15,1,2,2,3,4,7,5,6,10,8,9,13,11,12,13,14,15,1,15,0,5,7,4,8,10,7,11,13,10,13,15,2,13,4,7,7,10,13,4,13,2}),
            new Plan(new float[]{-74.27f,-418.04f,-50.47f,-412.54f,-46.87f,-428.24f,-19.47f,-421.54f,-7.67f,-473.14f,-159.17f,-508.34f,-171.27f,-457.14f,-70.77f,-433.54f},new int[]{16},new int[]{7,1,2,2,3,4,7,5,6,1,7,0,7,4,5,4,7,2}),
            new Plan(new float[]{90.50f,-233.91f,104.90f,-220.31f,110.50f,-226.11f,109.10f,-227.41f,230.40f,-350.51f,230.40f,-403.71f,225.50f,-405.21f,225.70f,-352.71f,202.60f,-329.31f,199.30f,-332.31f,172.70f,-305.41f,176.10f,-301.81f,133.50f,-258.41f,132.40f,-257.41f,128.90f,-260.81f,102.40f,-233.41f,105.60f,-230.31f,103.60f,-228.01f,90.40f,-240.81f,17.40f,-166.51f,13.40f,-170.21f,-17.60f,-138.91f,-10,-131.41f},new int[]{46},new int[]{1,2,3,7,5,6,8,9,10,16,14,15,19,20,21,5,7,4,8,10,11,14,16,13,19,21,22,8,4,7,4,8,11,3,16,17,0,19,22,4,11,3,16,3,13,19,0,18,3,11,12,17,18,0,13,3,12,17,0,1,1,3,17}),
            new Plan(new float[]{-261.39f,410.84f,-260.19f,412.64f,-258.19f,413.84f,-256.09f,414.24f,-253.79f,413.74f,-252.09f,412.44f,-250.69f,410.74f,-250.29f,408.54f,-250.29f,403.24f,-255.79f,403.34f,-256.09f,373.24f,-253.29f,373.24f,-253.29f,370.04f,-248.79f,369.94f,-249.09f,315.74f,-256.29f,315.84f,-256.29f,313.64f,-241.49f,313.54f,-241.59f,299.84f,-239.09f,299.84f,-238.99f,296.64f,-238.29f,296.64f,-238.29f,301.04f,-233.69f,301.04f,-233.69f,296.04f,-232.79f,296.04f,-232.89f,288.74f,-233.89f,288.74f,-234.19f,248.74f,-241.89f,248.74f,-241.89f,247.64f,-239.59f,247.64f,-239.69f,244.94f,-238.39f,242.04f,-238.39f,240.34f,-239.59f,237.44f,-242.49f,235.44f,-243.99f,235.24f,-247.49f,236.04f,-248.69f,237.24f,-249.89f,240.24f,-249.39f,243.34f,-248.29f,244.94f,-248.09f,278.14f,-246.09f,278.14f,-246.09f,309.14f,-262.99f,309.14f,-261.89f,408.64f},new int[]{96},new int[]{0,1,2,5,3,4,7,5,6,9,7,8,10,11,12,12,13,14,18,19,20,21,22,23,24,25,26,44,28,29,30,31,32,42,33,34,37,35,36,39,37,38,41,37,40,37,41,42,29,43,44,9,47,0,3,5,2,9,5,7,15,12,14,21,23,24,24,26,27,40,37,39,42,35,37,33,42,32,9,2,5,12,15,10,27,21,24,28,44,27,35,42,34,43,29,42,2,9,0,21,27,20,32,42,30,10,47,9,27,44,20,30,42,29,47,10,46,20,44,18,46,10,15,45,18,44,46,15,16,18,45,17,45,46,16,16,17,45}),
            new Plan(new float[]{-171,150.17f,-177.80f,143.37f,-181,146.57f,-183.40f,144.17f,-196.40f,157.17f,-196,157.47f,-200.70f,162.17f,-198.30f,164.47f,-214.60f,180.87f,-208.10f,187.37f},new int[]{20},new int[]{0,1,2,5,3,4,5,6,7,7,8,9,5,0,2,3,5,2,0,7,9,0,5,7}),
            new Plan(new float[]{-258.74f,109.41f,-256.14f,111.31f,-254.24f,111.61f,-201.94f,163.41f,-196.04f,157.51f,-248.44f,105.71f,-249.14f,102.71f,-250.44f,101.41f,-253.74f,100.21f,-257.04f,100.81f,-258.34f,101.81f,-259.84f,104.71f,-259.64f,107.81f},new int[]{26},new int[]{0,1,2,5,3,4,5,6,7,10,8,9,8,10,11,11,12,0,3,5,2,8,5,7,8,0,2,8,2,5,0,8,11})
        };
        static readonly Plan[] Curtain={
            new Plan(new float[]{-21.56f,53.03f,-23.49f,57.51f,-24.75f,61.96f,-25.38f,66.58f,-25.37f,71.28f,-24.71f,75.82f,-23.31f,80.35f,-21.37f,84.61f,-18.46f,88.98f,-15.02f,92.91f,107.78f,214.50f,116.16f,214.40f,116.39f,212.80f,117.66f,211.19f,119.56f,210.43f,121.58f,210.72f,123.19f,211.98f,124.94f,214.33f,137.53f,214.26f,137.91f,212.46f,139.27f,210.93f,141.22f,210.30f,143.22f,210.71f,144.74f,212.08f,145.39f,214.20f,235.09f,213.86f,236.75f,214.04f,254.58f,195.93f,256.83f,193.26f,258.23f,189.72f,258.63f,186.11f,258.11f,182.43f,256.90f,179.64f,254.93f,177.14f,252.07f,175.02f,248.83f,173.75f,245.25f,173.29f,241.25f,173.85f,238.44f,175.07f,235.94f,177.18f,227.60f,185.60f,200.41f,158.58f,208.49f,150.28f,210.83f,147.20f,212.10f,143.92f,212.59f,140.66f,211.95f,136.95f,210.68f,133.88f,208.48f,131.20f,205.80f,129.20f,202.83f,127.96f,199.11f,127.46f,195.48f,128,192.33f,129.40f,181.47f,140.01f,172.71f,131.28f,180.74f,123.37f,183.15f,120.12f,184.34f,117.08f,184.94f,113.20f,184.35f,110.14f,183.14f,107.07f,180.80f,103.97f,178.41f,102.05f,175.16f,100.71f,171.57f,100.19f,167.88f,100.73f,164.47f,102.39f,162.17f,104.52f,154.54f,112.69f,146,104.57f,145.88f,99.58f,157.36f,99.60f,160.86f,99.20f,163.80f,97.75f,166.30f,95.69f,168.44f,92.89f,169.80f,89.76f,170.30f,86.06f,169.82f,82.18f,168.56f,79.59f,166.61f,76.88f,164.25f,74.91f,161.23f,73.42f,157.12f,72.90f,145.49f,72.94f,145.38f,62.97f,156.95f,62.77f,160.52f,62.35f,163.64f,60.86f,166.31f,58.71f,167.76f,56.75f,168.95f,54.36f,169.96f,51.29f,170.22f,48.69f,169.72f,45.92f,168.48f,42.91f,166.71f,40.34f,164.06f,38.14f,160.73f,36.74f,157.18f,36.32f,145.09f,36.71f,145.11f,31.87f,153.67f,23.21f,162.11f,31.66f,165.01f,33.66f,167.97f,35.06f,171.43f,35.18f,174.74f,34.73f,177.74f,33.57f,180.12f,31.72f,183.32f,27.33f,184.21f,24.24f,184.55f,21.55f,183.96f,18.55f,183.26f,16.37f,180.47f,12.26f,172.07f,4.29f,180.70f,-4.93f,189.69f,4.24f,192.54f,6.02f,195.46f,7.07f,198.53f,7.37f,201.97f,6.92f,207.31f,4.06f,209.80f,0.88f,211.25f,-2.78f,211.62f,-6.16f,211.04f,-9.65f,209.92f,-12.53f,207.87f,-15.33f,198.97f,-23.64f,226.23f,-51.28f,234.97f,-42.62f,237.62f,-40.51f,240.88f,-39.24f,244.70f,-38.82f,248.50f,-39.80f,251.11f,-40.93f,253.35f,-42.67f,255.44f,-45.45f,256.67f,-48.71f,257.20f,-51.92f,256.58f,-55.93f,255.50f,-58.90f,253.42f,-61.54f,244.88f,-69.80f,289.85f,-114.76f,289.36f,-151.71f,181.96f,-151.52f,173.54f,-144.16f,138.19f,-104.83f,136.48f,-103.71f,134.44f,-103.61f,132.49f,-104.72f,102.80f,-75.15f,-14.98f,44.61f,-18.50f,48.64f,163.79f,48.44f,163.76f,50.87f,162.88f,53.16f,161.28f,55,159.15f,56.19f,156.73f,56.58f,154.57f,56.19f,152.62f,55.16f,151.09f,53.57f,150.12f,51.59f,149.81f,49.42f,150.20f,47.25f,151.23f,45.31f,152.81f,43.78f,154.79f,42.81f,156.97f,42.51f,159.36f,42.97f,161.46f,44.22f,163,46.12f,177.61f,19.71f,178.01f,21.86f,177.71f,24.02f,176.75f,25.98f,175.24f,27.54f,173.31f,28.55f,171.16f,28.91f,168.82f,28.52f,166.75f,27.35f,165.20f,25.56f,164.34f,23.35f,164.29f,20.98f,165.04f,18.73f,166.52f,16.87f,168.53f,15.61f,170.85f,15.12f,173.01f,15.39f,174.98f,16.31f,176.57f,17.80f,205.08f,-8.04f,205.41f,-5.87f,205.05f,-3.69f,204.03f,-1.75f,202.45f,-0.22f,200.47f,0.75f,198.29f,1.05f,195.94f,0.58f,193.88f,-0.66f,192.36f,-2.51f,191.57f,-4.78f,191.59f,-7.18f,192.42f,-9.43f,193.97f,-11.26f,196.04f,-12.46f,198.40f,-12.89f,200.58f,-12.55f,202.54f,-11.56f,204.10f,-10.01f,250.71f,-53.31f,250.71f,-50.91f,249.90f,-48.65f,248.37f,-46.79f,246.30f,-45.57f,243.94f,-45.12f,241.77f,-45.45f,239.82f,-46.42f,238.26f,-47.96f,237.25f,-49.90f,236.90f,-52.06f,237.24f,-54.22f,238.23f,-56.16f,239.77f,-57.71f,241.73f,-58.70f,243.89f,-59.04f,246.25f,-58.61f,248.33f,-57.41f,249.88f,-55.56f,163.79f,85.28f,163.80f,87.67f,163,89.93f,161.48f,91.78f,159.42f,93,157.06f,93.45f,154.90f,93.14f,152.96f,92.17f,151.40f,90.65f,150.40f,88.71f,150.04f,86.57f,150.37f,84.41f,151.35f,82.46f,152.88f,80.93f,154.82f,79.93f,156.97f,79.59f,159.33f,80,161.41f,81.19f,162.96f,83.03f,178.52f,112.10f,178.55f,114.51f,177.75f,116.78f,176.23f,118.65f,174.16f,119.88f,171.80f,120.32f,169.64f,120.02f,167.68f,119.06f,166.12f,117.53f,165.11f,115.61f,164.74f,113.46f,165.06f,111.31f,166.03f,109.35f,167.55f,107.79f,169.49f,106.79f,171.64f,106.44f,174.01f,106.84f,176.10f,108.01f,177.68f,109.85f,206.03f,138.45f,206.37f,140.64f,206.03f,142.82f,205.02f,144.79f,203.46f,146.35f,201.48f,147.34f,199.30f,147.69f,196.89f,147.26f,194.78f,146.02f,193.21f,144.15f,192.38f,141.85f,192.38f,139.42f,193.21f,137.11f,194.78f,135.25f,196.89f,134.02f,199.30f,133.59f,201.48f,133.92f,203.46f,134.92f,205.02f,136.48f,252.26f,185.31f,252.26f,187.75f,251.42f,190.07f,249.85f,191.96f,247.73f,193.19f,245.31f,193.63f,243.10f,193.29f,241.11f,192.29f,239.53f,190.72f,238.52f,188.73f,238.16f,186.53f,238.52f,184.33f,239.53f,182.34f,241.11f,180.77f,243.10f,179.77f,245.31f,179.42f,247.73f,179.87f,249.85f,181.10f,251.42f,182.99f},new int[]{316,354,392,430,468,506,544,582,620},new int[]{157,1,2,6,3,4,4,5,6,6,7,8,70,10,13,10,11,12,19,17,18,40,24,25,297,25,26,40,300,301,293,28,29,292,29,30,309,33,308,308,33,34,305,38,304,304,38,39,302,39,40,274,43,44,273,44,45,290,47,48,289,48,49,287,52,286,286,52,53,54,284,53,284,54,283,255,57,58,254,58,59,271,61,62,270,62,63,67,267,66,267,67,266,265,68,264,69,264,68,85,244,245,243,244,71,238,73,74,237,74,75,235,77,78,234,78,79,251,81,82,250,82,83,248,85,247,101,168,169,167,168,86,162,88,89,161,89,90,160,92,159,158,94,95,176,96,97,175,97,98,173,100,172,187,103,104,103,187,188,183,106,107,183,107,108,181,110,180,179,111,112,178,114,177,195,115,116,205,118,119,118,205,206,202,121,122,201,122,123,199,124,125,197,126,127,214,129,130,212,130,131,224,132,133,132,224,225,221,135,220,219,136,137,218,139,217,217,141,216,215,142,143,233,144,145,149,147,148,146,149,150,153,154,155,3,157,2,1,157,0,157,3,6,157,9,156,10,12,13,17,19,16,299,40,25,40,299,300,28,293,27,33,309,32,37,305,36,43,274,275,290,48,289,52,287,51,53,284,285,283,54,282,255,58,254,271,62,270,268,66,267,266,68,265,264,69,263,242,243,71,239,73,238,236,77,235,252,81,251,166,167,86,163,88,162,158,93,94,176,95,96,172,101,171,103,188,189,186,187,104,183,108,182,111,179,180,177,115,195,118,206,207,204,205,119,122,201,202,198,125,126,196,129,214,132,225,226,223,224,133,136,219,220,141,217,140,144,233,143,149,146,147,152,153,155,8,157,6,9,157,8,70,13,14,20,16,19,40,301,302,25,298,299,306,36,305,53,285,286,281,282,54,68,266,67,263,69,262,241,242,71,252,79,80,165,166,86,93,158,159,103,189,190,185,186,104,193,116,117,118,207,208,120,204,119,132,226,227,222,223,133,216,142,215,132,150,151,101,156,86,70,9,10,16,20,15,24,40,23,25,297,298,51,287,50,280,281,54,66,268,65,261,262,69,240,241,71,164,165,86,117,190,191,105,185,104,118,208,209,204,120,203,132,227,228,134,222,133,150,132,146,86,9,85,21,15,20,39,302,303,296,297,26,288,50,287,41,280,54,65,268,64,55,261,69,72,240,71,87,164,86,185,105,184,131,209,210,121,203,120,146,228,229,222,134,221,55,14,15,55,15,21,41,23,40,27,296,26,50,288,49,269,64,268,261,55,260,240,72,239,164,87,163,106,184,105,203,121,202,135,221,134,9,70,71,296,27,295,49,288,289,64,269,63,73,239,72,88,163,87,184,106,183,200,201,123,136,220,135,295,27,294,272,47,290,63,269,270,74,237,238,89,161,162,109,182,108,124,200,123,138,219,137,294,27,293,47,272,46,61,271,60,236,237,75,160,161,90,182,109,181,124,199,200,219,138,218,29,292,293,273,46,272,253,60,271,76,236,75,91,160,90,110,181,109,125,198,199,139,218,138,291,292,30,46,273,45,60,253,59,77,236,76,92,160,91,111,180,110,126,197,198,140,217,139,31,291,30,44,273,274,59,253,254,78,234,235,93,159,92,178,179,112,128,197,127,142,216,141,291,31,309,43,275,42,256,57,255,79,252,234,95,176,158,113,178,112,197,128,196,143,233,215,32,309,31,276,42,275,57,256,56,81,252,80,97,175,176,114,178,113,129,196,128,232,233,145,308,34,307,277,42,276,257,56,256,82,250,251,174,175,98,115,177,114,130,213,214,231,232,145,35,307,34,42,277,41,56,257,55,84,250,83,99,174,98,195,116,194,130,212,213,146,231,145,307,35,306,41,277,278,55,257,258,250,84,249,174,99,173,116,193,194,211,212,131,231,146,230,36,306,35,41,278,279,55,258,259,249,84,248,100,173,99,192,193,117,210,211,131,230,146,229,38,305,37,280,41,279,260,55,259,85,248,84,101,172,100,191,192,117,209,131,118,146,132,228,39,303,304,22,54,21,14,69,70,246,247,85,170,171,101,190,117,103,131,132,151,23,41,22,245,246,85,169,170,101,155,131,152,152,131,151,54,22,41,244,85,71,168,101,86,131,155,118,21,54,55,103,155,102,118,155,117,14,55,69,117,155,103,9,71,85,156,102,155,9,86,156,102,156,101})
        };
        static readonly float[] Wells=new float[]{156.84f,49.54f,171.12f,22.01f,198.45f,-5.92f,243.85f,-52.08f,156.96f,86.52f,171.68f,113.38f,199.33f,140.64f,245.26f,186.53f};
        static readonly float[] Walks=new float[]{44.37f,198.11f,67.53f,174.52f,21.13f,128.50f,-1.68f,152.27f,-21.37f,84.61f,-51.74f,99.39f,-51.62f,37.95f,-21.56f,53.03f,19.78f,9.33f,-3.60f,-15.07f,77.70f,-106.24f,102.80f,-75.15f};
        static readonly float[] Bays=new float[]{174.90f,-143,285.88f,0,158.58f,-125.70f,286.11f,0,141.42f,-108.40f,278.39f,0,123.92f,-91.10f,261.09f,0,106.55f,-73.80f,243.79f,0,89.53f,-56.50f,234.36f,0,72.52f,-39.20f,209.26f,0,55.52f,-21.90f,195.83f,0,38.52f,-4.60f,175.46f,0,21.51f,12.70f,166.40f,0,4.47f,30,142.03f,0,-12.55f,47.30f,146.53f,0,-21.48f,64.60f,141.79f,0,-18.64f,81.90f,147.60f,0,-3.50f,99.20f,142.30f,0,14.08f,116.50f,161.63f,0,31.59f,133.80f,170.15f,0,49.03f,151.10f,197.93f,0,66.47f,168.40f,205.19f,0,83.90f,185.70f,222.60f,0,101.32f,203,242.53f,0};
        static readonly float[] Lifts=new float[]{168.58f,-125.70f,133.92f,-91.10f,99.53f,-56.50f,65.52f,-21.90f,31.51f,12.70f,-2.55f,47.30f,-8.64f,81.90f,24.08f,116.50f,59.03f,151.10f,93.90f,185.70f};
        static readonly float[] Rail=new float[]{300.58f,-589.85f,311.98f,-543.33f,316.92f,-519.84f,322.09f,-490.46f,324.35f,-472.70f,326.41f,-448.88f,327.36f,-430.95f,327.78f,-407.08f,322.93f,-131.18f,320.10f,-5.32f,317.08f,72.56f,304.74f,324.26f,302.64f,366.21f,299.70f,408.14f,297.53f,450.08f,296.77f,492.05f,296.48f,552.05f,297.13f,600.03f,296.63f,623.98f,295.79f,635.85f,294.44f,647.62f,292.31f,659.32f,289.50f,670.82f,285.99f,682.14f,279.52f,698.59f,274.38f,709.26f,268.62f,719.61f,262.21f,729.63f,255.16f,739.27f,243.63f,752.73f,231.16f,765.57f,187.77f,806.92f};
        static readonly float[] Supports=new float[]{302.01f,-584.02f,308.67f,-556.83f,314.89f,-529.53f,320.06f,-502.02f,324.14f,-474.32f,326.54f,-446.43f,327.58f,-418.45f,327.49f,-390.46f,326.99f,-362.46f,326.50f,-334.47f,326.01f,-306.47f,325.55f,-280.47f,325.03f,-250.48f,324.04f,-194.49f,323.69f,-174.49f,323.06f,-138.50f,322.73f,-122.50f,321.84f,-82.51f,321.21f,-54.52f,320.67f,-30.52f,319.84f,1.47f,318.75f,29.44f,317.67f,57.42f,316.45f,85.40f,315.08f,113.36f,313.71f,141.33f,312.34f,169.30f,310.97f,197.26f,309.60f,225.23f,308.23f,253.20f,306.86f,281.16f,305.48f,309.13f,304.10f,337.09f,302.70f,365.06f,301.04f,389,297.59f,448.90f,297.04f,476.89f,296.71f,504.89f,296.57f,532.89f,296.60f,560.89f,296.98f,588.89f,296.78f,616.88f,294.76f,644.79f,289.08f,672.18f,279.55f,698.49f,266.35f,723.15f,249.72f,745.63f,230.62f,766.08f,210.35f,785.40f,190.08f,804.72f};
        static readonly float[] Feet=new float[]{267.20f,-422,284,-422,267.20f,-404.70f,284,-404.70f,300.80f,-404.70f,267.20f,-387.40f,284,-387.40f,300.80f,-387.40f,267.20f,-370.10f,284,-370.10f,300.80f,-370.10f,267.20f,-352.80f,284,-352.80f,300.80f,-352.80f,267.20f,-335.50f,284,-335.50f,300.80f,-335.50f,267.20f,-318.20f,284,-318.20f,300.80f,-318.20f,250.40f,-300.90f,267.20f,-300.90f,284,-300.90f,233.60f,-283.60f,250.40f,-283.60f,267.20f,-283.60f,284,-283.60f,216.80f,-266.30f,233.60f,-266.30f,250.40f,-266.30f,200,-249,216.80f,-249,233.60f,-249,183.20f,-231.70f,200,-231.70f,216.80f,-231.70f,166.40f,-214.40f,183.20f,-214.40f,149.60f,-197.10f,166.40f,-197.10f,116,-179.80f,132.80f,-179.80f};
    }
}
