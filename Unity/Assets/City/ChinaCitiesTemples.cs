using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void SHCourts(bool gilt){
            const int ochre=0xc59142,wood=0x77342a,ink=0x4b403a;
            int wall=gilt?0xa47040:ochre;
            var save=origin;
            void Hall(float x,float z,float w,float d,float eave,float rise,bool second){
                origin=save+Rotate(V(x,0,z),yaw);
                Box(w-1,d-1,.4f,1.95f,Pale,15);
                Box(w-7,d-7,1.95f,eave,wall,15);
                Box(w-8,.64f,2,eave-.7f,ink,0,0,(d-7)*.5f);
                int count=w>25?8:5;
                for(int j=0;j<count;j++){
                    float u=(j-(count-1)*.5f)*(w-6)/(count-1);
                    Drum(6,.44f,.41f,2,eave,wood,0,u,d*.5f-2);
                    if(far)continue;
                    Box(1.33f,1.34f,eave-1,eave-.62f,Gold,0,u,d*.5f-2);
                    Box(1.75f,1.6f,eave-.63f,eave-.19f,wood,0,u,d*.5f-2);
                    Box(1.14f,1.14f,2,2.45f,SHStone,0,u,d*.5f-2);
                    if(j+1==count)continue;
                    float mid=u+(w-6)/(count-1)*.5f;
                    Box(1.7f,.29f,2,eave-1.7f,wood,0,mid,d*.5f-3.09f);
                    for(int k=-1;k<=1;k++){
                        float x0=mid+k*.49f,z0=d*.5f-2.91f;
                        Quad(V(x0-.05f,3,z0),V(x0+.05f,3,z0),V(x0+.05f,eave-1.94f,z0),V(x0-.05f,eave-1.94f,z0),Gold);
                    }
                }
                if(second){
                    AxisRoof(w,d,eave,3.5f,w-8,d-8,gilt);
                    Box(w-9,d-9,eave+3.4f,eave+5,wood,2);
                    w-=4;d-=4;eave+=5;
                }
                AxisRoof(w,d,eave,rise,w*.53f,1,gilt);
                origin=save;
            }
            if(gilt){
                Box(80,95,-2,.7f,SHStone,15);
                Hall(0,-24,41,28,12,7,true);
                Hall(0,36,36,19,9,5,false);
                for(int s=-1;s<=1;s+=2){
                    Hall(30*s,34,17,18,8,4,true);
                    Hall(30*s,6,18,27,10,4,false);
                    Hall(30*s,-22,16,20,9,4,false);
                }
                // A tapering seven-storey pagoda behind the main hall.
                origin=World(V(0,0,-43));
                for(int j=0;j<7;j++){
                    float y=.6f+7.55f*j,r=9-j*.61f;
                    Drum(8,r,r,y,y+5.9f,wood,2);
                    Drum(8,r+3.3f,r+.3f,y+5.9f,y+7.55f,0xdfa43b,17);
                    Drum(8,r+3.4f,r+3.4f,y+5.6f,y+5.95f,Gold);
                    if(!far)for(int k=0;k<8;k++){
                        float a=k*Mathf.PI/4;
                        Beam(Polar(r,y,a),Polar(r,y+5.73f,a),.25f,Pale);
                        Beam(Polar(r+3,y+5.8f,a),Polar(r+4,y+6.72f,a),.22f,Gold);
                    }
                }
                Drum(8,6,.43f,53.4f,57.6f,Gold,17);
                Drum(8,1.26f,.21f,57,63,Gold);
                for(int j=0;j<5;j++)Drum(8,1.83f-j*.21f,.81f,57+j,57.5f+j,Gold);
                origin=save;
            }else{
                Box(63,68,-2,.64f,SHStone,15);
                Hall(0,-25,34,21,8,6,true);
                Hall(0,24,29,14,7,4,false);
                for(int s=-1;s<=1;s+=2){
                    Hall(s*23,-6,14,21,6,4,false);
                    Hall(s*23,16,13,16,7,4,true);
                    Box(3.8f,25,.75f,4.48f,ochre,15,s*30,0);
                    Loft(Rect(5,28,4.48f,s*30),Rect(.26f,26,6.2f,s*30),0x4d5252,17);
                }
            }
            if(!far)for(int i=0;i<8;i++)
                Box(13,.66f,.57f,.85f+i*.17f,Pale,0,0,(gilt?-6:-10)-i*.62f);
        }
        void SHCathedral(){
            const int brick=0x9b4a38,slate=0x535e67;
            void Point(float x,float z,float y,float width,float depth,float h,int c){
                Loft(Rect(width,depth,y,x,z),Rect(.12f,depth,y+h,x,z),c);
            }
            void Light(float x,float z,float y,float w,float h){
                Box(w,.29f,y,y+h,SHDark,0,x,z);
                Point(x,z,y+h,w,.29f,w*.93f,SHDark);
                if(far)return;
                for(int s=-1;s<=1;s+=2){
                    Box(.26f,.48f,y,y+h,Pale,0,x+s*w*.5f,z);
                    Beam(V(x+s*w*.5f,y+h,z+.17f),V(x,y+h+w*.93f,z+.17f),.16f,Pale);
                }
                Box(.13f,.28f,y,y+h+w*.9f,SHStone,0,x,z+.18f);
            }
            Box(23,68,-2,11,brick,15);
            Box(14,75,-2,17,brick,15);
            Point(0,0,17,15,76,9,slate);
            Box(40,16,-2,16,brick,15,0,-9);
            Loft(Rect(41,17,16,0,-9),Rect(41,.2f,25,0,-9),slate);
            Point(0,37.75f,17,16,1.3f,10,brick);
            NYRound(0,16,38.55f,4.2f,Pale,24);
            NYRound(0,16,38.59f,3.64f,SHBlue,24);
            for(int i=0;i<12;i++){
                float a=i*Mathf.PI/6;
                Beam(V(0,16,38.75f),V(3.63f*Mathf.Cos(a),16+3.63f*Mathf.Sin(a),38.75f),.12f,Pale,0,4);
            }
            Light(0,38.5f,.3f,5,5);
            for(int s=-1;s<=1;s+=2){
                float x=10*s;
                Box(8,11,-2,30,brick,15,x,32.5f);
                foreach(int h in new[]{10,20,29})Box(8.7f,11.7f,h,h+.54f,Pale,0,x,32.5f);
                Drum(8,4.62f,.21f,30,48,slate,0,x,32.5f);
                Drum(6,.21f,.11f,48,50,Pale,0,x,32.5f);
                Box(1.22f,.18f,49,49.2f,Pale,0,x,32.5f);
                Light(x,38.12f,1,3,5);
                Light(x,38.12f,12,2.5f,4);
                for(int j=-1;j<=1;j++)Light(x+j*2,38.12f,21,1.26f,5);
                for(int t=-1;t<=1;t+=2){
                    Box(.65f,1.3f,0,31,Pale,0,x+3.64f*t,38);
                    Drum(4,.84f,.1f,31,35,brick,0,x+3.64f*t,38);
                }
                if(!far)for(int i=0;i<10;i++){
                    float z=24-i*6;
                    Box(1.9f,1.1f,-1,12,brick,0,11.9f*s,z);
                    Beam(V(12.5f*s,10,z),V(7*s,16,z),.48f,Pale,0,4);
                    Box(.4f,2.6f,4,9,SHDark,0,11.5f*s,z-3);
                    Box(.5f,2.8f,9,9.4f,Pale,0,11.5f*s,z-3);
                }
            }
        }
    }
}
