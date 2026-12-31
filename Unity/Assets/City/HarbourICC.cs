using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // International Commerce Centre, West Kowloon. Dimensions in metres.
        // Each elevation is one shingled curtain plus a recessed corner.
        sealed class HarbourICC:Form {
            const int Silver=0xb3c0c6,SteelEdge=0x8597a4,Blue=0x5c839b,Return=0x294954,
                      Seal=0x243748,Ink=0x26333f,Stone=0xc4c5bf,Warm=0xffdda4;
            const float Spring=57,Head=472.8f;
            const int Rows=99;
            readonly bool near;
            readonly Batch clear;
            readonly float datum;
            static readonly Vector3 Up=Vector3.up;
            public HarbourICC(Batch b,Vector3 at,float angle,Batch panes,bool far):base(b,at,angle){
                clear=panes;near=!far;datum=angle;
            }
            // The wings narrow slightly through the upper hotel floors while
            // the outer edges open out at the concourse. Keep a deep notch
            // between the return glass of adjacent elevations.
            static float Half(float y)=>23.44f-.83f*Mathf.Clamp01((y-Spring)/(Head-Spring));
            static float FaceZ(float y)=>32.55f-.47f*Mathf.Clamp01((y-Spring)/(Head-Spring));
            static Vector3 Around(Vector3 p)=>V(p.z,p.y,-p.x);
            Vector3 Recess(float y,int k){
                float x=Half(y),z=FaceZ(y);
                float neck=Mathf.Lerp(21.1f,22.4f,Mathf.Clamp01(y/Head));
                switch(k){
                    case 0:return V(x,y,z);
                    case 1:return V(x-.34f,y,z-1.48f);
                    case 2:return V(neck,y,z-3.18f);
                    case 3:return V(neck,y,neck);
                    default:return Around(V(-Recess(y,6-k).x,y,Recess(y,6-k).z));
                }
            }
            void Pane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,bool reverse=false){
                if(reverse){var p=a;a=b;b=p;p=c;c=d;d=p;}
                if(near && clear!=null)clear.Face(World(a),World(b),World(c),World(d),col,18);
                else Quad(a,b,c,d,col,18);
            }
            void Light(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,byte power){
                Quad(a,b,c,d,col,5);
                for(int j=m.V.Count-4;j<m.V.Count;j++)m.SetLamp(j,power);
            }
            void GlassWall(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int style,int module,int width,int row,int count){
                m.Face(World(a),World(b),World(c),World(d),tint,style,width*1.65f,count*3.9f,row*3.9f,module*1.65f);
            }
            // Index physical courses rather than advertised floor numbers.
            // Plant bands interrupt the glass. The distant model never joins
            // two occupied bands across mechanical floors or a hotel boundary.
            static int Zone(int i){
                if(i==10 || i==11 || i==34 || i==35 || i==58 || i==59 || i==80 || i==84 || i>=97)return 40;
                if(i>=81 && i<84)return 47;
                return i>=85?4:3;
            }
            void Shaft(int side){
                const float pitch=(Head-Spring)/Rows;
                int module=side*44,nextCorner=0;
                for(int row=0;row<Rows;row++){
                    int style=Zone(row);
                    float y=Spring+pitch*row,h=Spring+pitch*(row+1);
                    float x=Half(y),u=Half(h),z=FaceZ(y),v=FaceZ(h);
                    bool plant=style==40;
                    int colour=plant?0x46596a:style==47?0x416a84:style==4?0x486f88:0x52768d;
                    // A metal sill projects below the vision panel. The
                    // inclined spandrel has its own sky normal and shadow gap.
                    // Match every vision panel at both distances. A far sill
                    // bridges to the following row in one opaque quad.
                    float low=y+.30f,high=h-1.01f;
                    var a=V(-x,low,z+(near?.11f:0));var b=V(x,low,a.z);
                    var c=V(u,high,v);var d=V(-u,high,v);
                    if(plant)Quad(a,b,c,d,colour,40);
                    else GlassWall(a,b,c,d,colour,style,module,28,row+10,1);
                    var roof=V(u,h+(!near && row+1<Rows?.30f:0),near?v+.37f:v);
                    var left=V(-u,roof.y,roof.z);
                    Quad(d,c,roof,left,plant?Ink:0x49657c,near?18:41);
                    if(near){
                        var ll=V(-x,y,z+.37f);var rr=V(x,y,z+.37f);
                        // End the projecting stack against the cladding
                        // above and the top curve of the atrium below.
                        if(row==0)Quad(V(-x,y,z),V(x,y,z),rr,ll,Seal,41);
                        if(row+1==Rows)Quad(left,roof,V(u,h,v),V(-u,h,v),SteelEdge,41);
                        Quad(ll,rr,rr+Up*.115f,ll+Up*.115f,Silver,41);
                        Quad(ll+Up*.115f,rr+Up*.115f,b,a,Seal,41);
                        for(int j=1;j<28;j++){
                            float t=j/28f;
                            var p=Vector3.Lerp(a,b,t);var q=Vector3.Lerp(d,c,t);
                            var fin=V(.026f,0,0);
                            p.z+=.026f;q.z+=.026f;
                            Quad(p-fin,p+fin,q+fin,q-fin,j%7==0?SteelEdge:Seal,41);
                        }
                        for(int sign=-1;sign<=1;sign+=2){
                            var bot=V(x*sign,y,z+.39f);var top=V(u*sign,h,v+.39f);
                            var band=V(sign*.127f,0,0);
                            Quad(bot-band,bot,top,top-band,Silver,41);
                            Quad(bot,bot-Vector3.forward*.46f,top-Vector3.forward*.46f,top,SteelEdge,41);
                        }
                    }
                    else if(row==0)Quad(V(-x,y,z),V(x,y,z),b,a,Seal,41);
                    if(row==nextCorner){
                        int count=1;
                        if(!near)while(count<6 && row+count<Rows && Zone(row+count)==style)count++;
                        nextCorner+=count;
                        Corner(y,Spring+pitch*nextCorner,row+10,count,module,plant,style);
                    }
                }
            }
            void Corner(float y,float h,int row,int n,int module,bool plant,int style){
                float hi=h-(near?.37f:.21f);
                for(int k=y<Spring?1:0;k<(y<Spring?5:6);k++){
                    var a=Recess(y,k);var b=Recess(y,k+1);
                    var c=Recess(hi,k+1);var d=Recess(hi,k);
                    if(plant)Quad(a,b,c,d,Seal,40);
                    else if(k==2 || k==3)
                        GlassWall(a,b,c,d,Return,style==47?47:4,module+29+(k-2)*5,5,row,n);
                    else Quad(a,b,c,d,k==1 || k==4?0x416677:Return,18);
                    Quad(d,c,Recess(h,k+1),Recess(h,k),k==2||k==3?Seal:Ink,41);
                    if(near && (k==1 || k==5))Beam(a,Recess(h,k),.053f,SteelEdge,41,4);
                }
            }
            // The north curtain becomes the inclined roof of the station
            // atrium. Its two edges carry the steel ribs and two glass cheeks.
            // The other faces curl out over much shorter open drop-off bays.
            void Flare(int side){
                bool north=side==0;
                float end=north?49.1f:41.3f;
                float nose=north?9.2f:7.84f;
                Vector3 Rib(float t,float fraction,float projection=0){
                    float bend=t*Mathf.PI*.5f;
                    float x=Half(Spring)-(north?1.2f:3.1f)*t*t;
                    float z=FaceZ(Spring)+(end-FaceZ(Spring))*(1-Mathf.Cos(bend));
                    return V(fraction*x,nose+(Spring-nose)*(1-Mathf.Sin(bend))+projection*Mathf.Sin(bend),
                             z+projection*Mathf.Cos(bend));
                }
                // More horizontal courses at the vertical end of the curve.
                const int rows=14;
                float Phase(int i)=>Mathf.Asin((float)i/rows)*2/Mathf.PI;
                for(int k=0;k<rows;k++){
                    float t=Phase(k),next=Phase(k+1);
                    // Resolve the heel where the final arch turns horizontal.
                    if(k==rows-1)next=.886f;
                    float lift=near?.196f:0;
                    var a=Rib(next,-1,lift);var b=Rib(next,1,lift);
                    var c=Rib(t,1);var d=Rib(t,-1);
                    if(north && k>=6)Pane(a,b,c,d,Blue);
                    else if(k>=7)Quad(a,b,c,d,Blue,18);
                    else GlassWall(a,b,c,d,Blue,3,side*44,28,9-k,1);
                    if(near){
                        var e=Rib(next,-1);var f=Rib(next,1);
                        Quad(e,f,b,a,Seal,41);
                        Beam(a,b,.109f,Silver,41,5);
                        for(int j=1;j<28;j++){
                            float r=j/28f;
                            var u=Vector3.Lerp(a,b,r);var v=Vector3.Lerp(d,c,r);
                            Beam(u,v,j%7==0?.075f:.033f,SteelEdge,41,4);
                        }
                        for(int j=-1;j<=1;j+=2)Beam(Rib(next,j,lift),Rib(t,j),.146f,Silver,41,5);
                    }
                    for(int sign=-1;sign<=1;sign+=2){
                        var p=Rib(t,sign);var q=Rib(next,sign);
                        // Return all the way to the recessed jamb, including
                        // the small first bend where the roof meets the shaft.
                        var x=V(sign*(Half(Spring)-.34f),p.y,FaceZ(Spring)-1.48f);
                        var y=V(x.x,q.y,x.z);
                        if(near){
                            var edge=Rib(next,sign,lift);
                            Quad(q,edge,p+(edge-q)*.008f,p,Silver,41);
                        }
                        if(north && k>=6)Pane(y,q,p,x,0x568498,sign>0);
                        else Quad(y,q,p,x,Return,18);
                        if(near)Beam(y,q,.092f,SteelEdge,41,4);
                    }
                }
                var front=Rib(1,1);var back=Rib(1,-1);
                Pane(back,front,Rib(.886f,1),Rib(.886f,-1),Blue);
                Beam(back,front,.25f,Silver,41,6);
                for(int sign=-1;sign<=1;sign+=2){
                    var foot=Rib(1,sign);var top=Rib(.886f,sign);
                    Beam(foot,top,.19f,Silver,41,6);
                    var heel=V(sign*(Half(Spring)-.34f),foot.y,FaceZ(Spring)-1.48f);
                    var join=V(heel.x,top.y,heel.z);
                    if(north)Pane(heel,foot,top,join,Blue,sign>0);
                    else Quad(heel,foot,top,join,Blue,18);
                }
                // Re-entrant corners carry the outer walls behind the flare.
                for(int i=0;i<10;i++)Corner(10+4.7f*i,10+4.7f*(i+1),i,1,side*44,false,4);
                // The backing wall is recessed behind the transparent roof.
                // Its bright upper level follows the raised concourse.
                for(int j=0;j<6;j++){
                    float lo=9.1f+j*5.27f,hi=lo+5.27f;
                    Quad(V(-23.42f,lo,31),V(23.42f,lo,31),V(23.42f,hi,31),V(-23.42f,hi,31),0x295065,47,lo);
                }
                if(north)Atrium();else Canopy(end,nose);
            }

            void Canopy(float extent,float height){
                const float w=40.6f;
                Box(w,extent-30.7f,height-.52f,height-.08f,0xd6d8d5,41,0,(extent+30.7f)*.5f);
                // Recessed door and brass reveals sit behind the outer wind screen.
                Quad(V(-20.5f,.21f,31.54f),V(20.5f,.21f,31.54f),
                     V(20.5f,9.72f,31.54f),V(-20.5f,9.72f,31.54f),Return,47);
                for(int sign=-1;sign<=1;sign+=2){
                    Beam(V(sign*15.4f,.14f,34),V(sign*16.85f,height-.43f,37.9f),.425f,Silver,41,8);
                    Box(3.48f,3.7f,0,10.13f,0x4e5e68,41,sign*21,29.53f);
                }
                if(!near)return;
                for(int k=-6;k<=6;k++){
                    float x=k*3.17f;
                    Box(.084f,.155f,.24f,7.21f,Silver,41,x,31.65f);
                    Box(.062f,9.55f,height-.56f,height-.49f,SteelEdge,41,x,36);
                }
                for(int j=-1;j<=1;j+=2){
                    var centre=V(j*3.51f,0,33);
                    Drum(16,2.03f,2.03f,.23f,3.97f,0x457088,18,centre.x,centre.z);
                    Drum(16,2.13f,2.12f,3.97f,4.23f,Silver,41,centre.x,centre.z);
                    for(int k=0;k<10;k++){
                        float a=k*Mathf.PI*.2f;
                        Beam(centre+Polar(2.05f,.23f,a),centre+Polar(2.05f,3.98f,a),.043f,Silver,41,4);
                    }
                    var a0=V(-18,height-.535f,36+j*3.12f);
                    Light(a0,a0+V(36,0,0),a0+V(36,0,.16f),a0+V(0,0,.16f),Warm,136);
                }
            }
            void Arrivals(){
                // Two pairs of sliding doors interrupt the glazed front.
                // Lateral bays remain transparent down to the floor.
                const float z=49.08f;
                for(int i=0;i<8;i++){
                    float x=(i-4)*5.56f,u=x+5.56f;
                    if(i!=2 && i!=5){
                        Pane(V(x,.28f,z),V(u,.28f,z),V(u,9.2f,z),V(x,9.2f,z),Blue);
                        continue;
                    }
                    Pane(V(x,3.68f,z),V(u,3.68f,z),V(u,9.2f,z),V(x,9.2f,z),Blue);
                    float mid=(x+u)*.5f;
                    Box(5.67f,2.36f,3.49f,3.81f,SteelEdge,41,mid,z+.43f);
                    for(int sign=-1;sign<=1;sign+=2){
                        float p=mid+sign*2.75f;
                        Box(.22f,.59f,.28f,3.59f,Silver,41,p,z+.06f);
                        var a=V(p,.31f,z+.25f);var b=V(mid+sign*.92f,.31f,z+.25f);
                        Pane(a,b,b+Up*3.18f,a+Up*3.18f,Blue,sign>0);
                        Beam(b,b+Up*3.18f,.065f,Silver,41,4);
                        Beam(a+Up*1.14f,b+Up*1.14f,.034f,SteelEdge,41,4);
                    }
                    Box(5.51f,.85f,-.38f,.28f,Stone,41,mid,49.925f);
                    if(near)Light(V(x,3.55f,z+1.63f),V(u,3.55f,z+1.63f),V(u,3.66f,z+1.63f),V(x,3.66f,z+1.63f),Warm,134);
                }
                if(!near)return;
                // Stone inlays lead from the two thresholds towards the lifts.
                for(int j=-3;j<=3;j++){
                    Box(.105f,16.95f,.285f,.299f,0x6e7371,41,j*5.56f,40.48f);
                    float x=j*6.1f;
                    Light(V(x-2.1f,4.63f,32.45f),V(x+2.1f,4.63f,32.45f),
                          V(x+2.1f,4.75f,32.45f),V(x-2.1f,4.75f,32.45f),Warm,151);
                }
                for(int i=-4;i<=4;i++){
                    float x=i*4.87f;
                    if(i==-1 || i==1)continue;
                    Box(.15f,1.13f,5.67f,6.91f,Silver,41,x,34.13f);
                }
                for(int sign=-1;sign<=1;sign+=2){
                    float x=sign*14.17f;
                    Box(6.32f,1.73f,.3f,.47f,Ink,41,x,42.37f);
                    for(int j=0;j<5;j++){
                        Box(6.37f,.19f,.5f,.73f,0xb48c5f,42,x,41.73f+j*.31f);
                    }
                    for(int j=-1;j<=1;j+=2){
                        float p=x+2.31f*j;
                        Drum(12,1.16f,1.43f,.31f,1.28f,0x82765a,41,p,37.72f);
                        Drum(12,1.22f,1.02f,1.28f,1.49f,0x3d5a3e,42,p,37.72f);
                        for(int v=0;v<11;v++){
                            float az=v*2.3999f;var c=V(p,1.43f,37.72f);
                            var tip=c+Polar(.72f+.33f*Mathf.Sin(v*5),.54f+.41f*Mathf.Cos(v*4),az);
                            var offset=Polar(.19f,.01f,az+Mathf.PI*.5f);
                            var centre=Vector3.Lerp(c,tip,.56f)+Up*.19f;
                            Quad(c,centre-offset,tip,centre+offset,v%3==0?0x526c43:0x334e3b,42);
                        }
                    }
                }
            }
            void ServiceWalk(int side){
                // Access to the mechanical deck. Keep the route continuous
                // around the lift overrun and between the mechanical screens.
                float sign=(side&1)==0?1:-1;
                Box(11.1f,.18f,475.03f,475.141f,Seal,41,0,14.25f);
                if(side==0 || side==3){
                    Box(2.23f,.27f,475.03f,477.56f,SteelEdge,41,-4.17f,10.71f);
                    Box(1.92f,.19f,475.13f,477.39f,Ink,41,-4.17f,10.86f);
                    Box(2.65f,1.65f,477.52f,477.7f,Silver,41,-4.17f,11.46f);
                }
                for(int k=-3;k<=3;k++){
                    float x=k*2.24f;
                    Beam(V(x,481.37f,10.44f),V(x,482.48f,10.44f),.042f,Silver,41,5);
                }
                for(int k=0;k<2;k++){
                    float h=481.94f+.54f*k;
                    Beam(V(-6.82f,h,10.44f),V(6.82f,h,10.44f),.043f,Silver,41,5);
                }
                for(int k=0;k<3;k++){
                    float z=16.1f+k*.45f;
                    Beam(V(-15,475.45f,z),V(13.8f,475.45f,z),.123f,k==0?Silver:SteelEdge,41,8);
                    Beam(V(-15,475.45f,z),V(-15,475.03f,z),.129f,SteelEdge,41,8);
                    Beam(V(13.8f,475.45f,z),V(13.8f,475.03f,z),.129f,SteelEdge,41,8);
                }
                for(int k=0;k<4;k++){
                    float x=-12.8f+k*7.4f;
                    Box(.25f,1.83f,475,475.36f,Seal,41,x,16.53f);
                }
                // Alternating cradle bays and exhaust plenums replace a
                // repeated fan bank at the return of each maintenance deck.
                float bay=sign*16.92f;
                Box(5.11f,4.77f,473,476.31f,Return,40,bay,24.61f);
                Box(5.26f,4.91f,476.31f,476.59f,Silver,41,bay,24.61f);
                for(int j=0;j<12;j++)Box(4.53f,.185f,476.6f,476.72f,Seal,41,bay,22.59f+j*.35f);
            }
            void Atrium(){
                Box(45,18.9f,-.38f,.28f,Stone,41,0,40.05f);
                var toe=V(22.24f,.28f,49.08f);var shoulder=V(Half(Spring)-.34f,.28f,FaceZ(Spring)-1.48f);
                for(int s=-1;s<=1;s+=2){
                    var q=V(toe.x*s,.28f,toe.z);var p=V(shoulder.x*s,.28f,shoulder.z);
                    Pane(p,q,q+Up*8.92f,p+Up*8.92f,0x6492a8,s>0);
                    if(!near)continue;
                    for(int j=0;j<=5;j++){
                        var basePoint=Vector3.Lerp(p,q,j/5f);
                        Beam(basePoint,basePoint+Up*8.92f,.085f,Silver,41,5);
                    }
                    // The crossed ribs support the inclined walls of the court.
                    for(int j=0;j<4;j++){
                        var anchor=Vector3.Lerp(p,q,j*.25f);
                        Beam(anchor,anchor+V(-s*.38f,8.85f,4.2f),.31f,Stone,41,6);
                    }
                }
                Arrivals();
                Box(43.1f,3.7f,5.19f,5.71f,Stone,41,0,33);
                if(!near)return;
                for(int i=-8;i<=8;i++)Box(.079f,.154f,Math.Abs(i)==3?3.81f:.28f,9.2f,Silver,41,i*2.78f,49.11f);
                for(int i=1;i<3;i++)Box(44.49f,.135f,2.3f+2.24f*i,2.4f+2.24f*i,SteelEdge,41,0,49.13f);
                for(int i=-4;i<=4;i++){
                    var start=V(i*5.32f,9.02f,48.9f);
                    Beam(start,V(i*5.32f,9.95f,44.82f),.175f,Silver,41,5);
                    Beam(V(i*5.32f,9.95f,44.82f),V(i*5.32f,18.5f,34.64f),.175f,Silver,41,5);
                    Beam(V(i*5.32f,18.5f,34.64f),V(i*5.32f,30,31.3f),.18f,Silver,41,5);
                    if(i%2==0)Beam(V(i*5.32f,.29f,44),start,.245f,Stone,41,6);
                }
                for(int t=0;t<12;t++){
                    float z=44.9f+t*.31f;
                    Box(40,.138f,9.61f-.21f*(z-44.9f),9.77f-.21f*(z-44.9f),Silver,41,0,z);
                }
                for(int pair=-1;pair<=1;pair+=2){
                    float x=pair*5.1f;
                    for(int j=0;j<27;j++){
                        float y=.29f+j*.2f;
                        Box(2.33f,.42f,y,y+.21f,SteelEdge,41,x,45.42f-j*.395f);
                    }
                    for(int s=-1;s<=1;s+=2){
                        var a=V(x+1.21f*s,.3f,45.72f);var b=V(a.x,5.72f,34.6f);
                        Pane(a,b,b+Up*.96f,a+Up*.96f,Blue,s<0);
                        Beam(a+Up*.96f,b+Up*.96f,.088f,Ink,41,6);
                        Beam(a+Up*.71f,b+Up*.71f,.036f,0xffd187,5,4);
                    }
                }
                for(int i=-3;i<=3;i++){
                    float x=i*6.1f;
                    Box(5.91f,1.29f,.32f,4.57f,Return,47,x,31.55f);
                    Box(6,.53f,4.55f,4.82f,Seal,41,x,32.16f);
                }
            }
            void Roof(int side){
                const float eave=483.43f;
                float x=Half(Head),z=FaceZ(Head);
                var a=V(-x,Head,z);var b=V(x,Head,z);
                var c=V(x,eave,z);var d=V(-x,eave,z);
                // Two screen courses terminate at a narrow flat rim. Small
                // access bays sit behind the front screen, not in the guestrooms.
                Quad(a,b,c,d,0x4a6679,18);
                const float rim=.81f;
                float centre=z-.29f;
                Box(2*x+.28f,rim,eave,484,SteelEdge,41,0,centre);
                Box(2*x,.135f,477.7f,478.05f,Seal,41,0,z+.05f);
                Light(d+V(0,-.15f,.045f),c+V(0,-.15f,.045f),c+V(0,0,.045f),d+V(0,0,.045f),0xc3dcef,117);
                for(int k=0;k<6;k++){
                    var p=Recess(Head,k);var q=Recess(Head,k+1);
                    Quad(p,q,Recess(484,k+1),Recess(484,k),Ink,41);
                    if(near)Beam(Recess(483.79f,k),Recess(483.79f,k+1),.115f,SteelEdge,41,5);
                }
                // A small maintenance walk is sheltered behind each panel.
                Box(42.08f,10.84f,471.56f,473,SteelEdge,41,0,26.48f);
                // Half of each red housing beds into the outer face of the steel rim.
                // The matching lens clears the screen, including on the distant mesh.
                float seat=centre+rim*.5f;
                m.ObstructionHead(World(V(19.82f,484.12f,seat)));
                if(!near)return;
                for(int i=-14;i<=14;i++){
                    float f=i*x/14;
                    Box(.085f,.21f,Head,eave,SteelEdge,41,f,z+.065f);
                }
                Box(43.5f,1.21f,473,481.53f,Return,40,0,30.98f);
                for(int i=-5;i<=5;i++){
                    float u=i*4.09f;
                    Beam(V(u,473,28.6f),V(u,482.92f,31.5f),.16f,SteelEdge,41,5);
                    Beam(V(u,473,27.9f),V(u,473,30.2f),.115f,Silver,41,5);
                    if(i==-5 || i==5)continue;
                    Beam(V(u,473,27.8f),V(u,474.1f,27.8f),.052f,Silver,41,5);
                }
                for(int j=0;j<2;j++){
                    float y=473.57f+.53f*j;
                    Beam(V(-18.2f,y,27.8f),V(18.2f,y,27.8f),.048f,Silver,41,5);
                }
                for(int j=-3;j<=3;j++){
                    if(j==((side&1)==0?3:-3))continue;
                    float u=5.7f*j;
                    Box(4.82f,4.63f,473,474.16f,0x50626c,41,u,24.58f);
                    Drum(16,2.13f,2.02f,474.16f,474.37f,Ink,41,u,24.58f);
                    Drum(8,.38f,.38f,474.37f,474.72f,Silver,41,u,24.58f);
                    for(int k=0;k<7;k++){
                        var hub=V(u,474.48f,24.58f);
                        float t=k*2*Mathf.PI/7;
                        Quad(hub+Polar(.34f,0,t),hub+Polar(1.91f,0,t+.31f),
                             hub+Polar(1.94f,.07f,t+.49f),hub+Polar(.34f,.07f,t+.51f),SteelEdge,41);
                    }
                }
                Drum(8,.16f,.12f,483.51f,483.94f,0x71221d,0,19.82f,seat);
            }
            public void Build(){
                Box(42.16f,42.16f,-4.2f,474.21f,0x374854,41);
                Box(42.7f,42.7f,474.21f,475,SteelEdge,41);
                Box(19.6f,21.2f,475,480.91f,Return,40);
                Box(20.11f,21.74f,480.91f,481.37f,SteelEdge,41);
                for(int side=0;side<4;side++){
                    yaw=datum+side*Mathf.PI*.5f;
                    Shaft(side);Flare(side);Roof(side);
                    if(near)ServiceWalk(side);
                    // The lower walls are set behind the curved glazed cheek.
                    Box(41.8f,9.4f,-3.4f,53,Ink,41,0,25.4f);
                    Box(41.85f,12.16f,-2.5f,.23f,Stone,41,0,27.41f);
                    for(int s=-1;s<=1;s+=2){
                        Box(1.98f,8.3f,-1.4f,10.02f,0x425364,41,s*21.07f,25.25f);
                        if(!near)continue;
                        Box(.21f,11.5f,475,475.19f,Silver,41,s*12.21f,10.2f);
                        Box(3.85f,6.9f,475,476.28f,SteelEdge,41,s*15.86f,7.7f);
                        for(int i=0;i<13;i++)
                            Box(3.3f,.17f,476.29f,476.36f,Seal,41,s*15.86f,4.6f+i*.51f);
                    }
                }
                yaw=datum;
            }
        }
    }
}
