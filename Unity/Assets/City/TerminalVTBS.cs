using System;
using UnityEngine;

namespace ReCivil
{
    // Suvarnabhumi. The terminal grid runs 14.39 degrees clockwise from true north.
    // Footprints, gate positions and stand centre lines © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalVTBS : Form
    {
        public const double Lat=13.6915312, Lon=100.7505438;
        const float Spin=-0.2511528794f, Tau=6.28318530718f;
        const int Cream=0xdfdfd9,Alloy=0xc5c9cb,Stone=0xb9b7af,GlassBlue=0x385962;
        const int Roof=0x9b9faa,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x3b6978,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xe6b548;
        const float Degree=Tau/360f;
        readonly bool near;
        readonly float cr,sr;
        TerminalVTBS(Batch target,Vector3 position,float radians,bool detail) : base(target,position,radians+Spin) {
            near=detail;
            cr=Mathf.Cos(Spin+radians);sr=Mathf.Sin(Spin+radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalVTBS(target,origin,radians,detail);
            form.Shells();
            form.Vaults();
            form.Parasol();
            form.Midfield();
            form.Curb();
            form.Towers();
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
                if(Partitions[shape]>=4)continue;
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


        // Keep the fixed passenger galleries above their service lanes. The same
        // surveyed wall and slab rings are retained at both viewing distances.
        static readonly float[] Slab={6.63f,6.23f,9.84f,17.2f,12.65f,22.7f,22.7f,18.1f,17.65f,-.014f};
        void Shells() {
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                int k=Partitions[shape],first=Partitions[shape+1];
                float y=Slab[k],lo=k==2?4.76f:k==3?5.22f:-1.23f;
                for(int i=Partitions[shape+4];i<Partitions[shape+5];i+=3) {
                    var a=Point(Index[i]);var b=Point(Index[i+1]);var c=Point(Index[i+2]);
                    if(k==9){Tri(Y(a,y),Y(b,y),Y(c,y),0xb4b1a9,43);continue;}
                    Tri(Y(a,y),Y(b,y),Y(c,y),k==0?0x9fa6a5:k==1?0x929b9e:k==2?0xacb4b5:k==3?0xc2c8c8:k==4?0xb9bcb9:0x939896,40);
                    if(lo>0) {
                        if(Cross(b-a,c-a)<0)m.Tri(At(Y(a,lo)),At(Y(b,lo)),At(Y(c,lo)),0x777f83,42);
                        else m.Tri(At(Y(a,lo)),At(Y(c,lo)),At(Y(b,lo)),0x777f83,42);
                    }
                }
                if(k==9)continue;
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
            float length=(a-b).magnitude;var along=(b-a)/length;
            bool service=k<2||k==4,flight=k==2||k==3;
            float sill=lo>0?lo+.59f:k==4?3.95f:.56f;
            Band(a,b,n,lo,sill,service?0xb1ada4:0x9aa1a2,43);
            Band(a,b,n,sill,y-.71f,k==0?0xbab5a8:k==4?0x999e9c:k==2?0x71818a:k==3?0x53666d:k==8?0x374e58:0x4c575c,service?43:16);
            Band(a,b,n,y-.71f,y,k==0?0x787c7a:0xc2c6c2,41);
            if(k>=5)for(float h=3.4f;h<y-1.3f;h+=3.16f)Band(a,b,n,h-.84f,h+.25f,k==8?0xb1babd:0xc8c9c3,43,.114f);
            if(!near||length<1.27f)return;
            if(flight) {
                Band(a,b,n,lo+1.39f,lo+1.63f,Silver,41,.08f);
                Band(a,b,n,y-1.19f,y-.73f,Alloy,41,.08f);
                if(k==3)Band(a,b,n,10.23f,10.67f,Silver,41,.097f);
            }
            int count=Math.Max(1,(int)Math.Round(length/(service?10.35f:flight?3.1f:8.73f)));
            for(int i=0;i<count;i++) {
                var c=Between(a,b,(i+.5f)/count);
                float w=flight?.094f:service?.217f:.42f;
                Band(c-along*w,c+along*w,n,lo,y,service?0x999a93:0xb9bfc0,41,.16f);
                if(k==3&&length>8) {
                    var foot=Between(a,b,i/(float)count)+n*.12f;
                    var end=Between(a,b,(i+1)/(float)count)+n*.12f;
                    Strap(Y(foot,i%2==0?6.14f:16.4f),Y(end,i%2!=0?6.14f:16.4f),n,.18f,0x94a0a3);
                }
                if(!service||length/count<8||i%3!=1)continue;
                var door=c+along*2.15f;var l=door-along*1.75f;var r=door+along*1.75f;
                Band(l,r,n,.25f,3.9f,0x6e7475,40,.123f);
                Band(l,r,n,3.9f,4.45f,Graphite,41,.17f);
                for(int s=-1;s<2;s+=2) {
                    var v=door+along*(s*2.11f)+n*.51f;
                    Tube(Y(v,0),Y(v,1.24f),.112f,Yellow);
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

        // Five-pin enclosure. Half-section ordinates are read from the architect's
        // concourse section, scaled to the documented 40.25 m bearing separation.
        static readonly float[] ProfileX={0,2.69f,5.36f,8.02f,10.64f,13.14f,15.54f,17.79f,19.88f,22.04f,23.69f,24.34f,24.47f,24.09f,23.23f,21.84f,20.125f};
        static readonly float[] ProfileY={29.52f,29.39f,29.04f,28.57f,27.92f,27.11f,26.11f,24.89f,23.4f,21.43f,19.07f,17.01f,14.93f,12.88f,10.92f,8.92f,7.01f};
        static readonly float[] Fabric={.487f,.48f,.468f,.449f,.426f,.4f,.372f,.342f,.31f,.277f,.243f,.207f,.171f,.134f,.095f,.056f,.017f};
        static Vector3 Arc(Vector3 p,Vector3 d,int j,bool glass) {
            int i=Math.Abs(j);float side=j<0?-1:1;
            var a=p+Normal(d)*(side*ProfileX[i]);a.y=ProfileY[i];
            if(glass) {
                float f=Mathf.Sin(i*.175f);
                a-=Normal(d)*(side*2.13f*f);a.y-=Mathf.Cos(i*.104f)*(1.01f+1.19f*f);
                if(i==16){a.y=6.66f;a=p+Normal(d)*(side*20.125f)+Vector3.up*a.y;}
            }
            return a;
        }
        static Vector3 WebNormal(Vector3 d,int j) {
            return Vector3.up*Mathf.Cos(j*.1265f)+Normal(d)*Mathf.Sin(j*.1265f);
        }
        void Vaults() {
            var west=P(-404.4f,-2.96f);var east=P(405.1f,-5.78f);
            var across=(east-west).normalized;var front=Normal(across);
            Vault(west-across*25.5f,P(-710.1f,-1.9f),10,true);
            Vault(east+across*25.5f,P(707.9f,-6.8f),10,true);
            Vault(west+across*25.5f,east-across*25.5f,28,false);
            Vault(west+front*25.5f,P(-402.8f,456.1f),16,true);
            Vault(east+front*25.5f,P(403.97f,453.68f),16,true);
            Vault(west-front*25.5f,P(-405.86f,-495.72f),17,true);
            Vault(east-front*25.5f,P(409.14f,-492.7f),17,true);
            Crossing(west,across);Crossing(east,across);
        }
        void Crossing(Vector3 c,Vector3 d) {
            var n=Normal(d);
            for(int quarter=0;quarter<4;quarter++) {
                var head=quarter==0?d:quarter==1?n:quarter==2?-d:-n;
                var cross=Normal(head);
                for(int s=-1;s<=1;s+=2) {
                    var r=c+head*25.5f;
                    for(int j=0;j<16;j++) {
                        var a=Arc(r,head,s*j,true);var b=Arc(r,head,s*(j+1),true);
                        var u=a-head*(25.5f-Vector3.Dot(a-r,cross)*s);
                        var v=b-head*(25.5f-Vector3.Dot(b-r,cross)*s);
                        Wall(u,a,b,v,WebNormal(head,s*j),0x59757d,18);
                        if(!near)continue;
                        if(s==1)Tube(Up(u,.094f),Up(v,.094f),.188f,Silver);
                        if(j>0||s==1)Tube(Up(u,.079f),Up(a,.079f),.083f,Alloy,3);
                        for(int k=1;k<7;k++) {
                            var h=Between(u,a,k/7f);var p=Between(v,b,k/7f);
                            Strap(Up(h,.074f),Up(p,.074f),WebNormal(head,s*j),.115f,Silver);
                        }
                    }
                }
            }
        }
        void Vault(Vector3 a,Vector3 b,int bays,bool cap) {
            var axis=(b-a).normalized;var cross=Normal(axis);var pitch=(b-a).magnitude/bays;
            int step=near?1:4;
            for(int j=-16;j<16;j+=step) {
                var u=Arc(a,axis,j,true);var v=Arc(a,axis,j+step,true);
                var l=Arc(b,axis,j,true);var r=Arc(b,axis,j+step,true);
                var n=WebNormal(axis,j+step/2);
                Wall(u,l,r,v,n,Math.Abs(j+.5f)==11.5f||Math.Abs(j+.5f)==12.5f?0x586e77:Math.Abs(j)>12?0x263840:0x384e5a,18);
                if(near && j!=-16)Strap(u+n*.052f,l+n*.052f,n,.115f,0x77868b);
                if(!cap)continue;
                var center=Y(b,14.39f);
                if(Vector3.Dot(Vector3.Cross(l-center,r-center),axis)>0)m.Tri(At(center),At(l),At(r),0x475e6a,18);
                else m.Tri(At(center),At(r),At(l),0x475e6a,18);
                Tube(l,r,near?.34f:.23f,0xb0b6b8);
                if(near && j%4==0)Tube(l+axis*.21f,Y(b+cross*j*.57f,6.71f)+axis*.21f,.126f,Alloy);
            }
            if(cap) {
                var c=Y(b,14.39f);var l=b-cross*20.125f;var r=b+cross*20.125f;
                Wall(c-cross*.011f,c+cross*.011f,Y(r,6.66f),Y(l,6.66f),axis,0x475e6a,18);
                if(near)for(float h=7.31f;h<27;h+=2.3f) {
                    float w=h<19?20.1f:Mathf.Sqrt(1-Sq((h-17)/12))*19.3f;
                    Band(b-w*cross,b+w*cross,axis,h,h+.17f,Silver,41,.25f);
                }
            }
            for(int k=0;k<bays;k++) {
                var p=Between(a,b,(k+.5f)/bays);
                for(int j=-16;j<16;j+=step) {
                    var l=Arc(p,axis,j,false);var r=Arc(p,axis,j+step,false);
                    float w=pitch*Fabric[Math.Abs(j)],v=pitch*Fabric[Math.Abs(j+step)];
                    var n=WebNormal(axis,j+step/2);
                    int panels=near?3:1;
                    for(int i=0;i<panels;i++) {
                        float ta=2f*i/panels-1,tb=2f*(i+1)/panels-1;
                        Vector3 u=Cloth(l,axis,j,w,ta),z=Cloth(r,axis,j+step,v,ta);
                        Vector3 h=Cloth(l,axis,j,w,tb),o=Cloth(r,axis,j+step,v,tb);
                        Wall(u,z,o,h,n,0xe0e2df,42);
                        if(near&&i>0)Strap(u+n*.034f,z+n*.034f,n,.061f,0xc1c8c7);
                    }
                    if(!near)continue;
                    for(int s=-1;s<2;s+=2) {
                        var u=l+axis*(s*w);var z=r+axis*(s*v);
                        var g=Arc(p,axis,j,true)+axis*(s*w);
                        var h=Arc(p,axis,j+1,true)+axis*(s*v);
                        var lead=axis*(s*.57f);
                        Tube(u,z,.164f,0xb3babe,3);
                        Strap(g+lead,h+lead,n,.29f,0xaebcbd);
                        if(j%2==0)Tube(g+lead,z,.114f,Alloy,3);
                        else Tube(u,h+lead,.114f,Alloy,3);
                        var y=Arc(p+axis*(pitch*.25f*s),axis,j,true)+n*.037f;
                        var e=Arc(p+axis*(pitch*.25f*s),axis,j+1,true)+n*.037f;
                        Strap(y,e,n,.091f,0x758389);
                    }
                }
                if(!near)continue;
                for(int s=-1;s<=1;s+=2) {
                    var toe=p+cross*(s*20.125f);var e=axis*1.09f;
                    Band(toe-e,toe+e,s*cross,6.5f,7.63f,Charcoal,41,.19f);
                }
                var beacon=Arc(p+axis*(pitch*.481f),axis,0,false);
                Tube(beacon,Up(beacon,1.09f),.086f,Silver);
                if(k%3==0)Drum(5,.18f,.14f,30.55f,30.86f,0xe45037,5,beacon.x,beacon.z);
            }
        }
        static Vector3 Cloth(Vector3 p,Vector3 axis,int j,float w,float t) {
            // Curved, anticlastic panels tighten into the narrow bearing at the sill.
            float sag=(1-t*t)*w*.079f;
            return p+axis*(w*t)-WebNormal(axis,j)*sag;
        }

        const float HallX=-2.5f,HallZ=98.5f;
        // The eight variable-depth longitudinal primary trusses carry a second
        // field of tilted blades. The check-in hall itself stops well short of them.
        void Parasol() {
            const float e=HallX+222,w=HallX-222,n=HallZ+55.5f,s=HallZ-55.5f;
            Curtain(P(w,n),P(e,n),P(0,1));Curtain(P(e,s),P(w,s),P(0,-1));
            Curtain(P(e,n),P(e,s),P(1,0));Curtain(P(w,s),P(w,n),P(-1,0));
            Box(444,111,34.66f,35.14f,0x74878b,18,HallX,HallZ);
            Box(454,27,6.6f,12.68f,0x475e64,16,HallX,31);
            Box(454.8f,27.7f,12.68f,13.34f,0xb2b6b6,41,HallX,31);
            for(int i=0;i<8;i++) {
                float x=HallX+(i-3.5f)*81;
                for(int j=-1;j<=1;j+=2) {
                    float z=HallZ+j*63;
                    for(int q=-1;q<=1;q+=2) {
                        Loft(Rect(2.14f,3.11f,-1.15f,x+q*5.76f,z),Rect(2.11f,2.8f,19.2f,x+.99f*q,z),0xa4acaf,41,false);
                        Loft(Rect(2.11f,2.8f,19.2f,x+.99f*q,z),Rect(2.41f,2.86f,34.68f,x+q*5.3f,z),0xbdc3c3,41,false);
                        if(near)Tube(V(x+q*5.3f,34.33f,z),V(x+q*3.7f,40.48f,z+j*8.3f),.64f,0xa2acaf);
                    }
                    Box(4.8f,3.35f,18.4f,20,Silver,41,x,z);
                    Box(13.42f,4.21f,34.15f,36.18f,Silver,41,x,z);
                    if(near && i>0 && i<7) {
                        Tube(V(x,18.44f,z),V(x+5.8f,33.21f,z),.2f,0x707e85);
                        Tube(V(x,18.44f,z),V(x-5.8f,33.21f,z),.2f,0x707e85);
                    }
                }
                Spine(x);
            }
            for(int end=-1;end<=1;end+=2) {
                float z=HallZ+105*end;
                var a=P(HallX-283.5f,z);var b=P(HallX+283.5f,z);
                Band(a,b,P(0,end),39.2f,41.91f,0xb5bbb9,41);
                Band(a,b,P(0,end),39.1f,39.31f,Graphite,41,.11f);
                if(near)Band(a,b,P(0,end),39.15f,39.23f,0x748dd1,5,.18f);
            }
            if(!near) {
                Box(566.9f,209.9f,40.3f,41.16f,0x8b9497,40,HallX,HallZ);
                for(int i=0;i<26;i++) {
                    float z=HallZ-101.25f+i*8.1f;
                    Ribbon(V(HallX-280.5f,41.21f,z),V(HallX+280.5f,41.21f,z),4.9f,0xa7afaf,41);
                }
                return;
            }
            // The thin glass plane under the louvres is visible through their gaps.
            var ll=V(HallX-280.5f,40.87f,HallZ-104.94f);var rr=ll+P(561,0);
            Top(ll,rr,rr+P(0,209.88f),ll+P(0,209.88f),0x6a7e84,18);
            Wall(Up(ll,-.16f),Up(rr,-.16f),Up(rr,-.16f)+P(0,209.88f),Up(ll,-.16f)+P(0,209.88f),-Vector3.up,0x526169,18);
            for(int k=0;k<70;k++) {
                float z=HallZ-103.5f+k*3;
                var a=V(HallX-280.5f,42.15f,z-1.2f);var b=a+P(561,0);var dir=V(0,1.24f,2.23f);
                Top(a,b,b+dir,a+dir,0xabb3b2,41);
                Wall(Up(a,-.18f),Up(b,-.18f),Up(b+dir,-.18f),Up(a+dir,-.18f),-Vector3.up,0x7c898c,41);
                Wall(a+dir,b+dir,Up(b+dir,-.18f),Up(a+dir,-.18f),P(0,1),0xd1d3ce,41);
                Wall(a,b,Up(b,-.18f),Up(a,-.18f),P(0,-1),Alloy,41);
                for(int i=0;i<15;i++) {
                    float x=HallX+(i-7)*39.96f;
                    Tube(V(x,40.4f,z+1.05f),V(x,43.33f,z+.91f),.113f,Graphite,3);
                }
            }
            for(int x=-10;x<=10;x++) {
                var a=V(HallX+x*27,40.26f,HallZ-104.84f);
                Tube(a,a+P(0,209.68f),.29f,Silver);
            }
            for(int z=-7;z<8;z++) {
                var a=V(HallX-282.9f,40.05f,HallZ+z*14);
                Tube(a,a+P(565.8f,0),.47f,0xabb3b3);
                for(int i=-10;i<=10;i++) {
                    var p=a+P(282.9f+i*27,0);
                    Tube(p-P(13.5f,0),Up(p,-1.81f),.173f,Silver,3);
                    Tube(p+P(13.5f,0),Up(p,-1.81f),.173f,Silver,3);
                }
            }
            Soffit();
            Sign();
        }
        // Sawtooth skylights and suspended struts over the departure pavement.
        void Soffit() {
            for(int k=0;k<5;k++) {
                float z=159.9f+k*8.77f;
                for(int j=0;j<4;j++) {
                    float f=(j-2)*1.92f,g=f+1.92f;
                    var a=V(-228,37.74f-.103f*f*f,z+f);
                    var b=V(-228,37.74f-.103f*g*g,z+g);
                    var d=P(456,0);
                    Wall(a,b,b+d,a+d,-Vector3.up,k%2==0?0x71858b:0x61797e,18);
                    Tube(a,a+d,.169f,0x9aa8ab,4);
                    for(int i=0;i<42;i++) {
                        var x=P((i+.5f)*10.85f,0);
                        Tube(Up(a+x,-.117f),Up(b+x,-.117f),.146f,Silver,3);
                    }
                }
                for(int i=0;i<42;i++) {
                    var a=V(-228+(i+.5f)*10.85f,36.1f,z-3.84f);
                    var b=a+P(0,7.68f);var mid=Y(Between(a,b,.5f),34.94f);
                    Tube(a,mid,.122f,0xb9c0c1,3);Tube(b,mid,.122f,0xb9c0c1,3);
                    Tube(mid,Y(mid,37.68f),.115f,Silver,3);
                    if(i%2==0)Tube(Up(a,-.19f),Y(a,40.88f),.128f,Silver,3);
                }
            }
        }
        void Curtain(Vector3 a,Vector3 b,Vector3 n) {
            Screen(a,b,n,6.55f,34.76f,0x41626b,2.25f,2.45f);
            Band(a,b,n,6.49f,7.02f,Alloy,41,.16f);
            Band(a,b,n,34.56f,35.3f,Silver,41,.14f);
            if(!near)return;
            int count=(int)Math.Round((b-a).magnitude/13.5f);
            for(int k=0;k<count;k++) {
                var p=Between(a,b,(k+.5f)/count);
                var h=Y(p+n*.38f,34.8f);var l=Y(p+n*.38f,6.56f);
                Tube(h,l,.175f,Alloy);
                var mid=Y(p+n*2.07f,21.24f);
                Tube(h,mid,.058f,0xd5d7d1,3);Tube(l,mid,.058f,0xd5d7d1,3);
                for(int j=1;j<6;j++) {
                    var r=Between(l,h,j/6f);
                    Tube(r,r+n*(Math.Min(j,6-j)*.57f),.094f,Silver,3);
                }
            }
        }
        static float Chord(float z) {
            float v=Math.Abs(z);
            return v<=63?32.22f+4.3f*Sq(v/63):34.84f+4.89f*Sq((v-73.5f)/31.5f);
        }
        void Spine(float x) {
            const float DZ=8.75f;
            for(int i=0;i<24;i++) {
                float t=-105+i*DZ;
                var a=V(x,Chord(t),HallZ+t);var b=V(x,Chord(t+DZ),HallZ+t+DZ);
                var p=Y(a,41.24f);var q=Y(b,41.24f);
                Tube(a,b,.74f,0x687780,5);Tube(p,q,.6f,0x9ba6a9);
                if(!near)continue;
                for(int s=-1;s<=1;s+=2) {
                    Vector3 offset=P(s*2.19f,0);
                    Tube(p+offset,q+offset,.43f,Silver);
                    Tube(a,p+offset,.29f,0x89959a);
                    Tube(i%2==0?a:b,(i%2==0?q:p)+offset,.23f,0x95a1a4);
                }
                if(i%6==0) {
                    Tube(p,Up(p,3.92f),.091f,Graphite);
                    Drum(5,.24f,.21f,45.14f,45.48f,0xee432d,5,x,p.z);
                }
            }
        }
        // Freestanding uppercase lettering faces the road, with its own backing rails.
        void Sign() {
            const string text="SUVARNABHUMI AIRPORT";
            for(int i=0;i<text.Length;i++) {
                int code="SUVARNBHMITPO".IndexOf(text[i]);if(code<0)continue;
                string paths=new[]{"4110011232433404","000314344340","002440","042044 1333","040030413202 2244","04004440","040030413202 32433404","0004 4044 0242","0400224044","2024 0040 0444","0040 2024","040030413202","100103143443413010"}[code];
                var center=V(-46.1f-i*6.7f,50.45f,202);
                foreach(string path in paths.Split(' '))for(int j=2;j<path.Length;j+=2) {
                    var a=center-V((path[j-2]-'0')*1.11f,(path[j-1]-'0')*1.49f,0);
                    var b=center-V((path[j]-'0')*1.11f,(path[j+1]-'0')*1.49f,0);
                    Tube(a,b,.459f,0x2d5794,5);
                }
                var f=center-V(2.21f,0,.38f);
                Tube(Y(f,41.32f),Y(f,47.6f),.18f,Silver);
                Tube(Y(f,42.1f)-P(0,5.6f),Y(f,48.75f),.16f,Graphite);
            }
        }

        // SAT-1 broadens through its central third. The visible eaves include
        // end projections beyond the 1,052 m principal structural run.
        static float Breadth(float x) {return 40f-Math.Max(0,Math.Abs(x-6)-181)*.04095f;}
        static float MidZ(float x) {return -1053.79f-.00179f*x;}
        static float EndRise(float x) {return Math.Max(0,Math.Abs(x-6)-181)*.008f;}
        static Vector3 MidArch(float x,float v,float rise) {
            float w=Breadth(x)+1.76f;
            float h=31.45f-EndRise(x)+rise;
            return V(x,h-(8.81f+rise*.4f)*v*v,MidZ(x)+v*w);
        }
        void Midfield() {
            Wing(-538.22f,-175,0,20);
            Wing(-175,187,2.8f,20);
            Wing(187,550.2f,0,20);
            foreach(float joint in new[]{-175,187}) {
                for(int j=-12;j<12;j++) {
                    var a=MidArch(joint,j/12f,0);var b=MidArch(joint,(j+1)/12f,0);
                    var c=MidArch(joint,j/12f,2.8f);var d=MidArch(joint,(j+1)/12f,2.8f);
                    Wall(a,b,d,c,P(joint<0?-1:1,0),0x556e75,18);
                    Tube(c,d,.44f,Alloy);
                    if(near)Tube(a,b,.25f,Silver);
                }
            }
            for(int dir=-1;dir<=1;dir+=2) {
                float x=dir<0?-538.22f:550.2f;
                var axis=P(dir,0);
                for(int j=-12;j<12;j++) {
                    var a=MidArch(x,j/12f,0);var b=MidArch(x,(j+1)/12f,0);
                    Wall(a,b,Y(b,6.14f),Y(a,6.14f),axis,0x8999a1,41);
                    Tube(a,b,.53f,Cream);
                    if(near && j%2==0)Tube(a+axis*.17f,Y(a+axis*.17f,6.22f),.181f,Silver);
                }
                var c=P(x,MidZ(x));var d=P(0,Breadth(x)-2.3f);
                Band(c+d,c-d,axis,9.16f,12.5f,0x4d6168,16,.42f);
                Band(c+d,c-d,axis,12.5f,22.46f,0xd6d8d3,40,.43f);
                if(near)for(int i=0;i<8;i++)Band(c+d,c-d,axis,12.72f+i*1.3f,12.94f+i*1.3f,Silver,41,.52f);
            }
            // Inset scallops sit in front of the darker continuous curtain wall.
            for(int s=-1;s<=1;s+=2)for(int k=-7;k<8;k++) {
                float x=6+k*72.76f;
                int count=near?12:4;
                for(int i=0;i<count;i++) {
                    float a=(i/(float)count-.5f)*72.76f+x;
                    float b=((i+1)/(float)count-.5f)*72.76f+x;
                    var u=Eye(a,x,s);var v=Eye(b,x,s);
                    var l=Y(u,17.66f);var r=Y(v,17.66f);
                    var n=P(0,s);var lip=n*1.13f;
                    Wall(l,u,v,r,n,0x55717c,18);
                    Wall(u+lip,v+lip,v,u,n+Vector3.up,0xb4bcbe,41);
                    Wall(u+lip,v+lip,Up(v+lip,-.35f),Up(u+lip,-.35f),n,Silver,41);
                    if(!near)continue;
                    Tube(u+lip,v+lip,.158f,Cream);
                    if(i%2==0)Tube(l+n*.13f,u+n*.13f,.13f,Silver);
                    for(int j=0;j<4;j++) {
                        var h=Between(l,u,(j+.62f)*.23f)+n*.73f;
                        var q=Between(r,v,(j+.62f)*.23f)+n*.73f;
                        Wall(h,q,Up(q,-.23f),Up(h,-.23f),n,0xc8cdcd,41);
                        Top(h,q,q+n*.68f,h+n*.68f,0xbfc7c7,41);
                    }
                }
            }
        }
        static Vector3 Eye(float x,float mid,float s) {
            var p=MidArch(x,s,Math.Abs(x-6)<181?2.8f:0);
            return V(x,18.76f+(p.y-18.42f)*Mathf.Sqrt(Math.Max(0,1-Sq((x-mid)/36.38f))),p.z+s*.36f);
        }
        void Wing(float x0,float x1,float rise,int bays) {
            const int steps=9;
            int divisions=near?bays:4;
            for(int k=0;k<divisions;k++) {
                float a=x0+(x1-x0)*k/divisions,b=x0+(x1-x0)*(k+1)/divisions;
                for(int j=-steps;j<steps;j++) {
                    float p=j/(float)steps,q=(j+1)/(float)steps;
                    var u=MidArch(a,p,rise);var v=MidArch(b,p,rise);
                    var g=MidArch(a,q,rise);var h=MidArch(b,q,rise);
                    Top(u,v,h,g,rise>0?0xd1d6d6:0xcdd3d5,40);
                    if(!near)continue;
                    if(j%2==0)Ribbon(Up(u,.05f),Up(v,.05f),.105f,0x9ea8ac,41);
                    if(k%2==1)Ribbon(Up(u,.047f),Up(g,.047f),.105f,0xa2adaf,41);
                }
                for(int s=-1;s<=1;s+=2) {
                    var u=MidArch(a,s,rise);var v=MidArch(b,s,rise);
                    var n=P(0,s);var t=Flat(u)-n*1.7f;var q=Flat(v)-n*1.7f;
                    Screen(t,q,n,6.1f,17.9f,0x385461,3.31f,3.27f);
                    Wall(Y(t,17.77f),Y(q,17.77f),v,u,n,0xb5bfc4,41);
                    Band(t,q,n,10.22f,11.74f,0x9da7aa,41,.15f);
                    var wing=Y(t,17.83f)+n*2.82f;var other=Y(q,17.83f)+n*2.82f;
                    Top(wing,other,Y(q,17.83f),Y(t,17.83f),Silver,41);
                    Wall(wing,other,Up(other,-.54f),Up(wing,-.54f),n,0xc2cbcc,41);
                    if(!near)continue;
                    var c=MidArch((a+b)*.5f,.112f*s,rise);
                    Box(2.41f,1.87f,c.y-.27f,c.y+.36f,0xa5afb1,41,c.x,c.z);
                    Box(1.86f,1.42f,c.y+.36f,c.y+.48f,0x45606c,18,c.x,c.z);
                    Tube(Y(t+n*.51f,.08f),Y(t+n*.51f,17.1f),.413f,0xc2c6c2,5);
                    Tube(Y(t+n*.51f,12.75f),Up(wing,-.17f),.26f,Alloy);
                }
            }
        }

        void Curb() {
            // Divided arrivals and departures with an open ground-level service route.
            for(int tier=0;tier<2;tier++) {
                float h=tier==0?7.36f:14.97f;
                var a=V(-237,h,201.35f);var b=V(237,h,201.35f);
                Deck(a,b,34.7f,1.13f,0x6e7779);
                Deck(V(-237,h+.13f,168.83f),V(237,h+.13f,168.83f),30.39f,1.24f,0xb2b2ab);
                foreach(float z in new[]{184.13f,201.37f,218.51f}) {
                    var u=V(-237,h,z);var v=V(237,h,z);
                    Deck(Up(u,.25f),Up(v,.25f),z==201.37f?2.26f:.51f,.27f,0xb8bbb9);
                    if(near) {
                        for(int j=0;j<56;j++) {
                            var l=Between(u,v,j/56f);
                            if(z==184.13f&&j%5<2)continue;
                            Tube(l,Up(l,1.33f),.088f,Silver);
                            Tube(Up(l,1.31f),Up(l+P(8.46f,0),1.31f),.088f,Silver,3);
                        }
                    }
                }
                if(near) {
                    for(int j=0;j<46;j++)foreach(float z in new[]{189.04f,194.62f,206.8f,212.15f}) {
                        var u=V(-235.76f+10.25f*j,h+.028f,z);
                        Ribbon(u,u+P(5.32f,0),.178f,Cream,41);
                    }
                    for(int j=0;j<10;j++)Portal((j-4.5f)*44.2f,h,tier==1,j+1);
                }
                for(int s=-1;s<=1;s+=2)Flyover(s,h,tier);
            }
            for(int j=-9;j<=9;j++)foreach(float z in new[]{181f,201.35f,218.3f}) {
                float x=j*24.78f;
                for(int s=-1;s<=1;s+=2) {
                    var low=Rect(2,2.01f,-.45f,x+s*1.12f,z);
                    var joint=Rect(1.87f,1.96f,7.02f,x+s*3.52f,z);
                    Loft(low,joint,0xb2b3ad,43,false);
                    Loft(joint,Rect(2.09f,2.03f,14.36f,x+s*7.85f,z),0xc0c0b9,43,false);
                }
            }
            for(int s=-1;s<=1;s+=2) {
                Passage(P(s*137,217),P(s*137,245.55f),9.12f,6.51f,11.91f);
                var a=V(s*105,22.8f,243.4f);
                for(int i=0;i<7;i++) {
                    float z=251+i*22.44f;
                    if(near) {
                        Ribbon(Y(P(a.x-50,z),22.78f),Y(P(a.x+47,z),22.78f),.144f,Cream);
                        for(int j=-17;j<18;j++) {
                            var p=V(a.x+j*2.69f,22.76f,z);
                            Ribbon(p-P(0,5.1f),p+P(0,5.1f),.124f,0xd9d9c8);
                        }
                    }
                }
                Box(12.24f,51.33f,22.67f,25.01f,0xb4bcc0,40,a.x,326);
                for(int j=0;j<4;j++)Equipment(a.x,306+j*13.17f,25.01f);
                if(near)Courtyard(s);
            }
            if(near) {
                for(int i=0;i<6;i++)Equipment(-9.1f,-308-31*i,12.65f);
                for(int i=0;i<5;i++)Equipment(9.33f,-306-31*i,12.65f);
            }
        }
        void Portal(float x,float h,bool top,int number) {
            var n=P(0,1);var p=P(x,157.1f);
            var w=P(8.19f,0);
            Band(p-w,p+w,n,h+.14f,h+4.87f,0x28414b,18);
            for(int s=-1;s<=1;s+=2) {
                var a=p+s*w;var b=a-3.31f*n;
                Band(a,b,P(s,0),h+.16f,h+4.89f,0x465d63,18);
            }
            for(int j=-4;j<=4;j++) {
                var d=p+P(2*j,.088f);
                Tube(Y(d,h+.11f),Y(d,h+4.88f),.105f,Silver);
                Band(d-P(.77f,0),d+P(.77f,0),n,h+1.41f,h+1.62f,0xc6cfcd,41,.19f);
            }
            Box(17.9f,5.32f,h+4.74f,h+5.12f,Alloy,41,x,156.46f);
            var l=p+P(-2.43f,.27f);var r=p+P(2.43f,.27f);
            Band(l,r,n,h+3.26f,h+4.39f,0x273e56,42);
            Band(l,r,n,h+3.26f,h+3.41f,0xd4b04e,42,.07f);
            var badge=V(x,h+4.04f,157.71f);
            Tube(badge-n*.25f,badge,.83f,0x263a53,14);
            for(int j=0;j<14;j++) {
                float a=Tau*j/14,b=Tau*(j+1)/14;
                var u=badge+V(Mathf.Cos(a)*.835f,Mathf.Sin(a)*.835f,0);
                var v=badge+V(Mathf.Cos(b)*.835f,Mathf.Sin(b)*.835f,0);
                m.Tri(At(badge),At(u),At(v),0x25394c,42);
                Tube(u,v,.05f,Silver,3);
            }
            if(number>9)Numeral(badge+P(.31f,.053f),1);
            Numeral(badge+P(number>9?-.24f:0,.053f),number%10);
            for(int side=-1;side<=1;side+=2) {
                float x0=x+side*3.25f;
                for(int rail=0;rail<3;rail++) {
                    var grip=V(x0,h+.59f+rail*.31f,158.22f);
                    Tube(grip,grip+P(side*6.1f,0),.062f,Silver);
                    Tube(grip+P(side*6.1f,0),grip+P(side*6.1f,6.04f),.062f,Silver);
                }
                for(int j=0;j<4;j++) {
                    var post=V(x0+side*6.1f,h+.07f,158.22f+j*1.99f);
                    Tube(post,Up(post,1.18f),.086f,Alloy);
                }
            }
            for(int j=-3;j<=3;j++) {
                var u=P(x+2.3f*j,183);
                Tube(Y(u,h+.08f),Y(u,h+1.24f),.099f,Silver);
                Tube(Y(u,h+.87f),Y(u,h+1.02f),.129f,Yellow);
            }
            var sign=P(x+6.65f,181.52f);
            Tube(Y(sign,h+.03f),Y(sign,h+5.37f),.16f,Silver,5);
            Box(4.83f,.32f,h+3.18f,h+5.38f,0x263d60,42,sign.x,sign.z);
            Band(sign-P(2.38f,0),sign+P(2.38f,0),n,h+4.8f,h+5.38f,Cream,41,.21f);
            Band(sign-P(2.38f,0),sign+P(2.38f,0),n,h+3.32f,h+3.57f,top?Yellow:0x5da5bb,41,.21f);
            if(top)for(int j=-3;j<=3;j++) {
                var v=V(x+1.15f*j,h+.052f,186.05f);
                Ribbon(v,v+P(0,12.8f),.56f,0xd9d6c8,41);
            }
        }
        static readonly int[] Illuminated={63,6,91,79,102,109,125,7,127,111};
        void Numeral(Vector3 p,int digit) {
            var a=V(.196f,0,0);var b=V(0,.401f,0);
            var ends=new[]{p+a+b,p-a+b,p-a,p-a-b,p+a-b,p+a,p+a+b,p-a};
            for(int j=0;j<7;j++)if((Illuminated[digit]&(1<<j))!=0)
                Tube(j==6?p+a:ends[j],ends[j+1],.065f,Yellow,4);
        }
        static Vector3 Road(float t,int s,float h) {
            float arc=Math.Min(t,1)*Tau*.25f;
            float x=s*(237+94.5f*Mathf.Sin(arc));
            float z=201.35f+94.5f*(1-Mathf.Cos(arc))+Math.Max(0,t-1)*242;
            return V(x,h*(1-S(t,1,2.1f)),z);
        }
        static Vector3 Kerb(float t,int s) {
            float a=Math.Min(t,1)*Tau*.25f;
            return P(-s*Mathf.Sin(a),Mathf.Cos(a));
        }
        const int FlyoverSections=25;
        // The upper and lower ramps separate as they descend into the loop.
        static Vector3 FlyoverPoint(float t,int dir,float h,int tier,out Vector3 edge) {
            var n=Kerb(t,dir);
            edge=n*(17.35f-S(t,0,1)*6.35f);
            return Road(t,dir,h)+(tier==1?1:-1)*n*(S(t,.71f,1.49f)*11.93f);
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            for(int tier=0;tier<2;tier++)for(int dir=-1;dir<=1;dir+=2) {
                float h=tier==0?7.36f:14.97f;
                if(dir<0)deck.Span(Rotate(V(-237,h,201.35f),Spin),Rotate(V(237,h,201.35f),Spin),34.7f);
                for(int j=0;j<FlyoverSections;j++) {
                    var a=FlyoverPoint(2.1f*j/FlyoverSections,dir,h,tier,out var l);
                    var b=FlyoverPoint(2.1f*(j+1)/FlyoverSections,dir,h,tier,out var r);
                    deck.Quad(Rotate(a-l,Spin),Rotate(a+l,Spin),Rotate(b+r,Spin),Rotate(b-r,Spin));
                }
            }
            return deck.Graded(origin);
        }
        void Flyover(int dir,float h,int tier) {
            int count=near?FlyoverSections:9;
            for(int j=0;j<count;j++) {
                float t=2.1f*j/count,u=2.1f*(j+1)/count;
                var a=FlyoverPoint(t,dir,h,tier,out var l);
                var b=FlyoverPoint(u,dir,h,tier,out var r);
                Top(a-l,a+l,b+r,b-r,0x6e7779,43);
                Wall(Up(a-l,-1),Up(a+l,-1),Up(b+r,-1),Up(b-r,-1),-Vector3.up,0x8d9697,43);
                for(int s=-1;s<=1;s+=2) {
                    var p=a+s*l;var q=b+s*r;var n=(l+r).normalized*s;
                    Wall(Up(p,.77f),Up(q,.77f),Up(q,-1),Up(p,-1),n,0xbabcb9,43);
                    Wall(Up(p,.77f),Up(q,.77f),q,p,-n,0xb2b8b6,43);
                    if(near) {
                        var x=Between(a,p,.44f);var y=Between(b,q,.44f);
                        Ribbon(Up(x,.036f),Up(Between(x,y,.61f),.036f),.16f,Cream,41);
                    }
                    if(j>0&&j%2==1&&a.y>1.4f) {
                        var leg=a+s*l*.83f;
                        Tube(Y(leg,tier==0||t>1.28f?-.27f:7.1f),Up(leg,-.51f),.95f,0xb7b8af,5);
                    }
                }
            }
        }
        void Courtyard(int s) {
            // Stepped gardens occupy the triangular space outside each short end.
            float x=s<0?-332:317;
            for(int i=0;i<4;i++)for(int j=0;j<5;j++) {
                var p=P(x+(i-1.5f)*15.12f,49+j*18.9f);
                if((Math.Abs(p.x)-337)*(p.z-77)>433)continue;
                Box(13.86f,16.71f,.022f,.19f,0x818e67,43,p.x,p.z);
                if(i==1&&j==2) {
                    for(int q=0;q<7;q++)Drum(8,7.35f-q*.92f,6.66f-q*.92f,.18f+q*.86f,1.03f+q*.86f,0xbea76b,39,p.x,p.z);
                    Drum(8,1.12f,.1f,6.02f,8.12f,0xd6b85d,39,p.x,p.z);
                } else if((i+j)%2==0) {
                    Drum(9,5.32f,4.36f,.21f,1.47f,0x566c44,38,p.x,p.z);
                    Drum(9,4.38f,.7f,1.47f,3.12f,0x657e4f,38,p.x,p.z);
                }
            }
        }

        void Towers() {
            // AIP obstacle marker 13 41 47.2 N, 100 44 58.5 E. All vertical
            // ordinates here are relative to the shared aerodrome reference level.
            const float x=-236.3f,z=503.4f;
            int masts=near?24:12;
            Drum(masts,9.76f,7.91f,-1.26f,6.9f,0x919b9f,41,x,z);
            Drum(masts,7.91f,7.37f,6.9f,87.63f,0x7d8c95,41,x,z);
            Drum(masts,7.37f,7.09f,87.63f,123.6f,0x3e5863,18,x,z);
            Drum(masts,7.09f,9.59f,123.6f,128.52f,0xaab1b2,41,x,z);
            Drum(masts,9.59f,9.93f,128.52f,129.57f,0xd3d5cb,41,x,z);
            Drum(masts,9.93f,10.57f,129.57f,134.51f,0x24414d,18,x,z);
            Drum(masts,10.86f,10.86f,134.51f,135.21f,0xbdc6ca,41,x,z);
            Drum(masts,10.86f,6.87f,135.21f,136.16f,0x96a2a6,41,x,z);
            Drum(10,1.16f,1.16f,136.16f,138.4f,Silver,41,x,z);
            Tube(V(x,138.4f,z),V(x,143.51f,z),.176f,Silver,5);
            if(near) {
                for(int i=0;i<24;i++) {
                    float a=Tau*i/24;
                    var c=P(x,z);
                    Tube(c+Polar(8.04f,6.88f,a),c+Polar(7.43f,87.9f,a),.12f,Silver);
                    Tube(c+Polar(7.43f,87.9f,a),c+Polar(7.17f,123.73f,a),.132f,Silver);
                    Tube(c+Polar(10.06f,129.34f,a),c+Polar(10.67f,134.62f,a),.126f,Graphite);
                    var led=c+Polar(9.45f,127.93f,a);
                    Drum(5,.207f,.194f,led.y,128.53f,0xf5dfb3,5,led.x,led.z);
                    if(i%3==0) {
                        var p=c+Polar(8.78f,135.32f,a);
                        Tube(p,Y(p,140.55f),.088f,Silver);
                        Drum(5,.169f,.138f,140.55f,140.71f,0xe85243,5,p.x,p.z);
                    }
                }
                for(int i=0;i<26;i++) {
                    float h=9+i*4.34f;
                    float r=8.01f-(h-7)*.007f;
                    Drum(24,r,r,h,h+(i<18?.18f:.66f),i<18?0xa3acb2:0xb5bfc3,41,x,z);
                }
                for(int i=0;i<8;i++) {
                    float h=18.46f+i*8.31f,r=8.07f-.0067f*h;
                    var e=P(x,z);
                    for(int side=-1;side<2;side+=2) {
                        var p=e+Polar(r,h,side*Tau*.25f);
                        var v=p+P(2.13f,0);
                        Band(p-P(.47f,0),p+P(.47f,0),P(0,side),h,h+1.67f,0xd7c5a6,5,.08f);
                        Tube(v,Up(e+Polar(r,h,side*Tau*.114f),-3.41f),.18f,Graphite);
                        Tube(Up(e+Polar(r,h,side*Tau*.114f),-3.41f),Up(v,-7.92f),.18f,Graphite);
                    }
                }
                Equipment(-195,476,17.65f);Equipment(-216,476,17.65f);
                Equipment(-213,535,17.65f);
            }
            ApronTower(453.4f,-59.4f);
            ApronTower(-463.8f,-58.8f);
        }
        void ApronTower(float x,float z) {
            int n=near?14:9;
            Drum(n,3.86f,5.42f,-.52f,36.95f,0x8e9ca3,41,x,z);
            Drum(n,5.42f,5.51f,36.95f,37.68f,Silver,41,x,z);
            Drum(n,5.51f,5.89f,37.68f,46.16f,0x335463,18,x,z);
            Drum(n,5.91f,6.34f,41.98f,42.29f,Silver,41,x,z);
            Drum(n,6.21f,6.07f,46.16f,46.86f,Alloy,41,x,z);
            Tube(V(x,46.86f,z),V(x,50.6f,z),.17f,Alloy);
            if(!near)return;
            for(int i=0;i<n;i++) {
                float a=Tau*i/n;
                var p=P(x,z);
                Tube(p+Polar(3.96f,.21f,a),p+Polar(5.59f,37.47f,a),.137f,Silver);
                Tube(p+Polar(5.59f,37.47f,a),p+Polar(5.96f,46.16f,a),.113f,Graphite);
                if(i%4==0) {
                    var m=p+Polar(4.44f,46.81f,a);
                    Tube(m,Up(m,2.29f),.083f,Silver);
                }
            }
            for(int i=1;i<9;i++) {
                float r=3.98f+i*.178f;
                Drum(n,r,r,i*4.08f,i*4.08f+.17f,0xb4bbbf,41,x,z);
            }
        }

        void Boarding() {
            // Stand lines determine the direction of parked passenger bridges. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                int mask=(int)Gates[k+4];
                bool arm=(mask&2)!=0,branch=(mask&4)!=0,satellite=(mask&8)!=0;
                int guard=satellite?0xc5c7c7:0xc5c9cb,panels=satellite?0x9ea5a8:0x879298;
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var axis=(b-a).normalized;var side=Normal(axis);
                var width=side*(arm?1.57f:2.03f);
                bool high=(mask&16)!=0;
                if(satellite&&!arm&&!high) {
                    // The stair and lift cores sit behind the head of the
                    // projecting walk. Keep the vehicle opening under the span.
                    var body=a-axis*4.9f;
                    float angle=Mathf.Atan2(axis.z,axis.x);
                    Box(7.13f,4.34f,-.32f,5.42f,0x909b9c,41,body.x,body.z,angle);
                    var mid=a-axis*21.4f;
                    Tube(Y(mid,-.26f),Y(mid,5.39f),.72f,Concrete,6);
                    if(near)for(int s=-1;s<2;s+=2) {
                        var face=body+side*(2.22f*s);var w=axis*3.51f;
                        Band(face-w,face+w,side*s,.39f,4.82f,0x516d73,16,.063f);
                        Strap(Y(face-w,1),Y(face+w,4.74f),side*s,.296f,Silver);
                    }
                }
                if(high&&!arm&&!satellite) {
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
                        Wall(Up(p,-.52f),Up(r,-.52f),Y(r,lo+.54f),Y(p,lo+.54f),n,satellite?0xa6adb0:0x849397,satellite?42:16);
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
                    if(run>18 && !satellite) {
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
            -640.066f,24.132f,-643.778f,24.118f,-643.778f,24.062f,-710.838f,23.892f,-711.638f,-27.314f,
            -684.062f,-27.362f,-684.062f,-27.406f,-679.938f,-27.414f,-679.938f,-27.336f,-630.266f,-27.394f,
            -630.264f,-27.440f,-626.792f,-27.444f,-626.652f,-27.440f,-626.652f,-27.396f,-576.032f,-27.520f,
            -576.032f,-27.570f,-571.692f,-27.580f,-571.692f,-27.542f,-432.156f,-27.772f,-431.816f,-130.096f,
            -431.862f,-130.096f,-431.848f,-134.194f,-431.694f,-134.194f,-431.496f,-197.740f,-431.540f,-197.740f,
            -431.526f,-202.144f,-431.512f,-202.274f,-431.468f,-202.274f,-431.188f,-279.012f,-431.236f,-279.012f,
            -431.220f,-283.038f,-431.186f,-283.038f,-430.862f,-351.506f,-430.904f,-351.506f,-430.884f,-355.932f,
            -430.880f,-356.042f,-430.834f,-356.042f,-430.578f,-428.656f,-430.622f,-428.656f,-430.608f,-432.720f,
            -430.572f,-432.720f,-430.572f,-432.876f,-430.528f,-432.876f,-430.330f,-496.420f,-381.842f,-497.092f,
            -381.650f,-473.296f,-381.582f,-473.296f,-381.542f,-469.148f,-381.578f,-469.148f,-381.094f,-413.896f,
            -381.048f,-413.898f,-381.016f,-410.256f,-381.072f,-410.254f,-381.072f,-410.186f,-381.118f,-410.184f,
            -380.498f,-337.758f,-380.456f,-337.758f,-380.426f,-333.828f,-380.474f,-333.828f,-379.996f,-269.698f,
            -379.932f,-269.698f,-379.902f,-265.866f,-379.948f,-265.866f,-379.332f,-188.588f,-379.234f,-188.588f,
            -379.198f,-184.538f,-379.236f,-184.538f,-378.010f,-29.572f,-277.598f,-29.824f,-277.598f,-29.874f,
            -273.256f,-29.886f,-273.256f,-29.846f,-224.092f,-29.930f,-224.090f,-29.976f,-219.968f,-29.984f,
            -219.970f,-29.906f,-156.228f,-30.070f,-156.228f,-30.144f,-152.396f,-30.156f,-152.396f,-30.118f,
            -75.024f,-30.296f,-75.024f,-30.342f,-71.412f,-30.352f,-71.410f,-30.298f,-10.556f,-30.480f,
            -11.924f,-83.896f,-9.494f,-92.564f,-6.190f,-97.394f,-2.836f,-98.392f,1.824f,-98.848f,
            7.580f,-96.338f,10.300f,-92.854f,12.064f,-88.064f,12.872f,-30.456f,18.864f,-30.468f,
            18.864f,-30.512f,22.890f,-30.520f,22.890f,-30.468f,86.728f,-30.606f,86.728f,-30.704f,
            90.462f,-30.714f,90.462f,-30.680f,167.616f,-30.810f,167.614f,-30.890f,171.448f,-30.898f,
            171.448f,-30.860f,235.068f,-30.952f,235.066f,-31.060f,238.802f,-31.068f,238.802f,-31.026f,
            379.600f,-31.346f,380.308f,-134.300f,380.234f,-134.300f,380.262f,-138.738f,380.310f,-138.738f,
            380.702f,-202.232f,380.642f,-202.232f,380.668f,-206.670f,380.706f,-206.670f,381.254f,-283.650f,
            381.210f,-283.650f,381.238f,-287.772f,381.280f,-287.772f,381.628f,-355.924f,381.584f,-355.924f,
            381.610f,-360.918f,381.632f,-360.968f,381.682f,-360.968f,382.150f,-432.806f,382.064f,-432.806f,
            382.090f,-437.148f,382.130f,-437.148f,382.500f,-493.318f,436.222f,-493.058f,436.100f,-477.294f,
            436.162f,-477.296f,436.148f,-473.366f,435.762f,-418.844f,435.830f,-418.846f,435.804f,-414.820f,
            435.762f,-414.818f,435.292f,-342.568f,435.336f,-342.570f,435.310f,-338.036f,435.264f,-338.034f,
            434.892f,-273.810f,434.936f,-273.810f,434.914f,-270.004f,434.844f,-270.004f,434.366f,-192.490f,
            434.410f,-192.490f,434.386f,-188.682f,434.318f,-188.682f,433.402f,-32.614f,531.970f,-32.514f,
            531.970f,-32.622f,535.706f,-32.622f,535.706f,-32.588f,590.398f,-32.494f,590.398f,-32.538f,
            594.206f,-32.532f,594.206f,-32.446f,639.828f,-32.406f,639.828f,-32.454f,643.442f,-32.450f,
            643.442f,-32.408f,708.054f,-32.348f,708.006f,18.536f,683.728f,18.604f,683.728f,18.650f,
            679.920f,18.662f,679.920f,18.556f,629.906f,18.732f,629.906f,18.798f,625.662f,18.814f,
            625.662f,18.780f,576.596f,18.888f,576.596f,18.942f,571.842f,18.954f,571.842f,18.908f,
            434.028f,19.270f,433.680f,118.806f,433.760f,118.806f,433.746f,122.736f,433.704f,122.736f,
            433.536f,173.692f,433.574f,173.692f,433.560f,177.402f,433.512f,177.402f,433.270f,232.264f,
            433.334f,232.264f,433.316f,236.290f,433.270f,236.290f,433.052f,295.080f,433.096f,295.080f,
            433.080f,299.616f,433.024f,299.616f,432.928f,350.694f,432.972f,350.692f,432.966f,354.186f,
            432.858f,354.186f,432.752f,394.836f,432.796f,394.836f,432.786f,398.734f,432.772f,398.960f,
            432.726f,398.958f,432.528f,454.862f,375.394f,453.418f,376.064f,18.644f,263.864f,18.970f,
            263.858f,173.106f,-286.514f,173.126f,-286.614f,20.204f,-373.590f,20.396f,-376.642f,456.002f,
            -394.280f,456.742f,-394.280f,456.786f,-403.860f,457.188f,-403.862f,457.072f,-430.452f,458.096f,
            -430.444f,437.140f,-430.502f,437.138f,-430.506f,433.210f,-430.468f,433.212f,-430.472f,382.932f,
            -430.520f,382.932f,-430.520f,378.970f,-430.490f,378.970f,-430.490f,378.810f,-430.446f,378.810f,
            -430.440f,314.804f,-430.482f,314.804f,-430.482f,310.748f,-430.464f,310.680f,-430.414f,310.680f,
            -430.398f,233.358f,-430.498f,233.358f,-430.500f,229.210f,-430.468f,229.210f,-430.370f,166.054f,
            -430.506f,166.050f,-430.506f,161.588f,-430.464f,161.590f,-430.418f,24.604f,-531.750f,24.414f,
            -531.750f,24.460f,-535.558f,24.452f,-535.560f,24.390f,-535.654f,24.390f,-535.654f,24.342f,
            -590.032f,24.224f,-590.032f,24.286f,-594.374f,24.278f,-594.374f,24.246f,-640.066f,24.086f,
            -643.760f,40.896f,-643.778f,24.118f,-640.066f,24.132f,-640.086f,35.024f,-630.796f,35.032f,
            -630.770f,42.576f,-640.376f,42.590f,-640.340f,40.844f,-594.328f,40.570f,-594.374f,24.278f,
            -590.032f,24.286f,-589.986f,40.548f,-535.342f,40.424f,-535.654f,24.390f,-535.560f,24.390f,
            -535.558f,24.452f,-531.750f,24.460f,-531.510f,40.376f,-447.682f,161.096f,-430.506f,161.588f,
            -430.506f,166.050f,-447.806f,165.606f,-448.004f,229.150f,-430.500f,229.210f,-430.498f,233.358f,
            -448.030f,233.274f,-448.022f,310.498f,-430.464f,310.680f,-430.482f,314.804f,-448.072f,314.718f,
            -448.222f,378.482f,-430.490f,378.810f,-430.490f,378.970f,-430.520f,378.970f,-430.520f,382.932f,
            -448.346f,382.580f,-447.684f,432.716f,-430.506f,433.210f,-430.502f,437.138f,-444.266f,436.692f,
            -444.560f,460.774f,-448.052f,460.704f,-403.186f,516.402f,-403.860f,457.188f,-394.280f,456.786f,
            -393.556f,516.290f,444.730f,399.250f,432.772f,398.960f,432.796f,394.836f,448.152f,395.172f,
            448.132f,425.830f,444.712f,425.882f,448.866f,354.164f,432.966f,354.186f,432.972f,350.692f,
            442.388f,350.438f,442.470f,341.270f,448.970f,341.286f,448.718f,299.616f,433.080f,299.616f,
            433.096f,295.080f,442.438f,295.114f,442.472f,285.728f,450.500f,285.826f,450.484f,296.352f,
            448.738f,296.318f,448.840f,236.362f,433.316f,236.290f,433.334f,232.264f,442.754f,232.322f,
            442.670f,226.210f,449.802f,226.182f,449.944f,234.476f,448.804f,234.494f,448.818f,177.304f,
            433.560f,177.402f,433.574f,173.692f,442.728f,173.676f,442.134f,163.922f,449.486f,163.434f,
            450.162f,175.686f,448.802f,175.750f,448.862f,122.804f,433.746f,122.736f,433.760f,118.806f,
            444.618f,118.824f,444.870f,105.778f,449.088f,105.828f,571.788f,35.618f,571.842f,18.954f,
            576.596f,18.942f,576.482f,29.390f,584.120f,29.800f,583.682f,37.948f,576.044f,37.536f,
            576.126f,36.010f,625.994f,35.590f,625.662f,18.814f,629.906f,18.798f,630.080f,30.134f,
            637.816f,30.156f,637.818f,37.796f,630.080f,37.774f,630.140f,35.930f,680.032f,35.826f,
            679.920f,18.662f,683.728f,18.650f,683.770f,31.314f,700.578f,31.394f,700.612f,29.646f,
            709.078f,29.650f,709.004f,37.582f,700.636f,37.602f,700.646f,35.954f,643.248f,-52.176f,
            643.442f,-32.450f,639.828f,-32.454f,639.620f,-46.086f,628.900f,-46.154f,628.878f,-54.108f,
            641.950f,-53.956f,642.010f,-52.184f,594.002f,-50.564f,594.206f,-32.532f,590.398f,-32.538f,
            590.242f,-46.368f,579.400f,-46.362f,579.396f,-53.590f,593.246f,-53.650f,593.274f,-50.544f,
            535.728f,-51.992f,535.706f,-32.622f,531.970f,-32.622f,532.004f,-45.926f,521.090f,-46.042f,
            521.162f,-53.560f,532.996f,-53.416f,533.036f,-51.960f,446.420f,-188.778f,434.386f,-188.682f,
            434.410f,-192.490f,446.468f,-192.586f,449.106f,-270.060f,434.914f,-270.004f,434.936f,-273.810f,
            441.732f,-273.914f,442.144f,-289.604f,449.834f,-289.798f,450.120f,-281.260f,463.070f,-281.034f,
            463.046f,-276.912f,446.190f,-277.210f,446.170f,-273.910f,449.154f,-273.868f,450.352f,-338.498f,
            435.310f,-338.036f,435.336f,-342.570f,443.298f,-342.786f,443.010f,-351.324f,449.876f,-351.526f,
            450.002f,-415.192f,435.804f,-414.820f,435.830f,-418.846f,442.410f,-418.998f,442.474f,-433.332f,
            449.752f,-433.528f,449.994f,-425.620f,463.236f,-425.732f,463.286f,-421.900f,446.332f,-421.810f,
            446.364f,-419.118f,449.906f,-419.242f,449.344f,-473.792f,436.148f,-473.366f,436.162f,-477.296f,
            445.464f,-477.576f,445.612f,-497.876f,443.332f,-497.842f,443.396f,-504.122f,451.036f,-504.124f,
            450.972f,-497.842f,449.420f,-497.828f,361.586f,-437.154f,382.090f,-437.148f,382.064f,-432.806f,
            361.510f,-432.836f,362.110f,-361.138f,381.632f,-360.968f,381.584f,-355.924f,362.056f,-356.094f,
            361.754f,-287.724f,381.238f,-287.772f,381.210f,-283.650f,361.826f,-283.576f,361.984f,-206.932f,
            380.668f,-206.670f,380.642f,-202.232f,361.884f,-202.518f,362.292f,-138.922f,380.262f,-138.738f,
            380.234f,-134.300f,362.288f,-134.484f,238.538f,-50.916f,238.802f,-31.068f,235.066f,-31.060f,
            234.840f,-45.360f,223.950f,-45.160f,223.848f,-52.414f,234.740f,-52.612f,234.704f,-50.866f,
            170.952f,-52.668f,171.448f,-30.898f,167.614f,-30.890f,167.292f,-45.244f,156.670f,-45.286f,
            156.690f,-52.610f,90.442f,-50.714f,90.462f,-30.714f,86.728f,-30.704f,86.634f,-50.762f,
            22.674f,-46.524f,22.890f,-30.520f,18.864f,-30.512f,18.550f,-46.550f,-71.894f,-50.140f,
            -71.412f,-30.352f,-75.024f,-30.342f,-75.274f,-45.020f,-85.630f,-44.890f,-85.706f,-52.238f,
            -75.374f,-52.272f,-75.412f,-50.114f,-152.488f,-50.686f,-152.396f,-30.156f,-156.228f,-30.144f,
            -156.416f,-50.662f,-219.260f,-50.372f,-219.968f,-29.984f,-224.090f,-29.976f,-223.358f,-50.494f,
            -273.346f,-50.414f,-273.256f,-29.886f,-277.598f,-29.874f,-277.592f,-50.368f,-362.404f,-184.556f,
            -379.198f,-184.538f,-379.234f,-188.588f,-362.404f,-188.582f,-362.194f,-265.854f,-379.902f,-265.866f,
            -379.932f,-269.698f,-367.312f,-269.644f,-367.206f,-278.908f,-360.610f,-278.868f,-360.594f,-269.676f,
            -362.146f,-269.660f,-362.308f,-333.814f,-380.426f,-333.828f,-380.456f,-337.758f,-362.234f,-337.718f,
            -361.784f,-410.696f,-381.072f,-410.186f,-381.072f,-410.254f,-381.016f,-410.256f,-381.048f,-413.898f,
            -361.930f,-414.554f,-361.812f,-468.930f,-381.542f,-469.148f,-381.582f,-473.296f,-365.498f,-473.076f,
            -365.418f,-493.910f,-361.706f,-493.886f,-448.716f,-433.206f,-430.572f,-432.876f,-430.572f,-432.720f,
            -430.608f,-432.720f,-430.622f,-428.656f,-443.020f,-428.854f,-443.178f,-418.984f,-450.864f,-419.202f,
            -450.590f,-428.318f,-448.748f,-428.260f,-449.144f,-356.300f,-430.880f,-356.042f,-430.904f,-351.506f,
            -441.460f,-351.644f,-441.548f,-345.266f,-462.312f,-344.812f,-462.458f,-348.670f,-445.114f,-349.072f,
            -445.048f,-351.740f,-449.172f,-351.764f,-448.988f,-283.270f,-431.220f,-283.038f,-431.236f,-279.012f,
            -449.014f,-279.146f,-449.050f,-202.552f,-431.512f,-202.274f,-431.540f,-197.742f,-441.656f,-197.972f,
            -441.576f,-191.446f,-462.292f,-190.774f,-462.410f,-195.140f,-445.358f,-195.618f,-445.366f,-197.994f,
            -449.078f,-198.018f,-449.228f,-134.254f,-431.848f,-134.194f,-431.862f,-130.096f,-449.230f,-130.228f,
            -571.962f,-46.606f,-571.692f,-27.580f,-576.032f,-27.570f,-576.206f,-46.560f,-626.306f,-48.058f,
            -626.652f,-27.440f,-630.264f,-27.440f,-629.866f,-41.022f,-640.148f,-41.182f,-640.008f,-48.166f,
            -680.038f,-46.668f,-679.938f,-27.414f,-684.062f,-27.406f,-684.186f,-42.570f,-701.308f,-42.628f,
            -701.308f,-46.654f,-463.426f,-1025.132f,-469.562f,-1025.382f,-469.562f,-1025.428f,-538.328f,-1028.206f,
            -536.756f,-1078.596f,-532.900f,-1078.742f,-532.900f,-1078.832f,-526.422f,-1079.088f,-526.422f,-1079.042f,
            -469.580f,-1081.286f,-469.580f,-1081.332f,-463.540f,-1081.572f,-463.540f,-1081.492f,-398.160f,-1084.022f,
            -398.158f,-1084.136f,-391.780f,-1084.388f,-391.780f,-1084.346f,-325.040f,-1086.942f,-325.040f,-1086.986f,
            -319.630f,-1087.196f,-319.630f,-1087.102f,-253.400f,-1089.726f,-253.400f,-1089.820f,-248.378f,-1090.022f,
            -248.378f,-1089.986f,-176.642f,-1092.744f,-176.640f,-1092.790f,-174.590f,-1092.868f,-164.224f,-1092.906f,
            -164.224f,-1092.862f,-95.196f,-1093.114f,-95.196f,-1093.158f,-84.636f,-1093.196f,-82.486f,-1093.202f,
            -82.486f,-1093.158f,-4.386f,-1093.354f,-4.386f,-1093.398f,6.770f,-1093.426f,6.770f,-1093.382f,
            85.404f,-1093.648f,85.404f,-1093.696f,96.658f,-1093.734f,96.658f,-1093.652f,169.300f,-1093.906f,
            169.300f,-1093.952f,174.466f,-1093.970f,174.466f,-1093.924f,223.918f,-1093.520f,223.696f,-1097.088f,
            253.738f,-1095.472f,253.738f,-1095.518f,259.930f,-1095.186f,259.944f,-1095.118f,326.742f,-1091.504f,
            326.742f,-1091.574f,332.246f,-1091.278f,332.246f,-1091.228f,398.050f,-1087.764f,398.050f,-1087.808f,
            404.670f,-1087.452f,404.670f,-1087.408f,470.352f,-1083.874f,470.352f,-1083.920f,475.636f,-1083.636f,
            475.636f,-1083.550f,551.212f,-1079.542f,550.134f,-1030.678f,532.690f,-1029.842f,532.690f,-1029.888f,
            476.794f,-1027.298f,476.792f,-1027.252f,470.454f,-1026.958f,470.454f,-1026.992f,470.216f,-1026.980f,
            470.218f,-1027.024f,404.180f,-1023.938f,404.180f,-1023.894f,398.236f,-1023.616f,398.236f,-1023.708f,
            332.102f,-1020.648f,332.100f,-1020.530f,325.914f,-1020.238f,325.914f,-1020.274f,259.900f,-1017.286f,
            259.900f,-1017.184f,253.616f,-1016.894f,253.616f,-1016.938f,194.686f,-1014.196f,181.274f,-1014.232f,
            181.276f,-1014.160f,165.266f,-1014.162f,165.266f,-1014.208f,97.718f,-1014.092f,97.718f,-1014.046f,
            85.548f,-1014.026f,85.544f,-1014.118f,7.348f,-1013.946f,7.348f,-1013.900f,-5.338f,-1013.872f,
            -5.338f,-1014.000f,-84.140f,-1013.880f,-84.140f,-1013.824f,-94.884f,-1013.806f,-94.884f,-1013.850f,
            -167.284f,-1013.740f,-167.284f,-1013.696f,-172.480f,-1013.688f,-172.958f,-1013.706f,-172.958f,-1013.750f,
            -247.620f,-1016.492f,-247.620f,-1016.448f,-249.200f,-1016.506f,-252.834f,-1016.650f,-252.834f,-1016.694f,
            -319.466f,-1019.336f,-319.466f,-1019.292f,-325.190f,-1019.520f,-325.190f,-1019.566f,-391.798f,-1022.304f,
            -391.800f,-1022.210f,-397.740f,-1022.450f,-397.740f,-1022.488f,-463.426f,-1025.196f,-532.888f,-1123.854f,
            -538.878f,-1123.842f,-538.782f,-1135.484f,-532.914f,-1135.424f,-532.950f,-1137.292f,-526.548f,-1137.300f,
            -526.422f,-1079.088f,-532.900f,-1078.832f,-470.160f,-971.588f,-469.562f,-1025.382f,-463.426f,-1025.132f,
            -463.870f,-984.840f,-458.194f,-984.830f,-458.186f,-974.400f,-463.958f,-974.436f,-463.976f,-971.550f,
            -398.242f,-972.648f,-397.740f,-1022.450f,-391.800f,-1022.210f,-392.294f,-985.370f,-386.108f,-985.330f,
            -386.194f,-975.338f,-392.380f,-975.376f,-392.372f,-972.588f,-325.286f,-972.514f,-325.190f,-1019.520f,
            -319.466f,-1019.292f,-319.548f,-986.424f,-313.318f,-986.166f,-313.774f,-975.134f,-319.592f,-975.388f,
            -319.610f,-972.502f,-253.542f,-972.482f,-252.834f,-1016.650f,-247.620f,-1016.448f,-248.026f,-985.934f,
            -242.110f,-985.654f,-242.562f,-975.446f,-248.188f,-975.650f,-248.182f,-972.450f,-172.726f,-972.808f,
            -172.958f,-1013.706f,-167.284f,-1013.696f,-167.166f,-985.628f,-161.490f,-985.618f,-161.552f,-975.722f,
            -167.008f,-975.780f,-167.050f,-972.798f,-94.314f,-972.614f,-94.884f,-1013.806f,-84.140f,-1013.824f,
            -83.804f,-985.818f,-77.838f,-985.732f,-78.070f,-975.570f,-83.624f,-975.654f,-83.544f,-972.742f,
            -5.396f,-973.134f,-5.338f,-1013.872f,7.348f,-1013.900f,7.274f,-986.298f,11.736f,-986.392f,
            11.814f,-975.428f,7.280f,-975.456f,7.314f,-973.176f,85.368f,-974.004f,85.544f,-1014.072f,
            85.548f,-1014.026f,97.718f,-1014.046f,97.550f,-986.880f,101.042f,-986.810f,100.732f,-975.946f,
            97.556f,-976.038f,97.518f,-973.880f,166.086f,-973.942f,165.266f,-1014.162f,181.276f,-1014.160f,
            182.070f,-974.280f,253.514f,-976.700f,253.616f,-1016.894f,259.900f,-1017.184f,259.772f,-988.620f,
            264.888f,-988.442f,264.518f,-979.350f,259.812f,-979.524f,259.796f,-976.638f,325.528f,-977.324f,
            325.914f,-1020.238f,332.100f,-1020.530f,331.756f,-988.320f,336.510f,-988.340f,336.502f,-979.050f,
            331.748f,-979.032f,331.712f,-977.286f,398.342f,-977.844f,398.236f,-1023.616f,404.180f,-1023.894f,
            404.234f,-989.546f,408.624f,-989.350f,408.296f,-979.626f,404.198f,-979.748f,404.210f,-977.784f,
            469.044f,-978.184f,470.216f,-1026.980f,470.454f,-1026.992f,470.454f,-1026.958f,476.792f,-1027.252f,
            475.884f,-989.952f,481.098f,-989.750f,480.818f,-979.808f,475.700f,-979.986f,475.616f,-978.046f,
            532.584f,-977.160f,532.690f,-1029.842f,539.266f,-1030.146f,539.212f,-990.120f,543.528f,-990.044f,
            543.466f,-979.736f,539.148f,-979.812f,539.180f,-977.120f,475.148f,-1142.006f,475.636f,-1083.636f,
            470.352f,-1083.920f,470.024f,-1128.868f,463.110f,-1128.886f,463.032f,-1139.850f,469.946f,-1139.830f,
            469.862f,-1141.918f,404.692f,-1142.222f,404.670f,-1087.452f,398.050f,-1087.808f,398.186f,-1129.336f,
            390.886f,-1129.454f,391.098f,-1140.342f,398.180f,-1140.176f,398.192f,-1142.238f,332.244f,-1141.918f,
            332.246f,-1091.278f,326.742f,-1091.574f,326.778f,-1128.660f,319.306f,-1128.512f,319.084f,-1139.720f,
            326.750f,-1139.818f,326.786f,-1141.976f,260.212f,-1142.436f,259.944f,-1095.166f,253.738f,-1095.518f,
            253.992f,-1128.650f,247.248f,-1128.522f,247.004f,-1140.044f,254.062f,-1140.194f,254.028f,-1142.474f,
            174.622f,-1138.792f,174.466f,-1093.970f,169.300f,-1093.952f,169.398f,-1125.678f,162.874f,-1125.598f,
            162.722f,-1136.270f,169.466f,-1136.398f,169.456f,-1138.776f,96.548f,-1138.692f,96.658f,-1093.734f,
            85.404f,-1093.696f,85.358f,-1125.664f,79.028f,-1125.534f,78.876f,-1136.206f,85.304f,-1136.312f,
            85.390f,-1138.664f,6.464f,-1138.060f,6.770f,-1093.426f,-4.386f,-1093.398f,-4.600f,-1125.516f,
            -11.198f,-1125.556f,-11.204f,-1136.398f,-4.582f,-1136.454f,-4.596f,-1138.008f,-83.302f,-1137.862f,
            -82.486f,-1093.202f,-95.196f,-1093.158f,-95.700f,-1125.352f,-100.696f,-1125.188f,-100.996f,-1135.692f,
            -95.902f,-1135.830f,-95.938f,-1137.698f,-163.318f,-1137.434f,-164.224f,-1092.906f,-174.590f,-1092.868f,
            -176.640f,-1092.790f,-175.910f,-1124.974f,-182.166f,-1125.134f,-181.912f,-1134.978f,-175.776f,-1134.746f,
            -175.638f,-1137.704f,-248.088f,-1136.988f,-248.378f,-1090.022f,-253.400f,-1089.820f,-253.210f,-1124.674f,
            -260.000f,-1124.764f,-259.892f,-1134.442f,-253.198f,-1134.376f,-253.134f,-1137.044f,-320.148f,-1136.996f,
            -319.630f,-1087.196f,-325.040f,-1086.986f,-325.464f,-1124.320f,-332.134f,-1124.482f,-331.848f,-1135.250f,
            -325.592f,-1135.090f,-325.628f,-1136.958f,-391.014f,-1137.628f,-391.780f,-1084.388f,-398.158f,-1084.136f,
            -397.598f,-1124.038f,-403.902f,-1124.416f,-403.248f,-1135.812f,-397.430f,-1135.558f,-397.392f,-1137.716f,
            -463.656f,-1137.374f,-463.540f,-1081.572f,-469.580f,-1081.332f,-469.754f,-1124.072f,-475.866f,-1123.988f,
            -475.894f,-1135.144f,-469.806f,-1135.132f,-469.768f,-1137.290f,19.610f,-261.274f,-22.944f,-261.172f,
            -24.396f,-375.146f,-30.750f,-392.332f,-31.722f,-499.308f,22.442f,-499.404f,22.450f,-392.148f,
            18.508f,-376.088f,-49.030f,403.454f,-157.214f,403.180f,-156.826f,250.084f,-121.604f,250.166f,
            -121.578f,239.152f,-91.882f,239.218f,-91.902f,249.694f,-30.450f,249.836f,-30.754f,390.166f,
            -48.990f,390.126f,164.546f,248.438f,164.170f,401.538f,55.982f,401.274f,56.022f,387.944f,
            37.776f,387.900f,38.170f,247.560f,99.626f,247.728f,99.660f,237.254f,129.352f,237.330f,
            129.324f,248.356f,30.642f,394.486f,-24.372f,388.946f,-25.104f,249.256f,30.586f,248.644f,
            -249.040f,486.162f,-248.798f,466.790f,-183.346f,467.604f,-183.592f,487.078f,-205.162f,486.814f,
            -206.090f,561.158f,-219.444f,560.992f,-218.510f,486.546f,-717.546f,-498.528f,-711.862f,-505.646f,
            -703.786f,-509.084f,-626.772f,-508.472f,-626.884f,-229.384f,-721.784f,-229.878f,-718.898f,-488.348f,
            -123.618f,-509.512f,-56.214f,-509.874f,-52.362f,-508.586f,-47.890f,-503.846f,-45.534f,-497.858f,
            -44.366f,-220.232f,-122.880f,-219.736f,-367.534f,-116.178f,-370.756f,-129.266f,-371.388f,-140.804f,
            -373.102f,-500.236f,-371.590f,-506.128f,-367.710f,-508.426f,-362.432f,-508.920f,-289.242f,-509.440f,
            -287.846f,-125.948f,-239.214f,-125.432f,-233.258f,-133.478f,165.440f,-133.202f,224.762f,-133.538f,
            233.298f,-127.158f,279.334f,-127.010f,280.494f,-509.340f,342.984f,-510.366f,351.762f,-508.412f,
            360.368f,-502.312f,364.098f,-492.378f,362.882f,-123.826f,357.818f,-112.258f,343.668f,-96.750f,
            301.580f,-53.996f,290.436f,-46.686f,277.692f,-43.664f,259.630f,-43.212f,-292.370f,-41.848f,
            -303.028f,-45.778f,-359.816f,-103.132f,-447.458f,-114.838f,-452.356f,-106.224f,-510.546f,-49.658f,
            -520.988f,-43.956f,-532.248f,-42.058f,-542.428f,-41.984f,-712.228f,-42.466f,-718.178f,-46.094f,
            -722.984f,-53.010f,-723.136f,-64.114f,-721.558f,-125.034f,-581.764f,-125.374f,-574.646f,-118.164f,
            -529.384f,-118.514f,-527.646f,-183.582f,-536.022f,-191.712f,-536.888f,-507.854f,-469.480f,-509.408f,
            -458.800f,-507.862f,-454.258f,-505.790f,-449.424f,-502.460f,-446.358f,-496.886f,-445.990f,-489.020f,
            -445.700f,-319.920f,-445.162f,-166.908f,-444.880f,-121.364f,-585.494f,112.996f,-589.450f,116.768f,
            -722.072f,117.146f,-721.778f,58.882f,-719.670f,45.968f,-713.924f,37.570f,-704.746f,33.704f,
            -527.504f,32.744f,-518.032f,35.472f,-507.320f,42.708f,-451.804f,100.334f,-446.820f,112.380f,
            -446.004f,127.846f,-447.834f,253.918f,-446.474f,547.136f,-448.008f,557.000f,-537.440f,557.000f,
            -537.762f,181.184f,-519.948f,164.218f,-521.250f,112.134f,-721.800f,221.026f,-638.242f,221.824f,
            -639.022f,551.814f,-705.384f,552.718f,-713.930f,548.816f,-719.968f,539.656f,-722.230f,531.522f,
            -621.058f,-832.478f,-626.214f,-1282.218f,725.298f,-1284.880f,723.264f,-832.678f,35.468f,-220.092f,
            36.208f,-499.328f,38.696f,-504.372f,44.210f,-508.342f,51.886f,-510.264f,116.394f,-509.864f,
            115.318f,-221.152f,630.134f,-471.694f,715.242f,-472.288f,712.154f,-232.858f,631.746f,-233.146f,
            501.304f,-51.210f,445.500f,-107.714f,440.770f,-116.102f,437.120f,-127.520f,436.434f,-141.150f,
            437.604f,-499.738f,438.196f,-506.876f,441.034f,-510.590f,525.550f,-510.786f,526.664f,-197.876f,
            520.014f,-190.604f,520.238f,-123.838f,576.114f,-123.566f,579.578f,-127.762f,714.384f,-128.476f,
            713.658f,-55.662f,709.538f,-48.948f,703.188f,-45.192f,695.440f,-42.990f,522.902f,-43.280f,
            513.072f,-44.608f,700.096f,547.546f,691.162f,548.550f,629.938f,549.292f,629.452f,218.896f,
            712.424f,218.064f,712.350f,451.966f,712.780f,530.758f,707.222f,541.902f,516.244f,32.798f,
            532.016f,29.658f,702.862f,30.718f,707.700f,32.856f,712.440f,38.858f,713.976f,43.260f,
            713.434f,113.926f,577.172f,114.840f,569.834f,107.274f,517.820f,108.290f,518.680f,151.584f,
            528.108f,161.486f,527.458f,557.000f,437.730f,557.000f,437.634f,540.934f,437.296f,104.976f,
            441.090f,94.884f,453.014f,86.876f,502.720f,38.902f,
        };
        static readonly int[] Partitions={
            0,0,0,1,0,759,2,255,1,2,759,777,
            2,263,2,3,777,783,2,267,3,4,783,795,
            2,273,4,5,795,801,2,277,5,6,801,807,
            2,281,6,7,807,813,2,285,7,8,813,825,
            2,291,8,9,825,837,2,297,9,10,837,843,
            2,301,10,11,843,855,2,307,11,12,855,867,
            2,313,12,13,867,885,2,321,13,14,885,903,
            2,329,14,15,903,921,2,337,15,16,921,933,
            2,343,16,17,933,951,2,351,17,18,951,969,
            2,359,18,19,969,993,2,369,19,20,993,1011,
            2,377,20,21,1011,1029,2,385,21,22,1029,1047,
            2,393,22,23,1047,1053,2,397,23,24,1053,1083,
            2,409,24,25,1083,1095,2,415,25,26,1095,1125,
            2,427,26,27,1125,1149,2,437,27,28,1149,1155,
            2,441,28,29,1155,1161,2,445,29,30,1161,1167,
            2,449,30,31,1167,1173,2,453,31,32,1173,1179,
            2,457,32,33,1179,1197,2,465,33,34,1197,1209,
            2,471,34,35,1209,1215,2,475,35,36,1215,1221,
            2,479,36,37,1221,1239,2,487,37,38,1239,1245,
            2,491,38,39,1245,1251,2,495,39,40,1251,1257,
            2,499,40,41,1257,1263,2,503,41,42,1263,1281,
            2,511,42,43,1281,1287,2,515,43,44,1287,1299,
            2,521,44,45,1299,1311,2,527,45,46,1311,1335,
            2,537,46,47,1335,1359,2,547,47,48,1359,1365,
            2,551,48,49,1365,1389,2,561,49,50,1389,1395,
            2,565,50,51,1395,1401,2,569,51,52,1401,1413,
            2,575,52,53,1413,1425,1,581,53,54,1425,1788,
            3,704,54,55,1788,1806,3,712,55,56,1806,1824,
            3,720,56,57,1824,1842,3,728,57,58,1842,1860,
            3,736,58,59,1860,1878,3,744,59,60,1878,1896,
            3,752,60,61,1896,1914,3,760,61,62,1914,1932,
            3,768,62,63,1932,1953,3,777,63,64,1953,1959,
            3,781,64,65,1959,1977,3,789,65,66,1977,1995,
            3,797,66,67,1995,2013,3,805,67,68,2013,2037,
            3,815,68,69,2037,2055,3,823,69,70,2055,2073,
            3,831,70,71,2073,2091,3,839,71,72,2091,2109,
            3,847,72,73,2109,2127,3,855,73,74,2127,2145,
            3,863,74,75,2145,2163,3,871,75,76,2163,2181,
            3,879,76,77,2181,2199,3,887,77,78,2199,2220,
            3,896,78,79,2220,2238,3,904,79,80,2238,2256,
            3,912,80,81,2256,2274,3,920,81,82,2274,2292,
            4,928,82,83,2292,2310,5,936,83,84,2310,2334,
            6,946,84,85,2334,2358,7,956,85,86,2358,2364,
            8,960,86,87,2364,2382,9,968,87,88,2382,2397,
            9,975,88,89,2397,2412,9,982,89,90,2412,2496,
            9,1012,90,91,2496,2568,9,1038,91,92,2568,2622,
            9,1058,92,93,2622,2637,9,1065,93,94,2637,2643,
            9,1069,94,95,2643,2658,9,1076,95,96,2658,2664,
            9,1080,96,97,2664,2721,9,1101,97,98,2721,2739,
            9,1109,98,99,2739,2790,
        };
        static readonly int[] Ends={
            255,263,267,273,277,281,285,291,297,301,307,313,321,329,337,
            343,351,359,369,377,385,393,397,409,415,427,437,441,445,449,
            453,457,465,471,475,479,487,491,495,499,503,511,515,521,527,
            537,547,551,561,565,569,575,581,704,712,720,728,736,744,752,
            760,768,777,781,789,797,805,815,823,831,839,847,855,863,871,
            879,887,896,904,912,920,928,936,946,956,960,968,975,982,1012,
            1038,1058,1065,1069,1076,1080,1101,1109,1128,
        };
        static readonly int[] Index={
            253,252,251,249,248,247,244,246,245,242,241,240,238,237,236,234,233,232,
            232,231,230,229,228,227,227,226,225,223,222,221,220,219,218,218,217,216,
            235,214,213,105,209,106,205,207,206,205,204,203,203,202,201,197,199,198,
            193,195,194,189,191,190,185,187,186,184,183,182,179,178,177,175,174,173,
            168,170,169,168,167,166,162,164,163,158,160,159,157,156,155,149,151,150,
            145,147,146,141,143,142,137,139,138,134,136,135,134,133,132,128,130,129,
            127,126,125,125,124,123,119,121,120,115,117,116,111,113,112,109,108,107,
            102,104,103,101,100,99,97,96,95,88,91,89,91,90,89,86,88,87,
            92,86,85,80,82,81,79,78,77,75,74,73,71,70,69,66,65,64,
            62,61,60,58,57,56,54,53,52,49,51,50,48,47,46,45,44,43,
            42,41,40,37,39,38,36,35,34,34,33,32,28,30,29,27,26,25,
            25,24,23,19,21,20,17,16,15,13,12,11,11,10,9,5,7,6,
            5,4,3,254,1,0,253,251,250,246,244,247,242,240,239,238,236,235,
            234,232,230,224,227,225,223,221,220,215,218,216,106,209,109,201,207,205,
            205,203,201,199,197,200,195,193,196,191,189,192,187,185,188,184,182,181,
            179,177,176,175,173,172,170,168,171,171,166,165,164,162,165,160,158,161,
            157,155,154,151,149,152,147,145,148,143,141,144,139,137,140,132,136,134,
            136,132,131,130,128,131,127,125,123,121,119,122,117,115,118,113,111,114,
            109,107,106,104,102,105,101,99,98,97,95,94,86,91,88,91,86,92,
            82,80,83,79,77,76,75,73,72,71,69,68,66,64,63,62,60,59,
            58,56,55,51,49,52,48,46,45,48,43,42,39,37,40,36,34,32,
            30,28,31,27,25,23,21,19,22,17,15,14,13,11,9,7,5,8,
            8,3,2,1,254,2,14,253,250,247,244,249,213,242,239,213,238,235,
            214,230,229,227,224,229,218,223,220,223,218,215,154,179,157,200,207,201,
            193,207,196,208,192,189,208,184,181,158,176,161,162,172,165,166,171,168,
            110,180,153,118,149,148,122,145,144,128,140,137,136,131,137,144,123,122,
            149,115,152,152,114,111,209,102,210,98,210,101,97,210,98,210,84,211,
            92,85,93,75,212,76,67,212,68,27,63,62,31,59,58,36,55,54,
            52,49,54,43,48,45,40,37,42,59,31,28,66,23,22,67,19,18,
            250,17,14,2,9,8,3,8,5,253,13,254,18,244,243,214,235,234,
            215,224,223,224,215,214,179,154,180,197,207,200,207,192,208,184,208,185,
            172,162,175,172,171,165,153,180,154,119,145,122,127,141,140,137,131,128,
            141,127,123,152,111,153,84,210,93,93,85,84,211,76,212,212,67,213,
            32,55,36,42,49,48,49,42,37,31,58,32,23,63,27,9,254,13,
            254,9,2,17,250,249,224,214,229,196,207,197,185,208,188,161,175,162,
            109,209,110,123,144,141,140,128,127,79,211,80,213,67,243,49,37,54,
            54,37,36,62,28,27,253,14,13,17,249,244,230,214,234,192,207,193,
            208,181,180,175,161,176,145,119,148,80,211,83,55,32,58,17,244,18,
            238,213,239,188,208,189,176,158,179,118,148,119,76,211,79,59,28,62,
            67,18,243,242,213,243,157,179,158,115,149,118,71,212,72,23,66,63,
            19,66,22,180,110,208,114,152,115,72,212,75,19,67,66,208,110,209,
            153,111,110,68,212,71,102,209,105,83,211,84,101,210,102,93,210,94,
            94,210,97,262,261,260,262,259,258,258,257,256,258,255,262,259,262,260,
            255,258,256,263,266,265,265,264,263,267,272,271,270,269,268,267,271,270,
            270,268,267,274,276,275,276,274,273,278,280,279,280,278,277,281,284,283,
            283,282,281,288,290,289,288,287,286,290,288,285,288,286,285,294,296,295,
            294,293,292,296,294,291,294,292,291,298,300,299,300,298,297,301,306,305,
            301,303,302,301,305,304,303,301,304,310,312,311,310,309,308,312,310,307,
            310,308,307,320,319,318,318,317,316,316,315,314,316,313,320,320,318,316,
            313,316,314,328,327,326,326,325,324,324,323,322,324,321,328,328,326,324,
            321,324,322,336,335,334,334,333,332,332,331,330,332,329,336,336,334,332,
            329,332,330,340,342,341,340,339,338,342,340,337,340,338,337,350,349,348,
            350,347,346,346,345,344,346,343,350,347,350,348,343,346,344,358,357,356,
            358,355,354,354,353,352,354,351,358,355,358,356,351,354,352,368,367,366,
            363,365,364,362,361,360,363,366,365,362,360,359,366,363,368,368,362,359,
            362,368,363,376,375,374,374,373,372,372,371,370,372,369,376,376,374,372,
            369,372,370,380,383,382,382,381,380,380,379,378,380,377,384,383,380,384,
            377,380,378,392,391,390,390,389,388,388,387,386,388,385,392,392,390,388,
            385,388,386,393,396,395,395,394,393,397,408,407,403,405,404,403,402,401,
            400,399,398,400,397,407,405,403,406,406,401,400,397,400,398,401,406,403,
            400,407,406,412,414,413,412,411,410,414,412,409,412,410,409,415,426,425,
            421,423,422,421,420,419,418,417,416,418,415,425,423,421,424,424,419,418,
            415,418,416,419,424,421,418,425,424,436,435,434,431,433,432,430,429,428,
            433,431,434,430,428,427,436,434,431,436,430,427,430,436,431,437,440,439,
            439,438,437,441,444,443,443,442,441,446,448,447,448,446,445,450,452,451,
            452,450,449,454,456,455,456,454,453,464,463,462,464,461,460,460,459,458,
            460,457,464,461,464,462,457,460,458,468,470,469,468,467,466,470,468,465,
            468,466,465,471,474,473,473,472,471,475,478,477,477,476,475,486,485,484,
            486,483,482,482,481,480,482,479,486,483,486,484,479,482,480,487,490,489,
            489,488,487,492,494,493,494,492,491,496,498,497,498,496,495,500,502,501,
            502,500,499,510,509,508,510,507,506,506,505,504,506,503,510,507,510,508,
            503,506,504,511,514,513,513,512,511,515,520,519,518,517,516,515,519,518,
            518,516,515,524,526,525,524,523,522,526,524,521,524,522,521,536,535,534,
            536,533,532,532,531,530,530,529,528,532,527,536,533,536,534,532,530,528,
            527,532,528,537,546,545,544,543,542,540,539,538,540,537,545,544,542,541,
            537,540,538,540,544,541,544,540,545,548,550,549,550,548,547,551,560,559,
            558,557,556,554,553,552,554,551,559,558,556,555,551,554,552,554,558,555,
            558,554,559,562,564,563,564,562,561,565,568,567,567,566,565,572,574,573,
            572,571,570,574,572,569,572,570,569,578,580,579,578,577,576,580,578,575,
            578,576,575,699,701,700,695,697,696,694,693,692,692,691,690,689,688,687,
            687,686,685,684,683,682,677,679,678,673,675,674,669,671,670,637,660,638,
            667,666,665,663,662,661,659,658,657,655,654,653,653,652,651,649,648,647,
            649,646,645,642,644,643,638,640,639,634,636,635,630,632,631,630,629,628,
            627,626,625,623,622,621,619,618,617,615,614,613,613,612,611,610,609,608,
            608,607,606,605,604,603,601,600,599,597,596,595,593,592,591,589,588,587,
            586,585,584,703,582,581,701,699,702,697,695,698,605,692,690,689,687,685,
            684,682,681,679,677,680,675,673,676,671,669,672,664,667,665,663,661,660,
            659,657,656,650,653,651,646,649,647,644,642,645,640,638,641,636,634,637,
            632,630,633,624,627,625,623,621,620,619,617,616,685,608,689,689,606,690,
            605,603,602,601,599,598,597,595,594,593,591,590,589,587,586,589,584,583,
            582,703,583,598,698,601,608,685,610,681,611,684,610,684,611,613,681,615,
            664,630,667,659,638,660,634,660,637,656,641,659,642,655,645,653,650,655,
            650,649,645,630,664,633,669,627,672,668,627,669,673,623,676,677,616,680,
            692,602,694,601,695,602,695,601,698,702,594,703,583,590,589,584,589,586,
            684,610,685,611,681,613,660,634,663,655,650,645,627,668,628,624,672,627,
            620,676,623,602,692,605,694,602,695,699,594,702,590,583,593,593,583,703,
            615,681,680,615,680,616,633,663,634,641,655,642,623,672,624,672,623,673,
            605,690,606,593,703,594,628,667,630,663,633,664,655,641,656,667,628,668,
            606,689,608,594,699,597,676,620,677,638,659,641,619,677,620,698,597,699,
            616,677,619,597,698,598,704,711,710,707,709,708,707,706,705,704,709,707,
            707,705,704,709,704,710,712,719,718,718,717,716,715,714,713,715,712,718,
            718,716,715,712,715,713,720,727,726,723,725,724,723,722,721,723,720,726,
            725,723,726,720,723,721,728,735,734,734,733,732,731,730,729,731,728,734,
            734,732,731,728,731,729,736,743,742,742,741,740,739,738,737,739,736,742,
            742,740,739,736,739,737,744,751,750,750,749,748,747,746,745,747,744,750,
            750,748,747,744,747,745,752,759,758,758,757,756,755,754,753,755,752,758,
            758,756,755,752,755,753,760,767,766,763,765,764,763,762,761,763,760,766,
            765,763,766,760,763,761,768,776,775,775,774,773,772,771,770,770,769,768,
            772,775,773,772,770,768,775,772,768,777,780,779,779,778,777,781,788,787,
            787,786,785,784,783,782,784,781,787,787,785,784,781,784,782,789,796,795,
            792,794,793,792,791,790,792,789,795,794,792,795,789,792,790,797,804,803,
            803,802,801,800,799,798,800,797,803,803,801,800,797,800,798,805,814,813,
            813,812,811,810,809,808,808,807,806,810,805,813,813,811,810,810,808,806,
            805,810,806,815,822,821,821,820,819,818,817,816,818,815,821,821,819,818,
            815,818,816,823,830,829,829,828,827,826,825,824,826,823,829,829,827,826,
            823,826,824,831,838,837,837,836,835,834,833,832,834,831,837,837,835,834,
            831,834,832,839,846,845,842,844,843,842,841,840,842,839,845,844,842,845,
            839,842,840,847,854,853,850,852,851,850,849,848,850,847,853,852,850,853,
            847,850,848,855,862,861,858,860,859,858,857,856,858,855,861,860,858,861,
            855,858,856,863,870,869,866,868,867,866,865,864,866,863,869,868,866,869,
            863,866,864,871,878,877,874,876,875,874,873,872,874,871,877,876,874,877,
            871,874,872,879,886,885,882,884,883,882,881,880,882,879,885,884,882,885,
            879,882,880,887,895,894,894,893,892,891,890,889,891,888,887,891,894,892,
            888,891,889,894,891,887,896,903,902,902,901,900,899,898,897,899,896,902,
            902,900,899,896,899,897,904,911,910,910,909,908,907,906,905,907,904,910,
            910,908,907,904,907,905,912,919,918,918,917,916,915,914,913,915,912,918,
            918,916,915,912,915,913,920,927,926,923,925,924,923,922,921,923,920,926,
            925,923,926,920,923,921,931,934,933,933,932,931,930,929,928,930,934,931,
            935,930,928,934,930,935,945,944,943,942,941,940,939,938,937,937,936,945,
            945,943,942,942,940,939,939,937,945,945,942,939,952,954,953,949,951,950,
            949,948,947,947,946,955,954,952,955,951,949,952,949,947,955,955,952,949,
            957,959,958,959,957,956,964,966,965,964,963,962,967,961,960,966,964,967,
            961,967,962,967,964,962,972,974,973,970,974,971,974,970,969,974,969,968,
            971,974,972,979,981,980,976,979,978,978,977,976,979,975,981,975,979,976,
            990,1010,1009,993,1008,995,1005,1007,1006,996,1005,1004,996,1003,1002,999,1001,1000,
            1001,999,998,1001,997,996,995,994,993,993,992,991,987,985,988,985,987,986,
            989,985,984,990,983,982,1010,990,1011,996,1007,1005,996,1002,1001,1001,998,997,
            1009,993,991,988,985,989,983,990,984,1007,996,1008,1003,996,1004,990,1009,991,
            989,984,990,995,1008,996,1011,990,982,993,1009,1008,1025,1036,1026,1031,1034,1033,
            1033,1032,1031,1034,1030,1029,1035,1028,1027,1021,1023,1022,1019,1021,1020,1021,1019,1018,
            1014,1025,1016,1016,1015,1014,1025,1013,1012,1026,1036,1035,1030,1034,1031,1034,1028,1035,
            1018,1023,1021,1024,1018,1017,1025,1014,1013,1028,1034,1029,1035,1027,1026,1023,1018,1024,
            1016,1025,1017,1036,1025,1037,1024,1017,1025,1037,1025,1012,1051,1054,1052,1054,1053,1052,
            1057,1049,1048,1057,1048,1047,1047,1046,1045,1042,1044,1043,1044,1042,1041,1041,1040,1039,
            1054,1051,1055,1049,1057,1050,1038,1045,1044,1044,1041,1039,1055,1051,1056,1056,1050,1057,
            1044,1039,1038,1050,1056,1051,1057,1045,1038,1045,1057,1047,1061,1064,1063,1063,1062,1061,
            1064,1060,1059,1064,1059,1058,1064,1061,1060,1065,1068,1067,1067,1066,1065,1070,1075,1074,
            1070,1073,1072,1072,1071,1070,1075,1070,1069,1073,1070,1074,1076,1079,1078,1078,1077,1076,
            1080,1100,1099,1095,1098,1097,1097,1096,1095,1098,1094,1093,1087,1085,1088,1085,1087,1086,
            1083,1091,1084,1091,1083,1082,1091,1080,1099,1092,1099,1098,1098,1095,1094,1088,1085,1089,
            1084,1091,1090,1080,1091,1081,1098,1093,1092,1084,1089,1085,1099,1092,1091,1089,1084,1090,
            1081,1091,1082,1102,1108,1107,1106,1105,1104,1106,1102,1107,1108,1102,1101,1103,1106,1104,
            1102,1106,1103,1118,1127,1126,1126,1125,1124,1121,1123,1122,1123,1121,1120,1111,1115,1114,
            1111,1114,1113,1113,1112,1111,1118,1109,1127,1118,1126,1124,1123,1120,1124,1115,1111,1116,
            1117,1111,1110,1124,1120,1119,1116,1111,1117,1109,1118,1110,1124,1119,1118,1110,1118,1117,
        };
        // Building-only clearance rectangles. Bearing is clockwise from north.
        public static readonly float[] ExtraMasks={
            -103.781f,546.332f,23.000f,23.000f,14.390f,
            -90.803f,515.231f,67.000f,21.000f,14.390f,
            -75.636f,559.862f,14.000f,76.000f,14.390f,
            424.413f,-170.216f,16.000f,16.000f,14.390f,
            -463.862f,58.309f,16.000f,16.000f,14.390f,
            -98.993f,-367.322f,56.000f,240.000f,14.390f,
            -11.079f,334.653f,128.000f,166.000f,14.390f,
            177.209f,284.279f,128.000f,166.000f,14.390f,
            82.733f,310.790f,57.000f,148.000f,14.390f,
        };
        static readonly float[] Gates={
            447.734f,114.306f,456.974f,114.213f,4, // A1 / w389683400
            450.064f,114.283f,462.727f,130.502f,2, // A1 / w389683400
            456.974f,114.213f,474.077f,130.388f,2, // A1 / w389683400
            448.650f,170.400f,457.889f,170.275f,4, // A2 / w389683382
            450.980f,170.368f,463.738f,189.356f,2, // A2 / w389683382
            457.889f,170.275f,475.087f,189.202f,2, // A2 / w389683382
            448.458f,231.274f,457.697f,231.141f,4, // A3 / w389683384
            450.788f,231.241f,463.666f,257.478f,2, // A3 / w389683384
            457.697f,231.141f,475.015f,257.315f,2, // A3 / w389683384
            449.098f,291.068f,458.338f,291.001f,4, // A4 / w389683388
            451.428f,291.051f,464.097f,314.417f,2, // A4 / w389683388
            458.338f,291.001f,475.447f,314.335f,2, // A4 / w389683388
            447.586f,347.724f,456.826f,347.644f,4, // A5 / w389683381
            449.916f,347.704f,462.615f,370.748f,2, // A5 / w389683381
            456.826f,347.644f,473.964f,370.650f,2, // A5 / w389683381
            447.072f,410.490f,456.309f,410.272f,4, // A6 / w389683389
            449.401f,410.435f,462.781f,447.635f,2, // A6 / w389683389
            456.309f,410.272f,474.128f,447.367f,2, // A6 / w389683389
            579.932f,36.490f,579.885f,45.730f,4, // B1 / w389683390
            579.920f,38.820f,551.313f,51.175f,2, // B1 / w389683390
            579.885f,45.730f,551.256f,62.525f,2, // B1 / w389683390
            528.280f,-52.070f,528.467f,-61.308f,4, // B2 / w389682674
            528.327f,-54.400f,540.138f,-66.662f,2, // B2 / w389682674
            528.467f,-61.308f,540.368f,-78.010f,2, // B2 / w389682674
            633.972f,36.372f,634.008f,45.612f,4, // B3 / w389683387
            633.981f,38.702f,609.727f,51.297f,2, // B3 / w389683387
            634.008f,45.612f,609.771f,62.647f,2, // B3 / w389683387
            586.328f,-52.210f,586.330f,-61.450f,4, // B4 / w389682669
            586.328f,-54.540f,599.899f,-67.037f,2, // B4 / w389682669
            586.330f,-61.450f,599.902f,-78.387f,2, // B4 / w389682669
            704.832f,36.178f,704.911f,45.418f,4, // B5 / w389683385
            704.852f,38.508f,677.307f,51.243f,2, // B5 / w389683385
            704.911f,45.418f,677.404f,62.593f,2, // B5 / w389683385
            635.436f,-52.714f,635.370f,-61.954f,4, // B6 / w389682746
            635.419f,-55.044f,661.444f,-67.729f,2, // B6 / w389682746
            635.370f,-61.954f,661.363f,-79.079f,2, // B6 / w389682746
            445.038f,-190.670f,454.278f,-190.713f,4, // C1 / w389682672
            447.368f,-190.681f,459.966f,-169.808f,2, // C1 / w389682672
            454.278f,-190.713f,471.315f,-169.861f,2, // C1 / w389682672
            362.948f,-434.994f,353.708f,-434.989f,4, // C10 / w389682332
            360.618f,-434.993f,340.185f,-457.581f,2, // C10 / w389682332
            353.708f,-434.989f,328.835f,-457.575f,2, // C10 / w389682332
            363.718f,-136.688f,354.478f,-136.745f,4, // C2 / w389682342
            361.388f,-136.702f,341.634f,-153.804f,2, // C2 / w389682342
            354.478f,-136.745f,330.284f,-153.874f,2, // C2 / w389682342
            461.660f,-278.998f,470.899f,-279.130f,4, // C3 / w389682680
            463.990f,-279.031f,476.964f,-245.957f,2, // C3 / w389682680
            470.899f,-279.130f,488.313f,-246.119f,2, // C3 / w389682680
            461.660f,-278.998f,472.599f,-279.155f,20, // C3 / w389682680
            472.599f,-279.155f,499.372f,-246.277f,18, // C3 / w389682680
            363.334f,-204.704f,354.094f,-204.746f,4, // C4 / w389682334
            361.004f,-204.714f,341.856f,-227.661f,2, // C4 / w389682334
            354.094f,-204.746f,330.506f,-227.712f,2, // C4 / w389682334
            448.886f,-344.974f,458.126f,-345.012f,4, // C5 / w389682675
            451.216f,-344.984f,463.809f,-322.565f,2, // C5 / w389682675
            458.126f,-345.012f,475.159f,-322.612f,2, // C5 / w389682675
            363.180f,-285.654f,353.940f,-285.722f,4, // C6 / w389682345
            360.850f,-285.671f,340.026f,-305.264f,2, // C6 / w389682345
            353.940f,-285.722f,328.676f,-305.348f,2, // C6 / w389682345
            461.832f,-423.806f,471.072f,-423.880f,4, // C7 / w389682676
            464.162f,-423.825f,476.863f,-398.754f,2, // C7 / w389682676
            471.072f,-423.880f,488.213f,-398.845f,2, // C7 / w389682676
            461.832f,-423.806f,472.772f,-423.894f,20, // C7 / w389682676
            472.772f,-423.894f,499.272f,-398.934f,18, // C7 / w389682676
            363.478f,-358.604f,354.238f,-358.535f,4, // C8 / w389682333
            361.148f,-358.586f,338.726f,-381.597f,2, // C8 / w389682333
            354.238f,-358.535f,327.377f,-381.512f,2, // C8 / w389682333
            449.640f,-500.976f,458.879f,-501.104f,4, // C9 / w389682668
            451.970f,-501.008f,464.828f,-475.222f,2, // C9 / w389682668
            458.879f,-501.104f,476.177f,-475.379f,2, // C9 / w389682668
            229.290f,-51.078f,229.132f,-60.317f,4, // D1 / w389682343
            229.250f,-53.408f,250.466f,-67.481f,2, // D1 / w389682343
            229.132f,-60.317f,250.272f,-78.829f,2, // D1 / w389682343
            163.836f,-51.204f,163.792f,-60.444f,4, // D2 / w389682335
            163.825f,-53.534f,183.170f,-66.704f,2, // D2 / w389682335
            163.792f,-60.444f,183.116f,-78.054f,2, // D2 / w389682335
            88.542f,-49.338f,88.459f,-58.578f,4, // D3 / w389682339
            88.521f,-51.668f,108.397f,-65.280f,2, // D3 / w389682339
            88.459f,-58.578f,108.294f,-76.630f,2, // D3 / w389682339
            20.634f,-45.148f,20.462f,-54.386f,4, // D4 / w389682331
            20.591f,-47.478f,36.552f,-63.918f,2, // D4 / w389682331
            20.462f,-54.386f,36.340f,-75.267f,2, // D4 / w389682331
            -80.544f,-50.862f,-80.656f,-60.101f,4, // D5 / w389682344
            -80.572f,-53.192f,-62.162f,-66.665f,2, // D5 / w389682344
            -80.656f,-60.101f,-62.300f,-78.014f,2, // D5 / w389682344
            -154.442f,-49.234f,-154.492f,-58.474f,4, // D6 / w389682338
            -154.455f,-51.564f,-131.784f,-68.469f,2, // D6 / w389682338
            -154.492f,-58.474f,-131.846f,-79.818f,2, // D6 / w389682338
            -221.358f,-49.058f,-221.379f,-58.298f,4, // D7 / w389682329
            -221.363f,-51.388f,-203.035f,-66.382f,2, // D7 / w389682329
            -221.379f,-58.298f,-203.061f,-77.732f,2, // D7 / w389682329
            -275.466f,-48.986f,-280.441f,-58.091f,4, // D8 / w389682336
            -275.531f,-51.315f,-268.788f,-64.007f,2, // D8 / w389682336
            -280.441f,-58.091f,-269.103f,-75.353f,2, // D8 / w389682336
            -363.844f,-186.568f,-354.604f,-186.568f,4, // E1 / w389682346
            -361.514f,-186.568f,-349.014f,-168.057f,2, // E1 / w389682346
            -354.604f,-186.568f,-337.664f,-168.057f,2, // E1 / w389682346
            -449.376f,-423.720f,-458.616f,-423.815f,4, // E10 / w389681981
            -451.706f,-423.744f,-463.897f,-453.907f,2, // E10 / w389681981
            -458.616f,-423.815f,-475.247f,-454.023f,2, // E10 / w389681981
            -447.826f,-132.234f,-457.065f,-132.073f,4, // E2 / w389681974
            -450.156f,-132.194f,-463.269f,-152.127f,2, // E2 / w389681974
            -457.065f,-132.073f,-474.617f,-151.930f,2, // E2 / w389681974
            -362.018f,-274.268f,-352.778f,-274.332f,4, // E3 / w389682340
            -359.688f,-274.284f,-346.986f,-245.264f,2, // E3 / w389682340
            -352.778f,-274.332f,-335.636f,-245.343f,2, // E3 / w389682340
            -460.952f,-193.000f,-470.192f,-192.929f,4, // E4 / w389681972
            -463.282f,-192.982f,-476.027f,-224.860f,2, // E4 / w389681972
            -470.192f,-192.929f,-487.377f,-224.772f,2, // E4 / w389681972
            -460.952f,-193.000f,-471.892f,-192.916f,20, // E4 / w389681972
            -471.892f,-192.916f,-498.437f,-224.687f,18, // E4 / w389681972
            -363.680f,-335.768f,-354.440f,-335.738f,4, // E5 / w389682341
            -361.350f,-335.760f,-348.906f,-318.636f,2, // E5 / w389682341
            -354.440f,-335.738f,-337.556f,-318.599f,2, // E5 / w389682341
            -447.600f,-281.194f,-456.839f,-281.076f,4, // E6 / w389681975
            -449.930f,-281.164f,-462.722f,-303.265f,2, // E6 / w389681975
            -456.839f,-281.076f,-474.071f,-303.121f,2, // E6 / w389681975
            -363.234f,-412.582f,-353.994f,-412.636f,4, // E7 / w389682330
            -360.904f,-412.596f,-348.305f,-395.574f,2, // E7 / w389682330
            -353.994f,-412.636f,-336.955f,-395.640f,2, // E7 / w389682330
            -461.016f,-346.772f,-470.256f,-346.761f,4, // E8 / w389681980
            -463.346f,-346.769f,-475.882f,-378.695f,2, // E8 / w389681980
            -470.256f,-346.761f,-487.232f,-378.682f,2, // E8 / w389681980
            -461.016f,-346.772f,-471.956f,-346.760f,20, // E8 / w389681980
            -471.956f,-346.760f,-498.292f,-378.669f,18, // E8 / w389681980
            -362.978f,-481.418f,-353.739f,-481.543f,4, // E9 / w389682337
            -360.648f,-481.450f,-347.998f,-470.448f,2, // E9 / w389682337
            -353.739f,-481.543f,-336.649f,-470.602f,2, // E9 / w389682337
            -574.068f,-45.184f,-573.990f,-54.424f,4, // F1 / w389681976
            -574.048f,-47.514f,-556.699f,-59.868f,2, // F1 / w389681976
            -573.990f,-54.424f,-556.603f,-71.218f,2, // F1 / w389681976
            -533.450f,38.968f,-533.371f,48.208f,4, // F2 / w389683393
            -533.430f,41.298f,-547.916f,55.642f,2, // F2 / w389683393
            -533.371f,48.208f,-547.818f,66.991f,2, // F2 / w389683393
            -633.182f,-46.766f,-633.236f,-56.006f,4, // F3 / w389681979
            -633.196f,-49.096f,-615.783f,-61.698f,2, // F3 / w389681979
            -633.236f,-56.006f,-615.850f,-73.048f,2, // F3 / w389681979
            -592.160f,39.148f,-592.232f,48.388f,4, // F4 / w389683396
            -592.178f,41.478f,-607.692f,53.858f,2, // F4 / w389683396
            -592.232f,48.388f,-607.781f,65.207f,2, // F4 / w389683396
            -690.668f,-45.288f,-695.335f,-54.555f,4, // F5 / w389681978
            -690.655f,-47.618f,-683.726f,-60.078f,2, // F5 / w389681978
            -695.335f,-54.555f,-683.660f,-71.428f,2, // F5 / w389681978
            -635.560f,41.158f,-635.517f,50.398f,4, // F6 / w389683386
            -635.549f,43.488f,-673.281f,56.165f,2, // F6 / w389683386
            -635.517f,50.398f,-673.228f,67.515f,2, // F6 / w389683386
            -446.380f,163.388f,-455.620f,163.447f,4, // G1 / w1222245559
            -448.710f,163.403f,-469.942f,145.151f,2, // G1 / w1222245559
            -455.620f,163.447f,-481.291f,145.223f,2, // G1 / w1222245559
            -446.592f,231.216f,-455.832f,231.223f,4, // G2 / w389683391
            -448.922f,231.218f,-470.221f,212.016f,2, // G2 / w389683391
            -455.832f,231.223f,-481.571f,212.025f,2, // G2 / w389683391
            -446.620f,312.620f,-455.860f,312.572f,4, // G3 / w389683402
            -448.950f,312.608f,-466.663f,288.464f,2, // G3 / w389683402
            -455.860f,312.572f,-478.013f,288.405f,2, // G3 / w389683402
            -446.908f,380.558f,-456.148f,380.572f,4, // G4 / w389683398
            -449.238f,380.562f,-465.250f,363.330f,2, // G4 / w389683398
            -456.148f,380.572f,-476.600f,363.348f,2, // G4 / w389683398
            -446.608f,446.740f,-455.849f,451.457f,4, // G5 / w389683383
            -448.938f,446.739f,-468.112f,438.934f,2, // G5 / w389683383
            -455.849f,451.457f,-479.462f,438.931f,2, // G5 / w389683383
            538.030f,-980.122f,538.011f,-970.482f,12, // S101 / w1062847290
            538.025f,-977.392f,506.879f,-964.953f,10, // S101 / w1062847290
            538.011f,-970.482f,506.856f,-953.603f,10, // S101 / w1062847290
            469.106f,-1138.986f,469.073f,-1148.626f,12, // S102 / w1062847251
            469.097f,-1141.716f,487.938f,-1154.280f,10, // S102 / w1062847251
            469.073f,-1148.626f,487.899f,-1165.630f,10, // S102 / w1062847251
            474.982f,-981.046f,474.986f,-971.406f,12, // S103 / w1062847291
            474.983f,-978.316f,434.345f,-965.800f,10, // S103 / w1062847291
            474.986f,-971.406f,434.350f,-954.450f,10, // S103 / w1062847291
            397.884f,-1139.238f,397.885f,-1148.878f,12, // S104 / w1062847252
            397.884f,-1141.968f,415.692f,-1154.466f,10, // S104 / w1062847252
            397.885f,-1148.878f,415.693f,-1165.816f,10, // S104 / w1062847252
            403.336f,-980.782f,403.352f,-971.142f,12, // S105 / w1062847292
            403.340f,-978.052f,362.313f,-965.485f,10, // S105 / w1062847292
            403.352f,-971.142f,362.332f,-954.135f,10, // S105 / w1062847292
            325.672f,-1138.964f,325.568f,-1148.603f,12, // S106 / w1062847253
            325.643f,-1141.694f,344.249f,-1154.395f,10, // S106 / w1062847253
            325.568f,-1148.603f,344.126f,-1165.745f,10, // S106 / w1062847253
            331.030f,-980.280f,331.118f,-970.640f,12, // S107 / w1062847294
            331.055f,-977.550f,291.308f,-964.687f,10, // S107 / w1062847294
            331.118f,-970.640f,291.412f,-953.338f,10, // S107 / w1062847294
            253.606f,-1139.470f,253.555f,-1149.110f,12, // S108 / w1062847254
            253.592f,-1142.200f,272.039f,-1154.798f,10, // S108 / w1062847254
            253.555f,-1149.110f,271.979f,-1166.148f,10, // S108 / w1062847254
            259.026f,-979.632f,259.083f,-969.992f,12, // S109 / w1062847293
            259.042f,-976.902f,217.390f,-964.155f,10, // S109 / w1062847293
            259.083f,-969.992f,217.458f,-952.805f,10, // S109 / w1062847293
            168.672f,-1135.772f,168.629f,-1145.412f,12, // S110 / w1062847255
            168.660f,-1138.502f,200.934f,-1151.145f,10, // S110 / w1062847255
            168.629f,-1145.412f,200.883f,-1162.495f,10, // S110 / w1062847255
            174.020f,-976.964f,174.048f,-967.324f,12, // S111 / w1062847279
            174.028f,-974.234f,138.960f,-961.633f,10, // S111 / w1062847279
            174.048f,-967.324f,138.993f,-950.283f,10, // S111 / w1062847279
            174.020f,-976.964f,174.053f,-965.624f,28, // S111 / w1062847279
            174.053f,-965.624f,139.025f,-939.223f,26, // S111 / w1062847279
            87.720f,-1135.730f,87.762f,-1145.370f,12, // S112 / w1062847256
            87.732f,-1138.460f,120.015f,-1150.819f,10, // S112 / w1062847256
            87.762f,-1145.370f,120.065f,-1162.169f,10, // S112 / w1062847256
            87.720f,-1135.730f,87.769f,-1147.070f,28, // S112 / w1062847256
            87.769f,-1147.070f,120.113f,-1173.229f,26, // S112 / w1062847256
            93.068f,-976.876f,93.074f,-967.236f,12, // S113 / w1062847282
            93.070f,-974.146f,52.762f,-961.620f,10, // S113 / w1062847282
            93.074f,-967.236f,52.769f,-950.270f,10, // S113 / w1062847282
            93.068f,-976.876f,93.075f,-965.536f,28, // S113 / w1062847282
            93.075f,-965.536f,52.776f,-939.210f,26, // S113 / w1062847282
            -2.360f,-1135.106f,-2.310f,-1144.746f,12, // S114 / w1062847261
            -2.346f,-1137.836f,32.424f,-1150.157f,10, // S114 / w1062847261
            -2.310f,-1144.746f,32.483f,-1161.507f,10, // S114 / w1062847261
            -2.360f,-1135.106f,-2.301f,-1146.446f,28, // S114 / w1062847261
            -2.301f,-1146.446f,32.540f,-1172.566f,26, // S114 / w1062847261
            3.210f,-976.122f,3.196f,-966.482f,12, // S115 / w1062847285
            3.206f,-973.392f,-34.821f,-960.947f,10, // S115 / w1062847285
            3.196f,-966.482f,-34.837f,-949.597f,10, // S115 / w1062847285
            3.210f,-976.122f,3.194f,-964.782f,28, // S115 / w1062847285
            3.194f,-964.782f,-34.853f,-938.537f,26, // S115 / w1062847285
            -92.110f,-1134.878f,-92.093f,-1144.518f,12, // S116 / w1062847263
            -92.105f,-1137.608f,-55.196f,-1150.042f,10, // S116 / w1062847263
            -92.093f,-1144.518f,-55.176f,-1161.392f,10, // S116 / w1062847263
            -92.110f,-1134.878f,-92.090f,-1146.218f,28, // S116 / w1062847263
            -92.090f,-1146.218f,-55.156f,-1172.452f,26, // S116 / w1062847263
            -88.988f,-975.582f,-89.045f,-965.942f,12, // S117 / w1062847288
            -89.004f,-972.852f,-122.751f,-960.553f,10, // S117 / w1062847288
            -89.045f,-965.942f,-122.818f,-949.203f,10, // S117 / w1062847288
            -88.988f,-975.582f,-89.055f,-964.242f,28, // S117 / w1062847288
            -89.055f,-964.242f,-122.884f,-938.143f,26, // S117 / w1062847288
            -172.646f,-1134.712f,-172.673f,-1144.352f,12, // S118 / w1062847266
            -172.654f,-1137.442f,-141.670f,-1150.028f,10, // S118 / w1062847266
            -172.673f,-1144.352f,-141.702f,-1161.378f,10, // S118 / w1062847266
            -172.646f,-1134.712f,-172.678f,-1146.052f,28, // S118 / w1062847266
            -172.678f,-1146.052f,-141.732f,-1172.438f,26, // S118 / w1062847266
            -167.148f,-975.788f,-167.181f,-966.148f,12, // S119 / w1062847273
            -167.157f,-973.058f,-202.425f,-960.678f,10, // S119 / w1062847273
            -167.181f,-966.148f,-202.463f,-949.328f,10, // S119 / w1062847273
            -254.000f,-1134.044f,-254.006f,-1143.684f,12, // S120 / w1062847268
            -254.002f,-1136.774f,-221.692f,-1149.295f,10, // S120 / w1062847268
            -254.006f,-1143.684f,-221.700f,-1160.645f,10, // S120 / w1062847268
            -250.110f,-975.444f,-250.081f,-965.804f,12, // S121 / w1062847274
            -250.102f,-972.714f,-275.412f,-960.138f,10, // S121 / w1062847274
            -250.081f,-965.804f,-275.378f,-948.788f,10, // S121 / w1062847274
            -325.998f,-1134.010f,-325.974f,-1143.650f,12, // S122 / w1062847269
            -325.991f,-1136.740f,-294.487f,-1149.162f,10, // S122 / w1062847269
            -325.974f,-1143.650f,-294.459f,-1160.512f,10, // S122 / w1062847269
            -319.518f,-975.502f,-319.471f,-965.862f,12, // S123 / w1062847275
            -319.505f,-972.772f,-347.514f,-960.135f,10, // S123 / w1062847275
            -319.471f,-965.862f,-347.458f,-948.785f,10, // S123 / w1062847275
            -397.184f,-1134.716f,-397.207f,-1144.356f,12, // S124 / w1062847270
            -397.190f,-1137.446f,-366.950f,-1150.017f,10, // S124 / w1062847270
            -397.207f,-1144.356f,-366.977f,-1161.367f,10, // S124 / w1062847270
            -392.202f,-975.588f,-392.205f,-965.948f,12, // S125 / w1062847276
            -392.203f,-972.858f,-419.793f,-960.367f,10, // S125 / w1062847276
            -392.205f,-965.948f,-419.797f,-949.017f,10, // S125 / w1062847276
            -469.770f,-1134.360f,-469.791f,-1144.000f,12, // S126 / w1062847271
            -469.776f,-1137.090f,-438.874f,-1149.656f,10, // S126 / w1062847271
            -469.791f,-1144.000f,-438.898f,-1161.006f,10, // S126 / w1062847271
            -464.156f,-974.548f,-464.063f,-964.908f,12, // S127 / w1062847277
            -464.130f,-971.818f,-492.453f,-959.044f,10, // S127 / w1062847277
            -464.063f,-964.908f,-492.344f,-947.694f,10, // S127 / w1062847277
            -532.666f,-1134.306f,-532.654f,-1143.946f,12, // S128 / w1062847272
            -532.663f,-1137.036f,-511.750f,-1149.511f,10, // S128 / w1062847272
            -532.654f,-1143.946f,-511.736f,-1160.861f,10, // S128 / w1062847272
        };
        static readonly float[] StandLines={
            445.073f,136.880f,510.070f,136.227f,444.655f,196.881f,509.649f,196.002f,446.405f,265.827f,
            511.399f,264.893f,448.042f,322.634f,513.040f,322.164f,446.275f,378.989f,511.272f,378.429f,
            447.682f,456.093f,512.664f,454.562f,543.286f,36.931f,542.956f,101.930f,544.806f,-55.162f,
            546.124f,-120.149f,601.571f,37.219f,601.827f,102.219f,605.044f,-54.650f,605.056f,-119.650f,
            669.093f,37.929f,669.648f,102.926f,669.625f,-56.270f,669.163f,-121.268f,446.939f,-161.808f,
            511.938f,-162.111f,350.180f,-465.687f,285.180f,-465.651f,351.673f,-160.183f,286.674f,-160.582f,
            445.090f,-237.400f,510.083f,-238.330f,351.892f,-235.716f,286.893f,-236.008f,445.701f,-314.390f,
            510.700f,-314.659f,350.080f,-312.563f,285.082f,-313.045f,449.058f,-390.431f,514.056f,-390.952f,
            348.665f,-389.772f,283.667f,-389.284f,449.525f,-466.910f,514.518f,-467.809f,258.736f,-57.621f,
            257.622f,-122.611f,190.578f,-56.739f,190.272f,-121.738f,116.072f,-55.349f,115.486f,-120.347f,
            42.907f,-54.035f,41.694f,-119.024f,-54.995f,-56.751f,-55.787f,-121.746f,-123.630f,-58.513f,
            -123.984f,-123.512f,-196.047f,-56.398f,-196.196f,-121.397f,-263.584f,-53.122f,-265.389f,-118.097f,
            -363.977f,-161.036f,-298.977f,-161.036f,-452.245f,-461.888f,-517.242f,-462.554f,-453.403f,-159.946f,
            -518.394f,-158.817f,-365.128f,-237.037f,-300.130f,-237.489f,-452.879f,-233.138f,-517.877f,-232.638f,
            -365.575f,-312.210f,-300.575f,-311.998f,-452.826f,-311.492f,-517.820f,-310.663f,-366.227f,-388.985f,
            -301.228f,-389.363f,-457.143f,-386.816f,-522.143f,-386.742f,-366.519f,-465.297f,-301.525f,-466.178f,
            -550.250f,-48.915f,-549.702f,-113.912f,-553.543f,45.690f,-552.984f,110.687f,-609.065f,-47.245f,
            -609.447f,-112.244f,-613.451f,42.294f,-613.956f,107.292f,-678.896f,-47.939f,-678.521f,-112.938f,
            -681.444f,42.793f,-681.140f,107.792f,-459.986f,138.112f,-524.985f,138.528f,-460.227f,204.719f,
            -525.227f,204.769f,-456.621f,280.416f,-521.621f,280.080f,-455.260f,356.769f,-520.260f,356.869f,
            -458.111f,434.037f,-523.111f,434.019f,498.806f,-978.827f,498.679f,-913.827f,495.159f,-1137.040f,
            494.937f,-1202.040f,426.240f,-979.229f,426.266f,-914.229f,422.444f,-1136.758f,422.451f,-1201.758f,
            354.191f,-979.049f,354.297f,-914.050f,351.552f,-1136.491f,350.850f,-1201.487f,283.073f,-979.555f,
            283.665f,-914.557f,279.159f,-1136.529f,278.813f,-1201.528f,209.206f,-978.300f,209.592f,-913.301f,
            209.102f,-1135.816f,208.813f,-1200.815f,130.819f,-976.070f,131.006f,-911.070f,128.044f,-1134.429f,
            128.327f,-1199.429f,44.651f,-977.547f,44.693f,-912.547f,40.451f,-1136.011f,40.787f,-1201.010f,
            -42.897f,-977.554f,-42.990f,-912.554f,-47.120f,-1136.114f,-47.005f,-1201.114f,-130.748f,-977.797f,
            -131.135f,-912.798f,-133.531f,-1136.148f,-133.712f,-1201.148f,-210.473f,-975.811f,-210.694f,-910.812f,
            -213.583f,-1136.152f,-213.627f,-1201.152f,-283.559f,-975.661f,-283.363f,-910.661f,-286.420f,-1135.705f,
            -286.259f,-1200.705f,-355.691f,-975.974f,-355.373f,-910.975f,-358.817f,-1135.806f,-358.969f,-1200.805f,
            -427.888f,-975.380f,-427.911f,-910.380f,-430.743f,-1135.422f,-430.882f,-1200.422f,-500.707f,-974.923f,
            -500.079f,-909.926f,-503.839f,-1135.788f,-503.761f,-1200.788f,
        };

    }
}
