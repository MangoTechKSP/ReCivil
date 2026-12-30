using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // One IFC. The full depth glazing, intermediate wings and folded
        // corner piers disappear at different stages of the setback.
        internal sealed class Exchange:Form {
            const int Blue=0x6486a1,Light=0x96b7c7,Shadow=0x425f75,SteelBlue=0x94a9b4,
                Frost=0xdce1e0,Black=0x20303e,Vents=0x2e414d,Limestone=0xc4bcaa;
            const float W=12.98f,Angle=Mathf.PI/2;
            static readonly Vector3 Y=Vector3.up;
            readonly bool close;
            public Exchange(Batch b,Vector3 o,float yaw0,bool near):
                base(b,o,yaw0+38.09f*Mathf.Deg2Rad){close=near;}
            static Vector3 Turn(Vector3 p,int k)=>Rotate(p,-Angle*k);
            static Vector3 P(float x,float z)=>V(x,0,z);
            public void Build(){
                m.Seed=1998;
                Arcade();
                Tier(17,149,P(-W,25.36f),P(W,25.36f),P(W,22.96f),P(17.23f,22.96f),
                    P(17.23f,20.15f),P(20.15f,17.23f),P(22.96f,17.23f),P(22.96f,W));
                Tier(149,162,P(-W,25.36f),P(W,25.36f),P(W,22.96f),P(17.23f,22.96f),
                    P(17.23f,17.23f),P(22.96f,17.23f),P(22.96f,W));
                Tier(162,178,P(-W,22.94f),P(W,22.94f),P(W,20.15f),P(17.23f,20.15f),
                    P(17.23f,17.23f),P(20.15f,17.23f),P(20.15f,W));
                Tier(178,194,P(-W,20.23f),P(W,20.23f),P(W,17.23f),P(17.23f,17.23f),P(17.23f,W));
                Tier(194,203,P(-W,18.64f),P(W,18.64f),P(W,15.85f),P(15.85f,15.85f),P(15.85f,W));
                Crown();
            }
            void Tier(float lo,float hi,params Vector3[] floor){
                for(int k=0;k<4;k++){
                    for(int j=0;j<floor.Length;j++){
                        var a=Turn(floor[j],k);
                        var b=j+1<floor.Length?Turn(floor[j+1],k):Turn(floor[0],k+1);
                        bool diagonal=floor.Length==8 && j==4;
                        int tint=j==0?Blue:diagonal?Light:(j%2==0?0x7493a7:Shadow);
                        Bay(a,b,lo,hi,tint,diagonal);
                        m.Tri(World(hi*Y),World(a+hi*Y),World(b+hi*Y),SteelBlue,41);
                        if(lo!=17)continue;
                        var p=a.normalized*21.74f+17*Y;var q=b.normalized*21.74f+17*Y;
                        Quad(p,q,b+17*Y,a+17*Y,SteelBlue,41);
                    }
                }
            }
            void Bay(Vector3 a,Vector3 b,float low,float high,int tint,bool diagonal){
                Vector3 t=(b-a).normalized,n=Vector3.Cross(t,Y);
                int panes=Mathf.Max(2,Mathf.RoundToInt((b-a).magnitude/1.527f));
                void Panel(float start,float end,int color,float lift,int surface){
                    float lo=Mathf.Max(low,start),hi=Mathf.Min(high,end);
                    if(hi<=lo)return;
                    var p=a+n*lift;var q=b+n*lift;
                    m.Face(World(p+lo*Y),World(q+lo*Y),World(q+hi*Y),World(p+hi*Y),
                        color,surface,panes,(hi-lo)*(3/4.43f),(lo-17)*(3/4.43f));
                }
                Panel(low,high,tint,0,48);
                // Louvre belts interrupted by the bright diagonal returns.
                void Screen(float lo,float hi){
                    Panel(lo,hi,Black,.047f,41);
                    if(close && high>lo && low<hi)
                        for(float h=lo+.22f;h<hi;h+=.42f)
                            Panel(h,h+.068f,Vents,.064f,41);
                }
                if(!diagonal){
                    Screen(20.45f,27.8f);
                    Screen(119.48f,121.74f);
                    Screen(124,131.88f);
                    Screen(190.64f,192.56f);
                    Screen(196.57f,198.16f);
                    Screen(199.44f,201.4f);
                }
                Panel(high-.24f,high,SteelBlue,.052f,41);
                if(!close)return;
                for(int j=0;j<panes;j++){
                    var c=Vector3.Lerp(a,b,j/(float)panes);
                    var r=c-t*.048f+n*.092f;var s=r+t*.096f;
                    var h=low*Y;var f=high*Y;
                    Quad(r+h,s+h,s+f,r+f,Frost,41);
                    Quad(s+h,s-n*.095f+h,s-n*.095f+f,s+f,SteelBlue,41);
                    Quad(r-n*.095f+h,r+h,r+f,r-n*.095f+f,Light,41);
                }
                // Narrow double gaskets run across the head and sill of
                // each spandrel. The glass handles subpixel window detail.
                for(float h=30.29f;h<193;h+=4.43f){
                    if(h<low || h>=high || (h>119 && h<132))continue;
                    Panel(h,h+.047f,SteelBlue,.036f,41);
                    Panel(h+.58f,h+.63f,SteelBlue,.036f,41);
                }
            }
            void Arcade(){
                int count=close?96:32;
                Drum(count,26.65f,26.65f,-3,8.42f,Limestone,42);
                Drum(count,26.73f,26.77f,8.33f,8.64f,SteelBlue,41);
                Drum(count,21.92f,21.92f,8.63f,17.03f,Shadow,47);
                for(int k=0;k<4;k++){
                    // Twin bright piers in the open entrance between two
                    // rounded, glazed corners. Leave a clear lobby recess.
                    for(int sign=-1;sign<=1;sign+=2){
                        var c=Turn(P(sign*6.9f,23.35f),k);
                        Drum(close?20:8,.94f,.88f,8.6f,17.1f,Frost,41,c.x,c.z);
                        if(close){
                            Drum(20,1.04f,1,8.61f,8.94f,SteelBlue,41,c.x,c.z);
                            Drum(20,.95f,1.06f,16.54f,17.02f,SteelBlue,41,c.x,c.z);
                        }
                    }
                    Vector3 At(float f,float r)=>Rotate(P(0,r),-Angle*(k+f));
                    int segments=close?14:5;
                    for(int j=0;j<=segments;j++){
                        float f=.254f+.492f*j/segments;
                        var p=At(f,26.03f);
                        if(close){
                            Beam(p+8.6f*Y,p+17.05f*Y,.078f,Frost,41);
                            Beam(At(f,26.65f)-.2f*Y,At(f,26.65f)+8.37f*Y,.034f,SteelBlue,41);
                        }
                        var q=At(f,21.83f);
                        if(j==0 || j==segments){
                            var u=j==0?q:p;var v=j==0?p:q;
                            Quad(u+8.63f*Y,v+8.63f*Y,v+17*Y,u+17*Y,Black,18);
                        }
                        if(j==segments)continue;
                        var s=At(f+.492f/segments,26.03f);
                        Quad(p+8.63f*Y,s+8.63f*Y,s+17*Y,p+17*Y,Shadow,18);
                        if(close)foreach(float h in new[]{13.31f,14.44f,15.56f}){
                            Beam(p+h*Y,s+h*Y,.072f,SteelBlue,41);
                        }
                    }
                    if(!close)continue;
                    for(int i=0;i<=10;i++){
                        float f=(i-5)*.027f;
                        var p=At(f,21.96f);
                        Beam(p+8.64f*Y,p+17*Y,.076f,SteelBlue,41);
                        if(i==10)break;
                        var q=At(f+.027f,21.96f);
                        foreach(float y in new[]{12.3f,14.24f,16.82f}){
                            Beam(p+y*Y,q+y*Y,.076f,SteelBlue,41);
                        }
                    }
                    for(int j=-2;j<=2;j++){
                        var x=Turn(Vector3.right,k);var n=Turn(Vector3.forward,k);
                        var p=n*26.69f+x*(j*3.76f);
                        p=p.normalized*26.68f;
                        float a=-k*Angle-Mathf.Atan2(p.x*n.z-p.z*n.x,Vector3.Dot(p,n));
                        Box(2.77f,.38f,.2f,5.17f,Shadow,47,p.x,p.z,a);
                        Box(3.08f,.61f,5.05f,5.23f,SteelBlue,41,p.x,p.z,a);
                        Box(.083f,.42f,.2f,5.09f,Frost,41,p.x,p.z,a);
                    }
                }
            }
            void Crown(){
                Box(27,27,202.97f,205.74f,Vents,41);
                Box(25.6f,25.6f,205.7f,205.97f,SteelBlue,41);
                Box(11.1f,10.95f,205.9f,207.64f,Vents,41);
                Box(11.4f,11.24f,207.61f,207.93f,SteelBlue,41);
                for(int k=0;k<4;k++){
                    Vector3 Pt(float x,float y,float z)=>Turn(V(x,y,z),k);
                    for(int j=0;j<=(close?17:5);j++){
                        float x=-W+2*W*j/(close?17:5);
                        int steps=close?8:3;
                        for(int i=0;i<steps;i++){
                            Vector3 Rib(int at,float dx,float shift){
                                float u=at/(float)steps;
                                return Pt(x+dx,202.84f+7.16f*Mathf.Sin(1.46f*u),
                                    18.78f-4.47f*(1-Mathf.Cos(1.46f*u))+shift);
                            }
                            var a=Rib(i,-.158f,0);var b=Rib(i,.158f,0);
                            var c=Rib(i+1,.158f,0);var d=Rib(i+1,-.158f,0);
                            Quad(a,b,c,d,Frost,41);
                            if(!close)continue;
                            Quad(b,Rib(i,.158f,-.55f),Rib(i+1,.158f,-.55f),c,SteelBlue,41);
                            Quad(Rib(i,-.158f,-.55f),a,d,Rib(i+1,-.158f,-.55f),Frost,41);
                        }
                        if(close)Beam(Pt(x,205.74f,13.48f),Pt(x,209.87f,15.29f),.097f,SteelBlue,41);
                    }
                    Beam(Pt(-W,209.866f,14.71f),Pt(W,209.866f,14.71f),.114f,Frost,41);
                    for(int j=-1;j<=1;j++){
                        float x=j*11.7f;
                        Beam(Pt(x,203,17.87f),Pt(x,207.67f,16.58f),.105f,SteelBlue,41);
                        Beam(Pt(x,207.67f,16.58f),Pt(x,205.82f,13.26f),.12f,SteelBlue,41);
                    }
                    for(int i=0;i<(close?14:4);i++){
                        float h=203.1f+i*(close?.33f:1.1f);
                        float z=17.87f-.067f*(h-203)*(h-203);
                        Quad(Pt(-W,h,z),Pt(W,h,z),Pt(W,h+.24f,z),Pt(-W,h+.24f,z),Light,41);
                    }
                    var c0=Pt(11.35f,0,11.35f);
                    Drum(8,.23f,.17f,205.9f,209.63f,SteelBlue,41,c0.x,c0.z);
                    Drum(8,.18f,.15f,209.61f,210,0x71221d,0,c0.x,c0.z);
                    // Keep the aperture above the encircling rib tips. The
                    // minimum 18 cm disc still overlaps the 210 m red cap.
                    m.ObstructionHead(World(V(c0.x,210.08f,c0.z)));
                    if(!close)continue;
                    for(int j=0;j<3;j++){
                        var p=Pt((j-1)*5.24f,0,9.24f);
                        Drum(16,2.22f,2.21f,205.93f,206.49f,Frost,41,p.x,p.z);
                        Drum(16,1.91f,1.91f,206.48f,206.6f,Black,41,p.x,p.z);
                        for(int r=0;r<6;r++){
                            var h=p+206.65f*Y;
                            Beam(h,h+Rotate(P(1.8f,0),r*Mathf.PI/3),.12f,SteelBlue,41);
                        }
                    }
                }
            }
        }
    }
}
