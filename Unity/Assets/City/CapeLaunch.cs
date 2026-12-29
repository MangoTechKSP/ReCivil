using System;
using UnityEngine;

namespace ReCivil {
    // Ground-relative Cape structures. Survey geometry © OpenStreetMap contributors, ODbL 1.0.
    // All dimensions are metres in the local east/up/north frame of the catalogue mount.
    public sealed partial class PadArt {
        const int Aluminium=0xbabfc2, Zinc=0x969fa4, Snow=0xe5e6e4, Window=0x405960;
        const int Shadow=0x323e46, Black=0x2a3136, BrickRed=0x7c5240, Gravel=0xb8b6ad;
        const float Grade39=12.8f,Grade40=4.8f,Grade41=6.15f;
        // The arm child has zero local rotation when deployed. A positive Unity Y
        // rotation slews the free end towards local south, clear of the tower.
        public static bool CrewHinge(string id,out Vector3 pivot,out float stowedDegrees) {
            if(id=="KSC39A") {pivot=V(.63f,Grade39+212*Foot,-9.1f);stowedDegrees=84;return true;}
            if(id=="CCS40") {pivot=V(-6.65f,Grade40+62.7f,3.51f);stowedDegrees=86;return true;}
            if(id=="CCS41") {pivot=V(-7.24f,Grade41+172*Foot,3.16f);stowedDegrees=84;return true;}
            pivot=Vector3.zero;stowedDegrees=0;return false;
        }
        public static Batch BuildCrewArm(string id,bool far) {
            if(!CrewHinge(id,out _,out _))throw new ArgumentException("No Cape crew access arm",nameof(id));
            var result=new Batch();
            new PadArt(result,far).CapeArm(id);
            return result;
        }
        static float ArmRun(string id) {return id=="KSC39A"?17.94f:id=="CCS40"?18.96f:19.43f;}
        void CapeArm(string id) {
            if(id=="KSC39A"){Crew39();return;}
            if(id=="CCS40")Dragon40();else Starliner41();
        }
        const int SilverCape=0xc8ced0;
        void HingeDeck(string id,bool separate) {
            CrewHinge(id,out var p,out _);
            var old=origin;origin=p;
            Drum(far?8:18,1.59f,1.59f,-1.12f,-.54f,Shadow,41);
            Drum(far?8:20,1.18f,1.18f,-.61f,-.48f,Aluminium,41);
            Box(4.8f,3.96f,-1.27f,-.75f,Zinc,41,-2.14f);
            Box(2.65f,3.55f,-.67f,-.04f,Aluminium,41,-3.06f);
            for(int k=-1;k<=1;k+=2)
                Beam(V(-4.65f,-4.59f,k*1.45f),V(-.18f,-.98f,k*1.45f),.237f,Steel,41,6);
            if(id=="KSC39A")Boarding39();else BoardingCape(id=="CCS40");
            if(!separate)CapeArm(id);
            origin=old;
        }


        bool CapeMount(PadFamily family,string id,bool separateArm) {
            bool a=id=="KSC39A",b=id=="KSC39B",s=id=="CCS40",u=id=="CCS41";
            if(!((a || s) && family==PadFamily.Falcon || b && family==PadFamily.Artemis ||
                u && family==PadFamily.Atlas))return false;
            if(a || b) {
                // Separate crown blocks either side of the real north–south flame channel.
                var centre=a?V(20.55f,0,-7.8f):V(15.5f,0,2.4f);
                origin=centre;
                Crown(a);
                CrownEquipment(a);
                origin+=Vector3.up*Grade39;
                if(b) {
                    MobileBase(true);MobileTower(true);MobileSteel39();
                    Umbilical39(140,-2.2f,5.6f);Umbilical39(180,2.15f,5.6f);
                    Umbilical39(200,-1.5f,6.3f);Umbilical39(240,1.25f,6.55f);
                    Umbilical39(274,-3.24f,8.03f,true);Umbilical39(280,2.31f,7.61f);
                    for(int k=-1;k<=1;k+=2) {
                        Box(18.88f,5.54f,-1.09f,.014f,Girder,41,0,k*15.3f);
                        for(int i=-1;i<=1;i+=2)
                            Box(18.53f,.33f,-1.35f,.081f,Trim,41,0,k*15.3f+i*2.61f);
                    }
                } else {
                    Table(14,16,6.4f,6.6f,true);
                    // Longitudinal rail transporter behind the mount. Its two trunnions
                    // bear on the crosshead over the south end of the channel.
                    origin=centre+Vector3.up*Grade39;
                    yaw=Mathf.PI*.5f;
                    Erector39();yaw=0;
                    SupportTable(8.84f,7.96f);
                }
                origin=Vector3.zero;
                if(a) {
                    AccessTower(-9.42f,-9.13f,Grade39,247*Foot,12.42f,12,true);
                    HingeDeck(id,separateArm);
                    Water(-1,122.06f,107.76f,80.5f);
                    Service39A();
                } else {
                    Water(1,116.9f,126.35f,80.5f);
                    StormRing(new[]{V(-87.33f,0,-107.34f),V(140.21f,0,49.94f),V(-128.41f,0,78.57f)},152.38f,30.42f);
                    Service39B();
                }
            } else {
                // Cape pads have a low deck and a transverse, seaward exhaust.
                var axis=u?V(14.64f,0,3.01f):V(14.55f,0,3.48f);
                float top=u?Grade41:Grade40;
                origin=axis;yaw=-.1708f;
                CapeApron(top,u);
                ApronFinish(top,u);
                origin+=Vector3.up*top;
                if(s) {
                    Table(14,16,6.4f,6.6f,true);
                    yaw+=Mathf.PI*.5f;
                    Transporter40();
                    yaw-=Mathf.PI*.5f;
                } else {
                    Table(17,21,6.6f,7.8f,true);
                    AtlasPlatform41();
                }
                SupportTable(u?8.8f:7.32f,u?10.09f:8.04f);
                origin=Vector3.zero;yaw=0;
                if(s) {
                    AccessTower(-15.81f,6.02f,Grade40,79.6f,10.18f,11,false);
                    StormRing(new[]{V(-36,0,-57),V(41.96f,0,-70.81f),V(65.86f,0,51.9f),V(-13.06f,0,65.74f)},65.9f,18.32f);
                    Service40();
                } else {
                    AccessTower(-15.99f,3.28f,Grade41,200*Foot,7.72f,12,false);
                    StormRing(new[]{V(-33.88f,0,-56.21f),V(43.2f,0,-69.95f),V(66.01f,0,50.98f),V(-10.6f,0,62.34f)},88.4f,30.5f);
                    Service41();
                }
                HingeDeck(id,separateArm);
            }
            return true;
        }
        void SupportTable(float half,float end) {
            for(int k=-1;k<=1;k+=2) {
                Box(2*half+4.84f,3.12f,-1.52f,.031f,Hot,41,0,k*(end-1.18f));
                for(int s=-1;s<=1;s+=2) {
                    Box(2.16f,2.41f,-2.11f,.067f,Concrete,43,s*(half+.66f),k*(end-1.19f));
                    if(!far)Beam(V(s*(half+.47f),-.15f,k*end),V(s*(half-2.75f),2.97f,k*(end-1.34f)),.243f,Girder,41,6);
                }
            }
        }
        void AccessTower(float x,float z,float baseY,float height,float width,int stories,bool historic) {
            var old=origin;origin=V(x,baseY,z);
            bool dragon=baseY==Grade40;
            int landing=dragon?9:stories-1;
            float board=historic?212*Foot:dragon?62.7f:172*Foot;
            float r=width*.5f,pitch=(board-.58f)/landing;
            int paint=historic?0x292f36:dragon?0x282e33:0x4a5153;
            Box(width+2,width+2,-1.03f,.39f,Concrete,43);
            Box(width*.31f,width*.41f,.29f,historic?height-.55f:height+1.47f,historic?paint:0x838b90,40,-r*.31f,r*.27f);
            for(int i=0;i<4;i++) {
                float a=i*Mathf.PI*.5f;
                var n=Rotate(Vector3.forward,a);
                var t=Rotate(Vector3.right,a);
                var first=n*r-t*r;var last=n*r+t*r;
                Box(.72f,.72f,.08f,historic?height-.26f:height+1.81f,paint,41,first.x,first.z);
                for(int j=0;j<stories;j++) {
                    float lo=.58f+pitch*j,hi=lo+pitch;
                    var p=first+Vector3.up*lo;var q=last+Vector3.up*lo;
                    if(!historic && i==3 && j==landing) {
                        // Clear the actual offset boarding door in the eastern frame.
                        float gate=dragon?-2.51f:-.12f;
                        for(int k=-1;k<=1;k+=2){
                            var jamb=V(r,lo,gate+k*1.76f);
                            Beam(jamb,jamb+Vector3.up*pitch,.17f,paint,41,4);
                            Beam(V(r,lo,k*r),jamb+Vector3.up*pitch,.16f,paint,41,4);
                            GuardEdge(jamb,V(r,lo,k*r),paint);
                        }
                        continue;
                    }
                    if(historic && i==3 && j==stories-1) {
                        // A clear landing on the east face at the 212 ft boarding level.
                        Beam(p,p+t*4+Vector3.up*pitch,.24f,paint,41,4);
                        Beam(q,q-t*4+Vector3.up*pitch,.24f,paint,41,4);
                        continue;
                    }
                    Beam(p,q+Vector3.up*pitch,historic?.237f:.189f,paint,41,far?4:6);
                    if(!far || historic)Beam(q,p+Vector3.up*pitch,.181f,historic?paint:0x788388,41,4);
                    if(!far) {
                        var mid=(p+q)*.5f;
                        Beam(mid,mid+Vector3.up*pitch,.107f,Steel,41,4);
                        Beam(p+Vector3.up*(pitch*.5f),q+Vector3.up*(pitch*.5f),.104f,Zinc,41,4);
                        Beam(p+Vector3.up*(pitch-.68f),q+Vector3.up*(pitch-.68f),.13f,Girder,41,4);
                        for(int k=0;k<3;k++) {
                            var v=first+n*.084f+Vector3.up*(hi+.34f+k*.324f);
                            if(i!=3 || j!=landing-1)Beam(v,v+t*width,.051f,k==2?Rail:Steel,42,4);
                        }
                    }
                }
            }
            for(int j=0;j<=stories;j++) {
                float y=.58f+pitch*j;
                Box(width+.88f,width+.88f,y-.53f,y,paint,41);
                if(far)continue;
                for(int k=-1;k<=1;k+=2) {
                    Box(width+.99f,.191f,y-.21f,y+.1f,Zinc,41,0,k*(r+.4f));
                    Box(.195f,width+.99f,y-.21f,y+.1f,Zinc,41,k*(r+.39f));
                }
                if(j==stories)continue;
                // Switchback stairs behind the open face. Use complete flights,
                // seated stringers and a continuous guard around the half landing.
                float halfRise=pitch*.5f;
                int steps=Mathf.CeilToInt(halfRise/.185f);
                float rise=halfRise/steps,run=(width-2.2f)/steps;
                for(int k=0;k<2;k++) {
                    float xx=(k==0?-1:1)*(r-1.1f);
                    float start=y+k*halfRise,z0=-r+1.35f+k*1.29f;
                    for(int h=0;h<steps;h++) {
                        float x0=xx*(1-2*(h+.5f)/steps);
                        float y0=start+rise*(h+1);
                        Box(run+.016f,1.18f,y0-.083f,y0,Aluminium,41,x0,z0);
                    }
                    for(int t=-1;t<=1;t+=2){
                        float u=z0+t*.495f;
                        var low=V(xx,start-.042f,u);
                        var high=V(-xx,start+halfRise-.042f,u);
                        Beam(low,high,.126f,Girder,41,4);
                        if(t!=(k==0?-1:1))continue;
                        Beam(low+Vector3.up*1.072f,high+Vector3.up*1.072f,.047f,Rail,42,5);
                        Beam(low+Vector3.up*.61f,high+Vector3.up*.61f,.039f,Steel,41,4);
                        int posts=Mathf.CeilToInt(Mathf.Abs(xx)*2/1.53f);
                        for(int h=0;h<=posts;h++){
                            Vector3 p=Vector3.Lerp(low,high,h/(float)posts);
                            Beam(p,p+Vector3.up*1.08f,.051f,Zinc,41,4);
                        }
                    }
                    if(k==0){
                        float y0=y+halfRise;
                        Box(1.6f,2.64f,y0-.21f,y0,Aluminium,41,-xx,-r+2);
                        for(int t=-1;t<=1;t+=2){
                            float u=-r+2+t*(!historic && !dragon?1.03f:1.18f);
                            Beam(V(-xx,y0-.12f,u),V(r,y0-1.32f,u),.14f,Girder,41,4);
                        }
                    }
                }
            }
            for(int k=0;k<(far?2:6);k++) {
                float u=-r+1.18f+k*.68f;
                Beam(V(-r-.56f,.26f,u),V(-r-.56f,height-3.2f,u),k%3==0?.241f:.168f,k%2==0?Aluminium:Zinc,41,far?4:7);
            }
            Box(width+.62f,width+.62f,height-1.4f,height-.53f,paint,41);
            Box(3.65f,4.77f,height-.61f,height+1.72f,SilverCape,40,-r*.41f,0);
            if(!historic)CapeHead(dragon,height,r,board,pitch);
            if(historic) {
                FixedDeck39(height,r,pitch);
                // LC-39A's blanketed north faces and the retained white lightning mast.
                for(int side=0;side<2;side++) {
                    float a=side*Mathf.PI*.5f;var n=Rotate(Vector3.forward,a);var t=Rotate(Vector3.right,a);
                    for(int j=1;j<stories;j++) {
                        float y=.6f+j*pitch;
                        var p=n*(r+.515f)+Vector3.up*y;
                        var h=Vector3.up*(pitch-.66f);
                        Quad(p-t*r,p+t*r,p+t*r+h,p-t*r+h,j%3==1?0x33393f:0x2c3339,40);
                        // A folded top flashing and bottom return tie the fabric
                        // enclosure back to the beams, including the distant tier.
                        var inner=n*.43f;
                        var low=p-inner-Vector3.up*.094f;
                        var high=p+h-inner+Vector3.up*.18f;
                        Quad(p+t*r,p-t*r,low-t*r,low+t*r,0x30383e,41);
                        Quad(p-t*r+h,p+t*r+h,high+t*r,high-t*r,Zinc,41);
                        if(!far)for(int k=0;k<6;k++) {
                            var start=p+t*((k-2.5f)*width/6)+n*.097f;
                            Beam(start,start+h,.068f,0x70777b,41,4);
                        }
                    }
                }
                Drum(far?9:24,.83f,.63f,height-.58f,height+30.6f,Snow,42);
                Drum(far?8:18,.73f,.21f,height+30.59f,height+32.18f,AlloyCape,41);
                Beam(V(0,height+32.12f,0),V(0,height+34.95f,0),.15f,Dark,41,6);
                Box(6.14f,3.26f,height-.63f,height+.64f,Shadow,41,5.12f);
                for(int s=-1;s<=1;s+=2){
                    Beam(V(r-.85f,height-1.24f,1.17f*s),V(7.64f,height-.43f,1.17f*s),.165f,paint,41,4);
                    Box(.36f,.29f,height-1.2f,height+.05f,Zinc,41,r-.7f,s*1.17f);
                }
            }
            origin=old;
        }
        const int AlloyCape=0xb1b9bc;


        static Vector3 Lift(Vector3 p,float h) {p.y=h;return p;}
        void Facet(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 outwards,int col,int style=43) {
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),outwards)>0)Quad(a,b,c,d,col,style);
            else Quad(a,d,c,b,col,style);
        }
        void RoofFace(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int col,int style=43) {
            Facet(a,b,c,d,Vector3.up,col,style);
        }
        void Trace(Vector3 a,Vector3 b,float width,int col,int style=42) {
            Vector3 n=V(a.z-b.z,0,b.x-a.x).normalized*(width*.5f);
            RoofFace(a+n,b+n,b-n,a-n,col,style);
        }
        // The crown and tunnel floor keep their authored heights. Only the
        // outer embankment faces and the separate hall connection follow grade.
        float skirtFloor,factoryRise;
        void Crown(bool falcon) {
            float foot=Mathf.Min(-3.86f,skirtFloor);
            const float lip=8.84f,top=Grade39;
            float from=falcon?-63:-58,to=falcon?72:116.05f;
            int gunite=0xaaa9a1;
            // The aperture is open down to the refractory floor. Side retaining
            // walls run from the platform all the way to the north outlet.
            for(int k=-1;k<=1;k+=2) {
                float width=k<0?52.4f:39.8f,edge=width*k;
                float face=lip*k;
                float bank=edge+k*(k<0?24.5f:17.3f);
                Box(width-lip,to-from,-3.8f,top,gunite,43,(edge+face)*.5f,(to+from)*.5f);
                var a=V(edge,top,from);var b=V(edge,top,to);
                var c=V(bank,.063f,to);var d=V(bank,.063f,from);
                RoofFace(a,b,c,d,k<0?0x828450:0x858755,38);
                Facet(d,c,Lift(c,foot),Lift(d,foot),V(k,0,0),0x908b74);
                Facet(b,c,Lift(c,foot),Lift(b,foot),Vector3.forward,0x998f7f);
                Facet(a,d,Lift(d,foot),Lift(a,foot),-Vector3.forward,0x998f7f);
                Box(.31f,to-from,.12f,top-.23f,falcon?BrickRed:0xbea182,37,face+k*.11f,(from+to)*.5f);
                Box(.54f,to-from,top-.33f,top+.14f,Aluminium,41,face+k*.1f,(from+to)*.5f);
                for(int j=0;j<3;j++)BermStair39(bank,edge,from+(j+.66f)*(to-from)/3);
                // Flood and service pipe gallery on the crown shoulder.
                for(int j=0;j<(far?1:4);j++) {
                    float x=(width-3.4f-j*.89f)*k;
                    Beam(V(x,top+.88f,from+8),V(x,top+.88f,to-9),j==0?.41f:.27f,j%2==0?Snow:SilverCape,41,far?5:10);
                }
                int cells=(int)((to-from)/6.88f);
                for(int j=1;j<cells;j+=6) {
                    float z=from+j*(to-from)/cells;
                    var p=V(edge-k*1.2f,top,z);
                    Beam(p,p+Vector3.up*4.7f,.105f,Girder,41,far?4:6);
                    Box(1.06f,.44f,top+4.38f,top+4.88f,0xddd8b9,5,p.x,z);
                }
                if(far) {
                    // Preserve the main line's supports when the three smaller
                    // pipes and the rest of the near gallery are culled.
                    int intervals=falcon?8:11;
                    for(int j=0;j<=intervals;j++){
                        float z=Mathf.Lerp(from+10,to-11,j/(float)intervals);
                        Box(1.21f,.53f,top-.05f,top+.67f,0x747877,43,k*(width-3.4f),z);
                    }
                    continue;
                }
                for(int j=1;j<cells;j++) {
                    float z=from+j*(to-from)/cells;
                    if(j%2==0) {
                        Box(4.45f,.51f,top,top+.67f,0x747877,43,k*(width-4.76f),z);
                        Box(.17f,1.08f,top,top+.48f,Zinc,41,k*(width-.66f),z);
                    }
                    Box(.16f,.26f,.26f,top-.39f,falcon?0x625246:0x917c61,43,face-k*.065f,z);
                    Trace(V(face+k*.4f,top+.05f,z),V(edge,top+.05f,z),.09f,0x878784,43);
                }
                for(int j=1;j<=5;j++) {
                    float x=k*(lip+(width-lip)*j/6);
                    Trace(V(x,top+.055f,from),V(x,top+.055f,to),.082f,0x94938a,43);
                }
                for(int j=1;j<=12;j++) {
                    float y=j*.92f;
                    Box(.11f,to-from-.9f,y,y+.085f,falcon?0x8d6a53:0xb89873,37,face-k*.064f,(to+from)*.5f);
                }
            }
            Box(lip*2-.034f,to-from,-3.8f,.124f,falcon?0x6f6258:0x94887b,37,0,(from+to)*.5f);
            // Curved plate diverter surfaces. The two shoulders taper to a narrow crest.
            float last=-10,previous=top-1.13f;
            for(int k=0;k<(far?4:12);k++) {
                float t=(k+1)/(far?4f:12f);
                float z=-10+31.9f*t,y=.18f+(top-1.31f)*(1-t)*(1-t);
                RoofFace(V(-8.24f,previous,last),V(8.24f,previous,last),V(8.24f,y,z),V(-8.24f,y,z),Hot,41);
                for(int sign=-1;sign<=1;sign+=2) {
                    float x=sign*8.24f;
                    Facet(V(x,previous,last),V(x,y,z),V(x,.09f,z),V(x,.09f,last),V(sign,0,0),0x474646,41);
                }
                if(!far)Beam(V(-8.26f,y+.08f,z),V(8.26f,y+.08f,z),.089f,Girder,41,6);
                if(!falcon && !far) {
                    // Longitudinal breaks across the bolted steel courses.
                    for(int i=-3;i<=3;i++)
                        Trace(V(i*2.06f,previous+.047f,last),V(i*2.06f,y+.047f,z),.048f,0x252d33,41);
                }
                previous=y;last=z;
            }
            if(!falcon)Deflector39();
            else RoofFace(V(-8.24f,.13f,-28.6f),V(8.24f,.13f,-28.6f),V(8.24f,top-1.13f,-10),V(-8.24f,top-1.13f,-10),0x46494b,41);
            // The tail of the crawlerway descends to the ground. A shallow skirt
            // makes the edges tolerant of small differences in local terrain.
            float run=falcon?199.7f:225;
            Box(2*lip,19.41f,-3.34f,top,Concrete,43,0,from+9.7f);
            RampTrack(0,from,run,Grade39,18.31f,falcon);
            if(falcon) {
                float length=425-run+from;
                if(length>0)FlatTrack(0,from-run,length+.99f,13.07f,true,-6.11f,factoryRise);
            }
        }
        void FlatTrack(float x,float z,float len,float half,bool rail,float offset=0,float rise=0) {
            float foot=Mathf.Min(-3.7f,skirtFloor);
            var a=V(x-half,.078f,z);var b=V(x+half,.078f,z);
            var c=b+V(offset,rise,-len);var d=a+V(offset,rise,-len);
            RoofFace(a,b,c,d,Gravel,43);
            Facet(a,d,Lift(d,foot+rise),Lift(a,foot),-Vector3.right,Concrete,43);
            Facet(b,c,Lift(c,foot+rise),Lift(b,foot),Vector3.right,Concrete,43);
            for(int s=-1;s<=1;s+=2) {
                float q=x+s*6.4f;
                Trace(V(q,.123f,z),V(q+offset,.123f+rise,z-len),rail?4.14f:8.36f,rail?0x9a9894:0xc8b9a7,43);
                if(rail)for(int k=-1;k<=1;k+=2) {
                    float r=q+k*1.05f;
                    Beam(V(r,.213f,z),V(r+offset,.213f+rise,z-len),.126f,Girder,41,4);
                }
            }
        }
        void RampTrack(float x,float z,float run,float top,float half,bool rail) {
            float toe=z-run,foot=Mathf.Min(-3.72f,skirtFloor);
            RoofFace(V(x-half,top,z),V(x+half,top,z),V(x+half,.09f,toe),V(x-half,.09f,toe),Gravel,43);
            for(int k=-1;k<=1;k+=2) {
                var a=V(x+half*k,top,z);var b=V(x+half*k,.09f,toe);
                var c=V(x+(half+20)*k,.04f,z);var d=V(x+(half+1.77f)*k,.04f,toe);
                // The toe is narrower than the head of this bank. Keep the
                // existing diagonal, but give each slope its own normal.
                m.Tri(World(a),World(k<0?b:c),World(d),0x8c8c63,38);
                m.Tri(World(a),World(d),World(k<0?c:b),0x8c8c63,38);
                Facet(c,d,Lift(d,foot),Lift(c,foot),V(k,0,0),0x8e8b74,38);
                float q=x+k*6.4f;
                Trace(V(q,top+.051f,z),V(q,.16f,toe),rail?4.14f:8.36f,rail?0x929494:0xc7bdac,43);
                if(rail)for(int j=-1;j<=1;j+=2) {
                    float r=q+j*1.05f;
                    Beam(V(r,top+.167f,z),V(r,.23f,toe),.126f,Girder,41,4);
                }
                if(!far)for(int j=0;j<18;j++) {
                    var u=Vector3.Lerp(a,b,(j+.5f)/18);
                    Beam(u,u+Vector3.up*.83f,.094f,Steel,41,5);
                    Box(.21f,.37f,u.y+.71f,u.y+.92f,0xe1c070,5,u.x,u.z);
                }
            }
        }
        float serviceFoot;
        void CapeApron(float top,bool atlas) {
            float last=atlas?58.8f:75,back=atlas?-67:-64;
            // The outer equipment yards are beyond the surveyed main slab.
            // Seat their existing footings another half metre into the slope.
            serviceFoot=skirtFloor-.5f;
            float foot=Mathf.Min(-3.87f,skirtFloor);
            const float half=7.94f;
            // North and south shoulders, west hinge footing and an open east mouth.
            Box(-back-4.21f,half*2,foot,top,Concrete,43,(back-4.21f)*.5f,0);
            for(int k=-1;k<=1;k+=2) {
                float z=k*31.4f;
                Box(34-back,31.4f-half,foot,top,Concrete,43,(back+34)*.5f,k*(31.4f+half)*.5f);
                Box(last+4.21f,.75f,foot,top-.27f,0x928477,43,(last-4.21f)*.5f,k*half);
                Box(last+4.21f,.51f,top-.28f,top+.106f,Zinc,41,(last-4.21f)*.5f,k*half);
                // Close all three free edges of the sloping shoulders down to
                // the surveyed skirt floor. Do not cover the exhaust channel.
                var w=V(back,top,z);var e=V(34,top,z);
                var f=V(38,.054f,k*43.6f);var g=V(back-7,.054f,k*43.6f);
                RoofFace(w,e,f,g,0x828862,38);
                Facet(w,g,Lift(g,foot),Lift(w,foot),-Vector3.right,0x89876e,38);
                Facet(e,f,Lift(f,foot),Lift(e,foot),Vector3.right,0x89876e,38);
                Facet(f,g,Lift(g,foot),Lift(f,foot),V(0,0,k),0x89876e,38);
                if(far)continue;
                for(int i=1;i<=6;i++) {
                    float x=back+i*(34-back)/7;
                    Trace(V(x,top+.046f,k*half),V(x,top+.046f,z),.096f,0x8c8d87,43);
                }
                for(int j=0;j<7;j++) {
                    float x=-2+(last+1)*j/7f;
                    Box(.31f,.95f,.031f,top-.24f,0x81786c,43,x,k*half);
                }
            }
            Box(last+4.21f,2*half,foot,.104f,0x75655a,37,(last-4.21f)*.5f);
            RoofFace(V(-4.25f,top-.48f,-7.35f),V(-4.25f,top-.48f,7.35f),V(15,.15f,7.35f),V(15,.15f,-7.35f),Hot,41);
            RampTrack(0,-31.37f,atlas?101f:91f,top,13.23f,true);
            if(!atlas)FlatTrack(0,-122.37f,44,10.36f,true);
            float toe=atlas?-132.37f:-122.37f;
            var left=V(-13.23f,.09f,toe);var right=V(13.23f,.09f,toe);
            Facet(left,right,Lift(right,foot),Lift(left,foot),-Vector3.forward,Concrete,43);
            for(int k=-1;k<=1;k+=2) {
                var inner=V(k*13.23f,.09f,toe);var outer=V(k*15,.04f,toe);
                Facet(inner,outer,Lift(outer,foot),Lift(inner,foot),-Vector3.forward,0x8e8b74,38);
            }
            if(!atlas) {
                var p=V(-10.36f,.078f,-166.37f);var q=V(10.36f,.078f,-166.37f);
                Facet(p,q,Lift(q,foot),Lift(p,foot),-Vector3.forward,Concrete,43);
            }
        }


        void StormRing(Vector3[] poles,float steelTop,float rod) {
            for(int i=0;i<poles.Length;i++) {
                var a=poles[i];var b=poles[(i+1)%poles.Length];
                Pylon(a,steelTop,rod);
                int count=far?3:16;
                float sag=(a-b).magnitude*.026f;
                Vector3 Point(float t) {
                    return Vector3.Lerp(a,b,t)+Vector3.up*(steelTop+rod-.19f-sag*4*t*(1-t));
                }
                for(int j=0;j<count;j++) {
                    var p=Point(j/(float)count);var q=Point((j+1f)/count);
                    Beam(p,q,far?.126f:.082f,0x646d75,41,4);
                }
            }
        }
        void Pylon(Vector3 centre,float steelTop,float rod) {
            var old=origin;origin=centre;
            bool large=steelTop>120;
            float half=large?5.88f:4.1f;
            int count=far?5:large?17:12;
            float pitch=steelTop/count;
            Vector3 Corner(int i,float y) {
                float t=Mathf.Min(1,y/(steelTop*.73f));
                float x=half*(1-.645f*t);
                return Rotate(V(x,y,x),i*Mathf.PI*.5f+.16f);
            }
            for(int i=0;i<4;i++) {
                var foot=Corner(i,0);
                Box(3.47f,3.47f,Mathf.Min(-4.6f,serviceFoot),.53f,Concrete,43,foot.x,foot.z,.16f);
                Drum(far?6:12,1.24f,.85f,.52f,1.94f,Gravel,43,foot.x,foot.z);
                for(int k=0;k<count;k++) {
                    float y=k*pitch;
                    var a=Corner(i,y);var b=Corner(i+1,y);
                    var c=Corner(i+1,y+pitch);var d=Corner(i,y+pitch);
                    float size=large?.277f:.216f;
                    Beam(a,d,size,Zinc,41,far?4:6);
                    Beam(c,d,size*.67f,0x9ca6ad,41,4);
                    if(k%2==0 || !far)Beam(a,c,size*.54f,0x89969e,41,4);
                    if(k%2==1 || !far)Beam(b,d,size*.54f,0x839099,41,4);
                    if(!far && k%2==0) {
                        var u=(a+d)*.5f;var v=(b+c)*.5f;
                        Beam(u,v,.104f,Zinc,41,4);
                    }
                }
            }
            Drum(far?8:20,.88f,.72f,steelTop-.3f,steelTop+rod-.77f,Snow,42);
            Drum(far?8:14,.81f,.48f,steelTop+rod-.77f,steelTop+rod,SilverCape,41);
            Drum(6,.32f,.16f,steelTop+rod,steelTop+rod+.76f,0xe04030,5);
            float size2=half*.86f;
            Box(size2,size2,steelTop-.45f,steelTop+.14f,Aluminium,41,0,0,.16f);
            if(!far) {
                // Internal access spine, intermediate rest cages and the mast-head rail.
                Beam(V(.54f,.11f,0),V(.54f,steelTop-.01f,0),.152f,Aluminium,41,6);
                Beam(V(-.54f,.11f,0),V(-.54f,steelTop-.01f,0),.152f,Aluminium,41,6);
                for(float y=.48f;y<steelTop-1;y+=1.16f)
                    Beam(V(-.53f,y,0),V(.53f,y,0),.059f,Steel,41,4);
                for(int i=1;i<=count;i++) {
                    if(i%3!=0 && i!=count)continue;
                    float y=pitch*i;
                    Box(2.91f,2.47f,y-.2f,y,0x909ba3,41);
                    for(int k=0;k<4;k++) {
                        var a=Corner(k,y);var b=Corner(k+1,y);
                        Beam(a,a+Vector3.up*1.06f,.076f,SilverCape,41,4);
                        Beam(a+Vector3.up*1.06f,b+Vector3.up*1.06f,.061f,SilverCape,41,4);
                    }
                }
            }
            origin=old;
        }
        void Water(int side,float x,float z,float height) {
            // Retain the existing open, eight-legged sound suppression reservoir.
            // The mapped height includes the upper vent. Re-centre its survey node.
            var old=origin;float f=factor;
            factor=height/87.65f;origin=V(x-43*factor,0,z-19*factor);
            WaterTower39();origin=old;factor=f;
            Box(22.43f,21.9f,-3.95f,.062f,Concrete,43,x,z);
            CapeHut(x-22.54f,z,10.52f,6.4f,4.35f,0,false);
            if(far)return;
            var start=V(x-25.5f,1.21f,z);
            var turn=V(x-46.7f,1.21f,z);
            var end=V(x-46.7f,1.21f,z-(side>0?51.3f:65.7f));
            for(int j=0;j<2;j++) {
                var dz=V(0,0,j*.83f);var dx=V(j*.83f,0,0);
                Beam(start+dz,turn+dz+dx,.347f,Snow,42,9);
                Beam(turn+dz+dx,end+dx,.347f,Snow,42,9);
            }
            for(int j=0;j<=6;j++) {
                var a=Vector3.Lerp(turn,end,j/6f);
                Box(2.41f,.44f,-1.79f,1.02f,Concrete,43,a.x+.43f,a.z);
            }
        }


        // Secondary structure on the decks. Keep the channel floor visible under
        // the mount rather than paving across the exhaust or bridging it with rails.
        void Grab(Vector3 a,Vector3 b,int color) {
            if(far)return;
            int n=Math.Max(1,(int)Math.Ceiling((b-a).magnitude/2.8f));
            for(int j=0;j<=n;j++) {
                var p=Vector3.Lerp(a,b,j/(float)n);
                Beam(p,p+Vector3.up*1.09f,.064f,color,42,4);
            }
            Beam(a+Vector3.up*.57f,b+Vector3.up*.57f,.046f,color,42,4);
            Beam(a+Vector3.up*1.07f,b+Vector3.up*1.07f,.057f,color,42,4);
        }
        void Cabinet(float x,float z,float y,float w,float d,float h,int col) {
            Box(w+.33f,d+.33f,y-.06f,y+.24f,0x858681,43,x,z);
            Box(w,d,y+.21f,y+h,col,40,x,z);
            Box(w+.26f,d+.26f,y+h-.08f,y+h+.19f,0x909a9f,41,x,z);
            if(far)return;
            for(int s=-1;s<=1;s+=2) {
                var p=V(x-w*.42f,y+.42f,z+s*(d*.5f+.06f));var q=p+Vector3.right*(w*.84f);
                var v=Vector3.up*(h-.8f);
                Facet(p,q,q+v,p+v,s*Vector3.forward,0x525d62,40);
                for(float t=.21f;t<h-.81f;t+=.283f) {
                    var a=p+Vector3.up*t+V(0,0,s*.064f);
                    var b=a+Vector3.right*(w*.84f);
                    Facet(a,b,b+Vector3.up*.081f,a+Vector3.up*.081f,s*Vector3.forward,SilverCape,41);
                }
            }
        }
        void CrownEquipment(bool falcon) {
            float y=Grade39;
            float stop=falcon?-7.01f:-23.61f;
            float tail=falcon?-43.52f:-38.61f;
            Box(18.64f,stop-tail,y-1.34f,y+.025f,0x8a8f8e,43,0,(tail+stop)*.5f);
            for(int s=-1;s<=1;s+=2) {
                float edge=s*9.46f;
                // Heavy crosshead for the transporter, with no face across the flame slot.
                Box(1.24f,33.8f,y-1.86f,y+.23f,Girder,41,s*8.47f,-6.3f);
                if(falcon) {
                    Box(1.37f,36.55f,y+.06f,y+.38f,Hot,41,s*5.98f,-25.57f);
                    for(int k=-1;k<=1;k+=2)
                        Beam(V(s*6.4f+k*1.05f,y+.17f,-63),V(s*6.4f+k*1.05f,y+.17f,-9.12f),.119f,Girder,41,4);
                }
                if(!far) {
                    Grab(V(edge,y,24),V(edge,y,falcon?71:114),0xb2b9b7);
                    Grab(V(edge,y,falcon?-62:-57),V(edge,y,-24),0xb2b9b7);
                    float q=s*(s<0?35:25);
                    Trace(V(q,y+.077f,falcon?-62:-57),V(q,y+.077f,falcon?71:114),.24f,0xdbcc9e);
                    for(int j=0;j<9;j++) {
                        float z=-51+j*13.82f;
                        if(Math.Abs(z)<17)continue;
                        Cabinet(q+4.36f*s,z,y,2.76f,2.17f,1.86f,j%2==0?Snow:Aluminium);
                        TubeStep(q+4.36f*s,z+2.4f,y,s);
                    }
                    for(int j=0;s>0 && j<9;j++) {
                        float z=stop-1.47f-(stop-tail-2.89f)*j/8;
                        Box(17.3f,.38f,y-1.47f,y-.87f,Girder,41,0,z);
                        Trace(V(-8.3f,y+.079f,z),V(8.3f,y+.079f,z),.1f,0x666c6e,41);
                    }
                    for(int j=0;j<2;j++) {
                        float z=j==0?-34.54f:33.21f;
                        Beam(V(s*10.83f,y+.38f,z),V(s*30.83f,y+.38f,z),.29f,0xc4ccca,41,8);
                        Beam(V(s*10.83f,y+.38f,z),V(s*10.83f,y+.38f,z+(j==0?7.1f:-9.35f)),.29f,0xc4ccca,41,8);
                    }
                }
            }
            if(falcon) {
                // Bearings and the rail stop beneath the strongback, set south of the engine axis.
                Box(16.78f,2.9f,y-1.47f,y+.09f,Hot,41,0,-5.77f);
                Box(14.94f,2.23f,y-1.13f,y+.11f,Hot,41,0,-16.2f);
                Box(6.75f,6.3f,y+.05f,y+2.63f,0x636b6e,41,-20.13f,13.91f);
                if(!far) {
                    for(int k=-1;k<=1;k+=2) {
                        for(int j=0;j<5;j++) {
                            float z=-14.1f-j*3.92f;
                            Beam(V(k*5.6f,y+.49f,z),V(k*7.84f,y+.49f,z),.38f,Girder,41,7);
                        }
                        for(int foot=-1;foot<=1;foot+=2)
                            Box(2.36f,.72f,y-.12f,y+.31f,Girder,41,k*10.83f,1.4f+foot*3.4f);
                        Box(2.2f,8.6f,y+.16f,y+2.86f,Aluminium,41,k*10.83f,1.4f);
                        Grab(V(k*11.81f,y+2.89f,-2.66f),V(k*11.81f,y+2.89f,5.42f),Rail);
                    }
                }
            }
            if(far)return;
            Cabinet(29.79f,-43.3f,y,6.32f,3.88f,3.45f,0x929b9e);
            Cabinet(27.4f,32.2f,y,5.31f,4.71f,3.38f,0xb8bdbf);
            // South retaining wall and truck doors are on the two shoulders, away from the ramp.
            float face=falcon?-63:-58;
            for(int s=-1;s<=1;s+=2)for(int j=0;j<2;j++) {
                float x=(25.1f+j*8.39f)*s;
                Box(6.34f,.27f,.1f,6.64f,0x777c7b,40,x,face-.11f);
                Box(7.19f,1.86f,6.44f,6.94f,Aluminium,41,x,face-.72f);
                for(int r=1;r<9;r++)Box(6.11f,.096f,.34f+r*.68f,.42f+r*.68f,0x969a97,41,x,face-.29f);
            }
        }
        void TubeStep(float x,float z,float y,float s) {
            var p=V(x,y,z);var q=p+Vector3.up*1.84f;
            Beam(p,q,.136f,Steel,41,8);
            Beam(q,q+Vector3.right*s*1.13f,.137f,SilverCape,41,7);
            Drum(10,.26f,.25f,y+1.14f,y+1.37f,BrickRed,41,x,z);
        }
        void ApronFinish(float y,bool atlas) {
            // Broad head wall below the vehicle table. It backs onto the west service level.
            Box(6.53f,16.11f,y-.92f,y+.054f,Hot,41,-7.351f,0);
            Box(14.24f,13.53f,y-1.12f,y+.06f,0x626e71,41,0,-13.55f);
            for(int k=-1;k<=1;k+=2) {
                Box(16.05f,1.72f,y-.72f,y+.11f,Hot,41,.05f,k*7.74f);
                float a=atlas?58.55f:74.54f;
                var p=V(8.24f,y+.13f,k*8.2f);var q=V(a,y+.13f,k*8.2f);
                Grab(p,q,SilverCape);
                Beam(V(5.18f,y+.42f,k*9.27f),V(a-.3f,y+.42f,k*9.27f),.24f,Aluminium,41,far?4:8);
                // Anchor both service lines to the channel walls beyond the crown.
                for(int j=0;j<6;j++) {
                    float x=30+(a-30)*j/5f;
                    Box(.49f,2.07f,-.86f,y+.23f,0x8a8881,43,x,k*8.66f);
                }
                if(far)continue;
                for(int t=0;t<6;t++) {
                    float x=-47.1f+t*13.51f;
                    Trace(V(x,y+.068f,k*11),V(x+5.71f,y+.068f,k*11),.21f,0xe5c97f);
                }
                for(int t=0;t<4;t++) {
                    float x=-51.42f+t*17.55f;
                    Cabinet(x,24.14f*k,y,5.43f,2.96f,2.56f,0xaeb9b5);
                    TubeStep(x-4.12f,24.32f*k,y,.91f);
                }
                for(int t=0;t<3;t++) {
                    float x=k*(9.71f+t*.72f);
                    Beam(V(x,y+.73f,-29),V(x,y+.73f,-5.38f),.194f,t==0?Snow:Steel,41,8);
                    Beam(V(x,y+.73f,-5.38f),V(x,y+5.24f,-5.38f),.194f,Aluminium,41,7);
                }
                // Carry the three return lines over shared sleepers. The
                // risers end in a bracket just behind the service face.
                for(int j=0;j<4;j++){
                    float z=-27.8f+7.11f*j;
                    Box(2.47f,.52f,y-.26f,y+.43f,Concrete,43,k*10.43f,z);
                    Box(2.58f,.28f,y+.38f,y+.67f,Girder,41,k*10.43f,z);
                }
                Box(2.31f,.22f,y+4.32f,y+4.61f,Steel,41,k*10.43f,-5.56f);
                Box(.47f,19.04f,y-.27f,y+.76f,Aluminium,41,26.32f,k*20.3f);
                Grab(V(26.32f,y+.76f,k*11.04f),V(26.32f,y+.76f,k*29.6f),0xb4b3aa);
            }
            if(far)return;
            for(int s=-1;s<=1;s+=2) {
                float x=6.4f*s;
                for(int k=-1;k<=1;k+=2)Beam(V(x+1.05f*k,y+.18f,-31.37f),V(x+1.05f*k,y+.18f,-8.45f),.124f,Girder,41,5);
            }
        }


        void CapeHut(float x,float z,float w,float d,float h,float angle,bool vents) {
            var old=origin;float theta=yaw;
            origin=V(x,0,z);yaw=angle;
            Box(w+1.64f,d+1.62f,Mathf.Min(-3.33f,serviceFoot),.21f,Gravel,43);
            Box(w,d,.2f,h,vents?0xb5b9b9:0xdddcd1,40);
            Box(w+.55f,d+.55f,h-.25f,h+.19f,0x899092,41);
            if(!far) {
                int n=Math.Max(2,(int)Math.Round(w/5.41f));
                for(int side=-1;side<=1;side+=2) {
                    for(int i=0;i<n;i++) {
                        float u=w*((i+.5f)/n-.5f),v=(d*.5f+.044f)*side;
                        float lo=i%2==0?.23f:h*.46f;
                        Box(w*.62f/n,.105f,lo,h*.83f,i==0?Zinc:Shadow,41,u,v);
                        if(vents)for(int j=1;j<6;j++)
                            Box(w*.64f/n,.102f,lo+(h*.83f-lo)*j/6,lo+(h*.83f-lo)*j/6+.094f,Aluminium,41,u,v+.075f*side);
                    }
                }
                Box(w*.27f,d*.46f,h+.18f,h+1.27f,Zinc,40,-.19f*w,0);
                Box(w*.28f,d*.49f,h+1.24f,h+1.39f,Aluminium,42,-.19f*w,0);
            }
            origin=old;yaw=theta;
        }
        void Bullet(float x,float z,float run,float radius,float angle) {
            var old=origin;float theta=yaw;
            origin=V(x,0,z);yaw=angle;
            float y=radius+1.41f,l=run*.5f-radius;
            int steps=far?8:20;
            Beam(V(-l,y,0),V(l,y,0),radius,Snow,42,steps);
            for(int s=-1;s<=1;s+=2) {
                int n=far?2:5;
                for(int i=0;i<n;i++) {
                    float u=i*.5f*Mathf.PI/n,v=(i+1)*.5f*Mathf.PI/n;
                    float p=s*(l+radius*Mathf.Sin(u)),q=s*(l+radius*Mathf.Sin(v));
                    float a=radius*Mathf.Cos(u),b=radius*Mathf.Cos(v);
                    for(int j=0;j<steps;j++) {
                        float f=j*2*Mathf.PI/steps,g=(j+1)*2*Mathf.PI/steps;
                        Vector3 Pt(float pos,float r,float az)=>V(pos,y+r*Mathf.Cos(az),r*Mathf.Sin(az));
                        var u1=Pt(p,a,f);var u2=Pt(p,a,g);
                        if(i==n-1) {
                            var c=V(q,y,0);
                            if(s>0)m.Tri(World(u1),World(u2),World(c),Snow,42);
                            else m.Tri(World(u2),World(u1),World(c),Snow,42);
                        } else Facet(u1,u2,Pt(q,b,g),Pt(q,b,f),V(s,0,0),Snow,42);
                    }
                }
                float t=s*l*.64f;
                Box(1.18f,radius*1.66f,Mathf.Min(-3.55f,serviceFoot),1.93f,Concrete,43,t,0);
                if(far)continue;
                Beam(V(t-.16f,y,0),V(t+.16f,y,0),radius+.083f,Steel,41,steps);
                Beam(V(s*(l+radius*.91f),y,0),V(s*(l+radius+.86f),y,0),.22f,Zinc,41,8);
                for(int k=0;k<3;k++) {
                    float u=.5f+.2f*k;
                    float v=s*(l+radius*u);
                    float lip=y+radius*Mathf.Sqrt(1-u*u);
                    Beam(V(v,lip-.18f,0),V(v,lip+.43f,0),.083f,Steel,41,6);
                    Beam(V(v,lip+.32f,0),V(v,lip+.41f,0),.151f,Aluminium,41,8);
                }
            }
            origin=old;yaw=theta;
        }
        void SphereStore(float x,float z,float r) {
            var old=origin;origin=V(x,0,z);
            int count=far?8:18;
            Drum(count+4,r*1.19f,r*1.19f,Mathf.Min(-3.6f,serviceFoot),.25f,Gravel,43);
            float y=r*1.48f;
            for(int j=0;j<8;j++) {
                var p=Polar(r*.72f,.13f,j*Mathf.PI/4);
                Beam(p,Lift(p,r*1.04f),.39f,SilverCape,41,far?4:7);
                var q=Polar(r*.72f,r*.98f,(j+1)*Mathf.PI/4);
                Beam(p,q,.127f,Steel,41,4);
            }
            Ball(0,y,0,r,r,Snow,42,count);
            Drum(count*2,r*1.008f,r*1.008f,y-.14f,y+.14f,SilverCape,41);
            Drum(count,r*.14f,r*.14f,y+r-.12f,y+r+.93f,Insulation,41);
            if(!far)for(int i=0;i<24;i++) {
                var a=Polar(r*1.07f,y,i*Mathf.PI/12);
                var b=Polar(r*1.07f,y,(i+1)*Mathf.PI/12);
                // The service walk bears on the equatorial band. Its open
                // brackets keep the silhouette clear against the tank.
                var inside=Polar(r*.982f,y,i*Mathf.PI/12);
                var next=Polar(r*.982f,y,(i+1)*Mathf.PI/12);
                RoofFace(inside,a,b,next,0x969fa2,41);
                if((i&1)==0)Beam(inside-Vector3.up*.64f,a,.081f,Steel,41,5);
                Beam(a,b,.18f,Aluminium,41,5);
                Beam(a,a+Vector3.up*1.08f,.072f,Steel,41,4);
                Beam(a+Vector3.up*1.08f,b+Vector3.up*1.08f,.079f,Steel,41,4);
            }
            origin=old;
        }
        void Service39A() {
            CapeHut(-90.8f,23.18f,12.31f,5.9f,4.81f,0,true);
            // The elevator is inside the retained steel tower. Keep the service
            // side exposed and reserve the upper outboard balcony for boarding.
            if(far)return;
            for(int j=0;j<3;j++) {
                var a=V(-26.15f+j*1.08f,Grade39+1.31f,-45);
                Beam(a,a+V(0,0,81),.325f,j==0?Snow:Zinc,41,8);
                for(int k=0;k<7;k++) {
                    var p=a+V(0,0,k*12.81f);
                    Box(.63f,.39f,Grade39,Grade39+1.08f,Girder,41,p.x,p.z);
                }
            }
        }
        void Service39B() {
            CapeHut(-96.02f,41.9f,13.83f,8.27f,4.6f,.01f,true);
            CapeHut(99.24f,42.97f,11.7f,9.08f,4.73f,.009f,false);
            Box(13.37f,11.14f,Grade39,Grade39+4.55f,0xa9afae,43,-20.08f,34.04f);
            Box(14.22f,11.54f,Grade39+4.45f,Grade39+4.88f,0x888d8e,41,-20.08f,34.04f);
            if(far)return;
            for(int j=0;j<6;j++) {
                float x=-25.23f+j*2.01f;
                Box(1.39f,.095f,Grade39+.64f,Grade39+3.8f,Shadow,41,x,39.64f);
            }
        }
        void Service40() {
            CapeHut(-62.74f,10.1f,24.91f,6.64f,6.32f,1.399f,true);
            Bullet(-56.97f,-74.14f,22.83f,1.53f,-.164f);
            Bullet(57.77f,-72.2f,32.32f,1.92f,1.085f);
            Bullet(68.84f,-95.07f,18.8f,1.92f,.741f);
            Bullet(114.92f,-81.23f,29.92f,1.92f,.757f);
            SphereStore(93,-85,6.46f);
            // Split-sided low service building on the south-west perimeter of the launch area.
            CapeHut(5.16f,104.28f,11.93f,6.93f,4.84f,1.39f,false);
        }
        void Service41() {
            SphereStore(121.84f,79.11f,9.52f);
            Bullet(-62.36f,-50.25f,27.58f,1.92f,1.405f);
            Bullet(-90.19f,-68.05f,53.7f,1.86f,1.391f);
            for(int i=0;i<3;i++)Bullet(-44.1f+5.12f*i,87.31f+3.71f*i,45.1f,1.95f,2.238f);
            Bullet(92.87f,-74.83f,31.84f,1.93f,.761f);
            CapeHut(-67.46f,44.01f,14.05f,10.91f,4.58f,1.381f,true);
            // A/C shelter roof and the louvred service elevation on the west shoulder.
            Box(35,16,Grade41-.25f,Grade41+4.89f,0xb2b4ac,43,-41.1f,9.05f,-.206f);
            Box(36.73f,17.6f,Grade41+4.76f,Grade41+5.15f,Snow,42,-41.1f,9.05f,-.206f);
        }
    }
}
