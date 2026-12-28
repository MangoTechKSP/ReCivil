using System;
using UnityEngine;

namespace ReCivil {
    // Barcelona El Prat. Local X points toward the tip of the T1 pier.
    // Survey lines, apron and stand positions © OpenStreetMap contributors
    // (ODbL 1.0). Reference sections and reconstruction notes in docs/barcelona.md.
    public sealed partial class TerminalLEBL : Form {
        public const double Lat=41.28908256,Lon=2.07460898;
        public const double TwoLat=41.30287875,TwoLon=2.07699472;
        public const double ExecutiveLat=41.30843187,ExecutiveLon=2.08751540;
        public const double TowerLat=41.29561399,TowerLon=2.09511904;
        const float Spin=.4279484963f,East=.90981905f,North=.41500518f;
        const int Skin=0xc6cfd0,Pearl=0xe4e8e6,Graphite=0x293638,Slate=0x5d6a71,Silver=0xa4aeb1,
            Glaze=0x417277,GlassLight=0x659096,Emerald=0x335d54,Blue=0x385672,
            Limestone=0xbab6ac,Black=0x232c30,Gilt=0xe7af36,Cream=0xd8d2bc,Ochre=0xad7950;
        static readonly Vector3 Up=Vector3.up;
        readonly bool fine;
        TerminalLEBL(Batch b,Vector3 p,float yaw,bool detail,float x,float z)
            :base(b,p-Rotate(At(x,z),yaw+Spin),yaw+Spin){fine=detail;}
        public static void Build(Batch b,Vector3 p,float yaw,bool detail){
            var t=new TerminalLEBL(b,p,yaw,detail,-108,65);
            t.Paving(false);
            t.Processor();
            t.Pier();
            t.Wings();
            t.Garages();
            t.Viaduct();
            t.OneBridges();
        }
        public static void BuildTwo(Batch b,Vector3 p,float yaw,bool detail){
            var t=new TerminalLEBL(b,p,yaw,detail,710,1378);
            t.Paving(true);
            t.Olympic();
        }
        public static void BuildTower(Batch b,Vector3 p,float yaw,bool detail){
            var t=new TerminalLEBL(b,p,yaw,detail,0,0);
            t.Tower();
        }
        public static void BuildExecutive(Batch b,Vector3 p,float yaw,bool detail){
            var t=new TerminalLEBL(b,p,yaw,detail,0,0);
            t.Executive();
        }
        static Vector3 At(float x,float z)=>V(x,0,z);
        static Vector3 Y(Vector3 p,float y){p.y=y;return p;}
        static Vector3 Normal(Vector3 d)=>V(-d.z,0,d.x).normalized;
        static float Ease(float v){v=Mathf.Clamp01(v);return v*v*(3-2*v);}
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int kind,bool reverse){
            if(reverse)Quad(d,c,b,a,col,kind);
            else Quad(a,b,c,d,col,kind);
        }
        void Roof(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int kind=40){
            Face(a,b,c,d,col,kind,Vector3.Cross(b-a,c-a).y<0);
        }
        // A closed rectangular member follows the slope of ramps, gantries
        // and covered galleries. Its section remains vertical throughout.
        void Strip(Vector3 a,Vector3 b,float width,float depth,int col,int kind=41){
            var n=Normal(b-a)*(width*.5f);var h=Up*depth;
            Quad(a+n,b+n,b-n,a-n,col,kind);
            Quad(b+n-h,a+n-h,a-n-h,b-n-h,col,kind);
            Quad(a+n-h,b+n-h,b+n,a+n,col,kind);
            Quad(b-n-h,a-n-h,a-n,b-n,col,kind);
            Quad(a-n-h,a+n-h,a+n,a-n,col,kind);
            Quad(b+n-h,b-n-h,b-n,b+n,col,kind);
        }
        void Line(Vector3 a,Vector3 b,float width,int col,int kind=41){
            var n=Normal(b-a)*(.5f*width);
            Quad(a+n,b+n,b-n,a-n,col,kind);
        }
        void Upright(Vector3 p,float low,float high,float r,int color,int sides=6){
            Beam(Y(p,low),Y(p,high),r,color,41,sides);
        }
        // The normal points outside on the left as the wall runs from a to b.
        void Curtain(Vector3 a,Vector3 b,float baseY,int glass,float module=4.5f,bool apron=true){
            var d=Y(b-a,0);float length=d.magnitude;
            var n=Normal(d);
            float foot=apron?4.7f:baseY;
            if(apron){
                var back=n*.92f;
                Quad(Y(a,baseY)-back,Y(b,baseY)-back,Y(b,foot)-back,Y(a,foot)-back,Slate,43);
                Quad(Y(a,foot)-back,Y(b,foot)-back,Y(b,foot),Y(a,foot),Graphite,41);
            }
            Quad(Y(a,foot),Y(b,foot),b,a,glass,18);
            if(!fine)return;
            int k=Math.Max(1,Mathf.RoundToInt(length/module));
            var half=d.normalized*.069f;
            for(int i=0;i<k;i++){
                var u=Vector3.Lerp(a,b,(i+.5f)/k)+n*.077f;
                Quad(Y(u-half,foot),Y(u+half,foot),u+half,u-half,Silver,41);
                if(apron && (i&1)==0)Upright(u-n*.38f,baseY,foot+.16f,.32f,Limestone,6);
            }
            var sill=n*.165f;
            for(float y=foot+.36f;y<Math.Min(a.y,b.y)-.26f;y+=4.46f){
                var x=Y(a,y)+sill;var z=Y(b,y)+sill;
                Quad(x,z,z+Up*.24f,x+Up*.24f,Skin,42);
            }
            Quad(a+n*.21f-Up*.36f,b+n*.21f-Up*.36f,b+n*.21f,a+n*.21f,Pearl,42);
        }
        // The inclined members are straight. The two counter-rotating
        // sets form the narrow waist above the circular operations floor.
        void Tower(){
            int n=fine?80:24;
            void DrumAt(float r,float r1,float h0,float h1,int col,int k,int sides=0,float yaw=0){
                int count=sides>0?sides:n;
                Loft(Ring(count,r,h0,yaw),Ring(count,r1,h1,yaw),col,k);
            }
            void Corbel(float r,float y,float depth,int col,int sides=0){
                int k=sides>0?sides:n;
                DrumAt(r,r,y-depth,y,col,42,k);
                for(int i=0;i<k;i++){
                    float a=i*2*Mathf.PI/k,b=(i+1)*2*Mathf.PI/k;
                    Quad(Polar(r,y-depth,a),Polar(r,y-depth,b),Polar(.56f*r,y-depth,b),Polar(.56f*r,y-depth,a),Slate,41);
                }
            }
            DrumAt(20.3f,20.3f,-1.8f,4.02f,Glaze,18);
            Corbel(34.76f,4.49f,1.24f,Cream);
            DrumAt(34.03f,34.03f,4.49f,8.91f,Emerald,18);
            Corbel(35,10.3f,1.53f,Skin);
            for(int i=0;i<32;i++){
                float a=i*Mathf.PI/16;
                var p=Polar(30.18f,-1.65f,a);var q=Polar(32.1f,3.55f,a);
                Beam(p,q,.66f,Cream,43,6);
                if(fine){
                    var post=Polar(34.01f,0,a);
                    Upright(post,4.42f,8.94f,.16f,Skin);
                    Upright(post,10.25f,11.19f,.053f,Silver,4);
                }
            }
            if(fine)for(int j=0;j<=6;j++){
                float h=j<6?4.76f+j*.729f:11.18f;
                float r=j<6?34.92f:34.08f;
                for(int i=0;i<n;i++){
                    float a=i*2*Mathf.PI/n,b=(i+1)*2*Mathf.PI/n;
                    var p=Polar(r,h,a);var q=Polar(r,h,b);
                    Quad(q,p,p+Up*.12f,q+Up*.12f,Cream,42);
                    if(j!=6)Quad(p,q,Polar(34.01f,h+.25f,b),Polar(34.01f,h+.25f,a),Skin,42);
                }
            }
            const float eighth=Mathf.PI/4;
            DrumAt(3.88f,3.88f,10.26f,42.6f,GlassLight,18,8,eighth/2);
            for(int i=0;i<8;i++){
                float a=i*eighth+eighth/2;
                Upright(Polar(3.94f,0,a),10.3f,42.58f,.14f,Silver);
                for(int s=-1;s<=1;s+=2){
                    var p=Polar(6.14f,10.22f,a);
                    var q=Polar(10.36f,50.46f,a+s*eighth*2.5f);
                    Beam(p,q,.385f,Cream,42,4);
                    float bearing=a+s*eighth*2.5f;
                    var outside=Polar(10.39f,50.67f,bearing);
                    if(s>0)Strip(Polar(8.38f,50.67f,bearing),outside,1.15f,.62f,Skin);
                    if(fine){
                        var tip=Vector3.Lerp(p,q,.976f);
                        Beam(tip,Polar(8.34f,49.34f,bearing),.29f,Slate,41,4);
                        if(s>0)for(int h=-1;h<=1;h+=2){
                            var lug=Polar(9.48f,49.82f,bearing+h*.047f);
                            Beam(lug,Polar(9.17f,50.41f,bearing+h*.047f),.15f,Skin,41,4);
                        }
                        var seam=Vector3.Lerp(p,q,.377f);
                        Beam(seam,seam+(q-p)*.009f,.41f,Skin,41,4);
                    }
                }
            }
            Corbel(7.38f,42.48f,1.18f,Silver);
            DrumAt(7.28f,8.31f,42.4f,46.95f,Silver,40);
            Corbel(8.95f,47.16f,.4f,Slate);
            if(fine)Corbel(8.12f,43.35f,.26f,Slate);
            DrumAt(8.13f,8.68f,47.16f,50.28f,Emerald,18);
            DrumAt(8.68f,9.32f,50.28f,51.98f,Skin,42);
            DrumAt(9.32f,8.12f,51.98f,53.68f,Silver,42);
            DrumAt(8.12f,9.53f,53.68f,59.14f,0x243d4f,18,8);
            DrumAt(9.53f,9.13f,59.14f,60.56f,Pearl,42,8);
            DrumAt(7.3f,7.3f,60.56f,61.15f,Slate,42,8);
            for(int i=0;i<8;i++){
                float a=i*eighth;
                Beam(Polar(8.12f,53.61f,a),Polar(9.53f,59.24f,a),.135f,Skin,41,4);
                if(!fine)continue;
                for(int j=1;j<=2;j++){
                    float f=j/3f;
                    Beam(Vector3.Lerp(Polar(8.18f,53.66f,a),Polar(8.18f,53.66f,a+eighth),f),
                        Vector3.Lerp(Polar(9.6f,59.18f,a),Polar(9.6f,59.18f,a+eighth),f),.037f,Silver,41,4);
                }
                Upright(Polar(7.73f,0,a),60.44f,62,.057f,Silver,5);
            }
            if(!fine)return;
            for(int i=0;i<32;i++){
                float a=i*Mathf.PI/16;
                Beam(Polar(34.01f,11.18f,a),Polar(34.01f,11.18f,a+Mathf.PI/16),.049f,Silver,41,4);
                Upright(Polar(20.25f,0,a),-.51f,3.8f,.125f,Skin,5);
            }
            for(int j=0;j<2;j++){
                float r=j==0?7.89f:8.92f,y=j==0?43.35f:47.16f;
                for(int i=0;i<48;i++){
                    float a=i*Mathf.PI/24;
                    Upright(Polar(r,0,a),y-.17f,y+.97f,.042f,Skin,4);
                    if(i%2==0 && j==1)Beam(Polar(8.16f,47.16f,a),Polar(8.73f,50.48f,a),.076f,Silver,41,4);
                    for(int k=1;k<=2;k++){
                        var p=Polar(r,y+.46f*k,a);
                        Beam(p,Polar(r,p.y,a+Mathf.PI/24),.036f,Skin,41,4);
                    }
                }
            }
        }
        // Seven transverse lanterns cross the check-in roof. Elevation and
        // the projection over the curb vary independently across the wing.
        static Vector3 Wing(float t,float z){
            float v=(z-65)/145,camber=1-v*v;
            float west=-224-9.17f*camber;
            return V(Mathf.Lerp(west,-23.95f,t),24.14f+5.21f*camber+
                3.85f*Mathf.Sin(Mathf.PI*t)-3.57f*t*t,z);
        }
        void ReturnWall(Vector3 a,Vector3 b){
            // The west overhang spans the arrivals and departures lanes.
            const float edge=-212.61f;
            if(a.x<edge || b.x<edge){
                Quad(a-Up*.84f,b-Up*.84f,b,a,Pearl,42);
                if(a.x<edge && b.x<edge)return;
                var joint=Vector3.Lerp(a,b,(edge-a.x)/(b.x-a.x));
                if(a.x<edge)a=joint;else b=joint;
            }
            Curtain(a,b,-1.32f,Glaze);
        }
        void Processor(){
            int count=fine?24:8;
            float[] edge=fine?new[]{-18f,-12,-6,-2.67f,-2.35f,0,2.35f,2.67f,6,12,18}:new[]{-18f,-2.7f,0,2.7f,18};
            for(int slot=-3;slot<=3;slot++){
                float centre=65+slot*36;
                for(int i=1;i<edge.Length;i++){
                    float lo=edge[i-1],hi=edge[i];
                    if(slot==-3 && i==1)lo=-35;
                    if(slot==3 && i==edge.Length-1)hi=35;
                    bool pane=Math.Abs((hi+lo)*.5f)<2.4f;
                    bool track=!pane && Math.Abs((hi+lo)*.5f)<2.68f;
                    Vector3 Sheet(float t,float v){
                        float pitch=Math.Max(0,1-Math.Abs(v)/2.68f);
                        return Wing(t,centre+v)+Up*(pitch*.57f);
                    }
                    for(int k=0;k<count;k++){
                        float u=(float)k/count,v=(k+1f)/count;
                        var a=Sheet(u,lo);var b=Sheet(v,lo);var c=Sheet(v,hi);var d=Sheet(u,hi);
                        Roof(a,b,c,d,pane?GlassLight:track?Slate:Skin,pane?18:40);
                        if(fine && pane){
                            int bars=4;
                            for(int l=0;l<bars;l++){
                                float f=(float)l/bars;
                                Line(Vector3.Lerp(a,b,f)+Up*.063f,Vector3.Lerp(d,c,f)+Up*.063f,.13f,Pearl);
                            }
                            if(i==5)Line(d+Up*.06f,c+Up*.06f,.19f,Pearl);
                        }
                        if(fine && k<3)Quad(a-Up*.71f,b-Up*.71f,c-Up*.71f,d-Up*.71f,Silver,41);
                        if(k==0){
                            Quad(a-Up*.84f,d-Up*.84f,d,a,Pearl,42);
                            if(fine){
                                var x=V(-212.46f,a.y-1.18f,a.z);
                                var z=V(-212.46f,d.y-1.18f,d.z);
                                Quad(a-Up*.84f,x,z,d-Up*.84f,Slate,41);
                            }
                        }
                        if((slot==-3 && i==1)||(slot==3 && i==edge.Length-1)){
                            if(slot==-3)ReturnWall(b,a);
                            else ReturnWall(d,c);
                        }
                    }
                }
            }
            for(int i=0;i<32;i++){
                float a=-79+i*9,b=a+9;
                var start=Wing(.097f,a);var end=Wing(.097f,b);
                start.x=end.x=-212.61f;
                Curtain(start,end,-1.68f,(i%4==3)?GlassLight:Glaze,3,false);
                Curtain(Wing(1,b),Wing(1,a),-1.54f,Glaze);
                if(!fine)continue;
                var p=V(-215.68f,17.04f,a+4.5f);
                Upright(p,16.11f,start.y-.46f,.29f,Skin,8);
                Beam(p+Up*2.43f,Y(p,start.y-1.42f)+V(-6.42f,0,0),.177f,Pearl,41,6);
                if((i&3)!=1)continue;
                Box(2.76f,7.85f,16.61f,20.49f,Graphite,41,-213.8f,p.z);
                Box(3.23f,8.35f,20.4f,20.84f,Pearl,42,-213.97f,p.z);
                for(int s=-1;s<=1;s+=2){
                    Box(.22f,3.19f,16.68f,19.86f,GlassLight,18,-215.24f,p.z+s*1.67f);
                    Box(.24f,2.97f,18.01f,18.12f,Gilt,41,-215.37f,p.z+s*1.67f);
                }
            }
            if(!fine)return;
            // Broad transverse splices and the maintenance walks between
            // them remain raised. Thin standing seams use the roof material.
            foreach(float u in new[]{.53f,.83f}){
                for(int j=0;j<36;j++){
                    var a=Wing(u,-78+j*8)+Up*.82f;
                    var b=Wing(u,-70+j*8)+Up*.82f;
                    Strip(a,b,2.01f,.44f,Pearl,42);
                    if((j&1)==0)Upright(a,a.y-1.27f,a.y,.16f,Silver);
                }
            }
        }
        // Stations run through the two fillets at the root and taper
        // independently at the head of the finger. The last station closes
        // with a narrow glazed face, leaving no collapsed triangles.
        static readonly float[] Profile={
            -24.12f,-32.1f,164.3f, -21.3f,-24.84f,153, -15.8f,-10.9f,141.9f, -6.1f,3.3f,126.2f,
            6.3f,17.5f,112.9f, 16.6f,25.6f,104.91f, 31.7f,33.93f,95.8f, 45.5f,39.49f,90.68f,
            54.7f,41.82f,88.1f, 65.7f,43.6f,86.09f, 78,44.19f,85.49f,
            131,44.22f,85.31f, 231,44.3f,85.39f, 325,44.29f,85.47f, 433,44.27f,85.43f,
            517,44.2f,85.4f, 547,44.57f,85.2f, 562,45.61f,84.13f, 582,49.04f,81.06f,
            605.4f,55.8f,74.83f, 615,59.19f,71.3f, 624,62.62f,67.6f, 629.38f,64.77f,65.19f
        };
        static Vector3 Vault(int i,float fraction){
            float x=Profile[i],lo=Profile[i+1],hi=Profile[i+2];
            float half=(hi-lo)*.5f, axis=(hi+lo)*.5f;
            float fall=Ease((x+24)/140);
            float lit=Math.Max(.01f,Math.Min(1.68f,.19f*half));
            float d=Math.Abs(fraction);
            float r=d<=1?lit*d:lit+(half-lit)*((d-1)/8);
            float y=25.8f-5.42f*fall-1.62f*Ease((x-425)/184)-4.77f*Ease((x-549)/89);
            float crown=(5.88f-1.71f*fall)*Math.Min(1,half/17.32f);
            return V(x,y-crown*r*r/(half*half)+Math.Max(0,1-d)*.37f*Math.Min(1,half/3),
                axis+(fraction<0?-r:r));
        }
        void Pier(){
            float[] steps=fine?new[]{-9f,-8,-7,-6,-5,-4,-3,-2,-1,0,1,2,3,4,5,6,7,8,9}:new[]{-9f,-5,-1,0,1,5,9};
            for(int i=3;i<Profile.Length;i+=3){
                for(int j=1;j<steps.Length;j++){
                    float lo=steps[j-1],hi=steps[j];
                    var a=Vault(i-3,lo);var b=Vault(i,lo);var c=Vault(i,hi);var d=Vault(i-3,hi);
                    bool glazed=lo>=-1 && hi<=1 && i<Profile.Length-3;
                    Quad(d,c,b,a,glazed?GlassLight:Skin,glazed?18:40);
                    if(fine && glazed){
                        int bars=Math.Max(1,Mathf.RoundToInt((b.x-a.x)/2.8f));
                        for(int k=0;k<bars;k++){
                            float f=(float)k/bars;
                            Line(Vector3.Lerp(a,b,f)+Up*.04f,Vector3.Lerp(d,c,f)+Up*.04f,.125f,Pearl);
                        }
                        Line(a+Up*.045f,b+Up*.045f,.145f,lo==0?Pearl:Slate);
                        if(hi==1)Line(c+Up*.045f,d+Up*.045f,.145f,Slate);
                    }
                    if(fine && i<Profile.Length-3 && !glazed){
                        Line(b+Up*.03f,c+Up*.03f,.116f,Silver);
                    }
                    if(j==1)Curtain(b,a,-1.28f,Glaze,3.9f);
                    if(j==steps.Length-1)Curtain(d,c,-1.28f,Glaze,3.9f);
                }
            }
            int tip=Profile.Length-3;
            Curtain(Vault(tip,9),Vault(tip,-9),-1.4f,Silver,.6f,false);
        }
        void Wings(){
            // The south wing received two additional circulation levels.
            for(int side=-1;side<=1;side+=2){
                float front=side>0?293.62f:-172.43f;
                float back=side>0?268.81f:-147.73f;
                float top=side>0?14.24f:22.04f;
                float west=side>0?-465.02f:-466.41f,east=side>0?-27.61f:-28.81f;
                float low=Math.Min(front,back),high=Math.Max(front,back);
                Curtain(V(west,top,high),V(east,top,high),-1.66f,side>0?Emerald:Glaze);
                Curtain(V(east,top,low),V(west,top,low),-1.66f,side<0?Emerald:Glaze);
                Curtain(V(west,top,low),V(west,top,high),-1.36f,Glaze);
                Curtain(V(east,top,high),V(east,top,low),-1.36f,Glaze);
                float mid=(front+back)*.5f;
                float[] arc={-12.4f,-10.1f,-6.38f,-2.24f,-1.03f,1.03f,2.24f,6.38f,10.1f,12.4f};
                float[] rise={0,1.14f,1.94f,1.34f,.64f,.64f,1.34f,1.94f,1.14f,0};
                for(int k=1;k<arc.Length;k++){
                    var a=V(west,top+rise[k-1],mid+arc[k-1]);
                    var b=V(west,top+rise[k],mid+arc[k]);var w=Vector3.right*(east-west);
                    Quad(a,b,b+w,a+w,k==5?GlassLight:Skin,k==5?18:40);
                    Quad(Y(a,top-.11f),Y(b,top-.11f),b,a,Silver,42);
                    Quad(Y(b+w,top-.11f),Y(a+w,top-.11f),a+w,b+w,Silver,42);
                    if(fine && k==5)for(int i=1;i<=96;i++){
                        var p=w*(i/97f)+Up*.08f;
                        Line(a+p,b+p,.14f,Silver);
                    }
                }
                // Airside connectors on each side of the two rectangular courts.
                float edge=side>0?207.3f:-77.8f;
                float z=(edge+back)*.5f;
                foreach(float cx in new[]{-125.97f,-46.5f}){
                    float half=cx<-80?5.84f:22.58f;
                    float h=cx<-80?12.43f:top+1.76f;
                    var a=V(cx-half,h,z-Math.Abs(back-edge)*.5f-.31f);
                    var b=V(a.x,h,z+Math.Abs(back-edge)*.5f+.31f);
                    var d=Vector3.right*half*2;
                    Curtain(a,b,-1.41f,Glaze);
                    Curtain(b+d,a+d,-1.41f,Glaze);
                    Quad(a,b,b+d,a+d,Skin,40);
                    if(fine){
                        Strip(a+d*.5f+Up*.29f,b+d*.5f+Up*.29f,2.17f,.42f,GlassLight,18);
                        for(int k=1;k<5;k++){
                            var cross=Vector3.Lerp(a,b,k*.2f)+Up*.31f;
                            Line(cross,cross+d,.31f,Silver);
                        }
                    }
                }
                if(!fine)continue;
                for(int i=0;i<12;i++){
                    float x=west+17.68f+36*i;
                    var basepoint=At(x,back+side*1.2f);
                    Upright(basepoint,-1.22f,top+1.7f,.69f,Slate,10);
                    Upright(basepoint,top+.46f,top+2.11f,.76f,Silver,10);
                }
                if(side<0)for(int k=0;k<49;k++){
                    float x=west+4.51f+k*8.92f;
                    var p=At(x,front-.32f);
                    Upright(p,4.51f,top,.186f,Silver,5);
                    Beam(Y(p,top-4.28f),Y(p,top-.22f)+V(3.91f,0,0),.082f,Pearl,41,4);
                }
            }
        }
        // The plan includes individual pier extensions. On the north face
        // the rotundas are west of the glazed stubs. They switch side on the
        // opposite apron, with the final pairs following the taper.
        static readonly float[] Gates={
            -455.9f,292,-455.9f,317.5f,-486,324, -403.9f,292,-403.9f,317.5f,-428,323,
            -341.1f,292,-341.1f,317.4f,-369,324, -287.2f,292,-287.2f,317.3f,-311,323,
            -206.2f,292,-206.2f,317.4f,-235,324, -152.1f,292,-152.1f,317.4f,-176,324,
            -89.2f,292,-89.2f,317.4f,-116,325, -34.9f,292,-34.9f,317.3f,-59,325,
            154.2f,84,154.2f,112.63f,135,122, 203.8f,84,203.8f,112.58f,186,117,
            262,84,262,112.58f,240,116, 307.3f,84,307.3f,112.42f,285,116,
            352.4f,84,352.4f,112.56f,332,118, 397.6f,84,397.6f,112.19f,378,118,
            460,84,460,112.12f,440,117, 505.17f,84,505.17f,112.24f,487,118,
            549.58f,83.3f,551.3f,111,533,118, 580.7f,79,586.1f,106,568,129,
            612.33f,69.2f,621.1f,96.6f,610,118,
            131.55f,46,131.55f,16.3f,150,1, 181,46,181,16.1f,203,-2,
            230.47f,46,230.47f,15.9f,254,-2, 279.85f,46,279.85f,15.8f,301,-2,
            324.9f,46,324.9f,15.9f,347,-2, 370,46,370,16.1f,391,-2,
            428.54f,46,428.54f,16.5f,448,-2, 473.65f,46,473.65f,16.4f,494,-2,
            518.72f,46,518.72f,16,540,-2, 559.4f,47,562.4f,16.81f,594,0,
            607.45f,58.12f,616.6f,30.02f,633,26,
            -29.5f,285.87f,4.15f,285.87f,32,300, -26,258.46f,4.03f,258.46f,22,235,
            -26,195.45f,4.12f,195.45f,30,201, -26,-66.35f,3.19f,-66.35f,40,-16,
            -26,-138.63f,3.43f,-138.63f,24,-132, -30,-165.74f,3.48f,-165.74f,32,-172
        };
        static readonly float[] WideGates={-55,-132,-208,-322,-408};
        internal static void WidePath(int stand,bool outer,out Vector3 pivot,out Vector3 end){
            float x=WideGates[stand];
            pivot=At(outer?x:x+12.37f,-197.84f);
            end=outer?At(x+17.33f,-226.57f):At(x+17.24f,-211.58f);
        }
        void OneBridges(){
            for(int i=0;i<Gates.Length;i+=6){
                var start=At(Gates[i],Gates[i+1]);var end=At(Gates[i+2],Gates[i+3]);
                var dock=At(Gates[i+4],Gates[i+5]);var d=Normal(end-start);
                float offset=Vector3.Dot(d,dock-end)<0?-6.31f:6.31f;
                Gallery(start,end,9.8f,6.01f);
                var pivot=end+d*offset;
                Strip(Y(end,10.11f),Y(pivot,10.11f),3.88f,3.99f,Glaze,18);
                Sleeve(pivot,dock,10.21f,6.23f);
            }
            for(int i=0;i<WideGates.Length;i++){
                float x=WideGates[i];
                var p=At(x,-170);var q=At(x,-197.84f);
                Gallery(p,q,12.68f,8.8f);
                Strip(Y(q,12.95f),V(x+13,12.95f,q.z),6.32f,5.38f,Emerald,18);
                WidePath(i,true,out var outer,out var far);
                WidePath(i,false,out var inner,out var close);
                Sleeve(outer,far,11.94f,7.47f);
                Sleeve(inner,close,11.75f,7.72f);
            }
        }
        void Gallery(Vector3 a,Vector3 b,float top,float width){
            var d=Y(b-a,0).normalized;var n=Normal(d);
            Strip(Y(a,top),Y(b,top),width,4.05f,Emerald,18);
            Strip(Y(a,top+.29f),Y(b,top+.29f),width+.46f,.38f,Skin,40);
            Strip(Y(a,top-3.89f),Y(b,top-3.89f),width+.35f,.49f,Silver,41);
            var foot=b-d*1.87f;
            Upright(foot,-1.93f,top-4,.84f,Silver,fine?12:5);
            if(!fine)return;
            int count=Math.Max(2,Mathf.RoundToInt((b-a).magnitude/4.27f));
            for(int s=-1;s<=1;s+=2){
                var side=n*(s*(width*.5f+.04f));
                for(int i=0;i<count;i++){
                    var p=Vector3.Lerp(a,b,i/(float)count)+side;
                    var q=Vector3.Lerp(a,b,(i+1f)/count)+side;
                    var u=Y(p,top-3.82f);var v=Y(q,top-3.82f);
                    Beam(u,Y(q,top-.19f),.078f,0x5b7871,41,4);
                    Beam(v,Y(p,top-.19f),.078f,0x5b7871,41,4);
                    Beam(v,Y(q,top-.07f),.095f,Silver,41,4);
                    Line(Y(p,top+.37f),Y(q,top+.37f),.19f,Silver);
                }
                Beam(Y(foot,top-5.86f),Y(foot+side*.81f,top-4.26f),.25f,Silver,41,5);
            }
            var stack=a+d*2.39f+n*(width*.5f+1.2f);
            Drum(12,.89f,.89f,-1.33f,top+1.96f,Slate,41,stack.x,stack.z);
            for(int i=0;i<4;i++)Drum(12,.931f,.93f,top+1+i*.25f,top+1.14f+i*.25f,Silver,42,stack.x,stack.z);
        }
        void Sleeve(Vector3 p,Vector3 q,float h,float end){
            var d=Y(q-p,0).normalized;var n=Normal(d);
            int k=fine?16:6;
            Drum(k,2.47f,2.47f,h-4.73f,h+.24f,0x8eaaa2,41,p.x,p.z);
            Drum(k,2.61f,2.57f,h+.21f,h+.61f,Pearl,42,p.x,p.z);
            var a=Y(p,h-.31f);var b=Y(q,end);
            if(!fine){
                Strip(a,b,3.2f,3.04f,Skin,41);
                Beam(p-Up,b-Up*2.66f,.57f,Slate,41,5);
                return;
            }
            Upright(p,-1.33f,h-4.26f,.64f,Slate,10);
            for(int j=0;j<3;j++){
                var u=Vector3.Lerp(a,b,j/3f);var v=Vector3.Lerp(a,b,(j+1)/3f);
                float wide=3.32f-j*.25f;
                u-=Up*(j*.13f);v-=Up*(j*.13f);
                Strip(u-d*.06f,v+d*.06f,wide,3.12f-j*.09f,Pearl,41);
                Strip(v-d*.16f+Up*.072f,v+d*.06f+Up*.072f,wide+.17f,3.22f-j*.09f,Silver,42);
                for(int s=-1;s<=1;s+=2){
                    var side=n*(s*(wide*.5f+.011f));
                    var x=u+side-Up*1.98f;var y=v+side-Up*1.98f;
                    Face(x,y,y+Up*1.23f,x+Up*1.23f,Glaze,18,s<0);
                    for(int l=1;l<=3;l++){
                        var m=Vector3.Lerp(x,y,l*.25f)+n*(s*.038f);
                        Beam(m,m+Up*1.28f,.047f,Pearl,42,4);
                    }
                    Beam(u+side-Up*2.8f,v+side-Up*2.8f,.072f,Slate,41,4);
                }
            }
            var trunk=Vector3.Lerp(a,b,.31f);
            var outer=Vector3.Lerp(a,b,.74f);
            for(int j=0;j<3;j++){
                var off=n*(-.9f+.21f*j)-Up*3.35f;
                Beam(trunk+off,outer+off,.074f,j==0?Gilt:Slate,41,5);
            }
            var motor=Vector3.Lerp(a,b,.12f)+Up*.52f;
            Strip(motor-d*.85f,motor+d*.85f,1.53f,.69f,Silver);
            for(int j=0;j<6;j++){
                var flute=motor+d*(j*.23f-.58f)+Up*.04f;
                Line(flute-n*.64f,flute+n*.64f,.089f,Slate);
            }
            var truck=Vector3.Lerp(a,b,.81f);
            for(int s=-1;s<=1;s+=2){
                var leg=truck+n*(s*.87f);
                Upright(leg,.51f,leg.y-2.97f,.158f,Silver,8);
                Upright(leg,.37f,1.55f,.227f,Gilt,8);
                var wheel=Y(leg,.53f);
                Beam(wheel-n*.23f,wheel+n*.23f,.48f,Black,41,10);
                Beam(wheel-n*.29f,wheel+n*.29f,.21f,Silver,41,10);
                for(int j=0;j<10;j++){
                    float u=j*Mathf.PI*.2f,v=(j+1)*Mathf.PI*.2f;
                    var centre=wheel+n*(s*.232f);
                    var x=d*(s*Mathf.Cos(u))+Up*Mathf.Sin(u);var y=d*(s*Mathf.Cos(v))+Up*Mathf.Sin(v);
                    Quad(centre+x*.21f,centre+x*.48f,centre+y*.48f,centre+y*.21f,Black,41);
                    m.Tri(World(centre),World(centre+x*.212f),World(centre+y*.212f),Silver,42);
                }
            }
            Strip(Y(truck-n*1.2f,.78f),Y(truck+n*1.2f,.78f),.46f,.45f,Gilt,42);
            Drum(k,1.97f,1.97f,end-3.66f,end-.02f,Silver,41,b.x,b.z);
            Strip(b+d*1.01f,b+d*2.89f,3.37f,3.4f,Black);
            for(int j=0;j<5;j++){
                var u=b+d*(1.43f+j*.32f);
                Strip(u+Up*.04f,u+d*.098f+Up*.04f,3.48f,3.48f,Slate);
            }
            var instrument=b-d*.32f-n*1.67f;
            Strip(instrument-d*.76f,instrument+d*.76f,.83f,3.25f,Silver);
            var screen=instrument-n*.43f-Up*2.05f;
            Quad(screen+d*.61f,screen-d*.61f,screen-d*.61f+Up*1.43f,screen+d*.61f+Up*1.43f,Blue,18);
            var top=b-d*1.44f+n*2.16f-Up*3.24f;
            var bottom=Y(top-d*(top.y*1.19f),.22f);
            Strip(top,top+d*1.9f,1.09f,.17f,Silver);
            int stairs=Math.Max(3,Mathf.RoundToInt((top.y-bottom.y)/.206f));
            for(int i=0;i<stairs;i++){
                var u=Vector3.Lerp(bottom,top,(i+1f)/stairs);
                Strip(u-d*.31f,u,.89f,.09f,Slate);
            }
            for(int side=-1;side<=1;side+=2){
                var offset=n*(side*.433f);
                Beam(top+offset,bottom+offset,.092f,Silver,41,4);
                Beam(top+offset+Up,bottom+offset+Up,.043f,Gilt,41,4);
                for(int j=0;j<4;j++){
                    var u=Vector3.Lerp(top,bottom,j/3f)+offset;
                    Beam(u,u+Up,.043f,Gilt,41,4);
                }
            }
        }
        // Inner and outer deck curves of the departures loop.
        static readonly float[] Road={
            -488,-123,-488,-135, -452,-123,-452,-141, -319,-122,-319,-141,
            -272,-121,-253,-143, -263,-118,-240,-141, -258,-112,-229,-137,
            -258,-100,-224,-125, -258,-81,-221,-99, -258,-74,-212.6f,-76,
            -258,6,-212.6f,6, -258,70,-212.6f,70, -258,128,-212.6f,128,
            -258,200,-212.6f,200, -258,207,-212.6f,209, -258,216,-214,219,
            -258,230,-214,243, -259,236,-215,257, -262,241,-224,264,
            -267,244,-242,265, -275,245,-259,265, -301,245,-301,262,
            -412,245,-412,261, -455,245,-455,256, -484,245,-484,256
        };
        static Vector3 Kerb(int i)=>V(Road[i],16.61f,Road[i+1]);
        static Vector3 EN(Vector3 v)=>Rotate(v-At(-108,65),Spin);
        public static RoadFloor BridgeFloor(Vector2 origin){
            var plan=new RoadFloor.Deck();
            for(int i=4;i<Road.Length;i+=4)
                plan.Quad(EN(Kerb(i-4)),EN(Kerb(i)),EN(Kerb(i+2)),EN(Kerb(i-2)));
            return plan.Build(origin,RoadFloor.Levels.Third);
        }
        void Viaduct(){
            var h=Up*1.38f;
            for(int i=4;i<Road.Length;i+=4){
                var a=Kerb(i-4);var b=Kerb(i);var c=Kerb(i+2);var d=Kerb(i-2);
                Roof(a,b,c,d,0x56595a,43);
                Quad(a-h,d-h,c-h,b-h,Slate,43);
                Quad(a-h,b-h,b,a,Limestone,43);Quad(c-h,d-h,d,c,Limestone,43);
                if(!fine)continue;
                Strip(a+Up*.82f,b+Up*.82f,.5f,1.18f,Pearl,42);
                if(c.x<-213 || d.x<-213)Strip(c+Up*.82f,d+Up*.82f,.45f,1.17f,Skin,42);
                Line(Vector3.Lerp(a,d,.08f)+Up*.043f,Vector3.Lerp(b,c,.08f)+Up*.043f,.181f,Pearl);
                if(i>24 && i<68)continue;
                for(int j=1;j<=2;j++){
                    float f=j*.333f;
                    var p=Vector3.Lerp(a,d,f)+Up*.05f;var q=Vector3.Lerp(b,c,f)+Up*.05f;
                    int k=Math.Max(1,Mathf.RoundToInt((p-q).magnitude/8));
                    for(int l=0;l<k;l++)Line(Vector3.Lerp(p,q,l/(float)k),Vector3.Lerp(p,q,(l+.47f)/k),.174f,Pearl);
                }
            }
            foreach(float x in new[]{-250.35f,-233.4f,-216.8f}){
                for(int i=0;i<13;i++){
                    var p=V(x,13.42f,-79+25*i);
                    Upright(p,-1.41f,15.29f,.67f,Limestone,fine?10:4);
                    if(!fine)continue;
                    Beam(p,p+V(3.59f,1.88f,0),.48f,Limestone,43,5);
                    Beam(p,p+V(-3.59f,1.88f,0),.48f,Limestone,43,5);
                }
            }
            for(int i=0;i<8;i++){
                float x=-475+28*i;
                foreach(float z in new[]{-131.62f,240.32f}){
                    Upright(At(x,z),-1.45f,14.3f,.86f,Limestone,fine?9:5);
                    float north=z>0?253:z;
                    Strip(V(x,15.42f,z),V(x,15.42f,north+3.47f),1.25f,1.34f,Limestone,43);
                }
            }
            Strip(V(-216.6f,16.81f,-73),V(-216.6f,16.81f,205),8.1f,.39f,Limestone,43);
            Strip(V(-233.27f,16.82f,-80),V(-233.27f,16.82f,198),3.81f,.41f,Skin,43);
            if(!fine)return;
            for(int i=0;i<4;i++){
                float z=-72+72*i;
                for(int k=0;k<8;k++){
                    float stop=z+k*.83f;
                    Line(V(-240.97f,16.68f,stop),V(-235.36f,16.68f,stop),.46f,Pearl);
                    Line(V(-231.13f,16.68f,stop),V(-220.73f,16.68f,stop),.46f,Pearl);
                }
            }
            for(int i=0;i<33;i++){
                float z=-68+8.1f*i;
                foreach(float x in new[]{-254.32f,-250.43f,-242.42f,-225.41f})
                    Line(V(x,16.67f,z),V(x,16.67f,z+3.49f),.14f,Pearl);
                if(i%3!=0)continue;
                var p=V(-234.04f,24.27f,z);
                Upright(p,16.8f,p.y,.097f,Silver);
                Strip(p,p+V(3.39f,0,0),.23f,.19f,Silver);
                Strip(p+V(2.23f,-.12f,0),p+V(3.35f,-.12f,0),.32f,.135f,Pearl,42);
            }
        }
        void Garages(){
            // The two parking houses straddle La Plaça. Four open slots in
            // each one contain the alternating return ramps. Leave the lanes
            // at grade open beneath the transfer hall and the lowest slabs.
            for(int side=-1;side<=1;side+=2){
                float z0=side>0?64.3f:-105.2f;
                float z1=side>0?221.45f:55.1f;
                float mid=(z0+z1)*.5f;
                const float west=-461.9f,east=-313.8f;
                var low=V(west,0,z0);var high=V(east,0,z1);
                int tiers=fine?8:2;
                float[] bays={z0,z0+46.1f,z0+64.9f,z0+96.8f,z0+114.55f,z1};
                for(int i=0;i<tiers;i++){
                    float h=fine?5.21f+i*2.85f:i==0?5.21f:25.16f;
                    for(int j=1;j<bays.Length;j++){
                        float z=bays[j-1],zz=bays[j];
                        if((j&1)==1){
                            Strip(V(west,h,(z+zz)*.5f),V(east,h,(z+zz)*.5f),zz-z,.39f,Silver,43);
                        }else{
                            Strip(V(-398.9f,h,(z+zz)*.5f),V(-379.05f,h,(z+zz)*.5f),zz-z,.39f,Skin,43);
                            if(i==tiers-1)continue;
                            for(int s=-1;s<=1;s+=2){
                                float x=s>0?-375.8f:-402.38f;
                                float end=s>0?-317.8f:-458.52f;
                                float d=fine?2.85f:19.95f;
                                if(!fine)continue;
                                var a=V(x,h,z+4.76f);var b=V(end,h+d*.5f,z+4.76f);
                                var c=V(end,h+d*.5f,zz-4.76f);var e=V(x,h+d,zz-4.76f);
                                Strip(a,b,7.19f,.33f,Slate,43);Strip(c,e,7.19f,.33f,Slate,43);
                                Strip(b,c,6.85f,.33f,Silver,43);
                                Strip(a,V(x-s*4.16f,h,a.z),7.2f,.33f,Silver,43);
                                Strip(e,V(x-s*4.16f,e.y,e.z),7.2f,.33f,Silver,43);
                            }
                        }
                    }
                    if(fine)for(int s=-1;s<=1;s+=2){
                        float z=s>0?z1:z0;
                        var a=V(west,h+.9f,z);var b=V(east,h+.9f,z);
                        Strip(a,b,.35f,.72f,0x788e91,41);
                        for(int j=1;j<bays.Length;j+=2){
                            float x=s>0?east:west;
                            Strip(V(x,h+.91f,bays[j-1]),V(x,h+.91f,bays[j]),.28f,.81f,0x778b8a,41);
                        }
                    }
                }
                for(int k=0;k<4;k++){
                    var p=k==0?low:k==1?At(west,z1):k==2?high:At(east,z0);
                    var q=k==0?At(west,z1):k==1?high:k==2?At(east,z0):low;
                    var n=Normal(q-p);
                    if(!fine)Quad(Y(p,5),Y(q,5),Y(q,25.14f),Y(p,25.14f),0x475958,43);
                    int posts=fine?17:5;
                    for(int l=0;l<posts;l++){
                        var u=Vector3.Lerp(p,q,l/(float)posts)-n*.31f;
                        if(side<0 && k==3 && u.x< -449 && u.x> -457)continue;
                        if(k%2==0 && ((u.z>bays[1] && u.z<bays[2]) || (u.z>bays[3] && u.z<bays[4])))continue;
                        Upright(u,-1.51f,25.31f,.49f,Limestone,4);
                    }
                }
                for(int j=1;j<6;j+=2){
                    float depth=bays[j]-bays[j-1];float z=(bays[j]+bays[j-1])*.5f;
                    for(int i=0;i<3;i++){
                        float c=z+depth*(i-1)*.326f;
                        var p=V(west+3,26.54f,c-depth*.14f);var q=V(west+3,27.68f,c+depth*.14f);
                        var span=At(east-west-6,0);
                        Quad(p,q,q+span,p+span,Pearl,40);
                        if(!fine)continue;
                        for(int l=0;l<9;l++){
                            var post=Vector3.Lerp(p,q,.5f)+span*(.03f+l*.117f);
                            Upright(post,25.1f,27.15f,.13f,Silver,5);
                        }
                        Strip(p,q,.42f,.17f,Skin);
                        Strip(p+span,q+span,.42f,.17f,Skin);
                    }
                }
            }
            Strip(V(-519,11.97f,60.52f),V(-297,11.97f,60.52f),6.22f,5.36f,Glaze,18);
            Strip(V(-306.45f,12.12f,-150),V(-306.45f,12.12f,209),8.97f,5.91f,GlassLight,18);
            Strip(V(-304,11.97f,64.49f),V(-212,11.97f,64.49f),108.34f,5.83f,Skin,42);
            for(int i=0;i<6;i++){
                float z=19+i*18;
                Strip(V(-302,12.29f,z),V(-215,12.29f,z),4.87f,.46f,GlassLight,18);
                if(!fine)continue;
                foreach(float x in new[]{-300f,-269.82f,-233.38f,-216.39f}){
                    Upright(At(x,z),-1.31f,6.18f,.51f,Limestone,8);
                }
            }
            for(int i=0;i<8;i++)Upright(At(-306.6f,-146+i*48),-1.23f,6.27f,.69f,Silver,fine?8:4);
        }
        // Four Olympic modules project out of the long raised passenger
        // street. The wider ends of the fingers face the public halls.
        static readonly float[] Fingers={436.94f,1240.05f,674.42f,1240.86f,918.24f,1240.57f,1154.69f,1243.26f};
        static readonly float[] WestStands={376,1290,386,1257,413,1229, 608,1286,622,1255,658,1228,
            844,1290,870,1255,902,1228, 1086,1288,1108,1255,1141,1228};
        void Hall(int[] shell,int[] points,int[] faces,float top){
            Surface(points,faces,top,Skin,40);
            int count=shell.Length/2;
            for(int i=0;i<count;i++){
                var a=Point(shell,i,top);var b=Point(shell,(i+1)%count,top);
                Curtain(a,b,-1.26f,Blue,3.41f,false);
                if(!fine)continue;
                var n=Normal(b-a);
                Strip(a+n*.19f,b+n*.19f,1.27f,.71f,Silver,42);
                var u=Y(a,5.31f)+n*.22f;var v=Y(b,5.31f)+n*.22f;
                Strip(u,v,.63f,.66f,Pearl,42);
                if(a.z<1389 || b.z<1389 || (a-b).sqrMagnitude<400)continue;
                Strip(u+n*2.37f,v+n*2.37f,5.74f,.36f,Skin,42);
                int doors=Math.Max(1,Mathf.RoundToInt((v-u).magnitude/35));
                for(int j=0;j<doors;j++){
                    var p=Vector3.Lerp(u,v,(j+.5f)/doors);
                    var w=(v-u).normalized*2.91f;
                    Strip(Y(p-w,4.04f)+n*.47f,Y(p+w,4.04f)+n*.47f,.98f,4.28f,GlassLight,18);
                    foreach(float f in new[]{-1f,0,1})Upright(p+w*f+n*1.02f,-.96f,4.18f,.096f,Pearl,5);
                    Upright(p+n*4.77f,-.73f,5.14f,.16f,Skin,6);
                }
            }
        }
        void Olympic(){
            Hall(FrontA,HallAPoints,HallAFaces,12.27f);
            Hall(FrontB,HallBPoints,HallBFaces,10.86f);
            Hall(FrontC,HallCPoints,HallCFaces,9.27f);
            // Double skin and four primary columns at the international hall.
            for(int side=-1;side<=1;side+=2){
                float x=438+side*45;
                foreach(float z in new[]{1352f,1404f}){
                    Upright(At(x,z),-.86f,19.17f,.89f,Pearl,fine?12:6);
                    if(!fine)continue;
                    Beam(V(x,14.1f,z),V(x-9.52f,19.16f,z),.36f,Skin,41,5);
                    Beam(V(x,14.1f,z),V(x+9.52f,19.16f,z),.36f,Skin,41,5);
                }
            }
            var ring=Rect(119.86f,82.6f,18.91f,438,1379.62f);
            for(int i=0;i<4;i++){
                var p=ring[i];var q=ring[(i+1)%4];
                Curtain(p,q,12.21f,GlassLight,2.96f,false);
                Strip(p,q,1.57f,.46f,Skin,42);
            }
            Box(121.31f,84.02f,18.79f,19.48f,Pearl,40,438,1379.62f);
            for(int i=0;i<5;i++){
                float x=394+i*22;
                Strip(V(x,19.75f,1344),V(x,19.75f,1415),5.4f,.38f,GlassLight,18);
                if(fine)for(int j=0;j<20;j++)Line(V(x-2.74f,19.82f,1345+j*3.56f),V(x+2.74f,19.82f,1345+j*3.56f),.16f,Pearl);
            }
            // Las Ramblas and the repeated daylight pockets above T2B.
            Strip(V(292,12.64f,1335),V(1292,12.64f,1335),17.58f,3.76f,Blue,18);
            Strip(V(292,13.06f,1335),V(1292,13.06f,1335),18.6f,.76f,Skin,42);
            Strip(V(293,13.36f,1335),V(1291,13.36f,1335),4.14f,.37f,GlassLight,18);
            for(int j=0;j<14;j++){
                float x=516.11f+30.69f*j;
                var a=V(x,11.64f,1349);var b=V(x,11.64f,1410);
                Strip(a,b,11.21f,.8f,Silver,40);
                if(!fine)continue;
                Strip(a+Up*.16f,b+Up*.16f,6.2f,.32f,GlassLight,18);
                for(int i=0;i<9;i++){
                    var k=a+Up*.31f+V(0,0,i*7.6f);
                    Line(k-At(3.41f,0),k+At(3.41f,0),.24f,Pearl);
                }
            }
            for(int i=0;i<4;i++)Finger(i);
        }
        static void EastBay(Vector3 tip,Vector3 right,int j,out Vector3 u,out Vector3 w){
            var e=Vector3.Lerp(tip,right,.24f+j*.151f);
            u=Y(e,9.21f)-V(1.93f,0,-1.11f);
            w=u+V(10.42f,0,-6.15f);
        }
        // The old terminal survey cuts across the bases of the triangular
        // gates. Include the actual curtain wall and occupied east bays.
        // The suspended west galleries still have through routes below.
        public static RoadFloor TwoFloor(Vector2 origin,Vector3 anchor,Vector2[] footprint,int[] indices){
            int n=footprint.Length,k=indices.Length;
            var points=new Vector2[n+4*(3+3*4)];
            var roof=new int[k+4*(3+3*6)];
            Array.Copy(footprint,points,n);
            Array.Copy(indices,roof,k);
            Vector2 Project(Vector3 p){
                var a=anchor+Rotate(p-At(710,1378),Spin);
                return new Vector2(a.x,a.z);
            }
            for(int i=0;i<Fingers.Length;i+=2){
                float x=Fingers[i];
                var tip=At(x,Fingers[i+1]);
                var right=At(x+48.43f,1326.49f);
                roof[k++]=n;points[n++]=Project(tip);
                roof[k++]=n;points[n++]=Project(At(x-49.31f,1326.49f));
                roof[k++]=n;points[n++]=Project(right);
                for(int j=0;j<3;j++){
                    EastBay(tip,right,j,out var u,out var w);
                    var d=Normal(w-u)*3.58f;
                    roof[k++]=n;roof[k++]=n+1;roof[k++]=n+2;
                    roof[k++]=n;roof[k++]=n+2;roof[k++]=n+3;
                    points[n++]=Project(u-d);points[n++]=Project(u+d);
                    points[n++]=Project(w+d);points[n++]=Project(w-d);
                }
            }
            return new RoadFloor(origin,points,roof);
        }
        void Finger(int i){
            float x=Fingers[i*2],z=Fingers[i*2+1];
            var tip=V(x,11.44f,z);
            var left=V(x-49.31f,11.44f,1326.49f);var right=V(x+48.43f,11.44f,1326.49f);
            var mid=V(x,12.4f,1298);
            var points=new[]{tip,left,right};
            for(int j=0;j<3;j++){
                var p=points[j];var q=points[(j+1)%3];
                m.Tri(World(mid),World(p),World(q),Skin,40);
                if(j==1)continue;
                var n=Normal(q-p);
                Curtain(p,q,-1.64f,0x314866,3.6f,false);
                Strip(p,q,1.67f,.72f,Silver,42);
                Strip(Y(p,5.78f),Y(q,5.78f),1.11f,.48f,Pearl,42);
                if(!fine)continue;
                for(int k=0;k<18;k++){
                    var a=Vector3.Lerp(p,q,k/18f)+n*.14f;
                    var b=Vector3.Lerp(p,q,(k+1)/18f)+n*.14f;
                    var apex=Y((a+b)*.5f,6.08f);
                    Beam(apex,Y(a,7.37f),.067f,0x779199,41,4);
                    Beam(apex,Y(b,7.37f),.067f,0x779199,41,4);
                    Beam(Y(a,7.37f),Y(b,7.37f),.078f,0x779199,41,4);
                }
            }
            var tri=new[]{V(x,12.21f,z+11),V(x-37.72f,12.21f,1320),V(x+37.72f,12.21f,1320)};
            foreach(var p in tri)Upright(p,10.03f,12.8f,.31f,Skin);
            for(int j=0;j<3;j++){
                var p=tri[j];var q=tri[(j+1)%3];
                Strip(p+Up*.4f,q+Up*.4f,2.57f,1.05f,GlassLight,18);
                if(!fine)continue;
                var n=Normal(p-q)*1.46f;
                for(int k=0;k<15;k++){
                    var y=Vector3.Lerp(p,q,k/15f)+Up*.47f;
                    Line(y-n,y+n,.177f,Skin);
                }
            }
            for(int j=0;j<3;j++){
                var v=Vector3.Lerp(tip,left,.89f-j*.305f);
                var p=Y(v,8.78f)-V(6.87f,0,3.94f);
                Strip(Y(v,8.71f)+V(1.32f,0,1.18f),p,7.79f,3.72f,Blue,18);
                Strip(Y(v,9)+V(1.32f,0,1.18f),Y(p,9),8.31f,.52f,Skin,42);
                int k=i*6+j*2;
                Sleeve(Y(p,0),At(WestStands[k],WestStands[k+1]),8.61f,6.44f);
                EastBay(tip,right,j,out var u,out var w);
                Strip(u,w,7.16f,8.64f,Blue,18);
                Strip(u+Up*.24f,w+Up*.24f,7.89f,.61f,Silver,42);
                Strip(Y(u,5.61f),Y(w,5.61f),7.56f,.39f,Pearl,42);
                if(!fine)continue;
                Strip(Y(w,4.14f),Y(w,4.14f)+V(1.77f,0,-1.08f),4.17f,.37f,Skin);
                var hinge=w+V(.09f,0,-.05f);
                var lateral=Normal(w-u);
                Strip(Y(hinge,3.85f)-lateral*1.66f,Y(hinge,3.85f)+lateral*1.66f,.2f,4.21f,Graphite);
            }
        }
        // The corporate terminal has a recessed two-storey frontage with
        // seven suspension points on a continuous graphite entrance canopy.
        void Executive(){
            const float x0=-31.05f,x1=32.06f,z0=-18.02f,z1=17.78f;
            var a=V(x0,11.36f,z1);var b=V(x1,11.36f,z1);
            var c=V(x1,11.36f,z0);var d=V(x0,11.36f,z0);
            Curtain(a,b,-1.33f,0x375066,2.09f,false);
            Curtain(c,d,-1.33f,GlassLight,3.03f,false);
            Quad(Y(b,-1.37f),Y(c,-1.37f),c,b,Limestone,43);
            Quad(Y(d,-1.37f),Y(a,-1.37f),a,d,Limestone,43);
            Quad(a,b,c,d,Silver,40);
            for(int s=-1;s<=1;s+=2){
                Box(11.41f,1.94f,-1.68f,11.43f,Pearl,42,.51f+s*25.79f,17.16f);
                Box(1.83f,35.96f,10.9f,11.75f,Skin,42,.51f+s*30.89f,-.06f);
            }
            Box(63.82f,1.36f,11.3f,11.85f,Limestone,42,.51f,17.69f);
            Box(58.47f,17.59f,11.35f,14.51f,GlassLight,18,2.76f,-2.1f);
            Box(58.97f,18.21f,14.49f,14.93f,Skin,40,2.76f,-2.1f);
            Box(63.59f,5.8f,5.02f,5.38f,Graphite,41,.51f,20.31f);
            Box(63.75f,.24f,4.95f,5.21f,Pearl,42,.51f,23.16f);
            for(int i=0;i<7;i++){
                float x=-27.72f+i*9.42f;
                Beam(V(x,11.48f,18.22f),V(x,5.16f,23.13f),.083f,Silver,41,6);
            }
            for(int row=0;row<2;row++){
                float z=row==0?27.1f:40.2f,length=row==0?44.33f:53.17f;
                float depth=row==0?4.43f:12.1f,centre=row==0?6.38f:5.17f;
                var p=V(centre-length*.5f,3.62f,z);
                Strip(p,p+Vector3.right*length,depth,.24f,Silver,42);
                for(int i=0;i<7;i++){
                    var post=p+Vector3.right*(length*(.04f+i*.152f));
                    Upright(post,-1.37f,3.53f,.087f,Skin);
                    if(!fine)continue;
                    for(int s=-1;s<=1;s+=2)
                        Beam(post-Up*.96f,post+V(0,-.13f,s*depth*.43f),.064f,Skin,41,5);
                }
            }
            if(!fine)return;
            for(int i=0;i<18;i++){
                float x=-24.82f+i*3.2f;
                Box(.08f,.12f,11.32f,14.59f,Silver,41,x,6.73f);
                var start=V(x,.07f,25.13f);
                Line(start,start+V(0,0,4.18f),.084f,Pearl);
                for(int k=0;k<2;k++){
                    var f=V(x+k*.85f,-.48f,18.71f);
                    Beam(f,f+Up*1.46f,.048f,Silver,41,5);
                }
                Beam(V(x,.95f,18.71f),V(x+.85f,.95f,18.71f),.049f,Silver,41,5);
            }
            for(int i=0;i<4;i++){
                float x=-13.7f+i*8.9f;
                Box(4.43f,.71f,-.56f,4.03f,Black,41,x,18.08f);
                Box(4.18f,.31f,-.48f,3.58f,GlassLight,18,x,18.54f);
                Box(.14f,.13f,-.47f,3.61f,Silver,41,x,18.72f);
                Box(4.19f,.13f,1.36f,1.44f,Pearl,42,x,18.72f);
            }
            for(int j=0;j<2;j++)for(int i=0;i<12;i++){
                float x=-28.12f+i*4.98f;
                float h=1.37f+5.55f*j;
                Box(3.66f,.25f,h,h+3.96f,0x365361,18,x,-18.28f);
                Box(4.11f,1.06f,h+3.83f,h+4.05f,Pearl,42,x,-18.54f);
            }
        }
        static readonly int[] MainApronPoints={
            303, 83, 93, -189, 182, -16, 1099, -505, 426, 175, 598, 232, 834, 248, 6649, 596, 6419, 551, 6472,
            586, 7177, 399, 7107, 591, 7226, 490, 7186, 577, 7221, 532, 6089, -528, 6324, -487, 6263, -526, 3988,
            251, 1333, -521, 1013, -2493, 1058, -2410, 1046, -2464, 965, -2501, -4702, -2436, -4564, -2558, -4666,
            -2506, -4622, -2546, -4702, -2025, 1704, 248, 6292, 441, 5923, 323, 5503, 255, 90, -1819, -692, -2553,
            -113, -2028, -501, -2497, 1055, -1633, 1070, -790, 7240, 1807, 7310, 1765, 7347, 1696, 7233, 686,
            7346, 802, 7313, 736, 6523, 678, 6325, 825, 6451, 696, 6375, 768, 1002, 1096, 1143, 1028, 1051, 1046,
            982, 1159, 1089, 1729, 989, 1629, 1021, 1683, 1205, 1779, 5364, 1032, 5662, 1009, 1299, 1800, 5977,
            939, -5044, 3217, -5235, 3728, -313, 3729, 1074, 3501, 499, 3716, 913, 3708, 999, 3682, 1054, 3613,
            101, 3226, 1069, 1989, 97, 1728, 939, 1718, 1048, 1893, 1024, 1820, -5237, 3433
        };
        static readonly int[] MainApronFaces={
            0, 1, 2, 3, 0, 4, 3, 5, 6, 7, 8, 9, 10, 7, 11, 12, 13, 14, 11, 12, 10, 15, 16, 17, 18, 15, 19, 20, 21,
            22, 21, 20, 23, 24, 25, 26, 25, 27, 26, 25, 24, 28, 0, 3, 1, 19, 6, 29, 7, 30, 8, 13, 12, 11, 31, 15,
            32, 33, 21, 23, 25, 28, 34, 34, 28, 35, 19, 29, 18, 16, 7, 10, 6, 19, 3, 35, 23, 36, 34, 35, 36, 15,
            18, 32, 7, 16, 30, 33, 23, 35, 21, 33, 37, 30, 16, 31, 37, 33, 38, 15, 31, 16, 1, 38, 33, 5, 3, 4, 38,
            1, 3, 39, 40, 41, 42, 43, 44, 41, 45, 46, 45, 47, 48, 49, 50, 51, 50, 49, 52, 53, 54, 55, 54, 53, 56,
            41, 46, 39, 45, 41, 43, 46, 45, 48, 54, 50, 52, 50, 54, 56, 57, 39, 58, 45, 43, 42, 59, 50, 56, 39,
            46, 60, 50, 59, 57, 39, 60, 58, 39, 57, 59, 61, 62, 63, 64, 65, 66, 66, 67, 68, 69, 70, 71, 72, 73,
            74, 70, 72, 71, 62, 61, 75, 69, 63, 65, 64, 66, 68, 72, 70, 73, 61, 63, 69, 70, 69, 64, 65, 64, 69
        };
        static readonly int[] OlympicApronPoints={
            8398, 12979, 8583, 13082, 9006, 12389, 10081, 12559, 9688, 13077, 10047, 13069, 10290, 12914, 9268,
            12262, 10076, 11798, 8200, 11798, 8196, 12407, 7938, 12943, 8158, 13047, 9415, 12652, 9359, 12305,
            9161, 12272, 3480, 12134, 4153, 12621, 4171, 12589, 5279, 12640, 4590, 12621, 4652, 12719, 4748,
            12887, 4852, 13020, 4921, 13078, 5223, 13076, 5456, 12915, 4378, 12226, 5277, 11785, 3469, 11797,
            3677, 13121, 3249, 12713, 3259, 12945, 4000, 12886, 3865, 13120, 4019, 12853, 4669, 12746, 4732,
            12857, 4579, 12597, 7672, 12478, 7319, 13082, 7677, 13084, 6791, 12303, 7671, 11788, 5803, 11784,
            5972, 12958, 5558, 12920, 5849, 13016, 6161, 13123, 6505, 12547, 6917, 12298, 5817, 12231, 11688,
            12291, 12136, 13069, 12280, 13001, 12470, 12499, 12503, 13057, 12719, 12926, 11519, 12277, 12465,
            11792, 10601, 11799, 10602, 12368, 10374, 12920, 10712, 13042, 10717, 13128, 10988, 13128, 2970,
            12668, 3069, 12544, 3009, 12209, 2423, 13076, 2446, 11919, 1580, 12368, 1983, 13806, 975, 13526, 1845,
            13976, 979, 13979, 2011, 13756, 1146, 12978, 2245, 13361, 2276, 13305, 2923, 12807, 2818, 13078, 2927,
            13072, 2982, 12767, 2756, 13071
        };
        static readonly int[] OlympicApronFaces={
            0, 1, 2, 3, 4, 5, 3, 5, 6, 7, 8, 9, 10, 11, 12, 10, 0, 2, 4, 3, 13, 0, 10, 12, 13, 3, 14, 9, 10, 2, 8,
            14, 3, 9, 2, 15, 14, 8, 7, 9, 15, 7, 16, 17, 18, 19, 20, 21, 19, 22, 23, 19, 24, 25, 25, 26, 19, 27,
            28, 29, 30, 31, 32, 33, 30, 34, 17, 16, 35, 16, 18, 27, 19, 21, 36, 22, 19, 37, 24, 19, 23, 30, 33,
            31, 16, 27, 29, 20, 19, 38, 37, 19, 36, 35, 31, 33, 28, 38, 19, 31, 35, 16, 38, 28, 27, 39, 40, 41,
            41, 11, 39, 42, 43, 44, 45, 46, 47, 45, 48, 49, 40, 39, 50, 46, 45, 51, 51, 45, 49, 43, 50, 39, 42,
            51, 49, 43, 42, 50, 51, 42, 44, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 63, 64, 65, 56, 55,
            54, 65, 61, 63, 61, 65, 58, 54, 55, 52, 61, 58, 60, 59, 52, 55, 59, 58, 52, 66, 67, 68, 69, 70, 71,
            72, 73, 74, 73, 75, 74, 73, 72, 76, 77, 78, 79, 80, 81, 82, 80, 83, 66, 70, 66, 68, 73, 76, 77, 77,
            76, 78, 81, 80, 84, 69, 66, 70, 77, 79, 71, 69, 84, 80, 71, 79, 69, 66, 69, 80
        };
        static readonly int[] FrontA={
            3225, 13214, 2890, 13209, 2818, 13078, 2756, 13071, 2683, 13210, 2483, 13213, 2426, 13305, 2276,
            13305, 2245, 13361, 2313, 13484, 2151, 13759, 2011, 13756, 1983, 13806, 2051, 13931, 1965, 14099,
            2702, 14098, 2817, 13897, 3002, 13899, 3001, 14063, 3245, 14050, 3245, 14125, 3338, 14121, 3343,
            14197, 3737, 14192, 3739, 14221, 5034, 14216, 5007, 13263, 3202, 13256
        };
        static readonly int[] HallAPoints={
            2683, 13210, 2818, 13078, 2756, 13071, 2483, 13213, 2426, 13305, 2313, 13484, 2276, 13305, 2245,
            13361, 2151, 13759, 2011, 13756, 1983, 13806, 2051, 13931, 1965, 14099, 2702, 14098, 3002, 13899,
            3001, 14063, 3245, 14050, 3245, 14125, 3338, 14121, 3343, 14197, 3737, 14192, 3739, 14221, 5034,
            14216, 5007, 13263, 3202, 13256, 3225, 13214, 2890, 13209, 2817, 13897
        };
        static readonly int[] HallAFaces={
            0, 1, 2, 0, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 16, 17, 18, 18, 19, 20, 20, 21, 22, 20,
            23, 24, 24, 25, 26, 1, 0, 26, 6, 5, 4, 8, 10, 11, 8, 13, 27, 16, 18, 20, 23, 20, 22, 27, 26, 0, 27, 4,
            5, 13, 8, 11, 24, 16, 20, 14, 24, 26, 27, 5, 8, 24, 14, 16, 4, 27, 0, 26, 27, 14
        };
        static readonly int[] FrontB={
            5211, 14164, 6623, 14172, 9348, 14162, 9354, 13659, 9433, 13660, 9434, 13738, 9703, 13744, 9708,
            13501, 9359, 13494, 9362, 13451, 9766, 13456, 9765, 13607, 9848, 13607, 9842, 13263, 5007, 13263,
            5034, 14171
        };
        static readonly int[] HallBPoints={
            9354, 13659, 6623, 14172, 9348, 14162, 9433, 13660, 9434, 13738, 9703, 13744, 9708, 13501, 9359,
            13494, 9766, 13456, 9765, 13607, 9848, 13607, 5211, 14164, 5007, 13263, 5034, 14171, 9842, 13263,
            9362, 13451
        };
        static readonly int[] HallBFaces={
            0, 1, 2, 3, 4, 5, 3, 6, 7, 8, 9, 10, 11, 12, 13, 7, 1, 0, 6, 3, 5, 8, 10, 14, 1, 12, 11, 0, 3, 7, 15,
            8, 14, 15, 1, 7, 12, 15, 14, 12, 1, 15
        };
        static readonly int[] FrontC={
            9876, 13458, 9875, 13634, 9844, 13650, 9834, 13676, 9850, 13709, 9879, 13723, 9873, 13896, 11198,
            13896, 11199, 13724, 11220, 13707, 11226, 13682, 11225, 13658, 11202, 13639, 11195, 13452, 11254,
            13450, 11344, 13481, 11429, 13496, 11548, 13501, 11640, 13496, 11832, 13453, 12184, 13453, 12192,
            13542, 12166, 13546, 12158, 14212, 12445, 14211, 12442, 13541, 12416, 13538, 12420, 13453, 12592,
            13453, 12602, 14160, 12904, 14158, 12890, 13459, 12928, 13462, 12931, 13263, 9842, 13263, 9848, 13459
        };
        static readonly int[] HallCPoints={
            9850, 13709, 9844, 13650, 9834, 13676, 9875, 13634, 9879, 13723, 9873, 13896, 11198, 13896, 11199,
            13724, 11220, 13707, 11226, 13682, 11225, 13658, 11202, 13639, 11254, 13450, 11344, 13481, 11429,
            13496, 11548, 13501, 11640, 13496, 12192, 13542, 12166, 13546, 12158, 14212, 12416, 13538, 12445,
            14211, 12442, 13541, 12890, 13459, 12602, 14160, 12904, 14158, 12928, 13462, 12931, 13263, 9876,
            13458, 9842, 13263, 9848, 13459, 12592, 13453, 11195, 13452, 11832, 13453, 12184, 13453, 12420, 13453
        };
        static readonly int[] HallCFaces={
            0, 1, 2, 3, 0, 4, 4, 5, 6, 7, 8, 9, 9, 10, 11, 12, 13, 14, 12, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24,
            25, 23, 26, 27, 28, 29, 30, 1, 0, 3, 4, 6, 7, 7, 9, 11, 15, 12, 14, 21, 17, 19, 24, 23, 31, 32, 29,
            28, 11, 3, 4, 4, 7, 11, 12, 16, 33, 21, 20, 17, 31, 23, 27, 32, 3, 11, 27, 33, 34, 35, 17, 20, 35, 31,
            27, 3, 32, 28, 17, 35, 34, 12, 29, 32, 27, 34, 35, 29, 12, 27, 33, 27, 12
        };
        static readonly int[] OnePaths={
            2, -3172, 3724, -3172, 3238, 2, -3750, 3724, -3747, 3256, 2, -4336, 3724, -4337, 3242, 2, -4926, 3724,
            -4928, 3246, 2, -1827, 3725, -1823, 3260, 2, -2404, 3725, -2409, 3244, 2, 1297, 1796, 1292, 1229, 2,
            1827, 1797, 1812, 1176, 2, 2352, 1797, 2337, 1160, 2, 2808, 1798, 2792, 1162, 2, 1065, 2038, 364,
            2035, 2, 1066, 2175, 175, 2266, 2, 1068, 2762, 272, 2329, 2, 6030, -523, 5999, 26, 2, 1081, -642, 457,
            -131, 2, 925, -1012, 277, -971, 2, 1060, -1119, 212, -1123, 2, 1054, -1449, 336, -1360, 2, 761, -2270,
            361, -1753, 2, 4995, -522, 4997, -33, 2, 5460, -523, 5463, -32, 2, 4535, -521, 4537, -29, 2, 3963,
            -521, 3967, -32, 2, 3525, -520, 3526, -32, 2, 3067, -519, 3069, -34, 2, 2597, -519, 2600, -38, 2,
            2091, -518, 2093, -34, 2, 1534, -517, 1538, 1, 2, -658, 3725, -655, 3273, 2, -1230, 3725, -1224, 3277,
            2, 1069, 3014, 387, 3017, 2, 1070, 3436, 162, 3176, 2, 923, 3700, 53, 3230, 2, 3276, 1798, 3261, 1187,
            2, 3739, 1799, 3725, 1182, 2, 4354, 1799, 4340, 1183, 2, 4828, 1800, 4813, 1192, 2, 5291, 1800, 5276,
            1187, 2, 5875, 1801, 5634, 1337, 2, 6714, 1802, 6095, 1241, 2, 6380, 1261, 7343, 1607, 2, 6345, 1801,
            6082, 1308, 2, 6372, 314, 7028, 250, 2, 6781, 832, 7342, 1289
        };
        static readonly int[] TwoPaths={
            4, 979, 13537, 1048, 13560, 1243, 13565, 1775, 13547, 2, 1050, 13298, 1773, 13448, 3, 1188, 12925,
            1217, 12939, 1842, 13069, 4, 1519, 13718, 1150, 13822, 1024, 13834, 982, 13826, 2, 6956, 11791, 7134,
            12267, 3, 12576, 12689, 12491, 12760, 12098, 12994, 3, 12065, 12622, 12120, 12544, 12461, 11928, 2,
            6216, 11789, 6621, 12264, 2, 5822, 12231, 6211, 12539, 4, 5662, 12656, 5688, 12685, 5796, 12762, 6071,
            12865, 2, 1509, 12475, 2211, 12963, 2, 2772, 12092, 2876, 12691, 2, 1941, 12186, 2568, 12658, 2, 2047,
            12130, 2836, 12642, 3, 5273, 12002, 4974, 12523, 4940, 12575, 2, 4823, 11792, 4982, 12554, 2, 4654,
            11793, 4654, 12293, 2, 3745, 11799, 4113, 12233, 2, 3549, 11801, 3926, 12538, 2, 3439, 12248, 3831,
            12560, 4, 3754, 12920, 3365, 12757, 3311, 12719, 3268, 12676, 3, 5335, 12735, 5314, 12755, 4991,
            12973, 2, 1336, 12717, 2138, 13023, 2, 7667, 12065, 7347, 12546, 3, 7217, 11791, 7231, 11831, 7373,
            12560, 2, 11724, 11799, 11889, 12270, 2, 11950, 11798, 12156, 12699, 4, 10174, 12725, 10136, 12763,
            9991, 12854, 9803, 12954, 4, 10848, 12880, 10706, 12813, 10580, 12746, 10482, 12668, 2, 10606, 12137,
            11072, 12524, 2, 11083, 11802, 11101, 11854, 2, 11060, 11802, 11395, 12234, 2, 10073, 11949, 9761,
            12565, 2, 9264, 11802, 9524, 12260, 3, 8713, 11885, 8679, 11823, 8674, 11802, 2, 8643, 11802, 9010,
            12236, 2, 8202, 12141, 8678, 12539, 4, 8071, 12676, 8100, 12703, 8198, 12776, 8420, 12888, 4, 7431,
            12951, 7704, 12789, 7769, 12734, 7797, 12705
        };
        static readonly int[] Outer0={
            -4531, 3213, -4531, 2938, -4087, 2938, -4087, 3148, -4136, 3136, -4159, 3162, -4147, 3195, -4087,
            3192, -4087, 3215, -3992, 3215, -3991, 2938, -3459, 2937, -3458, 3150, -3510, 3140, -3531, 3165,
            -3519, 3198, -3458, 3194, -3459, 3214, -3363, 3213, -3363, 2938, -2920, 2936, -2920, 3146, -2970,
            3135, -2991, 3176, -2970, 3200, -2919, 3190, -2920, 3216, -2824, 3216, -2824, 2937, -2110, 2935,
            -2110, 3148, -2160, 3137, -2181, 3177, -2160, 3201, -2109, 3192, -2110, 3216, -2014, 3215, -2014,
            2936, -1569, 2935, -1570, 3149, -1618, 3139, -1640, 3178, -1619, 3203, -1569, 3193, -1569, 3216,
            -1473, 3216, -1474, 2935, -940, 2935, -940, 3148, -989, 3137, -1011, 3177, -989, 3201, -940, 3192,
            -940, 3215, -844, 3215, -845, 2934, -398, 2934, -397, 3148, -450, 3137, -471, 3176, -450, 3201, -397,
            3192, -398, 3217, -301, 3216, -302, 2934, -277, 2933, -276, 2909, 20, 2908, 10, 2950, 43, 2977, 75,
            2955, 67, 2908, 87, 2908, 87, 2809, -276, 2810, -276, 2708, -240, 2708, -240, 2634, 89, 2634, 89,
            2535, 67, 2535, 77, 2498, 53, 2466, 13, 2481, 20, 2535, -240, 2535, -241, 2005, 85, 2004, 85, 1905,
            64, 1905, 74, 1866, 50, 1833, 11, 1847, 17, 1905, -241, 1906, -241, 1643, -213, 1530, -61, 1262, 111,
            1086, 317, 958, 547, 881, 718, 855, 1517, 853, 1517, 1104, 1467, 1093, 1446, 1133, 1466, 1157, 1517,
            1148, 1517, 1170, 1568, 1170, 1608, 1165, 1608, 1078, 1568, 1077, 1568, 853, 2012, 854, 2012, 1103,
            1962, 1092, 1941, 1133, 1962, 1157, 2013, 1147, 2013, 1169, 2063, 1169, 2104, 1164, 2104, 1077, 2064,
            1077, 2063, 854, 2595, 854, 2596, 1103, 2545, 1092, 2524, 1133, 2545, 1157, 2595, 1147, 2595, 1169,
            2647, 1169, 2687, 1165, 2686, 1077, 2647, 1078, 2646, 854, 3047, 854, 3048, 1102, 2997, 1092, 2976,
            1132, 2997, 1156, 3048, 1147, 3048, 1169, 3099, 1168, 3139, 1163, 3139, 1076, 3099, 1077, 3099, 854,
            3498, 854, 3499, 1104, 3447, 1093, 3426, 1132, 3448, 1156, 3498, 1147, 3498, 1170, 3549, 1169, 3589,
            1165, 3590, 1077, 3549, 1077, 3549, 854, 3950, 855, 3951, 1100, 3900, 1090, 3878, 1115, 3890, 1148,
            3951, 1143, 3950, 1167, 4041, 1162, 4041, 1074, 4002, 1074, 4001, 854, 4574, 855, 4574, 1100, 4523,
            1090, 4502, 1130, 4524, 1154, 4574, 1144, 4575, 1167, 4625, 1167, 4666, 1161, 4666, 1075, 4625, 1074,
            4625, 855, 5026, 854, 5026, 1101, 4975, 1091, 4954, 1131, 4975, 1155, 5026, 1146, 5026, 1168, 5077,
            1167, 5117, 1162, 5117, 1076, 5077, 1076, 5077, 855, 5471, 852, 5488, 1093, 5440, 1086, 5419, 1126,
            5452, 1152, 5490, 1137, 5492, 1158, 5580, 1152, 5574, 1061, 5537, 1063, 5523, 850, 5787, 816, 5836,
            1048, 5776, 1060, 5772, 1085, 5805, 1111, 5936, 1092, 5917, 1006, 5879, 1015, 5835, 805, 6106, 730,
            6194, 1018, 6309, 960, 6308, 930, 6278, 912, 6235, 935, 6150, 713, 6295, 650, 6102, 573, 6177, 359,
            6202, 367, 6232, 280, 6161, 249, 6153, 271, 6108, 245, 6078, 262, 6086, 306, 6138, 313, 6054, 558,
            5620, 456, 5648, 195, 5703, 209, 5724, 178, 5700, 145, 5653, 150, 5656, 129, 5559, 120, 5550, 210,
            5595, 214, 5570, 451, 5214, 442, 5213, 181, 5265, 190, 5286, 159, 5262, 126, 5213, 137, 5212, 114,
            5120, 117, 5119, 204, 5162, 203, 5162, 443, 4762, 443, 4762, 183, 4813, 193, 4834, 161, 4810, 128,
            4761, 140, 4761, 117, 4668, 118, 4668, 207, 4710, 206, 4710, 442, 4311, 443, 4310, 185, 4362, 193,
            4382, 162, 4359, 130, 4310, 141, 4311, 118, 4217, 120, 4217, 207, 4259, 207, 4260, 442, 3726, 443,
            3725, 181, 3777, 191, 3798, 159, 3774, 126, 3725, 138, 3725, 114, 3632, 116, 3632, 204, 3674, 204,
            3674, 443, 3274, 443, 3274, 180, 3325, 189, 3346, 158, 3323, 125, 3274, 137, 3274, 113, 3181, 115,
            3181, 202, 3223, 203, 3224, 443, 2825, 444, 2825, 179, 2876, 187, 2897, 156, 2873, 124, 2825, 135,
            2825, 111, 2732, 114, 2731, 201, 2774, 201, 2773, 443, 2330, 443, 2330, 180, 2382, 190, 2402, 158,
            2378, 125, 2330, 136, 2330, 113, 2237, 115, 2237, 203, 2279, 203, 2279, 443, 1835, 443, 1835, 181,
            1887, 190, 1908, 159, 1884, 125, 1836, 138, 1836, 113, 1742, 116, 1742, 203, 1784, 203, 1785, 443,
            1341, 443, 1340, 183, 1392, 193, 1412, 161, 1388, 128, 1340, 140, 1340, 116, 1247, 118, 1247, 206,
            1289, 206, 1290, 444, 657, 436, 536, 415, 373, 365, 166, 256, 63, 175, -158, -109, -243, -320, -243,
            -613, 77, -614, 77, -713, 57, -713, 64, -764, 33, -783, 0, -755, 11, -713, -244, -712, -245, -1336, 8,
            -1336, 3, -1283, 45, -1269, 66, -1301, 54, -1336, 75, -1336, 75, -1436, -245, -1435, -245, -1491,
            -288, -1491, -288, -1607, 77, -1607, 77, -1706, 54, -1706, 64, -1739, 40, -1772, 1, -1758, 8, -1706,
            -288, -1705, -288, -1727, -4665, -1722, -4664, -1474, -1318, -1478, -1317, -774, -1394, -777, -1403,
            -743, -2127, -775, -2134, 654, -2119, 2078, -1388, 2054, -1383, 2087, -1314, 2084, -1314, 2686, -4650,
            2690, -4650, 2939, -4586, 2938, -4586, 3147, -4643, 3141, -4650, 3186
        };
        static readonly int[] Outer1={
            2703, 14098, 2818, 13897, 3003, 13899, 3002, 14062, 3246, 14050, 3246, 14125, 3339, 14121, 3344,
            14196, 3738, 14192, 3739, 14221, 5035, 14216, 5034, 14171, 5211, 14164, 9347, 14162, 9353, 13659,
            9432, 13661, 9433, 13738, 9703, 13745, 9708, 13501, 9359, 13494, 9362, 13451, 9766, 13457, 9765,
            13607, 9847, 13607, 9848, 13460, 9876, 13458, 9875, 13633, 9834, 13676, 9878, 13723, 9873, 13896,
            11197, 13896, 11199, 13724, 11226, 13682, 11202, 13639, 11195, 13452, 11548, 13501, 11831, 13453,
            12183, 13453, 12191, 13542, 12165, 13546, 12157, 14213, 12445, 14212, 12442, 13541, 12415, 13538,
            12419, 13453, 12591, 13453, 12601, 14160, 12902, 14158, 12889, 13460, 12928, 13462, 12930, 13248,
            12030, 13252, 11861, 12964, 11915, 12883, 11897, 12852, 11800, 12853, 11789, 12828, 11834, 12757,
            11821, 12729, 11721, 12720, 11707, 12697, 11755, 12619, 11742, 12590, 11640, 12592, 11547, 12433,
            11449, 12586, 11350, 12582, 11332, 12612, 11377, 12708, 11295, 12847, 11196, 12846, 11175, 12882,
            11230, 12967, 11145, 13113, 11044, 13106, 11028, 13133, 11074, 13226, 11058, 13254, 9596, 13244, 9443,
            12981, 9509, 12869, 9497, 12848, 9433, 12845, 9420, 12817, 9461, 12734, 9448, 12706, 9358, 12714,
            9347, 12688, 9384, 12612, 9372, 12586, 9291, 12587, 9182, 12406, 9075, 12587, 8960, 12583, 8942,
            12615, 8999, 12705, 8915, 12849, 8806, 12846, 8789, 12876, 8844, 12970, 8760, 13115, 8656, 13106,
            8645, 13124, 8701, 13238, 8686, 13261, 7240, 13257, 7068, 12978, 7122, 12880, 7107, 12853, 7002,
            12856, 6991, 12842, 7048, 12739, 7037, 12722, 6927, 12728, 6913, 12704, 6967, 12621, 6955, 12594,
            6846, 12595, 6744, 12409, 6645, 12592, 6545, 12588, 6527, 12617, 6576, 12708, 6489, 12859, 6389,
            12852, 6372, 12884, 6429, 12972, 6346, 13125, 6237, 13112, 6221, 13141, 6277, 13232, 6259, 13263,
            4863, 13242, 4700, 12967, 4748, 12887, 4732, 12856, 4637, 12855, 4622, 12826, 4670, 12745, 4652,
            12718, 4551, 12728, 4539, 12702, 4591, 12621, 4580, 12596, 4475, 12585, 4369, 12400, 4264, 12588,
            4172, 12589, 4153, 12620, 4200, 12705, 4114, 12843, 4020, 12853, 4001, 12886, 4044, 12973, 3965,
            13106, 3866, 13120, 3839, 13149, 3893, 13244, 3873, 13258, 3203, 13256, 3226, 13214, 2891, 13210,
            2819, 13078, 2756, 13071, 2683, 13210, 2484, 13213, 2427, 13305, 2277, 13305, 2247, 13361, 2314,
            13484, 2152, 13758, 2012, 13755, 1984, 13806, 2053, 13930, 1966, 14098
        };
        static Vector3 Point(int[] points,int i,float y)=>V(points[i*2]*.1f,y,points[i*2+1]*.1f);
        void Surface(int[] points,int[] faces,float height,int color,int kind){
            for(int k=0;k<faces.Length;k+=3)
                m.Tri(World(Point(points,faces[k],height)),World(Point(points,faces[k+1],height)),
                    World(Point(points,faces[k+2],height)),color,kind);
        }
        void Paving(bool two){
            Surface(two?OlympicApronPoints:MainApronPoints,two?OlympicApronFaces:MainApronFaces,-.012f,0x9da19d,43);
            if(!fine)return;
            var lines=two?TwoPaths:OnePaths;
            int i=0;
            while(i<lines.Length){
                int last=lines[i++]-1;
                var a=V(lines[i++]*.1f,.026f,lines[i++]*.1f);
                for(int j=0;j<last;j++){
                    var b=V(lines[i++]*.1f,.026f,lines[i++]*.1f);
                    var axis=Y(b-a,0).normalized;
                    Line(a,b,.46f,0x515356,43);
                    Line(a+Up*.013f,b+Up*.013f,.235f,Gilt,42);
                    if(j==last-1 && (a-b).sqrMagnitude>65){
                        var n=Normal(axis);
                        for(int k=0;k<3;k++){
                            var t=b-axis*(1.18f+k*2.9f)+Up*.024f;
                            Line(t-n*1.83f,t+n*1.83f,.224f,Gilt,42);
                        }
                    }
                    a=b;
                }
            }
        }
        static bool Inside(int[] ring,float x,float z){
            bool inside=false;int prev=ring.Length-2;
            for(int i=0;i<ring.Length;i+=2){
                float zi=ring[i+1]*.1f,zj=ring[prev+1]*.1f;
                if((zi>z)!=(zj>z) && x<ring[i]*.1f+(ring[prev]-ring[i])*.1f*(z-zi)/(zj-zi))inside=!inside;
                prev=i;
            }
            return inside;
        }
        public static bool Covers(float east,float north){
            float x=east*East+north*North-108,z=north*East-east*North+65;
            if(x< -525 || x>1801 || z< -235 || z>1624)return false;
            if(z>1050){
                if(x>1731 && x<1800 && z>=1555 && z<1624)return true;
                return x>191 && x<1298 && z>1235 && z<1426 && Inside(Outer1,x,z);
            }
            if(x>1700 && x<1800)return (x-1752.5f)*(x-1752.5f)+(z-14.6f)*(z-14.6f)<37*37;
            if(x>635 || z>332)return false;
            if(x>=-465 && x<=-311 && z>=-107 && z<=224)return true;
            if(x>=-521 && x<=-297 && z>=54 && z<=74)return true;
            if(x>=-312 && x<=-300 && z>=-151 && z<=211)return true;
            if(x>=-307 && x<=-212 && z>=8 && z<=121)return true;
            if(x>=-234 && x<=-210 && z>=-76 && z<=208)return true;
            if(x>=-119.9f && x<=-69.45f && ((z>=209 && z<268)||(z>=-147 && z< -78)))return false;
            if(z< -171)foreach(float pos in WideGates)if(x>pos-5 && x<pos+16 && z>=-201)return true;
            return Inside(Outer0,x,z);
        }
    }
}
