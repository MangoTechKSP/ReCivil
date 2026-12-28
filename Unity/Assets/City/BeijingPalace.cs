using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Local Z follows the Meridian Gate / Shenwu Gate axis. Each section
        // owns a separate collision shell and can independently step down in LOD.
        static readonly Mark[] BeijingPalaceSet={
            new Mark("MeridianGate","Meridian Gate of the Forbidden City",39.912507,116.390996,425,37.95f,2.2f),
            new Mark("ForbiddenCity","Forbidden City · Three Great Halls",39.915833,116.390830,425,35.05f,2.2f),
            new Mark("InnerCourt","Forbidden City · Inner Court",39.919159,116.390664,435,31,2.2f)
        };
        bool BuildBeijingPalace(){
            switch(l.Id){
                case "MeridianGate": ImperialApproach();break;
                case "ForbiddenCity": ImperialTerrace();break;
                case "InnerCourt": ImperialResidence();break;
                default:return false;
            }
            return true;
        }
        const int VermilionWall=0xa03d30, JadeLintel=0x276061, WhiteMarble=0xd6cfc0, TileGold=0xd68927;

        // A varying slope at the hip, an upward sweep at each corner and a
        // parallel painted fascia. A short ridge produces a pyramidal roof.
        void PalaceRoof(float x,float z,float w,float d,float low,float high,bool apron=false){
            float ridge=w==d ? .22f : Mathf.Max(.45f,(w-d*.86f)*.5f);
            float end=apron?d*.32f:.16f;
            if(apron)ridge=w*.5f-d*.16f;
            float span=w*.5f;
            float lift=Mathf.Min(1.65f,(high-low)*.34f);
            Vector3 hip(float t,int i,int j){
                return V(x+i*Mathf.Lerp(span,ridge,t),low+(high-low)*t*(.55f+.45f*t)+lift*(1-t)*(1-t),
                    z+j*Mathf.Lerp(d*.5f,end,t));
            }
            int rows=far?1:3;
            for(int k=0;k<4;k++){
                int i=(k==0 || k==3)?-1:1,j=k<2?1:-1;
                bool along=k%2==0;
                int cols=far?2:(along?6:4);
                Vector3 point(float t,float s) {
                    var p=Vector3.Lerp(hip(t,i,j),hip(t,along?-i:i,along?j:-j),s);
                    float edge=Mathf.Abs(2*s-1);
                    p.y-=lift*(1-edge*edge*edge*edge)*(1-t)*(1-t);
                    return p;
                }
                for(int a=0;a<cols;a++){
                    float u=(float)a/cols,v=(float)(a+1)/cols;
                    for(int b=0;b<rows;b++){
                        float t=(float)b/rows,r=(float)(b+1)/rows;
                        Quad(point(t,u),point(t,v),point(r,v),point(r,u),along?TileGold:0xc97c23,17);
                    }
                    if(!far) {
                        var p=point(0,u);var q=point(0,v);
                        Quad(p-Vector3.up*.5f,q-Vector3.up*.5f,q,p,JadeLintel);
                        Quad(p,q,q+Vector3.up*.16f,p+Vector3.up*.16f,0xffc858,5);
                    }
                }
                if(!far){
                    for(int a=0;a<rows;a++)
                        Beam(hip((float)a/rows,i,j),hip((float)(a+1)/rows,i,j),.29f,0xeeaa3b,0,4);
                    // Low relief at the ends of the diagonal ridges. Use the
                    // longest row only on Taihe Hall, with a shorter train on
                    // lesser roofs. Omit these pieces at the distant LOD.
                    int figures=w>60 && d>32?10:w>40?6:0;
                    for(int a=0;a<figures;a++){
                        var foot=hip(.035f+.026f*a,i,j);
                        var head=foot+V(i*.11f,.75f,j*.11f);
                        Beam(foot,head,.2f,0xffbd4c,0,4);
                    }
                }
            }
            if(apron)return;
            Box(ridge*2+.48f,.74f,high-.2f,high+.45f,0xffbd4c,0,x,z);
            if(!far)for(int s=-1;s<=1;s+=2){
                float a=x+s*ridge;
                Beam(V(a,high-.35f,z),V(a+s*.6f,high+1.06f,z),.54f,0xe39a2e,0,5);
                if(w>32)Beam(V(a+s*.6f,high+1.06f,z),V(a-s*.54f,high+1.31f,z),.26f,0xf7b33a,0,4);
            }
        }

        // Only the major halls have open porticoes, brackets and panel doors.
        void PalaceHall(float x,float z,float w,float d,float floor,float top,int bays,bool twin=true){
            float h=top-floor, e=floor+h*(twin?.36f:.48f);
            Box(w*.77f,d*.77f,floor-.18f,e+.4f,VermilionWall,8,x,z);
            Box(w*.93f,d*.91f,e-1.05f,e+.2f,JadeLintel,0,x,z);
            if(!far){
                for(int s=-1;s<=1;s+=2){
                    for(int n=0;n<=bays;n++){
                        float pitch=w*.85f/bays, a=x+(n-bays*.5f)*pitch;
                        float front=z+s*d*.433f;
                        Beam(V(a,floor,front),V(a,e-.8f,front),.41f,0xbd3524,0,6);
                        Box(1.45f,1.2f,e-1.42f,e-.74f,0x38837b,0,a,front);
                        if(bays>=7){
                            Box(1.19f,1.19f,floor,floor+.38f,WhiteMarble,0,a,front);
                            Box(2.23f,1.53f,e-1.16f,e-.89f,0xd6a34d,0,a,front);
                        }
                        if(n==0 || n==bays-1 || n==bays)continue;
                        float door=a+pitch*.5f;
                        Box(pitch*.85f,.24f,floor+.6f,e-1.7f,0x502b20,0,door,z+s*d*.386f);
                        Box(pitch*.77f,.3f,floor+.34f*(e-floor),e-1.9f,0xe6954c,5,door,z+s*d*.387f);
                        Box(.27f,.38f,floor+.3f,e-1.65f,VermilionWall,0,door,z+s*d*.389f);
                    }
                    if(bays>=7){
                        float side=s*w*.425f;
                        for(int n=1;n<5;n++){
                            float depth=z+(n-2.5f)*d*.1732f;
                            Beam(V(x+side,floor,depth),V(x+side,e-.86f,depth),.41f,0xb83527,0,6);
                        }
                    }
                }
            }
            if(twin){
                PalaceRoof(x,z,w,d,e,floor+h*.576f,true);
                Box(w-.29f*d,d*.67f,e+1,floor+h*.619f,JadeLintel,8,x,z);
                PalaceRoof(x,z,w-d*.19f,d*.8f,floor+h*.607f,top-.83f);
            }else PalaceRoof(x,z,w,d,e,top-.83f);
        }

        // Long dormitories and galleries use just two slopes and two hips,
        // even in the near mesh. No separate GameObjects per courtyard.
        void PalaceWing(float x,float z,float w,float d,float baseY=.4f,float h=9,int tile=0xc6812b){
            float e=baseY+h*.65f;
            Box(w-1.8f,d-1.8f,baseY-.15f,e,VermilionWall,8,x,z);
            var rect=Rect(w,d,e,x,z);
            var offset=V(Mathf.Max(0,w-d)*.5f,0,Mathf.Max(0,d-w)*.5f);
            var p=V(x,baseY+h,z);
            for(int i=0;i<4;i++){
                var a=rect[i];var b=rect[(i+1)%4];
                var c=p+offset*((w>=d?i==0 || i==1:i==0 || i==3)?1:-1);
                if((i%2==0)==(w>=d) && w!=d)Quad(a,b,c,2*p-c,tile);
                else m.Tri(World(a),World(b),World(c),tile);
            }
            if(!far){
                if(Mathf.Abs(d-w)>2)Box(Mathf.Max(.43f,w-d),Mathf.Max(.43f,d-w),baseY+h-.32f,baseY+h+.33f,0xe4ad4c,0,x,z);
                Box(w-1,d-1,e-.45f,e+.11f,JadeLintel,0,x,z);
            }
        }

        void PalaceWall(float x,float z,float w,float d,float h){
            Loft(Rect(w,d,-7,x,z),Rect(w-2,d-2,h,x,z),VermilionWall,8);
            Box(w-1,d-1,h,h+.58f,0xa49781,0,x,z);
            if(!far)Box(w-.8f,d-.8f,-5,1.2f,0x766e64,15,x,z);
        }
        void PalaceGround(float start,float end,bool south){
            float z=(start+end)*.5f,d=end-start+.6f;
            Box(744,d,-7,.48f,0x918577,0,0,z);
            Quad(V(-367,.5f,end),V(367,.5f,end),V(367,.5f,start),V(-367,.5f,start),0xa49988,15);
            Box(11,d,.45f,.62f,0xd7cbb6,0,0,z);
            for(int s=-1;s<=1;s+=2){
                PalaceWall(s*371,z,10,d,9.6f);
                if(south)continue;
                PalaceWing(s*118,z,10,d-4,.4f,8.5f);
                if(!far)PalaceColonnade(s*113.5f,start+2,end-2);
            }
        }
        void PalaceColonnade(float x,float start,float end){
            float depth=end-start;
            Box(.54f,depth,1,5.14f,0x653025,0,x,start+depth*.5f);
            int count=Mathf.CeilToInt(depth/5);
            for(int i=0;i<count;i++)
                Box(.81f,.49f,.6f,5.58f,0xb3392a,0,x,start+depth*(i+.5f)/count);
        }
        void PalaceCorner(float x,float z){
            Box(23,23,7,15,VermilionWall,0,x,z);
            // Cruciform roof with projecting gables and a third lantern tier.
            PalaceWing(x,z,34,17,10,9);
            PalaceWing(x,z,17,34,10.1f,9);
            Box(17,17,15,21,JadeLintel,0,x,z);
            PalaceRoof(x,z,22,22,19,23,true);
            Box(12,12,20,24,VermilionWall,0,x,z);
            PalaceRoof(x,z,16,16,23,26);
            Drum(6,1,.16f,26,28,Gold,0,x,z);
        }
        // Three masonry tunnels pass through the main gate. The soffit is
        // built in short strips so the opening survives at either LOD.
        void PalacePortals(float z,float baseHeight) {
            const float r=3.65f;
            int segments=far?5:10;
            for(int j=-1;j<=1;j++){
                float x=j*15;
                for(int a=0;a<segments;a++){
                    float t=a*Mathf.PI/segments,t2=(a+1)*Mathf.PI/segments;
                    Vector3 arch(float u,float side)=>V(x-r*Mathf.Cos(u),4.7f+r*Mathf.Sin(u),z+side*11);
                    var p=arch(t,-1);var q=arch(t2,-1);
                    var c=arch(t,1);var d=arch(t2,1);
                    Quad(q,p,V(p.x,baseHeight,p.z),V(q.x,baseHeight,q.z),VermilionWall,8);
                    Quad(c,d,V(d.x,baseHeight,d.z),V(c.x,baseHeight,c.z),VermilionWall,8);
                    Quad(c,p,q,d,0x4d2f26);
                    if(!far)Beam(p,q,.28f,WhiteMarble,0,4);
                }
                if(j<1)Box(15-r*2,22,-5,baseHeight,VermilionWall,8,x+7.5f,z);
                for(int s=-1;s<=1;s+=2){
                    float side=x+s*r;
                    Quad(V(side,.38f,-11+z),V(side,4.7f,-11+z),V(side,4.7f,11+z),V(side,.38f,11+z),0x533229);
                }
            }
            for(int s=-1;s<=1;s+=2)Box(48-15-r,22,-5,baseHeight,VermilionWall,8,s*(48+15+r)*.5f,z);
            Box(96,23,baseHeight,baseHeight+.65f,WhiteMarble,0,0,z);
            if(!far)for(int s=-1;s<=1;s+=2){
                float depth=z+11*s;
                Box(5.8f,.47f,baseHeight-3,baseHeight-.55f,0xb58638,0,0,depth);
                Box(5.2f,.54f,baseHeight-2.77f,baseHeight-.8f,0x262d39,0,0,depth);
            }
        }

        void ImperialApproach(){
            PalaceGround(-11,245,true);
            Box(98,100,-6,.53f,0xa49b8a,0,0,-56);
            PalacePortals(0,12.7f);
            PalaceHall(0,0,71,31,13.35f,37.95f,9);
            for(int s=-1;s<=1;s+=2) {
                PalaceWall(s*216,0,311,10,9.6f);
                PalaceCorner(s*370,0);
                // The two forward arms and four towers outline the U of Wumen.
                PalaceWall(s*56,-44,21,110,12.5f);
                PalaceWing(s*56,-43,11,80,13,7);
                for(int end=0;end<2;end++){
                    float z=-90*end;
                    Box(20,20,11,20,VermilionWall,0,s*56,z);
                    PalaceRoof(s*56,z,24,24,19,23,true);
                    Box(16,16,20,24,JadeLintel,0,s*56,z);
                    PalaceRoof(s*56,z,20,20,23,29);
                    Drum(6,1,.12f,29,31,Gold,0,s*56,z);
                }
                PalaceWing(s*117,127,12,230,.46f,9);
                if(!far)PalaceColonnade(s*111.5f,13,241);
                PalaceWing(s*76,162,70,15,.47f,11);
                PalaceWing(s*56,162,26,20,.47f,15);
                PalaceWing(s*119,88,22,36,.47f,14);
            }
            Box(77,36,.49f,3.35f,WhiteMarble,15,0,162);
            PalaceHall(0,162,68,28,3.35f,24,9);
            PalaceSteps(0,144,22,9,3.35f);
            // Inner Golden Water River, five separate marble bridges.
            float bend(float x)=>97+20*Mathf.Cos(x*.031f);
            for(int i=-14;i<14;i++){
                float x=i*8,next=x+8;
                Quad(V(x,.72f,bend(x)+7),V(next,.72f,bend(next)+7),
                     V(next,.72f,bend(next)-7),V(x,.72f,bend(x)-7),0x45635d,16);
                if(!far)for(int s=-1;s<=1;s+=2)Beam(V(x,.88f,bend(x)+s*7),
                    V(next,.88f,bend(next)+s*7),.52f,WhiteMarble,0,4);
            }
            for(int j=-2;j<=2;j++){
                float x=j*16,z=bend(x),width=j==0?9:6;
                Box(width,20,.7f,1.57f,WhiteMarble,15,x,z);
                for(int s=-1;s<=1;s+=2){
                    Box(.48f,20,1.57f,2.46f,WhiteMarble,0,x+s*width*.46f,z);
                    if(!far)for(int n=-3;n<=3;n++)Box(.63f,.63f,2.35f,2.84f,WhiteMarble,0,x+s*width*.46f,z+3*n);
                }
            }
        }

        void PalaceSteps(float x,float z,float width,float run,float top){
            int n=far?1:Mathf.CeilToInt((top-.5f)*2);
            for(int k=0;k<n;k++) {
                float a=k/(float)n,b=(k+1f)/n;
                var p=V(x-width*.5f,.53f+a*(top-.53f),z+run*(a-1));
                var q=V(x-width*.5f,.53f+b*(top-.53f),z+run*(b-1));
                var u=Vector3.right*width;
                if(far)Quad(p,q,q+u,p+u,WhiteMarble);
                else{
                    var mid=V(p.x,q.y,p.z);
                    Quad(p,mid,mid+u,p+u,0x91877b);
                    Quad(mid,q,q+u,mid+u,WhiteMarble);
                }
            }
            for(int s=-1;s<=1;s+=2){
                float a=x+s*width*.5f;
                Beam(V(a,.7f,z-run),V(a,top+.2f,z),.56f,WhiteMarble,0,4);
                Quad(V(a,.3f,z-run),V(a,.7f,z-run),V(a,top,z),V(a,.3f,z),WhiteMarble);
            }
        }

        void ImperialTerrace(){
            PalaceGround(-125,200,false);
            // Three courses of white marble form an I-shaped dais. The
            // northern section is wider again beneath Baohe Hall.
            for(int t=0;t<3;t++){
                float y=.53f+t*2.53f,cap=y+2.53f, dx=t*4;
                Box(148-dx,89-dx,y,cap,WhiteMarble,15,0,2);
                Box(50-dx,78+dx,y,cap-.02f,WhiteMarble,15,0,74);
                Box(126-dx,68-dx,y,cap,WhiteMarble,15,0,132);
                for(int s=-1;s<=1;s+=2){
                    float z=dx*.5f-42.5f;
                    Box(.75f,89-dx,cap,cap+.81f,WhiteMarble,0,s*(73-dx*.5f),2);
                    Box(35-dx*.5f,.7f,cap,cap+.86f,WhiteMarble,0,s*(54-dx*.25f),z);
                    Box(.75f,68-dx,cap,cap+.81f,WhiteMarble,0,s*(62-dx*.5f),132);
                    if(!far)for(int a=0;a<9;a++){
                        Box(1,1,cap+.7f,cap+1.34f,WhiteMarble,0,s*(38+a*(4.3f-.06f*dx)),z);
                        Box(1,1,cap+.7f,cap+1.34f,WhiteMarble,0,s*(73-dx*.5f),z+9*a);
                    }
                }
            }
            for(int i=-1;i<=1;i++)PalaceSteps(i*27,-38.5f,i==0?19:11,21,8.12f);
            PalaceHall(0,7,69,39,8.12f,35.05f,11);
            if(!far){
                // Dragon ramp and paired incense vessels on the southern dais.
                var left=V(-2.65f,.87f,-59.5f);var right=V(2.65f,.87f,-59.5f);
                var rise=V(0,7.78f,21);
                Quad(left,left+rise,right+rise,right,0xdacfc2,15);
                for(int s=-1;s<=1;s+=2){
                    var p=s<0?left:right;
                    Beam(p,p+rise,.36f,WhiteMarble,0,6);
                    for(int k=0;k<5;k++){
                        float x=s*(14+k*11);
                        Drum(8,1.5f,1.25f,8.12f,8.73f,WhiteMarble,0,x,-28);
                        Drum(8,.62f,1.09f,8.73f,9.95f,0x405850,0,x,-28);
                        Drum(8,1.28f,.26f,9.95f,10.84f,0x3e544b,0,x,-28);
                    }
                }
                // Gold framing and a deep indigo plaque under the main ridge.
                Box(6.2f,.54f,18.1f,22.4f,0xca923f,0,0,-6.26f);
                Box(5.69f,.6f,18.39f,22.11f,0x1e3042,0,0,-6.29f);
            }
            PalaceHall(0,72,26,26,8.12f,26.4f,3,false);
            Drum(8,1.34f,.29f,25.8f,28.4f,Gold,0,0,72);
            PalaceHall(0,130,54,30,8.12f,32,9);
            for(int s=-1;s<=1;s+=2) {
                PalaceWing(s*109,-71,22,50,.5f,17);
                PalaceWing(s*109,-71,16,43,12,10);
                PalaceWing(s*108,101,23,36,.5f,14);
                PalaceWing(s*74,181,80,12,.5f,8);
                PalaceWing(s*370,-5,23,49,9.6f,13);
            }
        }
        void ImperialResidence(){
            PalaceGround(-170,197,false);
            Box(139,151,.44f,3.5f,WhiteMarble,15,0,-6);
            Box(133,143,3.5f,4.5f,0xb8ae9e,15,0,-6);
            PalaceSteps(0,-77.5f,18,16,4.5f);
            PalaceHall(0,-163,43,20,1.15f,17.8f,5,false);
            Box(54,27,.48f,1.18f,WhiteMarble,15,0,-163);
            PalaceHall(0,-46,53,28,4.5f,24.8f,9);
            PalaceHall(0,-8,21,21,4.5f,18,3,false);
            Drum(8,1.27f,.18f,17.65f,19.6f,Gold,0,0,-8);
            PalaceHall(0,24,52,23,4.5f,22,9);
            Box(175,88,.45f,.81f,0x70804e,19,0,120);
            Box(10,88,.8f,1,0xb9ad95,0,0,120);
            PalaceWing(0,111,33,17,1,12);
            PalaceWing(0,132,21,13,1,11);
            PalacePortals(197,10.2f);
            PalaceHall(0,197,49,23,10.85f,31,7);
            for(int s=-1;s<=1;s+=2){
                PalaceWall(s*209,197,324,10,9.6f);
                PalaceCorner(s*370,197);
                PalaceWing(s*90,-22,11,180,.54f,9);
                PalaceWing(s*84,-139,44,13,.54f,9);
                PalaceWing(s*65,-80,10,22,.54f,11);
                PalaceWing(s*64,13,10,75,4.48f,9);
                PalaceWing(s*65,63,34,14,4.48f,10);
                PalaceWing(s*52,170,91,10,.6f,9);
                PalaceWing(s*89,122,9,85,.6f,10);
                PalaceWing(s*55,115,16,16,.75f,10);
                PalaceWing(s*35,148,19,17,.75f,10);
                PalaceWing(s*47,87,25,12,.75f,9);
            }
        }
    }
}
