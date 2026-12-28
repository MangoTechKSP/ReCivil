using UnityEngine;

namespace ReCivil {
    // Tom Bradley International Terminal, West Gates, Theme Building and ATC.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalKLAX : Form {
        public const double Lat=33.9428312,Lon=-118.4096740;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalKLAX(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var lax=new TerminalKLAX(target,origin,radians,detail);
            lax.Pod(Bradley);
            lax.Pod(West);
            lax.Interchange(T3,9.6f,14.19f);
            lax.Interchange(T4,5.42f,15.12f);
            lax.yaw=radians+AirportYaw;
            lax.MainHall();
            lax.Concourses();
            lax.Midfield();
            lax.yaw=radians;
            lax.origin=origin+Rotate(P(539.83f,130),radians);
            lax.yaw=radians+AirportYaw;
            lax.Tower();
            lax.origin=origin+Rotate(P(662.91f,145.68f),radians);
            lax.Theme();
        }
        const float AirportYaw=.1254f;
        public static bool Covers(float east,float north){
            if(east>500){
                float x=east-662.91f,z=north-145.68f;
                return x*x+z*z<999 || Radials.Has(east,north) || Admin.Has(east,north);
            }
            if(east< -552 || east>210 || north< -401 || north>401)return false;
            if(east< -370)return West.Has(east,north);
            return Bradley.Has(east,north) || T3.Has(east,north) || T4.Has(east,north);
        }
        static readonly Vector3 U=Vector3.up;
        static Vector3 P(float x,float z)=>V(x,0,z);
        static Vector3 Left(Vector3 v)=>V(-v.z,0,v.x);
        static Vector3 At(Vector3 p,float h)=>p+U*h;

        sealed class Plan{
            internal readonly int Outer;
            internal readonly int[] P,Top;
            internal int Count=>P.Length/2;
            internal Plan(int outer,int[] p,int[] triangles){Outer=outer;P=p;Top=triangles;}
            internal Vector3 At(int i,float y=0)=>V(P[i*2]*.01f,y,P[2*i+1]*.01f);
            internal int Next(int i)=>i==Outer-1?0:i==Count-1?Outer:i+1;
            internal bool Has(float x,float z){
                bool inside=false;
                for(int i=0;i<Count;i++){
                    var a=At(i);var b=At(Next(i));
                    if((a.z>z)!=(b.z>z) && x<a.x+(b.x-a.x)*(z-a.z)/(b.z-a.z))inside=!inside;
                }
                return inside;
            }
        }
        void Cover(Plan plan,float y,int colour){
            var t=plan.Top;
            for(int j=0;j<t.Length;j+=3)
                m.Tri(World(plan.At(t[j],y)),World(plan.At(t[j+1],y)),World(plan.At(t[j+2],y)),colour,Metal);
        }
        void Skin(Vector3 a,Vector3 b,float bottom,float top,int c,int style){
            var u=Vector3.up;
            Quad(a+u*bottom,b+u*bottom,b+u*top,a+u*top,c,style,bottom);
        }
        void Roof(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int style=Metal,bool both=false){
            if(Vector3.Cross(b-a,d-a).y>0){
                Quad(a,b,c,d,col,style);
                if(both)Quad(d,c,b,a,col,style);
            }else{
                Quad(d,c,b,a,col,style);
                if(both)Quad(a,b,c,d,col,style);
            }
        }
        void Rod(Vector3 a,Vector3 b,float r,int c=Alloy,int n=3)=>Beam(a,b,r,c,Metal,n);

        const float Roofline=11.62f;
        const int Bronze=0x977968, Zinc=0xb0aba6, Sea=0x638998, Black=0x283d4b;
        void Under(Plan lower,float height){
            var t=lower.Top;
            for(int j=0;j<t.Length;j+=3)
                m.Tri(World(lower.At(t[j],height)),World(lower.At(t[j+2],height)),World(lower.At(t[j+1],height)),Slate,Metal);
        }
        void Pod(Plan lower){
            Cover(lower,Roofline,Seam);
            if(near)Under(lower,4.23f);
            for(int j=0;j<lower.Count;j++){
                var a=lower.At(j);var b=lower.At(lower.Next(j));
                var local=Rotate((a+b)*.5f,-AirportYaw);
                bool spur=lower==Bradley && ((local.x>131 && (local.z< -19 || local.z>146)) || local.x< -113 ||
                    (local.x>1 && local.x<54 && local.z< -32));
                var axis=(b-a).normalized;var n=Left(axis);float span=(b-a).magnitude;
                if(!near){
                    Skin(a,b,spur?4.23f:-1,Roofline,spur?Blue:Warm,spur?Window:Rib);continue;
                }
                if(!spur){
                    Skin(a,b,-1,.48f,Concrete,Stone);
                    Skin(a,b,.48f,4.23f,Warm,Stone);
                }
                Skin(a,b,4.23f,5.54f,Light,Metal);
                Skin(a,b,5.54f,10.36f,Sea,Window);
                Skin(a,b,10.36f,11.14f,Charcoal,Metal);
                Skin(a,b,11.14f,Roofline,Shell,Paint);
                if(span<4.1f)continue;
                int div=Mathf.CeilToInt(span/5.44f);
                for(int i=0;i<div;i++){
                    var point=Vector3.Lerp(a,b,(i+.5f)/div)+n*.12f;
                    Rod(At(point,5.32f),At(point,10.65f),.126f,Seam);
                    if(spur||div<3||i%3!=1)continue;
                    Skin(point-axis*1.97f,point+axis*1.97f,.1f,3.9f,Slate,Rib);
                    Skin(point-axis*2.14f,point+axis*2.14f,3.9f,4.22f,Light,Metal);
                    Rod(At(point-axis*2.34f,-.25f),At(point-axis*2.34f,4.26f),.216f,Light,6);
                }
                var x=At(a,10.73f);var y=At(b,10.73f);
                Roof(x,y,y+n*.83f,x+n*.83f,Seam,Metal,true);
                Skin(a+n*.83f,b+n*.83f,10.65f,10.96f,Light,Metal);
            }
            if(lower!=West)return;
            // Fixed vestibule for the single West Gates path offset by 34 cm.
            Drum(near?16:8,2.08f,2.08f,4.41f,11.71f,Sea,Window,-455.23f,-8.64f);
            if(near){
                Drum(16,2.19f,2.19f,11,11.98f,Seam,Metal,-455.23f,-8.64f);
                Rod(V(-455.23f,-.61f,-8.64f),V(-455.23f,4.58f,-8.64f),.62f,Concrete,10);
            }
        }
        void Interchange(Plan p,float deck,float top){
            Cover(p,top,Light);Under(p,deck);
            for(int i=0;i<p.Count;i++){
                var a=p.At(i);var b=p.At(p.Next(i));
                if(!near){Skin(a,b,deck,top,Blue,Window);continue;}
                var e=b-a;float length=e.magnitude;
                Skin(a,b,deck,deck+.88f,Warm,Metal);
                Skin(a,b,deck+.88f,top-.63f,Smoke,Wall);
                Skin(a,b,top-.63f,top,Shell,Metal);
                if(length<4)continue;
                var n=Left(e.normalized);int bays=Mathf.CeilToInt(length/5.5f);
                for(int k=0;k<bays;k++){
                    var x=a+e*k/bays+n*.09f;var y=x+e/bays;
                    Rod(At(x,deck+.53f),At(x,top-.32f),.127f,Light);
                    if((k&1)==0)Rod(At(x,deck+.64f),At(y,top-.52f),.169f,Light,5);
                    else Rod(At(x,top-.52f),At(y,deck+.64f),.169f,Light,5);
                }
            }
            if(p==T3){
                Column(96,184,deck);Column(112,207,deck);Column(127,226,deck);Column(157,238.8f,deck);Column(182,248.4f,deck);
            }else{
                Column(109,-29,deck);Column(133,-51,deck);Column(144,-66,deck);Column(146,-86,deck);
            }
        }
        void Column(float x,float z,float h){
            Rod(V(x,-.87f,z),V(x,h,z),.94f,Warm,near?12:5);
            if(near)Drum(12,1.02f,2.27f,h-1.81f,h-.08f,Light,Stone,x,z);
        }

        // The hall's three raised northern edges expose a glazed clerestory.
        // Each cross-section curves up from the apron to its east-facing lip.
        static Vector3 WavePoint(float x,float z,float depth,float hi,float lo,float s,float f,float length){
            float y=hi-(hi-lo)*(1-s)*(1-s)-f*(5.41f+(hi>32?3.12f:.92f)*s);
            return V(x+depth*s,y,z-length*f);
        }
        void Wave(float x,float z,float depth,float length,float hi,float lo,bool big){
            int count=near?(big?19:10):(big?10:5);
            float rise=big?.82f:.52f;
            for(int i=0;i<count;i++){
                float a=(float)i/count,b=(i+1f)/count;
                var p=WavePoint(x,z,depth,hi,lo,a,0,length);
                var q=WavePoint(x,z,depth,hi,lo,b,0,length);
                var r=WavePoint(x,z,depth,hi,lo,b,1,length);
                var s=WavePoint(x,z,depth,hi,lo,a,1,length);
                var bevel=U*rise;
                Roof(p,q,r,s,big?Zinc:Seam,Metal);
                if(near)Roof(p-bevel,q-bevel,r-bevel,s-bevel,Light,Metal,true);
                Quad(p-bevel,q-bevel,q,p,Shell,Paint);
                Quad(r-bevel,s-bevel,s,r,Seam,Metal);
                if(i==0)Quad(s-bevel,p-bevel,p,s,Light,Paint);
                if(i==count-1)Quad(q-bevel,r-bevel,r,q,Light,Paint);
                var pa=V(p.x,Roofline-.05f,p.z-2.37f);
                var pb=V(q.x,Roofline-.05f,q.z-2.37f);
                var aa=p-bevel-Vector3.forward*2.37f;var bb=q-bevel-Vector3.forward*2.37f;
                // Curved north wall and rear closure, recessed from the cantilever.
                Quad(pa,pb,bb,aa,Smoke,Wall);
                Quad(V(r.x,Roofline-.03f,r.z),V(s.x,Roofline-.03f,s.z),s-bevel,r-bevel,Blue,Wall);
                if(!near)continue;
                Rod(aa,bb,.215f,Light,6);
                Rod(pa,aa,.117f,Seam,6);
                for(int k=1;k<(big?5:3);k++){
                    var u=Vector3.Lerp(pa,aa,k/(big?5f:3f));
                    var v=Vector3.Lerp(pb,bb,k/(big?5f:3f));
                    Rod(u,v,.068f,Steel);
                }
                Rod(p,q,.103f,Light);
                if(i%3==0)Rod(p,s,.094f,Light);
                if(big){
                    Rod(aa-U*1.38f,bb-U*1.38f,.16f,Light,5);
                    Rod(aa,bb-U*1.38f,.097f,Alloy);
                    for(int j=1;j<4;j++){
                        float t=j*.25f;
                        var c=Vector3.Lerp(p,s,t);var d=Vector3.Lerp(q,r,t);
                        Rod(c,d,.107f,Light);
                    }
                }
            }
            var top=WavePoint(x,z,depth,hi,lo,1,0,length);
            var end=WavePoint(x,z,depth,hi,lo,1,1,length);
            var edge=WavePoint(x,z,depth,hi,lo,0,0,length);
            var tail=WavePoint(x,z,depth,hi,lo,0,1,length);
            var inset=Vector3.right*(big?5.6f:3.35f);
            var a0=V(top.x-inset.x,Roofline-.04f,top.z-2.37f);
            var b0=V(end.x-inset.x,Roofline-.04f,end.z);
            var c0=V(top.x-inset.x*.31f,top.y-rise-1.2f,top.z-2.37f);
            var d0=V(end.x-inset.x*.31f,end.y-rise-1.2f,end.z);
            Quad(a0,b0,d0,c0,Sea,Wall);
            Quad(V(tail.x,Roofline-.02f,tail.z),V(edge.x,Roofline-.02f,edge.z-2.37f),edge-U*rise-Vector3.forward*2.37f,tail-U*rise,Sea,Wall);
            if(!near)return;
            int bays=big?12:7;
            for(int i=0;i<bays;i++){
                float t=(i+.5f)/bays;
                var x1=Vector3.Lerp(a0,b0,t);var x2=Vector3.Lerp(c0,d0,t);
                Rod(x1,x2,.187f,Shell,6);
                var basePt=Vector3.Lerp(edge,tail,t);
                var x3=V(basePt.x-.15f,Roofline,basePt.z);
                Rod(x3,basePt-U*rise,.14f,Seam,5);
                if(i%3==0)Rod(x1,x2+inset*.21f,.26f,Light,6);
            }
        }

        void MainHall(){
            for(int i=0;i<3;i++)Wave(-99,145-61.63f*i,84,61.63f,38.1f,19.38f,true);
            // A lower glazed frontage steps back to the original ticketing building.
            Span(-15,40,-15,141,22.7f,20.5f,Blue);
            Span(40,132,-14,141,19.25f,18.5f,Sea);
            Span(60,88,143,176,16.14f,17.4f,Smoke);
            Span(-13,7,143,149,16.68f,16.5f,Smoke);
            // Exposed steel transfer tower between the large waves and the south pier.
            var p=P(-85,-34);var q=P(-92,-34);var v=Vector3.forward*5.8f;
            for(int i=-1;i<=1;i+=2){
                var a=p+v*i;var b=q+v*i;
                Rod(At(a,Roofline),At(a,39.1f),.29f,Alloy,near?8:4);
                Rod(At(b,Roofline),At(b,39.1f),.29f,Alloy,near?8:4);
                if(!near)continue;
                for(int k=0;k<4;k++){
                    float y=Roofline+6.71f*k;
                    Rod(At(a,y),At(b,y),.171f,Light);
                    Rod(At(a,y),At(b,y+6.71f),.119f,Seam);
                    Rod(At(a,y+6.71f),At(b,y),.119f,Seam);
                }
                Rod(At(a,39.1f),At(p,34.55f),.118f,Light);
                Rod(At(b,39.1f),At(q,34.55f),.118f,Light);
            }
            Span(-173,-102,60,80,14.05f,14.65f,Blue);
            Foyer();
        }
        // Full-height stepped check-in and transfer galleries.
        void Span(float left,float right,float south,float north,float lo,float hi,int col){
            var a=P(left,south);var b=P(right,south);var c=P(right,north);var d=P(left,north);
            var p=At(a,lo);var q=At(b,hi);var r=At(c,hi);var s=At(d,lo);
            Quad(At(b,Roofline),At(a,Roofline),p,q,col,Wall);
            Quad(At(d,Roofline),At(c,Roofline),r,s,col,Wall);
            Skin(a,d,Roofline,lo,col,Wall);Skin(c,b,Roofline,hi,col,Wall);
            var lip=U*.81f;
            Roof(p+lip,q+lip,r+lip,s+lip,Light,Rib);
            Quad(q,p,p+lip,q+lip,Shell,Metal);Quad(s,r,r+lip,s+lip,Shell,Metal);
            Quad(r,q,q+lip,r+lip,Shell,Metal);Quad(p,s,s+lip,p+lip,Shell,Metal);
            if(!near)return;
            int count=Mathf.CeilToInt((north-south)/6.35f);
            for(int i=0;i<count;i++){
                float t=(i+.5f)/count;
                var u=Vector3.Lerp(p,s,t);var v=Vector3.Lerp(q,r,t);
                Rod(u+lip,v+lip,.129f,Shell);
                Rod(At(Vector3.Lerp(c,b,t)+Vector3.right*.15f,Roofline),Vector3.Lerp(r,q,t)+Vector3.right*.16f,.159f,Shell,6);
                if(i%4==0){
                    var split=Vector3.Lerp(u,v,.58f)+lip;
                    var start=Vector3.Lerp(u,v,.21f)+lip;
                    var up=U*.41f;var z=Vector3.forward*1.18f;
                    Roof(start-z+up,split-z+up,split+z+up,start+z+up,Ice,Wall);
                    Rod(start+z+up,split+z+up,.14f,Shell);
                    Rod(start-z+up,split-z+up,.14f,Shell);
                }
            }
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            deck.Span(Rotate(P(147.5f,-13),AirportYaw),Rotate(P(147.5f,142),AirportYaw),13);
            return deck.Build(origin,RoadFloor.Levels.First);
        }
        void Foyer(){
            var back=V(140.37f,13.7f,-13);var end=V(140.37f,13.7f,142);
            var deck=Vector3.right*12.25f+U*.84f;
            Roof(back,end,end+deck,back+deck,Light,Rib,true);
            Rod(back+deck,end+deck,.38f,Shell,near?10:4);
            var a=P(141,-13);var b=P(141,142);var n=Vector3.right;
            Roof(At(a,6.18f),At(b,6.18f),At(b+n*13,6.18f),At(a+n*13,6.18f),Road,Stone,true);
            Skin(b+n*13,a+n*13,5.44f,6.98f,Seam,Stone);
            if(!near)return;
            for(int k=0;k<14;k++){
                float t=(k+.5f)/14;
                var pt=Vector3.Lerp(a,b,t);
                var u=At(pt+n*7.68f,10.76f);
                Rod(At(pt+n*7.68f,-.52f),u,.31f,Shell,8);
                Rod(At(pt+n*7.68f,-.52f),u-U*5.18f,.65f,Warm,10);
                for(int j=-1;j<=1;j+=2)
                    Rod(u,Vector3.Lerp(back,end,t)+deck+Vector3.forward*(3.92f*j),.214f,Light,7);
                Rod(Vector3.Lerp(back,end,t),Vector3.Lerp(back,end,t)+deck,.147f,Shell,6);
            }
            for(int k=0;k<5;k++){
                float z=k*28.3f+4;
                var p=V(132.1f,14.42f,z);
                var d=Vector3.forward*13;
                var e=Vector3.right*7.88f;
                Roof(p,p+e,p+e+d,p+d,Ice,Wall,true);
                for(int j=0;j<=4;j++){
                    var u=p+d*(j*.25f);
                    Rod(u,u+e,.12f,Shell);
                }
            }
        }
        void Concourses(){
            // Four northern sashes and ten on the south concourse as built into
            // the architect's apron elevation. There is no elevated MSC connection.
            for(int k=0;k<4;k++)Wave(-87.15f,325-44.94f*k,39,44.94f,25.41f,18.92f,false);
            for(int k=0;k<10;k++)Wave(-88.25f,-40.02f-32.65f*k,39,32.65f,25.29f,18.92f,false);
            Span(-24.1f,.2f,341,392,15.2f,15.75f,Blue);
            if(!near)return;
            // Additional glazing, subframes and pale return panels at the deep
            // boarding galleries along the outward faces of the two wings.
            for(int i=0;i<Bradley.Count;i++){
                var a=Rotate(Bradley.At(i),-AirportYaw);
                var b=Rotate(Bradley.At(Bradley.Next(i)),-AirportYaw);
                var p=(a+b)*.5f;float span=(b-a).magnitude;
                if(p.z> -48 && p.z<156 || span<6 || p.x> -20 || p.x< -117)continue;
                if(p.x< -95 || p.x> -39){
                    var n=Left((b-a).normalized);
                    var u=a+n*.11f;var v=b+n*.11f;
                    Skin(u,v,4.74f,5.17f,Zinc,Metal);
                    Skin(u,v,10.28f,Roofline+.45f,Warm,Stone);
                    int count=Mathf.CeilToInt(span/2.41f);
                    for(int j=0;j<=count;j++){
                        var q=Vector3.Lerp(u,v,(float)j/count);
                        Rod(At(q,5.05f),At(q,10.46f),.083f,Light);
                    }
                }
            }
        }
        // A long shallow swell at the satellite, separated from its three-storey
        // centre by end clerestories. Curved fasciae are carried through both LODs.
        void Swell(float x,float start,float stop,float w,float top,float fall){
            int count=near?18:9;
            for(int i=0;i<count;i++){
                float a=i*2f/count-1,b=(i+1)*2f/count-1;
                var p=V(x+w*a,top-fall*a*a,start);
                var q=V(x+w*b,top-fall*b*b,start);
                var d=Vector3.forward*(stop-start);
                var e=U*.79f;
                Roof(p,q,q+d,p+d,Light,Rib);
                Quad(q-e,p-e,p,q,Shell,Metal);Quad(p+d-e,q+d-e,q+d,p+d,Shell,Metal);
                var k=V(p.x,Roofline,start);var l=V(q.x,Roofline,start);
                Quad(l,k,p-e,q-e,Smoke,Wall);
                Quad(k+d,l+d,q+d-e,p+d-e,Smoke,Wall);
                if(near){
                    Rod(p,p+d,.097f,Shell);
                    Rod(k,p-e,.109f,Light);
                    Rod(k+d,p+d-e,.109f,Light);
                    int bays=Mathf.CeilToInt((stop-start)/19);
                    for(int j=0;j<=bays;j++){
                        var c=d*((float)j/bays);
                        Rod(p+c,q+c,.128f,Shell);
                    }
                }
            }
            for(int k=-1;k<=1;k+=2){
                var a=P(x+w*k,start);var b=P(x+w*k,stop);
                var dir=Vector3.right*k;
                float h=top-fall-.79f;
                if(k<0)Skin(a,b,Roofline,h,Sea,Wall);else Skin(b,a,Roofline,h,Sea,Wall);
                if(k<0)Skin(a,b,h,h+.79f,Light,Paint);else Skin(b,a,h,h+.79f,Light,Paint);
                if(!near)continue;
                int n=Mathf.CeilToInt((stop-start)/6.12f);
                for(int j=0;j<=n;j++){
                    var mid=Vector3.Lerp(a,b,(float)j/n);
                    Rod(At(mid+dir*.15f,Roofline),At(mid+dir*.19f,h),.151f,Shell);
                    if((j%2)==0)Rod(At(mid+dir*.22f,Roofline),At(mid+dir*1.6f,h-.39f),.156f,Light,6);
                }
                var c=At(a,h);var d=At(b,h);
                Roof(c,d,d+dir*1.86f,c+dir*1.86f,Light,Metal,true);
                Rod(c+dir*1.83f,d+dir*1.83f,.231f,Seam,6);
            }
        }
        void Midfield(){
            Swell(-487,-107,-41.41f,18.4f,20.9f,3.57f);
            Swell(-483,-40,47,38.18f,26.88f,5.64f);
            Swell(-487,48.86f,212,18.87f,21.17f,3.62f);
            Swell(-486.43f,213,395,19.34f,21.16f,3.65f);
        }
        // The Theme Building is a set of four separate radial feet tied into
        // the disc and paired across the crown. The underside and shoulders vary
        // independently, rather than using a constant-width tube.
        const int Stucco=0xf5f1e6,GlassBlue=0x3b5966;
        static Vector3 Bezier(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t){
            float u=1-t;
            return a*(u*u*u)+b*(3*u*u*t)+c*(3*u*t*t)+d*(t*t*t);
        }
        static Vector3 Profile(Vector3 axis,float r,float y)=>axis*r+U*y;
        static Vector3[] Ribbon(Vector3 top,Vector3 bottom,Vector3 side,float w,bool detail){
            var e=side*w;
            if(!detail)return new[]{top-e,top+e,bottom+e,bottom-e};
            var k=(bottom-top).normalized*.118f;
            var e1=e-side*.124f;
            return new[]{top-e1,top+e1,top+e+k,bottom+e-k,bottom+e1,bottom-e1,bottom-e-k,top-e+k};
        }
        void Join(Vector3[] a,Vector3[] b,int colour,int style){
            var center=Vector3.zero;
            for(int k=0;k<a.Length;k++)center+=a[k]+b[k];
            center/=a.Length*2;
            for(int k=0;k<a.Length;k++){
                int j=(k+1)%a.Length;var mid=(a[k]+a[j]+b[k]+b[j])*.25f;
                if(Vector3.Dot(mid-center,Vector3.Cross(a[j]-a[k],b[k]-a[k]))>0)
                    Quad(a[k],a[j],b[j],b[k],colour,style);
                else Quad(a[j],a[k],b[k],b[j],colour,style);
            }
        }
        void Arch(Vector3 axis){
            var side=Left(axis);
            int count=near?38:13;
            Vector3[] last=null;
            for(int i=0;i<=count;i++){
                float t=(float)i/count;
                var outer=Profile(axis,51.82f*t,41.15f*(1-t*t)-.66f*t*t);
                var inner=Profile(axis,50.42f*t,39.66f*(1-t*t)-.78f*t*t);
                float w=.75f+.55f*Mathf.Sin(t*2.85f)+.29f*t;
                var next=Ribbon(outer,inner,side,w,near);
                if(i>0)Join(last,next,Stucco,Paint);
                last=next;
            }
            // The horizontal ties bifurcate into the arches with a curved fillet.
            count=near?18:6;
            for(int i=0;i<=count;i++){
                float t=(float)i/count;
                var top=Bezier(Profile(axis,19.19f,27.85f),Profile(axis,25.37f,27.85f),
                    Profile(axis,27.10f,27.91f),Profile(axis,26.51f,29.33f),t);
                var lower=Bezier(Profile(axis,19.19f,27.04f),Profile(axis,23.95f,27.04f),
                    Profile(axis,28.85f,27.08f),Profile(axis,32.89f,23.67f),t);
                var loop=Ribbon(top,lower,side,1.27f+6.32f*(1-t)*(1-t)*(1-t),near);
                if(i>0)Join(last,loop,Stucco,Paint);
                last=loop;
            }
        }
        void Band(float lo,float hi,float r,float topR,int col,int kind,int n,bool cap=false){
            Loft(Ring(n,r,lo),Ring(n,topR,hi),col,kind,cap,lo);
        }
        void Theme(){
            for(int k=0;k<4;k++)Arch(Polar(1,0,k*Mathf.PI/2));
            int n=near?96:32;
            // The concrete island surrounds an open court.
            for(int i=0;i<n;i++){
                float a=-2*Mathf.PI*i/n,b=-2*Mathf.PI*(i+1)/n;
                var p=Polar(31.53f,0,a);var q=Polar(31.53f,0,b);
                var x=Polar(20.78f,0,a);var y=Polar(20.78f,0,b);
                bool slot=(i%(n/4))<(near?2:1) || (i%(n/4))>=(near?22:7);
                Skin(p,q,-.9f,.54f,Warm,Stone);
                if(slot)continue;
                var pa=p*.947f;var qa=q*.947f;
                Skin(pa,qa,.54f,5.99f,Slate,Window);
                Skin(y,x,.54f,5.98f,Concrete,Stone);
                Skin(p,q,5.78f,6.19f,Shell,Metal);
                Roof(At(p,6.19f),At(q,6.19f),At(y,6.19f),At(x,6.19f),Light,Metal);
                if(i%(n/4)==(near?2:1))Skin(x,p,.54f,6.19f,Warm,Stone);
                if(i%(n/4)==(near?21:6))Skin(q,y,.54f,6.19f,Warm,Stone);
                if(!near)continue;
                // Perforated perimeter block screen with an air gap to the glass.
                for(int j=0;j<8;j++){
                    float h=.54f+j*.664f;
                    Skin(p,q,h,h+.139f,Light,Stone);
                    for(int k=0;k<3;k++){
                        var d=(q-p)/3f;
                        Skin(p+d*k,p+d*(k+.19f),h+.139f,h+.664f,Shell,Stone);
                    }
                }
            }
            Drum(n,20.96f,20.96f,-.66f,.22f,Seam,Stone);
            Band(.22f,5.48f,5.3f,5.23f,Smoke,Window,n);
            Band(5.48f,20.89f,4.57f,4.57f,0x324873,Rib,n);
            Band(20.87f,21.44f,4.57f,11.82f,Alloy,Metal,n);
            Band(21.44f,22.49f,11.82f,16.33f,Slate,Metal,n);
            Band(22.49f,23.32f,16.33f,17.43f,Shell,Paint,n);
            Band(23.32f,23.68f,17.43f,17.43f,Charcoal,Metal,n);
            Band(23.68f,26.93f,15.54f,16.93f,GlassBlue,Wall,n);
            Band(26.93f,27.19f,21.23f,21.69f,Alloy,Metal,n);
            Band(27.19f,27.85f,21.69f,21.56f,Stucco,Paint,n,true);
            Band(27.61f,28.12f,14.92f,14.26f,Light,Metal,n,true);
            Band(28.12f,31.74f,4.62f,4.62f,Smoke,Window,near?48:16);
            Band(31.74f,32.8f,4.9f,4.51f,Slate,Metal,near?48:16,true);
            if(near)for(int j=0;j<64;j++){
                float a=j*Mathf.PI/32,b=(j+1)*Mathf.PI/32;
                Rod(Polar(15.61f,23.61f,a),Polar(17.03f,26.99f,a),.096f,Steel);
                Rod(Polar(14.11f,28.09f,a),Polar(14.11f,29.46f,a),.052f,Light);
                for(int k=0;k<2;k++)Rod(Polar(14.11f,28.78f+.66f*k,a),Polar(14.11f,28.78f+.66f*k,b),.054f,Light);
                if(j%2==0){
                    Rod(Polar(4.57f,5.56f,a),Polar(4.57f,20.86f,a),.083f,0x526482,5);
                    Rod(Polar(4.67f,28.22f,a),Polar(4.67f,31.64f,a),.093f,Light,5);
                }
            }
            // Pale lip and a recessed dark soffit under the cantilever.
            for(int i=0;i<n;i++){
                float a=i*2*Mathf.PI/n,b=(i+1)*2*Mathf.PI/n;
                Roof(Polar(17.43f,23.68f,a),Polar(17.43f,23.68f,b),Polar(15.54f,23.68f,b),Polar(15.54f,23.68f,a),Seam,Metal);
                Roof(Polar(21.23f,26.93f,a),Polar(21.23f,26.93f,b),Polar(16.88f,26.93f,b),Polar(16.88f,26.93f,a),Warm,Metal,true);
            }
        }
        // Curved metal eaves on the operations building and high cab platform.
        // Across and along are half-dimensions. The ribs spring from paired stays.
        void Visor(Vector3 center,float across,float along,float crown,float sag,bool turn){
            var e=turn?Vector3.forward:Vector3.right;
            var n=Left(e);
            int div=near?32:10;
            for(int i=0;i<div;i++){
                float x=i*2f/div-1,x1=(i+1)*2f/div-1;
                var a=center+e*(x*across)+U*(crown-sag*x*x);
                var b=center+e*(x1*across)+U*(crown-sag*x1*x1);
                var p=a-n*along;var q=b-n*along;var r=b+n*along;var s=a+n*along;
                var down=U*.46f;
                Roof(p,q,r,s,Seam,Rib);
                Quad(p-down,q-down,r-down,s-down,Slate,Metal);
                Quad(q-down,p-down,p,q,Shell,Paint);
                Quad(s-down,r-down,r,s,Shell,Paint);
                if(i==0)Quad(p-down,s-down,s,p,Light,Paint);
                if(i==div-1)Quad(r-down,q-down,q,r,Light,Paint);
                if(near && i%2==0)Rod(p,q,.12f,Shell);
                if(near && i%4==0)Rod(p-down,s-down,.17f,Alloy);
            }
        }
        static Vector3[] Shaft(float y,float a,float b,float cut,float x=0){
            return new[]{
                V(x-a+cut,y,b),V(x+a-cut,y,b),V(x+a,y,b-cut),V(x+a,y,-b+cut),
                V(x+a-cut,y,-b),V(x-a+cut,y,-b),V(x-a,y,-b+cut),V(x-a,y,b-cut)
            };
        }
        void Tower(){
            const int tan=0xc4ae90,flint=0x776d66,green=0x508083;
            // The mapped T-shaped administration building and tower share a podium.
            Loft(Shaft(-.87f,7.06f,15.1f,1.22f,21.28f),Shaft(9.53f,7.06f,15.1f,1.22f,21.28f),tan,Stone);
            Loft(Shaft(-.93f,12.46f,7.93f,1.05f,2.18f),Shaft(7.22f,12.46f,7.93f,1.05f,2.18f),Warm,Stone);
            Visor(P(20.81f,0),17.58f,9.92f,12.74f,3.24f,true);
            Visor(P(2.6f,0),11.3f,14.36f,9.45f,2.05f,true);
            Loft(Shaft(5.85f,6.14f,6.14f,2.21f),Shaft(52.55f,5.52f,5.52f,1.94f),tan,Stone);
            for(int j=-1;j<=1;j+=2){
                var f=Vector3.forward*j;
                var e=Vector3.right*j;
                var start=At(f*6.16f,6.91f);var end=At(f*5.54f,52.5f);
                Quad(start-e*1.07f,start+e*1.07f,end+e*1.07f,end-e*1.07f,green,Wall);
                if(near){
                    for(int v=-1;v<=1;v+=2){
                        Rod(start+e*(v*1.12f),end+e*(v*1.12f),.153f,Shell,7);
                        Rod(At(e*6.13f+f*(3.77f*v),8.72f),At(e*5.54f+f*(3.47f*v),52.65f),.142f,flint);
                        var leg=V(21.32f+v*7.12f,0,j*11.9f);
                        Rod(leg,At(leg+f*4.84f,9.41f),.27f,Shell,7);
                        Rod(leg,At(leg-f*3.9f,11.49f),.27f,Shell,7);
                    }
                    for(int k=0;k<=20;k++){
                        var x=Vector3.Lerp(start,end,k/20f);
                        Rod(x-e*1.12f,x+e*1.12f,.052f,Shell);
                    }
                    for(int k=-6;k<=6;k++){
                        var pos=V(21.31f+j*7.11f,0,k*1.95f);
                        var h=Left(e)*.83f;
                        Skin(pos+h,pos-h,3.82f,7.1f,Smoke,Window);
                        if(k%2==0)Rod(At(pos,.11f),At(pos,9.52f),.16f,Light);
                    }
                }
            }
            Loft(Shaft(51.76f,5.55f,5.55f,1.93f),Shaft(53,7.03f,7.03f,2.45f),Light,Metal);
            Loft(Shaft(53,5.73f,5.73f,1.65f),Shaft(60.61f,5.73f,5.73f,1.65f),green,Wall);
            Loft(Shaft(60.61f,6,6,1.62f),Shaft(61.73f,6.93f,6.93f,1.98f),Light,Paint);
            Loft(Shaft(61.73f,6.08f,6.08f,1.34f),Shaft(71.66f,6.17f,6.17f,1.37f),Smoke,Wall);
            Loft(Shaft(71.66f,6.17f,6.17f,1.37f),Shaft(75.21f,6.26f,6.26f,1.47f),Charcoal,Metal);
            Visor(Vector3.zero,12.79f,9.15f,76.35f,5.15f,false);
            for(int side=-1;side<=1;side+=2)for(int k=-1;k<=1;k+=2){
                var foot=V(4.78f*side,52.79f,k*5.68f);
                var tip=V(11.66f*side,71.67f,k*8.87f);
                Rod(foot,tip,.354f,Shell,near?10:5);
                Rod(foot,V(6.53f*side,74.58f,k*8.85f),.18f,Light,near?7:4);
                Rod(V(1.57f*side,52.98f,k*5.85f),tip,.138f,Light,near?7:4);
                if(!near)continue;
                Rod(V(5.54f*side,53.16f,k*3.92f),V(5.98f*side,71.86f,k*4.53f),.29f,Steel,8);
                Rod(V(6.29f*side,58.78f,k*4.5f),V(8.75f*side,72.7f,-k*8.43f),.082f,Shell);
                Rod(V(4.78f*side,61.33f,k*6.57f),V(4.45f*side,73.44f,k*6.38f),.142f,Light,6);
                for(int t=1;t<=4;t++){
                    float y=62.08f+t*1.96f;
                    Rod(V(0,y,k*6.24f),V(5.11f*side,y,k*6.24f),.118f,Light);
                }
            }
            Drum(near?32:12,4.63f,6.84f,75.41f,77.56f,Slate,Metal);
            Drum(near?32:12,6.84f,6.84f,77.56f,78.2f,Shell,Metal);
            Drum(12,5.62f,6.91f,78.19f,82.42f,GlassBlue,Wall);
            Drum(12,6.92f,6.48f,82.42f,84.42f,Warm,Metal);
            Drum(near?36:12,6.51f,6.17f,84.42f,84.75f,Shell,Paint);
            Drum(near?24:9,2.81f,2.67f,84.75f,85.8f,Alloy,Metal);
            if(!near)return;
            for(int k=0;k<12;k++){
                float a=k*Mathf.PI/6;
                Rod(Polar(5.69f,78.18f,a),Polar(6.98f,82.54f,a),.129f,Light,6);
                Rod(Polar(4.97f,84.68f,a),Polar(4.97f,85.49f+(k%4)*.72f,a),.054f,Alloy,6);
                if((k&1)==0)Rod(Polar(5.73f,84.68f,a),Polar(5.73f,85.49f,a),.096f,0xaf5240,6);
            }
        }
        // w413226032 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Bradley=new Plan(256,new int[]{
            -19120, 6340, -11750, 8620, -11410, 7550, -10470, 7850, -11850, 12600, -10540, 13000, -11000, 15870,
            -10870, 15890, -10980, 17000, -13370, 17340, -13500, 18330, -13250, 18300, -13280, 18650, -11270, 18400,
            -11470, 19790, -11340, 19810, -11690, 22330, -14040, 22640, -14170, 23650, -13870, 23600, -13920, 23960,
            -11830, 23710, -12400, 27370, -12290, 27390, -12630, 29890, -15290, 30260, -15430, 31060, -15270, 31520,
            -14860, 31550, -12230, 31230, -9040, 31640, -9140, 32680, -6630, 32990, -7500, 39830, -5610, 40050, -5520,
            39380, -4720, 39480, -4490, 37650, -4690, 37620, -4600, 36920, -4430, 36940, -4020, 33910, -5640, 33700,
            -5470, 32340, -6320, 32230, -6450, 32390, -6950, 32330, -6850, 31520, -7590, 31430, -7420, 30000, -8280,
            29900, -8350, 27880, -7780, 27950, -7800, 26880, -8120, 26840, -8130, 26650, -5770, 26370, -5660, 25380,
            -5920, 25410, -5880, 25080, -7840, 25310, -7880, 24080, -7320, 24160, -7420, 20290, -6850, 20370, -6870,
            19300, -7200, 19270, -7210, 19060, -4850, 18780, -4720, 17790, -4990, 17830, -4950, 17470, -6920, 17710,
            -6970, 15970, -7210, 15940, -7190, 15890, -6100, 16040, -5950, 14890, -5260, 14980, -5220, 14630, -4850,
            14760, -4810, 14670, -1520, 15090, -1440, 14290, 3880, 14930, 3650, 17150, 3780, 17170, 3690, 18550, 6650,
            19150, 6980, 16790, 7050, 15390, 11460, 15860, 11360, 16940, 11390, 17920, 12000, 19820, 12450, 20540,
            12940, 20260, 12390, 19050, 12200, 18550, 12110, 18050, 12040, 17490, 12090, 16490, 13190, 7530, 14410,
            -670, 14760, -1830, 15000, -2340, 15690, -3350, 16620, -4200, 16990, -4440, 18060, -4880, 18470, -4950,
            19120, -5700, 17930, -5650, 17030, -5370, 16550, -5090, 16320, -4770, 14860, -3520, 14070, -2210, 13720,
            -1150, 13480, -20, 9090, -540, 8720, -650, 2390, -1450, 2550, -3000, 2990, -2960, 2950, -2660, 5120,
            -2430, 5240, -3290, 1670, -3730, 1700, -4040, 1100, -4110, 1070, -3870, 1360, -3830, 1350, -3740, 710,
            -3810, 580, -2740, -1990, -3050, -1890, -3800, -4730, -4130, -4680, -4520, -3820, -4410, -3930, -8280,
            -3350, -8210, -3390, -9260, -3700, -9290, -3700, -9490, -1360, -9770, -1230, -10770, -1500, -10740, -1460,
            -11080, -3430, -10820, -3470, -12060, -2890, -11990, -2990, -15850, -2420, -15770, -2450, -16840, -2760,
            -16860, -2770, -17050, -420, -17350, -310, -18080, -310, -18340, -580, -18300, -530, -18660, -2490,
            -18430, -2530, -19770, -1950, -19690, -2050, -23570, -1480, -23490, -1500, -24060, 430, -24300, 550,
            -25300, 290, -25260, 330, -25610, -1540, -25400, -1590, -27340, -1020, -27280, -1120, -31150, -560,
            -31070, -570, -31640, 1350, -31880, 1480, -32860, 1220, -32840, 1240, -33190, -610, -32970, -660, -34940,
            -100, -34850, -570, -37240, -800, -37350, -810, -37300, -920, -37320, -910, -37370, -850, -37350, -520,
            -40050, -1500, -39930, -1520, -39710, -1890, -39670, -2170, -37510, -4220, -37760, -4850, -33800, -4600,
            -33770, -4630, -33570, -4750, -33550, -4770, -33620, -4990, -33630, -7190, -33320, -7290, -32330, -7040,
            -32360, -7090, -32010, -5090, -32240, -5180, -31640, -5050, -31620, -5650, -27850, -5520, -27840, -5810,
            -25310, -8200, -25000, -8320, -24010, -8040, -24030, -8100, -23680, -6000, -23940, -6570, -20270, -6430,
            -20250, -7050, -16350, -6630, -16300, -6640, -16100, -9330, -15780, -9460, -14770, -9180, -14800, -9240,
            -14450, -7180, -14700, -7520, -12550, -7390, -12530, -7980, -8780, -7560, -8740, -7580, -8550, -10260,
            -8190, -10390, -7190, -10120, -7230, -10170, -6870, -8130, -7130, -8440, -4980, -8320, -4970, -8580,
            -3280, -9090, -3380, -10410, 480, -10060, 580, -10120, 760, -11280, 380, -11430, 880, -11240, 920, -11430,
            1530, -10790, 1740, -11020, 2530, -10280, 2940, -10870, 4980, -14390, 3950, -17490, 2930
        },new int[]{
            0, 1, 254, 0, 254, 255, 1, 2, 254, 2, 3, 253, 2, 253, 254, 3, 4, 5, 3, 5, 79, 3, 79, 81, 3, 81, 83, 3, 83,
            122, 3, 122, 252, 3, 252, 253, 5, 6, 7, 5, 7, 75, 5, 75, 77, 5, 77, 79, 7, 8, 74, 7, 74, 75, 8, 9, 13, 8,
            13, 67, 8, 67, 72, 8, 72, 74, 9, 10, 11, 9, 11, 13, 11, 12, 13, 13, 14, 15, 13, 15, 67, 15, 16, 63, 15,
            63, 66, 15, 66, 67, 16, 17, 21, 16, 21, 61, 16, 61, 63, 17, 18, 19, 17, 19, 21, 19, 20, 21, 21, 22, 23,
            21, 23, 55, 21, 55, 60, 21, 60, 61, 23, 24, 51, 23, 51, 54, 23, 54, 55, 24, 25, 28, 24, 28, 29, 24, 29,
            50, 24, 50, 51, 25, 26, 28, 26, 27, 28, 29, 30, 50, 30, 31, 48, 30, 48, 50, 31, 32, 46, 31, 46, 48, 32,
            33, 42, 32, 42, 43, 32, 43, 45, 32, 45, 46, 33, 34, 35, 33, 35, 38, 33, 38, 39, 33, 39, 42, 35, 36, 38,
            36, 37, 38, 39, 40, 41, 39, 41, 42, 43, 44, 45, 46, 47, 48, 48, 49, 50, 51, 52, 53, 51, 53, 54, 55, 56,
            60, 56, 57, 58, 56, 58, 60, 58, 59, 60, 61, 62, 63, 63, 64, 65, 63, 65, 66, 67, 68, 72, 68, 69, 70, 68,
            70, 72, 70, 71, 72, 72, 73, 74, 75, 76, 77, 77, 78, 79, 79, 80, 81, 81, 82, 83, 83, 84, 122, 84, 85, 86,
            84, 86, 89, 84, 89, 90, 84, 90, 102, 84, 102, 121, 84, 121, 122, 86, 87, 88, 86, 88, 89, 90, 91, 102, 91,
            92, 101, 91, 101, 102, 92, 93, 100, 92, 100, 101, 93, 94, 98, 93, 98, 99, 93, 99, 100, 94, 95, 96, 94, 96,
            97, 94, 97, 98, 102, 103, 119, 102, 119, 120, 102, 120, 121, 103, 104, 118, 103, 118, 119, 104, 105, 117,
            104, 117, 118, 105, 106, 116, 105, 116, 117, 106, 107, 115, 106, 115, 116, 107, 108, 115, 108, 109, 113,
            108, 113, 114, 108, 114, 115, 109, 110, 112, 109, 112, 113, 110, 111, 112, 122, 123, 135, 122, 135, 136,
            122, 136, 252, 123, 124, 128, 123, 128, 135, 124, 125, 126, 124, 126, 127, 124, 127, 128, 128, 129, 132,
            128, 132, 133, 128, 133, 135, 129, 130, 132, 130, 131, 132, 133, 134, 135, 136, 137, 138, 136, 138, 244,
            136, 244, 252, 138, 139, 240, 138, 240, 241, 138, 241, 244, 139, 140, 141, 139, 141, 238, 139, 238, 240,
            141, 142, 143, 141, 143, 144, 141, 144, 232, 141, 232, 233, 141, 233, 238, 144, 145, 232, 145, 146, 150,
            145, 150, 230, 145, 230, 232, 146, 147, 148, 146, 148, 150, 148, 149, 150, 150, 151, 230, 151, 152, 153,
            151, 153, 228, 151, 228, 230, 153, 154, 155, 153, 155, 156, 153, 156, 222, 153, 222, 223, 153, 223, 228,
            156, 157, 222, 157, 158, 163, 157, 163, 220, 157, 220, 222, 158, 159, 161, 158, 161, 163, 159, 160, 161,
            161, 162, 163, 163, 164, 220, 164, 165, 166, 164, 166, 218, 164, 218, 220, 166, 167, 168, 166, 168, 173,
            166, 173, 213, 166, 213, 218, 168, 169, 171, 168, 171, 173, 169, 170, 171, 171, 172, 173, 173, 174, 213,
            174, 175, 176, 174, 176, 210, 174, 210, 212, 174, 212, 213, 176, 177, 178, 176, 178, 183, 176, 183, 200,
            176, 200, 208, 176, 208, 210, 178, 179, 181, 178, 181, 183, 179, 180, 181, 181, 182, 183, 183, 184, 199,
            183, 199, 200, 184, 185, 186, 184, 186, 188, 184, 188, 189, 184, 189, 196, 184, 196, 199, 186, 187, 188,
            189, 190, 196, 190, 191, 192, 190, 192, 194, 190, 194, 196, 192, 193, 194, 194, 195, 196, 196, 197, 199,
            197, 198, 199, 200, 201, 208, 201, 202, 203, 201, 203, 208, 203, 204, 206, 203, 206, 208, 204, 205, 206,
            206, 207, 208, 208, 209, 210, 210, 211, 212, 213, 214, 218, 214, 215, 216, 214, 216, 218, 216, 217, 218,
            218, 219, 220, 220, 221, 222, 223, 224, 228, 224, 225, 226, 224, 226, 228, 226, 227, 228, 228, 229, 230,
            230, 231, 232, 233, 234, 238, 234, 235, 236, 234, 236, 238, 236, 237, 238, 238, 239, 240, 241, 242, 244,
            242, 243, 244, 244, 245, 252, 245, 246, 248, 245, 248, 250, 245, 250, 252, 246, 247, 248, 248, 249, 250,
            250, 251, 252
        });
        // w831597425 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan West=new Plan(91,new int[]{
            -55171, 32990, -54981, 33020, -55011, 33160, -51391, 33610, -51371, 33460, -51181, 33490, -50691, 29600,
            -50021, 29690, -49731, 26930, -49711, 26840, -49541, 26850, -49481, 26210, -50271, 26100, -49821, 22310,
            -49081, 22410, -48611, 18820, -49391, 18720, -49101, 16500, -49271, 16480, -49121, 15280, -48971, 15300,
            -48941, 15010, -48301, 15090, -47961, 12300, -48591, 12220, -48451, 11030, -48541, 11010, -48401, 9830,
            -48301, 9830, -48031, 7720, -47411, 7790, -47291, 6930, -47071, 5050, -47881, 4940, -47831, 4360, -47641,
            4380, -47591, 3570, -47101, 130, -47301, 100, -47171, -1060, -44521, -780, -44231, -3250, -44081, -3250,
            -43631, -7070, -43771, -7100, -43451, -9590, -46081, -9920, -45941, -11150, -45781, -11140, -45531,
            -13200, -44881, -13120, -44531, -15880, -45341, -15990, -45241, -16700, -48841, -17150, -48961, -16070,
            -49131, -16090, -49681, -11590, -49511, -11570, -49651, -10410, -51421, -10620, -52511, -1730, -50781,
            -1510, -50931, -360, -51081, -370, -51561, 3520, -52181, 3450, -52251, 3750, -52521, 6230, -51881, 6300,
            -52271, 9360, -52171, 9380, -52331, 10540, -52411, 10540, -52441, 10800, -53101, 10720, -53441, 13530,
            -52801, 13610, -52941, 14800, -52791, 14820, -52941, 16020, -53091, 16010, -53341, 18070, -53991, 18000,
            -54061, 18350, -54421, 21450, -53771, 21530, -54121, 24440, -54791, 24370, -55131, 27190, -54471, 27270
        },new int[]{
            0, 1, 90, 1, 2, 3, 1, 3, 4, 1, 4, 6, 1, 6, 90, 4, 5, 6, 6, 7, 8, 6, 8, 12, 6, 12, 90, 8, 9, 12, 9, 10, 11,
            9, 11, 12, 12, 13, 87, 12, 87, 90, 13, 14, 15, 13, 15, 16, 13, 16, 86, 13, 86, 87, 16, 17, 18, 16, 18, 82,
            16, 82, 86, 18, 19, 80, 18, 80, 82, 19, 20, 21, 19, 21, 77, 19, 77, 79, 19, 79, 80, 21, 22, 23, 21, 23,
            24, 21, 24, 77, 24, 25, 26, 24, 26, 74, 24, 74, 77, 26, 27, 71, 26, 71, 72, 26, 72, 74, 27, 28, 29, 27,
            29, 71, 29, 30, 31, 29, 31, 33, 29, 33, 69, 29, 69, 71, 31, 32, 33, 33, 34, 65, 33, 65, 69, 34, 35, 36,
            34, 36, 65, 36, 37, 38, 36, 38, 63, 36, 63, 65, 38, 39, 63, 39, 40, 41, 39, 41, 44, 39, 44, 46, 39, 46,
            62, 39, 62, 63, 41, 42, 44, 42, 43, 44, 44, 45, 46, 46, 47, 59, 46, 59, 62, 47, 48, 49, 47, 49, 58, 47,
            58, 59, 49, 50, 51, 49, 51, 52, 49, 52, 55, 49, 55, 58, 52, 53, 54, 52, 54, 55, 55, 56, 58, 56, 57, 58,
            59, 60, 62, 60, 61, 62, 63, 64, 65, 65, 66, 67, 65, 67, 69, 67, 68, 69, 69, 70, 71, 72, 73, 74, 74, 75,
            77, 75, 76, 77, 77, 78, 79, 80, 81, 82, 82, 83, 84, 82, 84, 86, 84, 85, 86, 87, 88, 90, 88, 89, 90
        });
        // w1279233925 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan T3=new Plan(17,new int[]{
            6869, 17717, 7519, 17807, 7439, 18397, 8539, 18547, 8619, 17957, 8859, 17987, 12429, 23007, 12239, 23497,
            13439, 23947, 13569, 23587, 20719, 26257, 20939, 24357, 19989, 24257, 19899, 25037, 13099, 22347, 9339,
            17097, 6989, 16787
        },new int[]{
            0, 1, 16, 1, 2, 4, 1, 4, 15, 1, 15, 16, 2, 3, 4, 4, 5, 15, 5, 6, 14, 5, 14, 15, 6, 7, 9, 6, 9, 14, 7, 8,
            9, 9, 10, 13, 9, 13, 14, 10, 11, 13, 11, 12, 13
        });
        // w544705393 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan T4=new Plan(20,new int[]{
            9093, -539, 11393, -259, 11613, -1329, 11713, -1549, 12023, -1929, 14863, -3519, 16323, -4769, 16493,
            -4969, 16763, -5529, 16973, -6149, 15233, -6369, 15473, -8339, 16463, -8259, 16783, -9379, 14273, -9639,
            13473, -8809, 12713, -7869, 12083, -6969, 11523, -5979, 9663, -4539
        },new int[]{
            0, 1, 2, 0, 2, 3, 0, 3, 19, 3, 4, 19, 4, 5, 18, 4, 18, 19, 5, 6, 10, 5, 10, 18, 6, 7, 10, 7, 8, 10, 8, 9,
            10, 10, 11, 15, 10, 15, 16, 10, 16, 17, 10, 17, 18, 11, 12, 13, 11, 13, 14, 11, 14, 15
        });
        // w37891817 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Radials=new Plan(61,new int[]{
            68930, 14410, 68630, 13600, 68410, 13190, 68110, 12820, 67710, 12510, 67330, 12310, 67100, 12050, 66980,
            11610, 66950, 9530, 66870, 9400, 66780, 9520, 66720, 10750, 66640, 11230, 66550, 11630, 66400, 11870,
            66170, 12070, 65450, 12320, 65000, 12580, 64680, 12850, 64380, 13230, 64160, 13650, 64010, 13800, 63800,
            13910, 63540, 13950, 62660, 13960, 61240, 13890, 61100, 13960, 61230, 14050, 63110, 14270, 63630, 14450,
            63820, 14590, 63940, 14760, 64290, 15690, 64520, 16040, 64810, 16340, 65620, 16890, 65750, 17080, 65810,
            17270, 65830, 17840, 65570, 19560, 65620, 19730, 65730, 19600, 66120, 17910, 66330, 17330, 66450, 17160,
            66620, 17010, 67370, 16750, 67760, 16540, 68060, 16300, 68340, 15980, 68640, 15460, 68790, 15310, 68990,
            15180, 69240, 15110, 70060, 15130, 71240, 15290, 71400, 15230, 71270, 15130, 70110, 14890, 69270, 14650,
            69070, 14550
        },new int[]{
            4, 1, 2, 2, 3, 4, 10, 8, 9, 8, 10, 11, 18, 16, 17, 16, 18, 19, 27, 25, 26, 24, 27, 28, 19, 33, 34, 46, 34,
            35, 41, 39, 40, 39, 41, 42, 1, 47, 49, 47, 48, 49, 57, 55, 56, 55, 57, 58, 16, 4, 5, 8, 11, 7, 33, 19, 20,
            25, 27, 24, 47, 34, 46, 39, 42, 38, 1, 49, 50, 55, 58, 54, 16, 34, 4, 12, 7, 11, 34, 16, 19, 23, 24, 28,
            36, 44, 35, 43, 38, 42, 33, 20, 32, 53, 54, 58, 14, 6, 13, 13, 7, 12, 22, 30, 21, 29, 23, 28, 38, 43, 37,
            0, 52, 60, 53, 58, 59, 7, 13, 6, 23, 29, 22, 37, 43, 36, 60, 53, 59, 15, 6, 14, 30, 22, 29, 44, 36, 43,
            53, 60, 52, 6, 15, 5, 31, 21, 30, 45, 35, 44, 52, 0, 51, 16, 5, 15, 4, 34, 1, 46, 35, 45, 47, 1, 34, 21,
            31, 20, 51, 0, 50, 32, 20, 31, 1, 50, 0
        });
        // w413226266 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Admin=new Plan(8,new int[]{
            56990, 11900, 55580, 11720, 55500, 12390, 53060, 12070, 52850, 13650, 55310, 13970, 55210, 14750, 56600,
            14930
        },new int[]{
            0, 1, 2, 2, 3, 4, 5, 6, 7, 5, 0, 2, 2, 4, 5, 0, 5, 7
        });
    }
}
