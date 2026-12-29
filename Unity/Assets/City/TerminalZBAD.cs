using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil
{
    public sealed partial class Batch {
        // One triangular light. The third barycentric coordinate is 1-u-v.
        internal void DaxingLight(Vector3 a,Vector3 b,Vector3 c,int tint,byte gain) {
            int i=V.Count;
            Tri(a,b,c,tint,52);
            uv[i]=Vector2.right;uv[i+1]=Vector2.up;uv[i+2]=Vector2.zero;
            for(int j=i;j<i+3;j++)SetLamp(j,gain);
        }
    }

    // Beijing Daxing. The local frame is centred under the roof lantern.
    // Survey and boarding positions © OpenStreetMap contributors, ODbL 1.0.
    public sealed class TerminalZBAD : Form
    {
        public const double Lat=39.5101250, Lon=116.4108031;
        const float Spin=.122173048f, Tau=6.28318530718f, Degree=.01745329252f;
        const float Root=154f, Edge=88.91194f, NRoot=235f;
        const int Copper=0xcd895b, EdgeMetal=0xf0e9dc, Frame=0xd8d9d2;
        const int Joint=0x875337, RoofLight=0x34535f, Reveal=0x303e43;
        const int Reflect=0x507483, Plinth=0xa8a299, Under=0xc7bdad;
        readonly bool fine;
        readonly float cos,sin;
        TerminalZBAD(Batch target,Vector3 origin,float radians,bool detail) : base(target,origin,radians) {
            fine=detail;
            cos=Mathf.Cos(Spin+radians);
            sin=Mathf.Sin(Spin+radians);
        }
        public static void Build(Batch target,Vector3 origin,float radians,bool detail) {
            new TerminalZBAD(target,origin,radians,detail).Airport();
        }
        void Airport() {
            for(int i=0;i<6;i++) {
                Petal(i);
                Lantern(i);
                if(i==3)continue;
                Pier(i,-1);
                Pier(i,1);
                Garden(i);
            }
            Forecourt();
            Gates();
        }
        static Vector3 P(float x,float z) {return V(x,0,z);}
        static Vector3 Y(Vector3 p,float height) {p.y=height;return p;}
        static Vector3 Up(Vector3 p,float dy) {p.y+=dy;return p;}
        static float Sq(float f) {return f*f;}
        static float Range(float x,float a,float b) {return Mathf.Clamp01((x-a)/(b-a));}
        static float Fade(float x,float a,float b) {float t=Range(x,a,b);return t*t*(3f-2f*t);}
        static Vector3 Blend(Vector3 a,Vector3 b,float t) {return a+(b-a)*t;}
        static Vector3 Along(int i,float q,float v) {return Rotate(P(q,v),(i-1.5f)*Tau/6);}
        static Vector3 Normal(Vector3 v) {return P(-v.z,v.x).normalized;}
        static Vector3 Flat(Vector3 v) {return P(v.x,v.z);}
        static float Turning(Vector3 a,Vector3 b) {return a.z*b.x-a.x*b.z;}
        Vector3 At(Vector3 p) {return origin+V(cos*p.x-sin*p.z,p.y,sin*p.x+cos*p.z);}
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int colour,int surface=42) {
            m.Face(At(a),At(b),At(c),At(d),colour,surface);
        }
        void Top(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int colour,int surface=42) {
            if(Turning(b-a,d-a)>0)Face(a,b,c,d,colour,surface);
            else Face(a,d,c,b,colour,surface);
        }
        void Triangle(Vector3 a,Vector3 b,Vector3 c,int colour,int surface=42) {
            if(Turning(b-a,c-a)>0)m.Tri(At(a),At(b),At(c),colour,surface);
            else m.Tri(At(a),At(c),At(b),colour,surface);
        }
        void Light(Vector3 a,Vector3 b,Vector3 c,int tint,byte gain) {
            if(Turning(b-a,c-a)>0)m.DaxingLight(At(a),At(b),At(c),tint,gain);
            else m.DaxingLight(At(a),At(c),At(b),tint,gain);
        }
        void GlassRoof(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,byte gain) {
            Light(a,b,c,tint,gain);
            Light(a,c,d,tint,gain);
        }
        void Power(int first,byte gain) {
            for(int i=first;i<m.V.Count;i++)if(m.Powered(i))m.SetLamp(i,gain);
        }
        // Draw the mullions in the same direction on both sides of a pier.
        // Reversing all four vertices swaps the UV axes on one of the walls.
        void Pane(Vector3 loA,Vector3 loB,Vector3 hiA,Vector3 hiB,Vector3 normal,
                int bays,int rows,int tint,int surface=47,byte gain=205) {
            if(Vector3.Dot(Vector3.Cross(loB-loA,hiA-loA),normal)>0)
                m.Face(At(loA),At(loB),At(hiB),At(hiA),tint,surface,2.1f*bays,3.4f*rows);
            else m.Face(At(loB),At(loA),At(hiA),At(hiB),tint,surface,2.1f*bays,3.4f*rows);
            Power(m.V.Count-4,gain);
        }
        // The front of a curtain runs from left to right as seen from inside.
        void Wall(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 outwards,int colour,int surface=42) {
            if(Vector3.Dot(Vector3.Cross(b-a,d-a),outwards)>=0)Face(a,b,c,d,colour,surface);
            else Face(a,d,c,b,colour,surface);
        }
        void Strip(Vector3 a,Vector3 b,float width,int col,int style=41) {
            Vector3 u=Normal(b-a)*(width*.5f);
            Top(a-u,b-u,b+u,a+u,col,style);
        }
        void Rod(Vector3 a,Vector3 b,float r,int col,int sides=4) {
            Beam(Rotate(a,Spin),Rotate(b,Spin),r,col,41,sides);
        }
        static float Crown(Vector3 p) {
            float r=Mathf.Sqrt(p.x*p.x+p.z*p.z);
            float t=r/201f;
            return 20.6f+21.65f/(1+t*t*t)+1.7f*Mathf.Exp(-Sq((r-102f)/48f))
                +1.35f*Fade(r,430,588);
        }
        static Vector3 Shell(Vector3 p) {return Y(p,Crown(p));}
        static float Slot(float q) {
            float h=34.641016f/q;
            return 3.65f+16.35f*h*h*h*h+1.95f*Fade(q,280,440)+16.5f*Sq(Range(q,405,603));
        }
        static Vector3 Spine(int i,float q,int side) {
            return Shell(Along(i,q,side*Slot(q)));
        }
        static int Sheet(int n) {
            return n%4==0?0xc88555:n%4==1?0xd08d5d:n%4==2?0xcc895b:0xcd8b59;
        }
        static readonly float[] Heart={34.641016f,37,41,47,54,63,74,87,102,118,136,Root};
        static readonly float[] HeartFar={34.641016f,41,60,95,Root};
        static readonly float[] Shoulder={Root,169,186,202,219,NRoot};
        static readonly float[] ShoulderFar={Root,192,NRoot};
        // Each field is woven around an elliptical light well. The same
        // perimeter vertices are reused by the glazed radial slots and piers.
        void Petal(int i) {
            int j=(i+1)%6;
            bool fore=i==2 || i==3;
            var qs=fine?Heart:HeartFar;
            int n=fine?7:3;
            var border=new List<Vector3>(48);
            for(int k=0;k<qs.Length;k++)border.Add(Spine(i,qs[k],1));
            Vector3 a=Spine(i,Root,1),b=Spine(j,Root,-1);
            if(fore) {
                for(int k=1;k<2*n;k++)border.Add(Shell(Blend(a,b,k/(2f*n))));
            } else {
                Vector3 corner=Along(i,Root,Edge);
                for(int k=1;k<=n;k++)border.Add(Shell(Blend(a,corner,k/(float)n)));
                for(int k=1;k<n;k++)border.Add(Shell(Blend(corner,b,k/(float)n)));
            }
            for(int k=qs.Length-1;k>0;k--)border.Add(Spine(j,qs[k],-1));
            Vector3 axis=Along(i, .866025404f,.5f);
            Well(border,axis*102,axis,19.7f,14.1f);
            if(fore)Entrance(i==2?1:-1);
        }
        void Well(List<Vector3> outline,Vector3 o,Vector3 axis,float rx,float rz) {
            Vector3 tangent=Normal(axis);
            int n=outline.Count,steps=fine?7:2;
            var inner=new Vector3[n];
            for(int k=0;k<n;k++) {
                Vector3 v=Flat(outline[k])-o;
                float t=1/Mathf.Sqrt(Sq(Vector3.Dot(v,axis)/rx)+Sq(Vector3.Dot(v,tangent)/rz));
                inner[k]=Up(Shell(o+v*t),1.08f);
            }
            var point=Y(o,Crown(o)-.65f);
            Vector3 Field(Vector3 inside,Vector3 outside,float f){
                Vector3 p=WellPoint(inside,outside,f);
                if(f>=1)return p;
                // Sweep the rolled seams around the end of each light well.
                // Both boundaries stay fixed as the field turns between them.
                var d=Flat(inside-o);
                float turn=Vector3.Dot(d.normalized,tangent);
                var q=p+Normal(d)*(turn*rx*.13f*Mathf.Sin(Mathf.PI*f));
                return Up(q,Crown(q)-Crown(p));
            }
            for(int k=0;k<n;k++) {
                int l=(k+1)%n;
                Vector3 a=inner[k],b=inner[l];
                for(int t=1;t<=steps;t++) {
                    float s=t/(float)steps;
                    Vector3 c=Field(inner[k],outline[k],s),d=Field(inner[l],outline[l],s);
                    Top(a,b,d,c,Sheet(k),40);
                    if(fine)Strip(Up(a,.085f),Up(c,.085f),.25f,Joint);
                    a=c;b=d;
                }
                a=inner[k];b=inner[l];
                Vector3 x=Up(a,-2.45f),z=Up(b,-2.45f);
                Wall(a,b,z,x,o-Flat(a),Reveal,41);
                if(fine) {
                    Strip(Up(a,.13f),Up(b,.13f),.89f,0x614637);
                    Vector3 u=Up(Blend(point,x,.61f),.55f),v=Up(Blend(point,z,.61f),.55f);
                    // A second ring carries the diagonal lattice in each
                    // socket. The outer ring still meets the original reveal.
                    Vector3 g=Up(Blend(point,x,.33f),.38f),h=Up(Blend(point,z,.33f),.38f);
                    GlassRoof(x,z,v,u,0x385865,104);
                    GlassRoof(u,v,h,g,0x496573,121);
                    Light(point,g,h,0x60808f,144);
                    if(k%2==0) {
                        Strip(Up(x,.06f),Up(u,.06f),.21f,0x7e969c);
                        Strip(Up(u,.06f),Up(g,.06f),.19f,0x7e969c);
                        Strip(Up(g,.06f),Up(point,.06f),.14f,0x7e969c);
                    }
                } else Light(point,x,z,RoofLight,119);
            }
        }
        static Vector3 WellPoint(Vector3 a,Vector3 b,float t) {
            if(t>=1)return b;
            Vector3 v=Blend(a,b,t);
            return Y(v,Crown(v)+1.08f*Sq(1-t)+(b.y-Crown(b))*t*t);
        }
        // The eight pointed atrium columns terminate at roof level. The
        // daylight lattice sits higher and narrows into six radial ribbons.
        void Lantern(int i) {
            var qs=fine?Heart:HeartFar;
            Vector3 peak=V(0,45,0);
            Vector3 u=Up(Spine(i,qs[0],1),-.72f),v=Up(Spine(i,qs[0],-1),-.72f);
            // Triangular panels follow the domed lantern. Preserve the
            // adjoining roof edges and the 45 m apex at either detail level.
            int div=fine?7:2;
            Vector3 PaneAt(int row,int col) {
                float s=(float)row/div;
                return peak+(u-peak)*s+(v-u)*(col/(float)div);
            }
            for(int row=0;row<div;row++)for(int j=0;j<=row;j++) {
                var a=PaneAt(row,j);var b=PaneAt(row+1,j);var c=PaneAt(row+1,j+1);
                Light(a,b,c,0x496d83,169);
                if(j<row)Light(a,c,PaneAt(row,j+1),0x456677,159);
            }
            for(int k=1;k<qs.Length;k++)Glaze(i,qs[k-1],qs[k]);
            // Nested curved ribs make the six glass fans continuous across
            // the crown, including at the distant silhouette.
            for(int k=0;k<(fine?3:1);k++) {
                float t=.493f+.184f*k;
                var prev=Up(Blend(peak,u,t),.32f);
                int n=fine?8:3;
                for(int h=1;h<=n;h++) {
                    float s=h/(float)n;
                    var p=Up(Blend(peak,Blend(u,v,s),t+.085f*(1-Sq(2*s-1))),.32f);
                    Strip(prev,p,1.48f,EdgeMetal);prev=p;
                }
            }
            if(!fine)return;
            for(int side=-1;side<=1;side+=2) {
                Vector3 a=Up(Blend(peak,side>0?u:v,.292f),.32f);
                Vector3 c=Up(Blend(peak,side>0?u:v,.59f),.32f);
                Vector3 b=Up(Blend(peak,side>0?u:v,1),.32f);
                Strip(a,c,1.73f,EdgeMetal);
                Strip(c,b,1.55f,EdgeMetal);
                Vector3 d=Up(Blend(peak,side>0?v:u,.292f),.32f);
                if(side==1)Strip(a,d,1.8f,EdgeMetal);
                // A pair of sweeping diagonal ribs weave out from the
                // hexagonal eye and become the two rails in each ribbon.
                var join=Up(Blend(u,v,side>0?.36f:.64f),.34f);
                var control=Up(Blend(peak,Blend(u,v,side>0?.29f:.71f),.59f),.47f);
                var last=a;
                for(int k=1;k<=6;k++){
                    float t=k/6f;
                    var rib=Blend(Blend(a,control,t),Blend(control,join,t),t);
                    Strip(last,rib,1.59f,EdgeMetal);
                    last=rib;
                }
            }
        }
        void Glaze(int arm,float from,float to) {
            Vector3 a=Spine(arm,from,-1),b=Spine(arm,from,1),c=Spine(arm,to,1),d=Spine(arm,to,-1);
            Vector3 x=Up(a,-.72f),y=Up(b,-.72f),z=Up(c,-.72f),w=Up(d,-.72f);
            GlassRoof(x,y,z,w,RoofLight,(byte)(from<70?154:116));
            Wall(a,d,w,x,b-a,Reveal,41);Wall(b,c,z,y,a-b,Reveal,41);
            if(!fine)return;
            Strip(Up(x,.19f),Up(y,.19f),from<68?1.44f:.56f,from<100?EdgeMetal:Frame);
            for(int j=0;j<2;j++) {
                float s=j==0?.36f:.64f;
                Strip(Up(Blend(x,y,s),.17f),Up(Blend(w,z,s),.17f),from<80?1.38f:.23f,Frame);
            }
        }


        // Stations along a pier are measured from the lantern. The last
        // four sections turn the eave round each of the five open courts.
        static readonly float[] Q={Root,158,164,172,182,194,207,221,NRoot,252,270,290,311,333,356,380,404,428,452,474,495,515,534,550,563,574,583,591,598,603,606,607};
        static readonly float[] W={Edge,83.2f,77.2f,70.4f,64.2f,58.7f,54.3f,50.1f,46.9f,43.5f,40.9f,38.55f,36.75f,35.4f,34.8f,34.9f,35.9f,37.9f,40.75f,44.1f,48,52.35f,57.2f,62,66,69.35f,70.4f,69.4f,66.6f,62.35f,56.3f,49};
        static readonly float[] F={143,134,119,102.8f,88.8f,75.3f,64.6f,56.1f,50.8f,47.4f,46.6f,47.5f,50.4f,53.65f,58.1f,62.45f,66.2f,69.35f,70.4f,69.4f,66.6f,62.35f,56.3f,49};
        static bool Broad(int i,int side) {return (i==2 && side==1) || (i==4 && side==-1);}
        static float Span(int k,bool broad) {return broad?F[k-8]:W[k];}
        static Vector3 PierPoint(int i,int side,int k,float t) {
            bool broad=Broad(i,side);
            float q=Q[k],edge=Span(k,broad),s=Slot(q);
            Vector3 v=Shell(Along(i,q,side*(s+(edge-s)*t)));
            float fall=3.6f*Fade(q,Root,260)*(.91f*t*t+.09f*t);
            float lift=broad?3.9f*Fade(q,435,245)*t:0;
            return Up(v,lift-fall+1.35f*Fade(q,563,605)*t*t);
        }
        void Pier(int i,int side) {
            bool broad=Broad(i,side);
            int first=broad?8:0,n=fine?7:3;
            int prev=first;
            var rim=new List<Vector3>(35);
            rim.Add(PierPoint(i,side,first,1));
            for(int k=first+1;k<Q.Length;k++) {
                if(!fine && k%2==1 && k!=Q.Length-1 && k!=19)continue;
                float q=Q[k],b=Q[prev];
                if(side==1 && q<=474)Glaze(i,b,q);
                for(int j=0;j<n;j++) {
                    if(fine && broad && k>=13 && k<=15 && j>=2)continue;
                    Vector3 a=PierPoint(i,side,prev,j/(float)n);
                    Vector3 c=PierPoint(i,side,k,j/(float)n);
                    Vector3 d=PierPoint(i,side,k,(j+1f)/n);
                    Vector3 e=PierPoint(i,side,prev,(j+1f)/n);
                    Top(a,c,d,e,Sheet(j),40);
                    if(fine) {
                        Strip(Up(a,.08f),Up(c,.08f),j==0?.63f:.2f,Joint);
                        if(k%3==1)Strip(Up(c,.072f),Up(d,.072f),.16f,0xa06c48);
                    }
                }
                if(q>474) {
                    Vector3 a=Spine(i,b,side),c=Spine(i,q,side),outward=Along(i,0,-side);
                    Curtain(a,c,outward,outward,1.12f,false);
                }
                rim.Add(PierPoint(i,side,k,1));
                prev=k;
            }
            if(fine && broad)ForecourtWell(i,side);
            Vector3 end=Spine(i,Q[Q.Length-1],side);
            rim.Add(end);
            for(int k=0;k<rim.Count-1;k++) {
                Vector3 normalA=side*Normal(rim[k+1]-rim[Math.Max(0,k-1)]);
                Vector3 normalB=side*Normal(rim[Math.Min(k+2,rim.Count-1)]-rim[k]);
                if(k==0)normalA=broad?P(0,1):Flat(rim[k]).normalized;
                Curtain(rim[k],rim[k+1],normalA,normalB,6.7f,broad && k<(fine?6:3));
            }
            // Opposite sides of the northeast slot start at different stations.
            if(side==-1 && i==2)
                for(int k=1;k<Shoulder.Length;k++)Glaze(i,Shoulder[k-1],Shoulder[k]);
        }
        void ForecourtWell(int i,int side) {
            // Two smaller sockets at the outer ends of the check-in hall.
            // The surveyed openings coincide with the flared facade supports.
            Vector3 o=P(side*272,212);
            var line=new List<Vector3>(16);
            for(int t=2;t<=7;t++)line.Add(PierPoint(i,side,12,t/7f));
            for(int k=13;k<=15;k++)line.Add(PierPoint(i,side,k,1));
            for(int t=6;t>=2;t--)line.Add(PierPoint(i,side,15,t/7f));
            for(int k=14;k>=13;k--)line.Add(PierPoint(i,side,k,2f/7));
            for(int k=0;k<line.Count;k++) {
                Vector3 a=line[k],b=line[(k+1)%line.Count];
                Vector3 u=Flat(a-o).normalized,v=Flat(b-o).normalized;
                Vector3 c=Y(o+u*9.8f,24.65f),d=Y(o+v*9.8f,24.65f);
                Vector3 x=Blend(c,a,.42f),z=Blend(d,b,.42f);
                Top(a,b,z,x,Sheet(k),40);
                Top(x,z,d,c,Sheet(k),40);
                Strip(Up(a,.085f),Up(c,.085f),.22f,Joint);
                Vector3 r=Y(o+u*6.1f,19.8f),s=Y(o+v*6.1f,19.8f);
                Wall(c,d,s,r,-u,0x906345,40);
                Light(Y(o,18.9f),r,s,Reveal,87);
                Strip(Up(c,.09f),Up(d,.09f),.63f,EdgeMetal);
            }
        }
        void Curtain(Vector3 a,Vector3 b,Vector3 na,Vector3 nb,float depth,bool lobby) {
            // Rolled aluminium nosing, compound soffit and recessed curtain wall.
            Vector3 n=(na+nb).normalized;
            Vector3 e=Up(a,-.84f),f=Up(b,-.84f);
            Vector3 x=Up(a-na*depth,-(lobby?3.7f:2.48f));
            Vector3 z=Up(b-nb*depth,-(lobby?3.7f:2.48f));
            int first=m.V.Count;
            // White rolled edges and a warm, continuous up-lit soffit.
            Wall(a,b,f,e,n,EdgeMetal,31);
            if(fine) {
                Vector3 u=Up(a-na*(depth*.36f),-1.24f),v=Up(b-nb*(depth*.36f),-1.24f);
                var l=Up(a-na*(depth*.68f),lobby?-2.16f:-1.72f);
                var g=Up(b-nb*(depth*.68f),lobby?-2.16f:-1.72f);
                Wall(e,f,v,u,n-Vector3.up,0xe5dcca,31);
                Wall(u,v,g,l,n-Vector3.up,0xeedcc1,31);
                Wall(l,g,z,x,n-Vector3.up,0xf1d4a3,31);
                Strip(Up(a,.13f),Up(b,.13f),.58f,EdgeMetal);
            } else Wall(e,f,z,x,n-Vector3.up,0xf1d4a3,31);
            Power(first,lobby?(byte)171:(byte)109);
            float rake=depth>4f?1.34f:.18f;
            Vector3 p=Y(x+na*rake,-.6f),q=Y(z+nb*rake,-.6f);
            float pl=lobby?4.35f:4.48f;
            Vector3 r=Y(p,pl),s=Y(q,pl);
            Wall(p,q,s,r,n,Plinth,43);
            Vector3 sweepA=na*.22f,sweepB=nb*.22f;
            float band=lobby?15.9f:8.9f;
            int count=Math.Max(1,(int)Math.Round((a-b).magnitude/(lobby?2.85f:4.15f)));
            var t1=Blend(r,x,Range(band,pl,x.y));var t2=Blend(s,z,Range(band,pl,z.y));
            int panes=count*(lobby?1:2);
            int rows=Math.Max(1,(int)Math.Round(((x.y+z.y)*.5f-band)/3.4f));
            if(!fine){
                Pane(r,s,x,z,n,panes,rows+(lobby?3:1),Reflect,47,lobby?(byte)207:(byte)188);
                return;
            }
            Pane(r,s,t1,t2,n,panes,lobby?3:1,0x405e6b,47,176);
            Pane(t1,t2,x,z,n,panes,rows,Reflect,47,lobby?(byte)228:(byte)197);
            Vector3 h=t1+sweepA,j=t2+sweepB;
            Wall(h,j,Up(j,.62f),Up(h,.62f),n,Frame);
            Wall(x+sweepA,z+sweepB,Up(z+sweepB,-.65f),Up(x+sweepA,-.65f),n,Reveal,41);
            if(depth>4 && (b-a).sqrMagnitude>140) {
                Vector3 g=Blend(p+sweepA,q+sweepB,.29f),l=Blend(p+sweepA,q+sweepB,.71f);
                Wall(Y(g,.18f),Y(l,.18f),Y(l,3.32f),Y(g,3.32f),n,0x535d5e,40);
            }
            for(int k=0;k<count;k++) {
                float t=k/(float)count;
                Vector3 post=Blend(x+sweepA,z+sweepB,t);
                Vector3 basePoint=Blend(r+sweepA,s+sweepB,t);
                Vector3 d=Flat(b-a).normalized*(k==0?.235f:.107f);
                Wall(post-d,post+d,basePoint+d,basePoint-d,n,k==0?Frame:0x718084,41);
            }
        }
        static readonly float[] EntryX={132.01597f,118,98,77,58,44,31,22,16,12,9,7,5};
        static readonly float[] EntryZ={241.342f,244.1f,249.4f,253.1f,254.5f,254,251.5f,247.5f,242,235.2f,227.4f,218.8f,209};
        static Vector3 Front(int i,int side) {
            if(i==0)return PierPoint(side>0?2:4,side,QStart,1);
            var p=Shell(P(side*EntryX[i],EntryZ[i]));
            return Up(p,3.9f+6.3f*Fade(EntryX[i],145,45)-6.9f*Fade(EntryX[i],28,4));
        }
        const int QStart=8;
        void Entrance(int side) {
            int arm=side>0?2:4,n=fine?7:3;
            var outline=new List<Vector3>(44);
            var s=fine?Shoulder:ShoulderFar;
            for(int k=0;k<s.Length;k++)outline.Add(Spine(arm,s[k],side));
            for(int k=1;k<=n;k++)outline.Add(PierPoint(arm,side,QStart,k/(float)n));
            var rim=new List<Vector3>(13);
            rim.Add(Front(0,side));
            for(int k=1;k<EntryX.Length;k++) {
                if(!fine && k%2!=0)continue;
                Vector3 p=Front(k,side);
                if(fine){
                    // Sample the rolled entrance between surveyed stations.
                    // Both the copper field and its edge use this same vertex.
                    var prev=Front(k-1,side);
                    var lo=Front(Math.Max(0,k-2),side);
                    var hi=Front(Math.Min(EntryX.Length-1,k+1),side);
                    var mid=(prev+p)*.5625f-(lo+hi)*.0625f;
                    outline.Add(mid);rim.Add(mid);
                }
                outline.Add(p);rim.Add(p);
            }
            for(int k=3;k>=0;k--)outline.Add(Spine(3,Root+13*k,-side));
            var a=Spine(3,Root,-side);var b=Spine(arm,Root,side);
            for(int k=1;k<2*n;k++)outline.Add(Shell(Blend(a,b,k/(2f*n))));
            Well(outline,P(side*115,141),P(side*.635f,.7725f).normalized,29.6f,13.7f);
            for(int k=0;k<rim.Count-1;k++) {
                var na=k==0?P(0,1):Normal(rim[k-1]-rim[k+1])*side;
                var nb=Normal(rim[k]-rim[Math.Min(k+2,rim.Count-1)])*side;
                Curtain(rim[k],rim[k+1],na,nb,6.7f,true);
            }
            var last=rim[rim.Count-1];
            var endNormal=side*Normal(rim[rim.Count-2]-last);
            var corner=Up(last-endNormal*6.7f,-3.7f);
            var foot=Y(corner+endNormal*1.34f,-.6f);
            Pane(Y(last,.13f),Y(foot,.13f),last,corner,P(0,1),3,8,Reflect);
            if(fine) {
                Flare(P(side*16,229),30,5.4f);
                Flare(P(side*135,237),25.1f,4.35f);
                Flare(P(side*265,221),20.7f,4.9f);
            }
            if(side==1) {
                for(int k=0;k<4;k++)Glaze(3,Root+13*k,Root+13*(k+1));
                var x=Front(EntryX.Length-1,1);var z=Front(EntryX.Length-1,-1);
                var p=Up(Spine(3,206,1),-.72f);var q=Up(Spine(3,206,-1),-.72f);
                GlassRoof(x,z,p,q,RoofLight,129);
                Pane(Y(x,.13f),Y(z,.13f),x,z,P(0,1),5,9,Reflect);
            }
        }
        void Flare(Vector3 p,float high,float reach) {
            for(int k=0;k<10;k++) {
                var a=Polar(1,0,k*Tau/10);
                var b=Polar(1,0,(k+1)*Tau/10);
                var u=Y(p+a*1.52f,-.8f);var v=Y(p+b*1.52f,-.8f);
                for(int s=0;s<=4;s++) {
                    float f=.25f*s,r=1.18f+reach*f*f*f;
                    float y=high-10*Sq(1-f);
                    var x=Y(p+a*r,y);var z=Y(p+b*r,y);
                    Wall(u,v,z,x,a,0xdcd4c4,42);
                    u=x;v=z;
                }
            }
        }
        void Garden(int i) {
            // Each wing frames an actual tapered garden opening, about
            // 80 by 17–34 metres. The tip glazing looks through to the apron.
            float q=474;
            for(int k=20;k<Q.Length;k++) {
                if(!fine && k%2==1 && k!=Q.Length-1)continue;
                float r=Q[k];
                float half=Slot(q)+1.34f,end=Slot(r)+1.34f;
                Vector3 a=Along(i,q,half),b=Along(i,q,-half),c=Along(i,r,-end),d=Along(i,r,end);
                Top(Y(a,5.62f),Y(b,5.62f),Y(c,5.62f),Y(d,5.62f),r<=563?0x6e8951:0xb6b5a5,43);
                if(fine && r<=563) {
                    Strip(Y(Blend(a,b,.35f),5.73f),Y(Blend(d,c,.35f),5.73f),2.38f,0xd7ccb1,43);
                    Tree(Along(i,(r+q)*.5f,k%2==0?-4.3f:5.6f),5.6f,3.1f);
                }
                q=r;
            }
            Vector3 p=Spine(i,474,1),u=Spine(i,474,-1);
            Pane(Y(p,.13f),Y(u,.13f),p,u,Along(i,1,0),6,6,Reflect);
            p=Y(Spine(i,607,1),15);u=Y(Spine(i,607,-1),15);
            Pane(Y(p,.13f),Y(u,.13f),p,u,Along(i,1,0),16,4,Reflect);
            Strip(p,u,1.05f,EdgeMetal);
        }


        // North integrated service building. The bronze split roof narrows
        // over the transport hall and splays into two glazed fans at the ends.
        static readonly float[] RailZ={277,279,284,292,302,314,326,340,353,370,390,414,438,462,484,510,537,560,576,585,593,600,604};
        static readonly float[] RailW={54,65,73,77,76,68,56,45,37,32,30,30,32,35,41,49,60,69,73,72,68,59,49};
        static float RailGap(float z) {return 5.1f+15*Sq(Range(z,405,610))+13*Sq(Range(z,362,277));}
        static Vector3 Rail(int side,int k,float t) {
            float z=RailZ[k],w=RailW[k],gap=RailGap(z);
            return V(side*(gap+(w-gap)*t),24.2f+5*Sq(Range(z,446,277))
                    +3.7f*Sq(Range(z,406,604))-3.8f*t*t,z);
        }
        void Forecourt() {
            int n=fine?6:2;
            for(int s=-1;s<=1;s+=2) {
                int h=0;
                for(int k=1;k<RailZ.Length;k++) {
                    if(!fine && k%2!=0)continue;
                    for(int j=0;j<n;j++) {
                        float f=j/(float)n,t=(j+1f)/n;
                        var a=Rail(s,h,f);var b=Rail(s,k,f);
                        var c=Rail(s,k,t);var d=Rail(s,h,t);
                        bool pv=k>=14 && k<21 && (fine?(j==2 || j==3):j==1);
                        Top(a,b,c,d,pv?0x607983:Sheet(j),pv?18:40);
                        if(fine) {
                            Strip(Up(a,.09f),Up(b,.09f),.21f,Joint);
                            if(pv)Strip(Up(b,.14f),Up(c,.14f),.26f,Frame);
                        }
                    }
                    Vector3 x=Rail(s,h,0),y=Rail(s,k,0);
                    if(s==1) {
                        Vector3 a=Rail(-s,h,0),b=Rail(-s,k,0);
                        GlassRoof(a,b,y,x,RoofLight,114);
                        if(fine)Strip(Up(a,.08f),Up(x,.08f),.39f,Frame);
                    }
                    Vector3 u=Rail(s,h,1),v=Rail(s,k,1);
                    Vector3 na=s*Normal(Rail(s,Math.Max(0,h-1),1)-Rail(s,k,1));
                    Vector3 nb=s*Normal(Rail(s,h,1)-Rail(s,Math.Min(k+1,RailZ.Length-1),1));
                    Curtain(u,v,na,nb,4.4f,false);
                    h=k;
                }
                for(int k=0;k<RailZ.Length;k+=RailZ.Length-1) {
                    Vector3 normal=P(0,k==0?-1:1);
                    Curtain(Rail(s,k,0),Rail(s,k,1),normal,normal,4.4f,false);
                    Vector3 a=Rail(-s,k,0),b=Rail(s,k,0);
                    if(s>0)Pane(Y(a,.13f),Y(b,.13f),a,b,normal,13,8,Reflect);
                }
                Arrival(s);
            }
        }
        static Vector3 Drive(float x,int side,float offset) {
            float angle=Range(x,0,443);
            return V(side*x,15.5f-14.8f*Fade(x,220,465),267+157*angle*angle+offset);
        }
        const int DriveSteps=32;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            for(int side=-1;side<=1;side+=2){
                Vector3 Lane(float x,float offset)=>Rotate(Drive(x,side,offset),Spin);
                for(int i=0;i<DriveSteps;i++){
                    float a=449f*i/DriveSteps,b=449f*(i+1)/DriveSteps;
                    deck.Quad(Lane(a,-17.5f),Lane(b,-17.5f),Lane(b,12.5f),Lane(a,12.5f));
                }
            }
            return deck.Build(origin);
        }
        void Arrival(int s) {
            int steps=fine?DriveSteps:13;
            for(int k=0;k<steps;k++) {
                float x=449f*k/steps,z=449f*(k+1)/steps;
                Vector3 a=Drive(x,s,-17.5f),b=Drive(z,s,-17.5f);
                Vector3 c=Drive(z,s,12.5f),d=Drive(x,s,12.5f);
                Top(a,b,c,d,0x66696a,43);
                Wall(a,b,Up(b,-1.7f),Up(a,-1.7f),P(0,-1),Plinth,43);
                Wall(d,c,Up(c,-1.7f),Up(d,-1.7f),P(0,1),Plinth,43);
                if(k%(fine?2:1)==0 && a.y>3) {
                    var o=Blend(a,d,.5f);
                    Rod(Y(o,-.3f),Up(o,-1),1.18f,Plinth,5);
                    if(fine) {
                        Rod(Up(o,-4.5f),Up(Blend(a,d,.2f),-.9f),.65f,Plinth);
                        Rod(Up(o,-4.5f),Up(Blend(a,d,.8f),-.9f),.65f,Plinth);
                    }
                }
                if(!fine)continue;
                for(int j=0;j<4;j++) {
                    float t=.28f+.182f*j;
                    var u=Up(Blend(a,d,t),.1f);var v=Up(Blend(b,c,t),.1f);
                    Strip(u,Blend(u,v,.61f),.24f,0xe3e1cf);
                }
                Wall(d,c,Up(c,.89f),Up(d,.89f),P(0,1),EdgeMetal);
                Strip(Up(Drive(x,s,-14.1f),.21f),Up(Drive(z,s,-14.1f),.21f),6.45f,0xbcb8ab,43);
                // Passenger islands sit outside the continuous 18 m roadway.
                Strip(Up(Drive(x,s,11),.18f),Up(Drive(z,s,11),.18f),2.32f,0xbcb8ab,43);
                if(k<14 && k%3==0) {
                    // The passenger islands have individual shallow canopies
                    // supported off centre by inclined metal legs.
                    for(int j=-1;j<=1;j+=2) {
                        float station=x+20.1f,offset=j<0?-13.7f:11;
                        Vector3 center=Up(Drive(station,s,offset),5.98f);
                        Vector3 axis=(Drive(station+1,s,offset)-Drive(station-1,s,offset)).normalized;
                        var lat=Normal(axis);
                        Vector3 prev=V(0,0,0),last=V(0,0,0);
                        for(int h=0;h<=6;h++) {
                            float t=(h-3)/3f;
                            Vector3 r=Up(center+lat*(j<0?3.3f:2.64f)*t,-.77f*t*t);
                            Vector3 u=r-axis*16.7f,v=r+axis*16.7f;
                            if(h>0) {
                                Top(prev,last,v,u,0xbfc5c2,41);
                                Strip(Up(prev,.075f),Up(u,.075f),.28f,EdgeMetal);
                            }
                            prev=u;last=v;
                        }
                        for(int h=-1;h<=1;h+=2) {
                            var foot=Up(Drive(station+h*11,s,offset),.13f);
                            Rod(foot,Up(foot,5.77f)+lat*.56f,.26f,0x868c8b);
                        }
                    }
                }
                if(k>5 && k<17) {
                    Vector3 row=Y(Blend(c,d,.5f),.24f)+P(0,11);
                    Strip(Y(d,.22f)+P(0,11),Y(c,.22f)+P(0,11),8.2f,0x7b9255,43);
                    Tree(row,0,2.8f+.21f*((k+2)%4));
                }
            }
        }
        void Tree(Vector3 p,float lo,float height) {
            if(!fine)return;
            Rod(Y(p,lo-.14f),Y(p,lo+height*.86f),.16f,0x706042,3);
            int n=5;
            Vector3 top=Y(p+P(.3f,-.22f),lo+height*1.69f);
            for(int i=0;i<n;i++) {
                Vector3 a=p+Polar(height*.74f,lo+height*(.9f+.1f*(i%2)),i*Tau/n);
                Vector3 b=p+Polar(height*.74f,lo+height*(.9f+.1f*((i+1)%n%2)),(i+1)*Tau/n);
                Vector3 c=p+Polar(height*(.47f+.06f*(i%2)),lo+height*1.48f,i*Tau/n+.27f);
                Vector3 d=p+Polar(height*(.47f+.06f*((i+1)%n%2)),lo+height*1.48f,(i+1)*Tau/n+.27f);
                Top(a,b,d,c,i%2==0?0x54774a:0x688651,35);
                Triangle(top,c,d,i%2==0?0x719758:0x688650,35);
                m.Tri(At(Y(p,lo+height*.51f)),At(a),At(b),0x4f6b40,35);
            }
        }
        void Gates() {
            for(int k=0;k<Corridors.Length;k+=5) {
                Vector3 a=P(Corridors[k],Corridors[k+1]),b=P(Corridors[k+2],Corridors[k+3]);
                Vector3 axis=(b-a).normalized;
                Passage(a-axis*13,b+axis*1.8f,Corridors[k+4]*.5f,5.15f,13.05f,false);
                if(fine) {
                    Vector3 n=Normal(axis);
                    for(int r=0;r<2;r++) {
                        Vector3 foot=Blend(a,b,r==0?.37f:.88f);
                        Rod(Y(foot,-.23f),Y(foot,5.48f),.64f,Plinth,5);
                        for(int j=-1;j<=1;j+=2)
                            Rod(Y(foot,3.3f),Y(foot+n*(j*3.15f),5.43f),.28f,Frame);
                    }
                }
            }
            if(!fine)return;
            for(int k=0;k<Pads.Length;k+=4) {
                Vector3 a=P(Pads[k],Pads[k+1]),b=P(Pads[k+2],Pads[k+3]);
                Passage(a,b,2.28f,5.17f,9.4f,true);
            }
            for(int k=0;k<Branches.Length;k+=4) {
                Vector3 a=P(Branches[k],Branches[k+1]),b=P(Branches[k+2],Branches[k+3]);
                Vector3 axis=(b-a).normalized,n=Normal(axis);
                Passage(a,b,1.62f,5.37f,8.55f,true);
                var pivot=Blend(a,b,.8f);
                Rod(Y(pivot,.36f),Y(pivot,5.56f),.46f,Frame,5);
                Rod(Y(pivot-n*1.12f,.52f),Y(pivot+n*1.12f,.52f),.55f,0x414b4e,5);
                Rod(Y(b,5.12f),Y(b,8.95f),2.06f,0x727d81,7);
                Strip(Y(b-axis*1.6f,8.97f),Y(b+axis*1.6f,8.97f),3.1f,EdgeMetal);
            }
        }
        void Passage(Vector3 a,Vector3 b,float half,float lo,float hi,bool mobile) {
            Vector3 axis=(b-a).normalized,n=Normal(axis),side=n*half;
            Vector3 p=Y(a-side,hi),q=Y(a+side,hi),r=Y(b+side,hi),s=Y(b-side,hi);
            if(!fine)Top(p,q,r,s,0xb7b9b5);
            else {
                var crownA=Y(a,hi+(mobile?.4f:.92f));var crownB=Y(b,crownA.y);
                Top(p,crownA,crownB,s,EdgeMetal,40);Top(q,crownA,crownB,r,0xc9caca,40);
                Wall(Y(p,lo),Y(q,lo),Y(r,lo),Y(s,lo),-Vector3.up,Under,41);
                if(!mobile)Strip(Up(crownA,.09f),Up(crownB,.09f),1.06f,0xa4b4b4);
            }
            for(int j=-1;j<=1;j+=2) {
                Vector3 t=Y(a+j*side,hi),u=Y(b+j*side,hi);
                Pane(Y(t,lo),Y(u,lo),t,u,n*j,mobile?3:6,1,Reflect,44,134);
                if(!fine)continue;
                t+=n*(j*.09f);u+=n*(j*.09f);
                Wall(t,u,Up(u,-.58f),Up(t,-.58f),n*j,EdgeMetal,41);
                Wall(Y(t,lo),Y(u,lo),Y(u,lo+.7f),Y(t,lo+.7f),n*j,Frame,41);
                if(mobile)continue;
                for(int k=1;k<6;k++) {
                    var strut=Blend(t,u,k/6f);
                    var v=strut+axis*.35f;
                    Wall(strut,v,Y(v,lo),Y(strut,lo),n*j,Frame,41);
                    if(k%2==0) {
                        var foot=Y(strut,lo)+n*(j*.08f);
                        var head=Blend(t,u,(k+1)/6f)+n*(j*.08f);
                        Wall(foot,foot+axis*.22f,head+axis*.22f,head,n*j,Frame,41);
                    }
                }
            }
            Pane(Y(s,lo),Y(r,lo),s,r,axis,2,1,Reflect,44,134);
        }


        // Fixed corridors from the 50 narrow projections of OSM r12731810.
        static readonly float[] Corridors={
            -225.1f,-77.2f,-254.4f,-44.8f,8.0f, // B20
            -537.9f,-235.2f,-606.3f,-194.1f,7.6f, // B26
            -312.4f,-144.5f,-333.0f,-113.6f,8.2f, // B21/B22
            -489.0f,-219.2f,-496.2f,-183.8f,8.2f, // B24/B25
            -407.7f,-193.8f,-420.6f,-156.7f,8.1f, // B23
            -549.1f,-255.1f,-601.2f,-252.2f,7.6f, // B27/B28
            -517.3f,-294.2f,-564.5f,-319.7f,7.6f, // B29/B30
            -493.3f,-349.5f,-502.8f,-398.2f,7.6f, // B31/B32
            -341.5f,-232.0f,-318.9f,-263.1f,8.0f, // B36/E36
            -408.5f,-284.7f,-382.3f,-312.8f,7.8f, // B35
            -464.5f,-340.7f,-445.4f,-378.8f,7.6f, // B33/B34
            -260.0f,-184.8f,-242.1f,-219.3f,8.3f, // B37/E37
            -48.0f,-230.0f,-92.5f,-241.3f,10.5f, // E80
            -34.0f,-341.2f,-74.4f,-343.6f,10.5f, // E81/E82
            -67.1f,-580.6f,-111.5f,-595.6f,10.0f, // E86/E87
            -59.3f,-541.1f,-97.7f,-527.6f,10.6f, // E84/E85
            -37.8f,-446.4f,-78.9f,-440.8f,10.3f, // E83
            -56.0f,-601.8f,-81.5f,-649.6f,9.8f, // E88/E89
            14.2f,-594.3f,12.1f,-658.9f,9.4f, // E90
            51.1f,-602.3f,76.3f,-645.8f,10.1f, // E91/E92
            31.1f,-435.7f,69.3f,-432.0f,10.5f, // E96/E97
            49.8f,-529.2f,86.4f,-519.1f,10.3f, // E95
            58.0f,-571.0f,102.8f,-585.5f,9.6f, // E93/E94
            28.6f,-324.4f,66.7f,-326.1f,10.7f, // E98
            170.4f,-152.8f,159.1f,-198.2f,7.9f, // C40/E40
            268.4f,-192.0f,249.9f,-227.1f,8.1f, // C41/E41
            476.5f,-352.0f,462.1f,-405.6f,7.6f, // C46/C47
            428.4f,-310.4f,399.7f,-337.4f,8.0f, // C44/C45
            341.8f,-236.2f,317.9f,-268.3f,8.0f, // C42/C43/E42/E43
            494.8f,-345.4f,529.2f,-370.3f,8.0f, // C48
            527.4f,-275.2f,569.5f,-311.4f,7.6f, // C49/C50
            371.8f,-179.7f,386.9f,-147.5f,8.1f, // C54/C55
            464.3f,-214.2f,470.9f,-179.4f,8.0f, // C53
            539.3f,-238.7f,554.7f,-196.4f,7.7f, // C51/C52
            281.3f,-126.7f,303.4f,-99.4f,8.0f, // C56
            216.8f,74.8f,250.4f,38.0f,7.8f, // D60
            530.3f,233.2f,571.6f,196.5f,7.6f, // D66/D67
            296.8f,138.4f,318.0f,106.7f,8.1f, // D61
            480.1f,220.1f,488.8f,181.1f,8.2f, // D64/D65
            371.3f,179.8f,388.3f,145.6f,8.0f, // D62/D63
            544.9f,251.3f,580.8f,242.7f,7.9f, // D68/D69
            531.4f,277.0f,566.9f,298.6f,7.6f, // D70/D71
            491.3f,349.2f,522.4f,376.8f,7.7f, // D72/D73
            -496.3f,346.3f,-532.8f,386.7f,9.4f, // A01
            -517.0f,295.2f,-574.7f,324.0f,9.2f, // A02/A03
            -548.9f,246.9f,-588.7f,242.6f,8.3f, // A04/A05
            -370.4f,177.1f,-387.1f,141.2f,8.1f, // A10
            -470.8f,215.3f,-479.0f,176.4f,7.9f, // A08/A09
            -536.7f,231.2f,-550.6f,193.7f,8.0f, // A06/A07
            -282.7f,125.2f,-303.8f,91.7f,8.0f, // A11
        };
        // The first 24 axes use OSM jet bridges, the others follow mapped stands.
        static readonly float[] Branches={
            -525.0f,370.5f,-535.3f,356.6f, // w1205106577
            -530.4f,374.9f,-545.8f,368.4f, // w1205106578
            -533.4f,383.3f,-547.2f,395.6f, // w1205106579
            -574.5f,323.1f,-595.7f,313.9f, // w1205106580
            -569.0f,313.6f,-593.7f,298.0f, // w1205106581
            -563.6f,311.2f,-584.0f,288.9f, // w1205106582
            -587.9f,239.1f,-611.8f,232.8f, // w1205106583
            -580.7f,238.4f,-592.5f,208.9f, // w1205106584
            -551.4f,194.2f,-563.7f,170.3f, // w1205106585
            -543.1f,198.9f,-527.4f,168.5f, // w1205106586
            -472.6f,180.8f,-446.9f,154.1f, // w1205106587
            -478.8f,176.4f,-476.4f,141.9f, // w1205106588
            -379.4f,145.6f,-367.5f,130.2f, // w1205106589
            -387.4f,141.3f,-374.7f,123.0f, // w1205106590
            -295.5f,94.7f,-286.0f,76.0f, // w1205106591
            -304.2f,92.0f,-294.4f,71.2f, // w1205106592
            -254.5f,-45.1f,-280.8f,-62.0f, // w1205106593
            -254.7f,-52.5f,-267.2f,-62.3f, // w1205106594
            -336.4f,-115.8f,-353.1f,-90.9f, // w1205106595
            -333.9f,-121.9f,-367.5f,-127.7f, // w1205106596
            -424.7f,-158.1f,-454.5f,-151.7f, // w1205106597
            -422.9f,-164.8f,-445.1f,-164.9f, // w1205106598
            -499.5f,-184.4f,-509.3f,-156.9f, // w1205106599
            -499.2f,-192.9f,-527.5f,-187.2f, // w1205106600
            -606.3f,-194.1f,-627.0f,-214.8f, // stand 126
            -601.2f,-252.2f,-627.5f,-270.5f, // stand 127
            -601.2f,-252.2f,-606.4f,-283.7f, // stand 128
            -564.5f,-319.7f,-584.4f,-344.7f, // stand 129
            -564.5f,-319.7f,-564.1f,-351.7f, // stand 130
            -502.8f,-398.2f,-500.4f,-430.2f, // stand 131
            -502.8f,-398.2f,-472.6f,-409.0f, // stand 132
            -318.9f,-263.1f,-290.8f,-253.4f, // stand 136
            -382.3f,-312.8f,-359.8f,-304.5f, // stand 135
            -445.4f,-378.8f,-415.6f,-367.2f, // stand 134
            -445.4f,-378.8f,-423.4f,-393.5f, // stand 133
            -242.1f,-219.3f,-210.2f,-217.3f, // stand 137
            -92.5f,-241.3f,-101.3f,-272.1f, // stand 180
            -74.4f,-343.6f,-82.4f,-374.6f, // stand 182
            -74.4f,-343.6f,-94.5f,-361.5f, // stand 181
            -111.5f,-595.6f,-110.8f,-627.6f, // stand 187
            -111.5f,-595.6f,-138.2f,-613.3f, // stand 186
            -97.7f,-527.6f,-129.5f,-531.2f, // stand 184
            -97.7f,-527.6f,-118.8f,-551.6f, // stand 185
            -78.9f,-440.8f,-98.5f,-466.1f, // stand 183
            -81.5f,-649.6f,-50.5f,-657.3f, // stand 188
            12.1f,-658.9f,40.7f,-667.1f, // stand 190
            76.3f,-645.8f,103.2f,-628.4f, // stand 192
            76.3f,-645.8f,102.9f,-663.5f, // stand 191
            69.3f,-432.0f,80.9f,-410.0f, // stand 196
            86.4f,-519.1f,85.4f,-487.2f, // stand 195
            102.8f,-585.5f,124.4f,-561.9f, // stand 194
            102.8f,-585.5f,134.6f,-582.1f, // stand 193
            66.7f,-326.1f,69.6f,-294.2f, // stand 198
            159.1f,-198.2f,183.9f,-209.2f, // stand 140
            249.9f,-227.1f,267.2f,-254.0f, // stand 141
            462.1f,-405.6f,494.0f,-402.7f, // stand 147
            462.1f,-405.6f,473.3f,-422.4f, // stand 146
            399.7f,-337.4f,412.3f,-366.8f, // stand 145
            399.7f,-337.4f,398.0f,-358.1f, // stand 144
            317.9f,-268.3f,310.1f,-299.4f, // stand 142
            317.9f,-268.3f,335.7f,-294.9f, // stand 143
            529.2f,-370.3f,544.6f,-347.9f, // stand 148
            569.5f,-311.4f,585.5f,-283.8f, // stand 150
            569.5f,-311.4f,588.8f,-306.3f, // stand 149
            386.9f,-147.5f,367.1f,-122.4f, // stand 155
            386.9f,-147.5f,389.5f,-115.6f, // stand 154
            470.9f,-179.4f,447.5f,-157.5f, // stand 153
            554.7f,-196.4f,527.2f,-180.1f, // stand 152
            554.7f,-196.4f,553.6f,-164.4f, // stand 151
            303.4f,-99.4f,284.0f,-73.9f, // stand 156
            250.4f,38.0f,267.4f,62.1f, // stand 160
            571.6f,196.5f,601.9f,206.5f, // stand 167
            571.6f,196.5f,588.9f,174.5f, // stand 166
            318.0f,106.7f,349.3f,113.6f, // stand 161
            488.8f,181.1f,506.9f,154.7f, // stand 164
            488.8f,181.1f,520.8f,180.5f, // stand 165
            388.3f,145.6f,420.2f,147.7f, // stand 163
            388.3f,145.6f,411.5f,123.5f, // stand 162
            580.8f,242.7f,597.6f,269.9f, // stand 169
            580.8f,242.7f,612.2f,248.6f, // stand 168
            566.9f,298.6f,557.1f,324.8f, // stand 170
            522.4f,376.8f,549.8f,393.4f, // stand 172
        };
        static readonly float[] Pads={
            -521.3f,373.9f,-525.0f,370.5f, // w1205106577
            -525.9f,379.0f,-530.4f,374.9f, // w1205106578
            -565.9f,319.6f,-569.0f,313.6f, // w1205106581
            -560.8f,317.0f,-563.6f,311.2f, // w1205106582
            -588.3f,242.6f,-587.9f,239.1f, // w1205106583
            -581.2f,243.4f,-580.7f,238.4f, // w1205106584
            -548.0f,200.8f,-543.1f,198.9f, // w1205106586
            -477.8f,181.9f,-472.6f,180.8f, // w1205106587
            -384.1f,147.7f,-379.4f,145.6f, // w1205106589
            -300.1f,97.6f,-295.5f,94.7f, // w1205106591
            -250.7f,-48.9f,-254.7f,-52.5f, // w1205106594
            -333.0f,-113.6f,-336.4f,-115.8f, // w1205106595
            -329.4f,-119.0f,-333.9f,-121.9f, // w1205106596
            -420.6f,-156.7f,-424.7f,-158.1f, // w1205106597
            -418.3f,-163.2f,-422.9f,-164.8f, // w1205106598
            -496.2f,-183.8f,-499.5f,-184.4f, // w1205106599
            -494.6f,-192.0f,-499.2f,-192.9f, // w1205106600
        };

        public static bool Covers(float east,float north) {
            if(Math.Abs(east)>745 || Math.Abs(north)>745)return false;
            var u=Rotate(P(east,north),-Spin);
            float x=Math.Abs(u.x),z=u.z;
            if(u.sqrMagnitude<178*178)return true;
            if(z>=148 && z<=247 && x<136 && (x>12 || z<210))return true;
            if(z>=RailZ[0] && z<=RailZ[RailZ.Length-1] && x<81)
                return x<=AtStation(z,RailZ,RailW,0);
            for(int i=0;i<6;i++) {
                if(i==3)continue;
                var p=Rotate(u,-(i-1.5f)*Tau/6);
                if(p.x<Root || p.x>607)continue;
                bool broad=Broad(i,p.z>0?1:-1);
                float width=broad?(p.x>=NRoot?AtStation(p.x,Q,F,8):p.x*.57736f):AtStation(p.x,Q,W,0);
                if(Math.Abs(p.z)<=width)return true;
            }
            for(int k=0;k<Corridors.Length;k+=5) {
                var a=P(Corridors[k],Corridors[k+1]);var b=P(Corridors[k+2],Corridors[k+3]);
                var dir=b-a;
                if((a+dir*Mathf.Clamp01(Vector3.Dot(u-a,dir)/dir.sqrMagnitude)-u).sqrMagnitude<25)return true;
            }
            return false;
        }
        static float AtStation(float q,float[] stations,float[] spans,int first) {
            int j=first+1;
            while(j<stations.Length-1 && stations[j]<q)j++;
            float t=Range(q,stations[j-1],stations[j]);
            return spans[j-first-1]*(1-t)+spans[j-first]*t;
        }
    }
}
