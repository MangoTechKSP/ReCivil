using System;
using UnityEngine;

namespace ReCivil
{
    // São Paulo–Guarulhos. T2 domestic galleries and the international T3 processor, São Paulo, Brazil.
    // Outline and passenger bridge survey © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalSBGR : Form
    {
        public const double Lat=-23.4257366, Lon=-46.4758217;
        const float Spin=0.2932153143f, Tau=6.28318530718f;
        const int Cream=0xdfdfd9,Alloy=0xc5c9cb,Stone=0xb9b7af,GlassBlue=0x385962;
        const int Roof=0x9b9faa,Charcoal=0x39434c,Navy=0x315364,Silver=0xb6b9c1;
        const int Teal=0x3b6978,Graphite=0x505860,Concrete=0xb4b2ab,Yellow=0xe6b548;
        const float Degree=Tau/360f;
        readonly bool near;
        readonly float cr,sr;
        TerminalSBGR(Batch target,Vector3 position,float radians,bool detail) : base(target,position,radians) {
            near=detail;
            cr=Mathf.Cos(Spin+radians);sr=Mathf.Sin(Spin+radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalSBGR(target,origin,radians,detail);
            form.Apron();
            form.Domestic();
            form.Processor();
            form.Dique();
            form.Frontage();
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

        static Vector3 PlanAt(int group,int index) {
            float[] plate=Skins[group];int k=(index*2)%plate.Length;
            return P(plate[k],plate[k+1]);
        }
        void Slab(int group,float lo,float hi,int top,int edge,int style=42,bool bottom=false) {
            var ring=Skins[group];var tris=Roofs[group];
            for(int k=0;k<tris.Length;k+=3) {
                var a=PlanAt(group,tris[k]);var b=PlanAt(group,tris[k+1]);var c=PlanAt(group,tris[k+2]);
                Tri(Y(a,hi),Y(b,hi),Y(c,hi),top,style);
                if(near && bottom) {
                    if(Cross(b-a,c-a)>0)m.Tri(At(Y(a,lo)),At(Y(c,lo)),At(Y(b,lo)),0x747d84,42);
                    else m.Tri(At(Y(a,lo)),At(Y(b,lo)),At(Y(c,lo)),0x747d84,42);
                }
            }
            for(int j=0;j<ring.Length/2;j++) {
                var a=PlanAt(group,j);var b=PlanAt(group,j+1);
                Stripe(a,b,-Normal(b-a),lo,hi,edge,style);
            }
        }
        void Stripe(Vector3 a,Vector3 b,Vector3 n,float lo,float hi,int rgb,int surface=42,float offset=0) {
            a+=n*offset;b+=n*offset;
            Wall(Y(a,lo),Y(b,lo),Y(b,hi),Y(a,hi),n,rgb,surface);
        }
        void Span(Vector3 p,Vector3 q,float width,float lo,float hi,int side,int roof,int glass=42,bool deck=false) {
            var e=(q-p).normalized;var n=Normal(e);var r=n*(width*.5f);
            Top(Y(p-r,hi),Y(q-r,hi),Y(q+r,hi),Y(p+r,hi),roof,42);
            Stripe(p-r,q-r,-n,lo,hi,side,glass);Stripe(p+r,q+r,n,lo,hi,side,glass);
            Stripe(p-r,p+r,-e,lo,hi,side,glass);Stripe(q-r,q+r,e,lo,hi,side,glass);
            if(near && deck)Wall(Y(p-r,lo),Y(q-r,lo),Y(q+r,lo),Y(p+r,lo),-Vector3.up,0x737a7e);
        }
        void Grid(Vector3 a,Vector3 b,Vector3 n,float lo,float hi,int glass,int frame,float width=3.9f,int tiers=3) {
            Stripe(a,b,n,lo,hi,glass,18);
            if(!near)return;
            float d=(b-a).magnitude;
            int count=Math.Max(1,(int)Math.Round(d/width));
            var edge=(b-a)/d;
            for(int i=0;i<count;i++) {
                var p=Between(a,b,i/(float)count);var q=p+edge*(i%4==0?.25f:.126f);
                Stripe(p,q,n,lo,hi,frame,41,.13f);
                if(i%4==0 && d>10) {
                    var f=p+n*.136f;var g=p+n*.54f;
                    Stripe(f,g,-edge,lo,hi,0x626c72,41);
                    Stripe(g,g+edge*.25f,n,lo,hi,frame,41);
                    Stripe(g+edge*.25f,f+edge*.25f,edge,lo,hi,0x69747b,41);
                }
            }
            for(int j=1;j<tiers;j++) {
                float y=lo+(hi-lo)*j/tiers;
                Stripe(a,b,n,y-.074f,y+.074f,frame,41,.089f);
            }
        }
        void Bands(int g,float lo,float hi,int glass,int frame,float bay=4.1f,int floors=3) {
            for(int j=0;j<Skins[g].Length/2;j++) {
                var a=PlanAt(g,j);var b=PlanAt(g,j+1);
                var outward=-Normal(b-a);
                var delta=outward*((g==4 || g==10 || g==11 || g==12)?.093f:0);
                Grid(a+delta,b+delta,outward,lo,hi,glass,frame,bay,floors);
            }
        }
        void Columns(Vector3 a,Vector3 b,float top,float radius,float bay,int col=0xc3c8c7,float lo=-.23f) {
            int count=Math.Max(1,(int)Math.Round((b-a).magnitude/bay));
            for(int i=0;i<=count;i++) {
                var p=Between(a,b,i/(float)count);
                Tube(Y(p,lo),Y(p,top),radius,col,6);
            }
        }
        void Grille(Vector3 a,Vector3 b,Vector3 n,float lo,float hi,int count) {
            Stripe(a,b,n,lo,hi,0x394149,40,.078f);
            for(int j=0;j<count;j++) {
                float y=lo+(j+.14f)*(hi-lo)/count;
                Stripe(a,b,n,y,y+.091f,0x858d95,41,.157f);
            }
        }
        void Daylight(Vector3 a,Vector3 b,float w,int count,float raise=.38f) {
            var dir=(b-a).normalized;var n=Normal(dir);
            var u=Up(a,raise);var v=Up(b,raise);var f=n*(w*.5f);
            Ribbon(u,v,w,0x3e596b,18);
            for(int j=-1;j<=1;j+=2) {
                var p=u+f*j;var q=v+f*j;
                Wall(p,q,Up(q,-raise-.06f),Up(p,-raise-.06f),n*j,0x676f7e);
                Ribbon(Up(p,.046f),Up(q,.046f),.19f,Silver);
            }
            for(int i=0;i<=count;i++) {
                var p=Up(Between(u,v,i/(float)count),.061f);
                Ribbon(p-f,p+f,i%3==0?.33f:.146f,0xbabfc2);
            }
        }
        void LouvredPlant(Vector3 a,Vector3 b,float y,float w) {
            var n=Normal(b-a);
            Span(a,b,w,y,y+1.46f,0xaab0b5,0x828892);
            for(int i=-1;i<=1;i+=2) {
                var t=n*(i*w*.5f);
                Grille(a+t,b+t,n*i,y+.2f,y+1.21f,3);
            }
            for(int i=0;i<4;i++) {
                var h=Between(a,b,(i+.5f)/4);
                Ribbon(Y(h-n*(w*.36f),y+1.49f),Y(h+n*(w*.36f),y+1.49f),.64f,Graphite,40);
            }
        }


        // The older terminal uses a separate 11.6 degree grid. Its two boarding
        // galleries are parallel, but the four chevron roof planes turn independently.
        static Vector3 D(float x,float z) {return P(-590+.979575f*x+.201078f*z,107-.201078f*x+.979575f*z);}
        void Domestic() {
            const int tar=0x756f6a,pale=0xc2bfb7;
            for(int i=0;i<=3;i++) {
                if(i==1)continue;
                bool hall=i==0;
                float height=hall?17.95f:13.48f;
                Slab(i,-.22f,4.81f,Graphite,0x98938d,43);
                Bands(i,4.76f,height-2.29f,0x404d50,0x857e75,hall?4.67f:3.7f,hall?3:2);
                Slab(i,height-2.32f,height,tar,0xb0a99e,40);
                if(!near)continue;
                for(int j=0;j<Skins[i].Length/2;j++) {
                    var a=PlanAt(i,j);var b=PlanAt(i,j+1);var t=(b-a).normalized;var n=-Normal(t);
                    float d=(b-a).magnitude;
                    if(d<2.8f)continue;
                    Stripe(a,b,n,4.51f,5.25f,0xb4aa9b,43,.3f);
                    Stripe(a,b,n,height-2.47f,height-2.09f,0x615950,41,.62f);
                    Stripe(a,b,n,height-.85f,height+.13f,0xb6afa3,41,.57f);
                    Ribbon(Y(a+n*.19f,height+.14f),Y(b+n*.19f,height+.14f),1.31f,0xc5bfb4);
                    Ribbon(Y(a+n*.22f,height-2.08f),Y(b+n*.22f,height-2.08f),1.14f,0xb4aa99);
                    if(hall) {
                        Stripe(a,b,n,9.37f,10.66f,0x938d81,43,.47f);
                        Stripe(a,b,n,9.34f,9.65f,0xc2b8a7,43,.6f);
                    }
                    // Dark loading doors and separate concrete frame below the departure glass.
                    if(d>18) {
                        int num=Math.Max(1,(int)Math.Round(d/14.2f));
                        for(int k=0;k<num;k++) {
                            var p=Between(a,b,(k+.5f)/num);
                            if(k%3!=0)Grille(p-t*3.25f,p+t*3.25f,n,.08f,4.16f,6);
                            var g=p+t*4.53f+n*.41f;
                            Tube(Y(g,-.17f),Y(g,4.61f),.49f,0xb0aa9f);
                            Stripe(g-t*.48f,g+t*.48f,n,.35f,.86f,Yellow,41,.56f);
                        }
                    }
                }
            }
            Slab(1,5.48f,6.41f,0x818383,0xb1aea6,43,true);
            Slab(4,17.78f,33.64f,0x998f86,0xc3beb5,43);
            int numFloors=near?4:2;
            for(int k=0;k<numFloors;k++) {
                float y=18.31f+14.96f*k/numFloors;
                Bands(4,y,y+(near?1.81f:3.75f),0x35464e,0xa7a6a1,3.4f,1);
            }
            for(int i=13;i<21;i++) {
                float y=i<17?12.83f:5.74f;
                Slab(i,y-.72f,y,i<17?0xb9b9b3:0x71877c,0xc4c2b9,42,true);
                if(!near)continue;
                for(int j=0;j<Skins[i].Length/2;j++) {
                    var p=PlanAt(i,j);var q=PlanAt(i,j+1);
                    if((q-p).magnitude>50) {
                        var n=Normal(q-p);
                        Columns(p+n*1.32f,q+n*1.32f,y-.65f,.23f,13.14f,Alloy,i<17?6.36f:-.2f);
                        Ribbon(Y(p,y+.063f),Y(q,y+.063f),.4f,0x9da7a2);
                    }
                }
            }
            for(int j=0;j<2;j++) {
                float x=j==0?-152.3f:140.08f;
                Span(D(x,-296.5f),D(x,-253.4f),34.56f,13.46f,14.38f,0x918b85,pale);
                Span(D(x,-286.36f),D(x,-265.5f),21.52f,14.37f,16.06f,GlassBlue,0xd2cfc6,16);
                Span(D(x,-204.7f),D(x,-131.11f),10.86f,13.46f,15.52f,0x7e7770,0xa3a099);
                if(!near)continue;
                for(int s=-1;s<=1;s+=2) {
                    var a=D(x+12.04f*s,-247);var b=D(x+12.04f*s,-101);
                    Ribbon(Y(a,13.56f),Y(b,13.56f),.41f,0x9a9489);
                    for(int k=0;k<8;k++) {
                        float z=-199+k*8.96f;
                        var p=D(x+5.48f*s,z);var q=D(x+5.48f*s,z+7.3f);
                        Grille(p,q,-s*Normal(q-p),13.68f,15.33f,3);
                    }
                    for(int k=0;k<10;k++) {
                        var p=D(x+19.83f*s,-112-12.37f*k);
                        var r=p-P(.979575f,-.201078f)*(2.12f*s);
                        Tube(Y(r,10.37f),Y(p,11.43f),.152f,pale);
                    }
                }
                for(int k=0;k<17;k++) {
                    float z=-242.5f+k*8.83f;
                    Ribbon(Y(D(x-15.55f,z),13.536f),Y(D(x+15.55f,z),13.536f),.119f,0x8b847b);
                }
                Daylight(Y(D(x-7.2f,-277),16.12f),Y(D(x+7.2f,-277),16.12f),1.94f,5,.31f);
                for(int s=-1;s<=1;s+=2) {
                    var a=D(x+s*19.5f,-267);var b=D(x+s*19.5f,-254);
                    Span(a,b,4.35f,13.47f,14.03f,0xada9a4,pale);
                }
            }
            if(!near)return;
            // Saw-cut expansion joints and raised roof monitors on all four angled halls.
            for(int k=0;k<4;k++) {
                var a=k==0?D(-283,22):k==1?D(-121,-12):k==2?D(18,13):D(159,-10);
                var b=k==0?D(-174,-19):k==1?D(-38,19):k==2?D(105,-19):D(285,41);
                var n=Normal(b-a);
                var direction=(b-a).normalized;
                for(int j=0;j<11;j++) {
                    var p=Between(a,b,j/11f);
                    Ribbon(Y(p-n*28,18.02f),Y(p+n*21,18.02f),.25f,0x9b948a);
                }
                for(int s=-1;s<=1;s+=2) {
                    var p=Between(a,b,s<0?.07f:.56f);var q=p+(b-a)*.34f;
                    Span(p-n*10,q-n*10,11.56f,17.93f,19.98f,0x677578,0x6f6d69,16);
                    Grid(p-n*15.91f,q-n*15.91f,-n,18.07f,19.67f,0x4a5f61,Alloy,3.2f,1);
                    Ribbon(Y(p-n*15.8f,20.03f),Y(q-n*15.8f,20.03f),.41f,pale);
                    LouvredPlant(p+n*7,p+n*7+direction*9.6f,17.94f,6.3f);
                }
            }
            // Continuous pale canopy along the airside chevrons. A broader cap meets each pier.
            for(int k=0;k<2;k++) {
                float x=k==0?-152.3f:140.1f;
                Span(D(x-25.2f,-67.4f),D(x+25.2f,-67.4f),26.35f,13.43f,14.07f,0xb3b1a9,0xc7c6be);
                for(int s=-1;s<=1;s+=2) {
                    float j=x+s*22.88f;
                    Span(D(j,-103.1f),D(j,-69.7f),7.6f,13.44f,14.09f,0xb3b1a9,0xc7c6be);
                }
            }
            for(int j=0;j<Skins[0].Length/2;j++) {
                var a=PlanAt(0,j);var b=PlanAt(0,j+1);
                var n=-Normal(b-a);
                if(n.z>-.65f || (a-b).magnitude<25)continue;
                Span(a+n*1.76f,b+n*1.76f,4.99f,13.57f,14.3f,0xb5afaa,0xd2d2cb);
                Ribbon(Y(a+n*3.95f,14.35f),Y(b+n*3.95f,14.35f),.22f,0x898985);
            }
            for(int j=0;j<3;j++) {
                float x=-24+j*16;
                LouvredPlant(D(x,5),D(x,15),33.61f,7.65f);
            }
            for(int j=0;j<Skins[1].Length/2;j++) {
                var a=PlanAt(1,j);var b=PlanAt(1,j+1);var n=-Normal(b-a);
                if((b-a).magnitude<21 || n.z<.56f)continue;
                Columns(a-n*3.2f,b-n*3.2f,5.59f,.43f,14.06f,Stone);
                Stripe(a,b,n,6.43f,6.89f,0xbab6ab,43,.1f);
                Ribbon(Y(a-n*4.19f,6.471f),Y(b-n*4.19f,6.471f),.16f,Cream);
                Ribbon(Y(a-n*9.3f,6.476f),Y(b-n*9.3f,6.476f),.21f,Yellow);
            }
        }


        // Alternating stepped aluminium roofs on the long north–south structural grid.
        // The outer strip over the eastern check-in area is wider, with a double light.
        static readonly float[] BayCuts={-110,-57,-33,8,34,53,112,140};
        static Vector3 H(float x,float z) {return P(x+.011f*(z-152),z-.013f*x);}
        static float RoofZ(float x) {return x>86?232.1f:236.45f;}
        static float Elevation(float x,float a,float b,float lo,float hi) {return lo+(hi-lo)*(x-a)/(b-a);}
        void Fold(float a,float b,float front,float rear,float yA,float yB,int tint,bool high,int lights) {
            var p=Y(H(a,rear),yA);var q=Y(H(b,rear),yB);var r=Y(H(b,front),yB);var t=Y(H(a,front),yA);
            Top(p,q,r,t,tint,40);
            if(near)Wall(Up(p,-.99f),Up(q,-.99f),Up(r,-.99f),Up(t,-.99f),-Vector3.up,0x515b64,42);
            for(int k=0;k<4;k++) {
                var u=k==0?p:k==1?q:k==2?r:t;var v=k==0?q:k==1?r:k==2?t:p;
                var n=-Normal(v-u);
                Wall(u,v,Up(v,-1.01f),Up(u,-1.01f),n,0x4c5763,41);
                if(!near)continue;
                Wall(Up(u,.069f)+n*.061f,Up(v,.069f)+n*.061f,Up(v,-.19f)+n*.061f,Up(u,-.19f)+n*.061f,n,0xb8bdc3,41);
                Ribbon(Up(u,.072f),Up(v,.072f),.39f,0xb3b7c1);
            }
            if(!near)return;
            int seams=Math.Max(2,(int)Math.Round((b-a)/3.62f));
            for(int j=1;j<seams;j++) {
                float f=j/(float)seams;
                Ribbon(Up(Between(p,q,f),.052f),Up(Between(t,r,f),.052f),j%4==0?.19f:.088f,j%4==0?0x7b8592:0x8e939e);
            }
            for(int j=0;j<lights;j++) {
                float x=a+(b-a)*(lights==1?.5f:(j==0?.25f:.75f));
                float y=Elevation(x,a,b,yA,yB)+.096f;
                for(int z=0;z<2;z++) {
                    float first=rear+(z==0?16:96);
                    Daylight(Y(H(x,first),y),Y(H(x,first+46),y),high?4.3f:3.9f,10,.21f);
                }
            }
            if(!high && b-a>35) {
                for(int j=0;j<3;j++) {
                    float x=(a+b)*.5f;
                    LouvredPlant(H(x-1,154+j*5),H(x+1,154+j*5),Elevation(x,a,b,yA,yB),2.4f);
                }
            }
        }
        void Processor() {
            Slab(5,-.28f,10.15f,0x79828c,0xb0b3b6,43);
            Slab(6,4.66f,14.64f,0xa5aab1,0xc3c6c4,42,true);
            const float sill=10.14f;
            for(int j=0;j<7;j++) {
                float a=BayCuts[j];float b=BayCuts[j+1];bool high=j%2==1;
                float low=high?25.79f:22.83f;float tall=high?27.4f:24.2f;
                float ay=j%4>1?tall:low;float by=j%4>1?low:tall;
                float front=RoofZ((a+b)/2);float rear=81.5f;
                Fold(a-(high?3.65f:1.25f),b+(high?3.65f:1.25f),front+(high?8.45f:6.8f),
                    rear-(high?6.2f:4.4f),ay,by,high?0x979eab:0x9da4af,high,b-a>46?2:b-a>21?1:0);
                for(int s=-1;s<=1;s+=2) {
                    float z=s<0?rear:front;
                    var p=H(a,z);var q=H(b,z);var n=Normal(q-p)*s;
                    Grid(p,q,n,sill,low-1.13f,j%3==0?0x345a69:0x365d6d,0x9babb2,3.74f,4);
                    Wall(Y(p,low-1.14f),Y(q,low-1.14f),Y(q,by-.38f),Y(p,ay-.38f),n,Navy,16);
                    if(!near)continue;
                    Stripe(p,q,n,9.84f,10.59f,Alloy,41,.35f);
                    Stripe(p,q,n,low-1.19f,low-.84f,Charcoal,41,.21f);
                    int bays=Math.Max(1,(int)Math.Round((b-a)/12));
                    for(int k=0;k<bays;k++) {
                        var u=Between(p,q,(k+.5f)/bays)+n*.96f;
                        Tube(Y(u,s<0?-.16f:9.64f),Y(u,low-1f),.41f,Silver,7);
                        Tube(Y(u,low-4.07f),Y(u+n*4.04f,low-1.03f),.17f,Silver);
                    }
                }
                // Actual clerestory planes occupy the gaps between high and low folds.
                for(int k=-1;k<=1;k+=2) {
                    float x=k<0?a:b;float y=k<0?ay:by;
                    if(!high && x!=BayCuts[0] && x!=BayCuts[7])continue;
                    var u=H(x,rear);var v=H(x,front);var n=-Normal(v-u)*k;
                    Grid(u,v,n,high?21.56f:sill,y-.66f,high?0x3d6473:0x54707c,0x868f98,4.6f,high?2:4);
                }
            }
            // Close the four-metre return where the check-in frontage recedes.
            Grid(H(112,232.1f),H(112,236.45f),P(1,0),sill,23.7f,GlassBlue,Silver,3,4);
            if(!near)return;
            for(int side=-1;side<=1;side+=2) {
                var n=P(0,side);float z=side>0?115.53f:94.8f;
                for(int k=0;k<19;k++) {
                    var p=P(-275+8*k,z);
                    Stripe(p,p+P(2.35f,0),n,8.49f,11.6f,k%3==0?GlassBlue:Teal,18,.65f);
                    Stripe(p,p+P(2.35f,0),n,8.19f,8.54f,Graphite,41,.69f);
                }
                Columns(P(-272,z-3*side),P(-118,z-3*side),4.7f,.62f,19,Stone);
            }
            for(int k=0;k<7;k++) {
                float z=91+k*20.6f;
                var a=H(-110.6f,z);var b=H(-110.6f,z+15.5f);
                Grille(a,b,P(-1,0),3.32f,7.62f,7);
            }
            // Narrow service/control tower south of the connector, w777586119/120.
            var centre=P(-180.1f,74.8f);
            Tube(Y(centre,-.24f),Y(centre,20.61f),3.16f,0xbcbdbb,8);
            Tube(Y(centre,16.4f),Y(centre,19.15f),5.68f,0xabacaa,8);
            for(int j=0;j<8;j++) {
                float q=Tau*(j+.5f)/8,r=Tau*(j+1.5f)/8;
                var dir=Polar(1,0,q);var dir2=Polar(1,0,r);var n=(dir+dir2).normalized;
                var u=centre+dir*7.98f;var v=centre+dir2*7.98f;
                var m0=centre+dir*5.56f;var m1=centre+dir2*5.56f;
                Wall(Y(m0,18.95f),Y(m1,18.95f),Y(v,20.36f),Y(u,20.36f),n,Concrete,43);
                Grid(u,v,n,20.36f,24.16f,GlassBlue,Alloy,2.93f,1);
                Stripe(u,v,n,24.16f,24.68f,Silver,41,.12f);
                Tri(Y(u,24.68f),Y(v,24.68f),Y(centre,24.99f),Graphite,41);
                for(int k=0;k<3;k++) {
                    float l=k*Tau/12,r0=(k+1)*Tau/12;
                    var a0=Y(centre+dir*(2.52f*Mathf.Cos(l)),24.91f+2.54f*Mathf.Sin(l));
                    var b0=Y(centre+dir2*(2.52f*Mathf.Cos(l)),a0.y);
                    var a1=Y(centre+dir*(2.52f*Mathf.Cos(r0)),24.91f+2.54f*Mathf.Sin(r0));
                    var b1=Y(centre+dir2*(2.52f*Mathf.Cos(r0)),a1.y);
                    if(k==2)Tri(a0,b0,Y(centre,27.45f),Cream,41);
                    else Top(a0,b0,b1,a1,Cream,41);
                }
                Stripe(u,v,n,24.75f,24.85f,Alloy,41,.09f);
                Tube(Y(u,24.63f),Y(u,25.37f),.072f,Alloy);
                Tube(Y(u,25.34f),Y(v,25.34f),.064f,Alloy);
                if(j%2==0)Tube(Y(m0,24.62f),Y(m0,27.13f),.096f,Silver);
            }
        }


        static Vector3 Pier(float x,float z) {return P(172.34f+.0113f*z+x,z-.0113f*x);}
        void ServiceStrip(Vector3 a,Vector3 b) {
            var n=Normal(b-a);
            Ribbon(Y(a,.007f),Y(b,.007f),7.6f,0x858681,43);
            for(int j=-1;j<=1;j+=2)Ribbon(Y(a+n*3.54f*j,.019f),Y(b+n*3.54f*j,.019f),.177f,0xd4d1c2,42);
            int count=Math.Max(2,(int)Math.Round((a-b).magnitude/7.25f));
            for(int k=0;k<count;k++)
                Ribbon(Y(Between(a,b,k/(float)count),.021f),Y(Between(a,b,(k+.47f)/count),.021f),.16f,0xd5cfb0,42);
        }
        void ServicePaint() {
            for(int sign=-1;sign<=1;sign+=2) {
                ServiceStrip(Pier(33.3f*sign,-317),Pier(33.3f*sign,76));
                for(int j=0;j<2;j++) {
                    float x=j==0?-152.3f:140.1f;
                    ServiceStrip(D(x+sign*29.8f,-231),D(x+sign*29.8f,-102));
                }
            }
            // Stand noses follow the mapped central 507–511 and 601–606 points.
            for(int k=0;k<11;k++) {
                bool right=k>=5;
                var p=k==0?P(112,12):k==1?P(111,-69):k==2?P(111,-166):k==3?P(109,-250):k==4?P(104,-314):
                    k==5?P(224,-281):k==6?P(226,-193):k==7?P(238,-112):k==8?P(229,0):k==9?P(234,104):P(217,192);
                var e=P(right?1:-1,0);var n=P(0,1);
                float run=right?301-p.x:p.x-58;
                Ribbon(Y(p,.023f),Y(p+e*run,.023f),.26f,0xcfad61,42);
                for(int j=0;j<3;j++) {
                    var spot=p+e*(4*j);
                    Ribbon(Y(spot-n*1.84f,.025f),Y(spot+n*1.84f,.025f),.21f,0xd8b563,42);
                }
            }
        }
        void Dique() {
            const float start=-317.86f,end=127.15f;
            Span(Pier(0,start),Pier(0,end),43.53f,-.21f,5.25f,0x9da4a9,Concrete,43);
            Span(Pier(0,start),Pier(0,end),49.6f,5.05f,5.94f,Graphite,Stone,42,true);
            Span(Pier(0,start),Pier(0,end),49.64f,17.28f,18.17f,Graphite,0x7f8892);
            for(int side=-1;side<=1;side+=2) {
                var a=Pier(24.51f*side,start);var b=Pier(24.51f*side,end);
                var n=-Normal(b-a)*side;
                Grid(a,b,n,5.92f,17.31f,0x344f5b,0x8798a2,3.88f,4);
                var eave0=Y(Pier(27.05f*side,start-2.78f),18.04f);
                var eave1=Y(Pier(27.05f*side,end+3.8f),18.04f);
                var ridge0=Y(Pier(0,start+13.25f),20.92f);var ridge1=Y(Pier(0,end-11.51f),20.92f);
                Top(eave0,eave1,ridge1,ridge0,0x929ca9,40);
                Wall(eave0,eave1,Up(eave1,-.91f),Up(eave0,-.91f),n,Graphite,41);
                if(near) {
                    Wall(Up(eave0,-.85f),Up(eave1,-.85f),Up(ridge1,-.85f),Up(ridge0,-.85f),-Vector3.up,0x505962);
                    Stripe(a,b,n,9.66f,10.43f,0x77848e,41,.28f);
                    Stripe(a,b,n,14.25f,14.63f,0xa6b2ba,41,.25f);
                    Stripe(a,b,n,5.84f,6.32f,Alloy,41,.58f);
                    for(int j=0;j<27;j++) {
                        float z=-310+16.45f*j;
                        var column=Pier(side*22.99f,z);
                        Tube(Y(column,-.22f),Y(column,5.1f),.57f,0xc7c9c8,6);
                        var u=Pier(side*24.72f,z);
                        Tube(Y(u,14.13f),Y(u+n*2.1f,17.19f),.13f,Alloy);
                        if(j%3!=1) {
                            var t=Pier(side*21.79f,z+2);
                            Grille(t,Pier(side*21.79f,z+11.86f),n,.21f,4.64f,7);
                        }
                    }
                    for(int j=0;j<22;j++) {
                        float z=-293.3f+18.81f*j;
                        float x=side*8.78f;
                        Daylight(Y(Pier(x,z),20.119f),Y(Pier(x,z+5.64f),20.119f),3.26f,3,.19f);
                        if(j%3==0) {
                            var p=Pier(17.08f*side,z+8);
                            Span(p,p+P(0,1.44f),1.31f,19.01f,19.92f,0xb1b8b9,Silver);
                        }
                    }
                    for(int j=1;j<12;j++) {
                        float t=j/12f;
                        Ribbon(Up(Between(eave0,ridge0,t),.038f),Up(Between(eave1,ridge1,t),.038f),.099f,0x828c9b);
                    }
                    Ribbon(Up(eave0,.039f),Up(eave1,.039f),.27f,Silver);
                }
                var left=Y(Pier(-27.05f,side<0?start-2.78f:end+3.8f),18.04f);
                var right=Y(Pier(27.05f,side<0?start-2.78f:end+3.8f),18.04f);
                Tri(left,right,side<0?ridge0:ridge1,0x808997,40);
                var dir=side*P(.0113f,1);var g=Pier(-24.6f,side<0?start:end);var h=Pier(24.6f,side<0?start:end);
                Stripe(g,h,dir,5.9f,17.92f,0xaeb4ba,40);
                Stripe(left,right,dir,17.12f,18.04f,Graphite,41);
                if(near) {
                    for(int j=1;j<20;j++) {
                        var joint=Between(g,h,j/20f);
                        Stripe(joint,joint+P(.087f,0),dir,6.04f,17.48f,0x828e99,42,.052f);
                    }
                    Columns(g,h,5.72f,.58f,11.8f);
                }
            }
            // Short transition linking check-in to the boarding gallery.
            Span(P(138,108.58f),P(151,108.58f),50.57f,4.54f,15.25f,GlassBlue,0x929ba6,18,true);
            Span(P(185.22f,125.1f),P(185.56f,134.8f),17.22f,5.03f,12.56f,0x80919a,Roof,42,true);
            Slab(11,-.21f,13.26f,0xa3a9af,0xbaced1,42);
            Slab(12,4.97f,12.43f,Silver,Cream,42,true);
            if(near) {
                Bands(11,6.37f,11.27f,0x486772,0x9eacb0,4,2);
                Bands(12,7.32f,10.18f,0x3a535f,Alloy,3.23f,1);
                Columns(P(211,167.55f),P(211.16f,178.4f),5.11f,.53f,11);
            }
            for(int k=21;k<31;k++)Vestibule(k);
        }
        void Vestibule(int group) {
            Slab(group,4.73f,15.49f,0xa6adb3,0xd1d7d5,42,true);
            float sign=group<26?-1:1;float x=0,z=0;
            for(int j=0;j<Skins[group].Length/2;j++) {
                var p=PlanAt(group,j);
                if(j==0 || p.x*sign>x*sign)x=p.x;
                z+=p.z;
            }
            z/=Skins[group].Length/2;
            var e=P(sign,0);var toe=P(x,z);var root=toe-e*6.54f;
            Span(root,toe+e*.32f,11.11f,-.21f,15.52f,0xbabfc1,0x9ca6b1);
            if(!near)return;
            for(int j=0;j<Skins[group].Length/2;j++) {
                var a=PlanAt(group,j);var b=PlanAt(group,j+1);var t=(b-a).normalized;var n=-Normal(t);
                float run=(a-b).magnitude;
                if(run<4)continue;
                Stripe(a,b,n,4.74f,5.1f,Graphite,41,.084f);
                Stripe(a,b,n,15.24f,15.67f,0xc2cacf,41,.086f);
                int count=Math.Max(2,(int)Math.Round(run/2.46f));
                for(int i=0;i<count;i++) {
                    var q=Between(a,b,i/(float)count);
                    Stripe(q,q+t*.061f,n,5.2f,15.12f,0xa6b3b6,41,.071f);
                    for(int k=0;k<2;k++) {
                        if((i*7+k+group)%4>1)continue;
                        var left=q+t*.39f;var right=left+t*1.57f;
                        float low=6.25f+4.57f*k;
                        Stripe(left,right,n,low,low+2.7f,0x39565e,18,.144f);
                        Stripe(left,right,n,low-.12f,low+.06f,0x7c898e,41,.24f);
                    }
                }
            }
            for(int i=-1;i<=1;i+=2) {
                var p=toe-e*4.2f+P(0,5.6f*i);
                Stripe(p,p+e*2.36f,P(0,i),6.51f,9.46f,GlassBlue,18,.082f);
                Stripe(p,p+e*2.36f,P(0,i),10.64f,13.25f,GlassBlue,18,.082f);
                var q=toe-e*13.75f+P(0,4.6f*i);
                Tube(Y(q,-.18f),Y(q,4.9f),.37f,Concrete,6);
            }
            LouvredPlant(root-e*4.24f,root-e*1.6f,15.48f,2.1f);
        }


        // The elevated landside concourse sits directly under the glazed departure level.
        void RampEnd(Vector3 a,Vector3 b,Vector3 run,float distance) {
            var t=run.normalized;
            var n=(b-a).normalized;
            var u=Y(a,9.74f);var v=Y(b,9.74f);
            int count=near?8:3;
            for(int k=1;k<=count;k++) {
                float f=k/(float)count;
                float y=9.74f-9.78f*(f+.055f*Mathf.Sin(f*Tau));
                var w=Y(a+t*(distance*f),y);var r=Y(b+t*(distance*f),y);
                Top(u,v,r,w,0x74797f,43);
                Wall(u,w,Up(w,-1.42f),Up(u,-1.42f),-n,Concrete,43);
                Wall(v,r,Up(r,-1.42f),Up(v,-1.42f),n,Concrete,43);
                if(near) {
                    Wall(Up(u,-1.42f),Up(v,-1.42f),Up(r,-1.42f),Up(w,-1.42f),-Vector3.up,0x8a8b8a,43);
                    if(k<count-1)Tube(Y((r+w)*.5f,-.24f),Y((r+w)*.5f,y-1.35f),.88f,Concrete,7);
                    for(int j=0;j<=2;j++) {
                        float t0=j*.409f+.091f;
                        Ribbon(Up(Between(u,v,t0),.063f),Up(Between(w,r,t0),.063f),.18f,j==1?Yellow:Cream);
                    }
                }
                u=w;v=r;
            }
        }
        public static RoadFloor BridgeFloor(Vector2 origin){
            const int sections=8;
            var points=new Vector2[(Skins[1].Length+Skins[7].Length)/2+4*(sections+1)];
            var triangles=new int[Roofs[1].Length+Roofs[7].Length+12*sections];
            var heights=new float[points.Length];
            int count=0,face=0;
            void Add(Vector3 p){
                p=Rotate(p,Spin);
                heights[count]=p.y;
                points[count++]=new Vector2(p.x,p.z);
            }
            void Lane(int group){
                foreach(int i in Roofs[group])triangles[face++]=count+i;
                for(int i=0;i<Skins[group].Length/2;i++)Add(Y(PlanAt(group,i),group==1?6.41f:9.74f));
            }
            void Ramp(Vector3 a,Vector3 b,Vector3 run,float distance){
                var d=run.normalized*distance;
                Add(Y(a,9.74f));Add(Y(b,9.74f));
                for(int k=1;k<=sections;k++){
                    int i=count-2;
                    triangles[face++]=i;triangles[face++]=i+1;triangles[face++]=i+3;
                    triangles[face++]=i;triangles[face++]=i+3;triangles[face++]=i+2;
                    float f=k/(float)sections;
                    float y=9.74f-9.78f*(f+.055f*Mathf.Sin(f*Tau));
                    Add(Y(a+d*f,y));Add(Y(b+d*f,y));
                }
            }
            Lane(1);Lane(7);
            Ramp(P(-297.13f,379.58f),P(-286.8f,380.18f),P(-.165f,1),119);
            Ramp(P(263.63f,307.75f),P(274.13f,299.41f),P(.88f,1),122);
            return new RoadFloor(origin,points,triangles,RoadFloor.Levels.Pair,heights);
        }
        void Frontage() {
            Slab(7,8.29f,9.74f,0x74797e,0xabaea9,43,true);
            RampEnd(P(-297.13f,379.58f),P(-286.8f,380.18f),P(-.165f,1),119);
            RampEnd(P(263.63f,307.75f),P(274.13f,299.41f),P(.88f,1),122);
            Slab(9,-.24f,24.34f,0x939aa4,0x546067,42);
            Slab(10,-.2f,10.68f,0x999fa8,0x66767b,16);
            for(int side=-1;side<=1;side+=2) {
                float x=side<0?-38.17f:16.04f;
                Span(P(x,273.24f),P(x,313.24f),11.64f,8.82f,9.78f,0xb5b6af,0xa39991,43,true);
                Span(P(x,272.88f),P(x,313.27f),11.98f,13.32f,14.03f,Graphite,Roof,42,true);
                if(near) {
                    for(int s=-1;s<=1;s+=2) {
                        var p=P(x+s*5.66f,273.46f);var q=P(x+s*5.66f,313.13f);
                        var n=P(s,0);
                        Grid(p,q,n,9.75f,13.37f,0x4c6c74,0x859398,3.3f,1);
                        Stripe(p,q,n,9.75f,10.14f,0x77888c,41,.24f);
                        for(int k=0;k<8;k++) {
                            var g=Between(p,q,k/8f)+n*.31f;var h=Between(p,q,(k+1)/8f)+n*.31f;
                            Tube(Y(g,9.77f),Y(g,13.36f),.137f,Alloy);
                            Tube(Y(g,k%2==0?9.94f:13.28f),Y(h,k%2==0?13.28f:9.94f),.163f,Cream);
                        }
                        Columns(p,q,8.96f,.37f,19.94f,Stone);
                    }
                }
            }
            Span(P(-44.2f,318.97f),P(78.03f,318.47f),12.33f,10.61f,14.14f,GlassBlue,Roof,18);
            if(near) {
                Grid(P(-44.17f,312.69f),P(77.99f,312.18f),P(0,-1),10.65f,13.82f,0x4e6c76,Alloy,3.63f,1);
                for(int j=0;j<3;j++) {
                    float z=284.24f+j*10.3f;
                    Span(P(-32.38f,z),P(10.38f,z),6.81f,3.57f,4.71f,0xb3b5ab,0x737e62,43,true);
                    for(int k=-1;k<=1;k+=2) {
                        var p=P(-32.38f,z+3.36f*k);var q=P(10.38f,z+3.36f*k);
                        Stripe(p,q,P(0,k),4.62f,5.06f,0xc2bbb2,43);
                        Columns(p,q,3.67f,.28f,14.1f,Stone);
                    }
                }
            }
            // The short, staggered curbside eaves repeat the rhythm of the high roof.
            for(int i=0;i<7;i++) {
                float x=-111.12f+i*28.18f;float b=x+28.36f;
                bool high=i%2!=0;float y=high?17.44f:15.76f;float z=high?262.45f:258.94f;
                var a=H(x-(high?1.98f:.03f),245.9f);var t=H(b+(high?1.98f:.03f),245.9f);
                Span(a,t,2*(z-245.9f),y-.78f,y,0x555f69,high?0x9ca1ae:0x939ba8,42,true);
                if(near) {
                    for(int j=0;j<4;j++) {
                        float r=x+(b-x)*(j+.41f)/4;
                        Ribbon(Y(H(r,236),y+.05f),Y(H(r,z),y+.05f),.115f,0x818b99);
                    }
                    var p=H(x+2.65f,254.03f);var q=H(x+25,254.03f);
                    for(int j=0;j<2;j++) {
                        var foot=j==0?p:q;
                        Tube(Y(foot,9.69f),Y(foot,y-.62f),.31f,Cream,7);
                        Tube(Y(foot,y-2.75f),Y(foot+P(0,3.42f),y-.75f),.126f,Alloy);
                    }
                    // Recessed revolving entrance and yellow wayfinding panel.
                    var u=H(x+9.17f,236.77f);var v=H(x+18.9f,236.77f);
                    Span(u,v,2.11f,9.71f,13.52f,Charcoal,Silver,42);
                    Grid(u+P(0,1.1f),v+P(0,1.1f),P(0,1),9.85f,13.13f,Teal,Silver,1.62f,1);
                    Stripe(u,v,P(0,1),13.29f,14.14f,0x384047,42,1.13f);
                    Stripe(u,u+P(1.53f,0),P(0,1),13.36f,14.08f,Yellow,42,1.18f);
                }
            }
            if(!near)return;
            for(int i=0;i<Skins[7].Length/2;i++) {
                var p=PlanAt(7,i);var q=PlanAt(7,i+1);
                var n=Normal(q-p);
                if((q-p).magnitude<2.4f || (p.z>379 && q.z>379) || (p.x>263 && q.x>263))continue;
                Stripe(p,q,-n,9.71f,10.36f,Concrete,43,.09f);
                Ribbon(Y(p,10.38f),Y(q,10.38f),.46f,Alloy);
                if((q-p).magnitude<12)continue;
                Columns(p+n*2.92f,q+n*2.92f,8.53f,.78f,22.33f,Stone);
                Ribbon(Y(p+n*1.64f,9.8f),Y(q+n*1.64f,9.8f),.16f,0xe6dfcd);
            }
            for(int j=0;j<4;j++) {
                float z=244.31f+j*8.68f;
                Ribbon(Y(H(-111,z),9.79f),Y(H(84,z),9.79f),.18f,j==0?Yellow:Cream);
                for(int i=0;i<19;i++) {
                    var p=H(-107+10*i,z+3.56f);
                    Ribbon(Y(p,9.798f),Y(p+P(3.89f,-.053f),9.798f),.14f,Cream);
                }
            }
            for(int j=0;j<3;j++) {
                float x=-74+j*62.75f;
                for(int i=0;i<21;i++) {
                    var p=H(x,245+i*1.35f);
                    Ribbon(Y(p,9.827f),Y(p+P(4.57f,0),9.827f),.62f,0xe3e2d9);
                }
                for(int i=0;i<9;i++) {
                    var p=H(x-9.7f+i*3.2f,242.91f);
                    Tube(Y(p,9.74f),Y(p,10.75f),.13f,Alloy,5);
                    Tube(Y(p,10.42f),Y(p,10.65f),.144f,Yellow,5);
                }
            }
            // Eight parking levels and the three projected stair cores on each side.
            for(int j=0;j<Skins[9].Length/2;j++) {
                var p=PlanAt(9,j);var q=PlanAt(9,j+1);var n=-Normal(q-p);
                float span=(q-p).magnitude;
                if(span<12) {
                    Stripe(p,q,n,0,25.83f,0xb6b9bc,43,.081f);
                    Ribbon(Y(p,25.84f),Y(q,25.84f),.25f,Silver);
                    continue;
                }
                for(int k=0;k<8;k++) {
                    float y=.2f+k*3.02f;
                    Stripe(p,q,n,y,y+1.04f,Concrete,43,.2f);
                    Stripe(p,q,n,y+1.05f,y+1.22f,0x88979c,41,.28f);
                }
                int count=Math.Max(2,(int)Math.Round(span/7.67f));
                for(int k=0;k<count;k++) {
                    var a=Between(p,q,k/(float)count);
                    Stripe(a,a+(q-p).normalized*.47f,n,0,24.3f,Alloy,43,.35f);
                }
                Stripe(p,q,n,23.53f,24.37f,0xaeb4b2,41,.53f);
            }
            for(int j=0;j<5;j++) {
                float x=22.65f+j*12.35f;
                Ribbon(Y(P(x,327),24.39f),Y(P(x+1.18f,j==0?490:514),24.39f),.26f,Graphite);
                if(j%2==0)continue;
                for(int k=0;k<3;k++) {
                    float z=358.86f+k*53;
                    Span(P(x,z),P(x,z+5.28f),8.84f,24.28f,25.46f,Graphite,0x707d87);
                }
            }
            Bands(10,2.07f,9.54f,GlassBlue,Silver,4.18f,2);
            Stripe(P(-44.1f,313.08f),P(78.1f,312.47f),P(0,-1),5.83f,6.77f,Cream,41,.39f);
        }


        void Boarding() {
            // The measured graph is shared across the three boarding galleries. Distinguish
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
                    continue;
                }
                var ridgeA=Up(u,arm?.18f:.27f);var ridgeB=Up(v,arm?.18f:.27f);
                for(int s=-1;s<=1;s+=2) {
                    Vector3 x=u+s*width,z=v+s*width,n=side*s;
                    Top(x,z,ridgeB,ridgeA,arm?0xd2d4cf:0xb4bcc4,40);
                    Wall(x,z,Y(z,lo),Y(x,lo),n,arm?0x809091:0x5a6872,16);
                    x+=n*.07f;z+=n*.07f;
                    Wall(x,z,Up(z,-.6f),Up(x,-.6f),n,Alloy,41);
                    Wall(Y(x,lo),Y(z,lo),Y(z,lo+.63f),Y(x,lo+.63f),n,Cream,41);
                    if(arm) {
                        // Telescoping sleeve and the two joints between sections.
                        var p=Between(x,z,.46f)+n*.08f;
                        var r=z+n*.08f;
                        Wall(Up(p,-.52f),Up(r,-.52f),Y(r,lo+.54f),Y(p,lo+.54f),n,0x657c81,16);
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


        // Fixed access necks, pivots and movable arms, with source way IDs.
        static readonly float[] Gates={
            -823.874f,-132.586f,-827.738f,-131.687f,0, // 1313111503
            -827.738f,-131.687f,-837.335f,-130.044f,0, // 1313111503
            -837.335f,-130.044f,-852.264f,-144.156f,0, // 1313111503
            -852.264f,-144.156f,-874.855f,-152.121f,4, // 1313111503
            -874.855f,-152.121f,-873.980f,-154.836f,2, // 1313111503
            -816.907f,-150.672f,-820.462f,-153.269f,0, // 1313111504
            -820.462f,-153.269f,-830.712f,-161.023f,0, // 1313111504
            -830.712f,-161.023f,-836.833f,-165.482f,0, // 1313111504
            -836.833f,-165.482f,-843.875f,-193.045f,4, // 1313111504
            -843.875f,-193.045f,-834.519f,-194.813f,2, // 1313111504
            -764.295f,-128.981f,-758.626f,-129.973f,0, // 1313111509
            -758.626f,-129.973f,-749.900f,-130.017f,4, // 1313111509
            -749.900f,-130.017f,-740.497f,-112.959f,2, // 1313111509
            -778.283f,-52.465f,-735.061f,-61.066f,4, // 1313111511
            -735.061f,-61.066f,-733.666f,-54.680f,2, // 1313111511
            -802.617f,-83.077f,-809.051f,-81.692f,0, // 1313111512
            -809.051f,-81.692f,-830.779f,-76.595f,4, // 1313111512
            -830.779f,-76.595f,-833.530f,-85.742f,2, // 1313111512
            -461.796f,-7.381f,-406.369f,-17.738f,4, // 1337248592
            -406.369f,-17.738f,-405.581f,-13.260f,2, // 1337248592
            -473.654f,-61.342f,-437.228f,-68.623f,4, // 1337248593
            -437.228f,-68.623f,-435.569f,-60.726f,2, // 1337248593
            -484.988f,-112.861f,-449.091f,-119.633f,4, // 1337248594
            -449.091f,-119.633f,-447.700f,-112.167f,2, // 1337248594
            -479.542f,-193.454f,-473.981f,-194.378f,0, // 1337248595
            -473.981f,-194.378f,-464.892f,-195.658f,4, // 1337248595
            -464.892f,-195.658f,-455.084f,-180.964f,2, // 1337248595
            -492.064f,-214.135f,-489.972f,-217.902f,0, // 1337248597
            -489.972f,-217.902f,-479.637f,-236.657f,4, // 1337248597
            -479.637f,-236.657f,-469.023f,-246.157f,2, // 1337248597
            -522.750f,-212.130f,-523.737f,-216.071f,0, // 1337248598
            -523.737f,-216.071f,-526.414f,-227.761f,4, // 1337248598
            -526.414f,-227.761f,-507.917f,-245.321f,2, // 1337248598
            -536.551f,-200.831f,-542.411f,-206.438f,0, // 1337248599
            -542.411f,-206.438f,-565.548f,-227.898f,4, // 1337248599
            -565.548f,-227.898f,-561.898f,-233.669f,2, // 1337248599
            -536.046f,-182.957f,-541.596f,-181.641f,0, // 1337248600
            -541.596f,-181.641f,-549.535f,-179.767f,0, // 1337248600
            -549.535f,-179.767f,-558.684f,-187.900f,4, // 1337248600
            -558.684f,-187.900f,-560.957f,-200.513f,2, // 1337248600
            -516.750f,-140.649f,-519.969f,-140.049f,0, // 1337248601
            -519.969f,-140.049f,-541.886f,-135.476f,4, // 1337248601
            -541.886f,-135.476f,-543.665f,-144.649f,2, // 1337248601
            -480.716f,-93.452f,-531.566f,-84.349f,4, // 1337248602
            -531.566f,-84.349f,-533.195f,-94.473f,2, // 1337248602
            -495.383f,-37.894f,-499.962f,-36.964f,0, // 1337248603
            -499.962f,-36.964f,-522.015f,-31.746f,4, // 1337248603
            -522.015f,-31.746f,-524.596f,-42.942f,2, // 1337248603
            -458.705f,6.670f,-530.950f,23.557f,4, // 1337248604
            -530.950f,23.557f,-532.633f,12.972f,2, // 1337248604
            -752.941f,50.217f,-694.282f,38.279f,4, // 1337248605
            -694.282f,38.279f,-693.106f,44.185f,2, // 1337248605
            -766.804f,-142.093f,-762.059f,-143.002f,0, // 1337248607
            -762.059f,-143.002f,-752.571f,-145.147f,0, // 1337248607
            -752.571f,-145.147f,-755.078f,-157.086f,0, // 1337248607
            -755.078f,-157.086f,-739.138f,-157.031f,4, // 1337248607
            -739.138f,-157.031f,-738.786f,-150.958f,2, // 1337248607
            -780.012f,73.513f,-796.498f,77.016f,0, // 1337248608
            -796.498f,77.016f,-817.557f,81.713f,4, // 1337248608
            -817.557f,81.713f,-819.351f,74.890f,2, // 1337248608
            -767.933f,-0.603f,-723.981f,-9.541f,4, // 1453352453
            -723.981f,-9.541f,-722.803f,-5.320f,2, // 1453352453
            -822.493f,-143.050f,-826.451f,-146.804f,0, // 1453357324
            -826.451f,-146.804f,-845.639f,-162.243f,0, // 1453357324
            -845.639f,-162.243f,-862.867f,-179.947f,4, // 1453357324
            -862.867f,-179.947f,-865.923f,-182.903f,2, // 1453357324
            -808.761f,-154.119f,-809.308f,-156.567f,0, // 1453357325
            -809.308f,-156.567f,-814.905f,-182.766f,4, // 1453357325
            -814.905f,-182.766f,-809.201f,-203.444f,2, // 1453357325
            -786.671f,-158.721f,-787.262f,-160.854f,0, // 1453357326
            -787.262f,-160.854f,-789.161f,-170.850f,4, // 1453357326
            -789.161f,-170.850f,-768.312f,-212.885f,2, // 1453357326
            -780.632f,-157.605f,-779.028f,-159.669f,0, // 1453357327
            -779.028f,-159.669f,-770.726f,-171.143f,0, // 1453357327
            -770.726f,-171.143f,-757.323f,-182.844f,4, // 1453357327
            -757.323f,-182.844f,-754.253f,-179.346f,2, // 1453357327
            -822.114f,-124.464f,-826.911f,-123.690f,0, // 1453357328
            -826.911f,-123.690f,-838.124f,-121.152f,0, // 1453357328
            -838.124f,-121.152f,-854.841f,-115.733f,4, // 1453357328
            -854.841f,-115.733f,-856.502f,-120.703f,2, // 1453357328
            -792.381f,-31.808f,-798.513f,-30.479f,0, // 1453359466
            -798.513f,-30.479f,-818.339f,-25.968f,4, // 1453359466
            -818.339f,-25.968f,-819.561f,-30.861f,2, // 1453359466
            -782.063f,19.878f,-787.835f,21.411f,0, // 1453359467
            -787.835f,21.411f,-806.518f,25.577f,4, // 1453359467
            -806.518f,25.577f,-807.508f,21.416f,2, // 1453359467
            -486.543f,-210.923f,-483.864f,-215.252f,0, // 1337248596 + 1453365199
            -483.864f,-215.252f,-478.644f,-223.483f,4, // 1337248596 + 1453365199
            -478.644f,-223.483f,-466.736f,-232.723f,2, // 1337248596 + 1453365199
            138.171f,-129.086f,120.710f,-132.909f,12, // 1453394047
            120.710f,-132.909f,102.366f,-153.389f,10, // 1453394047
            138.114f,-139.337f,122.967f,-148.028f,12, // 1453394048
            122.967f,-148.028f,116.111f,-155.239f,10, // 1453394048
            138.743f,-38.904f,128.795f,-40.047f,12, // 1453394049
            128.795f,-40.047f,122.530f,-81.875f,10, // 1453394049
            139.304f,50.039f,100.777f,49.091f,12, // 1453394050
            100.777f,49.091f,99.921f,42.021f,10, // 1453394050
            139.247f,40.462f,129.564f,40.725f,12, // 1453394051
            129.564f,40.725f,117.242f,23.352f,10, // 1453394051
            138.794f,-31.288f,99.534f,-32.688f,12, // 1453394052
            99.534f,-32.688f,98.967f,-37.708f,10, // 1453394052
            137.652f,-212.350f,103.015f,-210.616f,12, // 1453394053
            103.015f,-210.616f,96.608f,-214.082f,10, // 1453394053
            137.601f,-219.861f,108.684f,-235.790f,12, // 1453394054
            108.684f,-235.790f,108.375f,-239.495f,10, // 1453394054
            137.140f,-293.897f,105.255f,-290.636f,12, // 1453394055
            105.255f,-290.636f,97.058f,-294.700f,10, // 1453394055
            137.079f,-303.380f,122.718f,-307.105f,12, // 1453394056
            122.718f,-307.105f,109.667f,-318.172f,10, // 1453394056
            202.338f,-308.250f,218.881f,-307.995f,12, // 1453395222
            218.881f,-307.995f,237.775f,-292.861f,10, // 1453395222
            203.400f,-223.152f,220.331f,-222.956f,12, // 1453395223
            220.331f,-222.956f,245.174f,-199.200f,10, // 1453395223
            203.577f,-212.543f,212.043f,-212.846f,12, // 1453395224
            212.043f,-212.846f,228.929f,-198.430f,10, // 1453395224
            204.751f,-113.343f,214.682f,-113.136f,12, // 1453395225
            214.682f,-113.136f,225.317f,-92.315f,10, // 1453395225
            204.639f,-123.031f,223.223f,-122.300f,12, // 1453395226
            223.223f,-122.300f,235.562f,-99.752f,10, // 1453395226
            205.705f,-32.557f,224.111f,-32.097f,12, // 1453395227
            224.111f,-32.097f,240.541f,-12.097f,10, // 1453395227
            205.815f,-22.624f,214.881f,-22.214f,12, // 1453395228
            214.881f,-22.214f,230.870f,-6.285f,10, // 1453395228
            206.996f,76.388f,223.983f,76.381f,12, // 1453395229
            223.983f,76.381f,241.988f,94.397f,10, // 1453395229
            207.163f,85.165f,215.428f,84.900f,12, // 1453395230
            215.428f,84.900f,230.476f,99.405f,10, // 1453395230
            209.241f,167.238f,249.251f,168.016f,10, // 1455279589
            209.193f,177.950f,220.299f,178.976f,12, // 1455279590
            220.299f,178.976f,233.156f,188.626f,10, // 1455279590
            202.589f,-298.453f,213.244f,-297.686f,12, // 1455279591
            213.244f,-297.686f,228.593f,-287.232f,10, // 1455279591
        };
        // Exclusive outlines of the eight adjoining Pátio 2 through 6 parking areas.
        static readonly float[] Ramp={
            46.566f,-362.354f,127.804f,-359.306f,131.953f,56.544f,52.769f,53.911f,
            -304.180f,-260.639f,-301.027f,-271.022f,-293.356f,-278.763f,-283.194f,-282.981f,
            -199.505f,-284.135f,-198.143f,-228.084f,-201.374f,-227.631f,-205.449f,-222.347f,
            -208.366f,-210.513f,-207.514f,-38.354f,-211.362f,-28.260f,-223.206f,-17.785f,
            -279.758f,0.497f,-289.771f,-5.807f,-289.394f,-19.313f,-289.398f,-21.867f,
            -289.419f,-31.397f,-289.420f,-35.531f,-280.442f,-48.789f,-156.728f,-207.438f,
            -158.127f,-218.782f,-168.633f,-229.397f,-194.946f,-227.946f,-196.090f,-284.155f,
            -82.961f,-282.547f,-74.852f,-278.422f,-67.972f,-270.777f,-62.999f,-259.989f,
            -59.901f,13.509f,-62.535f,18.021f,-69.458f,17.823f,-152.379f,-15.648f,
            -155.030f,-43.247f,-497.658f,-224.932f,-529.389f,-218.128f,-537.807f,-281.700f,
            -420.884f,-281.714f,-410.896f,-279.875f,-402.733f,-274.615f,-381.406f,-69.518f,
            -374.771f,-38.081f,-369.454f,-24.249f,-364.990f,6.810f,-363.544f,16.896f,
            -412.322f,6.140f,-418.938f,-4.372f,-425.268f,-26.540f,-440.536f,-43.325f,
            -448.683f,-49.658f,-467.118f,-136.840f,-461.266f,-158.620f,-470.179f,-203.215f,
            -476.401f,-213.126f,-566.623f,-280.597f,-540.655f,-281.282f,-532.145f,-217.761f,
            -540.032f,-215.960f,-552.183f,-195.809f,-544.123f,-159.971f,-528.532f,-148.289f,
            -504.909f,-35.099f,-510.437f,-17.261f,-515.756f,-8.791f,-514.680f,11.153f,
            -510.778f,25.772f,-517.374f,32.130f,-565.279f,48.975f,-571.902f,46.595f,
            -574.027f,42.382f,-578.642f,28.048f,-578.817f,18.960f,-577.074f,8.143f,
            -570.457f,-13.009f,-570.661f,-24.098f,-613.314f,-249.635f,-612.410f,-275.055f,
            -588.754f,-279.061f,-748.762f,-103.832f,-758.058f,-146.731f,-777.830f,-162.552f,
            -811.708f,-159.292f,-830.461f,-261.118f,-730.391f,-278.299f,-724.748f,-270.304f,
            -668.253f,1.081f,-661.444f,14.171f,-647.763f,35.339f,-643.012f,55.346f,
            -644.390f,61.198f,-647.517f,64.570f,-678.048f,71.360f,-695.894f,68.594f,
            -702.171f,62.487f,-707.238f,53.295f,-713.416f,33.289f,-726.596f,21.832f,
            -734.850f,18.179f,-736.936f,14.093f,-756.542f,-74.036f,-750.138f,-92.115f,
            -938.259f,-230.419f,-932.267f,-237.083f,-922.262f,-241.823f,-833.628f,-260.452f,
            -814.668f,-158.259f,-821.065f,-156.676f,-835.035f,-141.807f,-829.041f,-103.033f,
            -813.559f,-87.265f,-790.396f,26.378f,-797.010f,33.381f,-804.511f,44.508f,
            -806.282f,56.611f,-799.657f,83.777f,-803.198f,92.419f,-810.196f,96.669f,
            -849.029f,108.684f,-853.648f,107.082f,-857.715f,102.154f,-865.115f,73.375f,
            -865.739f,58.986f,-864.776f,46.116f,-862.650f,26.611f,-938.968f,-220.483f,
            219.078f,-111.745f,217.519f,-318.792f,300.812f,-319.420f,305.019f,238.107f,
            224.501f,238.467f,222.842f,182.599f,222.648f,166.919f,220.623f,90.916f,
            220.601f,89.889f,
        };
        static readonly ushort[] Faces={
            1,3,2,3,1,0,22,21,20,18,17,16,13,15,14,22,13,12,
            10,9,8,4,7,6,6,5,4,22,20,19,19,18,16,22,15,13,
            7,10,8,11,7,4,15,19,16,4,12,11,10,7,11,19,15,22,
            12,4,22,34,36,35,32,34,33,36,31,23,28,30,29,25,28,27,
            27,26,25,34,32,36,30,28,31,24,28,25,31,36,32,31,28,24,
            23,31,24,43,52,51,45,48,46,48,47,46,49,44,50,40,42,41,
            37,40,39,39,38,37,52,43,53,48,45,49,56,40,37,43,51,50,
            44,49,45,55,40,56,53,43,54,50,44,43,40,55,42,42,54,43,
            54,42,55,78,80,79,62,78,77,69,73,70,70,73,72,72,71,70,
            67,69,68,77,65,64,77,63,62,60,59,58,57,78,60,73,69,74,
            74,69,75,63,77,64,57,60,58,67,75,69,65,77,66,78,57,80,
            75,67,76,78,62,61,60,78,61,66,76,67,76,66,77,88,101,99,
            101,100,99,94,97,96,96,95,94,91,93,92,93,91,90,85,87,86,
            83,85,84,101,88,102,89,94,90,93,90,94,87,85,83,88,99,98,
            94,89,97,87,83,82,102,88,103,97,89,98,81,87,82,103,88,81,
            98,89,88,87,81,88,111,127,126,116,123,119,119,123,122,122,121,120,
            123,116,124,119,117,116,126,113,112,109,108,107,127,106,105,127,105,104,
            117,119,118,119,122,120,113,126,114,106,109,107,110,127,111,124,116,125,
            126,112,111,109,106,110,115,125,116,114,126,115,127,110,106,125,115,126,
            131,136,135,131,133,132,128,131,130,130,129,128,131,135,134,131,134,133,
            131,128,136,
        };
        static readonly float[][] Bounds={
            new float[]{
                -850.448f,219.736f,-859.098f,225.855f,-894.167f,170.771f,-775.181f,93.822f,
                -785.101f,51.506f,-782.181f,50.763f,-777.306f,43.716f,-806.396f,-101.984f,
                -818.576f,-108.121f,-823.874f,-132.586f,-825.006f,-139.620f,-815.391f,-152.745f,
                -783.452f,-159.391f,-768.441f,-149.915f,-758.182f,-96.980f,-767.657f,-88.649f,
                -740.860f,36.360f,-733.689f,40.699f,-730.347f,40.190f,-721.964f,78.614f,
                -703.892f,74.296f,-618.778f,89.194f,-582.101f,80.978f,-511.250f,35.857f,
                -490.781f,31.465f,-502.719f,-21.102f,-499.486f,-22.008f,-493.593f,-29.211f,
                -519.364f,-154.355f,-527.859f,-161.664f,-530.771f,-161.354f,-539.270f,-197.095f,
                -529.275f,-210.833f,-497.312f,-217.185f,-482.756f,-208.721f,-471.510f,-155.376f,
                -482.976f,-152.193f,-457.449f,-35.908f,-449.977f,-31.740f,-446.713f,-32.296f,
                -436.612f,17.469f,-434.396f,25.302f,-298.074f,50.038f,-298.350f,52.409f,
                -278.452f,55.124f,-280.050f,66.177f,-278.722f,114.595f,-279.389f,155.240f,
                -293.641f,152.760f,-300.915f,141.448f,-308.466f,132.286f,-320.618f,123.527f,
                -330.372f,119.177f,-329.977f,116.921f,-335.714f,115.215f,-338.112f,131.666f,
                -417.589f,118.353f,-427.758f,118.067f,-421.707f,141.886f,-455.715f,149.726f,
                -461.020f,124.601f,-471.752f,130.710f,-548.327f,179.465f,-558.427f,183.536f,
                -573.148f,188.260f,-572.547f,192.155f,-584.557f,194.492f,-585.585f,191.085f,
                -612.919f,192.404f,-712.054f,176.744f,-707.706f,199.440f,-742.010f,206.301f,
                -747.359f,183.396f,-826.599f,234.338f,-838.237f,213.053f,
            },
            new float[]{
                123.495f,-126.688f,123.299f,-143.785f,147.431f,-143.567f,146.760f,-208.410f,
                122.328f,-208.072f,122.193f,-224.897f,146.694f,-225.290f,146.087f,-290.419f,
                122.117f,-289.222f,122.023f,-305.559f,145.593f,-306.671f,145.215f,-317.417f,
                193.716f,-318.203f,194.079f,-311.460f,219.403f,-311.033f,219.121f,-296.046f,
                193.363f,-295.226f,195.093f,-225.569f,220.304f,-224.458f,220.525f,-210.946f,
                195.233f,-210.454f,195.918f,-125.335f,221.493f,-125.030f,221.249f,-111.297f,
                195.548f,-110.925f,196.561f,-35.627f,221.914f,-35.174f,221.895f,-20.022f,
                197.201f,-20.233f,197.971f,72.724f,213.818f,73.213f,213.963f,88.060f,
                198.413f,87.458f,199.216f,126.092f,148.196f,128.487f,148.276f,134.897f,
                139.692f,135.340f,140.983f,231.009f,86.082f,230.719f,86.094f,234.641f,
                -109.196f,237.942f,-111.026f,130.566f,-123.113f,115.631f,-278.722f,114.595f,
                -279.150f,95.419f,-273.327f,95.857f,-121.737f,94.633f,-111.023f,81.828f,
                79.749f,80.262f,80.315f,83.088f,149.305f,83.410f,149.479f,68.350f,
                148.599f,53.609f,125.745f,52.750f,125.284f,38.127f,148.272f,37.842f,
                147.447f,-27.373f,123.903f,-27.094f,124.120f,-43.073f,147.384f,-43.220f,
                146.988f,-126.428f,
            },
        };
        static readonly float[][] Skins={
            // T2 processor w384877902
            new float[]{
                -894.167f,170.771f,-775.181f,93.822f,-723.178f,84.266f,-724.054f,79.954f,
                -721.964f,78.614f,-703.892f,74.296f,-618.778f,89.194f,-582.101f,80.978f,
                -511.250f,35.857f,-490.781f,31.465f,-489.464f,36.992f,-434.396f,25.302f,
                -298.074f,50.038f,-298.350f,52.409f,-278.452f,55.124f,-280.050f,66.177f,
                -278.722f,114.595f,-279.389f,155.240f,-293.641f,152.760f,-300.915f,141.448f,
                -308.466f,132.286f,-320.618f,123.527f,-330.372f,119.177f,-329.977f,116.921f,
                -410.895f,101.802f,-411.317f,104.287f,-416.514f,103.452f,-417.304f,106.977f,
                -428.396f,105.750f,-428.426f,102.332f,-432.769f,102.633f,-433.756f,99.365f,
                -462.725f,105.893f,-464.334f,101.303f,-470.054f,104.598f,-466.807f,110.622f,
                -480.786f,118.966f,-482.384f,116.463f,-547.319f,157.951f,-545.942f,160.114f,
                -550.204f,161.528f,-552.525f,159.523f,-559.447f,156.967f,-574.745f,160.482f,
                -572.726f,170.593f,-589.745f,174.942f,-591.894f,163.940f,-589.442f,163.061f,
                -590.012f,159.620f,-612.112f,164.400f,-622.223f,164.165f,-623.351f,170.488f,
                -620.282f,171.547f,-620.712f,173.721f,-697.503f,160.515f,-697.912f,162.939f,
                -713.930f,160.364f,-713.297f,153.459f,-720.497f,152.346f,-749.944f,158.949f,
                -747.857f,166.321f,-766.450f,177.069f,-767.879f,174.806f,-835.679f,217.995f,
                -838.237f,213.053f,-850.448f,219.736f,-859.098f,225.855f,
            },
            // T2 vehicle drop-off w384877903
            new float[]{
                -835.679f,217.995f,-767.879f,174.806f,-766.450f,177.069f,-747.857f,166.321f,
                -749.944f,158.949f,-720.497f,152.346f,-713.297f,153.459f,-713.930f,160.364f,
                -697.912f,162.939f,-697.503f,160.515f,-620.712f,173.721f,-620.282f,171.547f,
                -623.351f,170.488f,-622.223f,164.165f,-612.112f,164.400f,-590.012f,159.620f,
                -589.442f,163.061f,-591.894f,163.940f,-589.745f,174.942f,-572.726f,170.593f,
                -574.745f,160.482f,-559.447f,156.967f,-557.099f,157.082f,-550.204f,161.528f,
                -545.942f,160.114f,-547.319f,157.951f,-482.384f,116.463f,-480.786f,118.966f,
                -466.807f,110.622f,-470.054f,104.598f,-464.334f,101.303f,-462.725f,105.893f,
                -452.885f,103.712f,-452.302f,106.242f,-442.417f,103.966f,-442.990f,101.433f,
                -433.756f,99.365f,-432.769f,102.633f,-428.426f,102.332f,-428.396f,105.750f,
                -417.304f,106.977f,-416.514f,103.452f,-411.317f,104.287f,-410.895f,101.802f,
                -335.714f,115.215f,-338.112f,131.666f,-417.589f,118.353f,-427.758f,118.067f,
                -421.707f,141.886f,-455.715f,149.726f,-461.020f,124.601f,-548.327f,179.465f,
                -573.148f,188.260f,-572.547f,192.155f,-578.429f,193.501f,-584.557f,194.492f,
                -585.585f,191.085f,-612.919f,192.404f,-712.054f,176.744f,-707.706f,199.440f,
                -742.010f,206.301f,-747.359f,183.396f,-826.599f,234.338f,
            },
            // T2 west pier
            new float[]{
                -721.964f,78.614f,-724.054f,79.954f,-723.178f,84.266f,-775.181f,93.822f,
                -785.101f,51.506f,-782.181f,50.763f,-777.306f,43.716f,-806.396f,-101.984f,
                -818.576f,-108.121f,-823.874f,-132.586f,-825.006f,-139.620f,-815.391f,-152.745f,
                -783.452f,-159.391f,-768.441f,-149.915f,-758.182f,-96.980f,-767.657f,-88.649f,
                -740.860f,36.360f,-733.689f,40.699f,-730.347f,40.190f,
            },
            // T2 east pier
            new float[]{
                -434.396f,25.302f,-489.464f,36.992f,-502.719f,-21.102f,-499.486f,-22.008f,
                -493.593f,-29.211f,-519.364f,-154.355f,-527.859f,-161.664f,-530.771f,-161.354f,
                -539.270f,-197.095f,-529.275f,-210.833f,-497.312f,-217.185f,-482.756f,-208.721f,
                -471.510f,-155.376f,-482.976f,-152.193f,-457.449f,-35.908f,-449.977f,-31.740f,
                -446.713f,-32.296f,
            },
            // T2 upper control building w384189893
            new float[]{
                -622.814f,107.208f,-613.304f,109.053f,-579.100f,101.792f,-570.962f,97.047f,
                -558.392f,116.192f,-559.406f,116.858f,-556.387f,121.882f,-566.915f,128.418f,
                -611.195f,137.501f,-625.458f,135.233f,-624.800f,130.318f,-627.180f,130.026f,
            },
            // T3 processing hall w383877066
            new float[]{
                80.315f,83.088f,141.000f,83.371f,141.000f,135.273f,139.692f,135.340f,
                140.983f,231.009f,86.082f,230.719f,86.094f,234.641f,-109.196f,237.942f,
                -111.000f,81.827f,79.749f,80.262f,
            },
            // T3 connector
            new float[]{
                -111.023f,81.828f,-111.000f,132.106f,-111.026f,130.566f,-123.113f,115.631f,
                -278.722f,114.595f,-279.150f,95.419f,-121.737f,94.633f,
            },
            // T3 approach deck w779741425
            new float[]{
                -254.098f,241.374f,-229.231f,242.299f,154.142f,237.106f,154.865f,255.774f,
                243.846f,276.276f,257.334f,283.076f,265.546f,289.447f,274.129f,299.412f,
                263.633f,307.750f,253.714f,297.596f,236.055f,288.350f,219.222f,283.711f,
                151.961f,271.147f,84.186f,272.026f,84.250f,276.014f,-109.365f,278.577f,
                -175.265f,261.026f,-189.401f,258.720f,-262.066f,259.496f,-270.473f,262.893f,
                -277.191f,268.069f,-283.103f,275.000f,-285.879f,280.983f,-287.697f,290.104f,
                -287.612f,373.697f,-286.796f,380.176f,-297.133f,379.580f,-297.684f,285.407f,
                -294.833f,273.105f,-288.946f,261.327f,-279.848f,251.716f,-271.836f,247.009f,
            },
            // T3 canopy w480959390
            new float[]{
                -111.687f,237.986f,86.094f,234.641f,85.829f,258.405f,-111.382f,259.858f,
            },
            // Garage w385453418
            new float[]{
                79.080f,515.560f,27.977f,515.564f,28.270f,493.627f,14.348f,493.509f,
                14.314f,484.680f,18.387f,484.612f,17.995f,445.227f,13.770f,445.283f,
                13.598f,436.380f,17.982f,436.357f,17.155f,396.940f,13.122f,396.997f,
                13.049f,388.423f,17.234f,388.414f,16.260f,326.625f,78.456f,326.048f,
                78.139f,355.321f,81.177f,355.287f,81.492f,364.449f,77.599f,364.509f,
                77.653f,403.380f,81.267f,403.381f,81.522f,412.840f,77.691f,412.859f,
                78.314f,451.953f,81.791f,451.961f,81.980f,460.673f,78.207f,460.883f,
            },
            // Link hall w469684368
            new float[]{
                -44.355f,342.672f,-44.222f,313.071f,78.310f,312.537f,78.456f,326.048f,
                4.649f,326.820f,4.526f,342.015f,
            },
            // Northern boarding annex w777390941
            new float[]{
                196.272f,186.869f,176.308f,187.112f,175.623f,130.869f,195.574f,130.618f,
            },
            // Annex bridge w777390940
            new float[]{
                196.192f,180.923f,196.005f,165.229f,214.651f,165.001f,214.839f,180.694f,
            },
            // T2 passenger canopy w779739924
            new float[]{
                -410.895f,101.802f,-335.714f,115.215f,-336.452f,123.325f,-412.353f,110.314f,
            },
            // T2 passenger canopy w779739925
            new float[]{
                -547.319f,157.951f,-482.384f,116.463f,-477.814f,123.620f,-542.753f,165.098f,
            },
            // T2 passenger canopy w779739926
            new float[]{
                -697.503f,160.515f,-620.712f,173.721f,-622.137f,181.992f,-698.925f,168.797f,
            },
            // T2 passenger canopy w779739927
            new float[]{
                -832.862f,215.995f,-767.879f,174.806f,-763.316f,182.012f,-828.299f,223.201f,
            },
            // T2 passenger canopy w777581756
            new float[]{
                -339.699f,155.887f,-419.615f,149.769f,-427.758f,118.067f,-417.589f,118.353f,
                -338.112f,131.666f,
            },
            // T2 passenger canopy w777581757
            new float[]{
                -535.824f,171.775f,-461.020f,124.601f,-454.132f,157.333f,-525.835f,191.340f,
            },
            // T2 passenger canopy w777581758
            new float[]{
                -712.054f,176.744f,-624.755f,190.831f,-626.014f,214.372f,-705.556f,208.432f,
            },
            // T2 passenger canopy w777581759
            new float[]{
                -739.752f,215.899f,-814.070f,252.856f,-818.529f,242.959f,-815.712f,241.980f,
                -820.705f,230.421f,-747.359f,183.396f,
            },
            // T3 west vestibule 1
            new float[]{
                145.593f,-306.671f,145.722f,-308.000f,145.722f,-290.410f,122.117f,-289.222f,
                122.023f,-305.559f,
            },
            // T3 west vestibule 2
            new float[]{
                146.613f,-225.291f,146.613f,-208.409f,122.328f,-208.072f,122.193f,-224.897f,
            },
            // T3 west vestibule 3
            new float[]{
                123.495f,-126.688f,123.299f,-143.785f,147.431f,-143.567f,147.515f,-145.000f,
                147.515f,-125.000f,146.988f,-126.428f,
            },
            // T3 west vestibule 4
            new float[]{
                147.384f,-43.220f,148.615f,-45.000f,148.615f,-25.000f,147.447f,-27.373f,
                123.903f,-27.094f,124.120f,-43.073f,
            },
            // T3 west vestibule 5
            new float[]{
                148.272f,37.842f,149.500f,36.000f,149.500f,55.000f,148.599f,53.609f,
                125.745f,52.750f,125.284f,38.127f,
            },
            // T3 east vestibule 1
            new float[]{
                193.363f,-295.226f,192.462f,-294.000f,192.462f,-313.000f,194.079f,-311.460f,
                219.403f,-311.033f,219.121f,-296.046f,
            },
            // T3 east vestibule 2
            new float[]{
                195.233f,-210.454f,195.245f,-209.000f,193.402f,-209.000f,193.402f,-227.000f,
                195.093f,-225.569f,220.304f,-224.458f,220.525f,-210.946f,
            },
            // T3 east vestibule 3
            new float[]{
                195.548f,-110.925f,194.502f,-109.000f,194.502f,-127.000f,195.918f,-125.335f,
                221.493f,-125.030f,221.249f,-111.297f,
            },
            // T3 east vestibule 4
            new float[]{
                197.201f,-20.233f,195.492f,-19.000f,195.492f,-37.000f,196.561f,-35.627f,
                221.914f,-35.174f,221.895f,-20.022f,
            },
            // T3 east vestibule 5
            new float[]{
                198.413f,87.458f,198.433f,90.000f,196.686f,90.000f,196.686f,71.000f,
                197.971f,72.724f,213.818f,73.213f,213.963f,88.060f,
            },
        };
        static readonly byte[][] Roofs={
            new byte[]{0,66,65,64,63,62,62,61,60,54,56,55,51,53,52,6,48,7,47,46,45,47,44,43,38,40,39,37,36,35,33,32,31,31,30,29,29,28,27,26,25,24,23,22,21,19,18,17,23,15,13,15,14,13,13,12,11,10,9,8,2,5,4,4,3,2,62,0,64,0,65,64,62,60,59,56,54,57,53,51,54,44,47,45,40,38,41,37,35,34,26,29,27,16,19,17,15,23,16,33,11,10,37,8,7,58,2,59,0,62,1,1,62,59,50,54,51,48,47,43,41,38,42,8,37,34,29,26,31,19,16,20,34,10,8,1,59,2,49,6,50,7,43,42,7,38,37,31,26,24,16,21,20,2,57,5,57,2,58,48,6,49,38,7,42,16,23,21,54,5,57,43,7,48,10,34,33,24,23,13,5,54,6,50,6,54,11,24,13,11,33,31,11,31,24},
            new byte[]{2,62,61,58,60,59,18,56,52,56,55,54,54,53,52,27,51,50,47,49,48,42,45,44,44,43,42,42,41,40,39,38,37,34,36,35,33,32,31,31,30,29,24,26,25,23,22,21,21,20,19,17,16,15,11,13,12,10,9,8,7,6,5,5,4,3,2,1,0,60,58,61,56,54,52,49,47,50,45,42,46,46,42,40,36,34,37,31,29,28,26,24,27,23,21,19,17,15,14,13,11,14,7,5,3,62,2,0,56,18,57,46,40,47,37,34,39,33,31,28,51,27,24,51,19,52,18,17,14,14,11,10,58,7,3,2,61,3,39,47,40,47,34,33,50,28,27,57,14,10,7,58,8,3,61,58,34,47,39,28,50,33,57,8,58,47,33,50,8,57,10,23,51,24,14,57,18,19,51,23,19,18,52},
            new byte[]{0,18,17,7,14,13,9,12,11,11,10,9,9,8,7,5,4,3,3,2,1,1,0,17,7,12,9,12,7,13,1,5,3,5,1,17,14,7,15,15,7,6,16,5,17,15,6,16,5,16,6},
            new byte[]{0,16,15,13,12,11,6,10,9,6,8,7,3,2,1,1,0,15,10,6,11,8,6,9,15,3,1,4,15,14,5,11,6,11,5,13,15,4,3,4,13,5,13,4,14},
            new byte[]{0,11,10,10,9,8,5,7,6,5,4,3,1,0,10,2,8,7,5,3,2,8,1,10,2,7,5,1,8,2},
            new byte[]{0,9,8,5,7,6,5,4,3,3,2,1,7,0,8,0,3,1,7,5,0,3,0,5},
            new byte[]{3,5,4,2,1,0,5,3,6,6,2,0,2,6,3},
            new byte[]{19,31,30,21,28,22,24,27,26,26,25,24,13,15,14,6,8,7,9,5,10,11,4,3,16,1,17,31,18,0,23,27,24,2,15,13,8,6,9,10,5,4,0,18,1,22,27,23,15,2,16,5,9,6,27,22,28,3,13,12,4,11,10,28,21,29,12,11,3,20,29,21,2,13,3,29,20,30,1,16,2,30,20,19,1,18,17,31,19,18},
            new byte[]{0,3,2,2,1,0},
            new byte[]{24,26,25,23,22,21,16,18,17,16,15,14,10,12,11,9,8,7,5,4,3,2,1,0,26,24,27,23,21,20,18,16,19,16,14,13,12,10,13,9,7,6,5,3,2,2,0,27,20,10,23,19,16,13,6,24,9,27,6,5,5,2,27,20,19,13,24,6,27,10,20,13,23,9,24,9,23,10},
            new byte[]{0,5,4,4,3,2,1,0,4,4,2,1},
            new byte[]{0,3,2,2,1,0},
            new byte[]{1,3,2,3,1,0},
            new byte[]{1,3,2,3,1,0},
            new byte[]{0,3,2,2,1,0},
            new byte[]{0,3,2,2,1,0},
            new byte[]{0,3,2,2,1,0},
            new byte[]{1,4,3,3,2,1,4,1,0},
            new byte[]{0,3,2,2,1,0},
            new byte[]{1,3,2,3,1,0},
            new byte[]{0,5,4,3,2,1,0,4,3,3,1,0},
            new byte[]{2,4,3,2,1,0,4,2,0},
            new byte[]{1,3,2,3,1,0},
            new byte[]{2,4,3,2,1,0,4,2,5,2,0,5},
            new byte[]{3,5,4,3,2,1,5,3,0,3,1,0},
            new byte[]{0,5,4,3,2,1,0,4,3,3,1,0},
            new byte[]{3,5,4,0,2,1,5,3,0,2,0,3},
            new byte[]{0,6,5,4,3,2,2,1,0,0,5,4,4,2,0},
            new byte[]{3,5,4,0,2,1,5,3,0,2,0,3},
            new byte[]{0,5,4,3,2,1,0,4,3,3,1,0},
            new byte[]{0,6,5,0,3,2,2,1,0,0,5,4,3,0,4},
        };
        // Inferred pavement below the gate heads, clipped against all measured aprons.
        static readonly float[] Service={
            -512.227f,42.415f,-515.031f,29.872f,-510.778f,25.772f,-514.680f,11.153f,
            -515.756f,-8.791f,-510.437f,-17.261f,-504.909f,-35.099f,-528.532f,-148.289f,
            -544.123f,-159.971f,-552.183f,-195.809f,-540.032f,-215.960f,-532.145f,-217.761f,
            -534.256f,-233.516f,-533.835f,-233.785f,-531.523f,-234.244f,-529.389f,-218.128f,
            -497.658f,-224.932f,-476.401f,-213.126f,-470.179f,-203.215f,-461.266f,-158.620f,
            -467.118f,-136.840f,-448.683f,-49.658f,-440.536f,-43.325f,-425.268f,-26.540f,
            -418.938f,-4.372f,-416.017f,0.269f,-411.880f,18.933f,-414.362f,37.393f,
            -429.537f,48.192f,-484.605f,59.882f,-501.970f,56.769f,-819.243f,-183.962f,
            -817.449f,-190.465f,-811.708f,-159.292f,-777.830f,-162.552f,-758.058f,-146.731f,
            -748.762f,-103.832f,-750.138f,-92.115f,-756.542f,-74.036f,-736.936f,14.093f,
            -734.850f,18.179f,-726.596f,21.832f,-713.416f,33.289f,-707.238f,53.295f,
            -702.171f,62.487f,-701.366f,63.270f,-699.143f,73.441f,-700.312f,87.487f,
            -702.293f,89.865f,-703.791f,97.369f,-718.949f,107.280f,-770.952f,116.836f,
            -787.546f,113.688f,-797.698f,100.189f,-800.949f,86.929f,-799.657f,83.777f,
            -806.282f,56.611f,-804.511f,44.508f,-797.010f,33.381f,-790.396f,26.378f,
            -813.559f,-87.265f,-829.041f,-103.033f,-835.035f,-141.807f,-821.065f,-156.676f,
            -814.668f,-158.259f,-818.486f,-178.834f,117.000f,102.000f,117.000f,56.047f,
            131.953f,56.544f,128.126f,-327.000f,224.000f,-327.000f,224.000f,-318.841f,
            217.519f,-318.792f,219.078f,-111.745f,220.601f,89.889f,220.623f,90.916f,
            222.000f,142.592f,222.000f,162.985f,222.544f,162.996f,222.648f,166.919f,
            222.711f,172.001f,222.000f,171.987f,222.000f,174.991f,222.755f,175.538f,
            222.842f,182.599f,222.961f,186.600f,222.000f,185.879f,222.000f,194.000f,
            157.000f,194.000f,157.000f,102.000f,
        };
        static readonly ushort[] ServiceFaces={
            0,30,29,26,28,27,28,25,24,5,23,22,15,18,16,18,17,16,
            12,14,13,15,12,11,11,10,9,15,8,7,5,4,3,2,1,0,
            2,29,28,25,28,26,6,22,21,7,18,15,14,12,15,15,9,8,
            24,3,2,29,2,0,23,5,24,18,7,19,9,15,11,3,24,5,
            28,24,2,19,7,20,20,7,6,22,6,5,20,6,21,33,65,64,
            64,63,62,33,61,60,56,58,57,58,56,55,55,54,53,53,52,51,
            48,50,49,48,47,46,46,45,44,43,42,41,60,35,33,33,35,34,
            65,32,31,61,64,62,58,55,59,55,53,51,44,50,48,48,46,44,
            40,43,41,61,33,64,32,65,33,38,60,59,43,55,51,43,50,44,
            55,43,40,35,60,36,36,60,37,55,40,59,50,43,51,37,60,38,
            59,40,39,38,59,39,86,88,87,86,85,84,84,83,82,81,80,79,
            79,78,77,74,89,75,72,71,70,68,67,66,82,88,86,86,84,82,
            81,79,77,89,74,68,72,70,69,68,66,89,81,88,82,75,89,76,
            73,72,69,76,88,77,77,88,81,68,73,69,88,76,89,73,68,74,
        };

        static Vector3 RampAt(int i) {return V(Ramp[i*2],-.014f,Ramp[i*2+1]);}
        static Vector3 ServiceAt(int i) {return V(Service[i*2],-.014f,Service[i*2+1]);}
        void Apron() {
            for(int i=0;i<ServiceFaces.Length;i+=3)
                Tri(ServiceAt(ServiceFaces[i]),ServiceAt(ServiceFaces[i+1]),ServiceAt(ServiceFaces[i+2]),0x94948f,43);
            if(near)ServicePaint();
            for(int i=0;i<Faces.Length;i+=3)
                Tri(RampAt(Faces[i]),RampAt(Faces[i+1]),RampAt(Faces[i+2]),0x9e9e97,43);
        }
        public static bool Covers(float east,float north) {
            if(Math.Abs(east)>990 || Math.Abs(north)>990)return false;
            Vector3 p=Rotate(P(east,north),-Spin);
            if(p.x< -896 || p.x>224 || p.z< -320 || p.z>241)return false;
            // The two atlas pivots lie in apron recesses outside the filled plan.
            if(east*east+north*north<.64f || Sq(p.x+613.97f)+Sq(p.z-21.35f)<.64f)return true;
            for(int k=0;k<Bounds.Length;k++) {
                float[] b=Bounds[k];
                int j=b.Length-2;
                bool inside=false;
                for(int i=0;i<b.Length;j=i,i+=2) {
                    if((p.z>b[i+1])!=(p.z>b[j+1]) &&
                        p.x<b[i]+(p.z-b[i+1])*(b[j]-b[i])/(b[j+1]-b[i+1]))inside=!inside;
                }
                if(inside)return true;
            }
            return false;
        }
    }
}
