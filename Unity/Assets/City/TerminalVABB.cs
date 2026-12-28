using System;
using UnityEngine;

namespace ReCivil
{
    // Chhatrapati Shivaji Maharaj International. All coordinates are east/north metres.
    // Footprints, gate positions and stand centre lines © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalVABB : Form
    {
        public const double Lat=19.0969906, Lon=72.8739311;
        const float Spin=0f, Tau=6.28318530718f;
        const int Cream=0xdfdfd9,Alloy=0xc5c9cb,Stone=0xb9b7af,GlassBlue=0x385962;
        const int Roof=0x9b9faa,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x3b6978,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xe6b548;
        const float Degree=Tau/360f;
        readonly bool near;
        readonly float cr,sr;
        TerminalVABB(Batch target,Vector3 position,float radians,bool detail) : base(target,position,radians+Spin) {
            near=detail;
            cr=Mathf.Cos(Spin+radians);sr=Mathf.Sin(Spin+radians);
        }
        public static int Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalVABB(target,origin,radians,detail);
            form.Shells(false);
            form.Headhouse();
            form.Court();
            form.Garden();
            form.Piers();
            form.Boarding(false);
            // The two terminals lie on opposite sides of an active runway.
            // Group the domestic apron, tower and bridge wheels on one datum.
            int first=target.V.Count;
            form.Shells(true);
            form.Domestic();
            form.Tower();
            form.Boarding(true);
            return first;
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
        // Use only the enclosed storey of T2. Its survey extends over the
        // full elevated forecourt and would remove the surface road below.
        internal static RoadFloor InternationalFloor(Vector2 origin) {
            var polygon=new Vector2[Ends[0]];
            for(int i=0;i<polygon.Length;i++)polygon[i]=new Vector2(Plan[2*i],Plan[2*i+1]);
            int[] roof=new int[Partitions[5]];
            Array.Copy(Index,roof,roof.Length);
            return new RoadFloor(origin,polygon,roof);
        }
        public static bool Covers(float east,float north) {
            float c=Mathf.Cos(Spin),s=Mathf.Sin(Spin),x=east*c+north*s;
            north=north*c-east*s;east=x;
            for(int shape=0;shape<Partitions.Length;shape+=6) {
                if(Partitions[shape]>=2)continue;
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

        static readonly float[] Heights={16.82f,11.43f,31.52f,34.58f,31.54f,13.52f,27.43f,18.6f,7.11f,9.73f,1.37f,-.014f};
        void Shells(bool domestic) {
            for(int i=0;i<Partitions.Length;i+=6) {
                int k=Partitions[i],first=Partitions[i+1];float y=Heights[k];
                if((Point(first).x< -1000)!=domestic)continue;
                float lo=k==2?31.19f:k==3?31.49f:k==4?16.75f:k==7?13.49f:k==8||k==9?y-.68f:-.92f;
                for(int j=Partitions[i+4];j<Partitions[i+5];j+=3) {
                    var a=Point(Index[j]);var b=Point(Index[j+1]);var c=Point(Index[j+2]);
                    if(k==11){Tri(Y(a,y),Y(b,y),Y(c,y),0xb4b1a9,43);continue;}
                    int color=k<3?0xa7afb0:k==3?0xeee6d3:k==5?0xc6bba5:k==8||k==9?0xd2d0c1:0xb8b4a9;
                    Tri(Y(a,y),Y(b,y),Y(c,y),color,40);
                    if(k==2||k==8||k==9) {
                        if(Cross(b-a,c-a)<0)m.Tri(At(Y(a,lo)),At(Y(b,lo)),At(Y(c,lo)),0xdfd2bc,35);
                        else m.Tri(At(Y(a,lo)),At(Y(c,lo)),At(Y(b,lo)),0xdfd2bc,35);
                    }
                }
                if(k==11)continue;
                for(int ring=Partitions[i+2];ring<Partitions[i+3];ring++) {
                    int end=Ends[ring];var a=Point(end-1);
                    for(int j=first;j<end;j++) {
                        var b=Point(j);var normal=-Normal(b-a);
                        if((b-a).sqrMagnitude>.001f)Skin(k,a,b,normal,lo,y);
                        a=b;
                    }
                    first=end;
                }
            }
        }
        void Skin(int k,Vector3 a,Vector3 b,Vector3 n,float lo,float hi) {
            float span=(b-a).magnitude;var ax=(b-a)/span;
            if(k==2||k==8||k==9||k==10) {Band(a,b,n,lo,hi,k==10?Stone:0xd8d1c1,41);return;}
            if(k==3) {
                var p=Y(a,lo);var q=Y(b,lo);
                var u=Y(a+n*.94f,lo+1.11f);var v=Y(b+n*.94f,lo+1.11f);
                Wall(p,q,v,u,n,0xe8dfc9,42);
                Band(a,b,n,lo+1.11f,hi-.42f,0xf2e8d6,42,.94f);
                Wall(Y(u,hi-.42f),Y(v,hi-.42f),Y(b,hi),Y(a,hi),n,0xf1e7d6);
                if(near) {
                    Tube(p,q,.139f,0x9b907b,5);
                    Tube(Y(u,hi-.54f),Y(v,hi-.54f),.096f,0xb1ae9c,4);
                }
                return;
            }
            if(k==4||k==7) {
                Screen(a,b,n,lo,hi,k==4?0x688282:0x475f63,2.24f,2.03f);
                return;
            }
            if(k==5||k==6) {
                int count=k==5?4:8;
                float rise=(hi-lo)/count;
                for(int i=0;i<count;i++) {
                    float y=lo+i*rise,z=y+rise;
                    Band(a,b,n,y,z-(k==5?1.2f:1.01f),k==5?0x434749:0x57757a,18);
                    Band(a,b,n,z-(k==5?1.2f:1.01f),z,k==5?0xada896:0xbba888,34,.05f);
                }
                if(!near)return;
                int size=Math.Max(1,(int)Math.Round(span/(k==5?7.14f:3.7f)));
                for(int i=0;i<size;i++) {
                    var p=Between(a,b,(i+.5f)/size);var r=ax*(k==5?.34f:.65f);
                    Band(p-r,p+r,n,lo,hi,k==5?Concrete:0xc6b59d,34,.13f);
                    if(k!=5||p.z<375||span<14)continue;
                    for(int h=1;h<=3;h++) {
                        float y=lo+rise*h;
                        var u=p-ax*(span*.442f/size);var v=p+ax*(span*.442f/size);
                        int shade=(i+h)%2==0?0x49643e:0x627740;
                        Band(u,v,n,y-.77f,y+.061f,shade,38,.36f);
                        Top(Y(u+n*.19f,y+.052f),Y(u+n*.77f,y+.052f),Y(v+n*.77f,y+.052f),Y(v+n*.19f,y+.052f),0x667f48,38);
                        for(int j=0;j<6;j++) {
                            var tip=Between(u,v,(j+.42f)/6)+n*.58f;
                            var l=Y(tip-ax*.442f,y-.09f);var b1=Y(tip+ax*.412f,y-.09f);
                            var e=Y(tip+n*.14f,y-.81f-.95f*Math.Abs(Mathf.Sin(i*5+j*2.15f+h)));
                            Facet(l,b1,e,n,j%2==0?0x5f8243:0x4c653e,38);
                        }
                    }
                }
                return;
            }
            bool front=k==0&&Math.Min(a.z,b.z)>245.5f&&span>112;
            float sill=front?.38f:k==0?4.49f:3.89f;
            Band(a,b,n,lo,sill,0xb6ad99,43);
            Screen(a,b,n,sill,hi-1.26f,front?0x65807e:k==0?0x3b5961:0x45656c,3.45f,2.55f);
            Band(a,b,n,hi-1.26f,hi,k==1?0xc7cac5:0xd8d1bc,41);
            if(front)return;
            Band(a,b,n,k==0?8.82f:7.37f,k==0?9.79f:8.23f,Cream,41,.106f);
            if(!near||span<4)return;
            int bays=Math.Max(1,(int)Math.Round(span/8.52f));
            for(int i=0;i<bays;i++) {
                var p=Between(a,b,(i+.5f)/bays)+n*.226f;
                Tube(Y(p,sill-.01f),Y(p,hi-.73f),.169f,0xd5d4c9,5);
                if(i%3!=1)continue;
                var s=p-ax*1.9f;var t=p+ax*1.9f;
                Band(s,t,n,.11f,sill-.15f,0x687071,40);
                Band(s,t,n,sill-.68f,sill-.28f,0x506364,41,.082f);
                for(int h=-1;h<=1;h+=2) {
                    var q=p+ax*(2.23f*h)+n*.69f;
                    Tube(q,Y(q,1.27f),.102f,Yellow,5);
                }
            }
        }

        // Thirty columns on a 34 by 64 metre grid. The underside of the
        // porte-cochere has actual recessed coffers and flared diamond cells.
        void Headhouse() {
            for(int i=0;i<Eyes.Length;i+=2) {
                var p=P(Eyes[i],Eyes[i+1]);
                bool external=i<18;
                if(near&&external)TreeColumn(p);
                else {
                    float floor=external?13.54f:16.72f;
                    Drum(10,1.91f,2.13f,floor,23.27f,0xeee6d0,35,p.x,p.z);
                    Drum(10,2.13f,4.68f,23.26f,27.62f,0xede6d1,35,p.x,p.z);
                    Drum(10,4.68f,12.82f,27.61f,31.32f,0xede6d3,35,p.x,p.z);
                }
                if(i!=50&&i!=58)RoofEye(p,true);
                if(external) {
                    Drum(near?20:10,3.67f,3.56f,13.49f,14.36f,0xc1ae91,34,p.x,p.z);
                    Drum(near?20:10,3.72f,3.65f,14.34f,14.65f,0xe2d6c2,34,p.x,p.z);
                }
            }
            if(!near)return;
            for(int i=0;i<Oculi.Length;i+=2)RoofEye(P(Oculi[i],Oculi[i+1]),false);
            for(int i=0;i<Coffers.Length;i+=2)CeilingCell(P(Coffers[i],Coffers[i+1]),i%10==4||i%13==1);
            for(int j=0;j<8;j++) {
                int a=j*2;
                var u=V(Eyes[a]+13.71f,34.644f,Eyes[a+1]+11.53f);
                Ribbon(u,u+P(6.71f,.084f),.41f,0x928a77,41);
            }
        }
        static readonly float[] RR={1.82f,1.83f,1.89f,2.13f,2.61f,3.36f,4.45f,5.86f,7.64f,9.69f,11.83f,13.81f};
        static readonly float[] HH={14.51f,17.44f,20.27f,22.36f,24.03f,25.38f,26.79f,28.06f,29.19f,30.14f,30.81f,31.28f};
        static Vector3 Bell(Vector3 p,float a,int j){return p+Polar(RR[j],HH[j],a);}
        void TreeColumn(Vector3 p) {
            const int sides=17;
            const float step=Tau/sides;
            for(int i=0;i<sides;i++) {
                for(int j=1;j<HH.Length-1;j++) {
                    float f=step*(i+.5f*((j+1)%2));
                    var a=Bell(p,f,j-1);var b=Bell(p,f+step*.5f,j);
                    var c=Bell(p,f,j+1);var d=Bell(p,f-step*.5f,j);
                    var n=Polar(HH[j+1]-HH[j-1],RR[j-1]-RR[j+1],f).normalized;
                    var mid=(a+b+c+d)*.25f;
                    float cut=j<3?.109f:.239f;
                    var z=mid-n*(j<3?.115f:.43f);
                    var u=Between(a,z,cut)-n*cut;var v=Between(b,z,cut)-n*cut;
                    var w=Between(c,z,cut)-n*cut;var t=Between(d,z,cut)-n*cut;
                    Bevel(a,b,v,u,n);Bevel(b,c,w,v,n);Bevel(c,d,t,w,n);Bevel(d,a,u,t,n);
                    int tone=j<3?0xd8ccb5:j%2==0?0xb5a68e:0xc5b79c;
                    Facet(u,v,w,n,tone,35);Facet(u,w,t,n,tone,35);
                    if(j<3)continue;
                    Tube(a,b,.071f,0xf7efd9,3);Tube(a,d,.071f,0xf7efd9,3);
                }
                var h=Bell(p,step*i,0);
                Facet(h,Bell(p,step*(i+1),0),Bell(p,step*(i+.5f),1),h-Y(p,h.y),Cream,35);
                Facet(Bell(p,step*i,10),Bell(p,step*(i+.5f),11),Bell(p,step*(i-.5f),11),-Vector3.up,Cream,35);
            }
        }
        void Facet(Vector3 a,Vector3 b,Vector3 c,Vector3 normal,int tint,int style) {
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),normal)>=0)m.Tri(At(a),At(b),At(c),tint,style);
            else m.Tri(At(a),At(c),At(b),tint,style);
        }
        void Bevel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 n) {
            Facet(a,b,c,n,0xf6eedb,35);Facet(a,c,d,n,0xe7dcc4,35);
        }
        void CeilingCell(Vector3 p,bool lens) {
            var n=-Vector3.up;
            for(int j=0;j<4;j++) {
                var a=p+Polar(3.65f,30.83f,j*Tau/4);var b=p+Polar(3.65f,30.83f,(j+1)*Tau/4);
                var c=p+Polar(2.47f,31.14f,(j+1)*Tau/4);var d=p+Polar(2.47f,31.14f,j*Tau/4);
                Wall(a,b,c,d,n,j%2==0?0xe9dfc8:0xd3c6ab,35);
                Facet(d,c,Y(p,31.14f),n,lens?0xcfc3aa:0xd8cbb2,35);
            }
            if(!lens)return;
            for(int i=0;i<9;i++) {
                var a=p+Polar(.876f,31.08f,i*Tau/9);
                var b=p+Polar(.876f,31.08f,(i+1)*Tau/9);
                Facet(a,b,Y(p,31.08f),n,0xffefc0,5);
            }
        }
        void RoofEye(Vector3 p,bool big) {
            int sides=big?(near?16:8):8;
            float radius=big?11.27f:3.43f;
            for(int j=0;j<sides;j++) {
                float t=Tau*j/sides,u=Tau*(j+1)/sides;
                var a=p+Polar(radius,34.73f,t);var b=p+Polar(radius,34.73f,u);
                var c=p+Polar(radius*.53f,big?35.79f:35.18f,u);
                var d=p+Polar(radius*.53f,big?35.79f:35.18f,t);
                Top(a,b,c,d,big?(j%2==0?0xa8b7b6:0xb8c6c4):0xbdc7bf,18);
                Tri(c,d,Y(p,big?36:35.32f),big?0x859fa2:0xa4b5ad,18);
                Rim(a,b,Flat(a-p),.19f,0xd2c7af);
                if(!near||!big)continue;
                Tube(a,d,.115f,0xe2dbcc,3);
                Tube(d,c,.13f,0xd3d1c3,3);
                Tube(a,b,.164f,0xe4dac4);
            }
        }

        static Vector3 Road(float x,float y,float z){return V(x,y,z+(x-65.2f)*.0122f);}
        static readonly Vector3 CourtWest=Road(-106.49f,13.56f,293.14f),CourtEast=Road(234.56f,13.56f,293.14f);
        const float CourtWidth=86.31f,LinkWidth=20.88f;
        static Vector3 LinkStart(int s)=>s<0?P(-105.9f,288.41f):P(234.12f,292.8f);
        static Vector3 LinkEnd(int s)=>s<0?P(-152.5f,323.9f):P(264.63f,324);
        static Vector3[] ApproachPlan(int s) {
            if(s<0)return new[]{P(-106,269),P(-124.2f,276),P(-139.4f,285.3f),P(-149,298.7f),P(-152.5f,323.9f),
                P(-161,369.6f),P(-159.9f,438.3f),P(-164.1f,533),P(-169.1f,634.6f),P(-191.4f,666.3f),P(-216,674.5f),P(-339.5f,675.6f)};
            return new[]{P(232.2f,272.9f),P(243.01f,284.6f),P(252.7f,298),P(262.8f,320.4f),P(272.3f,368.1f),
                P(271.9f,433.1f),P(267,623.6f),P(252.5f,660.2f),P(240.5f,670.6f),P(197.1f,684.2f),P(-37.7f,685.3f)};
        }
        static Vector3 ApproachHalf(Vector3[] road,int j) {
            var n=Normal(road[Math.Max(j,1)]-road[Math.Max(j-1,0)]);
            var o=Normal(road[Math.Min(j+1,road.Length-1)]-road[Math.Min(j,road.Length-2)]);
            return (n+o)*(7.13f/(1+Vector3.Dot(n,o)));
        }
        // Use precisely the rendered upper deck, both taxi links and the
        // mitred approach strips. The lower arrivals road remains available.
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            Vector3 WorldPoint(Vector3 p)=>Rotate(p,Spin);
            deck.Span(WorldPoint(CourtWest),WorldPoint(CourtEast),CourtWidth);
            for(int s=-1;s<=1;s+=2) {
                deck.Span(WorldPoint(Y(LinkStart(s),13.55f)),WorldPoint(Y(LinkEnd(s),12.92f)),LinkWidth);
                var road=ApproachPlan(s);
                var normals=ApproachProfile(road);
                for(int j=1;j<road.Length;j++) {
                    var a=road[j-1];var b=road[j];var u=normals[j-1];var v=normals[j];
                    deck.Quad(WorldPoint(a-u),WorldPoint(b-v),WorldPoint(b+v),WorldPoint(a+u));
                }
            }
            return deck.Graded(origin);
        }
        void Court() {
            Deck(CourtWest,CourtEast,CourtWidth,1.42f,0xa39b89,43);
            foreach(float z in new[]{269.2f,283.44f,296.47f,317.52f}) {
                float width=z>313?17.42f:z<285?9.57f:7.13f;
                var p=Road(-106.49f,13.61f,z);var q=Road(234.56f,13.61f,z);
                Ribbon(p,q,width,0x726e65,43);
                if(!near)continue;
                for(int s=-1;s<2;s+=2) {
                    var offset=V(0,.061f,s*(width*.5f-.28f));
                    Ribbon(p+offset,q+offset,.156f,0xe5dace,42);
                }
                for(int j=0;j<41;j++)Ribbon(Up(Between(p,q,j/41f),.046f),Up(Between(p,q,(j+.38f)/41),.046f),.135f,Cream);
            }
            for(int j=0;j<=10;j++) {
                float x=-104.64f+j*33.71f;
                foreach(float z in new[]{257.6f,289,333.55f}) {
                    var foot=Road(x,-.72f,z);
                    Tube(foot,Y(foot,12.22f),.71f,Concrete,8);
                    for(int s=-1;s<=1;s+=2)Tube(Y(foot,9.79f),Y(foot,12.25f)+P(2.21f*s,0),.47f,Concrete,5);
                }
            }
            for(int j=-4;j<=4;j++) {
                float x=65.2f+j*34;
                var p=Road(x,13.65f,253.62f);
                Box(15.54f,4.71f,13.46f,18.84f,0x3b5557,18,p.x,p.z,.0122f);
                Box(17.73f,6.91f,18.79f,19.26f,0xe8dfcb,41,p.x,p.z+1.37f,.0122f);
                if(!near)continue;
                for(int k=-4;k<=4;k++) {
                    var f=Road(x+k*1.79f,13.56f,256.15f);
                    Tube(f,Up(f,5.25f),.083f,Silver);
                    var h=Road(x+k*1.87f,13.53f,263.12f);
                    Tube(h,Up(h,1.05f),.089f,0x70706b,5);
                }
                Box(8,1.9f,18.16f,18.71f,0x213a3d,42,x,p.z+3.28f);
                for(int k=0;k<5;k++) {
                    var u=Road(x-4.6f+k*2.38f,13.69f,276.62f);var v=u+P(1.56f,0);
                    Ribbon(u,v,.39f,0xf3eee2);
                }
                var t=Road(x+6.54f,13.55f,305.17f);Tube(t,Up(t,4.51f),.132f,Silver,5);
                Box(3.8f,.48f,17.09f,18.08f,0x1b3d49,42,t.x-1.27f,t.z);
                for(int k=0;k<3;k++) {
                    var f=t+P(-2.64f,.31f);
                    Band(f,f+P(k==0?1.97f:1.47f,0),P(0,1),17.41f+k*.182f,17.49f+k*.182f,0xf0e9d0,5);
                }
                for(int k=0;k<4;k++) {
                    var f=Road(x-13.8f+k*3.1f,13.57f,308.51f);
                    Tube(f,Up(f,1.12f),.062f,Alloy);
                    Tube(Up(f,1.12f),Up(f,1.12f)+P(3.1f,0),.066f,Alloy);
                }
            }
            // The public entrance and exit join the mapped elevated road.
            Approach(ApproachPlan(-1));
            Approach(ApproachPlan(1));
            for(int s=-1;s<=1;s+=2) {
                var u=LinkStart(s);var v=LinkEnd(s);
                Deck(Y(u,13.55f),Y(v,12.92f),LinkWidth,1.23f,0x8f8b80);
                var p=Between(u,v,.54f);Tube(Y(p,-.53f),Y(p,12.24f),.814f,Concrete,7);
            }
        }
        static Vector3[] ApproachProfile(Vector3[] road) {
            float station=0,total=0;
            for(int j=1;j<road.Length;j++)total+=(road[j]-road[j-1]).magnitude;
            var normals=new Vector3[road.Length];
            for(int j=0;j<road.Length;j++) {
                if(j>0)station+=(Flat(road[j]-road[j-1])).magnitude;
                normals[j]=ApproachHalf(road,j);
                road[j]=Y(road[j],13.57f-13.49f*S(station/total,.18f,1));
            }
            return normals;
        }
        void Approach(Vector3[] road) {
            var normals=ApproachProfile(road);
            for(int j=1;j<road.Length;j++) {
                var p=road[j-1];var q=road[j];var a=normals[j-1];var b=normals[j];
                Top(p-a,q-b,q+b,p+a,0x74736b,43);
                Wall(Up(p-a,-1.32f),Up(q-b,-1.32f),Up(q+b,-1.32f),Up(p+a,-1.32f),-Vector3.up,0x928f82,43);
                for(int s=-1;s<2;s+=2) {
                    var v=p+a*s;var w=q+b*s;
                    Rim(Up(v,.41f),Up(w,.41f),a*s,1.77f,0xc5beaa);
                    Tube(Up(v,.43f),Up(w,.43f),.254f,0xb1ada0,4);
                    if(near)Ribbon(Up(p+a*(s*.88f),.048f),Up(q+b*(s*.88f),.048f),.164f,Cream);
                }
                int count=Math.Max(1,(int)Math.Round((p-q).magnitude/32));
                for(int k=0;k<count;k++) {
                    var t=Between(p,q,(k+.5f)/count);
                    if(t.y<1.89f)continue;
                    Tube(Y(t,-.51f),Up(t,-1.22f),1.04f,Stone,6);
                }
            }
        }

        // The upper drop-off has a planted fountain edge. A second, deeper
        // garden sits on top of the parking building beyond the arrival road.
        void Garden() {
            for(int k=-3;k<=3;k++) {
                var u=Road(65.2f+k*34,13.58f,331.62f);
                Planter(u,31.74f,6.92f);
                if(!near)continue;
                for(int s=-1;s<=1;s+=2) {
                    var p=u+P(8.75f*s,0);DatePalm(p.x,p.z,14.16f,6.41f+.48f*Mathf.Sin(k*7.3f+s));
                    for(int j=-2;j<=2;j++) {
                        var e=u+P(s*(11.2f+.54f*j),1.34f*j);
                        Flowers(e,k+3+j);
                    }
                }
                Fountain(u);
            }
            Deck(PierLevel(-76,335),PierLevel(181,338),23.34f,1.23f,0xc7bfa9,34);
            for(int j=0;j<9;j++) {
                float x=-64.9f+29.53f*j,z=342.08f+x*.0137f;
                var u=V(x,13.59f,z);Planter(u,18.2f,4.19f);
                if(near)for(int s=-1;s<=1;s+=2)DatePalm(x+s*5.28f,z,14.21f,7.1f+.74f*Mathf.Sin(j*5.1f+s));
            }
            for(int s=-1;s<2;s+=2) {
                var q=P(54.7f+112*s,381.5f+s*1.48f);
                for(int j=-2;j<=2;j++) {
                    var t=q+P(j*29.31f,0);
                    Planter(Y(t,13.49f),27.83f,24.35f);
                    if(!near)continue;
                    for(int k=-1;k<=1;k++)for(int f=-1;f<=1;f++) {
                        float h=5.53f+.92f*Mathf.Sin(j*2.17f+k+9.06f*f);
                        var b=t+P(k*8.31f+.52f*Mathf.Sin(j),f*7.44f);
                        if((k+f+j)%2==0)DatePalm(b.x,b.z,14.13f,h);
                        else Fern(b,14.1f,3.15f);
                    }
                }
            }
            var c=V(54.1f,13.54f,380.9f);
            Box(24.33f,29.96f,13.51f,13.87f,0x847960,34,c.x,c.z);
            Box(22.1f,27.59f,13.83f,13.98f,0x477e7d,18,c.x,c.z);
            for(int i=0;i<6;i++) {
                var p=c+P(i*3.53f-8.83f,0);
                Ribbon(Y(p-P(0,13.21f),14.06f),Y(p+P(0,13.21f),14.06f),.088f,Cream);
            }
            Box(43.22f,18.97f,13.5f,18.54f,0x876f53,34,144.55f,359.46f);
            Box(43.68f,19.43f,18.48f,18.92f,0xbcb29e,40,144.55f,359.46f);
            for(int i=0;i<2;i++) {
                var a=P(i==0?-37.62f:145.1f,369.65f);
                for(int j=0;j<10;j++) {
                    var p=a+P(j*3.97f-19.57f,0);
                    Band(p,p+P(3.8f,0),P(0,1),14.01f,18.32f,(j+i)%3==0?0x617547:0x4c673f,38);
                    if(!near)continue;
                    Tube(Y(p,13.54f),Y(p,18.48f),.141f,Alloy);
                    for(int w=0;w<4;w++) {
                        var u=p+P(.64f+.92f*w,.27f);var v=Y(u,16.72f+1.32f*Mathf.Sin(j+2*w));
                        Tube(v,v+V(.34f,-1.17f,.53f),.125f,(w+j)%2==0?0x66894f:0x7a924d);
                    }
                }
            }
            if(near) {
                foreach(float z in new[]{396.8f,413.41f})Ribbon(V(-108,13.61f,z-1.28f),V(205,13.61f,z+2.54f),.257f,Cream);
                for(int i=0;i<31;i++) {
                    var p=V(-103.42f+9.76f*i,13.61f,404.51f+.131f*i);
                    Ribbon(p,p+P(4.21f,.056f),.17f,0xf3eed8);
                }
            }
        }
        static Vector3 PierLevel(float x,float z){return V(x,13.54f,z);}
        void Planter(Vector3 c,float w,float d) {
            Box(w,d,c.y-.02f,c.y+.45f,0xb0a385,34,c.x,c.z,.0122f);
            Box(w-.41f,d-.43f,c.y+.44f,c.y+.62f,0x587542,38,c.x,c.z,.0122f);
        }
        void Fountain(Vector3 p) {
            Drum(12,3.06f,2.89f,14.15f,14.74f,0x4c4c42,34,p.x,p.z);
            Drum(12,2.76f,2.7f,14.73f,14.79f,0x558787,18,p.x,p.z);
            for(int i=0;i<11;i++) {
                var d=Polar(1,0,i*Tau/11);
                var v=Y(p,14.77f)+d*.57f;
                float lift=1.37f+.41f*(i%3)+Mathf.Cos(13.23f*i)*.14f;
                for(int j=0;j<6;j++) {
                    float a=j/6f,b=(j+1)/6f;
                    var l=v+d*(a*1.52f)+Vector3.up*(4*lift*a*(1-a));
                    var q=v+d*(b*1.52f)+Vector3.up*(4*lift*b*(1-b));
                    Tube(l,q,.076f+.03f*Math.Abs(.5f-a),j%2==0?0xb7d8d4:0xc6e6df,3);
                }
            }
            for(int j=0;j<5;j++) {
                var d=Polar(1,0,j*Tau/5);
                Tube(Y(p+d*.16f,14.78f),Y(p+d*.37f,17.54f+.33f*Mathf.Cos(j*2.4f)),.093f,0xc7e5d9,4);
            }
        }
        void Flowers(Vector3 c,int seed) {
            for(int j=0;j<6;j++) {
                var n=Polar(1,0,(j+.17f*seed)*Tau/6);
                var root=Y(c,14.18f);var tip=root+n*.67f+Vector3.up*(.38f+.139f*(j%2));
                var mid=Between(root,tip,.64f);var d=Normal(n)*.163f;
                Top(root,mid-d,tip,mid+d,j%2==0?0x749650:0x496738,38);
                if(j%2==0)Tri(Up(mid,.17f)+d,Up(mid,.17f)-d,Up(tip,.216f),seed%2==0?0xebbf68:0xc65945,35);
            }
        }
        void Fern(Vector3 basePoint,float lo,float size) {
            var p=Y(basePoint,lo);var c=Up(p,size*.54f);
            Tube(p,c,.18f,0x7b6349,5);
            for(int j=0;j<14;j++) {
                var n=Polar(1,0,(j+.013f*p.x)*Tau/14);var o=Normal(n);
                var v=Up(c+n*size*.53f,size*.4f);var t=c+n*size*.91f+Vector3.up*(size*.13f*(j%3));
                var d=o*(.182f*size);
                Tri(c,v-d,v,0x40633c,38);Tri(c,v+d,v,0x547440,38);
                Tri(v-d,t,v,0x577b45,38);Tri(v+d,t,v,0x769247,38);
            }
        }

        // Bowed centre link, the two diagonal south piers and the elevated
        // east return all have a lower, continuous sill around the apron.
        void Piers() {
            float[] stations={-103.2f,-96.2f,-83.8f,-60.2f,-42.7f,-12.5f,21.5f,47.4f,75.5f,92.3f};
            float[] left={43,3,-26,-39,-21,-16,-15,-17,-26,-34};
            float[] right={90,130,171,167,158,150,148,151,157,166};
            int width=near?16:8;
            for(int i=0;i<stations.Length-1;i++) {
                float z=stations[i],q=stations[i+1];
                for(int j=0;j<width;j++) {
                    float a=j/(float)width,b=(j+1)/(float)width;
                    var l=CentreRoof(left[i],right[i],z,a);var r=CentreRoof(left[i],right[i],z,b);
                    var u=CentreRoof(left[i+1],right[i+1],q,a);var v=CentreRoof(left[i+1],right[i+1],q,b);
                    Top(l,r,v,u,i==1||i==6?0xd8d1bd:0xe3dccb,40);
                    if(j==0||j==width-1) {
                        int s=j==0?-1:1;
                        var f=j==0?l:r;var h=j==0?u:v;
                        Windbreak(f,h,P(s,0),16.74f);
                        Rim(f+P(.26f*s,0),h+P(.26f*s,0),P(s,0),1.45f,0xe8e0cc);
                    }
                    if(i==0)Windbreak(l,r,P(0,-1),16.77f);
                    if(near) {
                        Ribbon(Up(l,.119f),Up(r,.119f),i%3==1?1.6f:.32f,i%3==1?0x8ba19e:0xcdbda5,41);
                        Ribbon(Up(l,.097f),Up(u,.097f),.144f,0xaca792);
                    }
                }
            }
            ShellRun(P(.3f,-122.1f),P(-192,-247.4f),25.3f,18.3f,24.8f,21.64f,20);
            ShellRun(P(-181.52f,-242.61f),P(-282.87f,-330.81f),17.48f,17.17f,21.7f,21.1f,12);
            ShellRun(P(128.8f,-110.1f),P(287.3f,-210.7f),21.6f,13.48f,24.86f,21.1f,19);
            ShellRun(P(155.2f,75.41f),P(302.19f,340.21f),13.23f,9.23f,22.1f,20.87f,26);
            ShellRun(P(-47,109),P(-116.91f,244.03f),13.27f,12.7f,22.47f,21.19f,14);
            ForkRoof();
            for(int j=0;j<5;j++) {
                float z=-336.38f+16.02f*j;
                var a=V(-201.42f,19.53f,z);var b=a+P(-67.23f+10.3f*j,0);
                Deck(a,b,15.8f,2.78f,j%2==0?0xddd6c2:0xd5cfba,40);
                if(near) {
                    Ribbon(Up(a,.14f),Up(b,.14f),1.41f,0xa4b6b2,18);
                    Equipment(-214.6f,z+4.41f,19.52f);
                }
            }
        }
        void Markings(bool domestic) {
            if(!near)return;
            for(int i=0;i<Stops.Length;i+=4) {
                if((Stops[i]< -1000)!=domestic)continue;
                var a=V(Stops[i],.042f,Stops[i+1]);var b=V(Stops[i+2],.042f,Stops[i+3]);
                var n=Normal(b-a);var d=(b-a).normalized;
                Ribbon(a,b,.241f,0xe2b850);
                for(int j=1;j<4;j++) {
                    var p=a+d*(j*2.19f);
                    Ribbon(p-n*2.41f,p+n*2.41f,.23f,0xe2b850);
                }
                for(int s=-1;s<=1;s+=2) {
                    var off=n*(s*14.31f);
                    Ribbon(a+d*8.7f+off,b+off,.198f,0xa75f4f);
                }
            }
        }
        static Vector3 CentreRoof(float a,float b,float z,float u) {
            return V(a+(b-a)*u,21.74f+3.26f*(1-Sq(2*u-1))+6.6f*S(z,18,98),z);
        }
        static Vector3 Saddle(float t,float u) {
            float x=64.04f+111.83f*t;
            float z=-104.45f-37.83f*t*t+u*(18.56f+4.43f*(1-t*t));
            return V(x,25.74f-1.09f*t*t-1.81f*u*u+.22f*u,z);
        }
        void ForkRoof() {
            int n=near?28:14;
            for(int j=0;j<n;j++) {
                float a=j*2f/n-1,b=(j+1)*2f/n-1;
                for(int i=0;i<6;i++) {
                    float f=i/3f-1,g=(i+1)/3f-1;
                    var u=Saddle(a,f);var v=Saddle(b,f);var w=Saddle(b,g);var x=Saddle(a,g);
                    Top(u,v,w,x,i==1?0xd2c9b5:0xe6ddc7,40);
                    if(near)Ribbon(Up(u,.064f),Up(x,.064f),.15f,0xc2b597);
                    if(i==0||i==5) {
                        var p=i==0?u:x;var q=i==0?v:w;
                        var n1=Normal(q-p)*(i==0?-1:1);
                        Windbreak(p,q,n1,16.73f);
                        Rim(p+n1*.18f,q+n1*.18f,n1,1.13f,0xede1c9);
                    }
                    if(j==0||j==n-1)Windbreak(j==0?u:v,j==0?x:w,P(j==0?-1:1,0),16.76f);
                }
            }
        }
        void ShellRun(Vector3 u,Vector3 v,float w1,float w2,float h1,float h2,int bays) {
            var n=Normal(v-u);var axis=(v-u).normalized;
            int width=near?8:4;
            for(int i=0;i<bays;i++) {
                float a=i/(float)bays,b=(i+1)/(float)bays;
                var p=Between(u,v,a);var q=Between(u,v,b);
                for(int j=0;j<width;j++) {
                    float f=2f*j/width-1,g=2f*(j+1)/width-1;
                    var l=Y(p+n*(f*(w1+(w2-w1)*a)),h1+(h2-h1)*a-1.83f*f*f);
                    var r=Y(p+n*(g*(w1+(w2-w1)*a)),h1+(h2-h1)*a-1.83f*g*g);
                    var t=Y(q+n*(f*(w1+(w2-w1)*b)),h1+(h2-h1)*b-1.83f*f*f);
                    var z=Y(q+n*(g*(w1+(w2-w1)*b)),h1+(h2-h1)*b-1.83f*g*g);
                    Top(l,r,z,t,0xe8deca,40);
                    if(j==0||j==width-1) {
                        var outwards=j==0?-n:n;
                        var p1=j==0?l:r;var p2=j==0?t:z;
                        Rim(p1,p2,outwards,.82f,0xcabda4);
                        Windbreak(Up(p1-outwards*.21f,-.81f),Up(p2-outwards*.21f,-.81f),outwards,16.71f);
                    }
                    if(i==0||i==bays-1)Windbreak(i==0?l:t,i==0?r:z,i==0?-axis:axis,16.74f);
                    if(!near)continue;
                    Ribbon(Up(l,.113f),Up(r,.113f),.172f,0xb9b098,42);
                    if(j==3||j==5)Ribbon(Up(l,.14f),Up(t,.14f),.67f,0x8ca09c,18);
                }
            }
        }

        static readonly Vector3 Tangent=P(.51446f,.857514f);
        static Vector3 T1(float along,float cross) {return P(-1892.7f,-517)+Tangent*along-Normal(Tangent)*cross;}
        void Domestic() {
            Barrel(P(-2212.7f,-533.38f),P(-1906.9f,-528.81f),22.43f,12.78f,2.13f,26,false);
            Barrel(P(-2379,-552.37f),P(-2260,-550.75f),14.57f,11.93f,1.56f,11,false);
            // T1B is set almost sixty degrees to the passenger gallery.
            Barrel(T1(1.1f,24.2f),T1(226,24.2f),25.65f,15.84f,7.14f,19,true);
            Barrel(T1(2.7f,59.6f),T1(223.1f,59.6f),11.7f,14.03f,2.04f,18,false);
            Barrel(T1(1.7f,91.9f),T1(206,91.9f),22.41f,12.71f,1.94f,19,false);
            for(int i=0;i<7;i++) {
                var a=T1(6.5f+i*14.24f,77.1f);var b=a+Tangent*11.84f;
                var w=Normal(Tangent)*6.21f;
                for(int j=0;j<3;j++) {
                    var u=Y(a-w*(1.57f*j+.16f),14.96f);var v=Y(b-w*(1.57f*j+.16f),14.96f);
                    Top(u,v,Up(v-w,.42f),Up(u-w,.42f),0x425d70,18);
                    if(!near)continue;
                    for(int s=0;s<2;s++) {
                        var h=Between(u,v,s==0?.15f:.85f)-w*.61f;
                        Tube(Y(h,12.7f),Up(h,.27f),.127f,Graphite,4);
                    }
                    for(int h=0;h<=4;h++) {
                        var t=Between(u,v,h/4f);
                        Tube(t,Up(t-w,.42f),.077f,Alloy,3);
                    }
                }
            }
            // The west hall has a finer set of parallel, diffused lights.
            for(int j=0;j<5;j++) {
                float x=-2214.2f+j*18.45f;
                Barrel(P(x,-530.6f),P(x,-460.16f),9.08f,13.13f,2.46f,7,false);
            }
            Arcade(P(-2222.6f,-454.17f),P(-2131.3f,-452.61f),10.27f,7.16f,8);
            Arcade(T1(3.28f,-3.41f),T1(226.6f,-3.41f),9.43f,7.81f,18);
            var roadside=T1(7.01f,-15.62f);var roadEnd=T1(224.11f,-15.62f);
            Ribbon(Y(roadside,.014f),Y(roadEnd,.014f),13.22f,0x817d72,43);
            if(near) {
                for(int i=0;i<23;i++) {
                    var p=Between(roadside,roadEnd,i/23f);
                    Ribbon(Y(p,.061f),Y(p+Tangent*4.28f,.061f),.15f,0xdcdace);
                    if(i<7||i>21)continue;
                    var g=p+Normal(Tangent)*9.38f;
                    var u=Y(g,.07f);
                    Deck(Up(u,.31f),Up(u+Tangent*7.53f,.31f),3.28f,.67f,0x5d7847,38);
                    Fern(g+Tangent*1.71f,.33f,1.42f);
                    if(i%2==1)DatePalm(g.x+Tangent.x*5.8f,g.z+Tangent.z*5.8f,.36f,6.71f+.81f*Mathf.Sin(i*2.61f));
                }
            }
            // The enclosed passage turns into the covered landside walk.
            Passage(P(-1925.58f,-511.6f),P(-1907.83f,-482.33f),6.39f,6.69f,11.92f);
            for(int i=0;i<9;i++) {
                var a=P(-1965.95f,-407.92f)+(P(99.51f,-55.18f))*((i+.16f)/9);
                if(i==8) {
                    // A clear span carries this walk across the domestic drive.
                    var offset=Normal(Tangent)*7.87f;
                    Tube(Y(a-offset,6.29f),Y(a+offset,6.29f),.289f,Cream,4);
                    for(int s=-1;s<2;s+=2) {
                        var foot=a+offset*s;
                        Tube(Y(foot,-.52f),Y(foot,6.62f),.269f,Stone,6);
                        if(near)Tube(Y(foot,4.94f),Y(foot-offset*(s*.37f),6.28f),.18f,Cream,5);
                    }
                    continue;
                }
                Tube(Y(a,-.52f),Y(a,6.62f),.236f,Stone,6);
                if(near) {
                    for(int s=-1;s<2;s+=2)Tube(Y(a,4.09f),Y(a+Tangent*(2.13f*s),6.72f),.177f,Cream);
                }
            }
            for(int i=0;i<8;i++) {
                var a=Between(P(-1973.9f,-461.6f),P(-1898.7f,-505.22f),(i+.39f)/8);
                Tube(Y(a,-.53f),Y(a,9.15f),.249f,Stone,6);
            }
            // A higher stone-faced block overlooks the long gate gallery.
            for(int j=0;j<3;j++) {
                float x=-2108.4f+51.15f*j;
                Box(8.81f,38.52f,27.35f,28.78f,0xc9b791,34,x,-479.33f);
                Box(6.43f,18.22f,28.76f,30.34f,0x978e7d,41,x,-479.33f);
                if(near)Equipment(x,-480.5f,30.33f);
            }
            if(!near)return;
            // The two covered approach walks have white transverse frames.
            for(int j=0;j<10;j++) {
                var a=Between(P(-1964.9f,-398.9f),P(-1861.7f,-458.1f),j/10f);
                var b=a-Tangent*(j<5?23.14f:8.23f);
                Tube(Y(a,7.15f),Y(b,7.15f),.139f,Alloy);
                Tube(Y(a,6.34f),Y(b,6.34f),.121f,Silver);
                if(j>4)continue;
                var c=Between(a,b,.76f);
                Tube(Y(c,-.16f),Y(c,6.48f),.227f,Stone);
            }
            for(int j=0;j<7;j++) {
                var p=T1(22.91f+j*24.71f,-1.24f);var q=p+Tangent*7.17f;var n=Normal(Tangent);
                Deck(Y(p,5.34f),Y(q,5.34f),4.71f,.46f,0xddd1bd);
                Screen(p+n*1.36f,q+n*1.36f,n,.06f,4.94f,0x435d61,1.52f,2.63f);
                Band(p+n*1.51f,q+n*1.51f,n,4.59f,5.09f,0x3b4345);
                Tube(Y(p+n*1.48f,0),Y(p+n*1.48f,5.01f),.136f,Silver);
                for(int m=0;m<5;m++) {
                    var e=p+n*1.54f+Tangent*(1.53f*m);
                    Tube(e,Y(e,4.52f),.079f,Alloy);
                    var f=e+n*2.57f;
                    Tube(f,Y(f,1.09f),.114f,Graphite,5);
                }
            }
            for(int i=0;i<8;i++) {
                float x=-2219.74f+11.83f*i;
                Box(6.47f,1.41f,.03f,4.97f,0x3f585c,18,x,-457.31f);
                var v=V(x,.06f,-456.44f);Tube(v,Up(v,4.93f),.107f,Silver);
            }
            for(int i=0;i<11;i++) {
                float x=-2202.14f+i*28.19f;
                var p=V(x,-.41f,-558.3f+.014f*(x+2202));
                Tube(p,Up(p,18.47f),.184f,0x77786e,6);
                Tube(Up(p,18.29f)-P(1.45f,0),Up(p,18.29f)+P(1.45f,0),.161f,Stone);
                for(int s=-1;s<2;s+=2)Box(1.14f,.79f,17.49f,18.07f,0xede2c9,5,p.x+s,p.z);
            }
        }
        void Arcade(Vector3 a,Vector3 b,float span,float y,int count) {
            var n=Normal(b-a);var ax=(b-a).normalized;
            for(int i=0;i<count;i++) {
                var p=Between(a,b,i/(float)count);var q=Between(a,b,(i+1)/(float)count);
                var c=Y(Between(p,q,.5f),y-.95f);
                var u=Y(p-n*(span*.5f),y);var v=Y(q-n*(span*.5f),y);
                var t=Y(q+n*(span*.5f),y+.67f);var w=Y(p+n*(span*.5f),y+.67f);
                Tri(c,u,v,0xe3decd);Tri(c,v,t,0xf1e9d9);Tri(c,t,w,0xd5ccbb);Tri(c,w,u,0xeee9de);
                var back=Up(c,-.124f);
                Facet(back,Up(u,-.12f),Up(v,-.12f),-Vector3.up,0xe2dac6,42);
                Facet(back,Up(v,-.12f),Up(t,-.12f),-Vector3.up,0xd4c9b1,42);
                Facet(back,Up(t,-.12f),Up(w,-.12f),-Vector3.up,0xddd2bc,42);
                Facet(back,Up(w,-.12f),Up(u,-.12f),-Vector3.up,0xdcd2bc,42);
                Tube(Y(c,-.52f),c,.246f,Alloy,6);
                Rim(w,t,n,.31f,0xaaa591);
                if(!near)continue;
                var hub=Up(c,-1.76f);
                foreach(var ve in new[]{u,v,t,w})Tube(hub,ve,.116f,Alloy);
                var e=Y(c+n*(span*.5f-.21f),-.14f);
                for(int s=-1;s<=1;s+=2) {
                    var f=e+ax*(s*1.2f);
                    Tube(f,Up(f,1.28f),.091f,Graphite,5);
                }
            }
        }
        void Barrel(Vector3 a,Vector3 b,float w,float spring,float rise,int rows,bool clerestory) {
            int steps=near?12:6;
            var n=Normal(b-a);var d=(b-a).normalized;
            for(int i=0;i<rows;i++) {
                var p=Between(a,b,i/(float)rows);var q=Between(a,b,(i+1)/(float)rows);
                for(int j=0;j<steps;j++) {
                    float t=Tau*.25f*(j*2f/steps-1),u=t+Tau*.5f/steps;
                    var v=n*(w*Mathf.Sin(t))+Vector3.up*(spring+rise*Mathf.Cos(t));
                    var r=n*(w*Mathf.Sin(u))+Vector3.up*(spring+rise*Mathf.Cos(u));
                    bool glass=clerestory&&Math.Abs(j+.5f-steps*.5f)<1;
                    Top(p+v,q+v,q+r,p+r,glass?0x728d92:clerestory?0xd8d7ce:0xb8bcb8,glass?18:40);
                    if(i==0)Windbreak(p+v,p+r,-d,11.36f);
                    if(i==rows-1)Windbreak(q+v,q+r,d,11.36f);
                    if(near&&clerestory) {
                        Tube(p+v,p+r,.186f,Cream,4);
                        var inner=Up(p+v,-.89f);
                        Tube(inner,Up(p+r,-.89f),.124f,0xb2b5ab,4);
                        Tube(inner,p+r,.084f,Cream,3);
                    }
                }
                for(int s=-1;s<=1;s+=2) {
                    var u=p+n*(s*w);var v=q+n*(s*w);
                    Band(u,v,n*s,11.38f,spring,0x456066,18);
                    Band(u,v,n*s,spring-.49f,spring+.13f,Cream,41,.14f);
                    if(near)Tube(Y(u,11.36f),Y(u,spring),.16f,Alloy,4);
                }
            }
        }

        // The Santa Cruz control tower has three splayed legs around the
        // lift core. The upper watch room flares above a recessed gallery.
        static readonly Vector3 Hub=P(-1976.03f,-305.34f);
        void Tower() {
            int n=near?24:12;
            Drum(n,13.42f,12.94f,1.26f,2.76f,0xb2ab9c,34,Hub.x,Hub.z,.86f);
            Drum(n,12.72f,11.71f,2.74f,10.91f,0x40767f,18,Hub.x,Hub.z,.86f);
            Drum(n,11.83f,11.26f,10.9f,11.56f,0xa0ada7,41,Hub.x,Hub.z,.86f);
            Drum(n,3.27f,3.55f,11.47f,56.16f,0xcbbfa9,34,Hub.x,Hub.z);
            Drum(n,3.54f,4.01f,56.07f,59.54f,Cream,35,Hub.x,Hub.z);
            float[] rings={10.83f,23.73f,37.13f,43.61f,46.37f,48.72f,51.34f,55.76f,59.61f};
            float[] gaps={9.43f,8.29f,6.37f,5.44f,5.02f,4.63f,4.08f,3.56f,3.57f};
            float[] widths={1.31f,1.29f,1.27f,1.31f,1.52f,1.75f,2.35f,2.66f,2.38f};
            for(int i=0;i<3;i++) {
                var radial=Polar(1,0,Tau*i/3+.63f);var tangent=Normal(radial);
                for(int j=0;j<rings.Length-1;j++) {
                    for(int k=0;k<8;k++) {
                        float a=k*Tau/8,b=a+Tau/8;
                        var u=Hub+radial*gaps[j]+Vector3.up*rings[j];
                        var v=Hub+radial*gaps[j+1]+Vector3.up*rings[j+1];
                        var p=u+radial*(1.04f*Mathf.Cos(a))+tangent*(widths[j]*Mathf.Sin(a));
                        var q=u+radial*(1.04f*Mathf.Cos(b))+tangent*(widths[j]*Mathf.Sin(b));
                        var r=v+radial*(1.04f*Mathf.Cos(b))+tangent*(widths[j+1]*Mathf.Sin(b));
                        var s=v+radial*(1.04f*Mathf.Cos(a))+tangent*(widths[j+1]*Mathf.Sin(a));
                        Wall(p,q,r,s,p-u,0xf1ebde,35);
                    }
                }
            }
            float[] h={59.47f,59.92f,62.36f,62.69f,65.12f,65.41f,68.23f,68.62f,70.26f,70.77f,74.9f,75.26f,80.62f,81.27f};
            float[] r0={4.96f,6.54f,6.61f,6.85f,6.9f,7.04f,7.13f,7.26f,6.39f,7.64f,8.63f,8.71f,9.98f,9.96f};
            for(int j=0;j<h.Length-1;j++) {
                bool glass=(j==1||j==3||j==5||j==9||j==11);
                Drum(n,r0[j],r0[j+1],h[j],h[j+1],glass?0x234b57:0x444d4c,glass?18:41,Hub.x,Hub.z,.84f);
            }
            for(int k=0;k<n;k++) {
                float a=Tau*k/n;
                var p=Polar(1,0,a);p.z*=.84f;
                if(near) {
                    Tube(Y(Hub+p*6.54f,59.93f),Y(Hub+p*7.26f,68.63f),.098f,0x758180,4);
                    Tube(Y(Hub+p*7.64f,70.74f),Y(Hub+p*10.05f,80.67f),.128f,0x576664,4);
                    p.z*=.86f/.84f;
                    Tube(Y(Hub+p*12.74f,2.76f),Y(Hub+p*11.73f,10.92f),.137f,0xb4c4bf,4);
                }
                if(k%4==0) {
                    var t=Hub+p*6.5f;
                    Tube(Y(t,81.22f),Y(t,k==0?83.8f:83.42f),.119f,Alloy);
                }
            }
            Drum(10,2.28f,2.21f,81.25f,81.94f,Alloy,41,Hub.x,Hub.z);
        }

        void Boarding(bool domestic) {
            Markings(domestic);
            for(int i=0;i<Forks.Length;i+=6) {
                if((Forks[i]< -1000)!=domestic)continue;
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
                if((Gates[k]< -1000)!=domestic)continue;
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
            -309.400f,-320.100f,-312.700f,-324.200f,-313.900f,-328.500f,-313.600f,-333.000f,-311.300f,-340.700f,
            -307.500f,-344.000f,-302.700f,-345.500f,-203.300f,-343.200f,-199.300f,-342.300f,-191.900f,-338.900f,
            -188.200f,-336.200f,-185.900f,-333.300f,-181.500f,-325.400f,-179.700f,-318.700f,-180.800f,-285.400f,
            -180.300f,-278.800f,-178.800f,-272.200f,-176.000f,-265.800f,-168.800f,-254.200f,-130.000f,-218.600f,
            -51.900f,-150.000f,-34.500f,-136.000f,-23.600f,-128.700f,-7.800f,-120.200f,8.300f,-113.100f,
            24.600f,-108.100f,41.000f,-104.400f,58.600f,-102.500f,73.200f,-102.200f,89.400f,-103.300f,
            104.600f,-105.700f,120.400f,-109.300f,133.700f,-113.800f,145.400f,-118.800f,161.400f,-127.800f,
            174.700f,-136.100f,251.800f,-202.000f,275.500f,-223.700f,282.000f,-223.600f,281.900f,-222.000f,
            285.300f,-217.700f,295.700f,-206.200f,298.200f,-204.700f,296.500f,-200.000f,295.000f,-198.600f,
            297.500f,-195.200f,273.100f,-175.400f,219.300f,-128.700f,195.400f,-106.500f,186.900f,-96.900f,
            177.600f,-83.000f,163.900f,-60.200f,156.200f,-42.700f,147.900f,-9.000f,144.800f,19.300f,
            145.000f,32.300f,146.200f,47.000f,152.600f,73.400f,160.500f,93.800f,180.700f,130.400f,
            214.200f,181.700f,298.300f,318.900f,306.000f,329.900f,313.900f,343.500f,292.200f,343.300f,
            238.055f,258.380f,238.030f,253.750f,235.035f,253.650f,232.900f,250.300f,233.560f,253.605f,
            210.000f,252.830f,-106.320f,249.600f,-106.385f,252.475f,-128.900f,236.600f,-80.000f,165.800f,
            -52.900f,129.300f,-41.500f,112.400f,-30.400f,92.700f,-20.600f,66.000f,-15.100f,41.300f,
            -13.600f,29.100f,-12.900f,5.600f,-13.800f,-12.500f,-15.200f,-22.800f,-19.200f,-43.000f,
            -25.700f,-57.700f,-31.900f,-76.500f,-38.400f,-88.300f,-45.600f,-100.100f,-56.900f,-110.200f,
            -86.600f,-133.400f,-103.400f,-147.600f,-164.200f,-204.200f,-188.700f,-226.200f,-194.100f,-229.900f,
            -200.100f,-232.000f,-205.500f,-232.500f,-209.700f,-233.800f,-216.000f,-236.900f,-222.800f,-242.100f,
            -279.100f,-293.400f,-2378.335f,-539.320f,-2378.735f,-565.820f,-2315.635f,-565.220f,-2260.135f,-563.520f,
            -2259.235f,-554.520f,-2110.635f,-552.220f,-2071.235f,-552.420f,-1949.335f,-549.820f,-1906.935f,-549.520f,
            -1891.235f,-551.720f,-1785.635f,-615.420f,-1713.035f,-492.220f,-1721.335f,-488.020f,-1717.935f,-481.820f,
            -1714.635f,-483.820f,-1693.435f,-447.420f,-1696.135f,-445.420f,-1674.435f,-410.220f,-1690.835f,-399.620f,
            -1673.335f,-363.720f,-1704.135f,-347.620f,-1723.435f,-335.620f,-1720.735f,-332.020f,-1738.435f,-321.620f,
            -1740.735f,-325.020f,-1760.235f,-315.120f,-1764.335f,-320.120f,-1772.935f,-317.320f,-1861.635f,-458.120f,
            -1864.735f,-466.420f,-1877.435f,-487.620f,-1892.735f,-517.020f,-1907.835f,-508.020f,-2128.535f,-510.420f,
            -2129.635f,-456.820f,-2215.335f,-458.520f,-2215.335f,-461.520f,-2224.635f,-461.720f,-2224.135f,-484.820f,
            -2219.435f,-484.720f,-2219.235f,-495.920f,-2228.635f,-496.120f,-2228.035f,-525.020f,-2212.735f,-524.620f,
            -2212.335f,-543.620f,-2261.035f,-544.620f,-2261.935f,-538.120f,-106.600f,265.600f,-105.500f,253.100f,
            -106.385f,252.475f,-106.320f,249.600f,210.000f,252.830f,233.560f,253.605f,235.200f,261.800f,
            235.500f,272.900f,233.900f,287.900f,231.900f,294.500f,225.800f,308.000f,216.200f,321.300f,
            210.100f,327.300f,202.600f,333.300f,190.700f,339.500f,178.800f,343.900f,167.700f,345.400f,
            150.000f,345.500f,-28.700f,343.400f,-40.800f,342.700f,-48.900f,341.200f,-57.100f,338.400f,
            -66.400f,334.500f,-76.300f,328.100f,-87.100f,318.600f,-95.500f,307.200f,-100.100f,299.200f,
            -103.800f,289.200f,-106.000f,279.300f,238.030f,253.750f,238.055f,258.380f,235.035f,253.650f,
            -106.000f,279.300f,-106.600f,265.600f,-105.500f,253.100f,-106.800f,252.185f,-106.400f,240.000f,
            -42.800f,126.000f,2.000f,92.210f,132.400f,92.210f,169.100f,129.000f,230.500f,245.000f,
            231.190f,253.525f,233.560f,253.605f,235.200f,261.800f,235.500f,272.900f,233.900f,287.900f,
            231.900f,294.500f,225.800f,308.000f,216.200f,321.300f,210.100f,327.300f,202.600f,333.300f,
            190.700f,339.500f,178.800f,343.900f,167.700f,345.400f,150.000f,345.500f,-28.700f,343.400f,
            -40.800f,342.700f,-48.900f,341.200f,-57.100f,338.400f,-66.400f,334.500f,-76.300f,328.100f,
            -87.100f,318.600f,-95.500f,307.200f,-100.100f,299.200f,-103.800f,289.200f,235.035f,253.650f,
            238.030f,253.750f,238.055f,258.380f,230.500f,245.000f,231.190f,253.525f,210.000f,252.830f,
            -106.320f,249.600f,-106.385f,252.475f,-106.800f,252.185f,-106.400f,240.000f,-42.800f,126.000f,
            2.000f,92.210f,132.400f,92.210f,169.100f,129.000f,-150.845f,364.485f,-76.170f,365.520f,
            -76.160f,345.570f,181.540f,347.820f,180.865f,369.090f,254.715f,370.125f,254.715f,401.125f,
            211.305f,418.885f,-115.900f,416.060f,-151.130f,395.485f,-2116.925f,-465.285f,-2116.870f,-496.840f,
            -2053.270f,-496.730f,-2053.250f,-507.305f,-2035.395f,-507.270f,-2035.420f,-498.810f,-2002.025f,-498.745f,
            -2002.045f,-489.325f,-1988.205f,-489.300f,-1988.240f,-466.285f,-2003.140f,-466.305f,-2003.160f,-450.175f,
            -2120.730f,-450.350f,-2120.705f,-465.285f,-59.210f,366.845f,-58.925f,348.175f,-16.905f,348.785f,
            -17.630f,367.910f,-1861.685f,-458.080f,-1964.890f,-398.880f,-1977.040f,-419.850f,-1915.600f,-455.430f,
            -1907.560f,-441.555f,-1864.700f,-466.385f,-1864.700f,-466.385f,-1876.795f,-459.380f,-1899.555f,-499.445f,
            -1929.300f,-481.850f,-1923.775f,-472.500f,-1985.215f,-436.160f,-1990.605f,-445.280f,-1971.995f,-456.280f,
            -1978.055f,-466.530f,-1892.695f,-517.025f,-1877.405f,-487.645f,-1966.560f,-299.380f,-1987.420f,-294.020f,
            -1988.690f,-294.120f,-1989.865f,-294.620f,-1990.825f,-295.455f,-1991.475f,-296.545f,-1991.740f,-297.790f,
            -1991.610f,-299.060f,-1991.085f,-300.225f,-1976.430f,-316.850f,-1973.295f,-317.540f,-1970.105f,-317.205f,
            -1967.170f,-315.895f,-1964.795f,-313.735f,-1963.220f,-310.945f,-1962.600f,-307.800f,-1962.990f,-304.610f,
            -1964.355f,-301.705f,-1462.565f,-347.285f,-1461.630f,-339.580f,-1459.910f,-334.650f,-1463.765f,-331.195f,
            -1673.960f,-692.545f,-1673.600f,-694.645f,-1670.545f,-695.645f,-1647.710f,-695.490f,-1622.830f,-696.570f,
            -1593.765f,-698.140f,-1541.890f,-696.725f,-1529.900f,-671.575f,-1511.290f,-671.420f,-1510.870f,-667.380f,
            -1499.720f,-649.915f,-1489.875f,-634.955f,-1390.735f,-467.010f,-1387.775f,-463.485f,-1382.845f,-461.505f,
            -1377.485f,-461.795f,-1373.535f,-464.185f,-1365.940f,-471.090f,-1347.510f,-441.710f,-1412.195f,-404.085f,
            -1415.450f,-409.075f,-1423.280f,-404.185f,-1428.605f,-400.125f,-1430.560f,-393.810f,-1429.760f,-387.105f,
            -1426.610f,-380.965f,-1422.735f,-375.015f,-1418.300f,-370.555f,-1411.805f,-366.720f,-1403.400f,-363.220f,
            -1396.445f,-361.385f,-1389.340f,-360.285f,-1384.600f,-360.305f,-1378.130f,-343.870f,-1386.270f,-341.890f,
            -1393.805f,-341.400f,-1399.270f,-340.955f,-1404.630f,-340.935f,-1406.815f,-345.440f,-1427.040f,-334.250f,
            -1436.360f,-350.755f,-1441.680f,-358.860f,-1445.555f,-362.775f,-1450.325f,-365.520f,-1456.650f,-364.110f,
            -1461.905f,-361.395f,-1462.965f,-354.610f,-1900.795f,-565.815f,-2424.650f,-568.920f,-2432.350f,-571.910f,
            -2434.840f,-578.450f,-2435.390f,-696.870f,-2424.815f,-697.325f,-1858.420f,-686.720f,-1858.375f,-715.295f,
            -1777.290f,-713.825f,-1773.695f,-714.095f,-1771.730f,-709.560f,-1760.205f,-716.305f,-1657.155f,-541.120f,
            -1644.295f,-519.115f,-1517.625f,-303.930f,-1521.095f,-300.960f,-1508.810f,-279.510f,-1539.830f,-263.365f,
            -1557.785f,-253.215f,-1771.950f,-622.560f,-1777.445f,-630.085f,-1787.165f,-636.705f,-1798.155f,-640.795f,
            -1812.680f,-643.610f,-1859.090f,-645.430f,-1859.365f,-624.640f,-1859.805f,-610.505f,-1864.660f,-591.845f,
            -1877.940f,-577.135f,-397.185f,-280.760f,-404.205f,-298.665f,-405.405f,-302.965f,-408.400f,-318.750f,
            -408.690f,-334.820f,-408.390f,-339.320f,-404.625f,-360.190f,-402.325f,-367.890f,-395.620f,-384.465f,
            -385.925f,-399.485f,-373.590f,-412.430f,-369.790f,-415.730f,-353.795f,-426.960f,-335.835f,-434.675f,
            -331.035f,-436.175f,-300.500f,-440.475f,-201.100f,-438.175f,-182.445f,-435.885f,-178.445f,-434.985f,
            -159.635f,-428.625f,-152.235f,-425.225f,-135.900f,-415.640f,-132.200f,-412.940f,-113.770f,-395.230f,
            -111.470f,-392.330f,-102.905f,-379.525f,-98.505f,-371.625f,-89.755f,-350.050f,-87.955f,-343.350f,
            -84.750f,-315.565f,-85.060f,-306.295f,-66.530f,-289.295f,9.250f,-222.730f,21.815f,-212.620f,
            25.450f,-210.185f,33.935f,-205.625f,41.510f,-202.280f,49.020f,-199.980f,56.605f,-198.270f,
            64.685f,-197.395f,70.955f,-197.265f,78.755f,-197.795f,86.620f,-199.040f,94.555f,-200.845f,
            99.760f,-202.605f,103.325f,-204.130f,112.940f,-209.540f,118.375f,-212.930f,188.840f,-273.160f,
            211.345f,-293.765f,230.865f,-307.560f,253.205f,-316.045f,276.960f,-318.690f,283.460f,-318.590f,
            305.180f,-315.730f,325.670f,-307.970f,343.835f,-295.720f,358.710f,-279.640f,360.955f,-275.675f,
            361.485f,-275.090f,364.330f,-272.900f,378.115f,-256.065f,387.710f,-236.530f,392.605f,-215.325f,
            392.545f,-193.565f,389.860f,-172.955f,382.880f,-153.545f,371.875f,-136.095f,357.360f,-121.430f,
            334.185f,-102.625f,282.780f,-58.005f,263.450f,-40.050f,262.285f,-38.735f,257.840f,-32.090f,
            248.430f,-16.430f,246.475f,-11.980f,241.650f,7.605f,239.880f,23.760f,239.940f,27.700f,
            240.280f,31.850f,243.450f,44.935f,246.775f,53.510f,262.170f,81.410f,295.195f,132.050f,
            377.785f,266.790f,383.825f,275.420f,388.145f,282.185f,396.045f,295.785f,404.875f,316.135f,
            408.635f,337.375f,298.000f,344.000f,134.000f,177.000f,18.000f,165.000f,-219.425f,209.730f,
            -217.075f,201.235f,-207.070f,182.610f,-158.170f,111.810f,-130.455f,74.395f,-122.390f,62.440f,
            -116.935f,52.755f,-111.955f,39.190f,-108.830f,25.140f,-108.425f,21.875f,-107.970f,6.545f,
            -108.480f,-3.730f,-108.950f,-7.160f,-110.345f,-14.215f,-112.585f,-19.280f,-115.920f,-27.945f,
            -119.420f,-38.490f,-145.080f,-58.535f,-147.925f,-60.845f,-164.725f,-75.045f,-168.130f,-78.065f,
            -228.305f,-134.085f,-238.685f,-143.405f,-251.645f,-148.560f,-257.945f,-151.660f,-273.710f,-161.435f,
            -280.510f,-166.635f,-286.785f,-171.880f,-342.500f,-222.645f,-372.205f,-248.825f,-383.405f,-260.535f,
            -386.705f,-264.635f,
        };
        static readonly int[] Partitions={
            0,0,0,1,0,297,1,101,1,2,297,432,
            2,148,2,3,432,513,2,177,3,4,513,516,
            3,180,4,5,516,612,3,214,5,6,612,615,
            4,217,6,7,615,642,5,228,7,8,642,666,
            6,238,8,9,666,702,7,252,9,10,702,708,
            8,256,10,11,708,720,9,262,11,12,720,747,
            10,273,12,13,747,795,11,291,13,14,795,942,
            11,342,14,15,942,1023,11,371,15,16,1023,1392,
        };
        static readonly int[] Ends={
            101,148,177,180,214,217,228,238,252,256,262,273,291,342,371,
            496,
        };
        static readonly int[] Index={
            17,97,95,95,97,96,20,89,21,81,53,82,71,74,73,73,72,71,
            70,69,68,68,67,66,61,64,62,64,63,62,70,60,59,46,45,44,
            41,43,42,39,38,37,8,12,11,9,11,10,12,7,13,3,0,6,
            3,5,4,0,3,2,2,1,0,16,97,17,89,20,90,70,74,71,
            60,70,68,64,61,65,40,44,41,43,41,44,40,39,37,8,11,9,
            12,8,7,5,3,6,6,0,100,94,17,95,88,21,89,74,70,75,
            65,61,66,36,44,40,36,40,37,13,7,14,6,100,7,17,94,18,
            59,75,70,60,66,61,46,36,47,44,36,46,7,100,14,93,18,94,
            75,59,76,60,68,66,35,47,36,99,14,100,18,92,19,58,76,59,
            28,82,53,47,35,48,14,99,15,76,58,77,34,48,35,15,99,16,
            57,77,58,48,34,49,98,16,99,77,57,78,33,49,34,97,16,98,
            56,78,57,49,33,50,92,18,93,78,56,79,32,50,33,91,19,92,
            55,79,56,50,32,51,19,91,20,79,55,80,31,51,32,90,20,91,
            54,80,55,51,31,52,21,88,22,80,54,81,30,52,31,22,88,23,
            53,81,54,29,52,30,87,23,88,27,82,28,52,29,53,86,23,87,
            24,85,25,28,53,29,23,86,24,85,24,86,82,27,83,26,83,27,
            83,26,84,25,84,26,84,25,85,103,147,146,141,143,142,140,139,138,
            137,136,135,109,133,132,129,113,130,127,129,128,127,126,125,122,124,123,
            121,120,119,119,118,117,114,116,115,113,112,111,105,145,106,105,104,103,
            103,102,101,143,141,144,140,138,137,140,135,134,119,127,122,124,122,125,
            122,121,119,116,114,117,131,111,110,147,103,101,134,141,140,135,140,137,
            127,119,129,125,122,127,129,119,117,131,110,132,103,146,105,141,134,144,
            114,129,117,113,129,114,132,110,109,145,105,146,145,144,134,130,113,131,
            133,109,108,134,106,145,107,133,108,111,131,113,106,134,107,133,107,134,
            148,176,175,175,174,173,173,172,171,171,170,169,169,168,167,164,152,165,
            162,164,163,152,161,160,152,160,159,156,152,157,152,156,155,152,154,153,
            166,151,149,151,150,149,173,148,175,148,173,171,166,169,167,165,152,166,
            152,159,158,157,152,158,154,152,155,169,148,171,169,166,148,161,152,162,
            151,166,152,148,166,149,164,162,152,177,179,178,211,213,212,209,211,210,
            207,209,208,205,207,206,207,205,204,200,190,202,202,201,200,200,199,198,
            190,197,196,190,195,194,190,193,192,192,191,190,203,188,204,188,187,186,
            204,184,182,184,183,182,213,181,180,181,213,211,181,209,207,189,203,190,
            190,198,197,190,196,195,193,190,194,185,188,186,181,204,182,209,181,211,
            181,207,204,198,190,200,184,204,185,185,204,188,202,190,203,188,203,189,
            214,216,215,225,227,226,227,225,224,220,222,221,219,218,217,220,224,223,
            222,220,223,227,219,217,224,219,227,224,220,219,228,237,236,233,235,234,
            235,233,232,232,231,230,229,228,236,229,235,232,232,230,229,235,229,236,
            238,251,250,240,249,248,245,247,246,245,244,243,243,242,241,240,239,238,
            240,250,249,247,245,248,243,241,240,250,240,238,248,245,243,243,240,248,
            253,255,254,255,253,252,256,261,260,260,259,258,257,256,260,260,258,257,
            265,270,269,269,268,267,269,266,265,272,263,262,266,269,267,263,272,264,
            270,265,271,264,272,271,271,265,264,273,290,289,286,288,287,288,286,285,
            282,284,283,273,281,274,281,280,279,279,278,277,274,276,275,284,273,288,
            288,273,289,288,285,284,276,281,279,276,279,277,284,282,273,281,273,282,
            281,276,274,335,334,333,333,332,331,327,329,328,329,327,326,309,314,313,
            313,312,311,302,306,305,304,303,302,302,301,300,295,297,296,341,294,291,
            294,293,292,324,333,325,325,330,326,329,326,330,310,313,311,302,305,304,
            302,300,299,297,295,298,294,292,291,323,333,324,330,325,331,309,313,310,
            306,302,299,306,299,298,294,341,295,333,323,335,331,325,333,314,309,315,
            295,306,298,340,295,341,322,335,323,308,315,309,317,306,340,306,295,340,
            335,322,336,307,315,308,317,340,339,321,336,322,315,307,316,306,317,307,
            336,321,337,316,307,317,320,337,321,318,317,339,337,320,338,338,318,339,
            319,338,320,318,338,319,368,370,369,342,368,367,357,360,359,359,358,357,
            357,356,355,362,353,352,352,351,350,350,349,348,345,347,346,343,345,344,
            366,342,367,368,342,370,355,360,357,361,355,354,365,350,348,345,343,347,
            342,347,343,355,361,360,353,361,354,348,342,366,353,362,361,342,348,347,
            363,362,352,365,348,366,364,363,352,350,365,352,365,364,352,375,494,376,
            386,493,492,488,401,489,401,488,487,401,487,486,403,483,482,480,403,481,
            475,410,476,463,466,464,466,465,464,459,461,460,461,459,458,461,456,455,
            462,454,453,437,439,438,439,437,436,430,435,434,430,433,432,432,431,430,
            429,428,427,429,426,425,422,420,423,420,422,421,439,419,440,398,400,399,
            400,398,397,392,395,393,395,394,393,396,392,391,388,390,389,390,388,387,
            378,386,385,382,384,383,378,382,381,378,380,379,386,378,377,495,375,373,
            375,374,373,495,372,371,386,494,493,489,401,490,403,480,404,476,410,477,
            466,463,467,457,461,458,456,461,457,435,430,439,439,436,435,433,430,434,
            426,429,427,423,429,424,441,418,442,400,397,401,395,392,396,397,387,401,
            492,387,386,382,378,384,380,378,381,494,375,495,372,495,373,485,401,486,
            481,403,482,467,463,468,454,461,455,429,439,430,423,420,429,424,429,425,
            390,396,391,387,397,390,378,385,384,376,494,377,483,403,484,468,463,469,
            461,454,462,440,419,441,419,429,420,396,390,397,494,386,377,470,469,463,
            452,462,453,418,441,419,419,439,429,387,492,401,401,492,491,471,470,463,
            451,462,452,442,418,443,490,401,491,402,484,403,472,471,463,450,462,451,
            417,443,418,401,485,402,473,472,463,449,462,450,416,443,417,484,402,485,
            474,473,463,462,449,463,443,416,444,404,480,405,448,474,463,463,449,448,
            415,444,416,406,405,480,447,474,448,474,447,475,444,415,445,407,406,480,
            411,447,412,414,445,415,408,407,480,445,414,446,413,446,414,479,408,480,
            412,446,413,478,408,479,446,412,447,477,408,478,447,411,475,408,477,409,
            410,475,411,409,477,410,
        };
        // Building-only clearance rectangles. Bearing is clockwise from north.
        public static readonly float[] ExtraMasks={
            53.000f,391.000f,414.000f,58.000f,0.000f,
            53.000f,357.500f,259.000f,25.000f,0.000f,
            -2055.000f,-479.000f,134.000f,60.000f,0.000f,
            -1976.000f,-305.300f,36.000f,37.000f,0.000f,
            -1919.000f,-442.000f,121.000f,34.000f,30.000f,
            -1927.000f,-473.000f,121.000f,45.000f,30.000f,
        };
        static readonly float[] Gates={
            -79.973f,165.814f,-133.673f,130.614f,4, // w1534195965
            -133.673f,130.614f,-157.573f,113.114f,2, // w1534195965
            -133.673f,130.614f,-115.604f,108.660f,2, // w1534195966
            -12.872f,5.626f,-76.072f,20.326f,4, // w1534195967
            -76.072f,20.326f,-97.872f,-11.574f,2, // w1534195967
            -76.072f,20.326f,-78.654f,-7.318f,2, // w1534195968
            -86.614f,-133.367f,-117.814f,-88.367f,4, // w1534195969
            -117.814f,-88.367f,-145.314f,-61.767f,2, // w1534195969
            -117.814f,-88.367f,-158.879f,-106.578f,2, // w1534195970
            -147.337f,-188.175f,-178.837f,-143.775f,4, // w1534195971
            -178.837f,-143.775f,-196.437f,-128.575f,2, // w1534195971
            -178.837f,-143.775f,-195.976f,-166.392f,2, // w1534195972
            -194.106f,-229.851f,-234.706f,-190.551f,4, // w1534195973
            -234.706f,-190.551f,-253.606f,-179.051f,2, // w1534195973
            -234.706f,-190.551f,-249.386f,-213.405f,2, // w1534195974
            -260.398f,-276.509f,-294.998f,-240.809f,4, // w1534195975
            -294.998f,-240.809f,-298.998f,-236.709f,4, // w1534195975
            -298.998f,-236.709f,-323.198f,-255.609f,2, // w1534195975
            -294.998f,-240.809f,-306.558f,-264.188f,2, // w1534195976
            -293.886f,-306.431f,-346.086f,-280.131f,4, // w1534195977
            -346.086f,-280.131f,-364.686f,-292.131f,2, // w1534195977
            -346.086f,-280.131f,-352.675f,-305.164f,2, // w1534195978
            -309.374f,-320.064f,-376.274f,-331.164f,4, // w1534195979
            -376.274f,-331.164f,-401.474f,-335.564f,2, // w1534195979
            -376.274f,-331.164f,-394.433f,-346.372f,2, // w1534195980
            -311.300f,-340.700f,-315.069f,-344.960f,0, // w1534195981
            -315.069f,-344.960f,-361.969f,-353.660f,4, // w1534195981
            -361.969f,-353.660f,-373.069f,-355.760f,4, // w1534195981
            -373.069f,-355.760f,-370.869f,-390.260f,2, // w1534195981
            -361.969f,-353.660f,-352.975f,-374.856f,2, // w1534195982
            -286.373f,-344.782f,-285.073f,-348.682f,0, // w1534195983
            -285.073f,-348.682f,-327.773f,-382.082f,4, // w1534195983
            -327.773f,-382.082f,-335.473f,-388.082f,4, // w1534195983
            -335.473f,-388.082f,-315.873f,-399.182f,2, // w1534195983
            -327.773f,-382.082f,-309.941f,-390.833f,2, // w1534195984
            -249.954f,-344.104f,-282.954f,-392.604f,4, // w1534195985
            -282.954f,-392.604f,-287.454f,-399.204f,4, // w1534195985
            -287.454f,-399.204f,-257.154f,-406.804f,2, // w1534195985
            -225.187f,-343.559f,-223.787f,-398.259f,4, // w1534195987
            -223.787f,-398.259f,-223.487f,-410.559f,4, // w1534195987
            -223.487f,-410.559f,-199.687f,-403.259f,2, // w1534195987
            -223.787f,-398.259f,-203.416f,-389.527f,2, // w1534195988
            -191.857f,-338.911f,-163.657f,-397.311f,4, // w1534195989
            -163.657f,-397.311f,-136.457f,-380.611f,2, // w1534195989
            -163.657f,-397.311f,-155.375f,-370.935f,2, // w1534195990
            -129.968f,-218.609f,-96.368f,-241.009f,4, // w1534195991
            -96.368f,-241.009f,-76.068f,-263.709f,2, // w1534195991
            -96.368f,-241.009f,-74.323f,-226.549f,2, // w1534195992
            -63.014f,-159.965f,-9.214f,-188.265f,4, // w1534195993
            2.673f,-184.632f,13.686f,-181.265f,2, // w1534195993
            0.024f,-179.949f,10.686f,-170.351f,2, // w1534195994
            145.382f,-118.834f,123.582f,-167.034f,4, // w1534195995
            123.582f,-167.034f,109.782f,-193.634f,2, // w1534195995
            123.582f,-167.034f,144.448f,-182.270f,2, // w1534195996
            123.582f,-167.034f,123.448f,-194.570f,2, // w1534195997
            195.335f,-153.938f,189.835f,-209.138f,4, // w1534195998
            183.323f,-219.726f,171.135f,-239.538f,2, // w1534195998
            187.532f,-221.353f,183.187f,-244.391f,2, // w1534195999
            189.835f,-209.138f,212.087f,-230.691f,2, // w1534196000
            247.737f,-198.661f,245.937f,-267.561f,4, // w1534196001
            245.937f,-267.561f,259.137f,-301.861f,2, // w1534196001
            278.744f,-223.635f,281.244f,-266.435f,4, // w1534196002
            281.244f,-266.435f,281.444f,-270.735f,4, // w1534196002
            281.444f,-270.735f,301.944f,-272.135f,2, // w1534196002
            281.244f,-266.435f,300.106f,-256.849f,2, // w1534196003
            288.611f,-214.039f,314.311f,-237.239f,4, // w1534196004
            314.311f,-237.239f,320.311f,-220.339f,2, // w1534196004
            314.311f,-237.239f,313.912f,-245.423f,4, // w1534196005
            313.912f,-245.423f,343.012f,-234.823f,2, // w1534196005
            297.353f,-202.364f,338.953f,-193.564f,4, // w1534196006
            338.953f,-193.564f,369.653f,-183.064f,2, // w1534196006
            338.953f,-193.564f,338.611f,-199.935f,4, // w1534196007
            338.611f,-199.935f,366.211f,-199.235f,2, // w1534196007
            273.102f,-175.443f,329.702f,-168.343f,4, // w1534196008
            329.702f,-168.343f,360.602f,-146.743f,2, // w1534196008
            329.702f,-168.343f,318.927f,-136.438f,2, // w1534196009
            219.293f,-128.675f,274.793f,-118.175f,4, // w1534196010
            274.793f,-118.175f,298.693f,-105.175f,2, // w1534196010
            274.793f,-118.175f,255.072f,-91.678f,2, // w1534196011
            145.708f,8.095f,198.508f,-17.905f,4, // w1534196012
            198.508f,-17.905f,234.408f,-19.605f,2, // w1534196012
            198.508f,-17.905f,198.540f,14.509f,2, // w1534196013
            180.730f,130.409f,225.330f,77.809f,4, // w1534196014
            225.330f,77.809f,244.630f,103.809f,2, // w1534196014
            225.330f,77.809f,229.937f,104.546f,2, // w1534196015
            220.364f,192.256f,266.964f,156.856f,4, // w1534196016
            266.964f,156.856f,275.864f,180.356f,2, // w1534196016
            263.225f,261.108f,309.725f,225.708f,4, // w1534196017
            309.725f,225.708f,321.925f,246.308f,2, // w1534196017
            306.022f,329.927f,351.622f,294.927f,4, // w1534196018
            351.622f,294.927f,380.322f,325.627f,2, // w1534196018
            -282.954f,-392.604f,-257.719f,-391.762f,2, // w1534195986
            -179.821f,-315.044f,-146.875f,-303.162f,4, // w1531176142
            -146.875f,-303.162f,-147.946f,-328.437f,2, // w1531176142
            -2208.782f,-553.962f,-2208.282f,-577.962f,4, // w1534261095
            -2208.282f,-577.962f,-2204.982f,-600.762f,2, // w1534261095
            -2154.069f,-553.262f,-2153.969f,-577.062f,4, // w1534261096
            -2153.969f,-577.062f,-2143.669f,-599.362f,2, // w1534261096
            -2107.415f,-552.383f,-2108.515f,-577.183f,4, // w1534261097
            -2108.515f,-577.183f,-2093.815f,-589.983f,2, // w1534261097
            -2073.896f,-552.395f,-2072.896f,-576.395f,4, // w1534261098
            -2072.896f,-576.395f,-2054.596f,-590.195f,2, // w1534261098
            -2028.913f,-551.650f,-2028.913f,-575.750f,4, // w1534261099
            -2028.913f,-575.750f,-2005.413f,-592.550f,2, // w1534261099
            -1983.889f,-550.682f,-1984.889f,-576.582f,4, // w1534261100
            -1984.889f,-576.582f,-1969.789f,-587.782f,2, // w1534261100
            -1946.797f,-549.904f,-1946.297f,-574.504f,4, // w1534261101
            -1946.297f,-574.504f,-1929.197f,-588.104f,2, // w1534261101
            -1909.264f,-549.470f,-1909.064f,-573.970f,4, // w1534261102
            -1909.064f,-573.970f,-1897.464f,-593.370f,2, // w1534261102
        };
        static readonly float[] Forks={
            -9.214f,-188.265f,2.673f,-184.632f,0.024f,-179.949f,189.835f,-209.138f,183.323f,-219.726f,
            187.532f,-221.353f,
        };
        static readonly float[] Stops={
            -129.842f,-321.277f,-95.112f,-325.608f,-212.593f,-184.952f,-230.106f,-142.416f,-2243.058f,-588.699f,
            -2283.796f,-629.983f,-2294.102f,-592.899f,-2346.868f,-616.979f,-2082.565f,-585.245f,-2097.364f,-641.325f,
            360.432f,-180.291f,384.973f,-171.703f,341.064f,-230.855f,370.385f,-249.967f,310.101f,-277.152f,
            323.245f,-299.585f,-307.487f,-404.357f,-316.173f,-428.863f,-324.119f,-264.028f,-344.437f,-235.530f,
            224.765f,-240.462f,202.612f,-280.776f,260.420f,-97.990f,288.472f,-77.060f,-2189.111f,-587.382f,
            -2159.690f,-637.366f,-2133.678f,-586.884f,-2103.603f,-636.477f,-2040.854f,-586.198f,-2059.800f,-641.016f,
            -1998.974f,-586.875f,-2021.288f,-640.411f,-1959.968f,-585.101f,-1980.296f,-639.423f,-1919.198f,-586.750f,
            -1934.133f,-642.795f,-1886.381f,-586.791f,-1862.336f,-626.006f,-97.164f,104.536f,-112.830f,48.692f,
            278.496f,176.035f,312.208f,166.628f,318.653f,251.754f,353.165f,245.930f,378.104f,325.487f,
            404.055f,323.888f,198.573f,19.238f,232.821f,26.458f,246.935f,113.840f,272.157f,107.527f,
            -358.584f,-313.114f,-404.132f,-306.682f,-197.172f,-141.900f,-216.225f,-124.208f,-162.082f,-121.433f,
            -169.632f,-87.257f,-66.128f,-214.968f,-69.406f,-272.875f,10.875f,-161.621f,68.861f,-162.920f,
            315.605f,-128.472f,333.050f,-109.194f,
        };
        static readonly float[] Eyes={
            -70.800f,303.041f,-36.800f,303.456f,-2.800f,303.870f,31.200f,304.285f,65.200f,304.700f,
            99.200f,305.115f,133.200f,305.530f,167.200f,305.944f,201.200f,306.359f,-70.800f,239.041f,
            -36.800f,239.456f,-2.800f,239.870f,31.200f,240.285f,65.200f,240.700f,99.200f,241.115f,
            133.200f,241.530f,167.200f,241.944f,201.200f,242.359f,-36.800f,175.456f,-2.800f,175.870f,
            31.200f,176.285f,65.200f,176.700f,99.200f,177.115f,133.200f,177.530f,167.200f,177.944f,
            -2.800f,111.870f,31.200f,112.285f,65.200f,112.700f,99.200f,113.115f,133.200f,113.530f,
        };
        static readonly float[] Oculi={
            38.525f,96.285f,59.865f,96.545f,81.205f,96.805f,102.545f,97.066f,123.885f,97.326f,
            22.520f,101.409f,43.860f,101.670f,86.540f,102.190f,107.880f,102.451f,17.185f,106.664f,
            81.205f,107.445f,17.185f,117.304f,81.205f,118.085f,-20.160f,122.169f,22.520f,122.689f,
            43.860f,122.950f,86.540f,123.470f,107.880f,123.731f,150.560f,124.251f,-25.495f,127.424f,
            -4.155f,127.684f,17.185f,127.944f,38.525f,128.205f,59.865f,128.465f,81.205f,128.725f,
            102.545f,128.986f,123.885f,129.246f,145.225f,129.506f,-41.500f,132.548f,-20.160f,132.809f,
            1.180f,133.069f,22.520f,133.329f,43.860f,133.590f,65.200f,133.850f,86.540f,134.110f,
            107.880f,134.371f,129.220f,134.631f,150.560f,134.891f,-25.495f,138.064f,-4.155f,138.324f,
            17.185f,138.584f,38.525f,138.845f,59.865f,139.105f,81.205f,139.365f,102.545f,139.626f,
            123.885f,139.886f,145.225f,140.146f,166.565f,140.407f,-41.500f,143.188f,-20.160f,143.449f,
            1.180f,143.709f,22.520f,143.969f,43.860f,144.230f,65.200f,144.490f,86.540f,144.750f,
            107.880f,145.011f,129.220f,145.271f,150.560f,145.531f,171.900f,145.792f,-46.835f,148.443f,
            -25.495f,148.704f,-4.155f,148.964f,17.185f,149.224f,38.525f,149.485f,59.865f,149.745f,
            81.205f,150.005f,102.545f,150.266f,123.885f,150.526f,145.225f,150.786f,166.565f,151.047f,
            -41.500f,153.828f,-20.160f,154.089f,1.180f,154.349f,22.520f,154.609f,43.860f,154.870f,
            65.200f,155.130f,86.540f,155.390f,107.880f,155.651f,129.220f,155.911f,150.560f,156.171f,
            171.900f,156.432f,-46.835f,159.083f,-25.495f,159.344f,-4.155f,159.604f,17.185f,159.864f,
            38.525f,160.125f,59.865f,160.385f,81.205f,160.645f,102.545f,160.906f,123.885f,161.166f,
            145.225f,161.426f,166.565f,161.687f,-20.160f,164.729f,22.520f,165.249f,43.860f,165.510f,
            86.540f,166.030f,107.880f,166.291f,150.560f,166.811f,17.185f,170.504f,81.205f,171.285f,
            -62.840f,174.848f,-20.160f,175.369f,150.560f,177.451f,-68.175f,180.103f,17.185f,181.144f,
            81.205f,181.925f,187.905f,183.227f,-62.840f,185.488f,-20.160f,186.009f,22.520f,186.529f,
            43.860f,186.790f,86.540f,187.310f,107.880f,187.571f,150.560f,188.091f,193.240f,188.612f,
            -68.175f,190.743f,-46.835f,191.003f,-25.495f,191.264f,-4.155f,191.524f,17.185f,191.784f,
            38.525f,192.045f,59.865f,192.305f,81.205f,192.565f,102.545f,192.826f,123.885f,193.086f,
            145.225f,193.346f,166.565f,193.607f,187.905f,193.867f,-62.840f,196.128f,-41.500f,196.388f,
            -20.160f,196.649f,1.180f,196.909f,22.520f,197.169f,43.860f,197.430f,65.200f,197.690f,
            86.540f,197.950f,107.880f,198.211f,129.220f,198.471f,150.560f,198.731f,171.900f,198.992f,
            193.240f,199.252f,-68.175f,201.383f,-46.835f,201.643f,-25.495f,201.904f,-4.155f,202.164f,
            17.185f,202.424f,38.525f,202.685f,59.865f,202.945f,81.205f,203.205f,102.545f,203.466f,
            123.885f,203.726f,145.225f,203.986f,166.565f,204.247f,187.905f,204.507f,-62.840f,206.768f,
            -41.500f,207.028f,-20.160f,207.289f,1.180f,207.549f,22.520f,207.809f,43.860f,208.070f,
            65.200f,208.330f,86.540f,208.590f,107.880f,208.851f,129.220f,209.111f,150.560f,209.371f,
            171.900f,209.632f,193.240f,209.892f,-68.175f,212.023f,-46.835f,212.283f,-25.495f,212.544f,
            -4.155f,212.804f,17.185f,213.064f,38.525f,213.325f,59.865f,213.585f,81.205f,213.845f,
            102.545f,214.106f,123.885f,214.366f,145.225f,214.626f,166.565f,214.887f,187.905f,215.147f,
            209.245f,215.407f,-84.180f,217.148f,-62.840f,217.408f,-41.500f,217.668f,-20.160f,217.929f,
            1.180f,218.189f,22.520f,218.449f,43.860f,218.710f,65.200f,218.970f,86.540f,219.230f,
            107.880f,219.491f,129.220f,219.751f,150.560f,220.011f,171.900f,220.272f,193.240f,220.532f,
            -89.515f,222.402f,-68.175f,222.663f,-46.835f,222.923f,-25.495f,223.184f,-4.155f,223.444f,
            17.185f,223.704f,38.525f,223.965f,59.865f,224.225f,81.205f,224.485f,102.545f,224.746f,
            123.885f,225.006f,145.225f,225.266f,166.565f,225.527f,187.905f,225.787f,209.245f,226.047f,
            -84.180f,227.788f,-62.840f,228.048f,-20.160f,228.569f,22.520f,229.089f,43.860f,229.350f,
            86.540f,229.870f,107.880f,230.131f,150.560f,230.651f,193.240f,231.172f,214.580f,231.432f,
            -89.515f,233.042f,17.185f,234.344f,81.205f,235.125f,187.905f,236.427f,-84.180f,238.428f,
            -20.160f,239.209f,150.560f,241.291f,214.580f,242.072f,-89.515f,243.682f,17.185f,244.984f,
            81.205f,245.765f,187.905f,247.067f,-84.180f,249.068f,-20.160f,249.849f,43.860f,250.630f,
            86.540f,251.150f,107.880f,251.411f,150.560f,251.931f,214.580f,252.712f,-89.515f,254.322f,
            -68.175f,254.583f,-46.835f,254.843f,-25.495f,255.104f,-4.155f,255.364f,17.185f,255.624f,
            38.525f,255.885f,59.865f,256.145f,81.205f,256.405f,102.545f,256.666f,123.885f,256.926f,
            145.225f,257.186f,166.565f,257.447f,187.905f,257.707f,209.245f,257.967f,-84.180f,259.708f,
            -62.840f,259.968f,-41.500f,260.228f,-20.160f,260.489f,1.180f,260.749f,22.520f,261.009f,
            43.860f,261.270f,65.200f,261.530f,86.540f,261.790f,107.880f,262.051f,129.220f,262.311f,
            150.560f,262.571f,171.900f,262.832f,193.240f,263.092f,214.580f,263.352f,-89.515f,264.962f,
            -68.175f,265.223f,-46.835f,265.483f,-25.495f,265.744f,-4.155f,266.004f,17.185f,266.264f,
            38.525f,266.525f,59.865f,266.785f,81.205f,267.045f,102.545f,267.306f,123.885f,267.566f,
            145.225f,267.826f,166.565f,268.087f,187.905f,268.347f,209.245f,268.607f,230.585f,268.868f,
            -84.180f,270.348f,-62.840f,270.608f,-41.500f,270.868f,-20.160f,271.129f,1.180f,271.389f,
            22.520f,271.649f,43.860f,271.910f,65.200f,272.170f,86.540f,272.430f,107.880f,272.691f,
            129.220f,272.951f,150.560f,273.211f,171.900f,273.472f,193.240f,273.732f,214.580f,273.992f,
            -89.515f,275.602f,-68.175f,275.863f,-46.835f,276.123f,-25.495f,276.384f,-4.155f,276.644f,
            17.185f,276.904f,38.525f,277.165f,59.865f,277.425f,81.205f,277.685f,102.545f,277.946f,
            123.885f,278.206f,145.225f,278.466f,166.565f,278.727f,187.905f,278.987f,209.245f,279.247f,
            230.585f,279.508f,-84.180f,280.988f,-62.840f,281.248f,-41.500f,281.508f,-20.160f,281.769f,
            1.180f,282.029f,22.520f,282.289f,43.860f,282.550f,65.200f,282.810f,86.540f,283.070f,
            107.880f,283.331f,129.220f,283.591f,150.560f,283.851f,171.900f,284.112f,193.240f,284.372f,
            214.580f,284.632f,-89.515f,286.242f,-68.175f,286.503f,-46.835f,286.763f,-25.495f,287.024f,
            -4.155f,287.284f,17.185f,287.544f,38.525f,287.805f,59.865f,288.065f,81.205f,288.325f,
            102.545f,288.586f,123.885f,288.846f,145.225f,289.106f,166.565f,289.367f,187.905f,289.627f,
            209.245f,289.887f,-84.180f,291.628f,-62.840f,291.888f,-20.160f,292.409f,22.520f,292.929f,
            43.860f,293.190f,86.540f,293.710f,107.880f,293.971f,150.560f,294.491f,193.240f,295.012f,
            214.580f,295.272f,-89.515f,296.882f,17.185f,298.184f,81.205f,298.965f,187.905f,300.267f,
            -84.180f,302.268f,-20.160f,303.049f,150.560f,305.131f,214.580f,305.912f,-89.515f,307.522f,
            17.185f,308.824f,81.205f,309.605f,187.905f,310.907f,-84.180f,312.908f,-20.160f,313.689f,
            43.860f,314.470f,86.540f,314.990f,150.560f,315.771f,214.580f,316.552f,-68.175f,318.423f,
            -46.835f,318.683f,-25.495f,318.944f,-4.155f,319.204f,17.185f,319.464f,38.525f,319.725f,
            59.865f,319.985f,81.205f,320.245f,102.545f,320.506f,123.885f,320.766f,145.225f,321.026f,
            166.565f,321.287f,187.905f,321.547f,209.245f,321.807f,
        };
        static readonly float[] Coffers={
            -98.040f,255.408f,-90.620f,255.499f,-83.200f,255.590f,-75.780f,255.680f,-68.360f,255.771f,
            -60.940f,255.861f,-53.520f,255.952f,-46.100f,256.042f,-38.680f,256.133f,-31.260f,256.223f,
            -23.840f,256.314f,-16.420f,256.404f,-9.000f,256.495f,-1.580f,256.585f,5.840f,256.676f,
            13.260f,256.766f,20.680f,256.857f,28.100f,256.947f,35.520f,257.038f,42.940f,257.128f,
            50.360f,257.219f,57.780f,257.309f,65.200f,257.400f,72.620f,257.491f,80.040f,257.581f,
            87.460f,257.672f,94.880f,257.762f,102.300f,257.853f,109.720f,257.943f,117.140f,258.034f,
            124.560f,258.124f,131.980f,258.215f,139.400f,258.305f,146.820f,258.396f,154.240f,258.486f,
            161.660f,258.577f,169.080f,258.667f,176.500f,258.758f,183.920f,258.848f,191.340f,258.939f,
            198.760f,259.029f,206.180f,259.120f,213.600f,259.210f,221.020f,259.301f,228.440f,259.392f,
            -101.750f,259.063f,-94.330f,259.154f,-86.910f,259.244f,-79.490f,259.335f,-72.070f,259.425f,
            -64.650f,259.516f,-57.230f,259.606f,-49.810f,259.697f,-42.390f,259.787f,-34.970f,259.878f,
            -27.550f,259.968f,-20.130f,260.059f,-12.710f,260.149f,-5.290f,260.240f,2.130f,260.331f,
            9.550f,260.421f,16.970f,260.512f,24.390f,260.602f,31.810f,260.693f,39.230f,260.783f,
            46.650f,260.874f,54.070f,260.964f,61.490f,261.055f,68.910f,261.145f,76.330f,261.236f,
            83.750f,261.326f,91.170f,261.417f,98.590f,261.507f,106.010f,261.598f,113.430f,261.688f,
            120.850f,261.779f,128.270f,261.869f,135.690f,261.960f,143.110f,262.051f,150.530f,262.141f,
            157.950f,262.232f,165.370f,262.322f,172.790f,262.413f,180.210f,262.503f,187.630f,262.594f,
            195.050f,262.684f,202.470f,262.775f,209.890f,262.865f,217.310f,262.956f,224.730f,263.046f,
            -98.040f,262.808f,-90.620f,262.899f,-83.200f,262.990f,-75.780f,263.080f,-68.360f,263.171f,
            -60.940f,263.261f,-53.520f,263.352f,-46.100f,263.442f,-38.680f,263.533f,-31.260f,263.623f,
            -23.840f,263.714f,-16.420f,263.804f,-9.000f,263.895f,-1.580f,263.985f,5.840f,264.076f,
            13.260f,264.166f,20.680f,264.257f,28.100f,264.347f,35.520f,264.438f,42.940f,264.528f,
            50.360f,264.619f,57.780f,264.709f,65.200f,264.800f,72.620f,264.891f,80.040f,264.981f,
            87.460f,265.072f,94.880f,265.162f,102.300f,265.253f,109.720f,265.343f,117.140f,265.434f,
            124.560f,265.524f,131.980f,265.615f,139.400f,265.705f,146.820f,265.796f,154.240f,265.886f,
            161.660f,265.977f,169.080f,266.067f,176.500f,266.158f,183.920f,266.248f,191.340f,266.339f,
            198.760f,266.429f,206.180f,266.520f,213.600f,266.610f,221.020f,266.701f,228.440f,266.792f,
            -101.750f,266.463f,-94.330f,266.554f,-86.910f,266.644f,-79.490f,266.735f,-72.070f,266.825f,
            -64.650f,266.916f,-57.230f,267.006f,-49.810f,267.097f,-42.390f,267.187f,-34.970f,267.278f,
            -27.550f,267.368f,-20.130f,267.459f,-12.710f,267.549f,-5.290f,267.640f,2.130f,267.731f,
            9.550f,267.821f,16.970f,267.912f,24.390f,268.002f,31.810f,268.093f,39.230f,268.183f,
            46.650f,268.274f,54.070f,268.364f,61.490f,268.455f,68.910f,268.545f,76.330f,268.636f,
            83.750f,268.726f,91.170f,268.817f,98.590f,268.907f,106.010f,268.998f,113.430f,269.088f,
            120.850f,269.179f,128.270f,269.269f,135.690f,269.360f,143.110f,269.451f,150.530f,269.541f,
            157.950f,269.632f,165.370f,269.722f,172.790f,269.813f,180.210f,269.903f,187.630f,269.994f,
            195.050f,270.084f,202.470f,270.175f,209.890f,270.265f,217.310f,270.356f,224.730f,270.446f,
            -98.040f,270.208f,-90.620f,270.299f,-83.200f,270.390f,-75.780f,270.480f,-68.360f,270.571f,
            -60.940f,270.661f,-53.520f,270.752f,-46.100f,270.842f,-38.680f,270.933f,-31.260f,271.023f,
            -23.840f,271.114f,-16.420f,271.204f,-9.000f,271.295f,-1.580f,271.385f,5.840f,271.476f,
            13.260f,271.566f,20.680f,271.657f,28.100f,271.747f,35.520f,271.838f,42.940f,271.928f,
            50.360f,272.019f,57.780f,272.109f,65.200f,272.200f,72.620f,272.291f,80.040f,272.381f,
            87.460f,272.472f,94.880f,272.562f,102.300f,272.653f,109.720f,272.743f,117.140f,272.834f,
            124.560f,272.924f,131.980f,273.015f,139.400f,273.105f,146.820f,273.196f,154.240f,273.286f,
            161.660f,273.377f,169.080f,273.467f,176.500f,273.558f,183.920f,273.648f,191.340f,273.739f,
            198.760f,273.829f,206.180f,273.920f,213.600f,274.010f,221.020f,274.101f,228.440f,274.192f,
            -101.750f,273.863f,-94.330f,273.954f,-86.910f,274.044f,-79.490f,274.135f,-72.070f,274.225f,
            -64.650f,274.316f,-57.230f,274.406f,-49.810f,274.497f,-42.390f,274.587f,-34.970f,274.678f,
            -27.550f,274.768f,-20.130f,274.859f,-12.710f,274.949f,-5.290f,275.040f,2.130f,275.131f,
            9.550f,275.221f,16.970f,275.312f,24.390f,275.402f,31.810f,275.493f,39.230f,275.583f,
            46.650f,275.674f,54.070f,275.764f,61.490f,275.855f,68.910f,275.945f,76.330f,276.036f,
            83.750f,276.126f,91.170f,276.217f,98.590f,276.307f,106.010f,276.398f,113.430f,276.488f,
            120.850f,276.579f,128.270f,276.669f,135.690f,276.760f,143.110f,276.851f,150.530f,276.941f,
            157.950f,277.032f,165.370f,277.122f,172.790f,277.213f,180.210f,277.303f,187.630f,277.394f,
            195.050f,277.484f,202.470f,277.575f,209.890f,277.665f,217.310f,277.756f,224.730f,277.846f,
            -98.040f,277.608f,-90.620f,277.699f,-83.200f,277.790f,-75.780f,277.880f,-68.360f,277.971f,
            -60.940f,278.061f,-53.520f,278.152f,-46.100f,278.242f,-38.680f,278.333f,-31.260f,278.423f,
            -23.840f,278.514f,-16.420f,278.604f,-9.000f,278.695f,-1.580f,278.785f,5.840f,278.876f,
            13.260f,278.966f,20.680f,279.057f,28.100f,279.147f,35.520f,279.238f,42.940f,279.328f,
            50.360f,279.419f,57.780f,279.509f,65.200f,279.600f,72.620f,279.691f,80.040f,279.781f,
            87.460f,279.872f,94.880f,279.962f,102.300f,280.053f,109.720f,280.143f,117.140f,280.234f,
            124.560f,280.324f,131.980f,280.415f,139.400f,280.505f,146.820f,280.596f,154.240f,280.686f,
            161.660f,280.777f,169.080f,280.867f,176.500f,280.958f,183.920f,281.048f,191.340f,281.139f,
            198.760f,281.229f,206.180f,281.320f,213.600f,281.410f,221.020f,281.501f,228.440f,281.592f,
            -101.750f,281.263f,-94.330f,281.354f,-86.910f,281.444f,-79.490f,281.535f,-72.070f,281.625f,
            -64.650f,281.716f,-57.230f,281.806f,-49.810f,281.897f,-42.390f,281.987f,-34.970f,282.078f,
            -27.550f,282.168f,-20.130f,282.259f,-12.710f,282.349f,-5.290f,282.440f,2.130f,282.531f,
            9.550f,282.621f,16.970f,282.712f,24.390f,282.802f,31.810f,282.893f,39.230f,282.983f,
            46.650f,283.074f,54.070f,283.164f,61.490f,283.255f,68.910f,283.345f,76.330f,283.436f,
            83.750f,283.526f,91.170f,283.617f,98.590f,283.707f,106.010f,283.798f,113.430f,283.888f,
            120.850f,283.979f,128.270f,284.069f,135.690f,284.160f,143.110f,284.251f,150.530f,284.341f,
            157.950f,284.432f,165.370f,284.522f,172.790f,284.613f,180.210f,284.703f,187.630f,284.794f,
            195.050f,284.884f,202.470f,284.975f,209.890f,285.065f,217.310f,285.156f,224.730f,285.246f,
            -98.040f,285.008f,-90.620f,285.099f,-83.200f,285.190f,-75.780f,285.280f,-68.360f,285.371f,
            -60.940f,285.461f,-53.520f,285.552f,-46.100f,285.642f,-38.680f,285.733f,-31.260f,285.823f,
            -23.840f,285.914f,-16.420f,286.004f,-9.000f,286.095f,-1.580f,286.185f,5.840f,286.276f,
            13.260f,286.366f,20.680f,286.457f,28.100f,286.547f,35.520f,286.638f,42.940f,286.728f,
            50.360f,286.819f,57.780f,286.909f,65.200f,287.000f,72.620f,287.091f,80.040f,287.181f,
            87.460f,287.272f,94.880f,287.362f,102.300f,287.453f,109.720f,287.543f,117.140f,287.634f,
            124.560f,287.724f,131.980f,287.815f,139.400f,287.905f,146.820f,287.996f,154.240f,288.086f,
            161.660f,288.177f,169.080f,288.267f,176.500f,288.358f,183.920f,288.448f,191.340f,288.539f,
            198.760f,288.629f,206.180f,288.720f,213.600f,288.810f,221.020f,288.901f,228.440f,288.992f,
            -94.330f,288.754f,-86.910f,288.844f,-79.490f,288.935f,-72.070f,289.025f,-64.650f,289.116f,
            -57.230f,289.206f,-49.810f,289.297f,-42.390f,289.387f,-34.970f,289.478f,-27.550f,289.568f,
            -20.130f,289.659f,-12.710f,289.749f,-5.290f,289.840f,2.130f,289.931f,9.550f,290.021f,
            16.970f,290.112f,24.390f,290.202f,31.810f,290.293f,39.230f,290.383f,46.650f,290.474f,
            54.070f,290.564f,61.490f,290.655f,68.910f,290.745f,76.330f,290.836f,83.750f,290.926f,
            91.170f,291.017f,98.590f,291.107f,106.010f,291.198f,113.430f,291.288f,120.850f,291.379f,
            128.270f,291.469f,135.690f,291.560f,143.110f,291.651f,150.530f,291.741f,157.950f,291.832f,
            165.370f,291.922f,172.790f,292.013f,180.210f,292.103f,187.630f,292.194f,195.050f,292.284f,
            202.470f,292.375f,209.890f,292.465f,217.310f,292.556f,224.730f,292.646f,-98.040f,292.408f,
            -90.620f,292.499f,-83.200f,292.590f,-60.940f,292.861f,-53.520f,292.952f,-46.100f,293.042f,
            -23.840f,293.314f,-16.420f,293.404f,5.840f,293.676f,13.260f,293.766f,20.680f,293.857f,
            42.940f,294.128f,50.360f,294.219f,80.040f,294.581f,87.460f,294.672f,109.720f,294.943f,
            117.140f,295.034f,124.560f,295.124f,146.820f,295.396f,154.240f,295.486f,176.500f,295.758f,
            183.920f,295.848f,191.340f,295.939f,213.600f,296.210f,221.020f,296.301f,-94.330f,296.154f,
            -86.910f,296.244f,-57.230f,296.606f,-49.810f,296.697f,-20.130f,297.059f,9.550f,297.421f,
            16.970f,297.512f,46.650f,297.874f,83.750f,298.326f,113.430f,298.688f,120.850f,298.779f,
            150.530f,299.141f,180.210f,299.503f,187.630f,299.594f,217.310f,299.956f,224.730f,300.046f,
            -90.620f,299.899f,-53.520f,300.352f,-16.420f,300.804f,13.260f,301.166f,50.360f,301.619f,
            80.040f,301.981f,117.140f,302.434f,146.820f,302.796f,154.240f,302.886f,183.920f,303.248f,
            221.020f,303.701f,-86.910f,303.644f,-57.230f,304.006f,-20.130f,304.459f,16.970f,304.912f,
            46.650f,305.274f,83.750f,305.726f,113.430f,306.088f,150.530f,306.541f,187.630f,306.994f,
            217.310f,307.356f,-90.620f,307.299f,-53.520f,307.752f,-23.840f,308.114f,-16.420f,308.204f,
            13.260f,308.566f,50.360f,309.019f,80.040f,309.381f,117.140f,309.834f,146.820f,310.196f,
            154.240f,310.286f,183.920f,310.648f,-86.910f,311.044f,-57.230f,311.406f,-49.810f,311.497f,
            -20.130f,311.859f,9.550f,312.221f,16.970f,312.312f,46.650f,312.674f,54.070f,312.764f,
            76.330f,313.036f,83.750f,313.126f,113.430f,313.488f,120.850f,313.579f,150.530f,313.941f,
            180.210f,314.303f,187.630f,314.394f,-83.200f,314.790f,-60.940f,315.061f,-53.520f,315.152f,
            -46.100f,315.242f,-23.840f,315.514f,-16.420f,315.604f,-9.000f,315.695f,5.840f,315.876f,
            13.260f,315.966f,20.680f,316.057f,42.940f,316.328f,50.360f,316.419f,57.780f,316.509f,
            72.620f,316.691f,80.040f,316.781f,87.460f,316.872f,109.720f,317.143f,117.140f,317.234f,
            124.560f,317.324f,139.400f,317.505f,146.820f,317.596f,154.240f,317.686f,176.500f,317.958f,
            183.920f,318.048f,191.340f,318.139f,213.600f,318.410f,-79.490f,318.535f,-72.070f,318.625f,
            -64.650f,318.716f,-57.230f,318.806f,-49.810f,318.897f,-42.390f,318.987f,-34.970f,319.078f,
            -27.550f,319.168f,-20.130f,319.259f,-12.710f,319.349f,-5.290f,319.440f,2.130f,319.531f,
            9.550f,319.621f,16.970f,319.712f,24.390f,319.802f,31.810f,319.893f,39.230f,319.983f,
            46.650f,320.074f,54.070f,320.164f,61.490f,320.255f,68.910f,320.345f,76.330f,320.436f,
            83.750f,320.526f,91.170f,320.617f,98.590f,320.707f,106.010f,320.798f,113.430f,320.888f,
            120.850f,320.979f,128.270f,321.069f,135.690f,321.160f,143.110f,321.251f,150.530f,321.341f,
            157.950f,321.432f,165.370f,321.522f,172.790f,321.613f,180.210f,321.703f,187.630f,321.794f,
            195.050f,321.884f,202.470f,321.975f,209.890f,322.065f,-75.780f,322.280f,-68.360f,322.371f,
            -60.940f,322.461f,-53.520f,322.552f,-46.100f,322.642f,-38.680f,322.733f,-31.260f,322.823f,
            -23.840f,322.914f,-16.420f,323.004f,-9.000f,323.095f,-1.580f,323.185f,5.840f,323.276f,
            13.260f,323.366f,20.680f,323.457f,28.100f,323.547f,35.520f,323.638f,42.940f,323.728f,
            50.360f,323.819f,57.780f,323.909f,65.200f,324.000f,72.620f,324.091f,80.040f,324.181f,
            87.460f,324.272f,94.880f,324.362f,102.300f,324.453f,109.720f,324.543f,117.140f,324.634f,
            124.560f,324.724f,131.980f,324.815f,139.400f,324.905f,146.820f,324.996f,154.240f,325.086f,
            161.660f,325.177f,169.080f,325.267f,176.500f,325.358f,183.920f,325.448f,191.340f,325.539f,
            198.760f,325.629f,206.180f,325.720f,-72.070f,326.025f,-64.650f,326.116f,-57.230f,326.206f,
            -49.810f,326.297f,-42.390f,326.387f,-34.970f,326.478f,-27.550f,326.568f,-20.130f,326.659f,
            -12.710f,326.749f,-5.290f,326.840f,2.130f,326.931f,9.550f,327.021f,16.970f,327.112f,
            24.390f,327.202f,31.810f,327.293f,39.230f,327.383f,46.650f,327.474f,54.070f,327.564f,
            61.490f,327.655f,68.910f,327.745f,76.330f,327.836f,83.750f,327.926f,91.170f,328.017f,
            98.590f,328.107f,106.010f,328.198f,113.430f,328.288f,120.850f,328.379f,128.270f,328.469f,
            135.690f,328.560f,143.110f,328.651f,150.530f,328.741f,157.950f,328.832f,165.370f,328.922f,
            172.790f,329.013f,180.210f,329.103f,187.630f,329.194f,195.050f,329.284f,-60.940f,329.861f,
            -53.520f,329.952f,-46.100f,330.042f,-38.680f,330.133f,-31.260f,330.223f,-23.840f,330.314f,
            -16.420f,330.404f,-9.000f,330.495f,-1.580f,330.585f,5.840f,330.676f,13.260f,330.766f,
            20.680f,330.857f,28.100f,330.947f,35.520f,331.038f,42.940f,331.128f,50.360f,331.219f,
            57.780f,331.309f,65.200f,331.400f,72.620f,331.491f,80.040f,331.581f,87.460f,331.672f,
            94.880f,331.762f,102.300f,331.853f,109.720f,331.943f,117.140f,332.034f,124.560f,332.124f,
            131.980f,332.215f,139.400f,332.305f,146.820f,332.396f,154.240f,332.486f,161.660f,332.577f,
            169.080f,332.667f,176.500f,332.758f,183.920f,332.848f,191.340f,332.939f,-57.230f,333.606f,
            -49.810f,333.697f,-42.390f,333.787f,-34.970f,333.878f,-27.550f,333.968f,-20.130f,334.059f,
            -12.710f,334.149f,-5.290f,334.240f,2.130f,334.331f,9.550f,334.421f,16.970f,334.512f,
            24.390f,334.602f,31.810f,334.693f,39.230f,334.783f,46.650f,334.874f,54.070f,334.964f,
            61.490f,335.055f,68.910f,335.145f,76.330f,335.236f,83.750f,335.326f,91.170f,335.417f,
            98.590f,335.507f,106.010f,335.598f,113.430f,335.688f,120.850f,335.779f,128.270f,335.869f,
            135.690f,335.960f,143.110f,336.051f,150.530f,336.141f,157.950f,336.232f,165.370f,336.322f,
            172.790f,336.413f,180.210f,336.503f,187.630f,336.594f,-46.100f,337.442f,-38.680f,337.533f,
            -31.260f,337.623f,-23.840f,337.714f,-16.420f,337.804f,-9.000f,337.895f,-1.580f,337.985f,
            5.840f,338.076f,13.260f,338.166f,20.680f,338.257f,28.100f,338.347f,35.520f,338.438f,
            42.940f,338.528f,50.360f,338.619f,57.780f,338.709f,65.200f,338.800f,72.620f,338.891f,
            80.040f,338.981f,87.460f,339.072f,94.880f,339.162f,102.300f,339.253f,109.720f,339.343f,
            117.140f,339.434f,124.560f,339.524f,131.980f,339.615f,139.400f,339.705f,146.820f,339.796f,
            154.240f,339.886f,161.660f,339.977f,169.080f,340.067f,176.500f,340.158f,
        };

    }
}
