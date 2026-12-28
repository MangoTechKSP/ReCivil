using System;
using UnityEngine;

namespace ReCivil
{
    // Incheon Terminal 1 and Ground Transportation Centre, South Korea.
    // Outline and passenger bridge survey © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalRKSI : Form
    {
        public const double Lat=37.4496448, Lon=126.4508598;
        const float Spin=.619591884f, Tau=6.28318530718f;
        const int Cream=0xe5e4da,Alloy=0xbcc7ca,Stone=0xc8c7bf,GlassBlue=0x45737b;
        const int Teal=0x629fa2,Aluminium=0x899bac,Blue=0x506b79,Curtain=0x4e787d,Trim=0xcdd5d4;
        const float Degree=Tau/360f;
        readonly bool near;
        readonly float cr,sr;
        TerminalRKSI(Batch target,Vector3 position,float radians,bool detail) : base(target,position,radians) {
            near=detail;
            cr=Mathf.Cos(Spin+radians);sr=Mathf.Sin(Spin+radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalRKSI(target,origin,radians,detail);
            form.Apron();
            form.Moon();
            form.GreatHall();
            form.Boarding();
            form.Hub();
            form.Frontage();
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

        static Vector3 Radial(float angle) {return P(Mathf.Sin(angle),Mathf.Cos(angle));}
        static Vector3 Orbit(float angle,float r,float y=0) {return V(-23,y,-493)+Radial(angle)*r;}
        static float Turn(float t) {return Degree*(-55.2f+109.85f*t);}
        static Vector3 Course(int pier,float t,out Vector3 outward,out float width) {
            if(pier==0) {
                float a=Turn(t);
                outward=Radial(a);width=28.2f+3.18f*S(Math.Abs(a),.72f,.963f);
                return Orbit(a,525+3.25f*a*a-2.13f*a);
            }
            Vector3 start=pier<0?P(-207.5f,23.3f):P(159.3f,22.5f);
            Vector3 end=pier<0?P(-306.6f,321.4f):P(267.5f,324.1f);
            outward=Normal(start-end);
            width=26.9f+8.1f*S(t,.663f,.691f);
            return Between(start,end,t);
        }
        static float Rise(int pier,float t,float u) {
            float e=pier==0?Math.Abs(t-.5f)*2:t;
            float camber=u*u+(Math.Abs(u)-u*u)*S(e,.93f,1);
            return 19.85f+.49f*pier*pier+2.86f*camber+1.49f*S(e,.77f,1);
        }
        static Vector3 Shape(int pier,float t,float u) {
            Vector3 n;float width;var p=Course(pier,t,out n,out width);
            return Y(p+n*(u*width),Rise(pier,t,u));
        }
        static readonly float[] Folds={-1,-.864f,-.58f,-.18f,-.118f,0,.118f,.18f,.58f,.864f,1};
        static readonly float[] SimpleFolds={-1,-.145f,.145f,1};
        void Moon() {
            for(int pier=-1;pier<=1;pier++) {
                int count=pier==0?(near?92:35):(near?30:11);
                var folds=near?Folds:SimpleFolds;
                for(int i=0;i<count;i++) {
                    float a=i/(float)count,b=(i+1f)/count;
                    for(int k=1;k<folds.Length;k++) {
                        float f=folds[k-1],g=folds[k];
                        var x=Shape(pier,a,f);var z=Shape(pier,b,f);
                        var u=Shape(pier,b,g);var v=Shape(pier,a,g);
                        bool centre=Math.Abs((f+g)*.5f)<.146f;
                        bool gutter=near && !centre && Math.Abs(f+g)<.35f;
                        int rgb=centre?0x3d6b74:gutter?0x436a6f:pier==0?0x87b4b6:Teal;
                        Top(x,z,u,v,rgb,centre?18:40);
                        if(near && (k==2 || k==5 || k==7 || k==10))
                            Ribbon(Up(x,.075f),Up(z,.075f),.31f,k==2 || k==10?Blue:Alloy);
                        if(near && (centre || i%5==0))Ribbon(Up(x,.096f),Up(v,.096f),.22f,centre?Alloy:Blue);
                    }
                    Vector3 n,m;float w;
                    Course(pier,a,out n,out w);Course(pier,b,out m,out w);
                    for(int s=-1;s<=1;s+=2) {
                        if(pier==0 && s>0 && ((a>.296f && b<.343f)||(a>.655f && b<.701f)))continue;
                        var x=Shape(pier,a,s);var z=Shape(pier,b,s);
                        Airwall(x,z,n*s,m*s,i%2==0);
                        if(near && i%3==0) {
                            var vent=Shape(pier,a,.72f*s);
                            Tube(vent,Up(vent,.88f),.48f,Cream,6);
                            Ribbon(Up(vent,.94f)-P(.46f,0),Up(vent,.94f)+P(.46f,0),.96f,Alloy);
                        }
                    }
                }
                Cap(pier,1);
                if(pier==0)Cap(pier,0);
                if(near) {
                    if(pier==0)for(int j=0;j<19;j++)Rig(pier,(j+.5f)/19);
                    else Rig(pier,.95f);
                }
            }
        }
        void Airwall(Vector3 a,Vector3 b,Vector3 n,Vector3 m,bool post) {
            Vector3 normal=(n+m).normalized;
            var u=Up(a,-.78f);var v=Up(b,-.78f);
            var x=Up(a-n*2.3f,-1.8f);var z=Up(b-m*2.3f,-1.8f);
            var f=Y(x-n*2.55f,10.26f);var g=Y(z-m*2.55f,10.26f);
            Wall(a,b,v,u,normal,Trim,42);
            Wall(x,z,g,f,normal,0x407174,18);
            Wall(f,g,Y(g,-.34f),Y(f,-.34f),normal,0xc8c9bd,43);
            if(!near)return;
            Wall(u,v,z,x,-Vector3.up,Alloy);
            for(int j=0;j<3;j++) {
                var low=Y(f+n*.09f,2.7f+3.34f*j);
                var high=Y(g+m*.09f,2.7f+3.34f*j);
                Wall(low,high,Up(high,1.18f),Up(low,1.18f),normal,Blue,16);
                var d=Flat(g-f).normalized;
                for(int l=0;l<(post?2:1);l++) {
                    var foot=Between(low,high,l*.5f)+normal*.085f;
                    Wall(foot-d*.29f,foot+d*.29f,Up(foot+d*.29f,1.25f),Up(foot-d*.29f,1.25f),normal,Stone);
                }
                var p=Between(f,x,(j+1f)*.25f)+n*.135f;var q=Between(g,z,(j+1f)*.25f)+m*.135f;
                Wall(p,q,Up(q,.17f),Up(p,.17f),normal,Alloy,41);
            }
            int cols=Math.Max(1,(int)Math.Round(Flat(a-b).magnitude/2.45f));
            for(int j=0;j<cols;j++) {
                float t=j/(float)cols;var e=Flat(a-b).normalized*.085f;
                var h=Between(x+n*.1f,z+m*.1f,t);var k=Between(f+n*.1f,g+m*.1f,t);
                Wall(h-e,h+e,k+e,k-e,normal,0x8ca6a5,41);
            }
            if(post) {
                var baseA=Y(f+n*1.07f,-.55f);
                Tube(baseA,x+n*.33f,.51f,Cream,6);
                Tube(Y(baseA,10),x+n*2.15f,.21f,Trim);
            }
        }
        void Cap(int pier,int end) {
            Vector3 n;float w;var p=Course(pier,end,out n,out w);
            var dir=pier==0?Normal(n)*(end==1?-1:1):Normal(n);
            int steps=near?16:7;
            var high=Rise(pier,end,1);
            var tip=Y(p,Rise(pier,end,0));
            for(int i=0;i<steps;i++) {
                float a=i*Tau*.5f/steps,b=(i+1)*Tau*.5f/steps;
                var m=n*Mathf.Cos(a)+dir*Mathf.Sin(a);
                var k=n*Mathf.Cos(b)+dir*Mathf.Sin(b);
                var x=Y(p+m*w,high);var z=Y(p+k*w,high);
                Tri(tip,x,z,pier==0?0x87b4b6:Teal,40);
                Airwall(x,z,m,k,i%3==0);
                if(near) {
                    var f=Up(Between(tip,x,.864f),.082f);var g=Up(Between(tip,z,.864f),.082f);
                    Ribbon(f,g,.39f,Blue);
                }
            }
        }
        void Rig(int pier,float t) {
            // Cable-stayed roof pairs in the longitudinal gallery. Four white
            // posts form a narrow rectangle bridged by transverse spreaders.
            float dt=pier==0?.0145f:.022f;
            var a=Up(Shape(pier,t-dt,-.29f),10.62f);var b=Up(Shape(pier,t+dt,-.29f),10.62f);
            var c=Up(Shape(pier,t+dt,.29f),10.62f);var d=Up(Shape(pier,t-dt,.29f),10.62f);
            Tube(a,b,.23f,Cream);Tube(b,c,.21f,Cream);Tube(c,d,.23f,Cream);Tube(d,a,.21f,Cream);
            for(int i=-1;i<=1;i+=2)for(int s=-1;s<=1;s+=2) {
                var f=Shape(pier,t+dt*i,.29f*s);
                var u=Up(f,10.62f);Tube(f,Up(u,.72f),.31f,Cream,5);
                Tube(u,Shape(pier,t+dt*i,.91f*s),.107f,Alloy);
                Tube(u,Shape(pier,t+dt*1.77f*i,.85f*s),.091f,Alloy);
                Tube(u,Shape(pier,t-dt*i,.66f*s),.081f,Alloy);
            }
        }

        static float EntryAngle(float t) {return Degree*(-43.42f+t*87.39f);}
        static float HallRise(float t,float u) {
            float x=Math.Abs(t-.5f);
            float h=1.6f*(1-S(x,.03f,.087f));
            return 23.45f+h+7.96f*(1-Sq(u*2-1));
        }
        static Vector3 Vault(float t,float u) {
            float a=EntryAngle(t);
            return Orbit(a,393.52f+104.72f*u+3*Sq(a),HallRise(t,u));
        }
        void GreatHall() {
            int n=near?84:21;
            int width=near?16:5;
            for(int i=0;i<n;i++) {
                float t=i/(float)n,f=(i+1f)/n;
                for(int k=0;k<width;k++) {
                    float s=k/(float)width,r=(k+1f)/width;
                    var a=Vault(t,s);var b=Vault(f,s);var c=Vault(f,r);var d=Vault(t,r);
                    int rgb=i%(near?12:3)<(near?6:2)?0x8c9eaf:0x899bac;
                    Top(a,b,c,d,rgb,40);
                    if(!near)continue;
                    if(i%6==3 && k>=5 && k<=13) {
                        var p=Up(a,.15f);var q=Up(d,.15f);
                        Ribbon(p,q,5.48f,0x435e70,18);
                        var cross=Flat(b-a).normalized;
                        for(int side=-1;side<=1;side+=2) {
                            var edge=cross*(2.74f*side);
                            Ribbon(Up(p+edge,.075f),Up(q+edge,.075f),.37f,Trim);
                        }
                        Ribbon(Up(p,.091f),Up(q,.091f),.21f,Cream);
                        Ribbon(Up(p-cross*2.62f,.112f),Up(p+cross*2.62f,.112f),.21f,Alloy);
                    }
                    if(i%6==0) {
                        var p=Up(a,.18f);var q=Up(d,.18f);
                        Ribbon(p,q,.95f,0x5e7581);
                        Ribbon(Up(p,.075f),Up(q,.075f),.34f,Cream);
                    } else if(i%2==0)Ribbon(Up(a,.12f),Up(d,.12f),.125f,0x6c8394);
                    if(k%4==0)Ribbon(Up(a,.079f),Up(b,.079f),.25f,0x8194a2);
                }
                var na=-Radial(EntryAngle(t));var nb=-Radial(EntryAngle(f));
                var x=Vault(t,0);var z=Vault(f,0);
                var n0=(na+nb).normalized;
                var p0=Up(x,-1.13f);var p1=Up(z,-1.13f);
                var g=Up(p0-na*5.65f,-1.29f);var h=Up(p1-nb*5.65f,-1.29f);
                var k0=Y(g-na*1.78f,-.54f);var k1=Y(h-nb*1.78f,-.54f);
                Wall(x,z,p1,p0,n0,Cream);
                Wall(p0,p1,h,g,-Vector3.up,Alloy);
                Wall(g,h,k1,k0,n0,0x487a7f,18);
                var rear=Vault(t,1);var other=Vault(f,1);
                Wall(rear,other,Up(other,-4),Up(rear,-4),-n0,Curtain,16);
                if(!near)continue;
                for(int k=0;k<3;k++) {
                    var baseA=Between(k0,g,k/3f)+na*.13f;var baseB=Between(k1,h,k/3f)+nb*.13f;
                    float ht=k==0?4.65f:.65f;
                    Wall(baseA,baseB,Up(baseB,ht),Up(baseA,ht),n0,k==0?Stone:Alloy,43);
                    var post=Between(k0,k1,k/3f)+n0*.19f;
                    var head=Between(g,h,k/3f)+n0*.19f;
                    var strut=Flat(z-x).normalized*.113f;
                    Wall(post-strut,post+strut,head+strut,head-strut,n0,Trim,41);
                }
                if(i%2==0)Tube(k0+na*1.1f,Up(g+na*.87f,.46f),.32f,Cream,5);
                if(i%6==3) {
                    var vent=Vault(t,.23f);
                    Tube(vent,Up(vent,1.42f),.86f,Alloy,8);
                    Ribbon(Up(vent,1.43f)-P(.92f,0),Up(vent,1.43f)+P(.92f,0),1.9f,Cream);
                }
            }
            Gable(0,width);Gable(1,width);
        }
        void Gable(int which,int count) {
            float a=EntryAngle(which);
            var normal=Normal(Radial(a))*(which==1?-1:1);
            for(int i=0;i<count;i++) {
                var x=Vault(which,i/(float)count);var z=Vault(which,(i+1f)/count);
                var p=Up(x,-1);var q=Up(z,-1);
                var u=p-normal*2.48f;var v=q-normal*2.48f;
                Wall(x,z,q,p,normal,Cream);Wall(p,q,v,u,-Vector3.up,Trim);
                Wall(u,v,Y(v,11),Y(u,11),normal,0x49737e,18);
                Wall(Y(u,11),Y(v,11),Y(v,-.4f),Y(u,-.4f),normal,Stone,43);
                if(!near)continue;
                var g=u+normal*.18f;var h=v+normal*.18f;
                for(int j=0;j<4;j++) {
                    float r=11+j*2.94f;
                    var y=Y(g,r);var b=Y(h,r);
                    Wall(y,b,Up(b,.22f),Up(y,.22f),normal,Trim,41);
                }
                for(int k=0;k<3;k++) {
                    var point=Between(g,h,k/3f);
                    var tangent=Radial(a)*.086f;
                    Wall(point-tangent,point+tangent,Y(point+tangent,11),Y(point-tangent,11),normal,Trim,41);
                }
                for(int k=0;k<2;k++) {
                    var y=Y(g,1.5f+4.8f*k);var b=Y(h,1.5f+4.8f*k);
                    var inside=Radial(a)*.36f;
                    Wall(y+inside,b-inside,Up(b-inside,2.16f),Up(y+inside,2.16f),normal,Curtain,16);
                }
                if(i%3==0)Tube(Y(g,-.4f),g,.38f,Cream,5);
            }
        }

        // Farrells' transport hall narrows from the terminal-facing span to
        // the airport railway throat. The ridge is offset from the midpoint.
        static readonly float[] ShellWidth={85.28f,81.47f,74.7f,66.85f,59.67f,57.85f,51.7f,43.2f,31.8f,37.9f,38.2f};
        static readonly float[] LanternWidth={.72f,9.9f,16.97f,16.15f,15.68f,15,14,12.9f,10.55f,8.17f,.81f};
        static float Profile(float[] values,float t) {
            int j=Mathf.Clamp((int)(10*t),0,9);
            return values[j]+(values[j+1]-values[j])*(10*t-j);
        }
        static Vector3 Shell(float x,float t) {
            float y=30.95f+6.4f*Mathf.Sin(t*Tau*.75f)-5.15f*t;
            float side=8.4f+12.2f*Mathf.Sin((.17f+.71f*t)*Tau*.5f)-6.2f*t;
            float h=y-(y-side)*Sq(x)-2.36f*Sq(x)*S(t,.84f,1);
            float w=Profile(ShellWidth,t);
            float z=202.36f+170.55f*t+19.92f*(1-Sq(x))*Sq(Sq(1-t))-8.6f*Sq(x)*S(t,.875f,1);
            return V(-23.64f+x*w-1.47f*S(t,.21f,.57f)*(1-S(t,.84f,1)),h,-z);
        }
        void Hub() {
            int length=near?39:9,width=near?32:12;
            for(int i=0;i<length;i++) {
                float t=i/(float)length,u=(i+1f)/length;
                for(int j=0;j<width;j++) {
                    float x=j*2f/width-1,z=(j+1)*2f/width-1;
                    var a=Shell(x,t);var b=Shell(x,u);var c=Shell(z,u);var d=Shell(z,t);
                    float breadth=.79f-.58f*S(t,0,.58f);
                    bool pane=t<.54f && Math.Abs((x+z)*.5f)<breadth && (!near || (i+1)%4!=0);
                    int col=pane?0x66939f:((i+j)%2==0?0x849db9:0x819ab6);
                    Top(a,b,c,d,col,pane?18:42);
                    if(near) {
                        if(j%2==0 || pane)Ribbon(Up(a,.092f),Up(b,.092f),.19f,pane?Blue:0x708ba3);
                        Ribbon(Up(a,.09f),Up(d,.09f),pane?.26f:.117f,pane?0x78929b:0x7189a0);
                        if(!pane)Ribbon(Up(a,.073f),Up(c,.073f),.13f,0x768da6);
                    }
                    if(i==0)Portal(a,d,P(0,1),j%3==1);
                    if(i==length-1)Portal(b,c,P(0,-1),j%3==1);
                }
                for(int side=-1;side<=1;side+=2)
                    Portal(Shell(side,t),Shell(side,u),P(side,0),i%3==0);
            }
            Foil();
            for(int s=-1;s<=1;s+=2) {
                Passage(s);
                GalleryRoof(s);
            }
        }
        void Portal(Vector3 a,Vector3 b,Vector3 n,bool column) {
            var u=Up(a,-.92f);var v=Up(b,-.92f);
            var x=Y(a-n*1.84f,-.33f);var z=Y(b-n*1.84f,-.33f);
            Wall(a,b,v,u,n,Trim);Wall(u,v,z,x,n,0x4d7581,18);
            if(!near)return;
            var tangent=Flat(a-b).normalized*.095f;
            var p=x+n*.15f;var q=z+n*.15f;
            var head=u+n*.15f;var end=v+n*.15f;
            Wall(p-tangent,p+tangent,head+tangent,head-tangent,n,Trim,41);
            for(int i=1;i<5;i++) {
                var j=Between(p,head,i*.2f);var k=Between(q,end,i*.2f);
                Wall(j,k,Up(k,.22f),Up(j,.22f),n,Alloy,41);
            }
            if(column)Tube(p+n*.31f,u+n*.14f,.26f,Trim,5);
        }
        static Vector3 Winglet(float a,float t,float side) {
            float x=Mathf.Cos(a)*t,z=Mathf.Sin(a)*t;
            return V(-23.64f+x*30.4f,43.4f+1.6f*x*x+1.35f*z+side*3.41f*(1-t*t),-302+z*17.3f);
        }
        void Foil() {
            // The hovering ventilation foil has a lenticular section and a
            // glazed belt surrounded by stainless steel, on four splayed legs.
            int segments=near?42:14;
            for(int k=0;k<segments;k++) {
                float a=k*Tau/segments,b=(k+1)*Tau/segments;
                if(near) {
                    var rim=Winglet(a,1,1);var end=Winglet(b,1,1);
                    Tube(rim,end,.16f,Trim);
                    var l=Winglet(a,.65f,-1);var q=Winglet(b,.65f,-1);
                    var x=Winglet(a,.875f,-1);
                    Tube(Up(l,-.08f),Up(x,-.06f),.16f,Alloy);
                    Tube(Up(q,-.09f),Up(x,-.07f),.127f,0x808f99);
                }
                for(int j=-1;j<=1;j+=2) {
                    int layers=near?5:2;
                    var p=Winglet(a,0,j);
                    var u=Winglet(a,1f/layers,j);var v=Winglet(b,1f/layers,j);
                    if(j>0)Tri(p,u,v,Alloy,41);else m.Tri(At(p),At(u),At(v),0x526673,41);
                    for(int i=1;i<layers;i++) {
                        float r=(i+1f)/layers;
                        var x=Winglet(a,r,j);var z=Winglet(b,r,j);
                        bool glass=i==layers-2 && Math.Abs(Mathf.Cos(a))>.3f;
                        Wall(u,v,z,x,Vector3.up*j,glass?0x668992:j==1?0xcad5d7:0xa4b3b7,glass?18:41);
                        if(near && j==1)Ribbon(Up(u,.075f),Up(x,.075f),.18f,0xa2afb5);
                        u=x;v=z;
                    }
                }
            }
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2) {
                var a=V(-23.64f+i*9.4f,28.95f,-302+4.1f*j);
                var b=V(-23.64f+i*15.5f,42.4f+1.06f*j,-302+6.4f*j);
                Tube(a,b,2.28f,Alloy,near?10:5);
                if(near)Tube(Between(a,b,.71f),b,2.85f,Trim,10);
            }
        }
        static Vector3 PassagePoint(int s,float t) {
            float x=52+211*t;
            return V(-23.6f+s*x,13.74f-1.83f*t,-282.92f-20.29f*t*t-3.32f*t);
        }
        void Passage(int s) {
            int n=near?24:6;
            for(int i=0;i<n;i++) {
                float t=i/(float)n,f=(i+1f)/n;
                var a=PassagePoint(s,t);var b=PassagePoint(s,f);
                float wa=9.36f+1.12f*S(t,.1f,.33f)-6.85f*S(t,.90f,1);
                float wb=9.36f+1.12f*S(f,.1f,.33f)-6.85f*S(f,.90f,1);
                Top(a-P(0,wa),b-P(0,wb),b+P(0,wb),a+P(0,wa),Aluminium,40);
                for(int j=-1;j<=1;j+=2) {
                    var n0=P(0,j);
                    var x=a+n0*wa;var z=b+n0*wb;
                    Wall(x,z,Up(z,-.84f),Up(x,-.84f),n0,Trim);
                    var u=Up(x-n0*1.73f,-.84f);var v=Up(z-n0*1.73f,-.84f);
                    Wall(u,v,Y(v,-.23f),Y(u,-.23f),n0,0x587d84,18);
                    if(!near)continue;
                    Wall(x,z,v,u,-Vector3.up,Trim);
                    for(int k=0;k<3;k++) {
                        var p=Between(u,v,k/3f)+n0*.18f;
                        var d=P(.084f,0);
                        Wall(p-d,p+d,Y(p+d,0),Y(p-d,0),n0,Alloy,41);
                        var g=Y(u+n0*.17f,3.2f+3.27f*k);var h=Y(v+n0*.17f,3.2f+3.27f*k);
                        Wall(g,h,Up(h,k==1?.72f:.21f),Up(g,k==1?.72f:.21f),n0,Trim,41);
                    }
                    if(i%2==0)Tube(Y(u,-.2f),u,.24f,Alloy);
                }
                if(i==n-1)Wall(b-P(0,wb),b+P(0,wb),Y(b+P(0,wb),-.24f),Y(b-P(0,wb),-.24f),P(s,0),Curtain,18);
            }
        }
        static Vector3 Lantern(int s,float t,float a) {
            float x=(s==1?52.64f:54)+(s==1?110.73f:108.3f)*t;
            float scale=Profile(LanternWidth,t)+(s==1?1.02f:-.77f)*Mathf.Sin(Tau*t*.5f);
            float q=(s==1?315.62f:314.5f)-2.4f*Sq(t)+1.25f*(1-S(t,.11f,.22f));
            return V(-23.6f+s*x,.46f+9.52f*Mathf.Sqrt(scale/17)*Mathf.Cos(a),-q+scale*Mathf.Sin(a));
        }
        void GalleryRoof(int s) {
            int length=near?18:5,count=near?12:5;
            for(int i=0;i<length;i++) {
                float t=i/(float)length,r=(i+1f)/length;
                for(int k=0;k<count;k++) {
                    float a=Tau*(k*.5f/count-.25f),b=Tau*((k+1)*.5f/count-.25f);
                    var p=Lantern(s,t,a);var q=Lantern(s,r,a);
                    var u=Lantern(s,t,b);var v=Lantern(s,r,b);
                    Top(p,q,v,u,0x688f99,18);
                    if(near) {
                        if(i%3==0)Tube(p,u,.093f,Alloy);
                        else Ribbon(Up(p,.09f),Up(u,.09f),.17f,Trim);
                        Ribbon(Up(p,.09f),Up(q,.09f),.17f,0x527883);
                    }
                    if(i==0)Wall(p,u,Y(u,.12f),Y(p,.12f),P(-s,0),Curtain,18);
                    if(i==length-1)Wall(q,v,Y(v,.12f),Y(q,.12f),P(s,0),Curtain,18);
                }
            }
        }

        static Vector3 Curb(float t,float off=0) {
            float a=EntryAngle(t);
            return Orbit(a,369.1f+off+2.3f*Sq(a),11.92f);
        }
        const int CurbSections=84;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            for(int i=0;i<CurbSections;i++) {
                float a=i/(float)CurbSections,b=(i+1f)/CurbSections;
                deck.Quad(Rotate(Curb(a,-11.1f),Spin),Rotate(Curb(b,-11.1f),Spin),
                    Rotate(Curb(b,30),Spin),Rotate(Curb(a,30),Spin));
            }
            for(int side=-1;side<=1;side+=2) {
                float t=side==1?1:0;
                var start=Curb(t,2.7f);
                var direction=Normal(Radial(EntryAngle(t)))*-side;
                for(int i=0;i<8;i++){
                    var a=Y(start+direction*(i*36),11.92f-11.75f*S(i,0,8));
                    var b=Y(start+direction*((i+1)*36),11.92f-11.75f*S(i+1,0,8));
                    deck.Span(Rotate(a,Spin),Rotate(b,Spin),27.8f);
                }
            }
            return deck.Graded(origin,RoadFloor.Levels.Second);
        }
        void Frontage() {
            int n=near?CurbSections:22;
            for(int k=0;k<n;k++) {
                float a=k/(float)n,b=(k+1f)/n;
                var x=Curb(a,30);var z=Curb(b,30);
                var u=Curb(a,-11.1f);var v=Curb(b,-11.1f);
                var na=Radial(EntryAngle(a));var nb=Radial(EntryAngle(b));
                Top(u,v,z,x,0x555c60,43);
                Wall(u,v,Up(v,-1.29f),Up(u,-1.29f),-na,Stone,43);
                if(near)Wall(Up(u,-1.29f),Up(v,-1.29f),Up(z,-1.29f),Up(x,-1.29f),-Vector3.up,0xadb6b3,43);
                var l=Curb(a,16.8f);var r=Curb(b,16.8f);
                Top(Up(l,.21f),Up(r,.21f),Up(z,.21f),Up(x,.21f),0xc7c7ba,43);
                Wall(l,r,Up(r,.21f),Up(l,.21f),-na,Trim,43);
                for(int j=-1;j<=1;j+=2) {
                    float g=j<0?-7.22f:19.86f;
                    var m=Up(Curb(a,g),6.4f);var p=Up(Curb(b,g),6.4f);
                    float w=j<0?3.74f:5.14f;
                    var e=m-na*w;var f=p-nb*w;var h=m+na*w;var i=p+nb*w;
                    Top(e,f,i,h,0x509297,18);
                    Wall(e,f,Up(f,-.39f),Up(e,-.39f),-na,Trim,41);
                    Wall(h,i,Up(i,-.39f),Up(h,-.39f),na,Trim,41);
                    if(!near)continue;
                    Ribbon(Up(m,.061f),Up(p,.061f),.24f,Cream);
                    Ribbon(Up(e,.106f),Up(h,.106f),.32f,Alloy);
                    if(k%2==0) {
                        Tube(Y(m,11.91f),m,.25f,Cream,6);
                        Tube(Up(m,-2.63f),h,.17f,Cream);
                        Tube(Up(m,-2.63f),e,.17f,Cream);
                    }
                }
                if(!near)continue;
                var rail=Up(u,.94f);var tip=Up(v,.94f);
                Wall(u,v,tip,rail,-na,0xafb8b6,43);
                Wall(u,v,tip,rail,na,0xafb8b6,43);
                Ribbon(Up(rail,.13f),Up(tip,.13f),.44f,Trim);
                var a0=Up(Curb(a,-5.14f),.25f);var b0=Up(Curb(b,-5.14f),.25f);
                Top(a0,b0,Up(v,.25f),Up(u,.25f),0xaaa998,43);
                Wall(a0,b0,Up(b0,-.25f),Up(a0,-.25f),na,Trim,43);
                for(int j=0;j<5;j++) {
                    var m=Up(Curb(a,-2.94f+j*4.18f),.066f);
                    var p=Up(Curb(b,-2.94f+j*4.18f),.066f);
                    Ribbon(m,Between(m,p,k%2==0?.61f:.9f),.165f,Cream);
                }
                for(int s=0;s<3;s++) {
                    var bollard=Between(l,r,(s+.5f)/3)+na*.95f;
                    Tube(bollard,Up(bollard,1.15f),.137f,0x808d91,5);
                }
                if(k%3==0) {
                    // Five over-road stations move clear of the foot tunnels.
                    float shift=(k==12 || k==57)?-1.25f:(k==27 || k==42 || k==72)?1.25f:0;
                    float point=(k+shift)/n;
                    var axis=Radial(EntryAngle(point));
                    var m=Curb(point,-4.1f);
                    Tube(Y(m,-.34f),Up(m,-1.29f),.79f,Stone,7);
                    var p=m+axis*23.4f;
                    Tube(Y(p,-.34f),Up(p,-1.29f),.79f,Stone,7);
                    Tube(Up(m-axis*4,-1.11f),Up(p+axis*5,-1.11f),.78f,Stone);
                    Arch(a);
                }
                if(k%6==3) {
                    for(int j=0;j<7;j++) {
                        float t=a+(b-a)*(.1f+j*.126f);
                        Ribbon(Up(Curb(t,-3.75f),.11f),Up(Curb(t,16.81f),.11f),.63f,Cream);
                    }
                    Door(Curb(a,27.8f),na);
                }
            }
            for(int s=-1;s<=1;s+=2) {
                RampDown(s);
                Garden(s);
                var gate=P(-23+112*s,-112);var corner=P(-23+96*s,-172);
                Skywalk(gate,corner,5.2f);Skywalk(corner,P(-23+59*s,-196),5.2f);
                Skywalk(P(-23+59*s,-196),P(-23,-206),5.2f);
                Skywalk(P(-23+199*s,-147),P(-23+155*s,-230),5.12f);
                Shelter(P(-23+155*s,-230),s);
            }
            Skywalk(P(-23,-96),P(-23,-226),6.4f);
        }
        void Arch(float t) {
            // Laminated pedestrian canopy arches are visible along the curb.
            var n=Radial(EntryAngle(t));var d=Normal(n)*.89f;
            var p=Up(Curb(t,-8.14f),6.25f);
            for(int k=1;k<=8;k++) {
                float u=k*.125f;
                var q=Up(Curb(t,-8.14f+29.9f*u),6.25f+5.21f*(1-Sq(u*2-1)));
                var a=Up(p,-.77f);var b=Up(q,-.77f);
                Top(p-d,q-d,q+d,p+d,Alloy,41);
                Wall(a-d,b-d,b+d,a+d,-Vector3.up,Trim,41);
                for(int j=-1;j<=1;j+=2) {
                    var f=d*j;
                    Wall(p+f,q+f,b+f,a+f,d*j,Trim,41);
                }
                Tube(a-d,a+d,.12f,0x7c8b8c);
                p=q;
            }
        }
        void Door(Vector3 p,Vector3 n) {
            var e=Normal(n);var u=Up(p-e*4.6f,.2f);var v=Up(p+e*4.6f,.2f);
            var x=Up(u,4.35f);var z=Up(v,4.35f);
            Top(x-n*.71f,z-n*.71f,z+n*5.57f,x+n*5.57f,Alloy,41);
            Wall(u,v,z,x,-n,0x376d77,18);
            Wall(u,u+n*6,x+n*6,x,-e,Curtain,18);
            Wall(v,v+n*6,z+n*6,z,e,Curtain,18);
            for(int j=0;j<=5;j++) {
                var a=Between(u,v,j*.2f)-n*.14f;
                Tube(a,Up(a,4.32f),.108f,Trim);
            }
            Wall(Up(u,3.44f)-n*.24f,Up(v,3.44f)-n*.24f,z-n*.24f,x-n*.24f,-n,0x1f5467,42);
            var m=Up(p-n*3.88f,4.11f);
            Tube(m,Up(m,2.35f),.11f,Alloy);
            var w=Up(m,-1.35f);
            Wall(m-e*.87f,m+e*.87f,w+e*.87f,w-e*.87f,-n,0xdba852,42);
            Wall(m-e*.87f,m+e*.87f,w+e*.87f,w-e*.87f,n,0xb78438,42);
        }
        void RampDown(int side) {
            float t=side==1?1:0;
            var start=Curb(t,2.7f);
            var direction=Normal(Radial(EntryAngle(t)))*-side;
            for(int i=0;i<8;i++) {
                var a=Y(start+direction*(i*36),11.92f-11.75f*S(i,0,8));
                var b=Y(start+direction*((i+1)*36),11.92f-11.75f*S(i+1,0,8));
                Ribbon(a,b,27.8f,0x545c5f,43);
                var n=Normal(direction);
                for(int s=-1;s<=1;s+=2) {
                    var u=a+n*(s*13.9f);var v=b+n*(s*13.9f);
                    Wall(Up(u,.68f),Up(v,.68f),Up(v,-1.21f),Up(u,-1.21f),s*n,Stone,43);
                    if(near)Ribbon(Up(u,.73f),Up(v,.73f),.66f,Cream);
                }
                if(!near)continue;
                if(i<7)Tube(Y(a,-.45f),Up(a,-.39f),.91f,Stone,6);
                for(int j=-2;j<=2;j++)Ribbon(Up(a+n*4.65f*j,.08f),Up(b+n*4.65f*j,.08f),.18f,Trim);
            }
        }
        void Skywalk(Vector3 a,Vector3 b,float r) {
            // The real footways pass beneath the raised departure road.
            var n=Normal(b-a);
            var p=Y(a,5.6f);var q=Y(b,5.6f);
            var d=(b-a).normalized;
            p-=d*1.38f;q+=d*1.38f;
            int steps=near?9:3;
            for(int i=0;i<steps;i++) {
                float f=i*Tau*.5f/steps,t=(i+1)*Tau*.5f/steps;
                var u=n*(r*Mathf.Cos(f))+Vector3.up*(4.46f*Mathf.Sin(f));
                var v=n*(r*Mathf.Cos(t))+Vector3.up*(4.46f*Mathf.Sin(t));
                Top(p+u,q+u,q+v,p+v,0x72949f,18);
                if(!near)continue;
                Tube(p+u,q+u,.108f,Trim);
                int count=Math.Max(2,(int)Math.Round((q-p).magnitude/7.8f));
                for(int j=0;j<count;j++) {
                    var x=Between(p,q,(j+.5f)/count);var z=d*.117f;
                    var h=x+u*1.025f;var k=x+v*1.025f;
                    Top(h-z,h+z,k+z,k-z,Alloy,41);
                }
            }
            Wall(p-n*r,q-n*r,q+n*r,p+n*r,-Vector3.up,Stone,43);
            if(near)Tube(Y(a,-.22f),p,.66f,Alloy,5);
        }
        void Shelter(Vector3 p,int s) {
            var n=P(.39f*s,.91f);var t=Normal(n);
            var a=Y(p-t*10.1f,10.3f);var b=Y(p+t*10.1f,10.3f);
            Top(a-n*5,b-n*5,b+n*5,a+n*5,Aluminium,42);
            for(int j=-1;j<=1;j+=2) {
                var d=n*5*j;
                Wall(a+d,b+d,Y(b+d,-.21f),Y(a+d,-.21f),n*j,Curtain,16);
                if(near)Tube(Y(a+d,0),a+d,.27f,Trim);
                var x=Between(a,b,(j+1)*.5f);
                Wall(x-n*5,x+n*5,Y(x+n*5,-.21f),Y(x-n*5,-.21f),t*j,Curtain,16);
            }
        }
        void Garden(int s) {
            var a=V(-23+s*45,.13f,-341);var b=V(-23+s*168,.13f,-346);
            var c=V(-23+s*185,.13f,-375);var d=V(-23+s*53,.13f,-370);
            Top(a,b,c,d,0x668749,35);
            if(!near)return;
            var start=Between(a,d,.44f);var end=Between(b,c,.44f);
            for(int i=0;i<18;i++) {
                var p=Between(start,end,i/18f)+P(0,4*Mathf.Sin(Tau*i/12));
                var q=Between(start,end,(i+1f)/18)+P(0,4*Mathf.Sin(Tau*(i+1)/12));
                Ribbon(Up(p,.08f),Up(q,.08f),3.46f,0xc5c1ac,43);
                if(i%3==0) {
                    var m=Up(p-P(0,6),-.13f);var f=Up(m,3.6f);
                    Tube(m,f,.116f,Alloy,5);
                    Tube(Up(f,-.21f),f,.76f,Cream,7);
                }
                var tree=Between(a,b,(i+.32f)/18)-P(0,3.3f);
                var top=Up(tree,3.3f+(i%3)*.61f);
                Tube(tree,top,.211f,0x675444);
                for(int k=0;k<6;k++) {
                    float angle=i*.52f;
                    var x=top+Polar(2.16f,0,angle+Tau*k/6);
                    var y=top+Polar(2.16f,0,angle+Tau*(k+1)/6);
                    var crest=Up(top,1.95f)+P(.46f*Mathf.Cos(angle),.39f*Mathf.Sin(angle));
                    var p0=Up(Between(x,crest,.33f),.74f);
                    var p1=Up(Between(y,crest,.33f),.74f);
                    Top(x,y,p1,p0,i%3==1?0x54753e:0x466844,35);
                    Tri(crest,p0,p1,0x5d8147,35);
                    m.Tri(At(Up(top,-1.42f)),At(x),At(y),0x334e36,35);
                }
            }
        }

        void Boarding() {
            // The measured graph is shared across both piers and the crescent. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                int mask=(int)Gates[k+4];
                bool root=(mask&1)!=0,arm=(mask&2)!=0,branch=(mask&4)!=0;
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var axis=(b-a).normalized;var side=Normal(axis);
                var width=side*(arm?1.67f:4.13f);
                float h=arm?8.48f:13.24f,lo=arm?4.95f:5.29f;
                var u=Y(a-axis*(root?13.8f:1.4f),h);var v=Y(b+axis*(arm?.27f:1.45f),h);
                if(!near) {
                    Top(u+width,v+width,v-width,u-width,Alloy,41);
                    for(int s=-1;s<=1;s+=2) {
                        Vector3 x=u+s*width,z=v+s*width;
                        Wall(x,z,Y(z,lo),Y(x,lo),s*side,GlassBlue,16);
                    }
                    continue;
                }
                var ridgeA=Up(u,arm?.22f:.57f);var ridgeB=Up(v,arm?.22f:.57f);
                for(int s=-1;s<=1;s+=2) {
                    Vector3 x=u+s*width,z=v+s*width,n=side*s;
                    Top(x,z,ridgeB,ridgeA,arm?0xd2d4cf:0x8daaaa,40);
                    Wall(x,z,Y(z,lo),Y(x,lo),n,arm?0x809091:0x3d6366,16);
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
                    var lower=Y(x+n*.066f,9.03f);var upper=Y(z+n*.066f,9.03f);
                    Wall(lower,upper,Up(upper,.36f),Up(lower,.36f),n,0xb8c4c0,41);
                    for(int j=0;j<bays;j++) {
                        var p=Between(x,z,j/(float)bays);var l=Between(x,z,(j+1f)/bays);
                        var foot=Y(p,lo+.4f);var high=Up(l,-.53f);var d=axis*.195f;
                        Wall(foot,foot+d,high+d,high,n,0xc5ccca,41);
                        Wall(foot,foot+d,p+d,p,n,0xe0e3de,41);
                    }
                    if(root) {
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
                    if(run>18) {
                        var foot=Between(a,b,.61f);
                        Tube(Y(foot,-.2f),Y(foot,lo+.14f),.66f,Stone,5);
                    }
                    if(branch) {
                        Tube(Y(b,-.3f),Y(b,lo+.63f),.81f,Stone,5);
                        Junction(b,lo-.14f,h+.53f,4.42f,false);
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


        // Each fixed link starts at the mapped perimeter. Its outer
        // rotunda connects either a surveyed arm or an estimated gate reach.
        static readonly float[] Gates={
            386.18f,-206.91f,368.99f,-226.82f,5, // gate 1
            399.42f,-215.38f,389.74f,-239.83f,5, // gate 2
            412.84f,-217.04f,420.17f,-242.30f,5, // gate 3
            427.94f,-210.19f,443.46f,-231.43f,5, // gate 6
            438.30f,-193.82f,463.66f,-200.80f,5, // gate 7
            435.06f,-173.08f,458.10f,-160.41f,5, // gate 8
            395.13f,-126.17f,414.18f,-108.04f,5, // gate 9
            349.34f,-81.71f,367.04f,-62.26f,5, // gate 10
            300.31f,-44.10f,314.92f,-22.23f,5, // gate 11
            213.68f,100.18f,240.14f,90.88f,5, // gate 12 w1312842149,w1312842153
            237.39f,167.66f,263.79f,158.38f,5, // gate 14 w1312842136,w1312842184
            270.79f,233.77f,295.37f,224.34f,5, // gate 15 w1312842148,w1312842159
            295.88f,299.24f,321.06f,289.59f,5, // gate 16 w1312842186
            301.80f,331.68f,325.46f,334.16f,5, // gate 17 w1312842135,w1312842185
            295.64f,344.88f,315.17f,362.87f,5, // gate 18 w1312842166
            277.97f,357.87f,281.46f,379.14f,5, // gate 19 w1312842169,w1312842176
            253.78f,356.81f,245.41f,380.97f,5, // gate 20 w1312842173
            240.48f,346.90f,219.85f,360.53f,5, // gate 21 w1312842116,w1312842150
            225.80f,313.26f,201.81f,321.98f,5, // gate 22 w1312842171,w1312842183
            201.44f,246.25f,178.53f,254.58f,5, // gate 23 w1312842177,w1312842179
            184.90f,175.49f,162.29f,183.47f,5, // gate 24 w1312842128,w1312842178
            154.34f,88.82f,129.54f,97.57f,5, // gate 25
            65.19f,52.73f,70.32f,77.91f,5, // gate 26 w1312842146,w1312842154
            3.86f,59.16f,4.40f,83.68f,5, // gate 27 w1312842126,w1312842144
            -60.53f,58.85f,-61.24f,82.94f,5, // gate 28 w1312842131,w1312842172
            -210.10f,119.88f,-186.32f,127.81f,5, // gate 30 w1312842117,w1312842139
            -232.42f,186.84f,-207.22f,195.24f,5, // gate 31 w1312842122,w1312842155
            -247.80f,258.78f,-224.96f,266.23f,5, // gate 32 w1312842157,w1312842162
            -270.10f,327.23f,-245.53f,335.24f,5, // gate 33 w1312842115,w1312842180
            -283.63f,348.77f,-263.22f,372.40f,5, // gate 34 w1312842119
            -299.05f,356.59f,-294.42f,383.25f,5, // gate 35 w1312842121,w1312842134
            -321.27f,353.64f,-330.80f,382.50f,5, // gate 36 w1312842123
            -335.57f,341.20f,-357.75f,355.25f,5, // gate 37 w1312842156,w1312842161
            -342.23f,322.89f,-369.05f,326.66f,5, // gate 38 w1312842182
            -334.66f,293.34f,-356.58f,285.65f,5, // gate 39 w1312842120,w1312842170
            -310.69f,224.96f,-333.96f,216.81f,5, // gate 40 w1312842127,w1312842175
            -280.73f,159.32f,-303.44f,151.59f,5, // gate 41 w1312842163,w1312842167
            -298.50f,-10.21f,-310.41f,11.34f,5, // gate 42 w1312842140,w1312842164
            -351.90f,-43.28f,-365.58f,-24.21f,5, // gate 43 w1312842129,w1312842158
            -401.38f,-82.54f,-417.41f,-64.79f,5, // gate 45 w1312842114,w1312842133
            -446.69f,-127.75f,-464.99f,-111.12f,5, // gate 46 w1312842125,w1312842142
            -484.04f,-172.68f,-505.53f,-161.11f,5, // gate 47 w1312842147,w1312842181
            -489.76f,-200.48f,-514.82f,-205.39f,5, // gate 48 w1312842145,w1312842168
            -475.77f,-218.81f,-491.21f,-238.83f,5, // gate 49 w1312842118,w1312842151
            -452.14f,-222.69f,-447.67f,-247.60f,5, // gate 50 w1312842124,w1312842141
            368.99f,-226.82f,376.89f,-242.62f,2, // gate 1
            389.74f,-239.83f,402.39f,-252.16f,2, // gate 2
            420.17f,-242.30f,437.72f,-244.29f,2, // gate 3
            443.46f,-231.43f,460.63f,-227.30f,2, // gate 6
            463.66f,-200.80f,474.54f,-186.89f,2, // gate 7
            458.10f,-160.41f,456.20f,-142.85f,2, // gate 8
            414.18f,-108.04f,407.87f,-91.54f,2, // gate 9
            367.04f,-62.26f,359.57f,-46.26f,2, // gate 10
            314.92f,-22.23f,305.15f,-7.52f,2, // gate 11
            242.33f,88.42f,259.31f,108.34f,2, // 1312842149
            237.95f,93.33f,247.93f,112.78f,2, // 1312842153
            266.07f,156.38f,276.11f,180.69f,2, // 1312842136
            261.51f,160.37f,266.73f,184.38f,2, // 1312842184
            297.04f,221.94f,317.92f,247.87f,2, // 1312842148
            293.71f,226.75f,310.01f,252.52f,2, // 1312842159
            321.06f,289.59f,343.26f,298.12f,2, // 1312842186
            322.30f,335.13f,335.84f,352.78f,2, // 1312842135
            328.62f,333.18f,346.56f,350.38f,2, // 1312842185
            315.17f,362.87f,330.63f,381.50f,2, // 1312842166
            280.14f,376.57f,273.05f,388.31f,2, // 1312842169
            282.78f,381.70f,276.37f,394.51f,2, // 1312842176
            245.41f,380.97f,229.37f,400.37f,2, // 1312842173
            217.73f,362.94f,203.54f,356.84f,2, // 1312842116
            221.96f,358.13f,209.20f,348.83f,2, // 1312842150
            199.26f,323.58f,194.29f,305.26f,2, // 1312842171
            204.36f,320.38f,201.21f,302.47f,2, // 1312842183
            176.22f,256.16f,161.05f,239.48f,2, // 1312842177
            180.84f,253.00f,172.58f,235.54f,2, // 1312842179
            164.71f,181.24f,161.68f,157.91f,2, // 1312842128
            159.88f,185.69f,151.32f,160.33f,2, // 1312842178
            129.54f,97.57f,117.70f,84.46f,2, // gate 25
            71.20f,81.36f,65.64f,91.11f,2, // 1312842146
            69.44f,74.46f,63.58f,82.37f,2, // 1312842154
            4.50f,80.66f,-13.58f,82.32f,2, // 1312842126
            4.29f,86.69f,-12.27f,91.56f,2, // 1312842144
            -61.02f,79.92f,-86.55f,76.05f,2, // 1312842131
            -61.47f,85.95f,-85.35f,85.25f,2, // 1312842172
            -183.58f,129.46f,-189.91f,143.62f,2, // 1312842117
            -189.05f,126.16f,-198.34f,138.73f,2, // 1312842139
            -210.45f,195.44f,-210.23f,216.28f,2, // 1312842122
            -204.00f,195.03f,-203.41f,219.39f,2, // 1312842155
            -221.83f,266.64f,-231.89f,285.38f,2, // 1312842157
            -228.09f,265.81f,-238.51f,281.25f,2, // 1312842162
            -248.57f,335.37f,-246.70f,346.55f,2, // 1312842115
            -242.48f,335.10f,-237.17f,352.29f,2, // 1312842180
            -263.22f,372.40f,-254.46f,394.72f,2, // 1312842119
            -295.74f,380.31f,-305.50f,386.84f,2, // 1312842121
            -293.11f,386.18f,-302.66f,394.74f,2, // 1312842134
            -330.80f,382.50f,-354.13f,389.96f,2, // 1312842123
            -355.37f,353.10f,-378.78f,346.48f,2, // 1312842156
            -360.13f,357.39f,-386.22f,354.43f,2, // 1312842161
            -369.05f,326.66f,-388.90f,318.35f,2, // 1312842182
            -353.75f,285.60f,-348.24f,274.73f,2, // 1312842120
            -359.42f,285.71f,-360.70f,271.59f,2, // 1312842170
            -331.21f,217.07f,-323.84f,207.24f,2, // 1312842127
            -336.70f,216.54f,-332.02f,204.24f,2, // 1312842175
            -306.37f,151.22f,-295.74f,130.34f,2, // 1312842163
            -300.51f,151.96f,-287.80f,131.90f,2, // 1312842167
            -308.66f,8.28f,-318.59f,9.67f,2, // 1312842140
            -312.16f,14.40f,-323.41f,18.57f,2, // 1312842164
            -363.93f,-26.79f,-376.86f,-32.63f,2, // 1312842129
            -367.23f,-21.63f,-382.04f,-26.35f,2, // 1312842158
            -416.07f,-67.39f,-427.66f,-76.64f,2, // 1312842114
            -418.75f,-62.19f,-434.04f,-69.03f,2, // 1312842133
            -466.87f,-108.89f,-481.07f,-118.81f,2, // 1312842125
            -463.11f,-113.34f,-475.87f,-123.57f,2, // 1312842142
            -503.50f,-163.33f,-514.37f,-170.10f,2, // 1312842147
            -507.56f,-158.89f,-521.58f,-165.38f,2, // 1312842181
            -512.20f,-205.22f,-507.38f,-219.95f,2, // 1312842145
            -517.43f,-205.57f,-518.72f,-221.43f,2, // 1312842168
            -489.57f,-237.45f,-480.26f,-246.89f,2, // 1312842118
            -492.84f,-240.21f,-487.72f,-254.98f,2, // 1312842151
            -447.08f,-244.74f,-422.45f,-244.38f,2, // 1312842124
            -448.26f,-250.45f,-425.18f,-253.69f,2, // 1312842141
        };
        // T1 component of OpenStreetMap r3917465, Apron 1.
        static readonly float[] Ramp={
            -402.718f,-216.943f,-391.178f,-233.342f,-384.331f,-250.164f,-382.590f,-264.900f,
            -383.947f,-280.895f,-387.863f,-296.951f,-400.607f,-313.935f,-411.154f,-319.920f,
            -437.167f,-323.355f,-466.831f,-321.359f,-500.033f,-314.625f,-529.412f,-301.209f,
            -554.992f,-279.822f,-573.625f,-251.780f,-585.235f,-219.624f,-587.454f,-191.025f,
            -581.201f,-157.160f,-571.519f,-136.107f,-536.981f,-87.247f,-485.211f,-31.830f,
            -416.248f,26.088f,-380.144f,50.284f,-364.532f,70.863f,-367.070f,98.119f,
            -452.363f,344.903f,-457.974f,374.037f,-457.188f,396.710f,-446.764f,418.803f,
            -431.381f,436.417f,-409.186f,449.474f,-384.257f,454.201f,-249.638f,452.926f,
            -231.012f,449.243f,-214.659f,439.790f,-204.054f,427.568f,-117.751f,174.464f,
            -108.408f,154.224f,-85.146f,148.270f,-35.213f,151.553f,9.430f,150.810f,
            55.087f,147.035f,69.660f,152.948f,79.444f,175.239f,162.570f,413.862f,
            168.751f,427.072f,178.433f,438.305f,189.754f,445.268f,199.071f,448.524f,
            215.776f,450.130f,347.704f,448.699f,356.463f,447.997f,365.958f,445.772f,
            373.629f,443.346f,382.751f,438.410f,390.426f,433.619f,396.913f,427.967f,
            404.774f,419.014f,411.373f,409.308f,416.764f,400.053f,421.277f,391.071f,
            424.438f,383.312f,425.570f,374.364f,425.301f,363.315f,422.991f,349.146f,
            334.081f,99.952f,332.355f,68.772f,353.819f,43.027f,385.627f,21.417f,
            410.043f,1.803f,447.200f,-32.405f,477.027f,-63.268f,501.816f,-92.833f,
            510.095f,-105.458f,531.983f,-147.131f,538.139f,-165.576f,541.884f,-189.801f,
            542.232f,-203.557f,539.706f,-222.133f,533.454f,-243.242f,526.897f,-258.302f,
            517.345f,-273.533f,504.615f,-288.628f,491.272f,-300.022f,474.200f,-310.381f,
            455.999f,-318.022f,426.226f,-324.007f,377.574f,-328.612f,368.989f,-327.269f,
            362.338f,-323.931f,350.285f,-308.996f,342.841f,-298.210f,339.924f,-288.467f,
            338.194f,-274.626f,338.384f,-265.665f,340.720f,-253.072f,344.791f,-241.389f,
            352.622f,-229.027f,361.074f,-219.595f,381.529f,-201.392f,385.320f,-206.172f,
            393.079f,-212.867f,402.598f,-216.639f,412.837f,-217.045f,422.639f,-214.066f,
            430.906f,-208.025f,436.716f,-199.590f,439.434f,-189.714f,438.484f,-179.311f,
            433.366f,-170.007f,420.868f,-155.560f,401.961f,-133.346f,384.089f,-114.575f,
            361.107f,-92.418f,348.338f,-80.797f,334.703f,-69.692f,315.618f,-55.191f,
            302.775f,-45.743f,292.515f,-38.889f,276.498f,-28.038f,262.171f,-19.772f,
            239.108f,-6.790f,217.596f,4.279f,189.386f,16.097f,184.741f,17.839f,
            257.593f,225.138f,266.509f,222.603f,300.523f,311.364f,302.800f,322.142f,
            301.655f,333.093f,297.211f,343.174f,288.881f,352.216f,277.970f,357.868f,
            265.780f,359.461f,253.781f,356.806f,241.719f,348.774f,235.039f,338.664f,
            201.211f,245.619f,208.511f,242.460f,135.557f,35.549f,119.766f,40.638f,
            65.194f,52.726f,13.914f,58.940f,-26.998f,59.836f,-78.136f,58.329f,
            -119.650f,52.757f,-156.060f,45.675f,-182.943f,38.435f,-251.269f,243.395f,
            -243.923f,246.883f,-272.072f,333.274f,-278.151f,344.043f,-287.512f,352.126f,
            -299.053f,356.589f,-311.413f,356.896f,-323.155f,353.020f,-332.913f,345.406f,
            -339.527f,334.963f,-342.228f,322.891f,-340.717f,310.613f,-309.941f,222.813f,
            -302.918f,224.510f,-233.922f,21.844f,-288.346f,-4.595f,-330.297f,-27.790f,
            -381.065f,-64.199f,-424.893f,-103.783f,-437.244f,-117.359f,-443.082f,-123.780f,
            -469.251f,-152.563f,-479.099f,-165.944f,-484.042f,-172.676f,-489.590f,-184.453f,
            -491.020f,-192.324f,-490.623f,-194.793f,-489.756f,-200.479f,-488.171f,-204.901f,
            -482.503f,-213.615f,-480.917f,-214.842f,-474.277f,-219.960f,-464.404f,-223.220f,
            -457.033f,-223.588f,-454.008f,-223.027f,-449.220f,-222.167f,-444.275f,-219.398f,
            -436.281f,-212.753f,-426.207f,-200.544f,
        };
        static readonly ushort[] Faces={
            182,2,3,8,182,4,7,5,6,4,7,8,12,177,11,176,12,13,
            173,14,15,172,15,16,167,19,166,164,19,20,155,25,27,25,26,27,
            155,30,154,153,31,152,34,32,33,148,34,35,142,39,141,47,44,46,
            44,45,46,43,47,48,51,49,50,53,51,52,55,53,54,129,55,56,
            129,58,62,61,59,60,59,61,62,125,63,64,110,71,109,108,73,107,
            74,107,73,75,106,74,106,76,77,105,77,78,104,79,80,104,81,82,
            102,84,85,101,89,92,86,87,88,91,89,90,89,91,92,101,93,94,
            101,95,96,99,97,98,114,68,113,119,65,118,122,123,124,41,138,139,
            35,147,148,23,160,161,18,169,17,14,173,174,2,183,1,184,185,0,
            182,8,181,7,4,5,12,176,177,175,13,14,165,19,164,156,25,155,
            154,30,153,32,34,31,141,39,40,44,47,43,131,48,49,129,51,53,
            129,56,57,59,62,58,72,109,71,107,74,106,76,106,75,104,80,81,
            84,103,83,89,86,88,95,101,94,93,101,92,64,122,124,138,42,137,
            147,35,146,22,161,162,183,184,0,181,8,180,13,175,176,163,20,21,
            145,36,144,55,129,53,58,129,57,109,72,108,105,78,79,89,101,86,
            100,97,99,122,64,121,41,139,140,36,146,35,21,162,163,1,183,0,
            51,129,49,71,110,70,97,100,96,65,121,64,40,140,141,146,36,145,
            161,22,23,183,2,182,111,70,110,101,96,100,120,65,119,138,41,42,
            37,144,36,160,23,159,4,182,3,86,101,85,66,118,65,137,42,136,
            144,37,143,9,180,8,102,85,101,118,66,117,180,9,179,84,102,103,
            117,66,116,10,179,9,83,103,82,116,66,115,179,10,178,82,103,104,
            67,115,66,11,178,10,79,104,105,115,67,114,178,11,177,77,105,106,
            68,114,67,14,174,175,73,108,72,113,68,112,15,172,173,70,111,69,
            69,112,68,171,172,16,112,69,111,17,171,16,121,65,120,171,17,170,
            64,124,125,170,17,169,126,63,125,169,18,168,127,63,126,168,18,167,
            128,63,127,19,167,18,129,63,128,166,19,165,63,129,62,164,20,163,
            49,129,130,162,21,22,131,49,130,24,159,23,48,131,132,159,24,158,
            133,48,132,158,24,157,134,48,133,24,156,157,43,48,134,25,156,24,
            135,43,134,28,155,27,136,43,135,29,155,28,43,136,42,30,155,29,
            140,40,41,31,153,30,39,142,38,152,31,151,143,38,142,34,151,31,
            38,143,37,151,34,150,34,148,149,150,34,149,
        };
        // Closed outlines used only for duplicate suppression.
        static readonly float[][] Bounds={
            new float[]{ // 3917466
                -426.21f,-200.54f,-436.28f,-212.75f,-444.27f,-219.40f,-449.22f,-222.17f,-454.01f,-223.03f,
                -457.03f,-223.59f,-464.40f,-223.22f,-474.28f,-219.96f,-480.92f,-214.84f,-482.50f,-213.61f,
                -488.17f,-204.90f,-489.76f,-200.48f,-490.62f,-194.79f,-491.02f,-192.32f,-489.59f,-184.45f,
                -484.04f,-172.68f,-479.10f,-165.94f,-469.25f,-152.56f,-443.08f,-123.78f,-437.24f,-117.36f,
                -424.89f,-103.78f,-381.07f,-64.20f,-330.30f,-27.79f,-288.35f,-4.60f,-233.92f,21.84f,
                -302.92f,224.51f,-309.94f,222.81f,-340.72f,310.61f,-342.23f,322.89f,-339.53f,334.96f,
                -332.91f,345.41f,-323.16f,353.02f,-311.41f,356.90f,-299.05f,356.59f,-287.51f,352.13f,
                -278.15f,344.04f,-272.07f,333.27f,-243.92f,246.88f,-251.27f,243.40f,-182.94f,38.43f,
                -156.06f,45.67f,-119.65f,52.76f,-78.14f,58.33f,-27.00f,59.84f,13.91f,58.94f,
                65.19f,52.73f,119.77f,40.64f,135.56f,35.55f,208.51f,242.46f,201.21f,245.62f,
                235.04f,338.66f,241.72f,348.77f,253.78f,356.81f,265.78f,359.46f,277.97f,357.87f,
                288.88f,352.22f,297.21f,343.17f,301.65f,333.09f,302.80f,322.14f,300.52f,311.36f,
                266.51f,222.60f,257.59f,225.14f,184.74f,17.84f,189.39f,16.10f,217.60f,4.28f,
                239.11f,-6.79f,262.17f,-19.77f,276.50f,-28.04f,292.52f,-38.89f,302.77f,-45.74f,
                315.62f,-55.19f,334.70f,-69.69f,348.34f,-80.80f,361.11f,-92.42f,384.09f,-114.57f,
                401.96f,-133.35f,420.87f,-155.56f,433.37f,-170.01f,438.48f,-179.31f,439.43f,-189.71f,
                436.72f,-199.59f,430.91f,-208.02f,422.64f,-214.07f,412.84f,-217.04f,402.60f,-216.64f,
                393.08f,-212.87f,385.32f,-206.17f,381.53f,-201.39f,369.54f,-186.15f,360.66f,-175.10f,
                344.73f,-158.45f,320.87f,-135.50f,294.21f,-165.78f,253.74f,-210.82f,244.90f,-199.10f,
                213.91f,-174.35f,174.32f,-149.69f,171.44f,-148.21f,133.63f,-128.73f,90.73f,-114.22f,
                85.61f,-112.81f,44.68f,-104.05f,3.75f,-99.36f,1.21f,-99.24f,-22.73f,-98.56f,
                -24.35f,-98.51f,-46.79f,-99.14f,-90.25f,-103.88f,-92.58f,-104.13f,-132.63f,-112.94f,
                -136.88f,-113.87f,-175.87f,-126.92f,-179.33f,-128.07f,-216.49f,-145.08f,-221.02f,-147.16f,
                -224.48f,-149.38f,-259.47f,-171.83f,-291.39f,-202.96f,-294.63f,-206.12f,-333.56f,-161.56f,
                -361.13f,-129.98f,-378.46f,-146.31f,-393.58f,-160.67f,-409.91f,-178.13f,-418.25f,-189.20f,
            },
            new float[]{ // 895137430
                -491.02f,-192.32f,-513.63f,-195.36f,-517.39f,-197.35f,-518.08f,-200.20f,-516.37f,-203.42f,
                -513.46f,-204.49f,-489.76f,-200.48f,-490.62f,-194.79f,
            },
            new float[]{ // 895137431
                -479.10f,-165.94f,-498.53f,-151.97f,-500.85f,-151.49f,-503.00f,-151.46f,-504.27f,-153.24f,
                -505.22f,-154.57f,-504.76f,-156.72f,-503.90f,-158.33f,-484.04f,-172.68f,
            },
            new float[]{ // 895137432
                -480.92f,-214.84f,-494.04f,-232.63f,-494.96f,-234.74f,-494.57f,-237.05f,-493.44f,-238.73f,
                -491.70f,-239.97f,-488.94f,-239.76f,-487.21f,-238.29f,-474.28f,-219.96f,
            },
            new float[]{ // 895137433
                -457.03f,-223.59f,-452.03f,-251.70f,-451.51f,-252.95f,-450.59f,-253.96f,-449.40f,-254.60f,
                -448.06f,-254.82f,-446.72f,-254.59f,-445.54f,-253.91f,-444.64f,-252.89f,-444.15f,-251.63f,
                -444.08f,-250.27f,-449.22f,-222.17f,-454.01f,-223.03f,
            },
            new float[]{ // 895137434
                -443.08f,-123.78f,-460.56f,-107.15f,-462.28f,-104.76f,-461.85f,-102.63f,-461.08f,-100.26f,
                -459.29f,-99.04f,-457.48f,-99.07f,-456.26f,-99.70f,-437.24f,-117.36f,
            },
            new float[]{ // 234428610
                -23.07f,-222.28f,-22.23f,-222.13f,-11.02f,-221.39f,0.95f,-219.67f,11.08f,-217.94f,
                20.82f,-216.05f,31.96f,-212.57f,42.07f,-209.11f,52.65f,-205.87f,56.05f,-204.93f,
                57.67f,-204.53f,59.33f,-204.61f,61.09f,-205.26f,62.02f,-206.64f,62.09f,-208.34f,
                61.16f,-212.20f,51.12f,-237.99f,42.34f,-254.17f,32.30f,-275.39f,60.15f,-277.20f,
                60.60f,-273.67f,87.48f,-275.21f,140.49f,-280.43f,198.34f,-287.55f,198.07f,-290.98f,
                222.23f,-294.92f,223.54f,-289.28f,232.02f,-291.29f,234.36f,-292.06f,236.32f,-293.14f,
                238.09f,-294.42f,239.26f,-295.96f,239.91f,-297.18f,240.25f,-298.52f,240.53f,-301.19f,
                240.27f,-303.47f,239.51f,-305.65f,238.12f,-307.87f,235.39f,-309.13f,227.84f,-309.91f,
                218.75f,-311.27f,202.13f,-313.59f,192.04f,-314.87f,192.10f,-312.64f,192.62f,-310.06f,
                193.17f,-308.85f,193.93f,-307.77f,188.86f,-307.12f,165.18f,-303.84f,141.07f,-301.35f,
                93.42f,-296.48f,68.35f,-294.63f,56.81f,-294.38f,44.09f,-293.48f,33.35f,-293.20f,
                31.19f,-296.59f,27.94f,-301.94f,24.66f,-307.51f,22.38f,-311.42f,20.41f,-315.47f,
                18.26f,-320.09f,16.67f,-324.68f,15.85f,-327.72f,15.25f,-330.50f,14.79f,-332.11f,
                14.71f,-333.84f,14.06f,-334.63f,13.11f,-335.82f,11.89f,-336.39f,8.96f,-336.83f,
                5.24f,-336.62f,5.16f,-338.06f,5.01f,-340.70f,6.51f,-345.74f,9.49f,-349.56f,
                12.78f,-354.16f,14.15f,-356.03f,14.86f,-357.63f,15.03f,-359.59f,14.74f,-361.40f,
                13.97f,-363.51f,12.09f,-365.69f,10.03f,-367.19f,3.18f,-369.55f,-4.50f,-370.99f,
                -17.63f,-372.82f,-30.18f,-373.06f,-40.51f,-371.72f,-55.74f,-368.26f,-59.19f,-366.03f,
                -61.29f,-363.82f,-62.87f,-360.88f,-63.06f,-357.71f,-61.99f,-355.56f,-59.30f,-350.03f,
                -57.50f,-343.05f,-57.51f,-338.05f,-57.94f,-335.95f,-59.60f,-336.52f,-61.11f,-336.64f,
                -63.05f,-335.68f,-65.30f,-332.58f,-66.42f,-329.55f,-67.79f,-324.33f,-69.71f,-319.81f,
                -72.50f,-313.84f,-76.33f,-306.82f,-80.35f,-299.75f,-84.33f,-292.93f,-89.98f,-293.14f,
                -96.50f,-293.65f,-116.38f,-294.77f,-139.26f,-296.60f,-164.25f,-298.82f,-186.15f,-300.62f,
                -209.22f,-302.92f,-244.20f,-306.80f,-243.60f,-308.81f,-243.30f,-310.99f,-243.32f,-313.57f,
                -247.10f,-313.90f,-250.87f,-314.40f,-258.82f,-313.98f,-269.05f,-312.14f,-278.86f,-309.61f,
                -283.74f,-308.13f,-285.20f,-307.47f,-286.66f,-306.52f,-287.61f,-305.43f,-288.32f,-304.31f,
                -288.66f,-303.19f,-288.79f,-302.15f,-288.77f,-301.19f,-288.63f,-300.29f,-288.19f,-298.91f,
                -287.62f,-297.64f,-286.63f,-295.83f,-285.46f,-294.16f,-284.52f,-293.33f,-283.60f,-292.70f,
                -282.67f,-292.23f,-281.63f,-291.83f,-279.22f,-291.28f,-277.08f,-291.13f,-264.73f,-291.53f,
                -258.02f,-290.78f,-240.74f,-287.83f,-217.09f,-283.45f,-204.88f,-281.56f,-181.39f,-279.44f,
                -149.50f,-275.92f,-132.13f,-274.87f,-112.92f,-273.99f,-108.93f,-274.28f,-109.21f,-276.63f,
                -95.03f,-276.16f,-84.39f,-275.23f,-82.89f,-274.63f,-98.77f,-233.07f,-107.17f,-212.74f,
                -108.78f,-207.17f,-108.77f,-204.02f,-108.59f,-203.40f,-108.22f,-202.90f,-107.55f,-202.66f,
                -106.89f,-202.54f,-104.99f,-202.30f,-102.03f,-202.54f,-99.46f,-203.96f,-86.42f,-209.92f,
                -76.66f,-213.65f,-67.34f,-216.45f,-55.82f,-219.38f,-43.41f,-221.06f,-33.15f,-221.99f,
            },
            new float[]{ // 1471518751
                -178.66f,-305.60f,-180.97f,-306.17f,-182.95f,-306.83f,-184.55f,-308.20f,-185.50f,-309.79f,
                -185.89f,-311.22f,-185.88f,-312.54f,-185.70f,-313.87f,-184.91f,-315.50f,-183.82f,-316.54f,
                -180.95f,-318.29f,-177.58f,-320.13f,-170.41f,-322.96f,-156.47f,-326.05f,-139.31f,-328.07f,
                -123.26f,-329.32f,-97.39f,-330.96f,-95.70f,-327.72f,-89.26f,-327.37f,-85.17f,-326.10f,
                -81.54f,-323.81f,-79.05f,-320.47f,-78.07f,-318.62f,-77.64f,-317.32f,-77.59f,-314.85f,
                -77.77f,-313.62f,-78.73f,-311.94f,-80.61f,-309.98f,-83.64f,-307.92f,-85.79f,-306.96f,
                -88.95f,-306.03f,-96.15f,-305.38f,-98.48f,-297.54f,-118.83f,-299.01f,-139.42f,-300.82f,
                -158.88f,-302.98f,
            },
            new float[]{ // 1471518752
                130.92f,-304.94f,134.73f,-306.18f,137.08f,-307.49f,138.73f,-309.27f,139.72f,-312.06f,
                139.77f,-314.72f,139.26f,-316.39f,138.23f,-318.16f,136.37f,-320.11f,130.95f,-323.10f,
                127.77f,-324.11f,121.39f,-325.91f,107.31f,-328.36f,90.66f,-330.23f,75.32f,-331.94f,
                50.81f,-333.35f,46.84f,-327.05f,40.12f,-326.64f,36.09f,-325.19f,32.56f,-322.74f,
                30.23f,-319.30f,29.33f,-317.40f,28.95f,-316.08f,29.03f,-313.61f,29.26f,-312.38f,
                30.30f,-310.75f,32.27f,-308.89f,35.39f,-306.97f,37.56f,-306.09f,40.78f,-305.31f,
                47.32f,-305.39f,50.68f,-297.26f,71.34f,-298.53f,90.25f,-300.01f,112.13f,-302.11f,
            },
        };

        static Vector3 RampAt(int i) {return V(Ramp[i*2],-.014f,Ramp[i*2+1]);}
        void Apron() {
            for(int i=0;i<Faces.Length;i+=3)
                Tri(RampAt(Faces[i]),RampAt(Faces[i+1]),RampAt(Faces[i+2]),0x9e9e97,43);
        }
        public static bool Covers(float east,float north) {
            if(Math.Abs(east)>780 || Math.Abs(north)>780)return false;
            Vector3 p=Rotate(P(east,north),-Spin);
            if(p.x< -520 || p.x>441 || p.z< -375 || p.z>361)return false;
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
