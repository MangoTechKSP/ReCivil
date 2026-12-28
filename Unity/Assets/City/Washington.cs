using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        void WhiteHouse() { new ResidenceModel(m,origin,yaw,far).Build(); }

        // Exterior only. Elevations are relative to the south lawn. The carriage
        // approach rises almost a storey on the north, concealing the basement.
        sealed class ResidenceModel:Form
        {
            const int Stone=0xe5e4db,Trim=0xf6f4ec,Shade=0xb7b6ad,Reveal=0x8e918b,
                Sash=0xdadbd4,Iron=0x303536,Roof=0x717977,BaseStone=0xcac9bf,Drive=0x9c998e;
            const float Half=25.6f,Depth=13.05f,Porch=4.08f,Cap=15.82f;
            readonly bool small;
            readonly float heading;
            public ResidenceModel(Batch b,Vector3 p,float a,bool farAway):base(b,p,a) {
                heading=a;small=farAway;
            }
            void Front(float x,float z,float w,float bottom,float top,int color,int kind=0) {
                Quad(V(x-w/2,bottom,z),V(x+w/2,bottom,z),V(x+w/2,top,z),V(x-w/2,top,z),color,kind);
            }
            void Mould(float x,float z,float w,float low,float high,float delta,int color) {
                Front(x,z+delta,w,low,high,color);
                if(small)return;
                float a=x-w*.5f,b=x+w*.5f;
                Quad(V(a,high,z),V(a,high,z+delta),V(b,high,z+delta),V(b,high,z),Trim);
                Quad(V(a,low,z),V(a,low,z+delta),V(a,high,z+delta),V(a,high,z),BaseStone);
                Quad(V(b,low,z+delta),V(b,low,z),V(b,high,z),V(b,high,z+delta),BaseStone);
            }
            void Triangle(Vector3 a,Vector3 b,Vector3 c,int col) {
                m.Tri(World(a),World(b),World(c),col);
            }
            void Gable(float x,float z,float y,float width,float rise,bool round) {
                float w=width*.5f;
                int n=round?8:2;
                for(int k=0;k<n;k++) {
                    float u=2f*k/n-1,v=2f*(k+1)/n-1;
                    Vector3 a=V(x+u*w,y+rise*(1-u*u),z);
                    Vector3 b=V(x+v*w,y+rise*(1-v*v),z);
                    Triangle(V(x,y,z),b,a,Stone);
                    float t=width>4?.22f:.09f;
                    var p=V(0,t,.045f);
                    Quad(a,b,b+p,a+p,Trim);
                    Quad(a+p,b+p,b+p-Vector3.forward*t,a+p-Vector3.forward*t,BaseStone);
                }
            }
            void Window(float x,float z,int level,int bay,bool door=false) {
                float sill=level==0?.66f:level==1?4.99f:11.23f;
                float top=level==0?3.24f:level==1?8.82f:14.23f;
                float w=level==0?1.76f:1.88f;
                if(door){sill=Porch;w=2.27f;top=8.18f;}
                int variant=(bay*13+level*3+81)%5;
                int glass=variant==1?0x415259:variant==2?0x526268:variant==3?0x33444e:0x283438;
                int style=variant==0 || variant==3 || door?9:0;
                Front(x,z+.045f,w+.32f,sill-.14f,top+.22f,small?Sash:Reveal);
                Front(x,z+.079f,w,sill,top,glass,style);
                if(small)return;
                // Recess shadows, stone dressing, thin sash and divided lights.
                for(int s=-1;s<=1;s+=2) {
                    Mould(x+s*(w*.5f+.137f),z+.025f,.174f,sill-.06f,top+.2f,.16f,Stone);
                    Front(x+s*(w*.5f-.04f),z+.12f,.079f,sill,top,Trim);
                    Front(x+s*w*.16667f,z+.122f,.038f,sill,top,Sash);
                }
                int lights=level==1?6:4;
                for(int i=1;i<lights;i++){
                    float y=Mathf.Lerp(sill,top,(float)i/lights);
                    Front(x,z+.129f,w,y-.02f,y+(i*2==lights?.08f:.02f),Sash);
                }
                Front(x,z+.11f,w,top-.07f,top,Trim);
                Mould(x,z+.035f,w+.62f,sill-.2f,sill,.31f,Trim);
                Front(x,z+.032f,w+.51f,sill-.27f,sill-.19f,Shade);
                Mould(x,z+.034f,w+.44f,top,top+.24f,.22f,Trim);
                if(door){
                    for(int i=-1;i<=1;i+=2){
                        Front(x+i*.56f,z+.14f,1.07f,Porch,Porch+1.25f,Iron);
                        Front(x+i*.56f,z+.15f,.86f,Porch+.18f,Porch+1.09f,0x424847);
                    }
                    Front(x,z+.15f,.1f,Porch,top,Iron);
                    Gable(x,z+.29f,top+.24f,w+.51f,.91f,true);
                    for(int i=0;i<12;i++){
                        float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
                        Triangle(V(x,top+.25f,z+.31f),V(x+Mathf.Cos(a)*1.09f,top+.25f+Mathf.Sin(a)*.78f,z+.31f),
                            V(x+Mathf.Cos(b)*1.09f,top+.25f+Mathf.Sin(b)*.78f,z+.31f),glass);
                    }
                } else if(level==1) {
                    Front(x,z+.035f,2.46f,top+.21f,top+.46f,Shade);
                    Mould(x,z+.08f,2.81f,top+.4f,top+.54f,.37f,Trim);
                    Gable(x,z+.32f,top+.54f,2.7f,.49f,bay%2==0);
                    for(int s=-1;s<=1;s+=2)Mould(x+s*1.09f,z+.1f,.2f,top+.15f,top+.45f,.25f,Stone);
                } else if(level==2) {
                    Mould(x,z+.08f,2.51f,top+.23f,top+.37f,.26f,Trim);
                }
            }
            void Pier(float x,float z) {
                Mould(x,z,.77f,4.22f,Cap,.245f,Trim);
                if(small)return;
                Mould(x,z,1.06f,4.18f,4.64f,.38f,Stone);
                Mould(x,z,.92f,4.65f,4.79f,.32f,Trim);
                Mould(x,z,.93f,15.25f,15.53f,.33f,Stone);
                Mould(x,z,1.2f,15.52f,Cap,.44f,Trim);
            }
            void Balusters(float x,float z,float width,float y,bool iron=false) {
                int c=iron?Iron:Trim;
                float h=iron?.9f:1.06f;
                if(small){Front(x,z,width,y,y+h,BaseStone);return;}
                int n=Mathf.CeilToInt(width/(iron?.19f:.335f));
                for(int i=0;i<n;i++) {
                    float a=x-width/2+(i+.5f)*width/n;
                    Front(a,z,iron?.04f:.121f,y,y+h,c);
                    if(!iron)Front(a,z+.014f,.205f,y+.15f,y+.46f,Stone);
                }
                Mould(x,z-.085f,width,y,y+.125f,.17f,iron?Iron:Stone);
                Mould(x,z-.1f,width,y+h-.14f,y+h,.22f,c);
            }
            void Facade(int index) {
                yaw=heading+index*Mathf.PI*.5f;
                bool north=index==0,south=index==2,side=!north&&!south;
                int bays=side?3:5;
                float z=side?Half:Depth,w=side?Depth:Half,pitch=side?3.6f:4.48f;
                for(int i=-bays;i<=bays;i++) {
                    if(south && Mathf.Abs(i)<=1)continue;
                    float x=i*pitch;
                    if(!north)Window(x,z,0,i);
                    Window(x,z,1,i,north && i==0);
                    Window(x,z,2,i);
                }
                for(int i=-bays-1;i<=bays;i++){
                    float x=(i+.5f)*pitch;
                    if(south && Mathf.Abs(x)<7.2f)continue;
                    Pier(x,z);
                }
                if(!small) {
                    for(int j=1;j<8;j++)Front(0,z+.015f,2*w,j*.473f,j*.473f+.027f,Shade);
                    for(int i=-bays;i<=bays;i++){
                        float x=i*pitch;
                        if((south||north)&&Mathf.Abs(i)<2)continue;
                        Balusters(x,z,pitch-.64f,17.28f);
                    }
                    for(int i=-bays-1;i<=bays;i++)
                        Mould((i+.5f)*pitch,z-.4f,.73f,17.26f,18.39f,.66f,Trim);
                    int count=side?42:84;
                    for(int i=0;i<count;i++)
                        Mould((i+.5f)*2*w/count-w,z,.21f,16.43f,16.77f,.46f,Stone);
                }
                yaw=heading;
            }
            void Column(float x,float z) {
                if(small){Drum(6,.66f,.54f,Porch,Cap,Trim,0,x,z);return;}
                Box(1.54f,1.54f,Porch,4.34f,Trim,0,x,z);
                Drum(12,.77f,.77f,4.34f,4.51f,BaseStone,0,x,z);
                Drum(12,.73f,.61f,4.51f,4.74f,Trim,0,x,z);
                Drum(16,.6f,.52f,4.74f,15.1f,Trim,0,x,z);
                Drum(12,.58f,.59f,15.08f,15.21f,Stone,0,x,z);
                Drum(12,.53f,.7f,15.21f,15.58f,Trim,0,x,z);
                Box(1.51f,1.51f,15.58f,Cap,Trim,0,x,z);
                for(int s=-1;s<=1;s+=2) {
                    Beam(V(x+s*.52f,15.4f,z-.58f),V(x+s*.52f,15.4f,z+.58f),.19f,Stone,0,6);
                    Front(x+s*.52f,z+.59f,.18f,15.31f,15.49f,BaseStone);
                }
            }
            void North() {
                Box(15.5f,8.6f,-2,Porch,BaseStone,0,0,17.19f);
                for(int i=0;i<4;i++)Column((i-1.5f)*4.52f,20.59f);
                for(int i=-1;i<=1;i+=2) {
                    Column(i*6.78f,16.8f);
                    if(!small)Column(i*6.78f,13.9f);
                }
                Box(15.45f,8.47f,Cap,16.72f,Stone,0,0,17.07f);
                Box(15.96f,8.68f,16.73f,17.21f,Trim,0,0,17.18f);
                // Fill the soffit, then recess the tympanum behind its cornice.
                Quad(V(-7.7f,Cap,13),V(7.7f,Cap,13),V(7.7f,Cap,21.3f),V(-7.7f,Cap,21.3f),Shade);
                Loft(Rect(15.83f,8.6f,17.21f,0,17.15f),Rect(.09f,8.6f,20.48f,0,17.15f),BaseStone);
                Gable(0,21.49f,17.36f,14.79f,2.86f,false);
                if(!small) {
                    Gable(0,21.54f,17.43f,13.64f,2.48f,false);
                    for(int i=0;i<26;i++)Mould((i-12.5f)*.574f,21.34f,.21f,16.58f,16.8f,.15f,Trim);
                    for(int s=-1;s<=1;s+=2) {
                        Vector3 p=V(s*8.14f,17.12f,21.64f),q=V(0,20.55f,21.64f);
                        Beam(p,q,.19f,Trim,0,4);
                        Beam(p,q-V(0,.19f,0),.08f,Trim,0,4);
                        // The mirrored roof pitches need opposite winding.
                        var ridge=Vector3.forward*8.5f;
                        if(s<0)Quad(p,q,q-ridge,p-ridge,Roof);
                        else Quad(q,p,p-ridge,q-ridge,Roof);
                        Beam(V(s*6.2f,4.12f,22.03f),V(s*6.2f,5.14f,22.03f),.05f,Iron);
                        Drum(6,.19f,.27f,5.14f,5.67f,0xffdeaa,5,s*6.2f,22.03f);
                        Drum(6,.37f,.03f,5.67f,5.99f,Iron,0,s*6.2f,22.03f);
                    }
                    Beam(V(0,15.9f,17),V(0,11.4f,17),.046f,Iron);
                    Drum(8,.32f,.49f,10.26f,11.4f,0xffdc9a,5,0,17);
                }
                for(int i=0;i<7;i++)
                    Box(14-i*.12f,.38f,2.91f,Porch-.16f*i,Trim,0,0,21.65f+i*.36f);
                // Raised drive returns to grade at the ends of the building.
                Box(33,10,-2,2.93f,Drive,0,0,19);
                for(int s=-1;s<=1;s+=2) {
                    Quad(V(s*16.5f,2.93f,14),V(s*16.5f,2.93f,24),V(s*30,.13f,24),V(s*30,.13f,14),Drive);
                    for(int j=0;j<2;j++) {
                        float z=14+j*10;
                        Quad(V(s*16.5f,-1,z),V(s*30,-1,z),V(s*30,.13f,z),V(s*16.5f,2.93f,z),Stone);
                        Beam(V(s*16.5f,3.02f,z),V(s*30,.22f,z),.15f,Trim,0,4);
                    }
                    Box(9.6f,.5f,.2f,3.14f,Trim,0,s*11.8f,24);
                    Balusters(s*11.8f,24,9.6f,3.14f);
                }
                if(!small) {
                    for(int i=0;i<16;i++)Box(14+.5f*i,.37f,-1,2.94f-.177f*i,Pale,0,0,24.18f+i*.36f);
                } else Box(14,.4f,-1,2.9f,Stone,0,0,24);
            }
            // Arc centred on the south face. All angular dimensions are radians.
            static Vector3 Bow(float radius,float angle,float y) {
                return V(Mathf.Sin(angle)*radius,y,-11.7f-radius*Mathf.Cos(angle));
            }
            void Hemicycle(float radius,float low,float top,int col,bool deck=false) {
                int n=small?10:24;
                for(int i=0;i<n;i++){
                    float a=Mathf.Lerp(-1.46f,1.46f,(float)i/n),b=Mathf.Lerp(-1.46f,1.46f,(i+1f)/n);
                    Vector3 u=Bow(radius,a,low),v=Bow(radius,b,low),w=Bow(radius,b,top),x=Bow(radius,a,top);
                    Quad(v,u,x,w,col);
                    if(deck)Triangle(V(0,top,-11.7f),w,x,Stone);
                }
            }
            void South() {
                Hemicycle(6.65f,-2,17.12f,Stone,true);
                Hemicycle(11,-2,Porch,BaseStone,true);
                Hemicycle(11.28f,3.74f,Porch,Trim,true);
                Hemicycle(10.92f,10.01f,10.44f,Trim,true);
                Hemicycle(11.04f,Cap,16.84f,Stone);
                Hemicycle(11.34f,16.84f,17.24f,Trim,true);
                Hemicycle(11,17.24f,18.19f,small?Stone:Shade);
                Hemicycle(11.21f,18.19f,18.38f,Trim);
                for(int i=0;i<6;i++){
                    var t=Bow(10.22f,(i-2.5f)*.497f,0);
                    Column(t.x,t.z);
                }
                Vector3 saved=origin;
                for(int i=-2;i<=2;i++) {
                    float a=i*.537f;
                    origin=saved+Rotate(Bow(6.66f,a,0),heading);
                    yaw=heading+Mathf.PI+a;
                    Window(0,0,1,i,i==0);Window(0,0,2,i);
                }
                for(int i=-3;i<=3;i++) {
                    float a=i*.401f;
                    origin=saved+Rotate(Bow(11.01f,a,0),heading);
                    yaw=heading+Mathf.PI+a;
                    Front(0,0,2.72f,-.2f,1.85f,Iron);
                    for(int j=0;j<(small?4:10);j++) {
                        float u=j*Mathf.PI/(small?4:10),v=(j+1)*Mathf.PI/(small?4:10);
                        var p=V(1.36f*Mathf.Cos(u),1.85f+1.36f*Mathf.Sin(u),.013f);
                        var q=V(1.36f*Mathf.Cos(v),1.85f+1.36f*Mathf.Sin(v),.013f);
                        Triangle(V(0,1.85f,.012f),p,q,Iron);
                        if(!small)Quad(p,p*1.068f,q*1.068f,q,Trim);
                    }
                }
                if(!small)for(int i=-9;i<=9;i++) {
                    float a=i*.151f;
                    origin=saved+Rotate(Bow(10.94f,a,0),heading);
                    yaw=heading+Mathf.PI+a;
                    Balusters(0,0,1.67f,10.43f,true);
                    Balusters(0,.1f,1.67f,17.23f);
                }
                origin=saved;yaw=heading;
                for(int side=-1;side<=1;side+=2) {
                    if(small) {
                        Quad(V(side*8,4,-16),V(side*8,4,-20),V(side*17,.15f,-20),V(side*17,.15f,-16),Trim);
                        continue;
                    }
                    for(int i=0;i<23;i++){
                        float x=side*(8+i*.386f),h=Porch-i*.172f;
                        Box(.39f,3,-.3f,h,Stone,0,x,-17.9f);
                    }
                    for(int j=0;j<2;j++) {
                        float z=-16.46f-j*2.88f;
                        Beam(V(side*8,4.97f,z),V(side*16.58f,1.12f,z),.073f,Iron,0,4);
                        for(int i=0;i<23;i++){
                            float x=side*(8+i*.386f),h=Porch-i*.172f;
                            Front(x,z,.066f,h-.08f,h+.93f,Iron);
                        }
                    }
                }
            }
            void Skyline() {
                Box(46,21,17.04f,19.83f,Stone);
                Loft(Rect(46.6f,21.3f,19.84f),Rect(38,14,21.3f),Roof);
                for(int i=0;i<4;i++){
                    yaw=heading+i*Mathf.PI*.5f;
                    bool side=i%2!=0;
                    float z=side?23:10.5f;
                    for(int j=side?-2:-5;j<=(side?2:5);j++){
                        float x=j*4.04f;
                        Front(x,z+.03f,1.27f,18.11f,19.43f,0x455257);
                        if(!small){
                            Front(x,z+.06f,.07f,18.1f,19.43f,Trim);
                            Front(x,z+.06f,1.27f,18.76f,18.82f,Trim);
                            Mould(x,z,1.57f,19.43f,19.57f,.18f,Trim);
                        }
                    }
                }
                yaw=heading;
                for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2) {
                    float x=i*17.4f,z=j*8.44f;
                    Box(2.31f,1.2f,19.6f,22.41f,Stone,15,x,z);
                    Box(2.56f,1.47f,22.4f,22.65f,Trim,0,x,z);
                    if(!small)Box(2.1f,1,22.65f,22.69f,Dark,0,x,z);
                }
                if(!small){
                    for(int j=-1;j<=1;j+=2){
                        Box(4,2,21.27f,21.75f,BaseStone,0,10*j,0);
                        Box(3.8f,1.9f,21.74f,21.88f,0x6d7e85,0,10*j,0);
                        for(int a=-16;a<=16;a++) {
                            float x=a*1.06f;
                            Beam(V(x,21.33f,7*j),V(x,19.92f,10.63f*j),.026f,Steel,0,3);
                        }
                    }
                }
                Beam(V(0,21.27f,0),V(0,27.5f,0),.09f,Trim,0,6);
                int pieces=small?3:10;
                for(int i=0;i<pieces;i++){
                    float a=(float)i/pieces,b=(i+1f)/pieces;
                    Vector3 p=V(a*3.55f,27.42f-.29f*a,.37f*Mathf.Sin(a*9));
                    Vector3 q=V(b*3.55f,27.42f-.29f*b,.37f*Mathf.Sin(b*9));
                    for(int j=0;j<13;j++){
                        float u=-j*.147f,v=-(j+1)*.147f;
                        Quad(p+Vector3.up*v,q+Vector3.up*v,q+Vector3.up*u,p+Vector3.up*u,
                            j<7&&a<.4f?0x253557:j%2==0?0xb03142:Trim);
                    }
                }
            }
            void Grounds() {
                if(small)return;
                for(int s=-1;s<=1;s+=2) {
                    Box(11,3.25f,-.88f,.23f,0x324632,0,18*s,25.69f);
                    Box(9.4f,1.91f,.23f,.32f,0x524636,0,18*s,25.69f);
                    for(int j=0;j<18;j++) {
                        float x=s*(13.64f+j*.52f);
                        Drum(5,.55f,.36f,.32f,.73f,j%3==0?0x426338:0x526945,11,x,25.94f);
                        Drum(5,.33f,.29f,.7f,.84f,j%3==0?0xecd9b2:0xb74245,0,x,26.16f);
                    }
                    for(int j=0;j<5;j++){
                        float x=s*(10.16f+3.4f*j);
                        Drum(8,1.55f,1.9f,.1f,1.35f,j%2==0?0x374e33:0x395236,11,x,24.12f);
                        Drum(8,1.91f,.54f,1.35f,2.25f,j%2==0?0x4c6241:0x46623b,11,x,24.12f);
                    }
                }
            }
            void Wings() {
                // Traditional garden colonnades. Keep the separate wings below the main cornice.
                for(int side=-1;side<=1;side+=2){
                    float x=side*48f;
                    Box(45,13.5f,-2,.48f,BaseStone,0,x,-1);
                    Box(45,6.5f,.48f,5.87f,BaseStone,15,x,-1);
                    Box(45,14.1f,5.87f,6.58f,Trim,0,x,-1);
                    Box(45,13.55f,6.58f,6.75f,Roof,0,x,-1);
                    float cx=side*85,h=side<0?9.6f:8.25f;
                    Box(36,41,-3,h,Stone,15,cx,-17);
                    Box(36.8f,41.8f,h,h+.45f,Trim,0,cx,-17);
                    Box(36,41,h+.45f,h+.79f,Roof,0,cx,-17);
                    if(small)continue;
                    for(int face=-1;face<=1;face+=2){
                        for(int k=0;k<=12;k++){
                            float u=side*(26+k*3.5f),z=-1+face*5.43f;
                            Box(.96f,.96f,.48f,.74f,Trim,0,u,z);
                            Drum(8,.352f,.285f,.74f,5.55f,Stone,0,u,z);
                            Box(.85f,.85f,5.55f,5.89f,Trim,0,u,z);
                            if(k<12){
                                Front(u+side*1.76f,-1+face*3.28f,1.58f,1.1f,4.54f,0x334456,9);
                                Front(u+side*1.76f,-1+face*3.30f,.086f,1.1f,4.54f,Trim);
                            }
                        }
                        for(int i=0;i<10;i++)for(int j=0;j<2;j++){
                            float u=cx-15.3f+3.4f*i,t=-17+face*20.5f,bottom=1.15f+j*3.75f;
                            Front(u,t+face*.03f,1.9f,bottom-.15f,bottom+2.68f,Trim);
                            Front(u,t+face*.05f,1.56f,bottom,bottom+2.48f,0x42545d,9);
                            Front(u,t+face*.06f,.09f,bottom,bottom+2.48f,Trim);
                            Front(u,t+face*.065f,1.6f,bottom+1.33f,bottom+1.44f,Trim);
                        }
                    }
                    Box(43,1.44f,.03f,.67f,0x385334,11,x,7.46f);
                    Box(41,1.1f,.67f,.82f,0x923f38,0,x,7.49f);
                }
            }
            public void Build() {
                Box(51.2f,26.1f,-3,4.08f,BaseStone,15);
                Box(51.2f,26.1f,4.08f,Cap,Stone,15);
                Box(51.83f,26.74f,3.75f,4.18f,Trim);
                Box(51.84f,26.75f,Cap,16.74f,Stone);
                Box(52.4f,27.2f,16.74f,17.29f,Trim);
                if(!small){
                    Box(52.01f,26.94f,16.01f,16.12f,Trim);
                    Box(52.5f,27.28f,17.14f,17.28f,Stone);
                    Box(51.83f,26.75f,17.26f,17.42f,Shade);
                }else Box(51.6f,26.48f,17.25f,18.29f,BaseStone);
                for(int i=0;i<4;i++)Facade(i);
                North();South();Skyline();Grounds();Wings();
            }
        }
    }
}
