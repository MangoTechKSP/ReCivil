using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        void AmPentagon() { new PentagonModel(m,origin,yaw,far).Build(); }

        // Public exterior. Virginia DHR 000-0072, section 7, and the 2018 aerial
        // from the Potomac. Orientation fitted to the packaged OSM outline.
        sealed class PentagonModel : Form
        {
            const float Outer=193.4f, Court=75.8f, Tan36=.72654253f;
            const float Base=4.65f, Head=15.65f, Eave=19.7f, Ridge=23.5f;
            const int Ashlar=0xd5c9b3, Trim=0xede2cf, Course=0xbfb39f, Plinth=0xb4a992;
            const int Shadow=0x655f56, Concrete=0xc0b7a6, Slate=0x646568, Zinc=0x898985;
            readonly bool distant;
            public PentagonModel(Batch mesh,Vector3 centre,float angle,bool far) : base(mesh,centre,angle) {
                distant=far;
            }

            public void Build() {
                float angle=yaw;
                for(int side=0;side<5;side++) {
                    yaw=angle-side*72*Mathf.Deg2Rad;
                    // Each strip ends on the angle bisectors. No filled cap across the courtyard.
                    Strip(Outer,-2,Outer,Base,Plinth,15);
                    Strip(Outer+.26f,Base-.44f,Outer+.26f,Base,Trim);
                    Strip(Outer+.26f,Base,Outer,Base,Trim);
                    Front(side);
                    Strip(Outer,Head,Outer,Eave,Ashlar,15);
                    Strip(Outer+.45f,Head+.57f,Outer+.45f,Head+1.04f,Trim);
                    Strip(Outer+.45f,Head+1.04f,Outer,Head+1.04f,Trim);
                    Strip(Outer+.14f,Eave-.43f,Outer+.14f,Eave,Trim);
                    Strip(Outer+.14f,Eave,Outer,Eave,Trim);

                    const float width=16.4f, pitch=(Outer-Court-width)/4;
                    for(int ring=0;ring<5;ring++) {
                        float outer=Outer-pitch*ring, inner=outer-width;
                        float rim=ring==0||ring==4?Eave:20.05f;
                        if(ring>0) Wall(outer,.55f,rim-.55f,5,false);
                        Wall(inner,.55f,rim-.55f,5,true);
                        if(ring>0) Strip(outer,rim-.55f,outer,rim,Trim);
                        Strip(inner,rim,inner,rim-.55f,Trim);
                        if(ring==0 || ring==4) {
                            float middle=(outer+inner)*.5f;
                            Strip(outer,rim,middle,Ridge,ring==0?Zinc:Slate,16);
                            Strip(middle,Ridge,inner,rim,Slate,16);
                        } else {
                            Strip(outer,rim,inner,rim,ring==2?0x73706a:0x87827b,6);
                            if(!distant) {
                                Strip(outer,rim+.04f,outer-.47f,rim+.04f,Concrete);
                                Strip(inner+.48f,rim+.04f,inner,rim+.04f,Concrete);
                                RoofDetails(side,ring,(inner+outer)*.5f,rim);
                            }
                        }
                        if(ring<4) {
                            float next=outer-pitch;
                            Strip(inner,.55f,next,.55f,Shadow);
                            Bridge(inner,next,-.337f);
                            Bridge(inner,next,.337f);
                        }
                    }
                    Garden();
                }
            }

            void Strip(float a,float y,float b,float h,int colour,int style=0) {
                Quad(V(-a*Tan36,y,a),V(a*Tan36,y,a),V(b*Tan36,h,b),V(-b*Tan36,h,b),colour,style);
            }

            void Wall(float z,float bottom,float top,int floors,bool reverse) {
                float w=z*Tan36*(reverse?-1:1);
                // The shader supplies filtered windows, stone and warm night lighting for the
                // light wells. Scale UVs so no half-height row appears at the roof.
                m.Face(World(V(-w,bottom,z)),World(V(w,bottom,z)),World(V(w,top,z)),World(V(-w,top,z)),
                    Concrete,1,Mathf.Round(2*Mathf.Abs(w)/3.05f)*2.9f,3.25f*floors);
            }

            void Panel(float x,float z,float width,float lo,float hi,int colour,int style=0) {
                float l=x-width*.5f,r=x+width*.5f;
                Quad(V(l,lo,z),V(r,lo,z),V(r,hi,z),V(l,hi,z),colour,style);
            }

            void Front(int side) {
                if(distant)Wall(Outer,Base,Head,3,false);
                else Strip(Outer,Base,Outer,Head,Ashlar,15);
                Colonnade(0,16,side<2?6.4f:1.15f,true);
                for(int sign=-1;sign<=1;sign+=2) {
                    Colonnade(64*sign,5,1.03f,false);
                    if(distant) continue;
                    for(int bay=0;bay<31;bay++) {
                        // Two separated banks of punched openings on each wing.
                        float x=sign*(bay<9?27+bay*3.12f:74.3f+(bay-9)*3.01f);
                        for(int row=0;row<3;row++) {
                            float h=Base+.68f+row*(Head-Base)/3;
                            int variation=bay*31+row*17+side*3+sign;
                            Panel(x,Outer+.035f,1.65f,h-.12f,h+2.23f,Shadow);
                            Panel(x,Outer+.064f,1.37f,h,h+2.02f,
                                variation%4==0?0x464641:0x333739,variation%5==0?9:18);
                            Panel(x,Outer+.094f,1.43f,h+1.21f,h+1.30f,0x958e7f);
                        }
                        if(side==2 || side==3)
                            Panel(x,Outer+.04f,1.62f,1.2f,3.27f,0x383934,18);
                    }
                }
            }

            void Colonnade(float x,int count,float projection,bool central) {
                const float spacing=2.77f;
                float span=(count-1)*spacing, w=span+1.38f, z=Outer+projection;
                float crown=central?20.93f:19.98f;
                Panel(x,Outer+.13f,w,Base,Head,Shadow);
                Box(w+.72f,projection+.88f,-1,Base,Course,15,x,Outer+projection*.5f);
                Box(w+.52f,projection+.7f,Head,crown,Ashlar,15,x,Outer+projection*.5f);
                Box(w+1.25f,projection+1.38f,Head+.55f,Head+1.04f,Trim,0,x,Outer+projection*.5f);
                Box(w+.92f,projection+.98f,crown-.26f,crown+.06f,Trim,0,x,Outer+projection*.5f);
                for(int i=0;i<count;i++) {
                    float u=x-span*.5f+i*spacing;
                    if(distant)Panel(u,z+.43f,.95f,Base,Head,Trim);
                    else {
                        Box(.98f,.92f,Base,Head,Trim,0,u,z-.06f);
                        Box(1.24f,1.19f,Head-.31f,Head,Course,0,u,z-.06f);
                        Panel(u,z+.46f,1.23f,Base,Base+.54f,Trim);
                        if(i+1<count) {
                            float mid=u+spacing*.5f;
                            Panel(mid,Outer+.17f,1.66f,Base+.04f,Head-.25f,0x313336,18);
                            for(int row=1;row<=2;row++) {
                                float h=Base+(Head-Base)*row/3;
                                Panel(mid,Outer+.22f,1.98f,h-.56f,h+.46f,Course);
                            }
                        }
                        if(central)
                            Panel(u,z+.4f,.084f,Head+1.1f,crown-.26f,Course);
                    }
                }
                if(projection<2) return;
                if(!distant)for(int sign=-1;sign<=1;sign+=2)
                    for(int i=1;i<=2;i++)Box(.98f,.98f,Base,Head,Trim,0,x+sign*span*.5f,Outer+i*2.09f);
                // Broad symmetrical flights and a stone landing on the two projecting porches.
                int steps=distant?3:24;
                for(int j=0;j<steps;j++){
                    float top=Base*(steps-j)/steps;
                    Box(w+1,10f/steps,-1,top,j%2==0?Course:Ashlar,0,x,z+.42f+(j+.5f)*10/steps);
                }
                for(int sign=-1;sign<=1;sign+=2)
                    Box(1.28f,11,-1,Base+.24f,Trim,15,x+sign*(w*.5f+.87f),z+5.09f);
            }

            void Bridge(float outer,float inner,float slope) {
                float a=outer*slope, b=inner*slope;
                const float half=5.8f, top=20.36f;
                Quad(V(a-half,top,outer),V(a+half,top,outer),V(b+half,top,inner),V(b-half,top,inner),Zinc,16);
                Quad(V(a+half,.54f,outer),V(b+half,.54f,inner),V(b+half,top,inner),V(a+half,top,outer),Concrete,1);
                Quad(V(b-half,.54f,inner),V(a-half,.54f,outer),V(a-half,top,outer),V(b-half,top,inner),Concrete,1);
            }

            void RoofDetails(int side,int ring,float z,float rim) {
                // Generic low rooftop silhouettes, intentionally varied rather than repeated towers.
                for(int j=-2;j<=2;j++) {
                    int id=side*17+ring*7+j*3;
                    float x=z*(.265f*j+.022f*(id%3-1)),offset=id%2==0?-2.6f:2.6f;
                    float width=3.1f+.77f*(id%7),h=rim+.55f+.32f*(id%5);
                    Box(width,3.45f,rim,h,0xbeb8a9,0,x,z+offset);
                    Box(width+.29f,3.72f,h,h+.16f,0xe2ddcf,0,x,z+offset);
                    Panel(x,z+offset+1.75f,width*.71f,rim+.14f,h-.1f,0x706e66);
                }
            }

            void Garden() {
                Strip(Court,.55f,Court-5.25f,.55f,Course,8);
                m.Tri(World(V(0,.55f,0)),World(V(-(Court-5.25f)*Tan36,.55f,Court-5.25f)),
                    World(V((Court-5.25f)*Tan36,.55f,Court-5.25f)),0x87996a,19);
                Strip(26,.62f,22,.62f,Plinth,8);
                for(int sign=-1;sign<=1;sign+=2) {
                    float slope=.343f*sign;
                    Quad(V(slope*71-1.8f,.61f,71),V(slope*71+1.8f,.61f,71),
                        V(slope*25+1.8f,.61f,25),V(slope*25-1.8f,.61f,25),Plinth,8);
                }
            }
        }
    }
}
