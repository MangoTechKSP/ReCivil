using System;
using UnityEngine;

namespace ReCivil
{
    // Cape Town International, South Africa. Plan coordinates run along the
    // terminal facade. All public floor and coverage tests use east and north.
    // Survey data © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalFACT : Form
    {
        public const double Lat=-33.9688388, Lon=18.5971191;
        const float Tau=6.28318530718f, Axis=14.8f*Tau/360f;
        const int Cream=0xe6e3de,Alloy=0xc7cbcd,Stone=0xbab8af,GlassBlue=0x326560;
        const int Roof=0x9ca0a3,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x386266,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xf1cd62;
        const int Edge=0xe6e8e6,Coal=0x384146,Shade=0x28383d,Sand=0xb3a896;
        const int Emerald=0x407572,Mint=0x608e8b,Blue=0x446976,Solar=0x8396a1;
        const int Spandrel=0x7e8584,Cap=0xd3d4d2,Basalt=0x606464,Red=0xb13c30;
        // The KMH site sections use 44.405 m and 54.005 m at the ground
        // and second floors. The lower arrivals podium is a separate mass.
        const float Ramp=9.6f, Podium=8.04f;
        readonly bool near;
        readonly float cr,sr;
        TerminalFACT(Batch target,Vector3 position,float radians,bool detail) : base(target,position,radians+Axis) {
            near=detail;cr=Mathf.Cos(yaw);sr=Mathf.Sin(yaw);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalFACT(target,origin,radians,detail);
            form.Shells();
            form.Hall();
            form.DropOff();
            form.Concourses();
            form.Boarding();
            form.Apron();
            form.Plaza();
        }
        static float Clamp(float x,float lo,float hi) {return x<lo?lo:x>hi?hi:x;}
        static float T(float x,float a,float b) {return Clamp((x-a)/(b-a),0,1);}
        static float S(float x,float a,float b) {float t=T(x,a,b);return t*t*(3-2*t);}
        static float Sq(float x) {return x*x;}
        static Vector3 P(float x,float z) {return V(x,0,z);}
        static Vector3 Y(Vector3 a,float h) {a.y=h;return a;}
        static Vector3 Up(Vector3 a,float h) {a.y+=h;return a;}
        static Vector3 Between(Vector3 a,Vector3 b,float t) {return a+(b-a)*t;}
        static Vector3 Normal(Vector3 v) {return P(-v.z,v.x).normalized;}
        static Vector3 Flat(Vector3 v) {return P(v.x,v.z);}
        static float Cross(Vector3 a,Vector3 b) {return a.z*b.x-a.x*b.z;}
        Vector3 At(Vector3 p) {return origin+V(cr*p.x-sr*p.z,p.y,sr*p.x+cr*p.z);}
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int rgb,int style=42) {
            m.Face(At(a),At(b),At(c),At(d),rgb,style);
        }
        void Wall(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 outwards,int rgb,int style=42) {
            if(Vector3.Dot(Vector3.Cross(b-a,d-a),outwards)>=0)Face(a,b,c,d,rgb,style);
            else Face(a,d,c,b,rgb,style);
        }
        void Top(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int rgb,int style=42) {
            if(Cross(b-a,d-a)>0)Face(a,b,c,d,rgb,style);
            else Face(a,d,c,b,rgb,style);
        }
        void Tri(Vector3 a,Vector3 b,Vector3 c,int rgb,int style=42) {
            if(Cross(b-a,c-a)>0)m.Tri(At(a),At(b),At(c),rgb,style);
            else m.Tri(At(a),At(c),At(b),rgb,style);
        }
        void Ribbon(Vector3 a,Vector3 b,float width,int rgb,int style=41) {
            Vector3 n=Normal(b-a)*(width*.5f);
            Top(a-n,b-n,b+n,a+n,rgb,style);
        }
        void Tube(Vector3 a,Vector3 b,float r,int rgb,int sides=4) {
            Beam(a,b,r,rgb,41,sides);
        }

        static Vector3 Point(int i) {return P(Plan[i*2],Plan[i*2+1]);}
        public static RoadFloor GroundFloor(Vector2 origin){return Floor(origin,0,0);}
        public static RoadFloor BridgeFloor(Vector2 origin){return Floor(origin,20,20);}
        static RoadFloor Floor(Vector2 origin,int first,int last) {
            int i=0;while(Partitions[i]<first)i+=6;
            int j=i;while(j<Partitions.Length&&Partitions[j]<=last)j+=6;
            int start=Partitions[i+1],end=j<Partitions.Length?Partitions[j+1]:Plan.Length/2;
            var polygon=new Vector2[end-start];
            for(int q=0;q<polygon.Length;q++){var p=Rotate(Point(start+q),Axis);polygon[q]=new Vector2(p.x,p.z);}
            int[] roof=new int[Partitions[j-1]-Partitions[i+4]];
            for(int q=0;q<roof.Length;q++)roof[q]=Index[Partitions[i+4]+q]-start;
            return new RoadFloor(origin,polygon,roof,RoadFloor.Levels.First);
        }
        public static bool Covers(float east,float north) {
            var p=Rotate(P(east,north),-Axis);east=p.x;north=p.z;
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                if(Partitions[shape]>1)break;
                int first=Partitions[shape+1];bool hit=false;
                for(int ring=Partitions[shape+2];ring<Partitions[shape+3];ring++) {
                    int end=Ends[ring];Vector3 a=Point(end-1);
                    for(int i=first;i<end;i++) {
                        Vector3 b=Point(i);
                        if((a.z>north)!=(b.z>north) && east<(north-a.z)*(b.x-a.x)/(b.z-a.z)+a.x)hit=!hit;
                        a=b;
                    }
                    first=end;
                }
                if(hit)return true;
            }
            return false;
        }
        void Band(Vector3 a,Vector3 b,Vector3 n,float lo,float hi,int rgb,int style=42,float offset=0) {
            a+=n*offset;b+=n*offset;
            Wall(Y(a,lo),Y(b,lo),Y(b,hi),Y(a,hi),n,rgb,style);
        }
        void Deck(Vector3 a,Vector3 b,float width,float depth,int tint,int style=43) {
            var n=Normal(b-a)*(width*.5f);var d=Vector3.up*depth;
            Top(a+n,a-n,b-n,b+n,tint,style);
            Wall(a+n-d,a-n-d,b-n-d,b+n-d,-Vector3.up,0x7e8282,43);
            for(int s=-1;s<=1;s+=2)Wall(a+n*s,b+n*s,b+n*s-d,a+n*s-d,n*s,0xb6b7b1,43);
        }
        void Equipment(float x,float z,float y) {
            Box(7.5f,5.3f,y-.075f,y+1.62f,0x888e90,40,x,z);
            Box(7.78f,5.58f,y+1.62f,y+1.89f,Alloy,41,x,z);
            if(!near)return;
            for(int s=-1;s<=1;s+=2)Drum(8,1.46f,1.29f,y+1.89f,y+2.11f,0x616763,40,x+1.82f*s,z);
        }
        void Strap(Vector3 a,Vector3 b,Vector3 n,float w,int color) {
            var t=Vector3.Cross(n,b-a).normalized*(w*.5f);
            Wall(a-t,a+t,b+t,b-t,n,color,41);
        }
        void Screen(Vector3 a,Vector3 b,Vector3 n,float lo,float hi,int tint,float bay,float step) {
            Band(a,b,n,lo,hi,tint,18);
            if(!near)return;
            float span=(b-a).magnitude;var a1=(b-a)/span;
            int count=Math.Max(1,(int)Math.Round(span/bay));
            for(int i=1;i<count;i++) {
                var p=Between(a,b,(float)i/count);var w=a1*(i%5==0?.115f:.045f);
                Band(p-w,p+w,n,lo,hi,i%5==0?Silver:0x83959b,41,.084f);
            }
            for(float h=lo+step;h<hi-.12f;h+=step)Band(a,b,n,h-.058f,h+.058f,0x899ba1,41,.058f);
        }
        void Rim(Vector3 a,Vector3 b,Vector3 n,float depth,int color) {
            Wall(a,b,Up(b,-depth),Up(a,-depth),n,color,41);
        }

        void Facet(Vector3 a,Vector3 b,Vector3 c,Vector3 n,int tint,int style=41) {
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),n)>0)m.Tri(At(a),At(b),At(c),tint,style);
            else m.Tri(At(a),At(c),At(b),tint,style);
        }
        void Skin(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float depth,int tint,int inside,int style=41) {
            Top(a,b,c,d,tint,style);
            Wall(Up(a,-depth),Up(b,-depth),Up(c,-depth),Up(d,-depth),-Vector3.up,inside,style);
        }

        // The OSM outline includes the upper drop-off canopy, an open bay below
        // International and the domestic concourse above the baggage road.
        // Only section 0 lies on the ground throughout its plan.
        void Shells() {
            for(int i=0;i<Partitions.Length;i+=6) {
                int k=Partitions[i],first=Partitions[i+1];var anchor=Point(first);
                if(k==20 || (k==1 && anchor.z> -135 && anchor.z<60 && anchor.x<0))continue;
                if(k==1)k=anchor.z>0?10:9;
                float height=k==0?Podium:k==2?16.85f:k==3?16.57f:k==4?16.26f:
                    k==5?20.45f:k==6?14.93f:k==7?12.72f:k==8?13.68f:k==9?15.53f:k==10?12.72f:-.014f;
                float floor=k>=5&&k<=8?Podium:k==9?5.32f:k==10?5.57f:-.58f;
                int tint=k==19?0xbab8b1:k==2||k==3?0xc3c6c5:k==4?0xc9cbca:0xabb1b1;
                for(int j=Partitions[i+4];j<Partitions[i+5];j+=3) {
                    var a=Point(Index[j]);var b=Point(Index[j+1]);var c=Point(Index[j+2]);
                    Tri(Y(a,height),Y(b,height),Y(c,height),tint,k==19?43:40);
                    if(k==9||k==10)Facet(Y(a,floor),Y(b,floor),Y(c,floor),-Vector3.up,0x878b89,43);
                }
                if(k==19)continue;
                for(int r=Partitions[i+2];r<Partitions[i+3];r++) {
                    int end=Ends[r];var a=Point(end-1);
                    for(int j=first;j<end;j++) {
                        var b=Point(j);var n=-Normal(b-a);
                        if((b-a).sqrMagnitude>.0015f)Facade(k,a,b,n,floor,height);
                        a=b;
                    }
                    first=end;
                }
            }
            if(!near)return;
            for(int i=0;i<StandPaint.Length;i+=4) {
                var a=P(StandPaint[i],StandPaint[i+1]);var b=P(StandPaint[i+2],StandPaint[i+3]);
                if(a.x>b.x){var tmp=a;a=b;b=tmp;}
                b=Between(a,b,(141.4f-a.x)/(b.x-a.x));
                Ribbon(Y(a,.018f),Y(b,.018f),.197f,0xf1bd37,42);
                for(int j=0;j<4;j++) {
                    var p=Y(a,.033f)+V(7+j*3.07f,0,0);
                    Ribbon(p,p+P(0,j%2==0?2.18f:-2.18f),.185f,Yellow,42);
                }
            }
            for(int z=-338;z<290;z+=12) {
                float edge=z< -111?47.25f:33.37f;
                Ribbon(V(edge,.004f,z),V(145.5f,.004f,z),.036f,0x777773,43);
            }
        }
        void Facade(int k,Vector3 a,Vector3 b,Vector3 n,float lo,float top) {
            float span=(a-b).magnitude;var axis=(b-a)/span;
            var p=Between(a,b,.5f);bool air=n.x>.82f;
            if(k==2||k==3||k==4) {Garage(k,a,b,n,lo,top);return;}
            if(k==0) {
                bool front=p.x < -53.88f && p.z> -130.1f&&p.z<42.35f;
                if(front) {
                    Band(a,b,n,lo,.12f,0x9d9388,34);
                    Screen(a,b,n,.12f,top-.8f,0x405b62,2.27f,2.5f);
                    Band(a,b,n,top-.8f,top,Coal,40);return;
                }
                bool old=p.z< -168;
                Band(a,b,n,lo,.61f,Stone,43);
                if(old) {
                    Band(a,b,n,.61f,4.98f,0xb6b2a3,35);
                    Screen(a,b,n,4.98f,6.84f,Blue,2.79f,1.47f);
                    Band(a,b,n,6.84f,top,0x9c9b94,40);
                } else {
                    Band(a,b,n,.61f,4.54f,air?0x536368:0xa6aaaa,air?18:43);
                    Screen(a,b,n,4.54f,7.52f,air?Emerald:Blue,2.39f,1.85f);
                    Band(a,b,n,7.52f,top,Silver,41);
                }
                if(!near||span<4.8f)return;
                int count=Math.Max(1,(int)Math.Round(span/7.42f));
                for(int i=0;i<count;i++) {
                    var q=Between(a,b,(i+.35f)/count)+n*.143f;
                    if(i%3==2 || old&&i%2==0) {
                        Band(q-axis*1.93f,q+axis*1.93f,n,.07f,4.1f,0x545b5b,40);
                        for(int h=1;h<8;h++)
                            Band(q-axis*1.91f,q+axis*1.91f,n,.5f*h,.5f*h+.035f,0x7c817d,41,.038f);
                    } else Band(q-axis*1.76f,q+axis*1.76f,n,.74f,3.81f,0x28393b,18);
                    var u=Between(a,b,(float)i/count)+n*.15f;
                    Tube(Y(u,-.17f),Y(u,top),.271f,0xc1c3bd,5);
                }
                return;
            }
            if(k==5) {
                if(n.x<-.8f) {
                    Screen(a,b,n,lo,top,0x42616a,2.12f,2.5f);
                    return;
                }
                if(!air) {
                    Band(a,b,n,lo,top,0xd8dddb,40);
                    if(near&&span>12)for(int i=0;i<3;i++){
                        var c=Between(a,b,.15f+.045f*i);
                        Band(c-axis*.59f,c+axis*.59f,n,17.1f,18.92f,0x3e5359,18,.088f);
                    }
                    return;
                }
                Band(a,b,n,lo,top,Emerald,18);
                return;
            }
            if(k==7) {
                Band(a,b,n,lo,lo+.82f,Alloy,41);
                Screen(a,b,n,lo+.82f,top-.69f,0x2e5553,2.82f,1.43f);
                Band(a,b,n,top-.69f,top,0xc5c8c5,41);return;
            }
            if(k==9) {
                // A raised domestic pier with a deep metal edge and two
                // continuous levels of windows in the exposed airside face.
                Band(a,b,n,lo,lo+1.18f,Spandrel,40);
                Screen(a,b,n,lo+1.18f,top-2.19f,0x335d61,2.02f,1.62f);
                Band(a,b,n,9.31f,9.92f,Alloy,41,.128f);
                Band(a,b,n,top-2.19f,top,0x8d9599,40);
                if(near&&span>4.5f) {
                    int count=Math.Max(1,(int)Math.Round(span/6.57f));
                    for(int j=0;j<count;j++) {
                        var q=Between(a,b,(j+.5f)/count)+n*.159f;
                        Band(q-axis*.17f,q+axis*.17f,n,lo+.55f,top-.55f,Silver,41);
                    }
                }
                return;
            }
            Screen(a,b,n,lo,top-1.12f,k==10?0x4b7075:Emerald,2.13f,1.71f);
            Band(a,b,n,top-1.12f,top,0xaab1b4,40);
            if(k==6||k==8)Band(a,b,n,lo+1.77f,lo+2.02f,0xd9dcdb,41,.147f);
        }


        // Isolated solid strokes keep the fascia readable in unlit clay as well as day colours.
        static string Strokes(char glyph) {
            switch(glyph) {
                case 'C':return "5606 0600 0050";
                case 'O':return "0516 1646 4655 5551 5140 4010 1001 0105";
                case 'P':return "0006 0646 4655 5554 5443 4303";
                case 'T':return "0656 2026";
                case 'E':return "0656 0006 0050 0343";
                case 'R':return "0006 0646 4655 5554 5443 4303 2350";
                case 'M':return "0006 0623 2356 5650";
                case 'I':return "2026 0646 0040";
                case 'N':return "0006 0650 5056";
                case 'A':return "0004 0426 2636 3654 5450 0252";
                case 'L':return "0600 0050";
                case '1':return "0536 3630 1050";
                case '2':return "0516 1646 4655 5554 5401 0100 0050";
                case '3':return "0656 5650 5000 1353";
                case '0':return "0516 1646 4655 5551 5140 4010 1001 0105";
                case '4':return "0603 0353 4046";
                case '5':return "5606 0603 0353 5350 5000";
                case '6':return "5606 0600 0050 5053 5303";
                case '7':return "0656 5610";
                case '8':return "0656 0600 0050 5056 0353";
                case '9':return "0656 0603 0353 5650 5000";
                case 'W':return "0600 0023 2350 5056";
                default:return "";
            }
        }
        void Nameplate(Vector3 center,Vector3 normal,float span,string text,int tint) {
            if(!near)return;
            var right=Vector3.Cross(normal,Vector3.up).normalized;
            float step=span/6;
            for(int i=0;i<text.Length;i++) {
                var foot=center+right*((i-(text.Length-1)*.5f)*7.1f-2.5f)*step;
                string glyph=Strokes(text[i]);
                for(int j=0;j<glyph.Length;j+=5) {
                    var u=foot+(right*(glyph[j]-'0')+Vector3.up*(glyph[j+1]-'0'))*step;
                    var v=foot+(right*(glyph[j+2]-'0')+Vector3.up*(glyph[j+3]-'0'))*step;
                    Tube(u,v,step*.494f,tint,5);
                }
            }
        }
        void Doors(Vector3 center,Vector3 outwards,float h,int index,float setout=1.07f) {
            if(!near)return;
            var dir=Normal(outwards);var p=Y(center+outwards*.27f,h);
            var a=p-dir*3.42f;var b=p+dir*3.42f;
            Wall(a,b,Up(b,4.71f),Up(a,4.71f),outwards,0x1e3642,18);
            for(int j=-2;j<=2;j++) {
                var r=p+dir*(1.68f*j)+outwards*.104f;
                Tube(r,Up(r,3.51f),.094f,Alloy);
            }
            var s=Up(a+outwards*.14f,3.42f);var t=Up(b+outwards*.14f,3.42f);
            Wall(s,t,Up(t,1.16f),Up(s,1.16f),outwards,0x203d56);
            for(int j=0;j<5;j++){
                var r=Up(s+dir*(1.3f+j*.76f)+outwards*.07f,.54f);
                Strap(r,r+dir*(j==2?.29f:.55f),outwards,.142f,j==0?Yellow:Cream);
            }
            var stem=p+dir*2.77f+outwards*.21f;
            Nameplate(Up(stem,3.63f),outwards,.72f,(index+1).ToString(),Yellow);
            for(int j=-1;j<=1;j+=2) {
                var q=p+dir*(4.06f*j)+outwards*setout;
                Tube(q,Up(q,1.14f),.118f,0xbfc5c4,6);
                Tube(Up(q,.81f),Up(q,.97f),.13f,0xdb8134,6);
            }
        }

        // The vault retreats towards the two end gables. At midspan it
        // projects across the second roof in a broad triangular nose.
        const float Middle=-42.6f, Radius=81.4f;
        static float Crown(float x){return 28.36f-.00159f*Sq(x+17.1f);}
        static float West(float v){return -92.25f+34.6f*(float)Math.Sqrt(v*v+.012f);}
        static Vector3 Vault(float u,float v) {
            float x=West(v)+(33.2f-West(v))*u;
            return V(x,Crown(x),Middle+Radius*v);
        }
        void Hall() {
            int nx=near?28:11,nz=near?44:12;
            var north=P(0,1);var east=P(1,0);
            for(int i=0;i<nz;i++) {
                float a=-1f+2f*i/nz,b=-1f+2f*(i+1)/nz;
                for(int j=0;j<nx;j++) {
                    var p=Vault((float)j/nx,a);var q=Vault((float)(j+1)/nx,a);
                    var r=Vault((float)(j+1)/nx,b);var t=Vault((float)j/nx,b);
                    Skin(p,q,r,t,1.23f,i%5==3?0xadafad:0xb2b4b2,0x6e7778,40);
                    if(i==0)Rim(p,q,-north,1.24f,Alloy);
                    if(i==nz-1)Rim(t,r,north,1.24f,Alloy);
                    if(j==0) {
                        Rim(p,t,-east,1.24f,Silver);
                        if(near)Tube(p,t,.132f,Edge,6);
                    }
                    if(j==nx-1) {
                        Rim(q,r,east,1.24f,Alloy);
                        if(near)Tube(q,r,.117f,Edge,6);
                    }
                    if(near&&i>0&&i%2==0)Ribbon(Up(p,.061f),Up(q,.061f),.089f,0x7c8485);
                }
            }
            // Clerestory and visible lattice at each end, set back from the
            // roof edge. The large opaque end panels stop below the trusses.
            for(int s=-1;s<=1;s+=2) {
                float z=s<0?-119.17f:34.29f;
                int count=near?20:8;
                for(int i=0;i<count;i++) {
                    float x=-54+81.57f*i/count,x1=-54+81.57f*(i+1)/count;
                    var p=V(x,20.45f,z);var q=V(x1,20.45f,z);
                    var u=Y(p,Crown(x)-1.18f);var v=Y(q,Crown(x1)-1.18f);
                    Wall(p,q,v,u,s*north,0x29444a,18);
                    if(!near)continue;
                    var n=s*north*.31f;
                    Tube(p+n,u+n,.153f,Alloy);Tube(u+n,v+n,.149f,Silver);
                    Tube(p+n,q+n,.153f,Alloy);
                    Tube((i%2==0?p:u)+n,(i%2==0?v:q)+n,.124f,Silver);
                }
                if(!near)continue;
                for(int i=0;i<6;i++) {
                    float x=-48.1f+i*13.62f;
                    Tube(V(x,20.25f,z),V(x,Crown(x)-1.32f,z+s*3.57f),.212f,Alloy,6);
                }
            }
            // Eastern passenger facade. The double-height header steps over
            // both fixed bridge roots. A dark band carries the long name.
            var left=P(27.87f,-112.08f);var right=P(28.58f,30.1f);
            float eave=Crown(28.2f)-1.2f;
            Screen(left,right,east,Ramp,eave,0x315c5a,2.36f,1.89f);
            Band(left,right,east,11.7f,12.11f,0xc9d2ce,41,.138f);
            Band(left,right,east,15.43f,17.34f,0x254948,41,.762f);
            var a1=Y(left+east*.762f,17.34f);var b1=Y(right+east*.762f,17.34f);
            Top(a1,b1,b1-east*.78f,a1-east*.78f,Silver,41);
            Wall(Up(a1,-1.91f),Up(b1,-1.91f),Up(b1-east*.78f,-1.91f),Up(a1-east*.78f,-1.91f),-Vector3.up,Graphite,41);
            Band(left,right,east,eave-.93f,eave,0x344746,40,.15f);
            Nameplate(Y(Between(left,right,.5f)+east*.898f,15.78f),east,1.13f,"CAPE TOWN INTERNATIONAL AIRPORT",Edge);
            for(int i=0;i<=18;i++){
                var q=Between(left,right,i/18f)+east*.332f;
                if(near) {
                    Tube(Y(q,5.27f),Y(q,eave),.141f,Alloy);
                    Tube(Y(q,eave-2.62f),Y(q+east*3.29f,Crown(31.5f)-1.18f),.124f,Silver);
                }
                if(i%3==1)Tube(Y(q+east*.1f,4.38f),Y(q+east*.1f,eave),.238f,Silver);
            }
            var west=-east;
            Screen(P(-54.08f,-119.1f),P(-54.08f,34.2f),west,20.45f,Crown(-54.1f)-1.21f,Blue,2.41f,1.84f);
        }
        static float WingY(float x,float z) {
            float t=(z+44.2f)/86.6f,u=Clamp((-x-48f)/47.4f,0,1);
            return 20.63f+u*(-2.99f+5.18f*Math.Abs(t))+.74f*Sq(t);
        }
        static Vector3 WingPoint(float x,float z){return V(x,WingY(x,z),z);}
        void Canopy() {
            var south=P(0,-1);var west=P(-1,0);
            int n=near?48:12;
            for(int i=0;i<n;i++) {
                float z=-130.8f+173.2f*i/n,q=-130.8f+173.2f*(i+1)/n;
                var u=WingPoint(-95.4f,z);var v=WingPoint(-95.4f,q);
                var x=WingPoint(-48,z);var y=WingPoint(-48,q);
                var b=WingPoint(-89.6f,z);var c=WingPoint(-89.6f,q);
                Skin(x,b,c,y,1.23f,0x9b9f9f,0x777d7b,40);
                // The rounded lip has a thin trailing edge, a deeper soffit
                // and a continuous boxed girder inboard of the V supports.
                Top(b,u,v,c,0xa6a8a7,40);
                Wall(Up(b,-1.23f),Up(u,-.36f),Up(v,-.36f),Up(c,-1.23f),-Vector3.up,0xbabbb7,41);
                Rim(u,v,west,.36f,Silver);
                if(i==0||i==n-1) {
                    bool first=i==0;var f=first?u:v;var g=first?b:c;var h=first?x:y;
                    var normal=first?south:-south;
                    Wall(f,g,Up(g,-1.23f),Up(f,-.36f),normal,Cap,41);
                    Rim(g,h,normal,1.23f,Cap);
                    if(near)Tube(Up(f,-.2f),Up(h,-.2f),.22f,Edge,7);
                }
                if(near) {
                    Tube(Up(u,-.18f),Up(v,-.18f),.21f,Edge,7);
                    Strap(Up(b,-1.268f),Up(u,-.393f),-Vector3.up,.049f,Basalt);
                    if(i%6==0 && i!=0)Ribbon(Up(u,.066f),Up(x,.066f),.146f,0xced0ce);
                }
                var e=Up(WingPoint(-88.68f,z),-1.2f);var f1=Up(WingPoint(-88.68f,q),-1.2f);
                Deck(e,f1,1.22f,1.18f,Cream,41);
            }
            // Full-depth silver drop beams alternate with lighter paired
            // tubular forks at the two ends of the departures frontage.
            for(int i=0;i<7;i++) {
                float z=-115.4f+i*23.78f;bool steel=i==0||i==6;
                var p=V(-88.74f,Ramp+.69f,z);
                if(steel) {
                    Box(1.83f,2.52f,-.34f,Ramp+.73f,Concrete,43,p.x,p.z);
                } else {
                    var q=V(-90.84f,-.28f,z);
                    Tube(q,p,1.07f,Alloy,6);
                }
                for(int s=-1;s<=1;s+=2) {
                    var q=Up(WingPoint(p.x,z+s*10.43f),-2.07f);
                    if(steel) {
                        Tube(p,q,.269f,Basalt,near?8:4);
                        if(near)Tube(p,Between(p,q,.086f),.397f,0x555953,6);
                    } else {
                        var elbow=Between(p,q,.22f);
                        Tube(p,elbow,.926f,Alloy,6);
                        Tube(elbow,q,.648f,Cap,6);
                    }
                }
            }
            if(!near)return;
            for(int i=0;i<4;i++){
                float x=-58.7f-i*.19f;
                for(int j=0;j<8;j++) {
                    float z=-129.9f+21.38f*j;
                    var p=Up(WingPoint(x,z),-1.32f);var q=Up(WingPoint(x,z+21.14f),-1.32f);
                    Strap(p,q,-Vector3.up,.145f,i==0||i==3?Graphite:0xffdb8c);
                }
            }
        }


        static float Height(float z) {
            return .07f+(Ramp-.07f)*Clamp(Math.Min((z+363.9f)/117.9f,(328.7f-z)/185.6f),0,1);
        }
        void DropOff() {
            Canopy();
            for(int i=0;i+5<Profile.Length;i+=3) {
                float z=Profile[i],t=Profile[i+3];
                var a=V(Profile[i+1],Height(z),z);var b=V(Profile[i+2],a.y,z);
                var c=V(Profile[i+4],Height(t),t);var d=V(Profile[i+5],c.y,t);
                Skin(a,b,d,c,1.14f,0x686b6c,0x918d85,43);
                Rim(a,c,-Vector3.right,1.14f,Sand);
                Rim(b,d,Vector3.right,1.14f,Stone);
                for(int s=-1;s<=1;s+=2) {
                    var p=s<0?a:b;var q=s<0?c:d;
                    if(s>0 && z>=-131.1f && t<=42.31f) {
                        var edge=p-P(5,0);var tip=q-P(5,0);
                        Top(Up(edge,.155f),Up(tip,.155f),Up(q,.155f),Up(p,.155f),Concrete,43);
                        Rim(Up(edge,.155f),Up(tip,.155f),-Vector3.right,.16f,Stone);
                    } else {
                        var u=Up(p,.77f);var v=Up(q,.77f);
                        var n=P(s,0);var w=n*.24f;
                        Rim(u,v,n,.78f,Stone);Rim(u-w,v-w,-n,.78f,Concrete);
                        Top(u,v,v-w,u-w,Cream,43);
                        if(near) {
                            Tube(Up(u-w,.099f),Up(v-w,.099f),.089f,Edge);
                            int count=Math.Max(1,(int)Math.Round((v-u).magnitude/3.9f));
                            for(int j=0;j<count;j++) {
                                var x=Between(u,v,(j+.06f)/count)+n*.036f;
                                var y=Between(u,v,(j+.95f)/count)+n*.036f;
                                Rim(Up(x,-.16f),Up(y,-.16f),n,.17f,0x60635f);
                            }
                        }
                    }
                }
                if(!near)continue;
                int lanes=z< -246||z>142.8f?2:3;
                for(int lane=0;lane<lanes;lane++) {
                    float u=lane==0?.62f:3.15f*lane;
                    int pieces=Math.Max(1,(int)Math.Round((t-z)/6.7f));
                    for(int j=0;j<pieces;j++) {
                        var p=Between(a,c,(float)j/pieces)+V(u,.033f,0);
                        var q=Between(a,c,(j+(lane==0?1:.49f))/pieces)+V(u,.033f,0);
                        Ribbon(p,q,lane==0?.184f:.131f,0xe4e3dc,42);
                    }
                }
            }
            // Each end is an independent ramp. The outer piers are outboard
            // of the arrivals route. Brackets spread the reactions either side.
            for(int j=0;j<14;j++) {
                float z=j<8?-327+j*26.5f:59+(j-8)*23.3f;
                Pier(j<8?-72.16f:-83.4f,z);
            }
            for(int j=0;j<5;j++)Pier(-81.9f,200+j*24.7f);
            for(int j=0;j<10;j++) {
                float z=-114+j*15.82f;
                var foot=V(-81.2f,-.22f,z);var high=Y(foot,Ramp-1.05f);
                for(int s=-1;s<=1;s+=2) {
                    Tube(foot,high+P(0,s*4.44f),.814f,Concrete,6);
                    if(near)Tube(V(-62.18f,-.25f,z),V(-62.18f,Ramp-1.05f,z+s*3.9f),.616f,Sand,6);
                }
            }
            if(!near)return;
            // Low paired curbs define the pedestrian path beneath the deck.
            Box(5.32f,149.6f,-.18f,.112f,0xb6ab99,34,-56.77f,-45.31f);
            Box(.42f,149.4f,.113f,.142f,0xdbbe7a,34,-58.7f,-45.31f);
            Box(.45f,145.3f,Ramp+.156f,Ramp+.181f,0xdabb77,34,-58.5f,-45.1f);
            for(int i=0;i<8;i++) {
                float z=-109.8f+18.5f*i;
                Doors(P(-54.05f,z),-Vector3.right,Ramp+.158f,i);
                Doors(P(-54.05f,z),-Vector3.right,.105f,i);
            }
            for(int i=0;i<33;i++) {
                float z=-106.8f+4.1f*i;
                var p=V(-59.36f,Ramp+.032f,z);
                Ribbon(p,p+P(-7.15f,3.21f),.124f,0xede7d8);
                if(i%5==1) {
                    var toe=V(-59.46f,Ramp+.16f,z);
                    Tube(toe,Up(toe,4.16f),.07f,Alloy,5);
                    Band(toe-P(0,.38f),toe+P(0,.38f),P(-1,0),Ramp+2.85f,Ramp+4.13f,0x28527c,42,.09f);
                }
            }
            // Slender, square lanterns line the lower pedestrian plaza.
            for(int j=0;j<13;j++) {
                float z=-103+j*11.62f;
                Box(1.03f,1.03f,-.2f,.63f,Stone,34,-111.78f,z);
                Box(.72f,.72f,.63f,4.36f,0xffe8ab,42,-111.78f,z);
                Box(.87f,.87f,4.36f,4.49f,Graphite,41,-111.78f,z);
                for(int s=-1;s<=1;s+=2)for(int q=-1;q<=1;q+=2) {
                    var u=V(-111.78f+s*.363f,.56f,z+q*.363f);
                    Tube(u,Y(u,4.42f),.043f,Graphite);
                }
            }
            for(int s=-1;s<=1;s+=2) {
                float z=s>0?26.16f:-100.22f;
                for(int k=0;k<17;k++){
                    var u=V(-84f+1.36f*k,Ramp+.036f,z);
                    Ribbon(u,u+P(0,2.78f),.57f,0xf0e6cb,42);
                }
            }
        }
        void Pier(float x,float z) {
            float h=Height(z)-1.06f;
            if(h<.38f)return;
            var a=V(x,h,z);
            Tube(Y(a,-.29f),a,.79f,Concrete,6);
            if(h>1.97f)for(int s=-1;s<=1;s+=2)Tube(Up(a,-1.64f),a+P(1.96f*s,0),.5f,Stone,5);
        }


        static Vector3 Barrel(float x,float z) {
            float u=(x+7.4f)/31.62f;
            return V(x,18.64f-4.97f*u*u,z);
        }
        void Concourses() {
            // The original International building has a shallow transverse
            // vault set behind a continuous row of bracketed white louvres.
            var east=Vector3.right;var north=P(0,1);
            int n=near?24:10;
            for(int i=0;i<n;i++) {
                float a=-39.1f+62.82f*i/n,b=-39.1f+62.82f*(i+1)/n;
                var p=Barrel(a,137.2f);var q=Barrel(b,137.2f);
                var u=Barrel(a,352.1f);var v=Barrel(b,352.1f);
                Skin(p,q,v,u,.78f,0xbab7ac,0x93948d,40);
                if(near&&i>0)Ribbon(Up(p,.055f),Up(u,.055f),.067f,0x9d9b91);
                Rim(p,q,-north,.79f,0xe0ddd1);Rim(u,v,north,.79f,Edge);
                for(int s=-1;s<=1;s+=2) {
                    var x=Up(s<0?p:u,-.77f);var y=Up(s<0?q:v,-.77f);
                    Wall(x,y,Y(y,12.7f),Y(x,12.7f),s*north,0xa1a9a8,40);
                }
                if(i==0||i==n-1) {
                    var x=i==0?p:q;var y=i==0?u:v;var face=i==0?-east:east;
                    Rim(x,y,face,.79f,Alloy);
                    Wall(Up(x,-.77f),Up(y,-.77f),Y(y,12.7f),Y(x,12.7f),face,0x405959,18);
                }
            }
            for(int j=0;j<20;j++) {
                float z=141.41f+j*10.38f;
                var a=V(22.38f,13.33f,z);var b=a+P(0,9.93f);
                var x=V(26.11f,12.8f,z);var y=x+P(0,9.93f);
                Skin(a,b,y,x,.19f,0xecebe7,0xbabdb9,42);
                Rim(x,y,east,.21f,Silver);
                for(int s=0;s<2;s++){
                    var at=a+P(0,s==0?.33f:9.59f);
                    Tube(at-P(1.14f,0),at+V(3.42f,-.69f,0),.161f,Silver);
                    if(near)Tube(at+V(-.81f,-2.73f,0),at+V(2.21f,-.53f,0),.16f,Edge);
                }
                if(!near)continue;
                for(int k=1;k<5;k++) {
                    var c=a+P(0,1.985f*k);var d=x+P(0,1.985f*k);
                    Ribbon(Up(c,.045f),Up(d,.045f),.066f,0xa0aaa8);
                }
                var f=V(23.11f,5.75f,z);var g=f+P(0,10.38f);
                if(j!=0&&j!=7)Deck(f,g,1.77f,.44f,0xd5d5d1,43);
            }
            // The projecting arrivals bay straddles the service carriageway.
            for(int j=0;j<3;j++) {
                var foot=V(-57.68f,-.24f,152.3f+j*11.16f);
                Tube(foot,Y(foot,5.67f),.441f,Concrete,near?6:4);
                if(near)for(int s=-1;s<=1;s+=2)Tube(Y(foot,3.8f),Y(foot+P(0,s*2.06f),5.68f),.258f,Silver);
            }
            // A narrow service gap between International and the newer
            // glazed link keeps the baggage route clear below the canopy.
            for(int j=0;j<5;j++) {
                float z=153.7f+41.09f*j;
                var p=V(-33.7f,13.82f,z);var q=p+P(-8.86f,0);
                Skin(p,q,q+P(0,13.84f),p+P(0,13.84f),.78f,Silver,0x858987,40);
                Rim(q,q+P(0,13.84f),-east,.82f,Silver);
                if(near)Equipment(-36.6f,z+6.9f,13.82f);
            }
            for(int s=-1;s<=1;s+=2) {
                float x=s>0?24.92f:-41.82f;
                var p=V(x,15.39f,36.22f);var q=V(x,15.39f,141.22f);
                Deck(p,q,1.9f,.57f,Cap,41);
                for(int j=0;j<13;j++){
                    float z=38.4f+8.34f*j;
                    var foot=V(x+s*.16f,-.22f,z);
                    Tube(foot,Y(foot,15.21f),.209f,Silver,near?6:4);
                    if(near)Tube(Y(foot,12.45f),Y(foot+s*east*.58f,14.96f),.129f,Edge);
                }
            }
            // Timber-coloured spandrel returns and roof screening around
            // the south end of the central passenger hall.
            for(int j=0;j<7;j++) {
                float z=-160.44f+j*6.06f;
                if(near)Equipment(7.1f,z,13.68f);
            }
            for(int j=0;j<8;j++) {
                float z=46.38f+j*10.46f;
                if(near)Ribbon(V(-38.24f,14.982f,z),V(23.12f,14.982f,z),.168f,0x78878c);
            }
            // A3 to A12 are the surveyed gate references. The southern
            // pier floats above baggage and service vehicles on paired bents.
            for(int i=0;i<18;i++) {
                float z=-310.22f+i*11.25f;
                if(Math.Abs(z+167.3f)<14)continue;
                for(int s=-1;s<=1;s+=2) {
                    float x=s<0?(z< -260?25.7f:26.7f):44.17f;
                    var a=V(x,-.14f,z);var b=Y(a,5.38f);
                    Tube(a,b,.513f,Concrete,near?6:4);
                    if(near)for(int k=-1;k<=1;k+=2)
                        Tube(Y(a,3.72f),b+P(0,k*1.64f),.31f,Stone,5);
                }
            }
            if(!near)return;
            for(int i=0;i<16;i++) {
                float z=-308.2f+i*12.05f;
                Ribbon(V(24.6f,15.59f,z),V(46.12f,15.59f,z),.09f,0x707979);
                if(i%2==0) {
                    Box(2.31f,3.2f,15.51f,16.04f,Spandrel,40,29.65f,z+2.17f);
                    Box(2.54f,3.44f,16.04f,16.24f,Silver,41,29.65f,z+2.17f);
                }
            }
            for(int i=0;i<4;i++){
                float x=-44+15.77f*i;
                for(int j=0;j<3;j++)Equipment(x,-271.9f-j*15.7f,Podium);
            }
            // The ten fixed galleries have individual wayfinding plates.
            int number=12;
            for(int k=0;k<Gates.Length;k+=5)if(((int)Gates[k+4]&8)!=0){
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var dir=(b-a).normalized;var p=Y(b+dir*1.84f,number>=8?9.43f:13.32f);
                var normal=Normal(dir);
                var sign=p+dir*.16f;
                for(int s=-1;s<=1;s+=2) {
                    var at=sign+normal*(s*1.41f);
                    Tube(Up(at,1.66f),Up(at,-.49f)-dir*.97f,.092f,Graphite);
                    Tube(Up(at,-.07f),Up(at,-.49f)-dir*.97f,.113f,Alloy);
                }
                Band(p-normal*1.67f,p+normal*1.67f,dir,p.y,p.y+1.86f,0x263132,41,.16f);
                Band(p-normal*1.67f,p+normal*1.67f,-dir,p.y,p.y+1.86f,Graphite,41,-.072f);
                Top(Up(sign-normal*1.67f,1.86f),Up(sign+normal*1.67f,1.86f),Up(sign+normal*1.67f-dir*.088f,1.86f),Up(sign-normal*1.67f-dir*.088f,1.86f),Silver);
                Nameplate(Up(p+dir*.243f,.47f),dir,.89f,"A"+number,Yellow);number--;
            }
        }



        // Concrete stand edge and the parallel apron road are inferred from
        // stand alignments. Stops and cabin axes retain their mapped positions.
        void Apron() {
            if(!near)return;
            Ribbon(V(38.36f,.031f,-109.34f),V(38.36f,.031f,295.34f),.163f,Edge,42);
            Ribbon(V(48.21f,.031f,-347.63f),V(48.21f,.031f,-112.29f),.163f,Edge,42);
            for(int j=0;j<51;j++) {
                float z=-109.14f+j*7.9f;
                Ribbon(V(35.12f,.028f,z),V(35.12f,.028f,z+3.22f),.139f,Edge,42);
            }
            for(int j=0;j<10;j++){
                float x=j<5?41.52f:50.74f;
                float z=j==0?280:j==1?206.21f:j==2?131.66f:j==3?56.34f:j==4?-17.25f:
                    j==5?-113.6f:j==6?-165.24f:j==7?-210.32f:j==8?-255.26f:-300.62f;
                if(j==6)z=-186.1f;
                var p=V(x,-.27f,z);var tip=Y(p,j<5?20.58f:19.8f);
                Drum(7,.61f,.53f,-.23f,1.56f,Stone,43,x,z);
                Tube(p,tip,.168f,Alloy,6);
                Tube(Up(tip,-.16f)-P(0,1.52f),Up(tip,-.16f)+P(0,1.52f),.126f,Silver,5);
                for(int s=-1;s<=1;s+=2){
                    var a=tip+P(0,s*1.37f);
                    Tube(Up(tip,-1.83f),Up(a,-.18f),.067f,Alloy);
                    for(int i=0;i<2;i++){
                        var back=tip+P(0,s*(.36f+.65f*i));
                        var f=back+V(.19f,-.092f,0);
                        Box(.34f,.56f,back.y-.18f,back.y+.36f,Graphite,41,back.x,back.z);
                        Wall(f-P(0,.25f),f+P(0,.25f),f+V(.07f,.42f,.25f),f+V(.07f,.42f,-.25f),Vector3.right,0xe1e6df,41);
                    }
                }
            }
        }


        void Garage(int k,Vector3 a,Vector3 b,Vector3 n,float low,float high) {
            float span=(b-a).magnitude;var axis=(b-a)/span;
            if(k==4) {
                Band(a,b,n,low,5.92f,0xb5b5ac,43);
                Screen(a,b,n,5.92f,high-.76f,0x364f56,2.3f,2.06f);
                Band(a,b,n,high-.76f,high,Alloy);return;
            }
            if(!near) {
                Band(a,b,n,low,high-.92f,0x697274,41);
                Band(a,b,n,high-.92f,high,Cream);
                for(int j=1;j<=4;j++) {
                    float level=j*high/5;
                    Band(a,b,n,level-.57f,level+.35f,Concrete,43,.071f);
                }
                return;
            }
            var c=Between(a,b,.5f);bool front=n.x<-.74f;
            int count=Math.Max(1,(int)Math.Round(span/7.67f));
            for(int j=0;j<5;j++) {
                float y=j*high/5,top=(j+1)*high/5;
                Band(a,b,n,j==0?low:y,top-.81f,0x40494c,41);
                Band(a,b,n,top-.81f,top,0xbfbdb3,43,.089f);
                Band(a,b,n,top-.93f,top-.81f,Basalt,41,.14f);
                if(j==0)continue;
                Band(a,b,n,y+.09f,y+.61f,0xc9cac6,43,.11f);
                for(int r=0;r<2;r++) {
                    float z=y+.76f+r*.22f;
                    Band(a,b,n,z,z+.065f,0xc2c8c6,41,.173f);
                }
            }
            if(span<2)return;
            for(int j=0;j<count;j++) {
                var p=Between(a,b,(j+.5f)/count)+n*.232f;
                var w=axis*.332f;
                Band(p-w,p+w,n,-.31f,high+1.1f,Stone,43);
                if(!front||span/count<5.5f)continue;
                if(j%6==0) {
                    w=axis*(span/count*.495f);
                    Band(p-w,p+w,n,.33f,high,Cream,43,.184f);
                    Band(p-w*.49f,p+w*.49f,n,2.06f,high-.76f,0x698991,18,.261f);
                    for(int t=1;t<5;t++) {
                        float y=t*high/5;
                        Band(p-w*.49f,p+w*.49f,n,y,y+.22f,Alloy,41,.29f);
                    }
                }
            }
        }
        void Plaza() {
            // The two parkades are part of the skyline at the entrance.
            // Their light top covers project above open screened floor bands.
            for(int k=0;k<2;k++) {
                bool one=k==0;
                float x=one?-116.5f:-106.6f;
                float z0=one?43.77f:-337.1f,z1=one?389.75f:-132.87f;
                float y=one?16.85f:16.57f;
                float w=one?29.25f:30.56f;
                for(int s=-1;s<=1;s+=2) {
                    var a=V(x+s*.39f,y+2.31f,z0);
                    var b=V(x+s*w,y+1.84f,z0);
                    var d=V(x+s*.39f,y+2.31f,z1);
                    var c=V(x+s*w,y+1.84f,z1);
                    Skin(a,b,c,d,.32f,0xd3d6d3,0xb3b6b5,40);
                    Rim(a,b,P(0,-1),.33f,Silver);Rim(c,d,P(0,1),.33f,Silver);
                    Rim(b,c,P(s,0),.32f,Edge);
                    int count=near?(one?30:18):(one?10:6);
                    for(int j=0;j<=count;j++) {
                        var u=Between(b,c,(float)j/count);
                        var v=Between(a,d,(float)j/count);
                        var foot=Y(u-P(s*.38f,0),y-.11f);
                        Tube(foot,u-P(s*.21f,0),.173f,Stone);
                        if(!near)continue;
                        Tube(Y(v,y-.05f),v,.122f,Steel);
                        Tube(Up(v,-.31f),Up(u,-.31f),.153f,Silver);
                        if(j>0&&j<count)Ribbon(Up(u,.063f),Up(v,.063f),.095f,0x929b9c);
                    }
                }
                // The west side has an exposed frame in front of the ramps.
                float left=one?-159.67f:-149.4f;
                float right=one?-144.51f:-137.76f;
                float start=one?158.19f:-331.99f,end=one?346.42f:-177.92f;
                int num=one?13:11;
                for(int i=0;i<=num;i++) {
                    float z=start+(end-start)*i/num;
                    var top=V(left,17.41f,z);var back=V(right,16.61f,z);
                    Tube(Y(top,-.34f),top,.375f,Edge,5);
                    Tube(top,back,.39f,Cap);
                    if(i==num)continue;
                    float dz=(end-start)/num;
                    var delta=P(0,dz);
                    Tube(top,top+delta,.31f,Silver);
                    for(int j=1;j<=2;j++) {
                        float h=j*5.32f;
                        Tube(Y(top,h),Y(top+delta,h),.31f,Edge);
                        if(!near)continue;
                        Tube(Y(top,h+.91f),Y(top+delta,h+.91f),.116f,Cap);
                        Tube(Y(top,h),Y(top+delta,h+5.31f),.127f,Silver);
                        Tube(Y(top,h+5.31f),Y(top+delta,h),.127f,Silver);
                    }
                }
            }
            // Coloured end screens, the taxi shelter and the bus platform.
            for(int k=0;k<2;k++) {
                float x=k==0?-162.41f:-138.43f;float z=k==0?70.26f:-153.22f;
                var a=P(x,z-14.94f);var b=P(x,z+14.94f);var n=-Vector3.right;
                Band(a,b,n,3.21f,15.98f,0xa63c30,42);
                if(near){
                    for(int j=1;j<10;j++) {
                        var cut=Between(a,b,j*.1f);
                        Band(cut-P(0,.065f),cut+P(0,.065f),n,3.21f,15.98f,0xcf5b4b,41,.067f);
                    }
                    Nameplate(V(x-.22f,7.51f,z),n,3.04f,k==0?"P1":"P2",Cream);
                }
            }
            var p=V(-143.17f,4.14f,-76.16f);var q=V(-143.07f,4.14f,-11.96f);
            Deck(p,q,2.91f,.29f,Alloy,40);
            for(int i=0;i<=11;i++) {
                var x=Between(p,q,i/11f);
                Tube(Y(x,-.25f),x,.159f,Alloy,near?6:4);
                if(near)for(int s=-1;s<=1;s+=2)Tube(Up(x,-1.36f),x+P(1.31f*s,0),.107f,Silver);
            }
            if(near){
                Top(V(-127.4f,.042f,-114.36f),V(-93.1f,.042f,-114.36f),V(-93.1f,.042f,33.2f),V(-127.4f,.042f,33.2f),0xc2b5a4,34);
                for(int i=0;i<17;i++){
                    float z=-110+i*8.63f;
                    Ribbon(V(-126.66f,.067f,z),V(-93.74f,.067f,z),.294f,0x8c857b,34);
                }
                for(int i=0;i<7;i++){
                    float x=-124.1f+i*4.62f;
                    Ribbon(V(x,.085f,-114.36f),V(x,.085f,33.2f),.166f,0x92897e,34);
                }
            }
        }



        void Boarding() {
            // Stand lines determine the direction of parked passenger bridges. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                int mask=(int)Gates[k+4];
                bool arm=(mask&2)!=0,branch=(mask&4)!=0;
                int guard=0xd1d6d5,panels=0x3b6869;
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var axis=(b-a).normalized;var side=Normal(axis);
                var width=side*(arm?1.57f:2.03f);
                const float lift=.21f;
                bool international=a.z> -100f;
                bool fixedHead=international&&(mask&8)!=0;
                if(fixedHead)Skywalk(a,b,side,axis);
                if(!arm&&(mask&8)!=0) {
                    var foot=a+axis*1.42f;
                    Tube(Y(foot,-.18f),Y(foot,5.4f),.64f,Stone,5);
                }
                float h=(arm?8.48f:9.53f)+lift,lo=(arm?4.95f:5.17f)+lift;
                var u=Y(a-axis*(arm?1.04f:1.23f),h);var v=Y(b+axis*(arm?.27f:1.45f),h);
                if(!near) {
                    Top(u+width,v+width,v-width,u-width,guard,41);
                    for(int s=-1;s<=1;s+=2) {
                        Vector3 x=u+s*width,z=v+s*width;
                        Wall(x,z,Y(z,lo),Y(x,lo),s*side,GlassBlue,16);
                    }
                    Wall(Y(u-width,lo),Y(u+width,lo),Y(v+width,lo),Y(v-width,lo),-Vector3.up,0x7a8080,41);
                    if(arm)Wall(v-width,v+width,Y(v+width,lo),Y(v-width,lo),axis,0x51666c,41);
                    if(branch)Tube(Y(b,-.25f),Y(b,lo+.18f),.71f,Stone);
                    else if(!arm)Tube(Y(b,-.25f),Y(b,lo+.18f),.64f,Alloy);
                    continue;
                }
                var ridgeA=Up(u,arm?.18f:.27f);var ridgeB=Up(v,arm?.18f:.27f);
                for(int s=-1;s<=1;s+=2) {
                    Vector3 x=u+s*width,z=v+s*width,n=side*s;
                    Top(x,z,ridgeB,ridgeA,arm?0xd2d4cf:0xb4bcc4,40);
                    Wall(x,z,Y(z,lo),Y(x,lo),n,arm?panels:0x376565,16);
                    x+=n*.07f;z+=n*.07f;
                    Wall(x,z,Up(z,-.6f),Up(x,-.6f),n,guard,41);
                    Wall(Y(x,lo),Y(z,lo),Y(z,lo+.63f),Y(x,lo+.63f),n,Cream,41);
                    if(arm) {
                        // Telescoping sleeve and the two joints between sections.
                        var p=Between(x,z,.46f)+n*.08f;
                        var r=z+n*.08f;
                        Wall(Up(p,-.52f),Up(r,-.52f),Y(r,lo+.54f),Y(p,lo+.54f),n,0x477474,16);
                        for(int j=0;j<2;j++) {
                            var o=Between(p,r,j*.52f)+n*.065f;var e=o+axis*.35f;
                            Wall(o,e,Y(e,lo),Y(o,lo),n,guard,41);
                        }
                        Wall(Up(x,-1.08f)+n*.16f,Up(z,-1.08f)+n*.16f,Up(z,-1.34f)+n*.16f,
                            Up(x,-1.34f)+n*.16f,n,0xb6c2bf,41);
                        continue;
                    }
                    int bays=Math.Max(2,(int)Math.Round((u-v).magnitude/3.64));
                    var lower=Y(x+n*.066f,7.44f+lift);var upper=Y(z+n*.066f,7.44f+lift);
                    Wall(lower,upper,Up(upper,.36f),Up(lower,.36f),n,0xb8c4c0,41);
                    for(int j=0;j<bays;j++) {
                        var p=Between(x,z,j/(float)bays);var l=Between(x,z,(j+1f)/bays);
                        var foot=Y(p,lo+.4f);var upperEnd=Up(l,-.53f);var d=axis*.195f;
                        if((j&1)==1){var tmp=upperEnd;upperEnd=Y(foot,upperEnd.y);foot=Y(tmp,foot.y);}
                        Wall(foot,foot+d,upperEnd+d,upperEnd,n,0xe4e7e4,41);
                        Wall(Y(p,lo+.4f),Y(p+d,lo+.4f),p+d,p,n,0xe0e3de,41);
                    }
                    if(branch) {
                        var j=Up(z+n*.15f,-.84f);var r=j-axis*2.1f;
                        Wall(j,r,Up(r,-1.3f),Up(j,-1.3f),n,0x2d4043,42);
                        Wall(Up(j,-1.18f)+n*.03f,Up(r,-1.18f)+n*.03f,
                            Up(r,-1.37f)+n*.03f,Up(j,-1.37f)+n*.03f,n,0xe3b94b,42);
                    }
                }
                var farA=v-width;var farB=v+width;
                Wall(farA,farB,Y(farB,lo),Y(farA,lo),axis,arm?0x536065:GlassBlue,16);
                Wall(Y(u-width,lo),Y(u+width,lo),Y(v+width,lo),Y(v-width,lo),-Vector3.up,0x7a8080,41);
                if(arm) {
                    var stand=Between(a,b,.79f);
                    for(int s=-1;s<=1;s+=2) {
                        var foot=stand+side*(s*.83f);
                        Tube(Y(foot,.37f),Y(foot,lo+.24f),.23f,Alloy);
                        Tire(foot,axis,side*s);
                    }
                    Tube(Y(stand-side*1.22f,.57f),Y(stand+side*1.22f,.57f),.23f,0x5c6364);
                    Junction(b,lo-.24f,h+.43f,2.01f,true);
                    // Short rubber hood at the aircraft door. The inferred
                    // centre point remains the rotation axis of the cabin.
                    var toe=Y(b+axis*2.26f,lo);var lip=Up(toe,3.14f);
                    var left=side*1.23f;
                    Wall(toe-left,toe+left,lip+left,lip-left,axis,0x293237,41);
                    for(int s=-1;s<=1;s+=2) {
                        var f=toe+left*s;var j=lip+left*s;
                        Wall(f,j,j-axis*.99f,f-axis*.99f,side*s,0x444d4e,40);
                    }
                    Top(lip-left,lip+left,lip+left-axis*.99f,lip-left-axis*.99f,0x535c5b,40);
                } else {
                    float run=(b-a).magnitude;
                    if(run>18) {
                        var foot=Between(a,b,.75f);
                        Tube(Y(foot,-.2f),Y(foot,lo+.14f),.66f,Stone,5);
                    }
                    if(!branch){
                        Tube(Y(b,-.14f),Y(b,lo+.3f),.73f,Stone,6);
                        Junction(b,lo-.17f,h+.34f,2.04f,false);
                    }
                    if(branch) {
                        Tube(Y(b,-.3f),Y(b,lo+.63f),.81f,Stone,5);
                        Junction(b,lo-.14f,h+.53f,run<5?1.32f:1.97f,false);
                    }
                }
            }
        }
        void Tire(Vector3 foot,Vector3 axis,Vector3 side) {
            const int count=7;
            var p=Y(foot,.566f)+side*.29f;
            for(int k=0;k<count;k++) {
                float t=Tau*k/count,b=Tau*(k+1)/count;
                var u=p+axis*(.58f*Mathf.Cos(t))+Vector3.up*(.58f*Mathf.Sin(t));
                var v=p+axis*(.58f*Mathf.Cos(b))+Vector3.up*(.58f*Mathf.Sin(b));
                Wall(u,v,v-side*.58f,u-side*.58f,u-p,0x353b3d,41);
                if(Vector3.Dot(Vector3.Cross(u-p,v-p),side)>0)m.Tri(At(p),At(u),At(v),0x484d4b,41);
                else m.Tri(At(p),At(v),At(u),0x484d4b,41);
            }
        }
        void Junction(Vector3 core,float foot,float head,float radius,bool cabin) {
            const int sides=8;
            var tip=Y(core,head+.16f);
            for(int k=0;k<sides;k++) {
                var a=Polar(radius,0,Tau*k/sides);
                var b=Polar(radius,0,Tau*(k+1)/sides);
                var u=Y(core+a,head);var v=Y(core+b,head);
                Tri(u,v,tip,0xc3c9c7,41);
                Wall(u,v,Up(v,-.56f),Up(u,-.56f),a,Alloy,41);
                Wall(Up(u,-.56f),Up(v,-.56f),Y(v,foot),Y(u,foot),a,
                    cabin?0x747f81:0x57737b,cabin?42:18);
                m.Tri(At(Y(core,foot)),At(Y(u,foot)),At(Y(v,foot)),0x767e7f,41);
            }
        }



        // The international pier has paired glass transfer galleries above
        // a single telescopic sleeve. Offset the upper gallery towards the
        // elbow so that its cabin end meets the lower enclosed section.
        void Skywalk(Vector3 a,Vector3 b,Vector3 side,Vector3 axis) {
            var p=Y(a-axis*1.8f,14.32f);
            var q=Y(b+axis*1.46f,13.52f);
            const float depth=3.34f;
            var half=side*1.92f;
            Skin(p-half,p+half,q+half,q-half,depth,0xd4d7d6,0x818989);
            Rim(q-half,q+half,axis,depth,Alloy);
            for(int s=-1;s<=1;s+=2) {
                var u=p+half*s;var v=q+half*s;var n=side*s;
                Wall(u,v,Up(v,-depth),Up(u,-depth),n,Emerald,18);
                if(!near)continue;
                int count=Math.Max(3,(int)Math.Round((q-p).magnitude/3.47));
                for(int i=0;i<count;i++){
                    var x=Between(u,v,(i+.03f)/count)+n*.095f;
                    var y=Between(u,v,(i+.97f)/count)+n*.095f;
                    Strap(Up(x,-.23f),Up(y,-.23f),n,.44f,Edge);
                    Strap(Up(x,-3.10f),Up(y,-3.10f),n,.45f,Edge);
                    Strap(Up(x,-.3f),Up(x,-3.04f),n,.096f,Silver);
                    Strap(Up(x,i%2==0?-.38f:-3.03f),Up(y,i%2==0?-3.03f:-.38f),n,.25f,Edge);
                }
            }
            // Vertical enclosure at the level change, continuous to the pivot.
            var f=q-axis*2.5f;
            for(int s=-1;s<=1;s+=2) {
                var n=side*s;var v=q+half*s;var u=f+half*s;
                Wall(Y(u,9.54f),Y(v,9.54f),Up(v,-depth),Up(u,-depth),n,Silver);
            }
            Wall(Y(q-half,9.59f),Y(q+half,9.59f),Up(q+half,-depth),Up(q-half,-depth),axis,Silver);
            Wall(Y(f+half,9.59f),Y(f-half,9.59f),Up(f-half,-depth),Up(f+half,-depth),-axis,Silver);
        }

        // OSM rings and constrained roof tessellation, rotated into the airport frame.
        static readonly float[] Plan={
            -0.745f,351.865f,-1.300f,366.595f,-33.005f,366.385f,-32.605f,338.145f,-39.760f,338.075f,
            -41.475f,234.885f,-41.800f,177.750f,-41.810f,148.600f,-41.065f,129.175f,-41.615f,42.540f,
            -54.000f,42.460f,-54.000f,-130.600f,-51.465f,-130.585f,-51.295f,-154.215f,-41.905f,-153.900f,
            -55.990f,-260.850f,-55.665f,-325.375f,-52.680f,-325.440f,-52.375f,-337.210f,-31.570f,-337.535f,
            -31.575f,-357.910f,-12.485f,-358.090f,-12.390f,-356.150f,2.145f,-355.955f,2.115f,-358.020f,
            18.245f,-358.040f,18.090f,-368.030f,24.200f,-367.990f,25.230f,-325.340f,21.960f,-325.200f,
            22.050f,-314.740f,21.990f,-314.740f,22.020f,-309.100f,24.360f,-256.345f,-1.720f,-256.265f,
            -1.630f,-244.185f,-27.485f,-244.180f,-27.510f,-262.275f,-45.480f,-262.180f,-31.185f,-156.010f,
            -29.635f,-156.005f,-29.620f,-158.700f,-17.640f,-158.760f,-17.595f,-153.500f,-11.190f,-153.535f,
            -11.200f,-168.840f,24.560f,-168.880f,24.000f,-118.190f,27.480f,-118.120f,27.500f,-112.090f,
            27.635f,-112.090f,28.345f,30.160f,24.535f,30.235f,24.635f,141.400f,21.775f,141.535f,
            21.505f,144.810f,21.420f,221.995f,22.740f,270.050f,22.140f,307.095f,21.840f,310.455f,
            20.965f,326.900f,20.295f,345.835f,19.655f,351.615f,22.140f,307.095f,21.425f,351.590f,
            19.655f,351.615f,20.295f,345.835f,20.965f,326.900f,21.840f,310.455f,46.920f,-112.105f,
            27.635f,-112.285f,27.635f,-112.090f,27.500f,-112.090f,27.480f,-118.120f,24.000f,-118.190f,
            24.575f,-168.880f,24.430f,-256.345f,24.360f,-256.345f,22.020f,-309.100f,21.990f,-314.740f,
            22.050f,-314.740f,22.050f,-314.670f,46.670f,-314.660f,-93.555f,-85.540f,-92.390f,-130.840f,
            -54.000f,-130.600f,-54.000f,42.460f,-93.210f,42.210f,-59.890f,149.145f,-41.840f,149.340f,
            -41.800f,148.600f,-41.800f,177.670f,-59.755f,177.450f,-60.420f,163.975f,-103.645f,415.200f,
            -103.800f,427.490f,-115.200f,427.740f,-148.565f,427.735f,-161.800f,427.505f,-161.915f,365.835f,
            -144.790f,365.860f,-144.585f,346.810f,-144.350f,335.210f,-144.550f,216.840f,-145.070f,123.955f,
            -162.075f,123.605f,-160.480f,44.230f,-131.680f,43.890f,-131.850f,36.125f,-117.455f,35.875f,
            -117.260f,43.735f,-87.285f,43.430f,-86.550f,389.960f,-88.245f,390.005f,-100.240f,415.165f,
            -135.560f,-132.755f,-137.675f,-132.665f,-137.625f,-212.335f,-137.845f,-320.285f,-138.115f,-337.215f,
            -119.335f,-337.160f,-113.950f,-337.055f,-77.030f,-337.145f,-77.060f,-334.760f,-75.510f,-132.690f,
            -92.380f,-132.535f,-135.640f,-116.550f,-135.560f,-132.755f,-92.380f,-132.535f,-92.465f,-116.320f,
            28.345f,30.160f,24.535f,30.235f,24.540f,34.200f,-54.000f,34.200f,-54.000f,-119.100f,
            24.010f,-119.100f,24.000f,-118.190f,27.480f,-118.120f,27.500f,-112.090f,27.635f,-112.090f,
            24.540f,34.200f,24.635f,141.400f,23.530f,141.450f,-41.535f,141.450f,-41.065f,129.175f,
            -41.615f,42.540f,-54.000f,42.460f,-54.000f,34.200f,19.655f,351.615f,-0.745f,351.865f,
            -0.750f,352.000f,-32.800f,352.000f,-32.605f,338.145f,-39.760f,338.075f,-41.475f,234.885f,
            -41.800f,177.750f,-41.810f,148.600f,-41.535f,141.450f,23.530f,141.450f,21.775f,141.535f,
            21.505f,144.810f,21.420f,221.995f,22.740f,270.050f,22.140f,307.095f,21.840f,310.455f,
            20.965f,326.900f,20.295f,345.835f,-11.200f,-168.770f,24.560f,-168.770f,24.010f,-119.100f,
            -54.000f,-119.100f,-54.000f,-130.600f,-51.465f,-130.585f,-51.295f,-154.215f,-41.905f,-153.900f,
            -43.860f,-168.770f,-32.905f,-168.770f,-31.185f,-156.010f,-29.635f,-156.005f,-29.620f,-158.700f,
            -17.640f,-158.760f,-17.595f,-153.500f,-11.190f,-153.535f,145.800f,296.000f,33.000f,296.000f,
            33.000f,-111.650f,46.900f,-111.650f,46.900f,-349.000f,145.800f,-349.000f,-75.860f,-348.000f,
            -76.200f,-363.900f,-68.000f,-363.900f,-66.720f,-337.000f,-66.480f,-276.000f,-65.140f,-246.000f,
            -62.000f,-208.000f,-60.000f,-151.000f,-59.880f,-132.820f,-54.000f,-131.100f,-54.000f,42.300f,
            -66.000f,50.000f,-67.000f,90.000f,-67.000f,129.000f,-70.700f,142.900f,-77.300f,164.000f,
            -77.350f,201.000f,-77.200f,284.000f,-77.230f,328.700f,-86.400f,328.700f,-86.400f,284.000f,
            -86.200f,129.000f,-86.400f,50.000f,-86.500f,42.300f,-90.400f,32.000f,-90.400f,-40.000f,
            -90.100f,-92.000f,-89.800f,-119.000f,-75.280f,-131.100f,-75.240f,-132.820f,-75.360f,-151.000f,
            -75.860f,-276.000f,-76.050f,-337.000f,
        };
        static readonly int[] Partitions={
            0,0,0,1,0,183,1,63,1,2,183,195,
            1,69,2,3,195,231,1,83,3,4,231,240,
            1,88,4,5,240,252,2,94,5,6,252,309,
            3,115,6,7,309,336,4,126,7,8,336,342,
            5,130,8,9,342,366,6,140,9,10,366,384,
            7,148,10,11,384,435,8,167,11,12,435,477,
            19,183,12,13,477,489,20,189,13,14,489,582,
        };
        static readonly int[] Ends={
            63,69,83,88,94,115,126,130,140,148,167,183,189,222,
        };
        static readonly int[] Index={
            0,62,61,3,58,57,54,53,52,49,51,50,49,48,47,44,46,45,
            40,42,41,34,36,35,34,33,32,31,30,29,25,28,27,27,26,25,
            25,24,23,22,21,20,19,18,17,38,16,15,14,13,12,12,11,10,
            5,56,6,3,5,4,0,2,1,0,61,60,58,3,59,49,9,52,
            51,49,52,46,44,47,42,40,43,36,34,37,19,32,31,28,25,29,
            22,20,19,16,38,17,9,12,10,56,5,57,2,0,3,3,60,59,
            12,49,47,43,47,44,12,39,14,32,37,34,23,29,25,23,22,19,
            49,12,9,57,5,3,60,3,0,52,9,54,29,19,31,19,29,23,
            37,17,38,6,55,7,55,6,56,47,43,12,32,19,37,54,7,55,
            39,12,40,17,37,19,7,54,8,8,54,9,39,38,15,40,12,43,
            14,39,15,63,68,67,66,65,64,64,63,67,67,66,64,78,82,81,
            81,80,79,76,78,77,75,74,73,70,72,71,78,81,79,82,78,76,
            69,75,73,72,70,73,82,76,69,69,73,70,75,69,76,83,87,86,
            83,85,84,85,83,86,91,93,92,91,90,89,93,89,88,93,91,89,
            94,114,113,103,112,111,107,109,108,104,106,105,97,94,100,97,99,98,
            94,97,96,96,95,94,104,111,110,109,107,110,106,104,107,99,97,100,
            100,94,113,103,111,104,102,112,103,100,113,101,104,110,107,101,113,102,
            112,102,113,117,124,123,123,122,121,118,120,119,117,116,115,117,123,118,
            118,121,120,125,117,115,121,118,123,124,117,125,126,129,128,128,127,126,
            130,139,138,138,137,136,136,135,134,131,133,132,131,130,138,138,136,134,
            138,133,131,133,138,134,145,147,146,144,143,142,142,141,140,147,145,140,
            140,144,142,144,140,145,149,166,165,152,163,162,159,158,157,160,156,155,
            152,154,153,149,151,150,166,149,148,163,152,164,160,159,157,161,155,154,
            151,149,152,152,165,164,156,160,157,162,154,152,165,152,149,160,155,161,
            161,154,162,178,180,179,174,176,175,174,173,172,172,171,170,182,169,168,
            168,167,182,180,178,181,176,174,177,181,172,170,181,169,182,172,178,177,
            172,177,174,169,181,170,172,181,178,186,188,187,186,185,184,188,186,183,
            186,184,183,192,221,220,196,218,197,217,216,215,200,213,212,207,209,208,
            209,207,206,210,201,211,217,198,197,220,195,194,189,192,191,191,190,189,
            195,220,219,198,215,214,205,209,206,200,211,201,198,214,199,195,219,196,
            221,192,189,199,213,200,209,205,210,211,200,212,218,196,219,192,220,193,
            202,210,203,204,210,205,217,197,218,220,194,193,203,210,204,198,217,215,
            201,210,202,213,199,214,
        };
        // Building-only clearance rectangles. Bearing is clockwise from north.
        public static readonly float[] ExtraMasks={
            -179.600f,192.327f,75.699f,392.249f,165.309f,
            -43.266f,-254.384f,62.544f,205.155f,165.323f,
            -127.133f,-79.199f,3.097f,64.632f,165.292f,
            -78.417f,-149.532f,43.561f,16.596f,164.903f,
        };
        static readonly float[] Gates={
            46.705f,-313.265f,68.182f,-305.183f,12, // w1119929658
            68.182f,-305.183f,68.219f,-287.817f,2, // w1119929658
            46.803f,-269.679f,68.158f,-261.669f,12, // w1119929659
            68.158f,-261.669f,68.216f,-244.618f,2, // w1119929659
            46.904f,-226.266f,68.264f,-217.843f,12, // w1119929660
            68.264f,-217.843f,68.227f,-198.802f,2, // w1119929660
            47.060f,-154.196f,72.859f,-160.288f,12, // w1119929661
            72.859f,-160.288f,73.296f,-145.717f,2, // w1119929661
            46.968f,-124.867f,63.938f,-120.145f,12, // w1119929662
            63.938f,-120.145f,63.516f,-99.037f,2, // w1119929662
            27.802f,-80.331f,55.018f,-80.282f,8, // w1119929663
            55.018f,-80.282f,54.947f,-69.196f,4, // w1119929663
            54.947f,-69.196f,62.935f,-52.275f,2, // w1119929663
            28.176f,-8.882f,54.689f,-8.750f,8, // w1119929664
            54.689f,-8.750f,54.903f,7.328f,4, // w1119929664
            54.903f,7.328f,61.567f,28.633f,2, // w1119929664
            24.606f,63.529f,56.871f,63.899f,8, // w1119929665
            56.871f,63.899f,57.045f,75.127f,4, // w1119929665
            57.045f,75.127f,63.184f,100.708f,2, // w1119929665
            21.525f,144.827f,47.484f,145.209f,8, // w1119929666
            47.484f,145.209f,47.612f,156.656f,4, // w1119929666
            47.612f,156.656f,64.768f,169.913f,2, // w1119929666
            21.575f,217.144f,48.082f,216.864f,8, // w1119929667
            48.082f,216.864f,48.049f,228.871f,4, // w1119929667
            48.049f,228.871f,61.193f,246.912f,2, // w1119929667
        };
        static readonly float[] StandPaint={
            155.489f,-326.228f,53.667f,-326.445f,162.400f,-282.740f,53.952f,-282.874f,163.468f,-195.522f,
            54.088f,-195.720f,163.682f,-239.190f,54.173f,-239.366f,162.641f,-39.878f,44.021f,-39.958f,
            163.218f,-141.631f,54.030f,-141.569f,162.252f,36.408f,44.127f,36.473f,162.897f,-97.865f,
            54.076f,-98.004f,161.682f,181.725f,44.317f,181.451f,161.899f,108.866f,44.226f,108.835f,
            161.521f,254.040f,44.418f,254.433f,
        };
        static readonly float[] Profile={
            -363.900f,-76.200f,-68.000f,-348.000f,-75.860f,-67.250f,-337.000f,-76.050f,-66.720f,
            -276.000f,-75.860f,-66.480f,-246.000f,-75.710f,-65.140f,-208.000f,-75.590f,-62.000f,
            -151.000f,-75.360f,-60.000f,-132.820f,-75.240f,-59.880f,-131.100f,-75.280f,-54.000f,
            -119.000f,-89.800f,-54.000f,-92.000f,-90.100f,-54.000f,-70.000f,-90.200f,-54.000f,
            -40.000f,-90.400f,-54.000f,-12.000f,-90.400f,-54.000f,13.000f,-90.400f,-54.000f,
            32.000f,-90.400f,-54.000f,42.300f,-86.500f,-54.000f,50.000f,-86.400f,-66.000f,
            90.000f,-86.300f,-67.000f,129.000f,-86.200f,-67.000f,142.900f,-86.200f,-70.700f,
            164.000f,-86.250f,-77.300f,201.000f,-86.300f,-77.350f,284.000f,-86.400f,-77.200f,
            328.700f,-86.400f,-77.230f,
        };

    }
}
