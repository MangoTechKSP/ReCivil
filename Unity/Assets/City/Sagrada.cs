using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // The apse is on the positive X axis. The two transept portals face
        // Marina (-Z) and Sardenya (+Z). The Glory front remains unfinished.
        const int GaStone=0xc3ae8d,GaSand=0xd4c5a9,GaRust=0x99816c,GaCool=0x92897e,
            GaDark=0x483f3b,GaPale=0xefe5d0,GaTeal=0x529b9a,GaGold=0xf4bd54;
        void EuGaudi(){
            int first=m.V.Count;
            GaBasilica();
            GaWest();
            GaVestryWalls();
            GaClerestory();
            foreach(int side in new[]{-1,1}){
                bool east=side<0;
                var centres=east?new[]{-8.7f,-1.4f,14f,21.6f}:new[]{-7.9f,-.7f,13.3f,20.5f};
                for(int i=0;i<4;i++){
                    bool inner=i==1 || i==2;
                    float x=centres[i];
                    GaBelfry(x,east?-34.1f:36.3f,east,inner,
                        east?(inner?107:98.5f):(inner?112:107));
                }
                GaTransept(side);
                var start=origin;
                origin=World(V(0,0,side*(east?6.1f:8.3f)));
                GaPortal(side);
                origin=start;
                for(int k=-1;k<=1;k+=2){
                    float x=6.5f+11.3f*k,z=11.3f*side;
                    GaLantern(x,z,8,56,119.7f,5.22f);
                    GaEmblem(x,z,side,k);
                    Beam(V(6.5f,84.6f,0),V(x,84.6f,z),1.11f,GaSand,34,far?4:8);
                }
            }
            GaLantern(6.5f,0,12,69,155.5f,9.12f);
            GaLantern(30,0,14,52,126,9);
            GaCrown();
            // Shared night circuit. Let the light fade between the stone ledges.
            // These weights survive mesh splitting, load shedding and repair.
            for(int v=first;v<m.V.Count;v++){
                int style=m.Surface(v);
                float y=(m.V[v].y-origin.y)/factor;
                if(style==31){
                    float glow=y>154?.89f:y>119?.64f:y>53?.46f:y>27?.58f:.49f;
                    float arch=.81f+.19f*Mathf.Cos(.091f*y);
                    m.SetLamp(v,(byte)(255*glow*arch));
                }else if(style==5 && y<60)m.SetLamp(v,109);
            }
        }

        void GaFold(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int stone,int kind=0){
            m.Tri(World(a),World(b),World(c),stone,kind);
            m.Tri(World(a),World(c),World(d),stone,kind);
        }
        // The Nativity towers start square. The Passion side changes from
        // a diamond to an oval. The raked slats leave real gaps between ribs.
        void GaBelfry(float x,float z,bool east,bool inner,float h){
            int ribs=east?12:14;
            int stone=east?0xb59a74:0xb49880;
            float width=east?3.55f:3.46f;
            float foot=inner?41.5f:37.5f,top=h-17.8f;
            Vector3 Section(float a,float y,float shrink=0){
                float t=Mathf.Clamp01((y-foot)/(top-foot));
                float r=width*Mathf.Sqrt(1-.876f*t*t)-shrink;
                float u=Mathf.Cos(a),v=Mathf.Sin(a);
                float square=1/Mathf.Max(Mathf.Abs(u),Mathf.Abs(v));
                float rhomb=1.22f/(Mathf.Abs(u)+Mathf.Abs(v));
                float f=Mathf.Lerp(east?square:rhomb,1,Mathf.Clamp01((y-foot+14)/17));
                return V(x+u*r*f,y,z+v*r*f*(east?1:.89f));
            }
            float step=-2*Mathf.PI/ribs;
            int bands=far?4:8;
            for(int i=0;i<ribs;i++){
                float a=i*step,b=(i+1)*step;
                var low=Section(a,-1.7f);var right=Section(b,-1.7f);
                var ledge=Section(a,foot-14);var next=Section(b,foot-14);
                Quad(low,right,next,ledge,stone,i%3==1?34:31);
                GaFold(ledge,next,Section(b,foot-1.4f,.48f),Section(a,foot-1.4f,.48f),GaDark);
                if(!far){
                    Beam(ledge,Section(a,foot-.9f),.39f,GaStone,34,5);
                    Beam(Section(a,foot-.85f),Section(b,foot-.85f),.41f,GaSand,34,5);
                }
                for(int m0=0;m0<bands;m0++){
                    float l=Mathf.Lerp(foot-1.35f,top,m0/(float)bands);
                    float t=Mathf.Lerp(foot-1.35f,top,(m0+1f)/bands);
                    if(far)GaFold(Section(a,l,.21f),Section(b,l,.21f),Section(b,t,.21f),Section(a,t,.21f),GaRust,34);
                    else{
                        float half=.166f*step;
                        var p=Section(a-half,l);var q=Section(a+half,l);
                        var r=Section(a+half,t);var u=Section(a-half,t);
                        if(m0==0)GaFold(p,q,r,u,i%3==0?GaSand:stone,31);
                        else Quad(p,q,r,u,i%3==0?GaSand:stone,31);
                        Quad(q,Section(a+half,l,.49f),Section(a+half,t,.49f),r,GaRust);
                        Quad(Section(a-half,l,.49f),p,u,Section(a-half,t,.49f),GaRust);
                    }
                }
                if(far){
                    Beam(Section(a,foot),Section(a,foot+(top-foot)*.7f),.21f,GaSand,0,3);
                    Beam(Section(a,foot+(top-foot)*.7f),Section(a,top),.145f,GaSand,0,3);
                }else{
                    int slats=inner?26:24;
                    for(int j=0;j<slats;j++){
                        float y=Mathf.Lerp(foot,top-1.25f,j/(float)(slats-1));
                        float lo=a+step*.105f,hi=b-step*.105f;
                        var p=Section(lo,y,.065f);var q=Section(hi,y,.065f);
                        var r=Section(hi,y+.29f,.065f);var u=Section(lo,y+.29f,.065f);
                        Quad(p,q,r,u,(j+i)%5==0?GaStone:stone,31);
                        Quad(u,r,Section(hi,y+.91f,.67f),Section(lo,y+.91f,.67f),GaSand,31);
                        Quad(Section(lo,y+.62f,.67f),Section(hi,y+.62f,.67f),q,p,GaRust);
                    }
                }
            }
            float collar=width*.36f;
            Drum(ribs,collar+.15f,1.62f,top-.42f,top+.64f,GaSand,31,x,z);
            Drum(ribs,1.62f,.79f,top+.62f,h-7,GaPale,31,x,z);
            Drum(8,1.31f,1.68f,h-9.1f,h-8.2f,0xbf6654,0,x,z);
            Drum(8,1.69f,.87f,h-8.2f,h-7.31f,GaGold,0,x,z);
            Drum(6,.74f,.8f,h-7.2f,h-4,GaTeal,0,x,z);
            int[] mosaic={0xb8533e,0x6abbb5,0xe8c24c,0xe7e1c9};
            for(int i=0;i<(far?4:8);i++){
                float a=i*Mathf.PI*(far?.5f:.25f);
                var p=V(x,h-3.25f,z)+Polar(1.77f,0,a);
                Beam(V(x,h-4.8f,z),p,.48f,mosaic[i%4],31,4);
                Beam(p,V(x,h-1.45f,z),.42f,mosaic[(i+1)%4],31,4);
                if(!far){
                    Beam(V(x,h-15,z)+Polar(1.49f,0,a),V(x,h-9,z)+Polar(1.04f,0,a),.115f,mosaic[(i+2)%4],0,4);
                    Drum(5,.5f,.32f,h-3.57f,h-2.92f,GaGold,0,p.x,p.z);
                }
            }
            Drum(6,.6f,.25f,h-4.4f,h,GaGold,31,x,z);
        }
        // The lantern panels fold between stone ridges. The bands do not
        // repeat the open louvers of the eight bell towers.
        void GaLantern(float x,float z,int ribs,float start,float top,float width){
            int courses=ribs==12?12:ribs==14?14:10;
            if(far)courses=5;
            int n=ribs*2;
            Vector3 Point(int i,float t){
                float v=Mathf.Clamp01(t);
                float radius=width*(1-.80f*v*v)*(i%2==0?1:.872f);
                return V(x,Mathf.Lerp(start,top,v),z)+Polar(radius,0,-2*Mathf.PI*i/n);
            }
            Drum(ribs,width*1.18f,width,36,start+.35f,GaStone,34,x,z);
            if(!far){
                for(int i=0;i<ribs;i++){
                    var v=Point(i*2,0)-V(x,start,z);
                    Beam(V(x,36,z)+v*1.18f,Point(i*2,0),.46f,GaSand,34,5);
                }
            }
            for(int j=0;j<courses;j++){
                float lo=j/(float)courses,hi=(j+1f)/courses;
                for(int k=0;k<n;k++){
                    var a=Point(k,lo);var b=Point(k+1,lo);
                    var c=Point(k+1,hi);var d=Point(k,hi);
                    int stone=(j+k*3)%7==2?0xc7b399:k%2==0?0xd2bd9d:0xb7a589;
                    Quad(a,b,c,d,stone,k%2==0?31:34);
                    if(far)continue;
                    if(k%2==0)Beam(a,d,.118f,GaPale,34,4);
                    var axis=Polar(1,0,-2*Mathf.PI*(k+.5f)/n);
                    var mid=(a+b+c+d)*.25f+axis*.094f;
                    var tip=(c+d)*.5f+axis*.094f;
                    var foot=(a+b)*.5f+axis*.094f;
                    var r=Vector3.Lerp(b,c,.35f)+axis*.094f;
                    var l=Vector3.Lerp(a,d,.35f)+axis*.094f;
                    var left=Vector3.Lerp(mid,l,.46f);var right=Vector3.Lerp(mid,r,.46f);
                    var up=Vector3.Lerp(mid,tip,.76f);var down=Vector3.Lerp(mid,foot,.88f);
                    Quad(down,right,up,left,j%3==1?0x67594a:0x5a554e);
                    if(j>courses-5){
                        Beam(left,up,.083f,GaPale,0,4);Beam(right,up,.083f,GaPale,0,4);
                        Beam(left,down,.061f,GaGold,0,4);Beam(right,down,.061f,GaGold,0,4);
                    }
                }
            }
            Drum(ribs,width*.22f,width*.17f,top-.55f,top+.13f,GaPale,34,x,z);
        }
        void GaCrown(){
            // The cross spans 13.5 m. The sloped returns at the end of each
            // arm change the reflected sky when viewed from the opposite side.
            const float x=6.5f;
            Drum(8,2.24f,1.39f,155.5f,162.75f,GaPale,31,x);
            Drum(8,1.39f,1.85f,162.75f,165.2f,0xf6f5ef,31,x);
            Drum(8,1.86f,1.13f,165.2f,172.5f,GaPale,31,x);
            for(int k=0;k<4;k++){
                float a=k*Mathf.PI*.5f+Mathf.PI*.25f;
                Vector3[] Face(float dist,float rad){
                    var ring=new Vector3[8];
                    for(int j=0;j<8;j++){
                        float b=-(j+.5f)*Mathf.PI/4;
                        ring[j]=V(x,164.35f+rad*Mathf.Sin(b),0)+Rotate(V(dist,0,rad*Mathf.Cos(b)),a);
                    }
                    return ring;
                }
                Loft(Face(1.04f,1.64f),Face(4.21f,1.18f),GaPale,31,false);
                Loft(Face(4.21f,1.18f),Face(6.75f,1.72f),0xf3f4ee,31);
                if(!far)Loft(Face(6.76f,1.49f),Face(6.78f,1.45f),0xdce9eb,5);
            }
            // Icosahedral vertices give twelve points distributed in 3D.
            const float phi=1.618034f;
            var centre=V(30,134.26f,0);
            Drum(12,1.81f,.61f,125,134.26f,0xdce8ec,34,30);
            for(int j=0;j<12;j++){
                float a=j*Mathf.PI/6;
                var root=V(30,125,0)+Polar(2.25f,0,a);
                Beam(root,centre,.14f,GaPale,34,4);
                var direction=V(0,(j&1)==0?1:-1,(j&2)==0?phi:-phi).normalized;
                if(j>=8)direction=V(direction.z,direction.x,direction.y);
                else if(j>=4)direction=V(direction.y,direction.z,direction.x);
                var up=centre+direction*4.397f;
                var t=Vector3.Cross(direction,Vector3.up).normalized;
                var b=Vector3.Cross(direction,t);
                var rootStar=centre+direction*.7f;
                for(int k=0;k<5;k++){
                    Vector3 Ray(int n)=>rootStar+(t*Mathf.Cos(n*Mathf.PI*.4f)+b*Mathf.Sin(n*Mathf.PI*.4f))*.91f;
                    m.Tri(World(Ray(k)),World(Ray(k+1)),World(up),k%2==0?0xd7f4ff:0xffedcc,5);
                }
            }
        }
        void GaTransept(int s){
            float wall=s<0?30.57f:32.54f;
            float depth=wall-19.35f;
            Box(35.2f,depth,-2.62f,24.06f,GaStone,34,6.5f,s*(wall+19.35f)*.5f);
            Box(23.32f,depth,24,36.06f,GaSand,34,6.5f,s*(wall+19.35f)*.5f);
            for(int j=-1;j<=1;j+=2){
                float edge=6.5f+j*17.1f;
                for(int i=0;i<4;i++){
                    float z=s*(20.91f+i*(depth-1.35f)/4);
                    Beam(V(edge,0,z),V(edge,25,z),.69f,GaPale,31,5);
                    Beam(V(edge,24,z),V(edge-j*5.98f,37.51f,z),.74f,GaSand,34,5);
                    if(!far){
                        Box(.56f,1.55f,3.06f,20.13f,GaDark,0,edge+j*.43f,z+s*1.36f);
                        Beam(V(edge+j*.73f,2.92f,z+s*1.36f),V(edge+j*.73f,20.01f,z+s*1.36f),.12f,GaSand,0,4);
                    }
                }
                float peak=6.5f+j*10.78f;
                var p=V(peak,49.06f,s*(wall-1.29f));
                Beam(V(edge,23.65f,s*wall),p,.89f,GaSand,31,5);
                Beam(p,V(peak,61.1f,s*11.3f),.81f,GaStone,34,5);
            }
            Loft(Rect(22.91f,depth,35.92f,6.5f,s*(wall+19.35f)*.5f),
                 Rect(9.28f,depth-2.1f,48.12f,6.5f,s*(wall+19.35f)*.5f),GaCool,36);
            var old=origin;
            origin=World(V(0,0,s*(wall+.22f)));
            GaRose(6.5f,32.88f,4.95f,s);
            origin=old;
        }

        void GaRose(float x,float y,float radius,int s,float z=0){
            int count=far || radius<1?12:24;
            Vector3 Disk(int i,float r,float lift){
                float a=2*Mathf.PI*i/count;
                return V(x+radius*r*Mathf.Cos(a),y+radius*r*Mathf.Sin(a),z+lift*s);
            }
            int[] colors={0x51899c,0xb77566,0x738f95,0xce9750,0x598995,0xae784c};
            for(int i=0;i<count;i++){
                var a=Disk(i,.91f,.01f);var b=Disk(i+1,.91f,.01f);
                var c=Disk(i,0,.01f);
                m.Tri(World(c),World(s>0?a:b),World(s>0?b:a),colors[i%6],5);
                Beam(Disk(i,1,.081f),Disk(i+1,1,.081f),Mathf.Min(.34f,radius*.13f),GaPale,31,5);
                if(far || radius<1)continue;
                Beam(Disk(i,.37f,.14f),Disk(i+1,.37f,.14f),.12f,GaGold,0,4);
                if(i%2==0)Beam(Disk(i,.06f,.16f),Disk(i,1,.16f),.11f,GaSand,0,4);
                else{
                    Beam(Disk(i,.96f,.12f),Disk(i-1,.37f,.12f),.083f,GaSand,0,4);
                    Beam(Disk(i,.96f,.12f),Disk(i+1,.37f,.12f),.083f,GaSand,0,4);
                }
            }
        }
        void GaPortico(float x,int s,float top,int bay){
            float z=s*32.08f;
            if(!far){
                for(int i=-2;i<=2;i++){
                    float x0=x+i*1.22f;
                    Box(.11f,.24f,.47f,8.95f,0x82745e,0,x0,z);
                    for(int j=0;j<5;j++){
                        float y=j*1.55f+1.15f;
                        Box(.82f,.23f,y-.38f,y+.4f,(j+i)%2==0?0x625646:0x4f5246,0,x0+.51f,z);
                        Beam(V(x0+.4f,y-.29f,z+s*.13f),V(x0+.67f,y+.23f,z+s*.13f),.053f,GaGold,0,4);
                    }
                }
                for(int j=0;j<5;j++)
                    Box(8.56f,.9f,-.05f,.49f-j*.095f,GaSand,34,x,z+s*(.48f+j*.71f));
            }
            float half=3.76f;
            for(int i=-1;i<=1;i+=2){
                float side=x+i*half;
                Beam(V(side,0,z),V(side,10,z),.36f,GaPale,31,5);
                var prev=V(side,9.91f,z);
                for(int k=1;k<=6;k++){
                    float t=k/6f;
                    var p=V(x+i*half*(1-t*t),9.91f+t*4.56f,z);
                    Beam(prev,p,.29f,GaSand,31,5);
                    prev=p;
                }
            }
            if(far)return;
            // Deep carved returns, ledges and groups of small stone figures.
            int stone=s<0?0xc0a582:0xd2c3af;
            for(int tier=0;tier<(bay==0?3:2);tier++){
                float y0=9.72f+tier*4.59f;
                int count=tier==0?5:tier==1?3:1;
                float slab=32.69f-tier*.32f;
                float rear=30.72f,lead=slab+.84f;
                Box(count*1.27f+1.23f,lead-rear,y0-.38f,y0,GaSand,31,x,s*(lead+rear)*.5f);
                for(int j=0;j<count;j++){
                    float u=x+(j-(count-1)*.5f)*1.16f;
                    float h=1.66f+.48f*Mathf.Cos(.77f*j+bay);
                    float q=s*(slab+.17f+.21f*Mathf.Sin(2.61f*j));
                    Drum(5,.54f,.32f,y0,y0+h,stone,31,u,q,.86f);
                    Ball(u,y0+h+.29f,q,.32f,.4f,GaSand,31,4);
                    Beam(V(u-.34f,y0+h*.81f,q),V(u+.16f,y0+h*.47f,q+s*.52f),.151f,GaSand,31,4);
                    Beam(V(u+.34f,y0+h*.87f,q),V(u+.23f,y0+h*.62f,q+s*.44f),.141f,GaSand,31,4);
                }
            }
            if(s>0 && bay==0){
                Beam(V(x,16,33.67f),V(x,25.78f,33.67f),.28f,GaCool,0,4);
                Beam(V(x-3.04f,23.48f,33.67f),V(x+3.04f,23.48f,33.67f),.28f,GaCool,0,4);
            }
        }

        void GaClerestory(){
            const int n=24;
            const float sill=24.6f,crown=37.5f;
            for(int i=-8;i<8;i++){
                float a=i*2*Mathf.PI/n,b=(i+1)*2*Mathf.PI/n;
                Vector3 Roof(float angle,float t)=>
                    V(28,Mathf.Lerp(sill,crown,t),0)+Polar(Mathf.Lerp(18.67f,12.69f,t),0,angle);
                var l=Roof(a,0);var r=Roof(b,0);var u=Roof(a,1);var v=Roof(b,1);
                Beam(l,u,.275f,GaSand,31,far?4:6);
                Beam(l,r,.34f,GaStone,34,far?4:6);
                Beam(u,v,.24f,GaPale,31,far?4:6);
                // A separate stone reveal surrounds each pointed light.
                var normal=Vector3.Cross(u-l,r-l).normalized;
                Vector3 Pane(float f,float h,float outwards)=>
                    Vector3.Lerp(Vector3.Lerp(l,u,h),Vector3.Lerp(r,v,h),f)+normal*outwards;
                var p=Pane(.18f,.21f,.077f);var q=Pane(.82f,.21f,.077f);
                var e=Pane(.18f,.63f,.077f);var d=Pane(.82f,.63f,.077f);
                var top=Pane(.5f,.88f,.077f);
                Quad(p,e,d,q,GaDark);
                m.Tri(World(e),World(top),World(d),GaDark);
                if(far)continue;
                for(int j=0;j<3;j++){
                    float f1=.225f+.2f*j,f2=f1+.145f,h=j==1?.77f:.64f;
                    Quad(Pane(f1,.255f,.114f),Pane(f1,h,.114f),Pane(f2,h,.114f),Pane(f2,.255f,.114f),
                        i<0?0x558394:0xc48f4c,(i+j)%3==0?5:0);
                }
                Beam(p,e,.137f,GaPale,31,5);Beam(e,top,.149f,GaPale,31,5);
                Beam(q,d,.137f,GaPale,31,5);Beam(d,top,.149f,GaPale,31,5);
                Beam(p,q,.146f,GaPale,0,4);
                for(int j=0;j<2;j++)
                    Beam(Pane(.20f,.39f+j*.13f,.162f),Pane(.80f,.39f+j*.13f,.162f),.063f,GaStone,0,4);
            }
        }

        void GaVestryWalls(){
            const float x=49.3f,z=30;
            var anchor=origin;float old=yaw;
            for(int d=0;d<4;d++){
                float a=d*Mathf.PI*.5f;
                origin=anchor+Rotate(V(x,0,z)*factor,old);
                yaw=old+a;
                float trim=d==1?2.09f:d==2?-2.09f:0;
                float length=18.73f-2*Mathf.Abs(trim)-(d%2==1?.85f:0);
                Box(length,.43f,.17f,.92f,GaRust,34,trim,9.21f);
                Box(length,.38f,6.85f,7.21f,GaSand,31,trim,9.29f);
                Box(length,.43f,10.91f,11.55f,GaSand,31,trim,9.28f);
                for(int j=-2;j<=2;j++){
                    float u=j*3.41f;
                    if(d==2 && j==2 || d==1 && j==-2)continue;
                    for(int i=-1;i<=1;i+=2){
                        Beam(V(u+i*1.5f,.66f,9.38f),V(u+i*1.48f,7.07f,9.38f),.153f,GaPale,31,4);
                        Beam(V(u+i*1.62f,6.99f,9.48f),V(u,10.98f,9.48f),.19f,GaSand,31,4);
                    }
                    Box(2.39f,.27f,1.48f,6.91f,GaDark,0,u,9.33f);
                    if(!far){
                        for(int i=-1;i<=1;i++){
                            Box(.574f,.11f,1.73f,6.62f,(j+d)%3==0?0x7c7156:0x586468,
                                (i+j+d)%3==0?5:0,u+i*.68f,9.51f);
                            Beam(V(u+i*.68f,6.68f,9.57f),V(u,7.71f,9.57f),.102f,GaStone,0,4);
                        }
                        GaRose(u,8.65f,.62f,1,9.47f);
                    }
                }
            }
            origin=anchor;yaw=old;
        }

        // The completed west sacristy uses a square plinth, twelve folded
        // sectors and a bronze finial. The eastern one remains unbuilt.
        void GaWest(){
            const float x=49.3f,z=30;
            int pink=0xd7b8a0,red=0x9c6154;
            var bottom=new[]{V(40,-2.25f,39.28f),V(58.57f,-2.25f,39.28f),V(58.57f,-2.25f,20.72f),
                V(44,-2.25f,20.72f),V(40,-2.25f,24.71f)};
            var level=new Vector3[5];
            for(int i=0;i<5;i++)level[i]=bottom[i]+V(0,13.7f,0);
            Loft(bottom,level,GaStone,34);
            Box(5.34f,6.2f,-1.92f,10.86f,GaStone,34,48.48f,18.1f);
            Drum(24,9.45f,9.31f,11.39f,15.3f,GaSand,31,x,z);
            for(int i=0;i<12;i++){
                float angle=-i*Mathf.PI/6;
                float step=-Mathf.PI/6;
                Vector3 Rib(float k,float t){
                    float radius=9.42f-7.99f*t*t;
                    return V(x,15.24f+t*21.12f,z)+Polar(radius,0,angle+k*step);
                }
                var p=V(x,12.9f,z)+Polar(9.37f,0,angle+step*.5f);
                var anchor=origin;float old=yaw;
                origin=World(p);yaw+=angle+step*.5f-Mathf.PI*.5f;
                GaRose(0,0,1.44f,1);
                origin=anchor;yaw=old;
                int bands=far?4:8;
                for(int j=0;j<bands;j++){
                    float a=j/(float)bands,b=(j+1f)/bands;
                    var u=Rib(0,a);var v=Rib(1,a);
                    var e=Rib(1,b);var f=Rib(0,b);
                    Quad(u,v,e,f,(i+j)%3==0?0xe0c8b1:pink,j%2==0?34:31);
                    if(far)continue;
                    var normal=Polar(1,0,angle+step*.5f);
                    var c=(u+v+e+f)*.25f+normal*.036f;
                    var l=Vector3.Lerp(c,u+normal*.04f,.56f);
                    var r=Vector3.Lerp(c,v+normal*.04f,.56f);
                    var up=Vector3.Lerp(c,(e+f)*.5f+normal*.04f,.82f);
                    m.Tri(World(l),World(r),World(up),j%4==1?0x6d8991:GaDark,j%4==1?5:0);
                    Beam(l,up,.076f,GaPale,0,4);
                    Beam(r,up,.076f,GaPale,0,4);
                    var band=Polar(.37f,0,angle);
                    Beam(u,u+band+V(0,.35f,0),.19f,pink,34,4);
                    Beam(u+band+V(0,.35f,0),f,.22f,j%2==0?red:GaStone,34,4);
                }
                var start=V(x,11.27f,z)+Polar(9.6f,0,angle);
                var peak=Rib(.5f,.14f);
                Beam(start,peak,.32f,GaPale,31,4);
                Beam(peak,V(x,11.27f,z)+Polar(9.6f,0,angle+step),.32f,GaPale,31,4);
            }
            Loft(Ring(8,1.54f,36.3f,.39f,1,x,z),Ring(8,1.93f,40.91f,.39f,1,x,z),GaSand,34);
            Drum(8,.48f,.14f,40.76f,42,0xa88a4a,39,x,z);
            for(int i=0;i<8;i++){
                Vector3 Point(int k)=>V(x+.5f*Mathf.Cos(k*Mathf.PI*.25f),42.4f+.5f*Mathf.Sin(k*Mathf.PI*.25f),z);
                Beam(Point(i),Point(i+1),.1f,GaGold,39,5);
            }
            Cloister(-39.8f,-13.9f,36.22f,6);
            Box(3.17f,7.36f,-2.4f,7.87f,GaStone,34,-12.54f,36.3f);
            Box(3.25f,7.44f,7.85f,8.11f,GaSand,31,-12.54f,36.3f);
            Cloister(22.55f,40.09f,36.69f,4);
            void Cloister(float lo,float hi,float centre,int bays){
                float size=(hi-lo)/bays;
                Box(hi-lo,7.22f,-2.65f,10.82f,GaStone,34,(hi+lo)*.5f,centre);
                for(int i=0;i<bays;i++){
                    float mid=lo+(i+.5f)*size;
                    Loft(Rect(size,7.23f,10.8f,mid,centre),
                        Rect(.34f,7.18f,15.02f,mid,centre),GaSand,34);
                    float front=centre+3.67f;
                    int n=far?1:4;
                    for(int j=0;j<n;j++){
                        for(int q=0;q<n-j;q++){
                            float u=mid+(q-(n-j-1)*.5f)*.806f,h=7.6f+j*.88f;
                            float r=far?1.17f:.317f;
                            if(far)h=9.1f;
                            var pos=V(u,h,front);
                            for(int k=0;k<8;k++){
                                Vector3 Eye(int t)=>pos+V(r*Mathf.Cos(t*Mathf.PI*.25f),r*Mathf.Sin(t*Mathf.PI*.25f),0);
                                m.Tri(World(pos),World(Eye(k)),World(Eye(k+1)),j==1?0x98794e:GaDark,j==1?5:0);
                            }
                        }
                    }
                    for(int j=-1;j<=1;j+=2){
                        Beam(V(mid+j*size*.5f,10.63f,front),V(mid,15.16f,front),.16f,GaPale,31,5);
                        Beam(V(mid+j*.76f,0,front),V(mid+j*.76f,6.78f,front),.21f,GaSand,31,5);
                    }
                    Drum(5,.25f,.09f,15,16,GaGold,39,mid,front);
                    Box(1.28f,.16f,.21f,6.4f,GaDark,0,mid,front);
                }
            }
        }

        void GaEmblem(float x,float z,int side,int k){
            // A winged sculpture rests on an open book. The four sculptures
            // remain silhouettes at flight scale.
            Drum(8,1.24f,1.65f,119.6f,122.1f,GaPale,34,x,z);
            for(int s=-1;s<=1;s+=2){
                var c=V(x,121.8f,z);
                var p=V(x+s*2.26f,122.71f,z);
                Beam(c,p,.32f,GaPale,0,4);
                var shoulder=V(x+s*1.21f,124.55f,z);
                var tip=V(x+s*1.7f,134.95f,z+.77f*side);
                for(int j=0;j<(far?2:7);j++){
                    float q=j/(far?2f:7f);
                    var bottom=shoulder+V(s*.52f*q,.29f*q,-side*1.35f*q);
                    var end=tip+V(s*1.26f*q,-5.5f*q,-side*1.31f*q);
                    Beam(bottom,end,far?.62f:.32f,j%2==0?GaPale:GaSand,31,4);
                }
            }
            Drum(6,1.14f,1.47f,122,125.45f,GaPale,31,x,z);
            Ball(x,125.45f,z+side*.85f,1.52f,1.63f,GaPale,31,far?4:6);
            if(side<0 && k>0){
                for(int d=-1;d<=1;d+=2){
                    var root=V(x+d*.86f,125.52f,z+side*.96f);
                    var hook=root+V(d*1.11f,.33f,0);
                    Beam(root,hook,.262f,GaPale,0,5);
                    Beam(hook,hook+V(d*.33f,1.18f,0),.162f,GaPale,0,4);
                }
            }else if(side>0 && k<0){
                Beam(V(x,125.8f,z+.64f),V(x,125.21f,z+3.48f),.49f,GaSand,0,5);
            }else if(k<0){
                for(int i=-2;i<=2;i++)Beam(V(x+i*.6f,125.6f,z),V(x+i*.76f,123.42f,z-1.24f),.38f,GaSand,0,4);
            }else{
                Drum(12,1.2f,1.06f,127.08f,127.35f,GaGold,0,x,z+.84f);
            }
        }
        void GaBasilica(){
            // 90 m nave and 60 m transept. The aisle runs on a 7.5 m grid.
            Box(66.25f,43,-2.42f,21.25f,GaStone,34,-11.87f);
            Box(62,25,21.13f,31.1f,GaSand,34,-10);
            Box(21,45.45f,20.8f,43.2f,GaStone,34,6.5f);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<4;i++){
                    float x=-36.8f+i*7.5f;
                    GaBay(x,21.61f*s,s,3.28f,2.8f,20.8f,0);
                    GaBay(x,12.61f*s,s,3.12f,22.9f,31.1f,1);
                    Beam(V(x-3.63f,1,s*22.91f),V(x-3.63f,23.11f,s*22.06f),.67f,GaSand,34,5);
                    Beam(V(x-3.63f,20.32f,s*22.11f),V(x-3.63f,30.88f,s*12.95f),.52f,GaPale,34,4);
                    var a=Rect(7.5f,8.98f,21.25f,x,s*17.01f);
                    var b=Rect(1.34f,1.21f,25.16f,x,s*16.49f);
                    Loft(a,b,i%2==0?0xad9f8c:GaCool,34);
                    GaFruit(x-3.64f,s*22.04f,22.28f,i);
                }
                for(int i=0;i<3;i++){
                    float x=-36.66f+i*10.53f;
                    Loft(Rect(10.6f,12.5f,31.01f,x,s*6.25f),Rect(3.3f,2.6f,39.5f,x,s*2.32f),GaCool,34);
                    Drum(8,1.83f,.57f,39.36f,43.82f,GaSand,34,x,s*2.32f);
                }
            }
            Drum(28,22.1f,21.55f,-2.35f,24.75f,GaStone,34,26.34f);
            Drum(24,18.67f,12.69f,24.6f,37.5f,GaSand,31,28);
            for(int i=-3;i<=3;i++){
                float a=i*Mathf.PI/7.3f;
                var centre=V(26.42f,0,0)+Polar(21.93f,0,a);
                Drum(8,3.33f,3.33f,-2.07f,19.82f,GaSand,31,centre.x,centre.z);
                Drum(8,3.52f,.39f,19.82f,28.44f,GaCool,34,centre.x,centre.z);
                Beam(centre+V(0,27.15f,0),centre+V(0,30.31f,0),.27f,GaGold,0,5);
                float old=yaw;var anchor=origin;
                origin=World(centre);yaw+=a-Mathf.PI*.5f;
                GaBay(0,3.43f,1,1.68f,5.3f,18.67f,0);
                origin=anchor;yaw=old;
            }
            // The partially built Glory side has a horizontal construction edge.
            for(int i=-2;i<=2;i++){
                float z=i*7.2f,top=29.4f-1.05f*Mathf.Abs(i);
                Box(6.8f,6.54f,-1,top,GaStone,31,-41.56f,z);
                Box(.28f,4.61f,.1f,13.9f,GaDark,0,-45.12f,z);
                if(!far){
                    for(int j=-1;j<=1;j++)
                        Beam(V(-45.41f,1,z+j*2.32f),V(-45.41f,14,z+j*2.32f),.18f,GaSand,0,4);
                    Box(.38f,6.37f,15.6f,16.09f,GaSand,34,-45.08f,z);
                    Box(.47f,6.41f,top-.28f,top+.08f,GaPale,34,-45.06f,z);
                }
            }
        }
        void GaFruit(float x,float z,float y,int i){
            Drum(6,.89f,.32f,y,y+6,GaSand,34,x,z);
            int fruit=i%2==0?0xeaad38:0x93aa5e;
            if(!far)for(int j=0;j<8;j++){
                var p=V(x,y+5.75f+j*.16f,z)+Polar(.57f,0,j*2.4f);
                Drum(6,.39f,.28f,p.y,p.y+.57f,j%3==0?0xbf6351:fruit,0,p.x,p.z);
            }
            Drum(6,.78f,.125f,y+5.68f,y+8,fruit,0,x,z);
        }
        void GaBay(float x,float z,int s,float w,float baseY,float top,int type){
            float h=top-baseY;
            var a=V(x-w,baseY,z);var b=V(x+w,baseY,z);
            var c=V(x+w,top-.38f,z);var d=V(x-w,top-.38f,z);
            if(s>0)Quad(a,b,c,d,GaDark);
            else Quad(b,a,d,c,GaDark);
            int count=far?1:type==1?3:4;
            for(int index=0;index<count;index++){
                float mid=x-w+(index+.5f)*2*w/count,r=w*.84f/count;
                float hi=baseY+h*(.70f+.11f*Mathf.Cos((mid-x)/w*1.84f));
                int n=s>0?index:index+2;
                int[] palette={0xdd8344,0xbd5740,0x9f7540,0x358494,0x46628d,0x528f7b};
                var p=V(mid-r,baseY+.45f,z+s*.056f);var q=V(mid+r,p.y,p.z);
                var l=V(p.x,hi,p.z);var j=V(q.x,hi,p.z);
                var head=V(mid,hi+h*.101f,p.z);
                int color=palette[n%palette.Length];
                if(s>0){Quad(p,q,j,l,color,5);m.Tri(World(l),World(j),World(head),color,5);}
                else {Quad(q,p,l,j,color,5);m.Tri(World(j),World(l),World(head),color,5);}
                if(far)continue;
                Beam(l,head,.084f,GaSand,0,4);
                Beam(j,head,.084f,GaSand,0,4);
                for(int k=1;k<=4;k++){
                    var left=Vector3.Lerp(p,l,k/5f);var right=Vector3.Lerp(q,j,k/5f);
                    Beam(left,right,.056f,GaCool,0,4);
                }
                var thick=V(0,0,s*.12f);
                Beam(p+thick,l+thick,.114f,GaPale,0,5);
                Beam(q+thick,j+thick,.114f,GaPale,0,5);
            }
        }
        void GaPortal(int s){
            bool east=s<0;
            int stone=east?0xb69d7c:0xe0d7c4;
            // The cypress and grotto porticoes face the sunrise. The lean,
            // bone-like colonnade and the pediment face the setting sun.
            for(int bay=-1;bay<=1;bay++){
                float x=6.5f+bay*10.17f;
                float tip=bay==0?24.35f:17.7f;
                Box(9.68f,7,-1.42f,tip,GaRust,34,x,27.32f*s);
                Box(7.21f,1.06f,.2f,9.6f,GaDark,0,x,31.22f*s);
                Box(6.63f,.36f,.25f,8.89f,east?0x455545:0x534638,0,x,31.88f*s);
                Beam(V(x,0,31.94f*s),V(x,8.91f,31.94f*s),.12f,GaSand,0,4);
                GaPortico(x,s,tip,bay);
                if(east)for(int j=-1;j<=1;j+=2){
                    var root=V(x+j*4.68f,0,34.71f*s);
                    var last=root;
                    for(int k=1;k<=9;k++){
                        float a=k/9f;
                        var p=V(x+j*4.68f*(1-a*a*a),tip*a,(34.71f-2.24f*a)*s);
                        Beam(last,p,1.01f-.44f*a,stone,31,far?4:7);
                        last=p;
                        if(far || k==9 && j>0)continue;
                        for(int t=0;t<3;t++){
                            float size=.32f+.48f*Mathf.Abs(Mathf.Cos(k*3.1f+t*1.93f+bay));
                            var off=V((t-1)*.62f,-1.23f+.46f*t,s*.54f);
                            var v=p+off;
                            Drum(5,size,.14f,v.y-size,v.y+size*1.92f,t==1?GaStone:GaRust,34,v.x,v.z);
                        }
                    }
                }
            }
            if(east){
                Drum(7,1.37f,.86f,20,30,GaStone,34,6.5f,-32.67f);
                for(int i=0;i<9;i++){
                    float y=27.08f+1.14f*i;
                    Drum(8,1.64f-i*.095f,.69f,y,y+2.42f,i%2==0?0x415f50:0x537557,0,6.5f,-32.71f);
                    if(!far)for(int k=0;k<3;k++){
                        var p=V(6.5f,y+.52f,-32.71f)+Polar(1.25f-i*.051f,0,k*2.094f+i*1.34f);
                        Beam(p+V(-.3f,.27f,0),p,.102f,GaPale,0,4);
                        Beam(p,p+V(.27f,.25f,0),.112f,GaPale,0,4);
                    }
                }
                Beam(V(6.5f,37.8f,-32.71f),V(6.5f,40.46f,-32.71f),.21f,GaGold);
                Beam(V(5.54f,39.44f,-32.71f),V(7.46f,39.44f,-32.71f),.18f,GaGold);
            }else{
                foreach(int d in new[]{-1,1}){
                    Vector3 Ridge(float u)=>V(6.5f+d*17.51f*u,35.56f-15.5f*u,34.6f);
                    Beam(Ridge(0),Ridge(1),.68f,stone,31,6);
                    Beam(V(6.5f,24.75f,35.5f),V(6.5f+d*17.61f,18.81f,34.63f),.66f,GaPale,34,6);
                    for(int k=0;k<9;k++){
                        float t=(k+.47f)/9;
                        var root=V(6.5f+d*17.29f*t,24.95f-6*t,35.5f);
                        Beam(root,Ridge(t*.958f),.24f,GaPale,31,far?4:6);
                    }
                    for(int i=0;i<3;i++){
                        float r=1.89f+i*7.22f;
                        var a=V(6.5f+d*r,0,35.3f);
                        var b=V(6.5f+d*(r*.82f+1.92f),21.06f-i*1.35f,34.91f);
                        Beam(a,b,.79f,stone,31,far?4:7);
                        Beam(Vector3.Lerp(a,b,.73f),b+V(-d*2.68f,2.28f,0),.49f,GaPale,34,6);
                    }
                }
            }
            for(int d=-1;d<=1;d+=2){
                var p=V(6.5f+d*4.58f,47.32f,s*27.82f);
                Beam(p,V(6.5f,51.69f,s*27.82f),.52f,GaSand,0,5);
                Beam(V(6.5f,36.52f,s*28.81f),p,.69f,GaSand,34,5);
            }
            Box(11.59f,2.01f,44.11f,45.17f,GaStone,34,6.5f,s*28.02f);
        }
    }
}
