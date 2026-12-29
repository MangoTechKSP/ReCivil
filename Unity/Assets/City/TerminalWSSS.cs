using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Batch {
        // Override only the UVs of the most recently emitted Jewel face.
        internal void JewelTriangleUV(Vector2 a,Vector2 b,Vector2 c){
            int k=V.Count-3;
            uv[k]=a;uv[k+1]=b;uv[k+2]=c;
        }
        internal void JewelWaterUV(float u0,float u1,float drop,bool inside){
            int k=V.Count-4;
            float a=inside?drop:0,b=inside?0:drop;
            uv[k]=new Vector2(u0,a);uv[k+1]=new Vector2(u1,a);
            uv[k+2]=new Vector2(u1,b);uv[k+3]=new Vector2(u0,b);
        }

        // One triangular opening, bounded by real frame members. Keep all
        // three UVs inside one passenger-hall pane. The ceiling and depth
        // are still calculated from the actual viewing ray and position.
        internal void ChangiOpening(Vector3 a,Vector3 b,Vector3 c,int colour,byte gain){
            int k=V.Count;
            Tri(a,b,c,colour,47);
            uv[k]=new Vector2(.24f,.37f);
            uv[k+1]=new Vector2(1.86f,.37f);
            uv[k+2]=new Vector2(1.05f,3.03f);
            for(int i=k;i<k+3;i++)SetLamp(i,gain);
        }
    }

    // Changi Terminal 1, Jewel, Skytrain, footbridges and control tower.
    // Survey outlines and alignment © OpenStreetMap contributors (ODbL).
    // Distances and design sources are recorded in docs/changi.md.
    public sealed class TerminalWSSS : Form {
        public const double Lat=1.3627079,Lon=103.9910807;
        const float Axis=-.40526747f,C=.91899698f,S=-.39426458f;
        const float Jx=-27.8f,Jz=-312.25f,Vortex=-324.5f,Tx=-23.1f,Tz=-438.25f;
        const int Pearl=0xe0e4df, Frost=0xc1cdd0, WhiteMetal=0xf0eee5,
            Aluminium=0xb1bebe, Recess=0x36474d, Graphite=0x293942, Cool=0x739294,
            Sea=0x45747d, Pane=0x376072, Cloud=0x83a7a8, Core=0x717d7e, Wall=0xbcbcb1,
            Deck=0x9b9f9a, Asphalt=0x62696b, Rib=0x81999d, Leaf=0x6c8250;
        const int RoofGlass=32,Gallery=44,PassengerHall=47;
        const int JewelGlass=52,Cascade=53,Pool=54;
        readonly bool near;
        TerminalWSSS(Batch b,Vector3 o,float angle,bool detail):base(b,o,angle+Axis){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var t=new TerminalWSSS(target,origin,radians,detail);
            t.Jewel();
            t.MainHall();
            t.Tower();
            t.Piers();
            t.Connections();
            foreach(var arm in Arms)t.Board(arm);
        }
        static bool Strip(float x,float z,float[] p,float half){
            for(int i=2;i<p.Length;i+=2){
                float dx=x-p[i-2],dz=z-p[i-1],u=p[i]-p[i-2],v=p[i+1]-p[i-1];
                float t=Mathf.Clamp01((dx*u+dz*v)/(u*u+v*v));
                dx-=u*t;dz-=v*t;
                if(dx*dx+dz*dz<half*half)return true;
            }
            return false;
        }
        static bool WingContains(float x,float z,float[] w){
            if(z<w[2]-2 || z>w[w.Length-1]+2)return false;
            for(int i=3;i<w.Length;i+=3){
                if(z>w[i+2]+2)continue;
                float f=Mathf.Clamp01((z-w[i-1])/(w[i+2]-w[i-1]));
                return x>=Mathf.Lerp(w[i-3],w[i],f)-2 && x<=Mathf.Lerp(w[i-2],w[i+1],f)+2;
            }
            return false;
        }
        public static bool Covers(float east,float north){
            float x=C*east+S*north,z=C*north-S*east;
            if(x< -373 || x>323 || z< -669 || z>392)return false;
            float j=(x-Jx)/104,k=(z-Jz)/77.7f;
            if(j*j+k*k<1 || (x-Tx)*(x-Tx)+(z-Tz)*(z-Tz)<17*17)return true;
            if(x>=-235 && x<=186 && z>=-125 && z<=-43)return true;
            if(x>=-138 && x<=83 && z>=-247 && z<=-33)return true;
            if(x>=-206 && x<=160 && z>=-190 && z<=-122)return true;
            if(x>=-208 && x<=-177 && z>=-620 && z<=-569)return true;
            if(x>=128 && x<=159 && z>=-658 && z<=-599)return true;
            foreach(var path in Wings)if(WingContains(x,z,path))return true;
            if(z< -115 && x>=-207 && x<=157){
                if(Strip(x,z,Arrival,6.7f) || Strip(x,z,Departure,7.4f))return true;
                if(Strip(x,z,T2,4.2f) || Strip(x,z,T3,4.2f))return true;
                if(Strip(x,z,Train,4.9f)||Strip(x,z,LineC,3.8f)||Strip(x,z,LineD,3.8f))return true;
            }
            if(x> -100 && x<90)return false;
            foreach(var path in Arms)if(Strip(x,z,path,4.6f))return true;
            return false;
        }
        static Vector3 Y(Vector3 a,float y){a.y=y;return a;}
        static float Square(float v)=>v*v;
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int colour,int style,bool flip){
            if(flip)Quad(d,c,b,a,colour,style);else Quad(a,b,c,d,colour,style);
        }
        void Tri(Vector3 a,Vector3 b,Vector3 c,int col,int style){
            m.Tri(World(a),World(b),World(c),col,style);
        }
        void Gain(int first,byte value){
            for(int i=first;i<m.V.Count;i++)if(m.Powered(i))m.SetLamp(i,value);
        }
        void Opening(Vector3 a,Vector3 b,Vector3 c,int col,byte gain){
            m.ChangiOpening(World(a),World(b),World(c),col,gain);
        }
        void Post(Vector3 p,float foot,float head,float r,int col=Wall,int style=43,int n=6){
            Beam(Y(p,foot),Y(p,head),r,col,style,n);
        }
        void Span(Vector3 a,Vector3 b,float wide,float thick,int tone,int style,bool close=true){
            var dir=b-a;dir.y=0;
            var n=Vector3.Cross(dir.normalized,Vector3.up)*(.5f*wide);
            Slab(a+n,b+n,b-n,a-n,thick,tone,style,close);
        }
        void Slab(Vector3 p,Vector3 q,Vector3 r,Vector3 s,float thick,int col,int style,bool close=true){
            var h=Vector3.up*thick;
            // Station roofs and soffits are opaque. The narrow edge of a
            // glazed canopy is a metal return, never another occupied floor.
            int cap=style==Gallery?41:style,edge=style==RoofGlass?41:style;
            Quad(p,q,r,s,col,cap);
            Quad(s-h,r-h,q-h,p-h,Core,cap);
            Quad(p-h,q-h,q,p,col,edge);Quad(r-h,s-h,s,r,col,edge);
            if(close){Quad(q-h,r-h,r,q,col,edge);Quad(s-h,p-h,p,s,col,edge);}
        }
        // A swept annulus, from the rolled base up over the broad crown and
        // down to a genuinely open eye. The last rings become circular and
        // move south to clear the pre-existing east-west railway.
        // Each section gives equatorial radius, polar radius, height and
        // displacement toward the mapped Rain Vortex.
        static readonly float[] Sections={
            96,70,1.85f,0, 99,73,4.9f,0, 101.25f,75.14f,8.5f,0, 102.7f,76.3f,12.2f,0,
            103,76.6f,16.1f,0, 102.55f,76.24f,19.8f,0, 101.25f,75.15f,23.42f,0,
            99.15f,73.87f,26.44f,0, 96.56f,72.2f,29.04f,0, 93.37f,69.91f,31.24f,.008f,
            89.47f,67.05f,33.07f,.023f, 85.04f,63.65f,34.53f,.048f,
            80.1f,59.94f,35.6f,.085f, 74.8f,56,36.33f,.14f, 69.1f,51.68f,36.87f,.21f,
            63.4f,47.3f,37.12f,.28f, 57.4f,43,37.18f,.36f, 51.3f,38.6f,37.07f,.45f,
            45.3f,34.3f,36.77f,.54f, 39.3f,29.96f,36.27f,.63f, 33.6f,25.95f,35.55f,.715f,
            28.4f,22.1f,34.54f,.79f, 23.6f,18.6f,33.33f,.86f, 19.2f,15.53f,31.96f,.91f,
            15.43f,12.92f,30.4f,.95f, 12.32f,10.88f,28.65f,.973f, 9.83f,9.1f,26.78f,.99f,
            7.94f,7.64f,24.92f,1, 6.8f,6.8f,23.49f,1
        };
        static readonly int[] Tint={0x305a69,0x325e6d,0x305662,0x3f6c78,0x365c67,0x355966};
        static readonly int[] Frit={0x91b3b9,0x9bb6bb,0x6d969f,0x7ba4ab,0x91aaa9,0xabc6c6};
        // Keep the meridians continuous from the foot to the oculus.
        // Stagger alternate columns along the section, leaving both end rings
        // fixed. Adjacent diagonal braces then meet exactly on the same rib.
        static Vector3 Node(int row,int i,int n,int step){
            int k=row*4;
            float a=2*Mathf.PI*i/n,cs=Mathf.Cos(a),sn=Mathf.Sin(a);
            Vector3 At(int j){
                float t=Sections[j+3];
                return V(Jx+t*.62f+Sections[j]*cs,Sections[j+2],Mathf.Lerp(Jz,Vortex,t)+Sections[j+1]*sn);
            }
            var p=At(k);
            return row==0 || k+4==Sections.Length?p:Vector3.Lerp(p,At(k+(i%2==0?-4:4)*step),.25f);
        }
        // A shallow cap follows an actual edge of the triangulation. Shared
        // edges are emitted once. Omit the fine lattice at long distances.
        void Bar(Vector3 a,Vector3 b,Vector3 normal,float w,int col,byte wash=0){
            var u=Vector3.Cross(normal,(b-a).normalized)*w;
            var h=normal*.052f;
            Quad(a+h-u,b+h-u,b+h+u,a+h+u,col,wash>0?31:41);
            if(wash>0)Gain(m.V.Count-4,wash);
        }
        // Silvery frit predominates lower down. Selected clear lights reveal
        // the public galleries behind it. The crown uses the existing sky-
        // reflecting triangular material without rectangular window grids.
        void Facet(Vector3 a,Vector3 b,Vector3 c,int row,int panel,int triangle,int n){
            int key=(panel*47+row*31+triangle*17)%113;
            float q=(panel+.5f)/n;
            float lip=5.5f+1.55f*Mathf.Cos(q*8*Mathf.PI)+.65f*Mathf.Sin(q*14*Mathf.PI);
            bool frit=row<8 && row+(key%9)*.29f<lip+1.58f;
            bool clear=row<=6 && (key%9==0 || !frit);
            int tone=clear?Tint[key%6]:frit?Frit[(key+row)%6]:row<10?(key%5==0?0x517988:0x426c7b):Tint[key%6];
            Tri(a,b,c,tone,JewelGlass);
            // The third barycentric weight is 1 - u - v.
            m.JewelTriangleUV(Vector2.right,Vector2.up,Vector2.zero);
            int glow=frit?10:row<=21?62:84+(row-21)*16;
            Gain(m.V.Count-3,(byte)(clear?125+key%91:glow+key%16));
        }
        void Jewel(){
            int n=near?128:36;
            int last=Sections.Length/4-1,step=near?1:2;
            var prev=new Vector3[n];var next=new Vector3[n];
            for(int i=0;i<n;i++)prev[i]=Node(0,i,n,step);
            for(int row=step;row<=last;row+=step){
                for(int i=0;i<n;i++)next[i]=Node(row,i,n,step);
                for(int i=0;i<n;i++){
                    int j=(i+1)%n;
                    var a=prev[i];var b=prev[j];var c=next[i];var d=next[j];
                    bool forward=(i&1)==0;
                    if(forward){Facet(a,c,b,row,i,0,n);Facet(c,d,b,row,i,1,n);}
                    else{Facet(a,c,d,row,i,0,n);Facet(a,d,b,row,i,1,n);}
                    var normal=Vector3.Cross(c-a,b-a).normalized;
                    if(!near){
                        if((i&1)==0 && row>=6 && row<=24)Bar(a,c,normal,.159f,Rib);
                        continue;
                    }
                    float width=row<16?.091f:row<23?.058f:.029f;
                    bool main=(i&1)==0;
                    // A little reflected light on the long steel ribs draws
                    // the eye towards the brighter inner waterfall ring.
                    byte spill=(byte)(main && row>=6?18+Mathf.Max(0,row-18)*3:0);
                    Bar(a,c,normal,main?width*1.37f:width*.61f,main?0xb7c3c2:0x506971,spill);
                    Bar(forward?c:a,forward?b:d,normal,width*.45f,0x516970);
                    Bar(c,d,normal,width*.45f,0x516970);
                }
                var tmp=prev;prev=next;next=tmp;
            }
            // The plinth is recessed behind the belly. A deep reveal and
            // stainless ring terminate the grid around the open oculus.
            int baseSides=near?68:24;
            Loft(Ring(baseSides,94.9f,-1.03f,0,70.05f/96.2f,Jx,Jz),Ring(baseSides,96.2f,1.89f,0,70.05f/96.2f,Jx,Jz),Recess,43,false);
            for(int i=0;i<n;i++){
                int j=(i+1)%n;
                var a=prev[i];var b=prev[j];
                var c=V(Jx+.62f,0,Vortex);
                var u=c+Y(a-c,0)*.922f+Vector3.up*23.42f;
                var v=c+Y(b-c,0)*.922f+Vector3.up*23.42f;
                Quad(a,u,v,b,WhiteMetal,41);
                Quad(u,Y(u,22.73f),Y(v,22.73f),v,Recess,41);
            }
            VortexBasin();
            ForestValley();
            Portal(-.67f,22.1f,22.9f);
            Portal(-2.47f,22.1f,22.9f);
            Portal(-Mathf.PI*.5f,27.2f,19.8f);
            Portal(0,14.2f,17.3f);Portal(Mathf.PI,14.2f,17.3f);
        }
        // Curved cut-in lobbies are tangent to the elliptical shell. Rail
        // tunnels and the covered links enter at distinct heights.
        void Portal(float angle,float radius,float rise){
            var outwards=V(Mathf.Cos(angle)/103,0,Mathf.Sin(angle)/76.6f).normalized;
            var axis=Vector3.Cross(outwards,Vector3.up);
            var center=V(Jx+103*Mathf.Cos(angle),0,Jz+76.6f*Mathf.Sin(angle))+outwards*.74f;
            Vector3 last=Vector3.zero;
            int count=near?16:8;
            for(int i=0;i<=count;i++){
                float t=Mathf.PI*i/count;
                var top=center+axis*(radius*Mathf.Cos(t))+Vector3.up*(2.44f+rise*Mathf.Sin(t));
                if(i>0){
                    var p=Y(last,1.5f);var q=Y(top,1.5f);
                    var diag=(i%2==0);
                    if(diag){Opening(p,q,last,0x527f88,173);Opening(q,top,last,0x5e8790,173);}
                    else{Opening(p,q,top,0x4a747f,173);Opening(p,top,last,0x688d94,173);}
                    Quad(last,top,top-outwards*13,last-outwards*13,Aluminium,41);
                    if(!near){
                        // Keep the five entrance silhouettes at a distance.
                        Bar(last,top,outwards,.36f,Pearl,121);
                        last=top;
                        continue;
                    }
                    var shift=outwards*.106f;
                    for(int k=0;k<4;k++){
                        var u=Vector3.Lerp(p,last,k*.25f)+shift;
                        var v=Vector3.Lerp(q,top,k*.25f)+shift;
                        var w=Vector3.Lerp(q,top,(k+1)*.25f)+shift;
                        var r=Vector3.Lerp(p,last,(k+1)*.25f)+shift;
                        bool cross=diag!=(k%2==0);
                        Bar(cross?u:v,cross?w:r,outwards,.061f,0xa8b7b8);
                        if(k>0)Bar(u,v,outwards,.05f,0x8b9d9f);
                    }
                    int arch=m.V.Count;
                    Beam(last,top,.38f,Pearl,31,5);
                    Gain(arch,121);
                    if(i%2==0)Beam(p+outwards*.11f,last+outwards*.11f,.095f,Aluminium,41,4);
                    for(int j=0;j<3;j++){
                        float y=6.3f+4.3f*j;
                        if(y>=Mathf.Min(last.y,top.y))break;
                        var a=Y(last,y)+outwards*.08f;var b=Y(top,y)+outwards*.08f;
                        Quad(a,b,b+Vector3.up*.145f,a+Vector3.up*.145f,Frost,41);
                    }
                }
                last=top;
            }
            if(!near){
                var left=center-axis*radius;var right=center+axis*radius;
                Quad(Y(left,-1.12f),Y(right,-1.12f),Y(right,1.5f),Y(left,1.5f),Core,43);
                return;
            }
            var foot=center+Vector3.up*1.76f;
            Span(foot-axis*radius,foot+axis*radius,2.55f,2.76f,Core,43);
            for(int j=-1;j<=1;j++){
                var opening=foot+axis*(4.67f*j)+outwards*.18f;
                var a=opening+axis*1.95f;var b=opening-axis*1.95f;
                Quad(a,b,b+Vector3.up*3.61f,a+Vector3.up*3.61f,Graphite,Gallery);
                Span(a+Vector3.up*3.91f,b+Vector3.up*3.91f,2.32f,.29f,Frost,41);
                Post(opening+outwards*.16f,1.63f,5.44f,.094f,Aluminium,41,4);
            }
        }
        // A static falling sheet with separate concave and convex faces.
        // No coincident triangles, office cells or luminous floors in the water.
        void VortexBasin(){
            int sides=near?40:16;
            var center=V(Jx+.62f,0,Vortex);
            Drum(sides,11.12f,11.05f,.11f,.82f,Graphite,41,center.x,Vortex);
            for(int i=0;i<sides;i++){
                float a=i*2*Mathf.PI/sides,b=(i+1)*2*Mathf.PI/sides;
                // Preserve the final edge at U=1. Both sides share the same
                // turns from +X towards +Z, following the twist of the sheet.
                float u0=(float)i/sides,u1=(float)(i+1)/sides;
                Vector3 Rim(float angle,float r,float height)=>center+Polar(r,height,angle);
                var p=Rim(a,10.86f,.85f);var q=Rim(b,10.86f,.85f);
                Tri(center+Vector3.up*.85f,q,p,0x376475,Pool);
                m.JewelTriangleUV(Vector2.zero,new Vector2(q.x-center.x,q.z-center.z),
                    new Vector2(p.x-center.x,p.z-center.z));
                Gain(m.V.Count-3,112);
                var u=Rim(a,6.21f,23.24f);var v=Rim(b,6.21f,23.24f);
                var w=Rim(a+.105f,3.64f,.87f);var z=Rim(b+.105f,3.64f,.87f);
                float drop=u.y-w.y;
                Quad(u,v,z,w,i%3==0?0xb8dfe7:0xa6cddd,Cascade);
                m.JewelWaterUV(u0,u1,drop,false);
                var h=Rim(a,6.04f,23.24f);var k=Rim(b,6.04f,23.24f);
                Quad(Rim(a+.105f,3.46f,.87f),Rim(b+.105f,3.46f,.87f),k,h,
                    i%3==0?0x9ac1e7:0x79a8d8,Cascade);
                m.JewelWaterUV(u0,u1,drop,true);
                Quad(u,h,k,v,0x95cdee,5);
                if(!near)continue;
                Quad(p,q,Rim(b,11.22f,.85f),Rim(a,11.22f,.85f),WhiteMetal,41);
                Quad(Rim(a,11.22f,.85f),Rim(b,11.22f,.85f),Rim(b,13.8f,.85f),Rim(a,13.8f,.85f),Deck,43);
                Quad(Rim(a,13.8f,.85f),Rim(b,13.8f,.85f),Rim(b,13.97f,.85f),Rim(a,13.97f,.85f),0xffd8ac,5);
            }
        }

        // Forest Valley. All coordinates follow the same local hall datum as
        // the waterfall, including the offset from the centre of the shell.
        const float Court=.85f, Rise=5.54f, Run=9.45f, Garden=18.1f, StairHalf=1.85f;
        static Vector3 Valley(float x,float y,float z)=>V(Jx+.62f+x,y,Vortex+z);

        void ForestValley(){
            int n=near?40:16;
            for(int i=0;i<n;i++){
                float a=2*Mathf.PI*i/n,b=2*Mathf.PI*(i+1)/n;
                Vector3 P(float angle,float r,float h)=>Valley(r*Mathf.Cos(angle),h,r*Mathf.Sin(angle));
                float r0=near?13.97f:10.86f;
                Quad(P(a,r0,Court),P(b,r0,Court),P(b,Garden+.2f,Court),P(a,Garden+.2f,Court),0xcac6b9,43);
                if(!near)continue;
                Quad(P(a,Garden-.2f,Court-.04f),P(b,Garden-.2f,Court-.04f),
                    P(b,57,Court-.04f),P(a,57,Court-.04f),0x987f66,43);
                // Brushed steel rails and a recessed light at the water's edge.
                var p=P(a,11.45f,Court);var q=P(b,11.45f,Court);
                Beam(p,p+Vector3.up*1.08f,.045f,Aluminium,41,3);
                Beam(p+Vector3.up*1.08f,q+Vector3.up*1.08f,.048f,Pearl,41,4);
                Trim(p,q,.49f,.048f,Aluminium,41);
                if(i%5==0)Trim(p,q,.12f,.04f,0xffcb87,5,128);
            }
            // The opaque shell hides these terraces from distant approaches.
            if(!near)return;
            for(int level=0;level<4;level++){
                for(int side=-1;side<=1;side+=2){
                    ValleySteps(level,side);
                    ValleyBank(level,side,0,12);
                    if(level==0)ValleyBank(level,side,1,12);
                    else{
                        ValleyBank(level,side,2,2);
                        ValleyBank(level,side,3,8);
                    }
                }
            }
            CanopyWalk();
        }

        void Trim(Vector3 a,Vector3 b,float h,float width,int col,int style,byte gain=255){
            var up=Vector3.up*h;
            Quad(a+up,b+up,b+up+Vector3.up*width,a+up+Vector3.up*width,col,style);
            if(gain!=255)Gain(m.V.Count-4,gain);
        }

        // Two broad trails climb through the east and west planted banks.
        // Each landing meets the paved path at the back of a planting bed.
        void ValleySteps(int level,int side){
            int count=31;
            float r=Garden+level*Run,y=Court+level*Rise;
            float x=Mathf.Sqrt(r*r-StairHalf*StairHalf);
            float end=Mathf.Sqrt((r+Run)*(r+Run)-StairHalf*StairHalf);
            Vector3 Step(float distance,float height,int edge)=>Valley(side*distance,height,edge*side*StairHalf);
            float stop=end-1.23f;
            for(int i=0;i<count;i++){
                float a=Mathf.Lerp(x,stop,i/(float)count),b=i==count-1?end:Mathf.Lerp(x,stop,(i+1f)/count);
                float h=y+Rise*i/count,t=y+Rise*(i+1)/count;
                Quad(Step(a,h,-1),Step(a,h,1),Step(a,t,1),Step(a,t,-1),0x897a65,43);
                Quad(Step(a,t,-1),Step(a,t,1),Step(b,t,1),Step(b,t,-1),i%3==0?0xc3b69d:0xb6af9f,43);
                if(i%5==1)Trim(Step(a-.006f,h,-1),Step(a-.006f,h,1),.08f,.028f,0xf7bc78,5,96);
            }
            for(int e=-1;e<=1;e+=2){
                var p=Step(x,y,e);var q=Step(stop,y+Rise,e);
                var high=Vector3.up*1.01f;
                Beam(p+high,q+high,.055f,Aluminium,41,4);
                Beam(q+high,Step(end,y+Rise,e)+high,.055f,Aluminium,41,4);
                for(int k=0;k<=4;k++){
                    var foot=Vector3.Lerp(p,q,k*.25f);
                    Beam(foot,foot+high,.042f,Core,41,3);
                }
                // Ferns spill over each return without narrowing the trail.
                var outward=Vector3.forward*(e*side);
                for(int k=0;k<4;k++){
                    var planter=Step(x+.84f+k*.98f,y+Rise+.41f,e)+outward*.91f;
                    Crown(planter,.88f,1.27f+((level+e+k+3)%4)*.27f,k*1.63f,0xbad883);
                    if(k==3)continue;
                    var top=planter-outward*.96f;
                    var endV=top-Vector3.up*(1.15f+.41f*((level+k)%3));
                    var offset=Vector3.right*.56f;
                    // The top of the canopy texture forms the trailing tip.
                    m.Face(World(top-offset),World(top+offset),World(endV+offset),World(endV-offset),0xa3cc85,14,1,1);
                }
                var inset=outward*.068f;
                int lamp=m.V.Count;
                Beam(p+high-inset,q+high-inset,.028f,0xffcc8c,5,3);
                Gain(lamp,97);
            }
        }

        // The train runs 16.5 m north of the fall. Keep the planted banks
        // below its slab or outside the full track and vehicle envelope.
        void ValleyBank(int level,int side,int sector,int count){
            float r=Garden+Run*level,y=Court+Rise*level,top=y+Rise;
            Vector3 At(float radius,float height,int j){
                float t=(float)j/count;
                float gap=Mathf.Asin(StairHalf/radius),half=Mathf.PI*.5f;
                float angle=sector==0?Mathf.Lerp(-half,-gap,t):
                    sector==1?Mathf.Lerp(gap,half,t):
                    sector==2?Mathf.Lerp(gap,Mathf.Asin(9.65f/radius),t):
                    Mathf.Lerp(Mathf.Asin(23.35f/radius),half,t);
                return Valley(side*radius*Mathf.Cos(angle),height,radius*Mathf.Sin(angle));
            }
            void Return(int end){
                var p=At(r,y,end);var q=At(r+Run,y,end);
                Trim(p,q,0,Rise-.48f,0x746755,31,36);
                Trim(p,q,Rise-.48f,.48f,0xb3a487,31,79);
                Trim(At(r+.23f,top,end),At(r+4.8f,top,end),0,.49f,0x806d54,43);
            }
            if(sector!=0)Return(0);
            if(sector==0 || sector==2)Return(count);
            for(int j=0;j<count;j++){
                int k=(37*j+23*level+sector*53+(side>0?11:7))%97;
                int a=side>0?j:j+1,b=side>0?j+1:j;
                var p=At(r,y,a);var q=At(r,y,b);
                var u=At(r,top,a);var v=At(r,top,b);
                var backA=At(r+Run,top,a);var backB=At(r+Run,top,b);
                bool shop=(j+level*2)%7<2 || sector==2;
                // Recessed shops beneath limestone garden fronts.
                Trim(p,q,0,.53f,0x7a7368,43);
                Trim(p,q,.53f,Rise-1.32f,shop?0x68807c:0x635e4e,shop?Gallery:31,shop?(byte)207:(byte)49);
                Trim(p,q,Rise-.79f,.79f,0xc6c7b9,31,69);
                Trim(At(r-.12f,y,a),At(r-.12f,y,b),Rise-.86f,.089f,0xffcc8b,5,131);
                if(shop){
                    var jamb=At(r-.06f,y,a);
                    Beam(jamb,jamb+Vector3.up*(Rise-.81f),.125f,0x575453,41,4);
                    Trim(At(r-.06f,y,a),At(r-.06f,y,b),3.42f,.113f,Core,41);
                }
                Quad(u,v,backB,backA,0xc0b39d,43);
                var sill=At(r+.23f,top,a);var next=At(r+.23f,top,b);
                float z=(sill.z+next.z)*.5f-Vortex;
                bool landing=level==3 && z>29 && Mathf.Abs(Mathf.Abs((sill.x+next.x)*.5f-Jx)-24.4f)<5.6f;
                if(!landing){
                    Trim(sill,next,0,.49f,0x806d54,43);
                    var l=At(r+4.8f,top+.49f,a);var h=At(r+4.8f,top+.49f,b);
                    Quad(sill+Vector3.up*.49f,next+Vector3.up*.49f,h,l,0x405535,31,33);
                    Trim(Y(h,top),Y(l,top),0,.49f,0x8c806a,43);
                    Trim(sill,next,1.05f,.074f,Aluminium,41);
                    Beam(sill,sill+Vector3.up*1.09f,.044f,Graphite,41,3);
                    var left=At(r+2.35f,top+.47f,a);var right=At(r+2.35f,top+.47f,b);
                    int groups=Mathf.Max(1,Mathf.CeilToInt((left-right).magnitude/4.15f));
                    for(int g=0;g<groups;g++){
                        int seed=(k+g*31)%97;
                        var root=Vector3.Lerp(left,right,(g+.34f+seed%5*.076f)/groups);
                        Grove(root,level,seed);
                    }
                }
                if(!shop && level==0){
                    var root=Vector3.Lerp(p,q,.52f);
                    root+=Vector3.Normalize(Valley(0,y,0)-root)*1.0f;
                    Grove(root,-1,k);
                }
            }
        }

        // Layer broadleaf crowns with fan palms, shorter understory and
        // overhanging shrubs. Keep both stair routes and the train clear.
        void Grove(Vector3 p,int level,int seed){
            float z=p.z-Vortex,margin=Mathf.Abs(z)-StairHalf-.12f;
            float train=Mathf.Abs(z-16.5f)-5.16f;
            float height=level<0?3.26f:level==3?5.1f:7.62f;
            height*=.77f+(seed%13)*.044f;
            if(level==0 && train<3.8f)height=Mathf.Min(height,2.55f);
            if(level==1 && z>24 && Mathf.Abs(p.x-Jx)<7)height=Mathf.Min(height,3.8f);
            if(level>0)margin=Mathf.Min(margin,train);
            if(margin<.58f)return;
            // Keep the pedestrian bridge, its two approaches and the
            // downward sightline through its inner rail free of crowns.
            if(level==2 && z>28 && Mathf.Abs(p.x-Jx)<31)height=Mathf.Min(height,3.22f);
            float half=Mathf.Min(.47f*height,Mathf.Min(margin,3.62f));
            height=Mathf.Min(height,half*2.56f);
            float angle=seed*.919f;
            int leaf=seed%4==0?0x93c594:seed%4==1?0xaeca79:seed%4==2?0x5eaa8e:0xd2d985;
            if(seed%8==0 && height>4.3f && half>1.82f){
                var head=p+Vector3.up*height*.77f;
                Beam(p,head,.14f,0x826445,43,5);
                for(int i=0;i<11;i++){
                    float a=angle+i*2.4f;
                    var dir=Polar(1,0,a);
                    var s=Polar(half*.075f,0,a+1.57f);
                    var mid=head+dir*(half*.52f)+Vector3.up*(.64f+.18f*(i%4));
                    var tip=head+dir*(half*.97f)+Vector3.up*(1.23f-.25f*i);
                    var bend=mid+dir*(half*.27f)+Vector3.up*(.11f-.093f*i);
                    int start=m.V.Count;
                    Tri(head,mid+s,mid-s,0x4a7a48,31);
                    Quad(mid-s,mid+s,bend+s*.64f,bend-s*.64f,i%2==0?0x42734b:0x668e3c,31);
                    Tri(bend-s*.64f,bend+s*.64f,tip,i%2==0?0x446a3f:0x67864b,31);
                    Gain(start,62);
                }
            }else{
                Crown(p,half,height,angle,leaf);
            }
            var foot=p+Vector3.Normalize(Valley(0,p.y,0)-p)*1.34f;
            float spread=Mathf.Min(margin,1.76f);
            if(level>=0 && Mathf.Abs(foot.z-Vortex)>StairHalf+spread && (level==0 || Mathf.Abs(foot.z-Vortex-16.5f)>5+spread))
                Crown(foot,spread,1.8f+(seed%5)*.17f,angle*.45f,0xb3d885);
        }

        void Crown(Vector3 p,float half,float height,float angle,int tint){
            for(int i=0;i<3;i++){
                var d=Polar(half,0,angle+i*Mathf.PI/3);
                var h=Vector3.up*height;
                m.Face(World(p-d),World(p+d),World(p+d+h),World(p-d+h),tint,14,1,1);
            }
        }

        // Approximately 50 m along the bowed centreline. The upper
        // promenade carries the two ends, clear of the rail guideway.
        void CanopyWalk(){
            const int n=16;
            float y=Court+Rise*4+.045f;
            Vector3 Edge(int i,float w){
                float t=(float)i/n;
                return Valley(-24.6f+49.2f*t,y,39.91f-3.84f*Mathf.Sin(t*Mathf.PI)+w);
            }
            for(int i=0;i<n;i++){
                var a=Edge(i,1.62f);var b=Edge(i+1,1.62f);var c=Edge(i+1,-1.62f);var d=Edge(i,-1.62f);
                Slab(a,b,c,d,.51f,0xdeddd7,41,false);
                if(i>=5 && i<11){
                    var up=Vector3.up*.014f;
                    Quad(Edge(i,1.08f)+up,Edge(i+1,1.08f)+up,Edge(i+1,-1.08f)+up,Edge(i,-1.08f)+up,Pane,16);
                }
                for(int s=-1;s<=1;s+=2){
                    var p=Edge(i,s*1.58f);var q=Edge(i+1,s*1.58f);
                    Beam(p,p+Vector3.up*1.19f,.044f,Aluminium,41,4);
                    Trim(p,q,1.11f,.085f,Frost,41);
                    Trim(p,q,.25f,.047f,0xffd5a6,5,130);
                }
            }
        }

        // Elevations follow the proportions of the old tower. OSM building
        // parts use an 81 m datum, with the adjacent apron about 3 m lower.
        void Tower(){
            int sides=near?36:14;
            Drum(sides,16.3f,15.1f,-1.12f,.86f,Deck,43,Tx,Tz);
            Drum(sides,11.56f,11.48f,.81f,2.77f,Core,43,Tx,Tz);
            Drum(sides,4.23f,3.6f,2.66f,53.8f,Pearl,43,Tx,Tz);
            Drum(sides,4.34f,11.23f,53.6f,56,Aluminium,41,Tx,Tz);
            int cab=m.V.Count;
            Drum(sides,11.13f,12.42f,56,63.9f,Graphite,Gallery,Tx,Tz);
            Gain(cab,64);
            Drum(sides,12.54f,13.2f,63.9f,65.49f,Frost,42,Tx,Tz);
            Drum(sides,13.2f,8.57f,65.49f,67.2f,Pearl,42,Tx,Tz);
            cab=m.V.Count;
            Drum(sides,8.68f,8.83f,67.13f,70.71f,Recess,Gallery,Tx,Tz);
            Gain(cab,92);
            Drum(sides,9.22f,9.18f,70.66f,71.84f,WhiteMetal,41,Tx,Tz);
            Drum(sides,6.38f,5.21f,71.82f,72.81f,Aluminium,41,Tx,Tz);
            Ball(Tx,74.79f,Tz,3.4f,3.23f,0xe2c996,39,near?10:4);
            if(!near)return;
            for(int k=0;k<3;k++){
                float y=56.26f+3.67f*k;
                Drum(sides,11.53f+k*.61f,11.59f+k*.61f,y,y+.42f,Pearl,42,Tx,Tz);
            }
            for(int i=0;i<24;i++){
                float a=i*2*Mathf.PI/24;
                var p=V(Tx,0,Tz);
                Beam(p+Polar(11.18f,56.18f,a),p+Polar(12.6f,64,a),.145f,Pearl,42,4);
                Beam(p+Polar(8.78f,67.09f,a),p+Polar(8.96f,70.94f,a),.096f,Frost,41,4);
                if(i%3==0)Beam(p+Polar(4.22f,2.75f,a),p+Polar(3.59f,53.71f,a),.116f,Aluminium,41,4);
                if(i%4==0)Post(p+Polar(6.47f,0,a),71.8f,73.11f,.074f,Core,41,4);
            }
        }
        // Section stations are paired west and east apron edges at a given
        // northing. The corner lounges follow the changes of direction of
        // the original C and D fingers and the asymmetric end bays.
        static readonly float[][] Wings={
            new float[]{-234.7f,-208.9f,-420.5f, -234.7f,-211.9f,-180, -234.7f,-197.9f,-123.5f},
            new float[]{161.9f,186.8f,-413.6f, 156.4f,182.3f,-182.9f, 150.4f,184.1f,-123.5f},
            new float[]{-231.5f,-187.9f,-46, -231.7f,-186.6f,12, -228.7f,-186.1f,40,
                -229.1f,-185.9f,118.8f, -229.2f,-179.1f,121, -229.3f,-180.8f,178,
                -235.3f,-181.8f,189.6f, -241.6f,-187.1f,202.4f, -248.1f,-201,215.1f},
            new float[]{129.2f,177,-46, 128.6f,172.2f,-34.9f, 128.9f,171.9f,103.2f,
                129.6f,173.4f,183.5f,132.5f,180.1f,194.7f,139.7f,185.2f,203.8f,142.1f,192.5f,216.2f},
            new float[]{-248.1f,-201,215.1f,-263.3f,-210.4f,235,-303.2f,-262.4f,305,
                -329.1f,-280.6f,343,-316.7f,-284.8f,356.4f,-302.2f,-289.5f,365.8f},
            new float[]{142.1f,192.5f,216.2f,150.8f,202.2f,231.6f,192.8f,241.9f,303,
                216.2f,265.9f,345.2f,222.6f,260.9f,359.4f,232.6f,239.5f,370.3f}
        };
        void Piers(){
            for(int k=0;k<Wings.Length;k++){
                var w=Wings[k];
                bool tail=k<2;
                float h=tail?16.16f:18.28f;
                for(int i=3;i<w.Length;i+=3){
                    var a=V(w[i-3],h,w[i-1]);var b=V(w[i-2],h,w[i-1]);
                    var c=V(w[i+1],h,w[i+2]);var d=V(w[i],h,w[i+2]);
                    Quad(d,c,b,a,tail?0x778364:0xb4bdad,43);
                    Bays(a,d,tail,0);
                    Bays(c,b,tail,0);
                    if(i==3 && k<2)Bays(b,a,true,0);
                    if(i==w.Length-3 && k>=4)Bays(d,c,false,0);
                    if(!near)continue;
                    var ll=Vector3.Lerp(a,b,.16f);var lr=Vector3.Lerp(a,b,.84f);
                    var ul=Vector3.Lerp(d,c,.16f);var ur=Vector3.Lerp(d,c,.84f);
                    float dz=d.z-a.z;
                    if(!tail){
                        float y=h+1.31f;
                        Quad(Y(ul,y),Y(ur,y),Y(lr,y),Y(ll,y),Frost,40);
                        Quad(ll,ul,Y(ul,y),Y(ll,y),Rib,40);
                        Quad(ur,lr,Y(lr,y),Y(ur,y),Rib,40);
                        if(i==3)Quad(lr,ll,Y(ll,y),Y(lr,y),Rib,40);
                        if(i==w.Length-3)Quad(ul,ur,Y(ur,y),Y(ul,y),Rib,40);
                    }
                    if(dz>45 && !tail){
                        var p=(a+b)*.5f;var q=(d+c)*.5f;
                        int count=Mathf.RoundToInt(dz/35);
                        for(int j=0;j<count;j++){
                            var m=Vector3.Lerp(p,q,(j+.5f)/count);
                            Plant(m.x-1.9f,h+(tail?0:1.31f),m.z,tail?9.6f:7.5f,13.67f);
                        }
                    }
                }
            }
            // Elevated service galleries on the long return piers. Stagger
            // roof plant and solar banks with each expansion joint.
            RoofGallery(-222,-295,112,20.5f);
            RoofGallery(173,-313,97,21.2f);
        }
        void RoofGallery(float x,float z,float len,float width){
            var a=V(x,21.06f,z-len*.5f);var b=V(x,21.06f,z+len*.5f);
            Span(a,b,width,5.26f,Wall,43);
            Span(a+Vector3.up*.38f,b+Vector3.up*.38f,width+1.01f,.49f,Frost,41);
            if(!near)return;
            for(int s=-1;s<=1;s+=2){
                var p=a+Vector3.right*s*(width*.5f+.05f);
                var q=b+Vector3.right*s*(width*.5f+.05f);
                Face(Y(p,17.55f),Y(q,17.55f),Y(q,19.76f),Y(p,19.76f),Pane,Gallery,s>0);
                for(int i=0;i<=12;i++){
                    var pt=Vector3.Lerp(p,q,i/12f);
                    Post(pt,-1.06f,21.43f,.39f,Wall,43,4);
                }
                Span(p+Vector3.up*1.21f,q+Vector3.up*1.21f,.31f,1.28f,Core,41);
            }
            for(int k=-1;k<=1;k++)Plant(x+2.4f,21.44f,z+k*len*.311f,10.41f,21.88f);
            for(int i=0;i<16;i++){
                float t=z-len*.455f+len*.059f*i;
                var sw=V(x-8.96f,21.74f,t);var se=V(x-4.2f,21.74f,t);
                var north=V(0,.37f,4.6f);
                Quad(sw+north,se+north,se,sw,0x304957,18);
                Quad(sw,se,se+north,sw+north,Core,41);
            }
        }
        void Plant(float x,float h,float z,float width,float length){
            Box(width,length,h-.26f,h+.93f,Core,40,x,z);
            for(int j=0;j<3;j++){
                float t=z+(j-1)*length*.302f;
                Box(width*.93f,length*.241f,h+.92f,h+1.25f,Aluminium,41,x,t);
                for(int k=-1;k<=1;k+=2)Drum(8,1.05f,.99f,h+1.24f,h+1.48f,Recess,41,x+k*width*.239f,t);
            }
        }
        // Pier wall from apron level to the stepped roof. Slab edges project
        // past the glazing. Service doors recede below the boarding gallery.
        void Bays(Vector3 a,Vector3 b,bool low,int hall){
            var dir=(b-a).normalized;var front=Vector3.Cross(dir,Vector3.up);
            var up=Vector3.up;
            float h=a.y,y=low?4.9f:5.7f;
            int bays=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/(low?13.1f:11.5f)));
            int floors=hall==2?3:2;
            // Each structural bay has three physical uprights, centred on
            // alternate 2.1 m shader divisions. Two pane rows per floor align
            // the drawn transoms with the projecting slab edges at both LODs.
            m.Face(World(Y(a,y)),World(Y(b,y)),World(b),World(a),hall==1?Sea:Pane,
                PassengerHall,12.6f*bays,6.8f*floors*(h-y)/(h-y-.11f));
            if(!near){
                Quad(Y(a,-1.12f),Y(b,-1.12f),Y(b,y),Y(a,y),Core,43);
                Quad(a+front*.3f-up*1.95f,b+front*.3f-up*1.95f,b+front*.3f,a+front*.3f,Frost,41);
                return;
            }
            var p=Y(a,y);var q=Y(b,y);
            var back=front*2.43f;
            Quad(Y(p-back,-1.19f),Y(q-back,-1.19f),q-back,p-back,Recess,43);
            Quad(p-back,q-back,q,p,Core,43);
            for(int level=0;level<=floors;level++){
                float f=y+(h-y-.11f)*level/floors;
                float reach=level==floors?1.28f:.77f;
                var c=Y(a,f)+front*reach;var d=Y(b,f)+front*reach;
                float thick=level==floors?1.39f:level==0?.85f:low?1.71f:1.18f;
                Quad(c-up*thick,d-up*thick,d,c,level==floors?Pearl:Wall,43);
                Quad(c,d,d-front*reach,c-front*reach,Frost,41);
                if(level==floors)continue;
                var u=c-up*thick;var v=d-up*thick;
                Quad(u-front*reach,v-front*reach,v,u,Core,43);
            }
            for(int k=0;k<bays;k++){
                var m=Vector3.Lerp(a,b,(k+.5f)/bays);
                var leg=m+front*.25f;
                if(k%2==0 || low)Post(leg,-1.1f,h-.32f,.45f,Wall,43,4);
                for(int l=-1;l<=1;l++){
                    var n=m+dir*(l*(b-a).magnitude/(3*bays))+front*.136f;
                    var r=dir*(l==0?.21f:.11f);
                    Quad(Y(n-r,y),Y(n+r,y),n+r,n-r,Aluminium,41);
                }
                if(k%3==1){
                    var high=Y(m-back+front*.065f,y-.45f);
                    float w=Mathf.Min(2.32f,.33f*(b-a).magnitude/bays);
                    var u=high-dir*w;var v=high+dir*w;
                    Quad(Y(u,.1f),Y(v,.1f),v,u,Core,40);
                }
            }
        }
        void Hall(float x0,float x1,float z0,float z1,float h,int kind,int col){
            var a=V(x0,h,z1);var b=V(x1,h,z1);var c=V(x1,h,z0);var d=V(x0,h,z0);
            Quad(a,b,c,d,col,43);
            Bays(a,b,false,kind);Bays(b,c,false,kind);Bays(c,d,false,kind);Bays(d,a,false,kind);
        }
        void MainHall(){
            Hall(-234.5f,184.1f,-124.1f,-45.3f,22.24f,2,0xb3bcb3);
            Hall(-137.5f,82.7f,-185.8f,-122.3f,20.6f,1,0xabb6b3);
            Hall(-134.6f,79,-45.7f,-35.12f,19.08f,1,Pearl);
            // Terrace with open edges and a garden-facing viewing gallery.
            Span(V(-135.7f,19.56f,-39.4f),V(80.4f,19.56f,-39.4f),13.6f,.62f,Pearl,42);
            Span(V(-137,6.09f,-39),V(79.8f,6.09f,-39),14.6f,.65f,Deck,43);
            // Two barrel lights over check-in, partly screened with louvers.
            Lantern(-128.4f,73.5f,-117.55f,15.26f,22.67f,11.41f);
            Lantern(-120.2f,65.6f,-88.34f,8.72f,22.34f,3.74f);
            // Lower arrivals edge extends beneath the two independent drives.
            Hall(-136.2f,81.1f,-193.34f,-184.7f,14.21f,1,Aluminium);
            Span(V(-121.66f,4.71f,-216.54f),V(68.57f,4.71f,-216.54f),53.12f, .49f,Aluminium,41);
            // Keep the foot of the curtain wall solid below the arrivals doors.
            var sill=Rect(178.78f,48.86f,.22f,-26.54f,-216.54f);
            Loft(Rect(178.78f,48.86f,-1.22f,-26.54f,-216.54f),sill,Core,43,false);
            Loft(sill,Rect(178.78f,48.86f,4.26f,-26.54f,-216.54f),Sea,PassengerHall);
            if(near){
                // Arrival glazing sits behind a real colonnade and an
                // accessible transverse gallery leading into Jewel.
                for(int i=0;i<23;i++){
                    var p=V(-117.13f+8.26f*i,0,-242.31f);
                    Post(p,-1.16f,4.43f,.27f,Frost,41,6);
                    Beam(Y(p,2.99f),Y(p+Vector3.right*2.75f,4.36f),.18f,Pearl,42);
                }
                for(int k=0;k<4;k++){
                    var a=V(-130,4.69f,-198-k*11.7f);
                    Span(a,a+Vector3.right*207,1.04f,.63f,Core,43);
                }
            }
            // The 204 m roadside canopy. Keep the departure lane free of
            // columns by cantilevering over it from the arrivals frontage.
            int n=near?19:5;
            for(int i=0;i<n;i++){
                float a=-129+204f*i/n,b=-129+204f*(i+1)/n;
                Slab(V(a,17.16f,-186.9f),V(b,17.16f,-186.9f),V(b,16.43f,-220.8f),V(a,16.43f,-220.8f),
                    .62f,near && (i==4 || i==14)?Cloud:Frost,near && (i==4 || i==14)?RoofGlass:42,false);
                if(!near)continue;
                Span(V(a,17.26f,-187.1f),V(a,16.53f,-220.54f),.42f,.98f,Pearl,41);
                var foot=V(a+.3f,0,-192.2f);
                Post(foot,4.16f,16.85f,.43f,Aluminium,41,6);
                Beam(Y(foot,11.1f),V(foot.x,16.19f,-203.1f),.25f,Pearl,42,5);
            }
            if(!near)return;
            // Compact air handling plant, landscaped terraces, louvers and
            // service housings leave the main lantern unobstructed.
            for(int i=0;i<=17;i++){
                float x=-129.6f+i*12;
                var a=V(x,23.04f,-67.1f);
                Span(a,a+Vector3.forward*13.9f,.57f,.98f,Aluminium,41);
                if(i==17)continue;
                for(int j=0;j<3;j++){
                    var p=a+V(.58f,.18f,j*4.38f);
                    var u=V(0,.24f,3.67f);var v=Vector3.right*10.85f;
                    Quad(p+u,p+u+v,p+v,p,0x365766,18);
                }
            }
            foreach(float x in new[]{-198f,143f}){
                Box(40,55,22.2f,23.4f,Leaf,43,x,-81);
                Plant(x-6,23.4f,-82,10,25);
                Plant(x+7,23.4f,-82,10,25);
            }
            for(int i=0;i<7;i++){
                float x=-105+i*26;
                Plant(x,20.6f,-150.8f,12,15);
                Box(22.9f,12.6f,22.2f,23.12f,0x94a376,43,x,-63.5f);
            }
            for(int i=0;i<6;i++){
                float x=-119.2f+i*36.8f;
                var a=V(x,17.66f,-34.86f);
                Beam(a-Vector3.up*4.4f,a+V(0,.2f,2.04f),.197f,Pearl,42);
                Drum(10,3.69f,3.95f,17.83f,18.19f,Aluminium,41,x,-31.98f);
            }
        }
        void Lantern(float x0,float x1,float z,float r,float baseY,float rise){
            int count=near?16:6;
            for(int i=0;i<count;i++){
                float s=i*Mathf.PI/count,t=(i+1)*Mathf.PI/count;
                var a=V(x0,baseY+rise*Mathf.Sin(s),z+r*Mathf.Cos(s));
                var b=V(x1,a.y,a.z);var d=V(x0,baseY+rise*Mathf.Sin(t),z+r*Mathf.Cos(t));var c=V(x1,d.y,d.z);
                int tone=i<count*.38f?Frost:i>count*.8f?Aluminium:0x9eb6ba;
                Quad(a,b,c,d,tone,RoofGlass);
                Gain(m.V.Count-4,(byte)(i<count*.38f || i>count*.8f?38:135));
                var u=V(x0,baseY-.53f,z);var v=V(x1,baseY-.53f,z);
                Opening(u,a,d,Pane,155);Opening(v,c,b,Pane,155);
                if(!near)continue;
                int spans=r>10?22:12;
                for(int j=0;j<=spans;j++){
                    var p=Vector3.Lerp(a,b,(float)j/spans);
                    var q=Vector3.Lerp(d,c,(float)j/spans);
                    Beam(p,q,j%5==0?.26f:.135f,j%5==0?Pearl:Rib,41,4);
                }
            }
        }

        // OSM departure and arrival crescents, terminal links 685613810
        // and 685613814 and the three principal Skytrain alignments.
        static readonly float[] Departure={-55,-452,-86,-425,-116,-407,-129,-395,-143,-374,-147,-353,-146,-286,-147,-252,-146,-222,-143,-214,-137,-208,-128,-205,61,-204,75,-204,83,-207,91,-215,93,-222,94,-251,94,-343,91,-364,75,-392,49,-415,31,-430,4,-454,-12,-464,-25,-467,-41,-462,-55,-452};
        static readonly float[] Arrival={-140,-242,-137,-234,-131,-224,-124,-223,-92,-223,58,-222,70,-223,82,-229,86,-235,88,-244};
        static readonly float[] T2={47,-352,69,-356.1f,102.4f,-378,54.2f,-455,56,-569.5f,77.4f,-569.5f};
        static readonly float[] T3={-103,-352,-128.5f,-358.4f,-173,-388,-170,-618.3f,-180.1f,-618.3f};
        static readonly float[] Train={-193,-570,-195,-348,-193,-340,-187,-326,-177,-317,-171,-314,-154,-310,-128,-309,-104,-308,45,-308,75,-310,109,-311,123,-318,134,-331,140,-355,140,-659};
        static readonly float[] LineC={-201,-585,-199,-414,-200,-178,-202,-144};
        static readonly float[] LineD={151,-607,149,-180,154,-147};
        static float RoadLevel(int mode,float z){
            if(mode==0)return 8.08f*Mathf.Clamp01((z+353)/101)+.11f;
            if(mode==1)return 7.84f+.31f*Mathf.Clamp01((-z-222)/18);
            return mode==2?10.8f:11.7f;
        }
        static Vector3 Point(float[] path,int i,int mode)=>V(path[i],RoadLevel(mode,path[i+1]),path[i+1]);
        static Vector3 Side(Vector3 a,Vector3 b){
            var d=b-a;d.y=0;return Vector3.Cross(d.normalized,Vector3.up);
        }
        static Vector3 Miter(float[] path,int i,int mode){
            var p=Point(path,i,mode);
            if(i==0)return Side(p,Point(path,2,mode));
            if(i==path.Length-2)return Side(Point(path,i-2,mode),p);
            var n=Side(Point(path,i-2,mode),p);var q=Side(p,Point(path,i+2,mode));
            return (n+q)/Mathf.Max(.8f,1+Vector3.Dot(n,q));
        }
        const float DepartureHalf=6.72f,ArrivalHalf=5.61f;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            void Lane(float[] path,int mode,float half){
                for(int i=2;i<path.Length;i+=2){
                    var a=Point(path,i-2,mode);var b=Point(path,i,mode);
                    if(a.y<=.11f && b.y<=.11f)continue;
                    var p=Miter(path,i-2,mode)*half;var q=Miter(path,i,mode)*half;
                    deck.Quad(Rotate(a+p,Axis),Rotate(b+q,Axis),Rotate(b-q,Axis),Rotate(a-p,Axis));
                }
            }
            Lane(Departure,0,DepartureHalf);Lane(Arrival,1,ArrivalHalf);
            return deck.Build(origin,RoadFloor.Levels.First);
        }
        void Connections(){
            Route(Departure,0,DepartureHalf);
            Route(Arrival,1,ArrivalHalf);
            Route(T2,2,3.16f);Route(T3,2,3.16f);
            Route(Train,3,4.3f);Route(LineC,3,3.14f);Route(LineD,3,3.14f);
            Station(-202.6f,-151.5f,56,16.3f);
            Station(149.8f,-141.4f,40,18.3f);
            Station(-193,-595,49,29);
            Station(143.7f,-628.3f,56,28);
        }
        void Station(float x,float z,float length,float width){
            var a=V(x,16.63f,z-length*.5f);var b=V(x,16.63f,z+length*.5f);
            Span(a,b,width,5.42f,Pane,Gallery);
            Span(a+Vector3.up*.64f,b+Vector3.up*.64f,width+1.35f,.69f,Pearl,42);
            for(int i=0;i<3;i++){
                var p=Vector3.Lerp(a,b,.16f+.34f*i);
                Post(p,-1.17f,11.66f,1.23f,Deck,43,near?6:4);
                if(!near)continue;
                for(int s=-1;s<=1;s+=2){
                    var q=p+Vector3.right*s*(width*.5f+.12f);
                    Post(q,11.13f,16.73f,.176f,Frost,41,4);
                    Beam(Y(p,7.27f),Y(q,11.43f),.48f,Aluminium,41);
                }
            }
        }
        void Route(float[] path,int mode,float w){
            bool drive=mode<2,cover=mode==2;
            int sides=near?8:4;
            for(int i=2;i<path.Length;i+=2){
                var a=Point(path,i-2,mode);var b=Point(path,i,mode);
                var na=Miter(path,i-2,mode);var nb=Miter(path,i,mode);
                float thick=drive?.88f:1.13f;
                Slab(a+na*w,b+nb*w,b-nb*w,a-na*w,thick,drive?Asphalt:Aluminium,drive?43:41,false);
                float length=(b-a).magnitude;
                if(cover){
                    for(int j=0;j<sides;j++){
                        float l=Mathf.PI*j/sides,r=Mathf.PI*(j+1)/sides;
                        var p=na*(w*Mathf.Cos(l))+Vector3.up*(w*Mathf.Sin(l)+1.69f);
                        var q=na*(w*Mathf.Cos(r))+Vector3.up*(w*Mathf.Sin(r)+1.69f);
                        var u=nb*(w*Mathf.Cos(l))+Vector3.up*(w*Mathf.Sin(l)+1.69f);
                        var v=nb*(w*Mathf.Cos(r))+Vector3.up*(w*Mathf.Sin(r)+1.69f);
                        Quad(a+p,b+u,b+v,a+q,j==0||j==sides-1?Sea:Cool,RoofGlass);
                        Gain(m.V.Count-4,74);
                        if(!near)continue;
                        int steps=Mathf.Max(1,Mathf.RoundToInt(length/6));
                        for(int k=0;k<steps;k++){
                            float t=(float)k/steps;
                            var start=Vector3.Lerp(a+p,b+u,t);
                            var end=Vector3.Lerp(a+q,b+v,t);
                            var shift=(b-a).normalized*.184f;
                            Quad(start+Vector3.up*.06f,start+shift+Vector3.up*.06f,end+shift+Vector3.up*.06f,end+Vector3.up*.06f,Frost,41);
                        }
                    }
                }
                bool merge=drive && (mode==1 && (i==2 || i==path.Length-2) || mode==0 && ((a.z> -255 && a.z< -220)||(b.z> -255 && b.z< -220)));
                if((near || cover) && !merge && (!drive || a.y>.6f || b.y>.6f)){
                    for(int s=-1;s<=1;s+=2){
                        var p=a+na*(s*w);var q=b+nb*(s*w);
                        var lip=Vector3.up*(drive?.64f:cover?1.71f:.83f);
                        Face(p-Vector3.up*thick,q-Vector3.up*thick,q+lip,p+lip,cover?Sea:Frost,cover?Gallery:43,s<0);
                        if(!near)continue;
                        var edge=Vector3.up*.14f;
                        var inset=drive?.24f:cover?.17f:.47f;
                        Face(p+lip,q+lip,q+lip-nb*(s*inset),p+lip-na*(s*inset),Pearl,41,s<0);
                        Face(p+lip-edge-na*(s*inset),q+lip-edge-nb*(s*inset),q+lip-nb*(s*inset),p+lip-na*(s*inset),Core,41,s>0);
                        if(drive){
                            var u=a+Vector3.up*.048f;var v=b+Vector3.up*.048f;
                            Face(u+na*s*(w-.53f),v+nb*s*(w-.53f),v+nb*s*(w-.71f),u+na*s*(w-.71f),
                                s==1?0xe0ba64:Pearl,42,s<0);
                        }else if(!cover){
                            var u=a+na*(s*w*.52f);var v=b+nb*(s*w*.52f);
                            Span(u+edge,v+edge,.44f,.16f,Core,41,false);
                        }
                    }
                }
                if(!near && drive && length<33)continue;
                int bays=Mathf.Max(1,Mathf.CeilToInt(length/(near?29:62)));
                if(length<13)continue;
                for(int j=0;j<bays;j++){
                    float f=(j+.5f)/bays;
                    var p=Vector3.Lerp(a,b,f);
                    if(mode==3 && (Strip(p.x,p.z,Departure,8.1f)||Strip(p.x,p.z,Arrival,7.1f)))continue;
                    if(mode==2 && (Strip(p.x,p.z,Departure,8.7f)||Strip(p.x,p.z,Arrival,7.2f)))continue;
                    if(p.y<2.21f || (Math.Abs(p.x-Jx)<110 && Math.Abs(p.z-Jz)<61))continue;
                    if(cover && (Math.Abs(p.z+389)<17 || Math.Abs(p.z+380)<15))continue;
                    if(mode==3 && p.z< -294 && p.z> -321 && p.x> -174 && p.x<120)continue;
                    var n=Vector3.Lerp(na,nb,f).normalized;
                    Post(p,-1,p.y-thick+.11f,drive?.81f:.68f,Deck,43,near?6:4);
                    if(near && (cover || drive)){
                        var knee=p-Vector3.up*Mathf.Min(p.y*.65f,4.12f);
                        Beam(knee,p+n*(w*.8f)-Vector3.up*(thick-.15f),.32f,Pearl,42,5);
                        Beam(knee,p-n*(w*.8f)-Vector3.up*(thick-.15f),.32f,Pearl,42,5);
                    }
                }
            }
        }

        // Jet bridges follow the original apron pivots, including the short
        // angled extensions at D gates. The separate arrival and departure
        // crescents leave the service road beneath each boarding gallery free.
        void Board(float[] path){
            for(int k=2;k<path.Length;k+=2){
                bool last=k==path.Length-2;
                var a=V(path[k-2],10.12f,path[k-1]);
                var b=V(path[k],last?8.94f:10.12f,path[k+1]);
                var axis=b-a;axis.y=0;axis.Normalize();
                var n=Vector3.Cross(axis,Vector3.up);
                float w=last?3.62f:4.21f;
                Span(a,b,w,3.28f,Aluminium,40);
                if(near){
                    Span(a+Vector3.up*.19f,b+Vector3.up*.19f,w+.24f,.24f,Pearl,42);
                    Span(a-Vector3.up*2.93f,b-Vector3.up*2.93f,w+.21f,.45f,Core,41);
                    for(int s=-1;s<=1;s+=2){
                        var p=a+n*(s*(w*.5f+.06f));var q=b+n*(s*(w*.5f+.06f));
                        Face(p-Vector3.up*2.24f,q-Vector3.up*2.24f,q-Vector3.up*.82f,p-Vector3.up*.82f,Pane,Gallery,s<0);
                        for(int j=1;j<=4;j++){
                            var r=Vector3.Lerp(p,q,j*.2f);
                            Beam(r,r-Vector3.up*3.03f,.079f,Pearl,42,4);
                        }
                    }
                }
                if(!last){
                    Post(b,-1.17f,7.15f,.63f);
                    if(near)Drum(8,2.46f,2.46f,6.68f,10.51f,Pearl,41,b.x,b.z);
                    continue;
                }
                var foot=b-axis*1.11f;
                Post(foot,near?.68f:-.21f,5.93f,.61f,Core,41,near?6:4);
                if(!near)continue;
                var nose=b+axis*1.81f;
                float a0=Mathf.Atan2(axis.z,axis.x);
                Box(3.03f,4.08f,5.61f,9.23f,Pearl,40,b.x,b.z,a0);
                Box(1.04f,3.84f,5.62f,8.83f,Graphite,40,nose.x,nose.z,a0);
                Span(b+axis*1.45f-Vector3.up*.54f,b-axis*1.51f-Vector3.up*.54f,4.18f,1.38f,Sea,Gallery);
                var axle=Y(foot,.61f);
                Beam(axle-n*1.46f,axle+n*1.46f,.32f,Core,41);
                for(int s=-1;s<=1;s+=2){
                    var p=axle+n*(s*1.26f);
                    Beam(p-n*.25f,p+n*.25f,.62f,Graphite,42,8);
                    Beam(p,Y(foot,5.69f),.156f,Frost,41);
                }
            }
        }

        // OSM IDs identify both the aeroway ways and the matching covered
        // footways on the east finger. Roots are extended into their halls.
        static readonly float[][] Arms={
            new float[]{-232.7f,-303.5f,-259.5f,-303.8f}, // 173011337
            new float[]{-232.7f,-153.0f,-260.2f,-150.8f}, // 173011338
            new float[]{-232.6f,-381.2f,-267.0f,-373.2f}, // 173011339
            new float[]{-232.8f,-230.2f,-248.9f,-227.1f,-261.0f,-227.2f}, // 173011341
            new float[]{133.8f,87.0f,107.5f,86.0f}, // 173016029
            new float[]{-232.6f,-74.6f,-261.4f,-74.3f}, // 173016030
            new float[]{170.2f,125.2f,201.7f,126.1f,201.1f,138.0f}, // 173016032
            new float[]{-326.1f,342.1f,-360.0f,323.5f}, // 173016033
            new float[]{181.8f,-259.8f,212.9f,-259.4f}, // 173016034
            new float[]{-189.7f,-31.2f,-158.0f,-30.7f}, // 173016038
            new float[]{-227.0f,85.7f,-252.4f,86.0f}, // 173016040
            new float[]{241.2f,306.0f,280.8f,283.8f}, // 173016041
            new float[]{-219.4f,213.2f,-185.0f,218.6f,-177.0f,222.8f}, // 173016043
            new float[]{-273.1f,322.3f,-245.4f,338.1f}, // 173016046
            new float[]{229.1f,363.4f,203.7f,378.8f}, // 173016049
            new float[]{182.0f,-107.0f,211.6f,-106.6f}, // 173016053
            new float[]{-283.5f,274.4f,-318.4f,255.0f}, // 173016054
            new float[]{169.7f,259.7f,150.1f,271.0f}, // 173016060
            new float[]{-232.6f,261.8f,-207.3f,276.9f}, // 173016061
            new float[]{131.5f,166.6f,105.2f,165.8f}, // 173016071
            new float[]{170.1f,49.7f,200.1f,49.9f,212.5f,63.4f}, // 173016072
            new float[]{183.2f,-336.1f,203.1f,-335.7f,203.3f,-348.1f}, // 173016077
            new float[]{199.3f,310.7f,179.4f,322.8f}, // 173016081
            new float[]{-188.1f,45.1f,-158.6f,45.5f}, // 173016085
            new float[]{130.6f,9.2f,108.6f,9.1f}, // 173016090
            new float[]{-229.7f,9.5f,-252.8f,10.0f}, // 173016092
            new float[]{201.3f,234.2f,239.5f,212.6f}, // 173016093
            new float[]{135.4f,195.3f,112.1f,210.1f}, // 173016102
            new float[]{170.1f,-24.6f,193.5f,-25.4f,196.9f,-37.0f}, // 173016103
            new float[]{-227.3f,166.7f,-270.7f,167.0f}, // 173016105
            new float[]{184.5f,-412.1f,213.3f,-411.8f}, // 173016106
            new float[]{-184.2f,121.4f,-159.4f,122.0f}, // 173016110
            new float[]{-316.6f,353.7f,-349.3f,378.2f,-364.5f,384.5f}, // 173016111
            new float[]{261.9f,342.2f,284.4f,330.6f,310.5f,330.7f}, // 173016123
            new float[]{-182.3f,161.9f,-162.2f,162.1f,-144.9f,172.4f}, // 173016124
            new float[]{180.4f,-178.2f,203.0f,-178.3f,203.1f,-191.1f}, // 173016125
        };
    }
}
