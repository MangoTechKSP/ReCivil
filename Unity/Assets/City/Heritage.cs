using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        void Heritage() {
            switch(l.Id) {
                case "White": WhiteHouse();break;
                case "Khufu":case "Khafre":case "Menkaure": Pyramid();break;
                case "ESB": EmpireState();break;
                case "Chrysler": Deco();break;
                case "WTC": FreedomTower();break;
                case "VAB": Hangar();break;
                case "Obelisk":
                    Loft(Rect(16.8f,16.8f,-5),Rect(10.5f,10.5f,152),Pale);
                    Loft(Rect(10.5f,10.5f,152),Rect(.1f,.1f,169.3f),White);break;
                case "Clock": Clock();break;
                case "Taj": Taj();break;
                case "Colosseum": Arena();break;
                case "Opera": Shells();break;
                case "Basil": Basil();break;
                default:throw new System.InvalidOperationException(l.Id);
            }
        }
        void Lattice(bool tokyo) {
            float[] ys={-4,14,31,54,70,91,115,150,192,233,273,287};
            float[] rs={54,48,40,32,27,22,17,13,9,6,4,3};
            int brown=tokyo?0xca4d32:0x896344;
            for(int s=0;s<4;s++) {
                float angle=s*1.570796f;
                if(tokyo){
                    // Independent concrete pedestals keep the open space between legs.
                    var foot=Rotate(V(40,0,40),angle);
                    Box(15.4f,15.4f,-6.5f,.75f,0x85827b,0,foot.x,foot.z);
                    Box(14.9f,14.9f,.75f,1.04f,0xb2aca2,0,foot.x,foot.z);
                    if(!far)Box(13.9f,13.9f,1.04f,1.32f,0x8c4336,0,foot.x,foot.z);
                }
                for(int k=1;k<ys.Length;k++) {
                    float a=rs[k-1]*(tokyo?.76f:1),b=rs[k]*(tokyo?.76f:1);
                    float y=ys[k-1],z=ys[k],ra=.14f*a+.35f,rb=.14f*b+.35f;
                    int colour=tokyo && k%3==0?White:brown;
                    for(int j=0;j<4;j++) {
                        float phi=j*1.570796f;
                        var o=V(a,y,a);var p=V(b,z,b);
                        var u=Rotate(o+Rotate(V(ra,0,ra),phi),angle);
                        var v=Rotate(o+Rotate(V(-ra,0,ra),phi),angle);
                        var w=Rotate(p+Rotate(V(rb,0,rb),phi),angle);
                        var t=Rotate(p+Rotate(V(-rb,0,rb),phi),angle);
                        Beam(u,w,ra*.115f+.24f,colour,j==0?5:0);
                        Beam(u,v,.34f,colour);
                        int divisions=far?1:k>5?5:3;
                        for(int n=0;n<divisions;n++) {
                            float lo=(float)n/divisions,hi=(n+1f)/divisions;
                            Beam(Vector3.Lerp(u,w,lo),Vector3.Lerp(v,t,hi),.2f,colour,0,3);
                            Beam(Vector3.Lerp(v,t,lo),Vector3.Lerp(u,w,hi),.2f,colour,0,3);
                        }
                    }
                    if(k>5 || tokyo) {
                        Beam(Rotate(V(a,y,a),angle),Rotate(V(-b,z,b),angle),.44f,colour);
                        Beam(Rotate(V(-a,y,a),angle),Rotate(V(b,z,b),angle),.44f,colour);
                        Beam(Rotate(V(-b,z,b),angle),Rotate(V(b,z,b),angle),.55f,colour);
                    }
                }
                if(!tokyo)for(int j=0;j<20;j++) {
                    float a=j*Mathf.PI/20,b=(j+1)*Mathf.PI/20;
                    var p=V(41*Mathf.Cos(a),8+41*Mathf.Sin(a),44-11*Mathf.Sin(a));
                    var q=V(41*Mathf.Cos(b),8+41*Mathf.Sin(b),44-11*Mathf.Sin(b));
                    Beam(Rotate(p,angle),Rotate(q,angle),1.3f,brown,5);
                    if(j>2 && j<18)Beam(Rotate(p,angle),Rotate(V(p.x,55,32),angle),.45f,brown);
                }
            }
            if(tokyo) {
                Box(39,39,141,154,White,3);Drum(12,9,9,245,254,White,3);
                for(int i=0;i<7;i++)Drum(8,2.5f-i*.3f,2.2f-i*.3f,277+8*i,285+8*i,i%2==0?brown:White,5);
            } else {
                Box(71,71,53,58,brown,2);Box(42,42,111,116,brown,2);Box(17,17,273,280,Gold,2);
                Box(72,72,57,58,Gold,5);Box(43,43,115,116,Gold,5);Spire(285,330,2);
            }
        }
        void Pyramid() {
            float w=l.Id=="Khufu"?230.3f:l.Id=="Khafre"?215.3f:104.6f;
            float cap=l.Id=="Khufu"?10:2;
            int steps=(int)(l.Height/1.5f);
            for(int i=0;i<steps;i++) {
                float a=(float)i/steps,b=(i+1f)/steps;
                float size=Mathf.Lerp(w,cap,a),top=Mathf.Lerp(w,cap,b);
                bool casing=l.Id=="Khafre" && a>.79f;
                int sand=casing?0xe2cf9e:(i%5==0?0xb79465:0xc7a575);
                var low=Rect(size,size,i==0?-10:a*l.Height);
                var high=Rect(casing?top:size,casing?top:size,b*l.Height);
                // The remaining smooth casing reaches the next course directly.
                // Only uncovered blocks have a horizontal tread.
                Loft(low,high,sand,8,casing && i==steps-1);
                if(!casing)Loft(high,Rect(top,top,b*l.Height),sand,0,i==steps-1);
            }
        }
        void Deco() {
            ChryslerTower();
        }
        // KSC VAB. The existing mark is centred on the high bay, with +Z north.
        // Nominal envelopes follow NASA KSC. The returns and door leaves follow
        // Historic American Engineering Record FL-8-11-B, pp. 20 and 23.
        const float VabFt=.3048f,VabX=259*VabFt,VabZ=221*VabFt;
        const int VabSkin=0xe9e9e5,VabBand=0x85888f,VabSteel=0xa4a7ac,VabJoint=0x545961;

        // Keep the across-panel UV horizontal on both sides. The city shader
        // supplies sub-metre corrugation (17) and opal glazing joints (16).
        void VabEnd(float z,float x,float width,float lo,float hi,int colour,int finish=0){
            float d=(z>0?1:-1)*width*.5f;
            Quad(V(x-d,lo,z),V(x+d,lo,z),V(x+d,hi,z),V(x-d,hi,z),colour,finish);
        }
        void VabSide(int side,float x,float z,float width,float lo,float hi,int colour,int finish=0){
            float d=side*width*.5f;x*=side;
            Quad(V(x,lo,z+d),V(x,lo,z-d),V(x,hi,z-d),V(x,hi,z+d),colour,finish);
        }
        void VabDeck(float x,float z,float w,float d,float y,int colour){
            // A negative depth turns the exposed underside of a canopy down.
            w*=.5f;d*=.5f;
            Quad(V(x-w,y,z+d),V(x+w,y,z+d),V(x+w,y,z-d),V(x-w,y,z-d),colour);
        }
        void Hangar(){
            const float deck=159.04f,span=92*VabFt;
            for(int s=-1;s<=1;s+=2){
                float z=s*VabZ;
                // The two pale outer fields flank a grey inverted U. Give the
                // cladding its own faces instead of stacking paint on a box.
                for(int t=-1;t<=1;t+=2){
                    VabEnd(z,t*(VabX+32)*.5f,VabX-32,-4,deck,VabSkin,17);
                    VabEnd(z,t*26.5f,11,-4,deck,VabBand,17);
                }
                VabEnd(z,0,42,-4,137.4f,VabSkin,17);
                VabEnd(z,0,42,137.4f,deck,VabBand,17);
                // Both translucent runs finish just below the white lintel in
                // NASA's modern exterior views. Their visible heights are fitted.
                VabLights(z,span,s<0?210*VabFt:190*VabFt,126.3f);
                VabSide(s,VabX,0,2*VabZ,-4,deck,VabSkin,17);
                for(int t=-1;t<=1;t+=2)VabHighDoor(s,t*100*VabFt);
                if(!far){
                    for(int i=0;i<3;i++){
                        VabSide(s,VabX+.08f,3.1f,2.75f,88+i*11,90+i*11,VabJoint);
                        VabSide(s,VabX+.08f,i==0?0:52+i*4,2,-.4f,2.45f,VabJoint);
                    }
                }
            }
            VabDeck(0,0,VabX*2,VabZ*2,deck,0xb2b5b6);
            // The narrow roof edge stays at the catalogued 160 m in both LODs.
            for(int s=-1;s<=1;s+=2){
                Box(2*VabX,.32f,deck,160,0xd2d4d2,0,0,s*(VabZ-.16f));
                Box(.32f,2*VabZ-.64f,deck,160,0xd2d4d2,0,s*(VabX-.16f));
            }
            if(!far)VabRooflights(deck);
            VabLowBay();
            VabNorthEntry();
            HangarMurals();
        }
        void VabLights(float z,float width,float lo,float hi){
            float sign=z>0?1:-1;
            VabEnd(z+sign*(far?.3f:.1f),0,width,lo,hi,0xb1bdb9,16);
            if(far)return;
            for(int i=-4;i<=4;i++)
                VabEnd(z+sign*.17f,i*width/8,.094f,lo,hi,0x929f9e);
            for(float y=hi-.1f;y>lo;y-=4.15f)
                VabEnd(z+sign*.21f,0,width,y,y+.09f,0x96a29f);
        }
        void VabHighDoor(int side,float z){
            const float half=37*VabFt,outer=38*VabFt,sill=113*VabFt,head=456*VabFt;
            const float lip=VabX+6.35f,jamb=3.36f;
            // Four ground-level leaves. Only the inner pair carries louvers.
            VabSide(side,VabX+.09f,z,2*(half+outer),-.4f,sill,VabJoint);
            for(int t=-1;t<=1;t+=2){
                float inner=z+t*half*.5f;
                VabSide(side,VabX+.38f,z+t*(half+outer*.5f),outer-.12f,-.25f,sill,0x94989e,17);
                VabSide(side,VabX+.65f,inner,half-.14f,-.25f,sill,0xa5a8ac,17);
                VabSide(side,VabX+.88f,inner,half-.55f,4.6f,12.25f,far?0xc3c4bf:VabJoint);
                if(!far){
                    for(int i=0;i<25;i++){
                        float y=4.65f+i*.302f;
                        VabSide(side,VabX+.97f,inner,half-.6f,y,y+.195f,0xd9dad5);
                    }
                    for(int i=-1;i<=1;i++){
                        Box(.28f,.24f,4.58f,12.3f,VabSteel,0,side*(VabX+1.03f),inner+i*2.65f);
                        VabSide(side,VabX+1.05f,inner,half-.55f,8.26f+i*1.88f,8.39f+i*1.88f,VabSteel);
                    }
                    Box(.47f,.24f,0,sill,0xd4d6d6,0,side*(VabX+.6f),z+t*half);
                }
                // Projecting jambs continue up into a deep closed head box.
                Box(6.35f,jamb,sill,159.88f,VabSteel,17,side*(VabX+3.175f),z+t*(half+jamb*.5f));
                if(!far){
                    Box(.23f,.32f,sill,head,0xc5c9c8,0,side*lip,z+t*(half+.18f));
                    VabSide(side,VabX+.1f,z+t*17.8f,3.15f,sill+2.84f,sill+4.26f,VabJoint);
                }
                float run=z*t<0?100*VabFt-half:24.5f,rail=z+t*(half+run*.5f);
                Box(3.9f,run,sill-.56f,sill+2.4f,VabSteel,17,side*(VabX+1.95f),rail);
                VabDeck(side*(VabX+1.95f),rail,3.9f,-run,sill-.56f,VabJoint);
                if(!far){
                    Box(.27f,run,sill+2.32f,sill+2.53f,0xd6d7d5,0,side*(VabX+3.87f),rail);
                    Box(.22f,run,sill-.6f,sill-.33f,VabJoint,0,side*(VabX+3.87f),rail);
                }
            }
            Box(6.35f,2*half,head,159.88f,VabSteel,17,side*(VabX+3.175f),z);
            VabDeck(side*(VabX+3.175f),z,6.35f,-2*half,head,VabJoint);
            // Seven 48 ft leaves on 49 ft centres fill the 456 ft opening.
            // Stepped faces and real soffits catch a low sun between leaves.
            VabSide(side,VabX+.15f,z,half*2,sill,head,0x484e54);
            for(int i=0;i<7;i++){
                float y=sill+i*49*VabFt,x=VabX+1.12f+i*.697f;
                VabSide(side,x,z,2*half-.22f,y,y+48*VabFt,i%2==0?0x9b9fa5:0x9fa2a7,17);
                VabDeck(side*(x-.47f),z,.94f,-(2*half-.22f),y,VabJoint);
                if(far)continue;
                VabSide(side,x+.065f,z,2*half-.25f,y,y+.14f,0xc0c2c3);
                for(int k=1;k<4;k++)
                    VabSide(side,x+.06f,z,2*half-.25f,y+k*12*VabFt,y+k*12*VabFt+.065f,0x898e92);
            }
        }
        void VabLowBay(){
            const float front=-VabZ-274*VabFt,office=front+16*VabFt;
            const float aisle=67.5f*VabFt,cell=aisle+37*VabFt,wing=cell+114*VabFt;
            const float tall=210*VabFt,mid=114*VabFt,low=57*VabFt;
            // Expose just the stepped envelope. The middle tier also has short
            // returns where the outer office wings step back from the south.
            VabEnd(front,0,2*aisle,-4,tall,VabSkin,17);
            VabDeck(0,(front-VabZ)*.5f,2*aisle,-front-VabZ,tall,0xbcbfbe);
            for(int s=-1;s<=1;s+=2){
                float a=s*(aisle+cell)*.5f,b=s*(cell+wing)*.5f;
                VabEnd(front,a,cell-aisle,-4,mid,VabBand,17);
                VabEnd(office,b,wing-cell,-4,low,VabSkin,17);
                VabSide(s,aisle,(front-VabZ)*.5f,-front-VabZ,mid,tall,VabSkin,17);
                VabSide(s,cell,(front-VabZ)*.5f,-front-VabZ,low,mid,VabBand,17);
                VabSide(s,cell,(front+office)*.5f,office-front,-4,low,VabBand,17);
                VabSide(s,wing,(office-VabZ)*.5f,-office-VabZ,-4,low,VabSkin,17);
                VabDeck(a,(front-VabZ)*.5f,cell-aisle,-front-VabZ,mid,0xb5b9b9);
                VabDeck(b,(office-VabZ)*.5f,wing-cell,-office-VabZ,low,0xc0c3c1);
                // Long service penthouses over the offices, short ones over the cells.
                Box(16,37,low,low+4.55f,0xa2a6a8,17,s*41.5f,-106);
                Box(7.8f,12.5f,mid,mid+1.93f,0x9da2a5,17,a,-106);
                if(far)continue;
                Box(16.34f,37.34f,low+4.55f,low+4.85f,0xcbcecd,0,s*41.5f,-106);
                Box(7.96f,12.7f,mid+1.93f,mid+2.22f,0xc3c6c5,0,a,-106);
                Box(.31f,-office-VabZ,low,low+.4f,VabSteel,0,s*(wing-.15f),(office-VabZ)*.5f);
                Box(.3f,-front-VabZ,tall,tall+.34f,VabSteel,0,s*(aisle-.15f),(front-VabZ)*.5f);
                for(int k=0;k<4;k++){
                    float z=front+12+k*19.2f;
                    VabSide(s,aisle+.13f,z,1.3f,mid,mid+2.32f,VabSteel);
                    VabSide(s,wing+.12f,z,2.18f,0,2.43f,VabJoint);
                    VabSide(s,wing+.18f,z,1.96f,0,2.2f,VabBand);
                    VabSide(s,49.6f,-119.3f+k*8.9f,4.7f,low+1,low+2.82f,0x6a7176);
                }
                for(int k=-1;k<=1;k+=2){
                    VabSide(s,cell+.13f,-106+k*31,4.6f,mid-5.4f,mid-3.08f,VabJoint);
                    if(s>0)VabSide(s,wing+.16f,-106+k*24,5.1f,-.1f,4.65f,VabBand,17);
                }
                for(int k=0;k<(s>0?2:1);k++){
                    float x=b+(s>0?k*20-10:0);
                    VabEnd(office-.12f,x,6.38f,-.12f,5.55f,VabJoint);
                    VabEnd(office-.21f,x,5.98f,0,5.23f,0x999c9b,17);
                    Box(6.65f,.75f,5.45f,5.79f,VabSteel,0,x,office-.29f);
                }
                for(int k=0;k<5;k++){
                    float z=-139+k*15.7f;
                    Box(.26f,.32f,0,low,0xc5c7c5,0,s*(wing+.05f),z);
                    Box(.27f,.28f,low,mid,0x9b9fa4,0,s*(cell+.04f),z);
                }
            }
            // Closed transfer door with its empty west runout and east roller.
            const float door=56*VabFt,rise=94*VabFt;
            VabLights(front,92*VabFt,-.1f,59.95f);
            VabEnd(front-.37f,0,door+.35f,-.1f,rise+.15f,VabJoint);
            VabEnd(front-.53f,0,door,0,rise,VabBand,17);
            Box(2*door+1,1.65f,rise,rise+.9f,VabSteel,0,-door*.5f,front-.55f);
            VabDeck(-door*.5f,front-.55f,2*door+1,-1.65f,rise,VabJoint);
            VabEnd(front-.25f,16.7f,5.3f,-.1f,5.92f,VabJoint);
            VabEnd(front-.72f,0,door-.7f,3.88f,11.3f,far?0xb2b7b7:VabJoint);
            if(far)return;
            for(int i=0;i<22;i++)VabEnd(front-.81f,0,door-.8f,4+i*.33f,4.2f+i*.33f,0xbec2c1);
            for(int i=-3;i<=3;i++)Box(.21f,.33f,3.79f,11.37f,VabSteel,0,i*2.03f,front-.79f);
            for(int i=0;i<3;i++)VabEnd(front-.9f,0,door-.65f,4+i*3.52f,4.17f+i*3.52f,VabSteel);
            VabEnd(front-.33f,16.7f,5,-.1f,5.47f,0xa6a8a7,17);
            Box(5.92f,.9f,5.75f,6.08f,VabSteel,0,16.7f,front-.38f);
        }
        void VabNorthEntry(){
            const float depth=16*VabFt,face=VabZ+depth,h=190*VabFt;
            const float west=60*VabFt,east=37*VabFt,height=60*VabFt;
            Box(133*VabFt,depth,-4,h,VabSkin,17,0,VabZ+depth*.5f);
            VabLights(face,92*VabFt,height+.23f,h-4.2f);
            VabEnd(face+.2f,0,west+east+.26f,-.25f,height+.15f,VabJoint);
            VabEnd(face+.47f,-east*.5f,west-.12f,0,height,0x979ba0,17);
            VabEnd(face+.59f,west*.5f,east-.12f,0,height,0xa0a4a7,17);
            VabEnd(face+.74f,west*.5f,4.5f,-.09f,4.9f,VabJoint);
            VabEnd(face+.49f,0,13*VabFt,height,height+7*VabFt,VabSteel,17);
            Box(west+east+1,4*VabFt,height,height+.42f,VabBand,0,0,face+2*VabFt);
            VabDeck(0,face+2*VabFt,west+east+1,-4*VabFt,height,VabJoint);
            if(far)return;
            VabEnd(face+.81f,west*.5f,4.15f,0,4.58f,0xb8bcbf,17);
            for(int i=-1;i<=1;i+=2){
                Box(.28f,.78f,0,height,0xc1c5c5,0,i*(west+east)*.5f,face+.35f);
                Box(.23f,.42f,height,height+7*VabFt+.25f,VabBand,0,i*6.5f*VabFt,face+.42f);
            }
            Box(4.38f,.82f,height+7*VabFt,height+7*VabFt+.3f,VabBand,0,0,face+.34f);
        }
        void VabRooflights(float y){
            // Low vent banks, recessed grilles and roof seams, all inside the
            // existing height envelope. Omit antennas and the separate annexes.
            for(int i=-4;i<=4;i++)VabDeck(16.6f*i,0,.14f,133,y+.05f,0x93999b);
            for(int s=-1;s<=1;s+=2){
                for(int j=-1;j<=1;j+=2){
                    for(int i=0;i<5;i++){
                        float x=s*(18+i*10.9f),z=j*(i%2==0?48:34);
                        Box(6.4f,6.4f,y,y+.59f,0xd0d2d1,0,x,z);
                        VabDeck(x,z,6.05f,6.05f,y+.65f,0x70818a);
                        for(int k=-2;k<=2;k++)
                            Box(.19f,6.08f,y+.56f,y+.85f,0xbfc3c4,0,x+k*1.06f,z);
                    }
                    Box(9.5f,3.2f,y,y+.66f,0xc9cdcc,0,s*6,j*53);
                }
                Box(13,5,y,y+.9f,0x8f999d,0,0,s*20);
            }
        }
        void HangarMurals(){
            // Flat paint, offset by centimetres to clear the metal siding.
            const int navy=0x173e77,red=0xb63135;
            Vector3 F(float x,float y,float layer=0)=>V(x,y,-VabZ-(far?.28f:.08f)-layer*(far?.15f:.052f));
            void Paint(float x,float y,float w,float h,int col,float layer=0){
                Quad(F(x,y,layer),F(x,y+h,layer),F(x+w,y+h,layer),F(x+w,y,layer),col);
            }
            for(int j=0;j<13;j++)Paint(-72.5f+j*2.58f,90.4f,2.58f,63.7f,j%2==0?red:White);
            Paint(-72.5f,128.62f,18.06f,25.48f,navy,1);
            if(!far)for(int row=0;row<9;row++)for(int k=0;k<6-row%2;k++){
                float x=-70.98f+k*3+1.5f*(row%2),y=152.6f-row*2.8f;
                Vector3 Point(int j){
                    float a=Mathf.PI*.2f*j,r=(j&1)==0?.91f:.42f;
                    return World(F(x+r*Mathf.Sin(a),y+r*Mathf.Cos(a),2));
                }
                for(int j=0;j<10;j++)m.Tri(World(F(x,y,2)),Point(j),Point(j+1),White);
            }
            // The circular agency mural as viewed from the south.
            const float cx=55.5f,cy=122.2f;
            Vector3 C(float x,float y,float layer)=>F(cx+x,cy+y,layer);
            int n=far?20:48;
            for(int i=0;i<n;i++){
                float a=i*2*Mathf.PI/n,b=(i+1)*2*Mathf.PI/n;
                m.Tri(World(C(0,0,0)),World(C(16.76f*Mathf.Sin(a),16.76f*Mathf.Cos(a),0)),
                    World(C(16.76f*Mathf.Sin(b),16.76f*Mathf.Cos(b),0)),0x174c91);
            }
            void Stroke(float x,float y,float u,float v,float r,int c,float layer){
                var a=C(x,y,layer);var b=C(u,v,layer);
                var d=V(y-v,u-x,0).normalized*r;
                Quad(a-d,a+d,b+d,b-d,c);
            }
            if(!far)for(int i=0;i<40;i++){
                Vector2 Orbit(int j){
                    float u=j*Mathf.PI/20;
                    return new Vector2(9*Mathf.Cos(u)+4.8f*Mathf.Sin(u),-12*Mathf.Cos(u)+3.6f*Mathf.Sin(u));
                }
                var a=Orbit(i);var b=Orbit(i+1);
                Stroke(a.x,a.y,b.x,b.y,.15f,White,1);
            }
            Stroke(-18,-6,9,5,.92f,red,2);Stroke(9,5,21,14,.7f,red,2);
            Stroke(-11,-15,21,14,.42f,red,2);
            void Ink(float x,float y,float u,float v)=>Stroke(x,y,u,v,.55f,White,3);
            Ink(-13,-3,-13,3);Ink(-13,3,-9,-3);Ink(-9,-3,-9,3);
            for(int i=0;i<2;i++){
                float x=-5+14*i;
                Ink(x-2.5f,-3,x,3);Ink(x,3,x+2.5f,-3);Ink(x-1.9f,-.7f,x+1.9f,-.7f);
            }
            Ink(5,2.7f,1,2.7f);Ink(1,2.7f,1,1);Ink(1,1,5,-1);Ink(5,-1,5,-2.7f);Ink(5,-2.7f,1,-2.7f);
        }
        void Clock() {
            Box(12,12,-3,55,0xb59165,2);Box(13,13,55,69,0xc4a479);
            for(int s=0;s<4;s++){
                yaw+=Mathf.PI/2;
                Beam(V(0,62,6.5f),V(0,62,6.7f),3.55f,White,5,32);
                Beam(V(0,62,6.8f),V(0,64.8f,6.8f),.15f,Dark);
                Beam(V(0,62,6.8f),V(2,61,6.8f),.17f,Dark);
                if(!far)WestminsterDial();
                SpireCorner(6,6);
            }
            Loft(Rect(14,14,69),Rect(6,6,81),Dark);
            Box(6,6,81,85,Gold,2);Loft(Rect(7,7,85),Rect(.2f,.2f,96),Dark);
        }
        // All dial elements sit in front of the open cylindrical surround.
        // Winding faces away from the shaft, including the inset opal glass.
        void WestminsterDial(){
            const int ink=0x183452;
            Vector3 Dial(float angle,float r,float depth)=>
                V(r*Mathf.Sin(angle),62+r*Mathf.Cos(angle),depth);
            for(int i=0;i<60;i++){
                float a=i*Mathf.PI/30,b=(i+1)*Mathf.PI/30;
                m.Tri(World(V(0,62,6.69f)),World(Dial(b,3.54f,6.69f)),World(Dial(a,3.54f,6.69f)),0xf2edcf,5);
                Quad(Dial(a,3.38f,6.71f),Dial(b,3.38f,6.71f),Dial(b,3.62f,6.71f),Dial(a,3.62f,6.71f),Gold);
                Quad(Dial(a,2.34f,6.71f),Dial(b,2.34f,6.71f),Dial(b,2.4f,6.71f),Dial(a,2.4f,6.71f),ink);
                float wide=i%5==0?.022f:.011f,inner=i%5==0?3.14f:3.22f;
                Quad(Dial(a-wide,inner,6.73f),Dial(a+wide,inner,6.73f),
                    Dial(a+wide,3.38f,6.73f),Dial(a-wide,3.38f,6.73f),ink);
                if(i%5==0)Beam(Dial(a,.28f,6.72f),Dial(a,2.34f,6.72f),.027f,ink,0,4);
            }
            string[] hours={"XII","I","II","III","IV","V","VI","VII","VIII","IX","X","XI"};
            for(int i=0;i<12;i++){
                float a=i*Mathf.PI/6;
                Vector3 tangent=V(Mathf.Cos(a),-Mathf.Sin(a),0);
                for(int j=0;j<hours[i].Length;j++){
                    char c=hours[i][j];
                    var offset=tangent*((j-(hours[i].Length-1)*.5f)*.264f);
                    var lo=Dial(a,2.5f,6.74f)+offset;
                    var hi=Dial(a,3.08f,6.74f)+offset;
                    if(c=='I')Beam(lo,hi,.046f,ink,0,4);
                    else for(int sign=-1;sign<=1;sign+=2)
                        Beam(lo-tangent*(c=='V'?0:sign*.102f),hi+tangent*(sign*.102f),.041f,ink,0,4);
                }
            }
            for(int side=-1;side<=1;side+=2){
                Box(.63f,.57f,54.6f,69.15f,Pale,0,side*5.93f,6.53f);
                for(int j=0;j<4;j++)Box(.27f,.38f,3,54.85f,0xd6bb89,0,side*(1.35f+j*1.36f),6.04f);
                Beam(V(side*5.5f,69,5.51f),V(side*2.45f,81,2.46f),.13f,Gold);
            }
            Box(13.54f,.68f,54.52f,55.17f,Pale,0,0,6.42f);
            Box(13.54f,.56f,67.91f,68.26f,Gold,0,0,6.47f);
        }
        void SpireCorner(float x,float z) {Drum(6,.9f,.05f,68,77,Gold,0,x,z);}
        void Taj() {
            Box(95,95,-4,6.7f,Pale);Box(54,54,6.7f,33,White);
            for(int i=0;i<4;i++) {
                yaw+=Mathf.PI/2;
                Box(20,3,7,37,White,0,0,27);Box(12,1,7,23,Dark,0,0,28.2f);
                Beam(V(0,23,28.5f),V(0,23,28.8f),6,Dark,0,24);
                Drum(16,2.35f,1.5f,6,46,White,0,42,42);
                foreach(int h in new[]{19,33,45})Drum(16,2.6f,2.6f,h,h+1,White,0,42,42);
                Ball(42,47,42,2.3f,2,White);Drum(12,5,5,33,39,Pale,2,17,17);
                Ball(17,40,17,5,5,White);
            }
            Drum(28,13,13,33,44,White);Ball(0,49,0,15,14,White,0,18);Drum(20,7,.2f,61,68,White);Spire(68,73,1);
        }
        void Arena() {
            // Long axis east-southeast. Only the north arc retains the outer envelope.
            const int stone=0xc5ad91,brick=0x997963,shade=0x665143,edge=0xd6c4ac;
            Vector3 E(float j,float r,float h){
                float a=j*Mathf.PI/40;
                return V(r*Mathf.Cos(a),h,(r-16.25f)*Mathf.Sin(a));
            }
            void Rim(int j,float r,float from,float to,float rise,int tint){
                Quad(E(j,r,from),E(j,r,rise),E(j+1,r,rise),E(j+1,r,from),tint);
                Quad(E(j,r,rise),E(j,r-to,rise),E(j+1,r-to,rise),E(j+1,r,rise),edge);
            }
            Drum(far?40:80,94.5f,94.5f,-5,.19f,0xb3a08c,0,0,0,.827f);
            Drum(far?28:56,43.5f,43.5f,.18f,.5f,0x675041,0,0,0,.63f);
            for(int j=0;j<80;j++){
                bool tall=j>=5 && j<44;
                float r=tall?94.5f:81;
                for(int tier=0;tier<(tall?3:2);tier++){
                    float h=tier*11.5f;
                    int tint=(j+3*tier)%7==1?0xb9a187:stone;
                    Vector3 Bay(float f,float y,float back=0)=>E(j+f,r-back,h+y);
                    // Recessed gallery and transverse piers, arch intrados left open.
                    if(!far){
                        Quad(Bay(0,0,5),Bay(0,10,5),Bay(1,10,5),Bay(1,0,5),shade);
                        Quad(Bay(.2f,0,5),Bay(.2f,8,5),Bay(.2f,8),Bay(.2f,0),brick);
                        Quad(Bay(.8f,0),Bay(.8f,8),Bay(.8f,8,5),Bay(.8f,0,5),shade);
                    }
                    Quad(Bay(0,0),Bay(0,11.5f),Bay(.2f,11.5f),Bay(.2f,0),tint);
                    Quad(Bay(.8f,0),Bay(.8f,11.5f),Bay(1,11.5f),Bay(1,0),tint);
                    int n=far?2:5;
                    for(int arc=0;arc<n;arc++){
                        float a=Mathf.PI*arc/n,b=Mathf.PI*(arc+1)/n;
                        float u=.5f-.3f*Mathf.Cos(a),v=.5f-.3f*Mathf.Cos(b);
                        float y=6.25f+2.45f*Mathf.Sin(a),z=6.25f+2.45f*Mathf.Sin(b);
                        Quad(Bay(u,y),Bay(u,11.5f),Bay(v,11.5f),Bay(v,z),tint);
                        if(!far)Quad(Bay(u,y),Bay(v,z),Bay(v,z,4.96f),Bay(u,y,4.96f),shade);
                    }
                    if(!far)Rim(j,r+.42f,h+10.83f,4.8f,h+11.55f,edge);
                }
                if(tall){
                    float h=47.45f+.55f*Mathf.Cos(j*5);
                    Rim(j,r,34.5f,4,h,stone);
                    Quad(E(j,r-4,34),E(j+1,r-4,34),E(j+1,r-4,h),E(j,r-4,h),brick);
                    if(!far){
                        // Back of the surviving arc, including the open upper galleries.
                        for(int level=0;level<3;level++){
                            float y=level*11.5f;
                            Quad(E(j,r-5.12f,y),E(j+.21f,r-5.12f,y),E(j+.21f,r-5.12f,y+11.5f),E(j,r-5.12f,y+11.5f),brick);
                            Quad(E(j,r-5.12f,y+8.72f),E(j+1,r-5.12f,y+8.72f),E(j+1,r-5.12f,y+11.5f),E(j,r-5.12f,y+11.5f),stone);
                        }
                        if((j&1)==0)Quad(E(j+.31f,r-4.1f,38),E(j+.69f,r-4.1f,38),E(j+.69f,r-4.1f,41),E(j+.31f,r-4.1f,41),shade);
                    }
                    if(!far && j%2==0)Quad(E(j+.31f,r+.075f,38),E(j+.31f,r+.075f,41),E(j+.69f,r+.075f,41),E(j+.69f,r+.075f,38),shade);
                }
                // Broken concentric walls, radial foundations and fragments of seating.
                for(int t=0;t<3;t++){
                    float outer=55+t*11;
                    float y=11+6*t+.7f*Mathf.Sin(j*1.35f+t);
                    Quad(E(j,outer,1),E(j+1,outer,1),E(j+1,outer,y),E(j,outer,y),brick);
                    Quad(E(j,outer,y),E(j,outer+2,y),E(j+1,outer+2,y),E(j+1,outer,y),stone);
                    if(far)continue;
                    if((j+4*t)%23<7){
                        Quad(E(j,outer-9,y-6),E(j+1,outer-9,y-6),E(j+1,outer,y),E(j,outer,y),0xb29c86);
                    }else{
                        var a=E(j,outer-9,y-6);var b=E(j,outer,y);
                        Beam(a,b,.85f,brick,0,4);
                        Quad(E(j,outer-9,0),E(j,outer,0),b,a,shade);
                    }
                }
            }
            for(int i=-5;i<=5;i++){
                float z=i*4.3f;
                float span=41*Mathf.Sqrt(1-z*z/730);
                Box(span*2,1.15f,.25f,4.4f+.42f*Mathf.Sin(i*7),brick,0,0,z);
                if(!far)for(int k=0;k<6;k++)Box(.8f,3.4f,.3f,4.1f,stone,0,span*(k-3)/3.6f,z+2);
            }
            // Partial timber reconstruction above the eastern end of the hypogeum.
            for(int i=-13;i<13;i++){
                float a=i*Mathf.PI/40,b=(i+1)*Mathf.PI/40;
                Quad(V(22,5,27*Mathf.Sin(a)),V(22,5,27*Mathf.Sin(b)),E(i+1,43.5f,5),E(i,43.5f,5),0xd8bf9f);
            }
        }
        void Shells() {SydneyOpera();}
        void Basil() {
            Box(44,44,-4,10,0xad553d,1);
            for(int i=0;i<=8;i++) {
                var p=Polar(i==8?0:19,0,i*.785398f);float h=i==8?34:i%2==0?25:19;
                Drum(8,7,5,10,h,0xc87656,1,p.x,p.z);
                Ball(p.x,h+4,p.z,6,6,i==8?Gold:i%2==0?0x478c73:0xc74c36);
                Drum(12,4,.1f,h+8,h+13.5f,Gold,5,p.x,p.z);
            }
        }
    }
}
