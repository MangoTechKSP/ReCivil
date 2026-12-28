using UnityEngine;

namespace ReCivil
{
    // Dallas Fort Worth. Coordinates are in metres east and north of the public
    // anchor. Survey data © OpenStreetMap contributors, ODbL. See docs/dallas.md.
    public sealed class TerminalKDFW : Form
    {
        public const double Lat=32.8975,Lon=-97.0404;
        const int Pearl=0xe6e8e6,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x486678,Ice=0x88a4a7,Pane=0x354353,Night=0x283b47;
        const int Limestone=0xbcb9b2,Concrete=0xaaa79e,Apron=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalKDFW(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var dfw=new TerminalKDFW(target,origin,radians,detail);
            dfw.Halls();
            dfw.Crescents();
            dfw.International();
            dfw.Landside();
            dfw.Skylink();
            dfw.Boarding();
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
            // A through E, the E satellite, D south extension and three
            // elevated inter-terminal links. Heights permit a continuous train.
            float[] height={11.64f,11.34f,10.42f,12.83f,11.54f,9.65f,11.02f,11.46f,11.28f,11.31f};
            // Keep service roads open under the surveyed overhanging bays.
            foreach(Plan shape in Base)Storey(shape,-3.81f,5.66f,Concrete,43,false,true);
            foreach(Plan shape in Podium)Storey(shape,-3.67f,5.48f,0x555656,43);
            for(int i=0;i<height.Length;i++){
                Plan shape=Plans[i];
                float h=height[i];
                bool old=i==1||i==2;
                Cap(shape,5.63f,Shadow,43,true);
                if(!high){
                    Storey(shape,5.63f,h,i==3?Aqua:Pane,18);
                    Cap(shape,h,i==3?0xaebaba:old?0x928a76:0xb6b1a5,40);
                    continue;
                }
                Storey(shape,5.63f,6.49f,Zinc,41);
                Storey(shape,6.49f,h-1.06f,old?Night:i==3?Aqua:Pane,old?16:18,true);
                if(i==3)
                    StoreyBand(shape,9.66f,10.27f,Aluminium);
                Storey(shape,h-1.06f,h,old?Limestone:Zinc,41);
                Cap(shape,h,i==3?0xaebaba:old?0x928a76:0xb6b1a5,40);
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
        static Vector3 Radial(Vector3 center,int side,float radius,float angle,float h)
        {
            return center+V(side*radius*Mathf.Cos(angle),h,radius*Mathf.Sin(angle));
        }
        void ArcPanel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int side,int col,int style)
        {
            if(side>0)Quad(a,b,c,d,col,style);else Quad(b,a,d,c,col,style);
        }
        // The four horseshoes have independent centres, shoulder lengths and
        // roof widths. The passenger frontage follows the inside of each arc.
        void Crescent(Vector3 center,int side,float lo,float hi,float inner,float outer,float y,int count,int skin)
        {
            int n=high?count*3:count;
            lo*=Mathf.Deg2Rad;hi*=Mathf.Deg2Rad;
            float mid=inner+6.82f;
            for(int i=0;i<n;i++){
                float t=Mathf.Lerp(lo,hi,(float)i/n),u=Mathf.Lerp(lo,hi,(float)(i+1)/n);
                Vector3 a=Radial(center,side,inner,t,y+.82f),b=Radial(center,side,inner,u,y+.82f);
                Vector3 c=Radial(center,side,outer,u,y+.21f),d=Radial(center,side,outer,t,y+.21f);
                Vector3 p=Radial(center,side,mid,t,y+1.83f),q=Radial(center,side,mid,u,y+1.83f);
                ArcPanel(a,b,q,p,side,skin,40);ArcPanel(p,q,c,d,side,0x928d80,40);
                ArcPanel(b,a,a-Y(1.23f),b-Y(1.23f),side,Zinc,41);
                ArcPanel(d,c,c-Y(.67f),d-Y(.67f),side,Aluminium,41);
                if(i==0||i==n-1){
                    Vector3 f=i==0?a:b,g=i==0?p:q,h=i==0?d:c;
                    int k=i==0?side:-side;
                    ArcPanel(f,g,g-Y(2.04f),f-Y(1.03f),k,Zinc,41);
                    ArcPanel(g,h,h-Y(.42f),g-Y(2.04f),k,Zinc,41);
                }
                if(!high)continue;
                if(i%3==0)Beam(p,d,.087f,Zinc,41,4);
                if(i%3!=1)continue;
                float half=(t+u)*.5f;
                Vector3 r=Radial(Vector3.zero,side,1,half,0),axis=Right(r);
                Vector3 pos=Radial(center,side,inner+13.12f,half,y+2.31f);
                if(i%12==1){
                    Girder(pos-axis*5.28f,pos+axis*5.28f,4.37f,1.71f,Seam,40);
                    for(int j=-1;j<=1;j++){
                        Vector3 v=pos+axis*3.22f*j;
                        Drum(8,1.43f,1.42f,pos.y-.04f,pos.y+.31f,Zinc,41,v.x,v.z);
                        Drum(8,1.11f,1.11f,pos.y+.3f,pos.y+.36f,Shadow,41,v.x,v.z);
                    }
                }else if(i%6==1){
                    Girder(pos-axis*3.71f,pos+axis*3.71f,3.92f,1.13f,Aluminium,41);
                    Girder(pos-axis*3.43f+Y(.14f),pos+axis*3.43f+Y(.14f),3.08f,.32f,Pane,18);
                }
                Vector3 curb=Radial(center,side,inner-2.2f,half,y-.22f);
                Girder(curb-r*3.38f,curb+r*4.39f,8.36f,.73f,Pearl,41);
                Beam(curb-r*2.62f-Y(.46f),curb+r*2.41f-Y(3.71f),.179f,Zinc,41,5);
            }
        }
        void Crescents()
        {
            Crescent(Pt(176.2f,798.2f),1,-87.7f,88.4f,242.14f,271.87f,11.64f,35,0xc9c3b6);
            Crescent(Pt(-173.3f,800),-1,-87.4f,87.6f,241.22f,268.97f,11.34f,34,0xbebaa9);
            Crescent(Pt(175.4f,4.25f),1,-59,88.76f,244.26f,273.31f,10.42f,29,0xafa997);
            Crescent(Pt(175.6f,-789.4f),1,-85.3f,87.4f,238.26f,268.11f,11.54f,34,0xccc6b8);
            // The north-west B extension and the separate E satellite.
            Girder(V(-372,12.21f,1014),V(-445,12.21f,1080),7.31f,.99f,Zinc,40);
            Girder(V(-444,12.29f,1080),V(-490,12.29f,1080),12.17f,1.11f,Zinc,40);
            Girder(V(523,10.3f,-1127),V(600,10.3f,-1018),14.18f,.73f,Limestone,40);
            Girder(V(522,10.94f,-1127),V(599,10.94f,-1018),3.52f,.79f,Ice,18);
            if(high){
                for(int j=0;j<10;j++){
                    Vector3 a=Vector3.Lerp(V(523,10.32f,-1127),V(600,10.32f,-1018),(j+.5f)/10);
                    Vector3 u=Pt(.816f,-.577f);
                    Girder(a-u*7.31f+Y(.69f),a+u*7.31f+Y(.69f),.43f,.83f,Zinc,41);
                }
            }
            // Small transverse links close survey quantisation seams at C
            // and between B and D. The C–D link itself still clears the road.
            Girder(V(115,11.36f,271.5f),V(115,11.36f,274.1f),11.65f,5.76f,Pane,18);
            Girder(V(-135.46f,11.34f,359.9f),V(-135.46f,11.34f,362.2f),24.71f,5.72f,Pane,18);
            for(int i=0;i<Bents.Length;i+=4){
                Vector3 a=At(Bents,i),r=At(Bents,i+2);
                Beam(a-Y(2.78f),a+Y(5.43f),.79f,Concrete,43,high?8:4);
                if(high){
                    Girder(a-r*3.73f+Y(5.71f),a+r*3.73f+Y(5.71f),1.27f,.64f,Concrete,43);
                    foreach(int k in Both)Beam(a+Y(3.27f),a+r*k*2.87f+Y(5.28f),.29f,Concrete,43,5);
                }
            }
            foreach(float[] g in new[]{BridgeAB,BridgeAC,BridgeCD}){
                Course(g,4.85f,11.27f,11.87f,Zinc,40,true,true);
                if(high)Course(g,2.91f,11.79f,12.01f,Ice,18);
            }
        }
        static readonly float[] BridgeAB={-132,536,-42,578,34,578,129,562};
        static readonly float[] BridgeAC={115,273,116,532,128,533,128,562};
        static readonly float[] BridgeCD={-126,208,107,263};
        // Opposing roof wings taper over the two enclosed Skylink stations.
        // The two edge paths have independent curvature. The west edge wraps
        // the aircraft stands while the east edge follows the departures road.
        static readonly float[] Air={-435,65,-435,105,-435,145,-435,202,-375,203,-315,203,-255,203,-194,203,-157,203};
        static readonly float[] Curb={-348,65,-340,79,-312,110,-286,135,-255,166,-231,187,-211,188,-181,188,-158,190};
        static Vector3 DPoint(float u,float v,int side)
        {
            int i=Mathf.Clamp(Mathf.FloorToInt(u),0,7);
            Vector3 a=Vector3.Lerp(At(Air,2*i),At(Air,2*i+2),u-i);
            Vector3 b=Vector3.Lerp(At(Curb,2*i),At(Curb,2*i+2),u-i);
            Vector3 p=Vector3.Lerp(a,b,v);
            p.z=6.8f+side*p.z;
            p.y=22.39f+(b-a).magnitude*.056f*(4*v*(1-v))+.31f*v;
            return p;
        }
        static Vector3 DNormal(float u,float v,int side)
        {
            Vector3 a=DPoint(u+.009f,v,side)-DPoint(u-.009f,v,side);
            Vector3 b=DPoint(u,v+.009f,side)-DPoint(u,v-.009f,side);
            return Vector3.Cross(a,b).normalized*side;
        }
        static Vector3 RoofLight(float section,float offset,int side)
        {
            Vector3 a=DPoint(section,0,side),b=DPoint(section,1,side);
            float da=a.x-(a.z-6.8f)*side,db=b.x-(b.z-6.8f)*side;
            return DPoint(section,(offset-da)/(db-da),side)+Y(.23f);
        }
        void LightStrip(int side,float offset,float start,float end)
        {
            int n=high?26:12;
            for(int i=0;i<n;i++){
                float a=Mathf.Lerp(start,end,(float)i/n),b=Mathf.Lerp(start,end,(float)(i+1)/n);
                Vector3 p=RoofLight(a,offset-2.22f,side),q=RoofLight(b,offset-2.22f,side);
                Vector3 r=RoofLight(b,offset+2.22f,side),s=RoofLight(a,offset+2.22f,side);
                ArcPanel(p,q,r,s,side,0x607d87,18);
                if(high){
                    Beam(p,q,.166f,Pearl,41,5);Beam(s,r,.166f,Pearl,41,5);
                    Beam(p,s,.129f,Zinc,41,4);
                }
            }
        }
        void Wing(int side)
        {
            int n=high?24:8,k=high?3:1;
            for(int j=0;j<8*k;j++){
                float u=(float)j/k,t=(float)(j+1)/k;
                for(int i=0;i<n;i++){
                    float v=(float)i/n,w=(float)(i+1)/n;
                    Vector3 a=DPoint(u,v,side),b=DPoint(t,v,side),c=DPoint(t,w,side),d=DPoint(u,w,side);
                    int start=m.V.Count;
                    ArcPanel(a,b,c,d,side,0xd7dcde,41);
                    m.Normals[start]=Rotate(DNormal(side>0?u:t,v,side),yaw);
                    m.Normals[start+1]=Rotate(DNormal(side>0?t:u,v,side),yaw);
                    m.Normals[start+2]=Rotate(DNormal(side>0?t:u,w,side),yaw);
                    m.Normals[start+3]=Rotate(DNormal(side>0?u:t,w,side),yaw);
                    if(j==0||j==8*k-1){
                        Vector3 x=j==0?a:b,z=j==0?d:c;
                        ArcPanel(x,z,z-Y(1.36f),x-Y(1.36f),j==0?side:-side,Pearl,41);
                        if(high)Beam(x,z,.161f,Pearl,41,5);
                    }
                }
                Vector3 air=DPoint(u,0,side),next=DPoint(t,0,side);
                Vector3 inside=DPoint(u,1,side),inner=DPoint(t,1,side);
                Girder(air,next,.61f,1.51f,Zinc,41);
                Girder(inside,inner,.67f,1.64f,Pearl,41);
                // Leave the rail entries open under the thin eaves.
                if(t<=4.01f){
                    ArcPanel(next-Y(1.43f),air-Y(1.43f),air-Y(9.62f),next-Y(9.62f),side,Pane,18);
                    ArcPanel(inside-Y(1.52f),inner-Y(1.52f),inner-Y(9.96f),inside-Y(9.96f),side,Aqua,18);
                    if(high){
                        Beam(air-Y(1.16f),air-Y(9.65f),.153f,Zinc,41,5);
                        Beam(inside-Y(1.13f),inside-Y(9.99f),.153f,Pearl,41,5);
                    }
                }
            }
            LightStrip(side,-528,1.01f,4.68f);
            LightStrip(side,-503,.51f,5.1f);
            LightStrip(side,-478,.31f,5.51f);
            if(!high)return;
            // White transverse lanterns flank the three diagonal light strips.
            for(int i=0;i<11;i++){
                float u=.81f+i*.441f;
                foreach(int k2 in Both){
                    Vector3 e=DPoint(u,0,side),f=DPoint(u,1,side);
                    float a=e.x-(e.z-6.8f)*side,b=f.x-(f.z-6.8f)*side;
                    float lo=k2>0?Mathf.Max(.26f,(-469-a)/(b-a)):.041f;
                    float hi=k2>0?.954f:Mathf.Min(.74f,(-536-a)/(b-a));
                    if(hi-lo<.082f)continue;
                    Vector3 prev=DPoint(u,lo,side);
                    for(int j=1;j<=6;j++){
                        Vector3 p=DPoint(u,Mathf.Lerp(lo,hi,j/6f),side);
                        Beam(prev,p,1.24f,0xf1f2ed,41,10);
                        prev=p;
                    }
                }
            }
        }
        void International()
        {
            foreach(int sign in Both)Wing(sign);
            // A long open slot through the west roof reveals both train tracks.
            Girder(V(-446,20.96f,-63),V(-446,20.96f,76),24,8.21f,Pane,18);
            Girder(V(-446,22.51f,-61),V(-446,22.51f,75),25.61f,1.68f,Pearl,41);
            Girder(V(-381,21.08f,-61),V(-381,21.08f,75),58.4f,8.28f,Aqua,18);
            Girder(V(-381,22.59f,-61),V(-381,22.59f,75),59.4f,1.76f,Zinc,41);
            // Grand Hyatt sits above the kerb. Corner returns expose the dark
            // curtain wall and frame the east-facing room bays.
            Storey(Aux[7],21.83f,47.19f,0x364457,16,true);
            Layer(Aux[7],47.19f,48.03f,Pearl,41);
            foreach(int sign in Both){
                float z=sign>0?59.14f:-46.47f;
                Box(25.9f,7.57f,21.91f,48.86f,0xdddcd5,41,-378.7f,z);
                Box(2.3f,7.94f,22.57f,47.41f,Night,16,-379.1f,z);
            }
            if(high){
                for(int j=1;j<=7;j++)StoreyBand(Aux[7],21.85f+j*3.13f,22.09f+j*3.13f,Aluminium);
                for(int j=0;j<7;j++){
                    float z=-32+j*12.82f;
                    Box(7.8f,7.63f,47.93f,48.84f,Aluminium,40,-383.5f,z);
                    Drum(10,2.25f,2.23f,48.81f,49.07f,Seam,41,-383.5f,z);
                }
            }
            foreach(int sign in Both){
                Vector3 p=Pt(-430.2f,sign>0?218.93f:-206);
                Drum(8,4.43f,4.72f,12.79f,16.65f,Aluminium,41,p.x,p.z);
                Drum(8,5.01f,6.02f,16.61f,20.21f,Night,16,p.x,p.z);
                Drum(8,6.31f,6.35f,20.17f,20.85f,Zinc,41,p.x,p.z);
            }
            Girder(V(-136,12.01f,-209),V(-136,12.01f,-493),6.38f,1.26f,Zinc,40);
            if(high)for(int i=0;i<14;i++){
                Vector3 a=V(-136,12.33f,-214.4f-i*19.7f);
                Girder(a-Pt(3.2f,0),a+Pt(3.2f,0),.45f,1.31f,Pearl,41);
            }
        }
        void Garage(Plan p,int floors,float step)
        {
            float h=step*floors;
            Cap(p,5.46f,Seam,43,true);
            if(!high){
                Layer(p,5.46f,h,0x9e998f,43);
                return;
            }
            Storey(p,5.46f,h-.5f,0x42484b,43);
            int first=0;
            foreach(int end in p.End){
                for(int i=first;i<end;i+=2){
                    Vector3 a=At(p.Rim,i),b=At(p.Rim,i+2==end?first:i+2),outward=-Right(b-a);
                    float l=(a-b).magnitude;
                    int count=Mathf.CeilToInt(l/10.61f);
                    for(int j=0;j<count;j++){
                        Vector3 v=Vector3.Lerp(a,b,(j+.5f)/count)+outward*.22f;
                        Beam(v+Y(5.32f),v+Y(h),.36f,Limestone,43,4);
                    }
                    if(l<1)continue;
                    for(int j=2;j<floors;j++){
                        Vector3 d=outward*.18f+Y(j*step);
                        Quad(a+d-Y(.87f),b+d-Y(.87f),b+d,a+d,0xb5b1a8,43);
                    }
                }
                first=end;
            }
            Layer(p,h-.78f,h,0xb3b0a9,43);
            StoreyBand(p,h-.12f,h+.53f,Limestone);
        }
        void Landside()
        {
            Garage(Aux[0],5,3.08f);
            for(int i=1;i<4;i++)Garage(Aux[i],3,3);
            Garage(Aux[4],4,3.12f);Garage(Aux[5],3,3.24f);
            Garage(Aux[11],5,3.01f);Garage(Aux[12],4,3.1f);
            Garage(Aux[13],2,3.1f);Garage(Aux[14],3,3);
            Garage(Aux[15],3,3);Garage(Aux[16],2,3.1f);
            if(high)RoofParking();
            // A row of double-curved tension canopies on the top floor of D.
            for(int i=0;i<9;i++){
                Vector3 o=V(-275,15.31f,-37+i*9.84f);
                Vector3 p=o-Pt(14,4.91f)+Y(.7f),q=o+Pt(-14,4.91f)+Y(3.19f);
                Vector3 v=o+Pt(13,4.91f)+Y(.73f),r=o+Pt(13,-4.91f)+Y(3.19f);
                Vector3 center=o+Y(1.34f);
                Triangle(p,q,center,Pearl,41);Triangle(q,v,center,Pearl,41);
                Triangle(v,r,center,Pearl,41);Triangle(r,p,center,Pearl,41);
                if(high)foreach(var a in new[]{p,q,v,r})Beam(a,V(a.x,14.98f,a.z),.14f,Zinc,41,5);
            }
            // The two elevated pedestrian passages step across the drive.
            foreach(int sign in Both){
                Vector3 a=Pt(-282,7+sign*133),b=Pt(-241,7+sign*95);
                Girder(a+Y(11.25f),b+Y(11.25f),8.48f,5.32f,Aqua,18);
                Girder(a+Y(11.57f),b+Y(11.57f),8.93f,.65f,Pearl,41);
            }
            // Crescent-shaped Hyatt Regency, its attached garage and projecting
            // floor slabs face the inside of C.
            Layer(Aux[6],-3.36f,7.67f,0xb3ad9e,43);
            Storey(Aux[6],7.66f,44.91f,0x4a4341,16,true);
            Layer(Aux[6],44.91f,46.15f,0xd2c5b1,43);
            if(high)for(int i=0;i<11;i++)StoreyBand(Aux[6],7.61f+i*3.36f,8.35f+i*3.36f,0xc5b79e);
            Storey(Aux[8],-3.4f,12.71f,Limestone,43);
            Layer(Aux[8],12.71f,13.34f,Aluminium,40);
            Drum(high?36:16,23.57f,23.57f,-3.2f,12.21f,Zinc,40,5,172);
            Drum(high?36:16,23.89f,19.1f,12.19f,13.73f,Pearl,41,5,172);
            if(high){
                for(int i=0;i<4;i++)for(int j=0;j<3;j++){
                    float x=-17.7f+18.6f*j,z=60.8f+16*i;
                    Drum(12,6.28f,6.29f,13.23f,14.45f,Zinc,41,x,z);
                    Drum(12,5.21f,5.21f,14.39f,14.51f,Shadow,41,x,z);
                }
            }
            Cap(Aux[10],5.46f,Seam,43,true);
            Layer(Aux[10],5.46f,9.81f,Concrete,43);
            Box(11.33f,13.61f,9.61f,15.33f,Pane,18,103.4f,408);
            Box(12.12f,14.48f,15.32f,16.08f,Pearl,41,103.4f,408);
            CentralTower();
            // Small mapped observation cab in the landscaped central median.
            Drum(6,1.96f,1.71f,-3.21f,16.66f,Concrete,43,1.74f,634.42f);
            Drum(6,2.45f,3.46f,16.63f,19.84f,Night,18,1.74f,634.42f);
            Drum(6,3.68f,3.7f,19.83f,20.62f,Zinc,41,1.74f,634.42f);
        }
        void RoofParking()
        {
            for(int i=0;i<Striping.Length;i+=4){
                float lo=Striping[i],z=Striping[i+1],hi=Striping[i+2],y=Striping[i+3]+.051f;
                Quad(V(lo,y,z+.12f),V(hi,y,z+.12f),V(hi,y,z-.12f),V(lo,y,z-.12f),0xd0cbbb,43);
                for(float x=lo+1;x<hi;x+=3.37f){
                    Quad(V(x,y+.017f,z+4.87f),V(x+.14f,y+.017f,z+4.87f),
                        V(x+.14f,y+.017f,z-4.87f),V(x,y+.017f,z-4.87f),0xd0ccbb,43);
                }
            }
            for(int i=0;i<Lifts.Length;i+=4){
                float x=Lifts[i],z=Lifts[i+1],y=Lifts[i+2];
                Box(7.4f,5.91f,y-.1f,y+3.73f,Slate,16,x,z);
                Box(8.11f,6.51f,y+3.65f,y+4.12f,Pearl,41,x,z);
                Box(2.68f,6.47f,y-.15f,y+4.41f,Limestone,43,x+2.77f,z);
                Vector3 lamp=V(x-4,y+7.86f,z);
                Beam(lamp-Y(7.92f),lamp,.102f,Seam,41,5);
                Girder(lamp-Pt(.75f,0),lamp+Pt(.75f,0),.52f,.28f,Pearl,41);
            }
        }
        void CentralTower()
        {
            Storey(Aux[9],-3.36f,7.21f,Concrete,43);
            Storey(Aux[9],7.21f,10.8f,Pane,18,true);
            Layer(Aux[9],10.8f,11.67f,Pearl,41);
            Storey(Aux[17],11.56f,18.73f,Pane,18,true);
            Layer(Aux[17],18.73f,20.04f,Limestone,43);
            if(high){
                StoreyBand(Aux[17],14.63f,15.28f,Limestone);
                for(int i=0;i<4;i++){
                    float x0=-17+i*12.66f;
                    Box(7.44f,12.41f,19.93f,20.81f,Aluminium,40,x0,-119);
                    foreach(int k in Both)Drum(10,2.41f,2.41f,20.76f,21.28f,Seam,41,x0,-119+k*2.98f);
                }
            }
            const float x=1.24f,z=-69.87f;
            int n=high?16:8;
            Drum(n,5.56f,5.42f,11.61f,37.98f,0xc3b5a5,43,x,z);
            Drum(n,5.42f,6.23f,37.96f,43.20f,0xc3b5a5,43,x,z);
            Drum(n,6.23f,9.93f,43.19f,48.47f,0xc3b5a5,43,x,z);
            Drum(12,10.03f,10.19f,48.43f,49.42f,Limestone,41,x,z);
            Drum(12,9.72f,9.72f,49.38f,51.99f,Night,16,x,z);
            Drum(12,10.51f,6.61f,51.94f,54.90f,0xb7a58e,41,x,z);
            Drum(12,5.86f,7.24f,54.86f,58.47f,0x2b3741,18,x,z);
            Drum(12,7.45f,7.43f,58.45f,59.18f,Slate,41,x,z);
            Drum(8,3.31f,3.17f,59.15f,60.06f,Pearl,41,x,z);
            if(!high)return;
            for(int j=0;j<12;j++){
                Vector3 p=Polar(1,0,j*Mathf.PI/6),a=Pt(x,z);
                Beam(a+p*5.91f+Y(54.84f),a+p*7.27f+Y(58.53f),.122f,Zinc,41,5);
                Beam(a+p*9.78f+Y(49.36f),a+p*9.78f+Y(52.01f),.156f,Limestone,41,5);
                Beam(a+p*5.73f+Y(59.16f),a+p*5.73f+Y(60.26f+j%3),.083f,Zinc,41,4);
            }
        }
        // At each passenger stop the vaulted roof arches along the train.
        // It is split at the doors with dark recessed glazing under a white brow.
        void Station(Vector3 a,Vector3 b)
        {
            Vector3 u=(b-a).normalized,r=Right(u);
            Girder(a+Y(15.25f)-u*4,b+Y(15.25f)+u*4,19.35f,1.74f,Concrete,43);
            int n=high?24:8;
            Vector3 previous=a+Y(21.76f);
            for(int i=1;i<=n;i++){
                float t=(float)i/n;
                Vector3 p=Vector3.Lerp(a,b,t)+Y(21.76f+4.94f*(4*t*(1-t)));
                Girder(previous,p,20.61f,.67f,Pearl,41);
                foreach(int k in Both){
                    Vector3 d=r*k*9.45f,q=previous+d,v=p+d;
                    Vector3 x=V(q.x,15.2f,q.z),z=V(v.x,15.2f,v.z);
                    if(k>0)Quad(z,x,q,v,Night,18);
                    else Quad(x,z,v,q,Night,18);
                    Girder(q,v,1.03f,1.27f,0xe1e0db,41);
                    if(!high)continue;
                    Beam(x,q,.13f,Zinc,41,5);
                    if(i%4==0)Beam(x,z,.33f,Aluminium,41,5);
                    if(i%6==0)Beam(q-r*9.44f*k,q,.17f,Aluminium,41,4);
                }
                previous=p;
            }
            foreach(int k in Both){
                Vector3 p=r*k*9.14f;
                Girder(a+p+Y(16.05f),b+p+Y(16.05f),1.77f,1.34f,Pearl,41);
                if(!high)continue;
                foreach(float t in new[]{.05f,.5f,.95f}){
                    Vector3 v=Vector3.Lerp(a,b,t)+p;
                    Girder(v-u*2.11f+Y(22.14f),v+u*2.11f+Y(22.14f),1.87f,6.87f,Pearl,41);
                }
            }
        }
        void Skylink()
        {
            // A paired guideway through all five terminals. Both directions
            // share the median of the mapped paths and have independent rails.
            Course(Rail,9.57f,13.99f,15.24f,Concrete,43,true,true);
            if(high)foreach(int k in Both){
                Course(Rail,.34f,14.29f,16.13f,Zinc,41,true,false,4.72f*k);
                foreach(int j in Both)Course(Rail,.26f,15.22f,15.41f,Slate,41,true,false,k*2.25f+j*.87f);
            }
            for(int i=0;i<Supports.Length;i+=2){
                Vector3 a=At(Supports,i);
                if(!high){
                    Beam(a-Y(3),a+Y(14.13f),.95f,Concrete,43,4);
                    continue;
                }
                Drum(8,.83f,.87f,-3.27f,12.83f,Concrete,43,a.x,a.z);
                Drum(8,.87f,2.91f,12.82f,14.07f,Concrete,43,a.x,a.z);
            }
            for(int i=0;i<Brackets.Length;i+=4)
                Girder(At(Brackets,i)+Y(14.31f),At(Brackets,i+2)+Y(14.31f),2.12f,1.09f,Concrete,43);
            for(int i=0;i<Stops.Length;i+=4){
                Vector3 a=At(Stops,i),b=At(Stops,i+2);
                if(i==24||i==28){
                    // D has enclosed platforms underneath the shared roof.
                    Girder(a+Y(15.21f),b+Y(15.21f),17.35f,1.36f,Seam,41);
                    if(high)foreach(int k in Both){
                        Vector3 p=Right(b-a)*7.71f*k;
                        Girder(a+p+Y(19.61f),b+p+Y(19.61f),.57f,4.55f,Pane,18);
                    }
                }else Station(a,b);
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
        public static bool Covers(float east,float north)
        {
            if(east< -695||east>720||north< -1240||north>1230)return false;
            foreach(var shape in Plans)if(shape.Has(east,north))return true;
            foreach(var shape in Aux)if(shape.Has(east,north))return true;
            if(east*east+(north-634)*(north-634)<54||
               (east-5)*(east-5)+(north-172)*(north-172)<576)return true;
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
            new float[]{196.07f,1073.37f,196.24f,1076.58f,202.54f,1082.98f,201.10f,1084.19f},
            new float[]{146.09f,1073.77f,146.11f,1077.02f,144.28f,1103.74f},
            new float[]{130.63f,509.83f,130.58f,506.62f,131.95f,500.88f},
            new float[]{183.12f,521.49f,183.12f,518.37f,184.21f,503.50f},
            new float[]{212.46f,522.96f,212.90f,519.61f,214.43f,511.44f},
            new float[]{253.32f,519.53f,251.41f,516.03f,253.48f,506.83f},
            new float[]{303.91f,517.83f,301.34f,515.91f,300.37f,514.49f},
            new float[]{320.41f,522.02f,322.33f,519.35f,328.30f,516.27f},
            new float[]{374.31f,557.45f,376.28f,554.86f,380.88f,551.17f},
            new float[]{390.72f,573.04f,392.76f,570.40f,396.05f,565.85f},
            new float[]{398.42f,626.07f,396.73f,623.37f,404.23f,607.37f,412.68f,601.23f},
            new float[]{411.02f,647.57f,413.69f,645.75f,422.39f,639.65f,427.49f,636.07f},
            new float[]{425.25f,671.68f,428.10f,669.99f,432.77f,666.38f},
            new float[]{447.18f,728.20f,450.30f,727.39f,461.26f,719.23f},
            new float[]{452.81f,754.49f,456,753.98f,467.64f,751.87f},
            new float[]{455.96f,782.73f,459.19f,782.37f,465.09f,782.56f},
            new float[]{456.47f,810.99f,459.74f,811.20f,464.84f,814.17f},
            new float[]{445.98f,872.47f,449.08f,873.26f,459.59f,874.17f},
            new float[]{438.87f,895.95f,441.94f,897.10f,451.40f,902.35f},
            new float[]{425.31f,926.24f,428.23f,927.70f,441.17f,934.76f},
            new float[]{413.31f,948.07f,416.03f,949.86f,417.33f,950.66f,415.73f,953.46f,431.11f,963.61f},
            new float[]{423.33f,977.55f,425.80f,979.97f,429.60f,985.07f,425.20f,988.87f,426.90f,990.77f,426.70f,992.05f},
            new float[]{393.59f,1011.94f,395.71f,1014.28f,397.01f,1015.98f,395,1022.99f},
            new float[]{368.32f,1034.83f,370.44f,1037.17f,372.64f,1039.97f,360.29f,1051.18f},
            new float[]{342.88f,1053.95f,344.94f,1056.41f,348.14f,1060.51f,338.34f,1069.33f},
            new float[]{279.75f,1050.87f,280.86f,1053.90f,283.16f,1062.10f,279.76f,1063.50f,279.22f,1064.70f},
            new float[]{249.42f,1061.48f,250.12f,1064.59f,250.72f,1073.46f},
            new float[]{-447.89f,840.75f,-450.88f,842.74f,-467.65f,847.55f},
            new float[]{-144.49f,392.23f,-147.57f,392.28f,-155.18f,393.41f},
            new float[]{-193.85f,531.76f,-193.92f,528.55f,-194.87f,517.40f},
            new float[]{-237.42f,537.40f,-238.13f,534.14f,-240.67f,521.99f},
            new float[]{-264.60f,545.76f,-265.72f,542.70f,-270.62f,528.90f,-270.91f,527.52f},
            new float[]{-285.05f,554.45f,-286.33f,551.54f,-295.93f,531.34f,-296.78f,530.20f},
            new float[]{-331.66f,555.99f,-333.82f,553.58f,-343.35f,555.14f},
            new float[]{-372.47f,588.79f,-374.62f,586.38f,-376.92f,583.98f,-377.29f,581.50f},
            new float[]{-400.30f,618.84f,-402.54f,616.54f,-407.09f,611.73f},
            new float[]{-409.60f,669.36f,-412.60f,667.59f,-425.12f,661.96f},
            new float[]{-418.91f,687.10f,-421.61f,685.88f,-433.63f,680.79f},
            new float[]{-429.44f,713.76f,-432.65f,712.76f,-449.55f,708.46f,-451.13f,704.15f},
            new float[]{-437.93f,744.70f,-441.10f,744.13f,-456.70f,743.53f,-462.50f,735.03f,-463.90f,734.75f},
            new float[]{-448.14f,763.28f,-451.33f,762.84f,-466.03f,761.14f,-467.44f,761.10f},
            new float[]{-450.03f,782.50f,-453.33f,783.46f,-469.83f,789.46f,-472.09f,789.94f},
            new float[]{-450.23f,821.44f,-453.41f,821.54f,-460.64f,821.36f},
            new float[]{-427.92f,892.29f,-431.05f,893.30f,-451.85f,899.70f,-453.10f,899.07f},
            new float[]{-424.25f,902.76f,-427.17f,904.06f,-435.66f,907.47f},
            new float[]{-421.85f,908.16f,-424.74f,909.44f,-442.41f,918.94f},
            new float[]{-411.34f,930.67f,-414.17f,932.29f,-426.02f,939.70f},
            new float[]{-396.73f,987.56f,-398.86f,989.98f,-403.83f,993.16f},
            new float[]{-163.91f,1072.39f,-163.91f,1075.58f,-163.31f,1092.88f,-161.09f,1099.27f},
            new float[]{-195.29f,1071.47f,-195.63f,1074.61f,-197.23f,1088.61f,-187.83f,1099.71f,-189.20f,1102.75f},
            new float[]{-146.82f,1072.39f,-146.82f,1075.56f,-145.92f,1093.96f,-137.80f,1102.41f},
            new float[]{-219.29f,1069.73f,-219.39f,1073.03f,-222.79f,1088.63f,-216.52f,1098.12f},
            new float[]{-250.39f,1062.22f,-251.35f,1065.30f,-258.05f,1074.30f,-265.85f,1084.90f,-266.83f,1090.05f},
            new float[]{-287.61f,1047.03f,-288.92f,1049.89f,-300.52f,1077.39f,-300.95f,1079.81f},
            new float[]{-435.25f,1064.68f,-437.47f,1062.25f,-440.98f,1058.45f},
            new float[]{-461.68f,1073.91f,-461.68f,1070.66f,-461.49f,1064.94f},
            new float[]{-490.38f,1073.91f,-493.67f,1071.92f,-497.77f,1071.22f,-499.34f,1070.46f},
            new float[]{-490.37f,1077.34f,-493.61f,1077.36f,-507.23f,1078.37f},
            new float[]{-490.34f,1082.36f,-493.58f,1082.37f,-501.83f,1082.31f},
            new float[]{-490.31f,1088.72f,-493.49f,1089.70f,-499.39f,1089.88f},
            new float[]{-468,1088.23f,-467.93f,1091.49f,-467.63f,1094.09f,-471.14f,1094.14f},
            new float[]{-450.69f,1087.84f,-450.62f,1091.03f,-450.72f,1094.23f,-452.55f,1095.21f},
            new float[]{-435.66f,1079.65f,-433.72f,1081.93f,-430.82f,1084.63f,-431.69f,1086.36f},
            new float[]{-422.26f,1068.22f,-420.13f,1070.65f,-417.03f,1073.35f,-416.33f,1075},
            new float[]{-334.72f,1043.02f,-336.91f,1045.51f,-342.11f,1052.21f,-357.11f,1056.21f,-359.23f,1059.56f},
            new float[]{-302.28f,1038.59f,-303.94f,1041.37f,-315.59f,1069.74f},
            new float[]{-135.24f,436.16f,-138.42f,436.17f,-144.90f,436.30f},
            new float[]{-398.72f,651.25f,-401.38f,649.41f,-404.58f,647.41f,-409.48f,649.41f,-421.31f,639.44f},
            new float[]{-144.40f,397.36f,-147.54f,397.41f,-154.34f,398.80f},
            new float[]{147.84f,-270.30f,148.93f,-273.35f,137.38f,-280.40f},
            new float[]{172.32f,-270.31f,172.34f,-273.51f,176.26f,-277.29f},
            new float[]{214.15f,-269.66f,214.21f,-272.99f,214.29f,-278.87f},
            new float[]{239,-269.27f,239.10f,-275.39f,239.70f,-284.09f,242.97f,-285.58f},
            new float[]{418.90f,-178.30f,421.04f,-180.40f,426.09f,-177.37f},
            new float[]{420.60f,-130.64f,423.49f,-132.18f,434.89f,-138.28f,452.79f,-137.48f,460.24f,-137.54f},
            new float[]{438.45f,-90.85f,441.42f,-92,453.57f,-95.22f},
            new float[]{451.56f,-41.98f,454.76f,-42.50f,473.16f,-43.50f},
            new float[]{453.21f,11.09f,456.63f,11.20f,467.03f,12.40f},
            new float[]{446.78f,74.87f,449.93f,75.60f,454.83f,78.40f,455.27f,79.42f},
            new float[]{435.82f,108.24f,438.88f,109.40f,443.98f,111.60f},
            new float[]{415.27f,149.94f,417.98f,151.56f,422.08f,154.66f,430.03f,163.12f},
            new float[]{409.82f,197.29f,411.75f,199.31f,414.95f,202.61f,414.99f,203.53f},
            new float[]{397.25f,213.53f,398.85f,215.33f,397.92f,218.69f},
            new float[]{370.37f,237.58f,370.20f,243.48f},
            new float[]{335.27f,264.83f,337.19f,267.42f,338,273.93f},
            new float[]{309.05f,251.04f,310.57f,253.99f,316.27f,274.99f,312.82f,282.13f},
            new float[]{261.02f,270.86f,261.97f,273.96f,265.74f,288.68f},
            new float[]{214.66f,282.97f,215.02f,286.23f,217.22f,307.73f,232.82f,307.13f,232.81f,307.39f},
            new float[]{166.23f,283.33f,166.34f,286.57f,166.91f,306.56f},
            new float[]{290.75f,-245.55f,294.25f,-253.15f,298.85f,-262.85f,299.29f,-264.19f},
            new float[]{-457.26f,78.64f,-460.23f,78.65f,-466.46f,78.26f},
            new float[]{-187.48f,-219.89f,-184.26f,-223.11f,-183.83f,-228.37f},
            new float[]{-206.64f,-219.74f,-207.05f,-222.58f,-207.18f,-228.48f},
            new float[]{-260.72f,-220.05f,-257.46f,-221.80f,-251.56f,-221.80f},
            new float[]{-279.77f,-219.68f,-280.89f,-222.95f,-272.79f,-237.95f,-271.72f,-239.93f},
            new float[]{-333.68f,-219.48f,-332.72f,-222.70f,-331.31f,-227.67f},
            new float[]{-442.45f,-178.17f,-445.68f,-177.51f,-456.78f,-182.01f,-474.58f,-199.44f},
            new float[]{-435.16f,-211.54f,-435.20f,-214.75f,-436,-223.75f,-448.07f,-222.65f},
            new float[]{-448.47f,136.73f,-451.62f,136.70f,-463.05f,121.46f},
            new float[]{-185.26f,233.75f,-182.08f,235.04f,-164.88f,231.84f,-165.59f,238.79f},
            new float[]{-204.36f,233.68f,-205.05f,236.89f,-204.75f,240.89f,-192.65f,241.19f,-193.18f,242.54f},
            new float[]{-449.62f,-138.85f,-451.59f,-142.05f,-451.59f,-158.96f},
            new float[]{-353.05f,-219.25f,-353.27f,-222.42f,-353.33f,-229.88f},
            new float[]{-412.04f,-211.85f,-412.08f,-215.18f,-411.95f,-230.82f},
            new float[]{-442.53f,-204.31f,-445.77f,-204.30f,-456.04f,-204.20f},
            new float[]{-449.55f,-120.36f,-452.71f,-119.67f,-457.05f,-123.56f},
            new float[]{-409.51f,225.38f,-409.50f,228.65f,-409.50f,236.65f,-425,242.25f,-431.16f,247.68f},
            new float[]{-457.36f,45.97f,-460.62f,45.98f,-467.94f,46.07f},
            new float[]{-457.61f,-30.34f,-460.81f,-30.33f,-466.52f,-29.96f},
            new float[]{-457.73f,-66.32f,-461,-66.36f,-466.84f,-67.65f},
            new float[]{-440.58f,195.08f,-443.90f,195.11f,-446.08f,195.51f},
            new float[]{-440.34f,218.85f,-443.50f,218.73f,-449.50f,218.90f},
            new float[]{-433.08f,225.46f,-433.07f,228.68f,-432.97f,237.28f,-448.57f,237.28f,-469.03f,254.58f},
            new float[]{-350.54f,232.65f,-353.78f,233.43f,-369.18f,234.93f,-378.31f,241.58f},
            new float[]{-331.80f,232.58f,-331.79f,235.77f,-335.83f,242.76f},
            new float[]{-277.84f,233.75f,-277.94f,236.92f,-278.09f,249.10f},
            new float[]{-258.73f,233.68f,-255.57f,235.27f,-248.67f,235.47f,-248.69f,236.88f},
            new float[]{-448.61f,155.16f,-451.81f,156.47f,-453.81f,156.37f,-453.81f,165.97f,-455.09f,165.97f},
            new float[]{408.22f,-932.88f,411.12f,-934.63f,423.42f,-955.23f,418.92f,-970.52f},
            new float[]{420.04f,-911.98f,422.89f,-913.34f,425.49f,-918.64f},
            new float[]{424.60f,-901.87f,427.30f,-903.08f,433,-902.61f},
            new float[]{440.57f,-853.07f,443.76f,-853.66f,449.48f,-855.11f},
            new float[]{446.85f,-818.89f,450.02f,-819.30f,458.79f,-818.04f},
            new float[]{447.93f,-768.89f,451.16f,-768.66f,458,-766.87f},
            new float[]{441.32f,-725.04f,444.36f,-724.30f,457.07f,-721.52f},
            new float[]{426.30f,-679.74f,429.07f,-678.45f,439.81f,-674.43f},
            new float[]{402.75f,-635.42f,405.47f,-633.67f,424.82f,-637.46f},
            new float[]{415.62f,-613.15f,418.51f,-611.78f,422.11f,-607.11f},
            new float[]{390.55f,-585.28f,393.32f,-586.85f,400.27f,-582.98f},
            new float[]{369.18f,-565.12f,372.72f,-560.27f},
            new float[]{338.58f,-541.22f,340.70f,-538.93f,344.81f,-534.69f},
            new float[]{292.41f,-538.45f,293.74f,-535.60f,296.34f,-528.80f},
            new float[]{266.47f,-519.72f,267.46f,-516.75f,267.62f,-510.85f},
            new float[]{230.99f,-510.98f,231.12f,-507.91f,231.77f,-502.04f},
            new float[]{207.74f,-513.87f,208.32f,-510.54f,209.45f,-504.75f},
            new float[]{144.81f,-510.74f,144.84f,-507.44f,144.44f,-498.76f},
            new float[]{258.12f,-1052.04f,259.68f,-1056.78f,278.46f,-1081.99f},
            new float[]{126.71f,-1080.91f,126.67f,-1084.05f,126.01f,-1104.78f},
            new float[]{156.23f,-1081.27f,156.19f,-1084.73f,156.59f,-1106.23f,147.17f,-1105.98f},
            new float[]{166.71f,-1081.40f,166.67f,-1084.68f,167.05f,-1091.43f},
            new float[]{213.84f,-1064.09f,216.41f,-1065.99f,229.52f,-1090.12f},
            new float[]{244.27f,-1056.13f,245.15f,-1059.20f,254.84f,-1095.39f},
            new float[]{275.74f,-1045.66f,277.10f,-1048.62f,292.40f,-1063.32f,294.08f,-1067.41f},
            new float[]{323.87f,-1049.69f,325.99f,-1052.06f,330.42f,-1054.96f},
            new float[]{357.99f,-1023.34f,360.26f,-1025.85f,364.90f,-1028.08f},
            new float[]{383.10f,-995.81f,385.30f,-998.24f,390.67f,-1000.67f},
            new float[]{180.41f,-1081.57f,180.37f,-1084.72f,181.77f,-1093.62f,189.49f,-1100.83f},
            new float[]{518.04f,-1117.15f,515.77f,-1115.13f,511.67f,-1112.43f,509.97f,-1112.58f},
            new float[]{526.63f,-1095.76f,524.88f,-1098.01f,519.45f,-1100.29f},
            new float[]{583,-1030.21f,580.43f,-1028.68f,577.33f,-1027.18f,574.91f,-1026.73f},
            new float[]{595.01f,-1016.83f,596.68f,-1014.07f,597.22f,-1013},
            new float[]{536.39f,-1082.34f,533.90f,-1080.30f,528.90f,-1081.10f,527.99f,-1081.31f},
            new float[]{608.12f,-1024.76f,609.72f,-1022.16f,613.72f,-1015.16f,613.49f,-1012.55f},
            new float[]{591.59f,-1015.77f,589.02f,-1014.24f,587.62f,-1012.64f,584.08f,-1011.33f},
            new float[]{565.27f,-1043.32f,562.61f,-1041.52f,559.81f,-1039.52f,557.61f,-1040.02f,556.27f,-1041.30f},
            new float[]{513.01f,-1122.80f,509.95f,-1121.33f,504.50f,-1123.60f},
            new float[]{514.52f,-1124.21f,512.43f,-1126.44f,508.80f,-1131.09f},
            new float[]{527.78f,-1137.11f,529.65f,-1139.54f,531.55f,-1141.64f,531.56f,-1142.33f},
            new float[]{548.97f,-1112.46f,551.27f,-1114.39f,557.96f,-1116.87f},
            new float[]{532.65f,-1132.43f,535,-1134.64f,540.42f,-1136.70f},
            new float[]{525.57f,-1135.29f,523.36f,-1137.60f,521.03f,-1141.98f},
            new float[]{-174.36f,-398.91f,-177.59f,-398.87f,-183.07f,-401.04f},
            new float[]{-171.37f,-406.06f,-171.39f,-409.30f,-171.19f,-418.60f,-163.59f,-427,-169,-429.37f},
            new float[]{-175.64f,-477.50f,-178.88f,-477.55f,-183.88f,-480.67f},
            new float[]{-172.11f,-483.31f,-172.10f,-486.52f,-172.70f,-496.92f,-165.40f,-503.82f,-168.85f,-509.85f}
        };
        static readonly float[][] Arms={
            new float[]{201.10f,1084.19f,180.04f,1101.88f},
            new float[]{144.28f,1103.74f,142.61f,1128.12f,140.21f,1130.02f},
            new float[]{131.95f,500.88f,138.18f,474.72f},
            new float[]{184.21f,503.50f,186.22f,476.07f},
            new float[]{214.43f,511.44f,219.50f,484.41f},
            new float[]{253.48f,506.83f,254.31f,503.13f,271.81f,487.13f},
            new float[]{300.37f,514.49f,299.84f,513.71f,296.84f,509.51f},
            new float[]{328.30f,516.27f,352.73f,503.65f},
            new float[]{380.88f,551.17f,400.98f,535.06f},
            new float[]{396.05f,565.85f,396.96f,564.60f,414.66f,569.40f},
            new float[]{412.68f,601.23f,434.93f,585.07f},
            new float[]{427.49f,636.07f,449.99f,620.25f},
            new float[]{432.77f,666.38f,453,650.69f},
            new float[]{461.26f,719.23f,483.30f,702.79f},
            new float[]{467.64f,751.87f,494.70f,746.98f},
            new float[]{465.09f,782.56f,492.39f,783.47f},
            new float[]{464.84f,814.17f,476.54f,821,485.54f,826.20f},
            new float[]{459.59f,874.17f,486.98f,876.56f},
            new float[]{451.40f,902.35f,475.44f,915.70f},
            new float[]{441.17f,934.76f,446.73f,937.80f,458.33f,953,457.93f,955},
            new float[]{431.11f,963.61f,435.13f,966.26f,447.93f,982.06f,446.13f,983.56f},
            new float[]{426.70f,992.05f,422.90f,1016.27f,421.60f,1017.37f},
            new float[]{395,1022.99f,387.91f,1047.58f,386.51f,1048.88f},
            new float[]{360.29f,1051.18f,359.64f,1051.77f,363.14f,1055.07f,361.44f,1075.07f,359.54f,1076.57f},
            new float[]{338.34f,1069.33f,335.14f,1072.21f,318.74f,1088.61f},
            new float[]{279.22f,1064.70f,268.96f,1087.50f,266.66f,1088.40f},
            new float[]{250.72f,1073.46f,250.92f,1076.39f,234.72f,1091.79f,232.52f,1091.59f},
            new float[]{-467.65f,847.55f,-494.08f,855.14f},
            new float[]{-155.18f,393.41f,-156.37f,393.58f,-178.37f,379.18f},
            new float[]{-194.87f,517.40f,-195.12f,514.45f,-189.12f,490.65f},
            new float[]{-240.67f,521.99f,-241.13f,519.84f,-237.93f,494.74f},
            new float[]{-270.91f,527.52f,-276.42f,501.30f},
            new float[]{-296.78f,530.20f,-313.03f,508.64f},
            new float[]{-343.35f,555.14f,-346.72f,555.68f,-350.42f,531.88f},
            new float[]{-377.29f,581.50f,-380.32f,561.08f},
            new float[]{-407.09f,611.73f,-407.74f,611.04f,-409.44f,584.54f},
            new float[]{-425.12f,661.96f,-431.50f,659.09f,-449.40f,649.09f},
            new float[]{-433.63f,680.79f,-436.01f,679.78f,-460.11f,673.48f},
            new float[]{-451.13f,704.15f,-451.35f,703.56f,-478.15f,701.66f},
            new float[]{-463.90f,734.75f,-490.50f,729.43f},
            new float[]{-467.44f,761.10f,-494.23f,760.34f},
            new float[]{-472.09f,789.94f,-498.99f,795.63f},
            new float[]{-460.64f,821.36f,-469.61f,821.14f,-488.01f,823.24f},
            new float[]{-453.10f,899.07f,-476.85f,887.10f},
            new float[]{-435.66f,907.47f,-444.37f,910.96f,-461.87f,915.66f},
            new float[]{-442.41f,918.94f,-443.34f,919.44f,-461.24f,939.14f},
            new float[]{-426.02f,939.70f,-427.77f,940.79f,-442.27f,961.69f},
            new float[]{-403.83f,993.16f,-406.66f,994.98f,-426.96f,1000.08f},
            new float[]{-161.09f,1099.27f,-159.31f,1104.38f,-165.01f,1122.58f,-168.01f,1122.88f},
            new float[]{-189.20f,1102.75f,-200.53f,1127.81f},
            new float[]{-137.80f,1102.41f,-131.32f,1109.16f,-132.62f,1127.26f},
            new float[]{-216.52f,1098.12f,-215.99f,1098.93f,-226.39f,1119.53f,-229.79f,1120.13f},
            new float[]{-266.83f,1090.05f,-271.35f,1113.60f,-274.75f,1114.50f},
            new float[]{-300.95f,1079.81f,-305.72f,1106.89f},
            new float[]{-440.98f,1058.45f,-441.17f,1058.25f,-428.77f,1044.75f},
            new float[]{-461.49f,1064.94f,-461.48f,1064.56f,-476.48f,1051.46f},
            new float[]{-499.34f,1070.46f,-511.67f,1064.52f,-522.87f,1059.02f},
            new float[]{-507.23f,1078.37f,-508.41f,1078.46f,-534.51f,1075.06f},
            new float[]{-501.83f,1082.31f,-507.88f,1082.27f,-526.18f,1093.47f},
            new float[]{-499.39f,1089.88f,-503.19f,1090,-513.29f,1108.70f},
            new float[]{-471.14f,1094.14f,-480.73f,1094.29f,-491.23f,1108.79f},
            new float[]{-452.55f,1095.21f,-469.02f,1104.03f},
            new float[]{-431.69f,1086.36f,-441.52f,1106.03f},
            new float[]{-416.33f,1075,-407.53f,1095.55f},
            new float[]{-359.23f,1059.56f,-373.91f,1082.81f},
            new float[]{-315.59f,1069.74f,-326.04f,1095.17f},
            new float[]{-144.90f,436.30f,-169.12f,436.77f,-170.42f,433.77f},
            new float[]{-421.31f,639.44f,-422.18f,638.71f,-431.98f,631.71f,-443.58f,623.31f},
            new float[]{-154.34f,398.80f,-156.34f,399.21f,-181.64f,402.01f},
            new float[]{137.38f,-280.40f,136.33f,-281.05f,141.23f,-306.85f},
            new float[]{176.26f,-277.29f,190.14f,-290.71f},
            new float[]{214.29f,-278.87f,214.31f,-280.19f,227.91f,-294.19f},
            new float[]{242.97f,-285.58f,268,-296.99f},
            new float[]{426.09f,-177.37f,428.54f,-175.90f,449.14f,-171.10f},
            new float[]{460.24f,-137.54f,463.89f,-137.58f,483.89f,-124.58f},
            new float[]{453.57f,-95.22f,455.42f,-95.70f,477.92f,-83.50f},
            new float[]{473.16f,-43.50f,481.46f,-43.90f,510.86f,-49},
            new float[]{473.16f,-43.50f,474.83f,-30.08f,482.53f,-13.48f},
            new float[]{467.03f,12.40f,471.93f,13,499.83f,24.30f},
            new float[]{467.03f,12.40f,467,17.24f,483.30f,44.44f},
            new float[]{455.27f,79.42f,463.53f,98.80f},
            new float[]{443.98f,111.60f,467.28f,122.70f,485.78f,132.80f},
            new float[]{443.98f,111.60f,443.92f,116.20f,455.42f,126,467.42f,147.20f},
            new float[]{430.03f,163.12f,431.38f,164.56f,439.18f,188.86f},
            new float[]{414.99f,203.53f,415.75f,221.01f},
            new float[]{397.92f,218.69f,392.25f,239.23f},
            new float[]{370.20f,243.48f,369.47f,268.98f},
            new float[]{338,273.93f,341.39f,301.22f},
            new float[]{312.82f,282.13f,300.87f,306.89f},
            new float[]{265.74f,288.68f,266.07f,289.96f,262.27f,315.86f},
            new float[]{232.81f,307.39f,232.72f,309.43f,216.12f,328.73f},
            new float[]{166.91f,306.56f,167.04f,310.97f,157.44f,331.97f},
            new float[]{299.29f,-264.19f,307.75f,-289.55f},
            new float[]{-466.46f,78.26f,-476.43f,77.65f,-487.93f,64.45f},
            new float[]{-183.83f,-228.37f,-182.56f,-243.91f,-179.46f,-244.01f},
            new float[]{-207.18f,-228.48f,-207.35f,-236.68f,-204.45f,-251.28f},
            new float[]{-251.56f,-221.80f,-242.36f,-221.80f,-237.46f,-237.70f},
            new float[]{-271.72f,-239.93f,-258.69f,-264.15f},
            new float[]{-331.31f,-227.67f,-326.32f,-245.30f},
            new float[]{-474.58f,-199.44f,-480.98f,-205.71f,-497.98f,-213.11f},
            new float[]{-448.07f,-222.65f,-452.40f,-222.25f,-440.40f,-242.05f},
            new float[]{-463.05f,121.46f,-467.52f,115.50f,-482.02f,105.80f,-482.22f,103.20f},
            new float[]{-165.59f,238.79f,-168.38f,266.14f},
            new float[]{-193.18f,242.54f,-203.35f,268.09f},
            new float[]{-451.59f,-158.96f,-451.59f,-159.85f,-477.69f,-165.95f},
            new float[]{-353.33f,-229.88f,-353.37f,-234.92f,-358.77f,-256.72f},
            new float[]{-411.95f,-230.82f,-411.88f,-239.08f,-403.48f,-256.38f},
            new float[]{-456.04f,-204.20f,-464.74f,-203.20f,-465.54f,-219.40f,-451.24f,-253.40f},
            new float[]{-456.04f,-204.20f,-456.94f,-220.90f,-449.24f,-243.10f},
            new float[]{-457.05f,-123.56f,-472.41f,-137.37f},
            new float[]{-431.16f,247.68f,-451.80f,265.85f},
            new float[]{-467.94f,46.07f,-468.32f,46.08f,-481.72f,22.08f},
            new float[]{-466.52f,-29.96f,-468.41f,-29.83f,-485.61f,-36.43f},
            new float[]{-466.84f,-67.65f,-469.60f,-68.26f,-477.70f,-91.56f},
            new float[]{-446.08f,195.51f,-453.80f,196.91f},
            new float[]{-449.50f,218.90f,-457.80f,219.13f,-475.90f,225.53f},
            new float[]{-469.03f,254.58f,-471.87f,256.98f,-483.57f,277.68f},
            new float[]{-378.31f,241.58f,-381.68f,244.03f,-395.78f,262.63f},
            new float[]{-335.83f,242.76f,-349.59f,266.57f},
            new float[]{-278.09f,249.10f,-278.14f,253.02f,-291.54f,272.42f},
            new float[]{-248.69f,236.88f,-249.07f,263.77f},
            new float[]{-455.09f,165.97f,-479.41f,165.87f,-479.51f,163.17f},
            new float[]{418.92f,-970.52f,418.42f,-972.23f,443.02f,-964.73f},
            new float[]{425.49f,-918.64f,429.69f,-927.24f,443.79f,-930.84f},
            new float[]{433,-902.61f,433.30f,-902.58f,452.90f,-898.48f},
            new float[]{449.48f,-855.11f,450.86f,-855.46f,468.56f,-847.06f},
            new float[]{458.79f,-818.04f,464.02f,-817.30f,477.32f,-799.50f},
            new float[]{458,-766.87f,467.26f,-764.46f,478.46f,-750.46f},
            new float[]{457.07f,-721.52f,463.56f,-720.10f,475.36f,-702.90f},
            new float[]{439.81f,-674.43f,449.67f,-670.75f,462.67f,-659.85f},
            new float[]{424.82f,-637.46f,431.47f,-638.77f,437.57f,-618.97f},
            new float[]{422.11f,-607.11f,435.21f,-590.08f},
            new float[]{400.27f,-582.98f,401.22f,-582.45f,405.32f,-556.35f},
            new float[]{372.72f,-560.27f,374.08f,-558.42f,376.28f,-533.32f},
            new float[]{344.81f,-534.69f,346.80f,-532.63f,337.30f,-513.93f},
            new float[]{296.34f,-528.80f,306.14f,-503.10f},
            new float[]{267.62f,-510.85f,268.26f,-487.75f},
            new float[]{231.77f,-502.04f,232.42f,-496.11f,227.12f,-481.41f},
            new float[]{209.45f,-504.75f,210.42f,-499.74f,194.72f,-484.34f},
            new float[]{144.44f,-498.76f,144.14f,-491.94f,135.54f,-473.14f},
            new float[]{278.46f,-1081.99f,284.18f,-1089.68f,296.18f,-1102.98f},
            new float[]{126.01f,-1104.78f,125.97f,-1106.25f,120.07f,-1106.55f,119.17f,-1126.65f},
            new float[]{147.17f,-1105.98f,137.69f,-1105.73f,144.69f,-1122.33f},
            new float[]{167.05f,-1091.43f,167.07f,-1091.78f,176.07f,-1117.48f},
            new float[]{229.52f,-1090.12f,230.21f,-1091.39f,243.41f,-1114.59f},
            new float[]{254.84f,-1095.39f,255.35f,-1097.30f,281.15f,-1105.70f},
            new float[]{294.08f,-1067.41f,297,-1074.52f,312.60f,-1086.72f},
            new float[]{330.42f,-1054.96f,331.79f,-1055.86f,348.29f,-1060.56f},
            new float[]{364.90f,-1028.08f,365.46f,-1028.35f,381.46f,-1035.65f},
            new float[]{390.67f,-1000.67f,392.40f,-1001.44f,412.90f,-1000.54f},
            new float[]{189.49f,-1100.83f,209.57f,-1119.62f},
            new float[]{509.97f,-1112.58f,482.57f,-1114.93f},
            new float[]{519.45f,-1100.29f,516.08f,-1101.71f,495.38f,-1096.51f},
            new float[]{574.91f,-1026.73f,550.33f,-1022.18f},
            new float[]{597.22f,-1013,597.62f,-1011.70f,588.52f,-988.60f,580.92f,-968.40f},
            new float[]{597.22f,-1013,586.78f,-1008.07f,568.98f,-984.77f},
            new float[]{527.99f,-1081.31f,510.60f,-1085.30f},
            new float[]{613.49f,-1012.55f,611.02f,-985.16f},
            new float[]{584.08f,-1011.33f,561.82f,-1003.04f},
            new float[]{556.27f,-1041.30f,536.31f,-1060.22f},
            new float[]{504.50f,-1123.60f,485.15f,-1131.63f},
            new float[]{508.80f,-1131.09f,499.73f,-1142.74f,492.13f,-1152.64f},
            new float[]{531.56f,-1142.33f,531.75f,-1152.94f,533.35f,-1153.94f},
            new float[]{557.96f,-1116.87f,581.67f,-1125.69f,583.87f,-1125.49f},
            new float[]{540.42f,-1136.70f,550.60f,-1140.54f,559.80f,-1143.54f},
            new float[]{521.03f,-1141.98f,516.66f,-1150.20f,512.76f,-1157.50f},
            new float[]{-183.07f,-401.04f,-205.39f,-409.87f},
            new float[]{-169,-429.37f,-194.19f,-440.40f},
            new float[]{-183.88f,-480.67f,-203.88f,-493.15f},
            new float[]{-168.85f,-509.85f,-182.50f,-533.72f}
        };
        static readonly float[] Striping=new float[]{150.83f,601.26f,229.26f,15.40f,148.92f,617.66f,270.17f,15.40f,148.99f,634.06f,303.34f,15.40f,149.05f,650.46f,318.47f,15.40f,149.12f,666.86f,334.19f,15.40f,151.52f,683.26f,348.66f,15.40f,237.17f,699.66f,358.14f,15.40f,258.65f,716.06f,365.48f,15.40f,272.15f,732.46f,374.08f,15.40f,282.23f,748.86f,377.26f,15.40f,288.86f,765.26f,381.11f,15.40f,291.94f,781.66f,383.04f,15.40f,293.87f,798.06f,387.17f,15.40f,293.25f,814.46f,384.21f,15.40f,289.84f,830.86f,382.03f,15.40f,284.32f,847.26f,378.76f,15.40f,275.67f,863.66f,374.28f,15.40f,261.93f,880.06f,367.08f,15.40f,242.62f,896.46f,359.50f,15.40f,208.58f,912.86f,350.57f,15.40f,177.33f,929.26f,338.16f,15.40f,150.46f,945.66f,326.35f,15.40f,150.55f,962.06f,303.88f,15.40f,150.65f,978.46f,278.19f,15.40f,150.74f,994.86f,239.69f,15.40f,-283.95f,911.51f,-259.18f,9,-306.39f,927.91f,-233.20f,9,-321.89f,944.31f,-150.51f,9,-303.70f,960.71f,-141.99f,9,-280.98f,977.11f,-141.86f,9,-248.28f,993.51f,-149.45f,9,-366.92f,731.71f,-320,9,-371.96f,748.11f,-328.15f,9,-375.32f,764.51f,-325.55f,9,-378.13f,780.91f,-329.31f,9,-379.34f,797.31f,-330.21f,9,-378.99f,813.71f,-330.08f,9,-377.45f,830.11f,-327.92f,9,-374.36f,846.51f,-324.83f,9,-369.70f,862.91f,-325.30f,9,-363.71f,879.31f,-329.51f,9,-213.16f,600.07f,-149.64f,9,-262.05f,616.47f,-149.29f,9,-290.54f,632.87f,-148.95f,9,-310.86f,649.27f,-148.61f,9,-310.31f,665.67f,-201.87f,9,-286.36f,682.07f,-244.67f,9,211.13f,-59.46f,248.87f,12.48f,222.32f,-43.06f,260.71f,12.48f,236.60f,-26.66f,268.35f,12.48f,243.62f,-10.26f,272.65f,12.48f,245.11f,6.14f,274.47f,12.48f,241.63f,22.54f,272.38f,12.48f,232.13f,38.94f,267.44f,12.48f,212.38f,55.34f,257.59f,12.48f,217.36f,71.74f,241.16f,12.48f,230,-663.50f,289.64f,9.72f,155.32f,-647.10f,315.84f,9.72f,147.16f,-630.70f,300.84f,9.72f,147.14f,-614.30f,278.05f,9.72f,147.12f,-597.90f,246.69f,9.72f,-245.73f,-125.16f,-180.55f,15.05f,-272.87f,-108.76f,-164.18f,15.05f,-277.69f,-92.36f,-151.27f,15.05f,-288.01f,-75.96f,-151.33f,15.05f,-287.99f,-59.56f,-151.40f,15.05f,-254,-43.16f,-161.55f,15.05f,-254,-26.76f,-163.99f,15.05f,-254,-10.36f,-164.04f,15.05f,-254,6.04f,-164.08f,15.05f,-254,22.44f,-164.13f,15.05f,-254,38.84f,-164.18f,15.05f,-254,55.24f,-163.58f,15.05f,-286.99f,71.64f,-150.56f,15.05f,-287.03f,88.04f,-150.41f,15.05f,-279.23f,104.44f,-150.26f,15.05f,-271.80f,120.84f,-161.83f,15.05f,-246.25f,137.24f,-178.51f,15.05f,237.93f,128.93f,302.59f,12.40f,159.93f,145.33f,324.74f,12.40f,151.65f,161.73f,309.12f,12.40f,151.65f,178.13f,287.60f,12.40f,151.66f,194.53f,256.47f,12.40f,173.89f,-988.09f,208.15f,6.20f,174.09f,-971.69f,258.27f,6.20f,174.29f,-955.29f,284.92f,6.20f,174.49f,-938.89f,306.62f,6.20f,174.69f,-922.49f,321.72f,6.20f,174.89f,-906.09f,334.62f,6.20f,229.70f,-889.69f,345.61f,6.20f,250.67f,-873.29f,354.54f,6.20f,265.77f,-856.89f,361.24f,6.20f,275.45f,-840.49f,365.57f,6.20f,281.91f,-824.09f,369.62f,6.20f,285.81f,-807.69f,371.41f,6.20f,292.04f,-791.29f,372.44f,6.20f,305.14f,-774.89f,372.17f,6.20f,302.78f,-758.49f,370.95f,6.20f,297.53f,-742.09f,367.52f,6.20f,316.39f,-725.69f,362.35f,6.20f,-218.78f,723.20f,-151.84f,9,-246.95f,739.60f,-144.37f,9,-257.95f,756,-145.21f,9,-263.72f,772.40f,-145.63f,9,-273.30f,788.80f,-145.70f,9,-273.24f,805.20f,-145.76f,9,-273.18f,821.60f,-145.83f,9,-273.12f,838,-145.90f,9,-257.22f,854.40f,-145.96f,9,-245.12f,870.80f,-146.03f,9,-225.47f,887.20f,-150.18f,9,163.63f,740.76f,199.76f,9,158.87f,757.16f,222.26f,9,150.79f,773.56f,232.47f,9,150.88f,789.96f,237.45f,9,150.97f,806.36f,236.96f,9,157.35f,822.76f,229.31f,9,158.81f,839.16f,212.69f,9,-33.94f,433.34f,26.81f,6.20f,-36.18f,449.74f,26.83f,6.20f,-36.14f,466.14f,26.86f,6.20f,-36.10f,482.54f,26.89f,6.20f,-36.06f,498.94f,26.92f,6.20f,-36.02f,515.34f,26.94f,6.20f,-35.98f,531.74f,26.97f,6.20f,-35.94f,548.14f,29.61f,6.20f,-35.90f,564.54f,29.40f,6.20f};
        static readonly float[] Lifts=new float[]{161.89f,609.26f,15.40f,0,246.72f,695.26f,15.40f,0,304.92f,781.26f,15.40f,0,287.05f,867.26f,15.40f,0,163.50f,953.26f,15.40f,0,-279.12f,919.51f,9,0,-366.08f,809.31f,9,0,-220.17f,608.07f,9,0,256.28f,18.14f,12.48f,0,261.18f,-671.90f,9.72f,0,-238.91f,-117.16f,15.05f,0,-241,-31.16f,15.05f,0,-241,54.84f,15.05f,0,267.79f,120.53f,12.40f,0,-219.12f,731.20f,9,0,-260.20f,817.20f,9,0,175.41f,748.76f,9,0,171.79f,834.76f,9,0};
        static readonly Plan[] Plans={
            new Plan(new float[]{126.29f,525.38f,133.59f,525.38f,133.69f,549.68f,189.79f,549.68f,199.59f,550.48f,198.19f,563.18f,220.09f,565.98f,219.09f,570.78f,223.19f,571.58f,221.59f,578.78f,229.29f,580.58f,230.89f,573.18f,234.59f,573.98f,235.79f,568.98f,240.19f,570.08f,240.59f,568.98f,265.49f,577.08f,264.99f,578.38f,267.69f,579.48f,265.69f,583.98f,269.09f,585.38f,265.99f,592.28f,273.29f,595.58f,276.69f,588.78f,279.99f,590.28f,282.29f,585.68f,286.59f,587.78f,310.99f,602.58f,307.99f,606.88f,310.99f,608.98f,306.69f,614.68f,313.49f,619.68f,318.09f,613.78f,321.29f,615.98f,324.09f,612.08f,345.99f,631.18f,362.69f,649.78f,377.49f,669.78f,389.39f,690.08f,399.99f,713.28f,401.49f,717.38f,395.99f,719.28f,397.29f,722.58f,390.99f,725.28f,393.39f,733.08f,400.79f,730.68f,401.49f,733.08f,394.89f,735.38f,403.09f,768.18f,407.59f,767.78f,407.89f,769.78f,401.29f,770.88f,402.09f,779.28f,410.09f,778.38f,410.29f,781.78f,415.69f,781.28f,416.09f,787.18f,415.09f,815.48f,409.49f,815.08f,409.29f,818.18f,402.19f,817.58f,401.69f,826.38f,408.79f,827.08f,408.29f,834.38f,406.19f,833.98f,399.79f,865.78f,393.39f,864.08f,390.99f,871.98f,397.09f,874.08f,381.49f,910.48f,380.19f,909.78f,377.79f,914.28f,383.39f,917.38f,377.09f,928.38f,363.09f,947.88f,343.59f,969.68f,339.79f,965.98f,337.09f,968.38f,332.69f,963.38f,326.79f,969.08f,331.39f,974.08f,328.99f,976.48f,332.39f,980.28f,308.59f,998.08f,283.39f,1012.28f,281.19f,1007.48f,278.19f,1008.98f,275.29f,1002.88f,267.59f,1006.68f,270.29f,1012.88f,267.49f,1014.18f,269.39f,1018.98f,264.09f,1021.38f,237.19f,1029.98f,235.79f,1024.68f,232.59f,1025.28f,230.99f,1018.78f,222.69f,1020.88f,224.19f,1027.28f,220.39f,1027.98f,221.19f,1032.98f,216.09f,1033.58f,217.69f,1043.88f,215.29f,1046.78f,193.89f,1048.98f,134.09f,1049.68f,134.19f,1059.68f,131.69f,1060.38f,129.49f,1061.88f,127.89f,1063.98f,127.19f,1066.88f,127.79f,1069.78f,129.39f,1072.18f,131.59f,1073.58f,134.29f,1074.08f,134.39f,1077.08f,196.29f,1076.58f,205.69f,1075.38f,205.39f,1072.78f,221.39f,1071.08f,252.09f,1064.18f,280.89f,1053.88f,300.79f,1045.88f,301.69f,1049.68f,311.69f,1044.28f,308.59f,1041.88f,312.89f,1039.08f,321.59f,1053.68f,322.79f,1060.58f,329.39f,1068.78f,344.99f,1056.38f,359.49f,1042.58f,361.69f,1045.18f,405.29f,1005.68f,403.09f,1002.78f,428.89f,976.48f,422.39f,969.48f,408.39f,959.18f,415.99f,949.88f,428.19f,927.68f,441.89f,897.08f,449.09f,873.28f,455.89f,842.28f,459.69f,811.18f,459.49f,785.38f,455.99f,753.98f,450.29f,727.38f,443.99f,707.78f,437.29f,689.48f,429.69f,672.88f,413.69f,645.78f,402.19f,630.68f,407.29f,626.98f,401.99f,619.68f,396.69f,623.38f,389.89f,615.28f,408.39f,595.48f,414.09f,587.08f,385.29f,564.78f,386.49f,562.68f,339.79f,527.18f,337.29f,530.18f,320.29f,517.98f,312.89f,513.28f,305.69f,510.08f,296.59f,522.28f,288.29f,518.38f,281.79f,532.38f,271.89f,528.78f,257.69f,525.28f,259.19f,516.98f,251.39f,516.08f,247.59f,524.28f,199.79f,518.08f,199.79f,508.38f,189.79f,508.48f,189.89f,518.28f,139.79f,518.28f,139.69f,506.48f,127.39f,506.68f,127.49f,518.48f,126.29f,518.48f},new int[]{364},new int[]{177,2,3,4,5,6,6,7,8,11,9,10,11,12,13,13,14,15,16,17,18,18,19,20,20,21,22,23,24,25,27,28,29,29,30,31,32,33,34,40,41,42,45,43,44,49,47,48,50,51,52,53,54,55,57,58,59,59,60,61,63,64,65,68,66,67,69,70,71,75,76,77,77,78,79,80,81,82,84,85,86,86,87,88,89,90,91,93,94,95,95,96,97,98,99,100,100,101,102,104,105,106,109,111,108,111,109,110,113,111,112,111,113,114,114,115,116,116,117,118,102,119,120,84,125,126,125,123,124,130,128,129,126,130,131,131,132,133,134,135,136,141,68,140,65,141,63,56,143,144,55,144,145,40,146,147,150,38,149,37,150,151,151,152,153,158,156,157,161,159,160,165,162,163,163,164,165,165,166,167,15,169,172,169,170,171,173,174,175,177,178,179,180,181,0,173,3,4,9,11,8,23,20,22,32,29,31,43,45,42,47,49,46,50,52,53,62,59,61,66,68,65,69,71,72,80,77,79,89,86,88,98,95,97,93,100,102,107,114,106,108,114,107,108,111,114,104,116,118,92,120,121,123,125,122,128,130,127,131,133,134,134,136,137,68,141,65,143,56,57,149,38,148,151,153,154,156,158,155,159,161,158,162,165,161,169,171,172,173,175,176,177,179,180,180,0,1,13,8,11,20,23,18,29,32,27,42,45,40,55,50,53,59,62,57,139,69,72,77,80,75,86,89,84,95,98,93,116,106,114,106,116,104,125,84,122,130,126,127,74,134,137,63,142,57,148,39,147,36,154,155,34,158,161,26,165,167,169,15,168,3,173,176,1,177,180,2,177,1,8,13,6,25,18,23,27,32,34,40,45,46,50,55,49,57,62,63,73,138,72,75,80,82,84,89,91,100,93,98,104,118,103,91,121,122,82,131,134,36,151,154,165,26,161,173,4,172,3,176,177,172,6,13,18,25,16,145,46,49,140,69,139,120,93,102,119,103,118,83,131,82,34,155,158,6,172,4,172,13,15,167,25,26,145,49,55,120,92,93,119,102,103,16,168,15,121,91,92,168,16,167,122,84,91,25,167,16,126,83,84,161,26,27,131,83,126,161,27,34,134,75,82,155,34,35,134,74,75,155,35,36,73,74,137,151,36,37,138,73,137,150,37,38,139,72,138,148,38,39,69,140,68,40,147,39,142,63,141,46,146,40,143,57,142,46,145,146,144,55,56}),
            new Plan(new float[]{-493.51f,1092,-443.91f,1090.90f,-420.11f,1070.60f,-413.01f,1063.80f,-416.81f,1059.60f,-371.11f,1019.70f,-347.01f,1041,-344.81f,1038.40f,-323.61f,1057.10f,-317.01f,1061.50f,-311.41f,1054.70f,-313.11f,1053.30f,-305.51f,1040.40f,-291.21f,1048.90f,-269.71f,1058.80f,-251.31f,1065.30f,-219.41f,1073,-217.01f,1072.60f,-217.41f,1077.20f,-199.41f,1078.70f,-198.91f,1074.30f,-192.41f,1075,-192.71f,1079.70f,-179.81f,1080.20f,-168.11f,1079.90f,-168.11f,1075.60f,-132.01f,1075.60f,-131.71f,1079.80f,-110.71f,1079.60f,-110.71f,1075.60f,-102.41f,1075.60f,-101.81f,1058.10f,-111.21f,1057.70f,-111.21f,1038.10f,-186.01f,1038,-215.31f,1035.30f,-214.11f,1029.90f,-217.41f,1029.30f,-218.81f,1034.70f,-226.21f,1032.90f,-225.31f,1027.80f,-228.91f,1027.20f,-229.81f,1032.10f,-262.61f,1021.90f,-260.81f,1017,-263.71f,1015.80f,-265.71f,1020.60f,-272.41f,1017.30f,-270.51f,1012.90f,-276.81f,1009.90f,-276.11f,1008.10f,-302.61f,992.90f,-303.41f,994.30f,-306.21f,992.40f,-309.21f,996.60f,-315.71f,991.90f,-312.71f,987.70f,-315.21f,985.90f,-314.21f,984.50f,-327.61f,972.90f,-332.31f,977.80f,-357.01f,950.70f,-371.11f,931.50f,-373.01f,927.10f,-369.31f,924.80f,-377.21f,910.90f,-381.61f,913.40f,-395.41f,883,-390.71f,881.40f,-395.61f,866,-400.51f,867.50f,-407.61f,839.10f,-408.11f,834.70f,-402.71f,834.10f,-403.01f,830.80f,-395.91f,829.90f,-396.71f,821,-404.01f,821.90f,-404.21f,818.40f,-409.61f,818.80f,-409.81f,785.10f,-404.31f,785.50f,-404.01f,782.10f,-396.61f,782.80f,-395.61f,774,-403.11f,773.30f,-402.71f,769.80f,-408.11f,769.30f,-402.51f,740.80f,-401.11f,736,-396.21f,737.60f,-391.41f,722.50f,-396.41f,720.90f,-394.91f,716.30f,-382.61f,689.90f,-378.21f,692.50f,-370.91f,679.30f,-375.11f,676.60f,-372.11f,671.20f,-356.61f,649.30f,-340.81f,632,-319.51f,614.10f,-316.41f,618.20f,-304.31f,609.30f,-307.31f,605.30f,-303.11f,602.20f,-277.81f,587.80f,-275.71f,592.40f,-261.91f,586.20f,-263.81f,581.60f,-259.41f,579.70f,-236.81f,572.20f,-231.01f,570.80f,-230.01f,575.70f,-215.31f,572.50f,-216.31f,567.80f,-186.21f,564.30f,-186.51f,541.80f,-135.91f,541.40f,-130.61f,529.70f,-134.71f,527.70f,-142.81f,527.80f,-143.21f,509.60f,-137.91f,509.60f,-129.11f,497.40f,-121.21f,497.20f,-122.51f,458.60f,-89.81f,458.20f,-89.21f,403,-100.51f,403,-100.21f,446.30f,-121.91f,446.90f,-123.11f,361,-148.21f,361.10f,-147.51f,403.80f,-142.61f,403.80f,-142.71f,419.10f,-138.51f,419.20f,-138.41f,446.50f,-144.91f,446.70f,-144.61f,476.90f,-181.61f,526.70f,-186.91f,528.40f,-201.51f,528.70f,-222.01f,530.80f,-249.01f,536.60f,-275.91f,546.50f,-286.31f,551.50f,-297.11f,555.80f,-307.71f,561.70f,-315.11f,551,-313.81f,549.60f,-319.61f,543.10f,-327.31f,548.10f,-333.81f,553.60f,-347.51f,566.70f,-349.81f,564.30f,-374.61f,586.40f,-393.01f,603,-390.41f,605.90f,-402.51f,616.50f,-416.81f,631,-410.11f,638.10f,-408.41f,636.40f,-398.11f,644.70f,-403.01f,651.80f,-418.11f,677.50f,-429.11f,701.90f,-439.51f,735.30f,-444.01f,760.40f,-450.91f,759.80f,-452.71f,773,-453.41f,785.40f,-447.01f,786,-446.61f,817.80f,-453.71f,818.60f,-452.51f,831.90f,-450.61f,844.20f,-443.61f,843.60f,-437.71f,872.20f,-428.41f,901.30f,-416.51f,928.10f,-404.61f,948.90f,-397.61f,959.70f,-409.11f,967.70f,-414.71f,974,-408.11f,981.80f,-387.71f,999.80f,-390.01f,1002.60f,-376.31f,1014.90f,-420.91f,1055.30f,-424.91f,1050.90f,-446.61f,1070.70f,-493.61f,1070.70f},new int[]{388},new int[]{190,2,4,2,3,4,5,6,7,11,8,9,9,10,11,46,13,14,38,16,17,17,18,19,21,22,23,23,24,25,29,27,28,29,30,31,26,33,34,35,36,37,42,40,41,46,44,45,47,48,49,52,50,51,52,53,54,55,56,57,57,58,59,63,64,65,67,68,69,72,73,74,77,75,76,77,78,79,80,81,82,85,83,84,85,86,87,89,90,91,94,95,96,104,102,103,106,107,108,112,113,114,115,116,117,120,118,119,118,120,121,122,123,124,140,125,126,130,128,129,135,132,133,133,134,135,135,136,137,138,139,140,109,146,147,110,146,109,106,148,149,150,151,152,150,153,154,155,156,157,157,158,159,163,160,161,161,162,163,89,168,88,88,168,169,169,170,171,171,172,173,174,175,176,176,177,178,66,180,181,66,181,182,186,184,185,183,186,187,187,188,189,190,191,192,192,193,0,2,192,1,12,8,11,39,15,16,17,19,20,21,23,25,27,29,26,29,31,32,20,34,35,35,37,38,40,42,39,44,46,43,50,52,49,60,57,59,63,65,66,67,69,70,75,77,74,83,85,82,89,91,92,94,96,97,102,104,101,106,108,109,112,114,115,118,121,117,125,140,124,128,130,127,137,132,135,146,110,145,153,150,152,99,159,164,164,160,163,168,89,167,169,171,173,174,176,178,180,67,179,186,183,184,1,192,0,8,12,7,15,43,14,34,21,25,26,29,32,17,35,38,15,42,43,54,49,52,57,60,55,182,63,66,74,77,72,87,82,85,165,98,164,149,104,105,142,117,141,141,121,122,126,127,130,132,137,131,109,147,106,149,150,154,160,164,159,88,169,87,80,173,174,62,182,183,60,189,5,2,190,192,54,7,12,35,17,20,34,25,26,33,26,32,12,49,54,72,77,79,82,87,80,143,117,142,138,126,131,126,130,131,131,137,138,104,149,155,149,154,155,100,157,159,173,80,169,70,179,67,189,190,4,34,20,21,16,38,39,117,143,115,124,140,122,126,138,140,101,155,157,189,60,187,189,4,5,15,39,42,46,14,43,144,115,143,141,122,140,148,106,147,187,61,183,47,13,46,115,144,112,121,141,117,149,105,106,13,47,12,145,112,144,49,12,47,112,145,111,7,54,55,111,145,110,7,55,5,155,101,104,5,55,60,157,100,101,187,60,61,159,99,100,183,61,62,98,99,164,182,62,63,98,165,97,180,66,67,166,97,165,71,179,70,97,166,94,179,71,178,94,166,93,72,178,71,167,93,166,178,72,174,93,167,92,174,72,79,92,167,89,174,79,80,87,169,80}),
            new Plan(new float[]{108.23f,272.88f,122.73f,272.78f,122.73f,268.38f,131.73f,268.28f,131.83f,287.68f,183.33f,285.98f,215.03f,286.18f,247.73f,278.28f,275.53f,269.78f,297.93f,260.38f,314.03f,252.08f,322.53f,265.48f,329.63f,272.58f,337.23f,267.38f,358.23f,249.28f,360.53f,251.78f,403.43f,212.38f,401.13f,210.08f,421.23f,190.78f,427.33f,183.28f,420.03f,175.88f,408.13f,166.48f,418.03f,151.58f,432.33f,124.48f,438.83f,109.38f,449.93f,75.58f,455.83f,29.18f,456.83f,-1.22f,456.73f,-27.02f,454.73f,-42.52f,448.83f,-70.82f,442.33f,-89.72f,434.53f,-109.82f,426.33f,-126.72f,418.23f,-141.92f,407.83f,-158.52f,419.73f,-167.82f,426.33f,-175.32f,415.33f,-186.52f,399.83f,-200.52f,403.03f,-204.32f,359.23f,-243.82f,355.63f,-240.42f,329.13f,-262.62f,324.93f,-262.02f,319.43f,-256.32f,316.93f,-258.62f,309.83f,-246.12f,301.23f,-250.52f,300.23f,-249.12f,271.83f,-267.62f,256.03f,-272.22f,172.33f,-273.52f,148.93f,-273.32f,143.13f,-275.72f,148.93f,-248.12f,253.63f,-245.62f,302.63f,-215.12f,294.33f,-200.22f,307.93f,-192.32f,304.73f,-188.12f,307.83f,-185.92f,303.53f,-180.02f,310.23f,-175.12f,315.03f,-181.22f,318.13f,-179.02f,321.03f,-182.72f,342.63f,-163.62f,359.73f,-144.82f,370.33f,-152.42f,384.63f,-132.52f,397.73f,-109.82f,407.83f,-87.32f,395.93f,-81.92f,398.23f,-75.72f,394.13f,-74.12f,395.03f,-71.52f,387.33f,-68.82f,389.83f,-61.22f,397.43f,-63.72f,398.43f,-60.22f,403.23f,-61.62f,404.03f,-58.12f,399.93f,-56.62f,405.53f,-31.72f,410.43f,-32.22f,410.73f,-28.32f,405.43f,-27.62f,405.73f,-23.32f,411.53f,-23.92f,412.03f,-17.12f,406.53f,-16.42f,406.73f,-13.22f,401.03f,-12.92f,401.33f,21.38f,407.03f,21.78f,405.33f,36.58f,411.13f,37.08f,410.53f,40.78f,404.83f,40.18f,399.93f,65.08f,404.53f,66.18f,403.43f,70.08f,397.53f,68.18f,393.53f,83.28f,399.53f,85.18f,397.93f,90.58f,408.33f,94.88f,397.63f,117.88f,382.63f,143.08f,370.33f,160.38f,360.03f,152.18f,356.53f,156.18f,353.83f,153.68f,343.53f,165.18f,346.93f,168.28f,344.33f,171.48f,341.03f,167.98f,321.83f,185.18f,324.93f,188.98f,321.93f,191.18f,318.53f,186.88f,306.63f,196.38f,309.63f,200.48f,306.13f,202.98f,283.93f,216.18f,280.13f,217.88f,277.83f,212.78f,263.93f,219.48f,265.73f,223.58f,262.33f,225.18f,260.33f,220.98f,236.23f,229.28f,237.03f,233.58f,234.03f,234.38f,232.73f,229.38f,217.53f,233.08f,218.53f,237.58f,214.33f,238.48f,213.63f,232.08f,180.23f,235.98f,108.23f,236.58f},new int[]{284},new int[]{0,1,2,3,4,5,137,6,7,129,8,9,13,11,12,10,13,14,17,15,16,20,18,19,18,20,21,108,23,107,98,25,26,95,26,27,86,28,29,72,30,31,71,32,33,70,34,35,38,36,37,35,38,39,39,40,41,45,43,44,45,46,47,47,48,49,56,50,51,55,52,53,53,54,55,57,58,59,59,60,61,61,62,63,64,65,66,67,68,69,72,73,74,74,75,76,79,77,78,79,80,81,82,83,84,86,87,88,90,91,92,92,93,94,95,96,97,101,99,100,102,103,104,105,106,107,110,111,112,112,113,114,116,117,118,120,121,122,129,127,128,130,131,132,137,135,136,138,139,140,2,141,0,138,6,137,125,9,10,13,10,11,15,17,14,18,21,17,25,107,24,90,27,28,32,72,31,38,35,36,39,41,42,43,45,42,56,51,52,52,55,56,64,61,63,39,69,35,79,74,76,77,79,76,82,84,85,86,88,89,95,92,94,99,101,98,102,104,105,115,112,114,116,118,119,120,122,123,127,129,126,130,132,133,135,137,134,3,141,2,133,7,8,116,17,110,24,107,23,71,33,34,67,39,42,42,45,47,50,56,49,61,64,59,81,74,79,29,82,85,28,86,89,92,95,90,107,102,105,112,115,110,14,123,10,8,129,130,5,140,3,141,3,140,7,133,134,110,21,109,57,42,47,57,49,56,66,59,64,74,81,72,26,95,97,25,102,107,110,115,116,140,5,138,39,67,69,49,57,47,59,66,57,30,82,29,102,25,101,14,116,119,6,138,5,42,57,66,86,29,85,25,98,101,123,14,120,137,7,134,42,66,67,28,89,90,10,123,124,8,130,133,70,35,69,9,126,129,34,70,71,9,125,126,32,71,72,124,125,10,30,72,81,120,14,119,30,81,82,116,14,17,27,90,95,21,110,17,26,97,98,22,109,21,23,108,22,109,22,108}),
            new Plan(new float[]{-460.45f,84.67f,-436.95f,109.07f,-436.85f,132.37f,-451.65f,132.37f,-451.85f,158.37f,-437.05f,158.37f,-436.85f,190.27f,-443.85f,190.27f,-443.55f,218.77f,-445.85f,220.77f,-445.75f,230.17f,-437.05f,230.07f,-435.65f,228.67f,-404.35f,228.57f,-404.25f,221.07f,-353.75f,220.87f,-353.75f,235.87f,-328.55f,235.77f,-328.45f,220.87f,-287.85f,221.37f,-287.75f,233.37f,-281.05f,233.47f,-281.05f,236.97f,-255.55f,236.87f,-255.45f,221.87f,-207.65f,222.07f,-207.55f,236.87f,-182.05f,236.97f,-182.05f,230.67f,-159.05f,230.57f,-152.55f,237.27f,-152.35f,270.77f,-148.65f,278.87f,-148.15f,361.07f,-123.15f,360.97f,-121.55f,358.97f,-120.45f,354.37f,-120.75f,351.07f,-122.15f,348.17f,-123.45f,271.97f,-122.45f,215.37f,-129.75f,213.67f,-129.95f,197.07f,-163.15f,197.27f,-163.15f,191.47f,-174.05f,191.47f,-174.05f,194.57f,-226.05f,194.47f,-232.95f,188.17f,-236.25f,187.87f,-241.55f,186.47f,-247.05f,182.87f,-282.15f,147.97f,-267.95f,133.47f,-275.35f,126.27f,-289.55f,140.47f,-338.55f,91.57f,-344.75f,81.47f,-350.15f,67.97f,-351.55f,59.07f,-352.35f,45.47f,-352.35f,-36.93f,-351.95f,-43.33f,-349.75f,-54.73f,-345.15f,-66.23f,-339.55f,-76.23f,-335.35f,-81.43f,-290.85f,-126.33f,-276.25f,-111.43f,-268.75f,-119.03f,-283.75f,-133.63f,-247.45f,-170.63f,-243.25f,-173.13f,-238.95f,-174.63f,-234.45f,-175.03f,-224.05f,-184.83f,-131.75f,-185.23f,-131.55f,-194.43f,-124.45f,-194.33f,-124.25f,-205.53f,-157.85f,-205.53f,-157.85f,-208.53f,-184.35f,-208.43f,-184.25f,-223.13f,-209.85f,-222.93f,-209.85f,-208.23f,-257.75f,-207.93f,-257.45f,-223.33f,-282.95f,-222.83f,-282.95f,-220.13f,-289.05f,-219.93f,-289.25f,-207.93f,-330.55f,-207.63f,-330.45f,-222.73f,-355.55f,-222.43f,-355.65f,-221.13f,-380.35f,-220.83f,-380.35f,-214.73f,-362.15f,-214.93f,-362.15f,-211.33f,-355.55f,-211.23f,-355.65f,-207.53f,-406.85f,-207.23f,-406.85f,-215.13f,-437.05f,-214.73f,-438.95f,-216.63f,-447.75f,-216.73f,-447.75f,-208.03f,-445.75f,-206.13f,-445.65f,-174.83f,-438.45f,-175.13f,-438.25f,-149.33f,-450.05f,-149.13f,-450.05f,-142.03f,-452.85f,-142.03f,-452.75f,-117.13f,-438.15f,-117.23f,-437.85f,-91.33f,-460.95f,-67.63f,-154.35f,222.17f,-140.95f,234.97f,-141.25f,271.77f,-139.15f,271.87f,-139.25f,281.27f,-142.65f,281.47f,-142.85f,278.67f,-148.35f,266.37f,-148.45f,235.37f,-157.35f,227.07f,-182.05f,226.67f,-182.05f,222.07f},new int[]{238,262},new int[]{5,3,4,6,7,8,11,9,10,9,11,12,12,13,14,15,16,17,19,20,21,21,22,23,28,25,26,120,121,122,31,125,126,25,129,130,26,27,28,125,31,32,38,34,36,34,35,36,36,37,38,120,40,41,119,42,43,46,44,45,47,48,49,55,53,54,67,68,69,73,74,75,80,76,77,77,78,79,80,81,82,82,83,84,89,87,88,89,90,91,95,93,94,98,96,97,98,99,100,102,103,104,107,105,106,105,107,108,108,109,110,111,112,113,113,114,115,60,118,0,3,5,2,9,12,8,8,12,14,15,17,18,24,21,23,46,25,130,25,28,129,34,38,33,40,120,39,44,46,43,24,49,50,53,55,52,67,69,70,86,73,75,80,77,79,82,84,85,87,89,86,100,93,95,96,98,95,105,108,104,102,108,110,116,113,115,59,0,1,14,5,6,8,14,6,21,24,19,29,129,28,124,33,38,130,43,46,15,55,56,71,91,70,86,75,85,82,76,80,75,82,85,86,89,91,100,95,98,108,102,104,113,116,111,15,5,14,47,24,25,129,29,128,25,46,47,91,71,86,76,82,75,67,101,66,93,100,92,111,102,110,56,1,2,56,5,15,49,24,47,30,128,29,73,86,72,92,100,101,102,111,101,5,56,2,42,119,41,128,30,127,72,86,71,66,101,111,59,1,58,126,127,30,92,70,91,116,66,111,55,15,18,31,126,30,70,92,67,1,57,58,125,32,124,101,67,92,33,124,32,66,116,65,123,124,38,117,65,116,39,123,38,65,117,64,123,39,122,64,117,63,122,39,120,63,117,62,119,120,41,62,117,61,119,43,130,118,61,117,51,24,50,61,118,60,24,51,19,0,59,60,52,19,51,1,56,57,19,52,18,55,18,52}),
            new Plan(new float[]{122.94f,-1058.07f,125.24f,-1058.07f,125.44f,-1025.47f,183.14f,-1026.17f,190.44f,-1025.27f,190.14f,-1020.27f,197.04f,-1019.47f,197.44f,-1024.67f,207.24f,-1023.37f,233.44f,-1018.17f,231.84f,-1013.37f,235.74f,-1011.77f,233.14f,-1003.67f,245.14f,-1000.07f,247.44f,-1008.37f,252.54f,-1006.87f,253.94f,-1011.67f,257.74f,-1010.07f,282.04f,-998.57f,279.74f,-993.97f,282.54f,-992.37f,279.24f,-985.37f,286.04f,-981.67f,289.84f,-988.17f,292.54f,-986.67f,295.24f,-991.17f,319.84f,-973.47f,316.64f,-969.77f,322.44f,-964.77f,317.24f,-958.97f,323.44f,-953.47f,328.34f,-958.87f,331.04f,-956.67f,334.74f,-960.87f,354.64f,-938.97f,370.24f,-917.27f,365.74f,-914.87f,368.24f,-911.07f,361.64f,-907.07f,368.24f,-897.27f,374.24f,-900.77f,374.84f,-899.97f,378.94f,-902.07f,386.84f,-887.57f,393.64f,-870.27f,389.14f,-868.57f,390.34f,-865.37f,382.84f,-862.77f,385.14f,-855.17f,392.24f,-857.67f,393.34f,-854.47f,397.94f,-855.97f,404.94f,-827.27f,405.54f,-822.27f,400.84f,-821.87f,401.24f,-817.87f,393.44f,-817.27f,394.54f,-809.17f,402.24f,-810.07f,402.74f,-803.87f,407.44f,-804.17f,407.44f,-772.57f,402.34f,-773.17f,402.14f,-769.57f,394.64f,-770.17f,393.64f,-762.47f,401.04f,-761.67f,400.84f,-758.57f,405.54f,-757.97f,404.64f,-750.87f,400.64f,-730.77f,399.44f,-726.47f,394.74f,-728.27f,393.24f,-722.27f,384.94f,-724.87f,382.24f,-716.87f,389.74f,-714.37f,388.84f,-711.17f,394.34f,-709.47f,383.84f,-683.87f,373.94f,-663.87f,365.64f,-651.97f,349.14f,-630.87f,317.34f,-601.97f,314.34f,-606.07f,311.64f,-603.97f,306.94f,-609.87f,300.34f,-604.87f,304.54f,-599.37f,302.04f,-597.37f,305.04f,-593.77f,300.14f,-590.37f,280.04f,-577.97f,275.34f,-575.87f,273.34f,-580.47f,269.74f,-578.97f,267.04f,-585.37f,260.44f,-582.57f,259.54f,-582.07f,262.44f,-575.57f,256.74f,-572.97f,258.94f,-568.17f,231.84f,-559.37f,230.54f,-564.47f,224.64f,-562.97f,223.04f,-569.97f,214.94f,-567.97f,216.64f,-561.17f,213.14f,-560.67f,214.14f,-555.47f,207.44f,-554.07f,179.84f,-551.57f,179.84f,-556.97f,176.44f,-556.97f,176.44f,-564.07f,168.44f,-564.07f,168.34f,-556.87f,165.04f,-556.87f,164.94f,-551.57f,160.24f,-551.57f,160.14f,-554.87f,146.64f,-555.07f,146.74f,-541.47f,137.44f,-535.77f,138.74f,-532.97f,138.44f,-528.77f,131.34f,-528.77f,131.64f,-515.77f,126.74f,-515.77f,127.14f,-507.37f,160.24f,-507.67f,160.34f,-514.87f,188.44f,-515.47f,196.94f,-516.67f,197.74f,-508.87f,218.34f,-512.47f,219.54f,-507.27f,242.34f,-508.27f,273.14f,-518.57f,270.84f,-524.77f,297.44f,-537.27f,308.84f,-543.27f,316.74f,-530.47f,322.24f,-524.17f,332.04f,-530.77f,349.94f,-547.37f,352.34f,-544.57f,395.54f,-584.07f,393.34f,-586.87f,414.44f,-606.57f,419.84f,-613.27f,414.24f,-619.47f,401.44f,-628.07f,405.44f,-633.67f,419.04f,-656.67f,433.14f,-686.77f,442.24f,-715.27f,445.34f,-727.97f,437.84f,-729.57f,442.34f,-757.47f,449.84f,-756.57f,451.14f,-768.67f,451.54f,-780.57f,451.54f,-792.57f,450.04f,-819.27f,442.64f,-859.57f,439.94f,-869.67f,432.04f,-893.17f,422.94f,-913.37f,418.94f,-921.27f,404.64f,-945.07f,420.04f,-956.77f,411.54f,-968.07f,396.64f,-956.87f,387.04f,-968.67f,394.94f,-975.87f,400.74f,-970.87f,407.64f,-977.97f,377.64f,-1005.07f,380.14f,-1007.67f,336.94f,-1046.67f,334.24f,-1043.87f,326.04f,-1052.07f,319.54f,-1057.47f,303.04f,-1069.67f,298.04f,-1062.97f,289.94f,-1042.67f,272.54f,-1050.67f,255.54f,-1056.27f,241.44f,-1060.27f,216.44f,-1065.97f,203.64f,-1085.07f,122.54f,-1084.07f},new int[]{386},new int[]{1,2,3,7,5,6,9,10,11,11,12,13,14,15,16,18,19,20,23,21,22,23,24,25,26,27,28,31,29,30,31,32,33,35,36,37,37,38,39,40,41,42,44,45,46,49,47,48,49,50,51,53,54,55,55,56,57,58,59,60,61,62,63,66,64,65,66,67,68,71,72,73,76,74,75,76,77,78,83,84,85,88,86,87,88,89,90,93,94,95,95,96,97,97,98,99,99,100,101,102,103,104,107,105,106,107,108,109,111,112,113,113,114,115,116,117,118,119,120,121,122,123,124,125,126,127,127,128,129,127,130,131,111,133,110,133,134,135,135,136,137,137,138,139,92,140,141,144,142,143,141,144,145,145,146,147,151,149,150,149,151,152,70,158,69,71,158,70,156,157,158,159,160,161,61,162,163,52,164,165,44,166,167,35,169,170,173,171,172,175,176,177,178,179,180,186,183,185,183,184,185,16,187,188,3,190,191,1,191,192,192,0,1,190,3,4,5,7,4,14,11,13,21,23,20,29,31,28,40,37,39,47,49,46,58,55,57,64,66,63,74,76,73,86,88,85,99,95,97,105,107,104,116,113,115,119,121,122,122,124,125,130,127,129,102,137,139,144,141,142,145,147,148,149,152,148,159,69,158,162,159,161,51,165,166,42,168,169,171,173,170,175,177,178,178,180,181,183,186,182,9,188,189,3,191,1,190,4,7,11,14,9,25,20,23,33,28,31,42,37,40,51,46,49,55,58,53,68,63,66,78,73,76,90,85,88,95,99,93,109,104,107,113,116,111,118,119,122,131,125,127,135,110,133,137,102,135,83,145,148,158,71,156,60,163,164,34,173,174,174,175,178,182,186,181,8,190,7,190,8,189,9,14,16,20,25,18,28,33,26,37,42,35,46,51,44,53,58,60,63,68,61,73,78,71,85,90,83,93,99,101,104,109,102,111,116,118,131,122,125,101,139,140,90,141,145,68,159,61,43,167,168,26,178,181,9,189,8,79,155,78,141,90,91,140,93,101,131,118,122,109,135,102,173,35,170,187,17,186,188,9,16,118,131,111,17,187,16,132,111,131,18,186,17,133,111,132,25,186,18,110,135,109,186,25,181,139,101,102,26,181,25,140,92,93,33,178,26,141,91,92,178,33,174,145,83,90,174,33,34,82,83,148,173,34,35,152,82,148,169,35,42,82,152,81,168,42,43,153,81,152,167,43,44,81,153,80,166,44,51,154,80,153,165,51,52,80,154,79,164,52,53,155,79,154,164,53,60,156,78,155,61,163,60,78,156,71,162,61,159,69,159,68}),
            new Plan(new float[]{528.13f,-1101,521.33f,-1095.70f,540.93f,-1071.70f,547.73f,-1077.30f,558.43f,-1062.60f,550.93f,-1057.70f,562.63f,-1041.50f,568.73f,-1031.90f,575.63f,-1036.30f,590.93f,-1010.60f,599.83f,-1016,602.93f,-1010.60f,604.03f,-1009.70f,606.23f,-1009.60f,607.43f,-1010.30f,608.33f,-1012.50f,605.23f,-1019.20f,614.13f,-1024.70f,600.23f,-1047.10f,606.13f,-1051,606.33f,-1054.10f,604.63f,-1055.80f,602.53f,-1055.60f,597.03f,-1052.10f,583.53f,-1072.90f,586.63f,-1076.50f,587.73f,-1080.20f,587.73f,-1083.70f,586.23f,-1087.40f,579.63f,-1096.40f,575.83f,-1099,574.03f,-1099.40f,570.23f,-1099.20f,566.03f,-1097.10f,549.43f,-1116.90f,555.33f,-1122.90f,555.23f,-1125,553.83f,-1126.60f,550.93f,-1126.60f,545.33f,-1121.60f,535.03f,-1134.60f,527.93f,-1141.40f,523.33f,-1137.60f,520.33f,-1134.20f,515.43f,-1139.30f,513.03f,-1139.90f,511.73f,-1139.60f,511.03f,-1138.60f,511.03f,-1136.30f,516.33f,-1130.30f,508.53f,-1123},new int[]{102},new int[]{0,1,2,4,5,6,6,7,8,8,9,10,13,11,12,15,13,14,11,16,10,16,17,18,22,19,20,20,21,22,24,25,26,26,27,28,31,29,30,29,31,32,38,35,36,36,37,38,42,40,41,40,42,43,48,45,47,45,46,47,44,49,43,49,50,0,0,2,3,4,6,8,13,15,11,19,22,18,24,26,28,33,29,32,35,38,34,49,40,43,45,48,44,33,0,3,18,10,16,16,11,15,18,22,23,33,28,29,34,38,39,49,44,48,24,8,23,10,18,8,8,18,23,28,33,24,0,34,39,40,49,39,8,24,4,33,4,24,0,33,34,0,39,49,4,33,3}),
            new Plan(new float[]{-155.12f,-471.94f,-155.62f,-409.34f,-177.72f,-409.24f,-177.52f,-395.34f,-155.72f,-395.14f,-155.82f,-384.34f,-142.42f,-384.34f,-141.82f,-205.44f,-129.32f,-205.44f,-129.52f,-500.04f,-154.22f,-499.74f,-154.62f,-486.44f,-178.72f,-486.54f,-178.92f,-473.04f},new int[]{28},new int[]{1,2,3,4,5,6,6,7,8,9,10,11,11,12,13,1,3,4,6,8,9,0,11,13,6,1,4,1,6,9,11,0,9,1,9,0}),
            new Plan(new float[]{-108.29f,553.69f,-45.09f,583.19f,-45.99f,585.69f,-31.39f,585.69f,-31.39f,583.69f,23.21f,583.99f,23.21f,585.39f,37.71f,585.09f,37.31f,583.09f,96.21f,572.09f,124.31f,567.49f,125.01f,570.59f,134.01f,570.49f,133.71f,556.89f,123.71f,557.19f,96.41f,560.79f,35.21f,572.79f,35.01f,571.59f,23.11f,571.69f,23.11f,573.89f,-31.19f,574.29f,-31.29f,571.99f,-39.69f,571.99f,-40.49f,573.29f,-67.79f,562.29f,-131.09f,531.09f,-135.39f,540.19f},new int[]{54},new int[]{1,2,3,8,6,7,10,11,12,10,13,14,9,15,16,19,17,18,20,21,22,0,25,26,23,1,4,1,3,4,6,8,5,13,10,12,17,19,16,20,22,23,25,0,24,1,24,0,16,8,9,15,10,14,1,23,24,8,16,5,10,15,9,20,23,4,19,5,16,5,20,4,20,5,19}),
            new Plan(new float[]{109.23f,353.21f,110.23f,353.21f,110.43f,451.31f,109.23f,451.31f,109.33f,464.81f,110.63f,464.81f,111.13f,538.61f,122.73f,538.61f,122.83f,545.91f,123.43f,546.01f,123.73f,557.21f,133.73f,556.81f,133.63f,525.31f,122.33f,525.41f,122.33f,464.81f,123.33f,464.81f,123.43f,451.21f,122.43f,451.21f,122.03f,353.11f,122.73f,353.11f,122.73f,339.31f,121.83f,339.31f,121.53f,272.81f,109.53f,272.91f,110.43f,339.41f,109.13f,339.41f},new int[]{52},new int[]{2,3,4,13,6,7,7,8,9,9,10,11,7,12,13,17,15,16,18,19,20,24,22,23,1,25,0,2,4,5,12,9,11,15,17,14,18,20,21,22,24,21,25,1,24,14,2,5,9,12,7,1,17,18,18,21,24,17,1,2,6,13,5,17,2,14,1,18,24,14,5,13}),
            new Plan(new float[]{-129.73f,213.66f,-33.53f,236.16f,-33.53f,239.76f,-34.43f,239.76f,-34.43f,241.66f,-23.33f,241.66f,-23.33f,239.66f,-24.13f,239.66f,-24.23f,238.06f,36.57f,252.66f,36.57f,256.36f,35.57f,256.36f,35.57f,258.46f,46.87f,258.36f,46.87f,256.46f,46.07f,256.46f,46.07f,254.96f,108.27f,269.56f,108.27f,257.56f,46.07f,242.76f,46.07f,239.16f,46.97f,239.16f,46.97f,236.86f,35.37f,236.96f,35.37f,238.96f,36.47f,238.96f,36.57f,240.66f,-24.23f,226.16f,-24.13f,221.76f,-23.13f,221.76f,-23.13f,219.76f,-35.03f,219.86f,-34.93f,221.86f,-33.73f,221.96f,-33.73f,223.76f,-129.93f,201.16f},new int[]{72},new int[]{2,3,4,7,5,6,10,11,12,15,13,14,16,17,18,20,21,22,25,23,24,28,29,30,33,31,32,34,35,0,5,2,4,10,13,15,16,18,19,23,25,22,33,30,31,34,0,1,5,7,2,13,10,12,20,22,25,30,33,28,2,8,1,8,2,7,16,10,15,26,20,25,34,28,33,27,1,8,10,16,9,20,26,19,1,27,34,9,19,26,28,34,27,19,9,16,26,27,8,8,9,26})
        };
        static readonly Plan[] Aux={
            new Plan(new float[]{190.03f,1008.07f,219.49f,1005.04f,220.17f,1007.69f,236.26f,1004.39f,235.61f,1001.26f,263.17f,991.65f,294.24f,975.35f,315.92f,958.77f,318.42f,961.56f,321.58f,958.73f,320.21f,957.27f,325.64f,952.20f,326.93f,953.72f,330.61f,950.52f,329.42f,949.23f,336.88f,942.11f,335.19f,940.45f,351.54f,920.11f,359.67f,907.30f,377.57f,868.54f,381.74f,856.37f,387.14f,829.27f,390.94f,829.57f,392.56f,813.21f,388.64f,812.89f,388.92f,808.45f,391.85f,808.48f,391.88f,790.44f,388.60f,790.53f,386.38f,767.11f,380.85f,743.61f,384.72f,742.23f,383.42f,738.47f,381.26f,739.20f,378.83f,732.13f,380.96f,731.36f,379.51f,727.17f,376.29f,728.32f,362.79f,698.96f,364.41f,698,363.02f,695.22f,348.88f,675.51f,347.98f,676.22f,334.59f,659.94f,336.43f,658.25f,323.01f,645.69f,321.74f,647.08f,310.45f,636.95f,312.10f,634.56f,298.80f,625.02f,296.71f,627.43f,274.96f,614.69f,262.88f,609.13f,233.49f,599.22f,234.02f,596.36f,217.59f,592.71f,216.83f,595.79f,187.87f,592.74f,146.21f,592.54f,146.25f,600.23f,144.15f,600.18f,144.47f,681.29f,146.84f,681.30f,146.75f,688.70f,187.72f,688.61f,207.72f,692.18f,220.99f,696.46f,232.07f,701.96f,245.45f,710.58f,259.37f,722.99f,275.71f,745.26f,285.34f,769.10f,289.26f,795.72f,288.48f,816.24f,283.29f,838.10f,275.18f,856.10f,266.24f,869.04f,250.35f,885.06f,229.83f,899.91f,219.03f,904.94f,202.83f,909.63f,187.97f,912.09f,172.26f,912.14f,172.69f,931.93f,145.68f,931.95f,146.08f,1000.98f,148.26f,1000.84f,148.32f,1008.96f},new int[]{176},new int[]{4,2,3,77,6,7,10,8,9,14,12,13,14,15,16,19,75,18,73,20,21,24,22,23,28,26,27,71,29,30,33,31,32,34,35,36,38,39,40,40,41,42,43,44,45,47,48,49,67,51,52,53,54,55,59,57,58,59,60,61,62,63,64,81,82,83,86,84,85,86,87,0,2,4,1,6,78,5,8,10,7,12,14,11,75,19,74,22,24,21,26,28,25,31,33,30,34,36,37,38,40,42,43,45,46,47,49,50,65,53,56,53,55,56,62,57,59,59,61,62,56,64,65,80,81,83,84,86,83,83,0,1,79,4,5,7,10,11,11,14,16,73,21,24,72,25,28,29,72,28,30,33,34,70,38,42,69,43,46,68,47,50,66,53,65,64,57,62,1,80,83,0,83,86,16,7,11,74,20,73,72,24,25,30,34,37,69,42,43,53,66,52,57,64,56,80,4,79,80,1,4,37,71,30,70,37,38,67,52,66,5,78,79,29,71,72,51,67,50,6,77,78,68,50,67,7,16,77,47,68,46,77,16,76,46,68,69,17,76,16,42,69,70,76,17,75,37,70,71,18,75,17,24,72,73,20,74,19}),
            new Plan(new float[]{-304.72f,966.12f,-288.08f,978.49f,-267.23f,990.29f,-249.66f,998.04f,-227.92f,1005.56f,-208.58f,1009.72f,-182.13f,1012.32f,-144.62f,1012.04f,-144.76f,992.40f,-137.04f,992.52f,-137.35f,953.99f,-139.23f,953.78f,-140.67f,949.15f,-145.93f,943.28f,-147.07f,937.66f,-149.69f,935.86f,-185.17f,936.13f,-200.99f,934.29f,-228.16f,925.46f,-253.74f,909.99f,-264.42f,900.85f,-267.74f,904.83f,-271.96f,901.64f,-273.68f,903.31f,-278.80f,903.66f,-284.56f,906.14f,-313.41f,927.22f,-328.74f,944.47f},new int[]{56},new int[]{18,1,2,17,4,5,16,8,11,6,7,8,11,9,10,11,12,13,13,14,15,19,20,21,21,22,23,23,24,25,0,26,27,25,1,19,8,16,6,9,11,8,13,15,16,25,19,21,21,23,25,0,25,26,6,16,5,11,13,16,1,25,0,17,5,16,18,4,17,1,18,19,4,18,3,3,18,2}),
            new Plan(new float[]{-345.19f,901.08f,-348.32f,893.91f,-330.44f,885.71f,-309.33f,870.89f,-313.47f,860.74f,-320.01f,863.43f,-323.46f,855.03f,-317.86f,852.53f,-320.44f,844.85f,-325.35f,818.12f,-325.60f,785.76f,-317.73f,751.46f,-323.53f,748.93f,-320.11f,741.39f,-314.32f,743.82f,-309.92f,733.30f,-329.52f,718.86f,-361.12f,705.35f,-365.33f,712.63f,-375.62f,742.59f,-382.36f,775.47f,-384.10f,794.79f,-383.47f,823.50f,-378.81f,848.31f,-371.85f,872.41f,-356.94f,906.56f},new int[]{52},new int[]{5,2,3,3,4,5,6,7,8,10,11,12,13,14,15,18,16,17,16,18,19,8,23,6,24,6,23,1,24,25,25,0,1,6,2,5,23,9,22,16,13,15,12,20,10,2,24,1,24,2,6,16,12,13,9,23,8,22,9,21,16,19,12,10,21,9,20,12,19,21,10,20}),
            new Plan(new float[]{-315.93f,673.91f,-311.68f,670.16f,-299.03f,684.33f,-294.32f,680.26f,-273.84f,702.99f,-267.55f,697.79f,-264.23f,701.95f,-247.20f,689.01f,-234.76f,681.69f,-222.45f,676,-208.16f,671.34f,-179.24f,667.10f,-152.46f,667.01f,-152.03f,660.95f,-143.66f,661.03f,-145.12f,591.41f,-183.03f,591.37f,-207.16f,594.06f,-226.34f,597.94f,-249.73f,605.80f,-271.06f,615.35f,-289.34f,626.17f,-302.77f,635.99f,-329.31f,659.11f},new int[]{48},new int[]{1,2,3,3,4,5,5,6,7,11,12,13,13,14,15,11,16,17,10,19,9,22,3,21,1,22,23,23,0,1,3,5,7,16,11,13,16,13,15,7,21,3,3,22,1,20,8,19,11,17,10,21,7,20,8,20,7,18,10,17,9,19,8,19,10,18}),
            new Plan(new float[]{230.24f,83.91f,244.49f,75.21f,260.38f,59.66f,270.17f,44.68f,274.15f,35,278.02f,19.30f,279,7.37f,308.85f,7.26f,308.86f,2.49f,278.95f,2.59f,278.20f,-6.79f,274.27f,-25.09f,263.25f,-48.75f,251.25f,-64.04f,241.50f,-72.49f,230.45f,-79.74f,215.97f,-86.20f,202.61f,-49.93f,214.01f,-44.07f,227.07f,-32.68f,235.33f,-19.99f,238.64f,-11.32f,240.72f,-0.14f,240.11f,12.06f,236.35f,23.55f,232.43f,30.58f,226.08f,39.25f,219.26f,45.03f,206.14f,50.95f,217.69f,88.99f},new int[]{60},new int[]{3,25,2,24,3,4,23,5,6,6,7,8,13,19,12,19,13,18,18,15,17,15,16,17,0,28,29,3,24,25,23,4,5,6,8,9,20,12,19,15,18,14,28,0,27,4,23,24,12,20,11,14,18,13,1,27,0,21,11,20,27,1,26,11,21,10,2,26,1,22,10,21,26,2,25,10,22,9,22,23,6,9,22,6}),
            new Plan(new float[]{178.81f,-579.09f,205.77f,-581.76f,224.77f,-585.64f,248.12f,-593.39f,265.75f,-601.43f,286.80f,-614.07f,300.28f,-623.95f,324.09f,-644.90f,310.98f,-659.66f,304.52f,-653.86f,276.74f,-685.05f,270.55f,-687.64f,265.01f,-685.61f,260.22f,-690.50f,249.96f,-680.75f,231.10f,-669.19f,220.92f,-664.48f,199.33f,-657.48f,170.45f,-654.44f,150.84f,-654.89f,150.84f,-648.51f,147.19f,-647.76f,144.29f,-645.48f,142.47f,-641.06f,142.39f,-579.11f},new int[]{50},new int[]{16,2,3,15,4,5,9,5,6,9,7,8,12,10,11,12,13,14,18,19,20,20,21,22,0,23,24,17,2,16,4,16,3,7,9,6,10,12,9,5,14,15,23,18,20,23,20,22,5,9,14,14,9,12,23,0,18,4,15,16,1,18,0,2,17,1,18,1,17}),
            new Plan(new float[]{162.86f,91.34f,164.23f,94.40f,170.75f,92.95f,171.63f,89.08f,186.17f,84.71f,178.77f,55.96f,181.15f,55.23f,181.92f,57.43f,190.50f,55.03f,189.96f,52.81f,195,51.76f,190.47f,39.60f,186.66f,23.67f,184.46f,-1.77f,216.42f,-2.41f,216.43f,-0.96f,230.59f,-0.96f,230.62f,-25.50f,185.29f,-23.67f,187.21f,-40.86f,193.85f,-63.73f,187.52f,-65.56f,188.82f,-69.99f,186.83f,-70.56f,188.20f,-78.40f,171.75f,-82.60f,169.49f,-72.78f,154.19f,-76.07f,150.51f,-66.69f,148.64f,-54.96f,143.60f,-50.62f,141.94f,-53.84f,138.07f,-56.36f,134.07f,-56.13f,131.26f,-54.34f,129.83f,-49.55f,128.54f,-49.52f,128.03f,-37.75f,127.17f,-37.71f,127.23f,-32.92f,126.28f,-32.84f,126.40f,-27.40f,128.53f,-27.40f,130.75f,25.30f,149.55f,94.79f},new int[]{90},new int[]{0,1,2,3,4,5,9,7,8,9,10,11,14,15,16,14,17,18,19,20,21,21,22,23,23,24,25,26,27,28,35,32,33,35,33,34,35,36,37,37,38,39,39,40,41,5,44,0,0,2,3,7,9,6,5,11,12,17,14,16,23,26,21,26,23,25,26,28,29,32,35,31,30,35,37,42,39,41,44,5,43,0,3,5,11,6,9,13,14,18,21,26,19,43,13,42,31,35,30,39,42,37,12,43,5,11,5,6,29,19,26,30,37,42,13,43,12,19,29,18,18,42,13,30,18,29,42,18,30}),
            new Plan(new float[]{-390.91f,66.98f,-373.44f,66.84f,-373.36f,57.81f,-366.24f,55.12f,-365.87f,-50.60f,-391.49f,-47.91f},new int[]{12},new int[]{0,1,2,5,3,4,2,5,0,3,5,2}),
            new Plan(new float[]{-29.84f,120,-29.99f,122.95f,-13.91f,122.80f,-13.76f,120.74f,0.69f,120.45f,0.98f,124.57f,35.49f,124.13f,34.66f,55.83f,29.62f,55.79f,29.60f,44.14f,17.94f,44.14f,18.32f,27.24f,16.95f,27.21f,16.91f,28.72f,12.33f,29.17f,12.48f,27.24f,10.42f,26.51f,-1.67f,25.33f,-14.21f,27.54f,-13.82f,29.20f,-18.22f,29.22f,-18.19f,27.83f,-19.51f,27.83f,-19.69f,45.96f,-30.58f,45.82f,-29.84f,116.31f,-36.92f,116.47f,-36.77f,120.15f},new int[]{56},new int[]{0,1,2,4,5,6,6,7,8,8,9,10,13,11,12,14,15,16,19,17,18,20,21,22,23,24,25,0,26,27,0,2,3,4,6,8,11,13,10,17,14,16,20,22,23,26,0,25,8,23,4,23,8,10,10,13,14,23,17,19,19,20,23,3,25,0,17,23,10,17,10,14,3,23,25,4,23,3}),
            new Plan(new float[]{30.06f,-48.81f,30.03f,-138.98f,18.31f,-138.92f,18.32f,-136.19f,4.35f,-136.14f,4.36f,-139.03f,23.49f,-139.13f,23.48f,-142.62f,3.75f,-142.53f,3.90f,-172.84f,0.17f,-172.84f,-0.63f,-168.95f,-0.66f,-142.50f,-22.15f,-142.51f,-22.11f,-138.96f,-1.21f,-138.93f,-1.20f,-136.08f,-11.81f,-136.04f,-11.82f,-138.72f,-25.05f,-138.70f,-25.26f,-48.88f},new int[]{42},new int[]{3,1,2,5,6,7,11,9,10,8,11,12,15,13,14,17,18,19,4,20,0,1,3,0,5,7,8,9,11,8,13,15,12,20,17,19,0,3,4,12,5,8,5,12,15,20,16,17,5,15,4,20,4,16,16,4,15}),
            new Plan(new float[]{109.92f,421.21f,109.93f,393.04f,97.06f,393.11f,97.19f,421.23f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-273.98f,116.41f,-280.24f,122.47f,-267.98f,133.51f,-265.94f,137.07f,-259.49f,130.79f,-243.20f,146.84f,-181.38f,146.66f,-145.50f,111.37f,-145.97f,58.98f,-144.68f,52.71f,-159.52f,52.88f,-159.25f,-39.06f,-146.78f,-39.24f,-146.54f,-97.75f,-182.60f,-133.87f,-244.05f,-133.65f,-261.02f,-116.13f,-266.97f,-122.07f,-268.73f,-118.98f,-280.89f,-107.76f,-274.96f,-101.70f,-292.72f,-84.07f,-292.66f,-38.47f,-273.51f,-38.65f,-273.71f,-7.41f,-282.67f,-7.33f,-282.76f,22.04f,-273.44f,21.94f,-273.78f,53.27f,-291.64f,53.38f,-291.76f,98.47f},new int[]{62},new int[]{0,1,2,2,3,4,4,5,6,10,7,8,8,9,10,11,12,13,16,14,15,16,17,18,18,19,20,23,21,22,27,25,26,28,29,30,0,2,4,7,10,6,14,11,13,16,18,20,21,23,20,25,27,24,28,30,0,6,10,4,14,16,11,23,16,20,11,27,10,4,28,0,28,4,10,16,23,11,28,10,27,24,11,23,27,11,24}),
            new Plan(new float[]{187.25f,215.34f,210.46f,213.01f,230.62f,208.58f,253.62f,200.95f,271.49f,192.96f,292.06f,180.97f,307.37f,169.69f,332.35f,146.87f,319.37f,132.11f,315.35f,135.90f,302.43f,121.79f,303.93f,120.15f,284.84f,106.47f,282.83f,109.17f,275.80f,101.84f,270.11f,107.43f,265.84f,103.24f,249.65f,116.84f,237.97f,123.67f,225.67f,129.73f,212.40f,133.87f,199.41f,137.28f,183.08f,138.98f,155.44f,139.04f,155.26f,144.85f,146.95f,144.85f,146.96f,215.79f},new int[]{54},new int[]{21,1,2,6,10,5,10,6,9,9,7,8,10,11,12,13,14,15,15,16,17,22,23,24,24,25,26,22,0,1,17,10,13,7,9,6,13,10,12,13,15,17,0,22,24,0,24,26,10,17,5,18,5,17,5,18,4,1,21,22,19,4,18,4,19,3,20,21,2,20,3,19,3,20,2}),
            new Plan(new float[]{192.33f,-899.77f,214.06f,-892.70f,230.88f,-883.73f,250.03f,-867.70f,263.69f,-852.13f,274.88f,-831.75f,280.96f,-810.09f,282.36f,-786.87f,302.04f,-786.29f,297.08f,-751.96f,288.21f,-733.61f,358.58f,-700.90f,371.18f,-736.60f,375.91f,-759.28f,377.53f,-785.40f,375.29f,-820.75f,366.40f,-856.70f,356.90f,-879.92f,343.54f,-902.35f,318.37f,-934.35f,300.78f,-950.77f,264.66f,-973.73f,249.20f,-981.52f,206.10f,-993.54f,169.08f,-997.30f,170.26f,-900.09f},new int[]{52},new int[]{6,7,8,9,10,11,8,13,14,8,14,15,4,17,18,20,3,19,2,20,21,0,22,23,0,24,25,16,8,15,12,9,11,9,13,8,5,17,4,22,1,21,24,0,23,8,16,6,13,9,12,4,19,3,22,0,1,6,16,5,2,21,1,17,5,16,20,2,3,19,4,18}),
            new Plan(new float[]{-248.18f,874.55f,-230.23f,890.04f,-214.07f,898.34f,-199.47f,903.73f,-184.66f,906.42f,-167.61f,905.53f,-160.29f,902.97f,-150.88f,896.21f,-145.95f,889.36f,-142.91f,882.85f,-141.34f,874.10f,-140.90f,763.69f,-139.46f,735.60f,-143.85f,731.76f,-145.03f,725.19f,-148.14f,720.07f,-153.35f,716.33f,-174.37f,714.49f,-197.75f,714.86f,-213.83f,716.69f,-225.89f,720.53f,-238.69f,726.56f,-249.10f,734.87f,-257.24f,744.46f,-265.82f,760.91f,-270.76f,781.65f,-278.03f,782.09f,-277.81f,843.36f,-267.48f,843.36f,-260.97f,857.49f},new int[]{60},new int[]{10,1,2,10,3,4,8,5,6,6,7,8,8,9,10,11,12,13,16,14,15,13,16,17,11,18,19,22,20,21,20,22,23,11,24,25,28,26,27,10,29,0,10,2,3,10,5,8,29,10,11,14,16,13,11,17,18,11,23,24,26,28,25,10,0,1,5,10,4,17,11,13,23,11,20,29,11,28,20,11,19,25,28,11}),
            new Plan(new float[]{184.52f,860.37f,192.52f,858.93f,203.19f,853.57f,228.61f,831.64f,240.42f,815.62f,242.17f,803.01f,242.15f,785.65f,238.04f,774.18f,231.26f,760.74f,222.85f,750.48f,212.82f,741.92f,199.55f,735.43f,184.39f,732.12f,158.58f,732.05f,159.06f,744.13f,156.18f,744.75f,154.01f,748.76f,154.23f,760.17f,146.02f,760.56f,146.38f,826.30f,154.06f,826.12f,154.13f,842.64f,152.56f,858.27f},new int[]{46},new int[]{20,1,2,5,3,4,7,5,6,9,17,8,12,17,11,17,12,14,12,13,14,14,15,16,20,18,19,21,22,0,20,2,3,8,17,7,17,14,16,11,17,10,18,20,17,20,21,0,7,20,5,10,17,9,1,20,0,20,7,17,5,20,3}),
            new Plan(new float[]{-31.27f,571.99f,-31.27f,570.46f,34.03f,570.33f,34.40f,541.09f,31.69f,541.01f,31.49f,424.60f,-38.64f,425.28f,-38.63f,442.09f,-40.90f,442.07f,-40.59f,570.50f,-37.50f,570.49f,-37.47f,572},new int[]{24},new int[]{4,2,3,7,5,6,7,8,9,1,11,0,2,4,1,5,7,4,7,9,10,11,1,10,1,4,7,7,10,1}),
            new Plan(new float[]{29.73f,-101.31f,29.90f,-136.16f,-24.88f,-135.81f,-24.82f,-101.08f},new int[]{8},new int[]{0,1,2,2,3,0})
        };
        static readonly Plan[] Base={
            new Plan(new float[]{133.59f,525.38f,133.69f,549.68f,189.79f,549.68f,199.59f,550.48f,198.19f,563.18f,220.09f,565.98f,219.09f,570.78f,223.19f,571.58f,221.59f,578.78f,229.29f,580.58f,230.89f,573.18f,234.59f,573.98f,235.79f,568.98f,240.19f,570.08f,240.59f,568.98f,265.49f,577.08f,264.99f,578.38f,267.69f,579.48f,265.69f,583.98f,269.09f,585.38f,265.99f,592.28f,273.29f,595.58f,276.69f,588.78f,279.99f,590.28f,282.29f,585.68f,286.59f,587.78f,310.99f,602.58f,307.99f,606.88f,310.99f,608.98f,306.69f,614.68f,313.49f,619.68f,318.09f,613.78f,321.29f,615.98f,324.09f,612.08f,345.99f,631.18f,362.69f,649.78f,377.49f,669.78f,389.39f,690.08f,399.99f,713.28f,401.49f,717.38f,395.99f,719.28f,397.29f,722.58f,390.99f,725.28f,393.39f,733.08f,400.79f,730.68f,401.49f,733.08f,394.89f,735.38f,403.09f,768.18f,407.59f,767.78f,407.89f,769.78f,401.29f,770.88f,402.09f,779.28f,410.09f,778.38f,410.29f,781.78f,415.69f,781.28f,416.09f,787.18f,415.09f,815.48f,409.49f,815.08f,409.29f,818.18f,403.03f,817.65f,402.17f,826.42f,408.79f,827.08f,408.29f,834.38f,406.19f,833.98f,399.79f,865.78f,394.09f,864.26f,391.19f,872.04f,397.09f,874.08f,381.49f,910.48f,380.19f,909.78f,377.79f,914.28f,383.39f,917.38f,377.09f,928.38f,363.09f,947.88f,343.59f,969.68f,339.79f,965.98f,337.09f,968.38f,332.69f,963.38f,326.79f,969.08f,331.39f,974.08f,328.99f,976.48f,332.39f,980.28f,308.59f,998.08f,283.39f,1012.28f,281.19f,1007.48f,278.19f,1008.98f,275.29f,1002.88f,267.59f,1006.68f,270.29f,1012.88f,267.49f,1014.18f,269.39f,1018.98f,264.09f,1021.38f,237.19f,1029.98f,235.79f,1024.68f,232.59f,1025.28f,230.99f,1018.78f,222.69f,1020.88f,224.19f,1027.28f,220.39f,1027.98f,221.19f,1032.98f,216.09f,1033.58f,217.69f,1043.88f,215.29f,1046.78f,193.89f,1048.98f,134.09f,1049.68f,134.19f,1059.68f,131.69f,1060.38f,129.49f,1061.88f,127.89f,1063.98f,127.19f,1066.88f,127.79f,1069.78f,129.39f,1072.18f,131.59f,1073.58f,134.29f,1074.08f,134.39f,1077.08f,196.29f,1076.58f,205.69f,1075.38f,205.39f,1072.78f,221.39f,1071.08f,252.09f,1064.18f,280.89f,1053.88f,300.79f,1045.88f,301.69f,1049.68f,311.69f,1044.28f,308.59f,1041.88f,312.89f,1039.08f,321.59f,1053.68f,322.79f,1060.58f,329.39f,1068.78f,344.99f,1056.38f,359.49f,1042.58f,361.69f,1045.18f,405.29f,1005.68f,403.09f,1002.78f,428.89f,976.48f,422.39f,969.48f,408.39f,959.18f,415.99f,949.88f,428.19f,927.68f,441.89f,897.08f,449.09f,873.28f,455.89f,842.28f,459.69f,811.18f,459.49f,785.38f,455.99f,753.98f,450.29f,727.38f,443.99f,707.78f,437.29f,689.48f,429.69f,672.88f,413.69f,645.78f,402.19f,630.68f,407.29f,626.98f,401.99f,619.68f,396.69f,623.38f,389.89f,615.28f,408.39f,595.48f,414.09f,587.08f,385.29f,564.78f,386.49f,562.68f,339.79f,527.18f,337.29f,530.18f,320.29f,517.98f,312.89f,513.28f,305.69f,510.08f,296.59f,522.28f,288.29f,518.38f,281.79f,532.38f,271.89f,528.78f,257.69f,525.28f,259.19f,516.98f,251.39f,516.08f,247.59f,524.28f,199.79f,518.08f,199.79f,508.38f,189.79f,508.48f,189.89f,518.28f,139.79f,518.28f,139.69f,506.48f,127.39f,506.68f,127.49f,518.48f,126.29f,518.48f,126.29f,525.38f},new int[]{364},new int[]{176,1,2,3,4,5,5,6,7,10,8,9,10,11,12,12,13,14,15,16,17,17,18,19,19,20,21,22,23,24,26,27,28,28,29,30,31,32,33,39,40,41,44,42,43,48,46,47,49,50,51,52,53,54,56,57,58,58,59,60,62,63,64,67,65,66,68,69,70,74,75,76,76,77,78,79,80,81,83,84,85,85,86,87,88,89,90,92,93,94,94,95,96,97,98,99,99,100,101,103,104,105,108,110,107,110,108,109,112,110,111,110,112,113,113,114,115,115,116,117,101,118,119,83,124,125,124,122,123,129,127,128,125,129,130,130,131,132,133,134,135,140,67,139,64,140,62,55,142,143,54,143,144,39,145,146,149,37,148,36,149,150,150,151,152,157,155,156,160,158,159,164,161,162,162,163,164,164,165,166,14,168,171,168,169,170,172,173,174,176,177,178,179,180,181,172,2,3,8,10,7,22,19,21,31,28,30,42,44,41,46,48,45,49,51,52,61,58,60,65,67,64,68,70,71,79,76,78,88,85,87,97,94,96,92,99,101,106,113,105,107,113,106,107,110,113,103,115,117,91,119,120,122,124,121,127,129,126,130,132,133,133,135,136,67,140,64,142,55,56,148,37,147,150,152,153,155,157,154,158,160,157,161,164,160,168,170,171,172,174,175,176,178,179,179,181,0,12,7,10,19,22,17,28,31,26,41,44,39,54,49,52,58,61,56,138,68,71,76,79,74,85,88,83,94,97,92,115,105,113,105,115,103,124,83,121,129,125,126,73,133,136,62,141,56,147,38,146,35,153,154,33,157,160,25,164,166,168,14,167,2,172,175,0,176,179,1,176,0,7,12,5,24,17,22,26,31,33,39,44,45,49,54,48,56,61,62,72,137,71,74,79,81,83,88,90,99,92,97,103,117,102,90,120,121,81,130,133,35,150,153,164,25,160,172,3,171,2,175,176,171,5,12,17,24,15,144,45,48,139,68,138,119,92,101,118,102,117,82,130,81,33,154,157,5,171,3,171,12,14,166,24,25,144,48,54,119,91,92,118,101,102,15,167,14,120,90,91,167,15,166,121,83,90,24,166,15,125,82,83,160,25,26,130,82,125,160,26,33,133,74,81,154,33,34,133,73,74,154,34,35,72,73,136,150,35,36,137,72,136,149,36,37,138,71,137,147,37,38,68,139,67,39,146,38,141,62,140,45,145,39,142,56,141,45,144,145,143,54,55}),
            new Plan(new float[]{-443.91f,1090.90f,-420.11f,1070.60f,-413.01f,1063.80f,-416.81f,1059.60f,-371.11f,1019.70f,-347.01f,1041,-344.81f,1038.40f,-323.61f,1057.10f,-317.01f,1061.50f,-311.41f,1054.70f,-313.11f,1053.30f,-305.51f,1040.40f,-291.21f,1048.90f,-269.71f,1058.80f,-251.31f,1065.30f,-219.41f,1073,-217.01f,1072.60f,-217.41f,1077.20f,-199.41f,1078.70f,-198.91f,1074.30f,-192.41f,1075,-192.71f,1079.70f,-179.81f,1080.20f,-168.11f,1079.90f,-168.11f,1075.60f,-132.01f,1075.60f,-131.71f,1079.80f,-110.71f,1079.60f,-110.71f,1075.60f,-102.41f,1075.60f,-101.81f,1058.10f,-111.21f,1057.70f,-111.21f,1038.10f,-186.01f,1038,-215.31f,1035.30f,-214.11f,1029.90f,-217.41f,1029.30f,-218.81f,1034.70f,-226.21f,1032.90f,-225.31f,1027.80f,-228.91f,1027.20f,-229.81f,1032.10f,-262.61f,1021.90f,-260.81f,1017,-263.71f,1015.80f,-265.71f,1020.60f,-272.41f,1017.30f,-270.51f,1012.90f,-276.81f,1009.90f,-276.11f,1008.10f,-302.61f,992.90f,-303.41f,994.30f,-306.21f,992.40f,-309.21f,996.60f,-315.71f,991.90f,-312.71f,987.70f,-315.21f,985.90f,-314.21f,984.50f,-327.61f,972.90f,-332.31f,977.80f,-357.01f,950.70f,-371.11f,931.50f,-373.01f,927.10f,-369.31f,924.80f,-377.21f,910.90f,-381.61f,913.40f,-395.41f,883,-390.71f,881.40f,-395.61f,866,-400.51f,867.50f,-407.61f,839.10f,-408.11f,834.70f,-402.71f,834.10f,-403.01f,830.80f,-396.75f,830.01f,-397.66f,821.12f,-404.01f,821.90f,-404.21f,818.40f,-409.61f,818.80f,-409.81f,785.10f,-404.31f,785.50f,-404.01f,782.10f,-397.41f,782.73f,-396.91f,773.88f,-403.11f,773.30f,-402.71f,769.80f,-408.11f,769.30f,-402.51f,740.80f,-401.11f,736,-396.21f,737.60f,-391.41f,722.50f,-396.41f,720.90f,-394.91f,716.30f,-382.61f,689.90f,-378.21f,692.50f,-370.91f,679.30f,-375.11f,676.60f,-372.11f,671.20f,-356.61f,649.30f,-340.81f,632,-319.51f,614.10f,-316.41f,618.20f,-304.31f,609.30f,-307.31f,605.30f,-303.11f,602.20f,-277.81f,587.80f,-275.71f,592.40f,-261.91f,586.20f,-263.81f,581.60f,-259.41f,579.70f,-236.81f,572.20f,-231.01f,570.80f,-230.01f,575.70f,-215.31f,572.50f,-216.31f,567.80f,-186.21f,564.30f,-186.51f,541.80f,-135.91f,541.40f,-130.61f,529.70f,-134.71f,527.70f,-142.81f,527.80f,-143.21f,509.60f,-137.91f,509.60f,-129.11f,497.40f,-121.21f,497.20f,-122.51f,458.60f,-112.76f,458.48f,-112.86f,446.65f,-121.91f,446.90f,-123.11f,361,-148.21f,361.10f,-147.51f,403.80f,-142.61f,403.80f,-142.71f,419.10f,-138.51f,419.20f,-138.41f,446.50f,-144.91f,446.70f,-144.61f,476.90f,-181.61f,526.70f,-186.91f,528.40f,-201.51f,528.70f,-222.01f,530.80f,-249.01f,536.60f,-275.91f,546.50f,-286.31f,551.50f,-297.11f,555.80f,-307.71f,561.70f,-315.11f,551,-313.81f,549.60f,-319.61f,543.10f,-327.31f,548.10f,-333.81f,553.60f,-347.51f,566.70f,-349.81f,564.30f,-393.01f,603,-390.41f,605.90f,-402.51f,616.50f,-416.81f,631,-410.11f,638.10f,-408.41f,636.40f,-398.11f,644.70f,-403.01f,651.80f,-418.11f,677.50f,-429.11f,701.90f,-439.51f,735.30f,-444.01f,760.40f,-450.91f,759.80f,-452.71f,773,-453.41f,785.40f,-447.01f,786,-446.61f,817.80f,-453.71f,818.60f,-452.51f,831.90f,-450.61f,844.20f,-443.61f,843.60f,-437.71f,872.20f,-428.41f,901.30f,-416.51f,928.10f,-404.61f,948.90f,-397.61f,959.70f,-409.11f,967.70f,-414.71f,974,-408.11f,981.80f,-387.71f,999.80f,-390.01f,1002.60f,-376.31f,1014.90f,-420.91f,1055.30f,-424.91f,1050.90f,-446.61f,1070.70f,-493.61f,1070.70f,-493.51f,1092},new int[]{382},new int[]{3,1,2,4,5,6,10,7,8,8,9,10,45,12,13,37,15,16,16,17,18,20,21,22,22,23,24,28,26,27,28,29,30,25,32,33,34,35,36,41,39,40,45,43,44,46,47,48,51,49,50,51,52,53,54,55,56,56,57,58,62,63,64,66,67,68,71,72,73,76,74,75,76,77,78,79,80,81,81,82,83,84,85,86,88,89,90,93,94,95,103,101,102,105,106,107,111,112,113,114,115,116,119,117,118,117,119,120,121,122,123,137,124,125,128,126,127,132,129,130,130,131,132,132,133,134,135,136,137,108,143,144,109,143,108,105,145,146,147,148,149,147,150,151,155,153,154,159,156,157,157,158,159,88,164,87,87,164,165,165,166,167,167,168,169,170,171,172,172,173,174,65,176,177,65,177,178,182,180,181,179,182,183,183,184,185,186,187,188,188,189,190,188,0,1,11,7,10,38,14,15,16,18,19,20,22,24,26,28,25,28,30,31,19,33,34,34,36,37,39,41,38,43,45,42,49,51,48,59,56,58,62,64,65,66,68,69,74,76,73,84,81,83,88,90,91,93,95,96,101,103,100,105,107,108,111,113,114,117,120,116,124,137,123,126,128,125,134,129,132,143,109,142,150,147,149,153,155,152,160,156,159,164,88,163,165,167,169,170,172,174,176,66,175,182,179,180,0,188,190,7,11,6,14,42,13,33,20,24,25,28,31,16,34,37,14,41,42,53,48,51,56,59,54,178,62,65,73,76,71,86,81,84,161,97,160,146,103,104,139,116,138,138,120,121,135,125,128,129,134,128,108,144,105,146,147,151,156,160,155,87,165,86,79,169,170,61,178,179,59,185,4,1,186,188,53,6,11,34,16,19,33,24,25,32,25,31,11,48,53,71,76,78,81,86,79,140,116,139,123,137,121,128,134,135,103,146,152,146,151,152,98,155,160,169,79,165,69,175,66,1,3,186,33,19,20,15,37,38,116,140,114,125,135,137,99,152,155,185,59,183,185,186,3,14,38,41,45,13,42,141,114,140,138,121,137,145,105,144,185,3,4,46,12,45,114,141,111,120,138,116,146,104,105,183,60,179,12,46,11,142,111,141,48,11,46,111,142,110,6,53,54,110,142,109,6,54,4,152,100,103,4,54,59,152,99,100,183,59,60,155,98,99,179,60,61,97,98,160,178,61,62,97,161,96,176,65,66,162,96,161,70,175,69,96,162,93,175,70,174,93,162,92,71,174,70,163,92,162,174,71,170,92,163,91,170,71,78,91,163,88,170,78,79,86,165,79}),
            new Plan(new float[]{-94.35f,448.02f,-94.15f,447.03f,-89.54f,433.98f,-89.21f,403,-100.51f,403,-100.21f,446.30f,-105.50f,446.45f,-105.40f,458.39f,-94.98f,458.27f},new int[]{18},new int[]{4,2,3,2,4,5,5,6,7,5,8,0,2,5,1,8,5,7,1,5,0}),
            new Plan(new float[]{122.73f,272.78f,122.73f,268.38f,131.73f,268.28f,131.83f,287.68f,183.33f,285.98f,215.03f,286.18f,247.73f,278.28f,275.53f,269.78f,297.93f,260.38f,314.03f,252.08f,322.53f,265.48f,329.63f,272.58f,337.23f,267.38f,358.23f,249.28f,360.53f,251.78f,403.43f,212.38f,401.13f,210.08f,421.23f,190.78f,427.33f,183.28f,420.03f,175.88f,408.13f,166.48f,418.03f,151.58f,432.33f,124.48f,438.83f,109.38f,449.93f,75.58f,455.83f,29.18f,456.83f,-1.22f,456.73f,-27.02f,454.73f,-42.52f,448.83f,-70.82f,442.33f,-89.72f,434.53f,-109.82f,426.33f,-126.72f,418.23f,-141.92f,407.83f,-158.52f,419.73f,-167.82f,426.33f,-175.32f,415.33f,-186.52f,399.83f,-200.52f,403.03f,-204.32f,359.23f,-243.82f,355.63f,-240.42f,329.13f,-262.62f,324.93f,-262.02f,319.43f,-256.32f,316.93f,-258.62f,309.83f,-246.12f,301.23f,-250.52f,300.23f,-249.12f,271.83f,-267.62f,256.03f,-272.22f,172.33f,-273.52f,148.93f,-273.32f,143.13f,-275.72f,148.93f,-248.12f,253.63f,-245.62f,302.63f,-215.12f,294.33f,-200.22f,307.93f,-192.32f,304.73f,-188.12f,307.83f,-185.92f,303.94f,-180.58f,310.84f,-175.89f,315.03f,-181.22f,318.13f,-179.02f,321.03f,-182.72f,342.63f,-163.62f,359.73f,-144.82f,370.33f,-152.42f,384.63f,-132.52f,397.73f,-109.82f,407.83f,-87.32f,395.93f,-81.92f,398.23f,-75.72f,394.13f,-74.12f,395.03f,-71.52f,389.59f,-69.61f,391.75f,-61.85f,397.43f,-63.72f,398.43f,-60.22f,403.23f,-61.62f,404.03f,-58.12f,399.93f,-56.62f,405.53f,-31.72f,410.43f,-32.22f,410.73f,-28.32f,405.43f,-27.62f,405.73f,-23.32f,411.53f,-23.92f,412.03f,-17.12f,406.53f,-16.42f,406.73f,-13.22f,401.03f,-12.92f,401.33f,21.38f,407.03f,21.78f,405.33f,36.58f,411.13f,37.08f,410.53f,40.78f,404.83f,40.18f,399.93f,65.08f,404.53f,66.18f,403.43f,70.08f,397.53f,68.18f,393.53f,83.28f,399.53f,85.18f,397.93f,90.58f,408.33f,94.88f,397.63f,117.88f,382.63f,143.08f,370.33f,160.38f,360.03f,152.18f,356.53f,156.18f,353.83f,153.68f,343.53f,165.18f,346.93f,168.28f,344.33f,171.48f,341.03f,167.98f,321.83f,185.18f,324.93f,188.98f,321.93f,191.18f,318.53f,186.88f,306.63f,196.38f,309.63f,200.48f,306.13f,202.98f,283.93f,216.18f,280.13f,217.88f,277.83f,212.78f,263.93f,219.48f,265.73f,223.58f,262.33f,225.18f,260.33f,220.98f,236.23f,229.28f,237.03f,233.58f,234.03f,234.38f,232.73f,229.38f,217.53f,233.08f,218.53f,237.58f,214.33f,238.48f,213.63f,232.08f,180.23f,235.98f,108.23f,236.58f,108.23f,272.88f},new int[]{284},new int[]{2,3,4,136,5,6,128,7,8,12,10,11,9,12,13,16,14,15,19,17,18,17,19,20,107,22,106,97,24,25,94,25,26,85,27,28,71,29,30,70,31,32,69,33,34,37,35,36,34,37,38,38,39,40,44,42,43,44,45,46,46,47,48,55,49,50,54,51,52,52,53,54,56,57,58,58,59,60,60,61,62,63,64,65,66,67,68,71,72,73,73,74,75,78,76,77,78,79,80,81,82,83,85,86,87,89,90,91,91,92,93,94,95,96,100,98,99,101,102,103,104,105,106,109,110,111,111,112,113,115,116,117,119,120,121,128,126,127,129,130,131,136,134,135,137,138,139,1,140,141,141,0,1,137,5,136,124,8,9,12,9,10,14,16,13,17,20,16,24,106,23,89,26,27,31,71,30,37,34,35,38,40,41,42,44,41,55,50,51,51,54,55,63,60,62,38,68,34,78,73,75,76,78,75,81,83,84,85,87,88,94,91,93,98,100,97,101,103,104,114,111,113,115,117,118,119,121,122,126,128,125,129,131,132,134,136,133,2,140,1,132,6,7,115,16,109,23,106,22,70,32,33,66,38,41,41,44,46,49,55,48,60,63,58,80,73,78,28,81,84,27,85,88,91,94,89,106,101,104,111,114,109,13,122,9,7,128,129,4,139,2,140,2,139,6,132,133,109,20,108,56,41,46,56,48,55,65,58,63,73,80,71,25,94,96,24,101,106,109,114,115,139,4,137,38,66,68,48,56,46,58,65,56,29,81,28,101,24,100,13,115,118,5,137,4,41,56,65,85,28,84,24,97,100,122,13,119,136,6,133,41,65,66,27,88,89,9,122,123,7,129,132,69,34,68,8,125,128,33,69,70,8,124,125,31,70,71,123,124,9,29,71,80,119,13,118,29,80,81,115,13,16,26,89,94,20,109,16,25,96,97,21,108,20,22,107,21,108,21,107}),
            new Plan(new float[]{-436.95f,109.07f,-436.85f,132.37f,-451.65f,132.37f,-451.85f,158.37f,-437.05f,158.37f,-436.85f,190.27f,-443.85f,190.27f,-443.55f,218.77f,-445.85f,220.77f,-445.75f,230.17f,-437.05f,230.07f,-435.65f,228.67f,-404.35f,228.57f,-404.25f,221.07f,-353.75f,220.87f,-353.75f,235.87f,-328.55f,235.77f,-328.45f,220.87f,-287.85f,221.37f,-287.75f,233.37f,-281.05f,233.47f,-281.05f,236.97f,-255.55f,236.87f,-255.45f,221.87f,-207.65f,222.07f,-207.55f,236.87f,-182.05f,236.97f,-182.05f,230.67f,-159.05f,230.57f,-152.55f,237.27f,-152.35f,270.77f,-148.65f,278.87f,-148.15f,361.07f,-123.15f,360.97f,-121.55f,358.97f,-120.45f,354.37f,-120.75f,351.07f,-122.15f,348.17f,-123.45f,271.97f,-122.45f,215.37f,-129.75f,213.67f,-129.95f,197.07f,-163.15f,197.27f,-163.15f,191.47f,-174.05f,191.47f,-174.05f,194.57f,-226.05f,194.47f,-232.95f,188.17f,-236.25f,187.87f,-241.55f,186.47f,-247.05f,182.87f,-248.43f,181.50f,-252.71f,179.02f,-256.36f,176.09f,-262.80f,169.70f,-265.82f,166.10f,-272.21f,157.85f,-282.15f,147.97f,-280.80f,146.60f,-288.22f,139.15f,-289.55f,140.47f,-338.55f,91.57f,-344.75f,81.47f,-350.15f,67.97f,-351.55f,59.07f,-352.35f,45.47f,-352.35f,-36.93f,-351.95f,-43.33f,-349.75f,-54.73f,-345.15f,-66.23f,-339.55f,-76.23f,-335.35f,-81.43f,-319.93f,-96.98f,-319.42f,-98.22f,-314.88f,-105.08f,-261.77f,-159.01f,-254.73f,-164.87f,-251.71f,-166.27f,-247.45f,-170.63f,-243.25f,-173.13f,-238.95f,-174.63f,-234.45f,-175.03f,-224.05f,-184.83f,-131.75f,-185.23f,-131.55f,-194.43f,-124.45f,-194.33f,-124.25f,-205.53f,-157.85f,-205.53f,-157.85f,-208.53f,-184.35f,-208.43f,-184.25f,-223.13f,-209.85f,-222.93f,-209.85f,-208.23f,-257.75f,-207.93f,-257.45f,-223.33f,-282.95f,-222.83f,-282.95f,-220.13f,-289.05f,-219.93f,-289.25f,-207.93f,-330.55f,-207.63f,-330.45f,-222.73f,-355.55f,-222.43f,-355.65f,-221.13f,-380.35f,-220.83f,-380.35f,-214.73f,-362.15f,-214.93f,-362.15f,-211.33f,-355.55f,-211.23f,-355.65f,-207.53f,-406.85f,-207.23f,-406.85f,-215.13f,-437.05f,-214.73f,-438.95f,-216.63f,-447.75f,-216.73f,-447.75f,-208.03f,-445.75f,-206.13f,-445.65f,-174.83f,-438.45f,-175.13f,-438.25f,-149.33f,-450.05f,-149.13f,-450.05f,-142.03f,-452.85f,-142.03f,-452.75f,-117.13f,-438.15f,-117.23f,-437.85f,-91.33f,-460.95f,-67.63f,-460.45f,84.67f,-140.95f,234.97f,-141.25f,271.77f,-139.15f,271.87f,-139.25f,281.27f,-142.65f,281.47f,-142.85f,278.67f,-148.35f,266.37f,-148.45f,235.37f,-157.35f,227.07f,-182.05f,226.67f,-182.05f,222.07f,-154.35f,222.17f},new int[]{254,278},new int[]{4,2,3,5,6,7,10,8,9,8,10,11,11,12,13,14,15,16,18,19,20,20,21,22,27,24,25,127,128,129,30,132,133,24,136,137,25,26,27,132,30,31,37,33,35,33,34,35,35,36,37,127,39,40,138,41,42,45,43,44,46,47,48,50,51,52,18,56,57,60,58,59,71,72,73,76,77,78,80,81,82,87,83,84,84,85,86,87,88,89,89,90,91,96,94,95,96,97,98,102,100,101,105,103,104,105,106,107,109,110,111,114,112,113,112,114,115,115,116,117,118,119,120,120,121,122,65,125,126,2,4,1,8,11,7,7,11,13,14,16,17,23,20,22,45,24,137,24,27,136,33,37,32,39,127,38,43,45,42,23,48,49,17,57,60,58,60,57,118,74,108,93,80,82,87,84,86,89,91,92,94,96,93,107,100,102,103,105,102,112,115,111,109,115,117,123,120,122,64,126,0,13,4,5,7,13,5,20,23,18,28,136,27,131,32,37,137,42,45,56,18,55,93,82,92,89,83,87,82,89,92,93,96,98,107,102,105,115,109,111,120,123,118,14,4,13,46,23,24,136,28,135,24,45,46,14,60,61,83,89,82,74,118,73,100,107,99,118,109,117,61,0,1,61,4,14,48,23,46,29,135,28,80,93,79,99,107,108,109,118,108,4,61,1,41,138,40,135,29,134,79,93,78,73,118,71,64,0,63,133,134,29,78,93,76,123,71,118,60,14,17,30,133,29,98,76,93,0,62,63,132,31,131,76,98,75,32,131,31,99,75,98,130,131,37,75,99,74,38,130,37,108,74,99,130,38,129,71,123,70,129,38,127,124,70,123,138,127,40,70,124,69,138,42,137,69,124,68,50,23,49,68,124,67,52,23,50,67,124,66,23,52,18,125,66,124,53,18,52,66,125,65,54,18,53,126,64,65,55,18,54,0,61,62,57,17,18}),
            new Plan(new float[]{-275.35f,126.27f,-278.51f,129.44f,-276.11f,132.08f,-274.18f,133.74f,-270.31f,135.89f,-267.95f,133.47f},new int[]{12},new int[]{0,1,2,5,3,4,3,5,0,3,0,2}),
            new Plan(new float[]{-268.75f,-119.03f,-277.05f,-127.11f,-284.15f,-119.49f,-276.25f,-111.43f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{125.24f,-1058.07f,125.44f,-1025.47f,183.14f,-1026.17f,190.44f,-1025.27f,190.14f,-1020.27f,197.04f,-1019.47f,197.44f,-1024.67f,207.24f,-1023.37f,233.44f,-1018.17f,231.84f,-1013.37f,235.74f,-1011.77f,233.70f,-1005.42f,245.62f,-1001.82f,247.44f,-1008.37f,252.54f,-1006.87f,253.94f,-1011.67f,257.74f,-1010.07f,282.04f,-998.57f,279.74f,-993.97f,282.54f,-992.37f,280.15f,-987.29f,286.79f,-982.96f,289.84f,-988.17f,292.54f,-986.67f,295.24f,-991.17f,319.84f,-973.47f,316.64f,-969.77f,322.44f,-964.77f,317.82f,-959.61f,324,-954.08f,328.34f,-958.87f,331.04f,-956.67f,334.74f,-960.87f,354.64f,-938.97f,370.24f,-917.27f,365.74f,-914.87f,368.24f,-911.07f,362.58f,-907.64f,366.63f,-901.64f,368.67f,-897.52f,374.24f,-900.77f,374.84f,-899.97f,378.94f,-902.07f,386.84f,-887.57f,393.64f,-870.27f,389.14f,-868.57f,390.34f,-865.37f,383.14f,-862.87f,384.74f,-857.99f,385.31f,-855.23f,392.24f,-857.67f,393.34f,-854.47f,397.94f,-855.97f,404.94f,-827.27f,405.54f,-822.27f,400.84f,-821.87f,401.24f,-817.87f,393.44f,-817.27f,394.54f,-809.17f,402.24f,-810.07f,402.74f,-803.87f,407.44f,-804.17f,407.44f,-772.57f,402.34f,-773.17f,402.14f,-769.57f,394.64f,-770.17f,393.67f,-762.46f,401.04f,-761.67f,400.84f,-758.57f,405.54f,-757.97f,404.64f,-750.87f,400.64f,-730.77f,399.44f,-726.47f,394.74f,-728.27f,393.24f,-722.27f,386.09f,-724.51f,383.57f,-716.42f,389.74f,-714.37f,388.84f,-711.17f,394.34f,-709.47f,383.84f,-683.87f,373.94f,-663.87f,365.64f,-651.97f,349.14f,-630.87f,317.34f,-601.97f,314.34f,-606.07f,311.64f,-603.97f,307.18f,-609.56f,300.34f,-604.87f,304.54f,-599.37f,302.04f,-597.37f,305.04f,-593.77f,300.14f,-590.37f,280.04f,-577.97f,275.34f,-575.87f,273.34f,-580.47f,269.74f,-578.97f,267.04f,-585.37f,259.54f,-582.07f,262.44f,-575.57f,256.74f,-572.97f,258.94f,-568.17f,231.84f,-559.37f,230.54f,-564.47f,224.64f,-562.97f,223.04f,-569.97f,214.94f,-567.97f,216.64f,-561.17f,213.14f,-560.67f,214.14f,-555.47f,207.44f,-554.07f,179.84f,-551.57f,179.84f,-556.97f,176.44f,-556.97f,176.44f,-564.07f,168.44f,-564.07f,168.34f,-556.87f,165.04f,-556.87f,164.94f,-551.57f,160.24f,-551.57f,160.14f,-554.87f,146.64f,-555.07f,146.74f,-541.47f,137.44f,-535.77f,138.74f,-532.97f,138.44f,-528.77f,131.34f,-528.77f,131.64f,-515.77f,126.74f,-515.77f,127.14f,-507.37f,160.24f,-507.67f,160.34f,-514.87f,188.44f,-515.47f,196.94f,-516.67f,197.74f,-508.87f,218.34f,-512.47f,219.54f,-507.27f,242.34f,-508.27f,273.14f,-518.57f,270.84f,-524.77f,297.44f,-537.27f,308.84f,-543.27f,316.74f,-530.47f,322.24f,-524.17f,332.04f,-530.77f,349.94f,-547.37f,352.34f,-544.57f,395.54f,-584.07f,393.34f,-586.87f,414.44f,-606.57f,419.84f,-613.27f,414.24f,-619.47f,401.44f,-628.07f,405.44f,-633.67f,419.04f,-656.67f,433.14f,-686.77f,442.24f,-715.27f,445.34f,-727.97f,437.84f,-729.57f,442.34f,-757.47f,449.84f,-756.57f,451.14f,-768.67f,451.54f,-780.57f,451.54f,-792.57f,450.04f,-819.27f,442.64f,-859.57f,439.94f,-869.67f,432.04f,-893.17f,422.94f,-913.37f,418.94f,-921.27f,404.64f,-945.07f,420.04f,-956.77f,411.54f,-968.07f,396.64f,-956.87f,387.04f,-968.67f,394.94f,-975.87f,400.74f,-970.87f,407.64f,-977.97f,377.64f,-1005.07f,380.14f,-1007.67f,336.94f,-1046.67f,334.24f,-1043.87f,326.04f,-1052.07f,319.54f,-1057.47f,303.04f,-1069.67f,298.04f,-1062.97f,289.94f,-1042.67f,272.54f,-1050.67f,255.54f,-1056.27f,241.44f,-1060.27f,216.44f,-1065.97f,203.64f,-1085.07f,122.54f,-1084.07f,122.94f,-1058.07f},new int[]{388},new int[]{0,1,2,6,4,5,8,9,10,10,11,12,13,14,15,17,18,19,22,20,21,22,23,24,25,26,27,30,28,29,30,31,32,34,35,36,36,37,38,38,39,40,40,41,42,44,45,46,46,47,48,48,49,50,50,51,52,54,55,56,56,57,58,59,60,61,62,63,64,67,65,66,67,68,69,72,73,74,77,75,76,77,78,79,84,85,86,89,87,88,89,90,91,94,95,96,96,97,98,99,100,101,102,103,104,107,105,106,107,108,109,111,112,113,113,114,115,116,117,118,119,120,121,122,123,124,125,126,127,127,128,129,127,130,131,111,133,110,133,134,135,135,136,137,137,138,139,93,140,141,144,142,143,141,144,145,145,146,147,151,149,150,149,151,152,71,158,70,72,158,71,156,157,158,159,160,161,62,162,163,53,164,165,44,166,167,34,169,170,173,171,172,175,176,177,178,179,180,186,183,185,183,184,185,15,187,188,2,190,191,0,191,192,192,193,0,190,2,3,4,6,3,13,10,12,20,22,19,28,30,27,40,36,38,36,40,42,46,48,50,59,56,58,65,67,64,75,77,74,87,89,86,99,96,98,105,107,104,116,113,115,119,121,122,122,124,125,130,127,129,102,137,139,144,141,142,145,147,148,149,152,148,159,70,158,162,159,161,52,165,166,42,168,169,171,173,170,175,177,178,178,180,181,183,186,182,8,188,189,2,191,0,190,3,6,10,13,8,24,19,22,32,27,30,36,42,34,52,46,50,56,59,54,69,64,67,79,74,77,91,86,89,96,99,94,109,104,107,113,116,111,118,119,122,131,125,127,135,110,133,137,102,135,84,145,148,158,72,156,61,163,164,33,173,174,174,175,178,182,186,181,7,190,6,190,7,189,8,13,15,19,24,17,27,32,25,46,52,44,54,59,61,64,69,62,74,79,72,86,91,84,94,99,101,104,109,102,111,116,118,131,122,125,101,139,140,91,141,145,69,159,62,43,167,168,25,178,181,8,189,7,80,155,79,141,91,92,140,94,101,131,118,122,109,135,102,173,34,170,187,16,186,188,8,15,118,131,111,16,187,15,132,111,131,17,186,16,133,111,132,24,186,17,110,135,109,186,24,181,139,101,102,25,181,24,140,93,94,32,178,25,141,92,93,178,32,174,145,84,91,174,32,33,83,84,148,173,33,34,152,83,148,169,34,42,83,152,82,168,42,43,153,82,152,167,43,44,82,153,81,166,44,52,154,81,153,165,52,53,81,154,80,164,53,54,155,80,154,164,54,61,156,79,155,62,163,61,79,156,72,162,62,159,70,159,69}),
            new Plan(new float[]{521.33f,-1095.70f,540.93f,-1071.70f,547.73f,-1077.30f,558.43f,-1062.60f,550.93f,-1057.70f,562.63f,-1041.50f,568.73f,-1031.90f,575.63f,-1036.30f,590.93f,-1010.60f,599.83f,-1016,602.93f,-1010.60f,604.03f,-1009.70f,606.23f,-1009.60f,607.43f,-1010.30f,608.33f,-1012.50f,605.23f,-1019.20f,614.13f,-1024.70f,600.23f,-1047.10f,606.13f,-1051,606.33f,-1054.10f,604.63f,-1055.80f,602.53f,-1055.60f,597.03f,-1052.10f,583.53f,-1072.90f,586.63f,-1076.50f,587.73f,-1080.20f,587.73f,-1083.70f,586.23f,-1087.40f,579.63f,-1096.40f,575.83f,-1099,574.03f,-1099.40f,570.23f,-1099.20f,566.03f,-1097.10f,549.43f,-1116.90f,555.33f,-1122.90f,555.23f,-1125,553.83f,-1126.60f,550.93f,-1126.60f,545.33f,-1121.60f,535.03f,-1134.60f,527.93f,-1141.40f,523.33f,-1137.60f,520.33f,-1134.20f,515.43f,-1139.30f,513.03f,-1139.90f,511.73f,-1139.60f,511.03f,-1138.60f,511.03f,-1136.30f,516.33f,-1130.30f,508.53f,-1123,528.13f,-1101},new int[]{102},new int[]{50,1,2,3,4,5,5,6,7,7,8,9,12,10,11,14,12,13,10,15,9,15,16,17,21,18,19,19,20,21,23,24,25,25,26,27,30,28,29,28,30,31,37,34,35,35,36,37,41,39,40,39,41,42,47,44,46,44,45,46,43,48,42,48,49,50,1,50,0,3,5,7,12,14,10,18,21,17,23,25,27,32,28,31,34,37,33,48,39,42,44,47,43,32,50,2,17,9,15,15,10,14,17,21,22,32,27,28,33,37,38,48,43,47,23,7,22,9,17,7,7,17,22,27,32,23,50,33,38,39,48,38,7,23,3,32,3,23,50,32,33,50,38,48,3,32,2})
        };
        static readonly Plan[] Podium={
            new Plan(new float[]{219.49f,1005.04f,220.13f,1007.54f,226.67f,1006.21f,236.09f,1003.55f,235.61f,1001.26f,263.17f,991.65f,294.24f,975.35f,315.92f,958.77f,317.31f,960.32f,320.47f,957.54f,320.21f,957.27f,325.64f,952.20f,325.92f,952.53f,331.39f,947.35f,336.24f,941.49f,335.19f,940.45f,351.54f,920.11f,359.67f,907.30f,377.57f,868.54f,381.74f,856.37f,387.14f,829.27f,389.08f,829.42f,390.17f,822.26f,390.76f,813.07f,388.64f,812.89f,388.92f,808.45f,391.06f,808.47f,391.10f,807.88f,389.89f,790.49f,388.60f,790.53f,386.38f,767.11f,380.85f,743.61f,382.66f,742.96f,381.77f,739.03f,381.26f,739.20f,378.83f,732.13f,379.37f,731.93f,377.85f,727.76f,376.29f,728.32f,362.79f,698.96f,363.97f,698.26f,355.39f,684.60f,348.88f,675.51f,347.98f,676.22f,334.59f,659.94f,335.72f,658.90f,325.68f,648.20f,322.83f,645.89f,321.74f,647.08f,310.45f,636.95f,310.93f,636.25f,297.38f,626.65f,296.71f,627.43f,278.01f,616.48f,273.15f,614.04f,259.15f,607.87f,230.64f,598.31f,216.87f,595.62f,216.83f,595.79f,194.24f,593.41f,189.74f,593.10f,179.66f,592.71f,146.21f,592.74f,146.25f,600.23f,144.15f,600.18f,144.47f,681.29f,146.84f,681.30f,146.75f,688.70f,187.72f,688.61f,207.72f,692.18f,220.99f,696.46f,232.07f,701.96f,245.45f,710.58f,259.37f,722.99f,275.71f,745.26f,285.34f,769.10f,289.26f,795.72f,288.48f,816.24f,283.29f,838.10f,275.18f,856.10f,266.24f,869.04f,250.35f,885.06f,229.83f,899.91f,219.03f,904.94f,202.83f,909.63f,187.97f,912.09f,172.26f,912.14f,172.69f,931.93f,145.68f,931.95f,146.08f,1000.98f,148.26f,1000.84f,148.32f,1008.96f,190.03f,1008.07f},new int[]{186},new int[]{0,1,2,2,3,4,81,6,7,10,8,9,11,12,13,13,14,15,79,16,17,77,19,20,20,21,22,22,23,24,25,26,27,27,28,29,75,30,31,34,32,33,35,36,37,39,40,41,41,42,43,44,45,46,46,47,48,49,50,51,56,70,55,58,69,56,56,57,58,68,59,60,63,61,62,63,64,65,66,67,68,85,86,87,90,88,89,90,91,92,0,2,4,6,82,5,8,10,7,11,13,15,79,18,78,20,22,24,25,27,29,32,34,31,35,37,38,74,41,43,44,46,48,52,49,51,55,70,54,68,58,59,66,61,63,63,65,66,58,68,69,84,85,87,88,90,87,87,92,0,83,4,5,7,10,11,77,20,24,76,24,25,76,25,29,31,34,35,41,74,39,73,44,48,72,49,52,70,56,69,68,61,66,0,84,87,92,87,90,15,7,11,19,78,18,30,76,29,31,35,38,73,43,44,71,54,70,61,68,60,84,4,83,84,0,4,38,75,31,74,38,39,54,71,53,5,82,83,30,75,76,53,71,52,6,81,82,72,52,71,7,15,81,49,72,48,81,15,80,48,72,73,16,80,15,43,73,74,80,16,79,38,74,75,18,79,17,24,76,77,19,77,78}),
            new Plan(new float[]{-300.46f,969.29f,-294.79f,973.50f,-286.01f,979.62f,-271.24f,988.02f,-263.75f,991.82f,-249.66f,998.04f,-237.25f,1002.33f,-224.59f,1006.27f,-208.58f,1009.72f,-182.13f,1012.32f,-144.62f,1012.04f,-144.76f,992.40f,-137.04f,992.52f,-137.35f,953.99f,-139.23f,953.78f,-140.67f,949.15f,-145.93f,943.28f,-147.07f,937.66f,-149.69f,935.86f,-185.17f,936.13f,-200.99f,934.29f,-228.16f,925.46f,-253.74f,909.99f,-264.42f,900.85f,-267.74f,904.83f,-271.96f,901.64f,-273.68f,903.31f,-278.80f,903.66f,-284.56f,906.14f,-313.41f,927.22f,-328.74f,944.47f,-309.37f,961.93f},new int[]{64},new int[]{21,2,3,5,21,4,21,5,6,20,7,8,11,9,10,14,12,13,14,15,16,16,17,18,22,23,24,24,25,26,26,27,28,31,29,30,29,31,0,22,1,2,20,6,7,19,11,14,12,14,11,16,18,19,28,22,24,24,26,28,29,0,28,4,21,3,11,19,9,14,16,19,1,22,28,1,28,0,9,19,8,2,21,22,8,19,20,6,20,21}),
            new Plan(new float[]{-348.32f,893.91f,-330.44f,885.71f,-309.33f,870.89f,-313.47f,860.74f,-320.01f,863.43f,-323.46f,855.03f,-317.86f,852.53f,-320.44f,844.85f,-325.35f,818.12f,-325.60f,785.76f,-317.73f,751.46f,-323.53f,748.93f,-320.11f,741.39f,-314.32f,743.82f,-309.92f,733.30f,-329.52f,718.86f,-361.12f,705.35f,-365.33f,712.63f,-375.62f,742.59f,-382.36f,775.47f,-384.10f,794.79f,-383.47f,823.50f,-378.81f,848.31f,-371.85f,872.41f,-356.94f,906.56f,-345.19f,901.08f},new int[]{52},new int[]{4,1,2,2,3,4,5,6,7,9,10,11,12,13,14,17,15,16,15,17,18,7,22,5,23,5,22,0,23,24,24,25,0,5,1,4,22,8,21,15,12,14,11,19,9,1,23,0,23,1,5,15,11,12,8,22,7,21,8,20,15,18,11,9,20,8,19,11,18,20,9,19}),
            new Plan(new float[]{-311.68f,670.16f,-299.03f,684.33f,-294.32f,680.26f,-273.84f,702.99f,-267.55f,697.79f,-264.23f,701.95f,-247.20f,689.01f,-234.76f,681.69f,-222.45f,676,-208.16f,671.34f,-179.24f,667.10f,-152.46f,667.01f,-152.03f,660.95f,-143.66f,661.03f,-145.12f,591.41f,-183.03f,591.37f,-207.16f,594.06f,-226.34f,597.94f,-249.73f,605.80f,-255.48f,608.38f,-279.85f,620.56f,-289.34f,626.17f,-302.77f,635.99f,-329.31f,659.11f,-315.93f,673.91f},new int[]{50},new int[]{0,1,2,2,3,4,4,5,6,10,11,12,12,13,14,10,15,16,8,18,19,2,20,21,23,0,22,0,23,24,2,4,6,15,10,12,15,12,14,9,18,8,2,22,0,20,6,7,10,16,9,22,2,21,20,2,6,17,9,16,20,7,19,19,7,8,18,9,17}),
            new Plan(new float[]{244.49f,75.21f,260.38f,59.66f,270.17f,44.68f,274.15f,35,278.02f,19.30f,279,7.37f,294.07f,7.32f,294.03f,2.54f,278.95f,2.59f,278.20f,-6.79f,274.27f,-25.09f,263.25f,-48.75f,251.25f,-64.04f,241.50f,-72.49f,230.45f,-79.74f,215.97f,-86.20f,202.61f,-49.93f,214.01f,-44.07f,227.07f,-32.68f,235.33f,-19.99f,238.64f,-11.32f,240.72f,-0.14f,240.11f,12.06f,236.35f,23.55f,232.43f,30.58f,226.08f,39.25f,219.26f,45.03f,206.14f,50.95f,217.69f,88.99f,230.24f,83.91f},new int[]{60},new int[]{23,2,3,22,3,4,5,6,7,12,18,11,18,12,17,17,14,16,14,15,16,29,27,28,25,1,24,22,4,5,5,7,8,19,11,18,14,17,13,27,29,26,2,23,24,21,5,8,13,17,12,0,26,29,3,22,23,11,19,10,26,0,25,20,10,19,1,25,0,10,20,9,2,24,1,21,9,20,5,21,22,9,21,8}),
            new Plan(new float[]{308.86f,2.49f,301.39f,2.52f,301.43f,7.29f,308.85f,7.26f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{205.77f,-581.76f,224.77f,-585.64f,248.12f,-593.39f,265.75f,-601.43f,286.80f,-614.07f,300.28f,-623.95f,324.09f,-644.90f,310.98f,-659.66f,304.52f,-653.86f,276.74f,-685.05f,270.55f,-687.64f,265.01f,-685.61f,260.22f,-690.50f,249.96f,-680.75f,231.10f,-669.19f,220.92f,-664.48f,199.33f,-657.48f,170.45f,-654.44f,150.84f,-654.89f,150.84f,-648.51f,147.19f,-647.76f,144.29f,-645.48f,142.47f,-641.06f,142.39f,-579.11f,178.81f,-579.09f},new int[]{50},new int[]{4,14,3,8,13,4,8,5,6,6,7,8,11,9,10,11,12,13,17,18,19,19,20,21,24,22,23,15,3,14,14,4,13,5,8,4,9,11,8,3,15,2,22,17,19,22,19,21,2,15,1,13,8,11,22,24,17,16,1,15,0,17,24,1,16,0,17,0,16}),
            new Plan(new float[]{109.93f,393.04f,99.92f,393.09f,100.02f,421.22f,109.92f,421.21f},new int[]{8},new int[]{3,1,2,1,3,0}),
            new Plan(new float[]{-280.24f,122.47f,-267.98f,133.51f,-265.94f,137.07f,-262.52f,133.74f,-262.08f,131.10f,-261.26f,129.38f,-259.68f,128.31f,-257.78f,128.17f,-256.07f,129,-254.99f,130.58f,-254.85f,132.48f,-255.17f,134.13f,-255.14f,135.08f,-243.20f,146.84f,-181.38f,146.66f,-145.50f,111.37f,-145.97f,58.98f,-144.68f,52.71f,-159.52f,52.88f,-159.25f,-39.06f,-146.78f,-39.24f,-146.54f,-97.75f,-182.60f,-133.87f,-244.05f,-133.65f,-261.02f,-116.13f,-266.97f,-122.07f,-268.73f,-118.98f,-280.89f,-107.76f,-274.96f,-101.70f,-292.72f,-84.07f,-292.66f,-38.47f,-273.51f,-38.65f,-273.71f,-7.41f,-282.67f,-7.33f,-282.76f,22.04f,-273.44f,21.94f,-273.78f,53.27f,-291.64f,53.38f,-291.76f,98.47f,-273.98f,116.41f},new int[]{80},new int[]{1,2,3,10,11,12,9,13,14,18,15,16,16,17,18,19,20,21,24,22,23,24,25,26,26,27,28,31,29,30,35,33,34,36,37,38,39,0,1,1,3,4,13,10,12,15,18,14,22,19,21,24,26,28,29,31,28,33,35,32,36,38,39,5,1,4,13,9,10,31,19,24,22,24,19,24,28,31,19,35,18,6,39,5,1,5,39,8,9,14,32,19,31,35,19,32,7,39,6,18,8,14,36,18,35,39,7,36,18,36,8,8,36,7}),
            new Plan(new float[]{210.46f,213.01f,230.62f,208.58f,253.62f,200.95f,271.49f,192.96f,292.06f,180.97f,307.37f,169.69f,332.35f,146.87f,319.37f,132.11f,315.35f,135.90f,302.43f,121.79f,303.93f,120.15f,284.84f,106.47f,282.83f,109.17f,275.80f,101.84f,270.11f,107.43f,265.84f,103.24f,249.65f,116.84f,237.97f,123.67f,225.67f,129.73f,212.40f,133.87f,199.41f,137.28f,183.08f,138.98f,155.44f,139.04f,155.26f,144.85f,146.95f,144.85f,146.96f,215.79f,187.25f,215.34f},new int[]{54},new int[]{16,9,12,5,9,4,8,5,6,6,7,8,9,10,11,12,13,14,14,15,16,21,22,23,23,24,25,21,26,0,9,16,4,9,5,8,12,9,11,12,14,16,26,21,23,26,23,25,17,4,16,4,17,3,18,3,17,21,0,20,3,18,2,19,2,18,1,20,0,2,19,1,20,1,19}),
            new Plan(new float[]{214.06f,-892.70f,230.88f,-883.73f,250.03f,-867.70f,263.69f,-852.13f,274.88f,-831.75f,280.96f,-810.09f,282.36f,-786.87f,302.04f,-786.29f,297.08f,-751.96f,288.21f,-733.61f,358.58f,-700.90f,371.18f,-736.60f,375.91f,-759.28f,377.53f,-785.40f,375.29f,-820.75f,366.40f,-856.70f,356.90f,-879.92f,343.54f,-902.35f,318.37f,-934.35f,300.78f,-950.77f,264.66f,-973.73f,249.20f,-981.52f,206.10f,-993.54f,169.08f,-997.30f,170.26f,-900.09f,192.33f,-899.77f},new int[]{52},new int[]{5,6,7,8,9,10,7,12,13,7,13,14,3,16,17,19,2,18,1,19,20,25,21,22,25,23,24,15,7,14,11,8,10,8,12,7,4,16,3,21,0,20,23,25,22,7,15,5,12,8,11,3,18,2,21,25,0,5,15,4,1,20,0,16,4,15,19,1,2,18,3,17}),
            new Plan(new float[]{-230.23f,890.04f,-214.07f,898.34f,-199.47f,903.73f,-184.66f,906.42f,-167.61f,905.53f,-160.29f,902.97f,-150.88f,896.21f,-145.95f,889.36f,-142.91f,882.85f,-141.34f,874.10f,-140.90f,763.69f,-139.46f,735.60f,-143.85f,731.76f,-145.03f,725.19f,-148.14f,720.07f,-153.35f,716.33f,-174.37f,714.49f,-197.75f,714.86f,-213.83f,716.69f,-225.89f,720.53f,-238.69f,726.56f,-249.10f,734.87f,-257.24f,744.46f,-265.82f,760.91f,-270.76f,781.65f,-278.03f,782.09f,-277.81f,843.36f,-267.48f,843.36f,-260.97f,857.49f,-248.18f,874.55f},new int[]{60},new int[]{9,1,2,5,7,4,7,5,6,9,7,8,28,9,10,10,11,12,15,13,14,12,15,16,10,17,18,21,19,20,19,21,22,10,23,24,27,25,26,9,28,29,9,0,1,9,4,7,4,9,3,13,15,12,10,16,17,10,22,23,25,27,24,0,9,29,3,9,2,16,10,12,22,10,19,28,10,27,19,10,18,24,27,10}),
            new Plan(new float[]{192.52f,858.93f,203.19f,853.57f,228.61f,831.64f,240.42f,815.62f,242.17f,803.01f,242.15f,785.65f,238.04f,774.18f,231.26f,760.74f,222.85f,750.48f,212.82f,741.92f,199.55f,735.43f,184.39f,732.12f,158.58f,732.05f,159.06f,744.13f,156.18f,744.75f,154.01f,748.76f,154.23f,760.17f,146.02f,760.56f,146.38f,826.30f,154.06f,826.12f,154.13f,842.64f,152.56f,858.27f,184.52f,860.37f},new int[]{46},new int[]{4,19,2,2,3,4,4,5,6,16,7,8,11,16,10,13,11,12,13,14,15,19,17,18,20,21,22,19,0,1,19,4,6,10,16,9,16,11,13,13,15,16,17,19,16,19,20,22,2,19,1,9,16,8,6,16,19,0,19,22,7,16,6}),
            new Plan(new float[]{-31.27f,570.46f,34.03f,570.33f,34.40f,541.09f,31.69f,541.01f,31.49f,424.81f,6.49f,424.88f,-37.85f,426.10f,-38.64f,426.42f,-38.63f,442.09f,-40.90f,442.07f,-40.59f,570.50f,-37.50f,570.49f,-37.47f,572,-31.27f,571.99f},new int[]{28},new int[]{3,1,2,3,4,5,8,6,7,8,9,10,0,12,13,1,3,0,6,8,5,8,10,11,12,0,11,5,8,3,0,8,11,3,8,0})
        };
        static readonly float[] Rail=new float[]{326.19f,1062.84f,313.44f,1071.36f,303.59f,1076.26f,283.73f,1083.81f,264.06f,1088.18f,247.63f,1089.44f,187.68f,1090.29f,-208.25f,1091.83f,-224.41f,1091.55f,-245.24f,1089.32f,-260.94f,1085.43f,-280.10f,1078.46f,-294.44f,1070.76f,-308.16f,1062.30f,-329.16f,1046.24f,-374.33f,1006.18f,-406.03f,976.23f,-417.05f,964.39f,-426.92f,952.12f,-436.96f,934.01f,-440.51f,924.01f,-444.58f,908.29f,-448.56f,886.86f,-452.67f,859.72f,-456.60f,827.06f,-457.65f,799.77f,-456.52f,772.44f,-449.14f,712.81f,-443.28f,686.16f,-437.87f,671.17f,-433.36f,661.66f,-428.29f,653,-421.94f,644.09f,-415.32f,636.38f,-399.85f,621.26f,-322.52f,550.99f,-314.20f,543.82f,-301.37f,535.14f,-288.02f,527.90f,-278.07f,523.99f,-267.91f,520.74f,-252.17f,517.29f,-236.35f,515.53f,-159.71f,514.13f,-148.56f,512.88f,-142.90f,511.69f,-137.12f,510.21f,-126.88f,506.23f,-116.86f,500.67f,-107.59f,494.08f,-99.17f,486.49f,-91.91f,477.67f,-85.14f,467.82f,-82.57f,462.30f,-80.76f,457.14f,-77.41f,440.80f,-76.69f,423.70f,-77,319.20f,-77.75f,302.32f,-79.28f,291.44f,-82.65f,280.27f,-86.78f,269.95f,-92.25f,259.61f,-102.22f,246.21f,-110.40f,237.74f,-119.59f,230.79f,-128.99f,224.90f,-144.65f,217.69f,-155.51f,214.43f,-166.73f,212.91f,-249.52f,212.83f,-265.52f,211.98f,-280.86f,209.35f,-289.93f,206.45f,-303.69f,198.77f,-311.29f,193.04f,-319.37f,185.65f,-400.94f,103.89f,-407.96f,95.89f,-410.37f,92.57f,-415.46f,83.33f,-418.81f,74.46f,-421.71f,59.28f,-423.38f,38.09f,-423.38f,-16.51f,-422.72f,-38.13f,-420.92f,-52.26f,-417.57f,-62.47f,-413.44f,-71.52f,-408.79f,-78.95f,-405.19f,-83.02f,-316.11f,-172.81f,-312.03f,-176.46f,-300.75f,-183.13f,-290.71f,-187.52f,-275.74f,-191.94f,-265.55f,-193.54f,-254.86f,-194.48f,-188.99f,-195.07f,-178.01f,-195.63f,-166.80f,-197.24f,-155.84f,-200.32f,-150.59f,-202.38f,-140.27f,-207.31f,-130.79f,-213.07f,-121.56f,-219.89f,-113.46f,-227.94f,-102.96f,-241,-97.03f,-250.80f,-90.17f,-266.60f,-88.75f,-271.90f,-85.91f,-289.14f,-86.84f,-492.63f,-87.51f,-520.14f,-87.94f,-525.58f,-90.66f,-537.28f,-95.80f,-548.14f,-101.27f,-557.90f,-111.35f,-571.73f,-119.72f,-580.34f,-124.61f,-584.29f,-138.90f,-593.89f,-149.03f,-598.16f,-159.94f,-601.48f,-176.74f,-604.28f,-231.85f,-605.92f,-247.09f,-608.04f,-256.35f,-610.34f,-270.85f,-616.26f,-274.67f,-618.21f,-288.22f,-627.35f,-307.92f,-645.39f,-401.42f,-738.09f,-414.45f,-753.98f,-419.21f,-761.81f,-425.22f,-775.79f,-428.31f,-786.30f,-430.06f,-795.07f,-431.18f,-815.62f,-429.54f,-831.98f,-427.70f,-840.94f,-424.45f,-851.12f,-420.75f,-860.24f,-413.66f,-873.24f,-404.06f,-886.10f,-273.70f,-1019.08f,-257.94f,-1033.79f,-241.17f,-1047.93f,-224.24f,-1059.81f,-206.21f,-1070.65f,-186.16f,-1079.64f,-161.36f,-1087.43f,-145.32f,-1090.59f,-124.06f,-1092.89f,-108.04f,-1093.62f,-69.54f,-1093.96f,210.91f,-1095.08f,231.67f,-1093.43f,252.11f,-1089.40f,272.13f,-1082.32f,286.88f,-1074.93f,290.87f,-1072.86f,308.97f,-1060.54f,321.19f,-1050.59f,373.81f,-1002.47f,401.68f,-976.22f,416.57f,-960.77f,423.61f,-952.34f,429.39f,-943.83f,436.46f,-929.74f,439.61f,-919.96f,443.55f,-904.54f,453.86f,-839.50f,457.90f,-806.92f,458.90f,-784.95f,457.87f,-763.18f,453.51f,-725.05f,446.62f,-681.65f,441.20f,-660.64f,436.07f,-645.50f,428.93f,-631.31f,423.64f,-622.88f,413.09f,-610.25f,356.05f,-559.52f,323.73f,-529.90f,310.70f,-521.20f,296.80f,-513.80f,282.21f,-508.45f,272.06f,-505.47f,266.79f,-504.51f,229.58f,-501.08f,179.91f,-499.56f,163.13f,-497.52f,152.19f,-494.74f,136.70f,-488.33f,121.80f,-479.62f,113.07f,-472.97f,104.84f,-465.21f,94.14f,-452.31f,88.14f,-442.78f,83.12f,-432.62f,77.60f,-416.48f,75.37f,-405.46f,74.16f,-394.41f,74.63f,-377.38f,75.13f,-371.66f,76.33f,-366.08f,81.33f,-350.16f,85.83f,-339.62f,88.51f,-334.82f,94.52f,-325.11f,101.52f,-316.41f,109.27f,-308.33f,122.24f,-297.78f,131.91f,-291.96f,142.12f,-287.12f,152.79f,-283.59f,163.81f,-280.98f,174.92f,-279.65f,186.06f,-279.16f,257.23f,-279.06f,278.51f,-276.46f,288.79f,-274.14f,303.49f,-268.82f,312.78f,-264.11f,325.89f,-255.45f,362.92f,-223.22f,423.83f,-168.79f,434.12f,-156.95f,439.41f,-148.94f,444.15f,-140.37f,450.31f,-125.11f,453.27f,-115.51f,455.71f,-104.91f,458.47f,-89.02f,460.61f,-68.39f,461.09f,-57.46f,460.81f,8.06f,460.14f,24.36f,459.07f,35.31f,450.95f,106.30f,447.38f,127.61f,443.49f,143.32f,440.07f,153.23f,435.72f,162.74f,431,171.11f,420.35f,183.41f,396.64f,206.35f,352.17f,246.68f,326.97f,267.52f,309.29f,277.70f,299.32f,281.71f,289.27f,284.76f,268.60f,288.13f,247.15f,289.18f,186.71f,290.04f,169.96f,290.87f,158.68f,292.73f,148.16f,295.91f,137.72f,300.33f,127.85f,305.79f,118.58f,312.04f,109.85f,319.27f,101.99f,327.67f,95.67f,336.63f,90.07f,346.54f,83.25f,361.79f,80.01f,372.58f,77.98f,383.70f,76.96f,400.74f,77.97f,411.81f,80.29f,422.90f,82,428.30f,88.14f,443.75f,93.58f,453.87f,103.80f,467.21f,111.88f,475.27f,124.92f,485.83f,134.54f,491.73f,144.95f,496.48f,155.58f,499.92f,166.45f,502.13f,172.19f,502.93f,188.66f,503.63f,243.70f,503.25f,265.40f,504.11f,280.36f,506.18f,290.77f,508.85f,300.10f,512.52f,308.96f,517.17f,322.47f,526.63f,410.72f,591.85f,417.13f,598.66f,426.63f,611.32f,434.36f,624.74f,438.76f,634.76f,443.36f,649.70f,448.77f,676.06f,460.02f,746.62f,462.89f,768.24f,464.12f,784.56f,463.68f,817.42f,462.22f,833.62f,457.27f,871.70f,451.25f,909.73f,448.17f,925.17f,445.06f,935.32f,439.04f,949.94f,430.89f,963.85f,421.38f,975.76f,414.26f,983.46f,398.32f,998.52f,353.58f,1038.94f,326.19f,1062.84f};
        static readonly float[] Supports=new float[]{317.90f,1068.38f,300.24f,1077.54f,281.50f,1084.31f,259.99f,1088.49f,246.07f,1089.46f,222.13f,1089.80f,204.18f,1090.05f,182.23f,1090.31f,162.28f,1090.38f,140.33f,1090.47f,122.38f,1090.54f,104.43f,1090.61f,82.48f,1090.69f,62.54f,1090.77f,42.59f,1090.85f,22.64f,1090.93f,2.69f,1091.01f,-17.26f,1091.08f,-35.21f,1091.15f,-61.16f,1091.25f,-77.11f,1091.32f,-97.06f,1091.39f,-117.01f,1091.47f,-136.96f,1091.55f,-156.91f,1091.63f,-176.86f,1091.70f,-202.80f,1091.81f,-214.75f,1091.71f,-236.63f,1090.24f,-258.14f,1086.12f,-275.10f,1080.28f,-291.22f,1072.48f,-306.61f,1063.26f,-325.74f,1048.86f,-340.86f,1035.86f,-355.79f,1022.62f,-370.71f,1009.39f,-385.32f,995.80f,-399.82f,982.10f,-413.80f,967.88f,-426.57f,952.56f,-436.32f,935.17f,-440.51f,924,-445.26f,904.63f,-450.04f,877.10f,-452.96f,857.36f,-448.56f,836.51f,-450.24f,821.43f,-443.66f,797.58f,-449.80f,778.21f,-448.15f,763.26f,-452.28f,738.19f,-449.83f,718.39f,-446.06f,698.82f,-442.26f,683.35f,-434.87f,664.84f,-410.29f,633.25f,-408.71f,629.92f,-394.26f,616.18f,-379.50f,602.76f,-364.73f,589.35f,-349.97f,575.93f,-335.20f,562.52f,-320.39f,549.15f,-304.45f,537.22f,-287.04f,527.52f,-266.31f,520.38f,-248.71f,516.91f,-228.84f,515.39f,-208.89f,515.03f,-188.95f,514.67f,-169,514.30f,-149.12f,512.94f,-130,507.45f,-114.30f,498.85f,-97.66f,484.65f,-85.73f,468.69f,-79.28f,449.95f,-76.96f,430.20f,-76.73f,410.25f,-76.80f,384.30f,-76.85f,370.36f,-76.91f,350.41f,-76.97f,330.46f,-77.39f,310.52f,-79.50f,290.71f,-86.01f,271.88f,-99.52f,249.84f,-104.60f,243.75f,-124.74f,227.57f,-142.56f,218.66f,-161.76f,213.59f,-181.66f,212.90f,-201.61f,212.88f,-221.56f,212.86f,-241.51f,212.83f,-261.44f,212.20f,-281.15f,209.26f,-299.30f,201.22f,-315.28f,189.40f,-329.54f,175.45f,-343.63f,161.33f,-357.72f,147.21f,-371.81f,133.08f,-385.90f,118.96f,-399.99f,104.84f,-412.23f,89.19f,-419.52f,70.75f,-422.36f,51.03f,-423.38f,31.12f,-423.38f,11.17f,-423.38f,-8.78f,-423.01f,-28.72f,-421.39f,-48.58f,-415.29f,-67.47f,-404.28f,-83.94f,-390.23f,-98.10f,-376.18f,-112.27f,-362.13f,-126.43f,-348.08f,-140.59f,-334.03f,-154.75f,-319.98f,-168.91f,-304.29f,-181.03f,-286.04f,-188.90f,-266.64f,-193.37f,-246.74f,-194.56f,-226.79f,-194.73f,-206.85f,-194.91f,-186.90f,-195.17f,-167.08f,-197.20f,-148.20f,-203.52f,-130.74f,-213.11f,-105.27f,-238.13f,-93.52f,-258.88f,-87.77f,-277.86f,-85.95f,-297.66f,-86.04f,-317.61f,-86.13f,-337.56f,-86.22f,-357.51f,-86.33f,-381.46f,-86.40f,-397.41f,-86.49f,-417.36f,-86.59f,-437.31f,-86.68f,-457.26f,-86.77f,-477.20f,-86.95f,-497.15f,-87.44f,-517.10f,-90.53f,-536.73f,-95.53f,-547.57f,-107.24f,-566.09f,-125.17f,-584.67f,-142.04f,-595.21f,-160.89f,-601.64f,-180.62f,-604.40f,-200.56f,-604.99f,-220.50f,-605.58f,-240.36f,-607.10f,-259.70f,-611.70f,-277.66f,-620.23f,-293.54f,-632.23f,-308.24f,-645.71f,-322.41f,-659.76f,-336.58f,-673.80f,-350.74f,-687.85f,-364.91f,-701.89f,-379.08f,-715.94f,-393.24f,-729.98f,-406.77f,-744.61f,-418.52f,-760.68f,-426.18f,-779.06f,-430.25f,-798.52f,-430.90f,-818.43f,-428.26f,-838.18f,-422.02f,-857.10f,-412.61f,-874.64f,-400.10f,-890.13f,-386.13f,-904.38f,-372.17f,-918.63f,-358.20f,-932.87f,-344.24f,-947.12f,-330.27f,-961.37f,-316.31f,-975.61f,-302.34f,-989.86f,-288.38f,-1004.11f,-274.42f,-1018.35f,-259.86f,-1031.99f,-244.70f,-1044.96f,-228.62f,-1056.74f,-211.73f,-1067.33f,-193.88f,-1076.18f,-175.20f,-1083.08f,-156.02f,-1088.48f,-136.33f,-1091.56f,-116.46f,-1093.24f,-94.52f,-1093.74f,-76.57f,-1093.90f,-56.62f,-1094.01f,-36.67f,-1094.09f,-16.72f,-1094.17f,3.23f,-1094.25f,23.18f,-1094.33f,41.13f,-1094.40f,63.08f,-1094.49f,83.02f,-1094.57f,102.97f,-1094.65f,120.92f,-1094.72f,142.87f,-1094.81f,162.82f,-1094.88f,176.77f,-1094.94f,202.72f,-1095.04f,222.63f,-1094.15f,242.35f,-1091.32f,261.54f,-1086.07f,283.50f,-1076.62f,300.52f,-1066.29f,313.41f,-1056.93f,328.51f,-1043.90f,343.23f,-1030.43f,357.95f,-1016.97f,372.67f,-1003.51f,387.21f,-989.85f,401.73f,-976.17f,415.57f,-961.80f,427.84f,-946.11f,438.74f,-922.67f,442.36f,-909.20f,445.92f,-889.59f,449.04f,-869.89f,452.48f,-848.21f,454.98f,-830.44f,457.44f,-810.64f,458.64f,-790.73f,458.33f,-772.80f,456.47f,-750.95f,454.20f,-731.13f,451.34f,-711.39f,448.21f,-691.68f,442.68f,-666.36f,438.62f,-653.02f,427.80f,-629.51f,419.72f,-618.19f,405.91f,-603.87f,392.50f,-591.94f,376.09f,-577.35f,361.19f,-564.09f,346.41f,-550.69f,331.71f,-537.21f,316.14f,-524.83f,295.24f,-513.23f,280.22f,-507.87f,260.73f,-503.95f,240.86f,-502.12f,220.96f,-500.81f,201.02f,-500.21f,181.08f,-499.60f,159.38f,-496.56f,136.91f,-488.42f,124.86f,-481.41f,112.03f,-471.99f,98.41f,-457.46f,85.48f,-437.40f,78.39f,-418.79f,74.69f,-399.23f,74.57f,-379.32f,78.30f,-359.82f,85.19f,-341.13f,97.91f,-320.91f,113.14f,-305.18f,124.14f,-296.64f,143.62f,-286.62f,160.86f,-281.68f,186.64f,-279.16f,200.58f,-279.14f,220.53f,-279.11f,244.48f,-279.07f,260.41f,-278.67f,280.18f,-276.08f,306.60f,-267.24f,316.97f,-261.34f,332.88f,-249.37f,347.92f,-236.27f,362.97f,-223.17f,377.85f,-209.88f,392.72f,-196.59f,407.60f,-183.30f,422.48f,-170,434.36f,-156.58f,447.52f,-132.02f,452.22f,-118.90f,456.31f,-101.44f,459.44f,-79.73f,460.98f,-59.85f,451.99f,-38.74f,453.56f,-19.92f,453.60f,-0.24f,452.94f,19.69f,451.37f,38.89f,448.85f,58.67f,453.12f,87.39f,451.76f,99.26f,447.51f,126.88f,444.69f,138.49f,438.20f,157.31f,428.14f,174.42f,414.57f,189.01f,400.23f,202.87f,385.56f,216.39f,370.78f,229.80f,356.01f,243.20f,340.79f,256.09f,325.22f,268.53f,307.84f,278.29f,289.01f,284.80f,271.29f,287.69f,249.40f,289.07f,229.46f,289.43f,209.55f,282.95f,189.61f,282.82f,169.38f,283.24f,150.21f,295.29f,133.81f,302.49f,115.54f,314.56f,90.73f,345.38f,82.70f,363.62f,78.11f,383,77.15f,402.90f,80.23f,422.58f,110.13f,473.53f,125.51f,486.19f,143.05f,495.62f,162.14f,501.26f,189.93f,503.62f,201.88f,503.54f,221.83f,503.40f,237.78f,503.29f,261.71f,503.96f,281.48f,506.47f,307.48f,516.39f,317.38f,523.06f,333.52f,534.79f,349.56f,546.65f,368.82f,560.88f,381.64f,570.36f,397.69f,582.22f,413.28f,594.58f,425.74f,610.13f,433.85f,623.85f,442.29f,646.21f,446.64f,665.67f,450.87f,689.23f,453.38f,704.98f,457.15f,728.64f,459.03f,740.44f,454,765.08f,456.21f,784.90f,456.43f,804.02f,455.03f,822.90f,452.69f,841.91f,458.34f,863.50f,455.45f,883.23f,451.38f,908.86f,449.47f,918.63f,442.52f,941.48f,433.58f,959.26f,421.77f,975.29f,407.83f,989.54f,393.22f,1003.13f,378.42f,1016.50f,363.62f,1029.88f,348.74f,1043.17f,333.71f,1056.28f};
        static readonly float[] Bents=new float[]{-120.22f,541.50f,0.42f,-0.91f,-99.38f,551.22f,0.42f,-0.91f,-82.16f,559.26f,0.42f,-0.91f,-57.69f,570.68f,0.42f,-0.91f,-36.32f,578,0,-1,9.68f,578,0,-1,32.68f,578,0,-1,55.38f,574.40f,-0.17f,-0.99f,74.12f,571.24f,-0.17f,-0.99f,108.63f,565.43f,-0.17f,-0.99f,123.42f,562.94f,-0.17f,-0.99f,115.05f,286,1,0,115.14f,309,1,0,115.23f,332,1,0,115.32f,355,1,0,115.41f,378,1,0,115.49f,401,1,0,115.58f,424,1,0,115.67f,447,1,0,115.76f,470,1,0,115.85f,493,1,0,115.94f,516,1,0,-113.35f,210.99f,0.23f,-0.97f,-89.02f,216.73f,0.23f,-0.97f,-74.42f,220.18f,0.23f,-0.97f,-50.09f,225.92f,0.23f,-0.97f,-23.81f,232.12f,0.23f,-0.97f,-1.42f,237.41f,0.23f,-0.97f,20.96f,242.69f,0.23f,-0.97f,43.35f,247.97f,0.23f,-0.97f,69.62f,254.18f,0.23f,-0.97f,88.12f,258.54f,0.23f,-0.97f,-136,-222,-1,0,-136,-245,-1,0,-136,-268,-1,0,-136,-291,-1,0,-136,-314,-1,0,-136,-337,-1,0,-136,-360,-1,0,-136,-383,-1,0,-136,-406,-1,0,-136,-429,-1,0,-136,-452,-1,0,-136,-475,-1,0};
        static readonly float[] Brackets=new float[]{-448.56f,836.51f,-455.34f,837.56f,-450.24f,821.43f,-456.96f,817.69f,-443.66f,797.58f,-457.56f,797.75f,-449.80f,778.21f,-456.74f,777.82f,-448.15f,763.26f,-454.73f,757.99f,-410.29f,633.25f,-422.26f,644.54f,451.99f,-38.74f,461.01f,-39.90f,453.56f,-19.92f,460.93f,-19.95f,453.60f,-0.24f,460.84f,0,452.94f,19.69f,460.32f,19.94f,451.37f,38.89f,458.56f,39.80f,448.85f,58.67f,456.29f,59.62f,209.55f,282.95f,209.51f,289.72f,189.61f,282.82f,189.56f,290,169.38f,283.24f,169.64f,290.92f,454,765.08f,462.35f,764.15f,456.21f,784.90f,464.08f,784.02f,456.43f,804.02f,463.86f,803.97f,455.03f,822.90f,463.10f,823.89f,452.69f,841.91f,460.91f,843.71f};
        static readonly float[] Stops=new float[]{407.82f,989.54f,342.56f,1048.56f,323.82f,527.62f,394.59f,579.93f,-394.41f,616.31f,-329.28f,557.13f,-336.12f,1040.07f,-401.17f,980.83f,409.59f,193.82f,344.50f,253.02f,339.52f,-243.58f,405.41f,-185.25f,-382.08f,-106.32f,-320.10f,-168.79f,-322.45f,182.56f,-384.60f,120.26f,403.15f,-601.42f,337.65f,-542.65f,323.44f,-1048.53f,388.18f,-988.94f};
    }
}
