using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Recessed windows, keystones and springing stones on the river facades.
        void SHBays(float width,float z,int n,float lo,float hi,int floors,int stone){
            float pitch=width/n,dy=(hi-lo)/floors;
            for(int i=0;i<n;i++){
                float x=(i+.5f)*pitch-width*.5f;
                if(far){Box(pitch*.52f,.4f,lo,hi,SHDark,0,x,z);continue;}
                for(int j=0;j<floors;j++){
                    float y=lo+j*dy;
                    Box(pitch*.55f,.35f,y+.4f,y+.81f*dy,SHDark,0,x,z);
                    Box(.12f,.22f,y+.4f,y+.81f*dy,stone,0,x,z+.21f);
                    Box(pitch*.69f,.65f,y+.18f,y+.46f,stone,0,x,z);
                    Box(pitch*.64f,.48f,y+.82f*dy,y+.92f*dy,stone,0,x,z);
                }
            }
        }
        void SHOrder(int n,float spacing,float z,float low,float high){
            for(int i=0;i<n;i++){
                float x=(i-(n-1)*.5f)*spacing;
                Drum(far?6:12,1,.82f,low,high,SHStone,0,x,z);
                Box(2.52f,2.52f,low,low+.82f,Pale,0,x,z);
                Box(2.51f,2.51f,high-.64f,high,Pale,0,x,z);
                if(far)continue;
                Drum(12,1.04f,1.39f,high-1.77f,high-.64f,Pale,0,x,z);
                Drum(12,1.16f,1.09f,low+.81f,low+1.42f,Pale,0,x,z);
                for(int k=0;k<10;k++){
                    float a=k*Mathf.PI*.2f;
                    var p=V(x,0,z);
                    Beam(p+Polar(.99f,low+1.31f,a),p+Polar(.84f,high-1.28f,a),.072f,Pale,0,4);
                }
            }
        }
        void SHCustoms(){
            Box(35,76,-2,31.5f,SHStone,15);
            Box(37,78,31.5f,33,Pale);
            SHBays(34,38,9,14,31.5f,4,SHStone);
            SHBays(32,38,7,1,11,1,Pale);
            SHOrder(4,6.5f,40,1,12);
            Box(26,6,12,14,Pale,0,0,39);
            var save=origin;
            origin=World(V(0,0,25));
            Box(18,18,33,46,SHStone,15);
            Box(16,16,46,59,SHStone);
            Box(17,17,58,59,Pale);
            Box(14,14,59,64,SHDark);
            Loft(Rect(16,16,64),Rect(9,9,68),0x697675);
            Box(9,9,68,69,Pale);
            Drum(8,.27f,.13f,69,79.2f,Steel);
            float saveYaw=yaw;
            for(int k=0;k<4;k++){
                yaw=saveYaw+k*Mathf.PI*.5f;
                SHBays(14,9,3,34,45,1,Pale);
                NYRound(0,52.1f,8.13f,3.88f,SHDark,24);
                NYRound(0,52.1f,8.16f,3.57f,0xffeed2,24);
                Beam(V(0,52.1f,8.3f),V(-1.73f,53.1f,8.3f),.16f,SHDark);
                Beam(V(0,52.1f,8.3f),V(2.46f,53.56f,8.3f),.12f,SHDark);
                for(int j=-2;j<=2;j++)Box(.84f,.8f,59,64,Pale,0,j*3.1f,7);
                if(!far)for(int j=0;j<12;j++){
                    var d=V(Mathf.Sin(j*Mathf.PI/6),Mathf.Cos(j*Mathf.PI/6),0);
                    var p=V(0,52.1f,8.23f);
                    Beam(p+d*2.83f,p+d*3.41f,.124f,SHDark,0,4);
                }
            }
            origin=save;yaw=saveYaw;
        }
        void SHBank(){
            Box(74,65,-2,26,SHStone,15);
            Box(76,67,26,28,Pale);
            Box(58,60,28,32,SHStone,2);
            SHBays(73,32.5f,17,8,25,3,Pale);
            SHBays(73,32.5f,17,.6f,7.4f,1,Pale);
            SHOrder(6,5.48f,35.4f,7.7f,25);
            Box(35,6,7.1f,8,Pale,0,0,34);
            Box(37,8,25,28,Pale,0,0,34);
            Box(35,6,28,30,SHStone,0,0,34);
            Box(77,67,7,7.69f,Pale);
            for(int s=-1;s<=1;s+=2){
                Box(11,67,7.55f,25,SHStone,15,s*31,0);
                for(int i=-1;i<=1;i++)Box(1.1f,2,8,25,Pale,0,s*31+i*4,34);
                Box(10,51,27,30,Pale,0,31*s,-2);
            }
            var save=origin;origin=World(V(0,0,12));
            int n=far?16:36;
            Drum(n,16,16,32,39,SHStone,2);
            Drum(n,17,17,39,40.3f,Pale);
            Vector3 P(int i,int j){
                float a=i*Mathf.PI/16;
                return Polar(15*Mathf.Cos(a),40.3f+12*Mathf.Sin(a),j*2*Mathf.PI/n);
            }
            for(int i=0;i<7;i++)for(int j=0;j<n;j++){
                Quad(P(i,j+1),P(i,j),P(i+1,j),P(i+1,j+1),0x566560);
                if(!far && j%2==0)Beam(P(i,j),P(i+1,j),.21f,0x909791);
            }
            Drum(12,3.6f,3.6f,51.6f,56,Pale,2);
            Drum(12,4.1f,.6f,56,59,0x566560);
            Drum(8,.35f,.2f,59,60,Gold);
            origin=save;
        }
        void SHSassoon(){
            const int brown=0x9f8168;
            Box(34,78,-2,36,brown,2);
            Box(35,79,8,8.9f,SHStone);
            Box(36,80,35,36.5f,SHStone);
            SHBays(32,39,9,9,35,6,SHStone);
            SHBays(32,39,7,.5f,7.6f,1,SHStone);
            for(int s=-1;s<=1;s+=2){
                Box(4,79,8,37,0xb39d83,15,14.8f*s,0);
                Box(1.28f,79.8f,8,39,Pale,0,12.74f*s,0);
                if(!far)for(int i=-8;i<=8;i++)Box(.55f,1.14f,9,35,SHStone,0,17*s,4.1f*i);
            }
            Box(24,29,36.4f,42,brown,2,0,23);
            Box(20,21,42,53,SHStone,2,0,26);
            Box(22,23,52,53.5f,Pale,0,0,26);
            Loft(Rect(23,23,53.5f,0,26),Rect(.54f,.54f,77,0,26),0x387669,17);
            if(!far)for(int i=-3;i<=3;i++)for(int s=-1;s<=1;s+=2){
                Beam(V(i*3,53.5f,26+s*11.5f),V(0,76.9f,26),.14f,SHTeal);
                Beam(V(s*11.5f,53.5f,26+i*3),V(0,76.9f,26),.14f,SHTeal);
            }
        }
        void SHChinaBank(){
            Box(32,57,-2,36,SHStone,2);
            Box(31,30,32,64,SHStone,2,0,13.8f);
            Box(32,31,63,64.5f,Pale,0,0,13.8f);
            Box(29,27,64.5f,68.8f,SHDark,3,0,13.8f);
            for(int i=-4;i<=4;i++){
                Box(1.26f,1.1f,7,64,Pale,0,3.32f*i,29);
                Box(1.23f,1.4f,64,69,SHStone,0,3.1f*i,27);
            }
            Box(16,2,1,8,SHDark,0,0,29);
            Box(18,4,8,9,Pale,0,0,29);
            if(!far)for(int i=-6;i<=6;i++)for(int s=-1;s<=1;s+=2)
                Box(.67f,1,35,63,Pale,0,s*15.5f,14+i*2.25f);
            var save=origin;origin=World(V(0,0,13.8f));
            AxisRoof(34,32,69,3,20,1,false);
            origin=save;
        }
    }
}
