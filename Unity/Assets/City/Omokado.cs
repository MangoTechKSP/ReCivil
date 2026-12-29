using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void Omokado(){
            // Origin at the intersection-facing chamfer of way 139043543.
            var front=origin+V(-21.14744f,0,-11.61988f);
            new OmokadoForm(m,glass,front,far).Draw();
        }
        sealed class OmokadoForm:Form {
            readonly bool far;
            readonly Batch clear;
            const int Lacquer=0x493b37,GlassBlue=0x708e9e,Pearl=0xe9e7df,Cream=0xd5c6af;
            const int Bronze=0x9d7954,SteelGrey=0x646a70,Black=0x232932,Lamp=0xffe4b6;
            const float Pi=Mathf.PI;
            static readonly Vector3 Y=Vector3.up,X=Vector3.right,Z=Vector3.forward;
            public OmokadoForm(Batch b,Batch g,Vector3 p,bool distant):base(b,p,-77.68017f*Mathf.Deg2Rad){
                far=distant;clear=g;
            }
            static Vector3 P(float x,float z)=>V(x,0,z);
            static Vector3 H(Vector3 p,float y){p.y=y;return p;}
            static Vector3 Out(Vector3 a,Vector3 b)=>Vector3.Cross(b-a,Y).normalized;
            void Power(int start,int value){
                for(int i=start;i<m.V.Count;i++)m.SetLamp(i,(byte)value);
            }
            void Face(Vector3 a,Vector3 b,float lo,float hi,int c,int kind=41,int gain=255){
                int start=m.V.Count;Quad(H(a,lo),H(b,lo),H(b,hi),H(a,hi),c,kind);
                if(gain<255)Power(start,gain);
            }
            void Band(Vector3 a,Vector3 b,float y,float top,float depth,int c,int kind=41){
                var p=(a+b)*.5f;
                Box((a-b).magnitude,depth,y,top,c,kind,p.x,p.z,Mathf.Atan2(b.z-a.z,b.x-a.x));
            }
            void LampLine(Vector3 a,Vector3 b,float w,int tint,int gain){
                int start=m.V.Count;Beam(a,b,w,tint,5,3);Power(start,gain);
            }
            void ClearPane(Vector3 a,Vector3 b,Vector3 c,Vector3 d){
                if(!far && clear!=null)clear.Face(World(a),World(b),World(c),World(d),0xa7c1c6,18);
            }
            // Each triangular panel has a real plane normal. Keep the generic glazing
            // shader's rectangular joints outside the cut polygon by using one UV cell.
            void Mirror(Vector3 a,Vector3 b,Vector3 c,int k){
                var n=Vector3.Cross(b-a,c-a).normalized;
                int tone=k%7==0?0x3e4954:k%7==1?0x85969f:k%7==2?0x454853:k%7==3?0xb2babe:
                         k%7==4?0x526878:k%7==5?0x9c9991:0x253344;
                m.FractureTri(World(a),World(b),World(c),tone,18,V(.21f,.29f,255),V(1.86f,.44f,255),V(.87f,2.94f,255),m.Seed);
                // Narrow cut edges and the reflected strips of the interior light troughs.
                // The larger silver surface remains entirely environment reflective.
                if((k%4==0 || k%7==1) && (a.y+b.y+c.y)>5){
                    var lift=n*.018f;
                    float start=.13f+.071f*(k%6);
                    int first=m.V.Count;
                    for(int j=0;j<3;j++){
                        float f=start+.074f*j;
                        var p=Vector3.Lerp(a,b,f);var r=Vector3.Lerp(a,c,f);
                        var q=Vector3.Lerp(a,b,f+.025f);var t=Vector3.Lerp(a,c,f+.025f);
                        Quad(p+lift,q+lift,t+lift,r+lift,k%3==0?0x9dc6da:0xe1b989,5);
                    }
                    Power(first,57+k%4*13);
                }
                if(far)return;
                void Gasket(Vector3 u,Vector3 v,Vector3 w){
                    var strip=Vector3.Cross(n,(v-u).normalized)*.018f;
                    if(Vector3.Dot(strip,w-u)<0)strip=-strip;
                    var off=n*.009f;
                    Quad(u+off,v+off,v+strip+off,u+strip+off,Black,41);
                }
                Gasket(a,b,c);Gasket(b,c,a);Gasket(c,a,b);
                if(k%4==1 && (a.y+b.y+c.y)>15){
                    var p=(a+b+c)/3+n*.035f;
                    var u=(b-a).normalized*.086f;var v=Vector3.Cross(n,u);
                    int s=m.V.Count;Quad(p-u-v,p+u-v,p+u+v,p-u+v,Lamp,5);Power(s,169);
                }
            }
            // Open U-section. The 1.6 m entrance flare contracts above the escalator rails.
            Vector3[] Tube(int ring,float z){
                var section=new Vector3[13];
                float radius=ring==0?6.2f:ring==1?4.91f:3.96f;
                float lo=ring==0?0:Mathf.Max(0,(z-1.1f)*.51f-.39f);
                float hi=ring==0?12.06f:ring==1?10.97f:9.76f+Mathf.Max(z-4,0)*.287f;
                for(int i=0;i<=12;i++){
                    int j=i>8?12-i:i;
                    float x=i<=4?-radius:i>=8?radius:(i-6)*radius*.5f;
                    float y=i<4 || i>8?Mathf.Lerp(lo,hi,j*.25f):hi;
                    float depth=z;
                    if(ring!=0 && ring!=7){
                        int key=i*37+ring*71;
                        x+=.56f*Mathf.Sin(key*.72f);
                        if(i==0 || i==12)x=i==0?-radius:radius;
                        depth+=.61f*Mathf.Cos(key*.91f);
                        if(i>0 && i<12)y+=.59f*Mathf.Sin(key*.41f);
                    }
                    section[i]=V(x,y,depth);
                }
                return section;
            }
            void Entrance(){
                float[] depth={.2f,1.62f,3.42f,5.57f,7.49f,9.9f,12.23f,14.71f};
                var path=Tube(0,depth[0]);
                for(int j=1;j<depth.Length;j++){
                    var next=Tube(j,depth[j]);
                    for(int i=0;i<12;i++){
                        var a=path[i];var b=path[i+1];var c=next[i+1];var d=next[i];
                        int k=(j*12+i)*2;
                        if((i+j)%2==0){Mirror(a,b,c,k);Mirror(a,c,d,k+1);}
                        else{Mirror(a,b,d,k);Mirror(b,c,d,k+1); }
                    }
                    for(int side=0;side<2;side++){
                        var a=path[side*12];var b=next[side*12];
                        Quad(H(a,-.77f),H(b,-.77f),b+Y*.012f,a+Y*.012f,Black,41);
                    }
                    path=next;
                }
                // Return the last ring into the landing to close the soffit.
                Quad(path[4],path[8],V(4.07f,13.29f,18.72f),V(-4.07f,13.29f,18.72f),Lacquer,41);
                // A landing behind the throat, never a wall across its mouth.
                Box(8.6f,5.6f,6.28f,6.74f,0xa29989,42,0,15.9f);
                Face(P(4.1f,18.63f),P(-4.1f,18.63f),6.74f,13.28f,0x514941);
                for(int j=0;j<8;j++){
                    float x=-3.88f+j*.97f;
                    Face(P(x+.86f,18.5f),P(x,18.5f),6.96f,10.3f,j%2==0?0xb8a486:0x8c825f,5,61+j%3*28);
                    Face(P(x+.86f,18.47f),P(x,18.47f),7.9f,9.74f,0x3f4d4f,18);
                }
                for(int j=0;j<6;j++){
                    float y=10.54f+j*.41f;
                    Face(P(3.98f,18.47f),P(-3.98f,18.47f),y,y+.097f,0xc9a980,5,92);
                }
                for(int side=-1;side<=1;side+=2){
                    Box(.53f,.65f,-1.12f,12.49f,Pearl,41,6.455f*side,.476f);
                    Face(P(side*3.96f,14.7f),P(side*4.07f,18.73f),6,13.42f,Lacquer);
                    if(!far)LampLine(V(side*6.24f,.21f,.083f),V(side*6.24f,12.07f,.083f),.022f,Pearl,68);
                }
                Box(13.47f,.68f,12.06f,12.58f,Pearl,41,0,.46f);
                Box(13.56f,1.28f,-1.1f,.081f,0x908b84,42,0,.6f);
                // Three separate flights with opaque treads and dark escalator grooves.
                for(int side=-1;side<=1;side++){
                    bool belt=side!=0;
                    float mid=side*2.42f,r=belt?.672f:1.58f;
                    int steps=belt?33:40;
                    for(int i=0;i<steps;i++){
                        float a=1.12f+12.21f*i/steps,b=1.12f+12.21f*(i+1)/steps;
                        float lo=.08f+6.66f*i/steps,hi=.08f+6.66f*(i+1)/steps;
                        Face(P(mid+r,a),P(mid-r,a),lo,hi,belt?Black:0xb09983,belt?42:5,belt?255:43+i%5);
                        Quad(V(mid-r,hi,a),V(mid-r,hi,b),V(mid+r,hi,b),V(mid+r,hi,a),belt?0x565c62:0xb7ab99,41);
                        if(!far || i%3==0){
                            Face(P(mid+r,a-.008f),P(mid-r,a-.008f),hi-.02f,hi,belt?0xffcf5a:0xc2b6a8,belt?5:41,belt?119:255);
                        }
                    }
                    if(!belt)continue;
                    for(int k=-1;k<=1;k+=2){
                        float x=mid+k*.742f;
                        var a=V(x,.08f,.8f);var b=V(x,6.79f,13.38f);
                        Quad(a-Y*.2f,b-Y*.2f,b+Y*.26f,a+Y*.26f,0x56616a,41);
                        if(far)Quad(a,b,b+Y*.94f,a+Y*.94f,0x506477,18);
                        else{
                            ClearPane(a,b,b+Y*.94f,a+Y*.94f);ClearPane(b,a,a+Y*.94f,b+Y*.94f);
                            for(int t=1;t<9;t++){
                                var q=Vector3.Lerp(a,b,t/9f);Beam(q,q+Y*.98f,.032f,SteelGrey,41,4);
                            }
                        }
                        Beam(a+Y*.96f,b+Y*.96f,.083f,Black,41,5);
                        LampLine(a+Y*.24f,b+Y*.24f,.036f,0x96e8fd,146);
                        LampLine(a+Y*.85f,b+Y*.85f,.02f,Lamp,87);
                        if(!far)for(int i=0;i<8;i++){
                            Vector3 Turn(int j)=>a+Y*.57f+.39f*(Y*Mathf.Cos(j*Pi/8)-Z*Mathf.Sin(j*Pi/8));
                            Beam(Turn(i),Turn(i+1),.079f,Black,41,5);
                        }
                    }
                }
                Title();
            }
            // Fixed white lettering on the outer lintel. Seasonal tenant graphics are excluded.
            void Title(){
                void Draw(int index,params float[] pts){
                    Vector3 At(int i)=>V(-2.98f+.566f*index+pts[i]*.424f,12.64f+pts[i+1]*.388f,.088f);
                    for(int j=2;j<pts.Length;j+=2){
                        var p=At(j-2);var q=At(j);
                        var w=(q-p).normalized;var t=Vector3.Cross(w,Z)*.039f;
                        int s=m.V.Count;
                        Quad(p-t-w*.017f,q-t+w*.017f,q+t+w*.017f,p+t-w*.017f,0xfff5e7,5);Power(s,203);
                    }
                }
                Draw(0,0,1,1,1);Draw(0,.5f,1,.5f,0);
                Draw(1,.23f,0,0,.22f,0,.78f,.23f,1,.77f,1,1,.78f,1,.22f,.77f,0,.23f,0);
                Draw(2,0,0,0,1);Draw(2,1,1,0,.39f);Draw(2,.42f,.63f,1,0);
                Draw(3,0,1,.5f,.45f,1,1);Draw(3,.5f,.45f,.5f,0);
                Draw(4,0,1,0,.25f,.22f,0,.78f,0,1,.25f,1,1);
                Draw(6,0,0,0,1,.84f,1,1,.76f,.82f,.5f,0,.5f);
                Draw(7,0,1,0,0,1,0);
                foreach(int k in new[]{8,10}){Draw(k,0,0,.48f,1,1,0);Draw(k,.23f,.38f,.8f,.38f);}
                Draw(9,0,1,1,1,0,0,1,0);
            }

// Surveyed ground ring in the entrance frame. Q follows Meiji-dori toward the rear.
            static readonly Vector3[] Site={
                P(9.82f,0),P(-9.82f,0),P(-39.85f,29.81f),P(-24.09f,40.43f),
                P(-19.5f,41.08f),P(-9.59f,42.46f),P(-2.9f,46.66f),P(8.25f,30.96f),P(24.68f,15.26f)
            };
            static Vector3 Q(float x,float z)=>P(-9.82f-.71f*x+.705f*z,.705f*x+.71f*z);
            void Deck(Vector3[] loop,Vector3 mid,float y,int c,bool down=false){
                for(int i=0;i<loop.Length;i++){
                    Vector3 a=H(loop[i],y),b=H(loop[(i+1)%loop.Length],y);
                    m.Tri(World(H(mid,y)),World(down?b:a),World(down?a:b),c,41);
                }
            }
            void Rooms(Vector3 a,Vector3 b,float y,float top,int levels,int row,int bay,int gain){
                float span=Mathf.Max(1,Mathf.Round((b-a).magnitude/1.65f));
                int start=m.V.Count;
                m.Face(World(H(a,y)),World(H(b,y)),World(H(b,top)),World(H(a,top)),0x708895,3,span*1.65f,3.9f*levels,row*3.9f,bay*1.65f);
                Power(start,gain);
            }
            void Arcade(Vector3 a,Vector3 b,bool east,int index){
                float w=(b-a).magnitude;
                var d=(b-a)/w;var n=Out(a,b);
                var tint=east?0xd0b595:0x94b1bd;
                Face(a,b,-1.65f,.18f,SteelGrey);
                Face(a,b,.18f,10.35f,Black);
                int count=Mathf.Max(1,Mathf.RoundToInt(w/1.69f));
                for(int k=0;k<count;k++){
                    var l=a+(float)k/count*(b-a);
                    var r=a+(float)(k+1)/count*(b-a);
                    int seed=(index*7+k*13)%41;
                    for(int i=0;i<2;i++){
                        float y=i==0?.22f:4.95f,top=i==0?4.75f:10.22f;
                        var p=l+n*.07f+d*.045f;var q=r+n*.07f-d*.045f;
                        Face(p,q,y,top,i==0?0xe9c799:tint,5,(far?48:110)+seed-i*17);
                        if(far)continue;
                        if((k+i)%4!=0){
                            Face(p+n*.053f,q+n*.053f,y+.23f,y+.58f,0x554538);
                            Face(p+n*.056f,q+n*.056f,y+.58f,top-.5f,tint,18);
                            if(k%3!=0){
                                Face(p+n*.09f,q+n*.09f,y+.63f,y+1.9f,east?0xffdaad:0xadc9da,5,112);
                                Face(p+n*.09f,q+n*.09f,top-1.19f,top-.57f,Lamp,5,116);
                            }
                            Face(p+n*.085f,q+n*.085f,top-.49f,top-.31f,Lamp,5,164);
                        }
                        Band(l+n*.28f-d*.036f,l+n*.28f+d*.036f,y,top,.45f,SteelGrey);
                    }
                }
                ClearPane(H(a+n*.5f,.18f),H(b+n*.5f,.18f),H(b+n*.5f,10.33f),H(a+n*.5f,10.33f));
                for(int j=0;j<3;j++){
                    float y=j==0?.07f:j==1?4.68f:10.02f;
                    Band(a+n*.27f,b+n*.27f,y,y+(j==0?.15f:.32f),.75f,east?Pearl:0x9baeb0);
                    if(j!=0)Face(a+n*.665f,b+n*.665f,y+.06f,y+.146f,east?Lamp:0xcae5f2,5,132);
                }
                Rooms(a,b,10.34f,13.98f,1,2,index*29,209);
                if(!far){
                    int div=Mathf.Max(1,Mathf.CeilToInt(w/3.1f));
                    for(int i=0;i<div;i++){
                        var q=a+(float)i/div*(b-a)+n*.19f;
                        Band(q-.062f*d,q+.062f*d,10.34f,14,.31f,Black);
                    }
                }
                if(east){
                    float width=Mathf.Min(w*.76f,10);
                    var c=(a+b)*.5f;
                    Band(c-d*width*.5f+n*.65f,c+d*width*.5f+n*.65f,4.5f,5.66f,.77f,Pearl);
                    for(int i=0;i<13;i++){
                        var q=c+d*(i-6)*width/14+n*1.05f;
                        Face(q-d*.28f,q+d*.28f,5.38f+.29f*Mathf.Sin(i*4),5.79f,i%2==0?0x6c8c4d:0x42583a,12);
                    }
                }
            }
            void Base(){
                for(int i=1;i<Site.Length;i++){
                    var a=Site[i];var b=Site[(i+1)%Site.Length];
                    if(i==1 || i==8){
                        int div=i==1?3:2;
                        for(int j=0;j<div;j++)Arcade(Vector3.Lerp(a,b,j/(float)div),Vector3.Lerp(a,b,(j+1f)/div),i==8,2*i+j);
                    }else{
                        var n=Out(a,b);var d=(b-a).normalized;
                        if(i==3 || i==4){
                            // The short mapped service spur terminates at this recessed loading door.
                            var v=i==3?b-2.34f*d:a+2.34f*d;
                            Face(i==3?a:v,i==3?v:b,-1.65f,5.28f,Cream,42);
                            Face(a,b,5.28f,14,Cream,42);
                            if(i==3){
                                var q=b+d*2.34f;
                                var recess=P(.17f,-4.24f);
                                Face(v,v+recess,-1.65f,5.28f,SteelGrey);
                                Face(v+recess,q+recess,-1.65f,5.28f,Black);
                                Face(q+recess,q,-1.65f,5.28f,SteelGrey);
                                Quad(H(v,5.28f),H(v+recess,5.28f),H(q+recess,5.28f),H(q,5.28f),SteelGrey,42);
                                Face(v+n*.09f,q+n*.09f,5.33f,5.52f,Lamp,5,98);
                                if(!far)for(int j=0;j<19;j++)
                                    Face(v+recess+n*.09f,q+recess+n*.09f,.18f+j*.25f,.26f+j*.25f,SteelGrey);
                            }
                        }else{
                            Face(a,b,-1.65f,14,Cream,42);
                            Rooms(a+n*.08f+d*.65f,b+n*.08f-d*.65f,4.8f,13.48f,2,1,7*i,156);
                        }
                    }
                }
                // Shopfronts fold away from the chamfer, revealing the entire mirrored mouth.
                var l=P(-5.48f,1.85f);var r=P(5.48f,1.85f);
                Arcade(Site[0],r,true,23);Arcade(l,Site[1],false,25);
                Face(r,P(5.48f,.28f),-1,10.3f,Cream);
                Face(P(-5.48f,.28f),l,-1,10.3f,SteelGrey);
                Face(r,l,10.28f,14,0x475661,18);
                Face(P(4.65f,.82f),P(-4.65f,.82f),10.24f,10.94f,Black);
                for(int i=0;i<7;i++){
                    float x=-5.36f+1.53f*i;
                    Face(P(x+1.43f,1.73f),P(x,1.73f),10.72f,13.6f,i%3==1?0xa5bfc1:0xc8bda5,5,82+i%3*35);
                    if(!far)Face(P(x+1.43f,1.69f),P(x,1.69f),11.12f,13.04f,0x5c7076,18);
                }
                Deck(Site,P(-6.8f,23.1f),14,Bronze,true);
                for(int z=0;z<3;z++)for(int i=-4;i<=4;i++){
                    int s=m.V.Count;
                    Drum(6,.107f,.11f,13.86f,13.98f,Lamp,5,i*1.87f,.31f+z*.624f);Power(s,158);
                }
            }
            // Pressed-metal scales sit on a continuous weathered backing. Their four faces
            // share a raised tip so the sheen moves over real relief during an approach.
            void Scales(Vector3 a,Vector3 b,float y,float top,bool relief){
                var width=(b-a).magnitude;var d=(b-a)/width;var n=Out(a,b);
                Face(a,b,y,top,far?0x776860:0x655953,41);
                if(!relief || far)return;
                int nx=Mathf.Max(1,Mathf.RoundToInt(width/.649f));
                int ny=Mathf.Max(1,Mathf.RoundToInt((top-y)/.405f));
                float w=width/nx,h=(top-y)/ny;
                for(int v=0;v<ny;v++)for(int u=0;u<nx;u++){
                    float start=u*w,lo=y+v*h;
                    var p=H(a+d*start+n*.009f,lo);
                    var tip=p+d*w*(v%2==0?.35f:.65f)+Y*h*.54f+n*.053f;
                    var q=p+d*w;var r=q+Y*h;var s=p+Y*h;
                    int k=(u*17+v*31)%19;
                    int c=k==0?0x6b6059:k==1?0x8f8181:0x786a67;
                    void Fold(Vector3 e,Vector3 f)=>m.Tri(World(e),World(f),World(tip),c,41);
                    Fold(p,q);Fold(q,r);Fold(r,s);Fold(s,p);
                }
            }
            void Cut(Vector3 a,Vector3 b,float y,float top,float inset,int k){
                var n=Out(a,b);var d=(b-a).normalized;
                var x=a-n*inset;var z=b-n*inset;
                Face(a,x,y,top,0x756359);Face(z,b,y,top,0x756359);
                Quad(H(a,y),H(b,y),H(z,y+.65f),H(x,y+.65f),0xb69d83,41);
                Face(x,z,y,top,Lacquer);
                float sill=y+.71f;
                Rooms(x+n*.12f,z+n*.12f,sill,top-.76f,1,k+3,17*k,186);
                Band(a-n*.46f,b-n*.46f,sill-.32f,sill,.86f,Cream);
                if(far)Face(a-n*.35f,b-n*.35f,sill,sill+1.08f,GlassBlue,18);
                else ClearPane(H(a-n*.35f,sill),H(b-n*.35f,sill),H(b-n*.35f,sill+1.08f),H(a-n*.35f,sill+1.08f));
                Band(a-n*.35f,b-n*.35f,sill+1.07f,sill+1.15f,.081f,Black);
                Face(a-n*.025f,b-n*.025f,sill-.17f,sill-.035f,Lamp,5,177);
                int count=Mathf.Max(2,Mathf.RoundToInt((b-a).magnitude/1.4f));
                for(int j=0;j<count;j++){
                    var q=a+(j+.5f)/count*(b-a)-n*.71f;
                    if(!far){
                        Beam(H(q+n*.36f,sill),H(q+n*.36f,sill+1.07f),.028f,SteelGrey,41,4);
                        LampLine(H(q-n*(inset-.94f),sill),H(q-n*(inset-.94f),top-.83f),.041f,Lamp,73);
                    }
                    if(j%3==1 || j%4==2)Tree(q-n*.66f,sill,2.24f+(j%3)*.72f,j+k);
                    var u=q-n*(inset-1.05f);
                    Face(u-d*.47f,u+d*.47f,sill+.2f,sill+2.83f,0xf4c383,5,99+j%3*28);
                    if(!far){
                        for(int step=0;step<3;step++){
                            var v=q-n*.28f+d*(step*.25f-.34f);
                            int s=m.V.Count;
                            Drum(5,.061f,.048f,sill+1.25f+step*.22f,sill+1.36f+step*.22f,Lamp,5,v.x,v.z);
                            Power(s,175);
                        }
                    }
                }
            }
            void Crown(){
                // Open the front and both street returns, with a taller restaurant at the back.
                const float roof=25.32f,ledge=18.43f;
                for(int i=0;i<Site.Length;i++){
                    var a=Site[i];var b=Site[(i+1)%Site.Length];
                    if(i==0 || i==1 || i==8){
                        Scales(a,b,14,ledge,true);
                        int bays=i==1?2:1;
                        for(int j=0;j<bays;j++){
                            float t0=i==1?(j==0?0:.459f):0,t1=i==1?(j==0?.459f:1):1;
                            var l=Vector3.Lerp(a,b,t0);var r=Vector3.Lerp(a,b,t1);
                            var start=Vector3.Lerp(l,r,.247f);var end=Vector3.Lerp(l,r,.747f);
                            float high=i==1 && j==1?31.7f:roof;
                            Scales(l,start,ledge,high,true);Scales(end,r,ledge,high,true);
                            if(high>roof)Scales(start,end,ledge,22.4f,true);
                            Cut(start,end,high>roof?22.4f:ledge,high,2.94f,i+j);
                            var n=Out(l,r);
                            Quad(H(l,high),H(start,high),H(start-n*3.44f,high),H(l-n*3.44f,high),0x8a7971,41);
                            Quad(H(end,high),H(r,high),H(r-n*3.44f,high),H(end-n*3.44f,high),0x8a7971,41);
                            Face(l-n*3.43f,start-n*3.43f,24.82f,high,Lacquer);
                            Face(end-n*3.43f,r-n*3.43f,24.82f,high,Lacquer);
                        }
                    }else{
                        Face(a,b,14,roof,0x776963,42);
                        var n=Out(a,b);var d=(b-a).normalized;
                        Rooms(a+d*.89f+n*.046f,b-d*.89f+n*.046f,15.22f,23.95f,2,3,7*i,143);
                    }
                }
                Deck(Site,P(-6.8f,23.1f),24.79f,0xac9781);
                var rear=new[]{Q(19.43f,3.14f),Q(41.22f,3.14f),Q(38.58f,18.56f),Q(35.79f,22.21f),
                    Q(29.63f,30.18f),Q(27.88f,37.64f),Q(19.43f,36.21f)};
                for(int j=0;j<rear.Length;j++){
                    var a=rear[j];var b=rear[(j+1)%rear.Length];var n=Out(a,b);
                    Face(a,b,24.76f,32.94f,0x5b514d,42);
                    if(j==6 || j==0)Rooms(a+n*.068f,b+n*.068f,25.05f,30.33f,1,6,j*8,191);
                    if(!far && j!=6)for(int l=0;l<23;l++)Face(a+n*.147f,b+n*.147f,25.2f+l*.31f,25.26f+l*.31f,0x302d2c);
                }
                Deck(rear,Q(28,18),32.94f,SteelGrey);
                for(int k=0;k<3;k++){
                    var q=Q(27,10+6*k);
                    Box(8.21f,4.89f,32.9f,34,0x605a57,42,q.x,q.z,2.36f);
                    for(int j=-1;j<=1;j++){
                        var v=q+Rotate(P(j*2.38f,0),2.36f);
                        Drum(far?5:10,1,1,34,34.21f,0x384044,41,v.x,v.z);
                    }
                }
            }

void Tree(Vector3 p,float y,float h,int k){
                var root=H(p,y);var crown=root+Y*(.64f*h)+P(.12f*Mathf.Cos(k),.21f*Mathf.Sin(k));
                Beam(root,crown,.024f*h,0x65513d,17,far?3:5);
                int clusters=far?3:9;
                for(int j=0;j<clusters;j++){
                    float t=k+j*2.4f;
                    float size=h*(far?.341f:.264f+.056f*Mathf.Sin(k+j));
                    var q=crown+Polar(j==0?0:.231f*h,j==0?h*.167f:h*.171f*Mathf.Cos(t),t);
                    if(!far)Beam(root+Y*h*.29f,q,.013f*h,0x57483b,17,3);
                    int c=(j+k)%3==0?0x72963c:(j+k)%3==1?0x537936:0x8ca844;
                    int n=far?4:6;
                    var rim=Ring(n,size,q.y,t,.92f,q.x,q.z);
                    for(int i=0;i<n;i++){
                        var a=rim[i];var b=rim[(i+1)%n];
                        m.Tri(World(a),World(b),World(q+Y*size*.91f),c,12);
                        m.Tri(World(b),World(a),World(q-Y*size*.78f),0x365634,12);
                    }
                }
            }
            void Forest(){
                var o=Q(11.7f,16.9f);
                // Polygonal seat risers surround the central hexagonal light well.
                for(int j=0;j<5;j++){
                    int n=far?14:30;
                    for(int i=0;i<n;i++){
                        float angle=.92f+i*4.3f/n,step=4.3f/n;
                        float r=7.22f+j*.73f,top=25.05f+j*.225f;
                        var a=o+Polar(r,0,angle);
                        var b=o+Polar(r,0,angle+step);
                        var c=o+Polar(r+.75f,0,angle+step);var d=o+Polar(r+.75f,0,angle);
                        Face(a,b,24.76f,top,0x8b7864,42);
                        Quad(H(a,top),H(b,top),H(c,top),H(d,top),0xcab39a,42);
                        if(j==4)Face(c,d,24.78f,top,0x7e705d,42);
                    }
                }
                int id=0;
                foreach(var q in new[]{Q(-8,13),Q(-7,18),Q(-9,25),Q(-8,30),Q(-4,11),Q(-1,6),
                    Q(4,6),Q(9,5),Q(-3,29),Q(0,29.4f),Q(4,30.7f),Q(8,31),Q(12,31.5f),Q(-8.8f,22),Q(2,7),Q(6.6f,4.6f),Q(14,7),Q(15,10),Q(3,12),Q(1,18),Q(1,23),Q(6,26),Q(12,28),Q(15,31)}){
                    int k=id++;float h=4.46f+.86f*(k%4);
                    Drum(6,2.16f,2.16f,24.77f,25.47f,0x93816c,42,q.x,q.z);
                    Drum(6,1.96f,1.96f,25.42f,25.57f,0x607b35,12,q.x,q.z);
                    Tree(q,25.53f,h,k);
                    if(!far){
                        int first=m.V.Count;
                        Drum(6,.2f,.156f,25.55f,25.67f,Lamp,5,q.x+.63f,q.z);Power(first,142);
                        for(int j=0;j<3;j++){
                            var p=q+Polar(1.48f,0,k+2*j);
                            Drum(6,.53f,.31f,25.55f,26.15f,0x567637,12,p.x,p.z);
                        }
                    }
                }
                Drum(6,4.38f,4.38f,24.78f,25.47f,0x806957,42,o.x,o.z);
                Drum(6,4.52f,4.52f,25.47f,25.62f,Cream,42,o.x,o.z);
                int start=m.V.Count;
                Drum(6,3.6f,3.55f,25.62f,25.68f,0xa1cedd,5,o.x,o.z);Power(start,63);
                for(int j=0;j<6;j++){
                    var a=o+Polar(3.58f,25.73f,j*Pi/3);
                    var b=o+Polar(3.58f,25.73f,(j+1)*Pi/3);
                    var t=H(o,26.74f);
                    if(!far && clear!=null)clear.Tri(World(b),World(a),World(t),GlassBlue,18);
                    else{
                        int k=m.V.Count;m.Tri(World(b),World(a),World(t),0x89abb6,5);Power(k,62);
                    }
                    Beam(a,b,.116f,Black,41,4);Beam(a,t,.073f,SteelGrey,41,4);
                    if(!far){
                        Beam((a+t)*.5f,(b+t)*.5f,.057f,SteelGrey,41,4);
                        LampLine(H(o+Polar(4.45f,0,j*Pi/3),25.38f),H(o+Polar(4.45f,0,(j+1)*Pi/3),25.38f),.04f,Lamp,127);
                    }
                }
            }
            public void Draw(){
                Base();
                factor=.816f;Entrance();factor=1;
                Crown();Forest();
            }
        }
    }
}
