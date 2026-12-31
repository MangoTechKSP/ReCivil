using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void Merdeka(){
            new MerdekaEnvelope(m,origin,yaw,glass,far,l.Height).Build();
        }

        // The axial lift slot, roof wings and offset spire are symmetric
        // across x=0. The horizontal cuts follow the three outrigger zones.
        sealed class MerdekaEnvelope:Form {
            readonly bool distant;
            readonly Batch clear;
            readonly float height;
            const int Silver=0xa3b4bf, NightLine=0x76b5f4, Shadow=0x213845;
            const float Foot=25.6f,Plate=4.35f,Top=Foot+105*Plate;
            public MerdekaEnvelope(Batch b,Vector3 p,float a,Batch glazing,bool far,float tip):base(b,p,a){
                distant=far;clear=glazing;height=tip;
            }
            // Plan stations from the base, lower waist, flared transfer
            // level and hotel roof respectively. Local +z faces the lifts.
            static Vector3[] Section(float y,float x,float north,float south,float xx,float zz){
                return new[]{V(-xx,y,north),V(xx,y,north),V(x,y,zz),V(x,y,-zz),
                    V(xx,y,-south),V(-xx,y,-south),V(-x,y,-zz),V(-x,y,zz)};
            }
            static Vector3[] Level(int k){
                float y=Foot+35*k*Plate;
                switch(k){
                    case 0:return Section(y,36.6f,37.4f,37.2f,4.86f,4.95f);
                    case 1:return Section(y,28.7f,32.3f,31.8f,11.2f,12.8f);
                    case 2:return Section(y,36.8f,37.3f,37.1f,5.4f,4.9f);
                    default:return Section(y,29.1f,33.8f,32.8f,12.2f,13.5f);
                }
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c,int color,int style=41){
                m.Tri(World(a),World(b),World(c),color,style);
            }
            void Screen(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint){
                if(distant || clear==null)Quad(a,b,c,d,tint,18);
                else clear.Face(World(a),World(b),World(c),World(d),tint,18);
            }
            void BuildSeam(Vector3 a,Vector3 b,Vector3 outwards,bool lit){
                if(!distant)Beam(a,b,lit?.41f:.22f,lit?Silver:0x556d7e,41,4);
                if(lit){
                    var lift=outwards*(distant?.33f:.455f);
                    Beam(a+lift,b+lift,distant?.35f:.283f,NightLine,5,distant?3:4);
                }
            }
            public void Build(){
                float seed=m.Seed;
                var low=Level(0);
                Lobby(low);
                for(int zone=0;zone<3;zone++){
                    var high=Level(zone+1);
                    for(int i=0;i<8;i++){
                        int j=(i+1)%8;
                        m.Seed=seed+19*i;
                        var a=low[i];var b=low[j];var c=high[j];var d=high[i];
                        var axis=(b-a).normalized;
                        var n=Vector3.Cross(axis,Vector3.up);
                        // Broad panels and short return panels exchange their
                        // folded edge at each transfer floor.
                        bool wide=(i&1)!=0;
                        bool baseFold=wide==(zone!=1);
                        var foldN=baseFold?n:Vector3.Cross((c-d).normalized,Vector3.up);
                        var e=(baseFold?a+b:c+d)*.5f+foldN*(wide?3.62f:1.28f);
                        if(baseFold){
                            Facet(a,e,d,axis,i,0);
                            Facet(e,c,d,axis,i,1);
                            Facet(e,b,c,axis,i,2);
                            BuildSeam(e,d,n,wide);BuildSeam(e,c,n,wide);
                        }else{
                            Facet(a,e,d,axis,i,0);
                            Facet(a,b,e,axis,i,1);
                            Facet(b,c,e,axis,i,2);
                            BuildSeam(a,e,n,wide);BuildSeam(b,e,n,wide);
                        }
                        var outward=V(a.x,0,a.z).normalized;
                        BuildSeam(a,d,outward,true);
                        if(baseFold)BuildSeam(d,c,n,wide);
                        else {BuildSeam(d,e,n,wide);BuildSeam(e,c,n,wide);}
                    }
                    low=high;
                }
                m.Seed=seed;
                Lifts();Crown(low);Mast();
                m.Seed=seed;
            }

            // An affine chart for each side keeps room rows horizontal and
            // aligns the corner panes on either side of every triangular fold.
            void Facet(Vector3 a,Vector3 b,Vector3 c,Vector3 axis,int side,int face){
                float U(Vector3 p)=>Vector3.Dot(p,axis)+33;
                float F(Vector3 p)=>(p.y-Foot)/Plate;
                Vector3 UV(Vector3 p)=>V(U(p),F(p)*3.9f,255);
                var n=Vector3.Cross(b-a,c-a).normalized;
                float lo=Mathf.Min(a.y,Mathf.Min(b.y,c.y));
                int first=Mathf.RoundToInt((lo-Foot)/Plate);
                // Two points have the same elevation. Ordered left and right
                // generators converge toward the remaining end of the panel.
                Vector3 l0,r0,l1,r1;
                if(a.y==b.y){l0=a;r0=b;l1=r1=c;}
                else if(b.y==c.y){l0=r0=a;l1=c;r1=b;}
                else {l0=b;r0=c;l1=r1=a;}
                if(l0.y>l1.y){var v=l1;l1=l0;l0=v;v=r1;r1=r0;r0=v;}
                if(U(l0)>U(r0)){var t=l0;l0=r0;r0=t;}
                if(U(l1)>U(r1)){var t=l1;l1=r1;r1=t;}
                Vector3 L(float j)=>Vector3.Lerp(l0,l1,j/35);
                Vector3 R(float j)=>Vector3.Lerp(r0,r1,j/35);
                int pane=face==1?0x477691:face==0?0x264e6a:0x5d8da1;
                if((side&1)==0)pane=face==1?0x243e58:0x31566d;
                void Draw(Vector3 p,Vector3 q,Vector3 r,int color,int kind){
                    if((p-q).sqrMagnitude<.00001f || (q-r).sqrMagnitude<.00001f)return;
                    m.FractureTri(World(p),World(q),World(r),color,kind,UV(p),UV(q),UV(r),m.Seed);
                }
                for(int j=0;j<35;){
                    bool plant=j==16 || j>=33;
                    int next=j<16?16:j==16?17:j<33?33:35;
                    int kind=plant?18:(first+j>=87?4:3);
                    int color=plant?0x2c4657:pane;
                    Draw(L(j),R(j),R(next),color,kind);Draw(L(j),R(next),L(next),color,kind);
                    if(!distant && plant){
                        for(int k=0;k<(next-j)*7;k++){
                            float y=j+(k+.4f)/7;
                            var d=n*.045f;
                            Quad(L(y)+d,R(y)+d,R(y+.024f)+d,L(y+.024f)+d,0x617686,41);
                        }
                    }
                    j=next;
                }
                if(distant)return;
                // Horizontal caps are continuous on each folded plane.
                for(int j=1;j<35;j++){
                    var d=n*.043f;
                    Quad(L(j-.029f)+d,R(j-.029f)+d,R(j+.012f)+d,L(j+.012f)+d,0x405966,41);
                }
                // Intersect actual facet edges with each vertical mullion.
                float ua=U(a),ub=U(b),uc=U(c);
                int begin=Mathf.CeilToInt(Mathf.Min(ua,Mathf.Min(ub,uc))/1.65f);
                int stop=Mathf.FloorToInt(Mathf.Max(ua,Mathf.Max(ub,uc))/1.65f);
                for(int k=begin;k<=stop;k++){
                    float u=k*1.65f;
                    Vector3 p=Vector3.zero,q=Vector3.zero;
                    int count=0;
                    void Edge(Vector3 x,Vector3 y,float start,float end){
                        if((start<u)==(end<u))return;
                        var v=Vector3.Lerp(x,y,(u-start)/(end-start));
                        if(count++==0)p=v;else q=v;
                    }
                    Edge(a,b,ua,ub);Edge(b,c,ub,uc);Edge(c,a,uc,ua);
                    if(count!=2 || (p-q).sqrMagnitude<.04f)continue;
                    var lift=n*.071f;
                    var half=Vector3.Cross(n,q-p).normalized*.029f;
                    Quad(p+lift-half,p+lift+half,q+lift+half,q+lift-half,0x7893a3,41);
                }
            }

            // Double-height observation cars travel up the north recess.
            void Lifts(){
                const float z=38.25f;
                var cuts=new[]{Foot,Foot+35*Plate,Foot+70*Plate,Top};
                for(int i=0;i<3;i++){
                    float a=cuts[i],b=cuts[i+1];
                    float start=Level(i)[0].z,end=Level(i+1)[0].z;
                    for(int s=-1;s<=1;s+=2){
                        Quad(V(s*3.28f,a,start-.18f),V(s*3.28f,a,z),V(s*3.28f,b,z),
                             V(s*3.28f,b,end-.18f),0x37566a,18);
                    }
                }
                Box(6.5f,.28f,Foot,Top,0x192f40,18,0,z-.29f);
                for(int i=-1;i<=1;i++){
                    Box(.22f,.56f,Foot,Top,0x698596,41,i*3.24f,z+.23f);
                    if(!distant){
                        for(int s=-1;s<=1;s+=2)
                            Box(.067f,.12f,Foot,Top,0xabbcc7,41,i*3.24f+s*.23f,z+.14f);
                    }
                }
                if(distant)return;
                for(int j=0;j<=105;j++){
                    float y=Foot+j*Plate;
                    Box(6.43f,.22f,y-.12f,y+.06f,0x566d7a,41,0,z+.09f);
                }
                for(int s=-1;s<=1;s+=2){
                    float x=s*1.61f,y=s<0?88:418;
                    Box(2.83f,1.02f,y,y+8.1f,Silver,41,x,z+.76f);
                    for(int k=0;k<2;k++){
                        float h=y+.35f+k*4.02f;
                        Box(2.72f,.22f,h,h+3.26f,0x426883,18,x,z+1.21f);
                        Box(2.43f,.07f,h+3.29f,h+3.4f,0xf1d4a7,5,x,z+1.33f);
                    }
                }
            }

            void Crown(Vector3[] shoulder){
                // The roof is a pair of broad metal cheeks flanking a deep central
                // cleft. A separate low blade steps down over the southern hotel wall.
                var baseRow=new Vector3[12];
                for(int i=0;i<4;i++){
                    var a=shoulder[2*i];var b=shoulder[2*i+1];
                    baseRow[3*i]=a;baseRow[3*i+2]=b;
                    baseRow[3*i+1]=(a+b)*.5f+Vector3.Cross((b-a).normalized,Vector3.up)*1.28f;
                }
                var ridge=new[]{V(-6.2f,517.8f,30.7f),V(0,506.5f,31.8f),V(6.2f,517.8f,30.7f),
                    V(26.5f,494.0f,13.5f),V(27.5f,490.4f,0),V(26.5f,488.2f,-13.5f),
                    V(11.6f,489.2f,-29.5f),V(0,489.2f,-30.4f),V(-11.6f,489.2f,-29.5f),
                    V(-26.5f,488.2f,-13.5f),V(-27.5f,490.4f,0),V(-26.5f,494,13.5f)};
                var core=V(0,507.4f,5.7f);
                for(int i=0;i<12;i++){
                    int j=(i+1)%12;
                    var a=baseRow[i];var b=baseRow[j];var c=ridge[j];var d=ridge[i];
                    var n=Vector3.Cross((b-a).normalized,Vector3.up);
                    int tint=i<2?0x34506a:0x688aa0;
                    Tri(a,b,c,tint,18);Tri(a,c,d,tint,18);
                    Tri(core,d,c,i<2?Shadow:0x687f8d);
                    Beam(c,d,distant?.24f:.17f,0x9cb5c6,41,4);
                    if(distant)continue;
                    for(int k=1;k<16;k++){
                        float t=k/16f;
                        var da=Vector3.Lerp(a,d,t);
                        var db=Vector3.Lerp(a,c,t);
                        var dc=Vector3.Lerp(b,c,t);
                        Beam(da+n*.044f,db+n*.044f,.039f,0x8199a9,41,3);
                        Beam(db+n*.044f,dc+n*.044f,.039f,0x8199a9,41,3);
                    }
                    for(int k=1;k<9;k++){
                        var r=Vector3.Lerp(d,c,k/9f);
                        Beam(core,r,.07f,0x96a2a9,41,3);
                    }
                }
                for(int side=-1;side<=1;side+=2){
                    var toe=V(side*4.9f,Top,38.54f);
                    var peak=V(side*4.1f,518.2f,31.4f);
                    Tri(toe,peak,V(side*14.8f,Top,31.65f),0x193548,18);
                    Beam(toe,peak,.26f,0x80a4bb,41,4);
                    if(!distant){
                        // Recessed plant boxes and a louvred walk at the back ridge.
                        for(int j=0;j<3;j++){
                            float y=491.5f+j*2.84f;
                            Box(6.1f,4.7f,y-3.5f,y+4.25f,0x4a5e6b,41,side*7.9f,-15.4f+j*5.4f);
                            for(int k=0;k<9;k++)
                                Box(5.63f,.22f,y+4.25f,y+4.42f,Silver,41,side*7.9f,-17.4f+j*5.4f+k*.49f);
                        }
                    }
                }
            }

            void Mast(){
                // The projecting mast changes section several times. Alternating
                // vertices describe the folded metal skins and tapered vent openings.
                float[] y={504.4f,518.2f,537,565.8f,592.8f,622.4f,648.7f,674.6f,677.4f};
                float[] r={5.65f,4.93f,4.03f,3.27f,2.69f,2.1f,1.63f,1.09f,.91f};
                Vector3 Node(int k,int i){
                    float angle=-i*Mathf.PI/4+((k&1)==1?.28f:0);
                    return Polar(r[k]*((i&1)==0?1:.92f),y[k],angle)+V(0,0,24.9f);
                }
                for(int k=0;k<y.Length-1;k++){
                    for(int i=0;i<8;i++){
                        var a=Node(k,i);var b=Node(k,(i+1)%8);
                        var c=Node(k+1,(i+1)%8);var d=Node(k+1,i);
                        bool odd=((k+i)&1)==1;
                        Tri(a,b,c,odd?0xadc1cd:0x7795ac,18);
                        Tri(a,c,d,odd?0x738fa4:0xb7cbd4,18);
                        if((i&1)==0){
                            var outA=V(a.x,0,a.z-24.9f).normalized*.21f;
                            var outD=V(d.x,0,d.z-24.9f).normalized*.21f;
                            Beam(a+outA,d+outD,distant?.31f:.28f,0xb7dbff,5,distant?3:4);
                        }
                        bool beacon=(i&1)==0 && (k&1)==1 && k<=6;
                        var lamp=a;
                        if(beacon){
                            // Stand the barrel on the outside of the illuminated rib.
                            // Height is independent of the horizontal mast radius.
                            var radial=V(a.x,0,a.z-24.9f).normalized;
                            lamp=a+radial*.39f+Vector3.up*.28f;
                            m.ObstructionHead(World(lamp+Vector3.up*.29f));
                        }
                        if(distant)continue;
                        Beam(a,b,.085f,Silver,41,4);
                        Beam(a,c,.061f,Silver,41,4);
                        if(k>6)continue;
                        for(int j=1;j<14;j++){
                            float t=j/14f;
                            var p=Vector3.Lerp(a,d,t);
                            var q=Vector3.Lerp(a,c,t);
                            var r1=Vector3.Lerp(b,c,t);
                            var normal=Vector3.Cross(b-a,Vector3.up).normalized;
                            Beam(p+normal*.052f,q+normal*.052f,.046f,0x5f747e,41,3);
                            Beam(q+normal*.052f,r1+normal*.052f,.046f,0x5f747e,41,3);
                        }
                        if(beacon)Drum(6,.24f,.23f,lamp.y,lamp.y+.58f,0x71221d,0,lamp.x,lamp.z);
                    }
                }
                Drum(8,.95f,.69f,677.34f,height-.69f,Silver,41,0,24.9f);
                Drum(8,.64f,.51f,height-.69f,height,0x71221d,0,0,24.9f);
                m.ObstructionHead(World(V(0,height-.345f,24.9f)),4);
            }

            // The low pavilion stays inside the original local clearance.
            void Lobby(Vector3[] top){
                var plinth=Section(-8,40,35.7f,35.7f,24,19);
                var plaza=Section(.13f,40,35.7f,35.7f,24,19);
                Loft(plinth,plaza,0x97958b,41);
                var rim=Section(12.25f,40,37.1f,37.1f,24,19);
                var shell=Section(.16f,37.4f,29,29,22,17.4f);
                for(int i=0;i<8;i++){
                    int j=(i+1)%8;
                    var a=shell[i];var b=shell[j];
                    var t=Vector3.up*12.08f;
                    var e=rim[i];var f=rim[j];
                    var trim=Vector3.up*.72f;
                    Quad(e,f,f+trim,e+trim,0xb3b6ae,41);
                    var n=Vector3.Cross((top[j]-top[i]).normalized,Vector3.up);
                    if((i&1)!=0){
                        var r=(top[i]+top[j])*.5f+n*3.62f;
                        Tri(e+trim,f+trim,r,0x47677e,18);
                        Tri(e+trim,r,top[i],0x65859a,18);
                        Tri(f+trim,top[j],r,0x597a92,18);
                        Beam(e+trim,r,.14f,Silver,41,4);
                    }else{
                        Tri(e+trim,f+trim,top[j],0x4f7187,18);
                        Tri(e+trim,top[j],top[i],0x5f849b,18);
                    }
                    if(i==0 || i==4){
                        Portal(i==0?1:-1);
                        continue;
                    }
                    Quad(e,a+t,b+t,f,0xc1b8a7,41);
                    var inner=-Vector3.Cross((b-a).normalized,Vector3.up)*2.55f;
                    Quad(a+inner,b+inner,b+inner+t,a+inner+t,0x987f61,4);
                    Screen(a,b,b+t,a+t,0x88a7b3);
                    int bays=distant?2:Mathf.CeilToInt((b-a).magnitude/2.25f);
                    for(int k=0;k<bays;k++){
                        var p=Vector3.Lerp(a,b,(float)k/bays);
                        Beam(p,p+t,k==0?.34f:.09f,k==0?0xd2c6b3:0x4d5a5d,41,4);
                    }
                }
                // A deep, warm chamber is visible through the transparent entry.
                Box(68,33.5f,.14f,11.93f,0xb39468,41);
            }

            void Portal(int sign){
                Vector3 P(float x,float y,float depth)=>V(x*sign,y,depth*sign);
                void Block(float x,float z,float w,float d,float lo,float hi,int c,int s=41){
                    Box(w,d,lo,hi,c,s,x*sign,z*sign);
                }
                const int Stone=0xcdbca3,Frame=0x3a464e,Brass=0xc3a375,Warm=0xffd39a;
                Block(0,29,44,.21f,11.93f,12.22f,Frame);
                Block(0,22.83f,44,12.12f,.13f,.22f,0xc9c2ad);
                Block(0,24,44,14.5f,11.76f,11.89f,0xc5b69c);
                Block(0,34.2f,44,8.74f,.02f,.145f,0xaea89c);
                // Two large angled stone blades support the main entrance roof.
                for(int s=-1;s<=1;s+=2){
                    var l=P(s*4.3f,.22f,31.4f);
                    var h=P(s*9.75f,12.22f,32.25f);
                    Beam(l,h,.55f,Stone,41,4);
                    Block(s*21,26,2,7.2f,.15f,12.25f,Stone);
                    Block(s*15,33,18,8.2f,11.86f,12.26f,Stone);
                    Block(s*14.8f,30.51f,17.6f,3.13f,11.8f,11.85f,0x61492c,5);
                    Block(s*12.5f,22,1.2f,1.2f,.15f,11.75f,Stone);
                    if(distant)continue;
                    // Backlit stone and recessed light slots behind the laminated doors.
                    Block(s*12,18.15f,17,.22f,.25f,10.84f,0x755433,5);
                    for(int j=0;j<5;j++){
                        float x=s*(4.8f+3.65f*j);
                        Block(x,19.1f,1.33f,1.35f,.22f,10.89f,0xa78863);
                        Block(x,19.8f,.18f,.11f,.57f,10.61f,0xc08647,5);
                        Block(x,20.6f,2.85f,1.77f,10.73f,10.9f,0xb2804d,5);
                        Block(x,20.61f,2.98f,1.91f,10.93f,11.31f,Brass);
                    }
                    for(int j=0;j<8;j++){
                        float x=s*(6.7f+1.96f*j);
                        Block(x,26.22f,1.89f,5.46f,11.62f,11.71f,0x704e2b,5);
                    }
                    for(int k=0;k<9;k++){
                        float x=s*(4.65f+1.8f*k);
                        Block(x,18.3f,.13f,.14f,1.2f,10.8f,Brass);
                    }
                    for(int k=0;k<19;k++){
                        float x=s*(5.8f+.91f*k);
                        Block(x,36.42f,.18f,.24f,11.77f,11.88f,Warm,5);
                    }
                    for(int k=0;k<4;k++){
                        float x=s*(7.5f+k*3.8f);
                        var a=P(x,.16f,30.3f);
                        Beam(a,P(x-.41f*s,6.7f,29.6f),.26f,Stone,41,4);
                    }
                }
                Block(0,33,12.1f,8.2f,12.02f,12.23f,0x72899a,18);
                if(!distant){
                    for(int k=-4;k<=4;k++)
                        Block(k*1.48f,33,.095f,8.19f,11.81f,12.04f,Frame);
                    for(int k=0;k<6;k++)
                        Block(0,29.2f+1.5f*k,12.1f,.13f,11.78f,12.03f,Frame);
                }
                for(int k=-10;k<10;k++){
                    float x=2.2f*k;
                    Screen(P(x,.22f,29),P(x+2.2f,.22f,29),P(x+2.2f,11.96f,29),P(x,11.96f,29),0x91a5af);
                    if(distant)continue;
                    Block(x,29.07f,.12f,.29f,.22f,12.1f,Frame);
                    Block(x+1.1f,24.15f,.07f,6.62f,11.66f,11.76f,Warm,5);
                    if(k%2==0)Block(x+1.1f,18.65f,1.66f,.32f,8.65f,8.82f,Warm,5);
                }
                if(distant)return;
                for(int j=1;j<=3;j++)
                    Block(0,29.07f,44,.21f,2.85f*j+.26f,2.85f*j+.38f,Frame);
                // A folded bronze reception lantern sits behind the clear wall.
                for(int s=-1;s<=1;s+=2){
                    var a=P(0,4.9f,22.67f);
                    var b=P(s*5.2f,6.68f,21);
                    var c=P(s*5.2f,7.39f,21);
                    var d=P(0,7.17f,22.67f);
                    Quad(a,b,c,d,0xad793d,5);
                    Beam(a,b,.13f,Brass,41,4);
                    Beam(d,c,.062f,Warm,5,4);
                    Beam(a,P(s*5.4f,10.96f,20.7f),.16f,Brass,41,4);
                    Block(s*2.23f,19.2f,1.89f,.47f,1.04f,8.73f,0x96632e,5);
                }
                Block(0,22,6.73f,1.11f,.22f,1.4f,0x8a6c4a);
                Block(0,22,6.89f,1.26f,1.41f,1.55f,0xdeac66,5);
                // Recessed banks, bronze door pulls and the projecting central vestibule.
                for(int j=-1;j<=1;j++){
                    float x=j*13.2f;
                    Block(x,30.22f,12.2f,2.98f,4.06f,4.42f,Frame);
                    Block(x,31.6f,12.1f,.065f,4.09f,4.22f,Brass);
                    Block(x,31.18f,11.5f,.12f,3.99f,4.06f,Warm,5);
                    for(int k=-2;k<=2;k++){
                        float u=x+k*2.24f;
                        Block(u,29.66f,.13f,.25f,.22f,4.06f,Brass);
                        if(k==-2)continue;
                        float mid=u-1.12f;
                        Screen(P(u-2.24f,.22f,29.59f),P(u,.22f,29.59f),P(u,3.65f,29.59f),P(u-2.24f,3.65f,29.59f),0xa1b3b8);
                        for(int s=-1;s<=1;s+=2)
                            Block(mid+s*.13f,29.8f,.047f,.067f,.87f,2.27f,Brass);
                        Block(mid,29.7f,2.21f,.15f,3.48f,3.64f,Frame);
                    }
                }
                for(int j=-11;j<=11;j++){
                    if(Mathf.Abs(j)<2)continue;
                    float x=j*1.92f;
                    Drum(8,.19f,.145f,.12f,.97f,0x968f81,41,x*sign,34.8f*sign);
                    Drum(8,.15f,.15f,.88f,.94f,Silver,41,x*sign,34.8f*sign);
                }
            }
        }
    }
}
