using System;
using UnityEngine;

namespace ReCivil
{
    // Hamad International. Local east runs 21.93 degrees north of true east.
    // Footprints, gate positions and stand centre lines © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalOTHH : Form
    {
        public const double Lat=25.2612839, Lon=51.6134875;
        const float Spin=0.3827507050f, Tau=6.28318530718f;
        const int Cream=0xdfdfd9,Alloy=0xc5c9cb,Stone=0xb9b7af,GlassBlue=0x385962;
        const int Roof=0x9b9faa,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x3b6978,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xe6b548;
        const float Degree=Tau/360f;
        readonly bool near;
        readonly float cr,sr;
        TerminalOTHH(Batch target,Vector3 position,float radians,bool detail) : base(target,position,radians+Spin) {
            near=detail;
            cr=Mathf.Cos(Spin+radians);sr=Mathf.Sin(Spin+radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalOTHH(target,origin,radians,detail);
            form.Shells();
            form.PassengerHall();
            form.Piers();
            form.Orchard();
            form.Forecourt();
            form.Emiri();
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
            Beam(a,b,r,rgb,41,sides);
        }

        static Vector3 Point(int i) {return P(Plan[i*2],Plan[i*2+1]);}
        // This test intentionally skips the public viaduct, ancillary services
        // and garages. Their coverage needs different treatment from the floor plate.
        public static bool Covers(float east,float north) {
            float c=Mathf.Cos(Spin),s=Mathf.Sin(Spin),x=east*c+north*s;
            north=north*c-east*s;east=x;
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                if(Partitions[shape]>=8)continue;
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
                var axis=(b-a).normalized;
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

        // Keep the fixed passenger galleries above their service lanes. The same
        // surveyed wall and slab rings are retained at both viewing distances.
        static readonly float[] Slab={10.41f,13.74f,13.74f,11.81f,17.61f,17.61f,4.83f,13.21f,8.44f,8.44f,.66f,2.27f,9.77f,13.64f,-.014f,24.42f};
        void Shells() {
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                int k=Partitions[shape],first=Partitions[shape+1];
                float y=Slab[k],lo=k==7?5.04f:k==15?22.39f:-1.05f;
                for(int i=Partitions[shape+4];i<Partitions[shape+5];i+=3) {
                    var a=Point(Index[i]);var b=Point(Index[i+1]);var c=Point(Index[i+2]);
                    if(k==14){Tri(Y(a,y),Y(b,y),Y(c,y),0xb4b1a9,43);continue;}
                    Tri(Y(a,y),Y(b,y),Y(c,y),k<=7?0xa7afb0:k==15?0xc4c9c9:k==10?0xc8b99d:k==11?0x9c978c:0xa7a59f,40);
                    if(lo>0) {
                        if(Cross(b-a,c-a)<0)m.Tri(At(Y(a,lo)),At(Y(b,lo)),At(Y(c,lo)),0x777f83,42);
                        else m.Tri(At(Y(a,lo)),At(Y(c,lo)),At(Y(b,lo)),0x777f83,42);
                    }
                }
                if(k==14)continue;
                for(int ring=Partitions[shape+2];ring<Partitions[shape+3];ring++) {
                    int end=Ends[ring];var a=Point(end-1);
                    for(int j=first;j<end;j++) {
                        var b=Point(j);if((b-a).sqrMagnitude>.001f)Skin(k,a,b,-Normal(b-a),lo,y);a=b;
                    }
                    first=end;
                }
            }
            if(!near)return;
            for(int i=0;i<StandLines.Length;i+=4) {
                var a=V(StandLines[i],.036f,StandLines[i+1]);var b=V(StandLines[i+2],.036f,StandLines[i+3]);
                var side=Normal(b-a);
                Ribbon(a,b,.23f,Yellow,42);
                var axis=(b-a).normalized;
                for(int s=-1;s<=1;s+=2) {
                    var p=a+axis*1.46f+side*(s*15.3f);var q=p+axis*31;
                    Ribbon(p,q,.2f,0xac6658,42);
                    Ribbon(q,q+side*(s*7.21f)+axis*11.52f,.2f,0xac6658,42);
                }
                for(int t=0;t<3;t++) {
                    var p=Between(a,b,.061f*t);Ribbon(p-side*2.1f,p+side*2.1f,.224f,Yellow,42);
                }
            }
        }
        void Skin(int k,Vector3 a,Vector3 b,Vector3 n,float lo,float y) {
            if(k==10||k==11||k==15){Band(a,b,n,lo,y,k==15?0x8e9798:0xc9b99f,34);return;}
            float length=(a-b).magnitude;var d=(b-a)/length;
            bool corridor=k==7,park=k==8||k==9,gate=k>0&&k<6;
            float sill=corridor?lo+1.31f:gate?4.78f:park?.54f:.34f;
            Band(a,b,n,lo,sill,gate?0xb8b2a7:0xa99e8b,43);
            int glass=park?0x3b4143:gate?0x375359:k==6?0x668894:k==7?0x4f6268:k==13?0x415c64:0x364d52;
            Band(a,b,n,sill,y-.81f,glass,18);
            Band(a,b,n,y-.81f,y,corridor?0xbac3c5:k==6?Cream:0xb4b5af,41);
            if(gate||park)Band(a,b,n,park?3.58f:8.15f,park?4.32f:8.87f,park?0xc1bdb2:0x818d8c,41,.091f);
            if(!near||length<1.46f)return;
            int count=Math.Max(1,(int)Math.Round(length/(park?7.49f:corridor?3.08f:3.63f)));
            for(int i=0;i<count;i++) {
                var c=Between(a,b,(i+.5f)/count);
                float w=corridor?.071f:park?.31f:i%4==0?.151f:.061f;
                Band(c-d*w,c+d*w,n,park?lo:sill,y-.31f,park?Stone:0x8f9998,41,.164f);
                if(corridor && length>6) {
                    var start=Between(a,b,i/(float)count)+n*.17f;
                    var end=Between(a,b,(i+1f)/count)+n*.17f;
                    Strap(Y(start,i%2==0?sill:y-.86f),Y(end,i%2==0?y-.86f:sill),n,.16f,0xbac0bf);
                }
                if(!gate||i%5!=3||i==count-1)continue;
                var q=c-d*1.86f;var r=c+d*1.86f;
                Band(q,r,n,.05f,3.82f,0x636c6b,40,.072f);
                Band(q,r,n,3.82f,4.24f,Graphite,41,.13f);
                for(int j=-1;j<=1;j+=2) {
                    var f=c+d*(j*2.15f)+n*.42f;
                    Tube(f,Y(f,1.23f),.097f,Yellow);
                }
            }
            for(float h=sill+2.61f;h<y-1;h+=2.93f)Band(a,b,n,h-.067f,h+.071f,0x94a1a0,41,.087f);
        }
        void Rim(Vector3 a,Vector3 b,Vector3 n,float depth,int color) {
            Wall(a,b,Up(b,-depth),Up(a,-depth),n,color,41);
        }
        void Windbreak(Vector3 a,Vector3 b,Vector3 n,float y) {
            var aa=Y(a,y);var bb=Y(b,y);
            Wall(aa,bb,b,a,n,0x39555b,18);
            if(!near)return;
            Tube(aa+n*.13f,a+n*.13f,.149f,0x8b979a);
            for(float t=y+3;t<Math.Min(a.y,b.y)-.21f;t+=3.12f)Band(a,b,n,t-.071f,t+.071f,0x788889,41,.094f);
        }

        // First phase, 160 m principal arch between two 80 m outer arches.
        // The 3D frame is visible through the projecting wave at both ends.
        static float Wave(float z) {
            float d=Math.Abs(z+89.5f);
            if(d<57.6f)return 46.8f-19.12f*(1-Mathf.Cos(d*Tau/230.4f));
            if(d<67.6f){float t=67.6f-d;return 25.07f+.0261f*t*t;}
            return 25.07f+13.55f*S(d,67.6f,135.5f);
        }
        static float HeadWidth(float z) {return 130.6f+8.1f*S(z,-45,25);}
        static Vector3 SkinPoint(float x,float z) {
            float offset=S(Math.Abs(x),71.5f,75.65f)*(1-S(Math.Abs(x),79.7f,82.6f));
            return V(x,Wave(z)-offset*.9f,z);
        }
        void PassengerHall() {
            int rows=near?68:30;
            float[] bays={-1,-.62f,-.56f,0,.56f,.62f,1};
            for(int i=0;i<rows;i++) {
                float a=-211.4f+237*i/rows,b=-211.4f+237*(i+1)/rows;
                for(int j=0;j<6;j++) {
                    var l=SkinPoint(HeadWidth(a)*bays[j],a);var h=SkinPoint(HeadWidth(b)*bays[j],b);
                    var r=SkinPoint(HeadWidth(a)*bays[j+1],a);var q=SkinPoint(HeadWidth(b)*bays[j+1],b);
                    bool light=j==1||j==4;
                    Top(l,r,q,h,light?0x688992:0xc3c5c4,light?18:40);
                    Wall(Up(l,-1.71f),Up(r,-1.71f),Up(q,-1.71f),Up(h,-1.71f),-Vector3.up,0xcac0a8,41);
                    if(near&&light) {
                        Tube(Up(l,.15f),Up(h,.15f),.18f,Silver);
                        Tube(Up(r,.15f),Up(q,.15f),.18f,Silver);
                        Tube(Up(l,.13f),Up(r,.13f),.103f,Cream,3);
                    }
                }
                for(int s=-1;s<2;s+=2) {
                    var l=SkinPoint(HeadWidth(a)*s,a);var r=SkinPoint(HeadWidth(b)*s,b);
                    var normal=P(s,0);
                    Rim(l,r,normal,1.73f,0xc2bfb5);
                    Tube(Up(l,-1.57f),Up(r,-1.57f),.24f,0x615f57);
                    if(b<=-170.66f)continue;
                    l=V(125.48f*s,Wave(a)-1.64f,a);r=V(125.48f*s,Wave(b)-1.64f,b);
                    Windbreak(l,r,normal,10.36f);
                    if(near) {
                        Tube(l+normal*.45f,r+normal*.45f,.48f,0x5a615f);
                        if(i%3==0)Tube(Y(l+normal*.38f,10.31f),Up(l+normal*.38f,-.05f),.264f,0x717772);
                    }
                }
                if(!near)continue;
                for(int j=-8;j<=8;j++) {
                    float x=14.09f*j;
                    var l=SkinPoint(x,a);var h=SkinPoint(x,b);
                    Ribbon(Up(l,.062f),Up(h,.062f),.128f,0x9ca8ad,41);
                    if(i%3==1&&Math.Abs(j)<8)Tube(Up(l,-2.11f),Up(h,-2.11f),.21f,0x766e62);
                }
                if(a< -177&&i%2==0)for(int j=-7;j<8;j++) {
                    var v=V(j*16.02f,Wave(a)-1.96f,a);
                    Tube(v,v+P(11.6f,0),.079f,0xf6d9a7,3);
                }
            }
            for(int i=-3;i<=3;i++) {
                float x=Math.Abs(i)==3?i*42.43f:i*40.96f;
                if(!near&&Math.Abs(i)<3)continue;
                for(int j=0;j<36;j++) {
                    float a=-1+j/18f,b=a+1/18f;
                    var u=V(x,43.94f-44.52f*Math.Abs(a*a*a),-89.5f+a*80);
                    var v=V(x,43.94f-44.52f*Math.Abs(b*b*b),-89.5f+b*80);
                    u.y=Math.Min(u.y,Wave(u.z)-2.46f);v.y=Math.Min(v.y,Wave(v.z)-2.46f);
                    Tube(u,v,1.61f,0x626764,4);
                }
                for(int s=-1;s<2;s+=2)for(int j=0;j<12;j++) {
                    float a=j/12f,b=(j+1)/12f;
                    var u=V(x+1.72f,-.58f+37.1f*(1-Sq(1-a)),-89.5f+s*(40+a*80));
                    var v=V(x+1.72f,-.58f+37.1f*(1-Sq(1-b)),-89.5f+s*(40+b*80));
                    u.y=Math.Min(u.y,Wave(u.z)-2.45f);v.y=Math.Min(v.y,Wave(v.z)-2.45f);
                    Tube(u,v,1.52f,0x777c78);
                }
            }
            for(int i=0;i<2;i++) {
                float z=i==0?-170.68f:24.49f;
                var a=P(-125.5f,z);var b=P(125.5f,z);var n=P(0,i==0?-1:1);
                Screen(a,b,n,10.33f,Wave(z)-1.68f,0x27484c,2.61f,2.54f);
                if(!near)continue;
                for(int j=-9;j<=9;j++) {
                    var x=P(13.29f*j,z)+n*.4f;
                    Tube(Y(x,10.26f),Y(x+n*.73f,Wave(z)-1.66f),.29f,0x696f6e);
                }
            }
            foreach(float z in new[]{-211.4f,25.6f}) {
                float w=HeadWidth(z);
                for(int j=0;j<6;j++)Rim(SkinPoint(w*bays[j],z),SkinPoint(w*bays[j+1],z),P(0,z<0?-1:1),1.72f,Alloy);
            }
            // Extruded triangular rooflights have a raised upstand and a blue glass face.
            if(near)for(int row=0;row<9;row++)for(int col=-8;col<=8;col++) {
                float x=col*14.2f+(row%2==0?3.55f:-3.55f),z=-140.1f+row*12.11f;
                if(Math.Abs(Math.Abs(x)-77)<6)continue;
                var a=SkinPoint(x-2.55f,z);var b=SkinPoint(x+2.55f,z);var c=SkinPoint(x,z+5.11f);
                a=Up(a,.23f);b=Up(b,.23f);c=Up(c,1.15f);
                Tri(a,b,c,0x689298,18);
                Tube(a,c,.143f,Silver);Tube(b,c,.143f,Silver);
                Rim(a,c,P(-1,1),1.36f,0x9da9a8);Rim(b,c,P(1,1),1.36f,0x879794);
            }
            TransferHall();
        }
        static Vector3 Crown(float x,float z) {
            float c=1-Sq((z-99)/82);
            return V(x,23.6f+12.03f*c+2.15f*(1-Sq(x/150)),z);
        }
        void TransferHall() {
            int steps=near?28:12;
            for(int i=0;i<steps;i++) {
                float z=23+153f*i/steps,next=23+153f*(i+1)/steps;
                float w=152.4f-.151f*(z-23),v=152.4f-.151f*(next-23);
                for(int j=0;j<14;j++) {
                    float p=j/7f-1,t=(j+1)/7f-1;
                    var a=Crown(w*p,z);var b=Crown(w*t,z);
                    var c=Crown(v*t,next);var d=Crown(v*p,next);
                    bool pane=(j==3||j==10)&&i>1&&i<steps-2;
                    Top(a,b,c,d,pane?0x66858d:0xb4bdbe,pane?18:40);
                    if(near) {
                        Ribbon(Up(a,.086f),Up(d,.086f),.23f,0xd5d7d3);
                        if(pane)Tube(Up(a,.108f),Up(b,.108f),.146f,Silver);
                    }
                    if(i==0||i==steps-1)Windbreak(i==0?a:d,i==0?b:c,P(0,i==0?-1:1),10.39f);
                }
                for(int s=-1;s<=1;s+=2) {
                    var a=Crown(s*w,z);var b=Crown(s*v,next);
                    Windbreak(a,b,P(s,0),10.33f);Rim(a+P(s*.2f,0),b+P(s*.2f,0),P(s,0),1.39f,Alloy);
                }
            }
        }

        void Piers() {
            for(int side=-1;side<=1;side+=2) {
                float x=side==-1?-460.14f:467.41f,z=side==-1?20.61f:18.72f;
                PitchedWalk(P(224*side,z),P(x,z),32.36f,32.36f,13.71f,18.87f,5.88f,13,true);
                TransferWing(side);
            }
            // Full-length central pier, with a pinched waist and staggered rooflights.
            for(int k=0;k<14;k++) {
                float z=173.6f+45.46f*k,n=z+45.46f;
                float w=36.67f+12.02f*Sq((z-438)/270),q=36.67f+12.02f*Sq((n-438)/270);
                PitchedWalk(P(5.46f,z),P(5.46f,n),w,q,11.76f,21.87f,4.74f,2,k==13);
                if(!near)continue;
                for(int j=-2;j<=2;j++)for(int r=0;r<4;r++) {
                    float x=j*7.55f;float h=26.66f-4.74f*Sq(x/(.5f*(w+q)));float p=z+5.67f+11.34f*r+(j%2)*1.65f;
                    var c=V(5.46f+x,h+.25f,p);var a=c+P(-2.1f,-2);var b=c+P(2.1f,-2);var tip=Up(c+P(0,2.45f),.83f);
                    Tri(a,b,tip,0x738b92,18);Tube(a,tip,.124f,Cream,3);Tube(b,tip,.124f,Cream,3);
                    Rim(a,tip,P(-1,1),1.22f,Alloy);Rim(b,tip,P(1,1),1.22f,Silver);
                }
            }
            PitchedWalk(P(-17.4f,711),P(-185,888.6f),40.91f,39.44f,11.8f,20.38f,3.54f,10,true);
            PitchedWalk(P(30.2f,711),P(199.8f,882.2f),41.2f,39.92f,11.8f,20.38f,3.54f,10,true);
            Extension(-1);Extension(1);
            var band=P(0,984.62f);
            for(int i=0;i<37;i++) {
                float x=-189.3f+i*10.66f;
                var a=V(x,24.85f,band.z);var b=a+P(10.66f,0);
                Rim(a,b,P(0,-1),.55f,0x828d90);
                Top(a,b,b+P(0,4.4f),a+P(0,4.4f),0x748e95,18);
                if(near)Tube(a,a+P(0,4.4f),.13f,Silver);
            }
            // Slab to roof glazing is needed along the north face of the garden hall.
            for(int j=-10;j<11;j++) {
                var a=P(j*22.8f+3,1022.52f);var b=a+P(22.8f,0);
                Screen(a,b,P(0,1),11.77f,24.34f,0x4b656a,3.7f,3.39f);
                Band(a,b,P(0,1),22.56f,24.47f,Alloy,41,.14f);
            }
        }
        void TransferWing(int side) {
            float x=side*189.08f,z=side<0?18.7f:17.46f;
            Box(130.41f,59.13f,13.36f,24.5f,0xcfc9bb,34,x,z);
            Box(130.92f,59.66f,24.5f,25.27f,0xa1a6a5,40,x,z);
            for(int s=-1;s<2;s+=2) {
                var n=P(0,s);var c=P(x,z)+n*29.75f;
                Band(c-P(65,0),c+P(65,0),n,14.27f,15.29f,0x636e72,18);
                if(!near)continue;
                for(int row=0;row<3;row++)for(int i=-5;i<=5;i++) {
                    if((i*i+row*2+i)%5==0)continue;
                    var a=c+P(i*10.73f+((row+i)%2)*1.67f,0);
                    float w=2.85f+(i%3)*.57f,h=16.64f+row*2.68f;
                    Band(a-P(w,0),a+P(w,0),n,h,h+1.23f,0x53666b,18,.14f);
                }
            }
            if(near)for(int i=-3;i<4;i++)Equipment(x+i*15,22,25.28f);
        }
        void PitchedWalk(Vector3 a,Vector3 b,float wa,float wb,float sill,float spring,float rise,int bays,bool cap) {
            var dir=(b-a).normalized;var n=Normal(dir);int count=near?16:6;
            for(int j=0;j<count;j++) {
                float t=j*2f/count-1,q=(j+1)*2f/count-1;
                var l=Y(a+n*(t*wa),spring+rise*(1-t*t));var u=Y(a+n*(q*wa),spring+rise*(1-q*q));
                var r=Y(b+n*(t*wb),spring+rise*(1-t*t));var v=Y(b+n*(q*wb),spring+rise*(1-q*q));
                Top(l,u,v,r,0xadb7ba,40);
                if(near) {
                    Ribbon(Up(l,.09f),Up(r,.09f),.18f,0x929ea3);
                    for(int k=0;k<bays;k++) {
                        var x=Between(l,r,k/(float)bays);var z=Between(u,v,k/(float)bays);
                        Ribbon(Up(x,.19f),Up(z,.19f),.33f,0xc7cbcb);
                    }
                }
                if(cap) {
                    Windbreak(r,v,dir,sill);
                    Tube(r,v,.34f,0xcbd2d4);
                }
            }
            for(int s=-1;s<=1;s+=2) {
                var p=a+n*(s*wa);var q=b+n*(s*wb);var side=n*s;
                Screen(p,q,side,sill,spring,0x335155,3.18f,2.66f);
                Band(p,q,side,spring-1.79f,spring,0xbcc3c3,41,.19f);
                var edge=side*1.03f;
                Top(Y(p,spring),Y(q,spring),Y(q+edge,spring),Y(p+edge,spring),Silver,41);
                Band(p+edge,q+edge,side,spring-.48f,spring,0xabb6b7,41);
                if(near)for(int k=0;k<bays;k++) {
                    var root=Between(p,q,(k+.45f)/bays);
                    Tube(Y(root+side*.34f,sill),Y(root+side*.34f,spring-.31f),.228f,0x86989e);
                }
            }
        }
        void Extension(int s) {
            // The mitred section at the elbow is shared by both branches.
            var a=s<0?P(-184.68f,889.7f):P(199.56f,883.04f);
            var b=s<0?P(-357.22f,1060.76f):P(380.78f,1061.7f);
            var c=s<0?P(-515.77f,1060.76f):P(538.01f,1061.7f);
            var n=Normal(b-a)*39.04f;var e=Normal(c-b)*38.29f;
            var corner=(n.normalized+e.normalized).normalized*41.91f;
            Fold(a,b,n,corner,false);
            Fold(b,c,corner,e,true);
        }
        void Fold(Vector3 a,Vector3 b,Vector3 n,Vector3 miter,bool cap) {
            var outwards=(b-a).normalized;
            float[] span={-1.05f,-.87f,-.19f,-.12f,.12f,.19f,.87f,1.05f};
            float[] crest={21.03f,22.13f,24.49f,24.16f,24.16f,24.49f,22.13f,21.03f};
            for(int i=0;i<span.Length-1;i++) {
                var u=Y(a+n*span[i],crest[i]);var v=Y(a+n*span[i+1],crest[i+1]);
                var x=Y(b+miter*span[i],crest[i]);var z=Y(b+miter*span[i+1],crest[i+1]);
                Top(u,v,z,x,i==3?0x7b959c:i==0||i==6?0xabb3b5:0xc8cecd,i==3?18:40);
                if(cap)Windbreak(x,z,outwards,17.56f);
                if(!near)continue;
                for(int k=0;k<21;k++) {
                    var r=Between(u,x,k/21f);var t=Between(v,z,k/21f);
                    Ribbon(Up(r,.081f),Up(t,.081f),.171f,i==3?Cream:0x9fa7a9);
                }
                Ribbon(Up(u,.139f),Up(x,.139f),.32f,0xd4d8d6);
            }
            for(int sign=-1;sign<=1;sign+=2) {
                var p=a+n*sign;var q=b+miter*sign;var side=Normal(b-a)*sign;
                Screen(p,q,side,17.51f,21.06f,0x36535c,3.69f,2.02f);
                Band(a+n*(1.05f*sign),b+miter*(1.05f*sign),side,19.89f,21.03f,Alloy,41);
                if(!near)continue;
                for(int i=0;i<16;i++) {
                    var t=Between(p,q,(i+.5f)/16);
                    Tube(Y(t,13.49f),Y(t+side*1.7f,20.13f),.23f,Silver);
                }
            }
        }

        // The triangular garden is an opening in the high roof. The arcade
        // floor and three tree-shaped supports are modelled beneath the glass.
        static readonly Vector3[] Axes={P(9,861),P(-46,956.2628f),P(64,956.2628f)};
        static float AxisRange(Vector3 p) {
            return Math.Min((p-Axes[0]).magnitude,Math.Min((p-Axes[1]).magnitude,(p-Axes[2]).magnitude));
        }
        static Vector3 CapVertex(int i) {
            Vector3 p=P(Lattice[2*i],Lattice[2*i+1]);
            float r=AxisRange(p),t=1-T(r,2.9f,43.15f);
            p.y=34.0f-22.24f*t*t*t-.7f*S(r,48,66);
            return p;
        }
        void Orchard() {
            var p=new Vector3[Lattice.Length/2];
            for(int j=0;j<p.Length;j++)p[j]=CapVertex(j);
            for(int j=0;j<Cells.Length;j+=3) {
                var a=p[Cells[j]];var b=p[Cells[j+1]];var c=p[Cells[j+2]];
                // Open cells between the glazing strips allow the planted floor
                // to be seen through the opaque scenery material.
                if(near && j%5!=0 && Math.Min(a.y,Math.Min(b.y,c.y))>21.64f)continue;
                Tri(a,b,c,j%7<3?0x779da5:0x62858c,18);
            }
            if(near)for(int i=0;i<Bars.Length;i+=2) {
                var a=p[Bars[i]];var b=p[Bars[i+1]];
                Tube(a,b,Math.Min(a.y,b.y)<25?.21f:.127f,0xa7bbbd,3);
            }
            for(int i=Partitions.Length-6;i>=0;i-=6) {
                if(Partitions[i]!=15)continue;
                int first=Partitions[i+1];
                for(int j=Partitions[i+2];j<Partitions[i+3];j++) {
                    int end=Ends[j];var a=Point(end-1);
                    for(int k=first;k<end;k++) {
                        var b=Point(k);var n=-Normal(b-a);
                        if(j==Partitions[i+2]) {
                            Band(a,b,n,11.78f,22.39f,0x455e65,18);
                            if(near)Band(a,b,n,16.74f,17.53f,0x9eabb0,41,.15f);
                        } else {
                            Band(a,b,n,11.79f,17.03f,0x4b5149,16);
                            Band(a,b,n,17.03f,18.04f,0xaf9068,34,.11f);
                            Band(a,b,n,18.04f,22.62f,0x376068,18);
                            var u=Y(a,34-22.24f*Mathf.Pow(1-T(AxisRange(a),2.9f,43.15f),3)-.7f*S(AxisRange(a),48,66));
                            var v=Y(b,34-22.24f*Mathf.Pow(1-T(AxisRange(b),2.9f,43.15f),3)-.7f*S(AxisRange(b),48,66));
                            Wall(Y(a,24.37f),Y(b,24.37f),v,u,n,0x607e84,18);
                            Tube(u,v,.302f,0xb6c8c9);
                            if(near) {
                                Tube(Y(a,24.3f),u,.107f,0xaab6b3,3);
                                Tube(Y(a,17.86f),Y(b,17.86f),.39f,0xb39977);
                            }
                        }
                        a=b;
                    }
                    first=end;
                }
            }
            if(!near)return;
            foreach(var c in Axes) {
                Drum(12,3.42f,3.06f,11.75f,12.22f,0xa5ac9b,34,c.x,c.z);
                Drum(12,3.15f,2.93f,12.22f,12.5f,0x608182,18,c.x,c.z);
                for(int j=0;j<22;j++) {
                    var a=c+Polar(4.04f,13.14f,j*Tau/22);var b=c+Polar(4.04f,13.14f,(j+1)*Tau/22);
                    Tube(a,b,.086f,Silver);
                    if(j%2==0)Tube(a,Y(a,11.79f),.071f,Silver,3);
                }
            }
            Pond();
            for(int i=0;i<28;i++) {
                float u=i/28f,v=(i+1)/28f;
                var a=WalkAt(u);var b=WalkAt(v);
                Deck(a,b,3.65f,.52f,0xcabc9e,34);
                for(int s=-1;s<2;s+=2) {
                    var t=Normal(b-a)*(1.76f*s);
                    Tube(a+t,Up(a+t,1.22f),.073f,Alloy);
                    Tube(Up(a+t,1.22f),Up(b+t,1.22f),.091f,Silver);
                }
                if(i%4==2)Tube(Up(a,-.12f),Y(a,11.78f),.28f,Stone,6);
            }
            int placed=0;
            for(int j=0;j<22;j++)for(int k=0;k<25;k++) {
                float x=-63.8f+k*6.03f+1.26f*Mathf.Sin(j*13+k*31);
                float z=846.4f+6.11f*j+1.51f*Mathf.Cos(k*2.1f+j*.71f);
                var t=P(x,z);
                float d=AxisRange(t);
                if(!InsideGrove(t)||d<10.6f||z>974.76f||Math.Abs(x-9)>20.0f+.526f*(z-852.1f)||Math.Abs(x-9)>70.6f)continue;
                if(Sq((x-10.7f)/26)+Sq((z-934.3f)/16.93f)<1||Math.Abs(z-WalkAt(T(x,-51,69)).z)<5.82f)continue;
                if(Math.Abs(x-9)<4.65f&&z<918)continue;
                if(x> -16&&x<38&&z>914&&z<939)continue;
                float h=Math.Min(5.37f+5.22f*(.5f+.5f*Mathf.Sin(k*7.8f+j*3.27f)),d*.69f);
                float roofLimit=34-22.24f*Mathf.Pow(1-T(d-5.05f,2.9f,43.15f),3);
                h=Math.Min(h,roofLimit-15.04f);
                int c=(k+2*j)%3==0?0x516d4a:(k+j)%2==0?0x416845:0x658149;
                RootBed(V(x,12.17f,z),j*2.7f+k*.771f,c);
                float az=k*1.73f+j*2.39996f;
                var foot=V(x,12.16f,z);
                Rosette(foot+Polar(1.21f,0,az),az,.92f);
                if(h<4.15f||(j*17+k)%5==0) {
                    Rosette(foot-P(1.51f,.66f),az+1.61f,1.16f);
                    continue;
                }
                if(placed++%4==0)FeatherPalm(foot,h,az);
                else Broadleaf(foot,h,az,(k+j)%3==0);
            }
        }
        // The 575 m² garden pool has a clear promenade on the south bank.
        // Sixty-four stations approximate a gently curved kidney-shaped rim.
        static Vector3 Shore(float t) {
            float s=Mathf.Sin(t),r=1+.096f*Mathf.Cos(3*t-.4f)+.052f*Mathf.Sin(2*t+.7f);
            return P(18.38f*r*Mathf.Cos(t)+3.12f*(s*s-.29f),9.844039f*r*s);
        }
        void Pond() {
            var c=V(10.7f,12.08f,934.3f);
            for(int i=0;i<64;i++) {
                float angle=Tau*i/64;
                var a=Shore(angle);var b=Shore(angle+Tau/64);
                var v=c+a;var w=c+b;
                var u=Up(v,.153f);var t=Up(w,.153f);
                var p=Up(c+a*1.068f,.153f);var q=Up(c+b*1.068f,.153f);
                Tri(c,v,w,0x367c79,18);
                Top(u,t,q,p,i%4==0?0xb7ad97:0xcaba9f,34);
                Wall(v,w,t,u,-a,0x938e77,34);
                Rim(p,q,a,.46f,0x9d937e);
                if(i%4==0)Ribbon(c+a*.81f+Vector3.up*.027f,c+b*.81f+Vector3.up*.027f,.088f,0x589391,18);
                // A few planted shelves break the reflection on the north side.
                if(i>=4&&i<28&&i%3!=0) {
                    var g=c+a*.924f;
                    for(int j=0;j<4;j++) {
                        var n=Polar(.78f,.037f+.022f*j,j*2.4f+i*.76f);
                        var f=g+n;var lateral=Normal(n)*.36f;
                        Tri(Up(g,.034f),f-lateral,f+n*.5f,0x668248,38);
                        Tri(Up(g,.034f),f+lateral,f+n*.5f,0x769459,38);
                    }
                }
                if(i>=32||i<2)continue;
                var e=c+a*1.094f;
                Drum(7,1.45f,1.32f,11.77f,12.21f,i%2==0?0x597a44:0x506340,38,e.x,e.z,.78f);
                Rosette(Y(e,12.17f),angle*5.1f,1.01f+.38f*(i%3));
                if(i%4==0) {
                    var f=Y(e,12.19f);
                    Tube(f,Up(f,.85f),.042f,0x49653d,3);
                    for(int j=0;j<5;j++) {
                        var tip=Up(f,.84f)+Polar(.23f,.25f,j*Tau/5);
                        Leaf(Up(f,.76f),tip,.142f,0xe87647,0xb74c2f);
                    }
                }
            }
        }
        static bool InsideGrove(Vector3 p) {
            bool inside=true;
            for(int i=0;i<3;i++) {
                var a=Axes[i];var d=Axes[(i+1)%3]-a;
                if(Cross(d,p-a)<0)inside=false;
                var q=a+d*Clamp(Vector3.Dot(p-a,d)/d.sqrMagnitude,0,1);
                if((q-p).sqrMagnitude<18.3f*18.3f)return true;
            }
            return inside;
        }
        // Different diagonals on the two sides form a folded, closed blade.
        // This keeps leaf sprays visible below the raised walk and from above.
        void Leaf(Vector3 stem,Vector3 end,float w,int light,int dark) {
            var n=Normal(end-stem)*w;
            var mid=Up(Between(stem,end,.48f),-w*.364f);
            var a=mid-n;var b=mid+n;
            Tri(stem,a,end,light,38);Tri(stem,b,end,dark,38);
            Wall(a,stem,b,end,-Vector3.up,dark,38);
        }
        static Vector3 BedEdge(Vector3 foot,float a,float seed) {
            float r=2.37f+.34f*Mathf.Cos(seed+a*2)+.32f*Mathf.Sin(3*a-seed);
            return foot+V(r*Mathf.Cos(a),-.091f+.025f*Mathf.Cos(5*a+seed),r*.826f*Mathf.Sin(a));
        }
        void RootBed(Vector3 foot,float seed,int green) {
            for(int j=0;j<11;j++) {
                var l=BedEdge(foot,j*Tau/11,seed);var r=BedEdge(foot,(j+1)*Tau/11,seed);
                Tri(foot,l,r,green,38);
                Wall(l,r,Y(r,11.79f),Y(l,11.79f),Flat(l-foot),0x77694e,38);
                if(j%4!=1)continue;
                var p=Between(foot,l,.71f);
                for(int i=0;i<4;i++) {
                    var t=Up(p,.43f+.28f*Mathf.Cos(i*3.63f+seed))+Polar(.73f,0,i*1.86f+j);
                    Leaf(Up(p,-.01f),t,.164f,i%2==0?0x668a40:0x7d9148,0x426539);
                }
            }
        }
        void Rosette(Vector3 foot,float az,float r) {
            for(int j=0;j<9;j++) {
                float size=r*(.76f+.19f*Mathf.Sin(j*11.3f+az));
                var e=foot+Polar(size,r*(.38f+.096f*(j%4)),az+j*2.3999f);
                Leaf(foot,e,.183f*r,j%2==0?0x6c914e:0x567a40,j%3==0?0x365f36:0x406d41);
            }
        }
        static Vector3 Frond(Vector3 root,Vector3 axis,float span,float lift,float t) {
            float height=3.71f*t*(1-t)+lift*t;
            return root+axis*(span*t)+Vector3.up*height;
        }
        void FeatherPalm(Vector3 foot,float height,float az) {
            var elbow=foot+Polar(.51f,height*.65f,az);var crown=foot+Polar(.72f,height,az+.28f);
            Tube(foot,elbow,.179f,0x83715c,6);
            Tube(elbow,crown,.134f,0x95866a,5);
            Tube(Up(crown,-.64f),crown,.237f,0x66713c,6);
            for(int j=0;j<10;j++) {
                var axis=Polar(1,0,j*2.39996f+az);var side=Normal(axis);
                float len=2.74f+.38f*Mathf.Sin(j*4.58f+az);
                float droop=.64f-.53f*(j%4);
                if(j>=8){droop=1.33f+.38f*(j-8);len*=.72f;}
                for(int k=0;k<5;k++) {
                    float u=k*.2f,v=u+.2f;
                    var l=Frond(crown,axis,len,droop,u);var h=Frond(crown,axis,len,droop,v);
                    var t=side*(.064f-.038f*u);
                    Top(l-t,l+t,h+t,h-t,0x6c8049,38);
                    if(k<1)continue;
                    for(int s=-1;s<=1;s+=2) {
                        float w=.41f+.31f*Mathf.Sin(u*Tau*.5f)-.17f*u;
                        var tip=h+side*(s*w)+axis*(.33f-.16f*u);
                        Leaf(l,Up(tip,-.37f-.11f*(j%3)),.157f,s>0?0x628641:0x4f763c,j%2==0?0x3e683d:0x41603a);
                    }
                }
            }
        }
        void Broadleaf(Vector3 foot,float height,float az,bool upright) {
            var bend=foot+Polar(.38f,height*.44f,az);
            var crotch=foot+Polar(.64f,height*.64f,az+.27f);
            var tip=foot+Polar(.72f,height*.96f,az+.47f);
            Tube(foot,bend,.207f,0x756451,5);Tube(bend,crotch,.159f,0x87735a,5);Tube(crotch,tip,.113f,0x85755b,4);
            for(int i=0;i<5;i++) {
                float a=az+i*2.39996f;
                var axis=Polar(1,0,a);var tangent=Normal(axis);
                var root=i<2?Between(bend,crotch,.32f+.51f*i):Between(crotch,tip,.08f+.22f*(i-2));
                float spread=(upright?1.07f:1.53f)*(.91f+.13f*Mathf.Cos(az+i*.78f));
                var fork=root+axis*(spread*.61f)+Vector3.up*(height*(upright?.211f:.146f));
                Tube(root,fork,.103f,0x78634e,4);
                for(int j=-1;j<=1;j+=2) {
                    float lift=(upright?.152f:.084f)*height+.18f*j;
                    var twig=fork+axis*(spread*.55f)+tangent*(j*.62f)+Vector3.up*lift;
                    Tube(fork,twig,.057f,0x837356,3);
                    Spray(twig,a+.82f*j,spread,upright,(i+j+9)%4);
                }
            }
            Spray(tip,az*2.08f,1.19f,upright,2);
        }
        void Spray(Vector3 twig,float angle,float size,bool upright,int band) {
            float reach=Math.Min(1.55f,.47f+size*.68f);
            int light=band==0?0x709047:band==1?0x557b40:band==2?0x648949:0x447343;
            int dark=band==0?0x426539:band==1?0x375e3a:band==2?0x456c3c:0x31583a;
            int count=twig.z<882||twig.z>967?4:6;
            for(int j=0;j<count;j++) {
                float a=angle+j*2.399963f;
                float length=reach*(.84f+.19f*Mathf.Sin(a*2.37f));
                float drop=(upright?.11f:-.29f)+.326f*Mathf.Cos(j*3.16f+angle);
                var elbow=twig+Polar(length*.51f,.46f+drop*.29f,a);
                var tip=twig+Polar(length,drop,a+.17f);
                var d=Polar(.31f,.11f,a+.37f);
                Leaf(twig,elbow,.278f,light,dark);Leaf(elbow,tip,.31f,light,dark);
                if(j%2==0)Leaf(elbow,elbow+d+Polar(.37f,-.44f,a+1.67f),.193f,light,dark);
            }
        }

        static Vector3 WalkAt(float t) {return V(-51+120*t,16.5f+1.19f*Mathf.Sin(Tau*.5f*t),922-15.54f*Mathf.Sin(Tau*.5f*t));}
        void DatePalm(float x,float z,float y,float h) {
            var foot=V(x,y,z);var head=foot+V(.32f*Mathf.Sin(z),h,.4f*Mathf.Cos(x));
            Tube(foot,head,.183f,0x8d7356,5);
            for(int i=0;i<11;i++) {
                var n=Polar(1,0,x*.03f+i*Tau/11);var v=Normal(n);
                float size=2.8f+.38f*(i%3);
                var c=head+n*(size*.48f)+Vector3.up*(1.11f-(i%3)*.21f);
                var t=head+n*size-Vector3.up*(i%3*.61f);
                var l=c-v*.59f;var r=c+v*.59f;
                Tri(head,l,c,i%2==0?0x446741:0x678151,38);Tri(head,c,r,0x567043,38);
                Tri(c,l,t,0x547447,38);Tri(c,t,r,0x738e54,38);
            }
        }

        // The two slip roads and the level frontage share the same section.
        static readonly Vector3[] Route={
            V(-187.2f,.08f,-494.9f),V(-227.6f,3.22f,-417.3f),V(-281.9f,7.42f,-311.1f),
            V(-286.4f,8.13f,-291.1f),V(-285.3f,8.82f,-270.4f),V(-280.25f,9.26f,-251.6f),
            V(-271,9.89f,-233.8f),V(-261.1f,10.24f,-220.7f),V(-249.9f,10.54f,-210.6f),
            V(-233.3f,10.94f,-200.6f),V(-214.6f,11.17f,-193.7f),V(-197.4f,11.26f,-191.9f),
            V(-178.9f,11.32f,-190.7f),V(178.5f,11.32f,-190.7f),V(197.8f,11.24f,-191.9f),
            V(212.9f,11.14f,-193.9f),V(236.8f,10.85f,-200.9f),V(255.7f,10.48f,-213.9f),
            V(267.8f,10.03f,-226.3f),V(277.1f,9.66f,-238.8f),V(285.6f,9.21f,-257.1f),
            V(289.5f,8.65f,-276.7f),V(287.4f,7.95f,-301.5f),V(276,7.13f,-331.7f),
            V(199.6f,2.69f,-467.3f),V(161.7f,.08f,-541.7f)};
        static Vector3 RoadHalf(int i) {
            var a=Normal(Route[Math.Max(1,i)]-Route[Math.Max(1,i)-1]);
            var b=Normal(Route[Math.Min(Route.Length-1,i+1)]-Route[Math.Min(Route.Length-2,i)]);
            float w=9.32f-3.7f*S(Math.Abs(Route[i].x),181,284);
            return (a+b)*(w/(1+Vector3.Dot(a,b)));
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            for(int i=1;i<Route.Length;i++) {
                var a=Route[i-1];var b=Route[i];var n=RoadHalf(i-1);var o=RoadHalf(i);
                deck.Quad(Rotate(a-n,Spin),Rotate(b-o,Spin),Rotate(b+o,Spin),Rotate(a+n,Spin));
            }
            return deck.Graded(origin);
        }
        void Viaduct() {
            for(int i=0;i<Route.Length-1;i++) {
                var a=Route[i];var b=Route[i+1];var n=RoadHalf(i);var o=RoadHalf(i+1);
                Top(a-n,b-o,b+o,a+n,0x697176,43);
                Wall(Up(a-n,-1.32f),Up(b-o,-1.32f),Up(b+o,-1.32f),Up(a+n,-1.32f),-Vector3.up,Stone,43);
                int count=Math.Max(1,(int)Math.Round((b-a).magnitude/26.0f));
                for(int s=-1;s<=1;s+=2) {
                    var p=a+n*s;var q=b+o*s;
                    var normal=(n+o)*s;
                    Rim(p,q,normal,1.35f,Cream);
                    if(i!=12||s<0) {
                        Tube(Up(p,.27f),Up(q,.27f),.364f,Stone);
                        if(near)Tube(Up(p,.82f),Up(q,.82f),.117f,Alloy);
                    }
                    if(!near)continue;
                    Ribbon(Up(a+n*(s*.92f),.038f),Up(b+o*(s*.92f),.038f),.14f,Cream);
                    int stripes=Math.Max(2,(int)Math.Round((b-a).magnitude/8.7f));
                    for(int j=0;j<stripes;j++) {
                        var l=a+n*(s*.316f);var r=b+o*(s*.316f);
                        Ribbon(Up(Between(l,r,(j+.1f)/stripes),.037f),Up(Between(l,r,(j+.5f)/stripes),.037f),.161f,Cream);
                    }
                }
                for(int j=0;j<count;j++) {
                    float t=(j+.5f)/count;var p=Between(a,b,t);
                    if(p.y<1.74f)continue;
                    int sections=i==12?2:1;
                    for(int h=0;h<sections;h++) {
                        var f=sections==2?p+P(0,h==0?-8.53f:8.52f):p;
                        var head=Up(f,-1.21f);
                        var leg=sections==2?(b-a).normalized*10.14f:Between(n,o,t)*.76f;
                        var basePoint=Y(f,-.81f);var joint=Y(f,.11f*p.y);
                        Tube(basePoint,joint,1.04f,Concrete,6);
                        for(int s=-1;s<2;s+=2)Tube(joint,head+leg*s,.814f,Concrete,5);
                    }
                }
            }
            Box(285,11,9.97f,11.53f,0xbcb7a9,34,0,-175.96f);
            for(int j=-3;j<=3;j++) {
                float x=j*36.41f;
                Box(18,4.48f,11.48f,16.18f,0x384f53,18,x,-172.13f);
                Box(19.63f,6.91f,16.03f,16.57f,0xbabdbc,41,x,-173.4f);
                if(!near)continue;
                for(int k=-4;k<=4;k++) {
                    var p=P(x+k*2.13f,-174.48f);Tube(Y(p,11.49f),Y(p,16.16f),.097f,Silver);
                    var q=P(x+2.11f*k,-180.74f);Tube(Y(q,11.49f),Y(q,12.57f),.101f,0x777771,6);
                }
                for(int k=-1;k<=1;k++) {
                    var p=V(x+k*5.46f,15.73f,-174.76f);
                    Ribbon(p-P(2.36f,0),p+P(2.36f,0),.7f,Cream);
                    Band(p-P(2.34f,0),p+P(2.34f,0),P(0,-1),14.79f,15.69f,0x693447,42,.153f);
                }
            }
            if(!near)return;
            for(int j=-9;j<=9;j++) {
                float x=(j+.33f)*18.2f;
                var p=V(x,11.54f,-199.68f);var q=Up(p,6.86f);
                Tube(p,q,.112f,Graphite,5);Tube(q,q+P(0,1.67f),.085f,Graphite);
                Box(.49f,1.29f,q.y-.12f,q.y+.12f,0xffebc0,5,x,p.z+1.6f);
            }
        }

        void Forecourt() {
            Viaduct();
            for(int s=-1;s<2;s+=2) {
                Garage(s);
                var a=P(1.6f+s*38.9f,-201.43f);var b=P(1.6f+s*45.2f,-329.5f);
                Passage(a,b,7.91f,5.49f,10.86f);
                for(int j=0;j<6;j++) {
                    var u=Between(a,b,(j+.5f)/6);
                    Tube(Y(u,-.66f),Y(u,5.62f),.87f,Stone,7);
                    if(near)for(int t=-1;t<2;t+=2)Tube(Y(u,2.53f),Y(u+P(t*3.1f,0),5.56f),.31f,Cream);
                }
                Passage(P(1.6f+45.1f*s,-319.6f),P(1.6f+65.3f*s,-316.98f),7.74f,5.19f,10.89f);
                Passage(P(1.6f+40.6f*s,-245.8f),P(1.6f+31.62f*s,-245.13f),7.14f,5.49f,10.8f);
            }
            // The transport centre roof bows between two raised outer brows.
            for(int j=0;j<18;j++) {
                float a=j/9f-1,b=(j+1)/9f-1;
                var u=V(1.6f+36.7f*a,10.96f+4.14f*Sq(a),-220.8f-3.42f*Sq(a));
                var v=V(1.6f+36.7f*b,10.96f+4.14f*Sq(b),-220.8f-3.42f*Sq(b));
                var p=u+V(0,.36f,-46.82f);var q=v+V(0,.36f,-46.82f);
                Top(u,v,q,p,j==8||j==9?Teal:Alloy,j==8||j==9?18:40);
                Windbreak(p,q,P(0,-1),9.65f);
                Rim(p,q,P(0,-1),.53f,Cream);
                if(near)Tube(u,p,.13f,Cream);
                if(j==0||j==17)Windbreak(j==0?u:v,j==0?p:q,P(j==0?-1:1,0),9.64f);
            }
            // Planted terraces and shallow pools run from the hub to the plaza.
            Box(67.2f,70,-.5f,.625f,0xd2c5ab,34,1.43f,-299.1f);
            for(int j=0;j<4;j++)for(int s=-1;s<2;s+=2) {
                float x=1.5f+17.72f*s,z=-273.69f-15.68f*j;
                Box(25.65f,8.96f,.608f,.94f,0xb8aa8f,34,x,z);
                if(j==1||j==3)Box(23.94f,7.73f,.94f,.982f,0x51858a,18,x,z);
                else Box(23.94f,7.73f,.94f,1.26f,0x627248,38,x,z);
                if(!near)continue;
                for(int i=-1;i<2;i++) {
                    float f=x+8.31f*i;
                    Drum(12,2.29f,2.05f,.9f,1.63f,Cream,34,f,z);
                    Drum(12,1.91f,1.86f,1.62f,1.86f,0x6b794b,38,f,z);
                    if(j%2==0)DatePalm(f,z,1.77f,6.21f+.5f*(i+j));
                    else Ball(f,2.46f,z,1.58f,1.51f,0x69814f,38,7);
                }
            }
            Mosque();
            if(near) {
                // Plinths are part of the two raised public gardens. The
                // wider roadside rows are reserved for the host ground layer.
                for(int i=0;i<5;i++)for(int s=-1;s<=1;s+=2) {
                    float x=1.5f+30.67f*s,z=-275.9f-12.17f*i;
                    Box(2.83f,6.47f,.59f,1.17f,0xaca18d,34,x,z);
                    Box(2.46f,6.05f,1.14f,1.38f,0x4e6d41,38,x,z);
                    DatePalm(x,z,1.34f,7.53f+.8f*Mathf.Sin(i*7.11f+s));
                }
                for(int j=0;j<28;j++) {
                    var u=V(1.5f,.63f,-374.18f)+Polar(30.49f,0,j*Tau/28);
                    Tube(u,Up(u,.83f),.136f,Stone,5);
                    Tube(Up(u,.83f),Up(u,1.02f),.149f,0xffeac9,5);
                }
            }
        }
        static Vector3 Sail(int side,int row,int col,float u,float v) {
            float x=(col+u)*15.13f,z=(row+v)*16.71f+(row>=4?9.55f:0);
            float high=((row+col)%2==0?1:-1)*(u*2-1)*(v*2-1);
            float height=12.67f+2.38f*high-.97f*(1-Sq(2*u-1))*(1-Sq(2*v-1));
            return V(1.66f+side*(55.72f+x+.1185f*z),height,-259.57f+.127f*x-z);
        }
        void Garage(int side) {
            int div=near?4:1;
            for(int j=0;j<8;j++)for(int k=0;k<8;k++) {
                for(int u=0;u<div;u++)for(int v=0;v<div;v++) {
                    float a=u/(float)div,b=v/(float)div,c=(u+1)/(float)div,d=(v+1)/(float)div;
                    var p=Sail(side,j,k,a,b);var q=Sail(side,j,k,c,b);
                    var r=Sail(side,j,k,c,d);var t=Sail(side,j,k,a,d);
                    int tone=(j+k)%3==0?0xf4f0e4:0xe6e4da;
                    Tri(p,q,r,tone,42);Tri(p,r,t,tone,42);
                    if(!near)continue;
                    Wall(Up(p,-.126f),Up(q,-.126f),Up(r,-.126f),Up(t,-.126f),-Vector3.up,0xc4bdac);
                    if(u==0)Tube(p,t,.093f,Alloy,3);
                    if(v==0)Tube(p,q,.089f,Silver,3);
                }
                if(!near)continue;
                for(int u=0;u<=(k==7?1:0);u++)for(int v=0;v<=(j==3||j==7?1:0);v++) {
                    var p=Sail(side,j,k,u,v);var upper=Up(p,p.y>12?.74f:.44f);
                    Tube(Y(p,8.34f),upper,.149f,Silver,5);
                    Tube(Y(p,8.33f),Y(p,9.15f),.26f,Stone);
                }
            }
            for(int t=0;t<2;t++) {
                var a=Sail(side,3,0,0,1);var b=Sail(side,3,7,1,1);
                var z=P(0,-1.54f-t*6.51f);
                Ribbon(Y(a+z,8.57f),Y(b+z,8.57f),.19f,Cream);
            }
        }
        static Vector3 Dome(int k,int j,int n,int rings) {
            float t=j/(float)rings,a=Tau*(k+.5f*(j%2))/n;
            return V(1.49f,2.27f,-374.18f)+Polar(23.5f*Mathf.Cos(t*Tau*.25f),13*Mathf.Sin(t*Tau*.25f),a);
        }
        void Mosque() {
            int n=near?48:24,levels=near?10:5;
            Drum(n,26.56f,26.56f,.63f,1.04f,0xb7a88e,34,1.49f,-374.18f);
            for(int j=0;j<levels;j++)for(int k=0;k<n;k++) {
                int rgb=(j+3*k)%4==0?0x4f708e:(j+k)%3==0?0x274565:0x365371;
                var a=Dome(k,j,n,levels);var b=Dome(k+1,j,n,levels);
                var c=Dome(k,j+1,n,levels);var d=Dome(k+1,j+1,n,levels);
                if(j==levels-1)Tri(a,b,V(1.49f,15.27f,-374.18f),rgb,18);
                else if(j%2==0){Tri(a,b,c,rgb,18);Tri(b,c,d,0x3b597a,18);}
                else {Tri(a,b,d,rgb,18);Tri(a,c,d,0x425f80,18);}
                if(!near)continue;
                Tube(a,b,.064f,0x768699,3);Tube(a,c,.053f,0x83909c,3);
                if(j!=levels-1)Tube(j%2==0?b:a,j%2==0?c:d,.057f,0x738497,3);
            }
            const float x=-33.8f,z=-407.2f;
            Drum(24,14.37f,14.1f,.64f,3.83f,0xc1ad91,34,x,z);
            Drum(24,13.42f,13.31f,3.82f,3.96f,0x698386,18,x,z);
            float[] h={3.9f,5.57f,9.87f,13.82f,17.93f,21.18f,24.76f,24.88f,29.01f,29.14f,33.02f,33.12f,35.77f};
            float[] r={3.16f,2.57f,1.97f,1.66f,1.54f,1.67f,2.14f,1.55f,2.05f,1.49f,1.84f,1.29f,.17f};
            for(int i=0;i<h.Length-1;i++) {
                Drum(near?24:12,r[i],r[i+1],h[i],h[i+1],i==11?0xbca984:0xedebe2,i==11?39:35,x,z);
                if(near&&(i==5||i==7||i==9||i==11))for(int j=0;j<24;j++) {
                    var a=V(x,0,z)+Polar(r[i],h[i],j*Tau/24);
                    var b=V(x,0,z)+Polar(r[i+1],h[i+1],(j+.5f)*Tau/24);
                    Tube(a,b,.056f,0xc7c2b8,3);
                }
            }
            Tube(V(x,35.7f,z),V(x,36.95f,z),.087f,0xb29856,5);
            for(int j=0;j<9;j++) {
                float a=Tau*(.21f+j*.0833f),b=a+Tau*.0833f;
                Tube(V(x+.38f*Mathf.Cos(a),37.16f+.38f*Mathf.Sin(a),z),V(x+.38f*Mathf.Cos(b),37.16f+.38f*Mathf.Sin(b),z),.071f,0xbaa26e);
            }
        }

        // A broken crown of white shells rises over the state pavilion. The
        // lower comb of pointed ribs follows the teeth in the surveyed plan.
        static Vector3 Petal(float a,float t,float u) {
            float radius=1-t*.787f;
            float bulge=.96f-3.71f*Sq(u-.5f);
            float edge=1+.078f*Mathf.Sin(3*a+.13f)-.061f*Mathf.Cos(2*a);
            float x=440.2f+42.6f*Mathf.Cos(a)*radius*edge-2.25f*t;
            float z=-917.7f+40.73f*Mathf.Sin(a)*radius*edge-3.91f*t;
            float y=5.98f+11.17f*Mathf.Sin(t*Tau*.25f)+2.93f*t*t+bulge*.93f;
            return V(x,y,z);
        }
        void Emiri() {
            const int lobes=26;
            int rows=near?9:4,div=near?4:2;
            for(int i=0;i<lobes;i++) {
                float step=Tau/lobes,baseA=(i+.048f)*step;
                for(int j=0;j<rows;j++) {
                    float t=j/(float)rows,u=(j+1)/(float)rows;
                    for(int k=0;k<div;k++) {
                        float v=k/(float)div,w=(k+1)/(float)div;
                        float h=baseA+.882f*step*v,l=baseA+.882f*step*w;
                        var a=Petal(h,t,v);var b=Petal(l,t,w);var c=Petal(l,u,w);var d=Petal(h,u,v);
                        Top(a,b,c,d,(i+j/3)%4==0?0xdedfd9:0xf0eee5,42);
                        if(near&&j%2==0)Tube(a,b,.059f,Alloy,3);
                        if(j==0)Windbreak(a,b,Polar(1,0,h),4.64f);
                        if(k>0)continue;
                        var e=Petal(baseA-.118f*step,t,1);var f=Petal(baseA-.118f*step,u,1);
                        Top(e,a,d,f,0x42717e,18);
                        if(near){Tube(a,d,.124f,Cream);Tube(e,f,.117f,Alloy);}
                    }
                }
                var p=Petal(baseA,1,0);var q=Petal(baseA+step,1,0);
                var tip=V(437.95f,22.73f,-921.61f);
                Tri(p,q,tip,i%2==0?0x68828b:0x54717a,18);
                if(near)Tube(p,tip,.187f,Cream);
            }
            var folds=new[]{
                P(366.1f,-879.6f),P(381.1f,-869.7f),P(385.2f,-863.1f),P(390.6f,-857.4f),
                P(394.5f,-851.3f),P(399.8f,-846.5f),P(406.1f,-841.4f),P(411.7f,-836.6f),
                P(417.1f,-830),P(449.8f,-821.1f),P(450.8f,-854.6f),P(436.9f,-859),
                P(465.6f,-978),P(459.2f,-979.2f),P(453.8f,-979),P(438.2f,-978.1f),P(433.2f,-983.6f),
                P(426.7f,-981),P(404.4f,-966.8f),P(399.6f,-961.6f),P(375.8f,-960.4f),P(362.3f,-933.9f),
                P(361.9f,-925.3f),P(359.8f,-917.4f),P(363.7f,-887)
            };
            for(int i=0;i<folds.Length;i++) {
                var p=folds[i];var q=i<12?P(417.9f,-885.2f):P(420.3f,-920.1f);
                var n=(q-p).normalized;var v=Normal(n);
                float w=i==0||i==8||i==9?6.65f:3.15f;
                float length=Math.Min((p-q).magnitude,i<12?37.3f:33.5f);
                int segments=near?8:4;
                for(int s=-1;s<=1;s+=2) {
                    var e=p+v*(w*s);
                    var toe=Y(p-n*1.18f,-.29f);
                    var foot=Y(e-n*.45f,-.29f);
                    Wall(toe,foot,Y(e,2.75f),Y(p,4.69f),-n,0xe5e4de,35);
                    if(near&&s==1)Tube(toe,Y(p,4.69f),.093f,Cream,3);
                }
                for(int j=0;j<segments;j++) {
                    float t=j/(float)segments,u=(j+1)/(float)segments;
                    var a=p+n*(t*length);var b=p+n*(u*length);
                    float h=4.69f+9.28f*Mathf.Sqrt(1-Sq(1-t))-.84f*t;
                    float k=4.69f+9.28f*Mathf.Sqrt(1-Sq(1-u))-.84f*u;
                    var l=Y(a,h);var r=Y(b,k);
                    for(int s=-1;s<2;s+=2) {
                        var f=Up(l+v*(s*w*(1-.43f*t)),-1.94f);
                        var g=Up(r+v*(s*w*(1-.43f*u)),-1.94f);
                        Top(l,r,g,f,s==1?Cream:0xecece2,42);
                        Rim(f,g,v*s,.48f,0xc6c4ba);
                        Windbreak(f,g,v*s,j==0?.11f:4.6f);
                        if(near&&s>0)Tube(l,r,.105f,Cream);
                    }
                }
            }
            EmiriWing(P(375.5f,-901.3f),P(430,-910),19.23f);
            EmiriWing(P(439.5f,-893.4f),P(476.6f,-868.2f),10.07f);
            EmiriWing(P(420.7f,-884.3f),P(435.5f,-836.6f),12.53f);
        }
        void EmiriWing(Vector3 a,Vector3 b,float w) {
            var ax=(b-a).normalized;var n=Normal(ax);
            int count=near?16:8;
            for(int j=0;j<count;j++) {
                float t=j/(float)count,u=(j+1)/(float)count;
                float lo=7.36f+5.32f*Mathf.Sin(t*Tau*.5f),hi=7.36f+5.32f*Mathf.Sin(u*Tau*.5f);
                var v=Y(a+n*(w*(2*t-1)),lo);var p=Y(b+n*(w*(2*t-1)),lo);
                var q=Y(a+n*(w*(2*u-1)),hi);var r=Y(b+n*(w*(2*u-1)),hi);
                Top(v,q,r,p,j==count/2?0x56777d:Cream,j==count/2?18:41);
                Windbreak(v,q,-ax,4.71f);Windbreak(p,r,ax,4.71f);
                if(j==0||j==count-1)Windbreak(j==0?v:q,j==0?p:r,j==0?-n:n,4.71f);
            }
        }

        // The shaft splays into three stone cheeks. Each aluminium inset is a
        // slender lens that vanishes at the plinth and below the watch room.
        static readonly Vector3 Control=P(153.4f,1557.7f);
        static Vector3 Shaft(float t,float angle,int j) {
            var n=Polar(1,0,angle);var lateral=Normal(n);
            float wing=.23f+3.14f*Mathf.Sin(t*Tau*.5f);
            float radius=6.54f-.47f*t;
            if(j==-1||j==1)return Y(Control,.02f+68.63f*t)+n*radius+lateral*(wing*j);
            return Y(Control,.02f+68.63f*t)+n*(radius*.544f)+lateral*(radius*.9422351f*(j<0?-1:1));
        }
        void Tower() {
            float az=-2.092f;
            int cuts=near?37:10;
            Drum(near?30:15,8.27f,7.75f,-.8f,.13f,0xb4ab99,43,Control.x,Control.z);
            for(int s=0;s<3;s++) {
                float a=az+s*Tau/3;var n=Polar(1,0,a);
                for(int i=0;i<cuts;i++) {
                    float p=i/(float)cuts,q=(i+1)/(float)cuts;
                    var l=Shaft(p,a,-1);var right=Shaft(p,a,1);var u=Shaft(q,a,-1);var v=Shaft(q,a,1);
                    Wall(l,right,v,u,n,0xb4cad0,18);
                    for(int k=-1;k<=1;k+=2) {
                        var f=Shaft(p,a,k);var hi=Shaft(q,a,k);
                        Wall(f,Shaft(p,a,2*k),Shaft(q,a,2*k),hi,n,0xc2b7a5,34);
                        if(near)Tube(f+n*.052f,hi+n*.052f,.117f,Silver,4);
                    }
                    if(!near)continue;
                    Strap(l+n*.082f,right+n*.082f,n,.082f,0x7c9396);
                    Strap(Between(l,right,.5f)+n*.061f,Between(u,v,.5f)+n*.061f,n,.071f,0x7a8d88);
                }
            }
            float[] h={68.56f,69.06f,70.23f,71.77f,72.14f,73.36f,74.31f,79.34f,79.72f,80.2f};
            float[] r={6.72f,6.92f,7.29f,8.33f,8.49f,7.47f,7.67f,9.13f,9.22f,8.74f};
            int[] palette={Stone,0xbdb6a9,0xc4bbae,Cream,0x3f4746,0x374043,0x284955,Charcoal,Silver};
            for(int i=0;i<h.Length-1;i++)Drum(near?24:12,r[i],r[i+1],h[i],h[i+1],palette[i],i==6?18:i<3?34:41,Control.x,Control.z);
            if(near)for(int i=0;i<24;i++) {
                var u=Control+Polar(7.69f,74.3f,i*Tau/24);var v=Control+Polar(9.18f,79.38f,i*Tau/24);
                Tube(u,v,.112f,Graphite);
                var l=Control+Polar(8.42f,72.1f,i*Tau/24);var t=Control+Polar(8.42f,73.24f,i*Tau/24);
                Tube(l,t,.061f,Alloy,3);Tube(t,Control+Polar(8.42f,73.24f,(i+1)*Tau/24),.073f,Silver,3);
            }
            for(int i=-1;i<=1;i++) {
                var v=Control+P(i*5.12f,0);
                float y=i==0?85:83.18f;
                Tube(Y(v,80.17f),Y(v,y),.116f,Silver,6);
                if(near)Drum(6,.148f,.14f,y-.24f,y,0xee7856,5,v.x,v.z);
            }
            var n1=P(-.505f,-.863119f);var axis=Normal(n1);
            var o=P(164.23f,1578.76f);
            Drum(12,18.9f,18.9f,13.51f,18.29f,0x465b66,18,o.x,o.z,.93f);
            Drum(12,19.14f,18.93f,18.24f,19.93f,Cream,34,o.x,o.z,.93f);
            if(!near)return;
            for(int i=-10;i<=10;i++) {
                var p=o+axis*(i*5.19f)+n1*(Math.Abs(i)<4?14.94f:10.45f);
                var t=p+axis*5.14f;
                for(int j=0;j<3;j++)Band(p,t,n1,3.55f+j*4.04f,5.13f+j*4.04f,Cream,34,.42f);
                Tube(Y(p,-.51f),Y(p,13.7f),.36f,Cream,5);
            }
            for(int s=-1;s<=1;s+=2) {
                var p=o+axis*(34.8f*s);
                Equipment(p.x,p.z,13.64f);
            }
        }

        void Boarding() {
            // Stand lines determine the direction of parked passenger bridges. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                int mask=(int)Gates[k+4];
                bool arm=(mask&2)!=0,branch=(mask&4)!=0;
                int guard=0xc8cbcb,panels=0x496469;
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var axis=(b-a).normalized;var side=Normal(axis);
                var width=side*(arm?1.57f:2.03f);
                bool high=(mask&16)!=0;
                if(!arm&&!high) {
                    var body=a-axis*2.22f;
                    Drum(6,1.66f,1.57f,-.22f,5.27f,0xb2b2a7,43,body.x,body.z);
                    if(near) {
                        var m=Y(body+side*3.26f,12.82f);
                        Tube(Y(body,4.7f),m,.23f,Silver);
                        Tube(Y(body,4.7f),m-side*6.52f,.23f,Silver);
                    }
                }
                if(high&&!arm) {
                    var v0=a-axis*2;
                    Drum(8,3.38f,3.38f,4.31f,15.38f,0x899598,41,v0.x,v0.z);
                    Drum(8,3.4f,3.4f,11.16f,14.58f,0x57727d,18,v0.x,v0.z);
                    Drum(6,1.42f,1.42f,-.4f,4.43f,Stone,43,v0.x,v0.z);
                }
                float lift=high?5.35f:0;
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
                    if(branch)Tube(Y(b,high?9.28f:-.25f),Y(b,lo+.18f),.71f,Stone);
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
                        Wall(Up(p,-.52f),Up(r,-.52f),Y(r,lo+.54f),Y(p,lo+.54f),n,0x779294,16);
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
                        Tube(Y(b,high?9.28f:-.3f),Y(b,lo+.63f),.81f,Stone,5);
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
            148.860f,53.260f,127.945f,173.470f,-125.700f,173.500f,-139.525f,85.065f,-146.045f,50.930f,
            -150.070f,21.935f,-127.170f,21.770f,-126.920f,-146.285f,-126.090f,-174.215f,-59.350f,-175.535f,
            66.975f,-175.840f,125.510f,-173.960f,128.060f,-15.015f,128.090f,23.890f,151.880f,23.260f,
            -446.200f,51.115f,-446.260f,51.210f,-455.695f,51.320f,-455.150f,50.300f,-459.015f,50.345f,
            -458.900f,43.400f,-460.470f,43.405f,-460.445f,35.795f,-460.350f,35.790f,-460.230f,3.940f,
            -460.330f,3.890f,-460.300f,-4.235f,-460.000f,-8.870f,-455.400f,-9.755f,-455.390f,-10.090f,
            -447.970f,-10.145f,-447.970f,-10.050f,-413.040f,-10.315f,-413.040f,-10.410f,-405.340f,-10.470f,
            -405.335f,-10.180f,-343.200f,-10.080f,-343.200f,-10.175f,-335.370f,-10.160f,-335.220f,-10.155f,
            -335.215f,-10.060f,-252.590f,-6.460f,-251.070f,-21.950f,-208.080f,-21.470f,-126.765f,-22.190f,
            -127.185f,21.745f,-150.080f,21.910f,-146.160f,50.025f,-164.260f,50.785f,-164.260f,50.685f,
            -234.445f,53.610f,-234.450f,53.725f,-242.855f,54.075f,-244.975f,54.065f,-244.975f,53.970f,
            -325.695f,53.480f,-325.695f,53.655f,-334.405f,53.610f,-334.405f,53.540f,-401.470f,50.030f,
            -401.455f,50.680f,-411.435f,50.800f,-411.440f,50.700f,-460.540f,73.060f,-465.320f,69.485f,
            -455.695f,51.320f,-446.260f,51.210f,-401.125f,69.620f,-411.115f,69.980f,-411.435f,50.800f,
            -401.455f,50.680f,-325.780f,83.270f,-334.360f,82.840f,-334.405f,53.610f,-325.695f,53.655f,
            -235.975f,84.090f,-244.685f,83.605f,-244.975f,54.065f,-242.855f,54.075f,-234.450f,53.725f,
            -156.250f,70.315f,-164.140f,70.260f,-164.260f,50.785f,-146.160f,50.025f,-146.020f,51.000f,
            -155.790f,51.375f,-342.410f,-29.800f,-335.445f,-29.910f,-335.220f,-10.155f,-343.200f,-10.175f,
            -412.360f,-29.240f,-405.710f,-29.325f,-405.340f,-10.470f,-413.040f,-10.410f,-454.980f,-29.330f,
            -448.050f,-29.530f,-447.970f,-10.145f,-455.390f,-10.090f,-483.810f,-9.635f,-480.370f,-15.550f,
            -460.300f,-4.235f,-460.330f,3.885f,-487.535f,43.500f,-487.365f,36.965f,-460.445f,35.795f,
            -460.470f,43.405f,253.685f,49.985f,253.665f,52.135f,244.850f,52.235f,244.850f,52.140f,
            148.920f,53.250f,151.845f,23.290f,128.060f,23.920f,128.025f,-14.985f,242.025f,-14.310f,
            248.900f,-13.845f,249.100f,-6.380f,286.465f,-13.475f,294.135f,-13.500f,294.135f,-13.410f,
            356.250f,-13.620f,356.255f,-13.715f,364.055f,-13.745f,364.050f,-12.990f,414.060f,-12.750f,
            414.060f,-12.840f,421.635f,-12.805f,421.635f,-12.670f,457.435f,-12.640f,457.515f,-12.735f,
            467.325f,-12.725f,468.280f,-12.480f,467.965f,2.560f,467.870f,2.560f,467.180f,34.320f,
            467.275f,34.365f,467.120f,41.380f,466.970f,41.300f,466.860f,49.320f,464.540f,49.720f,
            464.550f,51.005f,456.710f,50.705f,456.705f,50.610f,423.205f,49.330f,423.180f,49.970f,
            414.810f,50.000f,414.810f,49.905f,344.620f,50.135f,344.555f,50.610f,334.720f,50.550f,
            334.720f,50.455f,253.415f,79.845f,244.670f,79.270f,244.850f,52.235f,253.665f,52.135f,
            344.460f,79.735f,334.660f,80.020f,334.720f,50.550f,344.555f,50.610f,344.145f,53.775f,
            422.555f,67.270f,414.405f,67.640f,414.810f,50.000f,423.180f,49.970f,464.730f,68.935f,
            457.620f,69.210f,456.710f,50.705f,464.550f,51.005f,493.075f,47.500f,489.820f,53.875f,
            467.120f,41.380f,467.275f,34.365f,496.670f,-5.155f,496.595f,2.425f,467.965f,2.560f,
            468.130f,-4.960f,475.300f,-30.400f,465.995f,-13.070f,467.325f,-12.725f,457.515f,-12.735f,
            459.420f,-14.950f,471.575f,-34.290f,414.715f,-33.605f,421.570f,-33.450f,421.635f,-12.805f,
            414.060f,-12.840f,357.340f,-32.600f,364.155f,-32.005f,364.055f,-13.745f,356.255f,-13.715f,
            286.720f,-33.170f,294.500f,-33.390f,294.135f,-13.500f,286.465f,-13.475f,-168.130f,815.385f,
            -168.190f,815.315f,-158.640f,805.035f,-158.290f,805.280f,-104.485f,750.955f,-104.890f,750.565f,
            -94.745f,740.480f,-94.665f,740.535f,-38.155f,684.365f,-35.895f,648.745f,-35.990f,648.740f,
            -35.135f,635.240f,-34.980f,635.220f,-31.600f,559.265f,-31.695f,559.260f,-31.120f,546.330f,
            -31.120f,543.310f,-31.025f,543.295f,-31.030f,482.500f,-31.125f,482.500f,-31.130f,468.355f,
            -30.820f,468.290f,-31.130f,406.215f,-31.225f,406.220f,-31.290f,393.235f,-31.195f,393.200f,
            -32.595f,331.885f,-32.690f,331.885f,-32.820f,326.295f,-33.315f,318.030f,-33.220f,318.015f,
            -36.870f,257.280f,-36.960f,257.280f,-37.835f,242.755f,-37.660f,242.725f,-43.960f,173.790f,
            53.620f,173.850f,52.640f,183.730f,52.735f,183.730f,51.300f,198.205f,51.150f,198.235f,
            45.435f,258.210f,45.530f,258.210f,45.290f,260.750f,44.800f,272.180f,44.705f,272.195f,
            42.060f,334.170f,42.155f,334.170f,41.555f,348.205f,41.365f,348.245f,40.500f,408.745f,
            40.595f,408.750f,40.460f,418.220f,40.515f,422.990f,40.420f,423.010f,41.135f,484.490f,
            41.230f,484.490f,41.395f,498.780f,41.090f,498.845f,43.140f,558.820f,43.235f,558.820f,
            43.750f,572.395f,43.650f,572.410f,49.820f,649.050f,49.950f,649.055f,50.600f,657.120f,
            50.855f,661.270f,50.760f,661.290f,51.840f,678.965f,128.945f,756.150f,129.025f,756.070f,
            137.470f,764.520f,137.415f,764.600f,181.320f,808.585f,181.400f,808.500f,187.895f,815.000f,
            190.380f,817.495f,190.325f,817.570f,227.550f,854.870f,171.355f,911.020f,75.525f,815.175f,
            76.785f,830.620f,72.085f,831.005f,72.410f,833.675f,44.255f,833.370f,44.515f,849.005f,
            80.985f,849.090f,251.175f,1022.260f,211.825f,1022.255f,211.825f,1022.370f,201.055f,1022.375f,
            201.055f,1022.280f,127.075f,1022.200f,127.075f,1022.295f,117.565f,1022.285f,117.565f,1022.150f,
            41.875f,1022.115f,41.875f,1022.270f,31.550f,1022.270f,31.550f,1022.175f,-44.045f,1022.105f,
            -44.045f,1022.200f,-53.870f,1022.190f,-53.870f,1022.070f,-129.020f,1022.035f,-129.020f,1022.130f,
            -139.160f,1022.125f,-139.160f,1022.020f,-233.830f,1021.970f,-177.615f,965.600f,-59.850f,848.980f,
            -23.950f,848.970f,-23.875f,833.095f,-50.525f,833.040f,-50.400f,830.945f,-53.890f,830.840f,
            -53.440f,815.350f,-157.740f,917.495f,-212.270f,862.910f,-129.020f,1046.400f,-139.160f,1046.385f,
            -139.160f,1022.125f,-129.020f,1022.130f,-44.125f,1045.205f,-53.950f,1045.170f,-53.870f,1022.190f,
            -44.045f,1022.200f,41.800f,1045.215f,31.530f,1045.145f,31.550f,1022.270f,41.875f,1022.270f,
            127.070f,1045.490f,117.560f,1045.435f,117.565f,1022.285f,127.075f,1022.295f,211.880f,1045.950f,
            200.980f,1045.915f,201.055f,1022.375f,211.825f,1022.370f,209.050f,779.740f,214.080f,784.725f,
            190.380f,817.495f,181.400f,808.500f,155.360f,726.435f,161.240f,732.480f,137.470f,764.520f,
            129.025f,756.070f,135.615f,749.155f,86.015f,650.330f,85.880f,655.340f,50.855f,661.270f,
            50.600f,657.120f,49.950f,649.055f,81.450f,558.920f,81.480f,565.700f,43.750f,572.395f,
            43.235f,558.820f,77.605f,485.115f,77.915f,491.240f,41.395f,498.780f,41.230f,484.490f,
            77.380f,409.850f,77.620f,416.330f,40.515f,422.990f,40.460f,418.220f,40.595f,408.750f,
            78.420f,333.975f,78.490f,340.305f,41.555f,348.205f,42.155f,334.170f,82.950f,259.280f,
            83.075f,266.020f,44.800f,272.180f,45.290f,260.750f,45.530f,258.210f,87.365f,184.300f,
            86.955f,191.045f,51.300f,198.205f,52.735f,183.730f,-75.345f,257.030f,-75.210f,249.865f,
            -37.835f,242.755f,-36.960f,257.280f,-71.610f,332.715f,-71.960f,324.880f,-33.315f,318.030f,
            -32.820f,326.295f,-32.690f,331.885f,-70.050f,407.545f,-69.970f,400.510f,-31.290f,393.215f,
            -31.225f,406.220f,-69.770f,483.215f,-69.985f,476.515f,-31.130f,468.355f,-31.125f,482.500f,
            -71.920f,557.925f,-71.750f,550.850f,-31.120f,543.310f,-31.120f,546.330f,-31.695f,559.260f,
            -76.455f,648.150f,-76.490f,640.830f,-35.135f,635.240f,-35.990f,648.740f,-132.850f,723.350f,
            -127.380f,717.380f,-94.745f,740.480f,-104.890f,750.565f,-195.750f,785.870f,-191.730f,781.660f,
            -158.640f,805.035f,-168.190f,815.315f,-176.430f,806.010f,-515.930f,1082.890f,-516.020f,1082.890f,
            -516.015f,1075.760f,-515.890f,1075.760f,-515.845f,1022.395f,-509.190f,1022.415f,-509.190f,1022.510f,
            -480.890f,1022.650f,-480.890f,1022.510f,-474.430f,1022.535f,-474.430f,1022.635f,-372.540f,1022.685f,
            -334.870f,985.310f,-334.990f,985.190f,-330.195f,980.425f,-330.130f,980.490f,-275.265f,925.850f,
            -275.355f,925.760f,-269.960f,920.380f,-269.890f,920.450f,-223.070f,873.680f,-223.140f,873.615f,
            -218.160f,868.640f,-218.050f,868.750f,-212.290f,862.980f,-157.795f,917.470f,-205.890f,965.615f,
            -177.670f,965.570f,-221.520f,1009.530f,-250.550f,1009.465f,-285.695f,1045.070f,-285.660f,1045.170f,
            -290.700f,1050.200f,-290.770f,1050.130f,-339.535f,1098.765f,-349.135f,1098.750f,-349.135f,1098.845f,
            -355.285f,1098.835f,-355.285f,1098.745f,-458.920f,1098.640f,-458.920f,1098.775f,-465.700f,1098.770f,
            -465.700f,1098.675f,-515.950f,1098.640f,-545.110f,1194.895f,-545.175f,1198.480f,-552.780f,1194.320f,
            -555.610f,1191.575f,-546.360f,1191.520f,-516.615f,1165.530f,-555.350f,1165.710f,-555.440f,1159.060f,
            -514.010f,1158.875f,-465.675f,1116.670f,-465.700f,1098.770f,-458.920f,1098.775f,-458.910f,1119.550f,
            -323.620f,1140.435f,-355.370f,1109.235f,-355.285f,1098.835f,-349.135f,1098.845f,-349.155f,1106.730f,
            -319.230f,1136.080f,-255.730f,1075.050f,-260.805f,1080.110f,-290.700f,1050.200f,-285.630f,1045.135f,
            -227.450f,850.220f,-231.990f,854.740f,-218.160f,868.640f,-223.140f,873.615f,-241.870f,854.840f,
            -232.310f,845.380f,-296.055f,905.005f,-290.680f,899.605f,-269.960f,920.380f,-275.355f,925.760f,
            -355.325f,964.765f,-350.675f,959.980f,-330.195f,980.425f,-334.990f,985.190f,-480.840f,994.925f,
            -474.380f,994.910f,-474.430f,1022.535f,-480.890f,1022.510f,-555.950f,990.450f,-509.150f,990.475f,
            -509.190f,1022.415f,-515.845f,1022.395f,-515.825f,996.935f,-555.935f,996.910f,-555.090f,1082.815f,
            -555.050f,1075.680f,-516.015f,1075.760f,-516.020f,1082.890f,352.410f,1092.425f,347.180f,1087.200f,
            347.250f,1087.135f,269.730f,1009.465f,239.330f,1009.740f,195.560f,965.810f,226.235f,965.960f,
            171.330f,910.990f,227.530f,854.840f,241.840f,869.235f,241.950f,869.125f,247.270f,874.445f,
            247.200f,874.515f,319.040f,946.385f,319.105f,946.315f,323.705f,950.915f,323.600f,951.020f,
            396.110f,1023.480f,426.470f,1023.655f,426.470f,1023.500f,432.490f,1023.510f,432.490f,1023.600f,
            495.920f,1023.720f,495.920f,1023.620f,502.605f,1023.630f,502.605f,1023.725f,538.095f,1023.775f,
            538.175f,1033.915f,538.080f,1033.915f,538.110f,1057.290f,538.210f,1057.290f,538.220f,1064.015f,
            538.015f,1064.015f,537.985f,1099.815f,492.675f,1099.730f,492.675f,1099.830f,486.085f,1099.815f,
            486.085f,1099.690f,418.380f,1099.675f,418.380f,1099.770f,411.155f,1099.770f,411.155f,1099.675f,
            359.790f,1099.550f,352.480f,1092.360f,323.035f,1121.245f,317.805f,1116.020f,347.180f,1087.200f,
            352.410f,1092.425f,381.160f,1180.740f,411.045f,1149.740f,411.155f,1099.770f,418.380f,1099.770f,
            418.345f,1151.540f,385.775f,1185.245f,521.360f,1147.150f,486.075f,1112.525f,486.085f,1099.815f,
            492.675f,1099.830f,492.735f,1110.060f,524.320f,1141.110f,573.955f,1142.040f,573.820f,1148.130f,
            573.375f,1057.325f,573.410f,1064.100f,538.220f,1064.015f,538.210f,1057.290f,575.785f,997.710f,
            575.720f,1033.960f,538.175f,1033.915f,538.165f,1027.100f,568.685f,1027.195f,568.655f,997.670f,
            495.915f,996.665f,502.695f,996.630f,502.605f,1023.630f,495.920f,1023.620f,426.485f,996.375f,
            432.540f,996.415f,432.490f,1023.510f,426.470f,1023.500f,335.250f,930.155f,339.850f,934.880f,
            323.705f,950.915f,319.105f,946.315f,252.190f,847.820f,263.040f,858.975f,247.270f,874.445f,
            241.950f,869.125f,252.660f,858.625f,247.020f,852.920f,381.100f,-869.725f,387.105f,-874.085f,
            366.110f,-879.645f,369.850f,-883.740f,363.695f,-886.975f,368.220f,-890.200f,366.375f,-901.745f,
            366.820f,-911.085f,359.840f,-917.440f,367.265f,-919.350f,361.865f,-925.260f,369.235f,-926.500f,
            362.255f,-933.935f,370.260f,-933.600f,379.020f,-952.000f,375.845f,-960.425f,383.650f,-957.640f,
            389.290f,-958.080f,391.480f,-952.920f,398.295f,-951.250f,400.480f,-946.090f,405.520f,-941.870f,
            407.595f,-944.210f,399.630f,-961.595f,406.615f,-960.310f,404.445f,-966.765f,414.855f,-961.795f,
            415.150f,-963.745f,420.875f,-960.770f,421.725f,-962.405f,423.470f,-963.430f,425.640f,-963.120f,
            425.070f,-969.895f,428.120f,-967.675f,426.735f,-981.020f,432.350f,-977.245f,433.225f,-983.635f,
            438.160f,-978.075f,438.570f,-968.220f,442.140f,-967.930f,450.245f,-971.625f,453.850f,-979.005f,
            456.350f,-974.405f,459.160f,-979.200f,461.880f,-974.045f,465.570f,-978.010f,462.960f,-950.220f,
            471.675f,-947.050f,469.820f,-938.540f,482.110f,-929.690f,486.795f,-919.935f,487.800f,-909.665f,
            486.170f,-900.060f,479.625f,-887.400f,492.335f,-875.920f,489.650f,-873.220f,492.235f,-870.810f,
            491.095f,-865.610f,488.245f,-861.980f,485.630f,-859.635f,482.460f,-858.140f,477.390f,-857.070f,
            471.670f,-857.895f,470.270f,-861.105f,467.410f,-860.170f,462.155f,-877.240f,456.570f,-875.855f,
            443.195f,-877.480f,433.900f,-881.820f,428.240f,-889.460f,421.850f,-888.720f,407.170f,-885.290f,
            412.965f,-876.520f,423.130f,-882.335f,428.080f,-877.535f,423.230f,-870.840f,428.940f,-866.565f,
            432.585f,-873.315f,439.870f,-869.670f,436.940f,-859.005f,450.805f,-854.560f,449.840f,-821.080f,
            438.415f,-822.410f,417.140f,-830.010f,418.655f,-840.970f,411.700f,-836.555f,412.665f,-844.600f,
            406.080f,-841.405f,407.755f,-848.765f,399.810f,-846.535f,402.545f,-852.595f,394.545f,-851.315f,
            398.655f,-857.710f,390.595f,-857.380f,393.965f,-862.400f,385.180f,-863.070f,390.240f,-867.910f,
            53.975f,-257.895f,71.725f,-407.220f,122.870f,-401.210f,190.900f,-393.395f,197.630f,-374.205f,
            202.145f,-357.840f,204.900f,-337.085f,207.315f,-323.680f,207.740f,-320.630f,207.930f,-314.150f,
            200.350f,-272.260f,180.160f,-240.360f,-66.475f,-410.240f,-50.560f,-257.655f,-177.090f,-241.175f,
            -193.015f,-272.140f,-198.065f,-272.050f,-198.175f,-273.320f,-198.795f,-277.125f,-199.110f,-280.955f,
            -197.040f,-281.440f,-199.735f,-295.350f,-202.260f,-314.410f,-205.225f,-314.630f,-206.025f,-323.085f,
            -203.640f,-323.970f,-200.865f,-358.090f,-187.680f,-397.200f,-161.820f,-400.095f,-118.380f,-405.730f,
            -87.235f,-408.010f,-37.975f,-386.765f,-35.555f,-391.500f,-42.180f,-393.090f,-45.230f,-395.420f,
            -47.490f,-401.030f,-48.455f,-407.895f,-48.480f,-409.575f,-47.310f,-409.660f,-45.720f,-414.835f,
            -43.320f,-418.940f,-39.575f,-422.115f,-35.210f,-423.630f,-30.765f,-423.625f,-26.830f,-422.115f,
            -23.480f,-419.400f,-20.400f,-413.365f,-7.685f,-417.535f,-2.440f,-418.655f,5.425f,-418.655f,
            15.780f,-415.965f,24.395f,-411.765f,34.750f,-402.855f,40.830f,-394.025f,44.270f,-392.460f,
            46.815f,-390.285f,50.800f,-385.895f,52.200f,-382.850f,52.495f,-379.135f,52.305f,-374.060f,
            56.795f,-372.065f,55.705f,-369.925f,47.840f,-372.705f,44.220f,-366.345f,39.825f,-354.600f,
            31.820f,-342.595f,24.955f,-337.410f,16.275f,-333.600f,6.090f,-330.555f,-4.315f,-330.840f,
            -12.735f,-333.260f,-17.070f,-334.945f,-21.155f,-336.750f,-29.745f,-343.545f,-32.205f,-346.700f,
            -36.025f,-356.215f,-38.895f,-366.460f,-39.430f,-374.655f,0.925f,-397.880f,9.025f,-396.635f,
            16.225f,-392.700f,21.645f,-386.555f,24.405f,-380.005f,25.095f,-372.920f,23.650f,-365.965f,
            20.215f,-359.735f,15.075f,-354.815f,8.710f,-351.640f,1.700f,-350.495f,-6.390f,-351.830f,
            -13.545f,-355.840f,-18.905f,-362.050f,-21.830f,-369.710f,-21.965f,-377.915f,-19.290f,-385.665f,
            -14.135f,-392.045f,-7.115f,-396.285f,1.730f,-221.795f,-33.075f,-224.505f,-32.880f,-263.360f,
            -6.915f,-267.015f,4.700f,-266.715f,35.735f,-265.130f,36.140f,-224.545f,112.650f,1624.895f,
            110.040f,1600.365f,142.605f,1579.130f,143.115f,1573.530f,169.840f,1557.890f,176.220f,1559.840f,
            208.485f,1541.540f,230.985f,1556.635f,519.335f,-1044.550f,521.770f,-1045.155f,524.805f,-1046.450f,
            528.210f,-1048.410f,545.975f,-1061.660f,547.075f,-1056.350f,547.890f,-1049.990f,547.975f,-1042.905f,
            550.160f,-606.395f,549.980f,-437.130f,472.500f,-436.655f,472.450f,-439.955f,467.950f,-439.980f,
            467.995f,-455.570f,462.365f,-455.470f,461.380f,-845.485f,461.875f,-848.325f,463.060f,-850.740f,
            464.640f,-852.555f,466.985f,-854.110f,469.900f,-854.970f,500.655f,-854.515f,501.400f,-942.760f,
            493.630f,-954.030f,473.960f,-962.100f,471.520f,-1044.140f,515.990f,-1044.290f,-248.945f,-33.855f,
            -464.220f,-26.910f,-469.135f,-29.990f,-466.770f,46.945f,-155.860f,48.510f,-153.370f,144.195f,
            -544.605f,140.425f,-542.745f,-119.660f,-244.445f,-121.305f,254.795f,-117.615f,559.145f,-116.455f,
            555.650f,141.290f,168.880f,144.260f,157.865f,55.915f,476.645f,48.675f,477.455f,-31.325f,
            267.015f,-31.685f,266.360f,-37.305f,254.190f,-38.290f,-138.410f,611.280f,-136.735f,599.075f,
            -137.330f,467.400f,-138.415f,181.360f,-57.870f,180.265f,-54.285f,209.495f,-53.240f,240.960f,
            -52.375f,654.245f,-56.910f,667.935f,-63.805f,682.280f,-83.310f,703.415f,-381.200f,1005.390f,
            -505.100f,1004.810f,-504.780f,992.635f,-508.410f,990.130f,-535.825f,989.920f,-534.840f,1223.735f,
            -621.220f,1225.860f,-627.980f,1225.120f,-633.495f,1223.180f,-636.895f,1220.750f,-639.330f,1216.420f,
            -641.230f,1211.405f,-641.780f,1204.590f,-642.760f,935.915f,-641.920f,929.120f,-639.660f,924.395f,
            -635.500f,920.405f,-630.115f,917.625f,-467.625f,916.460f,-451.550f,915.955f,-438.435f,913.815f,
            -421.580f,909.690f,-406.735f,902.515f,-395.445f,894.375f,-385.860f,885.375f,-344.325f,844.655f,
            -299.040f,799.700f,-182.985f,683.035f,-160.390f,660.430f,-151.455f,648.045f,-144.705f,634.335f,
            -140.790f,621.765f,66.795f,667.025f,64.550f,657.465f,62.215f,180.705f,146.850f,181.575f,
            148.650f,604.630f,151.060f,615.735f,153.810f,625.690f,157.480f,635.370f,162.690f,646.460f,
            167.870f,655.930f,175.815f,666.105f,275.665f,766.875f,400.245f,891.305f,408.155f,898.780f,
            416.720f,905.035f,424.425f,909.310f,436.830f,914.515f,451.200f,917.890f,460.445f,919.105f,
            472.445f,920.145f,638.565f,919.205f,645.420f,921.205f,650.425f,925.265f,655.350f,933.135f,
            657.235f,942.820f,657.435f,949.700f,656.660f,1212.105f,654.465f,1217.570f,649.810f,1223.290f,
            643.820f,1226.615f,636.215f,1228.215f,551.055f,1228.250f,550.415f,1008.455f,407.700f,1009.070f,
            402.010f,1008.295f,398.530f,1007.105f,393.475f,1004.430f,390.335f,1002.100f,268.790f,880.505f,
            85.215f,693.305f,74.950f,682.215f,69.870f,674.660f,233.840f,1044.750f,236.400f,1051.105f,
            236.360f,1073.390f,235.585f,1077.170f,234.630f,1081.125f,232.485f,1086.375f,216.330f,1118.865f,
            214.975f,1122.350f,212.215f,1126.565f,207.735f,1129.805f,202.065f,1131.370f,-185.555f,1129.715f,
            -189.335f,1129.510f,-193.215f,1128.185f,-197.055f,1125.815f,-200.120f,1122.780f,-201.860f,1118.170f,
            -202.255f,1056.140f,-202.160f,1052.065f,-201.385f,1048.285f,-198.840f,1044.265f,-195.675f,1040.680f,
            -192.280f,1038.505f,-188.110f,1036.830f,222.365f,1037.900f,226.530f,1038.845f,229.455f,1040.750f,
            -302.620f,1225.275f,-306.330f,1226.195f,-310.330f,1226.410f,-344.700f,1225.505f,-384.875f,1186.005f,
            -258.460f,1060.835f,-242.285f,1077.580f,-246.050f,1081.205f,-228.295f,1099.145f,-212.485f,1099.745f,
            -212.135f,1127.615f,-212.250f,1130.780f,-212.555f,1133.445f,-213.310f,1136.170f,-215.310f,1138.930f,
            -295.825f,1220.515f,-298.895f,1223.175f,248.665f,1081.010f,267.355f,1063.800f,282.780f,1080.895f,
            287.655f,1076.390f,398.215f,1186.495f,357.235f,1226.870f,325.695f,1227.345f,322.670f,1227.290f,
            319.050f,1226.325f,315.495f,1223.490f,231.190f,1141.940f,228.180f,1138.190f,226.445f,1134.730f,
            225.060f,1129.865f,225.565f,1124.235f,226.945f,1119.065f,246.490f,1080.795f,-60.230f,822.000f,
            -157.740f,917.495f,-212.270f,862.910f,-174.270f,822.000f,-50.525f,833.040f,-50.400f,830.945f,
            -53.890f,830.840f,-53.635f,822.000f,76.080f,822.000f,76.785f,830.620f,72.085f,831.005f,
            72.410f,833.675f,44.255f,833.370f,44.515f,849.005f,80.985f,849.090f,251.175f,1022.260f,
            211.825f,1022.255f,211.825f,1022.370f,201.055f,1022.375f,201.055f,1022.280f,127.075f,1022.200f,
            127.075f,1022.295f,117.565f,1022.285f,117.565f,1022.150f,41.875f,1022.115f,41.875f,1022.270f,
            31.550f,1022.270f,31.550f,1022.175f,-44.045f,1022.105f,-44.045f,1022.200f,-53.870f,1022.190f,
            -53.870f,1022.070f,-129.020f,1022.035f,-129.020f,1022.130f,-139.160f,1022.125f,-139.160f,1022.020f,
            -233.830f,1021.970f,-177.615f,965.600f,-59.850f,848.980f,-23.950f,848.970f,-23.875f,833.095f,
            29.490f,849.170f,28.305f,847.485f,27.120f,845.795f,25.665f,844.340f,24.205f,842.880f,
            22.520f,841.695f,20.830f,840.510f,18.960f,839.640f,17.090f,838.770f,15.100f,838.235f,
            13.110f,837.700f,11.055f,837.525f,9.000f,837.345f,6.945f,837.525f,4.890f,837.700f,
            2.900f,838.235f,0.910f,838.770f,-0.960f,839.640f,-2.830f,840.510f,-4.515f,841.695f,
            -6.205f,842.880f,-7.660f,844.340f,-9.120f,845.795f,-10.305f,847.485f,-11.490f,849.170f,
            -13.525f,852.700f,-15.565f,856.225f,-17.600f,859.755f,-19.640f,863.285f,-21.675f,866.810f,
            -23.710f,870.340f,-25.750f,873.870f,-27.785f,877.395f,-29.825f,880.925f,-31.860f,884.455f,
            -33.895f,887.980f,-35.935f,891.510f,-37.970f,895.040f,-40.010f,898.565f,-42.045f,902.095f,
            -44.085f,905.625f,-46.120f,909.150f,-48.155f,912.680f,-50.195f,916.210f,-52.230f,919.735f,
            -54.270f,923.265f,-56.305f,926.795f,-58.340f,930.320f,-60.380f,933.850f,-62.415f,937.380f,
            -64.455f,940.905f,-66.490f,944.435f,-67.360f,946.305f,-68.230f,948.170f,-68.765f,950.160f,
            -69.300f,952.155f,-69.475f,954.210f,-69.655f,956.260f,-69.475f,958.315f,-69.300f,960.370f,
            -68.765f,962.365f,-68.230f,964.355f,-67.360f,966.225f,-66.490f,968.090f,-65.305f,969.780f,
            -64.120f,971.470f,-62.660f,972.930f,-61.205f,974.385f,-59.515f,975.570f,-57.830f,976.750f,
            -55.960f,977.625f,-54.090f,978.495f,-52.100f,979.025f,-50.110f,979.560f,-48.055f,979.740f,
            -46.000f,979.920f,-41.925f,979.920f,-37.850f,979.920f,-33.780f,979.920f,-29.705f,979.920f,
            -25.630f,979.920f,-21.555f,979.920f,-17.480f,979.920f,-13.405f,979.920f,-9.335f,979.920f,
            -5.260f,979.920f,-1.185f,979.920f,2.890f,979.920f,6.965f,979.920f,11.035f,979.920f,
            15.110f,979.920f,19.185f,979.920f,23.260f,979.920f,27.335f,979.920f,31.405f,979.920f,
            35.480f,979.920f,39.555f,979.920f,43.630f,979.920f,47.705f,979.920f,51.780f,979.920f,
            55.850f,979.920f,59.925f,979.920f,64.000f,979.920f,66.055f,979.740f,68.110f,979.560f,
            70.100f,979.025f,72.090f,978.495f,73.960f,977.625f,75.830f,976.750f,77.520f,975.570f,
            79.205f,974.385f,80.660f,972.930f,82.120f,971.470f,83.305f,969.780f,84.490f,968.090f,
            85.360f,966.225f,86.230f,964.355f,86.765f,962.365f,87.300f,960.370f,87.480f,958.315f,
            87.660f,956.260f,87.480f,954.210f,87.300f,952.155f,86.765f,950.160f,86.230f,948.170f,
            85.360f,946.305f,84.490f,944.435f,82.455f,940.905f,80.415f,937.380f,78.380f,933.850f,
            76.340f,930.320f,74.305f,926.795f,72.270f,923.265f,70.230f,919.735f,68.195f,916.210f,
            66.155f,912.680f,64.120f,909.150f,62.085f,905.625f,60.045f,902.095f,58.010f,898.565f,
            55.970f,895.040f,53.935f,891.510f,51.895f,887.980f,49.860f,884.455f,47.825f,880.925f,
            45.785f,877.395f,43.750f,873.870f,41.710f,870.340f,39.675f,866.810f,37.640f,863.285f,
            35.600f,859.755f,33.565f,856.225f,31.525f,852.700f,194.745f,822.000f,227.550f,854.870f,
            171.355f,911.020f,82.350f,822.000f,
        };
        static readonly int[] Partitions={
            0,0,0,1,0,39,1,15,1,2,39,177,
            7,63,2,3,177,183,7,67,3,4,183,189,
            7,71,4,5,189,195,7,75,5,6,195,204,
            7,80,6,7,204,216,7,86,7,8,216,222,
            7,90,8,9,222,228,7,94,9,10,228,234,
            7,98,10,11,234,240,7,102,11,12,240,246,
            2,106,12,13,246,375,7,151,13,14,375,381,
            7,155,14,15,381,390,7,160,15,16,390,396,
            7,164,16,17,396,402,7,168,17,18,402,408,
            7,172,18,19,408,414,7,176,19,20,414,426,
            7,182,20,21,426,432,7,186,21,22,432,438,
            7,190,22,23,438,444,3,194,23,24,444,795,
            7,313,24,25,795,801,7,317,25,26,801,807,
            7,321,26,27,807,813,7,325,27,28,813,819,
            7,329,28,29,819,825,7,333,29,30,825,831,
            7,337,30,31,831,840,7,342,31,32,840,849,
            7,347,32,33,849,855,7,351,33,34,855,861,
            7,355,34,35,861,870,7,360,35,36,870,876,
            7,364,36,37,876,885,7,369,37,38,885,891,
            7,373,38,39,891,897,7,377,39,40,897,906,
            7,382,40,41,906,912,7,386,41,42,912,918,
            7,390,42,43,918,927,7,395,43,44,927,933,
            7,399,44,45,933,939,7,403,45,46,939,948,
            4,408,46,47,948,1074,7,452,47,48,1074,1107,
            7,465,48,49,1107,1119,7,471,49,50,1119,1125,
            7,475,50,51,1125,1137,7,481,51,52,1137,1143,
            7,485,52,53,1143,1149,7,489,53,54,1149,1155,
            7,493,54,55,1155,1167,7,499,55,56,1167,1173,
            5,503,56,57,1173,1299,7,547,57,58,1299,1305,
            7,551,58,59,1305,1317,7,557,59,60,1317,1335,
            7,565,60,61,1335,1341,7,569,61,62,1341,1353,
            7,575,62,63,1353,1359,7,579,63,64,1359,1365,
            7,583,64,65,1365,1371,7,587,65,66,1371,1383,
            6,593,66,67,1383,1668,8,690,67,68,1668,1698,
            9,702,68,69,1698,1749,10,721,69,70,1749,1884,
            11,768,70,71,1884,1935,12,787,71,72,1935,1950,
            13,794,72,73,1950,1968,14,802,73,74,1968,2043,
            14,829,74,75,2043,2064,14,838,75,76,2064,2088,
            14,848,76,77,2088,2211,14,891,77,78,2211,2331,
            14,933,78,79,2331,2406,14,960,79,80,2406,2451,
            14,977,80,81,2451,2496,15,994,81,82,2496,2502,
            15,998,82,84,2502,3072,15,1188,84,85,3072,3078,
        };
        static readonly int[] Ends={
            15,63,67,71,75,80,86,90,94,98,102,106,151,155,160,
            164,168,172,176,182,186,190,194,313,317,321,325,329,333,337,
            342,347,351,355,360,364,369,373,377,382,386,390,395,399,403,
            408,452,465,471,475,481,485,489,493,499,503,547,551,557,565,
            569,575,579,583,587,593,690,702,721,768,787,794,802,829,838,
            848,891,933,960,977,994,998,1035,1188,1192,
        };
        static readonly int[] Index={
            0,14,13,10,12,11,12,10,9,9,8,7,6,5,4,3,2,1,
            1,0,13,6,12,9,9,7,6,6,4,3,3,1,13,12,6,13,
            6,3,13,62,61,60,58,57,56,54,53,52,52,51,50,49,48,47,
            46,45,44,43,42,41,40,39,38,38,37,36,32,34,33,31,30,29,
            28,27,26,26,25,24,23,22,21,20,19,18,18,17,16,62,60,59,
            55,58,56,41,52,50,49,47,46,46,44,43,40,38,36,34,32,35,
            31,29,28,31,26,24,23,21,20,15,18,16,35,62,59,40,55,41,
            52,41,54,43,49,46,50,43,41,58,36,59,24,32,31,26,31,28,
            15,23,20,18,15,20,54,41,55,49,43,50,62,35,32,23,32,24,
            62,23,15,55,40,58,35,59,36,32,23,62,36,58,40,63,66,65,
            65,64,63,67,70,69,69,68,67,72,74,73,74,72,71,75,79,78,
            78,77,76,76,75,78,85,84,83,85,81,80,85,83,82,81,85,82,
            86,89,88,88,87,86,90,93,92,92,91,90,94,97,96,96,95,94,
            98,101,100,100,99,98,103,105,104,105,103,102,150,149,148,146,145,144,
            142,141,140,139,138,137,137,136,135,133,132,131,128,130,129,124,126,125,
            120,122,121,119,118,117,116,115,114,111,113,112,111,110,109,109,108,107,
            150,148,147,146,144,143,142,140,139,134,137,135,130,133,131,126,124,127,
            122,120,123,106,117,116,113,111,114,106,109,107,143,124,146,134,127,143,
            137,142,139,142,137,134,130,128,133,114,109,116,117,106,119,109,114,111,
            116,109,106,124,143,127,142,134,143,127,133,128,150,119,106,123,146,124,
            127,134,133,119,150,120,146,123,147,147,120,150,120,147,123,152,154,153,
            154,152,151,159,158,157,159,156,155,156,159,157,160,163,162,162,161,160,
            165,167,166,167,165,164,168,171,170,170,169,168,173,175,174,175,173,172,
            176,181,180,179,178,177,177,176,180,180,179,177,182,185,184,184,183,182,
            187,189,188,189,187,186,190,193,192,192,191,190,194,312,311,310,309,308,
            308,307,306,298,303,301,303,302,301,298,300,299,294,296,295,293,292,291,
            286,288,287,285,284,283,282,281,280,278,277,276,276,275,274,271,273,272,
            271,270,269,269,268,267,263,265,264,261,260,259,259,258,257,253,255,254,
            249,251,250,248,247,246,246,245,244,240,242,241,239,238,237,237,236,235,
            231,233,232,231,230,229,225,227,226,224,223,222,222,221,220,216,218,217,
            212,214,213,211,210,209,209,208,207,203,205,204,198,200,199,194,196,195,
            197,311,310,310,308,306,297,303,298,300,298,301,296,294,297,293,291,290,
            288,286,289,285,283,282,290,280,279,278,276,274,269,273,271,273,269,267,
            265,263,266,203,257,206,255,253,256,251,249,252,222,240,224,242,240,243,
            233,231,234,234,229,228,227,225,228,218,216,219,214,212,215,205,203,206,
            200,198,201,196,194,197,311,197,194,303,297,304,279,293,290,280,286,285,
            280,285,282,273,267,274,274,266,263,253,207,256,240,220,243,237,225,239,
            229,234,231,216,244,219,252,211,253,278,202,306,310,201,198,197,310,198,
            294,304,297,293,305,294,280,289,286,266,274,267,209,253,211,235,234,228,
            201,310,202,304,294,305,280,290,289,262,274,263,225,235,228,202,310,306,
            293,279,305,305,279,278,274,262,278,235,225,237,261,202,262,305,278,306,
            206,256,207,224,239,225,202,261,203,202,278,262,239,224,240,259,203,261,
            249,212,252,220,240,222,257,203,259,248,215,249,219,243,220,256,206,257,
            243,219,244,207,253,209,244,216,246,211,252,212,246,216,248,212,249,215,
            215,248,216,314,316,315,316,314,313,317,320,319,319,318,317,322,324,323,
            324,322,321,326,328,327,328,326,325,330,332,331,332,330,329,334,336,335,
            336,334,333,341,340,339,341,338,337,338,341,339,342,346,345,345,344,343,
            343,342,345,348,350,349,350,348,347,352,354,353,354,352,351,355,359,358,
            358,357,356,356,355,358,361,363,362,363,361,360,364,368,367,367,366,365,
            365,364,367,370,372,371,372,370,369,374,376,375,376,374,373,377,381,380,
            380,379,378,378,377,380,383,385,384,385,383,382,387,389,388,389,387,386,
            391,394,393,393,392,391,394,391,390,396,398,397,398,396,395,400,402,401,
            402,400,399,407,406,405,407,404,403,404,407,405,408,451,450,450,449,448,
            443,445,444,419,442,441,441,440,439,434,436,435,431,433,432,428,430,429,
            427,426,425,423,422,421,415,417,416,414,413,412,408,410,409,447,450,448,
            445,443,446,438,441,439,436,434,437,428,433,431,430,428,431,427,425,424,
            423,421,420,417,415,418,414,412,411,410,408,411,418,450,447,442,419,443,
            420,441,438,433,428,434,434,428,427,438,423,420,450,415,411,415,414,411,
            450,411,408,443,419,446,424,434,427,434,424,437,415,450,418,446,419,447,
            423,437,424,418,447,419,437,423,438,441,420,419,461,463,462,457,459,458,
            456,455,454,454,453,452,463,461,464,459,457,460,456,454,452,460,464,461,
            464,460,457,457,456,452,464,457,452,465,470,469,469,468,467,469,466,465,
            466,469,467,472,474,473,474,472,471,476,480,479,476,478,477,480,476,475,
            478,476,479,481,484,483,483,482,481,485,488,487,487,486,485,489,492,491,
            491,490,489,493,498,497,497,496,495,494,493,497,497,495,494,500,502,501,
            502,500,499,546,545,544,544,543,542,537,539,538,537,536,535,532,534,533,
            531,530,529,525,527,526,524,523,522,516,518,517,515,514,513,512,511,510,
            509,508,507,505,504,503,541,544,542,539,537,540,534,532,535,531,529,528,
            527,525,528,524,522,521,518,516,519,515,513,512,515,510,509,509,507,506,
            505,503,546,521,544,541,528,535,532,532,531,528,541,524,521,509,516,515,
            510,515,512,520,546,544,524,541,540,535,528,537,537,528,525,506,516,509,
            546,520,505,537,525,540,516,506,519,505,520,506,524,540,525,519,506,520,
            544,521,520,547,550,549,549,548,547,552,556,555,552,554,553,556,552,551,
            554,552,555,562,564,563,561,560,559,564,562,557,561,559,558,561,557,562,
            557,561,558,565,568,567,567,566,565,569,574,573,573,572,571,570,569,573,
            573,571,570,575,578,577,577,576,575,580,582,581,582,580,579,584,586,585,
            586,584,583,587,592,591,591,590,589,588,587,591,591,589,588,689,688,687,
            687,686,685,685,684,683,683,682,681,681,680,679,679,678,677,677,676,675,
            675,674,673,669,671,670,668,667,666,662,661,660,660,659,658,658,657,656,
            656,655,654,648,652,651,648,651,650,650,649,648,648,647,646,643,641,644,
            641,643,642,641,640,639,639,638,637,637,636,635,635,634,633,628,630,629,
            628,627,626,626,625,624,624,623,622,621,620,619,619,618,617,617,616,615,
            613,612,611,611,610,609,609,608,607,606,605,604,604,603,602,602,601,600,
            664,598,594,598,597,596,596,595,594,594,593,689,665,687,685,668,683,681,
            669,679,677,672,675,673,671,669,672,668,666,665,662,660,658,653,656,654,
            652,648,653,658,648,646,644,641,645,633,637,635,639,633,632,630,628,631,
            624,622,621,615,619,617,606,611,607,611,609,607,614,606,604,614,602,600,
            594,598,596,687,665,689,679,669,681,675,672,677,681,669,668,653,648,656,
            662,645,641,637,633,639,631,628,626,619,615,621,611,606,613,614,604,602,
            598,664,599,665,683,668,669,677,672,656,648,658,632,624,639,624,632,631,
            631,626,624,639,621,615,606,614,613,664,689,665,683,665,685,645,658,646,
            615,641,639,614,662,615,689,664,594,645,662,658,663,614,664,599,664,600,
            621,639,624,614,600,664,641,615,662,662,614,663,690,701,700,697,699,698,
            692,697,696,692,695,694,694,693,692,692,691,690,699,690,700,695,692,696,
            697,690,699,690,697,692,715,718,716,718,717,716,712,714,713,705,711,710,
            710,709,708,707,706,705,705,704,703,703,702,720,718,715,719,714,712,715,
            705,708,707,711,705,703,719,703,720,719,715,712,708,705,710,719,712,703,
            711,703,712,754,767,766,763,765,764,765,763,762,759,757,760,757,759,758,
            754,757,756,756,755,754,749,751,750,752,747,746,752,746,745,745,744,743,
            722,740,737,737,740,739,739,738,737,732,735,734,734,733,732,735,731,730,
            736,729,728,728,727,726,723,725,724,725,722,728,767,722,721,761,765,762,
            766,757,754,757,765,760,751,749,752,747,752,748,740,722,741,722,737,736,
            731,735,732,736,730,729,725,728,726,757,766,765,760,765,761,748,752,749,
            722,742,741,735,730,736,722,725,723,767,754,722,743,752,745,742,753,743,
            736,728,722,722,754,753,752,743,753,742,722,753,774,786,785,782,784,783,
            784,782,781,774,777,776,779,778,777,774,776,775,772,774,773,774,772,771,
            786,770,769,786,769,768,784,781,785,777,774,779,779,774,780,774,770,786,
            774,785,781,774,781,780,770,774,771,791,793,792,787,790,788,790,789,788,
            793,791,787,790,787,791,799,801,800,796,798,797,796,795,794,801,799,794,
            798,796,799,796,794,799,828,827,826,818,821,819,821,820,819,822,818,817,
            810,816,815,815,814,813,813,812,811,808,805,809,805,808,807,807,806,805,
            825,828,826,821,818,822,816,810,817,815,813,811,809,823,810,803,809,804,
            828,825,802,822,817,823,810,815,811,809,802,825,817,810,823,802,809,803,
            809,824,823,809,825,824,804,809,805,831,837,836,832,834,833,837,830,829,
            834,832,835,830,837,831,831,835,832,835,831,836,838,847,846,846,845,844,
            843,842,841,844,838,846,843,841,840,838,844,839,839,843,840,843,839,844,
            858,886,885,872,875,873,875,874,873,870,865,871,866,870,869,869,868,867,
            870,866,865,871,864,863,861,860,859,889,857,856,889,856,855,851,854,853,
            853,852,851,855,850,849,875,872,876,864,871,865,866,869,867,880,859,881,
            888,858,857,850,854,851,876,863,877,871,863,872,885,859,858,854,850,855,
            876,872,863,855,849,848,862,877,863,855,848,890,861,877,862,855,890,889,
            877,861,878,857,889,888,859,878,861,858,888,887,878,859,879,858,887,886,
            879,859,880,859,885,884,881,859,882,859,884,883,859,883,882,891,932,931,
            902,929,903,926,924,927,924,926,925,904,928,905,917,922,921,918,920,919,
            920,918,917,911,916,915,911,914,913,913,912,911,895,894,893,898,892,891,
            900,930,901,927,924,928,920,917,921,923,917,916,914,911,915,892,895,893,
            907,928,924,922,917,923,923,911,910,892,896,895,910,924,923,916,911,923,
            892,897,896,924,910,909,892,898,897,924,909,908,931,898,891,924,908,907,
            930,898,931,928,907,906,898,930,899,928,906,905,899,930,900,903,928,904,
            901,930,902,928,903,929,929,902,930,957,959,958,943,957,956,953,955,954,
            951,953,952,953,951,950,947,949,948,949,946,944,946,945,944,940,943,942,
            942,941,940,936,938,937,957,936,935,959,934,933,934,959,957,950,955,953,
            949,944,950,946,949,947,939,943,940,936,957,938,934,957,935,955,950,956,
            943,956,944,938,957,939,950,944,956,943,939,957,962,976,975,972,974,973,
            974,972,971,968,970,969,967,966,965,975,964,963,976,962,961,976,961,960,
            970,974,971,974,970,968,964,967,965,962,975,963,967,974,968,964,975,967,
            974,967,975,977,993,992,989,991,990,991,987,992,981,986,982,986,985,984,
            986,983,982,979,981,980,979,978,977,988,991,989,987,991,988,983,986,984,
            986,981,979,992,979,977,986,979,987,992,987,979,995,997,996,997,995,994,
            1026,1031,1029,1031,1030,1029,1026,1028,1027,1031,1092,1091,1085,1031,1086,1031,1084,1083,
            1032,1081,1080,1032,1079,1078,1032,1077,1076,1032,1074,1073,1032,1072,1071,1032,1069,1068,
            1032,1067,1066,1033,1065,1064,1033,1062,1061,1058,1033,1059,1034,1058,1057,1034,1056,1055,
            1034,1054,1053,1034,1052,1051,1034,1050,1049,1001,1047,1006,1006,1046,1045,1036,1006,1037,
            1007,1036,1035,1007,1187,1186,1007,1185,1184,1007,1182,1181,1008,1180,1179,1008,1178,1177,
            1008,1175,1174,1008,1173,1172,1008,1170,1169,1008,1168,1167,1008,1166,1165,1008,1163,1162,
            1158,1013,1159,1154,1014,1155,1017,1148,1147,1017,1146,1145,1018,1140,1139,1105,1025,1106,
            1026,1101,1100,1026,1099,1098,1031,1093,1092,1022,1024,1023,1021,1020,1019,1014,1016,1015,
            1013,1012,1011,1010,1009,1008,1006,1005,1004,1004,1003,1002,999,1001,1000,999,998,1034,
            1094,1031,1026,1028,1026,1029,1031,1091,1090,1081,1032,1082,1077,1032,1078,1074,1032,1075,
            1069,1032,1070,1065,1032,1066,1062,1033,1063,1007,1184,1183,1008,1181,1180,1008,1177,1176,
            1008,1172,1171,1008,1169,1168,1008,1165,1164,1031,1094,1093,1024,1022,1025,1021,1019,1018,
            1016,1014,1017,1013,1011,1010,1181,1008,1007,1006,1004,1002,1034,1001,999,1087,1031,1088,
            1031,1090,1089,1082,1032,1083,1075,1032,1076,1070,1032,1071,1063,1033,1064,1182,1007,1183,
            1008,1176,1175,1008,1171,1170,1163,1008,1164,1095,1094,1026,1137,1018,1138,1160,1008,1161,
            1008,1013,1010,1001,1006,1002,1031,1089,1088,1079,1032,1080,1065,1033,1032,1008,1179,1178,
            1166,1008,1167,1096,1095,1026,1138,1018,1139,1159,1008,1160,1047,1001,1034,1086,1031,1087,
            1067,1032,1068,1008,1174,1173,1097,1096,1026,1140,1017,1141,1084,1031,1085,1098,1097,1026,
            1031,1083,1032,1099,1026,1100,1072,1032,1073,1101,1026,1102,1060,1033,1061,1025,1102,1026,
            1059,1033,1060,1102,1025,1103,1033,1058,1034,1103,1025,1104,1056,1034,1057,1104,1025,1105,
            1054,1034,1055,1106,1025,1107,1052,1034,1053,1107,1025,1108,1050,1034,1051,1108,1025,1109,
            1048,1034,1049,1109,1025,1110,1047,1034,1048,1022,1110,1025,1046,1006,1047,1110,1022,1111,
            1006,1045,1044,1111,1022,1112,1006,1044,1043,1112,1022,1113,1042,1006,1043,1113,1022,1114,
            1041,1006,1042,1114,1022,1115,1040,1006,1041,1115,1022,1116,1039,1006,1040,1116,1022,1117,
            1038,1006,1039,1117,1022,1118,1037,1006,1038,1118,1022,1119,1006,1036,1007,1119,1022,1120,
            1187,1007,1035,1021,1120,1022,1185,1007,1186,1120,1021,1121,1008,1162,1161,1121,1021,1122,
            1008,1159,1013,1122,1021,1123,1157,1013,1158,1123,1021,1124,1156,1013,1157,1124,1021,1125,
            1155,1013,1156,1125,1021,1126,1013,1155,1014,1126,1021,1127,1153,1014,1154,1127,1021,1128,
            1152,1014,1153,1128,1021,1129,1151,1014,1152,1129,1021,1130,1014,1151,1017,1018,1130,1021,
            1017,1151,1150,1130,1018,1131,1017,1150,1149,1131,1018,1132,1148,1017,1149,1132,1018,1133,
            1146,1017,1147,1133,1018,1134,1017,1145,1144,1134,1018,1135,1017,1144,1143,1135,1018,1136,
            1017,1143,1142,1136,1018,1137,1017,1142,1141,1017,1140,1018,1188,1191,1190,1190,1189,1188,
        };
        // Building-only clearance rectangles. Bearing is clockwise from north.
        public static readonly float[] ExtraMasks={
            242.526f,-251.631f,157.000f,170.000f,338.070f,
            2.641f,-349.288f,157.000f,171.000f,338.070f,
            141.908f,-347.118f,98.000f,94.000f,338.070f,
            120.464f,-390.248f,32.000f,33.000f,338.070f,
            92.612f,-225.747f,71.000f,46.000f,338.070f,
            61.118f,-258.908f,21.000f,130.000f,338.070f,
            139.967f,-227.163f,18.000f,131.000f,338.070f,
            -439.015f,1502.779f,27.000f,29.000f,338.070f,
            -433.510f,1531.946f,123.000f,85.000f,338.070f,
        };
        static readonly float[] Gates={
            -160.170f,67.840f,-155.652f,78.368f,4, // A1 / A1 / w623201108
            -160.182f,70.940f,-186.264f,88.600f,2, // A1 / A1 / w623201108
            -155.652f,78.368f,-186.309f,99.900f,2, // A1 / A1 / w623201108
            -480.228f,-11.532f,-491.422f,-13.973f,4, // A10 / A10 / w623201102
            -482.744f,-13.343f,-494.743f,-49.011f,2, // A10 / A10 / w623201102
            -491.422f,-13.973f,-503.913f,-55.614f,2, // A10 / A10 / w623201102
            -485.050f,40.178f,-495.593f,44.662f,4, // A11 / A11 / w623201103
            -488.150f,40.156f,-500.066f,14.554f,2, // A11 / A11 / w623201103
            -495.593f,44.662f,-511.366f,14.473f,2, // A11 / A11 / w623201103
            -240.276f,81.630f,-235.711f,92.138f,4, // A3 / A3 / w623201107
            -240.274f,84.730f,-266.486f,96.844f,2, // A3 / A3 / w623201107
            -235.711f,92.138f,-266.481f,108.144f,2, // A3 / A3 / w623201107
            -240.276f,81.630f,-235.709f,94.238f,20, // A3 / A3 / w623201107
            -235.709f,94.238f,-266.475f,118.474f,18, // A3 / A3 / w623201107
            -338.960f,-27.450f,-343.526f,-37.957f,4, // A4 / A4 / w623201099
            -338.962f,-30.550f,-309.278f,-56.039f,2, // A4 / A4 / w623201099
            -343.526f,-37.957f,-309.284f,-67.339f,2, // A4 / A4 / w623201099
            -330.066f,80.814f,-325.495f,91.319f,4, // A5 / A5 / w623201106
            -330.063f,83.914f,-354.551f,96.041f,2, // A5 / A5 / w623201106
            -325.495f,91.319f,-354.538f,107.341f,2, // A5 / A5 / w623201106
            -330.066f,80.814f,-325.492f,93.419f,20, // A5 / A5 / w623201106
            -325.492f,93.419f,-354.527f,117.671f,18, // A5 / A5 / w623201106
            -409.054f,-26.888f,-413.544f,-37.428f,4, // A6 / A6 / w623201100
            -409.033f,-29.988f,-380.833f,-53.830f,2, // A6 / A6 / w623201100
            -413.544f,-37.428f,-380.758f,-65.130f,2, // A6 / A6 / w623201100
            -406.146f,68.322f,-403.399f,79.444f,4, // A7 / A7 / w623201105
            -406.662f,71.379f,-430.644f,90.273f,2, // A7 / A7 / w623201105
            -403.399f,79.444f,-432.525f,101.415f,2, // A7 / A7 / w623201105
            -451.542f,-27.994f,-459.519f,-36.218f,4, // A8 / A8 / w623201101
            -452.636f,-30.894f,-437.953f,-51.227f,2, // A8 / A8 / w623201101
            -459.519f,-36.218f,-441.942f,-61.800f,2, // A8 / A8 / w623201101
            -461.862f,69.494f,-463.042f,80.890f,4, // A9 / A9 / w623201104
            -463.382f,72.196f,-490.331f,82.821f,2, // A9 / A9 / w623201104
            -463.042f,80.890f,-495.873f,92.669f,2, // A9 / A9 / w623201104
            249.060f,77.388f,253.623f,87.897f,4, // B1 / B1 / w291308119
            249.061f,80.488f,224.109f,97.220f,2, // B1 / B1 / w291308119
            253.623f,87.897f,224.112f,108.520f,2, // B1 / B1 / w291308119
            249.060f,77.388f,253.623f,89.997f,20, // B1 / B1 / w291308119
            253.623f,89.997f,224.114f,118.850f,18, // B1 / B1 / w291308119
            494.192f,-1.350f,504.727f,-5.853f,4, // B10 / B10 / w291309620
            497.292f,-1.333f,514.033f,20.536f,2, // B10 / B10 / w291309620
            504.727f,-5.853f,525.333f,20.597f,2, // B10 / B10 / w291309620
            290.572f,-30.888f,285.900f,-41.348f,4, // B2 / B2 / w291309623
            290.539f,-33.988f,302.210f,-72.029f,2, // B2 / B2 / w291309623
            285.900f,-41.348f,302.088f,-83.328f,2, // B2 / B2 / w291309623
            339.550f,77.518f,344.199f,87.989f,4, // B3 / B3 / w291308118
            339.576f,80.618f,312.096f,92.950f,2, // B3 / B3 / w291308118
            344.199f,87.989f,312.191f,104.250f,2, // B3 / B3 / w291308118
            339.550f,77.518f,344.216f,90.089f,20, // B3 / B3 / w291308118
            344.216f,90.089f,312.278f,114.579f,18, // B3 / B3 / w291308118
            360.672f,-30.128f,356.155f,-40.656f,4, // B4 / B4 / w291309625
            360.685f,-33.228f,373.698f,-56.061f,2, // B4 / B4 / w291309625
            356.155f,-40.656f,373.744f,-67.361f,2, // B4 / B4 / w291309625
            418.548f,65.146f,423.187f,75.621f,4, // B5 / B5 / w291308121
            418.571f,68.246f,391.756f,89.100f,2, // B5 / B5 / w291308121
            423.187f,75.621f,391.842f,100.399f,2, // B5 / B5 / w291308121
            418.126f,-31.576f,415.513f,-42.731f,4, // B6 / B6 / w291309624
            418.679f,-34.626f,439.202f,-55.373f,2, // B6 / B6 / w291309624
            415.513f,-42.731f,441.218f,-66.492f,2, // B6 / B6 / w291309624
            461.712f,67.688f,470.464f,75.082f,4, // B7 / B7 / w291308116
            463.088f,70.466f,447.737f,91.574f,2, // B7 / B7 / w291308116
            470.464f,75.082f,452.753f,101.700f,2, // B7 / B7 / w291308116
            472.446f,-30.674f,474.740f,-41.899f,4, // B8 / B8 / w291309621
            474.224f,-33.213f,496.988f,-49.352f,2, // B8 / B8 / w291309621
            474.740f,-41.899f,503.471f,-58.608f,2, // B8 / B8 / w291309621
            489.688f,49.748f,500.925f,51.981f,4, // B9 / B9 / w291310299
            492.237f,51.512f,503.999f,85.132f,2, // B9 / B9 / w291310299
            500.925f,51.981f,513.290f,91.564f,2, // B9 / B9 / w291310299
            84.906f,187.860f,95.416f,183.301f,4, // C1 / C1 / w291308122
            88.006f,187.860f,100.105f,213.703f,2, // C1 / C1 / w291308122
            95.416f,183.301f,111.405f,213.704f,2, // C1 / C1 / w291308122
            -69.502f,554.226f,-79.958f,558.908f,4, // C10 / C10 / w623201113
            -72.602f,554.262f,-85.042f,525.115f,2, // C10 / C10 / w623201113
            -79.958f,558.908f,-96.341f,525.247f,2, // C10 / C10 / w623201113
            79.008f,562.524f,89.496f,557.914f,4, // C11 / C11 / w291308125
            82.108f,562.509f,94.318f,585.345f,2, // C11 / C11 / w291308125
            89.496f,557.914f,105.618f,585.291f,2, // C11 / C11 / w291308125
            -74.026f,644.344f,-84.498f,648.991f,4, // C12 / C12 / w623201114
            -77.126f,644.370f,-89.545f,606.079f,2, // C12 / C12 / w623201114
            -84.498f,648.991f,-100.845f,606.173f,2, // C12 / C12 / w623201114
            -74.026f,644.344f,-86.598f,649.009f,20, // C12 / C12 / w623201114
            -86.598f,649.009f,-111.175f,606.259f,18, // C12 / C12 / w623201114
            84.302f,652.844f,92.672f,645.022f,4, // C13 / C13 / w291308120
            87.222f,651.804f,115.651f,671.357f,2, // C13 / C13 / w291308120
            92.672f,645.022f,126.295f,667.565f,2, // C13 / C13 / w291308120
            84.302f,652.844f,94.651f,644.317f,20, // C13 / C13 / w291308120
            94.651f,644.317f,136.026f,664.099f,18, // C13 / C13 / w291308120
            156.800f,731.318f,160.944f,720.637f,4, // C14 / 118 / w379656035
            158.979f,729.113f,188.000f,740.779f,2, // C14 / 118 / w379656035
            160.944f,720.637f,195.942f,732.741f,2, // C14 / 118 / w379656035
            209.994f,784.114f,214.104f,773.420f,4, // C15 / 119 / w379656034
            212.166f,781.902f,241.893f,794.133f,2, // C15 / 119 / w379656034
            214.104f,773.420f,249.810f,786.069f,2, // C15 / 119 / w379656034
            255.984f,855.002f,260.104f,844.312f,4, // C16 / 120 / w623201131
            258.158f,852.792f,286.447f,863.083f,2, // C16 / 120 / w623201131
            260.104f,844.312f,294.372f,855.027f,2, // C16 / 120 / w623201131
            -128.234f,721.930f,-139.080f,718.239f,4, // C18 / 217 / w623201115
            -130.529f,719.846f,-124.467f,695.177f,2, // C18 / 217 / w623201115
            -139.080f,718.239f,-132.831f,687.579f,2, // C18 / 217 / w623201115
            -191.904f,785.336f,-202.581f,781.183f,4, // C19 / 218 / w623201116
            -194.107f,783.155f,-179.563f,751.263f,2, // C19 / 218 / w623201116
            -202.581f,781.183f,-187.594f,743.313f,2, // C19 / 218 / w623201116
            -72.840f,253.226f,-83.402f,257.664f,4, // C2 / C2 / w623201110
            -75.940f,253.190f,-87.747f,227.827f,2, // C2 / C2 / w623201110
            -83.402f,257.664f,-99.046f,227.697f,2, // C2 / C2 / w623201110
            -235.548f,851.648f,-245.989f,846.932f,4, // C20 / 219 / w623201117
            -237.632f,849.353f,-235.799f,812.431f,2, // C20 / 219 / w623201117
            -245.989f,846.932f,-243.395f,804.065f,2, // C20 / 219 / w623201117
            206.430f,1043.522f,211.055f,1054.004f,4, // C22 / 303 / w1307454562
            206.449f,1046.622f,181.941f,1076.607f,2, // C22 / 303 / w1307454562
            211.055f,1054.004f,182.011f,1087.907f,2, // C22 / 303 / w1307454562
            122.316f,1043.060f,126.947f,1053.539f,4, // C23 / 304 / w1307454570
            122.337f,1046.160f,97.295f,1068.582f,2, // C23 / 304 / w1307454570
            126.947f,1053.539f,97.372f,1079.882f,2, // C23 / 304 / w1307454570
            36.668f,1042.796f,41.308f,1053.271f,4, // C24 / 305 / w1307454569
            36.692f,1045.896f,11.840f,1068.373f,2, // C24 / 305 / w1307454569
            41.308f,1053.271f,11.926f,1079.672f,2, // C24 / 305 / w1307454569
            -49.028f,1042.768f,-44.417f,1053.256f,4, // C25 / 306 / w1307454568
            -49.013f,1045.868f,-73.118f,1067.455f,2, // C25 / 306 / w1307454568
            -44.417f,1053.256f,-73.063f,1078.755f,2, // C25 / 306 / w1307454568
            -134.090f,1043.944f,-129.574f,1054.473f,4, // C26 / 307 / w1307454567
            -134.103f,1047.044f,-156.216f,1066.948f,2, // C26 / 307 / w1307454567
            -129.574f,1054.473f,-156.263f,1078.247f,2, // C26 / 307 / w1307454567
            80.610f,262.814f,91.113f,258.238f,4, // C3 / C3 / w291308123
            83.710f,262.809f,95.846f,287.006f,2, // C3 / C3 / w291308123
            91.113f,258.238f,107.146f,286.989f,2, // C3 / C3 / w291308123
            -69.526f,328.556f,-80.069f,333.039f,4, // C4 / C4 / w623201111
            -72.626f,328.533f,-84.527f,301.231f,2, // C4 / C4 / w623201111
            -80.069f,333.039f,-95.827f,301.149f,2, // C4 / C4 / w623201111
            76.018f,337.410f,86.512f,332.814f,4, // C5 / C5 / w291308115
            79.118f,337.399f,92.611f,360.170f,2, // C5 / C5 / w291308115
            86.512f,332.814f,103.911f,360.132f,2, // C5 / C5 / w291308115
            -67.560f,403.754f,-78.104f,408.234f,4, // C6 / C6 / w623201109
            -70.660f,403.731f,-82.539f,374.539f,2, // C6 / C6 / w623201109
            -78.104f,408.234f,-93.839f,374.453f,2, // C6 / C6 / w623201109
            75.088f,413.276f,85.491f,408.476f,4, // C7 / C7 / w291308124
            78.187f,413.205f,91.928f,434.940f,2, // C7 / C7 / w291308124
            85.491f,408.476f,103.225f,434.681f,2, // C7 / C7 / w291308124
            -67.538f,479.586f,-78.066f,484.104f,4, // C8 / C8 / w623201112
            -70.638f,479.574f,-82.608f,446.959f,2, // C8 / C8 / w623201112
            -78.066f,484.104f,-93.908f,446.914f,2, // C8 / C8 / w623201112
            75.444f,488.414f,85.934f,483.807f,4, // C9 / C9 / w291308117
            78.544f,488.400f,93.212f,512.024f,2, // C9 / C9 / w291308117
            85.934f,483.807f,104.511f,511.973f,2, // C9 / C9 / w291308117
            -291.660f,904.018f,-302.280f,899.719f,4, // D1 / 220 / w623201118
            -293.833f,901.807f,-286.966f,871.094f,2, // D1 / 220 / w623201118
            -302.280f,899.719f,-294.887f,863.036f,2, // D1 / 220 / w623201118
            -259.980f,1075.866f,-249.286f,1079.976f,4, // D2 / 308 / w1307454566
            -257.768f,1078.038f,-258.217f,1115.005f,2, // D2 / 308 / w1307454566
            -249.286f,1079.976f,-250.155f,1122.923f,2, // D2 / 308 / w1307454566
            -351.326f,964.048f,-361.924f,959.697f,4, // D3 / 221 / w623201119
            -353.488f,961.826f,-349.331f,935.715f,2, // D3 / 221 / w623201119
            -361.924f,959.697f,-357.212f,927.617f,2, // D3 / 221 / w623201119
            -323.156f,1136.558f,-312.473f,1140.696f,4, // D4 / 309 / w1307454565
            -320.950f,1138.736f,-319.756f,1174.511f,2, // D4 / 309 / w1307454565
            -312.473f,1140.696f,-311.714f,1182.450f,2, // D4 / 309 / w1307454565
            -477.614f,997.368f,-482.230f,986.883f,4, // D5 / 222 / w623201120
            -477.631f,994.268f,-454.070f,979.062f,2, // D5 / 222 / w623201120
            -482.230f,986.883f,-454.130f,967.762f,2, // D5 / 222 / w623201120
            -552.288f,1193.258f,-560.364f,1201.384f,4, // D6 / 226 / w623201124
            -555.168f,1194.405f,-601.346f,1197.284f,2, // D6 / 226 / w623201124
            -560.364f,1201.384f,-611.844f,1201.466f,2, // D6 / 226 / w623201124
            -553.482f,993.684f,-563.985f,998.260f,4, // D7 / 223 / w623201121
            -556.582f,993.689f,-578.159f,969.612f,2, // D7 / 223 / w623201121
            -563.985f,998.260f,-589.459f,969.630f,2, // D7 / 223 / w623201121
            -552.962f,1162.372f,-563.448f,1166.986f,4, // D8 / 225 / w623201123
            -556.062f,1162.388f,-578.557f,1138.024f,2, // D8 / 225 / w623201123
            -563.448f,1166.986f,-589.856f,1138.082f,2, // D8 / 225 / w623201123
            -552.648f,1079.254f,-563.228f,1083.649f,4, // D9 / 224 / w623201122
            -555.748f,1079.206f,-581.315f,1055.366f,2, // D9 / 224 / w623201122
            -563.228f,1083.649f,-592.614f,1055.189f,2, // D9 / 224 / w623201122
            336.116f,933.950f,338.978f,922.857f,4, // E1 / 121 / w623201130
            338.021f,931.505f,359.859f,933.179f,2, // E1 / 121 / w623201130
            338.978f,922.857f,366.804f,924.265f,2, // E1 / 121 / w623201130
            322.172f,1116.914f,317.983f,1127.577f,4, // E2 / 302 / w1307454563
            319.984f,1119.110f,288.463f,1118.793f,2, // E2 / 302 / w1307454563
            317.983f,1127.577f,280.486f,1126.796f,2, // E2 / 302 / w1307454563
            429.508f,998.804f,424.840f,988.341f,4, // E3 / 122 / w623201129
            429.476f,995.704f,447.480f,980.990f,2, // E3 / 122 / w623201129
            424.840f,988.341f,447.363f,969.690f,2, // E3 / 122 / w623201129
            385.158f,1181.244f,380.983f,1191.913f,4, // E4 / 301 / w1307454564
            382.973f,1183.443f,347.828f,1180.824f,2, // E4 / 301 / w1307454564
            380.983f,1191.913f,339.861f,1188.839f,2, // E4 / 301 / w1307454564
            499.302f,999.098f,494.659f,988.624f,4, // E5 / 123 / w623201128
            499.278f,995.998f,519.070f,979.616f,2, // E5 / 123 / w623201128
            494.659f,988.624f,518.981f,968.316f,2, // E5 / 123 / w623201128
            571.514f,1145.040f,581.996f,1140.417f,4, // E6 / 126 / w623201125
            574.614f,1145.021f,594.195f,1169.392f,2, // E6 / 126 / w623201125
            581.996f,1140.417f,605.495f,1169.324f,2, // E6 / 126 / w623201125
            572.732f,999.038f,572.858f,987.582f,4, // E7 / 124 / w623201127
            573.997f,996.208f,599.468f,984.287f,2, // E7 / 124 / w623201127
            572.858f,987.582f,604.079f,973.971f,2, // E7 / 124 / w623201127
            570.944f,1060.708f,581.447f,1056.131f,4, // E8 / 125 / w623201126
            574.044f,1060.703f,593.754f,1085.306f,2, // E8 / 125 / w623201126
            581.447f,1056.131f,605.054f,1085.288f,2, // E8 / 125 / w623201126
        };
        static readonly float[] StandLines={
            -193.429f,77.571f,-193.672f,138.571f,-482.265f,-47.517f,-531.767f,-83.161f,-485.931f,7.584f,
            -546.930f,7.145f,-273.763f,77.349f,-273.731f,138.349f,-301.072f,-45.043f,-301.106f,-106.043f,
            -361.360f,78.598f,-361.294f,139.598f,-373.135f,-42.779f,-372.729f,-103.777f,-434.417f,78.481f,
            -444.568f,138.630f,-428.646f,-42.982f,-450.181f,-100.055f,-489.350f,70.751f,-519.266f,123.911f,
            217.190f,86.222f,217.205f,147.222f,503.000f,26.511f,563.999f,26.844f,307.327f,-61.083f,
            306.673f,-122.080f,304.325f,78.046f,304.840f,139.044f,378.653f,-45.041f,378.900f,-106.040f,
            384.198f,78.157f,384.660f,139.155f,442.161f,-43.658f,453.039f,-103.680f,435.034f,80.369f,
            462.112f,135.029f,494.774f,-37.474f,529.766f,-87.439f,491.651f,83.644f,541.806f,118.364f,
            80.557f,220.864f,141.557f,220.867f,-70.118f,516.824f,-131.114f,517.534f,80.426f,591.756f,
            141.425f,591.464f,-68.082f,597.699f,-129.079f,598.208f,107.888f,682.347f,165.352f,661.878f,
            176.156f,764.138f,219.031f,720.748f,229.772f,818.182f,272.509f,774.656f,284.143f,876.246f,
            326.922f,832.761f,-106.104f,703.495f,-151.256f,662.479f,-161.024f,758.076f,-204.376f,715.162f,
            -71.428f,221.025f,-132.424f,220.319f,-223.033f,815.699f,-264.039f,770.537f,175.030f,1065.650f,
            175.407f,1126.648f,90.238f,1057.630f,90.653f,1118.629f,4.821f,1057.426f,5.288f,1118.424f,
            -79.881f,1056.488f,-79.585f,1117.487f,-162.276f,1055.922f,-162.529f,1116.922f,79.362f,293.742f,
            140.362f,293.650f,-70.321f,293.792f,-131.320f,293.348f,81.633f,366.532f,142.632f,366.322f,
            -68.954f,366.576f,-129.952f,366.114f,81.071f,441.301f,142.055f,439.902f,-69.241f,438.812f,
            -130.241f,438.569f,82.241f,518.638f,143.240f,518.366f,-274.031f,873.805f,-316.793f,830.302f,
            -271.249f,1112.576f,-227.724f,1155.315f,-337.451f,939.501f,-379.995f,895.787f,-332.378f,1171.640f,
            -288.967f,1214.493f,-447.459f,990.027f,-447.785f,929.028f,-592.978f,1188.567f,-649.646f,1211.146f,
            -567.169f,962.913f,-628.169f,963.008f,-567.592f,1131.182f,-628.591f,1131.497f,-570.215f,1049.044f,
            -631.207f,1048.090f,355.151f,947.455f,392.640f,899.334f,291.802f,1106.590f,248.741f,1149.796f,
            452.624f,991.938f,451.996f,930.941f,350.320f,1167.792f,307.317f,1211.055f,524.678f,990.572f,
            524.196f,929.574f,583.236f,1176.245f,644.235f,1175.877f,599.630f,996.409f,624.526f,940.721f,
            582.765f,1092.152f,643.765f,1092.052f,
        };
        // The three rings are open at their feet. Each steel edge is emitted once.
        static readonly float[] Lattice={
            29.488f,849.172f,28.896f,848.327f,28.305f,847.482f,27.122f,845.794f,25.664f,844.336f,
            24.206f,842.878f,22.517f,841.695f,20.828f,840.512f,18.960f,839.641f,17.091f,838.770f,
            15.100f,838.236f,13.108f,837.702f,11.054f,837.523f,9.000f,837.343f,6.946f,837.523f,
            4.892f,837.702f,2.900f,838.236f,0.909f,838.770f,-0.960f,839.641f,-2.829f,840.512f,
            -4.518f,841.695f,-6.206f,842.878f,-7.664f,844.336f,-9.122f,845.794f,-10.305f,847.482f,
            -11.488f,849.172f,-13.525f,852.700f,-15.562f,856.228f,-17.599f,859.756f,-19.636f,863.284f,
            -21.673f,866.813f,-23.710f,870.341f,-25.747f,873.869f,-27.784f,877.398f,-29.821f,880.926f,
            -31.858f,884.454f,-33.895f,887.982f,-35.932f,891.510f,-37.969f,895.039f,-40.006f,898.567f,
            -42.043f,902.095f,-44.080f,905.624f,-46.117f,909.152f,-48.154f,912.680f,-50.191f,916.208f,
            -52.228f,919.736f,-54.265f,923.265f,-56.302f,926.793f,-58.339f,930.321f,-60.377f,933.850f,
            -62.413f,937.378f,-64.451f,940.906f,-66.488f,944.434f,-67.359f,946.303f,-68.230f,948.172f,
            -68.764f,950.163f,-69.298f,952.155f,-69.477f,954.209f,-69.657f,956.263f,-69.477f,958.317f,
            -69.298f,960.371f,-68.764f,962.362f,-68.230f,964.354f,-67.359f,966.223f,-66.488f,968.091f,
            -65.305f,969.780f,-64.122f,971.469f,-62.664f,972.927f,-61.206f,974.385f,-59.517f,975.568f,
            -57.828f,976.750f,-55.960f,977.622f,-54.091f,978.493f,-52.100f,979.027f,-50.108f,979.560f,
            -48.054f,979.740f,-46.000f,979.920f,-41.926f,979.920f,-37.852f,979.920f,-33.778f,979.920f,
            -29.704f,979.920f,-25.630f,979.920f,-21.556f,979.920f,-17.482f,979.920f,-13.407f,979.920f,
            -9.333f,979.920f,-5.259f,979.920f,-1.185f,979.920f,2.889f,979.920f,6.963f,979.920f,
            11.037f,979.920f,15.111f,979.920f,19.185f,979.920f,23.259f,979.920f,27.333f,979.920f,
            31.407f,979.920f,35.481f,979.920f,39.556f,979.920f,43.630f,979.920f,47.704f,979.920f,
            51.778f,979.920f,55.852f,979.920f,59.926f,979.920f,64.000f,979.920f,66.054f,979.740f,
            68.108f,979.560f,70.100f,979.027f,72.091f,978.493f,73.960f,977.622f,75.829f,976.750f,
            77.517f,975.568f,79.206f,974.385f,80.664f,972.927f,82.122f,971.469f,83.305f,969.780f,
            84.488f,968.091f,85.359f,966.223f,86.230f,964.354f,86.764f,962.362f,87.298f,960.371f,
            87.477f,958.317f,87.657f,956.263f,87.477f,954.209f,87.298f,952.155f,86.764f,950.163f,
            86.230f,948.172f,85.359f,946.303f,84.488f,944.434f,82.451f,940.906f,80.413f,937.378f,
            78.376f,933.850f,76.339f,930.321f,74.302f,926.793f,72.265f,923.265f,70.228f,919.736f,
            68.191f,916.208f,66.154f,912.680f,64.117f,909.152f,62.080f,905.624f,60.043f,902.095f,
            58.006f,898.567f,55.969f,895.039f,53.932f,891.510f,51.895f,887.982f,49.858f,884.454f,
            47.821f,880.926f,45.784f,877.398f,43.747f,873.869f,41.710f,870.341f,39.673f,866.813f,
            37.636f,863.284f,35.599f,859.756f,33.562f,856.228f,31.525f,852.700f,11.801f,861.751f,
            11.051f,863.051f,9.751f,863.801f,8.249f,863.801f,6.949f,863.051f,6.199f,861.751f,
            6.199f,860.249f,6.949f,858.949f,8.249f,858.199f,9.751f,858.199f,11.051f,858.949f,
            11.801f,860.249f,13.830f,862.294f,12.536f,864.535f,10.294f,865.830f,7.706f,865.830f,
            5.465f,864.535f,4.170f,862.294f,4.170f,859.706f,5.465f,857.465f,7.706f,856.170f,
            10.294f,856.170f,12.536f,857.465f,13.830f,859.706f,17.000f,861.000f,16.391f,864.062f,
            14.657f,866.657f,12.062f,868.391f,9.000f,869.000f,5.939f,868.391f,3.343f,866.657f,
            1.609f,864.062f,1.000f,861.000f,1.609f,857.938f,3.343f,855.343f,5.939f,853.609f,
            9.000f,853.000f,12.062f,853.609f,14.657f,855.343f,16.391f,857.938f,21.000f,861.000f,
            20.413f,864.708f,18.708f,868.053f,16.053f,870.708f,12.708f,872.413f,9.000f,873.000f,
            5.292f,872.413f,1.947f,870.708f,-0.708f,868.053f,-2.413f,864.708f,-3.000f,861.000f,
            -2.413f,857.292f,-0.708f,853.947f,1.947f,851.292f,5.292f,849.587f,9.000f,849.000f,
            12.708f,849.587f,16.053f,851.292f,18.708f,853.947f,20.413f,857.292f,24.800f,861.000f,
            24.262f,865.089f,22.683f,868.900f,20.172f,872.172f,16.900f,874.683f,13.089f,876.262f,
            9.000f,876.800f,4.911f,876.262f,1.100f,874.683f,-2.172f,872.172f,-4.683f,868.900f,
            -6.262f,865.089f,-6.800f,861.000f,-6.262f,856.911f,-4.683f,853.100f,-2.172f,849.828f,
            1.100f,847.317f,4.911f,845.738f,9.000f,845.200f,13.089f,845.738f,16.900f,847.317f,
            20.172f,849.828f,22.683f,853.100f,24.262f,856.911f,28.179f,863.161f,27.217f,867.374f,
            25.342f,871.268f,22.647f,874.647f,19.268f,877.342f,15.374f,879.217f,11.161f,880.179f,
            6.839f,880.179f,2.626f,879.217f,-1.268f,877.342f,-4.647f,874.647f,-7.342f,871.268f,
            -9.217f,867.374f,-10.179f,863.161f,-10.179f,858.839f,-9.217f,854.626f,-7.342f,850.732f,
            -4.647f,847.353f,-1.268f,844.658f,2.626f,842.783f,6.839f,841.821f,11.161f,841.821f,
            15.374f,842.783f,19.268f,844.658f,22.647f,847.353f,25.342f,850.732f,27.217f,854.626f,
            28.179f,858.839f,-43.199f,957.013f,-43.949f,958.313f,-45.249f,959.064f,-46.751f,959.064f,
            -48.051f,958.313f,-48.801f,957.013f,-48.801f,955.512f,-48.051f,954.212f,-46.751f,953.462f,
            -45.249f,953.462f,-43.949f,954.212f,-43.199f,955.512f,-41.170f,957.557f,-42.465f,959.798f,
            -44.706f,961.092f,-47.294f,961.092f,-49.535f,959.798f,-50.830f,957.557f,-50.830f,954.969f,
            -49.535f,952.727f,-47.294f,951.433f,-44.706f,951.433f,-42.465f,952.727f,-41.170f,954.969f,
            -38.000f,956.263f,-38.609f,959.324f,-40.343f,961.920f,-42.938f,963.654f,-46.000f,964.263f,
            -49.062f,963.654f,-51.657f,961.920f,-53.391f,959.324f,-54.000f,956.263f,-53.391f,953.201f,
            -51.657f,950.606f,-49.062f,948.872f,-46.000f,948.263f,-42.938f,948.872f,-40.343f,950.606f,
            -38.609f,953.201f,-34.000f,956.263f,-34.587f,959.971f,-36.292f,963.316f,-38.947f,965.971f,
            -42.292f,967.676f,-46.000f,968.263f,-49.708f,967.676f,-53.053f,965.971f,-55.708f,963.316f,
            -57.413f,959.971f,-58.000f,956.263f,-57.413f,952.555f,-55.708f,949.209f,-53.053f,946.555f,
            -49.708f,944.850f,-46.000f,944.263f,-42.292f,944.850f,-38.947f,946.555f,-36.292f,949.209f,
            -34.587f,952.555f,-30.200f,956.263f,-30.738f,960.352f,-32.317f,964.163f,-34.828f,967.435f,
            -38.100f,969.946f,-41.911f,971.524f,-46.000f,972.063f,-50.089f,971.524f,-53.900f,969.946f,
            -57.172f,967.435f,-59.683f,964.163f,-61.262f,960.352f,-61.800f,956.263f,-61.262f,952.173f,
            -59.683f,948.363f,-57.172f,945.091f,-53.900f,942.580f,-50.089f,941.001f,-46.000f,940.463f,
            -41.911f,941.001f,-38.100f,942.580f,-34.828f,945.091f,-32.317f,948.363f,-30.738f,952.173f,
            -26.821f,958.424f,-27.783f,962.637f,-29.658f,966.531f,-32.353f,969.910f,-35.732f,972.605f,
            -39.626f,974.480f,-43.839f,975.441f,-48.161f,975.441f,-52.374f,974.480f,-56.268f,972.605f,
            -59.647f,969.910f,-62.342f,966.531f,-64.217f,962.637f,-65.179f,958.424f,-65.179f,954.102f,
            -64.217f,949.888f,-62.342f,945.995f,-59.647f,942.616f,-56.268f,939.921f,-52.374f,938.046f,
            -48.161f,937.084f,-43.839f,937.084f,-39.626f,938.046f,-35.732f,939.921f,-32.353f,942.616f,
            -29.658f,945.995f,-27.783f,949.888f,-26.821f,954.102f,66.801f,957.013f,66.051f,958.313f,
            64.751f,959.064f,63.249f,959.064f,61.949f,958.313f,61.199f,957.013f,61.199f,955.512f,
            61.949f,954.212f,63.249f,953.462f,64.751f,953.462f,66.051f,954.212f,66.801f,955.512f,
            68.830f,957.557f,67.535f,959.798f,65.294f,961.092f,62.706f,961.092f,60.465f,959.798f,
            59.170f,957.557f,59.170f,954.969f,60.465f,952.727f,62.706f,951.433f,65.294f,951.433f,
            67.535f,952.727f,68.830f,954.969f,72.000f,956.263f,71.391f,959.324f,69.657f,961.920f,
            67.061f,963.654f,64.000f,964.263f,60.938f,963.654f,58.343f,961.920f,56.609f,959.324f,
            56.000f,956.263f,56.609f,953.201f,58.343f,950.606f,60.938f,948.872f,64.000f,948.263f,
            67.061f,948.872f,69.657f,950.606f,71.391f,953.201f,76.000f,956.263f,75.413f,959.971f,
            73.708f,963.316f,71.053f,965.971f,67.708f,967.676f,64.000f,968.263f,60.292f,967.676f,
            56.947f,965.971f,54.292f,963.316f,52.587f,959.971f,52.000f,956.263f,52.587f,952.555f,
            54.292f,949.209f,56.947f,946.555f,60.292f,944.850f,64.000f,944.263f,67.708f,944.850f,
            71.053f,946.555f,73.708f,949.209f,75.413f,952.555f,79.800f,956.263f,79.262f,960.352f,
            77.683f,964.163f,75.172f,967.435f,71.900f,969.946f,68.089f,971.524f,64.000f,972.063f,
            59.911f,971.524f,56.100f,969.946f,52.828f,967.435f,50.317f,964.163f,48.738f,960.352f,
            48.200f,956.263f,48.738f,952.173f,50.317f,948.363f,52.828f,945.091f,56.100f,942.580f,
            59.911f,941.001f,64.000f,940.463f,68.089f,941.001f,71.900f,942.580f,75.172f,945.091f,
            77.683f,948.363f,79.262f,952.173f,83.179f,958.424f,82.217f,962.637f,80.342f,966.531f,
            77.647f,969.910f,74.268f,972.605f,70.374f,974.480f,66.161f,975.441f,61.839f,975.441f,
            57.626f,974.480f,53.732f,972.605f,50.353f,969.910f,47.658f,966.531f,45.783f,962.637f,
            44.821f,958.424f,44.821f,954.102f,45.783f,949.888f,47.658f,945.995f,50.353f,942.616f,
            53.732f,939.921f,57.626f,938.046f,61.839f,937.084f,66.161f,937.084f,70.374f,938.046f,
            74.268f,939.921f,77.647f,942.616f,80.342f,945.995f,82.217f,949.888f,83.179f,954.102f,
            -57.599f,935.265f,-59.016f,937.718f,-54.765f,930.359f,-56.182f,932.812f,-54.765f,935.265f,
            -51.931f,925.453f,-53.348f,927.906f,-51.931f,930.359f,-53.348f,932.812f,-49.097f,920.547f,
            -50.514f,923.000f,-49.097f,925.453f,-50.514f,927.906f,-49.097f,930.359f,-50.514f,932.812f,
            -46.263f,915.641f,-46.263f,920.547f,-47.680f,923.000f,-46.263f,925.453f,-47.680f,927.906f,
            -46.263f,930.359f,-47.680f,932.812f,-43.429f,910.735f,-44.846f,913.188f,-43.429f,915.641f,
            -44.846f,918.094f,-43.429f,920.547f,-44.846f,923.000f,-43.429f,925.453f,-44.846f,927.906f,
            -43.429f,930.359f,-40.595f,905.829f,-42.012f,908.282f,-40.595f,910.735f,-42.012f,913.188f,
            -40.595f,915.641f,-42.012f,918.094f,-40.595f,920.547f,-42.012f,923.000f,-40.595f,925.453f,
            -42.012f,927.906f,-40.595f,930.359f,-42.012f,932.812f,-37.761f,900.923f,-39.178f,903.376f,
            -37.761f,905.829f,-37.761f,910.735f,-39.178f,913.188f,-37.761f,915.641f,-39.178f,918.094f,
            -37.761f,920.547f,-39.178f,923.000f,-37.761f,925.453f,-39.178f,927.906f,-37.761f,930.359f,
            -39.178f,932.812f,-37.761f,935.265f,-34.927f,896.017f,-36.344f,898.470f,-34.927f,900.923f,
            -36.344f,903.376f,-34.927f,905.829f,-34.927f,910.735f,-36.344f,913.188f,-34.927f,915.641f,
            -36.344f,918.094f,-34.927f,920.547f,-36.344f,923.000f,-34.927f,925.453f,-36.344f,927.906f,
            -34.927f,930.359f,-36.344f,932.812f,-34.927f,935.265f,-36.344f,976.966f,-32.093f,891.111f,
            -33.510f,893.564f,-32.093f,896.017f,-32.093f,900.923f,-33.510f,903.376f,-32.093f,905.829f,
            -33.510f,908.282f,-32.093f,910.735f,-33.510f,913.188f,-32.093f,915.641f,-33.510f,918.094f,
            -32.093f,920.547f,-33.510f,923.000f,-32.093f,925.453f,-33.510f,927.906f,-32.093f,930.359f,
            -33.510f,932.812f,-32.093f,935.265f,-32.093f,974.513f,-33.510f,976.966f,-29.259f,886.205f,
            -30.676f,888.658f,-29.259f,891.111f,-30.676f,893.564f,-29.259f,896.017f,-30.676f,898.470f,
            -29.259f,900.923f,-30.676f,903.376f,-29.259f,905.829f,-30.676f,908.282f,-29.259f,910.735f,
            -30.676f,913.188f,-29.259f,915.641f,-29.259f,920.547f,-30.676f,923.000f,-29.259f,925.453f,
            -30.676f,927.906f,-29.259f,930.359f,-30.676f,932.812f,-29.259f,935.265f,-30.676f,937.718f,
            -29.259f,940.171f,-30.676f,972.060f,-29.259f,974.513f,-30.676f,976.966f,-26.425f,881.299f,
            -27.842f,883.752f,-26.425f,886.205f,-27.842f,888.658f,-27.842f,893.564f,-26.425f,896.017f,
            -27.842f,898.470f,-26.425f,900.923f,-27.842f,903.376f,-26.425f,905.829f,-27.842f,908.282f,
            -26.425f,910.735f,-27.842f,913.188f,-26.425f,915.641f,-27.842f,918.094f,-26.425f,920.547f,
            -27.842f,923.000f,-26.425f,925.453f,-27.842f,927.906f,-27.842f,932.812f,-26.425f,935.265f,
            -27.842f,937.718f,-26.425f,940.171f,-27.842f,942.624f,-26.425f,945.077f,-26.425f,969.607f,
            -27.842f,972.060f,-26.425f,974.513f,-27.842f,976.966f,-23.591f,876.393f,-25.008f,878.846f,
            -23.591f,881.299f,-25.008f,883.752f,-23.591f,886.205f,-23.591f,891.111f,-25.008f,893.564f,
            -23.591f,896.017f,-25.008f,898.470f,-23.591f,900.923f,-25.008f,903.376f,-23.591f,905.829f,
            -25.008f,908.282f,-23.591f,910.735f,-25.008f,913.188f,-23.591f,915.641f,-25.008f,918.094f,
            -23.591f,920.547f,-25.008f,923.000f,-23.591f,925.453f,-25.008f,927.906f,-25.008f,932.812f,
            -23.591f,935.265f,-25.008f,937.718f,-23.591f,940.171f,-25.008f,942.624f,-23.591f,945.077f,
            -25.008f,947.530f,-23.591f,949.983f,-23.591f,954.889f,-23.591f,959.795f,-25.008f,962.248f,
            -23.591f,964.701f,-25.008f,967.154f,-23.591f,969.607f,-25.008f,972.060f,-25.008f,976.966f,
            -20.757f,871.487f,-22.174f,873.940f,-20.757f,876.393f,-22.174f,878.846f,-20.757f,881.299f,
            -22.174f,883.752f,-20.757f,886.205f,-22.174f,888.658f,-20.757f,891.111f,-22.174f,893.564f,
            -20.757f,896.017f,-22.174f,898.470f,-20.757f,900.923f,-22.174f,903.376f,-22.174f,908.282f,
            -20.757f,910.735f,-22.174f,913.188f,-20.757f,915.641f,-22.174f,918.094f,-20.757f,920.547f,
            -22.174f,923.000f,-20.757f,925.453f,-22.174f,927.906f,-20.757f,930.359f,-22.174f,932.812f,
            -20.757f,935.265f,-22.174f,937.718f,-20.757f,940.171f,-22.174f,942.624f,-22.174f,947.530f,
            -20.757f,949.983f,-22.174f,952.436f,-20.757f,954.889f,-22.174f,957.342f,-20.757f,959.795f,
            -22.174f,962.248f,-20.757f,964.701f,-22.174f,967.154f,-20.757f,969.607f,-22.174f,972.060f,
            -20.757f,974.513f,-22.174f,976.966f,-17.923f,866.581f,-19.340f,869.034f,-17.923f,871.487f,
            -17.923f,876.393f,-19.340f,878.846f,-17.923f,881.299f,-19.340f,883.752f,-17.923f,886.205f,
            -19.340f,888.658f,-17.923f,891.111f,-19.340f,893.564f,-17.923f,896.017f,-19.340f,898.470f,
            -17.923f,900.923f,-19.340f,903.376f,-17.923f,905.829f,-19.340f,908.282f,-17.923f,910.735f,
            -17.923f,915.641f,-19.340f,918.094f,-17.923f,920.547f,-19.340f,923.000f,-17.923f,925.453f,
            -19.340f,927.906f,-17.923f,930.359f,-19.340f,932.812f,-17.923f,935.265f,-19.340f,937.718f,
            -17.923f,940.171f,-19.340f,942.624f,-17.923f,945.077f,-19.340f,947.530f,-17.923f,949.983f,
            -17.923f,954.889f,-19.340f,957.342f,-17.923f,959.795f,-19.340f,962.248f,-17.923f,964.701f,
            -19.340f,967.154f,-17.923f,969.607f,-19.340f,972.060f,-17.923f,974.513f,-19.340f,976.966f,
            -15.089f,861.675f,-16.506f,864.128f,-15.089f,866.581f,-16.506f,869.034f,-15.089f,871.487f,
            -15.089f,876.393f,-16.506f,878.846f,-15.089f,881.299f,-16.506f,883.752f,-15.089f,886.205f,
            -16.506f,888.658f,-15.089f,891.111f,-16.506f,893.564f,-15.089f,896.017f,-16.506f,898.470f,
            -15.089f,900.923f,-16.506f,903.376f,-15.089f,905.829f,-16.506f,908.282f,-15.089f,910.735f,
            -16.506f,913.188f,-16.506f,918.094f,-15.089f,920.547f,-16.506f,923.000f,-15.089f,925.453f,
            -16.506f,927.906f,-15.089f,930.359f,-16.506f,932.812f,-15.089f,935.265f,-16.506f,937.718f,
            -15.089f,940.171f,-16.506f,942.624f,-15.089f,945.077f,-16.506f,947.530f,-15.089f,949.983f,
            -16.506f,952.436f,-16.506f,957.342f,-15.089f,959.795f,-16.506f,962.248f,-15.089f,964.701f,
            -16.506f,967.154f,-15.089f,969.607f,-16.506f,972.060f,-15.089f,974.513f,-16.506f,976.966f,
            -13.672f,859.222f,-13.672f,864.128f,-12.255f,866.581f,-13.672f,869.034f,-12.255f,871.487f,
            -13.672f,873.940f,-13.672f,878.846f,-12.255f,881.299f,-13.672f,883.752f,-12.255f,886.205f,
            -13.672f,888.658f,-12.255f,891.111f,-13.672f,893.564f,-12.255f,896.017f,-13.672f,898.470f,
            -12.255f,900.923f,-13.672f,903.376f,-12.255f,905.829f,-13.672f,908.282f,-12.255f,910.735f,
            -13.672f,913.188f,-12.255f,915.641f,-12.255f,920.547f,-13.672f,923.000f,-12.255f,925.453f,
            -13.672f,927.906f,-12.255f,930.359f,-13.672f,932.812f,-12.255f,935.265f,-13.672f,937.718f,
            -12.255f,940.171f,-13.672f,942.624f,-12.255f,945.077f,-13.672f,947.530f,-12.255f,949.983f,
            -13.672f,952.436f,-12.255f,954.889f,-12.255f,959.795f,-13.672f,962.248f,-12.255f,964.701f,
            -13.672f,967.154f,-12.255f,969.607f,-13.672f,972.060f,-12.255f,974.513f,-13.672f,976.966f,
            -10.838f,873.940f,-9.421f,876.393f,-10.838f,878.846f,-9.421f,881.299f,-10.838f,883.752f,
            -9.421f,886.205f,-10.838f,888.658f,-10.838f,893.564f,-9.421f,896.017f,-10.838f,898.470f,
            -9.421f,900.923f,-10.838f,903.376f,-9.421f,905.829f,-10.838f,908.282f,-9.421f,910.735f,
            -10.838f,913.188f,-9.421f,915.641f,-10.838f,918.094f,-9.421f,920.547f,-10.838f,923.000f,
            -9.421f,925.453f,-10.838f,927.906f,-10.838f,932.812f,-9.421f,935.265f,-10.838f,937.718f,
            -9.421f,940.171f,-10.838f,942.624f,-9.421f,945.077f,-10.838f,947.530f,-9.421f,949.983f,
            -10.838f,952.436f,-9.421f,954.889f,-10.838f,957.342f,-9.421f,959.795f,-10.838f,962.248f,
            -9.421f,964.701f,-10.838f,967.154f,-9.421f,969.607f,-9.421f,974.513f,-10.838f,976.966f,
            -6.587f,876.393f,-8.004f,878.846f,-6.587f,881.299f,-8.004f,883.752f,-6.587f,886.205f,
            -8.004f,888.658f,-6.587f,891.111f,-8.004f,893.564f,-6.587f,896.017f,-8.004f,898.470f,
            -6.587f,900.923f,-8.004f,903.376f,-6.587f,905.829f,-6.587f,910.735f,-8.004f,913.188f,
            -6.587f,915.641f,-8.004f,918.094f,-6.587f,920.547f,-8.004f,923.000f,-6.587f,925.453f,
            -8.004f,927.906f,-6.587f,930.359f,-8.004f,932.812f,-6.587f,935.265f,-8.004f,937.718f,
            -6.587f,940.171f,-8.004f,942.624f,-6.587f,945.077f,-6.587f,949.983f,-8.004f,952.436f,
            -6.587f,954.889f,-8.004f,957.342f,-6.587f,959.795f,-8.004f,962.248f,-6.587f,964.701f,
            -8.004f,967.154f,-6.587f,969.607f,-8.004f,972.060f,-6.587f,974.513f,-8.004f,976.966f,
            -5.170f,878.846f,-3.753f,881.299f,-5.170f,883.752f,-3.753f,886.205f,-3.753f,891.111f,
            -5.170f,893.564f,-3.753f,896.017f,-5.170f,898.470f,-3.753f,900.923f,-5.170f,903.376f,
            -3.753f,905.829f,-5.170f,908.282f,-3.753f,910.735f,-5.170f,913.188f,-3.753f,915.641f,
            -5.170f,918.094f,-3.753f,920.547f,-5.170f,923.000f,-3.753f,925.453f,-3.753f,930.359f,
            -5.170f,932.812f,-3.753f,935.265f,-5.170f,937.718f,-3.753f,940.171f,-5.170f,942.624f,
            -3.753f,945.077f,-5.170f,947.530f,-3.753f,949.983f,-5.170f,952.436f,-3.753f,954.889f,
            -5.170f,957.342f,-3.753f,959.795f,-5.170f,962.248f,-3.753f,964.701f,-3.753f,969.607f,
            -5.170f,972.060f,-3.753f,974.513f,-5.170f,976.966f,-0.919f,881.299f,-2.336f,883.752f,
            -0.919f,886.205f,-2.336f,888.658f,-0.919f,891.111f,-2.336f,893.564f,-0.919f,896.017f,
            -2.336f,898.470f,-0.919f,900.923f,-2.336f,903.376f,-0.919f,905.829f,-0.919f,910.735f,
            -2.336f,913.188f,-0.919f,915.641f,-2.336f,918.094f,-0.919f,920.547f,-2.336f,923.000f,
            -0.919f,925.453f,-2.336f,927.906f,-0.919f,930.359f,-2.336f,932.812f,-0.919f,935.265f,
            -2.336f,937.718f,-0.919f,940.171f,-2.336f,942.624f,-0.919f,945.077f,-2.336f,947.530f,
            -2.336f,952.436f,-0.919f,954.889f,-2.336f,957.342f,-0.919f,959.795f,-2.336f,962.248f,
            -0.919f,964.701f,-2.336f,967.154f,-0.919f,969.607f,-2.336f,972.060f,-0.919f,974.513f,
            -2.336f,976.966f,0.498f,883.752f,1.915f,886.205f,0.498f,888.658f,1.915f,891.111f,
            1.915f,896.017f,0.498f,898.470f,1.915f,900.923f,0.498f,903.376f,1.915f,905.829f,
            0.498f,908.282f,1.915f,910.735f,0.498f,913.188f,1.915f,915.641f,0.498f,918.094f,
            1.915f,920.547f,0.498f,923.000f,1.915f,925.453f,0.498f,927.906f,1.915f,930.359f,
            1.915f,935.265f,0.498f,937.718f,1.915f,940.171f,0.498f,942.624f,1.915f,945.077f,
            0.498f,947.530f,1.915f,949.983f,0.498f,952.436f,1.915f,954.889f,0.498f,957.342f,
            1.915f,959.795f,0.498f,962.248f,1.915f,964.701f,0.498f,967.154f,1.915f,969.607f,
            1.915f,974.513f,0.498f,976.966f,3.332f,883.752f,4.749f,886.205f,3.332f,888.658f,
            4.749f,891.111f,3.332f,893.564f,4.749f,896.017f,3.332f,898.470f,4.749f,900.923f,
            3.332f,903.376f,4.749f,905.829f,3.332f,908.282f,4.749f,910.735f,3.332f,913.188f,
            4.749f,915.641f,4.749f,920.547f,3.332f,923.000f,4.749f,925.453f,3.332f,927.906f,
            4.749f,930.359f,3.332f,932.812f,4.749f,935.265f,3.332f,937.718f,4.749f,940.171f,
            3.332f,942.624f,4.749f,945.077f,3.332f,947.530f,4.749f,949.983f,3.332f,952.436f,
            4.749f,954.889f,4.749f,959.795f,3.332f,962.248f,4.749f,964.701f,3.332f,967.154f,
            4.749f,969.607f,3.332f,972.060f,4.749f,974.513f,3.332f,976.966f,6.166f,883.752f,
            7.583f,886.205f,6.166f,888.658f,7.583f,891.111f,6.166f,893.564f,7.583f,896.017f,
            6.166f,898.470f,6.166f,903.376f,7.583f,905.829f,6.166f,908.282f,7.583f,910.735f,
            6.166f,913.188f,7.583f,915.641f,6.166f,918.094f,7.583f,920.547f,6.166f,923.000f,
            7.583f,925.453f,6.166f,927.906f,7.583f,930.359f,6.166f,932.812f,7.583f,935.265f,
            6.166f,937.718f,7.583f,940.171f,7.583f,945.077f,6.166f,947.530f,7.583f,949.983f,
            6.166f,952.436f,7.583f,954.889f,6.166f,957.342f,7.583f,959.795f,6.166f,962.248f,
            7.583f,964.701f,6.166f,967.154f,7.583f,969.607f,6.166f,972.060f,7.583f,974.513f,
            6.166f,976.966f,9.000f,883.752f,9.000f,888.658f,10.417f,891.111f,9.000f,893.564f,
            10.417f,896.017f,9.000f,898.470f,10.417f,900.923f,9.000f,903.376f,10.417f,905.829f,
            9.000f,908.282f,10.417f,910.735f,9.000f,913.188f,10.417f,915.641f,9.000f,918.094f,
            10.417f,920.547f,9.000f,923.000f,9.000f,927.906f,10.417f,930.359f,9.000f,932.812f,
            10.417f,935.265f,9.000f,937.718f,10.417f,940.171f,9.000f,942.624f,10.417f,945.077f,
            9.000f,947.530f,10.417f,949.983f,9.000f,952.436f,10.417f,954.889f,9.000f,957.342f,
            10.417f,959.795f,9.000f,962.248f,9.000f,967.154f,10.417f,969.607f,9.000f,972.060f,
            10.417f,974.513f,9.000f,976.966f,11.834f,883.752f,13.251f,886.205f,11.834f,888.658f,
            13.251f,891.111f,11.834f,893.564f,13.251f,896.017f,11.834f,898.470f,13.251f,900.923f,
            11.834f,903.376f,13.251f,905.829f,11.834f,908.282f,11.834f,913.188f,13.251f,915.641f,
            11.834f,918.094f,13.251f,920.547f,11.834f,923.000f,13.251f,925.453f,11.834f,927.906f,
            13.251f,930.359f,11.834f,932.812f,13.251f,935.265f,11.834f,937.718f,13.251f,940.171f,
            11.834f,942.624f,13.251f,945.077f,11.834f,947.530f,11.834f,952.436f,13.251f,954.889f,
            11.834f,957.342f,13.251f,959.795f,11.834f,962.248f,13.251f,964.701f,11.834f,967.154f,
            13.251f,969.607f,11.834f,972.060f,13.251f,974.513f,11.834f,976.966f,14.668f,883.752f,
            16.085f,886.205f,14.668f,888.658f,16.085f,891.111f,16.085f,896.017f,14.668f,898.470f,
            16.085f,900.923f,14.668f,903.376f,16.085f,905.829f,14.668f,908.282f,16.085f,910.735f,
            14.668f,913.188f,16.085f,915.641f,14.668f,918.094f,16.085f,920.547f,14.668f,923.000f,
            16.085f,925.453f,14.668f,927.906f,16.085f,930.359f,14.668f,932.812f,14.668f,937.718f,
            16.085f,940.171f,14.668f,942.624f,16.085f,945.077f,14.668f,947.530f,16.085f,949.983f,
            14.668f,952.436f,16.085f,954.889f,14.668f,957.342f,16.085f,959.795f,14.668f,962.248f,
            16.085f,964.701f,14.668f,967.154f,16.085f,969.607f,14.668f,972.060f,14.668f,976.966f,
            18.919f,881.299f,17.502f,883.752f,18.919f,886.205f,17.502f,888.658f,18.919f,891.111f,
            17.502f,893.564f,18.919f,896.017f,17.502f,898.470f,18.919f,900.923f,17.502f,903.376f,
            18.919f,905.829f,17.502f,908.282f,18.919f,910.735f,17.502f,913.188f,17.502f,918.094f,
            18.919f,920.547f,17.502f,923.000f,18.919f,925.453f,17.502f,927.906f,18.919f,930.359f,
            17.502f,932.812f,18.919f,935.265f,17.502f,937.718f,18.919f,940.171f,17.502f,942.624f,
            18.919f,945.077f,17.502f,947.530f,18.919f,949.983f,17.502f,952.436f,17.502f,957.342f,
            18.919f,959.795f,17.502f,962.248f,18.919f,964.701f,17.502f,967.154f,18.919f,969.607f,
            17.502f,972.060f,18.919f,974.513f,17.502f,976.966f,21.753f,881.299f,20.336f,883.752f,
            21.753f,886.205f,20.336f,888.658f,21.753f,891.111f,20.336f,893.564f,21.753f,896.017f,
            21.753f,900.923f,20.336f,903.376f,21.753f,905.829f,20.336f,908.282f,21.753f,910.735f,
            20.336f,913.188f,21.753f,915.641f,20.336f,918.094f,21.753f,920.547f,20.336f,923.000f,
            21.753f,925.453f,20.336f,927.906f,21.753f,930.359f,20.336f,932.812f,21.753f,935.265f,
            21.753f,940.171f,20.336f,942.624f,21.753f,945.077f,20.336f,947.530f,21.753f,949.983f,
            20.336f,952.436f,21.753f,954.889f,20.336f,957.342f,21.753f,959.795f,20.336f,962.248f,
            21.753f,964.701f,20.336f,967.154f,21.753f,969.607f,20.336f,972.060f,21.753f,974.513f,
            24.587f,876.393f,23.170f,878.846f,24.587f,881.299f,23.170f,883.752f,24.587f,886.205f,
            23.170f,888.658f,24.587f,891.111f,23.170f,893.564f,24.587f,896.017f,23.170f,898.470f,
            24.587f,900.923f,23.170f,903.376f,24.587f,905.829f,23.170f,908.282f,24.587f,910.735f,
            24.587f,915.641f,23.170f,918.094f,24.587f,920.547f,23.170f,923.000f,24.587f,925.453f,
            23.170f,927.906f,24.587f,930.359f,23.170f,932.812f,24.587f,935.265f,23.170f,937.718f,
            24.587f,940.171f,23.170f,942.624f,24.587f,945.077f,23.170f,947.530f,24.587f,949.983f,
            23.170f,952.436f,23.170f,957.342f,24.587f,959.795f,23.170f,962.248f,24.587f,964.701f,
            23.170f,967.154f,24.587f,969.607f,23.170f,972.060f,24.587f,974.513f,23.170f,976.966f,
            27.421f,876.393f,26.004f,878.846f,27.421f,881.299f,26.004f,883.752f,27.421f,886.205f,
            26.004f,888.658f,26.004f,893.564f,27.421f,896.017f,26.004f,898.470f,27.421f,900.923f,
            26.004f,903.376f,27.421f,905.829f,26.004f,908.282f,27.421f,910.735f,26.004f,913.188f,
            27.421f,915.641f,26.004f,918.094f,27.421f,920.547f,26.004f,923.000f,27.421f,925.453f,
            26.004f,927.906f,26.004f,932.812f,27.421f,935.265f,26.004f,937.718f,27.421f,940.171f,
            26.004f,942.624f,27.421f,945.077f,26.004f,947.530f,27.421f,949.983f,26.004f,952.436f,
            27.421f,954.889f,26.004f,957.342f,27.421f,959.795f,26.004f,962.248f,27.421f,964.701f,
            26.004f,967.154f,27.421f,969.607f,27.421f,974.513f,26.004f,976.966f,30.255f,866.581f,
            30.255f,871.487f,28.838f,873.940f,30.255f,876.393f,28.838f,878.846f,30.255f,881.299f,
            28.838f,883.752f,30.255f,886.205f,28.838f,888.658f,30.255f,891.111f,28.838f,893.564f,
            30.255f,896.017f,28.838f,898.470f,28.838f,903.376f,30.255f,905.829f,28.838f,908.282f,
            30.255f,910.735f,28.838f,913.188f,30.255f,915.641f,28.838f,918.094f,30.255f,920.547f,
            28.838f,923.000f,30.255f,925.453f,28.838f,927.906f,30.255f,930.359f,28.838f,932.812f,
            30.255f,935.265f,28.838f,937.718f,28.838f,942.624f,30.255f,945.077f,28.838f,947.530f,
            30.255f,949.983f,28.838f,952.436f,30.255f,954.889f,28.838f,957.342f,30.255f,959.795f,
            28.838f,962.248f,30.255f,964.701f,28.838f,967.154f,30.255f,969.607f,28.838f,972.060f,
            30.255f,974.513f,28.838f,976.966f,33.089f,861.675f,31.672f,864.128f,33.089f,866.581f,
            31.672f,869.034f,33.089f,871.487f,31.672f,873.940f,33.089f,876.393f,31.672f,878.846f,
            33.089f,881.299f,31.672f,883.752f,33.089f,886.205f,31.672f,888.658f,33.089f,891.111f,
            31.672f,893.564f,33.089f,896.017f,31.672f,898.470f,31.672f,903.376f,33.089f,905.829f,
            31.672f,908.282f,33.089f,910.735f,31.672f,913.188f,33.089f,915.641f,31.672f,918.094f,
            33.089f,920.547f,31.672f,923.000f,33.089f,925.453f,31.672f,927.906f,33.089f,930.359f,
            31.672f,932.812f,33.089f,935.265f,31.672f,937.718f,31.672f,942.624f,33.089f,945.077f,
            31.672f,947.530f,33.089f,949.983f,31.672f,952.436f,33.089f,954.889f,31.672f,957.342f,
            33.089f,959.795f,31.672f,962.248f,33.089f,964.701f,31.672f,967.154f,33.089f,969.607f,
            31.672f,972.060f,33.089f,974.513f,31.672f,976.966f,35.923f,866.581f,34.506f,869.034f,
            35.923f,871.487f,34.506f,873.940f,35.923f,876.393f,34.506f,878.846f,35.923f,881.299f,
            34.506f,883.752f,35.923f,886.205f,34.506f,888.658f,35.923f,891.111f,34.506f,893.564f,
            35.923f,896.017f,34.506f,898.470f,35.923f,900.923f,34.506f,903.376f,34.506f,908.282f,
            35.923f,910.735f,34.506f,913.188f,35.923f,915.641f,34.506f,918.094f,35.923f,920.547f,
            34.506f,923.000f,35.923f,925.453f,34.506f,927.906f,35.923f,930.359f,34.506f,932.812f,
            35.923f,935.265f,34.506f,937.718f,35.923f,940.171f,34.506f,942.624f,34.506f,947.530f,
            35.923f,949.983f,34.506f,952.436f,35.923f,954.889f,34.506f,957.342f,35.923f,959.795f,
            34.506f,962.248f,35.923f,964.701f,34.506f,967.154f,35.923f,969.607f,34.506f,972.060f,
            35.923f,974.513f,34.506f,976.966f,37.340f,869.034f,38.757f,871.487f,38.757f,876.393f,
            37.340f,878.846f,38.757f,881.299f,37.340f,883.752f,38.757f,886.205f,37.340f,888.658f,
            38.757f,891.111f,37.340f,893.564f,38.757f,896.017f,37.340f,898.470f,38.757f,900.923f,
            37.340f,903.376f,38.757f,905.829f,37.340f,908.282f,38.757f,910.735f,38.757f,915.641f,
            37.340f,918.094f,38.757f,920.547f,37.340f,923.000f,38.757f,925.453f,37.340f,927.906f,
            38.757f,930.359f,37.340f,932.812f,38.757f,935.265f,37.340f,937.718f,38.757f,940.171f,
            37.340f,942.624f,38.757f,945.077f,37.340f,947.530f,38.757f,949.983f,37.340f,952.436f,
            37.340f,957.342f,38.757f,959.795f,37.340f,962.248f,38.757f,964.701f,37.340f,967.154f,
            38.757f,969.607f,37.340f,972.060f,38.757f,974.513f,37.340f,976.966f,40.174f,873.940f,
            41.591f,876.393f,40.174f,878.846f,41.591f,881.299f,40.174f,883.752f,41.591f,886.205f,
            41.591f,891.111f,40.174f,893.564f,41.591f,896.017f,40.174f,898.470f,41.591f,900.923f,
            40.174f,903.376f,41.591f,905.829f,40.174f,908.282f,41.591f,910.735f,40.174f,913.188f,
            41.591f,915.641f,40.174f,918.094f,41.591f,920.547f,40.174f,923.000f,41.591f,925.453f,
            41.591f,930.359f,40.174f,932.812f,41.591f,935.265f,40.174f,937.718f,41.591f,940.171f,
            40.174f,942.624f,41.591f,945.077f,40.174f,947.530f,41.591f,949.983f,40.174f,952.436f,
            41.591f,954.889f,40.174f,957.342f,41.591f,959.795f,40.174f,962.248f,41.591f,964.701f,
            41.591f,969.607f,40.174f,972.060f,41.591f,974.513f,40.174f,976.966f,43.008f,878.846f,
            44.425f,881.299f,43.008f,883.752f,44.425f,886.205f,43.008f,888.658f,44.425f,891.111f,
            43.008f,893.564f,44.425f,896.017f,43.008f,898.470f,44.425f,900.923f,43.008f,903.376f,
            44.425f,905.829f,44.425f,910.735f,43.008f,913.188f,44.425f,915.641f,43.008f,918.094f,
            44.425f,920.547f,43.008f,923.000f,44.425f,925.453f,43.008f,927.906f,44.425f,930.359f,
            43.008f,932.812f,44.425f,935.265f,43.008f,937.718f,44.425f,940.171f,43.008f,942.624f,
            44.425f,945.077f,43.008f,962.248f,43.008f,967.154f,44.425f,969.607f,43.008f,972.060f,
            44.425f,974.513f,43.008f,976.966f,45.842f,883.752f,47.259f,886.205f,45.842f,888.658f,
            47.259f,891.111f,45.842f,893.564f,47.259f,896.017f,45.842f,898.470f,47.259f,900.923f,
            45.842f,903.376f,45.842f,908.282f,47.259f,910.735f,45.842f,913.188f,47.259f,915.641f,
            45.842f,918.094f,47.259f,920.547f,45.842f,923.000f,47.259f,925.453f,45.842f,927.906f,
            47.259f,930.359f,45.842f,932.812f,47.259f,935.265f,45.842f,937.718f,47.259f,940.171f,
            45.842f,942.624f,45.842f,972.060f,45.842f,976.966f,48.676f,888.658f,50.093f,891.111f,
            48.676f,893.564f,50.093f,896.017f,48.676f,898.470f,50.093f,900.923f,48.676f,903.376f,
            50.093f,905.829f,48.676f,908.282f,50.093f,910.735f,48.676f,913.188f,50.093f,915.641f,
            48.676f,918.094f,50.093f,920.547f,50.093f,925.453f,48.676f,927.906f,50.093f,930.359f,
            48.676f,932.812f,50.093f,935.265f,48.676f,937.718f,48.676f,972.060f,50.093f,974.513f,
            48.676f,976.966f,51.510f,893.564f,52.927f,896.017f,51.510f,898.470f,52.927f,900.923f,
            51.510f,903.376f,52.927f,905.829f,52.927f,910.735f,51.510f,913.188f,52.927f,915.641f,
            51.510f,918.094f,52.927f,920.547f,51.510f,923.000f,52.927f,925.453f,51.510f,927.906f,
            52.927f,930.359f,51.510f,932.812f,52.927f,935.265f,51.510f,937.718f,51.510f,976.966f,
            54.344f,898.470f,55.761f,900.923f,55.761f,905.829f,54.344f,908.282f,55.761f,910.735f,
            54.344f,913.188f,55.761f,915.641f,54.344f,918.094f,55.761f,920.547f,54.344f,923.000f,
            55.761f,925.453f,54.344f,927.906f,55.761f,930.359f,54.344f,932.812f,55.761f,935.265f,
            54.344f,976.966f,57.178f,903.376f,58.595f,905.829f,58.595f,910.735f,57.178f,913.188f,
            58.595f,915.641f,57.178f,918.094f,58.595f,920.547f,57.178f,923.000f,58.595f,925.453f,
            57.178f,927.906f,58.595f,930.359f,57.178f,932.812f,60.012f,908.282f,61.429f,910.735f,
            60.012f,913.188f,61.429f,915.641f,60.012f,918.094f,60.012f,923.000f,61.429f,925.453f,
            60.012f,927.906f,61.429f,930.359f,60.012f,932.812f,62.846f,913.188f,64.263f,915.641f,
            62.846f,918.094f,64.263f,920.547f,62.846f,923.000f,64.263f,925.453f,62.846f,927.906f,
            64.263f,930.359f,62.846f,932.812f,65.680f,918.094f,65.680f,923.000f,67.097f,925.453f,
            65.680f,927.906f,67.097f,930.359f,65.680f,932.812f,68.514f,923.000f,69.931f,925.453f,
            68.514f,927.906f,69.931f,930.359f,68.514f,932.812f,71.348f,927.906f,72.765f,930.359f,
            71.348f,932.812f,72.765f,935.265f,74.182f,932.812f,77.016f,937.718f,-32.876f,886.218f,
            34.580f,857.992f,50.876f,886.218f,-16.580f,857.992f,-65.469f,942.670f,83.469f,942.670f,
            -49.173f,914.444f,67.173f,914.444f,53.815f,979.920f,61.963f,979.920f,49.741f,979.920f,
            37.519f,979.920f,21.222f,979.920f,-11.370f,979.920f,-35.815f,979.920f,-27.667f,979.920f,
            -43.963f,979.920f,4.926f,979.920f,
        };
        static readonly int[] Cells={
            462,120,119,120,462,121,118,462,119,464,116,115,114,464,115,464,114,113,
            363,59,58,59,363,60,69,359,70,359,69,68,465,112,111,112,465,113,
            465,464,113,1444,1488,1445,1166,1202,1203,363,61,60,362,61,363,61,362,62,
            362,63,62,63,361,64,361,63,362,296,314,297,298,283,297,283,298,284,
            338,339,316,48,47,492,35,1759,585,36,564,37,564,36,585,38,548,39,
            259,258,13,439,440,419,1530,1529,1571,1130,1167,1131,1167,1130,1166,1166,1165,1202,
            1130,1165,1166,1671,1692,1693,476,450,475,451,450,476,450,451,428,100,1767,1710,
            950,912,911,1369,1411,1370,1336,1337,1297,361,65,64,65,361,66,314,315,297,
            298,315,316,315,298,297,359,71,70,282,296,297,283,282,297,546,372,532,
            372,371,532,373,372,546,344,343,370,371,344,370,320,342,343,511,371,370,
            371,511,532,339,364,365,364,339,338,364,338,363,364,363,58,57,364,58,
            168,156,167,823,822,863,978,940,977,493,48,492,498,493,492,493,498,494,
            48,493,49,534,535,521,570,552,551,564,565,37,767,813,768,35,584,585,
            495,47,46,259,232,258,190,209,210,209,190,208,191,190,210,404,420,421,
            440,420,419,420,403,419,403,420,404,405,404,421,116,463,117,464,463,116,
            463,439,462,440,463,464,463,440,439,463,118,117,118,463,462,449,450,428,
            449,474,475,450,449,475,391,405,392,405,391,404,403,391,390,391,403,404,
            444,445,423,446,471,447,103,468,104,443,444,423,443,468,444,468,443,467,
            466,110,109,110,466,111,466,465,111,1399,1444,1445,1399,1400,1357,1531,1530,1571,
            1317,1358,1318,1358,1317,1357,1400,1358,1357,1358,1400,1359,1677,1678,1656,1676,1677,1656,
            1677,1676,142,141,1677,142,1422,151,150,1618,1649,1650,1541,1581,1582,1671,1691,1692,
            477,451,476,477,478,452,451,477,452,1671,1672,1647,1672,1671,1693,1666,1641,1665,
            1667,1666,1687,479,1672,1693,1672,479,1649,479,478,1650,1649,479,1650,480,1692,1709,
            1692,480,1693,480,479,1693,434,457,458,482,483,456,483,457,456,1741,483,482,
            1758,1757,130,431,432,413,432,431,454,429,451,452,451,429,428,429,410,428,
            410,429,411,472,473,447,471,472,447,472,471,1674,1165,1129,1128,1129,1165,1130,
            979,978,1015,949,950,911,987,949,986,694,738,695,737,738,694,1584,1544,1543,
            1411,1412,1370,1336,1335,1375,1335,1336,1297,1321,1360,1361,1240,1241,1203,1170,1133,1169,
            1210,1247,1248,1249,1210,1248,1210,1249,1211,358,71,359,71,358,72,337,338,316,
            315,337,316,337,362,363,338,337,363,335,360,361,360,67,66,361,360,66,
            360,335,359,67,360,68,360,359,68,298,299,284,319,342,320,319,318,341,
            342,319,341,340,339,365,366,340,365,340,366,341,318,340,341,521,522,41,
            522,42,41,545,546,532,540,527,539,346,372,373,346,323,322,302,321,322,
            321,302,320,321,320,343,344,321,343,372,345,371,345,344,371,345,346,322,
            346,345,372,321,345,322,345,321,344,301,302,286,302,301,320,301,319,320,
            342,369,343,343,369,370,498,369,494,368,342,341,369,368,494,368,369,342,
            510,511,503,497,498,492,53,366,365,54,53,365,55,54,365,364,55,365,
            251,252,226,247,931,930,931,892,930,890,248,930,248,247,930,894,895,855,
            895,856,855,815,856,816,824,823,863,493,490,49,490,493,494,368,490,494,
            258,14,13,40,521,41,40,534,521,535,550,551,534,550,535,570,571,552,
            540,556,557,595,571,594,620,621,594,621,595,594,621,652,622,652,621,620,
            625,599,598,655,694,695,734,779,780,779,825,780,824,779,823,779,824,825,
            589,567,566,31,30,718,717,30,29,30,717,718,547,548,38,547,38,37,
            565,547,37,547,565,566,586,564,585,588,589,566,772,817,773,891,890,930,
            892,891,930,767,766,811,813,769,768,853,891,892,891,853,852,852,812,811,
            812,854,813,812,767,811,767,812,813,853,812,852,812,853,854,717,763,718,
            763,719,718,763,764,719,764,763,808,31,676,32,584,610,611,610,34,609,
            610,584,35,34,610,35,518,508,517,508,518,519,543,529,542,499,45,44,
            495,500,501,500,45,499,500,495,46,45,500,46,516,506,515,506,516,517,
            12,259,13,12,11,259,260,9,8,10,260,259,11,10,259,10,9,260,
            232,231,258,230,231,208,231,209,208,209,231,232,260,233,259,233,232,259,
            209,233,210,233,209,232,228,229,206,207,230,208,229,207,206,207,229,230,
            253,26,25,26,253,27,253,252,27,191,175,190,163,175,176,175,191,176,
            207,188,206,175,174,190,265,1422,238,214,265,238,264,0,153,441,420,440,
            465,441,464,441,440,464,420,441,421,466,441,465,422,405,421,422,443,423,
            125,488,126,488,125,124,488,487,126,489,461,488,462,489,121,489,122,121,
            489,123,122,489,488,124,123,489,124,439,438,462,489,438,461,438,489,462,
            474,1621,475,473,1622,474,427,449,428,410,427,428,380,391,392,391,380,379,
            406,422,423,422,406,405,405,406,392,407,425,408,425,446,447,406,393,392,
            393,406,407,469,445,444,468,469,444,102,1768,469,469,468,103,445,470,446,
            470,471,446,471,470,1710,469,470,445,470,469,102,470,102,101,1710,470,101,
            108,107,467,108,466,109,466,108,467,107,106,467,106,468,467,443,442,467,
            442,466,467,442,422,421,422,442,443,441,442,421,442,441,466,1446,1399,1445,
            1399,1446,1400,1530,1489,1488,1488,1489,1445,1531,1489,1530,987,1023,1024,1023,1059,1024,
            1023,987,986,1655,1676,1656,1568,1607,1569,978,1014,1015,181,168,167,246,247,222,
            1444,1443,1488,1278,1317,1318,1278,1316,1317,1278,1277,1316,1277,1278,1240,1363,1364,1325,
            1364,1363,1406,1364,1365,1325,1619,1618,1650,1688,1667,1687,1667,1688,1689,1739,1730,1729,
            1582,1583,1543,1583,1584,1543,1581,1583,1582,1584,1583,476,1583,477,476,477,1620,478,
            478,1620,1650,1620,1583,1581,1583,1620,477,1619,1620,1581,1620,1619,1650,1572,1531,1571,
            1609,1572,1571,1572,1609,1610,1612,1613,1574,457,433,456,433,457,434,455,482,456,
            433,455,456,455,433,432,455,432,454,1738,1739,1729,484,483,1752,483,484,457,
            457,484,458,1757,131,130,1754,131,1757,483,1747,1752,1741,1747,483,1747,1746,1752,
            129,1758,130,214,215,194,239,215,238,215,214,238,397,412,413,412,397,411,
            412,431,413,396,397,384,397,396,411,396,410,411,398,397,413,396,395,410,
            478,453,452,479,453,478,431,453,454,453,480,454,480,453,479,430,429,452,
            453,430,452,430,453,431,412,430,431,429,430,411,430,412,411,1510,1511,1466,
            1511,96,95,1511,1467,1466,1467,1511,95,1626,98,97,1593,1626,97,1093,1130,1131,
            1093,1129,1130,1093,1092,1129,910,909,911,912,910,911,830,829,871,984,983,1021,
            1020,1057,1021,983,1020,1021,949,948,986,988,987,989,988,949,987,949,988,950,
            951,988,989,988,951,950,603,604,581,735,734,780,738,783,739,783,738,737,
            872,831,871,831,830,871,696,738,739,738,696,695,559,543,542,543,559,544,
            832,831,872,1585,476,475,1585,1584,476,1415,1372,1414,1372,1415,1373,1376,1336,1375,
            1460,1461,1414,1461,1415,1414,1505,1506,1462,1505,1460,1504,1547,1505,1504,1505,1547,1506,
            1461,1505,1462,1505,1461,1460,1290,1252,1289,1330,1290,1289,1330,1291,1290,1330,1331,1291,
            1246,1245,1283,1245,1246,1247,1284,1246,1283,1247,1246,1248,1284,1322,1323,1323,1322,1361,
            1322,1321,1361,1322,1284,1283,1324,1284,1323,1363,1324,1323,1324,1363,1325,1358,1319,1318,
            1319,1280,1318,1319,1358,1359,1360,1319,1359,1204,1167,1166,1204,1166,1203,1241,1204,1203,
            1170,1207,1208,1207,1245,1208,1282,1322,1283,1322,1282,1321,1171,1133,1170,1172,1171,1208,
            1171,1170,1208,1061,1025,1024,1100,1136,1101,1285,1324,1325,1324,1285,1284,1328,1287,1327,
            1174,1210,1211,1175,1174,1211,1212,1251,1213,1249,1212,1211,1212,1250,1251,1250,1212,1249,
            1137,1136,1173,1174,1137,1173,1137,1174,1175,1136,1137,1101,1176,1175,1211,1176,1212,1213,
            1212,1176,1211,1337,1298,1297,1298,1337,1299,358,73,72,312,311,333,294,311,312,
            334,312,333,335,334,359,334,358,359,358,334,333,313,314,296,334,313,312,
            313,335,314,313,334,335,303,302,322,323,303,322,336,315,314,336,337,315,
            336,335,361,335,336,314,336,361,362,337,336,362,317,298,316,317,299,298,
            299,317,318,339,317,316,340,317,339,317,340,318,271,282,283,505,499,44,
            505,506,499,506,505,515,522,512,42,512,513,42,545,561,546,561,545,544,
            529,541,542,540,541,527,541,557,542,541,540,557,299,285,284,285,301,286,
            50,367,51,367,368,341,366,367,341,367,366,51,508,509,501,509,510,503,
            509,508,519,510,509,519,496,497,492,47,496,492,495,496,47,511,504,503,
            497,504,498,504,497,503,504,511,370,369,504,370,504,369,498,497,502,503,
            502,495,501,502,509,503,509,502,501,502,496,495,496,502,497,51,1763,366,
            53,52,366,56,364,57,56,55,364,200,201,183,201,200,222,249,248,890,
            249,250,224,931,932,892,894,932,933,854,814,813,814,856,815,814,769,813,
            769,814,815,814,854,855,856,814,855,896,897,895,894,896,895,856,857,816,
            857,817,816,858,857,897,783,782,828,782,783,737,491,490,368,491,367,50,
            367,491,368,491,50,49,490,491,49,23,22,255,24,254,25,254,253,25,
            253,254,228,229,254,255,254,229,228,254,23,255,23,254,24,22,21,255,
            16,15,258,15,14,258,533,550,534,548,533,39,533,40,39,40,533,534,
            575,556,574,525,538,539,538,525,537,556,555,574,555,554,574,555,556,540,
            555,538,554,555,540,539,538,555,539,595,572,571,571,572,552,652,653,622,
            625,626,599,625,597,624,597,623,624,597,625,598,575,597,598,597,596,623,
            621,596,595,596,621,622,623,596,622,775,819,820,774,775,730,819,774,773,
            774,819,775,821,775,820,861,821,820,821,861,822,549,533,548,533,549,550,
            547,549,548,569,570,551,689,649,688,643,612,611,612,584,611,584,612,585,
            612,586,585,586,587,564,587,588,566,565,587,566,587,565,564,644,612,643,
            684,644,643,644,684,645,771,772,726,772,771,817,817,771,816,771,815,816,
            850,851,852,851,891,852,891,851,890,851,249,890,249,851,850,766,765,811,
            722,767,768,722,766,767,723,722,768,766,722,721,893,894,855,893,853,892,
            932,893,892,893,932,894,854,893,855,853,893,854,724,723,768,769,724,768,
            675,31,718,675,676,31,719,675,718,720,766,721,720,765,766,643,642,682,
            642,643,611,681,725,682,681,680,723,724,681,723,681,724,725,642,681,682,
            681,642,680,680,679,723,679,678,721,722,679,721,679,722,723,516,528,517,
            528,518,517,528,516,527,518,528,529,541,528,527,528,541,529,520,510,519,
            545,531,544,531,543,544,531,545,532,520,531,532,507,508,501,506,507,499,
            500,507,501,507,500,499,508,507,517,507,506,517,17,257,18,257,231,230,
            231,257,258,257,16,258,257,17,16,188,187,206,187,188,173,205,228,206,
            187,205,206,204,205,186,205,187,186,204,225,226,250,225,224,225,251,226,
            225,250,251,183,170,169,170,157,169,157,170,158,170,159,158,159,170,171,
            252,227,226,253,227,252,227,204,226,227,205,204,227,253,228,205,227,228,
            173,162,161,174,162,173,174,189,190,190,189,208,188,189,173,189,174,173,
            189,207,208,189,188,207,237,214,194,265,237,264,237,265,214,211,191,210,
            262,4,3,262,5,4,151,1760,1422,265,152,1422,152,264,153,152,265,264,
            403,402,419,402,417,437,402,403,390,487,127,126,127,1764,487,487,486,128,
            486,129,128,129,486,1758,461,460,488,460,487,488,460,461,437,1621,1587,475,
            1587,1621,1588,1545,1546,1504,1546,1547,1504,1547,1546,1588,1546,1587,1588,1547,1548,1506,
            1548,1547,1588,1621,1589,1588,1589,1548,1588,1589,1621,474,1622,1589,474,1589,1622,1590,
            409,427,410,395,409,410,427,448,449,473,448,447,448,473,474,449,448,474,
            425,426,408,426,409,408,409,426,427,426,448,427,426,425,447,448,426,447,
            445,424,423,424,425,407,424,445,446,425,424,446,424,406,423,406,424,407,
            394,382,381,393,394,381,394,407,408,394,393,407,409,394,408,394,409,395,
            394,395,383,382,394,383,357,358,333,73,357,74,357,73,358,468,105,104,
            106,105,468,1667,1668,1643,1668,1667,1689,1645,1646,1614,1646,1615,1614,1400,1401,1359,
            1446,1401,1400,1362,1405,1406,1363,1362,1406,1362,1323,1361,1362,1363,1323,1618,1648,1649,
            1672,1648,1647,1648,1672,1649,1447,1401,1446,1057,1022,1021,1023,1022,1059,1679,1658,1678,
            1655,1654,1676,1654,143,142,1676,1654,142,1016,979,1015,1127,1163,1128,1013,978,977,
            1013,1014,978,898,858,897,1085,1047,1084,180,179,196,179,180,167,180,181,167,
            968,931,247,246,968,247,219,244,220,1530,1487,1529,1487,1530,1488,1443,1487,1488,
            1528,1568,1569,1529,1528,1569,1397,1443,1444,1443,1397,1442,1239,1240,1203,1202,1239,1203,
            1239,1277,1240,1542,1582,1543,1542,1541,1582,1541,1542,1540,1407,1365,1364,1407,1453,1408,
            1407,1364,1406,1405,1452,1406,1453,1454,1408,1369,1368,1411,1365,1366,1327,1407,1366,1365,
            1409,1366,1408,1366,1407,1408,1368,1410,1411,1410,1368,1409,1722,1707,1721,1688,1704,1705,
            1704,1688,1687,1706,1690,1689,1688,1706,1689,1706,1688,1705,1706,1707,1690,1730,1731,1721,
            1731,1730,1739,1568,1606,1607,1638,1606,1637,1606,1638,1607,1685,1666,1665,1533,1573,1574,
            1572,1573,1531,1607,1570,1569,1570,1609,1571,1529,1570,1571,1570,1529,1569,1610,1640,1641,
            1641,1640,1665,1609,1640,1610,1642,1641,1643,1642,1610,1641,1612,1642,1643,1611,1572,1610,
            1611,1612,1574,1642,1611,1610,1611,1642,1612,1573,1611,1574,1611,1573,1572,1644,1612,1643,
            1644,1645,1614,1668,1644,1643,1644,1668,1645,1613,1644,1614,1612,1644,1613,414,433,434,
            414,398,413,398,414,399,432,414,413,433,414,432,455,481,482,481,480,1709,
            480,481,454,481,455,454,391,378,390,378,391,379,397,385,384,1758,1756,1757,
            1754,132,131,1738,1745,1739,1746,1751,1752,1560,1598,1599,1598,1560,1559,1512,149,148,
            215,195,194,179,195,196,195,178,194,195,179,178,99,1769,1675,1694,1675,1674,
            471,1694,1674,1694,471,1710,100,1694,1710,1675,1694,100,472,1673,473,1673,472,1674,
            1675,1673,1674,1624,1651,1625,1624,1591,1590,1553,96,1511,1593,1553,1552,1510,1553,1511,
            1553,1510,1552,96,1770,1553,1553,1593,97,1652,1626,1625,1651,1652,1625,99,1652,1675,
            1652,99,98,1626,1652,98,985,1023,986,985,984,1021,1022,985,1021,985,1022,1023,
            948,985,986,985,948,984,1092,1056,1055,1020,1056,1057,1093,1056,1092,1025,1026,989,
            1026,1025,1063,873,872,912,951,913,950,950,913,912,913,873,912,873,913,914,
            990,991,953,990,951,989,1026,990,989,990,1026,991,846,847,801,796,752,751,
            375,374,632,604,374,373,736,737,694,735,736,692,784,783,828,785,784,830,
            829,784,828,784,829,830,784,785,739,783,784,739,580,602,581,602,603,581,
            603,602,628,602,601,628,785,740,739,696,740,697,740,696,739,557,558,542,
            558,559,542,579,602,580,601,579,600,602,579,601,743,742,787,786,785,830,
            786,832,787,831,786,830,832,786,831,1335,1334,1375,1334,1333,1373,1334,1335,1295,
            1333,1334,1295,1415,1374,1373,1334,1374,1375,1374,1334,1373,1371,1369,1370,1412,1413,1370,
            1372,1413,1414,1413,1371,1370,1371,1413,1372,1545,1502,1544,1459,1460,1414,1458,1459,1412,
            1413,1459,1414,1459,1413,1412,1506,1507,1462,1509,1510,1466,1510,1551,1552,1551,1591,1552,
            1509,1551,1510,1551,1509,1508,1251,1214,1213,1252,1214,1251,1404,1362,1361,1362,1404,1405,
            1320,1360,1321,1320,1319,1360,1319,1320,1280,1282,1320,1321,1167,1168,1169,1204,1168,1167,
            1279,1241,1240,1279,1242,1241,1278,1279,1240,1242,1279,1280,1280,1279,1318,1279,1278,1318,
            1244,1282,1283,1245,1244,1283,1244,1207,1243,1207,1244,1245,1171,1134,1133,1059,1060,1024,
            1060,1061,1024,1061,1060,1098,1096,1060,1059,1062,1061,1098,1062,1100,1063,1025,1062,1063,
            1061,1062,1025,1058,1096,1059,1022,1058,1059,1058,1022,1057,1096,1058,1095,1132,1096,1095,
            1133,1132,1169,1132,1095,1131,1287,1326,1327,1326,1285,1325,1326,1365,1327,1365,1326,1325,
            1172,1209,1173,1209,1174,1173,1174,1209,1210,1210,1209,1247,1209,1172,1208,1286,1249,1248,
            1286,1250,1249,1285,1286,1248,1250,1286,1287,1286,1326,1287,1326,1286,1285,1252,1288,1289,
            1288,1250,1287,1288,1328,1289,1328,1288,1287,1288,1252,1251,1250,1288,1251,94,1421,95,
            1421,1467,95,1296,1335,1297,1335,1296,1295,1261,1298,1299,1298,1261,1260,1261,1262,1260,
            349,326,306,326,349,377,324,325,305,325,290,305,290,325,306,325,349,306,
            325,324,348,349,325,348,288,277,276,324,304,323,304,324,305,304,303,323,
            288,304,305,304,288,303,326,327,306,43,1765,505,505,43,513,513,43,42,
            523,512,522,537,523,536,523,522,521,505,514,515,514,505,513,559,560,544,
            560,561,544,561,560,580,560,579,580,562,580,581,562,561,580,561,562,546,
            562,373,546,604,562,581,562,604,373,300,285,299,285,300,301,300,299,318,
            319,300,318,301,300,319,285,272,284,278,279,266,164,163,176,165,164,176,
            179,166,178,154,166,167,166,179,167,182,200,183,168,182,169,182,183,169,
            181,182,168,221,246,222,200,221,222,223,202,201,223,201,222,202,223,224,
            247,223,222,248,223,247,223,249,224,249,223,248,763,762,808,762,763,717,
            250,807,251,807,806,251,807,250,808,762,807,808,807,762,806,806,760,251,
            250,809,808,249,809,250,809,249,850,809,764,808,940,939,977,901,862,861,
            822,862,863,861,862,822,899,898,937,898,899,858,865,826,825,824,865,825,
            945,906,905,906,945,907,947,948,909,908,947,909,947,908,907,948,947,984,
            782,781,826,781,735,780,825,781,780,826,781,825,781,782,737,736,781,737,
            781,736,735,553,537,536,553,538,537,552,553,536,538,553,554,572,553,552,
            553,572,554,655,693,694,693,653,692,736,693,692,693,736,694,654,655,624,
            653,654,622,654,623,622,623,654,624,654,693,655,693,654,653,626,627,599,
            627,600,599,627,601,600,601,627,628,696,657,695,657,696,697,596,573,595,
            573,572,595,573,575,574,554,573,574,572,573,554,819,859,820,899,859,858,
            728,772,773,774,728,773,777,822,823,777,821,822,651,652,620,571,593,594,
            593,571,570,569,593,570,568,549,567,568,569,551,550,568,551,549,568,550,
            683,643,682,683,684,643,725,683,682,683,725,726,614,644,645,590,567,589,
            612,613,586,644,613,612,614,613,644,613,614,588,613,587,586,587,613,588,
            770,769,815,771,770,815,770,771,726,770,724,769,725,770,726,724,770,725,
            765,810,811,810,809,850,810,765,764,809,810,764,677,720,721,678,677,721,
            675,677,676,34,33,609,33,639,609,676,638,32,638,33,32,33,638,639,
            639,638,678,677,638,676,638,677,678,642,641,680,641,642,611,610,641,611,
            641,610,609,543,530,529,531,530,543,530,518,529,530,531,520,518,530,519,
            530,520,519,18,256,19,257,256,18,256,257,230,256,20,19,256,229,255,
            229,256,230,21,256,255,256,21,20,172,171,186,187,172,186,172,187,173,
            203,225,204,203,204,186,203,202,224,225,203,224,184,170,183,201,184,183,
            202,184,201,191,192,176,192,193,176,193,192,212,192,211,212,211,192,191,
            213,193,212,213,237,194,178,213,194,193,213,178,237,236,264,236,213,212,
            213,236,237,5,261,6,262,261,5,261,7,6,261,260,8,7,261,8,
            435,434,458,400,387,399,400,416,417,402,418,419,418,402,437,418,439,419,
            418,438,439,461,418,437,438,418,461,1546,1586,1587,1586,1585,475,1587,1586,475,
            1586,1546,1545,1585,1586,1584,1591,1550,1590,1550,1551,1508,1551,1550,1591,357,75,74,
            75,357,76,311,332,333,332,357,333,1669,1668,1689,1690,1669,1689,1669,1690,1691,
            1668,1669,1645,1401,1402,1359,1402,1360,1359,1404,1402,1403,1617,1648,1618,1580,1619,1581,
            1580,1581,1541,1580,1541,1540,1539,1580,1540,1447,1491,1492,1534,1491,1533,1491,1534,1492,
            1613,1575,1574,1575,1613,1614,1615,1575,1614,1679,1695,1696,1695,1677,141,1677,1695,1678,
            1695,1679,1678,140,1695,141,1695,140,1696,1654,1653,143,143,1761,1653,1653,1628,144,
            1600,1560,1599,1600,1631,1601,1631,1600,1599,1634,1658,1659,1480,1481,1436,1052,1014,1051,
            1016,1052,1053,1014,1052,1015,1052,1016,1015,1127,1126,1163,935,896,934,973,935,934,
            896,935,897,935,898,897,976,1013,977,974,936,973,975,936,974,936,975,937,
            936,935,973,898,936,937,935,936,898,180,197,181,197,180,196,968,969,931,
            932,969,933,969,932,931,1395,1441,1442,1487,1486,1485,1486,1487,1443,1486,1441,1485,
            1486,1443,1442,1441,1486,1442,1399,1398,1444,1398,1397,1444,1398,1399,1357,1397,1398,1355,
            1315,1354,1355,1317,1356,1357,1356,1315,1355,1356,1398,1357,1398,1356,1355,1316,1356,1317,
            1315,1356,1316,1544,1500,1543,1500,1542,1543,1542,1500,1499,1497,1539,1540,1329,1368,1369,
            1330,1329,1369,1329,1330,1289,1328,1329,1289,1454,1455,1408,1455,1409,1408,1455,1410,1409,
            1455,1454,1499,1707,1720,1721,1720,1730,1721,1720,1706,1705,1706,1720,1707,1708,1722,1709,
            1708,1707,1722,1707,1708,1690,1692,1708,1709,1691,1708,1692,1690,1708,1691,1704,1718,1705,
            1737,1738,1729,1738,1737,1743,1737,1736,1743,1736,1742,1743,1732,1722,1721,1732,1731,1741,
            1731,1732,1721,1732,1741,482,481,1732,482,1722,1732,1709,1732,481,1709,1635,1634,1659,
            1686,1704,1687,1686,1685,1702,1666,1686,1687,1685,1686,1666,1640,1639,1665,1638,1608,1607,
            1608,1640,1609,1608,1570,1607,1570,1608,1609,1639,1608,1638,1608,1639,1640,414,415,399,
            415,400,399,400,415,416,415,414,434,435,415,434,415,435,416,398,386,397,
            386,385,397,1755,484,1752,1755,1756,484,1751,1755,1752,1755,1751,1754,1755,1754,1757,
            1756,1755,1757,485,1756,1758,1756,485,484,484,485,458,486,485,1758,1747,1740,1746,
            1740,1745,1746,1740,1747,1741,1745,1740,1739,1740,1731,1739,1731,1740,1741,1745,1750,1746,
            1750,1751,1746,1555,147,146,147,1554,148,1554,147,1555,1479,1480,1436,1478,1479,1434,
            149,1468,150,1512,1468,149,1468,1422,150,1623,1673,1651,1673,1623,473,1623,1622,473,
            1624,1623,1651,1622,1623,1590,1623,1624,1590,1592,1626,1593,1624,1592,1591,1591,1592,1552,
            1592,1593,1552,1626,1592,1625,1592,1624,1625,941,942,903,942,943,903,943,942,980,
            980,942,979,942,941,940,1054,1016,1053,1018,1054,1055,1090,1054,1053,1054,1090,1055,
            1100,1064,1063,1064,1100,1101,1027,1026,1063,1064,1027,1063,1027,1064,1065,1026,1027,991,
            833,832,872,873,833,872,927,965,928,927,888,887,888,927,928,708,707,751,
            633,375,632,799,800,754,795,750,749,707,750,751,750,796,751,750,795,796,
            374,605,632,605,374,604,347,346,373,374,347,373,346,347,323,347,324,323,
            324,347,348,347,375,348,347,374,375,605,631,632,629,603,628,659,629,628,
            740,698,697,742,741,787,741,740,785,741,786,787,786,741,785,698,741,742,
            741,698,740,556,576,557,576,558,557,575,576,556,576,575,598,699,698,742,
            698,699,697,1417,1376,1375,1374,1417,1375,1376,1417,1418,1332,1372,1373,1332,1371,1372,
            1371,1332,1331,1333,1332,1373,1332,1333,1293,1331,1332,1293,1503,1545,1504,1503,1502,1545,
            1460,1503,1504,1502,1503,1458,1459,1503,1460,1503,1459,1458,1338,1339,1299,1337,1338,1299,
            1338,1337,1336,1419,1377,1376,1419,1376,1418,1464,1507,1508,1509,1464,1508,1449,1450,1403,
            1404,1450,1405,1450,1404,1403,1448,1447,1492,1449,1448,1492,1447,1448,1401,1448,1449,1403,
            1402,1448,1403,1448,1402,1401,1534,1493,1492,1493,1449,1492,1205,1168,1204,1205,1204,1241,
            1205,1242,1243,1242,1205,1241,1281,1242,1280,1244,1281,1282,1320,1281,1280,1281,1320,1282,
            1242,1281,1243,1281,1244,1243,1100,1099,1136,1134,1099,1098,1099,1062,1098,1062,1099,1100,
            1136,1135,1173,1135,1134,1171,1135,1172,1173,1135,1171,1172,1099,1135,1136,1135,1099,1134,
            1056,1094,1057,1094,1058,1057,1094,1056,1093,1058,1094,1095,1095,1094,1131,1094,1093,1131,
            1134,1097,1133,1097,1132,1133,1097,1134,1098,1132,1097,1096,1060,1097,1098,1097,1060,1096,
            1259,1298,1260,1296,1259,1258,1222,1259,1260,1259,1222,1258,1298,1259,1297,1259,1296,1297,
            92,91,1262,92,1262,1339,92,1771,1339,1223,1222,1260,1223,1187,1186,1115,88,1078,
            88,1776,1115,1110,1147,1111,1075,1113,1076,1113,1149,1114,1291,1292,1290,1292,1331,1293,
            1331,1292,1291,1253,1214,1252,1253,1252,1290,1179,1216,1217,1220,1219,1256,1333,1294,1293,
            1294,1333,1295,271,270,282,295,281,294,295,294,312,282,295,296,281,295,282,
            295,313,296,313,295,312,288,287,303,302,287,286,303,287,302,351,671,352,
            329,328,352,328,329,308,328,351,352,351,328,327,327,307,306,307,290,306,
            307,328,308,328,307,327,634,673,635,671,634,352,634,672,673,672,634,671,
            516,526,527,526,514,525,527,526,539,526,525,539,526,516,515,514,526,515,
            514,524,525,523,524,512,525,524,537,524,523,537,512,524,513,524,514,513,
            558,578,559,578,560,559,560,578,579,579,578,600,274,285,286,290,289,305,
            278,289,290,289,288,305,288,289,277,278,291,279,291,307,308,291,278,290,
            307,291,290,156,155,167,155,154,167,177,165,176,193,177,176,177,193,178,
            166,177,178,182,199,200,221,199,220,199,221,200,199,219,220,762,761,806,
            761,760,806,761,762,717,761,717,29,28,761,29,760,761,28,27,1762,805,
            805,760,28,252,805,27,251,805,252,760,805,251,939,902,901,902,862,901,
            941,902,940,902,939,940,902,941,903,975,938,937,939,938,977,938,976,977,
            976,938,975,900,939,901,900,899,937,938,900,937,900,938,939,904,943,905,
            943,904,903,870,910,871,829,870,871,910,870,909,870,908,909,984,946,983,
            947,946,984,945,946,907,946,947,907,944,943,980,981,944,980,943,944,905,
            944,945,905,658,627,626,657,658,626,658,657,697,656,657,626,655,656,624,
            656,625,624,656,626,625,656,655,695,657,656,695,858,818,857,859,818,858,
            857,818,817,818,859,819,817,818,773,818,819,773,860,861,820,859,860,820,
            860,901,861,860,859,899,860,900,901,900,860,899,779,778,823,778,777,823,
            778,779,734,733,778,734,687,731,688,731,687,730,690,689,733,690,733,734,
            690,651,689,727,683,726,772,727,726,728,727,772,683,727,684,686,646,645,
            646,614,645,686,729,687,687,729,730,729,774,730,729,728,774,614,615,588,
            590,615,616,615,646,616,646,615,614,588,615,589,615,590,589,640,639,678,
            641,640,680,679,640,678,640,679,680,639,640,609,640,641,609,160,173,161,
            160,172,173,170,185,171,184,185,170,171,185,186,185,203,186,203,185,202,
            185,184,202,235,236,212,211,235,212,235,261,262,263,262,3,263,0,264,
            236,263,264,263,235,262,235,263,236,459,486,487,460,459,487,459,435,458,
            485,459,458,459,485,486,1550,1549,1548,1548,1549,1506,1549,1550,1508,1549,1507,1506,
            1507,1549,1508,80,79,608,331,332,311,1670,1691,1671,1670,1669,1691,1670,1671,1647,
            1669,1670,1645,1646,1670,1647,1670,1646,1645,1619,1579,1618,1579,1617,1618,1580,1579,1619,
            1579,1580,1539,1646,1616,1615,1617,1616,1648,1616,1646,1647,1648,1616,1647,1532,1489,1531,
            1491,1532,1533,1573,1532,1531,1532,1573,1533,1489,1490,1445,1490,1491,1447,1490,1446,1445,
            1490,1447,1446,1532,1490,1489,1490,1532,1491,1664,1685,1665,1639,1664,1665,140,139,1696,
            1653,1629,1628,1598,1629,1599,1630,1654,1655,1630,1653,1654,1631,1630,1655,1630,1629,1653,
            1630,1631,1599,1629,1630,1599,1527,1528,1485,1632,1655,1656,1631,1632,1601,1632,1631,1655,
            1600,1561,1560,1560,1561,1520,1564,1524,1563,1482,1525,1483,1481,1482,1483,1482,1524,1525,
            1091,1092,1055,1090,1091,1055,1092,1091,1129,1091,1090,1127,1129,1091,1128,1091,1127,1128,
            1126,1162,1163,1090,1089,1127,1089,1090,1053,1089,1126,1127,1014,1050,1051,1013,1050,1014,
            976,1012,1013,1050,1012,1049,1012,1050,1013,219,198,218,198,197,218,199,198,219,
            197,198,181,198,182,181,198,199,182,245,221,220,221,245,246,244,245,220,
            1116,245,244,243,219,218,243,244,219,1152,1116,244,1433,1386,1432,1386,1433,1387,
            1397,1396,1442,1396,1395,1442,1396,1397,1355,1395,1396,1353,1396,1354,1353,1354,1396,1355,
            1501,1502,1458,1502,1501,1544,1501,1500,1544,1498,1454,1453,1498,1497,1540,1454,1498,1499,
            1366,1367,1327,1329,1367,1368,1368,1367,1409,1367,1366,1409,1367,1328,1327,1367,1329,1328,
            1728,1737,1729,1719,1720,1705,1718,1719,1705,1720,1719,1730,1728,1719,1718,1730,1719,1729,
            1719,1728,1729,1703,1718,1704,1703,1686,1702,1686,1703,1704,1635,1605,1604,1605,1566,1604,
            1564,1603,1604,1635,1603,1634,1603,1635,1604,1726,1733,1734,1733,136,1734,137,1733,1724,
            136,1733,137,1735,1726,1734,1742,1735,1734,1735,1742,1736,1737,1735,1736,1748,134,133,
            1742,1748,1743,134,1748,1742,1751,1753,1754,1750,1753,1751,1753,132,1754,1556,1557,1516,
            1594,1555,146,1594,1556,1555,1556,1594,1557,1628,1627,144,1627,145,144,1513,1512,148,
            1554,1513,148,1518,1558,1559,1557,1558,1516,1519,1518,1520,1518,1519,1476,1478,1519,1520,
            1476,1477,1432,1477,1478,1434,1477,1433,1432,1433,1477,1434,1519,1477,1476,1477,1519,1478,
            1521,1522,1480,1521,1478,1520,1561,1521,1520,1521,1561,1522,1479,1521,1480,1478,1521,1479,
            1379,239,238,1428,1473,1429,197,217,218,217,197,196,1019,1018,1020,1019,1020,983,
            1019,981,1018,981,1017,1018,1016,1017,979,1054,1017,1016,1017,1054,1018,1017,980,979,
            1017,981,980,1027,1028,991,1028,1027,1065,1137,1138,1101,1138,1102,1101,1138,1137,1175,
            1064,1066,1065,952,913,951,915,952,953,952,990,953,990,952,951,913,952,914,
            952,915,914,837,836,876,847,802,801,803,802,847,757,714,713,672,714,673,
            714,672,713,848,803,847,846,848,847,752,709,751,709,708,751,350,326,377,
            351,350,669,350,327,326,350,351,327,633,665,375,665,633,664,704,665,664,
            706,667,377,667,350,377,350,667,708,708,667,707,667,706,707,706,705,707,
            755,711,754,800,755,754,845,846,801,800,845,801,799,845,800,798,799,754,
            703,704,664,702,744,745,630,631,605,629,630,603,630,604,603,630,605,604,
            631,630,661,630,629,661,1417,1463,1418,1463,1464,1418,1507,1463,1462,1464,1463,1507,
            1421,1378,1377,1378,1338,1377,1338,1378,1339,1378,1421,94,1378,94,93,1339,1378,93,
            1465,1419,1418,1464,1465,1418,1465,1509,1466,1465,1464,1509,1535,1493,1534,1535,1534,1533,
            1207,1206,1243,1206,1205,1243,1206,1207,1170,1205,1206,1168,1206,1170,1169,1168,1206,1169,
            90,1188,91,91,1224,1262,1188,1224,91,1224,1188,1187,1223,1224,1187,1151,1115,1114,
            1151,90,89,1115,1151,89,90,1151,1188,1113,1077,1076,1077,1115,1078,1077,1113,1114,
            1115,1077,1114,1077,1040,1076,1040,1077,1078,86,1005,87,1147,1112,1111,1112,1149,1113,
            1112,1075,1111,1075,1112,1113,964,1003,965,795,840,796,1216,1254,1217,1253,1254,1216,
            1180,1179,1217,1296,1257,1295,1257,1294,1295,1257,1296,1258,1294,1257,1256,1220,1257,1258,
            1257,1220,1256,353,329,352,329,353,354,329,309,308,81,674,82,82,674,716,
            712,672,671,672,712,713,712,755,713,755,712,711,577,576,598,578,577,600,
            599,577,598,600,577,599,576,577,558,577,578,558,275,288,276,275,287,288,
            273,272,285,274,273,285,906,866,905,866,904,905,866,906,867,904,866,865,
            826,866,867,865,866,826,904,864,903,862,864,863,864,904,865,864,824,863,
            864,865,824,869,829,828,870,869,908,869,870,829,946,982,983,982,944,981,
            982,1019,983,1019,982,981,982,946,945,944,982,945,776,731,730,775,776,730,
            821,776,775,777,776,821,691,690,692,653,691,692,690,691,651,691,653,652,
            651,691,652,619,620,594,593,619,594,618,648,649,649,648,688,617,590,616,
            648,617,616,617,648,618,650,651,620,650,618,649,650,649,689,651,650,689,
            619,650,620,650,619,618,727,685,684,685,729,686,684,685,645,685,686,645,
            685,727,728,729,685,728,234,235,211,235,234,261,233,234,210,234,211,210,
            234,233,260,261,234,260,2,263,3,436,459,460,459,436,435,436,460,437,
            435,436,416,417,436,437,416,436,417,400,388,387,389,388,400,401,402,390,
            402,401,417,401,400,417,401,389,400,79,583,608,83,804,84,802,758,757,
            804,758,803,758,802,803,1658,1680,1659,1679,1680,1658,1681,1680,1679,1713,1723,1724,
            1723,137,1724,1723,138,137,1725,1726,1715,1725,1713,1724,1733,1725,1724,1725,1733,1726,
            1681,1697,1698,1308,1346,1347,1346,1389,1347,1348,1308,1347,1309,1348,1310,1348,1309,1308,
            1433,1388,1387,1388,1389,1387,1388,1433,1434,1527,1567,1528,1567,1566,1568,1528,1567,1568,
            1441,1484,1485,1484,1527,1485,1634,1657,1658,1657,1632,1656,1678,1657,1656,1658,1657,1678,
            1522,1562,1563,1561,1562,1522,1562,1561,1600,1562,1600,1601,1565,1524,1564,1565,1564,1604,
            1566,1565,1604,1524,1565,1525,1523,1481,1480,1523,1482,1481,1522,1523,1480,1482,1523,1524,
            1523,1522,1563,1524,1523,1563,1087,1088,1051,1088,1089,1053,1088,1052,1051,1052,1088,1053,
            1047,1048,1010,1012,1048,1049,1048,1047,1085,1049,1048,1085,1011,974,1010,1011,1012,976,
            1048,1011,1010,1011,1048,1012,1011,975,974,1011,976,975,1271,1234,1233,1346,1307,1306,
            1307,1346,1308,1119,1120,1084,243,1189,244,1189,1152,244,1189,243,1226,1386,1431,1432,
            1277,1276,1316,1275,1276,1277,1276,1315,1316,1201,1239,1202,1165,1164,1202,1200,1164,1163,
            1164,1165,1128,1163,1164,1128,1164,1201,1202,1201,1164,1200,1457,1501,1458,1457,1458,1412,
            1457,1412,1411,1410,1457,1411,1498,1496,1497,1716,1703,1702,135,134,1742,135,1766,1734,
            135,1742,1734,1605,1636,1606,1606,1636,1637,1636,1605,1635,1632,1633,1601,1603,1633,1634,
            1633,1657,1634,1657,1633,1632,1744,1750,1745,1748,1744,1743,1744,1738,1743,1744,1745,1738,
            132,1749,133,1753,1749,132,1749,1748,133,1749,1753,1750,1744,1749,1750,1749,1744,1748,
            1514,1513,1554,1514,1554,1555,1556,1514,1555,1558,1596,1559,1596,1558,1557,1629,1597,1628,
            1597,1627,1628,1597,1629,1598,1597,1596,1627,1597,1598,1559,1596,1597,1559,1627,1595,145,
            145,1595,146,1595,1594,146,1596,1595,1627,1594,1595,1557,1595,1596,1557,1513,1470,1512,
            1468,1424,1422,1475,1476,1432,1431,1475,1432,1517,1518,1476,1517,1474,1516,1558,1517,1516,
            1517,1558,1518,1475,1517,1476,1517,1475,1474,217,242,218,242,243,218,1176,1139,1175,
            1138,1139,1102,1139,1138,1175,1214,1215,1213,1179,1215,1216,1253,1215,1214,1215,1253,1216,
            1103,1066,1102,788,743,787,832,788,787,834,788,833,833,788,832,836,835,876,
            790,835,836,835,790,834,756,800,801,802,756,801,756,802,757,756,755,800,
            756,757,713,755,756,713,714,715,716,715,714,757,758,715,757,889,848,888,
            84,1772,889,711,753,754,753,709,752,753,798,754,798,753,752,710,753,711,
            753,710,709,792,793,747,793,792,838,792,837,838,837,792,836,349,376,377,
            665,376,375,375,376,348,376,349,348,705,748,749,748,793,749,793,748,747,
            748,705,704,668,710,669,350,668,669,668,350,708,709,668,708,710,668,709,
            798,843,799,746,703,702,746,702,745,748,746,747,663,703,664,633,663,664,
            663,633,632,631,663,632,743,700,742,744,700,743,700,699,742,1416,1461,1462,
            1463,1416,1462,1461,1416,1415,1416,1463,1417,1416,1374,1415,1416,1417,1374,1467,1420,1466,
            1420,1465,1466,1421,1420,1467,1465,1420,1419,1420,1421,1377,1419,1420,1377,1576,1535,1575,
            1576,1575,1615,1497,1538,1539,1496,1538,1497,1538,1496,1495,1222,1221,1258,1221,1220,1258,
            1149,1148,1186,1184,1148,1147,1148,1112,1147,1112,1148,1149,1150,1149,1186,1151,1150,1188,
            1187,1150,1186,1188,1150,1187,1149,1150,1114,1150,1151,1114,967,1005,86,1040,1041,1004,
            1041,1040,1078,1041,1005,1004,1005,1041,87,1041,88,87,88,1041,1078,927,926,965,
            926,964,965,925,926,887,926,927,887,840,839,880,794,793,838,794,840,795,
            794,795,749,793,794,749,839,794,838,794,839,840,1219,1218,1256,1254,1218,1217,
            1255,1294,1256,1255,1254,1292,1218,1255,1256,1255,1218,1254,1255,1292,1293,1294,1255,1293,
            1181,1219,1182,1181,1180,1217,1218,1181,1217,1181,1218,1219,607,606,635,606,634,635,
            634,606,352,606,353,352,310,331,311,309,310,293,310,294,293,294,310,311,
            355,330,354,330,355,331,330,329,354,330,309,329,310,330,331,330,310,309,
            292,291,308,309,292,308,292,309,293,279,292,293,291,292,279,674,636,673,
            673,636,635,636,607,635,269,281,282,270,269,282,294,280,293,281,280,294,
            280,279,293,280,268,279,279,267,266,268,267,279,670,710,711,712,670,711,
            710,670,669,670,712,671,670,351,669,351,670,671,827,869,828,782,827,828,
            827,826,867,827,782,826,906,868,867,869,868,908,868,906,907,908,868,907,
            868,827,867,827,868,869,731,732,733,732,778,733,776,732,731,778,732,777,
            732,776,777,646,647,616,647,648,616,647,646,686,648,647,688,647,687,688,
            647,686,687,617,591,590,590,591,567,591,568,567,568,591,569,263,1,0,
            2,1,263,78,1773,563,563,583,79,355,563,78,583,563,354,563,355,354,
            759,83,82,759,82,716,83,759,804,759,758,804,759,715,758,715,759,716,
            77,355,78,1682,1681,1698,1663,1664,1639,1662,1663,1637,1663,1638,1637,1663,1639,1638,
            1716,1701,1715,1701,1716,1702,1697,1699,1698,1699,1682,1698,1682,1699,1700,1711,1697,1696,
            139,1711,1696,1712,1723,1713,1711,1712,1697,1723,1712,138,1712,139,138,1712,1711,139,
            1435,1388,1434,1435,1479,1436,1479,1435,1434,1388,1435,1389,1351,1352,1312,1350,1351,1312,
            1351,1350,1392,1391,1348,1347,1602,1603,1564,1602,1562,1601,1633,1602,1601,1602,1633,1603,
            1602,1564,1563,1562,1602,1563,1567,1526,1566,1526,1565,1566,1526,1527,1525,1526,1567,1527,
            1565,1526,1525,1196,1234,1197,1089,1125,1126,1124,1125,1087,1125,1088,1087,1088,1125,1089,
            1125,1162,1126,1125,1124,1162,1350,1311,1310,1311,1350,1312,1270,1271,1233,1270,1311,1271,
            1270,1309,1310,1311,1270,1310,1232,1231,1233,1269,1231,1268,1307,1269,1268,1270,1269,1309,
            1309,1269,1308,1269,1307,1308,1307,1267,1306,1267,1307,1268,1047,1083,1084,1083,1119,1084,
            1156,1157,1120,1119,1156,1120,972,974,973,972,973,934,1006,969,968,1006,968,246,
            1228,1227,1266,1229,1228,1266,1229,1267,1268,1267,1229,1266,1228,1229,1192,1190,1189,1226,
            1227,1190,1226,1190,1227,1228,1314,1354,1315,1354,1314,1353,1314,1352,1353,1201,1238,1239,
            1275,1238,1237,1238,1199,1237,1238,1201,1200,1199,1238,1200,1199,1236,1237,1236,1273,1237,
            1236,1198,1197,1198,1236,1199,1198,1199,1200,1456,1455,1499,1457,1456,1501,1500,1456,1499,
            1501,1456,1500,1455,1456,1410,1456,1457,1410,1451,1496,1452,1451,1452,1405,1450,1451,1405,
            1496,1451,1495,1717,1728,1718,1703,1717,1718,1716,1717,1703,1661,1662,1637,1636,1661,1637,
            1515,1474,1473,1474,1515,1516,1515,1556,1516,1515,1514,1556,1423,1424,1379,1424,1423,1422,
            1422,1423,238,1423,1379,238,1469,1424,1468,1469,1468,1512,1470,1469,1512,1474,1430,1473,
            1475,1430,1474,1473,1430,1429,1430,1475,1431,216,215,239,240,216,239,195,216,196,
            216,195,215,216,217,196,216,240,217,240,241,217,241,240,1300,241,242,217,
            1383,1382,1429,1382,1428,1429,1340,240,1381,240,1340,1300,1382,1340,1381,1340,1382,1383,
            1384,1383,1429,1430,1384,1429,1384,1430,1431,1103,1067,1066,1139,1140,1102,1140,1103,1102,
            1177,1139,1176,1177,1176,1213,1140,1177,1141,1177,1140,1139,789,790,745,788,789,743,
            744,789,745,789,744,743,790,789,834,789,788,834,835,875,876,915,875,914,
            804,849,84,849,889,84,848,849,803,849,804,803,889,849,848,791,790,836,
            792,791,836,790,791,745,791,792,747,791,746,745,746,791,747,666,376,665,
            666,665,704,666,706,377,376,666,377,666,705,706,705,666,704,844,845,799,
            843,844,799,920,958,959,662,631,661,662,663,631,663,662,703,703,662,702,
            700,660,699,699,660,659,629,660,661,660,629,659,701,744,702,701,700,744,
            662,701,702,701,660,700,701,662,661,660,701,661,1576,1536,1535,1535,1536,1493,
            1577,1576,1615,1616,1577,1615,1577,1616,1617,1223,1185,1222,1185,1221,1222,1185,1223,1186,
            1221,1185,1184,1148,1185,1186,1185,1148,1184,1183,1219,1220,1221,1183,1220,1219,1183,1182,
            1183,1221,1184,1183,1184,1182,966,967,928,965,966,928,1003,966,965,967,966,1005,
            966,1003,1004,1005,966,1004,929,889,888,929,888,928,967,929,928,889,929,85,
            85,929,86,929,967,86,958,995,959,924,926,925,837,878,838,878,839,838,
            1145,1181,1182,1181,1145,1180,1178,1142,1141,1178,1215,1179,1177,1178,1141,1032,1069,1033,
            1069,1032,1031,353,582,354,606,582,353,582,583,354,583,582,608,582,607,608,
            582,606,607,607,637,608,637,636,674,636,637,607,637,80,608,80,1774,637,
            637,674,81,592,619,593,592,591,617,619,592,618,592,617,618,592,593,569,
            591,592,569,76,1775,356,357,356,76,77,356,355,332,356,357,331,356,332,
            355,356,331,1682,1683,1662,1663,1683,1664,1683,1663,1662,1683,1682,1700,1714,1701,1700,
            1699,1714,1700,1701,1714,1715,1714,1699,1713,1714,1725,1715,1725,1714,1713,1438,1393,1392,
            1393,1351,1392,1389,1390,1347,1390,1391,1347,1435,1390,1389,1390,1435,1436,1350,1349,1392,
            1391,1349,1348,1349,1391,1392,1348,1349,1310,1349,1350,1310,1124,1161,1162,1161,1198,1162,
            1161,1196,1197,1198,1161,1197,1123,1124,1087,1121,1085,1084,1120,1121,1084,1123,1121,1122,
            1157,1158,1120,1122,1158,1159,1158,1157,1194,1159,1158,1194,1158,1121,1120,1121,1158,1122,
            1272,1311,1312,1311,1272,1271,1157,1193,1194,1232,1193,1231,1193,1232,1194,1232,1195,1194,
            1196,1195,1234,1195,1159,1194,1195,1196,1159,1234,1195,1233,1195,1232,1233,1046,1047,1010,
            1046,1083,1047,1083,1082,1119,1156,1155,1157,933,971,934,971,972,934,1117,1080,1116,
            1079,245,1116,1080,1079,1116,1079,1080,1043,1189,1153,1152,1190,1153,1189,1274,1275,1237,
            1273,1274,1237,1274,1276,1275,1234,1235,1197,1235,1236,1197,1271,1235,1234,1236,1235,1273,
            1272,1235,1271,1235,1272,1273,1494,1450,1449,1494,1451,1450,1493,1494,1449,1451,1494,1495,
            1536,1494,1493,1494,1536,1495,1727,1716,1715,1727,1717,1716,1726,1727,1715,1735,1727,1726,
            1717,1727,1728,1661,1660,1662,1660,1680,1681,1660,1661,1659,1680,1660,1659,1472,1515,1473,
            1472,1428,1471,1428,1472,1473,1515,1472,1514,1470,1472,1471,1426,1470,1471,1426,1469,1470,
            1385,1431,1386,1385,1384,1431,954,915,953,991,992,953,955,992,993,1028,992,991,
            993,992,1028,992,954,953,954,992,955,1029,993,1028,1029,1028,1065,1066,1029,1065,
            1067,1029,1066,1140,1104,1103,1142,1104,1141,1104,1140,1141,874,873,914,875,874,914,
            874,833,873,874,875,835,874,834,833,874,835,834,846,886,887,886,925,887,
            845,886,846,844,886,845,881,920,921,884,883,923,884,844,843,883,882,921,
            882,881,921,1537,1538,1495,1536,1537,1495,1537,1536,1576,1577,1537,1576,996,1032,1033,
            996,995,1032,995,996,959,1034,996,1033,957,995,958,963,1001,964,1040,1039,1076,
            1039,1075,1076,877,837,876,877,878,837,839,879,880,878,879,839,877,879,878,
            1146,1145,1182,1110,1146,1147,1145,1146,1108,1109,1146,1110,1146,1109,1108,1071,1107,1108,
            1109,1071,1108,1071,1109,1072,1144,1145,1108,1145,1144,1180,1107,1144,1108,1180,1143,1179,
            1143,1178,1179,1178,1143,1142,1144,1143,1180,1069,1070,1033,1071,1070,1107,1664,1684,1685,
            1683,1684,1664,1685,1684,1702,1684,1683,1700,1684,1701,1702,1701,1684,1700,1439,1393,1438,
            1484,1439,1483,1439,1438,1483,1394,1395,1353,1393,1394,1351,1352,1394,1353,1351,1394,1352,
            1481,1437,1436,1390,1437,1391,1437,1390,1436,1160,1122,1159,1160,1161,1124,1123,1160,1124,
            1160,1123,1122,1196,1160,1159,1161,1160,1196,1086,1123,1087,1086,1087,1051,1086,1049,1085,
            1050,1086,1051,1086,1050,1049,1229,1230,1192,1193,1230,1231,1230,1193,1192,1231,1230,1268,
            1230,1229,1268,1009,1046,1010,1045,1082,1083,1046,1045,1083,1045,1009,1044,1009,1045,1046,
            1118,1155,1156,1118,1156,1119,1118,1082,1117,1082,1118,1119,969,970,933,970,971,933,
            1006,970,969,1042,1079,1043,1042,1006,246,245,1042,246,1079,1042,245,1155,1191,1192,
            1191,1153,1190,1191,1228,1192,1191,1190,1228,1274,1313,1314,1313,1272,1312,1352,1313,1312,
            1314,1313,1352,1272,1313,1273,1313,1274,1273,1427,1382,1381,1382,1427,1428,1428,1427,1471,
            1427,1426,1471,1379,1425,239,1424,1425,1379,1469,1425,1424,1426,1425,1469,1344,1386,1387,
            1344,1385,1386,1340,1341,1300,1341,1340,1383,1104,1068,1103,1068,1067,1103,1067,1068,1031,
            1068,1069,1031,886,885,925,885,884,923,924,885,923,885,924,925,885,886,844,
            884,885,844,797,843,798,797,752,796,797,798,752,884,842,883,842,882,883,
            842,884,843,797,842,843,840,841,796,841,797,796,841,842,797,842,841,882,
            841,840,880,881,841,880,882,841,881,1538,1578,1539,1537,1578,1538,1578,1579,1539,
            1578,1537,1577,1579,1578,1617,1578,1577,1617,924,962,963,962,924,923,960,920,959,
            920,960,921,996,997,959,961,997,998,997,1034,998,1034,997,996,997,960,959,
            960,997,961,994,955,993,957,994,995,1002,1003,964,1001,1002,964,1002,1001,1038,
            1039,1002,1038,1003,1002,1004,1075,1074,1111,1074,1039,1038,1039,1074,1075,1036,999,998,
            999,961,998,962,999,963,999,962,961,916,875,915,954,916,915,875,916,876,
            916,877,876,919,881,880,879,919,880,881,919,920,920,919,958,918,957,958,
            918,919,879,919,918,958,1035,1071,1072,1036,1035,1072,1035,1034,1033,1034,1035,998,
            1035,1036,998,1070,1106,1107,1106,1144,1107,1143,1106,1142,1106,1143,1144,1440,1484,1441,
            1440,1439,1484,1395,1440,1441,1439,1440,1393,1394,1440,1395,1440,1394,1393,1043,1081,1044,
            1081,1045,1044,1080,1081,1043,1045,1081,1082,1082,1081,1117,1081,1080,1117,1118,1154,1155,
            1154,1191,1155,1191,1154,1153,1154,1118,1117,1153,1154,1152,1009,1008,1044,1008,1009,972,
            971,1008,972,970,1008,971,1427,1380,1426,1380,1425,1426,1380,1427,1381,240,1380,1381,
            1380,240,239,1425,1380,239,1345,1344,1387,1345,1346,1306,1341,1301,1300,1301,241,1300,
            241,1301,242,922,962,923,960,922,921,883,922,923,922,883,921,962,922,961,
            922,960,961,1030,994,993,1029,1030,993,1032,1030,1031,1030,1067,1031,1030,1029,1067,
            1109,1073,1072,1074,1073,1111,1073,1110,1111,1073,1109,1110,1037,1036,1072,1037,1074,1038,
            1073,1037,1072,1037,1073,1074,1001,1000,1038,1000,999,1036,1000,1037,1038,1037,1000,1036,
            1000,1001,963,999,1000,963,917,954,955,916,917,877,917,916,954,1105,1068,1104,
            1105,1106,1070,1105,1070,1069,1068,1105,1069,1105,1104,1142,1106,1105,1142,1007,970,1006,
            1007,1008,970,1042,1007,1006,1008,1007,1044,1007,1043,1044,1007,1042,1043,918,956,957,
            917,956,918,956,917,955,994,956,955,956,994,957,1305,1267,1266,1267,1305,1306,
            1305,1345,1306,1345,1304,1344,1305,1304,1345,1264,1227,1226,1302,1301,1341,1264,1263,1303,
            1302,1263,1301,1263,1302,1303,1301,1263,242,1265,1305,1266,1265,1264,1303,1304,1265,1303,
            1265,1304,1305,1227,1265,1266,1264,1265,1227,1342,1302,1341,1342,1341,1383,1384,1342,1383,
            1385,1342,1384,1263,1225,242,243,1225,1226,242,1225,243,1225,1264,1226,1225,1263,1264,
            1304,1343,1344,1342,1343,1302,1343,1304,1303,1302,1343,1303,1344,1343,1385,1343,1342,1385,
            552,535,551,535,552,536,1666,1667,1643,1641,1666,1643,987,1025,989,1025,987,1024,
            168,157,156,157,168,169,380,393,381,393,380,392,395,396,384,395,384,383,
            910,872,871,872,910,912,948,949,911,909,948,911,1285,1246,1284,1246,1285,1248,
            896,933,934,896,894,933,897,857,895,857,856,895,549,547,566,567,549,566,
            765,720,764,764,720,719,510,520,511,511,520,532,162,174,175,162,175,163,
            1528,1487,1485,1487,1528,1529,1407,1452,1453,1452,1407,1406,1673,1652,1651,1652,1673,1675,
            1018,1056,1020,1056,1018,1055,1330,1371,1331,1371,1330,1369,1132,1167,1169,1167,1132,1131,
            1209,1245,1247,1245,1209,1208,1262,1261,1339,1339,1261,1299,523,535,536,535,523,521,
            272,271,283,272,283,284,573,596,597,573,597,575,810,850,852,810,852,811,
            720,677,719,677,675,719,1586,1545,1544,1586,1544,1584,1589,1550,1548,1550,1589,1590,
            1402,1404,1361,1360,1402,1361,386,398,399,387,386,399,1560,1518,1559,1518,1560,1520,
            979,942,978,978,942,940,1376,1338,1336,1377,1338,1376,289,278,266,277,289,266,
            165,177,154,177,166,154,658,699,659,699,658,697,658,659,628,627,658,628,
            689,731,733,731,689,688,735,690,734,690,735,692,160,159,171,172,160,171,
            1498,1542,1499,1542,1498,1540,1566,1605,1568,1605,1606,1568,1102,1066,1101,1066,1064,1101,
            888,848,887,848,846,887,705,750,707,750,705,749,1575,1535,1574,1535,1533,1574,
            1224,1223,1260,1262,1224,1260,1292,1254,1290,1254,1253,1290,714,674,673,674,714,716,
            275,274,286,287,275,286,902,864,862,864,902,903,389,401,378,378,401,390,
            1697,1681,1679,1697,1679,1696,1527,1484,1525,1525,1484,1483,1452,1496,1453,1496,1498,1453,
            746,748,704,703,746,704,280,269,268,269,280,281,1699,1712,1713,1712,1699,1697,
            1269,1270,1233,1231,1269,1233,1238,1275,1277,1239,1238,1277,1198,1200,1163,1162,1198,1163,
            1661,1636,1635,1661,1635,1659,924,963,964,926,924,964,1178,1177,1213,1215,1178,1213,
            1193,1155,1192,1155,1193,1157,1274,1314,1315,1276,1274,1315,1727,1735,1737,1728,1727,1737,
            1660,1682,1662,1682,1660,1681,1472,1470,1513,1514,1472,1513,1146,1184,1147,1184,1146,1182,
            1438,1437,1483,1437,1481,1483,1437,1438,1392,1391,1437,1392,1086,1121,1123,1121,1086,1085,
            972,1009,974,974,1009,1010,1002,1039,1040,1002,1040,1004,1035,1070,1071,1070,1035,1033,
            1152,1154,1116,1154,1117,1116,1346,1345,1389,1389,1345,1387,994,1030,995,995,1030,1032,
            917,879,877,917,918,879,1759,36,585,1760,152,1422,1761,144,1653,1762,28,805,
            1763,52,366,1764,128,487,1765,44,505,1766,136,1734,1767,101,1710,1768,103,469,
            1769,100,1675,1770,97,1553,1771,93,1339,1772,85,889,1773,79,563,1774,81,637,
            1775,77,356,1776,89,1115,
        };
        static readonly int[] Bars={
            120,462,119,120,119,462,121,462,120,121,118,462,118,119,116,464,115,116,
            115,464,114,464,114,115,113,114,113,464,59,363,58,59,58,363,60,363,
            59,60,69,359,70,359,69,70,68,69,68,359,112,465,111,112,111,465,
            113,465,112,113,464,465,1444,1488,1445,1488,1444,1445,1166,1202,1202,1203,1166,1203,
            61,363,60,61,61,362,362,363,62,362,61,62,63,362,62,63,63,361,
            64,361,63,64,361,362,296,314,297,314,296,297,283,298,283,297,297,298,
            284,298,283,284,338,339,316,339,316,338,47,48,47,492,48,492,35,1759,
            585,1759,35,585,36,564,37,564,36,37,36,585,564,585,38,548,39,548,
            38,39,258,259,13,258,13,259,439,440,419,440,419,439,1529,1530,1529,1571,
            1530,1571,1130,1167,1131,1167,1130,1131,1130,1166,1166,1167,1165,1166,1165,1202,1130,1165,
            1671,1692,1692,1693,1671,1693,450,476,450,475,475,476,450,451,451,476,428,451,
            428,450,100,1767,1710,1767,100,1710,912,950,911,912,911,950,1369,1411,1370,1411,
            1369,1370,1336,1337,1297,1337,1297,1336,65,361,64,65,66,361,65,66,314,315,
            297,315,298,315,315,316,298,316,71,359,70,71,282,296,282,297,282,283,
            372,546,372,532,532,546,371,372,371,532,372,373,373,546,343,344,343,370,
            344,370,344,371,370,371,320,342,342,343,320,343,371,511,370,511,511,532,
            339,364,364,365,339,365,338,364,338,363,363,364,58,364,57,364,57,58,
            156,168,156,167,167,168,822,823,822,863,823,863,940,978,940,977,977,978,
            48,493,492,493,493,498,492,498,494,498,493,494,49,493,48,49,534,535,
            521,535,521,534,552,570,551,552,551,570,564,565,37,565,767,813,768,813,
            767,768,35,584,584,585,47,495,46,47,46,495,232,259,232,258,190,209,
            209,210,190,210,190,208,208,209,190,191,191,210,404,420,420,421,404,421,
            420,440,419,420,403,420,403,419,403,404,404,405,405,421,116,463,117,463,
            116,117,463,464,439,463,439,462,462,463,440,463,440,464,118,463,117,118,
            449,450,428,449,449,474,474,475,449,475,391,405,392,405,391,392,391,404,
            391,403,390,391,390,403,444,445,423,445,423,444,446,471,447,471,446,447,
            103,468,104,468,103,104,443,444,423,443,443,468,444,468,443,467,467,468,
            110,466,109,110,109,466,111,466,110,111,465,466,1399,1444,1399,1445,1399,1400,
            1357,1400,1357,1399,1530,1531,1531,1571,1317,1358,1318,1358,1317,1318,1317,1357,1357,1358,
            1358,1400,1359,1400,1358,1359,1677,1678,1656,1678,1656,1677,1676,1677,1656,1676,142,1676,
            142,1677,141,1677,141,142,151,1422,150,151,150,1422,1618,1649,1649,1650,1618,1650,
            1541,1581,1581,1582,1541,1582,1671,1691,1691,1692,451,477,476,477,477,478,452,478,
            452,477,451,452,1671,1672,1647,1672,1647,1671,1672,1693,1641,1666,1641,1665,1665,1666,
            1666,1667,1666,1687,1667,1687,479,1672,479,1693,479,1649,1649,1672,478,479,478,1650,
            479,1650,480,1692,1692,1709,480,1709,480,1693,479,480,434,457,457,458,434,458,
            482,483,456,483,456,482,457,483,456,457,483,1741,482,1741,1757,1758,130,1757,
            130,1758,431,432,413,432,413,431,431,454,432,454,429,451,429,452,428,429,
            410,429,410,428,411,429,410,411,472,473,447,473,447,472,471,472,471,1674,
            472,1674,1129,1165,1128,1129,1128,1165,1129,1130,978,979,978,1015,979,1015,949,950,
            911,949,949,987,949,986,986,987,694,738,695,738,694,695,737,738,694,737,
            1544,1584,1543,1544,1543,1584,1411,1412,1370,1412,1335,1336,1335,1375,1336,1375,1297,1335,
            1321,1360,1360,1361,1321,1361,1240,1241,1203,1241,1203,1240,1133,1170,1133,1169,1169,1170,
            1210,1247,1247,1248,1210,1248,1210,1249,1248,1249,1211,1249,1210,1211,71,358,358,359,
            72,358,71,72,337,338,316,337,315,337,337,362,337,363,335,360,360,361,
            335,361,67,360,66,67,66,360,335,359,359,360,68,360,67,68,298,299,
            284,299,319,342,319,320,318,319,318,341,319,341,341,342,339,340,340,365,
            340,366,365,366,341,366,340,341,318,340,521,522,41,522,41,521,42,522,
            41,42,545,546,532,545,527,540,527,539,539,540,346,372,346,373,323,346,
            322,323,322,346,302,321,321,322,302,322,302,320,320,321,321,343,321,344,
            345,372,345,371,344,345,345,346,322,345,321,345,301,302,286,302,286,301,
            301,320,301,319,342,369,343,369,369,370,369,498,369,494,342,368,341,368,
            368,369,368,494,510,511,503,511,503,510,497,498,492,497,53,366,53,365,
            53,54,54,365,54,55,55,365,55,364,251,252,226,252,226,251,247,931,
            930,931,247,930,892,931,892,930,248,890,248,930,890,930,247,248,894,895,
            855,895,855,894,856,895,855,856,815,856,816,856,815,816,823,824,824,863,
            490,493,49,490,490,494,368,490,14,258,13,14,40,521,40,41,40,534,
            535,550,550,551,535,551,534,550,570,571,552,571,540,556,556,557,540,557,
            571,595,571,594,594,595,620,621,594,621,594,620,595,621,621,652,622,652,
            621,622,620,652,599,625,598,599,598,625,655,694,655,695,734,779,779,780,
            734,780,779,825,780,825,779,824,779,823,824,825,567,589,566,567,566,589,
            30,31,30,718,31,718,30,717,29,30,29,717,717,718,547,548,38,547,
            37,38,37,547,547,565,565,566,547,566,564,586,585,586,588,589,566,588,
            772,817,773,817,772,773,890,891,891,930,891,892,766,767,766,811,767,811,
            769,813,768,769,853,891,853,892,852,853,852,891,812,852,811,812,811,852,
            812,854,813,854,812,813,767,812,812,853,853,854,717,763,718,763,719,763,
            718,719,763,764,719,764,763,808,764,808,31,676,32,676,31,32,584,610,
            610,611,584,611,34,610,34,609,609,610,35,610,34,35,508,518,508,517,
            517,518,518,519,508,519,529,543,529,542,542,543,45,499,44,45,44,499,
            495,500,500,501,495,501,45,500,499,500,46,500,45,46,506,516,506,515,
            515,516,516,517,506,517,12,259,12,13,11,12,11,259,9,260,8,9,
            8,260,10,260,259,260,10,259,10,11,9,10,231,232,231,258,230,231,
            208,231,208,230,209,231,209,232,233,260,233,259,232,233,209,233,210,233,
            228,229,206,229,206,228,207,230,207,208,207,229,206,207,229,230,26,253,
            25,26,25,253,27,253,26,27,252,253,27,252,175,191,175,190,163,175,
            175,176,163,176,176,191,188,207,188,206,174,175,174,190,265,1422,238,1422,
            238,265,214,265,214,238,0,264,0,153,153,264,420,441,440,441,441,465,
            441,464,421,441,441,466,405,422,421,422,422,443,422,423,125,488,126,488,
            125,126,124,125,124,488,487,488,126,487,461,489,461,488,488,489,462,489,
            121,489,122,489,121,122,123,489,122,123,124,489,123,124,438,439,438,462,
            438,489,438,461,474,1621,475,1621,473,1622,474,1622,473,474,427,449,427,428,
            410,427,380,391,380,392,379,380,379,391,406,422,406,423,405,406,392,406,
            407,425,408,425,407,408,425,446,425,447,393,406,392,393,406,407,393,407,
            445,469,444,469,468,469,102,1768,469,1768,102,469,103,469,445,470,446,470,
            445,446,470,471,470,1710,471,1710,469,470,102,470,101,102,101,470,101,1710,
            107,108,107,467,108,467,108,466,108,109,466,467,106,107,106,467,106,468,
            442,443,442,467,442,466,422,442,421,442,441,442,1399,1446,1445,1446,1400,1446,
            1489,1530,1488,1489,1488,1530,1445,1489,1489,1531,987,1023,1023,1024,987,1024,1023,1059,
            1024,1059,986,1023,1655,1676,1655,1656,1568,1607,1569,1607,1568,1569,978,1014,1014,1015,
            168,181,167,181,246,247,222,247,222,246,1443,1444,1443,1488,1278,1317,1278,1318,
            1278,1316,1316,1317,1277,1278,1277,1316,1240,1278,1240,1277,1363,1364,1325,1364,1325,1363,
            1363,1406,1364,1406,1364,1365,1325,1365,1618,1619,1619,1650,1667,1688,1687,1688,1688,1689,
            1667,1689,1730,1739,1729,1730,1729,1739,1582,1583,1543,1583,1543,1582,1583,1584,1581,1583,
            476,1583,476,1584,477,1583,477,1620,478,1620,1620,1650,1583,1620,1581,1620,1619,1620,
            1581,1619,1531,1572,1571,1572,1572,1609,1571,1609,1609,1610,1572,1610,1612,1613,1574,1613,
            1574,1612,433,457,433,456,433,434,455,482,455,456,433,455,432,433,432,455,
            454,455,1738,1739,1729,1738,483,484,483,1752,484,1752,457,484,458,484,131,1757,
            130,131,131,1754,1754,1757,483,1747,1747,1752,1741,1747,1746,1747,1746,1752,129,1758,
            129,130,214,215,194,215,194,214,215,239,215,238,238,239,397,412,412,413,
            397,413,397,411,411,412,412,431,396,397,384,397,384,396,396,411,396,410,
            397,398,398,413,395,396,395,410,453,478,452,453,453,479,431,453,453,454,
            453,480,454,480,429,430,430,452,430,453,430,431,412,430,411,430,1510,1511,
            1466,1511,1466,1510,96,1511,95,96,95,1511,1467,1511,1466,1467,95,1467,98,1626,
            97,98,97,1626,1593,1626,97,1593,1093,1130,1093,1131,1093,1129,1092,1093,1092,1129,
            909,910,909,911,910,911,910,912,829,830,829,871,830,871,983,984,983,1021,
            984,1021,1020,1057,1021,1057,1020,1021,983,1020,948,949,948,986,987,988,987,989,
            988,989,949,988,950,988,951,988,951,989,950,951,603,604,581,604,581,603,
            734,735,735,780,738,783,739,783,738,739,737,783,831,872,831,871,871,872,
            830,831,696,738,696,739,695,696,543,559,542,559,544,559,543,544,831,832,
            832,872,476,1585,475,1585,1584,1585,1372,1415,1372,1414,1414,1415,1373,1415,1372,1373,
            1336,1376,1375,1376,1460,1461,1414,1461,1414,1460,1415,1461,1505,1506,1462,1506,1462,1505,
            1460,1505,1460,1504,1504,1505,1505,1547,1504,1547,1506,1547,1461,1505,1461,1462,1252,1290,
            1252,1289,1289,1290,1290,1330,1289,1330,1291,1330,1290,1291,1330,1331,1291,1331,1245,1246,
            1245,1283,1246,1283,1246,1247,1245,1247,1246,1284,1283,1284,1246,1248,1284,1322,1322,1323,
            1284,1323,1322,1361,1323,1361,1321,1322,1283,1322,1284,1324,1323,1324,1324,1363,1323,1363,
            1324,1325,1319,1358,1318,1319,1280,1319,1280,1318,1319,1359,1319,1360,1359,1360,1167,1204,
            1166,1204,1203,1204,1204,1241,1170,1207,1207,1208,1170,1208,1207,1245,1208,1245,1282,1322,
            1282,1283,1282,1321,1133,1171,1170,1171,1171,1172,1171,1208,1172,1208,1025,1061,1024,1025,
            1024,1061,1100,1136,1101,1136,1100,1101,1285,1324,1285,1325,1284,1285,1287,1328,1287,1327,
            1327,1328,1174,1210,1174,1211,1174,1175,1175,1211,1212,1251,1213,1251,1212,1213,1212,1249,
            1211,1212,1212,1250,1250,1251,1249,1250,1136,1137,1136,1173,1137,1173,1137,1174,1173,1174,
            1137,1175,1101,1137,1175,1176,1176,1211,1176,1212,1176,1213,1298,1337,1297,1298,1299,1337,
            1298,1299,73,358,72,73,311,312,311,333,312,333,294,311,294,312,312,334,
            333,334,334,335,334,359,334,358,333,358,313,314,296,313,313,334,312,313,
            313,335,314,335,302,303,303,322,303,323,315,336,314,336,336,337,335,336,
            336,361,336,362,298,317,316,317,299,317,317,318,299,318,317,339,317,340,
            271,282,271,283,499,505,44,505,505,506,499,506,505,515,512,522,42,512,
            512,513,42,513,545,561,546,561,544,545,544,561,529,541,541,542,540,541,
            527,541,541,557,542,557,285,299,284,285,285,301,285,286,50,367,51,367,
            50,51,367,368,341,367,366,367,51,366,508,509,501,509,501,508,509,510,
            503,509,509,519,510,519,496,497,492,496,47,496,495,496,504,511,503,504,
            497,504,498,504,497,503,370,504,369,504,497,502,502,503,495,502,501,502,
            502,509,496,502,51,1763,366,1763,52,53,52,366,56,364,56,57,55,56,
            200,201,183,201,183,200,200,222,201,222,248,249,249,890,249,250,224,250,
            224,249,931,932,892,932,894,932,932,933,894,933,814,854,813,814,814,856,
            814,815,769,814,769,815,854,855,814,855,896,897,895,897,895,896,894,896,
            856,857,816,857,817,857,816,817,857,858,857,897,858,897,782,783,782,828,
            783,828,737,782,490,491,368,491,367,491,50,491,49,50,49,491,22,23,
            22,255,23,255,24,254,25,254,24,25,253,254,228,254,228,253,229,254,
            254,255,229,255,23,254,23,24,21,22,21,255,15,16,15,258,16,258,
            14,15,533,550,533,534,533,548,39,533,40,533,39,40,556,575,556,574,
            574,575,525,538,538,539,525,539,525,537,537,538,555,556,555,574,554,555,
            554,574,540,555,538,555,538,554,539,555,572,595,571,572,552,572,652,653,
            622,653,625,626,599,626,597,625,597,624,624,625,597,623,623,624,597,598,
            575,597,575,598,596,597,596,623,596,621,595,596,596,622,622,623,775,819,
            819,820,775,820,774,775,730,775,730,774,774,819,773,774,773,819,775,821,
            820,821,821,861,820,861,822,861,821,822,533,549,548,549,549,550,547,549,
            569,570,551,569,649,689,649,688,688,689,612,643,611,612,611,643,584,612,
            585,612,586,612,586,587,564,587,587,588,566,587,565,587,612,644,643,644,
            644,684,643,684,645,684,644,645,771,772,726,772,726,771,771,817,771,816,
            771,815,850,851,851,852,850,852,851,891,851,890,249,851,249,850,765,766,
            765,811,722,767,722,768,722,766,722,723,723,768,721,722,721,766,893,894,
            855,893,853,893,892,893,893,932,854,893,723,724,724,768,724,769,31,675,
            675,718,675,676,675,719,720,766,720,721,720,765,642,643,642,682,643,682,
            611,642,681,725,682,725,681,682,680,681,680,723,681,723,681,724,724,725,
            642,681,642,680,679,680,679,723,678,679,678,721,679,721,679,722,516,528,
            517,528,518,528,516,527,527,528,528,529,518,529,528,541,510,520,519,520,
            531,545,531,544,531,543,531,532,520,531,520,532,507,508,501,507,506,507,
            499,507,500,507,507,517,17,257,18,257,17,18,231,257,230,257,257,258,
            16,257,16,17,187,188,187,206,173,188,173,187,205,228,205,206,187,205,
            204,205,186,205,186,204,186,187,204,225,225,226,204,226,225,250,224,225,
            225,251,250,251,170,183,169,170,169,183,157,170,157,169,158,170,157,158,
            159,170,158,159,170,171,159,171,227,252,226,227,227,253,204,227,205,227,
            227,228,162,173,161,162,161,173,162,174,173,174,174,189,189,190,189,208,
            188,189,173,189,189,207,214,237,194,237,237,265,237,264,264,265,191,211,
            210,211,4,262,3,4,3,262,5,262,4,5,151,1760,1422,1760,152,265,
            152,1422,152,264,152,153,402,403,402,419,402,417,417,437,402,437,390,402,
            127,487,126,127,127,1764,487,1764,486,487,128,486,128,487,129,486,128,129,
            486,1758,460,461,460,488,460,487,437,461,437,460,1587,1621,475,1587,1588,1621,
            1587,1588,1545,1546,1504,1546,1504,1545,1546,1547,1546,1588,1547,1588,1546,1587,1547,1548,
            1506,1548,1548,1588,1589,1621,1588,1589,1548,1589,474,1589,1589,1622,1590,1622,1589,1590,
            409,427,409,410,395,409,427,448,448,449,448,473,447,448,448,474,425,426,
            408,426,409,426,408,409,426,427,426,448,426,447,424,445,423,424,424,425,
            407,424,424,446,406,424,382,394,381,382,381,394,393,394,381,393,394,407,
            394,408,394,409,394,395,383,395,383,394,382,383,357,358,333,357,73,357,
            74,357,73,74,105,468,104,105,105,106,1667,1668,1643,1668,1643,1667,1668,1689,
            1645,1646,1614,1646,1614,1645,1615,1646,1614,1615,1400,1401,1359,1401,1401,1446,1362,1405,
            1405,1406,1362,1406,1362,1363,1323,1362,1361,1362,1618,1648,1648,1649,1648,1672,1647,1648,
            1401,1447,1446,1447,1022,1057,1021,1022,1022,1023,1022,1059,1658,1679,1658,1678,1678,1679,
            1654,1655,1654,1676,143,1654,142,143,142,1654,979,1016,1015,1016,1127,1163,1128,1163,
            1127,1128,978,1013,977,1013,1013,1014,858,898,897,898,1047,1085,1047,1084,1084,1085,
            179,180,179,196,180,196,167,180,167,179,180,181,931,968,247,968,246,968,
            219,244,220,244,219,220,1487,1530,1487,1529,1487,1488,1443,1487,1528,1568,1528,1569,
            1528,1529,1529,1569,1397,1443,1397,1444,1397,1442,1442,1443,1239,1240,1203,1239,1202,1239,
            1239,1277,1542,1582,1542,1543,1541,1542,1540,1542,1540,1541,1365,1407,1364,1407,1407,1453,
            1408,1453,1407,1408,1406,1407,1405,1452,1406,1452,1453,1454,1408,1454,1368,1369,1368,1411,
            1365,1366,1327,1366,1327,1365,1366,1407,1366,1409,1366,1408,1408,1409,1368,1410,1410,1411,
            1368,1409,1409,1410,1707,1722,1707,1721,1721,1722,1688,1704,1704,1705,1688,1705,1687,1704,
            1690,1706,1689,1690,1689,1706,1688,1706,1705,1706,1706,1707,1690,1707,1730,1731,1721,1731,
            1721,1730,1731,1739,1568,1606,1606,1607,1606,1638,1606,1637,1637,1638,1607,1638,1666,1685,
            1665,1685,1533,1573,1573,1574,1533,1574,1572,1573,1531,1573,1570,1607,1569,1570,1570,1609,
            1570,1571,1529,1570,1610,1640,1640,1641,1610,1641,1640,1665,1609,1640,1641,1642,1641,1643,
            1642,1643,1610,1642,1612,1642,1612,1643,1572,1611,1610,1611,1611,1612,1574,1611,1611,1642,
            1573,1611,1612,1644,1643,1644,1644,1645,1614,1644,1644,1668,1645,1668,1613,1644,1613,1614,
            414,433,414,434,398,414,413,414,399,414,398,399,414,432,455,481,481,482,
            480,481,481,1709,454,481,378,391,378,390,378,379,385,397,384,385,1756,1758,
            1756,1757,132,1754,131,132,1738,1745,1739,1745,1746,1751,1751,1752,1560,1598,1598,1599,
            1560,1599,1559,1560,1559,1598,149,1512,148,149,148,1512,195,215,194,195,179,195,
            195,196,178,195,178,194,178,179,99,1769,1675,1769,99,1675,1675,1694,1674,1675,
            1674,1694,471,1694,1694,1710,100,1694,100,1675,472,1673,473,1673,1673,1674,1673,1675,
            1624,1651,1625,1651,1624,1625,1591,1624,1590,1591,1590,1624,96,1553,1511,1553,1553,1593,
            1552,1553,1552,1593,1510,1553,1510,1552,96,1770,1553,1770,97,1553,1626,1652,1625,1626,
            1625,1652,1651,1652,99,1652,1652,1675,98,99,98,1652,985,1023,985,986,984,985,
            985,1021,985,1022,948,985,948,984,1056,1092,1055,1056,1055,1092,1020,1056,1056,1057,
            1056,1093,1025,1026,989,1026,989,1025,1025,1063,1026,1063,872,873,872,912,873,912,
            913,951,913,950,912,913,873,913,913,914,873,914,990,991,953,991,953,990,
            951,990,989,990,990,1026,991,1026,846,847,801,847,801,846,752,796,751,752,
            751,796,374,375,374,632,375,632,374,604,373,374,373,604,736,737,694,736,
            735,736,692,736,692,735,783,784,784,828,784,785,784,830,785,830,784,829,
            828,829,739,785,739,784,580,602,581,602,580,581,602,603,602,628,603,628,
            601,602,601,628,740,785,739,740,696,740,697,740,696,697,557,558,542,558,
            558,559,579,602,579,580,579,601,579,600,600,601,742,743,742,787,743,787,
            785,786,786,830,786,832,787,832,786,787,786,831,1334,1335,1334,1375,1333,1334,
            1333,1373,1334,1373,1295,1335,1295,1334,1295,1333,1374,1415,1373,1374,1334,1374,1374,1375,
            1369,1371,1370,1371,1412,1413,1370,1413,1372,1413,1413,1414,1371,1413,1371,1372,1502,1545,
            1502,1544,1544,1545,1459,1460,1414,1459,1458,1459,1412,1459,1412,1458,1413,1459,1506,1507,
            1462,1507,1509,1510,1466,1509,1510,1551,1551,1552,1551,1591,1552,1591,1509,1551,1508,1509,
            1508,1551,1214,1251,1213,1214,1214,1252,1251,1252,1362,1404,1361,1404,1404,1405,1320,1360,
            1320,1321,1319,1320,1280,1320,1282,1320,1167,1168,1168,1169,1167,1169,1168,1204,1241,1279,
            1240,1279,1242,1279,1241,1242,1278,1279,1279,1280,1242,1280,1279,1318,1244,1282,1244,1283,
            1244,1245,1207,1244,1207,1243,1243,1244,1134,1171,1133,1134,1059,1060,1024,1060,1060,1061,
            1060,1098,1061,1098,1060,1096,1059,1096,1061,1062,1062,1098,1062,1100,1063,1100,1062,1063,
            1025,1062,1058,1096,1058,1059,1022,1058,1057,1058,1058,1095,1095,1096,1096,1132,1095,1132,
            1132,1133,1132,1169,1095,1131,1131,1132,1287,1326,1326,1327,1285,1326,1325,1326,1326,1365,
            1172,1209,1173,1209,1172,1173,1174,1209,1209,1210,1209,1247,1208,1209,1249,1286,1248,1286,
            1250,1286,1285,1286,1248,1285,1286,1287,1250,1287,1286,1326,1252,1288,1288,1289,1250,1288,
            1287,1288,1288,1328,1289,1328,1251,1288,94,1421,95,1421,94,95,1421,1467,1296,1335,
            1296,1297,1295,1296,1261,1298,1261,1299,1260,1261,1260,1298,1261,1262,1260,1262,326,349,
            306,326,306,349,349,377,326,377,324,325,305,325,305,324,290,325,290,305,
            306,325,290,306,325,349,324,348,325,348,348,349,277,288,276,277,276,288,
            304,324,304,323,323,324,304,305,303,304,288,304,288,305,288,303,326,327,
            306,327,43,1765,505,1765,43,505,43,513,505,513,42,43,512,523,522,523,
            523,537,523,536,536,537,521,523,505,514,514,515,513,514,559,560,544,560,
            560,561,560,580,561,580,560,579,562,580,562,581,561,562,546,562,373,562,
            562,604,285,300,299,300,300,301,300,318,300,319,272,285,272,284,278,279,
            266,279,266,278,163,164,164,176,164,165,165,176,166,179,166,178,154,166,
            166,167,154,167,182,200,182,183,168,182,169,182,168,169,181,182,221,246,
            221,222,200,221,202,223,201,202,201,223,222,223,223,224,202,224,223,247,
            223,248,223,249,762,763,762,808,717,762,250,807,251,807,806,807,251,806,
            250,808,807,808,762,807,762,806,760,806,251,760,250,809,808,809,249,809,
            809,850,764,809,939,940,939,977,862,901,861,862,861,901,822,862,862,863,
            898,899,898,937,899,937,858,899,826,865,825,826,825,865,824,865,906,945,
            905,906,905,945,907,945,906,907,947,948,909,948,909,947,908,947,908,909,
            907,908,907,947,947,984,781,782,781,826,782,826,735,781,780,781,781,825,
            737,781,736,781,537,553,536,553,538,553,552,553,536,552,553,554,553,572,
            554,572,655,693,693,694,653,693,653,692,692,693,693,736,654,655,624,655,
            624,654,653,654,622,654,623,654,654,693,626,627,599,627,600,627,599,600,
            601,627,627,628,657,696,657,695,657,697,573,596,573,595,572,573,573,575,
            573,574,554,573,819,859,820,859,859,899,858,859,728,772,728,773,728,774,
            777,822,777,823,777,821,651,652,620,651,571,593,593,594,570,593,569,593,
            549,568,549,567,567,568,568,569,551,568,550,568,643,683,682,683,683,684,
            683,725,725,726,683,726,614,644,614,645,567,590,589,590,612,613,586,613,
            613,644,613,614,588,614,588,613,587,613,769,770,770,815,770,771,726,770,
            724,770,725,770,765,810,810,811,809,810,810,850,764,765,764,810,677,720,
            677,721,677,678,675,677,676,677,33,34,33,609,33,639,609,639,638,676,
            32,638,33,638,32,33,638,639,638,678,639,678,638,677,641,642,641,680,
            611,641,610,641,609,641,530,543,529,530,530,531,518,530,520,530,519,530,
            18,256,19,256,18,19,256,257,230,256,20,256,19,20,229,256,255,256,
            21,256,20,21,171,172,171,186,172,186,172,187,172,173,203,225,203,204,
            186,203,202,203,203,224,170,184,183,184,184,201,184,202,191,192,176,192,
            192,193,176,193,192,212,193,212,192,211,211,212,193,213,212,213,213,237,
            194,213,178,213,178,193,236,237,236,264,213,236,212,236,5,261,6,261,
            5,6,261,262,7,261,6,7,260,261,8,261,7,8,434,435,435,458,
            387,400,387,399,399,400,400,416,416,417,400,417,402,418,418,419,418,437,
            418,439,418,438,418,461,1546,1586,1586,1587,1585,1586,475,1586,1545,1586,1584,1586,
            1550,1591,1550,1590,1550,1551,1508,1550,75,357,74,75,76,357,75,76,311,332,
            332,333,332,357,1668,1669,1669,1689,1669,1690,1690,1691,1669,1691,1645,1669,1401,1402,
            1359,1402,1360,1402,1402,1404,1402,1403,1403,1404,1617,1648,1617,1618,1580,1619,1580,1581,
            1541,1580,1540,1580,1539,1580,1539,1540,1447,1491,1491,1492,1447,1492,1491,1534,1491,1533,
            1533,1534,1492,1534,1575,1613,1574,1575,1575,1614,1575,1615,1679,1695,1695,1696,1679,1696,
            1677,1695,141,1695,1678,1695,140,1695,140,141,140,1696,1653,1654,143,1653,143,1761,
            1653,1761,1628,1653,144,1628,144,1653,1560,1600,1599,1600,1600,1631,1601,1631,1600,1601,
            1599,1631,1634,1658,1658,1659,1634,1659,1480,1481,1436,1481,1436,1480,1014,1052,1014,1051,
            1051,1052,1016,1052,1052,1053,1016,1053,1015,1052,1126,1127,1126,1163,896,935,896,934,
            934,935,935,973,934,973,897,935,898,935,976,1013,976,977,936,974,936,973,
            973,974,936,975,974,975,937,975,936,937,935,936,898,936,180,197,181,197,
            196,197,968,969,931,969,932,969,933,969,1395,1441,1441,1442,1395,1442,1486,1487,
            1485,1486,1485,1487,1443,1486,1441,1486,1441,1485,1442,1486,1398,1399,1398,1444,1397,1398,
            1357,1398,1355,1398,1355,1397,1315,1354,1354,1355,1315,1355,1317,1356,1356,1357,1315,1356,
            1355,1356,1356,1398,1316,1356,1315,1316,1500,1544,1500,1543,1500,1542,1499,1500,1499,1542,
            1497,1539,1497,1540,1329,1368,1329,1369,1329,1330,1330,1369,1289,1329,1328,1329,1454,1455,
            1408,1455,1409,1455,1410,1455,1454,1499,1455,1499,1707,1720,1720,1721,1720,1730,1706,1720,
            1705,1720,1708,1722,1709,1722,1708,1709,1707,1708,1690,1708,1692,1708,1691,1708,1704,1718,
            1705,1718,1737,1738,1729,1737,1737,1743,1738,1743,1736,1737,1736,1743,1736,1742,1742,1743,
            1722,1732,1721,1732,1731,1732,1731,1741,1732,1741,482,1732,481,1732,1709,1732,1634,1635,
            1635,1659,1686,1704,1686,1687,1685,1686,1685,1702,1686,1702,1666,1686,1639,1640,1639,1665,
            1608,1638,1607,1608,1608,1640,1608,1609,1570,1608,1608,1639,1638,1639,414,415,399,415,
            400,415,415,416,415,434,415,435,416,435,386,398,386,397,385,386,484,1755,
            1752,1755,1755,1756,484,1756,1751,1755,1751,1754,1754,1755,1755,1757,485,1756,485,1758,
            484,485,458,485,485,486,1740,1747,1740,1746,1740,1745,1745,1746,1740,1741,1739,1740,
            1731,1740,1745,1750,1746,1750,1750,1751,147,1555,146,147,146,1555,147,1554,148,1554,
            147,148,1554,1555,1479,1480,1436,1479,1478,1479,1434,1479,1434,1478,149,1468,150,1468,
            149,150,1468,1512,1422,1468,1623,1673,1651,1673,1623,1651,473,1623,1622,1623,1623,1624,
            1590,1623,1592,1626,1592,1593,1592,1624,1591,1592,1552,1592,1592,1625,941,942,903,942,
            903,941,942,943,903,943,942,980,943,980,942,979,979,980,940,941,940,942,
            1016,1054,1053,1054,1018,1054,1054,1055,1018,1055,1054,1090,1053,1090,1055,1090,1064,1100,
            1063,1064,1064,1101,1026,1027,1027,1063,1027,1064,1064,1065,1027,1065,991,1027,832,833,
            833,872,833,873,927,965,928,965,927,928,888,927,887,888,887,927,888,928,
            707,708,707,751,708,751,375,633,632,633,799,800,754,800,754,799,750,795,
            749,750,749,795,707,750,750,751,750,796,795,796,374,605,605,632,604,605,
            346,347,347,373,347,374,323,347,324,347,347,348,347,375,348,375,605,631,
            631,632,603,629,628,629,629,659,628,659,698,740,697,698,741,742,741,787,
            740,741,741,785,741,786,698,741,698,742,556,576,557,576,558,576,575,576,
            576,598,698,699,699,742,697,699,1376,1417,1375,1417,1374,1417,1417,1418,1376,1418,
            1332,1372,1332,1373,1332,1371,1331,1332,1331,1371,1332,1333,1293,1333,1293,1332,1293,1331,
            1503,1545,1503,1504,1502,1503,1460,1503,1458,1503,1458,1502,1459,1503,1338,1339,1299,1339,
            1299,1338,1337,1338,1336,1338,1377,1419,1376,1377,1376,1419,1418,1419,1464,1507,1507,1508,
            1464,1508,1464,1509,1449,1450,1403,1450,1403,1449,1404,1450,1405,1450,1447,1448,1448,1492,
            1448,1449,1449,1492,1401,1448,1403,1448,1402,1448,1493,1534,1492,1493,1449,1493,1168,1205,
            1204,1205,1205,1241,1205,1242,1242,1243,1205,1243,1242,1281,1280,1281,1244,1281,1281,1282,
            1281,1320,1243,1281,1099,1100,1099,1136,1099,1134,1098,1099,1098,1134,1062,1099,1135,1136,
            1135,1173,1134,1135,1135,1171,1135,1172,1099,1135,1056,1094,1057,1094,1058,1094,1093,1094,
            1094,1095,1094,1131,1097,1134,1097,1133,1097,1132,1097,1098,1096,1097,1060,1097,1259,1298,
            1259,1260,1259,1296,1258,1259,1258,1296,1222,1259,1222,1260,1222,1258,1259,1297,91,92,
            91,1262,92,1262,1262,1339,92,1339,92,1771,1339,1771,1222,1223,1223,1260,1187,1223,
            1186,1187,1186,1223,88,1115,88,1078,1078,1115,88,1776,1115,1776,1110,1147,1111,1147,
            1110,1111,1075,1113,1076,1113,1075,1076,1113,1149,1114,1149,1113,1114,1291,1292,1290,1292,
            1292,1331,1292,1293,1214,1253,1252,1253,1253,1290,1179,1216,1216,1217,1179,1217,1219,1220,
            1219,1256,1220,1256,1294,1333,1293,1294,1294,1295,270,271,270,282,281,295,281,294,
            294,295,295,312,282,295,295,296,281,282,295,313,287,288,287,303,287,302,
            286,287,351,671,352,671,351,352,328,329,328,352,329,352,308,329,308,328,
            328,351,327,328,327,351,307,327,306,307,290,307,307,328,307,308,634,673,
            635,673,634,635,634,671,352,634,634,672,672,673,671,672,516,526,526,527,
            514,526,514,525,525,526,526,539,515,526,514,524,524,525,523,524,512,524,
            524,537,513,524,558,578,559,578,560,578,578,579,578,600,274,285,274,286,
            289,290,289,305,278,289,278,290,288,289,277,289,278,291,279,291,291,307,
            291,308,290,291,155,156,155,167,154,155,165,177,176,177,177,193,177,178,
            166,177,182,199,199,200,199,221,199,220,220,221,199,219,761,762,761,806,
            760,761,717,761,29,761,28,761,28,29,28,760,27,1762,805,1762,27,805,
            760,805,28,805,252,805,251,805,902,939,901,902,901,939,862,902,902,941,
            902,940,902,903,938,975,937,938,938,939,938,977,938,976,975,976,900,939,
            900,901,899,900,900,937,900,938,904,943,905,943,904,905,903,904,870,910,
            871,910,870,871,829,870,870,909,870,908,946,984,946,983,946,947,945,946,
            907,946,943,944,944,980,944,981,980,981,905,944,944,945,627,658,626,658,
            657,658,626,657,658,697,656,657,626,656,655,656,624,656,625,656,656,695,
            818,858,818,857,818,859,817,818,818,819,773,818,860,861,820,860,859,860,
            860,901,860,899,860,900,778,779,778,823,777,778,734,778,733,778,733,734,
            687,731,688,731,687,688,687,730,730,731,689,690,689,733,690,733,690,734,
            651,690,651,689,683,727,726,727,727,772,727,728,684,727,646,686,645,646,
            645,686,614,646,686,729,687,729,686,687,729,730,729,774,728,729,614,615,
            588,615,590,615,615,616,590,616,615,646,616,646,589,615,639,640,640,678,
            640,641,640,680,640,679,609,640,160,173,160,161,160,172,170,185,171,185,
            184,185,185,186,185,203,185,202,235,236,212,235,211,235,235,261,235,262,
            262,263,3,263,0,263,263,264,236,263,235,263,459,486,459,487,459,460,
            435,459,458,459,459,485,1549,1550,1548,1549,1548,1550,1506,1549,1508,1549,1507,1549,
            79,80,79,608,80,608,331,332,311,331,1670,1691,1670,1671,1669,1670,1647,1670,
            1645,1670,1646,1670,1646,1647,1579,1619,1579,1618,1579,1617,1579,1580,1539,1579,1616,1646,
            1615,1616,1616,1617,1616,1648,1616,1647,1489,1532,1531,1532,1491,1532,1532,1533,1532,1573,
            1489,1490,1445,1490,1490,1491,1447,1490,1446,1490,1490,1532,1664,1685,1664,1665,1639,1664,
            139,140,139,1696,1629,1653,1628,1629,1598,1629,1599,1629,1630,1654,1630,1655,1630,1653,
            1630,1631,1631,1655,1629,1630,1599,1630,1527,1528,1485,1528,1485,1527,1632,1655,1632,1656,
            1631,1632,1601,1632,1561,1600,1560,1561,1520,1561,1520,1560,1524,1564,1524,1563,1563,1564,
            1482,1525,1483,1525,1482,1483,1481,1482,1481,1483,1482,1524,1524,1525,1091,1092,1055,1091,
            1090,1091,1091,1129,1090,1127,1091,1127,1091,1128,1126,1162,1162,1163,1089,1090,1089,1127,
            1053,1089,1089,1126,1014,1050,1050,1051,1013,1050,976,1012,1012,1013,1012,1050,1012,1049,
            1049,1050,198,219,198,218,218,219,197,198,197,218,198,199,181,198,182,198,
            221,245,220,245,245,246,244,245,245,1116,244,1116,219,243,218,243,243,244,
            1116,1152,244,1152,1386,1433,1386,1432,1432,1433,1387,1433,1386,1387,1396,1397,1396,1442,
            1395,1396,1355,1396,1353,1396,1353,1395,1354,1396,1353,1354,1501,1502,1458,1501,1501,1544,
            1500,1501,1454,1498,1453,1498,1497,1498,1498,1540,1498,1499,1366,1367,1327,1367,1329,1367,
            1367,1368,1367,1409,1328,1367,1728,1737,1728,1729,1719,1720,1705,1719,1718,1719,1719,1730,
            1719,1728,1718,1728,1719,1729,1703,1718,1703,1704,1686,1703,1702,1703,1605,1635,1604,1605,
            1604,1635,1566,1605,1566,1604,1564,1603,1603,1604,1564,1604,1603,1635,1603,1634,1726,1733,
            1733,1734,1726,1734,136,1733,136,1734,137,1733,1724,1733,137,1724,136,137,1726,1735,
            1734,1735,1735,1742,1734,1742,1735,1736,1735,1737,134,1748,133,134,133,1748,1742,1748,
            1743,1748,134,1742,1751,1753,1753,1754,1750,1753,132,1753,1556,1557,1516,1557,1516,1556,
            1555,1594,146,1594,1556,1594,1555,1556,1557,1594,1627,1628,144,1627,145,1627,144,145,
            1512,1513,148,1513,1513,1554,1518,1558,1558,1559,1518,1559,1557,1558,1516,1558,1518,1519,
            1518,1520,1519,1520,1476,1519,1476,1518,1478,1519,1478,1520,1476,1477,1432,1477,1432,1476,
            1477,1478,1434,1477,1433,1477,1433,1434,1477,1519,1521,1522,1480,1522,1480,1521,1478,1521,
            1520,1521,1521,1561,1522,1561,1479,1521,239,1379,238,1379,1428,1473,1429,1473,1428,1429,
            197,217,217,218,196,217,1018,1019,1018,1020,1019,1020,983,1019,981,1019,981,1018,
            981,1017,1017,1018,1016,1017,979,1017,1017,1054,980,1017,1027,1028,991,1028,1028,1065,
            1137,1138,1101,1138,1102,1138,1101,1102,1138,1175,1064,1066,1065,1066,913,952,951,952,
            915,952,952,953,915,953,952,990,914,952,914,915,836,837,836,876,837,876,
            802,847,801,802,802,803,803,847,714,757,713,714,713,757,672,714,673,714,
            672,713,803,848,847,848,846,848,709,752,709,751,708,709,326,350,350,377,
            350,351,350,669,351,669,327,350,633,665,375,665,633,664,664,665,665,704,
            664,704,667,706,377,667,377,706,350,667,667,708,350,708,667,707,706,707,
            705,706,705,707,711,755,711,754,754,755,755,800,845,846,801,845,800,845,
            800,801,799,845,798,799,754,798,703,704,664,703,702,744,744,745,702,745,
            630,631,605,630,629,630,603,630,604,630,630,661,631,661,629,661,1417,1463,
            1418,1463,1463,1464,1418,1464,1463,1507,1462,1463,1378,1421,1377,1378,1377,1421,1338,1378,
            1338,1377,1339,1378,94,1378,93,94,93,1378,93,1339,1419,1465,1418,1465,1464,1465,
            1465,1509,1465,1466,1493,1535,1534,1535,1533,1535,1206,1207,1206,1243,1205,1206,1170,1206,
            1168,1206,1169,1206,90,1188,91,1188,90,91,91,1224,1224,1262,1188,1224,1187,1188,
            1187,1224,1223,1224,1115,1151,1114,1115,1114,1151,90,1151,89,90,89,1151,89,1115,
            1151,1188,1077,1113,1076,1077,1077,1115,1077,1078,1077,1114,1040,1077,1040,1076,1040,1078,
            86,1005,87,1005,86,87,1112,1147,1111,1112,1112,1149,1112,1113,1075,1112,1075,1111,
            964,1003,965,1003,964,965,795,840,796,840,1216,1254,1217,1254,1253,1254,1216,1253,
            1179,1180,1180,1217,1257,1296,1257,1295,1257,1294,1257,1258,1256,1257,1256,1294,1220,1257,
            1220,1258,329,353,352,353,353,354,329,354,309,329,308,309,81,674,82,674,
            81,82,674,716,82,716,672,712,671,712,712,713,712,755,713,755,711,712,
            576,577,577,598,577,578,577,600,577,599,558,577,275,288,275,276,275,287,
            272,273,273,285,273,274,866,906,866,905,866,904,867,906,866,867,865,866,
            865,904,826,866,826,867,864,904,864,903,862,864,863,864,864,865,824,864,
            829,869,828,869,869,870,869,908,946,982,982,983,944,982,981,982,982,1019,
            945,982,731,776,730,776,775,776,776,821,776,777,690,691,690,692,691,692,
            653,691,651,691,652,691,619,620,594,619,593,619,618,648,648,649,618,649,
            648,688,590,617,616,617,617,648,616,648,617,618,650,651,620,650,618,650,
            649,650,650,689,619,650,618,619,685,727,684,685,685,729,685,686,645,685,
            685,728,234,235,211,234,234,261,233,234,210,234,234,260,2,263,2,3,
            436,459,436,460,435,436,436,437,416,436,417,436,388,400,387,388,388,389,
            389,400,401,402,390,401,401,417,400,401,389,401,79,583,583,608,83,804,
            84,804,83,84,758,802,757,758,757,802,758,804,758,803,803,804,1658,1680,
            1659,1680,1679,1680,1680,1681,1679,1681,1713,1723,1723,1724,1713,1724,137,1723,138,1723,
            137,138,1725,1726,1715,1726,1715,1725,1713,1725,1724,1725,1725,1733,1681,1697,1697,1698,
            1681,1698,1308,1346,1346,1347,1308,1347,1346,1389,1347,1389,1308,1348,1347,1348,1309,1348,
            1310,1348,1309,1310,1308,1309,1388,1433,1387,1388,1388,1389,1387,1389,1388,1434,1527,1567,
            1528,1567,1566,1567,1566,1568,1567,1568,1441,1484,1484,1485,1484,1527,1634,1657,1657,1658,
            1632,1657,1656,1657,1657,1678,1522,1562,1562,1563,1522,1563,1561,1562,1562,1600,1562,1601,
            1524,1565,1564,1565,1565,1604,1565,1566,1525,1565,1481,1523,1480,1523,1482,1523,1522,1523,
            1523,1524,1523,1563,1087,1088,1051,1088,1051,1087,1088,1089,1053,1088,1052,1088,1047,1048,
            1010,1048,1010,1047,1012,1048,1048,1049,1048,1085,1049,1085,974,1011,974,1010,1010,1011,
            1011,1012,976,1011,1011,1048,975,1011,1234,1271,1233,1234,1233,1271,1307,1346,1306,1307,
            1306,1346,1307,1308,1119,1120,1084,1120,1084,1119,243,1189,244,1189,1152,1189,243,1226,
            1189,1226,1386,1431,1431,1432,1276,1277,1276,1316,1275,1276,1275,1277,1276,1315,1201,1239,
            1201,1202,1164,1165,1164,1202,1164,1200,1163,1164,1163,1200,1128,1164,1164,1201,1200,1201,
            1457,1501,1457,1458,1412,1457,1411,1457,1410,1457,1496,1498,1496,1497,1703,1716,1702,1716,
            134,135,135,1742,135,1766,1734,1766,135,1734,1605,1636,1606,1636,1605,1606,1636,1637,
            1635,1636,1632,1633,1601,1633,1603,1633,1633,1634,1633,1657,1744,1750,1744,1745,1744,1748,
            1743,1744,1738,1744,132,1749,133,1749,132,133,1749,1753,1748,1749,1749,1750,1744,1749,
            1513,1514,1514,1554,1514,1555,1514,1556,1558,1596,1559,1596,1557,1596,1597,1629,1597,1628,
            1597,1627,1597,1598,1596,1597,1596,1627,1559,1597,1595,1627,145,1595,146,1595,145,146,
            1594,1595,1595,1596,1557,1595,1470,1513,1470,1512,1424,1468,1422,1424,1475,1476,1432,1475,
            1431,1475,1517,1518,1476,1517,1474,1517,1474,1516,1516,1517,1517,1558,1475,1517,1474,1475,
            217,242,218,242,242,243,1139,1176,1139,1175,1138,1139,1102,1139,1214,1215,1213,1215,
            1179,1215,1215,1216,1215,1253,1066,1103,1066,1102,1102,1103,743,788,787,788,788,832,
            788,834,788,833,833,834,835,836,835,876,790,835,790,836,790,834,834,835,
            756,800,756,801,756,802,756,757,755,756,713,756,714,715,715,716,714,716,
            715,757,715,758,848,889,848,888,888,889,84,1772,889,1772,84,889,711,753,
            753,754,709,753,752,753,753,798,752,798,710,753,710,711,709,710,792,793,
            747,793,747,792,792,838,793,838,792,837,837,838,792,836,349,376,376,377,
            376,665,375,376,348,376,705,748,748,749,705,749,748,793,749,793,747,748,
            704,705,704,748,668,710,669,710,668,669,350,668,668,708,668,709,798,843,
            799,843,703,746,702,703,702,746,745,746,746,748,746,747,663,703,663,664,
            633,663,632,663,631,663,700,743,700,742,700,744,743,744,699,700,1416,1461,
            1416,1462,1416,1463,1415,1416,1416,1417,1374,1416,1420,1467,1420,1466,1420,1465,1420,1421,
            1419,1420,1377,1420,1535,1576,1535,1575,1575,1576,1576,1615,1497,1538,1538,1539,1496,1538,
            1495,1496,1495,1538,1221,1222,1221,1258,1220,1221,1148,1149,1148,1186,1149,1186,1148,1184,
            1147,1148,1147,1184,1112,1148,1149,1150,1150,1186,1150,1151,1150,1188,1150,1187,1114,1150,
            967,1005,86,967,1040,1041,1004,1041,1004,1040,1041,1078,1005,1041,1004,1005,87,1041,
            88,1041,87,88,926,927,926,965,926,964,925,926,887,926,887,925,839,840,
            839,880,840,880,793,794,794,838,794,840,794,795,749,794,794,839,838,839,
            1218,1219,1218,1256,1218,1254,1217,1218,1255,1294,1255,1256,1254,1255,1254,1292,1255,1292,
            1218,1255,1255,1293,1181,1219,1182,1219,1181,1182,1180,1181,1181,1217,1181,1218,606,607,
            606,635,607,635,606,634,352,606,353,606,310,331,310,311,309,310,293,310,
            293,309,294,310,293,294,330,355,330,354,354,355,331,355,330,331,329,330,
            309,330,310,330,291,292,292,308,292,309,292,293,279,292,279,293,636,674,
            636,673,673,674,635,636,607,636,269,281,269,282,269,270,280,294,280,293,
            280,281,279,280,268,280,268,279,267,279,266,267,267,268,670,710,670,711,
            670,712,669,670,670,671,351,670,827,869,827,828,782,827,826,827,827,867,
            868,906,867,868,868,869,868,908,868,907,827,868,731,732,732,733,731,733,
            732,778,732,776,732,777,646,647,616,647,647,648,647,686,647,688,647,687,
            591,617,590,591,567,591,568,591,569,591,1,263,0,1,1,2,78,1773,
            563,1773,78,563,563,583,79,563,355,563,78,355,354,563,354,583,83,759,
            82,83,82,759,716,759,759,804,758,759,715,759,77,355,77,78,1681,1682,
            1682,1698,1663,1664,1639,1663,1662,1663,1637,1663,1637,1662,1638,1663,1701,1716,1701,1715,
            1715,1716,1701,1702,1697,1699,1698,1699,1682,1699,1699,1700,1682,1700,1697,1711,1696,1697,
            1696,1711,139,1711,1712,1723,1712,1713,1711,1712,1697,1712,138,1712,139,1712,138,139,
            1388,1435,1434,1435,1435,1479,1435,1436,1389,1435,1351,1352,1312,1352,1312,1351,1350,1351,
            1312,1350,1350,1392,1351,1392,1348,1391,1347,1391,1602,1603,1564,1602,1562,1602,1601,1602,
            1602,1633,1563,1602,1526,1567,1526,1566,1526,1565,1526,1527,1525,1527,1525,1526,1196,1234,
            1197,1234,1196,1197,1089,1125,1125,1126,1124,1125,1087,1125,1087,1124,1088,1125,1125,1162,
            1124,1162,1311,1350,1310,1311,1310,1350,1311,1312,1270,1271,1233,1270,1270,1311,1271,1311,
            1270,1309,1270,1310,1231,1232,1231,1233,1232,1233,1231,1269,1231,1268,1268,1269,1269,1307,
            1268,1307,1269,1270,1269,1309,1269,1308,1267,1307,1267,1306,1267,1268,1047,1083,1083,1084,
            1083,1119,1156,1157,1120,1157,1120,1156,1119,1156,972,974,972,973,934,972,969,1006,
            968,1006,246,1006,1227,1228,1227,1266,1228,1266,1228,1229,1229,1266,1229,1267,1229,1268,
            1266,1267,1192,1229,1192,1228,1189,1190,1190,1226,1190,1227,1226,1227,1190,1228,1314,1354,
            1314,1315,1314,1353,1314,1352,1352,1353,1201,1238,1238,1239,1238,1275,1237,1238,1237,1275,
            1199,1238,1199,1237,1200,1238,1199,1200,1199,1236,1236,1237,1236,1273,1237,1273,1198,1236,
            1197,1198,1197,1236,1198,1199,1198,1200,1455,1456,1456,1499,1456,1457,1456,1501,1456,1500,
            1410,1456,1451,1496,1452,1496,1451,1452,1405,1451,1450,1451,1451,1495,1717,1728,1717,1718,
            1703,1717,1716,1717,1661,1662,1637,1661,1636,1661,1474,1515,1473,1474,1473,1515,1515,1516,
            1515,1556,1514,1515,1423,1424,1379,1424,1379,1423,1422,1423,238,1423,1424,1469,1468,1469,
            1469,1512,1469,1470,1430,1474,1430,1473,1430,1475,1429,1430,1430,1431,215,216,216,239,
            216,240,239,240,195,216,196,216,216,217,217,240,240,241,217,241,240,1300,
            241,1300,241,242,1382,1383,1382,1429,1383,1429,1382,1428,240,1340,240,1381,1340,1381,
            1300,1340,1340,1382,1381,1382,1340,1383,1383,1384,1384,1429,1384,1430,1384,1431,1067,1103,
            1066,1067,1139,1140,1102,1140,1103,1140,1139,1177,1176,1177,1177,1213,1140,1177,1141,1177,
            1140,1141,789,790,745,790,745,789,788,789,743,789,744,789,789,834,835,875,
            875,876,875,915,875,914,804,849,84,849,849,889,848,849,803,849,790,791,
            791,836,791,792,745,791,747,791,746,791,376,666,665,666,666,704,666,706,
            377,666,666,705,844,845,799,844,843,844,920,958,958,959,920,959,631,662,
            661,662,662,663,662,703,662,702,660,700,660,699,659,660,659,699,629,660,
            660,661,701,744,701,702,700,701,662,701,660,701,661,701,1536,1576,1535,1536,
            1493,1536,1576,1577,1577,1615,1577,1616,1577,1617,1185,1223,1185,1222,1185,1221,1185,1186,
            1184,1185,1184,1221,1148,1185,1183,1219,1183,1220,1183,1221,1182,1183,1183,1184,1182,1184,
            966,967,928,967,928,966,965,966,966,1003,966,1005,1003,1004,966,1004,889,929,
            888,929,928,929,929,967,85,929,85,889,86,929,85,86,958,995,959,995,
            924,926,924,925,837,878,838,878,839,878,1145,1181,1145,1182,1145,1180,1142,1178,
            1141,1142,1141,1178,1178,1215,1178,1179,1177,1178,1032,1069,1033,1069,1032,1033,1031,1032,
            1031,1069,353,582,354,582,582,606,582,583,582,608,582,607,607,608,607,637,
            608,637,636,637,637,674,80,637,80,1774,637,1774,81,637,592,619,592,593,
            591,592,592,617,592,618,569,592,76,1775,356,1775,76,356,356,357,77,356,
            355,356,332,356,331,356,1682,1683,1662,1683,1662,1682,1663,1683,1664,1683,1683,1700,
            1701,1714,1700,1701,1700,1714,1699,1714,1714,1715,1699,1713,1713,1714,1714,1725,1393,1438,
            1392,1393,1392,1438,1351,1393,1389,1390,1347,1390,1390,1391,1390,1435,1390,1436,1349,1350,
            1349,1392,1349,1391,1348,1349,1391,1392,1310,1349,1124,1161,1161,1162,1161,1198,1162,1198,
            1161,1196,1161,1197,1123,1124,1087,1123,1085,1121,1084,1121,1120,1121,1121,1123,1121,1122,
            1122,1123,1157,1158,1120,1158,1122,1158,1158,1159,1122,1159,1157,1194,1158,1194,1159,1194,
            1121,1158,1272,1311,1272,1312,1271,1272,1157,1193,1193,1194,1193,1232,1193,1231,1194,1232,
            1195,1232,1194,1195,1195,1196,1195,1234,1159,1195,1159,1196,1195,1233,1046,1047,1010,1046,
            1046,1083,1082,1083,1082,1119,1155,1156,1155,1157,933,971,934,971,933,934,971,972,
            1080,1117,1080,1116,1116,1117,245,1079,1079,1116,1079,1080,1043,1080,1043,1079,1153,1189,
            1152,1153,1153,1190,1274,1275,1237,1274,1273,1274,1274,1276,1234,1235,1197,1235,1235,1236,
            1235,1271,1235,1273,1235,1272,1272,1273,1450,1494,1449,1494,1451,1494,1493,1494,1494,1495,
            1494,1536,1495,1536,1716,1727,1715,1727,1717,1727,1726,1727,1727,1735,1727,1728,1660,1661,
            1660,1662,1660,1680,1660,1681,1659,1661,1659,1660,1472,1515,1472,1473,1428,1472,1428,1471,
            1471,1472,1472,1514,1470,1472,1470,1471,1426,1470,1426,1471,1426,1469,1385,1431,1385,1386,
            1384,1385,915,954,953,954,991,992,953,992,955,992,992,993,955,993,992,1028,
            993,1028,954,992,954,955,993,1029,1028,1029,1029,1065,1029,1066,1029,1067,1104,1140,
            1103,1104,1104,1142,1104,1141,873,874,874,914,874,875,833,874,835,874,834,874,
            846,886,886,887,846,887,886,925,845,886,844,886,881,920,920,921,881,921,
            883,884,883,923,884,923,844,884,843,884,882,883,882,921,883,921,881,882,
            1537,1538,1495,1537,1536,1537,1537,1576,1537,1577,996,1032,996,1033,995,996,995,1032,
            959,996,996,1034,1033,1034,957,995,957,958,963,1001,964,1001,963,964,1039,1040,
            1039,1076,1039,1075,837,877,876,877,877,878,839,879,879,880,878,879,877,879,
            1145,1146,1146,1182,1110,1146,1146,1147,1108,1146,1108,1145,1109,1146,1109,1110,1108,1109,
            1071,1107,1107,1108,1071,1108,1071,1109,1072,1109,1071,1072,1144,1145,1108,1144,1144,1180,
            1107,1144,1143,1180,1143,1179,1143,1178,1142,1143,1143,1144,1069,1070,1033,1070,1070,1071,
            1070,1107,1664,1684,1684,1685,1683,1684,1684,1702,1684,1700,1684,1701,1393,1439,1438,1439,
            1439,1484,1439,1483,1483,1484,1438,1483,1394,1395,1353,1394,1393,1394,1351,1394,1352,1394,
            1437,1481,1436,1437,1390,1437,1391,1437,1122,1160,1159,1160,1160,1161,1124,1160,1123,1160,
            1160,1196,1086,1123,1086,1087,1051,1086,1049,1086,1085,1086,1050,1086,1229,1230,1192,1230,
            1193,1230,1230,1231,1192,1193,1230,1268,1009,1046,1009,1010,1045,1082,1045,1083,1045,1046,
            1009,1045,1009,1044,1044,1045,1118,1155,1118,1156,1118,1119,1082,1118,1082,1117,1117,1118,
            969,970,933,970,970,971,970,1006,1042,1079,1042,1043,1006,1042,246,1042,245,1042,
            1155,1191,1191,1192,1155,1192,1153,1191,1190,1191,1191,1228,1274,1313,1313,1314,1274,1314,
            1272,1313,1312,1313,1313,1352,1273,1313,1382,1427,1381,1427,1427,1428,1427,1471,1426,1427,
            1379,1425,239,1425,1424,1425,1425,1469,1425,1426,1344,1386,1344,1387,1344,1385,1340,1341,
            1300,1341,1341,1383,1068,1104,1068,1103,1067,1068,1031,1068,1031,1067,1068,1069,885,886,
            885,925,884,885,885,923,885,924,923,924,844,885,797,843,797,798,752,797,
            796,797,842,884,842,883,842,882,842,843,797,842,840,841,796,841,797,841,
            841,842,841,882,841,880,841,881,880,881,1538,1578,1539,1578,1537,1578,1578,1579,
            1577,1578,1578,1617,924,962,962,963,924,963,923,962,920,960,959,960,921,960,
            996,997,959,997,961,997,997,998,961,998,997,1034,998,1034,960,997,960,961,
            955,994,993,994,957,994,994,995,1002,1003,964,1002,1001,1002,1001,1038,1002,1038,
            1002,1039,1038,1039,1002,1004,1074,1075,1074,1111,1039,1074,1038,1074,999,1036,998,999,
            998,1036,961,999,962,999,963,999,961,962,875,916,915,916,916,954,876,916,
            877,916,881,919,880,919,879,919,919,920,919,958,918,957,918,958,918,919,
            879,918,1035,1071,1035,1072,1035,1036,1036,1072,1034,1035,1033,1035,998,1035,1070,1106,
            1106,1107,1106,1144,1106,1143,1106,1142,1440,1484,1440,1441,1439,1440,1395,1440,1393,1440,
            1394,1440,1043,1081,1044,1081,1043,1044,1045,1081,1080,1081,1081,1082,1081,1117,1118,1154,
            1154,1155,1154,1191,1153,1154,1117,1154,1152,1154,1008,1009,1008,1044,972,1009,972,1008,
            971,1008,970,1008,1380,1427,1380,1426,1380,1425,1380,1381,240,1380,239,1380,1344,1345,
            1345,1387,1345,1346,1306,1345,1301,1341,1300,1301,241,1301,242,1301,922,962,922,923,
            922,960,921,922,883,922,922,961,994,1030,993,1030,1029,1030,1030,1032,1030,1031,
            1030,1067,1073,1109,1072,1073,1073,1074,1073,1111,1073,1110,1036,1037,1037,1072,1037,1074,
            1037,1038,1037,1073,1000,1001,1000,1038,999,1000,1000,1036,1000,1037,963,1000,917,954,
            917,955,916,917,877,917,1068,1105,1104,1105,1105,1106,1070,1105,1069,1105,1105,1142,
            970,1007,1006,1007,1007,1008,1007,1042,1007,1044,1007,1043,918,956,956,957,917,956,
            917,918,955,956,956,994,1267,1305,1266,1305,1305,1306,1305,1345,1304,1345,1304,1344,
            1304,1305,1227,1264,1226,1264,1301,1302,1302,1341,1263,1264,1263,1303,1264,1303,1263,1302,
            1263,1301,1302,1303,242,1263,1265,1305,1265,1266,1264,1265,1265,1303,1265,1304,1303,1304,
            1227,1265,1302,1342,1341,1342,1342,1383,1342,1384,1342,1385,1225,1263,242,1225,243,1225,
            1225,1226,1225,1264,1304,1343,1343,1344,1342,1343,1302,1343,1303,1343,1343,1385,535,552,
            535,536,1643,1666,987,1025,157,168,156,157,380,393,380,381,384,395,383,384,
            872,910,911,948,1246,1285,896,933,857,895,549,566,720,764,719,720,511,520,
            162,175,162,163,1487,1528,1407,1452,1452,1453,1652,1673,1018,1056,1330,1371,1132,1167,
            1209,1245,1261,1339,523,535,271,272,272,283,573,597,810,852,677,719,1544,1586,
            1550,1589,1361,1402,386,399,386,387,1518,1560,942,978,1338,1376,266,289,266,277,
            154,177,154,165,658,699,658,659,628,658,689,731,690,735,159,160,160,171,
            1498,1542,1568,1605,1066,1101,848,887,705,750,1535,1574,1224,1260,1254,1290,674,714,
            274,275,275,286,864,902,378,401,378,389,1679,1697,1484,1525,1453,1496,704,746,
            269,280,268,269,1699,1712,1233,1269,1238,1277,1163,1198,1635,1661,924,964,1178,1213,
            1155,1193,1274,1315,1727,1737,1660,1682,1472,1513,1146,1184,1437,1438,1437,1483,1392,1437,
            1086,1121,974,1009,1002,1040,1035,1070,1116,1154,1345,1389,995,1030,879,917,36,1759,
            152,1760,144,1761,28,1762,52,1763,128,1764,44,1765,136,1766,101,1767,103,1768,
            100,1769,97,1770,93,1771,85,1772,79,1773,81,1774,77,1775,89,1776,
        };

    }
}
