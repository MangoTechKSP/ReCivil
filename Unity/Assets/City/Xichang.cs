using UnityEngine;

namespace ReCivil {
    public sealed partial class PadArt {
        // LC-2, launch configuration. The 97 m mobile enclosure is parked
        // south of the mount. The 74 m fixed tower stands beyond the other
        // end of the tracks. Only the reserved section of the rails is shown.
        const float XiPark=-51.75f,XiAxle=11.36f;
        const int XiSilver=0xc5ced3,XiPale=0xd8dddd,XiBlue=0x2676a7,XiInk=0x183d5b;
        const int XiRed=0xbd3223,XiGold=0xe9af30,XiLattice=0x899066;
        void Xichang(){
            XiMount();
            XiMobile();
            XiFixed();
            XiLightning(34.3f,26.5f);
            XiLightning(-34.3f,26.5f);
            XiLightning(-29.6f,-28.3f);
            XiSupply();
        }
        // Form.Box caps its roof only. Elevated rooms and decks need a soffit.
        void XiUnder(float w,float d,float y,float x,float z,int tint){
            var p=Rect(w,d,y,x,z);
            Quad(p[0],p[3],p[2],p[1],tint,41);
        }
        void XiMount(){
            // A steel launch table surrounds the exhaust throat. The green
            // structure and rails both stay outside the open 18 m square.
            const int green=0x38715e;
            Box(19.1f,19.1f,-.036f,.081f,0x31393c,41);
            for(int s=-1;s<=1;s+=2){
                float x=s*9.72f;
                Box(1.06f,20.3f,-.21f,.69f,IntGray,43,x);
                Box(18.36f,1.06f,-.21f,.69f,IntGray,43,0,x);
                Box(.86f,20.3f,3.28f,4.18f,green,42,x);
                Box(18.56f,.86f,3.28f,4.18f,green,42,0,x);
                Box(1.08f,20.52f,4.18f,4.36f,IntDark,41,x);
                Box(18.36f,1.08f,4.18f,4.36f,IntDark,41,0,x);
                for(int i=-2;i<=2;i++){
                    float t=i*4.48f;
                    Box(.8f,.72f,.69f,3.28f,green,41,x,t);
                    Box(.72f,.8f,.69f,3.28f,green,41,t,x);
                    if(!far){
                        Box(.86f,.87f,4.36f,4.69f,IntGray,41,x,t);
                        Box(.71f,.68f,4.69f,4.88f,XiGold,42,x,t);
                        if(i<2){
                            Beam(V(x,.73f,t),V(x,3.23f,t+4.48f),.14f,green,41,4);
                            Beam(V(t,3.23f,x),V(t+4.48f,.73f,x),.14f,green,41,4);
                        }
                    }
                }
                float track=s*XiAxle;
                Box(1.92f,77,-.036f,.14f,IntGray,43,track,-26.5f);
                for(int k=-1;k<=1;k+=2)
                    Box(.15f,77,.14f,.32f,Steel,41,track+.46f*k,-26.5f);
                Box(1.84f,.4f,.14f,.76f,XiRed,42,track,11.73f);
                Box(1.84f,.4f,.14f,.76f,XiRed,42,track,-64.72f);
                if(!far)for(int j=0;j<35;j++)
                    Box(1.68f,.18f,.14f,.19f,IntDark,41,track,-63.5f+j*2.18f);
            }
            // Keep the two terrain survey rectangles contiguous.
            Box(25.4f,28.5f,-3.2f,0,Concrete,43,0,XiPark);
        }
        void XiMobile(){
            var old=origin;origin+=V(0,0,XiPark);
            for(int s=-1;s<=1;s+=2){
                float x=XiAxle*s;
                Box(2.04f,22.84f,1.18f,2.43f,IntDark,41,x);
                Box(2.03f,22.48f,2.43f,3.26f,XiRed,42,x);
                for(int k=-1;k<=1;k+=2){
                    float z=7.62f*k;
                    Box(2.06f,6.64f,.89f,1.61f,XiRed,42,x,z);
                    Box(1.83f,3.32f,3.26f,6.23f,XiRed,42,x,z);
                    if(far)Box(1.63f,6.15f,.32f,.92f,IntDark,41,x,z);
                    else for(int j=-2;j<=2;j++){
                        float axle=z+j*1.21f;
                        for(int side=-1;side<=1;side+=2){
                            float p=x+side*.46f;
                            Beam(V(p-.19f,.83f,axle),V(p+.19f,.83f,axle),.51f,IntDark,41,12);
                        }
                        Beam(V(x-.92f,.83f,axle),V(x+.92f,.83f,axle),.21f,Steel,41,7);
                    }
                }
                // Equipment sponson and paired ventilation cowls.
                Box(3.58f,22.6f,5.5f,10.85f,XiSilver,42,s*11.05f);
                XiUnder(3.58f,22.6f,5.5f,s*11.05f,0,IntGray);
                Box(3.66f,22.74f,10.85f,11.03f,XiRed,42,s*11.05f);
                for(int k=-1;k<=1;k+=2){
                    Box(1.52f,2.42f,11.03f,13.12f,XiPale,42,s*12.01f,6.6f*k);
                    Box(1.6f,3.63f,13.12f,13.56f,XiPale,42,s*12.01f,6.05f*k);
                    if(!far)for(int j=0;j<4;j++)
                        Box(.09f,1.66f,11.34f+.34f*j,11.46f+.34f*j,Steel,41,s*12.79f,6.6f*k);
                }
                if(!far)for(int j=-7;j<=7;j++){
                    float p=j*1.45f;
                    var a=V(s*12.393f,1.21f,p-.52f);var b=a+V(0,0,.64f);
                    var d=a+V(0,2.03f,1.05f);
                    Facet(a,b,b+d-a,d,V(s,0,0),0x24292b,41);
                }
                // Side jambs are clad on the outside and open on the inside.
                Box(1.46f,19.4f,10.98f,96.56f,XiSilver,42,s*10.72f);
                Box(1.42f,19.4f,5.63f,11,XiSilver,42,s*8.62f);
                Box(.74f,19.44f,5.63f,82.2f,XiInk,41,s*9.63f);
                for(int k=-1;k<=1;k+=2){
                    Box(6.62f,1.05f,5.63f,83.18f,XiPale,42,s*8.13f,k*9.18f);
                    Box(1.06f,.16f,5.75f,96.61f,XiBlue,42,s*9.8f,k*9.77f);
                    Box(.49f,.49f,11,96.96f,XiBlue,42,s*11.27f,k*9.5f);
                    Box(.63f,.18f,5.75f,82.17f,0xefe8d3,42,s*5.26f,k*9.79f);
                    if(!far){
                        Box(.16f,.29f,5.75f,82.17f,IntDark,41,s*4.86f,k*9.74f);
                        for(int j=0;j<12;j++){
                            float y=8.02f+j*6.32f;
                            Box(.52f,.41f,y,y+.97f,XiRed,42,s*4.92f,k*9.89f);
                            Box(1.06f,.19f,y,y+.48f,Steel,41,s*9.8f,k*9.79f);
                        }
                    }
                }
                // High-speed doors in their retracted position. The stowed
                // access landings leave a continuous passage through the house.
                for(int j=0;j<12;j++){
                    float y=6.1f+j*6.32f;
                    Box(4.92f,17.42f,y-.32f,y,IntGray,41,s*7.42f);
                    XiUnder(4.92f,17.42f,y-.32f,s*7.42f,0,IntDark);
                    if(!far){
                        Beam(V(s*9.39f,y,-8.53f),V(s*9.39f,y+6.32f,8.53f),.13f,Steel,41,4);
                        GuardEdge(V(s*5.06f,y,-8.36f),V(s*5.06f,y,8.36f),XiPale);
                    }
                }
                // Paired blue fenestration strips, with shaded reveals.
                for(int row=0;row<2;row++){
                    float z=-2.3f-row*3.14f;
                    Box(.11f,2.31f,11.05f,95.4f,XiBlue,42,s*11.49f,z);
                    for(int j=0;j<13;j++){
                        float y=12.24f+j*6.38f;
                        bool occupied=(j*7+row*3+(s>0?1:0))%5<2;
                        Box(.14f,2.32f,y,y+1.66f,occupied?0x546675:XiInk,occupied?5:41,s*11.53f,z);
                        if(!far){
                            Box(.12f,.103f,y,y+1.66f,Steel,41,s*11.61f,z);
                            Box(.18f,2.35f,y+1.65f,y+1.81f,XiPale,42,s*11.55f,z);
                        }
                    }
                }
                if(!far)for(int j=0;j<12;j++){
                    float y=16.46f+j*6.38f;
                    Box(.085f,19.2f,y,y+.048f,0xa1aeb5,42,s*11.451f);
                }
                for(int k=-1;k<=1;k+=2){
                    XiUnder(6.62f,1.05f,5.63f,s*8.13f,k*9.18f,IntGray);
                    for(int j=0;j<6;j++){
                        float y=10.34f+j*12.64f;
                        Box(.46f,.32f,y,y+.4f,0xdfb674,5,s*4.89f,k*9.91f);
                    }
                }
                XiInsignia(s);
            }
            Box(20.02f,19.38f,82.13f,96.61f,XiPale,42);
            XiUnder(20.02f,19.38f,82.13f,0,0,IntGray);
            Box(22.92f,19.52f,96.59f,97,XiBlue,42);
            if(!far)for(int j=-3;j<=3;j++)
                Box(.083f,19.33f,97,97.05f,Steel,41,j*3.14f);
            Box(9.65f,19.1f,81.65f,82.14f,IntDark,41);
            XiUnder(9.65f,19.1f,81.65f,0,0,IntDark);
            for(int k=-1;k<=1;k+=2){
                // Red cantilever hoist beams and the diagonal stays above them.
                float edge=k*17.72f;
                Box(11.8f,.63f,83.16f,84.43f,XiRed,42,0,edge);
                for(int s=-1;s<=1;s+=2){
                    float x=s*5.57f;
                    Box(.62f,8.28f,82.95f,83.27f,XiRed,42,x,k*13.86f);
                    Box(.62f,8.28f,84.19f,84.49f,XiRed,42,x,k*13.86f);
                    Beam(V(x,94.58f,9.58f*k),V(x,84.31f,edge),.21f,XiRed,42,5);
                    if(!far){
                        for(int j=0;j<7;j++){
                            var p=V(x,83.18f+(j%2)*1.14f,k*(9.81f+1.12f*j));
                            Beam(p,p+V(0,j%2==0?1.14f:-1.14f,1.12f*k),.09f,XiRed,42,4);
                        }
                        GuardEdge(V(x,84.5f,9.84f*k),V(x,84.5f,edge),XiPale);
                        Box(.57f,.57f,84.49f,84.94f,0xf28741,5,x,edge);
                        Box(.8f,.5f,93.7f,95.17f,XiRed,42,x,k*9.76f);
                    }
                }
                if(k==1 && !far)for(int j=0;j<6;j++)
                    Box(.36f,18.8f,81.22f,81.72f,XiInk,41,-4.48f+j*1.79f);
            }
            origin=old;
        }

        void XiFixed(){
            const float front=16.65f,back=27.85f;
            const int frame=0x97a3aa,blue=0x385e7d;
            Box(15.36f,13.9f,-2.91f,.62f,Concrete,43,0,22.25f);
            for(int side=-1;side<=1;side+=2){
                float x=6.26f*side;
                foreach(float z in new[]{front,back}){
                    Box(1.34f,1.34f,.62f,3.92f,IntGray,43,x,z);
                    Box(.78f,.78f,3.92f,72.8f,frame,41,x,z);
                    Beam(V(x,3.92f,z),V(1.1f*side,11.3f,z),.42f,blue,42,4);
                    Beam(V(x,3.92f,z),V(x,11.3f,22.25f),.4f,blue,42,4);
                }
                // Pivot columns beside the working platforms.
                Drum(far?6:12,.46f,.46f,.6f,68.15f,XiRed,42,x,15.73f);
                for(int i=0;i<(far?1:4);i++){
                    float q=side*(5.02f-.63f*i);
                    Drum(far?5:7,.24f,.24f,.62f,71.16f,i==1?XiGold:Steel,41,q,27.15f);
                    if(!far)Beam(V(q,71.01f,27.15f),V(q,71.01f,25.41f),.235f,Steel,41,7);
                }
                for(int j=0;j<9;j++){
                    float y=11.1f+j*6.64f,z=(j&1)==0?front:back;
                    float end=(j&1)==0?back:front;
                    Beam(V(x,y,z),V(x,y+6.64f,end),.23f,frame,41,4);
                    if(!far){
                        Beam(V(x,y,end),V(x,y+6.64f,z),.135f,frame,41,4);
                        // A folded stair on the open side, paired with the lift.
                        if(side<0){
                            var p=V(x-1.1f,y,z);var q=V(x-1.1f,y+6.64f,end);
                            Beam(p,q,.57f,IntGray,41,4);
                            Beam(p+V(-.61f,1,0),q+V(-.61f,1,0),.057f,XiPale,41,4);
                            for(int t=0;t<15;t++){
                                var tread=Vector3.Lerp(p,q,(t+.5f)/15);
                                Box(1.47f,.78f,tread.y+.17f,tread.y+.29f,XiSilver,41,tread.x,tread.z);
                            }
                        }
                    }
                    if(j==0 || j==4 || j==6 || j==8)
                        XiSlew(side,y+.15f,side==1?10.12f:8.76f,true);
                    else if((j&1)==(side+1)/2)
                        XiSlew(side,y+.15f,7.7f,false);
                }
            }
            Box(3.7f,4.58f,.62f,72.34f,0xb9c5cb,42,3.59f,24.28f);
            for(int j=0;j<=9;j++){
                float y=11.1f+j*6.64f;
                Box(13.8f,12.14f,y-.51f,y,frame,41,0,22.25f);
                XiUnder(13.8f,12.14f,y-.51f,0,22.25f,0x66717a);
                Box(14.06f,.45f,y-.58f,y+.04f,blue,42,0,16.22f);
                if(!far){
                    Box(1.99f,4.27f,y-.35f,y,IntGray,41,-7.3f,(j&1)==0?17.32f:27.08f);
                    GuardEdge(V(-5.54f,y,16.27f),V(5.54f,y,16.27f),XiPale);
                    GuardEdge(V(-5.98f,y,28.13f),V(6.01f,y,28.13f),XiPale);
                    Box(1.91f,.22f,y,y+2.16f,IntDark,41,3.55f,21.94f);
                    if(j%3==0)Box(1.1f,.22f,y+2.32f,y+2.51f,0xffdfa8,5,3.55f,21.93f);
                }
                if(j==9)break;
                for(int k=-1;k<=1;k+=2){
                    float z=k<0?front:back;
                    var p=V(-6.26f,y,z);var q=V(6.26f,y,z);
                    var apex=V(0,y+6.64f,z);
                    Beam(p,apex,.19f,frame,41,4);Beam(q,apex,.19f,frame,41,4);
                    if(!far){
                        Beam(p+Vector3.up*6.64f,V(0,y,z),.128f,frame,41,4);
                        Beam(q+Vector3.up*6.64f,V(0,y,z),.128f,frame,41,4);
                    }
                }
            }
            Box(4.3f,5.59f,70.77f,73.53f,XiPale,42,-3.12f,22.63f);
            Box(4.09f,.15f,71.61f,72.84f,XiInk,41,-3.12f,19.8f);
            Box(14.32f,12.26f,73.53f,74,XiSilver,42,0,22.25f);
            XiUnder(14.32f,12.26f,73.53f,0,22.25f,IntGray);
            for(int s=-1;s<=1;s+=2){
                Box(.79f,.79f,72.8f,73.6f,frame,41,6.26f*s,front);
                Box(.79f,.79f,72.8f,73.6f,frame,41,6.26f*s,back);
                Drum(6,.17f,.17f,74,74.46f,0xff4134,5,6.26f*s,back);
            }
        }
        void XiSlew(int side,float y,float length,bool large){
            // Pivot and diagonal ties remain attached with each arm swung
            // outboard. No working platform overhangs the launch corridor.
            float start=6.26f*side,end=start+length*side,x=(start+end)*.5f;
            int beam=large?XiSilver:XiGold;
            Drum(far?6:12,.71f,.71f,y-.84f,y+1.12f,XiRed,42,start,15.73f);
            Box(length,large?3.6f:2.09f,y-.25f,y+.08f,beam,41,x,14.71f);
            XiUnder(length,large?3.6f:2.09f,y-.25f,x,14.71f,IntGray);
            Box(.38f,.51f,y+.99f,y+1.25f,large?0xf9d68c:0xafb9c2,5,end,13.05f+(large?0:.75f));
            Beam(V(start,y-2.45f,15.75f),V(end-side*.59f,y-.24f,14.71f),.22f,IntGray,41,4);
            for(int k=-1;k<=1;k+=2){
                float z=14.71f+(large?1.71f:.94f)*k;
                Box(length,.16f,y+.97f,y+1.12f,XiGold,42,x,z);
                int bays=far?3:6;
                for(int j=0;j<=bays;j++){
                    float a=start+(end-start)*j/bays;
                    Box(.12f,.13f,y+.07f,y+1.02f,XiGold,42,a,z);
                    if(!far && j<bays){
                        var p=V(a,y+.12f+.84f*(j%2),z);
                        Beam(p,p+V((end-start)/bays,(j%2==0?.84f:-.84f),0),.079f,beam,41,4);
                    }
                }
            }
            if(far)return;
            Box(.22f,large?3.58f:2.1f,y-.38f,y+.05f,XiGold,42,end,14.71f);
            GuardEdge(V(end,y+.08f,large?13:13.77f),V(end,y+.08f,large?16.42f:15.65f));
            Beam(V(start,y+.31f,14.91f),V(end,y+.31f,14.91f),.17f,Steel,41,7);
            Beam(V(start,y+.31f,14.41f),V(end,y+.31f,14.41f),.115f,IntGray,41,7);
        }
        void XiLightning(float x,float z){
            Box(8.02f,8.02f,-3.7f,.85f,Concrete,43,x,z);
            int count=far?9:19;
            Vector3 Post(int j,int k){
                float t=(float)j/count,w=.34f+3.18f*(1-t)*(1-t);
                return V(x+((k&3)==0 || (k&3)==3?-w:w),.84f+163.3f*t,z+((k&3)<2?w:-w));
            }
            for(int j=0;j<count;j++){
                int colour=j<count*2/3?XiLattice:IntGray;
                for(int k=0;k<4;k++){
                    var p=Post(j,k);var q=Post(j,k+1);
                    var a=Post(j+1,k);var b=Post(j+1,k+1);
                    Beam(p,a,j<count/2?.162f:.108f,colour,41,4);
                    Beam((j&1)==0?p:q,(j&1)==0?b:a,.084f,colour,41,4);
                    if(!far || j%2==0)Beam(p,q,.098f,colour,41,4);
                    if(!far && j<7)Beam((j&1)==0?q:p,(j&1)==0?a:b,.071f,colour,41,4);
                }
            }
            for(int i=1;i<=4;i++){
                float t=.18f*i,y=.84f+163.3f*t,w=2.5f+6.36f*(1-t)*(1-t);
                Box(w,w,y-.28f,y,0x9f9b64,41,x,z);
                if(!far)GuardEdge(V(x-w*.5f,y,z+w*.5f),V(x+w*.5f,y,z+w*.5f),XiLattice);
            }
            Box(1.29f,1.29f,164.07f,164.41f,IntGray,41,x,z);
            Drum(6,.205f,.089f,164.39f,175,Steel,41,x,z);
            Drum(6,.17f,.17f,173.42f,173.95f,0xff4134,5,x,z);
        }
        void XiSupply(){
            for(int s=-1;s<=1;s+=2){
                float x=24.92f*s,z=s>0?-14.21f:13.07f;
                Box(10.52f,16.14f,-1,.31f,Concrete,43,x,z);
                Box(9.74f,15.26f,.31f,4.47f,0xd9c998,42,x,z);
                Box(10.02f,15.66f,4.44f,4.67f,XiSilver,41,x,z);
                Box(3.85f,2.91f,4.66f,5.71f,XiSilver,42,x-1.84f,z+3.29f);
                for(int k=-1;k<=1;k+=2){
                    Box(7.9f,.17f,2.06f,3.46f,XiInk,41,x,z+7.61f*k);
                    Box(8.29f,.39f,3.46f,3.57f,XiPale,42,x,z+7.77f*k);
                    if(!far)for(int j=-2;j<=2;j++)
                        Box(.17f,.21f,2.06f,3.46f,XiPale,42,x+1.44f*j,z+7.69f*k);
                }
                for(int i=-1;i<=1;i++){
                    Box(.19f,2.67f,.31f,3.35f,XiInk,41,x-s*4.84f,z+i*4.43f);
                    Box(.83f,2.81f,3.34f,3.49f,XiPale,41,x-s*5.19f,z+i*4.43f);
                    if(!far)for(int j=0;j<6;j++)
                        Box(.15f,2.64f,.74f+.36f*j,.81f+.36f*j,Steel,41,x-s*4.91f,z+i*4.43f);
                }
                if(!far){
                    // Each supply line bends separately into its own riser.
                    // The outermost run wraps both bends on the outside.
                    for(int k=0;k<3;k++){
                        var a=V((24.18f-k*.78f)*s,.82f,z+7.55f);
                        var b=V(a.x,.82f,31.71f-k*.82f);
                        var c=V((3.13f+k*.63f)*s,.82f,b.z);
                        int pipe=k==1?White:Steel;
                        Beam(a,b,.225f,pipe,41,7);
                        Beam(b,c,.22f,pipe,41,7);
                        Beam(c,V(c.x,.82f,27.15f),.22f,pipe,41,7);
                        Drum(8,.24f,.24f,.59f,1.05f,pipe,41,b.x,b.z);
                        Drum(8,.24f,.24f,.59f,1.05f,pipe,41,c.x,c.z);
                    }
                    int supports=Mathf.CeilToInt((22.49f-z)/5.5f);
                    for(int j=0;j<supports;j++)Box(2.49f,.36f,-.05f,.632f,IntGray,43,
                        23.4f*s,Mathf.Lerp(z+7.58f,30.07f,(j+.5f)/supports));
                    for(int j=0;j<4;j++)Box(.36f,2.58f,-.05f,.632f,IntGray,43,
                        (6.63f+4.73f*j)*s,30.89f);
                }
            }
        }

        void XiInsignia(int s){
            // The east face carries the centre's Chinese name, the opposite
            // face the four-letter abbreviation. Strokes are original geometry.
            Vector3 On(float y,float z,float depth)=>V(s*(11.45f+depth),y,4.35f+s*z);
            void Disc(float r,float depth,int colour){
                int edges=far?12:30;
                var o=On(88.32f,0,depth);
                for(int j=0;j<edges;j++){
                    float a=2*Mathf.PI*j/edges,b=2*Mathf.PI*(j+1)/edges;
                    var p=On(88.32f+r*Mathf.Sin(a),r*Mathf.Cos(a),depth);
                    var q=On(88.32f+r*Mathf.Sin(b),r*Mathf.Cos(b),depth);
                    m.Tri(World(o),World(q),World(p),colour,42);
                }
            }
            Disc(2.72f,.123f,XiPale);Disc(2.19f,.159f,XiInk);
            for(int t=-1;t<=1;t+=2){
                var tip=On(90.7f,0,.21f);
                var side=On(86.5f,1.45f*t,.21f);var low=On(87.16f,.17f*t,.21f);
                m.Tri(World(tip),World(t==1?side:low),World(t==1?low:side),White,42);
            }
            float height=80.73f,step=s>0?.39f:.48f;
            void Stroke(params int[] knots){
                Vector3 P(int key)=>On(height+(4.5f-key%10)*step,(key/10-4.5f)*step,.172f);
                for(int i=1;i<knots.Length;i++){
                    var p=P(knots[i-1]);var q=P(knots[i]);var d=q-p;
                    var n=V(0,d.z,-d.y).normalized*(s>0?.15f:.247f);
                    var extra=d.normalized*.085f;
                    Facet(p-extra+n,q+extra+n,q+extra-n,p-extra-n,Vector3.right*s,XiRed,42);
                }
            }
            if(s<0){
                Stroke(0,99);Stroke(90,9);height-=5.76f;
                Stroke(90,0,4,94,99,9);height-=5.76f;
                Stroke(0,9,99);height-=5.76f;
                Stroke(90,0,9,99);
                return;
            }
            // West, bright, guard, star, launch, shoot, middle, heart.
            Stroke(0,90);Stroke(2,92,99,9,2);Stroke(30,35,17);Stroke(60,66,86);
            height-=6.04f;
            Stroke(20,70,73,23,20);Stroke(21,71);Stroke(15,85,89,19,15);Stroke(17,87);
            height-=6.04f;
            Stroke(1,91,95,75);Stroke(31,39);Stroke(9,99);
            height-=6.04f;
            Stroke(20,70,73,23,20);Stroke(21,71);Stroke(15,85);Stroke(24,6);
            Stroke(54,59);Stroke(17,87);Stroke(9,99);
            height-=6.04f;
            Stroke(11,3,93);Stroke(50,35,9);Stroke(35,85,68,39);Stroke(46,79,99);Stroke(70,81);
            height-=6.04f;
            Stroke(30,12,16);Stroke(12,42,48,39);Stroke(14,44);Stroke(6,56,9);
            Stroke(52,92);Stroke(80,89,79);Stroke(54,66);
            height-=6.04f;
            Stroke(2,92,97,7,2);Stroke(50,59);
            height-=6.04f;
            Stroke(15,8);Stroke(33,38,49,79,87);Stroke(40,62);Stroke(74,97);
        }
    }
}
