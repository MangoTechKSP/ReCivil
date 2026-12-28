using UnityEngine;

namespace ReCivil {
    public sealed partial class PadArt {
        const int IntDark=0x394651, IntGray=0x7b868e, IntRed=0xb84030, IntSafety=0xe9ac35,
                  IntBlue=0x387398, IntGreen=0x557b69, IntTank=0xd2d6d2, IntSteel=0x8799a2;

        // These are launch configurations. Mobile structures are rolled back and
        // work platforms fold away from a clear 18 x 18 metre central shaft.
        void International(PadFamily kind,string id){
            switch(kind){
                case PadFamily.Soyuz:SoyuzMount(id=="Vost1S");break;
                case PadFamily.LongMarch:LongMarchGantry(id);break;
                case PadFamily.Ariane:Kourou();break;
                case PadFamily.India:Sriharikota();break;
                case PadFamily.Japan:Yoshinobu();break;
            }
        }
        void StrikeTower(float x,float z,float h,bool striped=false){
            Box(6,6,-5,1.2f,IntGray,15,x,z);
            if(far){
                Loft(Rect(3.8f,3.8f,1,x,z),Rect(1.3f,1.3f,h-6,x,z),striped?IntRed:IntGray);
            }else{
                int n=Mathf.CeilToInt(h/10);
                Vector3 P(int j,int k){
                    float t=(float)j/n,r=2.12f-1.54f*t;
                    return V(x+((k&3)==0 || (k&3)==3?-r:r),1+(h-7)*t,z+((k&3)<2?r:-r));
                }
                for(int j=0;j<n;j++){
                    int c=striped?(j%4<2?White:IntRed):IntGray;
                    for(int i=0;i<4;i++){
                        Beam(P(j,i),P(j+1,i),.18f,c,0,4);
                        Beam(P(j,i),P(j,i+1),.105f,c,0,4);
                        Beam(P(j+(j&1),i),P(j+1-(j&1),i+1),.11f,c,0,4);
                    }
                }
                Box(2.42f,2.42f,h-6.16f,h-5.7f,Steel,0,x,z);
            }
            Drum(5,.26f,.13f,h-6,h,IntDark,0,x,z);
            Drum(5,.25f,.21f,h-.71f,h,0xff3732,5,x,z);
        }
        void GuardEdge(Vector3 a,Vector3 b,int colour=IntSafety){
            if(far)return;
            int posts=Mathf.Clamp(Mathf.CeilToInt((b-a).magnitude/2.65f),2,10);
            for(int i=0;i<=posts;i++){
                var p=Vector3.Lerp(a,b,(float)i/posts);
                Beam(p,p+Vector3.up*1.06f,.047f,colour,0,4);
            }
            for(int j=1;j<=2;j++)Beam(a+Vector3.up*(j*.53f),b+Vector3.up*(j*.53f),.052f,colour,0,4);
        }
        // Open support frame with X-braces, a side lift and an exposed riser bank.
        void IntFrame(float x,float z,float w,float d,float h,int levels,int paint,bool lift=true){
            Box(w+2,d+2,-2,.93f,IntGray,15,x,z);
            var corners=Rect(w,d,0,x,z);
            foreach(var p in corners)Box(.86f,.86f,.8f,h,paint,0,p.x,p.z);
            if(lift)Box(w*.31f,d*.79f,.86f,h+.64f,IntTank,0,x-w*.27f,z);
            for(int j=0;j<levels;j++){
                float y=h*(j+1)/levels,lo=h*j/levels;
                Box(w+.7f,d+.7f,y-.51f,y,paint,0,x,z);
                if(far)continue;
                for(int k=0;k<4;k++){
                    var a=corners[k];var b=corners[(k+1)&3];
                    Beam(a+Vector3.up*lo,b+Vector3.up*y,.21f,paint,0,4);
                    Beam(b+Vector3.up*lo,a+Vector3.up*y,.21f,paint,0,4);
                }
                GuardEdge(V(x-w*.5f,y,z+d*.5f),V(x+w*.5f,y,z+d*.5f));
                if(lift)Box(1.76f,.25f,y-3,y-.57f,IntDark,0,x-w*.27f,z+d*.4f);
            }
            if(far)return;
            for(int i=-2;i<=2;i++){
                float u=x+w*.5f+1,v=z+i*.92f;
                Drum(6,i==0?.39f:.24f,i==0?.39f:.24f,.5f,h-1,i<0?Steel:White,0,u,v);
                Beam(V(u,h-1,v),V(u-1.6f,h-.6f,v),.22f,Steel);
            }
            for(int j=1;j<levels;j++)Box(1.82f,5.4f,h*j/levels-.87f,h*j/levels-.57f,paint,0,x+w*.5f+.72f,z);
        }
        // Paired bogie beams flank a recessed, unobstructed exhaust opening.
        void Saddle(float ht,int paint,bool wheels){
            for(int s=-1;s<=1;s+=2){
                Box(5.2f,25.8f,1,ht,paint,0,12.4f*s,0);
                Box(19.5f,3.25f,1,ht,paint,0,0,11.2f*s);
                Box(5.7f,26.3f,ht,ht+.36f,IntDark,0,12.4f*s,0);
                Box(5.6f,25.9f,-.44f,1,IntGray,0,12.4f*s,0);
                if(far)continue;
                for(int j=-3;j<=3;j++){
                    float z=j*3.6f;
                    Box(.38f,.52f,.82f,ht,IntDark,0,s*15,z);
                    Box(1.26f,1.52f,ht+.3f,ht+.72f,IntSafety,0,s*10.42f,z);
                    if(wheels)Beam(V(14.8f*s,1,z),V(15.48f*s,1,z),.79f,Steel,0,8);
                }
                GuardEdge(V(s*15,ht+.36f,-12.8f),V(s*15,ht+.36f,12.8f));
            }
        }
        void RollbackHouse(bool ariane){
            // Parked on the transport rails. The central slot passes through the
            // structure and the overhead crane occupies a closed bridge above it.
            int paint=ariane?IntTank:0x729ac0,trim=ariane?0x608495:0x315c92;
            float z=ariane?-62:-48,h=ariane?90:52,depth=ariane?45:28;
            float half=ariane?25:18,inside=ariane?11:8,run=(half+inside)*.5f;
            float front=z+depth*.5f,back=z-depth*.5f;
            int n=ariane?11:7;
            for(int s=-1;s<=1;s+=2){
                float x=s*run;
                Box(4,20-back,-3,.37f,IntGray,0,x,(20+back)*.5f);
                Box(.66f,20-back,.36f,.6f,IntDark,0,x,(20+back)*.5f);
                Box(half-inside,depth,2.7f,h-8,paint,0,x,z);
                Box(half-inside+.24f,depth+.26f,3,6,trim,0,x,z);
                Box(half-inside,depth-1,.6f,3,IntDark,0,x,z);
                for(int j=0;j<n;j++){
                    float y=7+(h-16)*j/n;
                    Box(half-inside+.37f,depth+.39f,y,y+.74f,trim,0,x,z);
                    if(far)continue;
                    Box(.38f,depth-3,y+1.1f,y+2.2f,SHouseGlass,0,s*half,z);
                    Box(.41f,depth,y+2.2f,y+2.5f,White,0,s*half,z);
                    Box(2,depth-1,y,y+.24f,IntGray,0,s*(inside-.81f),z);
                    for(int t=-1;t<=1;t+=2){
                        float u=t>0?front:back;
                        Box(half-inside-2,.37f,y+1,y+2,SHouseGlass,0,x,u);
                        Box(half-inside+1,2.3f,y-.15f,y+.31f,White,0,x,u+t);
                    }
                }
                if(far)continue;
                for(int j=0;j<10;j++){
                    float u=back+(j+.5f)*depth/10;
                    Box(.51f,.39f,6,h,White,0,s*half,u);
                    Beam(V(s*half,1.49f,u),V(s*(half+.91f),1.49f,u),.96f,IntGray,0,8);
                }
                for(int t=-1;t<=1;t+=2){
                    float u=t>0?front:back;
                    Box(1.21f,1.35f,2,h,trim,0,s*inside,u);
                    Box(1.32f,1.35f,2,h,trim,0,s*half,u);
                }
            }
            Box(2*half,depth,h-8,h,paint,0,0,z);
            Box(2*half+1,depth+1,h-.8f,h,trim,0,0,z);
            Box(2*inside,3,h-10,h-8,IntSafety,0,0,front-2);
            if(!far){
                for(int j=-4;j<=4;j++)Box(2.6f,depth-4,h,h+.21f,Steel,0,j*3.4f,z);
                Box(4,4,h-12,h-9,IntDark,0,-2,front-2);
                GuardEdge(V(-half,h,front),V(half,h,front));
                for(int i=0;i<12;i++)Box(2*inside,.4f,h-7+i*.46f,h-6.8f+i*.46f,IntGray,0,0,front);
            }
        }
        const int SHouseGlass=0x304d65;
        void SoyuzMount(bool vost){
            int green=vost?0x617c80:IntGreen;
            int n=far?16:36;
            for(int i=0;i<n;i++){
                float a=i*2*Mathf.PI/n,b=(i+1)*2*Mathf.PI/n;
                var p=Polar(13.7f,3.8f,a);var q=Polar(13.7f,3.8f,b);
                var r=Polar(17,3.8f,a);var t=Polar(17,3.8f,b);
                Quad(p,q,t,r,IntGray);
                Quad(r,t,t-Vector3.up*4,r-Vector3.up*4,green);
                Quad(q,p,p-Vector3.up*4,q-Vector3.up*4,IntDark);
                if(!far)Beam(r,t,.22f,Steel,0,4);
            }
            float start=yaw;
            // The four load-bearing petals are shown swung outboard. Two short
            // trusses meet at a common shoe above each counterweighted pivot.
            for(int i=0;i<4;i++){
                yaw=start+i*Mathf.PI*.5f;
                Box(6,4.7f,3.7f,5.7f,green,0,0,15.7f);
                Beam(V(-3.6f,6,15),V(3.6f,6,15),.89f,IntGray,0,8);
                Box(4.24f,2.8f,2.7f,5.2f,IntDark,0,0,20.4f);
                Box(2.45f,1.8f,17.6f,19.2f,IntSafety,0,0,10.8f);
                for(int s=-1;s<=1;s+=2){
                    var a=V(2.2f*s,6,15);var b=V(.7f*s,18,10.9f);
                    var c=V(1.65f*s,4.7f,20.4f);
                    Beam(a,b,.41f,green,0,5);
                    Beam(c,b,.36f,green,0,5);
                    Beam(c,a,.41f,green,0,5);
                    if(far)continue;
                    for(int j=0;j<7;j++){
                        var u=Vector3.Lerp(a,b,j/7f);var v=Vector3.Lerp(c,b,j/7f);
                        Beam(u,v,.13f,Steel,0,4);
                        Beam(v,Vector3.Lerp(a,b,(j+1)/7f),.13f,green,0,4);
                    }
                    Beam(V(2.2f*s,5,16),V(2.2f*s,9,14),.34f,IntDark,0,6);
                    Beam(V(2.2f*s,9,14),V(1.28f*s,13.5f,12.5f),.18f,Steel,0,6);
                }
            }
            yaw=start;
            for(int s=-1;s<=1;s+=2){
                // One tall and one short retractable umbilical in the gaps.
                float h=s<0?32:23;
                var a=V(s*12,3.6f,11);var b=V(s*11.35f,h,11.35f);
                Beam(a,b,.76f,green,0,6);
                Box(2.8f,2.8f,h-2,h,IntDark,0,b.x,b.z);
                if(!far)for(int j=-1;j<=1;j++){
                    var d=V(.81f*j,0,1);
                    Beam(a+d,b+d,.18f,Steel,0,5);
                }
                StrikeTower(s*35,-26,vost?68:62,true);
            }
            if(vost){RollbackHouse(false);return;}
            for(int s=-1;s<=1;s+=2){
                // Split service towers lie back on their transport hinges.
                var low=V(s*21,1,-5);var top=V(s*43,31,-5);
                Beam(low+V(0,0,-5),low+V(0,0,5),1.23f,IntDark,0,6);
                for(int k=-1;k<=1;k+=2){
                    var d=V(0,0,4*k);
                    Beam(low+d,top+d,.51f,green,0,4);
                    Beam(low+d+V(6*s,0,0),top+d,.47f,green,0,4);
                }
                for(int j=0;j<8;j++){
                    var p=Vector3.Lerp(low,top,(j+1)/8f);
                    Box(6,9,p.y-.32f,p.y,green,0,p.x,p.z);
                    if(far)continue;
                    GuardEdge(p+V(-3,0,4.42f),p+V(3,0,4.42f));
                    Beam(p+V(0,0,4),p-V(2.75f*s,3.75f,4),.18f,Steel,0,4);
                }
            }
        }
        void LongMarchGantry(string id){
            bool crew=id=="JSLC921",coast=id=="WSLC101" || id=="WSLC201",west=id=="XSLC2";
            int paint=crew?0x4e838d:coast?0x5186ab:west?0x668990:0x809f90;
            float h=crew?89.52f:id=="WSLC101"?91.7f:coast?85.8f:west?74:62;
            float w=coast?19:crew?17:13;
            int levels=crew?10:coast?11:8;
            Saddle(4.8f,paint,true);
            IntFrame(0,-24,w,12,h,levels,paint);
            // Fixed elevator housing and the white, full-height windward skin.
            Box(w+.48f,.8f,1,h,IntTank,0,0,-30.3f);
            Box(4.7f,13,1,h,White,0,-w*.5f,-24);
            Box(w+4,15,h-2,h,White,0,0,-24);
            Box(w+4,15.2f,h-4,h-2,IntRed,0,0,-24);
            int count=crew?13:coast?12:8;
            for(int s=-1;s<=1;s+=2){
                float x=s*w*.48f;
                Drum(8,.8f,.8f,6,h-8,Steel,0,x,-17);
                // Four independently hinged banks, in their open positions.
                for(int j=0;j<count;j++){
                    float y=7+j*(h-20)/(count-1);
                    bool band=j==0 || j*4/count!=(j-1)*4/count;
                    Box(10,6.3f,y,y+.56f,band?IntRed:White,0,x+s*4.49f,-14.5f);
                    if(far)continue;
                    Box(9.28f,.61f,y+.56f,y+2.79f,paint,0,x+s*4.48f,-17.4f);
                    Box(8.9f,.6f,y+2.79f,y+3.19f,White,0,x+s*4.49f,-17.4f);
                    GuardEdge(V(x,y+.56f,-11.45f),V(x+s*9,y+.56f,-11.45f));
                    Beam(V(x,y-2.3f,-17),V(x+7.7f*s,y,-14),.24f,paint);
                    Drum(8,1.1f,1.1f,y-.26f,y+.5f,IntDark,0,x,-17);
                    if(band)Box(.75f,5.84f,y+.6f,y+4,IntRed,0,x+s*9.17f,-14.4f);
                }
                if(!crew)StrikeTower(34*s,-27,h+13,true);
                if(coast)StrikeTower(34*s,29,h+13,true);
                if(!far)for(int j=1;j<levels;j++){
                    float y=h*j/levels;
                    Box(w*.46f,.4f,y-2.2f,y-.92f,SHouseGlass,0,s*w*.247f,-30.8f);
                }
            }
            if(crew){
                Drum(6,.38f,.11f,h,105.52f,Steel,0,6,-24);
                Box(3.2f,4.6f,54,56.3f,White,0,-12,-23);
                // Enclosed escape chute and its landing enclosure.
                Beam(V(-12,54,-24),V(-12,7,-24),1.22f,IntTank,0,10);
                Box(8,11,0,7.1f,IntGray,0,-12,-25);
                for(int i=0;i<6;i++)Box(1,1,56,57.7f,IntRed,0,-6+i*1.5f,-17.5f);
            }else if(west){
                IntFrame(0,-54,17,13,65,8,IntGray);
                Box(21,12,52,65,IntTank,0,0,-54);
                for(int s=-1;s<=1;s+=2)Box(2,40,-2,.42f,Steel,0,s*9,-46);
            }else if(!coast){
                Box(19,7,0,6,IntTank,0,0,-34);
                Box(12,4,h-10,h-5,White,0,0,-15);
            }
            if(!far){
                // Folding crane with a hoist line on the rear side.
                Drum(8,1.2f,1.2f,h,h+2.5f,IntGray,0,-3,-24);
                Box(20,1.68f,h+2,h+2.43f,IntSafety,0,2,-24);
                Beam(V(-3,h+5,-24),V(12,h+2.4f,-24),.12f,Steel);
                Beam(V(-3,h+5,-24),V(-3,h+2.4f,-24),.23f,IntSafety);
                Beam(V(11.7f,h+2,-24),V(11.7f,h-4,-24),.065f,IntDark);
            }
        }
        void Kourou(){
            RollbackHouse(true);
            Saddle(3.6f,IntDark,false);
            IntFrame(0,-20,9,6,66,9,IntGray);
            for(int s=-1;s<=1;s+=2){
                StrikeTower(s*40,33,100);StrikeTower(s*40,-34,100);
                // Yellow upper-stage arms, swung to the sides of the mast.
                float x=s*4.2f;
                Drum(10,.83f,.83f,41,49,IntSafety,0,x,-16.7f);
                Box(13,1.98f,43,43.43f,IntSafety,0,x+s*6.5f,-16.7f);
                Box(13,1.98f,45.2f,45.6f,IntSafety,0,x+s*6.5f,-16.7f);
                Box(2,2.72f,42.8f,46.6f,IntDark,0,x+s*13,-16.7f);
                if(far)continue;
                for(int j=0;j<7;j++){
                    float a=x+s*13*j/7f,b=x+s*13*(j+1)/7f;
                    for(int t=-1;t<=1;t+=2){
                        Beam(V(a,43.32f,-16.7f+t*.86f),V(b,45.36f,-16.7f+t*.86f),.12f,IntSafety,0,4);
                        Beam(V(a,45.36f,-16.7f+t*.86f),V(a,43.32f,-16.7f+t*.86f),.12f,IntSafety,0,4);
                    }
                }
                Beam(V(x,46,-16.7f),V(x+s*13,46,-16.7f),.31f,White,0,8);
                Beam(V(x+s*13,46,-16.7f),V(x+s*13,45,-15),.32f,Steel,0,8);
                Beam(V(s*11,.96f,20),V(s*32,.96f,20),.83f,IntGray,0,8);
                Beam(V(s*11,.96f,20),V(s*11,3.55f,12),.83f,IntGray,0,8);
            }
            // Elevated acoustic suppression water reservoir and supply risers.
            int n=far?10:22;
            Drum(n,5,4.1f,-4,72,IntTank,0,54,16);
            Drum(n,4.1f,10.5f,72,79,White,0,54,16);
            Drum(n,10.5f,10.5f,79,88,IntTank,0,54,16);
            Drum(n,11,.7f,88,90,Steel,0,54,16);
            Drum(n,10.68f,10.68f,84,86,IntBlue,0,54,16);
            if(far)return;
            for(int i=-1;i<=1;i++){
                float z=16+i*1.6f;
                Drum(8,.68f,.68f,1,75,Steel,0,48.7f,z);
                Beam(V(48.7f,1,z),V(32,1,z),.65f,Steel,0,8);
            }
        }
        void Sriharikota(){
            const int orange=0xce5e36;
            Saddle(5.3f,IntBlue,true);
            IntFrame(-1,-23,12,11,70,10,IntBlue);
            StrikeTower(-36,-35,112,true);
            StrikeTower(36,-35,112,true);
            StrikeTower(0,42,112,true);
            for(int s=-1;s<=1;s+=2){
                Box(2,46,-2,.42f,Steel,0,s*12.6f,36);
                Box(.46f,46,.42f,.68f,IntDark,0,s*12.6f,36);
                for(int i=0;i<6;i++){
                    float z=14+i*3;
                    Box(2,3.7f,.6f,3.6f,IntBlue,0,s*19,z);
                    if(!far)Beam(V(s*19,2,z),V(s*12.6f,4,z-1.5f),.31f,Steel,0,6);
                }
            }
            // Three independently positioned service bridges on shared rails.
            for(int j=0;j<3;j++){
                float y=j==0?17:j==1?36:52;
                Box(14,3.8f,y,y+.45f,orange,0,-6,-14);
                Box(14,3.8f,y+3,y+3.3f,White,0,-6,-14);
                Drum(8,1.2f,1.2f,y-1,y+4,IntGray,0,-1,-16.5f);
                Box(3,3.8f,y+.45f,y+3,IntTank,0,-12,-14);
                if(far)continue;
                for(int i=0;i<7;i++){
                    float x=1-i*2;
                    Beam(V(x,y+.25f,-12.28f),V(x,y+3.2f,-12.28f),.14f,orange,0,4);
                    Beam(V(x,y+.25f,-12.28f),V(x-2,y+3.2f,-12.28f),.12f,orange,0,4);
                }
                GuardEdge(V(-12.6f,y+.45f,-12.22f),V(.7f,y+.45f,-12.22f));
                Box(2,.39f,y+1.43f,y+2.43f,SHouseGlass,0,-12,-12.1f);
            }
            for(int i=-1;i<=1;i++)Box(.38f,.64f,4,65,Steel,0,i*2-1,-16.86f);
            Box(8,7,70,73,White,0,0,-23);
            Box(20,1,72,73,orange,0,7,-23);
            if(!far)for(int s=-1;s<=1;s+=2)
                Beam(V(s*36,106,-35),V(0,106,42),.07f,IntDark,0,4);
        }
        void Yoshinobu(){
            Saddle(4.2f,IntGray,true);
            IntFrame(0,-22,11,9,61,9,White,false);
            StrikeTower(-30,-21,74.5f,true);StrikeTower(30,-21,74.5f,true);
            Box(7,6,4,61,IntBlue,0,-1,-22);
            for(int i=0;i<7;i++){
                float y=6+7.5f*i;
                Box(3.6f,5.8f,y,y+4,White,0,-2.48f,-21);
                Box(3.77f,6,y+2,y+3,SHouseGlass,0,-2.48f,-21);
            }
            // Mobile launcher umbilical mast and two fixed service platforms.
            for(int s=-1;s<=1;s+=2){
                float x=9*s,h=s<0?45:31;
                Box(3.5f,3.5f,0,h,IntGray,0,x,-13.5f);
                Box(4.4f,4.7f,h-4,h,White,0,x,-13.5f);
                Box(7.2f,3.4f,h-1.25f,h,IntRed,0,x-2*s,-13.5f);
                Box(5,8,-1,3,IntTank,0,21*s,4);
                Beam(V(21*s,3,4),V(14*s,3.6f,4),.85f,Steel,0,8);
                if(far)continue;
                for(int i=0;i<5;i++){
                    float y=h*(i+1)/6f;
                    Box(4.2f,4.2f,y,y+.48f,IntTank,0,x,-13.5f);
                    GuardEdge(V(x-2,y+.48f,-11.4f),V(x+2,y+.48f,-11.4f),White);
                }
                for(int i=-1;i<=1;i++)
                    Drum(6,.19f,.19f,4,h-2,White,0,x+i*.74f,-11.62f);
                for(int i=0;i<10;i++){
                    float z=9+i*2;
                    Box(.61f,1.87f,.1f,.35f,IntSafety,0,s*17,z);
                }
            }
            Box(9,7,61,63.7f,White,0,0,-22);
            // Fixed storage spheres on short cradles outside the central deck.
            for(int j=0;j<2;j++){
                float z=4+22*j;
                Drum(10,6,5,-4,6,IntGray,0,44,z);
                Ball(44,10,z,7.2f,7.2f,IntTank,0,far?6:12);
                if(!far)for(int i=0;i<18;i++){
                    float a=i*Mathf.PI/9,b=(i+1)*Mathf.PI/9;
                    var p=V(44,0,z);
                    Beam(p+Polar(7.26f,10,a),p+Polar(7.26f,10,b),.15f,IntBlue);
                }
            }
        }
    }
}
