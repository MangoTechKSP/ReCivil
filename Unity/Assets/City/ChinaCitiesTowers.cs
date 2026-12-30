using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void SHPark(){
            const int umber=0x543f39,shade=0x392f2f,clay=0x846453;
            Box(31,58,-2,20,umber,2);
            Box(33,60,9,10,shade);
            Box(32,58,19,20.5f,clay);
            Box(30,49,20,51,umber,2,0,4);
            Box(30,32,50,60,umber,2,0,10);
            Box(25,29,60,67,shade,2,0,10);
            Box(20,22,67,73,umber,2,0,10);
            Box(14,14,73,78,shade,2,0,10);
            Box(7,8,78,83.8f,umber,2,0,10);
            Box(13,5,6,7.2f,clay,0,0,30);
            SHBays(28,29,7,1,8,1,clay);
            for(int i=-3;i<=3;i++){
                float x=i*3.8f,h=69-Mathf.Abs(i)*4;
                Box(2.21f,3,10,h,shade,2,x,28.2f);
                Box(1.2f,3,9,h+1.7f,clay,0,x,28.64f);
                if(!far)for(int j=0;j<3;j++)
                    Box(.19f,.28f,10,h+j*.64f,0xa27a61,0,x+.38f*(j-1),30.19f);
            }
            if(!far)for(int s=-1;s<=1;s+=2)for(int i=-5;i<=5;i++){
                Box(.61f,1.12f,10,51,clay,0,15*s,i*4+4);
                Box(.32f,.7f,10,52,0xab8062,0,15.3f*s,i*4+4);
            }
        }
        void SHShimao(){
            Box(129,69,-2,29,0x93837d,2);
            Box(131,70,29,31,SHStone);
            Box(102,59,31,43,SHDark,3);
            var save=origin;
            origin=World(V(-19,0,0));
            Vector3[] Plan(float h,float f=1){
                return new[]{V(-30*f,h,20*f),V(30*f,h,20*f),V(28*f,h,7*f),
                    V(8*f,h,-28*f),V(-8*f,h,-28*f),V(-28*f,h,7*f)};
            }
            Loft(Plan(43),Plan(238),SHBlue,3);
            Loft(Plan(238),Plan(263,.84f),Steel,3);
            Loft(Plan(263,.84f),Plan(278,.58f),SHDark,3);
            foreach(var p in Plan(0))Beam(p+Vector3.up*43,p+Vector3.up*238,1.08f,Pale,0,6);
            for(int s=-1;s<=1;s+=2){
                float x=s*12;
                Drum(8,1.69f,1.17f,260,312,Pale,0,x,5);
                Drum(8,1.17f,.33f,312,333,White,0,x,5);
                Drum(6,.44f,.32f,332,333,0x71221d,0,x,5);
                m.ObstructionHead(World(V(x,332.5f,5)),2);
                Beam(V(s*25,246,18),V(x,306,5),1.51f,White);
                Beam(V(s*6,249,-22),V(x,306,5),1.51f,White);
                Beam(V(0,235,20.8f),V(s*28,238,20.8f),.78f,White);
                Beam(V(0,205,20.8f),V(s*28,238,20.8f),1.3f,White);
                for(int i=0;i<5;i++)Box(1.12f,1.51f,43,235,Pale,0,s*(6+4.5f*i),20.16f);
            }
            if(!far)for(int i=0;i<48;i++){
                float h=44+i*4;
                Loft(Plan(h,1.009f),Plan(h+.42f,1.009f),i%8==0?White:Steel,0,false);
            }
            origin=save;
        }
        void SHTomorrow(){
            const float turn=.78539816f;
            Box(50,114,-2,18,SHStone,2);
            Box(51,115,18,19,Pale);
            Box(48,79,19,30,SHBlue,3);
            Box(47,47,30,134,0x77787b,2);
            Loft(Rect(47,47,134),Rect(43,43,159,0,0,turn),Steel,3);
            Box(43,43,159,241,SHBlue,3,0,0,turn);
            Loft(Rect(43,43,241,0,0,turn),Rect(15,15,263,0,0,turn),SHDark,3);
            Ball(0,265,0,5.34f,5.34f,Steel,0,far?6:12);
            float angle=yaw;
            for(int i=0;i<4;i++){
                yaw=angle+i*Mathf.PI*.5f;
                Box(3.6f,3.6f,19,135,Pale,0,22,22);
                Beam(V(22,134,22),V(0,159,30.4f),1.5f,Pale,0,6);
                Beam(V(-22,134,22),V(0,159,30.4f),1.5f,Pale,0,6);
                Box(3.2f,3.2f,159,230,Pale,0,0,30.4f,turn);
                Beam(V(0,226,30.4f),V(0,284.6f,6),1.22f,Pale,0,6);
                Beam(V(0,226,30.4f),V(0,248,5),.91f,Pale);
                if(!far)for(int j=-4;j<=4;j++){
                    Box(.61f,.86f,30,134,SHStone,0,j*4.4f,23.6f);
                    var p=Rotate(V(j*4.12f,0,21.55f),turn);
                    Box(.53f,.74f,159,241,Steel,0,p.x,p.z,turn);
                }
            }
            yaw=angle;
            if(!far)for(int j=0;j<20;j++)Box(43.52f,43.52f,160+j*4,160.38f+j*4,Steel,0,0,0,turn);
        }
        void SHPlaza(){
            int n=far?20:44;
            Drum(n,25,25,-2,253,0x60848a,3,0,0,.91f);
            Box(30,37,-2,264,0x85999a,3,-7,-3);
            Drum(n,21,21,253,263,Dark,3);
            for(int i=0;i<n;i++){
                float a=2*Mathf.PI*i/n,b=2*Mathf.PI*(i+1)/n;
                Vector3 P(float u,float h){
                    var p=Polar(25.25f,h,u);p.z*=.91f;return p;
                }
                float h1=255+19*i/(float)n,h2=255+19*(i+1)/(float)n;
                Quad(P(b,252),P(a,252),P(a,h1),P(b,h2),Steel,3);
                Beam(P(a,h1),P(b,h2),.42f,Pale);
                if(!far || i%3==0)Beam(P(a,1),P(a,h1),.32f,Pale,0,4);
            }
            Loft(Rect(13,35,260,-10,-1),Rect(7,21,288,-13,-2),0x99aead,3);
            for(int s=-1;s<=1;s+=2)Beam(V(-10,260,s*17-1),V(-13,287.6f,s*10-2),.54f,White);
            if(!far)for(int i=1;i<=60;i++){
                float y=4.13f*i;
                Loft(Ring(n,25.17f,y,0,.91f),Ring(n,25.17f,y+.41f,0,.91f),Steel,0,false);
            }
        }
    }
}
