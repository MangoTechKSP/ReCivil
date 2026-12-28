using UnityEngine;

namespace ReCivil
{
    // Paris Charles de Gaulle. Survey coordinates use the T1 drum as their datum.
    // The public anchor lies between the two groups to keep both close to tile origin.
    // See docs/roissy.md for design sources and plan attribution.
    public sealed class TerminalLFPG : Form
    {
        public const double Lat=49.0090049739, Lon=2.5648851808;
        const int Pearl=0xdedfd9, Aluminium=0xbfc6c8, Seam=0x879298, Charcoal=0x3f4b52;
        const int Pane=0x456373, Blue=0x728d99, Smoke=0x344b57, Concrete=0xaaa99f;
        const int Snow=0xe9eae7, Zinc=0x7a8991, Buff=0xb8b6ad, Brass=0xb79f77;
        readonly bool high;
        TerminalLFPG(Batch target,Vector3 p,float yaw,bool detail):base(target,p+Rotate(SurveyOrigin,yaw),yaw){high=detail;}

        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var t=new TerminalLFPG(target,origin,radians,detail);
            t.DrumHall();
            t.Crown();
            t.KHall();
            t.Jetty();
            t.Satellite(false);
            t.Satellite(true);
            t.ModuleP();
            t.Boarding();
        }
        void Triangle(Vector3 a,Vector3 b,Vector3 c,int tone,int kind)
        {
            m.Tri(World(a),World(b),World(c),tone,kind);
        }
        static Vector3 P(float r,float a,float h)=>V(r*Mathf.Cos(a),h,r*Mathf.Sin(a));

        // An annular slab or a single recessed wall band. Each face of the circular
        // court looks inward, including the tucked-under edge of the parking roof.
        void Belt(float r,float inset,float lo,float hi,int tone,int kind,bool underside=false)
        {
            int n=high?112:44;
            for(int i=0;i<n;i++){
                float a=2*Mathf.PI*i/n,b=2*Mathf.PI*(i+1)/n;
                Vector3 u=P(r,a,0),v=P(r,b,0),p=P(inset,a,0),q=P(inset,b,0),l=Y(lo),t=Y(hi);
                Quad(v+l,u+l,u+t,v+t,tone,kind);
                Quad(p+l,q+l,q+t,p+t,tone,kind);
                Quad(u+t,p+t,q+t,v+t,tone,kind);
                if(underside)Quad(v+l,q+l,p+l,u+l,Seam,43);
            }
        }

        void CourtServices()
        {
            // A recessed circular maintenance road surrounds the central court.
            Belt(54,20.1f,34.85f,34.97f,0x967f74,43);
            Belt(24.8f,20.3f,34.97f,35.26f,Buff,43);
            if(!high)return;
            for(int i=0;i<80;i++){
                float a=i*Mathf.PI/40,b=(i+1)*Mathf.PI/40;
                if(i%2==1)
                    Quad(P(47.14f,a,35),P(47.14f,b,35),P(47.32f,b,35),P(47.32f,a,35),Pearl,42);
                if(i%4==0||i%4==3)continue;
                foreach(int k in Both){
                    Vector3 p=P(38.2f+3.51f*k,a,35),r=P(38.2f+3.51f*k,b,35);
                    Girder(p+Y(.85f),r+Y(.85f),1.4f,.88f,0xa89b8f,41);
                    Girder(p+Y(1.09f),r+Y(1.09f),1.07f,.27f,Charcoal,40);
                }
            }
            foreach(float a in new[]{.67f,2.92f,4.55f}){
                Vector3 p=P(20.48f,a,36.11f),q=P(42.8f,a+.15f,35.54f);
                Girder(p,q,2.05f,.88f,Aluminium,41);
                foreach(int k in Both){
                    Vector3 d=Right(q-p)*k+Y(.57f);
                    Beam(p+d,q+d,.1f,Pearl,41,5);
                }
            }
            // Full-depth concrete legs at the lower curtain wall.
            for(int i=0;i<72;i++){
                float a=i*Mathf.PI/36;
                Vector3 v=P(68.22f,a,0);
                Beam(v+Y(7.32f),v+Y(13.82f),.3f,Aluminium,41,5);
                Vector3 r=P(79.23f,a,0);
                Beam(r+Y(15.11f),r+Y(20.73f),.33f,Concrete,43,6);
            }
        }
        void DrumHall()
        {
            // Stacked transfer roads, passenger levels and three deeply set-back
            // parking ribbons. The roof court is left open through the entire drum.
            Belt(62,18.7f,-4,7,Concrete,43);
            Belt(80,18.15f,6.35f,7.4f,Buff,43,true);
            Belt(68,18.9f,7.4f,13.64f,Pane,16);
            Belt(91.5f,17.7f,13.64f,15.17f,Concrete,43,true);
            Belt(79,18.6f,15.17f,20.65f,Smoke,18);
            Belt(95,17.5f,20.65f,24.3f,Buff,43,true);
            Belt(92.9f,18.4f,24.3f,33.5f,Smoke,16);
            if(high)for(int i=0;i<3;i++){
                float y=25.1f+3*i;
                Belt(94.5f,91.55f,y,y+1.56f,0xc7c8c4,43,true);
            }
            else Belt(94.5f,92.3f,25.4f,31.2f,0xc7c8c4,43);
            Belt(94.4f,17.2f,33.5f,34.85f,Concrete,43,true);
            Belt(19.65f,17.2f,34.85f,36.22f,Pearl,43);
            Belt(94.4f,93,34.85f,35.88f,Buff,43);
            // The patio's sloping glazed tubes cross on distinct levels.
            for(int i=0;i<3;i++){
                float a=.53f+2.095f*i;
                Vector3 r=P(19,a,0),s=P(1.85f,a+Mathf.PI*.5f,0);
                Vector3 p=r+s+Y(4.6f+i*8.11f),q=-r+s+Y(10.52f+i*8.11f);
                Beam(p,q,1.85f,Blue,18,high?16:6);
                Girder(p-Y(1.3f),q-Y(1.3f),3.15f,.63f,Aluminium,41);
                if(high)for(int j=1;j<12;j++){
                    float f=j/12f;
                    Beam(Vector3.Lerp(p,q,f-.002f),Vector3.Lerp(p,q,f+.002f),1.96f,Aluminium,41,12);
                }
            }
            CourtServices();
            // Radial rooflights, maintenance roads and the small access housings.
            for(int i=0;i<20;i++){
                float a=2*Mathf.PI*i/20+.053f;
                float ri=i%4==2?58:62,ro=i%4==2?82:87;
                Vector3 p=P(ri,a-.109f,0),q=P(ri,a+.109f,0),r=P(ro,a+.132f,0),s=P(ro,a-.132f,0);
                Loft(new[]{p+Y(34.83f),q+Y(34.83f),r+Y(34.83f),s+Y(34.83f)},
                     new[]{p+Y(36.4f),q+Y(36.4f),r+Y(35.34f),s+Y(35.34f)},Seam,40,false);
                Quad(p+Y(36.4f),q+Y(36.4f),r+Y(35.34f),s+Y(35.34f),i==6||i==12?0x758770:0xaeb7b8,41);
                if(!high)continue;
                foreach(int k in Both){
                    Vector3 z=k<0?p:q,w=k<0?s:r;
                    Beam(z+Y(36.5f),w+Y(35.48f),.24f,Pearl,41,4);
                }
                for(int j=0;j<3;j++){
                    float f=.24f+.25f*j;
                    Vector3 m=Vector3.Lerp(p,s,f)+Y(36.54f-1.06f*f),n=Vector3.Lerp(q,r,f)+Y(36.54f-1.06f*f);
                    Girder(m,n,.54f,.24f,Seam,41);
                }
                Vector3 g=P(51,a,0);
                Box(5,8,34.85f,36.6f,Aluminium,40,g.x,g.z,a);
                Box(4,6,36.6f,36.97f,Seam,40,g.x,g.z,a);
            }
            int legs=high?56:20;
            for(int i=0;i<legs;i++){
                float a=i*2*Mathf.PI/legs;
                Vector3 v=P(74.7f,a,0);
                Box(2.27f,1.72f,-4,13.9f,Concrete,43,v.x,v.z,a);
                if(!high)continue;
                foreach(int k in Both)
                    Beam(v+Y(10),P(74.7f,a+.034f*k,13.9f),.64f,Buff,43,5);
                Vector3 u=P(85.7f,a,0);
                Box(1.6f,1.84f,14.82f,20.85f,Concrete,43,u.x,u.z,a);
                Box(1.72f,1.05f,24.1f,33.73f,Buff,43,u.x*1.085f,u.z*1.085f,a);
            }
            // Slender emergency footbridges span the segregated circulation ring.
            foreach(float angle in new[]{.234f,.962f,1.664f,2.364f,3.054f,3.74f,5.836f}){
                Vector3 p=P(88,angle,15.2f),q=P(118,angle,15.2f);
                Girder(p,q,4.4f,1.2f,Concrete,43);
                Vector3 end=P(117,angle,0);
                Box(3.5f,4.16f,-4,15.2f,Buff,43,end.x,end.z,angle);
                if(!high)continue;
                Vector3 s=Right(q-p)*2;
                foreach(int k in Both)Girder(p+s*k+Y(1.1f),q+s*k+Y(1.1f),.28f,1.1f,Aluminium,41);
            }
            Approach(false);
            Approach(true);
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

        // Projecting ledges let upper floors cast a shadow on the curtain wall.
        void Floors(float x,float z,float w,float d,float bottom,float top,int levels,int glass,int metal)
        {
            Box(w,d,bottom,top,glass,16,x,z);
            int stride=high?1:Mathf.Max(2,levels-1);
            for(int i=1;i<levels;i+=stride){
                float y=Mathf.Lerp(bottom,top,(float)i/levels);
                Box(w+1.38f,d+1.3f,y-1.55f,y+.26f,metal,41,x,z);
            }
            Box(w+2,d+1.8f,top-.55f,top+.55f,metal,40,x,z);
            if(!high)return;
            int n=Mathf.CeilToInt(d/8);
            for(int i=0;i<n;i++){
                float u=z+d*((i+.5f)/n-.5f);
                foreach(int k in Both)Box(.62f,.42f,bottom,top,Aluminium,41,x+k*w*.5f,u);
            }
        }

        // Built-up rectangular box girder between arbitrary 3D points, including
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

        // Exit from the two cut-and-cover tunnels, then the suspended airport loop.
        static readonly float[] In={44.2f,-246.3f,44.3f,-201.1f,44.7f,-186.9f,45.3f,-172.2f,46.8f,-157.3f,48.8f,-142.9f,52.1f,-126.7f,54.2f,-117.3f,68.9f,-92.5f,89.2f,-57.4f};
        static readonly float[] Out={-3.8f,-252.5f,-8.8f,-222,-14.1f,-189.8f,-19.4f,-166.7f,-25.1f,-148.3f,-31.1f,-133.5f,-46.1f,-103.5f,-66.1f,-75.4f,-77.6f,-62.3f,-84.5f,-54,-88.2f,-49.6f,-94.2f,-39.2f,-98.6f,-30.1f};
        static float RoadY(float z,float entry)=>.17f+6.85f*Mathf.Clamp01((z-entry)/(-113-entry));
        static readonly float[] Spurs={-.31f,1.03f,2.31f,3.24f};
        static float LoopRadius(float a)
        {
            float u=Mathf.Clamp01((-a-.32f)/(.5718f-.32f)),v=Mathf.Clamp01((a-3.15f)/.2879f);
            return 105.5f+.57922f*u-2.4117f*v;
        }
        static float BeginAngle=>Mathf.Atan2(In[In.Length-1],In[In.Length-2]);
        static float EndAngle=>Mathf.PI+Mathf.Atan2(-Out[Out.Length-1],-Out[Out.Length-2]);
        static Vector3 LoopSection(float a,int side)
        {
            if(a<=BeginAngle+.00001f)return At(In,In.Length-2)+P(side*5.5f,BeginAngle,7.02f);
            if(a>=EndAngle-.00001f)return At(Out,Out.Length-2)+P(side*5.5f,EndAngle,7.02f);
            return P(LoopRadius(a)+side*5.5f,a,7.02f);
        }
        void Approach(bool east)
        {
            var path=east?In:Out;
            for(int i=2;i<path.Length;i+=2){
                Vector3 a=At(path,i-2)+Y(RoadY(path[i-1],path[1])),b=At(path,i)+Y(RoadY(path[i+1],path[1]));
                Vector3 p=Side(path,i-2)*5.25f,q=Side(path,i)*5.25f,t=Y(1.13f);
                if(i==path.Length-2)q=P(east?5.5f:-5.5f,east?BeginAngle:EndAngle,0);
                Quad(a-p,b-q,b+q,a+p,0x656971,43);
                Quad(a+p-t,b+q-t,b-q-t,a-p-t,Seam,43);
                Quad(a-p-t,b-q-t,b-q,a-p,Buff,43);
                Quad(b+q-t,a+p-t,a+p,b+q,Buff,43);
                if(!high)continue;
                foreach(int k in Both)Girder(a+p*k+Y(.8f),b+q*k+Y(.8f),.36f,.99f,Concrete,43);
                int marks=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/8));
                for(int j=0;j<marks;j++)
                    Girder(Vector3.Lerp(a,b,(j+.12f)/marks)+Y(.05f),Vector3.Lerp(a,b,(j+.53f)/marks)+Y(.05f),.2f,.06f,Pearl,42);
                if(b.y>1.9f){
                    Beam(V(b.x,-4,b.z),b-Y(.7f),.88f,Concrete,43,7);
                    Girder(b+q*.86f-Y(.95f),b-q*.86f-Y(.95f),1.73f,.87f,Concrete,43);
                }
            }
            if(!east)return;
            int n=high?112:34;
            for(int i=0;i<n;i++){
                float a=Mathf.Lerp(BeginAngle,EndAngle,(float)i/n),b=Mathf.Lerp(BeginAngle,EndAngle,(i+1f)/n);
                Vector3 p=LoopSection(a,-1),q=LoopSection(b,-1),r=LoopSection(b,1),s=LoopSection(a,1);
                Quad(p,q,r,s,0x656971,43);
                Quad(s-Y(1.21f),r-Y(1.21f),q-Y(1.21f),p-Y(1.21f),Concrete,43);
                Quad(r-Y(1.21f),s-Y(1.21f),s,r,Buff,43);
                Quad(p-Y(1.21f),q-Y(1.21f),q,p,Buff,43);
                if(i%(high?5:3)==1){
                    Vector3 g=P(LoopRadius(a),a,0);
                    Box(2.12f,2.54f,-3,6,Concrete,43,g.x,g.z,a);
                }
                if(high){
                    bool merge=false;
                    foreach(float angle in Spurs)if(angle>a-.052f&&angle<b+.052f)merge=true;
                    if(!merge)Girder(p+Y(.81f),q+Y(.81f),.44f,.9f,Pearl,43);
                    Girder(r+Y(.81f),s+Y(.81f),.44f,.9f,Pearl,43);
                    if(i%2==0)Girder((p+s)*.5f+Y(.05f),(q+r)*.5f+Y(.05f),.19f,.075f,Pearl,42);
                }
            }
            // Short ramps bridge the final 38 cm to the lower transfer floor.
            foreach(float a in Spurs){
                Vector3 p=P(79.25f,a,7.4f),q=P(LoopRadius(a)-5.26f,a,7.02f);
                Girder(p,q,9,1.06f,Concrete,43);
                if(high)foreach(int k in Both){
                    Vector3 u=P(k*4.45f,a+Mathf.PI*.5f,.94f);
                    Girder(p+u,q+u,.38f,1.13f,Buff,43);
                }
            }
        }
        static readonly float[] NewHall={152,168,205,94,237,82,254,32,244,-82};
        static readonly float[] NewLink={-9,223,114,189,131,189};
        void Crown()
        {
            // The original satellites remain separate across the west apron.
            // Passengers arrive through tunnels below grade.
            Petal(-59.7f,264.8f,14.7f,270.7f);
            Petal(-216.2f,165,-163.3f,216.7f);
            Petal(-271.7f,-12.8f,-264.7f,60.8f);
            Petal(-242.6f,-123,-199.8f,-184.5f);
            Petal(125,240.2f,186,197);
            Petal(258.6f,-82.3f,227,-149.7f);
            // The east terminal incorporates the 2022 satellite junction and
            // the narrow north link. The concave glass frontage faces the drum.
            Course(NewHall,25.2f,-4,5.4f,Concrete,43,false);
            Course(NewHall,27.18f,5.4f,13.44f,Pane,18,false);
            Course(NewHall,29.1f,13.44f,14.32f,Aluminium,40,true,true);
            Course(NewHall,15.2f,14.32f,15.72f,Charcoal,40);
            Course(NewLink,4.45f,5.46f,9.27f,Pane,18,true,true);
            Course(NewLink,4.8f,9.27f,9.8f,Aluminium,41);
            // The northern end of the new lounge spreads into a wedge.
            Vector3[] shape={V(122,0,155),V(183,0,196),V(250,0,101),V(231,0,64),V(182,0,68)};
            Plate(shape,-4,5.45f,Concrete,43);
            Plate(shape,5.45f,13.96f,Blue,18);
            Plate(shape,13.96f,14.82f,Seam,40);
            if(!high)return;
            for(int j=0;j<5;j++){
                float x=8+j*23.6f;
                Beam(V(x,-4,221-(x+2)*.276f),V(x,5.5f,221-(x+2)*.276f),.55f,Concrete,43,6);
            }
            for(int j=0;j<shape.Length;j++){
                Vector3 a=shape[j],b=shape[(j+1)%shape.Length];
                int count=Mathf.CeilToInt((b-a).magnitude/6);
                for(int i=0;i<count;i++){
                    Vector3 t=Vector3.Lerp(a,b,(float)i/count);
                    Beam(t+Y(5),t+Y(14.22f),.18f,Aluminium,41,5);
                }
            }
            for(int j=2;j<NewHall.Length;j+=2){
                Vector3 a=At(NewHall,j-2),b=At(NewHall,j),d=Right(b-a);
                int n=Mathf.RoundToInt((b-a).magnitude/6.7f);
                for(int i=0;i<n;i++){
                    Vector3 p=Vector3.Lerp(a,b,(i+.5f)/n);
                    foreach(int k in Both)Beam(p+d*13.7f*k+Y(5.4f),p+d*13.7f*k+Y(13.65f),.23f,Pearl,41,5);
                    if(i%4==2)Box(8,4,15.72f,16.97f,Seam,40,p.x,p.z,Mathf.Atan2(b.z-a.z,b.x-a.x));
                }
            }
        }
        void Plate(Vector3[] outline,float lo,float hi,int colour,int kind)
        {
            Vector3[] a=new Vector3[outline.Length],b=new Vector3[a.Length];
            for(int i=0;i<a.Length;i++){
                a[i]=outline[i]+Y(lo);b[i]=outline[i]+Y(hi);
            }
            Loft(a,b,colour,kind);
        }
        static Vector3[] Leaf(Vector3 basePoint,float scale)
        {
            Vector3 u=basePoint.normalized,t=Right(u),o=basePoint-u*22;
            return new[]{o+(u*22-t*37.5f)*scale,o+(u*22+t*37.5f)*scale,
                o+(-u*23+t*18.8f)*scale,o+(-u*23-t*18.8f)*scale};
        }
        void Petal(float ax,float az,float bx,float bz)
        {
            Vector3 o=V((ax+bx)*.5f,0,(az+bz)*.5f),u=o.normalized,t=Right(u);
            var inner=Leaf(o,.93f);var rim=Leaf(o,1.064f);
            Plate(inner,-3,5.52f,Concrete,43);
            Plate(rim,5.52f,6.44f,Buff,43);
            Plate(Leaf(o,1),6.44f,11.77f,Smoke,16);
            Plate(rim,11.77f,12.72f,Buff,43);
            Plate(Leaf(o,.82f),12.72f,13.46f,Aluminium,41);
            Plate(Leaf(o,.64f),13.46f,13.97f,Snow,41);
            Vector3 a=o-u*21;
            Drum(high?16:8,3.4f,3.1f,13.97f,14.46f,Blue,18,a.x,a.z);
            Vector3 b=o-u*53,c=o-u*40;
            Girder(b+Y(9.8f),c+Y(12.3f),14,5.42f,Concrete,43);
            if(!high)return;
            var lip=Leaf(o,1);
            for(int j=0;j<4;j++){
                Vector3 v=lip[j],w=lip[(j+1)%4];
                int n=Mathf.CeilToInt((w-v).magnitude/7);
                for(int i=0;i<n;i++){
                    Vector3 m=Vector3.Lerp(v,w,(i+.5f)/n);
                    Beam(m+Y(6.29f),m+Y(12.05f),.18f,Aluminium,41,4);
                }
            }
            for(int j=-2;j<=2;j++){
                Vector3 p=o-u*4+t*(j*11.4f);
                Box(6,3.5f,12.66f,14.26f,Seam,40,p.x,p.z,Mathf.Atan2(t.z,t.x));
                Girder(p+Y(14.54f)-t*2.42f,p+Y(14.54f)+t*2.42f,2.9f,.42f,Charcoal,40);
            }
        }

        // Analytic normals carry the metal skin around the undercut at the edge
        // of the roof. Facade returns and the structural ribs keep their own normals.
        Vector3 SkinNormal(float x,float f,bool tube)
        {
            float t=tube?Mathf.PI*f:2.31f*f-.37f;
            float slope=tube?.009418f-.00057241f*(x-2710):.00131f*(x-2509);
            Vector3 cross=V(-slope,0,1).normalized;
            Vector3 n=Y((tube?15:19.3f)*Mathf.Sin(t))-cross*((tube?12.5f:15.2f)*Mathf.Cos(t));
            return Rotate(n.normalized,yaw);
        }
        void Skin(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float x,float q,float u,float v,bool tube,int tone,int style)
        {
            int i=m.V.Count;
            Quad(a,b,c,d,tone,style);
            m.Normals[i]=SkinNormal(x,u,tube);
            m.Normals[i+1]=SkinNormal(x,v,tube);
            m.Normals[i+2]=SkinNormal(q,v,tube);
            m.Normals[i+3]=SkinNormal(q,u,tube);
        }
        // Multiple door banks are recessed behind the passenger pick-up colonnade.
        // All ground-floor framing stays behind the carriageway.
        void CurbWindows()
        {
            if(!high)return;
            for(int j=0;j<55;j++){
                float x=2371+j*7.32f;
                Vector3 p=Way(x,0,32.76f,false),q=Way(x,0,35.72f,false);
                Beam(p+Y(7.93f),p+Y(19.48f),.23f,Seam,41,6);
                Beam(Way(x,18.79f,30.7f,false),Way(x,24.44f,42.94f,false),.17f,Aluminium,41,5);
                if(j%4!=2)continue;
                Beam(p+Y(16.07f),q+Y(13.1f),.24f,Pearl,41,5);
                Vector3 l=Way(x-2.58f,8.26f,33.02f,false),r=Way(x+2.58f,8.26f,33.02f,false);
                Quad(l,r,r+Y(3.31f),l+Y(3.31f),Blue,18);
                Girder(l+Y(3.57f),r+Y(3.57f),1.34f,.39f,Seam,41);
                for(int k=0;k<=2;k++){
                    Vector3 s=Vector3.Lerp(l,r,k*.5f);
                    Beam(s,s+Y(3.43f),.13f,Buff,41,5);
                }
            }
            // Dashed lane divider and a continuous raised apron-side sill.
            for(int i=0;i<45;i++){
                float x=2357+i*9.24f;
                Girder(Way(x,8.29f,39,false),Way(x+4.2f,8.29f,39,false),.18f,.06f,Pearl,42);
                Girder(Way(x,9.05f,44.88f,false),Way(x+9.24f,9.05f,44.88f,false),.34f,.91f,Concrete,43);
            }
        }
        static Vector3 Way(float x,float y,float d,bool tube)
        {
            float delta=x-(tube?2710:2509);
            float z=tube?-1367.883f+.009418f*delta-.000286205f*delta*delta:-1236.7f+.000655f*delta*delta;
            float slope=tube?.009418f-.00057241f*delta:.00131f*delta;
            return V(x,y,z)+V(-slope,0,1).normalized*d;
        }
        // A rectangular course following a curved datum, with a true soffit.
        void Ribbon(bool tube,float lo,float hi,float w,float y,float top,int col,int kind,bool bottom,float lateral=0)
        {
            int n=tube?(high?38:11):(high?30:12);
            for(int j=0;j<n;j++){
                float x=Mathf.Lerp(lo,hi,(float)j/n),z=Mathf.Lerp(lo,hi,(j+1f)/n);
                Vector3 a=Way(x,y,lateral+w,tube),b=Way(z,y,lateral+w,tube);
                Vector3 c=Way(z,y,lateral-w,tube),d=Way(x,y,lateral-w,tube),v=Y(top-y);
                Quad(a,b,b+v,a+v,col,kind);
                Quad(c,d,d+v,c+v,col,kind);
                Quad(a+v,b+v,c+v,d+v,col,kind);
                if(bottom)Quad(d,c,b,a,Seam,43);
                if(j==0)Quad(d,a,a+v,d+v,col,kind);
                if(j==n-1)Quad(b,c,c+v,b+v,col,kind);
            }
        }
        // Curved check-in frontage. The zinc skin folds almost vertically at
        // the apron side, with slots between each of the sixteen structural bays.
        static Vector3 Curl(float x,float f)
        {
            float a=2.31f*f-.37f;
            return Way(x,14.1f+15.2f*Mathf.Sin(a),-18.8f-19.3f*Mathf.Cos(a),false);
        }
        void KHall()
        {
            Ribbon(false,2363,2778,33,-4,6.41f,Concrete,43,false);
            Ribbon(false,2366,2774,32.55f,6.41f,19.2f,Smoke,16,false);
            Ribbon(false,2363,2778,35,11.5f,12.93f,Aluminium,41,true);
            foreach(int side in Both){
                float x=side<0?2362:2777;
                Vector3 q=Way(x,0,0,false);
                Drum(high?36:14,32.3f,32.3f,-3,18.2f,0xc7c6bd,43,q.x,q.z);
                Drum(high?36:14,32.6f,32.63f,18.2f,19.45f,Zinc,41,q.x,q.z);
                if(high)for(int j=0;j<19;j++){
                    float a=1.526f+.154f*j+(side>0?Mathf.PI:0);
                    Vector3 p=q+P(32.36f,a,0);
                    for(int i=0;i<4;i++)
                        Box(.42f,1.62f,5.3f+3.2f*i,6.87f+3.2f*i,Smoke,18,p.x,p.z,a);
                }
            }
            int count=high?48:16,steps=high?13:6;
            for(int j=0;j<count;j++){
                float x=2338+454f*j/count,q=2338+454f*(j+1)/count;
                bool slot=high&&j%3==0;
                float end=slot?x+2.2f:q;
                for(int i=0;i<steps;i++){
                    float u=(float)i/steps,v=(float)(i+1)/steps;
                    Vector3 a=Curl(x,u),b=Curl(x,v),c=Curl(end,v),d=Curl(end,u);
                    // The overhanging circular return is also seen from below.
                    Skin(a,b,c,d,x,end,u,v,false,slot?Pane:Aluminium,slot?18:40);
                    if(slot)Skin(d,c,Curl(q,v),Curl(q,u),end,q,u,v,false,Aluminium,40);
                    if(j==0)Quad(a-Y(.95f),b-Y(.95f),b,a,Seam,41);
                    if(j==count-1){
                        Vector3 p=Curl(q,u),r=Curl(q,v);
                        Quad(r-Y(.95f),p-Y(.95f),p,r,Seam,41);
                    }
                }
                foreach(int k in Both){
                    float cut=k==1?end:x;
                    if(!slot&&k==1)continue;
                    float finish=k==1?q:end;
                    Vector3 near=Curl(cut,1),far=Curl(finish,1);
                    Vector3 a=Way(cut,25.2f,43,false),b=Way(finish,25.2f,43,false);
                    bool light=slot&&k<0;
                    Quad(near,a,b,far,light?Pane:0x919ea5,light?18:40);
                    Quad(a-Y(1.17f),b-Y(1.17f),b,a,Seam,41);
                    Vector3 c=Way(cut,18.9f,31,false),d=Way(finish,18.9f,31,false);
                    Quad(c,d,b-Y(1.12f),a-Y(1.12f),Blue,18);
                    if(high&&slot&&k<0){
                        Beam(near,a,.19f,Aluminium,41,5);
                        Beam(c,a,.29f,Pearl,41,5);
                        Beam(c-Y(8),Way(cut,9,-33,false),.22f,Seam,41,4);
                        Vector3 foot=Way(cut,0,-35,false);
                        Box(2,2,-3,10.29f,Concrete,43,foot.x,foot.z);
                    }
                }
            }
            // The narrow waist between the two curved buildings is deliberately
            // retained. The two shoulders stop short of the apron-facing notches.
            Floors(2576,-1283,51,48,-4,16,3,Pane,Aluminium);
            Floors(2538,-1326,124,65,-4,16.84f,3,Pane,Seam);
            Floors(2633,-1329,72,47,-3,16.42f,3,Pane,Aluminium);
            // The screened connection follows the gallery wall, not the longer
            // chord of the concourse. Its outer ends leave the apron notches open.
            Ribbon(true,2507,2655,7.8f,5.72f,6.78f,Concrete,43,true,20);
            Ribbon(true,2507,2655,7.56f,6.78f,12.11f,Pane,18,false,20);
            Ribbon(true,2507,2655,8.04f,12.11f,13.34f,Aluminium,41,true,20);
            if(high)for(int i=0;i<6;i++){
                float x=2484+i*19;
                Girder(V(x,17.65f,-1343),V(x+4,17.65f,-1299),4.2f,.42f,Blue,18);
                Box(8,7,17.4f,19.4f,Seam,40,x+4,-1311);
            }
            Ribbon(false,2352,2782,6,6.87f,8.24f,0x696f75,43,true,39);
            if(high)for(int i=0;i<19;i++){
                Vector3 a=Way(2358+i*23,0,41,false);
                Beam(a-Y(3),a+Y(7.37f),.67f,Concrete,43,7);
            }
            CurbWindows();
            Road(KWest,RampHalf,8.24f,.1f);
            Road(KEast,RampHalf,8.24f,.1f);
        }

        // Rebuilt Hall K. The 650 m jetty follows a shallow horizontal arc. Its
        // 30 m by 12.5 m glazed vault is supported by 152 steel arch frames.
        static Vector3 Arch(float x,float u)
        {
            float a=Mathf.PI*u;
            return Way(x,9.75f+12.5f*Mathf.Sin(a),-15*Mathf.Cos(a),true);
        }
        void Jetty()
        {
            Ribbon(true,2291,2935,14.14f,-4,5.87f,Concrete,43,false);
            Ribbon(true,2291,2935,15.94f,5.87f,6.68f,Aluminium,41,true);
            Ribbon(true,2291,2935,14.75f,6.68f,9.97f,Smoke,18,false);
            int length=high?151:18,steps=high?18:9;
            for(int j=0;j<length;j++){
                float x=2291+644f*j/length,q=2291+644f*(j+1)/length;
                for(int i=0;i<steps;i++){
                    float u=(float)i/steps,v=(float)(i+1)/steps;
                    Vector3 a=Arch(x,u),b=Arch(x,v),c=Arch(q,v),d=Arch(q,u);
                    int tone=i<steps*.23f||i>=steps*.77f?0x587685:0x809ca8;
                    Skin(a,b,c,d,x,q,u,v,true,tone,18);
                    if(high){
                        // The raised mullion is a shallow strip following the vault.
                        Vector3 h=V(0,.15f,0)+Right(d-a)*(.15f*Mathf.Cos(u*Mathf.PI));
                        Vector3 k=V(0,.15f,0)+Right(d-a)*(.15f*Mathf.Cos(v*Mathf.PI));
                        Quad(a+h,b+k,Vector3.Lerp(b,c,.064f)+k,Vector3.Lerp(a,d,.064f)+h,Aluminium,41);
                        if(j==length-1)Beam(c,d,.26f,Pearl,41,5);
                        if(i==4||i==13)Beam(a,d,.15f,Seam,41,4);
                    }
                    if(j==0||j==length-1){
                        Vector3 p=j==0?a:c,r=j==0?b:d;
                        Vector3 centre=Way(j==0?x:q,9.75f,0,true);
                        if(j==0)Triangle(centre,r,p,Pane,18);
                        else Triangle(centre,r,p,Pane,18);
                        if(high&&i%2==1)Beam(centre,r,.18f,Aluminium,41,5);
                    }
                }
            }
            if(high)for(int j=0;j<36;j++){
                float x=2299+j*17.9f;
                foreach(int k in Both){
                    Vector3 p=Way(x,0,14.55f*k,true);
                    Box(1.47f,1.62f,-3,6.6f,Concrete,43,p.x,p.z);
                    Beam(p+Y(3.51f),Way(x,6.43f,16.73f*k,true),.43f,Buff,43,5);
                }
            }
        }

        // Deep mullions continue below the eaves. In the transfer block, the
        // central row of raking struts remains above the roadway clearance.
        void GalleryWall(Vector3 a,Vector3 b,Vector3 normal)
        {
            float length=(b-a).magnitude;
            Vector3 u=(b-a).normalized;
            int n=Mathf.Max(2,Mathf.RoundToInt(length/7.5f));
            Vector3 c=a+normal*.29f,d=b+normal*.29f;
            Girder(c+Y(11.25f),d+Y(11.25f),1.24f,1.38f,Aluminium,41);
            Girder(c+Y(18.36f),d+Y(18.36f),1.36f,.53f,Seam,41);
            if(!high)return;
            for(int j=0;j<=n;j++){
                Vector3 p=Vector3.Lerp(c,d,(float)j/n);
                Beam(p+Y(8.21f),p+Y(21.32f),.22f,Aluminium,41,6);
                if(j==n)continue;
                float width=length/n;
                Vector3 r=p+u*width;
                if(j%2==0){
                    Vector3 axis=(r+p)*.5f+normal*.61f;
                    foreach(int k in Both)
                        Beam(axis+Y(12.08f),axis+Y(20.89f)+u*(width*.48f*k),.19f,Pearl,41,5);
                }
                if(j%3==0){
                    Vector3 x=p-normal*.19f+u*.23f,z=r-normal*.19f-u*.23f;
                    Quad(x+Y(12.04f),z+Y(12.04f),z+Y(17.89f),x+Y(17.89f),Pane,18);
                }
            }
        }
        static readonly float[] KWest={2359,-1182,2323,-1178,2277,-1174,2201,-1171,2148,-1173};
        static readonly float[] KEast={2769,-1151,2805,-1136,2841,-1117,2866,-1108,2896,-1103,3017,-1096};
        static readonly float[] Transfer={2773,-1023,2790,-1016,2823,-1010.5f,2925,-1026,2980,-1031,3106,-1031};
        static float[] AxisOf(bool m,float lo,float hi)
        {
            float x=m?3570:3125;
            return new[]{x-.0805f*(lo+1060),lo,x-.0805f*(hi+1060),hi};
        }
        void Satellite(bool mWing)
        {
            // The public road descends into tunnels through both satellites. Raised
            // central floors preserve both longitudinal envelopes at the apron datum.
            float w=mWing?36:50,peak=mWing?19.2f:20.4f;
            int metal=mWing?Aluminium:0xbfc4c0;
            float[] full=AxisOf(mWing,mWing?-1467:-1488,mWing?-714:-746);
            foreach(int k in Both){
                float[] leg=AxisOf(mWing,k<0?full[1]:(mWing?-1000:-1040),k<0?-1116:full[3]);
                Course(leg,w-3,-3,5.8f,Concrete,43,false);
                if(high)Course(leg,w-.9f,5.72f,6.68f,Seam,41,true,true);
            }
            Course(full,w,5.78f,peak-2.1f,mWing?Blue:Pane,18,false,true);
            Course(full,w+2.34f,peak-2.1f,peak-1.2f,metal,41,true,true);
            if(high)Course(full,w+1,10.21f,11.63f,Aluminium,41,true,true);
            // High, narrow skylight on L and an asymmetric low sail on M.
            Vector3 a=At(full,0),b=At(full,2),u=Right(b-a);
            int n=high?16:6;
            for(int j=0;j<n;j++){
                float f=(float)j/n,g=(float)(j+1)/n;
                float r=(w+4)*(f-.5f),s=(w+4)*(g-.5f);
                float p=peak+3.1f*Mathf.Sin(Mathf.PI*f)+(mWing?2.1f*f:0);
                float q=peak+3.1f*Mathf.Sin(Mathf.PI*g)+(mWing?2.1f*g:0);
                Vector3 v=u*r+Y(p),z=u*s+Y(q);
                bool pane=mWing?j==n/4:j==n/2;
                Quad(a+v,b+v,b+z,a+z,pane?Blue:metal,pane?18:40);
                Vector3 edge=Y(peak-1.3f);
                Quad(a+u*s+edge,a+u*r+edge,a+v,a+z,Pane,18);
                Quad(b+u*r+edge,b+u*s+edge,b+z,b+v,Pane,18);
            }
            foreach(int k in Both){
                float y=peak+(k>0&&mWing?2.1f:0);
                Course(full,2.33f,peak-1.35f,y,Seam,41,true,true,k*(w*.5f+.86f));
                if(!high)continue;
                int count=mWing?47:46;
                for(int j=0;j<count;j++){
                    Vector3 p=Vector3.Lerp(a,b,(j+.5f)/count)+u*k*(w*.5f+.08f);
                    Beam(p+Y(6.1f),p+Y(peak-1.21f),.27f,Aluminium,41,5);
                    Beam(p+Y(peak-5.3f),p+u*(k*2.32f)+Y(y-.55f),.24f,Pearl,41,5);
                    if(j%2==1){
                        Vector3 r=p-u*k*(w*.23f);
                        Box(4.5f,11.3f,peak+1.3f,peak+4.56f,Seam,40,r.x,r.z,.0803f);
                        Box(3.83f,10.8f,peak+4.56f,peak+4.92f,0x586871,40,r.x,r.z,.0803f);
                    }
                }
            }
            if(!mWing){
                // Wider twin-level waiting bays on the eastern side of Galerie Parisienne.
                foreach(float t in new[]{-801f,-870,-940,-1002,-1222,-1311,-1402,-1478}){
                    float x=3125-.0805f*(t+1060);
                    float[] bay={x+16,t,x+48,t+3.75f};
                    Course(bay,23,5.06f,6.25f,Concrete,43,true,true);
                    Course(bay,22.5f,6.25f,13.89f,Pane,16,false);
                    Course(bay,24,13.89f,14.8f,Aluminium,40);
                    if(high)foreach(int k in Both)Beam(V(x+41,-3,t+3+k*8),V(x+41,5.55f,t+3+k*8),.76f,Concrete,43,6);
                }
            }
            float[] block=mWing?new float[]{3456,-1066,3630,-1052}:new float[]{3098,-1094,3180,-1087.4f};
            float span=mWing?111:96;
            Course(block,span,6.31f,8.42f,Concrete,43,true,true);
            Course(block,span-1,8.42f,21.14f,Smoke,18,false);
            Course(block,span+2,21.14f,22.48f,Aluminium,41,true,true);
            int bays=mWing?11:5;
            Vector3 l=At(block,0),r1=At(block,2),side=Right(r1-l);
            Vector3 normal=(r1-l).normalized,eave=side*(span*.5f-.46f);
            GalleryWall(l+eave,l-eave,-normal);
            GalleryWall(r1-eave,r1+eave,normal);
            GalleryWall(l-eave,r1-eave,-side);
            GalleryWall(r1+eave,l+eave,side);
            for(int i=0;i<bays;i++){
                Vector3 c=Vector3.Lerp(l,r1,(i+.5f)/bays);
                float width=(l-r1).magnitude/bays;
                Vector3 s=c-side*(span*.5f),e=c+side*(span*.5f);
                Girder(s+Y(22.96f),e+Y(24.71f),width-.79f,1.17f,mWing?0xb6bdbe:0x96a6aa,40);
                if(high){
                    Girder(s+Y(23.19f),e+Y(24.95f),1.34f,.43f,Pane,18);
                    foreach(int d in Both){
                        Vector3 p=c+side*d*(span*.5f-3.55f);
                        Beam(p-Y(4),p+Y(6.93f),.84f,Concrete,43,8);
                        Beam(p+Y(7.5f),p+Y(21.7f),.53f,Aluminium,41,6);
                        foreach(int k in Both)
                            Beam(p+Y(16.89f),p+Y(22.32f)+(r1-l).normalized*(k*6.98f),.27f,Pearl,41,5);
                    }
                }
            }
        }
        void ModuleP()
        {
            // The 2F to L connection has opaque south panels and a glazed north face.
            Course(Transfer,20,6.24f,7.48f,Concrete,43,true,true);
            Course(Transfer,19.26f,7.48f,24.52f,Pane,18,false);
            Course(Transfer,1.42f,7.44f,24.65f,Buff,43,true,true,9.38f);
            Course(Transfer,21,24.5f,25.45f,Aluminium,40,true,true);
            for(int j=2;j<Transfer.Length;j+=2){
                Vector3 a=At(Transfer,j-2),b=At(Transfer,j),u=Right(b-a);
                int n=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/18));
                for(int i=0;i<n;i++){
                    Vector3 p=Vector3.Lerp(a,b,(i+.5f)/n);
                    Beam(p-Y(4),p+Y(6.65f),.88f,Concrete,43,high?7:4);
                    if(!high)continue;
                    foreach(int d in Both){
                        Beam(p+u*d*9.96f+Y(7.32f),p+u*d*9.96f+Y(24.7f),.22f,Seam,41,5);
                        Beam(p+Y(3.56f),p+u*d*6.27f+Y(6.41f),.46f,Concrete,43,5);
                    }
                    Box(7.7f,5.2f,25.4f,26.7f,Seam,40,p.x,p.z);
                }
            }
        }
        static readonly Vector3 SurveyOrigin=V(-1680,0,600);
        const float RampHalf=7.3f;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            Vector3 Local(float x,float lateral)=>SurveyOrigin+Way(x,8.24f,lateral,false);
            for(int i=0;i<30;i++){
                float a=Mathf.Lerp(2352,2782,i/30f),b=Mathf.Lerp(2352,2782,(i+1f)/30);
                deck.Quad(Local(a,45),Local(b,45),Local(b,33),Local(a,33));
            }
            void Lane(float[] path) {
                float length=0,run=0;
                for(int j=2;j<path.Length;j+=2)length+=(At(path,j)-At(path,j-2)).magnitude;
                for(int j=2;j<path.Length;j+=2){
                    var a=SurveyOrigin+At(path,j-2);var b=SurveyOrigin+At(path,j);
                    float span=(b-a).magnitude;
                    a+=Y(Mathf.Lerp(8.24f,.1f,run/length));run+=span;
                    b+=Y(Mathf.Lerp(8.24f,.1f,run/length));
                    var p=Side(path,j-2)*RampHalf;var q=Side(path,j)*RampHalf;
                    deck.Quad(a-p,b-q,b+q,a+p);
                }
            }
            Lane(KWest);Lane(KEast);
            return deck.Graded(origin,RoadFloor.Levels.First|RoadFloor.Levels.Third);
        }
        void Road(float[] route,float half,float start,float end)
        {
            float total=0;
            for(int i=2;i<route.Length;i+=2)total+=(At(route,i)-At(route,i-2)).magnitude;
            float y=start;
            for(int i=2;i<route.Length;i+=2){
                Vector3 a=At(route,i-2),b=At(route,i);
                float span=(b-a).magnitude;
                a+=Y(y);y+=(end-start)*span/total;b+=Y(y);
                Vector3 p=Side(route,i-2)*half,q=Side(route,i)*half,t=Y(1.18f);
                Quad(a-p,b-q,b+q,a+p,0x696f75,43);
                Quad(a+p-t,b+q-t,b-q-t,a-p-t,Concrete,43);
                Quad(a-p-t,b-q-t,b-q,a-p,Aluminium,41);
                Quad(b+q-t,a+p-t,a+p,b+q,Aluminium,41);
                if(!high)continue;
                foreach(int d in Both)Girder(a+p*d+Y(.84f),b+q*d+Y(.84f),.41f,1.08f,Concrete,43);
                int n=Mathf.Max(1,Mathf.CeilToInt(span/23));
                for(int j=0;j<n;j++){
                    Vector3 v=Vector3.Lerp(a,b,(j+.5f)/n);
                    if(v.y>1.4f)Beam(V(v.x,-4,v.z),v-Y(.7f),.88f,Concrete,43,7);
                }
            }
        }

        // Surveyed fixed galleries and telescoping arms use separate profiles.
        // Shorter service connections meet at one fixed bearing rather than using
        // multiple coincident posts. Additional aircraft positions are inferred.
        void Boarding()
        {
            foreach(var p in Stems){
                if(high){
                    Course(p,5.74f,5.21f,5.96f,Concrete,43,true,true);
                    Course(p,5.46f,5.96f,10.35f,Pane,16,false);
                    Course(p,6.15f,10.35f,11.06f,Aluminium,40,true,true);
                    Vector3 v=At(p,p.Length-2);
                    Drum(10,1.24f,1.1f,-3,5.7f,Concrete,43,v.x,v.z);
                    Drum(12,3.32f,3.32f,5.4f,10.69f,Seam,40,v.x,v.z);
                    Drum(12,3.48f,3.33f,10.69f,11.28f,Pearl,41,v.x,v.z);
                    Vector3 a=At(p,0);
                    if((a-v).magnitude>15)
                        foreach(int k in Both){
                            Vector3 u=Vector3.Lerp(a,v,.5f)+Right(v-a)*2.71f*k;
                            Beam(u+Y(5.7f),u+Y(10.6f),.17f,Aluminium,41,4);
                        }
                }
                else Course(p,5.97f,5.45f,10.57f,Aluminium,41,true,false);
            }
            foreach(var p in Arms){
                if(!high){
                    Course(p,3.52f,5.06f,8.41f,Aluminium,40,true,false);
                    continue;
                }
                for(int j=2;j<p.Length;j+=2){
                    float h=9.57f-(j-2)*1.48f/(p.Length-2),y=9.57f-j*1.48f/(p.Length-2);
                    float w=3.78f-.32f*j/(p.Length-2);
                    Vector3 a=At(p,j-2)+Y(h),b=At(p,j)+Y(y),u=Right(b-a)*(w*.5f+.044f);
                    Vector3 d=V(b.x-a.x,0,b.z-a.z).normalized;
                    a-=d*.38f;b+=d*.38f;
                    Girder(a,b,w,3.31f,Aluminium,40);
                    Girder(a+Y(.08f),b+Y(.08f),w+.16f,.27f,Pearl,41);
                    Quad(a-u-Y(1.88f),b-u-Y(1.88f),b-u-Y(.77f),a-u-Y(.77f),Smoke,18);
                    Quad(b+u-Y(1.88f),a+u-Y(1.88f),a+u-Y(.77f),b+u-Y(.77f),Smoke,18);
                    if((b-a).magnitude>13){
                        Vector3 c=(a+b)*.5f;
                        Girder(c-d*.53f,c+d*.53f,w+.26f,3.5f,Seam,41);
                    }
                    if(j!=p.Length-2)continue;
                    Girder(b-1.94f*d,b+d*.21f,3.83f,3.55f,Charcoal,40);
                    foreach(int k in Both){
                        Vector3 leg=b-d*3.05f+u*.68f*k;
                        Beam(leg-Y(y-.52f),leg-Y(3.05f),.23f,Seam,41,5);
                        Box(1.58f,.84f,-.15f,1.16f,Charcoal,42,leg.x,leg.z,Mathf.Atan2(d.z,d.x));
                    }
                }
            }
        }

        public static bool Covers(float east,float north)
        {
            float x=east+1680,z=north-600;
            if(x< -310 || x>3712 || z< -1549 || z>320)return false;
            if(x<390){
                if(x*x+z*z<121*121||NearPath(In,x,z,6.8f)||NearPath(Out,x,z,6.8f))return true;
                if(NearPath(NewHall,x,z,16)||NearPath(NewLink,x,z,3.3f))return true;
            }else if(x<2070)return false;
            else if(NearPath(Transfer,x,z,11.4f)||NearPath(KWest,x,z,8.4f)||NearPath(KEast,x,z,8.4f))return true;
            if(x>2320&&x<2820){
                float u=x-2509;
                if(Mathf.Abs(z+1236.7f-.000655f*u*u)<49)return true;
            }
            foreach(var f in Outlines)if(Inside(f,x,z))return true;
            foreach(var p in Stems)if(NearPath(p,x,z,3.85f))return true;
            foreach(var p in Arms)if(NearPath(p,x,z,2.3f))return true;
            return false;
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
        static bool Inside(float[] p,float x,float z)
        {
            bool hit=false;
            for(int j=p.Length-2,i=0;i<p.Length;j=i,i+=2)
                if((p[i+1]>z)!=(p[j+1]>z) && x<(p[j]-p[i])*(z-p[i+1])/(p[j+1]-p[i+1])+p[i])hit=!hit;
            return hit;
        }
        static readonly float[][] Outlines={
            new float[]{2287.3f,-1406.2f,2397.1f,-1381.5f,2393.9f,-1364.7f,2390.8f,-1365.6f,2390.2f,-1362.7f,2393.9f,-1362.7f,2394.7f,-1357.3f,2397.6f,-1361.8f,2400.6f,-1358.9f,2403.6f,-1360.6f,2402.9f,-1364.7f,2397.8f,-1364.1f,2401.3f,-1380.8f,2509,-1364.4f,2507.8f,-1353.5f,2489.3f,-1355,2489.1f,-1352.8f,2478.3f,-1353.9f,2478.5f,-1355.8f,2475.8f,-1356.1f,2470.4f,-1290.4f,2473.2f,-1290.1f,2473.4f,-1292.8f,2484.2f,-1291.5f,2484,-1289.1f,2549.1f,-1284,2548.7f,-1272.6f,2489.6f,-1273.2f,2435,-1269.4f,2379.6f,-1261.7f,2335.3f,-1252.6f,2336.8f,-1245.4f,2332.1f,-1239.3f,2330.4f,-1231.6f,2332,-1222.4f,2339.8f,-1210.2f,2346,-1205.8f,2351.4f,-1181.5f,2415.9f,-1193,2462.3f,-1198.1f,2541.6f,-1199.4f,2593.2f,-1195.2f,2666.3f,-1182.7f,2715.2f,-1169.3f,2780.3f,-1145.7f,2787.1f,-1163.3f,2800.1f,-1171.1f,2810.5f,-1185.8f,2811.3f,-1196.8f,2804.9f,-1206.8f,2808.2f,-1214.1f,2736.9f,-1240.8f,2686.4f,-1254.3f,2688.3f,-1261.8f,2658.9f,-1268.3f,2655.7f,-1266.1f,2631.2f,-1270.5f,2630.4f,-1266.3f,2619.3f,-1271.5f,2608.1f,-1272.8f,2607.5f,-1268.3f,2600.8f,-1269.3f,2605,-1303.4f,2669.8f,-1298.2f,2670,-1300.4f,2668.1f,-1300.4f,2671.1f,-1338.2f,2672.9f,-1340.1f,2654.1f,-1341.6f,2654.6f,-1352.5f,2762.2f,-1351.2f,2762.5f,-1334.5f,2759.7f,-1334.8f,2759.2f,-1332,2770.4f,-1330.3f,2772.6f,-1334.8f,2769.1f,-1336.6f,2766.4f,-1334.5f,2766,-1351.3f,2835.8f,-1354.2f,2836.2f,-1341.4f,2832.9f,-1341.5f,2832.2f,-1339.8f,2836.6f,-1339.4f,2838.7f,-1334.4f,2840.4f,-1339.5f,2843,-1337.4f,2846.5f,-1339.8f,2844.9f,-1343.5f,2840.1f,-1341.7f,2839.7f,-1354.4f,2908.9f,-1360.3f,2910.5f,-1345.8f,2907.8f,-1346.7f,2906.5f,-1344.8f,2911.8f,-1344.1f,2912.4f,-1339.2f,2914.4f,-1340.4f,2914.4f,-1345.8f,2918.1f,-1344,2920.4f,-1346.4f,2918.6f,-1350.2f,2914,-1348.1f,2912.6f,-1360.6f,2937.3f,-1363.8f,2933,-1396.9f,2908.6f,-1393.8f,2907.1f,-1409.8f,2910.2f,-1409.7f,2911.2f,-1411.6f,2909.6f,-1413.1f,2907.4f,-1411.6f,2907.4f,-1415.8f,2905.2f,-1417.2f,2903.4f,-1411.3f,2898.5f,-1410.1f,2899.6f,-1408.2f,2903.3f,-1409,2904.9f,-1393.5f,2836.7f,-1388,2835.9f,-1403.2f,2839,-1402.9f,2840,-1404.8f,2838.5f,-1406.3f,2836.3f,-1404.9f,2835,-1406.9f,2836.4f,-1409.1f,2834.3f,-1410.6f,2832.3f,-1404.8f,2827.4f,-1403.7f,2828.3f,-1401.9f,2832.1f,-1402.5f,2833,-1387.8f,2764.7f,-1384.8f,2764.7f,-1399.9f,2767.8f,-1399.5f,2768.9f,-1401.4f,2767.4f,-1403,2765.2f,-1401.6f,2765.4f,-1405.8f,2763.4f,-1407.4f,2761.1f,-1401.6f,2756.2f,-1400.7f,2757.1f,-1398.8f,2760.8f,-1399.4f,2761.3f,-1384.7f,2693.2f,-1384.7f,2693.4f,-1404.3f,2696.5f,-1403.9f,2697.6f,-1405.7f,2696.2f,-1407.3f,2693.9f,-1406,2692.7f,-1408.1f,2694.3f,-1410.2f,2692.2f,-1411.8f,2689.9f,-1406.1f,2684.9f,-1405.4f,2685.7f,-1403.4f,2689.5f,-1403.9f,2689.4f,-1384.8f,2621.4f,-1387.6f,2622.3f,-1402.3f,2626.5f,-1402.8f,2620.6f,-1407.3f,2613.5f,-1404.4f,2614.8f,-1401.8f,2618.2f,-1402.5f,2617.9f,-1387.9f,2549.6f,-1393.3f,2551,-1408.8f,2554,-1408.1f,2555.3f,-1409.8f,2554,-1411.5f,2551.6f,-1410.5f,2552,-1415.5f,2549.5f,-1416.3f,2547.6f,-1411,2542.6f,-1410.6f,2543.2f,-1408.6f,2547.1f,-1408.7f,2545.7f,-1393.6f,2478.3f,-1402,2480.6f,-1421.4f,2483.6f,-1420.6f,2485,-1422.3f,2483.7f,-1424,2481.3f,-1423.1f,2480.4f,-1425.3f,2482.2f,-1427.1f,2480.4f,-1429.1f,2477.3f,-1423.7f,2472.3f,-1423.6f,2472.9f,-1421.5f,2476.7f,-1421.5f,2474.4f,-1402.6f,2407.1f,-1413.8f,2409.7f,-1428.7f,2412.6f,-1427.7f,2414.1f,-1429.2f,2413,-1431.1f,2410.5f,-1430.3f,2409.7f,-1432.5f,2411.6f,-1434.3f,2410,-1436.3f,2406.5f,-1431.2f,2401.5f,-1431.4f,2402,-1429.3f,2405.8f,-1429,2402.9f,-1414.7f,2336.8f,-1428.3f,2340,-1443.1f,2342.9f,-1442.1f,2344.4f,-1443.6f,2343.3f,-1445.5f,2340.8f,-1444.7f,2340.1f,-1447,2342,-1448.7f,2340.4f,-1450.7f,2336.9f,-1445.6f,2331.9f,-1445.9f,2332.3f,-1443.8f,2336.1f,-1443.5f,2332.9f,-1429.3f,2295.4f,-1438.7f},
            new float[]{3451.4f,-1011.2f,3544.8f,-1001.9f,3538.7f,-928.3f,3500,-930.8f,3499.7f,-924.4f,3538,-921.6f,3532.7f,-857.8f,3496.3f,-861,3495.8f,-854.5f,3532.1f,-851.6f,3526.1f,-786,3491.2f,-788.6f,3490.9f,-782.5f,3525.6f,-779.8f,3521.1f,-726.3f,3523.4f,-726.1f,3522.3f,-713.8f,3488,-716,3487.8f,-712.3f,3525.9f,-709.5f,3526.7f,-713.5f,3555.8f,-711.5f,3557.7f,-723.1f,3562.2f,-723.1f,3566.6f,-776.3f,3603.4f,-773.7f,3604.1f,-780,3567.1f,-782.1f,3573.8f,-863.9f,3610.6f,-861.4f,3611.1f,-866.7f,3574.3f,-870.2f,3581.1f,-952.8f,3618.4f,-949.6f,3618.8f,-955.5f,3581.5f,-957.4f,3584.9f,-998.5f,3624.4f,-995.7f,3634.8f,-1109.1f,3593.9f,-1112.2f,3601.6f,-1208.2f,3637.6f,-1204.9f,3638.1f,-1210.8f,3602.1f,-1214.1f,3608.6f,-1295,3645.2f,-1292.4f,3646,-1299.6f,3609.1f,-1301.6f,3615.7f,-1383.8f,3652.7f,-1380.8f,3653.4f,-1387.3f,3616.2f,-1390,3620.8f,-1450.3f,3586.1f,-1454.5f,3587.6f,-1469.1f,3653.5f,-1463.9f,3653.8f,-1467.6f,3583.8f,-1473.7f,3581.8f,-1455,3580.1f,-1455.4f,3576.9f,-1417,3541.7f,-1420.3f,3541.1f,-1413.7f,3576.4f,-1411.3f,3570.9f,-1345,3535.5f,-1347.9f,3534.9f,-1341.7f,3570.4f,-1339.3f,3564.3f,-1274,3530,-1277.1f,3529.4f,-1270.3f,3563.7f,-1268,3558,-1201.7f,3524.7f,-1204.5f,3523.7f,-1198.3f,3557.4f,-1196,3551.7f,-1127.8f,3516.9f,-1130.3f,3516.6f,-1124.2f,3551,-1122,3550.3f,-1114.1f,3459.8f,-1120.4f},
            new float[]{3069.1f,-755.5f,3078.5f,-754.7f,3077.6f,-743.7f,3069.4f,-744.4f,3069.1f,-740.6f,3077.1f,-740,3076.7f,-734.8f,3080.7f,-734.5f,3082.3f,-754.5f,3096.6f,-753.4f,3096.0f,-746.3f,3130.2f,-743.5f,3135.7f,-791.8f,3150.8f,-790.6f,3150.6f,-788.4f,3157.4f,-787.8f,3159.5f,-813.8f,3137.5f,-814.7f,3141.3f,-861.7f,3156.5f,-860.4f,3156.2f,-857.7f,3163.4f,-857.1f,3165.6f,-885,3143.2f,-885.5f,3146.9f,-931.3f,3162.0f,-930.1f,3161.8f,-927.8f,3168.8f,-927.2f,3171.0f,-954.2f,3164.2f,-954.8f,3164.1f,-952.9f,3148.7f,-954.2f,3151.7f,-990.3f,3167.2f,-989,3167.0f,-987,3174.1f,-986.5f,3176.3f,-1013,3153.6f,-1014.3f,3155.7f,-1040.7f,3176.6f,-1039.1f,3184.6f,-1138.3f,3161.1f,-1140.2f,3166.9f,-1211.6f,3185.0f,-1210.2f,3184.8f,-1207.9f,3191.9f,-1207.4f,3194.2f,-1234.6f,3187.3f,-1235.1f,3187.0f,-1232,3168.6f,-1233.5f,3174.1f,-1301,3199.0f,-1297,3201.5f,-1324.5f,3176.1f,-1326,3181.4f,-1390.9f,3199.3f,-1389.5f,3199.2f,-1387.6f,3206.3f,-1387,3208.5f,-1414.3f,3201.2f,-1414.9f,3201.0f,-1411.8f,3183.5f,-1413.2f,3188.8f,-1478.9f,3207.1f,-1477.5f,3205.7f,-1460.3f,3212.7f,-1459.7f,3214.5f,-1482.9f,3189.8f,-1483.5f,3189.4f,-1501.9f,3156.5f,-1504.5f,3156.0f,-1497.8f,3154.0f,-1498,3152.5f,-1479.5f,3141.1f,-1480.5f,3141.6f,-1486.5f,3136.6f,-1486.9f,3136.1f,-1481.2f,3128.2f,-1481.8f,3127.9f,-1478.4f,3132.7f,-1478,3131.5f,-1463.7f,3126.5f,-1464.1f},
            new float[]{-94,8.3f,-86,38.6f,-75,57,-65.6f,67.7f,-44.6f,83,-33.5f,88.1f,-10.6f,93.5f,11.2f,93.2f,40.4f,85.5f,67.2f,66.7f,76.1f,55.4f,83.1f,44.2f,91.9f,21.2f,94.1f,-0.6f,92.3f,-20,85.8f,-38.6f,75.4f,-57.7f,55.1f,-76.2f,33.6f,-88,14.3f,-93,1,-94.1f,-19.3f,-92.1f,-32.8f,-88.4f,-52.8f,-78.1f,-76.4f,-56.5f,-91.5f,-24.9f,-93.8f,-12.6f},
            new float[]{105.6f,169.6f,118.9f,188.1f,112.5f,192.5f,125.5f,240.2f,186,196.8f,124.8f,155.6f,119.5f,160.2f,114.2f,153.6f,107,158.3f,111.4f,164.7f},
            new float[]{-242.6f,-123.3f,-195.2f,-111,-186.4f,-123.9f,-161.6f,-105.7f,-155.4f,-114.7f,-166.2f,-121.6f,-161.7f,-128.2f,-176.4f,-138.4f,-172,-144.7f,-200.4f,-184.5f},
            new float[]{172.2f,-87.9f,176.1f,-79.2f,187.1f,-83.8f,190.9f,-75.1f,207.2f,-83.6f,210.2f,-78.1f,258.6f,-82.3f,227,-149.7f,192.8f,-114.8f,199,-101},
            new float[]{-216.2f,165,-163.4f,216.7f,-143,172.7f,-154,161.9f,-134.7f,143.1f,-132.2f,138.2f,-136.6f,134.3f,-141.1f,134.8f,-146.2f,140.2f,-153.1f,135.9f,-166.3f,149.5f,-171.9f,144.1f},
            new float[]{-59.7f,264.8f,14.7f,270.7f,1.6f,224,-13.9f,222.7f,-11.7f,194.7f,-15.5f,192.7f,-21.2f,193.4f,-21.7f,201,-29.9f,202.1f,-31.7f,221.3f,-39.3f,220.4f},
            new float[]{-271.7f,-12.8f,-264.6f,60.8f,-220.7f,40.8f,-222.2f,24.8f,-193.1f,21.5f,-193.8f,14.2f,-202.2f,14.1f,-204.5f,5.6f,-223.7f,7,-224.2f,-0.2f},
            new float[]{-5.1f,223.5f,0.3f,224,113.6f,191.8f,117.5f,189.1f,113.3f,187,-1.9f,218.6f},
            new float[]{2776.6f,-1046.4f,2787.9f,-996.6f,2840.4f,-1008.3f,2923.8f,-1016.1f,2988.9f,-1019.8f,3080.5f,-1020,3081.1f,-1024.3f,3091.2f,-1023.3f,3092.8f,-1041.5f,3081.1f,-1040.7f,3081.7f,-1043.7f,2974.6f,-1041.7f,2912,-1038.5f,2825.4f,-1030.3f,2808.5f,-1031,2795,-1034.9f},
            new float[]{119.9f,154.4f,124.8f,155.6f,186,196.9f,250.4f,102.5f,268.3f,35,258.6f,-82.3f,229.6f,-80.1f,242.2f,31.6f,232.4f,64,182,68}
        };
        static readonly float[][] Stems={
            new float[]{-188.9f,163.2f,-200.6f,157.6f},
            new float[]{-166.3f,198.1f,-162.9f,215.7f},
            new float[]{-169.4f,196,-168.1f,212.1f},
            new float[]{-179.5f,186.1f,-184.9f,195.6f},
            new float[]{-194.3f,171.5f,-209.7f,171.4f},
            new float[]{-174.7f,156.6f,-176.9f,146.5f},
            new float[]{-162.5f,189.9f,-156.6f,202.1f},
            new float[]{-38.8f,256,-50.7f,265.5f},
            new float[]{-4.1f,258.8f,7.1f,270.1f},
            new float[]{0.2f,258.4f,14.3f,269.5f},
            new float[]{-2.3f,249.3f,10.0f,254.3f},
            new float[]{-33.1f,231.6f,-41.2f,224.8f},
            new float[]{-39.7f,245.8f,-52.2f,248.6f},
            new float[]{-246.1f,40.7f,-248.7f,53.5f},
            new float[]{-255.7f,45,-264.7f,60.8f},
            new float[]{-256.1f,40.6f,-265.4f,53.5f},
            new float[]{-257.4f,26.6f,-267.6f,30.1f},
            new float[]{-258.9f,10.9f,-270.1f,3.9f},
            new float[]{-259.4f,5.8f,-270.9f,-4.6f},
            new float[]{-249.2f,3.7f,-253.9f,-8},
            new float[]{-233.8f,7.8f,-228.2f,-1.2f},
            new float[]{-214.9f,-127,-225.1f,-118.8f},
            new float[]{-224.9f,-129.6f,-241.8f,-123.2f},
            new float[]{-223.1f,-133.2f,-238.8f,-129.1f},
            new float[]{-215,-144.8f,-225.4f,-148.4f},
            new float[]{-202.7f,-162.5f,-204.9f,-178.0f},
            new float[]{-197.9f,-163.4f,-196.8f,-179.4f},
            new float[]{-186.7f,-147.7f,-178.1f,-153.3f},
            new float[]{131.3f,199,120,215},
            new float[]{135.5f,210.7f,128,237},
            new float[]{146.1f,202.7f,148,222},
            new float[]{156.7f,194.8f,168,207},
            new float[]{161.5f,190,177,198},
            new float[]{203.9f,-111,195,-119},
            new float[]{212.4f,-116.8f,211,-130},
            new float[]{219.3f,-124.8f,224,-145},
            new float[]{226.7f,-112.6f,238,-122},
            new float[]{233.6f,-98.8f,251,-96},
            new float[]{242,-34,260,-34},
            new float[]{248,14,265,15},
            new float[]{242,43,262,44},
            new float[]{232,79,252,83},
            new float[]{213,117,230,127},
            new float[]{2336,-1421.4f,2336,-1444},
            new float[]{2409,-1406.6f,2409,-1432},
            new float[]{2479,-1395.3f,2479,-1423},
            new float[]{2549,-1386.8f,2549,-1411},
            new float[]{2620,-1381.0f,2620,-1405},
            new float[]{2692,-1378.1f,2692,-1407},
            new float[]{2763,-1378.2f,2763,-1402},
            new float[]{2834,-1381.1f,2834,-1405},
            new float[]{2908,-1387.2f,2908,-1410},
            new float[]{2329,-1403,2329,-1382},
            new float[]{2397,-1388.9f,2397,-1361},
            new float[]{2763,-1358.2f,2763,-1334},
            new float[]{2838,-1361.4f,2838,-1337},
            new float[]{2911,-1367.6f,2911,-1340},
            new float[]{3142.1f,-1484,3126.1f,-1484},
            new float[]{3139.1f,-1446,3123.1f,-1446},
            new float[]{3135.5f,-1401,3119.5f,-1401},
            new float[]{3132,-1358,3116,-1358},
            new float[]{3128.5f,-1315,3112.5f,-1315},
            new float[]{3125.1f,-1273,3109.1f,-1273},
            new float[]{3121.5f,-1228,3105.5f,-1228},
            new float[]{3118.1f,-1185,3102.1f,-1185},
            new float[]{3096.3f,-915,3080.3f,-915},
            new float[]{3092.6f,-869,3076.6f,-869},
            new float[]{3089.2f,-827,3073.2f,-827},
            new float[]{3085.7f,-783,3069.7f,-783},
            new float[]{3083.2f,-752,3067.2f,-752},
            new float[]{3121.2f,-801,3156.2f,-801},
            new float[]{3126.7f,-870,3161.7f,-870},
            new float[]{3132.3f,-940,3167.3f,-940},
            new float[]{3137.3f,-1002,3172.3f,-1002},
            new float[]{3155,-1222,3190,-1222},
            new float[]{3162.2f,-1311,3197.2f,-1311},
            new float[]{3169.5f,-1402,3204.5f,-1402},
            new float[]{3175.6f,-1478,3210.6f,-1478},
            new float[]{3531.7f,-721,3488,-714},
            new float[]{3536.9f,-786,3491,-786},
            new float[]{3542.7f,-858,3496,-858},
            new float[]{3548.4f,-928,3500,-928},
            new float[]{3564.4f,-1127,3517,-1127},
            new float[]{3570.4f,-1201,3524,-1201},
            new float[]{3576.2f,-1274,3530,-1274},
            new float[]{3581.9f,-1345,3535,-1345},
            new float[]{3587.7f,-1417,3542,-1417},
            new float[]{3558.2f,-777,3603,-777},
            new float[]{3565.3f,-865,3611,-865},
            new float[]{3572.4f,-953,3618,-953},
            new float[]{3592.9f,-1208,3638,-1208},
            new float[]{3600,-1296,3645,-1296},
            new float[]{3607.1f,-1384,3653,-1384},
            new float[]{3613.3f,-1461,3653,-1465}
        };
        static readonly float[][] Arms={
            new float[]{-200.6f,157.6f,-205,148.9f,-220.8f,153.9f},
            new float[]{-162.9f,215.7f,-160.8f,229.1f,-156.6f,230.7f,-161.3f,249.2f},
            new float[]{-168.1f,212.1f,-175.6f,219.8f,-172,237.5f},
            new float[]{-184.9f,195.6f,-192.1f,203.4f,-197.9f,219.9f},
            new float[]{-209.7f,171.4f,-216.1f,178.5f,-226.4f,170.7f,-232.9f,165.7f},
            new float[]{-176.9f,146.5f,-181.2f,137.4f,-161.7f,124.9f},
            new float[]{-156.6f,202.1f,-145.7f,207.1f,-134.2f,188.1f},
            new float[]{-50.7f,265.5f,-51.5f,275.7f,-72.7f,274.9f},
            new float[]{7.1f,270.1f,6.4f,279.9f,-1.2f,299.3f},
            new float[]{14.3f,269.5f,23.8f,277.3f,27.9f,276.3f,33.6f,290.5f},
            new float[]{10.0f,254.3f,21.1f,251.2f,17.9f,229.4f},
            new float[]{-41.2f,224.8f,-50.6f,220.6f,-44.1f,199.2f},
            new float[]{-52.2f,248.6f,-61.5f,244.3f,-72.8f,262.6f},
            new float[]{-248.7f,53.5f,-243.6f,64.2f,-222.6f,57.4f},
            new float[]{-264.7f,60.8f,-269.6f,69.6f,-267.4f,74.4f,-244.3f,73.5f},
            new float[]{-265.4f,53.5f,-275.3f,54,-286.1f,68.8f},
            new float[]{-267.6f,30.1f,-277.4f,31,-292.1f,41.1f},
            new float[]{-270.1f,3.9f,-289.1f,2.1f,-290.3f,-14.6f},
            new float[]{-270.9f,-4.6f,-280.5f,-3.5f,-285.6f,-25.4f},
            new float[]{-253.9f,-8,-251.4f,-17,-277.2f,-26.7f},
            new float[]{-228.2f,-1.2f,-225.9f,-10.6f,-205.1f,-8.1f},
            new float[]{-225.1f,-118.8f,-228.3f,-107.5f,-208.4f,-99.2f},
            new float[]{-241.8f,-123.2f,-251.8f,-118.6f,-253.4f,-114.2f,-273.3f,-114.9f},
            new float[]{-238.8f,-129.1f,-246.1f,-134.7f,-265.4f,-126.7f},
            new float[]{-225.4f,-148.4f,-232.7f,-153.9f,-254.8f,-148.7f},
            new float[]{-204.9f,-178.0f,-213.1f,-182.6f,-202.8f,-201.6f},
            new float[]{-196.8f,-179.4f,-189.7f,-183.7f,-181.4f,-171.2f,-178.6f,-173,-157.5f,-179.9f},
            new float[]{-178.1f,-153.3f,-171.8f,-158.2f,-166.4f,-150.2f,-163.4f,-145.8f,-161.4f,-147,-143.8f,-138.7f},
            new float[]{-166.4f,-150.2f,-164.6f,-151.4f,-156.8f,-168.8f},
            new float[]{120,215,115.8f,219.9f,108.3f,226.3f},
            new float[]{128,237,127,243.4f,127.5f,253.5f},
            new float[]{148,222,148,228.4f,146.6f,238.2f},
            new float[]{168,207,172.9f,211.2f,181.8f,216},
            new float[]{177,198,182.4f,201.5f,189.8f,208},
            new float[]{195,-119,190.6f,-123.7f,185.1f,-131.9f},
            new float[]{211,-130,209.5f,-136.3f,205.3f,-145.5f},
            new float[]{224,-145,226,-151.1f,230.5f,-159.9f},
            new float[]{238,-122,242.4f,-126.7f,247.7f,-135.3f},
            new float[]{251,-96,257.2f,-94.4f,266.3f,-90.5f},
            new float[]{260,-34,267.6f,-33.1f,279.2f,-28.8f},
            new float[]{265,15,272.5f,16.8f,283.5f,22.5f},
            new float[]{262,44,269.3f,46.5f,279.7f,53.1f},
            new float[]{252,83,258.7f,86.8f,267.7f,95.2f},
            new float[]{230,127,235.9f,131.9f,243.3f,141.8f},
            new float[]{2336,-1444,2335.4f,-1452.3f,2328.7f,-1466.1f},
            new float[]{2336,-1444,2339.7f,-1451.4f,2350.1f,-1461.3f},
            new float[]{2409,-1432,2409.1f,-1440.1f,2405.7f,-1452.9f},
            new float[]{2479,-1423,2477.7f,-1431.3f,2469.9f,-1444.5f},
            new float[]{2479,-1423,2482.1f,-1430.6f,2491.7f,-1441.4f},
            new float[]{2549,-1411,2547.4f,-1419.2f,2539.1f,-1432.1f},
            new float[]{2549,-1411,2551.8f,-1418.8f,2561,-1429.9f},
            new float[]{2620,-1405,2619.1f,-1413.1f,2614.2f,-1425.4f},
            new float[]{2692,-1407,2689.8f,-1415.0f,2680.4f,-1427.2f},
            new float[]{2692,-1407,2694.2f,-1415,2702.4f,-1426.8f},
            new float[]{2763,-1402,2760.4f,-1409.9f,2750.6f,-1421.7f},
            new float[]{2763,-1402,2764.8f,-1410,2772.6f,-1422.2f},
            new float[]{2834,-1405,2832.1f,-1412.9f,2825.8f,-1424.5f},
            new float[]{2908,-1410,2904.8f,-1417.7f,2894,-1428.7f},
            new float[]{2908,-1410,2909.2f,-1418.2f,2915.9f,-1430.9f},
            new float[]{2329,-1382,2329.6f,-1373.7f,2336.3f,-1359.8f},
            new float[]{2329,-1382,2325.3f,-1374.6f,2314.8f,-1364.7f},
            new float[]{2397,-1361,2396.9f,-1352.9f,2400.2f,-1340.0f},
            new float[]{2763,-1334,2765.6f,-1326.1f,2775.4f,-1314.3f},
            new float[]{2763,-1334,2761.2f,-1326,2753.4f,-1313.8f},
            new float[]{2838,-1337,2840.9f,-1329.2f,2851.3f,-1317.8f},
            new float[]{2838,-1337,2836.5f,-1328.9f,2829.3f,-1316.4f},
            new float[]{2911,-1340,2913.2f,-1332.2f,2920.1f,-1320.8f},
            new float[]{3126.1f,-1484,3119.4f,-1485.5f,3109.6f,-1490.3f},
            new float[]{3123.1f,-1446,3116.4f,-1447.5f,3106.5f,-1452.3f},
            new float[]{3119.5f,-1401,3112.8f,-1402.5f,3102.9f,-1407.3f},
            new float[]{3116,-1358,3109.3f,-1359.5f,3099.4f,-1364.3f},
            new float[]{3112.5f,-1315,3105.8f,-1316.5f,3096,-1321.3f},
            new float[]{3109.1f,-1273,3102.4f,-1274.5f,3092.6f,-1279.3f},
            new float[]{3105.5f,-1228,3098.8f,-1229.5f,3089,-1234.3f},
            new float[]{3102.1f,-1185,3095.4f,-1186.5f,3085.5f,-1191.3f},
            new float[]{3080.3f,-915,3073.6f,-916.5f,3063.8f,-921.3f},
            new float[]{3076.6f,-869,3069.9f,-870.5f,3060.1f,-875.3f},
            new float[]{3073.2f,-827,3066.5f,-828.5f,3056.7f,-833.3f},
            new float[]{3069.7f,-783,3063,-784.5f,3053.2f,-789.3f},
            new float[]{3067.2f,-752,3060.5f,-753.5f,3050.7f,-758.3f},
            new float[]{3156.2f,-801,3163.1f,-802.3f,3173.8f,-808.6f},
            new float[]{3156.2f,-801,3162.8f,-798.3f,3172.2f,-788.7f},
            new float[]{3161.7f,-870,3168.6f,-871.3f,3179.4f,-877.6f},
            new float[]{3161.7f,-870,3168.3f,-867.3f,3177.8f,-857.7f},
            new float[]{3167.3f,-940,3174.3f,-941.3f,3185,-947.6f},
            new float[]{3167.3f,-940,3173.9f,-937.3f,3183.4f,-927.7f},
            new float[]{3172.3f,-1002,3179.3f,-1003.3f,3190,-1009.6f},
            new float[]{3172.3f,-1002,3178.9f,-999.3f,3188.4f,-989.7f},
            new float[]{3190,-1222,3197,-1223.3f,3207.7f,-1229.6f},
            new float[]{3190,-1222,3196.6f,-1219.3f,3206.1f,-1209.7f},
            new float[]{3197.2f,-1311,3204.1f,-1312.3f,3214.9f,-1318.6f},
            new float[]{3197.2f,-1311,3203.8f,-1308.3f,3213.3f,-1298.7f},
            new float[]{3204.5f,-1402,3211.5f,-1403.3f,3222.2f,-1409.6f},
            new float[]{3204.5f,-1402,3211.1f,-1399.3f,3220.6f,-1389.7f},
            new float[]{3210.6f,-1478,3217.6f,-1479.3f,3228.3f,-1485.6f},
            new float[]{3210.6f,-1478,3217.3f,-1475.3f,3226.7f,-1465.7f},
            new float[]{3488,-714,3479.7f,-715.9f,3467.5f,-721.7f},
            new float[]{3491,-786,3482.4f,-784.1f,3469,-774.7f},
            new float[]{3491,-786,3482.8f,-788.7f,3470.9f,-797.6f},
            new float[]{3496,-858,3487.4f,-856.1f,3474,-846.7f},
            new float[]{3496,-858,3487.8f,-860.7f,3475.9f,-869.6f},
            new float[]{3500,-928,3491.4f,-926.1f,3478,-916.7f},
            new float[]{3500,-928,3491.8f,-930.7f,3479.9f,-939.6f},
            new float[]{3517,-1127,3508.4f,-1125.1f,3495,-1115.7f},
            new float[]{3517,-1127,3508.8f,-1129.7f,3496.9f,-1138.6f},
            new float[]{3524,-1201,3515.4f,-1199.1f,3502,-1189.7f},
            new float[]{3524,-1201,3515.8f,-1203.7f,3503.9f,-1212.6f},
            new float[]{3530,-1274,3521.4f,-1272.1f,3508,-1262.7f},
            new float[]{3530,-1274,3521.8f,-1276.7f,3509.9f,-1285.6f},
            new float[]{3535,-1345,3526.4f,-1343.1f,3513,-1333.7f},
            new float[]{3535,-1345,3526.8f,-1347.7f,3514.9f,-1356.6f},
            new float[]{3542,-1417,3533.4f,-1415.1f,3520,-1405.7f},
            new float[]{3542,-1417,3533.8f,-1419.7f,3521.9f,-1428.6f},
            new float[]{3603,-777,3611.3f,-775.1f,3623.5f,-769.3f},
            new float[]{3611,-865,3619.6f,-866.9f,3633,-876.3f},
            new float[]{3611,-865,3619.2f,-862.3f,3631.1f,-853.4f},
            new float[]{3618,-953,3626.6f,-954.9f,3640,-964.3f},
            new float[]{3618,-953,3626.2f,-950.3f,3638.1f,-941.4f},
            new float[]{3638,-1208,3646.6f,-1209.9f,3660,-1219.3f},
            new float[]{3638,-1208,3646.2f,-1205.3f,3658.1f,-1196.4f},
            new float[]{3645,-1296,3653.6f,-1297.9f,3667,-1307.3f},
            new float[]{3645,-1296,3653.2f,-1293.3f,3665.1f,-1284.4f},
            new float[]{3653,-1384,3661.6f,-1385.9f,3675,-1395.3f},
            new float[]{3653,-1384,3661.2f,-1381.3f,3673.1f,-1372.4f},
            new float[]{3653,-1465,3661.6f,-1466.9f,3675,-1476.3f},
            new float[]{3653,-1465,3661.2f,-1462.3f,3673.1f,-1453.4f}
        };
    }
}
