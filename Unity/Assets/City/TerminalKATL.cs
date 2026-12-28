using System;
using UnityEngine;

namespace ReCivil
{
    // Hartsfield–Jackson Atlanta. Terminal, midpoint and gate geometry use WGS84.
    // Outline and passenger bridge survey © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalKATL : Form
    {
        public const double Lat=33.6406115, Lon=-84.4325881;
        const float Spin=0, Tau=6.28318530718f;
        const int Cream=0xdfdfd9,Alloy=0xc5c9cb,Stone=0xb9b7af,GlassBlue=0x385962;
        const int Roof=0x9b9faa,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x3b6978,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xe6b548;
        const float Degree=Tau/360f;
        readonly bool near;
        readonly float cr,sr;
        TerminalKATL(Batch target,Vector3 position,float radians,bool detail) : base(target,position,radians) {
            near=detail;
            cr=Mathf.Cos(Spin+radians);sr=Mathf.Sin(Spin+radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalKATL(target,origin,radians,detail);
            form.Shells();
            form.HeadHouse();
            form.Galleries();
            form.International();
            form.Tower();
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
            Beam(Rotate(a,Spin),Rotate(b,Spin),r,rgb,41,sides);
        }

        static Vector3 Point(int i) {return P(Plan[i*2],Plan[i*2+1]);}
        // This test intentionally skips upper-level walks, the forecourt, paved stands
        // and garages. Their coverage needs different treatment from the floor plate.
        public static bool Covers(float east,float north) {
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                int k=Partitions[shape];if(k>10 || k==8)continue;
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
        static readonly float[] Slab={15.2f,13.75f,13.4f,13.65f,13.4f,13.8f,15.55f,12.8f,10.1f,17.2f,10.1f,
            12.75f,12.75f,12.75f,12.75f,12.75f,12.8f,8.1f,8.7f,-.014f,5.37f};
        void Shells() {
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                int k=Partitions[shape],first=Partitions[shape+1];
                float y=Slab[k];
                bool park=k>=11 && k<=15,over=k==8 || k==20;
                int colour=k==19?0xacaba5:park?0x888a8b:k==9?0xe1e2de:k==0?0x858889:k==16?0x798c90:0xbcbdb9;
                for(int j=Partitions[shape+4];j<Partitions[shape+5];j+=3) {
                    var a=Point(Index[j]);var b=Point(Index[j+1]);var c=Point(Index[j+2]);
                    Tri(Y(a,y),Y(b,y),Y(c,y),colour,k==19||park?43:40);
                    if(over) {
                        if(Cross(b-a,c-a)<0)m.Tri(At(Y(a,4.91f)),At(Y(b,4.91f)),At(Y(c,4.91f)),0x798582,42);
                        else m.Tri(At(Y(a,4.91f)),At(Y(c,4.91f)),At(Y(b,4.91f)),0x798582,42);
                    }
                }
                if(k==19)continue;
                if(k==20) {
                    // A low, open arcade carrying the outer ETFE bearings.
                    int end=Ends[Partitions[shape+2]];
                    for(int j=first;j<end;j++) {
                        var a=Point(j);var b=Point(j+1==end?first:j+1);
                        Band(a,b,-Normal(b-a),4.91f,y,Concrete,43);
                    }
                    continue;
                }
                for(int ring=Partitions[shape+2];ring<Partitions[shape+3];ring++) {
                    int end=Ends[ring];var a=Point(end-1);
                    for(int j=first;j<end;j++) {
                        var b=Point(j);var n=-Normal(b-a);
                        if((a-b).sqrMagnitude>.0001f) {
                            if(park)ParkingWall(a,b,n,y);
                            else Skin(k,a,b,n,y);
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
        void Skin(int k,Vector3 a,Vector3 b,Vector3 n,float y) {
            bool modern=k==9 || k==10 || k==6 || k==1 && (a.z+b.z)>630, utility=k>=17;
            bool head=k==0 || k==10 || k==16, over=k==8;
            float lo=over?4.91f:-.9f,foot=over?5.52f:head?1.08f:4.92f;
            float cornice=utility?y-1.87f:over?y-.68f:modern?y-1.18f:y-2.36f;
            int skin=modern?0x537780:head?0x364952:utility?0x50565a:0x425964;
            var run=b-a;float length=run.magnitude;
            int baseTint=over?Alloy:utility?0xb2a997:head?0xa9a9a7:0xa29f98;
            Band(a,b,n,lo,foot,baseTint,43);
            Band(a,b,n,foot,cornice,skin,modern?18:16);
            Band(a,b,n,cornice,y,modern?Cream:k==0?0xd3cfc5:0xc7c8c3,41);
            if(!near || length<.9f)return;
            float sill=over?5.87f:head?2.97f:5.51f;
            Band(a,b,n,foot,sill,head?0x576369:0xbebebb,41,.07f);
            if(cornice-sill>3.6f)Band(a,b,n,cornice-1.92f,cornice-1.69f,Alloy,41,.117f);
            Band(a,b,n,cornice-.25f,cornice+.13f,Charcoal,41,.18f);
            if(y-cornice>1.5f)Band(a,b,n,y-.43f,y-.15f,0x919999,41,.14f);
            Top(Y(a,y),Y(b,y),Y(b+n*.67f,y),Y(a+n*.67f,y),Alloy);
            Band(a,b,n,y-.38f,y,0xb8bdbd,41,.67f);
            Wall(Y(a,y-.38f),Y(b,y-.38f),Y(b+n*.67f,y-.38f),Y(a+n*.67f,y-.38f),-Vector3.up,0x686e70);
            int divisions=Math.Max(1,(int)Math.Round(length/(modern?3.4f:4.5f)));
            var dir=run/length;
            for(int j=0;j<divisions;j++) {
                var s=Between(a,b,(.35f+j)/divisions);
                bool post=(j%3)==1;
                var d=dir*(post?.205f:.072f);
                Band(s-d,s+d,n,post&&!over?-.15f:sill,cornice,post?Alloy:0x809092,41,post?.265f:.175f);
                if(post && !head && !over && length>7 && !utility) {
                    var q=s-dir*2.12f;
                    Band(q-dir*1.63f,q+dir*1.63f,n,.22f,3.66f,0x686a67,40,.108f);
                    Band(q-dir*1.69f,q+dir*1.69f,n,3.66f,3.99f,Charcoal,41,.155f);
                }
            }
        }
        void ParkingWall(Vector3 a,Vector3 b,Vector3 n,float y) {
            float length=(a-b).magnitude;
            Band(a,b,n,-.85f,y,0x464b4d,43);
            int floors=y<14?4:5;
            for(int floor=1;floor<=floors;floor++) {
                float high=y*floor/floors;
                Band(a,b,n,high-1.22f,high,Concrete,43,.21f);
                if(near)Band(a,b,n,high-.26f,high+.03f,0xd3d1ca,43,.28f);
            }
            if(!near || length<2)return;
            int bays=Math.Max(1,(int)Math.Round(length/8.9f));var axis=(b-a).normalized;
            for(int j=0;j<bays;j++) {
                var p=Between(a,b,(.5f+j)/bays);
                Band(p-axis*.42f,p+axis*.42f,n,-.33f,y,0x98978e,43,.31f);
            }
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


        // Building-only masks in the WGS frame. Roads continue under the curb shelters.
        // Each row is centre east, centre north, width, depth and bearing in degrees.
        public static readonly float[] ExtraMasks={
            -1105.1f,110.5f,264,57,0, -1104.8f,-69.4f,264,58,0,      // ETFE
            -1315,28,23,132,0, -1288,-13.7f,36,8,0, -1288,55.9f,36,8,0, // MARTA
            -1079.5f,210.9f,188,139,0, -1099,-169,209,141,0,       // hourly
            -1224,-115,46,47,0, -1187,-96,44,11,0, -1114,-96,44,12,0,
            -1206.5f,257.9f,63,196,0, -1098,321.5f,159,69,0,       // daily
            -1122.2f,-291.5f,279,98,0, -966,-274.4f,38,65,0,
            1296,59.7f,146,57,0, 1380,46,25,30,0,1402,37,23,12,0, // international
            1259.6f,11.4f,12,45,0,1338,-1.5f,152,21,0,
            1009,122,31,31,0,1020,146,27,26,0,1035,167,31,27,0,   // ATC
            1065.7f,192.1f,56,52,0
        };
        // The 174 ft truss chord runs from terminal bearings to 21 ft concrete piers.
        // The envelope projects past both bearing lines. Its developed span is longer.
        static Vector3 Arc(float x,float t,int side,float chord) {
            float knuckle=4*t*(1-t),distance=53.0352f*t;
            float h=15.41f-8.97f*t+knuckle*(14.69f+1.65f*t);
            float pitch=(58.76f-117.52f*t-8.97f+6.6f*t*(2-3*t))/53.0352f;
            float dy=chord/Mathf.Sqrt(1+pitch*pitch);
            return V(x,h+dy,(side>0?84.08f:-43.96f)+side*(distance-pitch*dy));
        }
        void Forecourt(int side) {
            const float length=263.3472f;
            const int bays=18;
            int across=near?14:8;
            float center=side>0?-1105.1f:-1104.8f;
            float left=center-length*.5f;
            for(int i=0;i<=bays;i++) {
                float x=left+length*i/bays;
                var pier=Arc(x,1,side,0);
                if(side<0 && i==0) {
                    // The canopy end sits over the garage entry. Its bearing
                    // rests on the arcade deck, preserving the lane below.
                    Box(1.75f,3.048f,5.36f,6.4008f,0xb9b6ab,43,pier.x,pier.z);
                } else Box(1.75f,3.048f,-.7f,6.4008f,0xb9b6ab,43,pier.x,pier.z);
                if(near) {
                    Box(2.16f,3.05f,5.86f,6.48f,0xd1cdc6,43,pier.x,pier.z);
                    Box(1.2f,1.71f,6.48f,6.69f,Charcoal,41,pier.x,pier.z);
                }
                for(int j=0;j<across;j++) {
                    float t0=j/(float)across,t1=(j+1)/(float)across;
                    var bottom=Arc(x,t0,side,.05f);var next=Arc(x,t1,side,.05f);
                    var top=Arc(x,t0,side,2.66f);var tip=Arc(x,t1,side,2.66f);
                    if(near || i==0 || i==bays) {
                        Tube(bottom,next,.249f,Cream,near?6:4);
                        Tube(top,tip,.233f,Alloy,near?6:4);
                        Tube(bottom,top,.18f,Cream);
                        if(j+1==across)Tube(next,tip,.18f,Cream);
                    }
                    if(i==bays)continue;
                    float right=x+length/bays;
                    var r=Arc(right,t0,side,2.66f);var e=Arc(right,t1,side,2.66f);
                    var a=Up(top,.21f);var b=Up(tip,.21f);var c=Up(e,.21f);var d=Up(r,.21f);
                    if(near) {
                        // Shallow inflated foil cushions, continuous transverse seams and
                        // paired diagonals on the underside of the compression chord.
                        var hub=Up((a+b+c+d)*.25f,.31f);
                        Tri(a,b,hub,0xd8dfdf);Tri(b,c,hub,0xd2dcdc);
                        Tri(c,d,hub,0xe2e5e2);Tri(d,a,hub,0xdce2df);
                        Tube(top,r,.137f,Silver);
                        if(j+1==across)Tube(tip,e,.14f,Silver);
                        Tube(top,e,.119f,Alloy);
                        Tube(tip,r,.119f,Alloy);
                        Tube(Up(top,.26f),Up(tip,.26f),.112f,Cream);
                        if((j%4)==2) {
                            var lamp=Up(bottom,-.29f);
                            Box(.96f,.43f,lamp.y-.21f,lamp.y+.07f,0xe8dfbb,5,lamp.x,lamp.z);
                        }
                    } else Top(a,b,c,d,0xd9dedf);
                    Wall(Up(a,-.082f),Up(b,-.082f),Up(c,-.082f),Up(d,-.082f),-Vector3.up,0xbecaca,42);
                    if(j==across-1) {
                        Tube(next,Arc(right,1,side,.05f),.25f,Cream);
                        if(near) {
                            var c0=Up(next,-1.12f);var c1=Arc(right,1,side,.05f);
                            // A dedicated information fascia along the garage edge.
                            Band(c0,c1,P(0,side),5.21f,6.05f,side<0?0x334966:0x484f54,41,.26f);
                        }
                    }
                }
            }
            // Two above-grade crossings through each structure, between truss stations.
            foreach(int bay in new[]{5,12}) {
                float x=left+(bay+.5f)*length/bays;
                var door=P(x,side>0?96:-53);var garage=P(x,side>0?144:-103);
                Passage(door,garage,5.84f,5.68f,10.36f);
                if(!near)continue;
                for(int support=-1;support<=1;support+=2) {
                    var hanger=P(x+support*3.06f,side>0?119:-79);
                    Tube(Y(hanger,5.57f),Arc(hanger.x,.66f,side,.14f),.124f,Alloy);
                    Tube(Y(hanger,5.57f),Y(hanger-P(support*.5f,0),5.77f),.167f,Cream);
                }
            }
            if(!near)return;
            // Raised curbs with a break at each drop-off crossing. The roadway
            // remains owned by the street network, including across the clear span.
            float threshold=side>0?99.1f:-57.06f;
            float divider=side>0?119.87f:-77.33f;
            Box(262.87f,3.19f,-.28f,.18f,0xbfc0bb,43,center,threshold+side*1.48f);
            Box(262.67f,.232f,.18f,.214f,0xd6b041,42,center,threshold+side*2.93f);
            for(int bay=0;bay<5;bay++) {
                float ax=-1209+bay*50.6f;
                if(bay==1 || bay==3)continue;
                Box(35.4f,1.96f,-.25f,.165f,0xc9c8c0,43,ax,divider);
                for(int j=-1;j<=1;j++) {
                    var pole=V(ax+13.18f*j,.165f,divider);
                    Tube(pole,Y(pole,2.53f),.114f,Graphite,6);
                    Box(.34f,1.47f,2.51f,3.16f,side<0?0x326398:0x39464e,41,pole.x,pole.z);
                    Box(.38f,1.31f,2.91f,3.03f,0xd6dfdb,41,pole.x,pole.z);
                }
            }
            for(int bay=1;bay<18;bay+=2) {
                float ax=left+length*bay/bays;
                float z=side>0?136.88f:-96.83f;
                Box(1.93f,.124f,1.53f,4.54f,side>0?0x48565e:0x3a6183,41,ax,z-side*1.54f);
                Box(1.39f,.148f,3.77f,4.13f,0xe3e4db,41,ax,z-side*1.536f);
                var high=Arc(ax,.46f,side,-.02f);
                Tube(high,Up(high,-.94f),.086f,Charcoal);
                Box(1.86f,.91f,high.y-1.24f,high.y-.92f,0x666c6d,41,ax,high.z);
                Box(1.68f,.81f,high.y-1.36f,high.y-1.234f,0xffebbb,5,ax,high.z);
            }
            // Door surrounds sit on the facade. Keep the two street centre lines open.
            for(int i=0;i<8;i++) {
                float x=-1211+30.14f*i,z=side>0?99.15f:-57.06f;
                Box(11.7f,2.16f,4.6f,5.12f,0xb4bab9,41,x,z+.93f*side);
                Box(10.45f,.47f,3.32f,4.67f,side>0?0x4b5356:0x34577b,42,x,z+.48f*side);
                for(int k=-2;k<=2;k++)Box(.16f,.27f,-.2f,3.39f,Alloy,41,x+1.86f*k,z+.38f*side);
                for(int k=-2;k<=2;k++)Drum(6,.134f,.134f,-.16f,1.06f,Graphite,41,x+2.19f*k,z+side*2.38f);
            }
        }
        void ParkingDeck(float cx,float cz,int cols,int rows,float height) {
            if(near) {
                for(int j=0;j<rows;j++) {
                    float z=cz+(j-(rows-1)*.5f)*15.8f;
                    var a=V(cx-cols*1.38f,height+.044f,z);
                    Ribbon(a,a+P(cols*2.76f,0),.102f,0xcac9bd);
                    for(int i=0;i<=cols;i++) {
                        var p=a+P(i*2.76f,0);
                        Ribbon(p-P(0,5.16f),p+P(0,5.16f),.118f,0xb1b2ae);
                    }
                }
            }
            for(int k=-1;k<=1;k+=2) {
                float x=cx+k*(cols*1.38f-4.3f),z=cz+k*(rows-1)*7.9f;
                Box(7.2f,9.7f,height-.39f,height+3.9f,0xc8c6bd,43,x,z);
                Box(7.8f,10.3f,height+3.9f,height+4.28f,Silver,41,x,z);
            }
        }
        void HeadHouse() {
            Forecourt(-1);Forecourt(1);
            Passage(P(-1309,-13.73f),P(-1270,-13.64f),6.7f,5.9f,11.7f);
            Passage(P(-1309,55.82f),P(-1270,55.9f),6.7f,5.9f,11.7f);
            Vault(-1225,19,28,51,15.2f,7.91f,0x647f84,true);
            Vault(-1315,24,12.8f,103,12.8f,2.9f,0x8da4ac,false);
            ParkingDeck(-1098,-168,68,8,12.75f);
            ParkingDeck(-1079,211,61,8,12.75f);
            ParkingDeck(1299,60,48,3,12.75f);
            ParkingDeck(-1123,-291,92,5,12.75f);
            ParkingDeck(-1128,322,69,4,12.75f);
            ParkingDeck(-1206,225,18,7,12.75f);
            if(!near)return;
            for(int i=0;i<6;i++) {
                float x=-1167+31.3f*i;
                for(int s=-1;s<=1;s+=2) {
                    float z=21+38.1f*s;
                    Box(17.3f,10.1f,15.13f,16.42f,0x767c7c,41,x,z);
                    for(int j=0;j<3;j++)Vent(x-5.12f+5.12f*j,z,16.42f);
                }
                Box(23.1f,4.68f,15.18f,15.97f,0x667476,41,x,20);
                Box(22.7f,4.35f,15.97f,16.23f,0x9daeb2,18,x,20);
            }
        }


        void Vent(float x,float z,float y) {
            Box(3.65f,4.31f,y-.10f,y+1.31f,0x878b8c,40,x,z);
            Box(3.82f,4.4f,y+1.31f,y+1.54f,0xc9c9c4,41,x,z);
            Drum(7,1.35f,1.21f,y+1.54f,y+1.74f,0x64696b,40,x,z);
        }
        void Vault(float x,float z,float width,float depth,float foot,float lift,int tint,bool glass) {
            int count=near?12:6;
            var baseA=V(x-width*.5f,foot-.12f,z-depth*.5f);
            for(int i=0;i<count;i++) {
                float t0=i/(float)count,t1=(i+1f)/count;
                var p=Up(baseA+P(width*t0,0),4*lift*t0*(1-t0)+.53f);
                var q=Up(baseA+P(width*t1,0),4*lift*t1*(1-t1)+.53f);
                var end=P(0,depth);
                Top(p,q,q+end,p+end,tint,glass?18:40);
                Wall(p,q,Y(q,foot-.12f),Y(p,foot-.12f),P(0,-1),GlassBlue,16);
                Wall(p+end,q+end,Y(q+end,foot-.12f),Y(p+end,foot-.12f),P(0,1),GlassBlue,16);
                if(i==0)Band(p,p+end,P(-1,0),foot-.12f,p.y,Graphite);
                if(i+1==count)Band(q,q+end,P(1,0),foot-.12f,q.y,Graphite);
                if(!near)continue;
                if(glass || i%3==0)Tube(p,p+end,.109f,Silver);
                int bars=Math.Max(2,(int)Math.Round(depth/(glass?5.7f:13.8f)));
                for(int j=0;j<=bars;j++) {
                    var dz=end*(j/(float)bars);
                    Tube(p+dz,q+dz,glass?.172f:.116f,Cream);
                }
            }
        }
        // Low concourse roofs are interrupted by raised mechanical penthouses
        // and long strips of daylight. Stop before the full-width transfer halls.
        void Services(float x,float a,float b,int k,float offset=0) {
            float y=Slab[k];int bays=Math.Max(1,(int)Math.Round((b-a)/47.8f));
            float step=(b-a)/bays;
            for(int j=0;j<bays;j++) {
                float z=a+(j+.5f)*step;
                float dx=((j+k)%2==0?-4.1f:3.8f)+offset;
                float w=k==5?5.4f:7.3f;
                Box(w,step*.58f,y-.07f,y+1.43f,0x81888a,41,x+dx,z);
                Box(w+.25f,step*.58f+.26f,y+1.43f,y+1.73f,0xa3a7a7,40,x+dx,z);
                if(!near)continue;
                Vent(x+dx,z-5.2f,y+1.73f);Vent(x+dx,z+5.2f,y+1.73f);
                Box(3.1f,step*.64f,y-.035f,y+.54f,0x6f777a,41,x-dx,z);
                Box(2.79f,step*.63f,y+.54f,y+.91f,0x73929b,18,x-dx,z);
                for(int s=-3;s<=3;s++)
                    Box(2.96f,.145f,y+.91f,y+1.01f,Alloy,41,x-dx,z+s*step*.09f);
                var u=V(x+dx,y+.255f,z+step*.32f);
                Tube(u,u+P(-dx*2,0),.22f,0x838886);
            }
        }
        void Lounge(float x,float z,float width,float depth,float lo,float hi,int skin) {
            var q=Rect(width,depth,lo,x,z);
            var b=Rect(width+1.15f,depth+.86f,hi,x,z);
            Loft(q,b,skin,18,false);
            Box(width+1.48f,depth+1.39f,hi,hi+.83f,Cream,41,x,z);
            if(!near)return;
            for(int i=0;i<4;i++) {
                var u=q[i];var v=q[(i+1)%4];var A=b[i];var B=b[(i+1)%4];
                int bays=Math.Max(1,(int)Math.Round((v-u).magnitude/3.13f));
                var n=Normal(v-u);
                for(int j=0;j<bays;j++)Tube(Between(u,v,j/(float)bays),Between(A,B,j/(float)bays),.128f,0xbcc4c6);
                for(int j=1;j<=2;j++)Tube(Between(u,A,j/3f),Between(v,B,j/3f),.105f,Alloy);
                Tube(A+n*.18f,B+n*.18f,.25f,0xe2e0db);
            }
        }
        void BClub() {
            // 24,914 square feet above B18. The bottom chords are visible
            // below the windows, and the end of each truss projects past its pier.
            const float x=-307.12f,z=52.34f,w=67.9f,d=34.08f;
            Box(w,d,16.33f,17.88f,0x9ba0a1,41,x,z);
            var baseRing=Rect(w,d,16.33f,x,z);
            Wall(baseRing[0],baseRing[1],baseRing[2],baseRing[3],-Vector3.up,Graphite);
            Lounge(x,z,w-.58f,d-.63f,17.88f,24.74f,0x416877);
            Box(38.4f,13.7f,25.54f,27.55f,0xb5b6b3,41,x,z);
            for(int i=-1;i<=1;i++) {
                float line=z+i*14.4f;
                for(int s=-1;s<=1;s+=2)Box(.77f,1.43f,13.36f,16.35f,0xc0bfb9,43,x+15.35f*s,line);
                if(!near)continue;
                var a=V(x-w*.49f,14.22f,line);
                var b=V(x+w*.49f,14.22f,line);
                Tube(a,b,.31f,Graphite);Tube(Up(a,2),Up(b,2),.29f,Alloy);
                for(int k=0;k<18;k++)Tube(Up(Between(a,b,k/18f),k%2*2),Up(Between(a,b,(k+1)/18f),(k+1)%2*2),.19f,Silver);
            }
            if(near)for(int i=-2;i<=2;i++)Vent(x+i*6.5f,z,27.55f);
        }
        void Galleries() {
            Services(-910,-350,-92,1);Services(-909,138,317,1);
            Lounge(-923,391.1f,38.3f,40,13.68f,17.55f,0x537180);
            Vault(-923,391.1f,30.2f,38.9f,18.38f,2.84f,0xb0b8bb,false);
            Services(-610,-334,3,2);Services(-610,72,319,2);
            Lounge(-609,30,92.7f,22.91f,13.34f,18.39f,GlassBlue);
            Vault(-610,30,39,21.55f,19.22f,3.54f,0x64818c,true);
            Box(43.8f,21,13.36f,15.42f,0xb3b9b9,40,-606,-359);
            Services(-308,-312,-18,3);Services(-308,81,343,3);
            Vault(-307,9,58,24.2f,13.65f,4.07f,0x71878f,true);
            BClub();
            Services(-2,-306,8,4);Services(-2,90,262,4);
            Lounge(-2,34,90.1f,18.36f,13.36f,17.8f,0x527280);
            Vault(-2,34,54.55f,17,18.63f,2.76f,0x7c949e,true);
            Drum(8,19.42f,18.04f,13.37f,16.24f,0x52747d,16,-2,286);
            Drum(8,18.52f,6.33f,16.24f,17.27f,Cream,41,-2,286);
            Drum(8,6.43f,5.87f,17.27f,17.99f,Teal,18,-2,286);
            // Retain operational D bridge coordinates throughout the widening.
            Services(302,-314,-13,5);Services(302,75,286,5);
            Lounge(299,27,79,21,13.74f,19.22f,0x567680);
            Vault(299,27,41,18.7f,20.05f,3.1f,0x849da6,true);
            Services(633,-367,-119,6);Services(633,133,345,6);
            Lounge(653,3,61.78f,195.25f,15.5f,19.12f,0x4a6975);
            Vault(653,3,28.72f,188.24f,19.95f,3.13f,0xa8b0b4,false);
            Vault(579,4,60.3f,42.8f,15.55f,4.75f,0x8d9ea3,true);
            Vault(727,3,41.8f,62,15.55f,3.3f,0x95a1a7,true);
            Vault(814,3,71.1f,16.38f,15.55f,2.13f,0xacb8bb,false);
            foreach(var p in new[]{P(644.63f,364.7f),P(655.7f,381.66f)})Tube(Y(p,-.15f),Y(p,5.12f),.86f,Concrete,7);
            if(!near)return;
            for(int i=0;i<Stops.Length;i+=4) {
                var a=V(Stops[i],.032f,Stops[i+1]);var b=V(Stops[i+2],.032f,Stops[i+3]);
                var n=Normal(b-a);var axis=(b-a).normalized;
                Ribbon(a,b,.81f,0x777670,43);
                Ribbon(Up(a,.017f),Up(b,.017f),.36f,Yellow,42);
                for(int k=0;k<3;k++) {
                    var t=Up(a,.036f)+axis*(k*2.14f+.41f);
                    Ribbon(t-n*1.27f,t+n*1.27f,.28f,Yellow,42);
                }
            }
        }


        // Jackson's north edge rises and folds back to the apron. Two independent
        // curves describe its high white shell and lower, projecting blue visor.
        static Vector3 Jackson(float t,float u) {
            float wave=Mathf.Sin(t*Tau*.5f);
            float x=1216.88f+197.3f*t;
            float apron=-49.35f+24.8f*S(t,.878f,1);
            float curb=-9.74f-4.42f*Sq(Mathf.Sin(t*Tau+.11f))+2.25f*wave;
            float crest=17.52f+9.17f*wave-2.23f*Mathf.Sin(t*Tau*1.32f);
            float h=crest+(20.16f-crest)*u+5.63f*u*(1-u);
            return V(x,h,curb+(apron-curb)*u);
        }
        static Vector3 Visor(float t,float u) {
            float bend=Mathf.Sin(t*Tau*.5f);
            float offset=2.75f+19.1f*bend;
            float x=1249.55f+159.2f*t;
            float start=Jackson((x-1216.88f)/197.3f,0).z;
            return V(x,15.85f+2.82f*bend+(.55f-1.03f*t)*u+.95f*u*(1-u),start-.13f+(offset+.13f)*u);
        }
        void International() {
            int cuts=near?66:22,count=near?6:3;
            for(int i=0;i<cuts;i++) {
                float t=i/(float)cuts,v=(i+1f)/cuts;
                for(int j=0;j<count;j++) {
                    float u=j/(float)count,w=(j+1f)/count;
                    var a=Jackson(t,u);var b=Jackson(v,u);var c=Jackson(v,w);var d=Jackson(t,w);
                    Top(a,b,c,d,0xe3e4df,40);
                    if(i==0 || i+1==cuts) {
                        var p=i==0?a:b;var q=i==0?d:c;
                        Wall(p,q,Y(q,10.01f),Y(p,10.01f),P(i==0?-1:1,0),0x567682,18);
                    }
                    if(near && i%3==0)Tube(a,d,.078f,0xbec5c3);
                }
                for(int side=0;side<=1;side++) {
                    var a=Jackson(t,side);var b=Jackson(v,side);
                    var n=P(0,side==0?1:-1);
                    Wall(a,b,Up(b,-1.09f),Up(a,-1.09f),n,Cream,41);
                    Wall(Up(a,-1.09f),Up(b,-1.09f),Y(b,10.01f),Y(a,10.01f),n,side==0?0x447487:0x62828e,18);
                    if(!near)continue;
                    Tube(Up(a,-1.03f)+n*.11f,Up(b,-1.03f)+n*.11f,.135f,Alloy);
                    Tube(Y(a,10.05f)+n*.103f,Up(a,-1.03f)+n*.103f,.108f,Silver);
                    for(int j=1;j<=3;j++) {
                        var lo=Between(Y(a,10.1f),Up(a,-1.14f),j*.25f);
                        var hi=Between(Y(b,10.1f),Up(b,-1.14f),j*.25f);
                        Tube(lo+n*.122f,hi+n*.122f,.077f,0x9caeb1);
                    }
                }
            }
            for(int i=0;i<cuts;i++) {
                float t=i/(float)cuts,v=(i+1f)/cuts;
                for(int j=0;j<3;j++) {
                    var a=Visor(t,j/3f);var b=Visor(v,j/3f);
                    var c=Visor(v,(j+1)/3f);var d=Visor(t,(j+1)/3f);
                    Top(a,b,c,d,0x91acaf,18);
                    Wall(Up(a,-.32f),Up(b,-.32f),Up(c,-.32f),Up(d,-.32f),-Vector3.up,0x628892,18);
                    if(j==2) {
                        Wall(Up(d,.12f),Up(c,.12f),Up(c,-.75f),Up(d,-.75f),P(0,1),Cream,41);
                        if(near)Tube(Up(d,-.76f),Up(c,-.76f),.14f,Silver);
                    }
                    if(i==0 || i+1==cuts) {
                        var p=i==0?a:b;var q=i==0?d:c;
                        Wall(p,q,Up(q,-.42f),Up(p,-.42f),P(i==0?-1:1,0),Alloy,41);
                    }
                    if(near)Tube(Up(a,-.38f),Up(d,-.38f),.146f,Cream);
                }
                if(i%6==3 && i>5 && i<cuts-3) {
                    var low=Y(Visor(t,.42f),7.06f);
                    Tube(low,Up(Visor(t,.42f),-.28f),.326f,Alloy,6);
                    Tube(Up(low,4.55f),Up(Visor(t,.94f),-.33f),.212f,Cream);
                }
            }
            // The elevated connector passes over the departures carriageway.
            Passage(P(1259.68f,-15.32f),P(1259.43f,33.65f),10.56f,12.56f,16.44f);
            Lounge(1259.5f,37.2f,12.52f,9.6f,12.64f,16.66f,0x537382);
            ApproachLoop();
            // F's narrower south spine leads into the larger airside club and
            // outdoor terrace, with separate daylight strips over the gates.
            Services(1178.9f,-329,-218,9);
            Vault(1179.1f,-151.8f,24.8f,116.1f,17.2f,3.51f,0xc2c7c8,false);
            Lounge(1194.2f,-71.2f,61.7f,31.56f,17.14f,24.51f,0x427285);
            Vault(1194.2f,-71.2f,58,29.52f,25.34f,2.46f,0xd9dcd8,false);
            Box(18,26,17.14f,17.67f,0x9d9180,43,1234.08f,-72);
            for(int j=-1;j<=1;j+=2) {
                Band(P(1225,-72+13*j),P(1243,-72+13*j),P(0,j),17.67f,19.05f,0x65818a,18);
                Tube(V(1225,19.05f,-72+13*j),V(1243,19.05f,-72+13*j),.105f,Silver);
            }
            Band(P(1243,-85),P(1243,-59),P(1,0),17.67f,19.05f,0x65818a,18);
            if(near)for(int i=0;i<8;i++)Vent(1171.5f,-45.1f+i*9.5f,17.2f);
        }
        static Vector3 Ramp(int i) {
            int k=2*i;float x=Boulevard[k],z=Boulevard[k+1];
            float ramp=i<=6?T(x,1494.749f,1389.46f):i>=27?T(x,1473.892f,1406.61f):1f;
            return V(x,7.11f*ramp+.042f,z);
        }
        static Vector3 Edge(int i) {
            int count=Boulevard.Length/2;
            if(i==0)return Normal(Ramp(1)-Ramp(0));
            if(i==count-1)return Normal(Ramp(i)-Ramp(i-1));
            var a=Normal(Ramp(i)-Ramp(i-1));var b=Normal(Ramp(i+1)-Ramp(i));
            return (a+b)/(1+Vector3.Dot(a,b));
        }
        const float BoulevardHalf=6.45f;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            for(int i=0;i<Boulevard.Length/2-1;i++) {
                var a=Ramp(i);var b=Ramp(i+1);
                var u=Edge(i)*BoulevardHalf;var v=Edge(i+1)*BoulevardHalf;
                deck.Quad(Rotate(a-u,Spin),Rotate(a+u,Spin),Rotate(b+v,Spin),Rotate(b-v,Spin));
            }
            // The approach rises from level one onto the third-level
            // departures viaduct. Both coincide with this road surface.
            return deck.Graded(origin,RoadFloor.Levels.First|RoadFloor.Levels.Third);
        }
        void ApproachLoop() {
            for(int i=0;i<Boulevard.Length/2-1;i++) {
                var a=Ramp(i);var b=Ramp(i+1);var nx=Edge(i);var ny=Edge(i+1);
                const float w=BoulevardHalf;
                Top(a-nx*w,a+nx*w,b+ny*w,b-ny*w,0x717777,43);
                var underA=Up(a,-1.07f);var underB=Up(b,-1.07f);
                Wall(underA-nx*w,underA+nx*w,underB+ny*w,underB-ny*w,-Vector3.up,0x898b86,43);
                for(int s=-1;s<=1;s+=2) {
                    var p=a+s*w*nx;var q=b+s*w*ny;
                    if(s<0 && (i==25 || i==26)) {
                        // The upper curb is flush with the passenger walk. Leave
                        // an open connection between the pavement and the lobby.
                        var innerP=V(p.x,p.y,-10.16f);var innerQ=V(q.x,q.y,-10.16f);
                        Top(Up(p,.161f),Up(q,.161f),Up(innerQ,.161f),Up(innerP,.161f),0xb9b9b3,43);
                        Wall(p,q,Up(q,.161f),Up(p,.161f),P(0,1),0xc9c7ba,43);
                        Wall(Up(p,-1.07f),Up(q,-1.07f),Up(innerQ,-1.07f),Up(innerP,-1.07f),-Vector3.up,Concrete,43);
                        var e=i==25?p:q;var h=i==25?innerP:innerQ;
                        Wall(Up(e,-1.07f),Up(h,-1.07f),Up(h,.161f),Up(e,.161f),P(i==25?-1:1,0),0x969a97,43);
                        if(near) {
                            var lip=Up(p,.194f)-P(0,.22f);var end=Up(q,.194f)-P(0,.22f);
                            Ribbon(lip,end,.246f,Yellow);
                            int posts=(int)Math.Round((q-p).magnitude/2.86f);
                            for(int j=0;j<posts;j++) {
                                var pt=Between(lip,end,(j+.43f)/posts)-P(0,.73f);
                                Drum(6,.135f,.135f,pt.y-.093f,pt.y+1.12f,0x687278,41,pt.x,pt.z);
                                Drum(6,.139f,.139f,pt.y+.8f,pt.y+.95f,Cream,41,pt.x,pt.z);
                            }
                        }
                        continue;
                    }
                    Wall(Up(p,-1.07f),Up(q,-1.07f),Up(q,.96f),Up(p,.96f),s*nx,Concrete,43);
                    var u=p-s*.55f*nx;var v=q-s*.55f*ny;
                    Top(Up(p,.96f),Up(q,.96f),Up(v,.96f),Up(u,.96f),0xd3d2c9,43);
                    Wall(Up(u,.96f),Up(v,.96f),v,u,-s*nx,Concrete,43);
                    if(!near)continue;
                    Ribbon(Up(u-s*.41f*nx,.029f),Up(v-s*.41f*ny,.029f),.167f,Cream,43);
                }
                if(near) {
                    int lines=Math.Max(1,(int)Math.Round((b-a).magnitude/9.8f));
                    for(int j=0;j<lines;j++)Ribbon(Up(Between(a,b,j/(float)lines),.027f),Up(Between(a,b,(j+.46f)/lines),.027f),.14f,Cream,43);
                }
            }
            // Individual pier offsets from the mapped ground-level drives.
            for(int j=0;j<PierFaces.Length;j+=5) {
                float y=PierFaces[j+4];
                var foot=V(PierFaces[j],y,PierFaces[j+1]);
                var p=V(PierFaces[j+2],y,PierFaces[j+3]);
                Tube(Y(foot,-.28f),Up(foot,-1.01f),.58f,0xbebbb3,7);
                if((foot-p).sqrMagnitude>1)Tube(Up(foot,-1.85f),Up(p,-1.02f),.43f,Concrete,5);
            }
            for(int j=0;j<5;j++) {
                float x=1273.3f+28.85f*j;
                Box(11.4f,1.41f,7.19f,10.37f,0x314c57,18,x,-9.48f);
                Box(12.81f,2.43f,10.36f,10.83f,0xd7d9d5,41,x,-8.62f);
                if(!near)continue;
                Box(10.7f,.23f,9.97f,10.34f,0x38475e,42,x,-8.69f);
                for(int q=-3;q<=3;q++)Box(.118f,.225f,7.28f,9.99f,0xc5cbcc,41,x+1.72f*q,-8.68f);
                Tube(V(x,5.82f,-5),V(x,6.37f,2.95f),.473f,Concrete,6);
                Tube(V(x,-.19f,-5),V(x,6.16f,-5),.59f,Concrete,7);
            }
        }
        const float Tx=1008.87f,Tz=121.86f;
        void Collar(float lo,float hi,float r0,float r1,int col,int style,int n=20) {
            Drum(near?n:Math.Min(12,n),r0,r1,lo,hi,col,style,Tx,Tz);
        }
        void Tower() {
            // Atlanta Tower, OSM w169785102. The 121 m mark includes the rooftop arrays.
            Collar(7.47f,70.68f,6.34f,6.09f,0xc7c4bb,43,12);
            Collar(70.68f,77.2f,6.09f,8.48f,0xb8b5ae,43,12);
            Collar(77.2f,78.2f,8.48f,10.61f,0xd0cec6,41);
            Collar(78.2f,80.13f,10.61f,10.61f,Alloy,41);
            Collar(80.13f,83.51f,9.18f,9.23f,0x545f67,40);
            Collar(83.51f,84.2f,9.23f,10.98f,0x696f72,41);
            Collar(84.2f,86.07f,10.98f,11.12f,0xc4c6c4,41);
            Collar(86.07f,88.51f,11.12f,11.37f,0x304e5c,18);
            Collar(88.51f,90.82f,11.37f,11.54f,0xc8c9c6,41);
            Collar(90.82f,93.7f,11.54f,11.75f,0x536f81,18);
            Collar(93.7f,95.04f,11.75f,11.85f,0x394c59,18);
            Collar(95.04f,99.76f,11.85f,12.22f,0x57727f,18);
            Collar(99.76f,100.71f,12.22f,12.31f,0xd0cfc7,41);
            Collar(100.71f,103.31f,12.31f,10.26f,0xb0b7b9,41);
            Collar(103.31f,104.25f,10.26f,8.22f,0xd1d3cd,41);
            Collar(104.25f,107.12f,8.22f,8.47f,0xb7babc,41,12);
            Collar(107.12f,111.48f,8.47f,9.93f,0x263d49,18,12);
            Collar(111.48f,112.35f,9.95f,9.95f,Charcoal,41,12);
            Collar(112.35f,114.17f,9.95f,8.58f,0xc8cbca,41,12);
            Collar(114.17f,114.87f,8.58f,8.58f,Graphite,41,12);
            Collar(114.87f,118.9f,4.76f,4.52f,0x9fa5a7,41,10);
            Collar(118.9f,119.51f,4.88f,4.88f,Cream,41,10);
            var core=P(Tx,Tz);
            for(int i=0;i<6;i++) {
                var baseLamp=Y(core+Polar(4,0,i*Tau/6),119.51f);
                Tube(baseLamp,Up(baseLamp,1.27f),.084f,Graphite);
                Drum(6,.216f,.216f,120.78f,121,0xff5450,5,baseLamp.x,baseLamp.z);
            }
            if(!near)return;
            for(int i=0;i<12;i++) {
                float a=Tau*i/12;
                var u=core+Polar(6.39f,8.09f,a);var v=core+Polar(6.13f,70.8f,a);
                Tube(u,v,.076f,0x979990);
                Tube(v,core+Polar(9.81f,77.62f,a),.493f,0xdad8d1,6);
                Tube(core+Polar(8.52f,107,a),core+Polar(10.07f,111.39f,a),.133f,Silver);
                Tube(core+Polar(8.12f,114.86f,a),core+Polar(8.12f,115.78f,a),.072f,Alloy);
                Tube(core+Polar(8.12f,115.78f,a),core+Polar(8.12f,115.78f,a+Tau/12),.066f,Alloy);
                if(i%3==1)Tube(core+Polar(7.69f,114.84f,a),core+Polar(7.69f,120.85f,a),.083f,Graphite);
                for(int j=1;j<20;j++) {
                    float y=8.1f+j*3.12f,r=6.365f-.0124f*j;
                    Tube(core+Polar(r,y,a),core+Polar(r,y,a+Tau/12),.056f,0x949792);
                }
            }
            for(int i=0;i<40;i++) {
                float a=i*Tau/40;
                float k=i%2==0?1f:.98769f;
                Tube(core+Polar(11.15f*k,86.01f,a),core+Polar(11.4f*k,88.55f,a),.084f,Alloy);
                Tube(core+Polar(11.58f*k,90.74f,a),core+Polar(12.32f*k,100.47f,a),.083f,0x6c7680);
            }
            for(int i=0;i<2;i++)Vent(1060+9*i,195,8.7f);
        }


        void Boarding() {
            // The measured graph is shared across the seven boarding galleries. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                int mask=(int)Gates[k+4];
                bool arm=(mask&2)!=0,branch=(mask&4)!=0,international=(mask&8)!=0;
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var axis=(b-a).normalized;var side=Normal(axis);
                var width=side*(arm?1.57f:2.03f);
                float h=arm?8.48f:9.53f,lo=arm?4.95f:5.17f;
                var u=Y(a-axis*(arm?1.04f:1.23f),h);var v=Y(b+axis*(arm?.27f:1.45f),h);
                if(!near) {
                    Top(u+width,v+width,v-width,u-width,Alloy,41);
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
                    Wall(x,z,Y(z,lo),Y(x,lo),n,arm?0x879298:0x5a6872,16);
                    x+=n*.07f;z+=n*.07f;
                    Wall(x,z,Up(z,-.6f),Up(x,-.6f),n,Alloy,41);
                    Wall(Y(x,lo),Y(z,lo),Y(z,lo+.63f),Y(x,lo+.63f),n,Cream,41);
                    if(arm) {
                        // Telescoping sleeve and the two joints between sections.
                        var p=Between(x,z,.46f)+n*.08f;
                        var r=z+n*.08f;
                        Wall(Up(p,-.52f),Up(r,-.52f),Y(r,lo+.54f),Y(p,lo+.54f),n,0x849397,16);
                        for(int j=0;j<2;j++) {
                            var o=Between(p,r,j*.52f)+n*.065f;var e=o+axis*.35f;
                            Wall(o,e,Y(e,lo),Y(o,lo),n,Alloy,41);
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


        static readonly float[] Boulevard={
                1494.749f,53.718f,1480.882f,52.829f,1468.171f,52.884f,1455.942f,54.563f,1443.167f,58.455f,
                1431.892f,63.526f,1369.377f,95.717f,1364.462f,97.874f,1353.057f,100.832f,1333.265f,102.655f,
                1232.453f,102.644f,1221.890f,99.909f,1215.669f,96.428f,1204.662f,86.087f,1200.311f,79.782f,
                1197.090f,72.488f,1195.155f,64.760f,1194.748f,53.107f,1195.933f,46.780f,1200.404f,35.938f,
                1203.505f,31.457f,1207.458f,27.043f,1217.261f,18.670f,1221.196f,16.190f,1231.416f,12.665f,
                1252.097f,10.030f,1262.696f,9.496f,1406.601f,9.485f,1417.950f,9.485f,1429.263f,10.286f,
                1443.519f,12.420f,1464.802f,13.088f,1473.892f,14.066f,
        };
        static readonly float[] Stops={
                -43.790f,346.508f,-43.790f,372.508f,24.596f,341.774f,24.596f,367.774f,46.451f,304.620f,
                72.451f,304.620f,50.572f,271.418f,76.572f,271.418f,-49.841f,262.943f,-75.841f,262.943f,
                -51.993f,222.556f,-77.993f,222.556f,-47.093f,179.995f,-73.093f,179.995f,41.788f,227.899f,
                67.788f,227.899f,42.454f,187.672f,68.454f,187.672f,-52.125f,139.358f,-78.125f,139.358f,
                42.760f,147.254f,68.760f,147.254f,-48.343f,102.539f,-74.343f,102.539f,-54.626f,62.016f,
                -80.626f,62.016f,42.870f,106.300f,68.870f,106.300f,46.353f,70.767f,72.353f,70.767f,
                -47.163f,-2.381f,-73.163f,-2.381f,40.507f,-7.766f,66.507f,-7.766f,-44.139f,-44.867f,
                -70.139f,-44.867f,29.253f,-51.408f,29.253f,-25.408f,-45.465f,-88.733f,-71.465f,-88.733f,
                -40.247f,-130.081f,-66.247f,-130.081f,46.190f,-85.701f,72.190f,-85.701f,38.309f,-133.361f,
                64.309f,-133.361f,-45.128f,-171.854f,-71.128f,-171.854f,-43.410f,-214.916f,-69.410f,-214.916f,
                43.964f,-173.575f,69.964f,-173.575f,-41.791f,-258.090f,-67.791f,-258.090f,41.792f,-221.668f,
                67.792f,-221.668f,-41.382f,-299.253f,-67.382f,-299.253f,41.529f,-261.065f,67.529f,-261.065f,
                -32.779f,-337.537f,-58.779f,-337.537f,24.787f,-336.448f,24.787f,-362.448f,39.753f,-295.720f,
                65.753f,-295.720f,-47.132f,306.670f,-73.132f,306.670f,671.355f,257.388f,671.355f,283.388f,
                590.685f,214.017f,564.685f,214.017f,611.275f,271.973f,611.275f,245.973f,658.570f,316.021f,
                658.570f,342.021f,692.540f,366.865f,718.540f,366.865f,592.266f,325.322f,566.266f,325.322f,
                660.653f,197.211f,660.653f,223.211f,593.285f,143.741f,567.285f,143.741f,673.221f,142.140f,
                699.221f,142.140f,592.603f,75.103f,566.603f,75.103f,590.574f,-59.168f,564.574f,-59.168f,
                593.383f,-131.185f,567.383f,-131.185f,719.068f,-54.010f,745.068f,-54.010f,660.711f,-140.560f,
                660.711f,-114.560f,591.931f,-198.810f,565.931f,-198.810f,680.588f,-193.429f,706.588f,-193.429f,
                593.212f,-250.353f,567.212f,-250.353f,674.520f,-257.497f,700.520f,-257.497f,608.983f,-307.083f,
                608.983f,-333.083f,678.552f,-322.024f,704.552f,-322.024f,675.329f,-372.548f,701.329f,-372.548f,
                806.450f,47.473f,806.450f,73.473f,800.052f,-43.613f,800.052f,-69.613f,853.317f,-38.913f,
                853.317f,-64.913f,861.761f,52.906f,861.761f,78.906f,719.201f,69.858f,719.201f,95.858f,
                264.351f,-351.920f,264.351f,-377.920f,266.946f,-306.433f,240.946f,-306.433f,345.040f,-268.402f,
                371.040f,-268.402f,265.322f,-262.846f,239.322f,-262.846f,341.285f,-223.813f,367.285f,-223.813f,
                262.048f,-220.187f,236.048f,-220.187f,342.951f,-192.909f,368.951f,-192.909f,260.093f,-182.751f,
                234.093f,-182.751f,263.251f,-140.365f,237.251f,-140.365f,340.381f,-148.031f,366.381f,-148.031f,
                256.207f,-106.060f,230.207f,-106.060f,338.473f,-106.827f,364.473f,-106.827f,345.342f,-66.102f,
                371.342f,-66.102f,339.333f,-32.615f,365.333f,-32.615f,260.590f,-53.371f,234.590f,-53.371f,
                265.255f,-20.361f,239.255f,-20.361f,348.867f,3.650f,374.867f,3.650f,338.806f,59.786f,
                364.806f,59.786f,338.732f,100.862f,364.732f,100.862f,259.570f,99.929f,233.570f,99.929f,
                339.786f,139.708f,365.786f,139.708f,349.277f,180.090f,375.277f,180.090f,255.307f,132.148f,
                229.307f,132.148f,248.416f,159.109f,222.416f,159.109f,340.575f,214.046f,366.575f,214.046f,
                256.535f,194.429f,230.535f,194.429f,354.892f,239.919f,380.892f,239.919f,344.655f,261.317f,
                370.655f,261.317f,248.738f,223.480f,222.738f,223.480f,249.501f,253.864f,223.501f,253.864f,
                342.425f,298.423f,368.425f,298.423f,246.755f,279.332f,220.755f,279.332f,350.520f,320.233f,
                376.520f,320.233f,340.371f,336.724f,366.371f,336.724f,282.040f,347.236f,282.040f,373.236f,
                270.428f,324.447f,244.428f,324.447f,250.573f,308.683f,224.573f,308.683f,345.314f,-306.880f,
                371.314f,-306.880f,-343.825f,-341.552f,-369.825f,-341.552f,-265.408f,-330.200f,-239.408f,-330.200f,
                -266.655f,-297.001f,-240.655f,-297.001f,-349.789f,-299.741f,-375.789f,-299.741f,-266.429f,-250.225f,
                -240.429f,-250.225f,-349.801f,-253.391f,-375.801f,-253.391f,-268.094f,-208.140f,-242.094f,-208.140f,
                -280.458f,-165.201f,-280.458f,-139.201f,-340.293f,-204.519f,-340.293f,-230.519f,-266.451f,-112.449f,
                -240.451f,-112.449f,-349.713f,-157.620f,-349.713f,-183.620f,-343.023f,-112.689f,-369.023f,-112.689f,
                -279.606f,-75.746f,-279.606f,-49.746f,-347.832f,-69.879f,-373.832f,-69.879f,-260.427f,-24.579f,
                -234.427f,-24.579f,-350.641f,-25.919f,-376.641f,-25.919f,-270.608f,123.734f,-270.608f,149.734f,
                -352.160f,89.862f,-378.160f,89.862f,-352.776f,135.163f,-378.776f,135.163f,-262.905f,167.302f,
                -236.905f,167.302f,-352.167f,176.389f,-378.167f,176.389f,-265.377f,213.705f,-239.377f,213.705f,
                -352.595f,226.567f,-378.595f,226.567f,-260.653f,260.079f,-234.653f,260.079f,-265.318f,307.066f,
                -239.318f,307.066f,-352.532f,268.197f,-378.532f,268.197f,-352.223f,312.200f,-378.223f,312.200f,
                -351.025f,353.491f,-377.025f,353.491f,-262.610f,357.579f,-236.610f,357.579f,-257.788f,41.200f,
                -231.788f,41.200f,-260.347f,76.165f,-234.347f,76.165f,-355.943f,42.108f,-381.943f,42.108f,
                1143.952f,-361.594f,1117.952f,-361.594f,1212.385f,-360.063f,1238.385f,-360.063f,1127.031f,-291.176f,
                1101.031f,-291.176f,1224.384f,-288.945f,1250.384f,-288.945f,1125.677f,-220.134f,1099.677f,-220.134f,
                1242.656f,-200.443f,1268.656f,-200.443f,1123.823f,-152.215f,1097.823f,-152.215f,1272.855f,-129.938f,
                1298.855f,-129.938f,1318.193f,-83.166f,1344.193f,-83.166f,1122.951f,-82.787f,1096.951f,-82.787f,
                1123.072f,36.380f,1097.072f,36.380f,1117.750f,-26.296f,1091.750f,-26.296f,-566.943f,-332.789f,
                -540.943f,-332.789f,-647.957f,-338.529f,-673.957f,-338.529f,-565.357f,-292.123f,-539.357f,-292.123f,
                -656.394f,-293.675f,-682.394f,-293.675f,-566.480f,-246.777f,-540.480f,-246.777f,-654.322f,-241.955f,
                -680.322f,-241.955f,-564.948f,-198.361f,-564.948f,-172.361f,-563.463f,-151.238f,-537.463f,-151.238f,
                -643.068f,-182.747f,-643.068f,-208.747f,-585.270f,-102.962f,-585.270f,-76.962f,-653.596f,-127.976f,
                -679.596f,-127.976f,-643.342f,-67.403f,-643.342f,-93.403f,-570.579f,-54.041f,-544.579f,-54.041f,
                -571.311f,-8.995f,-545.311f,-8.995f,-650.758f,-9.694f,-676.758f,-9.694f,-566.563f,69.980f,
                -540.563f,69.980f,-660.414f,62.905f,-686.414f,62.905f,-569.389f,121.300f,-543.389f,121.300f,
                -639.325f,120.449f,-639.325f,94.449f,-567.005f,181.589f,-541.005f,181.589f,-656.772f,163.206f,
                -682.772f,163.206f,-568.641f,224.649f,-542.641f,224.649f,-655.733f,213.631f,-681.733f,213.631f,
                -570.485f,266.748f,-544.485f,266.748f,-650.233f,259.486f,-676.233f,259.486f,-570.630f,314.267f,
                -544.630f,314.267f,-652.033f,300.804f,-678.033f,300.804f,-653.533f,341.845f,-679.533f,341.845f,
                -571.093f,352.593f,-545.093f,352.593f,-876.441f,-359.587f,-850.441f,-359.587f,-879.273f,-310.996f,
                -853.273f,-310.996f,-873.235f,-243.893f,-847.235f,-243.893f,-864.989f,-197.719f,-838.989f,-197.719f,
                -869.761f,-155.848f,-843.761f,-155.848f,-873.243f,-106.460f,-847.243f,-106.460f,-876.324f,-64.504f,
                -850.324f,-64.504f,-875.997f,-18.602f,-849.997f,-18.602f,-868.054f,61.018f,-842.054f,61.018f,
                -862.697f,90.404f,-836.697f,90.404f,-866.595f,139.178f,-840.595f,139.178f,-868.521f,180.407f,
                -842.521f,180.407f,-876.080f,225.602f,-850.080f,225.602f,-866.334f,266.629f,-840.334f,266.629f,
                -864.759f,303.858f,-838.759f,303.858f,-876.002f,347.243f,-850.002f,347.243f,-872.317f,388.794f,
                -846.317f,388.794f,-876.572f,427.770f,-850.572f,427.770f,-917.207f,441.546f,-917.207f,467.546f,
                -953.005f,444.135f,-953.005f,470.135f,771.196f,360.949f,797.196f,360.949f,813.452f,368.132f,
                839.452f,368.132f,
        };
        static readonly float[] PierFaces={
                1448.097f,51.016f,1449.699f,56.465f,3.084f,1425.166f,65.337f,1425.804f,66.661f,4.566f,
                1404.728f,78.076f,1404.512f,77.625f,5.542f,1383.040f,87.029f,1383.674f,88.355f,6.497f,
                1366.113f,92.432f,1367.834f,96.394f,7.152f,1349.981f,95.424f,1350.880f,101.033f,7.152f,
                1326.024f,108.331f,1325.836f,102.654f,7.152f,1288.248f,107.628f,1288.404f,102.650f,7.152f,
                1268.013f,107.617f,1268.340f,102.648f,7.152f,1254.443f,107.607f,1254.884f,102.646f,7.152f,
                1208.049f,95.195f,1210.931f,91.977f,7.152f,1195.066f,70.455f,1196.483f,70.062f,7.152f,
                1196.901f,45.740f,1196.425f,45.587f,7.152f,1236.861f,6.255f,1237.908f,11.838f,7.152f,
                1270.006f,3.817f,1270.142f,9.495f,7.152f,1294.097f,3.815f,1294.209f,9.494f,7.152f,
                1318.105f,3.812f,1318.193f,9.492f,7.152f,1342.113f,3.810f,1342.177f,9.490f,7.152f,
                1366.121f,3.808f,1366.162f,9.488f,7.152f,1390.129f,3.806f,1390.146f,9.486f,7.152f,
                1410.226f,3.805f,1410.164f,9.485f,6.776f,1450.674f,6.969f,1450.200f,12.630f,2.546f,
        };

        // Simplified surveyed outlines with explicit rings and constrained roof triangles.
        static readonly float[] Plan={
                -1271.700f,93.060f,-1271.520f,-51.120f,-1250.460f,-51.120f,-1250.640f,-57.060f,-959.760f,-57.060f,
                -959.940f,-18.720f,-973.620f,-18.720f,-973.620f,-3.780f,-996.660f,-4.320f,-996.840f,15.660f,
                -970.920f,15.480f,-970.920f,33.480f,-996.840f,33.660f,-996.840f,46.080f,-983.880f,45.000f,
                -984.060f,52.920f,-974.340f,53.100f,-974.340f,59.690f,-959.400f,59.760f,-959.580f,99.180f,
                -1251.000f,99.180f,-1250.820f,93.060f,-983.910f,44.920f,-977.910f,44.920f,-977.810f,35.420f,
                -970.910f,35.420f,-970.810f,6.120f,-939.110f,6.220f,-939.010f,-3.680f,-973.620f,-3.880f,
                -973.610f,-18.680f,-959.910f,-18.680f,-959.810f,-57.080f,-920.710f,-88.680f,-920.710f,-370.980f,
                -911.710f,-370.980f,-911.710f,-368.080f,-898.910f,-368.080f,-899.210f,-5.280f,-891.010f,-5.380f,
                -876.610f,11.020f,-866.510f,13.720f,-853.410f,14.020f,-853.310f,26.920f,-874.210f,26.920f,
                -874.210f,36.320f,-898.710f,36.120f,-899.310f,131.520f,-900.510f,132.420f,-900.510f,417.020f,
                -948.010f,417.020f,-947.910f,391.620f,-945.110f,391.620f,-945.110f,370.320f,-935.410f,370.320f,
                -935.410f,352.920f,-926.410f,352.920f,-926.410f,328.020f,-918.310f,328.020f,-918.110f,132.120f,
                -959.580f,99.140f,-959.410f,59.720f,-974.340f,59.620f,-974.340f,53.100f,-974.410f,53.020f,
                -983.910f,52.920f,-666.350f,36.540f,-666.450f,17.840f,-658.550f,10.440f,-639.250f,10.340f,
                -639.250f,9.540f,-627.350f,9.240f,-627.450f,-5.660f,-624.450f,-6.060f,-624.250f,-343.260f,
                -633.350f,-343.260f,-633.450f,-375.660f,-577.850f,-376.060f,-578.250f,-343.360f,-596.150f,-343.460f,
                -597.550f,-138.360f,-596.550f,-138.360f,-596.550f,-144.160f,-588.350f,-144.160f,-588.350f,-136.160f,
                -597.550f,-136.060f,-598.650f,15.740f,-562.650f,15.840f,-554.250f,23.740f,-554.650f,40.740f,
                -562.550f,47.840f,-574.150f,47.940f,-574.150f,44.840f,-575.650f,44.840f,-575.650f,46.140f,
                -596.750f,46.440f,-596.350f,333.740f,-605.450f,333.740f,-605.550f,355.640f,-624.450f,355.740f,
                -624.450f,216.340f,-631.850f,216.240f,-631.850f,202.340f,-624.550f,202.340f,-624.350f,64.540f,
                -627.350f,64.540f,-627.250f,62.340f,-639.350f,62.340f,-639.150f,47.640f,-647.550f,47.640f,
                -647.550f,44.240f,-658.350f,44.240f,-363.140f,16.820f,-363.240f,4.020f,-354.740f,-8.180f,
                -321.940f,-7.980f,-321.940f,-149.580f,-330.840f,-149.480f,-330.740f,-157.680f,-321.840f,-157.580f,
                -321.540f,-189.080f,-329.040f,-189.080f,-328.940f,-204.180f,-321.740f,-204.280f,-321.540f,-321.880f,
                -312.540f,-321.880f,-312.340f,-343.280f,-321.740f,-343.180f,-322.640f,-344.380f,-322.540f,-350.780f,
                -288.440f,-350.580f,-288.640f,-343.380f,-293.340f,-343.380f,-293.840f,-28.280f,-291.940f,-28.180f,
                -291.740f,-15.780f,-292.240f,-15.680f,-292.040f,-13.080f,-293.840f,-12.980f,-293.840f,-10.680f,
                -262.840f,-10.580f,-251.840f,2.320f,-251.840f,19.420f,-257.740f,26.420f,-293.640f,26.120f,
                -293.740f,37.420f,-287.740f,37.420f,-289.540f,40.220f,-277.740f,40.020f,-277.740f,68.220f,
                -290.040f,68.220f,-293.840f,66.020f,-293.740f,85.220f,-286.340f,85.220f,-286.640f,99.120f,
                -293.740f,99.020f,-293.540f,143.320f,-287.040f,143.520f,-286.740f,182.420f,-293.540f,182.520f,
                -293.740f,239.320f,-286.540f,239.320f,-286.640f,253.420f,-293.740f,253.520f,-293.940f,356.220f,
                -321.940f,356.420f,-321.940f,233.720f,-328.940f,233.520f,-329.040f,184.020f,-321.840f,183.920f,
                -321.840f,123.820f,-329.140f,123.720f,-329.040f,95.620f,-321.840f,95.620f,-322.040f,68.120f,
                -335.040f,68.120f,-334.940f,40.120f,-331.040f,40.120f,-334.840f,37.520f,-322.040f,37.620f,
                -321.940f,33.520f,-336.340f,33.220f,-336.240f,28.320f,-354.540f,28.620f,-55.200f,36.400f,
                -70.100f,33.200f,-62.500f,20.400f,-60.100f,20.300f,-57.700f,15.900f,-16.200f,15.700f,
                -16.200f,4.500f,-24.200f,4.500f,-24.300f,-18.300f,-16.300f,-18.300f,-16.300f,-34.400f,
                -18.400f,-34.400f,-18.500f,-49.700f,-16.300f,-49.700f,-16.200f,-314.200f,12.300f,-313.900f,
                12.000f,1.200f,19.400f,1.100f,22.200f,4.000f,22.200f,14.600f,15.900f,14.500f,
                15.900f,12.700f,12.000f,12.700f,12.100f,20.400f,56.400f,20.500f,58.700f,24.900f,
                61.100f,24.900f,70.100f,40.700f,32.800f,48.600f,32.700f,53.800f,12.100f,53.900f,
                11.900f,98.600f,19.700f,98.700f,19.700f,114.100f,11.900f,114.100f,12.100f,148.500f,
                18.800f,148.600f,18.800f,179.800f,16.600f,179.800f,16.900f,196.700f,12.000f,196.700f,
                12.000f,238.200f,13.800f,238.100f,13.700f,253.400f,12.100f,253.500f,12.100f,268.100f,
                21.100f,275.100f,21.100f,296.900f,12.400f,304.700f,2.500f,304.700f,2.500f,308.900f,
                -0.600f,311.900f,-0.600f,314.100f,-3.800f,314.200f,-3.800f,312.200f,-7.400f,308.800f,
                -7.400f,304.800f,-16.600f,304.800f,-25.900f,297.400f,-26.100f,275.100f,-16.300f,267.500f,
                -16.300f,172.800f,-22.900f,172.700f,-23.200f,144.700f,-20.700f,144.700f,-20.700f,138.000f,
                -16.000f,138.000f,-16.000f,82.900f,-25.700f,82.900f,-25.800f,50.000f,-30.900f,50.000f,
                -30.900f,48.600f,-42.700f,46.100f,-42.700f,43.500f,-55.200f,40.800f,249.650f,26.100f,
                249.650f,15.900f,261.050f,15.700f,260.950f,8.800f,276.450f,1.400f,276.450f,-0.700f,
                289.950f,-1.100f,290.050f,-5.700f,292.350f,-5.700f,292.150f,-157.200f,287.850f,-157.200f,
                287.950f,-211.100f,292.550f,-211.100f,292.250f,-235.500f,288.050f,-235.500f,287.850f,-261.700f,
                292.450f,-261.800f,292.150f,-328.700f,311.850f,-328.800f,311.650f,-264.200f,316.250f,-264.100f,
                316.250f,-232.700f,311.750f,-232.700f,311.950f,-181.900f,313.950f,-181.900f,314.350f,-167.000f,
                311.450f,-166.800f,311.650f,-78.600f,316.450f,-78.800f,316.450f,-44.900f,311.750f,-44.700f,
                311.750f,-4.200f,317.750f,-4.200f,317.750f,8.700f,322.050f,8.700f,321.850f,-0.400f,
                328.550f,-0.300f,328.450f,7.600f,347.650f,22.200f,354.150f,21.800f,354.250f,25.900f,
                350.350f,26.300f,350.350f,36.100f,342.550f,36.100f,342.550f,41.100f,335.050f,41.100f,
                335.050f,47.300f,321.450f,47.200f,321.450f,50.000f,317.550f,50.000f,317.550f,54.000f,
                311.950f,54.100f,311.750f,147.900f,315.750f,147.800f,315.750f,156.500f,311.750f,156.500f,
                311.350f,291.900f,316.250f,291.900f,316.150f,312.200f,292.350f,312.200f,292.450f,237.100f,
                290.050f,237.000f,289.850f,223.500f,292.250f,223.600f,292.150f,75.900f,290.050f,75.900f,
                289.950f,62.000f,292.050f,62.000f,292.050f,54.000f,286.650f,54.000f,286.550f,48.400f,
                283.950f,48.400f,272.750f,43.100f,272.850f,41.100f,251.850f,41.000f,251.750f,26.100f,
                537.060f,29.780f,536.960f,-21.220f,577.460f,-20.920f,577.360f,-26.620f,600.260f,-42.320f,
                616.060f,-42.720f,616.460f,-374.120f,650.060f,-374.320f,651.260f,-108.420f,686.960f,-108.520f,
                687.160f,-45.520f,702.160f,-45.620f,702.260f,-34.920f,764.260f,-35.120f,764.260f,-13.920f,
                776.660f,-13.920f,776.560f,-16.820f,786.160f,-17.020f,786.160f,-14.020f,835.160f,-14.120f,
                835.160f,-16.720f,844.660f,-16.720f,844.660f,-14.420f,891.660f,-14.220f,891.760f,40.480f,
                887.460f,40.480f,887.460f,44.680f,878.960f,44.680f,878.860f,23.080f,867.360f,23.080f,
                867.260f,20.380f,837.460f,20.480f,837.360f,23.080f,829.260f,23.080f,829.160f,20.480f,
                764.060f,20.680f,764.260f,41.080f,725.460f,41.180f,725.360f,47.480f,717.460f,47.480f,
                717.360f,41.180f,702.160f,41.280f,702.160f,51.180f,686.360f,51.080f,686.660f,125.280f,
                653.660f,126.380f,650.160f,352.780f,616.560f,352.880f,616.160f,338.380f,616.260f,57.280f,
                608.160f,57.380f,608.160f,48.180f,600.760f,48.180f,577.460f,34.680f,577.360f,29.680f,
                668.030f,395.160f,668.030f,378.560f,679.230f,378.560f,679.230f,379.360f,695.430f,379.260f,
                695.430f,373.760f,742.830f,373.560f,742.930f,394.960f,634.940f,358.660f,632.240f,352.860f,
                641.640f,352.860f,641.840f,357.360f,657.540f,378.760f,667.940f,378.560f,668.040f,385.160f,
                654.040f,385.260f,1144.050f,-12.710f,1143.850f,-50.810f,1160.050f,-59.410f,1159.850f,-339.310f,
                1169.750f,-339.510f,1169.650f,-343.010f,1172.750f,-343.110f,1172.750f,-349.210f,1188.250f,-349.110f,
                1188.350f,-339.210f,1195.950f,-339.210f,1196.350f,-298.510f,1197.250f,-298.410f,1197.750f,-232.710f,
                1195.950f,-232.710f,1196.250f,-217.510f,1207.150f,-217.610f,1207.050f,-185.810f,1209.950f,-185.810f,
                1210.250f,-170.210f,1209.250f,-170.210f,1209.450f,-156.310f,1221.350f,-156.010f,1221.550f,-149.210f,
                1232.650f,-149.010f,1232.750f,-117.610f,1239.350f,-117.410f,1239.350f,-110.810f,1244.650f,-110.810f,
                1244.450f,-104.610f,1248.750f,-104.610f,1256.350f,-82.910f,1256.050f,-75.610f,1258.950f,-75.610f,
                1259.750f,-72.810f,1260.150f,-64.510f,1281.750f,-64.210f,1282.050f,-49.710f,1216.550f,-50.410f,
                1216.250f,-9.410f,1204.750f,-4.710f,1197.750f,0.790f,1192.750f,10.190f,1190.350f,27.590f,
                1187.450f,35.990f,1183.850f,42.890f,1159.550f,66.590f,1159.050f,57.790f,1159.550f,-9.910f,
                1416.020f,-10.050f,1216.220f,-9.450f,1216.520f,-50.450f,1349.920f,-49.350f,1349.920f,-55.450f,
                1390.020f,-55.950f,1390.020f,-51.550f,1393.020f,-51.550f,1392.920f,-46.050f,1415.120f,-23.650f,
                1411.420f,-19.250f,1411.320f,-15.450f,-996.880f,-100.620f,-1093.550f,-101.010f,-1093.540f,-99.740f,
                -1135.210f,-99.740f,-1135.230f,-100.970f,-1169.290f,-101.030f,-1169.290f,-99.740f,-1246.020f,-99.740f,
                -1246.220f,-137.540f,-1202.700f,-136.550f,-1202.830f,-172.010f,-1207.620f,-172.010f,-1207.720f,-209.870f,
                -1207.450f,-226.930f,-1207.770f,-230.740f,-1202.380f,-230.810f,-1202.320f,-237.280f,-996.350f,-238.410f,
                -1172.450f,142.290f,-986.410f,142.460f,-986.540f,279.430f,-1172.580f,279.260f,1224.180f,87.290f,
                1224.450f,32.300f,1264.790f,32.450f,1412.750f,32.300f,1417.680f,31.880f,1368.170f,87.220f,
                -1260.220f,-243.850f,-1260.840f,-339.240f,-990.320f,-337.810f,-983.930f,-337.620f,-984.010f,-305.790f,
                -948.200f,-305.700f,-948.360f,-243.090f,-1236.330f,160.900f,-1176.210f,161.050f,-1176.520f,287.930f,
                -1019.770f,288.320f,-1019.930f,355.130f,-1236.790f,354.560f,-1093.520f,-90.700f,-1135.010f,-90.910f,
                -1135.210f,-99.740f,-1093.540f,-99.740f,-1245.990f,-92.770f,-1246.020f,-99.740f,-1169.290f,-99.740f,
                -1169.270f,-92.370f,-1306.350f,52.050f,-1306.400f,69.010f,-1308.380f,69.010f,-1308.460f,92.590f,
                -1322.870f,92.540f,-1322.790f,68.730f,-1324.330f,68.720f,-1324.290f,52.770f,-1325.780f,52.770f,
                -1325.630f,-14.100f,-1323.560f,-14.100f,-1323.530f,-31.750f,-1321.840f,-31.750f,-1321.830f,-36.840f,
                -1305.890f,-36.810f,-1305.940f,-14.460f,-1304.340f,-14.460f,-1304.480f,52.060f,1053.810f,170.780f,
                1043.370f,185.460f,1034.440f,179.300f,1030.180f,172.490f,1028.050f,174.050f,1016.970f,158.710f,
                1020.950f,155.580f,1008.030f,136.270f,1005.460f,136.120f,1002.200f,135.140f,999.210f,132.720f,
                995.810f,128.610f,995.670f,122.780f,996.950f,119.510f,999.080f,115.820f,1002.060f,114.400f,
                1007.030f,113.120f,1011.010f,113.410f,1014.280f,115.250f,1018.960f,120.650f,1047.650f,163.110f,
                1045.660f,164.390f,1069.800f,224.290f,1033.900f,198.780f,1061.550f,159.880f,1097.440f,185.380f,
                1427.490f,-49.410f,1392.930f,-49.680f,1393.020f,-51.570f,1390.050f,-51.480f,1390.050f,-55.890f,
                1349.910f,-55.530f,1349.910f,-49.410f,1282.050f,-49.680f,1281.690f,-64.260f,1260.180f,-64.440f,
                1259.730f,-72.810f,1258.920f,-75.600f,1256.040f,-75.600f,1256.400f,-82.890f,1248.750f,-104.580f,
                1244.430f,-104.580f,1244.610f,-110.790f,1239.300f,-110.790f,1239.390f,-117.360f,1232.730f,-117.630f,
                1232.640f,-149.040f,1221.570f,-149.220f,1221.390f,-155.970f,1209.510f,-156.330f,1209.330f,-170.190f,
                1210.320f,-170.190f,1209.960f,-185.850f,1206.990f,-185.850f,1207.170f,-217.620f,1196.280f,-217.530f,
                1196.010f,-232.650f,1197.810f,-232.650f,1197.270f,-298.440f,1196.280f,-298.530f,1195.920f,-339.210f,
                1188.360f,-339.210f,1188.270f,-349.020f,1172.790f,-349.200f,1172.700f,-343.080f,1169.640f,-342.990f,
                1169.730f,-339.480f,1159.920f,-339.300f,1160.100f,-59.490f,1143.900f,-50.760f,1144.080f,-12.690f,
                1159.560f,-9.900f,1159.110f,57.780f,1120.860f,58.050f,1113.390f,65.340f,1037.790f,65.340f,
                1011.150f,39.240f,1001.790f,39.330f,1002.060f,-43.110f,999.270f,-44.280f,996.930f,-156.870f,
                989.730f,-193.590f,989.910f,-273.060f,989.460f,-294.210f,989.730f,-376.830f,999.090f,-376.830f,
                1001.880f,-378.630f,1001.700f,-391.140f,999.000f,-402.300f,1030.230f,-402.120f,1054.620f,-402.210f,
                1065.690f,-404.640f,1141.560f,-404.640f,1141.110f,-394.110f,1181.070f,-394.380f,1180.980f,-404.640f,
                1291.050f,-404.640f,1291.140f,-402.840f,1433.700f,-402.570f,1434.060f,-185.040f,1428.480f,-154.890f,
                901.080f,-78.120f,899.010f,-75.870f,897.210f,-71.100f,896.760f,-53.730f,896.940f,-14.220f,
                844.650f,-14.400f,844.650f,-16.740f,835.110f,-16.740f,835.110f,-14.130f,786.150f,-14.040f,
                786.240f,-17.010f,776.610f,-16.830f,776.700f,-13.950f,764.280f,-13.950f,764.280f,-35.190f,
                702.180f,-34.920f,702.180f,-45.540f,687.150f,-45.540f,686.970f,-108.540f,651.330f,-108.360f,
                650.160f,-338.070f,650.810f,-338.060f,650.820f,-407.470f,749.790f,-407.430f,749.970f,-403.380f,
                799.380f,-403.200f,811.350f,-404.640f,819.990f,-388.080f,822.780f,-388.170f,829.080f,-392.850f,
                897.480f,-392.670f,897.210f,-349.650f,897.120f,-177.300f,897.390f,-115.380f,897.030f,-88.470f,
                211.140f,-386.460f,266.750f,-386.600f,266.750f,-338.090f,616.450f,-338.070f,616.050f,-42.660f,
                600.210f,-42.300f,577.350f,-26.550f,577.530f,-20.880f,536.940f,-21.150f,537.030f,29.700f,
                577.350f,29.700f,577.440f,34.650f,600.750f,48.150f,608.130f,48.150f,608.130f,57.420f,
                616.230f,57.240f,616.590f,352.890f,650.160f,352.800f,653.580f,126.360f,686.610f,125.280f,
                686.340f,51.120f,702.180f,51.120f,702.090f,41.220f,717.300f,41.220f,717.480f,47.520f,
                725.310f,47.430f,725.490f,41.220f,764.280f,41.130f,764.100f,20.700f,829.170f,20.520f,
                829.260f,23.130f,837.360f,23.040f,837.450f,20.430f,867.240f,20.340f,867.330f,23.130f,
                878.940f,23.040f,878.940f,44.640f,887.490f,44.730f,887.400f,40.500f,891.810f,40.500f,
                897.210f,40.230f,897.750f,120.870f,895.500f,120.870f,895.140f,149.940f,895.230f,247.950f,
                894.960f,255.060f,892.440f,256.050f,889.290f,258.120f,886.950f,261.720f,885.780f,264.420f,
                884.250f,271.530f,878.940f,312.300f,879.300f,404.190f,727.920f,404.010f,722.520f,407.790f,
                717.570f,410.130f,709.920f,411.570f,530.010f,411.570f,529.650f,409.950f,530.010f,404.910f,
                514.620f,405.000f,514.440f,386.730f,392.400f,386.820f,209.610f,388.260f,209.250f,386.820f,
                198.630f,387.180f,90.450f,386.640f,90.450f,389.250f,-82.350f,390.330f,-93.240f,390.330f,
                -93.600f,386.640f,-107.820f,386.910f,-213.120f,386.910f,-213.480f,390.780f,-268.560f,389.250f,
                -395.190f,389.250f,-395.370f,386.370f,-408.870f,386.640f,-428.130f,386.640f,-512.640f,386.370f,
                -532.800f,386.100f,-532.890f,387.540f,-536.940f,387.810f,-550.260f,387.270f,-559.350f,386.190f,
                -563.040f,385.110f,-572.940f,383.760f,-576.630f,383.760f,-597.690f,381.240f,-611.730f,378.270f,
                -616.050f,376.920f,-619.740f,376.470f,-627.750f,376.920f,-638.910f,376.560f,-657.000f,376.740f,
                -682.200f,376.560f,-682.200f,367.470f,-765.990f,367.020f,-765.540f,441.090f,-772.380f,486.720f,
                -781.830f,485.910f,-808.830f,485.640f,-823.950f,487.980f,-860.580f,510.030f,-877.950f,515.970f,
                -941.220f,516.150f,-1015.560f,535.950f,-1015.740f,495.720f,-1018.440f,467.910f,-1018.980f,455.310f,
                -1019.160f,431.730f,-1019.070f,429.660f,-1018.710f,427.590f,-1017.900f,425.430f,-1016.730f,423.180f,
                -1015.380f,421.470f,-1013.940f,420.120f,-1012.500f,419.130f,-1008.990f,417.420f,-1007.280f,417.150f,
                -1003.590f,416.880f,-969.210f,416.880f,-947.970f,413.010f,-947.970f,416.970f,-900.540f,416.970f,
                -900.450f,132.390f,-899.370f,131.490f,-898.740f,36.180f,-874.260f,36.360f,-874.170f,26.910f,
                -853.290f,26.910f,-853.380f,14.040f,-866.520f,13.770f,-872.190f,12.330f,-876.600f,10.980f,
                -891.000f,-5.400f,-899.190f,-5.310f,-898.920f,-368.100f,-911.700f,-368.100f,-911.700f,-370.980f,
                -922.140f,-370.980f,-921.960f,-374.040f,-921.240f,-376.830f,-919.170f,-380.520f,-915.300f,-384.300f,
                -912.600f,-385.740f,-909.450f,-386.910f,-905.940f,-387.900f,-901.260f,-387.990f,-841.500f,-387.810f,
                -827.100f,-396.000f,-792.990f,-395.820f,-787.680f,-395.460f,-778.860f,-394.380f,-765.900f,-392.040f,
                -747.630f,-387.630f,-741.330f,-386.730f,-731.970f,-386.100f,-713.070f,-386.280f,-703.530f,-386.910f,
                -633.780f,-388.350f,-633.420f,-375.660f,-633.330f,-343.260f,-624.240f,-343.260f,-624.420f,-6.030f,
                -627.480f,-5.670f,-627.390f,9.270f,-639.270f,9.540f,-639.270f,10.350f,-658.530f,10.440f,
                -666.450f,17.820f,-666.360f,36.540f,-658.350f,44.190f,-647.550f,44.190f,-647.550f,47.610f,
                -639.090f,47.610f,-639.360f,62.280f,-627.210f,62.280f,-627.300f,64.530f,-624.420f,64.530f,
                -624.600f,202.410f,-631.890f,202.410f,-631.890f,216.270f,-624.420f,216.360f,-624.420f,355.770f,
                -605.610f,355.590f,-605.430f,333.810f,-596.340f,333.720f,-596.790f,46.440f,-575.640f,46.170f,
                -575.640f,44.820f,-574.200f,44.820f,-574.200f,47.880f,-562.590f,47.880f,-554.670f,40.770f,
                -554.220f,23.760f,-562.590f,15.840f,-598.680f,15.750f,-597.600f,-136.080f,-588.330f,-136.170f,
                -588.330f,-144.180f,-596.520f,-144.180f,-596.520f,-138.420f,-597.600f,-138.420f,-596.070f,-343.440f,
                -578.250f,-343.350f,-577.620f,-389.610f,-519.750f,-390.780f,-519.660f,-385.740f,-397.890f,-385.560f,
                -397.710f,-386.910f,-211.950f,-388.890f,-209.160f,-385.290f,-105.390f,-385.020f,-92.340f,-388.440f,
                85.950f,-386.460f,100.530f,-385.650f,198.630f,-385.650f,-328.860f,233.460f,-321.930f,233.730f,
                -321.930f,356.400f,-293.940f,356.220f,-293.760f,253.530f,-286.650f,253.440f,-286.560f,239.400f,
                -293.760f,239.310f,-293.580f,182.520f,-286.740f,182.430f,-287.010f,143.550f,-293.580f,143.370f,
                -293.760f,99.000f,-286.650f,99.090f,-286.380f,85.230f,-293.760f,85.140f,-293.850f,65.970f,
                -290.070f,68.220f,-277.740f,68.220f,-277.740f,40.050f,-289.620f,40.140f,-287.730f,37.350f,
                -293.760f,37.440f,-293.670f,26.100f,-257.670f,26.370f,-251.820f,19.440f,-251.820f,2.340f,
                -262.800f,-10.530f,-293.850f,-10.620f,-293.850f,-13.050f,-292.050f,-13.050f,-292.230f,-15.750f,
                -291.780f,-15.750f,-291.870f,-28.170f,-293.850f,-28.260f,-293.310f,-343.350f,-288.630f,-343.350f,
                -288.450f,-350.640f,-322.470f,-350.820f,-322.650f,-344.340f,-321.660f,-343.170f,-312.300f,-343.260f,
                -312.480f,-321.930f,-321.480f,-321.840f,-321.750f,-204.300f,-328.950f,-204.210f,-329.040f,-189.090f,
                -321.570f,-189.090f,-321.750f,-157.590f,-330.750f,-157.590f,-330.840f,-149.490f,-321.930f,-149.580f,
                -321.930f,-7.920f,-354.690f,-8.100f,-363.240f,4.050f,-363.150f,16.830f,-354.510f,28.620f,
                -336.240f,28.260f,-336.330f,33.210f,-322.020f,33.480f,-322.020f,37.620f,-334.800f,37.530f,
                -331.020f,40.140f,-334.980f,40.050f,-335.070f,68.130f,-322.020f,68.130f,-321.930f,95.580f,
                -329.040f,95.670f,-329.130f,123.750f,-321.930f,123.750f,-321.840f,183.960f,-329.040f,184.050f,
                292.410f,237.060f,292.320f,312.210f,316.170f,312.210f,316.260f,291.870f,311.310f,291.960f,
                311.760f,156.510f,315.720f,156.510f,315.810f,147.780f,311.760f,147.960f,311.940f,54.090f,
                317.520f,54.000f,317.520f,49.950f,321.480f,50.040f,321.480f,47.250f,335.070f,47.340f,
                335.070f,41.040f,342.540f,41.130f,342.630f,36.090f,350.370f,36.090f,350.370f,26.280f,
                354.240f,25.920f,354.150f,21.780f,347.670f,22.140f,328.500f,7.560f,328.590f,-0.360f,
                321.840f,-0.450f,322.020f,8.730f,317.790f,8.640f,317.700f,-4.230f,311.760f,-4.140f,
                311.760f,-44.730f,316.440f,-44.910f,316.440f,-78.750f,311.670f,-78.570f,311.400f,-166.860f,
                314.370f,-166.950f,313.920f,-181.890f,311.940f,-181.890f,311.760f,-232.740f,316.260f,-232.740f,
                316.260f,-264.150f,311.670f,-264.150f,311.850f,-328.770f,292.140f,-328.680f,292.410f,-261.810f,
                287.910f,-261.720f,288.000f,-235.440f,292.230f,-235.530f,292.500f,-211.050f,288.000f,-211.050f,
                287.820f,-157.230f,292.140f,-157.230f,292.320f,-5.760f,290.070f,-5.670f,289.980f,-1.080f,
                276.480f,-0.720f,276.390f,1.440f,260.910f,8.730f,261.000f,15.750f,249.660f,15.930f,
                249.660f,26.100f,251.730f,26.100f,251.910f,41.040f,272.790f,41.130f,272.790f,43.110f,
                283.950f,48.420f,286.560f,48.420f,286.650f,54.000f,292.050f,54.000f,292.140f,62.010f,
                289.890f,62.010f,290.070f,75.870f,292.140f,75.870f,292.230f,223.560f,289.890f,223.470f,
                290.070f,237.060f,-16.560f,304.830f,-7.380f,304.830f,-7.380f,308.790f,-3.780f,312.120f,
                -3.780f,314.190f,-0.630f,314.100f,-0.630f,311.940f,2.520f,308.880f,2.430f,304.650f,
                12.330f,304.650f,21.060f,296.910f,21.060f,275.130f,12.060f,268.110f,12.060f,253.440f,
                13.680f,253.440f,13.770f,238.140f,12.060f,238.140f,11.970f,196.740f,16.920f,196.650f,
                16.560f,179.820f,18.810f,179.820f,18.810f,148.590f,12.060f,148.500f,11.880f,114.030f,
                19.710f,114.030f,19.710f,98.640f,11.970f,98.550f,12.060f,53.910f,32.760f,53.730f,
                32.760f,48.600f,70.020f,40.680f,61.110f,24.930f,58.680f,24.930f,56.430f,20.520f,
                12.060f,20.340f,12.060f,12.690f,15.840f,12.690f,15.840f,14.490f,22.140f,14.580f,
                22.140f,4.050f,19.440f,1.080f,11.970f,1.170f,12.150f,-237.600f,12.510f,-306.180f,
                12.240f,-313.920f,-16.200f,-314.190f,-16.290f,-49.680f,-18.540f,-49.680f,-18.450f,-34.380f,
                -16.380f,-34.380f,-16.290f,-18.270f,-24.300f,-18.270f,-24.210f,4.500f,-16.110f,4.590f,
                -16.200f,15.660f,-47.880f,15.930f,-57.690f,15.840f,-60.120f,20.340f,-62.460f,20.340f,
                -70.020f,33.210f,-55.260f,36.450f,-55.170f,40.860f,-42.750f,43.470f,-42.660f,46.080f,
                -30.960f,48.600f,-30.870f,50.040f,-25.830f,50.040f,-25.740f,82.890f,-16.020f,82.890f,
                -16.020f,138.060f,-20.700f,138.060f,-20.700f,144.630f,-23.220f,144.720f,-22.950f,172.710f,
                -16.290f,172.800f,-16.290f,267.480f,-26.100f,275.130f,-25.830f,297.450f,
        };
        static readonly int[] Partitions={
                0,0,0,1,0,60,1,22,1,2,60,186,
                2,66,2,3,186,318,3,112,3,4,318,528,
                4,184,4,5,528,747,5,259,5,6,747,969,
                6,335,6,7,969,1128,7,390,7,8,1128,1146,
                8,398,8,9,1146,1164,9,406,9,10,1164,1305,
                10,455,10,11,1305,1335,11,467,11,12,1335,1383,
                12,485,12,13,1383,1389,13,489,13,14,1389,1401,
                14,495,14,15,1401,1416,15,502,15,16,1416,1428,
                20,508,16,17,1428,1434,20,512,17,18,1434,1440,
                16,516,18,19,1440,1488,17,534,19,20,1488,1548,
                18,556,20,21,1548,1554,19,560,21,22,1554,1773,
                19,635,22,23,1773,1872,19,670,23,27,1872,3216,
        };
        static readonly int[] Ends={
                22,66,112,184,259,335,390,398,406,455,467,485,489,495,502,
                508,512,516,534,556,560,635,670,888,960,1036,1114,
        };
        static readonly int[] Index={
                15,19,17,19,18,17,17,16,15,15,14,13,9,11,10,8,7,6,
                6,5,4,8,3,2,21,1,0,19,13,20,19,15,13,11,9,12,
                8,6,4,1,21,2,20,13,21,3,8,4,12,21,13,2,9,8,
                9,21,12,2,21,9,23,65,64,63,62,61,46,60,59,58,57,56,
                56,55,54,54,53,52,52,51,50,59,47,46,46,45,44,41,43,42,
                40,39,38,33,37,36,36,35,34,28,32,31,31,30,29,27,26,25,
                25,24,23,65,23,22,25,63,61,49,54,52,52,50,49,43,41,44,
                33,36,34,31,29,28,64,25,23,25,64,63,54,49,56,40,44,41,
                37,33,38,38,32,28,25,61,27,58,56,49,44,40,46,32,38,33,
                60,46,61,48,58,49,46,40,38,38,28,27,58,48,59,27,46,38,
                46,27,61,47,59,48,66,111,110,110,109,108,108,107,106,106,105,104,
                103,102,101,97,99,98,103,96,95,95,94,93,92,91,90,92,89,88,
                93,86,95,81,84,83,83,82,81,79,78,77,74,76,75,73,72,71,
                71,70,69,110,68,67,67,66,110,95,106,104,103,101,100,99,97,100,
                89,92,90,84,81,85,76,79,77,68,110,69,69,110,108,96,103,100,
                96,100,97,87,92,88,85,81,80,76,74,79,69,108,71,103,95,104,
                92,87,93,73,80,74,80,79,74,95,108,106,86,93,87,80,73,85,
                108,95,71,71,95,86,85,73,86,71,86,73,112,183,182,182,181,180,
                179,178,177,177,176,175,173,172,171,169,168,167,163,165,164,160,162,161,
                159,158,157,152,154,153,147,150,149,149,148,147,147,146,145,141,143,142,
                143,141,140,138,137,136,133,135,134,132,131,130,127,129,128,129,127,126,
                125,124,123,120,122,121,116,118,117,182,114,113,113,112,182,174,177,175,
                173,171,170,169,167,166,165,163,166,162,160,163,159,157,156,154,152,155,
                150,147,151,143,140,144,135,133,136,126,130,129,122,120,123,118,116,119,
                114,182,115,177,174,179,160,166,163,145,179,151,180,144,115,151,147,145,
                144,140,139,136,133,138,130,126,132,116,133,119,152,173,155,115,182,180,
                155,170,156,159,166,160,174,151,179,115,133,116,125,132,126,139,115,144,
                170,155,173,156,169,159,166,159,169,133,115,138,132,120,133,123,132,125,
                179,145,180,169,156,170,138,115,139,120,132,123,173,152,174,119,133,120,
                151,174,152,144,180,145,184,258,257,257,256,255,255,254,253,253,252,251,
                250,249,248,248,247,246,240,243,242,242,241,240,235,239,238,238,237,236,
                240,234,233,233,232,231,233,230,229,225,227,226,224,223,222,222,221,220,
                218,217,216,214,213,212,209,211,210,212,208,207,205,204,203,205,202,201,
                197,199,198,197,196,195,193,192,191,184,188,187,184,186,185,189,255,253,
                245,248,246,243,240,244,235,238,236,230,233,231,227,225,228,219,222,220,
                218,216,215,211,209,212,202,205,203,199,197,200,197,195,194,193,191,190,
                186,184,187,255,189,257,219,248,245,233,244,240,234,239,235,244,233,229,
                244,228,225,248,219,250,208,212,209,200,205,201,200,197,194,200,193,190,
                188,184,257,244,225,245,234,240,239,250,218,251,212,207,214,205,200,206,
                193,200,194,188,257,189,224,245,225,244,229,228,215,251,218,189,207,206,
                206,200,190,214,251,215,222,245,224,207,189,214,206,190,189,219,245,222,
                253,214,189,218,250,219,251,214,253,334,333,332,332,331,330,329,328,327,
                326,325,324,322,321,320,315,318,317,317,316,315,311,313,312,310,309,308,
                308,307,306,306,305,304,304,303,302,302,301,300,300,299,298,296,295,294,
                292,291,290,286,288,287,282,284,283,281,280,279,278,277,276,272,274,273,
                282,269,268,267,266,265,265,264,263,263,262,261,334,260,259,329,332,330,
                326,324,323,322,320,319,318,315,319,313,311,314,297,302,300,300,298,297,
                296,294,293,288,286,289,284,282,285,281,279,278,278,276,275,274,272,275,
                269,282,270,332,263,261,260,334,261,265,332,329,322,311,323,315,322,319,
                322,315,314,296,302,297,304,296,293,267,289,286,278,272,281,272,278,275,
                282,268,285,289,267,290,332,261,334,311,322,314,302,296,304,304,293,306,
                281,271,282,271,281,272,263,332,265,310,323,311,292,306,293,270,282,271,
                310,329,327,323,310,326,306,292,308,285,268,286,308,329,310,326,310,327,
                329,308,292,267,286,268,329,292,265,265,292,290,265,290,267,389,388,387,
                386,385,384,381,383,382,383,381,380,380,379,378,378,377,376,375,374,373,
                372,371,370,369,368,367,365,364,363,360,362,361,363,359,358,357,356,355,
                350,352,351,349,348,347,347,346,345,345,344,343,343,342,341,337,339,338,
                337,336,335,389,387,386,383,380,384,375,373,372,369,367,366,362,360,363,
                357,355,354,352,350,353,343,341,340,339,337,340,337,335,389,384,380,378,
                349,372,370,357,365,358,359,363,360,366,354,369,370,353,350,345,343,340,
                386,337,389,386,384,378,349,370,350,365,363,358,353,370,369,378,345,340,
                337,386,340,347,378,376,365,357,366,378,347,345,378,340,386,354,366,357,
                375,347,376,353,369,354,372,347,375,347,372,349,394,397,396,396,395,394,
                393,392,391,397,394,390,393,391,390,390,394,393,402,404,403,398,400,399,
                402,398,405,404,402,405,400,398,401,401,398,402,451,453,452,454,451,450,
                454,449,448,446,445,444,441,443,442,438,440,439,435,437,436,435,434,433,
                433,432,431,431,430,429,429,428,427,426,425,424,423,422,421,420,419,418,
                417,416,415,412,414,413,412,411,410,421,409,408,454,407,406,451,454,453,
                454,446,444,443,441,444,440,438,441,437,435,438,444,433,431,431,429,427,
                426,424,423,420,418,417,414,412,415,420,409,421,407,454,408,449,454,450,
                446,454,447,444,441,438,444,435,433,427,426,423,410,415,412,444,408,454,
                447,454,448,435,444,438,427,423,421,415,410,417,431,408,444,408,431,427,
                409,417,410,408,427,421,417,409,420,465,464,463,463,462,461,461,460,459,
                458,457,456,458,455,466,466,465,463,458,461,459,455,458,456,461,458,463,
                463,458,466,482,484,483,482,481,480,477,479,478,476,475,474,476,473,472,
                468,470,469,484,468,467,479,482,480,473,476,474,470,468,471,484,482,468,
                479,477,482,471,476,472,477,471,468,468,482,477,476,471,477,485,488,487,
                487,486,485,492,494,493,491,490,489,491,494,492,494,491,489,499,501,500,
                499,498,497,499,496,495,501,499,495,496,499,497,504,506,505,504,503,502,
                506,504,507,504,502,507,509,511,510,511,509,508,512,515,514,514,513,512,
                531,533,532,528,530,529,528,527,526,523,525,524,523,522,521,518,520,519,
                518,517,516,533,531,516,530,528,531,525,523,526,520,518,521,526,516,531,
                526,531,528,521,518,523,516,526,523,516,523,518,540,554,553,550,552,551,
                544,549,547,549,548,547,544,546,545,542,544,543,550,541,552,537,539,538,
                534,536,535,536,534,555,549,544,550,541,550,544,544,547,546,539,537,540,
                536,555,537,552,541,553,541,544,542,540,537,555,540,553,541,554,540,555,
                556,559,558,558,557,556,631,633,632,631,630,629,627,626,625,623,622,621,
                619,618,617,601,615,614,614,613,612,612,611,610,607,609,608,604,606,605,
                615,601,616,601,600,599,599,598,597,596,595,594,594,593,592,591,590,589,
                588,587,586,585,584,583,582,581,580,580,579,578,578,577,576,576,575,574,
                573,572,571,570,569,568,565,567,566,564,563,562,562,561,560,588,631,592,
                631,629,628,601,625,624,620,623,621,620,619,617,612,603,614,609,604,610,
                604,609,607,606,604,607,601,599,597,591,589,588,585,583,582,580,578,576,
                571,570,568,567,565,568,564,562,560,631,588,633,623,620,624,601,617,616,
                604,612,610,612,604,603,592,591,588,586,585,582,580,576,574,573,571,568,
                634,565,564,634,564,560,617,624,620,602,614,603,601,614,602,633,588,580,
                580,586,582,574,573,568,633,580,634,625,601,627,624,617,601,586,580,588,
                565,574,568,596,631,628,597,627,601,634,574,565,627,597,628,574,634,580,
                628,597,596,592,631,594,631,596,594,666,662,667,666,665,664,662,661,660,
                659,658,657,656,655,654,653,652,651,651,650,649,646,648,647,645,644,643,
                641,640,639,636,635,669,662,666,663,666,664,663,662,660,659,659,657,656,
                656,654,653,653,651,649,648,646,649,645,643,642,641,639,638,637,636,669,
                656,667,662,662,659,656,668,649,669,649,646,645,637,642,641,641,638,637,
                653,667,656,667,653,668,642,649,645,669,642,637,649,668,653,642,669,649,
                1017,1019,1018,1017,1016,1015,1015,1014,1013,1010,1012,1011,1006,1008,1007,1005,1004,1003,
                1002,1001,1000,996,998,997,992,994,993,988,990,989,985,987,986,984,983,982,
                980,979,978,978,977,976,976,975,974,974,973,972,972,971,970,967,969,968,
                963,965,964,961,960,1035,1034,1033,1032,1030,1029,1028,1027,1026,1025,1024,1023,1022,
                1022,1021,1020,1005,1078,1006,1081,884,883,926,880,879,878,877,876,871,874,873,
                873,872,871,869,868,867,859,861,860,862,858,857,857,856,855,854,853,852,
                848,850,849,848,847,846,846,845,844,844,843,842,839,838,837,837,836,835,
                832,834,833,829,831,830,832,829,828,822,819,823,819,822,821,821,820,819,
                809,817,816,814,809,815,809,814,813,809,812,811,811,810,809,809,808,807,
                807,806,805,805,804,803,805,802,801,800,799,798,798,797,796,767,795,794,
                793,792,791,783,780,789,789,788,787,787,786,785,785,784,783,783,782,781,
                778,791,779,775,778,777,777,776,775,794,774,773,770,769,768,766,765,764,
                854,762,761,855,759,758,857,757,756,755,754,753,750,752,751,888,748,747,
                888,747,746,890,746,745,938,940,939,934,936,935,933,932,931,928,930,929,
                924,923,922,920,919,918,918,917,916,909,911,910,909,908,907,905,904,903,
                901,900,899,894,896,895,893,892,891,890,889,888,956,958,957,955,954,953,
                951,950,949,949,948,947,946,945,944,865,943,942,744,743,742,1113,741,740,
                740,739,738,1094,1093,1092,1088,1091,1090,1090,1089,1088,1084,1086,1085,1083,1082,1081,
                1076,1078,1077,1073,1072,1071,1069,1068,1067,1066,1065,1064,1061,1063,1062,1057,1059,1058,
                1056,1055,1054,1051,1053,1052,1050,1049,1048,1045,1044,1043,1043,1042,1041,1040,1039,1038,
                1038,1037,1036,1109,1111,1110,1108,1107,1106,1106,1105,1104,1103,1102,1101,1101,1100,1099,
                1099,1098,1097,1097,1096,1095,1041,736,1045,961,735,734,961,733,732,731,730,729,
                729,728,727,724,726,725,726,724,723,723,722,721,716,715,714,707,711,710,
                709,708,707,706,705,704,704,703,702,700,699,698,697,696,695,694,693,692,
                691,690,689,689,688,687,686,685,684,684,683,682,681,680,679,678,677,676,
                675,674,673,672,671,670,1010,1019,1017,1012,1010,1013,1008,1006,1009,998,996,999,
                994,992,995,990,988,991,987,985,988,984,982,981,978,976,974,974,972,970,
                969,967,970,965,963,966,1034,1032,1031,1030,1028,1027,1027,1025,1024,1006,1078,1009,
                884,1081,885,926,881,880,878,876,875,870,874,871,869,867,866,861,859,862,
                850,848,851,846,844,842,839,837,835,834,832,835,829,832,831,823,819,824,
                815,809,816,812,809,813,818,807,819,802,805,803,800,798,796,789,780,790,
                783,787,785,780,783,781,791,778,775,794,775,774,771,770,768,854,764,763,
                757,855,758,752,750,753,956,864,863,940,938,941,936,934,937,930,928,931,
                921,924,922,918,916,915,907,911,909,902,905,903,901,899,898,896,894,897,
                958,956,959,955,953,952,949,947,946,864,944,943,891,744,742,1113,740,738,
                1087,1091,1088,1086,1084,1087,1069,1076,1075,1073,1071,1070,1063,1061,1064,1059,1057,1060,
                1053,1051,1054,1050,1048,1047,1045,1043,1041,1040,1038,1036,1111,1109,1112,1103,1106,1104,
                1103,1101,1099,906,1095,913,684,731,686,686,726,687,687,721,720,717,716,714,
                707,710,709,701,704,702,700,698,697,694,692,691,721,687,723,681,684,682,
                684,681,679,678,676,675,886,1078,1005,1013,1010,1015,887,1005,672,992,678,995,
                984,991,988,988,985,984,974,970,967,967,679,978,1024,1031,1030,1030,1027,1024,
                1009,1078,1010,933,875,870,933,878,875,874,870,875,942,866,865,858,862,859,
                851,848,846,839,835,832,832,828,827,824,819,825,807,817,809,825,801,826,
                768,794,772,779,790,780,783,789,787,790,779,791,772,771,768,762,854,763,
                753,857,755,857,753,750,959,857,888,869,941,938,870,934,933,927,931,928,
                915,921,920,920,918,915,911,907,912,905,902,906,1095,901,898,864,955,952,
                951,949,946,864,952,944,1109,894,1112,1091,1087,1092,1087,1084,1083,1076,1069,1078,
                1074,1073,1070,1064,1061,1066,1054,1034,1056,1034,1047,1035,1051,1050,1047,1095,1108,1103,
                1106,1103,1108,1103,1099,1097,729,686,731,726,686,727,689,720,719,713,717,714,
                711,707,712,704,701,706,712,697,713,689,694,691,731,684,679,678,675,673,
                1015,1010,1017,886,1005,887,678,992,981,981,991,984,978,974,967,1022,1031,1024,
                1069,1010,1078,881,926,925,942,869,866,863,862,857,842,851,846,801,832,826,
                832,827,826,805,819,807,817,807,818,775,793,791,794,773,772,794,768,767,
                854,761,760,755,857,756,870,938,937,879,931,927,921,915,924,912,907,906,
                901,906,902,864,956,955,944,951,946,1083,1092,1087,915,1083,1081,1074,1070,1069,
                1066,1061,1060,735,1035,1047,898,1108,1095,1095,1103,1097,689,718,713,717,713,718,
                706,712,707,700,706,701,694,689,695,887,672,670,678,981,679,991,981,992,
                679,967,966,1031,1022,1034,881,925,882,938,870,869,749,857,750,796,842,841,
                832,801,839,819,805,825,775,794,793,759,855,760,870,937,934,879,927,926,
                1094,914,1095,913,912,906,1109,898,897,863,959,956,951,944,952,914,1083,915,
                1075,1074,1069,1057,1066,1060,894,1109,897,718,689,719,700,712,706,689,697,695,
                1078,886,1079,995,678,996,731,966,963,1057,1022,1066,840,800,841,839,801,840,
                801,825,805,795,767,796,869,942,941,915,1081,924,901,1095,906,857,959,863,
                1083,914,1092,1019,1069,1067,1047,1034,1051,741,1113,1112,697,712,700,689,713,697,
                672,1005,1003,980,679,981,732,963,962,1019,1066,1020,796,841,800,800,840,801,
                852,796,767,879,933,931,1112,893,741,746,890,888,1092,914,1094,1019,1067,1066,
                736,1047,1046,1036,1113,738,720,689,687,1002,672,1003,885,1079,886,842,796,851,
                851,796,852,741,893,742,744,890,745,1056,1034,1057,1040,1036,738,726,723,687,
                672,1002,673,766,852,767,742,893,891,890,744,891,1022,1057,1034,1041,1040,738,
                727,686,729,1000,673,1002,852,766,854,893,1112,894,737,1041,738,731,963,732,
                999,673,1000,764,854,766,898,1109,1108,736,1041,737,961,732,962,673,999,678,
                854,760,855,913,1095,914,1035,735,961,996,678,999,757,857,855,882,1081,883,
                736,1046,1045,978,679,980,888,749,748,1079,885,1080,731,679,966,749,888,857,
                733,961,734,943,865,864,735,1047,736,878,933,879,1051,1034,1054,924,882,925,
                1020,1066,1022,1081,882,924,1069,1019,1010,1080,885,1081,
        };
        static readonly float[] Gates={
            -11.590f,304.808f,-11.990f,338.208f,4, // w1102599785
            -11.990f,338.208f,-36.990f,342.508f,2, // w1102599785
            11.043f,304.700f,18.696f,304.774f,4, // w1102599786
            18.696f,304.774f,31.396f,337.774f,2, // w1102599786
            21.051f,276.520f,25.951f,276.420f,4, // w1102599787
            25.951f,276.420f,42.451f,297.820f,2, // w1102599787
            12.072f,259.818f,22.272f,253.618f,4, // w1102599789
            22.272f,253.618f,46.572f,264.618f,2, // w1102599789
            -26.041f,277.743f,-28.141f,277.743f,0, // w1102599790
            -28.141f,277.743f,-28.041f,284.943f,4, // w1102599790
            -28.041f,284.943f,-45.841f,269.743f,2, // w1102599790
            -16.293f,236.056f,-27.593f,242.956f,4, // w1102599791
            -27.593f,242.956f,-47.993f,229.356f,2, // w1102599791
            -16.293f,185.195f,-22.493f,185.395f,0, // w1102599792
            -22.493f,185.395f,-22.693f,193.295f,0, // w1102599792
            -22.693f,193.295f,-30.493f,190.795f,4, // w1102599792
            -30.493f,190.795f,-43.093f,186.795f,2, // w1102599792
            11.988f,204.899f,19.988f,204.699f,4, // w1102599793
            19.988f,204.699f,37.788f,221.099f,2, // w1102599793
            16.654f,183.472f,24.454f,183.472f,0, // w1102599794
            24.454f,183.472f,24.054f,169.972f,4, // w1102599794
            24.054f,169.972f,38.454f,180.872f,2, // w1102599794
            -23.125f,151.158f,-27.125f,151.258f,4, // w1102599795
            -27.125f,151.258f,-48.125f,146.158f,2, // w1102599795
            11.960f,130.354f,24.760f,130.354f,0, // w1102599796
            24.760f,130.354f,25.960f,119.354f,4, // w1102599796
            25.960f,119.354f,38.760f,140.454f,2, // w1102599796
            -16.000f,110.839f,-44.343f,109.339f,2, // w1102599797
            -25.726f,79.916f,-30.226f,82.216f,4, // w1102599798
            -30.226f,82.216f,-50.626f,68.816f,2, // w1102599798
            11.970f,88.600f,21.670f,88.300f,0, // w1102599799
            21.670f,88.300f,21.570f,80.000f,0, // w1102599799
            21.570f,80.000f,23.670f,80.300f,4, // w1102599799
            23.670f,80.300f,38.870f,99.500f,2, // w1102599799
            12.053f,58.867f,24.053f,58.967f,4, // w1102599800
            24.053f,58.967f,42.353f,63.967f,2, // w1102599800
            -16.163f,10.019f,-43.163f,4.419f,2, // w1102599801
            12.007f,-28.266f,16.007f,-28.466f,4, // w1102599802
            16.007f,-28.466f,36.507f,-14.566f,2, // w1102599802
            -16.339f,-29.867f,-22.339f,-30.367f,0, // w1102599803
            -22.339f,-30.367f,-22.639f,-32.467f,4, // w1102599803
            -22.639f,-32.467f,-40.139f,-38.067f,2, // w1102599803
            12.053f,-84.808f,15.853f,-84.708f,0, // w1102599804
            15.853f,-84.708f,17.253f,-81.108f,4, // w1102599804
            17.253f,-81.108f,36.053f,-55.408f,2, // w1102599804
            -16.265f,-73.033f,-23.165f,-72.833f,0, // w1102599805
            -23.165f,-72.833f,-23.165f,-74.933f,4, // w1102599805
            -23.165f,-74.933f,-41.465f,-81.933f,2, // w1102599805
            -16.247f,-107.981f,-22.147f,-107.981f,0, // w1102599806
            -22.147f,-107.981f,-21.647f,-109.881f,4, // w1102599806
            -21.647f,-109.881f,-36.247f,-123.281f,2, // w1102599806
            12.090f,-118.801f,18.590f,-118.701f,4, // w1102599807
            18.590f,-118.701f,42.190f,-92.501f,2, // w1102599807
            12.109f,-140.261f,17.009f,-140.461f,0, // w1102599808
            17.009f,-140.461f,16.809f,-150.961f,4, // w1102599808
            16.809f,-150.961f,34.309f,-140.161f,2, // w1102599808
            -16.228f,-159.554f,-23.028f,-158.754f,0, // w1102599809
            -23.028f,-158.754f,-23.028f,-161.054f,4, // w1102599809
            -23.028f,-161.054f,-41.128f,-165.054f,2, // w1102599809
            -16.210f,-197.716f,-21.610f,-197.816f,0, // w1102599810
            -21.610f,-197.816f,-21.410f,-200.516f,4, // w1102599810
            -21.410f,-200.516f,-39.410f,-208.116f,2, // w1102599810
            12.164f,-201.875f,18.464f,-202.075f,0, // w1102599811
            18.464f,-202.075f,18.464f,-199.575f,4, // w1102599811
            18.464f,-199.575f,39.964f,-180.375f,2, // w1102599811
            -16.191f,-237.490f,-21.491f,-237.090f,0, // w1102599812
            -21.491f,-237.090f,-21.191f,-239.790f,4, // w1102599812
            -21.191f,-239.790f,-37.791f,-251.290f,2, // w1102599812
            12.192f,-237.568f,17.792f,-237.468f,0, // w1102599813
            17.792f,-237.468f,17.792f,-234.268f,4, // w1102599813
            17.792f,-234.268f,37.792f,-228.468f,2, // w1102599813
            -16.182f,-276.853f,-22.182f,-276.853f,0, // w1102599814
            -22.182f,-276.853f,-22.382f,-278.153f,4, // w1102599814
            -22.382f,-278.153f,-37.382f,-292.453f,2, // w1102599814
            12.229f,-276.965f,18.029f,-276.965f,0, // w1102599815
            18.029f,-276.965f,18.129f,-274.165f,4, // w1102599815
            18.129f,-274.165f,37.529f,-267.865f,2, // w1102599815
            -11.979f,-314.137f,-12.779f,-316.837f,4, // w1102599816
            -12.779f,-316.837f,-28.779f,-330.737f,2, // w1102599816
            8.887f,-313.948f,17.987f,-332.448f,2, // w1102599817
            12.293f,-306.220f,19.253f,-306.620f,0, // w1102599818
            19.253f,-306.620f,19.353f,-303.420f,4, // w1102599818
            19.353f,-303.420f,35.753f,-302.520f,2, // w1102599818
            -23.532f,299.270f,-33.432f,325.270f,4, // w1102599819
            -33.432f,325.270f,-43.132f,313.470f,2, // w1102599819
            651.955f,234.388f,664.555f,253.388f,10, // w1102649427
            616.185f,228.917f,612.385f,228.817f,12, // w1102649428
            612.385f,228.817f,594.685f,220.817f,10, // w1102649428
            616.175f,302.873f,610.175f,298.573f,12, // w1102649429
            610.175f,298.573f,604.475f,275.973f,10, // w1102649429
            651.270f,278.621f,664.170f,285.721f,12, // w1102649432
            664.170f,285.721f,665.370f,312.021f,10, // w1102649432
            650.140f,351.665f,688.540f,360.065f,10, // w1102649433
            616.166f,338.422f,611.666f,338.622f,12, // w1102649435
            611.666f,338.622f,596.266f,332.122f,10, // w1102649435
            652.853f,176.111f,667.453f,193.211f,10, // w1102649438
            616.185f,157.341f,612.685f,157.441f,12, // w1102649439
            612.685f,157.441f,597.285f,150.541f,10, // w1102649439
            653.621f,126.340f,669.221f,135.340f,10, // w1102649440
            616.246f,92.203f,613.303f,92.103f,12, // w1102649441
            613.303f,92.103f,596.603f,81.903f,10, // w1102649441
            616.074f,-46.068f,594.574f,-52.368f,10, // w1102649443
            616.142f,-112.385f,613.483f,-112.885f,12, // w1102649444
            613.483f,-112.885f,597.383f,-124.385f,10, // w1102649444
            687.068f,-72.310f,715.068f,-60.810f,10, // w1102649445
            651.011f,-167.760f,667.511f,-144.560f,10, // w1102649446
            616.231f,-175.310f,614.031f,-175.810f,12, // w1102649447
            614.031f,-175.810f,595.931f,-192.010f,10, // w1102649447
            650.788f,-214.629f,676.588f,-200.229f,10, // w1102649448
            616.287f,-232.053f,613.612f,-232.253f,12, // w1102649449
            613.612f,-232.253f,597.212f,-243.553f,10, // w1102649449
            650.520f,-275.897f,670.520f,-264.297f,10, // w1102649450
            616.335f,-272.283f,610.383f,-275.783f,12, // w1102649451
            610.383f,-275.783f,602.183f,-303.083f,10, // w1102649451
            650.252f,-326.324f,674.552f,-328.824f,10, // w1102649452
            616.444f,-350.831f,604.344f,-351.031f,12, // w1102649453
            604.344f,-351.031f,593.144f,-358.631f,10, // w1102649453
            650.029f,-372.848f,652.629f,-385.448f,12, // w1102649455
            652.629f,-385.448f,671.329f,-379.348f,10, // w1102649455
            833.250f,23.073f,832.950f,25.973f,12, // w1102649461
            832.950f,25.973f,813.250f,43.473f,10, // w1102649461
            781.752f,-16.913f,793.252f,-39.613f,10, // w1102649462
            840.517f,-16.713f,846.517f,-34.913f,10, // w1102649463
            869.761f,23.106f,868.561f,48.906f,10, // w1102649464
            721.801f,47.458f,726.001f,65.858f,10, // w1102649466
            616.555f,352.866f,616.455f,394.866f,12, // w1102649467
            616.455f,394.866f,589.355f,382.266f,10, // w1102649467
            292.151f,-321.620f,287.351f,-322.020f,4, // w1102863389
            287.351f,-322.020f,271.151f,-347.920f,2, // w1102863389
            310.795f,-328.826f,310.995f,-361.126f,4, // w1102863390
            310.995f,-361.126f,329.095f,-364.726f,2, // w1102863390
            292.346f,-279.533f,270.946f,-299.633f,2, // w1102863391
            311.740f,-282.002f,318.240f,-282.602f,4, // w1102863393
            318.240f,-282.602f,341.040f,-275.202f,2, // w1102863393
            288.022f,-237.946f,269.322f,-256.046f,2, // w1102863394
            316.285f,-238.713f,337.285f,-230.613f,2, // w1102863396
            287.948f,-203.487f,266.048f,-213.387f,2, // w1102863397
            311.851f,-203.809f,338.951f,-199.709f,2, // w1102863398
            287.893f,-185.551f,264.093f,-175.951f,2, // w1102863399
            292.151f,-144.565f,286.151f,-144.465f,0, // w1102863401
            286.151f,-144.465f,285.951f,-132.965f,4, // w1102863401
            285.951f,-132.965f,267.251f,-133.565f,2, // w1102863401
            311.481f,-144.731f,316.581f,-143.331f,4, // w1102863403
            316.581f,-143.331f,336.381f,-154.831f,2, // w1102863403
            292.207f,-109.360f,286.107f,-110.860f,4, // w1102863404
            286.107f,-110.860f,260.207f,-99.260f,2, // w1102863404
            311.573f,-108.927f,315.973f,-108.627f,4, // w1102863406
            315.973f,-108.627f,334.473f,-113.627f,2, // w1102863406
            316.442f,-75.802f,341.342f,-72.902f,2, // w1102863408
            316.433f,-49.815f,328.733f,-54.915f,4, // w1102863409
            328.733f,-54.915f,335.333f,-39.415f,2, // w1102863409
            292.290f,-50.171f,288.090f,-50.271f,0, // w1102863411
            288.090f,-50.271f,278.590f,-45.771f,4, // w1102863411
            278.590f,-45.771f,264.590f,-46.571f,2, // w1102863411
            292.355f,-7.561f,282.155f,-7.561f,4, // w1102863412
            282.155f,-7.561f,269.255f,-13.561f,2, // w1102863412
            311.767f,-7.450f,328.267f,-7.450f,4, // w1102863414
            328.267f,-7.450f,344.867f,-3.150f,2, // w1102863414
            317.555f,54.005f,334.806f,52.986f,2, // w1102863416
            311.832f,97.262f,317.832f,97.062f,4, // w1102863419
            317.832f,97.062f,334.732f,94.062f,2, // w1102863419
            292.151f,98.686f,286.851f,98.686f,0, // w1102863420
            286.851f,98.686f,286.551f,89.086f,0, // w1102863420
            286.551f,89.086f,283.151f,88.986f,4, // w1102863420
            283.151f,88.986f,259.351f,65.386f,2, // w1102863420
            292.170f,126.729f,283.770f,126.629f,4, // w1102863421
            283.770f,126.629f,263.570f,106.729f,2, // w1102863421
            311.786f,128.408f,317.486f,128.408f,4, // w1102863423
            317.486f,128.408f,335.786f,132.908f,2, // w1102863423
            311.736f,162.889f,316.377f,163.090f,0, // w1102863426
            316.377f,163.090f,319.277f,155.990f,4, // w1102863426
            319.277f,155.990f,345.277f,173.290f,2, // w1102863426
            292.207f,167.348f,285.507f,167.248f,4, // w1102863427
            285.507f,167.248f,259.307f,138.948f,2, // w1102863427
            292.216f,173.309f,252.516f,167.209f,4, // w1102863428
            252.516f,167.209f,252.416f,165.909f,2, // w1102863428
            311.675f,193.746f,316.575f,193.746f,0, // w1102863431
            316.575f,193.746f,319.675f,186.846f,4, // w1102863431
            319.675f,186.846f,336.575f,207.246f,2, // w1102863431
            292.235f,200.429f,282.335f,199.929f,4, // w1102863433
            282.335f,199.929f,260.535f,201.229f,2, // w1102863433
            311.592f,216.919f,350.892f,233.119f,2, // w1102863435
            311.555f,228.417f,317.155f,228.617f,0, // w1102863437
            317.155f,228.617f,317.355f,233.617f,4, // w1102863437
            317.355f,233.617f,340.655f,254.517f,2, // w1102863437
            292.438f,238.480f,284.238f,238.680f,4, // w1102863439
            284.238f,238.680f,252.738f,230.280f,2, // w1102863439
            292.401f,261.264f,286.301f,261.164f,0, // w1102863440
            286.301f,261.164f,285.701f,268.764f,4, // w1102863440
            285.701f,268.764f,253.501f,260.664f,2, // w1102863440
            311.425f,266.423f,318.125f,266.423f,0, // w1102863443
            318.125f,266.423f,318.325f,276.223f,4, // w1102863443
            318.325f,276.223f,338.425f,291.623f,2, // w1102863443
            292.355f,292.432f,287.155f,292.432f,0, // w1102863444
            287.155f,292.432f,275.555f,306.332f,0, // w1102863444
            275.555f,306.332f,272.955f,306.532f,4, // w1102863444
            272.955f,306.532f,250.755f,286.132f,2, // w1102863444
            316.220f,294.633f,321.720f,306.333f,4, // w1102863448
            321.720f,306.333f,346.520f,313.433f,2, // w1102863448
            310.471f,312.224f,310.471f,317.424f,0, // w1102863449
            310.471f,317.424f,322.671f,317.424f,0, // w1102863449
            322.671f,317.424f,322.671f,319.324f,4, // w1102863449
            322.671f,319.324f,336.371f,329.924f,2, // w1102863449
            303.640f,312.236f,303.640f,318.736f,4, // w1102863450
            303.640f,318.736f,288.840f,343.236f,2, // w1102863450
            295.428f,312.205f,295.628f,318.947f,4, // w1102863451
            295.628f,318.947f,274.428f,331.247f,2, // w1102863451
            292.373f,301.483f,287.273f,301.483f,0, // w1102863452
            287.273f,301.483f,287.273f,316.683f,4, // w1102863452
            287.273f,316.683f,254.573f,315.483f,2, // w1102863452
            311.814f,-312.380f,341.314f,-313.680f,2, // w1102863455
            -321.525f,-318.852f,-339.825f,-334.752f,2, // w1103176197
            -293.308f,-338.900f,-269.408f,-337.000f,2, // w1103176198
            -293.355f,-310.201f,-270.655f,-303.801f,2, // w1103176200
            -321.589f,-289.441f,-345.789f,-292.941f,2, // w1103176202
            -293.429f,-268.225f,-270.429f,-257.025f,2, // w1103176204
            -321.701f,-238.891f,-326.901f,-238.891f,4, // w1103176205
            -326.901f,-238.891f,-345.801f,-246.591f,2, // w1103176205
            -293.494f,-229.740f,-291.294f,-229.640f,4, // w1103176208
            -291.294f,-229.640f,-272.094f,-214.940f,2, // w1103176208
            -293.558f,-193.001f,-291.058f,-192.801f,4, // w1103176210
            -291.058f,-192.801f,-273.658f,-169.201f,2, // w1103176210
            -321.793f,-157.619f,-329.793f,-180.319f,4, // w1103176211
            -329.793f,-180.319f,-347.093f,-200.519f,2, // w1103176211
            -293.651f,-138.949f,-290.951f,-138.749f,4, // w1103176213
            -290.951f,-138.749f,-270.451f,-119.249f,2, // w1103176213
            -321.913f,-129.020f,-335.713f,-137.920f,4, // w1103176214
            -335.713f,-137.920f,-342.913f,-153.620f,2, // w1103176214
            -321.923f,-89.089f,-339.023f,-105.889f,2, // w1103176217
            -293.706f,-104.646f,-290.906f,-104.546f,0, // w1103176220
            -290.906f,-104.546f,-285.706f,-95.546f,4, // w1103176220
            -285.706f,-95.546f,-272.806f,-79.746f,2, // w1103176220
            -321.932f,-46.379f,-343.832f,-63.079f,2, // w1103176221
            -293.827f,-31.579f,-277.827f,-37.279f,4, // w1103176224
            -277.827f,-37.279f,-264.427f,-31.379f,2, // w1103176224
            -321.941f,-10.619f,-326.441f,-10.619f,4, // w1103176225
            -326.441f,-10.619f,-346.641f,-19.119f,2, // w1103176225
            -293.808f,75.034f,-283.408f,74.834f,0, // w1103176229
            -283.408f,74.834f,-282.708f,99.634f,4, // w1103176229
            -282.708f,99.634f,-263.808f,119.734f,2, // w1103176229
            -321.960f,82.662f,-330.560f,86.562f,0, // w1103176230
            -330.560f,86.562f,-330.760f,94.662f,4, // w1103176230
            -330.760f,94.662f,-348.160f,96.662f,2, // w1103176230
            -321.876f,142.563f,-348.776f,141.963f,2, // w1103176232
            -293.605f,134.602f,-283.605f,134.902f,0, // w1103176235
            -283.605f,134.902f,-282.505f,145.102f,4, // w1103176235
            -282.505f,145.102f,-266.905f,160.502f,2, // w1103176235
            -321.867f,177.389f,-333.767f,177.689f,0, // w1103176236
            -333.767f,177.689f,-337.367f,199.589f,0, // w1103176236
            -337.367f,199.589f,-340.067f,199.389f,4, // w1103176236
            -340.067f,199.389f,-348.167f,183.189f,2, // w1103176236
            -293.577f,183.205f,-286.677f,183.105f,4, // w1103176239
            -286.677f,183.105f,-269.377f,206.905f,2, // w1103176239
            -321.895f,236.267f,-348.595f,233.367f,2, // w1103176240
            -293.753f,236.779f,-283.753f,236.979f,4, // w1103176242
            -283.753f,236.979f,-264.653f,253.279f,2, // w1103176242
            -293.818f,279.466f,-284.818f,279.566f,4, // w1103176244
            -284.818f,279.566f,-269.318f,300.266f,2, // w1103176244
            -321.932f,290.297f,-329.632f,290.197f,0, // w1103176245
            -329.632f,290.197f,-329.732f,288.597f,4, // w1103176245
            -329.732f,288.597f,-348.532f,274.997f,2, // w1103176245
            -321.923f,339.200f,-328.523f,339.100f,4, // w1103176247
            -328.523f,339.100f,-348.223f,319.000f,2, // w1103176247
            -318.025f,356.391f,-318.225f,371.891f,4, // w1103176248
            -318.225f,371.891f,-347.025f,360.291f,2, // w1103176248
            -293.910f,325.879f,-285.310f,326.179f,4, // w1103176249
            -285.310f,326.179f,-266.610f,350.779f,2, // w1103176249
            -293.688f,29.500f,-280.088f,29.100f,4, // w1103176254
            -280.088f,29.100f,-261.788f,34.400f,2, // w1103176254
            -277.747f,56.465f,-264.347f,69.365f,2, // w1103176256
            -322.043f,70.108f,-335.843f,70.008f,4, // w1103176257
            -335.843f,70.008f,-351.943f,48.908f,2, // w1103176257
            1172.752f,-345.294f,1147.952f,-354.794f,10, // w1103211564
            1183.685f,-349.063f,1182.985f,-366.263f,12, // w1103211565
            1182.985f,-366.263f,1208.385f,-366.863f,10, // w1103211565
            1159.931f,-262.776f,1148.531f,-265.876f,12, // w1103211566
            1148.531f,-265.876f,1131.031f,-284.376f,10, // w1103211566
            1197.284f,-295.645f,1220.384f,-295.745f,10, // w1103211569
            1159.977f,-192.434f,1154.377f,-193.034f,12, // w1103211570
            1154.377f,-193.034f,1129.677f,-213.334f,10, // w1103211570
            1197.756f,-234.043f,1211.656f,-223.143f,12, // w1103211573
            1211.656f,-223.143f,1238.656f,-207.243f,10, // w1103211573
            1160.023f,-123.415f,1148.323f,-123.515f,12, // w1103211574
            1148.323f,-123.515f,1127.823f,-145.415f,10, // w1103211574
            1221.455f,-152.938f,1239.555f,-152.338f,8, // w1103211577
            1239.555f,-152.338f,1242.055f,-144.738f,12, // w1103211577
            1242.055f,-144.738f,1268.855f,-136.738f,10, // w1103211577
            1232.693f,-131.666f,1275.693f,-97.966f,12, // w1103211579
            1275.693f,-97.966f,1314.193f,-89.966f,10, // w1103211579
            1160.051f,-71.287f,1144.151f,-71.387f,12, // w1103211580
            1144.151f,-71.387f,1126.951f,-75.987f,10, // w1103211580
            1159.172f,46.480f,1127.072f,43.180f,10, // w1103211582
            1159.450f,5.204f,1148.850f,3.304f,12, // w1103211584
            1148.850f,3.304f,1121.750f,-19.496f,10, // w1103211584
            -596.143f,-339.089f,-570.943f,-339.589f,2, // w1103861268
            -624.257f,-318.729f,-643.957f,-331.729f,2, // w1103861269
            -596.457f,-296.223f,-590.957f,-296.323f,0, // w1103861272
            -590.957f,-296.323f,-589.357f,-307.623f,4, // w1103861272
            -589.357f,-307.623f,-569.357f,-298.923f,2, // w1103861272
            -624.294f,-261.475f,-627.294f,-261.675f,0, // w1103861273
            -627.294f,-261.675f,-632.294f,-268.375f,4, // w1103861273
            -632.294f,-268.375f,-652.394f,-286.875f,2, // w1103861273
            -596.680f,-264.477f,-585.880f,-264.377f,4, // w1103861275
            -585.880f,-264.377f,-570.480f,-253.577f,2, // w1103861275
            -624.322f,-219.955f,-626.622f,-220.155f,4, // w1103861276
            -626.622f,-220.155f,-650.322f,-235.155f,2, // w1103861276
            -596.948f,-227.661f,-571.748f,-202.361f,2, // w1103861279
            -597.263f,-183.438f,-584.763f,-180.838f,4, // w1103861281
            -584.763f,-180.838f,-567.463f,-158.038f,2, // w1103861281
            -624.368f,-151.247f,-627.368f,-151.347f,4, // w1103861282
            -627.368f,-151.347f,-649.868f,-178.747f,2, // w1103861282
            -597.670f,-126.362f,-594.770f,-126.262f,4, // w1103861285
            -594.770f,-126.262f,-578.470f,-106.962f,2, // w1103861285
            -624.396f,-100.076f,-627.096f,-100.076f,4, // w1103861286
            -627.096f,-100.076f,-649.596f,-121.176f,2, // w1103861286
            -624.442f,-33.103f,-627.142f,-33.203f,4, // w1103861288
            -627.142f,-33.203f,-650.142f,-63.403f,2, // w1103861288
            -598.179f,-54.541f,-594.779f,-54.541f,0, // w1103861291
            -594.779f,-54.541f,-594.879f,-60.941f,4, // w1103861291
            -594.879f,-60.941f,-574.579f,-60.841f,2, // w1103861291
            -598.411f,-23.095f,-575.311f,-15.795f,2, // w1103861293
            -627.358f,7.806f,-646.758f,-2.894f,2, // w1103861294
            -596.763f,46.480f,-570.563f,63.180f,2, // w1103861297
            -624.414f,79.905f,-656.414f,69.705f,2, // w1103861298
            -596.689f,103.200f,-573.389f,114.500f,2, // w1103861301
            -624.481f,152.949f,-627.125f,152.849f,0, // w1103861302
            -627.125f,152.849f,-631.625f,140.649f,4, // w1103861302
            -631.625f,140.649f,-646.125f,124.449f,2, // w1103861302
            -596.605f,162.389f,-571.005f,174.789f,2, // w1103861305
            -624.526f,184.106f,-652.772f,170.006f,2, // w1103861306
            -596.541f,212.349f,-572.641f,217.849f,2, // w1103861309
            -624.433f,246.931f,-627.233f,246.931f,0, // w1103861310
            -627.233f,246.931f,-635.933f,235.131f,4, // w1103861310
            -635.933f,235.131f,-651.733f,220.431f,2, // w1103861310
            -596.485f,254.448f,-574.485f,259.948f,2, // w1103861313
            -624.433f,276.586f,-626.833f,276.486f,4, // w1103861314
            -626.833f,276.486f,-646.233f,266.286f,2, // w1103861314
            -596.430f,295.367f,-574.630f,307.467f,2, // w1103861317
            -624.433f,315.204f,-648.033f,307.604f,2, // w1103861318
            -624.433f,354.045f,-628.433f,355.145f,4, // w1103861320
            -628.433f,355.145f,-649.533f,348.645f,2, // w1103861320
            -596.393f,329.293f,-575.093f,345.793f,2, // w1103861322
            -900.341f,-368.087f,-900.341f,-375.887f,0, // w1192770328
            -900.341f,-375.887f,-893.941f,-375.887f,0, // w1192770328
            -893.941f,-375.887f,-893.841f,-382.587f,0, // w1192770328
            -893.841f,-382.587f,-891.541f,-382.887f,4, // w1192770328
            -891.541f,-382.887f,-880.441f,-366.387f,2, // w1192770328
            -898.940f,-333.796f,-894.373f,-333.796f,4, // w1285593367
            -894.373f,-333.796f,-883.273f,-317.796f,2, // w1285593367
            -898.992f,-271.193f,-893.735f,-271.093f,4, // w1285593368
            -893.735f,-271.093f,-877.235f,-250.693f,2, // w1285593368
            -899.049f,-201.718f,-894.589f,-201.619f,0, // w1285593369
            -894.589f,-201.619f,-894.389f,-208.519f,0, // w1285593369
            -894.389f,-208.519f,-889.689f,-208.419f,0, // w1285593369
            -889.689f,-208.419f,-889.889f,-220.119f,0, // w1285593369
            -889.889f,-220.119f,-887.289f,-220.119f,4, // w1285593369
            -887.289f,-220.119f,-868.989f,-204.519f,2, // w1285593369
            -899.061f,-152.148f,-894.261f,-152.348f,0, // w1285593370
            -894.261f,-152.348f,-886.661f,-172.248f,4, // w1285593370
            -886.661f,-172.248f,-873.761f,-162.648f,2, // w1285593370
            -899.113f,-124.264f,-894.443f,-124.760f,0, // w1285593371
            -894.443f,-124.760f,-894.443f,-133.960f,0, // w1285593371
            -894.443f,-133.960f,-892.443f,-133.760f,4, // w1285593371
            -892.443f,-133.760f,-877.243f,-113.260f,2, // w1285593371
            -899.124f,-93.104f,-894.924f,-92.904f,4, // w1285593372
            -894.924f,-92.904f,-880.324f,-71.304f,2, // w1285593372
            -899.177f,-47.002f,-889.097f,-47.002f,4, // w1285593373
            -889.097f,-47.002f,-879.997f,-25.402f,2, // w1285593373
            -898.820f,53.419f,-891.954f,53.618f,0, // w1285593374
            -891.954f,53.618f,-892.254f,58.518f,0, // w1285593374
            -892.254f,58.518f,-889.054f,58.418f,0, // w1285593374
            -889.054f,58.418f,-888.954f,50.318f,0, // w1285593374
            -888.954f,50.318f,-886.454f,50.318f,4, // w1285593374
            -886.454f,50.318f,-872.054f,54.218f,2, // w1285593374
            -898.980f,78.805f,-891.397f,79.404f,4, // w1285593375
            -891.397f,79.404f,-866.697f,83.604f,2, // w1285593375
            -899.095f,102.878f,-891.895f,103.378f,4, // w1285593376
            -891.895f,103.378f,-870.595f,132.378f,2, // w1285593376
            -900.512f,156.707f,-890.421f,156.807f,4, // w1285593377
            -890.421f,156.807f,-872.521f,173.607f,2, // w1285593377
            -900.480f,193.502f,-897.780f,193.602f,4, // w1285593378
            -897.780f,193.602f,-880.080f,218.802f,2, // w1285593378
            -900.512f,259.229f,-870.334f,259.829f,2, // w1285593379
            -900.459f,297.258f,-898.359f,297.258f,0, // w1285593380
            -898.359f,297.258f,-898.159f,286.558f,0, // w1285593380
            -898.159f,286.558f,-895.359f,287.058f,4, // w1285593380
            -895.359f,287.058f,-868.759f,297.058f,2, // w1285593380
            -900.502f,322.143f,-898.402f,322.243f,4, // w1285593381
            -898.402f,322.243f,-880.002f,340.443f,2, // w1285593381
            -900.512f,374.995f,-876.317f,381.994f,2, // w1285593382
            -900.472f,402.470f,-880.572f,420.970f,2, // w1285593383
            -913.297f,417.017f,-910.407f,437.546f,2, // w1285593384
            -948.005f,414.435f,-964.705f,417.935f,4, // w1285593385
            -964.705f,417.935f,-988.605f,429.335f,2, // w1285593385
            -930.461f,417.017f,-946.205f,440.135f,2, // w1299578965
            718.996f,373.649f,718.996f,372.349f,8, // w1375871785
            718.996f,372.349f,744.996f,372.349f,12, // w1375871785
            744.996f,372.349f,767.196f,367.749f,10, // w1375871785
            742.852f,380.532f,781.952f,380.032f,12, // w1375871786
            781.952f,380.032f,809.452f,374.932f,10, // w1375871786
            742.871f,388.771f,826.971f,389.771f,12, // w1375871787
            826.971f,389.771f,850.871f,374.871f,10, // w1375871787
        };

    }
}
