using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // One six-hour display cycle in game universal time plus UTC+8.
        // Reduce the double before passing a quarter to the material so a
        // multi-year save can still change exactly at a 15-minute boundary.
        public static int PlazaQuarter(double universalTime){
            int q=(int)(System.Math.Floor(universalTime/900.0)%24);
            return (q+32)%24;
        }
        // The 309 m outline ends at the crown. The visible mast above it
        // brings the tip to 374 m. Dimensions are metres in the survey frame.
        internal sealed class HarbourPlaza : Form {
            const float Wing=24.09f,Depth=22.41f,BaseY=30.5f,Setback=268,
                Floor=(Setback-BaseY)/60f,Third=2*Mathf.PI/3;
            const int Brass=0xdcb674,Ceramic=0x829fb1,Bronze=0xbc976a,Stainless=0xc4d1d4,
                Blue=0x567084,Smoke=0x2b3d4b,Marble=0x43454a,Dusk=0x232f37;
            static readonly Vector3 Y=Vector3.up;
            readonly bool close;
            public HarbourPlaza(Batch mesh,Vector3 at,float angle,bool near):
                base(mesh,at,angle+4.61f*Mathf.Deg2Rad){close=near;}
            static Vector3 Turn(Vector3 a,int i)=>Rotate(a,-Third*i);
            static Vector3 At(Vector3 p,float y){p.y=y;return p;}
            static Vector3[] Plan(float h,float size=1){
                Vector3[] a=new Vector3[12];
                for(int i=0;i<3;i++){
                    int k=4*i;
                    a[k]=Turn(V(Wing*size,h,-Depth*size),i);
                    a[k+1]=Turn(V(-Wing*size,h,-Depth*size),i);
                    a[k+2]=Turn(V(-24.32f*size,h,-17.41f*size),i);
                    a[k+3]=Turn(V(-27.41f*size,h,-12.09f*size),i);
                }
                return a;
            }
            static Vector3[] Triangle(float h,float radius)=>new[]{
                V(0,h,radius),V(.8660254f*radius,h,-.5f*radius),V(-.8660254f*radius,h,-.5f*radius)};
            void Strip(Vector3 a,Vector3 b,float lo,float hi,int colour,int kind=41){
                Quad(At(a,lo),At(b,lo),At(b,hi),At(a,hi),colour,kind);
            }
            public void Build(){
                m.Seed=1992;
                var plan=Plan(BaseY);
                Loft(Plan(-3,.973f),Plan(.47f,.973f),Dusk,42);
                Loft(Plan(.46f,.869f),Plan(20.78f,.869f),Smoke,47);
                // Return the soffit to the glazing plane, including the three
                // truncated corners. Close the underside above grade as well.
                for(int j=0;j<12;j++){
                    int k=(j+1)%12;
                    var a=At(plan[j],20.72f);var b=At(plan[k],20.72f);
                    Quad(At(a*.866f,20.72f),At(b*.866f,20.72f),b,a,Marble,41);
                    m.Tri(World(At(a*.973f,-3)),World(V(0,-3,0)),World(At(b*.973f,-3)),Dusk,42);
                    Quad(At(a*.94f,BaseY-.01f),At(b*.94f,BaseY-.01f),At(b,BaseY-.01f),At(a,BaseY-.01f),Steel,41);
                }
                Loft(Plan(20.72f),Plan(24.34f),Marble,41);
                Loft(Plan(24.28f,.94f),Plan(BaseY,.94f),Dusk,18);
                for(int i=0;i<3;i++){
                    GrandHall(i);
                    Facade(i);
                    for(int j=i*4+1;j<=i*4+3;j++){
                        var a=plan[j];var b=plan[(j+1)%12];
                        Strip(a,b,24.06f,Setback,Blue,3);
                        var n=Vector3.Cross(b-a,Y).normalized;
                        for(int k=0;k<=60;k++){
                            float h=BaseY+Floor*k;
                            Strip(a+n*.086f,b+n*.086f,h-1.27f,h,Stainless,41);
                        }
                        if(close){
                            Beam(At(a,23.89f),At(a,Setback),.134f,Stainless,41,5);
                            if((j%4)==2){
                                var mid=(a+b)*.5f;
                                Beam(At(mid,24.1f),At(mid,Setback),.091f,Steel,41,5);
                            }
                        }
                    }
                }
                Loft(Plan(Setback-.37f),Plan(Setback),Steel,41);
                Beacon();
            }
            void Facade(int index){
                var x=Turn(Vector3.left,index);var n=Turn(Vector3.back,index);
                Vector3 P(float dx,float h,float lift=0)=>x*dx+n*(Depth+lift)+Y*h;
                void Curtain(float left,float right,int lo,int hi,int tint){
                    int count=Mathf.RoundToInt((right-left)*.75f);
                    float bottom=BaseY+lo*Floor,top=BaseY+hi*Floor;
                    m.Face(World(P(left,bottom)),World(P(right,bottom)),World(P(right,top)),World(P(left,top)),
                        tint,48,count,3*(hi-lo),3*lo,Mathf.RoundToInt((left+Wing)*.75f));
                }
                void Trim(float left,float right,float bottom,float top,float lift,int colour,int finish=41){
                    Strip(P(left,0,lift),P(right,0,lift),bottom,top,colour,finish);
                }
                // Three graded returns step the broad gold field down under
                // the two silver cornices. The glass sides are continuous.
                Curtain(-16.08f,16.08f,0,54,Bronze);
                Curtain(-9.39f,9.39f,54,56,Bronze);
                Curtain(-Wing,Wing,56,60,Blue);
                for(int sign=-1;sign<=1;sign+=2){
                    float a=sign<0?-Wing:16.08f,b=sign<0?-16.08f:Wing;
                    Curtain(a,b,0,54,Blue);
                    Curtain(sign<0?-Wing:9.39f,sign<0?-9.39f:Wing,54,56,Blue);
                    for(int k=1;k<=60;k++){
                        float hi=BaseY+Floor*k,edge=k<=54?16.08f:k<=56?9.39f:0;
                        Trim(sign<0?-Wing:edge,sign<0?-edge:Wing,hi-1.29f,hi,.075f,Stainless);
                    }
                    Trim(sign*16.08f-.12f,sign*16.08f+.12f,BaseY,BaseY+54*Floor,.11f,Brass);
                    Trim(sign*9.39f-.12f,sign*9.39f+.12f,BaseY+54*Floor,BaseY+56*Floor,.127f,Brass);
                }
                if(close){
                    for(int i=-11;i<=11;i++){
                        float c=i*1.34f;
                        Trim(c-.047f,c+.047f,BaseY,BaseY+Floor*(Mathf.Abs(i)<=6?56:54),.074f,Brass);
                    }
                }
                // Successive groups of one, three and five ceramic stripes.
                for(int g=0;g<3;g++){
                    for(int k=-g;k<=g;k++){
                        float c=k*3.48f;
                        float lo=g==0?39.88f:g==1?109.1f:170.92f;
                        float hi=g==0?97.17f:g==1?147.84f:230.08f-Mathf.Abs(k)*4.14f;
                        Trim(c-.58f,c+.58f,lo,hi,.164f,Ceramic,18);
                        if(!close)continue;
                        Trim(c-.68f,c-.58f,lo,hi,.19f,Brass);
                        Trim(c+.58f,c+.68f,lo,hi,.19f,Brass);
                        for(float z=lo+Floor;z<hi-.2f;z+=Floor)
                            Trim(c-.58f,c+.58f,z-.08f,z,.194f,Dark);
                    }
                }
                for(int i=0;i<8;i++){
                    float c=(i-3.5f)*4.02f;
                    Trim(c-1.32f,c+1.32f,152.55f,159.37f,.254f,Dusk);
                    if(!close)continue;
                    for(int k=-2;k<=2;k++){
                        float offset=c+.49f*k;
                        Trim(offset-.031f,offset+.031f,152.56f,159.36f,.29f,Brass);
                    }
                }
            }
            void GrandHall(int index){
                var t=Turn(Vector3.left,index);var n=Turn(Vector3.back,index);
                Vector3 P(float x,float h,float r=0)=>t*x+n*(Depth+r)+Y*h;
                float direction=-index*Third;
                void Band(float a,float b,float y,float top,float r,int colour,int kind=41){
                    Strip(P(a,0,r),P(b,0,r),y,top,colour,kind);
                }
                Band(-Wing,Wing,24.32f,BaseY,-.22f,Bronze,18);
                for(int side=-1;side<=1;side+=2){
                    float x=side*18.46f;
                    Band(x-5.63f,x+5.63f,24.29f,28.44f,.023f,Marble);
                    x=side*21.28f;
                    Band(x-2.81f,x+2.81f,28.42f,BaseY,.023f,Marble);
                }
                for(int k=-3;k<=3;k++){
                    var p=P(k*7.64f,0,-1.29f);
                    Drum(close?12:6,1.02f,1.02f,.22f,19.06f,Marble,41,p.x,p.z);
                    Drum(close?12:6,1.03f,1.7f,19.05f,20.84f,0x676567,41,p.x,p.z);
                    if(!close)continue;
                    for(int j=1;j<=9;j++)Drum(12,1.045f,1.045f,j*1.98f,j*1.98f+.046f,Steel,41,p.x,p.z);
                    Drum(12,1.19f,1.19f,.43f,1.03f,Dusk,41,p.x,p.z);
                }
                Band(-Wing,Wing,20.64f,20.99f,.07f,Steel);
                Band(-Wing,Wing,23.91f,24.07f,.078f,Steel);
                for(int j=0;j<8;j++){
                    float u=(j-3.5f)*3.23f;
                    Band(u-1.15f,u+1.15f,24.38f,29,-.186f,Dusk);
                    if(!close)continue;
                    for(int k=-2;k<=2;k++)Band(u+k*.44f-.04f,u+k*.44f+.04f,24.38f,29,-.147f,Steel);
                    for(int k=1;k<=9;k++)Band(u-1.15f,u+1.15f,24.38f+k*.46f,24.43f+k*.46f,-.13f,Steel);
                }
                Band(-20.91f,20.91f,4.83f,6.24f,-2.76f,Stainless,5);
                if(!close)return;
                for(int k=-5;k<=5;k++){
                    var f=P(k*3.72f,0,-1.71f);
                    Box(1.77f,.18f,20.67f,20.716f,0xffdea1,5,f.x,f.z,direction);
                }
                for(int k=-8;k<=8;k++){
                    var p=P(k*2.43f,0,-2.68f);
                    Box(.115f,.22f,.48f,20.79f,Dusk,41,p.x,p.z,direction);
                }
                for(int j=-1;j<=1;j++){
                    var p=P(j*5.57f,0,-2.17f);
                    Box(4.87f,.98f,.45f,4.43f,Blue,18,p.x,p.z,direction);
                    Box(5.06f,1.46f,4.39f,4.6f,Brass,41,p.x,p.z,direction);
                    for(int k=-1;k<=1;k++){
                        var q=p+n*.54f+t*(k*1.82f);
                        Beam(q+Y*.49f,q+Y*4.37f,.051f,Brass,41,6);
                    }
                }
            }
            void Beacon(){
                // Deck profiles in the map reach 268, 275, 282 and 310 m.
                // The gold cage is independent of the stepped plant floors.
                Loft(Plan(267.96f,.82f),Plan(275,.82f),Smoke,18);
                Loft(Triangle(274.98f,24.57f),Triangle(282,24.57f),Blue,18);
                for(int k=1;k<=3;k++){
                    float z=275+2.26f*k;
                    Loft(Triangle(z-.37f,24.76f),Triangle(z,24.76f),Stainless,41,false);
                }
                if(close)for(int k=0;k<18;k++){
                    float z=268.45f+k*.353f;
                    Loft(Plan(z,.826f),Plan(z+.143f,.826f),0x93a3a8,41,false);
                }
                Loft(Triangle(281.97f,18.98f),Triangle(290.41f,18.98f),Ceramic,18);
                Loft(Triangle(290.4f,18.95f),Triangle(294.99f,18.95f),Smoke,41);
                var eave=Triangle(294.96f,18.95f);
                var peak=Triangle(309.28f,3.41f);
                Loft(eave,peak,0x839b9f,18);
                var feet=Triangle(Setback,29.88f);
                var head=Triangle(284.57f,29.88f);
                var clock=Triangle(309.62f,3.58f);
                var finial=Triangle(325.88f,3.58f);
                for(int i=0;i<3;i++){
                    int j=(i+1)%3;
                    Beam(feet[i],head[i],.97f,Brass,41,close?10:5);
                    var knee=At(head[i]*.665f,294.93f);
                    Beam(head[i],knee,.78f,Brass,41,close?10:5);
                    Beam(knee,clock[i],.78f,Brass,41,close?10:5);
                    Beam(clock[i],finial[i],.61f,Brass,41,8);
                    Beam(finial[i],Y*329.5f,.41f,Brass,41,6);
                    Beam(head[i],head[j],.31f,Brass,41,6);
                    Beam(At(head[i],282),At(head[i]*.605f,282),.36f,Brass,41,6);
                    var d=At(head[i]*.77f,275);
                    Beam(At(head[i],275),d,.31f,Brass,41,6);
                    for(int k=0;k<4;k++){
                        float lower=309.25f+4.1f*k;
                        Strip(clock[i],clock[j],lower,lower+4.08f,Dusk,18);
                        // Seed 0 is the top band. The next hour advances
                        // down the four panels as each quarter elapses.
                        var left=clock[i]*1.025f;var right=clock[j]*1.025f;
                        m.Face(World(At(left,lower+.09f)),World(At(right,lower+.09f)),
                            World(At(right,lower+1.37f)),World(At(left,lower+1.37f)),Stainless,50,1,0,3-k);
                        if(close){
                            var mid=(clock[i]+clock[j])*.5f;
                            Beam(At(mid,lower+1.37f),At(mid,lower+4.1f),.116f,Steel,41,5);
                        }
                    }
                    if(!close)continue;
                    var n=Vector3.Cross(eave[j]-eave[i],Y).normalized;
                    for(int k=0;k<=22;k++){
                        float f=k/22f;
                        var sill=Vector3.Lerp(eave[i],eave[j],f);
                        Beam(sill+n*.093f,Vector3.Lerp(peak[i],peak[j],f)+n*.093f,.076f,Stainless,41,5);
                        Beam(At(sill,290.42f)+n*.1f,sill+n*.1f,.097f,Steel,41,5);
                    }
                    for(int k=1;k<8;k++){
                        float f=k/8f;
                        Beam(Vector3.Lerp(eave[i],peak[i],f)+n*.084f,Vector3.Lerp(eave[j],peak[j],f)+n*.084f,.066f,Stainless,41,5);
                    }
                    for(int k=0;k<4;k++){
                        float h=282.37f+k*2.01f;
                        Beam(At(eave[i],h),At(eave[j],h),.16f,Steel,41,5);
                    }
                    for(int k=0;k<6;k++){
                        var p=Vector3.Lerp(feet[i],feet[j],.16f+k*.136f)*1.303f;
                        var inward=At(p*.93f,Setback+.37f);
                        Beam(At(p,Setback+.24f),inward,.21f,Stainless,41,6);
                        Ball(p.x,Setback+.36f,p.z,.53f,.287f,0xffc38c,5,4);
                    }
                }
                Loft(Triangle(325.61f,3.59f),Triangle(325.88f,3.59f),Brass,41);
                Drum(close?14:7,.84f,.29f,325.58f,373.62f,Stainless,41);
                Drum(9,.29f,.214f,373.62f,374,0x71221d,0);
                m.ObstructionHead(World(V(0,373.81f,0)));
                if(close)for(int i=0;i<8;i++){
                    float h=330.1f+i*5.93f;
                    Drum(10,.91f-i*.071f,.87f-i*.071f,h,h+.194f,Steel,41);
                }
            }
        }
    }
}
