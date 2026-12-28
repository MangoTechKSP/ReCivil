using UnityEngine;

namespace ReCivil {
    internal sealed partial class Starbase {
        // Site-local east/up/north metres, rotated with the facility root.
        sealed class SiteWorks : Form {
            const int Sheet=40,Metal=41,Paint=42,Paving=43;
            const int Shell=0xdadcd9,Rim=0xbec7ca,Iron=0x323b40,Deck=0x717d80,
                      Pad=0xaaa9a4,Black=0x20282d,GlassBand=0x3d5661,Signal=0xe8ad38;
            readonly bool near;
            internal SiteWorks(bool detail):base(new Batch(),Vector3.zero){near=detail;}
            internal Batch Build(FacilityKind kind){
                switch(kind){
                    case FacilityKind.Factory:Assembly();break;
                    case FacilityKind.Farm:TankFarm();break;
                    case FacilityKind.SecondPad:SecondPad();break;
                }
                return m;
            }

            // Roll-out face is open. Side strips and a lintel surround an actual
            // interior with two crane runways, cross travel and a recessed lift.
            void Bay(float x,float z,float angle,bool high){
                origin=V(x,0,z);yaw=angle;
                float w=high?34:54,d=high?30:38,h=high?80.6f:100;
                float r=w*.5f,k=d*.5f,head=high?69:84;
                int wall=high?0x97a1a4:0xc8cdd0;
                Box(w+2,d+2,-3,.34f,Pad,Paving);
                Box(w,1,.32f,h-2.4f,wall,Sheet,0,-k+.5f);
                Box(w-2,.18f,.34f,head,Black,Paint,0,-k+1.08f);
                for(int s=-1;s<=1;s+=2){
                    Box(1.3f,d-1,.33f,h-2.4f,wall,Sheet,s*(r-.65f),.5f);
                    Box(high?5.5f:8,2.4f,.33f,head,Iron,Sheet,s*(high?r-2.66f:r-3.91f),k-1.06f);
                    Box(1.35f,1.6f,.35f,head,Deck,Metal,s*(high?r-5.4f:r-8),k);
                    Box(1.7f,d-3,head-3,head-1.2f,Signal,Paint,s*(r-2.1f),0);
                    Box(.62f,d,.35f,head-2,Iron,Paint,s*(r-1.55f),0);
                    Box(1.46f,d+1.6f,h-4.4f,h-2.5f,Iron,Metal,s*r,0);
                    if(!near)continue;
                    for(int j=0;j<=8;j++){
                        float v=-k+.64f+(d-1.28f)*j/8;
                        Box(.32f,.36f,.34f,h-4.44f,Rim,Metal,s*(r+.05f),v);
                        Box(.48f,.56f,.34f,head-2,Deck,Metal,s*(r-1.87f),v);
                        if(j<8)for(int i=0;i<4;i++){
                            float y=1+i*(head-3)/4;
                            Beam(V(s*(r-1.95f),y,v),V(s*(r-1.95f),y+(head-3)/4,v+(d-1.28f)/8),.13f,Deck,Metal,4);
                        }
                    }
                    for(int i=1;i<9;i++){
                        float y=i*head*.11f;
                        Box(.34f,d-.7f,y,y+.18f,Deck,Metal,s*r,0);
                        Box(4.2f,1.36f,y,y+.28f,Rim,Metal,s*(r-3.6f),k-3.16f);
                        Box(.47f,1.58f,y+.3f,y+.52f,0xffc87a,5,s*(r-5.42f),k-3.16f);
                    }
                    for(int j=0;j<3;j++){
                        float v=k-5.7f-j*3.1f;
                        Box(.34f,2.58f,3.4f,7,Iron,Paint,s*r,v);
                        for(int b=0;b<6;b++)Box(.46f,2.52f,3.7f+b*.52f,3.91f+b*.52f,Deck,Metal,s*r,v);
                    }
                }
                Box(w,3,head,h-4.32f,Iron,Sheet,0,k-1.42f);
                Box(w+.5f,d+.66f,h-4.3f,h-1.2f,high?GlassBand:Iron,Paint);
                Box(w+1.38f,d+1.24f,h-1.2f,h,Rim,Metal);
                Box(w-3.26f,3.2f,head-4.62f,head-2.19f,Signal,Paint,0,7);
                for(int i=0;i<=5;i++){
                    float y=2+i*(head-8)/5;
                    Box(w-3.74f,1.42f,y,y+.53f,Deck,Metal,0,-k+1.94f);
                    if(near)for(int j=-2;j<=2;j++){
                        float t=j*(w-4)/5;
                        Box(.43f,.52f,1,head,Deck,Metal,t,-k+1.34f);
                        Box(1.73f,.42f,y+.54f,y+.79f,0xffd198,5,t,-k+2.47f);
                    }
                }
                Box(5,4,head-5.4f,head-1.87f,Deck,Metal,4,7);
                if(near){
                    for(int j=-6;j<=6;j++){
                        float u=j*(w-1.2f)/12;
                        Box(.23f,.29f,h-4.35f,h-1.1f,Deck,Metal,u,k+.36f);
                        Box(.34f,.37f,head,h-4.38f,Deck,Metal,u,k+.1f);
                        if(j%3==0)Box(1.6f,d-6,h,h+.55f,Shell,Sheet,u*.86f,0);
                    }
                    for(int s=-1;s<=1;s+=2){
                        Beam(V(4+s*.84f,head-5.2f,7),V(4+s*.26f,head-13,7),.077f,Iron,Metal,6);
                        Drum(10,.19f,.14f,h,h+.72f,0xd44834,5,s*(r-.5f),k-1);
                    }
                    Box(1.44f,1.29f,head-14.5f,head-13,Signal,Paint,4,7);
                    for(int j=0;j<3;j++)Box(1.64f,.24f,head-3.7f,head-3.31f,0xffda9a,5,(j-1)*7,8.62f);
                }
                origin=Vector3.zero;yaw=0;
            }
            void Assembly(){
                Box(225,112,-4,.13f,Pad,Paving,4,17);
                Bay(-1,0,0,false);
                Bay(-88,51,-Mathf.PI*.5f,false);
                Bay(92,4,0,true);
                Box(54,16,.13f,15.8f,Rim,Sheet,-1,-27);
                // Connected lower production halls with raised roof monitors,
                // recessed loading bays and glazed corner offices.
                Box(266,317,-4,15.4f,Shell,Sheet,45,236.5f);
                Box(267,318,15.4f,16.3f,Rim,Metal,45,236.5f);
                Box(64,27,-3,16.15f,Rim,Sheet,145,65);
                for(int j=0;j<8;j++){
                    float x=-68+j*32;
                    Loft(Rect(14,294,16.3f,x,235),Rect(9,288,18.1f,x,235),0xb5bfc2,Metal);
                    Box(8.4f,286,18.1f,18.24f,Shell,Metal,x,235);
                }
                // Tall bays face one another across the transfer apron.
                for(int j=0;j<4;j++){
                    float x=j*40-45;
                    Box(23,1.4f,0,13.3f,Black,Paint,x,77.38f);
                    Box(19.3f,1.52f,.14f,11.72f,Deck,Sheet,x,77.25f);
                    Box(26,5,12.5f,13.38f,Shell,Metal,x,75.54f);
                    if(!near)continue;
                    for(int t=-3;t<=3;t++)Box(1.8f,.34f,4,5.61f,GlassBand,Paint,x+t*2.36f,76.43f);
                    for(int i=0;i<17;i++)Box(19.3f,.18f,.5f+i*.65f,.59f+i*.65f,Iron,Metal,x,76.46f);
                }
                if(!near)return;
                for(int k=0;k<5;k++){
                    float h=1.6f+k*2.85f;
                    Box(61,.27f,h,h+1.62f,GlassBand,Paint,145,51.44f);
                    Box(61,.78f,h+1.63f,h+1.93f,Shell,Metal,145,51.24f);
                }
                for(int j=0;j<16;j++)Box(.25f,.53f,1,16,Shell,Metal,115+j*4,51.26f);
                for(int j=0;j<7;j++){
                    float x=-52+32*j;
                    for(int i=0;i<6;i++){
                        float z=104+i*53;
                        Box(6,14,16.31f,17.63f,Deck,Metal,x,z);
                        for(int s=-1;s<=1;s+=2)Drum(16,2.18f,1.96f,17.63f,18.02f,Iron,Metal,x,z+s*3.41f);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<=24;i++)Box(.8f,.52f,0,15.4f,Steel,Metal,45+s*133,80+i*13);
                    Box(.87f,285,10.76f,12.6f,GlassBand,Paint,45+s*133,243);
                    for(int j=0;j<3;j++)Box(.17f,51,.13f,.16f,Signal,Paint,-1+s*(6+j*4),46);
                }
            }

            // A round-ended horizontal pressure vessel. The latitude rings
            // close with triangle fans at the poles, without flat end plugs.
            void Bullet(float x,float z,float length,float r,int paint){
                int n=near?24:10,steps=near?5:2;
                float h=r+1.32f,l=length*.5f-r*.61f;
                Vector3 P(float angle,float v,float radius)=>V(x+radius*Mathf.Cos(angle),h+radius*Mathf.Sin(angle),z+v);
                for(int i=0;i<n;i++){
                    float a=i*2*Mathf.PI/n,b=(i+1)*2*Mathf.PI/n;
                    Quad(P(a,-l,r),P(b,-l,r),P(b,l,r),P(a,l,r),paint,Paint);
                    for(int s=-1;s<=1;s+=2){
                        float lo=s*l,rr=r;
                        for(int j=1;j<=steps;j++){
                            float t=j*Mathf.PI*.5f/steps;
                            float hi=s*(l+r*.61f*Mathf.Sin(t)),next=r*Mathf.Cos(t);
                            var u=P(s>0?a:b,lo,rr);var v=P(s>0?b:a,lo,rr);
                            if(j==steps)m.Tri(World(u),World(v),World(V(x,h,z+hi)),paint,Paint);
                            else Quad(u,v,P(s>0?b:a,hi,next),P(s>0?a:b,hi,next),paint,Paint);
                            lo=hi;rr=next;
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    Box(2*r,2.34f,0,.55f,Pad,Paving,x,z+l*s*.68f);
                    Loft(Rect(r*1.62f,1.56f,.55f,x,z+l*s*.68f),Rect(r*1.85f,1.56f,h-r*.45f,x,z+l*s*.68f),Deck,Metal);
                    if(!near)continue;
                    float edge=z+s*length*.5f;
                    Beam(V(x,h,edge-s*.1f),V(x,h,edge+s*1.3f),.32f,Deck,Metal,12);
                    Beam(V(x,h,edge+s*1.3f),V(x,1.1f,edge+s*1.3f),.23f,Steel,Metal,10);
                    for(int j=0;j<2;j++){
                        float q=z+l*s*(.36f+.32f*j);
                        Beam(V(x,h,q-.07f),V(x,h,q+.07f),r+.052f,Rim,Metal,n);
                    }
                }
                Drum(near?14:6,.56f,.54f,h+r-.12f,h+r+.32f,Steel,Metal,x,z);
            }
            void TankFarm(){
                Box(209,71,-4,.25f,Pad,Paving);
                for(int j=0;j<13;j++)Bullet(-94+j*10,2,j<8?48:44,j<8?3.55f:2.84f,j%3==0?Rim:Shell);
                for(int j=0;j<6;j++){
                    float x=47+(j%3)*17,z=6+17*(j/3);
                    int n=near?32:12;
                    float h=j%3==0?22:26;
                    Drum(n,6.9f,6.9f,.24f,.78f,Deck,Paving,x,z);
                    Drum(n,6.3f,6.3f,.78f,h,Shell,Paint,x,z);
                    for(int i=0;i<4;i++){
                        float a=i*Mathf.PI/8,b=(i+1)*Mathf.PI/8;
                        Loft(Ring(n,6.3f*Mathf.Cos(a),h+2.4f*Mathf.Sin(a),0,1,x,z),
                            Ring(n,Mathf.Max(.6f,6.3f*Mathf.Cos(b)),h+2.4f*Mathf.Sin(b),0,1,x,z),Rim,Paint,i==3);
                    }
                    if(!near)continue;
                    for(int i=1;i<=4;i++)Drum(n,6.36f,6.36f,i*h/5,i*h/5+.12f,Rim,Metal,x,z);
                    for(int i=-1;i<=1;i++)Beam(V(x+i*.56f,.26f,z-6.49f),V(x+i*.56f,h+.1f,z-6.49f),.15f,Deck,Metal,8);
                    Drum(12,.46f,.4f,h+2.4f,h+3.7f,Deck,Metal,x,z);
                }
                Box(207,2.45f,.23f,7.1f,Pad,Paving,0,-33);
                Box(60,16,.26f,4.85f,Deck,Sheet,69,-17);
                Loft(Rect(62,18,4.85f,69,-17),Rect(57,13,5.73f,69,-17),Rim,Metal);
                if(!near)return;
                for(int i=0;i<5;i++)
                    Beam(V(-100,.84f+i*.78f,-28),V(99,.84f+i*.78f,-28),.29f,i%2==0?Steel:Shell,Metal,10);
                for(int j=-10;j<=10;j++){
                    Box(.35f,2.61f,.25f,4.41f,Iron,Metal,9.6f*j,-28);
                    Beam(V(9.6f*j,1.4f,-31.78f),V(9.6f*j,6.95f,-30.84f),.28f,Deck,Paving,5);
                }
            }

            // Pad 2 has a shorter pair of open catch trusses, a rectangular
            // steel table over a diverter and a separate stationary QD boom.
            void SecondPad(){
                Box(71,109,-5,.24f,Pad,Paving);
                Box(22,22,.24f,4,Deck,Paving,0,-31);
                var foot=Rect(16,16,4,0,-31);
                for(int i=0;i<4;i++){
                    var p=foot[i];var q=foot[(i+1)&3];
                    Box(2,2,4,143,Iron,Metal,p.x,p.z);
                    for(int j=0;j<9;j++){
                        var a=Vector3.up*(j*15.35f);var b=a+Vector3.up*15.35f;
                        Beam(p+b,q+b,.59f,Deck,Metal,4);
                        Beam(p+a,q+b,.46f,Iron,Metal,4);
                        if(near)Beam(q+a,p+b,.37f,Deck,Metal,4);
                    }
                }
                Box(18.6f,18.6f,142,144,Deck,Metal,0,-31);
                Box(11,8,144,146,Iron,Sheet,0,-31);
                Box(3.6f,3.9f,4,143,Deck,Sheet,-4.2f,-35);
                for(int s=-1;s<=1;s+=2){
                    Box(18.9f,3,78.5f+s*4-.5f,78.5f+s*4+.5f,Iron,Metal,0,-21);
                    Box(2.8f,3,74,83,Iron,Metal,7.86f*s,-21);
                    Beam(V(7*s,75,-20),V(-7*s,82,-20),.52f,Deck,Metal,4);
                    Drum(near?20:8,1.39f,1.39f,75,82,Signal,Paint,s*6,-21);
                }
                for(int s=-1;s<=1;s+=2){
                    Beam(V(s*7,83,-21),V(s*7,144,-21),.16f,Steel,Metal,6);
                    Box(2,2,3,142,Deck,Metal,s*8,-22);
                    float y=78;
                    for(int i=0;i<2;i++){
                        var a=V(s*6+i*1.66f,y,-21);
                        var b=a+V(s*12.7f,0,27);
                        var t=Vector3.up*3.7f;
                        Beam(a,b,.39f,Iron,Metal,5);
                        Beam(a+t,b+t,.48f,Deck,Metal,5);
                        for(int j=0;j<8;j++)
                            Beam(Vector3.Lerp(a,b,j/8f)+(j%2)*t,Vector3.Lerp(a,b,(j+1)/8f)+(1-j%2)*t,.21f,Steel,Metal,4);
                    }
                    Beam(V(s*6,y+4,-21),V(s*12,y+4,-8),.53f,Deck,Metal,5);
                    for(int k=-1;k<=1;k+=2){
                        Box(4.7f,5.8f,.25f,13,Deck,Paving,s*11,k*8);
                        if(near)Beam(V(s*11,1,k*7),V(s*11,12,-k*6),.7f,Steel,Metal,8);
                    }
                    Box(6,25,12,16,Iron,Metal,s*10,0);
                    Box(14,5,12,16,Iron,Metal,0,s*10);
                    Box(2,63,.24f,3.7f,Pad,Paving,8*s,20);
                    if(near)for(int j=0;j<10;j++)Box(.32f,1.52f,11.94f,16.11f,Deck,Metal,s*13,j*2.4f-11);
                }
                Box(14,60,.24f,.34f,Black,Metal,0,21);
                Loft(Rect(13,12,.34f,0,-1),Rect(13,1.8f,7.1f,0,-6),Deck,Metal);
                Box(6.75f,6.8f,98.45f,99,Deck,Metal,9.7f,-26);
                for(int s=-1;s<=1;s+=2){
                    Beam(V(8,91,-26+s*2.5f),V(12.44f,98.81f,-26+s*2.5f),.41f,Steel,Metal,6);
                }
                Beam(V(8,91,-23),V(8,91,-39),.35f,Deck,Metal,6);
                Drum(near?24:8,1.68f,1.57f,99,108,Deck,Metal,9.7f,-26);
                Box(24,3,101.4f,102,Iron,Metal,20.4f,-26);
                for(int s=-1;s<=1;s+=2){
                    Beam(V(9,104.5f,-26+s),V(32.3f,104.5f,-26+s),.29f,Shell,Paint,8);
                    for(int j=0;j<8;j++)Beam(V(9+2.9f*j,102,-26+s),V(11.9f+2.9f*j,104.5f,-26+s),.16f,Steel,Metal,4);
                }
                if(!near)return;
                for(int j=0;j<9;j++){
                    float y=4.4f+j*15.35f;
                    Box(14,14,y,y+.4f,Steel,Metal,0,-31);
                    Box(2.2f,11,y,y+.4f,Deck,Metal,9.2f,-32);
                    Box(13,.14f,y+1.44f,y+1.56f,Signal,Paint,0,-24);
                    for(int i=-3;i<=3;i++)Box(.09f,.09f,y+.4f,y+1.55f,Signal,Paint,i*2,-24);
                }
                for(int i=0;i<5;i++)Beam(V(9.8f,3,-36+2*i),V(9.8f,138,-36+2*i),.36f,Steel,Metal,10);
            }
        }
    }
}
