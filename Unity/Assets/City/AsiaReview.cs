using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // The lower ring and its roof use the original east/north survey. Local
        // structural grids are introduced only after drawing that foundation.
        private bool BuildAsiaReview(SurveyMark b){
            float saved=yaw,savedSeed=m.Seed;
            try {
                // Stable curtain-wall variation even when a batch is rebuilt in a
                // different order. Leave the surrounding batch state untouched.
                m.Seed=(int)(b.Lon*10000)%4000;
                switch(b.Id){
                    case "HKMusea":KowloonMusea();break;
                    case "HKTimes":CausewayTimes();break;
                    case "JPOmokado":Omokado();break;
                    case "OSM151481757":AsiaShiodome(b);break;
                    case "OSM151481755":AsiaDentsu(b);break;
                    case "OSM1158726591":AsiaStation(b);break;
                    case "OSM145394391":AsiaJapanPost(b);break;
                    case "SHAppleJingan":JinganApple();break;
                    case "OSM322358860":AsiaBunkyo(b);break;
                    case "OSM44414539":AsiaLibrary(b);break;
                    case "OSM155988210":AsiaCentennial(b);break;
                    case "OSM699163979":AsiaCourt(b);break;
                    case "OSM699163978":AsiaChambers(b);break;
                    case "OSM383731055":AsiaAgora(b);break;
                    case "OSM1010525370":AsiaFubon(b);break;
                    case "OSM383731054":AsiaNanshan(b);break;
                    default:return false;
                }
                return true;
            } finally {yaw=saved;m.Seed=savedSeed;}
        }

        const int AsAlloy=0xb5c2c3,AsPearl=0xdbddd5,AsRecess=0x344752,AsSlate=0x52636c;
        void AsiaCap(SurveyMark b,float h,int tone){
            for(int i=0;i<b.Cap.Length;i+=3)
                m.Tri(World(Batch.P(b.Plan[b.Cap[i]],h)),World(Batch.P(b.Plan[b.Cap[i+1]],h)),
                      World(Batch.P(b.Plan[b.Cap[i+2]],h)),tone);
        }
        // The facade shader has a nominal 3.9 m curtain-wall pitch.
        void AsiaPane(Vector3 a,Vector3 z,Vector3 c,Vector3 d,int paint,int levels){
            m.Face(World(a),World(z),World(c),World(d),paint,3,-1,levels*3.9f);
        }
        void AsiaPlinth(SurveyMark b,float top,int wall,int roof,int levels=1){
            float seam=top-Mathf.Min(.35f,top*.28f);
            for(int i=0;i<b.Plan.Length;i++){
                var a=Batch.P(b.Plan[i],0);
                var z=Batch.P(b.Plan[(i+1)%b.Plan.Length],0);
                var up=Vector3.up;
                Quad(a-2*up,z-2*up,z,a,AsSlate);
                if(top<1)Quad(a,z,z+seam*up,a+seam*up,wall);
                else AsiaPane(a,z,z+seam*up,a+seam*up,wall,levels);
                Quad(a+seam*up,z+seam*up,z+top*up,a+top*up,AsAlloy);
                if(far||top<2)continue;
                int count=Mathf.FloorToInt((z-a).magnitude/4.2f);
                for(int j=0;j<count;j++){
                    var p=Vector3.Lerp(a,z,(j+.5f)/count);
                    Beam(p,p+seam*up,.16f,AsAlloy,0,4);
                }
            }
            AsiaCap(b,top,roof);
        }
        // A folded metal sill with a projecting lip, laid along a clockwise edge.
        void AsiaSill(Vector3 a,Vector3 b,float depth,float thickness,int colour){
            var outwards=Vector3.Cross(b-a,Vector3.up).normalized*depth;
            var x=a+outwards;var z=b+outwards;
            var up=Vector3.up*thickness;
            Quad(x,z,z+up,x+up,colour);
            Quad(a+up,x+up,z+up,b+up,colour);
            if(!far)Quad(b,z,x,a,AsSlate);
        }
        static Vector3 AsiaY(Vector3 p,float y){p.y=y;return p;}
        // Keep the glazing continuous between major changes of section. Coarse
        // meshes retain the building outline and its primary divisions.
        void AsiaCurtain(Vector3 a,Vector3 z,Vector3 c,Vector3 d,int paint,int levels,
                         int metal,float pitch,float rib,float lip,int step=1){
            AsiaPane(a,z,c,d,paint,levels);
            if(far)return;
            int n=Mathf.Max(1,Mathf.RoundToInt((z-a).magnitude/pitch));
            for(int i=0;i<n;i++)
                Beam(Vector3.Lerp(a,z,(float)i/n),Vector3.Lerp(d,c,(float)i/n)-Vector3.up*.035f,rib,metal,0,4);
            if(lip<=0)return;
            for(int i=step;i<levels;i+=step){
                float t=(float)i/levels;
                AsiaSill(Vector3.Lerp(a,d,t),Vector3.Lerp(z,c,t),lip,.13f,metal);
            }
        }
        void AsiaShrub(Vector3 p,float width,float height,int tone){
            // Low polygon masses of foliage behind the parapets.
            var a=Ring(5,width*.68f,p.y,0,.81f,p.x,p.z);
            var b=Ring(5,width,p.y+height*.47f,0,.81f,p.x,p.z);
            Loft(a,b,tone,0,false);
            for(int i=0;i<5;i++)
                m.Tri(World(b[i]),World(b[(i+1)%5]),World(p+Vector3.up*height),tone);
        }

        // State Courts. The +X direction follows both 50.29-degree long axes.
        // Relative chamber centre in this frame is (+9.3,-35.4) metres. Keep
        // every span on the Court mesh so adjoining marks never double it.
        void AsiaCourt(SurveyMark b){
            AsiaPlinth(b,4.7f,AsRecess,0x92928b);
            yaw+=50.29f*Mathf.Deg2Rad;
            float[] tray={4.7f,15.5f,29.1f,42.7f,53.1f,66.8f,80.5f,94.2f,104.6f,118.4f,132.2f,146,160,b.Height};
            Box(65,9.6f,4.7f,b.Height-2.1f,0xa7a49b,4,0,-8.8f);
            for(int i=0;i<tray.Length-1;i++){
                float y=tray[i],top=tray[i+1];
                Box(89.4f,29.2f,y,y+.87f,AsPearl,0,0,.45f);
                if(!far)Box(89.5f,29.3f,y+.92f,y+1.1f,0xa5aca8,0,0,.45f);
                for(int j=-1;j<=1;j++){
                    // The recessed room volumes leave an open planted gallery.
                    int brick=(i+j)%3==0?0xa9583e:(i+j)%3==1?0xaf684a:0xb97b58;
                    float x=28*j,room=22.8f+(i%3)*.65f,front=9.1f+(j==0?1:0);
                    Box(room,front+5,y+.84f,top-1.12f,brick,0,x,(front-5)*.5f);
                    Box(room-.8f,front+4.7f,top-1.12f,top,AsRecess,0,x,(front-5)*.5f);
                    if(!far){
                        for(int k=-5;k<=5;k++)
                            Box(.18f,.34f,y+1.05f,top-1.13f,0x94553e,0,x+k*1.97f,front+.09f);
                        Box(room,.54f,y+1.09f,y+1.78f,0xa6ab9e,0,x,13);
                        if(i<12)for(int k=-2;k<=2;k++){
                            float u=x+k*4.25f,alt=(i+k+3)%3;
                            AsiaShrub(V(u,y+1.5f,12.7f),1.44f,.91f+alt*.35f,
                                      alt==0?0x6d8653:0x567450);
                        }
                    }
                    // Three independent glazed crossings at each gallery.
                    float bx=j*26.4f;
                    Box(3.18f,16.2f,y+.6f,y+4.47f,0x66808a,3,bx,-21.45f);
                    if(!far){
                        Box(3.46f,16.2f,y+.46f,y+1.15f,AsAlloy,0,bx,-21.45f);
                        Box(3.38f,16.2f,y+4.47f,y+4.73f,AsPearl,0,bx,-21.45f);
                    }
                }
            }
            for(int s=-1;s<=1;s+=2){
                for(int j=-8;j<=8;j++){
                    float x=j*5.54f;
                    Box(.71f,1.12f,4.7f,b.Height,AsPearl,0,x,s*14.6f+.45f);
                    if(!far&&j<8)Box(.26f,.72f,4.7f,b.Height,AsPearl,0,x+2.77f,s*14.56f+.45f);
                }
                for(int k=-4;k<=4;k++)
                    Box(1.05f,k%2==0?.7f:.38f,4.7f,b.Height,AsPearl,0,s*44.38f,k*3.03f+.45f);
            }
            Box(89.5f,29.5f,b.Height-1.66f,b.Height,AsPearl,0,0,.45f);
            if(far)return;
            // Shallow canopy and a clerestory to the ground-floor court.
            Box(57,5.9f,4.2f,4.62f,AsPearl,0,0,17.3f);
            for(int k=-3;k<=3;k++)Box(.66f,.72f,0,4.2f,AsPearl,0,k*8.8f,19.1f);
        }

        void AsiaChambers(SurveyMark b){
            AsiaPlinth(b,5.3f,AsRecess,AsAlloy);
            for(int i=0;i<4;i++){
                var a=Batch.P(b.Plan[i],5.3f);var z=Batch.P(b.Plan[(i+1)%4],5.3f);
                var n=Vector3.Cross(z-a,Vector3.up).normalized;
                float roof=b.Height-1.15f;
                AsiaPane(a,z,AsiaY(z,roof),AsiaY(a,roof),i==3?0x67828a:0x57727e,34);
                int count=(i%2==0)?6:(far?14:34);
                for(int j=0;j<=count;j++){
                    float u=2f*j/count-1;
                    // Narrower bays at the two service ends of the slab.
                    float t=.5f+.5f*(1.25f*u-.25f*u*u*u);
                    var p=Vector3.Lerp(a,z,t)+n*.15f;
                    Beam(p,AsiaY(p,b.Height),j==0||j==count?.31f:.17f,AsPearl,0,4);
                }
                for(int j=1;j<35;j++){
                    if(far&&j%4!=0)continue;
                    float y=5.3f+(roof-5.3f)*j/35;
                    AsiaSill(AsiaY(a,y),AsiaY(z,y),.28f,j%4==0?.47f:.19f,AsPearl);
                }
                Quad(AsiaY(a,roof),AsiaY(z,roof),AsiaY(z,b.Height),AsiaY(a,b.Height),AsPearl);
            }
            AsiaCap(b,b.Height,0x939e9c);
        }

        void AsiaCentennial(SurveyMark b){
            AsiaPlinth(b,6.1f,AsRecess,0x878b89);
            yaw-=31*Mathf.Deg2Rad;
            // Interlinked aluminium shades fold off an elliptical glazed wall.
            // A two-storey repeat is retained at distance with fewer radial bays.
            int bays=far?26:52,rows=far?8:17;
            float eave=b.Height-6.8f;
            var low=Ring(bays,34.15f,6.1f,0,.633f);
            var high=Ring(bays,34.15f,eave,0,.633f);
            for(int i=0;i<bays;i++){
                int j=(i+1)%bays;
                var a=low[i];var z=low[j];var outwards=Vector3.Cross(z-a,Vector3.up).normalized;
                AsiaPane(a,z,high[j],high[i],0x587684,34);
                if(!far)Beam(a,high[i],.113f,AsAlloy,0,4);
                for(int k=0;k<rows;k++){
                    float y=6.1f+(eave-6.1f)*k/rows,h=(eave-6.1f)/rows;
                    // Each light shelf folds at its off-centre ridge. The phase
                    // changes across the long faces, breaking up specular bands.
                    float q=.5f+.5f*Mathf.Sin(i*2*Mathf.PI/bays*3+k*.63f);
                    float u=(i+k)%2==0?.32f:.68f;
                    var x=AsiaY(a,y+h*(.28f+.22f*q))+outwards*.12f;
                    var w=AsiaY(z,y+h*(.5f-.22f*q))+outwards*.12f;
                    var crest=AsiaY(Vector3.Lerp(a,z,u),y+h*.74f)+outwards*(.72f+q*.67f);
                    var mid=AsiaY(Vector3.Lerp(a,z,u),y+h*.53f)+outwards*.11f;
                    m.Tri(World(x),World(crest),World(mid),0xafb8b5);
                    m.Tri(World(mid),World(crest),World(w),0xd3d6cc);
                    if(!far){
                        var tip=AsiaY(crest,y+h*.64f);
                        Quad(x,mid,AsiaY(mid,mid.y-.17f),AsiaY(x,x.y-.17f),0x919e9d);
                        m.Tri(World(x),World(tip),World(crest),0x99aaaa);
                        m.Tri(World(crest),World(tip),World(w),0x829394);
                    }
                }
            }
            // Inset plant deck and a screened perimeter over the skylight.
            Drum(bays,34.18f,34.18f,eave,eave+1.12f,AsAlloy,0,0,0,.633f);
            Drum(bays,29.6f,29.6f,eave+1.12f,b.Height-1.1f,AsSlate,0,0,0,.594f);
            Drum(bays,30,30,b.Height-1.1f,b.Height,AsPearl,0,0,0,.6f);
            if(far)return;
            for(int i=0;i<6;i++){
                float y=eave+1.4f+i*.64f;
                Drum(bays,29.84f,29.84f,y,y+.14f,AsAlloy,0,0,0,.597f);
            }
        }

        // A flat-ended superellipse describes the two rounded apartment wings
        // and the roof shade. Angles decrease to give the same winding as Rect.
        static Vector3[] AsiaOval(int n,float x,float y,float rx,float rz,float z=0){
            var result=new Vector3[n];
            for(int i=0;i<n;i++){
                float a=(.5f-i)*(Mathf.PI*2/n),c=Mathf.Cos(a),s=Mathf.Sin(a);
                result[i]=V(x+rx*Mathf.Sign(c)*Mathf.Pow(Mathf.Abs(c),.63f),y,
                            z+rz*Mathf.Sign(s)*Mathf.Pow(Mathf.Abs(s),.63f));
            }
            return result;
        }
        void AsiaAgora(SurveyMark b){
            AsiaPlinth(b,.37f,0x979993,0x617953);
            float axis=yaw,deck=b.Height-6.25f,rise=(deck-5.35f)/20;
            // The cylindrical core stands still while each floor moves 4.5
            // degrees clockwise. The swept plan lies in the NE and SW quadrants.
            Drum(far?16:32,9.46f,9.46f,.37f,b.Height-1,0x385162,3);
            Drum(far?16:32,13.4f,11.1f,.37f,5.35f,0x697f89,3);
            for(int level=0;level<20;level++){
                float y=5.35f+level*rise,angle=(90-level*4.5f)*Mathf.Deg2Rad;
                for(int side=0;side<2;side++){
                    yaw=axis+angle+side*Mathf.PI;
                    int count=far?10:20;
                    float x=19.1f;
                    var baseRing=AsiaOval(count,x,y,16,10.43f);
                    var terrace=AsiaOval(count,x,y+.52f,16,10.43f);
                    Loft(baseRing,terrace,0xe2e1d6);
                    if(!far){
                        var hub=V(x,y,0);
                        for(int k=0;k<count;k++)
                            m.Tri(World(hub),World(baseRing[(k+1)%count]),World(baseRing[k]),0xb9b6a9);
                    }
                    var win=AsiaOval(count,x-.93f,y+.52f,12.34f,7.26f);
                    var upper=AsiaOval(count,x-.93f,y+rise,12.34f,7.26f);
                    Loft(win,upper,0x526976,3,level==19);
                    // A continuous inclined structural member behind the balconies.
                    var support=V(27.4f,y+.51f,0);
                    Beam(support,Rotate(V(27.4f,y+rise+.04f,0),-4.5f*Mathf.Deg2Rad),.81f,AsPearl,0,5);
                    if(far)continue;
                    for(int k=0;k<count;k+=2)Beam(win[k],upper[k],.116f,AsAlloy,0,4);
                    for(int k=0;k<count;k++){
                        int next=(k+1)%count;
                        if(terrace[k].x<10)continue;
                        var a=terrace[k];var z=terrace[next];
                        Quad(a,z,z+Vector3.up*.57f,a+Vector3.up*.57f,0xb5bab1);
                        if((k+level+side)%3!=0)continue;
                        var p=Vector3.Lerp(a,z,.5f);
                        p=Vector3.Lerp(p,V(x,p.y,0),.13f);
                        AsiaShrub(p,1.08f+.32f*(k%2),1.15f+.47f*((k+level)%3),
                                  (k+level)%2==0?0x627d48:0x829655);
                    }
                }
            }
            yaw=axis;
            for(int side=-1;side<=1;side+=2){
                float x=side*16;
                Loft(AsiaOval(16,x,deck,11.5f,7.4f),AsiaOval(16,x,deck+3.6f,11,7.1f),0x899b9e,3);
                for(int k=-1;k<=1;k+=2)Box(.31f,.31f,deck+3.6f,b.Height-1,x>0?AsPearl:AsAlloy,0,x,k*5);
            }
            int rim=far?20:40;
            // A rescue landing circle and photovoltaic wings share the canopy.
            Loft(AsiaOval(rim,0,b.Height-1,28.55f,8.7f),AsiaOval(rim,0,b.Height-.56f,28.55f,8.7f),0x475966);
            Drum(rim,11.64f,11.64f,b.Height-1,b.Height-.45f,0x465664);
            Drum(rim,8.41f,8.41f,b.Height-.45f,b.Height-.18f,0xdcded7);
            Drum(rim,7.96f,7.96f,b.Height-.18f,b.Height-.08f,0x9e9d96);
            for(int side=-1;side<=1;side+=2)Box(.62f,5.3f,b.Height-.08f,b.Height,AsPearl,0,side*1.57f,0);
            Box(2.52f,.66f,b.Height-.08f,b.Height,AsPearl);
            if(far)return;
            for(int i=0;i<48;i++){
                float a=i*Mathf.PI/24;
                Beam(Polar(8.43f,b.Height-.4f,a),Polar(11.55f,b.Height-.4f,a),.075f,AsPearl,0,4);
            }
            for(int side=-1;side<=1;side+=2)for(int k=-6;k<=6;k++){
                float z=k*1.22f;
                Beam(V(side*10.18f,b.Height-.54f,z*.57f),V(side*(28.31f-.109f*k*k),b.Height-.54f,z),.084f,AsPearl,0,4);
            }
        }

        void AsiaFubon(SurveyMark b){
            // Keep all twelve surveyed corners including the asymmetric cutbacks.
            // Full-height X frames sit inside the four recessed corner notches.
            AsiaPlinth(b,8.35f,0x657c83,AsSlate);
            float upper=b.Height-14.3f,foot=8.35f;
            for(int i=0;i<12;i++){
                var a=Batch.P(b.Plan[i],foot);var z=Batch.P(b.Plan[(i+1)%12],foot);
                var n=Vector3.Cross(z-a,Vector3.up).normalized;
                bool wide=i%3==0;
                var x=AsiaY(a,upper);var w=AsiaY(z,upper);
                AsiaCurtain(a,z,w,x,wide?0x93abb4:0x526675,50,AsAlloy,2.67f,.09f,wide?.19f:0,2);
                if(!wide)continue;
                // Silver corner rails and a transparent screen around the open roof.
                var p=AsiaY(a,b.Height);var q=AsiaY(z,b.Height);
                Beam(a,p,.31f,AsPearl,0,4);Beam(z,q,.31f,AsPearl,0,4);
                Beam(AsiaY(p,b.Height-.19f),AsiaY(q,b.Height-.19f),.17f,AsAlloy,0,4);
                for(int j=1;j<10;j++){
                    var heel=Vector3.Lerp(x,w,j/10f);
                    Beam(heel,AsiaY(heel,b.Height),.13f,AsPearl,0,4);
                }
                for(int k=1;k<4;k++){
                    float y=upper+(b.Height-upper)*k/4;
                    Beam(AsiaY(x,y),AsiaY(w,y),.15f,AsAlloy,0,4);
                }
                for(int k=1;k<=3;k++){
                    float y=foot+(upper-foot)*k/4;
                    AsiaSill(AsiaY(a,y),AsiaY(z,y),.39f,.75f,AsSlate);
                }
                var corner=Batch.P(b.Plan[(i+2)%12],0);
                var end=Batch.P(b.Plan[(i+3)%12],0);
                // The truss joins the ends of adjoining facade screens. Each
                // side is set off its inner glazing to keep the diagonals clear.
                var r=z+n*.19f;var e=end+(end-corner).normalized*.18f;
                int spans=far?13:25;
                for(int k=0;k<spans;k++){
                    float y=foot+(b.Height-foot-.24f)*k/spans,t=foot+(b.Height-foot-.24f)*(k+1)/spans;
                    Beam(AsiaY(r,y),AsiaY(e,t),.19f,AsPearl,0,4);
                    Beam(AsiaY(e,y),AsiaY(r,t),.19f,AsPearl,0,4);
                    if(!far)Beam(AsiaY(r,y),AsiaY(e,y),.16f,AsAlloy,0,4);
                }
            }
            AsiaCap(b,upper,0x74877b);
            Box(20.4f,19.2f,upper,upper+5.7f,0x63747c);
            if(far)return;
            for(int side=-1;side<=1;side+=2)for(int k=-3;k<=3;k++){
                AsiaShrub(V(14*side,upper,k*3.5f),1.72f,1.84f,0x6c8155);
                Box(18.64f,.14f,upper+2.22f+k*.57f,upper+2.43f+k*.57f,AsAlloy,0,0,side*9.77f);
            }
        }

        void AsiaNanshan(SurveyMark b){
            AsiaPlinth(b,5.65f,0x4b5961,0x99968a);
            yaw-=Mathf.Deg2Rad;
            // Only the western end of the mapped complex rises above the podium.
            // Shallow recesses on the north and south split the folded envelope.
            float h=b.Height,roof=h-25;
            var feet=new[]{V(-55,5.65f,-25),V(-55,5.65f,25),V(-36.2f,5.65f,30.25f),
                V(-32.7f,5.65f,27),V(-18.3f,5.65f,27),V(-15.1f,5.65f,30.25f),
                V(4,5.65f,25),V(4,5.65f,-25),V(-15.1f,5.65f,-30.25f),
                V(-18.3f,5.65f,-27),V(-32.7f,5.65f,-27),V(-36.2f,5.65f,-30.25f)};
            var centre=V(-25.5f,roof,0);
            for(int i=0;i<feet.Length;i++){
                int j=(i+1)%feet.Length;
                var a=feet[i];var z=feet[j];
                var x=Vector3.Lerp(AsiaY(a,roof),centre,.05f);
                var w=Vector3.Lerp(AsiaY(z,roof),centre,.05f);
                bool front=i==0||i==6,recess=i==3||i==9;
                int paint=front?0x465b71:recess?AsRecess:0x62788d;
                AsiaCurtain(a,z,w,x,paint,48,front?0x8797a5:AsAlloy,3.8f,.134f,
                            (front||recess)?.29f:.13f,front?1:3);
                Beam(a,x,front?.39f:.21f,AsAlloy,0,4);
                m.Tri(World(centre),World(x),World(w),AsSlate);
                if(!front&&!recess)continue;
                for(int k=1;k<4;k++){
                    float t=k*.25f;
                    AsiaSill(Vector3.Lerp(a,x,t),Vector3.Lerp(z,w,t),.36f,.84f,AsRecess);
                }
            }
            // A set-back dining floor between the two tall, open screen walls.
            Box(47.8f,42.8f,roof,h-11.5f,0x627e91,3,-25.5f,0);
            Box(40,36.8f,h-11.5f,h-10.7f,0x889288,0,-25.5f,0);
            Box(29.7f,17,h-10.7f,h-5.2f,AsSlate,0,-25.5f,0);
            for(int s=-1;s<=1;s+=2){
                float x=-25.5f+s*27.9f;
                Box(.74f,47.7f,roof-.16f,h-14.35f,0x90acb9,3,x,0);
                Box(.94f,47.8f,h-.54f,h,AsAlloy,0,x,0);
                for(int i=-4;i<=4;i++)
                    Box(.82f,.34f,roof,h,AsAlloy,0,x,i*5.86f);
                for(int j=0;j<5;j++)
                    Box(.87f,47.7f,h-14.4f+j*2.74f,h-13.88f+j*2.74f,AsSlate,0,x,0);
                if(!far)for(int j=-8;j<8;j++)
                    Box(.87f,.12f,h-14.35f,h-.5f,AsAlloy,0,x,(j+.5f)*2.86f);
            }
            // The polyhedral cultural hall steps out along the surveyed east arm.
            var hall=new[]{V(4,5.65f,10),V(31.8f,5.65f,17.7f),V(66,5.65f,14.9f),V(73.2f,5.65f,10.2f),
                V(73.2f,5.65f,-10.4f),V(66,5.65f,-15.5f),V(31.8f,5.65f,-18),V(4,5.65f,-10.9f)};
            var pent=new Vector3[hall.Length];
            for(int i=0;i<hall.Length;i++){
                var p=hall[i];
                pent[i]=V(39+(p.x-39)*.84f,26+(73-p.x)*.155f,p.z*.72f);
            }
            Loft(hall,pent,0x6e838b,3);
            for(int i=0;i<hall.Length;i++){
                int next=(i+1)%hall.Length;
                Beam(hall[i],pent[i],.34f,AsAlloy,0,4);
                Beam(pent[i],pent[next],.38f,AsPearl,0,4);
                if(far)continue;
                Beam(hall[i],pent[next],.24f,AsAlloy,0,4);
                for(int k=1;k<5;k++){
                    float t=k*.17f;
                    var a=Vector3.Lerp(hall[i],pent[i],t);
                    var z=Vector3.Lerp(hall[next],pent[next],t);
                    AsiaSill(a,z,.67f,.42f,AsPearl);
                    if((z-a).magnitude>15&&k%2==0)
                        for(int j=1;j<5;j++)AsiaShrub(Vector3.Lerp(a,z,j*.2f)+Vector3.up*.4f,1.17f,1.76f,0x718854);
                }
            }
        }

        // The civic centre has a north-facing half-round observation lounge
        // sitting in front of the taller, rectilinear council and plant block.
        static Vector3[] AsiaCivicDeck(float r,float y,int intervals){
            var ring=new Vector3[intervals+3];
            ring[0]=V(-r,y,-8);
            for(int i=0;i<=intervals;i++){
                float theta=Mathf.PI*(1f-(float)i/intervals);
                ring[i+1]=V(r*Mathf.Cos(theta),y,10.1f+r*Mathf.Sin(theta));
            }
            ring[intervals+2]=V(r,y,-8);
            return ring;
        }
        void AsiaBunkyo(SurveyMark b){
            AsiaPlinth(b,8.1f,AsRecess,0xa6a4a1,2);
            yaw+=.86f*Mathf.Deg2Rad;
            const int cladding=0xc5c4bf;
            // The set-back western and eastern stair fins frame a narrow glass slot.
            Box(33.2f,47.6f,8.1f,103.6f,0x435963,3,0,2.4f);
            Box(34.2f,11.35f,8.1f,127.6f,cladding,0,.7f,-25.35f);
            for(int side=-1;side<=1;side+=2){
                float x=side*16.75f;
                Box(2.6f,11.8f,8.1f,103.6f,cladding,0,x,19.75f);
                Box(3.35f,7.65f,8.1f,112.6f,0xb5b7b7,0,x,9.43f);
                Box(3.36f,11.3f,8.1f,131.4f,cladding,0,x,-20.5f);
                Drum(far?8:16,1.73f,1.73f,8.12f,131.4f,cladding,0,x,-14.96f);
                Box(1.83f,20,8.1f,108,0x4c6672,3,x,-4.45f);
                for(int k=1;k<=21;k++){
                    float y=8.1f+4.29f*k;
                    if(!far){
                        Box(.21f,3.7f,y,y+.69f,AsRecess,0,side*18.45f,9);
                        Box(.21f,3.38f,y,y+.75f,AsRecess,0,side*18.48f,-20);
                        Box(1.98f,20,y,y+.28f,AsSlate,0,x,-4.45f);
                    }
                }
            }
            for(int k=0;k<22;k++){
                float y=8.1f+4.29f*k;
                Box(33.55f,.76f,y,y+1.08f,0x6a7478,0,0,26.42f);
                if(!far){
                    Box(33.58f,.96f,y+1.05f,y+1.23f,AsPearl,0,0,26.39f);
                    Box(22.5f,.38f,y+1.6f,y+2.67f,0x6a7578,0,0,-31.12f);
                }
            }
            if(!far)for(int k=-6;k<=6;k++)Box(.15f,.28f,8.1f,103,AsAlloy,0,k*2.51f,26.3f);
            int n=far?16:36;
            // The lower ribbon of inclined glazing starts at the public 25th
            // floor, about 105 m up. An oversailing second band shades it.
            float[] radii={19,19,20.3f,21.3f,21.3f,22.85f,23.56f};
            float[] levels={102.45f,104.95f,109.26f,109.77f,111.72f,115.74f,118.7f};
            var lower=AsiaCivicDeck(radii[0],levels[0],n);
            var under=V(0,levels[0],9);
            for(int i=0;i<lower.Length;i++)
                m.Tri(World(under),World(lower[(i+1)%lower.Length]),World(lower[i]),AsSlate);
            for(int i=1;i<levels.Length;i++){
                var upper=AsiaCivicDeck(radii[i],levels[i],n);
                bool glass=i==2||i==5;
                Loft(lower,upper,glass?0x324b59:cladding,glass?3:0,i==levels.Length-1);
                if(!far&&glass)for(int j=1;j<=n+1;j++)
                    Beam(lower[j],upper[j],.12f,AsAlloy,0,4);
                lower=upper;
            }
            Box(28.5f,25,118.7f,123.44f,0x8599a4,3,0,-.5f);
            Loft(Rect(26,15,123.44f,0,-4),Rect(26,6,128.45f,0,-8),AsAlloy);
            Box(24.8f,1.31f,127.6f,132.7f,AsPearl,0,0,-19.6f);
            Drum(far?5:9,.41f,.17f,123.35f,b.Height,AsSlate,0,0,6);
            CrestBeacon(V(0,b.Height,6),.44f,2);
            if(far)return;
            for(int s=-1;s<=1;s+=2){
                Beam(V(7*s,123.44f,3),V(0,136,6),.084f,AsSlate,0,4);
                Beam(V(0,134.71f,6),V(4*s,134.71f,6),.11f,AsSlate,0,4);
                Beam(V(4*s,134.6f,6),V(4*s,139,6),.071f,AsSlate,0,4);
            }
        }

        void AsiaLibrary(SurveyMark b){
            AsiaPlinth(b,.45f,0xa39d8e,0xb1aa9d);
            yaw-=38*Mathf.Deg2Rad;
            const int ivory=0xdbdbd0;
            // Shaded walks beneath the rectilinear collection wing and the
            // bowed events wing leave an open public plaza on the ground.
            Box(48,67,.45f,8,0x4b686d,3,15,-4.8f);
            Box(52.4f,73.4f,8,72.5f,0x709198,3,15,-4.8f);
            Box(46.1f,64.5f,72.5f,76.4f,0x9ba7a6,0,15,-4.8f);
            int arcs=far?7:16;
            var arc=new Vector3[arcs+3];
            arc[0]=V(-21.1f,6.3f,-39);
            for(int i=0;i<=arcs;i++){
                float t=(float)i/arcs;
                arc[i+1]=V(-37.5f-9.65f*Mathf.Sin(t*Mathf.PI),6.3f,-39+77.5f*t);
            }
            arc[arcs+2]=V(-21.1f,6.3f,38.5f);
            var hub=V(-32,68.6f,0);
            for(int i=0;i<arc.Length;i++){
                var a=arc[i];var z=arc[(i+1)%arc.Length];
                var x=AsiaY(a,hub.y);var w=AsiaY(z,hub.y);
                AsiaCurtain(a,z,w,x,0x60838a,12,AsAlloy,3.5f,.142f,0);
                m.Tri(World(hub),World(x),World(w),0x929b98);
                m.Tri(World(AsiaY(hub,6.3f)),World(z),World(a),AsSlate);
                for(int k=0;k<=6;k++){
                    float y=6.3f+k*10.14f;
                    AsiaSill(AsiaY(a,y),AsiaY(z,y),1.69f,.7f,ivory);
                }
                if(i%2==0)Beam(AsiaY(a,.45f),x,.51f,ivory,0,6);
            }
            // Elevated walkways cross the atrium. The sculptural sunshades on
            // the southeast facade flare out almost six metres from the glass.
            for(int k=0;k<6;k++){
                float y=10.25f+k*10.17f;
                Box(12,6.9f,y,y+.68f,ivory,0,-16,18);
                Box(12,6.4f,y+.68f,y+3.92f,0x608591,3,-16,18);
                Box(12,7,y+3.92f,y+4.35f,AsAlloy,0,-16,18);
                if(!far)for(int side=-1;side<=1;side+=2)
                    Beam(V(-21,y,side*3.47f+18),V(-10.8f,y+4.35f,side*3.47f+18),.12f,ivory,0,4);
            }
            for(int i=0;i<=8;i++){
                float z=-40.4f+i*9.1f;
                Drum(far?6:10,.74f,.74f,.45f,77.4f,ivory,0,45.36f,z);
                if(!far)for(int k=0;k<6;k++){
                    float y=8+k*10.65f;
                    Beam(V(41.1f,y,z),V(46.5f,y+4.8f,z),.13f,ivory,0,4);
                }
            }
            for(int k=0;k<13;k++){
                float y=8.05f+k*5.33f;
                if(k%2==0||!far){
                    Box(6.11f,74.8f,y,y+.65f,ivory,0,44.1f,-4.6f);
                    Box(52.9f,2.8f,y,y+.56f,ivory,0,15,-42.81f);
                }
                if(k%2!=0)continue;
                float run=14.7f+k*.61f;
                Box(run,5,y,y+.71f,ivory,0,1.1f,34.1f);
                Box(20.6f,5,y,y+.71f,ivory,0,30.75f,34.1f);
                if(!far&&(k==6||k==8)){
                    Box(run-.4f,4.6f,y+.72f,y+1.18f,0x748c56,0,1.1f,34.1f);
                    for(int j=0;j<5;j++)AsiaShrub(V(-5.7f+j*3.38f,y+1.18f,34),1.62f,2.81f,0x60814c);
                }
            }
            for(int i=-4;i<=4;i++){
                float x=i*10.1f;
                float curve=34.3f+.004f*x*x;
                Drum(far?6:10,.63f,.63f,.45f,76.5f,ivory,0,x,curve);
                if(i==4)break;
                float end=x+10.1f;
                var p=V(x,76.5f,curve);var q=V(end,76.5f,34.3f+.004f*end*end);
                AsiaSill(p,q,2.17f,.89f,ivory);
                if(!far)Beam(p,V(x,75.9f,27),.29f,ivory,0,5);
            }
            // The waterfront lookout rises above the rectangular roof shade.
            // The shade projects beyond the roof along three open louvred strips.
            Box(48.3f,67.7f,77.4f,78.31f,ivory,0,16.4f,-4.4f);
            for(int s=-1;s<=1;s+=2){
                Box(58.3f,.64f,77.4f,78.31f,ivory,0,17.4f,-4.4f+s*38.5f);
                Box(.64f,76.4f,77.4f,78.31f,ivory,0,17.4f+s*28.83f,-4.4f);
            }
            for(int k=0;k<17;k++){
                float z=-40.3f+k*4.49f;
                Box(58.1f,.53f,77.43f,78.25f,ivory,0,17.4f,z);
            }
            int rim=far?12:24;
            Loft(AsiaOval(rim,32.8f,.45f,9.38f,8.8f,38.1f),AsiaOval(rim,32.8f,78.7f,9.38f,8.8f,38.1f),0x648a97,3);
            for(int j=1;j<8;j++){
                float y=j*9.8f;
                Loft(AsiaOval(rim,32.8f,y,9.84f,9.23f,38.1f),AsiaOval(rim,32.8f,y+.69f,9.84f,9.23f,38.1f),ivory);
            }
            var pod=AsiaOval(rim,32.8f,80.33f,11.01f,10.03f,38.1f);
            Loft(AsiaOval(rim,32.8f,78.7f,10.35f,9.5f,38.1f),AsiaOval(rim,32.8f,80.33f,11.6f,10.55f,38.1f),ivory);
            Loft(pod,AsiaOval(rim,32.8f,b.Height-1.64f,11.01f,10.03f,38.1f),0x5a7e89,3);
            Loft(AsiaOval(rim,32.8f,b.Height-1.64f,12.47f,11.37f,38.1f),
                 AsiaOval(rim,32.8f,b.Height,12.47f,11.37f,38.1f),ivory);
            if(far)return;
            foreach(var p in pod)Beam(p,AsiaY(p,b.Height-1.64f),.116f,AsAlloy,0,4);
        }


        void AsiaShiodome(SurveyMark b){
            AsiaPlinth(b,14.2f,0x536d73,0x9da7a4,3);
            yaw-=14*Mathf.Deg2Rad;
            float roof=b.Height-17.8f;
            // The two bowed green-glass elevations frame a recessed centre slot.
            Box(7.3f,45.4f,14.2f,roof-2.5f,0x35525b,3);
            int divisions=far?5:12;
            for(int side=-1;side<=1;side+=2){
                var hub=V(side*21.75f,roof,0);
                for(int face=-1;face<=1;face+=2){
                    var prev=V(side*3.48f,14.2f,face*25.46f);
                    for(int k=1;k<=divisions;k++){
                        float u=(float)k/divisions;
                        var next=V(side*(3.48f+39.77f*u),14.2f,face*(25.46f-11.8f*u*u));
                        var a=side==face?prev:next;var z=side==face?next:prev;
                        float top=roof-(side<0?2.35f:0);
                        var x=AsiaY(a,top);var w=AsiaY(z,top);
                        AsiaCurtain(a,z,w,x,side==face?0x4b8690:0x568d91,38,0x94b2b2,2.3f,.096f,.19f,2);
                        m.Tri(World(AsiaY(hub,top)),World(x),World(w),0x7c8b89);
                        for(int q=1;q<=2;q++){
                            float h=top-q*3.73f;
                            AsiaSill(AsiaY(a,h),AsiaY(z,h),.32f,.48f,0x41616b);
                        }
                        if(k==1||k==divisions)Beam(prev,AsiaY(prev,top),.29f,AsAlloy,0,4);
                        prev=next;
                    }
                }
                for(int edge=-1;edge<=1;edge+=2){
                    float x=(edge>0?43.25f:3.48f)*side;
                    float d=side*edge*(edge>0?13.66f:25.46f);
                    var a=V(x,14.2f,d);var z=V(x,14.2f,-d);
                    float top=roof-(side<0?2.35f:0);
                    AsiaCurtain(a,z,AsiaY(z,top),AsiaY(a,top),edge>0?0x4e7983:0x344d59,38,
                                AsAlloy,3.36f,.16f,edge>0?.24f:0,2);
                    m.Tri(World(AsiaY(hub,top)),World(AsiaY(a,top)),World(AsiaY(z,top)),0x7c8b89);
                }
            }
            // The floating flat cap is held clear of the office roof by two
            // glazed pylons and a folded soffit.
            Box(53.2f,22.8f,roof-2.5f,roof+4.8f,0x647e85,3,.8f,0);
            for(int side=-1;side<=1;side+=2){
                Box(6,13.5f,roof+4.8f,b.Height-4.3f,0x50818b,3,side*7.4f,0);
                if(!far)for(int k=-2;k<=2;k++)
                    Box(.11f,13.73f,roof+4.8f,b.Height-4.3f,AsAlloy,0,side*7.4f+k*1.23f,0);
            }
            Loft(Rect(20.9f,13.7f,b.Height-4.3f),Rect(33,24,b.Height-.56f),0x58646a);
            Box(33,24,b.Height-.56f,b.Height,AsAlloy);
        }

        void AsiaDentsu(SurveyMark b){
            AsiaPlinth(b,12.3f,0x505e6a,0x8a9192,3);
            yaw+=25.54f*Mathf.Deg2Rad;
            // A blade leading to a single fine point at the southwest end.
            // Its rounded return and bowed long wall are sampled independently.
            int curve=far?7:16,back=far?4:8;
            float foot=12.3f,roof=b.Height-8.4f;
            var plan=new Vector3[back+curve+6];
            for(int i=0;i<=back;i++){
                float t=(float)i/back;
                plan[i]=V(-68+109.5f*t,foot,12.1f+7.6f*t+2.73f*Mathf.Sin(t*Mathf.PI));
            }
            plan[back+1]=V(47.7f,foot,17.9f);
            plan[back+2]=V(51.8f,foot,14.7f);
            plan[back+3]=V(54.3f,foot,9.65f);
            plan[back+4]=V(54.4f,foot,5.43f);
            plan[back+5]=V(51.45f,foot,1.15f);
            for(int i=0;i<curve;i++){
                float t=(float)i/curve;
                plan[back+6+i]=V(46.6f-114.6f*t,foot,-2.8f+14.9f*t-24.3f*Mathf.Sin(t*Mathf.PI));
            }
            for(int i=0;i<plan.Length;i++){
                var a=plan[i];var z=plan[(i+1)%plan.Length];
                var x=AsiaY(a,roof);var w=AsiaY(z,roof);
                bool screen=i<back;
                AsiaCurtain(a,z,w,x,screen?0x97a7b1:0x66828c,43,screen?0xc0c9ca:0xa3aeb0,
                            screen?2.31f:3.48f,screen?.12f:.095f,screen?.26f:.14f,screen?1:3);
                m.Tri(World(V(3,roof,1)),World(x),World(w),0x86918f);
                // The top of the silvery veil lifts toward the pointed prow.
                var p=AsiaY(x,b.Height-(x.x+68)*.044f);
                var q=AsiaY(w,b.Height-(w.x+68)*.044f);
                Quad(x,w,AsiaY(q,q.y-.35f),AsiaY(p,p.y-.35f),0xb5c3c9,3);
                Quad(AsiaY(p,p.y-.35f),AsiaY(q,q.y-.35f),q,p,0xd1d6d3);
                if(!far){
                    for(int j=0;j<3;j++){
                        float t=j/3f;
                        Beam(Vector3.Lerp(x,w,t),Vector3.Lerp(p,q,t),.078f,AsPearl,0,4);
                    }
                }
            }
            // The service elevation is broken by a pair of darker vertical fins.
            for(int side=-1;side<=1;side+=2){
                float x=side*25.3f;
                float t=(46.6f-x)/114.6f;
                float z=-2.8f+14.9f*t-24.3f*Mathf.Sin(t*Mathf.PI);
                float a=Mathf.Atan2(24.3f*Mathf.PI*Mathf.Cos(t*Mathf.PI)-14.9f,114.6f);
                Box(5.8f,1.4f,foot,roof-2,0x38525c,3,x,z,a);
                if(!far)for(int j=-2;j<=2;j++){
                    var p=V(x,foot,z)+Rotate(V(1.19f*j,0,-.74f),a);
                    Beam(p,AsiaY(p,roof-2),.13f,AsAlloy,0,4);
                }
            }
            float skew=-29.6f*Mathf.Deg2Rad;
            Box(35.4f,14.7f,foot,41.8f,0x707f88,4,24.8f,-20.53f,skew);
            Box(35.7f,15,41.8f,42.35f,AsAlloy,0,24.8f,-20.53f,skew);
            if(far)return;
            for(int bank=-1;bank<=1;bank++){
                float x=bank*22,z=bank<0?7.6f:1.7f;
                Box(14.4f,7.1f,roof,roof+2.18f,AsSlate,0,x,z);
                for(int k=-2;k<=2;k++)
                    Box(2.16f,6.5f,roof+2.18f,roof+2.42f,AsAlloy,0,x+k*2.75f,z);
            }
            for(int k=1;k<7;k++){
                float h=foot+4.17f*k;
                Box(35.71f,15.04f,h,h+.22f,0x455965,0,24.8f,-20.53f,skew);
            }
        }

        void AsiaStation(SurveyMark b){
            AsiaPlinth(b,.39f,0x8b918f,0x9c9b90);
            yaw-=23.55f*Mathf.Deg2Rad;
            float top=b.Height-1.17f,foot=25.8f;
            // The north slab narrows upward. The south slab widens. Keeping
            // the outer ends independent reveals the twisting band between them.
            for(int side=-1;side<=1;side+=2){
                float u=side>0?46.5f:30.5f,v=side>0?30.5f:46.5f,z=22.5f*side;
                var low=Rect(2*u,24.2f,foot,0,z);
                var high=Rect(2*v,24.2f,top,0,z);
                // Low volumes leave a 20 m public passage along the station deck.
                Box(2*u-4,22.8f,.39f,foot-1.7f,0x526e7c,3,0,z);
                Box(2*u+.67f,24.8f,foot-1.7f,foot,AsAlloy,0,0,z);
                for(int k=0;k<4;k++){
                    int j=(k+1)%4;
                    var a=low[k];var end=low[j];var c=high[j];var d=high[k];
                    if((k==2&&side>0)||(k==0&&side<0)){
                        // The inner surface is shared with the central band.
                        // Keep only the roof of the slab here.
                        m.Tri(World(V(0,top,z)),World(d),World(c),0x8d9a9e);
                        continue;
                    }
                    bool wide=k%2==0;
                    AsiaCurtain(a,end,c,d,wide?0x6f8ba0:0x8da5b5,44,AsAlloy,
                                wide?3.23f:2.67f,.145f,.22f,wide?1:2);
                    m.Tri(World(V(0,top,z)),World(d),World(c),0x8d9a9e);
                    Beam(a,Vector3.Lerp(a,d,.9998f),.28f,AsPearl,0,4);
                    for(int level=0;level<3;level++){
                        float t=level==0?.16f:level==1?.81f:.965f;
                        AsiaSill(Vector3.Lerp(a,d,t),Vector3.Lerp(end,c,t),.39f,level==1?1.8f:.62f,AsSlate);
                    }
                    if(far)continue;
                    for(int l=0;l<9;l++){
                        var p=Vector3.Lerp(a,end,(l+.5f)/9);
                        Beam(AsiaY(p,.39f),AsiaY(p,foot-1.7f),.26f,AsAlloy,0,4);
                    }
                }
            }
            // A ruled, non-planar central surface is subdivided into strips so
            // it follows the diagonal profile of both outer wings at every level.
            int strips=far?3:8,slices=far?4:11;
            for(int face=-1;face<=1;face+=2){
                for(int j=0;j<strips;j++){
                    float p=face>0?1f-(float)j/strips:(float)j/strips;
                    float q=p-(float)face/strips;
                    var a=V(face*(30.5f+16*p),foot,(p-.5f)*20.8f);
                    var z=V(face*(30.5f+16*q),foot,(q-.5f)*20.8f);
                    var x=V(face*(46.5f-16*p),top,a.z);
                    var w=V(face*(46.5f-16*q),top,z.z);
                    for(int k=0;k<slices;k++){
                        float t=(float)k/slices,r=(float)(k+1)/slices;
                        var left=Vector3.Lerp(a,x,t);var right=Vector3.Lerp(z,w,t);
                        var c=Vector3.Lerp(z,w,r);var d=Vector3.Lerp(a,x,r);
                        AsiaPane(left,right,c,d,k==slices-2?0x38596c:0x4f718a,44/slices);
                        if(!far)AsiaSill(left,right,.24f,.34f,AsAlloy);
                    }
                    Beam(a,Vector3.Lerp(a,x,.9998f),.11f,AsAlloy,0,4);
                    m.Tri(World(V(0,top,0)),World(x),World(w),AsSlate);
                }
                // Close the end triangles between the two roof slabs.
                var e=V(face>0?-30.5f:46.5f,top,face*10.4f);
                var f=V(-e.x,top,face*10.4f);
                m.Tri(World(V(0,top,0)),World(e),World(f),AsSlate);
            }
            // Soffit over the elevated link and a split support below it.
            Quad(V(-46.5f,foot,10.4f),V(-30.5f,foot,-10.4f),
                 V(30.5f,foot,-10.4f),V(46.5f,foot,10.4f),AsSlate);
            Box(96.1f,20,6.7f,7.43f,0xc3c8bf,0,8.5f,0);
            // Tokyo Node roof garden and a shallow reflecting pool facing south.
            Box(27,9.8f,top,top+.35f,0xb9c2bd,0,11.1f,-23.55f);
            Box(24.4f,7.62f,top+.35f,top+.41f,0x427d89,0,11.1f,-23.55f);
            Box(34.4f,11.6f,top,b.Height,0x879282,0,-2.5f,21.25f);
            for(int side=-1;side<=1;side+=2){
                Box(96.1f,.24f,7.43f,8.67f,0x80a1ab,3,8.5f,side*9.9f);
                for(int i=-2;i<=2;i++)
                    Box(.89f,.81f,.39f,6.7f,AsSlate,0,i*18+8,side*8.6f);
            }
            if(far)return;
            for(int j=-4;j<=4;j++)
                Box(.39f,11.36f,top+.09f,b.Height-.03f,AsSlate,0,j*3.1f,-2);
            for(int j=0;j<12;j++){
                float x=13.8f+j*1.54f;
                Box(1.56f,6.7f,.39f,.97f+j*.52f,0xb7bdb8,0,x,0);
            }
        }

        void AsiaJapanPost(SurveyMark b){
            // Five floors of preserved masonry follow the bend in Station Plaza.
            const float terrace=26.8f;
            for(int i=0;i<b.Plan.Length;i++){
                var a=Batch.P(b.Plan[i],0);var z=Batch.P(b.Plan[(i+1)%b.Plan.Length],0);
                bool plaza=i>=1&&i<=8;
                int stone=plaza?0xd5d4c9:0xb6bdbb;
                var n=Vector3.Cross(z-a,Vector3.up).normalized;
                Quad(a-Vector3.up*2,z-Vector3.up*2,z,a,AsSlate);
                AsiaPane(a,z,AsiaY(z,terrace),AsiaY(a,terrace),plaza?0x465664:0x657883,5);
                float width=(z-a).magnitude;
                for(int j=0;j<5;j++){
                    float y=j*terrace/5;
                    var left=AsiaY(a,y)+n*.14f;var right=AsiaY(z,y)+n*.14f;
                    float band=j==0?.73f:1.72f;
                    Quad(left,right,right+Vector3.up*band,left+Vector3.up*band,stone);
                    if(!far&&plaza)AsiaSill(left,right,.34f,.22f,0xa2a59d);
                }
                AsiaSill(AsiaY(a,terrace-1),AsiaY(z,terrace-1),.46f,1,stone);
                int count=Mathf.Max(1,Mathf.RoundToInt(width/(plaza?4.17f:5.72f)));
                float angle=Mathf.Atan2(z.z-a.z,z.x-a.x);
                for(int j=0;j<count;j++){
                    var p=Vector3.Lerp(a,z,(float)j/count)+n*.085f;
                    Box(j==0?.59f:1.26f,.38f,0,terrace-.81f,stone,0,p.x,p.z,angle);
                    if(far||!plaza)continue;
                    var mullion=Vector3.Lerp(a,z,(j+.5f)/count)+n*.14f;
                    Beam(mullion,AsiaY(mullion,terrace-.87f),.079f,AsAlloy,0,4);
                }
            }
            AsiaCap(b,terrace,0x879084);
            yaw-=15*Mathf.Deg2Rad;
            // The upper office veil folds very slightly inward toward its centre.
            // Its top follows a second, shallower concave arc.
            float edge=b.Height-17.65f;
            int steps=far?4:12;
            var hub=V(-16,edge,-8);
            for(int j=0;j<steps;j++){
                float u=2f*j/steps-1,v=2f*(j+1)/steps-1;
                var a=V(-16+32*u,terrace,19.6f+4.56f*u*u);
                var z=V(-16+32*v,terrace,19.6f+4.56f*v*v);
                var x=V(a.x,edge,15.35f+2.73f*u*u);var w=V(z.x,edge,15.35f+2.73f*v*v);
                AsiaCurtain(a,z,w,x,0x4e768a,31,0x92adb8,2.9f,.14f,.33f);
                m.Tri(World(hub),World(x),World(w),AsSlate);
                var p=AsiaY(x,b.Height);var q=AsiaY(w,b.Height);
                AsiaPane(x,w,q,p,0x859da8,3);
                Beam(x,p,.28f,AsPearl,0,4);
                m.Tri(World(AsiaY(hub,b.Height)),World(p),World(q),0x98a5a4);
                for(int k=1;k<=3;k++){
                    float y=edge+5.34f*k;
                    AsiaSill(AsiaY(x,y),AsiaY(w,y),.48f,.38f,AsAlloy);
                }
            }
            var baseLine=new[]{V(16,terrace,24.16f),V(28.5f,terrace,-24.5f),
                V(10,terrace,-38.26f),V(-48,terrace,-38.26f),V(-48,terrace,24.16f)};
            for(int k=0;k<baseLine.Length-1;k++){
                var a=baseLine[k];var z=baseLine[k+1];
                var x=AsiaY(a,edge);var w=AsiaY(z,edge);
                if(k==0)x.z=18.08f;
                if(k==3)w.z=18.08f;
                AsiaCurtain(a,z,w,x,0x598191,31,AsAlloy,3.65f,.175f,.66f);
                m.Tri(World(hub),World(x),World(w),AsSlate);
                var p=AsiaY(x,b.Height);var q=AsiaY(w,b.Height);
                AsiaPane(x,w,q,p,0x889ea7,3);
                m.Tri(World(AsiaY(hub,b.Height)),World(p),World(q),0x98a5a4);
                for(int level=1;level<=3;level++){
                    float y=edge+5.34f*level;
                    AsiaSill(AsiaY(x,y),AsiaY(w,y),.43f,.35f,AsAlloy);
                }
            }
            // Triangular skylight and planting between the old facade and tower.
            for(int j=0;j<3;j++){
                float y=terrace+.36f+j*.16f;
                Box(47-j*2.6f,3.16f,y-.36f,y+.54f,0x66878f,3,-17,28+j*3.21f);
            }
            Box(63,4.36f,terrace,terrace+.68f,0x63824c,0,-18,40.3f);
            var ridge=V(39,terrace+4.05f,-3);
            var lantern=new[]{V(24,terrace+.25f,24),V(63,terrace+.25f,-13),V(31,terrace+.25f,-21)};
            for(int k=0;k<3;k++){
                var a=lantern[k];var z=lantern[(k+1)%3];
                m.Tri(World(a),World(z),World(ridge),0x70909b);
                Beam(a,z,.24f,AsAlloy,0,4);
                Beam(a,ridge,.17f,AsAlloy,0,4);
                if(!far)for(int j=1;j<6;j++)
                    Beam(Vector3.Lerp(a,z,j/6f),ridge,.088f,AsAlloy,0,4);
            }
            if(far)return;
            for(int j=-7;j<=7;j++){
                float x=-17+3.9f*j;
                AsiaShrub(V(x,terrace+.68f,40.3f),1.36f,1.2f+((j+8)%3)*.48f,0x6e8853);
            }
        }
    }
}
