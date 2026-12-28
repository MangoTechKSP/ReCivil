using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        // Midpoint of the two carriageways in Atlas 4824/6160. Local +X points
        // towards Brooklyn, +Z upriver. All ordinates are above sea level.
        public static readonly Mark Brooklyn=new Mark("BrooklynBridge","Brooklyn Bridge",
            40.7056991,-73.9963476,530,96.1f,-46.261f);
        const float BBPier=1595.5f*.3048f*.5f, BBEnd=BBPier+930*.3048f;
        const int BBStone=0xb4a58d, BBTrim=0xd1c3aa, BBShadow=0x837761;
        const int BBTruss=0x734b38, BBIron=0x49372d, BBWire=0x544b43;

        public static float BrooklynRoad(float x)
        {
            // 135 ft at the bottom chord of the central span. The tangent of
            // the parabolic crown continues into each land span.
            const float crown=135*.3048f+2.8f,drop=crown-36.35f;
            float u=Mathf.Abs(x)/BBPier;
            return crown-drop*(u<1?u*u:2*u-1);
        }

        void BrooklynBridge()
        {
            int main=far?16:48,land=far?8:28;
            float seed=m.Seed;
            for(int s=-1;s<=1;s+=2){
                BBTower(s*BBPier);
                BBAnchor(s);
            }
            // Keeping the tower stations at segment boundaries prevents a
            // segment spanning the saddle and clipping through the stonework.
            BBSpan(-BBEnd,-BBPier,land);
            BBSpan(-BBPier,BBPier,main);
            BBSpan(BBPier,BBEnd,land);
            m.Seed=seed;
        }

        void BBTower(float x)
        {
            const float spring=61.15f,top=74.35f,half=5.14f,arch=7.74f;
            float depth=x<0?10.95f:10.4f;
            // Battered granite pier, projecting ledges and three vertical
            // shafts. The open spaces above the road are actual through holes.
            Loft(Rect(18.2f,43,-12,x),Rect(17.98f,42.67f,1.4f,x),BBShadow,15,false);
            Loft(Rect(17.98f,42.67f,1.4f,x),Rect(depth+2.5f,36,32.3f,x),BBStone,15,false);
            Box(depth+3.25f,37,32.3f,33.5f,BBTrim,15,x);
            Box(depth+1.7f,35.8f,33.5f,35.68f,BBStone,15,x);
            for(int s=-1;s<=1;s++){
                float z=s*15.13f,w=s==0?5.2f:4.5f;
                Box(depth,w,35.68f,top,BBStone,15,x,z);
                if(far)continue;
                for(int sign=-1;sign<=1;sign+=2){
                    float fx=x+sign*depth*.5f;
                    Loft(Rect(2.6f,w-.18f,36.21f,fx,z),Rect(1.36f,w-.79f,68.5f,fx,z),0xa59580,15);
                    Loft(Rect(1.36f,w-.79f,68.5f,fx,z),Rect(.28f,w-1.3f,70,fx,z),BBTrim,15);
                    Box(2.14f,w-.32f,spring-.72f,spring,BBTrim,15,fx,z);
                    Box(1.65f,w-.62f,65.2f,65.66f,BBShadow,15,fx,z);
                    Box(.36f,2.55f,45,48.9f,BBShadow,0,fx+1.12f*sign,z);
                    Box(.32f,2.17f,45.23f,48.67f,0x514231,0,fx+1.18f*sign,z);
                }
            }
            // Each pointed arch consists of two circular arcs of 46 ft
            // radius. Generate intrados, stone spandrels and raised voussoirs.
            const float radius=46*.3048f;
            float angle=Mathf.Acos(1-half/radius);
            int cuts=far?4:12;
            for(int side=-1;side<=1;side+=2)
            for(int hand=-1;hand<=1;hand+=2){
                Vector3 Point(float t,float plane,float trim=0){
                    float a=angle*t;
                    float z=side*arch+hand*(half-radius*(1-Mathf.Cos(a))+trim*(1-t));
                    return V(x+plane,spring+radius*Mathf.Sin(a)+trim*t,z);
                }
                for(int i=0;i<cuts;i++){
                    float ta=(float)i/cuts,tb=(i+1f)/cuts;
                    float d=.5f*depth;
                    var a=Point(ta,-d);var b=Point(tb,-d);
                    var c=Point(tb,d);var e=Point(ta,d);
                    if(hand==1)Quad(a,b,c,e,BBShadow,15);
                    else Quad(e,c,b,a,BBShadow,15);
                    for(int f=-1;f<=1;f+=2){
                        var u=Point(ta,f*d);var v=Point(tb,f*d);
                        if(f*hand<0){var tmp=u;u=v;v=tmp;}
                        Quad(u,v,V(v.x,top,v.z),V(u.x,top,u.z),BBStone,15);
                        if(far)continue;
                        float lift=f*(d+.19f);
                        float band=i%2==0?1.04f:.87f;
                        Quad(Point(ta,lift),Point(tb,lift),Point(tb,lift,band),Point(ta,lift,band),
                             i%3==0?0xc1af94:BBTrim);
                        Quad(Point(ta,f*d),Point(tb,f*d),Point(tb,lift),Point(ta,lift),BBShadow);
                        Quad(Point(ta,lift,band),Point(tb,lift,band),Point(tb,f*d,band),Point(ta,f*d,band),BBShadow);
                    }
                }
            }
            Box(depth+1.35f,35.85f,top,75.15f,BBTrim,15,x);
            Box(depth,34.76f,75.15f,81.76f,BBStone,15,x);
            Box(depth+1.56f,36.1f,81.76f,82.83f,BBTrim,15,x);
            Box(depth+.4f,35.12f,82.83f,84.28f,0xa89980,15,x);
            if(far){
                BBStay(V(x,84,0),V(x,96.1f,0),.22f,Steel,true);
                return;
            }
            for(int f=-1;f<=1;f+=2){
                float fx=x+f*depth*.5f;
                for(int i=-4;i<=4;i++){
                    float z=i*3.72f;
                    Box(.53f,2.9f,75.81f,81.14f,0xa4957d,15,fx,z);
                    Box(.61f,2.98f,80.94f,81.3f,BBTrim,15,fx,z);
                    if(i%2==0)Box(.6f,.48f,75.23f,75.52f,0xffcc85,5,fx,z);
                }
                Box(depth+1.3f,.68f,76.2f,81.2f,BBTrim,15,x,f*17.24f);
                Box(.55f,1.8f,83.94f,84.6f,0xfa5739,5,x,f*16.45f);
            }
            // A folded silhouette with a canton and individual stripes.
            Beam(V(x,84,0),V(x,96.1f,0),.102f,Steel,0,5);
            Vector3 Flag(float u,float v)=>V(x+u*5.6f,95.75f-v*3.05f-.52f*u,
                                              .56f*Mathf.Sin(u*8.3f)+u*.39f);
            for(int k=0;k<13;k++)for(int j=0;j<5;j++){
                float u=j*.2f,v=k/13f;
                int color=k<7 && j<2?0x394369:k%2==0?0xab3940:0xeee8da;
                Quad(Flag(u,v),Flag(u+.2f,v),Flag(u+.2f,v+1/13f),Flag(u,v+1/13f),color);
            }
        }

        void BBAnchor(int sign)
        {
            float x=sign*(BBEnd-16),deck=BrooklynRoad(x);
            Loft(Rect(35,38,-4,x),Rect(33,34,deck-4.7f,x),BBStone,15);
            Box(34.2f,35,deck-4.7f,deck-3.74f,BBTrim,15,x);
            Box(33,34,deck-3.74f,deck-2.14f,BBShadow,15,x);
            float end=sign*(BBEnd-1.8f),h=BrooklynRoad(BBEnd);
            Box(3.6f,4.82f,h-1.1f,h+4.4f,BBStone,15,end);
            for(int s=-1;s<=1;s+=2){
                float z=s*14.91f;
                Box(32,3.78f,deck-3,deck+3.7f,BBStone,15,x,z);
                Box(32.36f,4.12f,deck+3.7f,deck+4.15f,BBTrim,15,x,z);
                // Saddles at the anchorage carry the inner cable pair down
                // between the carriageways and the outer pair into the walls.
                Box(3.6f,.48f,h-.4f,h+4.7f,BBIron,0,end,2.36f*s);
                Box(3.6f,.84f,h-.4f,h+4.82f,BBIron,0,end,13.28f*s);
                if(far)continue;
                for(int k=-2;k<=2;k++){
                    float u=x+k*6.17f;
                    Box(3.9f,1.25f,deck-12,deck-6.2f,0x4c453b,0,u,s*17.22f);
                    Box(4.52f,.62f,deck-6.2f,deck-5.8f,BBTrim,15,u,s*17.55f);
                }
            }
        }

        static Vector3 BBCable(float x,float line)
        {
            float d=Mathf.Abs(x),u=Mathf.Min(d/BBPier,1),t=Mathf.Max(0,(d-BBPier)/(BBEnd-BBPier));
            float h=48.7f+32.6f*u*u-74*t+15.8f*t*t;
            // The four cable planes spread towards the saddle blocks.
            float z=line+(Mathf.Abs(line)>8?1.84f:-.69f)*Mathf.Sign(line)*u*u*(1-t);
            return V(x,h,z);
        }

        // The city material draws both faces. Crossed strips keep the fine
        // stays visible from the river and along the roadway without cylinders.
        void BBStay(Vector3 a,Vector3 b,float r,int color,bool cross)
        {
            Vector3 u=V(b.y-a.y,a.x-b.x,0).normalized*r;
            Quad(a-u,b-u,b+u,a+u,color);
            if(!cross)return;
            var v=V(0,0,r);
            Quad(a-v,b-v,b+v,a+v,color);
        }

        void BBSpan(float start,float end,int segments)
        {
            for(int i=0;i<segments;i++){
                float a=Mathf.Lerp(start,end,(float)i/segments);
                float b=Mathf.Lerp(start,end,(i+1f)/segments);
                float h=BrooklynRoad(a),k=BrooklynRoad(b);
                Vector3 A(float z,float y=0)=>V(a,h+y,z);
                Vector3 B(float z,float y=0)=>V(b,k+y,z);
                void Surface(float lo,float hi,int lanes,int color){
                    m.Seed=lanes;
                    m.Face(World(A(lo)),World(A(hi)),World(B(hi)),World(B(lo)),color,7,1,b-a,a+BBEnd);
                }
                Quad(A(-13,-2.8f),B(-13,-2.8f),B(13,-2.8f),A(13,-2.8f),BBIron);
                if(far)Quad(A(-13),A(13),B(13),B(-13),0x67605b);
                else{
                    Surface(-12.95f,-2.62f,3,0x514e4d);
                    Surface(5.58f,12.95f,2,0x514e4d);
                    Surface(2.62f,5.58f,0,0x628379);
                    Quad(A(-2.62f),A(2.62f),B(2.62f),B(-2.62f),BBIron);
                    Quad(A(5.57f),B(5.57f),B(5.57f,.69f),A(5.57f,.69f),0xb7aa98);
                    BBStay(A(5.57f,.73f),B(5.57f,.73f),.056f,0xede5c5,true);
                    Quad(A(-13,-2.74f),A(13,-2.74f),A(13,-.22f),A(-13,-.22f),BBTruss);
                    Quad(A(-2.5f,3.06f),A(2.5f,3.06f),A(2.5f,3.21f),A(-2.5f,3.21f),BBIron);
                }
                for(int s=-1;s<=1;s+=2){
                    float z=13*s;
                    Quad(A(z,-2.8f),B(z,-2.8f),B(z),A(z),BBTruss);
                    if(!far){
                        // The raised promenade parts around the central shaft
                        // of each tower, leaving both arch openings clear.
                        float u=1.02f+2.75f*Mathf.Clamp01((46-Mathf.Abs(Mathf.Abs(a)-BBPier))/36);
                        float v=1.02f+2.75f*Mathf.Clamp01((46-Mathf.Abs(Mathf.Abs(b)-BBPier))/36);
                        Quad(A(s*u-1,3.2f),A(s*u+1,3.2f),B(s*v+1,3.2f),B(s*v-1,3.2f),0xb4926b);
                        BBStay(A(s*(u+1),4.42f),B(s*(v+1),4.42f),.067f,BBTruss,false);
                        BBStay(A(s*(u+1),3.1f),A(s*(u+1),4.42f),.076f,BBTruss,false);
                        BBStay(A(z,1.13f),B(z,1.13f),.112f,BBTruss,false);
                    }
                    for(int row=0;row<2;row++){
                        float line=s*(row==0?12.98f:2.51f);
                        var p=BBCable(a,line);var q=BBCable(b,line);
                        if(far)BBStay(p,q,.46f,BBWire,true);
                        else Beam(p,q,.228f,BBWire,0,4);
                        bool tower=Mathf.Abs(Mathf.Abs(a)-BBPier)<6;
                        if(!tower && a>-BBEnd+4 && (!far || row==0))
                            BBStay(A(line,.18f),p,far?.32f:.084f,BBWire,!far);
                        if(row==0 && i%(far?2:3)==1){
                            float r=far?.74f:.34f;
                            Quad(p+V(-r,0,0),p+V(0,r,0),p+V(r,0,0),p-V(0,r,0),0xffd79a,5);
                        }
                        if(far)continue;
                        float high=row==0?3.44f:4.36f;
                        BBStay(A(line,high),B(line,high),.16f,BBTruss,true);
                        BBStay(A(line),A(line,high),.14f,BBTruss,false);
                        var mid=V((a+b)*.5f,(h+k)*.5f+high,line);
                        BBStay(A(line),mid,.1f,BBTruss,false);
                        BBStay(mid,B(line),.1f,BBTruss,false);
                        if(!tower && i%3==1){
                            var lamp=A(line,high+.28f);
                            Quad(lamp-V(.33f,.17f,0),lamp+V(.33f,-.17f,0),
                                 lamp+V(.33f,.17f,0),lamp+V(-.33f,.17f,0),0xffc477,5);
                        }
                    }
                }
            }
            // Inclined stays are distinct from the vertical suspenders.
            for(int endIndex=0;endIndex<2;endIndex++){
                float tower=endIndex==0?start:end;
                if(Mathf.Abs(tower)>BBPier+1)continue;
                int count=far?4:17;
                for(int s=-1;s<=1;s+=2)
                for(int r=0;r<(far?1:2);r++){
                    float line=s*(r==0?12.98f:2.51f);
                    var saddle=BBCable(tower,line)-V(0,1.55f,0);
                    for(int j=0;j<count;j++){
                        float x=tower+(endIndex==0?1:-1)*Mathf.Lerp(22,178,(float)j/(count-1));
                        BBStay(saddle,V(x,BrooklynRoad(x)+.48f,line),far?.34f:.095f,BBWire,!far);
                    }
                }
            }
        }
    }
}
