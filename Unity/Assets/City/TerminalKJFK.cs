using UnityEngine;

namespace ReCivil {
    // JFK Terminal 4, Terminal 5, TWA Flight Center and hotel.
    // See docs/kennedy-airport.md for architectural references and scope.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalKJFK : Form {
        public const double Lat=40.6398219,Lon=-73.7808867;
        const int Shell=0xedece5,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Road=0x5b5e5e;
        const int Window=16,Wall=18,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalKJFK(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var jfk=new TerminalKJFK(target,origin,radians,detail);
            jfk.TerminalFour();
            jfk.TerminalFive();
            jfk.Hotel();
            jfk.origin=origin+Rotate(P(270.6f,664.38f),radians);
            jfk.yaw=radians-1.47968f;
            jfk.FlightCenter();
        }
        public static bool Covers(float east,float north){
            if(east< -311 || east>737 || north< -529 || north>967.2f)return false;
            if(InTransit(east,north))return true;
            if(north<=528)return T4.Has(east,north)||TowerPlan.Has(east,north);
            return T5.Has(east,north) || Garage.Has(east,north) || TWA.Has(east,north) ||
                North.Has(east,north) || South.Has(east,north) || TubeN.Has(east,north) || TubeS.Has(east,north);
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

        void Under(Plan p,float h){
            var t=p.Top;
            for(int i=0;i<t.Length;i+=3)
                m.Tri(World(p.At(t[i],h)),World(p.At(t[i+2],h)),World(p.At(t[i+1],h)),Slate,Metal);
        }
        const int Ivory=0xeee9dc, Ink=0x263e50, Teal=0x468188, Drift=0xaab2b5, Cloud=0xe1e3e5;
        // The two elevated AirTrain guides pass through the T4 headhouse.
        // The model ends where the straight tangent leaves the terminal site.
        static readonly float[] WestCurb={-71.5f,78.2f,-101,78.1f,-132,78,-149,83,-163,92,-176,104};
        static readonly float[] EastCurb={86.5f,80.6f,111,80.9f,134,81,157,81,179,81,196,82,210,85};
        static bool OnRoad(float[] p,float x,float z){
            for(int i=2;i<p.Length;i+=2){
                float a=p[i-2],b=p[i-1],dx=p[i]-a,dz=p[i+1]-b;
                float t=Mathf.Clamp01(((x-a)*dx+(z-b)*dz)/(dx*dx+dz*dz));
                float u=x-a-t*dx,v=z-b-t*dz;
                if(u*u+v*v<46)return true;
            }
            return false;
        }
        static bool InTransit(float east,float north){
            float a=east+105,b=north-411;
            float c=Mathf.Cos(FourYaw),s=Mathf.Sin(FourYaw);
            float x=a*c+b*s,z=b*c-a*s;
            if(x< -208||x>220||z<37||z>112)return false;
            return (x>=-201&&x<=190&&(Mathf.Abs(z-44)<3.45f||Mathf.Abs(z-58)<3.45f))||
                (x>=-72&&x<=87&&z>65&&z<87)||OnRoad(WestCurb,x,z)||OnRoad(EastCurb,x,z);
        }
        static Vector3 CurbOffset(float[] p,int i){
            Vector3 v=P(p[i],p[i+1]);
            if(i==0)return P(0,p[0]<0?1:-1);
            if(i==p.Length-2)return -Left((v-P(p[i-2],p[i-1])).normalized);
            Vector3 a=-Left((v-P(p[i-2],p[i-1])).normalized);
            Vector3 b=-Left((P(p[i+2],p[i+3])-v).normalized);
            return (a+b)/(1+Vector3.Dot(a,b));
        }
        static Vector3 CurbPoint(float[] p,int i){
            float t=i/(p.Length-2f);
            return V(p[i],6.08f-5.91f*t*t*(3-2*t),p[i+1]);
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            Vector3 Four(Vector3 p)=>P(-105,411)+Rotate(p,FourYaw);
            deck.Span(Four(V(-71.8f,6.08f,76.6f)),Four(V(86.68f,6.08f,76.6f)),19);
            foreach(var p in new[]{WestCurb,EastCurb}){
                for(int i=2;i<p.Length;i+=2){
                    var a=CurbPoint(p,i-2);var b=CurbPoint(p,i);
                    var v=CurbOffset(p,i-2)*6.54f;var w=CurbOffset(p,i)*6.54f;
                    deck.Quad(Four(a-v),Four(b-w),Four(b+w),Four(a+v));
                }
            }
            for(int k=0;k<44;k++){
                float a=-.428f+1.11f*k/44,b=-.428f+1.11f*(k+1)/44;
                deck.Quad(JetArc(147.19f,5.96f,a),JetArc(147.19f,5.96f,b),JetArc(161,5.96f,b),JetArc(161,5.96f,a));
            }
            return deck.Graded(origin,RoadFloor.Levels.Second);
        }
        void Transit(){
            foreach(var p in new[]{WestCurb,EastCurb}){
                for(int i=2;i<p.Length;i+=2){
                    Vector3 a=CurbPoint(p,i-2),b=CurbPoint(p,i);
                    Vector3 v=CurbOffset(p,i-2)*6.54f,w=CurbOffset(p,i)*6.54f;
                    Roof(a-v,b-w,b+w,a+v,Road,Stone);
                    Quad(a+v-U*.79f,b+w-U*.79f,b-w-U*.79f,a-v-U*.79f,Warm,Stone);
                    Quad(a-v-U*.79f,b-w-U*.79f,b-w+U*.65f,a-v+U*.65f,Drift,Stone);
                    Quad(b+w-U*.79f,a+v-U*.79f,a+v+U*.65f,b+w+U*.65f,Drift,Stone);
                    if(b.y>1.01f)Rod(V(b.x,-1.84f,b.z),b-U*.42f,.87f,Concrete,near?9:5);
                    if(!near)continue;
                    for(int sign=-1;sign<=1;sign+=2){
                        Rod(a+v*sign+U*.62f,b+w*sign+U*.62f,.15f,Light,6);
                        Rod(a+v*(.92f*sign)+U*.021f,b+w*(.92f*sign)+U*.021f,.079f,Ivory,4);
                    }
                    int dashes=Mathf.RoundToInt((b-a).magnitude/6.2f);
                    for(int j=0;j<dashes;j++){
                        Vector3 s=Vector3.Lerp(a,b,j/(float)dashes)+U*.061f;
                        Vector3 q=Vector3.Lerp(a,b,(j+.49f)/dashes)+U*.061f;
                        Rod(s,q,.087f,Cloud,4);
                    }
                }
            }
            foreach(int side in new[]{-1,1}){
                float start=side<0?-71.54f:86.23f;
                float end=side<0?-201:190;
                foreach(float z in new[]{44f,58f}){
                    float x=(start+end)*.5f,w=Mathf.Abs(end-start);
                    Box(w,4.37f,8.17f,9.34f,Concrete,Stone,x,z);
                    Box(w,4.16f,9.34f,9.56f,Slate,Metal,x,z);
                    for(int k=-1;k<=1;k+=2){
                        Box(w,.31f,9.56f,10.44f,Seam,Stone,x,z+1.93f*k);
                        if(near)Box(w,.17f,9.56f,9.77f,Light,Metal,x,z+.85f*k);
                    }
                    // An end portal through the terminal wall, with dark reveal,
                    // returns and the entering guide rails above the baggage floor.
                    Box(1.28f,5.29f,9.41f,13.83f,Ink,Metal,start+side*.54f,z);
                    Box(2.82f,5.87f,13.83f,14.36f,Seam,Metal,start+side*1.29f,z);
                }
                for(int j=1;j<=5;j++){
                    float x=Mathf.Lerp(start,end,j/5f);
                    Box(2.47f,16.52f,7.24f,8.23f,Light,Stone,x,51);
                    Rod(V(x,-2.7f,51),V(x,7.42f,51),.91f,Concrete,near?10:5);
                    if(near)for(int k=-1;k<=1;k+=2)
                        Rod(V(x,4.71f,51),V(x,7.71f,51+5.23f*k),.41f,Concrete,7);
                }
            }
        }
        // Low curbs and a crossing at Idlewild Drive. The gently tapered beds
        // run between the two surveyed service branches, clear of the drop-off lane.
        void Forecourt(){
            foreach(int side in new[]{-1,1}){
                int count=near?12:6;
                float from=side<0?644:669,to=side<0?658:689;
                Vector3 last=Vector3.zero,u=Vector3.zero;
                for(int i=0;i<=count;i++){
                    float t=i/(float)count,z=Mathf.Lerp(from,to,t);
                    float x=side<0?234.87f-.06f*(652-z)*(652-z)*.64f:
                        234.3f-.265f*(z-675)-.011f*(z-675)*(z-675);
                    float w=1.91f-.995f*Mathf.Pow(Mathf.Abs(2*t-1),6);
                    Vector3 c=P(x,z),d=Vector3.right*w;
                    if(i>0){
                        Vector3 a=last-u,b=c-d,g=c+d,h=last+u;
                        Roof(At(a,.242f),At(b,.242f),At(g,.242f),At(h,.242f),0x655a46,Stone);
                        Skin(a,b,-.39f,.34f,Light,Stone);Skin(g,h,-.39f,.34f,Light,Stone);
                        if(near){
                            Rod(At(a,.31f),At(b,.31f),.14f,Ivory,6);
                            Rod(At(g,.31f),At(h,.31f),.14f,Ivory,6);
                        }
                    }
                    if(i==0||i==count)Drum(near?12:6,w,w,-.27f,.34f,Light,Stone,c.x,c.z);
                    last=c;u=d;
                }
            }
            if(!near)return;
            for(int i=0;i<15;i++){
                float x=222.8f+1.9f*i;
                Vector3 a=P(x,660.79f+(x-236)*.084f),b=a+P(-.41f,5.12f);
                Roof(At(a,.086f),At(b,.086f),At(b+Vector3.right*.58f,.086f),At(a+Vector3.right*.58f,.086f),Shell,Paint);
            }
            foreach(float z in new[]{658f,669f}){
                float x=z<660?233.37f:235.46f;
                Rod(V(x,.11f,z),V(x,5.88f,z),.098f,Alloy,7);
                Box(.39f,1.17f,4.54f,5.87f,Ink,Metal,x,z);
                foreach(int k in new[]{-1,1})
                    Box(.11f,.73f,4.81f,5.56f,k<0?0xb9634b:0xd79a56,Paint,x+k*.18f,z);
            }
        }

        // Return lips and external gantries give the airport's service
        // galleries a stepped edge at the apron, including on approach.
        void ServiceBay(Vector3 a,Vector3 b,float half,float tall){
            Vector3 d=(b-a).normalized,n=Left(d);
            float span=(b-a).magnitude;
            foreach(int side in new[]{-1,1}){
                Vector3 p=a+n*side*(half-.47f),q=b+n*side*(half-.47f);
                float az=Mathf.Atan2(d.z,d.x);
                Vector3 m=(p+q)*.5f;
                Box(span,.72f,tall+.36f,tall+.95f,Light,Metal,m.x,m.z,az);
                if(!near)continue;
                int steps=Mathf.Max(1,Mathf.FloorToInt(span/25));
                for(int j=0;j<steps;j++){
                    Vector3 v=Vector3.Lerp(p,q,(j+.5f)/steps);
                    Vector3 c=v+n*side*.79f;
                    float h=tall-.65f;
                    Rod(At(c,10.19f),At(c,tall+.87f),.18f,Seam,5);
                    Rod(At(c,h),At(c-d*3.21f,tall+.52f),.119f,Light,4);
                    Rod(At(c,h),At(c+d*3.21f,tall+.52f),.119f,Light,4);
                }
            }
            if(!near)return;
            int groups=Mathf.FloorToInt(span/59f);
            for(int j=0;j<groups;j++){
                Vector3 p=Vector3.Lerp(a,b,(j+.63f)/groups);
                float az=Mathf.Atan2(d.z,d.x);
                Box(12.04f,5.15f,tall+.78f,tall+1.48f,Alloy,Rib,p.x,p.z,az);
                Box(12.51f,5.47f,tall+1.48f,tall+1.77f,Shell,Metal,p.x,p.z,az);
                for(int i=-1;i<=1;i++){
                    Vector3 vent=p+d*(i*3.62f);
                    Drum(10,1.46f,1.46f,tall+1.77f,tall+2.18f,Seam,Metal,vent.x,vent.z);
                    Drum(10,1.19f,1.19f,tall+2.18f,tall+2.25f,Slate,Rib,vent.x,vent.z);
                }
                Vector3 exit=p+n*(j%2==0?1:-1)*6.03f;
                Box(7.36f,2.41f,tall+.51f,tall+1.38f,Blue,Wall,exit.x,exit.z,az);
                Box(7.7f,2.68f,tall+1.38f,tall+1.64f,Light,Metal,exit.x,exit.z,az);
            }
        }
        void T4Details(){
            ServiceBay(P(-212,303),P(-34,-22),11.7f,13.36f);
            ServiceBay(P(-32,-46),P(1,-331),11.7f,13.54f);
            ServiceBay(P(4,-343),P(26,-522),10.3f,13.26f);
            ServiceBay(P(39,440),P(201,345),10.2f,13.48f);
            ServiceBay(P(204,341),P(251,259),9.7f,13.21f);
        }
        void T5Details(){
            ServiceBay(P(204,881),P(334,805),13.57f,12.97f);
            ServiceBay(P(341,795),P(477,684),16.7f,12.97f);
            ServiceBay(P(508,668),P(734,665.78f),12.3f,12.59f);
            ServiceBay(P(404,558),P(486,664),14.2f,13.12f);
        }
        // Projecting curbside shed and full-depth sill of the T4 transfer hall.
        void T4Curb(){
            const float x0=-71.8f,x1=86.68f;
            Box(x1-x0,19.42f,5.26f,6.06f,Concrete,Stone,(x0+x1)*.5f,76.63f);
            Box(x1-x0,.59f,6.1f,6.83f,Light,Stone,(x0+x1)*.5f,85.78f);
            Box(x1-x0,.37f,6.16f,6.28f,Alloy,Metal,(x0+x1)*.5f,69.6f);
            if(!near)return;
            // The articulated inner supports sit below the glazed fascia.
            for(int i=0;i<9;i++){
                float x=x0+8.85f+i*17.65f;
                Box(4.81f,1.59f,6.15f,10.15f,Smoke,Wall,x,67.75f);
                Box(5.65f,2.31f,10.15f,10.41f,Light,Metal,x,67.97f);
                Rod(V(x,6.15f,68.59f),V(x,10.2f,68.59f),.111f,Seam,4);
                Box(.52f,1.31f,6.19f,9.96f,Alloy,41,x-3.23f,68);
                for(int j=0;j<3;j++){
                    float a=x-7.55f+j*5.55f;
                    Box(3.69f,.162f,6.094f,6.14f,Cloud,Paint,a,82.32f);
                }
            }
            for(int i=0;i<5;i++){
                float x=x0+13.18f+i*32.47f;
                Vector3 p=V(x,ArcHeight(.784f)+.07f,53.7f);
                Box(6.6f,3.43f,p.y-.51f,p.y+1.04f,Smoke,Wall,p.x,p.z);
                Box(7.42f,4.16f,p.y+1.04f,p.y+1.32f,Seam,Rib,p.x,p.z);
            }
            for(int s=-1;s<=1;s+=2){
                float x=s<0?x0-.19f:x1+.19f;
                for(int j=0;j<6;j++){
                    float y=11.41f+j*1.47f;
                    Box(.35f,118.2f,y,y+.15f,Slate,Metal,x,4);
                }
                for(int j=0;j<6;j++){
                    float z=70.8f+j*2.42f;
                    Box(1.72f,.17f,6.095f,6.154f,Ivory,Paint,x-s*3.26f,z);
                }
            }
        }
        const float Gate=10.18f;
        // Keep narrow gangways at boarding level. Separate recessed polygons
        // define the baggage floor under the wider concourse sections.
        void Apron(Plan upper,Plan lower){
            Cover(upper,Gate,Drift);
            if(near)Under(upper,4.45f);
            for(int i=0;i<upper.Count;i++){
                var a=upper.At(i);var b=upper.At(upper.Next(i));
                if(!near){Skin(a,b,4.45f,Gate,Blue,Window);continue;}
                Skin(a,b,4.45f,5.42f,Cloud,Rib);
                Skin(a,b,5.42f,8.99f,Smoke,Window);
                Skin(a,b,8.99f,9.65f,Ink,Metal);
                Skin(a,b,9.65f,Gate,Light,Metal);
                float l=(b-a).magnitude;
                if(l<4)continue;
                var u=(b-a)/l;var n=Left(u);
                var x=At(a,9.12f);var y=At(b,9.12f);
                Roof(x,y,y+n*.87f,x+n*.87f,Alloy,Metal,true);
                int steps=Mathf.CeilToInt(l/6.72f);
                for(int j=0;j<steps;j++){
                    var p=Vector3.Lerp(a,b,(j+.5f)/steps)+n*.125f;
                    Rod(At(p,5.31f),At(p,9.68f),.115f,Light,4);
                }
            }
            for(int i=0;i<lower.Count;i++){
                var a=lower.At(i);var b=lower.At(lower.Next(i));
                Skin(a,b,-.99f,4.45f,near?Warm:Concrete,Stone);
                if(!near)continue;
                var u=b-a;var n=Left(u.normalized);
                int count=Mathf.FloorToInt(u.magnitude/19.6f);
                for(int j=0;j<count;j++){
                    var pt=Vector3.Lerp(a,b,(j+.5f)/count)+n*.12f;
                    var e=u.normalized*2.35f;
                    Skin(pt-e,pt+e,.06f,3.72f,Slate,Rib);
                    Skin(pt-e,pt-e*.85f,.16f,3.92f,Alloy,Metal);
                    Rod(pt+e,At(pt+e,4.6f),.209f,Concrete,6);
                }
            }
        }
        void Collar(float x,float z){
            Drum(near?16:8,2.14f,2.14f,4.23f,Gate+.15f,Blue,Window,x,z);
            if(!near)return;
            Drum(16,2.35f,2.35f,9.3f,Gate+.39f,Seam,Metal,x,z);
            Rod(V(x,-.7f,z),V(x,4.42f,z),.551f,Concrete,9);
        }
        void Strip(Vector3 p,Vector3 q,float w,float baseY,float h,float crown,int col){
            var axis=(q-p).normalized;var lateral=Left(axis);
            var a=p-lateral*w;var b=p+lateral*w;var c=q+lateral*w;var d=q-lateral*w;
            Skin(a,b,baseY,h,col,Window);Skin(b,c,baseY,h,col,Window);
            Skin(c,d,baseY,h,col,Window);Skin(d,a,baseY,h,col,Window);
            Roof(At(a,baseY),At(b,baseY),At(c,baseY),At(d,baseY),Slate,Metal,true);
            int n=near?8:4;
            for(int i=0;i<n;i++){
                float s=2f*i/n-1,t=2f*(i+1)/n-1;
                var k=lateral*(w*s);var v=lateral*(w*t);
                float h1=h+.56f+crown*(1-s*s);float h2=h+.56f+crown*(1-t*t);
                var x=At(p+k,h1);var y=At(p+v,h2);
                var z=At(q+v,h2);var f=At(q+k,h1);
                Roof(x,y,z,f,Seam,Rib);
                Quad(At(p+k,h),At(p+v,h),y,x,Light,Metal);
                Quad(At(q+v,h),At(q+k,h),f,z,Light,Metal);
                if(i==0)Skin(q+k,p+k,h,h1,Light,Paint);
                if(i==n-1)Skin(p+v,q+v,h,h2,Light,Paint);
            }
            if(!near)return;
            int spans=Mathf.CeilToInt((q-p).magnitude/8.3f);
            for(int j=0;j<spans;j++){
                var x=Vector3.Lerp(p,q,(j+.5f)/spans);
                for(int sign=-1;sign<=1;sign+=2){
                    var s=x+lateral*(sign*(w+.13f));
                    Rod(At(s,baseY),At(s,h+.42f),.145f,Light);
                }
            }
        }
        const float FourYaw=.5073f;
        void TerminalFour(){
            Apron(T4,FourBase);
            T4Details();
            Collar(-51.78f,-239.66f);Collar(215.99f,384.7f);
            Strip(P(-212,303),P(-34,-22),11.7f,Gate,13.36f,.71f,Blue);
            Strip(P(-32,-46),P(1,-331),11.7f,Gate,13.54f,.62f,Sea);
            Strip(P(4,-343),P(26,-522),10.3f,Gate,13.26f,.58f,Blue);
            Strip(P(39,440),P(201,345),10.2f,Gate,13.48f,.81f,Smoke);
            Strip(P(204,341),P(251,259),9.7f,Gate,13.21f,.74f,Blue);
            var saved=origin;float turn=yaw;
            origin=World(P(-105,411));yaw=turn+FourYaw;
            Strip(P(-163,-34),P(145,-34),28.7f,Gate,17.64f,2.19f,Blue);
            Barrel();
            T4Curb();
            Transit();
            Control();
            origin=saved;yaw=turn;
        }
        const int Sea=0x567883;
        static float ArcHeight(float t)=>29.7f-8.88f*t*t;
        // The curving three-storey T4 hall has five distinct north-south
        // skylight strips, joined by a transverse high-level glazed band.
        void Barrel(){
            int div=near?28:12;
            const float x0=-71.8f,x1=86.68f;
            for(int i=0;i<div;i++){
                float a=i*2f/div-1,b=(i+1)*2f/div-1;
                float z=a*63+4,w=b*63+4;
                float h=ArcHeight(a),k=ArcHeight(b);
                var p=V(x0,h,z);var q=V(x0,k,w);var d=Vector3.right*(x1-x0);
                Roof(p,q,q+d,p+d,Cloud,Rib);
                var u=U*1.16f;
                Quad(p-u,q-u,q,p,Shell,Paint);
                Quad(q+d-u,p+d-u,p+d,q+d,Shell,Paint);
                Quad(V(x0,Gate,z),V(x0,Gate,w),q-u,p-u,Sea,Wall);
                Quad(V(x1,Gate,w),V(x1,Gate,z),p+d-u,q+d-u,Sea,Wall);
                if(!near)continue;
                Rod(p,q,.15f,Light,5);Rod(p+d,q+d,.15f,Light,5);
                Rod(V(x0-.16f,Gate,z),p-u,.147f,Alloy,4);
                Rod(V(x1+.16f,Gate,z),p+d-u,.147f,Alloy,4);
                for(int j=0;j<5;j++){
                    var offset=Vector3.right*(7.21f+35.82f*j);
                    var c=p+offset+U*.68f;var e=q+offset+U*.68f;
                    var half=Vector3.right*2.91f;
                    Roof(c-half,e-half,e+half,c+half,Ice,Wall);
                    Rod(c-half,e-half,.276f,Light,5);
                    Rod(c+half,e+half,.276f,Light,5);
                    Rod(c-half,c+half,.061f,Shell);
                    if(i%2==0)Rod(c,e,.073f,Alloy);
                }
            }
            Skin(P(x0,67),P(x1,67),Gate,20.84f,Smoke,Wall);
            Skin(P(x1,-59),P(x0,-59),Gate,20.84f,Blue,Window);
            var back=V(x0,ArcHeight(-.69f)+.42f,-39.5f);
            var side=Vector3.right*(x1-x0);
            var step=V(0,1.12f,6);
            Roof(back,back+step,back+step+side,back+side,Ice,Wall);
            if(near){
                Rod(back,back+side,.21f,Light,6);
                Rod(back+step,back+step+side,.21f,Light,6);
                for(int i=0;i<=38;i++){
                    var a=back+side*(i/38f);Rod(a,a+step,.092f,Alloy);
                    var p=P(x0+(x1-x0)*i/38f,67.16f);
                    Rod(At(p,Gate),At(p,20.73f),.166f,Light);
                }
                for(int i=0;i<4;i++){
                    float x=-46.6f+35.8f*i;
                    Box(5.7f,6.34f,27.89f,29.43f,Slate,Metal,x,-22);
                    Drum(18,2.17f,2.25f,29.43f,29.91f,Steel,Metal,x,-22);
                }
            }
            for(int j=0;j<2;j++){
                float h=j==0?6.1f:12.7f;
                var p=V(x0,h,67.1f);var q=V(x1,h,67.1f);
                var v=V(0,j==0?0:1.69f,j==0?19:13.6f);
                Roof(p,q,q+v,p+v,j==0?Road:Shell,j==0?Stone:Metal,true);
                Quad(p+v-U*.72f,q+v-U*.72f,q+v,p+v,Seam,Metal);
                int n=near?14:8;
                for(int i=0;i<n;i++){
                    var x=Vector3.Lerp(p,q,(i+.5f)/n)+Vector3.forward*5.78f;
                    Rod(x-U*(j==0?6.8f:6.6f),x+U*(j==0?0:.83f),j==0?.6f:.27f,Light,near?8:4);
                    if(near && j==1)for(int sign=-1;sign<=1;sign+=2)
                        Rod(x-U*1.75f,x+V(sign*3.84f,1.68f,6.84f),.175f,Shell,5);
                }
            }
        }
        void Control(){
            // w284907735 includes the operations plinth and enclosed access gallery.
            const float x=6.46f,z=-120.83f;
            Strip(P(6.68f,-62.7f),P(6.61f,-119),2.13f,5.38f,9.36f,.24f,Smoke);
            if(near)for(int i=0;i<3;i++)Rod(V(6.67f,-.64f,-75-16*i),V(6.67f,5.52f,-75-16*i),.64f,Warm,10);
            Loft(Rect(33.2f,37.6f,-1,x,-138.3f),Rect(33.2f,37.6f,6.42f,x,-138.3f),Concrete,Stone);
            Loft(Rect(33.4f,37.8f,6.42f,x,-138.3f),Rect(33.4f,37.8f,9.57f,x,-138.3f),Smoke,Window);
            Box(34.5f,38.45f,9.57f,10.34f,Shell,Rib,x,-138.3f);
            Box(12.9f,8,-.5f,6.78f,Seam,Stone,x,-160.1f);
            Loft(Rect(11.8f,12.4f,-.71f,x,z),Rect(10.64f,11.1f,84.9f,x,z),Light,Stone);
            // The two projecting staff levels are offset, with a wraparound deck.
            Loft(Rect(11.64f,9,36.88f,x,-130.48f),Rect(14.8f,13,39.75f,x,-131.2f),Alloy,Metal);
            Box(14.8f,13,39.75f,42.47f,Smoke,Window,x,-131.2f);
            Box(15.42f,13.47f,42.47f,43.04f,Light,Metal,x,-131.2f);
            Loft(Rect(22.48f,14.9f,72.32f,x,-123.47f),Rect(26.12f,17.8f,75.59f,x,-123.47f),Steel,Metal);
            Box(26.12f,17.8f,75.59f,83.82f,Slate,Wall,x,-123.47f);
            Box(26.56f,18.3f,83.82f,84.9f,Light,Metal,x,-123.47f);
            if(near){
                for(int j=0;j<3;j++){
                    float h=75.76f+j*2.75f;
                    Box(26.47f,18.12f,h,h+.31f,Seam,Metal,x,-123.47f);
                }
                for(int k=-1;k<=1;k+=2){
                    var a=V(x+k*5.85f,9.68f,z+6.21f);var b=V(x+k*5.42f,72.55f,z+5.81f);
                    Rod(a,b,.31f,Shell,7);
                    for(int i=0;i<8;i++){
                        float z0=-115.07f-2.34f*i;
                        Rod(V(x+k*13.18f,75.58f,z0),V(x+k*13.18f,83.85f,z0),.141f,Light,6);
                    }
                }
            }
            int n=near?24:12;
            Drum(n,5.36f,6.38f,84.89f,86.23f,Charcoal,Metal,x,z);
            Drum(12,5.43f,6.22f,86.24f,90.27f,Ink,Wall,x,z);
            Drum(n,6.24f,5.46f,90.27f,91.23f,Light,Metal,x,z);
            Drum(n,2.71f,2.45f,91.23f,93.06f,Slate,Metal,x,z);
            Drum(n,2.63f,2.63f,93.06f,94.58f,Ivory,Paint,x,z);
            Rod(V(x,94.4f,z),V(x,97.84f,z),.098f,Steel,near?8:4);
            if(!near)return;
            for(int i=0;i<12;i++){
                float a=i*Mathf.PI/6;
                Rod(P(x,z)+Polar(5.56f,86.19f,a),P(x,z)+Polar(6.32f,90.36f,a),.094f,Light,6);
                if(i%2==0)Rod(P(x,z)+Polar(5.11f,91.06f,a),P(x,z)+Polar(5.11f,93.17f,a),.061f,Alloy);
            }
        }
        static Vector3 JetArc(float r,float h,float a)=>P(200.32f,644.52f)+Polar(r,h,a);
        void TerminalFive(){
            Apron(T5,FiveBase);
            // A fixed vestibule joins the one gate root several metres beyond
            // the surveyed diagonal. The movable loading bridge stays independent.
            Strip(P(369.48f,799.8f),P(376.79f,808.85f),2.51f,4.62f,9.67f,.43f,Blue);
            Collar(376.79f,808.85f);
            Strip(P(204,881),P(334,805),13.57f,Gate,12.97f,.6f,Blue);
            Strip(P(341,795),P(477,684),16.7f,Gate,12.97f,.6f,Sea);
            Strip(P(508,668),P(734,665.78f),12.3f,Gate,12.59f,.54f,Blue);
            Strip(P(404,558),P(486,664),14.2f,Gate,13.12f,.83f,Slate);
            Strip(P(423,618),P(455,681),24.11f,Gate,14.42f,.73f,Blue);
            int count=near?44:17;
            // The concave front of Gensler's departure hall faces Saarinen.
            // A wide projecting dark roof follows the changing curb direction.
            for(int k=0;k<count;k++){
                float a=-.428f+1.11f*k/count,b=-.428f+1.11f*(k+1)/count;
                var p=JetArc(163,Gate,a);var q=JetArc(163,Gate,b);
                var x=JetArc(159.58f,18.21f,a);var y=JetArc(159.58f,18.21f,b);
                var u=JetArc(211,Gate,a);var v=JetArc(211,Gate,b);
                var s=JetArc(211,17.39f,a);var t=JetArc(211,17.39f,b);
                Quad(p,q,y,x,Teal,Wall);Quad(v,u,s,t,Smoke,Wall);
                if(k==0)Quad(u,p,x,s,Smoke,Wall);
                if(k==count-1)Quad(q,v,t,y,Smoke,Wall);
                int n=near?9:4;
                for(int j=0;j<n;j++){
                    float f=(float)j/n,g=(j+1f)/n;
                    var m=RoofArc(a,f);var l=RoofArc(b,f);
                    var end=RoofArc(a,g);var other=RoofArc(b,g);
                    Roof(m,l,other,end,0x536271,Rib);
                    if(k==0)Quad(end-U*.91f,m-U*.91f,m,end,Light,Metal);
                    if(k+1==count)Quad(l-U*.91f,other-U*.91f,other,l,Light,Metal);
                    if(j==0)Quad(m-U*.97f,l-U*.97f,l,m,Slate,Metal);
                    if(j==n-1)Quad(other-U*.95f,end-U*.95f,end,other,Slate,Metal);
                    if(near && k%2==0)Rod(m,end,.102f,Alloy);
                }
                var f1=JetArc(161.1f,12.78f,a);var f2=JetArc(161.1f,12.78f,b);
                var d1=JetArc(152.62f,13.08f,a);var d2=JetArc(152.62f,13.08f,b);
                Roof(f1,f2,d2,d1,Light,Metal,true);
                Quad(d1-U*.41f,d2-U*.41f,d2,d1,Shell,Paint);
                var edge=JetArc(147.19f,5.96f,a);var next=JetArc(147.19f,5.96f,b);
                Roof(edge,next,JetArc(161,5.96f,b),JetArc(161,5.96f,a),Road,Stone,true);
                Quad(edge-U*.76f,next-U*.76f,next+U*.55f,edge+U*.55f,Warm,Stone);
                if(!near)continue;
                Rod(p,x,.157f,Cloud,5);
                Rod(u,s,.113f,Light);
                Rod(d1,f1,.126f,Light);
                Rod(d1,JetArc(159.78f,17.46f,a),.091f,Light);
                if(k%3==0&&Mathf.Abs(a+.323f)>.045f&&Mathf.Abs(a-.582f)>.045f){
                    var leg=JetArc(155.5f,0,a);
                    Rod(At(leg,-.61f),At(leg,5.86f),.61f,Concrete,9);
                    Rod(At(leg,5.97f),At(leg,13.06f),.22f,Light,8);
                    Rod(At(leg,10.44f),d1,.16f,Steel,6);
                    var roof=JetArc(204.2f,18.77f,a);
                    var raised=roof+U*1.48f;
                    var w=Polar(4.25f,0,a);var z=Left(w)*.57f;
                    Roof(roof-w-z,raised-w+z,raised+w+z,roof+w-z,Seam,Rib);
                    Quad(roof-w+z,roof+w+z,raised+w+z,raised-w+z,Smoke,Wall);
                }
            }
            T5Details();
            Parking();
        }
        static Vector3 RoofArc(float a,float k)=>JetArc(155.46f+56.74f*k,19.17f-.76f*k+1.51f*Mathf.Sin(k*Mathf.PI),a);
        void Parking(){
            Cover(Garage,17.68f,Drift);
            for(int i=0;i<Garage.Count;i++){
                var a=Garage.At(i);var b=Garage.At(Garage.Next(i));
                if(!near){Skin(a,b,-.76f,17.68f,Slate,Rib);continue;}
                var u=(b-a).normalized;var n=Left(u);
                // Recessed dark inner wall, daylight slots, slab noses and real piers.
                Skin(a-n*1.07f,b-n*1.07f,-.85f,17.62f,Ink,Rib);
                for(int j=0;j<5;j++){
                    float h=3.53f*(j+1);
                    Skin(a,b,h-1.16f,h+.34f,Light,Stone);
                    Roof(At(a,h+.34f),At(b,h+.34f),At(b-n*1.14f,h+.34f),At(a-n*1.14f,h+.34f),Drift,Stone);
                    Roof(At(a,h-1.16f),At(b,h-1.16f),At(b-n*1.14f,h-1.16f),At(a-n*1.14f,h-1.16f),Slate,Stone,true);
                }
                int count=Mathf.CeilToInt((b-a).magnitude/8.5f);
                for(int j=0;j<count;j++){
                    var point=Vector3.Lerp(a,b,j/(float)count)-n*.53f;
                    Rod(At(point,-.65f),At(point,17.69f),.53f,Warm,4);
                    if(j%3==0){
                        Rod(At(point,17.51f),At(point,22.15f),.067f,Steel);
                        Rod(At(point-u*.47f,22.15f),At(point+u*.47f,22.15f),.156f,Light,5);
                    }
                }
            }
        }
        // The low headhouse has two sweeping check-in wings. Its shell and
        // entrance use a different coordinate system from the surveyed curb.
        void Hotel(){
            Cover(Annex,4.47f,0xc9c4b8);
            for(int j=0;j<Annex.Count;j++){
                Vector3 a=Annex.At(j),b=Annex.At(Annex.Next(j));
                float len=(b-a).magnitude;
                if(!near){Skin(a,b,-2.6f,4.47f,Light,Stone);continue;}
                Skin(a,b,-2.6f,.4f,Concrete,Stone);
                Skin(a,b,.4f,3.68f,Ivory,Paint);
                Skin(a,b,3.68f,4.47f,Shell,Stone);
                if(len<4)continue;
                int bays=Mathf.Max(1,Mathf.RoundToInt(len/7.4f));
                Vector3 u=(b-a)/len,n=Left(u);
                for(int i=0;i<bays;i++){
                    Vector3 p=Vector3.Lerp(a,b,(i+.5f)/bays)+n*.065f;
                    Vector3 d=u*Mathf.Min(len/bays*.29f,1.55f);
                    Skin(p-d,p+d,.62f,3.19f,GlassBlue,Wall);
                    Skin(p-d+n*.05f,p+d+n*.05f,3.05f,3.37f,Seam,Metal);
                    Rod(p+U*.53f,p+U*3.18f,.079f,Shell,4);
                }
            }
            Forecourt();
            CurbWing(true);CurbWing(false);
            Rooms(North,true);
            Rooms(South,false);
            Tube(P(288.47f,696.29f),P(337.66f,733.14f));
            Tube(P(294.31f,638.57f),P(355.82f,591.63f));
        }
        static Vector3 Curb(bool north,float t){
            float a=north?.17f+t*.454f:-.134f-t*.43f;
            return P(123.2f+125.5f*Mathf.Cos(a),661.16f+126.7f*Mathf.Sin(a));
        }
        void CurbWing(bool north){
            int n=near?23:8;
            for(int i=0;i<n;i++){
                float u=(float)i/n,v=(i+1f)/n;
                Vector3 a=Curb(north,u),b=Curb(north,v);
                float ha=5.08f+u*u*.66f,hb=5.08f+v*v*.66f;
                Vector3 p=V(-4.31f,.19f,north?1.42f:-1.42f);
                Vector3 x=At(a,ha),y=At(b,hb);
                Vector3 g=x+p,h=y+p;
                Roof(x+Vector3.right*3.8f,g,h,y+Vector3.right*3.8f,Ivory,Stone,true);
                if(north)Quad(g-U*.41f,h-U*.41f,h,g,Shell,Stone);
                else Quad(h-U*.41f,g-U*.41f,g,h,Shell,Stone);
                if(north)Quad(y+Vector3.right*3.8f-U*1.42f,x+Vector3.right*3.8f-U*1.42f,x+Vector3.right*3.8f,y+Vector3.right*3.8f,Ivory,Stone);
                else Quad(x+Vector3.right*3.8f-U*1.42f,y+Vector3.right*3.8f-U*1.42f,y+Vector3.right*3.8f,x+Vector3.right*3.8f,Ivory,Stone);
                if(i!=n-1)continue;
                // The eave curls to grade in a heavy tapered return.
                Vector3 foot=b+V(.7f,-.32f,north?3.92f:-3.92f);
                for(int j=0;j<5;j++){
                    float t=j*.2f,s=t+.2f;
                    Vector3 c=Vector3.Lerp(h,foot,t*t)+V(.11f*t,0,(north?1:-1)*2.1f*t);
                    Vector3 d=Vector3.Lerp(h,foot,s*s)+V(.11f*s,0,(north?1:-1)*2.1f*s);
                    Vector3 w=V(6.5f,0,0);
                    Roof(c,c+w,d+w,d,Ivory,Stone,true);
                }
            }
        }
        void Rooms(Plan plan,bool north){
            // Contrasting limestone end walls and bronze fins interrupt the
            // hotel glass at a much closer rhythm than the terminal windows.
            const float crown=22.17f;
            Cover(plan,crown,Drift);
            for(int i=0;i<plan.Count;i++){
                Vector3 a=plan.At(i),b=plan.At(plan.Next(i)),d=b-a;
                float len=d.magnitude;
                Vector3 u=d/len,n=Left(u);
                bool endWall=north?(a.x<228&&b.x<228||a.x>300&&b.x>300&&Mathf.Abs(d.z)<8&&a.z<725&&b.z<725)
                                  :(a.x<262&&b.x<262||a.z>606&&b.z>606&&a.x>310&&b.x>310);
                if(endWall){
                    Skin(a,b,-2,crown+.44f,Ivory,Rib);
                    continue;
                }
                Skin(a,b,-2,2.05f,Charcoal,Wall);
                Skin(a,b,2.05f,crown,0x30434b,Window);
                Skin(a,b,crown,crown+.52f,Seam,Metal);
                if(!near)continue;
                for(int j=0;j<=6;j++){
                    float y=2.05f+j*3.32f;
                    Skin(a+n*.066f,b+n*.066f,y-.22f,y+.094f,0x263333,Metal);
                }
                int count=Mathf.CeilToInt(len/1.95f);
                for(int j=0;j<count;j++){
                    Vector3 q=Vector3.Lerp(a,b,j/(float)count)+n*.14f;
                    Skin(q-u*.063f,q+u*.063f,1.99f,crown+.13f,0x988671,Metal);
                    Skin(q-n*.15f,q,2,crown,Charcoal,Metal);
                    Skin(q,q-n*.15f,2,crown,Slate,Metal);
                    if((j+i)%3!=1)continue;
                    float h=2.48f+3.32f*((i+3*j)%6);
                    Skin(q-n*.094f+u*.08f,q-n*.094f+u*(len/count-.09f),h,h+2.47f,0x53626a,Wall);
                }
            }
            foreach(var p in north?new[]{P(236,756),P(250,755),P(268,749),P(283,741)}:
                                   new[]{P(263,570),P(275,574),P(316,604)}){
                float angle=north?-.005f*(p.x-223)*1.55f:.012f*(p.x-247);
                Box(8.33f,6.3f,crown,crown+1.75f,Light,Rib,p.x,p.z,angle);
                if(!near)continue;
                foreach(int k in new[]{-1,1}){
                    Vector3 q=p+Rotate(P(k*2.06f,0),angle);
                    Drum(10,1.54f,1.54f,crown+1.74f,crown+2.11f,Alloy,Metal,q.x,q.z);
                    Drum(10,1.28f,1.28f,crown+2.11f,crown+2.18f,Charcoal,Rib,q.x,q.z);
                }
            }
            if(north)return;
            // Low rooftop observation terrace, coping and inset pool.
            const float spin=.688f;
            Vector3 pool=P(294.26f,584.59f);
            Box(25.2f,10.64f,crown,crown+.45f,Warm,Stone,pool.x,pool.z,spin);
            Box(18.82f,6.28f,crown+.45f,crown+.78f,Shell,Stone,pool.x,pool.z,spin);
            Box(18.17f,5.63f,crown+.77f,crown+.81f,0x4c969f,Wall,pool.x,pool.z,spin);
            if(!near)return;
            for(int i=0;i<4;i++){
                Vector3[] deck=Rect(25.1f,10.54f,crown+.46f,pool.x,pool.z,spin);
                Vector3 a=deck[i],b=deck[(i+1)%4];
                Quad(a,b,b+U*1.19f,a+U*1.19f,Ice,Wall);
                Rod(a+U*1.2f,b+U*1.2f,.065f,Light,4);
            }
        }
        void Tube(Vector3 a,Vector3 b){
            Vector3 axis=(b-a).normalized,n=Left(axis);
            a-=axis*1.85f;b+=axis*1.25f;
            a.y=7.37f;b.y=7.73f;
            Vector3 Rim(float theta,float r){
                return n*(2.73f*Mathf.Cos(theta)*r)+U*(2.43f*Mathf.Sin(theta)*r);
            }
            int steps=near?24:10;
            for(int j=0;j<steps;j++){
                float q=j*2*Mathf.PI/steps,v=(j+1)*2*Mathf.PI/steps;
                Vector3 u=Rim(q,1),w=Rim(v,1);
                Quad(a+u,b+u,b+w,a+w,Ivory,Stone);
                if(!near)continue;
                for(int k=1;k<6;k++){
                    Vector3 basePoint=Vector3.Lerp(a,b,k/6f);
                    Vector3 p=basePoint+Rim(q,1.013f),r=basePoint+Rim(v,1.013f);
                    Quad(p,p+axis*.145f,r+axis*.145f,r,Seam,Metal);
                }
            }
            {
                Vector3 p=Vector3.Lerp(a,b,.21f);
                Rod(V(p.x,-.73f,p.z),p-U*2.18f,.68f,Concrete,near?10:5);
                if(near)for(int sign=-1;sign<=1;sign+=2)
                    Rod(p-U*4.1f,p-U*2.12f+n*sign*1.56f,.47f,Ivory,8);
            }
        }
        // Four individually curved concrete shells. The front and rear vaults
        // turn down while the two long wings cantilever upward at their tips.
        // The splayed edge points of each pair leave room for a glazed seam.
        static Vector3 Petal(int k,float u,float t){
            float a=Mathf.Abs(u),r,y,z;
            if(k==0){
                r=18.94f*u;
                z=-32.91f+12.4f*a;
                y=7.08f+2.87f*a+.32f*Mathf.Sin(a*Mathf.PI);
            }else if(k==2){
                r=23.35f*u;
                z=34.72f-12.46f*a*a;
                y=14.68f-4.26f*a*a;
            }else{
                bool rear=u>0;
                float sx=k==1?1:-1;
                r=sx*(48.006f-(rear?24.656f:29.066f)*a);
                z=-2.42f+(rear?24.68f:18.09f)*u;
                y=19.32f-(rear?8.9f:9.37f)*a+1.11f*Mathf.Sin(Mathf.PI*a);
            }
            float crown=1.89f+(k==0?.72f:k==2?.32f:.46f)*(1-a);
            return V(r*t,Mathf.Lerp(15.24f,y,t)+crown*Mathf.Sin(t*Mathf.PI),Mathf.Lerp(1.4f,z,t));
        }
        static float ShellGauge(float t)=>.96f-.61f*t;
        // Two triangles are given their own face normals on strongly curved
        // panels, particularly around the very narrow central skylight convergence.
        void Sheet(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int colour,int kind,bool up){
            Facet(a,b,c,colour,kind,up);Facet(a,c,d,colour,kind,up);
        }
        void Facet(Vector3 a,Vector3 b,Vector3 c,int colour,int kind,bool up){
            if((Vector3.Cross(b-a,c-a).y>0)==up)m.Tri(World(a),World(b),World(c),colour,kind);
            else m.Tri(World(a),World(c),World(b),colour,kind);
        }
        void ShellPanel(int k){
            int rows=near?14:6,count=near?26:10;
            const float edge=.969f;
            for(int i=0;i<count;i++){
                float u=(2f*i/count-1)*edge,v=(2f*(i+1)/count-1)*edge;
                for(int j=0;j<rows;j++){
                    float f=Mathf.Lerp(.026f,1,j/(float)rows);
                    float g=Mathf.Lerp(.026f,1,(j+1f)/rows);
                    var a=Petal(k,u,f);var b=Petal(k,v,f);var c=Petal(k,v,g);var d=Petal(k,u,g);
                    var h=U*ShellGauge(f);var l=U*ShellGauge(g);
                    Sheet(a,b,c,d,Ivory,Stone,true);
                    if(near || j>=rows-2)Sheet(a-h,b-h,c-l,d-l,0xd3cec3,Stone,false);
                    if(i==0)SideEdge(a,d,h,l,Light);
                    if(i==count-1)SideEdge(b,c,h,l,Light);
                    if(j==rows-1){
                        SideEdge(d,c,l,l,Ivory);
                        if(near)Rod(d-l*.5f,c-l*.5f,.142f,Shell,6);
                    }
                }
            }
            if(k!=0 && k!=2)return;
            for(int sign=-1;sign<=1;sign+=2){
                int side=sign>0?1:3;
                for(int i=0;i<rows;i++){
                    float f=Mathf.Lerp(.026f,1,i/(float)rows);
                    float g=Mathf.Lerp(.026f,1,(i+1f)/rows);
                    var a=Petal(k,edge*sign,f);var b=Petal(k,edge*sign,g);
                    var x=Petal(side,k==0?-edge:edge,f);var y=Petal(side,k==0?-edge:edge,g);
                    var drop=U*.17f;
                    Sheet(a-drop,b-drop,y-drop,x-drop,Smoke,Wall,true);
                    if(!near)continue;
                    Rod(a,b,.101f,Steel,5);Rod(x,y,.101f,Steel,5);
                    if(i%2==1)Rod(b,y,.061f,Alloy,5);
                }
            }
        }
        void SideEdge(Vector3 a,Vector3 b,Vector3 ah,Vector3 bh,int col){
            Quad(a-ah,b-bh,b,a,col,Stone);Quad(b-bh,a-ah,a,b,col,Stone);
        }
        static Vector3 WingGlass(int k,float u,float f){
            var edge=Petal(k,u,1);
            var top=V(edge.x*.968f,edge.y-.61f,edge.z*.958f);
            var start=V(edge.x*.835f,4.34f,edge.z*.89f);
            return Vector3.Lerp(start,top,f);
        }
        void Glazing(int k){
            int n=near?34:12;
            for(int i=0;i<n;i++){
                float a=2f*i/n-1,b=2f*(i+1)/n-1;
                var p=WingGlass(k,a,0);var q=WingGlass(k,b,0);
                var r=WingGlass(k,b,1);var s=WingGlass(k,a,1);
                if(Vector3.Dot(Vector3.Cross(q-p,s-p),p+q)>0)Quad(p,q,r,s,Teal,Wall);
                else Quad(q,p,s,r,Teal,Wall);
                if(!near)continue;
                var out1=P(p.x,p.z).normalized*.142f;var out2=P(q.x,q.z).normalized*.142f;
                Rod(p+out1,s+out1,.114f,Ink,5);
                int div=k==2?3:4;
                for(int j=1;j<div;j++){
                    float t=(float)j/div;
                    Rod(Vector3.Lerp(p,s,t)+out1,Vector3.Lerp(q,r,t)+out2,.061f,Ink);
                }
                if(i%4==1)Rod(p+out1,s+out1*3,.156f,Alloy,6);
            }
        }
        // Each concrete Y has two separate branches and a real opening at the
        // crown. The smooth waist and flared foot are horizontal cross sections.
        void Leg(float sign,float z,float center,int fork){
            // The inside of each branch bows out and then sweeps back under
            // the roof, enclosing the characteristic tapered daylight opening.
            int div=near?16:6,n=near?20:8;
            Vector3[] prev=null;
            for(int i=0;i<=div;i++){
                float t=i/(float)div,flame=t*t*t*t;
                float y,x,w,d;
                if(fork==0){
                    y=-1.03f+5.08f*t;
                    x=center+.47f*(1-t)*(1-t);
                    w=3.77f+8.42f*Mathf.Pow(1-t,3)+.78f*flame;
                    d=4.55f+1.88f*(1-t)*(1-t);
                }else{
                    x=center+fork*(.97f+2.08f*t+1.56f*flame);
                    y=3.91f;
                    w=2.78f+.43f*t+3.8f*flame;
                    d=4.46f-1.94f*t;
                }
                var loop=Ring(n,w*.5f,y,0,d/w,sign*x,z);
                if(fork!=0){
                    for(int j=0;j<loop.Length;j++){
                        var p=loop[j];float r=Mathf.Abs(p.x);
                        bool rear=z>0;
                        int k=fork<0?(rear?2:0):(sign<0?3:1);
                        float u=fork<0?r/(rear?23.35f:18.94f):(48.006f-r)/(rear?24.656f:-29.066f);
                        var e=Petal(k,Mathf.Clamp(u,-.965f,.965f),.973f);
                        p.z+=t*t*(e.z-z)+(rear?-1:1)*t*t*.63f;
                        p.y=Mathf.Lerp(y,e.y-.26f,t);
                        loop[j]=p;
                    }
                }
                if(i>0)Loft(prev,loop,Ivory,Stone,false);
                prev=loop;
            }
        }
        void FlightCenter(){
            for(int k=0;k<4;k++){
                ShellPanel(k);if(k>0)Glazing(k);
            }
            Drum(near?32:12,1.41f,1.39f,14.15f,15.47f,Ivory,Stone,0,1.4f);
            for(int side=-1;side<=1;side+=2){
                for(int fork=-1;fork<=1;fork++){
                    Leg(side,-19.46f,18.22f,fork);
                    Leg(side,20.42f,21.96f,fork);
                }
            }
            // Recessed entrance and the drop at the central rainwater outlet.
            for(int i=0;i<16;i++){
                float a=i/8f-1,b=(i+1)/8f-1;
                var p=P(18.23f*a,-15.86f-2.3f*a*a);
                var q=P(18.23f*b,-15.86f-2.3f*b*b);
                var x=p+U*(8.46f+1.06f*a*a);var y=q+U*(8.46f+1.06f*b*b);
                Quad(q,p,x,y,GlassBlue,Wall);
                if(!near)continue;
                Rod(p,x,.089f,Ink,5);
                Rod(At(p,3.74f),At(q,3.74f),.11f,Ink,5);
                Rod(At(p,6.28f),At(q,6.28f),.073f,Ink);
            }
            Rod(V(0,7.14f,-32.57f),V(0,6.63f,-34.32f),.39f,Ivory,near?12:6);
            if(!near)return;
            for(int k=-1;k<=1;k+=2){
                for(int j=0;j<2;j++){
                    float x=k*(5.74f+2.4f*j);
                    var edge=V(x,0,-17.14f);
                    var a=Vector3.right*1.12f;
                    Skin(edge+a,edge-a,.039f,3.57f,Smoke,Window);
                    Rod(edge-a,edge-a+U*3.59f,.085f,Steel);
                    Rod(edge+a,edge+a+U*3.59f,.085f,Steel);
                    Rod(edge-a+U*3.59f,edge+a+U*3.59f,.127f,Steel);
                }
            }
        }
        const int GlassBlue=0x32505d;
        // r22764807 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan T4=new Plan(325,new int[]{
            -31020, 31480, -27800, 33230, -27160, 32090, -25040, 32490, -24700, 32400, -25430, 33640, -24210, 34340,
            -23830, 33680, -22560, 34390, -22410, 34100, -18810, 36180, -20400, 39020, -19660, 39440, -20230, 40450,
            -18820, 41240, -19050, 41640, -19550, 41360, -19850, 41910, -19360, 42200, -20150, 43610, -6330, 51410,
            -5500, 49990, -5040, 50280, -4700, 49650, -5030, 49480, -4790, 49090, 1890, 52790, 5010, 47160, 3700,
            46560, 4990, 45810, 4570, 44990, 2440, 46250, 2160, 46090, 5330, 44210, 5480, 44450, 5780, 44280, 5640,
            44030, 6460, 43560, 6610, 43790, 7230, 43410, 7140, 43180, 8180, 42560, 9570, 44890, 9770, 44770, 10030,
            45210, 10250, 45060, 9990, 44640, 10220, 44490, 8820, 42140, 9080, 42000, 9280, 42250, 9590, 42030, 9450,
            41810, 12630, 39890, 14000, 42240, 14220, 42140, 14470, 42560, 14700, 42420, 14450, 41990, 14650, 41860,
            13280, 39490, 14810, 38590, 14960, 38850, 15270, 38680, 15100, 38390, 18880, 36190, 19070, 36510, 18990,
            36590, 20940, 38500, 21100, 38330, 21430, 38660, 21760, 38290, 19350, 35890, 19460, 35790, 21790, 34550,
            25800, 27210, 26600, 27650, 28360, 29920, 27640, 31210, 27910, 31350, 28200, 30810, 28550, 31000, 28670,
            30770, 28500, 30670, 28920, 29890, 26900, 27260, 26050, 26780, 26660, 25710, 27460, 26130, 31020, 24910,
            30620, 23880, 28260, 24800, 27380, 24320, 27660, 23800, 25070, 22340, 24810, 22800, 24450, 22580, 24420,
            20270, 25810, 21030, 25980, 20760, 22420, 18780, 22320, 18970, 21210, 18350, 21040, 18490, 21070, 18640,
            23460, 19970, 23550, 23770, 24100, 24080, 22650, 26690, 21240, 25900, 21010, 26310, 21940, 26820, 20360,
            29680, 20760, 29890, 19230, 32690, 18010, 33410, 16640, 31070, 16410, 31200, 16160, 30770, 15970, 30890,
            15930, 30820, 15820, 29720, 15960, 29710, 15910, 29100, 15480, 29140, 15650, 30920, 17370, 33830, 11860,
            37090, 10460, 34750, 10260, 34840, 10020, 34410, 9770, 34560, 10020, 34980, 9810, 35110, 11200, 37480,
            4610, 41230, 3290, 38970, 3120, 39050, 2870, 38720, 2630, 38790, 2850, 39190, 2550, 39420, 3890, 41730,
            3830, 41870, -40, 39710, 450, 38880, -3430, 36750, -3850, 37570, -11290, 33370, -11050, 32930, -11720,
            32550, -11970, 33000, -19550, 28710, -17770, 25540, -15600, 26770, -16500, 28380, -15490, 28950, -13770,
            25880, -14830, 25280, -15170, 25890, -17260, 24800, -14530, 19800, -12120, 21120, -12000, 20900, -11590,
            21150, -11470, 20950, -11340, 20710, -14120, 19110, -9720, 11210, -7420, 12540, -7040, 11840, -9310,
            10470, -6450, 5290, -4090, 6620, -3710, 5920, -6080, 4590, -3190, -650, -2830, -480, -2840, -350, -220,
            310, -160, 80, 310, 200, 440, -320, -2670, -1060, -2860, -1170, -2280, -2350, -2150, -3500, -1360, -3390,
            -960, -6570, 1730, -6230, 1820, -7010, -870, -7290, -660, -8920, -1390, -9010, -1040, -11830, 1660,
            -11520, 1740, -12280, -930, -12630, -60, -19820, 2640, -19520, 2730, -20290, 40, -20610, 730, -26500,
            3440, -26180, 3540, -26930, 810, -27260, 900, -28200, 1630, -33330, 4300, -33030, 4430, -33820, 1950,
            -34050, 1970, -34280, 860, -34350, 1280, -37190, 1900, -42450, 1970, -42700, 2600, -42660, 2870, -44990,
            2080, -45120, 2360, -47510, 3020, -47400, 3200, -48820, 3960, -48780, 4440, -52730, 4080, -52760, 3890,
            -51490, 1460, -51920, 1560, -52700, 840, -52790, 350, -49270, 950, -49220, 900, -49040, 580, -49110, 490,
            -48460, 830, -48390, 420, -45290, -320, -45360, -590, -42960, -40, -42880, -750, -37370, -1030, -34750,
            -1740, -34630, -2070, -31870, -2180, -31870, -2230, -31590, -2460, -31580, -2510, -31220, -2150, -31170,
            -2270, -30250, -4670, -30630, -4740, -29890, -1980, -29550, -2490, -25460, -3010, -25530, -3160, -24290,
            -2650, -24220, -2720, -23670, -5540, -24010, -5620, -23230, -2830, -22890, -3540, -16990, -6340, -17350,
            -6440, -16570, -3630, -16210, -3840, -14470, -4350, -14540, -4490, -13300, -4020, -13240, -4350, -10320,
            -7170, -10630, -7230, -9890, -4430, -9570, -4460, -9350, -5200, -9450, -5900, -3970, -5160, -3880, -5280,
            -2550, -6140, -1040, -8520, -2350, -8930, -1670, -6520, -340, -7690, 1770, -8000, 1650, -8170, 1970,
            -7880, 2110, -9960, 5870, -12370, 4560, -12750, 5210, -10360, 6570, -11600, 8810, -11890, 8670, -12080,
            9020, -11790, 9160, -13260, 11760, -15660, 10440, -16010, 11100, -13630, 12400, -15660, 16100, -15910,
            15950, -16080, 16250, -15810, 16410, -17170, 18810, -19550, 17470, -19920, 18130, -17560, 19450, -18760,
            21670, -19000, 21530, -19170, 21840, -18900, 21990, -20420, 24640, -22810, 23330, -23190, 23990, -20800,
            25290, -21360, 26380, -21610, 26230, -21770, 26520, -21500, 26680, -23890, 30990, -26310, 29640, -26730,
            30330, -24260, 31620, -24360, 31830, -24840, 31560, -27360, 31070, -29980, 29580
        },new int[]{
            0, 1, 323, 0, 323, 324, 1, 2, 323, 2, 3, 322, 2, 322, 323, 3, 4, 322, 4, 5, 7, 4, 7, 321, 4, 321, 322, 5,
            6, 7, 7, 8, 9, 7, 9, 320, 7, 320, 321, 9, 10, 152, 9, 152, 317, 9, 317, 320, 10, 11, 12, 10, 12, 14, 10,
            14, 148, 10, 148, 151, 10, 151, 152, 12, 13, 14, 14, 15, 21, 14, 21, 25, 14, 25, 147, 14, 147, 148, 15,
            16, 17, 15, 17, 18, 15, 18, 21, 18, 19, 20, 18, 20, 21, 21, 22, 24, 21, 24, 25, 22, 23, 24, 25, 26, 32,
            25, 32, 144, 25, 144, 147, 26, 27, 28, 26, 28, 31, 26, 31, 32, 28, 29, 30, 28, 30, 31, 32, 33, 143, 32,
            143, 144, 33, 34, 36, 33, 36, 143, 34, 35, 36, 36, 37, 135, 36, 135, 143, 37, 38, 39, 37, 39, 40, 37, 40,
            135, 40, 41, 135, 41, 42, 43, 41, 43, 46, 41, 46, 48, 41, 48, 135, 43, 44, 45, 43, 45, 46, 46, 47, 48, 48,
            49, 135, 49, 50, 52, 49, 52, 134, 49, 134, 135, 50, 51, 52, 52, 53, 134, 53, 54, 55, 53, 55, 58, 53, 58,
            60, 53, 60, 134, 55, 56, 57, 55, 57, 58, 58, 59, 60, 60, 61, 127, 60, 127, 134, 61, 62, 63, 61, 63, 64,
            61, 64, 127, 64, 65, 126, 64, 126, 127, 65, 66, 72, 65, 72, 126, 66, 67, 68, 66, 68, 69, 66, 69, 72, 69,
            70, 71, 69, 71, 72, 72, 73, 126, 73, 74, 114, 73, 114, 115, 73, 115, 126, 74, 75, 113, 74, 113, 114, 75,
            76, 86, 75, 86, 108, 75, 108, 113, 76, 77, 85, 76, 85, 86, 77, 78, 80, 77, 80, 83, 77, 83, 84, 77, 84, 85,
            78, 79, 80, 80, 81, 83, 81, 82, 83, 86, 87, 107, 86, 107, 108, 87, 88, 92, 87, 92, 107, 88, 89, 91, 88,
            91, 92, 89, 90, 91, 92, 93, 95, 92, 95, 107, 93, 94, 95, 95, 96, 107, 96, 97, 105, 96, 105, 106, 96, 106,
            107, 97, 98, 99, 97, 99, 100, 97, 100, 105, 100, 101, 105, 101, 102, 104, 101, 104, 105, 102, 103, 104,
            108, 109, 111, 108, 111, 113, 109, 110, 111, 111, 112, 113, 115, 116, 117, 115, 117, 126, 117, 118, 119,
            117, 119, 125, 117, 125, 126, 119, 120, 125, 120, 121, 125, 121, 122, 123, 121, 123, 124, 121, 124, 125,
            127, 128, 129, 127, 129, 132, 127, 132, 134, 129, 130, 131, 129, 131, 132, 132, 133, 134, 135, 136, 137,
            135, 137, 140, 135, 140, 141, 135, 141, 142, 135, 142, 143, 137, 138, 140, 138, 139, 140, 144, 145, 147,
            145, 146, 147, 148, 149, 151, 149, 150, 151, 152, 153, 313, 152, 313, 316, 152, 316, 317, 153, 154, 160,
            153, 160, 309, 153, 309, 312, 153, 312, 313, 154, 155, 156, 154, 156, 157, 154, 157, 159, 154, 159, 160,
            157, 158, 159, 160, 161, 305, 160, 305, 308, 160, 308, 309, 161, 162, 163, 161, 163, 167, 161, 167, 301,
            161, 301, 304, 161, 304, 305, 163, 164, 165, 163, 165, 166, 163, 166, 167, 167, 168, 296, 167, 296, 297,
            167, 297, 300, 167, 300, 301, 168, 169, 170, 168, 170, 171, 168, 171, 292, 168, 292, 293, 168, 293, 296,
            171, 172, 288, 171, 288, 289, 171, 289, 292, 172, 173, 174, 172, 174, 175, 172, 175, 284, 172, 284, 285,
            172, 285, 288, 175, 176, 280, 175, 280, 281, 175, 281, 284, 176, 177, 183, 176, 183, 184, 176, 184, 276,
            176, 276, 277, 176, 277, 280, 177, 178, 180, 177, 180, 183, 178, 179, 180, 180, 181, 182, 180, 182, 183,
            184, 185, 276, 185, 186, 275, 185, 275, 276, 186, 187, 188, 186, 188, 275, 188, 189, 191, 188, 191, 272,
            188, 272, 275, 189, 190, 191, 191, 192, 193, 191, 193, 272, 193, 194, 268, 193, 268, 271, 193, 271, 272,
            194, 195, 196, 194, 196, 197, 194, 197, 267, 194, 267, 268, 197, 198, 263, 197, 263, 264, 197, 264, 267,
            198, 199, 201, 198, 201, 259, 198, 259, 260, 198, 260, 263, 199, 200, 201, 201, 202, 256, 201, 256, 259,
            202, 203, 204, 202, 204, 205, 202, 205, 252, 202, 252, 255, 202, 255, 256, 205, 206, 251, 205, 251, 252,
            206, 207, 247, 206, 247, 251, 207, 208, 210, 207, 210, 212, 207, 212, 242, 207, 242, 247, 208, 209, 210,
            210, 211, 212, 212, 213, 240, 212, 240, 242, 213, 214, 239, 213, 239, 240, 214, 215, 238, 214, 238, 239,
            215, 216, 217, 215, 217, 218, 215, 218, 235, 215, 235, 238, 218, 219, 235, 219, 220, 221, 219, 221, 231,
            219, 231, 234, 219, 234, 235, 221, 222, 225, 221, 225, 226, 221, 226, 230, 221, 230, 231, 222, 223, 225,
            223, 224, 225, 226, 227, 228, 226, 228, 229, 226, 229, 230, 231, 232, 233, 231, 233, 234, 235, 236, 238,
            236, 237, 238, 240, 241, 242, 242, 243, 244, 242, 244, 247, 244, 245, 246, 244, 246, 247, 247, 248, 251,
            248, 249, 250, 248, 250, 251, 252, 253, 254, 252, 254, 255, 256, 257, 259, 257, 258, 259, 260, 261, 262,
            260, 262, 263, 264, 265, 266, 264, 266, 267, 268, 269, 270, 268, 270, 271, 272, 273, 274, 272, 274, 275,
            277, 278, 280, 278, 279, 280, 281, 282, 284, 282, 283, 284, 285, 286, 288, 286, 287, 288, 289, 290, 292,
            290, 291, 292, 293, 294, 296, 294, 295, 296, 297, 298, 299, 297, 299, 300, 301, 302, 304, 302, 303, 304,
            305, 306, 307, 305, 307, 308, 309, 310, 312, 310, 311, 312, 313, 314, 315, 313, 315, 316, 317, 318, 320,
            318, 319, 320
        });
        // r9077350 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan T5=new Plan(78,new int[]{
            15733, 83224, 16823, 83714, 18773, 84354, 20603, 84724, 21803, 84874, 18153, 87144, 20213, 90434, 19433,
            90894, 19763, 91444, 20063, 91264, 20243, 91534, 18983, 94694, 20603, 96704, 20873, 96484, 19393, 94654,
            20613, 91534, 20323, 91114, 22273, 89944, 22393, 90144, 22853, 89854, 22743, 89654, 27703, 86674, 27443,
            86234, 29633, 84914, 29933, 85394, 35263, 82204, 34933, 81734, 51593, 68304, 73613, 68074, 73563, 65184,
            51433, 65434, 41373, 52834, 38723, 54984, 38063, 55334, 37963, 55174, 36703, 55784, 36533, 55754, 35073,
            56584, 35903, 58304, 35543, 58454, 35233, 57834, 34593, 58144, 35283, 59744, 35733, 61344, 36023, 63224,
            36043, 65704, 35933, 66784, 35773, 67774, 35483, 68864, 34873, 70644, 34083, 72184, 32943, 74064, 33773,
            74694, 32983, 75674, 33733, 76464, 34143, 76164, 34033, 76324, 33603, 76764, 33493, 76704, 32813, 77354,
            31383, 78464, 29573, 79524, 29073, 78474, 28353, 78824, 27543, 79104, 26683, 79384, 25583, 79614, 26093,
            82094, 25523, 82234, 25543, 82364, 24623, 82494, 24753, 83894, 22953, 83964, 21863, 83884, 20603, 83714,
            18493, 83234, 17343, 82854, 16593, 82514
        },new int[]{
            0, 1, 77, 1, 2, 75, 1, 75, 76, 1, 76, 77, 2, 3, 74, 2, 74, 75, 3, 4, 73, 3, 73, 74, 4, 5, 17, 4, 17, 20,
            4, 20, 71, 4, 71, 72, 4, 72, 73, 5, 6, 17, 6, 7, 9, 6, 9, 16, 6, 16, 17, 7, 8, 9, 9, 10, 16, 10, 11, 14,
            10, 14, 15, 10, 15, 16, 11, 12, 14, 12, 13, 14, 17, 18, 19, 17, 19, 20, 20, 21, 22, 20, 22, 71, 22, 23,
            67, 22, 67, 71, 23, 24, 26, 23, 26, 61, 23, 61, 67, 24, 25, 26, 26, 27, 55, 26, 55, 56, 26, 56, 57, 26,
            57, 59, 26, 59, 60, 26, 60, 61, 27, 28, 29, 27, 29, 30, 27, 30, 46, 27, 46, 47, 27, 47, 48, 27, 48, 49,
            27, 49, 55, 30, 31, 32, 30, 32, 44, 30, 44, 45, 30, 45, 46, 32, 33, 38, 32, 38, 43, 32, 43, 44, 33, 34,
            35, 33, 35, 38, 35, 36, 38, 36, 37, 38, 38, 39, 42, 38, 42, 43, 39, 40, 41, 39, 41, 42, 49, 50, 55, 50,
            51, 52, 50, 52, 55, 52, 53, 55, 53, 54, 55, 57, 58, 59, 61, 62, 63, 61, 63, 64, 61, 64, 67, 64, 65, 67,
            65, 66, 67, 67, 68, 69, 67, 69, 71, 69, 70, 71
        });
        // r9077350.1 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Garage=new Plan(15,new int[]{
            625, 77435, 2935, 80235, 9815, 74795, 14095, 71205, 13005, 69775, 15085, 68065, 13915, 66615, 14985,
            65765, 12175, 62215, 7825, 65675, 8335, 66415, 6795, 67665, 8495, 69795, 4235, 73225, 4835, 73995
        },new int[]{
            0, 1, 14, 1, 2, 14, 2, 3, 4, 2, 4, 12, 2, 12, 14, 4, 5, 6, 4, 6, 10, 4, 10, 12, 6, 7, 8, 6, 8, 10, 8, 9,
            10, 10, 11, 12, 12, 13, 14
        });
        // r9077350.2 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan TWA=new Plan(58,new int[]{
            21530, 73665, 21760, 73785, 22170, 73875, 23090, 73825, 23540, 73735, 24580, 73315, 25520, 72705, 25980,
            72315, 26490, 71845, 27310, 70955, 28830, 69945, 29070, 69735, 29520, 69105, 30100, 68115, 30490, 67045,
            30510, 66635, 30300, 65495, 30110, 64905, 29700, 64035, 29420, 63585, 28500, 62715, 29970, 61615, 29090,
            60605, 28590, 60145, 28060, 59785, 27670, 59535, 27130, 59785, 26910, 59305, 26540, 59435, 26150, 58695,
            25620, 58905, 25530, 58685, 24850, 58985, 24700, 58835, 24380, 58685, 23690, 58505, 23310, 58495, 22890,
            58565, 22870, 58715, 23380, 59425, 24040, 60845, 24510, 62265, 24840, 63955, 25110, 64375, 25030, 64815,
            24360, 65525, 23790, 66275, 24000, 66775, 24490, 67575, 24750, 67875, 24730, 68465, 24540, 68585, 24390,
            68805, 23760, 70385, 23070, 71645, 22420, 72595, 21680, 73495, 21610, 73505
        },new int[]{
            0, 1, 56, 0, 56, 57, 1, 2, 56, 2, 3, 55, 2, 55, 56, 3, 4, 55, 4, 5, 54, 4, 54, 55, 5, 6, 54, 6, 7, 53, 6,
            53, 54, 7, 8, 53, 8, 9, 53, 9, 10, 50, 9, 50, 52, 9, 52, 53, 10, 11, 12, 10, 12, 49, 10, 49, 50, 12, 13,
            49, 13, 14, 15, 13, 15, 16, 13, 16, 49, 16, 17, 44, 16, 44, 49, 17, 18, 44, 18, 19, 44, 19, 20, 43, 19,
            43, 44, 20, 21, 22, 20, 22, 23, 20, 23, 26, 20, 26, 41, 20, 41, 42, 20, 42, 43, 23, 24, 26, 24, 25, 26,
            26, 27, 28, 26, 28, 41, 28, 29, 30, 28, 30, 40, 28, 40, 41, 30, 31, 32, 30, 32, 40, 32, 33, 34, 32, 34,
            39, 32, 39, 40, 34, 35, 39, 35, 36, 39, 36, 37, 38, 36, 38, 39, 44, 45, 48, 44, 48, 49, 45, 46, 47, 45,
            47, 48, 50, 51, 52
        });
        // w736809349 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan North=new Plan(24,new int[]{
            24930, 76370, 26200, 76100, 27250, 75730, 28260, 75230, 29240, 74600, 30120, 73870, 30820, 73170, 31520,
            72360, 31230, 72160, 31450, 71870, 31150, 71650, 30930, 71950, 30190, 71430, 29100, 72580, 28450, 73150,
            27690, 73660, 26850, 74110, 26040, 74440, 25160, 74700, 24310, 74850, 23500, 74910, 22660, 74860, 22570,
            76510, 24060, 76490
        },new int[]{
            17, 1, 2, 14, 5, 13, 11, 6, 8, 6, 7, 8, 8, 9, 10, 11, 12, 13, 20, 21, 22, 1, 18, 0, 15, 4, 14, 13, 6, 11,
            8, 10, 11, 5, 14, 4, 23, 20, 22, 4, 15, 3, 6, 13, 5, 16, 3, 15, 20, 23, 19, 3, 16, 2, 17, 2, 16, 0, 19,
            23, 18, 1, 17, 19, 0, 18
        });
        // w736827874 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan South=new Plan(21,new int[]{
            25680, 57700, 26670, 58000, 27610, 58360, 28510, 58850, 29300, 59430, 30050, 60160, 30680, 60900, 31280,
            61780, 32040, 61200, 32200, 61430, 32490, 61210, 32320, 60980, 32600, 60770, 32020, 59940, 31430, 59210,
            30560, 58350, 29630, 57640, 28730, 57060, 27770, 56580, 26880, 56290, 26050, 56120
        },new int[]{
            6, 7, 8, 8, 9, 10, 11, 12, 13, 5, 15, 4, 2, 18, 1, 1, 18, 19, 19, 20, 0, 13, 6, 8, 8, 10, 11, 15, 5, 14,
            18, 2, 17, 19, 0, 1, 14, 6, 13, 13, 8, 11, 3, 17, 2, 6, 14, 5, 17, 3, 16, 16, 4, 15, 4, 16, 3
        });
        // w1556624966 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan TubeN=new Plan(6,new int[]{
            28830, 69940, 31150, 71650, 33410, 73320, 33670, 72840, 29210, 69520, 29070, 69730
        },new int[]{
            1, 2, 3, 1, 4, 5, 5, 0, 1, 4, 1, 3
        });
        // w1556624967 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan TubeS=new Plan(4,new int[]{
            29420, 63580, 29700, 64040, 35280, 59740, 35080, 59200
        },new int[]{
            0, 1, 2, 2, 3, 0
        });
        // w284907419 recessed portico in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Annex=new Plan(52,new int[]{
            21760, 73790, 22170, 73880, 23090, 73830, 23540, 73740, 24580, 73320, 25520, 72710, 26490, 71850, 27310,
            70960, 29070, 69740, 29520, 69110, 30100, 68120, 30490, 67050, 30510, 66640, 30300, 65500, 30110, 64910,
            29700, 64040, 29420, 63590, 28500, 62720, 29970, 61620, 29090, 60610, 28590, 60150, 27670, 59540, 27130,
            59790, 26910, 59310, 26540, 59440, 26150, 58700, 25620, 58910, 25530, 58690, 24850, 58990, 24700, 58840,
            24380, 58690, 23690, 58510, 23310, 58500, 22890, 58570, 22870, 58720, 23380, 59430, 24040, 60850, 24510,
            62270, 24840, 63960, 25030, 64240, 25830, 64320, 25460, 68300, 24740, 68230, 24730, 68470, 24540, 68590,
            24390, 68810, 23760, 70390, 23070, 71650, 22420, 72600, 21680, 73500, 21610, 73510, 21530, 73670
        },new int[]{
            48, 1, 2, 47, 3, 4, 46, 5, 6, 41, 8, 9, 12, 10, 11, 41, 12, 13, 40, 14, 15, 40, 16, 17, 17, 18, 19, 22,
            20, 21, 22, 23, 24, 24, 25, 26, 26, 27, 28, 28, 29, 30, 35, 31, 32, 32, 33, 34, 40, 38, 39, 41, 42, 43,
            43, 44, 45, 49, 50, 51, 49, 0, 1, 47, 5, 46, 12, 41, 10, 40, 13, 14, 20, 17, 19, 36, 26, 28, 35, 30, 31,
            32, 34, 35, 38, 40, 37, 41, 43, 45, 0, 49, 51, 46, 6, 7, 16, 40, 15, 20, 22, 17, 26, 36, 24, 30, 35, 28,
            17, 37, 40, 7, 45, 46, 1, 48, 49, 41, 13, 40, 37, 24, 36, 28, 35, 36, 3, 47, 48, 3, 48, 2, 8, 41, 7, 24,
            37, 22, 5, 47, 4, 22, 37, 17, 45, 7, 41, 10, 41, 9
        });
        // r22764807 ground floor in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan FourBase=new Plan(139,new int[]{
            -27820, 33160, -27190, 32030, -25040, 32440, -24600, 32320, -25360, 33620, -24230, 34270, -23850, 33610,
            -22580, 34320, -22430, 34030, -18740, 36160, -20330, 39000, -19590, 39420, -20160, 40430, -18750, 41220,
            -20080, 43590, -6350, 51340, -5520, 49920, -5400, 49990, -4810, 49020, 1870, 52720, 4940, 47180, 3590,
            46570, 4920, 45790, 4550, 45060, 2440, 46310, 2060, 46090, 6480, 43490, 6650, 43760, 7190, 43440, 7080,
            43160, 8750, 42120, 18900, 36120, 18940, 36190, 19430, 35750, 21750, 34510, 26640, 25640, 27460, 26080,
            30950, 24880, 30590, 23940, 28260, 24860, 27310, 24340, 27590, 23820, 25090, 22410, 24830, 22870, 24400,
            22610, 24370, 19920, 23500, 19440, 23600, 23740, 24170, 24060, 22670, 26760, 22180, 26490, 20430, 29660,
            20830, 29870, 19270, 32730, 11270, 37500, 4590, 41300, 3270, 39030, 2920, 39200, 2620, 39430, 3950, 41730,
            3850, 41940, -110, 39730, 380, 38900, -3410, 36820, -3830, 37640, -19620, 28730, -17790, 25470, -15530,
            26750, -16430, 28360, -15510, 28880, -13840, 25900, -14810, 25350, -15150, 25960, -17330, 24820, -9740,
            11140, -7400, 12500, -7060, 11880, -9380, 10490, -3210, -720, -3150, -690, -2330, -2360, -2190, -3560,
            -1400, -3450, -720, -8880, -1450, -8970, 850, -28210, 1590, -33390, 1840, -33360, 1920, -34230, 800,
            -34300, 1230, -37200, 1850, -42460, 1930, -42750, 2560, -42710, 2810, -44950, 2020, -45080, 2320, -47570,
            2980, -47460, 3160, -48870, 3920, -48830, 4230, -51380, 780, -51990, 410, -49320, 1010, -49260, 790,
            -48450, 890, -48430, 460, -45240, -280, -45310, -530, -43000, 20, -42920, -980, -34710, -1690, -34590,
            -2300, -29640, -1920, -29590, -2450, -25400, -2970, -25470, -3100, -24330, -2590, -24260, -3800, -14410,
            -4310, -14480, -4430, -13340, -3960, -13280, -4420, -9290, -5160, -9390, -5840, -4010, -5110, -3920,
            -5230, -2530, -15740, 16390, -17180, 18860, -18830, 21970, -20430, 24690, -21430, 26660, -23870, 31060,
            -23920, 31030, -24340, 31900, -24860, 31610, -27380, 31120, -29960, 29650, -30950, 31460
        },new int[]{
            135, 3, 134, 6, 4, 5, 6, 7, 8, 9, 10, 11, 11, 12, 13, 16, 14, 15, 16, 17, 18, 21, 19, 20, 21, 22, 23, 26,
            27, 28, 31, 32, 33, 52, 34, 35, 39, 36, 37, 37, 38, 39, 43, 41, 42, 44, 45, 46, 44, 47, 48, 52, 50, 51,
            55, 56, 57, 55, 58, 59, 64, 62, 63, 67, 68, 69, 72, 70, 71, 74, 75, 76, 78, 79, 80, 84, 82, 83, 86, 87,
            88, 106, 96, 105, 92, 93, 94, 96, 97, 98, 98, 99, 100, 103, 101, 102, 103, 104, 105, 109, 107, 108, 113,
            111, 112, 114, 115, 116, 118, 119, 120, 122, 123, 124, 130, 73, 129, 66, 130, 131, 132, 133, 134, 1, 135,
            136, 136, 137, 138, 136, 0, 1, 4, 6, 3, 9, 11, 13, 14, 16, 13, 24, 19, 21, 21, 23, 24, 26, 28, 29, 53, 31,
            33, 40, 36, 39, 41, 43, 40, 47, 44, 46, 50, 52, 49, 58, 55, 57, 62, 64, 61, 70, 67, 69, 74, 76, 77, 125,
            80, 81, 82, 84, 81, 86, 88, 89, 92, 94, 95, 103, 98, 100, 101, 103, 100, 109, 92, 106, 107, 109, 106, 111,
            113, 110, 114, 116, 117, 118, 120, 121, 122, 124, 125, 129, 73, 128, 65, 131, 132, 0, 136, 138, 3, 135, 2,
            134, 6, 8, 18, 13, 16, 25, 19, 24, 55, 29, 30, 36, 40, 35, 43, 44, 48, 34, 53, 33, 60, 55, 59, 70, 72, 67,
            78, 126, 77, 80, 126, 78, 113, 86, 110, 110, 86, 89, 106, 92, 95, 98, 103, 96, 90, 110, 89, 85, 113, 114,
            85, 118, 84, 84, 121, 122, 80, 125, 126, 73, 130, 66, 2, 135, 1, 65, 8, 9, 64, 13, 18, 19, 25, 18, 29, 55,
            26, 48, 35, 40, 40, 43, 48, 26, 55, 60, 73, 67, 72, 127, 77, 126, 91, 109, 90, 96, 106, 95, 105, 96, 103,
            85, 114, 117, 81, 122, 125, 6, 134, 3, 61, 25, 60, 54, 31, 53, 49, 35, 48, 26, 60, 25, 67, 73, 66, 92,
            109, 91, 121, 84, 118, 8, 132, 134, 52, 35, 49, 127, 73, 74, 110, 90, 109, 122, 81, 84, 25, 61, 18, 53,
            34, 52, 77, 127, 74, 86, 113, 85, 31, 54, 30, 118, 85, 117, 55, 30, 54, 128, 73, 127, 64, 18, 61, 131, 65,
            66, 13, 64, 9, 8, 65, 132, 65, 9, 64
        });
        // r9077350 ground floor in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan FiveBase=new Plan(56,new int[]{
            16840, 83670, 18790, 84310, 20610, 84670, 21950, 84840, 18220, 87160, 20570, 90910, 27640, 86660, 27380,
            86220, 29650, 84850, 29950, 85330, 35190, 82190, 34870, 81720, 51580, 68250, 73560, 68020, 73510, 65230,
            51410, 65480, 41370, 52900, 38750, 55030, 38050, 55400, 37940, 55240, 36710, 55840, 36540, 55810, 35140,
            56600, 35970, 58330, 34920, 58770, 35330, 59730, 35780, 61330, 36070, 63220, 36090, 65710, 35820, 67780,
            34920, 70660, 34130, 72210, 33010, 74050, 33840, 74690, 33050, 75670, 33740, 76400, 34350, 75950, 34070,
            76360, 33610, 76830, 33500, 76770, 32850, 77390, 31410, 78510, 29550, 79590, 29050, 78540, 27560, 79150,
            25640, 79650, 26150, 82130, 25580, 82270, 25600, 82410, 24680, 82540, 24810, 83940, 22950, 84010, 20590,
            83760, 18480, 83280, 16600, 82570, 15830, 83210
        },new int[]{
            52, 1, 2, 3, 4, 5, 5, 6, 7, 11, 9, 10, 12, 13, 14, 15, 16, 17, 18, 19, 20, 23, 21, 22, 23, 24, 25, 31, 32,
            33, 36, 34, 35, 38, 39, 40, 42, 43, 44, 44, 45, 46, 46, 47, 48, 48, 49, 50, 0, 54, 55, 53, 0, 1, 3, 5, 7,
            9, 11, 8, 12, 14, 15, 23, 17, 18, 21, 23, 20, 23, 25, 26, 36, 31, 33, 34, 36, 33, 42, 11, 41, 42, 44, 46,
            46, 48, 50, 54, 0, 53, 52, 2, 3, 46, 7, 8, 36, 11, 12, 26, 17, 23, 20, 23, 18, 28, 15, 27, 31, 36, 30, 7,
            46, 50, 1, 52, 53, 27, 17, 26, 12, 30, 36, 46, 8, 42, 51, 52, 3, 17, 27, 15, 11, 42, 8, 50, 51, 3, 15, 28,
            12, 7, 50, 3, 12, 28, 29, 41, 11, 40, 30, 12, 29, 40, 11, 38, 37, 11, 36, 38, 11, 37
        });
        // w284907735 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan TowerPlan=new Plan(20,new int[]{
            -3940, 31630, -3740, 31260, -2540, 31940, -1990, 30970, -2130, 30890, -820, 28520, -1720, 28020, -1370,
            27390, -2520, 26770, -2840, 27360, -3740, 26910, -4980, 29160, -5120, 29080, -5730, 30140, -4600, 30780,
            -4780, 31160, -4550, 31300, -7020, 35780, -6650, 35990, -4180, 31520
        },new int[]{
            4, 2, 3, 4, 5, 6, 9, 7, 8, 9, 10, 11, 11, 12, 13, 14, 15, 16, 19, 17, 18, 19, 0, 1, 2, 4, 1, 7, 9, 6, 14,
            11, 13, 17, 19, 16, 11, 6, 9, 1, 11, 14, 1, 16, 19, 6, 11, 4, 4, 11, 1, 16, 1, 14
        });
    }
}
