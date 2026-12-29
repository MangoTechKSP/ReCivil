using UnityEngine;

namespace ReCivil
{
    // Marina Bay Sands, Singapore. Coordinates in a frame 67 degrees from
    // east, with +z facing the bay. Plan data © OpenStreetMap contributors,
    // ODbL. Project drawings and dimensional assumptions in docs/marina-bay.md.
    internal sealed class SingaporeBay : Form
    {
        const int Ivory=0xe3dace,Porcelain=0xeeeae0,Silver=0xb8bdbc,Seam=0x858e92;
        const int Slate=0x586870,Ink=0x25383e,Bay=0x385c6b,Night=0x334956;
        const int Chalk=0xd8d6c9,Pewter=0x959e9f,Graphite=0x37464c;
        const int Clay=0xb5a58c,Concrete=0xa79e8e,Sap=0x49694c,Jade=0x427f85;
        readonly bool high;
        SingaporeBay(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians){high=detail;}
        static Vector3 Pt(float x,float z)=>V(x,0,z);
        void Triangle(Vector3 a,Vector3 b,Vector3 c,int col,int style)
        {
            m.Tri(World(a),World(b),World(c),col,style);
        }
        // The mapped contours preserve the individual building corners and
        // the cut-out on the promenade. Caps respect open courts.
        sealed class Plan
        {
            internal readonly float[] Rim;
            internal readonly int[] End,Top;
            internal Plan(float[] rim,int[] end,int[] top){Rim=rim;End=end;Top=top;}
        }
        void Cap(Plan plan,float y,int col,int kind,bool down=false)
        {
            int[] t=plan.Top;
            for(int i=0;i<t.Length;i+=3){
                Vector3 a=At(plan.Rim,t[i]*2)+Y(y),b=At(plan.Rim,t[i+1]*2)+Y(y),c=At(plan.Rim,t[i+2]*2)+Y(y);
                if(down)Triangle(a,c,b,col,kind);else Triangle(a,b,c,col,kind);
            }
        }
        static Vector3 At(float[] path,int k)=>V(path[k],0,path[k+1]);
        static Vector3 Right(Vector3 v)=>V(v.z,0,-v.x).normalized;
        static Vector3 Y(float y)=>V(0,y,0);
        static readonly int[] Both={-1,1};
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


        void Walls(Plan p,float lo,float hi,int tint,int kind,float bay=0)
        {
            int first=0;
            foreach(int last in p.End){
                for(int i=first;i<last;i+=2){
                    var a=At(p.Rim,i);var b=At(p.Rim,i+2==last?first:i+2);
                    Quad(a+Y(lo),b+Y(lo),b+Y(hi),a+Y(hi),tint,kind);
                    if(!high||bay==0)continue;
                    int count=Mathf.FloorToInt((b-a).magnitude/bay);
                    for(int j=0;j<count;j++){
                        var v=Vector3.Lerp(a,b,(j+.5f)/count)-Right(b-a)*.107f;
                        Beam(v+Y(lo),v+Y(hi),.125f,Silver,41,4);
                    }
                }
                first=last;
            }
        }
        void Trim(Plan p,float y,float width,float depth,int tint,int style=41)
        {
            int first=0;
            foreach(int last in p.End){
                for(int j=first;j<last;j+=2){
                    var a=At(p.Rim,j);var b=At(p.Rim,j+2==last?first:j+2);
                    Girder(a+Y(y),b+Y(y),width,depth,tint,style);
                }
                first=last;
            }
        }
        void Rail(Vector3 a,Vector3 b,int count,float height=1.15f)
        {
            Beam(a+Y(height),b+Y(height),.077f,Silver,41,5);
            if(!high)return;
            for(int k=0;k<count;k++){
                Vector3 p=Vector3.Lerp(a,b,(float)k/count);
                Beam(p,p+Y(height),.061f,Seam,41,4);
            }
        }
        void Palm(Vector3 centre,float h,float angle)
        {
            var crown=centre+Y(h)+Polar(h*.09f,0,angle);
            Beam(centre,crown,h*.022f,0x776348,41,6);
            int count=high?10:5;
            for(int k=0;k<count;k++){
                float t=angle+6.283185f*k/count;
                var d=Polar(h*(k%3==0?.41f:.49f),0,t);
                var tip=crown+d-Y(h*(k%3==0?.13f:.024f));
                var mid=crown+d*.48f+Y(h*.12f);
                var side=Right(d)*h*.074f;
                int col=k%3==0?0x365940:k%3==1?0x527247:0x607e48;
                Triangle(crown,mid-side,mid+side,col,0);
                Triangle(tip,mid+side,mid-side,col,0);
                if(!high)continue;
                Triangle(crown,mid+side,mid-side,col,0);
                Triangle(tip,mid-side,mid+side,col,0);
            }
        }
        // A fascia follows four arbitrary perimeter points. In silhouette
        // the lip, the shaded face and the reflected soffit remain separate.
        void Ribbon(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int style)
        {
            Triangle(a,b,c,tint,style);Triangle(a,c,d,tint,style);
        }


        void Towers()
        {
            // West wall centres, tangent angles and asymmetric east feet.
            // Each tower has a distinct base width and rake.
            HotelSlabs(Pt(-90.41f,37.74f),-.2062f,57.62f,48.72f,27.48f,3.16f);
            HotelSlabs(Pt(21.81f,22.13f),-.0361f,59.02f,43.98f,26.87f,1.78f);
            HotelSlabs(Pt(122.04f,24.22f),.1251f,51.95f,27.83f,24.41f,.48f);
            Atrium(0);Atrium(1);SouthEntry();
            // The garden crossing passes through the atrium between towers
            // one and two. Split its ribs at the vertical changes in grade.
            var a=Pt(-54.19f,96.76f);var b=Pt(-54.86f,27.92f);
            var e=Pt(-55.02f,-10.14f);var f=Pt(-54.44f,-68.92f);
            GardenWalk(a,b,12.24f,12.82f);GardenWalk(e,f,12.82f,11.75f);
            foreach(int k in Both){
                var q=f+Pt(k*2.53f,0);
                Beam(q-Y(2.35f),q+Y(11.06f),.68f,Concrete,43,high?8:4);
            }
        }
        void GardenWalk(Vector3 a,Vector3 b,float y,float h)
        {
            var c=a+Y(y);var d=b+Y(h);var q=Right(d-c);
            Girder(c,d,6.85f,1.29f,Chalk,43);
            Girder(c+Y(.2f),d+Y(.2f),4.08f,.32f,0x9a886c,41);
            foreach(int k in Both){
                Girder(c+q*k*2.8f+Y(.58f),d+q*k*2.8f+Y(.58f),1.24f,.71f,Sap,0);
                if(high)Rail(c+q*k*3.22f,d+q*k*3.22f,15);
            }
        }
        void HotelSlabs(Vector3 centre,float angle,float span,float foot,float crown,float sweep)
        {
            Vector3 u=Polar(1,0,angle),v=-Right(u);
            float r=span*.5f;
            // The gap closes at the level-23 transfer truss. Above the
            // transfer the sheared half flattens and turns back at the head.
            float Depth(float y){
                float t=Mathf.Clamp01(y/81.3f),s=Mathf.Clamp01((y-81.3f)/111.7f);
                return crown+(foot-crown)*(1-t)*(1-t)+sweep*(1-s)*(.63f-.97f*s);
            }
            Vector3 P(float x,float y,float z)=>centre+u*x+v*z+Y(y);
            Vector3[] Room(float y,bool east,float flare=0){
                float a=east?-Depth(y)+11.97f:-.13f;
                float b=east?-Depth(y)+.15f:-12.05f;
                return new[]{P(-r-flare,y,a+flare),P(r+flare,y,a+flare),
                             P(r+flare,y,b-flare),P(-r-flare,y,b-flare)};
            }
            // The vertical bay facade and the bowed garden elevation have
            // different reveals. Return screens wrap both ends of each slab.
            float head=191.62f;
            foreach(int sign in Both){
                var a=P((r-.54f)*sign,0,-.59f);
                var b=P((r-.54f)*sign,0,-11.83f);
                Girder(a+Y(head),b+Y(head),2.48f,head+3.26f,Ivory,40);
            }
            var low=Room(-3.17f,false);var hi=Room(head,false);
            for(int i=0;i<4;i++)Quad(low[i],low[(i+1)%4],hi[(i+1)%4],hi[i],i%2==0?0x385769:Ivory,i%2==0?3:40);
            int courses=high?55:13;
            for(int j=0;j<courses;j++){
                float y0=j==0?-3.12f:head*j/courses,y1=head*(j+1)/courses;
                var a=Room(y0,true);var b=Room(y1,true);
                for(int i=0;i<4;i++)Quad(a[i],a[(i+1)%4],b[(i+1)%4],b[i],i%2==0?Night:Ivory,i%2==0?18:40);
                if(high||j%2==0){
                    var p=P(r+.22f,y1,-Depth(y1)-.61f);var q=P(-r-.22f,y1,-Depth(y1)-.61f);
                    Girder(p,q,2.45f,high?.4f:.59f,Porcelain,41);
                    if(high&&j<52){
                        var t=v*.88f+Y(.83f);
                        Girder(p-t,q-t,.24f,.49f,j%4==1?0x677b54:0x4c6952,0);
                    }
                }
                if(high){
                    var p=P(-r,y1,.12f);var q=P(r,y1,.12f);
                    Girder(p,q,.42f,.14f,0x68808b,41);
                    for(int x=1;x<12;x++){
                        float t=(x/12f-.5f)*span;
                        Vector3 c=P(t,y0,-Depth(y0)-.21f),d=P(t,y1,-Depth(y1)-.21f);
                        Beam(c,d,.127f,Chalk,41,4);
                    }
                }
                foreach(int k in Both){
                    var c=P(k*(r+.1f),y0,-Depth(y0)+.74f);
                    var d=P(k*(r+.1f),y1,-Depth(y1)+.74f);
                    Beam(c-v*.91f,d-v*.91f,.25f,Chalk,41,4);
                }
            }
            // Close the narrow corridor between the upper room blocks and
            // leave the deep triangular void below the plant room unobstructed.
            foreach(int k in Both){
                for(int j=0;j<6;j++){
                    float y=80+j*(head-80)/6,h=80+(j+1)*(head-80)/6;
                    float x=k*(r-.68f);
                    var a=P(x,y,-11.87f);var b=P(x,y,-Depth(y)+11.87f);
                    var c=P(x,h,-Depth(h)+11.87f);var d=P(x,h,-11.87f);
                    if(k==1)Quad(a,b,c,d,Night,18);else Quad(d,c,b,a,Night,18);
                }
            }
            Girder(P(-r,81.8f,-13),P(r,81.8f,-13),6.75f,3.7f,Slate,41);
            Girder(P(-r,192.61f,-crown*.5f),P(r,192.61f,-crown*.5f),crown+1.1f,2.04f,Ivory,41);
            int fins=high?13:6;
            for(int j=0;j<=fins;j++){
                float s=2f*j/fins-1;
                float x=(r-1.69f)*s*(1.11f-.11f*s*s);
                var a=P(x,-2.3f,.02f);var b=P(x,191.2f,.02f);
                var dist=v*(j%2==0?.86f:.69f);
                Quad(a,a+dist,b+dist,b,0x617884,18);
                Quad(a+dist,a,b,b+dist,0x48636f,18);
                Beam(a+dist,b+dist,.093f,Silver,41,4);
                if(!high)continue;
                for(int i=0;i<11;i++){
                    var p=Vector3.Lerp(a,b,(i+.52f)/11);
                    Beam(p,p+dist,.084f,Seam,41,4);
                }
            }
            // Exposed W bearings visible between the white eaves and glass.
            for(int j=0;j<5;j++){
                var x=P((j-2)*span*.18f,192.15f,-crown*.5f);
                foreach(int k in Both){
                    Beam(x+v*(k*6.7f),x+v*(k*10)+Y(3.25f)+u*2.26f,.48f,Chalk,41,high?8:4);
                    Beam(x+v*(k*6.7f),x+v*(k*3.32f)+Y(3.25f)-u*2.26f,.48f,Chalk,41,high?8:4);
                }
            }
        }


        // Main trusses E and D on the garden side have folded glazing.
        // B and A stand vertically on the bay side. Arup Journal 1/2012,
        // pp 21–23, gives 47 m and 27 m extremes between the towers.
        void Atrium(int index)
        {
            var ground=Link[index];
            Walls(ground,-2.46f,.68f,Concrete,43);
            Cap(ground,.68f,Concrete,43);
            bool south=index==0;
            float left=south?47:33.6f,right=south?39.6f:27;
            int spans=south?12:10,levels=high?(south?18:13):3;
            var a=south?Pt(-62.46f,31.86f):Pt(51.08f,21.07f);
            var b=south?Pt(-7.43f,23.19f):Pt(96.49f,21.0f);
            var v=south?Polar(1,0,1.3646f):Polar(1,0,1.5347f);
            var w=south?Polar(1,0,1.5347f):Polar(1,0,1.6959f);
            Vector3 Edge(int j,float f,bool west){
                float t=(float)j/spans;
                float h=Mathf.Lerp(left,right,t);
                float y=h*f;
                float l=west?3.02f:Mathf.Lerp(south?45.52f:40.23f,south?38.71f:24.06f,t);
                float e=west?l:Mathf.Lerp(south?24.01f:24.32f,south?23.96f:21.28f,t);
                float r=e+(l-e)*(1-f)*(1-f);
                var d=Vector3.Lerp(v,w,t).normalized;
                var p=Vector3.Lerp(a,b,t)-d*r+Y(y);
                if(!west&&(j&1)!=0)p-=d*2.6f;
                return p;
            }
            for(int j=0;j<spans;j++){
                var p=Edge(j,1,true);var q=Edge(j+1,1,true);
                var x=Edge(j,1,false);var z=Edge(j+1,1,false);
                var u=(p+x)*.5f+Y(.86f);var r=(q+z)*.5f+Y(.86f);
                Ribbon(p,q,r,u,0xb4c4c4,18);
                Ribbon(u,r,z,x,0xa3b5b5,18);
                if(high){
                    Girder(p,u,.41f,.52f,Porcelain,41);
                    Girder(u,x,.41f,.52f,Porcelain,41);
                }
                foreach(int k in Both){
                    bool west=k>0;
                    for(int i=0;i<levels;i++){
                        float low=(float)i/levels,top=(i+1f)/levels;
                        var e=Edge(j,low,west);var h=Edge(j+1,low,west);
                        var g=Edge(j+1,top,west);var f=Edge(j,top,west);
                        if(west)Ribbon(e,h,g,f,high&&i>3?(i+j*3)%5==1?0x8fa6a4:0x7d9693:0x678383,18);
                        else Ribbon(h,e,f,g,j%2==0?0x49695e:0x516f68,18);
                        if(!high)continue;
                        Beam(e,f,j%2==0?.153f:.089f,Silver,41,4);
                        Beam(f,g,i==levels-1?.218f:.089f,i%3==0?Silver:Pewter,41,4);
                    }
                }
            }
        }
        // At the south porte-cochère the entrance lies between the two
        // diverging legs, below an inclined, suspended curtain wall.
        void SouthEntry()
        {
            var c=Pt(-90.41f,37.74f);
            var u=Polar(1,0,-.2062f);var v=-Right(u);
            Vector3 P(float x,float y,float d)=>c-u*x-v*d+Y(y);
            float Edge(float y)=>15.42f+21.24f*(1-y/81.3f)*(1-y/81.3f);
            int n=high?20:5;
            for(int j=0;j<n;j++){
                float h=70.41f*j/n,l=70.41f*(j+1)/n;
                var a=P(27.91f,h,Edge(h)+.51f);var b=P(27.91f,h,11.76f);
                var d=P(27.91f,l,Edge(l)+.51f);var e=P(27.91f,l,11.76f);
                Ribbon(a,b,e,d,j<2&&high?0x3a5159:0x496575,18);
                if(!high)continue;
                Beam(d-u*.18f,e-u*.18f,.169f,Pewter,41,5);
                for(int k=0;k<6;k++){
                    var q=Vector3.Lerp(a,b,k/6f);var r=Vector3.Lerp(d,e,k/6f);
                    Beam(q-u*.14f,r-u*.14f,.109f,Silver,41,4);
                }
            }
            var l1=P(27.58f,9.23f,21.67f);var l2=P(41.94f,8.91f,21.67f);
            Girder(l1,l2,32.73f,.56f,0x8aa8ae,18);
            if(!high)return;
            for(int j=0;j<=8;j++){
                float d=(j-4)*4.07f;
                Girder(l1+v*d+Y(.12f),l2+v*d+Y(.12f),.312f,.83f,Chalk,41);
                Beam(l1+v*d+Y(5.17f),l2+v*d,.084f,Seam,41,4);
            }
            Girder(l2-v*16.62f,l2+v*16.62f,.586f,.95f,Porcelain,41);
        }


        void Park()
        {
            // Section ordinates follow the surveyed 340 m curved plan.
            // The belly is fuller over the 51 m trusses, flattening into
            // the long asymmetric cantilever beyond the third tower.
            int stride=high?1:3;
            int count=Sections.Length/3;
            Vector3 RailPoint(int j,float t,float y){
                float u=Sections[3*j],a=Sections[3*j+1],b=Sections[3*j+2];
                return V(u,y,Mathf.Lerp(a,b,t));
            }
            Vector3 Belly(int j,int r){
                float x=Sections[3*j];float s=Mathf.Clamp01((x-133)/68);
                float t=(float)r/(high?16:8);
                float q=2*t-1;
                float y=199.41f-(5.71f-4.8f*s*s)*Mathf.Pow(Mathf.Max(0,1-q*q),.67f);
                return RailPoint(j,t,y);
            }
            int cols=high?16:8;
            for(int i=0;i<count-1;i+=stride){
                int j=Mathf.Min(i+stride,count-1);
                var a=RailPoint(i,0,201.09f);var b=RailPoint(i,1,201.09f);
                var c=RailPoint(j,1,201.09f);var d=RailPoint(j,0,201.09f);
                Quad(a,b,c,d,0xb9ab8d,41);
                for(int k=0;k<cols;k++)Ribbon(Belly(i,k),Belly(j,k),Belly(j,k+1),Belly(i,k+1),0xe0ded6,40);
                if(i==0||j==count-1){
                    int u=i==0?i:j;
                    for(int k=0;k<cols;k++){
                        Vector3 q=Belly(u,k);var w=Belly(u,k+1);
                        var e=RailPoint(u,(k+1f)/cols,201.09f);var r=RailPoint(u,(float)k/cols,201.09f);
                        if(i==0)Quad(q,w,e,r,Porcelain,41);else Quad(r,e,w,q,Porcelain,41);
                    }
                }
                foreach(int k in Both){
                    var p=k>0?b:a;var q=k>0?c:d;
                    if(k>0)Quad(p-Y(1.68f),q-Y(1.68f),q,p,Silver,41);
                    else Quad(q-Y(1.68f),p-Y(1.68f),p,q,Silver,41);
                    Girder(p+Y(.33f),q+Y(.33f),.59f,.72f,Ivory,41);
                    if(!high)continue;
                    Beam(p-Y(1.41f),q-Y(1.41f),.133f,Seam,41,5);
                    Rail(p,q,Mathf.Max(1,Mathf.RoundToInt((p-q).magnitude/2.51f)));
                }
            }
            // The vanishing edge hugs the water-facing side, following the
            // longitudinal bend rather than a straight inset rectangle.
            var pool=Water[0];
            Walls(pool,201.04f,201.76f,0x42969a,18);
            Cap(pool,201.76f,0x4ea7ae,18);
            if(high)Trim(pool,201.8f,.31f,.23f,0xabae9f);
            for(int i=0;i<(high?26:11);i++){
                float s=i/(high?25f:10f);
                float x=-62+139*s,z=5.11f+.00078f*(x-41)*(x-41);
                var o=Pt(x,z);
                Girder(o-Pt(2,0)+Y(201.42f),o+Pt(2,0)+Y(201.42f),2.07f,.38f,0x536c47,0);
                Palm(o+Y(201.31f),3.56f+.34f*(i%4),2.4f*i);
                if(high){
                    var v=o+Pt(0,1.68f)+Y(201.49f);
                    Girder(v-Pt(1.26f,0),v+Pt(1.26f,0),.77f,.38f,0xddd6c4,41);
                }
            }
            // Restaurant pavilions, open colonnade and belvedere. The
            // service enclosures stay below the 207 m skyline mark.
            Dining(Pt(-109,20.5f),-.222f,18.1f,9.46f,206.14f,false);
            Pavilion(Pt(3,-6.3f),-.037f,62.48f,12.4f,205.26f);
            Dining(Pt(135,12.91f),.145f,24.31f,10.72f,206.18f,true);
            SkyGarden();
            Girder(V(112,207,12.33f),V(129,207,14.86f),15.22f,1.76f,Chalk,40);
            Girder(V(-115,206.95f,21),V(-103,206.95f,18.61f),11.78f,1.94f,Silver,40);
            for(int i=0;i<3;i++){
                var o=Pt(i==0?-79:i==1?58:90,i==0?17:i==1?-6:9);
                var u=Polar(i==2?13:11,0,i==0?-.18f:.04f);
                Girder(o-u+Y(201.71f),o+u+Y(201.71f),12.04f,.67f,Sap,0);
                int trees=high?12:4;
                for(int j=0;j<trees;j++){
                    var p=o+u*(2*(j+.5f)/trees-1)+Pt(0,3.42f*Mathf.Sin(j*2.4f));
                    Palm(p+Y(201.65f),2.71f+.32f*(j%5),j*4);
                }
            }
            if(high)for(int i=0;i<7;i++){
                var v=Pt(164+i*3.64f,12.61f+i*1.41f);
                Girder(v-Pt(1.43f,.1f)+Y(201.68f),v+Pt(1.43f,.1f)+Y(201.68f),2.19f,.56f,0x9b4a4b,42);
            }
        }
        void Pavilion(Vector3 o,float angle,float w,float d,float h)
        {
            var u=Polar(w*.5f,0,angle);var v=Right(u);
            Girder(o-u+Y(h-.43f),o+u+Y(h-.43f),d,h-201.43f,Night,18);
            Girder(o-u*1.047f+Y(h),o+u*1.047f+Y(h),d+1.61f,.68f,Porcelain,40);
            if(!high)return;
            int n=Mathf.Max(3,Mathf.RoundToInt(w/4.62f));
            foreach(int k in Both)for(int i=0;i<=n;i++){
                var p=o+u*(2f*i/n-1)+v*k*(d*.5f+.16f);
                Beam(p+Y(201.01f),p+Y(h-.31f),.132f,Silver,41,5);
            }
        }


        // Cantilever lounge. A rounded terrace follows the observation
        // deck prow, with a shadow gap under the broad restaurant visor.
        void Dining(Vector3 o,float angle,float halfLength,float radius,float h,bool lounge)
        {
            var u=Polar(1,0,angle);var v=-Right(u);
            int n=high?16:6;
            Vector3 Point(int j,float r,float y){
                float q=Mathf.PI*((float)(j%n)/(n-1)+(j>=n?1:0));
                return o+u*((j<n?1:-1)*(halfLength-radius)+r*Mathf.Sin(q))+v*(r*Mathf.Cos(q))+Y(y);
            }
            for(int j=0;j<2*n;j++){
                int k=(j+1)%(2*n);
                var a=Point(j,radius-.85f,201.05f);var b=Point(k,radius-.85f,201.05f);
                var c=Point(k,radius-.54f,h-.46f);var d=Point(j,radius-.54f,h-.46f);
                var p=Point(j,radius+.82f,h);var q=Point(k,radius+.82f,h);
                Ribbon(a,b,c,d,j%5==0?0x337080:Night,18);
                Triangle(o+Y(h+.31f),p,q,0xe7e5dc,40);
                Quad(p-Y(.54f),q-Y(.54f),q,p,Porcelain,41);
                Ribbon(d,c,q-Y(.54f),p-Y(.54f),Silver,41);
                if(!high)continue;
                int bays=Mathf.Max(1,Mathf.RoundToInt((a-b).magnitude/3.78f));
                for(int m=0;m<bays;m++){
                    float s=(float)m/bays;
                    Beam(Vector3.Lerp(a,b,s),Vector3.Lerp(d,c,s),.094f,Chalk,41,5);
                }
                if(!lounge||j>=n-1)continue;
                var w=Point(j,radius+2.78f,201.58f);var x=Point(k,radius+2.78f,201.58f);
                Girder(w,x,1.84f,.54f,0x903f45,42);
                if(j%3!=0)continue;
                Drum(8,1.96f,.32f,203.27f,203.78f,0xb5484f,42,w.x,w.z);
                Beam(w,w+Y(2.17f),.07f,Seam,41,5);
            }
        }
        void SkyGarden()
        {
            // Separate ribbons of trees border the pool, with additional
            // beds wrapping the three service and lift enclosures.
            Vector3[] border={Pt(-113,10),Pt(-84,4),Pt(-65,-.86f),Pt(-37,-5.1f),
                Pt(30,-11.63f),Pt(65,-11.14f),Pt(95,-8.32f),Pt(127,-3.4f),Pt(149,1.52f)};
            for(int i=1;i<border.Length;i++){
                var a=border[i-1];var b=border[i];
                if(i==4)continue;
                Girder(a+Y(201.81f),b+Y(201.81f),4.41f,.77f,0x56734a,0);
                if(!high)continue;
                int count=Mathf.CeilToInt((a-b).magnitude/3.71f);
                for(int j=0;j<count;j++){
                    var m=Vector3.Lerp(a,b,(j+.5f)/count)+Y(201.67f);
                    if(j%3==1)Palm(m,3.28f+.62f*(i%3),i+j*4.21f);
                    var q=m+Right(b-a)*(.8f*Mathf.Sin(j*1.45f));
                    int shade=(i+j)%2==1?0x42643e:0x667f45;
                    Drum(7,1.38f,1.76f,201.74f,202.69f,shade,0,q.x,q.z);
                    Drum(7,1.76f,.73f,202.68f,203.21f+.21f*(j%3),shade,0,q.x,q.z);
                }
            }
            if(!high)return;
            // Roof louvers and the open-sided pool terrace.
            for(int i=0;i<17;i++){
                float x=-27.2f+3.61f*i;
                float z=-6.3f-.037f*(x-3);
                Girder(V(x,205.56f,z-5.63f),V(x+.43f,205.56f,z+5.39f),.34f,.42f,Silver,41);
            }
            for(int i=0;i<8;i++){
                float x=-51.31f+i*14.68f;
                float z=11.06f+.00085f*(x-36)*(x-36);
                var a=V(x,201.82f,z);var b=a+Pt(.68f,7.92f);
                if(i==0||i==7)continue;
                Girder(a,b,.094f,.11f,0x73b9b5,18);
            }
        }


        // F1 through F10 turn around a common oculus at 36 degree intervals.
        // Each has its own trim plane. Adjacent petals share a compression
        // ring but their tips have different widths and different rises.
        static readonly float[] PetalLength={40.1f,40.7f,49.42f,48.43f,44.6f,34.12f,32.72f,32.59f,32.15f,33.03f};
        static readonly float[] PetalRise={45.6f,51.22f,60,57.7f,48.12f,38.48f,33.12f,32.04f,31.37f,35.33f};
        static readonly float[] PetalWidth={18.87f,14.44f,12.08f,12.48f,14.31f,12.54f,11.78f,12.34f,12.16f,12.47f};
        static readonly Vector3 Heart=Pt(212.91f,266.76f);
        static Vector3 Petal(int i,float t,float s,bool top)
        {
            float h=PetalRise[i],length=PetalLength[i];
            float a=1.064f+(h-31)*.0162f;
            float b=Mathf.Sin(a*t)/Mathf.Sin(a);
            float y=(1-Mathf.Cos(a*t))/(1-Mathf.Cos(a));
            float width=Mathf.Lerp(.31415927f,PetalWidth[i]*.5f/length,t*t*(3-2*t));
            float angle=.051f-i*.62831853f+s*width;
            float z=Mathf.LerpUnclamped(14.88f,length+(top?-.72f:.74f),b);
            z-=.83f*s*s*b*b;
            float e=Mathf.LerpUnclamped(top?24.4f:11.61f,top?h:h-3.36f,y);
            float curve=s*s*b*(1.02f+1.38f*(1-t));
            return Heart+Polar(z,e+(top?-curve:curve*.63f),angle);
        }
        static Vector3 PetalNormal(int i,float t,float s,bool top)
        {
            Vector3 a=Petal(i,t,s+.002f,top)-Petal(i,t,s-.002f,top);
            Vector3 b=Petal(i,t+.002f,s,top)-Petal(i,t-.002f,s,top);
            var n=Vector3.Cross(a,b).normalized;
            return top?n:-n;
        }
        void PetalSurface(int i,bool top)
        {
            int n=high?24:9,mx=high?10:4;
            var p=new Vector3[(n+1)*(mx+1)];
            var norm=new Vector3[p.Length];
            int step=mx+1;
            for(int j=0;j<=n;j++)for(int k=0;k<=mx;k++){
                float t=(float)j/n,s=2f*k/mx-1;
                int id=j*step+k;p[id]=Petal(i,t,s,top);
                norm[id]=Rotate(PetalNormal(i,t,s,top),yaw);
            }
            for(int j=0;j<n;j++){
                for(int k=0;k<mx;k++){
                    int a=j*step+k,b=top?a+1:a+step,c=a+step+1,d=top?a+step:a+1;
                    int start=m.V.Count;
                    Quad(p[a],p[b],p[c],p[d],top?0xf1ede6:0xe3ded4,35);
                    m.Normals[start]=norm[a];m.Normals[start+1]=norm[b];
                    m.Normals[start+2]=norm[c];m.Normals[start+3]=norm[d];
                    if(!high||!top||j%4!=0||j==0)continue;
                    Beam(p[a]+Y(.031f),p[b]+Y(.031f),.036f,0xc7c6c0,41,4);
                }
            }
        }
        void MuseumShell()
        {
            int n=high?24:9;
            for(int i=0;i<10;i++){
                PetalSurface(i,true);PetalSurface(i,false);
                for(int j=0;j<n;j++){
                    float t=(float)j/n,u=(float)(j+1)/n;
                    foreach(int k in Both){
                        Vector3 a=Petal(i,t,k,false),b=Petal(i,u,k,false),c=Petal(i,u,k,true),d=Petal(i,t,k,true);
                        if(k>0)Ribbon(a,b,c,d,0xcfd4d4,41);
                        else Ribbon(b,a,d,c,0xcfd4d4,41);
                        if(high){
                            Beam(d,c,.071f,Porcelain,41,5);
                            if(j%2==0)Beam(b,c,.043f,0xb1babd,41,4);
                        }
                    }
                }
                // Recessed daylight openings terminate the sculpted sections.
                int w=high?10:4;
                for(int k=0;k<w;k++){
                    float s=2f*k/w-1,t=2f*(k+1)/w-1;
                    var a=Petal(i,1,s,false);var b=Petal(i,1,t,false);
                    var d=Petal(i,1,s,true);var c=Petal(i,1,t,true);
                    Ribbon(b,a,d,c,0x41575e,18);
                    Beam(a,b,.265f,Chalk,41,high?6:4);Beam(d,c,.23f,Porcelain,41,high?6:4);
                    if(k==0||high&&k%2==0)Beam(a,d,k==0?.23f:.088f,k==0?Porcelain:Graphite,41,5);
                    if(k==w-1)Beam(b,c,.23f,Porcelain,41,5);
                }
                float theta=.051f-.62831853f*i;
                var basePoint=Heart+Polar(11.39f,-2.91f,theta);
                var bearing=Heart+Polar(15.06f,12.66f,theta);
                // The ten perimeter supports have rectangular sections.
                Loft(Rect(1.86f,1.37f,basePoint.y,basePoint.x,basePoint.z,theta),
                    Rect(2.31f,1.76f,bearing.y,bearing.x,bearing.z,theta),Graphite,41);
                Beam(Heart+Polar(8.64f,-1.1f,theta),Heart+Polar(8.9f,22.14f,theta+.6283185f),.38f,Porcelain,41,high?8:4);
                Beam(Heart+Polar(8.64f,-1.1f,theta),Heart+Polar(8.9f,22.14f,theta-.6283185f),.38f,Porcelain,41,high?8:4);
            }
            // Continuous central funnel with a true opening through the roof.
            int steps=high?100:40;
            for(int j=0;j<steps;j++){
                float a=.051f+Mathf.PI*.1f+2*Mathf.PI*j/steps,b=.051f+Mathf.PI*.1f+2*Mathf.PI*(j+1)/steps;
                Vector3 P(float r,float y,float t)=>Heart+Polar(r,y,t);
                Quad(P(3.43f,22.18f,a),P(3.43f,22.18f,b),P(14.88f,24.4f,b),P(14.88f,24.4f,a),Porcelain,35);
                Quad(P(3.43f,22.18f,b),P(3.43f,22.18f,a),P(3.43f,11.61f,a),P(3.43f,11.61f,b),Silver,41);
                Quad(P(3.43f,11.61f,b),P(3.43f,11.61f,a),P(14.88f,11.61f,a),P(14.88f,11.61f,b),Chalk,35);
                if(high)Beam(P(3.43f,22.24f,a),P(3.43f,22.24f,b),.103f,Silver,41,4);
            }
            Drum(steps,40.12f,40.12f,-3.48f,.24f,0x518082,18,Heart.x,Heart.z,.93f);
            Drum(steps,10.12f,10.12f,.18f,.68f,Chalk,43,Heart.x,Heart.z);
            Drum(steps,7.35f,7.35f,.61f,1.01f,0x467883,18,Heart.x,Heart.z);
            PondArrival();
            if(high)for(int k=0;k<28;k++){
                var m=Heart+Polar(20.78f+(k%5)*3.65f,.22f,k*2.391f);
                if((m-Heart).z<0&&(m-Heart).x>12||Mathf.Abs(Vector3.Dot(Right(Polar(1,0,3.509f)),m-Heart))<2.7f)continue;
                Drum(6,.57f+.12f*(k%4),.67f+.17f*(k%4),.2f,.38f,k%2==0?0x587958:0x466c5c,0,m.x,m.z,.8f);
            }
        }
        const int PaneColour=0x617f87;


        void PondArrival()
        {
            // The low ticket lobby turns north around the pool. The roof's
            // knuckle and narrow return track OSM way 827855854.
            Vector3[] rim={
                Pt(264.9f,252.3f),Pt(258.2f,240.7f),Pt(229.2f,253.3f),
                Pt(229.6f,272.94f),Pt(243.2f,275),Pt(249.9f,281.8f),
                Pt(251.6f,260.9f)
            };
            Vector3 hub=Pt(243.02f,260.01f);
            for(int i=0;i<rim.Length;i++){
                var a=rim[i];var b=rim[(i+1)%rim.Length];
                var c=Vector3.Lerp(a,hub,.145f);var d=Vector3.Lerp(b,hub,.145f);
                var e=a+Y(6.13f);var f=b+Y(6.13f);
                Triangle(hub+Y(6.68f),e,f,i%2==0?0xe4e3d9:0xebe8de,40);
                Quad(e-Y(.44f),f-Y(.44f),f,e,Silver,41);
                Triangle(hub+Y(5.7f),f-Y(.44f),e-Y(.44f),Chalk,41);
                Quad(c+Y(.56f),d+Y(.56f),d+Y(5.74f),c+Y(5.74f),i==1?Night:PaneColour,47);
                Triangle(hub+Y(.61f),a+Y(.61f),b+Y(.61f),Chalk,43);
                Quad(a-Y(3),b-Y(3),b+Y(.61f),a+Y(.61f),Concrete,43);
                if(!high)continue;
                int n=Mathf.CeilToInt((d-c).magnitude/2.43f);
                for(int j=0;j<n;j++){
                    var x=Vector3.Lerp(c,d,(float)j/n);
                    Beam(x+Y(.56f),x+Y(5.74f),.083f,Graphite,41,4);
                    if(j%3==0){
                        var q=Vector3.Lerp(a,b,(j+.32f)/n);
                        var p=Vector3.Lerp(q,hub,.059f);
                        Beam(p+Y(.51f),p+Y(5.79f),.123f,Porcelain,41,6);
                    }
                }
                Beam(c+Y(3.75f),d+Y(3.75f),.083f,Graphite,41,4);
                Beam(hub+Y(6.71f),e,.083f,Silver,41,4);
            }
            // Radial footbridge through the pond and the timber seating
            // follow the architect's shore-level photographic views.
            var u=Polar(1,0,3.509f);
            var foot=Heart+u*9.35f+Y(.71f);
            var shore=Heart+u*41.89f+Y(.71f);
            Girder(foot,shore,3.18f,.348f,Chalk,43);
            if(!high)return;
            foreach(int k in Both){
                var q=Right(u)*1.5f*k;
                Rail(foot+q,shore+q,12,1.079f);
                Beam(foot+q+Y(.22f),shore+q+Y(.22f),.046f,Graphite,41,4);
            }
            for(int i=0;i<48;i++){
                float a=1.85f+i*.0502f,b=a+.0502f;
                var c=Heart+Polar(40.2f,.42f,a);var d=Heart+Polar(40.2f,.42f,b);
                Girder(c,d,1.46f,.95f,Chalk,43);
                if(i>=31&&i<=34)continue;
                for(int j=0;j<3;j++){
                    float r=41.42f+j*.64f,h=.59f+j*.28f;
                    var p=Heart+Polar(r,h,a);var q=Heart+Polar(r,h,b);
                    Girder(p,q,.648f,h+.16f,Concrete,43);
                    Girder(p+Y(.077f),q+Y(.077f),.676f,.092f,j==0?0xa4866e:0x9b7a63,40);
                }
            }
        }


        void Shoulder(int id,float h)
        {
            var podium=Ground[id-2];var volume=Parcel[id];
            Walls(podium,-3.25f,.73f,Concrete,43);
            Walls(podium,.73f,6.25f,Ink,47,5.78f);
            Cap(volume,6.17f,Seam,41,true);
            Walls(volume,6.17f,7.27f,Chalk,43);
            Walls(volume,7.27f,h-1.83f,id==2?0x56757b:0x49666e,47,4.88f);
            Walls(volume,h-1.83f,h,Chalk,41);
            Cap(volume,h,0x919b9b,40);
            if(high){
                Trim(volume,7.43f,1.45f,.32f,Porcelain);
                Trim(volume,11.76f,.66f,.28f,Pewter);
                Trim(volume,h+.21f,1.12f,.46f,Silver);
            }
        }
        void Hall(int id)
        {
            Shoulder(id,16.12f);
            int first=id==2?0:id==3?17:31;
            int last=id==2?17:id==3?31:44;
            for(int k=first;k<last;k++)Fold(Leaf[k],k-first);
            if(!high)return;
            // Segmented service grilles occupy the narrow rear roof strip.
            if(id==2){
                Equipment(Pt(-289,233),Pt(-196,205),16.13f,10);
                Equipment(Pt(-188,202),Pt(-127,193),16.13f,7);
            }
            if(id==3)Equipment(Pt(-23,176),Pt(49,177),16.14f,8);
            if(id==4)Equipment(Pt(126,177),Pt(175,177),16.13f,6);
        }
        void Equipment(Vector3 a,Vector3 b,float y,int m)
        {
            var u=(b-a).normalized;
            for(int j=0;j<m;j++){
                var p=Vector3.Lerp(a,b,(j+.5f)/m);
                Girder(p-u*3.77f+Y(y+1.55f),p+u*3.77f+Y(y+1.55f),5.21f,1.61f,Seam,40);
                foreach(int k in Both){
                    var q=p+u*k*1.87f;
                    Drum(10,1.34f,1.34f,y+1.51f,y+1.76f,Graphite,41,q.x,q.z);
                }
            }
        }
        // Measured roof bays follow three different fans. The changing
        // outer chord, curved skin and recessed skylight stay separate.
        void Fold(float[] p,int index)
        {
            Vector3 Edge(int j,int side){
                var a=At(p,1+4*j);var b=At(p,3+4*j);
                float f=j/6f;
                float h=p[0]-2.19f*Mathf.Pow(f*2-1,2);
                return (side==0?a:b)+Y(h-.37f*side);
            }
            int step=high?1:2;
            for(int j=0;j<6;j+=step){
                var a=Edge(j,0);var b=Edge(j,1);
                var c=Edge(j+step,1);var d=Edge(j+step,0);
                var q=Vector3.Lerp(a,b,.945f);var r=Vector3.Lerp(d,c,.945f);
                Ribbon(a,q,r,d,index%3==0?0xe8e7dd:0xe1e2dc,40);
                Ribbon(q,b,c,r,0x7f9ea3,18);
                foreach(int k in Both){
                    var x=k>0?a:b;var v=k>0?d:c;
                    var y=x+Y(16.06f-x.y);var z=v+Y(16.06f-v.y);
                    if(k>0)Ribbon(x,v,z,y,0x536b74,18);else Ribbon(y,z,v,x,0x506770,18);
                    if(high)Girder(x+Y(.08f),v+Y(.08f),.32f,.54f,Porcelain,41);
                }
                if(high){
                    Vector3 l=Vector3.Lerp(a,b,.48f),m=Vector3.Lerp(d,c,.48f);
                    Beam(l,m,.062f,Silver,41,4);
                }
            }
            foreach(int j in new[]{0,6}){
                var a=Edge(j,0);var b=Edge(j,1);
                var q=a+Y(16.06f-a.y);var t=b+Y(16.06f-b.y);
                if(j==0)Ribbon(a,q,t,b,Night,18);else Ribbon(b,t,q,a,Night,18);
                Girder(a+Y(.12f),b+Y(.12f),1.49f,.53f,Porcelain,40);
                if(!high)continue;
                foreach(float f in new[]{.09f,.47f,.89f}){
                    var v=Vector3.Lerp(a,b,f);
                    Beam(v+Y(16-v.y),v,.127f,Silver,41,5);
                }
            }
        }
        void Arcade()
        {
            Shoulder(5,14.32f);
            // The glass spine follows the bend of the promenade into the
            // theatre end. Two cross vaults link the entrances on Bayfront.
            Vault(new[]{Pt(-293,279),Pt(-250,261),Pt(-198,244),Pt(-145,229),
                  Pt(-84,215),Pt(-49,207),Pt(-33,202.2f),Pt(-18,202.1f),Pt(24,207),Pt(82,205.37f),Pt(139,210),
                  Pt(169,210),Pt(190,205),Pt(213,193),Pt(232,176),Pt(244,158),Pt(249,123)},12.83f,8.73f);
            Vault(new[]{Pt(-105,117),Pt(-78,158),Pt(-51.2f,204.14f)},14.36f,11.81f);
            Vault(new[]{Pt(70.42f,72.72f),Pt(91,142),Pt(108,204)},8.96f,8.18f);
            if(!high)return;
            // Front awning and structural ribs follow the same waterfront arc.
            var p=Parcel[5];
            for(int j=0;j<p.End[0];j+=2){
                var a=At(p.Rim,j);var b=At(p.Rim,(j+2)%p.End[0]);
                Vector3 d=-Right(b-a);
                if(d.z<.54f||a.z<214||(a-b).sqrMagnitude<64)continue;
                Girder(a+d*1.59f+Y(8.13f),b+d*1.59f+Y(8.13f),3.74f,.49f,Porcelain,41);
                int n=Mathf.CeilToInt((b-a).magnitude/8.72f);
                for(int k=0;k<n;k++){
                    var v=Vector3.Lerp(a,b,(k+.14f)/n)+d*.51f;
                    Beam(v-Y(1.88f),v+d*1.24f+Y(7.99f),.24f,Chalk,41,6);
                }
            }
            // Rain Oculus outside the galleria terminus.
            var o=Pt(-30.88f,222.52f);
            for(int j=0;j<40;j++){
                var a=Polar(10.67f,0,j*Mathf.PI*.05f);var b=Polar(10.67f,0,(j+1)*Mathf.PI*.05f);
                var q=o+a+Y(1.04f);var s=o+b+Y(1.04f);
                var v=o+a*.61f+Y(.26f);var w=o+b*.61f+Y(.26f);
                Quad(v,w,s,q,Jade,18);
                Quad(o+a*.11f-Y(.4f),o+b*.11f-Y(.4f),w,v,0x3d7885,18);
                Beam(q,s,.159f,Silver,41,6);
                if(j%4==0)Beam(q,o+a*.125f,.082f,Chalk,41,5);
            }
        }
        void Vault(Vector3[] spine,float radius,float rise)
        {
            int n=high?13:6;
            Vector3 AtSide(int j){
                if(j==0)return Right(spine[1]-spine[0]);
                if(j==spine.Length-1)return Right(spine[j]-spine[j-1]);
                var a=Right(spine[j]-spine[j-1]);var b=Right(spine[j+1]-spine[j]);
                return (a+b)/(1+Vector3.Dot(a,b));
            }
            Vector3 Profile(int i,int k){
                float theta=k*Mathf.PI/n;
                float m=spine.Length>5&&spine[i].x>=-49.1f&&spine[i].x<=-17.9f?8.39f:radius;
                return spine[i]-AtSide(i)*m*Mathf.Cos(theta)+Y(14.19f+rise*Mathf.Sin(theta));
            }
            for(int j=1;j<spine.Length;j++){
                int ribs=high?Mathf.Max(1,Mathf.RoundToInt((spine[j]-spine[j-1]).magnitude/7.05f)):1;
                for(int k=0;k<n;k++){
                    var a=Profile(j-1,k);var b=Profile(j,k);var c=Profile(j,k+1);var d=Profile(j-1,k+1);
                    Ribbon(a,b,c,d,k%3==0?0x72929c:0x7799a1,18);
                    if(high)Beam(a,b,.113f,Silver,41,4);
                    for(int i=0;i<ribs;i++){
                        var p=Vector3.Lerp(a,b,(float)i/ribs);
                        var q=Vector3.Lerp(d,c,(float)i/ribs);
                        Beam(p,q,.175f,Porcelain,41,4);
                    }
                    if(j==1)Triangle(spine[0]+Y(14.08f),a,d,Bay,18);
                    if(j==spine.Length-1)Triangle(spine[j]+Y(14.08f),c,b,Bay,18);
                }
            }
        }


        // The north pavilion breaks the orthogonal lower gallery into
        // a pair of tilted prismatic roofs with a recessed entry between.
        void NorthPavilion()
        {
            var plan=Parcel[6];
            Walls(plan,-6.32f,4.01f,0x888e88,41);
            Cap(plan,4.01f,Silver,41);
            Vector3[] foot={
                V(60.2f,4,279),V(71.5f,4,287.64f),V(69.1f,4,294.33f),V(81.42f,4,306.72f),
                V(110.82f,4,306.68f),V(103.28f,4,296.54f),V(109.96f,4,278.77f),V(103.3f,4,272.02f),V(62.4f,4,276.11f)
            };
            Vector3[] tip={
                V(55.24f,21.99f,277.33f),V(67.19f,18.37f,291.17f),V(63.48f,16.52f,295.04f),V(81.51f,13.8f,306.8f),
                V(112.94f,16.82f,306.92f),V(106.78f,15.31f,294.63f),V(105.65f,13.74f,277.49f),V(101.7f,13.38f,273.11f),V(62.94f,20.96f,273.39f)
            };
            var ridge=V(87.15f,17.41f,288.96f);
            for(int j=0;j<foot.Length;j++){
                int k=(j+1)%foot.Length;
                var a=foot[j];var b=foot[k];var c=tip[k];var d=tip[j];
                int tint=j%3==0?0x3e737c:j%3==1?0x325963:0x527985;
                int columns=high?Mathf.CeilToInt(Mathf.Max((b-a).magnitude,(c-d).magnitude)/2.83f):2;
                int rows=high?7:2;
                Vector3 Pane(float u,float t)=>Vector3.Lerp(Vector3.Lerp(a,b,u),Vector3.Lerp(d,c,u),t);
                for(int x=0;x<columns;x++)for(int y=0;y<rows;y++){
                    float u=(float)x/columns,v=(x+1f)/columns,s=(float)y/rows,t=(y+1f)/rows;
                    Ribbon(Pane(u,s),Pane(v,s),Pane(v,t),Pane(u,t),(x+2*y)%7==0?tint+0x050707:tint,18);
                    if(high&&y>0)Beam(Pane(u,s),Pane(v,s),.051f,0x233c43,41,4);
                }
                Triangle(ridge,d,c,j%2==0?0x74979f:0x688d95,18);
                Beam(d,c,.168f,Graphite,41,high?6:4);
                if(!high)continue;
                int n=Mathf.CeilToInt(Mathf.Max((b-a).magnitude,(c-d).magnitude)/2.83f);
                for(int i=0;i<n;i++){
                    float f=(float)i/n;
                    var u=Vector3.Lerp(a,b,f);var v=Vector3.Lerp(d,c,f);
                    Beam(u,v,.066f,Graphite,41,4);
                    if(i%2==0)Beam(v,ridge,.055f,Seam,41,4);
                }

            }
            Girder(V(60.51f,7.74f,281.2f),V(66.8f,7.74f,284.86f),4.24f,4.38f,Ink,18);
            PierWalk(PavilionWay[1],4.41f,4.08f);
        }
        // Ten slender mullions carry the eleven circumferential transoms.
        // The internal sunshades have a separate pitch from the glazing.
        const float IslandDeck=2.18f,IslandRadius=15,IslandCentre=4;
        static Vector3 IslandPoint=>Pt(-140.83f,312.034f);
        static float EntryAngle=>Mathf.Atan2(9.036f,-13.64f);
        static Vector3 Radial(float angle)=>Polar(1,0,angle);
        static Vector3 Globe(float theta,float latitude,float inset=0){
            float r=IslandRadius-inset;
            return IslandPoint+Polar(r*Mathf.Cos(latitude),IslandCentre+r*Mathf.Sin(latitude),theta);
        }
        void Island(Batch glazing)
        {
            var o=IslandPoint;
            int n=high?60:30;
            float start=EntryAngle-Mathf.PI*.1f;
            float step=2*Mathf.PI/n;
            Drum(n,12.73f,13.68f,-6.51f,-.61f,0x232b2e,41,o.x,o.z);
            Drum(n,13.68f,14.87f,-.61f,2,0x172128,41,o.x,o.z);
            Drum(n,14.87f,14.89f,2,IslandDeck-.03f,0x36484e,41,o.x,o.z);
            // A low gain circuit approximates light reflected onto the stone.
            int floorStart=m.V.Count;
            Drum(n,14.84f,14.84f,IslandDeck-.04f,IslandDeck,0xd7c6aa,5,o.x,o.z);
            for(int i=floorStart;i<m.V.Count;i++)m.SetLamp(i,47);
            // The first course crosses the equator. Its centre opening faces
            // the walkway. Two side lights and the split transom above the
            // double doors replace the pane in this one bay.
            const float sill=-.1337316f,first=.116f,top=1.445f;
            float Level(int i)=>i==0?sill:first+(top-first)*(i-1)/10;
            void Pane(float a,float b,float lo,float hi,int row){
                var p=Globe(b,lo);var q=Globe(a,lo);var r=Globe(a,hi);var s=Globe(b,hi);
                var target=glazing??m;
                int k=target.V.Count;
                int tint=glazing!=null?0x91b6bf:row==0?0x426172:0x507181;
                // The bespoke transoms define the joints. Keep the generic
                // facade shader's extra vertical joint outside each chart.
                target.Face(World(p),World(q),World(r),World(s),tint,
                    glazing!=null?0:row==0?47:18,2.5f,(s-p).magnitude,0,.25f);
                Vector3 Normal(Vector3 v)=>Rotate((v-o-Y(IslandCentre)).normalized,yaw);
                target.Normals[k]=Normal(p);target.Normals[k+1]=Normal(q);
                target.Normals[k+2]=Normal(r);target.Normals[k+3]=Normal(s);
            }
            for(int i=0;i<n;i++){
                float a=start+step*i,b=start+step*(i+1);
                for(int row=0;row<11;row++){
                    float lo=Level(row),hi=Level(row+1);
                    if(row==0){
                        if(i>=n/30 && i<2*n/30){
                            Pane(a,b,.070f,hi,0);
                        }else {
                            Pane(a,b,lo,0,0);Pane(a,b,0,hi,0);
                        }
                    }else Pane(a,b,lo,hi,row);
                    if(i%(n/10)==0){
                        var p=Globe(a,lo,.047f);var q=Globe(a,hi,.047f);
                        if(row==0){
                            var equator=Globe(a,0,.047f);
                            Beam(p,equator,.079f,Graphite,41,4);
                            Beam(equator,q,.079f,Graphite,41,4);
                        }else Beam(p,q,.071f,Graphite,41,4);
                    }
                    var e=Globe(a,hi,.055f);var f=Globe(b,hi,.055f);
                    if(high){
                        Quad(f-Y(.042f),e-Y(.042f),e+Y(.042f),f+Y(.042f),Graphite,41);
                    }
                }
                // Curved skylight over a real opening through the reflectors.
                var u=Globe(a,top);var v=Globe(b,top);
                var cap=glazing??m;
                cap.Tri(World(o+Y(19)),World(v),World(u),0x9cb9c7,glazing==null?18:0);
                var x=u-Y(.61f);var y=v-Y(.61f);
                Quad(x,y,v,u,Ivory,42);
                if(high)Beam(x,y,.042f,0xffdaa2,5,4);
            }
            IslandShades(n,start);
            if(high)IslandShop(glazing);
            IslandWalk(glazing);
        }

        void IslandShades(int n,float start)
        {
            // Two aluminium blades per upper course. Near the crown they
            // taper into a light well, leaving the central skylight clear.
            int count=high?20:10;
            for(int j=0;j<count;j++){
                float f=(float)j/(count-1),u=.101f+1.274f*f;
                float width=.82f+.43f*f;
                float pitch=.11f+.36f*f;
                float depth=.254f-.091f*f;
                for(int k=0;k<n;k++){
                    float a=start+2*Mathf.PI*k/n,b=start+2*Mathf.PI*(k+1)/n;
                    Vector3 Rear(float t)=>Globe(t,u,.25f);
                    Vector3 Lip(float t)=>Rear(t)-Radial(t)*(width*Mathf.Cos(pitch))-Y(width*Mathf.Sin(pitch));
                    var p=Rear(a);var q=Rear(b);var r=Lip(b);var s=Lip(a);
                    var w=Y(depth);
                    if(high){
                        Quad(q,p,s,r,0xd5d1c5,42);
                        Quad(p-w,q-w,r-w,s-w,0xe3bf92,5);
                        Quad(s-w,r-w,r,s,Porcelain,42);
                        Quad(q-w,p-w,p,q,0x293841,41);
                        if(k%(n/10)==0 && (j&1)==0)Beam(p+Radial(a)*.155f,s,.042f,Pewter,41,4);
                    }else{
                        // The opaque distance proxy keeps alternate light and
                        // shade lines on the exterior of the reduced shell.
                        var x=Globe(a,u,-.094f);var z=Globe(b,u,-.094f);
                        var y=Globe(a,u+.025f,-.094f);var t=Globe(b,u+.025f,-.094f);
                        Quad(z,x,y,t,0x937b58,5);
                    }
                }
            }
        }


        // The shop furniture and bridge share a single finished floor level.
        // The below-water tunnel is outside the visible store model.
        void IslandShop(Batch glass)
        {
            var o=IslandPoint;
            const int Oak=0xc28e59,Honey=0xe2bc83,Glow=0xffe1af;
            var forward=-Radial(EntryAngle);var side=Right(forward);
            Vector3 Floor(float x,float z)=>o+side*x+forward*z+Y(IslandDeck);
            void Furniture(Vector3 p,float w,float d,float low,float high,int colour,int style=42){
                Box(d,w,IslandDeck+low,IslandDeck+high,colour,style,p.x,p.z,EntryAngle);
            }
            // Maple tables flank the main path. Thin stands break up the
            // dark, continuous band of display screens at eye height.
            for(int lane=-1;lane<=1;lane+=2){
                for(int i=-1;i<=1;i++){
                    var centre=Floor(lane*4.1f,i*4.9f-2);
                    int baseVertex=m.V.Count;
                    Furniture(centre,1.45f,3.92f,.79f,.9f,Honey,5);
                    for(int v=baseVertex;v<m.V.Count;v++)m.SetLamp(v,103);
                    foreach(int s in Both){
                        Furniture(centre+forward*(s*1.79f),1.32f,.15f,0,.8f,Oak);
                        for(int j=-1;j<=1;j++){
                            var p=centre+side*(s*.37f)+forward*(j*1.15f);
                            Furniture(p,.16f,.19f,.9f,1.05f,Graphite,41);
                            Furniture(p,.059f,.43f,1.02f,1.31f,Ink,41);
                            var front=p+side*(s*.034f)+Y(1.045f);
                            var v=forward*(s*.196f);
                            Quad(front-v,front+v,front+v+Y(.24f),front-v+Y(.24f),j==0?0x91c8cc:0x979fcb,5);
                        }
                    }
                    var c=centre+Y(.769f);
                    Beam(c-forward*1.77f,c+forward*1.77f,.032f,Glow,5,4);
                }
            }
            var display=Floor(0,10.94f);
            Furniture(display,8.25f,.38f,0,3.54f,0x13171b,41);
            // Draw the small illuminated shop sign directly on the reverse
            // of the Forum wall. There is no imported image or texture.
            var signCentre=display+forward*.213f+Y(1.94f);
            void Inlay(float[] path,float x,float y){
                Vector3 Slice(int i)=>signCentre-side*path[i]+Y(path[i+1]);
                var mid=signCentre-side*x+Y(y);
                for(int i=0;i<path.Length;i+=2)
                    Triangle(mid,Slice((i+2)%path.Length),Slice(i),0xfff7e8,5);
            }
            Inlay(new[]{.48f,.37f,.32f,.48f,.15f,.49f,-.03f,.43f,-.24f,.49f,-.43f,.45f,-.56f,.32f,
                -.62f,.11f,-.60f,-.13f,-.49f,-.38f,-.37f,-.55f,-.23f,-.6f,-.04f,-.55f,.09f,-.55f,
                .25f,-.6f,.37f,-.57f,.5f,-.4f,.6f,-.18f,.47f,-.12f,.37f,.01f,.36f,.18f},0,-.04f);
            Inlay(new[]{.02f,.54f,.16f,.56f,.28f,.64f,.35f,.8f,.35f,.9f,.21f,.86f,.08f,.75f,.02f,.61f},.19f,.72f);
            var l=display-forward*.21f;
            Quad(l+side*4+Y(.25f),l-side*4+Y(.25f),l-side*4+Y(3.42f),l+side*4+Y(3.42f),0x54758a,5);
            for(int i=-2;i<=2;i++)for(int j=0;j<2;j++){
                var seat=Floor(i*1.31f+(j==0?.22f:0),6.13f+j*1.97f);
                Furniture(seat,.57f,.57f,0,.49f,Oak);
                Furniture(seat,.56f,.56f,.49f,.535f,Honey);
            }
            // A low perimeter bench and individual bowl planters leave both
            // the doors and the freestanding Forum display unobstructed.
            for(int sign=-1;sign<=1;sign+=2){
                for(int j=0;j<4;j++){
                    float a=EntryAngle+sign*(.57f+.57f*j);
                    var p=o+Polar(11.92f,IslandDeck,a);
                    Drum(12,.62f,.91f,p.y,p.y+.61f,Porcelain,42,p.x,p.z);
                    Drum(12,.84f,.84f,p.y+.598f,p.y+.64f,0x564639,34,p.x,p.z);
                    var trunk=p+Y(2.96f+.24f*Mathf.Sin(a*9));
                    Beam(p+Y(.57f),trunk,.105f,0x77513c,35,6);
                    for(int k=0;k<4;k++){
                        float angle=a+k*2.4f;
                        var tree=trunk+Polar(.48f,.65f+k*.21f,angle);
                        Beam(trunk-Y(.56f),tree,.048f,0x735743,35,4);
                        // Crossed leaf clusters have an explicit cutout chart.
                        // Two planes per branch avoid a solid green sphere.
                        for(int layer=0;layer<2;layer++){
                            var d=Radial(angle+layer*1.571f)*.8f;
                            var foot=tree-Y(.84f);
                            {
                                var edge=d;
                                m.Face(World(foot-edge),World(foot+edge),World(foot+edge+Y(2.08f)),World(foot-edge+Y(2.08f)),
                                    k%2==0?0x578044:0x729250,13,1.58f,1.93f);
                            }
                        }
                    }
                    if(j>=3)continue;
                    var bench=o+Polar(12.22f,IslandDeck,a+sign*.285f);
                    Box(4.32f,.73f,bench.y,bench.y+.36f,Porcelain,42,bench.x,bench.z,a+sign*.285f+1.5708f);
                    Box(4.39f,.83f,bench.y+.36f,bench.y+.47f,Honey,42,bench.x,bench.z,a+sign*.285f+1.5708f);
                }
            }
            // The stainless lift is offset from the straight arrival path.
            var lift=Floor(8.1f,-4.6f);
            Drum(20,1.43f,1.43f,IslandDeck,IslandDeck+3.16f,0x73878b,41,lift.x,lift.z);
            Drum(20,1.53f,1.53f,IslandDeck+3.16f,IslandDeck+3.24f,Glow,5,lift.x,lift.z);
            var door=Floor(0,-14.47f);
            foreach(int sign in Both){
                var post=door+side*(sign*1.57f);
                Furniture(post,.12f,.89f,0,2.96f,Silver,41);
                var q=post+forward*1.15f;
                if(glass!=null){
                    var b=q-forward*1.46f;
                    glass.Face(World(b),World(q),World(q+Y(2.86f)),World(b+Y(2.86f)),0x9eb8bc,0,1.50f,2.86f,0,.4f);
                }
            }
            Furniture(door,3.43f,2.05f,2.87f,3,Graphite,41);
            Furniture(door,3.32f,1.98f,2.825f,2.87f,Glow,5);
        }


        void IslandWalk(Batch glass)
        {
            var path=PavilionWay[0];
            var line=new Vector3[path.Length/2+1];
            for(int i=0;i<line.Length-1;i++)line[i]=At(path,2*i);
            line[line.Length-1]=IslandPoint+Radial(EntryAngle)*14.62f;
            var along=new float[line.Length];
            for(int i=1;i<line.Length;i++)along[i]=along[i-1]+(line[i]-line[i-1]).magnitude;
            int last=line.Length-1;
            var side=new Vector3[line.Length];
            for(int i=0;i<=last;i++){
                var before=i==0?Right(line[1]-line[0]):Right(line[i]-line[i-1]);
                var after=i==last?Right(-Radial(EntryAngle)):Right(line[i+1]-line[i]);
                var bisector=(before+after).normalized;
                side[i]=bisector*((i==last?1.55f:i==last-1?1.91f:2.56f)/Mathf.Max(.72f,Vector3.Dot(before,bisector)));
                line[i]+=Y(Mathf.Lerp(1.23f,IslandDeck,Mathf.Min(1,along[i]/(along[last]-5))));
            }
            // The railing and the tapered deck share mitred corners. Both
            // bridge edges terminate at the same sill, above the waterline.
            for(int i=0;i<last;i++){
                var a=line[i];var b=line[i+1];var u=side[i];var v=side[i+1];
                var drop=Y(.51f);
                Quad(a-u,b-v,b+v,a+u,0xb28a65,40);
                Quad(a+u-drop,b+v-drop,b-v-drop,a-u-drop,Ink,41);
                int count=Mathf.Max(1,Mathf.CeilToInt((b-a).magnitude/2.25f));
                foreach(int sign in Both){
                    var x=a+u*sign;var y=b+v*sign;
                    if(sign>0)Quad(y,x,x-drop,y-drop,Ink,41);
                    else Quad(x,y,y-drop,x-drop,Ink,41);
                    var p=x-u*(sign*.039f);var q=y-v*(sign*.039f);
                    Beam(p+Y(1.08f),q+Y(1.08f),.052f,Silver,41,4);
                    Beam(p+Y(.09f),q+Y(.09f),.042f,0xffcf86,5,4);
                    if(high){
                        for(int k=0;k<count;k++){
                            var foot=Vector3.Lerp(p,q,(float)k/count);
                            Beam(foot,foot+Y(1.08f),.039f,Pewter,41,4);
                            if(k%2==0)Beam(foot+Y(.23f),foot+Y(.47f),.062f,0xffcf87,5,4);
                            if(glass==null)continue;
                            var end=Vector3.Lerp(p,q,(k+1f)/count);
                            void Balustrade(Vector3 f,Vector3 g){
                                glass.Face(World(f+Y(.11f)),World(g+Y(.11f)),World(g+Y(1.04f)),World(f+Y(1.04f)),0x84abb5,0,1.87f,.93f,0,.32f);
                            }
                            Balustrade(foot,end);Balustrade(end,foot);
                        }
                    }
                    if(i==last-1)Beam(q,q+Y(1.08f),.048f,Silver,41,4);
                }
                int piers=Mathf.CeilToInt((b-a).magnitude/9.8f);
                if(i>0 && i%2!=0)continue;
                for(int k=0;k<piers;k++){
                    var p=Vector3.Lerp(a,b,(float)k/piers);
                    var span=Vector3.Lerp(u,v,(float)k/piers)*.67f;
                    foreach(int sign in Both){
                        var centre=p+span*sign;
                        var basePoint=centre;basePoint.y=-6;
                        Beam(basePoint,centre-Y(.43f),.207f,Graphite,41,high?8:4);
                    }
                    Girder(p-span-Y(.47f),p+span-Y(.47f),.67f,.31f,Seam,41);
                }
            }
            var endCap=line[0];var half=side[0];
            Quad(endCap+half,endCap-half,endCap-half-Y(.51f),endCap+half-Y(.51f),Ink,41);
        }

        void PierWalk(float[] path,float width,float height)
        {
            for(int j=2;j<path.Length;j+=2){
                float u=(float)(j-2)/(path.Length-2),v=(float)j/(path.Length-2);
                var a=At(path,j-2)+Y(Mathf.Lerp(1.23f,height,u));
                var b=At(path,j)+Y(Mathf.Lerp(1.23f,height,v));
                Vector3 d=(b-a).normalized;
                Girder(a-d*.62f,b+d*.62f,width,.65f,Clay,40);
                foreach(int k in Both){
                    var q=Right(d)*(width*.5f-.14f)*k;
                    Rail(a+q,b+q,Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/2.6f)));
                    if(j%4==0||j==2)Beam(a+q*.71f-Y(8),a+q*.71f,.28f,Pewter,41,high?8:4);
                }
            }
        }

        static readonly Plan[] Parcel={
            new Plan(new float[]{-71.16f,-15.52f,-71.56f,-15.80f,-128.96f,-3.80f,-129.20f,-3.36f,-127.32f,5.52f,-138.40f,8.76f,-140.08f,24.20f,-135.96f,36.20f,-127.64f,46,-119.36f,43.80f,-118.52f,47.68f,-118.16f,47.92f,-60.80f,35.96f,-35.64f,29.92f,-15.76f,30.96f,96.64f,26.64f,142.68f,32.48f,143.08f,32.20f,143.40f,29.68f,167.84f,31.48f,183.44f,33.88f,190.28f,33.52f,196.44f,31.64f,199.80f,29.44f,201.36f,26.72f,201.84f,23.52f,200.68f,19.24f,198.20f,15.36f,193.76f,11.56f,175.44f,0.76f,131.88f,-10.48f,109.72f,-13.72f,85.96f,-16.64f,56.16f,-18.80f,51.28f,-18.76f,51.16f,-22.48f,50.80f,-22.84f,-10.12f,-20.56f,-69.92f,-9.76f},new int[]{78},new int[]{38,1,2,2,3,4,4,5,6,9,7,8,9,10,11,38,12,13,34,14,15,18,16,17,27,21,22,24,22,23,22,24,25,22,26,27,19,28,29,15,30,31,15,33,34,34,35,36,13,37,38,1,38,0,9,6,7,12,9,11,16,18,15,28,20,21,22,25,26,18,29,30,33,15,32,37,34,36,38,2,4,6,9,4,28,19,20,21,27,28,37,14,34,38,4,9,29,18,19,15,31,32,12,38,9,30,15,18,37,13,14}),
            new Plan(new float[]{178.56f,271,183.56f,273.60f,179.52f,277.76f,186.88f,289.32f,192.72f,288.32f,191.96f,293.32f,203.68f,298.36f,208,295.44f,210.96f,300.88f,223.88f,297.76f,224.84f,292.80f,231.80f,295.48f,240.20f,284.92f,229.56f,282.04f,238.48f,281.56f,241.12f,280.80f,242.44f,278,241.32f,275.72f,243.04f,275.52f,246.48f,277.48f,249.56f,282.12f,250.28f,282.16f,252.44f,272.32f,252.08f,261.16f,258.92f,255.76f,265.40f,252.32f,262.20f,245.76f,258.36f,240.28f,251.16f,243.16f,246.16f,244.20f,244.60f,240.92f,240.56f,235.96f,237.44f,236.80f,232.28f,240.44f,232.40f,232.04f,230.52f,225.40f,231.24f,222.16f,224.16f,218.92f,218.96f,217.56f,212.64f,232.84f,207.76f,224.04f,201.48f,215.40f,189.60f,218.12f,192.48f,239,177.24f,231.80f,168.60f,240.96f,182.68f,258.12f,179.92f,259.08f},new int[]{96},new int[]{1,2,3,4,5,6,7,8,9,13,11,12,17,14,15,15,16,17,19,20,21,18,22,23,24,25,26,26,27,28,32,30,31,30,32,33,39,35,37,35,36,37,37,38,39,42,40,41,40,42,43,43,44,45,46,47,0,1,3,4,4,6,7,7,9,10,11,13,10,14,17,13,22,19,21,28,24,26,23,28,29,30,33,29,35,39,34,40,43,39,43,45,46,46,0,1,13,4,7,7,10,13,22,18,19,28,23,24,34,39,33,39,43,46,4,13,1,17,18,23,23,29,33,13,39,46,1,13,46,33,17,23,39,13,33,17,33,13}),
            new Plan(new float[]{-136.84f,103,-144.80f,103.68f,-177.20f,112.08f,-236,124.84f,-246.76f,129.04f,-320.24f,153.08f,-320.60f,182.76f,-317.56f,203.48f,-304.80f,254.84f,-302.12f,263.08f,-250.24f,241.80f,-194.68f,223.08f,-133.64f,207.08f,-73.92f,195.64f,-122.16f,123.20f},new int[]{30},new int[]{14,1,2,7,4,6,4,5,6,10,7,8,8,9,10,12,13,14,1,14,0,11,4,10,4,7,10,2,12,14,11,2,3,4,11,3,2,11,12}),
            new Plan(new float[]{62.68f,190.68f,95.12f,190.80f,61,72.12f,51.20f,72.80f,28.36f,73.88f,-7.44f,78.32f,-72.88f,93.08f,-92.32f,101,-86.72f,109.80f,-25.56f,195.92f},new int[]{20},new int[]{0,1,2,0,4,5,8,6,7,6,8,9,3,0,2,4,0,3,6,9,5,0,5,9}),
            new Plan(new float[]{221.16f,111.68f,219.68f,117.60f,215.36f,116.44f,221.96f,99.44f,200.48f,90.52f,139.12f,73.64f,79.48f,72.68f,115.56f,193.12f,134.08f,196.36f,166.48f,195.20f,183.92f,191.60f,192.84f,188.32f,200.20f,183.04f,209.72f,176.56f,218.68f,167.72f,224.96f,156.64f,228.36f,148.08f,231.08f,137.36f,232.08f,127.80f,232,118.72f,230.28f,109.88f},new int[]{42},new int[]{2,3,4,7,5,6,5,7,8,2,9,10,10,11,12,2,14,15,2,16,17,1,17,18,0,19,20,19,0,1,5,2,4,5,8,9,14,2,13,2,15,16,19,1,18,9,2,5,13,2,12,17,1,2,12,2,10}),
            new Plan(new float[]{224.96f,156.64f,218.68f,167.72f,209.72f,176.56f,200.20f,183.04f,192.84f,188.32f,183.92f,191.60f,166.48f,195.20f,134.08f,196.36f,115.56f,193.12f,79.48f,72.68f,70.32f,66.20f,61,72.12f,95.12f,190.80f,62.68f,190.68f,-25.56f,195.92f,-86.72f,109.80f,-122.16f,123.20f,-73.92f,195.64f,-133.64f,207.08f,-194.68f,223.08f,-250.24f,241.80f,-302.12f,263.08f,-285.52f,300.44f,-248.20f,280.12f,-173.32f,256.48f,-124.92f,244.12f,-79.80f,233.76f,-78.84f,242.88f,-42.44f,239.12f,-42.44f,222.52f,-42.28f,220.72f,-41.88f,218.96f,-41.20f,217.28f,-40.24f,215.72f,-39.04f,214.36f,-37.68f,213.16f,-36.12f,212.20f,-34.44f,211.52f,-32.68f,211.12f,-30.88f,210.96f,-29.08f,211.12f,-27.32f,211.52f,-25.64f,212.20f,-24.08f,213.16f,-22.72f,214.36f,-21.52f,215.72f,-20.56f,217.28f,-19.88f,218.96f,-19.48f,220.72f,-19.32f,222.52f,-19.32f,236.76f,7.44f,234,6.44f,224.12f,48.48f,222.48f,80.20f,221.44f,88.32f,220.92f,89,219.60f,94.68f,220.24f,100.48f,222.96f,109.40f,223.16f,114.60f,221.24f,147.64f,225.12f,159.96f,226.04f,172.04f,225.20f,183.36f,223.28f,195.68f,219.36f,205.64f,214.64f,217.20f,209.52f,227.04f,202.08f,234.84f,194.68f,243.64f,185.12f,250.40f,185.28f,261.08f,186.60f,269.96f,157.64f,269.44f,155.32f,264.04f,154.20f,267,140.56f,267.84f,128.64f,267.68f,116.52f,238.36f,112.44f,232,118.72f,232.08f,127.80f,231.08f,137.36f,228.36f,148.08f},new int[]{168},new int[]{67,4,66,11,9,10,9,11,12,41,14,40,17,15,16,24,19,20,23,20,21,21,22,23,26,27,28,52,50,51,56,54,55,8,58,59,6,62,63,5,64,65,4,65,66,3,67,68,1,69,70,75,72,73,73,74,75,81,77,79,77,78,79,79,80,81,9,12,8,15,17,14,19,24,18,20,23,24,26,28,29,50,52,49,12,57,8,8,59,60,64,6,63,4,67,3,72,75,71,77,81,76,76,81,82,54,13,53,26,18,25,18,24,25,30,26,29,49,52,48,57,12,56,8,60,7,64,5,6,71,75,70,76,82,75,42,14,41,18,26,17,17,30,31,48,52,47,7,61,6,0,75,83,75,82,83,17,31,32,47,52,46,61,7,60,75,0,70,30,17,26,46,52,45,1,70,0,17,32,33,14,45,52,69,1,2,34,17,33,45,14,44,69,2,68,35,17,34,44,14,43,3,68,2,36,17,35,13,52,53,65,4,5,17,36,14,43,14,42,62,6,61,14,36,37,56,12,54,58,8,57,14,37,38,13,54,12,52,13,14,14,38,39,40,14,39}),
            new Plan(new float[]{102.84f,296.64f,110.16f,279.04f,103.32f,271.72f,62.12f,275.72f,59,282.20f,65.56f,285.44f,71.52f,287.76f,68.64f,294.40f,81,307.48f,111,307.04f,113.44f,301.16f},new int[]{22},new int[]{0,1,2,5,3,4,3,5,6,6,7,8,0,9,10,6,2,3,9,0,8,2,6,0,8,0,6}),
            new Plan(new float[]{-138.92f,295.76f,-144.20f,296,-149.12f,297.92f,-153.20f,301.32f,-155.96f,305.80f,-157.16f,310.96f,-156.64f,316.24f,-154.48f,321.08f,-151.20f,324.68f,-147.04f,327.16f,-142.32f,328.32f,-137.48f,328.04f,-132.92f,326.36f,-129.08f,323.40f,-126.24f,319.44f,-124.72f,314.84f,-124.68f,309.52f,-126.28f,304.52f,-129.44f,300.24f,-133.80f,297.24f},new int[]{40},new int[]{0,1,2,6,16,4,4,5,6,6,7,8,11,9,10,13,11,12,15,13,14,13,15,16,19,17,18,2,19,0,4,16,3,16,6,8,13,9,11,9,16,8,19,16,17,3,16,2,16,9,13,19,2,16})
        };
        static readonly Plan[] Ground={
            new Plan(new float[]{-144.80f,103.68f,-170.84f,110.44f,-172.24f,112.24f,-174.56f,114.60f,-175.72f,115.44f,-177.12f,115.72f,-178.52f,115.48f,-179.72f,114.68f,-180.40f,113.76f,-186.44f,114.08f,-236,124.84f,-243.40f,127.72f,-243.08f,128.84f,-243.32f,130.28f,-244.04f,131.48f,-245.20f,132.32f,-246.56f,132.68f,-247.96f,132.48f,-249.20f,131.72f,-250.72f,130.36f,-320.24f,153.08f,-320.56f,181.56f,-317.24f,200.96f,-313.24f,221.24f,-312.64f,223.52f,-310.96f,223.88f,-309.68f,224.40f,-308.64f,225.44f,-308.12f,226.76f,-308.12f,228.16f,-308.68f,229.48f,-309.68f,230.48f,-310.80f,230.96f,-305.68f,251.36f,-304.64f,251.20f,-303.28f,251.52f,-302.12f,252.36f,-301.36f,253.60f,-301.16f,255,-301.48f,256.36f,-302.32f,257.52f,-303.68f,258.32f,-302.12f,263.08f,-250.24f,241.80f,-194.68f,223.08f,-133.64f,207.08f,-73.92f,195.64f,-122.16f,123.20f,-136.84f,103},new int[]{98},new int[]{0,1,2,7,8,9,12,10,11,18,19,20,43,22,27,25,23,24,34,32,33,40,41,42,45,46,47,47,48,0,47,2,3,6,7,9,13,10,12,21,18,20,26,23,25,32,34,31,39,40,42,4,45,47,2,47,0,44,9,10,18,21,17,23,26,22,35,31,34,38,39,42,5,45,4,47,3,4,9,44,6,22,17,21,27,22,26,31,35,30,38,42,43,45,5,44,14,10,13,22,43,17,36,30,35,37,38,43,6,44,5,44,10,14,43,27,28,30,36,29,36,37,43,15,44,14,17,43,16,43,29,36,16,44,15,44,16,43,29,43,28}),
            new Plan(new float[]{95.12f,190.80f,61,72.12f,54.96f,72.52f,54.60f,73.96f,54.80f,75.56f,54.36f,76.88f,53.44f,77.96f,52.16f,78.64f,44.16f,80.88f,-49.40f,95.48f,-60.92f,96.92f,-68.72f,98.48f,-70.16f,98.48f,-71.48f,97.96f,-72.48f,96.96f,-72.60f,96.68f,-73.68f,96.64f,-75,96.08f,-76.32f,94.48f,-92.32f,101,-86.72f,109.80f,-25.56f,195.92f,62.68f,190.68f},new int[]{46},new int[]{3,1,2,1,3,4,20,10,11,14,15,16,20,18,19,8,21,22,6,0,1,13,14,16,18,20,17,10,21,9,5,1,4,20,16,17,6,1,5,16,20,13,7,0,6,13,20,12,0,7,22,12,20,11,22,7,8,21,10,20,21,8,9}),
            new Plan(new float[]{219.68f,117.60f,215.36f,116.44f,221.96f,99.44f,200.48f,90.52f,158.92f,79.08f,158.84f,79.52f,158.04f,80.72f,156.84f,81.48f,155.44f,81.76f,154.04f,81.48f,146.16f,78.20f,138.40f,74.40f,137.28f,73.60f,79.48f,72.68f,115.56f,193.12f,134.08f,196.36f,166.48f,195.20f,183.92f,191.60f,192.84f,188.32f,200.20f,183.04f,209.72f,176.56f,218.68f,167.72f,224.96f,156.64f,228.36f,148.08f,231.08f,137.36f,232.08f,127.80f,232,118.72f,230.28f,109.88f,221.16f,111.68f},new int[]{58},new int[]{1,2,3,3,4,5,11,12,13,9,14,15,1,17,19,17,18,19,1,20,21,1,24,0,0,24,25,28,26,27,26,28,0,6,3,5,14,11,13,8,15,16,1,19,20,24,1,23,26,0,25,7,3,6,14,10,11,1,16,17,23,1,22,3,7,1,14,9,10,22,1,21,1,7,8,15,8,9,16,1,8}),
            new Plan(new float[]{218.68f,167.72f,209.72f,176.56f,200.20f,183.04f,192.84f,188.32f,183.92f,191.60f,166.48f,195.20f,134.08f,196.36f,115.56f,193.12f,79.48f,72.68f,70.32f,66.20f,61,72.12f,95.12f,190.80f,62.68f,190.68f,-25.56f,195.92f,-86.72f,109.80f,-122.16f,123.20f,-73.92f,195.64f,-133.64f,207.08f,-194.68f,223.08f,-250.24f,241.80f,-302.12f,263.08f,-285.52f,300.44f,-248.20f,280.12f,-173.32f,256.48f,-124.92f,244.12f,-79.80f,233.76f,-78.84f,242.88f,-42.44f,239.12f,-42.44f,222.52f,-42.28f,220.72f,-41.88f,218.96f,-41.20f,217.28f,-40.24f,215.72f,-39.04f,214.36f,-37.68f,213.16f,-36.12f,212.20f,-34.44f,211.52f,-32.68f,211.12f,-30.88f,210.96f,-29.08f,211.12f,-27.32f,211.52f,-25.64f,212.20f,-24.08f,213.16f,-22.72f,214.36f,-21.52f,215.72f,-20.56f,217.28f,-19.88f,218.96f,-19.48f,220.72f,-19.32f,222.52f,-19.32f,236.76f,7.44f,234,6.44f,224.12f,48.48f,222.48f,80.20f,221.44f,88.32f,220.92f,89,219.60f,94.68f,220.24f,100.48f,222.96f,109.40f,223.16f,114.60f,221.24f,147.64f,225.12f,159.96f,226.04f,172.04f,225.20f,183.36f,223.28f,195.68f,219.36f,205.64f,214.64f,217.20f,209.52f,227.04f,202.08f,234.84f,194.68f,243.64f,185.12f,250.40f,185.28f,261.08f,186.60f,269.96f,157.64f,269.44f,155.32f,264.04f,154.20f,267,140.56f,267.84f,128.64f,267.68f,116.52f,238.36f,112.44f,232,118.72f,232.08f,127.80f,231.08f,137.36f,228.36f,148.08f,224.96f,156.64f},new int[]{168},new int[]{66,3,65,10,8,9,8,10,11,40,13,39,16,14,15,23,18,19,22,19,20,20,21,22,25,26,27,51,49,50,55,53,54,7,57,58,5,61,62,4,63,64,3,64,65,2,66,67,0,68,69,74,71,72,72,73,74,80,76,78,76,77,78,78,79,80,8,11,7,14,16,13,18,23,17,19,22,23,25,27,28,49,51,48,11,56,7,7,58,59,63,5,62,3,66,2,71,74,70,76,80,75,75,80,81,53,12,52,25,17,24,17,23,24,29,25,28,48,51,47,56,11,55,7,59,6,63,4,5,70,74,69,75,81,74,41,13,40,17,25,16,16,29,30,47,51,46,6,60,5,83,74,82,74,81,82,16,30,31,46,51,45,60,6,59,74,83,69,29,16,25,45,51,44,0,69,83,16,31,32,13,44,51,68,0,1,33,16,32,44,13,43,68,1,67,34,16,33,43,13,42,2,67,1,35,16,34,12,51,52,64,3,4,16,35,13,42,13,41,61,5,60,13,35,36,55,11,53,57,7,56,13,36,37,12,53,11,51,12,13,13,37,38,39,13,38})
        };
        static readonly Plan[] Water={
            new Plan(new float[]{-32.72f,24.68f,6.24f,21.12f,40.32f,20.40f,58.80f,20.80f,78.36f,21.68f,78.72f,9.32f,64,8.40f,49.88f,7.88f,26.72f,8.08f,1.44f,8.96f,-24.64f,11.36f,-65.20f,17.64f,-62.84f,29.92f,-54.96f,27.92f},new int[]{28},new int[]{6,4,5,2,8,1,1,8,9,0,11,13,11,12,13,4,6,3,8,2,7,11,0,10,7,3,6,1,10,0,3,7,2,10,1,9})
        };
        static readonly Plan[] Link={
            new Plan(new float[]{-70.24f,-9.32f,-60.88f,35.60f,-35.68f,29.56f,-15.80f,30.60f,-8.44f,30.36f,-10.08f,-20.16f},new int[]{12},new int[]{0,1,2,5,3,4,2,5,0,5,2,3}),
            new Plan(new float[]{51.32f,-7.44f,52.40f,28.08f,96.64f,26.28f,100.52f,-4.52f},new int[]{8},new int[]{0,1,2,2,3,0})
        };
        static readonly float[][] Leaf={
            new float[]{30,-305.96f,154.51f,-317.07f,156.13f,-305.70f,169.60f,-316.20f,171.13f,-304.45f,179.87f,-315.79f,181.52f,-303.05f,190.12f,-314.61f,191.80f,-301.53f,200.34f,-313.43f,202.08f,-299.61f,210.51f,-311.69f,212.28f,-295.41f,225.55f,-308.54f,227.46f},
            new float[]{31,-296.08f,151.91f,-305.84f,153.52f,-295.71f,165.99f,-305.51f,167.61f,-294.50f,175.56f,-304.70f,177.25f,-293.21f,185.13f,-303.40f,186.81f,-291.72f,194.66f,-302.09f,196.37f,-289.41f,204.05f,-300.38f,205.86f,-286.32f,218.16f,-297.80f,220.06f},
            new float[]{32,-285.75f,147.81f,-295.92f,149.62f,-284.92f,161.36f,-295.52f,163.25f,-283.86f,170.64f,-294.80f,172.59f,-282.49f,179.87f,-293.55f,181.84f,-280.84f,189.05f,-292.29f,191.09f,-278.59f,198.12f,-290.25f,200.20f,-275.53f,211.74f,-287.21f,213.82f},
            new float[]{33,-275.69f,143.89f,-285.71f,145.87f,-274.93f,157.01f,-284.84f,158.96f,-273.69f,165.94f,-284.15f,168.01f,-271.98f,174.78f,-282.82f,176.92f,-270.26f,183.62f,-281.49f,185.84f,-267.95f,192.35f,-279.36f,194.60f,-264.71f,205.42f,-276.32f,207.71f},
            new float[]{34,-265.99f,140.21f,-275.59f,142.16f,-264.64f,153.04f,-274.82f,155.11f,-263.33f,161.85f,-273.96f,164,-261.45f,170.54f,-272.27f,172.73f,-259.57f,179.23f,-270.57f,181.46f,-257.10f,187.79f,-268.46f,190.10f,-253.54f,200.61f,-265.24f,202.98f},
            new float[]{35,-255.93f,135.74f,-266.11f,138.02f,-254.05f,148.54f,-264.66f,150.92f,-252.78f,157.41f,-263.65f,159.85f,-250.74f,166.10f,-261.77f,168.58f,-248.70f,174.80f,-259.88f,177.31f,-246.10f,183.37f,-257.57f,185.94f,-242.28f,196.18f,-253.91f,198.79f},
            new float[]{36,-245.07f,130.33f,-256.20f,133,-243.14f,143.46f,-254.22f,146.11f,-241.19f,152.39f,-253.17f,155.26f,-239.21f,161.32f,-251.08f,164.16f,-237,170.19f,-248.99f,173.07f,-234.04f,178.88f,-246.49f,181.87f,-230.02f,191.97f,-242.52f,194.96f},
            new float[]{35,-235.16f,128.10f,-245.06f,130.87f,-232.72f,141.13f,-242.95f,144,-230.58f,150.02f,-240.96f,152.94f,-228.28f,158.87f,-238.98f,161.87f,-225.62f,167.62f,-236.71f,170.72f,-222.30f,176.18f,-233.75f,179.39f,-217.77f,189.08f,-229.58f,192.39f},
            new float[]{34,-224.47f,126.06f,-235,129.41f,-221.67f,139.03f,-232.41f,142.44f,-219.22f,147.83f,-230.13f,151.30f,-216.60f,156.59f,-227.83f,160.15f,-213.80f,165.28f,-225.03f,168.85f,-210.25f,173.74f,-221.72f,177.38f,-205.34f,186.50f,-217.05f,190.21f},
            new float[]{33,-214.14f,124.27f,-224.20f,127.79f,-210.87f,137.29f,-221.18f,140.90f,-208.15f,146.14f,-218.53f,149.77f,-204.85f,154.78f,-215.88f,158.65f,-201.55f,163.42f,-212.81f,167.37f,-197.91f,171.95f,-209.23f,175.91f,-192.74f,184.78f,-204.13f,188.77f},
            new float[]{32,-203.67f,122.49f,-213.74f,126.38f,-199.81f,135.66f,-210.25f,139.70f,-196.56f,144.55f,-207.09f,148.61f,-193.15f,153.37f,-203.71f,157.45f,-189.59f,162.14f,-200.23f,166.25f,-185.57f,170.72f,-196.50f,174.95f,-179.87f,183.68f,-191.09f,188.01f},
            new float[]{31,-193.54f,120.53f,-203.19f,124.65f,-188.56f,133.88f,-198.87f,138.28f,-185.16f,143.12f,-195.32f,147.46f,-181.26f,152.15f,-191.77f,156.64f,-177.36f,161.18f,-187.83f,165.65f,-172.98f,170.01f,-183.66f,174.56f,-166.54f,183.26f,-178.51f,188.36f},
            new float[]{30,-183.56f,118.38f,-192.85f,122.82f,-177.86f,132.31f,-187.40f,136.86f,-173.52f,141.72f,-183.57f,146.52f,-169.10f,151.11f,-179.46f,156.05f,-164.68f,160.49f,-175.19f,165.51f,-159.58f,169.55f,-170.42f,174.72f,-152.25f,183.25f,-164.15f,188.94f},
            new float[]{29,-172.81f,116.35f,-182.51f,121.41f,-166.26f,130.98f,-176.05f,136.10f,-161.70f,141.06f,-171.34f,146.09f,-156.63f,150.87f,-166.63f,156.09f,-151.56f,160.68f,-161.53f,165.89f,-145.94f,170.20f,-156.09f,175.51f,-137.52f,184.48f,-149.25f,190.61f},
            new float[]{28,-162.54f,114.28f,-171.64f,119.41f,-154.91f,129.81f,-164.40f,135.16f,-149.80f,140.60f,-159.11f,145.84f,-143.85f,150.91f,-153.64f,156.42f,-137.90f,161.22f,-147.90f,166.86f,-131.64f,171.36f,-141.59f,176.97f,-122.11f,186.51f,-133.42f,192.87f},
            new float[]{27,-152.75f,112.58f,-161.12f,117.66f,-143.60f,129.24f,-152.55f,134.67f,-137.02f,140.54f,-146.42f,146.24f,-130.33f,151.77f,-139.88f,157.57f,-123.64f,163.01f,-133.21f,168.81f,-116.34f,173.87f,-125.97f,179.71f,-105.51f,190.28f,-116.49f,196.93f},
            new float[]{26,-142.48f,110.11f,-151.23f,115.83f,-131.50f,128.28f,-140.64f,134.25f,-123.71f,140.61f,-133.17f,146.80f,-115.88f,152.92f,-125.70f,159.34f,-107.73f,165.02f,-117.78f,171.59f,-99.30f,176.94f,-109.51f,183.61f,-86.85f,195.03f,-98.01f,202.33f},
            new float[]{30,-58.09f,123.28f,-66.50f,127.53f,-54.85f,129.98f,-63.20f,134.20f,-52.68f,134.72f,-60.73f,138.78f,-50.51f,139.46f,-58.23f,143.36f,-48.34f,144.20f,-55.73f,147.93f,-45.88f,148.79f,-53.21f,152.49f,-42,155.41f,-49.53f,159.22f},
            new float[]{31,-51.57f,117.23f,-59.09f,120.84f,-48.17f,124.54f,-55.62f,128.12f,-45.83f,129.67f,-53.24f,133.24f,-43.48f,134.80f,-50.90f,138.36f,-41.14f,139.92f,-48.55f,143.49f,-38.62f,144.97f,-45.95f,148.49f,-34.77f,152.34f,-41.77f,155.71f},
            new float[]{32,-45.17f,109.67f,-53.18f,113.31f,-41.75f,118.20f,-49.37f,121.66f,-39.35f,124.13f,-46.71f,127.47f,-36.88f,130.02f,-44.06f,133.28f,-34.40f,135.92f,-41.40f,139.10f,-31.53f,141.64f,-38.57f,144.84f,-27.24f,150.09f,-34.25f,153.27f},
            new float[]{33,-37.62f,103.94f,-45.83f,107.43f,-33.88f,113.21f,-42.19f,116.74f,-31.19f,119.61f,-39.63f,123.20f,-28.51f,126.02f,-36.94f,129.60f,-25.83f,132.43f,-34.24f,136,-23.04f,138.80f,-31.10f,142.22f,-18.83f,148.21f,-26.50f,151.47f},
            new float[]{34,-30.50f,97.48f,-38.69f,100.72f,-26.99f,108.04f,-34.61f,111.05f,-24.41f,115.30f,-31.68f,118.18f,-21.67f,122.51f,-28.70f,125.29f,-18.92f,129.71f,-25.72f,132.40f,-15.69f,136.72f,-22.62f,139.46f,-10.84f,147.13f,-18.02f,149.97f},
            new float[]{35,-21.35f,91.09f,-31.18f,94.83f,-17.66f,102.69f,-27.38f,106.39f,-15.01f,110.69f,-24.65f,114.36f,-12.02f,118.56f,-21.65f,122.24f,-9.02f,126.43f,-18.66f,130.11f,-5.66f,134.17f,-15.06f,137.75f,-0.68f,145.71f,-9.79f,149.18f},
            new float[]{34,-10.92f,88.90f,-20.78f,92.38f,-6.96f,101.04f,-17,104.58f,-4.18f,109.42f,-14.06f,112.91f,-1.35f,117.79f,-10.91f,121.16f,1.49f,126.15f,-7.71f,129.40f,4.68f,134.39f,-4.03f,137.46f,9.58f,146.64f,0.03f,150.01f},
            new float[]{32,-0.16f,87.45f,-10.15f,90.87f,3.72f,100.12f,-6.08f,103.47f,6.37f,108.89f,-3.14f,112.15f,9.40f,117.54f,-0.20f,120.82f,12.42f,126.18f,2.74f,129.50f,15.67f,134.75f,6.31f,137.96f,20.47f,147.57f,10.71f,150.91f},
            new float[]{31,10.66f,85.53f,0.42f,88.88f,14.76f,99.11f,4.51f,102.46f,17.51f,108.53f,7.50f,111.80f,20.59f,117.83f,10.74f,121.05f,23.69f,127.13f,14.04f,130.28f,26.80f,136.43f,17.61f,139.43f,31.77f,150.23f,22.13f,153.38f},
            new float[]{30,21.43f,84.23f,11.36f,87.39f,25.45f,98.88f,15.70f,101.94f,28.08f,109.03f,18.74f,111.96f,31.30f,119,22.06f,121.90f,34.52f,128.97f,25.38f,131.84f,37.87f,138.90f,28.90f,141.72f,43.15f,153.70f,33.39f,156.76f},
            new float[]{29,31.47f,82.82f,21.95f,85.72f,35.64f,98.82f,26.28f,101.67f,38.57f,109.84f,29.36f,112.65f,42.08f,120.68f,32.86f,123.49f,45.59f,131.53f,36.36f,134.34f,49.23f,142.33f,40.31f,145.05f,54.67f,158.54f,45.16f,161.44f},
            new float[]{28,41.85f,81.61f,32.02f,84.48f,46.38f,99.20f,36.53f,102.07f,49.65f,111.26f,40.05f,114.07f,53.17f,123.26f,43.90f,125.97f,56.68f,135.26f,47.78f,137.86f,60.65f,147.13f,51.93f,149.67f,66.43f,165,56.97f,167.76f},
            new float[]{27,52.61f,81.14f,42.59f,83.89f,57.07f,100.60f,47.47f,103.24f,60.64f,113.86f,51.28f,116.43f,64.33f,127.08f,55.14f,129.60f,68.26f,140.24f,59.27f,142.71f,72.48f,153.32f,63.68f,155.73f,78.54f,173.07f,68.91f,175.71f},
            new float[]{26,63.22f,80.62f,53.16f,83.34f,67.82f,102.51f,58.31f,105.08f,71.42f,117.44f,62.43f,119.86f,75.26f,132.30f,66.56f,134.64f,79.70f,147,71.29f,149.27f,84.45f,161.62f,76.01f,163.89f,91.22f,183.73f,82.19f,186.17f},
            new float[]{30,106.44f,107.19f,97.75f,108.56f,107.76f,117.64f,99.22f,118.99f,108.70f,124.90f,100.23f,126.24f,109.80f,132.13f,101.74f,133.40f,110.90f,139.36f,103.25f,140.57f,112.13f,146.57f,104.87f,147.72f,114.28f,157.24f,107.30f,158.34f},
            new float[]{31,115.22f,103.47f,106.37f,104.48f,115.86f,114.43f,107.62f,115.37f,116.43f,122.02f,108.51f,122.93f,117.22f,129.59f,109.65f,130.45f,118.01f,137.16f,110.80f,137.98f,118.91f,144.71f,112,145.50f,120.44f,155.92f,114.08f,156.65f},
            new float[]{32,123.92f,100.39f,115.41f,100.89f,123.82f,111.90f,115.90f,112.37f,124.09f,119.86f,116.36f,120.32f,124.63f,127.81f,117.19f,128.25f,125.17f,135.76f,118.02f,136.18f,125.89f,143.69f,118.93f,144.10f,127.28f,155.49f,120.33f,155.90f},
            new float[]{33,133.40f,97.45f,124.32f,97.52f,132.68f,109.57f,124.01f,109.63f,132.58f,117.97f,124.07f,118.02f,132.83f,126.36f,124.64f,126.41f,133.07f,134.75f,125.22f,134.80f,133.45f,143.14f,125.92f,143.19f,134,155.64f,127.18f,155.69f},
            new float[]{34,144.98f,94.77f,133.93f,94.39f,143.79f,107.43f,133.01f,107.07f,142.97f,116.20f,132.63f,115.85f,142.67f,124.98f,132.88f,124.65f,142.38f,133.76f,133.14f,133.45f,142.32f,142.55f,133.51f,142.25f,142.71f,155.69f,133.91f,155.39f},
            new float[]{33,155.02f,96.94f,145.07f,96.19f,153.31f,109.39f,143.75f,108.68f,152.15f,118.02f,143.04f,117.34f,151.62f,126.69f,142.75f,126.03f,151.10f,135.37f,142.45f,134.72f,150.76f,144.06f,142.48f,143.44f,150.52f,157.04f,142.69f,156.45f},
            new float[]{32,165.25f,99.50f,155.05f,98.35f,163.01f,111.76f,153.21f,110.65f,161.37f,120.24f,152.19f,119.20f,160.55f,128.81f,151.67f,127.81f,159.72f,137.38f,151.14f,136.41f,159.11f,145.98f,150.88f,145.05f,158.45f,158.83f,150.48f,157.93f},
            new float[]{31,175.19f,101.91f,165.30f,100.43f,172.52f,114.18f,162.91f,112.74f,170.73f,122.68f,161.38f,121.29f,169.70f,131.30f,160.55f,129.93f,168.68f,139.92f,159.72f,138.58f,167.86f,148.57f,159.19f,147.27f,166.62f,161.47f,158.38f,160.24f},
            new float[]{30,184.94f,105.19f,175.06f,103.40f,182.06f,117.28f,172.30f,115.52f,180,125.65f,170.69f,123.96f,178.65f,134.14f,169.67f,132.51f,177.30f,142.63f,168.65f,141.07f,176.10f,151.15f,167.89f,149.67f,174.34f,163.87f,166.53f,162.45f},
            new float[]{29,195.04f,108.24f,184.93f,106.08f,191.76f,120.41f,181.90f,118.31f,189.42f,128.82f,179.93f,126.80f,187.59f,137.34f,178.56f,135.41f,185.76f,145.86f,177.19f,144.03f,184.36f,154.47f,176.03f,152.69f,182.34f,167.33f,174.12f,165.58f},
            new float[]{28,205.01f,111.48f,195.10f,108.95f,201.23f,123.78f,191.61f,121.32f,198.66f,132.31f,189.30f,129.92f,196.45f,140.93f,187.43f,138.62f,194.24f,149.55f,185.56f,147.33f,192.47f,158.28f,184.25f,156.18f,189.75f,171.29f,182.01f,169.32f},
            new float[]{27,214.36f,115.89f,204.80f,113,210.09f,128.10f,200.84f,125.31f,207.21f,136.58f,198.36f,133.91f,204.54f,145.12f,196.14f,142.59f,201.94f,153.68f,193.92f,151.26f,199.82f,162.39f,192.24f,160.10f,196.42f,175.32f,189.31f,173.17f},
            new float[]{26,224.36f,120.73f,214.22f,117.13f,219.29f,132.90f,209.69f,129.49f,216.04f,141.41f,206.83f,138.15f,213.06f,150.02f,204.11f,146.85f,210.08f,158.63f,201.58f,155.62f,207.27f,167.30f,199.41f,164.51f,203.26f,180.32f,195.74f,177.65f}
        };
        static readonly float[] Sections=new float[]{-139.63f,23.43f,24.38f,-139,17.75f,26.22f,-138,8.85f,29.14f,-136,8.30f,34.98f,-133,7.48f,39.15f,-130,6.66f,42.67f,-127.31f,5.92f,45.63f,-124,5.01f,44.71f,-118.21f,3.43f,43.09f,-112.42f,1.84f,41.47f,-106.63f,0.25f,39.85f,-100.84f,-1.33f,38.32f,-95.05f,-2.92f,37.04f,-89.26f,-4.51f,35.75f,-83.47f,-6.05f,34.47f,-77.68f,-6.87f,33.19f,-71.89f,-7.69f,31.91f,-66.10f,-8.51f,30.62f,-60.31f,-9.33f,29.27f,-54.52f,-10.15f,27.86f,-48.73f,-11.01f,27.01f,-42.94f,-11.87f,26.16f,-37.15f,-12.73f,25.32f,-31.36f,-13.59f,24.54f,-25.57f,-14.45f,24.01f,-19.78f,-15.31f,23.49f,-13.99f,-16.17f,22.96f,-8.20f,-16.52f,22.43f,-2.41f,-16.82f,21.90f,3.38f,-17.12f,21.38f,9.17f,-17.42f,21.06f,14.96f,-17.72f,20.94f,20.75f,-18.02f,20.81f,26.54f,-18.11f,20.69f,32.33f,-18.17f,20.57f,38.12f,-18.23f,20.45f,43.91f,-18.29f,20.48f,49.70f,-18.35f,20.61f,55.49f,-18.41f,20.73f,61.28f,-18.05f,20.91f,67.07f,-17.63f,21.17f,72.86f,-17.21f,21.42f,78.65f,-16.79f,21.70f,84.44f,-16.38f,22.25f,90.23f,-15.74f,22.81f,96.02f,-15.03f,23.36f,101.81f,-14.32f,23.92f,107.60f,-13.61f,24.48f,113.39f,-12.81f,25.03f,119.18f,-11.96f,25.79f,124.97f,-11.11f,26.62f,130.76f,-10.26f,27.46f,136.55f,-8.92f,28.30f,142.34f,-7.47f,29.14f,148.13f,-6.03f,29.72f,153.92f,-4.59f,30.12f,159.71f,-3.06f,30.52f,165.50f,-1.51f,30.92f,171.29f,0.04f,31.62f,175.30f,1.13f,32.24f,180,3.88f,32.97f,183.42f,5.89f,33.49f,187,7.99f,33.30f,190.20f,9.90f,33.13f,193.20f,11.68f,32.23f,196.28f,14.21f,31.31f,198,15.71f,30.17f,199.50f,18.07f,29.16f,200.90f,21.48f,26.78f,201.44f,23.45f,23.70f};
        static readonly float[][] PavilionWay={
            new float[]{-171.23f,283.52f,-164.77f,311.29f,-163.10f,315.53f,-161.05f,318.09f,-158.92f,319.87f,-156.59f,320.82f,-154.47f,321.07f},
            new float[]{65.57f,247.90f,69.17f,262.90f,63.85f,276.90f,62.60f,283.30f}
        };


        // Preserve the two established destinations. Each new building
        // retains its own local anchor, streaming radius and footprint.
        sealed class Address:Mark
        {
            internal readonly int Index;
            internal readonly Vector3 Offset;
            internal readonly SurveyMark Shape;
            internal Address(int k,string id,string name,double lat,double lon,float x,float z,float radius,float height)
                :base(id,name,lat,lon,radius,height,67)
            {
                Index=k;Offset=Pt(x,z);
                var rim=Parcel[k].Rim;
                var cm=new short[Parcel[k].End[0]];
                for(int i=0;i<cm.Length;i+=2){
                    var v=Rotate(At(rim,i)-Offset,Angle);
                    cm[i]=(short)Mathf.RoundToInt(v.x*100);
                    cm[i+1]=(short)Mathf.RoundToInt(v.z*100);
                }
                // This unregistered survey shape lets concave edges use the
                // existing street- and parcel-intersection code.
                Shape=new SurveyMark(id,name,"Singapore",lat,lon,radius,height,1,Skin.Curtain,0,0,0,0,cm,new int[0]);
            }
            public override bool Contains(Vector2 p)=>Shape.Contains(p);
        }
        internal static readonly Mark Hotel=new Address(0,"Sands","Marina Bay Sands",1.28340,103.86065,0,0,206,207);
        internal static readonly Mark Museum=new Address(1,"ArtScience","ArtScience Museum",1.28614,103.85923,218.774f,264.354f,61,60);
        internal static readonly Mark Expo=new Address(2,"SandsExpo","Sands Expo and Convention Centre",1.28227674,103.85843706,-211.094f,177.647f,142,36);
        internal static readonly Mark Casino=new Address(3,"SandsCasino","Marina Bay Sands Casino",1.28394519,103.85956690,8.757f,134.521f,109,35);
        internal static readonly Mark Theatre=new Address(4,"SandsTheatre","Sands Theatre",1.28516135,103.86010204,156.482f,132.598f,101,34);
        internal static readonly Mark Galleria=new Address(5,"SandsShoppes","The Shoppes at Marina Bay Sands",1.28401720,103.85895169,-10.595f,200.604f,304,26);
        internal static readonly Mark Crystal=new Address(6,"BayCrystal","Crystal Pavilion North",1.28514765,103.85856583,88.353f,289.203f,50,22);
        internal static readonly Mark Dome=new Address(7,"AppleBay","Apple Marina Bay Sands",1.28333063,103.85757125,-140.83f,312.034f,47,19);
        internal static SurveyMark Footprint(Mark site)=>(site as Address)?.Shape;
        internal static bool Owns(Mark site)=>site is Address;
        internal static void Build(Batch target,Vector3 location,Mark site,bool far,Batch glazing=null)
        {
            var a=(Address)site;
            var s=new SingaporeBay(target,location-Rotate(a.Offset,a.Angle),a.Angle,!far);
            switch(a.Index){
                case 0:s.Towers();s.Park();break;
                case 1:s.MuseumShell();break;
                case 2:case 3:case 4:s.Hall(a.Index);break;
                case 5:s.Arcade();break;
                case 6:s.NorthPavilion();break;
                case 7:s.Island(far?null:glazing);break;
            }
        }
    }
}
