using UnityEngine;

namespace ReCivil {
    // Jeppesen, the A bridge, South Terminal district and three concourses.
    // Plan data © OpenStreetMap contributors, ODbL. X east and Z north.
    public sealed class TerminalKDEN : Form {
        public const double Lat=39.8497790,Lon=-104.6738278;
        const int Shell=0xedece5,Veil=0xe0e3df,Seam=0xbac6ca,Alloy=0x8b999f,Light=0xd4dad8,
            Charcoal=0x364956,Ice=0x8cb0bb,Blue=0x577c91,Smoke=0x395a6c,Slate=0x566976,
            Warm=0xc5bcae,Concrete=0xa49c8e,Sand=0xc4ad91,Road=0x5b5e5e;
        const int Window=16,Wall=18,Screen=39,Rib=40,Metal=41,Paint=42,Stone=43;
        readonly bool near;
        TerminalKDEN(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var den=new TerminalKDEN(target,origin,radians,detail);
            den.Jeppesen();
            den.Membrane();
            den.South();
            den.Boarding();
        }
        public static bool Covers(float east,float north){
            float a=Mathf.Abs(east);
            if(a>730 || north>1540 || north< -486)return false;
            if(north>800)return B.Has(east,north)||C.Has(east,north);
            if(north>350)return A.Has(east,north)||(north<395 && Mathf.Abs(east-3)<8);
            if(north>=206)return Transfer.Has(east,north)||Connector.Has(east,north)||Mathf.Abs(east-3)<8;
            if(north< -194)return (east>=-100 && east<=92 && north>=-257 && north<=-232) ||
                (Mathf.Abs(east+1)<28 && north>=-319) || (east>=-24 && east<=-5 && north< -319) ||
                Terminal.Has(east,north);
            return Terminal.Has(east,north) || (a>=116 && a<148 && north>=-167 && north<76);
        }

        sealed class Plan{
            internal readonly int Outer;
            internal readonly int[] P,Top;
            internal int Count=>P.Length/2;
            internal Plan(int outer,int[] p,int[] triangles){Outer=outer;P=p;Top=triangles;}
            internal Vector3 At(int i,float y=0)=>V(P[i*2]*.01f,y,P[2*i+1]*.01f);
            internal int Next(int i)=>i==Outer-1?0:i==Count-1?Outer:i+1;
            internal bool Has(float x,float z){
                bool inside=false;
                for(int i=0;i<Count;i++){
                    var a=At(i);var b=At(Next(i));
                    if((a.z>z)!=(b.z>z) && x<a.x+(b.x-a.x)*(z-a.z)/(b.z-a.z))inside=!inside;
                }
                return inside;
            }
        }
        void Cover(Plan plan,float y,int colour){
            var t=plan.Top;
            for(int j=0;j<t.Length;j+=3)
                m.Tri(World(plan.At(t[j],y)),World(plan.At(t[j+1],y)),World(plan.At(t[j+2],y)),colour,Metal);
        }
        void Skin(Vector3 a,Vector3 b,float bottom,float top,int c,int style){
            var u=Vector3.up;
            Quad(a+u*bottom,b+u*bottom,b+u*top,a+u*top,c,style,bottom);
        }
        void Roof(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int style=Metal,bool both=false){
            if(Vector3.Cross(b-a,d-a).y>0){
                Quad(a,b,c,d,col,style);
                if(both)Quad(d,c,b,a,col,style);
            }else{
                Quad(d,c,b,a,col,style);
                if(both)Quad(a,b,c,d,col,style);
            }
        }
        void Rod(Vector3 a,Vector3 b,float r,int c=Alloy,int n=4)=>Beam(a,b,r,c,Metal,n);

        void Jeppesen(){
            // The ground shell follows the sawtooth curb, including the north
            // security hall and both triangular projections at the south door.
            foreach(var plan in new[]{Terminal,Transfer,Connector}){
                bool low=plan==Terminal;
                float hi=low?16.8f:21.44f;
                for(int i=0;i<plan.Count;i++){
                    var a=plan.At(i);var b=plan.At(plan.Next(i));
                    float n=(b-a).magnitude;
                    if(near){
                        Skin(a,b,-4,5.3f,Concrete,Stone);
                        Skin(a,b,5.3f,10.1f,Smoke,Window);
                        Skin(a,b,10.1f,11.25f,Warm,Metal);
                        Skin(a,b,11.25f,hi-.67f,Blue,Wall);
                        Skin(a,b,hi-.67f,hi,Light,Paint);
                        if(n>7)Rod(a+Vector3.up*10.25f,b+Vector3.up*10.25f,.28f,Seam);
                    }else Skin(a,b,-4,hi,Blue,Wall);
                }
                Cover(plan,hi,low?Seam:Light);
            }
            // The south glass screen spans the full 210-foot valley and has
            // its own inclined piers. Paired steel stays land on the plaza.
            for(int s=-1;s<=1;s+=2){
                float z=Mid+s*(Step*8.5f);
                int n=near?24:10;
                for(int j=0;j<n;j++){
                    float x=-32.004f+64.008f*j/n,u=-32.004f+64.008f*(j+1)/n;
                    var a=V(x*s,Valley(x),z);var b=V(u*s,Valley(u),z);
                    Quad(V(a.x,15.81f,z),V(b.x,15.81f,z),b,a,Smoke,Wall);
                    if(near){
                        Rod(a,b,.15f,Seam);
                        var foot=V(a.x,13,z+s*1.56f);
                        Rod(foot,a,.152f,Light,6);
                        if(j%3==0){
                            var joint=Vector3.Lerp(foot,a,.48f)+V(0,0,s*1.44f);
                            Rod(foot,joint,.122f,Alloy);Rod(joint,a,.122f,Alloy);
                        }
                    }
                }
                // A real 18.29 m high terminal-end screen above the platform.
                if(s<0){
                    Box(65,12,-3,12.35f,Warm,Stone,0,z+3);
                    Skin(V(32.3f,0,z),V(-32.3f,0,z),12.35f,16.2f,Smoke,Window);
                }
                float a1=s*32;
                Skin(V(a1,0,Mid+s*Step*8.5f),V(a1,0,Mid-s*Step*8.5f),16.8f,Lift+22.36f,Smoke,Wall);
                if(near)for(int j=0;j<18;j++){
                    float v=Mid+Step*(j-8.5f);
                    Rod(V(a1,16.8f,v),V(a1,Lift+22.36f,v),.23f,Light);
                    if(j<17)Rod(V(a1,Lift+12.36f,v),V(a1,Lift+12.36f,v+Step),.27f,Light);
                }
                Curb(s);
            }
            Walkway();
            RoofPlant();
        }
        void RoofPlant(){
            // Raised linear roof monitors alongside the anchor walk. These
            // occupy the conventional roofs outside the fabric footprint.
            for(int s=-1;s<=1;s+=2){
                float x=s*71.52f;
                for(int j=0;j<4;j++){
                    float z=-136.41f+j*60.93f;
                    Loft(Rect(17.21f,55.11f,16.73f,x,z),Rect(16.16f,54.18f,18.33f,x,z),Alloy,Screen);
                    Loft(Rect(16.8f,55.19f,18.33f,x,z),Rect(14.17f,52.63f,18.95f,x,z),Veil,Rib);
                    if(!near)continue;
                    for(int k=-1;k<=1;k++){
                        float u=z+k*15.67f;
                        Box(10.08f,10.71f,18.93f,19.53f,Seam,Metal,x,u);
                        for(int m=-1;m<=1;m+=2)
                            Drum(9,1.49f,1.27f,19.53f,19.94f,Slate,Metal,x+m*2.31f,u);
                    }
                }
                if(near){
                    Rod(V(62*s,17,-169.7f),V(62*s,17,74),.21f,Light,6);
                    for(int j=0;j<14;j++){
                        float z=Mid+(j-6.5f)*Step;
                        Box(1.09f,2.82f,16.77f,17.31f,Alloy,Metal,59.18f*s,z);
                        Rod(V(s*50.29f,Lift+13.45f,z+Step*.5f),V(s*59.18f,17.27f,z),.12f,Seam);
                    }
                }
            }
            // A raised roof spine follows the passenger connection northward.
            for(int i=0;i<2;i++){
                float z=i==0?148.15f:237.24f;
                float x=i==0?1.81f:3.12f;
                float h=i==0?16.79f:21.43f;
                float w=i==0?18.31f:48.49f,d=i==0?45.08f:12.96f;
                int n=near?12:4;
                Vector3 R(float u,float s)=>V(x+w*u,h+.72f+(1-u*u)*2.81f,z+s*d);
                for(int j=0;j<n;j++){
                    float a=2f*j/n-1,b=2f*(j+1)/n-1;
                    var l=R(a,-1);var r=R(b,-1);var p=R(b,1);var q=R(a,1);
                    Roof(l,r,p,q,Mathf.Abs(a)<.4f?Ice:Veil,Mathf.Abs(a)<.4f?Wall:Rib);
                    Quad(V(r.x,h,r.z),V(l.x,h,l.z),l,r,Blue,Wall);
                    Quad(V(q.x,h,q.z),V(p.x,h,p.z),p,q,Blue,Wall);
                    if(near)Rod(l,q,.143f,Light);
                }
                for(int s=-1;s<=1;s+=2){
                    float u=x+s*w;
                    Skin(V(u,0,z+s*d),V(u,0,z-s*d),h,h+.73f,Alloy,Metal);
                }
            }
        }

        const float CurbSouth=-176,CurbLength=268.22f,CurbWidth=28.5f,CurbCentre=102.1f;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            // Both upper levels share a footprint. The ramps stop at the
            // edge of this model, so leave the adjoining street network open.
            for(int side=-1;side<=1;side+=2) {
                float x=side*CurbCentre;
                deck.Span(V(x,0,CurbSouth),V(x,0,CurbSouth+CurbLength),CurbWidth);
            }
            return deck.Build(origin);
        }
        void Curb(int side){
            const float south=CurbSouth,span=CurbLength;
            // Three elevations remain visually separate with open column bays.
            for(int level=0;level<2;level++){
                float h=level==0?5.62f:11.14f;
                Box(CurbWidth,span,h-.86f,h,Concrete,Stone,side*CurbCentre,south+.5f*span);
                Box(20.3f,span-.3f,h,h+.06f,Road,Stone,side*104.74f,south+.5f*span);
                Box(.62f,span,h,h+.78f,Light,Stone,side*116,south+.5f*span);
                if(near)for(int j=0;j<3;j++)
                    Box(.13f,span-.6f,h+.065f,h+.095f,Shell,Paint,side*(98.6f+j*5.81f),south+.5f*span);
            }
            for(int i=0;i<15;i+=near?1:3){
                float z=south+8.9f+i*17.82f;
                Drum(near?12:5,.78f,.7f,-3,10.3f,Concrete,Stone,side*112.81f,z);
                if(near){
                    var joint=V(side*112.81f,7.75f,z);
                    for(int k=-1;k<=1;k+=2)Rod(joint,V(side*112.81f,10.31f,z+4.17f*k),.36f,Warm,6);
                }
            }
            // An independent lightweight fabric canopy hangs above each curb.
            // The smaller repeated peaks read separately from the Great Hall.
            int cells=29,parts=near?4:2;
            for(int j=0;j<cells;j++){
                float center=south+span*(j+.5f)/cells;
                Vector3 Cloth(float u,float v){
                    float t=1-Mathf.Abs(v);
                    float rise=(1-u)*(1-u)*4.47f*t*t;
                    return V(side*(89.2f+u*21.2f),18.65f-2.57f*u+rise+1.68f*(1-t)*u,
                        center+span*.5f*v/cells);
                }
                int depth=near?3:1;
                for(int k=0;k<parts;k++){
                    float v=-1f+2f*k/parts,w=-1f+2f*(k+1)/parts;
                    for(int i=0;i<depth;i++){
                        float a=i/(float)depth,b=(i+1)/(float)depth;
                        Roof(Cloth(a,v),Cloth(a,w),Cloth(b,w),Cloth(b,v),Shell,Paint,near);
                    }
                }
                if(near){
                    var mast=Cloth(0,0);
                    Rod(mast+Vector3.up*.83f,V(side*89.2f,10.85f,center),.24f,Light,7);
                    Rod(mast,Cloth(1,0),.116f,Seam);
                    Rod(Cloth(1,-1),V(side*94,11.14f,center-4.48f),.122f,Light);
                }
            }
            // Narrow garage-side roof on the two mapped long islands.
            float z0=side>0?-166.7f:-163.7f,z1=side>0?73.35f:75.5f;
            float mid=side>0?132.1f:-131.1f;
            int count=near?12:5;
            Vector3 Arch(float t,bool north)=>V(mid+14.1f*t,13.72f+3.17f*(1-t*t),
                north?z1-4.2f*t*t:z0+4.2f*t*t);
            for(int i=0;i<count;i++){
                float a=2f*i/count-1,b=2f*(i+1)/count-1;
                Roof(Arch(a,false),Arch(a,true),Arch(b,true),Arch(b,false),Veil,Rib,true);
                if(near)for(int k=0;k<2;k++)Rod(Arch(a,k==0),Arch(b,k==0),.16f,Alloy);
            }
            for(int i=0;i<12;i+=near?1:3){
                float z=Mathf.Lerp(z0+4.6f,z1-4.6f,(float)i/11);
                Rod(V(mid,-2,z),V(mid,16.9f,z),.45f,Light,near?8:4);
                if(near)for(int s=-1;s<=1;s+=2)Rod(V(mid,10.9f,z),V(mid+12*s,14.53f,z),.23f,Seam,5);
            }
        }

        void Walkway(){
            // Over the taxi lane the free span is 365 ft x 45 ft. Neither
            // supports nor roof volumes extend down into the 45 ft opening.
            const float x=3.42f,mid=311.47f,half=55.626f;
            Box(13.72f,2*half,13.72f,15.17f,Alloy,Metal,x,mid);
            Box(12.82f,2*half,15.17f,20.37f,Blue,Wall,x,mid);
            Box(14.2f,2*half,20.37f,20.9f,Light,Rib,x,mid);
            // Seat each end on the irregular survey footprints. A glazed
            // descending gallery meets A's lower roof above the tapered nose.
            Box(17.64f,9.1f,11.55f,20.84f,Blue,Wall,x,251.81f);
            Box(18.58f,9.11f,20.84f,21.72f,Light,Metal,x,251.81f);
            Box(16.57f,7.02f,10.01f,15.04f,Alloy,Metal,x,370.64f);
            for(int i=0;i<4;i++){
                float z0=367+i*9.45f,z1=z0+9.45f,h=21.02f-i*.71f;
                Loft(Rect(16.43f,9.58f,12.95f,x,(z0+z1)*.5f),Rect(15.67f,9.58f,h,x,(z0+z1)*.5f),Blue,Wall);
                Box(16.91f,9.62f,h,h+.54f,Light,Rib,x,(z0+z1)*.5f);
                if(near)for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++){
                    var basePt=V(x+8.33f*s,13.01f,z0+3.13f*j);
                    Rod(basePt,V(x+7.97f*s,h,basePt.z),.16f,Light);
                }
            }
            Quad(V(x-6.86f,13.72f,mid-half),V(x+6.86f,13.72f,mid-half),
                V(x+6.86f,13.72f,mid+half),V(x-6.86f,13.72f,mid+half),Charcoal,Metal);
            if(near)for(int s=-1;s<=1;s+=2){
                float u=x+6.62f*s;
                for(int i=0;i<16;i++){
                    float a=mid-half+i*half/8,b=a+half/8;
                    Rod(V(u,15,a),V(u,20.49f,a),.17f,Light);
                    Rod(V(u,i%2==0?15:20.49f,a),V(u,i%2==0?20.49f:15,b),.18f,Seam);
                    Rod(V(u,20.52f,a),V(u,21.48f,(a+b)*.5f),.11f,Alloy);
                    Rod(V(u,21.48f,(a+b)*.5f),V(u,20.52f,b),.11f,Alloy);
                }
                Rod(V(u,16.2f,mid-half),V(u,16.2f,mid+half),.12f,Light);
            }
        }
        // Severud's structural spacing. Pairs of peaks are 150 feet apart,
        // rows 60 feet apart, alternating with a 210-foot valley cable.
        const float Mid=-40.37f,Step=18.288f,PeakX=22.86f;
        // DEN's architectural manual gives 189 feet over the local datum.
        const float Lift=10.94f;
        static float Valley(float x)=>Lift+30.64f-8.28f*x*x/(32.004f*32.004f);

        void Membrane(){
            for(int i=0;i<17;i++)for(int side=-1;side<=1;side+=2){
                bool high=i==5 || i==11;
                float z=Mid+Step*(i-8);
                float y=Lift+12.36f+(high?31.6992f:26.8224f);
                float h=y-(high?3.18f:1.47f);
                // Each patch spans an elliptical collar to a scalloped outer
                // cable, a pair of arched valleys and a shared centre seam.
                // Both sides use identical stations at every shared boundary.
                int count=near?32:16,steps=near?5:2;
                Vector3 Cable(int j){
                    float t=(j%count)*4f/count;
                    if(t<1){
                        float x=32.004f*t;
                        return V(x,Valley(x),-Step*.5f);
                    }
                    if(t<2){
                        float u=(t-1)*2-1,p=1-Mathf.Abs(u);
                        return V(32.004f+18.288f*p*p,Lift+22.36f-8.91f*p*p,u*Step*.5f);
                    }
                    if(t<3){
                        float x=32.004f*(3-t);
                        return V(x,Valley(x),Step*.5f);
                    }
                    float q=1-2*(t-3);
                    return V(0,Lift+30.64f+(high?4.3f:2.35f)*(1-q*q),q*Step*.5f);
                }
                Vector3 RingAt(int j,float t){
                    var b=Cable(j);
                    float x=b.x-PeakX,w=b.z;
                    float radius=(high?2.73f:2.32f)/Mathf.Sqrt(x*x+w*w);
                    float f=radius+(1-radius)*t;
                    float curve=t+t*(1-t)*(.76f+.12f*Mathf.Abs(w)/9.144f);
                    return V(side*(PeakX+x*f),Mathf.Lerp(h,b.y,curve),z+w*f);
                }
                // This direction-based ring keeps the cable stays perfectly
                // continuous through the ridges and across the centreline.
                for(int j=0;j<count;j++){
                    int k=(j+1)%count;
                    for(int i2=0;i2<steps;i2++){
                        float a=(float)i2/steps,b=(i2+1f)/steps;
                        var p=RingAt(j,a);var q=RingAt(k,a);
                        var r=RingAt(k,b);var u=RingAt(j,b);
                        bool eave=j>=count/4 && j<count/2;
                        Roof(p,q,r,u,j%9==0?0xe9eae4:Shell,Paint,near && (eave || i==0 || i==16));
                        if(near && (j==0 || j==count/2 || j==count*7/8))
                            Rod(p+Vector3.up*.04f,u+Vector3.up*.04f,.079f,Seam);
                    }
                    if(near && j>=count/4 && j<count/2)Rod(RingAt(j,1),RingAt(k,1),.107f,Seam);
                    if(near && j<count/4)Rod(RingAt(j,1),RingAt(k,1),.096f,Seam);
                }
                float cx=PeakX*side;
                if(near){
                    // Circular cap, narrow clerestory at the two raised pairs,
                    // and an integral tapered lightning finial at every mast.
                    float a=high?2.84f:2.43f,top=high?h+1.85f:h;
                    if(high){
                        Drum(18,a,2.04f,h-.17f,top,Ice,Wall,cx,z);
                        for(int j=0;j<12;j++){
                            float angle=j*Mathf.PI/6;
                            Rod(Polar(a,h,angle)+V(cx,0,z),Polar(2.05f,top,angle)+V(cx,0,z),.09f,Light);
                        }
                    }
                    Drum(18,high?2.11f:a,1.46f,top-.075f,y,Veil,Paint,cx,z);
                    Drum(10,.25f,.049f,y,y+2.61f,Seam,Metal,cx,z);
                    Rod(V(cx,Lift+12.33f,z),V(cx,h,z),.43f,Seam,8);
                    var tip=V(50.29f*side,Lift+13.45f,z);
                    var anchor=V(59.75f*side,16.9f,z);
                    Rod(tip,anchor,.19f,Alloy,5);
                    Rod(tip,V(side*49.7f,16.9f,z),.25f,Light,6);
                    for(int s=-1;s<=1;s+=2)
                        Rod(V(32.004f*side,Lift+22.36f,z+s*Step*.5f),anchor,.093f,Alloy);
                }else{
                    Drum(6,high?3.15f:2.65f,.5f,h-.12f,y+1.11f,Veil,Paint,cx,z);
                }
            }
        }
        void South(){
            // 14-storey hotel w348668321. The two curtain walls widen toward
            // the tips. A continuous cove cuts through the upper floor bands.
            const float centre=-3.91f,deck=16.21f;
            float Crown(float u,float side){
                float x=u*.5f+.5f;
                float notch=Mathf.Max(0,1-12.6f*(x-.5f)*(x-.5f));
                return 60.65f-(16.8f-side*2.14f)*notch*notch;
            }
            Vector3 Edge(float u,float y,float s){
                float w=80.5f+14.78f*(y-21.4f)/39.25f;
                return V(centre+w*u,y,-244.24f+s*(11.72f-.63f*u*u)+.85f*u);
            }
            Vector3 Top(float u,int s)=>Edge(u,Crown(u,s),s);
            int n=near?52:22;
            for(int i=0;i<n;i++){
                float a=2f*i/n-1,b=2f*(i+1)/n-1;
                for(int s=-1;s<=1;s+=2){
                    var p=Edge(a*s,21.4f,s);
                    var q=Edge(b*s,21.4f,s);
                    var r=Top(b*s,s);var t=Top(a*s,s);
                    int tint=i%7==0?0x49778e:i%7==1?0x517e91:0x416f87;
                    Quad(p,q,r,t,tint,Wall);
                    var away=V(0,0,.104f*s);
                    Quad(t+away-Vector3.up*.62f,r+away-Vector3.up*.62f,r+away,t+away,Seam,Metal);
                    if(near){
                        Rod(t+away,r+away,.127f,Light,5);
                        float low=Mathf.Max(21.4f,21.4f+(Mathf.Abs(t.x-centre)-80.5f)*39.25f/14.78f);
                        float baseX=(t.x-centre)/(80.5f+14.78f*(low-21.4f)/39.25f);
                        if(t.y-low>.1f)Rod(Edge(baseX,low,s)+away,t+away,.065f,Alloy);
                        for(int j=0;j<11;j++){
                            float h=21.42f+3.58f*j;
                            if(h+.33f>Mathf.Min(r.y,t.y))continue;
                            var l=Edge(a*s,h,s)+away;var u=Edge(b*s,h,s)+away;
                            Quad(l,u,u+Vector3.up*.25f,l+Vector3.up*.25f,j==0?Light:Seam,Metal);
                        }
                    }
                }
                Roof(Top(a,1),Top(b,1),Top(b,-1),Top(a,-1),Slate,Rib);
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<(near?11:1);j++){
                    int split=near?11:1;
                    float l=21.4f+j*39.25f/split,h=21.4f+(j+1)*39.25f/split;
                    var a=Edge(s,l,s);var b=Edge(s,l,-s);var c=Edge(s,h,-s);var d=Edge(s,h,s);
                    Quad(a,b,c,d,Smoke,Window);
                    if(near)Rod(c,d,.133f,Seam);
                }
            }
            // A broad flight of stairs and two inclined piers leave the
            // passage between plaza and train hall open underneath the hotel.
            Box(164,24.2f,20.74f,21.41f,Light,Metal,centre,-244.2f);
            for(int s=-1;s<=1;s+=2){
                float x=centre+59*s;
                Loft(Rect(38,19,-3,x,-243.38f),Rect(52,20.5f,15.1f,x,-243.38f),Sand,Stone);
                // Three-storey triangular conference glazing sits back from
                // the tapered overhang and the plaza's thin perimeter beam.
                for(int j=0;j<10;j++){
                    float a=17.7f+6.45f*j,b=a+6.45f;
                    float Floor(float u)=>Mathf.Max(.24f,Mathf.Min(14.04f,(u-34)*.33f));
                    var p=V(centre+s*a,Floor(a),-255.76f);
                    var q=V(centre+s*b,Floor(b),-255.76f);
                    var r=V(q.x,15.07f,q.z);var t=V(p.x,15.07f,p.z);
                    if(s>0)Quad(q,p,t,r,Blue,Wall);else Quad(p,q,r,t,Blue,Wall);
                    if(near){
                        Rod(p,q,.27f,Light,5);
                        Rod(p,t,.126f,Charcoal);
                        if(j%2==0)Rod(p,r,.14f,Alloy);
                    }
                }
                Rod(V(centre+s*17.7f,15.04f,-255.86f),V(centre+s*82.2f,15.04f,-255.86f),.41f,Light,6);
                float z=-222.15f;
                Box(66.1f,66.7f,deck-1.46f,deck,Warm,Stone,centre+49.67f*s,z);
                for(int j=0;j<3;j++){
                    float pos=centre+s*(21+j*21.3f);
                    Rod(V(pos,-2,z),V(pos,deck-1.4f,z),.89f,Concrete,near?10:5);
                    if(near)for(int k=-1;k<=1;k+=2)
                        Rod(V(pos,9,z),V(pos+k*8,deck-1.42f,z),.45f,Alloy,7);
                }
                // Deeply recessed, glazed lobby below the projecting wings.
                Box(46.72f,17.34f,16.24f,20.79f,Smoke,Wall,centre+50.91f*s,-244.22f);
                var foot=V(centre+25*s,.5f,-252.01f);
                Rod(foot,V(centre+42*s,20.84f,-252.01f),.92f,Warm,near?9:5);
                Rod(foot,V(centre+16*s,20.84f,-252.01f),.75f,Light,near?8:4);
                if(near){
                    for(int i=0;i<15;i++){
                        var p=V(centre+s*(28+3.2f*i),16.2f,-253.17f);
                        Rod(p,p+Vector3.up*4.64f,.112f,Light);
                    }
                }
            }
            Box(36.8f,48,14.76f,deck,Concrete,Stone,centre,-211.6f);
            Box(66.6f,44.9f,-2,.22f,Sand,Stone,-.68f,-285.21f);
            // Single wide staircase splits into three inclined escalator lanes.
            int steps=near?36:8;
            for(int i=0;i<steps;i++){
                float p=i/(float)steps,q=(i+1)/(float)steps;
                var a=V(-14.75f,1+15.2f*p,-267+31*p);
                var b=V(9.01f,a.y,a.z);
                var u=Vector3.up*(15.2f/steps);
                var d=V(0,0,31f/steps);
                Quad(b,a,a+u,b+u,Sand,Stone);
                Roof(a+u,b+u,b+u+d,a+u+d,Warm,Stone);
            }
            if(near)for(int i=0;i<=4;i++){
                float x=-14.77f+i*5.95f;
                Rod(V(x,2.15f,-267),V(x,17.33f,-236),.13f,Alloy,6);
            }
            Wave(false);Wave(true);
            // Twin railheads and the island platform are in the OSM positions.
            for(int i=0;i<2;i++){
                float x=i==0?-21.58f:-6.43f;
                Box(4.18f,212,-.6f,.06f,Slate,Stone,x,-378.6f);
                for(int s=-1;s<=1;s+=2)
                    Box(.143f,212,.06f,.25f,Alloy,Metal,x+s*.718f,-378.6f);
            }
            Box(10.85f,209,-2,1.11f,Warm,Stone,-13.95f,-379.2f);
            if(near){
                for(int s=-1;s<=1;s+=2)Box(.44f,209,1.11f,1.145f,0xe4ba62,Paint,-13.95f+4.97f*s,-379.2f);
                for(int j=0;j<7;j++){
                    float z=-323-24*j;
                    Box(9.6f,22.2f,5.34f,5.68f,Light,Rib,-14,z);
                    for(int k=-1;k<=1;k+=2)
                        Rod(V(-14,1.1f,z+7*k),V(-14,5.43f,z+7*k),.29f,Alloy,7);
                }
            }
        }

        // Alloy and glass diagrids. Curved lips cantilever in both directions
        // from the narrow side seats. The two shells meet at different levels.
        void Wave(bool station){
            float mid=station?-289.55f:-234.58f,baseY=station?1.62f:16.42f;
            float half=station?27.48f:19.31f,depth=station?29.23f:40.14f;
            float rise=station?15.62f:9.7f,cx=station?-.25f:-1.18f;
            Vector3 Point(float u,float v){
                float x=Mathf.Sin(u*1.55f),y=Mathf.Cos(u*1.55f);
                return V(cx+half*x,baseY+rise*y+v*v*(1.46f+1.25f*y),
                    mid+depth*v*(.106f+.894f*y*y)+2.15f*x);
            }
            int a=near?20:10,b=near?10:4;
            for(int i=0;i<a;i++){
                float u=-1+2f*i/a,w=-1+2f*(i+1)/a;
                for(int j=0;j<b;j++){
                    float v=-1+2f*j/b,t=-1+2f*(j+1)/b;
                    var p=Point(u,v);var q=Point(w,v);var r=Point(w,t);var s=Point(u,t);
                    Roof(p,q,r,s,(i+j)%3==2?0x7295a7:0x87aab6,Wall,true);
                    if(near){
                        Rod(p,r,.144f,Alloy);
                        Rod(q,s,.144f,Alloy);
                        if(j%3==0)Rod(p,q,.091f,Seam);
                    }
                    if(j==0)Rod(p,q,.31f,Light,near?7:4);
                    if(j==b-1)Rod(r,s,.31f,Light,near?7:4);
                }
            }
            for(int side=-1;side<=1;side+=2){
                float x=cx+half*side;
                Loft(Rect(4,16,baseY-2.16f,x,mid),Rect(2.41f,8.26f,baseY+.77f,x,mid),Concrete,Stone);
            }
        }
        // Each boarding area retains the terminal survey ring and, on B,
        // the mapped eastern opening. The bridge layer owns the 244 paths.
        void Boarding(){
            Pier(A,4.4f,448.2f,-614,276,0);
            Pier(B,8.3f,992.3f,-591,505,1);
            Pier(C,11.9f,1477.4f,-334,622,2);
            // Three mapped bridge centre lines start just outside the sampled
            // north wall. Project a fixed gate vestibule to each joint.
            GateRoom(-386.60f,474.69f,1.55f);
            GateRoom(279.80f,1012.01f,1.03f);
            GateRoom(309.09f,1011.70f,.80f);
        }
        void GateRoom(float x,float z,float gap){
            float mid=z-gap*.5f;
            Box(5.55f,gap+.72f,4.86f,5.61f,Warm,Stone,x,mid);
            Box(5.24f,gap+.53f,5.61f,10.54f,Smoke,Window,x,mid);
            Box(5.8f,gap+.95f,10.54f,11.1f,Light,Metal,x,mid);
            if(near)for(int s=-1;s<=1;s+=2){
                var foot=V(x+2.54f*s,5.4f,z+.27f);
                Rod(foot,foot+Vector3.up*5.3f,.11f,Light);
                Rod(foot,V(foot.x,2.48f,z-gap),.16f,Alloy);
            }
        }
        void Pier(Plan p,float cx,float z,float left,float right,int index){
            float height=index==0?13.12f:index==1?13.62f:12.83f;
            for(int i=0;i<p.Count;i++){
                var a=p.At(i);var b=p.At(p.Next(i));
                var d=b-a;
                float len=d.magnitude;
                var outwards=Vector3.Cross(d.normalized,Vector3.up);
                if(!near){
                    Skin(a,b,-3,4.48f,Concrete,Stone);
                    Skin(a,b,4.48f,height,Blue,Wall);
                    continue;
                }
                Skin(a,b,-3,4.72f,Concrete,Stone);
                Skin(a,b,4.72f,5.72f,Warm,Paint);
                Skin(a,b,5.72f,10.33f,Smoke,Wall);
                Skin(a,b,10.33f,10.84f,Light,Metal);
                Skin(a,b,10.84f,height-.58f,Blue,Window);
                Skin(a,b,height-.58f,height,Alloy,Metal);
                if(len<3.7f)continue;
                var edge=outwards*1.08f;
                var top=Vector3.up*(height-.12f);
                Roof(a+top,b+top,b+top+edge,a+top+edge,Veil);
                Skin(a+edge,b+edge,height-.65f,height-.12f,Light,Paint);
                int count=Mathf.CeilToInt(len/12.48f);
                for(int j=0;j<count;j++){
                    var q=Vector3.Lerp(a,b,(j+.5f)/count);
                    Rod(q+outwards*.11f+Vector3.up*.06f,q+outwards*.11f+top,.208f,Light);
                    if(j%2==0)Rod(q+Vector3.up*9.75f,q+top+edge,.167f,Seam);
                }
            }
            Cover(p,height,Seam);
            // Subtly graded roof spines follow the long surveyed gate faces.
            float gradient=index==2?-.001f:-.0075f;
            float At(float x)=>z+gradient*(x-cx);
            for(int side=-1;side<=1;side+=2){
                float x1=side<0?left:cx+46,x2=side<0?cx-46:right;
                int bays=near?Mathf.CeilToInt((x2-x1)/35.5f):4;
                for(int k=0;k<bays;k++){
                    float a=Mathf.Lerp(x1,x2,(float)k/bays),b=Mathf.Lerp(x1,x2,(k+1f)/bays);
                    float rise=index==0?2.7f:2.33f;
                    int n=near?8:4;
                    Vector3 R(float x,float u)=>V(x,height+.61f+rise*(1-u*u),At(x)+u*11.8f);
                    for(int j=0;j<n;j++){
                        float u=-1+2f*j/n,v=-1+2f*(j+1)/n;
                        bool light=j==n/2 || j==n/2-1;
                        var p0=R(a,u);var p1=R(b,u);var p2=R(b,v);var p3=R(a,v);
                        Roof(p0,p1,p2,p3,light?Ice:Veil,light?Wall:Rib);
                        if(near)Rod(p0,p3,.108f,Light);
                        if(k==0)Quad(V(a,height,p0.z),V(a,height,p3.z),p3,p0,Smoke,Window);
                        if(k==bays-1)Quad(V(b,height,p2.z),V(b,height,p1.z),p1,p2,Smoke,Window);
                    }
                    for(int s=-1;s<=1;s+=2){
                        var u=R(a,s);var v=R(b,s);
                        var l=V(a,0,u.z);var r=V(b,0,v.z);
                        if(s>0)Skin(l,r,height,u.y,Blue,Window);else Skin(r,l,height,u.y,Blue,Window);
                    }
                    if(near && k%2==1){
                        float x=(a+b)*.5f,v=At(x)+(k%4==1?7:-7);
                        Loft(Rect(10.83f,4.35f,height+1,x,v),Rect(9.74f,3.95f,height+4.25f,x,v),Alloy,Screen);
                        for(int i=-1;i<=1;i++)Drum(10,1.07f,.99f,height+4.25f,height+4.55f,Charcoal,Metal,x+i*3.05f,v);
                    }
                }
            }
            // Four sloped glass lanterns meet above the central interchange.
            // The 84-foot centre atrium stays full height in both levels.
            int m=near?32:12;
            Vector3 Core(int i,float r,float y){
                float a=Mathf.PI*2*i/m;
                float x=Mathf.Cos(a),u=Mathf.Sin(a);
                float k=r/(Mathf.Abs(x)+Mathf.Abs(u)+.22f);
                return V(cx+x*k*1.08f,y,z+u*k);
            }
            for(int i=0;i<m;i++){
                var a=Core(i,53,height-.15f);var b=Core(i+1,53,height-.15f);
                var c=Core(i+1,52.8f,19.56f);var d=Core(i,52.8f,19.56f);
                Quad(b,a,d,c,Blue,Wall);
                var e=Core(i,22.6f,23.3f);var f=Core(i+1,22.6f,23.3f);
                Roof(d,c,f,e,Shell,Rib);
                var t=Core(i,6.1f,25.61f);var u=Core(i+1,6.1f,25.61f);
                Roof(e,f,u,t,Ice,Wall);
                mTri(t,u,V(cx,25.61f,z));
                if(near){
                    Rod(a,d,.19f,Light);
                    Rod(d,c,.24f,Light);
                    Rod(e,t,.142f,Alloy);
                    if(i%2==0)Rod(d,e,.17f,Seam);
                }
            }
            if(index==1){
                // B has its own north equipment pavilion and ramp control cab.
                float v=z+67;
                Loft(Rect(36,42,height,cx,v),Rect(34,39,19.1f,cx,v),Blue,Window);
                Loft(Rect(34.5f,39.5f,19.1f,cx,v),Rect(30.5f,35.4f,20.4f,cx,v),Light,Metal);
                Drum(near?14:7,4.15f,3.86f,20.4f,28.5f,Seam,Metal,cx,v);
                Drum(near?14:7,5.47f,6.98f,28.5f,32.2f,Charcoal,Wall,cx,v);
                Drum(near?14:7,7.04f,6.17f,32.2f,33.23f,Light,Paint,cx,v);
                if(near)Rod(V(cx,33.15f,v),V(cx,36.08f,v),.106f,Alloy,6);
            }
        }
        void mTri(Vector3 a,Vector3 b,Vector3 c)=>m.Tri(World(c),World(b),World(a),Light,Metal);
        // r4428836 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Terminal=new Plan(166,new int[]{
            -8990, -9810, -8790, -9180, -8820, -8850, -8980, -8390, -8630, -7680, -8840, -7310, -8620, -6830, -8840,
            -6400, -8620, -5930, -8820, -5510, -8610, -5020, -8800, -4560, -8610, -4150, -8810, -3640, -8620, -3160,
            -8790, -2740, -8590, -2240, -8790, -1780, -8630, -1250, -8940, -710, -8670, 90, -8930, 740, -8580, 1390,
            -8760, 1850, -8580, 2370, -8750, 2790, -8570, 3280, -8730, 3710, -8560, 4210, -8740, 4610, -8520, 5090,
            -8710, 5540, -8500, 6030, -8710, 6470, -8500, 6950, -8680, 7390, -8480, 7870, -8670, 8340, -7730, 8950,
            -7730, 9710, -6490, 9670, -6510, 9310, -4070, 9290, -4070, 10110, -5240, 10110, -5250, 11100, -3210,
            11080, -3070, 19890, -5850, 19900, -5830, 20300, -4520, 20690, 4740, 20670, 6620, 19960, 7130, 19600,
            7130, 18810, 6040, 18810, 6020, 19880, 3530, 19890, 3420, 11040, 5350, 11030, 5370, 10040, 4300, 10040,
            4310, 9270, 6770, 9270, 6770, 9600, 8070, 9600, 8050, 8900, 8450, 8500, 8930, 8200, 8720, 7750, 8930,
            7270, 8700, 6830, 8910, 6330, 8690, 5890, 8890, 5420, 8660, 4900, 8880, 4480, 8640, 4030, 8860, 3530,
            8650, 3080, 8840, 2640, 8590, 2160, 8810, 1740, 8620, 1250, 8980, 660, 8790, -70, 8990, -820, 8630, -1500,
            8800, -1920, 8590, -2400, 8820, -2870, 8590, -3310, 8810, -3820, 8590, -4210, 8760, -4700, 8580, -5100,
            8800, -5610, 8610, -6050, 8790, -6500, 8590, -6980, 8820, -7430, 8610, -7850, 8980, -8540, 8780, -9190,
            8990, -10000, 8630, -10540, 8820, -11070, 8620, -11550, 8820, -11960, 8600, -12460, 8830, -12910, 8600,
            -13350, 8850, -13820, 8610, -14220, 8840, -14740, 8630, -15190, 8850, -15680, 8640, -16100, 8830, -16570,
            8610, -17020, 8810, -17480, 7860, -18100, 7870, -18660, 6620, -18660, 6610, -18520, 3510, -18480, 3740,
            -18940, 4080, -19290, 3540, -19550, 3010, -19930, 2200, -20690, 1780, -20240, 1230, -19880, 600, -19630,
            -70, -19540, -730, -19650, -1320, -19920, -1830, -20250, -2330, -20680, -2690, -20160, -3130, -19790,
            -4200, -19200, -3850, -18910, -3490, -18390, -6640, -18350, -6660, -18500, -7900, -18500, -7890, -18020,
            -8330, -17590, -8870, -17210, -8620, -16810, -8820, -16370, -8640, -15880, -8820, -15470, -8620, -15000,
            -8800, -14570, -8630, -14110, -8800, -13660, -8630, -13160, -8820, -12790, -8640, -12290, -8840, -11900,
            -8630, -11360, -8820, -10940, -8690, -10600, -8690, -10360
        },new int[]{
            0, 1, 165, 1, 2, 4, 1, 4, 165, 2, 3, 4, 4, 5, 6, 4, 6, 99, 4, 99, 101, 4, 101, 165, 6, 7, 8, 6, 8, 99, 8,
            9, 10, 8, 10, 95, 8, 95, 97, 8, 97, 99, 10, 11, 12, 10, 12, 95, 12, 13, 14, 12, 14, 91, 12, 91, 93, 12,
            93, 95, 14, 15, 16, 14, 16, 91, 16, 17, 18, 16, 18, 87, 16, 87, 89, 16, 89, 91, 18, 19, 20, 18, 20, 87,
            20, 21, 22, 20, 22, 83, 20, 83, 87, 22, 23, 24, 22, 24, 42, 22, 42, 81, 22, 81, 83, 24, 25, 26, 24, 26,
            42, 26, 27, 28, 26, 28, 42, 28, 29, 30, 28, 30, 42, 30, 31, 32, 30, 32, 42, 32, 33, 34, 32, 34, 41, 32,
            41, 42, 34, 35, 36, 34, 36, 38, 34, 38, 41, 36, 37, 38, 38, 39, 41, 39, 40, 41, 42, 43, 46, 42, 46, 58,
            42, 58, 62, 42, 62, 81, 43, 44, 45, 43, 45, 46, 46, 47, 58, 47, 48, 50, 47, 50, 51, 47, 51, 57, 47, 57,
            58, 48, 49, 50, 51, 52, 56, 51, 56, 57, 52, 53, 55, 52, 55, 56, 53, 54, 55, 58, 59, 61, 58, 61, 62, 59,
            60, 61, 62, 63, 73, 62, 73, 75, 62, 75, 77, 62, 77, 79, 62, 79, 81, 63, 64, 65, 63, 65, 66, 63, 66, 69,
            63, 69, 71, 63, 71, 73, 66, 67, 69, 67, 68, 69, 69, 70, 71, 71, 72, 73, 73, 74, 75, 75, 76, 77, 77, 78,
            79, 79, 80, 81, 81, 82, 83, 83, 84, 85, 83, 85, 87, 85, 86, 87, 87, 88, 89, 89, 90, 91, 91, 92, 93, 93,
            94, 95, 95, 96, 97, 97, 98, 99, 99, 100, 101, 101, 102, 103, 101, 103, 105, 101, 105, 165, 103, 104, 105,
            105, 106, 107, 105, 107, 125, 105, 125, 143, 105, 143, 162, 105, 162, 165, 107, 108, 109, 107, 109, 125,
            109, 110, 111, 109, 111, 125, 111, 112, 113, 111, 113, 125, 113, 114, 115, 113, 115, 125, 115, 116, 117,
            115, 117, 124, 115, 124, 125, 117, 118, 119, 117, 119, 121, 117, 121, 124, 119, 120, 121, 121, 122, 124,
            122, 123, 124, 125, 126, 128, 125, 128, 129, 125, 129, 132, 125, 132, 133, 125, 133, 134, 125, 134, 143,
            126, 127, 128, 129, 130, 131, 129, 131, 132, 134, 135, 143, 135, 136, 143, 136, 137, 139, 136, 139, 140,
            136, 140, 143, 137, 138, 139, 140, 141, 142, 140, 142, 143, 143, 144, 154, 143, 154, 156, 143, 156, 158,
            143, 158, 160, 143, 160, 162, 144, 145, 146, 144, 146, 147, 144, 147, 150, 144, 150, 152, 144, 152, 154,
            147, 148, 150, 148, 149, 150, 150, 151, 152, 152, 153, 154, 154, 155, 156, 156, 157, 158, 158, 159, 160,
            160, 161, 162, 162, 163, 164, 162, 164, 165
        });
        // w81468339 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Transfer=new Plan(9,new int[]{
            -5816, 21945, -5796, 25675, -1466, 25655, -1466, 25255, 2254, 25225, 2254, 25655, 6564, 25605, 6514,
            22095, 1384, 21895
        },new int[]{
            0, 1, 3, 0, 3, 8, 1, 2, 3, 3, 4, 8, 4, 5, 6, 4, 6, 7, 4, 7, 8
        });
        // w81468355 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan Connector=new Plan(4,new int[]{
            -637, 20691, -627, 21911, 1383, 21891, 1373, 20671
        },new int[]{
            0, 1, 2, 0, 2, 3
        });
        // w81294915 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan A=new Plan(157,new int[]{
            -61597, 43425, -61587, 47515, -58487, 47495, -58487, 47825, -56227, 47815, -56237, 47325, -55157, 47315,
            -55157, 47505, -53977, 47505, -53967, 47855, -49557, 47815, -49567, 47465, -48727, 47455, -48727, 47675,
            -46817, 47665, -46817, 47135, -41177, 47075, -41177, 47535, -39367, 47515, -39387, 46255, -38757, 46255,
            -38747, 47315, -37827, 47305, -37817, 47715, -33307, 47675, -33307, 47375, -32297, 47365, -32297, 47085,
            -30947, 47075, -30947, 47525, -28557, 47505, -28557, 47105, -27587, 47105, -27587, 46965, -21327, 46925,
            -21327, 47235, -19567, 47225, -16787, 47215, -16787, 46905, -13717, 46895, -13707, 48745, -12367, 48735,
            -12067, 48735, -12087, 46825, -6907, 46805, -6897, 48945, -5527, 48945, -5527, 47675, -2967, 47665, -197,
            50555, 1273, 50535, 4153, 47645, 6073, 47645, 6073, 46495, 9473, 46485, 9473, 48585, 10713, 48575, 10703,
            46575, 16003, 46555, 16013, 48745, 17343, 48755, 17763, 48735, 17763, 46875, 22243, 46865, 22243, 46555,
            26423, 46535, 26413, 46925, 27473, 48095, 33503, 48095, 34843, 50295, 35513, 50265, 35513, 51055, 60223,
            51055, 60223, 47965, 52513, 48045, 52513, 48705, 52263, 48705, 52263, 48215, 50363, 48215, 50363, 49495,
            48863, 49495, 48863, 48595, 46023, 48595, 46023, 49525, 44163, 49535, 44163, 48635, 43313, 48645, 43323,
            49565, 39633, 49575, 39633, 48655, 35483, 48665, 35483, 49625, 35233, 49645, 33933, 47455, 27653, 47415,
            27103, 47035, 27103, 46545, 28513, 46535, 28513, 45545, 29193, 45545, 29193, 44925, 32563, 44905, 32563,
            45275, 33703, 45265, 33703, 44925, 37943, 44905, 37953, 45225, 38903, 45225, 38903, 44975, 39263, 44975,
            39273, 45235, 43063, 45225, 43063, 44915, 43423, 44915, 43423, 44025, 42563, 44025, 42563, 42765, 38753,
            42775, 38753, 43985, 38053, 43985, 38043, 44365, 33683, 44375, 33683, 44075, 32563, 44075, 32563, 44395,
            29133, 44395, 29133, 43925, 28263, 43925, 28263, 42785, 22273, 42805, 22273, 42335, 17593, 42325, 17303,
            42825, 5843, 42865, 5853, 42035, 4983, 42035, 4963, 41505, 3033, 39725, 3363, 39375, 1273, 37475, 1283,
            37115, 1463, 37115, 1463, 36675, -1407, 36695, -1397, 37135, -1127, 37145, -1127, 37495, -3177, 39675,
            -2867, 39975, -4527, 41685, -4527, 42215, -5377, 42205, -5347, 43175, -17057, 43205, -17067, 42775,
            -21237, 42785, -21237, 43285
        },new int[]{
            0, 1, 2, 0, 2, 5, 0, 5, 6, 0, 6, 8, 0, 8, 11, 0, 11, 15, 0, 15, 19, 0, 19, 156, 2, 3, 4, 2, 4, 5, 6, 7, 8,
            8, 9, 11, 9, 10, 11, 11, 12, 15, 12, 13, 14, 12, 14, 15, 15, 16, 19, 16, 17, 18, 16, 18, 19, 19, 20, 156,
            20, 21, 22, 20, 22, 25, 20, 25, 27, 20, 27, 156, 22, 23, 25, 23, 24, 25, 25, 26, 27, 27, 28, 156, 28, 29,
            31, 28, 31, 33, 28, 33, 156, 29, 30, 31, 31, 32, 33, 33, 34, 156, 34, 35, 36, 34, 36, 156, 36, 37, 38, 36,
            38, 153, 36, 153, 156, 38, 39, 153, 39, 40, 41, 39, 41, 43, 39, 43, 153, 41, 42, 43, 43, 44, 152, 43, 152,
            153, 44, 45, 47, 44, 47, 152, 45, 46, 47, 47, 48, 152, 48, 49, 50, 48, 50, 51, 48, 51, 135, 48, 135, 137,
            48, 137, 148, 48, 148, 150, 48, 150, 152, 51, 52, 53, 51, 53, 133, 51, 133, 135, 53, 54, 133, 54, 55, 57,
            54, 57, 133, 55, 56, 57, 57, 58, 132, 57, 132, 133, 58, 59, 60, 58, 60, 62, 58, 62, 132, 60, 61, 62, 62,
            63, 64, 62, 64, 129, 62, 129, 132, 64, 65, 129, 65, 66, 96, 65, 96, 127, 65, 127, 129, 66, 67, 95, 66, 95,
            96, 67, 68, 94, 67, 94, 95, 68, 69, 92, 68, 92, 93, 68, 93, 94, 69, 70, 92, 70, 71, 88, 70, 88, 91, 70,
            91, 92, 71, 72, 83, 71, 83, 84, 71, 84, 87, 71, 87, 88, 72, 73, 75, 72, 75, 79, 72, 79, 80, 72, 80, 83,
            73, 74, 75, 75, 76, 79, 76, 77, 78, 76, 78, 79, 80, 81, 82, 80, 82, 83, 84, 85, 86, 84, 86, 87, 88, 89,
            90, 88, 90, 91, 96, 97, 98, 96, 98, 127, 98, 99, 100, 98, 100, 125, 98, 125, 127, 100, 101, 124, 100, 124,
            125, 101, 102, 104, 101, 104, 121, 101, 121, 124, 102, 103, 104, 104, 105, 121, 105, 106, 108, 105, 108,
            120, 105, 120, 121, 106, 107, 108, 108, 109, 118, 108, 118, 120, 109, 110, 115, 109, 115, 118, 110, 111,
            115, 111, 112, 115, 112, 113, 114, 112, 114, 115, 115, 116, 118, 116, 117, 118, 118, 119, 120, 121, 122,
            123, 121, 123, 124, 125, 126, 127, 127, 128, 129, 129, 130, 131, 129, 131, 132, 133, 134, 135, 135, 136,
            137, 137, 138, 139, 137, 139, 148, 139, 140, 145, 139, 145, 146, 139, 146, 148, 140, 141, 142, 140, 142,
            145, 142, 143, 145, 143, 144, 145, 146, 147, 148, 148, 149, 150, 150, 151, 152, 153, 154, 156, 154, 155,
            156
        });
        // r15409558 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan B=new Plan(110,new int[]{
            -59256, 101832, -37336, 101642, -37326, 101982, -35106, 101972, -32976, 101942, -32976, 101602, -21016,
            101492, -21006, 101742, -16666, 101702, -16676, 101452, -4506, 101332, -4496, 102282, -2636, 102282,
            -1986, 102942, -2026, 108982, 3734, 109022, 3784, 102982, 4514, 102272, 6374, 102262, 6374, 101152, 18034,
            101122, 18024, 101602, 22544, 101592, 22544, 101112, 34304, 101082, 34304, 101422, 38794, 101412, 38794,
            101062, 44664, 101042, 44654, 102702, 44184, 102712, 44194, 103022, 44494, 103022, 44494, 103272, 43134,
            103312, 43144, 103782, 50574, 103692, 50584, 103232, 49134, 103252, 49134, 102692, 48474, 102702, 48494,
            102432, 48034, 102442, 48034, 101012, 50734, 101002, 50764, 99702, 51224, 99702, 52294, 104332, 72404,
            104192, 72394, 101812, 54004, 101842, 53064, 97342, 51224, 97302, 51184, 94062, 52524, 92802, 53634,
            92752, 54304, 90452, 69194, 90282, 69274, 89682, 69424, 89682, 69424, 88652, 69854, 88652, 69854, 88482,
            68794, 88482, 68794, 88652, 53134, 88712, 52394, 89642, 52384, 92012, 50434, 94002, 50454, 96952, 38784,
            96982, 38784, 96582, 34514, 96592, 34294, 96592, 34294, 97002, 22524, 97032, 22524, 96732, 18014, 96752,
            18014, 97042, 6364, 97082, 6364, 96582, 4424, 96582, 3224, 95322, 3214, 94452, 2274, 94472, 1814, 93942,
            1834, 92732, -156, 92712, -166, 93922, -806, 94512, -1506, 94522, -1496, 95252, -2896, 96602, -4516,
            96602, -4516, 97452, -16706, 97512, -16706, 97182, -19076, 97182, -21056, 97222, -21046, 97552, -33006,
            97662, -33016, 97122, -34946, 97122, -37346, 97152, -37316, 97722, -59166, 97902, -59146, 98992, -58856,
            99182, -58876, 100682, -59216, 100852, 45074, 102712, 45084, 101032, 47614, 100992, 47624, 103202, 47274,
            103202, 47254, 102202, 46254, 102222, 46274, 103262, 45914, 103272, 45914, 102682
        },new int[]{
            0, 1, 108, 0, 108, 109, 1, 2, 3, 1, 3, 104, 1, 104, 107, 1, 107, 108, 3, 4, 5, 3, 5, 100, 3, 100, 102, 3,
            102, 104, 5, 6, 100, 6, 7, 9, 6, 9, 97, 6, 97, 99, 6, 99, 100, 7, 8, 9, 9, 10, 95, 9, 95, 97, 10, 11, 12,
            10, 12, 92, 10, 92, 94, 10, 94, 95, 12, 13, 81, 12, 81, 92, 13, 14, 15, 13, 15, 16, 13, 16, 81, 16, 17,
            81, 17, 18, 19, 17, 19, 81, 19, 20, 78, 19, 78, 79, 19, 79, 81, 20, 21, 22, 20, 22, 23, 20, 23, 75, 20,
            75, 78, 23, 24, 74, 23, 74, 75, 24, 25, 26, 24, 26, 27, 24, 27, 74, 27, 28, 70, 27, 70, 74, 28, 29, 110,
            28, 69, 70, 28, 110, 111, 28, 111, 69, 29, 30, 32, 29, 32, 110, 30, 31, 32, 32, 33, 110, 33, 34, 35, 33,
            35, 118, 33, 118, 110, 35, 36, 117, 35, 117, 118, 36, 37, 38, 36, 38, 113, 36, 113, 114, 36, 114, 117, 38,
            39, 40, 38, 40, 113, 40, 41, 42, 40, 42, 113, 42, 43, 112, 42, 112, 113, 43, 44, 45, 43, 45, 69, 43, 69,
            112, 45, 46, 52, 45, 52, 69, 46, 47, 50, 46, 50, 51, 46, 51, 52, 47, 48, 50, 48, 49, 50, 52, 53, 69, 53,
            54, 67, 53, 67, 68, 53, 68, 69, 54, 55, 67, 55, 56, 67, 56, 57, 64, 56, 64, 65, 56, 65, 66, 56, 66, 67,
            57, 58, 64, 58, 59, 60, 58, 60, 64, 60, 61, 62, 60, 62, 63, 60, 63, 64, 69, 111, 112, 70, 71, 72, 70, 72,
            74, 72, 73, 74, 75, 76, 77, 75, 77, 78, 79, 80, 81, 81, 82, 91, 81, 91, 92, 82, 83, 84, 82, 84, 91, 84,
            85, 88, 84, 88, 89, 84, 89, 91, 85, 86, 87, 85, 87, 88, 89, 90, 91, 92, 93, 94, 95, 96, 97, 97, 98, 99,
            100, 101, 102, 102, 103, 104, 104, 105, 107, 105, 106, 107, 110, 118, 119, 114, 115, 116, 114, 116, 117
        });
        // w81294907 in local centimetres. Outer ring followed by any courtyard.
        static readonly Plan C=new Plan(85,new int[]{
            -33675, 146519, -33655, 149549, -21885, 149469, -21885, 149809, -20575, 149799, -20575, 150289, -16075,
            150249, -16085, 149799, -4395, 149699, -4385, 150819, -3535, 150809, -3535, 150629, -2355, 150619, 475,
            153439, 2045, 153419, 4755, 150369, 5845, 150369, 5845, 150519, 6815, 150509, 6815, 149559, 18505, 149499,
            18505, 149929, 19495, 149929, 19485, 149759, 23095, 149739, 23085, 149409, 23995, 149409, 24005, 149629,
            33685, 149569, 33685, 149789, 38735, 149749, 38735, 149579, 50265, 149499, 50265, 149709, 55365, 149669,
            55365, 149419, 62375, 149379, 62465, 149249, 62455, 148209, 63205, 148209, 63175, 145849, 62335, 145859,
            62335, 145129, 55625, 145199, 55615, 144929, 50075, 144989, 50075, 145179, 38865, 145289, 38865, 145139,
            33405, 145189, 33415, 145399, 23905, 145479, 23905, 145649, 22955, 145659, 22955, 145189, 21975, 145189,
            21975, 145399, 19425, 145419, 19425, 145219, 18415, 145219, 18425, 145699, 6805, 145759, 6805, 144639,
            5725, 144649, 5725, 144819, 4695, 144819, 3545, 143619, 3525, 142749, 2645, 142769, 1975, 142059, 125,
            142089, -355, 142759, -1155, 142749, -1165, 143659, -2415, 144999, -3495, 144999, -3505, 144729, -4385,
            144729, -4385, 145829, -15905, 145859, -15905, 145489, -20665, 145509, -20655, 146139, -21885, 146139,
            -21885, 146439
        },new int[]{
            0, 1, 2, 0, 2, 84, 2, 3, 4, 2, 4, 82, 2, 82, 84, 4, 5, 7, 4, 7, 82, 5, 6, 7, 7, 8, 79, 7, 79, 82, 8, 9,
            11, 8, 11, 12, 8, 12, 74, 8, 74, 78, 8, 78, 79, 9, 10, 11, 12, 13, 15, 12, 15, 74, 13, 14, 15, 15, 16, 19,
            15, 19, 61, 15, 61, 65, 15, 65, 74, 16, 17, 18, 16, 18, 19, 19, 20, 60, 19, 60, 61, 20, 21, 23, 20, 23,
            57, 20, 57, 60, 21, 22, 23, 23, 24, 25, 23, 25, 56, 23, 56, 57, 25, 26, 52, 25, 52, 53, 25, 53, 56, 26,
            27, 28, 26, 28, 50, 26, 50, 52, 28, 29, 30, 28, 30, 31, 28, 31, 47, 28, 47, 50, 31, 32, 47, 32, 33, 34,
            32, 34, 35, 32, 35, 46, 32, 46, 47, 35, 36, 38, 35, 38, 43, 35, 43, 46, 36, 37, 38, 38, 39, 40, 38, 40,
            41, 38, 41, 43, 41, 42, 43, 43, 44, 46, 44, 45, 46, 47, 48, 50, 48, 49, 50, 50, 51, 52, 53, 54, 56, 54,
            55, 56, 57, 58, 59, 57, 59, 60, 61, 62, 64, 61, 64, 65, 62, 63, 64, 65, 66, 73, 65, 73, 74, 66, 67, 68,
            66, 68, 73, 68, 69, 71, 68, 71, 73, 69, 70, 71, 71, 72, 73, 74, 75, 78, 75, 76, 77, 75, 77, 78, 79, 80,
            81, 79, 81, 82, 82, 83, 84
        });
    }
}
