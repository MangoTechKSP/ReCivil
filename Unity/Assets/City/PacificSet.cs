using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        static readonly Mark[] PacificSet={
            new Mark("MachuPicchu","Machu Picchu",-13.16333,-72.54556,125,24,-15),
            new Mark("Teotihuacan","Pyramid of the Sun, Teotihuacan",19.69228,-98.84350,146,65.5f,74.5f),
            new Mark("Tikal","Temple of the Great Jaguar, Tikal",17.22205,-89.62306,30,47,82),
            new Mark("TikalII","Tikal Temple II",17.22221,-89.62415,34,38,-98),
            new Mark("Tongariki","Ahu Tongariki",-27.12583,-109.27694,51,10.5f,24),
            new Mark("Exhibition","Royal Exhibition Building, Melbourne",-37.80467,144.97150,76,68,172),
            new Mark("Beehive","The Beehive, Wellington",-41.27844,174.77663,32,72)
        };
        bool BuildPacific(){
            switch(l.Id){
                case "MachuPicchu":IncaRuins();break;
                case "Teotihuacan":SunPyramid();break;
                case "Tikal":JaguarTemple();break;
                case "TikalII":MaskTemple();break;
                case "Tongariki":MoaiRow();break;
                case "Exhibition":ExhibitionHall();break;
                case "Beehive":Beehive();break;
                default:return false;
            }
            return true;
        }
        const int Tuff=0x766c5c,Granite=0x989181,Grass=0x778448,Plaster=0xe1d0b0;
        // One flight between successive landings. Treads and risers share a
        // profile so the stairs still read from above in the distant model.
        void FlightSteps(float width,float start,float end,float low,float high,int count,int tint){
            if(far)count=Mathf.Max(3,count/5);
            float w=width*.5f;
            for(int i=0;i<count;i++){
                float a=i/(float)count,b=(i+1f)/count;
                float z=Mathf.Lerp(start,end,a),next=Mathf.Lerp(start,end,b);
                float y=Mathf.Lerp(low,high,a),h=Mathf.Lerp(low,high,b);
                Quad(V(-w,y,z),V(w,y,z),V(w,h,z),V(-w,h,z),tint);
                Quad(V(-w,h,z),V(w,h,z),V(w,h,next),V(-w,h,next),i%5==2?Granite:tint);
            }
            foreach(int s in new[]{-1,1}){
                float x=s*w;
                Beam(V(x,low,start),V(x,high,end),Mathf.Min(.8f,width*.062f),tint,0,4);
            }
        }
        void SunPyramid(){
            // Five uneven taluds and the attached smaller western platform.
            float[] h={0,17,35.5f,48,53,65.5f};
            float[] r={112.5f,85,58,37,28,8};
            int[] rock={0x786956,0x867764,0x706456,0x92826e,0x796c59};
            Box(226,223,-6,.1f,Tuff);
            for(int i=0;i<5;i++){
                float a=r[i],b=r[i+1],rise=h[i+1]-h[i];
                float shelf=b+(i<2?5:2);
                Loft(Rect(a*2,a*1.975f,h[i]),Rect(shelf*2,shelf*1.975f,h[i+1]),rock[i]);
                Box(shelf*2+.18f,shelf*1.975f+.18f,h[i+1]-.16f,h[i+1],Granite);
                if(!far)for(int k=1;k<rise/.75f;k++){
                    float t=k*.75f/rise;
                    float w=Mathf.Lerp(a,shelf,t),y=h[i]+rise*t;
                    Loft(Rect(w*2+.16f,w*1.975f+.16f,y),Rect(w*2-.1f,w*1.975f-.1f,y+.15f),
                        k%4==0?0x5e5649:0x91806b,0,false);
                }
                if(i>0)FlightSteps(i<3?13:7,a+1,b+1,h[i],h[i+1],Mathf.RoundToInt(rise*3.6f),Granite);
            }
            Loft(Rect(74,48,-3,0,111),Rect(53,34,10,0,109),Tuff);
            FlightSteps(21,145,125,0,10,38,Granite);
            FlightSteps(14,104,86,10,17,27,Tuff);
            for(int side=-1;side<=1;side+=2){
                Box(3,32,10,10.65f,Tuff,0,24*side,109);
                if(!far)for(int i=0;i<8;i++)
                    Box(2.5f,2,10,10.25f,Tuff,0,side*(11+i*1.68f),123);
            }
        }
        void MaskTemple(){
            // Temple II faces Temple I across the Great Plaza. Broad receding
            // courses flank a single steep stair, below a pale, shallow sanctuary.
            const int masonry=0x716e64,weathered=0x5b5b54,lintel=0xbcb19e;
            for(int i=0;i<3;i++){
                float y=i*6.2f,w=49-i*7.35f,d=43-i*8;
                Loft(Rect(w,d,y-(i==0?2:.12f)),Rect(w-3.4f,d-3.5f,y+5.82f),i==1?weathered:masonry);
                Loft(Rect(w-2.91f,d-3,y+5.82f),Rect(w-2.91f,d-3,y+6.2f),Granite);
                if(!far)for(int sign=-1;sign<=1;sign+=2){
                    float x=sign*(w*.5f-4);
                    Loft(Rect(1.25f,1.22f,y,x,d*.5f),Rect(1,1,y+5.86f,x,d*.5f-1.75f),Granite);
                    for(int j=1;j<4;j++)Box(.4f,.65f,y,j+y+.5f,weathered,0,x-sign*(2.4f+j*1.5f),d*.5f-.77f);
                }
            }
            Loft(Rect(12,8,-1,0,22),Rect(11.6f,6,18.6f,0,10),weathered);
            FlightSteps(11.6f,26,13,0,18.6f,52,0x77746d);
            Box(20,14,18.55f,20.85f,masonry,0,0,-1);
            FlightSteps(7.2f,10,6,18.6f,20.85f,8,Granite);
            Box(18.5f,10.9f,20.85f,24.42f,lintel,0,0,-1.8f);
            Box(2.8f,.12f,20.84f,24.28f,0x312a22,0,0,3.71f);
            Box(20,12,24.4f,26.21f,Granite,0,0,-1.9f);
            Loft(Rect(16,9,26.15f,0,-2.75f),Rect(13.3f,5,36.7f,0,-3.4f),weathered);
            for(int k=-3;k<=3;k++){
                float h=38-Mathf.Abs(k)*.29f;
                Loft(Rect(1.76f,2.45f,26.2f,k*2.05f,.85f),Rect(1.63f,1.85f,h,k*2,-1.15f),masonry);
                if(!far)for(int j=0;j<5;j++){
                    float y=27+1.8f*j;
                    Box(1.26f,1.39f,y,y+.97f,j%2==0?Granite:Tuff,0,k*2,1.61f-.41f*j);
                }
            }
        }
        void JaguarTemple(){
            const int limestone=0xb9ad8f;
            Box(38,36,-4,.3f,Granite);
            for(int j=0;j<9;j++){
                float w=37-j*2.51f,d=34-j*2.41f,y=j*3.33f;
                // Cut corners and projecting cornices on each platform.
                Vector3[] plan(float x,float z,float h){
                    return new[]{V(-x+1,h,z),V(x-1,h,z),V(x,h,z-1),V(x,h,1-z),
                        V(x-1,h,-z),V(1-x,h,-z),V(-x,h,1-z),V(-x,h,z-1)};
                }
                Loft(plan(w/2,d/2,y),plan(w/2-.68f,d/2-.68f,y+2.81f),j%3==0?0x686458:0x787363);
                Loft(plan(w/2-.68f,d/2-.68f,y+2.81f),plan(w/2-.46f,d/2-.46f,y+3.33f),Granite);
                if(!far)for(int side=-1;side<=1;side+=2){
                    Box(.55f,d*.5f,y,y+2.78f,0x6a695c,0,side*(w*.5f-.21f),0);
                    Box(w*.18f,.5f,y,y+2.71f,Tuff,0,w*.28f*side,d*.5f-.18f);
                }
            }
            Loft(Rect(8,11,-1,0,20),Rect(7,4,29.97f,0,5),Granite);
            FlightSteps(6.3f,25.5f,6.85f,0,29.97f,90,Tuff);
            Box(12.3f,8.7f,29.93f,36,limestone,0,0,-1.2f);
            Box(3.2f,.16f,29.97f,34.84f,0x24221e,0,0,3.2f);
            Box(13.1f,9.35f,35.6f,36.4f,Granite,0,0,-1.2f);
            Loft(Rect(12,8,36.4f,0,-1.6f),Rect(10,5,39,0,-2),limestone);
            Loft(Rect(10.6f,4.5f,39,0,-3),Rect(7.5f,2.2f,47,0,-3.8f),Granite);
            for(int i=-2;i<=2;i++){
                Box(1.18f,1.35f,38.8f,46.8f-.55f*Mathf.Abs(i),limestone,0,i*1.7f,-2.3f);
                if(!far)for(int j=0;j<4;j++)
                    Box(1.45f,1.51f,39+j*1.6f,39.5f+j*1.6f,0x95896e,0,i*1.7f,-2.19f);
            }
        }
        void IncaRuins(){
            // Representative central precinct. The ridge is built from
            // successively inset terraces rather than one rectangular podium.
            for(int row=0;row<8;row++){
                float y=1+row*1.82f,w=165-row*10,d=209-row*8;
                var low=new[]{V(-.4f*w,y,.43f*d),V(.15f*w,y,.5f*d),V(.5f*w,y,.22f*d),V(.45f*w,y,-.43f*d),
                    V(-.17f*w,y,-.54f*d),V(-.5f*w,y,-.3f*d)};
                var high=new Vector3[6];
                for(int i=0;i<6;i++){
                    high[i]=low[i]*.987f;high[i].y=y+1.82f;
                    if(row==0)low[i].y=-11;
                }
                Loft(low,high,row%2==0?Tuff:Granite,0,false);
                for(int i=0;i<6;i++)m.Tri(World(V(0,y+1.82f,0)),World(high[i]),World(high[(i+1)%6]),Grass);
            }
            float baseY=15.56f;
            for(int side=-1;side<=1;side+=2)for(int j=0;j<7;j++){
                for(int col=0;col<2;col++){
                    if((col==1 && (j==0 || j>5)) || (side<0 && j>4))continue;
                    float x=side*(15+col*15)+2*Mathf.Sin(j+side),z=-49+14*j;
                    float y=baseY+2.6f+(j*7+col)%5*.23f;
                    Box(12,.91f,baseY,y,Granite,0,x,z-4.5f);
                    for(int s=-1;s<=1;s+=2){
                        Box(4.9f,.85f,baseY,y,Tuff,0,x+s*3.55f,z+4.5f);
                        Box(.88f,9.22f,baseY,y+.52f,Granite,0,x+s*5.55f,z);
                        if(!far)for(int k=0;k<3;k++)
                            Loft(Rect(.94f,.18f,y-1.51f,x+s*(2+k*1.3f),z+4.95f),
                                Rect(.63f,.18f,y-.38f,x+s*(2+k*1.3f),z+4.95f),0x393833);
                    }
                    Box(2.6f,1,y-.49f,y,Tuff,0,x,z+4.5f);
                    if(col==0 && j%3==0)
                        Loft(Rect(13,11,y,x,z),Rect(11,.16f,y+3.51f,x,z),0xb09761);
                }
            }
            Drum(12,12,10,baseY,18.3f,Granite,0,-18,35,.7f);
            for(int k=0;k<10;k++){
                var p=Polar(9,0,k*.51f);
                Box(4.45f,1.5f,18.3f,20.9f,Tuff,0,-18+p.x,35+p.z*.7f,k*.51f-1.57f);
            }
            Box(9,6,18.3f,20.6f,Granite,0,-18,35);
            Loft(Rect(4.5f,3,20.6f,-18,35),Rect(2.9f,2.5f,24,-18,35),Granite);
        }
        void MoaiRow(){
            Loft(Rect(104,17,-3),Rect(97,12,1.35f),0x544e44);
            Box(84,8,1.35f,2.5f,0x69635b);
            if(!far)for(int k=0;k<58;k++){
                Box(1.37f,.4f,1.37f,2.36f,k%3==0?Tuff:0x4b473f,0,(k-28.5f)*1.44f,3.92f);
            }
            float[] heights={4.7f,5.4f,5.1f,5.9f,5.45f,7.25f,6.14f,8,5.6f,7,6.31f,6.6f,5.13f,5.8f,5.03f};
            for(int i=0;i<15;i++){
                float h=heights[i],x=(i-7)*5.2f,z=.3f*Mathf.Sin(4*i);
                int rock=i%3==0?0x665e52:i%3==1?0x736755:0x564e43;
                int n=far?6:12;
                Vector3[] profile(float y,float radius,float depth,float shift){
                    return Ring(n,radius*h,2.5f+y*h,Mathf.PI/n,depth/radius,x,z+shift*h);
                }
                var bottom=profile(0,.205f,.14f,0);
                var shoulder=profile(.44f,.214f,.131f,-.018f);
                var throat=profile(.54f,.132f,.103f,-.025f);
                var chin=profile(.55f,.12f,.14f,.015f);
                var brow=profile(.87f,.149f,.138f,.018f);
                var crown=profile(1,.126f,.119f,-.014f);
                Loft(bottom,shoulder,rock,0,false);
                Loft(shoulder,throat,rock);
                Loft(throat,chin,rock);
                Loft(chin,brow,rock,0,false);
                Loft(brow,crown,rock);
                // A projecting tapered nose, long ears and overhanging brow.
                float at(float fraction)=>2.5f+fraction*h;
                Loft(Rect(.079f*h,.09f*h,at(.704f),x,z+.17f*h),
                    Rect(.033f*h,.055f*h,at(.882f),x,z+.145f*h),rock);
                Box(.24f*h,.05f*h,at(.844f),at(.89f),rock,0,x,z+.134f*h);
                if(!far){
                    Box(.13f*h,.042f*h,at(.625f),at(.647f),0x473c35,0,x,z+.149f*h);
                    for(int s=-1;s<=1;s+=2){
                        Box(.036f*h,.06f*h,at(.586f),at(.872f),rock,0,x+s*h*.138f,z-.017f*h);
                        Box(.074f*h,.026f*h,at(.81f),at(.84f),0x352f28,0,x+s*.065f*h,z+.128f*h);
                        var elbow=V(x+s*h*.186f,at(.156f),z+.054f*h);
                        Beam(V(x+s*h*.177f,at(.431f),z+.046f*h),elbow,h*.037f,rock,0,6);
                        Beam(elbow,V(x+s*h*.051f,at(.117f),z+.135f*h),h*.029f,rock,0,6);
                    }
                }
                if(i==1){
                    Drum(n,1.08f,1.01f,at(.988f),at(1.15f),0x83442f,0,x,z);
                    Drum(n,.58f,.53f,at(1.15f),at(1.21f),0x924d36,0,x,z);
                }
            }
        }
        void ExhibitionHall(){
            const int cream=0xf0dfc1,roof=0x607078,trim=0xba996f;
            Box(152,42,-3,15,Plaster);
            Box(154,43,14.7f,15.6f,cream);
            Loft(Rect(151,42,15.5f),Rect(144,16,21),roof);
            Box(144,14.8f,21,23,0x586262,3);
            Loft(Rect(146,16,23),Rect(141,1.4f,26),roof);
            // Recessed fanlights, radial muntins and narrow cream archivolts.
            void fanlight(float x,float z,float y,float r){
                int n=far?6:r<3?8:18;
                Vector3 arc(int i,float rad)=>V(x+rad*Mathf.Cos(i*Mathf.PI/n),y+rad*Mathf.Sin(i*Mathf.PI/n),z);
                var c=V(x,y,z);
                for(int i=0;i<n;i++){
                    var a=arc(i,r);var b=arc(i+1,r);
                    m.Tri(World(c),World(a),World(b),0x485960,3);
                    Quad(a,arc(i,r*1.14f),arc(i+1,r*1.14f),b,cream);
                    if(!far && i%2==1)Beam(c,a,.036f*r,trim,0,4);
                }
            }
            foreach(int s in new[]{-1,1}){
                Box(38,25,-2,23.5f,cream,0,0,s*19);
                Box(32,8,1,23,Plaster,0,0,s*30);
                Box(34,10,22.85f,23.7f,cream,0,0,s*30);
                Loft(Rect(32,9,23.7f,0,s*30),Rect(1,9,29.3f,0,s*30),Plaster);
                Box(18,.35f,0,12.8f,0x414c4e,3,0,s*34.04f);
                if(s>0)fanlight(0,34.22f,12.8f,9);
                for(int j=-2;j<=2;j++)Box(.75f,.86f,0,12.92f,cream,0,j*4.35f,s*34.41f);
                Box(20,1.2f,12.1f,12.8f,cream,0,0,s*34.41f);
                for(int side=-1;side<=1;side+=2){
                    float x=side*12.5f;
                    Box(5.8f,7.2f,-2,28,Plaster,0,x,s*31);
                    Box(6.35f,7.8f,26.9f,27.95f,cream,0,x,s*31);
                    Drum(8,3.1f,2.6f,28,30,cream,0,x,s*31);
                    Drum(8,2.6f,.82f,30,31.3f,cream,0,x,s*31);
                    Drum(6,.14f,.06f,31.3f,35,trim,0,x,s*31);
                    if(!far)for(int j=0;j<4;j++){
                        Box(2.9f,.29f,3+j*6,7+j*6,0x58636a,3,x,s*34.63f);
                        Box(3.5f,.62f,2.8f+j*6,3.1f+j*6,cream,0,x,s*34.63f);
                    }
                }
                for(int j=0;j<9;j++){
                    float x=s*(22.2f+j*5.52f);
                    Box(3.8f,.29f,3.2f,10.2f,0x485960,3,x,21.04f);
                    fanlight(x,21.22f,10.2f,1.9f);
                    if(!far){
                        Box(.86f,1.8f,0,14.6f,cream,0,x+s*2.76f,21.23f);
                        Box(4,.4f,6.82f,7.16f,cream,0,x,21.34f);
                        Box(.18f,.4f,3.2f,10.2f,trim,0,x,21.29f);
                        for(int k=-1;k<=1;k++)Drum(6,.28f,.23f,0,6.75f,cream,0,x+k*1.63f,21.71f);
                    }
                }
                Box(13,46,-2,20,cream,0,s*71,0);
                Loft(Rect(14,47,20,s*71,0),Rect(5,36,24,s*71,0),roof);
                for(int j=0;j<3;j++)Box(2,.33f,3,16,0x525d62,3,s*71+3*(j-1),23);
            }
            // Octagonal Florentine dome over the crossing and lantern.
            Drum(8,12,12,22,38,Plaster);
            Drum(8,12.6f,12.6f,36.8f,38.5f,cream);
            var prev=Ring(8,12,38.5f);
            for(int i=1;i<=6;i++){
                float t=i/6f;
                var next=Ring(8,12-9*t*t,38.5f+20*t);
                Loft(prev,next,roof,0,false);
                for(int k=0;k<8;k++)Beam(prev[k],next[k],.29f,cream,0,4);
                prev=next;
            }
            for(int k=0;k<8;k++){
                float a=(k+.5f)*Mathf.PI/4;
                var p=Polar(11.14f,0,a);
                Box(6,.24f,28,35,0x495560,3,p.x,p.z,a-Mathf.PI/2);
                for(int j=-1;j<=1;j+=2){
                    var off=Polar(1.1f,0,a+j*Mathf.PI/2);
                    Drum(6,.33f,.31f,28,35,cream,0,p.x+off.x,p.z+off.z);
                }
                var eye=Polar(8.21f,49.8f,a);
                Ball(eye.x,eye.y,eye.z,1.06f,1.29f,Dark,0,6);
            }
            Drum(8,3.2f,3.2f,58.5f,62.4f,cream);
            Drum(8,3.58f,.34f,62.4f,65,roof);
            Drum(6,.23f,.074f,65,68,Gold);
        }
        void Beehive(){
            const int copper=0x4e4542,concrete=0xb9b2a3;
            int n=far?24:56;
            Drum(n,30,30,-3,2,concrete);
            Drum(n,23,23,2,17,0x3e4c50,3);
            for(int i=0;i<24;i++){
                var p=Polar(26.5f,0,i*Mathf.PI/12);
                Drum(far?4:8,.72f,.72f,2,17,concrete,0,p.x,p.z);
            }
            // Horizontal concrete fins over deep-set strip glazing.
            for(int j=0;j<6;j++){
                float y=17+j*4.6f,r=27.6f-j*1.28f;
                Drum(n,r+.5f,r+.5f,y,y+1.24f,concrete);
                Drum(n,r-1.54f,r-1.54f,y+1.2f,y+4.6f,0x354447,3);
                if(far)continue;
                var bottom=Ring(n,r-1.38f,y+1.25f);
                var top=Ring(n,r-1.38f,y+4.58f);
                for(int i=0;i<n;i++){
                    int k=(i+1)%n;
                    GlassQuad(bottom[i],bottom[k],top[k],top[i],0x779093);
                    Beam(bottom[i],top[i],.24f,concrete,0,4);
                    Beam((bottom[i]+bottom[k])*.5f,(top[i]+top[k])*.5f,.17f,concrete,0,4);
                    if((i+j*3)%17==1)Beam(bottom[i],bottom[k],.085f,0xffd095,5,4);
                }
            }
            Drum(n,20.3f,20.3f,44.6f,45.6f,concrete);
            Drum(n,22,19.5f,45.6f,54.1f,copper);
            Drum(n,10,10,54.1f,59.3f,Dark);
            Drum(n,10.2f,.65f,59.3f,61,copper);
            if(!far)for(int i=0;i<n;i++){
                float a=i*2*Mathf.PI/n;
                Beam(Polar(22,45.6f,a),Polar(19.5f,54.1f,a),.09f,0x373638,0,4);
            }
            Drum(8,.26f,.12f,60.9f,72,Steel);
            Quad(V(0,69.8f,0),V(3.5f,69.4f,.28f),V(3.5f,71.4f,.28f),V(0,71.8f,0),0x19355c);
        }
    }
}
