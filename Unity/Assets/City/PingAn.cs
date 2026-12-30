using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void PingAnTower() {
            new PingAnEnvelope(m,glass,origin,yaw,far).Build();
        }

        // The four broad curtain walls each have two folded steel piers.
        // A pinched corner bay links neighbouring pairs.
        sealed class PingAnEnvelope:Form {
            const int Alloy=0xb8c1c7, Satin=0x95a4b0, Shadow=0x35444f, Granite=0x53616c;
            const int PaleStone=0xc8c3b6, Blue=0x7090a6, Bronze=0x98816b, Warm=0xe6b982;
            const float LobbyTop=15.6f, OfficeBase=54, Lookout=540.75f, LanternBase=584.8f;
            readonly bool close;
            readonly Batch panes;

            public PingAnEnvelope(Batch target,Batch clear,Vector3 p,float angle,bool far):base(target,p,angle) {
                close=!far;
                panes=far?null:clear;
            }

            // Fitted stations in metres. W is the curtain-wall setback from the
            // axis, F the half-width between the primary columns, P their width.
            struct Station {
                public float y,w,f,p,cut;
                public Station(float height,float wall,float field,float pier,float back) {
                    y=height;w=wall;f=field;p=pier;cut=back;
                }
                public float toe=>f+p;
                public float shoulder=>w-cut;
                public float corner=>toe+(shoulder-toe)*.59f;
                public float scale=>p/5;
            }
            static readonly Station[] profile={
                new Station(0,36.7f,19.4f,6.28f,3.28f),
                new Station(LobbyTop,35.73f,18.48f,6.09f,3.15f),
                new Station(OfficeBase,33.66f,17.38f,5.68f,2.91f),
                new Station(107,32.41f,16.99f,5.41f,2.83f),
                new Station(228,31.68f,16.54f,5.24f,2.78f),
                new Station(349,30.77f,16.02f,4.93f,2.68f),
                new Station(450,29.46f,15.01f,4.56f,2.57f),
                new Station(505,27.93f,13.77f,4.22f,2.36f),
                new Station(Lookout,26.18f,12.84f,4.08f,2.12f),
                new Station(555.5f,24.5f,11.77f,3.88f,1.94f),
                new Station(569.4f,18.18f,8.66f,3.4f,1.56f),
                new Station(581.6f,11.56f,5.42f,2.78f,.91f),
                new Station(LanternBase,9.99f,4.71f,2.54f,.81f)
            };
            static Station At(float y) {
                for(int i=1;i<profile.Length;i++){
                    var a=profile[i-1];var b=profile[i];
                    if(y>b.y)continue;
                    float t=(y-a.y)/(b.y-a.y);
                    return new Station(y,Mathf.Lerp(a.w,b.w,t),Mathf.Lerp(a.f,b.f,t),
                        Mathf.Lerp(a.p,b.p,t),Mathf.Lerp(a.cut,b.cut,t));
                }
                return profile[profile.Length-1];
            }

            static Vector3 Side(int s,float x,float y,float z) {
                switch(s&3){
                    case 1:return V(z,y,-x);
                    case 2:return V(-x,y,-z);
                    case 3:return V(-z,y,x);
                    default:return V(x,y,z);
                }
            }
            static Vector3 Front(int s,Station h,float u,float depth=0) {
                return Side(s,u*h.f,h.y,h.w+depth);
            }
            static Vector3 Bevel(int s,Station h,int index) {
                if(index==0)return Side(s,h.toe,h.y,h.shoulder);
                if(index==1)return Side(s,h.corner,h.y,h.corner);
                return Side(s,h.shoulder,h.y,h.toe);
            }
            void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int style,
                       float left,float width,float floor,float rows,Batch target=null) {
                float x=style==3?1.65f:target!=null?3:2.1f;
                float y=style==3?3.9f:3.4f;
                (target??m).Face(World(a),World(b),World(c),World(d),tint,style,width*x,rows*y,floor*y,left*x);
            }
            void Strip(Vector3 a,Vector3 b,Vector3 across,int colour,int kind=41) {
                Quad(a-across,a+across,b+across,b-across,colour,kind);
            }
            void Riser(int s,Vector3 a,Vector3 b,float width,float projection,bool light) {
                var half=Side(s,width*.5f,0,0);
                var nose=Side(s,0,0,projection);
                var tip=half*.31f;
                Quad(a-half,a+nose-tip,b+nose-tip,b-half,Alloy,41);
                Quad(a+nose+tip,a+half,b+half,b+nose+tip,Satin,41);
                Strip(a+nose,b+nose,tip,light?0xc88049:Alloy,light?5:41);
            }

            // The linen-finish steel is faceted so the bright edge rotates with
            // the view. The larger dark stone shoes taper back into the piers.
            static Vector3 PierPoint(int s,Station h,int sign,int k) {
                float u,v;
                switch(k){
                    case 0:u=0;v=0;break;
                    case 1:u=.065f;v=.65f;break;
                    case 2:u=.27f;v=.88f;break;
                    case 3:u=.34f;v=.68f;break;
                    case 4:u=.61f;v=1.22f;break;
                    case 5:u=.87f;v=.72f;break;
                    case 6:u=1;v=-.06f;break;
                    default:return Side(s,sign*h.toe,h.y,h.shoulder);
                }
                return Side(s,sign*(h.f+h.p*u),h.y,h.w+v*h.scale);
            }
            void Pier(int s,int sign,Station lo,Station hi) {
                int k=0;
                while(k<7){
                    int next=close?k+1:k==0?4:k==4?6:7;
                    int i=sign>0?k:next,j=sign>0?next:k;
                    var a=PierPoint(s,lo,sign,i);var b=PierPoint(s,lo,sign,j);
                    var c=PierPoint(s,hi,sign,j);var d=PierPoint(s,hi,sign,i);
                    bool foot=hi.y<=3.2f;
                    int col=foot?Granite:k==6?Shadow:k==2 || k==5?Satin:k==3?0xd1d4d4:Alloy;
                    Quad(a,b,c,d,col,foot?42:41);
                    if(k==4 && lo.y>=OfficeBase){
                        var offset=Side(s,0,0,.043f);
                        var p=PierPoint(s,lo,sign,4)+offset;
                        var q=PierPoint(s,hi,sign,4)+offset;
                        Strip(p,q,Side(s,.067f,0,0),lo.y>=Lookout?0xc08860:0x72533b,5);
                    }
                    k=next;
                }
            }
            void Corners(int s,Station lo,Station hi,int kind,float floor,float rows,Batch clear=null) {
                for(int j=0;j<2;j++){
                    var a=Bevel(s,lo,j);var b=Bevel(s,lo,j+1);
                    var c=Bevel(s,hi,j+1);var d=Bevel(s,hi,j);
                    int tint=kind==3?0x617e90:kind==18?0x7e96a5:Shadow;
                    Panel(a,b,c,d,tint,kind,28*s+20+4*j,4,floor,rows,clear);
                    if(!close)continue;
                    var n=Side(s,.707107f,0,.707107f);
                    if(j==0)Strip(b+n*.065f,c+n*.065f,Side(s,.092f,0,-.092f),Satin);
                    if(kind==3 || clear!=null){
                        for(int k=1;k<4;k++){
                            var u=Vector3.Lerp(a,b,k*.25f)+n*.042f;
                            var v=Vector3.Lerp(d,c,k*.25f)+n*.042f;
                            Strip(u,v,Side(s,.032f,0,-.032f),Shadow);
                        }
                    }
                }
            }
            void Frame(int s,Station a,Station b,int kind,float floor,float rows,Batch clear=null) {
                Pier(s,-1,a,b);Pier(s,1,a,b);
                Corners(s,a,b,kind,floor,rows,clear);
            }

            // Nine major lites, each containing two atlas columns. The shared U
            // origin keeps the four-pane rooms continuous at panel joints.
            // Two unused addresses per elevation separate the corner suites.
            void Bank(int s,Station a,Station b,float floor,float rows,bool plant) {
                // Subdivide the distant upper taper to constrain parallax drift.
                int n=close?9:!plant && a.y>330?3:1;
                for(int j=0;j<n;j++){
                    float u=2f*j/n-1,v=2f*(j+1)/n-1;
                    var p=Front(s,a,u);var q=Front(s,a,v);
                    var r=Front(s,b,v);var t=Front(s,b,u);
                    Panel(p,q,r,t,plant?Shadow:Blue,plant?41:3,28*s+j*(18/n),18/n,floor,rows);
                    if(close && j>0)Riser(s,p,t,.68f,.67f,false);
                }
                // Each full-width blade passes behind the vertical mullions.
                if(close && plant){
                    for(int k=1;k<=8;k++){
                        var offset=Side(s,0,0,.136f);
                        var left=Vector3.Lerp(Front(s,a,-1),Front(s,b,-1),k/9f)+offset;
                        var right=Vector3.Lerp(Front(s,a,1),Front(s,b,1),k/9f)+offset;
                        Quad(left,right,right+Vector3.up*.105f,left+Vector3.up*.105f,Satin,41);
                    }
                }
                if(!close){
                    for(int j=1;j<9;j++){
                        float u=2f*j/9-1;
                        Strip(Front(s,a,u,.37f),Front(s,b,u,.37f),Side(s,.212f,0,0),Alloy);
                    }
                }
                Frame(s,a,b,plant?41:3,floor,rows);
            }
            void Shaft() {
                // Seven belt-truss storeys divide the occupied banks. Keep the
                // same 100 office rows and all service breaks at both distances.
                float y=OfficeBase;
                int floor=0;
                for(int zone=0;zone<8;zone++){
                    int rows=zone==7?9:13;
                    int first=close?(rows+1)/2:rows;
                    for(int k=0;k<rows;k+=first){
                        int run=Mathf.Min(first,rows-k);
                        var a=At(y);y+=run*4.5f;
                        var b=At(y);
                        for(int s=0;s<4;s++)Bank(s,a,b,floor,run,false);
                        floor+=run;
                    }
                    if(zone==7)break;
                    var low=At(y);y+=5.25f;
                    var high=At(y);
                    for(int s=0;s<4;s++)Bank(s,low,high,floor,1,true);
                    floor++;
                }
            }

            static Vector3[] Plinth(float y,float side,float bevel) {
                var p=new Vector3[12];
                for(int s=0;s<4;s++){
                    p[s*3]=Side(s,-bevel,y,side);
                    p[s*3+1]=Side(s,bevel,y,side);
                    p[s*3+2]=Side(s,.56f*side+.44f*bevel,y,.56f*side+.44f*bevel);
                }
                return p;
            }
            void Entrance(int s,Station a,Station b) {
                var lower=Front(s,a,-1,-3.72f);
                var upper=Front(s,b,-1,-3.72f);
                var right=Front(s,a,1,-3.72f);
                var top=Front(s,b,1,-3.72f);
                Panel(lower,right,top,upper,0x91adbb,18,0,12,0,4,panes);
                Quad(Front(s,a,-1),lower,upper,Front(s,b,-1),Satin,41);
                Quad(right,Front(s,a,1),Front(s,b,1),top,Satin,41);
                Quad(upper,top,Front(s,b,1),Front(s,b,-1),0xaaaba2,41);
                // The setback header carries a deep trapezoidal glazed awning.
                var foot=Side(s,0,0,0);
                for(int sign=-1;sign<=1;sign+=2){
                    var low=Side(s,sign*19.45f,2.63f,36.71f);
                    var elbow=Side(s,sign*14.28f,6.72f,41.72f);
                    var head=Side(s,sign*14.28f,6.72f,32.2f);
                    var brace=Side(s,sign*10.43f,15.57f,35.51f);
                    Beam(low,elbow,.84f,Alloy,41,6);
                    Beam(low,brace,.78f,Satin,41,6);
                    Beam(head,elbow,.54f,Satin,41,4);
                    if(sign<0)foot=elbow;
                    else {
                        var rear=Side(s,0,0,-9.52f);
                        Beam(foot,elbow,.65f,Alloy,41,6);
                        Quad(foot,elbow,elbow+rear,foot+rear,0x788b94,18);
                    }
                }
                for(int j=1;j<9;j++){
                    var head=Front(s,b,2f*j/9-1);
                    Riser(s,head-Vector3.up*4.54f,head,.91f,.68f,false);
                }
                float angle=-s*Mathf.PI*.5f;
                Doors(s,angle);
                if(!close)return;
                // The lobby has its own tall glazed cable grid. A separate
                // inner wall, baffles and doors remain visible through it.
                for(int k=1;k<=11;k++){
                    var p=Vector3.Lerp(lower,right,k/12f);
                    var q=Vector3.Lerp(upper,top,k/12f);
                    Beam(p,q,.068f,Shadow,41,4);
                }
                for(int k=1;k<5;k++)
                    Beam(Vector3.Lerp(lower,upper,k*.2f),Vector3.Lerp(right,top,k*.2f),.085f,Shadow,41,4);
                var core=Side(s,0,0,22.7f);
                Box(33,1.6f,.22f,16.1f,Bronze,42,core.x,core.z,angle);
                for(int k=-12;k<=12;k++){
                    var p=Side(s,k*1.24f,0,23.77f);
                    Box(.62f,.49f,.24f,14.22f,0x99866b,41,p.x,p.z,angle);
                    var q=Side(s,k*1.24f,1.88f,24.08f);
                    Strip(q,q+Vector3.up*11.8f,Side(s,.074f,0,0),k%4==0?0xe1b370:Warm,5);
                }
                for(int k=-4;k<=4;k++){
                    var p=Side(s,k*3.27f,0,36.9f);
                    Box(.24f,9.32f,6.21f,6.64f,Satin,41,p.x,p.z,angle);
                    Box(.085f,7.72f,6.12f,6.21f,0xe4c495,5,p.x,p.z,angle);
                }
            }
            void Doors(int s,float angle) {
                for(int k=-1;k<=1;k+=2){
                    var p=Side(s,k*2.21f,0,33.12f);
                    Drum(close?16:8,1.94f,1.94f,3.67f,4.03f,Shadow,41,p.x,p.z);
                    if(close){
                        Drum(16,1.86f,1.86f,.22f,.28f,Shadow,41,p.x,p.z);
                        Drum(8,.144f,.144f,.28f,3.67f,Satin,41,p.x,p.z);
                    }
                    for(int j=0;j<4;j++){
                        var q=p+Polar(1.82f,0,angle+j*Mathf.PI*.5f+.29f);
                        if(close)Beam(q+Vector3.up*.28f,q+Vector3.up*3.67f,.065f,Shadow,41,4);
                        Panel(p+Vector3.up*.28f,q+Vector3.up*.28f,q+Vector3.up*3.67f,
                            p+Vector3.up*3.67f,0x88a4b0,18,0,1,0,1,panes);
                    }
                    if(!close)continue;
                    for(int j=0;j<4;j++){
                        var q=Side(s,k*(5.53f+2.17f*j),0,33.22f);
                        Box(.15f,.28f,.22f,4.53f,Shadow,41,q.x,q.z,angle);
                    }
                }
            }
            void Retail(int s) {
                // Only the five terraces adjoining the tower fit this parcel.
                // Keep the portal approaches and neighbouring streets clear.
                const float tier=5.28f;
                float angle=-s*Mathf.PI*.5f;
                for(int k=0;k<5;k++){
                    float y=.22f+k*tier,z=44.1f-k*1.75f,half=16.72f-.45f*k;
                    var p=Side(s,0,0,(z+25)*.5f);
                    Box(2*half+.28f,z-25+.36f,y+tier-.61f,y+tier,PaleStone,42,p.x,p.z,angle);
                    var low=Side(s,-half,y,z);var high=Side(s,half,y,z);
                    var rise=Vector3.up*(tier-.61f);
                    var back=Side(s,0,0,25-z);
                    Panel(low,high,high+rise,low+rise,0x8a979d,18,0,14,k,1,panes);
                    Quad(low+back,low,low+rise,low+back+rise,Granite,42);
                    Quad(high,high+back,high+back+rise,high+rise,Granite,42);
                    if(!close)continue;
                    var inner=Side(s,0,0,-3.5f);
                    Quad(low+inner,high+inner,high+inner+rise,low+inner+rise,0x897866,42);
                    for(int j=0;j<=14;j++){
                        var basePoint=Vector3.Lerp(low,high,j/14f);
                        Beam(basePoint,basePoint+rise,.09f,Satin,41,4);
                        if(j>=14 || (j+2*k)%5==0)continue;
                        var q=basePoint+inner+Side(s,half/14,.52f,.16f);
                        Strip(q,q+Vector3.up*(tier-1.84f),Side(s,.81f,0,0),(j+k)%3==0?0x866443:0x634f3c,5);
                    }
                    for(int j=-1;j<=1;j++){
                        var q=Side(s,j*half*.62f,0,z+.12f);
                        Box(half*.48f,.12f,y+tier-.45f,y+tier-.38f,0xc59063,5,q.x,q.z,angle);
                    }
                }
            }

            void Base() {
                Loft(Plinth(-4.5f,38.18f,27.4f),Plinth(.22f,38.18f,27.4f),Granite,42);
                var a=At(.22f);var b=At(LobbyTop);
                float[] y={.22f,3.2f,LobbyTop,26.62f,38.38f,50.1f,OfficeBase};
                for(int s=0;s<4;s++){
                    bool portal=s%2==0;
                    if(portal)Entrance(s,a,b);
                    else Retail(s);
                    for(int k=1;k<y.Length;k++){
                        var low=At(y[k-1]);var high=At(y[k]);
                        Frame(s,low,high,k==1?42:k==y.Length-1?41:18,0,3);
                        if(high.y<=LobbyTop && portal)continue;
                        bool screen=high.y>=OfficeBase || low.y<26;
                        int kind=screen?39:18;
                        Panel(Front(s,low,-1),Front(s,low,1),Front(s,high,1),Front(s,high,-1),
                            screen?0x788690:0x7596a7,kind,0,18,k*3,3);
                        if(!close || low.y<LobbyTop)continue;
                        for(int j=1;j<9;j++){
                            float u=2f*j/9-1;
                            Riser(s,Front(s,low,u),Front(s,high,u),.91f,.68f,false);
                        }
                        for(int j=1;j<5;j++){
                            float t=j*.2f;
                            var d=Side(s,0,0,.105f);
                            var p=Vector3.Lerp(Front(s,low,-1),Front(s,high,-1),t)+d;
                            var q=Vector3.Lerp(Front(s,low,1),Front(s,high,1),t)+d;
                            Quad(p,q,q+Vector3.up*.16f,p+Vector3.up*.16f,Shadow,41);
                        }
                    }
                    var offset=Side(s,.32f,0,.32f);
                    // Stone-clad feet continue into the chevrons in the tall
                    // corner openings. Preserve their silhouette at a distance.
                    var lowTip=Bevel(s,At(3.2f),1)+offset;
                    var highTip=Bevel(s,At(50.1f),1)+offset;
                    for(int j=0;j<=2;j+=2){
                        var knee=Bevel(s,At(26.62f),j)+offset;
                        Beam(lowTip,knee,1.05f,Granite,42,6);
                        Beam(knee,highTip,.76f,Satin,41,6);
                        var basePoint=Bevel(s,a,j)+offset;
                        Beam(basePoint,knee,.81f,Granite,42,6);
                        if(close)Beam(knee,Bevel(s,At(OfficeBase),j)+offset,.41f,Alloy,41,6);
                    }
                }
            }

            void Cap(Station h,int colour) {
                // Close the exact outline beneath the sky lobby and on the
                // underside of the crown, including the recessed corner bays.
                var centre=World(V(0,h.y,0));
                for(int s=0;s<4;s++){
                    var p=Front(s,h,-1);
                    for(int i=0;i<17;i++){
                        int k=i<=8?i:16-i;
                        if(!close && k!=0 && k!=4 && k!=6 && k!=7 && k!=8)continue;
                        var q=i<=7?PierPoint(s,h,1,i):i==8?Bevel(s,h,1):PierPoint(s+1,h,-1,16-i);
                        m.Tri(centre,World(p),World(q),colour,42);
                        p=q;
                    }
                }
            }
            void SkyLobby() {
                var sill=At(Lookout);var top=At(555.5f);
                Cap(sill,Shadow);
                Cap(top,0x9c9b95);
                float[] floors={Lookout,544.55f,547.6f,551.85f,555.5f};
                for(int s=0;s<4;s++){
                    for(int k=1;k<floors.Length;k++){
                        var a=At(floors[k-1]);var b=At(floors[k]);
                        bool slab=k==1;
                        var clear=slab?null:panes;
                        Frame(s,a,b,slab?41:18,k,1,clear);
                        Panel(Front(s,a,-1),Front(s,a,1),Front(s,b,1),Front(s,b,-1),
                            slab?Shadow:0x98afbb,slab?41:18,0,9,k,1,clear);
                        for(int j=1;j<9;j++){
                            float u=2f*j/9-1;
                            if(close)Riser(s,Front(s,a,u),Front(s,b,u),.55f,.63f,true);
                            else if(k==1)Strip(Front(s,sill,u,.63f),Front(s,top,u,.63f),Side(s,.085f,0,0),0xb97545,5);
                        }
                        if(slab)continue;
                        var back=Side(s,0,0,.055f);
                        var p=Front(s,b,-1)+back;var q=Front(s,b,1)+back;
                        Quad(p-Vector3.up*.125f,q-Vector3.up*.125f,q,p,Satin,41);
                        // The soffit lights sit behind the glazing at street
                        // distance. Match their glow on the distant proxy.
                        var recess=Side(s,0,-.42f,panes==null?.09f:-.63f);
                        var up=Vector3.up*.18f;
                        Quad(p+recess,q+recess,q+recess+up,p+recess+up,0xc99769,5);
                        for(int j=0;j<2;j++){
                            var edge=Side(s,1,0,1)*(panes==null?.12f:-.47f)-Vector3.up*.42f;
                            var left=Bevel(s,b,j)+edge;var right=Bevel(s,b,j+1)+edge;
                            Quad(left,right,right+up,left+up,0x9e7e64,5);
                        }
                    }
                }
                if(panes==null)return;
                // Public viewing gallery. Opaque slabs and the lit lift lobby
                // remain separate from the exterior glass and its mullions.
                foreach(float y in new[]{544.55f,547.6f,551.85f}){
                    var h=At(y);
                    Loft(Plinth(y-.36f,h.w-1.1f,h.f+.32f),Plinth(y,h.w-1.1f,h.f+.32f),0xb5afa6,42);
                }
                Loft(Plinth(544.48f,11.7f,7.9f),Plinth(555.45f,11.7f,7.9f),0x7b6c5f,42);
                for(int s=0;s<4;s++){
                    float rot=-s*Mathf.PI*.5f;
                    for(int k=-6;k<=6;k++){
                        var p=Side(s,k*1.33f,544.6f,12.21f);
                        Strip(p,p+Vector3.up*10.76f,Side(s,.125f,0,0),k%3==0?0xb6875d:Warm,5);
                        var q=Side(s,k*1.73f,0,20.7f);
                        Box(.14f,5.19f,555.03f,555.22f,0xdac3a0,5,q.x,q.z,rot);
                    }
                    // Small pools of indirect light on the inside promenade
                    // keep the public floor visible through the sloped glass.
                    foreach(float y in new[]{544.55f,547.6f,551.85f}){
                        var h=At(y);
                        for(int j=0;j<9;j++){
                            float u=2f*(j+.09f)/9-1,v=2f*(j+.91f)/9-1;
                            var p=Front(s,h,u,-1.14f)+Vector3.up*.043f;
                            var q=Front(s,h,v,-1.14f)+Vector3.up*.043f;
                            var inside=Side(s,0,0,-2.42f);
                            Quad(p,q,q+inside,p+inside,j%3==1?0xb49779:0x837060,5);
                        }
                        for(int j=0;j<2;j++){
                            var shift=Side(s,-1.31f,.043f,-1.31f);
                            var p=Bevel(s,h,j)+shift;var q=Bevel(s,h,j+1)+shift;
                            var inside=Side(s,-1.31f,0,-1.31f);
                            Quad(p,q,q+inside,p+inside,0xa58a6f,5);
                        }
                    }
                    for(int k=-2;k<=2;k++){
                        var p=Side(s,k*4.1f,0,19.35f);
                        Box(3.15f,1.12f,547.61f,548.05f,Shadow,41,p.x,p.z,rot);
                        Box(3.32f,1.2f,548.05f,548.29f,Bronze,42,p.x,p.z,rot);
                    }
                    for(int k=-1;k<=1;k+=2){
                        var p=Side(s,k*13.36f,544.55f,21.78f);
                        var q=Side(s,k*10.17f,555.46f,19.36f);
                        Beam(p,q,.41f,Satin,41,6);
                    }
                    var rail=Side(s,0,0,22.1f);
                    Box(24,.15f,548.81f,548.94f,Alloy,41,rail.x,rail.z,rot);
                }
            }

            void Shoulders() {
                // Alternating pitched glass and steel folds close the shaft.
                // No office atlas or tenant lighting is used above the gallery.
                float[] rise={555.5f,558.3f,575.6f,577.16f,581.6f,LanternBase};
                for(int k=1;k<rise.Length;k++){
                    var a=At(rise[k-1]);var b=At(rise[k]);
                    for(int s=0;s<4;s++){
                        bool vent=k==3 || k==5;
                        Frame(s,a,b,vent?41:18,k,2);
                        int folds=close || k<=2?9:3;
                        for(int j=0;j<folds;j++){
                            float u=2f*j/folds-1,v=2f*(j+1)/folds-1;
                            var p=Front(s,a,u);var q=Front(s,a,v);
                            var r=Front(s,b,v);var t=Front(s,b,u);
                            var first=Front(s,a,(u+v)*.5f,k==1?0:.41f*a.scale);
                            var last=Front(s,b,(u+v)*.5f,k==rise.Length-1?0:.41f*b.scale);
                            if(k<=2){
                                // Sloping paired roof lights over the mechanical
                                // walkways. Their darker inner skin and separate
                                // fixtures break up the sky reflected in glass.
                                var back=Side(s,0,0,panes==null?0:-.42f);
                                Quad(p+back,q+back,r+back,t+back,j%3==0?0x405360:0x36434f,41);
                                if(panes!=null){
                                    Panel(p,first,last,t,0x93a8b3,18,0,1,0,3,panes);
                                    Panel(first,q,r,last,0x8b9faf,18,1,1,0,3,panes);
                                    if(k==2)Quad(t+back,r+back,r,t,Shadow,41);
                                    if(j==0)Quad(p,p+back,t+back,t,Shadow,41);
                                    if(j==folds-1)Quad(q+back,q,r,r+back,Shadow,41);
                                }
                                int lights=k==1?1:5;
                                for(int i=0;i<lights;i++){
                                    if((i*i+2*j+j*j+3*s)%7<2)continue;
                                    float h=(i+.45f)/lights;
                                    var left=Vector3.Lerp(p,t,h);var right=Vector3.Lerp(q,r,h);
                                    var q1=Vector3.Lerp(left,right,.26f)+back*.6f;
                                    var q2=Vector3.Lerp(left,right,.74f)+back*.6f;
                                    var riseLight=Side(s,0,.28f,-.14f);
                                    var edge=Side(s,0,0,.08f);
                                    Quad(q1+edge,q2+edge,q2+edge+riseLight,q1+edge+riseLight,
                                        (i+2*j)%3==0?0xdbaf7e:0x9c7052,5);
                                }
                            }else{
                                Quad(p,first,last,t,vent?0x41505b:0x516574,vent?39:18);
                                Quad(first,q,r,last,vent?0x50606a:0x566a78,vent?39:18);
                            }
                            if(j==0)continue;
                            if(close)Riser(s,p,t,k<3?.52f:.32f,k<3?.67f:.41f,k<=2);
                            else if(k<=2)Strip(p+Side(s,0,0,.61f),t+Side(s,0,0,.61f),Side(s,.086f,0,0),0xa56f45,5);
                        }
                        if(!close)continue;
                        int bars=vent?6:k==2?6:3;
                        for(int j=1;j<bars;j++){
                            var h=At(Mathf.Lerp(a.y,b.y,(float)j/bars));
                            var p=Front(s,h,-1,.39f*h.scale);
                            var q=Front(s,h,1,.39f*h.scale);
                            Quad(p,q,q+Vector3.up*.083f,p+Vector3.up*.083f,vent?Satin:Shadow,41);
                            for(int z=0;z<2;z++){
                                var offset=Side(s,.075f,0,.075f);
                                var start=Bevel(s,h,z)+offset;var end=Bevel(s,h,z+1)+offset;
                                Quad(start,end,end+Vector3.up*.12f,start+Vector3.up*.12f,Shadow,41);
                            }
                        }
                    }
                }
            }

            void Lantern() {
                // The as-built tower ends in a short glazed pyramid supported
                // on a recessed steel curb. The earlier mast was never added.
                const float sill=587.66f,crest=598.16f,bottom=8.58f,top=.69f;
                Cap(At(LanternBase),Granite);
                Loft(Rect(12.5f,12.5f,LanternBase),Rect(12.5f,12.5f,sill-.34f),Shadow,41,false);
                Box(17.7f,17.7f,sill-.34f,sill,Satin,41);
                Quad(V(-8.85f,sill-.34f,-8.85f),V(8.85f,sill-.34f,-8.85f),
                    V(8.85f,sill-.34f,8.85f),V(-8.85f,sill-.34f,8.85f),Shadow,41);
                for(int s=0;s<4;s++){
                    var knee=Side(s,7.89f,LanternBase,7.89f);
                    var hip=Side(s,8.57f,sill-.25f,8.57f);
                    Beam(knee,hip,.47f,Alloy,41,6);
                    for(int j=-1;j<=1;j++){
                        var low=Side(s,j*5.1f,LanternBase,8.95f);
                        var high=Side(s,j*5.1f,sill-.32f,8.34f);
                        Beam(low,high,.18f,Satin,41,4);
                        var edge=Side(s,1.95f,0,0);
                        var p=low+Side(s,0,.33f,-1.23f);
                        var q=p+Vector3.up*.41f;
                        Quad(p-edge,p+edge,q+edge,q-edge,0xabc1c3,5);
                        Beam(low,high+Side(s,2.61f,0,0),.086f,Alloy,41,4);
                        Beam(low,high-Side(s,2.61f,0,0),.086f,Alloy,41,4);
                    }
                    var a=Side(s,-bottom,sill,bottom);var b=Side(s,bottom,sill,bottom);
                    var c=Side(s,top,crest,top);var d=Side(s,-top,crest,top);
                    if(panes!=null)
                        Panel(a,b,c,d,0xabc1cb,18,0,1,0,4,panes);
                    // A set of frosted diffusers behind the glass softens the
                    // crown light. Parallel glazing bars terminate at the hips.
                    for(int row=0;row<6;row++){
                        float y=row/6f,t=(row+1)/6f;
                        var back=Side(s,0,0,panes==null?0:Mathf.Lerp(-.27f,-.055f,y));
                        var rim=Side(s,0,0,panes==null?0:Mathf.Lerp(-.27f,-.055f,t));
                        var p=Vector3.Lerp(a,d,y)+back;var q=Vector3.Lerp(b,c,y)+back;
                        var r=Vector3.Lerp(b,c,t)+rim;var e=Vector3.Lerp(a,d,t)+rim;
                        int light=row==0?0x486672:row==5?0x405763:row%2==0?0x829c9f:0x6e8b93;
                        // Compensate for the absent glass at long range.
                        if(panes==null)light-=(light&0xf8f8f8)>>3;
                        Quad(p,q,r,e,light,5);
                    }
                    var raise=Side(s,0,.071f,.078f);
                    Beam(a+raise,d+raise,.204f,Satin,41,4);
                    for(int j=-3;j<=3;j++){
                        float x=bottom*j*.25f,z=Mathf.Max(top,Mathf.Abs(x));
                        var p=Side(s,x,sill,bottom)+raise;
                        var q=Side(s,x,Mathf.Lerp(crest,sill,(z-top)/(bottom-top)),z)+raise;
                        Strip(p,q,Side(s,.064f,0,0),Shadow);
                    }
                    for(int j=1;j<6;j++){
                        var p=Vector3.Lerp(a,d,j/6f)+raise*.65f;
                        var q=Vector3.Lerp(b,c,j/6f)+raise*.65f;
                        Quad(p,q,q+Vector3.up*.121f,p+Vector3.up*.121f,Shadow,41);
                    }
                    m.Tri(World(d),World(c),World(V(0,599.1f,0)),Alloy,41);
                }
                Box(1.73f,1.73f,crest-.15f,crest+.13f,Satin,41);
                // Keep the original automatic seat above the centre of the lantern.
                m.ObstructionHead(World(V(0,599.1f,0))+Vector3.up*.25f,0);
            }
            void ServiceLights() {
                // Approximate side access at L59 and L97 on the 107-row shaft
                // below L115. Every 14th row is a 5.25 m plant course.
                var lower=At(OfficeBase+51*4.5f+3*.75f);
                var upper=At(OfficeBase+89*4.5f+6*.75f);
                for(int s=0;s<4;s++){
                    // The leading fold and its .043 m trim survive both LODs.
                    var standoff=Side(s,0,0,.15f);
                    m.ObstructionHead(World(PierPoint(s,lower,1,4)+standoff));
                    m.ObstructionHead(World(PierPoint(s,upper,1,4)+standoff));
                }
            }
            public void Build() {
                Base();
                Shaft();
                SkyLobby();
                Shoulders();
                Lantern();
                ServiceLights();
            }
        }
    }
}
