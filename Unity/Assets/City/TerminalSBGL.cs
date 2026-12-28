using UnityEngine;

namespace ReCivil
{
    // Rio de Janeiro, Tom Jobim. Maps © OpenStreetMap contributors, ODbL.
    // See docs/galeao.md. All three terminals and the tower share a datum.
    public sealed class TerminalSBGL : Form
    {
        public const double Lat=-22.81498949,Lon=-43.24691465;
        // Move the survey frame to solid ground under the T2 hall.
        static readonly Vector3 Anchor=Pt(100,60),A=Pt(-504,436),B=Pt(12,57);
        static readonly Vector3 Axis=Pt(.812999f,-.582264f).normalized;
        static readonly Vector3 Left=-Right(Axis);
        static Vector3 P(float along,float across)=>Pt(181.7f,-68.3f)+Axis*along+Left*across;
        const int Ledger=0x787c7f,Silver=0xc3c8c8;
        const int Basalt=0x535453,Porcelain=0xe6e3dc,Ink=0x274579,Cloud=0xf7f5ee;
        const int Chalk=0xd1ccc5,Graphite=0x393d40,Charcoal=0x222b30;
        const int Pearl=0xf1f0e9,Zinc=0xb9bfbd,Aluminium=0xa4acaf,Shadow=0x394b52;
        const int Aqua=0x497b81,Ice=0x88a4a7,Pane=0x304651,Night=0x283b47;
        const int Limestone=0xe2dac8,Concrete=0xaaa79e,Apron=0x666969,Ruby=0x9e4841;
        const int Road=0x64696f,Seam=0x747f83,Slate=0x596671,Blue=0x395679;
        readonly bool high;
        TerminalSBGL(Batch b,Vector3 p,float angle,bool detail):base(b,p,angle){high=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var s=new TerminalSBGL(target,origin+Rotate(Anchor,radians),radians,detail);
            s.Foundation();
            s.Crescents();
            s.Pier();
            s.Connector();
            s.Parking();
            s.Tower();
            s.Viaducts();
            s.Boarding();
        }
        static Vector3 Pt(float x,float z)=>V(x,0,z);
        void Triangle(Vector3 a,Vector3 b,Vector3 c,int col,int style)
        {
            m.Tri(World(a),World(b),World(c),col,style);
        }
        void QuadNormal(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 p,Vector3 q,int col,int style)
        {
            int i=m.V.Count;
            Quad(a,b,c,d,col,style);
            m.Normals[i]=m.Normals[i+1]=Rotate(p,yaw);
            m.Normals[i+2]=m.Normals[i+3]=Rotate(q,yaw);
        }
        // The registered outline carries the irregular apron foundations and
        // the recesses at the passenger bridge openings. Caps respect open courts.
        sealed class Plan
        {
            internal readonly float[] Rim;
            internal readonly int[] End,Top;
            internal Plan(float[] rim,int[] end,int[] top){Rim=rim;End=end;Top=top;}
            internal bool Has(float x,float z)
            {
                bool hit=false;
                int f=0;
                foreach(int e in End){
                    for(int i=f,j=e-2;i<e;j=i,i+=2)
                        if((Rim[i+1]>z)!=(Rim[j+1]>z)&&x<(Rim[j]-Rim[i])*(z-Rim[i+1])/(Rim[j+1]-Rim[i+1])+Rim[i])hit=!hit;
                    f=e;
                }
                return hit;
            }
        }
        void Storey(Plan plan,float lo,float hi,int col,int kind,bool glazing=false,bool detail=false)
        {
            int first=0;
            float[] p=plan.Rim;
            foreach(int end in plan.End){
                for(int i=first;i<end;i+=2){
                    Vector3 a=At(p,i),b=At(p,i+2==end?first:i+2);
                    Quad(a+Y(lo),b+Y(lo),b+Y(hi),a+Y(hi),col,kind);
                    if(!high||!glazing&&!detail)continue;
                    float l=(b-a).magnitude;
                    if(l<4.8f)continue;
                    int slots=Mathf.Max(1,Mathf.RoundToInt(l/(glazing?7.65f:13.2f)));
                    Vector3 outward=-Right(b-a);
                    for(int j=0;j<slots;j++){
                        Vector3 point=Vector3.Lerp(a,b,(j+.5f)/slots)+outward*.126f;
                        if(glazing)Beam(point+Y(lo-.08f),point+Y(hi+.12f),.194f,Aluminium,41,4);
                        if(!detail||l/slots<9.6f)continue;
                        float angle=Mathf.Atan2(b.z-a.z,b.x-a.x);
                        Box(4.28f,.31f,lo+.2f,hi-.82f,0x727d7f,40,point.x,point.z,angle);
                        Box(4.71f,1.04f,hi-.81f,hi-.49f,Zinc,41,point.x,point.z,angle);
                    }
                }
                first=end;
            }
        }
        void Cap(Plan plan,float y,int col,int kind,bool down=false)
        {
            int[] t=plan.Top;
            for(int i=0;i<t.Length;i+=3){
                Vector3 a=At(plan.Rim,t[i]*2)+Y(y),b=At(plan.Rim,t[i+1]*2)+Y(y),c=At(plan.Rim,t[i+2]*2)+Y(y);
                if(down)Triangle(a,c,b,col,kind);else Triangle(a,b,c,col,kind);
            }
        }
        void Layer(Plan plan,float lo,float top,int tint,int style,bool close=true)
        {
            Storey(plan,lo,top,tint,style);
            if(close)Cap(plan,top,tint,style);
        }
        void StoreyBand(Plan plan,float lo,float hi,int col)
        {
            int first=0;
            foreach(int end in plan.End){
                for(int i=first;i<end;i+=2){
                    Vector3 a=At(plan.Rim,i),b=At(plan.Rim,i+2==end?first:i+2);
                    if((b-a).sqrMagnitude<4)continue;
                    Girder(a+Y(hi),b+Y(hi),.85f,hi-lo,col,41);
                }
                first=end;
            }
        }
        void Equipment(Vector3 a,Vector3 b,float y,int count,float width)
        {
            if(!high)return;
            Vector3 u=(b-a).normalized;
            float span=Mathf.Min(4.6f,(b-a).magnitude/count*.44f);
            for(int i=0;i<count;i++){
                Vector3 o=Vector3.Lerp(a,b,(i+.5f)/count);
                float h=y+(i%4==0?2.21f:1.43f);
                Girder(o-u*(span+.17f)+Y(y+.52f),o+u*(span+.17f)+Y(y+.52f),width+.49f,.59f,Slate,41);
                Girder(o-u*span+Y(h),o+u*span+Y(h),width,h-y-.48f,i%3==1?Aluminium:Zinc,40);
                foreach(int k in Both){
                    Vector3 v=o+u*k*span*.48f;
                    Drum(8,Mathf.Min(span*.36f,width*.37f),Mathf.Min(span*.36f,width*.37f),h,h+.29f,Shadow,41,v.x,v.z);
                }
            }
        }

        // A section is drawn from the inner soffit, across the clerestory and
        // roof to the outer visor. Each change of slope keeps its own crease.
        static Vector3 Unit(float degrees)
        {
            float t=degrees*Mathf.Deg2Rad;
            return Pt(Mathf.Cos(t),Mathf.Sin(t));
        }
        static Vector3 Spot(Vector3 o,Vector3 r,float radius,float height)
        {
            return o+r*radius+Y(height);
        }
        void Sweep(Vector3 o,float first,float last,int n,float[] section,int[] colours,int[] materials)
        {
            for(int j=0;j<n;j++){
                Vector3 a=Unit(Mathf.Lerp(first,last,j/(float)n)),b=Unit(Mathf.Lerp(first,last,(j+1f)/n));
                for(int k=0;k<colours.Length;k++){
                    int i=k*2;
                    float r=section[i],s=section[i+2],h=section[i+1],t=section[i+3];
                    Vector3 x=Spot(o,a,r,h),y=Spot(o,b,r,h),p=Spot(o,b,s,t),q=Spot(o,a,s,t);
                    int index=m.V.Count;
                    Quad(x,y,p,q,colours[k],materials[k]);
                    // Share the angular normal analytically, preserving the
                    // shadow line between glazing, fascia and zinc capping.
                    Vector3 na=(a*(h-t)+Y(s-r)).normalized,nb=(b*(h-t)+Y(s-r)).normalized;
                    m.Normals[index]=m.Normals[index+3]=Rotate(na,yaw);
                    m.Normals[index+1]=m.Normals[index+2]=Rotate(nb,yaw);
                }
            }
        }
        void Ledge(Vector3 o,float a,float b,float r,float w,float y,float h,int tint,int kind,int count)
        {
            float l=r-w*.5f,u=r+w*.5f;
            Sweep(o,a,b,count,new[]{l,y-h,l,y,u,y,u,y-h,l,y-h},new[]{tint,tint,tint,Seam},new[]{kind,kind,kind,41});
            foreach(float angle in new[]{a,b}){
                Vector3 d=Unit(angle);
                Vector3 x=o+d*l+Y(y),z=o+d*u+Y(y);
                if(angle==a)Quad(x,z,z-Y(h),x-Y(h),tint,kind);
                else Quad(z,x,x-Y(h),z-Y(h),tint,kind);
            }
        }
        // The open ends of each swept section have their own spandrel
        // panels. Leave the continuous lower arrival road untouched.
        void EndWall(Vector3 o,float angle,bool start,float y,float r1,float h1,float r2,float h2,int colour)
        {
            Vector3 d=Unit(angle);
            Vector3 p=o+d*r1,q=o+d*r2;
            if(start)Quad(p+Y(h1),q+Y(h2),q+Y(y),p+Y(y),colour,43);
            else Quad(q+Y(h2),p+Y(h1),p+Y(y),q+Y(y),colour,43);
        }
        void Foundation()
        {
            foreach(var p in Ground)Storey(p,-3.48f,5.45f,0x908e87,43,false,true);
            // The lower service road cuts into the gate walls. Upper levels
            // bridge the loading slots and return to the full surveyed edge.
            for(int i=0;i<2;i++){
                var p=Plots[i];
                Cap(p,5.45f,0x787977,41,true);
                foreach(var shell in (i==0?North:South)){
                    Storey(shell,5.45f,11.05f,i==0?0x30404c:0x304a55,18,true);
                    Storey(shell,11.05f,13.53f,i==0?0xb8babc:0xb8b5aa,43);
                    if(high){
                        StoreyBand(shell,5.45f,6.18f,Silver);
                        StoreyBand(shell,10.89f,11.49f,Chalk);
                    }
                }
                Layer(p,13.53f,14.07f,i==0?0x414044:Ledger,41);
            }
        }
        void Crescents()
        {
            int n=high?108:31;
            // First terminal, dark roofing, two pale projecting
            // aprons and a narrow strip of shaded clerestory at the rim.
            Sweep(A,149,316,n,
                new[]{126f,13.92f,126f,17.18f,118.2f,17.18f,116.8f,17.96f,120.6f,21.17f,179.6f,21.28f,182.3f,22.48f,193.1f,22.48f,193.1f,20.61f,202f,20.21f,202f,19.23f,198.4f,19.23f,198.4f,14.32f,201.7f,14.32f,201.7f,13.62f,193f,13.62f},
                new[]{Pane,Slate,Pearl,0x809590,0x404044,Slate,Chalk,Charcoal,0xe1e2dd,Silver,Seam,0x303e4c,Porcelain,0xb1b3b2,Seam},
                new[]{18,41,41,18,40,41,41,18,41,41,41,18,41,41,41});
            Ledge(A,151,313,120.8f,10.7f,21.41f,.67f,0xcccbc2,41,n);
            Ledge(A,149,316,199.2f,3.62f,18.04f,.59f,0xc0c2c2,41,n);
            // White patch repairs, radial plant and the wider end enclosure
            // distinguish the original 1977 roof from the silver T2 addition.
            Ledge(A,151.1f,168.7f,150.2f,53.2f,22.07f,.99f,Porcelain,40,high?15:5);
            Ledge(A,293.7f,314.6f,150.2f,53.2f,22.33f,1.23f,0xe6e3de,40,high?15:5);
            Ledge(A,197.5f,219.3f,157.5f,23.4f,21.86f,.77f,0xdad5c5,40,high?16:5);
            for(int j=0;j<10;j++){
                float t=159.1f+j*16.22f;
                Vector3 r=Unit(t),u=-Right(r);
                Vector3 b=A+r*(j%2==0?146.9f:159.5f);
                int c=j==3||j==5?0xbfb9ab:j%3==1?0x645f5b:0xa7a6a3;
                float h=j%3==2?24.37f:23.63f;
                Girder(b-u*9.66f+Y(h),b+u*9.66f+Y(h),14.21f,h-21.09f,c,40);
                Girder(b-u*10.12f+Y(h+.44f),b+u*10.12f+Y(h+.44f),14.92f,.52f,j%3==1?0x3d3e40:Porcelain,41);
                Equipment(b-u*6.71f,b+u*6.71f,h+.39f,3,5.83f);
            }
            for(int j=0;j<7;j++)Flood(A,155.6f+j*25.73f,188.42f,22.41f,42.11f);
            if(high)for(int j=0;j<97;j++){
                Vector3 d=Unit(149.43f+166.08f*j/96);
                Beam(A+d*198.7f+Y(14.19f),A+d*198.7f+Y(19.59f),.126f,Silver,41,5);
                Beam(A+d*116.63f+Y(17.99f),A+d*120.67f+Y(21.03f),.17f,Zinc,41,5);
                if(j%2==0)Girder(A+d*124+Y(21.36f),A+d*179.72f+Y(21.41f),.33f,.19f,0x565656,41);
            }
            foreach(bool start in new[]{true,false}){
                float a=start?149:316;
                EndWall(A,a,start,17.18f,116.8f,17.96f,120.6f,21.17f,Silver);
                EndWall(A,a,start,17.18f,120.6f,21.17f,179.6f,21.28f,Chalk);
                EndWall(A,a,start,13.72f,126,17.18f,179.6f,17.18f,Pane);
                EndWall(A,a,start,13.72f,179.6f,21.28f,182.3f,22.48f,Silver);
                EndWall(A,a,start,13.72f,182.3f,22.48f,193.1f,22.48f,Porcelain);
                EndWall(A,a,start,13.72f,193.1f,20.61f,198.4f,20.38f,Ledger);
            }
            Second();
        }
        void Flood(Vector3 o,float angle,float radius,float y,float cap)
        {
            Vector3 r=Unit(angle),d=-Right(r),p=o+r*radius;
            Girder(p-r*.91f+Y(cap),p+r*.91f+Y(cap),2.64f,cap-y+.16f,0xaca99f,43);
            Girder(p-r*.99f+Y(cap+.22f),p+r*.99f+Y(cap+.22f),2.79f,.29f,Chalk,41);
            if(!high)return;
            Girder(p+r*.91f-d*1.11f+Y(cap-.5f),p+r*.91f+d*1.11f+Y(cap-.5f),.18f,5.24f,Slate,41);
            for(int j=0;j<5;j++)foreach(int k in Both){
                Vector3 b=p+r*1.37f+d*k*.58f+Y(cap-1.1f*j-.57f);
                Girder(b-r*.39f,b+r*.32f,.86f,.51f,Graphite,41);
                Beam(b+r*.4f-Y(.41f),b+r*.49f-Y(.1f),.28f,0xd6d8cd,41,6);
            }
        }

        void Second()
        {
            int n=high?132:34;
            // The inside edge faces the departures curve. The sloping glass
            // band leads up to a long pale roof and a stepped concrete back.
            Sweep(B,154.9f,324.22f,n,
                new[]{115.4f,13.9f,115.4f,17.78f,102.6f,17.78f,102.6f,18.58f,109.8f,23.16f,112.3f,23.81f,155.1f,24.21f,158.7f,24.57f,163.8f,23.74f,171.5f,22.29f,177.1f,20.36f,180.1f,17.53f,181.5f,15.31f,204.7f,14.86f,204.7f,13.86f,202.5f,13.86f},
                new[]{Pane,0x625f57,Zinc,0x577076,Pearl,0xe4e0d5,0xc5c4bb,0xd3cec0,0xb5b2aa,0x999b9a,0x676e71,Shadow,0xbbb8ae,0xb5b1a9,Graphite},
                new[]{18,41,41,18,41,40,41,43,43,41,18,41,40,43,41});
            Ledge(B,154.85f,324,111.06f,6.53f,23.84f,.47f,Pearl,41,n);
            const int bays=11;
            const float pitch=14.96f;
            for(int j=0;j<bays;j++){
                float t=157.14f+j*pitch;
                Vector3 d=Unit(t),v=-Right(d);
                // A glazed service lantern is inset on the high side of
                // each bay. Six smaller blades cap the lower apron louvres.
                if(!high){
                    Ledge(B,t+1.24f,t+pitch-1.24f,161.6f,12.47f,27.18f,3.59f,0xbebbb1,43,2);
                    Ledge(B,t+2.17f,t+pitch-2.17f,186.8f,15.74f,16.13f,1.34f,Silver,40,2);
                    Flood(B,t+.09f,195.41f,14.21f,36.12f);
                    continue;
                }
                Ledge(B,t+1.25f,t+pitch-1.25f,161.6f,12.34f,25.19f,2.54f,0xaba598,43,8);
                Ledge(B,t+1.55f,t+pitch-1.55f,161.6f,11.69f,26.69f,1.59f,Pane,18,8);
                Ledge(B,t+1.14f,t+pitch-1.14f,161.6f,12.88f,27.27f,.68f,Silver,41,8);
                Ledge(B,t+4.93f,t+pitch-1.89f,190.5f,18.43f,15.69f,.9f,0xcecbc1,40,7);
                for(int k=0;k<6;k++){
                    float f=t+.48f+k*.72f;
                    Vector3 dir=Unit(f);
                    Girder(B+dir*181.52f+Y(15.24f),B+dir*188.38f+Y(14.96f),high?.82f:1.66f,2.76f,Shadow,40);
                    Beam(B+dir*179.63f+Y(16.88f),B+dir*183+Y(17.39f),.49f,0xaaa69c,43,high?7:4);
                    Beam(B+dir*183+Y(17.39f),B+dir*187.28f+Y(15.18f),.48f,0xaaa69c,43,high?7:4);
                }
                for(int k=0;k<3;k++){
                    float a=t+k*pitch/3;
                    Vector3 r=Unit(a);
                    // The outer concrete frames turn over at the shoulder
                    // instead of ending as free posts above the roof.
                    Vector3 x=B+r*154.12f+Y(24.76f),y=B+r*167.82f+Y(25.09f),z=B+r*174.08f+Y(23.59f);
                    Girder(x,y,1.11f,1.26f,0xc6c1b4,43);
                    Girder(y,z,1.09f,1.37f,0xc6c1b4,43);
                    Girder(z,B+r*178.14f+Y(20.91f),1.09f,1.36f,0xc6c1b4,43);
                    Girder(B+r*178.14f+Y(20.91f),B+r*180.43f+Y(15.2f),1.09f,1.31f,0xc6c1b4,43);
                    if(high){
                        Girder(B+r*107.3f+Y(23.85f),B+r*154.16f+Y(24.45f),.23f,.31f,0xbcbdb8,41);
                        Girder(B+r*188.94f+Y(15.48f),B+r*204.43f+Y(15.21f),.41f,.69f,Aluminium,41);
                    }
                }
                Flood(B,t+.09f,195.41f,14.21f,36.12f);
                if(!high)continue;
                for(int k=0;k<9;k++){
                    Vector3 r=Unit(t+k*pitch/9);
                    Beam(B+r*102.41f+Y(18.49f),B+r*109.56f+Y(23.34f),.12f,0xb1b8b4,41,5);
                    Beam(B+r*101.37f+Y(17.51f),B+r*115.42f+Y(17.51f),.101f,Silver,41,5);
                    Beam(B+r*104.03f+Y(17.43f),B+Unit(t+(k+1)*pitch/9)*115.31f+Y(17.74f),.094f,Ledger,41,5);
                    Beam(B+r*167.5f+Y(25.13f),B+r*167.5f+Y(26.74f),.094f,Silver,41,4);
                }
                Vector3 p=B+d*202.9f;
                Girder(p-v*.7f+Y(14.45f),p+v*.7f+Y(14.45f),1.87f,9.11f,Concrete,43);
            }
            foreach(bool start in new[]{true,false}){
                float a=start?154.9f:324.22f;
                EndWall(B,a,start,17.78f,102.6f,18.58f,109.8f,23.16f,Silver);
                EndWall(B,a,start,17.78f,109.8f,23.16f,112.3f,23.81f,Chalk);
                EndWall(B,a,start,17.78f,112.3f,23.81f,155.1f,24.21f,Porcelain);
                EndWall(B,a,start,13.79f,115.4f,17.78f,155.1f,17.78f,Pane);
                EndWall(B,a,start,13.79f,155.1f,24.21f,158.7f,24.57f,Chalk);
                EndWall(B,a,start,13.79f,158.7f,24.57f,171.5f,22.29f,Chalk);
                EndWall(B,a,start,13.79f,171.5f,22.29f,181.5f,15.31f,Chalk);
                EndWall(B,a,start,13.79f,181.5f,15.31f,204.7f,14.86f,Chalk);
            }
            Girder(P(-373,-7)+Y(26.64f),P(-364,-7)+Y(26.64f),30.82f,12.69f,Chalk,43);
            Girder(P(-373,-7)+Y(27.15f),P(-364,-7)+Y(27.15f),31.21f,.65f,Porcelain,43);
        }
        void Connector()
        {
            // The administration spine follows the slight offset between
            // the two arcs, including the short parallel links at T2.
            var p=Extra[0];
            Cap(p,5.45f,Seam,41,true);
            for(int j=0;j<3;j++){
                float h=5.45f+j*4.27f;
                Storey(p,h,h+2.74f,j==2?0x415760:0x363f43,18,true);
                Storey(p,h+2.74f,h+4.27f,Chalk,43);
            }
            Layer(p,18.26f,18.92f,0x999792,40);
            for(int k=0;k<2;k++)
                Girder(P(-640,-25+k*10)+Y(19.55f),P(-402,-25+k*10)+Y(19.55f),8.45f,.74f,k==0?Porcelain:0x4f504f,40);
            Girder(P(-631,1.17f)+Y(23.71f),P(-440,1.17f)+Y(23.71f),18.71f,4.86f,Pane,18);
            Girder(P(-632,1.17f)+Y(24.46f),P(-439,1.17f)+Y(24.46f),20.38f,.82f,Chalk,41);
            Equipment(P(-620,2),P(-450,2),24.41f,11,7.14f);
            for(int i=0;i<9;i++){
                Vector3 x=P(-632.69f+i*24.04f,0);
                Girder(x-Axis*.65f+Y(24.37f),x+Axis*.65f+Y(24.37f),22.1f,5.63f,Concrete,43);
            }
            // The landside pavilion is separated from the main block by a lane.
            p=Extra[2];
            Cap(p,5.45f,Seam,41,true);
            Storey(p,5.45f,11.18f,Aqua,18,true);
            Layer(p,11.18f,12.46f,Silver,41);
            Girder(P(-536,9.3f)+Y(16.47f),P(-536,31.9f)+Y(16.47f),6.99f,3.85f,Shadow,18);
            Girder(P(-536,9.3f)+Y(16.81f),P(-536,31.9f)+Y(16.81f),7.47f,.51f,Chalk,41);
            Equipment(P(-553,40),P(-518,40),12.41f,3,5.63f);
            foreach(int j in new[]{8,9}){
                p=Extra[j];Cap(p,15.42f,Slate,41,true);
                Layer(p,15.42f,16.06f,Silver,41);
            }
        }

        // Píer Sul has two orientations at a right angle. The north wall
        // changes its offset after the junction. The coloured aluminium
        // rainscreen also turns the corner at the eastern end.
        void Pier()
        {
            var plan=Plots[2];
            Cap(plan,5.45f,Ledger,41,true);
            Storey(plan,5.45f,10.46f,0xc5c7c3,41);
            Storey(plan,10.46f,15.21f,0x364954,18,true);
            Layer(plan,15.21f,16.74f,0xe5e4dc,41);
            if(high){
                StoreyBand(plan,5.42f,6.17f,Silver);
                StoreyBand(plan,10.12f,10.61f,Porcelain);
            }
            // Main wings have deeper eaves than the narrow boarding cores.
            // Retain the three splayed ends for the widebody positions.
            Wing(P(-.78f,-.05f),P(325.68f,-.05f),33.63f,10);
            Wing(P(325.68f,-2.76f),P(613.12f,-3.63f),28.28f,9);
            Wing(P(284.26f,-17.02f),P(284.26f,-206.6f),31.87f,6);
            Wing(P(274.93f,-206.6f),P(274.93f,-321.67f),52.76f,4);
            // A recessed corner lounge on the aircraft side.
            Girder(P(298.4f,-11.04f)+Y(19.62f),P(343.26f,-11.04f)+Y(19.62f),47.95f,3.32f,0x888d88,40);
            Girder(P(297.7f,-11.04f)+Y(20.16f),P(343.93f,-11.04f)+Y(20.16f),48.66f,.62f,Pearl,41);
            for(int k=0;k<3;k++){
                Vector3 a=P(299.6f,-35.42f)-Left*.11f*k,b=P(325.1f,-39.31f)-Left*.11f*k,c=P(345.82f,-16.23f)-Left*.11f*k;
                Girder(a+Y(8.02f+k*4.9f),b+Y(8.02f+k*4.9f),1.44f,.95f,Chalk,41);
                Girder(b+Y(8.02f+k*4.9f),c+Y(8.02f+k*4.9f),1.44f,.95f,Chalk,41);
            }
            // The upper transfer gallery is divided by massive stair cores.
            for(int i=0;i<6;i++){
                Vector3 o=P(32.18f+i*38.38f,-14.73f);
                Girder(o-Axis*5.77f+Y(18.67f),o+Axis*5.77f+Y(18.67f),5.88f,13.43f,0xd5d4cc,40);
                Girder(o-Axis*6.01f+Y(19.13f),o+Axis*6.01f+Y(19.13f),6.56f,.51f,Silver,41);
                Girder(o-Axis*1.07f+Y(15.48f)-Left*3.01f,o+Axis*1.07f+Y(15.48f)-Left*3.01f,.29f,10.26f,Shadow,18);
                if(!high)continue;
                for(int j=0;j<3;j++){
                    Vector3 q=o-Left*3.19f+Y(5.58f+4.39f*j);
                    Girder(q-Axis*4.17f,q+Axis*4.17f,.8f,.38f,Zinc,41);
                }
            }
            Cladding(P(2.4f,16.97f),P(326.14f,16.97f),138,0);
            Cladding(P(326.19f,11.91f),P(612.68f,10.23f),122,138);
            for(int j=0;j<4;j++){
                Vector3 a=P(261.74f+j*11,-319.44f),b=P(261.74f+j*11,-214.74f);
                Girder(a+Y(19.17f),b+Y(19.17f),.51f,.26f,Zinc,41);
            }
            // Bundled stair and lift shafts at the junction with the T2 hall.
            Girder(P(-12,1.6f)+Y(25.21f),P(9,1.6f)+Y(25.21f),29.24f,9.06f,0xc5c3bc,40);
            Girder(P(-12.4f,1.6f)+Y(25.63f),P(9.4f,1.6f)+Y(25.63f),30.1f,.52f,Pearl,41);
            Equipment(P(-6,3),P(6,3),25.55f,2,5.6f);
        }
        void Wing(Vector3 a,Vector3 b,float width,int bays)
        {
            Vector3 d=(b-a).normalized,n=-Right(d);
            Girder(a+Y(18.59f),b+Y(18.59f),width,2.22f,0xbdc3c2,40);
            Girder(a-d*.38f+Y(18.98f),b+d*.38f+Y(18.98f),width+.96f,.48f,Pearl,40);
            foreach(int k in Both){
                Vector3 e=n*(k*(width*.5f+.38f));
                Girder(a+e+Y(19.37f),b+e+Y(19.37f),.57f,.57f,0xd4d6d2,41);
                if(high)Girder(a+e+Y(17.36f),b+e+Y(17.36f),.67f,.41f,Silver,41);
            }
            for(int j=0;j<bays;j++){
                Vector3 m=Vector3.Lerp(a,b,(j+.5f)/bays);
                if(j%3==1){
                    Girder(m-d*3.84f+Y(19.72f),m+d*3.84f+Y(19.72f),4.96f,.81f,Aluminium,41);
                    Equipment(m-d*3,m+d*3,19.7f,1,3.13f);
                }
                if(!high)continue;
                Girder(m-n*(width*.49f)+Y(19.08f),m+n*(width*.49f)+Y(19.08f),.19f,.18f,Silver,41);
                foreach(int k in Both){
                    Vector3 o=m+n*k*(width*.5f-.31f);
                    Girder(o-d*.35f+Y(16.82f),o+d*.35f+Y(16.82f),1.22f,11.59f,Porcelain,43);
                    Girder(o-d*2.58f+Y(16.22f),o+d*2.58f+Y(16.22f),1.87f,.88f,Chalk,43);
                    if(j%2==0&&!(k<0&&a.x<200&&j<7)){
                        Vector3 post=o-n*k*.64f;
                        Beam(post-Y(3.16f),post+Y(5.88f),.56f,Chalk,43,8);
                        Beam(post+Y(3.93f),post+d*2.28f+Y(5.85f),.25f,Chalk,43,5);
                        Beam(post+Y(3.93f),post-d*2.28f+Y(5.85f),.25f,Chalk,43,5);
                    }
                }
            }
        }
        static readonly int[] Spectrum={0xe5a126,0xeac144,0xb4c83f,0x7bbb46,0x159aaa,0x317486,0xa1466d,0x864469,0xa14b75,0x318e9b,0x1da7af,0x8dc741,0xe7be36,0xe09024};
        void Cladding(Vector3 a,Vector3 b,int count,int offset)
        {
            Vector3 n=-Right(b-a),d=(b-a)/count;
            // Deep continuous backing, then an air gap and small projecting
            // cassettes. The openings interrupt the colour bands.
            Girder(a-n*.06f+Y(18.51f),b-n*.06f+Y(18.51f),.29f,12.61f,0xe6e5df,41);
            for(int j=0;j<count;j++){
                int i=j+offset,u=259-i;
                int tone=Spectrum[(u/5)%Spectrum.Length];
                int mid=4+Mathf.RoundToInt(1.58f*Mathf.Sin(u*.128f)+.83f*Mathf.Sin(u*.354f));
                for(int k=1;k<=7;k++){
                    bool slot=(k==3||k==6)&&((u+(k==3?6:0))%17<6);
                    int r=Mathf.Abs(k-mid);
                    if(!slot&&(r>2||r==2&&(i*3+k)%7>1||r>0&&(i*5+k)%6==1))continue;
                    if(!high&&!slot&&r!=0)continue;
                    float h=6.24f+k*1.47f;
                    Vector3 p=a+d*j+n*(slot?.15f:.22f)+Y(h);
                    int tint=slot?0x233c44:tone;
                    Quad(p,p+d,p+d+Y(1.45f),p+Y(1.45f),tint,slot?18:42);
                    if(high&&slot){
                        Vector3 x=p-n*.03f+Y(1.52f);
                        Girder(x,x+d,.49f,.125f,Silver,41);
                        if(u%3==0)Beam(p+Y(.01f),p+Y(1.51f),.066f,Zinc,41,4);
                    }
                }
            }
        }

        void Parking()
        {
            // Seven visible parking decks follow the U in plan. In the
            // close model the outer bays are open, with a recessed core,
            // edge beams, individual columns and a parapet around each end.
            Plan p=Extra[1];
            Cap(p,5.45f,0x797973,43,true);
            if(high){
                Storey(Recess[0],5.45f,25.09f,0x3a4247,43);
                float y=5.45f;
                for(int j=0;j<6;j++){
                    y+=3.28f;
                    Layer(p,y-.92f,y,0xb7b6ac,43);
                    Cap(p,y-.92f,Ledger,43,true);
                }
                int n=p.Rim.Length;
                for(int j=0;j<n;j+=2){
                    Vector3 a=At(p.Rim,j),b=At(p.Rim,(j+2)%n);
                    Vector3 d=(b-a).normalized,r=Right(d);
                    int bays=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/8.19f));
                    for(int k=0;k<bays;k++){
                        Vector3 o=Vector3.Lerp(a,b,k/(float)bays)+r*.29f;
                        Girder(o-d*.37f+Y(25.64f),o+d*.37f+Y(25.64f),1.08f,20.36f,0x9c9b96,43);
                    }
                }
            }else{
                Storey(p,5.45f,11.19f,0x4e5557,43);
                Storey(p,11.19f,12.27f,0xb7b6ac,43);
                Storey(p,12.27f,18.15f,0x4e5557,43);
                Storey(p,18.15f,19.18f,0xb7b6ac,43);
                Storey(p,19.18f,25.13f,0x4e5557,43);
            }
            Layer(p,25.13f,25.61f,0x767980,43);
            if(high)StoreyBand(p,25.28f,26.53f,0xababa3);
            else Storey(p,25.61f,26.49f,0xababa3,43);
            // Two nested runs of curved top-deck sun shades. The radial
            // supports are kept clear of the open central courtyard.
            Vector3 o2=P(-215.19f,7.68f);
            for(int k=0;k<2;k++){
                float r=39.46f+25.6f*k;
                Ledge(o2,144.54f,324.51f,r,11.35f,28.91f,.42f,0x8a94a0,41,high?60:20);
                foreach(int sign in Both){
                    Vector3 a=o2+Axis*r*sign,b=a+Left*36.07f;
                    Girder(a+Y(28.91f),b+Y(28.91f),11.35f,.42f,0x8a94a0,41);
                    for(int j=0;j<4;j++){
                        Vector3 q=Vector3.Lerp(a,b,j/3f)+Axis*.55f;
                        Beam(q+Y(25.39f),q+Y(28.66f),.151f,Zinc,41,5);
                    }
                }
                for(int j=1;j<(high?23:6);j++){
                    Vector3 r0=Unit(144.54f+180*j/(high?23:6));
                    Vector3 q=o2+r0*r;
                    Beam(q+Y(25.39f),q+Y(28.69f),.19f,Zinc,41,5);
                    if(high)Girder(q-r0*5.57f+Y(28.56f),q+r0*5.57f+Y(28.56f),.24f,.36f,Silver,41);
                }
            }
            // Two high-level pedestrian bridges cut across the double curb.
            for(int j=4;j<=5;j++){
                p=Extra[j];
                Cap(p,13.21f,Ledger,41,true);
                Storey(p,13.21f,13.94f,Zinc,41);
                Storey(p,13.94f,17.62f,0x456665,18,true);
                Layer(p,17.62f,18.32f,Silver,41);
            }
            foreach(int j in new[]{3,6}){
                p=Extra[j];
                Cap(p,6.17f,Slate,41,true);
                Layer(p,6.17f,6.72f,Silver,41);
            }
            Cap(Extra[7],10.77f,Seam,41,true);
            Layer(Extra[7],10.77f,11.28f,Cloud,41);
            Cap(Extra[7],14.86f,Seam,41,true);
            Layer(Extra[7],14.86f,15.34f,Pearl,41);
            // T1's smaller elevated stop and diagonal links at the parking end.
            for(int j=0;j<2;j++){
                var t=Walk[j];
                Course(t,3.46f,10.77f,11.28f,Chalk,43,true,true);
                Course(t,3.55f,14.86f,15.34f,Silver,41,true,true);
                if(!high)continue;
                Vector3 a=At(t,0),b=At(t,t.Length-2);
                foreach(int k in Both){
                    Vector3 u=Right(b-a)*k*1.61f;
                    for(int m=0;m<5;m++){
                        Vector3 p0=Vector3.Lerp(a,b,m*.25f)+u;
                        Beam(p0+Y(11.21f),p0+Y(15.03f),.101f,Seam,41,4);
                    }
                    Beam(a+u+Y(12.29f),b+u+Y(12.29f),.076f,Pearl,41,5);
                }
            }
        }

        // DTCEA-GL. The narrow shaft swells into the broad faceted equipment
        // storey. The control room is set back behind an exposed terrace.
        static readonly Vector3 Control=Pt(-458.40f,507.16f);
        void Tower()
        {
            float x=Control.x,z=Control.z;
            Drum(8,5.89f,5.19f,-3.42f,32.43f,0xb1aca0,43,x,z);
            Drum(8,5.19f,5.83f,32.43f,38.46f,0xb1aca0,43,x,z);
            Drum(8,5.83f,7.76f,38.46f,43.21f,0xb1aca0,43,x,z);
            Drum(8,7.76f,13.99f,43.21f,45.06f,0xa49d91,43,x,z);
            Drum(8,14.05f,14.05f,45.06f,46.46f,0xc3baaa,43,x,z);
            Drum(8,14.29f,14.29f,46.46f,47.12f,Graphite,41,x,z);
            Drum(8,13.97f,13.97f,47.12f,51.29f,0x38434a,18,x,z);
            Drum(8,14.23f,14.23f,51.29f,51.86f,Basalt,41,x,z);
            Drum(8,13.96f,10.36f,51.86f,54.67f,0xa79f90,43,x,z);
            Drum(8,9.53f,9.53f,54.67f,55.54f,Concrete,43,x,z);
            Drum(8,7.2f,7.2f,55.54f,57.69f,0x706d64,43,x,z);
            Drum(8,7.34f,9.54f,57.69f,63.44f,0x304953,18,x,z);
            Drum(8,10.35f,10.35f,63.44f,64.73f,0xdbdbd4,41,x,z);
            Drum(8,10.35f,9.71f,64.73f,65,Silver,41,x,z);
            for(int j=0;j<8;j++){
                Vector3 a=Unit(j*45),b=Unit((j+1)*45),n=(a+b).normalized,d=-Right(n);
                if(j%2==0)foreach(int k in Both){
                    Vector3 offset=d*k*1.041f;
                    Vector3 p=Control+n*5.48f+offset,q=Control+n*4.833f+offset;
                    // Narrow dark vertical channels run in front of the
                    // shaft. Their side returns taper beneath the cab.
                    Vector3 r=Control+n*5.47f+offset*1.32f;
                    Vector3 s=Control+n*7.22f+offset*1.67f;
                    Beam(p-Y(.26f),q+Y(32.43f),.49f,0x3b4547,40,6);
                    Beam(q+Y(32.43f),r+Y(38.46f),.51f,0x3b4547,40,6);
                    Beam(r+Y(38.46f),s+Y(43.43f),.57f,0x3b4547,40,6);
                }
                if(!high)continue;
                for(int k=0;k<=13;k++){
                    Vector3 p=Control+Vector3.Lerp(a,b,k/14f)*14.12f;
                    Beam(p+Y(46.94f),p+Y(51.49f),.138f,0xb2b2ab,41,4);
                }
                for(int k=0;k<3;k++){
                    Vector3 r=Vector3.Lerp(a,b,k/3f);
                    Beam(Control+r*7.41f+Y(57.62f),Control+r*9.64f+Y(63.51f),.122f,Pearl,41,6);
                    Vector3 p=Control+r*9.63f,q=Control+Vector3.Lerp(a,b,(k+1f)/3)*9.63f;
                    Beam(p+Y(55.2f),p+Y(56.63f),.051f,Silver,41,5);
                    Beam(p+Y(56.63f),q+Y(56.63f),.061f,Silver,41,5);
                    Beam(p+Y(56.14f),q+Y(56.14f),.046f,Silver,41,4);
                }
                Vector3 dish=Control+n*8.44f+Y(56.09f);
                Beam(dish-Y(.84f),dish+Y(.6f),.086f,Graphite,41,6);
                Beam(dish+n*.21f,dish+n*.48f+Y(.15f),.64f,Chalk,41,12);
            }
            if(!high)return;
            for(int j=0;j<3;j++){
                Vector3 p=Control+Unit(120*j)*4.91f;
                Beam(p+Y(64.84f),p+Y(67.71f+j*1.83f),.09f,Silver,41,6);
            }
            Drum(10,.49f,.39f,65,65.72f,Ledger,41,x,z);
            Drum(8,.166f,.145f,65.72f,73.14f,Silver,41,x,z);
            Ball(x,73.31f,z,.29f,.29f,0xa8392a,42,6);
        }

        // The same three-dimensional road sections drive the rendered mesh
        // and the projection used to trim duplicated elevated traffic.
        static Vector3 Route(float[] lane,int k)=>V(lane[k],lane[k+2],lane[k+1]);
        static Vector3 Edge(float[] lane,int k,float w)
        {
            Vector3 p=Route(lane,k);
            if(k==0)return Right(Route(lane,3)-p)*w;
            if(k==lane.Length-3)return Right(p-Route(lane,k-3))*w;
            Vector3 a=Right(p-Route(lane,k-3)),b=Right(Route(lane,k+3)-p);
            return (a+b)*(w/Mathf.Max(1.18f,1+Vector3.Dot(a,b)));
        }
        public static RoadFloor BridgeFloor(Vector2 origin)
        {
            var deck=new RoadFloor.Deck();
            for(int i=0;i<Drive.Length;i++){
                float[] lane=Drive[i];float r=Sizes[i][0]*.5f;
                for(int j=3;j<lane.Length;j+=3){
                    Vector3 a=Route(lane,j-3)+Anchor,b=Route(lane,j)+Anchor;
                    Vector3 u=Edge(lane,j-3,r),v=Edge(lane,j,r);
                    deck.Quad(a-u,b-v,b+v,a+u);
                }
            }
            return deck.Graded(origin);
        }
        void Viaducts()
        {
            for(int i=0;i<Drive.Length;i++){
                var lane=Drive[i];
                float r=Sizes[i][0]*.5f;
                Vector3 a=Route(lane,0),u=Edge(lane,0,r),h=Y(.86f);
                for(int j=3;j<lane.Length;j+=3){
                    Vector3 b=Route(lane,j),v=Edge(lane,j,r);
                    int deck=i==7?0x827e73:0x707173;
                    Quad(a-u,b-v,b+v,a+u,deck,43);
                    Quad(a+u-h,b+v-h,b-v-h,a-u-h,0x777773,43);
                    Quad(a-u-h,b-v-h,b-v,a-u,Concrete,43);
                    Quad(b+v-h,a+u-h,a+u,b+v,Concrete,43);
                    Vector3 d=(b-a).normalized;
                    if(high&&r>3.47f&&(b-a).sqrMagnitude>4.56f){
                        Vector3 c=Vector3.Lerp(a,b,.14f)+Y(.028f),e=Vector3.Lerp(a,b,.73f)+Y(.028f);
                        Girder(c,e,.131f,.054f,0xede4c9,42);
                    }
                    foreach(int k in Both){
                        if(Sizes[i][k<0?1:2]==0)continue;
                        Vector3 x=a+u*k*.961f,z=b+v*k*.961f;
                        // The curbs stop short of the merging road branches.
                        if((i==11||i==12)&&(j<9||j>lane.Length-10))continue;
                        if((i==9||i==10||i==3||i==4)&&(j<6||j>=lane.Length-6))continue;
                        if((i==2||i==3)&&(a-Route(lane,0)).sqrMagnitude<373)continue;
                        if((i==2&&b.y<.15f)||(i==9&&(a-Route(lane,0)).sqrMagnitude<180))continue;
                        if((i==0&&j>=lane.Length-6)||(i==1&&j<=3))continue;
                        if((i==13||i==14)&&(a-Route(lane,0)).sqrMagnitude<182)continue;
                        if((i==11||i==12)&&j<=18)continue;
                        if(!high){
                            Vector3 p=x+Y(.8f),q=z+Y(.8f);
                            if(k>0)Quad(z,x,p,q,Chalk,43);else Quad(x,z,q,p,Chalk,43);
                            continue;
                        }
                        Girder(x-d*.09f+Y(.61f),z+d*.09f+Y(.61f),.4f,.73f,Chalk,43);
                        Beam(x+Y(.92f),z+Y(.92f),.057f,Silver,41,4);
                        Beam(z+Y(.57f),z+Y(.92f),.057f,Silver,41,4);
                    }
                    a=b;u=v;
                }
            }
            foreach(var post in Supports){
                Vector3 p=At(post,0),q=At(post,2),d=Right(q-p);
                float h=post[4]-.66f,w=post[5]*.45f;
                if(!high){
                    Beam(p-Y(2.73f),p+Y(h),.93f,Concrete,43,4);
                    continue;
                }
                Drum(10,.75f,.74f,-3.21f,h-.47f,0xaba99e,43,p.x,p.z);
                Girder(p-d*w+Y(h),p+d*w+Y(h),1.59f,.85f,Concrete,43);
                if(high)foreach(int s in Both)
                    Beam(p+Y(h-2.26f),p+d*s*w*.74f+Y(h-.59f),.36f,0xbab9ac,43,5);
            }
        }

        public static bool Covers(float east,float north)
        {
            if(east< -690||north< -527||east>830||north>704)return false;
            east-=Anchor.x;north-=Anchor.z;
            foreach(var p in Plots)if(p.Has(east,north))return true;
            foreach(var p in Extra)if(p.Has(east,north))return true;
            float x=east-Control.x,z=north-Control.z;
            if(x*x+z*z<204.5f)return true;
            foreach(var p in Fixed)if(NearPath(p,east,north,2.93f))return true;
            foreach(var p in Arms)if(NearPath(p,east,north,2.27f))return true;
            foreach(var p in Walk)if(NearPath(p,east,north,2.12f))return true;
            return false;
        }

        // Fixed galleries include the shared stems of branching gate groups.
        // Each movable arm has a declining roof, nested sleeves and a swivel head.
        // Only the top and flanks are visible at the distant switch. The
        // final head gets an end plate so the sleeve stays closed in silhouette.
        void DistantSpan(Vector3 a,Vector3 b,float w,float h,bool cap)
        {
            Vector3 s=Right(b-a)*(w*.5f),d=Y(h);
            Quad(a-s,b-s,b+s,a+s,Aluminium,40);
            Quad(a-s-d,b-s-d,b-s,a-s,Seam,41);
            Quad(b+s-d,a+s-d,a+s,b+s,Seam,41);
            if(cap)Quad(b-s-d,b+s-d,b+s,b-s,Night,41);
        }
        void Boarding()
        {
            foreach(var path in Fixed){
                Vector3 p=At(path,path.Length-2);
                bool original=p.x< -330, south=Vector3.Dot(p-P(0,0),Axis)>16;
                for(int i=2;i<path.Length;i+=2){
                    Vector3 a=At(path,i-2),b=At(path,i),u=(b-a).normalized;
                    if(!high){DistantSpan(a-u+Y(9.91f),b+u+Y(9.91f),4.56f,4.25f,false);continue;}
                    Girder(a+Y(10.23f)-u*.2f,b+Y(10.23f)+u*.2f,4.8f,4.57f,original?0x403f3e:south?0x65777e:Pane,18);
                    if(south){
                        // Solid, ribbed vestibules at the south pier leave
                        // an eye-level strip of glass inside the sleeves.
                        Girder(a+Y(7.66f)-u*.23f,b+Y(7.66f)+u*.23f,4.91f,1.48f,Silver,40);
                        Girder(a+Y(10.22f)-u*.23f,b+Y(10.22f)+u*.23f,4.91f,1.13f,Porcelain,40);
                    }
                    if(original){
                        Girder(a+Y(9.83f),b+Y(9.83f),4.93f,.59f,0xb1aa9d,40);
                        Girder(a+Y(7.21f),b+Y(7.21f),4.93f,.67f,0xaca699,40);
                    }
                    Girder(a+Y(10.62f)-u*.25f,b+Y(10.62f)+u*.25f,5.24f,.61f,Pearl,41);
                    Girder(a+Y(6.41f)-u*.25f,b+Y(6.41f)+u*.25f,5.11f,.86f,Aluminium,41);
                    int n=Mathf.CeilToInt((b-a).magnitude/3.88f);
                    for(int j=0;j<n;j++){
                        Vector3 v=Vector3.Lerp(a,b,(j+.5f)/n);
                        foreach(int k in Both){
                            Vector3 x=v+Right(u)*2.41f*k;
                            Beam(x+Y(6.34f),x+Y(10.18f),.092f,Zinc,41,4);
                        }
                        if(n>7&&j%6==3){
                            bool available=true;
                            foreach(var drive in Service)
                                if(NearPath(drive,v.x,v.z,5.02f)){available=false;break;}
                            if(!available)continue;
                            foreach(int k in Both){
                                Vector3 corner=v+Right(u)*1.81f*k;
                                Beam(corner-Y(2.61f),corner+Y(6),.46f,Concrete,43,6);
                                Beam(corner+Y(3.61f),v+Y(5.77f),.21f,Chalk,43,5);
                            }
                        }
                    }
                }
                if(!high)continue;
                // The service lane passes immediately below part of the
                // T2 transverse gallery. Keep that part cantilevered.
                bool clearance=true;
                foreach(var drive in Service)
                    if(NearPath(drive,p.x,p.z,3.76f)){clearance=false;break;}
                if(clearance)Drum(8,1.05f,1.05f,-2.1f,5.93f,Concrete,43,p.x,p.z);
                Drum(12,2.71f,2.71f,5.71f,10.25f,Seam,40,p.x,p.z);
                Drum(12,2.82f,2.78f,10.25f,10.77f,Pearl,41,p.x,p.z);
            }
            foreach(var path in Arms){
                Vector3 end=At(path,path.Length-2);
                float length=0;
                for(int i=2;i<path.Length;i+=2)length+=(At(path,i)-At(path,i-2)).magnitude;
                float top=9.75f;
                for(int i=2;i<path.Length;i+=2){
                    Vector3 a=At(path,i-2),b=At(path,i),u=(b-a).normalized;
                    float l=(b-a).magnitude,next=top-1.44f*l/length;
                    Vector3 c=a-u*.31f+Y(top),d=b+u*.31f+Y(next);
                    float width=3.41f+.37f*(top-8.31f);
                    if(high)Girder(c,d,width,3.24f,Aluminium,40);
                    else DistantSpan(c,d,width,3.24f,i==path.Length-2);
                    top=next;
                    if(!high)continue;
                    Girder(c+Y(.095f),d+Y(.095f),width+.17f,.31f,Pearl,41);
                    if(l<1.21f)continue;
                    Vector3 r=Right(u)*(width*.5f+.051f);
                    Quad(c-r-Y(2.16f),d-r-Y(2.16f),d-r-Y(.83f),c-r-Y(.83f),Pane,18);
                    Quad(d+r-Y(2.16f),c+r-Y(2.16f),c+r-Y(.83f),d+r-Y(.83f),Pane,18);
                    if(l>9){
                        Vector3 m=(c+d)*.5f;
                        Girder(m-u*.46f,m+u*.46f,width+.22f,3.31f,Seam,41);
                        Girder(c-Y(3.07f),d-Y(3.07f),1.33f,.49f,Shadow,41);
                    }
                }
                if(!high)continue;
                Vector3 dir=(end-At(path,path.Length-4)).normalized;
                Girder(end-dir*1.64f+Y(8.17f),end+dir*.63f+Y(8.17f),3.99f,3.69f,Night,40);
                Girder(end-dir*1.44f+Y(8.49f),end+dir*.26f+Y(8.49f),4.23f,.43f,Zinc,41);
                foreach(int k in Both){
                    Vector3 p=end-dir*2.68f+Right(dir)*1.21f*k;
                    Beam(p+Y(.47f),p+Y(5.44f),.24f,Seam,41,6);
                    Box(1.41f,.73f,-.13f,1.21f,Night,42,p.x,p.z,Mathf.Atan2(dir.z,dir.x));
                }
            }
        }
        // Mitered centreline sections. The underside stays closed where service vehicles
        // pass under the floor. Side returns are independent of the upper glazing line.
        static Vector3 At(float[] path,int k)=>V(path[k],0,path[k+1]);
        static Vector3 Right(Vector3 v)=>V(v.z,0,-v.x).normalized;
        static Vector3 Side(float[] path,int k)
        {
            Vector3 a=At(path,k);
            if(k==0)return Right(At(path,2)-a);
            if(k==path.Length-2)return Right(a-At(path,k-2));
            Vector3 p=Right(a-At(path,k-2)),q=Right(At(path,k+2)-a);
            return (p+q)/Mathf.Max(1.04f,1+Vector3.Dot(p,q));
        }
        static Vector3 Y(float h)=>V(0,h,0);
        void Course(float[] path,float w,float lo,float hi,int col,int kind,bool roof=true,bool baseFace=false,float offset=0)
        {
            Vector3 a=At(path,0),u=Side(path,0);
            Vector3 l=a+u*(offset-w*.5f),r=a+u*(offset+w*.5f),b=Y(lo),t=Y(hi);
            Quad(r+b,l+b,l+t,r+t,col,kind);
            for(int k=2;k<path.Length;k+=2){
                a=At(path,k);u=Side(path,k);
                Vector3 p=a+u*(offset-w*.5f),q=a+u*(offset+w*.5f);
                Quad(l+b,p+b,p+t,l+t,col,kind);
                Quad(q+b,r+b,r+t,q+t,col,kind);
                if(roof)Quad(l+t,p+t,q+t,r+t,col,kind);
                if(baseFace)Quad(r+b,q+b,p+b,l+b,Seam,41);
                l=p;r=q;
            }
            Quad(l+b,r+b,r+t,l+t,col,kind);
        }

        static readonly int[] Both={-1,1};

        // Closed rectangular box girder between arbitrary 3D points, including
        // a closed soffit. Ends are normal to the horizontal projection of the run.
        void Girder(Vector3 a,Vector3 b,float w,float depth,int colour,int style)
        {
            Vector3 u=Right(b-a)*(w*.5f),d=Y(depth);
            Quad(a-u,b-u,b+u,a+u,colour,style);
            Quad(a+u-d,b+u-d,b-u-d,a-u-d,colour,style);
            Quad(a-u-d,b-u-d,b-u,a-u,colour,style);
            Quad(b+u-d,a+u-d,a+u,b+u,colour,style);
            Quad(a+u-d,a-u-d,a-u,a+u,colour,style);
            Quad(b-u-d,b+u-d,b+u,b-u,colour,style);
        }
        static bool NearPath(float[] path,float x,float z,float radius)
        {
            for(int i=2;i<path.Length;i+=2){
                float a=path[i-2],b=path[i-1],u=path[i]-a,v=path[i+1]-b;
                float t=Mathf.Clamp01(((x-a)*u+(z-b)*v)/(u*u+v*v));
                float r=x-a-u*t,q=z-b-v*t;
                if(r*r+q*q<=radius*radius)return true;
            }
            return false;
        }
        static readonly float[][] Service={
            new float[]{-181.04f,143.80f,-181.80f,140.43f,-184.85f,135.42f,-191.55f,114.32f,-195.97f,95.72f,-197.10f,85.06f,-197.61f,74.42f,-198.02f,57.59f,-195.99f,38.76f,-191.01f,12.52f,-183.56f,-10.93f,-174.83f,-30.68f,-163.96f,-53.20f,-149.36f,-74.21f,-134.60f,-91.68f,-110.26f,-110.97f,-88.81f,-126.27f,-65.06f,-136.45f,-37.03f,-146.38f,-6.45f,-151.26f,22.16f,-152.96f,48.24f,-149.48f,72.66f,-144.53f,99.35f,-133.72f,119.90f,-122.30f,140.92f,-105.87f,155.61f,-92.09f,161.71f,-89.26f,167.82f,-88.36f,173.55f,-88.71f,180.20f,-89.90f,187.12f,-93.08f,285.62f,-164.50f,305.21f,-178.70f,338.10f,-202.54f},
            new float[]{-181.04f,143.80f,-182.94f,147.56f,-189.11f,152.38f,-221.40f,175.72f,-227.05f,179.87f,-233.18f,183.54f,-239.69f,184.58f,-247.46f,186.71f,-248,186.90f,-266.69f,193.27f,-281.22f,199.16f,-287.78f,204.15f,-291.58f,208.69f,-305.72f,226.95f,-309.34f,233.15f,-314.11f,242.02f},
            new float[]{-687.63f,528.83f,-689.65f,524.18f,-696.29f,506.70f,-703,484.75f,-706.58f,466.14f,-708.48f,448.08f,-708.55f,430.31f,-706.72f,409.58f,-703.19f,391.01f,-697.98f,372.28f,-689.01f,350.95f,-681.44f,336.57f,-668.99f,317.31f,-657.56f,303.38f,-646.83f,291.63f,-635.34f,280.22f,-624.63f,271.20f,-618.17f,266.82f,-602.99f,257.96f,-586.24f,249.79f,-570.93f,243.55f,-549.68f,237.49f,-529.01f,234.77f,-502.71f,233.97f,-482.69f,235.28f,-467.03f,238.72f,-448.70f,244.21f,-434.77f,249.54f,-417.36f,258.25f,-406.57f,264.27f,-395.39f,271.74f,-383.01f,280.69f,-378.66f,283.78f,-375.37f,284.96f,-372.35f,284.71f,-369.72f,283.55f}
        };
        static readonly float[][] Fixed={
            new float[]{-698.46f,403.52f,-700.15f,403.19f,-719.85f,401.09f},
            new float[]{-685.86f,358.43f,-687.44f,357.90f,-729.34f,344.90f},
            new float[]{-684.59f,354.62f,-686,354.07f,-703.90f,346.97f},
            new float[]{-659.12f,311.86f,-660.58f,310.78f,-688.78f,289.18f},
            new float[]{-611.69f,268.63f,-612.47f,267.35f,-621.77f,252.05f},
            new float[]{-567.12f,248.34f,-567.60f,246.82f,-579.10f,210.92f},
            new float[]{-561.67f,246.59f,-562.12f,245.17f,-566.42f,226.87f},
            new float[]{-524.95f,239.54f,-525.10f,238.02f,-526.80f,219.32f},
            new float[]{-492,239.55f,-491.89f,238.04f,-490.49f,219.04f},
            new float[]{-463.06f,244.50f,-462.70f,243.04f,-457.80f,224.34f},
            new float[]{-433,255.11f,-432.38f,253.74f,-423.68f,235.94f},
            new float[]{-404.05f,270.97f,-403.26f,269.88f,-390.66f,252.78f},
            new float[]{-683.31f,514.90f,-703.91f,524.20f},
            new float[]{-698.41f,461.66f,-719.71f,465.36f},
            new float[]{-655.93f,307.52f,-657.08f,306.60f,-671.68f,294.90f},
            new float[]{-699.42f,408.45f,-700.98f,408.14f,-713.01f,406.92f},
            new float[]{-174.92f,136.51f,-176.38f,136.98f,-185.78f,140.08f,-213.78f,149.18f,-219.18f,146.68f,-223.08f,144.98f},
            new float[]{-186.98f,88.33f,-188.54f,88.46f,-199.04f,89.06f,-227.14f,90.56f,-232.34f,86.76f},
            new float[]{-188.68f,34.51f,-190.23f,34.28f,-226.23f,29.68f,-230.33f,22.58f,-227.23f,19.28f,-223.93f,17.68f,-190.43f,24.18f},
            new float[]{-176.98f,-15.32f,-178.38f,-15.86f,-185.68f,-18.76f,-210.68f,-28.46f,-213.18f,-38.06f},
            new float[]{-152.55f,-60.91f,-153.79f,-61.76f,-179.09f,-82.76f,-181.19f,-84.96f,-179.19f,-85.86f},
            new float[]{-95.65f,-114.35f,-96.55f,-115.78f,-114.85f,-141.08f,-117.05f,-140.08f},
            new float[]{-84.15f,-121.56f,-84.88f,-122.94f,-86.18f,-125.64f,-64.48f,-134.14f,-59.68f,-135.74f},
            new float[]{-8.34f,-144.71f,-8.88f,-148.42f,-12.68f,-176.02f,-3.78f,-178.32f},
            new float[]{42.55f,-143.50f,43.10f,-147.33f,47.40f,-179.23f},
            new float[]{100.95f,-124.31f,101.60f,-125.67f,102.80f,-128.27f,113.50f,-157.77f,116.90f,-158.77f},
            new float[]{136.45f,-100.49f,138.33f,-103.08f,157.43f,-128.98f,161.03f,-130.08f,162.33f,-125.18f},
            new float[]{-58.59f,-132.82f,-59.72f,-135.77f,-70.32f,-163.17f,-69.62f,-168.07f},
            new float[]{-51.23f,-135.64f,-51.74f,-137.06f,-52.34f,-139.06f,-63.04f,-167.36f},
            new float[]{0.52f,-145.97f,0.37f,-147.48f,-3.73f,-178.38f},
            new float[]{51.60f,-142.20f,51.90f,-143.68f,52.40f,-146.58f,57.30f,-178.18f},
            new float[]{91.72f,-128.17f,93.66f,-132.82f,105.76f,-163.82f,110.26f,-166.12f},
            new float[]{141.21f,-97.03f,142.16f,-98.19f,162.36f,-125.19f,165.36f,-126.19f},
            new float[]{-177.63f,128.10f,-181.47f,129.33f,-217.47f,140.93f},
            new float[]{-187.68f,78.71f,-191.43f,78.98f,-228.03f,81.28f},
            new float[]{-172.46f,-23.96f,-175.42f,-25.51f,-206.82f,-39.71f},
            new float[]{-185.66f,96.85f,-187.41f,97.12f,-190.61f,97.52f,-188.01f,107.42f,-181.51f,129.32f},
            new float[]{-189.35f,46.18f,-190.68f,46.10f,-192.38f,46,-191.58f,74.60f,-191.38f,79},
            new float[]{-179.92f,-5.61f,-181.39f,-5.97f,-183.49f,-5.97f,-188.39f,15.33f,-190.39f,24.13f},
            new float[]{-158.26f,-51.16f,-159.60f,-51.86f,-161.50f,-53.46f,-169,-38.66f,-175.40f,-25.46f},
            new float[]{-130.99f,-86.14f,-132.08f,-87.24f,-133.38f,-88.54f,-151.78f,-66.34f,-156.78f,-70.34f},
            new float[]{110.69f,-119.20f,111.48f,-120.52f,112.68f,-122.52f,134.78f,-105.92f,138.28f,-103.12f},
            new float[]{65.55f,-138.63f,65.97f,-140.07f,67.37f,-143.07f,88.77f,-134.97f,93.67f,-132.87f},
            new float[]{15.42f,-146.24f,15.38f,-148,15.98f,-150.60f,37.88f,-148.10f,43.08f,-147.30f},
            new float[]{-34.96f,-140.01f,-35.34f,-141.54f,-35.64f,-144.34f,-12.54f,-147.84f,-8.84f,-148.44f},
            new float[]{-228.04f,81.31f,-232.34f,86.71f},
            new float[]{-206.86f,-39.74f,-213.16f,-38.04f},
            new float[]{-156.75f,-70.39f,-176.35f,-86.39f,-179.25f,-85.89f},
            new float[]{-99.33f,-112.04f,-100.18f,-113.34f,-118.98f,-138.84f,-116.98f,-140.04f},
            new float[]{-63,-167.35f,-69.70f,-168.15f},
            new float[]{57.27f,-178.17f,53.67f,-183.47f},
            new float[]{113.46f,-157.79f,110.26f,-166.09f},
            new float[]{352.93f,-243.44f,351.69f,-242.61f,347.89f,-237.81f},
            new float[]{307.69f,-309.28f,306.51f,-308.38f,300.91f,-303.48f},
            new float[]{241.28f,-368.39f,239.97f,-367.49f,234.77f,-362.29f},
            new float[]{195.94f,-432.20f,194.79f,-431.38f,188.69f,-427.68f},
            new float[]{169.25f,-476.87f,167.88f,-476.83f,160.98f,-477.73f},
            new float[]{172.57f,-484.38f,171.06f,-484.51f,164.36f,-485.61f},
            new float[]{191.01f,-504.36f,190.30f,-505.46f,186.10f,-510.86f},
            new float[]{196.76f,-508.03f,196,-509.21f,194.40f,-514.91f},
            new float[]{191.05f,-450.33f,189.37f,-450.08f,183.17f,-447.48f},
            new float[]{238.65f,-382.24f,237.36f,-381.48f,232.66f,-379.48f},
            new float[]{306.27f,-323.79f,304.97f,-323.07f,299.67f,-320.27f},
            new float[]{352.37f,-255.18f,351.13f,-254.35f,344.63f,-258.05f},
            new float[]{248.11f,-525.62f,248.15f,-527.06f,248.85f,-532.46f},
            new float[]{240.82f,-529.27f,241,-530.58f,241.10f,-536.38f},
            new float[]{268.73f,-490.93f,269.83f,-491.75f,273.53f,-494.95f},
            new float[]{263.95f,-506.77f,265.15f,-507.67f,271.85f,-510.97f},
            new float[]{316.54f,-425.25f,317.79f,-426.23f,322.39f,-428.83f},
            new float[]{314.48f,-441.43f,315.79f,-442.28f,319.29f,-444.58f},
            new float[]{390,-327.92f,391.42f,-328.54f,394.22f,-338.64f},
            new float[]{455.99f,-310.64f,455.05f,-311.82f,452.35f,-313.62f},
            new float[]{534.48f,-358.41f,533.61f,-359.55f,530.11f,-364.35f},
            new float[]{519.62f,-356.67f,518.85f,-357.73f,514.65f,-361.33f},
            new float[]{597.89f,-404.01f,596.92f,-405.38f,594.92f,-409.38f},
            new float[]{580.59f,-400.42f,579.84f,-401.70f,577.64f,-406},
            new float[]{668.35f,-452.84f,669.44f,-453.82f,671.64f,-457.72f},
            new float[]{650,-456.37f,649.63f,-457.90f,651.83f,-461.60f}
        };
        static readonly float[][] Arms={
            new float[]{-719.85f,401.09f,-725.95f,390.89f,-724.85f,386.69f},
            new float[]{-729.34f,344.90f,-728.74f,341.50f},
            new float[]{-703.90f,346.97f,-707.80f,334.17f,-706.10f,330.17f},
            new float[]{-688.78f,289.18f,-690.28f,285.58f},
            new float[]{-621.77f,252.05f,-615.77f,239.05f},
            new float[]{-579.10f,210.92f,-575.30f,208.72f},
            new float[]{-566.42f,226.87f,-558.72f,215.37f,-554.22f,214.77f},
            new float[]{-526.80f,219.32f,-513.90f,210.32f,-511.40f,210.22f},
            new float[]{-490.49f,219.04f,-476.29f,212.64f,-473.19f,213.54f},
            new float[]{-457.80f,224.34f,-441.70f,220.94f,-439.20f,222.04f},
            new float[]{-423.68f,235.94f,-407.98f,234.34f,-405.38f,235.74f},
            new float[]{-390.66f,252.78f,-375.36f,254.38f,-372.66f,256.28f},
            new float[]{-703.91f,524.20f,-712.51f,516.20f,-713.61f,513.70f},
            new float[]{-719.71f,465.36f,-730.91f,457.16f,-731.11f,453.26f},
            new float[]{-671.68f,294.90f,-670.68f,283.30f,-668.28f,280.50f},
            new float[]{-713.01f,406.92f,-723.68f,405.84f},
            new float[]{-223.08f,144.98f,-237.38f,148.38f,-239.58f,146.78f},
            new float[]{-232.34f,86.76f,-251.44f,74.16f,-252.34f,70.56f},
            new float[]{-213.18f,-38.06f,-224.38f,-52.06f,-222.48f,-54.96f},
            new float[]{47.40f,-179.23f,53.70f,-183.43f,56.80f,-201.33f},
            new float[]{116.90f,-158.77f,126.60f,-144.07f},
            new float[]{-227.19f,19.28f,-228.69f,4.78f,-227.89f,1.18f},
            new float[]{-165.04f,-100.89f,-180.04f,-89.59f,-179.24f,-85.89f},
            new float[]{-102.53f,-146.83f,-110.23f,-144.73f,-117.53f,-143.63f,-117.03f,-140.03f},
            new float[]{-69.62f,-168.07f,-68.62f,-171.87f,-58.22f,-184.77f},
            new float[]{-63.04f,-167.36f,-42.34f,-171.36f},
            new float[]{-3.73f,-178.38f,13.87f,-180.38f},
            new float[]{57.30f,-178.18f,77.80f,-174.28f},
            new float[]{110.26f,-166.12f,128.66f,-171.92f},
            new float[]{165.36f,-126.19f,176.86f,-116.59f},
            new float[]{-217.47f,140.93f,-221.27f,137.13f,-227.57f,111.43f},
            new float[]{-228.03f,81.28f,-231.63f,78.28f,-232.63f,59.88f},
            new float[]{-206.82f,-39.71f,-208.42f,-43.81f,-197.72f,-56.81f},
            new float[]{347.89f,-237.81f,341.09f,-230.91f,337.89f,-234.41f},
            new float[]{300.91f,-303.48f,290.91f,-294.88f,285.41f,-297.78f},
            new float[]{234.77f,-362.29f,225.97f,-353.69f,221.57f,-355.09f},
            new float[]{188.69f,-427.68f,177.19f,-420.98f,173.09f,-426.18f},
            new float[]{160.98f,-477.73f,146.78f,-480.13f,145.58f,-484.53f},
            new float[]{164.36f,-485.61f,155.46f,-486.81f,154.66f,-494.01f},
            new float[]{186.10f,-510.86f,179.30f,-519.36f,181.80f,-523.86f},
            new float[]{194.40f,-514.91f,191,-527.41f,194.80f,-530.41f},
            new float[]{183.17f,-447.48f,164.07f,-439.28f,161.27f,-439.28f},
            new float[]{232.66f,-379.48f,223.86f,-375.58f,219.66f,-379.08f},
            new float[]{299.67f,-320.27f,288.47f,-314.67f,284.77f,-317.37f},
            new float[]{344.63f,-258.05f,317.23f,-273.45f},
            new float[]{248.85f,-532.46f,249.25f,-538.06f,252.75f,-538.16f},
            new float[]{241.10f,-536.38f,240.20f,-544.68f,243.10f,-546.38f},
            new float[]{273.53f,-494.95f,284.03f,-504.15f,288.43f,-503.15f},
            new float[]{271.85f,-510.97f,293.65f,-523.57f,296.25f,-520.87f},
            new float[]{322.39f,-428.83f,336.69f,-437.83f,340.39f,-433.93f},
            new float[]{319.29f,-444.58f,330.59f,-453.58f,333.89f,-450.18f},
            new float[]{394.22f,-338.64f,396.82f,-351.54f,400.02f,-351.44f},
            new float[]{452.35f,-313.62f,449.05f,-335.82f,450.55f,-338.52f},
            new float[]{530.11f,-364.35f,521.91f,-376.85f,525.11f,-379.85f},
            new float[]{514.65f,-361.33f,505.95f,-368.93f,509.25f,-373.73f},
            new float[]{594.92f,-409.38f,589.02f,-421.28f,593.72f,-423.68f},
            new float[]{577.64f,-406,571.54f,-418.90f,574.04f,-420.70f},
            new float[]{671.64f,-457.72f,679.34f,-471.82f},
            new float[]{651.83f,-461.60f,657.13f,-470.40f,661.43f,-472.90f}
        };
        static readonly float[][] Drive={
            new float[]{-645.46f,610.99f,0.07f,-620.52f,582.08f,3.19f,-613.26f,571.71f,4.23f,-608.12f,562.96f,5.05f,-603.97f,553.62f,5.89f,-599.47f,542.04f,6.90f,-597.25f,534.50f,7.54f,-596.85f,529.01f,7.99f,-597.26f,523.34f,8.46f,-598.60f,517.55f,8.94f,-602.84f,506.89f,9.88f,-612.49f,486.23f,11.74f},
            new float[]{-612.49f,486.23f,11.74f,-616.20f,477.09f,11.74f,-619.69f,464.74f,11.74f,-621.86f,452.59f,11.74f,-622.70f,441.62f,11.74f,-622.88f,430.18f,11.74f,-621.57f,419.89f,11.74f,-619.28f,408.54f,11.74f,-616.27f,397.89f,11.74f,-612.29f,388.32f,11.74f,-607.31f,379.34f,11.74f,-596.60f,363.51f,11.74f,-589.57f,355.56f,11.74f,-581.37f,348.12f,11.74f,-572.02f,341.47f,11.74f,-562.96f,335.76f,11.74f,-552.85f,330.60f,11.74f,-542.63f,326.45f,11.74f,-533.47f,323.93f,11.74f,-520.72f,322.44f,11.74f,-509.17f,321.98f,11.74f,-496.04f,322.50f,11.74f,-483.56f,324.56f,11.74f,-474.67f,326.78f,11.74f,-463.66f,330.91f,11.74f,-454.69f,335.18f,11.74f,-445.34f,340.57f,11.74f,-436.03f,347.52f,11.74f,-429.75f,353.21f,11.74f},
            new float[]{-429.75f,353.21f,11.74f,-424.23f,359,11.22f,-411.81f,372.03f,8.39f,-378.81f,409.30f,0.58f,-376.24f,411.23f,0.07f,-375.04f,412.12f,0.07f,-366.82f,413.92f,0.07f,-357.59f,412.40f,0.07f},
            new float[]{-429.75f,353.21f,11.74f,-427.68f,358.53f,11.37f,-427.01f,362.22f,11.13f,-427.24f,364.98f,10.95f,-428.39f,369.33f,10.66f,-440.30f,391.72f,9.03f,-445.43f,402.96f,8.24f,-447.88f,409.82f,7.77f,-453.81f,435.94f,6.04f,-456.93f,442.39f,5.58f,-459.83f,445.47f,5.31f,-464.07f,448.17f,4.99f,-467.85f,449.44f,4.73f,-472.23f,449.86f,4.45f,-477.58f,448.97f,4.10f,-481.19f,447.36f,3.84f,-484.71f,444.72f,3.56f,-487.64f,441.16f,3.26f,-489.55f,437.17f,2.98f,-490.49f,432.47f,2.67f,-490.27f,428,2.38f,-488.47f,422.30f,2,-486.19f,418.83f,1.73f,-482.63f,415.55f,1.42f,-478.70f,413.43f,1.13f,-475.08f,412.43f,0.89f,-469.88f,412.30f,0.55f,-465.78f,413.25f,0.28f,-462.84f,414.60f,0.07f},
            new float[]{-543.91f,474.69f,0.07f,-544.49f,469.52f,0.49f,-543.98f,465.73f,0.80f,-542.74f,461.94f,1.12f,-540.33f,458.08f,1.49f,-536.92f,454.84f,1.86f,-531.79f,452.20f,2.33f,-527.80f,451.36f,2.65f,-523.46f,451.46f,3,-519.09f,452.71f,3.37f,-515.48f,454.65f,3.70f,-512.06f,457.63f,4.06f,-509.64f,460.91f,4.39f,-507.58f,465.86f,4.82f,-507.32f,470.43f,5.19f,-508.20f,475.18f,5.58f,-509.93f,479.09f,5.92f,-512.39f,482.45f,6.25f,-515.74f,485.40f,6.61f,-518.58f,487.03f,6.88f,-522.79f,488.46f,7.23f,-528.75f,488.81f,7.71f,-555.12f,486.09f,9.84f,-560.69f,485.91f,10.29f,-566.52f,486.25f,10.76f,-566.98f,486.28f,10.77f,-593.18f,490.43f,11.32f,-598.52f,490.70f,11.43f,-601.72f,490.20f,11.50f,-612.49f,486.23f,11.74f},
            new float[]{-633.08f,542.45f,0.07f,-631.40f,531.77f,0.81f,-629.66f,525.23f,1.26f,-624.46f,514.27f,2.09f,-611.90f,498.28f,3.46f,-609.23f,493.46f,3.83f,-607.93f,489.32f,4.13f,-607.01f,477.97f,4.90f,-607,473.48f,5.20f,-610.06f,462.38f,5.98f},
            new float[]{-610.06f,462.38f,5.98f,-612.23f,451.22f,5.98f,-613.10f,441.87f,5.98f,-612.86f,432.25f,5.98f,-611.73f,421.70f,5.98f,-609.51f,410.65f,5.98f,-606.56f,401.14f,5.98f,-599.83f,385.69f,5.98f,-594.31f,377,5.98f,-589.31f,370.35f,5.98f,-576.67f,356.60f,5.98f,-559.34f,344.80f,5.98f,-548.83f,339.93f,5.98f,-539.59f,336.42f,5.98f,-528.86f,334.03f,5.98f,-520.07f,332.64f,5.98f,-508.92f,331.82f,5.98f,-495.30f,332.71f,5.98f,-484.81f,334.73f,5.98f,-476.85f,336.73f,5.98f,-467.44f,340.29f,5.98f,-457.63f,345.30f,5.98f},
            new float[]{-603.98f,461.50f,5.98f,-605.43f,444.77f,5.98f,-605.70f,435.64f,5.98f,-604.83f,423.94f,5.98f,-603.11f,415.12f,5.98f,-599.93f,407.49f,5.98f,-595.07f,398.46f,5.98f,-591.64f,394.04f,5.98f,-572.44f,373.83f,5.98f,-551.11f,352.58f,5.98f,-542.04f,347.18f,5.98f,-534.37f,343.40f,5.98f,-523.36f,340.62f,5.98f,-512.93f,339.37f,5.98f,-501.88f,339.88f,5.98f,-491.67f,341.28f,5.98f,-481.46f,343.48f,5.98f,-471.38f,347.15f,5.98f,-459.33f,352.90f,5.98f},
            new float[]{-457.63f,345.30f,5.98f,-444.20f,354.91f,4.87f,-435.06f,358.46f,4.20f,-426,359.82f,3.59f,-421.73f,359.38f,3.30f,-417.42f,358.26f,3,-412.34f,355.84f,2.62f,-400.47f,348.11f,1.66f,-395.18f,346.67f,1.29f,-387.30f,345.55f,0.75f,-377.34f,346.83f,0.07f},
            new float[]{-21.82f,209.36f,0.07f,-28.38f,210.46f,1.17f,-33.67f,210.54f,2.05f,-38.93f,210.17f,2.91f,-43.76f,209.12f,3.73f,-48.39f,207.38f,4.55f,-56.97f,202.44f,6.18f,-58.05f,201.82f,6.24f,-65.63f,193.95f,6.74f,-71.58f,182.17f,7.34f,-73.34f,176.16f,7.63f,-73.78f,173.84f,7.74f,-74.32f,171.03f,7.74f,-75.01f,161.12f,7.74f,-74.66f,149.30f,7.74f,-73.52f,134.58f,7.74f,-74.14f,129.25f,7.74f,-75.16f,125.14f,7.74f,-82.53f,111.87f,7.74f},
            new float[]{-132.75f,246.65f,0.07f,-101.38f,206.70f,4.55f,-98.19f,201.66f,5.08f,-95.72f,196.54f,5.58f,-93.77f,190.53f,6.13f,-89.16f,172.89f,7.74f,-83.40f,150.86f,7.74f,-82.21f,143.85f,7.74f,-81.32f,136.64f,7.74f,-81.36f,129.59f,7.74f,-82.53f,111.87f,7.74f},
            new float[]{-82.53f,111.87f,7.74f,-83.62f,108.56f,7.74f,-89.72f,99.35f,7.74f,-92.16f,94.42f,7.74f,-95.27f,84.15f,7.74f,-97.26f,68.62f,7.74f,-97.10f,61.18f,7.74f,-96.23f,50.03f,7.74f,-94.18f,38.27f,7.74f,-91.18f,28.33f,7.74f,-84.18f,12.63f,7.74f,-76.81f,0.93f,7.74f,-69.24f,-9.03f,7.74f,-61.94f,-16.31f,7.74f,-52.26f,-23.92f,7.74f,-42.73f,-30.33f,7.74f,-32.28f,-35.75f,7.74f,-19.02f,-40.93f,7.74f,-7.31f,-43.48f,7.74f,4.38f,-45.21f,7.74f,15.34f,-45.56f,7.74f,31.79f,-43.59f,7.74f,44.92f,-40.37f,7.74f,58.57f,-34.94f,7.74f,66.29f,-30.99f,7.74f,71.83f,-26.92f,7.74f,75.97f,-22.01f,7.74f,81.26f,-13.58f,7.74f,82.26f,-12.68f,7.74f},
            new float[]{-83.62f,108.56f,7.74f,-84.50f,97.21f,7.74f,-87.06f,83.63f,7.74f,-88.74f,71.21f,7.74f,-88.75f,61.48f,7.74f,-87.74f,48.93f,7.74f,-85.98f,39.79f,7.74f,-83.42f,30.90f,7.74f,-78.96f,20.28f,7.74f,-73.86f,11.08f,7.74f,-67.74f,2.25f,7.74f,-61.58f,-5.23f,7.74f,-55.55f,-11.13f,7.74f,-47.49f,-17.87f,7.74f,-38.86f,-23.42f,7.74f,-29.46f,-28.44f,7.74f,-18.42f,-32.55f,7.74f,-4.34f,-35.63f,7.74f,6.97f,-37.01f,7.74f,15.51f,-37.21f,7.74f,29.21f,-35.58f,7.74f,39.60f,-33.20f,7.74f,48.22f,-30.31f,7.74f,59.99f,-24.87f,7.74f,67.09f,-20.43f,7.74f,81.26f,-13.58f,7.74f},
            new float[]{82.26f,-12.68f,7.74f,98.15f,-4.51f,7.30f,101.84f,-3.13f,7.20f,109.58f,-0.23f,6.01f,120.65f,2,4.39f,130.59f,3.02f,2.95f,140.59f,3.70f,1.51f,150.56f,3.57f,0.07f},
            new float[]{82.26f,-12.68f,7.74f,95.76f,0.42f,7.27f,108.87f,8.05f,6.90f,112.18f,10.89f,6.79f,117.85f,17.74f,6.57f,120.07f,21.44f,6.46f,121.42f,25.34f,6.36f,121.47f,25.66f,6.35f,122.56f,32.26f,5.74f,121.91f,41.24f,4.92f,120.59f,45.71f,4.50f,116.34f,53.14f,3.72f,113.75f,56.48f,3.34f,109.97f,59.82f,2.88f,83.90f,76.19f,0.07f}
        };
        static readonly float[][] Sizes={
            new float[]{8.27f,1,1},
            new float[]{10.89f,1,1},
            new float[]{8.41f,1,1},
            new float[]{5.14f,1,1},
            new float[]{5.14f,1,1},
            new float[]{7.45f,1,1},
            new float[]{8.14f,1,0},
            new float[]{5.32f,0,1},
            new float[]{6.21f,1,1},
            new float[]{7.21f,1,1},
            new float[]{6.84f,1,1},
            new float[]{8.82f,1,0},
            new float[]{8.53f,0,1},
            new float[]{6.20f,1,1},
            new float[]{6.23f,1,1}
        };
        static readonly float[][] Supports={
            new float[]{-612.27f,570.02f,-611.36f,568.47f,4.39f,8.27f},
            new float[]{-602.52f,549.90f,-601.87f,548.22f,6.21f,8.27f},
            new float[]{-596.90f,528.41f,-597.03f,526.61f,8.04f,8.27f},
            new float[]{-602.80f,506.98f,-603.56f,505.35f,9.87f,8.27f},
            new float[]{-615.50f,478.82f,-616.18f,477.15f,11.74f,10.89f},
            new float[]{-621.04f,457.16f,-621.36f,455.39f,11.74f,10.89f},
            new float[]{-622.81f,434.87f,-622.83f,433.07f,11.74f,10.89f},
            new float[]{-620.12f,412.69f,-619.76f,410.93f,11.74f,10.89f},
            new float[]{-613.54f,391.34f,-612.85f,389.68f,11.74f,10.89f},
            new float[]{-602.34f,372,-601.33f,370.51f,11.74f,10.89f},
            new float[]{-588.43f,354.53f,-587.10f,353.32f,11.74f,10.89f},
            new float[]{-570.84f,340.73f,-569.32f,339.77f,11.74f,10.89f},
            new float[]{-551.24f,329.95f,-549.58f,329.27f,11.74f,10.89f},
            new float[]{-529.89f,323.52f,-528.10f,323.31f,11.74f,10.89f},
            new float[]{-507.56f,322.04f,-505.77f,322.11f,11.74f,10.89f},
            new float[]{-485.32f,324.27f,-483.54f,324.56f,11.74f,10.89f},
            new float[]{-463.94f,330.80f,-462.31f,331.55f,11.74f,10.89f},
            new float[]{-444.24f,341.39f,-442.80f,342.46f,11.74f,10.89f},
            new float[]{-418.71f,364.79f,-417.47f,366.09f,9.96f,8.41f},
            new float[]{-408.89f,375.32f,-407.70f,376.67f,7.70f,8.41f},
            new float[]{-394.04f,392.09f,-392.85f,393.44f,4.19f,8.41f},
            new float[]{-427.22f,364.75f,-427.64f,366.50f,10.97f,5.14f},
            new float[]{-434.81f,381.40f,-435.66f,382.99f,9.78f,5.14f},
            new float[]{-444.74f,401.47f,-445.48f,403.11f,8.34f,5.14f},
            new float[]{-450.86f,422.96f,-451.26f,424.71f,6.90f,5.14f},
            new float[]{-478.72f,448.46f,-480.37f,447.73f,4.02f,5.14f},
            new float[]{-510.18f,460.18f,-509.30f,461.73f,4.32f,5.14f},
            new float[]{-539.22f,487.73f,-541.01f,487.55f,8.56f,5.14f},
            new float[]{-553.54f,486.25f,-555.33f,486.08f,9.72f,5.14f},
            new float[]{-575.81f,487.68f,-577.59f,487.96f,10.96f,5.14f},
            new float[]{-601.93f,490.12f,-603.62f,489.50f,11.51f,5.14f},
            new float[]{-608.45f,468.25f,-608.92f,466.51f,5.57f,7.45f},
            new float[]{-611.59f,454.53f,-611.93f,452.76f,5.98f,8.14f},
            new float[]{-612.86f,432.23f,-612.67f,430.44f,5.98f,8.14f},
            new float[]{-609.35f,410.14f,-608.82f,408.42f,5.98f,8.14f},
            new float[]{-601.37f,389.24f,-600.65f,387.59f,5.98f,8.14f},
            new float[]{-589.36f,370.42f,-588.15f,369.09f,5.98f,8.14f},
            new float[]{-573.66f,354.56f,-572.18f,353.54f,5.98f,8.14f},
            new float[]{-554.74f,342.67f,-553.11f,341.91f,5.98f,8.14f},
            new float[]{-533.73f,335.12f,-531.97f,334.72f,5.98f,8.14f},
            new float[]{-511.58f,332.01f,-509.79f,331.88f,5.98f,8.14f},
            new float[]{-489.33f,333.86f,-487.56f,334.20f,5.98f,8.14f},
            new float[]{-467.88f,340.12f,-466.26f,340.90f,5.98f,8.14f},
            new float[]{-604.67f,453.53f,-604.83f,451.74f,5.98f,5.32f},
            new float[]{-605.37f,431.18f,-605.23f,429.39f,5.98f,5.32f},
            new float[]{-600.74f,409.44f,-600.05f,407.78f,5.98f,5.32f},
            new float[]{-588.58f,390.83f,-587.34f,389.52f,5.98f,5.32f},
            new float[]{-573.16f,374.58f,-571.90f,373.29f,5.98f,5.32f},
            new float[]{-557.31f,358.75f,-556.03f,357.48f,5.98f,5.32f},
            new float[]{-539.26f,345.81f,-537.65f,345.02f,5.98f,5.32f},
            new float[]{-517.81f,339.95f,-516.02f,339.74f,5.98f,5.32f},
            new float[]{-495.52f,340.75f,-493.73f,341,5.98f,5.32f},
            new float[]{-473.87f,346.24f,-472.18f,346.86f,5.98f,5.32f},
            new float[]{-451.13f,349.96f,-449.66f,351,5.44f,6.21f},
            new float[]{-434.98f,358.47f,-433.20f,358.74f,4.20f,6.21f},
            new float[]{-51.25f,205.73f,-52.81f,204.84f,5.09f,7.21f},
            new float[]{-67.26f,190.71f,-68.08f,189.11f,6.90f,7.21f},
            new float[]{-72.93f,177.54f,-73.40f,175.80f,7.57f,7.21f},
            new float[]{-74.50f,147.32f,-74.37f,145.53f,7.74f,7.21f},
            new float[]{-75.17f,125.12f,-76.04f,123.55f,7.74f,7.21f},
            new float[]{-109.04f,216.45f,-107.92f,215.04f,3.46f,6.84f},
            new float[]{-100.31f,205.01f,-99.35f,203.49f,4.73f,6.84f},
            new float[]{-92.14f,184.30f,-91.69f,182.56f,6.70f,6.84f},
            new float[]{-86.48f,162.63f,-86.02f,160.89f,7.74f,6.84f},
            new float[]{-81.83f,140.75f,-81.61f,138.97f,7.74f,6.84f},
            new float[]{-81.70f,124.40f,-81.82f,122.60f,7.74f,6.84f},
            new float[]{-90.37f,98.04f,-91.17f,96.43f,7.74f,8.82f},
            new float[]{-95.16f,84.50f,-95.45f,82.73f,7.74f,8.82f},
            new float[]{-97.13f,62.25f,-97.05f,60.45f,7.74f,8.82f},
            new float[]{-94.49f,40.03f,-94.18f,38.26f,7.74f,8.82f},
            new float[]{-87.01f,18.99f,-86.28f,17.34f,7.74f,8.82f},
            new float[]{-75.83f,-0.35f,-74.74f,-1.78f,7.74f,8.82f},
            new float[]{-61,-17.05f,-59.59f,-18.16f,7.74f,8.82f},
            new float[]{-42.90f,-30.22f,-41.32f,-31.07f,7.74f,8.82f},
            new float[]{-22.57f,-39.54f,-20.90f,-40.20f,7.74f,8.82f},
            new float[]{-0.78f,-44.45f,1,-44.71f,7.74f,8.82f},
            new float[]{21.51f,-44.82f,23.30f,-44.60f,7.74f,8.82f},
            new float[]{43.49f,-40.72f,45.23f,-40.25f,7.74f,8.82f},
            new float[]{64.13f,-32.10f,65.73f,-31.28f,7.74f,8.82f},
            new float[]{109.91f,-0.17f,111.67f,0.19f,5.96f,6.20f},
            new float[]{126.06f,2.56f,127.85f,2.74f,3.60f,6.20f},
            new float[]{105.78f,6.25f,107.34f,7.16f,6.99f,6.23f},
            new float[]{121.60f,26.45f,121.90f,28.23f,6.28f,6.23f},
            new float[]{120.91f,44.61f,120.27f,46.27f,4.60f,6.23f}
        };
        static readonly float[][] Walk={
            new float[]{-560.95f,343.29f,-551.11f,352.58f,-549.21f,354.57f,-561.44f,367.42f},
            new float[]{-580.08f,387,-589.02f,396.05f,-591.64f,394.04f,-601.37f,384.11f},
            new float[]{-64.10f,40.51f,-67.71f,36.54f,-83.42f,30.90f,-91.18f,28.33f,-100.99f,24.78f},
            new float[]{15.28f,-55.68f,15.34f,-45.56f,15.51f,-37.21f,15.53f,-15.75f}
        };
        static readonly Plan[] Plots={
            new Plan(new float[]{-703.28f,447.85f,-701.48f,465.65f,-697.68f,484.15f,-692.88f,500.55f,-684.58f,521.15f,-678.88f,532.35f,-673.18f,541.75f,-654.78f,530.65f,-655.88f,528.75f,-654.68f,524.95f,-657.58f,519.35f,-618.28f,499.15f,-621.78f,492.35f,-615.28f,489.05f,-617.78f,484.05f,-622.78f,469.65f,-624.88f,460.25f,-626.98f,442.05f,-626.98f,432.45f,-626.18f,422.15f,-623.48f,408.15f,-620.28f,397.25f,-614.98f,385.05f,-605.48f,368.85f,-593.68f,354.55f,-579.08f,341.45f,-568.18f,334.15f,-559.28f,329.35f,-548.68f,325.05f,-537.98f,321.75f,-528.98f,319.85f,-518.48f,318.45f,-506.28f,318.05f,-491.88f,318.85f,-477.68f,321.65f,-458.78f,328.95f,-447.58f,334.75f,-437.88f,341.45f,-431.18f,346.45f,-425.18f,352.35f,-420.08f,347.25f,-414.78f,352.45f,-408.48f,346.05f,-406.48f,347.95f,-361.78f,315.35f,-365.18f,311.25f,-374.78f,301.55f,-371.48f,297.95f,-373.98f,290.85f,-407.88f,266.35f,-415.48f,261.85f,-432.38f,253.75f,-442.38f,249.35f,-462.68f,243.05f,-479.48f,239.45f,-491.88f,238.05f,-509.88f,237.15f,-525.08f,238.05f,-541.28f,239.95f,-562.08f,245.15f,-579.28f,250.65f,-597.48f,258.95f,-612.48f,267.35f,-619.38f,271.95f,-629.78f,279.95f,-644.48f,293.35f,-657.08f,306.55f,-666.78f,319.75f,-677.68f,337.35f,-685.98f,354.05f,-692.48f,373.55f,-697.68f,391.75f,-701.68f,412.15f,-703.38f,427.75f},new int[]{148},new int[]{3,10,2,5,10,4,8,5,6,6,7,8,8,9,10,10,11,12,12,13,14,38,39,40,40,41,42,45,43,44,49,42,46,46,47,48,36,49,50,34,52,53,33,53,54,30,58,29,28,60,27,27,61,26,63,26,62,25,63,64,23,66,67,22,68,69,21,69,70,2,16,1,16,2,15,4,10,3,10,5,8,15,12,14,37,38,40,43,45,42,49,46,48,35,51,52,60,28,59,62,26,61,25,64,65,68,23,67,1,17,0,15,2,10,12,15,10,42,37,40,46,42,45,35,50,51,29,59,28,24,65,66,0,17,73,17,1,16,49,36,37,37,42,49,65,24,25,18,73,17,19,73,18,50,35,36,73,19,72,52,34,35,72,19,71,53,33,34,20,71,19,55,33,54,71,20,70,33,55,32,70,20,21,56,32,55,69,21,22,32,56,31,68,22,23,57,31,56,66,23,24,58,31,57,63,25,26,31,58,30,61,27,60,59,29,58}),
            new Plan(new float[]{-188.50f,88.50f,-185.30f,109.20f,-175.70f,139.10f,-138.90f,126.90f,-133.80f,126.80f,-131.70f,131.90f,-135.30f,133.70f,-133.30f,137.80f,-127.10f,148,-90.90f,125.10f,-97,114.40f,-106.10f,85.60f,-107.40f,55.20f,-102.20f,28.20f,-98.60f,17.70f,-88.70f,-1,-69.60f,-24.10f,-45.30f,-41.50f,-17.20f,-52.60f,-7.20f,-54.20f,12.40f,-55.80f,42.10f,-52,69.70f,-41.10f,93.50f,-23.30f,101.80f,-13.40f,110.10f,-9.80f,126.30f,-5.20f,133.80f,-4.30f,147.20f,-3.80f,151.80f,-16.10f,157.90f,-16.20f,177.50f,-37,186.80f,-46,187.20f,-51.20f,191.20f,-54.60f,172.20f,-81.40f,157.50f,-82.20f,149,-91.60f,142.20f,-98.20f,111.50f,-120.50f,101.60f,-125.70f,73.60f,-137.40f,66,-140.10f,51.90f,-143.70f,22.80f,-147.90f,0.40f,-147.50f,-16.40f,-145.10f,-35.30f,-141.50f,-51.70f,-137.10f,-71.80f,-129.40f,-84.90f,-122.90f,-100.20f,-113.30f,-120.90f,-97.80f,-132.10f,-87.20f,-153.80f,-61.80f,-159.60f,-51.90f,-178.40f,-15.90f,-181.40f,-6,-190.20f,34.30f,-191.20f,51.70f},new int[]{120},new int[]{3,1,2,5,6,7,5,8,9,23,24,25,29,26,27,27,28,29,29,30,31,31,32,33,33,34,35,40,22,39,22,40,21,21,43,20,45,20,44,19,45,46,18,49,17,17,50,51,17,51,52,15,54,55,15,55,56,0,12,59,12,0,11,1,3,0,8,5,7,29,25,26,33,36,31,36,33,35,39,22,38,44,20,43,49,18,48,50,17,49,54,16,53,59,12,58,11,3,4,10,5,9,25,29,23,31,36,29,21,40,41,19,46,47,13,58,12,5,10,4,29,36,23,43,21,42,11,4,10,37,23,36,3,11,0,38,23,37,58,13,57,23,38,22,14,57,13,42,21,41,57,14,56,45,19,20,15,56,14,47,18,19,54,15,16,48,18,47,53,16,52,16,17,52}),
            new Plan(new float[]{167.88f,-472.63f,182.78f,-470.63f,182.88f,-468.93f,203.08f,-466.53f,211.68f,-455.63f,198.58f,-446.33f,191.68f,-456.23f,189.38f,-450.13f,196.78f,-439.13f,195.18f,-438.03f,196.28f,-436.33f,192.88f,-433.93f,197.98f,-426.73f,220.38f,-442.43f,255.18f,-391.63f,242.78f,-382.63f,239.98f,-387.63f,235.58f,-384.83f,237.38f,-381.43f,242.78f,-374.33f,237.78f,-370.83f,241.78f,-365.03f,280.68f,-392.53f,322.48f,-332.43f,310.78f,-323.43f,306.58f,-329.13f,302.88f,-326.83f,306.58f,-320.13f,303.58f,-317.73f,306.88f,-312.83f,304.68f,-310.73f,309.68f,-304.23f,331.98f,-320.53f,368.28f,-270.33f,349.78f,-256.33f,351.88f,-253.23f,348.78f,-250.93f,352.08f,-245.93f,350.38f,-244.53f,352.88f,-240.83f,360.18f,-247.93f,357.88f,-231.63f,364.98f,-220.83f,239.88f,-129.63f,172.18f,-81.43f,191.18f,-54.53f,456.58f,-244.73f,453.58f,-248.93f,685.48f,-417.13f,684.48f,-423.13f,672.88f,-439.93f,668.78f,-437.33f,663.58f,-444.93f,671.78f,-450.83f,669.48f,-453.83f,667.08f,-456.23f,662.38f,-452.83f,659.88f,-456.73f,657.08f,-454.83f,655.58f,-457.23f,649.58f,-457.93f,643.48f,-453.33f,659.18f,-431.43f,600.08f,-388.43f,594.18f,-397.23f,603.08f,-404.73f,600.88f,-407.93f,592.88f,-402.33f,590.08f,-406.53f,587.38f,-404.63f,586.38f,-406.13f,579.88f,-401.73f,576.28f,-399.93f,589.38f,-381.33f,538.38f,-344.43f,533.28f,-353.03f,538.58f,-357.13f,535.58f,-361.13f,531.78f,-358.23f,528.98f,-362.03f,526.98f,-360.73f,525.38f,-362.73f,515.38f,-355.43f,528.58f,-336.53f,471.08f,-295.23f,457.38f,-313.43f,455.08f,-311.83f,453.08f,-310.13f,465.98f,-291.73f,453.38f,-282.63f,423.18f,-289.53f,398.48f,-267.63f,377.68f,-309.43f,394.18f,-320.63f,391.38f,-328.53f,387.38f,-335.93f,369.18f,-322.03f,299.18f,-420.13f,310.18f,-427.73f,316.18f,-419.63f,320.68f,-422.43f,313.98f,-430.93f,320.28f,-435.23f,312.38f,-447.43f,290.88f,-431.63f,251.38f,-488.03f,261.58f,-495.33f,267.88f,-486.63f,271.78f,-489.33f,265.78f,-497.43f,269.88f,-500.13f,265.18f,-507.63f,261.98f,-511.73f,243.68f,-499.03f,242.28f,-501.23f,245.18f,-520.23f,250.08f,-519.83f,250.98f,-527.03f,244.78f,-527.23f,244.98f,-530.23f,236.68f,-531.33f,230.88f,-503.13f,228.08f,-503.73f,211.78f,-492.73f,198.68f,-511.03f,188.18f,-504.33f,201.48f,-485.63f,200.68f,-482.73f,171.28f,-486.83f,170.58f,-478.73f,167.68f,-479.13f},new int[]{262},new int[]{1,2,3,5,6,7,8,9,10,10,11,12,18,16,17,15,18,19,19,20,21,24,25,26,27,28,29,29,30,31,33,34,35,35,36,37,37,38,39,40,41,42,43,44,45,42,46,47,62,48,49,49,50,51,52,53,54,54,55,56,56,57,58,58,59,60,52,61,62,67,65,66,67,68,69,69,70,71,71,72,73,78,76,77,78,79,80,80,81,82,84,85,86,86,87,88,47,90,91,92,93,94,94,95,96,101,99,100,101,102,103,109,107,108,109,110,111,106,112,113,115,116,117,118,119,120,121,122,123,126,124,125,1,128,129,129,130,0,5,7,8,13,10,12,16,18,15,19,21,22,24,26,27,32,29,31,40,35,37,37,39,40,46,43,45,74,47,48,52,54,56,61,58,60,65,67,64,64,69,71,76,78,75,75,80,82,84,86,88,92,94,96,99,101,98,98,103,104,107,109,106,112,106,111,115,117,118,115,120,121,124,126,123,1,129,0,13,5,8,10,13,8,14,15,19,29,24,27,24,29,32,35,40,33,43,46,42,52,56,58,69,64,67,80,75,78,47,88,89,32,92,96,103,98,101,111,106,109,120,115,118,127,123,126,128,1,127,5,13,4,14,19,22,24,32,23,91,40,42,61,52,58,73,64,71,83,75,82,23,96,97,98,104,97,105,106,113,115,121,114,3,123,127,127,1,3,104,14,22,96,23,32,51,52,62,64,73,63,75,83,74,22,97,104,113,114,121,4,123,3,14,104,13,92,33,91,49,51,62,47,74,83,123,105,121,105,113,121,105,123,4,48,62,63,48,73,74,105,13,104,105,4,13,48,63,73,97,22,23,47,83,84,92,32,33,88,47,84,40,91,33,90,47,89,47,91,42})
        };
        static readonly Plan[] Extra={
            new Plan(new float[]{-361.81f,315.33f,-334.61f,297.05f,-326.20f,308.76f,-168.88f,196.01f,-177.44f,184.07f,-142.73f,156.30f,-128.57f,145.53f,-132.20f,139.67f,-138.27f,144.13f,-181.38f,178.58f,-184.31f,174.49f,-133.35f,137.80f,-135.26f,133.70f,-131.70f,131.91f,-133.83f,126.77f,-138.86f,126.85f,-160.61f,135.49f,-245.69f,198.41f,-301.53f,238.45f,-361.69f,280.12f,-374,290.85f,-371.43f,297.94f,-374.83f,301.59f,-365.17f,311.23f},new int[]{48},new int[]{17,2,3,8,6,7,5,9,4,16,11,12,12,13,14,12,15,16,21,19,20,21,22,23,23,0,1,17,3,4,6,8,5,15,12,14,10,16,17,1,21,23,21,1,19,17,4,9,9,5,8,11,16,10,19,1,18,2,18,1,9,10,17,2,17,18}),
            new Plan(new float[]{-27.33f,139.55f,8.11f,113.70f,9.33f,112.37f,9.71f,111.05f,9.28f,109.09f,-13.32f,77.55f,-16.15f,69.04f,-16.48f,61.45f,-14.37f,53.81f,-11.16f,48.48f,-6.74f,43.30f,0,38.43f,6.86f,36.37f,14.54f,36.05f,20.07f,36.94f,25.48f,39.37f,31.17f,44.12f,42.98f,59.88f,54.11f,75.76f,55.31f,76.98f,57.28f,77.63f,59.07f,77.28f,94.54f,51.92f,97.11f,49.29f,97.65f,46.01f,96.56f,42.98f,87.03f,29.21f,73.22f,10.72f,65.45f,2.98f,54.26f,-5.64f,42.71f,-11.26f,30.13f,-15.79f,20.82f,-17.62f,15.53f,-17.96f,6.62f,-17.87f,0.93f,-17.22f,-6.71f,-15.53f,-15.43f,-12.74f,-26.46f,-7.81f,-35.10f,-2.39f,-42.31f,3.44f,-47.25f,8.37f,-52.53f,14.42f,-59.05f,22.94f,-62.42f,29.93f,-67.90f,46.21f,-68.81f,55.45f,-69.09f,65.57f,-68.44f,73.76f,-66.47f,84.61f,-62.10f,97.82f,-57.96f,105.78f,-35.57f,138,-33.94f,139.25f,-31.88f,139.97f,-29.61f,140.09f},new int[]{112},new int[]{4,1,2,2,3,4,21,18,19,19,20,21,24,22,23,22,24,25,28,16,27,15,28,29,32,13,31,13,32,33,12,35,36,12,36,37,11,38,39,10,40,41,8,43,44,8,44,45,6,47,48,50,5,49,5,50,51,54,52,53,52,54,55,5,1,4,52,0,5,18,21,17,26,22,25,17,27,16,13,34,12,35,12,34,10,39,40,43,8,9,6,49,5,52,5,51,52,55,0,22,17,21,17,22,26,11,37,38,42,9,41,47,6,7,1,5,0,27,17,26,39,10,11,49,6,48,28,15,16,47,7,46,30,15,29,46,7,45,15,30,14,45,7,8,31,14,30,43,9,42,14,31,13,41,9,10,34,13,33,37,11,12}),
            new Plan(new float[]{-231.80f,312.45f,-194.72f,286.42f,-218.91f,253.56f,-254.78f,279.17f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{11.53f,103.27f,47.25f,77.24f,41.59f,69.47f,5.87f,95.51f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{6.62f,-17.87f,15.53f,-17.96f,20.82f,-17.62f,21.03f,-55.06f,12.39f,-55.84f,4.01f,-55.20f,3.71f,-17.54f},new int[]{14},new int[]{1,2,3,0,4,5,5,6,0,4,1,3,1,4,0}),
            new Plan(new float[]{-67.90f,46.21f,-62.42f,29.93f,-98.59f,17.70f,-102.18f,28.18f,-103.32f,33.95f},new int[]{10},new int[]{3,1,2,0,3,4,3,0,1}),
            new Plan(new float[]{-514.16f,449.06f,-514.02f,449.85f,-511.63f,453.21f,-510.94f,453.60f,-510.15f,453.44f,-492.94f,441.19f,-492.48f,440.38f,-492.52f,439.60f,-495.28f,435.84f,-496.16f,435.74f,-513.82f,448.30f},new int[]{22},new int[]{4,1,2,2,3,4,7,5,6,9,7,8,5,9,10,1,10,0,10,4,5,5,7,9,1,4,10}),
            new Plan(new float[]{-558.42f,367.28f,-560.74f,365.02f,-582.65f,387.58f,-580.32f,389.84f},new int[]{8},new int[]{0,1,2,2,3,0}),
            new Plan(new float[]{-119.87f,201.42f,-119.21f,210.77f,-142.09f,226.74f,-150.25f,214.96f,-161.28f,211.73f,-195.52f,236.18f,-194.88f,249.03f,-174.84f,277.43f,-170.56f,274.16f,-190.02f,247.06f,-190.39f,238.74f,-160.39f,217.42f,-153.51f,219.55f,-138.23f,241.18f,-134.17f,238.05f,-139.33f,230.87f,-124.97f,220.52f,-117.64f,214.22f,-116.09f,210.06f,-116.90f,206.62f,-82.33f,133.11f,-86.09f,127.77f},new int[]{44},new int[]{11,3,4,9,6,7,7,8,9,15,13,14,1,16,17,1,18,19,0,20,21,19,0,1,10,6,9,2,13,15,20,0,19,6,10,5,18,1,17,4,5,10,2,16,1,4,10,11,16,2,15,3,11,12,13,2,12,3,12,2}),
            new Plan(new float[]{-117.44f,163.08f,-121.11f,156.99f,-135.63f,167.53f,-131.73f,173.23f},new int[]{8},new int[]{0,1,2,2,3,0})
        };
        static readonly Plan[] Recess={
            new Plan(new float[]{3.76f,110.40f,-18.04f,79.96f,-21.36f,70,-21.76f,60.84f,-19.24f,51.72f,-15.44f,45.40f,-10.32f,39.40f,-2.36f,33.64f,5.96f,31.16f,14.84f,30.80f,21.60f,31.88f,28.28f,34.88f,35,40.48f,47.24f,56.80f,57.72f,71.80f,91.12f,47.92f,92.20f,46.80f,92.24f,46.52f,91.84f,45.40f,82.76f,32.28f,69.24f,14.16f,62,6.92f,51.48f,-1.16f,40.68f,-6.44f,28.72f,-10.72f,20.16f,-12.40f,15.40f,-12.72f,6.96f,-12.64f,1.80f,-12.04f,-5.36f,-10.48f,-13.56f,-7.84f,-24,-3.16f,-32.04f,1.88f,-38.80f,7.36f,-43.40f,11.96f,-48.48f,17.76f,-54.56f,25.72f,-57.56f,31.92f,-62.72f,47.32f,-63.56f,55.80f,-63.84f,65.44f,-63.24f,73.08f,-61.36f,83.32f,-57.24f,95.76f,-53.44f,103.04f,-31.72f,134.32f,-30.84f,134.76f,-29.56f,134.68f},new int[]{96},new int[]{13,14,15,15,16,17,15,18,19,10,24,9,24,10,23,9,25,26,28,8,27,8,28,29,7,30,31,6,33,34,5,36,4,4,36,37,3,38,39,2,40,41,1,43,44,47,44,45,45,46,47,47,0,1,19,13,15,18,15,17,11,23,10,27,9,26,8,29,30,33,6,32,38,4,37,1,42,43,1,44,47,42,1,2,20,13,19,22,11,21,25,9,24,3,39,40,2,41,42,40,2,3,13,20,12,12,21,11,36,5,35,21,12,20,38,3,4,23,11,22,35,5,34,27,8,9,6,34,5,30,7,8,7,32,6,32,7,31})
        };
        static readonly Plan[] Ground={
            new Plan(new float[]{211.68f,-455.64f,198.56f,-446.32f,191.68f,-456.24f,189.36f,-450.12f,196.76f,-439.12f,195.16f,-438.04f,196.28f,-436.32f,192.88f,-433.92f,197.96f,-426.72f,220.36f,-442.44f,255.16f,-391.64f,242.76f,-382.64f,239.96f,-387.64f,235.56f,-384.84f,237.36f,-381.44f,242.76f,-374.32f,237.76f,-370.84f,241.76f,-365.04f,280.68f,-392.52f,322.48f,-332.44f,310.76f,-323.44f,306.56f,-329.12f,302.88f,-326.84f,306.56f,-320.12f,303.56f,-317.72f,306.88f,-312.84f,304.68f,-310.72f,309.68f,-304.24f,331.96f,-320.52f,368.28f,-270.32f,349.76f,-256.32f,351.88f,-253.24f,348.76f,-250.92f,352.08f,-245.92f,350.36f,-244.52f,352.88f,-240.84f,360.16f,-247.92f,357.88f,-231.64f,364.96f,-220.84f,340.80f,-203.24f,341.08f,-202.08f,339.88f,-200.08f,188.88f,-90.64f,181.48f,-87.16f,179.60f,-86.72f,172.20f,-81.40f,157.52f,-82.20f,149,-91.60f,142.20f,-98.20f,111.52f,-120.48f,101.60f,-125.68f,73.60f,-137.40f,66,-140.08f,51.92f,-143.68f,22.80f,-147.88f,0.40f,-147.48f,-16.40f,-145.08f,-35.28f,-141.48f,-51.68f,-137.08f,-71.80f,-129.40f,-84.88f,-122.88f,-100.20f,-113.28f,-120.88f,-97.80f,-132.08f,-87.20f,-153.80f,-61.80f,-159.60f,-51.88f,-176.12f,-20.28f,-179.16f,-13.36f,-181.40f,-6,-190.20f,34.28f,-191.20f,51.72f,-188.48f,88.52f,-185.28f,109.20f,-175.68f,139.12f,-139.40f,127.08f,-160.60f,135.48f,-245.68f,198.40f,-301.52f,238.44f,-361.68f,280.12f,-374,290.84f,-397.12f,274.24f,-408.16f,266.84f,-418.76f,260.92f,-436,252.32f,-449.56f,247.12f,-464.32f,242.68f,-479.48f,239.44f,-491.88f,238.04f,-512.16f,237.28f,-525.08f,238.04f,-541.28f,239.96f,-562.08f,245.16f,-579.28f,250.64f,-597.48f,258.96f,-612.48f,267.36f,-619.36f,271.96f,-629.76f,279.96f,-644.64f,293.72f,-655.28f,305.36f,-666.76f,319.76f,-677.68f,337.36f,-685.96f,354.04f,-692.48f,373.56f,-697.68f,391.76f,-701.68f,412.16f,-703.36f,427.76f,-703.28f,447.84f,-701.48f,465.64f,-697.68f,484.16f,-692.88f,500.56f,-684.56f,521.16f,-678.88f,532.36f,-673.16f,541.76f,-654.76f,530.64f,-655.88f,528.76f,-654.68f,524.96f,-657.56f,519.36f,-618.28f,499.16f,-621.76f,492.36f,-615.28f,489.04f,-617.76f,484.04f,-622.76f,469.64f,-624.88f,460.24f,-626.96f,442.04f,-626.96f,432.44f,-626.16f,422.16f,-623.48f,408.16f,-620.28f,397.24f,-614.96f,385.04f,-605.48f,368.84f,-593.68f,354.56f,-579.08f,341.44f,-568.16f,334.16f,-559.28f,329.36f,-548.68f,325.04f,-537.96f,321.76f,-528.96f,319.84f,-518.48f,318.44f,-506.28f,318.04f,-491.88f,318.84f,-477.68f,321.64f,-458.76f,328.96f,-447.56f,334.76f,-437.88f,341.44f,-431.16f,346.44f,-425.16f,352.36f,-420.08f,347.24f,-414.76f,352.44f,-408.48f,346.04f,-406.48f,347.96f,-361.80f,315.32f,-334.60f,297.04f,-326.20f,308.76f,-168.88f,196,-177.44f,184.08f,-142.72f,156.28f,-128.60f,145.56f,-127.08f,148,-90.88f,125.12f,-97,114.40f,-106.08f,85.60f,-107.40f,55.20f,-102.20f,28.20f,-98.60f,17.72f,-88.68f,-1,-69.60f,-24.08f,-45.28f,-41.48f,-17.20f,-52.60f,-7.20f,-54.20f,12.40f,-55.80f,42.12f,-52,69.72f,-41.08f,93.52f,-23.28f,101.80f,-13.40f,110.12f,-9.80f,126.32f,-5.20f,133.80f,-4.28f,147.20f,-3.80f,151.80f,-16.12f,157.92f,-16.20f,177.52f,-37,186.80f,-46,187.20f,-51.20f,191.16f,-54.56f,456.56f,-244.72f,453.56f,-248.92f,685.48f,-417.12f,684.48f,-423.12f,672.88f,-439.92f,668.76f,-437.32f,663.56f,-444.92f,671.76f,-450.84f,669.48f,-453.84f,667.08f,-456.24f,662.36f,-452.84f,659.88f,-456.72f,657.08f,-454.84f,655.56f,-457.24f,649.56f,-457.92f,643.48f,-453.32f,659.16f,-431.44f,600.08f,-388.44f,594.16f,-397.24f,603.08f,-404.72f,600.88f,-407.92f,592.88f,-402.32f,590.08f,-406.52f,587.36f,-404.64f,586.36f,-406.12f,579.88f,-401.72f,576.28f,-399.92f,589.36f,-381.32f,538.36f,-344.44f,533.28f,-353.04f,538.56f,-357.12f,535.56f,-361.12f,531.76f,-358.24f,528.96f,-362.04f,526.96f,-360.72f,525.36f,-362.72f,515.36f,-355.44f,528.56f,-336.52f,471.08f,-295.24f,457.36f,-313.44f,453.08f,-310.12f,465.96f,-291.72f,453.36f,-282.64f,423.16f,-289.52f,398.48f,-267.64f,377.68f,-309.44f,394.16f,-320.64f,391.36f,-328.52f,387.36f,-335.92f,369.16f,-322.04f,299.16f,-420.12f,310.16f,-427.72f,316.16f,-419.64f,320.68f,-422.44f,313.96f,-430.92f,320.28f,-435.24f,312.36f,-447.44f,290.88f,-431.64f,251.36f,-488.04f,261.56f,-495.32f,267.88f,-486.64f,271.76f,-489.32f,265.76f,-497.44f,269.88f,-500.12f,265.16f,-507.64f,261.96f,-511.72f,243.68f,-499.04f,242.28f,-501.24f,245.16f,-520.24f,250.08f,-519.84f,250.96f,-527.04f,244.76f,-527.24f,244.96f,-530.24f,236.68f,-531.32f,230.88f,-503.12f,228.08f,-503.72f,211.76f,-492.72f,198.68f,-511.04f,188.16f,-504.32f,201.48f,-485.64f,200.68f,-482.72f,171.28f,-486.84f,170.56f,-478.72f,167.68f,-479.12f,167.88f,-472.64f,182.76f,-470.64f,182.88f,-468.92f,203.08f,-466.52f,-138.28f,144.12f,-181.36f,178.56f,-184.32f,174.48f,-133.36f,137.80f,-134.44f,135.44f,-130.20f,142.92f,-132.20f,139.68f,-366.92f,309.48f,-365.16f,311.24f,-363.20f,313.60f,-371.44f,297.92f,-371.48f,297.96f,-373.24f,292.92f},new int[]{544,558,564,570},new int[]{1,2,3,4,5,6,6,7,8,14,12,13,11,14,15,15,16,17,20,21,22,23,24,25,25,26,27,29,30,31,31,32,33,33,34,35,36,37,38,38,39,40,43,44,45,171,48,49,171,49,50,170,53,169,55,169,54,168,55,56,167,59,166,166,60,61,166,61,62,67,163,66,162,69,161,69,162,68,71,161,70,74,71,72,72,73,74,274,75,76,75,274,275,277,278,272,273,274,76,284,78,79,280,282,279,279,282,283,80,284,79,82,142,81,140,83,84,86,139,85,139,86,87,137,88,89,135,90,91,133,92,93,131,95,96,131,96,97,129,99,100,127,101,102,123,107,122,107,123,106,121,108,116,116,108,109,112,114,111,114,112,113,114,115,116,116,117,118,118,119,120,144,145,146,146,147,148,281,149,150,76,152,153,156,157,158,172,173,174,178,175,176,176,177,178,178,179,180,180,181,182,38,184,185,200,187,189,187,188,189,190,191,192,192,193,194,194,195,196,196,197,198,190,199,200,205,203,204,205,206,207,207,208,209,209,210,211,216,214,215,216,217,218,218,219,220,222,223,224,185,227,228,229,230,231,231,232,233,238,236,237,238,239,240,246,244,245,246,247,248,243,249,250,252,253,254,255,256,257,258,259,260,263,261,262,269,265,266,266,267,268,269,270,271,1,3,4,9,6,8,12,14,11,15,17,18,20,22,23,28,25,27,36,31,33,33,35,36,38,40,41,183,43,45,171,50,170,54,169,53,59,167,58,60,166,59,68,163,67,70,161,69,160,71,74,276,75,275,155,272,273,152,76,77,282,78,284,151,280,281,80,283,284,138,87,88,140,85,139,132,93,94,132,94,95,101,128,100,126,102,103,122,108,121,116,111,114,121,118,120,143,144,146,279,149,281,76,153,154,277,158,159,178,174,175,46,182,45,187,200,186,190,192,194,199,196,198,203,205,202,202,207,209,214,216,213,213,218,220,222,224,225,229,231,233,236,238,235,235,240,241,244,246,243,249,243,248,252,254,255,252,257,258,261,263,260,269,266,268,9,1,4,6,9,4,10,11,15,25,20,23,20,25,28,31,36,29,170,50,51,168,56,57,163,68,162,75,276,74,151,282,280,282,151,78,143,80,142,137,89,90,134,91,92,99,129,98,111,116,110,118,121,116,80,148,283,281,150,151,156,272,155,158,277,156,174,178,172,182,46,180,201,186,200,190,194,196,207,202,205,218,213,216,185,225,226,28,229,233,240,235,238,248,243,246,257,252,255,264,260,263,265,269,264,1,9,0,10,15,18,20,28,19,228,36,38,53,170,52,164,66,163,78,151,77,83,141,82,85,140,84,106,123,105,110,116,109,108,122,107,283,148,279,180,46,178,199,190,196,211,202,209,221,213,220,19,233,234,235,241,234,242,243,250,252,258,251,271,260,264,264,269,271,241,10,18,233,19,28,159,74,276,152,77,151,87,138,139,124,105,123,125,105,124,45,182,183,189,190,200,202,211,201,213,221,212,18,234,241,250,251,258,0,260,271,10,241,9,229,29,228,159,276,277,105,125,104,178,46,172,211,186,201,185,212,221,260,242,258,242,250,258,242,260,0,104,125,103,47,172,46,212,186,211,186,212,185,242,9,241,242,0,9,126,103,125,222,185,221,234,18,19,102,126,127,225,185,222,229,28,29,101,127,128,227,185,226,36,228,29,100,128,129,185,228,38,130,98,129,184,38,41,98,130,97,184,41,183,97,130,131,183,41,42,95,131,132,43,183,42,93,132,133,48,172,47,92,133,134,172,48,171,91,134,135,52,170,51,90,135,136,55,168,169,90,136,137,57,167,168,88,137,138,58,167,57,83,140,141,165,166,62,142,82,141,63,165,62,81,142,80,64,165,63,148,143,146,165,64,164,143,148,80,65,164,64,149,279,148,66,164,65,76,154,273,71,160,161,155,273,154,74,159,160,272,156,277}),
            new Plan(new float[]{-13.32f,77.56f,-16.16f,69.04f,-16.48f,61.44f,-14.36f,53.80f,-11.16f,48.48f,-6.76f,43.28f,0,38.44f,6.84f,36.36f,14.56f,36.04f,20.08f,36.92f,25.48f,39.36f,31.16f,44.12f,42.96f,59.88f,54.12f,75.76f,55.32f,77,57.28f,77.64f,59.08f,77.28f,94.56f,51.92f,97.12f,49.28f,97.64f,46,96.56f,42.96f,87.04f,29.20f,73.24f,10.72f,65.44f,3,54.28f,-5.64f,42.72f,-11.28f,30.12f,-15.80f,20.80f,-17.64f,6.64f,-17.88f,0.92f,-17.24f,-6.72f,-15.52f,-15.44f,-12.76f,-26.48f,-7.80f,-35.12f,-2.40f,-42.32f,3.44f,-52.52f,14.44f,-59.04f,22.92f,-62.40f,29.92f,-67.92f,46.20f,-68.80f,55.44f,-69.08f,65.56f,-68.44f,73.76f,-66.48f,84.60f,-62.12f,97.80f,-57.96f,105.76f,-35.56f,138,-33.92f,139.24f,-31.88f,139.96f,-29.60f,140.08f,-27.32f,139.56f,8.12f,113.68f,9.32f,112.36f,9.72f,111.04f,9.28f,109.08f},new int[]{108},new int[]{16,13,14,14,15,16,19,17,18,17,19,20,23,11,22,10,23,24,7,28,29,8,27,28,7,29,30,6,31,32,5,33,34,3,36,37,2,38,39,2,39,40,0,42,43,0,43,44,47,45,46,45,47,48,0,49,50,53,51,52,45,0,44,13,16,12,21,17,20,12,22,11,27,8,26,7,30,31,4,35,36,35,5,34,42,1,41,49,45,48,51,53,50,17,12,16,12,17,21,6,33,5,3,37,38,0,45,49,0,50,53,22,12,21,33,6,32,42,0,1,23,10,11,41,1,40,25,10,24,40,1,2,10,25,9,38,2,3,26,9,25,36,3,4,9,26,8,35,4,5,28,7,8,31,6,7}),
            new Plan(new float[]{-194.72f,286.40f,-218.92f,253.56f,-254.80f,279.16f,-231.80f,312.44f},new int[]{8},new int[]{3,1,2,1,3,0})
        };
        static readonly Plan[] North={
            new Plan(new float[]{-697.68f,484.16f,-692.88f,500.56f,-684.56f,521.16f,-678.88f,532.36f,-673.16f,541.76f,-654.76f,530.64f,-655.88f,528.76f,-654.68f,524.96f,-657.56f,519.36f,-618.28f,499.12f,-621.76f,492.36f,-617.28f,490.08f,-618.24f,488.56f,-622.20f,478.80f,-625.80f,465.88f,-628.04f,453.08f,-628.92f,441.76f,-629.04f,429.44f,-627.68f,418.68f,-625.36f,407.32f,-622,395.52f,-617.76f,385.32f,-612.48f,375.88f,-601.24f,359.40f,-593.76f,351,-584.96f,343.04f,-575.36f,336.24f,-565.80f,330.24f,-555.24f,324.88f,-544.28f,320.44f,-534.24f,317.76f,-521.40f,316.28f,-508.96f,315.76f,-495.80f,316.28f,-482.52f,318.44f,-473.16f,320.76f,-461,325.28f,-451.60f,329.76f,-441.68f,335.56f,-431.84f,342.92f,-425.56f,348.60f,-424.20f,350.44f,-423.96f,351.16f,-420.08f,347.24f,-414.76f,352.44f,-408.48f,346.04f,-406.84f,347.60f,-401.64f,344.44f,-361.76f,315.36f,-365.16f,311.24f,-374.76f,301.56f,-371.48f,297.96f,-373.96f,290.84f,-407.88f,266.36f,-415.48f,261.84f,-432.36f,253.76f,-442.36f,249.36f,-462.68f,243.04f,-479.48f,239.44f,-491.88f,238.04f,-509.88f,237.16f,-525.08f,238.04f,-541.28f,239.96f,-562.08f,245.16f,-579.28f,250.64f,-597.48f,258.96f,-612.48f,267.36f,-619.36f,271.96f,-629.76f,279.96f,-644.48f,293.36f,-657.08f,306.56f,-666.76f,319.76f,-677.68f,337.36f,-685.96f,354.04f,-692.48f,373.56f,-697.68f,391.76f,-701.68f,412.16f,-703.36f,427.76f,-703.28f,447.84f,-701.48f,465.64f},new int[]{160},new int[]{3,8,2,6,3,4,4,5,6,6,7,8,8,9,10,10,11,12,41,42,43,43,44,45,45,46,47,47,48,49,50,51,52,37,53,54,35,56,57,34,57,58,63,30,62,64,29,63,28,65,27,67,26,66,26,67,68,23,70,71,21,72,73,21,73,74,15,78,79,16,77,78,14,79,0,2,8,1,3,6,8,13,10,12,40,41,43,50,45,47,47,49,50,53,50,52,36,55,56,30,63,29,27,66,26,25,68,69,22,71,72,17,77,16,8,0,1,10,13,8,39,40,43,38,50,53,36,54,55,29,64,28,24,69,70,14,0,8,8,13,14,45,39,43,50,38,45,69,24,25,78,15,16,79,14,15,45,38,39,77,17,76,53,37,38,18,76,17,54,36,37,76,18,75,56,35,36,19,75,18,57,34,35,75,19,74,33,34,58,74,19,20,59,33,58,74,20,21,33,59,32,72,21,22,60,32,59,71,22,23,61,32,60,70,23,24,32,61,31,68,25,26,62,31,61,66,27,65,31,62,30,65,28,64})
        };
        static readonly Plan[] South={
            new Plan(new float[]{-175.68f,139.12f,-138.88f,126.92f,-133.80f,126.80f,-131.68f,131.92f,-135.32f,133.68f,-133.32f,137.80f,-127.08f,148,-90.88f,125.12f,-97,114.40f,-106.08f,85.60f,-107.40f,55.20f,-102.20f,28.20f,-98.60f,17.72f,-88.68f,-1,-69.60f,-24.08f,-45.28f,-41.48f,-17.20f,-52.60f,-7.20f,-54.20f,12.40f,-55.80f,42.12f,-52,69.72f,-41.08f,93.52f,-23.28f,101.80f,-13.40f,110.12f,-9.80f,126.32f,-5.20f,133.80f,-4.28f,147.20f,-3.80f,151.80f,-16.12f,157.92f,-16.20f,177.52f,-37,186.80f,-46,187.20f,-51.20f,191.20f,-54.60f,172.20f,-81.40f,157.52f,-82.20f,149,-91.60f,142.20f,-98.20f,111.52f,-120.48f,101.60f,-125.68f,73.60f,-137.40f,66,-140.08f,51.92f,-143.68f,22.80f,-147.88f,0.40f,-147.48f,-16.40f,-145.08f,-35.28f,-141.48f,-51.68f,-137.08f,-71.80f,-129.40f,-84.88f,-122.88f,-100.20f,-113.28f,-120.88f,-97.80f,-132.08f,-87.20f,-153.80f,-61.80f,-159.60f,-51.88f,-178.40f,-15.88f,-181.40f,-6,-190.20f,34.28f,-191.20f,51.72f,-188.48f,88.52f,-185.28f,109.20f},new int[]{120},new int[]{3,4,5,3,6,7,21,22,23,27,24,25,25,26,27,27,28,29,29,30,31,31,32,33,20,36,37,20,37,38,19,41,18,43,18,42,17,43,44,16,47,15,15,48,49,15,49,50,13,52,53,13,53,54,10,58,9,1,9,58,1,59,0,6,3,5,27,23,24,31,34,29,34,31,33,20,38,19,42,18,41,47,16,46,48,15,47,52,14,51,58,10,57,59,1,58,8,3,7,23,27,21,29,34,27,19,38,39,17,44,45,57,10,56,9,1,2,3,8,2,27,34,21,41,19,40,11,56,10,2,8,9,35,21,34,56,11,55,36,21,35,12,55,11,21,36,20,55,12,54,40,19,39,13,54,12,43,17,18,52,13,14,45,16,17,51,14,50,46,16,45,50,14,15})
        };

    }
}
