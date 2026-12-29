using UnityEngine;

namespace ReCivil {
    public sealed partial class PadArt {
        // LC-39A with the Dragon access arm, and LC-39B with ML-1 rolled out.
        // Lamp surfaces share the facility's normal power and damage streams.
        void Fixture39(float x,float y,float z,float w,float h,float d,int colour,byte gain) {
            int first=m.V.Count;
            Box(w,d,y,y+h,colour,5,x,z);
            for(int v=first;v<m.V.Count;v++)m.SetLamp(v,gain);
        }
        void Crew39() {
            const float run=15.24f;
            float tip=ArmRun("KSC39A");
            // Segmented white shroud over the rigid side girders. The five
            // window lights and the weather collar move with the bearing.
            Drum(far?8:18,1.38f,1.38f,-.51f,.014f,Shadow,41);
            Drum(far?8:18,1.08f,1.08f,2.35f,2.7f,Aluminium,41);
            Box(run,2.49f,-.35f,.01f,0x454b4e,41,run*.5f);
            Loft(Rect(run,2.19f,-.29f,run*.5f),Rect(run,2.82f,.073f,run*.5f),Insulation,42);
            Loft(Rect(run,2.86f,2.13f,run*.5f),Rect(run,2.41f,2.56f,run*.5f),Snow,42);
            for(int s=-1;s<=1;s+=2) {
                Box(run,.18f,.06f,1.19f,White,42,run*.5f,s*1.34f);
                Box(run,.14f,1.15f,2.16f,0x253441,41,run*.5f,s*1.235f);
                for(int j=0;j<5;j++) {
                    float x=1.63f+2.985f*j;
                    Fixture39(x,1.25f,s*1.311f,2.54f,.706f,.043f,0x8faeb8,(byte)(j%2==0?213:181));
                    if(!far)Fixture39(x,1.83f,s*1.338f,2.49f,.104f,.022f,0xdce9ed,200);
                    if(far)continue;
                    Box(.059f,.16f,1.12f,2.11f,Zinc,41,x-1.357f,s*1.335f);
                    Box(.037f,.07f,.36f,1.2f,SilverCape,41,x-1.357f,s*1.41f);
                    Box(.07f,1.18f,2.54f,2.61f,Aluminium,41,x-1.357f,s*.59f);
                }
                Box(.29f,.332f,.02f,2.44f,Snow,42,.11f,s*1.244f);
                Box(run,.084f,1.105f,1.218f,Snow,42,run*.5f,s*1.416f);
                Beam(V(2.98f,-1.93f,s*.94f),V(5.29f,-.247f,s*.94f),.178f,Steel,41,4);
            }
            Loft(Rect(.43f,1.97f,-2.06f,2.98f),Rect(2.67f,2.21f,-.27f,3.99f),SilverCape,42);
            Box(2.44f,3.24f,-.38f,2.68f,Snow,42,16.24f);
            for(int s=-1;s<=1;s+=2) {
                Drum(far?7:14,.61f,.61f,-.376f,2.69f,Snow,42,tip-.62f,s*1.02f);
                Box(.92f,1.07f,-.34f,2.65f,Snow,42,tip-.71f,s*1.03f);
                if(!far) {
                    Box(2.06f,.068f,-.231f,-.067f,Zinc,41,16.28f,s*1.631f);
                    Box(.54f,.079f,-.257f,.08f,Shadow,41,10.3f,s*1.173f);
                }
            }
            Box(1.52f,2.61f,2.674f,2.814f,Shadow,41,16.63f);
            Box(.58f,2.07f,.017f,2.47f,Shadow,41,tip-.247f);
            if(!far) {
                for(int i=0;i<3;i++)Box(.071f,2.2f,-.018f,2.54f,Black,41,tip-.38f+i*.218f);
                Box(.081f,1.56f,.17f,2.28f,0x181c21,41,tip+.138f);
                Fixture39(tip+.115f,2.345f,0,.065f,.095f,1.34f,0xe3ddbc,166);
            }
        }
        void Boarding39() {
            // Fixed part of the transfer passage. The roof clears the rotating
            // drum and the side posts stand behind its swept envelope.
            Box(2.84f,2.83f,-.37f,-.014f,Shadow,41,-2.85f);
            Box(4.23f,3.82f,2.87f,3.16f,Black,41,-2.24f);
            for(int k=-1;k<=1;k+=2) {
                Box(.37f,.33f,-.76f,2.94f,SilverCape,41,-1.93f,k*1.57f);
                Box(2.58f,.21f,-.08f,2.92f,Black,41,-3.13f,k*1.52f);
                Beam(V(-2.04f,2.72f,k*1.53f),V(-.21f,2.97f,k*1.53f),.127f,Steel,41,4);
                Fixture39(-2.92f,2.57f,k*1.653f,2.02f,.13f,.085f,0xe2e9e8,195);
            }
        }
        void FixedDeck39(float h,float r,float pitch) {
            const float y=212*Foot;
            int frame=0x262c32;
            // Hooded machinery storey, corner flashings and fenced roof walk.
            Box(11.97f,11.95f,y+pitch-.08f,h-.79f,0x30363b,40);
            Box(7.01f,6.46f,y+.07f,y+pitch-.27f,frame,40,-2.14f,1.28f);
            Box(4.26f,3.25f,y,y+4.46f,frame,40,2.27f,-3.29f);
            Fixture39(2.42f,y+3.21f,-4.98f,3.77f,.166f,.17f,0xe4eded,204);
            for(int k=-1;k<=1;k+=2) {
                Box(.29f,.35f,1.19f,h-.32f,Insulation,42,k*(r+.43f),-r-.32f);
                for(int q=-1;q<=1;q+=2) {
                    Beam(V(k*r,y+pitch,q*r),V(.04f,h-.85f,q*r),.24f,frame,41,4);
                    Fixture39(k*6.4f,h-.28f,q*6.31f,.33f,.24f,.37f,0xf5e7c8,198);
                }
                GuardEdge(V(-r,h-.53f,k*r),V(r,h-.53f,k*r),frame);
                GuardEdge(V(k*r,h-.53f,-r),V(k*r,h-.53f,r),frame);
                Beam(V(r+.37f,y,k*1.87f),V(r+.37f,y+pitch,k*1.87f),.18f,frame,41,4);
                GuardEdge(V(r+.09f,y,k*r),V(r+.09f,y,k*1.87f),frame);
                Fixture39(r+.39f,y+2.77f,k*1.94f,.39f,.41f,.34f,0xd5e8eb,203);
            }
            // Cantilevered inspection balcony to the west of the lift riser.
            Box(5.3f,2.96f,y-.47f,y,frame,41,-3.12f,-7.7f);
            GuardEdge(V(-5.71f,y,-9.11f),V(-.56f,y,-9.11f),frame);
            GuardEdge(V(-5.71f,y,-9.11f),V(-5.71f,y,-6.45f),frame);
            for(int k=0;k<2;k++) {
                float x=-5.38f+4.61f*k;
                Beam(V(x,y-2.74f,-r),V(x,y-.27f,-8.94f),.16f,frame,41,4);
                Box(.38f,.72f,y+.49f,y+1.14f,Zinc,41,x,-8.79f);
            }
            for(int j=1;j<=11;j++) {
                if(j%2==0 && j<10)continue;
                float level=.58f+j*pitch;
                Box(2.79f,.37f,level+2.53f,level+2.87f,frame,41,-2.49f,-r+.18f);
                Fixture39(-2.49f,level+2.55f,-r-.036f,2.27f,.17f,.109f,0xdbe1df,(byte)(j>=10?222:140));
                if(!far) {
                    Box(1.42f,.27f,level,level+2.49f,0x9da8ad,41,-2.49f,-2.75f);
                    Box(1.22f,.14f,level+.07f,level+2.39f,0x525d62,41,-2.49f,-2.9f);
                }
            }
            Fixture39(0,h+34.81f,0,.427f,.41f,.427f,0xef4b37,192);
        }
        void Erector39() {
            // Existing transporter trunnions, with the pale head frame beneath
            // the crew arm. Keep the clamp ears clear of the free-end sweep.
            const float h=62.31f;
            var save=origin;
            origin+=Rotate(V(-.98f,0,0),yaw);
            Swingback(h,-5.3f,3.7f,0x878e91);
            for(int k=-1;k<=1;k+=2) {
                float z=k*1.81f;
                Beam(V(-3.44f,1.17f,z),V(-3.44f,h,z),.243f,Snow,42,5);
                Beam(V(-7.23f,1.17f,z),V(-7.23f,212*Foot-.21f,z),.261f,Insulation,42,5);
                Beam(V(-7.23f,212*Foot-.23f,z),V(-4.24f,h,z),.219f,Snow,42,4);
                Box(.66f,.82f,212*Foot-.39f,212*Foot,Insulation,42,-7.23f,z);
                Beam(V(-6.87f,h-1,z),V(-1.81f,h-.06f,k*2.19f),.237f,Snow,42,4);
                Beam(V(-5.65f,h-4.67f,z),V(-1.81f,h-.06f,k*2.19f),.198f,SilverCape,41,4);
                Box(1.12f,.8f,h-.58f,h+.24f,Aluminium,41,-1.71f,2.2f*k);
                Box(9.11f,1.92f,.19f,1.43f,Girder,41,-10.52f,k*5.65f);
                Beam(V(-14.88f,1.09f,k*5.75f),V(-6.83f,4.62f,z),.37f,Zinc,41,5);
                Fixture39(-8.2f,1.04f,k*6.63f,1.11f,.24f,.13f,0xffdba8,168);
                if(far)continue;
                for(int j=0;j<4;j++) {
                    float x=-6.79f+j*.83f;
                    Beam(V(x,1.12f,k*1.93f),V(x,h-3.05f,k*1.93f),j==0?.24f:.123f,j==0?Black:Steel,41,6);
                }
                for(int j=0;j<8;j++) {
                    float y=3.2f+j*7.68f;
                    Box(4.27f,.29f,y,y+.21f,Aluminium,41,-5.34f,k*2.08f);
                    Box(1.49f,.43f,y+.21f,y+1.25f,Shadow,41,-5.29f,k*2.13f);
                }
            }
            Beam(V(-7.23f,212*Foot-.26f,-1.84f),V(-7.23f,212*Foot-.26f,1.84f),.244f,Insulation,42,4);
            origin=save;
        }
        void BermStair39(float bank,float edge,float z) {
            const float start=.082f,top=Grade39+.028f;
            const int n=72;
            var p=V(bank,start,z);var q=V(edge,top,z);
            var side=Vector3.forward*.78f;
            if(far)RoofFace(p-side,p+side,q+side,q-side,Gravel);
            else for(int i=0;i<n;i++) {
                var a=Vector3.Lerp(p,q,i/(float)n);
                var b=Vector3.Lerp(p,q,(i+1)/(float)n);
                var c=Lift(a,b.y);
                RoofFace(c-side,c+side,b+side,b-side,Gravel);
                Facet(a-side,a+side,c+side,c-side,V(bank-edge,0,0),0x8f8e85);
            }
            for(int k=-1;k<=1;k+=2) {
                var a=p+side*k;var b=q+side*k;
                Beam(a,b,.157f,Concrete,43,4);
                if(!far)GuardEdge(a,b,0x9d8a57);
            }
        }
        void Deflector39() {
            // The 39B retrofit has an accessible rear truss, not a second
            // deflecting ramp. A narrow crest manifold crosses the plate rows.
            const float top=Grade39-1.13f;
            Beam(V(-8.49f,top+.13f,-10),V(8.49f,top+.13f,-10),.264f,SilverCape,41,far?5:10);
            for(int i=-2;i<=2;i++) {
                float x=i*3.99f;
                Beam(V(x,.08f,-10),V(x,top,-10),.24f,Girder,41,4);
                Beam(V(x,.08f,-16.72f),V(x,top,-10),.23f,Girder,41,4);
                if(far)continue;
                Box(1.17f,8.24f,.12f,.64f,Concrete,43,x,-13.36f);
                for(int j=0;j<4;j++) {
                    float y=.68f+2.55f*j;
                    Beam(V(x,y,-10),V(x,y+.34f,-16.13f+y*.53f),.144f,Aluminium,41,4);
                }
            }
            if(far)return;
            for(int i=-12;i<=12;i++) {
                float x=i*.638f;
                Beam(V(x,top+.14f,-10),V(x,top+.09f,-9.51f),.088f,Steel,41,6);
            }
        }
        void MobileLanding39(float x,float y,float size,int level) {
            // ML-1 has 662 treads. Distribute them over the 17 service levels.
            // The high half of each flight passes through a cut-out in its slab.
            float u=x+4.02f,left=u-.87f,right=u+.87f;
            float west=x-size*.5f,east=x+size*.5f;
            Box(left-west,size,y-.43f,y,Girder,42,(west+left)*.5f);
            Box(east-right,size,y-.43f,y,Girder,42,(right+east)*.5f);
            Box(1.74f,size*.5f,y-.43f,y,Girder,42,u,-size*.25f);
            Box(1.74f,size*.5f-4.83f,y-.43f,y,Girder,42,u,size*.25f+2.415f);
            int count=level==17?38:39;
            for(int j=0;j<count;j++) {
                float top=y-20*Foot*(count-j-1)/count;
                float z=-4.84f+9.68f*j/count;
                Trace(V(u,top,z),V(u,top,z+9.68f/count),1.51f,SilverCape,41);
            }
        }
        void MobileSteel39() {
            const float h=Deck39,x=-16.32f,r=20*Foot;
            // Widened four-corner truss carries the narrow tower onto the deck.
            for(int k=-1;k<=1;k+=2) {
                for(int j=-1;j<=1;j+=2) {
                    var p=V(x+k*10.21f,h,j*14.62f);
                    var q=V(x+k*r,h+80*Foot,j*r);
                    var mid=Vector3.Lerp(p,q,.5f);
                    Box(2.07f,2.14f,h-.16f,h+.57f,Steel,41,p.x,p.z);
                    Beam(p,q,.556f,Trim,41,far?4:7);
                    Beam(p,V(x,h+40*Foot,mid.z),.387f,Trim,41,4);
                    Beam(mid,V(x,h+80*Foot,q.z),.364f,Trim,41,4);
                    Beam(p,V(mid.x,h+40*Foot,0),.334f,Trim,41,4);
                    Beam(mid,V(q.x,h+80*Foot,0),.308f,Trim,41,4);
                    if(!far) {
                        Beam(V(mid.x,h+40*Foot,mid.z),V(x+k*r,h+40*Foot,j*r),.276f,Girder,41,4);
                        Beam(V(p.x,h+.39f,p.z),V(x+k*r,h+.39f,j*r),.335f,Steel,41,4);
                    }
                }
                Beam(V(x-8.153f,h+40*Foot,k*10.358f),V(x+8.153f,h+40*Foot,k*10.358f),.347f,Trim,41,4);
                Beam(V(x+k*8.153f,h+40*Foot,-10.358f),V(x+k*8.153f,h+40*Foot,10.358f),.347f,Trim,41,4);
                // High service riser, with darker line and equipment boxes.
                float z=k*6.69f;
                Beam(V(x+4.31f,h,z),V(x+4.31f,h+94,z),.216f,0x994c43,41,far?4:7);
                Beam(V(x+2.84f,h,z),V(x+2.84f,h+98,z),.407f,Insulation,42,far?4:8);
                for(int j=1;j<=16;j++) {
                    float y=h+20*Foot*j;
                    if(j%3==0 || j==14 || j==1) {
                        Box(2.7f,.31f,y-.59f,y-.068f,Hot,41,x,k*6.63f);
                        Fixture39(x,y-.466f,k*6.866f,2.25f,.255f,.2f,0xd6e2e6,182);
                    }
                    if(j==7 || j==10 || j==12 || j==14) {
                        Box(5.93f,3.67f,y-.38f,y,Zinc,41,x-.92f,k*8.12f);
                        for(int a=-1;a<=1;a+=2) {
                            float u=x-.92f+a*2.62f;
                            Beam(V(u,y-2.71f,k*6.13f),V(u,y-.25f,k*9.69f),.166f,Steel,41,4);
                        }
                        GuardEdge(V(x-3.83f,y,k*9.82f),V(x+1.93f,y,k*9.82f),Trim);
                        Box(2.34f,1.58f,y,y+1.43f,0x747f86,41,x-1.24f,k*8.14f);
                    }
                    if(!far) {
                        Box(3.14f,.74f,y-.29f,y+.12f,Steel,41,x+3.32f,z);
                        Box(2.28f,1.04f,y+.11f,y+1.74f,j%4==1?Girder:Hot,41,x-2.34f,k*5.63f);
                    }
                }
                // Outer platform girders, manifolds and hold-down galleries.
                float e=k*20.83f;
                for(int j=0;j<8;j++) {
                    float a=-29.78f+6.19f*j;
                    Beam(V(a,h-.7f,e),V(a+3.09f,h-4.57f,e),.224f,Steel,41,4);
                    Beam(V(a+3.09f,h-4.57f,e),V(a+6.19f,h-.7f,e),.224f,Steel,41,4);
                }
                Beam(V(-29.9f,h-4.57f,e),V(19.87f,h-4.57f,e),.283f,Trim,41,4);
                Beam(V(-29.9f,h-.63f,e),V(19.87f,h-.63f,e),.26f,Trim,41,4);
                for(int j=0;j<4;j++) {
                    float a=-27.62f+14.57f*j;
                    Fixture39(a,h-1.29f,k*21.33f,1.59f,.291f,.36f,0xece5d1,174);
                    Box(1.97f,.87f,h-1.57f,h-.61f,Hot,41,a,k*20.83f);
                }
                Box(11.6f,2.13f,h,h+.77f,Aluminium,41,1,k*11.46f);
                for(int j=0;j<3;j++) {
                    float xx=-3.16f+4.01f*j;
                    Loft(Rect(2.88f,2.24f,h+.76f,xx,k*11.53f),Rect(2.47f,1.63f,h+2.17f,xx,k*11.14f),Zinc,41);
                }
                Beam(V(-5.56f,h+1.03f,k*13.07f),V(15.95f,h+1.03f,k*13.07f),.29f,Steel,41,6);
                Beam(V(15.95f,h+1.03f,k*13.07f),V(15.95f,h+.93f,k*3.18f),.29f,Steel,41,6);
                if(far)continue;
                for(int j=0;j<6;j++) {
                    float xx=-5.28f+j*4.18f;
                    Box(.48f,1.33f,h,h+.94f,Shadow,41,xx,k*13.06f);
                    Box(2.33f,1.62f,h,h+1.23f,SilverCape,41,xx,k*18.81f);
                }
                if(k==1)for(int j=-7;j<=7;j++)
                    Trace(V(10.09f,h+.065f,2.51f*j),V(19.17f,h+.065f,2.51f*j),.078f,Steel,41);
            }
            Box(3.73f,6.17f,h,h+4.37f,Insulation,42,12.88f,.02f);
            Box(3.99f,6.38f,h+4.31f,h+4.66f,SilverCape,41,12.88f,.02f);
            for(int k=-1;k<=1;k+=2) {
                float level=h+274*Foot;
                Fixture39(-6.63f,level+1.37f,-3.24f+k*1.16f,6.06f,.56f,.17f,0x78929d,159);
                Fixture39(x+k*6.67f,h+345*Foot,6.46f,.38f,.35f,.38f,0xea513b,194);
            }
            MobileAccess39();
        }
        void MobileAccess39() {
            // Two stacked switches on the east end. Each flight lands on the
            // next framed platform, leaving the north–south throat clear.
            const float x=21.33f;
            for(int j=0;j<3;j++) {
                float u=x+j*1.59f;
                var a=V(u,Deck39*j/3,(j%2==0?-1:1)*4.22f);
                var b=V(u,Deck39*(j+1)/3,-a.z);
                float sign=b.z<0?-1:1;
                Box(4.92f,1.84f,b.y-.33f,b.y,Steel,41,22.91f,sign*5.08f);
                Fixture39(25.39f,b.y-.24f,sign*5.09f,.11f,.146f,1.22f,0xf8e5c4,148);
                GuardEdge(V(20.48f,b.y,sign*5.92f),V(25.31f,b.y,sign*5.92f),Rail);
                GuardEdge(V(25.31f,b.y,sign*5.92f),V(25.31f,b.y,sign*4.24f),Rail);
                if(j<2)GuardEdge(V(20.48f,b.y,sign*5.92f),V(20.48f,b.y,sign*4.24f),Rail);
                if(j!=1)GuardEdge(V(j==0?23.71f:20.48f,b.y,sign*4.24f),
                    V(j==0?25.3f:23.71f,b.y,sign*4.24f),Rail);
                for(int k=-1;k<=1;k+=2) {
                    var side=Vector3.right*(k*.708f);
                    Beam(a+side,b+side,.145f,Trim,41,4);
                    GuardEdge(a+side,b+side,Rail);
                }
                if(far)Trace(a,b,1.38f,Zinc,41);
                else for(int i=1;i<=26;i++) {
                    var step=Vector3.Lerp(a,b,i/26f);
                    Box(1.43f,.34f,step.y-.092f,step.y,SilverCape,41,u,step.z+a.z/26);
                }
            }
            for(int k=-1;k<=1;k+=2) {
                for(int i=0;i<2;i++) {
                    float u=i==0?20.48f:25.33f;
                    Box(.23f,.22f,0,Deck39+.14f,Steel,41,u,k*5.01f);
                    Beam(V(u,1,k*5.01f),V(u,Deck39*.65f,-k*5.01f),.131f,Zinc,41,4);
                }
                Box(5.39f,.33f,0,.37f,Concrete,43,22.72f,k*5.07f);
            }
            Box(.69f,1.78f,Deck39-.36f,Deck39,Steel,41,20.19f,5.1f);
            Fixture39(24.91f,Deck39-.21f,5.68f,.59f,.29f,.43f,0xf5d997,163);
        }
    }
}
