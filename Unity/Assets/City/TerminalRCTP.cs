using System;
using UnityEngine;

namespace ReCivil
{
    // Taiwan Taoyuan. The longitudinal axis is 40.73864 degrees north of east.
    // Outline and passenger bridge survey © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalRCTP : Form
    {
        public const double Lat=25.0773148, Lon=121.2321985;
        const float Spin=.711023391f, Tau=6.28318530718f;
        const int Cream=0xdfdfd9,Alloy=0xc5c9cb,Stone=0xb9b7af,GlassBlue=0x385962;
        const int Roof=0x9b9faa,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x3b6978,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xe6b548;
        const float Degree=Tau/360f;
        readonly bool near;
        readonly float cr,sr;
        TerminalRCTP(Batch target,Vector3 position,float radians,bool detail) : base(target,position,radians+Spin) {
            near=detail;
            cr=Mathf.Cos(Spin+radians);sr=Mathf.Sin(Spin+radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalRCTP(target,origin,radians,detail);
            form.Shells();
            form.Catenary();
            form.SpaceFrame();
            form.RollingRoof();
            form.Tower();
            form.Boarding();
            form.Approaches();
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
        // This test intentionally skips upper-level walks, the forecourt, paved stands
        // and garages. Their coverage needs different treatment from the floor plate.
        public static bool Covers(float east,float north) {
            float c=Mathf.Cos(Spin),s=Mathf.Sin(Spin),x=east*c+north*s;
            north=north*c-east*s;east=x;
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                int k=Partitions[shape];if(k>6 && k!=21 || k==1 && east< -64.1f)continue;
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
        static readonly float[] Slab={7.65f,20.18f,14.67f,14.67f,15.43f,15.43f,19.17f,14.24f,14.24f,
            21.17f,21.17f,7.53f,10.12f,10.12f,8.6f,8.6f,21.24f,17.26f,21.24f,18.23f,18.23f,16.15f,19.87f,18.03f,-.014f,18.91f};
        static float Floor(int k) {
            return k==7||k==8?7.54f:k==9||k==10?5.71f:k==16||k==18?15.37f:
                k==17?14.63f:k==19||k==20?15.41f:k==22?15.91f:-1.25f;
        }
        void Shells() {
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                int k=Partitions[shape],first=Partitions[shape+1];
                float y=Slab[k],lo=Floor(k);
                int colour=k==24?0xababa5:k==1?0x909b9f:k==6?0xc6caca:k==21?0x868b8d:k==12||k==13?0x758475:
                    k>=16&&k<=18?0xb0a897:0xa9afb0;
                for(int j=Partitions[shape+4];j<Partitions[shape+5];j+=3) {
                    var a=Point(Index[j]);var b=Point(Index[j+1]);var c=Point(Index[j+2]);
                    Tri(Y(a,y),Y(b,y),Y(c,y),colour,k==24?43:40);
                    if(lo>0) {
                        if(Cross(b-a,c-a)<0)m.Tri(At(Y(a,lo)),At(Y(b,lo)),At(Y(c,lo)),0x777f83,42);
                        else m.Tri(At(Y(a,lo)),At(Y(c,lo)),At(Y(b,lo)),0x777f83,42);
                    }
                }
                if(k==24)continue;
                for(int ring=Partitions[shape+2];ring<Partitions[shape+3];ring++) {
                    int end=Ends[ring];var a=Point(end-1);
                    for(int j=first;j<end;j++) {
                        var b=Point(j);var n=-Normal(b-a);
                        if((a-b).sqrMagnitude>.0001f) {
                            if(k>=16 && k<=20) {
                                Band(a,b,n,lo,y,k<19?0x8c9290:0x939994,41);
                                if(k<19) {
                                    Band(a,b,n,y,y+1.24f,0x59838d,18);
                                    if(near)Tube(Y(a,y+1.25f),Y(b,y+1.25f),.107f,Alloy);
                                }
                            } else Skin(k,a,b,n,y,lo);
                        }
                        a=b;
                    }
                    first=end;
                }
            }
        }
        void Band(Vector3 a,Vector3 b,Vector3 n,float lo,float hi,int rgb,int style=42,float offset=0) {
            a+=n*offset;b+=n*offset;
            Wall(Y(a,lo),Y(b,lo),Y(b,hi),Y(a,hi),n,rgb,style);
        }
        void Skin(int k,Vector3 a,Vector3 b,Vector3 n,float y,float lo) {
            float length=(b-a).magnitude;
            bool gallery=k>=2 && k<=6,service=k>=11 && k<=15,third=k==6;
            bool under=k==1 && Math.Min(a.x,b.x)<-71;
            if(under)lo=15.91f;
            float sill=lo>0?lo+.78f:k==0?1.03f:gallery?4.75f:service?2.55f:1.36f;
            float head=y-(k==0?.69f:gallery?1.56f:service?1.67f:1.09f);
            int glass=k==6?0x638793:k==0?0x45555f:k==1?0x2e5560:k==21?0x526873:service?0x596561:0x4b6874;
            Band(a,b,n,lo,sill,service?0xbebeb7:k==0?0x575e64:0xa29f9b,43);
            Band(a,b,n,sill,head,glass,third?18:16);
            Band(a,b,n,head,y,k==21?0x85898a:0xc7cbc9,41);
            if(k<=5 && k>=2 || k==1 || k==9 || k==10 || k==21) {
                float h=under?18.41f:lo>0?15.31f:k==1?11.36f:k==21?9.93f:9.76f;
                Band(a,b,n,h-.88f,h+.04f,0x999e9e,41,.138f);
            }
            if(!near || length<1.04f)return;
            var dir=(b-a)/length;
            int bays=Math.Max(1,(int)Math.Round(length/(gallery?3.74f:3.3f)));
            for(int i=0;i<bays;i++) {
                var p=Between(a,b,(i+.5f)/bays);bool column=i%4==0;
                var w=dir*(column?.184f:.076f);
                Band(p-w,p+w,n,column?lo:sill,head,column?0xb2b9b9:0x818d90,41,.225f);
                if(column && gallery && length>6) {
                    var door=p+dir*2.2f;
                    Band(door-dir*1.76f,door+dir*1.76f,n,.22f,3.46f,0x6e7574,40,.091f);
                    Band(door-dir*1.79f,door+dir*1.79f,n,3.46f,3.83f,Graphite,41,.156f);
                }
            }
            for(float h=sill+2.56f;h<head-.3f;h+=3.03f)
                Band(a,b,n,h-.1f,h+.075f,third?0xa9b4b6:0x98a6ab,41,.105f);
            Band(a,b,n,head-.21f,head+.16f,Charcoal,41,.185f);
            if(!gallery && !service)return;
            Top(Y(a,y),Y(b,y),Y(b+n*.79f,y),Y(a+n*.79f,y),Alloy,41);
            Band(a,b,n,y-.39f,y,Cream,41,.79f);
            Wall(Y(a,y-.39f),Y(b,y-.39f),Y(b+n*.79f,y-.39f),Y(a+n*.79f,y-.39f),-Vector3.up,0x797e80,41);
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
                var axis=(b-a).normalized;
                for(int i=0;i<bays;i++) {
                    var p=Between(u,v,i/(float)bays)+n*(s*.081f);
                    var q=Between(u,v,(i+1)/(float)bays)+n*(s*.081f);
                    Tube(Y(p,lo+.42f),Y(q,high-.36f),.167f,Alloy);
                    Tube(Y(p,lo+.53f),Y(p,high-.39f),.129f,Cream);
                }
            }
        }


        // Section reconstructed from Norihiko Dan's published transverse section.
        // The old suspended centre spans two tilted bearing lines. The renovation
        // carries a separate catenary screen down from each high point.
        const float Hall=694.08f;
        static Vector3 Saddle(int side,float distance,float z) {
            float x=Hall+distance*side;
            float h=18.06f+8.36f*Sq(T(distance,10.5f,42.7f));
            if(distance>42.7f)h=26.42f+.99f*T(distance,42.7f,43.16f);
            return V(x,h,z);
        }
        static Vector3 Wing(int side,float r,float z) {
            float x=Hall+side*(43.16f+33.11f*r);
            float h=27.41f-19.31f*(1.16f*Mathf.Pow(r,.622f)-.16f*r*r);
            return V(x,h,z);
        }
        void EndFace(Vector3 a,Vector3 b,int s,int tint) {
            var n=P(0,s);
            Wall(Y(a,7.59f),Y(b,7.59f),b,a,n,tint,18);
            if(!near)return;
            if(Math.Abs(a.x-Hall)>.01f || b.x>Hall)Tube(Y(a+n*.095f,7.61f),a+n*.095f,.108f,0x97a3a6);
            Tube(a+n*.175f,b+n*.175f,.164f,Alloy);
        }
        void Catenary() {
            const float half=104.42f;
            for(int s=-1;s<=1;s+=2) {
                int inside=near?17:8,cuts=near?34:12;
                for(int i=0;i<inside;i++) {
                    float u=43.16f*i/inside,v=43.16f*(i+1)/inside;
                    var a=Saddle(s,u,-half);var b=Saddle(s,v,-half);
                    var d=Saddle(s,u,half);var c=Saddle(s,v,half);
                    Top(a,b,c,d,0xb6b1a8,40);
                    EndFace(a,b,-1,0x4b6069);EndFace(d,c,1,0x4b6069);
                    if(near && i>0)Tube(a,d,.076f,0xbab7b0);
                }
                for(int i=0;i<cuts;i++) {
                    float u=i/(float)cuts,v=(i+1f)/cuts;
                    var a=Wing(s,u,-half);var b=Wing(s,v,-half);
                    var d=Wing(s,u,half);var c=Wing(s,v,half);
                    Top(a,b,c,d,0x74868a,18);
                    EndFace(a,b,-1,0x71888c);EndFace(d,c,1,0x71888c);
                    if(near) {
                        // Aluminium sun blades across the glass. Their free edges
                        // rise independently of the glass, with a visible soffit.
                        var p=Up(a,.095f);var q=Up(b,.13f+(a.y-b.y)*.49f);
                        var run=P(0,2*half);
                        Top(p,q,q+run,p+run,0xcbd0ce,41);
                        Wall(Up(p,-.066f),Up(q,-.066f),Up(q+run,-.066f),Up(p+run,-.066f),-Vector3.up,0x848e90,41);
                        Wall(q,q+run,Up(q+run,-.113f),Up(q,-.113f),P(s,0),0xe1e2dd,42);
                    }
                }
                float peak=Hall+43.16f*s;
                var edge=Wing(s,1,-half);var finish=Wing(s,1,half);
                Tube(V(peak,27.42f,-half-.5f),V(peak,27.42f,half+.5f),.45f,Cream,8);
                Band(edge,finish,P(s,0),7.58f,8.23f,0xd4d8d6,41,.12f);
                int ribs=near?46:8;
                for(int i=0;i<=ribs;i++) {
                    float z=half*(2f*i/ribs-1);
                    if(!near && i>0 && i<ribs)continue;
                    for(int j=0;j<12;j++) {
                        var a=Up(Wing(s,j/12f,z),.245f);
                        var b=Up(Wing(s,(j+1)/12f,z),.245f);
                        Tube(a,b,i==0||i==ribs?.265f:.129f,Cream,4);
                    }
                }
                // Paired end frames splay toward the top hinge of the original roof.
                for(int e=-1;e<=1;e+=2) {
                    float z=e*(half+.29f);
                    var base1=V(Hall+31.7f*s,7.57f,z);
                    var base2=V(Hall+35.1f*s,7.57f,z);
                    var apex1=V(Hall+36.4f*s,23.34f,z);
                    var apex2=V(Hall+38.3f*s,24.15f,z);
                    Wall(base1,base2,apex2,apex1,P(0,e),0xa9acab,43);
                    Tube(apex2,V(peak,26.92f,z),.34f,Cream);
                    Tube(base2,V(peak,26.94f,z),.168f,Silver);
                    Tube(base2+P(0,.31f*e),apex2+P(0,.31f*e),.36f,0xcac9c2,6);
                    for(int k=0;k<5;k++) {
                        float t=(k+.5f)/5;
                        Tube(Between(base1,apex1,t)+P(0,.12f*e),Between(base2,apex2,t)+P(0,.12f*e),.094f,Graphite);
                    }
                }
                // Separated low curb shelters leave the mapped 609 m and 794 m
                // road centrelines open along both sides of the original terminal.
                float column=Hall+s*(s<0?90.6f:94.4f),width=s<0?7.9f:10.45f;
                for(int i=0;i<16;i++) {
                    float z=-96.16f+12.02f*i;
                    var a=V(column,5.33f,z);var b=V(column,5.33f,z+12.02f);
                    var outer=P(s*width*.69f,0);var inner=P(-s*width*.31f,0);
                    var p=Up(a+outer,-.64f);var q=Up(b+outer,-.64f);
                    Top(a+inner,b+inner,q,p,0xd2d2cc,40);
                    Wall(Up(a+inner,-.27f),Up(b+inner,-.27f),Up(q,-.27f),Up(p,-.27f),-Vector3.up,0x9da5a5,41);
                    Wall(p,q,Up(q,-.27f),Up(p,-.27f),P(s,0),Alloy,41);
                    Tube(Y(a+P(0,6.01f),-.14f),Up(a+P(0,6.01f),-.11f),.247f,Stone,6);
                    if(!near)continue;
                    var n=P(s,0);var axis=P(0,1);
                    var door=P(Hall+(s<0?-76.5f:76.8f)*1f,z+6);
                    Band(door-axis*4.23f,door+axis*4.23f,n,1.08f,4.51f,0x2d3c46,18);
                    Band(door-axis*4.37f,door+axis*4.37f,n,4.51f,5.04f,0x374357,42,.164f);
                    for(int j=-2;j<=2;j++) {
                        var c=door+axis*(j*1.99f);
                        Band(c-axis*.08f,c+axis*.08f,n,1.02f,4.56f,Alloy,41,.14f);
                    }
                    Box(1.62f,9.18f,5.11f,5.43f,0xbabdbb,40,door.x+s*.69f,door.z);
                }
            }
            Galleries();
        }
        void Galleries() {
            // The four rounded end lounges stand off the sides of A and B.
            foreach(var p in new[]{P(442,184),P(959,185),P(442,-189),P(956,-188)}) {
                Drum(near?28:12,28.1f,25.42f,14.52f,16.09f,0x7b8589,41,p.x,p.z,.911f);
                Drum(near?28:12,25.4f,15.28f,16.09f,16.93f,0xb5b5b1,40,p.x,p.z,.911f);
                Drum(near?24:10,14.72f,13.8f,16.93f,17.47f,0x73949c,18,p.x,p.z,.911f);
            }
            for(int side=-1;side<=1;side+=2) {
                for(int i=0;i<5;i++) {
                    float x=488.9f+84.45f*i;
                    if(i==0 && side>0)continue;
                    Box(32,8.1f,14.61f,15.62f,0x8e9595,41,x,side*187.3f);
                    Equipment(x-6.8f,side*187.3f,15.62f);
                    if(near)Equipment(x+6.8f,side*187.3f,15.62f);
                }
                for(int i=0;i<10;i++) {
                    float x=-317+i*72.6f;
                    if(Math.Abs(x)<54)continue;
                    float z=side>0?187:-190.3f;
                    Box(39,10.9f,15.4f,16.43f,0x899195,40,x,z);
                    Equipment(x-10.6f,z,16.43f);
                    if(near)Equipment(x+10.6f,z,16.43f);
                }
            }
        }


        // The low space frame folds around both elevated frontage roads.
        // Diagonal bays carry the outer lattice down into two pairs of deep feet.
        static Vector3 Fold(int side,float z,float t) {
            float gap=Mathf.Abs(Mathf.Abs(z)-55.61f);
            float shoulder=1-S(gap,16.25f,32.5f);
            float drain=1-S(gap,1,5);
            float h=19.66f-7.92f*shoulder+3.85f*drain;
            float edge=side>0?100.41f:-97.36f;
            return V(edge+side*5.8f*t,h+(27.45f-h)*t,z);
        }
        void Facet(int side) {
            int count=near?74:30,rows=near?5:2;
            var n=P(side,0);
            for(int j=0;j<count;j++) {
                float z=(2f*j/count-1)*96.55f,z1=(2f*(j+1)/count-1)*96.55f;
                for(int k=0;k<rows;k++) {
                    float u=k/(float)rows,v=(k+1f)/rows;
                    var a=Fold(side,z,u);var b=Fold(side,z1,u);
                    var c=Fold(side,z1,v);var d=Fold(side,z,v);
                    Wall(a,b,c,d,n,0x2e5364,18);
                    Wall(a-n*.27f,b-n*.27f,c-n*.27f,d-n*.27f,-n,0x527381,18);
                    if(near) {
                        Tube(a+n*.145f,b+n*.145f,.107f,Silver);
                        Tube(a+n*.145f,d+n*.145f,.107f,Alloy);
                        if((j+k)%2==0)Tube(a+n*.196f,c+n*.196f,.106f,0xb5c1c4);
                        else Tube(b+n*.196f,d+n*.196f,.106f,0xb5c1c4);
                    }
                    if(k==0)Tube(a,b,.282f,0xccd3d4,5);
                    if(k+1==rows)Tube(c,d,.269f,Cream);
                }
                var p=Fold(side,z,1);var q=Fold(side,z1,1);
                var innerP=V(side*58.24f,26.14f,z);var innerQ=V(side*58.24f,26.14f,z1);
                Top(p,q,innerQ,innerP,j%9==4?0x78929c:0xb0b9bd,j%9==4?18:40);
                Wall(Up(p,-.43f),Up(q,-.43f),Up(innerQ,-.43f),Up(innerP,-.43f),-Vector3.up,0x7c8888,41);
                if(!near)continue;
                if(j%2==1) {
                    Tube(Up(innerP,-.62f),Up(p,-.62f),.163f,Alloy);
                    Tube(Up(innerP,-2.48f),Up(p,-2.48f),.173f,Alloy);
                    for(int i=0;i<8;i++) {
                        var a=Between(innerP,p,i/8f);var b=Between(innerP,p,(i+1)/8f);
                        Tube(Up(a,i%2==0?-.6f:-2.48f),Up(b,i%2==0?-2.48f:-.6f),.157f,Cream);
                    }
                    Tube(Up(p,-2.48f),Fold(side,z,0),.132f,Silver);
                }
            }
            for(int s=-1;s<=1;s+=2) {
                var f=Fold(side,s*96.55f,1);var b=Fold(side,s*96.55f,0);
                var a=V(side*58.24f,20.04f,b.z);
                var d=V(side*58.24f,26.14f,b.z);
                Wall(a,b,f,d,P(0,s),0x3b6977,18);
                if(near)for(int j=0;j<=10;j++) {
                    var p=Between(a,b,j/11f);var q=Between(a,b,(j+1f)/11f);
                    var r=Between(d,f,j/11f);var w=Between(d,f,(j+1f)/11f);
                    Tube(p,w,.12f,Silver);Tube(q,r,.12f,Silver);
                }
                for(int leg=-1;leg<=1;leg+=2) {
                    float z=s*55.61f+leg*9.72f;
                    var pole=Y(Fold(side,z,0),-.27f)-n*.44f;
                    var split=Y(pole,6.51f);
                    Tube(pole,split,.61f,0x9ca1a0,8);
                    Tube(split,Fold(side,z-5.01f,0),.398f,Silver,6);
                    Tube(split,Fold(side,z+5.01f,0),.398f,Silver,6);
                    Tube(split,Fold(side,z,.97f)-n*14.08f,.384f,Silver,6);
                }
            }
        }
        static readonly Vector3[] DriveCentre={ V(-209.5f,.025f,-114.7f),V(-126.98f,8.14f,-112.63f),
                V(-97.31f,10.11f,-111.8f),V(-83.32f,10.11f,-100.9f),V(-80.74f,10.11f,-83.14f),
                V(-79.7f,10.11f,77.4f),V(-85.16f,10.11f,97.04f),V(-95.69f,10.11f,102.54f),
                V(-129.44f,8.29f,102.78f),V(-207.72f,.025f,103.26f)};
        const float DriveHalf=7.76f;
        static Vector3 ApproachEdge(int i) {
            var center=DriveCentre;
            var a=Normal(center[Math.Max(i,1)]-center[Math.Max(i-1,0)]);
            var b=Normal(center[Math.Min(center.Length-1,i+1)]-center[Math.Min(center.Length-2,i)]);
            return (a+b)/(1+Vector3.Dot(a,b))*DriveHalf;
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            for(int i=1;i<DriveCentre.Length;i++) {
                var a=DriveCentre[i-1];var b=DriveCentre[i];
                var n=ApproachEdge(i-1);var q=ApproachEdge(i);
                deck.Quad(Rotate(a+n,Spin),Rotate(b+q,Spin),Rotate(b-q,Spin),Rotate(a-n,Spin));
            }
            return deck.Graded(origin,RoadFloor.Levels.First);
        }
        void Elevated() {
            // Departure lane and passenger walk connect both curved ramps to T2.
            var center=DriveCentre;
            for(int i=0;i<center.Length-1;i++) {
                var a=center[i];var b=center[i+1];
                var n=ApproachEdge(i);var q=ApproachEdge(i+1);
                Top(a+n,b+q,b-q,a-n,0x777a79,43);
                Wall(Up(a+n,-1.11f),Up(b+q,-1.11f),Up(b-q,-1.11f),Up(a-n,-1.11f),-Vector3.up,0x828580,43);
                for(int s=-1;s<=1;s+=2) {
                    var p=a+n*s;var r=b+q*s;
                    if(i==4 && s<0) {
                        var first=V(-63.91f,p.y,p.z);var last=V(-63.91f,r.y,r.z);
                        Top(Up(p,.15f),Up(r,.15f),Up(last,.15f),Up(first,.15f),0xbebeb9,43);
                        Wall(Up(p,-1.11f),Up(r,-1.11f),Up(last,-1.11f),Up(first,-1.11f),-Vector3.up,0x858b8b,43);
                        Wall(p,r,Up(r,.15f),Up(p,.15f),P(-1,0),0xc4bba6,43);
                        continue;
                    }
                    Wall(Up(p,-1.1f),Up(r,-1.1f),Up(r,.84f),Up(p,.84f),s*n,0xb7b7af,43);
                    Tube(Up(p,.85f),Up(r,.85f),.193f,Cream);
                }
                if(near) {
                    int number=Math.Max(1,(int)Math.Round((b-a).magnitude/8));
                    for(int j=0;j<number;j++)Ribbon(Up(Between(a,b,j/(float)number),.04f),Up(Between(a,b,(j+.57f)/number),.04f),.169f,Cream,43);
                }
                if((a-b).magnitude<19)continue;
                int anchors=Math.Max(1,(int)Math.Round((a-b).magnitude/24));
                for(int j=0;j<anchors;j++) {
                    var p=Between(a,b,(j+.54f)/anchors);
                    if(p.y<2.66f)continue;
                    var foot=p+(i==4?P(-5.73f,0):P(0,i<4?-5.41f:5.41f));
                    Tube(Y(foot,-.22f),Up(foot,-.98f),.735f,0xc3c4bc,8);
                    Tube(Up(foot,-2.35f),Up(p,-1.15f),.433f,Concrete,6);
                }
            }
            var transom=P(-64.27f,0);var across=P(0,81.6f);
            Band(transom-across,transom+across,P(-1,0),-.67f,20.12f,GlassBlue,18);
            for(int i=-7;i<=7;i++) {
                float z=i*10.31f;
                Box(.8f,6.45f,10.17f,14.04f,0x283e49,18,-64.58f,z);
                Box(1.79f,7.1f,14.04f,14.53f,Cream,41,-64.91f,z);
                if(near)Box(.23f,5.43f,13.2f,13.94f,0x24333b,41,-65.11f,z);
            }
        }
        void SpaceFrame() {
            Elevated();Facet(1);Facet(-1);
            // The second tier recedes above the inclined lattice.
            Loft(Rect(114.1f,191.6f,19.83f),Rect(121.77f,184.8f,26.35f),0x416675,18,false);
            Loft(Rect(121.77f,184.8f,26.35f),Rect(112.15f,177.33f,33.13f),0x53717b,18,false);
            Box(113.06f,178.4f,33.13f,33.86f,0xbbbfbc,40);
            for(int side=-1;side<=1;side+=2) {
                Tube(V(side*60.92f,26.42f,-92.32f),V(side*60.92f,26.42f,92.32f),.255f,Alloy,6);
                if(near)for(int j=0;j<60;j++) {
                    var a=V(side*60.91f,26.4f,-92.4f+184.8f*j/60);
                    var b=V(side*56.13f,33.17f,-88.67f+177.34f*j/60);
                    Tube(a,b,.137f,Alloy);Tube(a,b+P(0,2.94f),.124f,Silver);
                }
                for(int j=0;j<4;j++) {
                    float z=-67+44.7f*j;
                    Box(8.6f,32.02f,33.81f,34.33f,0x70878e,18,side*33.14f,z);
                    if(near)for(int k=-4;k<=4;k++)
                        Box(8.71f,.148f,34.33f,34.45f,Alloy,41,side*33.14f,z+k*3.55f);
                }
                var north=side>0;
                float z0=north?130.5f:-129.1f;
                var r=Rect(94.95f,50.01f,20.98f,-12.6f,z0);
                var u=Rect(103.82f,59.51f,27.91f,-12.6f,z0);
                Loft(r,u,0x567a7b,18,false);
                Box(104.52f,60.03f,27.91f,28.52f,0xa7b4b4,40,-12.6f,z0);
                if(near)for(int j=0;j<4;j++) {
                    int next=(j+1)%4,count=Math.Max(1,(int)Math.Round((u[j]-u[next]).magnitude/4.67f));
                    for(int k=0;k<count;k++) {
                        var p=Between(r[j],r[next],k/(float)count);var q=Between(u[j],u[next],k/(float)count);
                        Tube(p,q,.139f,Silver);Tube(p,Between(u[j],u[next],(k+1f)/count),.107f,Alloy);
                    }
                }
                for(int k=0;k<4;k++)Equipment(-43.1f+19.44f*k,z0,28.52f);
                for(int k=0;k<2;k++)Equipment(14.9f+8.73f*k,north?165.55f:-162.9f,18.23f);
            }
        }


        const int Terracotta=0xb04b31;
        // 414 by 242 m hard shell. Each transverse barrel follows the arch,
        // with its own rounded lip and a lower amplitude longitudinal wave.
        static Vector3 Feather(float bay,float f,float v) {
            float t=(bay+f)/46;
            float roll=Mathf.Sin(f*Tau*.5f);
            float x=-970.28f+414*t;
            float z=-8.44f+121*v;
            float ripple=2.49f*Mathf.Cos(Tau*(3.29f*t+.072f*v+.031f));
            float height=25.78f+(1-v*v)*14.54f+ripple+1.44f*roll;
            return V(x,height,z);
        }
        void Eaves() {
            int sections=near?16:8,domes=near?5:2;
            for(int bay=0;bay<46;bay++) {
                for(int j=0;j<sections;j++) {
                    float u=2f*j/sections-1,v=2f*(j+1)/sections-1;
                    for(int i=0;i<domes;i++) {
                        float a=i/(float)domes,b=(i+1f)/domes;
                        var p=Feather(bay,a,u);var q=Feather(bay,b,u);
                        var h=Feather(bay,a,v);var r=Feather(bay,b,v);
                        Top(p,q,r,h,i==0?0xb9c3ca:0xd6ddde,40);
                        if(j==0 || j+1==sections) {
                            var A=j==0?p:h;var B=j==0?q:r;
                            var outward=P(0,j==0?-1:1);
                            Wall(A,B,Y(B,Feather(bay,1,j==0?-1:1).y-.56f),
                                Y(A,Feather(bay,0,j==0?-1:1).y-.56f),outward,0xb4babc,41);
                        }
                        if((bay==0 && i==0) || (bay==45 && i+1==domes)) {
                            var A=bay==0?p:q;var B=bay==0?h:r;
                            Wall(A,B,Up(B,-.76f),Up(A,-.76f),P(bay==0?-1:1,0),Alloy,41);
                        }
                    }
                    var e=Feather(bay,0,u);var f=Feather(bay,1,u);
                    var g=Feather(bay,1,v);var k=Feather(bay,0,v);
                    Wall(Up(e,-.56f),Up(f,-.56f),Up(g,-.56f),Up(k,-.56f),-Vector3.up,0x9b9fa0,41);
                    if(!near)continue;
                    Tube(Up(e,.086f),Up(k,.086f),.126f,0x7d8b92,5);
                    Tube(Up(e,-.67f),Up(k,-.67f),.153f,0xb0b4b5);
                    if(bay%3==0 || j==0 || j+1==sections) {
                        var low=Up(Between(e,k,.49f),-1.16f);
                        Tube(Up(e,-.56f),low,.133f,Cream);
                        Tube(low,Up(k,-.56f),.133f,Cream);
                    }
                }
                if(near) {
                    // The cloud soffit is expressed along the projecting edges.
                    for(int s=-1;s<=1;s+=2)for(int j=0;j<6;j++) {
                        float f=(j+.51f)/6f;
                        var top=Between(Feather(bay,0,s*.952f),Feather(bay,1,s*.952f),f);
                        var lamp=Up(top,-2.13f-.83f*Mathf.Sin((bay+f)*.565f));
                        Tube(Up(top,-.43f),lamp,.127f,0xb5b7af,5);
                        Drum(5,.156f,.156f,lamp.y-.14f,lamp.y+.02f,0xffe9b7,5,lamp.x,lamp.z);
                    }
                }
            }
        }
        static Vector3 Wave(float x,float z) {
            float t=T(x,-970.28f,-556.28f)*46;int k=Math.Min(45,(int)t);
            return Feather(k,t-k,(z+8.44f)/121);
        }
        void Banyan(float x,float z) {
            const float foot=16.07f;
            var centre=V(x,foot,z);
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2) {
                var lower=centre+P(a*3.39f,b*3.39f);
                var knot=Up(centre+P(a*.69f,b*.69f),7.37f);
                var spread=Up(centre+P(a*5.46f,b*5.46f),15.4f);
                Tube(lower,knot,.784f,0xa8b0b1,near?7:4);
                Tube(knot,spread,.64f,0xb4babe,near?7:4);
                var tip=Up(centre+P(a*9.34f,b*9.34f),19.00f);
                Tube(spread,tip,.47f,0xc7cdcd,near?6:4);
                var end=Up(Wave(tip.x,tip.z),-.36f);
                if((end-tip).sqrMagnitude>.02f)Tube(tip,end,.392f,Silver,5);
                if(!near)continue;
                Drum(7,1.31f,.99f,foot-.13f,foot+.78f,Concrete,43,lower.x,lower.z);
                Tube(spread,Up(Wave(x+a*14.12f,z+b*4.81f),-.47f),.29f,Alloy);
                Tube(spread,Up(Wave(x+a*4.82f,z+b*14.11f),-.47f),.29f,Alloy);
            }
        }
        void GlazedWave(Vector3 a,Vector3 b,int count) {
            var n=Normal(b-a);var run=b-a;
            for(int i=0;i<count;i++) {
                var p=a+run*(i/(float)count);var q=a+run*((i+1f)/count);
                var high=Up(Wave(p.x,p.z),-.41f);var tip=Up(Wave(q.x,q.z),-.41f);
                Wall(p,q,tip,high,n,0x54747b,18);
                if(!near)continue;
                Tube(p+n*.11f,high+n*.11f,.103f,0xb1baba);
                for(int k=1;k<=3;k++)Tube(Between(p,high,k*.25f)+n*.11f,Between(q,tip,k*.25f)+n*.11f,.092f,Silver);
                if(i%3==0)Tube(p+n*2.73f,high+n*.22f,.291f,0xb7b7b0,6);
            }
        }
        void RedLink(Vector3 a,Vector3 b,float width) {
            const float y=11.21f,h=17.82f;
            var n=Normal(b-a);
            Deck(Y(a,h),Y(b,h),width,h-y,Terracotta,42);
            for(int s=-1;s<=1;s+=2) {
                var p=a+n*(s*(width*.5f+.11f));var q=b+n*(s*(width*.5f+.11f));
                Band(p,q,n*s,y,h,Terracotta,42);
                Band(p,q,n*s,h-.56f,h-.29f,0xe18257,42,.083f);
                if(near)for(int j=0;j<12;j++) {
                    var v=Between(p,q,(j+.5f)/12);
                    var d=(q-p).normalized*.064f;
                    Band(v-d,v+d,n*s,y,h,0x843c30,41,.12f);
                }
            }
        }
        void RollingRoof() {
            Eaves();
            // Exposed facade transfer frames brace the glass behind each curb.
            for(int face=-1;face<=1;face+=2) {
                float x=-763.28f+face*196.41f;
                for(int group=-1;group<=1;group+=2) {
                    float z=-8.44f+group*36;
                    var knot=V(x+face*4.15f,24.23f,z);
                    for(int e=-1;e<=1;e+=2) {
                        var foot=V(x+face*3.27f,16.09f,z+e*4.77f);
                        var tip=Up(Wave(x+face*5.2f,z+e*8.55f),-.31f);
                        Tube(foot,knot,.494f,0x9ea9ae,6);
                        Tube(knot,tip,.376f,Cream,6);
                        Tube(knot,Up(Wave(x+face*9.45f,z+e*3.22f),-.38f),.239f,0xa4abaf,5);
                        Box(1.58f,1.87f,16.09f,16.86f,0xb4b2aa,43,foot.x,foot.z);
                    }
                }
                for(int i=-4;i<=4;i++) {
                    float z=-8.44f+21.57f*i;
                    if(i==0 || Math.Abs(i)==3) {
                        Box(5.76f,19.13f,16.01f,19.92f,0x315362,18,x+face*2.07f,z);
                        Box(7.68f,20.13f,19.92f,20.44f,0xbec3bf,41,x+face*2.69f,z);
                        if(near)for(int j=-3;j<=3;j++)Box(.193f,.187f,16.05f,19.92f,Alloy,41,x+face*5.04f,z+2.84f*j);
                    }
                    if(near) {
                        var start=V(x+face*6.19f,16.16f,z);
                        Tube(start,Up(start,1.22f),.128f,Graphite);
                        var light=Wave(x+face*7.8f,z);
                        Tube(Up(light,-.33f),Up(light,-2.41f),.104f,Silver);
                        Box(.66f,1.18f,light.y-2.66f,light.y-2.37f,0xfde3b3,5,light.x,light.z);
                    }
                }
            }
            var r=Rect(391.48f,217.41f,16.1f,-763.28f,-8.44f);
            for(int i=0;i<4;i++)GlazedWave(r[i],r[(i+1)%4],i%2==0?(near?96:32):(near?52:16));
            for(int row=-1;row<=1;row+=2) {
                float z=-8.44f+row*36;
                for(int j=0;j<8;j++)Banyan(-939.68f+j*50.4f,z);
            }
            // A sloped planted retaining wall between the raised hall and the curb.
            for(int side=-1;side<=1;side+=2) {
                float z=-8.44f+side*113.41f;
                var a=V(-957.4f,16.29f,z);var b=V(-569.16f,16.29f,z);
                var drop=V(0,-6.36f,side*5.67f);
                Wall(a,b,b+drop,a+drop,P(0,side),0x6d805b,42);
                if(near)for(int j=0;j<=35;j++) {
                    var f=Between(a,b,j/35f);Tube(f,f+drop,.148f,Concrete);
                }
            }
            // The operating D11–18 wing and the mapped 2026 main-hall shell.
            // No completed south gates are inferred on the construction apron.
            var joint=P(-763.1f,153.81f);
            RedLink(P(-805.4f,108.01f),joint,10.5f);
            RedLink(P(-719.1f,108.01f),joint,10.5f);
            Box(21.83f,20.15f,9.86f,18.24f,Terracotta,42,joint.x,159.03f);
            for(int i=0;i<8;i++) {
                float x=NorthStations[i],z=166.47f-(x+769.1f)*.002f;
                Box(8.16f,5.96f,5.13f,18.77f,0xb14e34,42,x,z);
                if(near) {
                    Box(7.52f,.255f,11.42f,14.21f,0x843723,42,x,z-3.05f);
                    Box(6.71f,.28f,11.93f,12.31f,0xd7c0aa,42,x,z-3.07f);
                    for(int j=0;j<4;j++) {
                        float t=x+(j-1.5f)*11.25f;
                        Tube(V(t,-.31f,201.99f),V(t,4.91f,201.99f),.319f,Cream,5);
                    }
                }
            }
            int slots=near?164:41;
            for(int i=0;i<slots;i++) {
                float x=-1090.41f+735.5f*(i+.5f)/slots;
                Box(1.14f,13.88f,19.14f,19.35f,0x6d8189,18,x,184.37f);
            }
        }
        static readonly float[] NorthStations={-1024.04f,-934.25f,-844.06f,-754.29f,-664.97f,-579.97f,-496.08f,-411.66f};


        static Vector3 Spire(float az,float y,float radius,float lean) {
            float cs=Mathf.Cos(az),sn=Mathf.Sin(az);
            float west=T(-cs,.18f,.96f);
            return V(280.04f+radius*cs+lean*(1-west),y,45.02f+radius*sn*(1-.064f*west));
        }
        void TowerSkin(float lo,float hi,float a,float b,float l0,float l1,int tint,int style) {
            int count=near?32:16;
            for(int j=0;j<count;j++) {
                float u=Tau*j/count,v=Tau*(j+1)/count;
                var p=Spire(u,lo,a,l0);var q=Spire(v,lo,a,l0);
                var r=Spire(v,hi,b,l1);var h=Spire(u,hi,b,l1);
                var outwards=P(Mathf.Cos((u+v)*.5f),Mathf.Sin((u+v)*.5f));
                int colour=tint==0?(outwards.x<-.13f?0xabb3b6:0xe2e1d8):tint;
                Wall(p,q,r,h,outwards,colour,style);
                if(near && hi-lo>1.31f && (style==18 || outwards.x<-.18f))
                    Tube(p+outwards*.048f,h+outwards*.048f,style==18?.118f:.052f,style==18?Silver:0x8d989c);
                if(hi>=62)Tri(h,r,V(280.04f,hi,45.02f),0xc5c5bc,41);
            }
        }
        void Tower() {
            // ANWS's 62 m enclosed tower and 3 m of rooftop equipment. The
            // warm face turns toward T1 and the cooler metal face toward T2.
            TowerSkin(-.6f,2.31f,10.82f,10.69f,0,0,0x9f9c95,43);
            TowerSkin(2.31f,5.73f,10.69f,9.48f,0,-.23f,0,43);
            TowerSkin(5.73f,9.7f,9.48f,7.36f,-.23f,-.83f,0,43);
            TowerSkin(9.7f,14.15f,7.36f,6.42f,-.83f,-1.27f,0,41);
            TowerSkin(14.15f,19.63f,6.42f,6.05f,-1.27f,-1.54f,0,41);
            TowerSkin(19.63f,26.43f,6.05f,6.03f,-1.54f,-1.48f,0,41);
            TowerSkin(26.43f,31.4f,6.03f,6.64f,-1.48f,-.98f,0,41);
            TowerSkin(31.4f,35.81f,6.64f,8.13f,-.98f,-.19f,0,41);
            TowerSkin(35.81f,39.63f,8.13f,9.94f,-.19f,.34f,0,41);
            TowerSkin(39.63f,42.85f,9.94f,10.61f,.34f,.26f,0,41);
            TowerSkin(42.85f,43.71f,10.61f,10.66f,.26f,.21f,0x53606a,40);
            TowerSkin(43.71f,50.65f,10.66f,10.84f,.21f,0,0,41);
            TowerSkin(50.65f,51.55f,10.84f,10.84f,0,0,0x586469,40);
            TowerSkin(51.55f,54.7f,10.84f,10.69f,0,0,0,41);
            TowerSkin(54.7f,55.22f,10.69f,9.32f,0,0,0xb9bdba,41);
            TowerSkin(55.22f,55.97f,9.32f,9.32f,0,0,0x4a575c,41);
            TowerSkin(55.97f,60.87f,9.32f,10.73f,0,0,0x324e5e,18);
            TowerSkin(60.87f,61.62f,10.73f,10.78f,0,0,Cream,41);
            TowerSkin(61.62f,62,10.78f,10.43f,0,0,Cream,41);
            for(int i=0;i<6;i++) {
                var mast=Spire(Tau*i/6,62,8.66f,0);
                Tube(mast,Up(mast,2.75f),.082f,Graphite,5);
                Drum(6,.183f,.183f,64.75f,65,0xf4553e,5,mast.x,mast.z);
            }
            if(!near)return;
            for(int i=0;i<24;i++) {
                float u=Tau*i/24,v=Tau*(i+1)/24;
                var p=Spire(u,54.92f,10.18f,0);
                Tube(p,Up(p,.87f),.075f,Silver);
                Tube(Up(p,.87f),Spire(v,55.79f,10.18f,0),.071f,Silver);
            }
            Drum(12,2.01f,1.93f,62,62.54f,0x8a9396,41,280.04f,45.02f);
            Equipment(248.2f,76.5f,10.12f);Equipment(263.2f,76.5f,10.12f);
            Equipment(305.7f,75.6f,10.12f);
            for(int j=0;j<5;j++)Box(5.1f,1.7f,10.08f,10.29f,0x86957f,42,294+j*6.54f,82);
        }


        void Boarding() {
            // The measured graph is shared across the five boarding galleries. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                int mask=(int)Gates[k+4];
                bool arm=(mask&2)!=0,branch=(mask&4)!=0,international=(mask&8)!=0;
                int guard=international?0xb54d36:0xc5c9cb,panels=international?0xc05839:0x879298;
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var axis=(b-a).normalized;var side=Normal(axis);
                var width=side*(arm?1.57f:2.03f);
                float h=arm?8.48f:9.53f,lo=arm?4.95f:5.17f;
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
                        Wall(Up(p,-.52f),Up(r,-.52f),Y(r,lo+.54f),Y(p,lo+.54f),n,international?0xbc4b32:0x849397,international?42:16);
                        for(int j=0;j<2;j++) {
                            var o=Between(p,r,j*.52f)+n*.065f;var e=o+axis*.35f;
                            Wall(o,e,Y(e,lo),Y(o,lo),n,guard,41);
                        }
                        Wall(Up(x,-1.08f)+n*.16f,Up(z,-1.08f)+n*.16f,Up(z,-1.34f)+n*.16f,
                            Up(x,-1.34f)+n*.16f,n,0xb6c2bf,41);
                        continue;
                    }
                    int bays=Math.Max(1,(int)Math.Round((u-v).magnitude/8));
                    var lower=Y(x+n*.066f,7.44f);var upper=Y(z+n*.066f,7.44f);
                    Wall(lower,upper,Up(upper,.36f),Up(lower,.36f),n,0xb8c4c0,41);
                    for(int j=0;j<bays;j++) {
                        var p=Between(x,z,j/(float)bays);var l=Between(x,z,(j+1f)/bays);
                        var foot=Y(p,lo+.4f);var high=Up(l,-.53f);var d=axis*.195f;
                        Wall(foot,foot+d,high+d,high,n,0xc5ccca,41);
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
                    // Short rubber hood at the aircraft door. The surveyed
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
                    if(run>18 && !international) {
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


        void Portal(float x,float z,int s,float y,float length) {
            var n=P(s,0);var center=P(x,z);
            var axis=P(0,length*.5f);
            Band(center-axis,center+axis,n,y,y+3.62f,0x293e4a,18,.11f);
            Band(center-axis,center+axis,n,y+3.62f,y+4.31f,0x28353d,41,.19f);
            Box(2.23f,length+.36f,y+4.31f,y+4.57f,0xadb1af,41,x+s*.83f,z);
            for(int i=0;i<=4;i++) {
                var p=Between(center-axis,center+axis,i*.25f);
                Band(p-P(0,.081f),p+P(0,.081f),n,y,y+3.62f,0xb4bcbc,41,.194f);
            }
            for(int i=-1;i<=1;i++) {
                var p=Y(center+P(s*2.84f,i*(length*.38f)),y);
                Drum(6,.137f,.137f,p.y-.1f,p.y+.96f,Graphite,41,p.x,p.z);
                Drum(6,.144f,.144f,p.y+.69f,p.y+.81f,0xd9ba55,42,p.x,p.z);
            }
        }
        void Approaches() {
            // Two sloping service embankments reside outside the lower T3 facade.
            for(int side=-1;side<=1;side+=2) {
                for(int j=0;j<32;j++) {
                    float u=j/32f,v=(j+1f)/32,x=-971.31f+414.35f*u,w=-971.31f+414.35f*v;
                    float a=side>0?122.54f-1.03f*u:-137.91f-8.96f*u;
                    float b=side>0?122.54f-1.03f*v:-137.91f-8.96f*v;
                    var top=V(x,15.42f,a);var end=V(w,15.42f,b);
                    var extra=V(0,-9.08f,side>0?2.13f:-4.51f);
                    Wall(top,end,end+extra,top+extra,P(0,side),j%3==1?0x657b54:0x738760,42);
                    Band(top+extra,end+extra,P(0,side),-.36f,6.34f,0xa3a59b,43);
                    if(near) {
                        Tube(top,top+extra,.209f,0xc1c1b9,5);
                        Tube(top,end,.195f,Concrete,6);
                    }
                }
            }
            // Planted maintenance beds at the apron ends of the main roof.
            for(int row=-1;row<=1;row+=2) {
                float x=-763.33f+row*212.84f;
                for(int i=-9;i<=9;i++) {
                    float z=i*11.79f-7f;
                    Box(7.69f,10.73f,16.11f,16.54f,0xaaafa3,43,x,z);
                    Box(7.12f,10.18f,16.54f,16.63f,i%3==1?0x6a815e:0x738465,42,x,z);
                }
            }
            // Elevated station link abutment and recessed access house.
            // The upper chamber joins the passenger gallery above the lane.
            Box(27.04f,21.77f,18.83f,20.01f,0xa0acac,40,-142.84f,-.46f);
            Equipment(-146.8f,-4.32f,20.01f);Equipment(-138.1f,-4.32f,20.01f);
            // T2 passenger frontage and the two T1 pickup shelters.
            Box(6.47f,189.8f,-.48f,.165f,0xb4b7b3,43,69.47f,-.44f);
            Box(.199f,189.51f,.165f,.231f,0xd9ac42,42,72.56f,-.44f);
            Box(4.91f,198.91f,-.26f,.15f,0xc4c4bf,43,615.39f,-.08f);
            Box(9.31f,198.36f,-.17f,.15f,0xbabcb7,43,774.59f,-.25f);
            if(!near)return;
            for(int i=-6;i<=6;i++)Portal(66.86f,14.32f*i,1,.16f,9.72f);
            for(int i=0;i<StandLines.Length;i+=4) {
                var a=V(StandLines[i],.024f,StandLines[i+1]);var b=V(StandLines[i+2],.024f,StandLines[i+3]);
                var u=Normal(b-a);var v=(b-a).normalized;
                Ribbon(a,b,.68f,0x6a6a66,43);Ribbon(Up(a,.031f),Up(b,.031f),.339f,0xe5ac34,42);
                for(int j=0;j<3;j++) {
                    var p=Up(a,.061f)+v*(2.44f*j+.36f);
                    Ribbon(p-u*1.27f,p+u*1.27f,.254f,Yellow,42);
                }
            }
            // Safety rails and curb boards over the elevated departure walk.
            for(int i=-7;i<=7;i++) {
                float z=i*10.21f;
                Tube(V(-70.61f,10.25f,z),V(-70.61f,11.33f,z),.114f,Graphite,5);
                if(i%3==0) {
                    Tube(V(-82.11f,16.01f,z-3.07f),V(-82.11f,15.18f,z-3.07f),.069f,Graphite);
                    Tube(V(-78.81f,16.01f,z-3.07f),V(-78.81f,15.18f,z-3.07f),.069f,Graphite);
                    Box(4.73f,.26f,14.52f,15.24f,0x293941,41,-80.46f,z-3.07f);
                    Box(3.11f,.31f,14.95f,15.08f,0xd6b453,42,-80.46f,z-3.07f);
                }
            }
        }


        // OSM rings and constrained roof tessellation, rotated into the airport frame.
        static readonly float[] Plan={
            770.690f,101.840f,617.490f,106.160f,617.930f,-105.250f,768.400f,-104.460f,66.180f,99.660f,
            -68.590f,99.330f,-67.400f,75.740f,-84.250f,76.260f,-82.950f,-82.050f,-63.890f,-81.840f,
            -63.750f,-101.750f,66.770f,-101.460f,430.280f,209.700f,421.610f,203.310f,415.490f,194.980f,
            409.840f,184.280f,409.820f,171.230f,591.480f,171.150f,591.550f,153.150f,673.070f,154.330f,
            692.540f,134.790f,709.220f,134.540f,747.170f,173.390f,1023.300f,172.200f,1023.570f,184.770f,
            990.440f,184.920f,989.060f,191.130f,985.810f,197.630f,980.330f,206.440f,971.530f,212.300f,
            960.980f,214.920f,951.320f,214.130f,942.910f,209.110f,938.140f,202.650f,893.250f,202.780f,
            892.520f,191.530f,847.240f,191.200f,846.690f,204.350f,809.100f,204.380f,808.440f,192.280f,
            761.980f,192.580f,762.020f,204.420f,724.390f,204.100f,724.230f,191.960f,677.540f,192.450f,
            678.000f,204.330f,640.370f,203.090f,639.890f,192.410f,593.030f,192.250f,592.600f,203.710f,
            555.900f,203.390f,554.950f,183.740f,474.460f,183.920f,471.690f,194.490f,465.680f,203.750f,
            458.170f,209.290f,446.140f,212.790f,436.610f,212.290f,448.540f,-174.220f,410.720f,-173.850f,
            411.320f,-177.140f,411.000f,-199.570f,420.970f,-210.520f,431.420f,-218.610f,443.860f,-219.950f,
            454.590f,-217.450f,461.720f,-211.310f,466.050f,-208.440f,508.710f,-209.020f,508.830f,-196.460f,
            555.310f,-195.970f,555.760f,-208.630f,592.680f,-208.360f,592.240f,-196.770f,640.960f,-194.910f,
            640.390f,-208.140f,676.740f,-207.910f,677.360f,-195.250f,723.880f,-195.330f,723.300f,-207.490f,
            761.370f,-207.420f,761.730f,-195.060f,809.450f,-194.200f,809.370f,-206.400f,843.650f,-205.830f,
            844.380f,-188.120f,925.130f,-188.910f,927.180f,-196.340f,932.250f,-204.550f,940.770f,-212.280f,
            951.010f,-218.320f,962.160f,-218.560f,972.430f,-213.680f,982.180f,-205.580f,988.030f,-195.570f,
            1007.260f,-185.340f,1064.390f,-186.900f,1065.660f,-165.040f,1014.300f,-165.670f,992.110f,-158.040f,
            913.820f,-157.920f,914.120f,-171.510f,905.450f,-171.160f,905.580f,-175.760f,857.880f,-176.120f,
            858.080f,-172.070f,844.570f,-171.660f,844.490f,-176.200f,798.420f,-176.510f,798.350f,-172.760f,
            784.650f,-172.570f,784.690f,-161.650f,731.470f,-161.080f,709.090f,-140.480f,708.970f,-136.950f,
            691.510f,-136.830f,683.320f,-136.230f,666.080f,-153.330f,590.740f,-154.690f,590.210f,-177.070f,
            506.070f,-177.450f,505.960f,-173.130f,483.350f,-173.190f,483.390f,-177.580f,448.440f,-177.700f,
            -39.880f,-174.050f,-357.110f,-175.060f,-356.800f,-205.810f,411.010f,-199.590f,411.320f,-177.160f,
            348.620f,-176.860f,348.190f,-172.000f,333.260f,-171.560f,333.800f,-176.900f,126.610f,-178.730f,
            126.670f,-172.840f,97.220f,-172.550f,97.020f,-174.620f,88.280f,-174.350f,88.160f,-178.470f,
            71.430f,-178.590f,70.770f,-174.450f,57.930f,-174.340f,58.570f,-157.210f,36.220f,-158.020f,
            -32.910f,-158.140f,-36.580f,-163.020f,-39.900f,-163.200f,-294.040f,201.750f,-352.880f,200.550f,
            -352.990f,165.940f,-69.110f,163.480f,37.320f,160.630f,37.130f,147.860f,59.100f,148.080f,
            58.660f,170.100f,409.850f,171.300f,409.880f,207.040f,-154.150f,201.750f,-230.050f,202.190f,
            -352.890f,200.540f,-1093.820f,201.910f,-1093.880f,167.520f,-353.000f,165.930f,708.070f,-104.800f,
            692.240f,-104.890f,691.500f,-136.850f,708.930f,-136.960f,709.240f,134.560f,692.590f,134.800f,
            692.180f,104.040f,709.240f,103.570f,-32.850f,-158.140f,36.190f,-158.020f,36.580f,-101.510f,
            -63.730f,-101.720f,-62.770f,-163.100f,-39.880f,-163.230f,-36.600f,-163.060f,37.460f,99.610f,
            37.170f,147.850f,37.340f,160.670f,-69.150f,163.490f,-68.560f,99.310f,240.530f,38.850f,
            271.580f,37.620f,269.710f,40.630f,268.880f,44.090f,269.180f,47.630f,270.590f,50.890f,
            272.950f,53.540f,236.260f,53.760f,236.370f,47.070f,237.850f,41.530f,294.690f,44.370f,
            290.850f,46.400f,291.100f,44.320f,290.260f,40.630f,288.220f,37.440f,285.240f,35.110f,
            281.640f,33.910f,277.850f,34.000f,284.900f,27.770f,287.870f,25.670f,292.370f,24.630f,
            331.740f,24.900f,333.460f,26.560f,334.700f,28.340f,334.540f,73.760f,332.840f,73.870f,
            332.860f,75.800f,334.530f,76.000f,335.300f,85.090f,333.750f,86.420f,322.230f,90.800f,
            282.030f,90.060f,281.600f,64.330f,312.170f,64.840f,314.290f,63.310f,315.220f,50.970f,
            314.380f,47.050f,311.360f,45.450f,281.600f,64.330f,282.030f,90.060f,235.970f,89.680f,
            237.080f,63.230f,222.120f,44.740f,221.500f,89.060f,209.270f,88.870f,209.900f,44.570f,
            223.520f,42.170f,210.710f,42.080f,210.910f,16.400f,223.700f,16.490f,8.140f,164.900f,
            8.610f,171.250f,-15.720f,172.030f,-16.230f,166.970f,-14.770f,165.040f,-37.840f,-170.450f,
            -37.930f,-184.340f,-15.650f,-184.500f,-15.740f,-196.050f,-2.390f,-196.150f,-2.290f,-183.300f,
            7.510f,-183.370f,7.600f,-170.760f,7.190f,-171.210f,7.650f,-160.460f,-20.290f,-160.170f,
            -20.840f,-170.720f,7.190f,-171.210f,27.940f,-166.190f,27.780f,-159.200f,9.500f,-159.370f,
            9.250f,-166.380f,28.710f,168.590f,11.260f,168.770f,10.630f,163.010f,28.030f,162.600f,
            -726.550f,121.730f,-988.720f,122.250f,-990.080f,-137.000f,-536.000f,-146.850f,-541.020f,-24.680f,
            -538.610f,121.240f,-111.880f,5.330f,-127.250f,5.420f,-126.880f,-14.470f,-83.530f,-14.220f,
            -83.680f,5.760f,-107.210f,37.860f,-106.900f,42.310f,-113.130f,42.580f,-112.940f,16.330f,
            -112.660f,5.340f,-100.900f,5.500f,-101.050f,37.280f,405.770f,-349.640f,1071.370f,-354.900f,
            1072.390f,-225.470f,406.800f,-220.190f,-356.980f,-211.320f,-358.190f,-344.840f,1023.430f,178.300f,
            1079.860f,176.290f,1078.870f,364.290f,418.760f,364.010f,-1007.230f,356.600f,-1096.010f,346.370f,
            -1096.410f,206.420f,-366.650f,200.540f,-352.880f,200.520f,-294.060f,201.710f,-230.000f,202.190f,
            -154.170f,201.770f,409.840f,207.030f,409.830f,184.250f,415.460f,195.000f,421.540f,203.320f,
            430.290f,209.660f,436.650f,212.320f,446.070f,212.800f,458.210f,209.300f,465.670f,203.700f,
            471.640f,194.460f,474.410f,183.890f,554.950f,183.730f,555.900f,203.380f,592.620f,203.700f,
            593.040f,192.280f,639.890f,192.480f,640.410f,203.080f,677.940f,204.330f,677.510f,192.410f,
            724.190f,191.930f,724.390f,204.050f,761.990f,204.440f,761.990f,192.550f,808.440f,192.270f,
            809.070f,204.410f,846.700f,204.370f,847.250f,191.200f,892.540f,191.490f,893.240f,202.770f,
            938.140f,202.590f,942.930f,209.110f,951.360f,214.130f,960.980f,214.850f,971.520f,212.340f,
            980.320f,206.390f,985.820f,197.560f,989.110f,191.110f,990.500f,184.930f,1023.510f,184.750f,
            -127.480f,18.300f,-158.860f,17.720f,-158.180f,-19.650f,-126.810f,-19.090f,
        };
        static readonly int[] Partitions={
            0,0,0,1,0,6,1,4,1,2,6,24,
            2,12,2,3,24,156,3,58,3,4,156,351,
            4,125,4,5,351,414,5,148,5,6,414,444,
            6,160,6,7,444,450,7,164,7,8,450,456,
            8,168,8,9,456,462,9,172,9,10,462,477,
            10,179,10,11,477,486,11,184,11,12,486,510,
            12,194,12,13,510,588,13,222,13,14,588,594,
            14,226,14,15,594,600,15,230,15,16,600,606,
            16,234,16,17,606,615,17,239,17,18,615,636,
            18,248,18,19,636,642,19,252,19,20,642,648,
            20,256,20,21,648,654,21,260,21,22,654,666,
            22,266,22,23,666,675,23,271,23,24,675,690,
            24,278,24,25,690,702,24,284,25,26,702,849,
            25,335,26,27,849,855,
        };
        static readonly int[] Ends={
            4,12,58,125,148,160,164,168,172,179,184,194,222,226,230,
            234,239,248,252,256,260,266,271,278,284,335,339,
        };
        static readonly int[] Index={
            0,3,2,2,1,0,9,11,10,6,8,7,6,5,4,6,11,9,
            8,6,9,11,6,4,12,57,56,53,55,54,13,52,14,48,50,49,
            44,46,45,40,42,41,39,38,37,35,34,33,30,32,31,33,30,29,
            29,28,27,27,26,25,25,24,23,19,21,20,47,18,17,14,16,15,
            12,53,13,53,12,56,53,56,55,50,48,51,46,44,47,42,40,43,
            39,37,36,32,30,33,33,27,25,35,22,36,43,21,19,52,13,53,
            17,48,47,21,43,22,22,40,39,27,33,29,18,47,19,16,14,52,
            43,19,44,22,39,36,35,33,25,48,17,51,16,52,17,40,22,43,
            23,35,25,17,52,51,22,35,23,44,19,47,123,122,121,74,118,117,
            117,116,115,115,114,113,112,111,110,110,109,108,104,106,105,103,102,101,
            86,100,99,98,97,96,89,93,92,89,91,90,94,88,86,88,87,86,
            82,84,83,78,80,79,74,76,75,73,72,71,69,68,67,124,65,64,
            124,63,62,124,61,60,60,59,58,123,121,120,77,115,113,81,110,108,
            106,104,107,95,99,98,95,98,96,91,89,92,93,88,94,84,82,85,
            80,78,81,76,74,77,73,71,70,63,124,64,61,124,62,60,58,124,
            118,74,119,77,113,112,101,86,103,94,99,95,88,93,89,108,82,81,
            74,117,77,69,120,70,65,124,66,115,77,117,86,99,94,100,86,101,
            112,78,77,123,67,124,66,124,67,81,112,110,85,103,86,82,107,85,
            70,119,73,67,123,69,107,82,108,103,85,104,120,69,123,112,81,78,
            104,85,107,119,70,120,73,119,74,125,147,146,125,145,144,144,143,142,
            142,141,140,139,138,137,137,136,135,133,132,131,130,129,128,125,127,126,
            145,125,146,134,137,135,133,131,130,140,127,125,125,144,142,137,134,139,
            128,133,130,125,142,140,140,139,134,133,128,134,127,140,128,140,134,128,
            151,158,155,155,157,156,152,154,153,148,150,149,150,148,159,157,155,158,
            154,152,155,150,159,151,158,151,159,151,155,152,161,163,162,163,161,160,
            164,167,166,166,165,164,168,171,170,170,169,168,172,178,177,172,176,175,
            172,174,173,176,172,177,174,172,175,180,183,182,182,181,180,183,180,179,
            184,193,192,189,191,190,186,185,184,188,192,191,187,186,184,188,191,189,
            188,187,184,192,188,184,217,216,215,212,210,213,210,212,211,219,208,207,
            207,206,205,199,203,202,200,202,201,196,195,194,214,217,215,213,210,214,
            220,207,205,199,202,200,197,196,194,217,214,210,207,220,219,203,199,198,
            204,197,194,209,217,210,203,198,204,204,194,221,217,209,218,197,204,198,
            218,209,219,204,221,205,208,219,209,205,221,220,222,225,224,224,223,222,
            226,229,228,228,227,226,230,233,232,232,231,230,236,238,237,238,236,235,
            238,235,234,247,246,245,241,243,242,241,240,239,244,247,245,243,241,244,
            241,247,244,247,241,239,249,251,250,251,249,248,252,255,254,254,253,252,
            257,259,258,259,257,256,260,265,264,260,263,262,262,261,260,263,260,264,
            266,270,269,266,268,267,268,266,269,274,277,276,276,275,274,271,273,272,
            277,274,271,273,271,274,281,283,282,281,280,279,283,281,278,278,281,279,
            334,333,332,326,325,324,324,323,322,317,319,318,313,315,314,309,311,310,
            308,307,306,298,297,296,287,295,294,288,292,291,288,290,289,293,287,294,
            334,285,284,334,332,331,327,326,324,324,322,321,319,317,320,315,313,316,
            311,309,312,308,306,305,299,298,296,292,288,293,290,288,291,317,287,286,
            285,334,286,334,331,330,286,324,321,287,316,313,287,312,309,308,305,304,
            300,299,296,287,293,288,286,334,330,286,321,320,303,308,304,301,300,296,
            295,287,296,286,330,329,286,320,317,287,308,303,287,301,296,286,329,328,
            324,286,327,308,287,309,287,302,301,327,286,328,312,287,313,287,303,302,
            287,317,316,336,338,337,338,336,335,
        };
        // Building-only clearance rectangles. Bearing is clockwise from north.
        public static readonly float[] ExtraMasks={
            -571.047f,-507.686f,457.000f,272.000f,-40.739f,
            -643.199f,-362.624f,242.000f,48.000f,-40.739f,
            609.352f,365.146f,19.000f,37.000f,-40.739f,
            452.831f,548.403f,19.000f,36.000f,-40.739f,
            74.232f,-107.637f,103.000f,62.000f,-40.739f,
            -96.857f,89.469f,109.000f,67.000f,-40.739f,
            -75.537f,-71.660f,51.000f,22.000f,-40.739f,
            -107.698f,-94.081f,34.000f,40.000f,-40.739f,
            -97.389f,-50.887f,15.000f,40.000f,-40.739f,
            182.029f,216.174f,28.000f,28.000f,-40.739f,
            162.434f,200.617f,38.000f,18.000f,-40.739f,
            145.992f,227.368f,48.000f,29.000f,-40.739f,
            182.466f,260.104f,56.000f,29.000f,-40.739f,
            212.044f,228.828f,53.000f,22.000f,-40.739f,
            210.357f,253.771f,22.000f,30.000f,-40.739f,
            129.074f,181.121f,16.000f,76.000f,-40.739f,
            0.000f,0.000f,210.000f,186.000f,-40.739f,
            525.840f,452.911f,188.000f,210.000f,-40.739f,
        };
        static readonly float[] Gates={
            461.866f,206.554f,473.014f,223.481f,4, // w1141850307
            563.778f,203.454f,544.232f,221.213f,2, // w1141850308
            980.316f,206.391f,992.552f,224.888f,2, // w1141850309
            989.113f,191.110f,1010.464f,197.664f,2, // w1141850310
            963.641f,214.223f,962.159f,234.108f,2, // w1141850311
            901.086f,202.738f,882.861f,219.887f,2, // w1141850312
            815.563f,204.402f,798.712f,220.235f,2, // w1141850313
            647.083f,203.304f,629.724f,219.312f,2, // w1141850314
            729.521f,204.107f,713.959f,218.830f,2, // w1141850315
            473.014f,223.481f,461.480f,236.693f,2, // w1203989950
            473.014f,223.481f,476.211f,228.360f,4, // w1203989950
            476.211f,228.360f,470.776f,246.107f,2, // w1203989950
            555.644f,198.147f,540.059f,212.230f,2, // w1256768765
            640.174f,198.292f,623.288f,212.704f,2, // w1256768766
            724.296f,198.025f,708.084f,212.913f,2, // w1256768767
            808.774f,198.743f,791.920f,212.733f,2, // w1256768768
            893.032f,199.314f,880.238f,210.202f,2, // w1256768769
            983.952f,-202.590f,1007.326f,-216.519f,2, // w1203989908
            966.483f,-216.483f,978.064f,-240.580f,2, // w1203989909
            945.260f,-214.934f,941.616f,-237.400f,2, // w1203989910
            508.910f,-201.336f,536.456f,-217.010f,2, // w1203989915
            440.431f,-237.695f,451.477f,-240.346f,2, // w1203989916
            425.767f,-233.115f,440.431f,-237.695f,4, // w1203989916
            425.767f,-233.115f,425.330f,-238.678f,4, // w1203989916
            425.330f,-238.678f,444.246f,-247.976f,2, // w1203989916
            425.820f,-214.300f,425.767f,-233.115f,4, // w1203989917
            843.989f,-198.312f,871.412f,-215.201f,2, // w1248731967
            840.945f,-205.890f,871.399f,-230.140f,2, // w1248731968
            761.632f,-199.654f,787.812f,-215.075f,2, // w1248731969
            758.817f,-207.429f,777.048f,-221.811f,2, // w1248731970
            677.001f,-203.219f,703.516f,-214.574f,2, // w1248731971
            674.573f,-207.937f,703.515f,-229.038f,2, // w1248731972
            592.402f,-200.267f,619.328f,-211.449f,2, // w1248731973
            588.879f,-208.400f,610.828f,-227.966f,2, // w1248731974
            508.676f,-208.985f,524.631f,-222.332f,2, // w1248731975
            351.132f,-200.087f,353.839f,-220.235f,4, // w1203989920
            353.839f,-220.235f,354.735f,-226.550f,4, // w1203989920
            354.735f,-226.550f,370.906f,-236.123f,2, // w1203989920
            353.839f,-220.235f,373.503f,-227.772f,2, // w1203989921
            261.853f,-200.808f,264.646f,-221.163f,4, // w1203989922
            264.646f,-221.163f,265.466f,-227.413f,4, // w1203989922
            265.466f,-227.413f,281.713f,-237.051f,2, // w1203989922
            264.646f,-221.163f,285.727f,-228.834f,2, // w1203989923
            186.355f,-201.424f,188.836f,-220.455f,4, // w1203989924
            188.836f,-220.455f,189.093f,-221.996f,0, // w1203989924
            189.093f,-221.996f,189.913f,-228.245f,4, // w1203989924
            189.913f,-228.245f,206.160f,-237.884f,2, // w1203989924
            188.836f,-220.455f,210.297f,-228.056f,2, // w1203989925
            111.021f,-202.035f,113.991f,-220.958f,4, // w1203989926
            113.991f,-220.958f,114.289f,-223.063f,0, // w1203989926
            114.289f,-223.063f,115.110f,-229.313f,4, // w1203989926
            115.110f,-229.313f,131.356f,-238.951f,2, // w1203989926
            113.991f,-220.958f,135.856f,-228.614f,2, // w1203989927
            30.976f,-202.683f,34.281f,-222.290f,4, // w1203989928
            34.281f,-222.290f,34.558f,-224.113f,0, // w1203989928
            34.558f,-224.113f,35.454f,-230.428f,4, // w1203989928
            35.454f,-230.428f,51.625f,-240.001f,2, // w1203989928
            34.281f,-222.290f,59.877f,-229.039f,2, // w1203989929
            -39.087f,-203.254f,-35.746f,-221.441f,4, // w1203989930
            -35.746f,-221.441f,-34.377f,-229.352f,4, // w1203989930
            -34.377f,-229.352f,-18.520f,-238.522f,2, // w1203989930
            -35.746f,-221.441f,-14.502f,-228.298f,2, // w1203989931
            -113.697f,-203.858f,-111.106f,-222.455f,4, // w1203989932
            -111.106f,-222.455f,-110.721f,-224.766f,0, // w1203989932
            -110.721f,-224.766f,-109.900f,-231.016f,4, // w1203989932
            -109.900f,-231.016f,-93.729f,-240.589f,2, // w1203989932
            -111.106f,-222.455f,-89.177f,-230.063f,2, // w1203989933
            -189.157f,-204.477f,-186.524f,-223.638f,4, // w1203989934
            -186.524f,-223.638f,-186.322f,-225.396f,0, // w1203989934
            -186.322f,-225.396f,-185.426f,-231.710f,4, // w1203989934
            -185.426f,-231.710f,-169.321f,-241.359f,2, // w1203989934
            -186.524f,-223.638f,-165.677f,-230.007f,2, // w1203989935
            -263.692f,-205.086f,-261.316f,-222.706f,4, // w1203989936
            -261.316f,-222.706f,-261.007f,-224.952f,0, // w1203989936
            -261.007f,-224.952f,-260.186f,-231.202f,4, // w1203989936
            -260.186f,-231.202f,-243.940f,-240.840f,2, // w1203989936
            -261.316f,-222.706f,-236.972f,-232.159f,2, // w1203989937
            -337.414f,-205.676f,-334.484f,-223.114f,4, // w1203989938
            -334.484f,-223.114f,-333.596f,-228.366f,4, // w1203989938
            -333.596f,-228.366f,-318.421f,-241.700f,2, // w1203989938
            -334.484f,-223.114f,-313.762f,-231.075f,2, // w1203989939
            254.357f,-200.868f,253.855f,-229.339f,4, // w1257924417
            253.855f,-229.339f,269.569f,-257.524f,2, // w1257924417
            -294.058f,201.705f,-293.824f,222.357f,4, // w1141850297
            -229.996f,202.192f,-229.051f,220.911f,4, // w1141850298
            -154.166f,201.774f,-153.960f,219.941f,4, // w1141850299
            -76.528f,202.498f,-76.277f,221.024f,4, // w1141850300
            12.712f,203.327f,12.941f,222.135f,4, // w1141850301
            98.874f,204.180f,99.480f,216.988f,0, // w1141850302
            99.480f,216.988f,99.697f,221.684f,4, // w1141850302
            179.454f,204.924f,178.825f,222.888f,4, // w1141850303
            250.964f,205.571f,252.132f,222.250f,0, // w1141850304
            252.132f,222.250f,252.181f,224.451f,4, // w1141850304
            314.180f,206.155f,314.335f,225.950f,4, // w1141850305
            406.502f,206.999f,406.290f,226.979f,4, // w1141850306
            -296.859f,223.446f,-307.877f,233.332f,2, // w1203989940
            -293.824f,222.357f,-296.859f,223.446f,4, // w1203989940
            -293.824f,222.357f,-292.794f,226.939f,4, // w1203989940
            -292.794f,226.939f,-303.340f,243.809f,2, // w1203989940
            -232.065f,222.715f,-243.083f,232.601f,2, // w1203989941
            -229.051f,220.911f,-232.065f,222.715f,4, // w1203989941
            -229.051f,220.911f,-228.000f,226.208f,4, // w1203989941
            -228.000f,226.208f,-238.545f,243.078f,2, // w1203989941
            -153.960f,219.941f,-173.404f,236.306f,2, // w1203989942
            -153.960f,219.941f,-153.055f,227.754f,4, // w1203989942
            -153.055f,227.754f,-163.842f,247.868f,2, // w1203989942
            -76.277f,221.024f,-91.896f,236.647f,2, // w1203989943
            -76.277f,221.024f,-76.371f,229.083f,4, // w1203989943
            -76.371f,229.083f,-84.180f,247.291f,2, // w1203989943
            12.941f,222.135f,-1.959f,231.974f,2, // w1203989944
            12.941f,222.135f,13.478f,228.445f,4, // w1203989944
            13.478f,228.445f,0.911f,243.888f,2, // w1203989944
            99.697f,221.684f,86.078f,233.413f,2, // w1203989945
            99.697f,221.684f,100.136f,229.356f,4, // w1203989945
            100.136f,229.356f,89.944f,249.088f,2, // w1203989945
            178.825f,222.888f,165.355f,233.695f,2, // w1203989946
            178.825f,222.888f,179.565f,229.507f,4, // w1203989946
            179.565f,229.507f,163.343f,249.286f,2, // w1203989946
            252.181f,224.451f,238.932f,235.012f,2, // w1203989947
            252.181f,224.451f,253.301f,229.630f,4, // w1203989947
            253.301f,229.630f,242.160f,246.881f,2, // w1203989947
            314.335f,225.950f,298.674f,236.240f,2, // w1203989948
            314.335f,225.950f,315.431f,231.178f,4, // w1203989948
            315.431f,231.178f,305.577f,247.320f,2, // w1203989948
            406.290f,226.979f,388.988f,231.095f,2, // w1203989949
            406.290f,226.979f,406.706f,233.124f,4, // w1203989949
            406.706f,233.124f,392.265f,240.415f,2, // w1203989949
            29.561f,203.491f,29.613f,234.197f,4, // w1257924418
            29.613f,234.197f,18.598f,259.257f,2, // w1257924418
            -1024.055f,201.783f,-1024.040f,209.675f,12, // D18
            -1024.040f,209.675f,-1036.740f,232.975f,10, // D18
            -1024.040f,209.675f,-1041.140f,220.475f,10, // D18
            -934.276f,201.616f,-934.260f,210.376f,12, // D17
            -934.260f,210.376f,-946.960f,233.676f,10, // D17
            -934.260f,210.376f,-951.360f,221.176f,10, // D17
            -844.136f,201.449f,-844.119f,210.384f,12, // D16
            -844.119f,210.384f,-856.819f,233.684f,10, // D16
            -844.119f,210.384f,-861.219f,221.184f,10, // D16
            -754.331f,201.282f,-754.313f,211.239f,12, // D15
            -754.313f,211.239f,-767.013f,234.539f,10, // D15
            -754.313f,211.239f,-771.413f,222.039f,10, // D15
            -665.049f,201.117f,-665.030f,211.223f,12, // D14
            -665.030f,211.223f,-677.730f,234.523f,10, // D14
            -665.030f,211.223f,-682.130f,222.023f,10, // D14
            -580.044f,200.959f,-580.024f,211.736f,12, // D13
            -580.024f,211.736f,-592.724f,235.036f,10, // D13
            -580.024f,211.736f,-597.124f,222.536f,10, // D13
            -496.108f,200.803f,-496.087f,212.304f,12, // D12
            -496.087f,212.304f,-508.787f,235.604f,10, // D12
            -496.087f,212.304f,-513.187f,223.104f,10, // D12
            -411.763f,200.647f,-411.742f,212.080f,12, // D11
            -411.742f,212.080f,-424.442f,235.380f,10, // D11
            -411.742f,212.080f,-428.842f,222.880f,10, // D11
        };
        static readonly float[] StandLines={
            98.941f,-263.500f,98.941f,-313.400f,172.356f,-263.500f,172.356f,-313.400f,241.554f,-263.500f,
            241.554f,-313.400f,306.237f,-263.500f,306.237f,-313.400f,379.570f,-263.500f,379.570f,-313.400f,
            -302.823f,-263.500f,-302.823f,-313.400f,-223.509f,-263.500f,-223.509f,-313.400f,-136.498f,-263.500f,
            -136.498f,-313.400f,-57.177f,-263.500f,-57.177f,-313.400f,22.894f,-263.500f,22.894f,-313.400f,
            779.997f,-263.500f,779.997f,-313.400f,858.140f,-263.500f,858.140f,-313.400f,947.419f,-263.500f,
            947.419f,-313.400f,982.868f,-263.500f,982.868f,-313.400f,1005.230f,-263.500f,1005.230f,-313.400f,
            447.534f,-263.500f,447.534f,-313.400f,530.017f,-263.500f,530.017f,-313.400f,614.327f,-263.500f,
            614.327f,-313.400f,702.041f,-263.500f,702.041f,-313.400f,636.918f,263.500f,636.918f,313.400f,
            -286.589f,263.500f,-286.589f,313.400f,-221.838f,263.500f,-221.838f,313.400f,-146.800f,263.500f,
            -146.800f,313.400f,-69.073f,263.500f,-69.073f,313.400f,20.182f,263.500f,20.182f,313.400f,
            106.901f,263.500f,106.901f,313.400f,186.035f,263.500f,186.035f,313.400f,259.440f,263.500f,
            259.440f,313.400f,321.550f,263.500f,321.550f,313.400f,413.503f,263.500f,413.503f,313.400f,
            483.471f,263.500f,483.471f,313.400f,551.428f,263.500f,551.428f,313.400f,721.158f,263.500f,
            721.158f,313.400f,805.896f,263.500f,805.896f,313.400f,890.019f,263.500f,890.019f,313.400f,
            969.360f,263.500f,969.360f,313.400f,1017.632f,263.500f,1017.632f,313.400f,992.578f,263.500f,
            992.578f,313.400f,-1016.840f,263.500f,-1016.840f,313.400f,-927.060f,263.500f,-927.060f,313.400f,
            -836.919f,263.500f,-836.919f,313.400f,-747.113f,263.500f,-747.113f,313.400f,-657.830f,263.500f,
            -657.830f,313.400f,-572.824f,263.500f,-572.824f,313.400f,-488.887f,263.500f,-488.887f,313.400f,
            -404.542f,263.500f,-404.542f,313.400f,
        };

    }
}
