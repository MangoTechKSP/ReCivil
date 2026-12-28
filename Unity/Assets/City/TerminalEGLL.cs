using System;
using UnityEngine;

namespace ReCivil {
    // Heathrow T5. Coordinates in metres from OSM relation 334919's first
    // component. T5A is west of T5B and T5C. Each has its own apron access.
    // Adapted geometry © OpenStreetMap contributors, ODbL. See docs/heathrow.md.
    public sealed class TerminalEGLL : Form {
        public const double Lat=51.4716953,Lon=-.4877135;
        readonly bool near;
        const int Pearl=0xe2e4df, Alloy=0xbdc9cc, Shadow=0x374653, Web=0x6f8189,
            Pane=0x436779, Sky=0x7398a5, PaleGlass=0x81adb1, Apron=0x9c9e99,
            Core=0x7a8283, Joint=0x27343b, Roof=0xd0d2ca, Gasket=0x33474d;
        const float West=-16.48f;
        static readonly float[] Links={-138,-65.7f,-27.7f,6.6f,114.8f,148.8f};
        static readonly int[] Wayfinding={0xa6364c,0xc65b26,0x9c7523,0x237399,0x3a8165,0x79628b};
        static readonly float[] Ramps={-73,-43.6f,56.7f,86.7f};
        TerminalEGLL(Batch b,Vector3 origin,float radians,bool detail):base(b,origin,radians){near=detail;}

        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var t=new TerminalEGLL(target,origin,radians,detail);
            t.Vault(West,-10,396,87.2f,82,22,0);
            t.Vault(444.95f,-90.2f,432.4f,32.5f,27.9f,24,1);
            t.Vault(805.15f,-78.65f,345.2f,26.2f,21.6f,19,2);
            t.Interchange();
            foreach(var path in Airbridges)t.Link(path);
        }
        public static bool Covers(float east,float north){
            if(east< -220 || east>871 || north< -338 || north>270)return false;
            if((east>122 && east<384) || (east>510 && east<739))return false;
            if(Math.Abs(east-West+.0064f*(north+10))<88 && Math.Abs(north+10)<199)return true;
            if(Math.Abs(east-444.95f+.0064f*(north+90.2f))<33.5f && Math.Abs(north+90.2f)<217.3f)return true;
            if(Math.Abs(east-805.15f+.0064f*(north+78.65f))<27 && Math.Abs(north+78.65f)<173.5f)return true;
            if(east>=-196 && east<=-124 && north>=-181 && north<=189)return true;
            if(east>=-128 && east<=-97)
                foreach(float z in Links)if(Math.Abs(north-z)<9.5f)return true;
            if(east<=-193)foreach(float z in Ramps)if(Math.Abs(north-z)<12 && east>=-218)return true;
            foreach(var path in Airbridges){
                int last=path.Length-2;
                if(Math.Abs(east-path[last])<6.6f && Math.Abs(north-path[last+1])<6.6f)return true;
                for(int k=0;k<last;k+=2){
                    float x=path[k],z=path[k+1],u=path[k+2]-x,v=path[k+3]-z;
                    float t=Mathf.Clamp01(((east-x)*u+(north-z)*v)/(u*u+v*v));
                    float dx=east-x-t*u,dz=north-z-t*v;
                    if(dx*dx+dz*dz<10)return true;
                }
            }
            return false;
        }

        // The principal building axes are turned slightly west of true north.
        float cx,cz,half,wall,length;
        int hall;
        Vector3 At(float x,float y,float z)=>V(cx+x-.0064f*z,y,cz+z+.0064f*x);
        float Top(float x){
            float t=Mathf.Min(1,Mathf.Abs(x)/half);
            float crown=.5f+.5f*Mathf.Cos(Mathf.PI*t);
            return hall==0?28.8f+12.1f*crown:hall==1?17.85f+5.75f*crown:16.5f+5.35f*crown;
        }
        void Skin(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,int style,bool reverse){
            if(reverse)Quad(d,c,b,a,color,style);else Quad(a,b,c,d,color,style);
        }
        // Thin closed panels for the overhanging slab edges, sills and decks.
        void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float thickness,int tone,int style){
            var drop=Vector3.up*thickness;
            Quad(a,b,c,d,tone,style);
            Quad(d-drop,c-drop,b-drop,a-drop,Web,style);
            Quad(a-drop,b-drop,b,a,tone,style);Quad(b-drop,c-drop,c,b,tone,style);
            Quad(c-drop,d-drop,d,c,tone,style);Quad(d-drop,a-drop,a,d,tone,style);
        }
        void Deck(float x0,float x1,float z0,float z1,float y,float thick,int tone,int style){
            Panel(V(x0,y,z1),V(x1,y,z1),V(x1,y,z0),V(x0,y,z0),thick,tone,style);
        }
        void Curb(Vector3 a,Vector3 b,float width,float height,int tone,int style){
            var along=b-a;along.y=0;
            var side=Vector3.Cross(along.normalized,Vector3.up)*(.5f*width);
            Panel(a+side,b+side,b-side,a-side,height,tone,style);
        }
        void Column(Vector3 p,float bottom,float top,float r,int tone,int style,int sides=6){
            Beam(Y(p,bottom),Y(p,top),r,tone,style,sides);
        }
        static Vector3 Y(Vector3 p,float y){p.y=y;return p;}

        // Arup's 156 m tied span crosses the short axis. The wings reach
        // past the steel supports. Rooflight monitors run on the curved
        // surface between the 18 m-frame lines, with a raised glazed lip.
        void Vault(float x,float z,float len,float wide,float glazing,int bays,int building){
            hall=building;cx=x;cz=z;length=len;half=wide;wall=glazing;
            int sections=near?(hall==0?32:16):(hall==0?16:10);
            float end=len*.5f,spacing=len/bays;
            for(int j=0;j<sections;j++){
                float l=half*(2f*j/sections-1),r=half*(2f*(j+1)/sections-1);
                float yl=Top(l),yr=Top(r);
                var nw=At(l,yl,end);var ne=At(r,yr,end);var se=At(r,yr,-end);var sw=At(l,yl,-end);
                var down=Vector3.up*(hall==0?1.06f:.76f);
                Quad(nw,ne,se,sw,j%5==1?0xc8cdc9:Roof,40);
                Quad(sw-down,se-down,ne-down,nw-down,Web,42);
                Quad(nw-down,ne-down,ne,nw,Pearl,42);Quad(se-down,sw-down,sw,se,Pearl,42);
                if(j==0)Quad(sw-down,nw-down,nw,sw,Alloy,41);
                if(j==sections-1)Quad(ne-down,se-down,se,ne,Alloy,41);
                if(!near)continue;
                float mid=(l+r)*.5f;
                if(Math.Abs(mid)<half*.77f){
                    int interval=hall==0?1:3;
                    for(int i=1;i<bays;i+=interval){
                        float k=i*spacing-end;
                        float off=hall==0?1.62f:1.05f;
                        var a=At(l,yl+.044f,k+off);var b=At(r,yr+.044f,k+off);
                        var c=At(r,yr+.67f,k-off);var d=At(l,yl+.67f,k-off);
                        Quad(a,b,c,d,0x95a9ae,18);
                        Quad(d,c,c-Vector3.up*.66f,d-Vector3.up*.66f,Shadow,16);
                        var lip=Vector3.up*.035f;
                        Quad(d+lip,c+lip,c+lip-Vector3.forward*.24f,d+lip-Vector3.forward*.24f,Pearl,41);
                    }
                }
                if(l> -half+.1f){
                    var u=Vector3.right*.051f;
                    Quad(nw-u+Vector3.up*.06f,nw+u+Vector3.up*.06f,sw+u+Vector3.up*.06f,sw-u+Vector3.up*.06f,Alloy,41);
                }
            }
            if(near && hall==0)RoofServices();
            // Service core is behind a genuine undercroft and colonnade.
            float plinth=hall==0?5.35f:4.82f;
            float inset=hall==0?7:4.5f;
            float depth=length-2*inset;
            Box((wall-(hall==0?9.25f:6.2f))*2,depth-4,-1.35f,plinth,Core,43,cx,cz,.0064f);
            float soffit=wall+(hall==0?.72f:.37f);
            Panel(At(-soffit,plinth,inset*.1f+depth*.5f),At(soffit,plinth,inset*.1f+depth*.5f),
                At(soffit,plinth,-depth*.5f-inset*.1f),At(-soffit,plinth,-depth*.5f-inset*.1f),.65f,Alloy,43);
            for(int side=-1;side<=1;side+=2){
                Curtain(side,plinth,depth*.5f,bays);
                Gable(side,plinth,depth*.5f);
            }
        }
        // Cassettes bridge alternate pairs of rooflights. Alternating
        // plant enclosures flank the narrow access walk at the crown.
        void RoofServices(){
            float h=Top(0);
            Curb(At(0,h+.89f,-196),At(0,h+.89f,196),1.34f,.18f,Web,41);
            for(int i=0;i<10;i++){
                float z=-171+36*i+(i>=5?18:0);
                for(int s=-1;s<=1;s+=2){
                    float e=s*61.5f,x=s*67.4f;
                    var a=At(x,Top(x)+.92f,z-6.76f);var b=At(e,Top(e)+.92f,z-6.76f);
                    var c=At(e,Top(e)+.92f,z+6.76f);var d=At(x,Top(x)+.92f,z+6.76f);
                    if(s>0)Panel(a,b,c,d,1.12f,Shadow,40);
                    else Panel(d,c,b,a,1.12f,Shadow,40);
                    for(int j=0;j<=12;j++){
                        var k=Vector3.forward*(j*1.126f)+Vector3.up*.15f;
                        var r=Vector3.forward*.29f;
                        Skin(a+k,b+k,b+k+r,a+k+r,Pearl,41,s<0);
                    }
                }
                if(i%2==0){
                    var p=At(-5.4f,h,z);
                    Box(4.7f,13.6f,h-.76f,h+1.23f,Web,40,p.x,p.z,.0064f);
                    for(int j=-2;j<=2;j++){
                        var a=At(-8,h+1.35f,z+j*2.6f);
                        Curb(a,a+Vector3.right*5.1f,.47f,.31f,Alloy,41);
                    }
                }
                Curb(At(-10,h+.94f,z+9),At(10,h+.94f,z+9),.72f,.32f,Alloy,41);
            }
        }

        void Curtain(int face,float floor,float end,int bays){
            float edge=face*wall,y=Top(wall)-(hall==0?.91f:.64f);
            var outward=Vector3.right*face;
            int count=near?bays:4;
            for(int i=0;i<count;i++){
                float z0=-end+2*end*i/count,z1=-end+2*end*(i+1)/count;
                var a=At(edge,floor,z1);var b=At(edge,floor,z0);
                int tint=i%5==2?0x537889:i%4==0?0x395968:Pane;
                Skin(a,b,Y(b,y),Y(a,y),tint,16,face<0);
                if(!near)continue;
                for(int k=0;k<3;k++){
                    var q=Vector3.Lerp(a,b,k/3f)+outward*.13f;
                    Beam(q,Y(q,y),k==0?.195f:.11f,k==0?Alloy:Web,41,4);
                }
                float z=(z0+z1)*.5f;
                if(hall==0)Fork(face,z);
                else{
                    var knee=At(edge+face*.92f,11.1f,z);
                    var foot=At(edge-face*1.19f,-.75f,z);
                    Beam(foot,knee,.39f,Pearl,42,6);
                    for(int s=-1;s<=1;s+=2)Beam(knee,At(edge+face*2.1f,y+.12f,z+s*4.86f),.225f,Alloy,42,5);
                }
            }
            int bands=near?(hall==0?7:4):2;
            for(int j=1;j<=bands;j++){
                float h=Mathf.Lerp(floor+.64f,y-.31f,(float)j/bands);
                var a=At(edge,h,end)+outward*.22f;var b=At(edge,h,-end)+outward*.22f;
                float reach=near?(hall==0?1.84f:1.04f):.61f;
                var rear=a-outward*.21f;var rearB=b-outward*.21f;
                var front=a+outward*reach;var frontB=b+outward*reach;
                Skin(rear,front,frontB,rearB,Alloy,41,face<0);
                Skin(front-Vector3.up*.18f,frontB-Vector3.up*.18f,frontB,front,Web,41,face<0);
                if(near && hall==0 && (j==3 || j==6)){
                    for(int k=1;k<=3;k++){
                        var drop=Vector3.up*(.16f*k);
                        Skin(front-drop,frontB-drop,frontB-drop+Vector3.up*.068f,front-drop+Vector3.up*.068f,Alloy,41,face<0);
                    }
                }
            }
            // Clearly separated soffit and strip window at apron level.
            var p=At(edge-face*2.75f,-.61f,end);var q0=At(edge-face*2.75f,-.61f,-end);
            Skin(p,q0,Y(q0,floor-.61f),Y(p,floor-.61f),Gasket,18,face<0);
            if(!near)return;
            for(int i=0;i<bays;i++){
                float z=Mathf.Lerp(-end,end,(i+.5f)/bays);
                var pier=At(edge-face*1.64f,0,z);
                Column(pier,-1.15f,floor,.65f,Apron,43,6);
                var start=At(edge+face*.25f,y-.1f,z);var tip=At(face*(half-.5f),Top(half)-.76f,z);
                Beam(start-Vector3.up*.64f,tip,.185f,Pearl,42,5);
            }
        }
        void Fork(int s,float z){
            var node=At(s*83.35f,18.3f,z);
            for(int k=-1;k<=1;k+=2){
                var foot=At(s*78,-1.2f,z+k*3.9f);
                var shoulder=At(s*83.89f,27.83f,z+k*6.67f);
                Beam(foot,node,.457f,Pearl,42,7);
                Beam(node,shoulder,.457f,Pearl,42,7);
                Beam(Vector3.Lerp(node,shoulder,.09f),Vector3.Lerp(node,shoulder,.158f),.561f,Alloy,41,7);
                Beam(At(s*85.18f,28.03f,z+k*6.56f),node,.119f,Web,41,4);
                Column(foot,-1.34f,.69f,.91f,Apron,43,7);
            }
            Beam(node-Vector3.up*.92f,node+Vector3.up*.92f,.75f,Alloy,41,8);
            Beam(node-Vector3.right*.91f,node+Vector3.right*.91f,.45f,Shadow,41,7);
        }
        void Gable(int sign,float floor,float end){
            bool reverse=sign<0;
            int nx=near?(hall==0?28:10):(hall==0?12:6);
            float z=sign*end;
            float step=wall*2/nx;
            var n=Vector3.forward*sign;
            int rows=hall==0?9:5;
            for(int i=0;i<nx;i++){
                float x=-wall+step*i,x1=x+step;
                var a=At(x,floor,z);var b=At(x1,floor,z);
                var c=Y(b,Top(x1)-.78f);var d=Y(a,Top(x)-.78f);
                Skin(a,b,c,d,i%5==1?0x5c7c8a:Pane,16,reverse);
                if(!near)continue;
                var v=n*.34f;
                Beam(a+v,d+v,.23f,Alloy,41,4);
                Beam(d+v,c+v,.245f,Pearl,42,5);
                for(int j=1;j<=rows;j++){
                    float h=floor+j*(hall==0?3.49f:2.98f);
                    if(h>=Math.Min(c.y,d.y)-.16f)break;
                    var p=Y(a,h)+v;var q=Y(b,h)+v;
                    Skin(p-Vector3.up*.16f,q-Vector3.up*.16f,q,p,Alloy,41,reverse);
                }
                for(int k=1;k<3;k++){
                    var p=Vector3.Lerp(a,b,k/3f)+n*.08f;
                    var q=Vector3.Lerp(d,c,k/3f)+n*.08f;
                    var side=Vector3.right*.055f;
                    Skin(p-side,p+side,q+side,q-side,Web,41,reverse);
                }
                if(i%2==0){
                    Column(a,-1.03f,floor,.42f,Alloy,41);
                    var p=At(x,floor-1.09f,z+sign*1.4f);
                    Beam(a-Vector3.up*2.3f,p,.23f,Pearl,42);
                    Beam(p,a+n*2.49f,.21f,Pearl,42);
                }
            }
        }
        // The deck is deliberately open between floors. Four spiral ramps
        // project beyond its west face. Glass lift heads and painted bridges
        // cross the plaza on the east, leaving the landscape below unobstructed.
        void Interchange(){
            const float x0=-194.4f,x1=-125.5f,z0=-179.55f,z1=187.85f;
            int levels=near?6:3;
            float rise=near?3.46f:6.92f;
            for(int j=0;j<=levels;j++){
                float top=.2f+j*rise;
                Deck(x0,x1,z0,z1,top,j==0?1.67f:.53f,j==levels?0xb4b6ae:Apron,43);
                if(j==0)continue;
                for(int side=-1;side<=1;side+=2){
                    float x=side<0?x0:x1;
                    float z=side<0?z0:z1;
                    var a=V(x,top+.62f,z0);var b=V(x,top+.62f,z1);
                    Curb(a,b,.35f,.67f,Web,40);
                    Curb(V(x0,top+.62f,z),V(x1,top+.62f,z),.37f,.68f,Alloy,40);
                    if(near && j<levels){
                        Beam(a+Vector3.up*.39f,b+Vector3.up*.39f,.07f,Pearl,41,4);
                        Beam(a+Vector3.up*.15f,b+Vector3.up*.15f,.052f,Pearl,41,4);
                    }
                }
            }
            for(int i=0;i<=(near?32:10);i++){
                float z=Mathf.Lerp(z0+1,z1-1,i/(near?32f:10f));
                for(int j=0;j<(near?4:2);j++){
                    float x=Mathf.Lerp(x0+1.2f,x1-1.2f,j/(near?3f:1f));
                    Column(V(x,0,z),-1.28f,20.82f,.69f,Apron,43,near?6:4);
                }
            }
            for(int i=0;i<Ramps.Length;i++){
                float z=Ramps[i];var c=V(-205.3f,0,z);
                if(!near){Drum(10,11.2f,11.2f,-1.1f,20.9f,Apron,43,c.x,c.z);continue;}
                Column(c,-1.17f,28.93f,4.26f,Pearl,43,14);
                Drum(14,4.53f,4.53f,28.91f,29.27f,Web,41,c.x,c.z);
                Drum(14,4.07f,4.07f,29.25f,29.37f,Alloy,41,c.x,c.z);
                for(int level=0;level<=6;level++)
                    Deck(-199.35f,-193.85f,z-2.5f,z+2.5f,.25f+3.46f*level,.44f,Apron,43);
                float handed=(i%2==0?1:-1);
                for(int k=0;k<6*16;k++){
                    float a=k*2*Mathf.PI/16,b=(k+1)*2*Mathf.PI/16;
                    float h=.24f+3.45f*k/16;
                    var p=c+Polar(11.3f,h,handed*a);var q=c+Polar(11.3f,h+3.45f/16,handed*b);
                    var u=c+Polar(4.1f,h,handed*a);var v=c+Polar(4.1f,h+3.45f/16,handed*b);
                    Skin(p,q,v,u,0x757879,43,handed>0);
                    // Break the outside parapet at each ramp landing.
                    float guard=k%16==0 || k%16==15 ? .01f:.86f;
                    Skin(p-Vector3.up*.42f,q-Vector3.up*.42f,q+Vector3.up*guard,p+Vector3.up*guard,Alloy,43,handed>0);
                }
                for(int k=0;k<4;k++){
                    var leg=c+Polar(10.7f,0,k*Mathf.PI*.5f);
                    Column(leg,-1.36f,20.1f,.47f,Core,43,6);
                }
            }
            for(int i=0;i<Links.Length;i++){
                float z=Links[i];int tone=Wayfinding[i];
                float w=i==2 || i==5?6.55f:11.7f;
                var lift=V(-122.78f,0,z);
                Box(6.5f,w,-.84f,25.98f,PaleGlass,18,lift.x,z);
                Deck(-126.72f,-118.86f,z-w*.5f-.4f,z+w*.5f+.4f,26.34f,.42f,Pearl,42);
                var a=V(-120.2f,18.63f,z);var b=V(-97.05f,18.63f,z);
                Curb(a,b,5.9f,.71f,tone,42);
                Curb(a+Vector3.up*4.46f,b+Vector3.up*4.46f,5.43f,4.43f,PaleGlass,18);
                Curb(a+Vector3.up*4.81f,b+Vector3.up*4.81f,6.09f,.37f,Alloy,41);
                if(!near)continue;
                for(int side=-1;side<=1;side+=2){
                    var d=Vector3.forward*side*2.84f;
                    Beam(a+d-Vector3.up*.73f,b+d-Vector3.up*.73f,.42f,tone,42,4);
                    Column(lift+Vector3.forward*(side*w*.49f)+Vector3.right*3.26f,-1.1f,26.19f,.265f,Web,41,5);
                    for(int k=0;k<8;k++){
                        var p=Vector3.Lerp(a,b,k/7f)+d;
                        Beam(p,p+Vector3.up*4.57f,.11f,Web,41,4);
                    }
                }
                for(int j=1;j<=5;j++)Box(6.67f,w+.26f,4.13f*j,4.13f*j+.18f,Web,41,lift.x,z);
                // Lower covered walk has paired tapered supports at the plaza edge.
                Deck(-122,-97,z-2.32f,z+2.32f,5.3f,.4f,Alloy,42);
                for(int k=-1;k<=1;k+=2){
                    var foot=V(-116.5f,-.4f,z+k*1.74f);
                    Beam(foot,V(-115,5,z+k*1.74f),.2f,Pearl,42);
                    Beam(foot,V(-118,5,z+k*1.74f),.2f,Pearl,42);
                }
            }
            if(!near)return;
            ParkingDeck();
            // Two rows of white tensile canopies face across the drop-off lane.
            for(int i=0;i<28;i++){
                float z=z0+8+i*12.5f;
                var p=V(-151.42f,24.26f,z);var q=p+Vector3.forward*12.5f;
                var u=V(-145.61f,24.14f,z);var v=u+Vector3.forward*12.5f;
                var c=(p+q+u+v)*.25f+Vector3.up*(i%7==3?2.76f:.64f);
                m.Tri(World(p),World(q),World(c),Pearl,42);
                m.Tri(World(q),World(v),World(c),0xdad8ca,42);
                m.Tri(World(v),World(u),World(c),Pearl,42);
                m.Tri(World(u),World(p),World(c),0xe8e4d8,42);
                Column(c,20.83f,c.y+.24f,.18f,Web,41,5);
            }
            for(int i=0;i<20;i++){
                float z=z0+3+i*18;
                var p=V(-138.92f,25.94f,z);var q=p+Vector3.forward*18;
                var u=V(-127.5f,24.08f,z);var v=u+Vector3.forward*18;
                var c=(p+q+u+v)*.25f-Vector3.up*.74f;
                m.Tri(World(p),World(q),World(c),Pearl,42);
                m.Tri(World(q),World(v),World(c),0xdad8ca,42);
                m.Tri(World(v),World(u),World(c),Pearl,42);
                m.Tri(World(u),World(p),World(c),0xe8e4d8,42);
                Column(p,20.87f,26.23f,.155f,Web,41);
                Beam(Y(p,21),u,.137f,Alloy,41);
            }
        }

        void ParkingDeck(){
            // Double banks of perpendicular bays. Leave the end aisles open.
            for(int bank=0;bank<2;bank++){
                float x=-185.7f+bank*17.25f;
                for(int block=0;block<6;block++){
                    float a=-167+block*58;
                    for(int j=0;j<20;j++){
                        float z=a+j*2.64f;
                        Quad(V(x-5.1f,21.008f,z+.078f),V(x+5.1f,21.008f,z+.078f),
                            V(x+5.1f,21.008f,z-.078f),V(x-5.1f,21.008f,z-.078f),Pearl,42);
                    }
                    float b=a+19*2.64f;
                    Quad(V(x-.08f,21.023f,b),V(x+.08f,21.023f,b),
                        V(x+.08f,21.023f,a),V(x-.08f,21.023f,a),0xe9e4d7,42);
                    float t=a-3.7f;
                    Quad(V(x-4.86f,21.01f,t+.48f),V(x+4.86f,21.01f,t+.48f),
                        V(x+4.86f,21.01f,t-.48f),V(x-4.86f,21.01f,t-.48f),0xc4964c,42);
                }
            }
            foreach(float z in Links){
                Box(4.03f,6.2f,-1.04f,22.46f,Core,43,-193.15f,z);
                Deck(-195.37f,-190.91f,z-3.27f,z+3.27f,22.74f,.34f,Alloy,41);
            }
        }

        // Centreline bends and boarding heads traced separately from the
        // three OSM terminal perimeters. There are no free-standing T5
        // records in the mapped open jet-bridge table.
        static readonly float[][] Airbridges={
            // A, north fan
            new float[]{-62,179,-114,247,-114,256},
            new float[]{-44,179,-72,232,-72,243},
            new float[]{-27,179,-29,234,-29,245},
            new float[]{8,179,27,229,27,242},
            new float[]{26,179,89,242,99,242},
            new float[]{44,179,90,199,103,199},
            // A, east and south
            new float[]{63,124,89,143,103,143},
            new float[]{63,74,89,100,104,100},
            new float[]{63,51,89,57,104,57},
            new float[]{63,.6f,90,.6f,104,.6f},
            new float[]{63,-71,90,-75,105,-75},
            new float[]{63,-93,86,-101},
            new float[]{63,-144,91,-150,105,-150},
            new float[]{42,-199,91,-224,113,-224},
            new float[]{16,-199,91,-245,112,-245,112,-256},
            new float[]{-12,-199,65,-239,65,-251},
            new float[]{-28,-199,18,-239,18,-253},
            new float[]{-44,-199,-32,-242,-32,-254},
            new float[]{-60,-199,-87,-248,-87,-259},
            // B, stepped ends and parallel stands
            new float[]{428,119,423,164,401,189,393,192},
            new float[]{459,119,464,158,464,214,491,220,501,220},
            new float[]{466,94,487,122,497,122},
            new float[]{469,5,487,15,497,15},
            new float[]{469,-70,487,-75,498,-75},
            new float[]{469,-164,489,-164,498,-164},
            new float[]{469,-232,488,-237,499,-237},
            new float[]{465,-300,466,-309,489,-313,499,-313},
            new float[]{426,-300,426,-309,410,-329,400,-328},
            new float[]{421,-237,404,-255,394,-255},
            new float[]{421,-181,402,-181,394,-181},
            new float[]{421,-122,403,-109,394,-109},
            new float[]{421,-38,403,-33,394,-33},
            new float[]{421,23,402,40,393,40},
            new float[]{422,94,402,114,393,114},
            // C, two meandering northern corridors and the southern pairs
            new float[]{787,-90,758,-108,748,-106},
            new float[]{786,5,764,-17,751,-16},
            new float[]{786,41,763,92,751,94},
            new float[]{786,78,770,114,778,153,778,182,763,197,751,199},
            new float[]{823,85,836,117,826,149,826,182,842,219,854,217},
            new float[]{823,48,840,74,842,130,854,129},
            new float[]{823,2,843,26,855,25},
            new float[]{823,-78,843,-63,856,-65},
            new float[]{823,-154,844,-163,856,-164},
            new float[]{823,-205,836,-227,851,-235,861,-237},
            new float[]{787,-198,762,-230,759,-253,748,-253},
            new float[]{787,-163,758,-181,748,-179}
        };
        void Link(float[] path){
            int count=path.Length/2;
            for(int i=1;i<count;i++){
                bool last=i==count-1;
                float y=last?6.25f:7.42f;
                var a=V(path[2*i-2],7.42f,path[2*i-1]);var b=V(path[2*i],y,path[2*i+1]);
                var axis=b-a;axis.y=0;axis.Normalize();
                var n=Vector3.Cross(axis,Vector3.up);float width=last?3.33f:2.83f;
                Curb(a+Vector3.up*3.22f,b+Vector3.up*3.22f,width,3.22f,last?0xb4c0c3:0x90a2a7,40);
                if(near){
                    Curb(a+Vector3.up*.27f,b+Vector3.up*.27f,width+.32f,.56f,Web,41);
                    Curb(a+Vector3.up*3.38f,b+Vector3.up*3.38f,width+.38f,.23f,Pearl,42);
                    for(int side=-1;side<=1;side+=2){
                        var delta=n*(side*(width*.5f+.04f));
                        var u=a+delta;var v=b+delta;
                        Skin(u+Vector3.up*1.17f,v+Vector3.up*1.17f,v+Vector3.up*2.66f,u+Vector3.up*2.66f,
                            last?Shadow:Pane,18,side<0);
                        if(last){
                            for(int k=1;k<=3;k++){
                                var p=Vector3.Lerp(u,v,k*.25f);
                                Beam(p+Vector3.up*.25f,p+Vector3.up*3.1f,.096f,Pearl,42,4);
                            }
                        }
                    }
                }
                if(!last){
                    Drum(near?8:5,2.18f,2.18f,7.22f,10.86f,Alloy,40,b.x,b.z);
                    Column(b,-.7f,7.37f,.53f,Core,43,near?6:4);
                    if(near){
                        var mid=(a+b)*.5f;
                        if((b-a).sqrMagnitude>40*40)Column(mid,-.65f,7.4f,.49f,Core,43,5);
                    }
                    continue;
                }
                // Rotating cabin, black bellows, hydraulic post and wheel bogie.
                var root=b-axis*1.36f;
                float angle=Mathf.Atan2(axis.z,axis.x);
                Box(3.9f,4.04f,6.08f,9.96f,Alloy,40,b.x,b.z,angle);
                var nose=b+axis*2.28f;
                Box(1.03f,3.76f,6.03f,9.7f,Joint,40,nose.x,nose.z,angle);
                Column(root,-.54f,6.11f,.63f,Web,41,near?7:4);
                if(!near)continue;
                Curb(b-axis*1.64f+Vector3.up*2.95f,b+axis*1.71f+Vector3.up*2.95f,4.17f,1.33f,Pane,18);
                Curb(root+n*1.42f-Vector3.up*5.11f,root-n*1.42f-Vector3.up*5.11f,.67f,.54f,Web,41);
                for(int side=-1;side<=1;side+=2){
                    var tire=Y(root+n*(side*1.25f),.63f);
                    Beam(tire-n*.24f,tire+n*.24f,.64f,Joint,42,8);
                    Beam(Y(tire,1.16f),Y(root,5.91f),.17f,Alloy,41,5);
                }
            }
        }
    }
}
