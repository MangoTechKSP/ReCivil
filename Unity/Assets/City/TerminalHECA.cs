using System;
using UnityEngine;

namespace ReCivil
{
    // Cairo International, Egypt. All coordinates are east/north metres.
    // Footprints, gate positions and stand centre lines © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalHECA : Form
    {
        public const double Lat=30.1111340, Lon=31.3969579;
        public const double OneLat=30.1278391, OneLon=31.4022689;
        const float Tau=6.28318530718f;
        const int Cream=0xdfdfd9,Alloy=0xc5c9cb,Stone=0xb9b7af,GlassBlue=0x385962;
        const int Roof=0x9b9faa,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x3b6978,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xe6b548;
        const float Degree=Tau/360f;
        readonly bool near,one;
        readonly float cr,sr;
        TerminalHECA(Batch target,Vector3 position,float radians,bool detail,bool domestic) : base(target,position,radians) {
            near=detail;one=domestic;
            cr=Mathf.Cos(radians);sr=Mathf.Sin(radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalHECA(target,origin,radians,detail,false);
            form.Shells();
            form.Three();
            form.Two();
            form.Tower();
            form.Links();
            form.Boarding();
        }
        public static void BuildOne(Batch target,Vector3 origin,float radians,bool detail) {
            float c=Mathf.Cos(radians),s=Mathf.Sin(radians);
            var offset=V(510.86336f*c-1857.52359f*s,0,510.86336f*s+1857.52359f*c);
            var form=new TerminalHECA(target,origin-offset,radians,detail,true);
            form.Shells();
            form.One();
            form.Links();
        }
        static Vector3 A(float x,float z){return P(.966376079f*x-.257132793f*z,.257132793f*x+.966376079f*z);}
        static Vector3 B(float x,float z){return P(365+.956049249f*x+.293206127f*z,90-.293206127f*x+.956049249f*z);}
        static Vector3 C(float x,float z){return P(510.61f+.953611927f*x+.301038691f*z,1853.37f-.301038691f*x+.953611927f*z);}
        static Vector3 LocalA(Vector3 q){return P(q.x*.966376079f+q.z*.257132793f,q.z*.966376079f-q.x*.257132793f);}
        static Vector3 LocalB(Vector3 q){q-=P(365,90);return P(q.x*.956049249f-q.z*.293206127f,q.z*.956049249f+q.x*.293206127f);}
        static Vector3 LocalC(Vector3 q){q-=P(510.61f,1853.37f);return P(q.x*.953611927f-q.z*.301038691f,q.z*.953611927f+q.x*.301038691f);}
        const int Ochre=0xc78065,Rust=0x994c36,Plaster=0xe1d7be,Quartz=0xd4cab8,SmokeGlass=0x2f4350;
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
        // Road masks follow the occupied lower level. On the F, G and E
        // connections this omits the open vehicle passages beneath the glass.
        public static RoadFloor GroundFloor(Vector2 origin,int part){return Floor(origin,part,part);}
        public static RoadFloor BridgeFloor(Vector2 origin){return Floor(origin,20,20);}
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
                if(Partitions[shape]>=9)break;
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

        static readonly float[] Levels={15.25f,12.88f,12.88f,0,16.11f,14.2f,12.71f,10.7f,13.6f,12.88f,12.88f,0,16.11f,28.6f,17.57f,18.42f,14.31f,14.3f,13.11f,-.014f,0,15.25f};
        static float Petal(Vector3 p) {
            var q=LocalA(p);float x=q.x,z=q.z;
            float f=Clamp((z+81)/221,0,1);
            float a=Clamp((x-100)/130,0,1);
            return 16.54f+12.14f*Mathf.Sin(f*2.751f)+2.82f*Mathf.Sin(a*3.21f)
                -1.62f*Sq((x-160)/72);
        }
        static float Grade(Vector3 p) {
            float taper=Math.Min((p-P(-412.31f,34.4f)).magnitude,(p-P(81.8f,300)).magnitude);
            return .067f+Math.Min(7.64f,Math.Max(0,taper-4.2f)*.072f);
        }
        static float Height(int k,Vector3 p) {return k==3||k==11?Petal(p):k==20?Grade(p):Levels[k];}
        static Vector3 Lid(int k,Vector3 p){return Y(p,Height(k,p));}
        void Down(Vector3 a,Vector3 b,Vector3 c,int rgb,int style) {
            if(Cross(b-a,c-a)<0)m.Tri(At(a),At(b),At(c),rgb,style);
            else m.Tri(At(a),At(c),At(b),rgb,style);
        }
        void Facet(Vector3 a,Vector3 b,Vector3 c,Vector3 n,int rgb,int style=41) {
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),n)>0)m.Tri(At(a),At(b),At(c),rgb,style);
            else m.Tri(At(a),At(c),At(b),rgb,style);
        }
        void Shells() {
            for(int i=0;i<Partitions.Length;i+=6) {
                int k=Partitions[i],first=Partitions[i+1];if((Point(first).z>1060)!=one)continue;
                int color=k<=12||k==21?0xa7afb0:k==19?0xb4b1a9:k==20?0x666a6c:0xbfbfb9;
                for(int j=Partitions[i+4];j<Partitions[i+5];j+=3) {
                    var a=Lid(k,Point(Index[j]));var b=Lid(k,Point(Index[j+1]));var c=Lid(k,Point(Index[j+2]));
                    Tri(a,b,c,color,k==19||k==20?43:40);
                    if(k==20)Down(Up(a,-1.12f),Up(b,-1.12f),Up(c,-1.12f),0xaba9a3,43);
                    if(k>=9&&k<=12||k==21)Down(Y(a,5.84f),Y(b,5.84f),Y(c,5.84f),0xd3d1cb,43);
                }
                if(k==19)continue;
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
                if((StandPaint[i+1]>1060)!=one)continue;
                var a=P(StandPaint[i],StandPaint[i+1]);var b=P(StandPaint[i+2],StandPaint[i+3]);
                Ribbon(Y(a,.019f),Y(b,.019f),.28f,0xf1bd37,42);
            }
        }
        // Circular windows and the incised geometric pattern on the ochre
        // concrete apron panels are both visible from below the bridge heads.
        void Port(Vector3 c,Vector3 n,float r) {
            var dir=Normal(n);
            for(int i=0;i<10;i++) {
                float t=i*(Tau/10),s=(i+1)*(Tau/10);
                var x=(dir*Mathf.Cos(t)+Vector3.up*Mathf.Sin(t))*r;
                var y=(dir*Mathf.Cos(s)+Vector3.up*Mathf.Sin(s))*r;
                Facet(c,c+x,c+y,n,0x243944,18);
                Wall(c+x,c+y,c+y*1.24f+n*.063f,c+x*1.24f+n*.063f,n,0x8d6d59,41);
            }
        }
        void Panels(Vector3 a,Vector3 b,Vector3 n,float lo,float hi,bool stone) {
            float length=(b-a).magnitude;var u=(b-a).normalized;
            int count=Math.Max(1,(int)Math.Round(length/3.78f));
            Band(a,b,n,lo,hi,stone?Quartz:Ochre,stone?34:35);
            if(!near||length<2.8f)return;
            for(int j=0;j<count;j++) {
                var p=Between(a,b,(j+.5f)/count)+n*.117f;
                Port(Y(p,lo+(hi-lo)*.42f),n,.429f);
                if(stone||length/count<3.12f)continue;
                float w=length/count*.5f;
                var l=Y(p-u*w,hi);var e=Y(p,hi-.985f);var z=Y(p+u*w,hi);
                Strap(l,e,n,.052f,Rust);Strap(e,z,n,.052f,Rust);
                Strap(l,Y(l,lo),n,.046f,Rust);
                if(j%2==1)Strap(e,Up(e,.985f),n,.043f,Rust);
            }
        }
        void Skin(int k,Vector3 a,Vector3 b,Vector3 n) {
            var u=Lid(k,a);var v=Lid(k,b);var mid=Between(a,b,.5f);
            float span=(b-a).magnitude;var axis=(b-a)/span;
            if(k==20) {
                Rim(u,v,n,1.12f,Concrete);
                var q=LocalA(mid);
                if(Math.Min(u.y,v.y)>1.38f&&!(q.z<103&&q.x> -96&&q.x<81)){
                    var x=u-n*.16f;var z=v-n*.16f;
                    Wall(x,z,Up(z,.74f),Up(x,.74f),n,Stone,43);
                    Wall(x-n*.27f,z-n*.27f,Up(z-n*.27f,.74f),Up(x-n*.27f,.74f),-n,Concrete,43);
                    Top(Up(x,.74f),Up(z,.74f),Up(z-n*.27f,.74f),Up(x-n*.27f,.74f),Cream);
                    if(near)Tube(Up(x,.84f),Up(z,.84f),.111f,Alloy);
                }
                return;
            }
            float floor=k>=9&&k<=12||k==21?5.84f:-.64f;
            if(k==3||k==11) {
                if(floor<0)Band(a,b,n,floor,.94f,Quartz,34);
                float low=Math.Max(.94f,floor),h=Math.Min(u.y,v.y)-1.27f;
                Screen(a,b,n,low,h,0x385767,2.48f,2.88f);
                Wall(Y(a,h),Y(b,h),Up(v,-.83f),Up(u,-.83f),n,0x42616f,18);
                Rim(u,v,n,.84f,0xe5e3da);
                if(near&&k==3)Tube(u,v,.108f,Cream,6);
                return;
            }
            if(k==0||k==1||k==2||k==9||k==10||k==21) {
                var q=LocalA(mid);
                bool front=k==0&&q.z>98;
                if(front){
                    Band(a,b,n,floor,.4f,Stone,43);
                    Screen(a,b,n,.4f,u.y,0x41616b,2.58f,2.77f);return;
                }
                if(floor<0) {
                    Band(a,b,n,floor,3.72f,0xad705b,35);
                    Screen(a,b,n,3.72f,6.16f,SmokeGlass,3.57f,2.1f);
                }
                if((k==1||k==2||k==9||k==10)&&q.z> -125){
                    Screen(a,b,n,Math.Max(6.16f,floor),u.y-.8f,0x374f5f,2.66f,2.14f);
                    Band(a,b,n,u.y-.8f,u.y,Alloy);return;
                }
                float eave=k==0?11.58f:u.y-.61f;
                Panels(a,b,n,floor<0?6.16f:floor,eave,false);
                if(k==0)Screen(a,b,n,eave,u.y-.39f,SmokeGlass,3.77f,2.23f);
                Band(a,b,n,k==0?u.y-.39f:eave,u.y,0xd5beaa,41);
                if(!near||span<8)return;
                int qn=(int)Math.Round(span/8.2f);
                for(int i=0;i<qn;i++){
                    var p=Between(a,b,(i+.5f)/qn)+n*.13f;
                    if(floor<0&&i%3==1){
                        var x=p-axis*1.89f;var y=p+axis*1.89f;
                        Band(x,y,n,.08f,3.69f,0x777779,40);
                        Band(x,y,n,2.44f,2.93f,SmokeGlass,18,.039f);
                    }
                    if(k==0){
                        var l=Y(p-axis*3.71f,11.63f);var r=Y(p+axis*3.71f,u.y-.34f);
                        Strap(l,r,n,.158f,Cream);Tube(l,Y(l,u.y-.26f),.117f,Alloy);
                    }
                }
                return;
            }
            if(k==4||k==12) {
                if(floor<0)Band(a,b,n,floor,5.84f,0xcecabf,34);
                Panels(a,b,n,5.84f,9.87f,true);
                Screen(a,b,n,9.87f,u.y-.91f,0x2c5669,2.51f,2.14f);
                Band(a,b,n,u.y-.91f,u.y,0xe2e0d8);
                if(!near)return;
                int count=Math.Max(1,(int)(span/4.71f));
                for(int i=0;i<count;i++) {
                    var p=Between(a,b,(i+.5f)/count);
                    var low=Y(p+n*.16f,9.9f);var high=Y(p+n*.91f,u.y-.1f);
                    Tube(low,high,.142f,0xd1c8b6);
                }
                return;
            }
            int levels=k==13?7:k>=14&&k<=15?2:k>=16?3:2;
            float step=(u.y-floor)/levels;
            if(!near)levels=1;
            if(!near)step=u.y-floor;
            for(int j=0;j<levels;j++) {
                float y=floor+j*step,t=y+step;
                Band(a,b,n,y,t-(k==13?.53f:1.48f),k==13?0x789293:k==5?0x3c5f72:0x44616d,18);
                Band(a,b,n,t-(k==13?.53f:1.48f),t,k>=17?0xc6ba9c:k==13?0xa2b4ad:0xe2ddd0,41,.031f);
            }
            if(!near)return;
            int cuts=Math.Max(1,(int)Math.Round(span/(k==13?2.71f:4.1f)));
            for(int j=0;j<cuts;j++) {
                var p=Between(a,b,(j+.5f)/cuts)+n*.088f;var r=axis*(k==13?.071f:.148f);
                Band(p-r,p+r,n,floor,u.y,Silver,41,.12f);
            }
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
            Nameplate(Up(stem,3.63f),outwards,.72f,(index%3+1).ToString(),Yellow);
            for(int j=-1;j<=1;j+=2) {
                var q=p+dir*(4.06f*j)+outwards*setout;
                Tube(q,Up(q,1.14f),.118f,0xbfc5c4,6);
                Tube(Up(q,.81f),Up(q,.97f),.13f,0xdb8134,6);
            }
        }

        void Pier(float x,float z,float dx,float dz,float span,float depth,float low,int color) {
            // Round-ended clerestory over the domestic level of each pier.
            var d=A(dx,dz).normalized;var n=Normal(d);var root=A(x,z);
            float r=depth*.5f;int k=near?16:7;
            for(int side=-1;side<=1;side+=2) {
                var p=root+d*((span*.5f-r)*side);
                var left=p+n*(r*side);var right=root-d*((span*.5f-r)*side)+n*(r*side);
                Screen(left,right,n*side,low,low+3.57f,SmokeGlass,2.79f,2.44f);
                Band(left,right,n*side,low+3.57f,low+4.17f,0xbdb8ac);
                for(int j=0;j<k;j++) {
                    float u=j*Mathf.PI/k,v=(j+1)*Mathf.PI/k;
                    var a=(d*Mathf.Sin(u)+n*Mathf.Cos(u))*side;
                    var b=(d*Mathf.Sin(v)+n*Mathf.Cos(v))*side;
                    var l=p+a*r;var h=p+b*r;
                    Band(l,h,a,low,low+3.57f,SmokeGlass,18);
                    Band(l,h,a,low+3.57f,low+4.17f,0xbfb6aa);
                    if(near)Tube(Y(l,low),Y(l,low+3.61f),.125f,Silver);
                    Tri(Y(l,low+4.17f),Y(h,low+4.17f),Y(p,low+4.17f),color,40);
                }
            }
            var start=root-d*(span*.5f-r);var end=root+d*(span*.5f-r);
            Top(Y(start-n*r,low+4.17f),Y(start+n*r,low+4.17f),Y(end+n*r,low+4.17f),Y(end-n*r,low+4.17f),color,40);
            if(!near)return;
            for(int j=0;j<4;j++) {
                var p=Between(start,end,(j+.5f)/4);
                for(int s=-1;s<=1;s+=2){
                    var q=p+n*s*(r+.81f);
                    var h=Y(q,18.47f);var a=q-d*.92f;var b=q+d*.92f;
                    Deck(Y(a,18.47f),Y(b,18.47f),1.52f,5.64f,Silver,40);
                    for(int sign=-1;sign<=1;sign+=2) {
                        var l=Y(q+n*.76f*sign,12.86f);var g=Y(l,18.45f);
                        Band(l-d*.92f,l+d*.92f,n*sign,12.84f,18.49f,0xb4a998,40,.028f);
                        Tube(l,h+n*.74f*sign,.145f,Silver);
                    }
                    Tube(h,Y(q+n*s*4.85f,12.94f),.101f,Alloy);
                }
            }
        }
        static float CheckIn(float z){return 25.94f-3.81f*Sq((z-34)/76);}
        static Vector3 Plate(float x,float z,float delta=0){return Y(A(x,z),CheckIn(z)+delta);}
        void Three() {
            var u=A(1,0);var n=A(0,1);
            Pier(148.27f,-270.3f,.006f,1,247,19.78f,12.81f,0xbeb6ad);
            Pier(-175.67f,-270.7f,.008f,1,246.6f,19.31f,12.81f,0xbeb5a9);
            for(int i=0;i<2;i++){
                var p=A(i==0?148.3f:-176.3f,-420f);
                Box(8.4f,5.13f,12.79f,14.62f,0xb8795c,35,p.x,p.z,14.9f*Degree);
            }
            // The passenger hall has a shallow arched roof over the check-in bays.
            int cuts=near?15:6;
            for(int i=0;i<cuts;i++){
                float z=-.3f+104.47f*i/cuts,w=-.3f+104.47f*(i+1)/cuts;
                var a=Plate(-97,z);var b=Plate(81.12f,z);var c=Plate(81.12f,w);var d=Plate(-97,w);
                Top(a,b,c,d,0xbdb7ac,40);
                for(int s=-1;s<=1;s+=2) {
                    var l=s<0?a:b;var r=s<0?d:c;
                    Rim(l,r,u*s,.82f,Alloy);
                    var p=l-u*s*1.97f;var q=r-u*s*1.97f;
                    Wall(Y(p,15.16f),Y(q,15.16f),Up(q,-.79f),Up(p,-.79f),u*s,i%6==1?Ochre:0xadada6,40);
                    if(near)Tube(Y(p,15.23f),Up(p,-.77f),.17f,Silver);
                }
                if(!near)continue;
                for(int j=0;j<9;j++) {
                    float x=-90.6f+j*20.55f;
                    Ribbon(Plate(x,z,.041f),Plate(x,w,.041f),.174f,0xa6a297);
                    if(i%4==0||i>11)continue;
                    var x1=Plate(x+3.12f,z,.08f);var x2=Plate(x+3.12f,w,.08f);
                    Top(x1,x2,x2+u*1.62f,x1+u*1.62f,0x959d9c,18);
                }
            }
            for(int s=-1;s<=1;s+=2) {
                float z=s<0?-.3f:104.17f;
                var p=Plate(-97,z);var q=Plate(81.12f,z);
                Rim(p,q,n*s,.87f,Alloy);
                var a=p-n*s*3.81f;var b=q-n*s*3.81f;
                Screen(a,b,n*s,15.17f,a.y-.8f,0x425861,2.81f,2.7f);
                if(!near)continue;
                for(int j=0;j<11;j++){
                    var l=Between(a,b,(j+.03f)/11);var r=Between(a,b,(j+.48f)/11);
                    var x=l+n*s*.29f;var y=r+n*s*.29f;
                    Band(x,y,n*s,15.24f,19.12f,Ochre,35);
                    for(int k=0;k<3;k++)Port(Y(Between(x,y,(k+.5f)/3)+n*s*.087f,16.71f),n*s,.362f);
                    Tube(Y(x,19.15f),r+n*s*3.74f,.221f,Alloy);
                }
            }
            // Elevated drop-off, two louvred strips separated by an open slot.
            for(int i=0;i<=16;i++) {
                float x=-92+10.61f*i;
                if(i==1||i==2)continue;
                var a=Y(A(x,101.2f),20.92f);var b=Y(A(x,136.3f),14.31f);
                Tube(a,b,.32f,Cream,near?8:5);
                var foot=Y(A(x,130.54f),7.66f);
                var s=Between(a,b,.81f);
                Tube(foot,s,.278f,Cream,6);Tube(Y(foot,12.58f),Between(a,b,.673f),.183f,Alloy);
                if(i<16&&i!=0) {
                    var d=u*10.61f;
                    for(int k=0;k<2;k++){
                        float from=k==0?.014f:.699f,to=k==0?.463f:1;
                        var p=Between(a,b,from);var q=Between(a,b,to);
                        if(!near){Top(p,p+d,q+d,q,0xc9c3b5,40);continue;}
                        for(int j=0;j<19;j++){
                            var left=Up(p+d*((j+.16f)/19),.29f);var right=Up(q+d*((j+.16f)/19),.29f);
                            var blade=u*.272f+Vector3.up*.091f;
                            Top(left,right,right+blade,left+blade,0xd7d4c6,41);
                            Wall(Up(left,-.058f),Up(right,-.058f),Up(right+blade,-.058f),Up(left+blade,-.058f),-Vector3.up,0xbebbac,41);
                        }
                        for(int j=0;j<=2;j++){
                            var v=Between(p,q,j*.5f);
                            Tube(v,v+d,.151f,Silver);
                        }
                    }
                    Doors(A(x+5.31f,100.88f),n,7.72f,i);
                }
                if(i%2==0)Bent(A(x,117.3f),n,5.51f);
            }
            for(int i=0;i<8;i++)Bent(A(-339+i*24.2f,139.57f),n,4.4f);
            for(int i=0;i<4;i++)Bent(A(158.4f,163.5f+23*i),u,4.04f);
            if(!near)return;
            for(int i=0;i<34;i++)for(int j=0;j<2;j++) {
                float x=-127+6.71f*i,z=j==0?109.92f:124.51f;
                Ribbon(Y(A(x,z),7.784f),Y(A(x+3.42f,z),7.784f),.161f,0xf3ebd6,42);
            }
            for(int i=0;i<5;i++){
                var q=A(-77.3f+i*36.1f,-74.6f);Equipment(q.x,q.z,15.31f);
            }
        }
        void Bent(Vector3 p,Vector3 n,float r) {
            float z=Grade(p)-1.28f;if(z<1.23f)return;
            var q=Y(p,z);
            Tube(Up(p,-.42f),q,.78f,Stone,near?8:4);
            Tube(q-n*r,q+n*r,.52f,Concrete);
            if(near&&z>3)for(int i=-1;i<=1;i+=2)Tube(Up(q,-2.43f),q+n*(i*r*.78f),.31f,Concrete);
        }


        static Vector3 Flange(float t,float s,float extra=0) {
            float width=Mathf.Sin(t*Mathf.PI);
            float x=197.15f-1.48f*t+width*(-46.6f+71.12f*s);
            var p=A(x,-79.15f+217.5f*t);
            return Y(p,Petal(p)+extra+.237f+width*(1.37f+1.69f*Mathf.Sin(Mathf.PI*s)));
        }
        static readonly float[] ArrivalsEdge={210.59f,218.16f,224.35f,227.73f,229.71f,229.75f,229.26f,228.17f,226.06f,221.48f,214.15f};
        static Vector3 Curb(int i){return A(ArrivalsEdge[i],-55+i*17);}
        void Two() {
            var x=A(1,0);var z=A(0,1);
            // Two folds meet at the sharp tips of the curved T2 hall.
            int rows=near?26:12,sections=near?9:4;
            for(int i=0;i<rows;i++) {
                float u=(float)i/rows,v=(float)(i+1)/rows;
                for(int j=0;j<sections;j++){
                    float s=(float)j/sections,t=(float)(j+1)/sections;
                    var a=Flange(u,s);var b=Flange(u,t);var c=Flange(v,t);var d=Flange(v,s);
                    if(i==0)Tri(a,c,d,0xc2c1bb,40);
                    else if(i==rows-1)Tri(a,b,c,0xc2c1bb,40);
                    else Top(a,b,c,d,0xc2c1bb,40);
                    if(j==0||j==sections-1) {
                        var p=j==0?a:b;var q=j==0?d:c;
                        Wall(p,q,Y(q,Petal(q)-.027f),Y(p,Petal(p)-.027f),j==0?-x:x,0x6c8087,18);
                        Tube(p,q,.236f,0xe3dfd3,near?7:4);
                    }
                    if(near&&j>0)Ribbon(Up(a,.058f),Up(d,.058f),.119f,0xa7a8a1);
                }
            }
            for(int i=0;i<6;i++) {
                float f=-28.6f+i*21.4f,first=Math.Abs(f)<40?109:119,limit=i<4?148:154;
                for(float j=first;j<limit;j+=12.7f) {
                    var p=A(j,f);var q=p+x*4.81f;
                    var a=Y(p,Petal(p)+.72f);var b=Y(q,Petal(q)+.72f);
                    Deck(a,b,2.74f,.91f,0xd3dbd6,18);
                    if(near)for(int s=-1;s<=1;s+=2)Tube(a+z*(s*1.4f),b+z*(s*1.4f),.129f,Alloy);
                }
            }
            // The two halves of T2 straddle a loop road. The high-level
            // galleries pass over both lanes, including the link to T3.
            Passage(A(76.8f,38.8f),A(103.2f,38.83f),10.01f,8.52f,13.38f);
            Passage(A(226.4f,25.1f),A(269.8f,25.1f),11.37f,8.71f,14.15f);
            Passage(A(213.2f,106.44f),A(259.78f,106.44f),8.91f,8.83f,14.17f);
            // Exposed branches supporting the overhang at the east loop.
            for(int i=0;i<10;i++) {
                var p=Curb(i);var r=Curb(i+1);var axis=(r-p).normalized;
                var n=-Normal(r-p);var toe=p+n*.63f;
                float u=Petal(p)-.12f,v=Petal(r)-.12f;
                var a=Y(p,u);var b=Y(r,v);
                var l=Y(p+n*8.7f,u+.91f);var h=Y(r+n*8.7f,v+.91f);
                Top(a,b,h,l,0xd6d1c2,40);
                Wall(Up(a,-.58f),Up(b,-.58f),Up(h,-.58f),Up(l,-.58f),-Vector3.up,0xd8d3c6);
                Rim(l,h,n,.63f,0xe3e1d9);
                var q=Y(toe,6.18f);
                Tube(Up(toe,-.28f),q,.412f,Cream,near?8:4);
                Tube(q,Up(l,-.52f),.308f,Cream,near?7:4);
                Tube(q,Up(Between(l,h,.66f),-.47f),.271f,Alloy,near?6:4);
                if(!near)continue;
                Tube(Y(toe,4.97f),Between(q,Up(l,-.52f),.53f),.191f,Alloy);
                Tube(Y(toe,5.26f),Up(Between(a,b,.48f),-.49f),.176f,Silver);
                Tube(l,h,.151f,Cream,6);
                for(int j=0;j<5;j++) {
                    float t=j*.2f;
                    Tube(Up(Between(a,b,t),-.63f),Up(Between(l,h,t),-.62f),.131f,Cream);
                }
                if(i!=4&&i!=9)Doors(Between(p,r,.48f)+n*.17f,n,.17f,i,.43f);
                if(i==6) {
                    var m=Between(p,r,.5f)+n*.73f;
                    var left=m-axis*7.98f;var right=m+axis*7.98f;
                    Band(left,right,n,7.09f,10.65f,Quartz,34);
                    Nameplate(Y(m+n*.16f,8.31f),n,1.04f,"TERMINAL 2",Charcoal);
                }
            }
            // Low silver spine over the E gates, with alternating service
            // skylights, longitudinal seams and a rounded blue clerestory.
            PierB();
            var endA=A(231.62f,-101.21f);var endB=A(286.7f,-126.61f);
            var along=(endB-endA).normalized;var outwards=-Normal(along);
            var q0=Y(endA,16.19f);var q1=Y(endB,16.19f);
            for(int i=0;i<9;i++) {
                float t=i/9f;
                var p=Between(q0,q1,t);var q=Between(q0,q1,t+1f/9);
                var a=p+outwards*3.29f;var b=q+outwards*3.29f;
                Top(p,q,b,a,Cream);
                Rim(a,b,outwards,.54f,Alloy);
                if(near)Tube(Up(p,-6.14f),Up(a,-.43f),.147f,Alloy);
            }
        }
        void PierB(){
            var ax=(B(1,0)-B(0,0)).normalized;var n=Normal(ax);
            var a=Y(B(3.1f,.65f),16.12f);var b=Y(B(340.2f,1.02f),16.12f);
            var l=Up(a,2.21f);var r=Up(b,2.21f);
            for(int side=-1;side<=1;side+=2){
                var s=n*(side*10.2f);var x=a+s;var z=b+s;
                Screen(x,z,n*side,16.08f,18.28f,0x455e69,3.85f,2.14f);
                Top(l,r,r+s,l+s,0xc1c0b8,40);
                if(!near)continue;
                for(int j=0;j<14;j++){
                    var p=Between(x,z,(j+.5f)/14);var q=p+ax*5.26f;
                    Deck(Up(p,.6f)+n*side*3.69f,Up(q,.6f)+n*side*3.69f,2.37f,.62f,0x9face4,18);
                    if(j%3==1){
                        var t=p+ax*10.2f+n*side*4.4f;
                        Equipment(t.x,t.z,16.15f);
                    }
                }
            }
            Band(a-n*10.2f,a+n*10.2f,-ax,16.1f,18.32f,GlassBlue,18);
            Band(b-n*10.2f,b+n*10.2f,ax,16.1f,18.32f,GlassBlue,18);
        }

        // The older terminal has a vaulted transit annex, blue ribbon glass
        // and a low cylindrical sunshade in front of the check-in floor.
        static Vector3 Barrel(float x,float a) {
            return Y(C(x,-86.21f-8.79f*Mathf.Cos(a)),9.43f+5.44f*Mathf.Sin(a));
        }
        void One() {
            var x=(C(1,0)-C(0,0)).normalized;var n=-Normal(x);
            int count=near?17:8;
            for(int j=0;j<count;j++) {
                float a=-1.18f+2.82f*j/count,b=-1.18f+2.82f*(j+1)/count;
                var l=Barrel(-77.3f,a);var r=Barrel(74.91f,a);
                var v=Barrel(-77.3f,b);var w=Barrel(74.91f,b);
                var normal=n*Mathf.Cos(a)+Vector3.up*Mathf.Sin(a);
                Wall(l,r,w,v,normal,j%4==2?0xadb4b6:0xbec2c1,41);
                Wall(l+n*.044f,r+n*.044f,w+n*.044f,v+n*.044f,-normal,0x8f989b,41);
                for(int i=-1;i<=1;i+=2) {
                    var p=i<0?l:r;var q=i<0?v:w;
                    Wall(p,q,q-n*1.08f,p-n*1.08f,x*i,Alloy);
                }
                if(!near)continue;
                for(int i=0;i<=21;i++) {
                    float u=-77.34f+i*7.249f;
                    var p=Barrel(u,a);var q=Barrel(u,b);
                    Tube(p+normal*.101f,q+normal*.101f,.116f,0xd6dadb,5);
                }
            }
            Nameplate(Y(C(-29,-95.47f),10.27f),n,1.94f,"CAIRO INTERNATIONAL AIRPORT",0x203541);
            Nameplate(Y(C(-29,-95.41f),7.27f),n,1.56f,"TERMINAL 1",0x203541);
            for(int i=0;i<=15;i++){
                float u=-76.2f+i*9.92f;
                var p=C(u,-86.29f);
                Tube(Up(p,-.28f),Y(p,8.26f),.327f,Cream,near?8:4);
                Tube(Y(p,3.84f),Y(p+n*4.91f,5.37f),.193f,Alloy);
                if(i<15)Doors(C(u+4.72f,-85.28f),n,.21f,i);
            }
            for(int i=0;i<3;i++){
                var p=C(-27.3f+i*6.1f,-91.5f);
                Tube(Y(p,13.3f),Y(p,20.68f),.087f,Alloy,5);
                if(!near)continue;
                for(int j=0;j<3;j++){
                    var l=Y(p,20.45f-j*.55f);var r=Up(l+x*2.33f+n*.56f,-.22f);
                    Wall(l,r,Up(r,-.56f),Up(l,-.56f),n,j==0?0xb83f35:j==1?Cream:0x2d3539);
                }
            }
            // Two shallow vaults over the airside annex and transfer lounge.
            for(int row=0;row<2;row++){
                float start=-64.48f+67.22f*row;
                int struts=near?17:6;
                for(int i=0;i<struts;i++){
                    float u=(float)i/struts,v=(float)(i+1)/struts;
                    float l=start+66.48f*u,r=start+66.48f*v;
                    float y=15.37f+5.27f*Mathf.Sin(u*Mathf.PI),h=15.37f+5.27f*Mathf.Sin(v*Mathf.PI);
                    var a=Y(C(l,2.31f),y);var b=Y(C(r,2.31f),h);
                    var c=Y(C(r,95.24f),h);var d=Y(C(l,95.24f),y);
                    Top(a,b,c,d,i==struts/2?0x6b8c98:0xc0c0b9,i==struts/2?18:40);
                    Wall(a,b,Y(b,14.15f),Y(a,14.15f),n,0x6e8084,18);
                    Wall(d,c,Y(c,14.15f),Y(d,14.15f),-n,0x52717e,18);
                    if(near) {
                        Tube(d,c,.16f,Alloy);
                        Tube(d,Y(d,14.15f),.118f,Cream);
                        for(int j=0;j<6;j++) {
                            float f=(j+.31f)/6;
                            Ribbon(Up(Between(a,d,f),.067f),Up(Between(b,c,f),.067f),.29f,0xcdd2cf);
                        }
                    }
                }
            }
            for(int i=0;i<4;i++){
                var p=C(88+i*19.2f,63.9f);
                Equipment(p.x,p.z,12.76f);
            }
            // Hall 3 and the enclosed walkway to the Air Mall.
            var l1=C(213,-79.4f);var l2=C(269.1f,-138.44f);
            var outwards=-Normal(l2-l1);
            var a1=Y(l1,8.71f);var a2=Y(l2,8.71f);
            Deck(a1+outwards*5.7f,a2+outwards*5.7f,12.8f,.97f,0xe5dfcf);
            Band(l1,l2,outwards,8.78f,12.42f,0xe0dfdc,34,.32f);
            Nameplate(Y(Between(l1,l2,.5f)+outwards*.85f,9.44f),outwards,1.67f,"CAIRO AIRPORT",Charcoal);
            for(int i=0;i<9;i++){
                var p=Between(l1,l2,(i+.5f)/9)+outwards*7.8f;
                Tube(Up(p,-.19f),Y(p,8.18f),.31f,Quartz,6);
            }
            Passage(P(724.41f,1644.5f),P(653.75f,1593.4f),5.9f,6.43f,10.81f);
            Passage(P(625.1f,1580.84f),P(613.4f,1579.4f),5.26f,6.41f,10.8f);
            Passage(P(615.71f,1580.74f),P(591.5f,1561.45f),5.36f,6.42f,10.83f);
            Passage(P(592.6f,1562.49f),P(590.48f,1551.81f),5.38f,6.41f,10.86f);
        }

        void Links() {
            if(!one) {
                // Glazed Warren truss between Terminal 3 and Le Méridien.
                var a=A(-78.39f,99.14f);var b=A(-67.31f,305.1f);
                Passage(a,b,5.49f,13.57f,18.71f);
                var n=Normal(b-a);
                for(int s=-1;s<=1;s+=2) {
                    var p=a+n*(s*3.11f);var q=b+n*(s*3.11f);
                    Tube(Y(p,13.62f),Y(q,13.62f),.214f,Cream);
                    Tube(Y(p,18.64f),Y(q,18.64f),.214f,Cream);
                    if(!near)continue;
                    for(int i=0;i<42;i++) {
                        var l=Between(p,q,i/42f);var r=Between(p,q,(i+1)/42f);
                        Tube(Y(l,i%2==0?13.65f:18.66f),Y(r,i%2==0?18.66f:13.65f),.181f,Alloy,5);
                    }
                }
                for(int j=0;j<3;j++) {
                    var p=Between(a,b,j==0?.315f:j==1?.536f:.784f);
                    Tube(Up(p,-.31f),Y(p,13.8f),.95f,0xb6aaa2,near?9:5);
                    Tube(Y(p-n*3.21f,13.33f),Y(p+n*3.21f,13.33f),.52f,Concrete);
                }
                // The short car park station lies on the first diverging guideway.
                var car=P(426.58f,590.76f);var d=P(.7896f,.6135f);
                Station(car,d);
                var q0=A(166.56f,117.71f);
                Passage(q0-A(0,27),q0+A(0,12),12.33f,9.8f,18.36f);
                Deck(Y(q0-A(0,25),18.73f),Y(q0+A(0,14),18.73f),14.73f,.57f,0xd2d0c9,41);
            } else {
                Passage(C(74.1f,-13.11f),C(97.11f,-20.38f),6.81f,6.5f,11.47f);
            }
            var path=one?Shuttle:Train;
            for(int i=0;i+3<path.Length;i+=2) {
                var a=P(path[i],path[i+1]);var b=P(path[i+2],path[i+3]);
                var n=Normal(b-a);
                var p=Y(a,12.08f);var q=Y(b,12.08f);
                Deck(p,q,5.69f,1.45f,0x949493,43);
                if(!near)continue;
                for(int s=-1;s<=1;s+=2) {
                    var l=p+n*(s*2.71f);var r=q+n*(s*2.71f);
                    Deck(Up(l,.55f),Up(r,.55f),.39f,.59f,Concrete,43);
                    Tube(Up(l,1.11f),Up(r,1.11f),.068f,Alloy);
                    Tube(Up(l,.85f),Up(r,.85f),.042f,Silver);
                    Tube(Up(p+n*(s*.94f),.18f),Up(q+n*(s*.94f),.18f),.139f,0x696b69);
                    int count=Math.Max(1,(int)Math.Round((q-p).magnitude/4.6f));
                    for(int j=0;j<count;j++){
                        var f=Between(l,r,j/(float)count);
                        Tube(f,Up(f,1.14f),.061f,Alloy);
                    }
                }
            }
            for(int k=0;k<Bents.Length;k+=4) {
                if((Bents[k+1]>1060)!=one)continue;
                var p=P(Bents[k],Bents[k+1]);var n=P(-Bents[k+3],Bents[k+2]);
                Tube(Up(p,-.36f),Y(p,10.72f),.866f,Stone,near?8:4);
                Tube(Y(p-n*2.61f,10.23f),Y(p+n*2.61f,10.23f),.581f,0xbdb8af);
                if(near)for(int s=-1;s<=1;s+=2)Tube(Y(p,8.72f),Y(p+n*s*2.01f,10.23f),.388f,Concrete);
            }
            var center=one?P(589.37f,1649.78f):P(230.48f,426.27f);
            var d0=one?P(.104f,.995f):P(.768f,.641f);
            for(int j=-1;j<=1;j++)Vehicle(center+d0*(j*11.08f),d0,j);
        }
        void Station(Vector3 mid,Vector3 d) {
            var a=mid-d*23.5f;var b=mid+d*23.5f;var n=Normal(d);
            Deck(Y(a,12.24f),Y(b,12.24f),17.7f,2.43f,Stone);
            Deck(Y(a,19.18f),Y(b,19.18f),18.49f,.88f,0xceccbe);
            // A projecting lift core and an enclosed stair meet the car park walkway.
            var lift=mid+n*6.18f+d*12.81f;
            Box(5.51f,5.41f,-.28f,20.79f,0xbfc3c0,41,lift.x,lift.z,.66f);
            Box(5.66f,5.55f,15.34f,19.28f,0x446677,18,lift.x,lift.z,.66f);
            var stair=a+n*9.83f+d*4.71f;
            var top=Y(stair+d*29,12.45f);
            Deck(Up(stair,.24f),top,3.79f,.73f,0xb5b7b3);
            for(int j=0;j<16;j++) {
                var p=Between(Up(stair,.24f),top,j/16f);var q=Between(Up(stair,.24f),top,(j+1)/16f);
                if(near)Tube(p+n*1.86f,Up(p+n*1.86f,1.05f),.076f,Alloy);
                Tube(Up(p+n*1.86f,1.05f),Up(q+n*1.86f,1.05f),.086f,Alloy);
            }
            for(int k=-1;k<=1;k+=2){
                var p=a+n*k*8.14f;var q=b+n*k*8.14f;
                Screen(p,q,n*k,12.21f,18.33f,0x567885,2.31f,2.08f);
                for(int i=0;i<3;i++){
                    var r=Between(p,q,.13f+i*.37f);
                    Tube(Up(r,-.33f),Y(r,18.47f),.622f,Alloy,near?7:4);
                }
            }
        }
        void Vehicle(Vector3 mid,Vector3 dir,int index) {
            var e=dir.normalized;var n=Normal(e);
            var start=Y(mid-e*5.33f,12.38f);var end=Y(mid+e*5.33f,12.38f);
            int red=0xba3332;
            Deck(Up(start,3.94f),Up(end,3.94f),3.3f,.41f,red,42);
            Deck(Up(start,1.11f),Up(end,1.11f),3.4f,.82f,red,42);
            for(int k=-1;k<=1;k+=2) {
                var p=start+n*(k*1.63f);var q=end+n*(k*1.63f);
                Wall(Up(p,1.08f),Up(q,1.08f),Up(q,3.59f),Up(p,3.59f),n*k,0x192e3b,18);
                var tip=k>0?end:start;
                var u=tip-n*1.64f;var v=tip+n*1.64f;
                Wall(Up(u,1.07f),Up(v,1.07f),Up(v,3.58f),Up(u,3.58f),e*k,0x162b32,18);
                if(!near)continue;
                for(int j=0;j<5;j++) {
                    var r=Between(p,q,j*.25f);
                    Tube(Up(r,.87f),Up(r,3.81f),j==0||j==4?.183f:.085f,red,5);
                }
                Tube(Up(p,.91f),Up(q,.91f),.084f,0xeba591);
                if(index==k) {
                    var chin=Up(tip,.45f)+e*k*.67f;
                    var cap=Up(tip,3.95f)+e*k*.15f;
                    var toe=Up(tip,1.33f)+e*k*1.08f;
                    Wall(cap-n*1.35f,cap+n*1.35f,toe+n*1.53f,toe-n*1.53f,e*k,0x1d3039,18);
                    Wall(chin-n*1.27f,chin+n*1.27f,toe+n*1.53f,toe-n*1.53f,e*k,0xbd302c,42);
                    for(int hand=-1;hand<=1;hand+=2) {
                        var side=n*hand;
                        var f=tip+side*1.65f;
                        Wall(Up(f,.42f),Up(f,3.92f),cap+side*1.35f,toe+side*1.53f,side,0xbf3831);
                        Tube(cap+side*1.35f,toe+side*1.53f,.14f,red,6);
                    }
                }
                if(index==k)for(int h=-1;h<=1;h+=2)Tube(Up(tip+n*h,1.69f)+e*k*.07f,Up(tip+n*h*.4f,1.61f)+e*k*.07f,.084f,Cream);
            }
        }

        static readonly Vector3 ATC=P(919.98f,436.22f);
        static Vector3 Shaft(float y,float angle,float offset=0) {
            float u=Clamp((y+1)/99,0,1);
            return ATC+Polar(5.46f+2.63f*Sq(1-u)+offset,y,angle);
        }
        void Tower() {
            int count=near?20:12;int tiers=near?13:7;
            for(int i=0;i<count;i++) {
                float a=Tau*i/count,b=Tau*(i+1)/count;
                for(int j=0;j<tiers;j++) {
                    float l=-.41f+97.95f*j/tiers,h=-.41f+97.95f*(j+1)/tiers;
                    var p=Shaft(l,a);var q=Shaft(l,b);var c=Shaft(h,b);var d=Shaft(h,a);
                    var n=Flat(p-ATC).normalized;
                    Wall(p,q,c,d,n,i%2==0?0x667e86:0xd8cdb7,i%2==0?18:34);
                    if(!near)continue;
                    var u=Shaft(h-1.18f,a,.22f);var v=Shaft(h-1.18f,b,.22f);
                    Wall(u,v,Up(v,1.19f),Up(u,1.19f),n,0xe3ded2,34);
                    Tube(p+n*.051f,d+n*.051f,.089f,0xdbd3c5);
                    Tube(Up(u,1.2f),Up(v,1.2f),.097f,0xb9ae9f);
                }
            }
            int sides=near?24:12;
            float[] level={95.9f,97.58f,98.13f,99.41f,100.58f,101.19f,106.81f,107.54f,108.53f,110};
            float[] width={5.71f,6.8f,7.7f,7.76f,8.86f,9.01f,10.57f,10.62f,9.31f,8.41f};
            for(int i=0;i<level.Length-1;i++) {
                bool blue=i==5||i==2;
                Drum(sides,width[i],width[i+1],level[i],level[i+1],blue?0x31606d:i==6?0x477d84:0xddd7c6,blue?18:41,ATC.x,ATC.z);
                if(!near||!blue)continue;
                for(int k=0;k<sides;k++){
                    var n=Polar(1,0,Tau*k/sides);
                    Tube(Y(ATC+n*(width[i]+.094f),level[i]),Y(ATC+n*(width[i+1]+.094f),level[i+1]),.099f,0x678690);
                }
            }
            Passage(P(919.2f,430.1f),P(917.2f,419.42f),5.81f,4.71f,9.42f);
            if(near)for(int i=0;i<4;i++)Equipment(891+8.9f*i,408.53f+i*2.7f,14.36f);
        }

        void Boarding() {
            // Stand lines determine the direction of parked passenger bridges. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                int mask=(int)Gates[k+4];
                bool arm=(mask&2)!=0,branch=(mask&4)!=0;
                int guard=0xc8cbcb,panels=0x394e59;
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
                    Wall(x,z,Y(z,lo),Y(x,lo),n,arm?panels:0x5a6872,16);
                    x+=n*.07f;z+=n*.07f;
                    Wall(x,z,Up(z,-.6f),Up(x,-.6f),n,guard,41);
                    Wall(Y(x,lo),Y(z,lo),Y(z,lo+.63f),Y(x,lo+.63f),n,Cream,41);
                    if(arm) {
                        // Telescoping sleeve and the two joints between sections.
                        var p=Between(x,z,.46f)+n*.08f;
                        var r=z+n*.08f;
                        Wall(Up(p,-.52f),Up(r,-.52f),Y(r,lo+.54f),Y(p,lo+.54f),n,0x4d666d,16);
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



        // OSM rings and constrained roof tessellation, rotated into the airport frame.
        static readonly float[] Plan={
            -110.500f,-46.300f,-112.100f,-52.500f,-121.700f,-55.000f,-111.900f,-93.100f,-100.800f,-100.200f,
            -106.300f,-111.500f,-95.400f,-117.200f,-83.800f,-115.300f,-9.900f,-97.300f,-8.700f,-99.800f,
            -3.800f,-101.000f,8.600f,-102.100f,16.400f,-101.300f,23.900f,-99.000f,30.900f,-95.700f,
            35.800f,-92.200f,39.900f,-88.400f,40.400f,-87.200f,40.300f,-84.500f,121.700f,-62.200f,
            113.200f,-39.800f,87.900f,-43.800f,75.000f,-1.600f,84.635f,4.795f,79.615f,20.165f,
            73.700f,27.200f,50.800f,117.200f,-117.600f,73.000f,-92.500f,-17.300f,-103.500f,-20.200f,
            -106.300f,-46.800f,127.665f,-43.520f,122.365f,-41.020f,113.165f,-39.820f,121.665f,-62.220f,
            129.265f,-60.120f,132.755f,-61.375f,133.025f,-60.710f,138.775f,-50.575f,147.300f,-57.490f,
            147.680f,-56.985f,145.900f,-55.595f,140.635f,-64.915f,142.560f,-65.960f,179.765f,-73.520f,
            178.265f,-75.220f,154.860f,-61.800f,149.955f,-70.435f,172.365f,-85.520f,171.565f,-87.120f,
            173.165f,-91.320f,159.765f,-93.120f,216.665f,-318.120f,237.265f,-394.820f,274.365f,-383.620f,
            197.465f,-86.420f,193.565f,-85.020f,191.565f,-79.520f,-141.940f,-168.620f,-140.240f,-174.720f,
            -154.740f,-175.520f,-95.940f,-407.420f,-75.940f,-476.920f,-38.640f,-464.620f,-115.140f,-165.920f,
            -119.640f,-166.720f,-121.540f,-162.420f,-124.340f,-161.020f,-116.085f,-148.510f,-125.790f,-142.795f,
            -120.140f,-133.755f,-121.200f,-135.455f,-111.290f,-141.245f,-110.190f,-139.580f,-95.440f,-117.220f,
            -106.240f,-111.520f,-115.550f,-126.415f,-105.405f,-132.330f,87.245f,121.695f,83.845f,114.895f,
            80.445f,108.095f,79.895f,103.195f,79.345f,98.295f,80.045f,88.895f,82.295f,80.145f,
            84.545f,71.395f,86.795f,62.645f,89.045f,53.895f,91.295f,45.145f,93.545f,36.395f,
            95.795f,27.645f,98.045f,18.895f,100.145f,13.195f,102.245f,7.495f,105.190f,3.190f,
            110.475f,-1.775f,116.580f,-5.130f,121.610f,-6.650f,126.635f,-8.175f,135.270f,-10.415f,
            143.900f,-12.650f,152.535f,-14.890f,161.165f,-17.130f,170.425f,-18.995f,179.685f,-20.865f,
            188.950f,-22.730f,198.210f,-24.600f,207.470f,-26.465f,211.215f,-24.940f,213.220f,-22.705f,
            214.285f,-18.055f,215.345f,-13.405f,216.670f,-5.130f,217.995f,3.145f,219.320f,11.420f,
            220.645f,19.695f,221.480f,27.095f,222.310f,34.490f,222.090f,40.805f,221.865f,47.120f,
            221.190f,53.780f,220.520f,60.435f,219.845f,67.095f,217.980f,74.160f,216.110f,81.230f,
            214.245f,88.295f,211.680f,96.930f,209.110f,105.560f,206.545f,114.195f,203.710f,121.360f,
            200.880f,128.530f,198.045f,135.695f,194.045f,142.630f,190.045f,149.560f,186.045f,156.495f,
            180.210f,163.030f,174.380f,169.560f,168.545f,176.095f,161.195f,181.045f,153.845f,185.995f,
            147.730f,180.260f,141.620f,174.520f,135.510f,168.785f,129.395f,163.045f,123.285f,157.310f,
            117.170f,151.570f,111.055f,145.830f,104.945f,140.095f,99.645f,134.795f,94.345f,129.495f,
            90.795f,125.595f,81.000f,101.195f,81.000f,109.205f,81.000f,93.190f,81.000f,85.180f,
            91.000f,115.880f,91.000f,125.820f,91.000f,56.230f,91.000f,46.290f,91.000f,86.055f,
            91.000f,95.995f,91.000f,105.940f,91.000f,66.170f,91.000f,76.115f,101.000f,30.150f,
            101.000f,49.420f,101.000f,126.515f,101.000f,136.150f,101.000f,20.510f,101.000f,10.875f,
            101.000f,39.785f,101.000f,116.875f,101.000f,59.060f,91.000f,66.175f,101.000f,107.240f,
            101.000f,97.605f,101.000f,68.695f,101.000f,87.965f,101.000f,78.330f,111.000f,7.790f,
            111.000f,17.650f,111.000f,135.925f,111.000f,145.780f,111.000f,-2.065f,111.000f,126.065f,
            111.000f,27.505f,111.000f,116.210f,111.000f,37.360f,111.000f,106.355f,111.000f,47.215f,
            111.000f,96.500f,111.000f,57.075f,111.000f,86.640f,111.000f,66.930f,111.000f,76.785f,
            121.000f,3.045f,121.000f,145.655f,121.000f,155.165f,121.000f,-6.465f,121.000f,22.060f,
            121.000f,136.150f,121.000f,31.565f,121.000f,126.640f,121.000f,12.550f,121.000f,41.075f,
            121.000f,117.135f,121.000f,50.580f,121.000f,107.625f,121.000f,60.090f,121.000f,98.120f,
            121.000f,69.595f,121.000f,88.610f,121.000f,79.105f,131.000f,154.890f,131.000f,164.550f,
            131.000f,0.355f,131.000f,-9.305f,131.000f,10.010f,131.000f,145.235f,131.000f,19.670f,
            131.000f,135.575f,131.000f,29.330f,131.000f,125.915f,131.000f,38.990f,131.000f,116.255f,
            131.000f,48.645f,131.000f,106.600f,131.000f,58.305f,131.000f,96.940f,131.000f,67.965f,
            131.000f,87.280f,131.000f,77.625f,141.000f,164.160f,141.000f,173.940f,141.000f,-2.120f,
            141.000f,-11.900f,141.000f,7.660f,141.000f,154.380f,141.000f,17.445f,141.000f,144.595f,
            141.000f,27.225f,141.000f,134.815f,141.000f,37.005f,141.000f,125.035f,141.000f,46.785f,
            141.000f,115.255f,141.000f,56.565f,141.000f,105.475f,141.000f,66.350f,141.000f,95.690f,
            141.000f,76.130f,141.000f,85.910f,151.000f,173.435f,151.000f,183.325f,151.000f,-4.600f,
            151.000f,-14.490f,151.000f,5.290f,151.000f,15.180f,151.000f,25.075f,151.000f,163.545f,
            151.000f,34.965f,151.000f,153.655f,151.000f,44.855f,151.000f,143.760f,151.000f,54.745f,
            151.000f,133.870f,151.000f,64.635f,151.000f,123.980f,151.000f,74.525f,151.000f,114.090f,
            151.000f,84.415f,151.000f,104.200f,151.000f,94.310f,161.000f,181.175f,161.000f,171.260f,
            161.000f,-7.170f,161.000f,-17.085f,161.000f,2.740f,161.000f,161.350f,161.000f,12.655f,
            161.000f,151.435f,161.000f,22.565f,161.000f,141.525f,161.000f,32.480f,161.000f,131.610f,
            161.000f,42.395f,161.000f,121.695f,161.000f,52.305f,161.000f,111.785f,161.000f,62.220f,
            161.000f,91.960f,151.000f,84.420f,161.000f,82.045f,161.000f,101.870f,161.000f,72.130f,
            171.000f,173.345f,171.000f,163.720f,171.000f,-9.485f,171.000f,-19.110f,171.000f,0.135f,
            171.000f,9.760f,171.000f,154.100f,171.000f,19.380f,171.000f,144.475f,171.000f,29.005f,
            171.000f,134.855f,171.000f,38.625f,171.000f,125.230f,171.000f,48.250f,171.000f,115.610f,
            171.000f,57.870f,171.000f,105.985f,171.000f,67.495f,171.000f,96.365f,171.000f,77.120f,
            171.000f,86.740f,181.000f,-11.485f,181.000f,162.145f,181.000f,152.500f,181.000f,-21.130f,
            181.000f,-1.840f,181.000f,7.810f,181.000f,142.855f,181.000f,17.455f,181.000f,133.205f,
            181.000f,27.100f,181.000f,123.560f,181.000f,36.745f,181.000f,113.915f,181.000f,46.390f,
            181.000f,104.270f,181.000f,56.040f,181.000f,94.625f,181.000f,65.685f,181.000f,84.975f,
            181.000f,75.330f,171.000f,77.115f,191.000f,-13.640f,191.000f,147.905f,191.000f,138.400f,
            191.000f,-23.145f,191.000f,-4.140f,191.000f,5.365f,191.000f,128.900f,191.000f,14.865f,
            191.000f,119.395f,191.000f,24.370f,191.000f,109.895f,191.000f,33.870f,191.000f,100.390f,
            191.000f,43.375f,191.000f,90.890f,191.000f,52.875f,191.000f,81.385f,191.000f,62.380f,
            191.000f,71.885f,201.000f,-15.575f,201.000f,128.225f,201.000f,118.640f,201.000f,-25.160f,
            201.000f,-5.985f,201.000f,3.600f,201.000f,109.050f,201.000f,13.185f,201.000f,99.465f,
            201.000f,22.775f,201.000f,89.880f,201.000f,32.360f,201.000f,80.290f,201.000f,41.945f,
            201.000f,70.705f,201.000f,51.535f,201.000f,61.120f,211.000f,99.215f,211.000f,89.660f,
            211.000f,-15.475f,211.000f,-25.030f,211.000f,-5.915f,211.000f,80.100f,211.000f,3.640f,
            211.000f,70.545f,211.000f,22.755f,211.000f,60.985f,211.000f,13.200f,211.000f,32.315f,
            211.000f,51.430f,211.000f,41.870f,221.000f,39.255f,221.000f,47.460f,221.000f,55.665f,
            221.000f,22.840f,221.000f,31.045f,164.715f,282.145f,160.515f,273.145f,157.415f,262.845f,
            157.715f,253.445f,160.515f,242.445f,165.115f,233.945f,171.315f,225.145f,189.015f,204.445f,
            207.015f,181.145f,219.815f,164.245f,226.715f,153.845f,241.415f,121.745f,246.615f,107.645f,
            249.615f,95.245f,254.915f,67.445f,256.315f,51.645f,256.915f,36.545f,256.115f,18.745f,
            254.415f,0.045f,249.415f,-28.055f,248.915f,-38.755f,299.015f,-47.455f,310.715f,-48.555f,
            315.710f,-30.825f,314.740f,-30.500f,313.135f,-29.755f,312.075f,-29.060f,310.750f,-27.880f,
            309.930f,-26.910f,309.030f,-25.445f,308.535f,-24.305f,308.085f,-22.650f,307.940f,-21.780f,
            307.870f,-19.660f,309.065f,-9.070f,309.865f,1.830f,310.170f,16.190f,310.140f,31.590f,
            307.465f,62.515f,307.515f,63.650f,307.860f,64.735f,308.470f,65.690f,309.305f,66.455f,
            310.315f,66.980f,311.425f,67.225f,312.560f,67.175f,313.640f,66.835f,314.600f,66.220f,
            315.365f,65.385f,315.890f,64.375f,316.115f,63.355f,323.015f,63.845f,346.910f,67.700f,
            346.850f,68.745f,347.085f,69.860f,361.915f,112.155f,362.430f,113.170f,363.185f,114.015f,
            364.135f,114.635f,365.215f,114.990f,366.395f,115.045f,366.515f,116.445f,364.815f,124.145f,
            363.215f,128.345f,358.915f,133.345f,350.115f,162.345f,346.315f,171.945f,332.115f,202.745f,
            307.415f,251.045f,288.915f,277.945f,265.315f,305.145f,233.915f,338.445f,223.315f,328.345f,
            221.315f,329.945f,203.915f,306.745f,185.915f,285.945f,178.515f,292.045f,174.715f,287.745f,
            171.815f,289.545f,698.715f,-10.655f,703.615f,9.345f,370.170f,109.495f,356.065f,69.175f,
            363.915f,70.445f,692.115f,-30.455f,443.665f,1900.125f,410.465f,1796.025f,556.965f,1749.425f,
            611.265f,1921.825f,471.465f,1965.625f,449.965f,1898.125f,611.220f,1921.750f,595.120f,1870.250f,
            616.220f,1863.750f,613.820f,1856.050f,679.920f,1835.550f,698.320f,1894.850f,388.645f,1975.685f,
            381.045f,1958.585f,403.945f,1950.985f,399.145f,1937.585f,410.145f,1933.385f,403.245f,1911.285f,
            431.345f,1903.485f,440.045f,1928.385f,457.845f,1922.785f,471.445f,1965.685f,462.345f,1966.385f,
            455.345f,1947.485f,443.145f,1951.485f,445.645f,1959.985f,736.900f,1737.565f,686.800f,1712.765f,
            726.100f,1639.465f,776.600f,1661.965f,772.700f,1670.265f,787.600f,1676.665f,807.300f,1637.965f,
            852.300f,1657.965f,851.200f,1661.665f,853.200f,1663.365f,816.600f,1744.765f,812.500f,1750.165f,
            766.300f,1728.565f,758.300f,1741.265f,740.700f,1731.965f,149.955f,-70.435f,154.860f,-61.800f,
            151.065f,-59.620f,147.680f,-56.985f,147.300f,-57.490f,142.560f,-65.960f,146.365f,-68.020f,
            133.025f,-60.710f,132.755f,-61.375f,136.765f,-62.820f,140.635f,-64.915f,145.900f,-55.595f,
            142.465f,-52.920f,138.775f,-50.575f,-125.790f,-142.795f,-116.085f,-148.510f,-111.290f,-141.245f,
            -121.200f,-135.455f,-115.550f,-126.415f,-120.140f,-133.755f,-110.190f,-139.580f,-105.405f,-132.330f,
            116.580f,-5.130f,110.475f,-1.775f,105.190f,3.190f,106.145f,1.795f,109.645f,-1.905f,
            115.845f,-6.305f,121.845f,-9.205f,129.710f,-10.790f,137.575f,-12.375f,145.435f,-13.960f,
            153.300f,-15.545f,161.165f,-17.130f,152.535f,-14.890f,143.900f,-12.650f,135.270f,-10.415f,
            126.635f,-8.175f,121.610f,-6.650f,111.000f,-2.065f,111.000f,-2.865f,121.000f,-6.465f,
            121.000f,-8.795f,131.000f,-9.305f,131.000f,-11.050f,141.000f,-11.900f,141.000f,-13.065f,
            151.000f,-14.490f,151.000f,-15.080f,161.000f,-17.085f,161.000f,-17.095f,213.220f,-22.705f,
            211.215f,-24.940f,207.470f,-26.465f,212.145f,-27.405f,211.000f,-25.030f,211.000f,-27.175f,
            222.745f,38.395f,221.865f,47.120f,222.090f,40.805f,222.310f,34.490f,314.740f,-30.500f,
            315.710f,-30.825f,315.815f,-30.455f,314.115f,-29.455f,317.015f,0.045f,316.515f,26.145f,
            314.515f,63.245f,316.115f,63.355f,315.890f,64.375f,315.365f,65.385f,314.600f,66.220f,
            313.640f,66.835f,312.560f,67.175f,311.425f,67.225f,310.315f,66.980f,309.305f,66.455f,
            308.470f,65.690f,307.860f,64.735f,307.515f,63.650f,307.465f,62.515f,310.140f,31.590f,
            310.170f,16.190f,309.865f,1.830f,309.065f,-9.070f,307.870f,-19.660f,307.850f,-20.425f,
            307.940f,-21.780f,308.085f,-22.650f,308.535f,-24.305f,309.030f,-25.445f,309.930f,-26.910f,
            310.750f,-27.880f,312.075f,-29.060f,313.135f,-29.755f,364.135f,114.635f,363.185f,114.015f,
            362.430f,113.170f,361.915f,112.155f,347.085f,69.860f,346.850f,68.745f,346.910f,67.700f,
            356.065f,69.175f,370.170f,109.495f,366.015f,110.745f,366.395f,115.045f,365.215f,114.990f,
            -176.835f,266.600f,-174.355f,261.455f,-161.735f,265.080f,-150.440f,268.535f,-149.515f,278.090f,
            -142.920f,275.530f,-92.330f,300.550f,-98.815f,309.045f,-96.990f,312.760f,-95.900f,316.540f,
            -96.575f,321.230f,-98.660f,325.225f,-109.870f,332.660f,-111.630f,329.125f,-121.605f,336.185f,
            -111.715f,354.425f,-111.110f,359.525f,-111.645f,365.040f,-114.110f,369.335f,-120.345f,374.740f,
            -129.960f,359.715f,-133.490f,361.685f,-138.955f,345.370f,-143.815f,336.600f,-156.030f,339.190f,
            -156.460f,336.665f,-163.155f,337.330f,-170.700f,336.620f,-178.940f,333.450f,-184.350f,329.995f,
            -187.215f,331.415f,-193.725f,323.375f,-198.565f,316.385f,-203.740f,307.300f,-226.095f,320.510f,
            -241.525f,330.670f,-256.415f,339.245f,-257.305f,343.805f,-282.750f,337.575f,-280.535f,326.100f,
            -260.010f,331.150f,-259.915f,326.890f,-259.300f,323.110f,-257.290f,318.285f,-271.830f,315.380f,
            -269.225f,301.460f,-247.725f,307.000f,-243.100f,303.805f,-236.375f,266.325f,581.965f,1555.495f,
            576.205f,1508.925f,590.910f,1507.105f,596.675f,1553.685f,588.720f,1751.010f,606.370f,1748.955f,
            615.275f,1825.235f,597.635f,1827.300f,624.645f,1616.610f,625.320f,1623.635f,600.895f,1628.640f,
            606.640f,1605.600f,626.000f,1604.355f,622.085f,1561.680f,613.625f,1560.390f,614.920f,1540.620f,
            619.190f,1539.975f,616.805f,1521.650f,723.010f,1509.125f,715.335f,1533.590f,707.765f,1550.660f,
            703.250f,1560.020f,699.740f,1557.865f,693.490f,1561.280f,697.310f,1570.450f,681.090f,1571.185f,
            680.695f,1577.325f,686.025f,1581.325f,684.330f,1585.050f,681.915f,1588.775f,677.100f,1592.990f,
            671.050f,1596.370f,666.875f,1597.750f,658.170f,1590.410f,655.350f,1594.915f,650.375f,1599.775f,
            645.405f,1601.410f,641.825f,1600.675f,630.900f,1615.865f,931.270f,430.715f,878.990f,415.735f,
            884.935f,396.290f,903.105f,400.725f,923.375f,407.265f,941.535f,351.545f,956.310f,352.655f,
            903.105f,400.725f,884.935f,396.290f,888.505f,386.945f,894.370f,377.620f,903.750f,367.455f,
            912.810f,360.560f,922.085f,354.810f,933.020f,352.090f,941.535f,351.545f,934.560f,372.960f,
            927.555f,373.395f,920.545f,376.695f,913.525f,382.680f,905.685f,393.210f,-342.360f,-535.405f,
            -96.630f,-471.055f,-164.685f,-197.125f,-415.330f,-257.950f,446.020f,-376.350f,439.315f,-386.660f,
            429.940f,-397.545f,357.315f,-461.560f,373.070f,-480.665f,375.715f,-483.385f,379.585f,-484.730f,
            383.450f,-484.490f,388.000f,-481.930f,625.115f,-275.365f,572.885f,-215.305f,551.310f,-226.815f,
            473.590f,-294.900f,467.220f,-302.740f,462.855f,-311.335f,460.230f,-319.050f,459.440f,-324.765f,
            458.910f,-335.095f,458.150f,-341.590f,455.825f,-351.500f,451.660f,-364.975f,213.685f,-384.000f,
            147.025f,-121.345f,118.900f,-102.910f,-79.455f,-149.835f,-95.785f,-177.525f,-26.695f,-448.615f,
            622.945f,-122.825f,626.330f,-111.150f,725.510f,-138.970f,767.285f,-150.400f,791.335f,-130.900f,
            838.850f,-88.755f,724.800f,39.430f,644.165f,131.145f,631.670f,147.065f,451.775f,205.490f,
            394.020f,308.700f,396.040f,328.315f,496.735f,414.935f,569.030f,479.485f,525.985f,528.185f,
            510.910f,545.365f,507.505f,547.480f,503.830f,548.000f,499.425f,547.080f,429.690f,485.010f,
            344.290f,410.800f,307.805f,379.365f,302.605f,373.395f,299.200f,367.065f,296.505f,359.480f,
            294.900f,351.890f,306.960f,287.415f,313.810f,269.725f,322.685f,244.595f,349.150f,191.390f,
            386.510f,124.025f,546.050f,76.235f,706.465f,16.055f,690.390f,-50.960f,515.680f,-4.870f,
            353.595f,46.280f,328.315f,-30.880f,302.940f,-110.730f,299.850f,-117.535f,296.160f,-122.105f,
            290.145f,-126.330f,230.165f,-143.310f,281.315f,-365.755f,296.180f,-362.050f,299.150f,-373.880f,
            344.560f,-362.020f,367.750f,-335.800f,369.310f,-330.180f,366.675f,-299.735f,367.060f,-274.930f,
            369.310f,-253.345f,373.120f,-232.475f,380.295f,-204.630f,420.510f,-60.890f,1033.530f,1276.295f,
            1038.935f,1273.405f,1045.620f,1272.270f,1052.140f,1271.670f,1058.935f,1272.440f,1218.030f,1320.375f,
            935.600f,2214.915f,840.920f,2263.075f,620.980f,2209.790f,613.720f,2208.620f,606.870f,2209.490f,
            601.030f,2211.725f,596.020f,2215.180f,442.600f,2373.625f,437.665f,2369.155f,382.375f,2427.985f,
            -946.450f,1280.255f,-850.760f,1159.920f,-569.595f,1396.130f,-500.560f,1443.735f,-158.340f,1735.600f,
            7.790f,1876.550f,51.990f,1897.555f,98.960f,1913.945f,168.890f,1956.865f,194.715f,1973.190f,
            231.625f,1987.665f,317.445f,2008.305f,362.560f,2014.340f,423.600f,2020.170f,448.965f,2024.470f,
            476.880f,2031.745f,506.075f,2059.875f,310.085f,2277.150f,344.090f,2306.685f,531.610f,2108.825f,
            547.270f,2107.210f,573.965f,2079.990f,575.120f,2074.500f,891.525f,2150.880f,903.260f,2106.855f,
            883.000f,2101.765f,878.060f,2103.365f,603.205f,2036.035f,616.700f,1974.000f,674.095f,1938.275f,
            703.975f,1915.465f,726.955f,1894.260f,756.665f,1864.340f,784.620f,1833.025f,808.445f,1802.280f,
            830.340f,1770.480f,845.005f,1748.050f,858.610f,1725.270f,883.195f,1679.525f,898.065f,1653.170f,
            919.720f,1604.710f,1025.410f,1286.090f,1028.750f,1280.020f,-208.600f,97.560f,-213.335f,96.820f,
            -222.195f,94.440f,-231.055f,92.065f,-239.920f,89.685f,-248.780f,87.305f,-257.640f,84.925f,
            -266.500f,82.550f,-275.365f,80.170f,-284.225f,77.790f,-293.085f,75.410f,-301.945f,73.035f,
            -310.805f,70.655f,-319.670f,68.275f,-328.530f,65.900f,-337.390f,63.520f,-346.250f,61.140f,
            -355.115f,58.760f,-363.975f,56.385f,-372.835f,54.005f,-372.575f,53.035f,-380.915f,50.740f,
            -389.255f,48.440f,-397.595f,46.145f,-405.935f,43.845f,-414.275f,41.550f,-412.305f,34.415f,
            -410.340f,27.280f,-402.020f,29.575f,-393.700f,31.865f,-385.380f,34.160f,-377.060f,36.450f,
            -368.740f,38.745f,-368.480f,37.775f,-359.665f,40.140f,-350.855f,42.505f,-342.040f,44.875f,
            -333.230f,47.240f,-324.415f,49.605f,-315.600f,51.970f,-306.790f,54.335f,-297.975f,56.700f,
            -289.165f,59.070f,-280.350f,61.435f,-271.535f,63.800f,-262.725f,66.165f,-253.910f,68.530f,
            -245.095f,70.895f,-236.285f,73.265f,-227.470f,75.630f,-218.660f,77.995f,-209.845f,80.360f,
            -207.205f,80.775f,-205.420f,80.790f,-202.615f,80.210f,-198.115f,78.590f,-193.615f,76.970f,
            -187.640f,75.530f,-182.680f,74.915f,-181.440f,73.965f,-176.755f,71.350f,-171.280f,69.405f,
            -166.025f,68.035f,-160.775f,66.670f,-155.360f,65.950f,-150.250f,66.320f,-145.905f,67.245f,
            -138.240f,69.270f,-130.575f,71.300f,-122.915f,73.325f,-115.250f,75.350f,-114.830f,73.780f,
            -105.695f,76.175f,-96.560f,78.575f,-87.425f,80.975f,-78.290f,83.370f,-69.155f,85.770f,
            -60.020f,88.165f,-50.885f,90.565f,-41.750f,92.960f,-32.615f,95.360f,-23.480f,97.755f,
            -14.345f,100.155f,-5.210f,102.550f,3.925f,104.950f,13.060f,107.345f,22.195f,109.745f,
            31.330f,112.140f,40.465f,114.540f,49.600f,116.935f,49.105f,118.790f,56.345f,120.700f,
            63.580f,122.615f,70.820f,124.525f,76.905f,126.760f,82.810f,129.880f,88.805f,134.230f,
            93.775f,139.045f,98.135f,144.665f,102.370f,151.620f,106.600f,158.575f,107.305f,159.135f,
            107.100f,159.395f,108.075f,161.000f,112.320f,165.575f,117.235f,172.515f,120.440f,180.405f,
            121.200f,189.215f,120.340f,196.690f,118.710f,204.535f,116.655f,212.010f,114.595f,219.485f,
            112.540f,226.955f,110.480f,234.430f,107.800f,242.910f,105.120f,251.390f,102.440f,259.870f,
            99.760f,268.350f,97.075f,276.835f,94.395f,285.315f,91.715f,293.795f,89.035f,302.275f,
            81.790f,299.980f,74.545f,297.690f,77.215f,289.245f,79.885f,280.800f,82.555f,272.350f,
            85.225f,263.905f,87.895f,255.460f,90.565f,247.015f,93.235f,238.565f,95.905f,230.120f,
            97.910f,222.835f,99.920f,215.545f,101.925f,208.260f,103.930f,200.970f,105.320f,194.275f,
            105.925f,189.000f,105.490f,184.000f,103.810f,179.860f,100.490f,175.175f,97.310f,171.740f,
            96.865f,172.295f,89.975f,166.830f,83.085f,161.365f,78.765f,158.685f,75.305f,157.005f,
            70.440f,155.540f,61.525f,153.200f,52.605f,150.860f,43.690f,148.520f,34.775f,146.180f,
            25.855f,143.840f,16.940f,141.500f,8.025f,139.160f,-0.895f,136.820f,-9.810f,134.480f,
            -18.725f,132.140f,-27.645f,129.800f,-36.560f,127.460f,-45.475f,125.120f,-54.395f,122.785f,
            -63.310f,120.445f,-72.225f,118.105f,-81.145f,115.765f,-90.060f,113.425f,-98.975f,111.085f,
            -107.895f,108.745f,-116.810f,106.405f,-125.725f,104.065f,-134.645f,101.725f,-143.560f,99.385f,
            -152.475f,97.045f,-161.395f,94.705f,-170.310f,92.365f,-175.420f,91.615f,-180.515f,91.580f,
            -184.635f,92.085f,-188.720f,93.070f,-193.425f,94.755f,-198.130f,96.435f,-203.775f,97.610f,
            -403.530f,37.000f,-413.020f,37.000f,-384.555f,37.000f,-375.065f,37.000f,-394.040f,37.000f,
            -383.600f,50.000f,-374.935f,50.000f,-331.610f,50.000f,-322.945f,50.000f,-366.270f,50.000f,
            -357.605f,50.000f,-340.275f,50.000f,-348.940f,50.000f,-339.325f,63.000f,-330.065f,63.000f,
            -283.775f,63.000f,-274.515f,63.000f,-320.810f,63.000f,-293.030f,63.000f,-311.550f,63.000f,
            -302.290f,63.000f,-290.890f,76.000f,-281.635f,76.000f,-235.345f,76.000f,-226.090f,76.000f,
            -263.120f,76.000f,-272.375f,76.000f,-244.605f,76.000f,-253.860f,76.000f,-152.600f,76.000f,
            -161.845f,76.000f,-171.095f,76.000f,-180.340f,76.000f,-189.590f,76.000f,-106.360f,76.000f,
            -115.610f,76.000f,-143.350f,76.000f,-124.855f,76.000f,-134.105f,76.000f,-232.700f,89.000f,
            -222.930f,89.000f,-242.470f,89.000f,-66.610f,89.000f,-56.840f,89.000f,-115.460f,89.000f,
            -193.620f,89.000f,-125.230f,89.000f,-213.160f,89.000f,-76.380f,89.000f,-203.390f,89.000f,
            -144.770f,89.000f,-154.540f,89.000f,-86.150f,89.000f,-183.850f,89.000f,-95.920f,89.000f,
            -135.000f,89.000f,-174.080f,89.000f,-105.690f,89.000f,-164.310f,89.000f,-133.595f,102.000f,
            -123.880f,102.000f,-17.025f,102.000f,-7.310f,102.000f,-46.165f,102.000f,-55.880f,102.000f,
            -65.595f,102.000f,-114.165f,102.000f,-75.310f,102.000f,-26.740f,102.000f,-85.025f,102.000f,
            -104.450f,102.000f,-36.455f,102.000f,-94.740f,102.000f,-35.490f,115.000f,-25.775f,115.000f,
            -16.065f,115.000f,-74.345f,115.000f,-64.630f,115.000f,-84.060f,115.000f,32.505f,115.000f,
            42.220f,115.000f,-6.350f,115.000f,-54.920f,115.000f,22.790f,115.000f,3.365f,115.000f,
            -45.205f,115.000f,13.080f,115.000f,60.290f,128.000f,50.810f,128.000f,31.850f,128.000f,
            -34.505f,128.000f,-25.025f,128.000f,69.770f,128.000f,79.250f,128.000f,41.330f,128.000f,
            -15.545f,128.000f,-6.065f,128.000f,22.370f,128.000f,3.415f,128.000f,12.895f,128.000f,
            77.455f,141.000f,15.035f,141.000f,22.375f,128.000f,23.950f,141.000f,86.375f,141.000f,
            95.290f,141.000f,32.870f,141.000f,68.540f,141.000f,41.785f,141.000f,59.620f,141.000f,
            50.705f,141.000f,94.010f,154.000f,64.575f,154.000f,74.385f,154.000f,103.820f,154.000f,
            84.200f,154.000f,97.905f,167.000f,90.190f,167.000f,105.615f,167.000f,113.330f,167.000f,
            112.070f,180.000f,103.865f,180.000f,120.275f,180.000f,105.465f,193.000f,113.115f,193.000f,
            120.765f,193.000f,102.545f,206.000f,110.425f,206.000f,118.305f,206.000f,98.965f,219.000f,
            106.850f,219.000f,114.730f,219.000f,95.310f,232.000f,103.230f,232.000f,111.150f,232.000f,
            91.200f,245.000f,99.170f,245.000f,107.140f,245.000f,87.090f,258.000f,95.060f,258.000f,
            103.030f,258.000f,82.980f,271.000f,90.950f,271.000f,98.920f,271.000f,86.845f,284.000f,
            78.875f,284.000f,94.810f,284.000f,74.765f,297.000f,82.735f,297.000f,90.700f,297.000f,
            84.800f,14.000f,79.615f,20.165f,84.635f,4.795f,85.400f,5.300f,
        };
        static readonly int[] Partitions={
            0,0,0,1,0,87,1,31,1,2,87,105,
            1,39,2,3,105,114,1,44,3,4,114,150,
            2,58,4,5,150,180,2,70,5,6,180,186,
            2,74,6,7,186,192,3,78,7,8,192,1743,
            4,392,8,9,1743,1974,4,471,9,10,1974,1986,
            5,477,10,11,1986,1998,6,483,11,12,1998,2010,
            7,489,12,13,2010,2046,8,503,13,14,2046,2085,
            9,518,14,15,2085,2100,9,525,15,16,2100,2115,
            10,532,16,17,2115,2121,10,536,17,18,2121,2127,
            11,540,18,19,2127,2205,11,569,19,20,2205,2217,
            11,575,20,21,2217,2223,12,579,21,22,2223,2319,
            12,613,22,23,2319,2349,13,625,23,24,2349,2490,
            14,674,24,25,2490,2496,15,678,25,26,2496,2502,
            16,682,26,27,2502,2589,17,713,27,28,2589,2604,
            18,720,28,29,2604,2640,19,734,29,30,2640,2646,
            19,738,30,31,2646,2703,19,759,31,32,2703,2715,
            19,765,32,33,2715,2871,19,819,33,34,2871,3042,
            20,878,34,35,3042,4344,21,1210,35,36,4344,4350,
        };
        static readonly int[] Ends={
            31,39,44,58,70,74,78,151,471,477,483,489,503,518,525,
            532,536,540,557,573,579,613,625,674,678,682,713,720,734,738,
            759,765,819,878,1060,1214,
        };
        static readonly int[] Index={
            30,29,28,28,27,26,22,24,23,21,20,19,18,17,16,18,15,14,
            18,12,11,8,11,10,10,9,8,4,7,6,6,5,4,1,3,2,
            1,0,30,25,28,26,24,22,25,21,19,18,15,18,16,12,18,13,
            30,7,4,3,1,4,22,28,25,22,21,18,13,18,14,30,4,1,
            28,8,30,8,22,18,11,8,18,7,30,8,28,22,8,35,38,37,
            37,36,35,32,34,33,34,32,31,38,35,31,34,31,35,39,43,42,
            39,41,40,41,39,42,48,56,50,52,55,54,54,53,52,52,51,50,
            50,49,48,45,47,46,57,45,44,50,55,52,57,48,45,47,45,48,
            55,50,56,56,48,57,67,69,68,67,66,65,61,64,63,63,62,61,
            61,60,59,69,67,58,59,64,61,64,59,65,58,67,59,65,59,67,
            70,73,72,72,71,70,75,77,76,77,75,74,151,82,81,151,80,152,
            153,154,83,80,151,81,82,153,83,82,151,153,155,78,150,150,156,155,
            157,158,87,159,153,160,151,160,153,161,152,79,78,155,79,86,157,87,
            153,159,154,152,161,151,79,155,161,157,86,162,154,159,84,160,151,161,
            85,162,86,163,84,159,162,85,163,84,163,85,89,164,90,165,158,157,
            166,156,149,148,167,166,168,169,92,88,170,89,165,88,158,156,171,155,
            149,148,166,91,168,92,172,157,173,155,174,161,156,166,171,90,168,91,
            88,165,170,161,175,160,155,171,174,168,90,164,176,173,163,160,177,159,
            161,174,175,164,89,170,178,163,159,160,175,177,157,172,165,178,159,177,
            173,176,172,163,178,176,179,93,169,180,169,168,181,167,147,147,182,181,
            179,183,95,93,179,94,167,181,166,166,181,184,94,179,95,185,168,164,
            184,171,166,171,184,186,169,180,179,187,164,170,186,174,171,174,186,188,
            168,185,180,189,170,165,188,175,174,175,188,190,164,187,185,191,165,172,
            190,177,175,177,190,192,170,189,187,193,172,176,192,178,177,178,192,194,
            165,191,189,194,176,178,176,194,193,172,193,191,195,183,179,181,182,146,
            196,145,197,195,198,96,185,199,180,200,181,146,145,196,146,183,195,96,
            187,201,185,202,181,200,146,196,200,195,179,203,189,204,187,205,184,202,
            181,202,184,180,203,179,191,206,189,184,205,186,207,186,205,203,180,199,
            193,208,191,186,207,188,209,188,207,199,185,201,194,210,193,188,209,190,
            211,190,209,201,187,204,212,192,211,190,211,192,204,189,206,192,212,194,
            206,191,208,210,194,212,208,193,210,97,198,195,213,197,144,213,143,214,
            215,216,98,215,97,195,213,196,197,143,213,144,97,215,98,217,195,203,
            218,200,196,196,213,218,195,217,215,219,203,199,220,202,200,200,218,220,
            203,219,217,221,199,201,222,205,202,202,220,222,199,221,219,223,201,204,
            224,207,205,205,222,224,201,223,221,225,204,206,226,209,207,207,224,226,
            204,225,223,227,206,208,228,211,209,209,226,228,206,227,225,229,208,210,
            230,212,211,211,228,230,208,229,227,231,210,212,212,230,231,210,231,229,
            99,216,215,232,214,142,142,233,232,234,235,99,236,215,217,214,232,213,
            213,232,237,215,234,99,238,217,219,213,237,218,218,237,239,234,215,236,
            240,219,221,218,239,220,220,239,241,236,217,238,242,221,223,220,241,222,
            222,241,243,238,219,240,244,223,225,222,243,224,224,243,245,240,221,242,
            246,225,227,224,245,226,226,245,247,242,223,244,248,227,229,226,247,228,
            228,247,249,244,225,246,250,229,231,228,249,230,230,249,251,246,227,248,
            230,251,231,231,251,250,248,229,250,100,235,234,252,233,141,252,140,253,
            254,255,100,256,236,257,233,252,232,140,252,141,234,254,100,257,238,258,
            232,259,237,232,252,259,254,234,256,258,240,260,261,237,259,237,261,239,
            236,256,234,260,242,262,263,239,261,239,263,241,238,257,236,262,244,264,
            265,241,263,241,265,243,240,258,238,264,246,266,267,243,265,243,267,245,
            242,260,240,266,248,268,269,245,267,245,269,247,244,262,242,268,250,270,
            271,247,269,247,271,249,246,264,244,249,272,251,272,249,271,248,266,246,
            270,251,272,250,268,248,251,270,250,101,255,254,273,253,139,252,273,274,
            275,276,101,277,254,256,273,252,253,259,278,261,254,275,101,279,256,257,
            252,274,259,261,280,263,275,254,277,281,257,258,278,259,274,263,282,265,
            277,256,279,283,258,260,280,261,278,265,284,267,279,257,281,285,260,262,
            282,263,280,267,286,269,281,258,283,287,262,264,284,265,282,269,288,271,
            283,260,285,289,264,266,286,267,284,272,290,291,285,262,287,291,292,268,
            288,269,286,292,291,290,287,264,289,271,293,272,293,271,288,268,294,266,
            289,266,294,290,272,293,294,268,292,275,102,276,274,273,138,274,295,296,
            297,298,103,297,102,275,137,274,138,295,274,137,102,297,103,299,277,300,
            274,296,278,278,296,301,297,275,299,300,279,302,278,301,280,280,301,303,
            277,299,275,302,281,304,280,303,282,282,303,305,279,300,277,304,283,306,
            282,305,284,284,305,307,281,302,279,306,285,308,284,307,286,286,307,309,
            283,304,281,308,287,310,286,309,288,288,309,311,285,306,283,310,289,312,
            288,311,293,293,311,313,287,308,285,312,294,314,293,313,290,290,313,315,
            289,310,287,314,292,315,290,315,292,294,312,289,292,314,294,316,298,297,
            296,295,136,301,317,318,316,319,104,320,297,299,135,296,136,317,301,135,
            298,316,104,321,299,300,135,301,296,303,318,322,297,320,316,323,300,302,
            318,303,301,305,322,324,299,321,320,325,302,304,322,305,303,307,324,326,
            300,323,321,327,304,306,324,307,305,309,326,328,302,325,323,329,306,308,
            326,309,307,311,328,330,304,327,325,331,308,310,328,311,309,313,330,332,
            306,329,327,333,310,312,330,313,311,315,332,334,308,331,329,335,312,336,
            332,315,313,336,334,335,310,333,331,334,336,315,312,335,333,337,319,316,
            318,317,134,322,338,339,337,340,105,341,316,320,133,318,134,338,322,133,
            319,337,105,342,320,321,318,133,322,324,339,343,337,316,341,344,321,323,
            339,324,322,326,343,345,341,320,342,346,323,325,343,326,324,328,345,347,
            342,321,344,348,325,327,345,328,326,330,347,349,344,323,346,350,327,329,
            347,330,328,332,349,351,346,325,348,352,329,331,349,332,330,334,351,353,
            348,327,350,354,331,333,351,334,332,335,353,355,350,329,352,355,333,335,
            353,335,334,352,331,354,354,333,355,356,340,337,339,338,132,357,343,130,
            345,357,358,356,359,106,360,337,341,131,339,132,130,343,131,340,356,106,
            361,341,342,339,131,343,347,358,362,337,360,356,363,342,344,357,345,343,
            349,362,364,341,361,360,365,344,346,358,347,345,351,364,366,342,363,361,
            367,346,348,362,349,347,353,366,368,344,365,363,369,348,350,364,351,349,
            355,368,370,346,367,365,371,350,352,366,353,351,354,370,372,348,369,367,
            372,352,354,368,355,353,352,372,371,350,371,369,370,354,355,107,359,356,
            358,357,129,373,364,127,366,373,374,375,376,107,375,356,360,128,358,129,
            362,127,364,356,375,107,377,360,361,358,128,362,368,374,378,360,377,375,
            379,361,363,127,362,128,370,378,380,361,379,377,381,363,365,373,366,364,
            372,380,382,363,383,379,384,365,367,374,368,366,371,382,385,363,381,383,
            386,367,369,378,370,368,369,385,386,365,384,381,385,369,371,380,372,370,
            367,386,384,382,371,372,111,377,112,375,111,110,376,109,108,109,376,375,
            374,373,126,380,122,382,382,122,121,387,386,388,114,383,115,379,112,377,
            109,375,110,125,374,126,385,388,386,386,387,384,381,115,383,112,379,113,
            111,375,377,374,125,378,388,385,389,115,381,390,113,379,114,124,378,125,
            382,389,385,383,114,379,123,378,124,390,381,391,378,123,380,384,391,381,
            122,380,123,391,384,387,389,382,121,388,119,118,391,117,116,116,390,391,
            388,389,120,387,117,391,117,387,118,119,388,120,388,118,387,392,470,469,
            469,468,467,466,465,464,464,463,462,400,461,460,403,458,457,404,457,456,
            448,455,454,451,453,452,445,444,443,443,442,441,409,429,428,410,427,426,
            416,415,414,411,413,412,425,411,410,396,467,397,467,396,395,467,394,393,
            467,392,469,462,466,464,467,462,461,402,459,458,450,453,451,446,445,443,
            443,441,440,410,426,425,417,416,414,427,410,409,397,467,398,392,467,393,
            462,467,466,453,450,454,438,446,443,443,440,439,409,428,427,418,417,414,
            411,425,424,467,399,398,394,467,395,401,460,459,446,438,447,443,439,438,
            413,418,414,429,409,408,461,400,399,399,467,461,437,447,438,418,413,419,
            430,408,407,460,401,400,436,447,437,419,413,420,430,407,406,459,402,401,
            404,436,435,420,413,421,433,406,405,449,454,450,404,456,436,421,413,422,
            435,405,404,448,454,449,405,435,434,413,423,422,457,404,403,455,448,456,
            436,456,447,413,424,423,458,403,402,411,424,413,447,456,448,408,430,429,
            405,434,433,406,431,430,406,433,432,406,432,431,471,476,475,475,474,473,
            475,472,471,472,475,473,482,481,480,482,479,478,478,477,482,479,482,480,
            485,488,487,487,486,485,485,484,483,488,485,483,491,502,501,500,499,498,
            500,497,496,493,495,494,493,492,491,491,490,489,497,500,498,495,493,496,
            502,491,489,501,500,496,501,493,491,493,501,496,517,516,515,515,514,513,
            508,512,511,511,510,509,507,506,505,517,504,503,512,508,513,511,509,508,
            517,505,504,513,508,515,505,517,507,507,515,508,515,507,517,524,523,522,
            522,521,520,524,519,518,520,524,522,519,524,520,525,531,530,527,529,528,
            527,526,525,529,527,530,530,527,525,533,535,534,535,533,532,536,539,538,
            538,537,536,541,543,542,541,557,558,541,544,543,544,541,558,545,559,560,
            540,545,558,558,557,540,559,545,540,556,546,560,560,559,556,547,561,562,
            546,555,547,546,556,555,561,547,555,554,562,561,548,563,564,562,554,548,
            563,548,554,553,564,563,549,553,565,565,566,549,564,553,549,552,566,565,
            550,567,568,566,552,550,567,550,552,571,573,574,570,569,572,570,574,573,
            574,570,572,577,576,575,575,578,577,582,612,611,582,609,608,582,607,606,
            582,605,604,582,604,603,585,597,596,594,585,595,585,594,593,585,592,591,
            585,590,589,585,588,587,587,586,585,610,582,611,579,581,580,612,582,579,
            607,582,608,582,606,605,595,585,596,585,593,592,588,585,589,602,582,603,
            581,579,582,609,582,610,597,585,598,590,585,591,600,583,601,582,602,583,
            598,585,599,599,585,584,583,602,601,599,584,600,583,600,584,622,624,623,
            622,621,620,617,619,618,620,617,616,622,614,613,624,622,613,616,622,620,
            619,617,620,614,622,615,615,622,616,658,673,672,668,670,669,660,667,666,
            665,664,663,665,662,661,671,659,672,654,657,656,656,655,654,651,653,652,
            629,651,650,650,649,648,647,646,645,645,644,643,645,642,641,647,639,648,
            638,637,636,633,635,634,638,633,632,632,631,630,629,628,627,627,626,625,
            660,671,668,670,668,671,660,665,661,662,665,663,653,629,654,651,629,653,
            640,645,641,642,645,643,635,638,636,648,630,629,629,627,625,659,671,660,
            665,660,666,654,629,657,639,645,640,635,633,638,630,638,632,673,658,625,
            667,660,668,629,650,648,645,639,647,630,648,638,672,659,658,638,648,639,
            657,625,658,625,657,629,674,677,676,676,675,674,679,681,680,681,679,678,
            686,712,711,711,710,709,711,708,707,707,706,705,700,704,703,700,702,701,
            699,698,697,696,695,694,691,693,692,697,691,690,690,689,688,682,685,684,
            684,683,682,708,711,709,704,707,705,702,700,703,693,696,694,697,693,691,
            690,688,687,685,682,686,704,700,707,696,693,697,712,686,682,707,700,699,
            699,697,690,687,686,711,687,707,699,699,690,687,707,687,711,717,719,718,
            714,716,715,716,714,713,719,717,713,716,713,717,727,729,728,730,726,725,
            731,725,724,733,722,720,722,721,720,729,727,730,726,730,727,722,733,723,
            730,725,731,732,723,733,731,724,732,723,732,724,734,737,736,736,735,734,
            752,754,753,750,752,751,747,750,749,749,748,747,744,742,745,742,744,743,
            746,741,740,752,750,754,755,747,756,745,742,746,741,746,742,754,750,755,
            739,746,740,747,755,750,746,739,747,757,756,747,747,739,738,758,757,747,
            747,738,758,760,764,763,760,762,761,764,760,759,762,760,763,810,812,811,
            808,810,809,815,806,816,818,800,799,774,795,794,775,793,792,776,790,786,
            786,789,788,788,787,786,780,783,782,782,781,780,779,778,777,796,773,772,
            798,770,769,769,768,767,799,765,818,812,810,813,816,805,817,800,818,801,
            795,774,796,790,776,791,789,786,790,783,779,784,783,780,779,785,777,776,
            797,772,771,798,769,767,810,808,813,817,805,804,801,818,802,775,791,776,
            777,785,784,784,779,777,813,808,814,803,817,804,817,802,818,785,776,786,
            807,814,808,791,775,792,806,814,807,793,775,794,814,806,815,794,775,774,
            805,816,806,773,796,774,802,817,803,796,772,797,765,799,766,770,797,771,
            798,766,799,770,798,797,766,798,767,819,877,876,859,873,872,864,863,862,
            867,861,860,827,856,828,833,853,834,849,851,850,851,849,848,841,843,842,
            835,838,837,837,836,835,833,832,831,858,826,825,822,876,823,876,822,821,
            821,820,819,824,876,875,861,864,862,828,855,829,851,848,852,852,843,841,
            838,835,839,839,835,834,826,858,827,823,876,824,876,821,819,864,861,865,
            852,848,847,852,841,840,852,839,834,859,875,874,865,861,866,852,847,846,
            875,859,824,866,861,867,852,846,845,859,874,873,868,867,860,852,845,844,
            859,872,871,859,868,860,843,852,844,859,871,870,868,859,869,839,852,840,
            869,859,870,853,852,834,824,859,825,831,853,833,825,859,858,853,831,854,
            857,827,858,854,831,855,856,827,857,855,831,830,855,828,856,855,830,829,
            1060,906,904,906,905,904,904,1061,1060,1062,1063,909,906,1060,907,907,1060,1064,
            908,1062,909,1064,908,907,908,1064,1062,1065,1062,900,1063,1065,1066,1067,1068,916,
            1069,912,910,912,911,910,1065,1063,1062,902,1061,903,1064,900,1062,915,1067,916,
            1070,912,1069,901,1060,902,1061,902,1060,910,1066,1069,1067,915,1071,912,1070,913,
            1060,901,1064,900,1064,901,914,1071,915,1072,913,1070,1063,1066,910,1071,914,1072,
            913,1072,914,898,897,896,1067,1073,1074,1075,1076,921,1073,1067,1071,1074,1068,1067,
            1066,1065,899,1070,896,895,1071,894,1073,920,1075,921,1068,1077,917,898,1066,899,
            1068,1074,1077,1075,920,1078,1079,917,1077,1066,898,1069,894,1072,895,919,1078,920,
            894,1071,1072,896,1069,898,1080,918,1079,1078,919,1080,917,1079,918,1069,896,1070,
            918,1080,919,895,1072,1070,888,1078,889,1081,1078,888,1075,1081,1082,1083,1084,927,
            923,1085,924,1082,1076,1075,1074,1073,893,1076,1082,1086,1081,1075,1078,926,1083,927,
            1086,923,922,1086,922,1076,892,1074,893,923,1086,1085,1083,926,1087,1088,924,1085,
            1074,892,1077,1080,889,1078,925,1087,926,1087,925,1088,891,1077,892,889,1080,890,
            924,1088,925,1077,891,1079,1079,890,1080,890,1079,891,1089,942,1090,941,1090,942,
            1090,940,1091,937,1092,938,1092,937,936,1092,935,1093,1094,949,948,942,1089,943,
            1091,938,1092,935,1092,936,1095,1094,948,943,1089,944,938,1091,939,939,1091,940,
            947,1095,948,1096,944,1089,940,1090,941,1095,947,1097,944,1096,945,946,1097,947,
            1098,945,1096,1097,946,1098,945,1098,946,1084,1099,1100,1083,1101,1099,1102,1103,955,
            1095,1104,1094,1097,1104,1095,1105,1093,934,1099,1084,1083,1082,1081,887,1088,883,1087,
            1101,1087,883,954,1102,955,1104,1097,1106,1105,934,933,1100,928,1084,886,1082,887,
            928,1100,1107,1102,954,1108,1098,1106,1097,1105,932,1109,1101,1083,1087,1082,886,1086,
            883,1088,884,953,1108,954,1110,1089,1111,932,1105,933,1085,884,1088,885,1086,886,
            884,1085,885,1108,953,1112,1089,1110,1096,1093,1105,1113,928,1107,929,1086,885,1085,
            952,1112,953,1090,1111,1089,1093,1113,1092,929,1107,930,1112,952,1114,1115,1096,1110,
            1116,1092,1113,1109,930,1107,951,1114,952,1096,1115,1098,930,1109,931,1114,951,1117,
            1092,1116,1091,931,1109,932,950,1117,951,1118,1091,1116,1094,1117,950,1091,1118,1090,
            1117,1094,1104,1111,1090,1118,1106,1098,1115,1107,878,1109,1059,1109,878,1109,1059,1058,
            1058,1105,1109,1048,1115,1049,1119,1115,1048,1106,1119,1120,1121,1122,960,1123,956,1124,
            1103,1124,956,1125,1103,1102,1099,1101,882,1105,1057,1056,1105,1058,1057,1104,1120,1126,
            959,1121,960,1127,1102,1108,881,1099,882,1113,1056,1055,1049,1110,1050,1121,959,1128,
            1129,1108,1112,1099,881,1100,1056,1113,1105,1117,1126,1130,958,1128,959,956,1123,957,
            880,1100,881,1113,1054,1116,1049,1115,1110,1128,958,1131,1132,1112,1114,1100,880,1107,
            1050,1111,1051,1114,1130,1132,1131,957,1123,957,1131,958,879,1107,880,1112,1132,1129,
            1103,1125,1124,1130,1114,1117,878,1107,879,1108,1129,1127,1102,1127,1125,1126,1117,1104,
            1054,1113,1055,1120,1104,1106,1119,1106,1115,1053,1116,1054,1111,1050,1110,1052,1116,1053,
            1118,1051,1111,1116,1052,1118,1051,1118,1052,1133,1128,1131,1134,1121,1128,1135,1122,1121,
            1120,1119,1047,1125,1136,1137,1127,1138,1136,1139,1140,966,1141,1122,1135,1046,1120,1047,
            1132,1043,1129,1138,1129,1043,965,1139,966,961,1141,962,1120,1046,1126,1124,1137,1142,
            1139,965,1143,1144,962,1141,1045,1126,1046,1043,1132,1044,964,1143,965,1145,1131,1123,
            1126,1045,1130,1123,1142,1145,1143,964,1146,962,1144,963,1044,1130,1045,1130,1044,1132,
            963,1146,964,1142,1123,1124,1138,1127,1129,1131,1145,1133,1146,963,1144,1122,1141,961,
            1136,1125,1127,1128,1133,1134,1121,1134,1135,1137,1124,1125,1147,969,1148,1149,1139,1143,
            968,967,1140,1136,1138,1042,1037,1133,1038,1134,1150,1151,1152,1153,972,1148,968,1154,
            1154,1139,1149,1041,1136,1042,1141,1155,1156,1150,1133,1037,971,1152,972,1157,1143,1146,
            1136,1041,1137,1145,1038,1133,1135,1151,1155,970,1152,971,1139,1154,1140,1040,1137,1041,
            1144,1156,1158,1152,970,1147,1159,1146,1144,1137,1040,1142,1038,1145,1039,969,1147,970,
            968,1148,969,1039,1142,1040,1144,1158,1159,1140,1154,968,1156,1144,1141,1142,1039,1145,
            1150,1134,1133,1143,1157,1149,1155,1141,1135,1151,1135,1134,1146,1159,1157,1153,1160,973,
            1160,1153,1152,1151,1150,1036,1161,1159,1032,1162,1161,1163,1164,1165,975,1164,973,1160,
            1035,1151,1036,1158,1032,1159,1149,1163,1166,974,1164,975,1167,1152,1147,1151,1035,1155,
            1154,1166,1168,973,1164,974,1169,1147,1148,1034,1155,1035,1032,1158,1033,1152,1167,1160,
            1168,1148,1154,1155,1034,1156,1148,1168,1170,1147,1169,1167,1166,1154,1149,1033,1156,1034,
            1163,1149,1162,1148,1170,1169,1156,1033,1158,1161,1162,1159,1171,1165,1164,1163,1161,1031,
            1170,1027,1169,1172,1167,1026,1167,1172,1173,1171,1174,977,1165,1171,976,1030,1163,1031,
            1160,1173,1175,1169,1026,1167,976,1171,977,1175,1164,1160,1163,1030,1166,1026,1169,1027,
            1164,1175,1171,1029,1166,1030,1027,1170,1028,1173,1160,1167,1166,1029,1168,1168,1028,1170,
            1028,1168,1029,980,979,978,1176,1174,1171,1173,1172,1025,1176,1021,1177,1178,1179,982,
            1174,1176,978,1022,1171,1175,1024,1173,1025,1171,1021,1176,981,1178,982,978,1176,980,
            1023,1173,1024,1021,1171,1022,980,1178,981,1173,1023,1175,1022,1175,1023,1178,980,1176,
            1180,1179,1178,1019,1177,1020,1017,1181,1180,1180,1182,983,1019,1178,1176,1177,1019,1176,
            1178,1017,1180,1179,1180,983,1178,1019,1018,1017,1178,1018,1180,984,1182,1180,1181,1016,
            1015,1183,1184,1184,1185,985,984,1180,985,1180,1016,1015,1180,1184,985,1184,1180,1015,
            1184,986,1185,1184,1183,1014,1013,1186,1187,1187,1188,987,986,1184,987,1184,1014,1013,
            1184,1187,987,1187,1184,1013,988,1188,1187,1187,1186,1012,1011,1189,1190,1190,1191,988,
            1190,1187,1012,1012,1011,1190,1187,1190,988,989,1191,1190,1190,1189,1010,1009,1192,1193,
            1193,1194,990,990,989,1190,1193,1010,1009,1190,1193,990,1193,1190,1010,1193,991,1194,
            1193,1192,1008,1008,1195,1196,1196,1197,992,991,1193,992,1193,1008,1196,1196,992,1193,
            993,1197,1196,1196,1195,1007,1006,1198,1199,1199,1200,993,1199,1196,1007,1007,1006,1199,
            1196,1199,993,1199,994,1200,1199,1198,1005,1005,1201,1202,1202,1203,995,994,1199,995,
            1199,1005,1202,1202,995,1199,996,1203,1202,1202,1201,1004,1204,1003,1205,1204,1206,996,
            1204,1202,1004,1003,1204,1004,1202,1204,996,1204,997,1206,1204,1205,1002,1002,1207,1208,
            1208,1209,998,997,1204,998,1204,1002,1208,1208,998,1204,1208,999,1209,1000,1207,1001,
            999,1208,1000,1207,1000,1208,1210,1213,1212,1212,1211,1210,
        };
        // Building-only clearance rectangles. Bearing is clockwise from north.
        public static readonly float[] ExtraMasks={
            -185.359f,309.511f,99.303f,179.070f,77.273f,
            586.440f,1531.304f,15.520f,47.635f,7.053f,
            602.002f,1788.124f,18.470f,77.510f,6.665f,
            661.953f,1568.884f,103.906f,136.873f,171.542f,
            917.516f,384.153f,55.335f,84.382f,162.216f,
            913.987f,374.769f,25.216f,72.743f,131.436f,
            919.886f,436.272f,16.802f,16.829f,50.694f,
            -123.622f,179.179f,9.171f,197.388f,168.245f,
            -37.847f,113.070f,38.700f,175.700f,75.100f,
            480.581f,1763.228f,22.700f,155.700f,107.520f,
            425.500f,592.326f,26.700f,47.700f,75.100f,
        };
        static readonly float[] Gates={
            251.853f,-296.779f,276.353f,-289.379f,12, // w1186338856
            276.353f,-289.379f,283.953f,-250.579f,2, // w1186338856
            269.139f,-363.597f,291.839f,-356.597f,12, // w1186338857
            291.839f,-356.597f,294.739f,-355.697f,4, // w1186338857
            294.739f,-355.697f,308.839f,-323.297f,2, // w1186338857
            215.426f,-313.292f,185.826f,-322.092f,12, // w1186338858
            185.826f,-322.092f,193.626f,-354.992f,2, // w1186338858
            197.054f,-240.548f,176.054f,-249.348f,12, // w1186338859
            176.054f,-249.348f,164.454f,-258.848f,2, // w1186338859
            180.433f,-174.787f,157.533f,-180.487f,12, // w1186338860
            157.533f,-180.487f,153.333f,-181.487f,4, // w1186338860
            153.333f,-181.487f,134.733f,-193.887f,2, // w1186338860
            162.359f,-103.256f,129.559f,-112.356f,12, // w1186338861
            129.559f,-112.356f,121.159f,-141.356f,2, // w1186338861
            291.839f,-356.597f,289.330f,-320.558f,2, // w1458557553
            233.221f,-224.781f,299.821f,-206.481f,8, // w1458557554
            299.821f,-206.481f,309.521f,-177.981f,4, // w1458557554
            309.521f,-177.981f,342.021f,-185.481f,2, // w1458557554
            157.533f,-180.487f,139.620f,-212.358f,2, // w1458557556
            185.826f,-322.092f,171.448f,-333.210f,2, // w1458557557
            -97.103f,-236.312f,-75.203f,-231.812f,12, // w1186338862
            -75.203f,-231.812f,-64.403f,-217.112f,2, // w1186338862
            -79.145f,-306.476f,-56.845f,-301.676f,12, // w1186338863
            -56.845f,-301.676f,-46.345f,-299.376f,4, // w1186338863
            -46.345f,-299.376f,-27.545f,-275.376f,2, // w1186338863
            -61.109f,-376.984f,-35.509f,-369.084f,12, // w1186338864
            -35.509f,-369.084f,-28.309f,-342.884f,2, // w1186338864
            -43.603f,-445.392f,-19.303f,-439.492f,12, // w1186338865
            -19.303f,-439.492f,-9.103f,-408.392f,2, // w1186338865
            -114.071f,-407.007f,-111.071f,-430.407f,2, // w1186338866
            -114.071f,-407.007f,-143.671f,-404.907f,2, // w1186338867
            -116.745f,-325.190f,-141.545f,-331.890f,12, // w1186338868
            -141.545f,-331.890f,-156.245f,-345.090f,2, // w1186338868
            -134.204f,-256.482f,-158.304f,-261.182f,12, // w1186338869
            -158.304f,-261.182f,-176.104f,-264.582f,2, // w1186338869
            -158.304f,-261.182f,-152.438f,-298.341f,2, // w1186338870
            -152.105f,-186.040f,-182.405f,-192.940f,12, // w1186338871
            -182.405f,-192.940f,-180.605f,-213.740f,2, // w1186338871
            -56.845f,-301.676f,-62.287f,-272.772f,2, // w1458557558
            -19.303f,-439.492f,5.533f,-429.409f,2, // w1458557559
            -97.267f,-401.948f,-114.071f,-407.007f,12, // w1458557560
            297.140f,266.190f,322.840f,285.090f,12, // w1186338838
            322.840f,285.090f,325.640f,287.090f,0, // w1186338838
            325.640f,287.090f,321.940f,293.690f,4, // w1186338838
            321.940f,293.690f,332.140f,311.890f,2, // w1186338838
            322.840f,285.090f,316.632f,294.048f,4, // w1186338839
            316.632f,294.048f,316.332f,314.248f,2, // w1186338839
            343.695f,177.534f,372.895f,189.634f,8, // w1186338840
            372.895f,189.634f,377.395f,191.434f,4, // w1186338840
            377.395f,191.434f,376.895f,215.734f,2, // w1186338840
            433.200f,90.490f,445.500f,123.590f,12, // w1186338842
            445.500f,123.590f,446.500f,126.290f,4, // w1186338842
            446.500f,126.290f,435.300f,144.590f,2, // w1186338842
            445.500f,123.590f,420.583f,134.493f,2, // w1186338843
            501.235f,70.075f,524.835f,87.075f,12, // w1186338844
            524.835f,87.075f,529.035f,90.075f,4, // w1186338844
            529.035f,90.075f,503.435f,132.175f,2, // w1186338844
            524.835f,87.075f,498.220f,116.032f,2, // w1186338845
            571.549f,48.970f,593.849f,66.570f,12, // w1186338846
            593.849f,66.570f,596.649f,68.870f,4, // w1186338846
            596.649f,68.870f,576.749f,111.470f,2, // w1186338846
            633.207f,30.456f,645.707f,46.756f,12, // w1186338847
            645.707f,46.756f,648.907f,50.856f,4, // w1186338847
            648.907f,50.856f,630.807f,73.156f,2, // w1186338847
            675.386f,17.791f,675.286f,49.191f,10, // w1186338848
            677.666f,-26.309f,674.566f,-42.409f,12, // w1186338849
            674.566f,-42.409f,699.266f,-49.009f,0, // w1186338849
            699.266f,-49.009f,715.366f,-35.109f,4, // w1186338849
            715.366f,-35.109f,719.666f,-30.209f,2, // w1186338849
            674.566f,-42.409f,673.959f,-45.376f,4, // w1186338850
            673.959f,-45.376f,672.759f,-51.676f,4, // w1186338850
            672.759f,-51.676f,671.959f,-55.476f,4, // w1186338850
            671.959f,-55.476f,699.659f,-81.376f,2, // w1186338850
            577.802f,4.503f,570.002f,-22.297f,12, // w1186338851
            570.002f,-22.297f,605.002f,-33.197f,2, // w1186338851
            570.002f,-22.297f,571.353f,-31.550f,4, // w1186338852
            571.353f,-31.550f,574.753f,-54.650f,2, // w1186338852
            509.988f,25.419f,498.788f,-1.281f,8, // w1186338853
            498.788f,-1.281f,495.888f,-8.281f,4, // w1186338853
            495.888f,-8.281f,522.388f,-35.281f,2, // w1186338853
            443.088f,46.057f,433.288f,17.657f,12, // w1186338854
            433.288f,17.657f,430.688f,10.057f,4, // w1186338854
            430.688f,10.057f,433.288f,-5.943f,2, // w1186338854
            372.591f,67.807f,364.991f,40.707f,8, // w1186338855
            364.991f,40.707f,362.791f,33.007f,4, // w1186338855
            362.791f,33.007f,369.391f,4.407f,2, // w1186338855
            593.849f,66.570f,567.885f,95.617f,2, // w1458557544
            645.707f,46.756f,616.564f,71.124f,2, // w1458557545
            704.090f,-33.978f,706.090f,-29.278f,2, // w1458557546
            674.566f,-42.409f,704.090f,-33.978f,4, // w1458557546
            673.959f,-45.376f,703.263f,-67.601f,2, // w1458557547
            672.759f,-51.676f,701.031f,-76.383f,2, // w1458557548
            571.353f,-31.550f,564.028f,-55.413f,4, // w1458557549
            564.028f,-55.413f,569.128f,-59.213f,2, // w1458557549
            433.288f,17.657f,457.586f,8.447f,2, // w1458557551
            698.712f,-10.608f,715.212f,-13.808f,12, // w547049988
            715.212f,-13.808f,718.612f,2.392f,2, // w547049988
        };
        static readonly float[] StandPaint={
            -240.609f,-470.388f,-336.067f,-495.541f,-251.526f,-398.812f,-350.996f,-424.865f,-261.290f,-330.049f,
            -273.275f,-326.747f,-273.275f,-326.747f,-367.704f,-351.943f,-288.925f,-257.783f,-385.740f,-282.980f,
            -273.410f,-243.784f,-188.522f,-224.681f,-261.203f,-292.065f,-176.854f,-271.905f,-254.576f,-313.014f,
            -169.159f,-292.587f,-247.948f,-337.421f,-162.532f,-315.405f,-235.472f,-384.112f,-149.796f,-362.351f,
            -217.177f,-463.161f,-129.375f,-440.877f,-222.746f,-437.430f,-136.801f,-415.669f,-212.666f,-480.929f,
            -125.393f,-457.857f,73.354f,-388.426f,-9.071f,-408.408f,53.145f,-320.142f,-26.818f,-340.134f,
            40.563f,-249.388f,-45.238f,-270.504f,35.042f,-184.439f,24.172f,-178.868f,18.555f,-179.091f,
            -63.206f,-199.973f,40.342f,-162.245f,121.199f,-141.351f,58.984f,-233.220f,139.610f,-212.327f,
            77.808f,-304.252f,158.184f,-282.235f,93.987f,-354.123f,171.439f,-333.174f,99.826f,-379.586f,
            188.157f,-355.713f,96.642f,-405.584f,104.337f,-396.299f,104.337f,-396.299f,182.847f,-376.139f,
            406.113f,-107.948f,377.900f,-98.497f,367.108f,-87.544f,361.962f,-75.624f,361.962f,-75.624f,
            360.990f,-61.135f,362.597f,-51.795f,382.248f,11.498f,437.482f,-64.932f,456.786f,-3.380f,
            489.798f,-379.942f,458.343f,-345.587f,713.670f,-30.023f,786.573f,-31.721f,393.035f,309.855f,
            314.223f,322.588f,538.571f,453.764f,488.374f,512.987f,484.170f,405.579f,435.326f,464.361f,
            429.102f,358.206f,378.112f,415.936f,161.349f,2181.757f,229.364f,2107.345f,392.993f,2064.658f,
            401.274f,2075.188f,403.035f,2080.959f,402.785f,2093.757f,398.514f,2105.044f,407.296f,2149.955f,
            351.333f,2167.024f,358.364f,2199.637f,264.608f,2171.127f,277.055f,2165.512f,305.162f,2188.851f,
            304.662f,2203.396f,301.651f,2220.464f,308.172f,2253.322f,-550.869f,1564.158f,-483.574f,1486.955f,
            -497.204f,1611.694f,-429.102f,1532.567f,-441.732f,1659.107f,-373.957f,1578.524f,-386.779f,1706.176f,
            -318.118f,1627.194f,-332.528f,1753.768f,-264.676f,1675.186f,-276.526f,1800.658f,-211.569f,1722.844f,
            -221.929f,1849.651f,-156.751f,1770.836f,-165.744f,1897.420f,-100.239f,1821.552f,-110.445f,1944.311f,
            -44.757f,1866.486f,-55.675f,1991.558f,10.398f,1914.478f,-2.511f,2038.783f,64.524f,1962.125f,
            53.164f,2085.095f,117.977f,2010.116f,106.713f,2133.532f,175.171f,2056.407f,809.253f,2204.975f,
            855.790f,2162.754f,731.195f,2191.676f,780.560f,2147.198f,670.827f,2168.580f,714.545f,2128.750f,
            600.272f,2153.080f,643.345f,2110.592f,541.298f,2192.098f,526.311f,2131.630f,491.597f,2249.842f,
            476.726f,2187.250f,954.153f,2022.882f,727.848f,1966.962f,719.316f,1968.218f,644.028f,2032.956f,
            712.063f,2049.947f,779.319f,1990.735f,779.569f,2066.759f,850.086f,2004.535f,850.288f,2085.407f,
            914.591f,2025.250f,965.956f,1958.900f,897.777f,1941.231f,988.791f,1891.660f,912.898f,1872.479f,
            1010.367f,1823.665f,931.568f,1804.039f,1029.191f,1755.925f,948.757f,1736.176f,891.842f,1788.694f,
            847.922f,1777.897f,879.549f,1825.822f,825.596f,1813.524f,869.362f,1883.899f,866.246f,1871.490f,
            860.224f,1863.962f,796.980f,1848.406f,844.844f,1901.501f,768.132f,1881.953f,843.160f,1961.913f,
            841.448f,1948.236f,830.819f,1936.972f,734.139f,1914.455f,1040.868f,1424.141f,1027.421f,1466.862f,
            1029.787f,1336.797f,1016.725f,1380.419f,1064.377f,1349.729f,1051.295f,1390.060f,1069.254f,1334.240f,
            1081.095f,1297.390f,1034.414f,1323.132f,1045.668f,1286.148f,1178.670f,1336.397f,1104.084f,1312.879f,
            1157.700f,1411.565f,1078.921f,1386.902f,1057.038f,1461.247f,1131.421f,1484.553f,1096.072f,1541.696f,
            1001.007f,1512.763f,1071.688f,1626.627f,976.614f,1596.660f,724.615f,37.981f,704.105f,1.501f,
            422.074f,256.313f,350.179f,217.242f,455.264f,203.198f,410.932f,138.705f,519.453f,182.353f,
            493.020f,99.586f,562.431f,81.617f,592.559f,158.611f,661.201f,110.099f,609.948f,65.360f,
            706.877f,58.147f,661.121f,45.167f,817.550f,-66.497f,760.591f,-114.609f,705.898f,-57.577f,
            686.342f,-126.842f,581.891f,-109.115f,605.023f,-33.147f,505.890f,-85.862f,525.869f,-24.474f,
            458.507f,-411.533f,438.930f,-388.793f,429.218f,-438.731f,410.078f,-416.518f,398.976f,-465.173f,
            379.733f,-443.266f,309.413f,-340.168f,367.921f,-326.884f,366.371f,-308.983f,302.228f,-324.945f,
            365.806f,-284.847f,295.620f,-302.539f,368.907f,-249.432f,348.995f,-243.895f,338.213f,-242.283f,
            284.000f,-250.533f,381.048f,-197.859f,342.050f,-185.495f,346.802f,-166.848f,386.352f,-178.904f,
            354.978f,-141.940f,393.629f,-152.894f,532.419f,-342.236f,482.040f,-288.961f,589.421f,-293.277f,
            538.808f,-239.231f,1007.510f,1411.709f,993.553f,1454.942f,903.942f,1751.488f,869.420f,1743.237f,
            -602.013f,1542.708f,-550.821f,1483.931f,-642.739f,1522.715f,-629.696f,1521.192f,-629.696f,1521.192f,
            -579.225f,1462.581f,-651.762f,1500.021f,-606.716f,1446.302f,-668.586f,1484.831f,-625.358f,1433.459f,
            -684.543f,1469.420f,-643.644f,1420.171f,-703.897f,1454.697f,-661.679f,1404.560f,-724.568f,1433.582f,
            -683.370f,1385.245f,-765.833f,1416.446f,-750.174f,1410.208f,-750.174f,1410.208f,-712.919f,1365.141f,
            -774.404f,1385.990f,-732.456f,1335.975f,-802.828f,1364.529f,-762.255f,1316.571f,-827.404f,1339.477f,
            -788.265f,1294.143f,-854.847f,1318.484f,-810.937f,1267.656f,-881.578f,1301.059f,-835.282f,1247.608f,
            366.646f,2062.901f,379.064f,2050.814f,389.385f,2049.435f,409.566f,2062.278f,409.566f,2062.278f,
            437.086f,2090.711f,437.086f,2090.711f,450.389f,2097.816f,450.389f,2097.816f,460.941f,2089.565f,
            460.941f,2089.565f,467.588f,2072.830f,467.588f,2072.830f,463.230f,2061.133f,453.053f,2054.939f,
            455.208f,2071.452f,241.196f,2030.765f,333.720f,2066.993f,333.720f,2066.993f,341.137f,2079.291f,
        };
        static readonly float[] Train={
            139.215f,122.481f,130.462f,165.925f,127.365f,185.284f,125.306f,229.395f,125.258f,258.795f,
            128.057f,281.179f,131.222f,298.636f,136.185f,315.282f,140.485f,325.890f,154.298f,352.110f,
            164.869f,366.754f,178.894f,381.966f,193.851f,395.710f,279.142f,466.852f,322.870f,505.770f,
            340.838f,520.537f,428.448f,588.605f,
        };
        static readonly float[] Shuttle={
            576.696f,1528.440f,599.021f,1742.148f,604.927f,1792.652f,
        };
        static readonly float[] Bents={
            130.196f,167.587f,-0.158f,0.987f,126.942f,194.352f,-0.047f,0.999f,125.683f,221.323f,
            -0.047f,0.999f,125.275f,248.314f,-0.002f,1.000f,127.308f,275.186f,0.124f,0.992f,
            130.547f,294.916f,0.178f,0.984f,141.139f,327.131f,0.466f,0.885f,153.723f,351.019f,
            0.466f,0.885f,170.092f,372.420f,0.678f,0.735f,189.214f,391.449f,0.736f,0.677f,
            209.749f,408.970f,0.768f,0.641f,230.483f,426.265f,0.768f,0.641f,251.217f,443.559f,
            0.768f,0.641f,271.951f,460.854f,0.768f,0.641f,292.316f,478.577f,0.747f,0.665f,
            312.485f,496.527f,0.747f,0.665f,334.534f,515.356f,0.773f,0.635f,348.608f,526.574f,
            0.790f,0.614f,375.457f,547.434f,0.790f,0.614f,396.779f,563.999f,0.790f,0.614f,
            578.878f,1549.327f,0.104f,0.995f,581.684f,1576.181f,0.104f,0.995f,584.489f,1603.034f,
            0.104f,0.995f,589.372f,1649.780f,0.104f,0.995f,592.905f,1683.596f,0.104f,0.995f,
            595.710f,1710.450f,0.104f,0.995f,598.515f,1737.304f,0.104f,0.995f,
        };

    }
}
