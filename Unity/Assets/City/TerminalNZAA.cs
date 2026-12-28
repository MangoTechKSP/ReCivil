using System;
using UnityEngine;

namespace ReCivil
{
    // Auckland International, New Zealand. Plan coordinates run along the
    // terminal facade. All public floor and coverage tests use east and north.
    // Survey data © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalNZAA : Form
    {
        public const double Lat=-37.0055353, Lon=174.7828247;
        public const double DomesticLat=-37.0066033, DomesticLon=174.7908913;
        const float Tau=6.28318530718f, Axis=19.02f*Tau/360f;
        const int Cream=0xe6e3de,Alloy=0xc7cbcd,Stone=0xbab8af,GlassBlue=0x326560;
        const int Roof=0x9ca0a3,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x386266,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xf1cd62;
        const int Edge=0xe6e8e6,Coal=0x384146,Shade=0x28383d,Sand=0xb3a896;
        const int Emerald=0x407572,Mint=0x608e8b,Blue=0x446976,Solar=0x8396a1;
        const int Spandrel=0x7e8584,Cap=0xd3d4d2,Basalt=0x606464,Red=0xb13c30;
        const int Ink=0x273643,Iron=0x464d53,Azure=0x426682,Ice=0xb3c9d3,Igneous=0x504b48;
        const int Bronze=0xa97448,Cedar=0xbc8f61,Blond=0xc7a77f,Aluminium=0xbec8cd;
        const float BaseX=-168.99111f,BaseZ=-63.98160f,DomesticX=716.29642f,DomesticZ=-118.75626f;
        readonly bool near,domestic;
        readonly float cr,sr;
        TerminalNZAA(Batch target,Vector3 p,float radians,bool detail,bool local)
            : base(target,p+Rotate(P(BaseX-(local?DomesticX:0),BaseZ-(local?DomesticZ:0)),radians),radians+Axis) {
            near=detail;domestic=local;cr=Mathf.Cos(yaw);sr=Mathf.Sin(yaw);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalNZAA(target,origin,radians,detail,false);
            form.Shells();
            form.Hall();
            form.PierA();
            form.PierB();
            form.Forecourt();
            form.Boarding();
        }
        public static void BuildDomestic(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalNZAA(target,origin,radians,detail,true);
            form.Shells();
            form.Domestic();
            form.Boarding();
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
        public static RoadFloor DomesticFloor(Vector2 origin){return Floor(origin,1,1);}
        static RoadFloor Floor(Vector2 origin,int first,int last) {
            int i=0;while(Partitions[i]<first)i+=6;
            int j=i;while(j<Partitions.Length&&Partitions[j]<=last)j+=6;
            int start=Partitions[i+1],end=j<Partitions.Length?Partitions[j+1]:Plan.Length/2;
            var polygon=new Vector2[end-start];
            for(int q=0;q<polygon.Length;q++){var p=Rotate(Point(start+q),Axis);polygon[q]=new Vector2(p.x+BaseX,p.z+BaseZ);}
            int[] roof=new int[Partitions[j-1]-Partitions[i+4]];
            for(int q=0;q<roof.Length;q++)roof[q]=Index[Partitions[i+4]+q]-start;
            return new RoadFloor(origin,polygon,roof);
        }
        public static bool Covers(float east,float north) {
            var p=Rotate(P(east-BaseX,north-BaseZ),-Axis);east=p.x;north=p.z;
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                if(Partitions[shape]>5)break;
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


        // Split the lower floor wherever baggage tugs, arrivals traffic and
        // service roads pass under the galleries. Pieces 3 and 4 are soffits.
        static readonly float[] Heights={
            5.86f,5.51f,8.81f,5.86f,5.51f,0,12.68f,15.72f,16.73f,12.44f,
            13.31f,17.46f,14.66f,10.48f,8.47f,10.33f,10.06f,12.21f,9.14f,
            14.67f,21.44f,5.75f,42.52f,5.18f,6.13f,6.49f,37.16f,12.42f
        };
        void Shells() {
            for(int i=0;i<Partitions.Length;i+=6) {
                int k=Partitions[i],first=Partitions[i+1];
                if((Point(first).x>560)!=domestic)continue;
                float top=Heights[k];
                float lo=k<3||k==19||k>=22&&k<25?-.62f:k==3?4.98f:k==4?4.91f:
                    k==26?5.18f:k==20?6.32f:k==21?5.26f:k>=13&&k<=15||k==18?Heights[1]:Heights[0];
                int tint=k<=2?0xabb1b1:k<=4?0xbabcb8:k==20?0x55595e:k==6?Graphite:k==7?
                    0xd5d9d8:k==8?Alloy:k==13?0xbdc2c3:k==16?Cap:k==17?Cream:k==19?Stone:
                    k==21?0x899a9a:k==22||k==23?0x74777a:k==25?0xdddad2:0xa5aaac;
                for(int j=Partitions[i+4];j<Partitions[i+5];j+=3) {
                    var a=Point(Index[j]);var b=Point(Index[j+1]);var c=Point(Index[j+2]);
                    Tri(Y(a,top),Y(b,top),Y(c,top),tint,k==21?18:40);
                    if(k==3||k==4||k==20||k==21||k==25||k==26)
                        Facet(Y(a,lo),Y(b,lo),Y(c,lo),-Vector3.up,k==21?0x625544:0x8e908f,43);
                }
                for(int ring=Partitions[i+2];ring<Partitions[i+3];ring++) {
                    int end=Ends[ring];var a=Point(end-1);
                    for(int j=first;j<end;j++) {
                        var b=Point(j);
                        if((b-a).sqrMagnitude>.0007f)Facade(k,a,b,-Normal(b-a),lo,top);
                        a=b;
                    }
                    first=end;
                }
            }
            if(domestic)return;
            for(int i=0;i<AirPiers.Length;i+=2) {
                var p=P(AirPiers[i],AirPiers[i+1]);
                Tube(Y(p,-.4f),Y(p,5.32f),.73f,Concrete,near?7:4);
                if(!near)continue;
                Tube(Y(p,.55f),Y(p,1.13f),.75f,Yellow,7);
                for(int j=-1;j<=1;j+=2)Tube(Y(p,3.69f),Y(p+P(1.83f*j,0),5.14f),.28f,Stone);
            }
        }
        void Facade(int k,Vector3 a,Vector3 b,Vector3 n,float lo,float top) {
            var p=Between(a,b,.5f);
            float run=(a-b).magnitude;var t=(b-a)/run;
            if(k==3||k==4||k==21||k==25) {
                Band(a,b,n,lo,top,k==21?Iron:Alloy,41);return;
            }
            if(k==20){Garage(a,b,n,lo,top);return;}
            if(k==22||k==23||k==26){Hotel(k,a,b,n,lo,top);return;}
            if(k==0||k==1||k==2||k==24) {
                bool curb=k==1?p.z> -323&&n.z>.56f:k==0?p.z>27&&p.x>78&&n.z>.22f:k==24;
                if(curb) {
                    Band(a,b,n,lo,.2f,Basalt,34);
                    Screen(a,b,n,.2f,top-.6f,0x38595e,2.09f,2.67f);
                    Band(a,b,n,top-.6f,top,0x3c4446,41);return;
                }
                Band(a,b,n,lo,top,0xa3a6a4,43);
                if(k==2)Screen(a+n*.12f,b+n*.12f,n,4.07f,7.56f,Teal,2.33f,1.74f);
                if(!near||run<6.05f)return;
                int bays=Math.Max(1,(int)Math.Round(run/7.66f));
                for(int j=0;j<bays;j++) {
                    var q=Between(a,b,(j+.5f)/bays)+n*.092f;
                    var u=t*Math.Min(2.72f,run/bays*.417f);
                    bool apron=j%4!=1;
                    Band(q-u,q+u,n,apron?.06f:1.74f,4.19f,apron?0x535c5c:0x385155,apron?40:16);
                    if(apron)for(int m=0;m<6;m++)
                        Band(q-u,q+u,n,m*.62f+.4f,m*.62f+.48f,0x697171,41,.039f);
                    Band(q-u-t*.21f,q-u,n,.09f,4.38f,0xd4d3cb,43,.044f);
                    Band(q-u-t*.22f,q-u,n,.74f,1.19f,Yellow,42,.058f);
                }
                return;
            }
            if(k==19||k==10) {
                Band(a,b,n,lo,top,0xbac0c1,40);
                if(run>=9.5f) {
                    Screen(a+n*.084f,b+n*.084f,n,8.45f,11.47f,0x576566,2.74f,1.86f);
                    if(near)for(int j=1;j<run/7.66f;j++) {
                        var q=a+t*(7.66f*j);
                        Band(q-t*.12f,q+t*.12f,n,lo,top,Cap,41,.21f);
                    }
                }
                return;
            }
            if(k==6||k==7) {
                Band(a,b,n,lo,lo+.87f,Cream,40);
                Screen(a,b,n,lo+.87f,9.24f,0x36484f,2.11f,1.75f);
                Band(a,b,n,9.24f,10.47f,k==7?Cream:Silver,40);
                Screen(a,b,n,10.47f,top-.71f,k==6?Navy:0x557378,2.44f,2.35f);
                Band(a,b,n,top-.71f,top,Alloy,41);
                if(near&&run>9.4f)for(float j=3.1f;j<run-.85f;j+=6.25f) {
                    var q=a+t*j;
                    Band(q-t*.24f,q+t*.24f,n,lo+.7f,9.6f,0xdedecd,40,.18f);
                }
                return;
            }
            if(k==8||k==16||k==17) {
                PierGlass(k,a,b,n,lo,top);return;
            }
            if(k==11&&n.z>.19f&&p.z>36) {
                Screen(a,b,n,lo,top-.49f,p.x>144&&p.x<203?0x39688b:0x437589,2.32f,2.4f);
                Band(a,b,n,top-.49f,top,Alloy,41);
                if(near)for(float j=4.11f;j<run-.92f;j+=7.43f) {
                    var q=a+t*j+n*.24f;
                    Tube(Y(q,lo),Y(q,top-.09f),.184f,Edge,5);
                }
                return;
            }
            if(k==13&&n.z>.57f&&p.z> -323) {
                bool jet=p.x<800;
                Screen(a,b,n,lo,jet?8.11f:9.07f,jet?0x42555c:Blue,2.53f,1.91f);
                Band(a,b,n,jet?8.11f:9.07f,top,0xe5e4df,40);return;
            }
            Band(a,b,n,lo,lo+.79f,0xd2d3cc,40);
            Screen(a,b,n,lo+.79f,top-.68f,k==13?0x38555c:Teal,k==18?3.86f:2.27f,1.75f);
            Band(a,b,n,top-.68f,top,0xc0c5c6,40);
            if(k==12||k==9||k==11)Band(a,b,n,9.21f,10.84f,Silver,40,.15f);
        }
        void CoveredRun(Vector3 a,Vector3 b,float width,float y,int tint) {
            var axis=(b-a).normalized;var n=Normal(axis);var s=n*(width*.5f);
            a=Y(a,y);b=Y(b,y);
            Deck(a,b,width,.21f,tint,41);
            Rim(a-s,a+s,-axis,.23f,Silver);Rim(b-s,b+s,axis,.23f,Silver);
            int bays=Math.Max(1,(int)Math.Round((b-a).magnitude/9.45f));
            for(int i=0;i<bays;i++) {
                var p=Between(a,b,(i+.5f)/bays);
                Tube(Y(p,-.1f),Up(p,-.15f),.19f,Edge,5);
                if(!near)continue;
                for(int j=-1;j<=1;j+=2)Tube(Up(p,-1.27f),Up(p+s*(.88f*j),-.28f),.088f,Edge);
                Tube(Up(p-s,-.31f),Up(p+s,-.31f),.118f,Alloy);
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
                case '0':return "0516 1646 4655 5551 5140 4010 1001 0105";
                case '4':return "0603 0353 4046";
                case '5':return "5606 0603 0353 5350 5000";
                case '6':return "5606 0600 0050 5053 5303";
                case '7':return "0656 5610";
                case '8':return "0656 0600 0050 5056 0353";
                case '9':return "0656 0603 0353 5650 5000";
                case 'W':return "0600 0023 2350 5056";
                case 'U':return "0601 0110 1040 4051 5156";
                case 'J':return "0656 4641 4130 3010 1001";
                case 'K':return "0600 0356 1350";
                case 'D':return "0006 0646 4655 5551 5140 4000";
                case 'Z':return "0656 5600 0050";
                case 'G':return "5606 0600 0050 5053 5323";
                case 'S':return "5606 0603 0353 5350 5000";
                case 'V':return "0620 2030 3056";
                case 'H':return "0600 0353 5056";
                case 'B':return "0006 0646 4655 5554 5443 4303 4352 5251 5140 4000";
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
            Nameplate(Up(stem,3.63f),outwards,.72f,(index%9+1).ToString(),Yellow);
            for(int j=-1;j<=1;j+=2) {
                var q=p+dir*(4.06f*j)+outwards*setout;
                Tube(q,Up(q,1.14f),.118f,0xbfc5c4,6);
                Tube(Up(q,.81f),Up(q,.97f),.13f,0xdb8134,6);
            }
        }


        // Two high points with a short catenary valley between them. The
        // front edge falls past the eaves and the rear edge lands on the roof.
        static Vector3 Tent(float x,float z) {
            var r=P(.763f,.64641f);var f=Normal(r);
            float side=Math.Abs(x),u=side<.22f?0:1-(side-.22f)/.78f;
            float crest=side<.22f?.68f+.32f*Sq(side/.22f):u*u*(.52f+.48f*u);
            float y=17.84f-4.61f*S(z,.19f,1)+1.08f*Sq(x)*Sq(z)+13.55f*crest*Sq(1-Math.Abs(z));
            return V(199.65f,y,101.7f)+r*(x*(17.7f+1.7f*Sq(z)))+f*(z*(14.72f+1.45f*Sq(x)));
        }
        void Sails() {
            int rows=near?24:4,cols=near?60:10;
            for(int i=0;i<cols;i++) {
                float x=(i-cols*.5f)*2/cols,w=(i+1-cols*.5f)*2/cols;
                if(near&&i==23||!near&&i==4)x=-.22f;
                if(near&&i==36||!near&&i==5)w=.22f;
                if(near&&i==22||!near&&i==3)w=-.22f;
                if(near&&i==37||!near&&i==6)x=.22f;
                for(int j=0;j<rows;j++) {
                    float z=j*2f/rows-1,t=(j+1)*2f/rows-1;
                    var a=Tent(x,z);var b=Tent(w,z);var c=Tent(w,t);var d=Tent(x,t);
                    Skin(a,b,c,d,.122f,0xf2f2ef,0xdeddd8);
                    if(j==rows-1||j==0)Tube(j==0?a:d,j==0?b:c,.116f,Edge);
                    if(i==0||i==cols-1)Tube(i==0?a:b,i==0?d:c,.125f,Edge);
                    if(near&&i%6==0)Tube(Up(a,.025f),Up(d,.025f),.041f,Edge);
                }
            }
            for(int s=-1;s<=1;s+=2) {
                var peak=Tent(.22f*s,0);
                Tube(Y(peak,-.24f),Up(peak,.63f),.235f,Edge,6);
                var post=Tent(s,1);Tube(Y(post,-.21f),post,.26f,Edge,5);
                var baseFoot=Y(post+P(1.48f,-1.72f),-.25f);
                Tube(post,baseFoot,.168f,Edge);
                if(near) {
                    Tube(Y(post,1.42f),Between(post,baseFoot,.89f),.107f,Silver);
                    Tube(Y(post,7.81f),Between(post,baseFoot,.46f),.089f,Silver);
                }
                Tube(peak,post,.068f,Silver);Tube(peak,Tent(s,-1),.073f,Silver);
                if(!near)continue;
                for(int j=0;j<12;j++) {
                    var a=Tent(s*.22f,j/6f-1);var b=Tent(s*.22f,(j+1)/6f-1);
                    var c=Up(a,-.73f);var d=Up(b,-.73f);
                    Tube(a,b,.103f,Edge);Tube(c,d,.081f,Edge);
                    Tube((j&1)==0?a:c,(j&1)==0?d:b,.06f,Edge);
                }
            }
            Tube(Up(Tent(-.22f,0),.49f),Up(Tent(.22f,0),.49f),.066f,Silver);
        }
        // Perimeter panels turn up in section. Paired triangular outriggers
        // carry the rolled leading edge clear of the mullion line.
        void Curl(Vector3 a,Vector3 b,float reach,bool label) {
            var n=Normal(b-a);var f=(b-a).normalized;
            const float h=17.66f;
            int steps=near?6:2;
            for(int i=0;i<steps;i++) {
                float u=(float)i/steps,v=(float)(i+1)/steps;
                var e=V(0,h+.08f*u+1.16f*u*u*u,0)+n*(reach*u-.44f);
                var l=V(0,h+.08f*v+1.16f*v*v*v,0)+n*(reach*v-.44f);
                Skin(a+e,b+e,b+l,a+l,.31f,Alloy,0xd8dad8);
                Rim(a+e,a+l,-f,.31f,Alloy);Rim(b+e,b+l,f,.31f,Alloy);
                if(i==steps-1)Rim(a+l,b+l,n,label?1.32f:.42f,Cap);
                if(near) {
                    int bays=Math.Max(2,(int)Math.Round((a-b).magnitude/2.12));
                    for(int j=1;j<bays;j++) {
                        var p=Between(a,b,(float)j/bays);
                        Tube(Up(p+e,.016f),Up(p+l,.016f),.033f,Silver);
                    }
                }
            }
            if(label)Nameplate(Y(Between(a,b,.5f)+n*(reach-.34f),17.78f),n,.78f,"AUCKLAND AIRPORT",Ink);
            if(!near)return;
            int brackets=Math.Max(1,(int)Math.Round((a-b).magnitude/6.46));
            for(int i=0;i<brackets;i++) {
                var p=Between(a,b,(i+.35f)/brackets);
                Tube(Y(p,15.9f),Y(p+n*(reach-.83f),18.2f),.12f,Cap);
                Tube(Y(p,17.3f),Y(p+n*(reach-.83f),18.18f),.088f,Edge);
            }
        }
        void LowAwning(Vector3 a,Vector3 b,float reach,int count) {
            var n=Normal(b-a);var along=(b-a)/count;
            for(int i=0;i<count;i++) {
                var o=a+along*i;
                int sub=near?6:3;
                for(int j=0;j<sub;j++) {
                    float x=(float)j/sub,z=(j+1f)/sub;
                    var p=Y(o+along*x,6.08f+2.21f*(x-x*x));
                    var q=Y(o+along*z,6.08f+2.21f*(z-z*z));
                    var u=n*reach+V(0,.94f,0);
                    Skin(p,q,q+u,p+u,.087f,0xe5e3d9,0xd0c7b2);
                    Tube(p+u,q+u,.1f,Edge);
                    if(near) {
                        var beam=Y(o+along*x,5.94f)+u;
                        Tube(beam,Y(o+along*z,5.94f)+u,.067f,Edge);
                        Tube(beam,q+u,.052f,Edge);
                    }
                }
                var post=o+along*.06f+n*(reach*.37f);
                Tube(Y(post,-.23f),Y(post,6.39f),.185f,Cap,6);
                var tip=Y(o+n*reach,7.02f);
                Tube(Y(o,6.08f),tip,.122f,Edge);
                Tube(Y(post,4.89f),tip,.095f,Edge);
                if(!near)continue;
                Tube(Y(post,4.31f),Y(o,5.99f),.079f,Edge);
                Tube(Y(post,4.66f),Y(o+along*.58f+n*(reach*.39f),6.78f),.076f,Edge);
                var at=Between(o,o+along,.51f);var y=Y(at+n*(reach*.79f),5.46f);
                if(i%2==0) {
                    var s=along.normalized*1.94f;
                    Band(y-s,y+s,n,4.95f,5.69f,Coal);
                    for(int k=-1;k<=1;k+=2)Tube(y+s*.8f*k,Up(y+s*.8f*k,1.44f),.038f,Silver);
                    Nameplate(Up(y+n*.073f,-.24f),n,.29f,"CHECK IN",Yellow);
                }
                Doors(at,n,0,i,1.05f);
            }
        }
        void Rooflight(Vector3 a,Vector3 b,float width,float rise) {
            int count=near?9:4;
            for(int i=0;i<count;i++) {
                float t=2f*i/count-1,q=2f*(i+1)/count-1;
                var n=Normal(b-a)*width*.5f;
                var u=Up(n*t,.39f+rise*(1-t*t));var v=Up(n*q,.39f+rise*(1-q*q));
                Top(a+u,a+v,b+v,b+u,0x869faa,18);
                var axis=(b-a).normalized;
                Wall(a+u,a+v,a+n*q,a+n*t,-axis,Silver,40);
                Wall(b+u,b+v,b+n*q,b+n*t,axis,Silver,40);
                if(i==0||i==count-1) {
                    int s=i==0?-1:1;
                    Wall(a+n*s,b+n*s,Up(b+n*s,.4f),Up(a+n*s,.4f),n*s,Alloy,40);
                }
                if(!near)continue;
                int bays=Math.Max(1,(int)Math.Round((b-a).magnitude/4.16f));
                for(int j=0;j<=bays;j++) {
                    var p=Up(Between(a,b,(float)j/bays),.029f);
                    Tube(p+u,p+v,.062f,Cap);
                }
            }
        }
        void Hall() {
            Sails();
            // Short upper glass lobby and diagonal braces under the fabric.
            var r=P(.763f,.64641f);var f=Normal(r);
            var p=V(198.49f,6.32f,102.57f);
            var u=p-r*11.5f;var v=p+r*11.5f;
            var w=u+f*9.73f;var h=v+f*9.73f;
            Skin(u,v,h,w,.53f,Concrete,Stone,43);
            Rim(w,h,f,.53f,Alloy);
            Screen(w,h,f,6.32f,11.39f,0x356880,1.88f,2.21f);
            Screen(u,w,-r,6.32f,11.39f,Blue,1.88f,2.21f);
            Screen(v,h,r,6.32f,11.39f,Blue,1.88f,2.21f);
            Skin(Y(u,11.84f),Y(v,11.84f),Y(h,11.84f),Y(w,11.84f),.46f,Silver,Cream);
            Rim(Y(w,11.84f),Y(h,11.84f),f,.46f,Alloy);
            for(int i=0;i<3;i++) {
                var t=Between(w,h,(i+.5f)/3);
                Tube(Y(t,-.14f),t,.23f,Alloy,6);
                for(int s=-1;s<=1;s+=2)Tube(Y(t,3.14f),t+r*s*2.16f,.14f,Edge);
                if(near)Doors(t-f*4.54f,f,0,i+1);
            }
            Curl(P(102.9f,87.78f),P(139.35f,109),4.72f,true);
            Curl(P(148.2f,94.2f),P(159.5f,107.6f),4.46f,false);
            Curl(P(159.5f,107.6f),P(177.94f,115.6f),4.46f,false);
            Curl(P(213.87f,108.56f),P(236.51f,86.38f),5.52f,true);
            Curl(P(242.3f,78.43f),P(266.93f,60.66f),4.91f,false);
            Curl(P(267.94f,63.28f),P(292.76f,50.32f),4.54f,false);
            LowAwning(P(104,88.43f),P(139.35f,109),8.83f,5);
            LowAwning(P(148.9f,96.37f),P(159.46f,107.6f),6.08f,2);
            LowAwning(P(159.46f,107.6f),P(177.7f,116.1f),7.92f,2);
            LowAwning(P(209,113.22f),P(236.48f,86.39f),9.9f,5);
            LowAwning(P(242.2f,78.68f),P(251.37f,71.33f),7.4f,1);
            LowAwning(P(268,63.26f),P(292.62f,50.48f),7.3f,3);

            for(int i=0;i<3;i++) {
                var a=V(117-i*6.3f,17.46f,17+i*10.82f);
                Rooflight(a,a+P(43,24),6.92f,1.62f);
            }
            for(int j=0;j<4;j++) {
                var a=V(183,17.46f,20.3f+j*13.2f);
                Rooflight(a,a+P(65.61f,-18),6.64f,1.4f);
            }
            // Retain the step down to the eastern baggage building, avoiding
            // the footprint of the domestic expansion still under construction.
            for(int i=0;i<4;i++) {
                var unit=V(295+i*18,14.67f,-108-i*4);
                var e=unit+P(4.62f,19.7f);
                Deck(Up(unit,.67f),Up(e,.67f),2.45f,.73f,Silver);
                Equipment(328+i*13,-29+i*.64f,13.31f);
            }
            if(!near)return;
            for(int i=0;i<11;i++)Equipment(126+i*11.4f,2,17.46f);
            for(int j=0;j<2;j++)for(int i=0;i<7;i++)
                Equipment(175+i*14,-56+j*15,14.66f);
            for(int j=0;j<4;j++) {
                var a=V(68.1f,14.66f,77+j*9.39f);
                Ribbon(Up(a,.045f),Up(a+P(-44,17.1f),.045f),.21f,0x7b8184);
            }
        }



        // Pier A turns square to the apron at the end of the diagonal hall.
        // Its raised vault changes from slate to a reflective membrane south
        // of the transverse roof joint.
        static Vector3 Barrel(float x,float z) {
            return V(33.66f+x*9.66f,13.36f+3.88f*(1-x*x),z);
        }
        void PierA() {
            int count=near?16:6;
            for(int j=0;j<2;j++) {
                float nearZ=j==0?-249.61f:-210.63f,farZ=j==0?-210.63f:-169.2f;
                int material=j==0?0xe3e1d9:0x505b67;
                for(int i=0;i<count;i++) {
                    float t=2f*i/count-1,u=2f*(i+1)/count-1;
                    var a=Barrel(t,nearZ);var b=Barrel(u,nearZ);
                    var c=Barrel(u,farZ);var d=Barrel(t,farZ);
                    Top(a,b,c,d,material,40);
                    if(j==0)Wall(a,b,Y(b,12.66f),Y(a,12.66f),P(0,-1),0x6a747a,41);
                    else Wall(d,c,Y(c,12.66f),Y(d,12.66f),P(0,1),0x58626a,41);
                    if(near&&i!=0)Tube(Up(a,.02f),Up(d,.02f),.044f,j==0?Cap:0x6b7279);
                    if(j==1)Tube(Up(a,.072f),Up(b,.072f),.106f,Cap);
                }
                for(int s=-1;s<=1;s+=2) {
                    var a=Barrel(s,nearZ);var b=Barrel(s,farZ);
                    var u=V(s<0?12.52f:54.49f,12.93f,nearZ);
                    var v=Y(u+P(0,farZ-nearZ),12.93f);
                    Top(a,b,v,u,j==0?0xe6e4dc:0x59626c,40);
                    Rim(u,v,P(s,0),.3f,Silver);
                    if(j==0)Wall(a,u,Y(u,12.68f),Y(a,12.68f),P(0,-1),Silver);
                    else Wall(b,v,Y(v,12.68f),Y(b,12.68f),P(0,1),Graphite);
                    Tube(a,b,.112f,Alloy);
                    if(!near)continue;
                    for(float z=nearZ+2.12f;z<farZ;z+=4.15f)
                        Tube(Barrel(s,z),Y(u+P(0,z-nearZ),12.96f),.046f,0x9da3a6);
                }
            }
            Box(4.1f,3.37f,17.05f,17.41f,0x474d51,40,33.6f,-219.78f);
            // The panoramic operations cabin and a short connecting stair
            // above the junction between the two different roof sections.
            Box(12,11,15.62f,17.99f,Alloy,40,49,-159);
            Box(12.5f,11.54f,17.99f,18.36f,Cap,41,49,-159);
            var p=V(39.9f,15.64f,-164.04f);
            for(int i=0;i<10;i++) {
                var n=Polar(1,0,Tau*i/10);var q=Polar(1,0,Tau*(i+1)/10);
                var a=p+n*5.46f;var b=p+q*5.46f;
                var u=Up(a,3.01f);var v=Up(b,3.01f);
                var h=Up(p+n*6.3f,6.22f);var k=Up(p+q*6.3f,6.22f);
                Wall(a,b,v,u,n,Cap,40);Wall(u,v,k,h,n,0x345260,18);
                var c=Up(p+n*7.3f,6.45f);var d=Up(p+q*7.3f,6.45f);
                Rim(c,d,n,.43f,Edge);Tri(c,d,Up(p,7.65f),0xe5e6df,40);
                if(near)Tube(u,h,.12f,Alloy);
            }
            for(int j=-1;j<=1;j+=2) {
                var center=V(47,15.54f,-163)+P(j*2.31f,0);
                var foot=V(43,20.04f,-164)+P(j*2.31f,0);
                var u=Up(center,3.6f);var v=Up(foot,1.52f);
                Wall(center,foot,v,u,P(j,0),Cap,40);
            }
            Mast(53,18.36f,-156,9.46f);
            Mast(16.63f,12.94f,-191.32f,13.36f);
            Mast(81.4f,15.7f,-125,11.42f);
            var r=P(1,1).normalized;var side=Normal(r);
            var l=V(42,15.76f,-162);var end=l+r*129;
            Ribbon(l,end,.88f,0x555e62);
            for(int s=-1;s<=1;s+=2) {
                var x=l+side*(s*13.12f);
                Ribbon(x,x+r*129,.21f,0x768084);
            }
            // Recessed glazed lounges punctuate the cream piers and narrow
            // window band toward the aircraft.
            var step=P(.704f,.71f).normalized;var face=Normal(step);
            for(int i=0;i<2;i++) {
                var o=P(26.81f,-156.5f)+step*(i==0?14:86)+face*.35f;
                var f=o+step*19.77f;
                Screen(o,f,face,5.1f,14.97f,0x28454f,2.36f,2.22f);
                Band(o,f,face,5.31f,5.74f,Silver,41,.13f);
                if(near) {
                    var mid=Between(o,f,.52f);
                    Tube(Y(mid,5.13f),Y(mid,15.14f),.22f,Alloy,6);
                    for(int j=0;j<5;j++) {
                        var u=o+step*(j*3.92f);
                        Band(u,u+step*3.82f,face,5.85f,8.9f,0x354449,18,.18f);
                    }
                }
            }
            if(!near)return;
            for(int i=0;i<4;i++) {
                var a=V(76+i*16,15.83f,-142+i*16);
                Ribbon(a,a+side*30,.39f,0x646f74);
                Equipment(a.x-4.9f,a.z+4.9f,15.72f);
            }
        }
        void Mast(float x,float bottom,float z,float rise) {
            var a=V(x,bottom-.08f,z);var b=Up(a,rise);
            Tube(a,b,.118f,0x7a858b,5);
            if(!near)return;
            Tube(a,Up(a,1.17f),.41f,Alloy,6);
            Tube(Up(b,-.54f),Up(b,.25f),.173f,Red,6);
            Tube(b-P(1.28f,0),b+P(1.28f,0),.061f,Alloy);
            for(int s=-1;s<=1;s+=2)
                Tube(a+P(2.52f*s,0),Up(a,rise*.76f),.028f,Silver);
        }


        // Gates 15 and 16 use long, shallow galleries. Gates 17 and 18
        // turn on shorter, broader heads at the stepped extension.
        void PierGlass(int k,Vector3 a,Vector3 b,Vector3 n,float lo,float top) {
            var p=Between(a,b,.5f);var r=(b-a).normalized;
            if(k==16||k==17) {
                Band(a,b,n,lo,top,0xd9dcd9,40);
                if((b-a).magnitude>6.7f) {
                    Screen(a+n*.07f,b+n*.07f,n,7.54f,8.66f,0x334d5b,2.47f,1.2f);
                    if(k==17)Screen(a+n*.07f,b+n*.07f,n,9.79f,11.1f,0x466373,2.47f,1.44f);
                }
                return;
            }
            bool back=n.z>.51f,old=p.x> -198;
            int coat=old?0xd1d6d5:0xe1e4e1;
            Band(a,b,n,lo,6.82f,coat,40);
            Screen(a,b,n,6.82f,8.09f,0x405d6a,2.84f,1.6f);
            Band(a,b,n,8.09f,10.13f,coat,40);
            Screen(a,b,n,10.13f,15.24f,back?0x4a6772:old?0x345367:0x376184,2.58f,2.73f);
            Band(a,b,n,15.24f,top,coat,40);
            if(!near)return;
            if((a-b).magnitude>6.05f) {
                Band(a,a+r*.61f,n,lo,top,coat,40,.165f);
                Band(b-r*.61f,b,n,lo,top,coat,40,.165f);
            }
            if(back)for(float j=3.54f;j<(b-a).magnitude-1;j+=8.27f) {
                var q=a+r*j+n*.22f;
                Band(q-r*.53f,q+r*.53f,n,lo,top,Cream,40);
            }
        }
        void PierB() {
            for(int i=0;i<4;i++) {
                bool recent=i>=2;
                float x=recent?-236.63f-88.81f*(i-2):-63-86.37f*i;
                float z=recent?248.68f:i==0?230.11f:231.02f;
                var n=P(0,-1);
                var p=V(x,10.61f,z);
                var w=P(recent?3.61f:3.02f,0);
                Band(p-w,p+w,n,6,16.73f,0xd7dbd9,40);
                Band(p-P(2.14f,0),p+P(2.14f,0),n,10.54f,14.91f,0x273944,41,.134f);
                Nameplate(Up(p+n*.24f,.86f),n,2.52f,(15+i).ToString(),Edge);
                float cx=recent?-248.5f-(i-2)*88.84f:-76.76f-i*86.21f;
                float start=recent?222.35f:193;
                float end=recent?249.36f:231.74f;
                float low=recent?12.23f:10.08f;
                var a=V(cx,low,start);var b=V(cx,15.03f,end);
                var d=P(recent?5.88f:3.36f,0);
                Top(a-d,b-d,b+d,a+d,0xd9dcd9,40);
                for(int s=-1;s<=1;s+=2) {
                    var u=a+d*s;var v=b+d*s;
                    Wall(u,v,Y(v,low-.06f),Up(u,-.06f),P(s,0),0xc7cece,40);
                    Tube(u,v,.12f,Edge);
                    if(near) {
                        var o=Between(u,v,.53f);var r=Between(u,v,.91f);
                        var offset=P(s*.117f,0);
                        Band(o+offset,r+offset,P(s,0),low+.17f,low+.8f,0x546c75,18);
                    }
                }
                if(near) {
                    var l=V(cx+1.4f,low-.08f,start+2.7f);
                    Tube(l,Up(l,2.52f),.091f,Iron,6);
                    Tube(Up(l,2.48f),Up(l,2.84f),.157f,Red,6);
                }
            }
            for(int i=0;i<4;i++) {
                float x=-333.1f+i*83.19f;
                float z=i<2?264:248.5f;
                var a=V(x,16.81f,z);var b=a+P(i<2?65.63f:57.72f,0);
                Ribbon(a,b,.26f,0x777e83);
                if(i>1)Rooflight(a+P(4.75f,-6),b-P(3.5f,6),4.63f,.84f);
            }
            if(!near)return;
            for(int i=0;i<7;i++)Equipment(-170+i*15,262,16.73f);
            for(int i=0;i<2;i++)Equipment(-337+i*88.43f,256,16.73f);
            for(int j=0;j<3;j++) {
                float z=105.5f+j*21.35f;
                Equipment(31,z,14.66f);
                Rooflight(V(49,14.66f,z),V(49,14.66f,z+13.48f),5.37f,.99f);
            }
            for(int i=0;i<3;i++) {
                var q=V(15.4f,12.52f,186.89f)+P(-11.85f,17.07f)*i;
                Ribbon(q,q+P(.82f,.57f)*7,.28f,0x6f7778);
            }
        }

        // The transport hub has an open kerb level. The upper screened
        // decks sit on a transverse grid of piers between the traffic lanes.
        void Garage(Vector3 a,Vector3 b,Vector3 n,float lo,float top) {
            float run=(a-b).magnitude;var u=(b-a)/run;
            Band(a,b,n,lo,7.39f,0xb5b5b0,43);
            Band(a,b,n,7.39f,top-.6f,0x494949,41);
            Band(a,b,n,top-.6f,top,0x777876,41);
            if(run<1.33f)return;
            int bays=Math.Max(1,(int)Math.Round(run/4.3));
            for(int j=0;j<bays;j++) {
                var p=Between(a,b,j/(float)bays);var q=p+u*(run/bays);
                float x=(p.x+q.x)*.5f;
                float cut=10.6f+3.6f*S(564-x,120,204)-1.17f*S(x,420,560);
                int coat=j%5==0?0x97938c:0xa09b94;
                Band(p,q,n,cut,top-.61f,coat,40,.29f);
                if(!near)continue;
                Band(p,q,n,7.62f,cut-.13f,0x65625f,40,.11f);
                Band(p,p+u*.135f,n,7.61f,top-.42f,0x777674,41,.34f);
                for(int k=1;k<4;k++) {
                    var v=p+u*(k*.25f*run/bays);
                    Band(v,v+u*.079f,n,cut,top-.65f,0xb2ada6,41,.36f);
                }
            }
            if(near)for(int j=1;j<4;j++)
                Band(a,b,n,7.29f+j*3.37f,7.51f+j*3.37f,0x827e79,41,.381f);
        }
        void Hotel(int k,Vector3 a,Vector3 b,Vector3 n,float lo,float top) {
            bool tall=k==22;
            var center=Between(a,b,.5f);var u=(b-a).normalized;
            float run=(a-b).magnitude;
            if(k==23) {
                Screen(a,b,n,lo,top-.46f,0x263e3e,1.74f,2.71f);
                Band(a,b,n,top-.46f,top,0x4c4841,34);return;
            }
            if(tall) {
                float edge=9.44f;
                Screen(a,b,n,lo,edge,0x304c53,2.51f,2.87f);
                Band(a,b,n,edge,top-.64f,Math.Abs(n.z)>.56f?0x36363a:0x27434a,18);
                Band(a,b,n,top-.64f,top,0x565150,41);
                int bays=run>43?9:2;
                for(int i=0;i<bays;i++) {
                    var p=Between(a,b,(float)i/bays);var q=Between(a,b,(i+1f)/bays);
                    var high=Y(p+n*.76f,edge);
                    var basePt=Y(Between(p,q,.5f)+n*.76f,-.26f);
                    Tube(basePt,high,.73f,0x8e8070,5);
                    Tube(basePt,Y(q+n*.76f,edge),.73f,0x9e8e7e,5);
                    var v=p+u*.93f;
                    Band(p,v,n,edge,top,0x988672,41,.82f);
                    Band(p,p+n*.82f,-u,edge,top,0x66594e,41);
                    Band(v,v+n*.82f,u,edge,top,0x756758,41);
                    if(near) {
                        for(int j=1;j<4;j++) {
                            var m=Between(v,q,j*.25f);
                            Band(m,m+u*.089f,n,edge,top-.64f,0x485756,41,.123f);
                        }
                    }
                }
                if(near)for(int i=1;i<10;i++) {
                    float y=edge+i*(top-edge)/10;
                    Band(a,b,n,y-.39f,y+.29f,0x2d3334,41,.188f);
                }
                return;
            }
            // The Pullman's three inward curves end at solid bronze piers.
            bool solid=center.x<196.4f || center.z<214.3f || center.z>268 ||
                center.x>241&&center.z<226.05f || center.x>245.7f&&center.z>258;
            if(solid) {
                Band(a,b,n,lo,top,0x715744,40);
                if(near)for(float i=.55f;i<run-.16f;i+=1.33f) {
                    var q=a+u*i;
                    Band(q,q+u*.07f,n,lo,top,0x4a3d36,41,.056f);
                }
            } else {
                Band(a,b,n,lo,top-.56f,0x2c4845,18);
                Band(a,b,n,top-.56f,top,0x4f4e47,41);
                if(near) {
                    int bays=Math.Max(1,(int)Math.Round(run/1.68f));
                    for(int j=0;j<bays;j++) {
                        var q=Between(a,b,(float)j/bays);
                        Band(q,q+u*.104f,n,lo,top-.45f,0x766958,41,.134f);
                    }
                    for(int i=1;i<=8;i++) {
                        float y=lo+3.49f*i;
                        Band(a,b,n,y-.34f,y+.19f,0x303a36,41,.109f);
                    }
                }
            }
        }
        void SolarField() {
            // 31 rows of 82 modules, grouped into strings so the distant
            // roof reads as five fields with separate maintenance aisles.
            for(int i=0;i<5;i++) {
                int count=i<2?17:16;
                float x=340.8f+i*42.03f+(i>0?2.41f:0)+(i>1?2.41f:0);
                int rows=near?31:2;
                for(int j=0;j<rows;j++) {
                    float z=76.58f+j*1.982f+(j>15?1.64f:0);
                    if(!near)z=j==0?76.58f:109.93f;
                    var a=V(x,21.64f,z);
                    var b=a+P(count*2.39f,0);
                    var shift=V(0,.37f,near?1.78f:j==0?31.48f:29.48f);
                    Top(a,b,b+shift,a+shift,0x273549,18);
                    if(!near)continue;
                    Rim(a+shift,b+shift,P(0,1),.54f,0x303946);
                    for(int k=1;k<count;k++) {
                        var u=Up(a+P(k*2.39f,0),.035f);
                        Ribbon(u,u+shift,.048f,0x687383);
                    }
                }
            }
        }
        void Station() {
            for(int i=0;i<IslandPiers.Length;i+=2) {
                float x=IslandPiers[i],z=IslandPiers[i+1];
                Tube(V(x,-.42f,z),V(x,6.48f,z),.583f,0xc7c5be,near?8:4);
                if(!near)continue;
                Box(1.98f,1.87f,5.65f,6.18f,Concrete,43,x,z);
                Tube(V(x,1.43f,z),V(x,1.77f,z),.59f,0x49535a,8);
                if(i%6==0) {
                    var p=V(x-2.56f,.52f,z);
                    Deck(p,p+P(1.64f,0),.58f,.13f,Bronze,40);
                    for(int s=0;s<2;s++)
                        Tube(Y(p+P(.14f+1.31f*s,0),0),p+P(.14f+1.31f*s,0),.086f,Iron);
                }
            }
            if(!near)return;
            for(int i=0;i<15;i++) {
                float x=344+i*14;
                Box(1.03f,67.04f,5.47f,6.39f,Concrete,43,x,108.71f);
                for(int j=0;j<3;j++) {
                    var p=V(x-7.7f,6.12f,80.61f+j*14.77f);
                    var q=p+P(13.97f,0);
                    var d=P(0,4.6f);
                    Wall(p,q,q+d,p+d,-Vector3.up,Cedar,40);
                    for(int k=0;k<10;k++){
                        var v=Up(p+P(0,k*.45f),-.12f);
                        Wall(v,v+P(14,0),v+P(14,.119f),v+P(0,.119f),-Vector3.up,0x625244,41);
                    }
                }
                if(i%3==0) {
                    var n=P(1,0);var p=V(x+1,5.23f,100.87f);
                    var w=P(0,3.43f);
                    Band(p-w,p+w,n,4.61f,5.48f,0x2f383e);
                    Nameplate(Up(p+n*.076f,-.41f),n,.41f,"PICK UP",Cream);
                    for(int s=-1;s<=1;s+=2)Tube(p+w*(s*.82f),Up(p+w*(s*.82f),.98f),.047f,Iron);
                }
            }
            for(int i=0;i<4;i++) {
                float z=i==0?79.84f:i==1?92.74f:i==2?107.87f:124.11f;
                float stop=i==0?531.2f:i==3?535.28f:537.37f;
                var a=V(350.01f,.037f,z);var b=V(stop,.037f,z-.3f);
                var rail=P(0,1.5f);
                Ribbon(a,b,3.23f,0xc8c3b7,43);
                for(int s=-1;s<=1;s+=2)Ribbon(Up(a,.019f)+rail*s,Up(b,.019f)+rail*s,.114f,Yellow,42);
                for(int j=0;j<11;j++) {
                    var p=Up(Between(a,b,(j+.5f)/11),5.819f);
                    Tube(p-P(1.09f,0),p+P(1.09f,0),.085f,Cream);
                    Tube(p,Up(p,.54f),.061f,Graphite);
                }
            }
            Crossing(P(350,80.19f),P(348.71f,124.15f));
            for(int j=0;j<4;j++) {
                float z=80.28f+j*14.53f;
                var p=V(353.68f,0,z);
                Tube(p,Up(p,2.61f),.107f,Coal,6);
                Tube(Up(p,2.61f),Up(p,2.96f),.19f,0xff9e34,7);
                for(int s=-1;s<=1;s+=2) {
                    var n=P(s,0);var t=P(0,.58f);
                    Band(p-t,p+t,n,1.19f,2.44f,0x324454,41,.153f);
                    Nameplate(Up(p+n*.22f,1.53f),n,.58f,(j+1).ToString(),Cream);
                }
            }
            Nameplate(V(557.79f,13.31f,111.41f),P(1,0),4.32f,"AKL",Edge);
        }
        void Crossing(Vector3 a,Vector3 b) {
            var n=Normal(b-a);
            int stripes=(int)Math.Round((b-a).magnitude/1.04f);
            for(int j=0;j<stripes;j++) {
                var c=Y(Between(a,b,(j+.5f)/stripes),.072f);
                Ribbon(c-n*1.88f,c+n*1.88f,.417f,0xe6e2d6,42);
            }
        }
        void Forecourt() {
            SolarField();Station();
            // A glass-roofed spine links the terminal and the new car park.
            // The single long unsupported interval passes over the entry lanes.
            for(int j=0;j<14;j++) {
                var p=V(311.38f,5.29f,85.66f+j*9.66f);
                Tube(Y(p,-.26f),p,.161f,Iron,5);
                Tube(Up(p,-1.42f),p-P(2.4f,0),.13f,Iron);
                Tube(Up(p,-1.42f),p+P(2.26f,0),.13f,Iron);
                if(!near)continue;
                int span=j>1&&j<10?6:3;
                for(int k=0;k<4;k++) {
                    var a=Up(p+P(-2.42f,k*2.39f),-.14f);
                    Tube(a,a+P(span+1.39f,0),.091f,Iron);
                }
            }
            for(int i=0;i<7;i++) {
                var p=V(262.3f+i*7.86f,5.36f,101.22f-i*3.78f);
                if(i>=5)p.z=79.65f;
                Tube(Y(p,-.23f),p,.174f,Iron,5);
                Tube(Up(p,-1.26f),p+P(1.29f,1.21f),.121f,Iron);
            }
            Box(14.13f,18.36f,36.78f,40.64f,0x6f665b,40,230,245.44f);
            Box(13.3f,21.35f,42.4f,44.88f,Graphite,40,272.51f,158.38f);
            Deck(V(255.5f,6.03f,138),V(264.7f,6.03f,138),19.22f,.35f,0x576969,18);
            for(int s=-1;s<=1;s+=2)
                Tube(V(257.2f,-.17f,138+s*8.42f),V(257.2f,5.81f,138+s*8.42f),.21f,Graphite,5);
            Nameplate(V(262.21f,11.44f,142),P(-1,0),1.23f,"NOVOTEL",Edge);
            if(!near)return;
            for(int i=0;i<3;i++)Doors(P(372.3f+i*14.1f,41.35f),P(0,-1),0,i);
            for(int j=0;j<5;j++)Equipment(269.01f,121+j*5.89f,42.52f);
        }


        void DomesticCurb(Vector3 a,Vector3 b,int bays,int offset) {
            var d=(b-a)/bays;var n=Normal(d);
            for(int i=0;i<bays;i++) {
                var s=a+d*i;var t=a+d*(i+1);
                float reach=i%4==0?4.27f:3.88f;
                var f=Y(s+n*reach,5.88f);var g=Y(t+n*reach,5.88f);
                var c=Y(s,5.44f);var e=Y(t,5.44f);
                Skin(c,e,g,f,.23f,0xd5d6d5,0xc0bfba);
                Rim(f,g,n,.38f,Alloy);
                Tube(Up(c,-.72f),Up(f,-.19f),.116f,Cap,5);
                if(!near)continue;
                var p=(s+t)*.5f;
                if(i%2==0)Doors(p,n,.04f,offset+i/2,.69f);
                var q=s+n*.49f;
                Tube(Y(q,-.19f),Y(q,5.43f),.234f,0xd0d1ca,6);
                Tube(Y(q,1.27f),Y(q,1.51f),.24f,0x263c47,6);
                Tube(Y(q,1.63f),Y(q,1.83f),.24f,Yellow,6);
                Tube(Up(c,-.38f),Up(f,-.38f),.09f,Cap);
                var axis=d.normalized;
                if(i%3==1) {
                    var mid=Y(p+n*(reach*.85f),5.09f);
                    Band(mid-axis*1.72f,mid+axis*1.72f,n,4.58f,5.24f,0x12506a,41);
                    Nameplate(Up(mid+n*.093f,-.32f),n,.49f,(offset+i/2+1).ToString(),Edge);
                    for(int j=-1;j<=1;j+=2)Tube(mid+axis*j,Up(mid+axis*j,.84f),.04f,Silver);
                }
            }
        }
        void Domestic() {
            // Separate older jet check-in, domestic baggage return and regional walks.
            DomesticCurb(P(683.33f,-308.95f),P(726.75f,-307.56f),5,0);
            DomesticCurb(P(735.55f,-305.1f),P(791.31f,-305.32f),6,2);
            DomesticCurb(P(807.13f,-313.62f),P(993.6f,-315.75f),19,4);
            var front=P(.01145f,1).normalized;
            var a=V(811,9.79f,-313.05f);var b=V(992.23f,9.79f,-315.09f);
            Band(a,b,front,8.59f,10.67f,0xe7e6e0,40);
            Skin(a,b,b-front*1.2f,a-front*1.2f,.12f,Alloy,Stone);
            var badge=V(902.6f,8.88f,-313.94f);
            Nameplate(badge,front,1.63f,"AIR NEW ZEALAND",0x19202a);
            Nameplate(V(759,8.31f,-304.8f),P(.005f,1),1.58f,"JETSTAR",0x252b33);
            var center=V(750.91f,9.21f,-304.84f);
            for(int j=0;j<5;j++) {
                var u=V(Mathf.Sin(Tau*j/5),Mathf.Cos(Tau*j/5),0);
                var v=V(Mathf.Sin(Tau*(j+.5f)/5),Mathf.Cos(Tau*(j+.5f)/5),0);
                var w=V(Mathf.Sin(Tau*(j+1)/5),Mathf.Cos(Tau*(j+1)/5),0);
                Facet(center,center+u*1.31f,center+v*.47f,P(0,1),0xde652c);
                Facet(center,center+v*.47f,center+w*1.31f,P(0,1),0xde652c);
            }
            for(int i=0;i<3;i++) {
                var r=V(845,10.48f,-327.1f-i*11.64f);
                Rooflight(r,r+P(85,-.95f),4.41f,.93f);
            }
            for(int i=0;i<4;i++) {
                var r=V(693.34f+i*24.23f,10.48f,-342);
                Rooflight(r,r+P(0,22.77f),7.54f,1.42f);
            }
            // The continuous weather cover to the satellite, split around
            // two right-angle corners, leaves the aircraft bridge above it.
            CoveredRun(P(644,-276.05f),P(644,-287.13f),3.66f,4.46f,Alloy);
            CoveredRun(P(645.84f,-287.11f),P(652.5f,-287.11f),2.62f,4.55f,Cap);
            CoveredRun(P(652.61f,-288.43f),P(652.61f,-304.35f),2.83f,4.42f,Silver);
            CoveredRun(P(652.65f,-304.39f),P(657.92f,-307.41f),2.97f,4.44f,Cap);
            CoveredRun(P(657.95f,-307.46f),P(682.99f,-307.46f),3.11f,5.34f,Alloy);
            for(int i=0;i<BusShelters.Length;i+=5)
                CoveredRun(P(BusShelters[i],BusShelters[i+1]),P(BusShelters[i+2],BusShelters[i+3]),
                    BusShelters[i+4],3.78f,0xddded9);
            for(int j=0;j<10;j++) {
                var p=P(1048.17f,-247.4f-10.62f*j);
                Tube(Y(p,-.21f),Y(p,5.34f),.315f,Silver,5);
            }
            for(int j=0;j<3;j++) {
                var p=P(1059.26f,-367.23f-10*j);
                Tube(Y(p,-.21f),Y(p,5.34f),.342f,Silver,5);
            }
            if(!near)return;
            Crossing(P(917.6f,-277.8f),P(917.4f,-312));
            Crossing(P(835.8f,-312.8f),P(836.3f,-277.7f));
            Crossing(P(679.1f,-264.4f),P(678.6f,-306.1f));
            for(int j=0;j<12;j++) {
                var p=P(849+j*7.56f,-289.26f);
                if(j%3==0) {
                    Tube(Y(p,-.14f),Y(p,3.73f),.084f,Basalt,6);
                    Tube(Y(p,3.75f),Y(p,4.12f),.178f,0xe48732,6);
                }
                var q=Y(p-P(2.85f,0),.51f);
                Deck(q,q+P(2.93f,0),.64f,.12f,Cedar,40);
                for(int i=0;i<2;i++)Tube(Y(q+P(.3f+i*2.1f,0),0),q+P(.3f+i*2.1f,0),.105f,Iron);
            }
            for(int i=0;i<9;i++)Equipment(835+i*16.26f,-357,10.48f);
            for(int i=0;i<7;i++)Equipment(680+i*18.38f,-317.5f,10.48f);
            for(int i=0;i<5;i++) {
                var t=V(838+i*28.7f,10.53f,-364);
                Ribbon(t,t+P(.55f,47.19f),.155f,0x858d90);
            }
        }


        void Boarding() {
            // Stand lines determine the direction of parked passenger bridges. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                if((Gates[k]>560)!=domestic)continue;
                int mask=(int)Gates[k+4];
                bool arm=(mask&2)!=0,branch=(mask&4)!=0;
                int guard=0xd1d6d5;
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var axis=(b-a).normalized;var side=Normal(axis);
                var width=side*(arm?1.57f:2.03f);
                float lift=domestic?-.42f:a.z>175?.35f:0f;
                bool last=(mask&16)!=0;
                if(!arm&&(mask&32)==0&&(mask&8)!=0&&(a-b).magnitude>6) {
                    var foot=a+axis*1.42f;
                    Tube(Y(foot,-.18f),Y(foot,5.43f+lift),.64f,Stone,5);
                }
                float h=(arm?8.48f:9.53f)+lift,lo=(arm?4.95f:5.17f)+lift;
                var u=Y(a-axis*((mask&8)!=0?1.36f:arm?.91f:.54f),h);var v=Y(b+axis*(arm?.27f:.81f),h);
                if(!near) {
                    Top(u+width,v+width,v-width,u-width,guard,41);
                    for(int s=-1;s<=1;s+=2) {
                        Vector3 x=u+s*width,z=v+s*width;
                        Wall(x,z,Y(z,lo),Y(x,lo),s*side,GlassBlue,16);
                    }
                    Wall(Y(u-width,lo),Y(u+width,lo),Y(v+width,lo),Y(v-width,lo),-Vector3.up,0x7a8080,41);
                    if(last)Wall(v-width,v+width,Y(v+width,lo),Y(v-width,lo),axis,0x51666c,41);
                    if(branch&&(mask&64)==0)Tube(Y(b,-.25f),Y(b,lo+.18f),.71f,Stone);
                    else if(!arm&&(mask&64)==0&&(a-b).magnitude>5.03f)Tube(Y(b,-.25f),Y(b,lo+.18f),.64f,Alloy);
                    continue;
                }
                var ridgeA=Up(u,arm?.18f:.27f);var ridgeB=Up(v,arm?.18f:.27f);
                for(int s=-1;s<=1;s+=2) {
                    Vector3 x=u+s*width,z=v+s*width,n=side*s;
                    Top(x,z,ridgeB,ridgeA,arm?0xd2d4cf:0xb4bcc4,40);
                    Wall(x,z,Y(z,lo),Y(x,lo),n,arm?0xc3c8c8:0x657987,arm?40:16);
                    x+=n*.07f;z+=n*.07f;
                    Wall(x,z,Up(z,-.6f),Up(x,-.6f),n,guard,41);
                    Wall(Y(x,lo),Y(z,lo),Y(z,lo+.63f),Y(x,lo+.63f),n,Cream,41);
                    if(arm) {
                        // Telescoping sleeve and the two joints between sections.
                        var p=Between(x,z,.46f)+n*.08f;
                        var r=z+n*.08f;
                        Wall(Up(p,-.52f),Up(r,-.52f),Y(r,lo+.54f),Y(p,lo+.54f),n,0xc6cacf,40);
                        for(int j=0;j<2;j++) {
                            var o=Between(p,r,j*.52f)+n*.065f;var e=o+axis*.35f;
                            Wall(o,e,Y(e,lo),Y(o,lo),n,guard,41);
                        }
                        Wall(Up(x,-1.08f)+n*.16f,Up(z,-1.08f)+n*.16f,Up(z,-1.34f)+n*.16f,
                            Up(x,-1.34f)+n*.16f,n,0x66757b,41);
                        if((b-a).magnitude>6f) {
                            int grooves=Math.Max(1,(int)((b-a).magnitude/1.12f));
                            for(int j=0;j<grooves;j++){
                                var o=Between(x,z,(j+.5f)/grooves)+n*.172f;
                                Strap(Up(o,-.52f),Y(o,lo+.59f),n,.052f,0x838f96);
                            }
                        }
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
                    if(!last)continue;
                    var stand=Between(a,b,(a-b).magnitude<5?.21f:.78f);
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
                    if(run>18&&(mask&128)==0) {
                        var foot=Between(a,b,.75f);
                        Tube(Y(foot,-.2f),Y(foot,lo+.14f),.66f,Stone,5);
                    }
                    if(!branch&&run>5.03f){
                        if((mask&64)==0)Tube(Y(b,-.14f),Y(b,lo+.3f),.73f,Stone,6);
                        Junction(b,lo-.17f,h+.34f,2.04f,false);
                    }
                    if(branch) {
                        if((mask&64)==0)Tube(Y(b,-.3f),Y(b,lo+.63f),.81f,Stone,5);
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
            -341.780f,273.930f,-341.770f,268.755f,-343.795f,268.715f,-343.805f,243.690f,-330.810f,243.620f,
            -330.810f,249.005f,-301.590f,249.085f,-301.515f,259.425f,-275.265f,259.475f,-275.245f,249.100f,
            -254.880f,248.955f,-254.935f,243.700f,-242.000f,243.810f,-241.980f,248.950f,-212.725f,249.125f,
            -212.710f,259.595f,-175.680f,259.630f,-175.775f,231.420f,-167.870f,231.340f,-167.880f,230.390f,
            -166.805f,230.445f,-166.805f,230.370f,-159.405f,230.370f,-159.405f,230.430f,-153.050f,230.460f,
            -153.040f,231.410f,-86.725f,231.395f,-86.675f,230.370f,-72.880f,230.370f,-72.880f,230.430f,
            -66.840f,230.465f,-66.830f,231.415f,-62.000f,231.430f,-62.000f,252.200f,-51.990f,252.200f,
            -52.160f,262.320f,-62.625f,262.330f,-62.675f,266.790f,-73.145f,266.805f,-73.155f,262.470f,
            -100.160f,262.685f,-100.140f,267.965f,-138.150f,267.845f,-138.225f,272.845f,-189.935f,272.580f,
            -189.945f,268.565f,-246.205f,268.600f,-246.220f,273.155f,-252.925f,273.035f,-252.845f,268.670f,
            -333.295f,268.795f,-333.305f,273.980f,28.445f,178.200f,28.285f,190.375f,23.000f,190.560f,
            23.000f,178.200f,52.995f,178.895f,54.285f,171.895f,51.050f,171.080f,51.050f,167.925f,
            57.610f,144.390f,60.100f,138.580f,60.380f,136.630f,59.655f,134.805f,58.105f,133.590f,
            56.160f,133.305f,54.335f,134.035f,53.115f,135.580f,51.050f,140.400f,51.050f,85.820f,
            13.750f,85.820f,13.910f,85.345f,15.430f,82.555f,97.945f,0.615f,98.085f,-0.360f,
            101.700f,-3.715f,104.730f,-6.805f,133.580f,-27.540f,162.335f,-47.130f,202.115f,-75.440f,
            212.165f,-82.900f,215.345f,-85.875f,224.850f,-89.675f,225.685f,-88.480f,247.165f,-103.500f,
            248.770f,-100.985f,259.165f,-108.270f,260.250f,-106.955f,268.290f,-109.725f,282.080f,-112.365f,
            287.380f,-89.015f,299.495f,-91.605f,311.235f,-38.535f,411.170f,-60.080f,418.430f,-30.425f,
            417.705f,-30.070f,420.110f,-17.255f,431.210f,-1.935f,435.830f,-1.730f,435.855f,6.935f,
            365.180f,4.115f,324.730f,13.190f,312.080f,16.705f,301.180f,20.360f,304.805f,31.800f,
            311.065f,28.795f,314.385f,28.605f,316.190f,35.070f,313.680f,36.675f,309.010f,37.860f,
            310.730f,42.240f,292.175f,49.480f,292.600f,50.395f,268.030f,63.200f,266.770f,60.780f,
            256.250f,67.685f,271.605f,91.370f,268.530f,93.490f,251.950f,70.860f,244.165f,76.505f,
            242.065f,78.710f,259.605f,98.895f,252.360f,105.200f,236.450f,86.355f,208.990f,113.170f,
            205.425f,110.800f,203.965f,113.315f,200.390f,116.450f,195.225f,112.200f,196.430f,109.250f,
            199.145f,106.090f,201.280f,104.615f,191.585f,96.425f,178.460f,114.810f,173.750f,111.885f,
            171.720f,114.595f,167.200f,111.605f,166.640f,112.430f,159.375f,107.320f,152.765f,101.030f,
            148.360f,94.085f,139.440f,109.010f,104.000f,88.435f,85.745f,124.770f,78.405f,121.585f,
            70.910f,140.350f,64.285f,160.090f,58.415f,180.200f,211.915f,92.805f,203.610f,84.665f,
            196.415f,92.645f,205.190f,99.990f,207.300f,96.300f,209.525f,94.155f,299.165f,33.850f,
            294.875f,22.635f,285.270f,26.685f,290.190f,37.580f,292.890f,35.590f,295.945f,34.325f,
            159.440f,-79.750f,172.930f,-76.745f,196.260f,-80.600f,157.960f,-53.345f,129.260f,-33.795f,
            118.820f,-26.290f,120.945f,-29.670f,121.485f,-31.130f,122.870f,-40.380f,122.825f,-41.750f,
            120.575f,-52.110f,120.320f,-53.660f,119.800f,-56.140f,123.140f,-59.480f,118.030f,-64.630f,
            117.980f,-64.865f,117.500f,-66.070f,115.010f,-70.140f,114.460f,-70.840f,35.845f,-149.630f,
            29.855f,-155.210f,15.810f,-167.230f,14.705f,-168.490f,14.015f,-169.660f,13.730f,-170.540f,
            13.620f,-171.685f,13.850f,-247.990f,14.075f,-249.520f,54.375f,-249.550f,54.885f,-248.705f,
            55.015f,-247.690f,55.125f,-230.060f,54.305f,-210.065f,55.140f,-196.590f,55.140f,-184.970f,
            55.370f,-182.195f,55.525f,-181.270f,53.870f,-181.250f,53.925f,-179.260f,57.080f,-176.055f,
            57.440f,-175.290f,58.675f,-173.200f,59.000f,-172.740f,61.270f,-169.985f,126.755f,-105.590f,
            132.975f,-98.985f,136.385f,-94.390f,136.770f,-93.950f,153.095f,-77.820f,154.800f,-76.845f,
            156.770f,-76.860f,158.465f,-77.850f,159.440f,-79.560f,99.825f,-12.785f,103.635f,-39.955f,
            113.330f,-49.660f,115.250f,-40.815f,114.085f,-33.040f,108.120f,-23.550f,653.230f,-308.895f,
            652.195f,-308.220f,650.760f,-309.315f,650.505f,-328.160f,655.025f,-328.235f,655.405f,-343.705f,
            657.710f,-343.760f,657.440f,-351.600f,654.435f,-351.725f,654.355f,-363.015f,657.800f,-362.830f,
            657.600f,-379.370f,679.390f,-379.370f,679.460f,-354.005f,743.785f,-353.650f,785.380f,-356.035f,
            796.860f,-355.870f,818.545f,-375.510f,818.475f,-385.535f,820.320f,-387.545f,826.585f,-387.165f,
            828.250f,-385.095f,827.990f,-367.445f,831.885f,-363.500f,962.430f,-363.760f,962.380f,-365.750f,
            970.300f,-365.800f,970.725f,-353.500f,972.000f,-353.495f,972.000f,-348.400f,994.610f,-348.400f,
            994.610f,-340.000f,1039.425f,-340.000f,1039.345f,-313.690f,1019.075f,-313.895f,1019.115f,-322.055f,
            1001.535f,-321.815f,1001.470f,-315.865f,794.005f,-313.525f,794.220f,-304.925f,792.475f,-305.385f,
            732.265f,-305.150f,731.860f,-307.550f,683.115f,-309.045f,966.100f,-376.965f,965.720f,-391.335f,
            966.100f,-391.340f,645.080f,-256.905f,621.265f,-256.945f,621.195f,-263.905f,623.600f,-263.990f,
            623.625f,-283.250f,627.325f,-283.255f,627.270f,-288.635f,642.100f,-288.565f,642.130f,-270.065f,
            647.855f,-270.025f,647.825f,-263.985f,645.070f,-263.990f,-25.035f,252.020f,-51.980f,251.785f,
            -51.990f,252.200f,-62.000f,252.200f,-62.000f,231.430f,-52.220f,231.455f,-52.285f,243.850f,
            -29.450f,243.810f,13.060f,182.405f,12.135f,85.830f,15.430f,82.555f,13.910f,85.345f,
            13.750f,85.820f,51.050f,85.820f,51.050f,140.400f,53.115f,135.580f,54.335f,134.035f,
            56.160f,133.305f,58.105f,133.590f,59.655f,134.805f,60.380f,136.630f,60.100f,138.580f,
            57.610f,144.390f,51.050f,167.925f,51.050f,171.080f,42.585f,168.945f,40.610f,176.715f,
            28.500f,174.120f,28.445f,178.200f,23.000f,178.200f,23.000f,190.560f,20.765f,190.640f,
            20.655f,186.025f,4.385f,209.720f,5.470f,210.405f,3.225f,213.715f,-16.165f,241.240f,
            -17.055f,240.805f,202.725f,-82.365f,209.515f,-83.540f,215.345f,-85.875f,212.165f,-82.900f,
            202.115f,-75.440f,162.335f,-47.130f,133.580f,-27.540f,104.730f,-6.805f,101.700f,-3.715f,
            98.085f,-0.360f,99.825f,-12.785f,108.120f,-23.550f,114.085f,-33.040f,115.250f,-40.815f,
            113.330f,-49.660f,119.800f,-56.140f,120.320f,-53.660f,120.575f,-52.110f,122.825f,-41.750f,
            122.870f,-40.380f,121.485f,-31.130f,120.945f,-29.670f,118.820f,-26.290f,129.260f,-33.795f,
            157.960f,-53.345f,196.260f,-80.600f,198.250f,-80.925f,199.825f,-78.510f,203.655f,-81.205f,
            97.350f,-135.525f,150.360f,-81.765f,159.440f,-79.750f,159.440f,-79.560f,158.465f,-77.850f,
            156.770f,-76.860f,154.800f,-76.845f,153.095f,-77.820f,136.770f,-93.950f,136.385f,-94.390f,
            132.975f,-98.985f,126.755f,-105.590f,61.270f,-169.985f,59.000f,-172.740f,58.675f,-173.200f,
            57.440f,-175.290f,57.080f,-176.055f,79.810f,-152.960f,81.280f,-154.525f,98.755f,-136.960f,
            55.140f,-196.590f,56.085f,-181.275f,55.525f,-181.270f,55.370f,-182.195f,55.155f,-184.640f,
            54.375f,-249.550f,55.925f,-249.550f,55.125f,-230.060f,55.015f,-247.690f,54.885f,-248.705f,
            12.575f,-214.825f,12.570f,-249.520f,14.075f,-249.520f,13.850f,-247.990f,13.620f,-171.685f,
            13.730f,-170.540f,14.015f,-169.660f,14.705f,-168.490f,15.810f,-167.230f,29.855f,-155.210f,
            35.845f,-149.630f,114.460f,-70.840f,115.010f,-70.140f,117.500f,-66.070f,117.980f,-64.865f,
            118.030f,-64.630f,26.830f,-156.595f,25.670f,-155.665f,11.075f,-169.780f,-76.090f,191.660f,
            -73.035f,193.780f,-72.880f,230.370f,-86.675f,230.370f,-86.670f,230.320f,-80.630f,230.355f,
            -80.520f,191.705f,-162.335f,191.560f,-159.150f,193.745f,-159.405f,230.370f,-166.805f,230.370f,
            -166.790f,191.515f,-238.050f,233.955f,-242.035f,234.055f,-242.000f,243.810f,-254.935f,243.700f,
            -255.165f,221.130f,-242.100f,221.280f,-242.025f,225.805f,-238.105f,225.825f,-327.040f,234.165f,
            -330.805f,233.985f,-330.810f,243.620f,-343.805f,243.690f,-343.810f,221.120f,-330.905f,221.115f,
            -330.920f,225.665f,-327.095f,225.725f,1001.195f,-342.745f,1039.430f,-342.600f,1039.425f,-340.000f,
            994.610f,-340.000f,994.610f,-348.400f,972.000f,-348.400f,972.000f,-353.495f,1047.765f,-353.085f,
            1057.570f,-362.390f,1057.360f,-395.530f,1060.585f,-395.690f,1061.415f,-360.755f,1049.325f,-349.180f,
            1049.470f,-241.975f,1046.940f,-241.950f,1046.195f,-349.055f,994.870f,-348.815f,994.730f,-344.325f,
            1001.020f,-344.165f,966.100f,-391.340f,969.420f,-391.345f,970.300f,-365.800f,966.395f,-365.800f,
            966.100f,-376.965f,53.870f,-181.250f,53.925f,-179.260f,64.660f,-168.350f,12.550f,-168.350f,
            11.075f,-169.780f,12.575f,-214.825f,12.570f,-249.520f,55.925f,-249.550f,54.305f,-210.065f,
            56.085f,-181.275f,150.360f,-81.765f,172.930f,-76.745f,174.275f,-76.970f,180.000f,-72.000f,
            135.000f,-48.000f,100.475f,-17.420f,103.635f,-39.955f,123.140f,-59.480f,26.830f,-156.595f,
            25.670f,-155.665f,12.550f,-168.350f,64.660f,-168.350f,79.810f,-152.960f,81.280f,-154.525f,
            98.755f,-136.960f,97.350f,-135.525f,-333.305f,273.980f,-341.780f,273.940f,-341.770f,268.755f,
            -343.795f,268.715f,-343.800f,249.040f,-301.590f,249.085f,-301.515f,259.425f,-275.265f,259.475f,
            -275.245f,249.100f,-266.565f,249.040f,-227.270f,249.040f,-212.725f,249.125f,-212.710f,259.595f,
            -175.680f,259.630f,-175.775f,231.420f,-167.870f,231.340f,-167.880f,230.390f,-166.805f,230.445f,
            -166.805f,230.370f,-159.405f,230.370f,-159.405f,230.430f,-153.050f,230.460f,-153.040f,231.410f,
            -86.725f,231.395f,-86.675f,230.370f,-72.880f,230.370f,-72.880f,230.430f,-66.840f,230.465f,
            -66.830f,231.415f,-52.220f,231.455f,-52.285f,243.850f,-29.450f,243.810f,-24.750f,237.020f,
            -24.750f,251.620f,-25.035f,252.020f,-51.980f,251.785f,-52.160f,262.320f,-62.625f,262.330f,
            -62.675f,266.790f,-73.145f,266.805f,-73.155f,262.470f,-100.160f,262.685f,-100.140f,267.965f,
            -138.150f,267.845f,-138.225f,272.845f,-189.935f,272.580f,-189.945f,268.565f,-246.205f,268.600f,
            -246.220f,273.155f,-252.925f,273.035f,-252.845f,268.670f,-333.295f,268.795f,-16.165f,241.240f,
            -17.055f,240.805f,-24.750f,251.620f,-24.750f,237.020f,13.060f,182.405f,13.005f,177.000f,
            28.465f,177.000f,28.285f,190.375f,20.765f,190.640f,20.655f,186.025f,4.385f,209.720f,
            5.470f,210.405f,3.225f,213.715f,309.010f,37.860f,310.730f,42.240f,301.000f,46.040f,
            301.000f,-84.810f,311.235f,-38.535f,411.170f,-60.080f,418.430f,-30.425f,417.705f,-30.070f,
            420.110f,-17.255f,431.210f,-1.935f,435.830f,-1.730f,435.855f,6.935f,365.180f,4.115f,
            324.730f,13.190f,312.080f,16.705f,301.180f,20.360f,304.805f,31.800f,311.065f,28.795f,
            314.385f,28.605f,316.190f,35.070f,313.680f,36.675f,148.360f,94.085f,139.440f,109.010f,
            104.000f,88.435f,85.745f,124.770f,80.000f,122.280f,80.000f,18.435f,97.945f,0.615f,
            99.715f,-12.000f,301.000f,-12.000f,301.000f,46.040f,292.175f,49.480f,292.600f,50.395f,
            268.030f,63.200f,266.770f,60.780f,256.250f,67.685f,256.270f,67.715f,251.960f,70.880f,
            244.165f,76.505f,242.065f,78.710f,236.490f,86.405f,236.450f,86.355f,218.705f,103.685f,
            208.555f,95.090f,209.525f,94.155f,211.915f,92.805f,203.610f,84.665f,200.425f,88.200f,
            193.745f,82.540f,174.225f,105.585f,180.965f,111.295f,178.460f,114.810f,173.750f,111.885f,
            171.720f,114.595f,167.200f,111.605f,166.640f,112.430f,159.375f,107.320f,152.765f,101.030f,
            290.190f,37.580f,292.890f,35.590f,295.945f,34.325f,299.165f,33.850f,294.875f,22.635f,
            285.270f,26.685f,52.995f,178.895f,54.285f,171.895f,42.585f,168.945f,40.610f,176.715f,
            28.500f,174.120f,28.465f,177.000f,13.005f,177.000f,12.135f,85.830f,80.000f,18.435f,
            80.000f,122.280f,78.405f,121.585f,70.910f,140.350f,64.285f,160.090f,58.415f,180.200f,
            287.380f,-89.015f,299.495f,-91.605f,301.000f,-84.810f,301.000f,-12.000f,99.715f,-12.000f,
            100.475f,-17.420f,135.000f,-48.000f,180.000f,-72.000f,174.275f,-76.970f,198.250f,-80.925f,
            199.825f,-78.510f,203.655f,-81.205f,202.725f,-82.365f,209.515f,-83.540f,224.850f,-89.675f,
            225.685f,-88.480f,247.165f,-103.500f,248.770f,-100.985f,259.165f,-108.270f,260.250f,-106.955f,
            268.290f,-109.725f,282.080f,-112.365f,653.230f,-308.895f,652.195f,-308.220f,650.760f,-309.315f,
            650.505f,-328.160f,655.025f,-328.235f,655.405f,-343.705f,657.710f,-343.760f,657.440f,-351.600f,
            654.435f,-351.725f,654.355f,-363.015f,657.800f,-362.830f,657.600f,-379.370f,679.390f,-379.370f,
            679.460f,-354.005f,743.785f,-353.650f,785.380f,-356.035f,796.860f,-355.870f,818.545f,-375.510f,
            818.515f,-380.000f,828.175f,-380.000f,827.990f,-367.445f,831.885f,-363.500f,962.430f,-363.760f,
            962.380f,-365.750f,966.395f,-365.760f,966.020f,-380.000f,969.815f,-380.000f,970.725f,-353.500f,
            994.820f,-353.375f,994.820f,-347.210f,994.730f,-344.325f,994.820f,-344.320f,994.820f,-315.790f,
            794.005f,-313.525f,794.220f,-304.925f,792.475f,-305.385f,732.265f,-305.150f,731.860f,-307.550f,
            683.115f,-309.045f,1001.535f,-321.815f,1001.470f,-315.865f,994.820f,-315.790f,994.820f,-340.000f,
            1039.425f,-340.000f,1039.345f,-313.690f,1019.075f,-313.895f,1019.115f,-322.055f,826.585f,-387.165f,
            828.250f,-385.095f,828.160f,-379.000f,818.520f,-379.000f,818.475f,-385.535f,820.320f,-387.545f,
            -76.090f,191.660f,-73.035f,193.780f,-72.880f,230.370f,-86.675f,230.370f,-86.670f,230.320f,
            -80.630f,230.355f,-80.520f,191.705f,-162.335f,191.560f,-159.150f,193.745f,-159.405f,230.370f,
            -166.805f,230.370f,-166.790f,191.515f,-242.035f,234.055f,-241.980f,248.950f,-227.270f,249.040f,
            -266.565f,249.040f,-254.880f,248.955f,-255.165f,221.130f,-242.100f,221.280f,-242.025f,225.805f,
            -238.105f,225.825f,-238.050f,233.955f,-330.805f,233.985f,-330.810f,249.005f,-318.185f,249.040f,
            -343.800f,249.040f,-343.810f,221.120f,-330.905f,221.115f,-330.920f,225.665f,-327.095f,225.725f,
            -327.040f,234.165f,1001.195f,-342.745f,1039.430f,-342.600f,1039.425f,-340.000f,994.820f,-340.000f,
            994.820f,-344.320f,1001.020f,-344.165f,1046.195f,-349.055f,994.870f,-348.815f,994.820f,-347.210f,
            994.820f,-353.375f,1047.765f,-353.085f,1057.570f,-362.390f,1057.360f,-395.530f,1060.585f,-395.690f,
            1061.415f,-360.755f,1049.325f,-349.180f,1049.470f,-241.975f,1046.940f,-241.950f,965.720f,-391.335f,
            969.420f,-391.345f,969.815f,-380.000f,966.020f,-380.000f,377.910f,-83.790f,304.870f,-67.555f,
            299.545f,-91.635f,299.485f,-91.660f,287.420f,-89.080f,282.140f,-112.355f,367.340f,-131.310f,
            361.315f,143.920f,335.245f,143.180f,335.475f,133.725f,335.395f,116.685f,335.000f,102.510f,
            335.375f,84.395f,335.210f,80.655f,335.220f,76.475f,335.385f,69.490f,346.825f,69.380f,
            351.535f,57.385f,365.555f,57.560f,415.645f,57.610f,441.335f,57.760f,481.295f,57.605f,
            492.790f,73.700f,558.160f,73.040f,558.030f,77.930f,557.095f,86.545f,557.025f,116.585f,
            556.180f,143.210f,466.655f,143.575f,308.855f,83.950f,301.585f,82.885f,260.120f,104.150f,
            258.955f,101.745f,275.515f,90.930f,300.440f,77.795f,313.350f,77.345f,335.220f,76.475f,
            335.210f,80.655f,335.375f,84.395f,313.715f,85.100f,313.680f,103.365f,317.965f,103.370f,
            317.970f,180.170f,313.385f,180.165f,313.400f,208.810f,317.310f,208.805f,317.320f,214.825f,
            308.915f,214.825f,263.310f,114.275f,281.280f,114.240f,281.390f,184.540f,263.440f,184.565f,
            220.405f,253.995f,218.460f,247.020f,214.680f,241.500f,210.580f,238.740f,190.765f,235.960f,
            191.105f,227.985f,193.785f,227.840f,194.370f,221.050f,195.740f,219.120f,193.090f,217.010f,
            199.705f,211.380f,202.290f,213.405f,210.335f,218.795f,214.605f,220.310f,218.350f,220.700f,
            223.480f,220.025f,227.090f,218.430f,234.630f,210.925f,239.930f,216.110f,239.280f,217.095f,
            241.865f,219.195f,243.245f,218.540f,247.580f,224.985f,243.925f,228.525f,241.265f,232.140f,
            242.425f,236.030f,242.700f,238.615f,242.650f,241.820f,241.495f,244.360f,239.885f,246.690f,
            239.725f,248.135f,249.475f,263.345f,244.175f,269.875f,242.500f,270.030f,242.370f,272.405f,
            241.145f,272.450f,241.420f,274.085f,239.670f,274.510f,238.935f,271.015f,231.520f,271.380f,
            230.855f,267.445f,225.830f,267.415f,225.820f,270.030f,221.545f,269.810f,221.340f,263.060f,
            365.555f,57.560f,365.565f,41.375f,415.655f,41.410f,415.645f,57.610f,256.270f,67.715f,
            271.605f,91.370f,268.530f,93.490f,251.960f,70.880f,242.080f,78.720f,259.605f,98.895f,
            252.360f,105.200f,236.490f,86.405f,191.700f,218.550f,199.660f,211.400f,203.455f,214.585f,
            207.180f,217.050f,210.845f,218.795f,214.440f,219.825f,217.970f,220.135f,221.435f,219.730f,
            224.835f,218.605f,228.170f,216.760f,231.435f,214.200f,234.640f,210.920f,241.490f,217.880f,
            247.550f,224.980f,244.665f,228.115f,242.465f,231.400f,240.945f,234.840f,240.115f,238.435f,
            239.965f,242.185f,240.500f,246.090f,241.720f,250.145f,243.625f,254.355f,246.215f,258.720f,
            249.490f,263.240f,244.120f,269.840f,221.490f,269.640f,221.550f,263.350f,220.920f,257.715f,
            219.590f,252.725f,217.565f,248.390f,214.845f,244.705f,211.430f,241.665f,207.320f,239.280f,
            202.510f,237.545f,197.010f,236.465f,190.810f,236.030f,174.225f,105.585f,193.745f,82.540f,
            200.425f,88.200f,196.415f,92.645f,205.190f,99.990f,207.300f,96.300f,208.555f,95.090f,
            218.705f,103.685f,208.990f,113.170f,205.425f,110.800f,203.965f,113.315f,200.390f,116.450f,
            195.225f,112.200f,196.430f,109.250f,199.145f,106.090f,201.280f,104.615f,191.585f,96.425f,
            180.965f,111.295f,
        };
        static readonly int[] Partitions={
            0,0,0,1,0,150,0,52,1,2,150,156,
            0,56,2,5,156,474,0,160,5,6,474,627,
            0,213,6,7,627,639,1,219,7,8,639,765,
            1,263,8,9,765,768,2,266,9,10,768,798,
            3,278,10,11,798,906,3,316,11,12,906,987,
            3,345,12,13,987,1041,3,365,13,14,1041,1050,
            3,370,14,15,1050,1059,3,375,15,16,1059,1110,
            3,394,16,17,1110,1125,3,401,17,18,1125,1134,
            3,406,18,19,1134,1152,3,414,19,20,1152,1170,
            4,422,20,21,1170,1221,4,441,21,22,1221,1230,
            6,446,22,23,1230,1254,7,456,23,24,1254,1296,
            8,472,24,25,1296,1446,9,524,25,26,1446,1479,
            10,537,26,27,1479,1536,11,558,27,29,1536,1665,
            12,601,29,30,1665,1701,12,615,30,31,1701,1761,
            13,637,31,32,1761,1872,14,676,32,33,1872,1890,
            15,684,33,34,1890,1902,16,690,34,35,1902,1917,
            16,697,35,36,1917,1926,17,702,36,37,1926,1950,
            17,712,37,38,1950,1971,18,721,38,39,1971,1983,
            18,727,39,40,1983,2013,18,739,40,41,2013,2019,
            19,743,41,42,2019,2034,20,750,42,43,2034,2094,
            21,772,43,44,2094,2145,22,791,44,45,2145,2151,
            23,795,45,46,2151,2280,24,840,46,47,2280,2286,
            25,844,47,48,2286,2292,25,848,48,49,2292,2298,
            26,852,49,50,2298,2400,27,888,50,51,2400,2448,
        };
        static readonly int[] Ends={
            52,56,148,154,160,213,219,263,266,278,316,345,365,370,375,
            394,401,406,414,422,441,446,456,472,524,537,558,595,601,615,
            637,676,684,690,697,702,712,721,727,739,743,750,772,791,795,
            840,844,848,852,888,906,
        };
        static readonly int[] Index={
            0,51,50,49,48,47,16,44,43,42,41,40,39,38,37,33,35,34,
            33,32,31,31,30,29,29,28,27,25,24,23,23,22,21,20,19,18,
            18,17,16,15,14,13,10,12,11,10,9,8,7,6,5,5,4,3,
            3,2,1,1,0,50,49,47,46,16,43,42,39,37,36,35,33,36,
            33,31,29,29,27,26,20,23,21,23,16,25,12,10,13,5,3,1,
            15,45,16,25,42,40,33,39,36,39,33,29,18,23,20,49,10,8,
            50,5,1,45,15,46,44,16,45,26,39,29,16,23,18,46,10,49,
            5,50,7,13,46,15,39,26,40,42,25,16,49,7,50,25,40,26,
            7,49,8,10,46,13,53,55,54,55,53,52,57,147,146,144,143,142,
            142,141,140,134,138,136,138,137,136,136,135,134,134,133,132,140,150,149,
            148,153,152,131,150,132,126,129,127,129,128,127,130,125,131,148,124,123,
            123,122,121,118,117,116,111,113,112,154,110,109,105,108,107,107,106,105,
            97,99,98,95,94,93,92,91,90,88,90,89,111,159,158,87,90,88,
            87,86,85,85,84,83,83,82,81,140,76,75,75,74,73,70,72,71,
            72,70,69,69,68,67,146,59,57,59,58,57,147,57,56,138,132,139,
            138,134,132,124,152,151,150,131,151,129,126,130,123,121,120,118,116,115,
            113,111,114,108,105,109,99,97,100,100,93,92,83,92,90,111,158,157,
            85,90,87,90,85,83,83,81,80,76,140,77,72,69,73,69,67,66,
            59,146,60,60,146,145,139,132,140,125,151,131,125,130,126,149,123,120,
            114,156,115,154,109,104,109,105,104,100,97,96,100,92,101,92,156,155,
            92,83,156,83,80,79,77,149,78,144,65,64,69,66,65,60,145,61,
            150,140,132,124,151,125,149,120,119,110,154,111,95,100,96,79,156,83,
            156,79,78,144,64,63,62,61,145,77,140,149,152,124,148,159,111,154,
            93,100,95,73,140,75,65,144,69,63,62,145,123,149,148,111,157,114,
            101,92,102,142,69,144,63,145,144,78,118,115,103,102,92,69,142,73,
            103,92,155,140,73,142,104,103,155,118,78,149,104,155,154,118,149,119,
            156,114,157,78,115,156,178,205,204,200,199,198,197,196,195,185,193,192,
            186,190,188,190,189,188,188,187,186,183,185,184,185,183,182,200,180,201,
            175,174,173,173,172,171,173,170,169,166,165,164,161,163,162,161,160,212,
            201,179,202,180,200,198,197,195,194,190,186,191,192,186,185,185,182,181,
            176,175,173,170,173,171,167,166,164,211,163,161,161,212,211,202,179,203,
            185,181,198,193,197,194,186,192,191,206,178,207,208,163,209,164,169,168,
            168,167,164,210,163,211,185,197,193,163,169,164,209,163,210,185,198,197,
            169,163,173,180,198,181,163,208,173,179,201,180,173,208,176,203,179,204,
            207,176,208,178,204,179,176,207,177,205,178,206,177,207,178,214,217,216,
            214,216,215,218,214,213,217,214,218,261,260,259,259,258,257,248,255,250,
            254,253,252,254,251,250,250,249,248,248,247,246,243,245,244,237,240,239,
            239,238,237,257,234,233,229,231,230,229,228,227,225,224,223,223,222,221,
            221,220,219,261,259,257,251,254,252,245,243,246,236,240,237,231,229,232,
            229,227,226,223,221,219,233,261,257,255,254,250,246,243,248,240,236,241,
            232,229,226,262,223,219,232,262,261,255,248,256,248,243,242,235,241,236,
            225,232,226,232,223,262,256,248,257,241,235,242,223,232,225,242,257,248,
            257,242,235,261,233,232,234,257,235,263,265,264,277,276,275,271,273,272,
            271,270,269,269,268,267,269,266,277,277,275,274,273,271,274,266,269,267,
            269,274,271,274,269,277,315,314,313,313,312,311,310,309,308,307,306,305,
            305,304,303,303,302,301,293,298,296,298,297,296,296,295,294,299,293,292,
            292,291,290,289,288,287,284,283,282,279,281,280,285,278,315,285,313,311,
            310,308,307,292,301,300,298,293,299,293,296,294,290,289,287,281,284,282,
            286,310,307,301,292,303,299,292,300,292,290,287,281,279,284,310,286,311,
            303,292,305,305,287,286,285,284,279,287,305,292,311,286,285,278,285,279,
            305,286,307,313,285,315,343,342,341,322,339,338,328,337,336,329,335,334,
            330,332,331,334,330,329,324,326,325,338,327,323,319,317,320,317,319,318,
            317,316,344,321,341,340,328,336,335,330,333,332,323,326,324,344,320,317,
            320,344,343,322,340,339,330,334,333,335,329,328,326,323,327,341,320,343,
            320,341,321,337,328,338,321,340,322,327,338,328,322,338,323,362,364,363,
            359,361,360,361,359,358,345,357,356,355,354,353,347,352,351,347,350,349,
            349,348,347,364,362,345,357,361,358,352,346,353,350,347,351,361,357,362,
            353,346,355,352,347,346,362,357,345,355,346,356,346,345,356,366,369,368,
            368,367,366,369,366,365,373,372,371,371,370,374,374,373,371,383,392,391,
            388,390,389,390,388,387,390,386,385,392,383,393,378,377,376,386,390,387,
            375,378,376,390,385,391,378,375,379,384,391,385,379,375,393,383,391,384,
            380,379,393,393,383,382,381,380,393,393,382,381,395,400,399,399,398,397,
            400,395,394,399,397,396,395,399,396,402,405,404,404,403,402,405,402,401,
            406,413,412,412,411,410,407,409,408,407,406,412,409,407,410,407,412,410,
            415,421,420,420,419,418,415,417,416,421,415,414,415,418,417,418,415,420,
            422,440,439,437,436,435,430,432,431,426,428,427,422,424,423,437,435,434,
            432,430,433,424,422,425,429,437,434,434,433,430,425,422,439,434,430,429,
            426,425,439,437,429,438,426,439,438,428,438,429,428,426,438,443,445,444,
            445,443,442,445,442,441,446,455,454,451,453,452,446,449,447,449,448,447,
            453,451,454,449,446,450,454,451,446,450,446,451,468,470,469,464,467,466,
            466,465,464,460,462,461,457,459,458,470,468,471,467,464,468,462,460,463,
            459,457,460,464,471,468,471,464,463,456,460,457,471,463,456,460,456,463,
            522,521,520,485,517,516,515,514,513,512,511,510,509,508,507,503,506,505,
            505,504,503,502,501,500,500,499,498,498,497,496,494,493,492,492,491,490,
            489,488,487,487,486,485,484,483,482,479,481,480,523,477,476,476,475,474,
            523,473,472,522,520,519,485,516,515,512,510,509,506,503,507,512,500,498,
            498,496,495,489,492,490,492,485,494,522,481,479,523,476,474,473,523,474,
            484,518,485,494,515,513,502,509,507,507,503,502,512,498,495,487,492,489,
            519,481,522,477,523,478,518,484,519,517,485,518,500,509,502,509,500,512,
            485,492,487,522,478,523,482,519,484,512,495,513,515,494,485,478,522,479,
            494,513,495,481,519,482,534,536,535,533,532,531,533,530,529,525,527,526,
            536,525,524,530,533,531,536,527,525,527,536,534,533,529,528,527,534,528,
            534,533,528,554,557,556,556,555,554,546,548,547,544,543,542,539,538,537,
            557,554,537,548,546,549,549,542,541,553,537,554,549,546,545,549,541,550,
            537,553,539,544,549,545,539,553,552,542,549,544,540,539,552,550,541,551,
            541,540,552,552,551,541,586,591,589,593,592,591,591,590,589,589,588,587,
            585,584,583,579,581,580,582,579,578,578,577,576,572,574,573,568,571,570,
            567,597,596,571,595,600,570,569,568,585,565,564,560,563,562,562,561,560,
            560,559,558,591,586,593,586,589,587,581,579,582,585,572,600,572,571,600,
            567,595,568,571,568,595,563,560,564,593,586,594,583,582,578,572,585,574,
            595,567,596,558,564,560,594,586,558,576,583,578,583,574,585,597,567,598,
            585,564,558,558,586,585,575,583,576,598,567,566,565,585,600,574,583,575,
            599,598,566,565,600,566,600,599,566,602,614,613,611,610,609,605,608,607,
            607,606,605,605,604,603,614,602,601,608,611,609,603,608,605,603,602,613,
            611,608,612,612,608,603,612,603,613,615,636,635,634,633,632,632,631,630,
            630,629,628,628,627,626,622,624,623,619,621,620,621,619,618,615,617,616,
            615,635,634,615,632,630,625,628,626,624,622,625,621,618,622,617,615,618,
            632,615,634,618,628,625,625,622,618,618,615,630,628,618,630,674,673,672,
            672,671,670,667,669,668,664,666,665,661,663,662,661,660,659,654,656,655,
            670,652,651,647,649,648,647,646,645,643,642,641,641,640,639,639,638,637,
            674,672,670,664,669,667,666,664,667,663,661,664,656,654,657,649,647,650,
            647,645,644,641,639,637,651,674,670,658,669,664,664,661,659,653,657,654,
            650,647,644,675,641,637,650,675,674,658,664,659,657,653,658,643,650,644,
            650,641,675,669,658,670,641,650,643,670,658,653,674,651,650,652,670,653,
            683,682,681,683,680,679,676,678,677,680,683,681,678,676,679,676,683,679,
            684,689,688,685,687,686,688,685,684,687,685,688,691,696,695,695,694,693,
            696,691,690,695,693,692,691,695,692,698,701,700,700,699,698,701,698,697,
            709,711,710,709,708,707,703,705,704,711,709,702,702,707,706,705,703,706,
            707,702,709,706,703,702,712,720,719,718,717,716,715,714,713,712,719,718,
            712,716,715,715,713,712,716,712,718,721,726,725,721,723,722,721,725,724,
            723,721,724,727,738,737,732,734,733,730,729,728,727,737,736,734,732,735,
            727,730,728,731,727,736,736,735,732,730,727,731,736,732,731,740,742,741,
            742,740,739,745,748,746,748,747,746,745,744,743,748,745,749,749,745,743,
            769,771,770,765,769,768,765,767,766,765,764,763,759,754,761,761,760,759,
            759,758,757,759,756,755,750,754,753,752,751,750,769,765,771,767,765,768,
            771,763,762,756,759,757,750,753,752,762,750,771,750,761,754,754,759,755,
            761,750,762,763,771,765,787,789,788,783,785,784,782,781,780,780,779,778,
            773,777,776,776,775,774,789,787,790,785,783,786,782,780,778,776,774,773,
            786,790,787,772,782,778,772,777,773,790,786,772,782,772,783,777,772,778,
            783,772,786,792,794,793,794,792,791,836,838,837,835,834,833,830,832,831,
            830,829,828,828,827,826,821,823,822,824,821,820,815,817,816,814,813,812,
            803,805,804,803,802,801,801,800,799,838,836,839,832,830,833,828,826,825,
            821,824,823,817,815,818,814,812,811,805,803,806,801,799,798,835,839,836,
            833,830,828,796,819,797,818,815,819,819,814,811,806,803,807,807,798,808,
            839,835,795,835,833,828,810,819,811,814,819,815,801,807,803,809,798,797,
            825,795,835,835,828,825,797,819,810,798,807,801,795,825,796,797,810,809,
            808,798,809,824,796,825,819,796,820,820,796,824,840,843,842,842,841,840,
            845,847,846,847,845,844,849,851,850,851,849,848,852,887,886,878,877,876,
            876,875,874,866,865,864,864,863,862,854,853,852,855,886,885,873,878,876,
            876,874,873,867,866,864,864,862,861,855,854,852,856,885,884,878,873,879,
            879,873,872,861,867,864,867,861,860,886,855,852,857,884,883,879,872,880,
            881,871,870,867,860,868,868,860,859,885,856,855,859,883,882,871,881,880,
            868,859,869,884,857,856,869,881,870,882,869,859,883,858,857,881,869,882,
            883,859,858,871,880,872,888,905,904,898,901,899,901,900,899,902,897,903,
            897,896,895,895,894,893,891,890,889,889,888,904,901,898,902,892,895,893,
            891,889,904,897,902,898,895,892,897,903,891,904,903,897,892,891,903,892,
        };
        // Building-only clearance rectangles. Bearing is clockwise from north.
        public static readonly float[] ExtraMasks={
            220.333f,176.853f,87.029f,223.621f,70.882f,
            81.021f,120.969f,31.356f,76.457f,73.150f,
            74.731f,190.767f,9.609f,107.337f,161.004f,
            39.803f,166.027f,18.477f,70.806f,161.078f,
            -40.145f,237.404f,64.157f,58.862f,71.725f,
            174.979f,-49.146f,49.192f,87.795f,83.521f,
            184.159f,110.106f,16.710f,50.603f,70.942f,
            767.950f,-30.773f,2.559f,100.306f,70.844f,
            826.843f,-35.149f,2.293f,29.604f,71.274f,
            773.117f,-45.801f,2.679f,99.535f,70.669f,
            587.177f,-119.965f,2.317f,20.303f,71.357f,
            584.451f,-111.692f,2.429f,20.843f,70.777f,
            580.871f,-101.371f,2.368f,20.540f,71.114f,
            742.909f,-64.048f,2.293f,35.538f,71.297f,
            747.722f,-69.858f,2.283f,35.534f,71.297f,
            550.310f,-131.387f,19.814f,53.177f,109.812f,
        };
        static readonly float[] Gates={
            651.361f,-308.914f,634.678f,-295.018f,12, // w1204349982
            634.678f,-295.018f,634.751f,-303.400f,18, // w1204349982
            650.512f,-327.287f,634.872f,-335.223f,12, // w1204349983
            634.872f,-335.223f,634.974f,-343.826f,18, // w1204349983
            657.733f,-368.084f,645.433f,-367.863f,8, // w1204349984
            645.433f,-367.863f,645.179f,-371.055f,4, // w1204349984
            645.179f,-371.055f,631.322f,-377.807f,2, // w1204349984
            631.322f,-377.807f,631.257f,-381.064f,18, // w1204349984
            679.423f,-366.222f,688.404f,-366.250f,12, // w1204349985
            688.404f,-366.250f,681.049f,-389.736f,2, // w1204349985
            681.049f,-389.736f,684.641f,-390.974f,18, // w1204349985
            701.503f,-353.803f,701.280f,-372.554f,136, // w1204349986
            701.280f,-372.554f,703.966f,-372.740f,4, // w1204349986
            703.966f,-372.740f,726.680f,-396.753f,18, // w1204349986
            742.228f,-353.669f,741.846f,-372.577f,136, // w1204349987
            741.846f,-372.577f,745.040f,-372.515f,4, // w1204349987
            745.040f,-372.515f,758.825f,-391.440f,2, // w1204349987
            758.825f,-391.440f,761.798f,-391.407f,18, // w1204349987
            785.406f,-356.039f,785.278f,-374.823f,136, // w1204349994
            785.278f,-374.823f,787.996f,-374.914f,4, // w1204349994
            787.996f,-374.914f,802.136f,-393.116f,2, // w1204349994
            802.136f,-393.116f,804.761f,-393.174f,18, // w1204349994
            828.118f,-374.256f,846.207f,-374.251f,12, // w1204349995
            846.207f,-374.251f,878.749f,-383.564f,2, // w1204349995
            878.749f,-383.564f,881.451f,-382.169f,18, // w1204349995
            828.037f,-379.450f,840.242f,-379.638f,12, // w1204349996
            840.242f,-379.638f,840.175f,-389.346f,2, // w1204349996
            840.175f,-389.346f,848.494f,-389.146f,18, // w1204349996
            145.075f,-87.553f,150.115f,-92.570f,236, // w1204350001
            150.115f,-92.570f,166.631f,-104.186f,18, // w1204350001
            99.573f,-133.369f,105.147f,-138.676f,236, // w1204350002
            105.147f,-138.676f,111.835f,-149.654f,2, // w1204350002
            111.835f,-149.654f,114.951f,-147.979f,18, // w1204350002
            54.326f,-210.077f,65.331f,-210.063f,172, // w1204350003
            65.331f,-210.063f,79.638f,-196.484f,18, // w1204350003
            50.534f,-249.606f,49.016f,-261.987f,172, // w1204350004
            49.016f,-261.987f,62.887f,-266.240f,2, // w1204350004
            62.887f,-266.240f,66.059f,-265.324f,18, // w1204350004
            18.117f,-249.452f,16.927f,-251.369f,232, // w1204350005
            16.927f,-251.369f,17.094f,-262.850f,36, // w1204350005
            17.094f,-262.850f,29.212f,-271.576f,18, // w1204350005
            12.494f,-245.573f,2.594f,-245.757f,40, // w1204350006
            2.594f,-245.757f,2.331f,-262.167f,196, // w1204350006
            2.331f,-262.167f,14.339f,-275.509f,18, // w1204350006
            12.582f,-214.800f,0.367f,-215.561f,44, // w1204350007
            0.367f,-215.561f,-10.487f,-225.570f,2, // w1204350007
            -10.487f,-225.570f,-9.261f,-229.377f,18, // w1204350007
            11.117f,-171.941f,-1.402f,-165.299f,40, // w1204350008
            -1.402f,-165.299f,-5.004f,-168.076f,4, // w1204350008
            -5.004f,-168.076f,-12.817f,-174.480f,2, // w1204350008
            -12.817f,-174.480f,-13.127f,-176.912f,18, // w1204350008
            32.689f,-150.750f,26.022f,-147.076f,236, // w1204350009
            26.022f,-147.076f,8.659f,-137.918f,2, // w1204350009
            8.659f,-137.918f,6.834f,-140.144f,18, // w1204350009
            77.853f,-105.288f,71.852f,-101.526f,236, // w1204350010
            71.852f,-101.526f,58.254f,-92.185f,2, // w1204350010
            58.254f,-92.185f,56.314f,-93.208f,18, // w1204350010
            121.271f,-61.623f,110.389f,-52.688f,140, // w1204350011
            110.389f,-52.688f,96.448f,-42.806f,2, // w1204350011
            96.448f,-42.806f,93.873f,-44.139f,18, // w1204350011
            -72.924f,205.632f,-50.966f,206.736f,10, // w1204350012
            -50.966f,206.736f,-47.520f,206.606f,18, // w1204350012
            -73.894f,193.229f,-73.304f,192.179f,12, // w1204350013
            -73.304f,192.179f,-51.515f,195.246f,18, // w1204350013
            -159.208f,205.431f,-138.172f,206.007f,26, // w1204350014
            -160.610f,192.835f,-158.782f,192.311f,12, // w1204350015
            -158.782f,192.311f,-137.374f,195.191f,18, // w1204350015
            -249.672f,221.278f,-244.457f,196.210f,26, // w1204350016
            -242.022f,223.334f,-240.666f,222.972f,12, // w1204350017
            -240.666f,222.972f,-230.741f,210.031f,2, // w1204350017
            -230.741f,210.031f,-229.274f,208.151f,18, // w1204350017
            -330.908f,223.077f,-329.392f,222.872f,12, // w1204350018
            -329.392f,222.872f,-318.509f,210.870f,2, // w1204350018
            -318.509f,210.870f,-316.446f,208.572f,18, // w1204350018
            -338.434f,221.108f,-333.685f,196.835f,26, // w1204350019
        };
        static readonly float[] BusShelters={
            946.509f,-273.833f,846.713f,-274.071f,2.049f,936.316f,-297.208f,965.410f,-297.357f,1.783f,
            946.111f,-289.575f,847.087f,-290.113f,2.169f,686.744f,-299.295f,706.537f,-299.426f,1.807f,
            706.926f,-290.615f,686.593f,-290.687f,1.919f,706.753f,-279.750f,686.723f,-279.703f,1.858f,
            879.607f,-297.347f,844.579f,-297.153f,1.783f,882.262f,-304.408f,847.238f,-304.214f,1.773f,
        };
        static readonly float[] IslandPiers={
            344.000f,76.850f,344.000f,95.200f,344.000f,110.760f,344.000f,126.640f,344.000f,141.300f,
            358.000f,76.850f,358.000f,95.200f,358.000f,110.760f,358.000f,126.640f,358.000f,141.300f,
            372.000f,76.850f,372.000f,95.200f,372.000f,110.760f,372.000f,126.640f,372.000f,141.300f,
            386.000f,76.850f,386.000f,95.200f,386.000f,110.760f,386.000f,126.640f,386.000f,141.300f,
            400.000f,76.850f,400.000f,95.200f,400.000f,110.760f,400.000f,126.640f,400.000f,141.300f,
            414.000f,76.850f,414.000f,95.200f,414.000f,110.760f,414.000f,126.640f,414.000f,141.300f,
            428.000f,76.850f,428.000f,95.200f,428.000f,110.760f,428.000f,126.640f,428.000f,141.300f,
            442.000f,76.850f,442.000f,95.200f,442.000f,110.760f,442.000f,126.640f,442.000f,141.300f,
            456.000f,76.850f,456.000f,95.200f,456.000f,110.760f,456.000f,126.640f,456.000f,141.300f,
            470.000f,76.850f,470.000f,95.200f,470.000f,110.760f,470.000f,126.640f,470.000f,141.300f,
            484.000f,76.850f,484.000f,95.200f,484.000f,126.640f,484.000f,141.300f,498.000f,76.850f,
            498.000f,95.200f,498.000f,126.640f,498.000f,141.300f,512.000f,76.850f,512.000f,95.200f,
            512.000f,126.640f,512.000f,141.300f,526.000f,76.850f,526.000f,95.200f,526.000f,126.640f,
            526.000f,141.300f,540.000f,76.850f,540.000f,95.200f,540.000f,110.760f,540.000f,141.300f,
            554.000f,76.850f,554.000f,95.200f,554.000f,110.760f,554.000f,126.640f,554.000f,141.300f,
        };
        static readonly float[] AirPiers={
            20.000f,90.000f,20.000f,107.000f,20.000f,124.000f,20.000f,141.000f,20.000f,158.000f,
            20.000f,175.000f,43.000f,90.000f,43.000f,107.000f,43.000f,124.000f,43.000f,141.000f,
            43.000f,158.000f,-21.000f,238.000f,-38.000f,248.000f,-54.000f,248.000f,-77.000f,211.000f,
            -77.000f,193.000f,-163.000f,210.000f,-163.000f,193.000f,-248.000f,228.000f,-337.000f,228.000f,
            17.000f,182.000f,
        };

    }
}
