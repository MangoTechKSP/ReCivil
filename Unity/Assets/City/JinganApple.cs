using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void JinganApple(){
            new TempleSquare(m,glass,origin,far).Build();
        }
        // Local north looks toward the south gate of Jing'an Temple. The simulator
        // has no cut terrain here. The lower Forum is just above tile grade.
        sealed class TempleSquare:Form {
            const float Pi=Mathf.PI,Centre=18.9f,Floor=.16f,Entry=2.72f,Upper=Entry+2.5f;
            const float Bowl=14.37f,Run=.386f,Rim=Bowl+15*Run,Front=16.8f,Half=15.2f/Front;
            const float Soffit=6.92f,Top=7.43f,Rear=-23.65f;
            const int Stone=0xd6d2c8,Ash=0xc0beb9,Smoke=0xa3a199,Joint=0x767570,Iron=0x394142;
            const int Oak=0xc89665,Maple=0xd9b183,Walnut=0x865d40,Inox=0xb4b6b5,Ink=0x23272a;
            const int Warm=0xffe0b1,Grass=0x667a4b,Leaf=0x435939;
            readonly bool far;
            readonly Batch clear;
            static readonly Vector3 X=Vector3.right,U=Vector3.up,Z=Vector3.forward;
            public TempleSquare(Batch batch,Batch panes,Vector3 p,bool distant):base(batch,p,30.52f*Mathf.Deg2Rad){
                clear=panes;far=distant;
            }
            static Vector3 A(float a,float r,float y)=>V(r*Mathf.Sin(a),y,Centre+r*Mathf.Cos(a));
            static Vector3 S(float a,float r,float y)=>V(r*Mathf.Sin(a),y,Centre-r*Mathf.Cos(a));
            static Vector3 H(Vector3 p,float h){p.y=h;return p;}
            static Vector3 P(float x,float z)=>V(x,0,z);
            static float Mix(float a,float b,int i,int n)=>a+(b-a)*i/n;
            static Vector3 Out(float a)=>V(Mathf.Sin(a),0,Mathf.Cos(a));
            void Power(int start,int gain){for(int i=start;i<m.V.Count;i++)m.SetLamp(i,(byte)gain);}
            void F(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int kind=0,int gain=255){
                if(showroom && kind!=5){
                    gain=Spill(tint,Vector3.Cross(b-a,d-a).normalized);
                    tint=Warmth(tint);kind=5;
                }
                int v=m.V.Count;Quad(a,b,c,d,tint,kind);if(gain<255)Power(v,gain);
            }
            void Face(Vector3 a,Vector3 b,float y,float h,int c,int kind=0,int gain=255){
                F(H(a,y),H(b,y),H(b,h),H(a,h),c,kind,gain);
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c,int tint,int kind=0,int gain=255){
                int k=m.V.Count;m.Tri(World(a),World(b),World(c),tint,kind);if(gain<255)Power(k,gain);
            }
            // Triangulate slopes explicitly. Faceted surfaces must retain a valid
            // normal on both halves of a changing camber or radius.
            void Skin(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int kind=0){
                Tri(a,b,c,tint,kind);Tri(a,c,d,tint,kind);
            }
            void Plate(float x,float z,float w,float d,float y,int c,int style=0,int gain=255,bool down=false){
                var a=Rect(w,d,y,x,z);F(a[0],down?a[3]:a[1],a[2],down?a[1]:a[3],c,style,gain);
            }
            void Slab(float x,float z,float w,float d,float low,float high,int tint,int style=0){
                var p=Rect(w,d,0,x,z);
                for(int i=0;i<4;i++)Face(p[i],p[(i+1)%4],low,high,tint,style);
                Plate(x,z,w,d,high,tint,style);
            }
            void Tube(Vector3 a,Vector3 b,float r,int c,int sides=4){
                Beam(a,b,r,c,41,sides);
            }
            void Pane(Vector3 a,Vector3 b,float low,float high,int tint=0x94b9c6){
                if(!far && clear!=null)clear.Face(World(H(a,low)),World(H(b,low)),World(H(b,high)),World(H(a,high)),tint,18);
            }
            void RingTop(float a,float b,float inner,float outer,float h,int c,int kind=0,int gain=255){
                F(A(a,outer,h),A(b,outer,h),A(b,inner,h),A(a,inner,h),c,kind,gain);
            }
            void Curve(float a,float b,float r,float y,float h,int c,int kind=0,int gain=255){
                Face(A(b,r,0),A(a,r,0),y,h,c,kind,gain);
            }
            void Trim(Vector3 a,Vector3 b,float height,float depth,float width,int tint,int kind=41){
                var p=(a+b)*.5f;Box((b-a).magnitude,width,height,height+depth,tint,kind,p.x,p.z,Mathf.Atan2(b.z-a.z,b.x-a.x));
            }
            // Local spill is encoded in the existing powered material. There are no
            // scene lights or extra render passes. All these surfaces follow damage.
            bool showroom;
            int Spill(int c,Vector3 n){
                float s=n.y>.8f?1:n.y<-.8f?.64f:.82f;
                if(c==Maple || c==Oak || c==Walnut)return Mathf.RoundToInt(135*s);
                if(c==Inox || c==Iron || c==LeadColour)return 51;
                if(c==Ink || c==Joint)return 12;
                return Mathf.RoundToInt(137*s);
            }
            int Warmth(int colour){
                if(colour==Stone || colour==Ash)return 0xe5d7c8;
                return colour;
            }
            void Column(float x,float z,float low,float high,float r){
                int count=far?10:24;
                Vector3 Point(int j,float y)=>P(x,z)+Polar(r,y,-2*Pi*j/count);
                int Value(int index){
                    float t=2*Pi*index/count;
                    return Mathf.RoundToInt(91+23*Mathf.Cos(t*2.03f)+31*Mathf.Cos(t*5));
                }
                for(int j=0;j<count;j++){
                    var a=Point(j,low);var b=Point(j+1,low);
                    int k=m.V.Count;
                    F(a,b,H(b,high),H(a,high),0xc2beb9,5,96);
                    for(int i=0;i<4;i++)m.SetLamp(k+i,(byte)(Value(j+(i==1 || i==2?1:0))+(i>1?13:-13)));
                }
            }
            void GlowFloor(float a,float b){
                // A smooth, low-intensity pool fades from the door to the outer ring.
                float w=Mathf.Max(0,-Mathf.Cos((a+b)*.5f));
                int gain=20+Mathf.RoundToInt(77*w*w);
                var center=V(0,Entry,Centre);int k=m.V.Count;
                Tri(A(a,Bowl,Entry),A(b,Bowl,Entry),center,0xe3dcd1,5,gain);
                m.SetLamp(k+2,19);
            }

            public void Build(){
                Court();Retail();Crown();Landscape();Colonnade();
            }

            void Court(){
                // Five 500 mm seat terraces are interrupted by four flights. Each
                // flight rises 2.50 m on fifteen treads with its own centre rail.
                float[] breaks={-Pi*.5f,-1.01f,-.884f,-.374f,-.248f,.248f,.374f,.884f,1.01f,Pi*.5f};
                for(int k=0;k<breaks.Length-1;k++){
                    float t=breaks[k],end=breaks[k+1];
                    bool flight=(k&1)!=0,portal=k==6;
                    int n=flight?(far?2:4):(far?6:12);
                    for(int i=0;i<n;i++){
                        float a=Mix(t,end,i,n),b=Mix(t,end,i+1,n);
                        Lower(a,b);
                        if(flight){
                            for(int j=0;j<15;j++){
                                float r=Bowl+Run*j,y=Entry+j/6f;
                                Curve(a,b,r,y,y+1/6f,Stone,5,63);
                                RingTop(a,b,r,r+Run,y+1/6f,j%3==2?Stone:0xd0ccc4,5,42);
                                Curve(a,b,r-.027f,y+.081f,y+.141f,Warm,5,146);
                            }
                        }else if(portal){
                            RingTop(a,b,Bowl,Rim,Entry,Stone);
                            Curve(a,b,Rim,Entry,Upper,Iron,41);
                            Curve(a,b,Rim-.13f,Entry+2.24f,Entry+2.33f,Warm,5,125);
                        }else if(k==0 || k==8){
                            // Ribbed flanks frame the lower transport passage.
                            for(int j=0;j<10;j++){
                                float r=Bowl+Run*1.5f*j;
                                Curve(a,b,r,Entry+j*.25f,Entry+(j+1)*.25f,Smoke);
                                RingTop(a,b,r,r+Run*1.5f,Entry+(j+1)*.25f,Ash);
                            }
                        }else{
                            for(int j=0;j<5;j++){
                                float r=Bowl+3*j*Run,y=Entry+j*.5f;
                                bool shrub=(j==1 || j==4);
                                Curve(a,b,r,y,y+.5f,Stone,5,52);
                                Curve(a,b,r-.026f,y+.052f,y+.134f,Warm,5,144);
                                RingTop(a,b,r,r+3*Run,y+.5f,Stone);
                                RingTop(a,b,r+.02f,r+.51f,y+.544f,Walnut,41);
                                Curve(a,b,r+.02f,y+.499f,y+.544f,Walnut,41);
                                if(!far)for(int l=0;l<5;l++)RingTop(a,b,r+.038f+l*.094f,r+.109f+l*.094f,y+.552f,Oak,41);
                                if(shrub){
                                    float top=y+.86f+.07f*Mathf.Sin(38*(a+b));
                                    Curve(a,b,r+.534f,y+.5f,top,Leaf,0);
                                    RingTop(a,b,r+.534f,r+1.04f,top,i%2==0?Grass:0x617341,0);
                                }
                            }
                        }
                    }
                    if(flight){
                        float a=(t+end)*.5f;
                        for(int j=0;j<4;j++){
                            float r=Bowl+Run*(j*4.6f+.39f),y=Entry+(j*4.6f+.39f)/6;
                            Tube(A(a,r,y-.05f),A(a,r,y+1.02f),.042f,Inox);
                        }
                        Tube(A(a,Bowl-.22f,Entry+.92f),A(a,Rim+.1f,Upper+1.005f),.058f,Inox,6);
                        foreach(float q in new[]{t,end}){
                            bool clockwise=q==t;
                            for(int j=0;j<15;j++){
                                float r=Bowl+j*Run,y=Entry+(j+1)/6f;
                                var l=A(q,r,0);var h=A(q,r+Run,0);
                                Face(clockwise?h:l,clockwise?l:h,Entry-.09f,y,Stone);
                            }
                        }
                    }
                }
                // Split the rear half at the same angles as the curved glass.
                int count=far?20:40;
                for(int i=0;i<count;i++){
                    float a=Mix(-Half,Half,i,count),b=Mix(-Half,Half,i+1,count);
                    Lower(Pi-b,Pi-a);
                    RingTop(Pi-b,Pi-a,Bowl,Front,Entry,0xe9dcc6,5,70);
                }
                for(int j=-1;j<=1;j+=2){
                    int n=far?10:16;
                    for(int i=0;i<n;i++){
                        float a=Mix(Half,Pi*.5f,i,n),b=Mix(Half,Pi*.5f,i+1,n);
                        float l=j==1?Pi-b:Pi+a,r=j==1?Pi-a:Pi+b;
                        Lower(l,r);RingTop(l,r,Bowl,Front,Entry,0xe9dcc6,5,70);
                        Return(a,b,j,i,n);
                    }
                }
                foreach(int sign in new[]{-1,1}){
                    var p=A(sign*Pi*.5f,Front,0);var q=A(sign*Pi*.5f,Rim,0);
                    Face(sign>0?p:q,sign>0?q:p,Entry,Upper,Stone);
                }
                Pavilion();
            }
            void Lower(float a,float b){
                GlowFloor(a,b);
                foreach(float r in new[]{6.4f,9.84f,12.31f})RingTop(a,b,r,r+.028f,Entry+.019f,Smoke,41);
            }
            void Pavilion(){
                // The white roof in the eastern seating bay covers a refreshment
                // counter. The actual transport links are beside the storefront.
                const float a=.374f,b=.884f,c=(a+b)*.5f;
                int n=far?6:12;
                foreach(float q in new[]{a,b}){
                    var p=A(q,Bowl+.33f,0);var h=A(q,Rim,0);
                    var d=Out(q+Pi*.5f)*(q==a?.042f:-.042f);
                    Face(p+d,h+d,Entry,Upper,Stone,5,47);
                    Pane(p,h,Upper,Upper+.91f);
                    Face(A(q,Bowl+.23f,0),A(q,Rim+.05f,0),Upper+.66f,Upper+.82f,Inox,41);
                    Tube(H(p,Upper+.95f),H(h,Upper+.95f),.05f,Steel);
                    Tube(H(p,Entry),H(p,Upper+.65f),.059f,Steel);
                }
                for(int i=0;i<n;i++){
                    float t=Mix(a,b,i,n),u=Mix(a,b,i+1,n);
                    RingTop(t,u,Bowl+.23f,Rim+.05f,Upper+.82f,ShellColour,41);
                    F(A(u,Rim+.05f,Upper+.66f),A(t,Rim+.05f,Upper+.66f),
                        A(t,Bowl+.23f,Upper+.66f),A(u,Bowl+.23f,Upper+.66f),ShellColour,5,110);
                    Face(A(t,Rim+.05f,0),A(u,Rim+.05f,0),Upper+.66f,Upper+.82f,Inox,41);
                    Curve(t,u,Bowl+.23f,Upper+.66f,Upper+.82f,Inox,41);
                    Curve(t,u,Bowl+.44f,Upper+.56f,Upper+.649f,Warm,5,164);
                    Curve(t,u,Rim-.08f,Entry+.07f,Upper+.57f,0xddc8aa,5,93);
                    if(i>0 && i<n-1)Curve(t,u,Rim-.102f,Entry+.48f,Entry+1.31f,Maple,5,90);
                    if(i==0 || i==n-1){
                        Curve(t,u,Bowl+1.94f,Entry,Entry+.22f,Stone,5,80);
                        Pane(A(u,Bowl+1.94f,0),A(t,Bowl+1.94f,0),Entry+.22f,Upper+.63f);
                    }
                }
                var along=Out(c+Pi*.5f);
                Vector3 At(float x,float y,float r)=>A(c,r,y)+along*x;
                void Bar(float x0,float x1,float r,float d,float low,float high,int tint,int gain){
                    var l=At(x0,0,r);var h=At(x1,0,r);
                    var u=At(x0,0,r+d);var v=At(x1,0,r+d);
                    Face(h,l,low,high,tint,5,gain);
                    Face(l,u,low,high,tint,5,gain);
                    Face(v,h,low,high,tint,5,gain);
                    Face(u,v,low,high,tint,5,gain);
                    F(H(l,high),H(u,high),H(v,high),H(h,high),tint,5,gain);
                }
                foreach(int sign in new[]{-1,1}){
                    var p=At(sign*3.24f,0,Bowl+1.84f);
                    Tube(H(p,Entry),H(p,Upper+.68f),.071f,Inox);
                    Tube(H(p,Entry+.16f),At(sign*3.63f,Entry+.16f,Rim-.61f),.06f,Steel);
                    Pane(p,At(sign*3.63f,0,Rim-.61f),Entry+.13f,Upper+.6f);
                    Bar(sign*2.66f-.36f,sign*2.66f+.36f,Bowl+4.1f,.5f,Entry,Entry+.82f,Maple,77);
                    Bar(sign*2.66f-.31f,sign*2.66f+.31f,Bowl+4.12f,.47f,Entry+.82f,Entry+1.44f,Inox,102);
                }
                Bar(-3.24f,3.24f,Bowl+1.88f,.74f,Entry,Entry+.85f,Maple,101);
                Bar(-3.31f,3.31f,Bowl+1.8f,.85f,Entry+.85f,Entry+.93f,Stone,125);
                Bar(-2.83f,-.69f,Bowl+2.04f,.46f,Entry+.93f,Entry+1.33f,Iron,71);
                Bar(-2.81f,-.71f,Bowl+2.035f,.022f,Entry+.99f,Entry+1.28f,0xe5c495,146);
                for(int i=0;i<3;i++){
                    float w=-1.83f+1.28f*i;
                    Bar(w,w+1.11f,Rim-.65f,.046f,Entry+1.52f,Entry+2.19f,Ink,42);
                    for(int j=0;j<4;j++)Bar(w+.092f,w+.94f-j*.082f,Rim-.67f,.028f,Entry+1.63f+.13f*j,Entry+1.678f+.13f*j,Stone,125);
                }
                if(!far)foreach(float x in new[]{-1.86f,1.86f}){
                    var p=At(x,Entry,Bowl+.46f);
                    Tube(p,p+.73f*U,.049f,Steel);
                    Drum(9,.42f,.42f,Entry+.73f,Entry+.78f,ShellColour,41,p.x,p.z);
                    foreach(int j in new[]{-1,1}){
                        float u=x+.69f*j;
                        Bar(u-.19f,u+.19f,Bowl+.3f,.39f,Entry+.412f,Entry+.46f,Stone,74);
                        Bar(u-.19f,u+.19f,Bowl+.64f,.059f,Entry+.46f,Entry+.81f,Stone,74);
                        Tube(At(u,Entry,Bowl+.49f),At(u,Entry+.43f,Bowl+.49f),.059f,Steel);
                    }
                }
            }
            const int ShellColour=0xe1e0d8,LeadColour=0x62696c;
            void Return(float a,float b,int sign,int i,int count){
                // Narrow stone piers turn into the two flanking underground links.
                Vector3 Pt(float q,float r)=>S(sign*q,r,0);
                var l=Pt(sign>0?a:b,Front);var h=Pt(sign>0?b:a,Front);
                float q1=1-(a-Half)/(Pi*.5f-Half),q2=1-(b-Half)/(Pi*.5f-Half);
                float h1=Upper+(Top-Upper)*q1,h2=Upper+(Top-Upper)*q2;
                float y1=sign>0?h1:h2,y2=sign>0?h2:h1;
                bool passage=i>=count/3 && i<count-2;
                float lintel=passage?Entry+2.49f:Entry;
                F(H(l,lintel),H(h,lintel),H(h,y2),H(l,y1),Stone,5,i<count/3?72:41);
                if(passage){
                    var x=Pt(sign>0?a:b,22.35f);var z=Pt(sign>0?b:a,22.35f);
                    F(l+U*Entry,h+U*Entry,z+U*Entry,x+U*Entry,0xe5d9c9,5,85);
                    F(H(h,lintel),H(l,lintel),H(x,lintel),H(z,lintel),Maple,5,131);
                    Face(x,z,Entry,lintel,Walnut,5,74);
                    var mid=(x+z)*.5f;
                    var step=(z-x)*.38f;
                    var near=mid+(l+h-x-z)*.026f;
                    Face(near-step,near+step,Entry,Entry+1.98f,i%3==1?0x947961:0x816549,5,110);
                    var lamp=(l+h+x+z)*.25f;
                    Plate(lamp.x,lamp.z,.137f,.137f,lintel-.028f,Warm,5,188,true);
                    Face(x*.98f+P(0,Centre)*.02f,z*.98f+P(0,Centre)*.02f,Entry+2.05f,Entry+2.17f,Warm,5,151);
                    if(i==count/3 || i==count-3){
                        float angle=i==count/3?a:b;
                        var p=Pt(angle,Front);var v=Pt(angle,22.36f);
                        bool left=(i==count/3)==(sign>0);Face(left?p:v,left?v:p,Entry,lintel,Stone);
                    }
                }
                var outer1=Pt(sign>0?a:b,Rim+2.34f+.55f*(sign>0?q1:q2));var outer2=Pt(sign>0?b:a,Rim+2.34f+.55f*(sign>0?q2:q1));
                Skin(H(l,y1),H(h,y2),H(outer2,y2),H(outer1,y1),Stone);
            }

            void Seal(Vector3 centre,Vector3 normal,float scale,int colour,int gain){
                // Draw the bite and leaf as independent contours on each stone reveal.
                var right=Vector3.Cross(normal,U);
                Vector3 Q(float x,float y)=>centre+(right*x+U*y)*scale;
                void Cut(params Vector3[] points){
                    var p=new List<Vector3>(points);
                    float Sign(Vector3 a,Vector3 b,Vector3 c)=>Vector3.Dot(Vector3.Cross(b-a,c-a),normal);
                    float area=0;
                    for(int i=0;i<p.Count;i++)area+=Sign(centre,p[i],p[(i+1)%p.Count]);
                    if(area<0)p.Reverse();
                    while(p.Count>2){
                        bool cut=false;
                        for(int i=0;i<p.Count;i++){
                            var a=p[(i+p.Count-1)%p.Count];var b=p[i];var c=p[(i+1)%p.Count];
                            if(Sign(a,b,c)<.000001f)continue;
                            bool blocked=false;
                            foreach(var q in p){
                                if(q==a || q==b || q==c)continue;
                                if(Sign(a,b,q)>=0 && Sign(b,c,q)>=0 && Sign(c,a,q)>=0){blocked=true;break;}
                            }
                            if(blocked)continue;
                            Tri(a,b,c,colour,5,gain);p.RemoveAt(i);cut=true;break;
                        }
                        if(!cut)throw new System.InvalidOperationException("Jing'an emblem contour");
                    }
                }
                Cut(Q(.01f,.273f),Q(.16f,.329f),Q(.26f,.344f),Q(.359f,.32f),Q(.435f,.272f),Q(.484f,.212f),
                    Q(.416f,.16f),Q(.375f,.10f),Q(.355f,.022f),Q(.362f,-.041f),Q(.398f,-.119f),Q(.456f,-.17f),
                    Q(.516f,-.196f),Q(.458f,-.331f),Q(.353f,-.47f),Q(.288f,-.528f),Q(.218f,-.54f),Q(.116f,-.504f),
                    Q(.028f,-.486f),Q(-.05f,-.491f),Q(-.15f,-.534f),Q(-.229f,-.54f),Q(-.314f,-.497f),Q(-.406f,-.38f),
                    Q(-.481f,-.227f),Q(-.522f,-.05f),Q(-.511f,.083f),Q(-.469f,.186f),Q(-.385f,.28f),Q(-.275f,.333f),Q(-.167f,.335f));
                Cut(Q(-.005f,.345f),Q(.003f,.416f),Q(.041f,.496f),Q(.109f,.568f),Q(.225f,.615f),
                    Q(.213f,.531f),Q(.178f,.459f),Q(.125f,.394f),Q(.062f,.354f));
            }
            const float FoyerBack=-6.72f,HalfRoom=18.12f,HalfStair=2.45f;
            void Retail(){
                showroom=true;
                // A 30.4 m curved run leaves a physical opening on the temple axis.
                int seg=far?20:40;
                float limit=Front*Mathf.Sin(Half);
                float cheek=Centre-Front*Mathf.Cos(Half);
                for(int i=0;i<seg;i++){
                    float a=Mix(-Half,Half,i,seg),b=Mix(-Half,Half,i+1,seg);
                    var p=S(a,Front,0);var q=S(b,Front,0);
                    var l=P(p.x,-.72f);var r=P(q.x,-.72f);
                    F(p+U*Entry,q+U*Entry,r+U*Entry,l+U*Entry,Stone);
                    bool door=Mathf.Abs((a+b)*.5f)<Half*.1f;
                    float bottom=door?Entry+2.92f:Entry;
                    Pane(p,q,bottom,Soffit-.044f,0xb2ccdb);
                    Face(p,q,Soffit-.087f,Soffit,Iron,41);
                    Face(p,q,Entry+2.92f,Entry+2.972f,Inox,41);
                    if(!door)Face(p,q,Entry,Entry+.071f,LeadColour,41);
                    if(i%(seg/10)==0 && i!=seg/2)Tube(H(p,Entry),H(p,Soffit),.023f,Inox);
                    // The soffit follows the concave storefront all the way to the nose.
                    float e=Front-1.06f;
                    var u=S(a,e,Soffit-.012f);var v=S(b,e,Soffit-.012f);
                    F(v,u,p+U*Soffit,q+U*Soffit,Oak,41);
                    F(u,v,H(v,Top),H(u,Top),Stone,5,46);
                    F(H(u,Top),H(v,Top),H(q,Top),H(p,Top),ShellColour,5,32);
                    Pane(H(u,0),H(v,0),Top,Top+1.09f,0x9ebeca);
                    Face(u,v,Top+1.068f,Top+1.107f,Inox,41);
                    if(!far){
                        var z=S(a,e+.077f,Soffit-.035f);
                        F(H(l,Soffit),H(r,Soffit),H(q,Soffit),H(p,Soffit),Maple,5,168);
                        Tube(z,H(l,Soffit-.037f),.012f,Walnut,3);
                        if(i%3==1)Plate(p.x,p.z-.58f,.108f,.115f,Soffit-.067f,Warm,5,192,true);
                    }else F(H(l,Soffit),H(r,Soffit),H(q,Soffit),H(p,Soffit),Maple,5,168);
                }
                foreach(int s in new[]{-1,1}){
                    float x=limit*s;
                    float z=Centre-Front*Mathf.Cos(Half*.1f);
                    var v=P(s*Front*Mathf.Sin(Half*.1f),z);
                    Tube(v+U*Entry,v+U*(Entry+2.92f),.056f,Inox);
                    var d=v+P(s*1.27f,-.41f);
                    Pane(s>0?v:d,s>0?d:v,Entry,Entry+2.9f);
                    Tube(d+U*Entry,d+U*(Entry+2.91f),.057f,Inox);
                    Tube(d+U*(Entry+1.02f)+Z*.06f,d+U*(Entry+1.71f)+Z*.06f,.037f,Inox);
                    float t=s*(Half+.086f);
                    var n=V(-Mathf.Sin(t),0,Mathf.Cos(t));
                    Seal(S(t,Front-.124f,Entry+2.16f),n,1.11f,0xfff9ee,232);
                    var u=P(x,cheek);var b=P(x,-.72f);
                    Face(s>0?b:u,s>0?u:b,Entry,Soffit,Ash);
                    Tube(H(u,Entry),H(u,Soffit),.075f,LeadColour);
                    // Avenue wall and five-bay display shelving.
                    var f=P(x-s*.11f,0);
                    Face(f+Z*(s>0?.33f:cheek-.61f),f+Z*(s>0?cheek-.61f:.33f),Entry+.37f,Entry+3.61f,Oak,41);
                    for(int j=0;j<3;j++)Slab(x-s*.39f,cheek*.5f,.58f,cheek-1.71f,Entry+.67f+j*.69f,Entry+.733f+j*.69f,Maple,41);
                    for(int j=0;j<7;j++){
                        float a=.87f+j*(cheek-1.85f)/6;
                        Slab(x-s*.32f,a,.43f,.052f,Entry+.42f,Entry+3.43f,Maple,41);
                    }
                    for(int j=0;j<3;j++)DisplayTable(s*(4.08f+j*3.02f),.79f+.12f*j,Entry,true);
                }
                // The stairwell is cut out of both the floor and the riser wall.
                float stairWidth=2*HalfStair;
                for(int j=0;j<16;j++){
                    float z=-.72f-j*.375f,y=Entry-j*.16f;
                    Plate(0,z-.1875f,stairWidth,.375f,y-.16f,Stone);
                    Face(P(HalfStair,z),P(-HalfStair,z),y-.16f,y,Ash);
                    if(!far)Plate(0,z-.049f,stairWidth,.035f,y-.151f,Joint,41);
                }
                foreach(int s in new[]{-1,1}){
                    float w=HalfRoom-HalfStair;
                    Slab((HalfRoom+HalfStair)*.5f*s,(FoyerBack-.72f)*.5f,w,6,-.42f,Entry,Stone);
                    // Keep the glass rail in front of the vertical stair cheek.
                    float x=(HalfStair-.079f)*s;
                    var a=V(x,Entry+1.12f,-.72f);var b=V(x,Floor+1.12f,FoyerBack);
                    Tube(a,b,.047f,Inox,6);
                    if(!far && clear!=null)clear.Face(World(H(a,Entry)),World(H(b,Floor)),World(b),World(a),0x9eafba,18);
                    var axis=P(s*7.78f,FoyerBack);
                    Pane(axis-X*5.31f,axis+X*5.31f,Entry,Entry+1.08f);
                    Tube(H(axis-X*5.31f,Entry+1.09f),H(axis+X*5.31f,Entry+1.09f),.043f,Inox);
                    DisplayTable(s*6.58f,-3.89f,Entry,false);
                    Column(s*6.42f,-1.87f,Entry,Soffit,.428f);
                }
                for(int x=0;x<10;x++)for(int z=0;z<6;z++){
                    float w=HalfRoom*.2f,d=(FoyerBack-Rear)/6;
                    float tx=(x-4.5f)*w,tz=Rear+(z+.5f)*d;
                    int gain=Mathf.RoundToInt(136f-5*Mathf.Abs(x-4.5f)-5*Mathf.Abs(z-2.5f));
                    Plate(tx,tz,w,d,Floor,0xe5d7c8,5,gain);
                }
                Face(P(-HalfRoom,Rear),P(HalfRoom,Rear),-.48f,Top,Ash);
                Face(P(HalfRoom,Rear-.17f),P(-HalfRoom,Rear-.17f),-.46f,Top,Smoke);
                for(int s=-1;s<=1;s+=2){
                    var a=P(s*HalfRoom,Rear);var b=P(s*HalfRoom,-.72f);
                    Face(s>0?a:b,s>0?b:a,-.48f,Top,Ash);
                    var l=P(s*limit,-.72f);var r=P(s*HalfRoom,-.72f);
                    Face(s>0?l:r,s>0?r:l,-.32f,Top,Stone);
                    for(int j=0;j<5;j++)DisplayTable(s*(j<3?5.91f:11.69f),-10.08f-4.01f*(j%3),Floor,true);
                }
                Forum();showroom=false;
            }

            const float Hall=-13.42f;
            void DisplayTable(float x,float z,float y,bool along){
                float w=along?1.08f:3.11f,d=along?2.88f:1.17f;
                Slab(x,z,w,d,y+.746f,y+.838f,Maple,41);
                foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
                    Slab(x+i*(w*.5f-.087f),z+j*(d*.5f-.09f),.108f,.108f,y,y+.754f,Oak,41);
                if(far)return;
                Plate(x,z,w-.19f,d-.16f,y+.736f,Warm,5,102,true);
                for(int i=-1;i<=1;i++)foreach(int j in new[]{-1,1}){
                    float u=x+(along?.234f*j:i*.841f),v=z+(along?.752f*i:j*.272f);
                    Plate(u,v,.271f,.174f,y+.852f,Iron,41);
                    float side=along?.081f*j:0;
                    var a=V(u-.128f,y+.855f,v);var b=V(u+.128f,y+.855f,v);
                    var s=V(side,.166f,-.061f);
                    F(a,b,b+s,a+s,i==0?0x7ca2be:0xeab995,5,103);
                }
            }
            static Vector3 C(float a,float r,float h)=>V(Mathf.Sin(a)*r,h,Hall+Mathf.Cos(a)*r);
            void Forum(){
                // Retain eight independent brushed-steel cylinders around the lower Forum.
                for(int i=0;i<8;i++){
                    var p=C((i+.5f)*Pi/4,8.43f,0);
                    Column(p.x,p.z,Floor,6.82f,.531f);
                    Drum(far?10:24,.56f,.56f,6.71f,6.88f,LeadColour,41,p.x,p.z);
                    if(!far)Drum(20,.536f,.536f,3.35f,3.372f,LeadColour,41,p.x,p.z);
                }
                // A transverse display ends the aisle, with two further tables
                // flanking the approach from the stair.
                DisplayTable(0,-17.38f,Floor,false);
                DisplayTable(-2.75f,-12.86f,Floor,true);
                DisplayTable(2.75f,-12.86f,Floor,true);
                // White display wall and dark video bezel, on the axial sightline.
                Slab(0,Rear+.24f,12.55f,.47f,Floor,6.88f,0xe3dfd7);
                Slab(0,Rear+.64f,6.42f,.32f,Floor+.42f,Floor+3.32f,Ink,41);
                Face(P(-3.07f,Rear+.814f),P(3.07f,Rear+.814f),.73f,3.32f,0x1d2832,5,103);
                Seal(V(0,2.03f,Rear+.86f),Z,1.26f,0xffcb6f,203);
                Seal(V(0,5.01f,Rear+.51f),Z,.88f,White,227);
                for(int j=0;j<3;j++)for(int k=-3;k<=3;k++){
                    float x=k*.817f,z=-21.39f+j*.867f+.081f*k*k;
                    Slab(x,z,.45f,.45f,Floor,Floor+.443f,Oak,41);
                    if(!far)Face(P(x-.066f,z+.23f),P(x+.066f,z+.23f),.46f,.5f,Walnut,41);
                }
                foreach(int i in new[]{-1,1}){
                    float x=HalfRoom*i-i*.14f;
                    var a=P(x,i==1?-22.65f:-7.5f);var b=P(x,i==1?-7.5f:-22.65f);
                    Face(a,b,Floor+.37f,Floor+3.01f,Maple,41);
                    Face(a-X*(i*.09f),b-X*(i*.09f),3.05f,3.141f,Warm,5,150);
                    for(int j=0;j<3;j++)Slab(x-i*.27f,-15.08f,.57f,14.93f,.77f+j*.72f,.81f+j*.72f,Oak,41);
                    if(!far)for(int j=0;j<19;j++){
                        float z=-22.13f+j*.78f;
                        Slab(x-i*.24f,z,.25f,.33f,.821f,1.21f,j%2==0?White:LeadColour,41);
                        Slab(x-i*.24f,z,.25f,.24f,1.54f,1.86f,j%3==0?Gold:Inox,41);
                    }
                }
            }
            void Crown(){
                // A gently rolled timber lining around the luminous ceiling disc.
                // Each outer angle meets the exact edge of the rectangular room.
                float high=-.72f-Hall,low=Hall-Rear;
                float alpha=Mathf.Atan2(HalfRoom,high),beta=Mathf.Atan2(HalfRoom,low);
                float[] cuts={-alpha,alpha,Pi-beta,Pi+beta,2*Pi-alpha};
                float[] r={5.38f,5.57f,5.85f,6.28f,6.83f,7.53f,8.35f,9.2f};
                float[] h={7.156f,7.117f,7.021f,6.901f,6.82f,6.797f,6.817f,6.867f};
                var middle=V(0,h[0],Hall);
                for(int s=0;s<4;s++){
                    int n=far?9:18;
                    for(int i=0;i<n;i++){
                        float a=Mix(cuts[s],cuts[s+1],i,n),b=Mix(cuts[s],cuts[s+1],i+1,n);
                        Tri(middle,C(b,r[0],h[0]),C(a,r[0],h[0]),0xfff0d8,5,185);
                        for(int k=0;k<r.Length-1;k++){
                            var l=C(a,r[k],h[k]);var q=C(b,r[k],h[k]);
                            F(l,q,C(b,r[k+1],h[k+1]),C(a,r[k+1],h[k+1]),k%2==0?0xce9e72:Maple,5,148);
                            if(!far){
                                float y=h[k]-.013f;
                                F(H(l,y),H(q,y),C(b,r[k]+.025f,y),C(a,r[k]+.025f,y),Walnut,41);
                            }
                        }
                        Vector3 Edge(float t){
                            float dist=s==0?high/Mathf.Cos(t):s==2?-low/Mathf.Cos(t):HalfRoom/Mathf.Abs(Mathf.Sin(t));
                            return C(t,dist,Soffit);
                        }
                        var p=C(a,9.2f,6.867f);var v=C(b,9.2f,6.867f);
                        F(p,v,Edge(b),Edge(a),Maple,5,135);
                        if(!far){
                            Tube(p-U*.033f,Edge(a)-U*.033f,.015f,Walnut,3);
                            if((i&1)==0)for(int j=1;j<=3;j++){
                                var q=Vector3.Lerp(p,Edge(a),j*.263f);
                                Plate(q.x,q.z,.115f,.115f,q.y-.038f,Warm,5,220,true);
                            }
                        }
                    }
                }
                if(!far)foreach(float x in new[]{-3.16f,-1.05f,1.05f,3.16f}){
                    float half=Mathf.Sqrt(5.36f*5.36f-x*x);
                    Plate(x,Hall,.022f,2*half,7.134f,0xd2c7b4,5,141,true);
                }
                // The upper plane is a public landscape ledge, not an exposed skylight.
                Plate(0,(Rear-.72f)*.5f,HalfRoom*2,-Rear-.72f,Top,Stone);
                int count=far?20:40;
                for(int i=0;i<count;i++){
                    float a=Mix(-Half,Half,i,count),b=Mix(-Half,Half,i+1,count);
                    var l=S(a,Front,Top);var q=S(b,Front,Top);
                    F(l,q,V(q.x,Top,-.72f),V(l.x,Top,-.72f),Stone);
                    for(int j=0;j<2;j++){
                        float inner=Front+2.56f+j*1.236f,outer=inner+1.11f,y=Top+j*.31f;
                        var u=S(a,inner,y);var v=S(b,inner,y);
                        Face(u,v,Top-.05f,y+.43f,Stone);
                        F(H(u,y+.43f),H(v,y+.43f),S(b,outer,y+.43f),S(a,outer,y+.43f),Grass,0);
                        Face(S(b,outer,0),S(a,outer,0),Top-.05f,y+.43f,Leaf,0);
                    }
                }
            }

            static float EdgeDistance(float t){
                float z=Mathf.Cos(t),x=Mathf.Abs(Mathf.Sin(t));
                float circle=Mathf.Sqrt(53.2f*53.2f-Centre*Centre*x*x)-Centre*z;
                return Mathf.Min(circle,Mathf.Min(43.3f/Mathf.Max(.01f,x),(51.41f-Centre)/Mathf.Max(.01f,z)));
            }
            static float Grade(float x,float z){
                float t=Mathf.Atan2(x,z-Centre),r=Mathf.Sqrt(x*x+(z-Centre)*(z-Centre));
                float f=Mathf.Clamp01((r-Rim-2.34f)/(EdgeDistance(t)-Rim-2.34f));
                return Mathf.Lerp(Upper,.08f,f);
            }
            void Tree(float x,float z,float y,float height,int key){
                float angle=key*2.6716f;
                var foot=V(x,y,z);var fork=foot+Polar(height*.056f,height*.362f,angle);
                var crown=fork+Polar(height*.042f,height*.251f,angle+1.97f);
                Tube(foot-U*.12f,fork,.166f,0x635244,far?4:7);
                Tube(fork,crown,.105f,0x695644,5);
                int count=far?4:key>=22?5:8;
                for(int j=0;j<count;j++){
                    float phase=angle+j*2.3999f,span=height*(j==0?.035f:.173f+.082f*Mathf.Sin(j*.94f));
                    var c=foot+Polar(span,height*(j==0?.82f:.66f+.103f*Mathf.Sin(phase)),phase);
                    float size=height*(j==0?.25f:(far?.303f:.21f+.049f*Mathf.Sin(phase*1.6f)));
                    if(!far){
                        var mid=Vector3.Lerp(fork,c,.48f)+Polar(.29f,.075f,phase-.79f);
                        Tube(fork,mid,.082f,0x62523f,3);Tube(mid,c,.048f,0x6d5d48,3);
                    }
                    int n=far?5:6;
                    int tint=(key+j)%4==0?0x627e41:(key+j)%4==1?0x526b37:(key+j)%4==2?0x415d31:0x78914a;
                    int light=(key+j)%3==0?0x849d4e:0x78924a;
                    var cap=c+U*(j==0?height*.18f:size*.63f)+Polar(.23f,0,phase*2);
                    var root=c-U*size*.56f;
                    Vector3 Pt(int k,bool high){
                        float theta=phase-2*Pi*k/n;
                        float ripple=Mathf.Sin(theta*3+key*1.71f)*.135f;
                        return c+Polar(size*((high?.784f:1)+ripple),size*((high?.321f:-.138f)+ripple*.76f),theta+(high?.21f:0));
                    }
                    for(int k=0;k<n;k++){
                        var a=Pt(k,false);var b=Pt((k+1)%n,false);
                        var l=Pt(k,true);var r=Pt((k+1)%n,true);
                        Tri(a,b,r,tint,0);Tri(a,r,l,k%3==1?light:tint,0);
                        Tri(l,r,cap,light,0);Tri(b,a,root,0x405831,0);
                    }
                }
            }

            void Landscape(){
                // The retained terrain cannot be cut. Feather the raised lip back
                // to tile grade within the pedestrian area on the temple side.
                int n=far?48:96;
                for(int j=0;j<n;j++){
                    float a=Mix(-Pi*.5f,Pi*.5f,j,n),b=Mix(-Pi*.5f,Pi*.5f,j+1,n);
                    float outer=Rim+2.34f;
                    RingTop(a,b,Rim-.047f,outer,Upper,Stone);
                    var l=A(a,EdgeDistance(a),.08f);var r=A(b,EdgeDistance(b),.08f);
                    var p=A(a,outer,Upper);var q=A(b,outer,Upper);
                    int bands=far?3:6;
                    for(int k=1;k<=bands;k++){
                        float f=(float)k/bands;
                        var u=Vector3.Lerp(p,l,f);var v=Vector3.Lerp(q,r,f);
                        float last=(float)(k-1)/bands;
                        var w=Vector3.Lerp(p,l,last);var x=Vector3.Lerp(q,r,last);
                        bool walk=Mathf.Abs(Mathf.Sin((a+b)*.5f))<.336f;
                        Skin(u,v,x,w,walk?Stone:0xbcbdb7);
                    }
                    Face(l,r,-.37f,.08f,Smoke);
                    if(!far && (j%6)==0)Tube(l+U*.019f,p+U*.019f,.021f,Smoke,3);
                }
                foreach(int s in new[]{-1,1}){
                    // The service passages run below the sloping links to the park.
                    int count=far?10:16;
                    for(int i=0;i<count;i++){
                        float a=Mix(Half,Pi*.5f,i,count),b=Mix(Half,Pi*.5f,i+1,count);
                        Vector3 Inner(float t)=>S(t*s,Rim+2.34f+.55f*(Pi*.5f-t)/(Pi*.5f-Half),Mathf.Lerp(Top,Upper,(t-Half)/(Pi*.5f-Half)));
                        Vector3 Outer(float t){
                            float f=(t-Half)/(Pi*.5f-Half);
                            return V(s*(36.2f+7.1f*f),.08f,Mathf.Lerp(-6.42f,Centre,f));
                        }
                        var p=Inner(a);var q=Inner(b);var l=Outer(a);var r=Outer(b);
                        if(s>0)Skin(p,q,r,l,Ash);else Skin(q,p,l,r,Ash);
                    }
                    var v=S(s*Half,Front,Top);var w=S(s*Half,23.05f,Top);
                    var h=V(s*HalfRoom,Top,-.72f);var footPlane=V(v.x,Top,-.72f);
                    if(s>0)F(v,w,h,footPlane,Stone);else F(w,v,footPlane,h,Stone);
                    var p0=V(s*36.2f,.08f,-6.42f);var p1=V(s*27.4f,.07f,-24.51f);
                    var back=V(s*HalfRoom,Top,Rear);
                    if(s>0){
                        Tri(w,p0,h,Grass,0);Skin(h,p0,p1,back,Leaf,0);
                    }else{
                        Tri(w,h,p0,Grass,0);Skin(p0,h,back,p1,Leaf,0);
                    }
                    for(int j=0;j<4;j++){
                        float x=s*(24.66f+3.72f*j),z=21.6f+4.54f*(j%2)+j*1.48f;
                        if(s<0){
                            x=new[]{-24.87f,-32.05f,-35.58f,-29.72f}[j];
                            z=new[]{20.45f,23.81f,28.77f,35.67f}[j];
                        }
                        float y=Grade(x,z);
                        Drum(far?8:16,1.86f,1.86f,y-.87f,y+.37f,Stone,43,x,z);
                        Drum(far?8:16,1.58f,1.52f,y+.37f,y+.63f,Grass,0,x,z);
                        Tree(x,z,y+.61f,6.22f+.53f*j,s*j+8);
                    }
                    float lampAngle=s*1.29f;
                    var foot=A(lampAngle,Bowl+.82f,Entry);
                    Tube(foot,H(foot,Entry+4.12f),.092f,Iron,6);
                    int first=m.V.Count;Drum(7,.156f,.156f,Entry+4.12f,Entry+4.6f,Warm,5,foot.x,foot.z);Power(first,151);
                    Tube(H(foot,Entry+4.6f),H(foot,Entry+4.76f),.174f,Iron,6);
                }
                // Cover the occupied store with the continuation of Jing'an Park.
                Plate(0,-13.26f,36.06f,20.59f,Top+.086f,Grass,0);
                for(int j=0;j<8;j++){
                    float x=(j-3.5f)*4.21f,z=-8.87f-(j%3)*4.73f;
                    Tree(x,z,Top+.077f,5.9f+(j%3)*.44f,12+j);
                }
                for(int j=0;j<7;j++){
                    float x=(j-3)*4.56f+.39f*Mathf.Sin(j*2.44f);
                    float z=-21.04f+(j%2)*8.82f;
                    Tree(x,z,Top+.07f,4.71f+.45f*(j%4),22+j);
                }
                foreach(int s in new[]{-1,1}){
                    var a=V(s*HalfRoom,Top,Rear);var b=V(s*27.4f,.07f,-24.51f);var c=V(s*22.88f,.09f,-25.21f);
                    if(s>0)Tri(a,b,c,Leaf,0);else Tri(a,c,b,Leaf,0);
                }
                const float edge=-25.21f;
                F(V(-HalfRoom,Top,Rear),V(HalfRoom,Top,Rear),V(22.88f,.09f,edge),V(-22.88f,.09f,edge),Leaf,0);
            }

            void Colonnade(){
                // The small public fountain on the west side of the plaza is
                // separate from the retail entrance and the metro escalator.
                const float x=-25.7f,z=29.1f,r=4.11f;
                float y=Grade(x,z)+.795f;
                Drum(far?18:36,r+.41f,r+.41f,-.16f,y+.31f,Ash,0,x,z);
                Drum(far?18:36,r+.21f,r+.21f,y+.31f,y+.49f,Smoke,41,x,z);
                Drum(far?18:36,r,r,y+.49f,y+.53f,0x385358,41,x,z);
                for(int j=0;j<6;j++){
                    int count=far?10:16;
                    float radius=r+.24f-.221f*j;
                    Vector3 At(int i,float h)=>P(x,z)+Polar(radius,h,Pi+.966f*Pi*i/count);
                    for(int i=0;i<count;i++){
                        float h=y+.67f+j*.45f;
                        var a=At(i,h);var b=At(i+1,h);
                        Tube(a,b,.072f,Inox);
                        if(i==count-1)Tube(b,H(b,y+.39f),.051f,Inox);
                        if(i%(far?5:4)==0)Tube(a,H(a,y+.39f),.051f,Inox);
                    }
                }
                Drum(9,.35f,.32f,y+.53f,y+.67f,Inox,41,x,z);
                if(!far)for(int i=0;i<6;i++){
                    var p=P(x,z)+Polar(.38f,y+.699f,i*Pi/3);
                    Plate(p.x,p.z,.13f,.13f,p.y,0xd6e8e7,5,155);
                }
                // Inset product displays flank both ends of the curved glass.
                foreach(int s in new[]{-1,1}){
                    float u=s*(Front*Mathf.Sin(Half)-.86f);
                    var n=-s*X;
                    Vector3 At(float a,float h)=>V(u,h,a);
                    void Panel(float a,float b,float low,float hi,int c,int gain,float relief){
                        var edge=n*relief;
                        Face(At(s>0?a:b,low)+edge,At(s>0?b:a,low)+edge,low,hi,c,5,gain);
                    }
                    Panel(1.02f,6.85f,Entry+.66f,Entry+3.41f,0xf5e4d9,111,0);
                    Panel(1.19f,6.68f,Entry+.82f,Entry+3.25f,0x212630,78,.025f);
                    for(int j=0;j<4;j++){
                        float a=1.48f+1.21f*j,h=Entry+.93f+.12f*j;
                        Panel(a,a+1.04f,h,h+1.68f,0x252a2e,84,.064f);
                        Panel(a+.053f,a+.99f,h+.06f,h+1.61f,j==0?0x8a9dc8:j==1?0xf3af8c:j==2?0xbfa4be:0xc0d4be,144,.081f);
                        Panel(a+.32f,a+.74f,h+1.48f,h+1.55f,Ink,57,.099f);
                    }
                    for(int j=0;j<4;j++){
                        float h=Top+.10f;
                        float a=s*(3.6f+j*3.25f),b=-5.93f-(j%2)*1.39f;
                        Drum(7,.98f,.84f,h,h+.43f,Grass,0,a,b);
                        Drum(6,.78f,.43f,h+.37f,h+.91f,j%2==0?0x607341:Leaf,0,a,b);
                    }
                }
            }


        }
    }
}
