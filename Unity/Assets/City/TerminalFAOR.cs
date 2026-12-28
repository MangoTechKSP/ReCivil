using UnityEngine;

namespace ReCivil
{
    // O.R. Tambo, in metres above the apron, with the north pier on the survey X axis.
    // See docs/tambo.md for imagery and OpenStreetMap data credits.
    public sealed class TerminalFAOR : Form
    {
        public const double Lat=-26.1330854, Lon=28.2327476;
        const float Axis=-.10756445f;
        const int Pearl=0xdedfd9, Aluminium=0xbfc6c8, Seam=0x849096, Charcoal=0x3f4b52;
        const int Pane=0x476572, Blue=0x698c99, Smoke=0x344e5b, Concrete=0xaaa69c;
        const int Snow=0xebebe4, Zinc=0x77838b, Buff=0xb8ad99, Brass=0xd3ae63;
        readonly bool high;
        TerminalFAOR(Batch target,Vector3 p,float yaw,bool detail):base(target,p,yaw+Axis){high=detail;}

        public static void Build(Batch target,Vector3 origin,float radians,bool detail)
        {
            var h=new TerminalFAOR(target,origin,radians,detail);
            h.Central();
            h.Domestic();
            h.International();
            h.Station();
            h.Parkades();
            if(detail)h.FacadeDetail();
            h.Drive(Departure);
            h.Boarding();
        }

        // The projecting central vault has a high glazed end and a closed, swept
        // crown. The outer edges turn back towards the concourse as they descend.
        static Vector3 Vault(float t,float v)
        {
            float k=2*t-1, f=1-k*k;
            return V(-129.5f+120*t,25.1f+12.85f*f-1.38f*v*v,-44+v*(23.5f+8.4f*f));
        }
        void Central()
        {
            Floors(-65,-37,105,88,-4,17.5f,4,Pane,Aluminium);
            Floors(-70,47,123,77,-4,21.4f,4,Smoke,Buff);
            // Glazed layers enclose the oval gathering space. The clerestory follows
            // the spring line and the aluminium surround continues into the soffit.
            int n=high?48:14;
            for(int j=0;j<n;j++){
                float t=(float)j/n,u=(float)(j+1)/n;
                Vector3 a=Vault(t,-1),b=Vault(t,1),c=Vault(u,1),d=Vault(u,-1);
                Vector3 h=Y(.92f);
                Quad(a,b,c,d,0x64717b,40);
                Quad(d-h,c-h,b-h,a-h,Seam,41);
                Quad(d-h,a-h,a,d,Pearl,41);
                Quad(b-h,c-h,c,b,Pearl,41);
                foreach(int k in Both){
                    Vector3 p=k<0?d:b,q=k<0?a:c;
                    Quad(p-Y(p.y-16.8f),q-Y(q.y-16.8f),q-h,p-h,Blue,18);
                    if(!high)continue;
                    Beam(p-Y(p.y-16.85f),p-h,.146f,Aluminium,41,5);
                    for(int i=0;i<3;i++){
                        Vector3 v=V(0,0,k*(-1.3f-1.38f*i));
                        Beam(p+v+Y(.25f),q+v+Y(.25f),.16f,Pearl,41,5);
                    }
                    for(int i=0;i<3;i++){
                        float y=20.3f+4.4f*i;
                        if(y+1.55f>Mathf.Min(q.y,p.y))continue;
                        Beam(V(p.x,y,p.z),V(q.x,y,q.z),.16f,Aluminium,41,5);
                    }
                    if(j%3==0)Beam(p-Y(1),p+Y(.56f)+V(0,0,-4.7f*k),.17f,Aluminium,42,4);
                }
            }
            foreach(int k in Both){
                float x=k<0?-129.5f:-9.5f;
                Course(new float[]{x,-67.5f,x,-20.5f},.56f,16.9f,23.08f,Pane,18);
                for(int j=0;j<5;j++){
                    float z=-64+j*10;
                    float foot=k<0?x+4.75f:x;
                    Box(1.35f,1.15f,-3,19.3f,Buff,43,foot,z);
                    foreach(int d in Both)
                        Beam(V(foot,18.2f,z),V(x,23.5f,z+4.1f*d),.58f,Concrete,43,5);
                }
            }
            // The entrance prow curves towards the elevated road.
            int m=high?18:6;
            for(int j=0;j<m;j++){
                float t=(float)j/m,u=(float)(j+1)/m;
                float z=-71+57*t,q=-71+57*u;
                float x=-126.5f-9.3f*Mathf.Sin(t*Mathf.PI),w=-126.5f-9.3f*Mathf.Sin(u*Mathf.PI);
                Vector3 a=V(x,23.4f+4.9f*t,z),b=V(w,23.4f+4.9f*u,q);
                Vector3 c=V(-108,27.4f+4.9f*u,q),d=V(-108,27.4f+4.9f*t,z);
                Quad(a,b,c,d,Aluminium,40);
                Quad(d-Y(1),c-Y(1),b-Y(1),a-Y(1),Pearl,41);
                Quad(a-Y(1),b-Y(1),b,a,Seam,41);
                if(high)Beam(a,d,.11f,Seam,41,4);
            }
            // Deep vertical fins mark the junction with the older international halls.
            Box(30,75,20.8f,24.4f,0xb8b6ad,40,-116,46);
            Box(28,76,22.5f,27.6f,0xb4bcbd,40,-76,46);
            Box(26,76,21.5f,25.9f,0x929da2,40,-36,46);
            if(high){
                for(int j=0;j<10;j++){
                    float z=13+7.2f*j;
                    Box(1.8f,.61f,9,24.36f,Seam,41,-131.3f,z);
                    Beam(V(-22,25.9f,z),V(-21,23.2f,z),.22f,Aluminium,41,4);
                }
                for(int j=0;j<6;j++)Box(5,8,21.95f,24.1f,Seam,40,-95,16+j*12);
            }
            // Raised set-back gallery on Y columns above the passengers' kerb.
            float[] entrance={-125,-98,-124,-25,-137,10,-137,87};
            Course(entrance,12,14.7f,15.6f,Concrete,43,true,true);
            Course(entrance,11.3f,15.6f,19.7f,Pane,18,false);
            Course(entrance,13.7f,19.7f,20.5f,Aluminium,41,true,true);
            foreach(int k in Both)for(int j=0;j<5;j++){
                float x=k>0?-138:-123,z=k>0?14+j*16:-89+j*14;
                Box(1.13f,1.37f,-3,10.6f,Concrete,43,x,z);
                foreach(int d in Both)
                    Beam(V(x,10,z),V(x-.9f,15,z+d*4.7f),.47f,Concrete,43,5);
            }
        }

        void FacadeDetail()
        {
            // Recessed vertical hotel stacks visible from both approaches. The
            // glass lift projects through its flanking masonry shoulders.
            foreach(int k in Both){
                float x=k<0?-227.68f:-178.78f;
                for(int i=0;i<5;i++){
                    float z=-56.75f+4.45f*i;
                    Box(.32f,3.54f,10.71f,35.7f,0x5e686c,34,x,z);
                    for(int j=0;j<8;j++){
                        float y=11.2f+j*3.13f;
                        Box(.33f,2.83f,y,y+2.18f,Pane,18,x+.16f*k,z);
                        Box(.63f,3.04f,y-.24f,y+.07f,Pearl,41,x+.23f*k,z);
                    }
                }
                foreach(float offset in new[]{-221.7f,-217.14f,-186f,-181.9f}){
                    float z=-48+12.64f*k;
                    Box(3.36f,.3f,10.79f,35.7f,0xa79e8d,34,offset,z);
                    for(int j=0;j<8;j++){
                        float y=11.27f+j*3.12f;
                        Box(2.89f,.29f,y,y+2.19f,Smoke,18,offset,z+k*.18f);
                    }
                }
            }
            for(int i=0;i<13;i++){
                float t=i*Mathf.PI/12;
                float x=-205+4.65f*Mathf.Cos(t),z=-34+4.65f*Mathf.Sin(t);
                Beam(V(x,9.85f,z),V(x,35.74f,z),.127f,Aluminium,41,4);
            }
            // Canted glazing beneath the entrance roof and a braced hem on the
            // secondary canopy. The public space below this edge is kept clear.
            for(int i=0;i<14;i++){
                float z=-66+3.42f*i;
                Beam(V(-127,15.7f,z),V(-129.65f,23.1f,z),.27f,Seam,41,5);
                if(i%2==0)Beam(V(-126.6f,16.8f,z),V(-132,22.6f,z+4.9f),.24f,Pearl,42,5);
            }
            for(int j=0;j<3;j++){
                float y=16.5f+2.46f*j;
                Box(.66f,47,y,y+.38f,Aluminium,41,-127.5f-j*.74f,-44);
            }
            // Drained parapets, inset louvers and angled pipe supports along both
            // sides of the long check-in buildings.
            for(int j=0;j<14;j++){
                float z=-292+15.15f*j;
                Box(3.35f,7,17.03f,18.5f,Aluminium,40,-84.2f,z);
                for(int i=0;i<5;i++)Box(2.89f,.87f,18.5f,18.71f,Seam,41,-84.2f,z-2.52f+1.26f*i);
            }
            for(int j=0;j<17;j++){
                float z=107+10.96f*j;
                if(z>181&&z<222)continue;
                float x=z<181?-139.88f:-120.9f;
                foreach(int k in Both)
                    Beam(V(x,15,z),V(x-.58f,20.2f,z+k*4.8f),.148f,Pearl,41,5);
            }
            // Full-width wall bays below the apron-facing ribbons, including the
            // steel kick plates and stepped loading thresholds.
            for(int j=0;j<20;j++){
                float x=4.8f+15.91f*j;
                foreach(int k in Both){
                    float z=406.8f+k*17.1f;
                    Box(7.8f,.41f,.11f,4.59f,0x767e7e,40,x,z);
                    Box(7.24f,.53f,.16f,4.12f,0x4b595e,40,x,z+.08f*k);
                    Box(8.65f,1.18f,4.37f,4.7f,Aluminium,41,x,z+.28f*k);
                    Box(1.66f,.66f,1.49f,2.46f,0xa9b5b4,41,x,z+.13f*k);
                }
                Box(.21f,31.9f,16.93f,17.65f,Aluminium,41,x,406.8f);
            }
            // Triangular tip: end-wall framing, underside and a low splayed plinth.
            foreach(int d in Both){
                Vector3 a=V(326,0,406.8f+d*19.45f),b=V(353,0,407);
                for(int j=1;j<=6;j++){
                    Vector3 p=Vector3.Lerp(a,b,j/6f);
                    Beam(p+Y(5),p+Y(17.16f),.31f,Seam,41,5);
                }
                Girder(a+Y(12),b+Y(12),.77f,1.16f,Aluminium,41);
                Girder(a+Y(5.7f),b+Y(5.7f),.86f,.84f,Concrete,43);
                Girder(a+Y(17.41f),b+Y(17.41f),.89f,.48f,Pearl,41);
            }
            for(int j=0;j<8;j++){
                float x=-346+40.3f*j;
                foreach(int k in Both){
                    float v=x+12*k;
                    Box(.82f,2.2f,-3,13.83f,Concrete,43,v,-387.17f);
                    Beam(V(v,6.84f,-388),V(v+3*k,10.3f,-388.4f),.18f,Seam,41,4);
                }
            }
            // A full glazing return on the western face of the station link.
            foreach(int d in Both)
                for(int i=0;i<13;i++){
                    float x=-279+i*9.38f,z=97.6f-(x+285)*.12581f+d*8.63f;
                    Beam(V(x,16,z),V(x+4,18.68f,z),.16f,Aluminium,41,5);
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

        // Projecting ledges let upper floors cast a shadow on the curtain wall.
        void Floors(float x,float z,float w,float d,float bottom,float top,int levels,int glass,int metal)
        {
            Box(w,d,bottom,top,glass,16,x,z);
            int stride=high?1:Mathf.Max(2,levels-1);
            for(int i=1;i<levels;i+=stride){
                float y=Mathf.Lerp(bottom,top,(float)i/levels);
                Box(w+1.38f,d+1.3f,y-1.55f,y+.26f,metal,41,x,z);
            }
            Box(w+2,d+1.8f,top-.55f,top+.55f,metal,40,x,z);
            if(!high)return;
            int n=Mathf.CeilToInt(d/8);
            for(int i=0;i<n;i++){
                float u=z+d*((i+.5f)/n-.5f);
                foreach(int k in Both)Box(.62f,.42f,bottom,top,Aluminium,41,x+k*w*.5f,u);
            }
        }

        // Built-up rectangular box girder between arbitrary 3D points, including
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

        void Domestic()
        {
            // South terminal. Two banks of monitors step from the covered kerb
            // toward the lower, articulated loading gallery.
            Floors(-68,-193,108,233,-3,16.5f,3,Smoke,Aluminium);
            Floors(-100,-146,41,131,16,21.7f,2,Pane,Seam);
            Floors(-64,-190,29,226,16.6f,21.3f,2,Smoke,Zinc);
            Floors(-33,-190,27,228,16.6f,20.4f,2,Pane,Seam);
            for(int j=0;j<11;j++){
                float z=-294+19.7f*j;
                Monitor(-64,z,29,19.44f,21.7f,4.2f);
                Monitor(-33,z,27.5f,19.44f,20.92f,3.15f);
                if(j<4)Monitor(-100,z,41,19.44f,16.9f,3.6f);
            }
            for(int j=0;j<3;j++)Monitor(-100,-182+j*44,41.5f,43.7f,22.1f,2.2f);
            // The sloped glass ribbon is carried well forward of the check-in wall.
            Girder(V(-125,17.2f,-149),V(-116.8f,22.5f,-149),141,.66f,Blue,18);
            if(high)for(int j=0;j<=20;j++){
                float z=-219+j*7;
                Beam(V(-125,17.5f,z),V(-116.4f,23,z),.18f,Aluminium,42,5);
                Beam(V(-125,17.2f,z),V(-120,13.3f,z),.22f,Seam,41,5);
            }
            // A bent connection spans the inside of the southern turning loop.
            float[] elbow={-115,-297,-115,-309,-150,-350,-168,-369};
            Course(elbow,24,5.27f,7.8f,Concrete,43,true,true);
            Course(elbow,24.8f,7.8f,14.4f,Pane,16,false);
            Course(elbow,27.7f,14.4f,15.7f,Seam,40,true,true);
            Floors(-75,-337,107,54,-3,13.6f,3,Pane,Aluminium);
            Floors(-183,-375,331,26,-3,14,3,Smoke,Aluminium);
            Floors(-279,-374,135,23,13.7f,18.1f,1,Pane,Pearl);
            // Long clerestory on the domestic pier, with inset rooftop plant boxes.
            Girder(V(-106,15.5f,-387),V(-106,20.2f,-374),181,.91f,Zinc,40);
            Girder(V(-106,20.2f,-374),V(-106,17,-362),181,.91f,Aluminium,40);
            Box(180,4.5f,14.08f,19.4f,Pane,18,-106,-370);
            if(high)for(int j=0;j<12;j++){
                float x=-333+j*27.6f;
                float baseY=x< -210?18.7f:20.1f;
                Box(7,4.8f,baseY-.82f,baseY+.89f,Seam,40,x,-375);
                Box(6.3f,4.2f,baseY+.89f,baseY+1.02f,Charcoal,40,x,-375);
                foreach(int k in Both)Drum(10,.95f,.96f,baseY+1.02f,baseY+1.28f,Aluminium,41,x+1.6f*k,-375);
            }
            // Continuous east gallery, including the two mapped through-corridors.
            float[] spine={-14,-420,-14,-342,-12,-275,-12,-205,-13,-137,-13,-69,-13,6};
            Course(spine,15,-3,5.4f,Concrete,43,false);
            Course(spine,16,5.4f,12.8f,Pane,16,false);
            Course(spine,17.5f,12.8f,13.65f,Aluminium,40,true,true);
            if(high)for(int i=0;i<30;i++){
                float z=-415+i*14;
                Box(2.1f,.64f,-3,13.4f,Concrete,43,z< -300?-6.5f:-5,z);
                Beam(V(-6.3f,8.4f,z),V(-3.9f,13.5f,z),.19f,Seam,41,5);
            }
        }

        void Monitor(float x,float z,float w,float depth,float baseY,float rise)
        {
            float a=z-depth*.5f,b=z+depth*.5f,m=z+.12f*depth;
            Vector3 p=V(x,baseY+.23f,a),q=V(x,baseY+rise,m),r=V(x,baseY+.23f,b);
            Girder(p,q,w,.56f,Zinc,40);
            Girder(q,r,w,.48f,Blue,18);
            foreach(int d in Both){
                Vector3 f=V(w*.5f*d,0,0);
                if(d<0)mTri(p+f,r+f,q+f,Aluminium,41);
                else mTri(r+f,p+f,q+f,Aluminium,41);
            }
            if(!high)return;
            for(int i=0;i<=5;i++){
                Vector3 v=V(w*(i*.2f-.5f),.13f,0);
                Beam(q+v,r+v,.095f,Seam,41,4);
            }
            Box(w+.52f,.59f,q.y-.16f,q.y+.16f,Pearl,41,x,m);
        }
        void mTri(Vector3 a,Vector3 b,Vector3 c,int tone,int type)
        {
            m.Tri(World(a),World(b),World(c),tone,type);
        }
        void International()
        {
            Floors(-66,137,126,98,-3,18.4f,4,Pane,Aluminium);
            Floors(-60,242,104,119,-3,16.9f,3,Smoke,Aluminium);
            Floors(-75,144,88,103,18.45f,21.8f,2,Pane,Aluminium);
            // Western façade steps away from the lanes to join the older terminal.
            float[] west={-135,92,-135,176,-117,218,-116,295};
            Course(west,10.2f,13.95f,15.1f,Seam,43,true,true);
            Course(west,9.8f,15.1f,19.9f,Smoke,18,false);
            Course(west,12.3f,19.9f,20.93f,Pearl,40,true,true);
            for(int i=0;i<5;i++){
                float z=101+19.1f*i;
                Monitor(-80,z,92,19,22.32f,2.89f);
                if(!high)continue;
                Box(3.2f,1.2f,-3,11,Concrete,43,-136,z);
                foreach(int k in Both)Beam(V(-136,10,z),V(-136,14.54f,z+5*k),.56f,Concrete,43,5);
            }
            for(int i=0;i<5;i++){
                float z=208+20*i;
                Box(84,13.4f,17.2f,18.8f,Seam,40,-58,z);
                Box(80,10,18.8f,19.1f,Aluminium,41,-58,z);
                if(high)for(int j=0;j<7;j++)Box(3.2f,7,19.1f,20.1f,0x56636a,40,-92+11*j,z);
            }
            foreach(float z in new[]{59.5f,131.6f,203.4f})ApronFan(z);
            Floors(-31.5f,327,45,83,-3,15.2f,3,Pane,Seam);
            Floors(-41,371,77,36,-3,16.1f,3,Smoke,Aluminium);
            Course(new float[]{-25,321,-25,350,23,401},27,6,14.8f,Pane,16,true,true);
            Course(new float[]{-25,321,-25,350,23,401},29,14.8f,16.2f,Zinc,40);
            NorthPier();
        }

        void ApronFan(float z)
        {
            // Chamfered fan-shaped holdrooms follow the three airside projections.
            Vector3[] lower={V(-7,0,z+27),V(4,0,z+27),V(37,0,z+6),V(41,0,z+2),
                V(41,0,z-3),V(36,0,z-7),V(3,0,z-27),V(-7,0,z-27)};
            Vector3[] ring=new Vector3[8],next=new Vector3[8];
            Vector3 mid=V(4,0,z);
            float y=-3;
            foreach(float top in new[]{5.7f,6.49f,11.92f,13.08f,16.55f,17.2f}){
                bool metal=top==6.49f||top==13.08f||top>17;
                float w=metal?1.035f:top<6?.96f:1;
                for(int i=0;i<lower.Length;i++){
                    ring[i]=mid+(lower[i]-mid)*w+Y(y);next[i]=ring[i]+Y(top-y);
                }
                Loft(ring,next,metal?Aluminium:top<6?Concrete:Pane,metal?41:top<6?43:16,metal);
                y=top;
            }
            if(!high)return;
            for(int j=0;j<6;j++){
                Vector3 a=lower[j],b=lower[j+1];
                int n=Mathf.Max(1,Mathf.RoundToInt((a-b).magnitude/4.4f));
                for(int i=0;i<n;i++){
                    Vector3 p=Vector3.Lerp(a,b,(float)i/n);
                    Beam(p+Y(5.5f),p+Y(17),.17f,Pearl,41,4);
                }
            }
            foreach(int k in Both){
                Girder(V(4,17.58f,z+k*12),V(27,17.58f,z+k*2),1.8f,.35f,Blue,18);
                Box(17,3.2f,17.2f,18.6f,Seam,40,6,z+k*4);
            }
        }

        void NorthPier()
        {
            // The long international pier broadens from the tapered nose into two
            // glazed aisles and a narrow raised daylight ridge on the centreline.
            float[] p={-5,406.8f,326,406.8f};
            Course(p,34,-3,5.5f,Concrete,43,false);
            Course(p,36,5.5f,11.8f,Smoke,16,false);
            Course(p,37,11.8f,12.72f,Aluminium,41,true,true);
            Course(p,35.8f,12.72f,16.32f,Pane,18,false);
            Course(p,39,16.32f,17.07f,Seam,41,true,true);
            Vector3 tip=V(353,17.09f,407);
            foreach(int k in Both){
                Vector3 edge=V(326,17.09f,406.8f+19.45f*k);
                if(k<0){
                    mTri(tip,edge,V(326,17.09f,406.8f),Seam,40);
                    Quad(tip-Y(12),edge-Y(12),edge,tip,Pane,16);
                }else{
                    mTri(edge,tip,V(326,17.09f,406.8f),Seam,40);
                    Quad(edge-Y(12),tip-Y(12),tip,edge,Pane,16);
                }
                Girder(V(159,18.8f,406.8f+k*17.8f),V(159,21.85f,406.8f+k*3),321,1,Aluminium,40);
                if(high){
                    for(int i=0;i<24;i++){
                        float x=4.4f+13.46f*i;
                        Beam(V(x,5.7f,406.8f+k*18),V(x,16.48f,406.8f+k*18),.24f,Seam,41,5);
                        Beam(V(x,15.72f,406.8f+k*18),V(x,18.47f,406.8f+k*20.8f),.22f,Seam,41,5);
                        Beam(V(x,15.82f,406.8f+k*18),V(x,20.3f,406.8f+k*5),.2f,Aluminium,41,4);
                    }
                }
            }
            Course(new float[]{-2,406.8f,320,406.8f},6.09f,17.07f,21.31f,Pane,18,false);
            Box(324,7.4f,21.31f,22.17f,Pearl,41,159,406.8f);
            if(high)for(int i=0;i<22;i++){
                float x=4.75f+14.62f*i;
                Box(5.4f,3.45f,22.17f,22.32f,Zinc,40,x,406.8f);
                Box(4.6f,2.6f,22.32f,22.63f,Pane,18,x,406.8f);
            }
        }

        // Viaduct 15, through the curved transition to the two terminal platforms.
        static readonly float[] Train={-657,213,-642,196,-619,176,-599,161,-585,154,-559,142,-532,132,-510,127,-479,122,-285,97.6f,-161,82};
        static readonly float[] Departure={-283,-344,-199,-343,-188,-341,-160,-327,-145,-310,-136,-293,-133,-280,-131,-118,-132,-17,-132,-14,-144,8,-150,21,-152,45,-151,92,-151,162,-143,185,-125,218,-124,223,-125,280,-128,302,-131,314,-147,342,-158,355,-203,390};
        static float DeckHeight(float[] p,int i)
        {
            float a=i<12?(p[i]+283)/130f:i>35?(390-p[i+1])/108:1;
            return .12f+7.7f*Mathf.Clamp01(a);
        }
        static Vector3 StationPoint(float f,float t,float h)
        {
            Vector3 a=V(-285,0,97.6f),b=V(-161,0,82);
            return Vector3.Lerp(a,b,f)+Right(b-a)*t+Y(h);
        }
        void Station()
        {
            Course(Train,9.9f,15.94f,17.31f,0xb3b3ab,43,true,true);
            Course(Train,7.2f,14.71f,16.01f,Concrete,43,true,true);
            foreach(int d in Both){
                Course(Train,.29f,17.28f,18.12f,Pearl,43,true,false,4.83f*d);
                foreach(int k in Both)Course(Train,.16f,17.36f,17.8f,Charcoal,41,true,false,2.04f*d+.7175f*k);
                if(high){
                    Course(Train,.13f,23.1f,23.22f,Charcoal,41,true,false,2.04f*d);
                    Course(Train,.1f,23.73f,23.83f,Seam,41,true,false,2.04f*d);
                }
            }
            for(int j=2;j<Train.Length;j+=2){
                Vector3 a=At(Train,j-2),b=At(Train,j),u=Right(b-a);
                int n=Mathf.Max(1,Mathf.CeilToInt((a-b).magnitude/34));
                for(int i=1;i<=n;i++){
                    Vector3 q=Vector3.Lerp(a,b,(float)i/n);
                    float rot=Mathf.Atan2(b.z-a.z,b.x-a.x);
                    Box(2.3f,3.8f,-4,12.74f,Concrete,43,q.x,q.z,rot);
                    Loft(Rect(2.3f,3.8f,12.6f,q.x,q.z,rot),Rect(3.45f,8.69f,14.96f,q.x,q.z,rot),Concrete,43);
                    if(!high || j==Train.Length-2)continue;
                    Beam(q+u*4.62f+Y(17),q+u*4.62f+Y(25),.18f,Seam,41,5);
                    Beam(q+u*4.62f+Y(24.8f),q-u*3.35f+Y(23.88f),.12f,Seam,41,4);
                    Beam(q+u*4.62f+Y(22),q+u*1.64f+Y(24.42f),.14f,Seam,41,4);
                    foreach(int d in Both)Beam(q+u*(2.04f*d)+Y(23.16f),q+u*(2.04f*d)+Y(24.03f),.065f,Charcoal,41,4);
                }
                if(!high)continue;
                int sleepers=Mathf.Max(1,Mathf.RoundToInt((a-b).magnitude/2.17f));
                for(int i=0;i<sleepers;i++){
                    Vector3 q=Vector3.Lerp(a,b,(i+.5f)/sleepers)+Y(17.43f);
                    Girder(q+u*3.45f,q-u*3.45f,.45f,.16f,0x858b8a,43);
                }
            }
            float[] station={-285,97.6f,-161,82};
            Course(station,18.45f,15.5f,16.54f,Concrete,43,true,true);
            foreach(int d in Both){
                Course(station,5.28f,16.5f,18.93f,Pearl,43,true,true,6.48f*d);
                Course(station,.57f,18.92f,19.04f,Brass,42,true,false,4.19f*d);
                Course(station,.42f,18.93f,22.4f,Pane,18,false,false,8.93f*d);
                Course(station,.9f,22.37f,23.1f,Aluminium,41,true,true,8.94f*d);
            }
            int m=high?28:8;
            for(int j=0;j<m;j++){
                float a=j*Mathf.PI/m,b=(j+1)*Mathf.PI/m;
                float u=-9.78f*Mathf.Cos(a),v=-9.78f*Mathf.Cos(b);
                float h=22.93f+3.9f*Mathf.Sin(a),y=22.93f+3.9f*Mathf.Sin(b);
                Vector3 p=StationPoint(0,u,h),q=StationPoint(1,u,h),r=StationPoint(1,v,y),s=StationPoint(0,v,y);
                int tone=j<2||j>=m-2?Zinc:Pearl;
                Quad(p,q,r,s,tone,40);
                Quad(s-Y(.49f),r-Y(.49f),q-Y(.49f),p-Y(.49f),Aluminium,41);
                Quad(p-Y(.49f),q-Y(.49f),q,p,Seam,41);
                if(high)foreach(float f in new[]{0f,.25f,.5f,.75f,1f})
                    Beam(StationPoint(f,u,h),StationPoint(f,v,y),.19f,Aluminium,41,5);
            }
            if(high)for(int j=0;j<19;j++){
                float f=j/18f;
                foreach(int d in Both){
                    Vector3 a=StationPoint(f,8.73f*d,18.9f);
                    Beam(a,StationPoint(f,9.3f*d,23.32f),.19f,Seam,41,5);
                    Beam(a+Y(1.6f),StationPoint(f,5.8f*d,25.74f),.2f,Aluminium,41,5);
                    Beam(StationPoint(f,9.16f*d,16.33f),StationPoint(f,4.8f*d,14.7f),.26f,Seam,41,5);
                }
            }
            // The passenger concourse is one level below the platforms. Its inner
            // portal spans the full departure carriageway without centre columns.
            float[] link={-159.4f,82,-143,82,-111,81};
            Course(link,12.5f,14.2f,15.07f,Concrete,43,true,true);
            Course(link,12.15f,15.07f,20.69f,Pane,18,false);
            Course(link,13.5f,20.69f,21.44f,Aluminium,41,true,true);
            Box(8.8f,17,14.51f,15.47f,Concrete,43,-161.3f,82);
            Box(8.8f,17,23.98f,24.38f,Aluminium,41,-161.3f,82);
            foreach(int d in Both)Box(6.6f,3.58f,15.43f,24.13f,Pane,18,-162,82+6.42f*d);
            Box(5.82f,16,14.2f,24.4f,Pane,18,-156.4f,82);
            Box(7.8f,17.4f,24.4f,25.53f,Pearl,41,-156.4f,82);
            if(high)for(int i=0;i<12;i++){
                float x=-159.2f+i*4.23f,z=83-(x+167)*.035f;
                foreach(int d in Both)Beam(V(x,14.87f,z+d*6.2f),V(x,20.74f,z+d*6.2f),.18f,Seam,41,4);
            }
        }

        const float DriveHalf=6;
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            void Lane(float[] path) {
                for(int j=2;j<path.Length;j+=2) {
                    var a=At(path,j-2)+Y(DeckHeight(path,j-2));var b=At(path,j)+Y(DeckHeight(path,j));
                    var p=Side(path,j-2)*DriveHalf;var q=Side(path,j)*DriveHalf;
                    deck.Quad(Rotate(a-p,Axis),Rotate(b-q,Axis),Rotate(b+q,Axis),Rotate(a+p,Axis));
                }
            }
            Lane(Departure);
            return deck.Graded(origin,RoadFloor.Levels.First);
        }
        void Drive(float[] path)
        {
            for(int j=2;j<path.Length;j+=2){
                Vector3 a=At(path,j-2)+Y(DeckHeight(path,j-2)),b=At(path,j)+Y(DeckHeight(path,j));
                Vector3 u=Side(path,j-2)*DriveHalf,v=Side(path,j)*DriveHalf,h=Y(1.31f);
                Quad(a-u,b-v,b+v,a+u,0x686f74,43);
                Quad(a+u-h,b+v-h,b-v-h,a-u-h,Concrete,43);
                Quad(a-u-h,b-v-h,b-v,a-u,Pearl,43);
                Quad(b+v-h,a+u-h,a+u,b+v,Pearl,43);
                if(!high)continue;
                foreach(int d in Both){
                    Girder(a+u*(.975f*d)+Y(.86f),b+v*(.975f*d)+Y(.86f),.33f,.98f,Pearl,43);
                    Vector3 p=a+u*(.305f*d)+Y(.06f),q=b+v*(.305f*d)+Y(.06f);
                    Vector3 t=Right(q-p)*.09f;
                    Quad(p-t,q-t,q+t,p+t,0xdad9c9,42);
                }
                int n=Mathf.Max(1,Mathf.CeilToInt((b-a).magnitude/27));
                for(int i=0;i<n;i++){
                    Vector3 p=Vector3.Lerp(a,b,(i+.5f)/n);
                    if(p.y<1.7f)continue;
                    Vector3 t=Right(b-a);
                    foreach(int d in Both){
                        Vector3 toe=p+t*(4.85f*d);
                        Beam(V(toe.x,-4,toe.z),toe-Y(.96f),.54f,Concrete,43,6);
                    }
                }
            }
        }

        void Boarding()
        {
            foreach(var p in Stems){
                float w=p[1]<-350?5.35f:5.8f;
                if(high){
                    Course(p,w,5.46f,6.24f,Charcoal,41,true,true);
                    Course(p,w-.25f,6.24f,10.38f,Pane,16,false);
                    Course(p,w+.52f,10.38f,11.08f,Aluminium,40,true,true);
                }else Course(p,w,5.4f,10.8f,Aluminium,41,true,false);
                if(!high)continue;
                Vector3 a=At(p,p.Length-2);
                Drum(12,1.41f,1.24f,-3,5.82f,Concrete,43,a.x,a.z);
                Drum(12,3.38f,3.38f,5.7f,10.95f,Seam,40,a.x,a.z);
                Drum(12,3.53f,3.26f,10.95f,11.47f,Pearl,41,a.x,a.z);
                for(int j=2;j<p.Length;j+=2){
                    Vector3 b=At(p,j-2),c=At(p,j),dir=Right(c-b);
                    int n=Mathf.Max(1,Mathf.CeilToInt((b-c).magnitude/5));
                    for(int i=0;i<n;i++){
                        Vector3 v=Vector3.Lerp(b,c,(i+.5f)/n);
                        foreach(int k in Both){
                            Vector3 t=v+dir*((w*.5f-.06f)*k);
                            Beam(t+Y(6),t+Y(10.4f),.138f,Pearl,41,4);
                        }
                        if(n>8 && i==n/2)Beam(v-Y(3),v+Y(5.75f),.62f,Concrete,43,8);
                    }
                }
            }
            foreach(var p in Arms){
                Vector3 end=At(p,p.Length-2);
                if(!high){
                    Course(p,3.7f,5.13f,8.39f,Aluminium,40,true,false);
                    continue;
                }
                for(int i=2;i<p.Length;i+=2){
                    Vector3 a=At(p,i-2),b=At(p,i);
                    float width=3.8f-.35f*i/(p.Length-2);
                    float h=9.72f-(i-2)*1.45f/(p.Length-2),y=9.72f-i*1.45f/(p.Length-2);
                    Vector3 n=(b-a).normalized;
                    Vector3 c=a+Y(h)-n*.35f,d=b+Y(y)+n*.35f;
                    Girder(c,d,width,3.15f,Aluminium,40);
                    Girder(c+Y(.07f),d+Y(.07f),width+.16f,.27f,Pearl,41);
                    Vector3 s=Right(n)*(width*.5f+.035f);
                    Quad(c-s-Y(1.7f),d-s-Y(1.7f),d-s-Y(.65f),c-s-Y(.65f),Smoke,18);
                    Quad(d+s-Y(1.7f),c+s-Y(1.7f),c+s-Y(.65f),d+s-Y(.65f),Smoke,18);
                    if((b-a).magnitude>12){
                        Vector3 m=(c+d)*.5f;
                        Girder(m-.52f*n,m+.52f*n,width+.24f,3.39f,Seam,41);
                        Girder(c-Y(3.11f),d-Y(3.11f),1.38f,.38f,Charcoal,41);
                    }
                }
                Vector3 dir=(end-At(p,p.Length-4)).normalized;
                Girder(end+Y(7.88f)-dir*1.47f,end+Y(7.88f)+dir*.37f,3.77f,3.41f,Charcoal,40);
                Vector3 axle=end-dir*2.8f;
                foreach(int k in Both){
                    Vector3 leg=axle+Right(dir)*1.24f*k;
                    Beam(leg+Y(.57f),leg+Y(5.1f),.23f,Seam,41,5);
                    Box(1.46f,.75f,-.2f,1.24f,Charcoal,42,leg.x,leg.z,Mathf.Atan2(dir.z,dir.x));
                }
            }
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
        static bool Inside(float[] p,float x,float z)
        {
            bool hit=false;
            for(int j=p.Length-2,i=0;i<p.Length;j=i,i+=2)
                if((p[i+1]>z)!=(p[j+1]>z) && x<(p[j]-p[i])*(z-p[i+1])/(p[j+1]-p[i+1])+p[i])hit=!hit;
            return hit;
        }

        // Seven parking decks wrap the turn at the southern entrance. The open
        // edges, circular return ramp and interrupted parapets stay separately legible.
        void Parkades()
        {
            Floors(-210,-170,138,160,-4,20.3f,7,Charcoal,0xb3b2aa);
            Floors(-227,-266,69,38,-3,20.21f,7,Charcoal,0xb3b2aa);
            Floors(-240,-306,106,44,-3,20.4f,7,Charcoal,0xb3b2aa);
            Floors(-176,-91,68,27,-3,20.45f,7,Smoke,Concrete);
            // Curved outer corner, represented by concentric floor bands with a
            // consistently inset screen between them.
            int n=high?16:6;
            for(int j=0;j<n;j++){
                float a=j*Mathf.PI/(2*n),b=(j+1)*Mathf.PI/(2*n);
                Vector3 p=V(-199+58*Mathf.Cos(a),0,-280-52*Mathf.Sin(a));
                Vector3 q=V(-199+58*Mathf.Cos(b),0,-280-52*Mathf.Sin(b));
                Vector3 centre=V(-199,0,-280);
                Quad(p-Y(3),q-Y(3),q+Y(20.25f),p+Y(20.25f),Charcoal,16);
                mTri(centre+Y(20.83f),p+Y(20.83f),q+Y(20.83f),0xc7c7be,43);
                for(int i=high?1:7;i<=7;i++){
                    Vector3 r=p+Y(i*2.95f),s=q+Y(i*2.95f);
                    Girder(r,s,1.51f,.93f,Concrete,43);
                }
                if(high&&j%3==0)Beam(p-Y(3),p+Y(20.7f),.54f,Concrete,43,5);
            }
            Box(43,20,-3,20.69f,Concrete,43,-181,-291);
            foreach(float x in new[]{-171f,-226f}){
                Drum(high?32:12,15.3f,15.3f,-3,20.5f,Charcoal,16,x,-267);
                int steps=high?7:2;
                for(int i=1;i<=steps;i++){
                    float y=i*20.84f/steps;
                    Drum(high?32:12,15.87f,15.87f,y-.81f,y,Concrete,43,x,-267);
                }
                Drum(high?24:10,7.5f,7.5f,20.86f,22.94f,Seam,40,x,-267);
            }
            // Daylight slots on the light concrete roof, plus two external lift banks.
            foreach(float x in new[]{-267f,-235f,-203f,-171f}){
                Box(.94f,152,20.52f,21.49f,Seam,43,x,-170);
                if(high)for(int j=0;j<6;j++)Box(6.8f,3.5f,20.66f,21.65f,0x848c8f,40,x+6,-226+22*j);
            }
            Floors(-204,-205,26,23,20.48f,26,2,Pane,Buff);
            Floors(-180,146,42,94,-3,13.3f,5,Charcoal,Concrete);
            if(high)for(int j=0;j<12;j++){
                float x=-272+10.96f*j;
                Box(1.6f,2,-3,20.86f,Concrete,43,x,-90.05f);
                Box(1.6f,2,-3,20.86f,Concrete,43,x,-250);
            }
            // Covered bridge at the drop-off and forked supports near the parkade.
            float[] bridge={-174,-102,-95,-103};
            Course(bridge,7.5f,13.85f,14.74f,Pearl,43,true,true);
            Course(bridge,7,14.74f,18.63f,Pane,18,false);
            Course(bridge,7.91f,18.63f,19.43f,Pearl,40,true,true);
            if(high)for(int j=0;j<10;j++){
                float x=-173+7.75f*j;
                foreach(int d in Both)Beam(V(x,14.34f,-102+d*3.55f),V(x+6,19,-102+d*3.55f),.14f,Aluminium,41,5);
            }
            Hotel();
        }

        void Hotel()
        {
            // Court-facing InterContinental. Two recessed wings frame the curved
            // glazed lifts and the open steel crown above the observation room.
            Floors(-203,-47,46,31,-3,10.2f,3,Pane,Buff);
            Floors(-215,-26,22,23,-3,9.7f,2,Smoke,Concrete);
            Box(45,24,10.66f,35.85f,0x626c6b,16,-203,-48);
            Box(15,25,10.3f,36.6f,Buff,34,-220,-48);
            Box(10,25,10.3f,36.6f,0xcfcac0,35,-184,-48);
            for(int k=0;k<8;k++){
                float y=10.63f+3.19f*k;
                Box(45.8f,25.1f,y,y+.88f,0xd1caba,34,-203,-48);
                if(!high)continue;
                for(int j=0;j<5;j++)foreach(int d in Both)
                    Box(1.28f,.7f,y+.88f,y+3.22f,0xd1caba,35,-212+j*5,-48+d*12.12f);

            }
            Box(46.4f,26,35.53f,36.71f,Pearl,41,-203,-48);
            Drum(high?28:12,4.62f,4.62f,-3,35.8f,Blue,18,-205,-34);
            for(int i=0;i<(high?9:3);i++){
                float y=10.45f+i*(high?3.15f:10);
                Drum(high?24:12,4.98f,4.98f,y,y+.67f,Aluminium,41,-205,-34);
            }
            Drum(high?24:10,13.16f,12.8f,36.65f,40.21f,Smoke,18,-201,-47,.76f);
            Drum(high?24:10,13.4f,13.7f,40.21f,40.97f,Aluminium,41,-201,-47,.76f);
            int n=high?36:12;
            var rim=Ring(n,21,41.5f,0,.73f,-201,-47);
            var inner=Ring(n,16,41.3f,0,.73f,-201,-47);
            for(int k=0;k<n;k++){
                Beam(rim[k],rim[(k+1)%n],.23f,Pearl,41,5);
                if(!high)continue;
                Beam(inner[k],inner[(k+1)%n],.16f,Aluminium,41,4);
                if(k%2==0)Beam(rim[k],Vector3.Lerp(inner[k],V(-201,39,-47),.39f),.18f,Aluminium,41,5);
            }
            // Glazed entry canopy facing the plaza. The planted court is left open.
            Girder(V(-201,8.24f,-33),V(-201,7.51f,-9),15.8f,.62f,Blue,18);
            foreach(int d in Both)Beam(V(-201+6*d,-3,-12),V(-201+6*d,7.7f,-12),.26f,Pearl,41,6);
        }

        public static bool Covers(float east,float north)
        {
            float x=.99422052f*east-.10735715f*north,z=.99422052f*north+.10735715f*east;
            if(x< -672 || x>376 || z< -446 || z>476)return false;
            if(Inside(Outer,x,z)||NearPath(Train,x,z,x> -292?11:6))return true;
            if(NearPath(Departure,x,z,7.5f))return true;
            if(x> -300&&x< -134&&z> -338&&z< -68)return true;
            if(x> -232&&x< -175&&z> -65&&z< -3)return true;
            if(x> -204&&x< -156&&z>94&&z<198)return true;
            if(x> -171&&x< -97&&Mathf.Abs(z-82)<8)return true;
            if(x> -178&&x< -90&&Mathf.Abs(z+102)<6)return true;
            foreach(var p in Stems)if(NearPath(p,x,z,3.9f))return true;
            foreach(var p in Arms)if(NearPath(p,x,z,2.3f))return true;
            return false;
        }

        // Plan data generalised from OpenStreetMap contributors (ODbL).
        // The eastern through-corridor is shared by several gate paths.
        static readonly float[] Outer={-355.2f,-384.9f,-355.3f,-377.5f,-346.9f,-377.4f,-347.1f,-363,-178.3f,-360.3f,-172.8f,-357.3f,-162.3f,-356.9f,-151.4f,-345.7f,-170.7f,-345.3f,-130.4f,-305.1f,-130.6f,-211.1f,-125.8f,-211.1f,-125.9f,-102.5f,-113.9f,-102.4f,-113.8f,-100.9f,-124.3f,-100.9f,-124.4f,-73.6f,-113.5f,-73.6f,-113.7f,-11.8f,-134.7f,10.2f,-138.8f,10.2f,-138.8f,8.3f,-156.4f,8.4f,-156.4f,91.7f,-143.2f,91.7f,-143.2f,182.9f,-133.3f,182.9f,-133.4f,192.8f,-121.7f,192.7f,-121.7f,245.1f,-115.3f,245.1f,-114,301.9f,-92.0f,302,-90.9f,306.5f,-58.8f,306.7f,-58.9f,342.8f,-90.1f,342.6f,-90.1f,347.9f,-99.8f,347.9f,-99.9f,354.8f,-80.1f,355,-80.2f,389,-9.5f,389.4f,-9.4f,393.9f,1.4f,393.9f,-20.6f,407.1f,5.8f,422.4f,5.7f,425.6f,327.1f,425.6f,327.1f,422.8f,352.8f,407.2f,326.4f,391.5f,323.3f,387.1f,36.3f,387.9f,-8.6f,343.2f,-9,261.4f,-0.7f,261.3f,-0.8f,231.3f,39.8f,207.7f,41.2f,202.2f,39.1f,198.5f,-0.1f,175.5f,0.2f,159.6f,40.2f,135.7f,41.3f,131.5f,39.1f,126.5f,-0.5f,103.2f,-0.4f,87.7f,38.4f,65.4f,41.5f,59.3f,39.3f,54.5f,-0.6f,31.2f,-0.1f,3.7f,-7.6f,3.5f,-7.6f,-2.4f,-9.4f,-2.4f,-7.6f,-211.8f,-9.3f,-211.8f,-9.3f,-214.8f,-7.2f,-214.8f,-6.8f,-244.1f,-8.4f,-244.1f,-8,-279.6f,-9.7f,-279.7f,-8.5f,-414.6f,-11.4f,-414.6f,-11.3f,-426.2f,-18.6f,-426.3f,-18.8f,-389.5f,-352.3f,-390,-352.6f,-384.9f};
        static readonly float[][] Stems={
            new float[]{2.3f,73.7f,15.3f,78.7f},
            new float[]{0.9f,146.5f,13.9f,151.5f},
            new float[]{1.4f,217.5f,14.4f,222.5f},
            new float[]{-6.1f,221.8f,6.9f,226.8f},
            new float[]{-3.9f,77.2f,9.1f,82.2f},
            new float[]{-348.4f,-384,-348.4f,-420.3f},
            new float[]{-307.6f,-384,-307.6f,-421.0f},
            new float[]{-268.1f,-384,-268.1f,-421.4f},
            new float[]{-227.1f,-384,-227.1f,-420.5f},
            new float[]{-187,-384,-187,-421.4f},
            new float[]{-144.7f,-384,-144.7f,-420.1f},
            new float[]{-102.4f,-384,-102.4f,-419.9f},
            new float[]{-61.2f,-384,-61.2f,-420.4f},
            new float[]{-11,-342.1f,2.9f,-342.1f},
            new float[]{-20.9f,-380,-20.7f,-427,-5.6f,-426.9f,-5.8f,-409.8f,4.9f,-409.8f},
            new float[]{-11,-274.1f,3.1f,-274.1f},
            new float[]{-11,-207.3f,4.6f,-207.3f},
            new float[]{-11,-138.3f,5,-138.3f},
            new float[]{-11,-69.3f,4.6f,-69.3f},
            new float[]{-11,1.9f,3.8f,1.9f},
            new float[]{-19,265,-4,265,-4,312,8.6f,327.4f},
            new float[]{122.7f,393,123.1f,363.9f},
            new float[]{194,393,194.1f,365},
            new float[]{267.9f,393,267.4f,364.2f},
            new float[]{332,410,335.9f,417.4f,354.6f,440.1f},
            new float[]{280.2f,422,279.8f,434.7f},
            new float[]{195.9f,422,195.6f,433.6f},
            new float[]{107.1f,422,107.1f,433.6f},
            new float[]{21.0f,422,21.5f,433.9f}
        };
        static readonly float[][] Arms={
            new float[]{15.3f,78.7f,20.4f,92.5f},
            new float[]{13.9f,151.5f,19.4f,165},
            new float[]{14.4f,222.5f,22.9f,241.1f},
            new float[]{6.9f,226.8f,12.6f,241.1f},
            new float[]{9.1f,82.2f,13.1f,92.5f},
            new float[]{-348.4f,-420.3f,-328.4f,-428.3f},
            new float[]{-307.6f,-421.0f,-287.6f,-428.1f},
            new float[]{-268.1f,-421.4f,-247.5f,-427.1f},
            new float[]{-227.1f,-420.5f,-207.1f,-425.9f},
            new float[]{-187,-421.4f,-165.1f,-427.3f},
            new float[]{-144.7f,-420.1f,-123.3f,-428},
            new float[]{-102.4f,-419.9f,-81.3f,-427.5f},
            new float[]{-61.2f,-420.4f,-39.4f,-428.9f},
            new float[]{2.9f,-342.1f,11.2f,-320.3f},
            new float[]{4.9f,-409.8f,23,-388.9f},
            new float[]{3.1f,-274.1f,10.1f,-253},
            new float[]{4.6f,-207.3f,12.9f,-185.4f},
            new float[]{5,-138.3f,13.3f,-118},
            new float[]{4.6f,-69.3f,6,-42.1f},
            new float[]{4.6f,-69.3f,19.7f,-42.1f},
            new float[]{3.8f,1.9f,9.6f,25},
            new float[]{8.6f,327.4f,30.8f,352.4f},
            new float[]{8.6f,327.5f,11.3f,325.2f,43.8f,340.5f},
            new float[]{123.1f,363.9f,160.5f,355.7f},
            new float[]{123,363.9f,155.8f,346.8f,160.5f,346.7f},
            new float[]{194.1f,365,232.8f,361.1f},
            new float[]{194.1f,365,232.7f,349.4f},
            new float[]{267.4f,364.2f,305.1f,355.7f},
            new float[]{267.5f,364.2f,298.9f,347,305,347},
            new float[]{354.6f,440.1f,331,462.2f},
            new float[]{354.6f,440.1f,331,438.8f},
            new float[]{279.8f,434.7f,279.6f,440.7f,251,453.8f},
            new float[]{279.8f,434.7f,269.5f,433.6f,251.1f,440.9f},
            new float[]{195.6f,433.6f,195.5f,437.6f,163.8f,462.9f},
            new float[]{195.6f,433.6f,184.2f,434,163.8f,454},
            new float[]{107.1f,433.6f,107.1f,439.7f,98.1f,457.4f},
            new float[]{107.1f,433.6f,96.0f,433.5f,76.5f,442.8f},
            new float[]{21.5f,433.9f,21.6f,438,-11.2f,456.9f},
            new float[]{21.5f,433.9f,8.1f,433.9f,-11.2f,445.3f}
        };
    }
}
