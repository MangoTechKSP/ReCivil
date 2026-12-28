using UnityEngine;

namespace ReCivil
{
    // Dubai International, Terminal 3. The working X axis follows the parallel
    // concourses. Application-facing coordinates are east and north of B.
    // Plan data © OpenStreetMap contributors, ODbL. See docs/dubai.md.
    public sealed class TerminalOMDB : Form
    {
        public const double Lat=25.2483782,Lon=55.3617340;
        const float Axis=-.5504768461f;
        const int Skin=0xd1d5d4,Pearl=0xecece6,Seam=0x74818a,Metal=0xb2bcc2;
        const int Aqua=0x286578,Teal=0x318394,Shade=0x263f49,Charcoal=0x344654;
        const int Concrete=0xb1afa6,Buff=0xc6bfb2,Traffic=0x666b70,Paint=0xb43c3c;
        readonly bool high;
        TerminalOMDB(Batch target,Vector3 origin,float angle,bool detail):base(target,origin,angle+Axis){high=detail;}

        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var site=new TerminalOMDB(target,origin,radians,detail);
            site.Concourse(0);
            site.Concourse(1);
            site.Concourse(2);
            site.Annex();
            site.Tower();
            site.Forecourt();
            site.Boarding();
        }
        public static bool Covers(float east,float north)
        {
            float x=east*.85227518f-north*.52309369f,z=east*.52309369f+north*.85227518f;
            if(x< -1363||x>1615||z< -468||z>173)return false;
            if(z< -309){
                for(int i=3;i<Curb.Length;i+=3){
                    float a=Curb[i-3],b=Curb[i-2],u=Curb[i]-a,v=Curb[i+1]-b;
                    float t=Mathf.Clamp01(((x-a)*u+(z-b)*v)/(u*u+v*v));
                    float r=x-a-u*t,d=z-b-v*t;
                    float w=Mathf.Lerp(Curb[i-1],Curb[i+2],t)+.51f;
                    if(r*r+d*d<w*w)return true;
                }
                if(x< -350||x>354)return false;
                if(NearPath(Rail,x,z,7.45f))return true;
                if(x> -42&&x<54&&z> -446&&z< -414)return true;
                if(x> -158&&x<166&&z> -376&&z< -334)return true;
                if(z> -419&&z< -370&&(Mathf.Abs(x+15)<6.4f||Mathf.Abs(x-25)<5.6f))return true;
                if(z> -466&&z< -402)
                    for(int i=0;i<4;i++)if(Mathf.Abs(x-(-144+100*i))<5.3f)return true;
                return false;
            }
            if(z< -151)return false;
            if(x> -515&&x< -457&&z> -31&&z<27)return true;
            if(Inside(NorthAnnex,x,z)||Inside(SouthAnnex,x,z))return true;
            for(int i=0;i<3;i++){
                if(x<Lo[i]-1.2f||x>Hi[i]+1.2f)continue;
                if(Mathf.Abs(z-Offset(i,x))<Radius(i,x)+.8f)return true;
            }
            foreach(var p in Fixed)if(NearPath(p,x,z,4.2f))return true;
            foreach(var p in Links)if(NearPath(p,x,z,3.7f))return true;
            foreach(var p in Arms)if(NearPath(p,x,z,2.23f))return true;
            foreach(var p in Upper)if(NearPath(p,x,z,2.23f))return true;
            return false;
        }
        static Vector3 Pt(float x,float z)=>V(x,0,z);
        void Triangle(Vector3 a,Vector3 b,Vector3 c,int tone,int kind)
        {
            m.Tri(World(a),World(b),World(c),tone,kind);
        }
        // The station and terminal use continuous sections. There are no
        // shared normals across a glazed joint or a machined edge.
        void Smooth(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 p,Vector3 q,Vector3 r,Vector3 s,int tone,int kind)
        {
            int idx=m.V.Count;
            Quad(a,b,c,d,tone,kind);
            m.Normals[idx]=Rotate(p,yaw);m.Normals[idx+1]=Rotate(q,yaw);
            m.Normals[idx+2]=Rotate(r,yaw);m.Normals[idx+3]=Rotate(s,yaw);
        }
        // A and B are deep, returning elliptical sections. C retains the much
        // shallower original roof and the transverse blue hotel glazing.
        static readonly float[] Lo={888,-459,-1306},Hi={1542,461,-513.35f};
        static float Taper(int n,float x)=>Mathf.Abs(2*(x-Lo[n])/(Hi[n]-Lo[n])-1);
        static float Offset(int n,float x)
        {
            if(n==0)return 63.08f-.0033f*Mathf.Max(0,x-1392);
            if(n==1)return -.4f-.0011f*x;
            return -2.35f+.0021f*(-x-930);
        }
        static float Radius(int n,float x)
        {
            float t=Taper(n,x);
            if(n==0)return 50.08f-.35f*t*t;
            if(n==1)return 50.8f-14.9f*t;
            return 36.2f-6.91f*t*t;
        }
        static float Peak(int n,float x)
        {
            float f=Taper(n,x);
            return n==0?37.6f-2.9f*f*f:n==1?35.4f-8.1f*f*f:23.8f-3.2f*f*f;
        }
        static float Spring(int n)=>n==2?11.74f:16.7f;
        static float Toe(int n)=>n==2?-.218f:-.388f;
        static Vector3 Arc(int n,float x,int side,float a,float lift=0)
        {
            float h=Spring(n);
            return V(x,h+(Peak(n,x)-h+lift)*Mathf.Sin(a),Offset(n,x)+side*(Radius(n,x)+lift)*Mathf.Cos(a));
        }
        static Vector3 SurfaceNormal(int n,float x,int side,float a)
        {
            float h=Peak(n,x)-Spring(n);
            Vector3 v=V(0,Radius(n,x)*Mathf.Sin(a),side*h*Mathf.Cos(a));
            v.x=-Vector3.Dot(v,Arc(n,x+.5f,side,a)-Arc(n,x-.5f,side,a));
            return v.normalized;
        }
        void Panel(int n,int side,float a,float b,float c,float d,float u,float v,float lift,int colour,int style)
        {
            Vector3 p=Arc(n,a,side,u,lift),q=Arc(n,b,side,u,lift),r=Arc(n,c,side,v,lift),s=Arc(n,d,side,v,lift);
            Vector3 j=SurfaceNormal(n,a,side,u),k=SurfaceNormal(n,b,side,u),l=SurfaceNormal(n,c,side,v),o=SurfaceNormal(n,d,side,v);
            if(side>0)Smooth(p,q,r,s,j,k,l,o,colour,style);
            else Smooth(q,p,s,r,k,j,o,l,colour,style);
        }
        static float DropWidth(float a)
        {
            float f=Mathf.Clamp01((a+.388f)/1.448f);
            return .0034f+(.242f+.162f*f)*Mathf.Pow(1-f,.79f);
        }
        void Tear(int n,int side,float x,float q,float u,float v)
        {
            float w=q-x,c=(x+q)*.5f;
            float p=DropWidth(u)*w,r=DropWidth(v)*w;
            float a=c-p,b=c+p,d=c-r,e=c+r;
            Panel(n,side,x,a,d,x,u,v,0,Skin,40);
            Panel(n,side,b,q,q,e,u,v,0,Skin,40);
            Panel(n,side,a,b,e,d,u,v,high?-.19f:0,n==0?0x327687:0x357182,18);
            if(!high)return;
            if(u<-.387f)
                Facet(Arc(n,a,side,u),Arc(n,b,side,u),Arc(n,b,side,u,-.19f),Arc(n,a,side,u,-.19f),side,Seam,41);
            if(v>1.059f)
                Facet(Arc(n,d,side,v),Arc(n,e,side,v),Arc(n,e,side,v,-.19f),Arc(n,d,side,v,-.19f),-side,Seam,41);
            // Deep side returns surround the inset. The panel edges are also
            // visible in a grazing view down the length of the hotel.
            foreach(int k in Both){
                float l=k<0?a:b,h=k<0?d:e;
                Vector3 left=Arc(n,l,side,u),right=Arc(n,h,side,v);
                Vector3 l1=Arc(n,l,side,u,-.19f),r1=Arc(n,h,side,v,-.19f);
                if(side*k>0)Quad(left,right,r1,l1,Seam,41);
                else Quad(right,left,l1,r1,Seam,41);
                Panel(n,side,l-.105f,l+.105f,h+.105f,h-.105f,u,v,.094f,Metal,41);
            }
        }
        void Concourse(int n)
        {
            int count=n==0?16:n==1?23:20;
            int bays=count;
            for(int i=0;i<bays;i++){
                float x=Mathf.Lerp(Lo[n],Hi[n],(float)i/bays),q=Mathf.Lerp(Lo[n],Hi[n],(i+1f)/bays);
                foreach(int side in Both){
                    float u0=Toe(n),u1=1.06f,u2=n==2?Mathf.PI*.5f:1.512f;
                    int steps=high?(n==2?13:12):(n==2?6:4);
                    for(int j=0;j<steps;j++){
                        float u=Mathf.Lerp(u0,n==2?u2:u1,(float)j/steps),v=Mathf.Lerp(u0,n==2?u2:u1,(j+1f)/steps);
                        if(n!=2){
                            Tear(n,side,x,q,u,v);
                            if(high&&j%3==1&&j<steps-2){
                                float radius=DropWidth(v)*(q-x);
                                Vector3 a=Arc(n,(x+q)*.5f-radius,side,v,-.1f);
                                Beam(a,a+V(radius*2,0,0),.123f,Metal,41,4);
                            }
                        }
                        else{
                            bool glass=i==bays/2&&j<steps*.88f||j==0;
                            Panel(n,side,x,q,q,x,u,v,0,glass?Teal:Skin,glass?18:40);
                        }
                        if(high&&i>0)Panel(n,side,x-.093f,x+.093f,x+.093f,x-.093f,u,v,.08f,0xa0a9aa,41);
                    }
                    if(n!=2){
                        int top=high?5:3;
                        for(int j=0;j<top;j++){
                            float u=Mathf.Lerp(u1,u2,(float)j/top),v=Mathf.Lerp(u1,u2,(j+1f)/top);
                            Panel(n,side,x,q,q,x,u,v,0,Skin,40);
                            if(high&&i>0)Panel(n,side,x-.093f,x+.093f,x+.093f,x-.093f,u,v,.08f,0xa0a9aa,41);
                        }
                        // Continuous ridge light, flanked by two charcoal gutters.
                        Panel(n,side,x,q,q,x,u2,1.532f,0,Charcoal,41);
                        Panel(n,side,x,q,q,x,1.532f,Mathf.PI*.5f,0,0x518e9c,18);
                        if(high){
                            Beam(Arc(n,x,side,1.532f,.13f),Arc(n,q,side,1.532f,.13f),.136f,Metal,41,4);
                            if(side>0)for(int k=0;k<6;k++){
                                float a=Mathf.Lerp(x,q,k/6f);
                                Girder(Arc(n,a,-1,1.517f,.28f),Arc(n,a,1,1.517f,.28f),k==0?.42f:.22f,.29f,k==0?Charcoal:Pearl,41);
                            }
                        }
                    }
                    BaseBay(n,x,q,side);
                }
            }
            Gable(n,Lo[n],-1);
            Gable(n,Hi[n],1);
        }
        void Facet(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int side,int colour,int style)
        {
            if(side>0)Quad(a,b,c,d,colour,style);else Quad(b,a,d,c,colour,style);
        }
        void BaseBay(int n,float x,float q,int side)
        {
            Vector3 a=Arc(n,x,side,Toe(n)),b=Arc(n,q,side,Toe(n));
            Vector3 p=Pt(x,a.z-side*1.23f),r=Pt(q,b.z-side*1.23f);
            Vector3 u=p+Y(a.y),v=r+Y(b.y);
            Facet(p-Y(4),r-Y(4),r+Y(5.22f),p+Y(5.22f),side,Concrete,43);
            Facet(p+Y(5.22f),r+Y(5.22f),v,u,side,Shade,16);
            Facet(u,v,b,a,side,Seam,41);
            if(!high)return;
            Girder(p+Y(6.12f),r+Y(6.12f),1.86f,.91f,Metal,41);
            int spans=Mathf.Max(3,Mathf.RoundToInt((r-p).magnitude/8.2f));
            for(int i=0;i<spans;i++){
                float f=(i+.5f)/spans;
                Vector3 foot=Vector3.Lerp(p,r,f)+V(0,0,.16f*side);
                float h=Mathf.Lerp(a.y,b.y,f);
                Box(1.07f,1.22f,-3,h,Concrete,43,foot.x,foot.z);
                if(i%2==0){
                    Vector3 g=foot+V(3.21f,0,.05f*side);
                    Box(3.76f,.23f,-.1f,4.3f,0x6c7a7a,40,g.x,g.z);
                    Box(4.27f,1.03f,4.31f,4.64f,Buff,43,g.x,g.z);
                }
            }
        }
        void Gable(int n,float x,int end)
        {
            int steps=high?25:10;
            float centre=Offset(n,x),low=Spring(n),w=Radius(n,x),h=Peak(n,x)-low;
            Vector3 mid=V(x,low,centre),lip=V(end*.58f,0,0);
            foreach(int side in Both){
                for(int j=0;j<steps;j++){
                    float a=Mathf.Lerp(Toe(n),Mathf.PI*.5f,(float)j/steps),b=Mathf.Lerp(Toe(n),Mathf.PI*.5f,(j+1f)/steps);
                    Vector3 p=Arc(n,x,side,a),q=Arc(n,x,side,b);
                    int col=j<steps*.28f?Shade:Aqua;
                    if(side*end<0)Triangle(mid,p,q,col,18);else Triangle(mid,q,p,col,18);
                    Vector3 u=Arc(n,x,side,a,-.66f),v=Arc(n,x,side,b,-.66f);
                    Facet(p,q,q+lip,p+lip,-side*end,Skin,41);
                    Facet(p+lip,q+lip,v+lip,u+lip,-side*end,Metal,41);
                }
                Vector3 t=Arc(n,x,side,Toe(n)),b0=V(x,t.y,centre),a0=V(x,-4,centre),b1=V(x,-4,t.z);
                Facet(a0,b0,t,b1,end*side,Concrete,43);
                if(end*side>0)Triangle(b0,mid,t,Shade,18);else Triangle(b0,t,mid,Shade,18);
            }
            if(!high)return;
            Vector3 face=V(x+.24f*end,0,centre);
            float y=Arc(n,x,1,Toe(n)).y;
            for(int j=0;j<8;j++){
                float a=Mathf.Lerp(y+.22f,Peak(n,x)-1.06f,j/7f);
                float t=(a-low)/h,r=.977f*w*Mathf.Sqrt(1-t*t);
                Girder(face+V(0,a,-r),face+V(0,a,r),.21f,.21f,Seam,41);
            }
            int k=Mathf.RoundToInt(w/4.36f);
            for(int i=-k;i<=k;i++){
                float a=i*.89f/k,r=w*a;
                Vector3 p=face+V(.05f*end,0,r);
                Beam(p+Y(y-.08f),p+Y(low+h*Mathf.Sqrt(1-a*a)-.32f),.149f,Metal,41,5);
            }
        }
        static readonly float[] NorthAnnex={-493.2f,24.4f,-492.6f,33.9f,-480.4f,42.5f,-481.9f,143.9f,-400.2f,145.1f,-398.9f,53.1f,-429.1f,52.6f,-428.9f,41.8f,-470.2f,41.2f,-481.4f,32,-481.6f,24.4f};
        static readonly float[] SouthAnnex={-49.3f,-145.3f,-49.5f,-81,-60,-81,-60,-69.2f,-46.6f,-69.2f,-46.6f,-53.2f,-39,-53.1f,-39,-68.3f,-1.9f,-68.2f,-1.9f,-54,10.5f,-54,10.8f,-145.3f};
        // Two additional rooms project towards the bus aprons. The necks stand
        // clear of the ground service lanes between each room and the concourse.
        void Annex()
        {
            Room(-440.7f,98.8f,81.4f,91.9f,15.3f);
            Room(-19.4f,-106.6f,60.2f,77.4f,12.72f);
            Room(-486,-2.72f,57.8f,55.84f,19.2f);
            Link(new[]{-487f,21,-487,31,-473,41,-453,47,-453,58},11.2f);
            Link(new[]{-42.8f,-42,-42.8f,-76},7.76f);
            Link(new[]{4.3f,-42,4.3f,-76},12.5f);
            Link(new[]{-54.3f,-70,-54.3f,-80.5f},12.1f);
            Link(new[]{-465f,46,-432,46,-432,56},10.2f);
        }
        void Link(float[] path,float w)
        {
            Course(path,w,5.49f,6.71f,Concrete,43,true,true);
            Course(path,w-.42f,6.71f,11.23f,Aqua,18,false);
            Course(path,w+.45f,11.23f,12.08f,Skin,41);
        }
        void Room(float x,float z,float w,float d,float top)
        {
            Box(w-3,d-3,-4,5.93f,Concrete,43,x,z);
            Box(w,d,5.68f,6.66f,Metal,41,x,z);
            Box(w-.86f,d-.86f,6.64f,top-.54f,Teal,18,x,z);
            Box(w+.74f,d+.74f,top-.54f,top+.6f,Skin,41,x,z);
            Box(w*.75f,d*.73f,top+.6f,top+1.37f,0xadb2b1,40,x,z);
            if(!high)return;
            Box(w+.01f,d+.01f,top-2.07f,top-1.61f,Seam,41,x,z);
            for(int k=0;k<4;k++){
                Vector3 normal=V(Mathf.Cos(k*Mathf.PI/2),0,Mathf.Sin(k*Mathf.PI/2));
                Vector3 v=Right(normal);
                float width=k%2==0?d:w,depth=k%2==0?w:d;
                int n=Mathf.RoundToInt(width/6.8f);
                for(int i=0;i<n;i++){
                    Vector3 q=Pt(x,z)+normal*(depth*.5f-.32f)+v*(width*((i+.5f)/n-.5f));
                    Beam(q+Y(6),q+Y(top),.21f,Metal,41,5);
                    if((i%3)==0)Beam(q-normal*1.36f-Y(3),q-normal*1.36f+Y(6),.51f,Concrete,43,6);
                }
            }
            foreach(int k in Both)
                for(int j=0;j<4;j++){
                    float u=x+w*k*.26f,f=z+(.16f*j-.24f)*d;
                    Box(6.83f,4.42f,top+1.37f,top+2.51f,Buff,40,u,f);
                    Box(6.34f,3.82f,top+2.51f,top+2.83f,Seam,41,u,f);
                }
        }
        static Vector3 Mark(float angle,float x,float height)=>Spoke(angle+x/7.5f,7.57f,68.07f+height);
        void Stroke(float a,float x,float y,float u,float v)
        {
            // Trace each stroke on the curved blue fascia, fractionally clear
            // of the cladding. The corners follow the local tangent plane.
            Vector3 p=Mark(a,x,y),q=Mark(a,u,v);
            Vector3 n=Spoke(a+(x+u)/15,1,0)-Spoke(0,0,0);
            Vector3 r=Vector3.Cross(n,q-p).normalized*.168f;
            Quad(p-r,q-r,q+r,p+r,0xf8c937,42);
        }
        void Identifier(float a)
        {
            Stroke(a,-3.92f,-1.47f,-3.92f,1.47f);
            Stroke(a,-4.05f,1.45f,-2.67f,1.45f);
            Stroke(a,-2.72f,1.45f,-1.96f,.72f);
            Stroke(a,-2.02f,.82f,-2.02f,-.82f);
            Stroke(a,-1.96f,-.72f,-2.72f,-1.45f);
            Stroke(a,-2.67f,-1.45f,-4.05f,-1.45f);
            Stroke(a,-1.23f,-1.54f,1.04f,1.54f);
            Stroke(a,-1.23f,1.54f,1.04f,-1.54f);
            Stroke(a,1.8f,-1.56f,1.8f,1.56f);
            for(int i=0;i<2;i++){
                float y=i*1.51f-1.51f;
                Stroke(a,1.7f,y,3.3f,y);
                Stroke(a,3.23f,y,3.89f,y+.42f);
                Stroke(a,3.8f,y+.33f,3.8f,y+1.19f);
                Stroke(a,3.89f,y+1.09f,3.23f,y+1.53f);
            }
            Stroke(a,1.71f,1.51f,3.31f,1.51f);
        }

        static Vector3 Spoke(float a,float r,float y)=>V(-488.1f+r*Mathf.Cos(a),y,3.81f+r*Mathf.Sin(a));
        static float Spread(float y)=>11.45f+4.48f*Mathf.Sin(Mathf.PI*(y-14)/67)-.035f*(y-14);
        void Tower()
        {
            const float x=-488.1f,z=3.81f;
            int ring=high?36:16;
            // The national colours sweep around the central shaft beneath the cab.
            Drum(ring,5.27f,5.27f,19.5f,60.95f,0x226153,42,x,z);
            for(int j=0;j<ring;j++){
                float a=2*Mathf.PI*j/ring,b=2*Mathf.PI*(j+1)/ring;
                float p=38.1f+11.36f*Mathf.Cos(a-.6f),q=38.1f+11.36f*Mathf.Cos(b-.6f);
                float u=51.4f-7.51f*Mathf.Cos(a-.8f),v=51.4f-7.51f*Mathf.Cos(b-.8f);
                Quad(Spoke(b,5.34f,19.34f),Spoke(a,5.34f,19.34f),Spoke(a,5.34f,p),Spoke(b,5.34f,q),0x1c282e,42);
                Quad(Spoke(b,5.34f,q),Spoke(a,5.34f,p),Spoke(a,5.34f,p+6.04f),Spoke(b,5.34f,q+6.04f),Pearl,42);
                Quad(Spoke(b,5.43f,v),Spoke(a,5.43f,u),Spoke(a,5.43f,60.83f),Spoke(b,5.43f,60.83f),0xbd2433,42);
            }
            Drum(ring,5.32f,7.46f,60.71f,64.65f,0x132744,42,x,z);
            Drum(ring,7.46f,7.46f,64.65f,72,0x102a4d,42,x,z);
            Drum(ring,8.86f,8.86f,71.81f,73,Metal,41,x,z);
            Drum(ring,7.63f,7.86f,73,76.15f,0x203e49,18,x,z);
            Drum(ring,8.77f,9.31f,76.15f,78.3f,Pearl,41,x,z);
            Drum(ring,7.71f,9.31f,78.3f,82.02f,0x183541,18,x,z);
            Drum(ring,9.31f,10.33f,82,85.98f,Metal,41,x,z);
            Drum(ring,10.34f,9.55f,85.98f,86.72f,Skin,41,x,z);
            Drum(ring,6.27f,4.91f,86.72f,88.99f,Seam,41,x,z);
            Beam(V(x,87,z),V(x,96.56f,z),.32f,Seam,41,8);
            // Four swept spines and an open diamond lattice, with room for the
            // taper of the upper gallery. Small aerials are above the nominal roof.
            for(int k=0;k<4;k++){
                float angle=k*Mathf.PI/2+.071f;
                int steps=high?16:7;
                for(int i=0;i<steps;i++){
                    float y=19.66f+53.11f*i/steps,t=19.66f+53.11f*(i+1)/steps;
                    float r=Spread(y),s=Spread(t);
                    if(i>=steps-2){r-=1.35f*(i-steps+2);s-=1.35f*(i-steps+3);}
                    float w=.86f+.023f*Mathf.Max(0,y-52),d=.86f+.023f*Mathf.Max(0,t-52);
                    Vector3 v=V(Mathf.Cos(angle),0,Mathf.Sin(angle)),u=Right(v);
                    Vector3 a=Spoke(angle,r,y),b=Spoke(angle,s,t);
                    foreach(int j in Both){
                        Vector3 e=a+v*(w*j),f=b+v*(d*j);
                        Facet(e-u*w,f-u*d,f+u*d,e+u*w,-j,Metal,41);
                        e=a+u*(w*j);f=b+u*(d*j);
                        Facet(e-v*w,f-v*d,f+v*d,e+v*w,j,Pearl,41);
                    }
                }
                for(int i=0;i<3;i++){
                    float y=24.9f+i*14,t=y+13.8f;
                    Vector3 b=Spoke(angle,Spread(t),t);
                    Beam(Spoke(angle,5.18f,y),b,.5f,Skin,41,high?7:4);
                    Beam(Spoke(angle,5.1f,t),b,.29f,Metal,41,high?6:4);
                }
                if(high)Beam(Spoke(angle,4,88.6f),Spoke(angle,.1f,94.67f),.14f,Metal,41,5);
            }
            if(!high)return;
            for(int i=0;i<4;i++)Identifier(.8564f+i*Mathf.PI*.5f);
            for(int i=0;i<24;i++){
                float a=i*Mathf.PI/12;
                Beam(Spoke(a,7.76f,78.2f),Spoke(a,9.35f,82.3f),.14f,Metal,41,5);
                Beam(Spoke(a,8.69f,72.83f),Spoke(a,8.69f,74.26f),.085f,Metal,41,5);
                Beam(Spoke(a,8.69f,74.18f),Spoke(a+Mathf.PI/12,8.69f,74.18f),.08f,Metal,41,4);
            }
        }
        // Cross-sections follow the convergence of the two public vehicle loops.
        // The crossing service streets remain at apron level. Joining surfaces at
        // each section avoids overlapping paint at the two merge points.
        static readonly float[] Curb={
            -266.3f,-469.1f,5.7f,-263.5f,-436,5.8f,-258.6f,-420.4f,6.3f,
            -249.1f,-411.4f,7.35f,-234.8f,-398.2f,7.55f,-218.4f,-388.2f,8.1f,
            -202.4f,-384.1f,10.22f,-190,-384,10.88f,-169,-385.5f,13.7f,
            -143,-386,15.1f,111,-386,15.1f,125,-386,14.47f,138,-384.2f,11.57f,
            154,-380.21f,6.47f,196,-382.8f,5.97f,233,-383.4f,5.88f,245,-386.4f,5.82f,
            257,-390.9f,5.78f,267.7f,-396.4f,5.58f,288,-409.8f,5.49f,309,-426.6f,5.18f};
        static Vector3 SectionPoint(int i)=>V(Curb[i],.12f,Curb[i+1]);
        static Vector3 CurbEdge(int i)
        {
            Vector3 a=SectionPoint(i),v;
            if(i==0)v=Right(SectionPoint(3)-a);
            else if(i==Curb.Length-3)v=Right(a-SectionPoint(i-3));
            else{
                Vector3 p=Right(a-SectionPoint(i-3)),q=Right(SectionPoint(i+3)-a);
                v=(p+q)/(1+Vector3.Dot(p,q));
            }
            return v*Curb[i+2];
        }
        void Dropoff()
        {
            for(int i=3;i<Curb.Length;i+=3){
                Vector3 a=SectionPoint(i-3),b=SectionPoint(i),p=CurbEdge(i-3),q=CurbEdge(i);
                Quad(a-p,b-q,b+q,a+p,Traffic,43);
                foreach(int k in Both){
                    Vector3 s=a+p*k,t=b+q*k;
                    Facet(s-Y(.63f),t-Y(.63f),t,s,-k,Concrete,43);
                    if(!high)continue;
                    Girder(s+Y(.18f),t+Y(.18f),.49f,.31f,Buff,43);
                    if(i==30)continue;
                    int marks=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/8.33f));
                    for(int j=0;j<marks;j++){
                        Vector3 from=a+p*(.38f*k)+Y(.042f),to=b+q*(.38f*k)+Y(.042f);
                        Girder(Vector3.Lerp(from,to,(j+.17f)/marks),Vector3.Lerp(from,to,(j+.56f)/marks),.184f,.072f,Pearl,42);
                    }
                }
            }
            // The accessible passenger walk runs the full length of the barrel.
            Box(252,18.91f,-.31f,.19f,Buff,43,5,-360.91f,.0116f);
            if(!high)return;
            foreach(float x in new[]{-110f,-1,93}){
                for(int j=0;j<10;j++)Box(4.22f,.67f,.18f,.225f,Pearl,42,x,-372-j*1.19f);
                foreach(int k in Both){
                    Beam(V(x+3.61f*k,.12f,-371.03f),V(x+3.61f*k,3.92f,-371.03f),.14f,Seam,41,5);
                    Box(1.86f,.23f,3.16f,4.18f,0x427183,42,x+k*3.61f,-371);
                }
            }
            foreach(int k in Both){
                float x=201*k,lo=k<0?-408:-401.2f,hi=k<0?-375.6f:-379.1f;
                foreach(float z in new[]{lo,hi})
                    Beam(V(x,.12f,z),V(x,7.57f,z),.21f,Seam,41,6);
                Girder(V(x,7.53f,lo),V(x,7.53f,hi),.72f,.48f,Metal,41);
                Beam(V(x,7.73f,lo),V(x,8.81f,(lo+hi)/2),.135f,Metal,41,5);
                Beam(V(x,7.73f,hi),V(x,8.81f,(lo+hi)/2),.135f,Metal,41,5);
                foreach(int j in Both)Box(.46f,6.82f,5.55f,7.76f,0x226b62,42,x,-384+j*3.8f);
            }
            // Louvered portal ends return towards the elevated walkway.
            foreach(int k in Both){
                float x=k<0?-145:154,z=k<0?-361.17f:-361.54f;
                Box(20.54f,4.62f,8.88f,10.38f,Pearl,43,x,z);
                foreach(int j in Both) Box(1.86f,4.6f,-3,9.19f,Pearl,43,x+8.96f*j,z);
                Box(14.46f,.41f,.2f,6.96f,Aqua,18,x,z-.41f);
                for(int j=0;j<6;j++)
                    Box(.21f,.64f,.2f,6.97f,Metal,41,x-6.47f+j*2.59f,z-.68f);
                Box(17.84f,9.41f,k<0?12.62f:9.87f,k<0?13.62f:10.88f,Metal,40,x,z+12.9f);
                for(int j=0;j<4;j++){
                    Box(.26f,12.23f,1.84f+j*1.61f,2.79f+j*1.61f,Seam,40,x+k*(k<0?10.03f:11.14f),z+12.52f);
                }
            }
        }

        // The check-in hall is below grade. Only its narrow entrance, forecourt
        // vault, two skybridges and the Red Line station appear above the apron.
        static readonly float[] Rail={-349,-438.69f,-282,-437.5f,-228.6f,-435.9f,-38.9f,-435.45f,3.4f,-435.4f,296.5f,-435.3f,344,-435};
        static Vector3 Canopy(float x,float angle,float lift=0)
        {
            return V(x,3.48f+(21.58f+lift)*Mathf.Sin(angle),-361.21f+x*.0116f+(22.3f+lift)*Mathf.Cos(angle));
        }
        static Vector3 HoodNormal(float a)
        {
            float z=21.58f*Mathf.Cos(a);
            return V(-.0116f*z,22.3f*Mathf.Sin(a),z).normalized;
        }
        void Hood()
        {
            const float sweep=2.218f;
            int n=high?22:10;
            for(int i=0;i<n;i++){
                float a=i*sweep/n,b=(i+1)*sweep/n;
                Vector3 u=HoodNormal(a),v=HoodNormal(b);
                Vector3 p=Canopy(-124.6f,a),q=Canopy(134,a),r=Canopy(134,b),s=Canopy(-124.6f,b);
                Vector3 c=Canopy(-124.6f,a,-1.02f),d=Canopy(134,a,-1.02f),e=Canopy(134,b,-1.02f),f=Canopy(-124.6f,b,-1.02f);
                int colour=i>n*.77f&&i%2==0?Metal:Skin;
                Smooth(p,q,r,s,u,u,v,v,colour,40);
                Smooth(d,c,f,e,-u,-u,-v,-v,0x707b7e,41);
                Quad(p,s,f,c,Metal,41);
                Quad(r,q,d,e,Metal,41);
                if(i==n-1)Quad(s,r,e,f,Seam,41);
                if(high&&i>=n-5)Girder(p+V(0,.39f,-.42f),q+V(0,.39f,-.42f),1.04f,.67f,Pearl,41);
            }
            for(int k=0;k<=(high?18:6);k++){
                float x=Mathf.Lerp(-124,133,k/(high?18f:6f));
                for(int i=0;i<n;i++){
                    float a=i*sweep/n,b=(i+1)*sweep/n;
                    Vector3 p=Canopy(x-.77f,a,-1),q=Canopy(x+.77f,a,-1),r=Canopy(x+.77f,b,-1),s=Canopy(x-.77f,b,-1);
                    Vector3 c=Canopy(x-.77f,a,-2.14f),d=Canopy(x+.77f,a,-2.14f),e=Canopy(x+.77f,b,-2.14f),f=Canopy(x-.77f,b,-2.14f);
                    Quad(d,c,f,e,Metal,41);
                    if(high){Quad(p,s,f,c,Buff,41);Quad(q,d,e,r,Buff,41);}
                    if(i==n-1)Quad(s,r,e,f,Pearl,41);
                }
            }
            // Stacked leads to the below-grade terminal. The southern edge of
            // the silver shell is cantilevered above an open pick-up area.
            Box(300,11.5f,-4,6.34f,Concrete,43,14.5f,-343.15f,.0116f);
            Box(264,4.7f,.1f,15.42f,Shade,18,5,-348,.0116f);
            Box(263,4.8f,15.42f,18.64f,Charcoal,41,5,-347.97f,.0116f);
            Box(22.01f,25.3f,-3,9.87f,Buff,43,153.86f,-348.1f,.0116f);
            Box(19.8f,21.3f,-3,12.62f,Buff,43,-145,-349.38f,.0116f);
            if(!high)return;
            for(int j=0;j<18;j++){
                float x=-117.4f+j*14.27f,z=-350.6f+x*.0116f;
                Box(1.46f,1.59f,-3,16.91f,Metal,41,x,z);
                Box(5.75f,.81f,.04f,4.29f,Aqua,18,x+3.8f,z-.27f);
                Box(7.72f,2.07f,4.29f,4.88f,Metal,41,x+3.8f,z-.7f);
                Box(.31f,.49f,.1f,4.41f,Pearl,41,x+3.8f,z-.68f);
            }
        }
        // Streamlined Red Line station. The end glazing stops at the central
        // rail opening. The deck passes through without a transverse wall.
        static Vector3 StationPoint(float x,float a)
        {
            return V(x,15.94f+9.33f*Mathf.Sin(a),-429.69f+13.68f*Mathf.Cos(a));
        }
        static Vector3 StationN(float a)=>V(0,13.68f*Mathf.Sin(a),9.33f*Mathf.Cos(a)).normalized;
        void Station()
        {
            int n=high?32:16;
            for(int i=0;i<n;i++){
                float a=2*Mathf.PI*i/n,b=2*Mathf.PI*(i+1)/n;
                Vector3 p=StationPoint(-38.3f,a),q=StationPoint(49.35f,a),r=StationPoint(49.35f,b),s=StationPoint(-38.3f,b);
                Vector3 u=StationN(a),v=StationN(b);
                bool glass=(a<.72f||a>2.81f&&a<3.82f||a>5.57f);
                Smooth(p,q,r,s,u,u,v,v,glass?Aqua:Skin,glass?18:40);
                if(high){
                    foreach(int k in new[]{-38,-16,5,27,49})
                        Beam(StationPoint(k,a),StationPoint(k,b),.18f,Metal,41,4);
                    Beam(p,s,.53f,Pearl,41,6);
                    Beam(q,r,.53f,Pearl,41,6);
                }
            }
            foreach(int k in Both){
                float x=k<0?-38.3f:49.35f;
                // Chords on the end glass leave the twin train envelope open.
                int strips=high?24:12;
                for(int j=0;j<strips;j++){
                    float a=-Mathf.PI*.5f+.008f+(Mathf.PI-.016f)*j/strips;
                    float b=-Mathf.PI*.5f+.008f+(Mathf.PI-.016f)*(j+1)/strips;
                    Vector3 p=StationPoint(x,a),q=StationPoint(x,b);
                    Vector3 r=StationPoint(x,Mathf.PI-b),s=StationPoint(x,Mathf.PI-a);
                    if(p.y<16.2f&&q.y>10.47f){
                        r.z=-430.05f;s.z=-430.05f;
                    }
                    Facet(s,p,q,r,-k,0x2e6475,18);
                    if(high&&j%2==1)Beam(p,s,.135f,Metal,41,5);
                }
                if(high){
                    Beam(V(x,10.35f,-430.02f),V(x,17.37f,-430.02f),.23f,Skin,41,5);
                    for(int j=0;j<4;j++){
                        float z=-428+j*2.73f;
                        float h=9.33f*Mathf.Sqrt(1-Mathf.Pow((z+429.69f)/13.68f,2));
                        Beam(V(x,15.94f-h,z),V(x,15.94f+h,z),.16f,Metal,41,5);
                    }
                }
            }
            foreach(int k in Both){
                Vector3 p=k<0?V(-14.1f,14.38f,-421):V(24.9f,14.38f,-421);
                Vector3 q=k<0?V(-16.7f,14.32f,-362):V(25.7f,14.32f,-362);
                Girder(p,q,8.44f,5.39f,Metal,41);
                Girder(p-Y(.77f),q-Y(.77f),8.71f,3.41f,k<0?0x963330:0x596871,42);
                Girder(p+Y(.34f),q+Y(.34f),8.76f,.5f,Skin,40);
                if(high){
                    Vector3 t=Right(q-p);
                    foreach(int j in Both){
                        Beam(p+t*j*4.28f-Y(4.81f),q+t*j*4.28f-Y(4.81f),.19f,Pearl,41,5);
                        Beam(p+t*j*4.28f-Y(.28f),q+t*j*4.28f-Y(.28f),.19f,Pearl,41,5);
                    }
                }
            }
        }
        void Metro()
        {
            Course(Rail,10.3f,8.12f,10.47f,Concrete,43,true,true);
            foreach(int k in Both){
                Course(Rail,.49f,10.43f,11.51f,Metal,41,true,false,k*4.91f);
                Course(Rail,3.47f,10.46f,10.64f,Seam,41,true,false,k*2.18f);
                if(high)foreach(int j in Both)Course(Rail,.17f,10.64f,10.81f,Metal,41,true,false,k*2.18f+j*.76f);
            }
            // Support centres fall outside the circulating road envelopes.
            foreach(float x in new[]{-335f,-305,-275,-247,-222,-201,-170,-140,-111,-79,-51,-21,11,44,75,107,140,165,193,218,253,272,298,337}){
                float z=-435.36f-.0223f*Mathf.Max(0,-x-212);
                Box(2.68f,2.81f,-4,7.31f,Concrete,43,x,z);
                Box(3.55f,9.76f,7.09f,8.27f,Concrete,43,x,z);
                if(high)foreach(int k in Both)
                    Beam(V(x,5.12f,z),V(x,7.69f,z+k*3.8f),.64f,Buff,43,7);
            }
        }
        void Forecourt()
        {
            Hood();
            Station();
            Metro();
            // Escalator cores pass underneath the Metro viaduct. Keep the daylight
            // slots between these four structures open at curb level.
            for(int i=0;i<4;i++){
                float x=i==0?-142.9f:-144+100*i;
                Box(9.8f,62.41f,-3,4.52f,Aqua,18,x,-434.1f);
                Box(10.3f,63.2f,4.52f,5.41f,Skin,41,x,-434.12f);
                if(high)for(int j=0;j<7;j++){
                    Box(10.18f,.38f,.1f,4.6f,Pearl,41,x,-461+9*j);
                    Box(6.47f,5.16f,5.41f,5.77f,Metal,40,x,-460+8.26f*j);
                }
            }
            Dropoff();
            if(!high)return;
            foreach(float z in new[]{-400f,-390,-384,-375}){
                for(int i=0;i<33;i++)Box(3.77f,.19f,.12f,.18f,Pearl,42,-130+i*8.26f,z);
            }
            for(int i=0;i<7;i++){
                float x=-113+i*36.12f;
                Box(24.23f,2.29f,.13f,.29f,Buff,43,x,-385.52f);
                if(i==3)continue;
                Beam(V(x,.16f,-385.5f),V(x,8.33f,-385.5f),.13f,Metal,41,6);
                foreach(int k in Both)
                    Beam(V(x,7.56f,-385.5f),V(x,8.64f,-385.5f+k*2.67f),.12f,Metal,41,5);
            }
        }
        // Each surveyed contact position has a fixed gallery and a distinct
        // bearing for each aircraft door. The upper links rise to a different sill.
        void Rotunda(Vector3 p,float y)
        {
            if(!high)return;
            Drum(8,.99f,1.17f,-3,5.83f,Concrete,43,p.x,p.z);
            Drum(12,2.91f,3.17f,5.5f,6.42f,Metal,41,p.x,p.z);
            Drum(12,3.12f,3.12f,6.42f,y-.61f,0x216157,18,p.x,p.z);
            Drum(12,3.24f,3.31f,y-.61f,y,Skin,41,p.x,p.z);
            Drum(12,2.6f,2.6f,y,y+.21f,Metal,40,p.x,p.z);
        }
        void Boarding()
        {
            foreach(var p in Fixed){
                if(high){
                    Course(p,5.27f,5.43f,6.33f,Concrete,43,true,true);
                    Course(p,4.98f,6.33f,10.68f,Aqua,18,false);
                    Course(p,5.53f,10.68f,11.24f,Skin,40,true,true);
                    for(int i=2;i<p.Length;i+=2){
                        Vector3 a=At(p,i-2),b=At(p,i),u=Right(b-a);
                        int n=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/9));
                        if(i<p.Length-2&&(b-a).magnitude>12)
                            Beam(b-Y(3),b+Y(5.74f),.71f,Concrete,43,6);
                        foreach(int k in Both)for(int j=0;j<n;j++){
                            Vector3 m=Vector3.Lerp(a,b,(j+.5f)/n)+u*2.53f*k;
                            Beam(m+Y(6.21f),m+Y(10.91f),.138f,Metal,41,4);
                        }
                    }
                    Rotunda(At(p,p.Length-2),11.84f);
                }
                else Course(p,5.34f,5.57f,11.22f,Skin,41,true,false);
            }
            foreach(var p in Links){
                Vector3 a=At(p,0),b=At(p,2);
                Girder(a+Y(11.37f),b+Y(11.37f),5.45f,5.62f,Skin,41);
                if(high){
                    Girder(a+Y(10.57f),b+Y(10.57f),5.56f,3.09f,Aqua,18);
                    Drum(10,2.82f,2.86f,5.81f,11.57f,Seam,41,b.x,b.z);
                }
            }
            foreach(var p in Arms)Sleeve(p,false);
            foreach(var p in Upper)Sleeve(p,true);
        }
        void Sleeve(float[] p,bool upper)
        {
            float total=0;
            for(int i=2;i<p.Length;i+=2)total+=(At(p,i)-At(p,i-2)).magnitude;
            float start=upper?11.78f:9.72f,end=upper?10.94f:7.98f,dist=0;
            for(int i=2;i<p.Length;i+=2){
                Vector3 a=At(p,i-2),b=At(p,i);
                Vector3 v=(b-a).normalized,u=Right(v);
                float l=(b-a).magnitude;
                float h=Mathf.Lerp(start,end,dist/total);dist+=l;
                float t=Mathf.Lerp(start,end,dist/total);
                a+=Y(h)-v*.42f;b+=Y(t)+v*.42f;
                if(!high){
                    Girder(a,b,3.48f,3.54f,Skin,40);
                    continue;
                }
                float w=3.5f-.36f*dist/total;
                Girder(a,b,w,3.48f,0xd9ded9,40);
                Girder(a+Y(.084f),b+Y(.084f),w+.16f,.23f,Pearl,41);
                foreach(int k in Both){
                    Vector3 s=a+u*(k*(w*.5f+.04f)),q=b+u*(k*(w*.5f+.04f));
                    Facet(s-Y(2.42f),q-Y(2.42f),q-Y(.84f),s-Y(.84f),-k,0x32615e,18);
                    if(l>13){
                        for(int j=1;j<=4;j++){
                            Vector3 r=Vector3.Lerp(s,q,j*.2f);
                            Beam(r-Y(2.51f),r-Y(.79f),.11f,Metal,41,4);
                        }
                    }
                }
                if(l>8.6f){
                    Vector3 m=Vector3.Lerp(a,b,.43f);
                    Girder(m-v*.5f+Y(.18f),m+v*.5f+Y(.18f),w+.29f,3.79f,Seam,41);
                    Girder(a-Y(3.42f),b-Y(3.42f),1.32f,.33f,Charcoal,41);
                }
                if(i!=p.Length-2)continue;
                Girder(b-v*1.81f,b+v*.16f,3.66f,3.61f,Charcoal,40);
                Girder(b-v*1.82f+Y(.23f),b-v*1.36f+Y(.23f),3.77f,3.91f,Metal,41);
                Vector3 axle=b-v*Mathf.Min(3.17f,l*.68f);
                foreach(int k in Both){
                    Vector3 p1=axle+k*u*1.18f;
                    Beam(V(p1.x,.44f,p1.z),p1-Y(3.2f),.228f,Seam,41,5);
                    Box(1.58f,.74f,-.21f,1.17f,0x343c41,42,p1.x,p1.z,Mathf.Atan2(v.z,v.x));
                }
            }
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
        static bool Inside(float[] p,float x,float z)
        {
            bool hit=false;
            for(int j=p.Length-2,i=0;i<p.Length;j=i,i+=2)
                if((p[i+1]>z)!=(p[j+1]>z) && x<(p[j]-p[i])*(z-p[i+1])/(p[j+1]-p[i+1])+p[i])hit=!hit;
            return hit;
        }
        static readonly float[][] Fixed={
            new float[]{908.08f,102.04f,908.07f,113.03f,908.10f,120.44f,896.51f,147.35f,889.88f,153.78f},
            new float[]{974.01f,102.10f,974,113.15f,973.88f,129.39f},
            new float[]{1084.52f,102.20f,1084.51f,113.20f,1084.90f,129.37f},
            new float[]{1173.09f,102.28f,1173.08f,113.22f,1173.13f,129.76f},
            new float[]{1262.52f,102.37f,1262.51f,113.33f,1262.39f,130.15f},
            new float[]{1350.64f,102.45f,1350.63f,113.37f,1350.94f,130.80f},
            new float[]{1529.46f,99.13f,1529.93f,110.09f,1530.01f,132.90f},
            new float[]{1530.93f,76.90f,1541.79f,77.20f,1566.29f,76.87f,1591.44f,98.16f},
            new float[]{1531.65f,41.41f,1542.61f,40.96f,1564.48f,40.31f,1572.94f,27.67f},
            new float[]{1529.26f,20.04f,1528.91f,8.96f,1524.04f,-32.05f,1525.98f,-35.20f},
            new float[]{1440.59f,22.84f,1440.24f,11.79f,1440.63f,-11.21f},
            new float[]{1350.69f,24.31f,1350.70f,13.27f,1351.25f,-10.57f},
            new float[]{1262.85f,24.23f,1262.86f,13.23f,1262.55f,-12.08f},
            new float[]{1173.66f,24.14f,1173.67f,13.10f,1173.92f,-12.18f},
            new float[]{973.28f,23.96f,973.29f,12.97f,972.67f,-10.87f},
            new float[]{907.42f,23.90f,907.43f,12.83f,906.94f,0.44f,886.35f,-3.87f,886.37f,-7.73f,886.11f,-12.82f},
            new float[]{898.50f,40.98f,887.44f,40.97f,870.17f,40.81f,838.17f,26.80f,832.86f,19.78f},
            new float[]{898.47f,79.27f,887.44f,79.26f,870.58f,79.58f,864.99f,94.23f,858.85f,94.68f},
            new float[]{1439.75f,101.35f,1440.02f,112.33f,1440.16f,131.42f},
            new float[]{1086.29f,24.06f,1086.30f,13.03f,1086.85f,-10.22f},
            new float[]{-169.49f,34.13f,-169.79f,44.90f,-154.73f,58.02f,-154.51f,64.31f},
            new float[]{-26.99f,38.12f,-27.30f,49.22f,-44.94f,60.57f,-44.86f,66.02f},
            new float[]{115.52f,36.45f,115.95f,47.18f,127.49f,58.59f,128.10f,64.17f},
            new float[]{218.66f,32.31f,219.10f,43.28f,217.73f,63.51f},
            new float[]{281.98f,29.77f,282.42f,40.65f,292.06f,60.30f,292.30f,70.36f},
            new float[]{346.18f,27.19f,346.62f,38.11f,363.19f,57.20f,362.81f,67.58f},
            new float[]{449.49f,8.07f,460.53f,7.94f,503.63f,12.10f,513.59f,20.11f},
            new float[]{45.27f,-39.35f,45.63f,-50.47f,16.93f,-66.21f,16.72f,-76.19f},
            new float[]{-304.66f,-31.07f,-304.99f,-42.07f,-298.19f,-67.11f,-297.32f,-77.21f},
            new float[]{-432.02f,-27.23f,-432.36f,-38.54f,-442.40f,-64.05f,-441.24f,-74.93f},
            new float[]{-369.32f,-29.12f,-369.65f,-40.23f,-369.45f,-76.68f},
            new float[]{-244.20f,-32.90f,-244.53f,-43.74f,-225.78f,-69.31f,-225.67f,-77.34f},
            new float[]{-182.96f,-34.75f,-183.28f,-45.44f,-151.18f,-70.41f},
            new float[]{112.21f,-37.15f,112.57f,-48.15f,98.06f,-65.62f,98.22f,-77.74f},
            new float[]{223.66f,-33.48f,224.02f,-44.49f,191.27f,-65.30f,189.92f,-70.94f},
            new float[]{287,-32.11f,287.10f,-43.09f,262.07f,-65.97f,261.57f,-77.66f},
            new float[]{346.29f,-30.46f,346.58f,-41.13f,334.43f,-65.49f,333.85f,-76.43f},
            new float[]{408.74f,-28.73f,409.04f,-39.67f,406.24f,-77.57f},
            new float[]{449.08f,-26.51f,450.46f,-37.43f,468.90f,-77.62f},
            new float[]{449.29f,-8.64f,460.27f,-8.78f,498.56f,-40.19f,506.02f,-40.88f},
            new float[]{449.67f,23.04f,453.17f,33.95f,481.84f,52.25f,488.35f,64},
            new float[]{409.28f,24.66f,409.72f,35.69f,433.70f,57.80f,432.94f,70.12f},
            new float[]{41.86f,39.41f,42.30f,50.36f,40.59f,58.11f,40.73f,65.35f},
            new float[]{-243.23f,32.07f,-243.54f,42.97f,-243.53f,69.61f},
            new float[]{-306.77f,30.30f,-307.08f,41.22f,-315.29f,57.65f,-315.17f,67.73f},
            new float[]{-524.54f,13.87f,-514.28f,24.20f,-513.28f,27.16f,-492.38f,47.97f},
            new float[]{-524.46f,-19.29f,-517.18f,-30.04f,-515.03f,-59.29f},
            new float[]{-635.71f,-21.81f,-635.45f,-32.87f,-634.48f,-38.84f,-609.21f,-56.31f,-609.02f,-60.83f},
            new float[]{-772.29f,-25.02f,-772.03f,-36.30f,-737.74f,-60.43f,-691.52f,-61.10f},
            new float[]{-815.08f,-26.03f,-814.82f,-37.10f,-815.75f,-62.55f,-797.65f,-61.59f},
            new float[]{-884.53f,-27.66f,-884.27f,-38.76f,-878.19f,-58.72f},
            new float[]{-982.78f,-26.87f,-982.98f,-37.59f,-967.25f,-56.33f,-967.17f,-59.52f},
            new float[]{-1075.81f,-25.16f,-1076.01f,-36.13f,-1061.70f,-58.82f},
            new float[]{-1136.71f,-24.04f,-1136.91f,-34.97f,-1124.70f,-57.75f,-1124.64f,-61.31f},
            new float[]{-1206.68f,-22.75f,-1206.88f,-33.74f,-1207.49f,-39.05f,-1196.25f,-56.79f,-1196.57f,-59.68f},
            new float[]{-1239.32f,-21.67f,-1239.70f,-32.85f,-1264.54f,-57.37f,-1264.37f,-60.39f},
            new float[]{-1294.87f,-19.78f,-1297.27f,-30.68f,-1316.11f,-40.71f,-1335.49f,-50.62f,-1335.61f,-54.42f},
            new float[]{-1295.33f,19.41f,-1300.66f,30.22f,-1310.78f,49.59f,-1323.62f,58.84f,-1323.40f,60.97f},
            new float[]{-1239.13f,19.49f,-1239.14f,30.63f,-1253.02f,47.70f,-1252.56f,61.47f},
            new float[]{-1173.90f,19.58f,-1173.92f,30.59f,-1179.78f,46.82f,-1179.60f,61.25f},
            new float[]{-1087.78f,21.22f,-1088,32.39f,-1089.85f,52.61f},
            new float[]{-1014.82f,22.38f,-1014.79f,33.31f,-1016.36f,53.47f,-1000.46f,61.79f},
            new float[]{-943.48f,22.16f,-943.44f,33.20f,-911.95f,56.64f,-911.83f,63.51f},
            new float[]{-791.05f,21.69f,-791.02f,32.72f,-797.99f,47.33f,-797.51f,52.09f,-824.86f,61.47f},
            new float[]{-728.14f,21.18f,-727.95f,32.20f,-728.20f,54.58f,-734.53f,63.36f},
            new float[]{-633.65f,18.33f,-633.32f,29.12f,-637.33f,59.16f},
            new float[]{-593.14f,17.10f,-592.81f,28.06f,-554.29f,50.17f,-553.28f,57.71f},
            new float[]{-1295.32f,19.25f,-1306.49f,19.11f,-1323.28f,26.41f,-1327.10f,26.99f}
        };
        static readonly float[][] Links={
            new float[]{889.88f,153.78f,887.19f,156.42f},
            new float[]{973.88f,129.39f,973.94f,133.06f},
            new float[]{1085.09f,132.88f,1084.90f,129.37f},
            new float[]{1173.60f,133.61f,1173.13f,129.76f},
            new float[]{1262.39f,130.15f,1262.01f,134.16f},
            new float[]{1350.94f,130.80f,1350.87f,134.16f},
            new float[]{1530.01f,132.90f,1530.32f,136.43f},
            new float[]{1593.67f,101.03f,1591.44f,98.16f},
            new float[]{1525.98f,-35.20f,1528.54f,-38.90f},
            new float[]{1440.60f,-16.15f,1440.63f,-11.21f},
            new float[]{1351.25f,-10.57f,1351.16f,-15.64f},
            new float[]{1262.55f,-12.08f,1262.51f,-16.42f},
            new float[]{1173.89f,-16.12f,1173.92f,-12.18f},
            new float[]{972.67f,-10.87f,972.96f,-15.97f},
            new float[]{832.86f,19.78f,829.15f,16.52f},
            new float[]{1440.16f,131.42f,1440.31f,134.91f},
            new float[]{1086.85f,-10.22f,1086.68f,-15.02f},
            new float[]{-154.47f,67.77f,-154.51f,64.31f},
            new float[]{-44.54f,70.81f,-44.86f,66.02f},
            new float[]{128.26f,67.28f,128.10f,64.17f},
            new float[]{217.28f,69.14f,217.73f,63.51f},
            new float[]{40.73f,65.35f,40.92f,70.27f},
            new float[]{-1061.70f,-58.82f,-1058.82f,-55.88f},
            new float[]{-1061.70f,-58.82f,-1056.95f,-65.27f},
            new float[]{-1058.82f,-55.88f,-1050.14f,-56.07f},
            new float[]{-1050.14f,-56.07f,-1050.74f,-65.59f},
            new float[]{-1050.74f,-65.59f,-1056.95f,-65.27f},
            new float[]{-637.33f,59.16f,-637.21f,62.04f},
            new float[]{-553.28f,57.71f,-553.43f,62.99f}
        };
        static readonly float[][] Arms={
            new float[]{889.88f,153.78f,862.91f,136.16f},
            new float[]{887.19f,156.42f,857.17f,143.95f},
            new float[]{973.88f,129.39f,947.81f,130.84f},
            new float[]{973.94f,133.06f,947.25f,142.14f},
            new float[]{1084.90f,129.37f,1051.39f,134.27f},
            new float[]{1085.09f,132.88f,1051.12f,144.65f},
            new float[]{1173.13f,129.76f,1146.84f,130.16f},
            new float[]{1173.60f,133.61f,1145.54f,140.33f},
            new float[]{1262.39f,130.15f,1231.98f,133.10f},
            new float[]{1262.01f,134.16f,1235.70f,141.48f},
            new float[]{1350.94f,130.80f,1324.20f,130.58f},
            new float[]{1350.87f,134.16f,1324.41f,140.67f},
            new float[]{1530.01f,132.90f,1504.03f,133.02f},
            new float[]{1530.32f,136.43f,1503.26f,144},
            new float[]{1591.44f,98.16f,1568.02f,125.79f},
            new float[]{1593.67f,101.03f,1574.80f,134.27f},
            new float[]{1572.94f,27.67f,1572.66f,60.13f},
            new float[]{1572.94f,27.67f,1576.78f,27.22f,1583.59f,54.75f},
            new float[]{1525.98f,-35.20f,1544.75f,-23.44f},
            new float[]{1528.54f,-38.90f,1551.50f,-30.05f},
            new float[]{1440.63f,-11.21f,1463.18f,-11.27f},
            new float[]{1440.60f,-16.15f,1464.03f,-22.19f},
            new float[]{1351.25f,-10.57f,1374.01f,-11},
            new float[]{1351.16f,-15.64f,1374.76f,-21.51f},
            new float[]{1262.55f,-12.08f,1285.23f,-12.92f},
            new float[]{1262.51f,-16.42f,1285.19f,-21.71f},
            new float[]{1173.92f,-12.18f,1197.82f,-12.88f},
            new float[]{1173.89f,-16.12f,1198.30f,-21.67f},
            new float[]{972.67f,-10.87f,996.31f,-11.37f},
            new float[]{972.96f,-15.97f,996.42f,-21.36f},
            new float[]{886.11f,-12.82f,915.50f,-23.41f},
            new float[]{886.11f,-12.82f,886.04f,-18.61f,915.18f,-28.06f},
            new float[]{832.86f,19.78f,847.85f,2.89f},
            new float[]{829.15f,16.52f,840.59f,-4.10f},
            new float[]{858.85f,94.68f,856.44f,67.79f},
            new float[]{858.85f,94.68f,853.37f,95.35f,845.84f,68.43f},
            new float[]{1440.16f,131.42f,1413.99f,132.48f},
            new float[]{1440.31f,134.91f,1413.20f,142.67f},
            new float[]{1086.85f,-10.22f,1110.69f,-11.31f},
            new float[]{1086.68f,-15.02f,1110.46f,-20.82f},
            new float[]{-154.51f,64.31f,-189.33f,69.81f},
            new float[]{-154.47f,67.77f,-187.66f,80.37f},
            new float[]{-44.86f,66.02f,-80.45f,72.21f},
            new float[]{-44.54f,70.81f,-75.07f,77.53f},
            new float[]{128.10f,64.17f,92.36f,69.45f},
            new float[]{128.26f,67.28f,93.46f,79.83f},
            new float[]{217.73f,63.51f,180.05f,69.47f},
            new float[]{217.28f,69.14f,216.92f,72.21f,183.09f,83.94f},
            new float[]{292.30f,70.36f,266.97f,70.53f},
            new float[]{292.30f,70.36f,292.08f,73.97f,270.63f,83.10f},
            new float[]{362.81f,67.58f,326.11f,70.40f},
            new float[]{362.81f,67.58f,362.41f,72.62f,327.77f,82.22f},
            new float[]{513.59f,20.11f,506.52f,21.88f,512.41f,37.70f},
            new float[]{513.59f,20.11f,531.92f,32.30f},
            new float[]{16.72f,-76.19f,44.44f,-74.71f},
            new float[]{16.72f,-76.19f,16.66f,-80.50f,45.99f,-85.84f},
            new float[]{-297.32f,-77.21f,-296.57f,-81.68f,-268.57f,-86.20f},
            new float[]{-297.32f,-77.21f,-268.37f,-74.98f},
            new float[]{-441.24f,-74.93f,-441.68f,-80.71f,-422.73f,-86.92f},
            new float[]{-441.24f,-74.93f,-420.37f,-76.23f},
            new float[]{-369.45f,-76.68f,-369.95f,-81.79f,-351.92f,-88.80f},
            new float[]{-369.45f,-76.68f,-348.37f,-76.45f},
            new float[]{-225.67f,-77.34f,-205.83f,-76.74f},
            new float[]{-225.67f,-77.34f,-225.65f,-82.10f,-205.94f,-89.36f},
            new float[]{-151.18f,-70.41f,-151.01f,-76.06f,-125.22f,-87.10f},
            new float[]{-151.18f,-70.41f,-125.12f,-76.16f},
            new float[]{98.22f,-77.74f,98.61f,-82.19f,117.27f,-86.23f},
            new float[]{98.22f,-77.74f,119.20f,-69.66f},
            new float[]{189.92f,-70.94f,212.08f,-73.61f},
            new float[]{189.92f,-70.94f,190.03f,-77.06f,210.54f,-88.87f},
            new float[]{261.57f,-77.66f,261.08f,-82.41f,280.04f,-89.78f},
            new float[]{261.57f,-77.66f,284.35f,-77.05f},
            new float[]{333.85f,-76.43f,334.55f,-81.98f,363.85f,-88.99f},
            new float[]{333.85f,-76.43f,366.31f,-75.96f},
            new float[]{406.24f,-77.57f,405.88f,-81.77f,438.06f,-88.89f},
            new float[]{406.24f,-77.57f,437.57f,-77.54f},
            new float[]{468.90f,-77.62f,487.09f,-67.75f},
            new float[]{468.90f,-77.62f,470.45f,-82.30f,490.77f,-80.63f},
            new float[]{506.02f,-40.88f,502.43f,-16.15f},
            new float[]{506.02f,-40.88f,508.99f,-40.99f,515.85f,-20.24f},
            new float[]{488.35f,64,482.03f,64,473.71f,81.19f},
            new float[]{488.35f,64,481.72f,89.74f},
            new float[]{432.94f,70.12f,403.20f,71.27f},
            new float[]{432.94f,70.12f,432.71f,75.19f,413.50f,82.40f},
            new float[]{40.73f,65.35f,3.47f,71.73f},
            new float[]{40.92f,70.27f,40.64f,74.56f,13.63f,81.68f},
            new float[]{-243.53f,69.61f,-245.81f,74.67f,-266.68f,84.39f},
            new float[]{-243.53f,69.61f,-268.57f,71.14f},
            new float[]{-315.17f,67.73f,-317.09f,73.71f,-348.18f,92.06f},
            new float[]{-315.17f,67.73f,-351.13f,78.01f},
            new float[]{-492.38f,47.97f,-491.79f,54.77f,-497.46f,76.05f},
            new float[]{-492.38f,47.97f,-506.27f,63.84f,-508.91f,64.33f},
            new float[]{-515.03f,-59.29f,-515.68f,-64.74f,-501.82f,-78.52f},
            new float[]{-515.03f,-59.29f,-497.17f,-67.63f},
            new float[]{-609.02f,-60.83f,-608.91f,-66.74f,-588.74f,-77.24f},
            new float[]{-609.02f,-60.83f,-584.20f,-63.60f},
            new float[]{-691.52f,-61.10f,-690.57f,-64.74f,-663.30f,-77.45f},
            new float[]{-691.52f,-61.10f,-664.73f,-62.20f},
            new float[]{-797.65f,-61.59f,-795.23f,-64.57f,-774.73f,-77.33f},
            new float[]{-797.65f,-61.59f,-773.35f,-64.33f},
            new float[]{-878.19f,-58.72f,-878,-65.52f,-860.01f,-77.83f},
            new float[]{-878.19f,-58.72f,-855.83f,-63.30f},
            new float[]{-967.17f,-59.52f,-967.38f,-65.87f,-946.51f,-75.01f},
            new float[]{-967.17f,-59.52f,-944.63f,-64.51f},
            new float[]{-1050.74f,-65.59f,-1050.92f,-67.88f,-1028.34f,-79.25f},
            new float[]{-1050.74f,-65.59f,-1024.31f,-68.94f},
            new float[]{-1124.64f,-61.31f,-1124.56f,-66.42f,-1105.12f,-73.62f},
            new float[]{-1124.64f,-61.31f,-1095.97f,-60.77f},
            new float[]{-1196.57f,-59.68f,-1196.94f,-65.19f,-1177.44f,-73.63f},
            new float[]{-1196.57f,-59.68f,-1176.05f,-60.46f},
            new float[]{-1264.37f,-60.39f,-1263.85f,-66.40f,-1246.27f,-72.86f},
            new float[]{-1264.37f,-60.39f,-1244.59f,-58.15f},
            new float[]{-1335.61f,-54.42f,-1336.05f,-60.21f,-1320.56f,-73.22f},
            new float[]{-1335.61f,-54.42f,-1320.29f,-62.76f},
            new float[]{-1323.40f,60.97f,-1328.75f,62.62f},
            new float[]{-1323.40f,60.97f,-1321.96f,77.93f},
            new float[]{-1252.56f,61.47f,-1268.83f,72.38f},
            new float[]{-1252.56f,61.47f,-1252.02f,66.98f,-1259.96f,84.51f},
            new float[]{-1179.60f,61.25f,-1195.85f,73.10f},
            new float[]{-1179.60f,61.25f,-1179.71f,68.22f,-1188.82f,85.16f},
            new float[]{-1089.85f,52.61f,-1091.33f,57.61f,-1108.29f,64.21f},
            new float[]{-1089.85f,52.61f,-1083.17f,57.69f,-1106.99f,74.51f},
            new float[]{-1000.46f,61.79f,-996.68f,64.23f,-998.43f,66.32f,-1019.97f,86.31f},
            new float[]{-1000.46f,61.79f,-1016.82f,69.50f},
            new float[]{-911.83f,63.51f,-931.15f,69.55f},
            new float[]{-911.83f,63.51f,-913.45f,67.86f,-926.02f,81.26f},
            new float[]{-824.86f,61.47f,-843.03f,70.94f},
            new float[]{-824.86f,61.47f,-824.98f,66.18f,-848.90f,84.70f},
            new float[]{-734.53f,63.36f,-760.34f,71.45f},
            new float[]{-734.53f,63.36f,-757.21f,85.46f},
            new float[]{-637.33f,59.16f,-664.70f,60.67f},
            new float[]{-637.21f,62.04f,-637.49f,66.32f,-662.50f,73.62f},
            new float[]{-553.28f,57.71f,-587.75f,66.09f},
            new float[]{-553.43f,62.99f,-553.30f,66.59f,-559.28f,68.32f,-556.36f,88.41f},
            new float[]{-1327.10f,26.99f,-1330.93f,27.58f}
        };
        static readonly float[][] Upper={
            new float[]{887.19f,156.42f,884.91f,159.93f,854.45f,146.28f},
            new float[]{973.94f,133.06f,974.24f,137.35f,968.20f,139.16f,969.71f,157.92f},
            new float[]{1085.09f,132.88f,1084.82f,137.53f,1052.06f,148.86f},
            new float[]{1173.60f,133.61f,1174.24f,138.11f,1166.64f,138.84f,1166.97f,158.17f},
            new float[]{1262.01f,134.16f,1262.02f,137.22f,1238.92f,145.80f},
            new float[]{1350.87f,134.16f,1351.09f,136.98f,1321.58f,151.02f},
            new float[]{1530.32f,136.43f,1530.17f,141.27f,1524.06f,142.80f,1525.14f,161.88f},
            new float[]{1593.67f,101.03f,1597.81f,106.15f,1579.24f,136.40f},
            new float[]{1528.54f,-38.90f,1532.37f,-44.96f,1554.88f,-36.89f},
            new float[]{1440.60f,-16.15f,1440.87f,-22.32f,1462.82f,-28.45f},
            new float[]{1351.16f,-15.64f,1350.55f,-23.93f,1355.17f,-24.38f,1354.06f,-42.66f},
            new float[]{1262.51f,-16.42f,1262.40f,-25.49f,1265.86f,-25.59f,1264.41f,-42.91f},
            new float[]{1173.89f,-16.12f,1173.89f,-22.23f,1196.43f,-29.51f},
            new float[]{972.96f,-15.97f,972.62f,-23.30f,977.66f,-23.49f,978.02f,-42.04f},
            new float[]{829.15f,16.52f,824.98f,12.72f,828.10f,9.94f,814,-1.88f},
            new float[]{1440.31f,134.91f,1440.68f,139,1416.43f,147.93f},
            new float[]{1086.68f,-15.02f,1086.54f,-23.89f,1090.92f,-24.72f,1090.32f,-42.10f},
            new float[]{-154.47f,67.77f,-154.29f,71.87f,-186.69f,84.72f},
            new float[]{-44.54f,70.81f,-44.15f,74.57f,-71.03f,82.24f},
            new float[]{128.26f,67.28f,128.84f,71.51f,95.25f,84.56f},
            new float[]{217.28f,69.14f,181.43f,79.83f},
            new float[]{40.92f,70.27f,10.01f,76.57f},
            new float[]{-637.21f,62.04f,-663.51f,68.09f},
            new float[]{-553.43f,62.99f,-579.33f,71.49f}
        };
    }
}
