using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // The Huashan and Gongcheng Road parcels predate the two high
        // towers on Hongqiao Road. They have different axes and foundations.
        void NorthITC(){
            var site=new NorthCourt(m,origin,yaw,glass,far);
            if(l.Id=="SHOneITC")site.Huashan();
            else site.Gongcheng();
        }

        internal static RoadFloor NorthFrontage(Mark mark,Vector2 centre){
            return NorthCourt.Floor(mark,centre);
        }
        sealed class NorthCourt:Form {
            public static RoadFloor Floor(Mark mark,Vector2 centre){
                bool one=mark.Id=="SHOneITC";
                var plan=one?Mall:GongPlan;
                var points=new Vector2[plan.Length];
                for(int j=0;j<plan.Length;j++){
                    var p=Rotate(plan[j],mark.Angle);
                    points[j]=new Vector2(p.x,p.z);
                }
                return new RoadFloor(centre,points,one?MallDeck:GongRoof);
            }
            const int Satin=0xcacfd2,Pearl=0xede4d3,Zinc=0x8b999e,DarkAlloy=0x364750,
                      Shadow=0x263643,Brass=0xc5a269,Paving=0xb2aea3,Spandrel=0x496274;
            const float HalfPi=Mathf.PI*.5f;
            readonly bool detail;
            readonly Batch clear;
            static readonly Vector3 Y=Vector3.up;
            public NorthCourt(Batch batch,Vector3 o,float angle,Batch glass,bool distant):base(batch,o,angle){
                clear=glass;detail=!distant;
            }
            static Vector3 Plan(float x,float z)=>V(x,0,z);
            static Vector3 At(Vector3 p,float y){p.y=y;return p;}
            static Vector3 Edge(Vector3 a,Vector3 b)=>Vector3.Cross(b-a,Y).normalized;
            static Vector3[] Shift(Vector3[] plan,float amount,float h){
                var result=new Vector3[plan.Length];
                for(int i=0;i<plan.Length;i++){
                    var a=Edge(plan[(i+plan.Length-1)%plan.Length],plan[i]);
                    var b=Edge(plan[i],plan[(i+1)%plan.Length]);
                    var offset=(a+b)*(amount/Mathf.Max(.55f,1+Vector3.Dot(a,b)));
                    result[i]=At(plan[i]+offset,h);
                }
                return result;
            }
            void Between(Vector3[] a,Vector3[] b,int tint,int finish){
                for(int i=0;i<a.Length;i++){
                    int j=(i+1)%a.Length;
                    Quad(a[i],a[j],b[j],b[i],tint,finish);
                }
            }
            void CircleLip(Vector3[] shape,float lo,float hi,float reach,int tint){
                var low=Shift(shape,reach,lo);
                var top=Shift(shape,reach,hi);
                Between(low,top,tint,41);
                if(detail){
                    Between(Shift(shape,-.018f,lo),low,DarkAlloy,41);
                    Between(top,Shift(shape,-.018f,hi),Zinc,41);
                }
            }
            // Keep continuous panel coordinates around the curved returns.
            // Night windows use the same spacing and phase in the flight mesh.
            void Curtains(Vector3[] a,Vector3[] b,float floor,float levels,float pitch,bool fins,int tone){
                float along=0;
                for(int i=0;i<a.Length;i++){
                    int j=(i+1)%a.Length;
                    float d=(a[j]-a[i]).magnitude;
                    int divisions=Mathf.Max(1,Mathf.RoundToInt(d/pitch));
                    float span=d<pitch?d*1.65f/pitch:divisions*1.65f;
                    m.Face(World(a[i]),World(a[j]),World(b[j]),World(b[i]),tone,3,span,levels*3.9f,3.9f*floor,along);
                    along+=span;
                    if(!detail || !fins)continue;
                    var n=Edge(a[i],a[j]);
                    for(int k=0;k<divisions;k++){
                        float t=k/(float)divisions;
                        var foot=Vector3.Lerp(a[i],a[j],t);
                        var head=Vector3.Lerp(b[i],b[j],t);
                        // Recessed dark thermal break beneath each silver fin.
                        Beam(foot+n*.028f,head+n*.028f,.074f,DarkAlloy,41,4);
                        if(d>2.5f && k%3==0){
                            var tip=n*(k%6==0?.245f:.157f);
                            var s=(a[j]-a[i]).normalized*.025f;
                            Quad(foot-s,foot+tip-s,head+tip-s,head-s,Zinc,41);
                            Quad(foot+tip-s,foot+tip+s,head+tip+s,head+tip-s,Satin,41);
                            Quad(foot+tip+s,foot+s,head+s,head+tip+s,Satin,41);
                        }
                    }
                }
            }
            void Screen(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint){
                if(clear==null || !detail)Quad(a,b,c,d,tint,18);
                else clear.Face(World(a),World(b),World(c),World(d),tint,18);
            }
            // Clockwise rounded rectangles. The radius is measured at the
            // glazing rather than the projecting stainless fascia.
            Vector3[] CornerPlan(float x,float z,float width,float depth,float r){
                int steps=detail?11:4;
                var q=new Vector3[4*(steps+1)];
                for(int k=0;k<4;k++){
                    float a=k*HalfPi;
                    var centre=Plan(x+(k<2?1:-1)*(width*.5f-r),z+((k==0||k==3)?1:-1)*(depth*.5f-r));
                    for(int j=0;j<=steps;j++){
                        float t=a+HalfPi*j/steps;
                        q[k*(steps+1)+j]=centre+Plan(r*Mathf.Sin(t),r*Mathf.Cos(t));
                    }
                }
                return q;
            }
            void ServiceBank(float x,float z,float y,int bays){
                Box(bays*2.65f+.65f,4.42f,y,y+.38f,DarkAlloy,41,x,z);
                for(int i=0;i<bays;i++){
                    float c=x+2.65f*(i-(bays-1)*.5f);
                    Box(2.52f,3.93f,y+.38f,y+1.8f,0x9dabb0,17,c,z);
                    if(!detail)continue;
                    for(int side=-1;side<=1;side+=2){
                        float u=z+side*.95f;
                        Drum(16,.823f,.823f,y+1.8f,y+1.91f,Shadow,41,c,u);
                        Drum(12,.17f,.17f,y+1.91f,y+2.03f,Zinc,41,c,u);
                        for(int j=0;j<5;j++){
                            float a=j*1.256637f;
                            var p=V(c,y+1.945f,u)+Polar(.433f,0,a);
                            Box(.537f,.127f,p.y,p.y+.025f,Zinc,41,p.x,p.z,a+.1f);
                        }
                    }
                }
            }
            // The mapped perimeter includes a deep eastern slot and a narrow
            // change of bearing on the opposite face. Preserve every turn.
            static readonly Vector3[] GongPlan={
                Plan(7.985f,5.427f),Plan(7.996f,-5.784f),Plan(14.988f,-5.786f),Plan(15.843f,-6.060f),
                Plan(16.675f,-6.477f),Plan(17.217f,-7.353f),Plan(17.446f,-8.237f),Plan(17.438f,-12.568f),
                Plan(19.517f,-12.561f),Plan(20.391f,-12.622f),Plan(21.265f,-13.026f),Plan(21.559f,-13.834f),
                Plan(21.599f,-14.778f),Plan(21.598f,-26.944f),Plan(-17.017f,-26.949f),Plan(-17.957f,-26.667f),
                Plan(-18.708f,-26.109f),Plan(-19.008f,-25.322f),Plan(-19.091f,-24.528f),Plan(-18.085f,6.463f),
                Plan(-18.011f,6.959f),Plan(-17.745f,7.401f),Plan(-17.228f,7.660f),Plan(-16.533f,7.799f),
                Plan(-15.972f,7.865f),Plan(-15.507f,8.022f),Plan(-15.147f,8.533f),Plan(-14.970f,9.097f),
                Plan(-14.979f,26.465f),Plan(-14.763f,27.545f),Plan(-14.280f,28.598f),Plan(-13.281f,29.306f),
                Plan(-12.083f,29.684f),Plan(13.188f,29.684f),Plan(14.814f,29.589f),Plan(16.288f,28.821f),
                Plan(17.230f,27.467f),Plan(17.657f,26.127f),Plan(17.655f,7.553f),Plan(17.575f,6.728f),
                Plan(17.279f,5.940f),Plan(16.514f,5.578f),Plan(15.496f,5.432f)
            };
            static readonly int[] GongRoof={6,3,5,3,4,5,2,7,1,11,8,9,9,10,11,7,13,14,17,14,15,
                15,16,17,24,19,23,22,20,21,19,22,23,32,29,31,29,30,31,0,32,33,
                36,34,35,33,36,37,41,38,39,39,40,41,38,42,0,3,6,2,12,8,11,
                13,7,12,14,17,18,20,22,19,29,32,28,36,33,34,0,37,38,38,41,42,
                7,2,6,8,12,7,25,19,24,32,27,28,33,37,0,14,1,7,1,19,25,
                32,0,27,18,1,14,19,1,18,27,0,26,25,0,1,0,25,26};
            static Vector3[] Section(float y){
                float t=Mathf.Clamp01((y-7.1f)/79.4f);
                var ring=new Vector3[GongPlan.Length];
                for(int i=0;i<ring.Length;i++){
                    var p=GongPlan[i];
                    float crease=1-Mathf.Abs(t-.165f)/.835f;
                    if(t<.165f)crease=t/.165f;
                    float turn=Mathf.Clamp01((p.x-7.6f)/7);
                    float west=Mathf.Clamp01((-p.x-13)/5);
                    p.x+=turn*(.96f*crease-.35f*t)-west*1.34f*crease;
                    p.z+=Mathf.Clamp01((-p.z-13)/10)*(.3f-1.3f*crease);
                    // Pull the entrance-side return away from the flags as
                    // it rises. Its lowest bend is three floors above the lobby.
                    if(i>=38)p.z+=5.75f*t-1.45f*crease;
                    ring[i]=At(p,y);
                }
                return ring;
            }
            void Deck(Vector3[] ring,int[] tris,int tint,bool reverse=false){
                for(int i=0;i<tris.Length;i+=3)
                    m.Tri(World(ring[tris[i]]),World(ring[tris[i+(reverse?2:1)]]),
                          World(ring[tris[i+(reverse?1:2)]]),tint,41);
            }
            void EntranceGlass(float z){
                // The pair of revolving drums stand proud of the curtain wall.
                var hub=Plan(17.77f,z);
                Drum(32,1.84f,1.84f,3.43f,3.77f,Zinc,41,hub.x,z);
                Drum(32,1.78f,1.78f,3.39f,3.47f,Shadow,41,hub.x,z);
                Drum(32,1.74f,1.74f,.211f,.264f,Zinc,41,hub.x,z);
                Drum(10,.084f,.084f,.26f,3.43f,Brass,41,hub.x,z);
                for(int i=0;i<4;i++){
                    var f=hub+Polar(1.61f,0,.23f+i*HalfPi);
                    Beam(At(f,.26f),At(f,3.38f),.048f,Brass,41,6);
                    Beam(At(hub,1.3f),At(f,1.3f),.035f,Zinc,41,5);
                    Screen(At(hub,.29f),At(f,.29f),At(f,3.38f),At(hub,3.38f),0x91abb0);
                }
                for(int side=-1;side<=1;side+=2){
                    for(int j=0;j<9;j++){
                        var a=hub+Polar(1.67f,0,side*(.629f+j*.156f));
                        var b=hub+Polar(1.67f,0,side*(.629f+(j+1)*.156f));
                        if(side<0){var swap=a;a=b;b=swap;}
                        Screen(At(a,.26f),At(b,.26f),At(b,3.43f),At(a,3.43f),0x99b6bc);
                        if(j==0 || j==4 || j==8){
                            var edge=j==0 && side<0?b:a;
                            Beam(At(edge,.26f),At(edge,3.42f),.044f,Brass,41,6);
                        }
                        Beam(At(a,1.32f),At(b,1.32f),.022f,Pearl,41,4);
                    }
                }
            }
            void Standards(){
                Box(2.68f,9.9f,-.83f,.21f,Zinc,41,14.24f,-1.39f);
                for(int i=0;i<4;i++){
                    float z=-4.68f+2.25f*i;
                    Drum(10,.117f,.069f,.18f,10.1f,Satin,41,14.24f,z);
                    Drum(10,.36f,.23f,.19f,.51f,DarkAlloy,41,14.24f,z);
                    Ball(14.24f,10.16f,z,.135f,.14f,Brass,41,5);
                    Vector3 Cloth(float x,float y){
                        float edge=x/30;
                        float wave=.17f*Mathf.Sin(edge*6.2f-y*.056f+i*.15f)*edge;
                        return V(14.315f+.85f*edge+wave,9.92f-y*.064f-.25f*edge+.041f*wave,z+1.62f*edge);
                    }
                    int cloth=i==3?0xb92e2d:i==2?0xf0e9da:0x2e415e;
                    for(int u=0;u<15;u++){
                        var a=Cloth(2*u,0);var b=Cloth(2*u+2,0);
                        var c=Cloth(2*u+2,20);var d=Cloth(2*u,20);
                        Quad(a,b,c,d,cloth,41);
                        Quad(d,c,b,a,cloth,41);
                    }
                    if(i!=3)continue;
                    void Star(float x,float y,float radius,float angle){
                        for(int side=-1;side<=1;side+=2){
                            Vector3 Gold(float u,float v)=>Cloth(u,v)+Vector3.right*(side*.014f);
                            Vector3 Tip(int k){
                                float t=angle+side*k*Mathf.PI/5,h=k%2==0?radius:radius*.382f;
                                return World(Gold(x+Mathf.Cos(t)*h,y+Mathf.Sin(t)*h));
                            }
                            for(int k=0;k<10;k++)m.Tri(World(Gold(x,y)),Tip(k),Tip(k+1),0xf8d86a,41);
                        }
                    }
                    Star(5,5,3,-HalfPi);
                    Star(10,2,1,Mathf.Atan2(3,-5));Star(12,4,1,Mathf.Atan2(1,-7));
                    Star(12,7,1,Mathf.Atan2(-2,-7));Star(10,9,1,Mathf.Atan2(-4,-5));
                }
            }
            void Court(){
                for(int i=0;i<2;i++){
                    Box(.45f,18.96f+.36f*i,-.69f,.135f-.081f*i,Satin,41,25.69f+i*.418f,16.5f);
                    Box(.092f,19.01f+.36f*i,.096f-i*.081f,.132f-i*.081f,Zinc,41,25.88f+i*.418f,16.5f);
                }
                for(int i=0;i<15;i++){
                    float z=7.71f+1.255f*i;
                    Beam(V(16.77f,.211f,z),V(25.48f,.211f,z),.011f,Zinc,41,4);
                }
                for(int j=0;j<7;j++){
                    float x=17.21f+1.27f*j;
                    Beam(V(x,.211f,7.21f),V(x,.211f,25.76f),.011f,Zinc,41,4);
                }
                for(int i=0;i<2;i++){
                    float z=i==0?8.48f:23.96f;
                    Drum(16,.345f,.345f,.19f,5.93f,0x364857,41,21.87f,z);
                    Drum(16,.4f,.37f,.19f,.88f,Zinc,41,21.87f,z);
                    for(int k=-1;k<=1;k+=2)Beam(V(21.87f,4.99f,z),V(21.87f,5.92f,z+k*1.19f),.117f,DarkAlloy,41,8);
                }
                for(int i=0;i<9;i++){
                    float z=8.16f+2.02f*i;
                    if(i==1 || i==2 || i==4 || i==5)continue;
                    Drum(12,.126f,.126f,.208f,1.08f,DarkAlloy,41,24.8f,z);
                    Drum(12,.127f,.127f,.91f,.98f,Pearl,41,24.8f,z);
                }
                Standards();
            }
            public void Gongcheng(){
                const float lobby=7.1f,mechanical=80.54f,top=86.5f;
                const int levels=17;
                // Offices wrap a recessed ground floor and a black reveal.
                var podium=Shift(GongPlan,-.91f,-2.75f);
                var soffit=Shift(GongPlan,-.91f,lobby-.36f);
                Between(podium,soffit,0x385363,18);
                Between(soffit,Shift(GongPlan,.05f,lobby-.36f),0x46515a,41);
                CircleLip(GongPlan,lobby-.36f,lobby,.08f,DarkAlloy);
                Box(6.48f,17.38f,5.9f,6.12f,DarkAlloy,41,19.8f,16.38f);
                Box(9.02f,18.59f,-.92f,.21f,Paving,41,20.98f,16.5f);
                if(detail){
                    for(int i=0;i<soffit.Length;i++){
                        var a=soffit[i];var b=soffit[(i+1)%soffit.Length];
                        var n=Edge(a,b);
                        int cols=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/2.28f));
                        for(int j=0;j<cols;j++){
                            var p=Vector3.Lerp(a,b,j/(float)cols)+n*.035f;
                            Beam(At(p,-.4f),p,.072f,Zinc,41,5);
                            var q=Vector3.Lerp(a,b,(j+1f)/cols)+n*.035f;
                            Beam(At(p,4.56f),At(q,4.56f),.06f,Satin,41,4);
                            Screen(At(p,.23f),At(q,.23f),At(q,4.54f),At(p,4.54f),
                                (j+i)%5==2?0x68838a:0x577885);
                        }
                    }
                    // Faceted steel entry canopy on Gongcheng Road. The
                    // glazing sits behind the soffit and the two edge beams.
                    for(int i=0;i<9;i++){
                        float z=8.31f+2.01f*i;
                        Beam(V(16.6f,5.79f,z),V(23.16f,5.79f,z),.106f,Satin,41,5);
                        if(i<8)Beam(V(16.6f,5.755f,z),V(23.06f,5.755f,z+2.01f),.052f,Zinc,41,4);
                    }
                    Beam(V(23.06f,5.93f,7.69f),V(23.06f,5.93f,25.07f),.113f,Satin,41,5);
                    Beam(V(22.76f,5.71f,7.79f),V(22.76f,5.71f,24.97f),.052f,0xffe0ae,5,5);
                    Court();
                    EntranceGlass(11.96f);EntranceGlass(17.28f);
                }
                float rise=(mechanical-lobby)/levels;
                int step=detail?1:3;
                var previous=Section(lobby);
                for(int i=0;i<levels;){
                    int stop=Math.Min(levels,i+step);
                    float y=lobby+rise*stop;
                    var ring=Section(y);
                    Curtains(previous,ring,i,stop-i,1.62f,true,(i%5)==2?0x608198:0x5c7a90);
                    CircleLip(ring,y-.14f,y+.015f,.129f,Satin);
                    if(detail){
                        var lower=Section(y-1.38f);
                        CircleLip(lower,y-1.425f,y-1.32f,.072f,Spandrel);
                        CircleLip(ring,y-.37f,y-.313f,.097f,Zinc);
                    }
                    FrontFold(previous,ring);
                    previous=ring;i=stop;
                }
                var roof=Section(top);
                Between(previous,roof,0x526b80,18);
                FrontFold(previous,roof);
                CircleLip(roof,top-.19f,top,.082f,Satin);
                Deck(Shift(roof,0,top-2.88f),GongRoof,0x9b9d99);
                ServiceBank(0,17,top-2.88f,6);
                ServiceBank(1.3f,-16,top-2.88f,7);
                Box(10,16,top-2.88f,top-.79f,Zinc,17,-6,1);
                Between(roof,Shift(roof,-.12f,top),Satin,41);
                Between(Shift(roof,-.12f,top),Shift(roof,-.12f,top-2.88f),DarkAlloy,41);
                if(detail){
                    for(int i=0;i<roof.Length;i++){
                        int next=(i+1)%roof.Length;
                        var n=Edge(roof[i],roof[next]);
                        int count=Mathf.Max(1,Mathf.RoundToInt((roof[next]-roof[i]).magnitude/1.62f));
                        for(int j=0;j<count;j++){
                            float f=j/(float)count;
                            var a=Vector3.Lerp(previous[i],previous[next],f)+n*.07f;
                            var b=Vector3.Lerp(roof[i],roof[next],f)+n*.07f;
                            Beam(a,b,.065f,Zinc,41,4);
                        }
                    }
                    // A folded return runs up the west side. Segment joints
                    // follow a continuous diagonal across the double rails.
                    Vector3 Fold(float y){
                        float t=(y-lobby)/(top-lobby);
                        var r=Section(y);
                        float z=2.3f+Mathf.Abs(t-.168f)*12;
                        float x=float.MaxValue;
                        for(int i=0;i<r.Length;i++){
                            var a=r[i];var b=r[(i+1)%r.Length];
                            if((a.z<z)==(b.z<z))continue;
                            x=Mathf.Min(x,Mathf.Lerp(a.x,b.x,(z-a.z)/(b.z-a.z)));
                        }
                        return V(x-.15f,y,z);
                    }
                    for(int j=0;j<=levels;j++){
                        float y=lobby+j*rise;
                        var a=Fold(y);var b=Fold(j==levels?top:y+rise);
                        var tab=Vector3.right*1.2f;
                        Quad(a,a+tab,b+tab,b,DarkAlloy,41);
                        Beam(a,b,.235f,DarkAlloy,41,4);
                        Beam(a-Vector3.right*.15f,b-Vector3.right*.15f,.102f,Satin,41,5);
                    }
                }
            }

            void FrontFold(Vector3[] a,Vector3[] b){
                // The broad sloping return continues across the horizontal
                // rails and dies into the crown over the recessed entrance.
                var lower=Shift(a,.219f,a[0].y);var upper=Shift(b,.219f,b[0].y);
                for(int i=38;i<41;i++)
                    Quad(lower[i],lower[i+1],upper[i+1],upper[i],i==38?Zinc:DarkAlloy,41);
                var u=a[38]+Vector3.right*.236f;var v=b[38]+Vector3.right*.236f;
                Beam(u,v,.158f,Satin,41,detail?6:4);
                if(detail)Beam(u+Vector3.right*.144f,v+Vector3.right*.144f,.049f,0xc9e4ef,5,4);
            }
            void Wing(float x,float z,float w,float d,bool south){
                const float y0=15.4f,rise=4.38f;
                const int floors=5;
                var plan=CornerPlan(x,z,w,d,4.55f);
                var arcade=Shift(plan,-1.18f,12.86f);
                var lintel=Shift(plan,-1.18f,y0);
                Between(arcade,lintel,DarkAlloy,18);
                Between(lintel,Shift(plan,.03f,y0),Shadow,41);
                for(int i=0;i<=floors;i++){
                    float y=y0+i*rise;
                    if(i<floors){
                        var lower=Shift(plan,0,y);
                        var upper=Shift(plan,0,y+rise);
                        Curtains(lower,upper,i,1,1.59f,true,i==0?0x466571:0x587789);
                    }
                    // Silver eaves fold around only the outer corner of each
                    // wing. Their trailing ends recede toward the dark return.
                    var outer=Shift(plan,1.07f,y);
                    var back=Shift(plan,-.036f,y);
                    // Trim the two straight runs at the sloping end jambs.
                    // An unbroken ring would turn the glass returns into bands.
                    for(int j=0;j<plan.Length;j++){
                        int next=(j+1)%plan.Length;
                        float u=(plan[j].x-x)*(south?-1:1),v=plan[j].z-z;
                        float du=(plan[next].x-plan[j].x)*(south?-1:1),dv=plan[next].z-plan[j].z;
                        float low=0,high=1;
                        bool Trim(float start,float step){
                            if(Mathf.Abs(step)<.001f)return start>=0;
                            if(step>0)low=Mathf.Max(low,-start/step);
                            else high=Mathf.Min(high,-start/step);
                            return high-low>.001f;
                        }
                        if(!Trim(u+10.3f-.7f*i,du) || !Trim(v+17.2f-.96f*i,dv))continue;
                        var a=Vector3.Lerp(outer[j],outer[next],low);
                        var b=Vector3.Lerp(outer[j],outer[next],high);
                        var c=Vector3.Lerp(back[j],back[next],high);
                        var e=Vector3.Lerp(back[j],back[next],low);
                        var h=Y*.56f;
                        Quad(a,b,b+h,a+h,Pearl,41);
                        Quad(a+h,b+h,c+h,e+h,Zinc,41);
                        Quad(e,c,b,a,DarkAlloy,41);
                        if(low>0)Quad(e,a,a+h,e+h,DarkAlloy,41);
                        if(high<1)Quad(b,c,c+h,b+h,DarkAlloy,41);
                        if(!detail)continue;
                        var inset=Edge(a,b)*.014f+Y*.085f;
                        Quad(a+inset,b+inset,b+inset+Y*.069f,a+inset+Y*.069f,0xf8eaca,5);
                        Quad(e+Edge(a,b)*.08f-Y*.26f,c+Edge(a,b)*.08f-Y*.26f,
                            c+Edge(a,b)*.08f,e+Edge(a,b)*.08f,DarkAlloy,41);
                    }
                }
                float eave=y0+floors*rise;
                // Silver scissor edge over a deep glass reveal. The two
                // wings face one another across the diamond roof.
                float dir=south?-1:1;
                Vector3 Return(float y,float u,float outboard){
                    float t=(y-y0)/(eave-y0);
                    return V(x+dir*(-10.43f+3.5f*t+u),y,z+d*.5f+outboard);
                }
                for(int j=0;j<floors;j++){
                    float lo=y0+rise*j,hi=lo+rise;
                    var a=Return(lo,0,.94f);var b=Return(hi,0,.94f);
                    var c=Return(lo,-1.68f,.09f);var e=Return(hi,-1.68f,.09f);
                    if(south)Quad(a,c,e,b,0x2f4c5b,18);else Quad(c,a,b,e,0x2f4c5b,18);
                    Beam(a,b,.149f,Pearl,41,detail?6:4);
                    if(detail){
                        Beam(c,e,.081f,DarkAlloy,41,4);
                        Beam(a,c,.077f,Zinc,41,4);
                        Beam(a+Vector3.forward*.139f,b+Vector3.forward*.139f,.035f,0xddecf0,5,4);
                    }
                }
                var roof=Shift(plan,-.17f,eave+3.95f);
                var screen=Shift(plan,-.17f,eave+.56f);
                Between(screen,roof,0x415d6d,18);
                Between(roof,Shift(plan,-.48f,eave+3.95f),Satin,41);
                Between(Shift(plan,-.48f,eave+3.95f),Shift(plan,-.48f,eave+.56f),DarkAlloy,41);
                var mid=V(x,eave+.56f,z);
                for(int i=0;i<screen.Length;i++){
                    int j=(i+1)%screen.Length;
                    m.Tri(World(mid),World(screen[i]),World(screen[j]),0x949790,41);
                    if(!detail)continue;
                    int n=Mathf.Max(1,Mathf.RoundToInt((screen[i]-screen[j]).magnitude/1.56f));
                    for(int k=0;k<n;k++){
                        var p=Vector3.Lerp(screen[i],screen[j],k/(float)n);
                        Beam(p,At(p,eave+3.95f),.053f,Zinc,41,4);
                    }
                }
                Box(w*.41f,d*.57f,eave+.56f,eave+2.61f,0x9ea8a7,17,x-4.05f,z+1.55f);
                ServiceBank(x+5.26f,z+9.2f,eave+.56f,3);
                ServiceBank(x+5.26f,z+3.2f,eave+.56f,3);
                ServiceBank(x+5.26f,z-2.8f,eave+.56f,3);
                if(detail){
                    for(int i=0;i<3;i++){
                        Box(w-2.12f,1.07f,eave+.57f,eave+1.31f,Satin,41,x,z-d*.5f+2.45f+2.33f*i);
                    }
                    // Free-standing diagonal framing over the corner glazing.
                    for(int s=-1;s<=1;s+=2){
                        float p=x+s*(w*.5f+.19f);
                        for(int k=0;k<2;k++)Beam(V(p,y0,z-10+k*.34f),V(p,eave+3.66f,z-17+k*.34f),
                            .094f,k==0?Zinc:Spandrel,41,5);
                    }
                }
            }
            // Double-curved steel shell between the offices. The central
            // roof swells out over the court, then tapers to the east.
            static Vector3 Veil(float s,float t){
                float a=3.14159265f*s;
                float half=10.35f+7.4f*Mathf.Sin(a)*Mathf.Sin(a);
                if(t>0)half=Mathf.Min(half,12.15f);
                float centre=-13.65f-5.1f*Mathf.Sin(a)*(1-Mathf.Max(0,t));
                float y=13.22f+(1-t*t)*(.85f+5.92f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(a)),1.3f));
                return V(centre+t*half,y,39.8f-71*s);
            }
            void Skylight(){
                int n=detail?34:11,k=detail?18:6;
                for(int i=0;i<n;i++){
                    for(int j=0;j<k;j++){
                        float t=2f*j/k-1;
                        var a=Veil((float)i/n,t);var b=Veil((float)i/n,t+2f/k);
                        var c=Veil((i+1f)/n,t+2f/k);var d=Veil((i+1f)/n,t);
                        int tint=(i+j)%4==0?0x8aa3aa:0x86a0a8;
                        m.Tri(World(a),World(b),World(c),tint,18);
                        m.Tri(World(a),World(c),World(d),tint,18);
                        if(detail){
                            Beam(a,b,.051f,0xc3d3d7,41,4);
                            Beam(a,d,.044f,Zinc,41,4);
                            Beam(a,c,.044f,Satin,41,4);
                        }
                        if(i==0)Quad(At(a,12.96f),At(b,12.96f),b,a,Spandrel,41);
                        if(i==n-1)Quad(At(c,12.96f),At(d,12.96f),d,c,Spandrel,41);
                        if(j==0)Quad(At(d,12.96f),At(a,12.96f),a,d,Zinc,41);
                        if(j==k-1)Quad(At(b,12.96f),At(c,12.96f),c,b,Zinc,41);
                    }
                }
            }

            static readonly Vector3[] Mall={
                Plan(-64.100f,28.700f),Plan(-63.800f,29.800f),Plan(-62.500f,31.200f),Plan(-58.000f,36.100f),
                Plan(-54.600f,38.600f),Plan(-51.600f,39.450f),Plan(-45.000f,40.100f),Plan(-23.400f,40.650f),
                Plan(-19.800f,40.650f),Plan(-17.900f,40.450f),Plan(-9.270f,40.450f),Plan(-7.010f,40.700f),
                Plan(24.000f,40.870f),Plan(30.460f,40.830f),Plan(51.350f,39.180f),Plan(55.850f,37.900f),
                Plan(60.320f,34.130f),Plan(62.450f,30.020f),Plan(63.300f,22.730f),Plan(63.110f,7.760f),
                Plan(61.690f,-11.400f),Plan(60.370f,-23.810f),Plan(57.110f,-30.840f),Plan(51.290f,-34.920f),
                Plan(37.500f,-36.220f),Plan(12.700f,-36.780f),Plan(-7.900f,-37.600f),Plan(-22.290f,-41.350f),
                Plan(-43.230f,-46.360f),Plan(-49.780f,-46.780f),Plan(-55.180f,-45.240f),Plan(-59.310f,-41.710f),
                Plan(-61.140f,-37.520f),Plan(-63.510f,-24.050f),Plan(-65.820f,-6.190f),Plan(-66.290f,12.650f),
                Plan(-65.870f,21.430f)
            };
            static readonly int[] MallDeck={0,1,2,5,3,4,3,5,6,9,7,8,20,25,19,18,13,14,14,15,16,
                14,17,18,19,25,12,23,21,22,21,23,24,29,32,28,32,29,30,30,31,32,
                27,33,34,6,36,2,36,0,2,3,6,2,26,7,9,13,19,12,17,14,16,
                12,25,11,26,11,25,33,28,32,28,33,27,36,6,35,35,6,7,25,20,24,
                13,18,19,7,26,34,27,34,26,35,7,34,21,24,20,10,26,9,11,26,10};
            void Gate(float x,float z,float angle,float width){
                var centre=Plan(x,z);
                var axis=Rotate(Vector3.right,angle);
                var n=Rotate(Vector3.forward,angle);
                Vector3 P(float u,float y,float v)=>centre+axis*u+Y*y+n*v;
                float w=width*.5f;
                Box(width+.6f,3.35f,4.28f,4.51f,Zinc,41,x,z,angle);
                Box(width,1.94f,4.53f,10.77f,0x977548,39,x,z,angle);
                for(int side=-1;side<=1;side+=2){
                    var p=P(w*side,0,.82f);
                    Box(.44f,1.16f,-.2f,11.88f,DarkAlloy,41,p.x,p.z,angle);
                }
                // The rolled fascia deepens above the two gates. Each
                // neighbouring display turns through a quarter circle before
                // meeting the door reveal.
                var paving=P(0,0,1.39f);
                Box(width+9.09f,2.91f,-.67f,.377f,Paving,41,paving.x,paving.z,angle);
                var crown=P(0,0,1.65f);
                Box(width+.93f,1.51f,10.16f,12.44f,0x96856f,41,crown.x,crown.z,angle);
                int steps=detail?10:4;
                for(int side=-1;side<=1;side+=2){
                    Vector3 Curve(int j,float rise){
                        float t=j/(float)steps;
                        float u=w+.03f+1.74f*(1-Mathf.Cos(t*HalfPi));
                        float v=.92f+1.74f*Mathf.Sin(t*HalfPi);
                        float up=10.13f+1.79f*Mathf.Sin(t*HalfPi);
                        if(j>steps){
                            u=w+4.46f;v=.74f;up=11.92f;
                        }
                        return P(side*u,.38f+rise*(up-.38f),v);
                    }
                    for(int j=0;j<=steps;j++){
                        int left=side>0?j:j+1,right=side>0?j+1:j;
                        var a=Curve(left,0);var b=Curve(right,0);
                        var c=Curve(right,1);var d=Curve(left,1);
                        Quad(a,b,c,d,side<0?0x384e60:0x415966,18);
                        Quad(d,c,At(c,12.36f),At(d,12.36f),0xa5947a,41);
                        if(!detail)continue;
                        Beam(d,c,.083f,Brass,41,5);
                        Beam(d-Y*.094f,c-Y*.094f,.034f,0xf7e3b9,5,4);
                        if(j%3==0)Beam(Curve(j,0),Curve(j,1),.057f,DarkAlloy,41,5);
                        for(int k=0;k<3;k++){
                            float h=3.86f+2.58f*k;
                            Beam(At(a,h),At(b,h),.054f,DarkAlloy,41,4);
                        }
                    }
                }
                if(!detail)return;
                // Double leaf bronze doors, recessed jambs and a strip of
                // fixed glazing above the moving leaves.
                for(int i=0;i<6;i++){
                    float u=width*i/6-w,v=width*(i+1)/6-w;
                    var a=P(u,.41f,1.06f);var b=P(v,.41f,1.06f);
                    Screen(a,b,At(b,4.275f),At(a,4.275f),0x7795a3);
                    Quad(P(u,.4f,.52f),P(v,.4f,.52f),P(v,4.275f,.52f),P(u,4.275f,.52f),
                        i%3==0?0x836245:0x433a33,25);
                    for(int j=0;j<3;j++){
                        float h=j==0?.54f:j==1?3.25f:4.16f;
                        Beam(P(u,h,1.11f),P(v,h,1.11f),.056f,Brass,41,4);
                    }
                    Beam(P(u,.37f,1.06f),P(u,4.28f,1.06f),.065f,Satin,41,4);
                    if(i>=1 && i<=4){
                        float t=i%2==1?v-.15f:u+.15f;
                        Beam(P(t,.92f,1.19f),P(t,2.19f,1.19f),.043f,Brass,41,6);
                        for(int s=0;s<2;s++)Beam(P(t,.92f+1.27f*s,1.04f),P(t,.92f+1.27f*s,1.19f),.037f,Zinc,41,5);
                    }
                }
                // Vary the angle and pitch of each bronze strip. Clip it at
                // the reveal to keep the entrance edges clean.
                for(int layer=0;layer<3;layer++){
                    float z0=1.05f+.102f*layer;
                    float mean=layer==0?.47f:layer==1?-1.28f:1.83f;
                    for(int k=-12;k<=12;k++){
                        float slope=mean*(1+.63f*Mathf.Sin(k*2.471f+.92f*layer));
                        float b=7.6f+k*(layer==0?.78f:1.08f)+.27f*Mathf.Sin(k*2.6f);
                        float first=(4.62f-b)/slope,last=(10.13f-b)/slope;
                        float left=Mathf.Max(-w,Mathf.Min(first,last)),right=Mathf.Min(w,Mathf.Max(first,last));
                        if(right-left<.09f)continue;
                        Beam(P(left,slope*left+b,z0),P(right,slope*right+b,z0),layer==0?.038f:.052f,
                            layer==0?Pearl:layer==1?DarkAlloy:Brass,41,4);
                    }
                }
                for(int i=0;i<12;i++){
                    var p=P((i-5.5f)*width/12,7.63f,.99f);
                    Beam(At(p,4.6f),At(p,10.71f),.033f,0x755a39,41,4);
                    Drum(8,.063f,.063f,4.16f,4.305f,0xffe2a8,5,p.x+.38f*n.x,p.z+.38f*n.z);
                }
                for(int i=0;i<3;i++){
                    var p=P(0,0,1.91f+i*.374f);
                    Box(width+1.97f+i*.83f,.82f,-.25f,.389f-.13f*i,Paving,41,p.x,p.z,angle);
                    var v=P(0,0,2.33f+i*.374f);
                    Box(width+1.89f+i*.83f,.036f,.32f-.13f*i,.366f-.13f*i,Brass,39,v.x,v.z,angle);
                }
                // Two scales of the One monogram. The roundel contains the
                // small ITC inscription, with the n and e beside it.
                void One(float height,float size,float reach){
                    Vector3 L(float u,float v)=>P(-u*size,height+v*size,reach);
                    void Stroke(float a,float b,float c,float d,float r,int col,int kind){
                        Beam(L(a,b),L(c,d),r*size,col,kind,6);
                    }
                    for(int j=0;j<24;j++){
                        float a=j*Mathf.PI/12,b=(j+1)*Mathf.PI/12;
                        var u=L(-1+.49f*Mathf.Cos(a),.5f+.49f*Mathf.Sin(a));
                        var v=L(-1+.49f*Mathf.Cos(b),.5f+.49f*Mathf.Sin(b));
                        m.Tri(World(L(-1,.5f)),World(v),World(u),0xfaf0d9,5);
                    }
                    void Ink(float a,float b,float c,float d){
                        Beam(L(a,b)+n*.025f,L(c,d)+n*.025f,.029f*size,DarkAlloy,41,5);
                    }
                    Ink(-1.27f,.34f,-1.27f,.66f);Ink(-1.16f,.66f,-.94f,.66f);
                    Ink(-1.05f,.66f,-1.05f,.34f);Ink(-.68f,.66f,-.87f,.66f);
                    Ink(-.87f,.66f,-.87f,.34f);Ink(-.87f,.34f,-.68f,.34f);
                    void WhiteBar(float a,float b,float c,float d)=>Stroke(a,b,c,d,.089f,0xf8edda,5);
                    WhiteBar(-.29f,.04f,-.29f,.93f);WhiteBar(-.29f,.74f,.02f,.9f);
                    WhiteBar(.02f,.9f,.25f,.89f);WhiteBar(.25f,.89f,.38f,.73f);WhiteBar(.38f,.73f,.38f,.04f);
                    WhiteBar(.65f,.5f,1.46f,.5f);
                    for(int j=0;j<16;j++){
                        float a=j*.344f-.034f,b=a+.412f;
                        WhiteBar(1.06f+.41f*Mathf.Cos(a),.5f+.42f*Mathf.Sin(a),
                            1.06f+.41f*Mathf.Cos(b),.5f+.42f*Mathf.Sin(b));
                    }
                }
                One(10.49f,1.48f,2.47f);
                One(4.64f,.81f,1.53f);
            }
            void ShopFront(){
                int[] display={0x40566a,0x837664,0x4b6b77,0xab896c,0x506774,0x564b48};
                for(int i=0;i<Mall.Length;i++){
                    int j=(i+1)%Mall.Length;
                    var a=Mall[i];var b=Mall[j];
                    var n=Edge(a,b);
                    float length=(b-a).magnitude;
                    int panels=Mathf.Max(1,Mathf.RoundToInt(length/1.52f));
                    var centre=(a+b)*.5f;
                    bool lobby=centre.z>38 && Mathf.Abs(centre.x+13.6f)<5.5f;
                    bool service=centre.z< -18 || (centre.x>59 && centre.z<12);
                    float span=0;
                    for(int k=0;k<panels;k++){
                        var p=Vector3.Lerp(a,b,(float)k/panels);
                        var q=Vector3.Lerp(a,b,(k+1f)/panels);
                        if(lobby){
                            Quad(At(p,-1),At(q,-1),At(q,12.05f),At(p,12.05f),Shadow,18);
                            continue;
                        }
                        int tint=display[(i+k/5)%display.Length];
                        if(service){
                            m.Face(World(At(p,-1.1f)),World(At(q,-1.1f)),World(At(q,12.05f)),World(At(p,12.05f)),0x6f8893,3,1.65f,7.8f,0,span);
                            span+=1.65f;
                            if(detail){
                                var c=p+n*.19f;
                                var d=q+n*.19f;
                                if(k%3==0)Beam(At(c,.41f),At(c,11.97f),.084f,Zinc,41,4);
                                for(int h=0;h<3;h++){
                                    float sill=1.12f+h*3.75f;
                                    Beam(At(c,sill),At(d,sill),.069f,DarkAlloy,41,4);
                                    Quad(At(c,sill),At(d,sill),At(d,sill+.38f),At(c,sill+.38f),Satin,41);
                                    if(h==2 && (k/3)%3==1)
                                        for(int t=0;t<7;t++){
                                            float y=sill+.52f+t*.165f;
                                            Beam(At(c,y),At(d,y),.053f,Zinc,41,4);
                                        }
                                }
                            }
                        }else{
                            Quad(At(p,-.05f),At(q,-.05f),At(q,12.05f),At(p,12.05f),tint,18);
                            if(detail){
                                var u=p+n*.29f;var v=q+n*.29f;
                                int bay=(k/5+i)%6;
                                var cap=n*(bay==1 || bay==4?.69f:.52f);
                                var a1=p+cap;
                                var b1=q+cap;
                                Quad(At(a1,4.29f),At(b1,4.29f),At(b1,4.93f),At(a1,4.93f),bay==1?Pearl:bay==3?Brass:DarkAlloy,41);
                                Quad(At(a1,4.29f),At(b1,4.29f),At(q,4.29f),At(p,4.29f),Zinc,41);
                                if(k%5==0){
                                    Quad(At(p,.38f),At(a1,.38f),At(a1,11.84f),At(p,11.84f),DarkAlloy,41);
                                    Beam(At(a1,.38f),At(a1,11.84f),.073f,Satin,41,4);
                                }
                                if(bay==1 || bay==4){
                                    for(int r=0;r<5;r++){
                                        var fin=Vector3.Lerp(u,v,(r+.35f)/5);
                                        var tip=fin+cap*.38f+(v-u)*.045f;
                                        Quad(At(fin,4.96f),At(tip,4.96f),At(tip,11.54f),At(fin,11.54f),r%2==0?Zinc:Brass,41);
                                    }
                                }else if(bay==2 || bay==5){
                                    var mid=(u+v)*.5f+n*.12f;
                                    Beam(At(u,5.16f),At(mid,8.18f),.044f,Brass,41,5);
                                    Beam(At(mid,8.18f),At(v,11.44f),.044f,Brass,41,5);
                                }
                                Beam(At(a1,4.77f),At(b1,4.77f),.041f,0xf4d7a3,39,4);
                                Screen(At(u,.43f),At(v,.43f),At(v,11.65f),At(u,11.65f),0x8fa6a8);
                                Beam(At(u,.31f),At(u,11.82f),.056f,DarkAlloy,41,4);
                                for(int t=0;t<2;t++){
                                    float y=4.42f+t*3.8f;
                                    Beam(At(u,y),At(v,y),.054f,t==0?Brass:DarkAlloy,41,4);
                                }
                            }
                        }
                    }
                }
            }
            public void Huashan(){
                var frame=Shift(Mall,0,12.03f);
                var plinth=Shift(Mall,.41f,-2.7f);
                Between(plinth,Shift(Mall,.41f,.39f),Paving,41);
                Deck(Shift(Mall,.41f,.39f),MallDeck,Paving);
                ShopFront();
                // The champagne-coloured canopy is a folded soffit. It
                // projects beyond both shop floors and narrows into the lip.
                var outboard=Shift(Mall,1.92f,11.96f);
                var round=Shift(Mall,2.32f,12.31f);
                var edge=Shift(Mall,2.33f,12.94f);
                var deck=Shift(Mall,2.08f,13.18f);
                Between(frame,outboard,0xad8f6b,39);
                Between(outboard,round,0xcdb084,39);
                Between(round,edge,Satin,41);
                Between(edge,deck,Pearl,41);
                Deck(deck,MallDeck,0xaaa99c);
                if(detail){
                    // Narrow parapet and independent guard rail at the perimeter
                    // of the accessible roof. Keep the projecting canopy free.
                    var top=Shift(Mall,.06f,13.46f);
                    Between(Shift(Mall,.06f,13.15f),top,Satin,41);
                    Between(top,Shift(Mall,-.17f,13.46f),Pearl,41);
                    Between(Shift(Mall,-.17f,13.46f),Shift(Mall,-.17f,13.15f),Zinc,41);
                    var rim=Shift(Mall,-.055f,14.36f);
                    for(int i=0;i<rim.Length;i++){
                        int j=(i+1)%rim.Length;
                        Beam(rim[i],rim[j],.041f,DarkAlloy,41,5);
                        Beam(At(rim[i],13.91f),At(rim[j],13.91f),.027f,Zinc,41,4);
                        int count=Mathf.CeilToInt((rim[j]-rim[i]).magnitude/1.88f);
                        for(int k=0;k<count;k++){
                            var post=Vector3.Lerp(rim[i],rim[j],(float)k/count);
                            Beam(At(post,13.44f),post,.038f,DarkAlloy,41,4);
                        }
                    }
                    Between(Shift(Mall,2.34f,12.72f),Shift(Mall,2.34f,12.81f),0xffdfa6,5);
                    for(int i=0;i<frame.Length;i++){
                        int j=(i+1)%frame.Length;
                        int n=Mathf.Max(1,Mathf.RoundToInt((frame[j]-frame[i]).magnitude/1.96f));
                        for(int k=0;k<n;k++)
                            Beam(Vector3.Lerp(frame[i],frame[j],k/(float)n),Vector3.Lerp(outboard[i],outboard[j],k/(float)n),
                                 .021f,DarkAlloy,41,4);
                    }
                }
                Gate(-13.55f,40.55f,0,8.12f);
                Gate(-59.3f,34.78f,.794f,6.73f);
                Wing(-42.8f,12.3f,28.5f,47.9f,true);
                Wing(15.35f,13.5f,29.25f,48.4f,false);
                Skylight();
                // Rear office wing, plant enclosure and six planted pockets.
                var rear=CornerPlan(23f,-25.5f,43.1f,16.6f,2.25f);
                Loft(Shift(rear,0,13.12f),Shift(rear,-.45f,16.39f),0x7d898b,17);
                ServiceBank(30.7f,-26.4f,16.39f,5);
                ServiceBank(12.1f,-26.4f,16.39f,6);
                for(int j=0;j<3;j++)for(int i=0;i<2;i++){
                    float x=41.8f+j*8.65f,z=23.2f-i*12.9f;
                    var bed=CornerPlan(x,z,7.88f,11.75f,2.1f);
                    Loft(Shift(bed,0,13.13f),Shift(bed,0,13.61f),Paving,41);
                    Loft(Shift(bed,-.29f,13.59f),Shift(bed,-.29f,13.82f),0x536544,19);
                    if(!detail)continue;
                    for(int k=0;k<5;k++){
                        float a=1.256637f*k+.7f*i;
                        Ball(x+1.8f*Mathf.Cos(a),13.93f,z+3.1f*Mathf.Sin(a),1.03f,.66f,
                            k%2==0?0x426044:0x688054,19,5,1.31f);
                    }
                }
            }
        }
    }
}
