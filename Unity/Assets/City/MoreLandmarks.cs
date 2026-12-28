using UnityEngine;
namespace ReCivil {
    public sealed partial class Landmark {
        void WorldSites(){
            switch(l.Id){
                case "Sail":SailHotel();break;
                case "DubaiFrame":DubaiFrame();break;
                case "Skytree":SkyTree();break;
                case "Willis":ChicagoTubes();break;
                case "Hancock":ChicagoBrace();break;
                case "Lotte":Lotte();break;
                case "Transamerica":Transamerica();break;
                case "Umeda":Umeda();break;
                case "Merdeka":Merdeka();break;
                case "Eureka":Eureka();break;
                case "Gateway":GatewayArch();break;
                case "Eye":MillenniumWheel();break;
                case "Auckland":SkyTower();break;
                case "Louvre":Louvre();break;
                case "Atomium":Atomium();break;
                case "BerlinTV":Fernsehturm();break;
                default:throw new System.InvalidOperationException(l.Id);
            }
        }
        void SailHotel(){
            // A projecting atrium membrane and a curved exoskeleton wrap the two wings.
            int n=far?7:24,slices=far?4:14;
            Vector3 Front(float t,float k){
                float w=31-15*t;
                return V(38-61*t*t+(1-k*k)*10,12+t*215,w*k);
            }
            Vector3 Spine(float t,int s)=>V(-44+5*t,12+t*215,s*(11-5*t));
            Vector3 Arch(float t,int s)=>V(44-82*t*t+8*Mathf.Sin(t*Mathf.PI),-2+286*t,(38-30*t*t)*s);
            Drum(far?12:36,56,52,-7,12,0xd4ccc3,15,0,0,.75f);
            Drum(far?8:24,13,8,2,275,0x447282,3,-41);
            for(int i=0;i<n;i++){
                float a=i/(float)n,b=(i+1f)/n;
                for(int j=0;j<slices;j++){
                    float p=-1+2f*j/slices,q=p+2f/slices;
                    var pa=Front(a,p);var qa=Front(a,q);var pb=Front(b,p);var qb=Front(b,q);
                    Quad(qa,pa,pb,qb,i%2==0?0xf1eee1:0xd6dfe4);
                    if(!far){
                        var d=V(.1f,0,0);
                        Quad(qa+d,pa+d,pa+d+Vector3.up*.48f,qa+d+Vector3.up*.48f,0x77bec9,5);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    var p=Front(a,s);var q=Front(b,s);var r=Spine(a,s);var u=Spine(b,s);
                    Quad(r,p,q,u,0x38697f,4,a*215);
                    Beam(Arch(a,s),Arch(b,s),2.18f,White,0,far?4:7);
                    Beam(p,q,1.24f,White,0,4);
                    if(!far){
                        Beam(p,r,.61f,0xb8d5db,0,4);
                        if(i%4==0){
                            var k=Arch((i+2f)/n,s);var joint=Spine(b,s);
                            Beam(k,joint,1.22f,White);
                            Beam(Arch(a,s),joint,.94f,0xd5d6d7);
                        }
                    }
                }
            }
            Quad(Spine(1,-1),Spine(1,1),Front(1,1),Front(1,-1),Pale);
            // The cantilevered restaurant faces the Gulf, the helipad the shore.
            Box(15,53,194,203,0x385e73,3,-62);
            Box(17,54,202,204,White,0,-62);
            Beam(V(-69,194,-18),V(-43,170,-7),1.55f,White);
            Beam(V(-69,194,18),V(-43,170,7),1.55f,White);
            Drum(far?12:36,12,14,207,210,0x476f61,0,32);
            Beam(V(33,207,0),V(0,181,0),2.47f,White);
            Box(32,5,206,209,White,0,10);
            if(!far){
                for(int s=-1;s<=1;s+=2)Box(1,8,210,210.1f,White,0,32+s*2.4f);
                Box(5,1,210,210.1f,White,0,32);
                JoinRings(Ring(36,10,210.15f,0,1,32),Ring(36,10.53f,210.15f,0,1,32),Gold,0,true);
            }
            SpireAt(-39,0,267,321,2.8f);
        }
        void SpireAt(float x,float z,float y,float h,float r){
            Drum(far?5:10,r,.18f,y,h,Steel,0,x,z);
            Drum(6,.53f,.39f,h-1.2f,h,0xff4f31,5,x,z);
        }
        void DubaiFrame(){
            const int bronze=0xc69540,brass=0xe1b666;
            float top=l.Height,w=95.53f;
            Box(w,20,-3,11,bronze,0);
            Box(w,19,top-10.8f,top,brass);
            for(int s=-1;s<=1;s+=2){
                float x=s*(w*.5f-5.6f);
                Box(11.2f,19,8,top-7,bronze,0,x);
                Box(7.2f,19.6f,10,top-9,0x927338,3,x);
                Box(11.65f,14.1f,10,top-9,0x7b6a3a,4,x);
                for(int side=-1;side<=1;side+=2){
                    float z=side*9.9f;
                    Beam(V(x+s*5,1,z),V(x+s*5,top-.51f,z),.42f,0xffc055,5,4);
                    Beam(V(x-s*5,1,z),V(x-s*5,top-.51f,z),.42f,brass,0,4);
                    if(!far)for(int i=0;i<19;i++){
                        float y=11.5f+i*6.57f;
                        var a=V(x,y,z);var b=V(x,y+6.55f,z);
                        for(int k=-1;k<=1;k+=2){
                            var c=V(x+k*5.53f,y+3.275f,z);
                            Beam(a,c,.45f,brass,0,4);Beam(c,b,.45f,brass,0,4);
                        }
                    }
                }
                float edge=s*9.54f;
                Box(w-12,.2f,top-7,top-3,0x5c676b,3,0,edge);
                Box(w,.2f,top-10,top-9.2f,0xffc262,5,0,edge);
                Box(w-12,.2f,3,7,0x8c6634,9,0,s*10.1f);
            }
        }
        void SkyTree(){
            // The tripod at street level transitions into a circular top lattice.
            int n=far?9:18,layers=far?10:36;
            Vector3 Chord(int i,float t){
                float theta=Turn*i/n;
                float blend=Mathf.Clamp01(1-t/.66f);
                float r=Mathf.Lerp(31,7.6f,1-(1-t)*(1-t));
                float section=.91f+.285f*Mathf.Cos(3*theta);
                return Polar(r*Mathf.Lerp(1,section,blend),-3+498*t,theta);
            }
            Drum(far?9:18,9.3f,5.7f,-3,495,0x566776,3);
            for(int i=0;i<n;i++)for(int k=0;k<layers;k++){
                float a=k/(float)layers,b=(k+1f)/layers;
                Vector3 p=Chord(i,a),q=Chord(i+1,a),r=Chord(i,b),s=Chord(i+1,b);
                Beam(p,r,Mathf.Lerp(1.05f,.47f,a),White,i%(n/3)==0?5:0,3);
                Beam(p,q,.34f,Steel,0,3);
                Beam(k%2==0?p:q,k%2==0?s:r,.44f,White,0,3);
            }
            n=far?12:36;
            Drum(n,13,24,315,340,0xe5e8e6);
            Drum(n,24,24.5f,340,351,0x5789ac,4);
            Drum(n,24.5f,19,351,354,0x88d6f2,5);
            Drum(n,19,14,354,370,Steel);
            Drum(n,8,14,424,441,White);
            Drum(n,14,14.5f,441,451,Glass,3);
            Drum(n,14.5f,11,451,454,0x9addfc,5);
            if(!far)for(int i=0;i<72;i++){
                float a=i*Turn/36;
                Beam(Polar(14.5f,438+i*.17f,a),Polar(14.5f,438+(i+1)*.17f,a+Turn/36),.56f,White,0,4);
            }
            Drum(n,8.2f,5.5f,483,497,White);
            Drum(10,5.5f,3.25f,497,582,Steel);
            Drum(10,3.25f,2.4f,582,623,White);
            for(int k=0;k<9;k++)Drum(10,5.8f-.39f*k,5.8f-.39f*k,514+k*12,515+k*12,0xe3ecf4,k%3==1?5:0);
            SpireAt(0,0,623,l.Height,1.45f);
        }
        void ChicagoTubes(){
            // West to east, south row first. NW/SE stop at 50, NE/SW at 66,
            // N/E/S at 90. The centre and west tubes carry the two aerials.
            float[] tower={267,355,203,442,442,355,203,355,267};
            int charcoal=0x353939;
            Box(86,86,-5,9,charcoal,15);
            for(int k=0;k<9;k++){
                int x=k%3-1,z=k/3-1;float h=tower[k];
                float cx=x*22.86f,cz=z*22.86f;
                var corners=Rect(22.86f,22.86f,9,cx,cz);
                for(int i=0;i<4;i++){
                    int other=k+(i==0?3:i==1?1:i==2?-3:-1);
                    bool exposed=i==0?z==1:i==1?x==1:i==2?z==-1:x==-1;
                    float y=exposed?9:tower[other];
                    if(y>=h)continue;
                    Vector3 a=corners[i],b=corners[(i+1)%4],v=Vector3.up*(h-9),u=Vector3.up*(y-9);
                    var face=Vector3.Cross(b-a,Vector3.up).normalized;
                    Quad(a+u,b+u,b+v,a+v,0x344149,4,y);
                    // The dark service belts continue around the re-entrant
                    // corners above a setback even in the distant mesh.
                    foreach(int floor in new[]{110,205,275,360,431}){
                        if(floor<=y || floor>=h-6)continue;
                        var band=face*.12f+Vector3.up*(floor-9);
                        Quad(a+band,b+band,b+band+Vector3.up*6,a+band+Vector3.up*6,charcoal);
                    }
                    if(!far){
                        for(int j=0;j<5;j++){
                            var r=Vector3.Lerp(a,b,j/5f);
                            Beam(r+u,r+v,.43f,charcoal,0,4);
                        }
                    }
                }
                Box(22.86f,22.86f,h-.75f,h,charcoal,0,cx,cz);
            }
            SpireAt(-22.86f,0,442,527,2.42f);SpireAt(0,0,442,520,2.45f);
            for(int j=0;j<4;j++)for(int s=0;s<=1;s++)
                Drum(8,1.86f-.29f*j,1.73f-.29f*j,464+j*14,468+j*14,0xad4a3c,0,-22.86f*s);
        }
        void ChicagoBrace(){
            const int joist=0x252f36;
            Vector3[] Row(float t)=>Rect(82-33*t,52-21.4f*t,t*344);
            Box(82,52,-5,3,joist);
            for(int i=0;i<5;i++){
                var a=Row(i*.2f);var b=Row(i*.2f+.2f);
                Loft(a,b,0x40505b,3,i==4,i*68.8f);
                for(int j=0;j<4;j++){
                    int k=(j+1)%4;
                    Beam(a[j],b[j],1.46f,joist,0,4);
                    Beam(a[j],b[k],1.42f,joist,0,4);Beam(a[k],b[j],1.42f,joist,0,4);
                    Beam(a[j],a[k],1.37f,joist,0,4);
                    if(!far)for(int t=1;t<5;t++)Beam(Vector3.Lerp(a[j],a[k],t*.2f),Vector3.Lerp(b[j],b[k],t*.2f),.41f,joist,0,4);
                }
            }
            Box(49.7f,31.8f,337,341,0xf5d68b,5);
            Box(50,32,341,344,joist);
            for(int i=-1;i<=1;i+=2){
                SpireAt(i*15,0,344,i==1?457:448,2.44f);
                for(int j=0;j<5;j++)Drum(8,2.12f-.36f*j,1.96f-.36f*j,359+j*19,369+j*19,0x9b3c33,0,i*15);
            }
        }
        void Lotte(){
            int n=far?12:32,k=far?7:23;
            Vector3[] Shell(float t){
                float radius=42-10*t-19*t*t;
                return Track(n,radius,radius,500*t,3.6f-1.47f*t);
            }
            Box(90,85,-5,11,Glass,3);
            var prev=Shell(0);
            for(int j=1;j<=k;j++){
                float t=j/(float)k;
                var next=Shell(t);
                JoinRings(prev,next,0x78a1b0,3);
                for(int i=0;i<n;i++){
                    if(far && i%3!=0)continue;
                    Beam(prev[i],next[i],i%(n/4)==0?.75f:.27f,i%(n/4)==0?0xffdda1:0xc8d0cf,i%(n/4)==0?5:0,3);
                }
                prev=next;
            }
            Drum(n,13,12.7f,498,501,0x718d94);
            for(int i=0;i<n;i++){
                int j=(i+1)%n;
                if(i%(n/2)==0)continue;
                Vector3 Tip(int v){
                    float a=-Turn*v/n;
                    return Polar(9,555-43*Mathf.Pow(Mathf.Abs(Mathf.Cos(a)),3),a);
                }
                var a1=Tip(i);var b1=Tip(j);
                Quad(prev[i],prev[j],b1,a1,0xacc5ce,18);
                Beam(prev[i],a1,.41f,Steel,0,3);
                Beam(a1,b1,.44f,0xffebb9,5,3);
            }
        }
        void Transamerica(){
            const int stone=0xe5dfd0;
            Box(56,56,-5,6,stone,15);
            Loft(Rect(51,51,16),Rect(10,10,204),0xc5c4b8,1);
            Loft(Rect(10,10,204),Rect(.58f,.58f,259),stone,17);
            for(int side=-1;side<=1;side+=2){
                Loft(Rect(9,7,135,9*side),Rect(9,7,215,9*side),stone,15);
                Box(9,6,214,215.3f,Steel,0,side*9);
            }
            for(int side=0;side<4;side++){
                float a=side*Mathf.PI*.5f;
                for(int k=-2;k<=2;k++){
                    Vector3 p=Rotate(V(k*10.5f,5,26),a),q=Rotate(V((k+.5f)*10.5f,16,25),a);
                    Beam(p,q,1.05f,Pale,0,4);
                    Beam(p,Rotate(V((k-.5f)*10.5f,16,25),a),1.05f,Pale,0,4);
                }
                if(!far)for(int i=-6;i<=6;i++)Beam(Rotate(V(i*4.25f,16,25.5f),a),Rotate(V(i*.833f,204,5),a),.24f,stone,0,3);
                Beam(Rotate(V(5,204,5),a),V(0,259.5f,0),.22f,0xffdc9c,5,3);
            }
            Box(1.44f,1.44f,257,260,0xfcdd91,5);
        }
        void Umeda(){
            int n=far?18:48;
            Box(108,56,-5,13,Steel,3);
            for(int s=-1;s<=1;s+=2) {
                float x=39.9f*s;
                Box(27,54,13,147.3f,0x72959f,3,x);
                Box(11,56,13,147.3f,0x5d808f,4,x);
                for(int z=-1;z<=1;z+=2){
                    Box(1.6f,5,13,155,Steel,0,x+12*s,23*z);
                    Beam(V(x-13*s,119,z*16),V(s*4,151,z*4),1.64f,0x728f99,18);
                    if(!far)Beam(V(x-13*s,119,z*16+.8f),V(s*4,151,z*4+.8f),.31f,0x82beff,5);
                }
                SpireAt(s*48,0,150,190,1);
                Box(18,54,147,157,0x586a6a,0,x);
            }
            Box(58,8,84,94,Glass,3);
            // A roof garden suspended between the two towers, with an open circular void.
            float ri=16;
            var inner=Ring(n,ri,170);
            var outer=Track(n,48,27.5f,170,4.5f);
            JoinRings(Track(n,45,26,147,4.5f),outer,0x708a91,3);
            JoinRings(Ring(n,ri,147),inner,0x94a7b1,3,true);
            JoinRings(inner,outer,0xbab9ac,0,true);
            JoinRings(Ring(n,ri,169),Ring(n,ri,170.4f),0xb6cfe6,5,true);
            if(!far){
                JoinRings(Ring(n,19,170.12f),Ring(n,23,170.12f),0x567a54,0,true);
                for(int i=0;i<n;i++)Beam(inner[i],outer[i],.16f,Pale,0,3);
            }
        }
        void Merdeka(){
            Box(86,76,-8,18,0x668395,3);
            float[] y={0,74,152,241,317,375,451,503,518.2f};
            float[] radius={39,38,35,32,29,28,25,22,18};
            Vector3 Joint(int i,int j){
                float theta=-Turn*i/8+.085f*(j%2);
                float h=y[j]+(j==0 || j==8?0:(i%2==1?-1:1)*(j>5?5:13));
                return Polar(radius[j]*(i%2==0?1:.96f),h,theta)+V(j*.7f,0,j*.3f);
            }
            for(int i=0;i<8;i++){
                for(int j=0;j<8;j++){
                    var a=Joint(i,j);var b=Joint(i+1,j);var c=Joint(i+1,j+1);var d=Joint(i,j+1);
                    // Separate triangular panes with continuous vertical texture coordinates.
                    float width=(a-b).magnitude;
                    int tint=(i+j)%2==0?0x538fa3:0x437590;
                    m.Face(World(a),World(b),World(c),World(d),tint,3,width,y[j+1]-y[j],y[j]);
                    if(!far || j%2==0)Beam((i+j)%2==0?a:b,(i+j)%2==0?c:d,.49f,0xaed5dc,(i+j)%6==0?5:0,3);
                    Beam(a,d,.46f,0xc0d6d6,i%4==0?5:0,3);
                }
                var v=Joint(i,8);var u=Joint(i+1,8);var apex=V(17,551,3);
                m.Tri(World(v),World(u),World(apex),i%3==1?0xafd2de:0x739cb1,18);
                Beam(v,apex,.43f,White,0,3);
            }
            Drum(8,6,2.78f,523,601,0xb8d3da,18,17,3);
            SpireAt(17,3,597,l.Height,2.62f);
            Beam(V(13,543,3),V(17,675,3),.45f,0xd5e8ff,5,3);
        }
        void Eureka(){
            Box(72,61,-7,22,0x627079,4);
            int floors=far?4:24;
            for(int side=-1;side<=1;side+=2){
                float a=side*.329f;
                var o=Rotate(V(0,0,side*6.9f),a);
                Box(47,16,22,263,0x385673,3,o.x,o.z,a);
                Box(43,16,263,293,0xd4a447,18,o.x,o.z,a);
                for(int j=0;j<floors;j++){
                    float h=42+211f*j/floors;
                    Box(47.3f,16.33f,h,h+1.08f,0xb6c4cd,0,o.x,o.z,a);
                }
                for(int k=-1;k<=1;k+=2){
                    var p=Rotate(V(k*17,0,side*14.95f),a);
                    Box(1.33f,1.3f,21,293,k==1?0xa63425:White,0,p.x,p.z,a);
                }
            }
            Box(12,33,22,265,0x415461,4);
            Box(21,23,291,297.3f,0xbc9043,18);
            Box(4,4,280,284,0x789db2,9,0,19);
            Box(20,22,296.7f,297.3f,0xe7bf65,5);
        }
        void GatewayArch(){
            // A swept triangular section along the flattened weighted catenary.
            int n=far?20:76;
            Vector3[] Section(float t){
                float u=2.946f*t;
                float y=190.32f-195.32f*((float)System.Math.Cosh(u)-1)/((float)System.Math.Cosh(2.946)-1);
                var centre=V(91*t,y,0);
                float r=2.99f+6.50f*t*t*t*t;
                Vector3 normal=V(68.72f*(float)System.Math.Sinh(u),91,0).normalized;
                return new[]{centre-r*normal,centre+.5f*r*normal+Vector3.forward*r*.866f,
                    centre+.5f*r*normal-Vector3.forward*r*.866f};
            }
            var p=Section(-1);
            for(int i=0;i<n;i++){
                var q=Section((i+1f)*2/n-1);
                for(int j=0;j<3;j++){
                    int k=(j+1)%3;
                    Quad(p[j],p[k],q[k],q[j],j==0?0xbfc5c5:0xd7dcdf,18);
                    if(!far && j!=1 && Mathf.Abs(i-n/2)<8) {
                        var c=Vector3.Lerp(p[j],p[k],.5f)+Vector3.forward*(j==0?.15f:-.15f);
                        Box(.96f,.22f,c.y-.18f,c.y+.18f,0xe6c68b,5,c.x,c.z);
                    }
                }
                p=q;
            }
            for(int k=-1;k<=1;k+=2)Box(22,20,-3,.53f,Steel,0,k*90);
        }
        void MillenniumWheel(){
            // The two main supports are cantilevered from the riverside bank.
            Vector3 At(float t,float z,float r)=>V(r*Mathf.Cos(t),71.2f+r*Mathf.Sin(t),z);
            int n=far?32:96;
            for(int i=0;i<n;i++){
                float a=i*Turn/n,b=(i+1)*Turn/n;
                for(int s=-1;s<=1;s+=2){
                    Beam(At(a,s*2,59),At(b,s*2,59),.72f,0xb9bbc4,0,4);
                    if(!far){
                        Beam(At(a,s*2,59),At(b,-s*2,59),.27f,White,0,3);
                        if(i%3==0)Beam(V(0,71.2f,s*5.8f),At(a+s*.39f,s*2,59),.17f,Steel,0,3);
                    }else if(i%4==0)Beam(V(0,71.2f,s*5.8f),At(a,s*2,59),.28f,Steel,0,3);
                }
                if(i%(n/32)==0) {
                    Vector3 c=At(a,0,61.55f);
                    // Individual capsules remain horizontal around the wheel.
                    if(far)Box(5.63f,3.76f,c.y-1.67f,c.y+1.67f,Glass,0,c.x,c.z);
                    else {
                        Ball(c.x,c.y,c.z,3.69f,2.16f,0x87b2bf,9,6,.6f);
                        Box(5.94f,3.6f,c.y-1.79f,c.y-1.54f,0xbbe1f8,5,c.x,c.z);
                        for(int j=0;j<10;j++){
                            float v=j*Turn/10,w=(j+1f)*Turn/10;
                            Vector3 P(float t)=>c+V(0,2.16f*Mathf.Cos(t),2.23f*Mathf.Sin(t));
                            Beam(P(v),P(w),.134f,White,0,3);
                        }
                    }
                }
            }
            Beam(V(0,71.2f,-8),V(0,71.2f,9),3.2f,White,0,9);
            for(int s=-1;s<=1;s+=2){
                Beam(V(s*25,.7f,-23),V(0,71.2f,-5),1.95f,White);
                Beam(V(s*13,.7f,-31),V(0,71.2f,-7),.35f,Steel);
            }
            Box(51,19,-4,6,Steel,0,0,-12);
            Box(41,12,6,9,0x6f8085,3,0,-9);
        }
        void SkyTower(){
            int n=far?12:36;
            Drum(n,10,6,-6,231,0xc7c2bb);
            for(int i=0;i<8;i++){
                float a=i*Turn/8;
                Beam(Polar(16,-1,a),Polar(9,92,a),1.79f,Pale,0,4);
                if(!far)Beam(Polar(9,92,a),Polar(7,171,a),1.05f,Pale,0,4);
            }
            Drum(n,8,14,153,170,Steel);
            Drum(n,14,17,170,183,0x75a0b0,3);
            Drum(n,17,16,183,193,0x608495,4);
            for(int i=0;i<4;i++)Drum(n,17,17,174+5*i,175+5*i,0x8ecfe3,5);
            Drum(n,16,8,193,203,Pale);
            Drum(n,7,10,211,219,Steel);Drum(n,10,10,219,223,0x6d90a0,9);
            Drum(n,10,6,223,230,Pale);Drum(n,6,5.5f,230,238,0x78bedb,5);
            SpireAt(0,0,235,328,4.4f);
            for(int j=0;j<7;j++)Drum(9,4.95f-.38f*j,4.92f-.38f*j,249+j*9,250+j*9,Steel);
        }
        void Louvre(){
            var corners=Rect(35.4f,35.4f,.32f);var apex=V(0,21.6f,0);
            Box(37,37,-5,.32f,0xa6a69d,15);
            Box(32,31,.32f,.57f,0x556367);
            for(int i=0;i<4;i++){
                var p=corners[i];var q=corners[(i+1)%4];
                if(far || glass==null)m.Tri(World(p),World(q),World(apex),0x7a9fa7,18);
                else glass.Tri(World(p),World(q),World(apex),0x9db9b9);
                Beam(p,apex,.145f,0xbda97e,5,4);
                if(!far){
                    for(int k=1;k<18;k++){
                        float t=k/18f;
                        var a=Vector3.Lerp(p,q,t);
                        Beam(a,Vector3.Lerp(p,apex,t),.066f,Steel,0,3);
                        Beam(a,Vector3.Lerp(q,apex,1-t),.066f,Steel,0,3);
                    }
                    Beam(p,q,.25f,Gold,5,4);
                }
            }
            if(far)return;
            // Avoid an opaque triangle under the glass so the interior remains visible.
            for(int i=0;i<12;i++){
                float theta=i*Turn/12;
                Drum(8,.19f,.14f,.32f,4,0xbda26b,5,8*Mathf.Cos(theta),8*Mathf.Sin(theta));
            }
            Drum(24,4,4,.46f,1.55f,0xe2cda9,5);
        }
        void Atomium(){
            // The body-centred cubic unit cell stands on its space diagonal.
            Vector3[] nodes=new Vector3[9];
            nodes[0]=V(0,9,0);nodes[7]=V(0,93,0);nodes[8]=V(0,51,0);
            for(int i=0;i<3;i++){
                var v=Polar(39.6f,37,i*Turn/3);
                nodes[1<<i]=v;
                nodes[7-(1<<i)]=V(-v.x,65,-v.z);
                Beam(V(v.x*.83f,0,v.z*.83f),v,1.36f,Steel);
                Beam(V(v.x*1.16f,0,v.z*1.16f),v,1.36f,Steel);
            }
            for(int i=0;i<9;i++){
                var p=nodes[i];
                int n=far?4:10;
                Ball(p.x,p.y,p.z,9,9,0xbac8d2,18,n);
                if(!far)for(int k=-1;k<=1;k+=2){
                    float r=8.91f;
                    Drum(24,r,r,p.y+k*1.7f-.24f,p.y+k*1.7f+.24f,0xd3e9ff,5,p.x,p.z);
                }
                if(i==8)continue;
                Beam(p,nodes[8],1.64f,Steel,0,far?4:10);
                for(int j=0;j<3;j++)if((i&(1<<j))==0){
                    var q=nodes[i|(1<<j)];
                    Beam(p,q,1.55f,Steel,0,far?4:9);
                    if(!far){
                        var up=Vector3.Cross((q-p).normalized,Vector3.right).normalized*1.58f;
                        Beam(p+up,q+up,.16f,0x9cd9ff,5,3);
                    }
                }
            }
            Drum(12,11,9,-5,7,Pale);
        }
        void Fernsehturm(){
            int n=far?12:40;
            Drum(n,16,8,-6,42,Pale);
            Drum(n,8,4,42,233,0xc9c4b9);
            Ball(0,212,0,16,16,0xbac3c7,18,far?6:16);
            Drum(n,15.3f,16.2f,202,208,0x567683,3);
            Drum(n,16.2f,16.2f,208,209,0xf8d291,5);
            Drum(n,16.3f,16.1f,209,214,0x3d545f,9);
            Drum(n,6.2f,4.8f,226,249,White);
            for(int i=0;i<6;i++)Drum(n,7.6f,7.6f,230+i*3.5f,231+i*3.5f,Steel);
            for(int i=0;i<13;i++){
                float a=i/13f,b=(i+1f)/13;
                Drum(far?6:12,3.7f-3.1f*a,3.7f-3.1f*b,249+119*a,249+119*b,i%2==0?0xcd443c:White);
            }
            for(int j=0;j<4;j++)Drum(8,3.32f-.76f*j,3.32f-.76f*j,270+j*32,271+j*32,0xff4433,5);
        }
    }
}
