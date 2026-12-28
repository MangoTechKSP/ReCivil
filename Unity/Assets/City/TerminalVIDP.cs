using System;
using UnityEngine;

namespace ReCivil
{
    // Indira Gandhi International, Delhi. All coordinates are east/north metres.
    // Footprints, gate positions and stand centre lines © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalVIDP : Form
    {
        public const double Lat=28.5556566, Lon=77.0844189;
        public const double OneLat=28.56429008172, OneLon=77.12015202385;
        const float Tau=6.28318530718f;
        const int Cream=0xdfdfd9,Alloy=0xc5c9cb,Stone=0xb9b7af,GlassBlue=0x385962;
        const int Roof=0x9b9faa,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x3b6978,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xe6b548;
        const float Degree=Tau/360f;
        readonly bool near,one;
        readonly float cr,sr;
        TerminalVIDP(Batch target,Vector3 position,float radians,bool detail,bool domestic) : base(target,position,radians) {
            near=detail;one=domestic;
            cr=Mathf.Cos(radians);sr=Mathf.Sin(radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalVIDP(target,origin,radians,detail,false);
            form.Shells();
            form.Three();
            form.Two();
            form.Tower();
            form.Boarding();
        }
        public static void BuildOne(Batch target,Vector3 origin,float radians,bool detail) {
            float c=Mathf.Cos(radians),s=Mathf.Sin(radians);
            var offset=V(3490*c-960*s,0,3490*s+960*c);
            var form=new TerminalVIDP(target,origin-offset,radians,detail,true);
            form.Shells();
            form.One();
            form.Boarding();
        }
        static Vector3 A(float x,float z) {return P(-24.14f+.86269026f*x-.50573266f*z,-89.5f+.50573266f*x+.86269026f*z);}
        static Vector3 B(float x,float z) {return P(283.88f+.79789966f*x+.60279029f*z,359.48f-.60279029f*x+.79789966f*z);}
        static Vector3 D(float x,float z) {return P(3302+.97050647f*x+.24107506f*z,995.3f-.24107506f*x+.97050647f*z);}
        static Vector3 LocalOne(Vector3 p) {
            float x=p.x-3302,z=p.z-995.3f;
            return P(.97050647f*x-.24107506f*z,.24107506f*x+.97050647f*z);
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
        // Skip the shaded public lanes beneath the cantilever, the parking deck
        // and accessory structures in the generic road mask.
        public static RoadFloor OneFloor(Vector2 origin) {return Floor(origin,0,0);}
        public static RoadFloor BridgeFloor(Vector2 origin) {return Floor(origin,12,14);}
        static RoadFloor Floor(Vector2 origin,int first,int last) {
            int i=0;while(Partitions[i]<first)i+=6;
            int j=i;while(j<Partitions.Length&&Partitions[j]<=last)j+=6;
            int start=Partitions[i+1],end=j<Partitions.Length?Partitions[j+1]:Plan.Length/2;
            var polygon=new Vector2[end-start];
            for(int q=0;q<polygon.Length;q++)polygon[q]=new Vector2(Plan[2*(start+q)],Plan[2*(start+q)+1]);
            int[] roof=new int[Partitions[j-1]-Partitions[i+4]];
            for(int q=0;q<roof.Length;q++)roof[q]=Index[Partitions[i+4]+q]-start;
            return new RoadFloor(origin,polygon,roof);
        }
        public static bool Covers(float east,float north) {
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                if(Partitions[shape]>=4)break;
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
        void Passage(Vector3 a,Vector3 b,float span,float lo,float high) {
            var n=Normal(b-a);var offset=n*(span*.5f);
            Top(Y(a-offset,high),Y(b-offset,high),Y(b+offset,high),Y(a+offset,high),Cream,40);
            Wall(Y(a-offset,lo),Y(b-offset,lo),Y(b+offset,lo),Y(a+offset,lo),-Vector3.up,Graphite,41);
            for(int s=-1;s<=1;s+=2) {
                var u=a+s*offset;var v=b+s*offset;
                Band(u,v,s*n,lo,lo+.71f,Silver,41);
                Band(u,v,s*n,lo+.71f,high-.65f,0x476473,18);
                Band(u,v,s*n,high-.65f,high,Cream,41);
                if(!near)continue;
                int bays=Math.Max(1,(int)Math.Round((b-a).magnitude/4.9f));
                for(int i=0;i<bays;i++) {
                    var p=Between(u,v,i/(float)bays)+n*(s*.081f);
                    var q=Between(u,v,(i+1)/(float)bays)+n*(s*.081f);
                    Tube(Y(p,lo+.42f),Y(q,high-.36f),.167f,Alloy);
                    Tube(Y(p,lo+.53f),Y(p,high-.39f),.129f,Cream);
                }
            }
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

        static float Dome(Vector3 p) {
            var q=LocalOne(p);float x=q.x,z=q.z;
            float r=26+Math.Max(x,0)*.371f;
            float pier=16.53f+2.32f*(1-Clamp(Sq(z/r),0,1));
            float g=Clamp((x+.366f*Math.Abs(z+31)-145)/176,0,1);
            float front=22.43f+4.15f*Mathf.Sin(3.141593f*g)+1.92f*g;
            return pier+(front-pier)*S(x,-25,122);
        }
        static readonly float[] Heights={0,16.84f,14.61f,10.3f,0,22.2f,19.46f,18.24f,13.32f,20.61f,11.38f,-.014f};
        static float Level(int k,Vector3 p) {
            if(k==0||k==4)return Dome(p);
            if(k<12)return Heights[k];
            float run;
            if(k==12)run=Math.Min((p-P(610.05f,-278.68f)).magnitude,(p-P(250.3f,101.21f)).magnitude);
            else if(k==13)run=Math.Min((p-P(134.8f,296.95f)).magnitude,(p-P(306.37f,181.46f)).magnitude);
            else run=Math.Min((p-P(3439.26f,609.47f)).magnitude,(p-P(3617.49f,1092.69f)).magnitude);
            return .062f+Math.Min(k==12?8.11f:k==13?6.45f:7.61f,Math.Max(0,run-5)*(k==12?.058f:.071f));
        }
        static Vector3 Lid(int k,Vector3 p){return Y(p,Level(k,p));}
        void Down(Vector3 a,Vector3 b,Vector3 c,int rgb,int style) {
            if(Cross(b-a,c-a)<0)m.Tri(At(a),At(b),At(c),rgb,style);
            else m.Tri(At(a),At(c),At(b),rgb,style);
        }
        static bool Boardwalk(int k,Vector3 p) {
            if(k==12) {
                var q=p-A(0,0);float x=q.x*.86269f+q.z*.505733f;
                return x<135.2f;
            }
            if(k==13)return Vector3.Dot(p-B(0,0),B(0,1)-B(0,0))> -12.2f;
            var s=LocalOne(p);
            return s.z< -40&&s.x<199.9f+.36f*(s.z+250);
        }
        void Shells() {
            for(int i=0;i<Partitions.Length;i+=6) {
                int k=Partitions[i],first=Partitions[i+1];
                if((Point(first).x>2000)!=one)continue;
                int color=k<5?0xa7afb0:k==5?0x999c99:k==11?0xb4b1a9:k>=12?0x696e71:0xb9bcb9;
                for(int j=Partitions[i+4];j<Partitions[i+5];j+=3) {
                    var a=Lid(k,Point(Index[j]));var b=Lid(k,Point(Index[j+1]));var c=Lid(k,Point(Index[j+2]));
                    Tri(a,b,c,color,k>=11?43:40);
                    if(k==4||k==7||k>=12){
                        float dep=k==7?4.61f:k==4?1.18f:1.04f;
                        Down(Up(a,-dep),Up(b,-dep),Up(c,-dep),k==4?0xd5d4cd:0xa5a6a1,43);
                    }
                }
                if(k==11)continue;
                for(int r=Partitions[i+2];r<Partitions[i+3];r++) {
                    int end=Ends[r];var a=Point(end-1);
                    for(int j=first;j<end;j++) {
                        var b=Point(j);var n=-Normal(b-a);
                        if((b-a).sqrMagnitude>.0025f)Skin(k,a,b,n);
                        a=b;
                    }
                    first=end;
                }
            }
            if(!near)return;
            for(int i=0;i<StandPaint.Length;i+=4) {
                if((StandPaint[i]>2000)!=one)continue;
                var a=P(StandPaint[i],StandPaint[i+1]);var b=P(StandPaint[i+2],StandPaint[i+3]);
                Ribbon(Y(a,.015f),Y(b,.015f),.24f,0xe6bb41,42);
                var n=Normal(b-a);
                for(int j=0;j<3;j++){
                    var p=Y(Between(a,b,.025f+j*.08f),.025f);
                    Ribbon(p-n*(2.7f-j*.38f),p+n*(2.7f-j*.38f),.28f,0xf0c546,42);
                }
            }
        }
        void Skin(int k,Vector3 a,Vector3 b,Vector3 n) {
            float span=(b-a).magnitude;var axis=(b-a)/span;
            var u=Lid(k,a);var v=Lid(k,b);
            if(k>=12) {
                Rim(u,v,n,1.04f,0xb3b6af);
                if(near&&Math.Min(u.y,v.y)>1.52f&&!Boardwalk(k,Between(a,b,.5f))) {
                    var r=u-n*.158f;var s=v-n*.158f;
                    Wall(r,s,Up(s,.68f),Up(r,.68f),n,Stone,43);
                    var l=r-n*.26f;var h=s-n*.26f;
                    Wall(l,h,Up(h,.68f),Up(l,.68f),-n,Concrete,43);
                    Top(Up(l,.68f),Up(h,.68f),Up(s,.68f),Up(r,.68f),Cream,43);
                    Tube(Up(r,.71f),Up(s,.71f),.115f,Alloy);
                }
                return;
            }
            if(k==4){Rim(u,v,n,1.18f,Cream);return;}
            if(k>=5||k==3) {
                float lo=k==7?13.63f:-.52f;
                int levels=k==5?6:k==8?3:k==9?5:k==6?4:k==7?1:2;
                float h=(u.y-lo)/levels;
                if(!near) {
                    Band(a,b,n,lo,u.y-1,k==5?0x586064:k==6||k==7?GlassBlue:Teal,18);
                    Band(a,b,n,u.y-1,u.y,Alloy,41);return;
                }
                for(int f=0;f<levels;f++) {
                    float y=lo+f*h,y1=y+h;
                    Band(a,b,n,y,y1-1.27f,k==5?0x535d60:k==3?0x64757a:0x3d6774,18);
                    Band(a,b,n,y1-1.27f,y1,k==8||k==9?0xb69480:Cream,41,.027f);
                    if(k==5)Band(a,b,n,y1-1.47f,y1-1.29f,0x98a2a3,41,.091f);
                }
                int bays=Math.Max(1,(int)(span/(k==5?5.2f:3.21f)));
                for(int i=0;i<bays;i++) {
                    var p=Between(a,b,(i+.45f)/bays);var arm=axis*(k==5?.49f:.101f);
                    Band(p-arm,p+arm,n,lo,u.y,k==5?0xadaca3:Silver,41,.112f);
                }
                return;
            }
            var mid=Between(a,b,.5f);var q=LocalOne(mid);
            float ax=mid.x+24.14f,az=mid.z+89.5f;
            float frontX=ax*.86269026f+az*.50573266f,frontZ=az*.86269026f-ax*.50573266f;
            bool front=k==0?q.x+.367f*Math.Abs(q.z+9)>273:k==1?frontX>132&&Math.Abs(frontZ)<162:
                (mid.x-283.88f)*.60279f+(mid.z-359.48f)*.7979f> -13&&n.z<-.4f;
            float sill=front?.27f:4.12f;
            float crown=k==0?Math.Min(u.y,v.y)-1.73f:u.y-1.2f;
            Band(a,b,n,-.67f,sill,k==2?Stone:0xaaa9a3,43);
            Screen(a,b,n,sill,crown,front?0x517883:k==2?0x525f65:0x344c57,front?2.15f:3.56f,front?2.51f:2.8f);
            if(k==0) {
                Wall(Y(a,crown),Y(b,crown),Up(v,-1.19f),Up(u,-1.19f),n,front?Teal:Silver,front?18:41);
                Rim(u,v,n,1.19f,Cream);
            } else Band(a,b,n,crown,u.y,k==2?0xc9c8bd:0xe0e0db,41);
            if(!front){
                Band(a,b,n,4.15f,4.76f,Cream,41,.127f);
                Band(a,b,n,9.12f,9.98f,0xc1c6c4,41,.119f);
            }
            if(!near||span<2.51f)return;
            int reps=Math.Max(1,(int)Math.Round(span/(front?7.1f:9.31f)));
            for(int i=0;i<reps;i++) {
                var p=Between(a,b,(i+.5f)/reps)+n*.23f;
                Tube(Y(p,sill),Y(p,crown+.07f),front?.201f:.138f,0xced1cf);
                if(front||span/reps<6.5f||i%3!=1)continue;
                var s=p-axis*1.88f;var t=p+axis*1.88f;
                Band(s,t,n,.11f,3.86f,0x6c7273,40);
                Band(s,t,n,2.92f,3.37f,0x37494c,16,.031f);
                for(int h=-1;h<=1;h+=2) {
                    var f=s+axis*(1.88f+h*2.32f)+n*.64f;
                    Tube(f,Y(f,1.22f),.11f,Yellow);
                }
            }
        }

        // Isolated solid strokes keep the fascia readable in unlit clay as well as day colours.
        static string Strokes(char glyph) {
            switch(glyph) {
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
        void Doors(Vector3 center,Vector3 outwards,float h,int index) {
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
            Nameplate(Up(stem,3.63f),outwards,.72f,(index%3+1).ToString(),Yellow);
            for(int j=-1;j<=1;j+=2) {
                var q=p+dir*(4.06f*j)+outwards*1.07f;
                Tube(q,Up(q,1.14f),.118f,0xbfc5c4,6);
                Tube(Up(q,.81f),Up(q,.97f),.13f,0xdb8134,6);
            }
        }

        // Repeated suspended membranes. Each module has a scalloped leading
        // edge, a low throat, a standing seam and a quadripod steel support.
        static Vector3 Sheet(Vector3 start,Vector3 a,Vector3 n,float length,float depth,float y,float t,float s) {
            float tip=Sq(2*s-1);
            float h=y+1.38f*Sq(2*t-1)+.92f*tip+.34f*Mathf.Sin(t*Tau);
            return Y(start+a*(s*length)+n*(depth*t),h);
        }
        void Fabric(Vector3 start,Vector3 end,Vector3 n,float depth,float y,int count,int color,bool posts) {
            float segment=(end-start).magnitude/count;
            var axis=(end-start).normalized;
            int steps=near?6:2,sections=near?4:2;
            for(int i=0;i<count;i++) {
                var p=start+axis*(segment*i);
                for(int k=0;k<steps;k++) {
                    float s0=(float)k/steps,s1=(float)(k+1)/steps;
                    for(int j=0;j<sections;j++) {
                        float t0=(float)j/sections,t1=(float)(j+1)/sections;
                        var v=Sheet(p,axis,n,segment,depth,y,t0,s0);
                        var w=Sheet(p,axis,n,segment,depth,y,t0,s1);
                        var r=Sheet(p,axis,n,segment,depth,y,t1,s0);
                        var q=Sheet(p,axis,n,segment,depth,y,t1,s1);
                        Top(v,w,q,r,color,42);
                        Wall(Up(v,-.136f),Up(w,-.136f),Up(q,-.136f),Up(r,-.136f),-Vector3.up,0xd2c5aa,35);
                        if(j==sections-1){
                            Rim(r,q,n,.178f,Cream);
                            if(near)Tube(r,q,.127f,0xdedcd0,5);
                        }
                        if(j==0)Rim(v,w,-n,.178f,Alloy);
                        if(near&&k==0)Tube(v,r,.189f,0xdadee1,6);
                        if(near&&i==count-1&&k==steps-1)Tube(w,q,.189f,Cream,6);
                    }
                }
                if(!posts)continue;
                var basePoint=p+n*(.48f*depth)+axis*(segment*.5f);
                var hub=Y(basePoint,y-3.62f);
                Tube(Y(basePoint,-.39f),hub,.355f,Cream,near?8:4);
                for(int s=0;s<=1;s++) {
                    var a=Sheet(p,axis,n,segment,depth,y,.1f,s);
                    var b=Sheet(p,axis,n,segment,depth,y,.9f,s);
                    Tube(hub,a,.187f,Alloy);Tube(hub,b,.187f,Alloy);
                    if(near){
                        Tube(Up(hub,-1.81f),Between(hub,a,.43f),.105f,Alloy);
                        Tube(Up(hub,-1.81f),Between(hub,b,.43f),.105f,Alloy);
                    }
                }
            }
        }
        void Cap(Vector3 foot,Vector3 n,int kind,float width=3.2f) {
            float y=Level(kind,foot);
            if(y<2.22f)return;
            var stem=Y(foot,y-1.23f);
            Tube(Up(foot,-.21f),stem,.72f,0xaaa9a3,near?8:4);
            Tube(stem-n*width,stem+n*width,.47f,Concrete);
            if(!near)return;
            for(int s=-1;s<=1;s+=2)Tube(Up(stem,-2.11f),stem+n*(s*width*.78f),.293f,Concrete);
        }
        void Stripe(Vector3 a,Vector3 b,int k,int count) {
            if(!near)return;
            for(int i=0;i<count;i++) {
                var u=Between(a,b,(i+.12f)/count);var v=Between(a,b,(i+.61f)/count);
                Ribbon(Up(Lid(k,u),.06f),Up(Lid(k,v),.06f),.177f,0xeee9d8,42);
            }
        }
        void Crosswalk(Vector3 p,Vector3 n,int k) {
            if(!near)return;
            var a=Normal(n);
            for(int i=-5;i<=5;i++){
                var q=p+n*(i*.98f);
                var b=Up(Lid(k,q),.078f);
                Ribbon(b-a*2.17f,b+a*2.17f,.51f,0xf2eddd,42);
            }
        }

        static float Vault(float x) {return 27-7.92f*Sq((x-62)/198);}
        static Vector3 Arch(float x,float z,float offset=0){return Y(A(x,z),Vault(x)+offset);}
        void Three() {
            var n=(A(1,0)-A(0,0)).normalized;var t=Normal(n);
            int slices=near?30:12;
            // The daylight cuts run up the shallow cylindrical roof and are
            // staggered on either side of the central distribution gallery.
            for(int i=0;i<slices;i++) {
                float x=-134.6f+i*304.5f/slices,z=x+304.5f/slices;
                var a=Arch(x,-156.3f);var b=Arch(z,-156.3f);
                var c=Arch(z,160);var d=Arch(x,160);
                Top(a,b,c,d,0xc9cacc,40);
                Wall(Up(a,-.63f),Up(b,-.63f),Up(c,-.63f),Up(d,-.63f),-Vector3.up,0xe0e0dc,35);
                for(int side=-1;side<=1;side+=2) {
                    var f=side>0?d:a;var g=side>0?c:b;
                    Rim(f,g,t*side,.68f,0xd8dbdb);
                    var p=Up(f-t*(side*1.95f),-.62f);var q=Up(g-t*(side*1.95f),-.62f);
                    Wall(Y(p,16.7f),Y(q,16.7f),q,p,t*side,x< -6?0xa6afb3:0x486a76,x< -6?40:18);
                    if(near){
                        Tube(f,g,.138f,Alloy);
                        Tube(Y(p,16.74f),p,.143f,Cream);
                        if(x<-7)for(int j=0;j<2;j++) {
                            var r=Up(p+t*(side*.16f),-1.02f-j*1.27f);
                            var s=Up(q+t*(side*.16f),-1.02f-j*1.27f);
                            Wall(r,s,Up(s,-.49f),Up(r,-.49f),t*side,0x576570,40);
                        }
                    }
                }
                for(int row=-5;row<=5;row++) {
                    float v=row*27.7f+1;
                    if(x< -117||z>133)continue;
                    float width=row==0?6.4f:3.26f;
                    var left=Arch(x,v-width,.04f);var right=Arch(z,v-width,.04f);
                    var u=Arch(x,v+width,1.06f);var w=Arch(z,v+width,1.06f);
                    Top(left,right,w,u,row==0?0x60818b:0x748994,18);
                    Rim(u,w,t,1.06f,0xb1babe);
                    if(!near)continue;
                    Tube(u,w,.13f,Cream);Tube(left,right,.11f,Cream);
                    Tube(left,u,.13f,Cream);
                    for(int j=1;j<=3;j++) {
                        float r=j*.25f;
                        Ribbon(Up(Between(left,right,r),.04f),Up(Between(u,w,r),.04f),.091f,0xd4dad9);
                    }
                }
            }
            var root=A(133.96f,-154.5f);var end=A(133.96f,158.9f);
            Screen(root,end,n,16.79f,Vault(134)-.59f,0x426570,2.6f,2.7f);
            Screen(A(-131.44f,-158.1f),A(-131.44f,157.64f),-n,16.76f,Vault(-131.44f)-.54f,0x54727a,3.27f,2.3f);
            Rim(Arch(-134.6f,-156.3f),Arch(-134.6f,160),-n,.68f,Alloy);
            Rim(Arch(169.9f,-156.3f),Arch(169.9f,160),n,1.66f,0xe6e6df);
            Band(A(169.93f,-156.3f),A(169.93f,160),n,Vault(169.9f)-3.12f,Vault(169.9f)-1.64f,0xd8dbd8,41);
            Nameplate(Y(A(170.24f,-53),Vault(169.9f)-2.7f),n,2.1f,"TERMINAL 3",0x243b46);
            for(int i=0;i<=18;i++) {
                float z=-151.7f+16.99f*i;
                var a=A(136.67f,z);var foot=Y(a,8.01f);
                var hub=Y(a,14.84f);
                Tube(Up(foot,-8.31f),hub,.591f,0xd9dad5,near?9:5);
                var tip=Arch(164.5f,z,-.64f);
                Tube(hub,Arch(147,z,-.61f),.345f,Cream,5);
                Tube(hub,Arch(131,z,-.55f),.28f,Cream,5);
                if(Math.Abs(z)>10) {
                    var q=A(156.37f,z);
                    var beam=Y(q,14.12f);
                    Tube(Up(q,-.24f),beam,.41f,Cream,near?8:4);
                    Tube(beam,tip,.33f,Cream,6);
                    Tube(beam,Arch(148,z,-.59f),.27f,Cream,6);
                    if(near)for(int s=-1;s<=1;s+=2)Tube(beam,Arch(156.3f,z+7.96f*s,-.61f),.231f,Alloy,5);
                }
                if(!near)continue;
                Tube(hub,tip,.225f,Silver);
                Tube(Arch(133,z,-.69f),Arch(169.7f,z,-2.32f),.18f,Silver);
                for(int j=0;j<6;j++) {
                    float x=134+j*5.75f;
                    var left=Arch(x,z,-.65f);var right=Arch(x+5.75f,z,-.65f);
                    var down=Arch(x+2.875f,z,-2.64f);
                    Tube(left,down,.104f,Silver);Tube(down,right,.104f,Silver);
                    if(j<5)Tube(down,Arch(x+8.625f,z,-2.64f),.119f,Cream);
                }
                if(i<18) {
                    Doors(A(134.31f,z+8.5f),n,8.18f,i);
                    Doors(A(134.31f,z+8.5f),n,.1f,i);
                }
                if(i%2==0&&i>0&&i<18)Cap(A(146.42f,z),n,12,6.8f);
            }
            if(near)for(int j=0;j<17;j++) {
                float z=-137+j*16.99f;
                if(Math.Abs(z)<8)continue;
                var p=A(136.32f,z);
                var a=Y(p-t*2.61f,8.72f);var b=Y(p+t*2.61f,8.72f);
                Deck(a,b,1.18f,.59f,0xd6d0bf,34);
                Deck(Up(a,.18f),Up(b,.18f),.99f,.22f,0x507141,38);
                for(int k=0;k<17;k++){
                    var q=Between(a,b,(k+.5f)/17f);
                    var tip=Up(q,.48f+.09f*Mathf.Sin(k*2+j));
                    var left=Up(q+n*.39f,.16f);var right=Up(q-n*.39f,.16f);
                    Tri(left-t*.25f,left+t*.25f,tip,k%3>0?0xa84139:0xe6a92e,38);
                    Tri(right-t*.25f,right+t*.25f,tip,0x778644,38);
                }
            }
            // Two subsidiary curb shades and the pedestrian connection to parking.
            Fabric(A(173.59f,-147.9f),A(173.59f,110.57f),n,16,18.96f,17,0xe2e2d9,false);
            Fabric(A(194.15f,-137.52f),A(194.15f,98.66f),n,16.75f,18.96f,16,0xdadbd6,false);
            for(int j=0;j<2;j++)for(int i=0;i<(j==0?17:16);i++) {
                float z=j==0?-140.3f+i*15.2f:-130.16f+i*14.76f;
                if(Math.Abs(z)<6.8f)continue;
                var p=A(j==0?181.5f:202.36f,z);var q=Y(p,15.42f);
                Tube(Up(p,-.31f),q,.462f,Alloy,near?7:4);
                for(int s=-1;s<=1;s+=2){
                    Tube(q,Y(p+n*6.7f*s,19.73f),.235f,Cream,5);
                    if(near)Tube(q,Y(p+t*7.5f*s,19.88f),.217f,Alloy);
                }
            }
            for(int i=0;i<5;i++) {
                float z=-18-i*25.46f;
                for(int s=-1;s<=1;s+=2){
                    var p=A(233.11f+4.37f*s,z);
                    Tube(Up(p,-.36f),Y(p,13.81f),.627f,Stone,near?7:4);
                }
            }
            Passage(A(133.19f,-.21f),A(224.55f,.15f),10.45f,13.63f,18.24f);
            for(int i=0;i<11;i++)Cap(A(196.1f+i*22.55f,-222.08f-i*23.12f),t+n*.17f,12,4.2f);
            for(int i=0;i<5;i++)Cap(A(203+i*22.23f,158-i*22.76f),(.71f*t+.71f*n),12,4.6f);
            for(int i=0;i<3;i++){
                float x=137.23f+10.45f*i;
                Stripe(A(x+7.06f,-143),A(x+8.24f,145),12,42);
            }
            for(int k=-1;k<=1;k+=2) {
                var left=A(k<0?-460:-488,k<0?-199:195);
                var right=A(-16,k<0?-198:196);
                var elbow=A(162.73f,k<0?-376:376);
                var endPoint=A(k<0?161.8f:165.1f,k<0?-820:842);
                Pier(left,right,17.8f);Pier(right,elbow,17.8f);Pier(elbow,endPoint,17);
            }
        }
        void Pier(Vector3 a,Vector3 b,float half) {
            var axis=(b-a).normalized;var n=Normal(axis);float length=(b-a).magnitude;
            int bays=Math.Max(1,(int)Math.Round(length/22));
            for(int i=0;i<bays;i++) {
                var p=Y(Between(a,b,(i+.06f)/bays),16.91f);
                if(i%3==1) {
                    var q=p+axis*3.7f;var h=p+axis*9.8f;
                    Deck(Up(q,.92f),Up(h,.92f),3.2f,.98f,0xbdbfbc,40);
                    if(near)for(int s=-1;s<=1;s+=2) {
                        var v=p+axis*(s>0?5.33f:8.21f);
                        Drum(9,.935f,.91f,17.78f,18.01f,0x737f82,41,v.x,v.z);
                    }
                }
                if(!near)continue;
                Ribbon(p-n*half,p+n*half,.115f,0x888e8d);
                for(int j=0;j<3;j++) {
                    var u=p+axis*(4.1f*j);
                    var v=u+n*(half-2.97f);
                    Ribbon(v,v+axis*3.33f,.94f,0x7f9296,18);
                }
            }
        }

        void Two() {
            var east=(B(1,0)-B(0,0)).normalized;var n=-Normal(east);
            // Retain the older triangular building, the shallow orange and
            // white parapet and its much lower, tensioned entrance shelter.
            var a=B(-65.18f,-10.41f);var b=B(66.68f,-10.41f);
            Band(a,b,n,12.27f,16.34f,0xeff0ea,42,.14f);
            Band(a,b,n,16.34f,17.42f,0x29476a,42,.18f);
            for(int s=0;s<2;s++) {
                var left=s==0?a:b-east*12;
                Band(left,left+east*12,n,12.2f,17.45f,0xc9663b,42,.25f);
                Band(left+east*2.4f,left+east*4.1f,n,12.2f,17.45f,0xef9146,42,.29f);
            }
            Nameplate(Y(B(1,-10.94f),13.19f),n,2.43f,"TERMINAL 2",0x344d62);
            Fabric(B(-53.66f,-10.84f),B(66.41f,-10.84f),n,17.12f,12.53f,9,0xd9d8d2,false);
            for(int i=0;i<9;i++) {
                float x=-47.03f+i*13.34f;
                var p=B(x,-13.78f);var q=Y(p,11.31f);
                Tube(Up(p,-.19f),q,.264f,Silver,near?7:4);
                for(int s=-1;s<=1;s+=2) {
                    Tube(q,Y(p+east*(s*6.67f)+n*11.71f,13.97f),.178f,Silver);
                    Tube(q,Y(p+east*(s*6.67f)-n*1.84f,14.53f),.159f,Silver);
                }
                if(i%2==1)Doors(B(x,-10.38f),n,6.55f,i);
                if(i%2==0)Cap(B(x,-29.14f),n,13,5.86f);
            }
            for(int j=0;j<6;j++) {
                float z=3+j*23.7f,half=91.6f-.48f*z;
                var u=Y(B(14-half,z),14.7f);
                var v=Y(B(14+half,z),14.7f);
                Deck(Up(u,.73f),Up(v,.73f),4.22f,.83f,0x858e92,40);
                if(!near)continue;
                for(int k=0;k<15;k++) {
                    var p=Between(u,v,k/15f);
                    Ribbon(Up(p-n*2,.79f),Up(p+n*2,.79f),.17f,0xe0dfd7);
                }
            }
            Stripe(B(-42,-21.71f),B(64,-21.9f),13,18);
            Stripe(B(-43,-35.88f),B(77,-35.88f),13,18);
            Crosswalk(B(7,-21.72f),n,13);Crosswalk(B(7,-35.88f),n,13);
            for(int i=0;i<3;i++) {
                var p=B(-29+i*40,-77.4f);
                Equipment(p.x,p.z,10.33f);
            }
        }

        static Vector3 OneTop(Vector3 p,float offset=0){return Y(p,Dome(p)+offset);}
        // The lanterns are sloped on three sides, with an upstanding shaded
        // north face. Each spring point follows the curvature of its own hall.
        void Light(Vector3 mid,Vector3 u,Vector3 v,float w,float d) {
            var a=OneTop(mid-u*w-v*d,.058f);var b=OneTop(mid+u*w-v*d,.058f);
            var c=OneTop(mid+u*w+v*d,.058f);var e=OneTop(mid-u*w+v*d,.058f);
            var l=OneTop(mid-u*(w*.71f)+v*(d*.22f),1.42f);
            var r=OneTop(mid+u*(w*.71f)+v*(d*.22f),1.42f);
            Top(a,b,r,l,0xdde1df,41);Top(l,r,c,e,0x4d747f,18);
            Tri(a,l,e,0xbfc5c3);Tri(b,r,c,0xb5bdbc);
            if(!near)return;
            Tube(l,r,.111f,Cream);Tube(l,e,.081f,Alloy);Tube(r,c,.081f,Alloy);
            Tube(Between(l,r,.5f),Between(c,e,.5f),.078f,Alloy);
        }
        static Vector3 Diamond(Vector3 hub,Vector3 a,Vector3 b,float x,float z) {
            var p=hub+(a-hub)*x+(b-hub)*z;
            return OneTop(p,.28f+2.25f*(1-x-z)*Mathf.Sin(Mathf.PI*(x+z)));
        }
        void Atrium() {
            var center=D(161.3f,-7.2f);var left=D(307.5f,-56.56f);var right=D(284.4f,5.64f);
            int n=near?16:6;
            for(int i=0;i<n;i++)for(int j=0;j<n-i;j++) {
                var a=Diamond(center,left,right,(float)i/n,(float)j/n);
                var b=Diamond(center,left,right,(float)(i+1)/n,(float)j/n);
                var c=Diamond(center,left,right,(float)i/n,(float)(j+1)/n);
                Tri(a,b,c,(i+j)%2==0?0x769ca5:0x70919e,18);
                if(i+j<n-1) {
                    var d=Diamond(center,left,right,(float)(i+1)/n,(float)(j+1)/n);
                    Tri(b,d,c,0x7899a4,18);
                }
                if(!near)continue;
                Tube(a,b,.122f,Alloy);Tube(a,c,.122f,Cream);Tube(b,c,.106f,Alloy);
            }
        }
        void One() {
            var x=(D(1,0)-D(0,0)).normalized;var z=Normal(x);
            for(int i=0;i<25;i++){
                var p=D(-406+i*16.03f,.006f);
                for(int j=-1;j<=1;j+=2)Light(p+z*(j*9.7f),x,z,2.71f,2.83f);
            }
            for(int i=0;i<9;i++) {
                float u=5+i*15.65f;
                int pairs=1+i/3;
                for(int j=-pairs;j<=pairs;j++)Light(D(u,j*14.16f),x,z,2.79f,3.13f);
            }
            for(int s=-1;s<=1;s+=2) {
                var n=(x+z*(s*.364f)).normalized;var a=Normal(n);
                for(int i=0;i<7;i++) {
                    float t=s<0?-218+i*22.3f:34+i*24.16f;
                    float l=s<0?244.9f+.366f*(t+249):292.5f-.37f*(t+6);
                    var anchor=D(l,t);
                    for(int j=0;j<7;j++) {
                        var p=anchor-n*(11.5f+j*15.48f);
                        if(LocalOne(p).x<141&&Math.Abs(LocalOne(p).z)<68)continue;
                        Light(p,n,a,3.53f,2.64f);
                    }
                }
            }
            Atrium();
            var north=(D(194.7f,213.3f)-D(283.5f,-6.4f)).normalized;
            var south=(D(283.5f,-6.4f)-D(199.7f,-239.9f)).normalized;
            var face=-Normal(north);var incoming=-Normal(south);
            var front=D(283.5f,-6.4f);
            for(int j=0;j<=14;j++) {
                var p=front+north*(8+j*15.64f);var q=front-south*(8+j*16.12f);
                var a=p+face*2.73f;var b=q+incoming*2.73f;
                Tube(Up(a,-.32f),OneTop(a,-1.19f),.713f,Cream,near?10:5);
                Tube(Up(b,-.32f),OneTop(b,-1.19f),.696f,0xdeddd9,near?10:5);
                if(j<14){
                    Doors(p+north*7.82f,face,.17f,j);
                    Doors(q-south*8.06f,incoming,.17f,j);
                    if(j>=3&&j<=11)Doors(q-south*8.06f,incoming,7.71f,j);
                }
                if(!near)continue;
                for(int side=-1;side<=1;side+=2) {
                    Tube(OneTop(a,-4.61f),OneTop(a+north*(side*5.1f),-1.19f),.211f,Silver);
                    Tube(OneTop(b,-5.43f),OneTop(b+south*(side*6.25f),-1.19f),.213f,Alloy);
                }
                if(j>=2&&j<=13) {
                    var spur=b+incoming*22.38f;
                    Tube(OneTop(b,-5.43f),OneTop(spur,-1.13f),.32f,Silver,5);
                    Tube(OneTop(b,-1.52f),OneTop(spur,-1.13f),.181f,Alloy);
                }
            }
            var edge=(D(211.7f,219.4f)-D(314.9f,-58.6f)).normalized;var edgeN=-Normal(edge);
            var sign=OneTop(D(314.9f,-58.6f)+edge*137.47f,.08f)+edgeN*.56f;
            Nameplate(sign,edgeN,2.39f,"TERMINAL 1",0xececdc);
            // The north membrane covers the separate lower collection lanes.
            var p0=D(316.42f,0)-face*16;
            Arrival(p0,north,face);
            var s1=D(231.6f,-220);var s2=D(267.4f,-120);
            for(int j=0;j<=4;j++)Cap(Between(s1,s2,j/4f),incoming,14,4.42f);
            for(int j=0;j<=4;j++) {
                var p=D(332.61f-10.35f*j,13.44f+27.4f*j);
                Cap(p,face,14,3.9f);
            }
            Stripe(D(216.5f,-245.2f),D(263.76f,-111.2f),14,20);
            Stripe(D(231.4f,-243.1f),D(272.7f,-123),14,20);
            Stripe(D(339.1f,19.64f),D(290.1f,150),14,21);
        }

        // Twelve 16.17 m bays. Pair the inverted drainage cones in each bay.
        // The edge chords fly past the membrane, clear of its scalloped cables.
        const float Bay=194f/12;
        static Vector3 Tensile(Vector3 root,Vector3 axis,Vector3 n,float s,float t) {
            float fall=Sq(2*s-1),ridge=Sq(2*t-1);
            float cup=Math.Abs(Math.Abs(t-.5f)-.25f);
            float h=9.68f+2.18f*fall+1.43f*ridge+.421f*Mathf.Cos(2*t*Tau)
                -1.35f*Clamp(1-2.1f*fall-17.6f*cup*cup,0,1);
            float inset=(1-fall)*1.16f;
            return Y(root+axis*(s*Bay)+n*(inset+t*(32-2*inset)),h);
        }
        void Arrival(Vector3 corner,Vector3 axis,Vector3 n) {
            const int bays=12;int cuts=near?8:2,steps=near?12:4;
            for(int i=0;i<bays;i++) {
                var start=corner+axis*(Bay*i);
                for(int k=0;k<cuts;k++) {
                    float s=(float)k/cuts;
                    for(int j=0;j<steps;j++) {
                        float t=(float)j/steps;
                        var a=Tensile(start,axis,n,s,t);var b=Tensile(start,axis,n,s+1f/cuts,t);
                        var c=Tensile(start,axis,n,s+1f/cuts,t+1f/steps);var d=Tensile(start,axis,n,s,t+1f/steps);
                        int upper=(j/3+k/2)%2==0?0xddc3a0:0xe3cbaa;
                        int lower=(j/3+k/2)%2==0?0xdbc1a0:0xe5cbab;
                        Top(a,b,c,d,upper,35);
                        Wall(Up(a,-.084f),Up(b,-.084f),Up(c,-.084f),Up(d,-.084f),-Vector3.up,lower,35);
                        if(!near)continue;
                        if(j==0||j==steps-1)Tube(j==0?a:d,j==0?b:c,.108f,Alloy,5);
                        if(k==cuts/2)Tube(Up(a,.037f),Up(d,.037f),.066f,0xb59e7f);
                        if(j%3==0&&j>0)Tube(Up(a,-.099f),Up(b,-.099f),.059f,0xa88965);
                    }
                }
                for(int row=-1;row<=1;row++) {
                    var p=start+axis*(Bay*.5f)+n*(16+14*row);
                    var hub=Y(p,row==0?6.71f:5.94f);
                    Tube(Up(p,-.23f),hub,.225f,Cream,near?9:4);
                    for(int side=-1;side<=1;side+=2){
                        var tip=Tensile(start,axis,n,side<0?0:1,.5f+row*.417f);
                        Tube(Up(hub,-.21f),tip,.157f,0xd7dbdc,near?6:4);
                        if(!near)continue;
                        var knee=Between(hub,tip,.56f);
                        Tube(Up(hub,-1.31f),knee,.112f,Silver);
                        Tube(Up(knee,-.1f),knee+axis*(side*.15f),.177f,Alloy,6);
                    }
                    if(!near)continue;
                    // The narrow islands separate columns from the collection lanes.
                    var x=Y(p-axis*7.26f,.211f);var z=Y(p+axis*7.26f,.211f);
                    Deck(x,z,1.43f,.26f,0xbab8af,43);
                    for(int q=0;q<14;q++)for(int side=-1;side<=1;side+=2){
                        var u=Between(x,z,q/14f)+n*(side*.733f);var v=Between(x,z,(q+1)/14f)+n*(side*.733f);
                        Rim(u,v,n*side,.26f,q%2==0?0x32393a:0xe9e6d9);
                    }
                    Drum(8,.36f,.34f,.19f,.67f,Concrete,43,p.x,p.z);
                    Drum(8,.24f,.27f,4.51f,4.79f,0x999e9e,41,p.x,p.z);
                    if(row==0) {
                        Tube(hub,Tensile(start,axis,n,.5f,.5f),.166f,Alloy,6);
                        for(int side=-1;side<=1;side+=2){
                            var cup=Tensile(start,axis,n,.5f,.5f+side*.25f);
                            var low=Up(cup,-1.18f);var stem=Up(cup,-.22f);
                            Drum(12,.26f,1.25f,low.y,stem.y,0xd9d5c9,41,low.x,low.z);
                            Drum(12,1.27f,1.28f,stem.y,stem.y+.26f,Cream,41,low.x,low.z);
                            var q=p+n*(side*14);
                            Tube(Y(q,5.91f),low,.156f,Alloy,6);
                            Tube(Up(hub,-.18f),low,.188f,Cream,6);
                            Tube(low,Tensile(start,axis,n,.75f,.5f+.25f*side),.086f,Alloy);
                            Tube(low,Tensile(start,axis,n,.25f,.5f+.25f*side),.086f,Alloy);
                        }
                    }
                }
            }
            for(int i=0;i<=bays;i++) {
                var root=corner+axis*(i*Bay);
                for(int k=0;k<steps;k++) {
                    float s=(float)k/steps,t=(float)(k+1)/steps;
                    var a=Tensile(root,axis,n,0,s);var b=Tensile(root,axis,n,0,t);
                    var chord=Up(a,.87f-.32f*Mathf.Sin(s*Tau*.5f));
                    var next=Up(b,.87f-.32f*Mathf.Sin(t*Tau*.5f));
                    Tube(chord,next,.176f,Cream,near?7:4);
                    if(!near)continue;
                    Tube(a,b,.128f,Alloy,6);
                    Tube(k%2==0?a:chord,k%2==0?next:b,.083f,Silver);
                    if(k%2==0)Tube(a,chord,.089f,Alloy);
                    if(k==0||k==steps-1) {
                        var v=k==0?a:b;var p=k==0?chord:next;
                        var cap=p+n*(k==0?-.78f:.78f)+Vector3.up*.22f;
                        Tube(p,cap,.144f,Cream,6);
                        Tube(v,cap,.082f,Silver);
                    }
                }
                if(!near)continue;
                for(int row=-1;row<=1;row++){
                    var p=Tensile(root,axis,n,0,.5f+row*.417f);
                    var a=Up(p,-1.16f);
                    float sign=i==bays?-1:1;
                    Tube(a,p,.136f,Alloy);
                    if(row!=0)Tube(a,Y(root+n*(16+row*8)+axis*(sign*Bay*.5f),7.09f),.144f,Silver);
                    Tube(a-axis*.59f,a+axis*.59f,.15f,0xe2e3dc);
                }
            }
        }

        // The two principal axes of the HOK shaft change in opposite
        // directions. The opaque, faceted side screens stop below the cab.
        static readonly Vector3 Centre=P(777.275f,54.736f);
        static Vector3 Shaft(float h,float a,float pad=0) {
            float r=Clamp(h/81,0,1);
            float s=(8.14f-2.7f*r+.88f*Sq(r)+pad)*Mathf.Cos(a);
            float t=(5.1f+3.42f*r+pad)*Mathf.Sin(a);
            return Centre+V(.9681f*s+.2504f*t,h,-.2504f*s+.9681f*t);
        }
        void Tower() {
            int n=near?32:14;
            int tiers=near?12:4;
            for(int i=0;i<n;i++) {
                float a=Tau*i/n,b=Tau*(i+1)/n;
                bool solid=Math.Abs(Mathf.Cos((a+b)*.5f))<.64f;
                for(int j=0;j<tiers;j++) {
                    float h=-.45f+81.15f*j/tiers,u=-.45f+81.15f*(j+1)/tiers;
                    var p=Shaft(h,a);var q=Shaft(h,b);var x=Shaft(u,a);var y=Shaft(u,b);
                    var normal=Flat((p+q)*.5f-Centre).normalized;
                    Wall(p,q,y,x,normal,solid?0xd2cabb:0x366371,solid?34:18);
                    if(!near)continue;
                    if(solid) {
                        var m=Shaft((h+u)*.5f,(a+b)*.5f,.49f);
                        var l=Up(p+normal*.07f,.05f);var r=Up(q+normal*.07f,.05f);
                        var f=x+normal*.07f;var g=y+normal*.07f;
                        Facet(l,r,m,normal,0xc6bdb0);
                        Facet(r,g,m,normal,0xe2d9ce);
                        Facet(g,f,m,normal,0xefe9df);
                        Facet(f,l,m,normal,0xd2cabc);
                    } else {
                        Tube(p+normal*.1f,x+normal*.1f,.116f,Alloy);
                        Tube(q+normal*.09f,p+normal*.09f,.157f,0x93a09f);
                    }
                }
            }
            float[] levels={78.6f,81.33f,82.1f,84.91f,85.43f,89.95f,90.46f,91.64f,92.18f,97.45f,98.13f,99.81f,100.26f,101.48f,102};
            float[] radii={7.36f,8.58f,8.62f,8.94f,9.17f,10.36f,10.42f,9.73f,9.78f,11.41f,11.47f,11.29f,11.64f,9.5f,9.22f};
            for(int j=0;j<levels.Length-1;j++) {
                bool glass=j==2||j==4||j==8||j==10;
                Drum(n,radii[j],radii[j+1],levels[j],levels[j+1],glass?0x27515e:j==5||j==9?0x414d54:Silver,glass?18:41,Centre.x,Centre.z);
                if(glass&&near)for(int k=0;k<n;k++) {
                    var dir=Polar(1,0,Tau*k/n);
                    Tube(Y(Centre+dir*(radii[j]+.05f),levels[j]),Y(Centre+dir*(radii[j+1]+.05f),levels[j+1]),.111f,0x718788);
                }
            }
            if(near)for(int k=0;k<n;k++) {
                var p=Centre+Polar(10.87f,0,Tau*k/n);
                var q=Centre+Polar(10.87f,0,Tau*(k+1)/n);
                Tube(Y(p,100.19f),Y(p,101.49f),.056f,Silver);
                Tube(Y(p,101.49f),Y(q,101.49f),.075f,Alloy);
            }
            Passage(P(777.52f,59.5f),P(782.8f,76.55f),5.7f,5.08f,9.48f);
            if(!near)return;
            for(int i=0;i<7;i++){
                var p=P(835.61f+i*11.15f,43.25f-i*2.82f);
                Tube(Y(p,20.51f),Y(p,24.69f+(i%3)*1.03f),.14f,Silver);
                Equipment(p.x,p.z-9.48f,20.65f);
            }
        }
        void Facet(Vector3 a,Vector3 b,Vector3 c,Vector3 n,int rgb) {
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),n)>0)m.Tri(At(a),At(b),At(c),rgb,41);
            else m.Tri(At(a),At(c),At(b),rgb,41);
        }

        void Boarding() {
            for(int i=0;i<Forks.Length;i+=6) {
                if((Forks[i]>2000)!=one)continue;
                var a=P(Forks[i],Forks[i+1]);var l=P(Forks[i+2],Forks[i+3]);var r=P(Forks[i+4],Forks[i+5]);
                var b=(l+r)*.5f;var d=(b-a).normalized;var n=Normal(d);
                float span=(l-r).magnitude*.5f+1.85f;
                var v=Y(a-d*1.48f,9.46f);var w=Y(b+d*.57f,9.46f);
                Top(v-n*2.31f,v+n*2.31f,w+n*span,w-n*span,0xb4bcc4,40);
                Wall(Y(v-n*2.31f,5.12f),Y(v+n*2.31f,5.12f),Y(w+n*span,5.12f),Y(w-n*span,5.12f),-Vector3.up,Graphite,41);
                for(int s=-1;s<=1;s+=2) {
                    var p=v+n*(s*2.31f);var q=w+n*(s*span);
                    Screen(p,q,n*s,5.12f,9.46f,GlassBlue,3.11f,1.45f);
                }
                Band(w-n*span,w+n*span,d,5.12f,9.46f,0x506a70,16);
                Tube(Y(b,-.31f),Y(b,5.36f),.86f,Stone,6);
            }
            // Stand lines determine the direction of parked passenger bridges. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                if((Gates[k]>2000)!=one)continue;
                int mask=(int)Gates[k+4];
                bool arm=(mask&2)!=0,branch=(mask&4)!=0;
                int guard=0xc8cbcb,panels=one?0x496469:0x9e422a;
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var axis=(b-a).normalized;var side=Normal(axis);
                var width=side*(arm?1.57f:2.03f);
                const float lift=0;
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
                    continue;
                }
                var ridgeA=Up(u,arm?.18f:.27f);var ridgeB=Up(v,arm?.18f:.27f);
                for(int s=-1;s<=1;s+=2) {
                    Vector3 x=u+s*width,z=v+s*width,n=side*s;
                    Top(x,z,ridgeB,ridgeA,arm?0xd2d4cf:0xb4bcc4,40);
                    Wall(x,z,Y(z,lo),Y(x,lo),n,arm?panels:0x5a6872,arm&&!one?42:16);
                    x+=n*.07f;z+=n*.07f;
                    Wall(x,z,Up(z,-.6f),Up(x,-.6f),n,guard,41);
                    Wall(Y(x,lo),Y(z,lo),Y(z,lo+.63f),Y(x,lo+.63f),n,Cream,41);
                    if(arm) {
                        // Telescoping sleeve and the two joints between sections.
                        var p=Between(x,z,.46f)+n*.08f;
                        var r=z+n*.08f;
                        Wall(Up(p,-.52f),Up(r,-.52f),Y(r,lo+.54f),Y(p,lo+.54f),n,one?0x668493:0xb7462d,one?16:42);
                        for(int j=0;j<2;j++) {
                            var o=Between(p,r,j*.52f)+n*.065f;var e=o+axis*.35f;
                            Wall(o,e,Y(e,lo),Y(o,lo),n,guard,41);
                        }
                        Wall(Up(x,-1.08f)+n*.16f,Up(z,-1.08f)+n*.16f,Up(z,-1.34f)+n*.16f,
                            Up(x,-1.34f)+n*.16f,n,0xb6c2bf,41);
                        continue;
                    }
                    int bays=Math.Max(1,(int)Math.Round((u-v).magnitude/8));
                    var lower=Y(x+n*.066f,7.44f+lift);var upper=Y(z+n*.066f,7.44f+lift);
                    Wall(lower,upper,Up(upper,.36f),Up(lower,.36f),n,0xb8c4c0,41);
                    for(int j=0;j<bays;j++) {
                        var p=Between(x,z,j/(float)bays);var l=Between(x,z,(j+1f)/bays);
                        var foot=Y(p,lo+.4f);var upperEnd=Up(l,-.53f);var d=axis*.195f;
                        Wall(foot,foot+d,upperEnd+d,upperEnd,n,0xc5ccca,41);
                        Wall(foot,foot+d,p+d,p,n,0xe0e3de,41);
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
                        var foot=Between(a,b,.61f);
                        Tube(Y(foot,-.2f),Y(foot,lo+.14f),.66f,Stone,5);
                    }
                    if(branch) {
                        Tube(Y(b,-.3f),Y(b,lo+.63f),.81f,Stone,5);
                        Junction(b,lo-.14f,h+.53f,2.48f,false);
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



        // OSM rings and constrained roof tessellation, rotated into the airport frame.
        static readonly float[] Plan={
            3310.735f,1020.220f,3301.670f,1022.455f,3292.600f,1024.690f,3283.535f,1026.925f,3274.470f,1029.160f,
            3265.400f,1031.400f,3256.335f,1033.635f,3247.270f,1035.870f,3238.200f,1038.105f,3229.135f,1040.340f,
            3220.070f,1042.575f,3211.000f,1044.810f,3201.935f,1047.045f,3192.870f,1049.280f,3183.800f,1051.520f,
            3174.735f,1053.755f,3165.670f,1055.990f,3156.600f,1058.225f,3147.535f,1060.460f,3138.470f,1062.695f,
            3129.400f,1064.930f,3120.335f,1067.165f,3111.270f,1069.400f,3102.200f,1071.640f,3093.135f,1073.875f,
            3084.070f,1076.110f,3075.000f,1078.345f,3065.935f,1080.580f,3056.870f,1082.815f,3047.800f,1085.050f,
            3038.735f,1087.285f,3029.670f,1089.520f,3020.600f,1091.760f,3011.535f,1093.995f,3002.470f,1096.230f,
            2993.400f,1098.465f,2984.335f,1100.700f,2975.270f,1102.935f,2966.200f,1105.170f,2957.135f,1107.405f,
            2948.070f,1109.640f,2939.000f,1111.880f,2929.935f,1114.115f,2920.870f,1116.350f,2911.800f,1118.585f,
            2902.735f,1120.820f,2900.700f,1112.685f,2898.670f,1104.555f,2896.635f,1096.420f,2894.600f,1088.285f,
            2892.570f,1080.155f,2890.535f,1072.020f,2899.590f,1069.715f,2908.640f,1067.410f,2917.695f,1065.105f,
            2926.750f,1062.800f,2935.800f,1060.500f,2944.855f,1058.195f,2953.910f,1055.890f,2962.960f,1053.585f,
            2972.015f,1051.280f,2981.070f,1048.975f,2990.120f,1046.670f,2999.175f,1044.365f,3008.230f,1042.060f,
            3017.280f,1039.760f,3026.335f,1037.455f,3035.390f,1035.150f,3044.440f,1032.845f,3053.495f,1030.540f,
            3062.550f,1028.235f,3071.600f,1025.930f,3080.655f,1023.625f,3089.710f,1021.320f,3098.760f,1019.020f,
            3107.815f,1016.715f,3116.870f,1014.410f,3125.920f,1012.105f,3134.975f,1009.800f,3144.030f,1007.495f,
            3153.080f,1005.190f,3162.135f,1002.885f,3171.190f,1000.580f,3180.240f,998.280f,3189.295f,995.975f,
            3198.350f,993.670f,3207.400f,991.365f,3216.455f,989.060f,3225.510f,986.755f,3234.560f,984.450f,
            3243.615f,982.145f,3252.670f,979.840f,3261.720f,977.540f,3270.775f,975.235f,3279.830f,972.930f,
            3288.880f,970.625f,3297.935f,968.320f,3305.000f,963.360f,3312.060f,958.395f,3319.125f,953.435f,
            3326.185f,948.470f,3333.250f,943.510f,3340.310f,938.545f,3347.375f,933.585f,3354.435f,928.620f,
            3349.035f,920.920f,3356.315f,915.920f,3363.595f,910.920f,3370.875f,905.920f,3378.155f,900.920f,
            3385.435f,895.920f,3389.035f,901.420f,3396.335f,896.270f,3403.635f,891.120f,3405.135f,893.420f,
            3411.035f,889.270f,3416.935f,885.120f,3411.800f,877.525f,3406.665f,869.935f,3401.530f,862.340f,
            3396.390f,854.750f,3391.255f,847.155f,3386.120f,839.565f,3380.985f,831.970f,3375.850f,824.375f,
            3370.715f,816.785f,3365.580f,809.190f,3360.440f,801.600f,3355.305f,794.005f,3350.170f,786.415f,
            3345.035f,778.820f,3352.780f,773.450f,3360.525f,768.080f,3368.270f,762.710f,3376.015f,757.340f,
            3383.760f,751.970f,3391.500f,746.600f,3399.245f,741.230f,3406.990f,735.860f,3414.735f,730.490f,
            3422.480f,725.120f,3430.225f,719.750f,3437.970f,714.380f,3443.065f,722.025f,3448.165f,729.665f,
            3453.260f,737.310f,3458.360f,744.955f,3463.455f,752.595f,3468.555f,760.240f,3473.650f,767.880f,
            3478.750f,775.525f,3483.845f,783.170f,3488.940f,790.810f,3494.040f,798.455f,3499.135f,806.100f,
            3504.235f,813.740f,3509.330f,821.385f,3514.430f,829.025f,3519.525f,836.670f,3524.625f,844.315f,
            3529.720f,851.955f,3534.815f,859.600f,3539.915f,867.245f,3545.010f,874.885f,3550.110f,882.530f,
            3555.205f,890.170f,3560.305f,897.815f,3565.400f,905.460f,3570.500f,913.100f,3575.595f,920.745f,
            3574.270f,930.130f,3572.940f,939.510f,3571.615f,948.895f,3570.285f,958.280f,3568.960f,967.660f,
            3567.630f,977.045f,3566.305f,986.430f,3564.975f,995.810f,3563.650f,1005.195f,3562.320f,1014.580f,
            3560.995f,1023.960f,3559.665f,1033.345f,3558.340f,1042.730f,3557.010f,1052.115f,3555.685f,1061.495f,
            3554.355f,1070.880f,3553.030f,1080.265f,3551.700f,1089.645f,3550.375f,1099.030f,3549.045f,1108.415f,
            3547.720f,1117.795f,3546.390f,1127.180f,3545.065f,1136.565f,3543.735f,1145.945f,3542.410f,1155.330f,
            3533.340f,1154.375f,3524.270f,1153.420f,3515.200f,1152.465f,3506.130f,1151.510f,3497.060f,1150.555f,
            3487.985f,1149.595f,3478.915f,1148.640f,3469.845f,1147.685f,3460.775f,1146.730f,3451.705f,1145.775f,
            3442.635f,1144.820f,3443.665f,1136.050f,3444.695f,1127.280f,3445.725f,1118.510f,3446.760f,1109.745f,
            3447.790f,1100.975f,3448.820f,1092.205f,3449.850f,1083.435f,3450.880f,1074.665f,3451.910f,1065.895f,
            3452.945f,1057.130f,3453.975f,1048.360f,3455.005f,1039.590f,3456.035f,1030.820f,3450.435f,1030.320f,
            3449.635f,1036.420f,3440.375f,1035.340f,3431.115f,1034.260f,3421.855f,1033.180f,3412.595f,1032.100f,
            3403.335f,1031.020f,3394.075f,1029.940f,3384.815f,1028.860f,3375.555f,1027.780f,3366.295f,1026.700f,
            3357.035f,1025.620f,3347.775f,1024.540f,3338.515f,1023.460f,3329.255f,1022.380f,3319.995f,1021.300f,
            2893.000f,1081.875f,2893.000f,1076.635f,2893.000f,1071.395f,2903.000f,1120.755f,2903.000f,1112.105f,
            2903.000f,1077.495f,2903.000f,1068.845f,2903.000f,1086.150f,2903.000f,1094.800f,2903.000f,1103.450f,
            2913.000f,1118.290f,2913.000f,1109.625f,2913.000f,1074.965f,2913.000f,1066.300f,2913.000f,1092.295f,
            2913.000f,1100.960f,2913.000f,1083.630f,2923.000f,1115.825f,2923.000f,1107.145f,2923.000f,1072.435f,
            2923.000f,1063.755f,2923.000f,1089.790f,2923.000f,1098.470f,2923.000f,1081.110f,2933.000f,1113.360f,
            2933.000f,1104.670f,2933.000f,1069.900f,2933.000f,1061.210f,2933.000f,1087.285f,2933.000f,1095.975f,
            2933.000f,1078.595f,2943.000f,1110.890f,2943.000f,1102.185f,2943.000f,1067.370f,2943.000f,1058.665f,
            2943.000f,1084.780f,2943.000f,1093.480f,2943.000f,1076.075f,2953.000f,1108.425f,2953.000f,1099.710f,
            2953.000f,1064.835f,2953.000f,1056.120f,2953.000f,1090.990f,2953.000f,1082.275f,2953.000f,1073.555f,
            2963.000f,1105.960f,2963.000f,1097.230f,2963.000f,1062.305f,2963.000f,1053.575f,2963.000f,1088.500f,
            2963.000f,1079.770f,2963.000f,1071.035f,2973.000f,1103.495f,2973.000f,1094.750f,2973.000f,1059.775f,
            2973.000f,1051.030f,2973.000f,1086.005f,2973.000f,1068.520f,2973.000f,1077.260f,2983.000f,1101.030f,
            2983.000f,1092.275f,2983.000f,1057.240f,2983.000f,1048.485f,2983.000f,1083.515f,2983.000f,1066.000f,
            2983.000f,1074.760f,2993.000f,1098.565f,2993.000f,1089.795f,2993.000f,1054.705f,2993.000f,1045.935f,
            2993.000f,1081.020f,2993.000f,1063.480f,2993.000f,1072.250f,3003.000f,1096.100f,3003.000f,1087.315f,
            3003.000f,1052.175f,3003.000f,1043.390f,3003.000f,1060.960f,3003.000f,1078.530f,3003.000f,1069.745f,
            3013.000f,1093.635f,3013.000f,1084.840f,3013.000f,1049.650f,3013.000f,1040.850f,3013.000f,1067.240f,
            3013.000f,1076.040f,3013.000f,1058.445f,3023.000f,1091.165f,3023.000f,1082.355f,3023.000f,1047.115f,
            3023.000f,1038.305f,3023.000f,1064.735f,3023.000f,1073.545f,3023.000f,1055.925f,3033.000f,1088.700f,
            3033.000f,1079.875f,3033.000f,1044.585f,3033.000f,1035.760f,3033.000f,1062.230f,3033.000f,1071.055f,
            3033.000f,1053.405f,3043.000f,1086.235f,3043.000f,1077.400f,3043.000f,1042.050f,3043.000f,1033.210f,
            3043.000f,1059.720f,3043.000f,1068.560f,3043.000f,1050.885f,3053.000f,1083.770f,3053.000f,1074.920f,
            3053.000f,1039.515f,3053.000f,1030.665f,3053.000f,1066.070f,3053.000f,1057.220f,3053.000f,1048.365f,
            3063.000f,1081.305f,3063.000f,1072.440f,3063.000f,1036.985f,3063.000f,1028.120f,3063.000f,1063.575f,
            3063.000f,1054.715f,3063.000f,1045.850f,3073.000f,1078.840f,3073.000f,1069.960f,3073.000f,1034.455f,
            3073.000f,1025.575f,3073.000f,1061.085f,3073.000f,1043.330f,3073.000f,1052.210f,3083.000f,1076.375f,
            3083.000f,1067.485f,3083.000f,1031.920f,3083.000f,1023.030f,3083.000f,1058.595f,3083.000f,1040.810f,
            3083.000f,1049.700f,3093.000f,1073.910f,3093.000f,1065.005f,3093.000f,1029.390f,3093.000f,1020.485f,
            3093.000f,1056.100f,3093.000f,1038.295f,3093.000f,1047.200f,3103.000f,1062.525f,3103.000f,1071.440f,
            3103.000f,1026.855f,3103.000f,1017.940f,3103.000f,1035.775f,3103.000f,1053.605f,3103.000f,1044.690f,
            3113.000f,1068.975f,3113.000f,1060.045f,3113.000f,1024.325f,3113.000f,1015.395f,3113.000f,1042.185f,
            3113.000f,1051.115f,3113.000f,1033.255f,3123.000f,1066.510f,3123.000f,1057.565f,3123.000f,1021.795f,
            3123.000f,1012.850f,3123.000f,1039.680f,3123.000f,1048.625f,3123.000f,1030.735f,3133.000f,1064.045f,
            3133.000f,1055.090f,3133.000f,1019.260f,3133.000f,1010.305f,3133.000f,1037.175f,3133.000f,1046.130f,
            3133.000f,1028.220f,3143.000f,1061.580f,3143.000f,1052.610f,3143.000f,1016.725f,3143.000f,1007.755f,
            3143.000f,1043.640f,3143.000f,1034.670f,3143.000f,1025.695f,3153.000f,1059.115f,3153.000f,1050.130f,
            3153.000f,1014.195f,3153.000f,1005.210f,3153.000f,1041.145f,3153.000f,1032.160f,3153.000f,1023.180f,
            3163.000f,1056.650f,3163.000f,1047.655f,3163.000f,1011.665f,3163.000f,1002.665f,3163.000f,1038.655f,
            3163.000f,1029.660f,3163.000f,1020.660f,3173.000f,1054.185f,3173.000f,1045.175f,3173.000f,1009.130f,
            3173.000f,1000.120f,3173.000f,1036.165f,3173.000f,1018.140f,3173.000f,1027.150f,3183.000f,1051.715f,
            3183.000f,1042.690f,3183.000f,1006.600f,3183.000f,997.575f,3183.000f,1033.670f,3183.000f,1015.620f,
            3183.000f,1024.645f,3193.000f,1049.250f,3193.000f,1040.215f,3193.000f,1004.065f,3193.000f,995.030f,
            3193.000f,1013.105f,3193.000f,1031.175f,3193.000f,1022.140f,3203.000f,1046.780f,3203.000f,1037.730f,
            3203.000f,1001.535f,3203.000f,992.485f,3203.000f,1019.635f,3203.000f,1028.680f,3203.000f,1010.585f,
            3213.000f,1044.315f,3213.000f,1035.255f,3213.000f,999.005f,3213.000f,989.940f,3213.000f,1017.130f,
            3213.000f,1026.190f,3213.000f,1008.065f,3223.000f,1041.855f,3223.000f,1032.780f,3223.000f,996.470f,
            3223.000f,987.395f,3223.000f,1014.625f,3223.000f,1023.700f,3223.000f,1005.550f,3233.000f,1039.385f,
            3233.000f,1030.295f,3233.000f,993.935f,3233.000f,984.845f,3233.000f,1012.115f,3233.000f,1021.205f,
            3233.000f,1003.025f,3243.000f,1036.920f,3243.000f,1027.815f,3243.000f,991.405f,3243.000f,982.300f,
            3243.000f,1018.715f,3243.000f,1009.610f,3243.000f,1000.505f,3253.000f,1034.455f,3253.000f,1025.340f,
            3253.000f,988.870f,3253.000f,979.755f,3253.000f,1016.220f,3253.000f,1007.105f,3253.000f,997.990f,
            3263.000f,1031.990f,3263.000f,1022.860f,3263.000f,986.345f,3263.000f,977.215f,3263.000f,1013.730f,
            3263.000f,995.475f,3263.000f,1004.605f,3273.000f,1029.525f,3273.000f,1020.385f,3273.000f,983.815f,
            3273.000f,974.670f,3273.000f,1011.240f,3273.000f,992.955f,3273.000f,1002.100f,3283.000f,1027.055f,
            3283.000f,1017.900f,3283.000f,981.280f,3283.000f,972.125f,3283.000f,1008.745f,3283.000f,990.435f,
            3283.000f,999.590f,3293.000f,1015.420f,3293.000f,1024.590f,3293.000f,978.745f,3293.000f,969.575f,
            3293.000f,987.915f,3293.000f,1006.250f,3293.000f,997.085f,3303.000f,1022.125f,3303.000f,1012.565f,
            3303.000f,974.325f,3303.000f,964.765f,3303.000f,993.445f,3303.000f,1003.005f,3303.000f,983.885f,
            3313.000f,1020.485f,3313.000f,1011.520f,3313.000f,966.700f,3313.000f,957.735f,3313.000f,1002.555f,
            3313.000f,993.590f,3313.000f,975.665f,3313.000f,984.630f,3323.000f,959.580f,3323.000f,968.445f,
            3323.000f,1021.650f,3323.000f,1012.785f,3323.000f,950.710f,3323.000f,977.315f,3323.000f,1003.915f,
            3323.000f,986.180f,3323.000f,995.050f,3333.000f,953.575f,3333.000f,1022.815f,3333.000f,1012.925f,
            3333.000f,943.685f,3333.000f,963.470f,3333.000f,1003.035f,3333.000f,983.250f,3333.000f,993.140f,
            3333.000f,973.360f,3343.000f,1023.985f,3343.000f,1014.280f,3343.000f,946.360f,3343.000f,936.655f,
            3343.000f,956.060f,3343.000f,1004.580f,3343.000f,965.765f,3343.000f,994.875f,3343.000f,975.470f,
            3343.000f,985.170f,3353.000f,939.180f,3353.000f,948.735f,3353.000f,1025.150f,3353.000f,1015.600f,
            3353.000f,929.630f,3353.000f,958.285f,3353.000f,1006.045f,3353.000f,967.840f,3353.000f,996.495f,
            3353.000f,977.390f,3353.000f,986.940f,3353.000f,926.575f,3353.000f,918.195f,3353.000f,781.950f,
            3353.000f,790.600f,3353.000f,773.295f,3363.000f,1026.315f,3363.000f,1016.735f,3363.000f,920.910f,
            3363.000f,911.330f,3363.000f,940.075f,3363.000f,949.660f,3363.000f,1007.150f,3363.000f,997.570f,
            3363.000f,930.495f,3363.000f,959.240f,3363.000f,987.985f,3363.000f,968.825f,3363.000f,978.405f,
            3363.000f,795.625f,3363.000f,805.380f,3363.000f,776.120f,3363.000f,766.365f,3363.000f,785.875f,
            3373.000f,1027.480f,3373.000f,1018.015f,3373.000f,913.925f,3373.000f,904.460f,3373.000f,923.385f,
            3373.000f,1008.555f,3373.000f,932.850f,3373.000f,999.090f,3373.000f,942.310f,3373.000f,989.630f,
            3373.000f,951.775f,3373.000f,980.165f,3373.000f,961.240f,3373.000f,970.700f,3373.000f,811.485f,
            3373.000f,820.160f,3373.000f,768.105f,3373.000f,759.430f,3373.000f,776.780f,3373.000f,802.810f,
            3373.000f,785.455f,3373.000f,794.135f,3383.000f,906.950f,3383.000f,916.315f,3383.000f,1028.650f,
            3383.000f,1019.290f,3383.000f,897.590f,3383.000f,925.675f,3383.000f,1009.925f,3383.000f,935.035f,
            3383.000f,1000.565f,3383.000f,944.395f,3383.000f,991.205f,3383.000f,953.760f,3383.000f,981.845f,
            3383.000f,963.120f,3383.000f,972.480f,3383.000f,825.790f,3383.000f,834.950f,3383.000f,761.655f,
            3383.000f,752.495f,3383.000f,816.625f,3383.000f,779.980f,3383.000f,770.820f,3383.000f,789.140f,
            3383.000f,807.465f,3383.000f,798.305f,3393.000f,1029.815f,3393.000f,1020.445f,3393.000f,907.995f,
            3393.000f,898.625f,3393.000f,1011.075f,3393.000f,1001.705f,3393.000f,917.365f,3393.000f,992.330f,
            3393.000f,926.735f,3393.000f,982.960f,3393.000f,936.110f,3393.000f,973.590f,3393.000f,945.480f,
            3393.000f,964.220f,3393.000f,954.850f,3393.000f,849.735f,3393.000f,840.265f,3393.000f,755.030f,
            3393.000f,745.560f,3393.000f,830.795f,3393.000f,764.500f,3393.000f,821.325f,3393.000f,773.970f,
            3393.000f,811.855f,3393.000f,783.440f,3393.000f,802.385f,3393.000f,792.910f,3403.000f,901.530f,
            3403.000f,1030.980f,3403.000f,1021.020f,3403.000f,891.570f,3403.000f,911.485f,3403.000f,1011.065f,
            3403.000f,921.445f,3403.000f,1001.105f,3403.000f,931.400f,3403.000f,991.150f,3403.000f,941.360f,
            3403.000f,981.190f,3403.000f,951.315f,3403.000f,971.235f,3403.000f,961.275f,3403.000f,864.515f,
            3403.000f,854.830f,3403.000f,748.310f,3403.000f,738.625f,3403.000f,757.995f,3403.000f,845.145f,
            3403.000f,767.675f,3403.000f,777.360f,3403.000f,835.465f,3403.000f,787.045f,3403.000f,825.780f,
            3403.000f,796.730f,3403.000f,816.095f,3403.000f,806.410f,3413.000f,1022.530f,3413.000f,1032.145f,
            3413.000f,897.505f,3413.000f,887.890f,3413.000f,1012.910f,3413.000f,907.125f,3413.000f,1003.295f,
            3413.000f,916.740f,3413.000f,993.675f,3413.000f,926.360f,3413.000f,984.060f,3413.000f,935.975f,
            3413.000f,974.445f,3413.000f,945.590f,3413.000f,964.825f,3413.000f,955.210f,3413.000f,879.300f,
            3413.000f,869.460f,3413.000f,741.535f,3413.000f,731.695f,3413.000f,859.620f,3413.000f,761.215f,
            3413.000f,751.375f,3413.000f,771.055f,3413.000f,849.780f,3413.000f,780.895f,3413.000f,839.940f,
            3413.000f,790.735f,3413.000f,830.100f,3413.000f,800.575f,3413.000f,820.260f,3413.000f,810.420f,
            3423.000f,893.970f,3423.000f,1023.360f,3423.000f,1033.315f,3423.000f,734.715f,3423.000f,724.760f,
            3423.000f,884.015f,3423.000f,903.920f,3423.000f,1013.410f,3423.000f,874.060f,3423.000f,913.875f,
            3423.000f,1003.455f,3423.000f,744.665f,3423.000f,754.620f,3423.000f,864.105f,3423.000f,923.830f,
            3423.000f,993.500f,3423.000f,764.575f,3423.000f,774.525f,3423.000f,933.780f,3423.000f,983.550f,
            3423.000f,784.480f,3423.000f,854.155f,3423.000f,943.735f,3423.000f,953.690f,3423.000f,973.595f,
            3423.000f,794.435f,3423.000f,804.385f,3423.000f,963.640f,3423.000f,814.340f,3423.000f,844.200f,
            3423.000f,824.295f,3423.000f,834.245f,3433.000f,727.720f,3433.000f,737.615f,3433.000f,1024.585f,
            3433.000f,1034.480f,3433.000f,717.825f,3433.000f,747.510f,3433.000f,1014.690f,3433.000f,757.405f,
            3433.000f,1004.795f,3433.000f,767.300f,3433.000f,994.900f,3433.000f,777.200f,3433.000f,985.005f,
            3433.000f,787.095f,3433.000f,975.105f,3433.000f,796.990f,3433.000f,965.210f,3433.000f,806.885f,
            3433.000f,955.315f,3433.000f,816.780f,3433.000f,945.420f,3433.000f,826.675f,3433.000f,935.525f,
            3433.000f,836.570f,3433.000f,925.630f,3433.000f,846.465f,3433.000f,915.735f,3433.000f,856.360f,
            3433.000f,905.840f,3433.000f,866.255f,3433.000f,895.945f,3433.000f,876.155f,3433.000f,886.050f,
            3443.000f,721.925f,3443.000f,1035.645f,3443.000f,1025.840f,3443.000f,731.730f,3443.000f,741.535f,
            3443.000f,1006.235f,3443.000f,1016.040f,3443.000f,751.335f,3443.000f,996.430f,3443.000f,761.140f,
            3443.000f,986.625f,3443.000f,770.945f,3443.000f,976.825f,3443.000f,780.750f,3443.000f,967.020f,
            3443.000f,790.550f,3443.000f,957.215f,3443.000f,800.355f,3443.000f,947.410f,3443.000f,810.160f,
            3443.000f,937.610f,3443.000f,819.965f,3443.000f,927.805f,3443.000f,829.765f,3443.000f,918.000f,
            3443.000f,839.570f,3443.000f,908.195f,3443.000f,849.375f,3443.000f,898.395f,3443.000f,859.180f,
            3443.000f,878.785f,3443.000f,888.590f,3443.000f,868.980f,3443.000f,1144.860f,3443.000f,1141.710f,
            3453.000f,1030.550f,3453.000f,1020.760f,3453.000f,736.920f,3453.000f,1001.185f,3453.000f,1010.975f,
            3443.000f,741.530f,3453.000f,746.710f,3453.000f,991.400f,3453.000f,756.495f,3443.000f,1016.035f,
            3453.000f,766.285f,3453.000f,981.610f,3453.000f,776.070f,3453.000f,971.825f,3453.000f,785.860f,
            3453.000f,962.035f,3453.000f,795.645f,3453.000f,952.250f,3453.000f,805.435f,3453.000f,942.460f,
            3453.000f,815.220f,3453.000f,932.675f,3453.000f,825.010f,3453.000f,922.885f,3453.000f,834.795f,
            3453.000f,913.100f,3453.000f,844.585f,3453.000f,903.310f,3453.000f,854.370f,3453.000f,893.525f,
            3453.000f,864.160f,3453.000f,883.735f,3453.000f,873.945f,3453.000f,1145.910f,3453.000f,1135.995f,
            3453.000f,1066.575f,3453.000f,1056.660f,3453.000f,1076.495f,3453.000f,1086.410f,3453.000f,1096.325f,
            3453.000f,1116.160f,3453.000f,1126.075f,3453.000f,1106.245f,3463.000f,1058.080f,3463.000f,1146.965f,
            3463.000f,1137.090f,3463.000f,751.915f,3463.000f,1028.450f,3463.000f,1048.200f,3463.000f,1127.210f,
            3463.000f,761.790f,3463.000f,1018.575f,3463.000f,1067.955f,3463.000f,1117.335f,3463.000f,771.670f,
            3463.000f,1008.700f,3463.000f,1107.460f,3463.000f,781.545f,3463.000f,791.420f,3463.000f,1077.830f,
            3463.000f,1097.585f,3463.000f,801.295f,3463.000f,998.820f,3463.000f,1087.710f,3463.000f,821.050f,
            3463.000f,830.925f,3463.000f,840.800f,3463.000f,988.945f,3463.000f,850.680f,3463.000f,811.170f,
            3463.000f,860.555f,3463.000f,870.430f,3463.000f,979.070f,3463.000f,880.305f,3463.000f,890.180f,
            3463.000f,969.190f,3463.000f,1038.325f,3463.000f,900.060f,3463.000f,909.935f,3463.000f,959.315f,
            3463.000f,919.810f,3463.000f,949.440f,3463.000f,939.565f,3463.000f,929.685f,3473.000f,1148.015f,
            3473.000f,1138.245f,3473.000f,766.905f,3473.000f,1118.700f,3473.000f,1128.470f,3473.000f,776.675f,
            3473.000f,1108.925f,3473.000f,786.450f,3473.000f,1099.155f,3473.000f,796.220f,3473.000f,1089.385f,
            3473.000f,805.995f,3473.000f,1079.610f,3473.000f,815.765f,3473.000f,1069.840f,3473.000f,825.535f,
            3473.000f,1060.065f,3473.000f,835.310f,3473.000f,1050.295f,3473.000f,845.080f,3473.000f,1040.520f,
            3473.000f,854.855f,3473.000f,1030.750f,3473.000f,864.625f,3473.000f,1020.980f,3473.000f,874.400f,
            3473.000f,1011.205f,3473.000f,884.170f,3473.000f,1001.435f,3473.000f,893.940f,3473.000f,991.660f,
            3473.000f,903.715f,3473.000f,981.890f,3473.000f,913.485f,3473.000f,972.120f,3473.000f,923.260f,
            3473.000f,962.345f,3463.000f,969.195f,3463.000f,929.690f,3473.000f,933.030f,3473.000f,952.575f,
            3473.000f,942.800f,3483.000f,1149.070f,3483.000f,1139.145f,3483.000f,781.900f,3483.000f,1119.300f,
            3483.000f,1129.225f,3483.000f,791.825f,3483.000f,1109.375f,3483.000f,801.745f,3483.000f,1099.450f,
            3483.000f,811.670f,3483.000f,1089.530f,3483.000f,821.595f,3483.000f,1079.605f,3483.000f,831.520f,
            3483.000f,1069.680f,3483.000f,841.440f,3483.000f,1059.760f,3483.000f,851.365f,3483.000f,1049.835f,
            3483.000f,861.290f,3483.000f,1039.910f,3483.000f,871.210f,3483.000f,1029.990f,3483.000f,881.135f,
            3483.000f,1020.065f,3483.000f,891.060f,3483.000f,1010.140f,3483.000f,900.980f,3483.000f,1000.215f,
            3483.000f,910.905f,3483.000f,990.295f,3483.000f,920.830f,3483.000f,980.370f,3483.000f,930.755f,
            3483.000f,970.445f,3483.000f,940.675f,3483.000f,960.525f,3483.000f,950.600f,3493.000f,1150.125f,
            3493.000f,1140.315f,3493.000f,796.895f,3493.000f,1130.500f,3493.000f,806.705f,3493.000f,1120.690f,
            3493.000f,816.520f,3493.000f,1110.875f,3493.000f,826.330f,3493.000f,1101.065f,3493.000f,836.145f,
            3493.000f,1091.255f,3493.000f,845.955f,3493.000f,1081.440f,3493.000f,855.765f,3493.000f,1071.630f,
            3493.000f,865.580f,3493.000f,1061.820f,3493.000f,875.390f,3493.000f,1052.005f,3493.000f,885.205f,
            3493.000f,1042.195f,3493.000f,895.015f,3493.000f,1032.380f,3493.000f,904.825f,3493.000f,1022.570f,
            3493.000f,914.640f,3493.000f,1012.760f,3493.000f,924.450f,3493.000f,1002.945f,3493.000f,934.260f,
            3493.000f,993.135f,3493.000f,944.075f,3493.000f,983.320f,3493.000f,953.885f,3493.000f,973.510f,
            3493.000f,963.700f,3503.000f,1151.180f,3503.000f,1141.200f,3503.000f,811.890f,3503.000f,1131.220f,
            3503.000f,821.870f,3503.000f,1121.245f,3503.000f,831.850f,3503.000f,1111.265f,3503.000f,841.825f,
            3503.000f,1101.285f,3503.000f,851.805f,3503.000f,1091.305f,3503.000f,861.785f,3503.000f,1081.325f,
            3503.000f,871.765f,3503.000f,1071.345f,3503.000f,881.745f,3503.000f,1061.370f,3503.000f,891.725f,
            3503.000f,1051.390f,3503.000f,901.700f,3503.000f,1041.410f,3503.000f,911.680f,3503.000f,1031.430f,
            3503.000f,921.660f,3503.000f,1021.450f,3503.000f,931.640f,3503.000f,1011.470f,3503.000f,941.620f,
            3503.000f,1001.495f,3503.000f,951.600f,3503.000f,991.515f,3503.000f,961.575f,3503.000f,981.535f,
            3503.000f,971.555f,3513.000f,1152.235f,3513.000f,1142.375f,3513.000f,826.885f,3513.000f,1132.515f,
            3513.000f,836.745f,3513.000f,1112.800f,3513.000f,1122.660f,3513.000f,846.605f,3513.000f,1102.940f,
            3513.000f,856.460f,3513.000f,1093.080f,3513.000f,866.320f,3513.000f,1083.220f,3513.000f,876.180f,
            3513.000f,1073.360f,3513.000f,886.040f,3513.000f,1063.505f,3513.000f,895.900f,3513.000f,1053.645f,
            3513.000f,905.760f,3513.000f,1043.785f,3513.000f,915.615f,3513.000f,1033.925f,3513.000f,925.475f,
            3513.000f,1024.065f,3513.000f,935.335f,3513.000f,1014.210f,3513.000f,945.195f,3513.000f,1004.350f,
            3513.000f,955.055f,3513.000f,994.490f,3513.000f,964.910f,3513.000f,984.630f,3513.000f,974.770f,
            3523.000f,1153.285f,3523.000f,1143.555f,3523.000f,841.880f,3523.000f,1133.820f,3523.000f,851.610f,
            3523.000f,1124.090f,3523.000f,861.345f,3523.000f,1114.360f,3523.000f,871.075f,3523.000f,1104.630f,
            3523.000f,880.805f,3523.000f,1094.895f,3523.000f,890.535f,3523.000f,1085.165f,3523.000f,900.270f,
            3523.000f,1075.435f,3523.000f,910.000f,3523.000f,1065.700f,3523.000f,919.730f,3523.000f,1055.970f,
            3523.000f,929.465f,3523.000f,1046.240f,3523.000f,939.195f,3523.000f,1036.510f,3523.000f,948.925f,
            3523.000f,1026.775f,3523.000f,958.655f,3523.000f,1017.045f,3523.000f,968.390f,3523.000f,1007.315f,
            3523.000f,978.120f,3523.000f,997.585f,3523.000f,987.850f,3533.000f,1154.340f,3533.000f,1144.425f,
            3533.000f,856.875f,3533.000f,1134.510f,3533.000f,866.790f,3533.000f,1124.595f,3533.000f,876.705f,
            3533.000f,1114.680f,3533.000f,886.620f,3533.000f,1104.760f,3533.000f,896.535f,3533.000f,1094.845f,
            3533.000f,906.450f,3533.000f,1084.930f,3533.000f,916.370f,3533.000f,1075.015f,3533.000f,926.285f,
            3533.000f,1065.100f,3533.000f,936.200f,3533.000f,1055.185f,3533.000f,946.115f,3533.000f,1045.270f,
            3533.000f,956.030f,3533.000f,1035.355f,3533.000f,965.945f,3533.000f,1025.440f,3533.000f,975.860f,
            3533.000f,1015.525f,3533.000f,985.775f,3533.000f,1005.610f,3533.000f,995.690f,3543.000f,1151.150f,
            3543.000f,871.870f,3543.000f,1141.175f,3543.000f,881.845f,3543.000f,1131.200f,3543.000f,891.820f,
            3543.000f,1111.255f,3543.000f,1121.225f,3543.000f,901.795f,3543.000f,1101.280f,3533.000f,1104.765f,
            3533.000f,906.455f,3543.000f,911.765f,3543.000f,1091.305f,3543.000f,921.740f,3543.000f,1081.330f,
            3543.000f,931.715f,3543.000f,1071.355f,3543.000f,941.690f,3543.000f,1061.380f,3543.000f,951.665f,
            3543.000f,1051.405f,3543.000f,961.640f,3543.000f,1041.435f,3543.000f,971.615f,3543.000f,1031.460f,
            3543.000f,981.585f,3543.000f,1021.485f,3543.000f,991.560f,3543.000f,1011.510f,3543.000f,1001.535f,
            3553.000f,1061.115f,3553.000f,1080.475f,3553.000f,1070.795f,3553.000f,886.865f,3553.000f,896.545f,
            3553.000f,1051.435f,3553.000f,1041.755f,3553.000f,906.225f,3553.000f,915.905f,3553.000f,1032.075f,
            3553.000f,925.585f,3553.000f,1022.390f,3553.000f,935.270f,3553.000f,944.950f,3553.000f,1012.710f,
            3553.000f,954.630f,3553.000f,1003.030f,3553.000f,964.310f,3553.000f,993.350f,3553.000f,973.990f,
            3553.000f,983.670f,3563.000f,1009.780f,3563.000f,999.970f,3563.000f,901.860f,3563.000f,990.160f,
            3563.000f,980.345f,3563.000f,911.670f,3563.000f,970.535f,3563.000f,921.480f,3563.000f,931.295f,
            3563.000f,960.725f,3563.000f,941.105f,3563.000f,950.915f,3573.000f,939.085f,3573.000f,931.675f,
            3573.000f,916.850f,3573.000f,924.260f,-555.000f,-148.600f,-569.900f,-208.300f,-201.500f,9.200f,
            -192.400f,-4.300f,-217.200f,-20.200f,-56.900f,-292.500f,-31.800f,-277.200f,-22.500f,-294.000f,
            -148.500f,-368.200f,-225.200f,-412.700f,-369.300f,-498.200f,-310.200f,-513.400f,-263.200f,-484.800f,
            67.300f,-290.100f,105.000f,-299.500f,192.300f,-323.700f,252.600f,-339.100f,294.800f,-350.900f,
            458.700f,-632.500f,516.500f,-730.000f,569.900f,-744.400f,567.500f,-739.300f,530.900f,-677.600f,
            507.600f,-639.700f,394.000f,-444.700f,320.700f,-314.800f,59.200f,-245.500f,47.600f,-224.900f,
            168.900f,-155.500f,79.100f,-1.400f,68.000f,15.700f,60.900f,29.900f,46.700f,53.200f,
            38.400f,69.100f,28.700f,84.600f,11.200f,115.400f,-110.100f,44.000f,-119.200f,57.700f,
            -52.200f,320.600f,-297.600f,744.400f,-326.900f,726.900f,-329.300f,717.200f,-96.400f,315.600f,
            -154.800f,86.100f,318.570f,470.005f,181.270f,406.105f,211.270f,384.205f,225.770f,390.705f,
            330.970f,311.205f,329.770f,309.505f,351.670f,292.705f,349.370f,278.205f,378.970f,256.405f,
            403.470f,405.605f,410.270f,451.705f,362.770f,489.805f,204.400f,344.805f,183.500f,316.905f,
            202.400f,302.605f,205.200f,306.705f,214.300f,299.305f,211.500f,295.705f,214.600f,293.405f,
            212.200f,290.405f,219.400f,285.105f,216.400f,281.205f,247.100f,259.005f,252.100f,265.405f,
            260.600f,258.705f,262.100f,261.805f,270.700f,255.805f,268.300f,252.605f,293.000f,233.805f,
            314.300f,261.805f,295.200f,276.205f,305.100f,289.805f,234.400f,344.605f,227.800f,335.905f,
            231.200f,333.205f,227.300f,328.005f,3593.535f,862.520f,3592.500f,871.730f,3591.460f,880.940f,
            3590.420f,890.150f,3589.385f,899.360f,3588.350f,908.565f,3587.310f,917.775f,3586.275f,926.985f,
            3585.235f,936.195f,3584.200f,945.405f,3583.160f,954.615f,3582.125f,963.825f,3581.085f,973.035f,
            3580.050f,982.240f,3579.010f,991.450f,3577.975f,1000.660f,3576.935f,1009.870f,3575.900f,1019.080f,
            3574.860f,1028.290f,3573.825f,1037.500f,3572.785f,1046.710f,3571.750f,1055.915f,3570.710f,1065.125f,
            3569.675f,1074.335f,3568.635f,1083.545f,3567.600f,1092.755f,3566.560f,1101.965f,3565.525f,1111.175f,
            3564.485f,1120.385f,3563.450f,1129.590f,3562.410f,1138.800f,3561.375f,1148.010f,3560.335f,1157.220f,
            3551.375f,1156.275f,3542.410f,1155.330f,3543.735f,1145.945f,3545.065f,1136.565f,3546.390f,1127.180f,
            3547.720f,1117.795f,3549.045f,1108.415f,3550.375f,1099.030f,3551.700f,1089.645f,3553.030f,1080.265f,
            3554.355f,1070.880f,3555.685f,1061.495f,3557.010f,1052.115f,3558.340f,1042.730f,3559.665f,1033.345f,
            3560.995f,1023.960f,3562.320f,1014.580f,3563.650f,1005.195f,3564.975f,995.810f,3566.305f,986.430f,
            3567.630f,977.045f,3568.960f,967.660f,3570.285f,958.280f,3571.615f,948.895f,3572.940f,939.510f,
            3574.270f,930.130f,3575.595f,920.745f,3570.500f,913.100f,3565.400f,905.460f,3560.305f,897.815f,
            3555.205f,890.170f,3550.110f,882.530f,3545.010f,874.885f,3539.915f,867.245f,3534.815f,859.600f,
            3529.720f,851.955f,3524.625f,844.315f,3519.525f,836.670f,3514.430f,829.025f,3509.330f,821.385f,
            3504.235f,813.740f,3499.135f,806.100f,3494.040f,798.455f,3488.940f,790.810f,3483.845f,783.170f,
            3478.750f,775.525f,3473.650f,767.880f,3468.555f,760.240f,3463.455f,752.595f,3458.360f,744.955f,
            3453.260f,737.310f,3448.165f,729.665f,3443.065f,722.025f,3437.970f,714.380f,3439.935f,713.020f,
            3442.835f,717.420f,3449.655f,712.340f,3456.475f,707.260f,3463.295f,702.180f,3470.115f,697.100f,
            3476.935f,692.020f,3482.235f,699.770f,3487.535f,707.520f,3492.835f,715.270f,3498.135f,723.020f,
            3503.435f,730.770f,3508.735f,738.520f,3514.035f,746.270f,3519.335f,754.020f,3524.635f,761.770f,
            3529.935f,769.520f,3535.235f,777.270f,3540.535f,785.020f,3545.835f,792.770f,3551.135f,800.520f,
            3556.435f,808.270f,3561.735f,816.020f,3567.035f,823.770f,3572.335f,831.520f,3577.635f,839.270f,
            3582.935f,847.020f,3588.235f,854.770f,3443.000f,721.925f,3443.000f,717.295f,3453.000f,736.920f,
            3453.000f,727.895f,3453.000f,718.875f,3453.000f,709.850f,3463.000f,751.915f,3463.000f,742.010f,
            3463.000f,712.305f,3463.000f,702.400f,3463.000f,732.110f,3463.000f,722.205f,3473.000f,766.905f,
            3473.000f,757.910f,3473.000f,703.945f,3473.000f,694.950f,3473.000f,748.915f,3473.000f,712.940f,
            3473.000f,739.920f,3473.000f,721.935f,3473.000f,730.930f,3483.000f,781.900f,3483.000f,772.900f,
            3483.000f,700.890f,3483.000f,763.900f,3483.000f,709.890f,3483.000f,718.890f,3483.000f,754.895f,
            3483.000f,727.895f,3483.000f,745.895f,3483.000f,736.895f,3493.000f,787.850f,3493.000f,796.895f,
            3493.000f,715.510f,3493.000f,778.810f,3493.000f,724.555f,3493.000f,733.595f,3493.000f,769.765f,
            3493.000f,742.640f,3493.000f,760.725f,3493.000f,751.680f,3503.000f,802.805f,3503.000f,811.890f,
            3503.000f,730.135f,3503.000f,793.720f,3503.000f,739.220f,3503.000f,748.305f,3503.000f,784.640f,
            3503.000f,757.385f,3503.000f,775.555f,3503.000f,766.470f,3513.000f,817.760f,3513.000f,826.885f,
            3513.000f,744.755f,3513.000f,808.635f,3513.000f,753.880f,3513.000f,763.005f,3513.000f,799.510f,
            3513.000f,772.130f,3513.000f,790.385f,3513.000f,781.255f,3523.000f,832.715f,3523.000f,841.880f,
            3523.000f,759.380f,3523.000f,823.545f,3523.000f,768.545f,3523.000f,777.715f,3523.000f,814.380f,
            3523.000f,786.880f,3523.000f,805.215f,3523.000f,796.045f,3533.000f,856.875f,3533.000f,847.665f,
            3533.000f,774.000f,3533.000f,838.460f,3533.000f,783.210f,3533.000f,792.415f,3533.000f,829.250f,
            3533.000f,801.625f,3533.000f,820.040f,3533.000f,810.835f,3543.000f,1155.390f,3543.000f,1151.150f,
            3543.000f,871.870f,3543.000f,862.620f,3543.000f,788.625f,3543.000f,853.370f,3543.000f,797.875f,
            3543.000f,807.125f,3543.000f,844.120f,3543.000f,816.375f,3543.000f,834.870f,3543.000f,825.625f,
            3553.000f,1156.445f,3553.000f,1146.950f,3553.000f,1089.970f,3553.000f,1080.475f,3553.000f,1118.460f,
            3553.000f,1127.955f,3553.000f,1137.450f,3553.000f,1099.470f,3553.000f,1108.965f,3553.000f,886.865f,
            3553.000f,877.575f,3553.000f,803.245f,3553.000f,868.285f,3553.000f,812.535f,3553.000f,821.825f,
            3553.000f,858.990f,3553.000f,831.120f,3553.000f,849.700f,3553.000f,840.410f,3563.000f,1133.575f,
            3563.000f,1124.050f,3563.000f,1019.305f,3563.000f,1009.780f,3563.000f,1066.915f,3563.000f,1076.440f,
            3563.000f,1105.005f,3563.000f,1085.960f,3563.000f,1114.530f,3563.000f,1095.485f,3563.000f,1028.825f,
            3563.000f,1038.350f,3563.000f,1057.395f,3563.000f,1047.870f,3563.000f,901.860f,3563.000f,892.530f,
            3563.000f,817.870f,3563.000f,883.195f,3563.000f,827.200f,3563.000f,836.535f,3563.000f,873.865f,
            3563.000f,845.865f,3563.000f,864.530f,3563.000f,855.200f,3573.000f,1044.805f,3573.000f,1035.195f,
            3573.000f,948.695f,3573.000f,939.085f,3573.000f,996.750f,3573.000f,1006.360f,3573.000f,1015.970f,
            3573.000f,1025.585f,3573.000f,958.305f,3573.000f,987.140f,3573.000f,977.530f,3573.000f,967.920f,
            3573.000f,916.850f,3573.000f,907.475f,3573.000f,832.490f,3573.000f,898.105f,3573.000f,841.865f,
            3573.000f,851.235f,3573.000f,888.730f,3573.000f,860.610f,3573.000f,879.355f,3573.000f,869.985f,
            3583.000f,946.140f,3583.000f,936.235f,3583.000f,956.040f,3583.000f,847.115f,3583.000f,916.430f,
            3583.000f,857.015f,3583.000f,866.920f,3583.000f,906.530f,3583.000f,896.625f,3583.000f,876.820f,
            3583.000f,886.725f,3583.000f,926.335f,3593.000f,861.740f,3593.000f,867.280f,397.530f,-62.880f,
            395.695f,-65.850f,364.675f,-58.275f,364.625f,-54.720f,363.765f,-51.585f,361.735f,-49.025f,
            358.425f,-47.160f,326.595f,-37.795f,321.740f,-37.775f,317.845f,-38.585f,314.885f,-40.655f,
            312.830f,-44.390f,292.515f,-39.285f,268.245f,-134.600f,288.690f,-139.805f,288.700f,-143.640f,
            290.290f,-147.320f,293.180f,-149.680f,297.050f,-151.135f,328.535f,-159.985f,332.980f,-160.465f,
            336.535f,-159.030f,339.195f,-156.840f,341.115f,-153.470f,370.750f,-160.990f,370.700f,-164.715f,
            371.940f,-168.295f,375.185f,-171.030f,378.845f,-172.485f,409.895f,-181.505f,414.425f,-181.715f,
            417.815f,-180.370f,420.640f,-178.735f,422.740f,-175.245f,444.510f,-180.825f,468.925f,-85.540f,
            446.540f,-79.805f,446.705f,-76.135f,445.320f,-72.945f,442.790f,-70.110f,439.665f,-68.350f,
            408.530f,-59.600f,404.065f,-59.400f,400.080f,-60.445f,175.215f,13.055f,177.640f,14.680f,
            189.680f,21.005f,231.590f,47.605f,258.480f,62.505f,189.925f,80.950f,181.985f,48.005f,
            161.825f,36.795f,166.710f,27.665f,170.625f,20.695f,237.100f,-88.880f,277.095f,-99.830f,
            280.905f,-84.895f,247.455f,-75.935f,189.680f,21.005f,177.640f,14.680f,777.840f,88.520f,
            755.600f,94.260f,750.180f,73.290f,823.090f,54.450f,829.305f,78.205f,778.555f,92.360f,
            916.825f,40.610f,830.905f,62.435f,820.425f,21.185f,906.345f,-0.645f,3443.645f,710.445f,
            3355.655f,771.225f,3323.240f,724.300f,3364.005f,696.145f,3367.325f,700.940f,3370.335f,698.860f,
            3375.255f,705.990f,3371.915f,708.300f,3390.365f,735.000f,3434.160f,704.730f,3425.330f,691.965f,
            3429.080f,689.375f,-312.805f,-518.135f,-260.415f,-532.045f,-185.960f,-550.825f,75.310f,-396.655f,
            276.020f,-451.720f,428.335f,-711.550f,475.840f,-724.035f,516.050f,-734.310f,516.540f,-729.985f,
            458.660f,-632.475f,412.845f,-553.875f,390.430f,-514.810f,367.880f,-475.805f,344.945f,-437.295f,
            322.405f,-398.680f,294.840f,-350.885f,252.600f,-339.080f,192.330f,-323.710f,105.040f,-299.505f,
            67.265f,-290.065f,-263.235f,-484.830f,-310.175f,-513.430f,-466.750f,-463.760f,-460.690f,-468.210f,
            -379.235f,-489.735f,-74.355f,-307.955f,-114.995f,-239.915f,-475.285f,-450.060f,-527.515f,-293.890f,
            -196.205f,-98.975f,-239.570f,-22.795f,-569.575f,-217.800f,-241.085f,144.285f,-522.645f,-22.930f,
            -551.720f,-140.240f,-158.740f,89.465f,-99.885f,316.105f,-331.145f,709.415f,-363.085f,573.275f,
            -200.630f,295.425f,-270.250f,814.405f,-311.230f,789.040f,-314.690f,779.600f,-117.025f,443.055f,
            -33.245f,492.270f,-189.810f,760.665f,-236.365f,803.285f,412.495f,-345.215f,360.670f,-374.350f,
            573.410f,-743.660f,654.840f,-764.145f,566.270f,-611.050f,388.495f,315.750f,383.300f,283.890f,
            379.010f,256.450f,421.470f,222.690f,449.490f,218.985f,487.980f,459.535f,503.970f,549.190f,
            503.265f,555.175f,499.740f,558.520f,432.780f,610.125f,425.650f,613.985f,418.830f,616.790f,
            409.200f,618.365f,402.120f,618.065f,393.105f,615.585f,168.665f,512.430f,196.570f,448.950f,
            210.515f,419.750f,318.575f,470.030f,362.810f,489.770f,366.855f,495.985f,415.640f,458.455f,
            410.265f,451.675f,403.480f,405.640f,3442.670f,1144.830f,3529.935f,1154.105f,3528.125f,1171.415f,
            3511.620f,1169.460f,3510.705f,1177.210f,3486.855f,1173.350f,3485.350f,1223.365f,3432.805f,1221.345f,
            3433.245f,1229.385f,3432.590f,1267.525f,3432.150f,1286.015f,3432.355f,1322.065f,3432.305f,1333.375f,
            3432.695f,1373.605f,3432.225f,1377.515f,3451.860f,1377.240f,3454.750f,1452.440f,3429.805f,1452.220f,
            3428.935f,1445.435f,3409.675f,1446.090f,3409.020f,1453.095f,3350.380f,1452.220f,3349.130f,1435.525f,
            3352.150f,1432.780f,3361.605f,1433.935f,3362.560f,1418.135f,3368.080f,1417.950f,3368.460f,1411.655f,
            3374.180f,1411.655f,3374.750f,1403.090f,3381.225f,1402.705f,3381.605f,1392.805f,3393.030f,1392.805f,
            3394.595f,1351.020f,3362.265f,1351.355f,3321.560f,1351.520f,3305.035f,1351.855f,2943.915f,1356.980f,
            2924.075f,1356.990f,2879.025f,1357.570f,2860.115f,1358.225f,2761.995f,1359.635f,2729.910f,1360.180f,
            2697.925f,1360.460f,2601.185f,1362.095f,2580.245f,1361.895f,2559.775f,1362.585f,2307.965f,1365.865f,
            2286.050f,1366.700f,2284.135f,1361.825f,2182.880f,952.240f,2181.750f,947.995f,2222.350f,937.605f,
            2401.080f,893.185f,2421.035f,888.115f,2440.785f,882.620f,2479.090f,873.015f,2572.635f,848.220f,
            2601.060f,841.055f,2630.015f,833.405f,2724.305f,809.600f,2742.695f,804.805f,2785.330f,794.335f,
            2803.810f,789.875f,3194.735f,691.475f,3213.265f,686.950f,3252.585f,676.965f,3284.495f,669.050f,
            3298.000f,665.925f,3313.825f,710.135f,3323.240f,724.300f,3355.655f,771.225f,3345.020f,778.845f,
            3416.910f,885.100f,3405.105f,893.420f,3403.600f,891.150f,3399.930f,893.785f,3389.000f,901.400f,
            3385.485f,895.945f,3349.045f,920.930f,3354.415f,928.635f,3303.410f,964.715f,3297.905f,968.320f,
            2890.500f,1071.975f,2902.670f,1120.845f,3276.895f,1028.720f,3310.715f,1020.205f,3317.660f,1020.925f,
            3449.640f,1036.425f,3450.470f,1030.290f,3456.060f,1030.835f,194.910f,-172.845f,202.600f,-174.550f,
            210.295f,-176.255f,217.985f,-177.955f,225.680f,-179.660f,233.370f,-181.365f,235.940f,-182.640f,
            235.625f,-183.800f,244.710f,-186.290f,253.795f,-188.780f,262.875f,-191.270f,271.960f,-193.760f,
            281.045f,-196.250f,290.130f,-198.745f,299.210f,-201.235f,308.295f,-203.725f,317.380f,-206.215f,
            326.465f,-208.705f,335.550f,-211.195f,344.630f,-213.685f,353.715f,-216.175f,362.800f,-218.665f,
            371.885f,-221.155f,380.965f,-223.650f,390.050f,-226.140f,399.135f,-228.630f,408.220f,-231.120f,
            417.305f,-233.610f,426.385f,-236.100f,435.470f,-238.590f,444.555f,-241.080f,453.640f,-243.570f,
            462.725f,-246.060f,471.805f,-248.555f,480.890f,-251.045f,489.975f,-253.535f,499.060f,-256.025f,
            508.140f,-258.515f,517.225f,-261.005f,526.310f,-263.495f,535.395f,-265.985f,544.480f,-268.475f,
            553.560f,-270.965f,562.645f,-273.460f,571.730f,-275.950f,580.815f,-278.440f,589.895f,-280.930f,
            598.980f,-283.420f,608.065f,-285.910f,610.050f,-278.675f,612.030f,-271.445f,602.945f,-268.955f,
            593.860f,-266.465f,584.780f,-263.975f,575.695f,-261.485f,566.610f,-258.995f,557.525f,-256.500f,
            548.445f,-254.010f,539.360f,-251.520f,530.275f,-249.030f,521.190f,-246.540f,512.105f,-244.050f,
            503.025f,-241.560f,493.940f,-239.070f,484.855f,-236.580f,475.770f,-234.090f,466.690f,-231.595f,
            457.605f,-229.105f,448.520f,-226.615f,439.435f,-224.125f,430.350f,-221.635f,421.270f,-219.145f,
            412.185f,-216.655f,403.100f,-214.165f,394.015f,-211.675f,384.930f,-209.185f,375.850f,-206.690f,
            366.765f,-204.200f,357.680f,-201.710f,348.595f,-199.220f,339.515f,-196.730f,330.430f,-194.240f,
            321.345f,-191.750f,312.260f,-189.260f,303.175f,-186.770f,294.095f,-184.280f,285.010f,-181.785f,
            275.925f,-179.295f,266.840f,-176.805f,257.760f,-174.315f,248.675f,-171.825f,239.590f,-169.335f,
            239.275f,-170.490f,232.760f,-166.765f,226.250f,-163.035f,219.735f,-159.310f,215.195f,-155.510f,
            210.655f,-151.715f,207.085f,-147.925f,203.515f,-144.135f,199.745f,-139.310f,195.010f,-131.190f,
            190.275f,-123.070f,185.540f,-114.945f,180.810f,-106.825f,176.075f,-98.705f,171.340f,-90.585f,
            166.605f,-82.460f,161.870f,-74.340f,157.135f,-66.220f,152.405f,-58.100f,147.670f,-49.975f,
            142.935f,-41.855f,138.200f,-33.735f,133.465f,-25.615f,128.730f,-17.490f,124.000f,-9.370f,
            119.265f,-1.250f,114.530f,6.870f,109.795f,14.995f,105.060f,23.115f,100.325f,31.235f,
            95.595f,39.355f,90.860f,47.480f,86.125f,55.600f,81.390f,63.720f,77.205f,71.095f,
            73.025f,78.470f,68.840f,85.845f,64.040f,93.940f,59.235f,102.035f,54.435f,110.125f,
            49.630f,118.220f,48.250f,121.785f,47.850f,125.170f,47.900f,128.240f,48.845f,132.780f,
            50.175f,136.075f,52.700f,138.810f,55.700f,140.980f,59.285f,142.440f,62.820f,143.490f,
            67.530f,143.750f,76.365f,141.355f,85.205f,138.965f,94.040f,136.570f,102.880f,134.175f,
            111.715f,131.780f,120.555f,129.385f,129.390f,126.995f,138.225f,124.600f,147.065f,122.205f,
            155.900f,119.815f,164.740f,117.420f,173.575f,115.025f,181.885f,112.720f,190.200f,110.415f,
            198.510f,108.105f,206.820f,105.800f,215.135f,103.495f,223.445f,101.190f,231.755f,98.880f,
            240.070f,96.575f,248.380f,94.270f,250.305f,101.210f,252.230f,108.150f,243.915f,110.455f,
            235.600f,112.765f,227.280f,115.070f,218.965f,117.380f,210.650f,119.685f,202.335f,121.995f,
            194.015f,124.300f,185.700f,126.610f,177.385f,128.915f,168.560f,131.310f,159.740f,133.700f,
            150.915f,136.095f,142.090f,138.485f,133.270f,140.880f,124.445f,143.270f,115.620f,145.665f,
            106.800f,148.055f,97.975f,150.450f,89.150f,152.840f,80.330f,155.235f,71.505f,157.625f,
            65.510f,158.910f,59.515f,160.195f,52.085f,162.815f,43.580f,163.535f,36.510f,162.670f,
            30.015f,160.150f,23.955f,156.305f,19.880f,152.305f,16.190f,147.630f,12.900f,141.075f,
            11.075f,132.870f,11.030f,126.625f,12.115f,120.320f,16.035f,112.145f,18.360f,108.130f,
            16.150f,106.835f,20.355f,99.435f,24.555f,92.035f,28.760f,84.635f,33.610f,76.880f,
            38.460f,69.130f,42.610f,61.185f,46.760f,53.235f,51.495f,45.470f,56.225f,37.700f,
            60.960f,29.935f,64.510f,22.835f,68.060f,15.735f,71.760f,10.035f,75.460f,4.335f,
            79.160f,-1.365f,83.790f,-9.315f,88.425f,-17.260f,93.055f,-25.210f,97.685f,-33.160f,
            102.320f,-41.105f,106.950f,-49.055f,111.585f,-57.005f,116.215f,-64.950f,120.845f,-72.900f,
            125.480f,-80.850f,130.110f,-88.800f,134.740f,-96.745f,139.375f,-104.695f,144.005f,-112.645f,
            148.640f,-120.590f,153.270f,-128.540f,157.900f,-136.490f,162.535f,-144.435f,167.165f,-152.385f,
            168.840f,-151.405f,170.085f,-153.550f,174.640f,-159.410f,180.470f,-165.530f,187.055f,-169.640f,
            37.125f,136.335f,35.720f,129.600f,35.610f,122.805f,34.730f,122.730f,33.540f,128.955f,
            33.535f,131.510f,34.065f,134.525f,36.030f,138.410f,38.945f,141.870f,39.280f,141.670f,
            585.380f,-275.000f,576.825f,-275.000f,568.265f,-275.000f,602.495f,-275.000f,611.055f,-275.000f,
            593.940f,-275.000f,520.855f,-262.000f,530.310f,-262.000f,568.120f,-262.000f,549.215f,-262.000f,
            539.760f,-262.000f,577.575f,-262.000f,558.670f,-262.000f,492.340f,-249.000f,482.885f,-249.000f,
            473.430f,-249.000f,530.165f,-249.000f,520.710f,-249.000f,501.800f,-249.000f,511.255f,-249.000f,
            444.925f,-236.000f,435.475f,-236.000f,426.020f,-236.000f,482.740f,-236.000f,473.285f,-236.000f,
            463.835f,-236.000f,454.380f,-236.000f,388.055f,-223.000f,378.600f,-223.000f,425.875f,-223.000f,
            397.510f,-223.000f,435.330f,-223.000f,416.420f,-223.000f,406.965f,-223.000f,340.645f,-210.000f,
            331.190f,-210.000f,387.905f,-210.000f,378.455f,-210.000f,369.000f,-210.000f,350.095f,-210.000f,
            359.550f,-210.000f,293.230f,-197.000f,283.775f,-197.000f,331.045f,-197.000f,302.685f,-197.000f,
            321.590f,-197.000f,312.140f,-197.000f,340.500f,-197.000f,255.260f,-184.000f,245.810f,-184.000f,
            236.355f,-184.000f,293.075f,-184.000f,283.620f,-184.000f,264.715f,-184.000f,274.170f,-184.000f,
            199.605f,-171.000f,190.390f,-171.000f,245.665f,-171.000f,208.815f,-171.000f,236.455f,-171.000f,
            227.240f,-171.000f,218.025f,-171.000f,191.395f,-158.000f,182.470f,-158.000f,173.545f,-158.000f,
            218.170f,-158.000f,209.245f,-158.000f,200.320f,-158.000f,179.450f,-145.000f,162.865f,-145.000f,
            204.330f,-145.000f,171.160f,-145.000f,196.035f,-145.000f,187.745f,-145.000f,163.325f,-132.000f,
            155.285f,-132.000f,195.480f,-132.000f,187.440f,-132.000f,171.365f,-132.000f,179.400f,-132.000f,
            147.710f,-119.000f,155.750f,-119.000f,179.865f,-119.000f,187.905f,-119.000f,163.790f,-119.000f,
            171.825f,-119.000f,148.175f,-106.000f,140.135f,-106.000f,172.290f,-106.000f,180.330f,-106.000f,
            156.215f,-106.000f,164.250f,-106.000f,140.600f,-93.000f,132.560f,-93.000f,164.710f,-93.000f,
            172.750f,-93.000f,148.635f,-93.000f,156.675f,-93.000f,133.020f,-80.000f,124.985f,-80.000f,
            157.135f,-80.000f,165.170f,-80.000f,141.060f,-80.000f,149.095f,-80.000f,125.445f,-67.000f,
            117.410f,-67.000f,157.590f,-67.000f,149.555f,-67.000f,133.480f,-67.000f,141.520f,-67.000f,
            117.870f,-54.000f,109.835f,-54.000f,141.980f,-54.000f,150.015f,-54.000f,125.905f,-54.000f,
            133.945f,-54.000f,110.295f,-41.000f,102.260f,-41.000f,134.400f,-41.000f,142.435f,-41.000f,
            118.330f,-41.000f,126.365f,-41.000f,102.715f,-28.000f,94.680f,-28.000f,126.820f,-28.000f,
            134.855f,-28.000f,110.750f,-28.000f,118.785f,-28.000f,87.105f,-15.000f,95.140f,-15.000f,
            119.245f,-15.000f,127.280f,-15.000f,103.175f,-15.000f,111.210f,-15.000f,79.530f,-2.000f,
            87.565f,-2.000f,119.700f,-2.000f,111.665f,-2.000f,95.600f,-2.000f,103.630f,-2.000f,
            79.335f,11.000f,71.135f,11.000f,103.925f,11.000f,112.125f,11.000f,87.530f,11.000f,
            95.730f,11.000f,72.055f,24.000f,63.930f,24.000f,96.420f,24.000f,104.545f,24.000f,
            80.175f,24.000f,88.300f,24.000f,56.650f,37.000f,64.715f,37.000f,88.900f,37.000f,
            96.965f,37.000f,72.775f,37.000f,80.840f,37.000f,48.735f,50.000f,56.865f,50.000f,
            81.260f,50.000f,89.390f,50.000f,64.995f,50.000f,73.130f,50.000f,41.660f,63.000f,
            49.690f,63.000f,81.810f,63.000f,73.780f,63.000f,57.720f,63.000f,65.750f,63.000f,
            34.160f,76.000f,42.215f,76.000f,66.370f,76.000f,74.425f,76.000f,50.265f,76.000f,
            58.320f,76.000f,34.420f,89.000f,26.280f,89.000f,58.830f,89.000f,66.970f,89.000f,
            42.555f,89.000f,50.695f,89.000f,18.895f,102.000f,26.965f,102.000f,59.255f,102.000f,
            51.185f,102.000f,35.040f,102.000f,43.110f,102.000f,240.525f,102.000f,230.525f,102.000f,
            220.525f,102.000f,250.525f,102.000f,23.885f,115.000f,14.665f,115.000f,42.320f,115.000f,
            51.540f,115.000f,33.105f,115.000f,191.620f,115.000f,182.645f,115.000f,173.665f,115.000f,
            227.535f,115.000f,218.555f,115.000f,209.580f,115.000f,200.600f,115.000f,18.600f,128.000f,
            11.040f,128.000f,26.165f,128.000f,33.725f,128.000f,35.695f,128.000f,41.795f,128.000f,
            47.895f,128.000f,144.010f,128.000f,125.675f,128.000f,134.845f,128.000f,180.685f,128.000f,
            171.515f,128.000f,153.180f,128.000f,162.350f,128.000f,47.380f,141.000f,39.010f,141.000f,
            55.750f,141.000f,96.060f,141.000f,86.870f,141.000f,77.680f,141.000f,132.825f,141.000f,
            123.635f,141.000f,105.255f,141.000f,114.445f,141.000f,12.885f,141.000f,21.325f,141.000f,
            29.770f,141.000f,38.210f,141.000f,48.725f,154.000f,21.605f,154.000f,30.645f,154.000f,
            84.880f,154.000f,75.840f,154.000f,39.685f,154.000f,57.760f,154.000f,66.800f,154.000f,
            168.120f,356.945f,163.605f,352.665f,159.090f,348.385f,154.970f,343.365f,150.855f,338.350f,
            146.735f,333.330f,143.400f,327.985f,140.060f,322.645f,136.700f,316.840f,133.335f,311.040f,
            130.740f,305.580f,128.140f,300.115f,134.805f,296.945f,141.465f,293.775f,143.935f,298.965f,
            146.405f,304.155f,149.560f,309.595f,152.710f,315.035f,155.730f,319.870f,158.750f,324.700f,
            164.335f,331.505f,169.915f,338.310f,173.920f,342.105f,177.920f,345.895f,181.900f,349.200f,
            185.880f,352.500f,190.465f,355.115f,194.740f,356.695f,202.825f,357.520f,210.205f,356.485f,
            217.435f,354.200f,222.930f,351.375f,228.175f,347.405f,233.420f,343.435f,234.435f,344.665f,
            241.390f,339.275f,248.345f,333.885f,255.305f,328.490f,262.260f,323.100f,269.215f,317.710f,
            276.170f,312.320f,283.130f,306.925f,290.085f,301.535f,297.040f,296.145f,302.990f,291.765f,
            308.940f,287.380f,314.890f,283.000f,320.840f,278.615f,321.475f,277.700f,321.750f,276.405f,
            321.355f,273.020f,320.310f,269.095f,317.000f,261.750f,313.690f,254.400f,310.380f,247.055f,
            307.070f,239.705f,304.100f,234.295f,301.135f,228.885f,296.305f,222.380f,291.470f,215.870f,
            286.640f,209.365f,284.820f,204.475f,284.350f,199.075f,285.405f,193.690f,287.885f,188.500f,
            294.620f,182.270f,301.355f,176.040f,306.365f,181.460f,311.375f,186.875f,305.680f,192.145f,
            299.985f,197.415f,299.235f,199.870f,299.355f,201.205f,299.740f,202.255f,304.355f,208.470f,
            308.975f,214.685f,313.590f,220.900f,316.940f,227.010f,320.290f,233.115f,323.785f,240.870f,
            327.280f,248.625f,330.770f,256.375f,334.265f,264.130f,335.895f,270.255f,336.690f,277.120f,
            336.105f,279.865f,335.970f,285.875f,335.835f,291.880f,334.980f,296.655f,332.805f,302.105f,
            329.370f,306.400f,324.335f,310.175f,327.200f,313.965f,319.620f,319.695f,312.040f,325.420f,
            304.460f,331.150f,296.885f,336.875f,289.305f,342.605f,281.725f,348.330f,274.145f,354.060f,
            266.565f,359.785f,258.990f,365.515f,251.410f,371.240f,243.830f,376.970f,236.250f,382.695f,
            232.270f,377.430f,225.925f,379.390f,219.635f,379.830f,213.210f,379.270f,205.125f,377.025f,
            197.040f,374.775f,192.240f,372.255f,187.440f,369.735f,184.210f,368.540f,177.445f,364.685f,
            172.785f,360.815f,300.580f,186.000f,290.590f,186.000f,310.565f,186.000f,291.935f,199.000f,
            284.365f,199.000f,299.500f,199.000f,297.790f,212.000f,288.595f,212.000f,306.980f,212.000f,
            298.250f,225.000f,307.045f,225.000f,315.840f,225.000f,314.315f,238.000f,306.135f,238.000f,
            322.490f,238.000f,320.255f,251.000f,312.160f,251.000f,328.350f,251.000f,326.110f,264.000f,
            318.015f,264.000f,334.205f,264.000f,321.625f,277.000f,329.150f,277.000f,336.675f,277.000f,
            313.010f,290.000f,305.385f,290.000f,328.255f,290.000f,335.875f,290.000f,320.630f,290.000f,
            129.515f,303.000f,137.685f,303.000f,145.855f,303.000f,296.975f,303.000f,288.195f,303.000f,
            323.310f,303.000f,332.090f,303.000f,305.755f,303.000f,314.530f,303.000f,144.765f,316.000f,
            136.215f,316.000f,153.315f,316.000f,271.420f,316.000f,280.270f,316.000f,324.510f,316.000f,
            289.115f,316.000f,315.660f,316.000f,297.965f,316.000f,306.815f,316.000f,153.160f,329.000f,
            144.035f,329.000f,162.280f,329.000f,254.645f,329.000f,263.420f,329.000f,307.305f,329.000f,
            272.200f,329.000f,298.530f,329.000f,289.750f,329.000f,280.975f,329.000f,153.850f,342.000f,
            163.830f,342.000f,173.810f,342.000f,246.580f,342.000f,237.875f,342.000f,290.105f,342.000f,
            255.285f,342.000f,281.400f,342.000f,263.990f,342.000f,272.695f,342.000f,174.135f,355.000f,
            166.070f,355.000f,182.200f,355.000f,190.265f,355.000f,214.905f,355.000f,224.570f,355.000f,
            272.900f,355.000f,243.900f,355.000f,263.235f,355.000f,234.235f,355.000f,253.570f,355.000f,
            183.260f,368.000f,192.315f,368.000f,255.700f,368.000f,210.425f,368.000f,246.645f,368.000f,
            219.480f,368.000f,237.590f,368.000f,201.370f,368.000f,228.535f,368.000f,234.970f,381.000f,
            238.495f,381.000f,3455.055f,724.410f,3451.310f,718.400f,3447.565f,712.385f,3443.820f,706.375f,
            3439.260f,698.205f,3434.700f,690.030f,3430.140f,681.860f,3430.545f,674.425f,3430.945f,666.985f,
            3431.350f,659.550f,3431.895f,659.580f,3431.975f,651.220f,3432.050f,642.855f,3432.130f,634.490f,
            3432.205f,626.130f,3432.285f,617.765f,3432.360f,609.405f,3439.260f,609.470f,3446.160f,609.535f,
            3446.085f,617.455f,3446.010f,625.375f,3445.940f,633.295f,3445.865f,641.210f,3445.790f,649.130f,
            3445.715f,657.050f,3452.015f,663.130f,3458.310f,669.210f,3461.685f,676.715f,3465.065f,684.225f,
            3468.440f,691.730f,3468.620f,691.610f,3473.570f,699.190f,3478.520f,706.770f,3483.470f,714.350f,
            3488.420f,721.925f,3493.370f,729.505f,3498.320f,737.085f,3503.270f,744.665f,3508.215f,752.245f,
            3513.165f,759.825f,3518.115f,767.405f,3523.065f,774.985f,3528.015f,782.560f,3532.965f,790.140f,
            3537.915f,797.720f,3542.865f,805.300f,3546.425f,809.500f,3549.985f,813.695f,3555.345f,819.295f,
            3560.705f,824.895f,3566.065f,830.495f,3570.430f,834.505f,3574.790f,838.515f,3580.845f,843.170f,
            3586.905f,847.825f,3592.960f,852.480f,3599.015f,857.135f,3604.875f,861.260f,3610.730f,865.385f,
            3616.590f,869.510f,3623.060f,873.425f,3629.535f,877.340f,3636.005f,881.255f,3637.670f,887.390f,
            3639.330f,893.520f,3640.995f,899.655f,3641.965f,908.925f,3642.930f,918.195f,3643.900f,927.465f,
            3642.830f,936.690f,3641.760f,945.915f,3640.690f,955.140f,3639.620f,964.365f,3638.550f,973.590f,
            3637.480f,982.815f,3636.410f,992.040f,3635.340f,1001.265f,3634.275f,1010.495f,3633.205f,1019.720f,
            3632.135f,1028.945f,3631.065f,1038.170f,3629.995f,1047.395f,3628.925f,1056.620f,3627.855f,1065.845f,
            3626.785f,1075.070f,3625.715f,1084.295f,3624.645f,1093.520f,3617.495f,1092.690f,3610.340f,1091.860f,
            3611.400f,1082.720f,3612.460f,1073.585f,3613.520f,1064.445f,3614.580f,1055.310f,3615.640f,1046.170f,
            3616.700f,1037.035f,3617.760f,1027.895f,3618.820f,1018.760f,3619.880f,1009.620f,3620.935f,1000.480f,
            3621.995f,991.345f,3623.055f,982.205f,3624.115f,973.070f,3625.175f,963.930f,3626.235f,954.795f,
            3627.295f,945.655f,3628.355f,936.520f,3629.415f,927.380f,3628.675f,920.300f,3627.935f,913.225f,
            3627.195f,906.145f,3620.410f,903.110f,3613.625f,900.075f,3606.980f,895.775f,3600.330f,891.475f,
            3592.900f,886.470f,3585.470f,881.465f,3578.035f,876.455f,3570.605f,871.450f,3565.485f,867.035f,
            3560.365f,862.620f,3555.245f,858.205f,3546.120f,860.475f,3536.995f,862.740f,3531.950f,855.175f,
            3526.910f,847.615f,3521.865f,840.050f,3516.820f,832.490f,3511.775f,824.925f,3506.735f,817.365f,
            3501.690f,809.800f,3496.645f,802.240f,3491.605f,794.675f,3486.560f,787.110f,3481.515f,779.550f,
            3476.470f,771.985f,3471.430f,764.425f,3466.385f,756.860f,3461.340f,749.300f,3456.295f,741.735f,
            3451.255f,734.175f,3446.210f,726.610f,3445.250f,678.365f,3447.805f,682.940f,3449.070f,682.305f,
            3445.470f,674.310f,3432.275f,619.000f,3439.175f,619.000f,3446.070f,619.000f,3432.150f,632.000f,
            3439.050f,632.000f,3445.950f,632.000f,3438.930f,645.000f,3432.030f,645.000f,3445.830f,645.000f,
            3431.910f,658.000f,3439.305f,658.000f,3446.700f,658.000f,3430.730f,671.000f,3440.190f,671.000f,
            3449.655f,671.000f,3459.115f,671.000f,3439.745f,684.000f,3431.335f,684.000f,3456.560f,684.000f,
            3464.965f,684.000f,3448.150f,684.000f,3438.590f,697.000f,3446.980f,697.000f,3472.140f,697.000f,
            3455.365f,697.000f,3463.755f,697.000f,3454.720f,710.000f,3446.080f,710.000f,3471.995f,710.000f,
            3480.630f,710.000f,3463.355f,710.000f,3462.910f,723.000f,3454.175f,723.000f,3480.385f,723.000f,
            3489.120f,723.000f,3471.650f,723.000f,3452.470f,736.000f,3461.500f,736.000f,3488.580f,736.000f,
            3497.610f,736.000f,3479.555f,736.000f,3470.525f,736.000f,3461.140f,749.000f,3470.130f,749.000f,
            3497.110f,749.000f,3506.100f,749.000f,3479.125f,749.000f,3488.115f,749.000f,3469.815f,762.000f,
            3478.770f,762.000f,3505.630f,762.000f,3514.585f,762.000f,3496.675f,762.000f,3487.725f,762.000f,
            3514.155f,775.000f,3487.400f,775.000f,3478.480f,775.000f,3523.075f,775.000f,3505.235f,775.000f,
            3496.320f,775.000f,3522.685f,788.000f,3513.805f,788.000f,3496.040f,788.000f,3487.155f,788.000f,
            3531.570f,788.000f,3504.920f,788.000f,3495.820f,801.000f,3504.665f,801.000f,3531.210f,801.000f,
            3540.055f,801.000f,3522.360f,801.000f,3513.515f,801.000f,3504.490f,814.000f,3513.645f,814.000f,
            3541.120f,814.000f,3550.275f,814.000f,3531.960f,814.000f,3522.805f,814.000f,3542.895f,827.000f,
            3523.070f,827.000f,3513.160f,827.000f,3552.810f,827.000f,3562.720f,827.000f,3532.985f,827.000f,
            3558.425f,840.000f,3521.830f,840.000f,3530.980f,840.000f,3567.570f,840.000f,3576.720f,840.000f,
            3549.275f,840.000f,3540.125f,840.000f,3575.595f,853.000f,3530.500f,853.000f,3539.520f,853.000f,
            3584.615f,853.000f,3593.635f,853.000f,3566.575f,853.000f,3557.560f,853.000f,3548.540f,853.000f,
            3592.675f,866.000f,3564.285f,866.000f,3573.750f,866.000f,3602.140f,866.000f,3611.605f,866.000f,
            3583.215f,866.000f,3607.045f,879.000f,3581.810f,879.000f,3590.220f,879.000f,3623.870f,879.000f,
            3632.280f,879.000f,3598.635f,879.000f,3615.455f,879.000f,3629.475f,892.000f,3601.140f,892.000f,
            3610.585f,892.000f,3638.920f,892.000f,3620.030f,892.000f,3624.635f,905.000f,3633.095f,905.000f,
            3641.555f,905.000f,3635.670f,918.000f,3628.435f,918.000f,3642.910f,918.000f,3628.995f,931.000f,
            3636.245f,931.000f,3643.490f,931.000f,3627.485f,944.000f,3634.735f,944.000f,3641.980f,944.000f,
            3633.230f,957.000f,3625.980f,957.000f,3640.475f,957.000f,3624.470f,970.000f,3631.720f,970.000f,
            3638.965f,970.000f,3630.215f,983.000f,3622.965f,983.000f,3637.460f,983.000f,3621.455f,996.000f,
            3628.705f,996.000f,3635.950f,996.000f,3619.950f,1009.000f,3627.200f,1009.000f,3634.450f,1009.000f,
            3625.695f,1022.000f,3618.445f,1022.000f,3632.940f,1022.000f,3616.935f,1035.000f,3624.185f,1035.000f,
            3631.435f,1035.000f,3622.680f,1048.000f,3615.430f,1048.000f,3629.925f,1048.000f,3613.920f,1061.000f,
            3621.170f,1061.000f,3628.415f,1061.000f,3612.410f,1074.000f,3619.660f,1074.000f,3626.910f,1074.000f,
            3610.905f,1087.000f,3618.155f,1087.000f,3625.400f,1087.000f,
        };
        static readonly int[] Partitions={
            0,0,0,1,0,6171,1,1232,1,2,6171,6297,
            2,1276,2,3,6297,6327,3,1288,3,4,6327,6393,
            4,1312,4,5,6393,7644,5,1599,5,6,7644,7770,
            6,1643,6,7,7770,7794,7,1653,7,8,7794,7806,
            8,1659,8,9,7806,7818,9,1665,9,10,7818,7824,
            10,1669,10,11,7824,7854,11,1681,11,12,7854,7914,
            11,1703,12,13,7914,7926,11,1709,13,14,7926,7932,
            11,1713,14,15,7932,7950,11,1721,15,16,7950,7965,
            11,1728,16,17,7965,7974,11,1733,17,18,7974,8040,
            11,1757,18,19,8040,8307,12,1848,19,21,8307,10263,
            13,2340,21,22,10263,11019,14,2546,22,24,11019,12204,
        };
        static readonly int[] Ends={
            235,1276,1288,1312,1427,1643,1653,1659,1665,1669,1681,1703,1709,1713,1721,
            1728,1733,1757,1848,2090,2100,2456,2687,2691,
        };
        static readonly int[] Index={
            50,235,236,236,237,51,51,50,236,238,46,45,46,238,239,240,241,52,
            52,237,236,242,49,243,46,239,47,236,240,52,240,236,235,244,47,239,
            240,235,242,243,48,244,47,244,48,49,242,235,48,243,49,44,245,246,
            247,248,53,53,241,240,239,238,44,249,243,250,240,247,53,251,240,242,
            246,239,44,251,242,249,240,251,247,250,244,246,239,246,244,243,249,242,
            244,250,243,43,252,253,254,255,54,54,248,247,246,245,43,256,249,257,
            247,254,54,258,247,251,253,246,43,258,251,256,247,258,254,257,250,253,
            246,253,250,249,256,251,250,257,249,42,259,260,261,262,55,55,255,254,
            253,252,42,263,256,264,254,261,55,256,263,258,260,253,42,258,265,254,
            261,254,265,264,257,260,253,260,257,265,258,263,257,264,256,41,266,267,
            268,269,56,56,262,261,260,259,41,270,263,271,261,268,56,263,270,265,
            267,260,41,265,272,261,268,261,272,271,264,267,260,267,264,272,265,270,
            264,271,263,40,273,274,275,276,57,57,269,268,267,266,40,271,274,277,
            268,275,57,270,278,272,274,267,40,272,279,268,275,268,279,271,277,270,
            274,271,267,279,272,278,278,270,277,39,280,281,282,283,59,58,276,275,
            274,273,39,277,281,284,58,282,59,282,58,275,281,274,39,278,284,285,
            275,286,282,286,275,279,281,277,274,279,285,286,285,279,278,284,278,277,
            281,287,288,289,290,60,289,283,282,281,280,38,284,288,291,283,289,60,
            292,282,286,287,281,38,285,291,293,282,292,289,293,286,285,288,284,281,
            286,293,292,291,285,284,288,294,295,296,297,61,296,290,289,288,287,37,
            291,295,298,290,296,61,299,289,292,294,288,37,293,298,300,289,299,296,
            300,292,293,295,291,288,292,300,299,298,293,291,295,301,302,303,304,62,
            303,297,296,295,294,36,298,302,305,297,303,62,306,296,299,301,295,36,
            300,305,307,296,306,303,307,299,300,302,298,295,299,307,306,305,300,298,
            34,308,309,310,311,63,310,304,303,302,301,35,302,34,309,304,310,63,
            312,303,306,34,302,35,305,309,313,303,312,310,314,306,307,309,305,302,
            307,313,314,306,314,312,313,307,305,33,315,316,317,318,64,64,311,310,
            309,308,33,319,314,320,310,317,64,321,310,312,316,309,33,321,312,319,
            310,321,317,320,313,316,309,316,313,314,319,312,313,320,314,32,322,323,
            324,325,65,65,318,317,316,315,32,326,319,327,317,324,65,319,326,321,
            323,316,32,321,328,317,324,317,328,327,320,323,316,323,320,328,321,326,
            320,327,319,31,329,330,331,332,66,66,325,324,323,322,31,333,326,334,
            324,331,66,326,333,328,330,323,31,328,335,324,331,324,335,334,327,330,
            323,330,327,335,328,333,327,334,326,30,336,337,338,339,67,67,332,331,
            330,329,30,340,333,341,331,338,67,333,340,335,337,330,30,335,342,331,
            338,331,342,341,334,337,330,337,334,342,335,340,334,341,333,29,343,344,
            345,346,68,68,339,338,337,336,29,341,344,347,338,345,68,340,348,342,
            344,337,29,342,349,338,345,338,349,341,347,340,344,341,337,349,342,348,
            348,340,347,344,350,351,352,353,70,69,346,345,344,343,28,347,351,354,
            69,352,70,352,69,345,350,344,28,348,354,355,345,356,352,356,345,349,
            351,347,344,349,355,356,355,349,348,354,348,347,351,357,358,359,360,71,
            359,353,352,351,350,27,354,358,361,353,359,71,362,352,356,357,351,27,
            355,361,363,352,362,359,363,356,355,358,354,351,356,363,362,361,355,354,
            358,364,365,366,367,72,366,360,359,358,357,26,361,365,368,360,366,72,
            369,359,362,364,358,26,363,368,370,359,369,366,370,362,363,365,361,358,
            362,370,369,368,363,361,365,371,372,373,374,73,373,367,366,365,364,25,
            368,372,375,367,373,73,376,366,369,371,365,25,370,375,377,366,376,373,
            377,369,370,372,368,365,369,377,376,375,370,368,378,23,379,380,381,74,
            380,374,373,372,371,24,372,23,378,374,380,74,382,373,376,23,372,24,
            375,378,383,373,382,380,384,376,377,378,375,372,377,383,384,376,384,382,
            383,377,375,22,385,386,387,388,75,75,381,380,378,379,22,389,384,390,
            380,387,75,391,380,382,386,378,22,391,382,389,380,391,387,390,383,386,
            378,386,383,384,389,382,383,390,384,21,392,393,394,395,76,76,388,387,
            386,385,21,396,389,397,387,394,76,389,396,391,393,386,21,391,398,387,
            394,387,398,397,390,393,386,393,390,398,391,396,390,397,389,20,399,400,
            401,402,77,77,395,394,393,392,20,403,396,404,394,401,77,396,403,398,
            400,393,20,398,405,394,401,394,405,404,397,400,393,400,397,405,398,403,
            397,404,396,19,406,407,408,409,78,78,402,401,400,399,19,404,407,410,
            401,408,78,403,411,405,407,400,19,405,412,401,408,401,412,404,410,403,
            407,404,400,412,405,411,411,403,410,18,413,414,415,416,79,79,409,408,
            407,406,18,410,414,417,408,415,79,411,418,412,414,407,18,412,419,408,
            415,408,419,410,417,411,414,410,407,419,412,418,418,411,417,414,420,421,
            422,423,81,80,416,415,414,413,17,417,421,424,80,422,81,422,80,415,
            420,414,17,418,424,425,415,426,422,426,415,419,421,417,414,419,425,426,
            425,419,418,424,418,417,421,427,428,429,430,82,429,423,422,421,420,16,
            424,428,431,423,429,82,432,422,426,427,421,16,425,431,433,422,432,429,
            433,426,425,428,424,421,426,433,432,431,425,424,428,434,435,436,437,83,
            436,430,429,428,427,15,431,435,438,430,436,83,439,429,432,434,428,15,
            433,438,440,429,439,436,440,432,433,435,431,428,432,440,439,438,433,431,
            13,441,442,443,444,84,443,437,436,435,434,14,435,13,442,437,443,84,
            445,436,439,13,435,14,438,442,446,436,445,443,447,439,440,442,438,435,
            440,446,447,439,447,445,446,440,438,12,448,449,450,451,85,85,444,443,
            442,441,12,452,447,453,443,450,85,454,443,445,449,442,12,454,445,452,
            443,454,450,453,446,449,442,449,446,447,452,445,446,453,447,11,455,456,
            457,458,86,86,451,450,449,448,11,459,452,460,450,457,86,452,459,454,
            456,449,11,454,461,450,457,450,461,460,453,456,449,456,453,461,454,459,
            453,460,452,10,462,463,464,465,87,87,458,457,456,455,10,466,459,467,
            457,464,87,459,466,461,463,456,10,461,468,457,464,457,468,467,460,463,
            456,463,460,468,461,466,460,467,459,9,469,470,471,472,88,88,465,464,
            463,462,9,473,466,474,464,471,88,466,473,468,470,463,9,468,475,464,
            471,464,475,474,467,470,463,470,467,475,468,473,467,474,466,8,476,477,
            478,479,89,89,472,471,470,469,8,474,477,480,471,478,89,473,481,475,
            477,470,8,475,482,471,478,471,482,474,480,473,477,474,470,482,475,481,
            481,473,480,7,483,484,485,486,91,90,479,478,477,476,7,480,484,487,
            90,485,91,485,90,478,484,477,7,481,487,488,478,489,485,489,478,482,
            484,480,477,482,488,489,488,482,481,487,481,480,484,490,491,492,493,92,
            492,486,485,484,483,6,487,491,494,486,492,92,495,485,489,490,484,6,
            488,494,496,485,495,492,496,489,488,491,487,484,489,496,495,494,488,487,
            491,497,498,499,500,93,499,493,492,491,490,5,494,498,501,493,499,93,
            502,492,495,497,491,5,496,501,503,492,502,499,503,495,496,498,494,491,
            495,503,502,501,496,494,498,504,505,506,507,94,506,500,499,498,497,4,
            501,505,508,500,506,94,509,499,502,504,498,4,503,508,510,499,509,506,
            510,502,503,505,501,498,502,510,509,508,503,501,511,2,512,513,514,95,
            513,507,506,505,504,3,505,2,511,507,513,95,515,506,509,2,505,3,
            508,511,516,506,515,513,517,509,510,511,508,505,510,516,517,509,517,515,
            516,510,508,1,518,519,520,521,96,96,514,513,511,512,1,522,517,523,
            513,520,96,524,513,515,519,511,1,524,515,522,513,524,520,523,516,519,
            511,519,516,517,522,515,516,523,517,0,525,526,527,528,98,527,521,520,
            519,518,0,523,526,529,97,527,98,521,527,97,526,519,0,522,529,530,
            527,520,531,531,520,524,519,526,523,522,532,524,531,524,532,523,529,522,
            532,522,530,533,527,534,526,525,234,234,535,536,533,537,99,534,531,538,
            536,526,234,526,536,539,528,533,99,538,532,540,526,539,529,529,539,541,
            527,533,528,540,530,541,529,541,530,531,534,527,530,540,532,532,538,531,
            542,537,533,536,535,233,233,543,544,542,545,100,546,533,534,544,536,233,
            539,544,547,537,542,100,540,548,538,544,539,536,548,540,549,542,533,546,
            549,541,547,539,547,541,538,550,534,546,534,550,541,549,540,550,538,548,
            101,545,542,544,543,232,232,551,552,553,554,102,553,542,555,552,544,232,
            544,552,556,101,553,102,555,546,557,544,556,547,547,556,558,542,553,101,
            557,550,559,547,558,549,549,558,560,546,555,542,559,548,560,549,560,548,
            550,557,546,548,559,550,561,553,562,552,551,231,231,563,564,561,565,103,
            562,555,566,564,552,231,552,564,567,554,561,103,566,557,568,552,567,556,
            556,567,569,553,561,554,568,559,570,556,569,558,558,569,571,555,562,553,
            570,560,571,558,571,560,557,566,555,560,570,559,559,568,557,105,572,573,
            574,130,129,129,575,574,574,576,131,130,574,131,104,565,561,564,563,230,
            230,577,578,579,580,106,579,573,572,581,562,582,578,564,230,564,578,583,
            573,579,106,579,572,104,582,562,566,564,583,567,567,583,584,579,104,585,
            582,566,586,567,584,569,569,584,587,561,585,104,586,568,588,569,587,571,
            571,587,589,585,561,581,588,570,589,571,589,570,562,581,561,570,588,568,
            568,586,566,590,127,591,592,593,132,592,576,574,594,575,128,127,590,128,
            576,592,132,594,574,575,128,590,594,574,594,592,579,107,580,578,577,229,
            229,595,596,597,598,108,597,579,599,596,578,229,578,596,600,107,597,108,
            599,585,601,578,600,583,583,600,602,579,597,107,601,581,603,583,602,584,
            584,602,604,585,599,579,603,582,605,584,604,587,587,604,606,581,601,585,
            605,586,607,587,606,589,589,606,608,582,603,581,607,588,608,589,608,588,
            586,605,582,588,607,586,609,125,610,611,612,133,611,592,613,614,591,126,
            125,609,126,593,611,133,613,594,615,591,614,590,126,609,614,592,611,593,
            590,616,594,590,614,616,594,613,592,615,594,616,617,597,618,596,595,228,
            228,619,620,617,621,109,618,599,622,620,596,228,596,620,623,598,617,109,
            622,601,624,596,623,600,600,623,625,597,617,598,624,603,626,600,625,602,
            602,625,627,599,618,597,626,605,628,602,627,604,604,627,629,601,622,599,
            628,607,630,604,629,606,606,629,631,603,624,601,630,608,631,606,631,608,
            605,626,603,608,630,607,607,628,605,632,123,633,634,635,134,634,612,611,
            636,610,124,123,632,124,612,634,134,615,637,613,610,636,609,124,632,636,
            634,611,638,616,639,615,640,609,636,609,640,614,613,638,611,614,641,616,
            641,614,640,638,613,637,639,616,641,637,615,639,111,110,621,620,619,227,
            227,642,643,644,645,111,111,621,617,643,620,227,620,643,646,617,644,111,
            644,617,618,620,646,623,623,646,647,644,618,648,648,618,622,623,647,625,
            625,647,649,648,622,650,650,622,624,625,649,627,627,649,651,650,624,652,
            652,624,626,627,651,629,629,651,653,652,626,654,654,626,628,629,653,631,
            631,653,655,654,628,656,656,628,630,631,655,630,656,630,655,121,657,658,
            659,660,136,135,635,634,661,633,122,122,121,658,135,659,136,659,135,634,
            633,661,632,122,658,661,634,662,659,662,634,638,663,636,632,632,661,663,
            638,664,662,664,638,637,665,640,636,636,663,665,637,666,664,666,637,639,
            667,641,640,640,665,667,639,668,666,668,639,641,641,667,668,669,645,644,
            643,642,226,226,670,671,669,672,112,673,644,648,671,643,226,643,671,674,
            645,669,112,675,648,650,674,646,643,647,674,676,669,644,673,677,650,652,
            674,647,646,649,676,678,648,675,673,679,652,654,676,649,647,651,678,680,
            650,677,675,681,654,656,678,651,649,653,680,682,652,679,677,683,656,655,
            680,653,651,655,682,683,654,681,679,682,655,653,656,683,681,119,684,685,
            686,687,137,686,659,688,689,657,120,120,119,685,660,686,137,664,690,662,
            657,689,658,120,685,689,659,686,660,666,691,664,692,658,689,658,692,661,
            662,688,659,668,693,666,694,661,692,661,694,663,688,662,690,667,695,668,
            696,663,694,663,696,665,690,664,691,665,697,667,697,665,696,691,666,693,
            695,667,697,693,668,695,114,113,672,671,670,225,698,224,699,700,701,115,
            114,672,669,698,671,225,224,698,225,114,700,115,700,114,669,702,674,671,
            671,698,702,669,703,700,703,669,673,704,676,674,674,702,704,673,705,703,
            705,673,675,706,678,676,676,704,706,675,707,705,707,675,677,708,680,678,
            678,706,708,677,709,707,709,677,679,710,682,680,680,708,710,679,711,709,
            711,679,681,712,683,682,682,710,712,681,713,711,713,681,683,683,712,713,
            117,714,715,716,717,138,716,687,686,718,684,118,118,117,715,687,716,138,
            690,719,688,684,718,685,118,715,718,716,686,720,691,721,690,722,685,718,
            685,722,689,688,720,686,693,723,691,724,689,722,689,724,692,720,688,719,
            695,725,693,726,692,724,692,726,694,719,690,721,697,727,695,728,694,726,
            694,728,696,721,691,723,696,729,697,729,696,728,723,693,725,727,697,729,
            725,695,727,730,701,700,731,699,223,223,732,731,733,734,140,733,717,716,
            735,714,116,736,700,703,699,731,698,698,731,737,139,733,140,717,733,139,
            714,738,715,739,703,705,698,737,702,702,737,740,733,716,741,719,742,720,
            743,715,738,744,705,707,702,740,704,706,740,745,720,741,716,746,721,747,
            715,743,718,748,707,709,740,706,704,708,745,749,741,720,742,725,750,723,
            751,718,743,752,711,753,745,708,706,710,749,754,742,719,746,755,727,756,
            718,751,722,753,711,713,749,710,708,712,754,757,721,746,719,728,758,729,
            759,722,751,757,713,712,754,712,710,723,747,721,760,726,761,722,759,724,
            753,713,757,747,723,750,761,724,759,711,752,709,750,725,755,748,709,752,
            727,755,725,707,748,744,729,756,727,705,744,739,756,729,758,703,739,736,
            758,728,760,700,736,730,726,760,728,701,730,116,724,761,726,735,116,730,
            714,735,738,762,733,763,764,732,222,222,765,764,762,766,141,763,741,767,
            732,764,731,731,764,768,734,762,141,767,742,769,731,768,737,737,768,770,
            733,762,734,769,746,771,737,770,740,740,770,772,741,763,733,771,747,773,
            740,772,745,745,772,774,742,767,741,773,750,775,745,774,749,749,774,776,
            746,769,742,775,755,777,749,776,754,754,776,778,747,771,746,777,756,779,
            754,778,757,757,778,780,750,773,747,779,758,781,757,780,753,753,780,782,
            755,775,750,781,760,783,753,782,752,752,782,784,756,777,755,783,761,785,
            752,784,748,748,784,786,758,779,756,785,759,787,748,786,744,744,786,788,
            760,781,758,787,751,789,744,788,739,739,788,790,761,783,760,789,743,791,
            739,790,736,736,790,792,759,785,761,791,738,793,736,792,730,730,792,794,
            751,787,759,793,735,794,730,794,735,743,789,751,735,793,738,738,791,743,
            795,766,762,764,765,221,221,796,797,766,795,142,798,763,799,797,764,221,
            800,768,801,795,762,798,799,767,802,801,764,797,803,770,800,763,798,762,
            802,769,804,764,801,768,805,772,803,767,799,763,804,771,806,768,800,770,
            807,774,805,769,802,767,806,773,808,770,803,772,809,776,807,771,804,769,
            808,775,810,772,805,774,811,778,809,773,806,771,810,777,812,774,807,776,
            813,780,811,775,808,773,812,779,814,776,809,778,815,782,813,777,810,775,
            814,781,816,778,811,780,817,784,815,779,812,777,816,783,818,780,813,782,
            819,786,817,781,814,779,818,785,820,782,815,784,821,788,819,783,816,781,
            820,787,822,784,817,786,823,790,821,785,818,783,822,789,824,786,819,788,
            825,794,826,787,820,785,827,793,825,788,821,790,794,825,793,789,822,787,
            826,792,823,790,823,792,824,791,827,791,824,789,792,826,794,793,827,791,
            205,828,829,143,795,798,219,796,220,219,830,831,798,832,144,144,143,798,
            796,219,797,833,800,834,832,835,836,832,798,835,831,797,219,837,803,833,
            802,836,835,836,802,838,797,831,839,803,837,805,804,838,802,838,804,840,
            834,839,831,841,805,837,806,840,804,840,806,842,839,834,800,843,807,841,
            808,842,806,842,808,844,800,833,803,845,809,843,810,844,808,844,810,846,
            805,841,807,847,811,845,812,846,810,846,812,848,807,843,809,849,813,847,
            814,848,812,848,814,850,809,845,811,851,815,849,816,850,814,850,816,852,
            811,847,813,853,817,851,818,852,816,852,818,854,813,849,815,855,819,853,
            820,854,818,854,820,856,815,851,817,857,821,855,822,856,820,856,822,858,
            817,853,819,859,823,857,824,858,822,858,824,860,819,855,821,861,826,859,
            827,860,824,860,827,862,821,857,823,862,825,861,825,862,827,823,859,826,
            826,861,825,204,863,864,865,866,215,212,867,213,868,211,869,870,208,871,
            871,207,864,204,829,828,829,204,864,214,865,215,211,868,212,864,207,206,
            829,864,206,213,865,214,869,210,872,207,871,208,865,213,867,208,870,209,
            867,212,868,872,209,870,210,869,211,209,872,210,145,832,836,831,830,218,
            873,866,865,864,863,203,203,874,875,836,876,146,146,145,836,877,831,218,
            878,866,873,875,864,203,864,875,879,876,838,880,876,836,838,831,881,834,
            882,865,867,864,879,871,871,879,883,840,880,838,880,840,884,885,834,881,
            216,878,217,871,883,870,870,883,886,842,884,840,887,844,888,834,885,833,
            889,867,868,870,886,872,872,886,890,884,842,887,848,891,846,892,833,885,
            893,869,890,872,890,869,844,887,842,852,894,850,833,892,837,869,893,868,
            846,888,844,895,854,896,897,837,892,889,868,893,888,846,891,858,898,856,
            837,897,841,867,889,882,891,848,899,900,860,901,902,841,897,865,882,873,
            850,899,848,901,862,903,841,902,843,866,878,216,899,850,894,903,861,904,
            905,843,902,906,217,878,894,852,895,904,859,907,843,905,845,217,906,218,
            854,895,852,907,857,908,909,845,905,218,906,877,856,896,854,908,855,910,
            845,909,847,831,877,881,896,856,898,847,911,849,911,847,909,898,858,900,
            912,849,911,860,900,858,849,912,851,862,901,860,913,851,912,861,903,862,
            851,913,853,859,904,861,910,853,913,857,907,859,853,910,855,855,908,857,
            880,147,876,875,874,202,202,914,915,880,916,148,147,880,148,915,875,202,
            917,879,918,916,884,919,916,880,884,918,875,915,920,883,917,887,919,884,
            919,887,921,875,918,879,922,886,920,888,921,887,921,888,923,879,917,883,
            924,890,922,891,923,888,923,891,925,883,920,886,926,893,924,899,925,891,
            925,899,927,886,922,890,928,889,926,894,927,899,927,894,929,890,924,893,
            930,882,928,895,929,894,929,895,931,893,926,889,932,873,930,896,931,895,
            931,896,933,889,928,882,934,878,932,898,933,896,933,898,935,882,930,873,
            936,906,934,900,935,898,935,900,937,873,932,878,938,877,936,901,937,900,
            937,901,939,878,934,906,940,881,938,903,939,901,939,903,941,906,936,877,
            942,885,940,904,941,903,941,904,943,877,938,881,944,892,942,907,943,904,
            943,907,945,881,940,885,946,897,944,908,945,907,945,908,947,885,942,892,
            948,902,946,910,947,908,947,910,949,892,944,897,950,951,948,952,949,910,
            949,952,953,897,946,902,954,909,950,912,953,952,953,912,955,902,948,951,
            955,911,954,911,955,912,951,950,909,909,954,911,149,916,919,915,914,201,
            201,956,957,919,958,150,150,149,919,957,915,201,959,918,960,958,921,961,
            958,919,921,960,915,957,917,962,920,923,961,921,961,923,963,915,960,918,
            920,964,922,925,963,923,963,925,965,918,959,917,922,966,924,927,965,925,
            965,927,967,962,917,959,924,968,926,929,967,927,967,929,969,964,920,962,
            970,928,968,931,969,929,969,931,971,966,922,964,972,930,970,933,971,931,
            971,933,973,968,924,966,974,932,972,935,973,933,973,935,975,926,968,928,
            976,934,974,937,975,935,975,937,977,928,970,930,978,936,976,939,977,937,
            977,939,979,930,972,932,980,938,978,941,979,939,979,941,981,932,974,934,
            982,940,980,943,981,941,981,943,983,934,976,936,984,942,982,945,983,943,
            983,945,985,936,978,938,986,944,984,947,985,945,985,947,987,938,980,940,
            988,946,986,949,987,947,987,949,989,940,982,942,990,948,988,953,989,949,
            989,953,991,942,984,944,992,950,990,955,991,953,991,955,993,944,986,946,
            993,954,992,954,993,955,946,988,948,950,992,954,948,990,950,151,958,961,
            957,956,200,200,994,995,961,996,152,152,151,961,995,957,200,957,995,997,
            963,998,996,996,961,963,997,960,957,960,997,999,965,1000,998,998,963,965,
            999,959,960,959,999,1001,967,1002,1000,1000,965,967,1001,962,959,962,1001,1003,
            969,1004,1002,1002,967,969,1003,964,962,964,1003,1005,971,1006,1004,1004,969,971,
            1005,966,964,966,1005,1007,973,1008,1006,1006,971,973,1007,968,966,968,1007,1009,
            975,1010,1008,1008,973,975,1009,970,968,970,1009,1011,977,1012,1010,1010,975,977,
            1011,972,970,972,1011,1013,979,1014,1012,1012,977,979,1013,974,972,974,1013,1015,
            981,1016,1014,1014,979,981,1015,976,974,976,1015,1017,983,1018,1016,1016,981,983,
            1017,978,976,978,1017,1019,985,1020,1018,1018,983,985,1019,980,978,980,1019,1021,
            987,1022,1020,1020,985,987,1021,982,980,982,1021,1023,989,1024,1022,1022,987,989,
            1023,984,982,984,1023,1025,991,1026,1024,1024,989,991,1025,986,984,986,1025,1027,
            993,1028,1026,1026,991,993,1027,988,986,988,1027,1029,992,1030,1028,1028,993,992,
            1029,990,988,990,1029,1030,1030,992,990,998,153,996,995,994,199,199,1031,1032,
            1000,1033,154,153,998,154,1032,995,199,995,1032,1034,1033,1000,1035,154,998,1000,
            995,1034,997,997,1034,1036,1002,1037,1035,1035,1000,1002,1036,999,997,999,1036,1038,
            1004,1039,1037,1037,1002,1004,1038,1001,999,1001,1038,1040,1006,1041,1039,1039,1004,1006,
            1040,1003,1001,1003,1040,1042,1008,1043,1041,1041,1006,1008,1042,1005,1003,1007,1042,1044,
            1010,1045,1043,1043,1008,1010,1042,1007,1005,1009,1044,1046,1012,1047,1045,1045,1010,1012,
            1044,1009,1007,1011,1046,1048,1014,1049,1047,1047,1012,1014,1046,1011,1009,1013,1048,1050,
            1016,1051,1049,1049,1014,1016,1048,1013,1011,1015,1050,1052,1018,1053,1051,1051,1016,1018,
            1050,1015,1013,1017,1052,1054,1020,1055,1053,1053,1018,1020,1052,1017,1015,1019,1054,1056,
            1022,1057,1055,1055,1020,1022,1054,1019,1017,1021,1056,1058,1024,1059,1057,1057,1022,1024,
            1056,1021,1019,1023,1058,1060,1026,1061,1059,1059,1024,1026,1058,1023,1021,1025,1060,1062,
            1028,1063,1061,1061,1026,1028,1060,1025,1023,1027,1062,1064,1030,1065,1063,1063,1028,1030,
            1062,1027,1025,1029,1064,1065,1065,1030,1029,1064,1029,1027,1035,155,1033,1032,1031,198,
            198,1066,1067,1037,1068,156,155,1035,156,1067,1032,198,1032,1067,1069,1068,1037,1070,
            156,1035,1037,1032,1069,1034,1071,1036,1072,1039,1070,1037,1070,1039,1073,1072,1034,1069,
            1074,1038,1071,1041,1073,1039,1073,1041,1075,1034,1072,1036,1076,1040,1074,1043,1075,1041,
            1075,1043,1077,1036,1071,1038,1078,1042,1076,1045,1077,1043,1077,1045,1079,1038,1074,1040,
            1080,1044,1078,1047,1079,1045,1079,1047,1081,1040,1076,1042,1082,1046,1080,1049,1081,1047,
            1081,1049,1083,1042,1078,1044,1084,1048,1082,1051,1083,1049,1083,1051,1085,1044,1080,1046,
            1086,1050,1084,1053,1085,1051,1085,1053,1087,1046,1082,1048,1088,1052,1086,1055,1087,1053,
            1087,1055,1089,1048,1084,1050,1090,1054,1088,1057,1089,1055,1089,1057,1091,1050,1086,1052,
            1092,1056,1090,1059,1091,1057,1091,1059,1093,1052,1088,1054,1094,1058,1092,1061,1093,1059,
            1093,1061,1095,1054,1090,1056,1096,1060,1094,1063,1095,1061,1095,1063,1097,1056,1092,1058,
            1098,1062,1096,1065,1097,1063,1097,1065,1099,1058,1094,1060,1099,1064,1098,1064,1099,1065,
            1060,1096,1062,1062,1098,1064,1070,157,1068,1067,1066,197,197,1100,1101,1073,1102,158,
            157,1070,158,1101,1067,197,1067,1101,1103,1102,1073,1104,158,1070,1073,1103,1069,1067,
            1069,1103,1105,1075,1106,1104,1104,1073,1075,1105,1072,1069,1072,1105,1107,1077,1108,1106,
            1106,1075,1077,1107,1071,1072,1071,1107,1109,1079,1110,1108,1108,1077,1079,1109,1074,1071,
            1074,1109,1111,1081,1112,1110,1110,1079,1081,1111,1076,1074,1076,1111,1113,1083,1114,1112,
            1112,1081,1083,1113,1078,1076,1078,1113,1115,1085,1116,1114,1114,1083,1085,1115,1080,1078,
            1080,1115,1117,1087,1118,1116,1116,1085,1087,1117,1082,1080,1082,1117,1119,1089,1120,1118,
            1118,1087,1089,1119,1084,1082,1084,1119,1121,1091,1122,1120,1120,1089,1091,1121,1086,1084,
            1086,1121,1123,1093,1124,1122,1122,1091,1093,1123,1088,1086,1088,1123,1125,1095,1126,1124,
            1124,1093,1095,1125,1090,1088,1090,1125,1127,1097,1128,1126,1126,1095,1097,1127,1092,1090,
            1092,1127,1129,1099,1130,1128,1128,1097,1099,1129,1094,1092,1094,1129,1131,1098,1132,1130,
            1130,1099,1098,1131,1096,1094,1096,1131,1132,1132,1098,1096,1104,159,1102,1101,1100,196,
            196,1133,1134,1106,1135,160,159,1104,160,1134,1101,196,1101,1134,1136,1106,1137,1135,
            160,1104,1106,1136,1103,1101,1103,1136,1138,1108,1139,1137,1137,1106,1108,1138,1105,1103,
            1105,1138,1140,1110,1141,1139,1139,1108,1110,1140,1107,1105,1107,1140,1142,1112,1143,1141,
            1141,1110,1112,1142,1109,1107,1109,1142,1144,1114,1145,1143,1143,1112,1114,1144,1111,1109,
            1113,1144,1146,1116,1147,1145,1145,1114,1116,1144,1113,1111,1115,1146,1148,1118,1149,1147,
            1147,1116,1118,1146,1115,1113,1117,1148,1150,1120,1151,1149,1149,1118,1120,1148,1117,1115,
            1119,1150,1152,1122,1153,1151,1151,1120,1122,1150,1119,1117,1121,1152,1154,1124,1155,1153,
            1153,1122,1124,1152,1121,1119,1123,1154,1156,1126,1157,1155,1155,1124,1126,1154,1123,1121,
            1125,1156,1158,1128,1159,1157,1157,1126,1128,1156,1125,1123,1127,1158,1160,1130,1161,1159,
            1159,1128,1130,1158,1127,1125,1129,1160,1162,1132,1163,1161,1161,1130,1132,1160,1129,1127,
            1131,1162,1163,1163,1132,1131,1162,1131,1129,161,1135,1137,1134,1133,195,195,194,1164,
            1139,1165,162,162,161,1137,1164,1134,195,1134,1164,1166,1165,1139,1167,162,1137,1139,
            1134,1166,1136,1136,1166,1168,1141,1167,1139,1167,1141,1169,1136,1168,1138,1170,1140,1171,
            1143,1169,1141,1169,1143,1172,1171,1138,1168,1173,1174,1170,1175,1172,1143,1172,1175,1176,
            1138,1171,1140,1177,1144,1173,1147,1176,1175,1176,1147,1178,1140,1170,1174,1179,1146,1177,
            1149,1178,1147,1178,1149,1180,1174,1173,1144,1181,1148,1179,1151,1180,1149,1180,1151,1182,
            1144,1177,1146,1183,1150,1181,1153,1182,1151,1182,1153,1184,1146,1179,1148,1185,1152,1183,
            1155,1184,1153,1184,1155,1186,1148,1181,1150,1187,1154,1185,1157,1186,1155,1186,1157,1188,
            1150,1183,1152,1189,1156,1187,1159,1188,1157,1188,1159,1190,1152,1185,1154,1191,1158,1189,
            1161,1190,1159,1190,1161,1192,1154,1187,1156,1193,1160,1191,1163,1192,1161,1192,1163,1194,
            1156,1189,1158,1194,1162,1193,1162,1194,1163,1158,1191,1160,1160,1193,1162,163,1165,1167,
            1166,1164,193,1177,187,1179,1195,1185,1183,1196,1181,1179,1181,1196,1197,1169,1198,164,
            164,163,1167,192,1166,193,1197,1183,1181,1183,1197,1195,1198,1169,1199,164,1167,1169,
            1166,192,1168,1185,1195,1200,1185,1200,1201,1172,1199,1169,1199,1172,1202,191,1168,192,
            1196,1179,187,1176,1202,1172,1202,1176,1203,1168,191,1171,1187,1201,1204,1178,1203,1176,
            1203,1178,1205,190,1171,191,1189,1204,1206,1180,1205,1178,1205,1180,1207,1171,190,1170,
            1201,1187,1185,1182,1207,1180,1207,1182,1208,189,1170,190,1191,1206,1209,1184,1208,1182,
            1208,1184,1210,1170,189,1173,1193,1209,1211,1186,1210,1184,1210,1186,1212,188,1173,189,
            1194,1211,1213,1188,1212,1186,1212,1188,1214,1173,188,1177,1214,1190,1215,1190,1214,1188,
            187,1177,188,1192,1215,1190,1204,1189,1187,1215,1192,1213,1206,1191,1189,1194,1213,1192,
            1209,1193,1191,1211,1194,1193,1199,165,1198,1197,1196,186,179,1206,180,1206,179,1209,
            1216,1209,179,1211,1216,1217,1202,1218,166,165,1199,166,185,1197,186,1215,1219,1220,
            1213,1217,1219,1202,1221,1218,166,1199,1202,184,1197,185,1214,1220,1222,1203,1223,1221,
            1221,1202,1203,1197,184,1195,1204,180,1206,1205,1224,1223,1223,1203,1205,183,1195,184,
            1212,1222,1225,1207,1226,1224,1224,1205,1207,1195,183,1200,1216,1211,1209,1208,1227,1226,
            1226,1207,1208,182,1200,183,1210,1225,1227,1222,1212,1214,1227,1208,1210,1200,182,1201,
            1220,1214,1215,1225,1210,1212,181,1201,182,1219,1215,1213,1201,181,1204,1217,1213,1211,
            180,1204,181,167,1218,1221,1217,1216,178,172,1227,173,171,1226,172,1226,1228,1224,
            1224,1228,1229,1223,1230,168,168,167,1221,177,1217,178,1227,172,1226,1228,1226,171,
            1230,1223,1231,168,1221,1223,1217,177,1219,1225,173,1227,1224,1231,1223,176,1219,177,
            173,1225,174,1231,1224,1229,1219,176,1220,1222,174,1225,175,1220,176,174,1222,175,
            1220,175,1222,1231,169,1230,1229,1228,170,169,1231,170,1231,1229,170,1271,1273,1272,
            1274,1271,1270,1268,1267,1266,1268,1265,1264,1268,1263,1262,1259,1261,1260,1251,1254,1253,
            1253,1252,1251,1256,1249,1257,1258,1247,1246,1244,1243,1242,1244,1240,1245,1238,1237,1236,
            1234,1233,1232,1271,1274,1273,1265,1268,1266,1268,1261,1259,1250,1254,1251,1241,1244,1242,
            1238,1236,1235,1234,1232,1275,1275,1274,1270,1263,1268,1264,1254,1250,1255,1240,1244,1241,
            1269,1234,1275,1275,1270,1269,1261,1268,1262,1255,1250,1256,1245,1240,1239,1234,1269,1235,
            1235,1269,1268,1239,1258,1245,1249,1256,1250,1258,1239,1238,1259,1235,1268,1248,1257,1249,
            1235,1259,1238,1247,1257,1248,1258,1238,1259,1257,1247,1258,1246,1245,1258,1276,1287,1286,
            1282,1285,1284,1284,1283,1282,1282,1281,1280,1279,1278,1277,1285,1276,1286,1280,1285,1282,
            1276,1279,1277,1276,1280,1279,1280,1276,1285,1310,1309,1308,1310,1307,1306,1306,1305,1304,
            1304,1303,1302,1301,1300,1299,1296,1298,1297,1296,1295,1294,1294,1293,1292,1291,1290,1289,
            1291,1288,1311,1307,1310,1308,1306,1304,1302,1298,1296,1299,1296,1294,1292,1288,1291,1289,
            1299,1310,1306,1306,1302,1301,1311,1296,1292,1292,1291,1311,1299,1306,1301,1296,1311,1299,
            1310,1299,1311,1400,1399,1398,1427,1428,1400,1400,1398,1427,1396,1429,1430,1431,1432,1401,
            1397,1428,1427,1430,1397,1396,1397,1430,1431,1428,1431,1401,1428,1397,1431,1394,1433,1434,
            1435,1436,1402,1435,1432,1431,1437,1429,1395,1395,1394,1434,1432,1435,1402,1429,1437,1430,
            1437,1395,1434,1435,1431,1438,1438,1430,1437,1430,1438,1431,1392,1439,1440,1441,1442,1404,
            1435,1403,1436,1443,1433,1393,1393,1392,1440,1403,1441,1404,1441,1403,1435,1443,1434,1433,
            1393,1440,1443,1435,1444,1441,1444,1435,1438,1445,1437,1434,1434,1443,1445,1438,1446,1444,
            1447,1438,1437,1437,1445,1447,1438,1447,1446,1390,1448,1449,1441,1450,1406,1406,1405,1442,
            1451,1439,1391,1391,1390,1449,1450,1441,1452,1406,1442,1441,1439,1451,1440,1391,1449,1451,
            1452,1444,1453,1452,1441,1444,1440,1454,1443,1440,1451,1454,1446,1453,1444,1453,1446,1455,
            1456,1443,1454,1443,1456,1445,1447,1455,1446,1455,1447,1457,1457,1445,1456,1445,1457,1447,
            1458,1388,1459,1453,1460,1408,1452,1407,1450,1461,1448,1389,1388,1458,1389,1460,1453,1462,
            1407,1452,1408,1448,1461,1449,1389,1458,1461,1455,1463,1462,1408,1452,1453,1464,1451,1449,
            1449,1461,1464,1457,1465,1463,1462,1453,1455,1466,1454,1451,1451,1464,1466,1456,1467,1465,
            1463,1455,1457,1467,1456,1454,1454,1466,1467,1465,1457,1456,1468,1386,1469,1462,1470,1409,
            1409,1460,1462,1471,1459,1387,1386,1468,1387,1470,1463,1472,1470,1462,1463,1459,1471,1458,
            1387,1468,1471,1465,1472,1463,1472,1465,1473,1458,1474,1461,1458,1471,1474,1467,1473,1465,
            1473,1467,1475,1476,1461,1474,1461,1476,1464,1466,1475,1467,1475,1466,1477,1477,1464,1476,
            1464,1477,1466,1478,1384,1479,1473,1480,1411,1472,1410,1470,1481,1469,1385,1384,1478,1385,
            1473,1482,1480,1410,1472,1411,1481,1468,1469,1385,1478,1481,1475,1483,1482,1411,1472,1473,
            1484,1471,1468,1468,1481,1484,1477,1485,1483,1482,1473,1475,1486,1474,1471,1471,1484,1486,
            1476,1487,1485,1483,1475,1477,1487,1476,1474,1474,1486,1487,1485,1477,1476,1488,1382,1489,
            1483,1490,1413,1412,1480,1482,1491,1479,1383,1382,1488,1383,1483,1492,1490,1413,1412,1482,
            1491,1478,1479,1383,1488,1491,1485,1493,1492,1413,1482,1483,1494,1481,1478,1478,1491,1494,
            1487,1495,1493,1492,1483,1485,1496,1484,1481,1481,1494,1496,1486,1497,1495,1493,1485,1487,
            1497,1486,1484,1484,1496,1497,1495,1487,1486,1380,1498,1499,1493,1500,1415,1492,1414,1490,
            1501,1489,1381,1381,1380,1499,1493,1502,1500,1414,1492,1415,1501,1488,1489,1381,1499,1501,
            1495,1503,1502,1415,1492,1493,1504,1491,1488,1488,1501,1504,1497,1505,1503,1502,1493,1495,
            1506,1494,1491,1491,1504,1506,1496,1507,1505,1503,1495,1497,1507,1496,1494,1494,1506,1507,
            1505,1497,1496,1346,1508,1509,1378,1510,1511,1503,1512,1417,1416,1500,1502,1513,1498,1379,
            1379,1378,1511,1503,1514,1512,1417,1416,1502,1513,1499,1498,1379,1511,1513,1505,1515,1514,
            1417,1502,1503,1516,1501,1499,1499,1513,1516,1507,1517,1515,1514,1503,1505,1518,1504,1501,
            1501,1516,1518,1506,1519,1517,1515,1505,1507,1519,1506,1504,1504,1518,1519,1517,1507,1506,
            1345,1520,1521,1522,1523,1353,1524,1349,1525,1526,1347,1521,1521,1509,1345,1509,1508,1345,
            1347,1526,1348,1352,1522,1353,1348,1525,1349,1509,1521,1347,1348,1526,1525,1522,1352,1527,
            1349,1524,1350,1528,1350,1524,1351,1527,1352,1350,1528,1351,1527,1351,1528,1376,1529,1530,
            1515,1531,1419,1514,1418,1512,1532,1510,1377,1377,1376,1530,1515,1533,1531,1418,1514,1419,
            1532,1511,1510,1377,1530,1532,1517,1534,1533,1419,1514,1515,1535,1513,1511,1511,1532,1535,
            1519,1536,1534,1533,1515,1517,1537,1516,1513,1513,1535,1537,1518,1538,1536,1534,1517,1519,
            1538,1518,1516,1516,1537,1538,1536,1519,1518,1539,1526,1342,1525,1539,1540,1541,1542,1361,
            1543,1355,1544,1545,1527,1528,1546,1354,1523,1546,1523,1522,1343,1520,1344,1524,1540,1547,
            1360,1541,1361,1548,1522,1527,1354,1546,1544,1520,1343,1521,1539,1525,1526,1541,1360,1549,
            1354,1544,1355,1342,1521,1343,1528,1547,1545,1359,1549,1360,1355,1543,1356,1521,1342,1526,
            1527,1545,1548,1549,1359,1550,1551,1356,1543,1540,1524,1525,1522,1548,1546,1358,1550,1359,
            1356,1551,1357,1547,1528,1524,1550,1358,1552,1552,1357,1551,1357,1552,1358,1374,1553,1554,
            1534,1555,1421,1420,1531,1533,1556,1529,1375,1375,1374,1554,1534,1557,1555,1421,1420,1533,
            1556,1530,1529,1375,1554,1556,1536,1558,1557,1421,1533,1534,1559,1532,1530,1530,1556,1559,
            1538,1560,1558,1557,1534,1536,1561,1535,1532,1532,1559,1561,1537,1562,1560,1558,1536,1538,
            1562,1537,1535,1535,1561,1562,1560,1538,1537,1333,1551,1334,1551,1333,1552,1332,1552,1333,
            1563,1552,1332,1550,1563,1564,1565,1566,1369,1362,1567,1363,1567,1362,1568,1542,1568,1362,
            1569,1542,1541,1540,1539,1341,1541,1570,1569,1549,1564,1570,1368,1565,1369,1564,1549,1550,
            1570,1541,1549,1340,1540,1341,1542,1569,1568,1565,1368,1571,1572,1363,1567,1540,1340,1547,
            1543,1334,1551,1367,1571,1368,1573,1364,1572,1339,1547,1340,1334,1543,1335,1571,1367,1574,
            1563,1550,1552,1547,1339,1545,1544,1335,1543,1366,1574,1367,1364,1573,1365,1338,1545,1339,
            1335,1544,1336,1365,1574,1366,1574,1365,1573,1545,1338,1548,1546,1336,1544,1363,1572,1364,
            1337,1548,1338,1336,1546,1337,1548,1337,1546,1372,1575,1576,1558,1577,1423,1557,1422,1555,
            1578,1553,1373,1373,1372,1576,1558,1579,1577,1422,1557,1423,1578,1554,1553,1373,1576,1578,
            1560,1580,1579,1423,1557,1558,1581,1556,1554,1554,1578,1581,1562,1582,1580,1579,1558,1560,
            1583,1559,1556,1556,1581,1583,1561,1584,1582,1580,1560,1562,1584,1561,1559,1559,1583,1584,
            1582,1562,1561,1325,1572,1326,1323,1574,1324,1566,1585,1586,1565,1587,1585,1580,1588,1425,
            1424,1577,1579,1589,1575,1371,1585,1566,1565,1564,1563,1331,1587,1571,1323,1588,1580,1590,
            1425,1424,1579,1575,1589,1576,1566,1586,1370,1330,1564,1331,1574,1323,1571,1590,1582,1591,
            1425,1579,1580,1576,1592,1578,1587,1565,1571,1564,1330,1570,1324,1573,1325,1584,1591,1582,
            1590,1580,1582,1593,1578,1592,1573,1324,1574,1329,1570,1330,1567,1326,1572,1583,1594,1584,
            1591,1584,1594,1578,1593,1581,1572,1325,1573,1570,1329,1569,1568,1327,1567,1594,1583,1595,
            1581,1595,1583,1326,1567,1327,1328,1569,1329,1569,1328,1568,1595,1581,1593,1596,1370,1586,
            1327,1568,1328,1576,1589,1592,1370,1596,1371,1589,1371,1596,1596,1318,1589,1589,1317,1592,
            1595,1314,1594,1597,1591,1598,1591,1597,1590,1590,1426,1588,1585,1587,1322,1314,1595,1315,
            1313,1594,1314,1598,1591,1313,1426,1590,1597,1321,1585,1322,1593,1315,1595,1594,1313,1591,
            1585,1321,1586,1315,1593,1316,1320,1586,1321,1592,1316,1593,1319,1586,1320,1316,1592,1317,
            1586,1319,1596,1317,1589,1318,1318,1596,1319,1312,1597,1598,1599,1642,1641,1638,1635,1639,
            1635,1638,1637,1637,1636,1635,1632,1634,1633,1632,1631,1630,1630,1629,1628,1623,1626,1624,
            1626,1625,1624,1622,1621,1620,1620,1619,1618,1613,1616,1614,1616,1615,1614,1613,1612,1611,
            1610,1609,1608,1610,1607,1606,1602,1605,1604,1604,1603,1602,1600,1599,1641,1639,1635,1640,
            1634,1632,1635,1632,1630,1628,1626,1623,1627,1622,1620,1618,1616,1613,1617,1610,1613,1611,
            1607,1610,1608,1601,1605,1602,1640,1600,1641,1623,1635,1632,1627,1632,1628,1617,1622,1618,
            1601,1613,1610,1601,1606,1605,1640,1635,1600,1627,1623,1632,1617,1613,1622,1606,1601,1610,
            1635,1623,1600,1613,1601,1622,1600,1623,1601,1622,1601,1623,1645,1652,1651,1651,1650,1649,
            1646,1648,1647,1652,1645,1644,1652,1644,1643,1648,1646,1649,1649,1645,1651,1645,1649,1646,
            1656,1658,1657,1656,1655,1654,1658,1656,1653,1656,1654,1653,1659,1664,1663,1659,1662,1661,
            1661,1660,1659,1662,1659,1663,1666,1668,1667,1668,1666,1665,1678,1680,1679,1673,1675,1674,
            1673,1672,1671,1680,1678,1669,1675,1673,1676,1676,1671,1670,1677,1669,1678,1671,1676,1673,
            1669,1677,1670,1677,1676,1670,1682,1702,1701,1684,1700,1699,1685,1696,1695,1685,1693,1692,
            1687,1689,1688,1691,1686,1685,1701,1683,1682,1702,1682,1681,1684,1699,1698,1696,1685,1697,
            1685,1692,1691,1689,1687,1690,1690,1686,1691,1683,1701,1684,1685,1695,1694,1686,1690,1687,
            1700,1684,1701,1685,1694,1693,1685,1684,1698,1697,1685,1698,1705,1708,1707,1707,1706,1705,
            1708,1704,1703,1704,1708,1705,1710,1712,1711,1712,1710,1709,1717,1719,1718,1716,1715,1714,
            1719,1717,1720,1716,1714,1713,1716,1720,1717,1720,1716,1713,1723,1727,1726,1726,1725,1724,
            1721,1723,1722,1723,1721,1727,1723,1726,1724,1732,1731,1730,1732,1729,1728,1729,1732,1730,
            1738,1755,1754,1753,1752,1751,1751,1750,1749,1751,1748,1747,1747,1746,1745,1745,1744,1743,
            1739,1754,1741,1741,1740,1739,1734,1737,1736,1736,1735,1734,1755,1738,1756,1748,1751,1749,
            1743,1747,1745,1747,1743,1742,1754,1739,1738,1733,1737,1734,1756,1738,1733,1747,1753,1751,
            1753,1741,1754,1737,1733,1738,1747,1742,1753,1741,1753,1742,1845,1847,1846,1842,1844,1843,
            1829,1838,1836,1838,1837,1836,1835,1834,1833,1832,1831,1830,1829,1828,1827,1826,1825,1824,
            1826,1823,1822,1840,1821,1820,1840,1818,1817,1840,1816,1815,1802,1814,1813,1803,1812,1811,
            1807,1809,1808,1804,1806,1805,1813,1803,1802,1840,1801,1800,1841,1799,1798,1841,1797,1796,
            1842,1794,1793,1767,1791,1790,1789,1788,1787,1787,1786,1785,1785,1784,1783,1783,1782,1781,
            1781,1780,1779,1781,1778,1777,1775,1774,1773,1775,1772,1771,1790,1770,1769,1790,1768,1767,
            1792,1765,1764,1764,1763,1762,1762,1761,1760,1760,1759,1758,1847,1845,1757,1757,1844,1842,
            1829,1839,1838,1835,1833,1832,1832,1830,1829,1822,1827,1826,1823,1826,1824,1818,1840,1819,
            1840,1814,1801,1806,1809,1807,1809,1806,1804,1797,1841,1798,1764,1793,1792,1776,1787,1785,
            1776,1783,1781,1778,1781,1779,1772,1775,1773,1790,1769,1768,1792,1766,1765,1762,1760,1758,
            1844,1757,1845,1829,1836,1835,1835,1832,1829,1827,1822,1829,1816,1840,1817,1804,1810,1809,
            1810,1804,1803,1799,1841,1800,1842,1793,1764,1783,1776,1785,1781,1777,1776,1789,1775,1771,
            1762,1758,1757,1795,1841,1796,1839,1829,1821,1821,1829,1822,1803,1813,1812,1803,1811,1810,
            1787,1776,1789,1770,1789,1771,1764,1762,1757,1839,1821,1840,1814,1802,1801,1775,1789,1776,
            1791,1767,1766,1842,1764,1757,1819,1840,1820,1814,1840,1815,1770,1790,1789,1840,1800,1841,
            1766,1792,1791,1794,1841,1795,1794,1842,1841,1897,1896,1895,2100,1893,2101,2101,1892,2102,
            2103,2104,1897,2105,1895,1894,1892,2101,1893,1895,2103,1897,1893,2100,1894,2103,1895,2105,
            2105,1894,2100,1887,2106,2107,1900,2100,1901,2104,1899,1898,1899,2104,2103,2108,2102,1891,
            1888,1887,2107,2101,1901,2100,2105,1899,2103,1889,2109,1890,2110,1888,2107,1901,2101,2111,
            1899,2105,1900,2112,1890,2109,1888,2110,1889,2111,2101,2108,2100,1900,2105,1890,2112,1891,
            2109,1889,2110,2102,2108,2101,2108,1891,2112,1883,2113,1884,2114,1883,1882,1882,2115,2114,
            2107,2116,1907,2112,1904,1903,1902,2111,2108,2117,2106,1886,2113,1883,2114,2106,2117,2116,
            2109,1904,2112,1903,1902,2108,2116,2107,2106,2118,1884,2113,2117,1886,2119,1904,2109,1905,
            1903,2108,2112,2107,1906,2110,1884,2118,1885,2119,1885,2118,2110,1905,2109,1905,2110,1906,
            2119,1886,1885,2107,1907,1906,2120,1877,2121,1876,2122,2121,2114,2123,1912,2119,1909,2117,
            2117,1908,2116,2124,2115,1881,1877,2120,1878,1877,1876,2121,2113,1911,2118,1909,2119,1910,
            1908,2117,1909,1879,2125,1880,2126,1878,2120,1911,2113,1912,2118,1910,2119,2124,1880,2125,
            1878,2126,1879,2114,1912,2113,1910,2118,1911,1880,2124,1881,2125,1879,2126,2115,2123,2114,
            2123,2115,2124,1871,2127,1872,2127,1871,2128,2121,1917,2120,2124,1914,1913,1913,2123,2124,
            2129,2122,1875,2130,1872,2127,1917,2121,2131,1914,2125,1915,1914,2124,2125,2132,1875,1874,
            1872,2130,1873,2122,2131,2121,2126,1915,2125,1915,2126,1916,2131,2122,2129,2133,1873,2130,
            1875,2132,2129,2120,1916,2126,1873,2133,1874,2132,1874,2133,1916,2120,1917,2134,1867,1866,
            1866,2135,2134,2127,2136,1922,2132,1919,2129,2129,1919,1918,1918,2131,2129,2137,1870,2138,
            2139,1867,2134,1867,2139,1868,2130,1921,2133,1919,2132,1920,2133,1920,2132,1870,2137,2128,
            2140,1868,2139,1868,2140,1869,1921,2130,1922,1920,2133,1921,2136,2128,2137,2138,1869,2140,
            2127,1922,2130,2128,2136,2127,1869,2138,1870,2141,1862,1861,1861,2142,2141,1926,2139,1927,
            2137,1924,1923,1923,2136,2137,2143,2135,1865,2144,1862,2141,1862,2144,1863,2139,1926,2140,
            1924,2138,1925,1924,2137,2138,1864,2145,1865,2146,1863,2144,1863,2146,1864,2134,1927,2139,
            2140,1926,1925,1925,2138,2140,2143,1865,2145,2145,1864,2146,1927,2134,2147,2147,2135,2143,
            2135,2147,2134,2148,1857,2149,2149,1856,2150,2141,2151,1933,1929,2145,1930,2143,1928,2147,
            2152,2142,1860,1857,2148,1858,1856,2149,1857,2142,2152,2151,2145,1929,2143,1928,2143,1929,
            2142,2151,2141,2153,1858,2148,2152,1860,2154,2146,1930,2145,1932,2141,1933,1858,2153,1859,
            2154,1859,2153,1930,2146,1931,2141,1932,2144,2154,1860,1859,2144,1931,2146,1931,2144,1932,
            1848,2155,1849,2155,1848,2156,2149,2157,1938,1935,2154,1936,2152,1935,1934,1934,2151,2152,
            1854,2150,1855,2158,1849,2155,1854,2159,2157,2154,1935,2152,2150,1854,2149,1849,2158,1850,
            2159,1853,2160,2153,1936,2154,2157,2149,1854,2161,1850,2158,1852,2160,1853,1936,2153,1937,
            2148,1937,2153,1850,2161,1851,2160,1851,2161,2148,1938,1937,1851,2160,1852,2149,1938,2148,
            2159,1854,1853,2160,1941,2159,1940,1939,2157,2162,2156,2089,2163,2088,2087,2087,2164,2163,
            2161,2165,1943,1940,2157,2159,2156,2162,2155,2088,2163,2089,2165,2161,2166,1941,1940,2159,
            2167,2158,2155,2089,2163,2162,2158,2167,2166,1941,2160,1942,2166,2161,2158,2155,2162,2167,
            2161,1942,2160,1942,2161,1943,2166,1944,2165,2168,2164,2086,2085,2084,2169,2167,2170,1946,
            1944,2166,1945,2168,2086,2171,2085,2169,2171,2170,2167,2172,2167,1945,2166,2164,2168,2163,
            2086,2085,2171,2172,2162,2173,1945,2167,1946,2173,2163,2168,2163,2173,2162,2172,2167,2162,
            1947,2170,2172,2171,2169,2083,2174,2082,2175,2172,2176,1948,1948,1947,2172,2174,2171,2083,
            2082,2174,2083,2176,2173,2177,2176,2172,2173,2178,2168,2171,2171,2174,2178,2168,2179,2177,
            2177,2173,2168,2168,2178,2179,2177,1949,2176,2174,2175,2081,2080,2180,2181,2182,2183,1950,
            1949,2177,1950,2184,2174,2081,2081,2080,2181,2179,2182,1950,1950,2177,2179,2184,2178,2174,
            2081,2181,2184,2179,2185,2182,2185,2179,2178,2178,2184,2185,1951,2183,2182,2186,2180,2079,
            2079,2187,2186,2188,2189,1952,1952,1951,2182,2180,2186,2181,2181,2186,2190,2182,2188,1952,
            2188,2182,2185,2181,2190,2184,2184,2190,2191,2188,2185,2191,2184,2191,2185,1953,2189,2188,
            2186,2187,2078,2192,2077,2193,2194,2195,1953,2194,2188,2191,2196,2078,2192,2077,2192,2078,
            2188,2194,1953,2197,2190,2196,2078,2196,2186,2194,2191,2197,2186,2196,2190,2190,2197,2191,
            1954,2195,2194,2192,2193,2076,2198,2075,2199,2200,2201,1955,1955,1954,2194,2202,2192,2076,
            2075,2198,2076,2197,2200,1955,1955,2194,2197,2202,2196,2192,2076,2198,2202,2197,2203,2200,
            2203,2197,2196,2196,2202,2203,1956,2201,2200,2204,2199,2074,2074,2205,2204,2200,2206,1956,
            2207,2200,2203,2199,2204,2198,2198,2204,2208,2200,2207,2206,2209,2202,2208,2198,2208,2202,
            2207,2203,2209,2202,2209,2203,1957,2206,2207,2204,2205,2073,2210,2072,2211,2212,2213,1958,
            1958,1957,2207,2214,2204,2073,2072,2210,2073,2209,2212,1958,1958,2207,2209,2214,2208,2204,
            2073,2210,2214,2209,2215,2212,2215,2209,2208,2208,2214,2215,2212,1959,2213,2210,2211,2071,
            2216,2070,2217,2218,2219,1960,1959,2212,1960,2216,2210,2071,2070,2216,2071,2212,2218,1960,
            2218,2212,2215,2220,2214,2210,2210,2216,2220,2215,2221,2218,2221,2215,2214,2214,2220,2221,
            1961,2219,2218,2222,2217,2069,2069,2223,2222,2224,2225,1961,2224,2218,2221,2217,2222,2216,
            2216,2222,2226,2218,2224,1961,2227,2220,2226,2216,2226,2220,2224,2221,2227,2220,2227,2221,
            1962,2225,2224,2222,2223,2068,2067,2228,2229,2230,2231,1963,1963,1962,2224,2232,2222,2068,
            2068,2067,2229,2227,2230,1963,1963,2224,2227,2232,2226,2222,2068,2229,2232,2227,2233,2230,
            2233,2227,2226,2226,2232,2233,1964,2231,2230,2229,2228,2066,2066,2234,2235,2230,2236,1964,
            2237,2230,2233,2235,2229,2066,2229,2235,2238,2230,2237,2236,2239,2232,2238,2229,2238,2232,
            2237,2233,2239,2232,2239,2233,2237,1965,2236,2235,2234,2065,2240,2064,2063,2063,2241,2240,
            2242,2243,1966,1965,2237,1966,2244,2235,2065,2064,2240,2065,2239,2242,1966,1966,2237,2239,
            2244,2238,2235,2065,2240,2244,2239,2245,2242,2245,2239,2238,2238,2244,2245,1967,2243,2242,
            2240,2241,2062,2246,2061,2247,2248,2249,1968,1968,1967,2242,2246,2240,2062,2061,2246,2062,
            2242,2248,1968,2248,2242,2245,2250,2244,2240,2240,2246,2250,2245,2251,2248,2251,2245,2244,
            2244,2250,2251,1969,2249,2248,2246,2247,2060,2060,2252,2253,2254,2255,1969,2254,2248,2251,
            2253,2246,2060,2246,2253,2256,2248,2254,1969,2257,2250,2256,2246,2256,2250,2254,2251,2257,
            2250,2257,2251,2254,1970,2255,2253,2252,2059,2058,2258,2259,2260,2261,1971,1970,2254,1971,
            2262,2253,2059,2059,2058,2259,2257,2260,1971,1971,2254,2257,2262,2256,2253,2059,2259,2262,
            2257,2263,2260,2263,2257,2256,2256,2262,2263,1972,2261,2260,2259,2258,2057,2056,2264,2265,
            2260,2266,1972,2267,2260,2263,2265,2259,2057,2057,2056,2265,2260,2267,2266,2259,2268,2262,
            2268,2259,2265,2267,2263,2269,2269,2262,2268,2262,2269,2263,1973,2266,2267,2265,2264,2055,
            2055,2270,2271,2272,2273,1974,1974,1973,2267,2271,2265,2055,2265,2271,2274,2267,2272,1974,
            2272,2267,2269,2265,2274,2268,2268,2274,2275,2272,2269,2275,2268,2275,2269,2272,1975,2273,
            2271,2270,2054,2276,2053,2277,2278,2279,1976,1975,2272,1976,2280,2271,2054,2053,2276,2054,
            2275,2278,1976,1976,2272,2275,2280,2274,2271,2054,2276,2280,2275,2281,2278,2281,2275,2274,
            2274,2280,2281,1977,2279,2278,2276,2277,2052,2051,2282,2283,2278,2284,1977,2285,2278,2281,
            2286,2052,2283,2052,2051,2283,2278,2285,2284,2276,2286,2280,2052,2286,2276,2285,2281,2287,
            2287,2280,2286,2280,2287,2281,2288,2011,2010,2289,2009,2008,2008,2290,2289,2288,2291,2012,
            2288,2010,2009,2009,2289,2288,2011,2288,2012,2285,1978,2284,2049,2282,2050,2292,2048,2293,
            2294,2295,1979,1978,2285,1979,2282,2049,2283,2048,2292,2049,2287,2294,1979,1979,2285,2287,
            2292,2283,2049,2283,2296,2286,2286,2294,2287,2296,2283,2292,2294,2286,2296,2297,2004,2298,
            2298,2003,2299,2289,2300,2015,2014,2013,2291,2301,2007,2302,2004,2297,2005,2003,2298,2004,
            2290,2300,2289,2288,2014,2291,2302,2006,2303,2303,2005,2297,2007,2301,2290,2014,2288,2015,
            2300,2290,2301,2006,2302,2007,2289,2015,2288,2005,2303,2006,1980,2295,2294,2292,2293,2047,
            2304,2046,2305,2306,2307,2093,2092,2308,2309,2309,2310,1982,1981,1980,2294,2304,2292,2047,
            2046,2304,2047,2292,2306,2093,1981,2309,1982,2092,1981,2294,2292,2093,2296,2292,2304,2306,
            1981,2092,2309,2092,2296,2093,2296,2092,2294,2311,1999,1998,1997,2312,2313,2298,2314,2021,
            2302,2019,2018,2301,2017,2016,2016,2300,2301,2315,2299,2002,2313,1998,1997,1998,2313,2311,
            2297,2020,2303,2017,2301,2018,2018,2301,2302,2315,2002,2001,2316,1999,2311,2020,2297,2021,
            2303,2019,2302,2317,2000,2316,1999,2316,2000,2298,2021,2297,2019,2303,2020,2000,2317,2001,
            2315,2001,2317,2299,2314,2298,2299,2315,2314,1983,2310,2309,2309,2308,2091,2318,2090,2319,
            2318,2320,1987,1984,1983,2309,2090,2309,2091,1986,2318,1987,2090,1984,2309,1985,2318,1986,
            1984,2318,1985,1984,2090,2318,1993,2321,1994,2322,1993,1992,1992,2323,2322,2313,2324,2027,
            2316,2024,2317,2315,2023,2022,2022,2314,2315,2325,2312,1996,2321,1993,2322,2312,2325,2324,
            2317,2023,2315,2023,2317,2024,2324,2313,2312,2326,1994,2321,2325,1996,2327,2024,2316,2025,
            2313,2026,2311,1994,2326,1995,2327,1995,2326,2311,2025,2316,2025,2311,2026,2327,1996,1995,
            2313,2027,2026,2045,2328,2329,2330,2331,2097,2094,2307,2306,2304,2305,2045,2306,2330,2096,
            2330,2097,2096,2095,2094,2306,2329,2304,2045,2330,2306,2329,2096,2095,2306,2329,2306,2304,
            2332,2320,2318,2318,2319,2099,2098,2331,2330,2329,2328,2044,2329,2043,2042,2330,2333,2334,
            2322,2335,2032,2326,2030,2327,2325,2029,2028,2028,2324,2325,1990,2336,1991,2330,2334,2098,
            2337,2099,2098,2042,2330,2329,2043,2329,2044,2338,2320,2332,2321,2031,2326,2029,2327,2030,
            2029,2325,2327,1989,2339,1990,2337,2098,2334,2333,2330,2042,1988,2338,1989,2031,2321,2032,
            2030,2326,2031,2336,1990,2339,2099,2337,2318,2323,2335,2322,2322,2032,2321,2339,1989,2338,
            2332,2318,2337,2335,2323,2336,1991,2336,2323,2320,2338,1988,2337,2038,2332,2338,2037,2036,
            2336,2034,2033,2336,2033,2335,2334,2333,2041,2038,2337,2039,2339,2034,2336,2040,2334,2041,
            2332,2037,2338,2034,2339,2035,2039,2334,2040,2338,2035,2339,2334,2039,2337,2035,2338,2036,
            2037,2332,2038,2456,2406,2405,2405,2457,2456,2456,2458,2407,2406,2456,2407,2459,2403,2460,
            2459,2461,2410,2458,2409,2408,2409,2458,2456,2459,2457,2404,2403,2459,2404,2456,2410,2409,
            2410,2457,2459,2457,2410,2456,2459,2400,2462,2400,2463,2462,2462,2464,2414,2411,2461,2459,
            2459,2460,2402,2400,2459,2401,2462,2414,2413,2412,2411,2459,2401,2459,2402,2459,2413,2412,
            2413,2459,2462,2398,2465,2466,2466,2467,2416,2462,2415,2464,2462,2463,2399,2415,2398,2466,
            2415,2466,2416,2398,2462,2399,2415,2462,2398,2468,2396,2469,2468,2470,2418,2417,2467,2466,
            2466,2465,2397,2417,2396,2468,2468,2418,2417,2396,2466,2397,2466,2396,2417,2471,2394,2472,
            2471,2473,2420,2468,2419,2470,2468,2469,2395,2468,2471,2419,2419,2471,2420,2394,2468,2395,
            2471,2468,2394,2474,2392,2475,2474,2476,2421,2421,2473,2471,2471,2472,2393,2471,2392,2474,
            2474,2421,2471,2392,2471,2393,2389,2477,2478,2478,2479,2423,2474,2422,2476,2474,2475,2391,
            2390,2389,2478,2474,2423,2422,2390,2474,2391,2474,2390,2478,2423,2474,2478,2480,2385,2481,
            2482,2483,2426,2478,2424,2479,2478,2477,2388,2385,2480,2386,2478,2482,2426,2424,2478,2425,
            2478,2388,2387,2484,2386,2480,2387,2482,2478,2426,2425,2478,2386,2484,2387,2482,2387,2484,
            2354,2353,2352,2352,2351,2485,2486,2487,2354,2486,2352,2485,2352,2486,2354,2488,2383,2382,
            2382,2489,2488,2490,2491,2429,2482,2428,2427,2427,2483,2482,2492,2481,2384,2492,2383,2488,
            2482,2490,2429,2428,2482,2429,2481,2492,2480,2383,2492,2384,2490,2484,2493,2490,2482,2484,
            2493,2480,2492,2480,2493,2484,2494,2349,2495,2494,2496,2357,2494,2356,2355,2355,2487,2486,
            2486,2485,2350,2486,2494,2355,2356,2494,2357,2349,2486,2350,2494,2486,2349,2380,2497,2498,
            2431,2499,2432,2490,2430,2491,2500,2489,2381,2381,2380,2498,2499,2431,2501,2430,2490,2431,
            2489,2500,2488,2381,2498,2500,2493,2501,2431,2431,2490,2493,2502,2492,2488,2488,2500,2502,
            2501,2493,2503,2503,2493,2492,2492,2502,2503,2358,2346,2504,2346,2505,2504,2504,2506,2359,
            2358,2496,2494,2494,2495,2348,2494,2346,2358,2504,2359,2358,2347,2494,2348,2346,2494,2347,
            2377,2507,2508,2503,2509,2434,2501,2433,2499,2510,2497,2379,2378,2377,2508,2509,2503,2511,
            2433,2501,2434,2497,2510,2498,2510,2378,2508,2511,2502,2512,2434,2501,2503,2513,2498,2510,
            2378,2510,2379,2500,2512,2502,2511,2503,2502,2498,2513,2500,2512,2500,2513,2360,2514,2515,
            2515,2516,2361,2504,2360,2506,2504,2505,2345,2360,2344,2514,2360,2515,2361,2344,2504,2345,
            2360,2504,2344,2517,2375,2518,2512,2519,2436,2435,2509,2511,2520,2507,2376,2375,2517,2376,
            2519,2512,2521,2436,2435,2511,2507,2520,2508,2376,2517,2520,2513,2521,2512,2436,2511,2512,
            2508,2522,2510,2508,2520,2522,2521,2513,2523,2523,2510,2522,2510,2523,2513,2362,2524,2363,
            2362,2525,2524,2526,2527,2365,2362,2516,2515,2515,2514,2343,2341,2515,2342,2364,2526,2365,
            2341,2362,2515,2342,2515,2343,2526,2364,2524,2525,2362,2341,2363,2524,2364,2374,2373,2372,
            2370,2528,2529,2523,2530,2439,2521,2437,2519,2531,2518,2374,2529,2372,2371,2371,2370,2529,
            2530,2522,2532,2437,2521,2438,2518,2531,2517,2533,2372,2529,2520,2534,2532,2523,2438,2521,
            2534,2520,2517,2372,2533,2374,2517,2531,2534,2438,2523,2439,2532,2522,2520,2531,2374,2533,
            2530,2523,2522,2366,2535,2536,2534,2537,2441,2440,2530,2532,2538,2528,2369,2535,2527,2526,
            2524,2525,2340,2535,2526,2454,2537,2534,2539,2441,2440,2532,2528,2540,2529,2527,2535,2366,
            2455,2524,2340,2454,2526,2455,2539,2531,2541,2441,2532,2534,2538,2369,2368,2455,2526,2524,
            2367,2536,2542,2533,2541,2531,2539,2534,2531,2528,2538,2540,2366,2536,2367,2368,2542,2538,
            2541,2533,2543,2529,2543,2533,2542,2368,2367,2543,2529,2540,2442,2537,2539,2536,2535,2453,
            2542,2450,2449,2540,2447,2446,2543,2446,2445,2445,2544,2545,2539,2443,2442,2443,2539,2541,
            2452,2536,2453,2448,2538,2449,2540,2448,2447,2443,2445,2545,2445,2541,2543,2451,2536,2452,
            2542,2449,2538,2443,2541,2445,2450,2536,2451,2536,2450,2542,2446,2543,2540,2448,2540,2538,
            2444,2545,2544,2565,2564,2563,2563,2562,2561,2561,2691,2692,2692,2693,2565,2692,2563,2561,
            2563,2692,2565,2560,2694,2695,2695,2696,2566,2566,2693,2692,2692,2691,2560,2692,2695,2566,
            2695,2692,2560,2697,2558,2698,2697,2699,2568,2695,2567,2696,2695,2694,2559,2558,2697,2559,
            2695,2568,2567,2697,2695,2559,2568,2695,2697,2557,2700,2701,2701,2702,2570,2569,2699,2697,
            2697,2698,2557,2569,2701,2570,2701,2569,2697,2701,2697,2557,2556,2555,2554,2554,2703,2704,
            2705,2706,2572,2704,2702,2701,2701,2700,2556,2701,2554,2704,2571,2705,2572,2702,2704,2571,
            2554,2701,2556,2571,2704,2705,2707,2552,2708,2709,2710,2573,2573,2706,2705,2704,2687,2690,
            2707,2704,2553,2704,2703,2553,2552,2707,2553,2689,2709,2573,2690,2705,2704,2704,2707,2687,
            2688,2707,2711,2689,2705,2690,2687,2707,2688,2705,2689,2573,2689,2688,2711,2709,2689,2711,
            2707,2712,2713,2575,2714,2576,2574,2710,2709,2707,2708,2551,2711,2713,2715,2714,2575,2716,
            2716,2574,2709,2712,2707,2551,2709,2715,2716,2574,2716,2575,2707,2713,2711,2711,2715,2709,
            2717,2549,2718,2719,2720,2578,2577,2714,2716,2713,2712,2550,2713,2717,2715,2577,2719,2578,
            2721,2577,2716,2549,2713,2550,2715,2721,2716,2577,2721,2719,2717,2713,2549,2721,2715,2717,
            2722,2547,2723,2724,2725,2580,2579,2720,2719,2717,2718,2548,2717,2722,2721,2579,2724,2580,
            2724,2579,2719,2547,2717,2548,2721,2726,2719,2724,2719,2726,2722,2717,2547,2726,2721,2722,
            2546,2686,2685,2685,2727,2728,2729,2730,2581,2729,2725,2724,2722,2723,2546,2546,2685,2728,
            2725,2729,2581,2731,2724,2726,2728,2722,2546,2722,2728,2732,2729,2724,2731,2732,2726,2722,
            2726,2732,2731,2729,2582,2730,2728,2727,2684,2728,2733,2734,2735,2736,2583,2735,2582,2729,
            2733,2728,2684,2732,2734,2737,2582,2735,2583,2738,2729,2731,2728,2734,2732,2731,2737,2738,
            2729,2738,2735,2737,2731,2732,2584,2736,2735,2734,2733,2683,2734,2739,2740,2741,2742,2585,
            2741,2584,2735,2682,2734,2683,2739,2734,2682,2584,2741,2585,2743,2735,2738,2740,2737,2734,
            2737,2740,2744,2735,2743,2741,2744,2738,2737,2738,2744,2743,2745,2742,2741,2740,2739,2681,
            2746,2680,2747,2745,2748,2587,2742,2745,2586,2680,2740,2681,2744,2680,2746,2586,2745,2587,
            2749,2741,2743,2680,2744,2740,2744,2746,2750,2741,2749,2745,2750,2743,2744,2743,2750,2749,
            2751,2745,2752,2746,2747,2679,2753,2678,2754,2751,2755,2588,2752,2749,2756,2678,2746,2679,
            2750,2678,2753,2748,2751,2588,2756,2750,2753,2678,2750,2746,2745,2751,2748,2750,2756,2749,
            2749,2752,2745,2589,2755,2751,2753,2754,2677,2753,2757,2758,2759,2760,2590,2761,2589,2751,
            2757,2753,2677,2756,2758,2762,2589,2759,2590,2761,2751,2752,2753,2758,2756,2752,2762,2761,
            2589,2761,2759,2762,2752,2756,2591,2760,2759,2758,2757,2676,2675,2763,2764,2765,2766,2593,
            2767,2591,2759,2675,2758,2676,2762,2675,2764,2592,2765,2593,2768,2759,2761,2675,2762,2758,
            2761,2764,2768,2591,2765,2592,2591,2767,2765,2764,2761,2762,2759,2768,2767,2769,2766,2765,
            2764,2763,2674,2770,2673,2771,2772,2773,2595,2772,2766,2769,2673,2764,2674,2768,2673,2770,
            2594,2772,2595,2774,2765,2767,2673,2768,2764,2767,2770,2774,2766,2772,2594,2770,2767,2768,
            2765,2774,2769,2773,2775,2596,2775,2773,2772,2770,2771,2672,2770,2776,2777,2778,2779,2598,
            2780,2772,2769,2776,2770,2672,2774,2777,2781,2597,2778,2598,2778,2596,2775,2777,2774,2770,
            2769,2781,2780,2596,2778,2597,2781,2769,2774,2772,2780,2775,2779,2782,2599,2782,2779,2778,
            2777,2776,2671,2777,2783,2784,2785,2786,2601,2787,2775,2788,2670,2777,2671,2783,2777,2670,
            2600,2785,2601,2775,2787,2778,2777,2784,2781,2781,2784,2789,2599,2785,2600,2788,2780,2789,
            2781,2789,2780,2785,2599,2782,2780,2788,2775,2782,2778,2787,2786,2790,2602,2790,2786,2785,
            2784,2783,2669,2784,2668,2667,2787,2791,2792,2793,2794,2604,2795,2785,2782,2668,2784,2669,
            2789,2666,2788,2791,2787,2665,2603,2793,2604,2602,2793,2603,2784,2667,2789,2782,2792,2795,
            2602,2790,2793,2792,2782,2787,2666,2789,2667,2785,2795,2790,2665,2788,2666,2788,2665,2787,
            2796,2794,2793,2792,2791,2664,2797,2795,2662,2795,2797,2798,2799,2800,2607,2796,2605,2794,
            2663,2792,2664,2790,2798,2801,2606,2799,2607,2801,2793,2790,2662,2792,2663,2792,2662,2795,
            2799,2606,2802,2796,2793,2801,2798,2790,2795,2605,2802,2606,2605,2796,2802,2803,2608,2800,
            2798,2797,2661,2796,2804,2805,2803,2806,2609,2803,2800,2799,2660,2798,2661,2804,2796,2659,
            2608,2803,2609,2807,2799,2802,2798,2660,2801,2659,2801,2660,2799,2807,2803,2805,2802,2796,
            2659,2796,2801,2802,2805,2807,2610,2806,2803,2805,2804,2658,2808,2803,2656,2803,2808,2809,
            2809,2810,2611,2809,2610,2803,2657,2805,2658,2807,2656,2803,2610,2809,2611,2805,2657,2807,
            2656,2807,2657,2612,2810,2809,2809,2808,2655,2811,2654,2812,2811,2813,2612,2654,2809,2655,
            2809,2654,2811,2809,2811,2612,2613,2813,2811,2811,2812,2653,2652,2814,2815,2815,2816,2614,
            2614,2613,2811,2811,2653,2652,2811,2815,2614,2815,2811,2652,2615,2816,2815,2815,2814,2651,
            2651,2817,2818,2818,2819,2615,2818,2815,2651,2815,2818,2615,2818,2616,2819,2818,2817,2650,
            2820,2649,2821,2820,2822,2617,2616,2818,2617,2820,2650,2649,2818,2820,2617,2650,2820,2818,
            2618,2822,2820,2820,2821,2648,2648,2823,2824,2824,2825,2618,2824,2820,2648,2820,2824,2618,
            2824,2619,2825,2824,2823,2647,2826,2646,2827,2826,2828,2620,2826,2619,2824,2826,2647,2646,
            2619,2826,2620,2647,2826,2824,2621,2828,2826,2826,2827,2645,2645,2829,2830,2830,2831,2621,
            2830,2826,2645,2826,2830,2621,2622,2831,2830,2830,2829,2644,2644,2832,2833,2833,2834,2622,
            2833,2830,2644,2830,2833,2622,2623,2834,2833,2833,2832,2643,2835,2642,2836,2835,2837,2624,
            2624,2623,2833,2642,2833,2643,2833,2835,2624,2642,2835,2833,2625,2837,2835,2835,2836,2641,
            2641,2838,2839,2839,2840,2625,2839,2835,2641,2835,2839,2625,2626,2840,2839,2839,2838,2640,
            2841,2639,2842,2841,2843,2627,2841,2626,2839,2841,2640,2639,2626,2841,2627,2640,2841,2839,
            2628,2843,2841,2841,2842,2638,2638,2844,2845,2845,2846,2628,2845,2841,2638,2841,2845,2628,
            2629,2846,2845,2845,2844,2637,2636,2847,2848,2848,2849,2629,2848,2845,2637,2637,2636,2848,
            2845,2848,2629,2630,2849,2848,2848,2847,2635,2635,2850,2851,2851,2852,2631,2631,2630,2848,
            2848,2635,2851,2851,2631,2848,2851,2632,2852,2633,2850,2634,2632,2851,2633,2850,2633,2851,
        };
        // Building-only clearance rectangles. Bearing is clockwise from north.
        public static readonly float[] ExtraMasks={
            368.596f,-109.742f,118.634f,184.128f,104.814f,
            203.796f,59.417f,52.204f,97.837f,58.902f,
            223.616f,-45.808f,36.787f,152.668f,139.259f,
            789.869f,76.235f,26.561f,76.377f,104.486f,
            868.624f,30.896f,43.564f,89.649f,104.254f,
            3383.441f,717.375f,58.032f,107.943f,124.635f,
            777.251f,54.717f,21.664f,21.786f,65.516f,
            105.428f,-10.685f,37.806f,315.060f,149.651f,
            141.849f,-13.844f,16.995f,259.771f,149.784f,
            161.125f,-3.440f,19.019f,237.192f,149.517f,
            277.550f,340.843f,19.659f,152.039f,127.516f,
            3595.473f,1015.074f,34.000f,194.031f,171.933f,
            130.713f,1.279f,11.400f,91.000f,59.620f,
        };
        static readonly float[] Gates={
            418.031f,-485.944f,415.731f,-456.744f,8, // w1458551529
            415.731f,-456.744f,414.531f,-454.844f,4, // w1458551529
            414.531f,-454.844f,419.431f,-438.344f,2, // w1458551529
            394.014f,-444.713f,392.314f,-415.813f,12, // w1458551530
            392.314f,-415.813f,395.914f,-399.613f,2, // w1458551530
            439.899f,-523.506f,437.499f,-496.606f,12, // w1458551531
            437.499f,-496.606f,443.499f,-475.706f,2, // w1458551531
            463.808f,-564.559f,461.308f,-533.659f,12, // w1458551532
            461.308f,-533.659f,463.408f,-517.859f,2, // w1458551532
            484.690f,-600.409f,482.390f,-571.209f,12, // w1458551533
            482.390f,-571.209f,485.690f,-554.809f,2, // w1458551533
            507.564f,-639.705f,505.664f,-610.905f,12, // w1458551534
            505.664f,-610.905f,510.464f,-595.205f,2, // w1458551534
            530.945f,-677.600f,526.845f,-649.600f,12, // w1458551535
            526.845f,-649.600f,531.745f,-633.800f,2, // w1458551535
            551.905f,-713.505f,549.105f,-689.405f,12, // w1458551536
            549.105f,-689.405f,556.405f,-668.405f,2, // w1458551536
            567.483f,-739.291f,580.083f,-726.191f,12, // w1458551537
            580.083f,-726.191f,575.383f,-711.091f,2, // w1458551537
            458.661f,-632.477f,458.861f,-664.577f,12, // w1458551538
            458.861f,-664.577f,456.961f,-682.877f,2, // w1458551538
            436.900f,-595.138f,435.300f,-624.538f,12, // w1458551539
            435.300f,-624.538f,432.600f,-651.938f,2, // w1458551539
            412.845f,-553.873f,409.145f,-574.573f,12, // w1458551540
            409.145f,-574.573f,407.745f,-598.573f,2, // w1458551540
            390.430f,-514.811f,385.530f,-535.511f,12, // w1458551541
            385.530f,-535.511f,382.630f,-558.111f,2, // w1458551541
            367.878f,-475.803f,362.978f,-496.303f,12, // w1458551542
            362.978f,-496.303f,362.778f,-521.403f,2, // w1458551542
            344.946f,-437.297f,335.746f,-486.897f,10, // w1458551543
            322.404f,-398.679f,309.104f,-451.079f,10, // w1458551544
            252.600f,-339.078f,251.800f,-382.378f,12, // w1458551545
            251.800f,-382.378f,270.100f,-402.978f,2, // w1458551545
            192.329f,-323.711f,186.829f,-344.111f,12, // w1458551546
            186.829f,-344.111f,229.629f,-359.511f,2, // w1458551546
            186.829f,-344.111f,181.901f,-375.060f,4, // w1458551547
            181.901f,-375.060f,189.701f,-377.760f,2, // w1458551547
            105.042f,-299.504f,106.542f,-323.104f,12, // w1458551548
            106.542f,-323.104f,149.442f,-337.604f,2, // w1458551548
            106.542f,-323.104f,106.656f,-348.544f,4, // w1458551549
            106.656f,-348.544f,112.756f,-350.744f,2, // w1458551549
            -43.834f,-355.535f,-29.634f,-361.835f,12, // w1458551550
            -29.634f,-361.835f,7.766f,-342.435f,2, // w1458551550
            -29.634f,-361.835f,-10.162f,-393.106f,4, // w1458551551
            -10.162f,-393.106f,-4.262f,-390.106f,2, // w1458551551
            -122.506f,-401.892f,-105.206f,-407.392f,12, // w1458551552
            -105.206f,-407.392f,-82.806f,-396.692f,2, // w1458551552
            -105.206f,-407.392f,-88.189f,-438.941f,4, // w1458551553
            -88.189f,-438.941f,-81.589f,-434.641f,2, // w1458551553
            -201.637f,-448.527f,-195.737f,-461.127f,12, // w1458551554
            -195.737f,-461.127f,-156.337f,-437.727f,2, // w1458551554
            -195.737f,-461.127f,-176.037f,-488.526f,4, // w1458551555
            -176.037f,-488.526f,-168.037f,-484.426f,2, // w1458551555
            -263.236f,-484.832f,-238.536f,-483.832f,12, // w1458551556
            -238.536f,-483.832f,-225.836f,-492.432f,2, // w1458551556
            -289.138f,-450.618f,-315.138f,-445.218f,12, // w1458551557
            -315.138f,-445.218f,-351.738f,-464.918f,2, // w1458551557
            -315.138f,-445.218f,-333.037f,-422.669f,4, // w1458551558
            -333.037f,-422.669f,-338.337f,-425.669f,2, // w1458551558
            -225.243f,-412.689f,-243.143f,-403.289f,12, // w1458551559
            -243.143f,-403.289f,-276.443f,-421.389f,2, // w1458551559
            -243.143f,-403.289f,-259.485f,-379.382f,4, // w1458551560
            -259.485f,-379.382f,-267.285f,-384.382f,2, // w1458551560
            -148.466f,-368.178f,-171.566f,-361.078f,12, // w1458551561
            -171.566f,-361.078f,-202.866f,-377.178f,2, // w1458551561
            -171.566f,-361.078f,-191.984f,-337.139f,4, // w1458551562
            -191.984f,-337.139f,-198.984f,-341.039f,2, // w1458551562
            -70.605f,-322.321f,-97.005f,-321.521f,12, // w1458551563
            -97.005f,-321.521f,-138.605f,-337.321f,2, // w1458551563
            -97.005f,-321.521f,-119.124f,-295.376f,4, // w1458551564
            -119.124f,-295.376f,-127.424f,-297.776f,2, // w1458551564
            -297.440f,-47.458f,-259.040f,-54.958f,10, // w1458551565
            -333.782f,-68.908f,-335.582f,-94.908f,12, // w1458551566
            -335.582f,-94.908f,-309.582f,-76.008f,2, // w1458551566
            -335.582f,-94.908f,-314.628f,-92.260f,4, // w1458551567
            -314.628f,-92.260f,-301.628f,-90.860f,2, // w1458551567
            -409.260f,-113.474f,-409.660f,-134.974f,12, // w1458551568
            -397.470f,-130.039f,-380.760f,-123.274f,2, // w1458551568
            -396.531f,-134.215f,-375.170f,-132.980f,2, // w1458551569
            -493.636f,-163.290f,-483.036f,-176.590f,12, // w1458551570
            -470.186f,-172.712f,-449.236f,-166.390f,2, // w1458551570
            -469.618f,-176.954f,-444.610f,-177.633f,2, // w1458551571
            -553.458f,-198.605f,-548.058f,-219.105f,12, // w1458551572
            -541.266f,-214.125f,-527.058f,-203.705f,2, // w1458551572
            -539.695f,-218.106f,-517.786f,-215.488f,2, // w1458551573
            -437.184f,-79.527f,-444.584f,-58.827f,12, // w1458551574
            -444.584f,-58.827f,-469.884f,-71.227f,2, // w1458551574
            -437.184f,-79.527f,-470.584f,-78.427f,10, // w1458551575
            -357.398f,-32.736f,-363.498f,-23.736f,12, // w1458551576
            -363.498f,-23.736f,-409.498f,-50.036f,2, // w1458551576
            -363.498f,-23.736f,-364.912f,-15.129f,0, // w1458551577
            -364.912f,-15.129f,-374.012f,-10.329f,0, // w1458551577
            -374.012f,-10.329f,-376.912f,2.671f,4, // w1458551577
            -376.912f,2.671f,-380.412f,1.671f,2, // w1458551577
            -363.498f,-23.736f,-371.612f,-20.829f,0, // w1458551578
            -371.612f,-20.829f,-380.712f,-8.929f,4, // w1458551578
            -380.712f,-8.929f,-384.912f,-11.629f,2, // w1458551578
            -276.060f,14.956f,-277.460f,26.056f,12, // w1458551579
            -277.460f,26.056f,-280.660f,24.556f,4, // w1458551579
            -280.660f,24.556f,-311.060f,10.756f,2, // w1458551579
            -277.460f,26.056f,-277.718f,31.586f,0, // w1458551580
            -277.718f,31.586f,-289.918f,39.786f,0, // w1458551580
            -289.918f,39.786f,-292.218f,52.386f,4, // w1458551580
            -292.218f,52.386f,-297.818f,52.386f,2, // w1458551580
            -280.660f,24.556f,-296.170f,41.496f,4, // w1458551581
            -296.170f,41.496f,-303.370f,38.496f,2, // w1458551581
            -210.778f,53.240f,-201.778f,68.940f,12, // w1458551582
            -201.778f,68.940f,-197.778f,75.940f,0, // w1458551582
            -197.778f,75.940f,-210.378f,83.840f,0, // w1458551582
            -210.378f,83.840f,-212.578f,98.840f,4, // w1458551582
            -212.578f,98.840f,-216.978f,96.940f,2, // w1458551582
            -201.778f,68.940f,-207.364f,66.952f,4, // w1458551583
            -207.364f,66.952f,-236.164f,56.852f,2, // w1458551583
            -207.364f,66.952f,-213.721f,85.095f,4, // w1458551584
            -213.721f,85.095f,-220.221f,82.495f,2, // w1458551584
            -129.821f,184.328f,-148.021f,189.928f,12, // w1458551585
            -148.021f,189.928f,-160.621f,159.828f,2, // w1458551585
            -148.021f,189.928f,-174.417f,168.366f,4, // w1458551586
            -174.417f,168.366f,-176.217f,163.466f,2, // w1458551586
            -108.041f,270.015f,-126.541f,271.615f,12, // w1458551587
            -129.648f,259.223f,-134.941f,238.115f,2, // w1458551587
            -133.567f,260.944f,-147.039f,240.483f,2, // w1458551588
            -162.169f,429.013f,-162.669f,398.313f,12, // w1458551589
            -157.574f,385.715f,-149.769f,366.413f,2, // w1458551589
            -161.745f,384.755f,-160.196f,362.012f,2, // w1458551590
            -111.645f,423.286f,-89.245f,484.586f,10, // w1458551591
            -139.988f,472.223f,-140.488f,501.923f,12, // w1458551592
            -140.488f,501.923f,-119.388f,510.523f,2, // w1458551592
            -140.488f,501.923f,-150.077f,519.634f,2, // w1458551593
            -207.077f,506.471f,-211.077f,476.171f,12, // w1458551594
            -211.077f,476.171f,-195.777f,448.271f,2, // w1458551594
            -211.077f,476.171f,-226.552f,460.826f,2, // w1458551595
            -180.364f,541.920f,-181.464f,572.820f,12, // w1458551596
            -181.464f,572.820f,-160.064f,582.620f,2, // w1458551596
            -181.464f,572.820f,-182.378f,607.410f,2, // w1458551597
            -225.116f,619.178f,-217.516f,647.878f,12, // w1458551598
            -217.516f,647.878f,-202.216f,654.578f,2, // w1458551598
            -217.516f,647.878f,-230.727f,676.100f,2, // w1458551599
            -269.194f,695.280f,-259.994f,719.880f,12, // w1458551600
            -259.994f,719.880f,-241.994f,727.480f,2, // w1458551600
            -259.994f,719.880f,-276.324f,741.059f,2, // w1458551601
            -298.914f,664.868f,-303.814f,626.568f,12, // w1458551602
            -303.814f,626.568f,-288.314f,631.268f,4, // w1458551602
            -288.314f,631.268f,-288.314f,603.168f,2, // w1458551602
            -303.814f,626.568f,-308.047f,621.862f,4, // w1458551603
            -308.047f,621.862f,-294.947f,598.662f,2, // w1458551603
            -253.030f,585.720f,-258.230f,560.120f,12, // w1458551604
            -253.343f,551.601f,-243.030f,533.620f,2, // w1458551604
            -257.431f,550.331f,-255.275f,523.911f,2, // w1458551605
            -352.964f,-488.502f,-387.464f,-464.602f,12, // w1570317195
            -387.464f,-464.602f,-407.064f,-464.402f,2, // w1570317195
            383.300f,283.892f,400.300f,259.892f,12, // w1458551523
            400.300f,259.892f,426.100f,269.292f,2, // w1458551523
            388.496f,315.749f,408.096f,289.449f,12, // w1458551524
            408.096f,289.449f,434.996f,296.249f,2, // w1458551524
            398.663f,376.540f,417.263f,358.340f,8, // w1458551525
            417.263f,358.340f,435.963f,356.840f,4, // w1458551525
            435.963f,356.840f,440.863f,370.940f,2, // w1458551525
            403.478f,405.639f,431.978f,426.839f,12, // w1458551526
            431.978f,426.839f,454.378f,436.239f,2, // w1458551526
            318.575f,470.032f,308.275f,491.732f,12, // w1458551527
            308.275f,491.732f,276.075f,503.432f,2, // w1458551527
            257.269f,441.511f,243.669f,464.311f,12, // w1458551528
            243.669f,464.311f,211.969f,465.811f,2, // w1458551528
            2946.883f,1109.960f,2950.083f,1123.060f,12, // w1429438307
            2950.083f,1123.060f,2943.883f,1138.560f,2, // w1429438307
            2986.146f,1100.297f,2988.846f,1112.597f,12, // w1429438308
            2988.846f,1112.597f,2981.946f,1128.597f,2, // w1429438308
            3025.193f,1090.678f,3028.393f,1104.178f,12, // w1429438309
            3028.393f,1104.178f,3021.393f,1118.578f,2, // w1429438309
            3064.378f,1081.038f,3067.478f,1093.238f,12, // w1429438310
            3067.478f,1093.238f,3061.278f,1108.738f,2, // w1429438310
            3103.621f,1071.375f,3106.521f,1083.475f,12, // w1429438311
            3106.521f,1083.475f,3095.321f,1103.375f,2, // w1429438311
            3143.216f,1061.623f,3146.316f,1073.723f,12, // w1429438312
            3146.316f,1073.723f,3138.816f,1100.823f,2, // w1429438312
            3198.731f,1047.957f,3201.431f,1059.657f,12, // w1429438313
            3201.431f,1059.657f,3190.431f,1078.057f,2, // w1429438313
            3237.652f,1038.383f,3240.452f,1049.683f,12, // w1429438314
            3240.452f,1049.683f,3229.252f,1069.183f,2, // w1429438314
            3276.895f,1028.721f,3279.495f,1039.321f,12, // w1429438315
            3279.495f,1039.321f,3267.695f,1059.521f,2, // w1429438315
            3317.662f,1020.926f,3319.362f,1030.226f,12, // w1429438316
            3319.362f,1030.226f,3312.062f,1045.426f,2, // w1429438316
            3354.160f,1025.218f,3353.060f,1033.618f,12, // w1429438317
            3353.060f,1033.618f,3348.760f,1037.718f,2, // w1429438317
            2898.693f,1069.885f,2891.793f,1044.085f,12, // w1429438318
            2891.793f,1044.085f,2896.993f,1019.285f,2, // w1429438318
            2934.782f,1060.711f,2928.382f,1035.211f,12, // w1429438319
            2928.382f,1035.211f,2933.782f,1018.311f,2, // w1429438319
            2973.595f,1050.837f,2967.195f,1025.937f,12, // w1429438320
            2967.195f,1025.937f,2973.695f,1008.037f,2, // w1429438320
            3013.405f,1040.707f,3006.605f,1015.607f,12, // w1429438321
            3006.605f,1015.607f,3013.005f,998.007f,2, // w1429438321
            3051.935f,1030.900f,3045.535f,1005.500f,12, // w1429438322
            3045.535f,1005.500f,3051.735f,988.000f,2, // w1429438322
            3091.393f,1020.859f,3084.593f,994.959f,12, // w1429438323
            3084.593f,994.959f,3093.993f,973.259f,2, // w1429438323
            3146.791f,1006.771f,3139.991f,981.071f,12, // w1429438324
            3139.991f,981.071f,3146.991f,964.371f,2, // w1429438324
            3185.878f,996.819f,3179.378f,971.719f,12, // w1429438325
            3179.378f,971.719f,3185.178f,953.219f,2, // w1429438325
            3303.412f,964.717f,3297.612f,941.217f,12, // w1429438326
            3297.612f,941.217f,3303.812f,923.617f,2, // w1429438326
            3264.335f,976.859f,3257.635f,950.859f,12, // w1429438327
            3257.635f,950.859f,3267.335f,930.259f,2, // w1429438327
            3225.101f,986.845f,3218.801f,961.945f,12, // w1429438328
            3218.801f,961.945f,3224.201f,944.645f,2, // w1429438328
        };
        static readonly float[] StandPaint={
            414.912f,616.316f,402.023f,561.068f,220.487f,447.382f,187.148f,519.716f,415.989f,-460.025f,
            411.749f,-406.191f,392.487f,-418.758f,389.316f,-364.851f,437.588f,-497.609f,432.790f,-443.823f,
            461.711f,-538.644f,457.357f,-484.820f,482.648f,-574.489f,478.408f,-520.656f,505.852f,-613.761f,
            502.297f,-559.878f,527.178f,-651.874f,519.355f,-598.444f,548.905f,-687.679f,542.673f,-634.039f,
            585.507f,-720.552f,607.690f,-697.489f,458.823f,-658.477f,459.159f,-712.476f,435.488f,-621.099f,
            432.553f,-675.020f,408.270f,-579.468f,398.768f,-632.625f,384.441f,-540.111f,372.002f,-592.659f,
            361.834f,-501.091f,349.280f,-553.612f,340.204f,-462.861f,330.356f,-515.955f,316.007f,-423.879f,
            302.722f,-476.220f,252.120f,-365.074f,251.122f,-419.064f,185.561f,-348.815f,171.504f,-400.953f,
            106.692f,-325.451f,110.117f,-379.343f,-20.068f,-366.079f,29.293f,-387.978f,-97.728f,-409.769f,
            -46.266f,-426.130f,-190.611f,-472.074f,-167.711f,-520.978f,-237.257f,-483.781f,-183.302f,-481.596f,
            -314.595f,-445.331f,-367.466f,-434.350f,-248.262f,-400.601f,-296.071f,-375.495f,-173.318f,-360.539f,
            -224.935f,-344.674f,-271.922f,-52.442f,-218.923f,-62.793f,-335.578f,-94.845f,-339.307f,-148.717f,
            -409.744f,-139.470f,-410.748f,-193.461f,-477.431f,-183.622f,-443.775f,-225.851f,-546.835f,-223.748f,
            -533.080f,-275.966f,-445.936f,-55.044f,-464.114f,-4.196f,-463.170f,-78.671f,-517.140f,-76.893f,
            -371.986f,-11.214f,-402.282f,33.487f,-279.313f,40.751f,-286.071f,94.327f,-197.848f,75.797f,
            -170.992f,122.645f,-154.671f,191.974f,-206.283f,207.855f,-133.944f,272.255f,-187.743f,276.908f,
            -162.592f,403.016f,-163.472f,349.023f,-140.426f,498.219f,-141.335f,552.212f,-210.480f,480.695f,
            -217.547f,427.159f,-181.289f,567.903f,-183.210f,621.869f,-218.460f,644.312f,-204.637f,696.513f,
            -260.086f,719.633f,-241.171f,770.211f,-302.214f,639.078f,-309.067f,585.515f,-258.205f,560.240f,
            -268.955f,507.321f,-374.337f,-473.696f,-418.726f,-442.945f,398.328f,262.675f,423.183f,227.586f,
            404.032f,294.902f,436.301f,251.603f,417.247f,358.356f,455.843f,320.589f,424.340f,421.157f,
            467.667f,453.387f,295.965f,506.449f,272.809f,555.232f,234.785f,477.416f,207.122f,523.792f,
            2953.053f,1135.217f,2965.867f,1187.675f,2991.720f,1125.692f,3003.298f,1178.436f,3031.190f,1115.977f,
            3043.645f,1168.521f,3070.781f,1106.237f,3084.080f,1158.574f,3109.681f,1096.659f,3122.267f,1149.172f,
            3149.669f,1086.810f,3163.071f,1139.120f,3204.577f,1073.291f,3216.719f,1125.909f,3243.905f,1063.620f,
            3256.893f,1116.035f,3283.089f,1053.972f,3295.953f,1106.417f,3322.337f,1046.502f,3332.047f,1099.622f,
            2891.976f,1044.768f,2878.024f,992.601f,2928.452f,1035.493f,2915.307f,983.118f,2967.123f,1025.656f,
            2953.680f,973.356f,3006.606f,1015.612f,2992.486f,963.491f,3045.582f,1005.688f,3032.388f,953.325f,
            3084.791f,995.711f,3071.078f,943.481f,3140.140f,981.636f,3126.327f,929.432f,3179.359f,971.649f,
            3165.822f,919.373f,3297.182f,939.474f,3284.242f,887.047f,3257.847f,951.682f,3244.371f,899.390f,
            3218.724f,961.639f,3205.479f,909.288f,
        };
        static readonly float[] Forks={
            -409.660f,-134.974f,-397.470f,-130.039f,-396.531f,-134.215f,-483.036f,-176.590f,-470.186f,-172.712f,
            -469.618f,-176.954f,-548.058f,-219.105f,-541.266f,-214.125f,-539.695f,-218.106f,-126.541f,271.615f,
            -129.648f,259.223f,-133.567f,260.944f,-162.669f,398.313f,-157.574f,385.715f,-161.745f,384.755f,
            -258.230f,560.120f,-253.343f,551.601f,-257.431f,550.331f,
        };

    }
}
