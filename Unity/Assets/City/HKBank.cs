using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Batch {
        internal void OfficeRoof(Vector3 a,Vector3 b,Vector3 c,int tint){
            int k=V.Count;
            Tri(a,b,c,tint,48);
            uv[k+1]=new Vector2(39,0);
            uv[k+2]=new Vector2(19.5f,28);
        }
        // Store the actual height of each corner. The sloping edges of a
        // triangular shaft must not shear the horizontal curtain-wall joints.
        internal void OfficePane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,float bays,float level,float unit){
            int k=V.Count;
            Face(a,b,c,d,tint,48);
            uv[k]=new Vector2(0,(a.y-level)*unit);
            uv[k+1]=new Vector2(bays,(b.y-level)*unit);
            uv[k+2]=new Vector2(bays,(c.y-level)*unit);
            uv[k+3]=new Vector2(0,(d.y-level)*unit);
        }
    }

    public sealed partial class Landmark {
        // Hong Kong, Bank of China Tower. The local front elevation faces
        // Queensway. Each shaft is one triangle of the square plan.
        internal sealed class HarbourBank : Form {
            const float H=25.93f,Start=24.23f,Pitch=52.76f,Rise=26.3f;
            const int Joint=0x586575,Alu=0xc8d0d6,Edge=0x909eaa,
                Stone=0x9c9994,StoneBand=0xc9c7c2,Nickel=0xb8c0c1,Black=0x212932,
                Graphite=0x3a464c,Granite=0x555652,Pool=0x507673;
            static readonly Vector3 Y=Vector3.up;
            static readonly int[] Frames={1,3,5,2};
            static readonly Vector3[] Corners={V(-H,0,H),V(H,0,H),V(H,0,-H),V(-H,0,-H)};
            readonly bool close;
            public HarbourBank(Batch body,Vector3 o,float direction,bool near):base(body,o,direction){
                close=near;
            }
            static Vector3 At(Vector3 p,float h){p.y=h;return p;}
            static Vector3 Along(Vector3 p,Vector3 q,float t)=>p+(q-p)*t;
            static Vector3 Perp(Vector3 d)=>Vector3.Cross(d,Y).normalized;
            static float Lip(int bay)=>Start+Pitch*bay;
            void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 normal,int col,int surface=41){
                if(Vector3.Dot(Vector3.Cross(b-a,d-a),normal)>0)Quad(a,b,c,d,col,surface);
                else Quad(d,c,b,a,col,surface);
            }
            void Plate(Vector3 a,Vector3 b,Vector3 c,Vector3 normal,int col,int surface){
                if(Vector3.Dot(Vector3.Cross(b-a,c-a),normal)<0)m.Tri(World(c),World(b),World(a),col,surface);
                else m.Tri(World(a),World(b),World(c),col,surface);
            }
            // Extrude a rectangular cover over the glass, including the folded
            // side returns. Hairline joints terminate before each crossing.
            void Cap(Vector3 a,Vector3 b,Vector3 n,float width,float depth,int col,bool seam=false){
                var t=(b-a).normalized;
                var u=Vector3.Cross(n,t).normalized;
                var d=u*(width*.5f);
                var e=n*depth;
                Panel(a-d+e,b-d+e,b+d+e,a+d+e,n,col);
                if(!close)return;
                Panel(a-d,b-d,b-d+e,a-d+e,-u,Edge);
                Panel(a+d,b+d,b+d+e,a+d+e,u,Edge);
                Panel(a-d,a+d,a+d+e,a-d+e,-t,Edge);
                Panel(b-d,b+d,b+d+e,b-d+e,t,Edge);
                if(!seam)return;
                var g=.022f*u;
                var off=n*(depth+.012f);
                var p=a+t*.37f+off;var q=b-t*.37f+off;
                Panel(p-g,q-g,q+g,p+g,n,Joint);
            }
            void Line(Vector3 a,Vector3 b,Vector3 n,float thickness,int col){
                var d=Vector3.Cross(n,b-a).normalized*(thickness*.5f);
                Panel(a-d,b-d,b+d,a+d,n,col);
            }
            void Pane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 normal,int col,float u0,float v0){
                if(Vector3.Dot(Vector3.Cross(b-a,d-a),normal)<0){var temp=a;a=b;b=temp;temp=c;c=d;d=temp;}
                m.OfficePane(World(a),World(b),World(c),World(d),col,u0,v0+origin.y,39/Pitch);
            }
            public void Build(){
                for(int i=0;i<4;i++){
                    FaceGrid(i);
                    Reveal(i);
                    Roof(i);
                    Base(i);
                }
                Crown();
                Forecourt();
            }
            // One, three, five and two full structural bays respectively
            // on the north, east, south and west faces. The external Xs do
            // not have an exposed horizontal tie between complete bays.
            void FaceGrid(int i){
                var a=Corners[i];var b=Corners[(i+1)%4];
                var t=(b-a).normalized;var n=Perp(t);
                int bays=Frames[i];float top=Lip(bays);
                for(int k=0;k<bays;k++){
                    float lo=Lip(k),hi=Lip(k+1);
                    var p=At(a,lo);var q=At(b,lo);var r=At(b,hi);var s=At(a,hi);
                    int col=(i==0?0x395065:i==1?0x485d71:i==2?0x334958:0x3b5061);
                    Pane(p,q,r,s,n,col,39,Start);
                    if(close && k+1<bays){
                        // The service floor has recessed panels below a
                        // projecting rail. Window joints use filtered coverage.
                        var u=At(a+t*.94f,hi-.3f)+n*.026f;
                        var v=At(b-t*.94f,hi-.3f)+n*.026f;
                        Cap(u,v,n,.088f,.064f,Edge);
                        Line(u-Y*.3f,v-Y*.3f,n,.32f,0x303e49);
                    }
                    // Separate the crossings by the thickness of the folded
                    // cover. The centre splice closes the shadow gap.
                    Cap(p,r,n,1.69f,.26f,Alu,true);
                    Cap(q,s,n,1.69f,.303f,Alu,true);
                    if(close){
                        var o=(p+r)*.5f+n*.313f;
                        Line(o-t*1.09f,o+t*1.09f,n,.047f,Edge);
                        Line(o-Y*1.09f,o+Y*1.09f,n,.047f,Edge);
                    }
                }
                Cap(At(a,top),At(b,top),n,1.77f,.335f,Alu,true);
                Cap(At(a+t*.66f,Start),At(a+t*.66f,top),n,1.78f,.385f,Alu,true);
                Cap(At(b-t*.66f,Start),At(b-t*.66f,top),n,1.78f,.385f,Alu,true);
                // The higher neighbour leaves its concrete corner exposed.
                float upper=Lip(Math.Max(bays,Frames[(i+3)%4]));
                if(upper>top)Cap(At(a,top),At(a,upper),n,1.33f,.28f,Alu,true);
            }
            void Reveal(int i){
                var p=Corners[i];
                int left=Frames[(i+3)%4],right=Frames[i];
                int lo=Math.Min(left,right),hi=Math.Max(left,right);
                var n=Perp(-p);
                if(left<right)n=-n;
                var mid=Vector3.zero;
                int colour=i==0 || i==3?0x4a6177:0x405670;
                for(int j=lo;j<hi;j++){
                    var a=At(p,Lip(j));var b=Y*(Lip(j)+Rise);
                    var c=b+Y*Pitch;var d=a+Y*Pitch;
                    Pane(a,b,c,d,n,colour,28,Start);
                    Cap(a,b,n,1.58f,.277f,Alu,true);
                    Cap(b,d,n,1.57f,.315f,Alu,true);
                    if(j+1==hi)Cap(d,c,n,1.62f,.299f,Alu,true);
                }
                Cap(At(p,Lip(lo)),At(p,Lip(hi)),n,1.53f,.343f,Alu,true);
                Cap(At(mid,Lip(lo)+Rise),At(mid,Lip(hi)+Rise),n,1.47f,.36f,Alu,true);
            }
            void Roof(int i){
                float h=Lip(Frames[i]);
                var a=At(Corners[i],h);var b=At(Corners[(i+1)%4],h);
                var c=Y*(h+Rise);
                var n=Vector3.Cross(c-a,b-a).normalized;
                if(n.y<0)n=-n;
                m.OfficeRoof(World(a),World(b),World(c),i==2?0x556e7a:0x7391a1);
                Cap(a,b,n,.88f,.234f,Alu,true);
                Cap(a,c,n,.93f,.247f,Alu,true);Cap(c,b,n,.93f,.247f,Alu,true);
                if(i!=2 || !close)return;
                var dir=(b-a).normalized;
                for(int j=0;j<6;j++){
                    float t=.315f+j*.0123f;
                    var p=Along((a+b)*.5f,c,t)+n*.144f;
                    Line(p-dir*11.35f,p+dir*11.35f,n,.365f,0x253647);
                }
                for(int j=-4;j<=4;j++){
                    var p=Along((a+b)*.5f,c,.308f)+n*.172f+dir*(j*2.34f);
                    var q=Along((a+b)*.5f,c,.389f)+n*.172f+dir*(j*2.34f);
                    Line(p,q,n,.123f,Nickel);
                }
            }
            void Crown(){
                var link=V(0,315.1f,-8.13f);
                for(int sign=-1;sign<=1;sign+=2){
                    float x=sign*8.13f;
                    var mast=V(x,0,-8.13f);
                    Drum(close?18:7,.46f,.323f,305.67f,355.45f,Nickel,41,x,mast.z);
                    Drum(close?14:6,.323f,.196f,355.45f,366.96f,Alu,41,x,mast.z);
                    Drum(8,.213f,.17f,366.95f,367.4f,0x71221d,0,x,mast.z);
                    m.ObstructionHead(World(V(x,367.175f,mast.z)));
                    Beam(At(mast,322.43f),link,.397f,Alu,41,8);
                    Beam(At(mast,307.41f),link,.45f,Alu,41,8);
                    if(!close)continue;
                    foreach(float z in new[]{306.84f,315.4f,322.46f,342.45f,355.41f})
                        Drum(12,z<324?.56f:.418f,z<324?.56f:.418f,z,z+.41f,Alu,41,x,mast.z);
                    var p=At(mast,308.13f);
                    Beam(p+V(0,0,.64f),p+V(0,14.5f,.64f),.056f,Graphite,41,5);
                    for(int k=0;k<31;k++){
                        var r=p+Y*(k*.46f);
                        Beam(r,r+V(0,0,.83f),.044f,Nickel,41,4);
                    }
                }
                Beam(V(-8.13f,322.43f,-8.13f),V(8.13f,322.43f,-8.13f),.438f,Alu,41,8);
                Beam(link,At(link,322.43f),.165f,Edge,41,6);
            }
            // The podium extends down to the lower street on the north.
            // The banking entrance opens onto the upper terrace opposite.
            void Base(int i){
                var a=Corners[i];var b=Corners[(i+1)%4];
                var t=(b-a).normalized;var n=Perp(t);
                var centre=(a+b)*.5f;
                Vector3 Pt(float x,float h,float r=0)=>centre+t*x+n*r+Y*h;
                void Tile(float left,float right,float lo,float hi,float r,int col,int kind=42){
                    Quad(Pt(left,lo,r),Pt(right,lo,r),Pt(right,hi,r),Pt(left,hi,r),col,kind);
                }
                void EdgeAt(float y,float height,float r,float width,int col){
                    Cap(Pt(-width*.5f,y,r),Pt(width*.5f,y,r),n,height,.26f,col);
                }
                // A continuous shadow wall behind the opening and deep sill.
                Tile(-H,H,-5,Start,-2.62f,0x242e38);
                Tile(-H,H,-5,.21f,0,Granite);
                Tile(-H,H,15.72f,16.87f,0,StoneBand);
                Tile(-H,H,22.86f,Start,.08f,StoneBand);
                EdgeAt(Start,1.49f,.11f,H*2,Alu);
                EdgeAt(16.72f,.66f,.04f,H*2,Nickel);
                for(int j=0;j<7;j++){
                    float x=(j-3)*6.63f;
                    Tile(x-3.32f,x+3.32f,16.87f,23,-.43f,0x2c363f,18);
                    for(int side=-1;side<=1;side+=2){
                        var f=Pt(x+3.06f*side,16.88f);
                        Cap(f,f+Y*6.11f,n,.54f,.184f,StoneBand);
                        if(close){
                            var k=f-t*(side*.27f);
                            Panel(k,k+Y*6.09f,k+Y*6.09f-n*.46f,k-n*.46f,-t*side,Stone);
                        }
                    }
                    if(!close)continue;
                    for(int k=1;k<13;k++){
                        var z=Pt(x+(k-6.5f)*.438f,16.87f,-.36f);
                        Line(z,z+Y*6.01f,n,.064f,Edge);
                    }
                    for(int k=0;k<11;k++){
                        var z=Pt(x-2.88f,17.24f+k*.526f,-.35f);
                        Line(z,z+t*5.76f,n,.061f,Nickel);
                    }
                }
                for(int sign=-1;sign<=1;sign+=2){
                    float x=sign*24.24f;
                    Cap(Pt(x,.21f),Pt(x,Start),n,3.44f,.395f,StoneBand,true);
                    var rim=Pt(sign*22.54f,.19f,.38f);
                    Panel(rim,rim+Y*15.74f,rim+Y*15.74f-n*3.05f,rim-n*3.05f,-sign*t,Stone);
                }
                // Paired granite columns sit in front of a recessed second
                // storey. The southeast face has an open banking portico.
                Tile(-22.61f,22.61f,8.01f,15.93f,-2.33f,0x334858,3);
                float baseY=i==2?6.6f:8.03f;
                if(i!=2){
                    for(int j=0;j<=10;j++){
                        var c=Pt((j-5)*4.284f,8.02f,-1.32f);
                        Cap(c,c+Y*7.95f,n,.67f,.68f,Nickel);
                        if(close){
                            var foot=c+n*.69f;
                            Panel(foot-t*.45f,foot+t*.45f,foot+t*.45f+Y*.42f,foot-t*.45f+Y*.42f,n,StoneBand);
                            var end=foot+Y*7.33f;
                            Line(end-t*.325f,end+t*.325f,n,.15f,0xe4e6e6);
                        }
                    }
                    EdgeAt(8.12f,.58f,-.04f,45.06f,Stone);
                    Panel(Pt(-22.63f,8.27f),Pt(22.63f,8.27f),Pt(22.63f,8.27f,-2.66f),Pt(-22.63f,8.27f,-2.66f),Y,Stone);
                }
                Panel(Pt(-22.52f,15.8f),Pt(-22.52f,15.8f,-2.73f),Pt(22.52f,15.8f,-2.73f),Pt(22.52f,15.8f),-Y,Stone);
                for(int s=-1;s<=1;s+=2){
                    float x=s*14.72f;
                    Tile(x-7.85f,x+7.85f,.21f,baseY,0,Stone);
                    if(close)for(int j=1;j<6;j++){
                        float h=.22f+j*(baseY-.22f)/6;
                        Line(Pt(x-7.84f,h,.017f),Pt(x+7.84f,h,.017f),n,.031f,Granite);
                    }
                }
                if(i==0)NorthDoor();
                else if(i==2)SouthDoor();
                else{
                    Tile(-6.91f,6.91f,.21f,baseY,0,Stone);
                    for(int j=-1;j<=1;j++)
                        Tile(j*4.06f-1.21f,j*4.06f+1.21f,5.3f,6.68f,.044f,Black);
                }
            }
            void NorthDoor(){
                // The bronze barrel vault runs into the entrance, above
                // two inset door banks. The flat panels stop at the arch.
                const float r=6.94f,centre=1.65f;
                Vector3 Arc(float t,float width,float z)=>V(width*Mathf.Cos(t),centre+5.65f*(width/r)*Mathf.Sin(t),z);
                int n=close?44:14;
                for(int j=0;j<n;j++){
                    float f=Mathf.PI*j/n,g=Mathf.PI*(j+1)/n;
                    var a=Arc(f,r,H);var b=Arc(g,r,H);
                    Panel(a,b,At(b,8.08f),At(a,8.08f),Vector3.forward,Stone);
                    var p=Arc(f,r,H+1.1f);var q=Arc(g,r,H+1.1f);
                    var u=Arc(f,r-.46f,H+1.1f);var v=Arc(g,r-.46f,H+1.1f);
                    Panel(p,q,v,u,Vector3.forward,Graphite);
                    var tangent=(p+q)*.5f-V(0,centre,H+1.1f);
                    Panel(a,b,q,p,tangent,Nickel);
                    Panel(u,v,v-Vector3.forward*3.56f,u-Vector3.forward*3.56f,-tangent,Black);
                    var back=V(0,centre,H-2.41f);
                    Plate(back,u-Vector3.forward*3.51f,v-Vector3.forward*3.51f,Vector3.forward,0x343d47,18);
                    if(close){
                        Beam(p,q,.067f,Nickel,41,5);
                        var top=Arc(f,r-.49f,H+.97f);
                        if(j%4==0)Beam(top,top-Vector3.forward*3.35f,.044f,0x9d8865,41,4);
                    }
                }
                Box(13.63f,.31f,.18f,centre,Black,18,0,H-2.43f);
                Box(12.98f,.26f,.43f,3.93f,0x253b45,18,0,H-1.52f);
                for(int j=-3;j<=3;j++){
                    float x=j*2.1f;
                    Box(.13f,.24f,.39f,3.94f,Nickel,41,x,H-1.3f);
                    if(close && j<3){
                        Box(.056f,.09f,1.28f,1.96f,Nickel,41,x+.33f,H-1.12f);
                        Box(.056f,.09f,1.28f,1.96f,Nickel,41,x+1.78f,H-1.12f);
                    }
                }
                Box(13.15f,.27f,3.78f,3.98f,Edge,41,0,H-1.32f);
                for(int s=-1;s<=1;s+=2){
                    Box(.53f,3.64f,.09f,centre,Graphite,42,s*6.73f,H-.69f);
                    Box(.22f,.45f,.29f,3.4f,Alu,41,s*8.85f,H+.24f);
                    var a=V(s*8.85f,3.48f,H+1.16f);
                    for(int j=0;j<4;j++){
                        float f=Mathf.PI*.5f*j;
                        var p=a+V(Mathf.Cos(f),0,Mathf.Sin(f))*1.41f;
                        var q=a+V(-Mathf.Sin(f),0,Mathf.Cos(f))*1.41f;
                        var d=(p+q)*.5f-a;
                        Plate(p,q,a+Y*1.06f,d+Y,0xf1e5c8,5);
                        Plate(p,q,a-Y*.71f,d-Y,Stone,41);
                        if(close){
                            Beam(p,q,.07f,Graphite,41,4);
                            Beam(p,a+Y*1.06f,.059f,Graphite,41,4);
                        }
                    }
                }
                for(int j=0;j<4;j++)Box(19.69f,.54f,-.28f,.5f-j*.13f,StoneBand,42,0,H+1.24f+j*.532f);
                Box(19.68f,3.76f,-.18f,.48f,StoneBand,42,0,H-.86f);
            }
            void SouthDoor(){
                Box(45.03f,1.5f,.15f,6.6f,Stone,42,0,-H+1.22f);
                Box(32.3f,6.12f,4.68f,6.83f,StoneBand,42,0,-H+.14f);
                Box(19.7f,1.85f,6.81f,15.94f,0x2c3a45,18,0,-H+1.62f);
                Box(16.87f,6.77f,10.36f,10.74f,Nickel,41,0,-H-1.36f);
                for(int s=-1;s<=1;s+=2)
                    Drum(close?12:5,.16f,.16f,6.77f,10.46f,Graphite,41,s*7.82f,-H-4.29f);
                if(close){
                    for(int j=-6;j<=6;j++)Box(.094f,.33f,6.89f,15.8f,Alu,41,j*1.58f,-H+.62f);
                    for(int j=-5;j<=5;j++)Box(.078f,6.5f,10.74f,10.86f,Edge,41,j*1.54f,-H-1.43f);
                }
            }
            void Forecourt(){
                // Shallow side courts climb towards the south entrance. The
                // outer strips stay within the plot, outside Garden Road.
                for(int s=-1;s<=1;s+=2){
                    for(int step=0;step<6;step++){
                        float h=.42f+step*1.04f;
                        float z=20.69f-step*8.21f;
                        Box(8.82f,8.25f,-2.48f,h,Stone,42,30.42f*s,z);
                        Box(6.13f,7.74f,h,h+.177f,Pool,18,31.42f*s,z);
                        Box(.59f,8.29f,h,h+.46f,Graphite,41,34.72f*s,z);
                        Box(.54f,8.29f,h,h+.41f,Granite,42,28.63f*s,z);
                        Box(5.87f,.28f,h-.94f,h+.19f,0x749a9c,18,31.53f*s,z+4.08f);
                        if(close){
                            for(int j=0;j<7;j++){
                                float y=h-.88f+(j+1)*.126f;
                                Box(2.48f,1.17f,h-1,y,StoneBand,42,s*27.19f,z+3.53f-j*1.17f);
                            }
                            for(int j=0;j<13;j++){
                                float x=s*(28.83f+j*.45f);
                                Beam(V(x,h+.2f,z+3.76f),V(x,h-.86f,z+4.36f),.057f,0x9eb7b9,18,4);
                            }
                        }
                    }
                    Box(.33f,49.5f,-2,7.63f,Stone,42,35.17f*s,.12f);
                    Box(.43f,49.5f,7.63f,7.8f,StoneBand,41,35.17f*s,.12f);
                }
                Box(69.98f,5.44f,-2.07f,6.65f,Stone,42,0,-26.72f);
                Box(69.93f,5.44f,6.65f,6.76f,Nickel,41,0,-26.72f);
                if(!close)return;
                for(int j=-1;j<=1;j++){
                    float x=28.68f+j*2.38f;
                    Drum(9,.112f,.074f,6.65f,17.4f,Alu,41,x,-26.21f);
                    Ball(x,17.46f,-26.21f,.114f,.17f,Nickel,41,7);
                }
            }
        }
    }
}
