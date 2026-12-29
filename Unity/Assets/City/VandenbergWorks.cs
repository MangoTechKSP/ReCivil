using System;
using UnityEngine;

namespace ReCivil {
    // SLC-4E, LZ-4 and the separate KVBG flight line. Plan data ©
    // OpenStreetMap contributors, ODbL. X east, Z north, Y local above grade.
    public sealed class VandenbergWorks : Form {
        public sealed class Site {
            public readonly string Id,Parent;
            public readonly double Lat,Lon;
            public readonly float HalfEast,HalfNorth;
            public Site(string id,string parent,double lat,double lon,float halfEast,float halfNorth){
                Id=id;Parent=parent;Lat=lat;Lon=lon;HalfEast=halfEast;HalfNorth=halfNorth;
            }
        }
        public const double MountLat=34.6320341,MountLon=-120.6106353;
        public static readonly Site[] Sites={
            new Site("VAFB4HIF","VAFB4E",34.63448152,-120.60887344,69,54),
            new Site("VAFB4North","VAFB4E",34.63299053,-120.61098751,22,47),
            new Site("VAFB4West","VAFB4E",34.63185757,-120.61243242,13,15),
            new Site("VAFB4Upland","VAFB4E",34.63258857,-120.61292059,14,16),
            new Site("VAFB4Processing","VAFB4E",34.63660666,-120.61227029,44,65),
            new Site("VAFB4Annex","VAFB4E",34.63666474,-120.61149927,10,34),
            new Site("VAFB4Landing","VAFB4E",34.63304291,-120.61515292,46,46),
            new Site("KVBGTerminal","KVBG",34.73443329,-120.56683984,42,43),
            new Site("KVBG1735","KVBG",34.73309888,-120.56725714,52,51),
            new Site("KVBGOperations","KVBG",34.73451451,-120.56800749,26,26),
            new Site("KVBGControl","KVBG",34.73450719,-120.56931521,23,23),
            new Site("KVBGAirside","KVBG",34.73403570,-120.56877537,36,36),
            new Site("KVBGService","KVBG",34.73500413,-120.56991885,24,25),
        };
        public static Batch Build(string id,bool far){
            var b=new Batch();
            var work=new VandenbergWorks(b,far);
            switch(id){
                // The primary mount belongs to PadArt only. Never add it to Sites.
                case "VAFB4E":work.Launch();break;
                case "VAFB4HIF":work.Integration();break;
                case "VAFB4North":work.NorthTanks();break;
                case "VAFB4West":work.RemoteTank(5.72f,12.7f);break;
                case "VAFB4Upland":work.RemoteTank(6.27f,15.2f);break;
                case "VAFB4Processing":work.Processing();break;
                case "VAFB4Annex":work.yaw=.022f;work.Shed(13.22f,59.85f,8.8f,9.8f,8,true);break;
                case "VAFB4Landing":work.Landing();break;
                case "KVBGTerminal":work.Terminal();break;
                case "KVBG1735":work.AirHangar();break;
                case "KVBGOperations":work.Operations();break;
                case "KVBGControl":work.Control();break;
                case "KVBGAirside":work.yaw=.756f;work.Shed(30.15f,59.31f,11.68f,13.72f,8,true);break;
                case "KVBGService":work.yaw=.739f;work.Shed(22.86f,36.53f,7.66f,9.09f,5,false);break;
                default:throw new ArgumentException("Unknown Vandenberg facility",nameof(id));
            }
            return b;
        }
        public static Batch BuildRails(bool far,float hifAbovePad){
            var b=new Batch();Rails(b,far,hifAbovePad);return b;
        }
        public static void Rails(Batch target,bool far,float hifAbovePad){
            Rails(target,far,hifAbovePad,2.74f);
        }
        public static void Rails(Batch target,bool far,float hifAbovePad,float depth){
            if(float.IsNaN(hifAbovePad)||float.IsInfinity(hifAbovePad))throw new ArgumentException(nameof(hifAbovePad));
            // Both endpoints can be high above the intervening slope even
            // when their elevations match. Extend the existing side faces.
            new VandenbergWorks(target,far).Corridor(hifAbovePad,Mathf.Max(2.74f,depth));
        }
        const int Zinc=0x9ba6a9,Fascia=0xe7e7e2,Shell=0xdddeda,Iron=0x3b484e,Graphite=0x272f34,Oxide=0x79746a,
            Haze=0xb8bfbd,Stone=0xafa999,Chalk=0xd3cfc0,Ice=0xa5c3cf,Ocean=0x456c80,
            Tarmac=0x606766,Coal=0x242c2e,Yellow=0xe4ad32,Red=0xc74e3d,Teal=0x527c8a;
        const int Rib=40,Metal=41,Paint=42,Concrete=43,Window=16,Glazed=18;
        static readonly Vector3 U=Vector3.up,E=Vector3.right,N=Vector3.forward;
        readonly bool far;
        VandenbergWorks(Batch target,bool far):base(target,Vector3.zero){this.far=far;}
        static Vector3 P(float x,float z)=>V(x,0,z);
        static Vector3 At(Vector3 p,float h)=>p+U*h;
        static Vector3 Left(Vector3 p)=>V(-p.z,0,p.x);
        void Rod(Vector3 a,Vector3 b,float r,int c=Zinc,int n=4,int style=Metal)=>Beam(a,b,r,c,style,n);
        void Face(Vector3 a,Vector3 b,float lo,float hi,int c,int style){
            Quad(At(a,lo),At(b,lo),At(b,hi),At(a,hi),c,style,lo);
        }
        void Cap(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int style=Metal,bool two=false){
            if(Vector3.Cross(b-a,d-a).y>0){
                Quad(a,b,c,d,col,style);if(two)Quad(d,c,b,a,col,style);
            }else{
                Quad(d,c,b,a,col,style);if(two)Quad(a,b,c,d,col,style);
            }
        }
        void Pad(float w,float d,float h,float x=0,float z=0,float angle=0){
            Box(w,d,-2.86f,h,Stone,Concrete,x,z,angle);
            if(far)return;
            int count=Mathf.CeilToInt(w/8.6f);
            for(int i=1;i<count;i++){
                var pt=Rotate(P(w*(i/(float)count-.5f),0),angle)+P(x,z);
                Box(.046f,d-.3f,h-.06f,h+.011f,Oxide,Concrete,pt.x,pt.z,angle);
            }
        }
        void Moulding(Vector3 a,Vector3 b,float r,int c=Fascia)=>Rod(a,b,r,c,far?4:7,Paint);
        void LoopRail(Vector3 a,Vector3 b,float y,int c=Yellow){
            if(far)return;
            int n=Mathf.CeilToInt((b-a).magnitude/2.56f);
            for(int i=0;i<=n;i++){
                var p=Vector3.Lerp(a,b,(float)i/n);Rod(At(p,y),At(p,y+1.08f),.046f,c,4,Paint);
            }
            for(int j=1;j<=2;j++)Rod(At(a,y+j*.54f),At(b,y+j*.54f),.043f,c,4,Paint);
        }
        void Round(float x,float z,float low,float high,float r,float top,int c,int style=Metal,int count=28,bool close=true){
            int n=far?Mathf.Max(10,count/3):count;
            Loft(Ring(n,r,low,0,1,x,z),Ring(n,top,high,0,1,x,z),c,style,close,low);
        }
        void BarrelBody(float x,float z,float y,float r,float length,float angle){
            // Axial pressure vessel with independent elliptical heads, raised
            // saddle supports, reinforcing bands and a short access nozzle.
            int n=far?12:28;
            var axis=Rotate(N,angle);var wide=Rotate(E,angle);var c=V(x,y,z);
            float mid=(length-r*1.17f)*.5f;
            Vector3[] Course(float f,float size){
                var loop=new Vector3[n];
                for(int k=0;k<n;k++){
                    float t=-k*2*Mathf.PI/n;
                    loop[k]=c+axis*f+(wide*Mathf.Cos(t)+U*Mathf.Sin(t))*size;
                }
                return loop;
            }
            // Opposite winding to an XZ ring, since extrusion is along +Z.
            void Band(float a,float ra,float b,float rb,int colour,int style=Paint,bool cap=false){
                var first=Course(a,ra);var last=Course(b,rb);
                Array.Reverse(first);Array.Reverse(last);
                Loft(first,last,colour,style,cap);
            }
            Band(-mid,r,mid,r,Shell);
            int rings=far?2:5;
            for(int j=0;j<rings;j++){
                float a=j*Mathf.PI*.5f/rings,b=(j+1)*Mathf.PI*.5f/rings;
                float f=mid+r*.585f*Mathf.Sin(a),g=mid+r*.585f*Mathf.Sin(b);
                float ra=Mathf.Max(.06f,r*Mathf.Cos(a)),rb=Mathf.Max(.06f,r*Mathf.Cos(b));
                Band(f,ra,g,rb,Fascia,Paint,j==rings-1);Band(-g,rb,-f,ra,Fascia);
            }
            for(int side=-1;side<=1;side+=2){
                var p=P(x,z)+axis*(mid*.64f*side);
                Box(1.47f*r,.71f,-.46f,y-.36f*r,Iron,Metal,p.x,p.z,angle);
                if(far)continue;
                Band(side*mid*.64f-.095f,r+.048f,side*mid*.64f+.095f,r+.048f,Zinc,Metal);
                var nozzle=c+axis*(length*.5f*side);
                Rod(nozzle-axis*.18f,nozzle+axis*.18f,.155f,Iron,10);
            }
            if(!far)Round(x,z,y+r-.12f,y+r+.34f,.163f,.161f,Steel,Metal,12);
        }
        // White, tapered truss and its lower cradle in the stowed pad pose.
        // No Falcon vehicle, movable hinge, invisible deck or crew-access tower.
        void Strongback(){
            float[] heights={4.14f,7.34f,10.72f,14.22f,18.1f,22.52f,27.18f,31.92f,36.66f,41.4f,46.2f,50.47f,54.8f};
            Vector3 Node(int i,int side,int back){
                float y=heights[i],t=(y-heights[0])/50.66f;
                float w=3.16f-t*1.21f+Mathf.Max(0,1-t*5)*.6f;
                return V(side*w,y,9.3f+t*2.2f+(back==1?5.66f-2.08f*t:0));
            }
            for(int side=-1;side<=1;side+=2){
                for(int k=0;k<2;k++)for(int i=0;i<heights.Length;i++){
                    var a=Node(i,side,k);var b=k==0?Node(i,side,1):Node(i,-side,k);
                    if(k==0 || side<0)Rod(a,b,.155f,Fascia,far?4:7,Paint);
                    if(k==0 && side<0)Rod(a,Node(i,1,0),.174f,Shell,far?4:7,Paint);
                    if(i==heights.Length-1)continue;
                    var end=Node(i+1,side,k);
                    Rod(a,end,i<4?.268f:.211f,i<2?Haze:Fascia,far?5:8,Paint);
                    if(k==0){
                        Rod(a,Node(i+1,side,1),.143f,Shell,far?4:7,Paint);
                        if(!far||i<4)Rod(b,end,.132f,Shell,far?4:7,Paint);
                    }
                    if((!far || i%2==(side==1?1:0)) && (k==1||i<4||side>0))Rod(a,Node(i+1,-side,k),.129f,Fascia,far?4:7,Paint);
                    if(!far){
                        float r=i<5?.32f:.26f;
                        Rod(a-U*.13f,a+U*.13f,r,Steel,10);
                    }
                }
                var pivot=V(side*3.72f,4.3f,9.38f);
                Cradle(side,Node(0,side,0),Node(2,side,0),pivot);
                var bottom=V(side*5.84f,1.5f,23.5f);
                var high=Node(4,side,1);
                var split=Vector3.Lerp(bottom,high,.535f);
                Rod(bottom,split,.465f,Graphite,far?6:14);
                Rod(split,high,.279f,Zinc,far?6:14);
                Rod(split,Vector3.Lerp(split,bottom,.076f),.536f,Shell,far?6:14,Paint);
                Rod(bottom-E*.7f,bottom+E*.7f,.61f,Iron,far?6:14);
                Box(2.17f,3.92f,.16f,1.42f,Iron,Metal,bottom.x,bottom.z);
                Rod(pivot-E*.75f,pivot+E*.75f,.649f,Iron,far?8:20);
                // A pair of weathered webs carries the pivot over the deck.
                Box(1.12f,1.52f,.215f,4.09f,Graphite,Metal,pivot.x,pivot.z);
                Rod(pivot,V(side*4.98f,4.95f,2.1f),.25f,Fascia,far?4:8,Paint);
                Rod(Node(2,side,0),V(side*4.98f,4.95f,2.1f),.215f,Shell,far?4:8,Paint);
                Rod(Node(1,side,0),V(side*4.98f,4.95f,2.1f),.112f,Zinc,6);
                for(int k=0;k<2;k++){
                    int j=k==1?11:9;
                    var a=Node(j,side,0);
                    var b=V(side*2.67f,a.y-.3f,6.33f);
                    Rod(a,b,.158f,Shell,far?4:8,Paint);
                    Rod(Node(j-1,side,0),b,.11f,Shell,far?4:7,Paint);
                    Rod(b,b-E*(side*.87f),.178f,Graphite,far?4:9);
                    if(!far){
                        Box(.48f,.91f,b.y-.24f,b.y+.29f,Zinc,Metal,b.x,b.z+.31f);
                        var mount=Node(j,side,0);
                        Rod(mount-U*.43f,mount+U*.31f,.31f,Iron,7);
                        for(int h=0;h<7;h++){
                            Vector3 Cable(float t)=>Vector3.Lerp(b+E*side*.22f,Node(j-1,side,0)+U*1.54f,t)-U*(8.63f*t*(1-t));
                            Rod(Cable(h/7f),Cable((h+1)/7f),.069f,Graphite,6);
                        }
                    }
                }
                if(!far){
                    for(int u=0;u<2;u++)for(int j=0;j<heights.Length-1;j++){
                        Vector3 Run(int f)=>Node(f,side,1)-E*side*(.49f+u*.37f)-N*.38f;
                        Rod(Run(j),Run(j+1),u==0?.149f:.108f,u==0?Iron:Zinc,8);
                    }
                    for(int j=2;j<heights.Length;j+=3){
                        var a=Node(j,side,1);
                        Box(1.54f,2.43f,a.y-.26f,a.y,Iron,Metal,a.x+side*.55f,a.z-.98f);
                        var outside=P(a.x+side*1.25f,a.z-2.15f);
                        var inside=P(a.x-side*.13f,a.z-2.15f);
                        Rod(outside+U*(a.y-.14f),inside+U*(a.y-1.33f),.077f,Iron);
                        LoopRail(outside,inside,a.y);
                        LoopRail(outside+N*2.31f,inside+N*2.31f,a.y);
                        if(j==5 || j==11){
                            var light=outside+U*1.1f;
                            Rod(light-U*.07f,light+U*.26f,.093f,0xff7241,6,5);
                        }
                        LoopRail(P(a.x+side*1.25f,a.z-2.15f),P(a.x+side*1.25f,a.z+.16f),a.y);
                    }
                }
            }
            var fwd=Node(12,-1,0);
            Rod(fwd-E*.4f,fwd+E*4.34f,.193f,Fascia,far?4:9);
            Rod(fwd+E*.35f,fwd+E*1.36f+U*1.17f,.115f,Steel,6);
            Rod(fwd+E*1.36f+U*1.17f,fwd+E*3.83f,.116f,Steel,6);
            if(far)return;
            Box(2.09f,1.72f,49.8f,52.2f,Oxide,Rib,0,13.4f);
            Box(2.25f,1.89f,52.2f,52.34f,Iron,Metal,0,13.4f);
            for(int k=0;k<5;k++){
                float h=50.02f+k*.345f;
                Box(1.78f,.117f,h,h+.105f,Graphite,Metal,0,12.51f);
            }
            // Small collars and split utility runs keep the rear elevation
            // distinct from the open launch-facing truss.
            for(int side=-1;side<=1;side+=2){
                for(int j=1;j<12;j++){
                    var a=Node(j,side,1)-E*side*.68f-N*.37f;
                    Rod(a-E*.41f,a+E*.41f,.088f,Haze,4,Paint);
                    var b=Node(j,side,0);
                    Rod(b+U*.16f,b-U*.16f,.298f,j<4?Iron:Zinc,6);
                }
                var run=V(side*.87f,5.05f,14.25f);
                Rod(run,run+U*44.97f,.134f,0x56616a,6);
                for(int k=0;k<4;k++){
                    float y=7.34f+k*11.26f;
                    var a=V(side*.87f,y,14.25f);
                    Rod(a+U*.15f,a-U*.15f,.186f,Shell,6,Paint);
                }
            }
            // The service ladder sits behind the cross braces. Model flat
            // rungs at walking scale and tie each stile into the rear frame.
            const float ladderRun=44.77f;
            for(int i=0;i<138;i++){
                float y=7.35f+i*(ladderRun/137);float z=15.46f+(y-7.35f)*.0024f;
                var p=V(0,y,z);
                Quad(p-E*.35f-U*.024f,p+E*.35f-U*.024f,p+E*.35f+U*.024f,p-E*.35f+U*.024f,Zinc,Metal);
            }
            for(int s=-1;s<=1;s+=2){
                Rod(V(s*.35f,7.35f,15.46f),V(s*.35f,52.12f,15.57f),.057f,Graphite,6);
                for(int j=1;j<=11;j++){
                    var rung=V(s*.35f,heights[j],15.46f+(heights[j]-7.35f)*.0024f);
                    Rod(rung,V(rung.x,rung.y,Node(j,s,1).z),.05f,Zinc);
                }
                // Tapered head with a weather hood, trim and inspection light.
                Box(.49f,1.53f,52.4f,53.17f,Iron,Metal,s*1.26f,12.43f);
                Box(.55f,1.65f,53.17f,53.37f,Haze,Paint,s*1.26f,12.43f);
                Rod(V(s*1.26f,52.75f,12.43f),Node(12,s,0),.108f,Zinc);
                Box(.33f,.08f,52.5f,53.04f,0xffdeac,5,s*1.26f,11.627f);
            }
        }
        // Flared lower cheek plates and gussets follow the open triangular
        // cradle. Their backs remain clear of the swept vehicle opening.
        void Cradle(int side,Vector3 bottom,Vector3 shoulder,Vector3 pivot){
            var front=V(side*4.98f,4.95f,2.1f);
            Box(.94f,1.57f,3.93f,4.97f,Iron,Metal,front.x,front.z);
            Box(.88f,2.02f,3.94f,4.32f,Iron,Metal,pivot.x,pivot.z);
            var toe=front+U*.32f;
            var rear=bottom+U*.76f;
            var upper=Vector3.Lerp(toe,shoulder,.66f)+U*.26f;
            var outside=E*(side*.16f);
            Quad(toe+outside,rear+outside,shoulder+outside,upper+outside,0x71777a,Paint);
            Rod(toe,upper,.142f,Haze,5,Paint);
            Rod(upper,shoulder,.184f,Zinc,5,Paint);
            if(far)return;
            for(int j=1;j<4;j++){
                var a=Vector3.Lerp(toe,rear,j*.25f)+outside;
                var b=Vector3.Lerp(upper,shoulder,j*.25f)+outside;
                Rod(a,b,.095f,Haze,4,Paint);
            }
            var pin=front+E*(side*.18f);
            Rod(pin-E*.47f,pin+E*.47f,.284f,Iron,10);
            var corner=P(side*6.13f,-2.16f);
            Box(1.22f,2.86f,3.87f,4.29f,Graphite,Metal,corner.x,corner.z);
            Loft(Rect(1.09f,2.38f,4.26f,corner.x,corner.z),Rect(.78f,1.73f,5.1f,corner.x,corner.z+.26f),0x73777a,Paint);
            for(int j=-1;j<=1;j++)Box(.06f,.18f,4.44f,4.88f,Graphite,Metal,side*6.59f,corner.z+j*.42f);
            Box(2.32f,.32f,3.95f,4.22f,Oxide,Metal,side*9.01f,-5.7f);
            for(int j=0;j<7;j++){
                var a=V(side*(8.14f+j*.29f),4.07f,-5.88f);
                Quad(a-E*.075f-U*.083f,a+E*.075f-U*.083f,a+E*.075f+U*.083f,a-E*.075f+U*.083f,0xe5c98a,5);
            }
        }

        // The projecting shade, recessed lens and dark rear are separate.
        // Only the front disc is luminous, including at long range.
        void Flood(float x,float z,float height,float angle){
            Round(x,z,-.67f,1.49f,.72f,.53f,Stone,Concrete,16);
            Round(x,z,1.42f,height,.295f,.122f,Zinc,Metal,14);
            int cols=height>18?6:3;
            var ax=Rotate(E,angle);var forward=Rotate(N,angle);
            var t=V(x,height,z);
            float half=cols*.286f;
            Rod(t-ax*half,t+ax*half,.132f,Graphite);
            if(far){
                Box(2*half,.48f,height-.48f,height+.48f,Iron,Metal,x,z,angle);
                var a=t+forward*.251f;var across=ax*(half-.11f);
                Quad(a-across-U*.34f,a+across-U*.34f,a+across+U*.34f,a-across+U*.34f,0xcad4cf,5);
                return;
            }
            for(int k=-1;k<=1;k+=2){
                var cross=t+U*(k*.285f)-forward*.21f;
                Rod(cross-ax*half,cross+ax*half,.071f,Zinc,4);
                var support=t+ax*((half-.31f)*k);
                Rod(support-U*.92f-ax*((half-.31f)*k),support,.061f,Iron);
                Rod(support-forward*.21f-U*.33f,support-forward*.21f+U*.33f,.057f,Iron);
                for(int i=0;i<cols;i++){
                    var p=t+ax*((i-(cols-1)*.5f)*.562f)+U*(k*.285f);
                    var ray=(forward-U*(k>0?.34f:.58f)).normalized;
                    var vertical=Vector3.Cross(ray,ax);
                    var rear=p-ray*.26f;var front=p+ray*.296f;
                    Vector3 Rim(int j)=>ax*Mathf.Cos(j*Mathf.PI/4)+vertical*Mathf.Sin(j*Mathf.PI/4);
                    for(int j=0;j<8;j++){
                        var u=Rim(j);var v=Rim(j+1);
                        Quad(rear+u*.182f,rear+v*.182f,front+v*.266f,front+u*.266f,Graphite,Metal);
                        var a=front+u*.221f;var b=front+v*.221f;
                        Quad(front+u*.266f,front+v*.266f,b,a,Zinc,Metal);
                        m.Tri(World(front),World(a),World(b),k>0?0xf7e6ce:0xd6e2ee,5);
                        m.Tri(World(rear),World(rear+v*.182f),World(rear+u*.182f),Iron,Metal);
                    }
                }
            }
        }

        void Launch(){
            yaw=-.1017f;
            // The exhaust recess is modelled above grade. Never carve terrain.
            Pad(26.68f,14.04f,.25f);
            Pad(16.28f,24.5f,.235f,0,19.22f);
            Box(9.87f,9.87f,.256f,.306f,Coal,Concrete);
            for(int s=-1;s<=1;s+=2){
                float x=s*8.94f;
                Loft(Rect(8.45f,13.62f,-.93f,x,0),Rect(7.38f,12.8f,3.64f,x,0),Stone,Concrete);
                Box(7.98f,13.18f,3.64f,3.95f,Iron,Metal,x);
                Box(2.7f,14.65f,1.02f,4.03f,Iron,Metal,s*5.92f,5.98f);
                Box(2.9f,7.75f,-.6f,3.98f,Oxide,Concrete,s*4.35f,10.7f);
                for(int k=-1;k<=1;k+=2){
                    Box(9.6f,.61f,2.97f,3.81f,Iron,Metal,0,s*(5.14f+k*.42f));
                    Rod(V(s*4.93f,3.02f,k*4.8f),V(s*2.88f,4.31f,k*2.83f),.446f,Iron,far?6:12);
                    Box(1.49f,1.49f,4.1f,4.56f,Graphite,Metal,s*2.92f,k*2.87f,.7854f);
                    Round(2.92f*s,2.87f*k,4.53f,4.92f,.406f,.326f,Oxide,Metal,14);
                }
                var foot=V(s<0?-6.50f:5.26f,.341f,s<0?30.711f:30.280f);
                var head=V(s*5.79f,.377f,12.79f);
                Rod(foot,head,.132f,Iron,far?4:7);
                if(!far){
                    LoopRail(P(s*12.73f,-6.19f),P(s*12.73f,6.18f),3.95f);
                    LoopRail(P(s*7.02f,-6.4f),P(s*12.68f,-6.4f),3.95f);
                    LoopRail(P(s*7.16f,6.4f),P(s*12.68f,6.4f),3.95f);
                    Box(1.68f,14f,3.95f,4.117f,Zinc,Metal,s*10.73f);
                    for(int k=0;k<14;k++){
                        float h=3.94f-(k+1)*.271f;
                        Box(1.52f,.389f,h-.152f,h,Iron,Metal,s*10.73f,7.15f+k*.376f);
                    }
                    for(int k=-1;k<=1;k+=2){
                        var a=V(s*10.73f+k*.72f,4.86f,6.69f);var b=V(a.x,1.11f,12.43f);
                        Rod(a,b,.06f,Yellow,6,Paint);
                        for(int j=0;j<=4;j++){
                            var p=Vector3.Lerp(a,b,j/4f);
                            Rod(p-U*1.06f,p,.052f,Yellow,5,Paint);
                        }
                    }
                    for(int k=0;k<9;k++){
                        var p=P(s*5.79f,13.45f+k*2.08f);
                        Box(1.31f,.346f,.193f,.375f,Oxide,Concrete,p.x,p.z);
                    }
                }
            }
            int n=far?16:48;
            for(int k=0;k<n;k++){
                float a=k*2*Mathf.PI/n,b=(k+1)*2*Mathf.PI/n;
                Vector3 Slot(float t,float y,float r)=>Polar(r,y,t);
                Cap(Slot(a,4.17f,3.57f),Slot(a,4.17f,5.21f),Slot(b,4.17f,5.21f),Slot(b,4.17f,3.57f),Iron);
                Face(Slot(a,0,3.57f),Slot(b,0,3.57f),2.97f,4.17f,Coal,Metal);
                Face(Slot(b,0,5.21f),Slot(a,0,5.21f),2.97f,4.17f,Graphite,Metal);
                if(!far&&k%2==0)Rod(Slot(a,3.09f,5.33f),Slot(a,4.19f,5.33f),.123f,Oxide,6);
            }
            Strongback();
            yaw=0;
            Flood(-28,10,24.3f,-1.91f);Flood(26.72f,18.35f,14.32f,2.31f);
            Flood(29.28f,-16.4f,12.58f,1.23f);Flood(-21.28f,-19.36f,11.32f,-.65f);
            Utilities();
        }
        void RemoteTank(float r,float height){
            float baseR=r+1.82f;
            Round(0,0,-3.38f,.36f,baseR+.37f,baseR,Stone,Concrete,64);
            Round(0,0,.36f,.91f,r+.48f,r+.32f,Graphite,Metal,56);
            Round(0,0,.91f,height,r,r,Shell,Paint,56,false);
            int n=far?3:7;
            for(int i=0;i<n;i++){
                float a=i*Mathf.PI*.5f/n,b=(i+1)*Mathf.PI*.5f/n;
                Round(0,0,height+.29f*r*Mathf.Sin(a),height+.29f*r*Mathf.Sin(b),r*Mathf.Cos(a),Mathf.Max(.15f,r*Mathf.Cos(b)),Fascia,Paint,56,i==n-1);
            }
            float high=height+.29f*r;
            Round(0,0,high-.21f,high+.57f,.72f,.72f,Iron,Metal,20);
            Round(0,0,high+.57f,high+.76f,.85f,.79f,Zinc,Metal,20);
            float pipe=r+.26f;
            Rod(V(pipe,.48f,0),V(pipe,height+.78f,0),.176f,Iron,far?5:12);
            Rod(V(pipe,height+.78f,0),V(r*.36f,high+.21f,0),.15f,Steel,far?5:12);
            if(far)return;
            int pieces=Mathf.CeilToInt(height/3.18f);
            for(int i=1;i<=pieces;i++){
                float y=.91f+(height-.91f)*i/pieces;
                Round(0,0,y-.071f,y+.085f,r+.075f,r+.075f,Haze,Metal,56,false);
            }
            int spans=Mathf.CeilToInt(r*2.76f);
            for(int j=0;j<spans;j++){
                float a=j*2*Mathf.PI/spans,b=(j+1)*2*Mathf.PI/spans;
                var p=Polar(r+.57f,height,a);var q=Polar(r+.57f,height,b);
                Cap(Polar(r-.14f,height,a),p,q,Polar(r-.14f,height,b),Zinc);
                Rod(p,p+U*1.03f,.043f,Oxide);
                Rod(p+U*1.03f,q+U*1.03f,.04f,Steel);
                Rod(p+U*.54f,q+U*.54f,.04f,Steel);
                if(j%2==0)Rod(p,Polar(r,height-.81f,a),.049f,Iron);
            }
            for(int s=-1;s<=1;s+=2){
                Rod(V(r+.43f,.48f,s*.33f-1.43f),V(r+.43f,height+1.18f,s*.33f-1.43f),.062f,Iron,6);
            }
            int steps=Mathf.FloorToInt(height/.49f);
            for(int i=0;i<steps;i++){
                float y=.65f+i*.49f;
                Rod(V(r+.42f,y,-1.76f),V(r+.42f,y,-1.10f),.047f,Iron);
            }
        }
        // The two broad mapped tank outlines represent groups of horizontal
        // vessels. Keep the rows separate with a manifold at one end.
        void Bank(int count,float spacing,float length,float radius){
            float width=spacing*count;
            Pad(width+1.2f,length+2.47f,.18f);
            for(int i=0;i<count;i++){
                float x=(i-(count-1)*.5f)*spacing;
                BarrelBody(x,0,radius+.79f,radius,length,0);
                if(!far){
                    var p=V(x,radius+.79f,length*.5f+.54f);
                    Rod(p-N*.78f,p,.165f,Zinc,8);
                    Rod(p,V(x,.95f,p.z),.149f,Iron,8);
                }
            }
            Rod(V(-width*.5f,.95f,length*.5f+.54f),V(width*.5f,.95f,length*.5f+.54f),.227f,Iron,far?5:10);
            if(!far){
                Box(.94f,width+1,.69f,.91f,Steel,Metal,0,length*.5f+.54f,Mathf.PI*.5f);
                for(int i=-1;i<=1;i++)Box(.67f,.94f,-.68f,.71f,Stone,Concrete,i*width*.41f,length*.5f+.54f);
                LoopRail(P(-width*.5f,length*.5f+1f),P(width*.5f,length*.5f+1f),.91f);
            }
        }
        void NorthTanks(){
            yaw=-.091f;Bank(6,4.53f,21.79f,2.01f);yaw=0;
            Pad(7.42f,20.82f,.22f,9.34f,-33f,-.146f);
            BarrelBody(9.34f,-33f,3.65f,2.86f,18.81f,-.146f);
            Rod(V(8,1,-23.95f),V(5,1,-9.8f),.237f,Iron,far?5:12);
        }
        void Utilities(){
            origin=P(-72.96f,-61.43f);
            yaw=-.889f;Bank(4,4.82f,18.68f,2.07f);yaw=0;
            origin=Vector3.zero;
            Pad(21.8f,14.75f,.22f,-21.74f,47.64f,-.052f);
            Pad(12.14f,15.77f,.22f,-46.16f,-33.71f,-.098f);
            float[] x={-14.29f,-17.78f,-21.46f,-25.24f,-29.23f,-41.77f,-46.29f,-50.04f};
            for(int i=0;i<x.Length;i++){
                float z=i<5?47.48f+.092f*i:i==5?-34.67f:-33.41f;
                BarrelBody(x[i],z,2.21f,1.52f,12.32f,i<5?-.055f:-.097f);
                if(!far){
                    float dir=i<5?-1:1;
                    var a=V(x[i]+.43f*dir,2.21f,z+6.16f*dir);
                    var b=a+N*dir*.79f;
                    Rod(a,b,.119f,Iron,9);Rod(b,b-U*1.42f,.112f,Steel,9);
                }
            }
            if(!far){
                void Rack(Vector3 a,Vector3 b){
                    var across=Left((b-a).normalized);
                    for(int k=-1;k<=1;k++)Rod(a+across*.31f*k,b+across*.31f*k,.128f,k==0?Zinc:Iron,8);
                    int num=Mathf.CeilToInt((a-b).magnitude/4.24f);
                    for(int j=1;j<num;j++){
                        var p=Vector3.Lerp(a,b,(float)j/num);
                        Rod(p-across*.53f-U*.17f,p+across*.53f-U*.17f,.129f,Oxide);
                        Rod(p-U*.18f,p-U*1.16f,.173f,Iron);
                    }
                }
                Rack(V(-30.28f,.8f,40.64f),V(-10.83f,.8f,40.2f));Rack(V(-10.83f,.8f,40.2f),V(-9.91f,.8f,6.17f));
                Rack(V(-52,.8f,-26.19f),V(-36,.8f,-27.46f));Rack(V(-36,.8f,-27.46f),V(-10.6f,.8f,-6.37f));
                Rack(V(-63,.8f,-53.71f),V(-36,.8f,-27.46f));
            }
            BarrelBody(11.64f,-28.42f,3.58f,2.92f,13.15f,-.05f);
            Round(22.57f,-24.86f,-1.04f,4.37f,1.97f,1.97f,Shell,Paint,24);
            Round(22.57f,-24.86f,4.37f,4.82f,1.97f,.58f,Fascia,Paint,24);
            origin=P(-64.43f,-26.53f);yaw=-.125f;
            Shed(20.73f,13.37f,5.29f,6.02f,4,false);
            var basePoint=P(-55.9f,33.1f);
            yaw=-.118f;
            origin=basePoint+Rotate(P(-3.78f,2.58f),yaw);Shed(31.15f,14.56f,7.13f,8.46f,6,false);
            origin=basePoint+Rotate(P(17.4f,.68f),yaw);Shed(11.28f,12.1f,4.55f,5.06f,3,false);
            origin=basePoint+Rotate(P(-1.88f,-9.64f),yaw);Shed(8.53f,9.89f,5.28f,5.87f,3,false);
            origin=basePoint+Rotate(P(-10.37f,-7.77f),yaw);Shed(8.26f,6.11f,4.54f,4.97f,3,false);
            origin=Vector3.zero;yaw=0;
        }
        void Landing(){
            // LZ-4 is scenery. No duplicate launch or landing selector.
            Round(0,0,-3.4f,.071f,44.47f,43.59f,Oxide,Concrete,108);
            Round(0,0,.071f,.16f,43.14f,43.14f,Chalk,Concrete,108);
            Round(0,0,.16f,.187f,36.14f,36.14f,0xcac7ba,Concrete,108);
            Round(0,0,.187f,.215f,15.89f,15.89f,0xb2afa2,Concrete,80);
            int n=far?36:108;
            void Stripe(float r,float w,float y,int col){
                for(int j=0;j<n;j++){
                    float a=2*Mathf.PI*j/n,b=2*Mathf.PI*(j+1)/n;
                    Cap(Polar(r,y,a),Polar(r+w,y,a),Polar(r+w,y,b),Polar(r,y,b),col,Paint);
                }
            }
            Stripe(34.31f,.26f,.209f,Chalk);Stripe(14.66f,.32f,.236f,Chalk);Stripe(39.43f,.21f,.179f,Stone);
            for(int j=0;j<4;j++){
                float a=j*Mathf.PI*.5f;var p=Polar(22.62f,0,a);
                Box(11.08f,.55f,.15f,.209f,Fascia,Paint,p.x,p.z,a);
            }
            if(far)return;
            for(int j=0;j<32;j++){
                float a=j*Mathf.PI/16f;var p=Polar(39.86f,0,a);
                Box(6.09f,.074f,.115f,.166f,Oxide,Concrete,p.x,p.z,a);
            }
        }
        // Closed secondary buildings are simple folded gables with their
        // jambs, recessed shutters, plinths, eaves and vented service doors.
        void Shed(float w,float d,float h,float ridge,int bays,bool high){
            float x=w*.5f,z=d*.5f;
            Box(w+.26f,d+.26f,-2.64f,.79f,Stone,Concrete);
            Box(w,d,.79f,h,Chalk,Rib);
            for(int s=-1;s<=1;s+=2){
                var front=V(s*x,h,-z);
                var back=V(s*x,h,z);
                var a=V(0,ridge,-z-.38f);var b=V(0,ridge,z+.38f);
                Cap(front+P(s*.46f,-.38f),a,b,back+P(s*.46f,.38f),high?Steel:Haze,Metal);
                m.Tri(World(V(-x*s,h,z*s)),World(V(x*s,h,z*s)),World(V(0,ridge,z*s)),Chalk,Rib);
                if(far)continue;
                Moulding(front,back,.137f,Oxide);
                Moulding(front,a,.122f,Iron);Moulding(back,b,.122f,Iron);
                for(int i=0;i<=bays;i++){
                    float f=d*(i/(float)bays-.5f);
                    Box(.17f,.29f,.69f,h,Zinc,Metal,x*s,f);
                    if(i==bays)continue;
                    Box(.19f,d/bays*.63f,h*.58f,h*.81f,Ocean,Window,s*x,f+d/bays*.5f);
                }
            }
            int doors=high?1:Mathf.Clamp(Mathf.FloorToInt(w/9.21f),1,4);
            float span=Mathf.Min(w/(doors+.4f),high?14.1f:6.73f);
            float gate=high?h-.64f:Mathf.Min(h-.65f,4.83f);
            for(int i=0;i<doors;i++){
                float f=span*(i-(doors-1)*.5f);
                Box(span*.91f,.24f,.079f,gate,Iron,Metal,f,-z);
                if(far)continue;
                Box(span*.83f,.15f,.102f,gate-.247f,Haze,Rib,f,-z-.085f);
                for(int k=1;k<=5;k++)Box(span*.83f,.13f,gate*k/6-.037f,gate*k/6+.037f,Oxide,Metal,f,-z-.123f);
                Box(span*.96f,.68f,gate,gate+.16f,Zinc,Metal,f,-z-.23f);
            }
            if(!far){
                for(int k=-1;k<=1;k+=2){
                    Box(1.26f,.24f,.065f,2.54f,Iron,Metal,k*w*.389f,z);
                    Box(1.74f,1.14f,2.52f,2.74f,Zinc,Metal,k*w*.389f,z+.35f);
                }
                Moulding(V(0,ridge,-z-.38f),V(0,ridge,z+.38f),.144f,Fascia);
            }
        }
        // An open-span trussed building. The HIF and 1735 have different
        // spans, pitches, portals and service rooms, but share steel details.
        void Hangar(float width,float depth,float h,float ridge,float opening,float clear,int bays,bool through){
            float x=width*.5f,z=depth*.5f,r=opening*.5f;
            float jamb=x-r;
            int wall=through?0xbeb8aa:0xe3ddc6;
            Pad(width+.41f,depth+.28f,.165f);
            for(int s=-1;s<=1;s+=2){
                Box(.46f,depth,-1.4f,h,wall,Rib,(x-.23f)*s);
                Box(.64f,depth,-.68f,1.16f,Stone,Concrete,(x-.23f)*s);
                var front=V(s*(x+.41f),h,-z-.58f);
                var back=V(s*(x+.41f),h,z+.58f);
                var a=V(0,ridge,-z-.58f);var b=V(0,ridge,z+.58f);
                // The city material is two-sided. Separate the lower liner
                // from the HIF roof skin to prevent coplanar flicker.
                Cap(front,a,b,back,through?Zinc:Haze,Metal,through);
                if(!through){
                    var delta=U*.21f;
                    Quad(front-delta,a-delta,b-delta,back-delta,0x979a97,Rib);
                    Quad(a-delta,front-delta,front,a,Iron,Metal);
                    Quad(back-delta,b-delta,b,back,Iron,Metal);
                    Quad(front,front-delta,back-delta,back,Zinc,Metal);
                }
                Moulding(front,back,.242f,Iron);Moulding(front,a,.225f,Iron);Moulding(back,b,.225f,Iron);
                float edge=z*s;
                if(through||s<0){
                    for(int j=-1;j<=1;j+=2){
                        Box(jamb,1.04f,.09f,h,wall,Rib,j*(x-.5f*jamb),edge-s*.52f);
                        Box(.39f,1.08f,.16f,clear+.62f,Zinc,Metal,j*r,edge-.49f*s);
                        if(far)continue;
                        Box(.58f,1.46f,.16f,clear-.22f,Iron,Metal,j*(r+.22f),edge-s*1.72f);
                        if(!through){
                            Box(.74f,.23f,2.39f,2.56f,0xffdfa4,5,j*(x-1.26f),edge+s*.31f);
                            Box(.18f,.19f,4.16f,4.55f,0xf2b65c,5,j*(r+.43f),edge+s*.16f);
                            for(int h0=0;h0<4;h0++){
                                float low=.52f+h0*.44f;
                                Box(.37f,.14f,low,low+.21f,Yellow,Paint,j*(r+.45f),edge+s*.12f);
                            }
                        }
                        for(int k=0;k<4;k++)Box(.31f,opening*.025f,.16f,clear-.42f,k%2==0?Zinc:Haze,Rib,j*(r+.27f*k),edge-s*(1.06f+k*.52f));
                        Box(1.13f,.25f,.118f,2.58f,Iron,Metal,j*(x-1.26f),edge+s*.07f);
                        Box(1.82f,.78f,2.58f,2.78f,Graphite,Metal,j*(x-1.26f),edge+s*.21f);
                        Box(.27f,.28f,clear-.8f,clear-.5f,Yellow,Paint,j*(r+.51f),edge+s*.03f);
                    }
                    Box(opening,1.18f,clear,h,wall,Rib,0,edge-s*.56f);
                    Box(opening+.45f,through?1.43f:3.62f,clear-.46f,clear,Zinc,Metal,0,edge+s*(through?.29f:1.25f));
                    if(!far){
                        for(int j=0;j<=6;j++)Box(.193f,through?1.42f:3.61f,clear-.52f,clear-.4f,Iron,Metal,(j/6f-.5f)*opening,edge+s*(through?.29f:1.25f));
                        Box(opening+.25f,.27f,clear-1.65f,clear-.48f,Graphite,Metal,0,edge-s*1.64f);
                        Box(opening+.03f,.29f,clear-1.41f,clear-.98f,Yellow,Paint,0,edge-s*1.78f);
                    }
                }else{
                    Box(width,.72f,.12f,h,wall,Rib,0,edge-.36f);
                    Box(opening*.58f,.61f,.15f,clear*.60f,Iron,Metal,0,edge-.67f);
                    Box(opening*.52f,.47f,.19f,clear*.56f,Tarmac,Rib,0,edge-.8f);
                }
                m.Tri(World(V(-s*x,h,edge)),World(V(s*x,h,edge)),World(V(0,ridge,edge)),wall,Rib);
                if(far)continue;
                for(int j=0;j<=bays;j++){
                    float t=depth*((float)j/bays-.5f);
                    Box(.34f,.38f,.18f,h,Steel,Metal,x*s,t);
                    if(j<bays){
                        float zt=t+depth/bays*.5f;
                        if(through || j%3==1){
                            Box(.42f,depth/bays*.84f,h*.65f,h*.79f,Ocean,through?Window:47,x*s,zt);
                            Box(.56f,depth/bays*.88f,h*.79f,h*.79f+.21f,Iron,Metal,x*s,zt);
                        }
                        if(j%2==1){
                            Box(.34f,1.16f,.165f,2.74f,Dark,Paint,x*s,zt);
                            Box(1.29f,1.72f,2.73f,2.98f,Haze,Metal,(x+.486f)*s,zt);
                        }
                    }
                    if(j==0||j==bays)continue;
                    var foot=V((x-1.07f)*s,.165f,t);var head=V(foot.x,h-.4f,t);
                    Rod(foot,head,.264f,Iron,6);
                    Rod(head,V(0,ridge-.38f,t),.24f,Zinc,6);
                    Rod(head-U*1.81f,V(0,h-2.21f,t),.196f,Iron,6);
                    Rod(head-U*4.62f,V(foot.x*.75f,h-2.21f,t),.157f,Zinc,6);
                    for(int k=0;k<4;k++){
                        float q=k*.25f,v=q+.125f;
                        var top=V(foot.x*(1-v),h-.38f+(ridge-h)*v,t);
                        Rod(V(foot.x*(1-q),h-2.21f,t),top,.128f,Steel);
                        Rod(top,V(foot.x*(.75f-q),h-2.21f,t),.128f,Steel);
                    }
                    var edgePoint=V((x+.38f)*s,h+.033f,t);
                    Rod(edgePoint,V(0,ridge+.043f,t),.055f,Oxide);
                }
                int lights=through?3:10;
                for(int k=0;k<lights;k++){
                    float t=depth*((k+.5f)/lights-.5f)*.96f;
                    var p=V(.58f*s*x,h+(ridge-h)*.42f,t);
                    if(!through){
                        var e=V(s*1.76f,-(ridge-h)*1.76f/x,0);
                        Cap(p-e-N*.46f+U*.088f,p+e-N*.46f+U*.088f,p+e+N*.46f+U*.088f,p-e+N*.46f+U*.088f,Glass,48);
                        for(int j=-1;j<=1;j+=2){
                            var sill=p+N*(j*.473f)+U*.09f;
                            Rod(sill-e,sill+e,.039f,Steel,4);
                        }
                        Rod(p-e+U*.12f,p+e+U*.12f,.061f,Zinc);
                        continue;
                    }
                    Box(1.64f,2.86f,p.y-.45f,p.y+.42f,Iron,Metal,p.x,t);
                    Box(1.88f,3.01f,p.y+.41f,p.y+.68f,Fascia,Metal,p.x,t);
                }
            }
            if(!through){
                for(int j=-1;j<=1;j+=2){
                    float x0=j*r*.76f;
                    Box(3.44f,.31f,clear-.44f,clear-.21f,0xffe0a9,5,x0,-z-3.075f);
                    if(far)continue;
                    for(int k=1;k<bays;k++){
                        float t=depth*((float)k/bays-.5f);
                        Box(.71f,3.44f,h-2.61f,h-2.37f,Iron,Metal,x0,t);
                        Box(.59f,3.16f,h-2.64f,h-2.59f,0xf9eac7,5,x0,t);
                        Rod(V(x0,h-2.2f,t),V(x0,h-2.49f,t),.081f,Iron);
                    }
                }
            }
            Moulding(V(0,ridge,-z),V(0,ridge,z),.234f,Fascia);
            if(!far){
                for(int k=-1;k<=1;k+=2)Box(.134f,depth-.6f,.143f,.188f,Yellow,Paint,k*(r-.56f));
                if(!through){
                    for(int k=-1;k<=1;k+=2)Box(.27f,depth,.138f,.31f,Iron,Metal,6.755f*k+1.147f);
                    // High-level wall beams, suspended luminaires and the
                    // yellow crane return frame sit behind the clear doorway.
                    for(int sign=-1;sign<=1;sign+=2){
                        float railX=(x-1.16f)*sign;
                        Box(.64f,depth-1.53f,h-5.24f,h-4.88f,Iron,Metal,railX);
                        Box(.19f,depth-1.53f,h-4.89f,h-4.52f,Zinc,Metal,railX);
                        for(int j=1;j<bays;j++){
                            float t=(j/(float)bays-.5f)*depth;
                            Box(.98f,.45f,h-5.43f,h-5.19f,Zinc,Metal,railX,t);
                            if(j%2==0){
                                var a=V(railX,h-5.32f,t);
                                Rod(a,a-E*(sign*1.17f)-U*.74f,.081f,Steel,5);
                                Box(1.42f,.25f,h-6.09f,h-5.87f,0xffdca2,5,railX-sign*1.05f,t);
                            }
                        }
                        Box(1.82f,.77f,h-4.95f,h-3.24f,Iron,Metal,railX,-z+14f);
                        for(int j=0;j<6;j++){
                            float t=-z+4.4f+j*3.81f;
                            Box(.21f,2.4f,.19f,.207f,Chalk,Paint,sign*10.37f,t);
                        }
                    }
                    Box(width-2.15f,1.32f,h-4.72f,h-3.42f,Yellow,Paint,0,-z+14f);
                    Box(width-2.15f,.46f,h-4.9f,h-4.64f,Iron,Metal,0,-z+14f);
                    Box(3.46f,2.62f,h-5.96f,h-4.87f,Oxide,Metal,-4.25f,-z+14f);
                }
            }
        }
        void Integration(){
            yaw=-.909f;
            origin=Rotate(P(-.525f,-15.61f),yaw);
            Hangar(35.81f,85.57f,20.77f,23.67f,26.98f,18.64f,10,false);
            origin=Rotate(P(-.7f,42.16f),yaw);Shed(27.57f,29.99f,12.74f,14.47f,5,true);
            origin=Rotate(P(10.53f,62.4f),yaw);Shed(18.12f,10.93f,7.16f,8.4f,3,false);
            origin=Rotate(P(16.41f,55.38f),yaw);Shed(6.34f,3.1f,5.54f,5.83f,2,false);
        }
        void Processing(){
            yaw=.026f;
            origin=Rotate(P(-.34f,-3.27f),yaw);
            Shed(25.04f,100.47f,13.45f,15.74f,13,true);
            origin=Rotate(P(5.93f,53.19f),yaw);Shed(12.52f,12.32f,7.36f,8.14f,4,false);
            origin=P(33.4f,-50.27f);yaw=.015f;Shed(10.66f,22.4f,5.68f,6.73f,4,false);
        }
        void AirHangar(){
            yaw=-.814f;
            // The drive-through's eaves step down over the two workshops.
            // Keep the higher, open structure and both end doors in both LODs.
            Hangar(47.72f,85.12f,16.75f,19.47f,38.26f,14.41f,12,true);
            for(int s=-1;s<=1;s+=2){
                var p=P(s*22.26f,0);
                Box(2.91f,81.68f,.17f,5.7f,Stone,Concrete,p.x);
                if(far)continue;
                for(int z=-36;z<37;z+=8){
                    Box(2.65f,1.78f,5.68f,6.1f,Steel,Metal,p.x,z);
                    Box(.36f,4.61f,2.16f,3.72f,Ocean,Window,s*23.77f,z);
                }
                Box(1.36f,1.58f,13.84f,19.96f,Oxide,Metal,0,19.66f*s);
                Box(2.57f,2.72f,19.96f,20.41f,Fascia,Metal,0,19.66f*s);
                for(int dir=-1;dir<=1;dir+=2){
                    var a=V(s*23.97f,16.95f,19.66f*dir);
                    var b=V(0,19.67f,19.66f*dir);
                    Rod(a,b,.208f,Zinc,7);
                }
            }
        }
        void Operations(){
            yaw=-.791f;
            // The mapped fire station includes an offset deep apparatus bay
            // and an office strip with a flat roof.
            Box(43.38f,20.93f,-2.92f,5.18f,Chalk,Concrete);
            Box(43.79f,21.44f,5.18f,5.57f,Shell,Metal);
            Box(27.74f,13.07f,.08f,7.13f,Stone,Rib,-5.73f,-3.92f);
            Box(28.1f,13.35f,7.13f,7.53f,Haze,Metal,-5.73f,-3.92f);
            for(int k=0;k<4;k++){
                float x=-15.86f+k*6.78f;
                Box(5.81f,.43f,.09f,5.9f,Iron,Metal,x,-10.52f);
                Box(5.31f,.46f,.11f,5.57f,0xb79275,Rib,x,-10.59f);
                if(far)continue;
                for(int j=0;j<4;j++)Box(1.07f,.12f,2.68f,3.4f,Dark,Window,x+(j-1.5f)*1.23f,-10.81f);
                for(int j=1;j<7;j++)Box(5.28f,.13f,.78f*j,.78f*j+.043f,Oxide,Metal,x,-10.797f);
                Box(5.95f,.8f,5.81f,6.13f,Oxide,Metal,x,-10.82f);
                Box(1.63f,2.24f,7.53f,8.16f,Steel,Metal,x,-2.79f);
            }
            if(far)return;
            for(int i=0;i<8;i++){
                float x=-18.85f+i*5.28f;
                Box(4.12f,.22f,1.83f,3.79f,Ocean,Window,x,10.45f);
                Box(4.65f,.52f,3.78f,4.08f,Steel,Metal,x,10.62f);
            }
            Box(5.67f,.31f,1.04f,3.71f,Ocean,Glazed,14.88f,-10.55f);
            Box(9.11f,1.86f,3.69f,4.12f,Haze,Metal,14.87f,-11.12f);
        }
        void Control(){
            // Legacy tower on w747821272. The proposed replacement is not
            // superimposed. Approximate 440 ft MSL top, 350 ft MSL apron.
            yaw=-.874f;
            Box(37.09f,15.83f,-2.67f,4.51f,Chalk,Concrete);
            Box(37.49f,16.23f,4.51f,4.9f,Haze,Metal);
            if(!far)for(int i=0;i<9;i++){
                float x=(i-4)*4.04f;
                for(int s=-1;s<=1;s+=2){
                    Box(3.21f,.23f,1.15f,3.14f,Ocean,Window,x,s*7.91f);
                    Box(3.47f,.67f,3.16f,3.41f,Oxide,Metal,x,s*8.08f);
                }
            }
            origin=Rotate(P(.42f,-.58f),yaw);
            Loft(Rect(7.61f,7.26f,4.86f),Rect(6.22f,6.07f,16.72f),Shell,Concrete);
            Box(7.11f,7.03f,16.72f,18.04f,Stone,Concrete);
            Box(7.41f,7.25f,18.04f,18.64f,Iron,Metal);
            void Tier(float r,float h,float s,float top,int c,int style,bool cap=false){
                Loft(Ring(8,r,h,Mathf.PI/8),Ring(8,s,top,Mathf.PI/8),c,style,cap);
            }
            Tier(4.05f,18.64f,5.91f,19.61f,Shell,Metal);
            Tier(5.91f,19.61f,5.91f,19.95f,Iron,Metal,true);
            Tier(4.02f,19.94f,4.02f,20.69f,Oxide,Metal);
            Tier(4.02f,20.69f,4.71f,23.58f,0x325f72,Glazed);
            Tier(5.17f,23.58f,5.16f,23.96f,Graphite,Metal,true);
            Tier(5.16f,23.96f,2.19f,24.64f,Shell,Metal,true);
            Round(.58f,-.57f,24.45f,27.52f,.124f,.069f,Iron,Metal,12);
            if(far)return;
            for(int i=0;i<8;i++){
                float a=(i+.5f)*Mathf.PI*.25f,b=a+Mathf.PI*.25f;
                Rod(Polar(4.05f,20.69f,a),Polar(4.73f,23.62f,a),.102f,Iron,6);
                LoopRail(Polar(5.74f,0,a),Polar(5.74f,0,b),19.94f,Zinc);
                if(i%2==0)Rod(Polar(3.84f,24.06f,a),Polar(3.84f,25.96f,a),.055f,Iron);
            }
            for(int i=0;i<3;i++)for(int s=-1;s<=1;s+=2){
                float z=s*(3.55f-.196f*i);
                Box(4.64f,.36f,6.35f+3.61f*i,8.08f+3.61f*i,Ocean,Window,0,z);
                Box(5.08f,.67f,8.08f+3.61f*i,8.37f+3.61f*i,Oxide,Metal,0,z);
            }
        }
        void Terminal(){
            // w747821279 has a re-entrant southeast court. Its two unequal
            // wings, service return and airside frontage are kept distinct.
            yaw=-.816f;
            void Room(float a,float b,float c,float d,float h,int col){
                float x=(a+c)*.5f,z=(b+d)*.5f;
                Box(c-a,d-b,-2.76f,.74f,Stone,Concrete,x,z);
                Box(c-a,d-b,.74f,h,col,Concrete,x,z);
                Box(c-a+.31f,d-b+.31f,h,h+.39f,Shell,Metal,x,z);
                if(far)return;
                for(int j=-1;j<=1;j+=2){
                    Box(c-a,.21f,h+.38f,h+.63f,Oxide,Metal,x,j==1?b:d);
                    Box(.22f,d-b,h+.38f,h+.63f,Oxide,Metal,j==1?a:c,z);
                }
            }
            Room(-26.17f,-23.52f,13.53f,24.54f,6.77f,Chalk);
            Room(13.53f,-23.52f,31.12f,-6.34f,5.46f,Shell);
            Room(13.53f,-6.34f,21.19f,-1.92f,4.91f,Haze);
            Room(13.53f,10.08f,28.8f,24.54f,5.73f,Chalk);
            Box(27.35f,8.68f,6.78f,7.99f,Haze,Rib,-5.41f,-9.82f);
            Box(27.76f,9.2f,7.99f,8.27f,Fascia,Metal,-5.41f,-9.82f);
            Box(27.44f,.27f,1.22f,4.36f,Ocean,Glazed,-6.18f,-23.56f);
            Box(27.95f,2.67f,4.36f,4.61f,Iron,Metal,-6.18f,-24.61f);
            Box(20.25f,.29f,.17f,4.53f,Ocean,Glazed,-6.88f,24.56f);
            Box(22.76f,2.86f,4.53f,4.94f,Zinc,Metal,-6.88f,25.78f);
            if(far)return;
            for(int j=0;j<=8;j++){
                float x=-19.84f+j*3.42f;
                Box(.19f,.41f,1.14f,4.42f,Zinc,Metal,x,-23.69f);
                if(j%2==0)Rod(V(x,.09f,-25.61f),V(x,4.48f,-25.61f),.146f,Iron,9);
                float k=-16.95f+j*2.52f;
                Box(.19f,.34f,.16f,4.58f,Oxide,Metal,k,24.63f);
                if(j%2==0)Rod(V(k,-.28f,26.83f),V(k,4.59f,26.83f),.137f,Iron,8);
            }
            for(int j=0;j<=9;j++){
                float z=-20.18f+j*4.56f;
                Box(.27f,3.32f,1.63f,3.74f,Ocean,Window,-26.17f,z);
                Box(.67f,3.61f,3.71f,3.95f,Oxide,Metal,-26.35f,z);
            }
            for(int i=0;i<4;i++){
                float x=2.8f+i*2.54f;
                Box(2.09f,4.31f,7.08f,7.89f,Zinc,Rib,x,3.22f);
                Round(x,3.22f,7.86f,8.01f,.78f,.78f,Iron,Metal,18);
                Round(x,3.22f,8.01f,8.17f,.22f,.19f,Steel,Metal,12);
            }
            Box(4.97f,.26f,.12f,3.16f,Teal,Glazed,21.62f,10.08f);
            Box(6.74f,2.14f,3.14f,3.44f,Iron,Metal,21.62f,9.12f);
        }
        // w562306537 and w562306538 are independent mapped rail alignments.
        // Sample by distance so both deck edges follow the same cross-section.
        static readonly Vector3[] WestRail={
            P(-3.35f,31.21f),P(-.75f,58.73f),P(3.13f,82.37f),P(8.96f,106.01f),P(18.02f,130.30f),P(29.68f,154.58f),
            P(45.87f,180.17f),P(64.33f,201.54f),P(67.15f,204.13f),P(88.29f,223.56f),P(111.32f,241.06f)};
        static readonly Vector3[] EastRail={
            P(8.31f,29.59f),P(13.50f,62.30f),P(18.35f,89.50f),P(27.42f,116.70f),P(36.81f,138.07f),P(47.81f,157.17f),
            P(61.74f,177.24f),P(72.33f,189.10f),P(77.93f,195.38f),P(97.69f,212.87f),P(119.63f,230.41f)};
        static Vector3 RailPoint(Vector3[] path,float t){
            float length=0;
            for(int j=1;j<path.Length;j++)length+=(path[j]-path[j-1]).magnitude;
            float remain=length*Mathf.Clamp01(t);
            for(int j=1;j<path.Length;j++){
                float run=(path[j]-path[j-1]).magnitude;
                if(remain<=run)return Vector3.Lerp(path[j-1],path[j],remain/run);
                remain-=run;
            }
            return path[path.Length-1];
        }
        public static Vector3 RailCentre(float t)=>(RailPoint(WestRail,t)+RailPoint(EastRail,t))*.5f;
        void Corridor(float rise,float depth){
            // Butt joints at the pad and HIF. No duplicated slabs in the bay.
            int count=far?16:64;
            Vector3 PointOn(Vector3[] path,float t)=>RailPoint(path,t)+U*(.219f+t*(rise-.046f));
            for(int i=0;i<count;i++){
                float t=i/(float)count,u=(i+1f)/count;
                var w=PointOn(WestRail,t);var a=PointOn(WestRail,u);
                var e=PointOn(EastRail,t);var b=PointOn(EastRail,u);
                var ax=(e-w).normalized;var bx=(b-a).normalized;
                var left=w-ax*1.72f;var leftEnd=a-bx*1.72f;
                var right=e+ax*1.72f;var rightEnd=b+bx*1.72f;
                Cap(left,leftEnd,rightEnd,right,i%4==0?0xb3ad9f:0xb9b3a6,Concrete);
                Quad(leftEnd,left,left-U*depth,leftEnd-U*depth,Stone,Concrete);
                Quad(right,rightEnd,rightEnd-U*depth,right-U*depth,Stone,Concrete);
                void Span(Vector3 p,Vector3 q,float s){
                    Cap(p-ax*.29f+U*.024f,q-bx*.29f+U*.024f,q+bx*.29f+U*.024f,p+ax*.29f+U*.024f,Iron);
                    if(far)return;
                    Rod(p+U*.122f,q+U*.122f,.135f,Steel,6);
                    Cap(p+ax*(s*1.09f)+U*.023f,q+bx*(s*1.09f)+U*.023f,q+bx*(s*1.24f)+U*.023f,p+ax*(s*1.24f)+U*.023f,Chalk,Paint);
                    var r=Vector3.Lerp(p,q,.5f);
                    Rod(r-ax*.48f+U*.086f,r+ax*.48f+U*.086f,.082f,Oxide);
                }
                Span(w,a,-1);Span(e,b,1);
                if(!far && i%2==1){
                    var f=(leftEnd-left).normalized*.046f;
                    Cap(left+U*.014f,right+U*.014f,right+U*.014f+f,left+U*.014f+f,Oxide,Concrete);
                }
            }
        }
    }
}
