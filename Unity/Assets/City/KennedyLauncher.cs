using UnityEngine;

namespace ReCivil {
    public sealed partial class PadArt {
        const float Foot=.3048f,Deck39=47*Foot;
        const int Hot=0x414748,Girder=0x7d898e,Trim=0xc5cbce,Brick=0x654f43;
        // ML1 dimensions from NASA's facility and umbilical fact sheets.
        // The rocket axis is at zero. Offsetting the longer platform leaves
        // space for the tower and risers on the west side of the flame hole.
        void MobileBase(bool openTrench=false){
            const float lo=22*Foot,hi=Deck39,w=165*Foot,d=135*Foot;
            const float side=34*Foot/2,end=64*Foot/2;
            const float left=-5-w*.5f,right=-5+w*.5f;
            // Seat the liner in a rebate in the steel, leaving the original
            // 34 ft clear throat. Its visible side no longer shares a plane.
            const float liner=.57f,steelEdge=side+liner-.04f;
            Box(-steelEdge-left,d,lo,hi,Hot,42,(left-steelEdge)*.5f);
            Box(right-steelEdge,d,lo,hi,Hot,42,(right+steelEdge)*.5f);
            for(int s=-1;s<=1;s+=2){
                Box(2*steelEdge,d*.5f-end,lo,hi,Hot,42,0,s*(d*.5f+end)*.5f);
                Box(liner,2*end+.05f,lo,hi+.06f,Brick,42,s*(side+.5f*liner),0);
                Box(.42f,61,0,.42f,Trim,43,s*8.9f,4);
                for(int j=-1;j<=1;j++){
                    float x=-5+j*20,z=s*15.3f;
                    Box(6.25f,5.4f,0,.52f,Concrete,43,x,z);
                    Loft(Rect(5.7f,5,.52f,x,z),Rect(3.9f,3.8f,2.22f,x,z),Girder,41);
                    Drum(far?10:28,1.87f,1.66f,2.22f,lo-.67f,Hot,41,x,z);
                    Box(4.7f,4.26f,lo-.68f,lo,Steel,41,x,z);
                    if(!far)for(int i=0;i<6;i++){
                        float a=i*Mathf.PI/3;
                        Beam(V(x,.94f,z)+Polar(2.82f,0,a),V(x,lo-.57f,z)+Polar(1.75f,0,a),.24f,Girder,41,4);
                    }
                }
                // Two tail service masts and four cantilevered posts per booster.
                float tz=s*2.52f;
                Loft(Rect(3.15f,3.42f,hi,7.4f,tz),Rect(1.87f,2.56f,hi+33*Foot,6.8f,tz),Girder,42);
                Box(2.7f,2.28f,hi+8.6f,hi+9.8f,Trim,42,6.04f,tz);
                for(int k=-1;k<=1;k+=2)for(int q=-1;q<=1;q+=2){
                    float x=k*1.61f,z=s*(7.08f+q*1.44f);
                    Box(4.2f,1.28f,hi-1.34f,hi+.08f,Girder,41,k*3.5f,z);
                    Drum(far?8:18,.63f,.43f,hi+.08f,hi+.81f,Steel,41,x,z);
                    if(!far)Beam(V(k*5.16f,hi-3.9f,z),V(x,hi-1.18f,z),.35f,Hot,41,4);
                }
                if(far)continue;
                float edge=s*d*.5f;
                for(int j=0;j<17;j++){
                    float x=left+1.14f+3*j;
                    Box(.21f,.42f,lo,hi,Girder,41,x,edge);
                    if(j%2==0){
                        Box(1.23f,.28f,lo+2.71f,lo+4.86f,Trim,42,x+1.38f,edge);
                        // The three outer runs share a stand-off on every other web.
                        Box(.26f,.51f,lo+.74f,lo+3.98f,Steel,41,x,edge+s*.345f);
                    }
                }
                Box(w+.22f,.62f,hi-.35f,hi+.07f,Steel,41,-5,edge);
                for(int j=0;j<3;j++){
                    float y=lo+1.04f+j*1.32f;
                    Beam(V(left,y,edge+s*.62f),V(right,y,edge+s*.62f),.21f,j==2?White:Steel,41,8);
                    Beam(V(7.77f+j*.44f,hi,tz),V(7.25f+j*.44f,hi+8.71f,tz),.19f,Steel,41,8);
                }
                for(int j=-6;j<=6;j++){
                    float x=s<0?left:right;
                    Box(.35f,.23f,lo,hi,Steel,41,x,j*3);
                }
                GuardEdge(V(left,hi,edge),V(right,hi,edge),Trim);
            }
            if(openTrench)return;
            // An above-grade deflector keeps the central aperture unobstructed.
            Box(17.4f,61,.03f,.09f,Brick,42,0,4);
            Loft(Rect(15.9f,14,.1f,0,-2),Rect(15.9f,.95f,5.61f,0,-7.95f),Hot,41);
        }
        void MobileTower(bool fitted=false){
            const float size=40*Foot,h=345*Foot,top=Deck39+h,x=-16.32f;
            var feet=Rect(size,size,Deck39,x,0);
            for(int i=0;i<4;i++){
                var a=feet[i];var b=feet[(i+1)&3];
                Box(.73f,.73f,a.y,top,Girder,41,a.x,a.z);
                int spans=fitted?17:far?4:9;
                for(int j=0;j<spans;j++){
                    var low=Vector3.up*(h*j/spans);var high=Vector3.up*(h*(j+1)/spans);
                    if(fitted){
                        var peak=(a+b)*.5f+high;
                        Beam(a+low,peak,.29f,Trim,41,4);
                        Beam(b+low,peak,.29f,Trim,41,4);
                        continue;
                    }
                    Beam(a+low,b+high,.28f,Girder,41,4);
                    if(!far)Beam(b+low,a+high,.23f,Steel,41,4);
                }
            }
            Box(3.71f,4.38f,Deck39,top+.14f,Trim,40,x-1.9f,.7f);
            for(int j=1;j<=17;j++){
                float y=Deck39+j*20*Foot;
                if(fitted && !far)MobileLanding39(x,y,size+1.11f,j);
                else Box(size+1.11f,size+1.11f,y-.43f,y,Girder,42,x);
                if(far)continue;
                Box(1.83f,.36f,y-3.08f,y-.47f,Hot,42,x-1.9f,2.91f);
                GuardEdge(V(x-6.44f,y,-6.43f),V(x+6.44f,y,-6.43f),Trim);
                GuardEdge(V(x-6.44f,y,6.43f),V(x+6.44f,y,6.43f),Trim);
                for(int s=-1;s<=1;s+=2){
                    float u=x+4.02f+s*.74f;
                    Beam(V(u,y-6.12f,-4.84f),V(u,y,4.84f),.14f,Trim,41,4);
                    Beam(V(u,y-5.06f,-4.84f),V(u,y+1,4.84f),.075f,Rail,42,4);
                }
            }
            // Service risers run up the rear face and feed the arm pivots.
            for(int i=0;i<(far?3:7);i++){
                float z=far?i*3-3:i*1.47f-4.4f;
                Beam(V(x-7.21f,Deck39,z),V(x-7.21f,top-3,z),i%3==0?.38f:.2f,i%2==0?Insulation:Steel,42,far?6:10);
                Beam(V(x-7.21f,top-3,z),V(x-4,top-2,z),.22f,Steel,41,6);
            }
            Box(14.37f,14.6f,top-.61f,top,Girder,41,x,0);
            Box(7.46f,8,top,top+2.6f,Trim,40,x-1,0);
            Box(7.79f,8.28f,top+2.6f,top+2.88f,Girder,41,x-1,0);
            Box(3.7f,.24f,top+.87f,top+1.97f,0x354b57,42,x-1,-4.05f);
        }
        void Umbilical39(float level,float z,float reach,bool access=false){
            float y=Deck39+level*Foot;
            const float foot=-10.75f;
            float tip=foot+reach,mid=(foot+tip)*.5f;
            int tone=access?White:Girder;
            Drum(far?8:20,1.09f,1.09f,y-1.68f,y+2.85f,Steel,41,foot,z);
            Box(reach,2.38f,y-.35f,y,tone,41,mid,z);
            Box(reach,2.46f,y+2.12f,y+2.38f,tone,41,mid,z);
            Loft(Rect(2.18f,2.62f,y-.18f,tip,z),Rect(1.62f,2.11f,y+2.49f,tip,z),access?Insulation:Trim,42);
            if(access)Box(reach,2.19f,y,y+2.12f,0x425965,42,mid,z);
            for(int s=-1;s<=1;s+=2){
                float v=z+s*1.12f;
                Beam(V(foot-1,y+4.32f,v),V(tip,y+2.39f,v),.118f,Steel,41,5);
                if(far)continue;
                for(int j=0;j<5;j++){
                    float p=foot+reach*j/5;
                    Beam(V(p,y,v),V(p,y+2.21f,v),.105f,tone,42,4);
                    if(!access)Beam(V(p,y,v),V(p+reach*.2f,y+2.21f,v),.102f,Steel,41,4);
                }
                if(!access){
                    Beam(V(foot,y+.68f,z+s*.54f),V(tip,y+.68f,z+s*.54f),.28f,Insulation,42,10);
                    Beam(V(tip,y+.68f,z+s*.54f),V(tip+1.28f,y+.68f,z+s*.54f),.33f,Hot,41,10);
                }
            }
        }
        void WaterTower39(){
            // Open trestle and suspended sound-suppression reservoir.
            var c=V(43,0,19);
            int n=far?12:36;
            for(int i=0;i<8;i++){
                Vector3 A(int k,float y)=>c+Polar(7.8f-y*.017f,y,k*Mathf.PI/4);
                Beam(A(i,0),A(i,75),.51f,Insulation,42,far?5:12);
                Drum(far?8:14,1.31f,1.07f,-3,1.3f,Concrete,43,A(i,0).x,A(i,0).z);
                int spans=far?3:6;
                for(int j=0;j<spans;j++){
                    float a=75f*j/spans,b=75f*(j+1)/spans;
                    Beam(A(i,b),A(i+1,b),.22f,White,42,4);
                    Beam(A(i,a),A(i+1,b),.15f,White,42,4);
                    if(!far)Beam(A(i,b),A(i+1,a),.13f,Trim,42,4);
                }
            }
            Drum(n,1.74f,1.74f,-3,71,Trim,42,c.x,c.z);
            Drum(n,1.75f,6.35f,70,74,Insulation,42,c.x,c.z);
            Drum(n,6.35f,7.52f,74,76,Insulation,42,c.x,c.z);
            Drum(n,7.52f,7.52f,76,84,White,42,c.x,c.z);
            Drum(n,7.79f,7.79f,83.76f,84,Steel,41,c.x,c.z);
            Drum(n,7.65f,1.26f,84,86.52f,Insulation,42,c.x,c.z);
            Drum(n,1.26f,1.23f,86.52f,87.65f,Trim,42,c.x,c.z);
            if(far)return;
            for(int j=-1;j<=1;j++){
                float z=c.z+j*1.62f;
                Beam(V(39,1,z),V(39,74,z),.42f,Steel,41,12);
                Beam(V(39,1,z),V(19,1,z),.42f,Steel,41,12);
            }
            for(int i=0;i<32;i++){
                var a=c+Polar(7.7f,84,i*Mathf.PI/16);var b=c+Polar(7.7f,84,(i+1)*Mathf.PI/16);
                Beam(a,a+Vector3.up,.065f,Steel,41,4);
                Beam(a+Vector3.up,b+Vector3.up,.071f,Steel,41,4);
            }
        }
        void ArtemisPad(){
            MobileBase();MobileTower();WaterTower39();
            Umbilical39(140,-2.2f,5.6f);Umbilical39(180,2.15f,5.6f);
            Umbilical39(200,-1.5f,6.3f);Umbilical39(240,1.25f,6.55f);
            Umbilical39(274,-3.24f,8.03f,true);Umbilical39(280,2.31f,7.61f);
            Lightning(-55,-47,152,30);Lightning(55,-47,152,30);Lightning(0,69,152,30);
            // Polyline samples of a symmetric sag on all three catenary spans.
            var tips=new[]{V(-55,182,-47),V(55,182,-47),V(0,182,69)};
            for(int i=0;i<3;i++){
                Vector3 At(float t)=>Vector3.Lerp(tips[i],tips[(i+1)%3],t)-Vector3.up*(22*t*(1-t));
                int n=far?2:12;
                for(int j=0;j<n;j++)Beam(At(j/(float)n),At((j+1)/(float)n),.093f,Steel,41,4);
            }
        }
    }
}
