using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Above-grade pavilion. OSM ways 491340789 and 521662177.
        void JobsPavilion(){
            const int steel=0x72797b,ceiling=0xd4c8b8,stone=0xcebc9f,trim=0xb09c82;
            const float r=20.5f;
            m.Seed=1709;
            int n=far?44:88;
            float pitch=Mathf.PI*2/n;
            Drum(n,26.72f,26.72f,-2,.03f,0xb1a69a);
            Drum(n,25.13f,25.13f,.03f,.145f,0xc6bdaf);
            Drum(n,23.62f,23.62f,.145f,.26f,0xd3cbbc);
            int floor=m.V.Count;
            Drum(n,20.55f,20.55f,.26f,.284f,stone,5);
            CampusGain(floor,82);
            for(int i=0;i<n;i++){
                int panel=far?i:i/2;
                float a=.17f-i*pitch,b=a-pitch;
                bool portal=panel%22==0||panel%22==21;
                CampusWindow(a,b,r,.29f,7.29f,0xacbfc4);
                // The roof skin and tapered soffit meet in a rolled edge.
                CampusSkin(a,b,23.75f,19.96f,7.53f,8.32f,0x5e6060);
                CampusSkin(a,b,19.96f,8.5f,8.32f,9.31f,0x696b6c);
                CampusSkin(a,b,8.5f,1.63f,9.31f,9.56f,0x6d7071);
                CampusSkin(a,b,1.63f,20.52f,7.86f,7.29f,0xe4c7a0,5);
                CampusGain(m.V.Count-4,106);
                CampusSkin(a,b,20.52f,23.75f,7.29f,7.37f,ceiling);
                CampusWall(a,b,23.75f,7.37f,7.53f,steel,18);
                CampusWall(a,b,r+.015f,.27f,.36f,steel);
                CampusWall(a,b,r+.015f,7.17f,7.31f,steel);
                CampusWall(a,b,r+.023f,7.09f,7.17f,0xffdcaf,5);
                CampusWall(a,b,r+.022f,.36f,.399f,0xffc582,5);
                if(far)continue;
                CampusSkin(a,b,19.71f,19.78f,7.295f,7.291f,0xffddbf,5);
                if((i&1)==0){
                    Beam(Polar(r,.32f,a),Polar(r,7.21f,a),.015f,steel,0,4);
                    const float width=.00095f;
                    CampusSkin(a+width,a-width,23.755f,19.96f,7.548f,8.338f,0x444849);
                    CampusSkin(a+width,a-width,19.96f,8.5f,8.338f,9.328f,0x444849);
                    CampusSkin(a+width,a-width,8.5f,1.63f,9.328f,9.578f,0x444849);
                    Beam(Polar(20.51f,7.27f,a),Polar(1.63f,7.84f,a),.014f,trim,0,4);
                    for(int k=0;k<3;k++){
                        float rad=9.1f+k*4.6f;
                        var p=Polar(rad,0,a);
                        float h=7.86f-(rad-1.63f)*.0302f;
                        Drum(6,.072f,.092f,h-.043f,h-.004f,0xffe4c4,5,p.x,p.z);
                    }
                }
                if(portal){
                    Beam(Polar(r+.03f,.33f,a),Polar(r+.03f,3.17f,a),.028f,steel,0,5);
                    Beam(Polar(r+.03f,3.17f,a),Polar(r+.03f,3.17f,b),.036f,steel,0,5);
                    Beam(Polar(r+.106f,1.02f,a-.0048f),Polar(r+.106f,2.07f,a-.0048f),.029f,steel);
                }
            }
            Drum(far?16:44,1.65f,1.65f,7.82f,9.58f,0x65686a);
            // Curved stone stair surrounds stop at grade. The auditorium
            // below is omitted so the scene never cuts the live terrain.
            for(int side=-1;side<=1;side+=2){
                Vector3 centre=Polar(10.35f,0,1.74f)*side;
                int arcs=far?10:32;
                for(int i=0;i<arcs;i++){
                    float a=.17f+(side<0?Mathf.PI:0)-i*4.84f/arcs;
                    float b=a-4.84f/arcs;
                    var u=centre+Polar(5.13f,.29f,a);var v=centre+Polar(5.13f,.29f,b);
                    var p=centre+Polar(4.64f,.29f,a);var q=centre+Polar(4.64f,.29f,b);
                    var h=Vector3.up*1.176f;
                    int step=m.V.Count;
                    Quad(u,v,v+h,u+h,stone,5);
                    Quad(q,p,p+h,q+h,trim,5);
                    Quad(u+h,v+h,q+h,p+h,0xebdcc8,5);
                    CampusGain(step,107);
                    if(i==0)Quad(p,u,u+h,p+h,stone);
                    if(i==arcs-1)Quad(v,q,q+h,v+h,stone);
                    if(!far){
                        Beam(u+Vector3.up*.86f,v+Vector3.up*.86f,.029f,steel,0,5);
                        Beam(p+Vector3.up*.91f,q+Vector3.up*.91f,.024f,0xffca78,5,5);
                    }
                }
            }
            // Glass lift with a circular landing and an overhead collar.
            var lift=Polar(13.55f,0,3.31f);
            const float tau=Mathf.PI*2;
            int sides=far?10:32;
            for(int k=0;k<sides;k++){
                var a=lift+Polar(1.58f,.29f,-k*tau/sides);
                var b=lift+Polar(1.58f,.29f,-(k+1)*tau/sides);
                GlassQuad(a,b,b+Vector3.up*2.92f,a+Vector3.up*2.92f,0x88a5a5);
                if(!far && k%8==0)Beam(a,a+Vector3.up*2.94f,.021f,steel,0,4);
            }
            Drum(sides,1.6f,1.6f,3.21f,3.31f,steel,0,lift.x,lift.z);
        }
    }
}
