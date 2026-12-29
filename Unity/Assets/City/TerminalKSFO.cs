using UnityEngine;

namespace ReCivil {
    // Original model of SFO's international complex, in metres. Airport plan
    // from OpenStreetMap contributors, ODbL (r14273628, w25373322, w25373323).
    // The control cab and shaft use w554547693 and w462265110 as references.
    public sealed class TerminalKSFO : Form {
        public const double Lat=37.6156753,Lon=-122.3890481;
        const float Axis=107.15f*Mathf.Deg2Rad;
        const float TowerEast=458.95f,TowerNorth=26.32f;
        const int Silver=0xc2cbd0,Edge=0x8e9da6,Ivory=0xe5e6df,Blue=0x688c9e,
            Glazing=0x456b7e,Lens=0x92bac8,DarkGlass=0x223e4e,Graphite=0x354955,
            Frame=0x70848f,Stone=0xabaaa4,Asphalt=0x595f62;
        const int RailGlass=16,WidePane=18,Wash=31,Diffuser=32,Flute=39,Rib=40,Metal=41,Paint=42,Cement=43;
        const int Gallery=44,PassengerHall=47;
        readonly bool near;
        TerminalKSFO(Batch b,Vector3 p,float radians,bool detail):base(b,p,radians+Axis){near=detail;}
        public static void Build(Batch target,Vector3 origin,float radians,bool detail){
            var sf=new TerminalKSFO(target,origin,radians,detail);
            sf.HallBase();
            sf.LongSpan();
            sf.Pier(true);
            sf.Pier(false);
            sf.origin=origin+Rotate(V(TowerEast,0,TowerNorth),radians);
            sf.yaw=radians+1.122f;
            sf.ControlTower();
        }

        // Exclude the three international buildings and the tower shaft. The
        // existing T2 podium and mapped passenger bridges are separate geometry.
        public static bool Covers(float east,float north){
            float dx=east-TowerEast,dz=north-TowerNorth;
            if(dx*dx+dz*dz<110)return true;
            var p=Rotate(V(east,0,north),-Axis);
            if(p.x < -427 || p.x>447 || p.z < -116 || p.z>282)return false;
            return Contains(Hall,p.x,p.z) || Contains(NorthPier,p.x,p.z) || Contains(SouthPier,p.x,p.z);
        }
        static bool Contains(int[] ring,float x,float z){
            bool hit=false;
            for(int i=0,j=ring.Length-2;i<ring.Length;j=i,i+=2){
                float a=ring[i]*.01f,b=ring[i+1]*.01f,c=ring[j]*.01f,d=ring[j+1]*.01f;
                if((b>z)!=(d>z) && x<(c-a)*(z-b)/(d-b)+a)hit=!hit;
            }
            return hit;
        }
        static Vector3 At(int[] plan,int i,float y)=>V(plan[2*i]*.01f,y,plan[2*i+1]*.01f);
        void Skin(Vector3 a,Vector3 b,float lo,float hi,int tint,int style){
            Quad(a+Vector3.up*lo,b+Vector3.up*lo,b+Vector3.up*hi,a+Vector3.up*hi,tint,style,lo);
        }
        void Gain(int first,byte value){
            for(int i=first;i<m.V.Count;i++)if(m.Powered(i))m.SetLamp(i,value);
        }
        // Three lights fit each 6.67 m bay. The horizontal members are
        // already modelled, so use a single pane vertically without shearing
        // a second set of drawn floor lines up the curved bottom chord.
        void WestGlass(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint){
            m.Face(World(a),World(b),World(c),World(d),tint,PassengerHall,6.3f,1.9f,.75f);
        }
        void WindScreen(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int panes=1){
            m.Face(World(a),World(b),World(c),World(d),Lens,RailGlass,panes*1.08f,1.84f);
        }
        void Roof(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int style=Metal){
            if(Vector3.Cross(b-a,d-a).y<0)Quad(d,c,b,a,tint,style);
            else Quad(a,b,c,d,tint,style);
            // Only the translucent insert transmits light. The ribbed metal
            // leaves, frame, gutters and trellises stay on the opaque pass.
            if(style==Diffuser)Gain(m.V.Count-4,84);
        }
        void Tube(Vector3 a,Vector3 b,float r,int colour=Silver,int sides=5){
            Beam(a,b,r,colour,Metal,sides);
        }

        // The hall straddles the access roads. Its concave rear wall follows
        // the central terminal loop. A continuous road slot passes under it.
        void HallBase(){
            const float deck=13.6f,glass=18.05f;
            for(int i=9;i<20;i++){
                var a=At(Hall,i,0);var b=At(Hall,i+1,0);
                Skin(a,b,deck-1.42f,18,Edge,Paint);
                Skin(a,b,18,25.1f,Blue,WidePane);
                Skin(a,b,25.1f,26.2f,Ivory,Metal);
                var u=V(a.x,26.2f,a.z);var v=V(b.x,26.2f,b.z);
                Roof(u,v,V(b.x,26.2f,9),V(a.x,26.2f,9),Silver,Rib);
                if(near){
                    Tube(u,v,.19f,Edge);
                    Tube(V(a.x,deck,a.z),u,.25f,Ivory);
                    for(int k=0;k<2;k++)Tube(a+Vector3.up*(19.7f+k*3.5f),b+Vector3.up*(19.7f+k*3.5f),.11f,Ivory,4);
                }
            }
            for(int s=-1;s<=1;s+=2){
                // Arrival level and high transfer floors either side of the portal.
                float x=s*72.5f;
                Box(84,89,-4,5.7f,Stone,Cement,x,24);
                Box(84.3f,89.4f,5.7f,11.83f,Glazing,WidePane,x,24);
                Box(85.1f,90.1f,11.83f,deck,Edge,Paint,x,24);
                Box(14,97,-4,glass,Silver,Paint,s*114.5f,22.6f);
                // Catwalk links to the domestic terminals remain raised.
                float end=s>0?-113.8f:-94.9f,start=-48;
                float u=s>0?116.22f:-121.75f,z=(end+start)*.5f;
                Box(10.1f,start-end,9.8f,11.12f,Stone,Cement,u,z);
                Box(9.5f,start-end,11.12f,15,Glazing,Gallery,u,z);
                Box(10.44f,start-end,15,15.78f,Silver,Metal,u,z);
                for(int k=0;k<3;k++){
                    float station=start+(end-start)*(.16f+k*.31f);
                    Drum(near?12:6,.83f,.71f,-3,8.32f,Stone,Cement,u,station);
                    Loft(Rect(1.4f,1.3f,8.32f,u,station),Rect(8.17f,2,9.83f,u,station),Stone,Cement);
                }
                // Pier transition, above the vehicle loop.
                float inner=s>0?104:-110,outer=s>0?127.53f:-133.47f;
                float width=Mathf.Abs(outer-inner),mid=(inner+outer)*.5f;
                Box(width,118,deck-1,22.8f,Blue,WidePane,mid,8.81f);
                Loft(Rect(width+.45f,120,22.8f,mid,8.81f),Rect(width-1,115,25.5f,mid,8.81f),Silver,Metal);
                // The arrivals vestibule reaches the back edge of the lower sidewalk.
                Box(74,5.8f,6.38f,7.32f,Edge,Cement,x,71);
                Box(74,5.65f,7.32f,11.84f,Glazing,PassengerHall,x,70.84f);
            }
            // Concave frontage and roadway soffit. The elevated departures
            // deck is supported at both abutments and along the centre line.
            Box(219,100,12.21f,deck,Edge,Metal,0,24);
            Quad(V(-109.5f,12.21f,-26),V(109.5f,12.21f,-26),V(109.5f,12.21f,74),V(-109.5f,12.21f,74),Graphite,Metal);
            for(int i=-2;i<=2;i++){
                float z=20+19*i;
                Drum(near?16:6,1.36f,1.17f,-3,10.4f,Stone,Cement,0,z);
                Loft(Rect(2.3f,2.3f,10.39f,0,z),Rect(8.5f,5.2f,12.22f,0,z),Stone,Cement);
                if(near)for(int s=-1;s<=1;s+=2)Tube(V(0,8.1f,z),V(s*10,12.21f,z),.42f,Silver);
            }
            Frontage();
            for(int s=-1;s<=1;s+=2){
                // Slender edge glazing, independent of the overhanging roof.
                float a=106.72f*s;
                Skin(V(a,0,s>0?75.7f:4),V(a,0,s>0?4:75.7f),deck,32,Blue,WidePane);
            }
            for(int i=0;i<32;i++){
                float x=-106.72f+i*6.67f,u=x+6.67f;
                float top=Bottom(x)+.26f,other=Bottom(u)+.26f;
                WestGlass(V(x,glass,75.7f),V(u,glass,75.7f),V(u,other,75.7f),V(x,top,75.7f),Blue);
                LightShield(x,u,top,other);
                WestGlass(V(u,25.92f,6.51f),V(x,25.92f,6.51f),V(x,top,6.51f),V(u,other,6.51f),Blue);
                if(!near)continue;
                Tube(V(x,26.15f,6.34f),V(x,top,6.34f),.137f,Silver,4);
                Tube(V(x,glass,75.88f),V(x,top,75.88f),.114f,Ivory,4);
                Tube(V(x,top,75.87f),V(u,other,75.87f),.18f,Silver,4);
                if(i%2==0){
                    Tube(V(x,17.8f,79.53f),V(x,23,75.91f),.107f,Frame,4);
                    Tube(V(x,17.8f,79.53f),V(x,17.83f,75.88f),.2f,Frame,4);
                }
            }
            Skin(V(-106.72f,0,74),V(106.72f,0,74),13.6f,glass,DarkGlass,Gallery);
            Box(214,6.02f,17.68f,18.13f,Silver,Metal,0,76.84f);
            if(near){
                for(int j=0;j<6;j++){
                    float x=-83.5f+33.4f*j;
                    Box(10.21f,3.54f,13.61f,17.72f,Glazing,PassengerHall,x,75.58f);
                    for(int k=-2;k<=2;k++)Box(.14f,.36f,13.61f,17.72f,Silver,Metal,x+k*2.38f,77.31f);
                    Box(10.47f,.39f,17.02f,17.51f,0xffe5b5,5,x,77.46f);
                    // Paired sliding leaves sit inside the projecting lobby.
                    for(int s=-1;s<=1;s+=2){
                        float u=x+s*2.38f;
                        m.Face(World(V(u-1.97f,13.68f,77.54f)),World(V(u+1.97f,13.68f,77.54f)),
                            World(V(u+1.97f,16.77f,77.54f)),World(V(u-1.97f,16.77f,77.54f)),DarkGlass,Gallery,3.6f,3.14f);
                        Box(4.08f,.19f,16.76f,16.97f,Frame,Metal,u,77.56f);
                        Box(.105f,.16f,13.66f,16.83f,Silver,Metal,u,77.59f);
                        Box(3.91f,.085f,14.66f,14.79f,Ivory,Paint,u,77.63f);
                    }
                }
                for(int i=0;i<6;i++)Box(213,.19f,19.82f+i*1.97f,19.93f+i*1.97f,Silver,Metal,0,75.94f);
                Inscription();
            }
        }
        // SOM's aluminium light shield has narrow glazed slots. The centre
        // changes to ceramic frit under the bowstring, with a clear band above.
        void LightShield(float x,float u,float top,float other){
            float mid=(x+u)*.5f;
            bool frit=Mathf.Abs(mid)<30;
            float cap=Mathf.Min(30.32f,top-.3f),end=Mathf.Min(30.32f,other-.3f);
            void Panel(float z,float lo,float left,float right,int colour,int surface){
                Quad(V(x,lo,z),V(u,lo,z),V(u,right,z),V(x,left,z),colour,surface);
            }
            // Clerestory behind the outer row leaves its tubular web exposed.
            WestGlass(V(x,top-.3f,71.46f),V(u,other-.3f,71.46f),
                V(u,Crown(u)-.46f,71.46f),V(x,Crown(x)-.46f,71.46f),0x74949e);
            if(frit){
                // The central ceramic frit reads as a diffuse, backlit screen.
                // Its six transoms stay level as the roof rises above it.
                m.Face(World(V(x,18.15f,75.81f)),World(V(u,18.15f,75.81f)),
                    World(V(u,end,75.81f)),World(V(x,cap,75.81f)),0xb2c7cb,PassengerHall,6.3f,20.4f);
                Gain(m.V.Count-4,168);
                return;
            }
            if(!near){
                Panel(75.81f,18.15f,cap,end,0xbac7cb,Wash);
                Gain(m.V.Count-4,91);
                return;
            }
            for(int j=0;j<6;j++){
                float lo=18.16f+j*1.97f;
                float hi=lo+1.69f;
                Panel(75.91f,lo,j==5?cap:hi,j==5?end:hi,j%2==0?0xbac7cb:Silver,Wash);
                Gain(m.V.Count-4,91);
            }
        }

        // SOM's three-part silhouette. A shallow centre bow and two deeper
        // double cantilevers share their pin heights. Straight tube segments
        // track quadratic chords and leave the voids between them open.
        static float Crown(float x){
            float u=Mathf.Abs(x);
            if(u<=30)return 34.9f+4.65f*(1-u*u/900);
            float q=(u-30)/101.1f;
            return 34.9f+34.25f*q*(1-q)-2.24f*q;
        }
        static float Bottom(float x){
            float u=Mathf.Abs(x);
            if(u<=30)return 33.59f-1.45f*(1-u*u/900);
            float q=(u-30)/101.1f;
            return 33.59f-13.11f*q*(1-q)-1.82f*q;
        }
        static float Slot(float x){
            float t=Mathf.Min(1,Mathf.Abs(x)/30);
            return .46f+4.3f*(1-t*t);
        }
        void LongSpan(){
            int wing=near?14:5,centre=near?10:4,n=wing*2+centre;
            // Preserve the 14.4 m trellis and the pin locations at both LODs.
            int solid=near?12:4;
            float Wing(int j)=>j<=solid?30+86.7f*j/solid:116.7f+14.4f*(j-solid)/(wing-solid);
            float X(int i)=>i<=wing?-Wing(wing-i):i<=wing+centre?-30+(i-wing)*60f/centre:Wing(i-wing-centre);
            const float pitch=15.84f;
            for(int row=0;row<5;row++){
                float z=12.22f+row*pitch;
                void Chord(Vector3 a,Vector3 b,float radius,int colour,int sides){
                    // Indirect light reaches the outer truss over the curb.
                    int first=m.V.Count;
                    Beam(a,b,radius,colour,row==4?Wash:Metal,sides);
                    if(row==4)Gain(first,93);
                }
                for(int j=0;j<n;j++){
                    float x=X(j),u=X(j+1),a=Crown(x),b=Crown(u);
                    float w=Slot(x),v=Slot(u);
                    bool tip=Mathf.Abs(x+u)>233.4f;
                    // Continuous outer wings turn into an open trellis at both ends.
                    if(!tip){
                        for(int s=-1;s<=1;s+=2){
                            var aa=V(x,a,z+s*w);var bb=V(u,b,z+s*v);
                            var cc=V(u,b-.15f,z+s*pitch*.5f);var dd=V(x,a-.15f,z+s*pitch*.5f);
                            Roof(aa,bb,cc,dd,Ivory,Rib);
                            if(near){
                                var d=Vector3.down*.22f;
                                // SOM's indirect uplighting is visible from the
                                // entrance and through the truss zone.
                                if(s>0)Quad(aa+d,bb+d,cc+d,dd+d,0xe9e7dc,Wash);
                                else Quad(dd+d,cc+d,bb+d,aa+d,0xe9e7dc,Wash);
                                Gain(m.V.Count-4,112);
                            }
                        }
                        var start=V(x,a+.13f,z);var end=V(u,b+.13f,z);
                        float h=Mathf.Abs(x)<30?1.14f:.18f,k=Mathf.Abs(u)<30?1.14f:.18f;
                        var ridge=start+Vector3.up*h;var next=end+Vector3.up*k;
                        for(int s=-1;s<=1;s+=2){
                            var eave=V(x,a,z+s*w);var other=V(u,b,z+s*v);
                            Roof(ridge,next,other,eave,0x8bb4c2,Diffuser);
                            if(Mathf.Abs(x+u)<=60)Gain(m.V.Count-4,143);
                            if(!near || Mathf.Abs(x+u)>60)continue;
                            // Sloping glazing bars trace each pointed skylight.
                            var lift=Vector3.up*.065f;
                            var lip=V(0,0,s*.155f);
                            Roof(eave+lift,other+lift,other+lift+lip,eave+lift+lip,Silver);
                            var along=V(.115f,0,0);
                            Roof(ridge+lift-along,ridge+lift+along,eave+lift+along,eave+lift-along,Ivory);
                        }
                        if(near){
                            var rim=V(0,.042f,.107f);var farRim=V(0,.042f,-.107f);
                            Roof(ridge+rim,next+rim,next+farRim,ridge+farRim,Silver);
                        }
                    }else{
                        int count=6;
                        for(int k=0;k<count;k++){
                            float t=(k+.5f)/count,xx=Mathf.Lerp(x,u,t),y=Mathf.Lerp(a,b,t);
                            float half=near?.21f:.33f;
                            var p=V(xx-half,y,z-pitch*.5f);var q=V(xx+half,y,z-pitch*.5f);
                            var span=V(0,0,pitch);
                            Roof(p,q,q+span,p+span,Ivory);
                            var drop=V(0,.33f,0);
                            Quad(p-drop,q-drop,q+span-drop,p+span-drop,Silver,Metal);
                            if(!near)continue;
                            Quad(p+span,p,p-drop,p+span-drop,Edge,Metal);
                            Quad(q,q+span,q+span-drop,q-drop,Edge,Metal);
                        }
                    }
                    if(row==4 || row==0){
                        float side=row==4?1:-1,vv=z+side*pitch*.5f;
                        var p=V(x*side,a-.15f,vv);var q=V(u*side,b-.15f,vv);
                        Quad(p-Vector3.up*.54f,q-Vector3.up*.54f,q,p,Frame,Metal);
                    }
                    var lowA=V(x,Bottom(x),z);var lowB=V(u,Bottom(u),z);
                    if(!near && row!=4 && row!=0)continue;
                    Chord(lowA,lowB,.32f,Ivory,near?7:4);
                    if(near && (row==0 || row==4) && j%2==1){
                        var pin=V(0,0,.56f);
                        Tube(lowA-pin,lowA+pin,.395f,Edge,6);
                    }
                    for(int s=-1;s<=1;s+=2){
                        var p=V(x,a-.43f,z+s*3.72f);var q=V(u,b-.43f,z+s*3.72f);
                        Chord(p,q,.27f,Silver,near?6:3);
                        Tube(j%2==0?p:q,j%2==0?lowB:lowA,.195f,Frame,near?5:3);
                        if(near){
                            Tube(p,lowA,.165f,Silver);
                            if(j%2==0)Tube(p,V(x,a-.36f,z+s*7.88f),.13f,Silver,4);
                            if(j%2==1 && row<4 && s==1)
                                Tube(p,V(x,a-.43f,z+pitch-3.72f),.16f,Edge,4);
                        }
                    }
                }
                if(near)for(int s=-1;s<=1;s+=2){
                    // Close the cantilever with a transverse end member and
                    // a shallow folded edge just beyond the last open louvre.
                    float x=s*131.1f,y=Crown(x);
                    Tube(V(x,y-.4f,z-7.92f),V(x,y-.4f,z+7.92f),.255f,Silver,6);
                    var a=V(x,y-.07f,z-s*7.92f);
                    var b=V(x,y-.07f,z+s*7.92f);
                    Quad(a,b,b-Vector3.up*.43f,a-Vector3.up*.43f,Ivory,Metal);
                }
                // Each outer seat is 48.8 m inboard of its cantilever tip.
                foreach(float x in new[]{-82.3f,-57.91f,57.91f,82.3f}){
                    float h=Bottom(x);
                    Loft(Rect(1.24f,1.16f,12.8f,x,z),Rect(1.72f,1.51f,h-1.16f,x,z),Edge,Metal,false);
                    Loft(Rect(1.8f,1.59f,h-1.16f,x,z),Rect(1.15f,1,h,x,z),Graphite,Metal);
                    if(near){
                        Tube(V(x,h,z-.83f),V(x,h,z+.83f),.48f,Silver,10);
                        for(int s=-1;s<=1;s+=2)Tube(V(x,h,z),V(x+s*3,Crown(x+s*3)-.52f,z+s*3.71f),.19f,Ivory);
                    }
                }
            }
        }
        public static RoadFloor BridgeFloor(Vector2 origin) {
            var deck=new RoadFloor.Deck();
            var form=new TerminalKSFO(null,Vector3.zero,0,true);
            form.Frontage(deck);
            return deck.Graded(origin);
        }
        // The collectors share the bend to the ticket hall. Both start
        // their descent together, then fork towards separate surveyed exits.
        const float UpperDeck=13.52f,LowerDeck=7.32f,Slab=.82f;
        static float RoadWidth(bool upper,float t){
            float u=Mathf.Clamp01(t);
            return Mathf.Lerp(upper?14:10,upper?6:5,u*u*(3-2*u));
        }
        static float Grade(bool upper,float t){
            // Distance along the 48 m radius bend from the curbside tangent.
            // Round off both grade changes over 14 m. The last, steeper part
            // of the upper ramp starts only after the two alignments diverge.
            const float bend=12*Mathf.PI,ease=14;
            float length=bend+(upper?129:74.5f);
            float d=Mathf.Clamp(t<=1?(t-.5f)*bend*2:bend+(t-1)*(length-bend),0,length);
            float run=d<ease?d*d/(2*ease):d-ease*.5f;
            if(d>length-ease)run-=(d-length+ease)*(d-length+ease)/(2*ease);
            float slope=(LowerDeck+.09f)/(bend+74.5f-ease);
            float drop=run*slope;
            if(upper){
                float fork=bend+33;
                float remaining=UpperDeck+.09f-(length-ease)*slope;
                drop+=remaining*Mathf.Max(0,run-fork)/(length-ease-fork);
            }
            return (upper?UpperDeck:LowerDeck)-drop;
        }
        static Vector3 RoadPoint(bool upper,int side,float t,float offset,float lift=0){
            float x,z,dx,dz;
            if(t<=0){
                x=51*(1+t);z=94;dx=1;dz=0;
            }else if(t<=1){
                float a=t*Mathf.PI*.5f;
                dx=Mathf.Cos(a);dz=Mathf.Sin(a);
                x=51+48*dz;z=142-48*dx;
            }else{
                float k=t-1,bow=upper?45:9,run=upper?129:74.5f;
                x=99-bow*k*k*(3-2*k);z=142+run*k;
                float tangent=-6*bow*k*(1-k)/run;
                dz=1/Mathf.Sqrt(1+tangent*tangent);dx=dz*tangent;
            }
            return V(-3.1f+side*(x-offset*dz),Grade(upper,t)+lift,z+offset*dx);
        }
        void Frontage(RoadFloor.Deck deck=null){
            Collector(false,deck);
            Collector(true,deck);
            if(deck==null)RoadSupports();
        }
        void Collector(bool upper,RoadFloor.Deck deck){
            int steps=near?16:8;
            float h=upper?UpperDeck:LowerDeck;
            for(int s=-1;s<=1;s+=2){
                for(int i=-1;i<steps*2;i++){
                    float t=i<0?-1:i/(float)steps,u=(i+1)/(float)steps;
                    float a=RoadWidth(upper,t),b=RoadWidth(upper,u);
                    Vector3 P(float w,float lift=0)=>RoadPoint(upper,s,t,w,lift);
                    Vector3 Q(float w,float lift=0)=>RoadPoint(upper,s,u,w,lift);
                    var left=P(-a);var right=P(a);var nextLeft=Q(-b);var nextRight=Q(b);
                    if(deck!=null){
                        deck.Quad(World(left),World(nextLeft),World(nextRight),World(right));
                        continue;
                    }
                    // The same diagonal is used by RoadFloor on both halves.
                    if(s>0)Quad(left,right,nextRight,nextLeft,Asphalt,Cement);
                    else Quad(left,nextLeft,nextRight,right,Asphalt,Cement);
                    var down=Vector3.down*Slab;
                    if(s>0)Quad(left+down,nextLeft+down,nextRight+down,right+down,Edge,Cement);
                    else Quad(left+down,right+down,nextRight+down,nextLeft+down,Edge,Cement);
                    for(int side=-1;side<=1;side+=2){
                        float c=side*a,d=side*b;
                        // The building side becomes a walkable curb. The
                        // parapet rises again beyond the last loading bay.
                        float Rail(float v)=>side<0?.08f+.59f*Mathf.Clamp01((v-.5f)*8):.67f;
                        var l=P(c,-Slab);var r=Q(d,-Slab);
                        var p=P(c,Rail(t));var q=Q(d,Rail(u));
                        if(side==s)Quad(l,r,q,p,Silver,Cement);
                        else Quad(r,l,p,q,Silver,Cement);
                        if(!near)continue;
                        float f=c-.36f*side,g=d-.36f*side;
                        Roof(p,P(f,Rail(t)),Q(g,Rail(u)),q,side<0 && u<=.5f?0xdcb663:Ivory,Paint);
                        if(side==s)Quad(Q(g),P(f),P(f,Rail(t)),Q(g,Rail(u)),Stone,Cement);
                        else Quad(P(f),Q(g),Q(g,Rail(u)),P(f,Rail(t)),Stone,Cement);
                        float y=side*(a-.93f),w=side*(b-.93f);
                        Roof(P(y-.08f,.028f),Q(w-.08f,.028f),Q(w+.08f,.028f),P(y+.08f,.028f),Ivory,Paint);
                    }
                    if(near){
                        // Interpolate on the actual faces so the lane paint
                        // follows both descending grades and tapered shoulders.
                        int n=i<0?7:1;
                        for(int j=0;j<n;j++)for(int lane=-1;lane<=1;lane++){
                            if((lane!=0 && t>=.625f) || (upper && lane==0 && i<0))continue;
                            float lo=(j+.13f)/n,hi=(j+.7f)/n;
                            Vector3 Stripe(float v,float edge)=>Vector3.Lerp(P(lane*a*.52f+edge,.04f),Q(lane*b*.52f+edge,.04f),v);
                            Roof(Stripe(lo,-.08f),Stripe(hi,-.08f),Stripe(hi,.08f),Stripe(lo,.08f),Ivory,Paint);
                        }
                    }
                    if(u>.625f)continue;
                    // The first half of each bend is level with all six doors.
                    var start=P(-a,.08f);var end=Q(-b,.08f);
                    var back=V(start.x,h+.08f,73.6f);var next=V(end.x,h+.08f,73.6f);
                    Roof(back,next,end,start,Stone,Cement);
                    if(s<0)Quad(back+down,start+down,end+down,next+down,Edge,Cement);
                    else Quad(back+down,next+down,end+down,start+down,Edge,Cement);
                    if(u==.625f){
                        if(s>0)Quad(end+down,next+down,next,end,Edge,Paint);
                        else Quad(next+down,end+down,end,next,Edge,Paint);
                    }
                }
            }
            if(deck==null && upper && near)ShuttleStops();
        }
        void ShuttleStops(){
            // The airport map separates hotel and parking shuttle stops from
            // the through lanes. Crossings end in gaps between the islands.
            const float h=UpperDeck;
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<14;j++){
                    float z=81.41f+j,x=s*16.7f,y=h+.05f;
                    Roof(V(x-2,y,z),V(x+2,y,z),V(x+2,y,z+.45f),V(x-2,y,z+.45f),Ivory,Paint);
                }
            }
            for(int i=-1;i<=1;i++){
                float x=33.4f*i;
                Loft(Rect(28.6f,3.62f,h+.01f,x,94),Rect(28.32f,3.34f,h+.18f,x,94),Ivory,Cement);
                Box(27.96f,3.01f,h+.17f,h+.2f,Stone,Cement,x,94);
                for(int s=-1;s<=1;s+=2){
                    float u=x+5.26f*s;
                    Tube(V(u,h+.2f,94.7f),V(u,h+3.31f,94.7f),.118f,Frame,6);
                    Tube(V(u,h+2.33f,94.7f),V(u,h+3.28f,92.78f),.082f,Silver,4);
                    Box(3.3f,.55f,h+.22f,h+.65f,Frame,Metal,x+s*2.8f,94.19f);
                }
                Box(10.34f,.13f,h+.39f,h+2.92f,Blue,WidePane,x,94.78f);
                Box(12.81f,3.22f,h+3.21f,h+3.47f,Silver,Metal,x,94);
                Box(5.62f,.29f,h+2.58f,h+3.24f,0x214e69,Paint,x,92.63f);
                Box(4.94f,.36f,h+2.68f,h+2.8f,0xffedd1,5,x,92.63f);
            }
        }
        void RoadSupports(){
            // Full-height portal legs stand beyond the edges of the arrivals
            // road. Two shallow transverse girders carry the stacked slabs.
            void Portal(Vector3 a,Vector3 b,float lower,float upper){
                var c=(a+b)*.5f;
                float angle=Mathf.Atan2(b.z-a.z,b.x-a.x);
                float width=(b-a).magnitude+1.36f;
                for(int j=0;j<2;j++){
                    var p=j==0?a:b;
                    Loft(Rect(1.28f,1.36f,-3,p.x,p.z,angle),Rect(1.38f,1.56f,upper-1.14f,p.x,p.z,angle),Stone,Cement,false);
                    float h=j==0?lower:upper;
                    Box(width,1.46f,h-1.21f,h-.5f,Edge,Cement,c.x,c.z,angle);
                }
            }
            Portal(RoadPoint(true,1,-1,-12),RoadPoint(true,1,-1,12),LowerDeck,UpperDeck);
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<=4;i++){
                    float t=i==0?-13f/51:i*.25f;
                    float r=RoadWidth(false,t)+1.96f;
                    Portal(RoadPoint(false,s,t,-r),RoadPoint(false,s,t,r),Grade(false,t),Grade(true,t));
                }
                // At the fork the two decks are no longer concentric. Span
                // both projections before resuming independent hammerheads.
                float split=32.25f/74.5f+1;
                var outer=RoadPoint(false,s,split,0);
                var inner=RoadPoint(true,s,1.25f,0);
                Portal(outer+V(s*7.5f,0,0),V(inner.x-s*7.4f,outer.y,outer.z),outer.y,inner.y);
                for(int i=2;i<=3;i++){
                    var p=RoadPoint(true,s,1+i*.25f,0);
                    float angle=Mathf.Atan2(-s*(i==2?67.5f:50.625f),129);
                    Box(1.66f,1.55f,-3,p.y-1.5f,Stone,Cement,p.x,p.z,angle);
                    Loft(Rect(1.66f,1.55f,p.y-1.51f,p.x,p.z,angle),
                        Rect(8.4f,1.85f,p.y-.68f,p.x,p.z,angle),Edge,Cement);
                }
            }
        }


        // Gate collars, recessed curtain walls and a continuous clerestory
        // run on the two surveyed 45-degree boarding spines. The bridge
        // roots stay on the mapped outline, including all projecting rooms.
        void Pier(bool north){
            var plan=north?NorthPier:SouthPier;
            var triangles=north?NorthPierTop:SouthPierTop;
            int count=plan.Length/2;
            for(int i=0;i<count;i++){
                var a=At(plan,i,0);var b=At(plan,(i+1)%count,0);
                var edge=b-a;
                float len=edge.magnitude;
                var outwards=Vector3.Cross(edge.normalized,Vector3.up);
                if(near){
                    Skin(a,b,-3,5.12f,Stone,Cement);
                    Skin(a,b,5.12f,11.25f,Glazing,WidePane);
                    Skin(a,b,11.25f,12.48f,Silver,Paint);
                    Skin(a,b,12.48f,17.78f,Blue,WidePane);
                    Skin(a,b,17.78f,18.84f,Edge,Metal);
                    if(len>30){
                        var u=edge.normalized;
                        for(int k=-1;k<=1;k+=2){
                            var v=(a+b)*.5f+u*(k*3)+outwards*.12f;
                            Skin(v-u*2.42f,v+u*2.42f,.08f,4.27f,Frame,Metal);
                            v+=outwards*.05f;
                            Skin(v-u*2.14f,v+u*2.14f,.08f,3.81f,Edge,Flute);
                            Skin(v-u*.74f,v+u*.74f,3.94f,4.11f,0xffedca,5);
                        }
                    }
                    if(len>3){
                        for(int j=0;j<2;j++){
                            var upper=Vector3.up*(j==0?11.33f:18.42f);
                            var overhang=outwards*(j==0?.68f:1.28f);
                            Roof(a+upper,b+upper,b+upper+overhang,a+upper+overhang,Ivory);
                            Skin(a+overhang,b+overhang,upper.y-.34f,upper.y,Ivory,Metal);
                        }
                        int n=Mathf.CeilToInt(len/7.6f);
                        for(int j=0;j<n;j++){
                            var p=Vector3.Lerp(a,b,(j+.5f)/n);
                            var foot=p+outwards*.05f+Vector3.up*.22f;
                            var top=p+outwards*.18f+Vector3.up*18.21f;
                            Tube(foot,top,.194f,Silver,4);
                            Tube(p+Vector3.up*15.02f,p+outwards*1.17f+Vector3.up*18.21f,.122f,Ivory,4);
                        }
                    }
                }else{
                    Skin(a,b,-3,6.12f,Stone,Cement);
                    Skin(a,b,6.12f,17.78f,Blue,WidePane);
                    Skin(a,b,17.78f,18.84f,Silver,Metal);
                }
            }
            for(int j=0;j<triangles.Length;j+=3)
                m.Tri(World(At(plan,triangles[j],18.84f)),World(At(plan,triangles[j+1],18.84f)),
                    World(At(plan,triangles[j+2],18.84f)),Silver,Metal);
            // A low barrel roof runs beyond the short cross-gate pavilions.
            float start=143,end=north?482:447;
            float z=north?-116.4f:120.8f;
            yaw+=(north?45:135)*Mathf.Deg2Rad;
            int segments=near?14:6;
            Vector3 Section(float t,float x)=>V(x,19.18f+3.64f*(1-t*t),z+t*18.48f);
            for(int i=0;i<segments;i++){
                float u=2f*i/segments-1,v=2f*(i+1)/segments-1;
                var a=Section(u,start);var b=Section(u,end);var c=Section(v,end);var d=Section(v,start);
                Roof(a,b,c,d,i==segments/2 || i==segments/2-1?Lens:Ivory,i==segments/2 || i==segments/2-1?Diffuser:Rib);
                Quad(V(start,18.82f,a.z),V(start,18.82f,d.z),d,a,Blue,WidePane);
                Quad(V(end,18.82f,c.z),V(end,18.82f,b.z),b,c,Blue,WidePane);
                if(near && i>0)Tube(a,b,.107f,Edge,4);
            }
            for(int s=-1;s<=1;s+=2){
                var a=Section(s,start);var b=Section(s,end);
                if(s>0)Skin(V(a.x,0,a.z),V(b.x,0,b.z),18.84f,a.y,Frame,Paint);
                else Skin(V(b.x,0,b.z),V(a.x,0,a.z),18.84f,a.y,Frame,Paint);
            }
            if(near){
                GateRooms(north,z);
                if(north)GOverlook(z);
                // Align the barrel ribs with the gate bays. Mechanical plant
                // sits between the paired rooms, clear of the skylight spine.
                var stations=north?new[]{166,200,223,247,263,291,326,343,365,390,427,469}
                    :new[]{175,199,220,252,278,300,334,356,379,407,442};
                for(int i=0;i<stations.Length;i++){
                    float x=stations[i];
                    for(int j=0;j<8;j++){
                        var a=Section(j*.25f-1,x);var b=Section((j+1)*.25f-1,x);
                        Tube(a+Vector3.up*.11f,b+Vector3.up*.11f,.139f,Silver,4);
                    }
                    if(i!=1 && i!=4 && i!=6 && i!=9)continue;
                    for(int s=-1;s<=1;s+=2){
                        float v=z+s*11.1f;
                        int fans=(i+s+(north?1:0))%3==0?2:3;
                        float width=2.33f*fans+.6f;
                        Loft(Rect(width+.7f,4.44f,20.22f,x,v),Rect(width,4.02f,23.46f,x,v),Edge,Flute);
                        for(int j=0;j<fans;j++)Drum(9,.98f,.87f,23.46f,23.86f,Graphite,Metal,x+(j-(fans-1)*.5f)*2.33f,v);
                    }
                }
            }
            yaw-=(north?45:135)*Mathf.Deg2Rad;
            // Flared roofs over the security checkpoints at the pier roots.
            float middle=north?146.64f:-155.55f;
            for(int i=0;i<(near?12:4);i++){
                int n=near?12:4;
                float a=-74+144f*i/n,b=-74+144f*(i+1)/n;
                float y=22.62f+2.38f*Mathf.Sin(i*Mathf.PI/n),h=22.62f+2.38f*Mathf.Sin((i+1)*Mathf.PI/n);
                float r=north?17.3f:19;
                Roof(V(middle-r,y,a),V(middle+r,y,a),V(middle+r,h,b),V(middle-r,h,b),Ivory,Rib);
                for(int s=-1;s<=1;s+=2){
                    float v=middle+s*r;
                    var p=V(v,y,a);var q=V(v,h,b);
                    if(s>0)Quad(V(v,18.84f,b),V(v,18.84f,a),p,q,Blue,WidePane);
                    else Quad(V(v,18.84f,a),V(v,18.84f,b),q,p,Blue,WidePane);
                    if(near)Tube(p,q,.19f,Edge);
                }
                if(near){
                    // Transverse standing seams and two glazed daylight strips.
                    Tube(V(middle-r,y+.07f,a),V(middle+r,y+.07f,a),.105f,Silver,4);
                    foreach(int sign in new[]{-1,1}){
                        float x=middle+sign*r*.45f;
                        Roof(V(x-1.56f,y+.06f,a),V(x+1.56f,y+.06f,a),
                            V(x+1.56f,h+.06f,b),V(x-1.56f,h+.06f,b),Lens,Diffuser);
                    }
                }
                if(i==0)Skin(V(middle+r,0,a),V(middle-r,0,a),18.84f,y,Silver,Paint);
                if(i==n-1)Skin(V(middle-r,0,b),V(middle+r,0,b),18.84f,h,Silver,Paint);
            }
        }
        // Local coordinates of the projecting gate-room faces, measured in
        // the two pier frames. Keep the shared bridge attachment walls clear.
        static readonly float[] GRooms={
            122.8f,-147.2f,200,-144.4f,263.2f,-144.4f,342.5f,-144.5f,389.9f,-144.6f,
            469.5f,-144.7f,247.5f,-88.4f,326.5f,-88.5f,390,-88.5f,469.4f,-88.6f};
        static readonly float[] ARooms={
            177,92.2f,252.1f,92.3f,299.8f,92.4f,378.8f,92.6f,442.3f,92.7f,
            141.3f,148.8f,220.4f,149,299.9f,149.1f,378.9f,149.3f,442.4f,149.5f};
        void GateRooms(bool north,float centre){
            var rooms=north?GRooms:ARooms;
            for(int i=0;i<rooms.Length;i+=2){
                float x=rooms[i],front=rooms[i+1],side=front>centre?1:-1;
                float w=north && i==0?10.6f:14.6f;
                // A shallow folded hood and a recessed roof monitor span
                // each bridge pair. The glass band faces the apron.
                float a=front-side*7.4f,b=front+side*1.62f;
                Vector3 P(float u,float y,float z)=>V(x+u*w,y,z);
                var p=P(-.5f,18.92f,a);var q=P(.5f,18.92f,a);
                var r=P(.55f,19.63f,b);var t=P(-.55f,19.63f,b);
                Roof(p,q,r,t,Ivory,Rib);
                var d=V(0,.39f,0);
                if(side>0)Quad(t-d,r-d,r,t,Edge,Metal);
                else Quad(r-d,t-d,t,r,Edge,Metal);
                if(side>0){
                    Quad(p-d,q-d,r-d,t-d,Silver,Metal);
                    Quad(t,p,p-d,t-d,Edge,Metal);
                    Quad(q,r,r-d,q-d,Edge,Metal);
                }else{
                    Quad(t-d,r-d,q-d,p-d,Silver,Metal);
                    Quad(p,t,t-d,p-d,Edge,Metal);
                    Quad(r,q,q-d,r-d,Edge,Metal);
                }
                float mid=front-side*3.6f;
                Box(w*.85f,5.8f,18.8f,19.58f,Frame,Metal,x,mid);
                for(int j=0;j<4;j++){
                    float l=(j-2)*.2f+.01f,h=l+.18f;
                    Roof(P(l,19.62f,mid-2.54f),P(h,19.62f,mid-2.54f),
                        P(h,19.62f,mid+2.54f),P(l,19.62f,mid+2.54f),Lens,Diffuser);
                }
                float v=front+side*.23f;
                Box(w*.83f,.42f,14.32f,17.37f,DarkGlass,WidePane,x,v);
                for(int j=-2;j<=2;j++){
                    float u=j*.198f;
                    Tube(P(u,14.25f,v+side*.23f),P(u,17.66f,v+side*.23f),.115f,Ivory,4);
                }
                Box(w*.89f,.69f,14.02f,14.33f,Silver,Metal,x,v);
                Box(w*.9f,.91f,17.35f,17.66f,Silver,Metal,x,v);
            }
        }
        // The observation terrace occupies the rounded end of G, beyond
        // the skylight. Its curved windscreen follows the apron perimeter.
        void GOverlook(float z){
            const float start=482;
            Vector3 Rim(int i){
                float u=(i-5)*.2f;
                return V(494.9f-2.65f*u*u,18.96f,z+u*13.8f);
            }
            Box(.35f,5.14f,18.87f,21.83f,Frame,Metal,start+.09f,z);
            for(int s=-1;s<=1;s+=2)
                Box(.18f,2.23f,18.95f,21.55f,DarkGlass,Gallery,start+.27f,z+s*1.21f);
            var up=Vector3.up*2.68f;
            for(int i=0;i<10;i++){
                var a=Rim(i);var b=Rim(i+1);
                Roof(a,b,V(start,a.y,b.z),V(start,a.y,a.z),0xb7a58d,Paint);
                WindScreen(b,a,a+up,b+up);
                Tube(a+up,b+up,.11f,Silver,4);
                Tube(a,a+up,.083f,Silver,4);
            }
            for(int s=-1;s<=1;s+=2){
                var a=Rim(s<0?0:10);var b=V(start,a.y,a.z);
                if(s>0)WindScreen(b,a,a+up,b+up,4);
                else WindScreen(a,b,b+up,a+up,4);
                Tube(b+up,a+up,.11f,Silver,4);
                Box(6.6f,2.35f,18.91f,19.49f,Edge,Metal,487.3f,z+s*10.65f);
                Box(6.18f,1.95f,19.47f,19.75f,0x65836e,Paint,487.3f,z+s*10.65f);
                for(int j=0;j<6;j++){
                    float x=484.8f+j,offset=z+s*10.65f+(j%2==0?.27f:-.27f);
                    Drum(6,.47f,.21f,19.69f,20.18f,j%2==0?0x64866e:0x93a071,Paint,x,offset);
                }
                for(int j=0;j<2;j++){
                    float v=z+s*(3.48f+j*3.37f);
                    Box(.72f,2.31f,18.94f,19.38f,Frame,Metal,488,v);
                    Box(1.12f,2.71f,19.36f,19.51f,0xab8052,Paint,488,v);
                    Box(.15f,2.71f,19.49f,20.04f,0x976a49,Paint,487.57f,v);
                }
            }
        }

        // A concave waist opens into two flared cheeks. The recessed glass
        // slot faces the terminal loop. The cab is offset toward the runway.
        void ControlTower(){
            const float baseY=17.3f,top=60;
            int around=near?42:18,stacks=near?20:7;
            float Radius(float t)=>4.43f+5.56f*(t-.17f)*(t-.17f)+1.66f*t*t*t;
            Vector3 Shell(float t,float u){
                float r=Radius(t),a=(.304f+.048f*t)+(2*Mathf.PI-.608f-.096f*t)*u;
                float offset=-.24f*t-.61f*t*t;
                return V(-r*Mathf.Sin(a),baseY+(top-baseY)*t,r*Mathf.Cos(a)+offset);
            }
            Vector3 GlassAt(float t,int s){
                float r=Radius(t);
                return V(s*r*(.227f+.092f*t),baseY+(top-baseY)*t,
                    r*(.77f-.18f*t)-.17f*t);
            }
            for(int j=0;j<stacks;j++){
                float t=j/(float)stacks,b=(j+1)/(float)stacks;
                for(int i=0;i<around;i++){
                    float u=i/(float)around,v=(i+1)/(float)around;
                    var a=Shell(t,u);var c=Shell(t,v);var p=Shell(b,u);var q=Shell(b,v);
                    bool vent=near && j>=14 && j<19 && (i==4 || i==8 || i==33 || i==37);
                    Quad(c,a,p,q,vent?Graphite:(i%7==0?0xbac3c7:Silver),vent?Flute:Paint);
                    if(near && j%2==1){
                        var h=Vector3.up*.052f;
                        var off=V((a.x+c.x)*.001f,0,(a.z+c.z)*.001f);
                        Quad(c+off,a+off,a+off+h,c+off+h,Frame,Metal);
                    }
                }
                var left=GlassAt(t,-1);var right=GlassAt(t,1);
                var upLeft=GlassAt(b,-1);var upRight=GlassAt(b,1);
                // The recessed west band is backlit blue. It has a single
                // central mullion and a continuous glow, without office floors.
                m.Face(World(left),World(right),World(upRight),World(upLeft),
                    0xa2d7f2,Diffuser,1,1,.8f);
                Gain(m.V.Count-4,(byte)(172+69*Mathf.Sin(Mathf.PI*(t+b)*.5f)));
                Quad(Shell(t,0),left,upLeft,Shell(b,0),Frame,Flute);
                Quad(right,Shell(t,1),Shell(b,1),upRight,Frame,Flute);
                if(near){
                    Tube(left,upLeft,.071f,Ivory,4);Tube(right,upRight,.071f,Ivory,4);
                    Tube((left+right)*.5f,(upLeft+upRight)*.5f,.052f,Graphite,4);
                }
            }
            if(near)for(int j=0;j<=32;j++){
                float t=j/32f;
                var reveal=V(0,0,.034f);
                Tube(GlassAt(t,-1)+reveal,GlassAt(t,1)+reveal,.042f,Graphite,4);
            }
            // Close the rim around the narrow recessed curtain-wall notch.
            var hub=V(0,top,-2);
            void Cap(Vector3 a,Vector3 b)=>m.Tri(World(hub),World(a),World(b),Frame,Metal);
            for(int i=0;i<around;i++)Cap(Shell(1,(i+1f)/around),Shell(1,i/(float)around));
            Cap(Shell(1,0),GlassAt(1,-1));Cap(GlassAt(1,-1),GlassAt(1,1));Cap(GlassAt(1,1),Shell(1,1));
            float rear=-3.04f;
            int n=near?36:16;
            Drum(n,6.31f,6.55f,60,60.59f,Graphite,Metal,0,rear);
            int cab=m.V.Count;
            Drum(n,6.55f,7.76f,60.59f,65.11f,DarkGlass,Gallery,0,rear);
            Gain(cab,51);
            Drum(n,7.81f,7.95f,65.11f,66.91f,Silver,Paint,0,rear);
            Drum(n,7.95f,7.11f,66.91f,67.36f,Ivory,Metal,0,rear);
            for(int i=0;i<(near?18:8);i++){
                float a=2*Mathf.PI*i/(near?18:8);
                Vector3 Point(float radius,float y)=>Polar(radius,y,a)+V(0,0,rear);
                Tube(Point(6.59f,60.55f),Point(7.82f,65.2f),near?.094f:.132f,Graphite,4);
                if(near && i%2==0){
                    float h=i%3==0?70.58f:69.19f;
                    Tube(Point(6.43f,67.33f),Point(6.43f,h),.062f,Frame,5);
                    if(i%3==0)Tube(Point(6.43f,h-.13f),Point(6.43f,h+.12f),.127f,0xc63f34,6);
                }
            }
            Drum(near?18:8,1.35f,1.11f,67.36f,68.21f,Edge,Metal,0,rear);
        }
        // Thin, raised, individually drawn strokes on the west curtain wall.
        void Inscription(){
            const string title="SAN FRANCISCO INTERNATIONAL";
            string Glyph(char c){
                switch(c){
                    case 'S':return "988919080615849391801001";
                    case 'A':return "005990 2373";
                    case 'N':return "00099099";
                    case 'F':return "000999 0575";
                    case 'R':return "00097998968404 4490";
                    case 'C':return "9889190801108091";
                    case 'I':return "3070 5059 3979";
                    case 'O':return "190801108091988919";
                    case 'T':return "0999 5950";
                    case 'E':return "99090090 0474";
                    case 'L':return "090090";
                    default:return "";
                }
            }
            for(int i=0;i<title.Length;i++){
                float x=(title.Length*.5f-i)*3.32f;
                foreach(string part in Glyph(title[i]).Split(' ')){
                    Vector3 P(int j)=>V(x-(part[j]-'0')*.229f,23.47f+(part[j+1]-'0')*.31f,76.43f);
                    for(int j=0;j+3<part.Length;j+=2){
                        var a=P(j);var b=P(j+2);
                        var axis=(b-a).normalized;
                        if(axis.sqrMagnitude<.1f)continue;
                        var n=V(-axis.y,axis.x,0)*.153f;
                        a-=axis*.076f;b+=axis*.076f;
                        Quad(a-n,b-n,b+n,a+n,DarkGlass,42);
                    }
                }
            }
        }
        // International Terminal Main Hall (r14273628). Centimetres in the hall frame.
        static readonly int[] Hall={
            13582, 9183, 13585, 8481, 12756, 8475, 12769, -5050, 12142, -5045, 12145, -11377, 11108, -11381, 11101,
            -5027, 10402, -5021, 10404, -5115, 8032, -4122, 5186, -3306, 3339, -2914, 1528, -2711, -333, -2639, -2081,
            -2707, -3845, -2895, -5620, -3258, -7161, -3672, -8643, -4167, -10986, -5181, -10986, -5045, -11720,
            -5049, -11719, -9455, -12703, -9455, -12694, -5051, -13352, -5047, -13346, 7248, -13093, 7253, -13084,
            7690, -12897, 7685, -12885, 8979, -11734, 8979, -11749, 7236, -11049, 7230, -11044, 7688, 4813, 7661,
            10660, 7720, 10665, 8482, 10748, 8478, 10745, 9180
        };
        // International Boarding Area G (w25373322). Centimetres in the hall frame.
        static readonly int[] NorthPier={
            41772, 28011, 42083, 27695, 42745, 27334, 43348, 26845, 43823, 26248, 44192, 25611, 44512, 25292, 43639,
            24431, 44032, 23567, 43308, 22849, 42825, 22370, 42204, 23001, 37739, 18539, 38351, 17911, 37866, 17422,
            37231, 16791, 36604, 17403, 34383, 15190, 35007, 14568, 34020, 13575, 33872, 13432, 33247, 14054, 28773,
            9595, 29385, 8967, 29231, 8805, 28265, 7847, 27626, 8453, 24297, 5127, 24909, 4498, 24238, 3816, 23789,
            3379, 23164, 4000, 18688, -468, 19519, -1300, 18811, -2003, 18674, -2139, 17852, -1309, 17434, -1714,
            17122, -1607, 17087, -1722, 17702, -1933, 17733, -1900, 18719, -2875, 18293, -3308, 17976, -3011, 17760,
            -3238, 16608, -3238, 16637, -7622, 12800, -7610, 12752, 8480, 16039, 8449, 16868, 6760, 17269, 5516,
            17474, 5568, 18379, 4671, 23791, 10065, 23185, 10681, 23900, 11403, 24318, 11807, 24926, 11201, 29390,
            15663, 28782, 16269, 29905, 17399, 30523, 16789, 33876, 20129, 33259, 20738, 33877, 21353, 34394, 21874,
            35024, 21271, 39489, 25733, 38871, 26342, 40049, 27517, 40909, 27147
        };
        static readonly int[] NorthPierTop={
            0, 1, 72, 1, 2, 72, 2, 3, 72, 3, 4, 7, 3, 7, 72, 4, 5, 7, 5, 6, 7, 7, 8, 9, 7, 9, 11, 7, 11, 72, 9, 10,
            11, 11, 12, 68, 11, 68, 69, 11, 69, 72, 12, 13, 14, 12, 14, 16, 12, 16, 64, 12, 64, 68, 14, 15, 16, 16,
            17, 64, 17, 18, 19, 17, 19, 21, 17, 21, 63, 17, 63, 64, 19, 20, 21, 21, 22, 60, 21, 60, 63, 22, 23, 24,
            22, 24, 26, 22, 26, 59, 22, 59, 60, 24, 25, 26, 26, 27, 55, 26, 55, 59, 27, 28, 29, 27, 29, 31, 27, 31,
            54, 27, 54, 55, 29, 30, 31, 31, 32, 54, 32, 33, 34, 32, 34, 36, 32, 36, 38, 32, 38, 54, 34, 35, 36, 36,
            37, 38, 38, 39, 49, 38, 49, 52, 38, 52, 54, 39, 40, 46, 39, 46, 48, 39, 48, 49, 40, 41, 44, 40, 44, 45,
            40, 45, 46, 41, 42, 44, 42, 43, 44, 46, 47, 48, 49, 50, 51, 49, 51, 52, 52, 53, 54, 55, 56, 57, 55, 57,
            59, 57, 58, 59, 60, 61, 62, 60, 62, 63, 64, 65, 66, 64, 66, 68, 66, 67, 68, 69, 70, 71, 69, 71, 72
        };
        // International Boarding Area A (w25373323). Centimetres in the hall frame.
        static readonly int[] SouthPier={
            -38412, 25284, -37264, 24155, -37913, 23508, -34539, 20164, -33902, 20805, -32773, 19682, -33387, 19013,
            -28936, 14584, -28298, 15224, -27768, 14705, -27169, 14102, -27806, 13461, -25613, 11277, -25548, 11215,
            -24911, 11856, -23798, 10748, -24435, 10108, -22503, 8162, -21866, 8802, -18444, 5412, -18243, 5622,
            -17880, 5510, -17498, 6711, -17004, 7804, -13344, 7794, -13351, -5045, -13305, -7644, -17828, -7650,
            -17841, -1859, -18357, -1428, -19331, -447, -19955, -1081, -21052, 11, -20430, 636, -24928, 5121, -25552,
            4487, -25691, 4614, -26675, 5598, -26050, 6232, -30564, 10733, -31188, 10099, -32165, 11070, -32295,
            11194, -31657, 11834, -36109, 16264, -36164, 16323, -36792, 15679, -37921, 16802, -37284, 17443, -37310,
            17493, -40648, 20783, -41283, 20152, -42428, 21291, -41781, 21928, -41823, 21962, -41594, 22195, -41144,
            22977, -40650, 23557, -40038, 24049, -39354, 24434, -39095, 24699, -39046, 24653
        };
        static readonly int[] SouthPierTop={
            0, 1, 2, 0, 2, 61, 2, 3, 49, 2, 49, 50, 2, 50, 57, 2, 57, 58, 2, 58, 59, 2, 59, 61, 3, 4, 5, 3, 5, 6, 3,
            6, 45, 3, 45, 48, 3, 48, 49, 6, 7, 44, 6, 44, 45, 7, 8, 9, 7, 9, 11, 7, 11, 43, 7, 43, 44, 9, 10, 11, 11,
            12, 39, 11, 39, 43, 12, 13, 38, 12, 38, 39, 13, 14, 15, 13, 15, 16, 13, 16, 38, 16, 17, 38, 17, 18, 19,
            17, 19, 34, 17, 34, 38, 19, 20, 21, 19, 21, 30, 19, 30, 33, 19, 33, 34, 21, 22, 24, 21, 24, 28, 21, 28,
            29, 21, 29, 30, 22, 23, 24, 24, 25, 28, 25, 26, 27, 25, 27, 28, 30, 31, 33, 31, 32, 33, 34, 35, 36, 34,
            36, 38, 36, 37, 38, 39, 40, 41, 39, 41, 43, 41, 42, 43, 45, 46, 47, 45, 47, 48, 50, 51, 53, 50, 53, 55,
            50, 55, 56, 50, 56, 57, 51, 52, 53, 53, 54, 55, 59, 60, 61
        };
    }
}
