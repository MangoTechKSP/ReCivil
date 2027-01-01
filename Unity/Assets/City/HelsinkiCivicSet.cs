using System;
using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        static readonly Mark[] HelsinkiCivicSet={
            new HelsinkiSite("HELFinlandia","Finlandia Hall",60.175794,24.933560,39,109,24,20.4f),
            new HelsinkiSite("HELParliament","Parliament House",60.172570,24.933108,40,39,36,107.3f),
            new HelsinkiSite("HELMusic","Helsinki Music Centre",60.173763,24.934996,46,48,26,26.6f),
            new HelsinkiSite("HELMuseum","National Museum of Finland",60.174942,24.931512,40,35,58,119.8f),
            new HelsinkiSite("HELKiasma","Kiasma Museum of Contemporary Art",60.172053,24.936625,20,62,24,17.5f),
            new HelsinkiSite("HELOpera","Finnish National Opera",60.181547,24.929685,40,66,38,32.5f),
            new HelsinkiSite("HELStadium","Helsinki Olympic Stadium",60.186994,24.927248,83,124,72,9.7f),
            new HelsinkiSite("HELBolt","Bolt Arena",60.187701,24.922630,67,100,24,35.8f),
            new HelsinkiSite("HELWinter","Helsinki Winter Garden",60.186154,24.931689,30,16,12,25),
        };

        bool BuildHelsinkiCivic(){
            HelsinkiCivic Site()=>new HelsinkiCivic(m,glass,origin,yaw,far);
            switch(l.Id){
                case "HELFinlandia": Site().Finlandia();return true;
                case "HELParliament": Site().Parliament();return true;
                case "HELMusic": Site().Music();return true;
                case "HELMuseum": Site().Museum();return true;
                case "HELKiasma": Site().Kiasma();return true;
                case "HELOpera": Site().Opera();return true;
                case "HELStadium": Site().Stadium();return true;
                case "HELBolt": Site().Bolt();return true;
                case "HELWinter": Site().Winter();return true;
                default:return false;
            }
        }

        sealed class HelsinkiCivic:Form
        {
            readonly Batch glass;
            readonly bool far;
            const int Concrete=0xbebcb2,Iron=0x394349,Glow=0xf5c78a,Sea=0x587783;
            public HelsinkiCivic(Batch target,Batch panes,Vector3 p,float a,bool distant):base(target,p,a){
                glass=panes;far=distant;
            }
            static Vector3 P(float x,float z)=>V(x,0,z);
            static Vector3 Y(float h)=>Vector3.up*h;
            void Triangle(Vector3 a,Vector3 b,Vector3 c,int col,int kind=0){
                m.Tri(World(a),World(b),World(c),col,kind);
            }
            // Wall paths are clockwise in plan. Map entire bays to the shader's room pitch.
            void Wall(Vector3 a,Vector3 b,float lo,float hi,int col,int style,int bays=0,int floors=1,float shift=0){
                var d=Vector3.Cross((b-a).normalized,Vector3.up)*shift;
                float pitch=style==1?2.90f:style==2?2.55f:1.65f;
                m.Face(World(a+d+Y(lo)),World(b+d+Y(lo)),World(b+d+Y(hi)),World(a+d+Y(hi)),
                    col,style,bays==0?-1:bays*pitch,bays==0?-1:floors*(style<=2?3.25f:3.90f));
            }
            void Clear(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint=0x71969b){
                if(far || glass==null)Quad(a,b,c,d,tint,3);
                else glass.Face(World(a),World(b),World(c),World(d),tint);
            }
            void WindowBlock(float x,float z,float w,float d,float lo,float hi,int tint,int style,int nx,int nz,int levels){
                var p=Rect(w,d,0,x,z);
                for(int i=0;i<4;i++)Wall(p[i],p[(i+1)%4],lo,hi,tint,style,i%2==0?nx:nz,levels);
                Quad(p[0]+Y(hi),p[1]+Y(hi),p[2]+Y(hi),p[3]+Y(hi),Iron,40);
            }
            void Door(float x,float z,float width,float baseY,float h,int frame,int pairs=1){
                Box(width+.4f,.34f,baseY,baseY+h+.2f,frame,41,x,z);
                if(far)return;
                Wall(P(x+width/2,z-.18f),P(x-width/2,z-.18f),baseY+.06f,baseY+h,Sea,3,pairs*2);
                for(int i=1;i<pairs*2;i++)
                    Box(.09f,.14f,baseY,baseY+h,frame,41,x-width/2+width*i/(pairs*2),z-.2f);
                Box(width,.23f,baseY+h-.1f,baseY+h+.02f,Glow,5,x,z-.2f);
            }
            void Line(Vector3 a,Vector3 b,float w,float h,int col,int style=0){
                var d=b-a;
                Box(d.magnitude,w,a.y,a.y+h,col,style,(a.x+b.x)*.5f,(a.z+b.z)*.5f,Mathf.Atan2(d.z,d.x));
            }
            void Steps(float x,float z,float width,float depth,float lo,float hi,int count,int stone){
                int n=far?Math.Min(4,count):count;
                for(int i=0;i<n;i++)
                    Box(width,depth/n,lo-.12f,lo+(hi-lo)*(i+1)/n,stone,34,x,z+depth*(i+.5f)/n);
            }

            // White inlaid lines, the two penalty areas and goals on the 105 m pitch.
            void Pitch(float centre,float level){
                int n=far?1:14;
                for(int k=0;k<n;k++){
                    float z=-52.5f+105f*k/n;
                    Quad(V(centre-34,level,z),V(centre-34,level,z+105f/n),V(centre+34,level,z+105f/n),
                         V(centre+34,level,z),k%2==0?0x528047:0x55874c);
                }
                Vector3 A(float x,float z)=>V(x+centre,level+.035f,z);
                void Chalk(float x,float z,float u,float v){
                    Vector3 a=A(x,z),b=A(u,v),d=Vector3.Cross((b-a).normalized,Vector3.up)*.093f;
                    Quad(a+d,b+d,b-d,a-d,0xedead3);
                }
                Chalk(-34,0,34,0);
                for(int s=-1;s<=1;s+=2){
                    Chalk(34*s,-52.5f,34*s,52.5f);
                    Chalk(-34,52.5f*s,34,52.5f*s);
                    for(int k=0;k<(far?1:2);k++){
                        float x=k==0?20.16f:9.16f,z=(k==0?36:47)*s;
                        Chalk(-x,z,x,z);Chalk(-x,z,-x,52.5f*s);Chalk(x,z,x,52.5f*s);
                    }
                    if(far)continue;
                    var top=Y(2.44f);
                    var left=A(-3.66f,52.5f*s);var right=A(3.66f,52.5f*s);
                    Beam(left,left+top,.094f,White);Beam(right,right+top,.094f,White);
                    Beam(left+top,right+top,.094f,White);
                    var back=P(0,1.9f*s);
                    Clear(left+back,right+back,right+top+back*.5f,left+top+back*.5f,0xd7dbd1);
                    Clear(left+top,right+top,right+top+back*.5f,left+top+back*.5f,0xd7dbd1);
                }
                int kMax=far?10:28;
                for(int k=0;k<kMax;k++){
                    float a=2*Mathf.PI*k/kMax,b=2*Mathf.PI*(k+1)/kMax;
                    Chalk(9.15f*Mathf.Cos(a),9.15f*Mathf.Sin(a),9.15f*Mathf.Cos(b),9.15f*Mathf.Sin(b));
                }
            }

            public void Stadium(){
                // Two semicircles with parallel straights. The field and canopy run
                // slightly west of the outer wall, as does the track centreline.
                int bend=far?10:22,side=far?4:10,n=2*(bend+side);
                Vector3 Path(int i,float r,float y,float cx,float straight=42.2f){
                    int k=i%(bend+side),s=i%(2*(bend+side))<bend+side?1:-1;
                    float a=Mathf.PI*Math.Min(bend,k)/bend;
                    return V(cx-s*r*Mathf.Cos(a),y,s*(straight+r*Mathf.Sin(a)
                           -Math.Max(k-bend,0)*2*straight/side));
                }
                Vector3 Track(int i,float r,float y)=>Path(i,r,y,-4.6f);
                Vector3 Rim(int i,float r,float y)=>Path(i,r,y,0);
                for(int i=0;i<n;i++){
                    int j=i+1;
                    Triangle(V(-4.6f,.18f,0),Track(i,36.5f,.18f),Track(j,36.5f,.18f),0x6b8c50);
                    void Lane(float a,float b,float y,int col){
                        Quad(Track(i,a,y),Track(i,b,y),Track(j,b,y),Track(j,a,y),col);
                    }
                    Lane(36.5f,46.26f,.18f,0xa7523a);Lane(46.26f,50,.18f,0x874639);
                    if(!far)for(int k=0;k<=8;k++)Lane(36.5f+k*1.22f-.052f,36.5f+k*1.22f+.052f,.212f,White);
                    // Raked tiers with concrete aisles interleaved along the curves.
                    Vector3 Seat(int k,float t)=>Vector3.Lerp(Track(k,49.9f,.2f),Rim(k,74,14),t);
                    int ranks=far?1:6;
                    for(int row=0;row<ranks;row++){
                        float a=(float)row/ranks,b=(row+1f)/ranks;
                        Quad(Seat(i,a),Seat(i,b),Seat(j,b),Seat(j,a),row%2==0?0x625345:0x7d694d,42);
                    }
                    if(!far && i%2==0){
                        Vector3 Aisle(float t)=>Vector3.Lerp(Seat(i,t),Seat(j,t),.151f)+Y(.09f);
                        Quad(Seat(i,0)+Y(.09f),Seat(i,1)+Y(.09f),Aisle(1),Aisle(0),Concrete,43);
                    }
                    Quad(Rim(i,74,14),Rim(i,78,14),Rim(j,78,14),Rim(j,74,14),Concrete,43);
                    bool west=i>=n-side;
                    Wall(Rim(i,79,0),Rim(j,79,0),-.24f,4.6f,west?0xbaafa0:0x61777d,west?2:4,far?5:7);
                    Quad(Rim(i,79,4.6f),Rim(j,79,4.6f),Rim(j,79,6),Rim(i,79,6),0xe4e3d9,43);
                    Quad(Rim(i,78,6),Rim(j,78,6),Rim(j,78,16.5f),Rim(i,78,16.5f),west?0xe5e4db:0x805c3f,west?43:40);
                    if(!far){
                        int fins=west?1:5;
                        for(int f=0;f<fins;f++){
                            var a=Vector3.Lerp(Rim(i,78.2f,5.95f),Rim(j,78.2f,5.95f),(float)f/fins);
                            Beam(a,a+Y(10.6f),west?.28f:.19f,west?Concrete:0xb28860,42,4);
                        }
                        Beam(Rim(i,78,14),Rim(i,72,17.4f),.29f,Iron,41,4);
                        Beam(Rim(i,78,15),Track(i,45.5f,20.4f),.29f,Iron,41,4);
                        Beam(Rim(i,78,4.7f),Rim(i,79,-.26f),.53f,0xe5e1d6,43,4);
                    }
                    // Metal skin, timber soffit, clerestory and continuous leading edge.
                    Vector3 In(int k,float y)=>Track(k,45.6f,y);
                    Quad(Rim(i,80,16.5f),Rim(j,80,16.5f),Rim(j,80,18),Rim(i,80,18),White,42);
                    Quad(Rim(i,78,16.5f),Rim(i,80,16.5f),Rim(j,80,16.5f),Rim(j,78,16.5f),White,43);
                    Quad(In(i,21.9f),Rim(i,80,18),Rim(j,80,18),In(j,21.9f),0xc5c6bf,40);
                    Quad(In(i,20.4f),In(j,20.4f),Rim(j,80,16.5f),Rim(i,80,16.5f),0xb89670,42);
                    Quad(In(j,20.4f),In(i,20.4f),In(i,21.9f),In(j,21.9f),White,42);
                    if(!far){
                        Beam(In(i,21.9f),Rim(i,80,18),.115f,Steel,41,4);
                        if(i%2==0)Beam(In(i,20.46f),Vector3.Lerp(In(i,20.46f),In(j,20.46f),.57f),.135f,0xffe8be,5,4);
                    }
                }
                Pitch(-4.6f,.24f);
                Box(7,82,-.21f,5.2f,White,43,-79,-1);
                WindowBlock(-78,-2,7,80,5.2f,8.7f,Sea,4,4,34,1);
                Box(7.6f,81,8.7f,9.1f,White,43,-78,-2);
                // The viewing tower beside the west straight, with its dark stair slot.
                Box(5.7f,8.4f,-.26f,68.9f,0xf4f1e4,43,-78.2f,-62);
                Wall(P(-81.08f,-64.2f),P(-81.08f,-61.6f),9,67,0x485b61,4,2,20);
                Wall(P(-77.7f,-66.25f),P(-79.8f,-66.25f),18,66,Sea,4,2,16);
                Box(6.45f,9.2f,68.8f,69.6f,White,43,-78.2f,-62);
                WindowBlock(-78.2f,-62,5.5f,8.2f,69.6f,71.55f,Sea,3,5,8,1);
                Box(6.1f,8.8f,71.55f,72,White,42,-78.2f,-62);
                if(!far){
                    Door(-79,-42.05f,1.85f,.08f,3.9f,Iron,1);
                    Wall(P(-82.55f,-40),P(-82.55f,38),.24f,4.7f,Sea,4,36);
                    for(int i=-5;i<=5;i++)Box(.52f,.42f,-.09f,5,White,43,-82.61f,7*i-1);
                    for(int i=0;i<4;i++){
                        var p=Rect(6.3f,9,69.54f,-78.2f,-62);
                        Beam(p[i],p[(i+1)%4],.085f,White,41,4);
                    }
                }
            }

            public void Bolt(){
                Box(96,130,-.22f,.13f,0x456b3e,0,5,0);
                Pitch(5,.17f);
                // Four independent stands, with a long west grandstand and a
                // pale sail roof which sweeps beyond both goal lines.
                for(int k=0;k<4;k++){
                    bool main=k==0,end=k%2!=0;
                    int n=far?8:18;
                    Vector3 Axis(float u,float outwards,float y){
                        if(k==0)return V(5-outwards,y,u);
                        if(k==1)return V(5+u,y,outwards);
                        if(k==2)return V(5+outwards,y,-u);
                        return V(5-u,y,-outwards);
                    }
                    float length=end?43:main?59:56;
                    Vector3 Terrace(float t,float d)=>Axis(length*t,(end?58:38)+d*(main?21:15),.13f+d*(main?11:8.6f));
                    Vector3 Roof(float t,float d,float lift=0){
                        float curve=1-t*t;
                        float reach=end?45:main?97:62;
                        float inner=end?59+curve*6:main?46:41;
                        float outer=end?72+curve*(k==3?18:7):main?55+curve*15:54+curve*6;
                        return Axis(reach*t,inner+(outer-inner)*d,
                            (main?14:11)+(main?8:3.5f)*curve-2.8f*d+2.2f*d*(1-d)+lift);
                    }
                    for(int i=0;i<n;i++){
                        float a=2f*i/n-1,b=2f*(i+1)/n-1;
                        var l=Terrace(a,1);var r=Terrace(b,1);
                        int tiers=far?1:5;
                        for(int j=0;j<tiers;j++){
                            float t=(float)j/tiers,u=(float)(j+1)/tiers;
                            Quad(Terrace(a,t),Terrace(a,u),Terrace(b,u),Terrace(b,t),
                                j%2==0?0x3e5f83:0x547294,42);
                        }
                        if(i%3==0 && !far){
                            Quad(Terrace(a,0)+Y(.05f),l+Y(.05f),Terrace(a+.023f,1)+Y(.05f),
                                Terrace(a+.023f,0)+Y(.05f),Concrete,43);
                        }
                        Quad(l-Y(l.y+.22f),r-Y(r.y+.22f),r,l,0x868e94,40);
                        if(!far){
                            Beam(l-Y(l.y+.22f),l,.34f,Concrete,43,4);
                            var seatEdge=Terrace(a,.12f);
                            Beam(seatEdge,Terrace(b,.12f),.12f,White,41,4);
                        }
                        for(int j=0;j<3;j++){
                            float u=j/3f,v=(j+1)/3f;
                            Quad(Roof(a,u),Roof(a,v),Roof(b,v),Roof(b,u),0xe1e3db,42);
                            if(!far)Quad(Roof(a,u,-.68f),Roof(b,u,-.68f),Roof(b,v,-.68f),Roof(a,v,-.68f),0xabaeaf,41);
                        }
                        Quad(Roof(a,1,-.68f),Roof(b,1,-.68f),Roof(b,1),Roof(a,1),Steel,41);
                        Quad(Roof(b,0,-.68f),Roof(a,0,-.68f),Roof(a,0),Roof(b,0),White,41);
                        if(!far || i%2==0){
                            var mast=Roof(a,.83f,-.55f);
                            Beam(mast-Y(mast.y+.23f),mast,.31f,Steel,41,5);
                            Beam(mast-Y(3.4f),Roof(a,0,-.46f),.21f,White,41,4);
                            if(!far){
                                Beam(Roof(a,1),Roof(a,.5f),.127f,White,41,4);
                                Beam(Roof(a,.5f),Roof(a,0),.127f,White,41,4);
                                Beam(mast-Y(3.4f),Roof(b,.83f,-.55f),.13f,Steel,41,4);
                                if(i%2==0)Beam(Roof(a,0,-.69f),Roof(b,0,-.69f),.145f,White,5,4);
                            }
                        }
                        // Blue panels on the top of the western canopy.
                        if(main && i>=n/4 && i<n-n/4){
                            for(int j=0;j<2;j++){
                                float p=.336f+j/3f,q=p+.31f;
                                Quad(Roof(a+.002f,p,.12f),Roof(a+.002f,q,.12f),Roof(b-.002f,q,.12f),Roof(b-.002f,p,.12f),0x334963,41);
                            }
                        }
                    }
                    for(int s=-1;s<=1;s+=2){
                        var edge=Terrace(s,1);
                        Triangle(Terrace(s,0),edge,edge-Y(edge.y),Concrete,43);
                        for(int j=0;j<3;j++){
                            float u=j/3f,v=(j+1)/3f;
                            Quad(Roof(s,u),Roof(s,u,-.68f),Roof(s,v,-.68f),Roof(s,v),Steel,41);
                        }
                        if(!far){
                            Vector3 foot=Roof(s,.81f);
                            Beam(foot-Y(foot.y+.16f),foot,.28f,Steel,41,5);
                        }
                    }
                }
                Box(9,110,-.23f,4.5f,0xa5a19c,43,-57,0);
                WindowBlock(-57,0,10,110,4.5f,13.5f,0x67818b,4,6,42,3);
                Box(11,111,13.5f,14,0xe2e3dd,42,-57,0);
                Door(-57,-55.1f,5,.08f,3.6f,Iron,3);
                // Slender pitch-side lighting rails on the high edge of the canopy.
                for(int s=-1;s<=1;s+=2){
                    Box(1.4f,6.1f,23.1f,24,White,42,-41,s*10);
                    Wall(P(-40.28f,s*10+3),P(-40.28f,s*10-3),23.18f,23.86f,0xffeec5,5);
                    for(int i=-1;i<=1;i+=2)Beam(V(-41,21.35f,s*10+2*i),V(-41,23.16f,s*10+2*i),.14f,Iron,41,4);
                }
            }

            public void Winter(){
                const int Frame=0x543f38,Plinth=0xba9582;
                // Main palm house. Raised middle nave and lean-to aisle roofs
                // intersect two much lower single-pitch wings.
                Box(14,23.4f,-.2f,.55f,Plinth,37,-4,-3.1f);
                Box(14,.5f,.54f,7.8f,0xcaa486,35,-4,8.4f);
                Box(7.5f,6.4f,-.18f,5.7f,0xc49b81,37,-4,11.7f);
                Box(7.9f,6.85f,5.7f,6.1f,0x647775,41,-4,11.7f);
                WindowBlock(-4,14.84f,6.7f,.18f,1.2f,4.85f,Plinth,1,3,1,1);
                var section=new[]{V(-11,.55f,0),V(-11,5,0),V(-7.85f,6.6f,0),V(-7.85f,8.3f,0),
                    V(-4,11.15f,0),V(-.15f,8.3f,0),V(-.15f,6.6f,0),V(3,5,0),V(3,.55f,0)};
                for(int i=0;i<8;i++){
                    var a=section[i];var b=section[i+1];
                    var front=P(0,-14.8f);var back=P(0,8.38f);
                    Clear(a+front,a+back,b+back,b+front);
                    Beam(a+front,a+back,.095f,Frame,41,4);
                    if(i==7)Beam(b+front,b+back,.1f,Frame,41,4);
                    int n=far?2:15;
                    for(int j=0;j<=n;j++){
                        var at=Vector3.Lerp(front,back,(float)j/n);
                        Beam(a+at,b+at,.075f,Frame,41,4);
                    }
                    if(a.x==b.x)continue;
                    float sill=i==3 || i==4?7.7f:.55f;
                    foreach(var z in new[]{front,back}){
                        if(z.z>0 && sill<2)continue;
                        Clear(b+z,V(b.x,sill,z.z),V(a.x,sill,z.z),a+z);
                        if(!far)for(int j=0;j<5;j++){
                            var p=Vector3.Lerp(a,b,j*.2f)+z;
                            Beam(p,V(p.x,sill,p.z),.053f,Frame,41,4);
                        }
                    }
                }
                Clear(V(-.15f,.55f,-14.8f),V(-7.85f,.55f,-14.8f),V(-7.85f,7.7f,-14.8f),V(-.15f,7.7f,-14.8f));
                for(int i=0;i<=10;i++){
                    float x=-7.85f+.77f*i;
                    if(!far || i%5==0)Beam(V(x,.55f,-14.8f),V(x,8.3f,-14.8f),i%5==0?.097f:.056f,Frame,41,4);
                }
                for(int i=1;i<=5;i++){
                    float h=i*1.52f;
                    Box(i<4?14:7.8f,.15f,h,h+.09f,Frame,41,-4,-14.81f);
                }
                Door(-4,-14.96f,2.4f,.05f,3.1f,Frame);
                // Cresting and the narrow ventilating lantern.
                Box(.72f,23.3f,10.85f,11.25f,Frame,41,-4,-3.2f);
                for(int j=0;j<(far?2:17);j++){
                    float z=-14.8f+j*(far?23:1.44f);
                    Drum(5,.17f,.045f,11.22f,12,Frame,41,-4,z);
                }
                for(int s=-1;s<=1;s+=2){
                    float left=s<0?-29:3,right=s<0?-11:29,front=s<0?-11:-10;
                    float x=(right+left)*.5f,w=right-left;
                    Box(w,10,-.15f,.6f,Plinth,37,x,front+5);
                    Box(w,.36f,.59f,5.7f,Plinth,37,x,front+9.8f);
                    Vector3 Rail(float u,int i)=>V(u,i==0?.6f:i==1?3.6f:i==2?5.9f:5.7f,
                        front+(i<=1?0:i==2?7:10));
                    for(int j=0;j<3;j++){
                        Clear(Rail(right,j),Rail(left,j),Rail(left,j+1),Rail(right,j+1));
                        Beam(Rail(left,j),Rail(right,j),.11f,Frame,41,4);
                        int bays=far?4:(int)(w*.8f);
                        for(int i=0;i<=bays;i++){
                            float u=left+i*w/bays;
                            Beam(Rail(u,j),Rail(u,j+1),.073f,Frame,41,4);
                        }
                    }
                    float e=s<0?left:right;
                    Clear(Rail(e,0),Rail(e,1),Rail(e,2),V(e,.6f,front+7));
                    Clear(Rail(e,2),Rail(e,3),V(e,.6f,front+10),V(e,.6f,front+7));
                    if(!far){
                        for(int i=1;i<=3;i++){
                            Beam(V(left,1.1f+i*.65f,front),V(right,1.1f+i*.65f,front),.046f,Frame,41,4);
                            var d=(Rail(left,2)-Rail(left,1))*(i*.25f);
                            Beam(Rail(left,1)+d,Rail(right,1)+d,.049f,Frame,41,4);
                        }
                        for(int i=1;i<6;i++){
                            float u=left+w*i/6;
                            Box(2.4f,1.1f,.58f,1.16f,0x895e47,37,u,front+3);
                            Drum(7,1.16f,.31f,1.12f,i%2==0?3.54f:2.64f,0x53713c,0,u,front+3);
                            Box(2.5f,.24f,.04f,.45f,0x668143,0,u,front-.68f);
                            for(int j=-1;j<=1;j++)Drum(6,.27f,.18f,.4f,.72f,i%2==0?0xca6672:0xd7958d,0,u+j*.75f,front-.71f);
                        }
                    }
                }
                if(!far){
                    for(int i=0;i<4;i++){
                        float x=-4+(i%2==0?1.9f:-1.9f),z=-7+i*3.75f,h=5.7f+i*.65f;
                        Drum(6,.19f,.105f,.52f,h,0x72523a,0,x,z);
                        for(int j=0;j<9;j++){
                            var tip=V(x,h,z);float a=j*2.4f;
                            var leaf=tip+Polar(1.86f,-.25f,a);
                            var b=tip+Polar(1,.39f,a-.35f);var c=tip+Polar(1,.39f,a+.35f);
                            Triangle(tip,b,c,0x628443);Triangle(c,b,leaf,0x42693a);
                        }
                    }
                    for(int i=-2;i<=2;i++)Box(.72f,.22f,4.2f,4.39f,Glow,5,-4+2*i,8.1f);
                }
            }

            // Shallow splayed stone reveals. The masonry wall behind them
            // supplies the flush panes on the distant model.
            void Reveals(Vector3 a,Vector3 b,float baseY,float pitch,int nx,int floors,int stone,float ratio=.51f){
                if(far)return;
                var step=(b-a)/nx;
                var outwards=Vector3.Cross(step.normalized,Vector3.up);
                var sill=outwards*.15f;
                for(int i=0;i<nx;i++)for(int j=0;j<floors;j++){
                    var c=a+step*(i+.5f);var half=step*(ratio*.5f);
                    float lo=baseY+pitch*(j+.197f),hi=lo+pitch*.619f;
                    var p=c-half;var q=c+half;
                    Wall(p,q,lo,hi,0x465660,3,2,1,.095f);
                    Quad(p+Y(lo)+sill,q+Y(lo)+sill,q+Y(lo),p+Y(lo),stone,34);
                    Quad(p+Y(lo),p+Y(hi),p+Y(hi)+sill,p+Y(lo)+sill,stone,34);
                    Quad(q+Y(lo)+sill,q+Y(hi)+sill,q+Y(hi),q+Y(lo),stone,34);
                    Wall(p-half*.15f,q+half*.15f,lo-.16f,lo,stone,34,0,1,.15f);
                    Wall(p-half*.07f,q+half*.07f,hi,hi+.12f,stone,34,0,1,.13f);
                }
            }

            public void Parliament(){
                const int Pink=0xc4a695,Light=0xd6b8a6,Granite=0xa3897c,Bronze=0x514135;
                // Centre the mark on the whole forecourt. The building's own
                // origin lies behind the centre of the stairs.
                origin=World(P(0,8.5f));
                Box(78,56,-.32f,6.9f,Granite,34,0,1);
                Box(64,4.65f,-.28f,6.9f,Pink,34,0,-29.12f);
                Steps(0,-47,56,15.6f,0,6.9f,46,Light);
                for(int s=-1;s<=1;s+=2){
                    Box(3.8f,16.5f,-.24f,1.2f,Granite,34,s*30,-38.7f);
                    for(int j=0;j<3;j++){
                        float z=-44.35f+5.17f*j;
                        Box(3.6f,5.22f,1.18f,2.32f*(j+1)+.32f,Pink,34,s*30,z);
                        Box(3.72f,5.32f,2.32f*(j+1)+.32f,2.32f*(j+1)+.55f,Light,34,s*30,z);
                    }
                    if(!far){
                        var p=V(s*27.88f,.86f,-46.74f);
                        Beam(p,p+V(0,6.86f,15.4f),.085f,Bronze,41,5);
                        for(int i=0;i<7;i++){
                            var q=p+V(0,1.085f*i,2.44f*i);
                            Beam(q-Y(.97f),q,.068f,Bronze,41,4);
                        }
                    }
                    // Long office blocks, with the two inner light wells kept open.
                    float x=s*32.7f;
                    WindowBlock(x,2.4f,12.6f,30.7f,6.9f,28.7f,Pink,1,4,8,5);
                    Box(12.65f,30.8f,28.7f,31.6f,Light,34,x,2.4f);
                    Box(13,31.1f,31.6f,32,Granite,34,x,2.4f);
                    Wall(P(s*39.03f,s*25),P(s*39.03f,-s*25),1.9f,5.5f,Granite,2,12);
                    for(int j=0;j<3;j++){
                        float h=j==0?6.56f:j==1?23.89f:29.2f;
                        Box(.48f,56.1f,h,h+.36f,Light,34,s*39,1);
                    }
                    Drum(far?6:12,3.81f,3.81f,6.88f,29,Granite,34,s*21.45f,2);
                    Drum(far?6:12,4,3.55f,29,31.9f,0x786f65,40,s*21.45f,2);
                    Box(5,7,6.91f,25,Pink,34,s*20,11);
                    if(!far){
                        for(int i=0;i<=13;i++)
                            Box(.32f,.39f,6.9f,28.95f,Pink,34,s*39,-24.6f+3.92f*i);
                    }
                }
                WindowBlock(0,23.3f,78,11.4f,6.9f,28.7f,Pink,1,19,3,5);
                Box(78.1f,11.4f,28.7f,31.6f,Light,34,0,23.3f);
                Box(78.6f,11.55f,31.6f,32,Granite,34,0,23.3f);
                // Austere stone wall behind the colonnade and three bronze portals.
                Box(78,13,6.9f,28.72f,Pink,34,0,-19.5f);
                Wall(P(32,-26.04f),P(-32,-26.04f),12.2f,23.5f,Pink,1,13,2);
                for(int i=-1;i<=1;i++){
                    Box(4.26f,.64f,6.88f,12.34f,Light,34,9*i,-26.16f);
                    Door(9*i,-26.56f,3.35f,6.91f,4.78f,Bronze,2);
                }
                for(int s=-1;s<=1;s+=2){
                    Box(6.4f,2,6.9f,23.9f,Pink,34,s*35.78f,-26.9f);
                    Wall(P(s*35.78f+2.8f,-27.94f),P(s*35.78f-2.8f,-27.94f),7.6f,23.45f,Pink,1,2,4);
                }
                for(int i=0;i<14;i++){
                    float x=(i-6.5f)*4.59f;
                    Box(2.64f,2.64f,6.9f,7.43f,Light,34,x,-28.87f);
                    int sides=far?6:14;
                    Drum(sides,1.1f,.93f,7.42f,22.41f,Pink,34,x,-28.87f);
                    Drum(sides,.96f,1.37f,22.41f,23.52f,Light,34,x,-28.87f);
                    Box(2.78f,2.7f,23.52f,23.9f,Light,34,x,-28.87f);
                    if(!far){
                        Drum(12,1.27f,1.12f,7.43f,7.88f,Light,34,x,-28.87f);
                        for(int j=0;j<8;j++){
                            var offset=Polar(1,0,j*Mathf.PI/4);
                            Beam(V(x,22.47f,-28.87f)+offset*.86f,V(x,23.57f,-28.87f)+offset*1.36f,.21f,Pink,34,5);
                        }
                        Box(.56f,.25f,7.12f,7.26f,Glow,5,x,-30.16f);
                    }
                }
                Box(65,5.1f,23.9f,25.23f,Light,34,0,-28.46f);
                Box(64,4.5f,25.23f,28.75f,Pink,34,0,-28.21f);
                Wall(P(30.5f,-30.51f),P(-30.5f,-30.51f),25.58f,28.37f,Pink,1,13);
                Box(65.2f,5.24f,28.72f,29.38f,Light,34,0,-28.41f);
                Box(78.46f,15.1f,28.72f,31.6f,Pink,34,0,-20.37f);
                Box(78.7f,15.41f,31.6f,32,Granite,34,0,-20.37f);
                Box(64.1f,3.2f,29.38f,32,Light,34,0,-29.16f);
                Reveals(P(31.96f,-26.04f),P(-31.96f,-26.04f),12.2f,5.65f,13,2,Light);
                Reveals(P(30.5f,-30.51f),P(-30.5f,-30.51f),25.58f,2.79f,13,1,Light);
                Reveals(P(-39,29),P(39,29),6.9f,4.36f,19,5,Light);
                for(int s=-1;s<=1;s+=2){
                    Reveals(P(s*39,s*27),P(s*39,-s*24),6.9f,4.36f,13,5,Light);
                    Reveals(P(s*35.78f+2.8f,-27.94f),P(s*35.78f-2.8f,-27.94f),7.6f,3.96f,2,4,Light);
                }
                // Copper chamber and stepped circular skylight.
                Box(33.2f,30.8f,6.87f,27.2f,Pink,34,0,2.4f);
                int drum=far?12:28;
                Drum(drum,14,13.85f,27.18f,30,0x6b7770,40,0,1);
                Drum(drum,14,10.4f,30,32.3f,0x838579,41,0,1);
                Drum(drum,10.4f,6.7f,32.3f,33.2f,0x9b9d8b,41,0,1);
                var baseRing=Ring(drum,6.72f,33.2f,0,1,0,1);
                var topRing=Ring(drum,6.5f,35.16f,0,1,0,1);
                for(int i=0;i<drum;i++){
                    int j=(i+1)%drum;
                    Clear(baseRing[i],baseRing[j],topRing[j],topRing[i],Sea);
                    if(!far)Beam(baseRing[i],topRing[i],.096f,Iron,41,4);
                }
                Drum(drum,6.64f,4.74f,35.16f,36,0xb6b8ab,41,0,1);
                if(!far)for(int i=0;i<drum;i++){
                    var d=Polar(1,0,i*Mathf.PI*2/drum);
                    Beam(V(0,30.03f,1)+d*14,V(0,32.38f,1)+d*10.4f,.08f,Steel,41,4);
                    Beam(V(0,32.38f,1)+d*10.4f,V(0,33.27f,1)+d*6.7f,.08f,Steel,41,4);
                }
            }

            public void Museum(){
                const int Stone=0xaaa399,Brick=0xc7bca8,Copper=0x536d62,PaleRock=0xddd2b8,Base=0x8f887c;
                // Split the complex around the two uneven courts. Hips run in
                // both directions and have individual ridge lengths.
                void Wing(float x,float z,float w,float d,float h,float top,int col,bool along=false){
                    Box(w,d,-.27f,2.18f,Base,38,x,z);
                    WindowBlock(x,z,w-.21f,d-.21f,2.18f,h,col,1,Math.Max(2,(int)(w/4)),Math.Max(2,(int)(d/4)),h<11?1:2);
                    Box(w+.27f,d+.27f,h,h+.4f,Stone,34,x,z);
                    var a=Rect(w+.77f,d+.77f,h+.4f,x,z);
                    var b=Rect(along?1.04f:w*.71f,along?d*.72f:1.04f,top,x,z);
                    Loft(a,b,Copper,40);
                    if(!far){
                        for(int j=0;j<4;j++){
                            Beam(a[j],b[j],.14f,0x7d9584,41,5);
                            var foot=a[j]-P(Math.Sign(a[j].x-x)*.53f,Math.Sign(a[j].z-z)*.53f);
                            Box(.69f,.69f,.01f,h,Stone,34,foot.x,foot.z);
                        }
                    }
                }
                Wing(17.62f,-22.9f,39.86f,15.7f,12.7f,21.5f,Brick);
                Wing(31.4f,-5.55f,12.48f,19.1f,13.2f,20.86f,PaleRock,true);
                Wing(13,-1.23f,24.8f,10.8f,11.35f,17.47f,Stone);
                Wing(4.5f,-10.7f,9,10.5f,14.3f,21,Stone,true);
                Wing(-7.55f,14,14.85f,38.4f,12.8f,21.2f,Brick,true);
                Wing(-22.5f,-7.33f,12,14.5f,10.46f,16.55f,Stone);
                Wing(-31.86f,3.38f,12.15f,34.8f,11.35f,19.52f,PaleRock,true);
                Wing(-22,18.67f,15.1f,7.4f,9.46f,13.52f,Brick);
                Wing(-8.65f,-13.48f,18.32f,19.83f,16.5f,23.8f,Stone,true);
                Reveals(P(37.44f,-30.7f),P(-2.2f,-30.7f),2.18f,5.26f,9,2,PaleRock);
                Reveals(P(37.55f,3.9f),P(37.55f,-15.01f),2.18f,5.51f,4,2,PaleRock);
                Reveals(P(37.48f,-15.07f),P(37.48f,-30.65f),2.18f,5.26f,3,2,PaleRock);
                Reveals(P(-37.86f,-13.9f),P(-37.86f,20.6f),2.18f,4.58f,8,2,Stone);
                Reveals(P(-.196f,33),P(-.196f,4.9f),2.18f,5.31f,6,2,PaleRock);
                Reveals(P(-14.86f,33.11f),P(-.24f,33.11f),2.18f,5.31f,3,2,Stone);
                Reveals(P(-25.9f,-13.93f),P(-37.82f,-13.93f),2.18f,4.585f,3,2,PaleRock);
                // Faceted medieval turret at the return to the courtyard.
                Drum(10,4.75f,4.41f,-.15f,12.57f,Stone,34,-34,18.53f);
                Drum(10,5,1.36f,12.57f,19.5f,Copper,40,-34,18.53f);
                Drum(8,1.36f,.09f,19.5f,22.57f,Copper,41,-34,18.53f);
                if(!far)for(int i=0;i<10;i+=2){
                    var a=V(-34,0,18.53f)+Polar(4.61f,0,i*.2f*Mathf.PI);
                    var b=V(-34,0,18.53f)+Polar(4.61f,0,(i-1)*.2f*Mathf.PI);
                    Wall(a,b,7.14f,10.85f,Stone,1,1);
                }
                // Church-like gable, recessed doorway and stone archivolts.
                Box(17.3f,11,-.23f,13,Stone,38,-10.8f,-27.66f);
                var crown=V(-10.8f,23.7f,-33.16f);
                Triangle(V(-2.15f,13,-33.16f),V(-19.45f,13,-33.16f),crown,Brick,34);
                for(int s=-1;s<=1;s+=2){
                    var eave=V(-10.8f+s*9,12.81f,-33.56f);
                    Quad(eave,crown-P(0,.4f),crown+P(0,14.6f),eave+P(0,15),Copper,40);
                    Beam(eave,crown-P(0,.4f),.21f,PaleRock,34,5);
                }
                Door(-9.6f,-33.34f,4.65f,.92f,4.36f,0x544537,2);
                Steps(-9.6f,-34.76f,6.64f,1.57f,0,.92f,6,Stone);
                int arc=far?6:14;
                for(int i=0;i<arc;i++){
                    Vector3 Arch(float r,int k)=>V(-9.6f+r*Mathf.Cos(Mathf.PI*k/arc),5.22f+r*Mathf.Sin(Mathf.PI*k/arc),-33.68f);
                    Triangle(V(-9.6f,5.22f,-33.68f),Arch(2.36f,i+1),Arch(2.36f,i),Iron);
                    Quad(Arch(2.36f,i),Arch(2.36f,i+1),Arch(3.16f,i+1),Arch(3.16f,i),i%2==0?Brick:PaleRock,34);
                }
                for(int s=-1;s<=1;s+=2)Box(.81f,.74f,.95f,5.23f,PaleRock,34,-9.6f+s*2.75f,-33.36f);
                // The tower rises at the junction of the wings. No clock face.
                const float X=-16.2f,Z=-20.2f;
                Box(8.66f,9.34f,-.03f,38.3f,0xc5bba7,34,X,Z);
                Box(9.32f,10,38.3f,39.42f,Brick,34,X,Z);
                WindowBlock(X,Z,7.85f,8.51f,39.42f,43.57f,Stone,1,3,3,1);
                Box(9.47f,10.17f,43.57f,44.35f,Stone,34,X,Z);
                Loft(Rect(10,10.7f,44.35f,X,Z),Rect(7.65f,8,46.92f,X,Z),Copper,40);
                Loft(Rect(7.65f,8,46.92f,X,Z),Rect(.68f,.79f,56.15f,X,Z),Copper,40);
                Drum(6,.23f,.049f,56.15f,58,0xac9257,39,X,Z);
                var corners=Rect(8.66f,9.34f,0,X,Z);
                for(int i=0;i<4;i++){
                    var a=corners[i];var b=corners[(i+1)%4];
                    Wall(Vector3.Lerp(a,b,.29f),Vector3.Lerp(a,b,.71f),32.4f,37.1f,Stone,1,2,1,.065f);
                    Reveals(Vector3.Lerp(a,b,.29f),Vector3.Lerp(a,b,.71f),32.4f,4.7f,2,1,Brick,.68f);
                    var inset=Vector3.Cross((b-a).normalized,Vector3.up)*.39f;
                    Reveals(a-inset,b-inset,39.42f,4.15f,3,1,Brick,.72f);
                    if(far)continue;
                    Box(.46f,.46f,19,38.35f,Brick,34,a.x,a.z);
                    Box(.87f,.87f,39.42f,43.6f,Brick,34,a.x,a.z);
                    var lip=Vector3.Cross((b-a).normalized,Vector3.up)*.49f;
                    for(int j=1;j<8;j++){
                        var p=Vector3.Lerp(a,b,j*.125f)+lip;
                        Beam(p+Y(39.36f),p+Y(40.38f),.067f,Iron,41,4);
                    }
                    Beam(a+lip+Y(40.38f),b+lip+Y(40.38f),.072f,Iron,41,4);
                    for(int j=0;j<3;j++)Wall(Vector3.Lerp(a,b,.43f),Vector3.Lerp(a,b,.57f),23+j*3,25+j*3,Stone,1,1,1,.06f);
                }
                if(!far){
                    for(int i=0;i<5;i++){
                        float x=4.7f+i*6.77f;
                        Box(2.95f,2.8f,14.7f,17.51f,Brick,34,x,-28.5f);
                        Box(1.93f,.19f,15.23f,17.16f,Iron,41,x,-29.94f);
                        Loft(Rect(3.58f,3.72f,17.51f,x,-28.5f),Rect(.57f,2.21f,19.36f,x,-28),Copper,40);
                    }
                    for(int i=0;i<3;i++){
                        float x=-10.8f+(i-1)*2.34f;
                        Box(1.29f,.16f,10.67f,15.83f,Iron,41,x,-33.21f);
                        Box(.15f,.24f,10.68f,15.86f,PaleRock,34,x,-33.32f);
                        Clear(V(x+.64f,10.67f,-33.33f),V(x-.64f,10.67f,-33.33f),V(x-.64f,15.83f,-33.33f),V(x+.64f,15.83f,-33.33f));
                    }
                    // Entrance guardian, carved from a single dark boulder.
                    Box(1.7f,1.85f,-.12f,.77f,Stone,38,-16.84f,-33.82f);
                    Ball(-16.84f,1.41f,-33.82f,.65f,.9f,0x5d574f,38,4);
                    Ball(-16.84f,2.22f,-34,.48f,.48f,0x5d574f,38,4);
                    for(int s=-1;s<=1;s+=2)Drum(6,.15f,.1f,2.44f,2.72f,0x5d574f,38,-16.84f+.31f*s,-34);
                }
            }

            public void Kiasma(){
                const int Zinc=0x818d92,Silver=0xc1c7c4,Plank=0xa8c4c7;
                // The north end of the barrel is cut diagonally. Its two edges
                // flare apart towards the railway and the park.
                int n=far?8:32;
                Vector3 Rail(float t,bool east){
                    float x=east?9+43*t-47*t*t:-1+23*t-41*t*t;
                    float z=east?-60+121*t:-59+103*t;
                    return P(x,z);
                }
                Vector3 Roof(float t,float u){
                    float a=Mathf.PI*.5f*u;
                    float h=23.99f-4.85f*t*t;
                    return Vector3.Lerp(Rail(t,false),Rail(t,true),Mathf.Sin(a))+Y(8+(h-8)*Mathf.Cos(a));
                }
                int kMax=far?4:10;
                for(int i=0;i<n;i++){
                    float a=(float)i/n,b=(i+1f)/n;
                    var l=Rail(a,false);var r=Rail(b,false);var back=Rail(a,true);var next=Rail(b,true);
                    var e=Roof(a,0);var f=Roof(b,0);
                    Quad(l-Y(.19f),r-Y(.19f),r+Y(3.9f),l+Y(3.9f),0x777777,43);
                    if(a>.63f || a<.18f){
                        Wall(l,r,3.9f,15,Plank,3,far?9:2,3);
                        Quad(l+Y(15),r+Y(15),f,e,Silver,42);
                    }else Quad(l+Y(3.9f),r+Y(3.9f),f,e,Silver,42);
                    Wall(next,back,-.16f,8,Sea,4,far?8:2,2);
                    for(int j=0;j<kMax;j++){
                        float u=(float)j/kMax,v=(j+1f)/kMax;
                        var p=Roof(a,u);var q=Roof(a,v);var x=Roof(b,u);var y=Roof(b,v);
                        bool slit=!far && i%4==1 && j>=3 && j<=6;
                        Quad(p,x,y,q,slit?0x637e8b:Zinc,slit?3:41);
                        if(!far){
                            Beam(p,q,.045f,Steel,41,4);
                            if(j==3 || j==7)Beam(p,x,.083f,Steel,41,4);
                        }
                    }
                    if(!far){
                        Beam(e,f,.16f,Silver,41,4);
                        Beam(back+Y(7.8f),next+Y(7.8f),.17f,Iron,41,4);
                        Beam(back+Y(3.88f),next+Y(3.88f),.115f,Steel,41,4);
                        Beam(back-Y(.07f),back+Y(8),.113f,Steel,41,4);
                        Beam(l+Y(3.87f),r+Y(3.87f),.1f,Iron,41,4);
                    }
                }
                for(int t=0;t<2;t++){
                    var a=Rail(t,false);var b=Rail(t,true);
                    Wall(t==0?b:a,t==0?a:b,-.17f,8,Sea,3,t==0?6:15,2);
                    for(int i=0;i<kMax;i++){
                        var u=Roof(t,(float)i/kMax);var v=Roof(t,(i+1f)/kMax);
                        var p=V(u.x,8,u.z);var q=V(v.x,8,v.z);
                        if(i==kMax-1)Triangle(p,u,q,Plank);
                        else Quad(p,u,v,q,t==0?0x879da3:Plank,42);
                        if(!far){
                            Beam(u,v,.145f,Iron,41,4);
                            Beam(p,u,.067f,0x4c6469,41,4);
                        }
                    }
                }
                var oa=P(-18.8f,-58);var ob=P(-4,18);var oc=P(8,12);var od=P(-5.6f,-60.5f);
                var top=new[]{oa+Y(14.7f),ob+Y(14.7f),oc+Y(14.7f),od+Y(14.7f)};
                Loft(new[]{oa-Y(.23f),ob-Y(.23f),oc-Y(.23f),od-Y(.23f)},top,Silver,42);
                Wall(oa,ob,.12f,4.52f,0x51757d,3,38,1,.05f);
                Wall(oa,ob,4.88f,13.92f,Plank,3,48,2,.06f);
                Wall(od,oa,.08f,6,Sea,3,7,1,.047f);
                var edge=Vector3.Cross((ob-oa).normalized,Vector3.up);
                for(int i=0;i<4;i++)Beam(top[i],top[(i+1)%4],.135f,Silver,41,4);
                // Lobby tucked into the notch between the two main galleries.
                WindowBlock(-1.13f,-41.12f,9.4f,32.8f,-.14f,11.57f,0x64787f,3,6,13,3);
                Box(9.6f,33,11.57f,11.92f,Silver,41,-1.13f,-41.12f);
                Wall(Vector3.Lerp(od,oa,.21f),Vector3.Lerp(od,oa,.91f),9,10.95f,0x4c626e,3,5,1,.06f);
                Door(2.8f,-59.84f,5.55f,0,4.12f,Iron,3);
                Box(12.45f,4.78f,4.75f,5.16f,Silver,41,1.2f,-59.04f);
                if(!far){
                    Line(oa+Y(4.6f),ob+Y(4.6f),.51f,.33f,0x647378,41);
                    for(int j=0;j<=30;j++){
                        var p=Vector3.Lerp(oa,ob,j/30f)+edge*.15f;
                        Beam(p+Y(j%2==0?.05f:4.75f),p+Y(14.61f),.063f,0x7a9198,41,4);
                    }
                    for(int k=0;k<6;k++)Beam(V(-4.4f+k*2.17f,4.78f,-61.18f),V(-3.3f+k*2.17f,4.78f,-61.18f),.078f,Glow,5,4);
                    // The entrance windscreen and a free glass return.
                    for(int s=-1;s<=1;s+=2){
                        var p=V(2.8f+s*3.51f,.08f,-59.14f);
                        var v=V(2.8f+s*3.95f,.08f,-61.35f);
                        Clear(p,v,v+Y(4.74f),p+Y(4.74f));
                        Beam(v,v+Y(4.71f),.1f,Iron,41,4);
                    }
                }
            }

            public void Music(){
                const int Copper=0x69968b,Flash=0x88a99a,Deep=0x407066,SteelBlue=0x526e76;
                // Two intersecting alignments, with a low glass lantern round
                // the concert hall and a taller northern wing of Nordic Green.
                var foyer=new[]{P(-41,-34),P(-39,-21),P(-23,-19),P(3,19),P(41,12),P(30,-47)};
                var school=new[]{P(-31,-22),P(-40,9),P(-41,26),P(30,47),P(25,15),P(16,-30)};
                void Volume(Vector3[] path,float baseY,float hi,bool green){
                    for(int i=0;i<path.Length;i++){
                        var a=path[i];var b=path[(i+1)%path.Length];
                        float dist=(a-b).magnitude;
                        int bays=Math.Max(2,(int)(dist/1.85f));
                        var norm=Vector3.Cross((b-a).normalized,Vector3.up);
                        Wall(a,b,baseY,.51f,0x646769,43);
                        Wall(a,b,.51f,green?6.3f:hi-.65f,SteelBlue,3,bays,green?1:3);
                        if(green){
                            Wall(a,b,6.3f,hi-.35f,Copper,42);
                            for(int k=0;k<3;k++){
                                var start=Vector3.Lerp(a,b,.085f+.107f*(k%2));
                                var end=Vector3.Lerp(a,b,.806f+.12f*(k%2));
                                Wall(start,end,7.5f+k*3.92f,9.9f+k*3.92f,0x405e64,4,Math.Max(1,bays-4),1,.048f);
                            }
                        }
                        Wall(a,b,hi-(green?.35f:.65f),hi,green?Flash:Iron,41);
                        Triangle(V(green?-2:6,hi,green?4:-17),a+Y(hi),b+Y(hi),green?0x768580:0x758389,40);
                        if(!far){
                            for(int j=0;j<bays;j++){
                                var point=Vector3.Lerp(a,b,(float)j/bays)+norm*.12f;
                                if(green){
                                    int tint=(i*5+j)%3==0?Deep:(j%2==0?Copper:Flash);
                                    Beam(point+Y(6.27f),point+Y(hi-.24f),j%4==0?.23f:.12f,tint,42,4);
                                    if(j%4==0)Beam(point+Y(.02f),point+Y(6.31f),.21f,Concrete,43,4);
                                }else Beam(point+Y(.5f),point+Y(hi-.6f),.086f,Steel,41,4);
                            }
                            for(int k=0;k<(green?1:3);k++){
                                var p=Y(green?6.3f:3.8f+3.33f*k);
                                Line(a+p,b+p,.42f,.13f,green?Flash:Iron,41);
                            }
                        }
                    }
                }
                Volume(foyer,-.18f,13.34f,false);
                Volume(school,-.22f,19.24f,true);
                // Projecting acoustic shell and the pleated copper rain screen.
                var hall=new[]{P(-24,-16),P(-25,21),P(-7,29),P(18,25),P(11,-21)};
                for(int i=0;i<hall.Length;i++){
                    var a=hall[i];var b=hall[(i+1)%hall.Length];
                    Wall(a,b,19.12f,24.9f,Deep,40);
                    Wall(a,b,24.9f,26,Copper,42);
                    Triangle(V(-3,26,4),a+Y(26),b+Y(26),0x7e827a,40);
                    if(far)continue;
                    int count=(int)((b-a).magnitude/1.25f);
                    var dir=Vector3.Cross((b-a).normalized,Vector3.up);
                    for(int j=0;j<count;j++){
                        var p=Vector3.Lerp(a,b,j/(float)count)+dir*.13f;
                        var q=Vector3.Lerp(a,b,(j+.8f)/count)+dir*.24f;
                        Wall(p,q,19.27f,24.9f,j%2==0?Copper:Flash,42);
                    }
                    Beam(a+Y(26),b+Y(26),.09f,Flash,41,4);
                }
                // Street-side stair, glazed wind lobby and sloping entry canopy.
                Box(5,18,-.2f,4.55f,Concrete,43,-41.9f,16.35f);
                Steps(-42.13f,-8.4f,4.9f,15.84f,0,4.55f,27,Concrete);
                Box(5.7f,15.7f,8.3f,8.71f,Copper,42,-42.15f,17.35f);
                for(int s=-1;s<=1;s+=2){
                    float z=17.35f+s*7.2f;
                    Beam(V(-44.4f,4.53f,z),V(-44.4f,8.33f,z),.17f,Steel,41,5);
                    Clear(V(-44.4f,4.55f,z),V(-40,4.55f,z),V(-40,8.3f,z),V(-44.4f,8.3f,z));
                }
                if(far)return;
                var u=Vector3.Lerp(foyer[5],foyer[0],.35f);var v=Vector3.Lerp(foyer[5],foyer[0],.58f);
                var d=Vector3.Cross((v-u).normalized,Vector3.up);
                Line(u+d*.87f+Y(5.1f),v+d*.87f+Y(5.1f),3.43f,.34f,Iron,41);
                Line(u+d*2.22f+Y(5.07f),v+d*2.22f+Y(5.07f),.11f,.09f,Glow,5);
                Wall(u,v,.08f,4.95f,0x3d535c,3,8,1,.18f);
                for(int i=0;i<=4;i++){
                    var p=Vector3.Lerp(u,v,i*.25f)+d*2;
                    Beam(p-Y(.08f),p+Y(5.16f),.12f,Steel,41,5);
                    if(i%2==0)Clear(p,p-d*2,p-d*2+Y(5.14f),p+Y(5.14f));
                }
            }

            public void Opera(){
                const int Tile=0xebeae3,Joint=0xc8cecd,Blue=0x435c68;
                // Parallel service bars behind the stage, rehearsal studios
                // to the north and a stepped public facade towards the lake.
                void Bar(float x,float z,float w,float d,float h,int nx,int nz,int floors){
                    Box(w,d,-.21f,1,Concrete,43,x,z);
                    WindowBlock(x,z,w-.12f,d-.12f,1,h-1.44f,Tile,2,nx,nz,floors);
                    Box(w,d,h-1.44f,h-.22f,Tile,42,x,z);
                    Box(w+.11f,d+.11f,h-.22f,h,0x859091,40,x,z);
                    if(!far)for(int j=1;j<floors;j++){
                        float y=1+(h-2.44f)*j/floors;
                        for(int s=-1;s<=1;s+=2){
                            Box(.29f,d,y-.31f,y+.34f,Tile,42,x+s*w/2,z);
                            Box(w,.27f,y-.31f,y+.34f,Tile,42,x,z+s*d/2);
                        }
                    }
                }
                Bar(-32.4f,-6,12.45f,45.64f,12.8f,4,15,3);
                Bar(-19,0,15.6f,105.6f,18.6f,5,33,4);
                Bar(-8,45.2f,23.7f,23.85f,17.5f,7,8,3);
                Bar(8.37f,45.7f,11.24f,32.58f,13.6f,3,9,3);
                Bar(22,29.1f,15.89f,21.5f,16.7f,5,6,3);
                Bar(-11.1f,-43,31.7f,33.4f,15,10,11,3);
                Bar(8.2f,-37.85f,8,25.4f,12.2f,3,8,2);
                Bar(-8.4f,-61.9f,21.2f,5.87f,7.86f,7,2,2);
                if(!far){
                    // Horizontal strips between the white tile bands.
                    for(int i=0;i<3;i++){
                        float y=2.1f+3.45f*i;
                        Wall(P(-38.66f,-25),P(-38.66f,15),y,y+1.31f,Blue,4,19);
                        Wall(P(-26.87f,20),P(-26.87f,49),y,y+1.39f,Blue,4,13);
                        Wall(P(1,-59.74f),P(-22,-59.74f),y+.66f,y+2.18f,Blue,4,12);
                        Wall(P(-19.1f,57.21f),P(2.87f,57.21f),y+.81f,y+2.34f,Blue,4,10);
                    }
                    for(int i=0;i<7;i++)Box(.44f,.18f,1.2f,13,Tile,42,-19.1f+i*3.62f,57.26f);
                }
                // Public foyer in front of the auditorium. The tall glass wall
                // bends outwards between the tiled flanks.
                Box(36.7f,61,-.25f,13.2f,Tile,42,.53f,-1);
                Box(27,48,13.17f,20.58f,Joint,42,1.6f,2);
                Box(27.17f,48.15f,20.58f,21.04f,0x939c9d,40,1.6f,2);
                Box(22,81,-.24f,1.47f,Concrete,43,27.7f,-.9f);
                Box(21.7f,80.7f,1.46f,4.82f,0x616f74,40,27.72f,-.9f);
                int n=far?6:20;
                Vector3 Curve(float t,float y)=>V(28.4f+7.42f*(1-t*t),y,1.2f-19*t);
                for(int i=0;i<n;i++){
                    float a=-1+2f*i/n,b=-1+2f*(i+1)/n;
                    var p=Curve(a,0);var q=Curve(b,0);
                    Wall(p,q,4.75f,16.5f,Blue,3,far?4:2,3);
                    Wall(p,q,16.5f,20.9f,Tile,42);
                    Wall(p,q,20.9f,21.43f,Joint,41);
                    Quad(p+Y(21.43f),q+Y(21.43f),V(13.68f,21.43f,q.z),V(13.68f,21.43f,p.z),0x87969a,40);
                    if(!far){
                        Beam(p+Y(4.75f),p+Y(16.5f),.092f,Tile,41,4);
                        for(int j=0;j<4;j++){
                            float y=4.75f+3.92f*j;
                            Beam(p+Y(y),q+Y(y),.13f,Tile,41,4);
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    var p=Curve(s,0);var q=V(13.68f,0,p.z);
                    Wall(p,q,4.76f,21.43f,Tile,42);
                    Box(10.51f,18.12f,4.8f,14.61f,Tile,42,23.63f,s*27.31f);
                    Wall(P(28.91f,s*27.31f+7),P(28.91f,s*27.31f-7),7.6f,12.1f,Blue,3,9);
                    if(!far){
                        Clear(V(38.4f,4.8f,s*37),V(38.4f,4.8f,s*15),V(38.4f,6,s*15),V(38.4f,6,s*37));
                        Beam(V(38.4f,6,s*37),V(38.4f,6,s*15),.083f,Steel,41,4);
                    }
                }
                // White tiled fly tower with rounded nose and upper plant screen.
                var shell=new[]{P(-22,18),P(2,18),P(5,13),P(6,2),P(3,-12),P(-22,-12)};
                for(int i=0;i<shell.Length;i++){
                    var p=shell[i];var q=shell[(i+1)%shell.Length];
                    Wall(p,q,18.32f,34.26f,Tile,42);
                    Wall(p,q,34.26f,35.88f,0x849094,40);
                    Wall(p,q,35.88f,36.46f,Tile,42);
                    Triangle(V(-7,36.46f,2),p+Y(36.46f),q+Y(36.46f),Joint,40);
                    if(!far)for(int j=1;j<=3;j++)Line(p+Y(21+j*3.42f),q+Y(21+j*3.42f),.15f,.08f,Joint,42);
                }
                Box(19,23,36.43f,37.82f,0x899392,40,-9.1f,3);
                Box(20,5,5.66f,6.14f,Tile,42,-9.4f,-62.83f);
                Door(-8.4f,-64.93f,8.91f,.09f,4.72f,Blue,4);
                Wall(P(38.74f,35),P(38.74f,-38),.65f,4.25f,0x72878c,3,36);
                for(int j=0;j<4;j++)Box(1.88f,14.6f,37.81f,38,Joint,41,-15.31f+4*j,3);
                if(!far){
                    for(int j=0;j<16;j++){
                        Box(.52f,.62f,-.26f,4.68f,Tile,43,38.77f,-38.55f+j*4.88f);
                        Box(.17f,.57f,4.39f,4.52f,Glow,5,38.9f,-36.21f+j*4.88f);
                    }
                }
            }

            public void Finlandia(){
                const int Marble=0xeceae2,Shadow=0x3f484a,Roof=0x717c79;
                // The shoreline wall and park wall diverge. Each pair of
                // stations defines a separate slice, including the indented
                // congress rooms and the two diagonal end walls.
                var west=new[]{P(-7,-88),P(-3,-78),P(-5,-73),P(-1,-64),P(-3,-60),P(2,-57),P(1,-52),
                    P(3,-48),P(1,-36),P(3,-31),P(-2,-14),P(-6,-9),P(-14,-7),P(-17,-2),
                    P(-21,0),P(-25,22),P(-29,43),P(-33,65)};
                var east=new[]{P(19,-100),P(21,-86),P(22,-76),P(24,-66),P(24,-61),P(25,-55),
                    P(22,-51),P(22,-47),P(22,-36),P(24,-32),P(25,-17),P(25.6f,-10),P(25.92f,-5),
                    P(26.28f,0),P(26.66f,5),P(28,24),P(30,47),P(33,100)};
                void Facade(Vector3 a,Vector3 b,bool lake,bool end){
                    float length=(b-a).magnitude;
                    int bays=Math.Max(1,(int)(length/1.7f));
                    var normal=Vector3.Cross((b-a).normalized,Vector3.up);
                    Wall(a,b,-.2f,.61f,Shadow,34);
                    Wall(a,b,.61f,4.25f,0x54747d,3,bays);
                    Wall(a,b,4.25f,5.13f,Marble,42);
                    Wall(a,b,5.13f,10.24f,Marble,42);
                    Wall(a,b,10.24f,11.25f,Marble,42);
                    if(!end){
                        float low=lake?5.69f:5.25f;
                        var p=Vector3.Lerp(a,b,.045f);var q=Vector3.Lerp(a,b,.956f);
                        Wall(p,q,low,lake?8.31f:9.96f,Shadow,3,bays,1,.075f);
                        if(!far){
                            for(int j=0;j<=bays;j++){
                                var d=Vector3.Lerp(p,q,(float)j/bays)+normal*.19f;
                                Beam(d+Y(low-.14f),d+Y(lake?8.52f:10.18f),lake?.25f:.097f,Marble,42,4);
                            }
                        }
                    }
                    if(far)return;
                    Line(a+Y(11.22f),b+Y(11.22f),.46f,.14f,Shadow,41);
                    if(lake){
                        int piers=Math.Max(1,(int)(length/5.8f));
                        Line(a+normal*1.41f+Y(4.17f),b+normal*1.41f+Y(4.17f),3.2f,.42f,Marble,42);
                        for(int i=0;i<piers;i++){
                            var d=Vector3.Lerp(a,b,(i+.5f)/piers)+normal*2.24f;
                            Beam(d-Y(.16f),d+Y(4.21f),.27f,Shadow,34,6);
                            Beam(d+Y(4.1f),d+Y(4.23f),.33f,Glow,5,6);
                        }
                    }
                }
                for(int i=0;i<west.Length-1;i++){
                    int j=i+1;
                    Facade(west[i],west[j],false,false);
                    Facade(east[j],east[i],true,false);
                    var cap=Y(11.25f);
                    Quad(west[i]+cap,west[j]+cap,east[j]+cap,east[i]+cap,Roof,40);
                }
                Facade(east[0],west[0],false,true);Facade(west[17],east[17],false,true);
                // Asymmetrical fan of the main hall and its flying upstand.
                // Triangulate toward the high point so all pitches drain out.
                var hall=new[]{V(-25,19.3f,62),V(14,24,84),V(22,23,73),V(17,22.3f,69),
                    V(22,22.5f,68),V(23,21.5f,54),V(18,21.6f,54),V(17,21.5f,51),
                    V(19,21,50),V(17,20.4f,41),V(13,20,39),V(-22,17.4f,44)};
                var peak=V(-2,23.86f,60);
                for(int i=0;i<hall.Length;i++){
                    var a=hall[i];var b=hall[(i+1)%hall.Length];
                    var p=V(a.x,11.08f,a.z);var q=V(b.x,11.08f,b.z);
                    Quad(p,q,b,a,Marble,42);
                    Triangle(peak,a,b,Roof,40);
                    if(i==0 || i==10){
                        int count=i==0?22:16;
                        Wall(p-Y(11.08f),q-Y(11.08f),12.36f,14.45f,Shadow,4,count,1,.11f);
                        if(!far)for(int j=0;j<=count;j++){
                            var u=Vector3.Lerp(p,q,j/(float)count);var d=Vector3.Cross((b-a).normalized,Vector3.up)*.27f;
                            Beam(u+Y(.96f)+d,u+Y(3.69f)+d,.245f,Marble,42,4);
                        }
                    }
                    if(!far)Beam(a-Y(.05f),b-Y(.05f),.095f,Shadow,41,4);
                }
                if(!far){
                    // Daylight strips interrupt the broad flat congress roof.
                    for(int i=0;i<3;i++){
                        float x=6.4f+i*4.17f;
                        Box(1.92f,19.6f,11.22f,11.61f,Marble,42,x,-72);
                        Box(1.56f,19.2f,11.61f,11.81f,Sea,41,x,-72);
                        for(int j=-2;j<=2;j++)Box(1.76f,.11f,11.78f,11.94f,Steel,41,x,-72+3.55f*j);
                    }
                    for(int i=0;i<2;i++){
                        var p=V(6.12f+i*7.9f,4.33f,-91.71f-i*3.6f);
                        var q=p+V(2.76f,0,-1.3f);
                        Line(p,q,2.4f,.26f,Marble,42);
                    }
                }
                // Chamber music room and a glazed stair along the lower lake front.
                var room=new[]{P(-14,-7),P(-19,8),P(-13,14),P(3,15),P(4,-4)};
                for(int i=0;i<room.Length;i++){
                    var a=room[i];var b=room[(i+1)%room.Length];
                    Wall(a,b,11.08f,15.25f,Marble,42);
                    Triangle(V(-6,15.25f,4),a+Y(15.25f),b+Y(15.25f),Roof,40);
                }
                var l=V(26.91f,4.5f,7);var r=V(28.6f,4.5f,29);
                var projection=V(2.35f,0,-.19f);
                Quad(l,r,r+projection,l+projection,Marble,42);
                Quad(l+Y(1.25f),r+Y(8.6f),r+projection+Y(8.6f),l+projection+Y(1.25f),Marble,42);
                Clear(r+projection,l+projection,l+projection+Y(1.25f),r+projection+Y(8.6f));
                Clear(r,r+projection,r+projection+Y(8.6f),r+Y(8.6f));
                if(!far){
                    for(int i=0;i<25;i++){
                        var p=Vector3.Lerp(l,r,i/25f);
                        Box(2.5f,.91f,p.y,p.y+.17f+i*.265f,Marble,34,p.x+1,p.z);
                        if(i%3==0)Beam(p+projection,p+projection+Y(1.25f+i*.294f),.081f,Shadow,41,4);
                    }
                    // Park entrance terrace with a fan of sheltered stairs.
                    var a=P(-33,65);var b=P(-21,0);var v=P(-4.8f,-.9f);
                    Quad(a+Y(4.4f),b+Y(4.4f),b+v+Y(4.4f),a+v+Y(4.4f),Concrete,43);
                    Wall(b+v,a+v,-.13f,4.4f,0x737772,34);

                    Quad(a,a+v,a+v+Y(4.4f),a+Y(4.4f),Concrete,43);
                    Quad(b+v,b,b+Y(4.4f),b+v+Y(4.4f),Concrete,43);
                    Steps(-23.42f,-11,4.5f,11.13f,.05f,4.42f,22,Concrete);
                    Line(P(-26,16)+Y(8.2f),P(-28.7f,30)+Y(8.2f),5.6f,.26f,Marble,42);
                    for(int j=0;j<5;j++){
                        var p=V(-26.67f-.61f*j,4.37f,17.05f+3.03f*j);
                        Beam(p,p+Y(3.87f),.15f,Shadow,41,5);
                    }
                }
            }

        }
    }
}
