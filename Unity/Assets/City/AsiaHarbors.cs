using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] AsiaHarborsSet={
            new Mark("ArtScience","ArtScience Museum",1.28614,103.85923,49,60,-15),
            new Mark("SingaporeFlyer","Singapore Flyer",1.28939,103.86322,61,165,57),
            new Mark("SupertreeGrove","Supertree Grove",1.28207,103.86400,77,50),
            new Mark("TokyoMetroGov","Tokyo Metropolitan Government Building",35.689502,139.691710,55,243.4f,-79),
            new Mark("Sensoji","Sensō-ji Temple",35.71472,139.79675,27,29.4f,-5),
            new Mark("ShinjukuPark","Shinjuku Park Tower",35.68548,139.69077,62,235,11)
        };
        bool BuildAsiaHarbors(){
            switch(l.Id){
                case "ArtScience":LotusGalleries();break;
                case "SingaporeFlyer":BayWheel();break;
                case "SupertreeGrove":GardenSpans();break;
                case "TokyoMetroGov":TokyoHall();break;
                case "Sensoji":KannonHall();break;
                case "ShinjukuPark":ParkHyatt();break;
                default:return false;
            }
            return true;
        }

        void LotusGalleries(){
            const int ivory=0xf3f0e9;
            Drum(36,42,42,-2,.5f,0x4e818b);
            Drum(24,18,21,.5f,3,Pale);
            Drum(24,11,13,3,13,Glass,3);
            int rows=far?7:16,cols=far?4:8;
            float[] heights={49,57,60,56,47,39,35,33,34,40};
            for(int i=0;i<10;i++){
                float az=i*Mathf.PI/5,h=heights[i];
                Vector3 Skin(float t,float side,bool lower){
                    float angle=az+side*(.316f-.141f*t*t);
                    float radius=6+(29+h*.21f)*Mathf.Sin(t*1.31f);
                    float roof=13+(h-13)*t*t-2.1f*side*side*t;
                    float thickness=(5+10*Mathf.Sin(t*2.35f))*(1-.73f*side*side);
                    return Polar(radius,roof-(lower?thickness:0),angle);
                }
                Beam(Polar(10,1,az),Polar(29,11,az),.88f,Pale);
                for(int j=0;j<rows;j++){
                    float t=(float)j/rows,u=(j+1f)/rows;
                    for(int k=0;k<cols;k++){
                        float a=-1+2f*k/cols,b=a+2f/cols;
                        Quad(Skin(t,a,false),Skin(t,b,false),Skin(u,b,false),Skin(u,a,false),ivory);
                        Quad(Skin(t,a,true),Skin(u,a,true),Skin(u,b,true),Skin(t,b,true),0xc7d0d4);
                        if(j==rows-1){
                            GlassQuad(Skin(u,a,false),Skin(u,b,false),Skin(u,b,true),Skin(u,a,true),0x55727d);
                            if(!far)Beam(Skin(u,a,false),Skin(u,a,true),.106f,Steel);
                        }
                    }
                    for(int s=-1;s<=1;s+=2){
                        Quad(Skin(t,s,false),Skin(u,s,false),Skin(u,s,true),Skin(t,s,true),ivory);
                        if(!far)Beam(Skin(t,s,false),Skin(u,s,false),.115f,White,0,4);
                    }
                }
            }
            Drum(24,5.85f,5.85f,.5f,1.2f,0x8dd2e4,5);
            if(!far)for(int i=0;i<24;i++){
                var p=Polar(5.85f,0,i*Mathf.PI/12);
                Beam(p+Vector3.up,p+Vector3.up*12.8f,.042f,0x97cbd0);
            }
        }

        void BayWheel(){
            int n=far?56:112;
            Vector3 Rim(float j,float radius,float z){
                float a=j*2*Mathf.PI/n;
                return V(radius*Mathf.Cos(a),88+radius*Mathf.Sin(a),z);
            }
            Box(91,68,-2,9,Glass,3);
            Box(93,69,9,10,Pale);
            for(int side=-1;side<=1;side+=2){
                for(int s=-1;s<=1;s+=2)
                    Beam(V(31*s,8,25*side),V(0,88,10*side),1.65f,White,0,far?5:12);
                for(int j=0;j<n;j++){
                    var a=Rim(j,72.5f,1.9f*side);
                    var b=Rim(j+1,72.5f,1.9f*side);
                    Beam(a,b,.36f,White,0,4);
                    if(!far)Beam(a,Rim(j%2==0?j:j+1,75,0),.17f,Steel,0,3);
                    if(j%(n/28)==0)Beam(a,V(0,88,8*side),far?.115f:.078f,Steel,0,3);
                }
            }
            Beam(V(0,88,-12),V(0,88,12),3.3f,White,0,16);
            for(int j=0;j<n;j++)Beam(Rim(j,75,0),Rim(j+1,75,0),.25f,0x99cde5,5,4);
            for(int k=0;k<28;k++){
                var p=Rim(k*n/28,75,0);
                Beam(p-Vector3.forward*3.5f,p+Vector3.forward*3.5f,1.94f,0x6399a9,3,far?6:12);
                for(int s=-1;s<=1;s+=2){
                    var c=p+Vector3.forward*(3.48f*s);
                    Beam(c,c+Vector3.forward*.06f,1.78f,White,0,far?6:12);
                    if(!far)for(int j=0;j<12;j++){
                        Vector3 Hoop(int q)=>c+V(1.86f*Mathf.Cos(q*Mathf.PI/6),1.86f*Mathf.Sin(q*Mathf.PI/6),0);
                        Beam(Hoop(j),Hoop(j+1),.08f,White,0,3);
                    }
                }
                if(!far)Box(3.38f,6.86f,p.y-1.24f,p.y-1.06f,0xffcb82,5,p.x);
            }
        }

        void GardenSpans(){
            void Tree(float x,float z,float h){
                int n=far?6:14;
                float r=h*.34f;
                Drum(n,4.12f,2.18f,-2,h*.57f,0x425c35,0,x,z);
                Drum(n,2.18f,r*.49f,h*.57f,h*.82f,0x658135,0,x,z);
                Drum(n,r*.54f,r*.53f,h*.82f,h*.84f,0xc982cc,5,x,z);
                Vector3 Tip(float ang)=>V(x,0,z)+Polar(r,h-.28f,ang);
                for(int j=0;j<n;j++){
                    float a=2*Mathf.PI*j/n,b=2*Mathf.PI*(j+1)/n;
                    var basePt=V(x,0,z);
                    var waist=basePt+Polar(2.8f,h*.57f,a+.25f);
                    var fork=basePt+Polar(.54f*r,h*.86f,a);
                    Beam(basePt+Polar(5,0,a),waist,.28f,0x774353,0,3);
                    Beam(waist,fork,.26f,0xaa4b74,0,3);
                    Beam(fork,Tip(a),.21f,0x9c4469,0,3);
                    Beam(fork,Tip(b),.12f,0xd956af,5,3);
                    if(!far){
                        Beam(waist,basePt+Polar(r*.54f,h*.86f,b),.11f,0xbc7380,0,3);
                        Beam(fork,Tip((a+b)/2),.17f,0xb15a7e,0,3);
                        Beam(Tip(a),Tip(b),.083f,0xf1ace8,5,3);
                    }
                }
            }
            Tree(-7,-14,50);Tree(18,28,42);Tree(-18,40,35);Tree(-46,25,39);
            Tree(14,-46,34);Tree(44,-26,32);Tree(-56,-19,38);Tree(56,19,38);
            Tree(28,58,29);Tree(-37,-49,27);Tree(-5,-66,25);Tree(55,49,28);
            Drum(20,9,10,40,43,Glass,3,-7,-14);
            Drum(20,10.5f,10.5f,43,43.6f,White,0,-7,-14);
            int steps=far?12:36;
            Vector3 Walk(float t)=>V((t-.5f)*112,22,(t-.5f)*38+21*Mathf.Sin(t*Mathf.PI));
            for(int i=0;i<steps;i++){
                Vector3 a=Walk((float)i/steps),b=Walk((i+1f)/steps);
                var w=Vector3.Cross(Vector3.up,b-a).normalized*1.18f;
                Quad(a+w,a-w,b-w,b+w,0xd99938);
                if(!far)for(int s=-1;s<=1;s+=2){
                    Beam(a+w*s+Vector3.up,b+w*s+Vector3.up,.084f,Gold,5,3);
                    Beam(a+w*s,a+w*s+Vector3.up,.052f,Steel,0,3);
                }
            }
        }

        void TokyoHall(){
            const int stone=0xadaea7,blue=0x526779;
            Box(110,46,-2,17,stone,15);
            Box(98,34,16,146,blue,3);
            Box(102,37,142,147,stone);
            for(int side=-1;side<=1;side+=2){
                float x=32.5f*side;
                Drum(8,22.2f,22.2f,13,201,blue,3,x);
                Drum(8,22.8f,22.8f,199,204,stone,0,x);
                Drum(8,19.7f,19.7f,204,225,Glass,3,x);
                Drum(8,20.2f,20.2f,224,226,stone,0,x);
                for(int s=-1;s<=1;s+=2){
                    Box(9,27,224,241,stone,15,x+s*11);
                    Box(5,6,222,238,stone,15,x,13*s);
                    Box(4,4,229,243.4f,stone,0,x+s*13,7*s);
                }
                Box(31,28,238,241.8f,stone,0,x);
                for(int i=0;i<8;i++){
                    float a=i*Mathf.PI/4;
                    var p=Polar(21.65f,0,a)+V(x,0,0);
                    Box(2.1f,3,13,206,stone,0,p.x,p.z,a);
                    if(far)continue;
                    var q=Polar(19.6f,0,a)+V(x,0,0);
                    Box(1.1f,1.4f,204,225,stone,0,q.x,q.z,a);
                    for(int k=0;k<33;k++){
                        float y=20+5.46f*k;
                        var r=Polar(22.3f,y,a)+V(x,0,0);
                        var t=Polar(22.3f,y,a+.7853982f)+V(x,0,0);
                        Quad(r,r+Vector3.up*.76f,t+Vector3.up*.76f,t,stone);
                        if((k+i)%7==0)Beam(r,t,.15f,0xffd58d,5,3);
                    }
                }
                for(int j=-3;j<=3;j++){
                    Box(1.68f,1.83f,15,146,stone,0,j*4.4f,17*side);
                    if(!far)for(int k=0;k<5;k++)Box(2.8f,2,23+k*25,34+k*25,stone,0,j*4.4f,17*side);
                }
            }
            if(!far)for(int k=0;k<24;k++)Box(96,35,20+k*5,20.7f+k*5,stone);
        }

        void ParkHyatt(){
            const int granite=0xa4aba4;
            Box(75,114,-2,26,granite,15);
            for(int i=-1;i<=1;i++){
                float x=-12*i,z=39*i,h=i<0?235:i==0?209:182;
                Box(45,40,25,h-26,Glass,3,x,z);
                Box(46,41,h-32,h-28,granite,0,x,z);
                Box(39,35,h-26,h-18,0x588492,3,x,z);
                Loft(Rect(42,38,h-18,x,z),Rect(3,3,h,x,z),0x517880,3);
                for(int s=-1;s<=1;s+=2){
                    for(int t=-1;t<=1;t+=2){
                        Box(3.8f,3.8f,20,h-19,granite,0,x+s*21,z+18*t);
                        Beam(V(x+s*21,h-18,z+t*19),V(x+s*1.5f,h-.33f,z+t*1.5f),.24f,Steel);
                    }
                    Box(4,42,26,h-27,granite,15,x+s*15,z);
                    Box(47,3,25,h-27,granite,15,x,z+s*13);
                    if(far)continue;
                    for(int j=-5;j<=5;j++){
                        Box(.59f,.55f,27,h-26,granite,0,x+j*3.64f,z+s*20.1f);
                        Box(.55f,.6f,27,h-26,granite,0,x+s*22.6f,z+j*3.19f);
                    }
                    for(int j=-3;j<=3;j++)
                        Beam(V(x+j*5,h-18,z+s*19),V(x+j*.35f,h-.23f,z+s*1.5f),.115f,Steel);
                }
                if(!far)for(float y=27;y<h-32;y+=4.2f)
                    Box(45.6f,40.6f,y,y+.8f,granite,0,x,z);
                Box(42.5f,38.5f,h-18.4f,h-18,0xffcf83,5,x,z);
            }
        }

        void KannonHall(){
            const int lacquer=0xc03b22,tiles=0x56626b;
            Box(40,37,-2,2.8f,Pale);
            Box(30,27,2.8f,13,0x6d3224,15);
            for(int i=0;i<12;i++)Box(16,6-i*.43f,.1f,i*.24f+.28f,Pale,0,0,-21.5f+i*.215f);
            for(int s=-1;s<=1;s+=2){
                for(int j=-4;j<=4;j++){
                    Drum(8,.49f,.43f,2.7f,13,lacquer,0,j*4.26f,16.1f*s);
                    if(!far){
                        Box(2.6f,1.6f,11,11.5f,White,0,j*4.26f,16.1f*s);
                        Box(1.5f,2,11.5f,12.75f,lacquer,0,j*4.26f,16.1f*s);
                    }
                }
                for(int j=-3;j<=3;j++)Drum(8,.47f,.43f,2.7f,13,lacquer,0,17*s,j*4);
                Box(40,1,11,12,lacquer,0,0,16*s);
                Box(1,35,11,12,lacquer,0,17*s);
            }
            Box(37,35,12,14,White);
            int n=far?10:32,rows=far?4:9;
            for(int s=-1;s<=1;s+=2){
                Vector3 Roof(float t,float u)=>V(u*(22.4f-9.3f*t),13+15.8f*t*t+1.8f*u*u*u*u*(1-t),s*(1-t)*21);
                for(int j=0;j<n;j++){
                    float a=2f*j/n-1,b=a+2f/n;
                    for(int k=0;k<rows;k++){
                        float t=(float)k/rows,v=(k+1f)/rows;
                        var p=Roof(t,a);var q=Roof(v,a);
                        Quad(p,q,Roof(v,b),Roof(t,b),tiles);
                        if(!far)Beam(p,q,.082f,0x768087,0,3);
                        if(j==0 || j==n-1){
                            float edge=j==0?-1:1;
                            Quad(Roof(t,edge),Roof(v,edge),V(edge*13.1f,14,s*(1-v)*21),V(edge*13.1f,14,s*(1-t)*21),White);
                            Beam(Roof(t,edge),Roof(v,edge),.3f,tiles);
                        }
                    }
                    Beam(Roof(0,a),Roof(0,b),.38f,lacquer);
                    if(!far)Beam(Roof(0,a),V(16*a,11.74f,15*s),.149f,lacquer);
                }
            }
            Box(27.4f,1.1f,28.47f,29.4f,tiles);
            Loft(Rect(15,8,12,0,-19),Rect(1,8,16,0,-19),tiles);
            Ball(0,8.8f,-19,2.25f,2.97f,0xd44225,0,far?6:12);
            for(int s=-1;s<=1;s+=2){
                Drum(10,.47f,.44f,1,12,lacquer,0,s*6,-22);
                Drum(12,1.37f,1.37f,8.6f+2.7f*s,9.1f+2.7f*s,Gold,0,0,-19);
            }
            if(!far)for(int i=-3;i<=3;i++){
                Box(2.98f,.12f,4,9,0xffc385,5,i*4.24f,-13.6f);
                for(int j=-3;j<=3;j++)Box(.08f,.15f,4,9,lacquer,0,i*4.24f+j*.44f,-13.7f);
            }
        }
    }
}
