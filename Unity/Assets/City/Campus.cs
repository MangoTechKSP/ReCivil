using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        // Facade radii from WGS84 footprint, not the larger extents of the shade fins.
        void Campus() {
            int n=far?80:256;
            float sector=Mathf.PI*2/n;
            for(int i=0;i<n;i++) {
                float a=-sector*i,b=a-sector;
                bool lobby=(i%(n/8))<(far?1:3);
                // Both faces of the ring, with occupied space set back from the curtain wall.
                for(int side=0;side<2;side++) {
                    float s=side==0?1:-1,r=side==0?238:182;
                    float start=side==0?a:b,end=side==0?b:a;
                    float rBack=r-(lobby?13:5.5f)*s;
                    Band(start,end,r,r,-7,.12f,0x938f84);
                    if(far) {
                        Band(start,end,r,r,.12f,20.85f,0x506673,3);
                        for(int j=1;j<=4;j++)Band(start,end,r+2.6f*s,r+2.6f*s,j*5.2f-.32f,j*5.2f,White);
                    } else {
                        if(lobby)Band(start,end,rBack,rBack,0,20.8f,0x85684e,17);
                        else Band(start,end,rBack,rBack,0,20.8f,0x675f53,3);
                        // Transparent outer shell. Single layer across four floors to limit overdraw.
                        GlassQuad(Polar(r,.08f,start),Polar(r,.08f,end),Polar(r,20.76f,end),Polar(r,20.76f,start),0xa2c0c0);
                        for(int j=0;j<=4;j++) {
                            float h=j*5.2f;
                            Band(start,end,rBack,r+s*3.15f,h,h,0xe8e5dc);
                            Band(start,end,r+s*3.15f,r+s*3.15f,h-.23f,h,0xf1ede5);
                            if(j>0)Band(start,end,r+s*3.15f,r,h-.23f,h-.58f,0xaaa79c);
                            if(j>0 && !lobby)Band(start,end,r,r,h-.58f,h,0x252e30);
                        }
                        // Slim white columns behind large curved glass bays.
                        if((i&1)==0)Beam(Polar(r-s*1.45f,0,start),Polar(r-s*1.45f,20.8f,start),.24f,White,0,5);
                        Beam(Polar(r+s*.025f,0,start),Polar(r+s*.025f,20.8f,start),.065f,0x3c484c,0,3);
                        if(lobby) {
                            Band(start,end,rBack+s*.3f,rBack+s*.3f,3.8f,3.94f,0xfcd89b,5);
                            Band(start,end,r+s*7,rBack,0,.04f,Pale);
                        }
                    }
                }
                // Two sloping PV fields separated by a continuous glazed skylight and eight service slots.
                Band(a,b,179,241,20.81f,20.81f,0xc8c6c1);
                Band(a,b,181,199,21.07f,22.9f,lobby?0xbdc7c8:0x2c3745,lobby?18:16);
                Band(a,b,200,210.5f,22.9f,24,0x91b4c1,18);
                Band(a,b,211.5f,239,22.9f,21.07f,lobby?0xbdc7c8:0x273341,lobby?18:16);
                if(!far) {
                    Band(a,b,199,200,22.9f,22.9f,White);
                    Band(a,b,210.5f,211.5f,24,22.9f,White);
                    if(i%4==0) {
                        Band(a,a-.002f,181,199,21.15f,22.98f,Steel);
                        Band(a,a-.002f,211.5f,239,22.98f,21.15f,Steel);
                    }
                }
            }
            // Courtyard pond, aligned to the mapped water feature rather than the ring centre.
            Drum(48,24.6f,24.6f,-1,.16f,0x426b70,0,-63,53);
        }
        void Band(float a,float b,float inner,float outer,float bottom,float top,int col,int style=0) {
            var x=World(Polar(inner,bottom,a));var y=World(Polar(inner,bottom,b));
            var w=World(Polar(outer,top,b));var z=World(Polar(outer,top,a));
            if((a-b)*(outer-inner)>0)m.Face(y,x,z,w,col,style,-1,-1,bottom,a*inner);
            else m.Face(x,y,w,z,col,style,-1,-1,bottom,-a*inner);
        }
    }
}
