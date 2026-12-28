using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Local +Z faces the primary street entrance.
        static readonly Mark[] NYCultureSet={
            new Mark("StPatrickNY","St. Patrick’s Cathedral, New York",40.758503,-73.976130,63,100.4f,61.1f),
            new Mark("WashingtonArch","Washington Square Arch",40.731238,-73.997098,11,23.47f,-28.9f),
            new Mark("NYLibrary","New York Public Library, Schwarzman Building",40.753193,-73.982221,73,38.18f,-118.9f),
            new Mark("GuggenheimNY","Solomon R. Guggenheim Museum",40.783011,-73.958887,36,41.59f,61.1f),
            new Mark("RadioCity","Radio City Music Hall",40.759914,-73.979466,54,123.73f,61.1f)
        };
        bool BuildNYCulture(){
            switch(l.Id){
                case "StPatrickNY":Patricks();break;
                case "WashingtonArch":WashingtonSquare();break;
                case "NYLibrary":Schwarzman();break;
                case "GuggenheimNY":Wright();break;
                case "RadioCity":MusicHall();break;
                default:return false;
            }
            return true;
        }
        const int MarbleNY=0xe4dccb, GreyNY=0xb4aa99, WarmNY=0xffcf87;
        void NYRound(float x,float h,float z,float r,int c,int sides=16){
            var o=V(x,h,z);
            Vector3 pt(int i)=>o+V(Mathf.Cos(2*Mathf.PI*i/sides)*r,Mathf.Sin(2*Mathf.PI*i/sides)*r,0);
            for(int i=0;i<sides;i++)m.Tri(World(o),World(pt(i)),World(pt(i+1)),c);
        }
        void Patricks(){
            const int slate=0x597579,shadow=0x474441;
            void Gable(float x,float z,float y,float top,float w,float d,int c){
                Loft(Rect(w,d,y,x,z),Rect(.15f,d,top,x,z),c);
            }
            void Lancet(float x,float z,float y,float h,float w){
                Box(w,.28f,y,y+h*.73f,shadow,0,x,z);
                Gable(x,z,y+h*.73f,y+h,w,.28f,shadow);
                for(int s=-1;s<=1;s+=2){
                    Beam(V(x+s*w*.52f,y+h*.72f,z+.23f),V(x,y+h+.24f,z+.23f),.19f,MarbleNY);
                    if(!far)Box(.18f,.33f,y,y+h*.79f,MarbleNY,0,x+s*w*.22f,z+.14f);
                }
                Box(w*.07f,.12f,y,y+h*.76f,WarmNY,5,x,z+.19f);
            }
            Box(34,91,-2,21,MarbleNY,15,0,5);
            Box(19,88,20,33,Limestone,15,0,5);
            Gable(0,5,33,42,21,90,slate);
            Box(46,17,-2,30,MarbleNY,0,0,-14);
            Loft(Rect(46,19,30,0,-14),Rect(46,.12f,41,0,-14),slate);
            Drum(12,13,13,-2,22,Limestone,0,0,-41,1.33f);
            Drum(12,13.5f,1,22,34,slate,0,0,-41,1.34f);
            for(int s=-1;s<=1;s+=2){
                float x=15*s;
                Box(10.3f,14,-2,41,Limestone,15,x,51);
                Drum(8,5.48f,5,41,57,MarbleNY,0,x,51);
                Drum(8,5.18f,.17f,57,98, GreyNY,0,x,51);
                Drum(6,.16f,.08f,98,100.4f,Gold,0,x,51);
                Box(1.7f,.22f,99.4f,99.6f,Gold,0,x,51);
                Lancet(x,58,1,15,6);Lancet(x,58,20,16,6);
                if(!far){
                    Box(10.84f,14.5f,18,18.8f,GreyNY,0,x,51);
                    Box(10.84f,14.5f,39,39.8f,MarbleNY,0,x,51);
                    for(int s2=-1;s2<=1;s2+=2){
                        float u=x+s2*3.1f;
                        Beam(V(u,10.72f,58.56f),V(x,16.9f,58.56f),.29f,GreyNY);
                        Beam(V(u,30.72f,58.56f),V(x,37.56f,58.56f),.3f,MarbleNY);
                        Drum(6,.72f,.4f,11,18,Limestone,0,u,58.4f);
                        Drum(6,.61f,.03f,18,23,MarbleNY,0,u,58.4f);
                        Box(2.5f,.4f,.1f,7,0x634734,0,x+1.31f*s2,58.27f);
                    }
                    for(int k=-3;k<=3;k++){
                        float u=x+k*1.13f;
                        Drum(6,.31f,.4f,37,39.12f,GreyNY,0,u,58.27f);
                        Drum(5,.46f,.09f,39.12f,41.2f,MarbleNY,0,u,58.27f);
                    }
                }
                for(int j=0;j<8;j++){
                    float a=j*Mathf.PI/4;
                    var p=V(x,0,51)+Polar(5.33f,0,a);
                    Beam(p+Vector3.up*57,V(x,98,51),.24f,MarbleNY,0,4);
                    Box(.45f,2.19f,43,55,shadow,0,p.x,p.z,a);
                    if(!far){
                        Beam(p+Vector3.up*59,V(x,89,51)+Polar(1.21f,0,a),.42f,MarbleNY,0,6);
                        for(int k=0;k<6;k++){
                            float r=4.88f-k*.61f;
                            var tooth=V(x,60+k*4.66f,51)+Polar(r+.18f,0,a);
                            Drum(5,.45f,.035f,tooth.y,tooth.y+1.46f,MarbleNY,0,tooth.x,tooth.z);
                        }
                        Drum(6,.83f,.09f,55,64,MarbleNY,0,p.x,p.z);
                        Beam(p+Vector3.up*41,p+Vector3.up*55,.2f,MarbleNY);
                    }
                }
                for(int k=0;k<4;k++){
                    float u=x+(k%2==0?5:-5),z=k<2?57:45;
                    Box(1.84f,2.41f,-1,37,MarbleNY,0,u,z);
                    Drum(6,1.22f,.08f,37,48,MarbleNY,0,u,z);
                    if(!far)for(int j=1;j<5;j++)Box(2.32f,2.93f,j*8,j*8+.6f,GreyNY,0,u,z);
                }
                for(int j=0;j<11;j++){
                    float z=-36+j*7.7f;
                    if(Mathf.Abs(z+14)<10)continue;
                    Box(3,1.43f,-1,22,Limestone,0,17*s,z);
                    Drum(5,1.41f,.06f,22,27,MarbleNY,0,s*17,z);
                    Beam(V(s*17,22,z),V(s*9.45f,31,z),.78f,MarbleNY);
                    Box(.39f,3.84f,6,18,shadow,0,s*17,z+3.7f);
                    Box(.39f,4,23,31,shadow,0,s*9.5f,z+3.7f);
                    if(!far)for(int t=1;t<=3;t++)
                        Box(.54f,.25f,6,18,MarbleNY,0,s*17,z+1.7f+t);
                }
                Beam(V(10*s,34,57),V(0,46,57),.61f,MarbleNY);
                Beam(V(9*s,13,59),V(0,27,59),.57f,MarbleNY);
            }
            Box(21,9,-1,34,MarbleNY,15,0,52.3f);
            Gable(0,52,34,46,21,9.6f,MarbleNY);
            Lancet(0,56.93f,0,22,13);
            Box(6,.49f,.1f,9,0x5e4934,0,0,57.3f);
            if(!far){
                for(int k=-2;k<=2;k++){
                    float x=1.28f*k;
                    Box(.1f,.24f,.1f,9,0x987658,0,x,57.64f);
                    Beam(V(x,9,57.45f),V(0,19.54f,57.45f),.12f,MarbleNY);
                }
                for(int k=0;k<4;k++)for(int s=-1;s<=1;s+=2){
                    float u=(3.7f+1.02f*k)*s;
                    Drum(8,.4f,.33f,0,11+k*.6f,GreyNY,0,u,57.76f);
                    Beam(V(u,11+k*.6f,57.76f),V(0,19.6f+k*1.68f,57.76f),.32f,MarbleNY);
                }
                for(int k=-3;k<=3;k++)if(k!=0){
                    float x=k*2.7f,h=23.7f-Mathf.Abs(k)*2.66f;
                    Drum(5,.64f,.19f,h-1,h+2.49f,MarbleNY,0,x,59);
                }
            }
            NYRound(0,31,57,7.95f,GreyNY,32);
            NYRound(0,31,57.1f,7.23f,shadow,32);
            for(int j=0;j<(far?8:16);j++){
                float a=j*Mathf.PI/(far?4:8);
                var v=V(Mathf.Cos(a),Mathf.Sin(a),0);
                Beam(V(0,31,57.3f)+v*1.5f,V(0,31,57.3f)+v*7.5f,.17f,MarbleNY);
                if(!far){
                    var p=V(0,31,57.29f)+v*5.6f;
                    NYRound(p.x,p.y,p.z,1.11f,MarbleNY,10);
                    NYRound(p.x,p.y,p.z+.05f,.84f,0x70534b,10);
                }
            }
            NYRound(0,31,57.39f,1.7f,MarbleNY);
            Box(.25f,.25f,46,48,Gold,0,0,52);
            Box(2,.25f,47.1f,47.4f,Gold,0,0,52);
        }
        void Schwarzman(){
            Box(119,61,-2,24,MarbleNY,15,0,-9);
            Box(114,24,24,34,Limestone,0,0,-29);
            Loft(Rect(116,25,34,0,-29),Rect(116,13,38.18f,0,-29),0x838c87);
            Box(119.8f,62,23.3f,24.6f,Limestone,0,0,-9);
            Box(47,10,0,30,Limestone,0,0,26);
            Box(45,.6f,4,24,0x6e655d,0,0,31);
            Box(48,14,25,31,MarbleNY,15,0,37);
            Box(49,15,26.8f,27.9f,GreyNY,0,0,37);
            Box(49,15,30.6f,31.27f,Limestone,0,0,37);
            for(int i=0;i<12;i++)Box(45,19-i*.91f,-1,.32f+i*.33f,MarbleNY,0,0,45-i*.44f);
            for(int j=-1;j<=1;j++){
                float x=14*j;
                EuArch(x,37,19.8f,5.2f,12,MarbleNY);
                Box(5.5f,.82f,4,15,0x48352b,0,x,31.21f);
                Box(6.6f,.8f,15,15.72f,MarbleNY,0,x,31.21f);
                if(!far){
                    for(int j2=-2;j2<=2;j2++){
                        Box(.16f,.21f,4,15,Bronze,0,x+j2*1.27f,31.69f);
                        Box(.19f,.28f,15.72f,21.9f,Limestone,0,x+j2*1.57f,31.42f);
                    }
                    for(int h=1;h<5;h++)Box(5.41f,.17f,4+h*2.16f,4.23f+h*2.16f,Bronze,0,x,31.68f);
                    for(int h=0;h<7;h++)Box(9.6f,.11f,16+h*.87f,16.2f+h*.87f,GreyNY,0,x,31.36f);
                }
                for(int s=-1;s<=1;s+=2){
                    float u=x+s*6.13f;
                    Box(1.86f,10,4,25,MarbleNY,0,u,36.75f);
                    EuPillar(u,42.8f,5,25.2f,1.02f,MarbleNY);
                    Box(2.52f,3,4,6.25f,Limestone,0,u,42.6f);
                    Box(2.45f,2.6f,23.31f,23.69f,WarmNY,5,u,42.91f);
                    if(!far){
                        Drum(7,.82f,.5f,27.7f,30.08f,Limestone,0,u,44);
                        Ball(u,30.33f,44,.39f,.52f,Limestone,0,6);
                        for(int k=0;k<5;k++){
                            var b=Polar(.94f,0,k*.65f);
                            Beam(V(u+b.x,6.23f,42.8f+b.z),V(u+b.x*.83f,23,42.8f+b.z*.83f),.083f,GreyNY,0,4);
                        }
                    }
                }
            }
            for(int s=-1;s<=1;s+=2){
                Box(36,16,0,24,MarbleNY,15,41.5f*s,26);
                Box(36.4f,16.52f,22.4f,24.4f,Limestone,0,41.5f*s,26);
                for(int j=0;j<6;j++){
                    float u=(26.8f+j*5.8f)*s;
                    Box(2.79f,.52f,6,16,0x4a5052,0,u,34);
                    NYRound(u,16,34.23f,1.39f,0x4a5052);
                    Box(3.34f,.93f,5.52f,6, GreyNY,0,u,34);
                    Box(.23f,.58f,6,16.9f,MarbleNY,0,u,34);
                    if(!far)for(int t=0;t<4;t++)Box(2.7f,.59f,7+t*2.44f,7.16f+t*2.44f,GreyNY,0,u,34);
                }
                float x=19*s;
                Box(3.81f,6,0,3.41f,Limestone,0,x,53);
                Box(4.17f,6.51f,3.41f,4.04f,MarbleNY,0,x,53);
                int n=far?4:8;
                Ball(x,4.84f,52,.98f,.92f,MarbleNY,0,n,1.95f);
                Ball(x,5.72f,53.66f,1.13f,1.45f,Limestone,0,n);
                Ball(x,6.29f,54.37f,.84f,.93f,MarbleNY,0,n);
                Ball(x,6,55.09f,.55f,.46f,MarbleNY,0,n);
                for(int k=-1;k<=1;k+=2)Ball(x+k*.61f,4.4f,54.5f,.42f,.39f,MarbleNY,0,n,3.25f);
            }
            for(int j=-9;j<=9;j++){
                float x=j*5.87f;
                if(!far){
                    Box(3.82f,7.54f,34,35.4f,0x747a74,0,x,-29);
                    Box(.34f,.72f,27.8f,30.69f,GreyNY,0,j*2.52f,44);
                }
                Box(3.79f,.52f,15,28,0x4e5252,0,x,-41);
                NYRound(x,28,-41.26f,1.89f,0x4e5252);
                Box(.28f,.63f,16,29,MarbleNY,0,x,-41);
            }
        }
        void Wright(){
            const int cream=0xf2ecdf;
            Box(42,8,-1,41.59f,0xd9cec0,0,0,-15);
            for(int i=0;i<9;i++){
                float y=7+i*3.44f;
                Box(27,.33f,y,y+1.09f,0x605c55,0,6,-10.99f);
                Box(.3f,5,y,y+1.09f,0x605c55,0,21,-14);
            }
            Box(55,18,-1,5,0x4b5556,0,0,1);
            Box(54,25,5,9.1f,cream,0,0,3.64f);
            Drum(20,9.67f,10.8f,9,16,cream,0,19,3);
            Drum(20,10.8f,10.8f,16,17.22f,Dark,0,19,3);
            Drum(20,11,11,17.22f,18,cream,0,19,3);
            for(int i=-3;i<=3;i++)Drum(6,.44f,.44f,0,5,cream,0,6.3f*i,14);
            Box(31,.36f,5.37f,5.51f,WarmNY,5,7,16.2f);
            // Uninterrupted spiral ribbon with a real reveal under each lip.
            // The spiral begins at -90 degrees. Matching the annular base
            // at an integer meridian keeps their lower rims from crossing.
            int n=far?20:48;
            Vector3 P(int i,float dr,float dy){
                float t=i/(float)n;
                return Polar(12.5f+t*1.18f+dr,4.68f+t*3.99f+dy,t*2*Mathf.PI-Mathf.PI*.5f)+V(-11,0,1);
            }
            Drum(n,12.41f,17.36f,4.86f,25.5f,0x77736b,0,-11,1);
            Drum(n,13.08f,13.48f,4.8f,9.33f,cream,0,-11,1);
            for(int i=0;i<5*n;i++){
                Quad(P(i,0,0),P(i,.52f,3.4f),P(i+1,.52f,3.4f),P(i+1,0,0),cream);
                Quad(P(i,0,0),P(i+1,0,0),P(i+1,-1.62f,0),P(i,-1.62f,0),GreyNY);
            }
            Drum(n,18.67f,19.04f,25.1f,28.1f,cream,0,-11,1);
            Drum(n,9,7,28.1f,28.96f,Glass,3,-11,1);
            if(!far)for(int i=0;i<12;i++)
                Beam(V(-11,29,1),V(-11,28.25f,1)+Polar(8,0,i*Mathf.PI/6),.1f,cream);
        }
        void MusicHall(){
            // Sixth Avenue tower and the lower auditorium are separate NYC
            // footprints. The wraparound marquee turns onto West 50th.
            Box(61,70,-1,35.13f,Limestone,2,0,-19);
            Box(61,38,-1,31,MarbleNY,15,0,35);
            Box(55,34,31,91,Limestone,2,0,34);
            Box(48,31,91,114,Limestone,2,0,34);
            Box(39,27,114,123.73f,Limestone,2,0,34);
            if(!far){
                NYFrame(55,34,32,91,17,MarbleNY,.57f,0,34);
                NYFrame(48,31,91,114,15,MarbleNY,.55f,0,34);
            }
            for(int j=-8;j<=8;j++){
                Box(1.76f,.51f,2,29,0x554f4b,0,j*3.42f,54);
                if(!far)for(int k=0;k<6;k++)Box(1.8f,.64f,4+k*4,5+k*4,GreyNY,0,j*3.42f,54);
            }
            if(!far)for(int j=0;j<10;j++){
                float z=19+j*3.5f;
                Box(.49f,1.79f,1,29,0x45464a,0,-30.5f,z);
                for(int k=0;k<6;k++)Box(.62f,1.8f,4+k*4,5+k*4,GreyNY,0,-30.5f,z);
            }
            Box(39,.88f,0,6,0x3e3533,0,-10.9f,54);
            Box(41,6,6,10,0x233863,0,-11,56.6f);
            Box(6,26,6,10,0x233863,0,-33,43);
            Drum(16,4,4,6,10,0x233863,0,-32,55.57f);
            Box(40,.51f,7,9.65f,MarbleNY,0,-11,59.44f);
            Box(.44f,24,7,9.65f,MarbleNY,0,-36,42);
            for(int i=0;i<2;i++){
                Box(41,.6f,6.1f+i*3.65f,6.28f+i*3.65f,WarmNY,5,-11,59.46f);
                Box(.54f,26,6.1f+i*3.65f,6.28f+i*3.65f,WarmNY,5,-36,43);
            }
            if(far)return;
            for(int i=0;i<12;i++)Box(.28f,1,0,6,Bronze,0,-29+i*3,54.39f);
            for(int k=0;k<2;k++){
                for(int j=0;j<10;j++){
                    Vector3 Pt(float x,float y){
                        float u=j*2.16f+x;
                        return k==0?V(-.88f-u,7.51f+y,59.86f):V(-36.34f,7.51f+y,52.5f-u);
                    }
                    void Stroke(float x,float y,float u,float v){
                        Beam(Pt(x,y),Pt(u,v),.158f,0xde3123,5,5);
                    }
                    void Curve(float x,float y,float rx,float ry,float start,float sweep){
                        for(int i=0;i<12;i++){
                            float a=start+sweep*i/12,b=start+sweep*(i+1)/12;
                            Stroke(x+Mathf.Cos(a)*rx,y+Mathf.Sin(a)*ry,x+Mathf.Cos(b)*rx,y+Mathf.Sin(b)*ry);
                        }
                    }
                    const float pi=Mathf.PI;
                    switch("RADIO CITY"[j]){
                        case 'R': Stroke(0,0,0,1.67f);Stroke(0,1.67f,.71f,1.67f);
                            Curve(.71f,1.23f,.46f,.44f,-pi/2,pi);Stroke(0,.79f,.71f,.79f);Stroke(.56f,.79f,1.19f,0);break;
                        case 'A': Stroke(0,0,.63f,1.67f);Stroke(.63f,1.67f,1.26f,0);Stroke(.21f,.56f,1.05f,.56f);break;
                        case 'D': Stroke(0,0,0,1.67f);Stroke(0,0,.47f,0);Stroke(0,1.67f,.47f,1.67f);
                            Curve(.47f,.835f,.83f,.835f,-pi/2,pi);break;
                        case 'I': Stroke(.62f,0,.62f,1.67f);break;
                        case 'O': Curve(.64f,.835f,.72f,.835f,0,2*pi);break;
                        case 'C': Curve(.64f,.835f,.72f,.835f,.69f,2*pi-1.38f);break;
                        case 'T': Stroke(0,1.67f,1.39f,1.67f);Stroke(.69f,1.67f,.69f,0);break;
                        case 'Y': Stroke(0,1.67f,.66f,.8f);Stroke(.66f,.8f,1.32f,1.67f);Stroke(.66f,.8f,.66f,0);break;
                    }
                }
            }
        }
        void WashingtonSquare(){
            EuArch(0,0,10.1f,4.71f,6.6f,MarbleNY);
            Box(19,6.6f,14.81f,23.47f,MarbleNY,15);
            Box(19.8f,7.2f,18.69f,19.48f,GreyNY);
            Box(19.52f,7.16f,22.85f,23.47f,Limestone);
            Box(19.6f,7.28f,18.72f,18.91f,WarmNY,5);
            for(int s=-1;s<=1;s+=2){
                float x=s*7.09f;
                Box(4.76f,6.6f,-1,15.1f,MarbleNY,15,x);
                Box(5.14f,7.27f,-1,.93f,Limestone,0,x);
                Box(5,7.08f,9.62f,10.14f,Limestone,0,x);
                Box(3.29f,1.39f,0,3.69f,Limestone,0,x,3.8f);
                Drum(8,1.12f,.66f,3.66f,7.66f,MarbleNY,0,x,3.74f);
                Ball(x,8.08f,3.86f,.53f,.69f,MarbleNY,0,far?4:8);
                for(int i=-1;i<=1;i+=2){
                    Beam(V(x+i*.63f,7.48f,4),V(x+i*1.02f,5.5f,4.25f),.32f,MarbleNY);
                    if(!far){
                        Box(.61f,.23f,4,9.36f,0xada293,0,x+1.29f*i,3.43f);
                        Beam(V(x+i*.32f,5.5f,4.35f),V(x+i*.47f,3.7f,4.4f),.29f,MarbleNY);
                        Box(3.86f,.73f,3.33f,3.75f,GreyNY,0,x,4.13f);
                        for(int k=0;k<12;k++){
                            float a=k*Mathf.PI/6;
                            float u=x+Mathf.Cos(a)*1.29f,h=12.63f+Mathf.Sin(a)*1.29f;
                            Ball(u,h,i*3.46f,.19f,.17f,Limestone,0,4);
                        }
                    }
                    NYRound(x,12.63f,i*3.34f,1.51f,GreyNY);
                    NYRound(x,12.63f,i*3.39f,1.28f,MarbleNY);
                    if(!far)for(int j=-7;j<=7;j++){
                        NYRound(j*1.23f,17.03f,i*3.36f,.49f,GreyNY);
                        NYRound(j*1.23f,17.03f,i*3.41f,.37f,MarbleNY);
                        Box(.26f,.24f,18.28f,18.67f,Limestone,0,j*1.23f,i*3.35f);
                    }
                }
            }
            if(!far)for(int s=-1;s<=1;s+=2){
                Loft(Rect(.78f,.47f,14.68f,0,3.47f*s),Rect(1.24f,.51f,16.74f,0,3.47f*s),Limestone);
                Box(18.94f,.61f,19.8f,20.06f,GreyNY,0,0,s*3.38f);
                Box(18.94f,.61f,22.39f,22.73f,Limestone,0,0,s*3.38f);
                for(int j=-4;j<=4;j++)
                    Box(1.94f,.45f,20.06f,22.39f,0xd1c5b5,15,j*2.08f,s*3.25f);
            }
        }
    }
}
