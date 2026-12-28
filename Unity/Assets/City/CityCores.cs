using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        static readonly Mark[] CityCoresSet={
            new Mark("Seagram","Seagram Building",40.75861,-73.97222,49,157,61.1f),
            new Mark("GraceNY","W. R. Grace Building",40.75472,-73.98250,54,192,151.1f),
            new Mark("Madison550","550 Madison Avenue",40.76139,-73.97333,40,197,-118.9f),
            new Mark("QVBSydney","Queen Victoria Building",-33.87182,151.20670,98,60,-12),
            new Mark("SydneyTower","Sydney Tower",-33.870335,151.208771,32,309,-12),
            new Mark("SydneyHall","Sydney Town Hall",-33.87320,151.20617,55,55,-102)
        };

        bool BuildCityCores(){
            switch(l.Id){
                case "Seagram":BronzeSlab();break;
                case "GraceNY":GraceCurve();break;
                case "Madison550":SplitPediment();break;
                case "QVBSydney":VictoriaArcade();break;
                case "SydneyTower":Centrepoint();break;
                case "SydneyHall":CentennialHall();break;
                default:return false;
            }
            return true;
        }

        const int SandCore=0xd5ad7e,PatinaCore=0x557c75,ShadowCore=0x364951;
        void BronzeSlab(){
            const int bronze=0x533b2d;
            Box(56,75,-2,.7f,0xc4b39f);
            Box(44,20,.7f,9,0x563f32,3);
            Box(51,32,9,144,0x594c46,3);
            Box(51.3f,32.3f,144,157,bronze);
            Box(44,20,.7f,34,0x594b41,3,0,-26);
            for(int s=-1;s<=1;s+=2){
                Box(17,11,.7f,.94f,0x536f76,18,s*17,29);
                for(int j=-3;j<=3;j++)Box(.66f,.66f,.7f,9,bronze,0,j*8,s*14);
                for(int i=-16;i<=16;i+=far?4:1)
                    Box(.14f,.45f,9,156.9f,bronze,0,i*1.575f,s*16.12f);
                for(int i=-10;i<=10;i+=far?5:1)
                    Box(.44f,.14f,9,156.9f,bronze,0,s*25.63f,i*1.56f);
                if(far)continue;
                for(int j=-11;j<=11;j++)Box(.08f,.14f,.8f,8.9f,Gold,0,1.88f*j,s*10.05f);
                for(int j=0;j<7;j++)Box(16,.46f,.02f,j*.095f+.1f,0xbab0a1,0,0,s*(37.2f-j*.46f));
                for(int j=-32;j<=32;j++)Box(.12f,.16f,145,156,0x2b2622,0,j*.77f,s*16.21f);
            }
            for(int j=0;j<35;j+=far?3:1){
                float y=9+j*3.85f;
                Box(51.16f,32.16f,y,y+1.11f,0x48352a);
                if(!far)Box(51.25f,32.25f,y+1.11f,y+1.21f,0x89664c);
            }
        }

        void GraceCurve(){
            // Broad travertine piers flare out on both cross streets.
            float Depth(float h)=>17+14*Mathf.Pow(Mathf.Max(0,1-h/56),3);
            Vector3[] Plan(float h,float pad)=>Rect(82+2*pad,2*(Depth(h)+pad),h);
            int n=far?16:48;
            for(int i=0;i<n;i++){
                float y=i*192f/n,t=(i+1)*192f/n;
                Loft(Plan(y,0),Plan(t,0),0x39434a,3,i==n-1);
                Loft(Plan(y,.24f),Plan(y+(t-y)*.3f,.24f),0xe5dfd2,0,false);
                if(far && i>=5)continue;
                for(int side=-1;side<=1;side+=2)for(int j=-10;j<=10;j+=2){
                    float x=j*4.04f;
                    Beam(V(x,y,side*(Depth(y)+.28f)),V(x,t,side*(Depth(t)+.28f)),.49f,White,0,4);
                }
            }
            for(int side=-1;side<=1;side+=2){
                for(int j=-4;j<=4;j++)Box(.62f,1,-1,191.95f,White,0,side*41.12f,j*4);
                if(far)for(int j=-10;j<=10;j+=2)
                    Box(.93f,.61f,60,191.95f,White,0,j*4.04f,side*17.34f);
            }
            Box(81,60,-2,0,Dark);
        }

        void SplitPediment(){
            const int pink=0xb88476;
            Box(59,43,-2,179,pink);
            // The circular cut extends through the entire gable.
            for(int s=-1;s<=1;s+=2){
                int n=far?6:18;
                Vector3[] Slice(float a){
                    float cut=Mathf.Max(0,7.6f*Mathf.Cos(a))+Mathf.Max(0,Mathf.Sin(a)-.8f)*8,y=186.6f+7.6f*Mathf.Sin(a);
                    float outer=y<181?29.5f:29.5f-(y-181)*1.16f;
                    return Rect(outer-cut,43,y,s*(outer+cut)/2);
                }
                for(int i=0;i<n;i++){
                    float a=Mathf.PI*((float)i/n-.5f),b=a+Mathf.PI/n;
                    Loft(Slice(a),Slice(b),pink,0,false);
                }
                Loft(Slice(Mathf.PI/2),Rect(9,43,197,5.65f*s),pink);
                for(int j=-11;j<=11;j++){
                    if(j%4==0 && j!=0)continue;
                    Box(1.61f,.22f,32,175,ShadowCore,3,j*2.45f,21.54f*s);
                }
                for(int j=-7;j<=7;j++)Box(.21f,1.38f,30,174,ShadowCore,3,s*29.55f,2.6f*j);
                if(!far)for(int j=-4;j<=4;j++){
                    float x=j*6;
                    if(Mathf.Abs(x)>9)Box(3,.24f,2,23,ShadowCore,3,x,21.61f*s);
                }
            }
            CoreArch(0,21.77f,0,17,8,0xe0b8a2);
            if(!far)for(int j=0;j<32;j++)
                Box(59.33f,43.39f,32+j*4.5f,33+j*4.5f,pink);
        }

        void CoreArch(float x,float z,float bottom,float spring,float radius,int trim){
            Box(radius*2,.13f,bottom,spring,ShadowCore,3,x,z);
            var c=V(x,spring,z+.07f);
            int n=far?6:12;
            Vector3 Point(float a)=>c+radius*V(Mathf.Cos(a),Mathf.Sin(a),0);
            for(int i=0;i<n;i++){
                var a=Point(i*Mathf.PI/n);var b=Point((i+1)*Mathf.PI/n);
                m.Tri(World(c),World(a),World(b),ShadowCore,3);
                if(!far)Beam(a,b,.1f*radius,trim,0,4);
            }
        }

        void VictoriaArcade(){
            Box(29.5f,189,-2,22,SandCore,15);
            Loft(Rect(13,180,22),Rect(4,178,28),0x638293,3);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<10;j++){
                    float z=(j-4.5f)*20;
                    Drum(8,3,3,22,25,SandCore,0,11*s,z);
                    Drum(8,3,1.8f,25,28,PatinaCore,0,11*s,z);
                    Drum(8,1.8f,.13f,28,30,PatinaCore,0,11*s,z);
                }
                for(int j=-15;j<=15;j++){
                    float z=j*6;
                    if(Mathf.Abs(j)<=1)continue;
                    Box(.32f,3.52f,2,16,ShadowCore,3,s*14.82f,z);
                    Box(.9f,.7f,0,22,0xc69768,0,s*14.8f,z+2.63f);
                    if(far)continue;
                    for(int k=0;k<8;k++){
                        float a=k*Mathf.PI/8,b=(k+1)*Mathf.PI/8;
                        Vector3 Point(float t)=>V(s*15,16+1.76f*Mathf.Sin(t),z+s*1.76f*Mathf.Cos(t));
                        m.Tri(World(V(s*15,16,z)),World(Point(b)),World(Point(a)),ShadowCore);
                        Beam(Point(a),Point(b),.22f,Pale,0,4);
                    }
                    Box(.16f,.14f,2,16,Steel,0,s*15.04f,z);
                }
                Box(3,19,-1,27,SandCore,15,14*s);
                Box(.24f,7,1,21,ShadowCore,3,15.58f*s);
            }
            for(int i=0;i<3;i++)Box(30.5f,190,7+i*7,7.7f+i*7,Pale);
            int n=far?12:32;
            Drum(n,10,10,23,34,SandCore);
            Drum(n,10.5f,10.5f,34,35,Pale);
            for(int j=0;j<5;j++){
                float a=j*.28f,b=a+.28f;
                Drum(n,10*Mathf.Cos(a),10*Mathf.Cos(b),35+16*Mathf.Sin(a),35+16*Mathf.Sin(b),PatinaCore);
                if(!far)for(int k=0;k<16;k++){
                    Vector3 Rib(float t)=>Polar(10.06f*Mathf.Cos(t),35+16*Mathf.Sin(t),k*Mathf.PI/8);
                    Beam(Rib(a),Rib(b),.15f,Steel,0,4);
                }
            }
            Drum(10,1.8f,1.5f,50,55,Gold);Drum(10,2,.12f,55,60,PatinaCore);
        }

        void Centrepoint(){
            const int ochre=0xce953a;
            int n=far?16:48;
            Box(42,42,-3,28,0x576776,3);
            Drum(n,3.55f,3.55f,28,224,Steel);
            for(int j=0;j<4;j++){
                float h=28+j*48;
                Drum(n,7,6,h,h+2,White);
                for(int i=0;i<(far?8:16);i++){
                    float a=i*2*Mathf.PI/(far?8:16);
                    float r=j==0?20:6;
                    Beam(Polar(r,h,a),Polar(j==3?14:6,h+48,a+.64f),.13f,Steel,0,4);
                    if(!far)Beam(Polar(r,h,a),Polar(j==3?14:6,h+48,a-.64f),.13f,Steel,0,4);
                }
            }
            Drum(n,11,16,218,227,ochre);
            for(int i=0;i<8;i++){
                float y=227+i*5;
                Drum(n,15.7f,15.7f,y,y+3.8f,i==0 || i>5?ochre:0x56452c,3);
                Drum(n,16.2f,16.2f,y+3.8f,y+5,Gold);
            }
            if(!far)for(int i=0;i<48;i++){
                float a=i*Mathf.PI/24;
                Beam(Polar(15.75f,227,a),Polar(15.75f,267,a),.16f,Gold,0,4);
            }
            Drum(n,15,9,267,270,Steel);
            Drum(12,3,1.8f,270,285,White);
            Spire(285,309,1.2f);
        }

        void CentennialHall(){
            Box(49,80,-2,19,SandCore,15,0,-5);
            Loft(Rect(48,79,19,0,-5),Rect(27,72,28,0,-5),0x555a59);
            for(int i=0;i<8;i++)Box(24,1,0,.4f+i*.35f,Pale,0,0,46-i);
            Box(24,6,0,3,Pale,0,0,36);
            for(int s=-1;s<=1;s+=2){
                float x=18*s;
                Box(12,14,0,22,SandCore,15,x,29);
                Loft(Rect(13,15,22,x,29),Rect(8,10,28,x,29),PatinaCore);
                CoreArch(x,36.18f,3,14,3,Pale);
                for(int k=0;k<3;k++){
                    float u=s*(2+k*4);
                    Drum(10,.81f,.62f,3,16,Pale,0,u,38);
                    Box(1.9f,1.9f,15.45f,16.3f,White,0,u,38);
                }
                for(int k=-5;k<=5;k++){
                    float z=k*6.5f-6;
                    Box(.32f,3.2f,4,15,ShadowCore,3,s*24.62f,z);
                    if(!far)Drum(8,.69f,.49f,2,18,Pale,0,s*24.71f,z+2.67f);
                }
            }
            Box(26,6,16.2f,18,Pale,0,0,37);
            Loft(Rect(26,6,18,0,37),Rect(.3f,6,23,0,37),SandCore);
            Box(11,11,19,37,SandCore,0,0,30);
            for(int i=0;i<4;i++){
                float a=i*Mathf.PI/2;
                Vector3 Point(float x,float y,float z)=>V(0,31,30)+Rotate(V(x,y,z),a);
                Vector3 Disc(float t)=>Point(2.56f*Mathf.Cos(t),2.56f*Mathf.Sin(t),5.64f);
                for(int j=0;j<24;j++){
                    float t=j*Mathf.PI/12;
                    m.Tri(World(Point(0,0,5.64f)),World(Disc(t)),World(Disc(t+Mathf.PI/12)),White,5);
                    if(!far && j%2==0)Beam(Disc(t),Point(2*Mathf.Cos(t),2*Mathf.Sin(t),5.7f),.1f,Dark,0,4);
                }
                Beam(Point(0,0,5.8f),Point(-1.2f,.75f,5.8f),.13f,Dark);
                Beam(Point(0,0,5.8f),Point(1.8f,1,5.8f),.11f,Dark);
            }
            Box(12,12,37,38,Pale,0,0,30);
            Drum(12,3,3,38,45,Dark,0,0,30);
            for(int j=0;j<10;j++){
                var p=Polar(4.52f,0,j*Mathf.PI/5);
                Drum(8,.46f,.37f,38,45,Pale,0,p.x,p.z+30);
            }
            Drum(12,5.4f,4,45,49,PatinaCore,0,0,30);
            Drum(12,4,.2f,49,55,PatinaCore,0,0,30);
        }
    }
}
