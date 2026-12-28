using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] EuropeSet={
            new Mark("ArcTriomphe","Arc de Triomphe",48.873778,2.295028,27,49.54f,67),
            new Mark("Sagrada","Sagrada Família",41.40369,2.17433,54,172.5f,-45),
            new Mark("Pisa","Leaning Tower of Pisa",43.72296,10.39660,14,56.67f),
            new Mark("Brandenburg","Brandenburg Gate",52.51627,13.37770,34,26,-95),
            new Mark("Parthenon","Parthenon",37.97150,23.72663,38,13.72f,12),
            new Mark("Hagia","Hagia Sophia",41.00856,28.97991,60,64,-35),
            new Mark("Florence","Florence Cathedral",43.77314,11.25605,68,114.5f,-7),
            new Mark("Cologne","Cologne Cathedral",50.94132,6.95828,69,157.38f,-4),
            new Mark("Belem","Belém Tower",38.69159,-9.21599,28,30,-12),
            new Mark("StPauls","St Paul's Cathedral",51.51384,-0.09836,74,111,7),
            new Mark("Glories","Torre Glòries",41.40353,2.18948,27,144.44f,-45),
            new Mark("Campanile","St Mark’s Campanile",45.43404,12.33900,11,98.6f,-9)
        };
        bool BuildEurope(){
            switch(l.Id){
                case "ArcTriomphe":EuArc();break;
                case "Sagrada":EuGaudi();break;
                case "Pisa":EuPisa();break;
                case "Brandenburg":EuTor();break;
                case "Parthenon":EuTemple();break;
                case "Hagia":EuSophia();break;
                case "Florence":EuDuomo();break;
                case "Cologne":EuKoln();break;
                case "Belem":EuBelem();break;
                case "StPauls":EuPaul();break;
                case "Glories":EuGlories();break;
                case "Campanile":EuMarco();break;
                default:return false;
            }
            return true;
        }
        const int Ivory=0xeadbc1,EarthStone=0xb39a79,ShadowEu=0x363432,AmberEu=0xffc779,SlateEu=0x55616b;
        void EuPillar(float x,float z,float y,float top,float r,int c=Ivory){
            Drum(far?6:10,r,.82f*r,y,top,c,0,x,z);
            if(!far){
                Box(r*2.4f,r*2.4f,top-.42f*r,top,c,0,x,z);
                Drum(10,1.17f*r,1.17f*r,y,y+.3f*r,c,0,x,z);
            }
        }
        // Open vaulted soffit and separate voussoirs on the two exposed faces.
        void EuArch(float x,float z,float baseY,float r,float depth,int color){
            int n=far?8:r<2?5:20;
            float f=z+depth*.5f,b=z-depth*.5f;
            for(int i=0;i<n;i++){
                Vector3 pt(int k,float d,float rad)=>V(x+rad*Mathf.Cos(Mathf.PI*k/n),baseY+rad*Mathf.Sin(Mathf.PI*k/n),d);
                Quad(pt(i,b,r),pt(i,f,r),pt(i+1,f,r),pt(i+1,b,r),EarthStone);
                foreach(float d in new[]{b,f}){
                    // Traverse the front and rear in opposite directions. Where
                    // the arch touches the lintel, one upright has zero length.
                    int left=d==b?i:i+1,right=d==b?i+1:i;
                    var u=pt(left,d,r);var v=pt(right,d,r);
                    var upU=V(u.x,baseY+r,d);var upV=V(v.x,baseY+r,d);
                    if(2*left==n)m.Tri(World(u),World(v),World(upV),color);
                    else if(2*right==n)m.Tri(World(u),World(v),World(upU),color);
                    else Quad(u,v,upV,upU,color);
                    if(!far){
                        float off=d+(d==b?-.09f:.09f);
                        Quad(pt(left,off,r),pt(right,off,r),pt(right,off,r*1.12f),pt(left,off,r*1.12f),i%2==0?Ivory:0xd7c3a8);
                    }
                }
            }
        }
        void EuArc(){
            foreach(int d in new[]{-1,1}){
                foreach(int s in new[]{-1,1}){
                    float x=14.1f*s;
                    Box(13,7.15f,-2,14,Ivory,0,x,d*7.85f);
                    Box(13.6f,7.55f,-1,1.5f,EarthStone,0,x,d*7.85f);
                    if(!far){
                        Box(9,.8f,2,3.6f,EarthStone,0,x,d*11.6f);
                        for(int k=0;k<7;k++){
                            float h=7+Mathf.Sin(3.1f+k*.86f)*1.9f;
                            Drum(6,.88f,.55f,3.2f,5+h,0xcbb99b,0,x+(k-3)*1.03f,d*11.6f);
                            Ball(x+(k-3)*1.03f,h+5,d*11.6f,.64f,.85f,Ivory,0,4);
                        }
                        Box(10,.45f,24,29,EarthStone,0,x,d*11.6f);
                        for(int j=0;j<9;j++)Box(.68f,.53f,24.2f,27.8f+Mathf.Sin(j*4),Ivory,0,x+j-4,d*11.77f);
                    }
                }
                float a=yaw;yaw+=Mathf.PI*.5f;
                EuArch(0,14.1f*d,14,4.275f,13,Ivory);yaw=a;
                Box(13,22.85f,18.275f,29.6f,Ivory,0,d*14.1f);
                Box(13.65f,23.55f,20.8f,21.7f,EarthStone,0,d*14.1f);
            }
            EuArch(0,0,22,7.6f,22.85f,Ivory);
            Box(41.2f,22.85f,29.6f,48.9f,Ivory);
            for(int j=0;j<4;j++)Box(42+j*.28f,23.5f+j*.28f,34+j*1.4f,34.56f+j*1.4f,EarthStone);
            Box(42.75f,24,48.7f,49.54f,Ivory);
            foreach(int d in new[]{-1,1}){
                Box(41,.2f,38.5f,38.74f,AmberEu,5,0,d*11.61f);
                if(!far)for(int j=-9;j<=9;j++){
                    Box(1.75f,.21f,40,47,0xc6b59d,0,j*2.12f,d*11.5f);
                    Ball(j*2.12f,43.5f,d*11.69f,.82f,.97f,Ivory,0,4,.32f);
                }
            }
        }
        void EuTor(){
            for(int i=0;i<6;i++){
                float x=(i-2.5f)*5.78f+(i<3?-1:1);
                foreach(int s in new[]{-1,1})EuPillar(x,s*4.55f,-1,14.8f,1.04f);
                Box(1.2f,8.7f,-1,14.45f,0xcab596,0,x);
            }
            Box(34,12.4f,14.45f,18.6f,Ivory);Box(35,13.2f,18.48f,19.1f,EarthStone);
            Box(31,11,19,20.3f,0xd5c1a1);Box(13,11,20.3f,21.1f,Ivory);
            for(int s=-1;s<=1;s+=2){
                Box(14,9,-1,9,EarthStone,0,24*s);
                Box(16,13,9,10.2f,Ivory,0,24*s);
                Loft(Rect(16,14,10.15f,24*s),Rect(16,.1f,12.9f,24*s),0x697669);
                for(int j=-2;j<=2;j++)EuPillar(s*24+j*3,5.7f,-1,9,.61f);
                Box(32,.23f,15,15.27f,AmberEu,5,0,s*6.22f);
                if(!far)for(int j=-14;j<=14;j++)Box(.52f,.38f,16,18.4f,EarthStone,0,j*1.1f,6.27f*s);
            }
            const int copper=0x497363;
            for(int j=0;j<4;j++){
                float x=(j-1.5f)*1.51f;
                Ball(x,22.8f,1,.67f,.91f,copper,0,far?4:8,2.7f);
                Beam(V(x,22.75f,2),V(x,24.47f,2.63f),.46f,copper);
                Ball(x,24.3f,2.94f,.38f,.49f,copper,0,4,1.7f);
                for(int k=-1;k<=1;k+=2)Beam(V(x,21,k*1.36f+1),V(x,22.6f,k+1),.18f,copper);
            }
            Drum(8,1,.39f,21,24.9f,copper,0,0,-1.4f);
            Ball(0,25.48f,-1.4f,.48f,.52f,copper,0,4);
            foreach(int s in new[]{-1,1})Beam(V(0,23.7f,-1.4f),V(s*2.8f,25.48f,-1.8f),.35f,copper);
        }
        void EuPisa(){
            int begin=m.V.Count,n=far?16:36;
            Drum(n,7.69f,7.47f,-2,11.52f,Ivory);
            Drum(n,6.22f,6.18f,11.5f,48.5f,0x716454);
            for(int i=0;i<7;i++){
                float y=11.4f+i*6.13f;
                Drum(n,7.81f,7.88f,y-.48f,y+.23f,Ivory);
                Drum(n,7.76f,7.76f,y-.72f,y-.53f,i%2==1?AmberEu:EarthStone,i%2==1?5:0);
                if(i==6)break;
                int count=far?15:30;
                for(int k=0;k<count;k++){
                    float a=2*Mathf.PI*k/count;
                    var v=Polar(7.42f,0,a);
                    Drum(far?4:6,far?.27f:.18f,.17f,y+.21f,y+5.66f,Ivory,0,v.x,v.z);
                    if(!far){
                        float hold=yaw;yaw+=a+Mathf.PI/30-Mathf.PI*.5f;
                        EuArch(0,7.4f,y+4.89f,.78f,.38f,Ivory);yaw=hold;
                    }
                }
            }
            Drum(n,4.65f,4.66f,48.2f,55.6f,ShadowEu);
            for(int i=0;i<12;i++){
                var a=Polar(5,0,i*Mathf.PI/6);EuPillar(a.x,a.z,48,55.45f,.59f);
                if(!far){
                    var p=Polar(7.57f,0,i*Mathf.PI/6);EuPillar(p.x,p.z,0,11,.41f);
                }
            }
            Drum(n,5.68f,5.53f,55.37f,56.28f,Ivory);
            // Local tilt about the east axis. Keep generation independent of
            // Unity's native Quaternion bindings on background geometry jobs.
            float aTilt=-3.97f*Mathf.Deg2Rad,cs=Mathf.Cos(aTilt),sn=Mathf.Sin(aTilt);
            Vector3 Lean(Vector3 p)=>V(p.x,cs*p.y-sn*p.z,sn*p.y+cs*p.z);
            for(int i=begin;i<m.V.Count;i++){
                m.V[i]=origin+Lean(m.V[i]-origin);m.Normals[i]=Lean(m.Normals[i]);
            }
        }
        void EuTemple(){
            for(int k=0;k<3;k++)Box(72-1.25f*k,34-1.23f*k,k==0?-3:k*.34f,.34f*k+.34f,Ivory);
            for(int s=-1;s<=1;s+=2){
                for(int k=0;k<17;k++){
                    float x=(k-8)*4.25f;
                    if(k!=8 && !(s<0 && k==9))EuPillar(x,14.2f*s,1,11.3f,1.01f);
                    if(k<6 || k>10)Box(4.3f,2.18f,11.2f,13.14f,0xcab38d,0,x,s*14.2f);
                }
                for(int j=1;j<7;j++)EuPillar(34*s,(j-3.5f)*4.06f,1,11.3f,1.01f);
                Box(2.46f,30.86f,11.3f,13.72f,Ivory,0,s*34);
                Box(2,18,1,10.5f,EarthStone,0,s*24);
                Box(.17f,17,10.5f,10.77f,AmberEu,5,s*24);
                if(!far)for(int j=-16;j<=16;j++)if(Mathf.Abs(j)>4)Box(.77f,.23f,11.45f,13f,Ivory,0,j*2.12f,s*15.3f);
            }
        }
        void EuDome(float x,float z,float radius,float lo,float hi,int c,int count,bool ribbed=false){
            int n=far?4:9;
            Vector3[] before=Ring(count,radius,lo,Mathf.PI/count,1,x,z);
            for(int i=1;i<=n;i++){
                float a=1.54f*i/n;
                var after=Ring(count,radius*Mathf.Cos(a),lo+(hi-lo)*Mathf.Sin(a),Mathf.PI/count,1,x,z);
                Loft(before,after,c,0,i==n);
                if(!far && ribbed)for(int k=0;k<count;k++)Beam(before[k],after[k],.016f*radius,Ivory,0,4);
                before=after;
            }
        }
        void EuCross(float x,float z,float y,float size){
            Box(size*.17f,size*.17f,y-size,y,Gold,5,x,z);
            Box(size*.58f,size*.58f,y-size*.41f,y-size*.29f,Gold,5,x,z);
        }
        void EuNave(float length,float w,float h,int stone,int tile){
            Box(length,w,-3,h,stone);
            Loft(Rect(length+1,w+1,h),Rect(length+1,.28f,h+w*.33f),tile);
            for(int s=-1;s<=1;s+=2){
                Box(length*.93f,10,-2,h*.56f,stone,0,0,s*(w*.5f+4));
                Loft(Rect(length*.93f,12,h*.56f,0,s*(w*.5f+4)),Rect(length*.93f,.5f,h*.72f,0,s*(w*.5f-1)),tile);
                for(int j=-5;j<=5;j++){
                    float x=j*length*.081f;
                    Box(2.5f,3,-1,h*.64f,stone,0,x,s*(w*.5f+9));
                    if(!far){
                        Beam(V(x,.54f*h,s*(w*.5f+10)),V(x,h*.89f,s*(w*.5f-.4f)),.91f,stone);
                        Box(2.55f,.18f,h*.74f,h*.93f,ShadowEu,0,x,.5f*s*(w+.2f));
                        Box(.5f,.28f,h*.75f,h*.91f,AmberEu,5,x,.5f*s*(w+.26f));
                    }
                }
                Box(length,.48f,h-.46f,h-.16f,AmberEu,5,0,.5f*s*w);
            }
        }
        void EuGaudi(){
            EuNave(89,28,37,0xc6aa86,0xe5d0ae);
            Box(25,63,-2,42,0xb69a75,0,7);
            void tower(float x,float z,float h,float r,int cap){
                int sides=far?8:12;
                Drum(sides,r*1.27f,r,2,h*.52f,0xc7ac89,0,x,z);
                Drum(sides,r*.87f,r*.19f,h*.52f,h-8,0x78634f,0,x,z);
                for(int j=0;j<sides;j++){
                    float a=j*2*Mathf.PI/sides;
                    var u=V(x,0,z);
                    Beam(u+Polar(r,h*.5f,a),u+Polar(r*.22f,h-7,a),r*.089f,0xe3cb9e,0,4);
                }
                if(!far)for(int j=0;j<8;j++){
                    float u=j*.121f,y=Mathf.Lerp(h*.52f,h-8,u),b=r*(1-.78f*u);
                    Drum(sides,b,b*.99f,y,y+.6f,Ivory,0,x,z);
                }
                Drum(sides,r*.34f,r*.19f,h-8,h-2,cap,0,x,z);
                Ball(x,h-2,z,1.54f,2,cap,5,far?4:6);
            }
            foreach(int s in new[]{-1,1}){
                for(int j=0;j<4;j++){
                    float a=(j-1.5f)*9.35f;
                    tower(a+7,31*s,j==0||j==3?99:111,4.32f,j%2==0?0xdf9947:0x9dd5ba);
                    tower(-39,a,j==0||j==3?105:119,4.45f,0xddad69);
                }
                for(int j=-1;j<=1;j++){
                    float x=7+j*10;
                    Beam(V(x-5,0,36*s),V(x,34,34*s),1.02f,Ivory);
                    Beam(V(x+5,0,36*s),V(x,34,34*s),1.02f,Ivory);
                }
                tower(7+s*12,-11,135,5.3f,0xffd573);
                tower(7+s*12,11,135,5.3f,0xffd573);
            }
            tower(32,0,138,8,0xa6cfef);tower(7,0,158,11,Ivory);
            EuCross(7,0,172.5f,17);
        }
        void EuSophia(){
            const int stone=0xd2aa92,roof=0x7e898c;
            Box(72,58,-3,20,stone);
            Box(38,38,19,37,stone);
            Drum(far?12:40,17,16,36,40,Ivory);
            EuDome(0,0,16,40,55,roof,far?12:28);
            for(int s=-1;s<=1;s+=2){
                EuDome(s*21,0,16,23,38,roof,far?10:20);
                Drum(16,16,16,0,23,stone,0,s*21);
                for(int i=-1;i<=1;i+=2){
                    float x=s*38,z=i*32;
                    EuDome(s*27,i*15,9,20,27,roof,far?8:14);
                    Box(6.5f,6.5f,-2,12,stone,0,x,z);
                    Drum(10,2.86f,1.47f,11,53,x<0?Ivory:stone,0,x,z);
                    Drum(12,2,3.1f,39,41,Ivory,0,x,z);Drum(12,3,3,41,41.43f,AmberEu,5,x,z);
                    Drum(10,2,.15f,53,64,roof,0,x,z);
                    Beam(V(16*s,16,28*i),V(16*s,37,16*i),3.7f,EarthStone,0,4);
                }
                for(int i=-3;i<=3;i++)EuDome(i*6,27*s,3.6f,19,23,roof,8);
            }
            if(!far)for(int j=0;j<40;j++){
                var p=Polar(16.62f,0,j*Mathf.PI/20);
                Drum(5,.67f,.4f,36.7f,39.7f,j%4==0?AmberEu:ShadowEu,j%4==0?5:0,p.x,p.z);
            }
        }
        void EuDuomo(){
            const int red=0xbd593a,trim=0x466861;
            EuNave(126,29,31,Ivory,red);
            foreach(int d in new[]{-1,1}){
                Drum(8,16,16,-1,29,Ivory,0,32,29*d);EuDome(32,29*d,16,29,44,red,8,true);
            }
            Drum(8,25,25,24,55,Ivory,0,32);
            for(int i=0;i<4;i++)Drum(8,25.5f,25.5f,38+i*5,39+i*5,trim,0,32);
            var a=Ring(8,25,55,0,1,32);
            for(int i=1;i<=8;i++){
                float u=i/8f;
                var b=Ring(8,25-21*u*u,55+42*u,0,1,32);
                Loft(a,b,red,0,false);
                for(int j=0;j<8;j++)Beam(a[j],b[j],.66f,Ivory);
                a=b;
            }
            Drum(8,4.5f,4.5f,96.8f,104,Ivory,0,32);Drum(8,4.5f,.74f,104,111,Ivory,0,32);
            EuCross(32,0,114.5f,4);
            Box(14,14,-3,84.7f,Ivory,0,-51,-31);
            for(int j=0;j<8;j++){
                float y=7+j*10.8f;
                Box(14.4f,14.4f,y,y+.9f,trim,0,-51,-31);
                if(j<4)continue;
                for(int i=-1;i<=1;i++)Box(2.14f,14.21f,y-9,y-.8f,ShadowEu,0,-51+i*3.15f,-31);
                Box(14.24f,7,y-9,y-.8f,ShadowEu,0,-51,-31);
                Box(14.49f,14.49f,y+.9f,y+1.13f,AmberEu,5,-51,-31);
            }
            if(!far)for(int j=-3;j<=3;j++){
                Box(.78f,.72f,-1,30,trim,0,-63,j*4.5f);
                Box(.8f,29,j*4+14,j*4+14.62f,trim,0,-63);
            }
        }
        void EuKoln(){
            const int grey=0x80796e;
            EuNave(139,31,43,grey,SlateEu);
            Box(31,84,-2,40,grey,0,18);
            Loft(Rect(32,85,40,18),Rect(.32f,85,61,18),SlateEu);
            Drum(8,4,.28f,58,108,SlateEu,0,18);
            for(int s=-1;s<=1;s+=2){
                float z=18*s;
                Box(24,24,-1,69,grey,0,-57,z);
                Loft(Rect(24,24,69,-57,z),Rect(19,19,95,-57,z),grey);
                Drum(8,11.2f,.3f,95,157.38f,0x464540,0,-57,z);
                for(int j=0;j<8;j++){
                    float a=j*Mathf.PI*.25f;
                    Beam(V(-57,0,z)+Polar(11.24f,95,a),V(-57,157,z),.56f,0xaba18b);
                    float x=-57+11*Mathf.Cos(a),y=z+11*Mathf.Sin(a);
                    Drum(6,2,.19f,82,109,EarthStone,0,x,y);
                    if(!far && j==0)for(int k=0;k<6;k++){
                        float r=11.6f-k*1.8f;
                        Drum(8,r,r-.18f,96+k*10,96.8f+k*10,EarthStone,0,-57,z);
                    }
                }
                foreach(int d in new[]{-1,1}){
                    for(int k=-2;k<=2;k++){
                        Box(.72f,3,6,65,ShadowEu,0,-57+12*d,z+k*4);
                        Box(3,.72f,6,65,ShadowEu,0,-57+k*4,z+12*d);
                    }
                }
                for(int j=0;j<4;j++)Box(25,25,22+16*j,23.4f+16*j,EarthStone,0,-57,z);
                Box(24.84f,24.84f,68,68.55f,AmberEu,5,-57,z);
                if(!far)for(int j=0;j<12;j++){
                    float x=-40+j*9.5f;
                    Drum(5,1.85f,.12f,26,45,grey,0,x,s*24);
                    Beam(V(x,25,24*s),V(x,43,15*s),1.16f,grey);
                }
            }
        }
        void EuBelem(){
            const int sand=0xd6c29e;
            Loft(Rect(33,32,-4,0,-6),Rect(30,29,9,0,-6),sand);
            Box(31,30,8.8f,9.66f,Ivory,0,0,-6);
            Box(14,14,0,27.94f,sand,0,0,10);
            for(int j=0;j<4;j++)Box(14.65f,14.66f,11+5.5f*j,11.5f+5.5f*j,Ivory,0,0,10);
            void turret(float x,float z,float y){
                Drum(8,1,1.68f,y-3,y-1,Ivory,0,x,z);
                Drum(8,1.68f,1.68f,y-1,y+1,sand,0,x,z);
                EuDome(x,z,1.69f,y+1,y+2.22f,Ivory,8);
            }
            foreach(int s in new[]{-1,1}){
                turret(7*s,3,27.78f);turret(7*s,17,27.78f);
                turret(15*s,8,10);turret(15*s,-20,10);
                for(int j=-2;j<=2;j++)for(int i=0;i<3;i++){
                    Box(1.24f,.25f,13+i*5.5f,15.7f+i*5.5f,i==1?AmberEu:ShadowEu,i==1?5:0,j*2.41f,10+7*s);
                    Box(.26f,1.34f,13+i*5.5f,15.7f+i*5.5f,ShadowEu,0,7*s,10+j*2.41f);
                }
                if(!far)for(int i=0;i<15;i++){
                    Box(.91f,.93f,9.65f,10.8f,Ivory,0,15*s,-20+i*2);
                    Box(.91f,.93f,9.65f,10.8f,Ivory,0,-14+i*2,14.5f*s-6);
                }
            }
            Box(12,2.8f,16.2f,17.64f,Ivory,0,0,2.24f);
        }
        void EuPaul(){
            EuNave(151,32,30,Ivory,SlateEu);
            Box(35,74,-2,35,Ivory,0,10);
            Drum(28,19,17,29,63,EarthStone,0,10);
            for(int j=0;j<32;j++){
                var p=Polar(19,0,j*Mathf.PI/16);EuPillar(p.x+10,p.z,38,54,1.06f);
            }
            Drum(32,20.42f,20.5f,54,56,Ivory,0,10);
            Drum(32,20.39f,20.39f,53.4f,54,AmberEu,5,10);
            Drum(32,18,18,62,66,Ivory,0,10);
            EuDome(10,0,18.4f,66,90,SlateEu,far?12:24,true);
            Drum(12,4.2f,4,89,99,Ivory,0,10);
            EuDome(10,0,4.45f,99,104,SlateEu,12);
            EuCross(10,0,111,8);
            foreach(int s in new[]{-1,1}){
                Box(13,14,-1,35,Ivory,0,-69,s*21);
                Drum(8,6,5.3f,34,47,0xc7bba1,0,-69,s*21);
                EuDome(-69,s*21,5.7f,47,54,SlateEu,12);
                Drum(8,2.2f,.17f,53,67,Ivory,0,-69,s*21);
                if(!far){
                    Beam(V(-74.68f,41,s*21),V(-74.93f,41,s*21),2.74f,Gold,0,16);
                    Beam(V(-74.92f,41,s*21),V(-75.02f,41,s*21),2.42f,ShadowEu,0,16);
                    Beam(V(-75.09f,41,s*21),V(-75.09f,43,s*21+.55f),.12f,AmberEu,5);
                    Beam(V(-75.09f,41,s*21),V(-75.09f,40.48f,s*21-1.34f),.15f,AmberEu,5);
                }
            }
            for(int k=-3;k<=3;k++)EuPillar(-80,k*4.35f,0,26,1.42f);
            Box(9,30,26,28,Ivory,0,-78);Loft(Rect(9,30,28,-78),Rect(9,.2f,36,-78),Ivory);
        }
        void EuGlories(){
            int n=far?16:36,rows=far?12:38;
            Vector3 P(float h,int j,float off=0){
                float t=Mathf.Clamp01((h-74)/70.44f);
                var p=Polar(19.7f*Mathf.Sqrt(Mathf.Max(.0001f,1-t*t))+off,h,-2*Mathf.PI*j/n);
                p.z*=.84f;return p;
            }
            for(int k=0;k<rows;k++){
                float a=k==0?-3:144.44f*k/rows,b=144.44f*(k+1)/rows;
                for(int j=0;j<n;j++){
                    int z=(j*73+k*17+j*k)%17;
                    bool red=k<rows*.42f;
                    int c=red?(z<7?0xbb6961:0x88494c):(z<6?0x527d96:0x416178);
                    Quad(P(a,j),P(a,j+1),P(b,j+1),P(b,j),c,0);
                    if(!far && k<rows-1){
                        Quad(P(b-.34f,j,.18f),P(b-.34f,j+1,.18f),P(b,j+1,.18f),P(b,j,.18f),red?0xff6753:0x4aaefa,5);
                        GlassQuad(P(a,j,.36f),P(a,j+1,.36f),P(b,j+1,.36f),P(b,j,.36f),0x8ba3ad);
                    }else if(far && z==2)Quad(P(a,j,.12f),P(a,j+1,.12f),P(b,j+1,.12f),P(b,j,.12f),red?0xf37663:0x6fb8ed,5);
                }
            }
        }
        void EuMarco(){
            Box(12,12,-2,54,0xac5936);
            for(int s=-1;s<=1;s+=2)for(int i=-2;i<=2;i++){
                Box(.93f,.48f,1,53,0x7e402b,0,i*1.92f,s*6);
                Box(.48f,.93f,1,53,0x7e402b,0,s*6,i*1.92f);
            }
            Box(13,13,54,56,Ivory);Box(8,8,56,69,ShadowEu);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<=5;j++){
                    EuPillar(5.66f*s,(j-2.5f)*2.24f,56,69,.49f);
                    if(j>0 && j<5)EuPillar((j-2.5f)*2.24f,5.66f*s,56,69,.48f);
                }
                if(!far)for(int j=-2;j<=2;j++)EuArch(j*2.24f,s*5.58f,67.8f,1.12f,.8f,Ivory);
            }
            Box(13,13,69,70,Ivory);Box(11.8f,11.8f,70,75,Ivory);Box(12,12,70,70.43f,AmberEu,5);
            Loft(Rect(13,13,75),Rect(.47f,.47f,95.9f),0x568073);
            Drum(6,.58f,.29f,95,98.6f,Gold,5);
            for(int s=-1;s<=1;s+=2)Beam(V(0,96,0),V(1.8f*s,97.6f,0),.29f,Gold);
        }
    }
}
