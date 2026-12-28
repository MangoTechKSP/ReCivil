using System;
using UnityEngine;

namespace ReCivil
{
    // Beijing Capital Terminal 3. The middle gallery (T3D) defines the origin.
    // Outline and passenger bridge survey © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalZBAA : Form
    {
        public const double Lat=40.0657317, Lon=116.6074789;
        const float Spin=.122173048f, Tau=6.28318530718f;
        const int Bronze=0xb2704b, Fold=0x85492d, Cream=0xe5dfcc, Alloy=0xbec4c3;
        const int GlassBlue=0x54717b, Scarlet=0xba3027, Stone=0xb6b4a9;
        const int C=-1,D=0,E=1;
        readonly bool near;
        readonly float cr,sr;
        TerminalZBAA(Batch target,Vector3 position,float radians,bool detail) : base(target,position,radians) {
            near=detail;
            cr=Mathf.Cos(Spin+radians);sr=Mathf.Sin(Spin+radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            var form=new TerminalZBAA(target,origin,radians,detail);
            form.Aprons();
            form.Hall(C);
            form.Middle();
            form.Hall(E);
            if(!detail)form.DistantLights();
            form.Boarding();
            form.Interchange();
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
        static float Sample(float[] v,float t) {
            int i=Mathf.Clamp((int)t,0,v.Length-2);
            return v[i]+(v[i+1]-v[i])*Clamp(t-i,0,1);
        }

        // Half widths of the two different Y halls. Samples are taken at
        // 20 metre stations along the shared axis, starting 950 m from T3D.
        static readonly float[] CheckIn={63,63,63.5f,64.6f,66.8f,69.4f,73.5f,78.8f,85.2f,92.7f,
            101,111,122.25f,135.5f,149,165,182.25f,201,223,248.25f,277.6f,309,342.5f,375.7f,390};
        static readonly float[] International={60.5f,60.9f,61.3f,62.1f,64.3f,67.6f,71.5f,76.75f,82.5f,
            89.55f,97.6f,107.4f,118.6f,131.1f,145.3f,161.2f,178.3f,197.55f,221.25f,249.6f,281.3f,315.55f,350,384.6f,391};
        static readonly float[] Bow={0,121,171,211,244.5f,272.4f,295.3f,318.8f,340.5f,360.3f,381,390};
        static float Shoulder(int hall,float q) {
            if(hall==D)return 61;
            return Sample(hall==C?CheckIn:International,(q-950)/20);
        }
        static float Back(int hall,float q) {
            if(hall==C) {
                if(q<=1370)return 0;
                if(q<1380)return 121*Mathf.Sqrt((q-1370)/10);
                if(q>=1470)return 381+(q-1470)*1.8f;
                return Sample(Bow,(q-1370)*.1f);
            }
            if(q<=1280)return 0;
            if(q<1290)return 64.9f*Mathf.Sqrt((q-1280)/10);
            return Mathf.Min(391,64.9f+(q-1290)*1.763f);
        }
        static float Centre(int hall) {return hall==C?-2.45f:hall==E?2.7f:-.35f;}
        static Vector3 Plan(int hall,float x,float q) {return P(x+Centre(hall),hall==C?-q:q);}
        static float High(int hall,float x,float q) {
            float a=Math.Abs(x);
            float profile=Mathf.Max(0,1-Sq(a/73));
            if(hall==D)return 20.1f+5.2f*profile+.48f*(1-Sq(q/210));
            // Two shallow longitudinal crests. The roof of E falls into a
            // deep V on the airside. C projects out over the check-in drive.
            float dx=hall==C?198:153;
            float rise=hall==C?21.25f:18.7f;
            float peak=hall==C?1256:1195;
            float ridge=rise*Mathf.Exp(-Sq((q-peak)/(hall==C?197:165))-Sq(x/dx));
            return 20.7f+5.4f*profile*(1-S(q,940,1140))+ridge;
        }
        static Vector3 Skin(int hall,float x,float q) {return Y(Plan(hall,x,q),High(hall,x,q));}

        // The roof plan groups the scale-shaped lights into short runs of
        // three and alternates single apertures along the adjacent rib.
        static bool Light(int hall,int lane,int row) {
            int i=Math.Abs(lane);
            if(hall==D)return i==2 && (row==-14 || row==-10 || row==-8 || row==-2 ||
                row==0 || row==6 || row==8 || row==13);
            if(row<94)return i==2 && (row==57 || row==63 || row==65 || row==71 || row==73 ||
                row==75 || row==81 || row==83 || row==85 || row==87);
            if(i==0)return row>=96 && row<=125 && row%4!=3;
            if(i==1)return row>=98 && row<=122 && row%4==2;
            if(i==2)return row>=94 && row<=122 && row%4!=3;
            if(i==3)return row>=108 && row<=124 && row%4==0;
            if(i==4)return row>=112 && row<=126 && row%2==0;
            if(i==5)return row>=116 && row<=124 && row%4==0;
            if(i==6)return row>=120 && row<=126 && row%2==0;
            if(i==7)return row==124;
            if(i==8)return row==126 || row==128;
            return (i==10 && row==129) || (i==12 && row==132) ||
                (i==14 && row==135) || (i==16 && row==138);
        }
        void DistantLights() {
            // Retain the scale pattern as three faces per raised lantern.
            // Only the close model cuts the individual apertures in the deck.
            for(int h=C;h<=E;h++)for(int row=h==D?-14:57;row<=(h==D?13:138);row++)
                for(int lane=-16;lane<=16;lane++) {
                    if(!Light(h,lane,row))continue;
                    float q=row*10+5,x=lane*18;
                    if(Math.Abs(x)+5.2f>Shoulder(h,q-5))continue;
                    if(h!=D && Back(h,q+5)>0 && Math.Abs(x)-5.2f<Back(h,q+5))continue;
                    var p=Up(Skin(h,x-5.15f,q),1.37f);
                    var u=Up(Skin(h,x+3.28f,q+(h==C?-4.73f:4.73f)),2.78f);
                    var v=Up(Skin(h,x+3.28f,q+(h==C?4.73f:-4.73f)),.18f);
                    var r=Up(u,-3.12f);
                    Tri(p,u,v,0xa29881,18);
                    m.Tri(At(p),At(h==C?u:r),At(h==C?r:u),Fold,40);
                    m.Tri(At(v),At(h==C?r:u),At(h==C?u:r),Fold,40);
                }
        }
        void Aperture(int hall,float x,float q,Vector3 a,Vector3 b,Vector3 c,Vector3 d,int rgb) {
            // Cut the triangle out of the skin itself. The glass rises to the
            // northern lip. Its three folded returns expose the depth of the cut.
            Vector3 tip=Skin(hall,x-5.15f,q);
            Vector3 hi=Skin(hall,x+3.28f,q+4.73f),lo=Skin(hall,x+3.28f,q-4.73f);
            // Keep each re-entrant corner on its own triangle. A quad
            // diagonal here would cross the glazing near its pointed end.
            Tri(a,b,tip,rgb,40);Tri(b,c,hi,rgb,40);Tri(b,hi,tip,rgb,40);
            Top(c,d,lo,hi,rgb,40);Tri(a,d,lo,rgb,40);Tri(a,lo,tip,rgb,40);
            Vector3 u=Up(tip,1.53f),v=Up(hi,hall==C?.31f:2.88f),w=Up(lo,hall==C?2.88f:.31f);
            Wall(tip,hi,v,u,P(-1,hall==C?-1:1),Fold,40);
            Wall(tip,lo,w,u,P(-1,hall==C?1:-1),0x743e27,40);
            Wall(hi,lo,w,v,P(1,0),0x79482e,41);
            Tri(u,v,w,0x9d9e8f,18);
            Ribbon(Up(v,.047f),Up(w,.047f),.29f,0x97846c);
            Ribbon(Up(u,.06f),Up(Between(v,w,.5f),.06f),.18f,0x928b7e);
            Ribbon(Up(u,.051f),Up(v,.051f),.23f,0x9c6a43);
            Ribbon(Up(u,.051f),Up(w,.051f),.23f,0x9c6a43);
            for(int j=1;j<=2;j++)
                Ribbon(Up(Between(u,v,j/3f),.079f),Up(Between(u,w,j/3f),.079f),.115f,0x716e5d);
        }
        void Course(int hall,float q,float r,float left,float right,float nextLeft,float nextRight) {
            int pitch=near?18:42;
            int first=(int)Math.Floor(Math.Min(left,nextLeft)/pitch+.5f);
            int last=(int)Math.Ceiling(Math.Max(right,nextRight)/pitch-.5f);
            for(int lane=first;lane<=last;lane++) {
                float x=lane*pitch,h=pitch*.5f;
                float a0=Clamp(x-h,left,right),a1=Clamp(x+h,left,right);
                float b0=Clamp(x-h,nextLeft,nextRight),b1=Clamp(x+h,nextLeft,nextRight);
                if(a1-a0<.005f && b1-b0<.005f)continue;
                Vector3 a=Skin(hall,a0,q),b=Skin(hall,b0,r),c=Skin(hall,b1,r),d=Skin(hall,a1,q);
                int rgb=lane%2==0?Bronze:0xaf6f4a;
                if(a1-a0<.005f)Tri(a,b,c,rgb,40);
                else if(b1-b0<.005f)Tri(a,b,d,rgb,40);
                else if(near && a0<x-5.2f && b0<x-5.2f && a1>x+3.3f && b1>x+3.3f &&
                        Light(hall,lane,(int)Math.Floor(q/10)))Aperture(hall,x,(q+r)*.5f,a,b,c,d,rgb);
                else Top(a,b,c,d,rgb,40);
                if(near && lane%2==0 && a0==x-h && b0==a0)
                    Ribbon(Up(a,.093f),Up(b,.093f),.27f,0x8e5a3b);
            }
        }


        void Hall(int h) {
            for(int side=-1;side<=1;side+=2)PointedEnd(h,side,530,500);
            for(int q=530;q<950;) {
                int r=Math.Min(q+(near?10:42),950);
                Pair(h,q,r);
                q=r;
            }
            Transfer(h,731,760);
            int bow=h==C?1370:1280;
            for(int q=950;q<1475;) {
                int r=Math.Min(q+(near?10:40),1475);
                if(q<bow && r>bow)r=bow;
                if(q==bow)r=bow+2;
                if(q==bow+2)r=bow+5;
                if(q==bow+5)r=bow+10;
                if(q<1420 && r>1420)r=1420;
                float a=Shoulder(h,q),b=Shoulder(h,r),c=Back(h,q),d=Back(h,r);
                if(q<bow)Course(h,q,r,-a,a,-b,b);
                else {
                    Course(h,q,r,-a,-c,-b,-d);
                    Course(h,q,r,c,a,d,b);
                }
                for(int side=-1;side<=1;side+=2) {
                    var k=Skin(h,side*a,q);var l=Skin(h,side*b,r);
                    Rim(k,l,Outer(h,side,q),Outer(h,side,r),7.45f,(q/10)%3==2);
                    if(q>=bow) {
                        k=Skin(h,side*c,q);l=Skin(h,side*d,r);
                        Rim(k,l,Front(h,side,q),Front(h,side,r),h==C?23.8f:6.7f,true);
                    }
                }
                q=r;
            }
        }
        static Vector3 Outer(int h,int side,float q) {
            float slope=(Shoulder(h,q+4)-Shoulder(h,q-4))*.125f;
            return P(side,-slope*h).normalized;
        }
        static Vector3 Front(int h,int side,float q) {
            float slope=(Back(h,q+4)-Back(h,q-4))*.125f;
            if(q==(h==C?1370:1280))return P(0,h);
            return P(-side,slope*h).normalized;
        }
        void Middle() {
            for(int s=-1;s<=1;s+=2) {
                PointedEnd(D,s,-180,-206);
                PointedEnd(D,s,180,206);
            }
            int step=near?10:40;
            for(int q=-180;q<180;q+=step) {
                int r=q+step;
                if(q<-60 || q>=60)Pair(D,q,r);
                else {
                    Course(D,q,r,-61,61,-61,61);
                    for(int side=-1;side<=1;side+=2) {
                        var normal=P(side,0);
                        Rim(Skin(D,side*61,q),Skin(D,side*61,r),normal,normal,7,(q/10)%3==0);
                    }
                }
            }
            SlotEnd(D,-60,-1);
            SlotEnd(D,60,1);
        }
        void PointedEnd(int h,int side,float q,float end) {
            float w=Shoulder(h,q);
            var a=Skin(h,side*14,q);var b=Skin(h,side*w,q);var c=Skin(h,side*w,end);
            Tri(a,b,c,Bronze,40);
            var n=P(-side*Math.Abs(q-end),Math.Sign(end-q)*(w-14)*(h==C?-1:1)).normalized;
            Rim(a,c,n,n,5.5f,true);
            var lateral=P(side,0);
            Rim(b,c,lateral,lateral,7,true);
            // Close the end wall of the recessed service deck at the notch.
            if(side>0) {
                var u=Y(a,4.45f);var v=Y(Plan(h,-14,q),4.45f);
                Wall(u,v,Y(v,-.43f),Y(u,-.43f),P(0,n.z),0x8a8d88,43);
            }
        }
        void Pair(int h,float q,float r) {
            float w=Shoulder(h,q),v=Shoulder(h,r);
            Course(h,q,r,-w,-14,-v,-14);Course(h,q,r,14,w,14,v);
            for(int side=-1;side<=1;side+=2) {
                var n=P(side,0);
                var a=Skin(h,side*w,q);var b=Skin(h,side*v,r);
                Rim(a,b,n,n,7,(int)(Math.Abs(q)/10)%3==0);
                a=Skin(h,side*14,q);b=Skin(h,side*14,r);
                Rim(a,b,-n,-n,1.8f,false);
            }
            if(r==950)SlotEnd(h,r,-h);
            // The open baggage spine is below both galleries. Its two tracks
            // stop before the taxiway gaps separating C, D and E.
            var u=Y(Plan(h,0,q),4.45f);var z=Y(Plan(h,0,r),4.45f);
            Ribbon(u,z,31,0x696f70,43);
            if(near) {
                Ribbon(Up(u,.12f),Up(z,.12f),1.18f,Stone,43);
                Ribbon(Up(u,.13f)+P(7,0),Up(z,.13f)+P(7,0),2.84f,0x535958,41);
                Ribbon(Up(u,.13f)-P(7,0),Up(z,.13f)-P(7,0),2.84f,0x535958,41);
            }
        }
        void SlotEnd(int h,float q,int sign) {
            var a=Skin(h,-14,q);var b=Skin(h,14,q);var n=P(0,sign);
            Rim(a,b,n,n,1.8f,false);
        }
        void Transfer(int h,float q,float r) {
            var a=Y(Plan(h,-16,q),15.95f);var b=Y(Plan(h,16,q),15.95f);
            var c=Y(Plan(h,16,r),15.95f);var d=Y(Plan(h,-16,r),15.95f);
            Top(a,b,c,d,Alloy,40);
            Wall(a,b,Up(b,-6.6f),Up(a,-6.6f),P(0,-h),GlassBlue,16);
            Wall(c,d,Up(d,-6.6f),Up(c,-6.6f),P(0,h),GlassBlue,16);
            if(near)for(int k=0;k<=5;k++) {
                var u=Up(Between(a,d,k*.2f),.07f);
                var v=Up(Between(b,c,k*.2f),.07f);
                Ribbon(u,v,.29f,Cream);
            }
        }
        void Rim(Vector3 a,Vector3 b,Vector3 na,Vector3 nb,float inset,bool column) {
            // Brass leading edge, folded soffit and outward-raking glass.
            bool lobby=inset>16,slot=inset<2.5f;
            var n=(na+nb).normalized;
            var u=Up(a,-.88f);var v=Up(b,-.88f);
            var x=Up(a-na*(lobby?Canopy(a):inset),lobby?-3.25f:-1.94f);
            var z=Up(b-nb*(lobby?Canopy(b):inset),lobby?-3.25f:-1.94f);
            var p=Y(x-na*(slot?0:3.72f),-.56f);
            var l=Y(z-nb*(slot?0:3.72f),-.56f);
            Wall(a,b,v,u,n,near?0xd3a369:Bronze,40);
            Wall(u,v,z,x,n-Vector3.up,lobby?0xe6d3b1:0xc29a64,42);
            if(!near) {
                Wall(x,z,l,p,n,GlassBlue,18);
                return;
            }
            var h=Y(p,4.5f);var j=Y(l,4.5f);
            Wall(h,j,l,p,n,Stone,43);
            Wall(x,z,j,h,n,lobby?0x6f8481:GlassBlue,18);
            if(slot)return;
            var na2=na*.19f;var nb2=nb*.19f;
            float length=Flat(b-a).magnitude;
            int count=Math.Max(1,(int)Math.Round(length/(lobby?2.55f:3.25f)));
            Vector3 tangent=Flat(b-a).normalized;
            for(int k=0;k<count;k++) {
                float t=k/(float)count;
                var foot=Between(h+na2,j+nb2,t);var head=Between(x+na2,z+nb2,t);
                var r=tangent*(lobby?.087f:.069f);
                Wall(foot-r,foot+r,head+r,head-r,n,lobby?0x975547:0x9ba9a8,41);
                if(k%2==1) {
                    var lo=Y(foot,0);var hi=Y(foot,4.47f);
                    Wall(lo-r,lo+r,hi+r,hi-r,n,0x929691,43);
                }
            }
            for(int k=0;k<=3;k++) {
                var A=Between(h,x,k*.25f)+na2;var B=Between(j,z,k*.25f)+nb2;
                float trim=k==0?.62f:k%2==0?.36f:.19f;
                Wall(A,B,Up(B,trim),Up(A,trim),n,k==0?Cream:Alloy,41);
                if(k==0 || k==2) {
                    var r=na*(k==0?.88f:.48f);var t=nb*(k==0?.88f:.48f);
                    Top(Up(A,trim),Up(B,trim),Up(B+t,trim),Up(A+r,trim),Alloy,41);
                    Wall(A+r,B+t,Up(B+t,trim),Up(A+r,trim),n,k==0?Cream:Alloy,41);
                }
            }
            if(lobby) {
                // Warm, exposed underside of the departures canopy.
                for(int k=1;k<9;k++) {
                    var g=Up(Between(u,x,k*.108f),-.12f);var f=Up(Between(v,z,k*.108f),-.12f);
                    Wall(g,f,f+nb*.16f,g+na*.16f,-Vector3.up,k%2==0?0xaf6651:0xc9af8c,41);
                }
                int posts=Math.Max(1,(int)Math.Round(length/29.5f));
                for(int k=0;k<posts*3;k++) {
                    var g=Up(Between(u,v,(k+.5f)/(3*posts)),-.115f);
                    var f=Up(Between(x,z,(k+.5f)/(3*posts)),-.115f);
                    var delta=tangent*.14f;
                    Wall(g,f,f+delta,g+delta,-Vector3.up,0xb89c7d,41);
                    for(int bay=0;bay<4;bay++) {
                        var lamp=Up(Between(g,f,.25f+.206f*bay),-.09f);
                        var w=n*.35f;var r=tangent*.49f;
                        Wall(lamp-r-w,lamp-r+w,lamp+r+w,lamp+r-w,-Vector3.up,0xfff5d2,42);
                    }
                }
                for(int k=0;k<posts;k++) {
                    var pt=Between(x,z,(k+.5f)/posts);
                    Pillar(pt+n*3.1f,n,true);
                    if(Math.Abs(pt.x)<302 && pt.y>20.6f) {
                        var door=Y(Between(h,j,(k+.12f)/posts),14.36f);
                        Vestibule(door,n,tangent);
                        var leg=Y(Between(h,j,(k+.72f)/posts),14.36f)+n*1.9f;
                        var cap=Between(x,z,(k+.72f)/posts)+n*.53f;
                        Tube(leg,cap,.115f,0xb05745);
                        Tube(Up(leg,.15f),cap+tangent*2.32f,.096f,0xa55343);
                        for(int i=0;i<3;i++) {
                            var r=Between(leg,cap,.31f+.23f*i);
                            Tube(r,r+tangent*2.2f,.098f,0xa55343);
                        }
                    }
                }
            } else if(column)Pillar(Between(x,z,.5f)+n*2.55f,n,false);
        }
        static float Canopy(Vector3 p) {
            return 39.4f-31.9f*S(Math.Abs(p.x-Centre(C)),250,375);
        }
        void Vestibule(Vector3 p,Vector3 n,Vector3 t) {
            // Side-by-side glass doors with independent frames and transoms.
            p+=n*6.5f;
            var a=p-t*5.6f;var b=p+t*5.6f;
            var u=Up(a,4.43f);var v=Up(b,4.43f);
            Wall(a,b,v,u,n,0x658581,18);
            Wall(a,a-n*6.7f,u-n*6.7f,u,-t,0x587774,18);
            Wall(b,b-n*6.7f,v-n*6.7f,v,t,0x587774,18);
            Top(u-n*6.7f,v-n*6.7f,v+n*.87f,u+n*.87f,Alloy,41);
            Wall(u+n*.87f,v+n*.87f,Up(v+n*.87f,-.31f),Up(u+n*.87f,-.31f),n,Cream,41);
            Wall(Up(a,3.12f)+n*.1f,Up(b,3.12f)+n*.1f,Up(b,3.83f)+n*.1f,
                Up(a,3.83f)+n*.1f,n,0x28517a,42);
            for(int k=0;k<=6;k++) {
                var f=Between(a,b,k/6f)+n*.19f;var j=Up(f,4.43f);
                Wall(f-t*.09f,f+t*.09f,j+t*.09f,j-t*.09f,n,Alloy,41);
                if(k%3==0)Tube(f,j,.18f,Alloy,5);
            }
        }
        void Pillar(Vector3 top,Vector3 n,bool vertical) {
            Vector3 root=Y(top-n*(vertical?1.55f:5.13f),-.6f);
            top=Up(top,.5f);
            for(int k=0;k<6;k++) {
                float aa=Tau*k/6,ab=Tau*(k+1)/6;
                Vector3 u=Polar(1,0,aa),v=Polar(1,0,ab);
                Wall(root+u*1.12f,root+v*1.12f,top+v*.64f,top+u*.64f,u,Scarlet);
            }
        }


        void Boarding() {
            // The measured graph is shared across all three bodies. Distinguish
            // a tall fixed glazed corridor from its narrower moving sections.
            for(int k=0;k<Gates.Length;k+=5) {
                int mask=(int)Gates[k+4];
                bool root=(mask&1)!=0,arm=(mask&2)!=0,branch=(mask&4)!=0;
                var a=P(Gates[k],Gates[k+1]);var b=P(Gates[k+2],Gates[k+3]);
                var axis=(b-a).normalized;var side=Normal(axis);
                var width=side*(arm?1.67f:4.13f);
                float h=arm?8.48f:13.36f,lo=arm?4.95f:5.29f;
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
                    Top(x,z,ridgeB,ridgeA,arm?0xd2d4cf:0xb1b9b7,40);
                    Wall(x,z,Y(z,lo),Y(x,lo),n,arm?0x809091:0x58747b,16);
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


        // The low glass rail dome is the surveyed w121364869. Its eaves
        // have independent stations since they are wider on the terminal side.
        static readonly float[] RailZ={1442,1445,1451,1465,1482,1504,1533,1550,1574,
            1600,1628,1652,1683,1690,1698,1702,1704};
        static readonly float[] RailW={8,20,32,44,52,58,61,61,59,56,52,47,40,36,26,16,7};
        static Vector3 Rail(int k,float t) {
            float q=RailZ[k];
            float arch=1-Sq((q-1563)/153);
            float height=10.75f+14.1f*arch*(1-.77f*t*t);
            return V(8+RailW[k]*t,height,-q);
        }
        void Interchange() {
            int count=near?24:8;
            int step=near?1:2;
            for(int k=step;k<RailZ.Length;k+=step) {
                int j=k-step;
                for(int i=0;i<count;i++) {
                    float t=i*2f/count-1,f=(i+1)*2f/count-1;
                    Vector3 a=Rail(j,t),b=Rail(k,t),c=Rail(k,f),d=Rail(j,f);
                    Top(a,b,c,d,i%3==0?0x91b8bd:0x8bb1b8,18);
                    if(!near)continue;
                    Ribbon(Up(a,.092f),Up(b,.092f),.24f,0xbdd1ce);
                    Ribbon(Up(a,.1f),Up(d,.1f),.24f,0x799b9e);
                    var u=Up(Between(a,b,.5f),.1f);var v=Up(Between(d,c,.5f),.1f);
                    Ribbon(u,v,.14f,0x78989d);
                }
                for(int s=-1;s<=1;s+=2) {
                    Vector3 a=Rail(j,s),b=Rail(k,s);
                    Vector3 u=Up(a,-1.02f),v=Up(b,-1.02f);
                    var n=P(s,0);
                    Wall(a,b,v,u,n,Cream);
                    Wall(u-n*3,v-n*3,Y(v-n*3,6),Y(u-n*3,6),n,GlassBlue,18);
                    if(near) {
                        Wall(u,v,v-n*3,u-n*3,-Vector3.up,Alloy);
                        if(k>2 && k<14) {
                            Tube(Y(u+n*5,6.4f),u,.28f,Alloy);
                            Tube(Y(u+n*5,6.4f),Y(u-n*1.2f,6.4f),.42f,Alloy);
                        }
                    }
                }
            }
            for(int s=-1;s<=1;s+=2) {
                int j=s==1?0:RailZ.Length-1;
                var a=Rail(j,-1);var b=Rail(j,1);
                Wall(a,b,Y(b,6.3f),Y(a,6.3f),P(0,s),GlassBlue,18);
                Arrival(s);
                Planting(s);
                Approach(s);
                Median(s);
            }
            // The covered link runs under the departures deck. It leaves
            // clearance for the lower road as it enters the glass station.
            Vector3 x=V(3,11.62f,-1318),z=V(8,12.62f,-1462);
            Ribbon(x,z,31,0x9db3b4,18);
            for(int s=-1;s<=1;s+=2) {
                Vector3 u=x+P(s*15.35f,0),v=z+P(s*15.35f,0);
                Wall(u,v,Up(v,-4.25f),Up(u,-4.25f),P(s,0),GlassBlue,16);
                if(near)for(int j=0;j<5;j++)
                    Ribbon(Up(x,.13f)+P((j+.5f)*2.85f*s,0),Up(z,.13f)+P((j+.5f)*2.85f*s,0),.23f,Alloy);
            }
            Wall(Up(x-P(15.35f,0),-4.25f),Up(z-P(15.35f,0),-4.25f),
                Up(z+P(15.35f,0),-4.25f),Up(x+P(15.35f,0),-4.25f),-Vector3.up,Alloy,41);
        }
        static Vector3 Bed(float x,float edge,float height) {
            float t=Clamp(x/291,-1,1);
            float q=1580.5f+151.7f*edge*Mathf.Sqrt(Mathf.Max(0,1-t*t));
            return V(x,height,-q);
        }
        void Planting(int side) {
            // Green parking roof, low clerestory strips and planting ribbons.
            int n=near?36:13;
            for(int k=0;k<n;k++) {
                float u=side*290.92f*Mathf.Sin(k*Tau*.25f/n);
                float v=side*290.92f*Mathf.Sin((k+1)*Tau*.25f/n);
                var a=Bed(u,-1,6.5f);var b=Bed(v,-1,6.5f);
                var c=Bed(v,1,6.5f);var d=Bed(u,1,6.5f);
                Top(a,b,c,d,0x638039,35);
                Wall(a,b,Y(b,-.34f),Y(a,-.34f),P(0,1),0x585f5c,16);
                Wall(c,d,Y(d,-.34f),Y(c,-.34f),P(0,-1),0x585f5c,16);
                if(!near)continue;
                for(int j=-1;j<=1;j+=2) {
                    var start=j<0?a:d;var end=j<0?b:c;
                    Ribbon(Up(start,.24f),Up(end,.24f),2.6f,0x839a43,35);
                    var p=Up(start,-.92f);var q=Up(end,-.92f);
                    Wall(p,q,Up(q,.74f),Up(p,.74f),P(side*.4f,-j),Cream);
                }
            }
            for(int k=0;k<6;k++) {
                float off=84+k*34;
                BedStrip(side,off,off+3.2f,6.86f,0xa5b8b4,18);
                BedStrip(side,off+4.2f,off+10.5f,6.87f,k%2==0?0xb0ac38:0x8bab4b,35);
                BedStrip(side,off+12.5f,off+26.8f,6.84f,k%2==0?0x517039:0x4d733c,35);
                if(!near)continue;
                var a=Bed(side*(off+4.1f),-.925f,6.86f);
                var b=Bed(side*(off+4.1f),.925f,6.86f);
                Ribbon(a,b,.75f,0x364a45);
                for(int j=0;j<6;j++) {
                    var tree=Between(a,b,(j+.56f)/6)+P(side*14.5f,0);
                    Shrub(tree,1.45f+((k+j)%3)*.22f);
                }
            }
            Vector3 endA=Bed(side*290.92f,-1,6.5f),endB=Bed(side*290.92f,1,6.5f);
            Wall(endA,endB,Y(endB,-.34f),Y(endA,-.34f),P(side,0),0x585f5c,16);
        }
        void BedStrip(int side,float a,float b,float h,int col,int surface) {
            Top(Bed(side*a,-.934f,h),Bed(side*b,-.934f,h),Bed(side*b,.934f,h),
                Bed(side*a,.934f,h),col,surface);
        }
        void Shrub(Vector3 p,float radius) {
            // Shallow rounded planting clumps keep the platform sightlines clear.
            Vector3 t=Up(p,radius*.98f);
            for(int k=0;k<5;k++) {
                Vector3 a=p+Polar(radius,-.16f,k*Tau/5),b=p+Polar(radius,-.16f,(k+1)*Tau/5);
                var u=Up(Between(a,t,.43f),.42f);var v=Up(Between(b,t,.43f),.42f);
                Top(a,b,v,u,0x3e633c,35);Tri(t,u,v,0x517642,35);
            }
        }
        static readonly float[] DriveX={0,45,90,135,180,220,260,295,325,350,370,382,386,383,
            372,350,322,285,250,222,197,179,164,151,141};
        static readonly float[] DriveZ={1374,1375,1379,1385,1395,1406,1419,1434,1452,1472,1494,1518,1542,
            1569,1598,1629,1661,1698,1735,1769,1805,1842,1872,1901,1924};
        static Vector3 Drive(int k,int side) {
            float y=14.16f-13.9f*S(k,11,24);
            return V(DriveX[k]*side,y,-DriveZ[k]+14*(1-S(k,6,10)));
        }
        static Vector3 Offset(int k,int side) {
            if(k==0)return P(0,-1);
            var n=Normal(Drive(Math.Max(0,k-1),side)-Drive(Math.Min(k+1,DriveX.Length-1),side));
            return n*side;
        }
        const float DriveHalf=12.9f;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            for(int side=-1;side<=1;side+=2){
                for(int k=1;k<DriveX.Length;k++){
                    var a=Drive(k-1,side);var b=Drive(k,side);
                    var p=Offset(k-1,side)*DriveHalf;var q=Offset(k,side)*DriveHalf;
                    deck.Quad(Rotate(a-p,Spin),Rotate(b-q,Spin),Rotate(b+q,Spin),Rotate(a+p,Spin));
                }
            }
            return deck.Graded(origin,RoadFloor.Levels.First);
        }
        void Arrival(int side) {
            int step=near?1:2;
            for(int k=step;k<DriveX.Length;k+=step) {
                var u=Drive(k-step,side);var v=Drive(k,side);
                var n=Offset(k-step,side);var t=Offset(k,side);
                float w=near?DriveHalf:13;
                Top(u-n*w,v-t*w,v+t*w,u+n*w,0x515659,43);
                if(k<=8) {
                    var a=u-n*9.2f;var b=v-t*9.2f;
                    var p=u-n*35;var q=v-t*35;
                    Top(Up(a,.2f),Up(b,.2f),Up(q,.2f),Up(p,.2f),0xd3caba,43);
                    Wall(a,b,Up(b,.2f),Up(a,.2f),n,Cream,43);
                    if(near) {
                        Wall(Up(p,-1.17f),Up(q,-1.17f),Up(b,-1.17f),Up(a,-1.17f),-Vector3.up,Stone,43);
                        for(int i=1;i<4;i++) {
                            var g=Up(a-n*(5.32f*i),.258f);var h=Up(b-t*(5.32f*i),.258f);
                            Ribbon(g,h,.18f,0xabaa9d,43);
                        }
                    }
                }
                if(near)Wall(Up(u-n*w,-1.17f),Up(v-t*w,-1.17f),Up(v+t*w,-1.17f),
                    Up(u+n*w,-1.17f),-Vector3.up,Stone,43);
                for(int j=-1;j<=1;j+=2) {
                    var a=u+n*(j*w);var b=v+t*(j*w);
                    if(j<0 && k<=8)continue;
                    Wall(Up(a,.86f),Up(b,.86f),Up(b,-1.17f),Up(a,-1.17f),n*j,0xbebdb2,43);
                    if(near) {
                        Ribbon(Up(a,.87f),Up(b,.87f),.64f,Cream);
                        Wall(a,b,Up(b,.86f),Up(a,.86f),-n*j,0xbebdb2,43);
                        if(k<=11) {
                            Tube(Up(a,1.34f),Up(b,1.34f),.084f,Alloy);
                            for(int i=0;i<5;i++) {
                                var post=Between(a,b,i*.2f);
                                Tube(Up(post,.84f),Up(post,1.36f),.074f,Alloy);
                            }
                        }
                    }
                }
                if(!near)continue;
                if(u.y>2.1f && k>1) {
                    Tube(Y(u,-.32f),Up(u,-1),.87f,Stone,6);
                    Tube(Up(u-n*9.7f,-1.04f),Up(u+n*9.7f,-1.04f),.85f,Stone);
                }
                for(int lane=-2;lane<=2;lane++) {
                    var a=Up(u+n*(lane*4.51f),.086f);var b=Up(v+t*(lane*4.51f),.086f);
                    for(int j=0;j<4;j++)
                        Ribbon(Between(a,b,j*.25f),Between(a,b,j*.25f+.148f),.23f,Cream);
                }
                if(k<=8) {
                    var a=Up(u-n*10.83f,.23f);var b=Up(v-t*10.83f,.23f);
                    Ribbon(a,b,.47f,0xd1ad50,43);
                    int posts=Math.Max(4,(int)Math.Round((a-b).magnitude/3.35f));
                    for(int j=0;j<posts;j++) {
                        float f=(j+.5f)/posts;
                        if(k%2==0 && f>.24f && f<.51f)continue;
                        Vector3 p=Between(a,b,f)+Between(n,t,f)*.85f;
                        Tube(p,Up(p,.98f),.134f,0x788083,5);
                        Tube(Up(p,.75f),Up(p,.89f),.144f,0xdcc988,5);
                    }
                    if(k%2==0)for(int j=0;j<6;j++) {
                        var p=Between(u,v,.28f+.038f*j);
                        Ribbon(Up(p-n*8,.11f),Up(p+n*7,.11f),.74f,Cream);
                    }
                }
            }
            int count=near?44:18;
            for(int j=0;j<count;j++) {
                float a=j*(Tau*.5f/count),b=(j+1)*(Tau*.5f/count);
                Vector3 u=V(side*308*Mathf.Sin(a),.18f,-1582+170*Mathf.Cos(a));
                Vector3 v=V(side*308*Mathf.Sin(b),.18f,-1582+170*Mathf.Cos(b));
                var n=Normal(v-u)*side;
                Ribbon(u,v,19.5f,0x54595d,43);
                if(near) {
                    Ribbon(Up(u,.13f)+n*9,Up(v,.13f)+n*9,.43f,Cream);
                    Ribbon(Up(u,.1f),Up(Between(u,v,.62f),.1f),.26f,0xd9d8c9);
                }
            }
        }
        void Approach(int side) {
            // Airport Express guideways leave the oval on a slender viaduct.
            Vector3 a=V(8+side*5.35f,7.55f,-1663),b=V(7+side*5.35f,7.83f,-1912);
            Ribbon(a,b,9.76f,0xa4a49b,43);
            Wall(a+P(side*4.8f,0),b+P(side*4.8f,0),Up(b+P(side*4.8f,0),-1.4f),
                Up(a+P(side*4.8f,0),-1.4f),P(side,0),Stone,43);
            if(near) {
                for(int j=0;j<7;j++) {
                    Vector3 p=Between(a,b,(j+.64f)/7);
                    Tube(Y(p,-.2f),p,.86f,Stone,6);
                }
                for(int j=-1;j<=1;j+=2)
                    Ribbon(Up(a,.19f)+P(j*1.13f,0),Up(b,.19f)+P(j*1.13f,0),.31f,0x505457);
            }
            var p0=V(side*24,.19f,-1777);var p1=V(side*140,.19f,-1778);
            var p2=V(side*129,.19f,-1868);var p3=V(side*31,.19f,-1910);
            Top(p0,p1,p2,p3,0x66853d,35);
            if(!near)return;
            for(int i=0;i<3;i++) {
                var u=Between(p0,p1,.24f+i*.28f);var v=Between(p3,p2,.24f+i*.28f);
                Ribbon(Up(u,.1f),Up(Between(u,v,.87f-i*.17f),.1f),6.7f,0xaba842,35);
                for(int k=0;k<4;k++)Shrub(Between(u,v,.14f+.16f*k)+P(side*10,0),1.78f);
            }
        }
        static Vector3 Verge(int side,float angle,float r,float y) {
            return V(side*(308+r)*Mathf.Sin(angle),y,-1582+(170+r)*Mathf.Cos(angle));
        }
        void Median(int s) {
            // A crescent of low planting separates the lower curb road from
            // the outer ramp. It stops short of both throat intersections.
            int steps=near?38:14;
            for(int k=0;k<steps;k++) {
                float t=k/(float)steps,u=(k+1f)/steps;
                float a=.52f+t*2.02f,b=.52f+u*2.02f;
                float w=11.7f+19*Mathf.Sin(t*Tau*.5f),v=11.7f+19*Mathf.Sin(u*Tau*.5f);
                var p=Verge(s,a,11.1f,.24f);var q=Verge(s,b,11.1f,.24f);
                var x=Verge(s,a,w,.24f);var z=Verge(s,b,v,.24f);
                Top(p,q,z,x,0x5b7939,35);
                var m=Verge(s,a,w+1,.12f);var n=Verge(s,b,v+1,.12f);
                var h=Verge(s,a,w+14,.12f);var j=Verge(s,b,v+14,.12f);
                Top(m,n,j,h,0x5a5e60,43);
                if(!near)continue;
                Ribbon(Up(p,.09f),Up(q,.09f),.6f,0xbbb7ab,43);
                Ribbon(Up(h,.04f),Up(j,.04f),.24f,Cream);
                if(t>.16f && t<.93f) {
                    Ribbon(Up(x,.14f),Up(z,.14f),2.12f,0x9f9d37,35);
                    if(k%2==0)Shrub(Between(p,x,.54f),1.8f);
                }
            }
            // An open white apron flanks each guideway at the station mouth.
            var u0=V(8+s*10.3f,6.68f,-1641);var v0=V(8+s*10.3f,6.68f,-1725);
            var u1=V(8+s*53,6.68f,-1641);var v1=V(8+s*18.5f,6.68f,-1725);
            Top(u0,v0,v1,u1,0xd5d1c2,43);
            if(!near)return;
            for(int k=0;k<5;k++) {
                var p=Between(u1,v1,.08f+.17f*k)+P(5.2f*s,0);
                Shrub(p,2.2f);
                Shrub(p+P(2.7f*s,3),1.44f);
            }
        }


        // Surveyed segment endpoints and a bit mask. 1 is a facade root,
        // 2 marks a door arm and 4 marks a shared branch junction.
        static readonly float[] Gates={
            386.0f,-1445.6f,420.5f,-1465.1f,1, // w1351979443
            420.5f,-1465.1f,452.7f,-1407.8f,0, // w1351979443
            360.9f,-1404.0f,381.3f,-1365.8f,1, // w1351979444
            300.1f,-1367.1f,321.3f,-1329.9f,1, // w1351979445
            215.3f,-1306.1f,235.9f,-1282.8f,1, // w1351979446
            168.0f,-1258.1f,192.3f,-1239.4f,1, // w1351979447
            122.3f,-1195.4f,151.7f,-1178.8f,1, // w1351979448
            86.8f,-1120.8f,119.3f,-1113.1f,1, // w1351979449
            65.4f,-1031.1f,106.0f,-1026.8f,1, // w1351979450
            61.4f,-934.9f,106.2f,-935.8f,1, // w1351979451
            61.7f,-839.0f,104.3f,-838.4f,5, // w1351979452
            61.9f,-754.2f,100.7f,-754.8f,5, // w1351979453
            62.2f,-644.4f,102.2f,-645.5f,5, // w1351979454
            62.5f,-547.6f,100.9f,-547.4f,5, // w1351979455
            -34.7f,-518.1f,-34.2f,-464.9f,1, // w1351979456
            -34.2f,-464.9f,-99.0f,-464.3f,4, // w1351979456
            -63.5f,-558.0f,-97.5f,-558.1f,5, // w1351979462
            -63.3f,-669.3f,-97.3f,-668.8f,5, // w1351979464
            -64.0f,-765.8f,-97.5f,-765.9f,5, // w1351979466
            -97.5f,-765.9f,-106.4f,-770.1f,0, // w1351979467
            -64.5f,-849.6f,-99.1f,-849.6f,5, // w1351979468
            -64.4f,-947.5f,-99.2f,-946.4f,5, // w1351979470
            -99.2f,-946.4f,-106.7f,-950.9f,0, // w1351979471
            -75.0f,-1068.9f,-112.8f,-1060.9f,1, // w1351979472
            -95.6f,-1131.6f,-124.3f,-1120.9f,1, // w1351979473
            -133.6f,-1202.4f,-157.2f,-1188.4f,1, // w1351979474
            -172.9f,-1254.9f,-193.2f,-1237.9f,1, // w1351979475
            -249.5f,-1328.9f,-271.5f,-1297.7f,1, // w1351979476
            -318.6f,-1373.2f,-339.3f,-1338.1f,1, // w1351979477
            -377.5f,-1408.1f,-399.2f,-1371.6f,1, // w1351979478
            -33.3f,190.5f,-33.6f,204.8f,1, // w1491055045
            -33.6f,204.8f,-95.3f,205.3f,4, // w1491055045
            -95.3f,205.3f,-101.8f,205.4f,0, // w1491055045
            -60.9f,136.8f,-96.0f,136.6f,5, // w1491055048
            -96.0f,136.6f,-102.4f,136.6f,0, // w1491055048
            -60.3f,52.6f,-94.5f,52.3f,5, // w1491055050
            -94.5f,52.3f,-102.8f,52.2f,0, // w1491055050
            -60.8f,-43.1f,-94.5f,-42.1f,5, // w1491055831
            -94.5f,-42.1f,-101.6f,-42.0f,4, // w1491055831
            -101.6f,-42.0f,-103.6f,-41.9f,0, // w1491055831
            -61.3f,-127.2f,-95.3f,-127.0f,5, // w1491055834
            -95.3f,-127.0f,-103.7f,-127.0f,4, // w1491055834
            -103.7f,-127.0f,-112.8f,-126.9f,0, // w1491055834
            61.4f,136.4f,97.1f,136.8f,5, // w1491055837
            97.1f,136.8f,108.1f,137.0f,0, // w1491055837
            97.1f,136.8f,111.5f,156.3f,0, // w1491055838
            111.5f,156.3f,113.8f,163.1f,0, // w1491055838
            61.1f,-16.5f,99.2f,-16.0f,5, // w1491056158
            99.2f,-16.0f,108.9f,-15.9f,0, // w1491056158
            61.3f,52.6f,98.6f,53.1f,5, // w1491056160
            98.6f,53.1f,108.0f,53.2f,0, // w1491056160
            60.9f,-127.4f,97.6f,-127.4f,5, // w1491056162
            97.6f,-127.4f,105.4f,-127.5f,4, // w1491056162
            105.4f,-127.5f,107.0f,-130.7f,0, // w1491056163
            107.0f,-130.7f,113.6f,-130.7f,0, // w1491056163
            33.2f,-192.3f,33.8f,-211.1f,1, // w1491056165
            33.8f,-211.1f,98.1f,-210.7f,4, // w1491056165
            98.1f,-210.7f,105.7f,-210.6f,4, // w1491056165
            105.7f,-210.6f,106.9f,-213.7f,0, // w1491056167
            106.9f,-213.7f,112.3f,-214.0f,0, // w1491056167
            112.3f,-214.0f,112.6f,-211.5f,0, // w1491056167
            395.0f,1440.5f,397.7f,1440.9f,1, // w1491058941
            397.7f,1440.9f,397.2f,1512.0f,4, // w1491058941
            397.2f,1512.0f,397.2f,1518.7f,0, // w1491058941
            -345.6f,1390.4f,-366.9f,1351.0f,1, // w1491059116
            -274.2f,1348.9f,-295.4f,1309.0f,1, // w1491059117
            -177.6f,1274.8f,-209.2f,1243.7f,1, // w1491059118
            -120.4f,1200.0f,-156.0f,1176.6f,1, // w1491059119
            -80.2f,1113.2f,-122.1f,1100.1f,1, // w1491059120
            -59.2f,1009.6f,-94.0f,1005.6f,5, // w1491059121
            -94.0f,1005.6f,-101.8f,1004.8f,0, // w1491059121
            -56.8f,926.8f,-94.3f,927.0f,5, // w1491059123
            -94.3f,927.0f,-101.6f,927.0f,0, // w1491059123
            -58.3f,829.2f,-92.4f,829.0f,5, // w1491059684
            -92.4f,829.0f,-100.8f,829.1f,0, // w1491059684
            -58.4f,760.2f,-94.2f,759.8f,5, // w1491059686
            -94.2f,759.8f,-101.3f,759.8f,0, // w1491059686
            -58.4f,703.6f,-93.3f,703.9f,5, // w1491059688
            -93.3f,703.9f,-101.3f,704.0f,0, // w1491059688
            -58.5f,621.1f,-94.2f,620.8f,5, // w1491059690
            -94.2f,620.8f,-103.6f,620.7f,0, // w1491059690
            -59.0f,538.9f,-95.6f,537.5f,5, // w1491059692
            -95.6f,537.5f,-102.4f,537.2f,0, // w1491059692
            35.6f,515.8f,36.1f,458.6f,1, // w1491077925
            36.1f,458.6f,101.1f,459.0f,4, // w1491077925
            62.6f,552.8f,101.5f,553.2f,1, // w1491077927
            101.5f,553.2f,104.0f,553.2f,4, // w1491077927
            104.0f,553.2f,109.8f,553.3f,0, // w1491077927
            62.9f,662.8f,102.6f,663.5f,5, // w1491077928
            102.6f,663.5f,110.3f,663.5f,0, // w1491077928
            63.3f,760.2f,102.1f,759.9f,5, // w1491077930
            102.1f,759.9f,109.9f,759.9f,4, // w1491077930
            63.7f,843.2f,102.4f,843.1f,5, // w1491078057
            102.4f,843.1f,109.6f,843.1f,4, // w1491078057
            109.6f,843.1f,115.6f,843.0f,0, // w1491078057
            63.4f,940.7f,103.1f,940.3f,5, // w1491078060
            103.1f,940.3f,109.9f,940.3f,4, // w1491078060
            109.9f,940.3f,117.3f,940.2f,0, // w1491078060
            294.7f,1355.0f,315.7f,1321.9f,5, // w1491078063
            315.7f,1321.9f,322.3f,1311.6f,0, // w1491078063
            226.5f,1310.4f,251.3f,1280.2f,5, // w1491078065
            251.3f,1280.2f,257.0f,1273.4f,0, // w1491078065
            142.2f,1220.1f,173.7f,1199.7f,5, // w1491078363
            173.7f,1199.7f,181.5f,1194.7f,0, // w1491078363
            97.2f,1142.9f,132.8f,1126.2f,5, // w1491078365
            132.8f,1126.2f,140.9f,1122.5f,0, // w1491078365
            70.4f,1049.6f,109.7f,1042.8f,5, // w1491078367
            109.7f,1042.8f,117.5f,1041.5f,0, // w1491078367
            179.9f,1347.0f,164.2f,1373.8f,5, // w1491078369
            238.9f,1381.0f,222.3f,1411.7f,5, // w1491078371
            222.3f,1411.7f,218.3f,1419.1f,0, // w1491078371
            299.8f,1416.2f,283.4f,1442.9f,5, // w1491078374
            358.7f,1450.1f,342.9f,1478.8f,5, // w1491078812
            342.9f,1478.8f,338.1f,1487.5f,0, // w1491078812
            -111.2f,1314.8f,-94.5f,1343.3f,5, // w1491078816
            -94.5f,1343.3f,-90.7f,1349.8f,0, // w1491078816
            -170.5f,1349.1f,-154.7f,1377.4f,5, // w1491078818
            -154.7f,1377.4f,-150.7f,1384.5f,0, // w1491078818
            -230.7f,1384.0f,-215.4f,1412.5f,5, // w1491078821
            -291.1f,1418.9f,-275.2f,1448.0f,5, // w1491078823
            -275.2f,1448.0f,-270.9f,1456.0f,0, // w1491078823
            -350.7f,1453.3f,-334.6f,1482.1f,5, // w1491079043
            -334.6f,1482.1f,-330.5f,1489.3f,0, // w1491079043
            452.7f,-1407.8f,439.4f,-1392.0f,2, // w1351979443
            381.3f,-1365.8f,373.0f,-1354.7f,2, // w1351979444
            321.3f,-1329.9f,306.9f,-1313.1f,2, // w1351979445
            235.9f,-1282.8f,229.3f,-1258.2f,2, // w1351979446
            192.3f,-1239.4f,186.7f,-1208.7f,2, // w1351979447
            151.7f,-1178.8f,145.0f,-1158.1f,2, // w1351979448
            119.3f,-1113.1f,115.3f,-1089.6f,2, // w1351979449
            106.0f,-1026.8f,116.9f,-1001.5f,2, // w1351979450
            106.2f,-935.8f,132.6f,-922.0f,2, // w1351979451
            104.3f,-838.4f,141.0f,-840.2f,2, // w1351979457
            104.3f,-838.4f,111.7f,-804.0f,2, // w1351979452
            100.7f,-754.8f,107.6f,-713.8f,2, // w1351979453
            100.7f,-754.8f,127.7f,-748.8f,2, // w1351979458
            102.2f,-645.5f,108.0f,-597.9f,2, // w1351979454
            102.2f,-645.5f,132.4f,-642.2f,2, // w1351979459
            100.9f,-547.4f,129.4f,-540.8f,2, // w1351979460
            100.9f,-547.4f,107.4f,-505.9f,2, // w1351979455
            -99.0f,-464.3f,-104.3f,-511.7f,2, // w1351979456
            -99.0f,-464.3f,-132.5f,-480.2f,2, // w1351979461
            -97.5f,-558.1f,-104.9f,-604.8f,2, // w1351979462
            -97.5f,-558.1f,-133.3f,-575.7f,2, // w1351979463
            -97.3f,-668.8f,-105.3f,-714.0f,2, // w1351979464
            -97.3f,-668.8f,-133.1f,-686.9f,2, // w1351979465
            -97.5f,-765.9f,-104.9f,-806.8f,2, // w1351979466
            -106.4f,-770.1f,-134.6f,-776.7f,2, // w1351979467
            -99.1f,-849.6f,-101.8f,-890.1f,2, // w1351979468
            -99.1f,-849.6f,-134.2f,-867.4f,2, // w1351979469
            -99.2f,-946.4f,-102.2f,-980.7f,2, // w1351979470
            -106.7f,-950.9f,-133.7f,-956.9f,2, // w1351979471
            -112.8f,-1060.9f,-128.4f,-1070.1f,2, // w1351979472
            -124.3f,-1120.9f,-136.4f,-1146.3f,2, // w1351979473
            -157.2f,-1188.4f,-175.2f,-1199.1f,2, // w1351979474
            -193.2f,-1237.9f,-214.0f,-1251.5f,2, // w1351979475
            -271.5f,-1297.7f,-289.7f,-1300.9f,2, // w1351979476
            -339.3f,-1338.1f,-362.1f,-1338.5f,2, // w1351979477
            -399.2f,-1371.6f,-424.7f,-1377.6f,2, // w1351979478
            -95.3f,205.3f,-99.7f,183.1f,2, // w1491055047
            -101.8f,205.4f,-113.8f,186.4f,2, // w1491055046
            -96.0f,136.6f,-101.1f,102.6f,2, // w1491055049
            -102.4f,136.6f,-121.4f,103.2f,2, // w1491055048
            -94.5f,52.3f,-104.6f,33.2f,2, // w1491055051
            -102.8f,52.2f,-115.4f,35.6f,2, // w1491055050
            -94.5f,-42.1f,-104.9f,-66.8f,2, // w1491055833
            -101.6f,-42.0f,-113.3f,-65.0f,2, // w1491055832
            -103.6f,-41.9f,-130.2f,-45.4f,2, // w1491055831
            -95.3f,-127.0f,-103.9f,-155.8f,2, // w1491055836
            -103.7f,-127.0f,-111.7f,-152.3f,2, // w1491055835
            -112.8f,-126.9f,-129.7f,-130.3f,2, // w1491055834
            108.1f,137.0f,126.2f,159.1f,2, // w1491055837
            99.2f,-16.0f,106.8f,3.8f,2, // w1491056159
            108.9f,-15.9f,119.3f,1.9f,2, // w1491056158
            98.6f,53.1f,104.3f,76.0f,2, // w1491056161
            108.0f,53.2f,119.9f,72.1f,2, // w1491056160
            97.6f,-127.4f,112.1f,-99.5f,2, // w1491056164
            105.4f,-127.5f,126.3f,-99.3f,2, // w1491056162
            113.6f,-130.7f,132.9f,-125.8f,2, // w1491056163
            98.1f,-210.7f,108.5f,-189.9f,2, // w1491056166
            105.7f,-210.6f,115.8f,-191.8f,2, // w1491056165
            112.6f,-211.5f,129.7f,-209.8f,2, // w1491056167
            397.2f,1512.0f,375.9f,1511.0f,2, // w1491078815
            -366.9f,1351.0f,-352.6f,1332.0f,2, // w1491059116
            -295.4f,1309.0f,-283.3f,1291.1f,2, // w1491059117
            -209.2f,1243.7f,-199.5f,1221.6f,2, // w1491059118
            -156.0f,1176.6f,-154.3f,1159.3f,2, // w1491059119
            -122.1f,1100.1f,-124.6f,1079.8f,2, // w1491059120
            -94.0f,1005.6f,-102.8f,977.9f,2, // w1491059122
            -101.8f,1004.8f,-114.9f,979.9f,2, // w1491059121
            -94.3f,927.0f,-97.4f,897.5f,2, // w1491059124
            -101.6f,927.0f,-110.9f,900.7f,2, // w1491059123
            -92.4f,829.0f,-102.3f,810.5f,2, // w1491059685
            -100.8f,829.1f,-112.8f,812.3f,2, // w1491059684
            -94.2f,759.8f,-102.8f,739.0f,2, // w1491059687
            -93.3f,703.9f,-105.1f,680.0f,2, // w1491059689
            -94.2f,620.8f,-105.3f,591.4f,2, // w1491059691
            -103.6f,620.7f,-117.6f,593.9f,2, // w1491059690
            -95.6f,537.5f,-98.4f,512.4f,2, // w1491059693
            -102.4f,537.2f,-112.4f,515.1f,2, // w1491059692
            101.1f,459.0f,135.4f,459.1f,2, // w1491077925
            101.1f,459.0f,105.9f,492.8f,2, // w1491077926
            104.0f,553.2f,110.0f,578.7f,2, // w1540829538
            109.8f,553.3f,115.4f,577.8f,2, // w1491077927
            102.6f,663.5f,106.0f,687.2f,2, // w1491077929
            110.3f,663.5f,114.1f,685.6f,2, // w1491077928
            102.1f,759.9f,108.3f,781.7f,2, // w1491077932
            109.9f,759.9f,117.5f,780.4f,2, // w1491077931
            109.9f,759.9f,135.8f,759.6f,2, // w1491077930
            102.4f,843.1f,107.3f,869.7f,2, // w1491078059
            109.6f,843.1f,118.7f,866.9f,2, // w1491078058
            115.6f,843.0f,138.9f,855.3f,2, // w1491078057
            103.1f,940.3f,108.6f,963.1f,2, // w1491078062
            109.9f,940.3f,119.8f,961.4f,2, // w1491078061
            117.3f,940.2f,132.8f,945.1f,2, // w1491078060
            315.7f,1321.9f,348.3f,1329.6f,2, // w1491078064
            322.3f,1311.6f,351.3f,1317.1f,2, // w1491078063
            251.3f,1280.2f,271.9f,1290.1f,2, // w1491078066
            257.0f,1273.4f,277.3f,1282.4f,2, // w1491078065
            173.7f,1199.7f,189.2f,1215.9f,2, // w1491078364
            181.5f,1194.7f,198.6f,1206.7f,2, // w1491078363
            132.8f,1126.2f,144.0f,1143.2f,2, // w1491078366
            140.9f,1122.5f,155.8f,1136.8f,2, // w1491078365
            109.7f,1042.8f,114.0f,1061.4f,2, // w1491078368
            117.5f,1041.5f,124.1f,1059.0f,2, // w1491078367
            164.2f,1373.8f,158.4f,1383.6f,2, // w1491078369
            164.2f,1373.8f,135.7f,1370.2f,2, // w1491078370
            222.3f,1411.7f,200.2f,1401.2f,2, // w1491078373
            218.3f,1419.1f,194.1f,1413.4f,2, // w1491078372
            283.4f,1442.9f,278.2f,1451.6f,2, // w1491078374
            283.4f,1442.9f,255.4f,1439.0f,2, // w1491078375
            342.9f,1478.8f,321.1f,1471.4f,2, // w1491078814
            338.1f,1487.5f,313.0f,1482.7f,2, // w1491078813
            -94.5f,1343.3f,-111.6f,1359.8f,2, // w1491078817
            -154.7f,1377.4f,-173.4f,1398.2f,2, // w1491078820
            -150.7f,1384.5f,-167.6f,1408.3f,2, // w1491078819
            -215.4f,1412.5f,-230.5f,1431.0f,2, // w1491078822
            -215.4f,1412.5f,-210.3f,1422.1f,2, // w1491078821
            -275.2f,1448.0f,-290.0f,1461.8f,2, // w1491079045
            -270.9f,1456.0f,-284.6f,1473.8f,2, // w1491079046
            -334.6f,1482.1f,-351.0f,1496.2f,2, // w1491079044
        };

        // All boundary vertices of the eight mapped stands, in metres.
        static readonly float[] ApronXY={
            // w324113002
            -573.279f,-442.114f,-572.291f,-755.695f,-581.118f,-831.912f,-581.939f,-1160.575f,
            -581.144f,-1166.319f,-580.048f,-1171.573f,-577.644f,-1176.081f,-575.527f,-1180.766f,
            -560.926f,-1206.186f,-571.581f,-1207.421f,-553.610f,-1239.192f,-547.754f,-1246.868f,
            -514.840f,-1304.415f,-452.885f,-1414.518f,-291.465f,-1321.423f,-251.811f,-1295.652f,
            -215.035f,-1264.553f,-193.192f,-1237.973f,-171.372f,-1212.555f,-157.260f,-1188.465f,
            -136.046f,-1155.836f,-121.738f,-1121.149f,-104.894f,-1063.080f,-95.925f,-1008.816f,
            -99.125f,-946.336f,-99.081f,-849.614f,-95.081f,-771.718f,-93.991f,-465.517f,
            -93.917f,-444.733f,-388.576f,-440.169f,-497.905f,-441.331f,-529.009f,-441.175f,
            // w324113003
            97.953f,-443.769f,95.077f,-1013.660f,104.041f,-1072.837f,117.944f,-1120.980f,
            143.395f,-1172.132f,180.009f,-1226.000f,192.263f,-1239.391f,221.148f,-1270.956f,
            235.853f,-1282.743f,261.261f,-1303.105f,294.914f,-1324.601f,321.275f,-1329.933f,
            355.581f,-1361.268f,449.792f,-1415.082f,485.820f,-1350.551f,500.104f,-1359.139f,
            557.706f,-1259.884f,580.305f,-1225.465f,591.135f,-1206.326f,591.351f,-1008.004f,
            592.561f,-661.016f,593.324f,-440.366f,523.175f,-441.398f,516.501f,-441.497f,
            512.121f,-441.564f,411.222f,-443.056f,
            // w324113004
            -365.731f,-232.043f,-267.826f,-231.898f,-204.675f,-234.017f,-95.870f,-233.843f,
            -98.217f,225.925f,-204.230f,226.002f,-266.617f,226.313f,-364.416f,225.841f,
            -365.727f,-230.128f,
            // w324113005
            102.715f,224.231f,102.819f,-232.921f,201.874f,-233.252f,280.841f,-232.877f,
            374.404f,-232.960f,374.822f,-134.593f,375.236f,-36.047f,376.108f,175.438f,
            376.136f,176.644f,376.311f,219.272f,376.328f,223.460f,376.336f,224.568f,
            280.370f,225.059f,201.867f,224.066f,
            // w324113006
            -408.111f,1272.806f,-358.807f,1354.124f,-287.216f,1313.137f,-257.269f,1294.627f,
            -228.417f,1272.711f,-174.081f,1219.603f,-151.130f,1184.756f,-120.043f,1124.901f,
            -100.410f,1064.078f,-91.271f,1000.600f,-91.504f,435.751f,-91.508f,434.183f,
            -202.869f,433.371f,-266.099f,434.009f,-373.537f,435.539f,-384.331f,435.688f,
            -403.237f,435.959f,-402.967f,744.490f,-385.541f,744.378f,-379.034f,750.592f,
            -374.224f,744.311f,-265.763f,746.364f,-264.795f,939.777f,-373.352f,941.690f,
            -385.261f,942.951f,-402.214f,943.206f,-402.213f,1150.742f,-384.006f,1150.848f,
            -350.008f,1127.202f,-316.170f,1085.988f,-315.695f,1073.371f,-272.371f,1073.732f,
            -277.581f,1088.767f,-298.334f,1123.154f,-327.626f,1154.893f,-374.978f,1186.530f,
            -407.810f,1203.613f,
            // w324113007
            97.433f,434.409f,150.464f,433.936f,206.095f,432.438f,281.415f,432.713f,
            376.973f,435.051f,392.631f,434.932f,410.099f,435.308f,411.036f,885.710f,
            393.499f,886.172f,384.662f,886.405f,364.663f,886.923f,364.801f,888.811f,
            284.171f,889.210f,287.970f,982.087f,288.269f,988.784f,296.510f,1083.199f,
            296.555f,1087.126f,310.778f,1108.626f,333.557f,1137.735f,341.397f,1144.536f,
            349.781f,1151.438f,375.908f,1169.270f,402.018f,1184.515f,412.477f,1188.978f,
            413.570f,1284.047f,371.711f,1358.533f,274.280f,1301.497f,220.243f,1258.155f,
            182.701f,1218.939f,156.004f,1176.564f,119.926f,1140.955f,105.820f,1106.792f,
            96.865f,1078.271f,92.199f,1059.956f,88.617f,1040.981f,84.577f,1009.470f,
            83.272f,980.132f,83.148f,950.560f,81.501f,694.987f,85.628f,565.198f,
            85.804f,544.775f,88.017f,510.637f,84.254f,474.543f,
            // w324113008
            -41.002f,1500.434f,-40.890f,1441.436f,-105.806f,1333.792f,-388.104f,1496.919f,
            -387.552f,1522.640f,-314.273f,1641.760f,-304.192f,1645.654f,-271.031f,1706.111f,
            -243.268f,1690.547f,-210.285f,1684.402f,-110.148f,1625.850f,-110.487f,1575.747f,
            -135.765f,1533.624f,-117.162f,1522.781f,-109.329f,1521.214f,-101.860f,1521.160f,
            -92.996f,1522.827f,-84.936f,1525.759f,
            // w370823446
            50.402f,1479.408f,330.627f,1635.553f,393.002f,1517.410f,389.127f,1485.857f,
            111.054f,1334.254f,62.358f,1420.301f,
        };
        static readonly byte[] ApronFaces={
            // w324113002
            1,31,30,27,29,28,1,26,25,2,23,22,19,21,20,19,18,17,
            14,8,15,12,14,13,8,10,9,3,6,4,6,5,4,22,3,2,
            31,1,0,26,29,27,23,2,24,3,17,8,15,8,16,11,14,12,
            10,8,11,6,3,7,25,2,1,29,1,30,2,25,24,16,8,17,
            8,14,11,7,3,8,26,1,29,17,3,19,19,3,21,3,22,21,
            // w324113003
            52,55,54,54,53,52,51,50,49,48,47,46,46,45,44,43,42,41,
            38,40,39,51,37,36,51,35,34,57,33,32,55,52,56,43,49,48,
            43,48,46,46,44,43,40,43,41,35,51,36,51,34,33,57,56,52,
            49,43,40,49,40,51,37,51,38,33,57,52,40,38,51,33,52,51,
            // w324113004
            64,66,65,62,60,63,60,62,61,66,64,59,66,59,58,59,63,60,
            63,59,64,
            // w324113005
            77,79,78,79,75,74,69,72,70,72,71,70,67,73,68,73,67,80,
            76,79,77,75,79,76,72,69,73,68,73,69,73,79,74,79,73,80,
            // w324113006
            81,82,83,115,84,85,114,86,87,112,88,89,102,91,93,91,92,93,
            101,94,95,99,96,97,97,98,99,99,100,101,106,111,105,109,106,107,
            107,108,109,109,110,111,116,117,81,116,83,84,113,87,88,102,93,94,
            101,95,96,96,99,101,105,111,104,106,109,111,83,116,81,114,85,86,
            91,102,90,94,101,102,104,111,103,84,115,116,103,90,102,103,111,112,
            85,114,115,112,90,103,87,113,114,90,112,89,88,112,113,
            // w324113007
            119,160,159,120,158,157,130,155,131,132,153,152,132,150,133,134,149,148,
            134,148,147,136,146,145,142,144,143,140,142,141,151,132,152,130,129,128,
            125,123,126,123,125,124,127,122,128,159,120,119,160,119,118,121,157,156,
            150,132,151,149,133,150,138,145,144,139,142,140,122,126,123,157,121,120,
            120,159,158,153,132,154,144,142,139,126,122,127,128,121,130,149,134,133,
            144,139,138,121,128,122,145,138,137,121,156,130,145,137,136,155,130,156,
            146,136,135,154,131,155,146,135,147,131,154,132,147,135,134,
            // w324113008
            174,162,163,173,164,165,165,166,167,167,168,169,172,170,171,170,172,173,
            177,178,161,173,163,164,170,167,169,167,170,173,162,177,161,167,173,165,
            177,162,176,163,173,174,176,162,175,162,174,175,
            // w370823446
            182,180,181,184,182,183,182,184,179,180,182,179,
        };

        // Surveyed service lanes clipped inside the apron boundaries.
        static readonly float[] ServiceLanes={
            2,-96.42f,634.40f,-228.47f,633.68f, // w90947425
            2,88.08f,645.36f,232.88f,645.75f, // w90947479
            4,63.47f,1440.02f,113.96f,1439.70f,121.24f,1441.88f,355.43f,1577.87f, // w90947481
            11,406.32f,1286.74f,404.39f,1282.25f,331.77f,1241.44f,281.84f,1206.32f,251.17f,1172.08f,232.73f,1144.26f,215.72f,1113.54f,202.55f,1080.26f,194.72f,1048.10f,190.34f,1013.48f,188.35f,440.99f, // w90947481
            11,-180.41f,441.77f,-179.28f,1017.42f,-184.07f,1051.80f,-193.10f,1087.97f,-205.24f,1117.30f,-223.06f,1150.13f,-240.60f,1175.13f,-271.10f,1208.33f,-343.19f,1256.23f,-389.48f,1281.84f,-394.06f,1286.34f, // w120521597
            2,-309.62f,1165.86f,-223.22f,1260.64f, // w370848994
            2,107.77f,-32.21f,231.11f,-31.62f, // w370848998
            2,-101.90f,-31.52f,-230.77f,-30.45f, // w370848999
            2,-96.50f,441.45f,-217.56f,441.62f, // w626018526
            2,220.35f,440.84f,114.41f,439.26f, // w626018531
            2,407.96f,1283.82f,407.92f,1227.75f, // w626018547
            3,317.75f,1165.30f,281.84f,1206.32f,236.52f,1264.80f, // w626018547
            4,-345.20f,1581.95f,-107.09f,1442.01f,-100.33f,1439.64f,-47.61f,1439.98f, // w662896241
            2,-100.33f,1439.64f,-100.27f,1504.86f, // w662896242
            2,-223.38f,-450.48f,-98.94f,-451.31f, // w757208430
            2,102.91f,-451.87f,226.53f,-449.70f, // w757208430
            2,232.19f,-658.48f,101.87f,-658.38f, // w757208431
            9,491.25f,-1347.98f,486.40f,-1342.57f,284.42f,-1223.25f,255.92f,-1193.94f,231.33f,-1158.47f,204.72f,-1105.32f,197.37f,-1082.79f,185.26f,-1019.56f,185.87f,-449.57f, // w757208432
            3,248.37f,-1286.36f,294.10f,-1229.42f,338.57f,-1187.13f, // w757208433
            2,113.96f,1439.70f,114.21f,1505.35f, // w972752579
            9,-133.41f,220.95f,-173.16f,220.36f,-178.82f,216.93f,-181.72f,203.06f,-180.90f,-31.11f,-182.89f,-218.08f,-181.34f,-222.69f,-177.38f,-226.43f,-136.41f,-228.91f, // w972760025
            10,-183.56f,-450.71f,-185.04f,-1001.16f,-186.51f,-1029.96f,-191.90f,-1066.33f,-201.17f,-1098.77f,-213.78f,-1130.34f,-240.50f,-1173.75f,-266.37f,-1204.61f,-309.12f,-1241.92f,-487.78f,-1342.31f, // w972760027
            2,-233.36f,-658.81f,-99.68f,-659.87f, // w972760028
            6,107.72f,216.54f,174.84f,216.88f,180.98f,215.85f,187.55f,207.15f,186.66f,-219.92f,184.32f,-228.19f, // w1086988165
            2,89.66f,595.73f,89.03f,645.38f, // w1491081085
        };

        static Vector3 RampPoint(int id) {return V(ApronXY[id*2],-.014f,ApronXY[id*2+1]);}
        void Aprons() {
            // Decorative grade, always below the primary departure surface.
            // Eight disjoint surveyed outlines, no plate across a live lane.
            for(int i=0;i<ApronFaces.Length;i+=3)
                Tri(RampPoint(ApronFaces[i]),RampPoint(ApronFaces[i+1]),RampPoint(ApronFaces[i+2]),0x949592,43);
            if(!near)return;
            for(int k=0;k<ServiceLanes.Length;) {
                int n=(int)ServiceLanes[k++];
                var a=V(ServiceLanes[k],-.006f,ServiceLanes[k+1]);k+=2;
                for(int t=1;t<n;t++) {
                    var b=V(ServiceLanes[k],-.006f,ServiceLanes[k+1]);k+=2;
                    var side=Normal(b-a);
                    Ribbon(a,b,5.45f,0x737877,43);
                    for(int j=-1;j<=1;j+=2) {
                        var d=side*(2.47f*j);
                        Ribbon(Up(a+d,.013f),Up(b+d,.013f),.19f,0xd5d2c5);
                    }
                    a=b;
                }
            }
        }
        public static bool Covers(float east,float north) {
            if(Math.Abs(east)>730 || Math.Abs(north)>1970)return false;
            Vector3 p=Rotate(P(east,north),-Spin);
            float q=Math.Abs(p.z);
            if(q<207) {
                float x=Math.Abs(p.x-Centre(D));
                return x<=61 && q<=180+Mathf.Max(0,x-14)*.5532f && (q<60 || x>=13.8f);
            }
            if(p.z<-1440 && p.z>=-1705) {
                int j=1;while(j<RailZ.Length-1 && RailZ[j]<q)j++;
                float t=T(q,RailZ[j-1],RailZ[j]);
                if(Math.Abs(p.x-8)<=RailW[j-1]+t*(RailW[j]-RailW[j-1]))return true;
            }
            if(q<499 || q>1475)return false;
            int hall=p.z<0?C:E;
            float offset=Math.Abs(p.x-Centre(hall));
            if(q<950)return offset>=13.5f && offset<=Shoulder(hall,q) &&
                q>=530-(offset-14)*.648f;
            return offset<=Shoulder(hall,q) && offset>=Back(hall,q);
        }
    }
}
