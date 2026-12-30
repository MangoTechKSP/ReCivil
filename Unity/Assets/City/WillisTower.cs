using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void ChicagoTubes(){
            new WillisEnvelope(m,origin,yaw,glass,far,l.Height).Build();
        }

        // Nine 75-foot squares, indexed west to east from the south row.
        // Each number is the last full floor, not the next storey's datum.
        sealed class WillisEnvelope:Form {
            static readonly int[] Last={66,90,50,110,110,90,50,90,66};
            static readonly int[] Cuts={5,29,33,51,64,66,67,88,90,91,103,104,111};
            const float Tube=22.86f,Bay=Tube/5,Half=Tube*.5f,Roof=442.14f;
            const int Bronze=0x2a2b2b,Black=0x1a2025,Cap=0x42494d,PaleMetal=0xb5baba;
            readonly Batch clear;
            readonly bool distant;
            readonly float high;
            public WillisEnvelope(Batch model,Vector3 position,float angle,Batch panes,bool far,float height)
                :base(model,position,angle){clear=panes;distant=far;high=height;}
            // L103 glass floor at 1,353 feet. The two roof service levels
            // above the regular stack are represented in the roof screen.
            static float Y(int floor)=>floor>=111?Roof:20.3944f+4*(floor-5);
            static int Neighbour(int k,int side){
                switch(side){
                    case 0:return k<6?k+3:-1;
                    case 1:return k%3!=2?k+1:-1;
                    case 2:return k>=3?k-3:-1;
                    default:return k%3!=0?k-1:-1;
                }
            }
            void Gain(int first,byte amount){
                for(int i=first;i<m.V.Count;i++)m.SetLamp(i,amount);
            }
            void Light(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,byte gain){
                int first=m.V.Count;
                Quad(a,b,c,d,color,5);Gain(first,gain);
            }
            void Pane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color){
                if(distant || clear==null)Quad(a,b,c,d,a.y>400?0x556570:0x384751,16);
                else clear.Face(World(a),World(b),World(c),World(d),color,18);
            }
            public void Build(){
                float seed=m.Seed;
                Base();
                for(int k=0;k<9;k++){
                    int x=k%3-1,z=k/3-1;
                    var center=V(x*Tube,0,z*Tube);
                    var ring=Rect(Tube,Tube,0,center.x,center.z);
                    int top=Last[k]+1;
                    for(int i=0;i<4;i++){
                        int other=Neighbour(k,i);
                        int start=other<0?5:Last[other]+1;
                        if(start>=top)continue;
                        m.Seed=seed+131*i+17*k;
                        Wall(ring[i],ring[(i+1)%4],start,top,k,i);
                    }
                    m.Seed=seed;
                    Deck(k,center,Y(top));
                }
                Mast(-Tube,high,true);Mast(0,520.3f,false);
                m.Seed=seed;
            }

            void Wall(Vector3 a,Vector3 b,int start,int top,int k,int side){
                var axis=(b-a).normalized;
                var n=Vector3.Cross(axis,Vector3.up);
                Vector3 P(float x,float y,float d=0)=>a+axis*x+Vector3.up*y+n*d;
                void Strip(float lo,float hi,float depth,int color){
                    Quad(P(0,lo,depth),P(Tube,lo,depth),P(Tube,hi,depth),P(0,hi,depth),color,41);
                }
                bool ledge=k==3 && side==3;
                for(int j=0;j<Cuts.Length-1;j++){
                    int low=Cuts[j],high=Cuts[j+1];
                    if(low<start || low>=top)continue;
                    float bot=Y(low),cap=Y(high);
                    if(low==29 || low==64 || low==88 || low==104){
                        Strip(bot,cap,0,0x13191e);
                        if(low==104){
                            // Two glazed access strips interrupt the broad roof
                            // grilles, with an inset panel at each end.
                            Strip(bot+.5f,bot+6.46f,.18f,0x323b40);
                            Strip(cap-5.1f,cap-4.78f,.19f,0x535956);
                            for(int q=0;q<5;q++){
                                float x=Bay*q;
                                int tint=(q==0 || q==4)?0x485358:0x222a2e;
                                Quad(P(x,cap-4.76f,.18f),P(x+Bay,cap-4.76f,.18f),
                                    P(x+Bay,cap-.69f,.18f),P(x,cap-.69f,.18f),tint,16);
                                if(!distant){
                                    Quad(P(x+.42f,bot+.95f,.19f),P(x+Bay-.42f,bot+.95f,.19f),
                                        P(x+Bay-.42f,bot+6.12f,.19f),P(x+.42f,bot+6.12f,.19f),0x3d4a50,16);
                                    for(int s=1;s<3;s++){
                                        float u=x+s*Bay/3;
                                        Quad(P(u-.05f,bot+.48f,.212f),P(u+.05f,bot+.48f,.212f),
                                            P(u+.05f,bot+6.4f,.212f),P(u-.05f,bot+6.4f,.212f),Black,41);
                                    }
                                }
                            }
                        }
                        if(distant)continue;
                        // Dark mechanical grilles and the diagonals behind them.
                        for(int h=0;h<5;h++){
                            var l=P(h*Bay,bot+.09f,.052f);
                            var r=P((h+1)*Bay,cap-.09f,.052f);
                            Beam(l,r,.08f,0x32393e,41,4);
                            Beam(P((h+1)*Bay,bot+.09f,.052f),P(h*Bay,cap-.09f,.052f),.08f,0x292e32,41,4);
                        }
                        for(float y=bot+.12f;y<cap-.1f;y+=.39f)
                            Strip(y,y+.086f,.155f,0x272e34);
                        continue;
                    }
                    if(ledge && low==103){Balconies(a,axis,n);continue;}
                    // One physical five-foot pane maps to one shader bay.
                    // All three circuits share the same UV origin and seed.
                    for(int q=0;q<3;q++){
                        float x=q*Tube/3,xx=(q+1)*Tube/3;
                        int first=m.V.Count;
                        m.Face(World(P(x,bot)),World(P(xx,bot)),World(P(xx,cap)),World(P(x,cap)),
                            low==103?0x44515a:((k+side)&1)==0?0x2b3034:0x2d3030,
                            4,8.25f,3.9f*(high-low),3.9f*(low-5),8.25f*q);
                        Gain(first,low==103?(byte)233:(byte)(115+(23*k+37*side+29*q+37*j)%70));
                    }
                    if(distant)continue;
                    for(int f=low;f<high;f++){
                        float y=Y(f);
                        Strip(y,y+.71f,.05f,0x242a2f);
                        Strip(y+3.26f,y+4,.05f,0x21272b);
                        Strip(y+.65f,y+.72f,.112f,Cap);
                        Strip(y+3.25f,y+3.34f,.112f,Black);
                    }
                }
                float h0=Y(start),h1=Y(top);
                // Five structural bays per tube. The full column returns give
                // the aluminium face a different highlight at oblique angles.
                for(int p=0;p<15;p++){
                    bool column=p%3==0;
                    if(distant && !column)continue;
                    float x=p*Tube/15;
                    float width=p==0?.31f:column?.20f:.047f;
                    float depth=column?.31f:.135f;
                    float x0=x-width,x1=x+width;
                    if(p==0)x0=-.31f;
                    float cap=ledge && !column?Y(103):h1;
                    Quad(P(x0,h0,depth),P(x1,h0,depth),P(x1,cap,depth),P(x0,cap,depth),p==0?Black:Bronze,41);
                    if(distant || !column)continue;
                    foreach(int s in new[]{-1,1}){
                        float u=s<0?x0:x1;
                        Quad(P(u,h0),P(u,h0,depth),P(u,h1,depth),P(u,h1),s<0?Cap:0x14191e,41);
                    }
                }
                // The end may be an inside corner with no following facade.
                Quad(P(Tube-.22f,h0,.305f),P(Tube,h0,.305f),P(Tube,h1,.305f),P(Tube-.22f,h1,.305f),Black,41);
                Strip(h1-.43f,h1,.325f,Black);
            }

            void Balconies(Vector3 a,Vector3 axis,Vector3 n){
                float floor=Y(103),projection=1.31064f;
                Vector3 P(float x,float y,float d)=>a+axis*x+Vector3.up*(floor+y)+n*d;
                Quad(P(0,0,-1.81f),P(Tube,0,-1.81f),P(Tube,4,-1.81f),P(0,4,-1.81f),0x8e8472,41);
                Quad(P(0,0,0),P(Tube,0,0),P(Tube,0,-1.81f),P(0,0,-1.81f),Cap,41);
                Quad(P(0,3.54f,0),P(Tube,3.54f,0),P(Tube,3.54f,-1.81f),P(0,3.54f,-1.81f),PaleMetal,41);
                Quad(P(0,3.12f,0),P(Tube,3.12f,0),P(Tube,4,0),P(0,4,0),Black,41);
                for(int k=0;k<5;k++){
                    float x=(k+.5f)*Bay,l=x-1.524f,r=x+1.524f;
                    var a0=P(l,0,projection);var b0=P(r,0,projection);
                    var c=P(r,3.048f,projection);var d=P(l,3.048f,projection);
                    Pane(a0,b0,c,d,0x9eb6c4);
                    Pane(P(l,0,0),a0,d,P(l,3.048f,0),0x819aa6);
                    Pane(b0,P(r,0,0),P(r,3.048f,0),c,0x819aa6);
                    Pane(P(l,0,0),P(r,0,0),b0,a0,0x789ba9);
                    Pane(d,c,P(r,3.048f,0),P(l,3.048f,0),0x92a6b2);
                    Light(P(l,2.86f,-1.77f),P(r,2.86f,-1.77f),P(r,3.13f,-1.77f),P(l,3.13f,-1.77f),0xe6d6b4,138);
                    Quad(P(l,.24f,-1.75f),P(r,.24f,-1.75f),P(r,2.82f,-1.75f),P(l,2.82f,-1.75f),0x344046,16);
                    if(!distant){
                        Beam(P(l,2.8f,-1.41f),P(r,2.8f,-1.41f),.06f,Black,41,4);
                        Beam(P(l+.26f,.04f,-1.28f),P(l+.26f,2.81f,-1.28f),.07f,Cap,41,4);
                        Beam(P(r-.26f,.04f,-1.28f),P(r-.26f,2.81f,-1.28f),.07f,Cap,41,4);
                        Light(P(l+.22f,2.47f,-1.31f),P(r-.22f,2.47f,-1.31f),
                            P(r-.22f,2.55f,-1.31f),P(l+.22f,2.55f,-1.31f),0xffe1b5,137);
                    }
                    foreach(int s in new[]{-1,1}){
                        float u=s<0?l:r,v=s<0?k*Bay:(k+1)*Bay;
                        Quad(P(u,0,.032f),P(v,0,.032f),P(v,3.13f,.032f),P(u,3.13f,.032f),Cap,18);
                        if(!distant){
                            Beam(P(u,0,projection),P(u,3.048f,projection),.026f,0x8ca7aa,41,4);
                            Beam(P(u,3.08f,-.12f),P(u,3.08f,projection+.09f),.079f,Black,41,4);
                            Beam(P(u,0,0),P(u,0,projection),.048f,0x95b4bb,41,4);
                        }
                    }
                    Beam(d,c,.087f,Black,41,4);
                    if(!distant)Beam(a0,b0,.047f,0x93b4b9,41,4);
                }
            }

            void Deck(int k,Vector3 center,float y){
                float x=center.x,z=center.z;
                var a=Rect(Tube,Tube,y,x,z);
                Quad(a[0],a[1],a[2],a[3],0x696e70,41);
                for(int i=0;i<4;i++){
                    int other=Neighbour(k,i);
                    if(other>=0 && Last[other]>=Last[k])continue;
                    var p=a[i];var q=a[(i+1)%4];
                    var along=(q-p).normalized;var n=Vector3.Cross(along,Vector3.up);
                    var b=p+n*.32f;var c=q+n*.32f;var rise=Vector3.up*.4f;
                    Quad(b,c,c+rise,b+rise,Black,41);
                    Quad(b+rise,c+rise,q+rise-.19f*n,p+rise-.19f*n,Cap,41);
                    if(distant)continue;
                    var rail=Vector3.up*1.17f-n*.48f;
                    Beam(p+rail,q+rail,.044f,Cap,41,4);
                    Beam(p+rail-Vector3.up*.49f,q+rail-Vector3.up*.49f,.036f,Cap,41,3);
                    for(int j=0;j<=10;j++){
                        var r=Vector3.Lerp(p,q,j*.1f);
                        Beam(r-.48f*n,r+rail,.04f,Black,41,4);
                    }
                }
                if(y<Roof-.5f){
                    int s=(k==0 || k==3 || k==6)?1:-1;
                    float u=x+4.6f*s,v=z+(k<3?5.6f:-5.6f);
                    Box(5.3f,4.28f,y,y+1.62f,0x4b5458,41,u,v);
                    if(distant)return;
                    Box(5.61f,4.51f,y+1.62f,y+1.78f,0x838e8f,41,u,v);
                    for(int j=0;j<3;j++){
                        float w=x-4.9f*s,t=z-4.7f+j*4.38f;
                        Box(3,3.5f,y,y+.65f,0x555e63,41,w,t);
                        Drum(12,1.28f,1.28f,y+.65f,y+.77f,Black,41,w,t);
                        for(int l=0;l<7;l++){
                            float off=(l-3)*.31f,r=Mathf.Sqrt(1.56f-off*off);
                            Beam(V(w-r,y+.79f,t+off),V(w+r,y+.79f,t+off),.044f,Cap,41,3);
                        }
                    }
                    for(int j=0;j<2;j++){
                        float w=x+s*(1.08f+j*.42f);
                        Beam(V(w,y+.35f,z-9.25f),V(w,y+.35f,z+9.25f),.13f,0x929290,41,5);
                    }
                    return;
                }
                Box(5.52f,6.82f,y,y+2.48f,0x3e4c56,41,x+5.9f,z+4.52f);
                if(distant)return;
                Box(5.76f,7.14f,y+2.48f,y+2.62f,Cap,41,x+5.9f,z+4.52f);
                for(int j=0;j<7;j++){
                    var p=V(x-8.55f+j*.39f,y+.45f,z-8.6f);
                    Beam(p,p+Vector3.forward*16.7f,.09f,0x989ea2,41,5);
                }
                for(int j=0;j<5;j++){
                    float w=x-8+j*3.28f;
                    Drum(8,.64f,.59f,y,y+1.68f,0x8b969b,41,w,z-7.5f);
                    Drum(8,.76f,.76f,y+1.67f,y+1.91f,Cap,41,w,z-7.5f);
                }
            }

            void Mast(float x,float tip,bool west){
                const int Shell=0xd4dce0;
                int sides=distant?8:16;
                void DrumAt(float a,float b,float radius,int color,int style=41,int gain=255){
                    int first=m.V.Count;
                    Drum(sides,radius,radius,a,b,color,style,x,0);
                    if(gain<255)Gain(first,(byte)gain);
                }
                // White RF shrouds surround the lower steel. The western extension
                // ends in an exposed stem, the eastern head has a wider third step.
                DrumAt(Roof,Roof+4.3f,2.07f,Cap);
                DrumAt(Roof+4.3f,484.4f,1.77f,0xbacfe4,5,121);
                DrumAt(484.4f,west?503:496.6f,1.19f,0xd1dce4,5,145);
                if(west){
                    DrumAt(503,tip-5.1f,.51f,0xb5c8d5,5,158);
                    DrumAt(tip-5.1f,tip-.38f,.256f,Shell);
                }else{
                    DrumAt(496.6f,tip-3.9f,.91f,0xccd8df,5,139);
                    DrumAt(tip-3.9f,tip-.38f,.4f,Shell);
                }
                DrumAt(tip-.38f,tip,.33f,0x71221d,0);
                m.ObstructionHead(World(V(x,tip-.19f,0)));
                if(!distant){
                    for(int j=0;j<22;j++){
                        float y=448.1f+j*2.49f;
                        float r=y<484.4f?1.79f:y<496.6f || west?1.21f:.93f;
                        DrumAt(y,y+.049f,r,0xa4b3bd);
                    }
                    for(int j=0;j<3;j++){
                        float a=2.094395f*j;
                        var r=Polar(1.94f,Roof+.13f,a);
                        var v=Polar(4.35f,Roof+.13f,a);
                        Beam(V(x,Roof+7.5f,0),V(x,0,0)+v,.195f,Cap,41,5);
                        Beam(V(x,0,0)+r,V(x,0,0)+v,.22f,Cap,41,5);
                    }
                }
                for(int sign=-1;sign<=1;sign+=2){
                    float u=x+(west?-3.9f:3.8f),z=sign*8.66f;
                    float y=west?(sign>0?479.3f:469.1f):(sign>0?473.8f:464.8f);
                    Drum(distant?5:8,.22f,.19f,Roof,y,0xb1bfc4,41,u,z);
                    var post=V(u,Roof,z);
                    float arm=west?462.5f:454.1f;
                    var end=V(u,arm,z);
                    Beam(V(x,arm+1.1f,0),end,.21f,Cap,41,4);
                    Beam(V(x,arm-1.4f,0),end,.17f,Cap,41,4);
                    Drum(6,.25f,.24f,y-.38f,y+.05f,0x71221d,0,u,z);
                    m.ObstructionHead(World(V(u,y-.165f,z)));
                    if(distant)continue;
                    var half=Vector3.Lerp(V(x,arm,0),end,.47f);
                    Drum(10,.82f,.77f,arm+.15f,arm+2.15f,Shell,41,half.x,half.z);
                    var extra=Vector3.forward*(sign*1.19f);
                    Beam(V(u,y-10,z)+extra,V(u,y-.72f,z)+extra,.103f,Shell,41,5);
                    for(int j=0;j<4;j++){
                        var q=V(u,y-1.2f-j*2.88f,z);
                        Beam(q,q+extra,.084f,Cap,41,4);
                    }
                    for(int j=0;j<5;j++){
                        float k=Roof+1.8f+j*2.03f;
                        var b=post+Vector3.right*1.32f;
                        Beam(b+Vector3.up*(k-Roof),post+Vector3.up*(k-Roof+1.78f),.067f,PaleMetal,41,3);
                    }
                    Beam(post+Vector3.right*1.32f,post+Vector3.right*1.32f+Vector3.up*10.6f,.104f,Cap,41,4);
                }
            }

            // The full-block retail complex is compressed into the retained
            // landmark site. The Wacker and Franklin portals frame a clear lobby.
            // Jackson uses a lower canopy under a projecting glass volume.
            void Base(){
                Vector3[] Apron(float y)=>new[]{V(-29,y,42.6f),V(29,y,42.6f),
                    V(42.6f,y,29),V(42.6f,y,-29),V(29,y,-42.6f),V(-29,y,-42.6f),
                    V(-42.6f,y,-29),V(-42.6f,y,29)};
                Loft(Apron(-5),Apron(.12f),0x878987,41);
                Box(61.6f,61.6f,.115f,Y(5)-.29f,0x726758,41);
                Box(69.2f,69.2f,Y(5)-.29f,Y(5),Black,41);
                for(int side=0;side<4;side++){
                    float angle=-side*Mathf.PI/2;
                    var across=Rotate(Vector3.right,angle);var front=Rotate(Vector3.forward,angle);
                    Vector3 P(float x,float y,float z)=>across*x+Vector3.up*y+front*z;
                    void Block(float x,float z,float w,float depth,float y,float rise,int tint,int style=41){
                        var p=P(x,0,z);Box(w,depth,y,y+rise,tint,style,p.x,p.z,angle);
                    }
                    void Face(float l,float r,float lo,float hi,float z,int tint,int kind=41){
                        Quad(P(l,lo,z),P(r,lo,z),P(r,hi,z),P(l,hi,z),tint,kind);
                    }
                    bool office=side==1 || side==3,entry=side!=0;
                    float extent=side==2?12.65f:office?10.84f:0;
                    // Stepped black shopfronts in front of the recessed backing wall.
                    for(int row=0;row<3;row++){
                        float bottom=row==0?.13f:row==1?7.62f:13.7f;
                        float top=row==0?7.62f:row==1?13.7f:Y(5)-.27f;
                        float z=row==0?35.82f:row==1?35.04f:34.35f;
                        for(int sign=-1;sign<=1;sign+=2){
                            float l=sign<0?-z:-.01f,r=sign<0?0:z;
                            if(entry && row<2){if(sign<0)r=-extent;else l=extent;}
                            if(entry && row==2 && office){if(sign<0)r=-extent;else l=extent;}
                            int count=distant?1:Mathf.CeilToInt((r-l)/4.25f);
                            for(int j=0;j<count;j++){
                                float a=Mathf.Lerp(l,r,(float)j/count),b=Mathf.Lerp(l,r,(j+1f)/count);
                                Pane(P(a,bottom,z),P(b,bottom,z),P(b,top,z),P(a,top,z),row==0?0x758c94:0x586f7f);
                                Block(a,z,.24f,.42f,bottom,top-bottom,Black);
                                if(distant)continue;
                                Block((a+b)*.5f,z,.078f,.17f,bottom,top-bottom,Bronze);
                                bool shop=row==0 && (j+side)%3!=0;
                                Light(P(a+.3f,bottom+.58f,32.61f),P(b-.3f,bottom+.58f,32.61f),
                                      P(b-.3f,top-1.18f,32.61f),P(a+.3f,top-1.18f,32.61f),
                                      shop?0xc78c52:0x768797,(byte)(shop?116:53));
                                Block(a+.34f,32.83f,.33f,.23f,bottom,top-bottom,0x746b62);
                            }
                            Block((l+r)*.5f,z-.3f,r-l,1.65f,top-.4f,.46f,Black);
                            if(!distant){
                                Face(l,r,bottom+2.69f,bottom+2.82f,z+.065f,Cap);
                                Face(l,r,top-.88f,top-.38f,z+.055f,0x2c3234);
                            }
                        }
                    }
                    // Planted edges and benches on the Catalog roof facing Jackson.
                    if(side==2){
                        for(int sign=-1;sign<=1;sign+=2){
                            float mid=22.4f*sign;
                            Block(mid,36.21f,18.47f,4.31f,13.26f,.51f,Black);
                            Block(mid,36.24f,17.91f,3.82f,13.77f,.13f,0x5a6941);
                            Block(mid,38.26f,18.17f,.13f,13.79f,.92f,Cap,18);
                            Block(mid,38.26f,18.21f,.18f,14.71f,.085f,Bronze);
                            if(distant)continue;
                            for(int j=0;j<6;j++){
                                float u=sign*(15.13f+j*2.98f),z=35.86f;
                                Block(u,z,2.07f,1.51f,13.89f,.45f,0x8e7762);
                                var p=P(u,14.32f,z);
                                if((j&1)==0){
                                    Beam(p,p+Vector3.up*2.15f,.087f,0x514333,41,5);
                                    Ball(p.x,16.71f,p.z,1.15f,1.31f,0x455c3d,41,4);
                                    Ball(p.x+.51f,16.57f,p.z+.16f,.81f,.93f,0x516d43,41,4);
                                }else Block(u,z,1.95f,1.39f,14.34f,.46f,0x485f37);
                                Block(u,37.42f,2.21f,.42f,14.08f,.18f,0x9a8061);
                            }
                        }
                    }
                    if(!entry)continue;
                    float window=office?33.67f:34.86f;
                    float h=office?14.64f:8.1f;
                    // Deep glazed opening with upper transom, recessed terrazzo,
                    // a perforated soffit and a row of circular entrance drums.
                    Block(0,33.3f,extent*2,6,.13f,.07f,0xb2ada0);
                    Block(0,32.65f,extent*2,5.1f,h,.39f,0xb3a287);
                    for(int i=-5;i<5;i++){
                        float a=i*extent/5,b=(i+1)*extent/5;
                        Pane(P(a,.2f,window),P(b,.2f,window),P(b,h,window),P(a,h,window),0x9eb1bb);
                        Block(a,window,.107f,.19f,.19f,h-.19f,Black);
                        if(!distant){
                            Light(P(a+.065f,.44f,31.17f),P(b-.065f,.44f,31.17f),
                                P(b-.065f,h-.35f,31.17f),P(a+.065f,h-.35f,31.17f),
                                i%3==1?0xab905f:0xcb9b60,(byte)(90+(i+5)%4*19));
                            Block(a,31.34f,.22f,.41f,.2f,h-.2f,0x85694c);
                            Block(a+.5f,32.7f,.1f,2.21f,h-.08f,.08f,0xefbe86,5);
                        }
                    }
                    for(float y=3.5f;y<h-.21f;y+=2.77f)Block(0,window+.09f,2*extent,.12f,y,.095f,Cap);
                    if(office){
                        const int terra=0xd5d0c4;
                        Block(0,34.81f,2*extent,2.65f,h,4.88f,terra);
                        for(int sign=-1;sign<=1;sign+=2){
                            Block(sign*(extent-1.04f),34.86f,2.13f,2.78f,.125f,h-.125f,terra);
                            if(distant)continue;
                            for(int k=1;k<15;k++){
                                float x=sign*(extent-.145f*k);
                                Block(x,36.272f,.044f,.047f,.2f,h-.2f,k%3==0?0xb2ad9e:0xe4dac8);
                            }
                            for(int k=1;k<=6;k++)Face(sign*extent,sign*(extent-2.1f),k*2.13f,k*2.13f+.032f,36.31f,0x928d83);
                        }
                        if(!distant)for(int k=-34;k<=34;k++)
                            Block(k*.31f,36.158f,.045f,.049f,h,4.84f,k%3==0?0xb9b2a5:0xe6ddd2);
                        Block(0,35,2*extent,2.62f,19.48f,.91f,Black);
                    }else{
                        Pane(P(-extent,h,35.65f),P(extent,h,35.65f),P(extent,13.72f,35.65f),P(-extent,13.72f,35.65f),0x8098a8);
                        Block(0,35.03f,2*extent,1.65f,13.64f,.13f,Black);
                        Block(0,36.72f,2*extent,4.12f,7.71f,.33f,Black);
                        if(!distant)for(int k=-6;k<=6;k++)Block(k*1.94f,35.74f,.103f,.15f,h,5.62f,Cap);
                    }
                    if(distant)continue;
                    Block(0,window+.48f,16.8f,1.94f,3.54f,.36f,Black);
                    Block(0,window+1.44f,16.53f,.09f,3.89f,.054f,0xefc690,5);
                    for(int k=-2;k<=2;k++){
                        float x=k*3.32f,z=window+.04f;
                        var pos=P(x,0,z);
                        Drum(14,1.36f,1.36f,3.19f,3.51f,Cap,41,pos.x,pos.z);
                        Drum(14,1.34f,1.34f,.21f,.27f,Cap,41,pos.x,pos.z);
                        for(int j=0;j<12;j++){
                            float t=j*Mathf.PI/6,r=t+Mathf.PI/6;
                            Vector3 Rim(float v,float y)=>P(x+1.3f*Mathf.Cos(v),y,z+1.3f*Mathf.Sin(v));
                            if(j%6!=2 && j%6!=3)Pane(Rim(r,.27f),Rim(t,.27f),Rim(t,3.19f),Rim(r,3.19f),0x8a9faa);
                            if(j%3!=0)continue;
                            var u=Rim(t+.39f,.27f);
                            Pane(P(x,.27f,z),u,u+Vector3.up*2.86f,P(x,3.13f,z),0x738d9d);
                            Beam(u,u+Vector3.up*2.86f,.047f,Cap,41,4);
                        }
                    }
                    for(int j=-10;j<=10;j++){
                        var b=P(j*1.81f,0,39.58f);
                        Drum(8,.141f,.129f,.12f,.99f,PaleMetal,41,b.x,b.z);
                        Drum(8,.135f,.135f,.84f,.91f,Cap,41,b.x,b.z);
                    }
                    if(office){
                        // The mezzanine and stair sit behind the glass, leaving a clear
                        // sight line to the service wall through the centre of the lobby.
                        Block(0,31.79f,17.45f,.96f,8.76f,.42f,0x5f584c);
                        Block(0,32.29f,16.88f,.078f,8.77f,.065f,0xe7c088,5);
                        Block(0,31.71f,17.4f,.77f,12.17f,.23f,Cap);
                        for(int k=-3;k<=3;k++)Block(k*2.12f,32.24f,.13f,.12f,9.1f,3.07f,0x77746a);
                        for(int k=0;k<15;k++){
                            float u=3.25f+.315f*k;
                            Block(u,31.97f,.33f,1.35f,.22f,.17f*(k+1),0x514940);
                            Block(u,32.64f,.31f,.045f,.3f+.17f*k,.061f,0xe3c496,5);
                        }
                        Beam(P(3.09f,1.22f,32.61f),P(7.83f,3.76f,32.61f),.061f,Cap,41,4);
                        for(int k=0;k<4;k++){
                            float u=-2.21f-1.51f*k;
                            Block(u,31.99f,1.33f,.71f,1.09f,2.7f,0x80705f);
                            Block(u,32.38f,1.43f,.21f,3.74f,.145f,0xc8ae83);
                        }
                    }
                    if(side==3){
                        // 233 South Wacker. Thin bronze numerals held off the transom.
                        for(int k=0;k<3;k++){
                            float x=(k-1)*1.72f;
                            Vector3 D(float u,float v)=>P(-x-u,6.18f+v,window+.29f);
                            void Line(float u,float v,float r,float s)=>Beam(D(u,v),D(r,s),.082f,0x292623,41,5);
                            Line(-.51f,.67f,-.27f,.93f);Line(-.27f,.93f,.31f,.93f);
                            Line(.31f,.93f,.53f,.7f);Line(.53f,.7f,.53f,.32f);
                            if(k==0){
                                Line(.53f,.32f,-.53f,-.86f);Line(-.53f,-.86f,.58f,-.86f);
                            }else{
                                Line(.53f,.32f,.29f,.055f);Line(.29f,.055f,-.16f,.055f);
                                Line(.29f,.055f,.55f,-.24f);Line(.55f,-.24f,.53f,-.62f);
                                Line(.53f,-.62f,.28f,-.87f);Line(.28f,-.87f,-.29f,-.87f);Line(-.29f,-.87f,-.53f,-.67f);
                            }
                        }
                    }
                }
            }
        }
    }
}
