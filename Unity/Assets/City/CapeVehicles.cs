using UnityEngine;

namespace ReCivil {
    public sealed partial class PadArt {
        // Crew-9 and Starliner configurations. The two pivots retain their
        // surveyed transform in the site frame, independent of the pad yaw.
        const int CarbonCape=0x2a3036;
        void BoardingCape(bool dragon) {
            int paint=dragon?CarbonCape:Shadow;
            Box(3.66f,3.34f,-.47f,-.014f,paint,41,-3.49f);
            Box(3.48f,3.71f,3.02f,3.31f,paint,41,-3.49f);
            for(int k=-1;k<=1;k+=2) {
                Box(.26f,.26f,-.68f,3.14f,Zinc,41,-1.82f,k*1.62f);
                Beam(V(-5.24f,-3.22f,k*1.53f),V(-1.94f,-.36f,k*1.53f),.174f,paint,41,4);
                GuardEdge(V(-5.22f,0,k*1.55f),V(-1.81f,0,k*1.55f),paint);
                Fixture39(-3.26f,2.74f,k*1.64f,2.82f,.15f,.2f,0xe3e7de,179);
                if(!far)Box(3.12f,.161f,2.87f,3.04f,paint,41,-3.24f,k*1.64f);
            }
        }
        void Dragon40() {
            const float span=15.61f;
            float tip=ArmRun("CCS40");
            Drum(far?9:18,1.56f,1.56f,-.51f,.023f,CarbonCape,41);
            Drum(far?9:18,1.1f,1.1f,2.57f,2.82f,Shadow,41);
            Loft(Rect(span,2.27f,-.43f,span*.5f),Rect(span,2.93f,.061f,span*.5f),Insulation,42);
            Loft(Rect(span,2.97f,2.19f,span*.5f),Rect(span,2.31f,2.63f,span*.5f),Snow,42);
            for(int k=-1;k<=1;k+=2) {
                Box(span,.24f,.052f,.87f,Insulation,42,span*.5f,k*1.34f);
                Box(span,.21f,.86f,2.21f,0x1c2931,41,span*.5f,k*1.28f);
                for(int j=0;j<5;j++) {
                    float x=1.6f+j*3.075f;
                    Fixture39(x,1.171f,k*1.394f,1.08f,.67f,.061f,0x8ca7af,181);
                    if(far)continue;
                    Box(.067f,.36f,.061f,2.28f,Aluminium,41,x-1.416f,k*1.307f);
                    Box(.121f,1.27f,2.602f,2.691f,SilverCape,41,x-1.39f,k*.618f);
                }
                // The open triangular brackets are part of the rotating arm.
                float z=k*1.23f;
                Beam(V(.71f,2.49f,z),V(2.41f,5.46f,z),.359f,Snow,42,4);
                Beam(V(2.41f,5.46f,z),V(6.43f,2.48f,z),.402f,Insulation,42,4);
                Beam(V(2.73f,-.19f,z),V(3.58f,-3.56f,z),.38f,Snow,42,4);
                Beam(V(3.58f,-3.56f,z),V(7.18f,-.16f,z),.395f,Insulation,42,4);
                if(!far) {
                    Beam(V(2.41f,5.46f,z),V(2.41f,2.52f,z),.145f,Aluminium,41,4);
                    Beam(V(3.58f,-3.56f,z),V(4.8f,-.21f,z),.18f,Aluminium,41,4);
                }
            }
            Beam(V(2.41f,5.42f,-1.37f),V(2.41f,5.42f,1.37f),.323f,Aluminium,41,4);
            Beam(V(3.58f,-3.49f,-1.37f),V(3.58f,-3.49f,1.37f),.32f,Aluminium,41,4);
            // White room with sloping cheeks, faceted seal and dark folded boot.
            Loft(Rect(2.87f,3.46f,-.41f,tip-1.61f),Rect(3.54f,3.51f,2.81f,tip-1.896f),White,42);
            Loft(Rect(.57f,3.54f,-.412f,tip-2.89f),Rect(.61f,3.58f,2.82f,tip-3.57f),CarbonCape,41);
            Box(.56f,2.87f,-.33f,2.71f,Shadow,41,tip-.218f);
            Box(.137f,1.96f,-.02f,2.42f,0x171c20,41,tip+.09f);
            if(!far)for(int i=0;i<4;i++)
                Box(.044f,2.97f,-.247f,2.57f,CarbonCape,41,tip-.41f+i*.124f);
        }
        void Starliner41() {
            float tip=ArmRun("CCS41"),bay=tip-5.86f;
            Drum(far?8:16,1.56f,1.56f,-.512f,.018f,Girder,41);
            Drum(far?8:14,.362f,.362f,2.72f,4.12f,Shadow,41);
            Drum(far?8:18,1.156f,1.156f,4.05f,4.23f,Steel,41);
            // Open truss with solid half-height weather screens and a service
            // spine. The circular bearing head nests under the fixed gantry.
            Box(bay,2.87f,-.354f,.042f,Shadow,41,bay*.5f);
            Box(bay,2.79f,2.67f,2.91f,Girder,41,bay*.5f);
            for(int k=-1;k<=1;k+=2) {
                float z=k*1.386f;
                Box(bay,.107f,.02f,1.39f,SilverCape,42,bay*.5f,z);
                Box(bay,.14f,1.35f,1.46f,Girder,41,bay*.5f,z);
                Box(bay,.24f,2.59f,2.89f,Shadow,41,bay*.5f,k*1.45f);
                for(int j=0;j<6;j++) {
                    float a=bay*j/6,b=bay*(j+1)/6;
                    Box(.169f,.216f,-.258f,2.79f,Shadow,41,a,k*1.49f);
                    Beam(V(a,.056f,k*1.5f),V(b,2.69f,k*1.5f),.116f,Shadow,41,4);
                    if((j&1)==0)Fixture39(a+.96f,2.455f,z,1.47f,.14f,.117f,0xdce3e4,161);
                }
                if(!far)for(int j=1;j<=5;j++)
                    Box(bay,.058f,j*.227f,j*.227f+.044f,Zinc,41,bay*.5f,k*1.446f);
            }
            for(int j=0;j<(far?1:4);j++) {
                float x=3.42f+.25f*j;
                Beam(V(x,-.49f,-1.71f),V(x,3.01f,-1.71f),j==0?.132f:.073f,Aluminium,41,6);
                Beam(V(x,2.98f,-1.73f),V(x,2.98f,-.47f),.108f,Steel,41,5);
                Beam(V(x,-.46f,-1.73f),V(x,-.19f,-.87f),.11f,Aluminium,41,5);
            }
            Box(5.14f,3.56f,-.324f,3.35f,Snow,42,bay+2.49f);
            Box(1.09f,3.21f,-.125f,2.83f,Insulation,42,tip-.501f);
            Box(.16f,2.92f,.03f,2.65f,SilverCape,42,tip+.061f);
            for(int k=-1;k<=1;k+=2) {
                Beam(V(tip-1.24f,3.23f,k*1.43f),V(tip-1.24f,4.01f,k*1.43f),.108f,Snow,42,4);
                Beam(V(tip-1.24f,4.01f,k*1.43f),V(tip-1.24f,3.28f,.53f*k),.087f,Snow,42,4);
                if(!far) {
                    Box(4.97f,.094f,-.308f,-.103f,Aluminium,41,bay+2.49f,k*1.783f);
                    for(int j=0;j<4;j++)
                        Beam(V(tip+.146f,1.27f,.04f),V(tip+.149f,.08f+.84f*j,k*1.41f),.036f,Zinc,41,4);
                }
            }
            Beam(V(tip-1.24f,4.01f,-1.43f),V(tip-1.24f,4.01f,1.43f),.111f,Snow,42,4);
        }
        void CapeHead(bool dragon,float height,float r,float y,float pitch) {
            int frame=dragon?CarbonCape:Shadow;
            float gate=dragon?-2.51f:-.12f,reach=dragon?4.07f:4.89f;
            // Both lifts have enclosed machinery inside the steel shaft.
            Box(2*r-.77f,2*r-.84f,.47f,dragon?8.38f:14.03f,dragon?0x33393d:0x696e71,40);
            Box(2.28f,.37f,.52f,3.22f,Shadow,41,0,-r+.31f);
            Fixture39(0,3.16f,-r+.047f,2.26f,.174f,.25f,0xf5e5bf,171);
            for(int k=-1;k<=1;k+=2) {
                float z=gate+k*1.48f;
                Beam(V(r-.34f,y-2.91f,z),V(r+reach-.22f,y-.93f,z),.212f,frame,41,4);
                GuardEdge(V(k*r,height-.53f,-r),V(k*r,height-.53f,r),frame);
                GuardEdge(V(-r,height-.53f,k*r),V(r,height-.53f,k*r),frame);
                Box(.32f,.31f,1.33f,height-.43f,dragon?SilverCape:Zinc,41,r+.34f,k*r);
                Fixture39(r+.28f,height-.34f,k*(r+.27f),.37f,.22f,.37f,0xe95c3c,171);
                for(int j=0;j<4;j++) {
                    float level=y-pitch*j*2;
                    Box(2.57f,.28f,level+2.53f,level+2.89f,frame,41,-1.04f,k*r);
                    Fixture39(-1.04f,level+2.584f,k*(r+.179f),2.1f,.158f,.116f,0xe0e4db,161);
                }
                if(!dragon) {
                    Beam(V(-1.33f,1.16f,k*(r+.19f)),V(-1.33f,height-.72f,k*(r+.19f)),.159f,0x94433a,41,6);
                    Box(2.66f,.31f,13.84f,height-1,0x677078,40,-r+1.61f,k*(r-.31f));
                }
            }
            if(dragon) {
                // Three external work decks and the roof extension. The red
                // escape chute is normally stowed inside its housing.
                const float w=5.36f;
                float side=-r-w,baseY=y-pitch;
                for(int j=0;j<=3;j++) {
                    float level=j==3?height-.54f:y+(j-1)*pitch;
                    Box(w+.19f,2*r+.33f,level-.42f,level,frame,41,-r-w*.5f);
                    GuardEdge(V(side,level,-r),V(side,level,r),frame);
                    for(int k=-1;k<=1;k+=2) {
                        GuardEdge(V(side,level,k*r),V(-r,level,k*r),frame);
                        if(j==3)continue;
                        float next=j==2?height-.54f:level+pitch;
                        Beam(V(-r,level,k*r),V(side,next,k*r),.17f,frame,41,4);
                        Box(3.74f,1.28f,level,level+1.32f,0x343c42,41,-r-2.06f,k*(r-1.03f));
                        Fixture39(-r-2.1f,level+1.05f,k*(r-.333f),2.93f,.14f,.19f,0xc6d0d2,139);
                    }
                }
                for(int k=-1;k<=1;k+=2)Box(.36f,.36f,baseY-.39f,height-.35f,frame,41,side,k*r);
                Box(3.58f,4.11f,y+.18f,y+2.52f,CarbonCape,40,side+1.62f);
                Box(.12f,3.88f,y+.35f,y+2.36f,0x433736,41,side-.18f);
            } else {
                float tip=r+8.35f,lo=y+4.31f,hi=height-.54f;
                Box(8.47f,2*r+.47f,lo,lo+.33f,frame,41,r+4.18f);
                Box(8.56f,2*r+.57f,hi-.41f,hi,frame,41,r+4.18f);
                for(int k=-1;k<=1;k+=2) {
                    float z=k*r;
                    for(int j=0;j<4;j++) {
                        float a=r+8.35f*j/4,b=a+8.35f/4;
                        Box(.255f,.31f,lo,hi,frame,41,b,z);
                        Beam(V(a,(j&1)==0?lo:hi,z),V(b,(j&1)==0?hi:lo,z),.162f,frame,41,4);
                    }
                    GuardEdge(V(r,hi,z),V(tip,hi,z),Zinc);
                    Fixture39(tip-.61f,lo-.18f,z*.79f,1.19f,.23f,.38f,0xe4e7e3,178);
                }
                GuardEdge(V(tip,hi,-r),V(tip,hi,r),Zinc);
                Drum(far?8:14,1.29f,1.29f,y+4.252f,lo+.04f,Shadow,41,r+reach,gate);
            }
        }
        void Transporter40() {
            // Longitudinal erector, with flanking pivot cylinders and dark
            // vertical service bundles just behind the vehicle centreline.
            Swingback(59.45f,-6.29f,3.7f,0x525d63);
            for(int k=-1;k<=1;k+=2) {
                float z=1.87f*k;
                Beam(V(-4.47f,4.29f,z),V(-4.47f,59.3f,z),.219f,Aluminium,41,5);
                Beam(V(-7.92f,1.26f,z),V(-7.92f,59.76f,z),.325f,CarbonCape,41,5);
                Beam(V(-6.22f,58.68f,z),V(-2.61f,60.11f,z),.208f,SilverCape,41,5);
                Beam(V(-4.47f,56.33f,z),V(-2.61f,60.11f,z),.162f,Zinc,41,4);
                Box(1.34f,.85f,59.81f,60.36f,Shadow,41,-2.44f,z);
                Box(12.71f,1.84f,.19f,1.46f,Shadow,41,-11.91f,k*5.51f);
                Beam(V(-14.21f,1.31f,k*5.7f),V(-6.27f,4.98f,z),.34f,Steel,41,4);
                Fixture39(-12.44f,1.02f,k*6.49f,1.19f,.27f,.181f,0xffdb9e,161);
                if(far)continue;
                for(int j=0;j<4;j++) {
                    float x=-7.32f+.744f*j;
                    Beam(V(x,1.31f,z),V(x,56.89f,z),.14f,j==0?Insulation:Shadow,41,6);
                }
                for(int j=0;j<8;j++) {
                    float level=6.26f+j*6.851f;
                    Box(4.26f,.418f,level,level+.27f,Steel,41,-6.21f,k*2.08f);
                    Box(1.15f,.68f,level+.246f,level+1.32f,Black,41,-6.61f,k*2.19f);
                }
            }
        }
        void AtlasPlatform41() {
            // Atlas V's tapered umbilical mast is part of the rollout platform.
            // Offset it from the crew-arm arc. No vehicle or spacecraft is drawn.
            const float x=-6.08f,z=5.29f;
            const int cladding=0x464c54;
            Box(5.28f,8.51f,6.53f,10.21f,Shadow,40,x-.71f,z);
            Box(5.64f,8.74f,10.17f,10.53f,Steel,41,x-.71f,z);
            Loft(Rect(4.08f,4.22f,10.45f,x,z),Rect(3.72f,3.37f,32.16f,x,z),cladding,40);
            Loft(Rect(3.72f,3.37f,32.16f,x,z),Rect(1.24f,2.03f,60.09f,x-.55f,z),cladding,40);
            Box(1.36f,2.13f,60.07f,60.31f,Zinc,41,x-.55f,z);
            for(int k=-1;k<=1;k+=2) {
                float edge=z+2.13f*k;
                Beam(V(x-2.04f,10.52f,edge),V(x-1.85f,32.16f,z+1.69f*k),.108f,Steel,41,4);
                Beam(V(x-1.85f,32.16f,z+1.69f*k),V(x-1.18f,60.16f,z+1.04f*k),.104f,Steel,41,4);
                GuardEdge(V(-8.34f,6.6f,k*10.22f),V(8.31f,6.6f,k*10.22f),Zinc);
                Box(17.3f,.51f,5.11f,6.647f,Shadow,41,0,k*10.48f);
                Box(1.88f,14.72f,.27f,3.45f,Steel,41,k*6.38f,-8.82f);
                Box(2.27f,14.57f,3.36f,4.93f,0x626c72,41,k*6.38f,-8.81f);
                Box(2.66f,2.17f,.51f,4.74f,SilverCape,42,k*6.38f,-15.76f);
                Box(1.76f,.114f,2.41f,4.31f,Shadow,41,k*6.38f,-16.893f);
                Fixture39(k*6.38f,1.77f,-16.92f,1.24f,.226f,.17f,0xf4d6ae,161);
                if(!far)for(int j=0;j<6;j++) {
                    float p=-14.68f+2.34f*j;
                    Beam(V(k*6.38f-1.18f,1.26f,p),V(k*6.38f+1.18f,1.26f,p),.921f,Black,41,10);
                    Beam(V(k*6.38f-1.21f,1.26f,p),V(k*6.38f+1.21f,1.26f,p),.452f,Aluminium,41,8);
                }
            }
            for(int j=0;j<5;j++) {
                float h=j==0?33.78f:j==1?38.3f:j==2?42.43f:j==3?45.61f:51.18f;
                float a=x+1.61f-(h-32)*.061f;
                var start=V(a,h,z-.73f);
                var end=V(-1.82f,h+.54f,1.39f);
                var last=start;
                for(int i=1;i<=(far?3:8);i++) {
                    float t=i/(far?3f:8f);
                    var p=Vector3.Lerp(start,end,t)-Vector3.up*(4*t*(1-t)*(j==0?.13f:1.12f));
                    Beam(last,p,j==0?.252f:.147f,(j&1)==0?Insulation:Shadow,41,far?4:7);
                    last=p;
                }
                Box(.92f,.91f,h-.31f,h+.42f,CarbonCape,41,a,z-.72f);
                Beam(start-Vector3.up*1.54f,end,.14f,Steel,41,4);
                Beam(start+Vector3.up*.46f,end,.105f,Shadow,41,4);
                Drum(far?6:10,.211f,.211f,h+.31f,h+.74f,Zinc,41,end.x,end.z);
            }
            if(!far)for(int j=0;j<7;j++)
                Box(4.91f,.19f,6.94f+j*.421f,7.06f+j*.421f,Black,41,x-.71f,z-4.283f);
            AtlasLetters41(x,z);
        }
        void AtlasLetters41(float cx,float z) {
            // Stacked white lettering follows the sloping front of the mast.
            Vector3 Ink(float dx,float y)=>V(cx+dx,y,z-2.11f+.425f*(y-10.45f)/21.71f-.034f);
            void Stroke(float x0,float y0,float x1,float y1) {
                var a=Ink(x0,y0);var b=Ink(x1,y1);
                var side=V(y0-y1,x1-x0,0).normalized*.263f;
                Facet(a-side,a+side,b+side,b-side,-Vector3.forward,Snow,42);
            }
            Stroke(-.91f,27.06f,-.91f,24.89f);
            Stroke(-.91f,24.89f,-.59f,24.46f);
            Stroke(-.59f,24.46f,.58f,24.46f);
            Stroke(.58f,24.46f,.91f,24.89f);
            Stroke(.91f,24.89f,.91f,27.06f);
            Stroke(-.86f,22.78f,-.86f,20.04f);
            Stroke(-1.09f,20.19f,.91f,20.19f);
            Stroke(-1.08f,15.58f,-.12f,18.52f);
            Stroke(.12f,18.52f,1.08f,15.58f);
            Stroke(-.74f,16.48f,.74f,16.48f);
        }
    }
}
