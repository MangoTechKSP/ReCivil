using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void Khalifa() { new DubaiForm(m,origin,yaw,glass,far).Khalifa(); }
        void SailHotel() { new DubaiForm(m,origin,yaw,glass,far).Jumeirah(); }
        void Emirates() {
            var form=new DubaiForm(m,origin,yaw,glass,far);
            if(l.Id=="EmiratesBoulevard")form.Boulevard();
            else form.Tower(l.Id=="EmiratesOffice");
        }

        // Surveyed outlines © OpenStreetMap contributors, ODbL 1.0.
        // Positive X is east in the Burj Khalifa and Emirates Towers plans.
        // For Burj Al Arab the frame instead points inshore along the bridge.
        sealed class DubaiForm : Form {
            readonly Batch windows;
            readonly bool near;
            const float Tau=6.28318530718f;
            const int Chrome=0xc4cdd2, Pewter=0x9cabb2, Ash=0x687883, Slate=0x455667;
            const int Shade=0x263746,Ink=0x24364a,Deep=0x264962,Aqua=0x6b939f;
            const int Alloy=0xc9d1d4,Shell=0xe7e9e5,Chalk=0xf1eee6,Grey=0x797f81;
            const int Stone=0xcbc1ac,Bronze=0x9a765c,Teal=0x4f7583,Deck=0x948d82;
            static readonly Vector3 Up=Vector3.up;
            readonly float co,si;
            public DubaiForm(Batch b,Vector3 p,float angle,Batch g,bool distant):base(b,p,angle){
                windows=g;near=!distant;co=Mathf.Cos(angle);si=Mathf.Sin(angle);
            }
            static Vector3 P(float x,float z){return V(x,0,z);}
            static Vector3 H(Vector3 p,float y){p.y=y;return p;}
            static Vector3 Lift(Vector3 p,float y){p.y+=y;return p;}
            static Vector3 Mix(Vector3 a,Vector3 b,float t){return a+(b-a)*t;}
            static Vector3 Left(Vector3 t){return P(-t.z,t.x).normalized;}
            static float Sq(float x){return x*x;}
            static float Clamp(float x){return x<0?0:x>1?1:x;}
            Vector3 At(Vector3 p){return origin+V(co*p.x-si*p.z,p.y,si*p.x+co*p.z);}
            void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 n,int rgb,int style=41,bool clear=false){
                var target=clear&&near&&windows!=null?windows:m;
                if(Vector3.Dot(Vector3.Cross(b-a,d-a),n)>0)target.Face(At(a),At(b),At(c),At(d),rgb,style);
                else target.Face(At(a),At(d),At(c),At(b),rgb,style);
            }
            // Keep the original diagonal and winding. Reversing a face swaps
            // vertices 1 and 3, but the room chart must still rise vertically.
            void Curtain(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 n,int tint,int style,
                         float width,float height,float u=0,float v=0,bool clear=false){
                var target=clear&&near&&windows!=null?windows:m;
                int first=target.V.Count;
                bool forward=Vector3.Dot(Vector3.Cross(b-a,d-a),n)>0;
                Face(a,b,c,d,n,tint,style,clear);
                target.SetFacadeUV(first,u,v);
                target.SetFacadeUV(first+(forward?1:3),u+width,v);
                target.SetFacadeUV(first+2,u+width,v+height);
                target.SetFacadeUV(first+(forward?3:1),u,v+height);
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c,Vector3 n,int rgb,int style=41) {
                if(Vector3.Dot(Vector3.Cross(b-a,c-a),n)>0)m.Tri(At(a),At(b),At(c),rgb,style);
                else m.Tri(At(a),At(c),At(b),rgb,style);
            }
            void Pane(Vector3 a,Vector3 b,Vector3 n,float low,float high,int tint,int style=41,float offset=0,bool clear=false) {
                a+=n*offset;b+=n*offset;
                Face(H(a,low),H(b,low),H(b,high),H(a,high),n,tint,style,clear);
            }
            void Rod(Vector3 a,Vector3 b,float r,int color,int sides=5) {
                Beam(a,b,r,color,41,sides);
            }
            void Rib(Vector3 a,Vector3 b,float w,Vector3 n,int color) {
                var r=Vector3.Cross(n,b-a).normalized*(w*.5f);
                Face(a+r,b+r,b-r,a-r,n,color);
            }
            void Truss(Vector3 a,Vector3 b,Vector3 width,Vector3 thick,int color,int style=41) {
                for(int s=-1;s<=1;s+=2) {
                    var u=a+width*s;var v=b+width*s;
                    Face(u+thick,u-thick,v-thick,v+thick,width*s,color,style);
                    u=a+thick*s;v=b+thick*s;
                    Face(u+width,u-width,v-width,v+width,thick*s,color,style);
                }
                Face(a+width+thick,a+width-thick,a-width-thick,a-width+thick,a-b,color,style);
                Face(b+width+thick,b+width-thick,b-width-thick,b-width+thick,b-a,color,style);
            }
            void ThinDeck(Vector3 a,Vector3 b,float width,float depth,int tint,int style=41) {
                var r=Left(b-a)*(width*.5f);
                var down=-Up*depth;
                Face(a+r,a-r,b-r,b+r,Up,tint,style);
                Face(a+r+down,a-r+down,b-r+down,b+r+down,-Up,Ash);
                for(int s=-1;s<=1;s+=2) {
                    var p=a+r*s;var q=b+r*s;
                    Face(p,q,q+down,p+down,r*s,Alloy);
                }
                Face(a+r,a-r,a-r+down,a+r+down,a-b,Alloy);
                Face(b+r,b-r,b-r+down,b+r+down,b-a,Alloy);
            }
            void Cap(Vector3[] a,int tint,int style=41,bool underside=false){
                var p=Vector3.zero;foreach(var q in a)p+=q;p/=a.Length;
                for(int i=0;i<a.Length;i++)Tri(a[i],a[(i+1)%a.Length],p,underside?-Up:Up,tint,style);
            }
            void Edge(Vector3[] outline,float lo,float hi,int tint,int style=41,bool lid=true) {
                var center=Vector3.zero;foreach(var p in outline)center+=p;center/=outline.Length;
                for(int i=0;i<outline.Length;i++){
                    var a=outline[i];var b=outline[(i+1)%outline.Length];
                    var n=Left(b-a);if(Vector3.Dot(n,a-center)<0)n=-n;
                    Pane(a,b,n,lo,hi,tint,style);
                    if(lid)Tri(H(a,hi),H(b,hi),H(center,hi),Up,tint,style);
                }
            }
            void Fin(Vector3 a,Vector3 b,Vector3 n,float depth,float width,int tint) {
                var d=Vector3.Cross(b-a,n).normalized*(width*.5f);
                var t=n*depth;
                Face(a-d+t,a+d+t,b+d+t,b-d+t,n,tint);
                for(int s=-1;s<=1;s+=2)
                    Face(a+d*s,a+d*s+t,b+d*s+t,b+d*s,d*s,tint);
            }
            void Ribbon(Vector3 a,Vector3 b,float width,int tint,int style=41) {
                var x=Left(b-a)*(width*.5f);
                Face(a-x,a+x,b+x,b-x,Up,tint,style);
            }
            void Rails(Vector3 a,Vector3 b,float height,int tint) {
                int count=Math.Max(1,(int)Math.Round((a-b).magnitude/2.8f));
                Rod(Lift(a,height),Lift(b,height),.063f,tint,4);
                for(int i=0;i<count;i++) {
                    var p=Mix(a,b,(i+.5f)/count);
                    Rod(p,Lift(p,height),.052f,tint,4);
                }
            }

            static Vector3 Point(int v){return P(Plan[2*v],Plan[2*v+1]);}
            // Public podium, stepped tower and shopping concourse share
            // tessellation only. Their facades and roof sections differ.
            void Sections(bool retail) {
                for(int i=0;i<Contours.Length;i+=7) {
                    int k=Contours[i],first=Contours[i+2];
                    if((k==30)!=retail || Contours[i+1]!=(near?0:1))continue;
                    float top=retail?11.46f:Heights[k];
                    float low=retail||k==0?-4.75f:Heights[k-1];
                    int roof=retail?0xb7a991:k==0?0xa3afb2:k<20?0xaab3b6:0xbac3c8;
                    for(int j=Contours[i+5];j<Contours[i+6];j+=3) {
                        var a=H(Point(Index[j]),top);var b=H(Point(Index[j+1]),top);
                        var c=H(Point(Index[j+2]),top);
                        Tri(a,b,c,Up,roof,retail?34:40);
                    }
                    for(int r=Contours[i+3];r<Contours[i+4];r++){
                        int end=Ends[r];var a=Point(end-1);
                        var stations=k>0 && k<=17?WindowStations(k,first,end):null;
                        for(int j=first;j<end;j++) {
                            var b=Point(j);var n=-Left(b-a);
                            if((b-a).sqrMagnitude>.0005f){
                                if(retail)Arcade(a,b,n,low,top);
                                else if(k==0)Pavilion(a,b,n,low,top);
                                else {
                                    int edge=(j==first?end:j)-first-1;
                                    KhalifaWall(k,a,b,n,low,top,stations,edge);
                                }
                            }
                            a=b;
                        }
                        first=end;
                    }
                }
            }
            void GlassRun(Vector3 a,Vector3 b,Vector3 n,float lo,float hi,int color,float pitch,float step,bool clear=false) {
                float run=(a-b).magnitude;
                int spans=Math.Max(1,(int)Math.Round(run/pitch));
                Curtain(H(a,lo),H(b,lo),H(b,hi),H(a,hi),n,color,48,spans,3*(hi-lo)/step,clear:clear);
                if(!near)return;
                var d=(b-a)/run;
                for(int k=0;k<spans;k++){
                    var q=a+d*(k*run/spans);
                    Pane(q,q+d*.083f,n,lo,hi,Chrome,41,.077f);
                }
                for(float h=lo+step;h<hi-.17f;h+=step)Pane(a,b,n,h-.06f,h+.06f,Alloy,41,.054f);
            }
            static Vector3 Unit(float degrees) {return Polar(1,0,degrees*Tau/360);}
            void PanelGrid(Vector3 a,Vector3 b,Vector3 n,float bottom,float top,float w,float h,int tint,float edge=.053f) {
                var direction=(b-a).normalized;
                int cols=Math.Max(1,(int)Math.Round((b-a).magnitude/w));
                int rows=Math.Max(1,(int)Math.Round((top-bottom)/h));
                for(int i=1;i<cols;i++){
                    var p=Mix(a,b,(float)i/cols);var d=direction*edge;
                    Pane(p-d,p+d,n,bottom,top,tint,41,.055f);
                }
                for(int i=1;i<rows;i++){
                    float y=bottom+(top-bottom)*i/rows;
                    Pane(a,b,n,y-edge,y+edge,tint,41,.041f);
                }
            }
            void Entry(Vector3 at,Vector3 n,float width,float rise) {
                var east=Left(n);var w=east*(width*.5f);
                var a=at-w;var b=at+w;
                GlassRun(a,b,n,at.y,at.y+rise,0x214353,1.86f,2.33f);
                for(int j=-1;j<=1;j+=2) {
                    var q=at+w*j;
                    Pane(q,q-n*2.92f,east*j,at.y,at.y+rise,0x315468,18);
                }
                var d=n*3.41f;
                var x=Lift(at-n*.35f,rise);var y=Lift(at+d,rise+.27f);
                ThinDeck(x,y,width+1.32f,.26f,0xbfcdd0);
                if(!near)return;
                for(int s=-1;s<=1;s+=2) {
                    var p=at+s*w;
                    Rod(p,Lift(p,rise+.63f),.19f,Chrome,6);
                    Rod(Lift(p,2.91f),Lift(p+d,rise+.16f),.084f,Chrome,5);
                    var q=p+n*2.67f;
                    Rod(q,Lift(q,1.13f),.135f,Grey,6);
                    Rod(Lift(q,.84f),Lift(q,.93f),.143f,Chrome,6);
                }
            }

            void Pavilion(Vector3 a,Vector3 b,Vector3 n,float lo,float top) {
                float length=(a-b).magnitude;
                var mid=Mix(a,b,.5f);bool curved=mid.magnitude<39.7f;
                Pane(a,b,n,lo,.57f,Stone,34);
                GlassRun(a,b,n,.57f,top-1.29f,curved?0x487784:0x527587,2.25f,3.28f);
                Pane(a,b,n,top-1.29f,top,Alloy,41);
                if(!near)return;
                var d=(b-a)/length;
                int sections=Math.Max(1,(int)Math.Round(length/5.35f));
                for(int i=0;i<sections;i++){
                    var p=Mix(a,b,(i+.5f)/sections);float reach=curved?1.45f:.68f;
                    var q=p+n*reach;
                    Rod(H(p,.04f),H(q,top-.58f),.147f,0x94b6c2,6);
                    if(curved)Rod(H(p,5.25f),H(q+d*1.41f,top-.44f),.075f,Alloy);
                }
                for(int i=0;i<2;i++) {
                    float y=i==0?6.56f:12.86f;
                    var x=H(a,y);var z=H(b,y);
                    Face(x,z,z+n*.72f,x+n*.72f,Up,Alloy);
                    Pane(x,z,n,y-.25f,y,Pewter,41,.72f);
                }
            }
            static float Mechanical(int k) {
                switch(k) {
                    case 2:return 61.2f;
                    case 5:return 141.31f;
                    case 8:return 249.5f;
                    case 11:return 377.21f;
                    case 14:return 510.45f;
                    case 17:return 573.82f;
                    default:return -1;
                }
            }
            // Simplification retains an ordered subset of each detailed ring.
            // Measure both versions along the original perimeter, starting at
            // their shared first vertex. The closing edges can differ by 9 m.
            static float[] WindowStations(int k,int first,int end){
                int row=0;
                while(Contours[row]!=k || Contours[row+1]!=0)row+=7;
                int start=Contours[row+2],stop=Ends[Contours[row+3]];
                var station=new float[end-first+1];
                float distance=0;
                int next=first+1;
                for(int j=start+1;j<stop;j++){
                    distance+=(Point(j)-Point(j-1)).magnitude;
                    if(next<end && Point(j)==Point(next))station[next++-first]=distance;
                }
                if(next!=end)throw new InvalidOperationException("Unmatched Burj facade outline");
                station[end-first]=distance+(Point(start)-Point(stop-1)).magnitude;
                return station;
            }
            // A section is one connected outline. The nose of the chosen
            // wing recedes at the next level, leaving an exposed terrace.
            void KhalifaWall(int k,Vector3 a,Vector3 b,Vector3 n,float lo,float top,float[] stations,int edge) {
                float step=top<=221?3.2f:top<=390?3.5f:top<=526?4:top<=586?4.8f:6.4f;
                float plant=Mechanical(k),hi=plant>0?plant:top;
                float span=(a-b).magnitude;var t=(b-a)/span;
                int tint=k>=23?0xb1bfc7:k>=19?0x95aab7:k>=12?0x829eb0:0x7896ab;
                float head=hi-(plant>0?.12f:k>22?.33f:.55f);
                int floors=Math.Max(1,(int)Math.Round((hi-lo)/step));
                float dy=(hi-lo)/floors;
                // Use the same storey spacing as the projecting floor edges.
                // The upper service sections above the last louvre bank stay dark.
                if(k>17)Pane(a,b,n,lo,head,tint,k>22?41:18);
                else Curtain(H(a,lo),H(b,lo),H(b,head),H(a,head),n,tint,3,stations[edge+1]-stations[edge],
                             3.9f*(head-lo)/dy,stations[edge],3.9f*20*k);
                if(plant<0)Pane(a,b,n,head,top,Chrome,41);
                else {
                    Pane(a,b,n,head,plant+.23f,Chrome,41);
                    Pane(a,b,n,plant+.23f,top-.66f,0x394c5a,40);
                    Pane(a,b,n,top-.66f,top,Chrome,41);
                    if(near)for(float h=plant+.66f;h<top-.75f;h+=.83f)
                        Pane(a,b,n,h,h+.16f,0x8399a3,41,.092f);
                }
                if(!near)return;
                for(int j=1;j<floors;j++){
                    float y=lo+j*dy;
                    Pane(a,b,n,y-.56f,y+.096f,k>=19?0x718998:0x5c7689,41,.047f);
                    Pane(a,b,n,y+.09f,y+.19f,0xb9c7cd,41,.081f);
                }
                int count=Math.Max(1,(int)Math.Round(span/(k>=15?1.76f:1.53f)));
                for(int j=0;j<count;j++) {
                    var u=Mix(a,b,(float)j/count);
                    float depth=k>20?.1f:j%4==0?.246f:.142f;
                    if(j%4==0 && span>1.23f)
                        Fin(H(u,lo+.026f),H(u,top-.04f),n,depth,.147f,Chrome);
                    else Pane(u,u+t*Math.Min(.092f,span*.55f),n,lo,top,0xb4c5ce,41,depth);
                }
                if(k<=20&&span>1.42f) {
                    // Exposed horizontal ledges are concentrated at setbacks.
                    var x=H(a,top-.23f);var y=H(b,top-.23f);
                    Face(x,y,y+n*.33f,x+n*.33f,Up,Chrome);
                    Pane(a,b,n,top-.43f,top-.23f,Alloy,41,.334f);
                }
            }
            public void Khalifa() {
                Sections(false);
                for(int i=0;i<3;i++) {
                    // Curved cable-net pavilions alternate with the three lobes.
                    float deg=85.39f-i*120;
                    var n=Unit(deg);var side=Left(n);
                    var p=n*38.28f;
                    Entry(p,n,9.4f,5.19f);
                    int count=near?20:7;
                    for(int j=0;j<count;j++) {
                        float x=j*2f/count-1,z=(j+1)*2f/count-1;
                        var a=H(p+side*(x*16.23f)-n*(5.76f*x*x),14.86f);
                        var b=H(p+side*(z*16.23f)-n*(5.76f*z*z),14.86f);
                        var u=Lift(a+n*2.46f,.15f);var v=Lift(b+n*2.46f,.15f);
                        Face(a,b,v,u,Up,Chrome);
                        Face(Lift(a,-.17f),Lift(b,-.17f),Lift(v,-.17f),Lift(u,-.17f),-Up,Pewter);
                        var apex=H(n*20.3f,17.17f);
                        Tri(a,b,apex,Up,0x829da6,18);
                        Face(a,b,Lift(b,-.34f),Lift(a,-.34f),n,Alloy);
                        if(j==0||j==count-1) {
                            var end=j==0?a:b;
                            Rod(end,apex,.224f,Chrome,6);
                            Rod(H(end,.12f),end,.178f,Chrome,5);
                        }
                        if(near) {
                            Rod(a,apex,.098f,Alloy);Rod(u,v,.13f,Shell);
                            Rod(H(a,.53f),u,.119f,Chrome);
                        }
                    }
                    // Fluted blade tips over the low perimeter galleries.
                    var axis=Unit(144.46f-i*120);var cross=Left(axis);
                    var tip=H(axis*(i==2?94.35f:90.8f),14.96f);
                    var ridge=H(axis*59,17.89f);
                    for(int s=-1;s<=1;s+=2) {
                        var corner=H(axis*68.78f+cross*(11.45f*s),14.85f);
                        var shoulder=H(axis*53.12f+cross*(9.17f*s),14.84f);
                        Tri(corner,tip,ridge,Up,0xb4c3ca,41);
                        Tri(shoulder,corner,ridge,Up,0xa2bbc2,18);
                        Rod(shoulder,corner,.195f,Chrome);
                        Rod(corner,tip,.196f,Chrome);
                        if(near)for(int j=1;j<12;j++) {
                            float t=j/12f;
                            Rod(Mix(ridge,tip,t),Mix(corner,tip,t),.068f,Alloy,4);
                        }
                    }
                }
                // Setback access parapets. Each course stops before the two
                // sides return into the uninterrupted parts of the next wing.
                if(near)for(int i=0;i<RailsPlan.Length;i+=5) {
                    float y=Heights[(int)RailsPlan[i]];
                    var u=V(RailsPlan[i+1],y,RailsPlan[i+2]);
                    var v=V(RailsPlan[i+3],y,RailsPlan[i+4]);
                    var n=Left(v-u);
                    if(Vector3.Dot(n,u)<0)n=-n;
                    Face(u,v,Lift(v+n*.12f,1.21f),Lift(u+n*.12f,1.21f),n,0x86adbb,18,true);
                    Rod(u,Lift(u+n*.12f,1.27f),.059f,Chrome,4);
                    Rod(Lift(u+n*.12f,1.24f),Lift(v+n*.12f,1.24f),.063f,Chrome,4);
                }
                // Exposed upper access mast. Maintain the surveyed offset of
                // the tip from the tripod's main axis through all four steps.
                int sides=near?16:7;
                float[] y0={756.95f,767.4f,778.23f,789.34f,799.62f,827.31f,828};
                float[] rr={1.3f,1.02f,.94f,.83f,.686f,.58f,.36f};
                for(int i=0;i<6;i++)
                    Drum(sides,rr[i],rr[i+1],y0[i],y0[i+1],i==5?0x71221d:Chrome,i==5?0:41,-.46f,.024f);
                // Keep the optical centre clear of the tapered housing on low approaches.
                m.ObstructionHead(World(V(-.46f,(y0[5]+y0[6])*.5f,.024f)),4);
                if(!near)return;
                for(int j=0;j<13;j++) {
                    float h=759.21f+j*4.95f,d=1.29f-.053f*j;
                    Drum(12,d,d,h,h+.186f,Alloy,41,-.46f,.024f);
                }
                for(int s=-1;s<=1;s+=2) {
                    var p=V(-.43f+s*.26f,748.6f,-1.19f);
                    Rod(p,Lift(p,25.85f),.066f,Ash,5);
                }
                for(int i=0;i<24;i++) {
                    float y=749.37f+i*1.04f;
                    Rod(V(-.71f,y,-1.19f),V(-.14f,y,-1.19f),.044f,Pewter,4);
                }
            }


            // The radial frame of the island hotel. FRONT looks to the beach.
            // Three levels of inclined lattice trusses brace both bowed legs.
            static float Lead(float t) {return 27.4f+23.8f*t-9.1f*t*t-50.67f*t*t*t;}
            static float Spread(float t) {return 38.72f+2.46f*t-14.52f*t*t-2.5f*t*t*t;}
            static Vector3 Bow(float h,int s) {
                float t=h/265.45f;
                return V(31.84f+34.17f*t-45.75f*t*t-71.33f*t*t*t,h,
                    s*(49.72f+1.92f*t-13.85f*t*t-34.51f*t*t*t));
            }
            static Vector3 Cloth(float t,float k,float bulge) {
                float x=Lead(t);float w=Spread(t)-11.83f;
                float q=1-k*k;
                return V(x-.88f+q*(13.31f-6.3f*t+bulge),12.62f+178.8f*t,k*w);
            }
            void Textile() {
                int columns=near?22:7,steps=near?6:2;
                for(int bay=0;bay<12;bay++) {
                    for(int i=0;i<columns;i++) {
                        float x=-1+2f*i/columns,z=-1+2f*(i+1)/columns;
                        for(int j=0;j<steps;j++) {
                            float u=(float)j/steps,v=(float)(j+1)/steps;
                            float lo=(bay+u)/12,hi=(bay+v)/12;
                            var a=Cloth(lo,x,3.72f*u*(1-u));var b=Cloth(lo,z,3.72f*u*(1-u));
                            var c=Cloth(hi,z,3.72f*v*(1-v));var d=Cloth(hi,x,3.72f*v*(1-v));
                            var normal=P(1,(x+z)*.48f);
                            Face(a,b,c,d,normal,0xebecea,42);
                            if(j==0) {
                                Rod(a,b,.242f,Alloy,near?6:4);
                                if(near) {
                                    var p=a-P(1.42f,0);var q=b-P(1.42f,0);
                                    Rod(p,q,.154f,Chrome,5);
                                    Rod(a,q,.094f,Alloy,4);
                                }
                            }
                            if(near&&i%4==2)Rib(a+P(.05f,0),d+P(.05f,0),.051f,normal,0xbfc7c7);
                        }
                        if(bay==11)Rod(Cloth(1,x,0),Cloth(1,z,0),.32f,Shell);
                    }
                }
                for(int i=0;i<columns;i++) {
                    float x=2f*i/columns-1,z=2f*(i+1)/columns-1;
                    var a=Cloth(0,x,0);var b=Cloth(0,z,0);
                    GlassRun(a,b,P(1,(x+z)*.38f),-.16f,12.62f,0x365868,2.05f,3.47f);
                }
            }
            // Outer walls and the short glazed returns that flank the fabric.
            void HotelWing(int s) {
                int steps=near?24:12;
                for(int i=0;i<steps;i++) {
                    float x=i/(float)steps,z=(i+1f)/steps;
                    var a=Cloth(x,s,0);var b=Cloth(z,s,0);
                    var u=a+P(.88f,11.83f*s);var v=b+P(.88f,11.83f*s);
                    var r=V(-46.21f,a.y,s*7.41f);var q=V(-46.21f,b.y,s*7.41f);
                    var n=Left(u-r)*s;
                    int col=near&&i%8==7?0x3f5964:0x1e4969;
                    // Keep the same 48 room rows behind both sets of wing ribs.
                    float rise=3f*48/steps;
                    Curtain(r,u,v,q,n,col,48,(u-r).magnitude,rise,0,i*rise);
                    Curtain(a,u,v,b,P(1,0),i%4==1?0x416981:0x355c79,48,(u-a).magnitude,rise,0,i*rise);
                    Rod(u,v,.323f,Chrome,5);Rod(a,b,.43f,Shell,6);
                    float band=near?1.02f:1.41f;
                    Face(u+n*.09f,r+n*.09f,Lift(r+n*.09f,band),Lift(u+n*.09f,band),n,Shell);
                    Face(a+P(.08f,0),u+P(.08f,0),Lift(u+P(.08f,0),band),Lift(a+P(.08f,0),band),P(1,0),Shell);
                    if(i==0) {
                        GlassRun(r,u,n,-1.71f,a.y,0x2b4d62,2.35f,3.87f);
                        GlassRun(a,u,P(1,0),-.39f,a.y,0x305469,2.62f,3.74f);
                    }
                    if(!near)continue;
                    int bays=Math.Max(5,(int)Math.Round((u-r).magnitude/2.99f));
                    for(int j=1;j<bays;j++) {
                        var h=Mix(r,u,(float)j/bays);var l=Mix(q,v,(float)j/bays);
                        Rib(h+n*.071f,l+n*.071f,.09f,n,0x678599);
                    }
                    for(int j=1;j<4;j++)
                        Rib(Mix(a,u,j*.25f)+P(.062f,0),Mix(b,v,j*.25f)+P(.062f,0),.095f,P(1,0),0x7896ab);
                    if(i%8==7)for(int j=0;j<5;j++) {
                        var center=Lift(Mix(r,u,.17f+j*.119f),3.87f)+n*.39f;
                        var across=(u-r).normalized;
                        for(int k=0;k<12;k++) {
                            float l=Tau*k/12,h=Tau*(k+1)/12;
                            Tri(center,center+across*(Mathf.Cos(l)*1.95f)+Up*(Mathf.Sin(l)*1.95f),
                                center+across*(Mathf.Cos(h)*1.95f)+Up*(Mathf.Sin(h)*1.95f),n,Alloy);
                        }
                    }
                }
            }
            void ArchLeg(int s) {
                int divisions=near?48:15;
                for(int i=0;i<divisions;i++) {
                    float t=(float)i/divisions,v=(i+1f)/divisions;
                    var a=Bow(t*265.45f,s);var b=Bow(v*265.45f,s);
                    var outer=P(-.4f,s*.91f).normalized;
                    var wa=P(3.18f-.88f*t,s*(1.32f-.27f*t));
                    var wb=P(3.18f-.88f*v,s*(1.32f-.27f*v));
                    // The high arch turns toward the mast with a broad flat
                    // flange and smaller rolled edges instead of a round tube.
                    var na=outer*(1.57f-.41f*t);var nb=outer*(1.57f-.41f*v);
                    for(int j=-1;j<=1;j+=2) {
                        var p=a+na*j;var q=b+nb*j;
                        Face(p-wa,p+wa,q+wb,q-wb,outer*j,0xe8e9e6);
                        p=a+wa*j;q=b+wb*j;
                        Face(p-na,p+na,q+nb,q-nb,wa*j,Chrome);
                        if(near) {
                            Rod(a+na+wa*(j*.76f),b+nb+wb*(j*.76f),.079f,0x8999a1);
                            Rod(a+na+wa*j,b+nb+wb*j,.121f,Shell);
                        }
                    }
                }
                var basePt=Bow(0,s);
                Box(8.42f,5.1f,-4.12f,.24f,0xd8d8d0,43,basePt.x,basePt.z,.42f*s);
                var n=P(-.37f,.929f*s).normalized;
                for(int j=0;j<3;j++) {
                    float low=j==0?14.18f:j==1?60.84f:124.56f;
                    float high=j==0?56.95f:j==1?120.74f:184.72f;
                    var end=Bow(high,s);var back=V(-47.68f,high-2.66f,s*11.82f);
                    var start=V(-42.51f,low,s*13.41f);
                    Truss(back,end,Up*1.59f,n*1.95f,0xe5e8e7);
                    if(!near) {Rod(start,end,1.38f,Alloy,5);continue;}
                    var breadth=Vector3.Cross(end-start,n).normalized*1.72f;
                    for(int b=-1;b<=1;b+=2) {
                        var a=start+breadth*b;var z=end+breadth*b;
                        Rod(a,z,.34f,Chrome,7);
                        Rod(a+n*1.23f,z+n*1.23f,.264f,Shell,6);
                        for(int k=0;k<11;k++) {
                            var p=Mix(a,z,k/11f);var q=Mix(a,z,(k+1)/11f);
                            Rod(p,p+n*1.23f,.134f,Shell);
                            if(b==1) {
                                var u=p+n*1.23f;var v=q+n*1.23f;
                                Rod(k%2==0?u:u-breadth*2,k%2==0?v-breadth*2:v,.19f,Chrome);
                                Rod(p,p-breadth*2,.164f,Alloy);
                            }
                        }
                    }
                }
            }
            void GulfRestaurant() {
                // Elliptical aluminium wing projecting out to sea. Transparent
                // nose and end discs are inset below the rolled metal flange.
                int count=near?26:12;
                var p=V(-67.93f,192.42f,0);
                for(int i=0;i<count;i++) {
                    float x=Tau*i/count,z=Tau*(i+1)/count;
                    var a=p+V(11.9f*Mathf.Cos(x),5.23f*Mathf.Sin(x),0);
                    var b=p+V(11.9f*Mathf.Cos(z),5.23f*Mathf.Sin(z),0);var d=P(0,30.52f);
                    bool panel=Mathf.Cos((x+z)*.5f)<-.68f;
                    Face(a-d,b-d,b+d,a+d,a-p,panel?0x244c64:Shell,panel?18:41);
                    for(int s=-1;s<=1;s+=2) {
                        var u=a+d*s;var v=b+d*s;
                        var c=p+d*s;
                        var q=Mix(c,u,.79f);var r=Mix(c,v,.79f);
                        Face(u,v,r,q,d*s,Chrome);
                        Tri(c,q,r,d*s,0x223949,18);
                        if(near)Rod(u,v,.122f,Shell);
                    }
                    if(near&&i%3==1)Rod(a-d,a+d,.093f,Pewter);
                }
                for(int s=-1;s<=1;s+=2) {
                    Rod(V(-52,175,s*7.86f),V(-66,188,s*15.38f),1.18f,Alloy,7);
                    Rod(V(-52,179,s*7.45f),V(-61,190,s*24.44f),.82f,Shell,6);
                }
            }
            void LandingPad() {
                var p=V(31.2889f,212,2.0575f);
                int n=near?48:16;
                Drum(n,9.73f,11.94f,209.98f,211.84f,Alloy,41,p.x,p.z);
                Drum(n,11.94f,11.91f,211.84f,212,0x476857,42,p.x,p.z);
                // The inclined service gangway rests on the rear service
                // headhouse and on the projecting deck, above the skylight.
                var rear=V(-43.87f,203.37f,0);
                var land=V(19.47f,211.94f,2.0575f);
                ThinDeck(rear,land,3.97f,.74f,0x9b5545);
                Box(12.48f,8.43f,191.17f,203.46f,Alloy,41,-40.8f);
                for(int s=-1;s<=1;s+=2) {
                    var edge=Left(land-rear)*s*1.92f;
                    if(near)Rails(rear+edge,land+edge,1.09f,Shell);
                    else Rod(Lift(rear+edge,.48f),Lift(land+edge,.48f),.34f,Shell,4);
                    Rod(V(-39.43f,192,s*3.47f),Mix(rear,land,.36f)+edge,.51f,Alloy,6);
                    Rod(V(-14.91f,191.2f,s*8.16f),Mix(rear,land,.58f)+edge,.52f,Alloy,6);
                }
                for(int s=-1;s<=1;s+=2) {
                    var joint=V(-3.18f,178.32f,s*16.38f);
                    var bearer=Bow(184.72f,s);
                    Rod(joint,bearer,.85f,Alloy,7);
                    Rod(joint,V(-23.7f,170.5f,s*12.8f),.73f,Chrome,6);
                    Rod(joint,V(30.47f,210.63f,s*3.75f+2.0575f),1.37f,Shell,near?9:5);
                    Rod(V(-15.48f,190.19f,s*18.69f),V(20.4f,210.53f,s*5.26f+2.0575f),.79f,Chrome,6);
                    Ribbon(Lift(p,.044f)+P(-1.94f,s*.95f),Lift(p,.044f)+P(1.94f,s*.95f),.64f,Chalk,42);
                }
                Ribbon(Lift(p,.045f)-P(0,.66f),Lift(p,.045f)+P(0,.66f),.64f,Chalk,42);
                for(int j=0;j<n;j++) {
                    var a=Polar(1,0,Tau*j/n);var b=Polar(1,0,Tau*(j+1)/n);
                    for(int k=0;k<2;k++) {
                        float low=k==0?4.79f:10.82f,high=k==0?5.69f:11.14f;
                        var u=Lift(p,.036f);
                        Face(u+a*low,u+a*high,u+b*high,u+b*low,Up,k==0?0xf9ce55:Shell,42);
                    }
                    if(!near)continue;
                    Rod(p+a*13.41f,p+b*13.41f,.079f,Alloy);
                    Rod(p+a*11.85f,p+a*13.41f,.087f,Alloy);
                    if(j%3==0) {
                        var q=p+a*11.42f;
                        Drum(6,.143f,.121f,212,212.18f,0xffbf46,5,q.x,q.z);
                    }
                }
            }
            public void Jumeirah() {
                origin+=Rotate(P(0,-12.79f),yaw);
                HotelWing(-1);HotelWing(1);Textile();
                var center=V(-50.8f,0,0);
                Drum(near?20:8,10.46f,8.81f,-4.2f,203.58f,0xdce1e1,40,center.x,0,1.27f);
                for(int s=-1;s<=1;s+=2) {
                    ArchLeg(s);
                    Box(6.38f,5.92f,-4.43f,203.76f,Shell,41,-48.21f,s*10.65f);
                    var a=V(-49.21f,201.02f,s*10.68f);var b=V(-51.32f,266.28f,s*1.43f);
                    Truss(a,b,P(2.25f,0),P(0,1.43f),Shell);
                    for(int j=0;j<5;j++) {
                        var k=Mix(a,b,.08f+j*.17f);
                        Rod(k,H(center,k.y+.39f),.51f,Alloy,6);
                    }
                }
                // Roof service terraces and the triangular central skylight.
                var l=Cloth(1,-1,0);var r=Cloth(1,1,0);
                var nose=Cloth(1,0,0);var tail=V(-47.05f,191.42f,0);
                var outerLeft=l+P(.88f,-11.83f);var outerRight=r+P(.88f,11.83f);
                var mid=V(-29.5f,191.42f,0);
                var ends=new[]{outerLeft,l,nose,r,outerRight,tail+P(0,8.91f),tail-P(0,8.91f)};
                for(int i=0;i<ends.Length;i++)
                    if(i!=1&&i!=2)Tri(ends[i],ends[(i+1)%ends.Length],mid,Up,Stone,34);
                var f=V(-40,192.19f,0);
                for(int i=0;i<(near?18:6);i++) {
                    int count=near?18:6;
                    var a=Lift(Cloth(1,2f*i/count-1,0),.7f);
                    var b=Lift(Cloth(1,2f*(i+1)/count-1,0),.7f);
                    var aa=Lift(a,-.7f);var bb=Lift(b,-.7f);
                    Tri(aa,bb,mid,Up,Stone,34);
                    Face(aa,bb,b,a,P(1,0),Alloy);
                    Tri(a,b,f,Up,0x749a9f,18);
                    if(near) {
                        Rod(f,a,.076f,Alloy,4);
                        for(int j=1;j<7;j++)Rod(Mix(a,f,j/7f),Mix(b,f,j/7f),.079f,Chrome,4);
                    }
                    Rod(a,b,.26f,Shell);
                }
                for(int s=-1;s<=1;s+=2) {
                    var u=s<0?outerLeft:outerRight;
                    var v=tail+P(0,s*8.91f);
                    Truss(Lift(u,.17f),Lift(v,.17f),Up*.48f,Left(v-u)*.49f,Shell);
                    Rod(f,Lift(s<0?l:r,.72f),.324f,Shell,7);
                }
                GulfRestaurant();LandingPad();
                Drum(near?12:6,2.52f,1.84f,201.96f,266.61f,Shell,41,-51.33f);
                Drum(near?12:6,1.87f,1.09f,266.61f,319.32f,Chrome,41,-51.33f);
                Drum(near?10:6,1.09f,.59f,319.32f,321,0x71221d,0,-51.33f);
                m.ObstructionHead(World(V(-51.33f,320.16f,0)),4);
                if(near)for(int j=0;j<8;j++) {
                    float y=269.21f+j*6.24f;
                    Rod(V(-51.41f,y,-1.27f),V(-51.41f,y,-2.12f),.11f,Alloy);
                }
                // Porte-cochere and cantilevered arrival lip facing the bridge.
                Entry(P(41.06f,0),P(1,0),11.22f,6.7f);
                for(int s=-1;s<=1;s+=2) {
                    var v=V(47.17f,6.99f,s*9.12f);
                    Rod(H(v,-.38f),v,.213f,Chrome,7);
                    for(int i=-1;i<=1;i+=2)Rod(Lift(v,-2.13f),v+P(i*2.85f,0),.154f,Shell,5);
                }
                for(int i=0;i<9;i++){
                    float z=(i-4)*2.78f;
                    var a=V(39.41f,8.75f-.014f*z*z,z);
                    var b=V(53.19f-.031f*z*z,9.36f-.014f*z*z,z);
                    ThinDeck(a,b,2.78f,.34f,0xcfd5d0);
                    if(near)Rod(Lift(a,-.44f),Lift(b,-.39f),.126f,Chrome);
                }

            }



            // Each tower has its own surveyed triangle, height, elevation
            // cadence and crown. Face 1 is the broad face opposite the spire.
            void TowerDrum(Vector3 center,float radius,float lo,float hi,int color,int floors,bool copper=false) {
                int count=near?32:12;
                Drum(count,radius,radius,lo,hi,color,18,center.x,center.z);
                if(!near)return;
                for(int j=1;j<floors;j++) {
                    float y=lo+(hi-lo)*j/floors;
                    for(int i=0;i<count;i++) {
                        var a=Polar(1,0,Tau*i/count);var b=Polar(1,0,Tau*(i+1)/count);
                        Pane(center+a*(radius+.12f),center+b*(radius+.12f),a+b,y-.29f,y+.35f,copper?Bronze:Alloy);
                    }
                }
                for(int i=0;i<count;i++) {
                    var n=Polar(1,0,Tau*i/count);var q=center+n*(radius+.06f);
                    Rod(H(q,lo),H(q,hi),.087f,copper?0xb8967b:Chrome,4);
                }
            }
            void Reflectors(Vector3 a,Vector3 b,Vector3 n,float lo,float hi,bool copper) {
                GlassRun(a,b,n,lo,hi,copper?0x7d5c4d:0x32505b,1.93f,2.92f);
                float width=(a-b).magnitude;
                if(!near)return;
                int div=Math.Max(3,(int)Math.Round(width/3.72f));
                float count=Math.Max(2,(int)Math.Round((hi-lo)/8.48f));
                for(int j=0;j<count;j++)for(int i=0;i<div;i++) {
                    var p=Mix(a,b,(float)i/div)+n*.17f;var q=Mix(a,b,(i+1f)/div)+n*.17f;
                    float y0=lo+(hi-lo)*j/count,y1=lo+(hi-lo)*(j+1)/count;
                    var l=H(p,y0);var r=H(q,y0);var u=H(p,y1);var v=H(q,y1);
                    Rib(l,v,.112f,n,copper?Bronze:Pewter);Rib(r,u,.112f,n,copper?Bronze:Pewter);
                }
            }
            void Transfer(Vector3 a,Vector3 b,Vector3 n,float y,float top,float w) {
                var u=(b-a).normalized;
                var x=a+u*w;var z=b-u*w;
                Pane(a,x,n,y,top,0xc4c8c7,41);Pane(z,b,n,y,top,0xb8c0c1,41);
                Pane(x,x-n*3.44f,u,y,top,0x9da4a1,40);
                Pane(z,z-n*3.44f,-u,y,top,0x9da4a1,40);
                if(!near)return;
                PanelGrid(a,x,n,y,top,2.12f,3.24f,0xa4aaad,.032f);
                PanelGrid(z,b,n,y,top,2.12f,3.24f,0xa4aaad,.032f);
            }
            void Elevation(Vector3 a,Vector3 b,Vector3 n,float low,float high,int floors,bool shaft,bool office,bool fromApex) {
                float step=(high-low)/floors;
                var d=(b-a).normalized;
                float trim=shaft?10.71f:7.48f;
                var x=a+d*trim;var z=b-d*trim;
                if(!shaft) {
                    if(fromApex)x=a;
                    else z=b;
                }
                if(shaft)Transfer(a,b,n,low,high,trim);
                else {
                    if(a!=x)Pane(a,x,n,low,high,Alloy,41);
                    if(b!=z)Pane(z,b,n,low,high,Alloy,41);
                }
                var p=x-n*.146f;var q=z-n*.146f;
                if(shaft&&!office) {
                    // The hotel has a recessed full-height mirrored atrium,
                    // set between continuous metal piers on its west face.
                    Reflectors(x-n*2.97f,z-n*2.97f,n,low,high,false);
                    int bays=near?16:6;
                    for(int i=0;i<bays;i++) {
                        float k=(float)i/bays,f=(i+1f)/bays;
                        var g=Mix(x,z,k)-n*(2.63f-6.56f*k*(1-k));
                        var h=Mix(x,z,f)-n*(2.63f-6.56f*f*(1-f));
                        Pane(g,h,n,low,high,0x467180,18,0,true);
                        if(near) {
                            Rod(H(g,low),H(g,high),.081f,Alloy,4);
                            for(int j=1;j<floors;j++)
                                Pane(g,h,n,low+j*step-.09f,low+j*step+.09f,Chrome,41,.063f);
                        }
                    }
                    return;
                }
                if(shaft)Pane(p,q,n,low,high,0x28485b,18);
                else {
                    // Centre the service strip of each 3-unit room behind its
                    // physical spandrel. The office and hotel have different pitches.
                    float offset=office?.48f:.42f;
                    Curtain(H(p,low),H(q,low),H(q,high),H(p,high),n,0x3e687a,48,
                            (q-p).magnitude/1.77f,floors*3,0,-offset);
                }
                int bands=near?floors:Math.Max(3,floors/3);
                for(int j=0;j<bands;j++) {
                    float y=low+(high-low)*j/bands;
                    float width=(high-low)/bands*(shaft?.45f:office?.32f:.28f);
                    if(shaft&&(j==bands/3||j==2*bands/3))width*=1.69f;
                    Pane(x,z,n,y,y+width,shaft?0xc5c7c6:0xb0bcc2,41);
                    if(near) {
                        Pane(x,z,n,y+width-.164f,y+width,Shell,41,.136f);
                        Pane(x,z,n,y+width+.054f,y+width+.18f,0x2e4350,41,.037f);
                    }
                }
                if(near)for(float k=1.77f;k<(q-p).magnitude-.4f;k+=1.77f) {
                    var c=p+d*k;Pane(c,c+d*.082f,n,low,high,0x84989f,41,.048f);
                }
            }
            void Gable(Vector3 apex,Vector3 a,Vector3 b,float shoulder,float peak,float top) {
                var l=H(a,shoulder);var r=H(b,shoulder);var h=H(apex,peak);

                var outward=-Left(r-l);var slope=Vector3.Cross(r-l,h-l).normalized;
                if(slope.y<0)slope=-slope;
                Tri(l,r,h,slope,0x71909e,18);
                // The triangle reads as a pitched roof from the broad face
                // and as a pair of rising metal blades from the sides.
                for(int j=-1;j<=1;j+=2) {
                    var p=j<0?l:r;var f=H(h,shoulder);
                    var n=Left(p-h)*-j;
                    if(Vector3.Dot(n,p)<0)n=-n;
                    Tri(p,h,f,n,0xc6c9c5,41);
                    Rod(p,h,.491f,Shell,near?7:4);
                    if(!near)continue;
                    var axis=(p-f).normalized;
                    for(int i=0;i<6;i++) {
                        var u=H(f,shoulder+7.6f+i*1.32f)+n*.12f;
                        var v=u+axis*(10.8f-i*.53f);
                        Rib(u,v,.64f,n,0x647580);
                    }
                    for(int i=1;i<16;i++) {
                        float t=i/16f;
                        var u=Mix(f,p,t);var v=Mix(h,p,t);
                        Rib(u+n*.079f,v+n*.079f,.073f,n,0xa2aaab);
                    }
                }
                if(near) {
                    int count=14;
                    for(int i=1;i<count;i++) {
                        float t=i/(float)count;
                        var p=Mix(l,h,t)+slope*.12f;var q=Mix(r,h,t)+slope*.12f;
                        Rod(p,q,.102f,Chrome,5);
                        var u=Mix(l,r,t)+slope*.13f;
                        Rod(u,Mix(l,h,t)+slope*.13f,.087f,Chrome,4);
                        Rod(u,Mix(r,h,1-t)+slope*.13f,.087f,Chrome,4);
                    }
                    Rod(l,r,.392f,Shell,6);
                }
                var at=apex-apex.normalized*.62f;
                Drum(near?10:6,1.2f,.95f,peak-12.48f,peak+9.1f,Chrome,41,at.x,at.z);
                Drum(near?9:5,.87f,.42f,peak+9.1f,top-.43f,Alloy,41,at.x,at.z);
                Drum(7,.5f,.28f,top-.43f,top,0x71221d,0,at.x,at.z);
                m.ObstructionHead(World(V(at.x,top-.215f,at.z)),2);
                if(near)for(int i=0;i<7;i++){
                    var v=H(at,top-2.2f-i*2.45f);
                    Rod(v,v+outward*1.29f,.072f,Chrome,4);
                }
            }
            public void Tower(bool office) {
                var plan=office?OfficePlan:HotelPlan;
                var apex=P(plan[0],plan[1]);var a=P(plan[2],plan[3]);var b=P(plan[4],plan[5]);
                var ring=new[]{apex,a,b};
                float hi=office?354.6f:309,roof=office?310.88f:273.18f;
                float heel=office?58.73f:56.9f,lip=office?234.19f:197.18f;
                float crown=office?267.11f:230.09f;
                var axis=apex.normalized;
                TowerDrum(apex*.106f,13.49f,-4.53f,heel,0x305364,office?10:11);
                for(int i=0;i<3;i++) {
                    var u=ring[i];var v=ring[(i+1)%3];var n=-Left(v-u);
                    var dir=(v-u).normalized;bool face=i==1;
                    float lean=face?11.56f:9.45f;
                    Transfer(u,v,n,-4.4f,heel-4.39f,lean);
                    var x=u+dir*lean;var y=v-dir*lean;
                    Reflectors(x-n*3.11f,y-n*3.11f,n,11.47f,heel-4.39f,face&&!office);
                    GlassRun(x-n*3.11f,y-n*3.11f,n,-.35f,11.47f,0x34505c,2.3f,3.67f);
                    var sx=H(x,heel-4.39f);var sy=H(y,heel-4.39f);
                    Face(sx,sy,sy-n*3.5f,sx-n*3.5f,-Up,Pewter);
                    if(near)PanelGrid(u,v,n,heel-4.39f,heel+1.38f,3.16f,2.42f,0x9ca4a9,.038f);
                    Pane(u,v,n,heel-4.39f,heel+1.38f,0xc5c9c8);
                    Elevation(u,v,n,heel+1.38f,lip,office?39:37,face,office,i==0);
                    if(face) {
                        Transfer(u,v,n,lip,crown,10.68f);
                        var left=u+dir*10.68f;var right=v-dir*10.68f;
                        int jcount=near?18:6;
                        for(int j=0;j<jcount;j++) {
                            float p=(float)j/jcount,q=(j+1f)/jcount;
                            var g=Mix(left,right,p)+n*(14.8f*p*(1-p)-3.14f);
                            var h=Mix(left,right,q)+n*(14.8f*q*(1-q)-3.14f);
                            Pane(g,h,n,lip+.72f,crown-2,0x865744,18);
                            if(near) {
                                Rod(H(g,lip+.72f),H(g,crown-2),.088f,Bronze,5);
                                for(int w=1;w<=11;w++)
                                    Pane(g,h,n,lip+2.48f*w,lip+2.48f*w+.31f,0xb79a82,41,.132f);
                            }
                        }
                        Pane(left,right,n,lip,lip+.77f,Alloy);
                        Pane(left,right,n,crown-2,crown,Shell);
                    } else {
                        var e=i==0?v:u;
                        var cut=Mix(apex,e,.306f);
                        Pane(e,cut,n,lip,crown,0xc1c6c7);
                        Pane(cut,cut-n*6.6f,(apex-e).normalized,lip,crown,0xa3adb0);
                        var tangent=(e-apex).normalized;
                        for(int j=0;j<5;j++){
                            var h=Mix(cut,e,.16f+j*.095f);
                            Pane(h-tangent*.865f,h+tangent*.865f,n,lip+3.61f,crown-2.41f,0x364e5b,18,.098f);
                            if(near)Rod(H(h+n*.29f,lip+3.61f),H(h+n*.29f,crown-2.41f),.102f,Alloy);
                        }
                        if(near)PanelGrid(e,cut,n,lip,crown,3.84f,3.45f,0xa4afb0,.031f);
                    }
                    if(near)Rod(H(u,-.19f),H(u,lip),.16f,Chrome);
                    for(int j=0;j<5;j++){
                        float h=heel+j*(lip-heel)/5;
                        if(near)Drum(6,.239f,.206f,h,h+.38f,0x71221d,0,u.x,u.z);
                        m.ObstructionHead(World(H(u,h+.19f)));
                    }
                }
                TowerDrum(apex*.636f,5.77f,lip-.06f,crown+.26f,0x956d56,10,true);
                Cap(new[]{H(apex,lip+.034f),H(a,lip+.034f),H(b,lip+.034f)},Grey);
                Cap(new[]{H(apex,crown),H(a,crown),H(b,crown)},Grey,41,true);
                Gable(apex,a,b,crown,roof,hi);
                var east=-axis;
                var foyer=east*13.81f;
                var entrance=H(foyer,11.465f);
                var south=Left(east);
                var point=H(east*28.2f,17.36f);
                for(int s=-1;s<=1;s+=2) {
                    var x=H(foyer+south*(s*15.56f),17.74f);
                    Tri(point,x,Lift(entrance,9.37f),Up,0x658693,18);
                    Rod(point,x,.43f,Alloy);Rod(x,Lift(entrance,9.37f),.27f,Alloy);
                    Rod(H(x,11.32f),x,.26f,Chrome,6);
                    if(near)for(int j=1;j<12;j++)Rod(Mix(point,x,j/12f),Lift(entrance,9.37f),.062f,Chrome,4);
                }
                Entry(entrance,east,12.66f,4.92f);
                var pavement=H(east*10.01f,11.483f);
                ThinDeck(pavement,H(point,11.483f),17.29f,.39f,Stone,34);
                if(near)for(int j=-4;j<=4;j++) {
                    var edge=south*(j*1.98f);
                    Ribbon(Lift(pavement+edge,.019f),H(point+edge,11.502f),.051f,0x918270,34);
                }
            }


            void Arcade(Vector3 a,Vector3 b,Vector3 n,float lo,float hi) {
                var p=Mix(a,b,.5f);var axis=(b-a).normalized;
                bool rim=p.x>116||p.x< -130;
                Pane(a,b,n,lo,1.04f,Stone,34);
                Pane(a,b,n,1.04f,hi-.9f,rim?0x464540:0x3c656e,rim?40:18);
                Pane(a,b,n,hi-.9f,hi,0xd2c1a7,34);
                int bands=rim?3:2;
                for(int i=1;i<bands;i++){
                    float y=hi*i/bands;
                    Pane(a,b,n,y-.54f,y+.54f,0xb7a78f,34,.047f);
                    if(near) {
                        var x=H(a,y+.51f);var z=H(b,y+.51f);
                        Face(x,z,z+n*.53f,x+n*.53f,Up,Stone,34);
                    }
                }
                float width=(a-b).magnitude;
                var lead=H(a,hi);var end=H(b,hi);
                if(width>.12f && (Math.Abs(p.x)>102 || Math.Abs(p.z)>42)) {
                    float parapet=rim?.83f:.53f;
                    Pane(a,b,n,hi,hi+parapet,0xc8b692,34);
                    Pane(a,b,-n,hi,hi+parapet,0xada48f,34,.187f);
                    var x=Lift(lead,parapet);var z=Lift(end,parapet);
                    Face(x+n*.053f,z+n*.053f,z-n*.187f,x-n*.187f,Up,0xe0dbc7,34);
                }
                // Cantilevered drop-off hoods hang from the upper storey.
                // The projection does not put piers on the access loop.
                if(!rim && width>9.6f && Math.Abs(p.z)>32) {
                    float extent=Math.Min(15.72f,width-1.49f);
                    var x=H(p,6.3f)+n*.03f;var z=H(p,6.65f)+n*4.72f;
                    ThinDeck(x,z,extent,.35f,0xd9d2b8);
                    if(near) {
                        int div=Math.Max(3,(int)(extent/1.7f));
                        for(int i=0;i<=div;i++) {
                            var d=axis*((i/(float)div-.5f)*extent);
                            Rod(x+d,z+d,.107f,Alloy,5);
                            if(i%3==0)Rod(Lift(x+d,3.62f),z+d,.093f,Chrome,5);
                        }
                        var entry=H(p,0)+n*.113f;
                        GlassRun(entry-axis*3.64f,entry+axis*3.64f,n,.15f,5.5f,0x234653,1.39f,3.8f);
                    }
                }
                if(!near||width<1)return;
                int count=Math.Max(1,(int)Math.Round(width/(rim?6.32f:2.43f)));
                for(int j=0;j<count;j++){
                    var t=Mix(a,b,(j+.24f)/count);
                    Fin(H(t,.38f),H(t,hi-.62f),n,rim?.42f:.21f,rim?.29f:.133f,rim?0xc7b399:Chrome);
                }
            }
            void CourtLight(Vector3 p,float w,float d,float rise,float angle) {
                var u=Unit(angle)*w*.5f;var v=Left(u)*d*.5f;
                var apex=Lift(p,rise);
                var pts=new[]{p-u-v,p+u-v,p+u+v,p-u+v};
                for(int i=0;i<4;i++) {
                    var a=pts[i];var b=pts[(i+1)%4];
                    Tri(a,b,apex,Up,i%2==0?0x7e9da5:0x7195a2,18);
                    Rod(a,b,.18f,Alloy);Rod(a,apex,.22f,Alloy);
                    if(!near)continue;
                    int spans=Math.Max(2,(int)Math.Round((b-a).magnitude/1.88f));
                    for(int k=1;k<spans;k++)Rod(Mix(a,b,(float)k/spans),apex,.067f,Chrome,4);
                    for(int k=1;k<5;k++)Rod(Mix(a,apex,k*.2f),Mix(b,apex,k*.2f),.081f,Chrome,4);
                }
            }
            public void Boulevard() {
                Sections(true);
                // The centre court bridges the gap between the opposing
                // towers. Low parking crescents follow its perimeter.
                CourtLight(V(2.6f,11.51f,13.3f),41.92f,38.73f,7.15f,4);
                CourtLight(V(-13.37f,11.52f,54.89f),43.21f,18.65f,5.54f,-24);
                CourtLight(V(37.11f,11.53f,45.63f),26.84f,23.47f,4.48f,-2);
                CourtLight(V(-33.73f,11.54f,-36.12f),17.32f,20.25f,4.08f,-29);
                for(int s=-1;s<=1;s+=2) {
                    for(int i=0;i<4;i++) {
                        float x=s<0?-149+i*2.26f:135.15f+i*2;
                        float z=-49.12f+i*15.48f;
                        var p=V(x,11.54f,z);
                        var r=P(8.86f,0);
                        Ribbon(p-r,p+r,5.63f,0x6d7672,40);
                        if(near)for(int j=-1;j<=1;j+=2) {
                            var h=p+P(0,2.8f*j);
                            Truss(h-r,h+r,Up*.18f,P(0,.27f),0xe2d7bd,34);
                        }
                        for(int k=0;k<8;k++) {
                            var u=p+P(k*2.23f-8.7f,0);
                            Ribbon(Lift(u,.068f)-P(0,2.86f),Lift(u,.068f)+P(0,2.86f),.26f,0xede4d1,41);
                        }
                    }
                }
                if(!near)return;
                for(int j=0;j<DeckJoints.Length;j+=4) {
                    var a=V(DeckJoints[j],11.477f,DeckJoints[j+1]);
                    var b=V(DeckJoints[j+2],11.477f,DeckJoints[j+3]);
                    Ribbon(a,b,.078f,0x908875,34);
                }
                for(int i=0;i<9;i++) {
                    var a=V(-81.1f+i*6.07f,11.534f,44.84f+i*2.92f);
                    var b=a+P(-5.12f,11.16f);
                    Ribbon(a,b,3.95f,0x766c54,34);
                    for(int j=0;j<5;j++) {
                        var v=Lift(Mix(a,b,(j+.5f)/5),.066f);
                        Ribbon(v-P(1.94f,.91f),v+P(1.94f,.91f),.192f,Stone);
                    }
                }
                for(int j=0;j<4;j++) {
                    float z=26.33f+j*8.02f;
                    var p=V(92.2f,11.63f,z);
                    Ribbon(p-P(8.6f,0),p+P(8.6f,0),4.87f,0x4e818d,18);
                    for(int s=-1;s<=1;s+=2) {
                        var a=p+P(0,s*2.45f);
                        Rod(a-P(8.68f,0),a+P(8.68f,0),.18f,Alloy);
                    }
                }
            }

            // Indexed cross sections and exposed roofs derived from the survey.
            static readonly float[] DeckJoints={
                -111.3522f,-42.7829f,-109.7214f,-43.5854f,-108.5372f,-38.2055f,-96.8333f,-43.9645f,-94.2585f,-45.2315f,-92.4289f,-46.1318f,
                -105.7222f,-33.628f,-85.2189f,-43.7169f,-102.9071f,-29.0506f,-74.9567f,-42.8039f,-43.4241f,-58.3199f,-39.2666f,-60.3656f,
                -1.6349f,-78.8827f,1.7446f,-80.5456f,-100.0921f,-24.4732f,-60.5169f,-43.9466f,-50.8136f,-48.7212f,-36.5292f,-55.75f,
                -11.2092f,-68.209f,4.183f,-75.7829f,-110.8391f,-13.2224f,-98.2166f,-19.4334f,-97.4217f,-19.8246f,6.6213f,-71.0201f,
                -108.9949f,-8.1672f,-8.1533f,-57.7874f,78.7209f,-100.5349f,83.4612f,-102.8673f,-107.1507f,-3.1121f,-5.5019f,-53.1295f,
                82.0966f,-96.2333f,93.3927f,-101.7917f,-105.3065f,1.9431f,-83.9831f,-8.5494f,-76.7638f,-12.1017f,-2.7244f,-48.5336f,
                85.4723f,-91.9317f,101.6064f,-99.8707f,-103.4624f,6.9982f,-81.0896f,-4.0105f,-63.4448f,-12.6929f,0.053f,-43.9376f,
                88.848f,-87.6302f,109.3838f,-97.735f,-101.6182f,12.0534f,-78.1962f,0.5284f,-50.1257f,-13.284f,2.8305f,-39.3417f,
                92.2237f,-83.3286f,115.0595f,-94.5652f,-105.7968f,20.0721f,-75.3028f,5.0672f,-36.8067f,-13.8752f,5.6079f,-34.7458f,
                95.01f,-78.737f,120f,-91.0336f,-101.684f,24.011f,-72.4094f,9.6061f,-30.6666f,-10.9339f,8.3854f,-30.1498f,
                63.5363f,-57.2875f,67.099f,-59.0405f,97.4908f,-73.9951f,120f,-85.071f,-98.663f,28.4871f,-69.516f,14.145f,
                -34.8323f,-2.9215f,11.1629f,-25.5539f,59.9195f,-49.5452f,69.7934f,-54.4037f,99.9716f,-69.2532f,120f,-79.1084f,
                -98.4294f,34.3348f,-66.6225f,18.6838f,-38.9981f,5.0909f,13.9403f,-20.958f,56.3027f,-41.8029f,72.4879f,-49.767f,
                102.4524f,-64.5114f,120f,-73.1458f,-109.1317f,45.5636f,-63.7291f,23.2227f,-43.1639f,13.1034f,16.7458f,-16.3758f,
                52.6859f,-34.0606f,75.1823f,-45.1302f,104.251f,-59.4337f,120f,-67.1832f,-119f,56.382f,-60.8357f,27.7616f,
                -47.3296f,21.1158f,27.577f,-15.7429f,49.0691f,-26.3183f,77.8767f,-40.4934f,106.0207f,-54.3419f,120f,-61.2206f,
                -111.1436f,58.4788f,-57.9423f,32.3004f,-51.4954f,29.1282f,38.5814f,-15.1951f,45.4523f,-18.576f,80.5712f,-35.8566f,
                107.7904f,-49.2501f,120f,-55.258f,-100.9473f,59.4241f,69.3981f,-24.3962f,70.3045f,-24.8422f,88.4195f,-33.7559f,
                109.5581f,-44.1573f,120f,-49.2954f,-94.1573f,62.0456f,64.4744f,-16.0108f,72.983f,-20.1975f,94.9164f,-30.9901f,
                111.0713f,-38.9393f,120f,-43.3328f,-92.08f,66.9861f,59.5508f,-7.6255f,75.628f,-15.5364f,88.3646f,-21.8036f,
                112.3948f,-33.628f,120f,-37.3702f,-86.0522f,69.9827f,54.6272f,0.7598f,78.273f,-10.8753f,92.2676f,-17.7615f,
                113.5372f,-28.2275f,120f,-31.4076f,-79.6031f,72.772f,49.7036f,9.1452f,80.918f,-6.2142f,100.8852f,-16.0393f,
                114.457f,-22.7175f,120f,-25.445f,-73.038f,75.5041f,44.7799f,17.5305f,83.563f,-1.5531f,99.6634f,-9.4755f,
                112.704f,-15.8923f,120f,-19.4824f,-66.4729f,78.2363f,44.1226f,23.8166f,86.208f,3.108f,96.7641f,-2.0863f,
                112.6692f,-9.9125f,120f,-13.5197f,-60.2905f,81.1568f,56.0555f,23.9075f,88.853f,7.7691f,97.7524f,3.39f,
                112.6343f,-3.9327f,120f,-7.5571f,-54.5083f,84.2742f,67.9884f,23.9984f,91.498f,12.4302f,120f,-1.5945f,
                -48.726f,87.3916f,79.9213f,24.0893f,94.143f,17.0913f,120f,4.3681f,-42.4578f,90.2698f,91.8541f,24.1802f,
                96.788f,21.7524f,120f,10.3307f,-35.3795f,92.7495f,120f,16.2933f,-28.3012f,95.2292f,120f,22.2559f,
                36.8095f,69.1533f,41.2093f,66.9884f,45.1654f,65.0417f,120f,28.2185f,50.5511f,68.3542f,120f,34.1811f,
                64.2998f,67.5516f,120f,40.1437f,78.0484f,66.7491f,120f,46.1063f,91.7303f,65.9794f,120f,52.0689f,
                90.8933f,72.3538f,120f,58.0316f,91.0865f,78.2214f,120f,63.9942f,104.6876f,77.4914f,119.7009f,70.104f,
                88.9375f,-102.3771f,120f,-39.2498f,82.7001f,-102.9355f,92.5566f,-82.9044f,104.6005f,-58.4281f,120f,-27.1321f,
                113.5583f,-28.1057f,120f,-15.0145f,113.0366f,-17.0485f,120f,-2.8969f,112.6447f,-5.7271f,120f,9.2207f,
                94.0195f,-31.4609f,95.7486f,-27.947f,110.2156f,1.4539f,120f,21.3383f,86.8866f,-33.8393f,91.1485f,-25.178f,
                94.9183f,-17.5168f,99.3137f,-8.5842f,104.3315f,1.6134f,120f,33.456f,76.3957f,-43.0421f,96.6684f,-1.8424f,
                99.6682f,4.2538f,120f,45.5736f,63.4814f,-57.1698f,120f,57.6912f,60.5775f,-50.9537f,93.5167f,15.9876f,
                97.547f,24.1783f,120f,69.8088f,57.6736f,-44.7375f,68.4649f,-22.8068f,91.5843f,24.1781f,115.4964f,72.7739f,
                54.7697f,-38.5213f,65.2208f,-17.2819f,85.5993f,24.1325f,110.7761f,75.2987f,51.8659f,-32.3052f,61.9768f,-11.7571f,
                79.6142f,24.0869f,105.7272f,77.1555f,48.962f,-26.089f,58.7327f,-6.2322f,73.6292f,24.0413f,100.3162f,78.2765f,
                46.0581f,-19.8729f,55.4887f,-0.7074f,67.6441f,23.9957f,88.3845f,66.1457f,91.0529f,71.5687f,94.48f,78.5334f,
                42.4931f,-15.0003f,52.2447f,4.8175f,61.6591f,23.9501f,82.5884f,66.4841f,36.3807f,-15.3046f,49.0006f,10.3424f,
                55.674f,23.9046f,76.7922f,66.8224f,-1.2031f,-79.5675f,4.9837f,-66.9941f,30.2684f,-15.6089f,45.7566f,15.8672f,
                49.689f,23.859f,70.9961f,67.1607f,-4.5521f,-74.2559f,0.5308f,-63.926f,24.1561f,-15.9132f,42.5125f,21.3921f,
                43.704f,23.8134f,65.2f,67.4991f,-8.6313f,-70.4282f,-3.9221f,-60.858f,18.0438f,-16.2174f,59.4039f,67.8374f,
                -12.8197f,-66.8226f,53.6078f,68.1758f,-17.2577f,-63.7242f,46.2211f,65.2818f,-21.7229f,-60.6811f,41.1437f,67.0808f,
                -26.1881f,-57.638f,36.2178f,69.1875f,-30.6533f,-54.5949f,30.719f,70.1302f,-40.3758f,-62.236f,25.5589f,71.761f,
                -43.8556f,-57.1902f,20.3987f,73.3918f,-46.7054f,-50.8642f,15.4493f,75.4509f,-51.4502f,-48.3891f,-34.5172f,-13.9768f,
                -31.8756f,-8.6084f,10.8071f,78.1344f,-56.1949f,-45.9141f,-40.3524f,-13.7178f,-34.939f,-2.7163f,6.1649f,80.8178f,
                -61.1642f,-43.8953f,-46.1875f,-13.4588f,-38.0023f,3.1757f,0.5373f,81.4985f,-66.9033f,-43.4412f,-52.0227f,-13.1998f,
                -41.0657f,9.0678f,-4.0573f,84.2786f,-72.6424f,-42.9871f,-57.8579f,-12.9408f,-44.129f,14.9598f,-8.652f,87.0587f,
                -78.5685f,-42.9127f,-63.693f,-12.6818f,-47.1924f,20.8519f,-13.2466f,89.8388f,-84.9083f,-43.6793f,-69.5282f,-12.4228f,
                -50.2558f,26.7439f,-17.8412f,92.6189f,-91.9693f,-45.9115f,-75.3634f,-12.1638f,-53.3191f,32.636f,-21.5219f,97.2566f,
                -96.9718f,-43.9605f,-81.1985f,-11.9049f,-64.538f,21.9538f,-28.5197f,95.1526f,-102.8494f,-43.7876f,-35.7242f,92.6287f,
                -108.7269f,-43.6146f,-42.9288f,90.1048f,-102.5703f,-18.9852f,-50.7682f,86.2906f,-108.2454f,-18.4009f,-58.8837f,81.9153f,
                -108.486f,-6.7723f,-66.7039f,78.1401f,-103.3098f,15.8648f,-74.202f,75.0197f,-99.1086f,36.5205f,-81.7f,71.8993f,
                -102.8741f,40.9856f,-89.4327f,68.3022f,-107.2584f,44.1931f,-98.7909f,61.4014f,-111.6427f,47.4006f,-106.6451f,57.5571f,
                -116.027f,50.6081f,-112.3639f,58.0525f,
            };
            static readonly float[] RailsPlan={
                2f,-36.88f,14.194f,-38.7124f,14.8325f,2f,-38.7124f,14.8325f,-40.1921f,16.0911f,
                2f,-40.1921f,16.0911f,-41.2768f,17.7083f,2f,-41.2768f,17.7083f,-42.0354f,19.5082f,
                2f,-42.0354f,19.5082f,-42.6087f,21.3805f,2f,-42.6087f,21.3805f,-42.9661f,23.3037f,
                2f,-42.9661f,23.3037f,-43.1384f,25.252f,2f,-43.1384f,25.252f,-43.0955f,27.2081f,
                2f,-43.0955f,27.2081f,-42.8603f,29.1497f,2f,-42.8603f,29.1497f,-41.8126f,30.6364f,
                2f,-41.8126f,30.6364f,-40.0764f,31.539f,2f,-40.0764f,31.539f,-38.263f,32.274f,
                2f,-38.263f,32.274f,-36.3779f,32.7938f,2f,-36.3779f,32.7938f,-34.451f,33.1328f,
                2f,-34.451f,33.1328f,-32.4976f,33.2335f,2f,-32.4976f,33.2335f,-30.5519f,33.0711f,
                2f,-30.5519f,33.0711f,-28.6796f,32.5353f,2f,-28.6796f,32.5353f,-27.0284f,31.5149f,
                2f,-27.0284f,31.5149f,-25.856f,29.966f,3f,30.804f,24.582f,32.2908f,25.8315f,
                3f,32.2908f,25.8315f,34.1271f,26.4583f,3f,34.1271f,26.4583f,36.0719f,26.5601f,
                3f,36.0719f,26.5601f,38.0056f,26.2879f,3f,38.0056f,26.2879f,39.9087f,25.8268f,
                3f,39.9087f,25.8268f,41.7436f,25.1502f,3f,41.7436f,25.1502f,43.5068f,24.3035f,
                3f,43.5068f,24.3035f,45.1626f,23.2627f,3f,45.1626f,23.2627f,46.7031f,22.0573f,
                3f,46.7031f,22.0573f,47.4537f,20.4007f,3f,47.4537f,20.4007f,47.3402f,18.4475f,
                3f,47.3402f,18.4475f,47.0383f,16.5147f,3f,47.0383f,16.5147f,46.5191f,14.6293f,
                3f,46.5191f,14.6293f,45.8276f,12.7992f,3f,45.8276f,12.7992f,44.9154f,11.0695f,
                3f,44.9154f,11.0695f,43.7761f,9.4839f,3f,43.7761f,9.4839f,42.3592f,8.147f,
                3f,42.3592f,8.147f,40.6381f,7.2549f,3f,40.6381f,7.2549f,38.706f,7.04f,
                4f,4.966f,-38.652f,5.3121f,-40.5633f,4f,5.3121f,-40.5633f,4.9419f,-42.4671f,
                4f,4.9419f,-42.4671f,4.0528f,-44.1996f,4f,4.0528f,-44.1996f,2.854f,-45.7417f,
                4f,2.854f,-45.7417f,1.5015f,-47.1572f,4f,1.5015f,-47.1572f,-0.002f,-48.408f,
                4f,-0.002f,-48.408f,-1.6149f,-49.5146f,4f,-1.6149f,-49.5146f,-3.3418f,-50.4321f,
                4f,-3.3418f,-50.4321f,-5.1554f,-51.1643f,4f,-5.1554f,-51.1643f,-6.9644f,-50.978f,
                4f,-6.9644f,-50.978f,-8.6048f,-49.911f,4f,-8.6048f,-49.911f,-10.1313f,-48.6883f,
                4f,-10.1313f,-48.6883f,-11.5032f,-47.295f,4f,-11.5032f,-47.295f,-12.7397f,-45.779f,
                4f,-12.7397f,-45.779f,-13.7815f,-44.1241f,4f,-13.7815f,-44.1241f,-14.5897f,-42.3466f,
                4f,-14.5897f,-42.3466f,-15.0431f,-40.4529f,4f,-15.0431f,-40.4529f,-14.9571f,-38.5156f,
                4f,-14.9571f,-38.5156f,-14.176f,-36.736f,5f,-30.34f,7.508f,-32.0159f,8.4416f,
                5f,-32.0159f,8.4416f,-33.4015f,9.8017f,5f,-33.4015f,9.8017f,-34.5314f,11.3831f,
                5f,-34.5314f,11.3831f,-35.2503f,13.1961f,5f,-35.2503f,13.1961f,-35.6648f,15.0944f,
                5f,-35.6648f,15.0944f,-35.8822f,17.03f,5f,-35.8822f,17.03f,-35.9857f,18.9772f,
                5f,-35.9857f,18.9772f,-35.9844f,20.9265f,5f,-35.9844f,20.9265f,-35.7639f,22.8644f,
                5f,-35.7639f,22.8644f,-35.2041f,24.7061f,5f,-35.2041f,24.7061f,-33.5879f,25.7957f,
                5f,-33.5879f,25.7957f,-31.8629f,26.7059f,5f,-31.8629f,26.7059f,-30.0398f,27.3984f,
                5f,-30.0398f,27.3984f,-28.1839f,27.997f,5f,-28.1839f,27.997f,-26.2989f,28.4896f,
                5f,-26.2989f,28.4896f,-24.3827f,28.7727f,5f,-24.3827f,28.7727f,-22.4361f,28.6504f,
                5f,-22.4361f,28.6504f,-20.5832f,28.0593f,5f,-20.5832f,28.0593f,-18.8646f,27.1555f,
                5f,-18.8646f,27.1555f,-17.46f,25.846f,6f,21.708f,22.382f,23.3696f,23.3436f,
                6f,23.3696f,23.3436f,25.2476f,23.8402f,6f,25.2476f,23.8402f,27.1846f,24.0072f,
                6f,27.1846f,24.0072f,29.1101f,23.692f,6f,29.1101f,23.692f,30.9548f,23.0784f,
                6f,30.9548f,23.0784f,32.7283f,22.2722f,6f,32.7283f,22.2722f,34.4516f,21.3582f,
                6f,34.4516f,21.3582f,36.1277f,20.3618f,6f,36.1277f,20.3618f,37.677f,19.1758f,
                6f,37.677f,19.1758f,38.9882f,17.7622f,6f,38.9882f,17.7622f,39.0918f,15.815f,
                6f,39.0918f,15.815f,38.9829f,13.8669f,6f,38.9829f,13.8669f,38.6445f,11.9455f,
                6f,38.6445f,11.9455f,38.2129f,10.0431f,6f,38.2129f,10.0431f,37.667f,8.1725f,
                6f,37.667f,8.1725f,36.9218f,6.3826f,6f,36.9218f,6.3826f,35.8263f,4.7681f,
                6f,35.8263f,4.7681f,34.3656f,3.4828f,6f,34.3656f,3.4828f,32.7068f,2.4719f,
                6f,32.7068f,2.4719f,30.86f,1.942f,7f,7.602f,-29.678f,7.6034f,-31.5973f,
                7f,7.6034f,-31.5973f,7.0989f,-33.4713f,7f,7.0989f,-33.4713f,6.2707f,-35.2291f,
                7f,6.2707f,-35.2291f,5.0388f,-36.7408f,7f,5.0388f,-36.7408f,3.5875f,-38.0326f,
                7f,3.5875f,-38.0326f,2.005f,-39.167f,7f,2.005f,-39.167f,0.355f,-40.2056f,
                7f,0.355f,-40.2056f,-1.3446f,-41.1589f,7f,-1.3446f,-41.1589f,-3.1492f,-41.8978f,
                7f,-3.1492f,-41.8978f,-5.0279f,-42.3201f,7f,-5.0279f,-42.3201f,-6.7682f,-41.443f,
                7f,-6.7682f,-41.443f,-8.4022f,-40.3788f,7f,-8.4022f,-40.3788f,-9.8997f,-39.13f,
                7f,-9.8997f,-39.13f,-11.3252f,-37.8001f,7f,-11.3252f,-37.8001f,-12.6748f,-36.3952f,
                7f,-12.6748f,-36.3952f,-13.8574f,-34.8618f,7f,-13.8574f,-34.8618f,-14.7003f,-33.1033f,
                7f,-14.7003f,-33.1033f,-15.0882f,-31.1977f,7f,-15.0882f,-31.1977f,-15.1408f,-29.2569f,
                7f,-15.1408f,-29.2569f,-14.68f,-27.394f,8f,-23.706f,1.126f,-25.45f,2.1043f,
                8f,-25.45f,2.1043f,-26.911f,3.4566f,8f,-26.911f,3.4566f,-28.0145f,5.1238f,
                8f,-28.0145f,5.1238f,-28.8763f,6.9296f,8f,-28.8763f,6.9296f,-29.2019f,8.9097f,
                8f,-29.2019f,8.9097f,-29.357f,10.9093f,8f,-29.357f,10.9093f,-29.4225f,12.9142f,
                8f,-29.4225f,12.9142f,-29.3665f,14.9186f,8f,-29.3665f,14.9186f,-29.1557f,16.9122f,
                8f,-29.1557f,16.9122f,-28.7837f,18.8817f,8f,-28.7837f,18.8817f,-27.608f,20.379f,
                8f,-27.608f,20.379f,-25.8888f,21.4126f,8f,-25.8888f,21.4126f,-24.098f,22.3149f,
                8f,-24.098f,22.3149f,-22.2416f,23.0729f,8f,-22.2416f,23.0729f,-20.3455f,23.7281f,
                8f,-20.3455f,23.7281f,-18.4193f,24.2806f,8f,-18.4193f,24.2806f,-16.4507f,24.6701f,
                8f,-16.4507f,24.6701f,-14.4677f,24.4109f,8f,-14.4677f,24.4109f,-12.5364f,23.8901f,
                8f,-12.5364f,23.8901f,-10.7992f,22.9207f,8f,-10.7992f,22.9207f,-9.33f,21.564f,
                9f,12.84f,19.952f,14.5664f,20.9604f,9f,14.5664f,20.9604f,16.4757f,21.5222f,
                9f,16.4757f,21.5222f,18.4732f,21.61f,9f,18.4732f,21.61f,20.4648f,21.417f,
                9f,20.4648f,21.417f,22.3359f,20.6915f,9f,22.3359f,20.6915f,24.1343f,19.8034f,
                9f,24.1343f,19.8034f,25.891f,18.8348f,9f,25.891f,18.8348f,27.5822f,17.7576f,
                9f,27.5822f,17.7576f,29.1856f,16.5536f,9f,29.1856f,16.5536f,30.6891f,15.2282f,
                9f,30.6891f,15.2282f,31.3698f,13.4503f,9f,31.3698f,13.4503f,31.384f,11.4442f,
                9f,31.384f,11.4442f,31.2387f,9.4443f,9f,31.2387f,9.4443f,30.9359f,7.4619f,
                9f,30.9359f,7.4619f,30.5204f,5.4993f,9f,30.5204f,5.4993f,30.0014f,3.5633f,
                9f,30.0014f,3.5633f,29.3321f,1.6713f,9f,29.3321f,1.6713f,28.1062f,0.0906f,
                9f,28.1062f,0.0906f,26.6702f,-1.3009f,9f,26.6702f,-1.3009f,24.9487f,-2.3002f,
                9f,24.9487f,-2.3002f,23.028f,-2.854f,10f,9.944f,-20.764f,9.9434f,-22.7634f,
                10f,9.9434f,-22.7634f,9.4734f,-24.6974f,10f,9.4734f,-24.6974f,8.5503f,-26.4714f,
                10f,8.5503f,-26.4714f,7.3985f,-28.1082f,10f,7.3985f,-28.1082f,5.836f,-29.3673f,
                10f,5.836f,-29.3673f,4.1668f,-30.479f,10f,4.1668f,-30.479f,2.4497f,-31.5161f,
                10f,2.4497f,-31.5161f,0.6726f,-32.4445f,10f,0.6726f,-32.4445f,-1.1711f,-33.2321f,
                10f,-1.1711f,-33.2321f,-3.0705f,-33.8719f,10f,-3.0705f,-33.8719f,-4.9555f,-33.5873f,
                10f,-4.9555f,-33.5873f,-6.695f,-32.5886f,10f,-6.695f,-32.5886f,-8.3569f,-31.4663f,
                10f,-8.3569f,-31.4663f,-9.9265f,-30.2185f,10f,-9.9265f,-30.2185f,-11.4212f,-28.8807f,
                10f,-11.4212f,-28.8807f,-12.8406f,-27.4656f,10f,-12.8406f,-27.4656f,-14.1477f,-25.9429f,
                10f,-14.1477f,-25.9429f,-14.893f,-24.0869f,10f,-14.893f,-24.0869f,-15.386f,-22.1482f,
                10f,-15.386f,-22.1482f,-15.3924f,-20.1594f,10f,-15.3924f,-20.1594f,-14.922f,-18.216f,
                11f,-17.582f,-4.306f,-19.2989f,-3.3119f,11f,-19.2989f,-3.3119f,-20.7658f,-1.9891f,
                11f,-20.7658f,-1.9891f,-21.8779f,-0.354f,11f,-21.8779f,-0.354f,-22.3769f,1.528f,
                11f,-22.3769f,1.528f,-22.4889f,3.5163f,11f,-22.4889f,3.5163f,-22.466f,5.5078f,
                11f,-22.466f,5.5078f,-22.3604f,7.4961f,11f,-22.3604f,7.4961f,-22.1269f,9.4725f,
                11f,-22.1269f,9.4725f,-21.801f,11.4371f,11f,-21.801f,11.4371f,-21.3241f,13.3658f,
                11f,-21.3241f,13.3658f,-20.2867f,14.9672f,11f,-20.2867f,14.9672f,-18.6526f,16.0979f,
                11f,-18.6526f,16.0979f,-16.922f,17.0831f,11f,-16.922f,17.0831f,-15.1527f,17.9953f,
                11f,-15.1527f,17.9953f,-13.3278f,18.7921f,11f,-13.3278f,18.7921f,-11.468f,19.5046f,
                11f,-11.468f,19.5046f,-9.5648f,20.0888f,11f,-9.5648f,20.0888f,-7.6362f,20.3545f,
                11f,-7.6362f,20.3545f,-5.7155f,19.875f,11f,-5.7155f,19.875f,-3.9657f,18.9563f,
                11f,-3.9657f,18.9563f,-2.432f,17.688f,12f,5.032f,17.474f,6.7648f,18.4441f,
                12f,6.7648f,18.4441f,8.6493f,19.033f,12f,8.6493f,19.033f,10.6233f,19.1447f,
                12f,10.6233f,19.1447f,12.4973f,18.6101f,12f,12.4973f,18.6101f,14.2645f,17.6917f,
                12f,14.2645f,17.6917f,15.961f,16.6478f,12f,15.961f,16.6478f,17.6131f,15.536f,
                12f,17.6131f,15.536f,19.1964f,14.3292f,12f,19.1964f,14.3292f,20.716f,13.0422f,
                12f,20.716f,13.0422f,22.125f,11.6403f,12f,22.125f,11.6403f,22.9729f,9.9304f,
                12f,22.9729f,9.9304f,23.1059f,7.9476f,12f,23.1059f,7.9476f,23.0684f,5.9562f,
                12f,23.0684f,5.9562f,22.951f,3.9691f,12f,22.951f,3.9691f,22.6917f,1.9945f,
                12f,22.6917f,1.9945f,22.343f,0.0333f,12f,22.343f,0.0333f,21.8771f,-1.9027f,
                12f,21.8771f,-1.9027f,21.1219f,-3.6961f,12f,21.1219f,-3.6961f,19.7229f,-5.0957f,
                12f,19.7229f,-5.0957f,18.0333f,-6.1243f,12f,18.0333f,-6.1243f,16.16f,-6.796f,
                13f,11.674f,-12.77f,11.6499f,-14.7555f,13f,11.6499f,-14.7555f,11.2167f,-16.6824f,
                13f,11.2167f,-16.6824f,10.3313f,-18.4511f,13f,10.3313f,-18.4511f,8.9332f,-19.8073f,
                13f,8.9332f,-19.8073f,7.254f,-20.8787f,13f,7.254f,-20.8787f,5.5052f,-21.833f,
                13f,5.5052f,-21.833f,3.7169f,-22.7093f,13f,3.7169f,-22.7093f,1.8763f,-23.468f,
                13f,1.8763f,-23.468f,0.0009f,-24.139f,13f,0.0009f,-24.139f,-1.916f,-24.6655f,
                13f,-1.916f,-24.6655f,-3.8179f,-24.5413f,13f,-3.8179f,-24.5413f,-5.6027f,-23.665f,
                13f,-5.6027f,-23.665f,-7.3103f,-22.6397f,13f,-7.3103f,-22.6397f,-8.9697f,-21.5392f,
                13f,-8.9697f,-21.5392f,-10.5563f,-20.335f,13f,-10.5563f,-20.335f,-12.0853f,-19.058f,
                13f,-12.0853f,-19.058f,-13.5292f,-17.6864f,13f,-13.5292f,-17.6864f,-14.706f,-16.1355f,
                13f,-14.706f,-16.1355f,-15.2219f,-14.2251f,13f,-15.2219f,-14.2251f,-15.2684f,-12.2473f,
                13f,-15.2684f,-12.2473f,-14.918f,-10.288f,14f,-10.328f,10.778f,-8.8718f,12.0856f,
                14f,-8.8718f,12.0856f,-7.2981f,13.2541f,14f,-7.2981f,13.2541f,-5.6608f,14.3301f,
                14f,-5.6608f,14.3301f,-3.9885f,15.3498f,14f,-3.9885f,15.3498f,-2.2523f,16.2593f,
                14f,-2.2523f,16.2593f,-0.5127f,17.1623f,14f,-0.5127f,17.1623f,1.233f,18.0536f,
                14f,1.233f,18.0536f,2.9293f,17.2571f,14f,2.9293f,17.2571f,4.541f,16.1485f,
                14f,4.541f,16.1485f,6.0936f,14.9521f,14f,6.0936f,14.9521f,7.5681f,13.664f,
                14f,7.5681f,13.664f,8.992f,12.3176f,14f,8.992f,12.3176f,10.3227f,10.8785f,
                14f,10.3227f,10.8785f,11.534f,9.342f,15f,14.294f,3.448f,14.6633f,1.5119f,
                15f,14.6633f,1.5119f,14.8588f,-0.4527f,15f,14.8588f,-0.4527f,14.9342f,-2.4251f,
                15f,14.9342f,-2.4251f,14.9406f,-4.3979f,15f,14.9406f,-4.3979f,14.8331f,-6.3693f,
                15f,14.8331f,-6.3693f,14.6575f,-8.3343f,15f,14.6575f,-8.3343f,14.352f,-10.2552f,
                15f,14.352f,-10.2552f,12.5142f,-10.9766f,15f,12.5142f,-10.9766f,10.6843f,-11.7175f,
                15f,10.6843f,-11.7175f,8.8596f,-12.4715f,15f,8.8596f,-12.4715f,6.9901f,-13.1002f,
                15f,6.9901f,-13.1002f,5.0966f,-13.6572f,15f,5.0966f,-13.6572f,3.1717f,-14.0959f,
                15f,3.1717f,-14.0959f,1.218f,-14.358f,16f,-5.14f,-13.774f,-6.9387f,-13.1517f,
                16f,-6.9387f,-13.1517f,-8.6797f,-12.3751f,16f,-8.6797f,-12.3751f,-10.3696f,-11.4946f,
                16f,-10.3696f,-11.4946f,-12.0314f,-10.5629f,16f,-12.0314f,-10.5629f,-13.6265f,-9.5189f,
                16f,-13.6265f,-9.5189f,-15.2085f,-8.4559f,16f,-15.2085f,-8.4559f,-16.416f,-7.1771f,
                16f,-16.416f,-7.1771f,-16.3291f,-5.2728f,16f,-16.3291f,-5.2728f,-16.1108f,-3.3792f,
                16f,-16.1108f,-3.3792f,-15.8844f,-1.4864f,16f,-15.8844f,-1.4864f,-15.4911f,0.3786f,
                16f,-15.4911f,0.3786f,-15.0408f,2.2296f,16f,-15.0408f,2.2296f,-14.4952f,4.0562f,
                16f,-14.4952f,4.0562f,-13.766f,5.816f,17f,3.34f,10.686f,5.3309f,10.3282f,
                17f,5.3309f,10.3282f,7.2323f,9.6642f,17f,7.2323f,9.6642f,9.1027f,8.8938f,
                17f,9.1027f,8.8938f,10.9602f,8.1f,17f,10.9602f,8.1f,12.6188f,6.9421f,
                17f,12.6188f,6.9421f,13.2759f,5.3078f,17f,13.2759f,5.3078f,12.8874f,3.3247f,
                17f,12.8874f,3.3247f,12.4115f,1.3622f,17f,12.4115f,1.3622f,11.7034f,-0.5326f,
                17f,11.7034f,-0.5326f,10.9333f,-2.3981f,17f,10.9333f,-2.3981f,9.922f,-4.15f,
                18f,7.032f,-8.108f,5.6594f,-9.5271f,18f,5.6594f,-9.5271f,4.1412f,-10.7985f,
                18f,4.1412f,-10.7985f,2.5984f,-12.0344f,18f,2.5984f,-12.0344f,0.872f,-13.0046f,
                18f,0.872f,-13.0046f,-0.8544f,-13.9747f,18f,-0.8544f,-13.9747f,-2.5998f,-14.0831f,
                18f,-2.5998f,-14.0831f,-4.1476f,-12.8591f,18f,-4.1476f,-12.8591f,-5.543f,-11.454f,
                18f,-5.543f,-11.454f,-6.9165f,-10.0306f,18f,-6.9165f,-10.0306f,-8.05f,-8.4067f,
                18f,-8.05f,-8.4067f,-9.168f,-6.774f,19f,-11.236f,-2.156f,-11.7257f,-0.2481f,
                19f,-11.7257f,-0.2481f,-12.2031f,1.6616f,19f,-12.2031f,1.6616f,-12.3035f,3.6287f,
                19f,-12.3035f,3.6287f,-12.4039f,5.5958f,19f,-12.4039f,5.5958f,-12.4773f,7.5621f,
                19f,-12.4773f,7.5621f,-11.4045f,8.8779f,19f,-11.4045f,8.8779f,-9.582f,9.625f,
                19f,-9.582f,9.625f,-7.7265f,10.2639f,19f,-7.7265f,10.2639f,-5.7975f,10.6626f,
                19f,-5.7975f,10.6626f,-3.8686f,11.0613f,19f,-3.8686f,11.0613f,-1.9f,11.106f,
                20f,-5.862f,6.556f,-4.336f,7.7841f,20f,-4.336f,7.7841f,-2.7385f,8.9226f,
                20f,-2.7385f,8.9226f,-1.1039f,10.0058f,20f,-1.1039f,10.0058f,0.5933f,10.9902f,
                20f,0.5933f,10.9902f,2.1348f,9.9307f,20f,2.1348f,9.9307f,3.5851f,8.6105f,
                20f,3.5851f,8.6105f,4.9659f,7.2183f,20f,4.9659f,7.2183f,6.222f,5.716f,
            };
            static readonly float[] Heights={
                14.8f,27f,72f,95f,120f,152f,186f,221f,261f,301f,
                344f,390f,442f,503f,526f,546f,565f,586f,605f,624f,
                643f,662f,682f,701f,720f,739f,758f,828f,
            };
            static readonly float[] OfficePlan={
                -27.0843f,15.3672f,0.228f,-31.1457f,26.8562f,15.7786f,
            };
            static readonly float[] HotelPlan={
                26.2567f,-16.7545f,1.3688f,31.115f,-27.6235f,-14.3638f,
            };
            static readonly int[] Contours={
                0,0,0,0,1,0,591,1,0,197,1,2,591,771,
                2,0,374,2,3,771,855,3,0,527,3,4,855,939,
                4,0,670,4,5,939,1023,5,0,803,5,6,1023,1107,
                6,0,928,6,7,1107,1191,7,0,1047,7,8,1191,1275,
                8,0,1160,8,9,1275,1371,9,0,1267,9,10,1371,1467,
                10,0,1364,10,11,1467,1563,11,0,1451,11,12,1563,1650,
                12,0,1526,12,13,1650,1734,13,0,1590,13,14,1734,1818,
                14,0,1644,14,15,1818,1863,15,0,1684,15,16,1863,1920,
                16,0,1722,16,17,1920,1971,17,0,1755,17,18,1971,2019,
                18,0,1786,18,19,2019,2064,19,0,1819,19,20,2064,2109,
                20,0,1854,20,21,2109,2151,21,0,1888,21,22,2151,2193,
                22,0,1919,22,23,2193,2232,23,0,1946,23,24,2232,2376,
                24,0,1994,24,25,2376,2424,25,0,2031,25,26,2424,2472,
                26,0,2066,26,27,2472,2538,30,0,2090,27,30,2538,3117,
                0,1,2281,30,31,3117,3474,1,1,2400,31,32,3474,3591,
                2,1,2500,32,33,3591,3639,3,1,2578,33,34,3639,3696,
                4,1,2656,34,35,3696,3738,5,1,2724,35,36,3738,3789,
                6,1,2790,36,37,3789,3834,7,1,2851,37,38,3834,3873,
                8,1,2904,38,39,3873,3915,9,1,2954,39,40,3915,3948,
                10,1,2996,40,41,3948,3993,11,1,3038,41,42,3993,4035,
                12,1,3074,42,43,4035,4071,13,1,3103,43,44,4071,4122,
                14,1,3131,44,45,4122,4146,15,1,3149,45,46,4146,4167,
                16,1,3164,46,47,4167,4191,17,1,3183,47,48,4191,4206,
                18,1,3197,48,49,4206,4227,19,1,3213,49,50,4227,4248,
                20,1,3228,50,51,4248,4266,21,1,3242,51,52,4266,4287,
                22,1,3258,52,53,4287,4305,23,1,3273,53,54,4305,4392,
                24,1,3302,54,55,4392,4425,25,1,3328,55,56,4425,4458,
                26,1,3350,56,57,4458,4488,30,1,3362,57,60,4488,4905,
            };
            static readonly int[] Ends={
                47,347,518,661,794,917,1036,1149,1256,1353,1440,1517,1581,1635,1679,1714,1749,1777,
                1810,1845,1883,1913,1942,1964,2024,2060,2090,2275,2278,2281,2322,2478,2567,2642,2716,2780,
                2840,2898,2947,2993,3030,3068,3099,3124,3144,3161,3175,3195,3208,3224,3238,3250,3271,3284,
                3320,3345,3362,3493,3496,3499,
            };
            static readonly int[] Index={
                44,43,42,44,41,40,34,38,37,34,37,36,36,35,34,32,47,48,
                49,50,51,52,53,54,55,56,57,33,58,59,60,61,62,62,63,64,
                45,65,66,67,68,69,70,71,72,73,74,75,76,77,78,79,80,81,
                82,83,84,2,85,86,87,88,89,89,90,91,14,92,93,94,95,96,
                97,98,99,100,101,102,103,104,105,106,107,108,109,110,111,18,112,113,
                114,115,116,116,117,118,29,119,120,121,122,123,124,125,126,127,128,129,
                47,32,31,130,30,29,28,27,26,28,25,24,19,23,22,19,21,20,
                131,16,15,13,12,11,13,10,9,3,8,7,3,6,5,5,4,3,
                46,1,0,41,44,42,38,34,39,32,48,132,133,49,51,134,52,54,
                33,57,135,58,33,136,137,60,62,62,64,138,45,66,139,45,67,69,
                140,70,72,141,73,75,142,76,78,143,79,81,2,84,144,85,2,145,
                146,87,89,89,91,147,14,93,148,14,94,96,149,97,99,150,100,102,
                151,103,105,152,106,108,18,111,153,112,18,154,155,114,116,116,118,156,
                29,120,157,29,121,123,130,124,126,158,127,129,30,47,31,25,28,26,
                21,19,22,10,13,11,3,7,6,39,44,40,44,39,34,32,132,159,
                133,51,160,134,54,161,57,33,55,33,59,137,34,137,62,65,45,162,
                45,69,163,70,140,163,73,141,164,142,78,165,143,81,166,84,2,82,
                3,86,146,3,146,89,13,147,167,14,96,168,97,149,168,100,150,169,
                151,105,170,152,108,171,111,18,109,19,113,155,19,155,116,29,156,172,
                29,123,173,124,130,173,127,158,174,47,30,175,23,28,24,116,23,19,
                8,13,9,62,44,34,133,32,159,32,160,134,55,33,161,136,33,176,
                162,45,138,45,163,140,46,164,141,1,165,143,177,2,144,145,2,177,
                92,14,167,15,168,149,15,169,150,17,170,152,109,18,171,154,18,178,
                119,29,172,29,173,130,30,174,158,175,30,179,113,19,18,89,8,3,
                137,34,33,160,32,133,176,33,135,45,139,180,82,2,166,14,148,181,
                178,18,153,29,157,182,179,30,183,23,116,28,86,3,2,32,134,33,
                45,140,46,94,14,181,121,29,182,30,158,183,8,89,13,161,33,134,
                174,30,130,138,44,62,156,29,28,44,138,45,156,28,116,67,45,180,
                171,18,152,164,46,140,17,152,18,46,141,184,170,17,151,185,46,184,
                151,17,186,187,46,185,188,186,17,189,46,187,190,188,17,1,46,189,
                131,190,17,1,189,191,16,131,17,1,191,192,193,131,15,1,192,194,
                195,193,15,142,1,194,196,195,15,165,1,142,150,196,15,1,143,2,
                169,15,149,166,2,143,168,15,14,147,13,89,13,167,14,347,207,206,
                348,205,204,349,203,202,202,201,200,197,350,198,351,197,346,346,345,351,
                205,347,206,352,204,203,353,200,199,350,197,351,205,348,347,354,198,350,
                204,352,348,198,354,199,203,349,352,353,199,354,355,349,202,200,353,355,
                200,355,202,356,304,303,300,302,301,357,300,299,296,358,297,358,296,295,
                359,307,306,360,305,304,361,300,357,362,297,358,305,359,306,297,362,298,
                359,305,360,363,298,362,304,356,360,298,363,299,364,356,303,299,363,357,
                302,364,303,300,361,302,364,302,361,365,254,253,250,252,251,366,250,249,
                246,367,247,367,246,245,368,257,256,369,255,254,370,250,366,371,247,367,
                255,368,256,247,371,248,368,255,369,372,248,371,254,365,369,248,372,249,
                373,365,253,249,372,366,252,373,253,250,370,252,373,252,370,518,471,519,
                520,469,468,521,468,467,464,466,465,521,464,463,522,462,461,458,523,459,
                524,457,456,524,456,455,525,475,474,471,518,472,519,469,520,521,466,464,
                526,459,523,457,524,458,473,525,474,469,519,470,521,463,462,523,458,524,
                525,473,518,459,526,460,472,518,473,460,526,461,470,519,471,522,461,526,
                468,521,520,462,522,521,466,521,467,661,576,662,663,574,573,664,573,572,
                569,571,570,664,569,568,665,564,666,563,666,564,667,562,561,667,561,560,
                668,580,579,576,661,577,662,574,663,569,664,571,564,665,565,562,667,563,
                578,668,579,574,662,575,664,568,567,666,563,667,668,578,661,565,665,566,
                577,661,578,669,566,665,575,662,576,566,669,567,573,664,663,664,567,669,
                571,664,572,794,790,788,790,789,788,795,786,785,796,783,797,798,782,781,
                798,781,780,780,779,798,799,675,674,800,673,672,801,671,670,794,792,791,
                794,791,790,794,786,795,782,797,783,782,798,797,673,799,674,800,671,801,
                792,802,793,783,796,784,784,796,785,799,673,800,801,793,802,795,785,796,
                671,800,672,786,794,787,793,801,670,787,794,788,792,794,802,917,881,880,
                918,879,878,919,877,876,876,875,874,920,873,872,869,921,870,921,869,868,
                922,867,866,923,884,883,881,924,882,925,878,877,919,874,873,926,870,921,
                867,922,868,882,923,883,917,880,879,870,926,871,868,922,921,923,882,924,
                927,871,926,881,917,924,871,927,872,879,918,917,920,872,927,878,925,918,
                873,920,919,877,919,925,874,919,876,1036,968,967,1037,966,965,1038,964,963,
                963,962,961,1039,960,959,956,1040,957,1040,956,955,1041,954,953,1042,971,970,
                968,1043,969,1044,964,1038,1038,961,960,1045,957,1040,954,1041,955,969,1042,970,
                1036,967,966,957,1045,958,955,1041,1040,1042,969,1043,1046,958,1045,968,1036,1043,
                958,1046,959,966,1037,1036,1039,959,1046,965,1044,1037,960,1039,1038,964,1044,965,
                961,1038,963,1144,1146,1145,1149,1144,1143,1139,1150,1140,1138,1150,1139,1151,1138,1137,
                1137,1136,1151,1152,1052,1051,1047,1153,1048,1153,1047,1154,1146,1149,1147,1149,1146,1144,
                1155,1140,1150,1150,1138,1151,1050,1152,1051,1048,1153,1049,1156,1147,1149,1140,1155,1141,
                1152,1050,1157,1147,1156,1148,1158,1141,1155,1049,1157,1050,1141,1158,1142,1157,1049,1153,
                1159,1142,1158,1148,1154,1047,1142,1159,1143,1154,1148,1156,1143,1159,1149,1256,1226,1225,
                1257,1224,1223,1258,1222,1221,1259,1219,1217,1219,1218,1217,1260,1216,1215,1261,1212,1262,
                1210,1262,1211,1263,1210,1209,1263,1208,1207,1264,1229,1228,1226,1256,1264,1265,1223,1222,
                1259,1217,1216,1260,1215,1214,1262,1210,1263,1208,1263,1209,1227,1264,1228,1256,1224,1257,
                1219,1259,1220,1211,1262,1212,1226,1264,1227,1212,1261,1213,1224,1256,1225,1266,1213,1261,
                1223,1265,1257,1213,1266,1214,1222,1258,1265,1260,1214,1266,1220,1258,1221,1216,1260,1259,
                1258,1220,1259,1353,1301,1300,1354,1299,1298,1355,1297,1296,1356,1294,1292,1294,1293,1292,
                1357,1291,1290,1358,1287,1359,1285,1359,1286,1360,1285,1284,1360,1283,1282,1361,1304,1303,
                1301,1353,1361,1362,1298,1297,1356,1292,1291,1357,1290,1289,1359,1285,1360,1283,1360,1284,
                1302,1361,1303,1353,1299,1354,1294,1356,1295,1286,1359,1287,1301,1361,1302,1287,1358,1288,
                1299,1353,1300,1363,1288,1358,1298,1362,1354,1288,1363,1289,1297,1355,1362,1357,1289,1363,
                1295,1355,1296,1291,1357,1356,1355,1295,1356,1435,1440,1436,1433,1435,1434,1440,1433,1432,
                1428,1441,1429,1442,1428,1427,1442,1427,1426,1443,1425,1424,1424,1423,1443,1444,1369,1368,
                1445,1366,1365,1446,1364,1439,1447,1439,1438,1448,1436,1440,1449,1432,1431,1441,1428,1442,
                1425,1443,1426,1367,1444,1368,1366,1444,1367,1448,1438,1437,1450,1429,1441,1426,1443,1442,
                1366,1445,1444,1445,1364,1446,1429,1450,1430,1364,1445,1365,1449,1430,1450,1439,1447,1446,
                1430,1449,1431,1438,1448,1447,1432,1449,1440,1436,1448,1437,1433,1440,1435,1517,1493,1492,
                1518,1491,1490,1488,1519,1489,1486,1488,1487,1519,1486,1485,1520,1484,1483,1521,1482,1481,
                1522,1479,1478,1522,1478,1477,1477,1476,1522,1523,1497,1496,1517,1494,1493,1518,1492,1491,
                1519,1488,1486,1520,1483,1482,1479,1522,1480,1495,1523,1496,1494,1523,1495,1524,1485,1484,
                1521,1480,1522,1494,1517,1523,1525,1489,1519,1480,1521,1481,1492,1518,1517,1482,1521,1520,
                1490,1525,1518,1484,1520,1524,1489,1525,1490,1485,1524,1519,1581,1546,1545,1582,1545,1544,
                1541,1583,1542,1539,1541,1540,1583,1539,1538,1584,1537,1536,1585,1535,1534,1586,1532,1531,
                1586,1531,1530,1587,1550,1549,1581,1547,1546,1588,1542,1583,1539,1583,1541,1584,1536,1535,
                1532,1586,1533,1548,1587,1549,1547,1587,1548,1589,1538,1537,1585,1533,1586,1547,1581,1587,
                1542,1588,1543,1533,1585,1534,1545,1582,1581,1535,1585,1584,1543,1582,1544,1537,1584,1589,
                1582,1543,1588,1538,1589,1583,1635,1632,1631,1636,1625,1624,1626,1628,1627,1637,1626,1625,
                1638,1624,1623,1639,1621,1620,1640,1620,1619,1640,1618,1617,1641,1592,1591,1642,1634,1633,
                1642,1633,1632,1637,1628,1626,1628,1637,1629,1639,1620,1640,1618,1640,1619,1590,1641,1591,
                1634,1641,1590,1643,1629,1637,1621,1639,1622,1634,1642,1641,1629,1643,1630,1638,1622,1639,
                1632,1635,1642,1622,1638,1623,1630,1635,1631,1624,1638,1636,1635,1630,1643,1625,1636,1637,
                1679,1666,1665,1680,1664,1663,1660,1681,1661,1682,1660,1659,1659,1658,1682,1683,1669,1668,
                1683,1667,1666,1680,1663,1662,1681,1660,1682,1667,1683,1668,1661,1681,1662,1666,1679,1683,
                1680,1662,1681,1680,1679,1665,1664,1680,1665,1714,1694,1693,1691,1693,1692,1688,1715,1689,
                1715,1688,1687,1687,1686,1716,1717,1698,1697,1718,1696,1695,1719,1693,1691,1720,1689,1715,
                1687,1716,1715,1718,1717,1697,1694,1721,1695,1689,1720,1690,1696,1718,1697,1690,1720,1691,
                1718,1695,1721,1691,1720,1719,1694,1714,1721,1693,1719,1714,1744,1746,1745,1749,1743,1742,
                1740,1749,1741,1750,1740,1739,1751,1724,1723,1752,1722,1748,1753,1747,1746,1741,1749,1742,
                1749,1740,1750,1722,1751,1723,1752,1748,1747,1743,1749,1754,1722,1752,1751,1743,1754,1744,
                1747,1753,1752,1746,1754,1753,1754,1746,1744,1767,1766,1765,1777,1763,1762,1777,1762,1761,
                1778,1769,1768,1779,1765,1780,1781,1763,1777,1782,1778,1768,1763,1781,1764,1783,1782,1768,
                1784,1764,1781,1767,1783,1768,1780,1764,1784,1783,1767,1785,1764,1780,1765,1785,1767,1779,
                1765,1779,1767,1810,1792,1791,1811,1789,1787,1789,1788,1787,1812,1809,1813,1809,1814,1813,
                1815,1810,1791,1789,1811,1790,1809,1812,1786,1790,1815,1791,1816,1786,1812,1815,1790,1817,
                1818,1786,1816,1817,1790,1811,1786,1818,1787,1818,1811,1787,1834,1836,1835,1845,1833,1846,
                1833,1832,1846,1847,1839,1838,1836,1848,1837,1833,1845,1834,1849,1847,1838,1850,1834,1845,
                1837,1849,1838,1851,1834,1850,1849,1837,1852,1836,1834,1851,1852,1837,1848,1836,1851,1853,
                1836,1853,1848,1866,1883,1868,1868,1867,1866,1884,1865,1864,1885,1863,1862,1886,1872,1871,
                1887,1870,1869,1883,1866,1865,1884,1863,1885,1870,1886,1871,1887,1868,1883,1863,1884,1864,
                1886,1870,1887,1865,1884,1883,1868,1887,1869,1913,1895,1894,1914,1893,1892,1889,1891,1890,
                1915,1912,1916,1916,1912,1911,1893,1913,1894,1917,1892,1891,1912,1915,1888,1913,1893,1914,
                1888,1915,1889,1892,1917,1914,1918,1889,1915,1891,1918,1917,1891,1889,1918,1942,1939,1938,
                1943,1925,1924,1944,1923,1922,1919,1921,1920,1945,1919,1941,1942,1940,1939,1923,1943,1924,
                1944,1922,1921,1940,1942,1941,1923,1944,1943,1945,1941,1942,1921,1945,1944,1921,1919,1945,
                1962,1961,1960,1964,1958,1957,1954,1957,1956,1956,1955,1954,1965,1952,1966,1966,1951,1950,
                1947,1949,1948,1967,1946,1968,1946,1963,1968,1969,1970,1971,1972,1973,1974,1975,1976,1977,
                1978,1968,1963,1979,1962,1960,1958,1980,1959,1981,1954,1953,1982,1950,1949,1946,1967,1947,
                1983,1969,1971,1984,1972,1974,1979,1975,1977,1985,1978,1963,1986,1947,1967,1987,1983,1971,
                1981,1984,1974,1988,1979,1977,1962,1985,1963,1987,1947,1986,1983,1987,1986,1953,1984,1981,
                1962,1979,1988,1985,1962,1988,1949,1987,1989,1957,1981,1990,1959,1979,1960,1987,1949,1947,
                1979,1959,1991,1949,1989,1982,1991,1959,1992,1950,1982,1993,1992,1959,1980,1950,1993,1966,
                1958,1964,1980,1951,1966,1952,1957,1990,1964,1952,1965,1953,1957,1954,1981,1984,1953,1965,
                2001,2024,2002,2004,2003,2002,2024,1999,2025,2025,1999,1998,1998,2026,2027,2028,2029,2008,
                2004,2024,2005,2002,2024,2004,1999,2024,2000,1998,2027,2025,2030,2028,2008,2005,2024,2006,
                2000,2024,2001,2007,2030,2008,2006,2024,2007,2030,2007,2024,2060,2057,2056,2060,2054,2061,
                2062,2053,2063,2064,2035,2034,2060,2032,2031,2058,2031,2059,2054,2060,2055,2061,2053,2062,
                2065,2064,2034,2032,2060,2065,2053,2061,2054,2033,2065,2034,2055,2060,2056,2032,2065,2033,
                2057,2060,2058,2031,2058,2060,2089,2088,2087,2087,2086,2085,2082,2084,2083,2082,2081,2080,
                2080,2079,2078,2075,2077,2076,2073,2075,2074,2075,2072,2070,2072,2071,2070,2070,2069,2068,
                2068,2067,2066,2066,2089,2087,2084,2087,2085,2075,2080,2078,2077,2075,2078,2075,2082,2080,
                2087,2068,2066,2068,2087,2084,2072,2075,2073,2084,2082,2068,2082,2075,2070,2068,2082,2070,
                2090,2274,2273,2269,2268,2267,2263,2262,2261,2245,2260,2259,2247,2258,2257,2255,2254,2253,
                2249,2252,2251,2251,2250,2249,2242,2241,2240,2240,2239,2238,2231,2230,2229,2229,2228,2227,
                2223,2225,2224,2226,2221,2220,2275,2219,2218,2213,2215,2214,2211,2210,2209,2199,2207,2206,
                2202,2206,2205,2205,2204,2203,2201,2200,2199,2199,2198,2197,2197,2196,2195,2170,2169,2168,
                2168,2167,2166,2170,2140,2171,2149,2158,2150,2152,2154,2153,2155,2152,2151,2162,2147,2146,
                2160,2147,2161,2162,2146,2145,2166,2143,2140,2143,2142,2141,2178,2139,2138,2184,2136,2135,
                2135,2134,2133,2127,2126,2125,2119,2118,2117,2113,2115,2114,2112,2111,2110,2109,2108,2107,
                2109,2106,2276,2102,2101,2100,2100,2099,2098,2100,2097,2096,2100,2095,2094,2277,2093,2092,
                2271,2090,2272,2090,2273,2272,2266,2269,2267,2264,2263,2261,2247,2259,2258,2248,2253,2249,
                2252,2249,2253,2265,2240,2266,2240,2238,2237,2231,2229,2227,2225,2223,2226,2221,2226,2222,
                2215,2213,2216,2280,2209,2208,2208,2207,2278,2205,2203,2202,2206,2201,2199,2197,2195,2194,
                2166,2170,2168,2152,2155,2154,2147,2160,2148,2163,2145,2144,2143,2141,2140,2183,2136,2184,
                2135,2133,2132,2127,2125,2124,2120,2119,2117,2279,2113,2112,2106,2109,2107,2105,2276,2106,
                2276,2102,2100,2097,2100,2098,2100,2094,2093,2240,2090,2271,2269,2266,2270,2265,2264,2261,
                2255,2248,2256,2253,2248,2255,2232,2231,2227,2222,2226,2223,2216,2213,2212,2280,2208,2278,
                2201,2206,2202,2278,2199,2197,2197,2194,2193,2140,2170,2166,2156,2155,2151,2164,2144,2143,
                2186,2132,2131,2128,2127,2124,2121,2120,2117,2113,2279,2115,2110,2109,2276,2104,2276,2105,
                2102,2276,2103,2095,2100,2096,2277,2090,2240,2260,2243,2261,2256,2248,2257,2275,2227,2226,
                2275,2226,2220,2211,2216,2212,2209,2280,2211,2207,2199,2278,2197,2193,2192,2143,2166,2165,
                2150,2156,2151,2147,2162,2161,2123,2128,2124,2279,2117,2116,2279,2110,2276,2103,2276,2104,
                2093,2277,2100,2240,2271,2270,2242,2261,2243,2247,2257,2248,2227,2275,2232,2280,2216,2211,
                2279,2278,2197,2197,2192,2191,2143,2165,2164,2156,2150,2157,2128,2123,2129,2110,2279,2112,
                2117,2279,2121,2276,2100,2277,2240,2270,2266,2259,2247,2246,2216,2280,2217,2279,2197,2191,
                2144,2164,2163,2157,2150,2158,2186,2123,2122,2115,2279,2116,2091,2277,2092,2259,2246,2245,
                2276,2280,2279,2279,2191,2190,2171,2140,2172,2158,2149,2159,2121,2187,2122,2218,2276,2275,
                2260,2245,2244,2280,2276,2217,2279,2190,2189,2145,2163,2162,2159,2149,2160,2243,2260,2244,
                2188,2121,2279,2279,2189,2188,2172,2140,2173,2148,2160,2149,2240,2261,2242,2121,2188,2187,
                2173,2140,2174,2261,2240,2265,2123,2186,2129,2139,2174,2140,2277,2240,2237,2132,2186,2185,
                2174,2139,2175,2090,2277,2091,2135,2185,2184,2175,2139,2176,2277,2237,2236,2136,2182,2137,
                2176,2139,2177,2277,2236,2235,2177,2139,2178,2277,2235,2234,2179,2178,2138,2233,2277,2234,
                2180,2179,2138,2277,2233,2275,2137,2180,2138,2232,2275,2233,2180,2137,2181,2219,2275,2220,
                2181,2137,2182,2217,2276,2218,2182,2136,2183,2186,2122,2187,2185,2135,2132,2129,2186,2130,
                2186,2131,2130,2319,2318,2317,2312,2315,2314,2312,2314,2313,2310,2322,2323,2324,2325,2326,
                2326,2327,2328,2328,2329,2330,2311,2331,2332,2332,2333,2334,2334,2335,2336,2320,2337,2338,
                2338,2339,2340,2340,2341,2342,2342,2343,2344,2345,2346,2347,2347,2348,2349,2349,2350,2351,
                2283,2352,2353,2353,2354,2355,2355,2356,2357,2292,2358,2359,2359,2360,2361,2361,2362,2363,
                2363,2364,2365,2366,2367,2368,2368,2369,2370,2370,2371,2372,2296,2373,2374,2374,2375,2376,
                2376,2377,2378,2307,2379,2380,2380,2381,2382,2382,2383,2384,2384,2385,2386,2322,2310,2309,
                2384,2308,2307,2306,2305,2304,2306,2303,2302,2297,2301,2300,2297,2299,2298,2387,2294,2293,
                2291,2290,2289,2284,2288,2287,2284,2286,2285,2321,2282,2281,2316,2319,2317,2315,2319,2316,
                2310,2323,2388,2311,2328,2330,2312,2332,2334,2337,2320,2336,2320,2340,2342,2352,2283,2351,
                2284,2353,2355,2358,2292,2357,2293,2361,2363,2296,2370,2372,2297,2374,2376,2379,2307,2378,
                2307,2382,2384,2308,2322,2309,2303,2306,2304,2299,2297,2300,2288,2291,2289,2286,2284,2287,
                2315,2312,2319,2324,2310,2388,2331,2311,2330,2320,2342,2321,2351,2283,2349,2292,2359,2361,
                2373,2296,2372,2307,2380,2382,2322,2308,2389,2301,2306,2302,2376,2301,2297,2355,2288,2284,
                2353,2284,2283,2334,2319,2312,2326,2310,2324,2308,2384,2386,2389,2308,2390,2374,2297,2296,
                2288,2355,2291,2332,2312,2311,2310,2326,2311,2308,2386,2390,2301,2376,2306,2328,2311,2326,
                2306,2378,2307,2336,2319,2334,2378,2306,2376,2319,2336,2320,2370,2296,2368,2340,2320,2338,
                2295,2368,2296,2321,2342,2344,2368,2295,2366,2391,2321,2344,2366,2295,2392,2393,2321,2391,
                2394,2392,2295,2395,2321,2393,2387,2394,2295,2282,2321,2395,2294,2387,2295,2282,2395,2396,
                2397,2387,2293,2282,2396,2398,2399,2397,2293,2345,2282,2398,2365,2399,2293,2347,2282,2345,
                2363,2365,2293,2282,2347,2283,2361,2293,2292,2349,2283,2347,2291,2357,2292,2357,2291,2355,
                2478,2407,2406,2479,2404,2402,2404,2403,2402,2480,2401,2400,2400,2477,2480,2405,2478,2406,
                2404,2479,2405,2479,2401,2480,2478,2405,2479,2401,2479,2402,2481,2482,2460,2483,2457,2456,
                2456,2455,2454,2484,2453,2452,2451,2485,2484,2486,2487,2459,2486,2458,2457,2488,2454,2453,
                2452,2451,2484,2458,2486,2459,2488,2453,2484,2457,2483,2486,2483,2454,2488,2454,2483,2456,
                2489,2490,2450,2491,2492,2434,2493,2431,2430,2430,2429,2428,2494,2427,2426,2425,2495,2494,
                2496,2497,2433,2496,2432,2431,2493,2428,2427,2426,2425,2494,2432,2496,2433,2493,2427,2494,
                2431,2493,2496,2428,2493,2430,2498,2499,2424,2567,2568,2548,2569,2545,2544,2544,2543,2542,
                2570,2541,2540,2570,2539,2538,2538,2571,2570,2569,2572,2547,2569,2546,2545,2573,2542,2541,
                2539,2570,2540,2546,2569,2547,2573,2541,2570,2573,2569,2544,2542,2573,2544,2574,2575,2537,
                2576,2577,2519,2642,2639,2638,2643,2644,2621,2645,2646,2619,2647,2648,2605,2649,2602,2601,
                2598,2600,2599,2650,2597,2651,2651,2595,2594,2594,2652,2651,2649,2653,2604,2649,2603,2602,
                2650,2600,2598,2595,2651,2596,2603,2649,2604,2596,2651,2597,2650,2649,2601,2597,2650,2598,
                2600,2650,2601,2654,2655,2593,2711,2716,2712,2716,2711,2710,2717,2718,2658,2717,2657,2656,
                2719,2715,2714,2712,2716,2713,2657,2717,2658,2719,2713,2716,2719,2717,2656,2713,2719,2714,
                2715,2719,2656,2693,2720,2694,2721,2722,2692,2690,2723,2691,2780,2762,2761,2761,2760,2759,
                2781,2758,2757,2781,2756,2755,2782,2765,2764,2782,2763,2762,2780,2759,2758,2756,2781,2757,
                2763,2782,2764,2780,2758,2781,2762,2780,2782,2759,2780,2761,2783,2745,2744,2741,2784,2742,
                2785,2786,2740,2787,2788,2739,2737,2789,2738,2840,2839,2838,2841,2842,2837,2843,2844,2836,
                2823,2845,2824,2846,2847,2820,2848,2808,2807,2804,2849,2805,2849,2804,2803,2850,2811,2810,
                2850,2809,2808,2805,2849,2806,2809,2850,2810,2848,2806,2849,2808,2848,2850,2806,2848,2807,
                2898,2895,2894,2894,2893,2898,2899,2854,2853,2899,2851,2900,2900,2897,2896,2895,2898,2896,
                2852,2899,2853,2897,2900,2851,2896,2898,2900,2851,2899,2852,2901,2883,2882,2902,2879,2878,
                2876,2903,2877,2947,2937,2936,2930,2932,2931,2948,2930,2929,2949,2928,2927,2927,2926,2949,
                2950,2935,2934,2948,2933,2932,2928,2949,2929,2929,2949,2948,2933,2950,2934,2932,2930,2948,
                2950,2933,2948,2951,2952,2919,2916,2953,2917,2993,2968,2967,2994,2966,2965,2995,2964,2963,
                2963,2962,2995,2993,2971,2970,2993,2969,2968,2964,2995,2965,2965,2995,2994,2969,2993,2970,
                2966,2994,2967,2993,2967,2994,3030,3026,3031,3031,3025,3024,3032,2998,2997,3030,2996,3029,
                3030,3028,3027,3025,3031,3026,2996,3032,2997,3026,3030,3027,3032,2996,3030,3028,3030,3029,
                3022,3033,3023,3018,3034,3019,3035,3018,3017,3036,3008,3007,3004,3037,3005,3063,3068,3064,
                3069,3056,3055,3052,3070,3053,3070,3052,3051,3051,3050,3070,3071,3059,3058,3071,3057,3056,
                3053,3070,3054,3057,3071,3058,3069,3054,3070,3056,3069,3071,3054,3069,3055,3045,3072,3046,
                3073,3045,3044,3099,3083,3082,3100,3081,3080,3101,3079,3078,3078,3077,3101,3099,3086,3085,
                3099,3084,3083,3079,3101,3080,3080,3101,3100,3084,3099,3085,3102,3081,3100,3102,3099,3082,
                3081,3102,3082,3124,3120,3125,3125,3119,3118,3117,3116,3125,3126,3105,3104,3126,3103,3123,
                3120,3124,3121,3125,3118,3117,3103,3126,3104,3119,3125,3120,3122,3126,3123,3126,3121,3124,
                3121,3126,3122,3114,3116,3115,3127,3128,3112,3129,3110,3109,3107,3130,3108,3105,3107,3106,
                3144,3142,3141,3145,3138,3137,3137,3136,3145,3146,3147,3140,3148,3138,3145,3146,3140,3139,
                3146,3138,3148,3138,3146,3139,3161,3151,3150,3150,3149,3161,3162,3154,3153,3163,3151,3161,
                3152,3162,3153,3151,3163,3152,3162,3152,3163,3173,3172,3175,3176,3177,3164,3178,3174,3173,
                3173,3175,3178,3174,3176,3164,3176,3174,3178,3179,3180,3166,3181,3182,3165,3195,3187,3186,
                3196,3190,3189,3187,3195,3188,3195,3196,3189,3189,3188,3195,3208,3200,3199,3209,3198,3197,
                3197,3210,3209,3198,3208,3199,3208,3198,3209,3206,3211,3207,3212,3203,3202,3224,3219,3218,
                3225,3222,3221,3219,3224,3220,3224,3225,3221,3221,3220,3224,3216,3226,3217,3227,3216,3215,
                3238,3228,3239,3236,3240,3237,3232,3231,3241,3241,3234,3233,3233,3232,3241,3229,3231,3230,
                3250,3244,3243,3251,3242,3252,3253,3250,3243,3253,3242,3251,3242,3253,3243,3254,3255,3249,
                3256,3257,3247,3271,3261,3260,3271,3258,3272,3272,3270,3269,3259,3271,3260,3270,3272,3258,
                3258,3271,3259,3284,3281,3280,3277,3279,3278,3285,3277,3276,3286,3275,3274,3287,3273,3283,
                3288,3289,3290,3291,3292,3293,3294,3295,3296,3297,3287,3283,3294,3281,3298,3293,3279,3277,
                3299,3273,3287,3286,3288,3290,3277,3291,3293,3282,3296,3297,3282,3297,3283,3273,3299,3274,
                3288,3286,3299,3279,3293,3300,3296,3282,3294,3274,3299,3286,3281,3294,3282,3301,3275,3286,
                3281,3284,3298,3275,3301,3276,3279,3284,3280,3276,3301,3285,3284,3279,3300,3291,3277,3285,
                3320,3321,3319,3317,3322,3318,3323,3324,3312,3309,3308,3307,3325,3306,3305,3305,3326,3325,
                3325,3327,3311,3325,3309,3307,3325,3307,3306,3310,3325,3311,3309,3325,3310,3345,3342,3341,
                3341,3346,3345,3345,3331,3330,3345,3329,3328,3328,3344,3343,3342,3345,3343,3329,3345,3330,
                3328,3343,3345,3339,3347,3340,3337,3336,3348,3331,3349,3332,3351,3357,3353,3359,3358,3357,
                3354,3356,3355,3357,3354,3353,3353,3352,3351,3360,3350,3361,3357,3351,3359,3356,3354,3357,
                3360,3351,3350,3351,3360,3359,3362,3492,3491,3490,3489,3488,3487,3486,3485,3472,3484,3483,
                3473,3482,3481,3474,3479,3475,3475,3478,3477,3477,3476,3475,3471,3470,3469,3469,3468,3467,
                3464,3463,3462,3457,3459,3458,3460,3456,3455,3493,3454,3453,3448,3450,3449,3446,3445,3444,
                3436,3442,3441,3438,3440,3439,3438,3437,3436,3436,3435,3434,3434,3433,3432,3416,3418,3417,
                3410,3409,3408,3411,3407,3406,3413,3403,3414,3414,3403,3402,3415,3401,3400,3400,3399,3398,
                3425,3396,3395,3426,3393,3427,3393,3392,3391,3389,3388,3387,3384,3383,3382,3378,3380,3379,
                3377,3376,3375,3372,3374,3373,3374,3372,3494,3370,3369,3368,3368,3367,3366,3368,3365,3364,
                3491,3469,3362,3469,3491,3490,3469,3488,3487,3471,3484,3472,3479,3474,3480,3478,3475,3479,
                3495,3467,3466,3464,3462,3461,3459,3457,3460,3450,3448,3451,3498,3444,3443,3443,3442,3496,
                3440,3438,3441,3497,3434,3431,3434,3432,3431,3418,3416,3419,3407,3410,3408,3412,3406,3405,
                3414,3402,3401,3400,3398,3397,3428,3385,3429,3389,3387,3386,3497,3384,3382,3497,3378,3377,
                3375,3374,3494,3371,3494,3372,3494,3370,3368,3365,3368,3366,3495,3362,3469,3484,3471,3485,
                3480,3474,3481,3493,3464,3461,3456,3460,3457,3451,3448,3447,3498,3443,3496,3436,3441,3438,
                3434,3496,3436,3397,3416,3400,3410,3407,3411,3403,3413,3404,3422,3396,3423,3385,3389,3386,
                3497,3382,3381,3378,3497,3380,3497,3375,3494,3370,3494,3371,3495,3368,3364,3469,3485,3471,
                3473,3481,3474,3493,3461,3460,3446,3451,3447,3444,3498,3446,3442,3436,3496,3400,3416,3415,
                3411,3406,3412,3389,3385,3390,3380,3497,3381,3453,3494,3493,3494,3368,3495,3482,3473,3483,
                3493,3460,3455,3498,3451,3446,3434,3497,3496,3416,3397,3419,3404,3412,3405,3384,3497,3385,
                3363,3495,3364,3483,3473,3472,3451,3498,3452,3497,3431,3430,3401,3415,3414,3412,3404,3413,
                3485,3469,3487,3494,3498,3497,3497,3430,3429,3419,3397,3420,3488,3469,3490,3498,3494,3452,
                3385,3428,3390,3420,3397,3421,3467,3495,3469,3452,3494,3453,3391,3428,3427,3421,3397,3422,
                3362,3495,3363,3394,3426,3395,3396,3422,3397,3495,3466,3465,3396,3424,3423,3495,3465,3493,
                3396,3425,3424,3464,3493,3465,3426,3425,3395,3454,3493,3455,3393,3426,3394,3375,3497,3377,
                3391,3427,3393,3429,3385,3497,3428,3391,3390,
            };
            static readonly float[] Plan={
                -9.176f,-94.728f,5.282f,-72.6f,12.738f,-20.538f,13.582f,-20.916f,15.042f,-30.656f,19.358f,-29.612f,
                23.362f,-27.698f,26.894f,-25.008f,29.802f,-21.65f,31.956f,-17.768f,33.284f,-13.522f,33.706f,-9.106f,
                33.212f,-4.692f,23.886f,-6.716f,23.504f,-5.948f,67.24f,14.222f,84.406f,34.56f,58.186f,37.806f,
                11.108f,22.484f,10.936f,23.406f,18.17f,29.544f,14.488f,32.97f,10.152f,35.504f,5.362f,37.04f,
                0.352f,37.484f,-4.638f,36.828f,-9.358f,35.104f,-13.594f,32.392f,-6.66f,24.752f,-7.022f,23.918f,
                -47.37f,49.848f,-73.71f,53.63f,-62.552f,29.678f,-25.284f,-1.824f,-26.14f,-2.58f,-34.622f,1.234f,
                -35.99f,-3.124f,-36.372f,-7.684f,-35.758f,-12.21f,-34.128f,-16.48f,-32.046f,-20.472f,-29.138f,-23.918f,
                -25.546f,-26.642f,-21.452f,-28.51f,-19.116f,-19.148f,-18.08f,-18.58f,-19.872f,-70.342f,-51.364f,36.56f,
                -50.8f,30.812f,-44.04f,20.27f,-42.69f,20.06f,-41.976f,18.07f,-38.374f,14.122f,-35.828f,13.488f,
                -34.832f,10.974f,-31.592f,7.506f,-29.268f,6.66f,-28.072f,4.282f,-22.738f,0.356f,-21.742f,-1.534f,
                -18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.444f,-10.586f,-14.85f,-17.002f,
                -15.364f,-18.148f,-15.544f,-23.584f,-14.6f,-26.076f,-15.544f,-28.354f,-15.182f,-33.092f,-14.016f,-35.526f,
                -15.254f,-37.84f,-14.78f,-43.154f,-13.794f,-45.022f,-14.538f,-46.158f,3.17f,-47.858f,2.696f,-46.58f,
                4.074f,-44.99f,5.756f,-39.92f,5.07f,-37.384f,6.772f,-35.294f,8.21f,-30.756f,7.818f,-28.322f,
                9.316f,-26.108f,10.132f,-19.548f,11.3f,-17.746f,12.174f,-13.432f,11.994f,-11.642f,14.8f,-10.542f,
                15.202f,-7.494f,16.672f,-7.106f,21.944f,-3.392f,23.192f,-3.27f,28.002f,-0.722f,29.672f,1.346f,
                32.136f,1.68f,36.06f,4.348f,37.57f,6.572f,40.196f,6.66f,44.572f,9.718f,45.7f,11.508f,
                47.048f,11.43f,39.692f,27.61f,38.818f,26.564f,36.754f,26.976f,31.512f,25.898f,29.652f,24.04f,
                26.994f,24.474f,22.356f,23.462f,20.424f,21.894f,17.778f,22.094f,11.682f,19.514f,9.538f,19.638f,
                5.362f,18.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,-8.31f,20.904f,
                -9.056f,21.916f,-13.704f,24.73f,-16.34f,25.13f,-17.88f,27.064f,-22.186f,29.066f,-24.882f,29.234f,
                -26.29f,31.446f,-31.17f,33.636f,-33.284f,33.68f,-33.908f,34.894f,-27.438f,32.436f,57.44f,25.574f,
                -49.342f,26.342f,-45.92f,21.36f,-39.672f,14.912f,-26.814f,2.614f,-23.926f,0.746f,-20.304f,-3.158f,
                -15.796f,-12.832f,-15.776f,-19.638f,-15.566f,-39.318f,-15.012f,-48.27f,3.13f,-50.038f,5.724f,-41.432f,
                10.162f,-24.208f,10.384f,-20.772f,12.014f,-15.7f,18.794f,-6.294f,24.7f,-2.892f,41.644f,7.128f,
                49.13f,12.076f,41.584f,28.678f,32.84f,26.62f,15.696f,21.872f,12.628f,20.338f,7.406f,19.236f,
                -4.216f,19.704f,-10.162f,23.006f,-35.528f,36.338f,-47.63f,23.15f,-40.96f,16.278f,-33.364f,9.04f,
                -15.576f,-14.99f,-15.616f,-30.7f,-15.414f,-41.198f,5.152f,-43.222f,7.748f,-33.058f,20.556f,-5.026f,
                34.198f,2.78f,43.184f,8.196f,34.692f,27.02f,24.58f,24.196f,-6.198f,20.548f,-19.892f,28.276f,
                -29.148f,33.226f,-46.042f,38.018f,-25.314f,1.456f,10.444f,-22.328f,13.936f,21.172f,-41.322f,38.028f,
                -15.948f,-21.516f,26.412f,-2.09f,-11.722f,24.074f,-37.76f,37.406f,-14.85f,-50.76f,-13.654f,-54.186f,
                44.008f,29.234f,-11.34f,-58.266f,47.63f,29.066f,-7.466f,-62.214f,52.208f,28.032f,-2.726f,-58.912f,
                0.452f,-55.464f,55.952f,20.238f,2.404f,-52.406f,53.558f,16.202f,51.192f,13.454f,-15.012f,-48.27f,
                -14.85f,-50.76f,-13.654f,-54.186f,-11.34f,-58.266f,-7.466f,-62.214f,-2.726f,-58.912f,0.452f,-55.464f,
                2.404f,-52.406f,3.13f,-50.038f,3.17f,-47.858f,2.696f,-46.58f,4.074f,-44.99f,5.152f,-43.222f,
                5.724f,-41.432f,5.756f,-39.92f,5.07f,-37.384f,6.772f,-35.294f,7.748f,-33.058f,8.21f,-30.756f,
                7.818f,-28.322f,9.316f,-26.108f,10.162f,-24.208f,10.444f,-22.328f,10.384f,-20.772f,10.132f,-19.548f,
                11.3f,-17.746f,12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,
                16.672f,-7.106f,18.794f,-6.294f,20.556f,-5.026f,21.944f,-3.392f,23.192f,-3.27f,24.7f,-2.892f,
                26.412f,-2.09f,28.002f,-0.722f,29.672f,1.346f,32.136f,1.68f,34.198f,2.78f,36.06f,4.348f,
                37.57f,6.572f,40.196f,6.66f,41.644f,7.128f,43.184f,8.196f,44.572f,9.718f,45.7f,11.508f,
                47.048f,11.43f,49.13f,12.076f,51.192f,13.454f,53.558f,16.202f,55.952f,20.238f,57.44f,25.574f,
                52.208f,28.032f,47.63f,29.066f,44.008f,29.234f,41.584f,28.678f,39.692f,27.61f,38.818f,26.564f,
                36.754f,26.976f,34.692f,27.02f,32.84f,26.62f,31.512f,25.898f,29.652f,24.04f,26.994f,24.474f,
                24.58f,24.196f,22.356f,23.462f,20.424f,21.894f,17.778f,22.094f,15.696f,21.872f,13.936f,21.172f,
                12.628f,20.338f,11.682f,19.514f,9.538f,19.638f,7.406f,19.236f,5.362f,18.236f,3.894f,17.19f,
                1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,-4.216f,19.704f,-6.198f,20.548f,-8.31f,20.904f,
                -9.056f,21.916f,-10.162f,23.006f,-11.722f,24.074f,-13.704f,24.73f,-16.34f,25.13f,-17.88f,27.064f,
                -19.892f,28.276f,-22.186f,29.066f,-24.882f,29.234f,-26.29f,31.446f,-27.438f,32.436f,-29.148f,33.226f,
                -31.17f,33.636f,-33.284f,33.68f,-33.908f,34.894f,-35.528f,36.338f,-37.76f,37.406f,-41.322f,38.028f,
                -46.042f,38.018f,-51.364f,36.56f,-50.8f,30.812f,-49.342f,26.342f,-47.63f,23.15f,-45.92f,21.36f,
                -44.04f,20.27f,-42.69f,20.06f,-41.976f,18.07f,-40.96f,16.278f,-39.672f,14.912f,-38.374f,14.122f,
                -35.828f,13.488f,-34.832f,10.974f,-33.364f,9.04f,-31.592f,7.506f,-29.268f,6.66f,-28.072f,4.282f,
                -26.814f,2.614f,-25.314f,1.456f,-23.926f,0.746f,-22.738f,0.356f,-21.742f,-1.534f,-20.304f,-3.158f,
                -18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.444f,-10.586f,-15.796f,-12.832f,
                -15.576f,-14.99f,-14.85f,-17.002f,-15.364f,-18.148f,-15.776f,-19.638f,-15.948f,-21.516f,-15.544f,-23.584f,
                -14.6f,-26.076f,-15.544f,-28.354f,-15.616f,-30.7f,-15.182f,-33.092f,-14.016f,-35.526f,-15.254f,-37.84f,
                -15.566f,-39.318f,-15.414f,-41.198f,-14.78f,-43.154f,-13.794f,-45.022f,-14.538f,-46.158f,1.348f,-47.914f,
                -0.594f,-49.404f,-4.548f,-51.438f,-11.068f,-48.436f,-12.688f,-46.602f,-2.394f,-50.482f,-7.546f,-51.16f,
                -9.488f,-49.826f,-6.138f,-51.894f,-43.596f,26.398f,-41.684f,31.234f,-35.194f,33.492f,-43.194f,21.884f,
                -43.546f,24.296f,-43.022f,30.356f,-37.59f,32.97f,-39.562f,32.268f,-43.396f,28.744f,44.734f,24.108f,
                47.902f,19.982f,46.514f,13.254f,40.638f,26.076f,42.912f,25.13f,47.832f,21.572f,47.288f,15.578f,
                47.702f,17.636f,46.634f,22.718f,2.696f,-46.58f,4.074f,-44.99f,5.152f,-43.222f,5.724f,-41.432f,
                5.756f,-39.92f,5.07f,-37.384f,6.772f,-35.294f,7.748f,-33.058f,8.21f,-30.756f,7.818f,-28.322f,
                9.316f,-26.108f,10.162f,-24.208f,10.444f,-22.328f,10.384f,-20.772f,10.132f,-19.548f,11.3f,-17.746f,
                12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,16.672f,-7.106f,
                18.794f,-6.294f,20.556f,-5.026f,21.944f,-3.392f,23.192f,-3.27f,24.7f,-2.892f,26.412f,-2.09f,
                28.002f,-0.722f,29.672f,1.346f,32.136f,1.68f,34.198f,2.78f,36.06f,4.348f,37.57f,6.572f,
                40.196f,6.66f,41.644f,7.128f,43.184f,8.196f,44.572f,9.718f,45.7f,11.508f,46.514f,13.254f,
                47.288f,15.578f,47.702f,17.636f,47.902f,19.982f,47.832f,21.572f,46.634f,22.718f,44.734f,24.108f,
                42.912f,25.13f,40.638f,26.076f,38.818f,26.564f,36.754f,26.976f,34.692f,27.02f,32.84f,26.62f,
                31.512f,25.898f,29.652f,24.04f,26.994f,24.474f,24.58f,24.196f,22.356f,23.462f,20.424f,21.894f,
                17.778f,22.094f,15.696f,21.872f,13.936f,21.172f,12.628f,20.338f,11.682f,19.514f,9.538f,19.638f,
                7.406f,19.236f,5.362f,18.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,
                -4.216f,19.704f,-6.198f,20.548f,-8.31f,20.904f,-9.056f,21.916f,-10.162f,23.006f,-11.722f,24.074f,
                -13.704f,24.73f,-16.34f,25.13f,-17.88f,27.064f,-19.892f,28.276f,-22.186f,29.066f,-24.882f,29.234f,
                -26.29f,31.446f,-27.438f,32.436f,-29.148f,33.226f,-31.17f,33.636f,-33.284f,33.68f,-35.194f,33.492f,
                -37.59f,32.97f,-39.562f,32.268f,-41.684f,31.234f,-43.022f,30.356f,-43.396f,28.744f,-43.596f,26.398f,
                -43.546f,24.296f,-43.194f,21.884f,-42.69f,20.06f,-41.976f,18.07f,-40.96f,16.278f,-39.672f,14.912f,
                -38.374f,14.122f,-35.828f,13.488f,-34.832f,10.974f,-33.364f,9.04f,-31.592f,7.506f,-29.268f,6.66f,
                -28.072f,4.282f,-26.814f,2.614f,-25.314f,1.456f,-23.926f,0.746f,-22.738f,0.356f,-21.742f,-1.534f,
                -20.304f,-3.158f,-18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.444f,-10.586f,
                -15.796f,-12.832f,-15.576f,-14.99f,-14.85f,-17.002f,-15.364f,-18.148f,-15.776f,-19.638f,-15.948f,-21.516f,
                -15.544f,-23.584f,-14.6f,-26.076f,-15.544f,-28.354f,-15.616f,-30.7f,-15.182f,-33.092f,-14.016f,-35.526f,
                -15.254f,-37.84f,-15.566f,-39.318f,-15.414f,-41.198f,-14.78f,-43.154f,-13.794f,-45.022f,-12.688f,-46.602f,
                -11.068f,-48.436f,-9.488f,-49.826f,-7.546f,-51.16f,-6.138f,-51.894f,-4.548f,-51.438f,-2.394f,-50.482f,
                -0.594f,-49.404f,1.348f,-47.914f,-36.412f,18.558f,-36.432f,20.794f,-36.182f,22.996f,-35.668f,24.908f,
                -33.978f,26.076f,-29.932f,27.898f,-27.418f,28.688f,-36.242f,15.924f,-32.016f,27.11f,2.696f,-46.58f,
                4.074f,-44.99f,5.152f,-43.222f,5.724f,-41.432f,5.756f,-39.92f,5.07f,-37.384f,6.772f,-35.294f,
                7.748f,-33.058f,8.21f,-30.756f,7.818f,-28.322f,9.316f,-26.108f,10.162f,-24.208f,10.444f,-22.328f,
                10.384f,-20.772f,10.132f,-19.548f,11.3f,-17.746f,12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,
                14.8f,-10.542f,15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,20.556f,-5.026f,21.944f,-3.392f,
                23.192f,-3.27f,24.7f,-2.892f,26.412f,-2.09f,28.002f,-0.722f,29.672f,1.346f,32.136f,1.68f,
                34.198f,2.78f,36.06f,4.348f,37.57f,6.572f,40.196f,6.66f,41.644f,7.128f,43.184f,8.196f,
                44.572f,9.718f,45.7f,11.508f,46.514f,13.254f,47.288f,15.578f,47.702f,17.636f,47.902f,19.982f,
                47.832f,21.572f,46.634f,22.718f,44.734f,24.108f,42.912f,25.13f,40.638f,26.076f,38.818f,26.564f,
                36.754f,26.976f,34.692f,27.02f,32.84f,26.62f,31.512f,25.898f,29.652f,24.04f,26.994f,24.474f,
                24.58f,24.196f,22.356f,23.462f,20.424f,21.894f,17.778f,22.094f,15.696f,21.872f,13.936f,21.172f,
                12.628f,20.338f,11.682f,19.514f,9.538f,19.638f,7.406f,19.236f,5.362f,18.236f,3.894f,17.19f,
                1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,-4.216f,19.704f,-6.198f,20.548f,-8.31f,20.904f,
                -9.056f,21.916f,-10.162f,23.006f,-11.722f,24.074f,-13.704f,24.73f,-16.34f,25.13f,-17.88f,27.064f,
                -19.892f,28.276f,-22.186f,29.066f,-24.882f,29.234f,-27.418f,28.688f,-29.932f,27.898f,-32.016f,27.11f,
                -33.978f,26.076f,-35.668f,24.908f,-36.182f,22.996f,-36.432f,20.794f,-36.412f,18.558f,-36.242f,15.924f,
                -35.828f,13.488f,-34.832f,10.974f,-33.364f,9.04f,-31.592f,7.506f,-29.268f,6.66f,-28.072f,4.282f,
                -26.814f,2.614f,-25.314f,1.456f,-23.926f,0.746f,-22.738f,0.356f,-21.742f,-1.534f,-20.304f,-3.158f,
                -18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.444f,-10.586f,-15.796f,-12.832f,
                -15.576f,-14.99f,-14.85f,-17.002f,-15.364f,-18.148f,-15.776f,-19.638f,-15.948f,-21.516f,-15.544f,-23.584f,
                -14.6f,-26.076f,-15.544f,-28.354f,-15.616f,-30.7f,-15.182f,-33.092f,-14.016f,-35.526f,-15.254f,-37.84f,
                -15.566f,-39.318f,-15.414f,-41.198f,-14.78f,-43.154f,-13.794f,-45.022f,-12.688f,-46.602f,-11.068f,-48.436f,
                -9.488f,-49.826f,-7.546f,-51.16f,-6.138f,-51.894f,-4.548f,-51.438f,-2.394f,-50.482f,-0.594f,-49.404f,
                1.348f,-47.914f,34.31f,21.938f,36.242f,20.816f,38.002f,19.47f,39.4f,18.046f,39.41f,13.8f,
                39.018f,11.586f,38.414f,9.018f,31.966f,23.15f,39.532f,16f,2.696f,-46.58f,4.074f,-44.99f,
                5.152f,-43.222f,5.724f,-41.432f,5.756f,-39.92f,5.07f,-37.384f,6.772f,-35.294f,7.748f,-33.058f,
                8.21f,-30.756f,7.818f,-28.322f,9.316f,-26.108f,10.162f,-24.208f,10.444f,-22.328f,10.384f,-20.772f,
                10.132f,-19.548f,11.3f,-17.746f,12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,14.8f,-10.542f,
                15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,20.556f,-5.026f,21.944f,-3.392f,23.192f,-3.27f,
                24.7f,-2.892f,26.412f,-2.09f,28.002f,-0.722f,29.672f,1.346f,32.136f,1.68f,34.198f,2.78f,
                36.06f,4.348f,37.57f,6.572f,38.414f,9.018f,39.018f,11.586f,39.41f,13.8f,39.532f,16f,
                39.4f,18.046f,38.002f,19.47f,36.242f,20.816f,34.31f,21.938f,31.966f,23.15f,29.652f,24.04f,
                26.994f,24.474f,24.58f,24.196f,22.356f,23.462f,20.424f,21.894f,17.778f,22.094f,15.696f,21.872f,
                13.936f,21.172f,12.628f,20.338f,11.682f,19.514f,9.538f,19.638f,7.406f,19.236f,5.362f,18.236f,
                3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,-4.216f,19.704f,-6.198f,20.548f,
                -8.31f,20.904f,-9.056f,21.916f,-10.162f,23.006f,-11.722f,24.074f,-13.704f,24.73f,-16.34f,25.13f,
                -17.88f,27.064f,-19.892f,28.276f,-22.186f,29.066f,-24.882f,29.234f,-27.418f,28.688f,-29.932f,27.898f,
                -32.016f,27.11f,-33.978f,26.076f,-35.668f,24.908f,-36.182f,22.996f,-36.432f,20.794f,-36.412f,18.558f,
                -36.242f,15.924f,-35.828f,13.488f,-34.832f,10.974f,-33.364f,9.04f,-31.592f,7.506f,-29.268f,6.66f,
                -28.072f,4.282f,-26.814f,2.614f,-25.314f,1.456f,-23.926f,0.746f,-22.738f,0.356f,-21.742f,-1.534f,
                -20.304f,-3.158f,-18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.444f,-10.586f,
                -15.796f,-12.832f,-15.576f,-14.99f,-14.85f,-17.002f,-15.364f,-18.148f,-15.776f,-19.638f,-15.948f,-21.516f,
                -15.544f,-23.584f,-14.6f,-26.076f,-15.544f,-28.354f,-15.616f,-30.7f,-15.182f,-33.092f,-14.016f,-35.526f,
                -15.254f,-37.84f,-15.566f,-39.318f,-15.414f,-41.198f,-14.78f,-43.154f,-13.794f,-45.022f,-12.688f,-46.602f,
                -11.068f,-48.436f,-9.488f,-49.826f,-7.546f,-51.16f,-6.138f,-51.894f,-4.548f,-51.438f,-2.394f,-50.482f,
                -0.594f,-49.404f,1.348f,-47.914f,-4.98f,-42.822f,-6.822f,-41.92f,-8.684f,-40.708f,-10.384f,-39.286f,
                -12.306f,-37.462f,3.15f,-38.94f,0.926f,-40.374f,-1.006f,-41.486f,-3.048f,-42.32f,3.15f,-38.94f,
                5.07f,-37.384f,6.772f,-35.294f,7.748f,-33.058f,8.21f,-30.756f,7.818f,-28.322f,9.316f,-26.108f,
                10.162f,-24.208f,10.444f,-22.328f,10.384f,-20.772f,10.132f,-19.548f,11.3f,-17.746f,12.014f,-15.7f,
                12.174f,-13.432f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,
                20.556f,-5.026f,21.944f,-3.392f,23.192f,-3.27f,24.7f,-2.892f,26.412f,-2.09f,28.002f,-0.722f,
                29.672f,1.346f,32.136f,1.68f,34.198f,2.78f,36.06f,4.348f,37.57f,6.572f,38.414f,9.018f,
                39.018f,11.586f,39.41f,13.8f,39.532f,16f,39.4f,18.046f,38.002f,19.47f,36.242f,20.816f,
                34.31f,21.938f,31.966f,23.15f,29.652f,24.04f,26.994f,24.474f,24.58f,24.196f,22.356f,23.462f,
                20.424f,21.894f,17.778f,22.094f,15.696f,21.872f,13.936f,21.172f,12.628f,20.338f,11.682f,19.514f,
                9.538f,19.638f,7.406f,19.236f,5.362f,18.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,
                -2.424f,18.28f,-4.216f,19.704f,-6.198f,20.548f,-8.31f,20.904f,-9.056f,21.916f,-10.162f,23.006f,
                -11.722f,24.074f,-13.704f,24.73f,-16.34f,25.13f,-17.88f,27.064f,-19.892f,28.276f,-22.186f,29.066f,
                -24.882f,29.234f,-27.418f,28.688f,-29.932f,27.898f,-32.016f,27.11f,-33.978f,26.076f,-35.668f,24.908f,
                -36.182f,22.996f,-36.432f,20.794f,-36.412f,18.558f,-36.242f,15.924f,-35.828f,13.488f,-34.832f,10.974f,
                -33.364f,9.04f,-31.592f,7.506f,-29.268f,6.66f,-28.072f,4.282f,-26.814f,2.614f,-25.314f,1.456f,
                -23.926f,0.746f,-22.738f,0.356f,-21.742f,-1.534f,-20.304f,-3.158f,-18.402f,-4.426f,-16.752f,-5.126f,
                -16.874f,-7.784f,-15.042f,-9.106f,-15.444f,-10.586f,-15.796f,-12.832f,-15.576f,-14.99f,-14.85f,-17.002f,
                -15.364f,-18.148f,-15.776f,-19.638f,-15.948f,-21.516f,-15.544f,-23.584f,-14.6f,-26.076f,-15.544f,-28.354f,
                -15.616f,-30.7f,-15.182f,-33.092f,-14.016f,-35.526f,-12.306f,-37.462f,-10.384f,-39.286f,-8.684f,-40.708f,
                -6.822f,-41.92f,-4.98f,-42.822f,-3.048f,-42.32f,-1.006f,-41.486f,0.926f,-40.374f,-29.862f,13.978f,
                -29.712f,16.168f,-28.936f,19.926f,-27.74f,20.816f,-21.602f,23.774f,-19.086f,24.586f,-29.672f,9.118f,
                -29.842f,11.742f,-29.33f,18.526f,-23.694f,22.984f,-25.676f,22.038f,3.15f,-38.94f,5.07f,-37.384f,
                6.772f,-35.294f,7.748f,-33.058f,8.21f,-30.756f,7.818f,-28.322f,9.316f,-26.108f,10.162f,-24.208f,
                10.444f,-22.328f,10.384f,-20.772f,10.132f,-19.548f,11.3f,-17.746f,12.014f,-15.7f,12.174f,-13.432f,
                11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,20.556f,-5.026f,
                21.944f,-3.392f,23.192f,-3.27f,24.7f,-2.892f,26.412f,-2.09f,28.002f,-0.722f,29.672f,1.346f,
                32.136f,1.68f,34.198f,2.78f,36.06f,4.348f,37.57f,6.572f,38.414f,9.018f,39.018f,11.586f,
                39.41f,13.8f,39.532f,16f,39.4f,18.046f,38.002f,19.47f,36.242f,20.816f,34.31f,21.938f,
                31.966f,23.15f,29.652f,24.04f,26.994f,24.474f,24.58f,24.196f,22.356f,23.462f,20.424f,21.894f,
                17.778f,22.094f,15.696f,21.872f,13.936f,21.172f,12.628f,20.338f,11.682f,19.514f,9.538f,19.638f,
                7.406f,19.236f,5.362f,18.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,
                -4.216f,19.704f,-6.198f,20.548f,-8.31f,20.904f,-9.056f,21.916f,-10.162f,23.006f,-11.722f,24.074f,
                -13.704f,24.73f,-16.34f,25.13f,-19.086f,24.586f,-21.602f,23.774f,-23.694f,22.984f,-25.676f,22.038f,
                -27.74f,20.816f,-28.936f,19.926f,-29.33f,18.526f,-29.712f,16.168f,-29.862f,13.978f,-29.842f,11.742f,
                -29.672f,9.118f,-29.268f,6.66f,-28.072f,4.282f,-26.814f,2.614f,-25.314f,1.456f,-23.926f,0.746f,
                -22.738f,0.356f,-21.742f,-1.534f,-20.304f,-3.158f,-18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,
                -15.042f,-9.106f,-15.444f,-10.586f,-15.796f,-12.832f,-15.576f,-14.99f,-14.85f,-17.002f,-15.364f,-18.148f,
                -15.776f,-19.638f,-15.948f,-21.516f,-15.544f,-23.584f,-14.6f,-26.076f,-15.544f,-28.354f,-15.616f,-30.7f,
                -15.182f,-33.092f,-14.016f,-35.526f,-12.306f,-37.462f,-10.384f,-39.286f,-8.684f,-40.708f,-6.822f,-41.92f,
                -4.98f,-42.822f,-3.048f,-42.32f,-1.006f,-41.486f,0.926f,-40.374f,27.026f,18.67f,28.826f,17.414f,
                31.664f,14.822f,31.814f,13.332f,31.21f,6.55f,30.606f,3.98f,22.748f,20.994f,25.104f,19.792f,
                30.668f,15.878f,31.604f,8.752f,31.814f,10.942f,3.15f,-38.94f,5.07f,-37.384f,6.772f,-35.294f,
                7.748f,-33.058f,8.21f,-30.756f,7.818f,-28.322f,9.316f,-26.108f,10.162f,-24.208f,10.444f,-22.328f,
                10.384f,-20.772f,10.132f,-19.548f,11.3f,-17.746f,12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,
                14.8f,-10.542f,15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,20.556f,-5.026f,21.944f,-3.392f,
                23.192f,-3.27f,24.7f,-2.892f,26.412f,-2.09f,28.002f,-0.722f,29.672f,1.346f,30.606f,3.98f,
                31.21f,6.55f,31.604f,8.752f,31.814f,10.942f,31.814f,13.332f,31.664f,14.822f,30.668f,15.878f,
                28.826f,17.414f,27.026f,18.67f,25.104f,19.792f,22.748f,20.994f,20.424f,21.894f,17.778f,22.094f,
                15.696f,21.872f,13.936f,21.172f,12.628f,20.338f,11.682f,19.514f,9.538f,19.638f,7.406f,19.236f,
                5.362f,18.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,-4.216f,19.704f,
                -6.198f,20.548f,-8.31f,20.904f,-9.056f,21.916f,-10.162f,23.006f,-11.722f,24.074f,-13.704f,24.73f,
                -16.34f,25.13f,-19.086f,24.586f,-21.602f,23.774f,-23.694f,22.984f,-25.676f,22.038f,-27.74f,20.816f,
                -28.936f,19.926f,-29.33f,18.526f,-29.712f,16.168f,-29.862f,13.978f,-29.842f,11.742f,-29.672f,9.118f,
                -29.268f,6.66f,-28.072f,4.282f,-26.814f,2.614f,-25.314f,1.456f,-23.926f,0.746f,-22.738f,0.356f,
                -21.742f,-1.534f,-20.304f,-3.158f,-18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,
                -15.444f,-10.586f,-15.796f,-12.832f,-15.576f,-14.99f,-14.85f,-17.002f,-15.364f,-18.148f,-15.776f,-19.638f,
                -15.948f,-21.516f,-15.544f,-23.584f,-14.6f,-26.076f,-15.544f,-28.354f,-15.616f,-30.7f,-15.182f,-33.092f,
                -14.016f,-35.526f,-12.306f,-37.462f,-10.384f,-39.286f,-8.684f,-40.708f,-6.822f,-41.92f,-4.98f,-42.822f,
                -3.048f,-42.32f,-1.006f,-41.486f,0.926f,-40.374f,-3.914f,-34.514f,-10.856f,-30f,-12.778f,-28.2f,
                5.886f,-29.878f,1.73f,-32.424f,-0.262f,-33.358f,-9.146f,-31.434f,-2.516f,-34.182f,3.672f,-31.312f,
                -7.354f,-32.702f,-5.282f,-33.914f,7.818f,-28.322f,9.316f,-26.108f,10.162f,-24.208f,10.444f,-22.328f,
                10.384f,-20.772f,10.132f,-19.548f,11.3f,-17.746f,12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,
                14.8f,-10.542f,15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,20.556f,-5.026f,21.944f,-3.392f,
                23.192f,-3.27f,24.7f,-2.892f,26.412f,-2.09f,28.002f,-0.722f,29.672f,1.346f,30.606f,3.98f,
                31.21f,6.55f,31.604f,8.752f,31.814f,10.942f,31.814f,13.332f,31.664f,14.822f,30.668f,15.878f,
                28.826f,17.414f,27.026f,18.67f,25.104f,19.792f,22.748f,20.994f,20.424f,21.894f,17.778f,22.094f,
                15.696f,21.872f,13.936f,21.172f,12.628f,20.338f,11.682f,19.514f,9.538f,19.638f,7.406f,19.236f,
                5.362f,18.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,-4.216f,19.704f,
                -6.198f,20.548f,-8.31f,20.904f,-9.056f,21.916f,-10.162f,23.006f,-11.722f,24.074f,-13.704f,24.73f,
                -16.34f,25.13f,-19.086f,24.586f,-21.602f,23.774f,-23.694f,22.984f,-25.676f,22.038f,-27.74f,20.816f,
                -28.936f,19.926f,-29.33f,18.526f,-29.712f,16.168f,-29.862f,13.978f,-29.842f,11.742f,-29.672f,9.118f,
                -29.268f,6.66f,-28.072f,4.282f,-26.814f,2.614f,-25.314f,1.456f,-23.926f,0.746f,-22.738f,0.356f,
                -21.742f,-1.534f,-20.304f,-3.158f,-18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,
                -15.444f,-10.586f,-15.796f,-12.832f,-15.576f,-14.99f,-14.85f,-17.002f,-15.364f,-18.148f,-15.776f,-19.638f,
                -15.948f,-21.516f,-15.544f,-23.584f,-14.6f,-26.076f,-12.778f,-28.2f,-10.856f,-30f,-9.146f,-31.434f,
                -7.354f,-32.702f,-5.282f,-33.914f,-3.914f,-34.514f,-2.516f,-34.182f,-0.262f,-33.358f,1.73f,-32.424f,
                3.672f,-31.312f,5.886f,-29.878f,-22.89f,6.05f,-22.738f,8.284f,-22.024f,12.62f,-21.34f,14.688f,
                -19.65f,16.012f,-15.816f,18.17f,-13.774f,19.082f,-11.31f,20.026f,-22.92f,3.414f,-22.416f,10.452f,
                -17.748f,17.124f,7.818f,-28.322f,9.316f,-26.108f,10.162f,-24.208f,10.444f,-22.328f,10.384f,-20.772f,
                10.132f,-19.548f,11.3f,-17.746f,12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,14.8f,-10.542f,
                15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,20.556f,-5.026f,21.944f,-3.392f,23.192f,-3.27f,
                24.7f,-2.892f,26.412f,-2.09f,28.002f,-0.722f,29.672f,1.346f,30.606f,3.98f,31.21f,6.55f,
                31.604f,8.752f,31.814f,10.942f,31.814f,13.332f,31.664f,14.822f,30.668f,15.878f,28.826f,17.414f,
                27.026f,18.67f,25.104f,19.792f,22.748f,20.994f,20.424f,21.894f,17.778f,22.094f,15.696f,21.872f,
                13.936f,21.172f,12.628f,20.338f,11.682f,19.514f,9.538f,19.638f,7.406f,19.236f,5.362f,18.236f,
                3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,-4.216f,19.704f,-6.198f,20.548f,
                -8.31f,20.904f,-11.31f,20.026f,-13.774f,19.082f,-15.816f,18.17f,-17.748f,17.124f,-19.65f,16.012f,
                -21.34f,14.688f,-22.024f,12.62f,-22.416f,10.452f,-22.738f,8.284f,-22.89f,6.05f,-22.92f,3.414f,
                -22.738f,0.356f,-21.742f,-1.534f,-20.304f,-3.158f,-18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,
                -15.042f,-9.106f,-15.444f,-10.586f,-15.796f,-12.832f,-15.576f,-14.99f,-14.85f,-17.002f,-15.364f,-18.148f,
                -15.776f,-19.638f,-15.948f,-21.516f,-15.544f,-23.584f,-14.6f,-26.076f,-12.778f,-28.2f,-10.856f,-30f,
                -9.146f,-31.434f,-7.354f,-32.702f,-5.282f,-33.914f,-3.914f,-34.514f,-2.516f,-34.182f,-0.262f,-33.358f,
                1.73f,-32.424f,3.672f,-31.312f,5.886f,-29.878f,16.642f,16.734f,18.482f,15.456f,21.854f,12.61f,
                23.272f,10.974f,23.544f,8.862f,23.444f,4.448f,23.172f,2.236f,22.708f,-0.366f,14.398f,18.114f,
                20.194f,14.078f,23.524f,6.638f,7.818f,-28.322f,9.316f,-26.108f,10.162f,-24.208f,10.444f,-22.328f,
                10.384f,-20.772f,10.132f,-19.548f,11.3f,-17.746f,12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,
                14.8f,-10.542f,15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,20.556f,-5.026f,21.944f,-3.392f,
                22.708f,-0.366f,23.172f,2.236f,23.444f,4.448f,23.524f,6.638f,23.544f,8.862f,23.272f,10.974f,
                21.854f,12.61f,20.194f,14.078f,18.482f,15.456f,16.642f,16.734f,14.398f,18.114f,11.682f,19.514f,
                9.538f,19.638f,7.406f,19.236f,5.362f,18.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,
                -2.424f,18.28f,-4.216f,19.704f,-6.198f,20.548f,-8.31f,20.904f,-11.31f,20.026f,-13.774f,19.082f,
                -15.816f,18.17f,-17.748f,17.124f,-19.65f,16.012f,-21.34f,14.688f,-22.024f,12.62f,-22.416f,10.452f,
                -22.738f,8.284f,-22.89f,6.05f,-22.92f,3.414f,-22.738f,0.356f,-21.742f,-1.534f,-20.304f,-3.158f,
                -18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.444f,-10.586f,-15.796f,-12.832f,
                -15.576f,-14.99f,-14.85f,-17.002f,-15.364f,-18.148f,-15.776f,-19.638f,-15.948f,-21.516f,-15.544f,-23.584f,
                -14.6f,-26.076f,-12.778f,-28.2f,-10.856f,-30f,-9.146f,-31.434f,-7.354f,-32.702f,-5.282f,-33.914f,
                -3.914f,-34.514f,-2.516f,-34.182f,-0.262f,-33.358f,1.73f,-32.424f,3.672f,-31.312f,5.886f,-29.878f,
                -3.058f,-25.33f,-8.794f,-22.206f,-10.584f,-20.872f,-12.608f,-19.182f,7.556f,-21.204f,5.232f,-22.472f,
                3.22f,-23.418f,1.168f,-24.196f,-0.926f,-24.908f,-5.03f,-24.496f,-6.942f,-23.384f,12.014f,-15.7f,
                12.174f,-13.432f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,
                20.556f,-5.026f,21.944f,-3.392f,22.708f,-0.366f,23.172f,2.236f,23.444f,4.448f,23.524f,6.638f,
                23.544f,8.862f,23.272f,10.974f,21.854f,12.61f,20.194f,14.078f,18.482f,15.456f,16.642f,16.734f,
                14.398f,18.114f,11.682f,19.514f,9.538f,19.638f,7.406f,19.236f,5.362f,18.236f,3.894f,17.19f,
                1.428f,18.636f,-1.338f,17.224f,-2.424f,18.28f,-4.216f,19.704f,-6.198f,20.548f,-8.31f,20.904f,
                -11.31f,20.026f,-13.774f,19.082f,-15.816f,18.17f,-17.748f,17.124f,-19.65f,16.012f,-21.34f,14.688f,
                -22.024f,12.62f,-22.416f,10.452f,-22.738f,8.284f,-22.89f,6.05f,-22.92f,3.414f,-22.738f,0.356f,
                -21.742f,-1.534f,-20.304f,-3.158f,-18.402f,-4.426f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,
                -15.444f,-10.586f,-15.796f,-12.832f,-15.576f,-14.99f,-14.85f,-17.002f,-12.608f,-19.182f,-10.584f,-20.872f,
                -8.794f,-22.206f,-6.942f,-23.384f,-5.03f,-24.496f,-3.058f,-25.33f,-0.926f,-24.908f,1.168f,-24.196f,
                3.22f,-23.418f,5.232f,-22.472f,7.556f,-21.204f,10.132f,-19.548f,11.3f,-17.746f,-15.646f,1.702f,
                -14.83f,4.436f,-12.768f,8.784f,-9.548f,12.12f,-7.254f,13.822f,-4.628f,15.5f,-16.3f,-1.346f,
                -11.42f,10.33f,-13.804f,6.816f,12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,14.8f,-10.542f,
                15.202f,-7.494f,16.672f,-7.106f,18.794f,-6.294f,20.556f,-5.026f,21.944f,-3.392f,22.708f,-0.366f,
                23.172f,2.236f,23.444f,4.448f,23.524f,6.638f,23.544f,8.862f,23.272f,10.974f,21.854f,12.61f,
                20.194f,14.078f,18.482f,15.456f,16.642f,16.734f,14.398f,18.114f,11.682f,19.514f,9.538f,19.638f,
                7.406f,19.236f,5.362f,18.236f,3.894f,17.19f,1.428f,18.636f,-4.628f,15.5f,-7.254f,13.822f,
                -9.548f,12.12f,-11.42f,10.33f,-12.768f,8.784f,-13.804f,6.816f,-14.83f,4.436f,-15.646f,1.702f,
                -16.3f,-1.346f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.444f,-10.586f,-15.796f,-12.832f,
                -15.576f,-14.99f,-14.85f,-17.002f,-12.608f,-19.182f,-10.584f,-20.872f,-8.794f,-22.206f,-6.942f,-23.384f,
                -5.03f,-24.496f,-3.058f,-25.33f,-0.926f,-24.908f,1.168f,-24.196f,3.22f,-23.418f,5.232f,-22.472f,
                7.556f,-21.204f,10.132f,-19.548f,11.3f,-17.746f,9.196f,12.732f,11.138f,10.63f,13.804f,6.638f,
                15.032f,2.158f,15.314f,-0.678f,15.404f,-3.792f,6.922f,14.856f,12.648f,8.528f,14.448f,4.692f,
                12.014f,-15.7f,12.174f,-13.432f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,15.404f,-3.792f,
                15.314f,-0.678f,15.032f,2.158f,14.448f,4.692f,13.804f,6.638f,12.648f,8.528f,11.138f,10.63f,
                9.196f,12.732f,6.922f,14.856f,3.894f,17.19f,1.428f,18.636f,-4.628f,15.5f,-7.254f,13.822f,
                -9.548f,12.12f,-11.42f,10.33f,-12.768f,8.784f,-13.804f,6.816f,-14.83f,4.436f,-15.646f,1.702f,
                -16.3f,-1.346f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.444f,-10.586f,-15.796f,-12.832f,
                -15.576f,-14.99f,-14.85f,-17.002f,-12.608f,-19.182f,-10.584f,-20.872f,-8.794f,-22.206f,-6.942f,-23.384f,
                -5.03f,-24.496f,-3.058f,-25.33f,-0.926f,-24.908f,1.168f,-24.196f,3.22f,-23.418f,5.232f,-22.472f,
                7.556f,-21.204f,10.132f,-19.548f,11.3f,-17.746f,2.706f,-14.644f,-4.096f,-14.544f,-2.102f,-14.956f,
                -6.57f,-13.788f,-9.186f,-12.62f,-11.932f,-11.142f,8.472f,-13.098f,5.484f,-14.01f,0.12f,-14.9f,
                -6.57f,-13.788f,-4.096f,-14.544f,-2.102f,-14.956f,0.12f,-14.9f,2.706f,-14.644f,5.484f,-14.01f,
                8.472f,-13.098f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,15.404f,-3.792f,15.314f,-0.678f,
                15.032f,2.158f,14.448f,4.692f,13.804f,6.638f,12.648f,8.528f,11.138f,10.63f,9.196f,12.732f,
                6.922f,14.856f,3.894f,17.19f,1.428f,18.636f,-4.628f,15.5f,-7.254f,13.822f,-9.548f,12.12f,
                -11.42f,10.33f,-12.768f,8.784f,-13.804f,6.816f,-14.83f,4.436f,-15.646f,1.702f,-16.3f,-1.346f,
                -16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-11.932f,-11.142f,-9.186f,-12.62f,-3.884f,11.498f,
                0.764f,11.586f,5.966f,10.652f,11.068f,8.55f,-8.452f,10.552f,-6.57f,-13.788f,-4.096f,-14.544f,
                -2.102f,-14.956f,0.12f,-14.9f,2.706f,-14.644f,5.484f,-14.01f,8.472f,-13.098f,11.994f,-11.642f,
                14.8f,-10.542f,15.202f,-7.494f,15.404f,-3.792f,15.314f,-0.678f,15.032f,2.158f,14.448f,4.692f,
                13.804f,6.638f,11.068f,8.55f,5.966f,10.652f,0.764f,11.586f,-3.884f,11.498f,-8.452f,10.552f,
                -12.768f,8.784f,-13.804f,6.816f,-14.83f,4.436f,-15.646f,1.702f,-16.3f,-1.346f,-16.752f,-5.126f,
                -16.874f,-7.784f,-15.042f,-9.106f,-11.932f,-11.142f,-9.186f,-12.62f,9.398f,-5.916f,3.048f,-12.276f,
                -1.188f,-14.656f,13.684f,5.004f,12.96f,1.602f,8.964f,-6.528f,6.5f,-9.384f,11.53f,-2.224f,
                -6.57f,-13.788f,-4.096f,-14.544f,-2.102f,-14.956f,-1.188f,-14.656f,3.048f,-12.276f,6.5f,-9.384f,
                8.964f,-6.528f,9.398f,-5.916f,11.53f,-2.224f,12.96f,1.602f,13.684f,5.004f,13.804f,6.638f,
                11.068f,8.55f,5.966f,10.652f,0.764f,11.586f,-3.884f,11.498f,-8.452f,10.552f,-12.768f,8.784f,
                -13.804f,6.816f,-14.83f,4.436f,-15.646f,1.702f,-16.3f,-1.346f,-16.752f,-5.126f,-16.874f,-7.784f,
                -15.042f,-9.106f,-11.932f,-11.142f,-9.186f,-12.62f,-12.628f,1.534f,-12.928f,7.416f,-3.964f,-13.654f,
                -7.154f,-10.442f,-9.498f,-7.084f,-11.56f,-2.624f,-7.154f,-10.442f,-3.964f,-13.654f,-2.102f,-14.956f,
                -1.188f,-14.656f,3.048f,-12.276f,6.5f,-9.384f,8.964f,-6.528f,9.398f,-5.916f,11.53f,-2.224f,
                12.96f,1.602f,13.684f,5.004f,13.804f,6.638f,11.068f,8.55f,5.966f,10.652f,0.764f,11.586f,
                -3.884f,11.498f,-8.452f,10.552f,-12.768f,8.784f,-12.928f,7.416f,-12.628f,1.534f,-11.56f,-2.624f,
                -9.498f,-7.084f,9.006f,-3.836f,2.696f,10.03f,7.958f,3.892f,8.25f,2.936f,8.904f,-1.146f,
                4.578f,8.272f,6.098f,6.628f,8.684f,1.078f,7.254f,5.014f,-7.154f,-10.442f,-3.964f,-13.654f,
                -2.102f,-14.956f,-1.188f,-14.656f,3.048f,-12.276f,6.5f,-9.384f,8.964f,-6.528f,9.006f,-3.836f,
                8.904f,-1.146f,8.684f,1.078f,8.25f,2.936f,7.958f,3.892f,7.254f,5.014f,6.098f,6.628f,
                4.578f,8.272f,2.696f,10.03f,0.764f,11.586f,-3.884f,11.498f,-8.452f,10.552f,-12.768f,8.784f,
                -12.928f,7.416f,-12.628f,1.534f,-11.56f,-2.624f,-9.498f,-7.084f,6.178f,-7.416f,-1.438f,-8.818f,
                -6.64f,-7.106f,-8.944f,-5.848f,-10.508f,-4.9f,3.682f,-8.072f,-4.588f,-8.018f,1.51f,-8.562f,
                -2.766f,-8.574f,1.51f,-8.562f,3.682f,-8.072f,6.178f,-7.416f,8.964f,-6.528f,9.006f,-3.836f,
                8.904f,-1.146f,8.684f,1.078f,8.25f,2.936f,7.958f,3.892f,7.254f,5.014f,6.098f,6.628f,
                4.578f,8.272f,2.696f,10.03f,0.764f,11.586f,-3.884f,11.498f,-8.452f,10.552f,-12.768f,8.784f,
                -12.928f,7.416f,-12.628f,1.534f,-11.56f,-2.624f,-10.534f,-4.882f,-8.944f,-5.848f,-6.64f,-7.106f,
                -4.588f,-8.018f,-2.766f,-8.574f,-1.438f,-8.818f,-3.924f,8.628f,-1.73f,10.14f,-10.354f,-2.436f,
                -8.382f,4.058f,-9.81f,0.088f,-5.724f,7.284f,-7.114f,5.948f,-9.166f,2.236f,-7.788f,5.182f,
                1.51f,-8.562f,3.682f,-8.072f,6.178f,-7.416f,8.964f,-6.528f,9.006f,-3.836f,8.904f,-1.146f,
                8.684f,1.078f,8.25f,2.936f,7.958f,3.892f,7.254f,5.014f,6.098f,6.628f,4.578f,8.272f,
                2.696f,10.03f,0.764f,11.586f,-1.73f,10.14f,-3.924f,8.628f,-5.724f,7.284f,-7.114f,5.948f,
                -7.788f,5.182f,-8.382f,4.058f,-9.166f,2.236f,-9.81f,0.088f,-10.354f,-2.436f,-10.534f,-4.882f,
                -8.944f,-5.848f,-6.64f,-7.106f,-4.588f,-8.018f,-2.766f,-8.574f,-1.438f,-8.818f,0.342f,6.194f,
                4.438f,5.438f,7.032f,4.404f,-6.792f,5.448f,-3.27f,6.104f,3.682f,-8.072f,6.178f,-7.416f,
                8.964f,-6.528f,9.006f,-3.836f,8.904f,-1.146f,8.684f,1.078f,8.25f,2.936f,7.958f,3.892f,
                7.032f,4.404f,4.438f,5.438f,0.342f,6.194f,-3.27f,6.104f,-6.792f,5.448f,-7.788f,5.182f,
                -8.382f,4.058f,-9.166f,2.236f,-9.81f,0.088f,-10.354f,-2.436f,-10.534f,-4.882f,-8.944f,-5.848f,
                -6.64f,-7.106f,-4.588f,-8.018f,-2.766f,-8.574f,-1.438f,-8.818f,1.51f,-8.562f,7.686f,2.958f,
                6.63f,0.1f,2.706f,-5.516f,-0.04f,-7.806f,4.83f,-3.024f,4.688f,-3.224f,-10.354f,-2.436f,
                -10.534f,-4.882f,-8.944f,-5.848f,-6.64f,-7.106f,-4.588f,-8.018f,-2.766f,-8.574f,-1.438f,-8.818f,
                -0.04f,-7.806f,2.706f,-5.516f,4.688f,-3.224f,4.83f,-3.024f,6.63f,0.1f,7.686f,2.958f,
                7.958f,3.892f,7.032f,4.404f,4.438f,5.438f,0.342f,6.194f,-3.27f,6.104f,-6.792f,5.448f,
                -7.788f,5.182f,-8.382f,4.058f,-9.166f,2.236f,-9.81f,0.088f,-7.264f,2.346f,-2.988f,-6.972f,
                -4.81f,-4.37f,-6.45f,-0.822f,-4.81f,-4.37f,-2.988f,-6.972f,-1.438f,-8.818f,-0.04f,-7.806f,
                2.706f,-5.516f,4.688f,-3.224f,4.83f,-3.024f,6.63f,0.1f,7.686f,2.958f,7.958f,3.892f,
                7.032f,4.404f,4.438f,5.438f,0.342f,6.194f,-3.27f,6.104f,-6.792f,5.448f,-7.788f,5.182f,
                -7.264f,2.346f,-6.45f,-0.822f,1.198f,3.548f,3.078f,-0.578f,3.774f,-2.992f,-2.746f,-2.836f,
                -4.9f,-2.212f,-1.026f,-2.068f,-0.634f,-1.49f,-0.282f,-2.446f,2.154f,0.334f,1.148f,0.644f,
                1.68f,1.712f,-2.022f,1.724f,-1.852f,1.022f,-3.108f,0.9f,-4.406f,-0.5f,-2.032f,2.636f,
                0.11f,4.87f,1.74f,2.368f,1.136f,-3.324f,-1.49f,-2.524f,2.706f,-0.066f,-4.176f,0.078f,
                -2.082f,-2.78f,0.16f,-2.936f,-3.712f,0.59f,0.664f,-3.214f,1.56f,3.024f,-1.79f,3.224f,
                -1.338f,3.726f,1.812f,-3.27f,3.774f,-2.992f,3.078f,-0.578f,2.706f,-0.066f,2.154f,0.334f,
                1.148f,0.644f,1.68f,1.712f,1.74f,2.368f,1.56f,3.024f,1.198f,3.548f,0.11f,4.87f,
                -1.338f,3.726f,-1.79f,3.224f,-2.032f,2.636f,-2.022f,1.724f,-1.852f,1.022f,-3.108f,0.9f,
                -3.712f,0.59f,-4.176f,0.078f,-4.406f,-0.5f,-4.9f,-2.212f,-2.746f,-2.836f,-2.082f,-2.78f,
                -1.49f,-2.524f,-1.026f,-2.068f,-0.634f,-1.49f,-0.282f,-2.446f,0.16f,-2.936f,0.664f,-3.214f,
                1.136f,-3.324f,1.812f,-3.27f,-0.422f,0.568f,-0.232f,0.522f,0.09f,0.134f,-0.06f,0.412f,
                -0.814f,0.444f,-0.916f,0.312f,-0.594f,0.544f,3.078f,-0.578f,2.706f,-0.066f,2.154f,0.334f,
                1.148f,0.644f,0.09f,0.134f,-0.06f,0.412f,-0.232f,0.522f,-0.422f,0.568f,-0.594f,0.544f,
                -0.814f,0.444f,-0.916f,0.312f,-1.852f,1.022f,-2.466f,0.978f,-3.108f,0.9f,-3.712f,0.59f,
                -4.176f,0.078f,-4.406f,-0.5f,-4.9f,-2.212f,-2.746f,-2.836f,-2.082f,-2.78f,-1.49f,-2.524f,
                -1.026f,-2.068f,-0.634f,-1.49f,-0.282f,-2.446f,0.16f,-2.936f,0.664f,-3.214f,1.136f,-3.324f,
                1.812f,-3.27f,3.774f,-2.992f,0f,-0.3f,-0.13f,-0.434f,-0.272f,-0.512f,-0.534f,-0.534f,
                0.09f,-0.044f,0.05f,-0.234f,-2.082f,-2.78f,-1.49f,-2.524f,-1.026f,-2.068f,-0.634f,-1.49f,
                -0.534f,-0.534f,-0.272f,-0.512f,-0.13f,-0.434f,0f,-0.3f,0.05f,-0.234f,0.09f,-0.044f,
                0.09f,0.134f,-0.06f,0.412f,-0.232f,0.522f,-0.422f,0.568f,-0.594f,0.544f,-0.814f,0.444f,
                -0.916f,0.312f,-1.852f,1.022f,-3.108f,0.9f,-3.712f,0.59f,-4.176f,0.078f,-4.406f,-0.5f,
                -4.9f,-2.212f,-2.746f,-2.836f,151.148f,32.836f,139.218f,54.096f,127.056f,65.706f,124.14f,67.864f,
                114.212f,74.17f,109.586f,76.424f,104.68f,78.008f,99.626f,78.894f,93.876f,79.038f,89.146f,78.49f,
                91.594f,66.45f,48.62f,68.958f,47.43f,66.63f,46.246f,65.79f,44.83f,65.468f,43.4f,65.71f,
                42.17f,66.482f,41.33f,67.666f,41.062f,69.398f,33.228f,69.852f,17.534f,74.812f,4.878f,82.128f,
                2.706f,80.76f,-18.098f,93.348f,-21.538f,98.118f,-45.31f,89.79f,-63.336f,80.072f,-84.954f,71.076f,
                -93.66f,66.748f,-93.274f,65.32f,-93.468f,63.882f,-94.2f,62.628f,-95.356f,61.75f,-96.76f,61.38f,
                -98.198f,61.576f,-100.578f,63.304f,-101.424f,62.884f,-100.992f,61.21f,-101.29f,59.79f,-102.108f,58.59f,
                -103.322f,57.796f,-104.748f,57.526f,-106.168f,57.824f,-107.368f,58.642f,-108.592f,59.89f,-115.848f,57.354f,
                -119.772f,59.968f,-127.106f,59.678f,-132.468f,57.276f,-137.476f,50.728f,-148.834f,33.614f,-155.222f,36.972f,
                -163.602f,25.008f,-157.044f,22.34f,-164.87f,4.66f,-167.888f,-4.848f,-170.212f,-24.13f,-169.166f,-33.514f,
                -167.656f,-43.288f,-164.396f,-52.55f,-157.074f,-67.974f,-148.412f,-83.084f,-134.076f,-95.738f,-121.482f,-102.266f,
                -124.932f,-93.036f,-129.51f,-81.95f,-132.176f,-72.466f,-134.036f,-63.526f,-135.646f,-50.56f,-135.584f,-47.44f,
                -136.65f,-38.602f,-136.74f,-31.986f,-136.188f,-24.732f,-133.43f,-8.172f,-130.906f,1.97f,-127.302f,12.598f,
                -126.07f,17.846f,-125.116f,17.744f,-123.394f,21.766f,-120.208f,27.884f,-130.642f,35.218f,-133.016f,37.924f,
                -133.692f,39.216f,-134.418f,41.684f,-134.546f,43.138f,-134.264f,45.706f,-133.828f,47.09f,-132.59f,49.346f,
                -131.638f,50.474f,-129.616f,52.076f,-128.334f,52.734f,-125.86f,53.446f,-124.398f,53.566f,-121.842f,53.266f,
                -120.464f,52.82f,-117.826f,51.316f,-102.596f,40.174f,-100.104f,37.376f,-99.354f,35.926f,-98.63f,33.17f,
                -98.568f,31.554f,-99.082f,28.752f,-99.72f,27.252f,-101.39f,24.928f,-102.612f,23.842f,-104.382f,22.864f,
                -109.326f,16.026f,-101.02f,15.122f,-113.242f,-18.38f,-97.892f,-19.96f,-112.67f,-43.988f,-94.894f,-44.512f,
                -94.744f,-45.168f,-98.818f,-48.07f,-98.174f,-49.804f,-93.344f,-47.114f,-87.982f,-44.544f,-76.586f,-43.166f,
                -60.006f,-44.478f,-46.556f,-51.494f,-41.416f,-64.95f,-34.194f,-52.774f,-13.54f,-66.85f,-5.362f,-73.89f,
                0.744f,-83.574f,8.35f,-68.718f,-7.676f,-57.676f,17.052f,-16.758f,43.448f,-15.444f,65.53f,-62.714f,
                81.866f,-34.604f,91.404f,-34.084f,93.476f,-32.3f,95.316f,-31.334f,98.078f,-30.654f,97.892f,-28.666f,
                88.324f,-22.906f,90.77f,-18.392f,100.24f,-17.518f,100.642f,-16.882f,102.488f,-15.336f,96.954f,-1.23f,
                96.676f,0.194f,96.966f,1.618f,97.778f,2.82f,98.988f,3.622f,100.414f,3.898f,101.836f,3.608f,
                103.038f,2.796f,104.026f,1.132f,112.116f,0.912f,112.218f,-16.726f,113.268f,-18.248f,113.92f,-20.162f,
                113.97f,-22.888f,112.764f,-29.816f,111.104f,-37.07f,109.078f,-44.056f,102.106f,-64.116f,92.962f,-81.594f,
                75.308f,-104.09f,92.178f,-102.578f,108.586f,-98.742f,124.892f,-89.634f,134.848f,-81.716f,135.116f,-80.536f,
                135.954f,-79.352f,138.71f,-76.738f,143.34f,-74.124f,158.15f,-53.53f,165.564f,-29.778f,163.502f,-7.584f,
                159.478f,11.694f,158.656f,11.548f,157.238f,11.86f,156.048f,12.692f,155.268f,13.916f,155.014f,15.344f,
                155.456f,16.946f,153.856f,17.832f,153.052f,19.04f,152.77f,20.464f,153.054f,21.888f,153.862f,23.094f,
                155.02f,23.864f,70.002f,-24.458f,41.954f,23.31f,97.348f,23.732f,-85.116f,-11.24f,-55.342f,35.466f,
                -29.782f,-13.696f,-9.176f,-94.728f,5.282f,-72.6f,12.738f,-20.538f,13.582f,-20.916f,15.042f,-30.656f,
                19.358f,-29.612f,26.894f,-25.008f,29.802f,-21.65f,33.284f,-13.522f,33.212f,-4.692f,23.886f,-6.716f,
                23.504f,-5.948f,67.24f,14.222f,84.406f,34.56f,58.186f,37.806f,11.108f,22.484f,10.936f,23.406f,
                18.17f,29.544f,14.488f,32.97f,10.152f,35.504f,5.362f,37.04f,0.352f,37.484f,-4.638f,36.828f,
                -9.358f,35.104f,-13.594f,32.392f,-6.66f,24.752f,-7.022f,23.918f,-47.37f,49.848f,-73.71f,53.63f,
                -62.552f,29.678f,-25.284f,-1.824f,-26.14f,-2.58f,-34.622f,1.234f,-35.99f,-3.124f,-35.758f,-12.21f,
                -32.046f,-20.472f,-29.138f,-23.918f,-21.452f,-28.51f,-19.116f,-19.148f,-18.08f,-18.58f,-19.872f,-70.342f,
                -51.364f,36.56f,-50.8f,30.812f,-45.92f,21.36f,-42.69f,20.06f,-39.672f,14.912f,-35.828f,13.488f,
                -33.364f,9.04f,-29.268f,6.66f,-26.814f,2.614f,-22.738f,0.356f,-20.304f,-3.158f,-16.752f,-5.126f,
                -16.874f,-7.784f,-15.042f,-9.106f,-15.796f,-12.832f,-14.85f,-17.002f,-15.948f,-21.516f,-14.6f,-26.076f,
                -15.616f,-30.7f,-14.016f,-35.526f,-15.566f,-39.318f,-13.794f,-45.022f,-15.012f,-48.27f,3.13f,-50.038f,
                2.696f,-46.58f,5.724f,-41.432f,5.07f,-37.384f,7.748f,-33.058f,7.818f,-28.322f,10.162f,-24.208f,
                10.132f,-19.548f,12.014f,-15.7f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,18.794f,-6.294f,
                21.944f,-3.392f,26.412f,-2.09f,29.672f,1.346f,34.198f,2.78f,37.57f,6.572f,41.644f,7.128f,
                45.7f,11.508f,49.13f,12.076f,41.584f,28.678f,38.818f,26.564f,32.84f,26.62f,29.652f,24.04f,
                24.58f,24.196f,20.424f,21.894f,15.696f,21.872f,11.682f,19.514f,7.406f,19.236f,3.894f,17.19f,
                1.428f,18.636f,-1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,-11.722f,24.074f,-16.34f,25.13f,
                -19.892f,28.276f,-24.882f,29.234f,-27.438f,32.436f,-33.284f,33.68f,-35.528f,36.338f,57.44f,25.574f,
                -47.63f,23.15f,-46.042f,38.018f,-37.76f,37.406f,-13.654f,-54.186f,44.008f,29.234f,-11.34f,-58.266f,
                52.208f,28.032f,-7.466f,-62.214f,-2.726f,-58.912f,55.952f,20.238f,2.404f,-52.406f,51.192f,13.454f,
                -15.012f,-48.27f,-13.654f,-54.186f,-11.34f,-58.266f,-7.466f,-62.214f,-2.726f,-58.912f,2.404f,-52.406f,
                3.13f,-50.038f,2.696f,-46.58f,5.724f,-41.432f,5.07f,-37.384f,7.748f,-33.058f,7.818f,-28.322f,
                10.162f,-24.208f,10.132f,-19.548f,12.014f,-15.7f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,
                18.794f,-6.294f,21.944f,-3.392f,26.412f,-2.09f,29.672f,1.346f,34.198f,2.78f,37.57f,6.572f,
                41.644f,7.128f,45.7f,11.508f,49.13f,12.076f,51.192f,13.454f,55.952f,20.238f,57.44f,25.574f,
                52.208f,28.032f,44.008f,29.234f,41.584f,28.678f,38.818f,26.564f,32.84f,26.62f,29.652f,24.04f,
                24.58f,24.196f,20.424f,21.894f,15.696f,21.872f,11.682f,19.514f,7.406f,19.236f,3.894f,17.19f,
                1.428f,18.636f,-1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,-11.722f,24.074f,-16.34f,25.13f,
                -19.892f,28.276f,-24.882f,29.234f,-27.438f,32.436f,-33.284f,33.68f,-35.528f,36.338f,-37.76f,37.406f,
                -46.042f,38.018f,-51.364f,36.56f,-50.8f,30.812f,-47.63f,23.15f,-45.92f,21.36f,-42.69f,20.06f,
                -39.672f,14.912f,-35.828f,13.488f,-33.364f,9.04f,-29.268f,6.66f,-26.814f,2.614f,-22.738f,0.356f,
                -20.304f,-3.158f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.796f,-12.832f,-14.85f,-17.002f,
                -15.948f,-21.516f,-14.6f,-26.076f,-15.616f,-30.7f,-14.016f,-35.526f,-15.566f,-39.318f,-13.794f,-45.022f,
                -0.594f,-49.404f,-6.138f,-51.894f,-11.068f,-48.436f,-40.006f,15.482f,-39.044f,14.68f,-43.022f,30.356f,
                -35.194f,33.492f,-31.678f,33.338f,-43.546f,24.296f,-41.556f,18.126f,-41.684f,31.234f,-27.002f,31.89f,
                -28.108f,32.578f,33.538f,26.614f,32.284f,26.17f,47.832f,21.572f,46.514f,13.254f,44.544f,10.258f,
                40.638f,26.076f,37.486f,26.576f,40.912f,7.028f,42.132f,7.656f,2.696f,-46.58f,5.724f,-41.432f,
                5.07f,-37.384f,7.748f,-33.058f,7.818f,-28.322f,10.162f,-24.208f,10.132f,-19.548f,12.014f,-15.7f,
                11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,18.794f,-6.294f,21.944f,-3.392f,26.412f,-2.09f,
                29.672f,1.346f,34.198f,2.78f,37.57f,6.572f,40.196f,6.66f,43.184f,8.196f,46.514f,13.254f,
                47.832f,21.572f,40.638f,26.076f,34.692f,27.02f,31.512f,25.898f,29.652f,24.04f,24.58f,24.196f,
                20.424f,21.894f,15.696f,21.872f,11.682f,19.514f,7.406f,19.236f,3.894f,17.19f,1.428f,18.636f,
                -1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,-11.722f,24.074f,-16.34f,25.13f,-19.892f,28.276f,
                -24.882f,29.234f,-26.29f,31.446f,-29.148f,33.226f,-35.194f,33.492f,-41.684f,31.234f,-43.022f,30.356f,
                -43.546f,24.296f,-40.96f,16.278f,-38.374f,14.122f,-35.828f,13.488f,-33.364f,9.04f,-29.268f,6.66f,
                -26.814f,2.614f,-22.738f,0.356f,-20.304f,-3.158f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,
                -15.796f,-12.832f,-14.85f,-17.002f,-15.948f,-21.516f,-14.6f,-26.076f,-15.616f,-30.7f,-14.016f,-35.526f,
                -15.566f,-39.318f,-13.794f,-45.022f,-11.068f,-48.436f,-6.138f,-51.894f,-0.594f,-49.404f,-33.858f,9.932f,
                -32.622f,8.61f,-36.412f,18.558f,-27.418f,28.688f,-23.51f,28.97f,-35.072f,12.124f,-35.668f,24.908f,
                -19.236f,27.694f,-20.906f,28.47f,46.03f,12.52f,46.742f,14.698f,2.696f,-46.58f,5.724f,-41.432f,
                5.07f,-37.384f,7.748f,-33.058f,7.818f,-28.322f,10.162f,-24.208f,10.132f,-19.548f,12.014f,-15.7f,
                11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,18.794f,-6.294f,21.944f,-3.392f,26.412f,-2.09f,
                29.672f,1.346f,34.198f,2.78f,37.57f,6.572f,40.196f,6.66f,43.184f,8.196f,45.7f,11.508f,
                47.702f,17.636f,47.832f,21.572f,44.734f,24.108f,40.638f,26.076f,34.692f,27.02f,31.512f,25.898f,
                29.652f,24.04f,24.58f,24.196f,20.424f,21.894f,15.696f,21.872f,11.682f,19.514f,7.406f,19.236f,
                3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,-11.722f,24.074f,
                -16.34f,25.13f,-17.88f,27.064f,-22.186f,29.066f,-27.418f,28.688f,-35.668f,24.908f,-36.412f,18.558f,
                -34.832f,10.974f,-31.592f,7.506f,-29.268f,6.66f,-26.814f,2.614f,-22.738f,0.356f,-20.304f,-3.158f,
                -16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.796f,-12.832f,-14.85f,-17.002f,-15.948f,-21.516f,
                -14.6f,-26.076f,-15.616f,-30.7f,-14.016f,-35.526f,-15.566f,-39.318f,-13.794f,-45.022f,-11.068f,-48.436f,
                -6.138f,-51.894f,-0.594f,-49.404f,-14.052f,-44.188f,-36.204f,20.328f,-36.228f,17.674f,-26.49f,28.754f,
                -28.716f,28.094f,25.576f,24.166f,23.84f,23.786f,34.31f,21.938f,39.4f,18.046f,38.414f,9.018f,
                36.672f,5.562f,28.112f,24.088f,33.368f,2.516f,34.876f,3.542f,2.696f,-46.58f,5.724f,-41.432f,
                5.07f,-37.384f,7.748f,-33.058f,7.818f,-28.322f,10.162f,-24.208f,10.132f,-19.548f,12.014f,-15.7f,
                11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,18.794f,-6.294f,21.944f,-3.392f,26.412f,-2.09f,
                29.672f,1.346f,32.136f,1.68f,36.06f,4.348f,38.414f,9.018f,39.4f,18.046f,34.31f,21.938f,
                26.994f,24.474f,22.356f,23.462f,20.424f,21.894f,15.696f,21.872f,11.682f,19.514f,7.406f,19.236f,
                3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,-11.722f,24.074f,
                -16.34f,25.13f,-17.88f,27.064f,-22.186f,29.066f,-24.882f,29.234f,-32.016f,27.11f,-35.668f,24.908f,
                -36.182f,22.996f,-36.242f,15.924f,-34.832f,10.974f,-31.592f,7.506f,-29.268f,6.66f,-26.814f,2.614f,
                -22.738f,0.356f,-20.304f,-3.158f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.796f,-12.832f,
                -14.85f,-17.002f,-15.948f,-21.516f,-14.6f,-26.076f,-15.616f,-30.7f,-14.016f,-35.526f,-15.566f,-39.318f,
                -14.78f,-43.154f,-11.068f,-48.436f,-6.138f,-51.894f,-0.594f,-49.404f,-8.684f,-40.708f,3.15f,-38.94f,
                5.688f,-36.384f,-4.98f,-42.822f,-36.19f,22.102f,-29.51f,27.856f,-33.25f,26.366f,-26.49f,28.754f,
                3.15f,-38.94f,6.772f,-35.294f,7.748f,-33.058f,7.818f,-28.322f,10.162f,-24.208f,10.132f,-19.548f,
                12.014f,-15.7f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,18.794f,-6.294f,21.944f,-3.392f,
                26.412f,-2.09f,29.672f,1.346f,32.136f,1.68f,36.06f,4.348f,38.414f,9.018f,39.4f,18.046f,
                34.31f,21.938f,26.994f,24.474f,22.356f,23.462f,20.424f,21.894f,15.696f,21.872f,11.682f,19.514f,
                7.406f,19.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,
                -11.722f,24.074f,-16.34f,25.13f,-17.88f,27.064f,-22.186f,29.066f,-27.418f,28.688f,-33.978f,26.076f,
                -35.668f,24.908f,-36.432f,20.794f,-36.242f,15.924f,-34.832f,10.974f,-31.592f,7.506f,-29.268f,6.66f,
                -26.814f,2.614f,-22.738f,0.356f,-20.304f,-3.158f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,
                -15.796f,-12.832f,-14.85f,-17.002f,-15.948f,-21.516f,-14.6f,-26.076f,-15.616f,-30.7f,-14.016f,-35.526f,
                -8.684f,-40.708f,-4.98f,-42.822f,-28.936f,19.926f,-23.694f,22.984f,-29.862f,13.978f,23.84f,23.786f,
                33.146f,22.342f,37.966f,8.13f,38.58f,10.54f,34.878f,3.544f,36.672f,5.562f,33.366f,2.516f,
                3.15f,-38.94f,6.772f,-35.294f,7.748f,-33.058f,7.818f,-28.322f,10.162f,-24.208f,10.132f,-19.548f,
                12.014f,-15.7f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,18.794f,-6.294f,21.944f,-3.392f,
                26.412f,-2.09f,29.672f,1.346f,34.198f,2.78f,37.57f,6.572f,39.41f,13.8f,39.4f,18.046f,
                31.966f,23.15f,26.994f,24.474f,24.58f,24.196f,20.424f,21.894f,15.696f,21.872f,11.682f,19.514f,
                7.406f,19.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,
                -11.722f,24.074f,-16.34f,25.13f,-23.694f,22.984f,-28.936f,19.926f,-29.862f,13.978f,-29.268f,6.66f,
                -26.814f,2.614f,-22.738f,0.356f,-20.304f,-3.158f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,
                -15.796f,-12.832f,-14.85f,-17.002f,-15.948f,-21.516f,-14.6f,-26.076f,-15.616f,-30.7f,-14.016f,-35.526f,
                -8.684f,-40.708f,-4.98f,-42.822f,-11.164f,-38.296f,-14.458f,-34.192f,-12.806f,-36.702f,-15.43f,-29.854f,
                -15.29f,-31.684f,-29.578f,10.488f,-11.026f,23.426f,-12.916f,24.348f,31.664f,14.822f,31.604f,8.752f,
                27.026f,18.67f,3.15f,-38.94f,6.772f,-35.294f,7.748f,-33.058f,7.818f,-28.322f,10.162f,-24.208f,
                10.132f,-19.548f,12.014f,-15.7f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,18.794f,-6.294f,
                21.944f,-3.392f,26.412f,-2.09f,29.672f,1.346f,31.604f,8.752f,31.664f,14.822f,27.026f,18.67f,
                20.424f,21.894f,15.696f,21.872f,11.682f,19.514f,7.406f,19.236f,3.894f,17.19f,1.428f,18.636f,
                -1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,-10.162f,23.006f,-13.704f,24.73f,-16.34f,25.13f,
                -23.694f,22.984f,-28.936f,19.926f,-29.672f,9.118f,-29.268f,6.66f,-26.814f,2.614f,-22.738f,0.356f,
                -20.304f,-3.158f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.796f,-12.832f,-14.85f,-17.002f,
                -15.948f,-21.516f,-14.6f,-26.076f,-15.544f,-28.354f,-15.182f,-33.092f,-12.306f,-37.462f,-4.98f,-42.822f,
                -9.146f,-31.434f,1.73f,-32.424f,-3.914f,-34.514f,-29.5f,11.638f,-12.92f,24.348f,-11.024f,23.426f,
                7.818f,-28.322f,10.162f,-24.208f,10.132f,-19.548f,12.014f,-15.7f,11.994f,-11.642f,14.8f,-10.542f,
                15.202f,-7.494f,18.794f,-6.294f,21.944f,-3.392f,26.412f,-2.09f,29.672f,1.346f,31.604f,8.752f,
                31.664f,14.822f,27.026f,18.67f,20.424f,21.894f,15.696f,21.872f,11.682f,19.514f,7.406f,19.236f,
                3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,-11.722f,24.074f,
                -16.34f,25.13f,-23.694f,22.984f,-27.74f,20.816f,-28.936f,19.926f,-29.712f,16.168f,-29.268f,6.66f,
                -26.814f,2.614f,-22.738f,0.356f,-20.304f,-3.158f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,
                -15.796f,-12.832f,-14.85f,-17.002f,-15.948f,-21.516f,-14.6f,-26.076f,-9.146f,-31.434f,-3.914f,-34.514f,
                1.73f,-32.424f,-21.116f,-1.986f,-21.34f,14.688f,-15.816f,18.17f,-22.92f,3.414f,16.874f,21.878f,
                14.896f,21.402f,25.788f,19.274f,7.818f,-28.322f,10.162f,-24.208f,10.132f,-19.548f,12.014f,-15.7f,
                11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,18.794f,-6.294f,21.944f,-3.392f,26.412f,-2.09f,
                29.672f,1.346f,31.604f,8.752f,31.664f,14.822f,25.104f,19.792f,20.424f,21.894f,17.778f,22.094f,
                13.936f,21.172f,11.682f,19.514f,7.406f,19.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,
                -4.216f,19.704f,-8.31f,20.904f,-15.816f,18.17f,-21.34f,14.688f,-22.92f,3.414f,-22.738f,0.356f,
                -21.742f,-1.534f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.796f,-12.832f,-14.85f,-17.002f,
                -15.948f,-21.516f,-14.6f,-26.076f,-9.146f,-31.434f,-3.914f,-34.514f,1.73f,-32.424f,18.482f,15.456f,
                23.272f,10.974f,23.444f,4.448f,7.818f,-28.322f,10.162f,-24.208f,10.132f,-19.548f,12.014f,-15.7f,
                11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,18.794f,-6.294f,21.944f,-3.392f,23.444f,4.448f,
                23.272f,10.974f,18.482f,15.456f,11.682f,19.514f,7.406f,19.236f,3.894f,17.19f,1.428f,18.636f,
                -1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,-15.816f,18.17f,-21.34f,14.688f,-22.92f,3.414f,
                -22.738f,0.356f,-21.742f,-1.534f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.796f,-12.832f,
                -14.85f,-17.002f,-15.948f,-21.516f,-14.6f,-26.076f,-9.146f,-31.434f,-3.914f,-34.514f,1.73f,-32.424f,
                -3.058f,-25.33f,-12.608f,-19.182f,7.556f,-21.204f,-15.498f,-14.142f,-21.12f,-1.982f,-22.738f,4.712f,
                20.65f,13.426f,23.364f,7.484f,12.014f,-15.7f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,
                18.794f,-6.294f,21.944f,-3.392f,23.544f,8.862f,23.272f,10.974f,21.854f,12.61f,11.682f,19.514f,
                7.406f,19.236f,3.894f,17.19f,1.428f,18.636f,-1.338f,17.224f,-4.216f,19.704f,-8.31f,20.904f,
                -15.816f,18.17f,-21.34f,14.688f,-22.738f,8.284f,-22.738f,0.356f,-20.304f,-3.158f,-16.752f,-5.126f,
                -16.874f,-7.784f,-15.042f,-9.106f,-15.576f,-14.99f,-14.85f,-17.002f,-12.608f,-19.182f,-3.058f,-25.33f,
                7.556f,-21.204f,10.132f,-19.548f,-12.06f,-19.536f,-13.804f,6.816f,-9.548f,12.12f,-15.646f,1.702f,
                20.65f,13.426f,23.364f,7.484f,12.014f,-15.7f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,
                18.794f,-6.294f,21.944f,-3.392f,23.444f,4.448f,23.272f,10.974f,18.482f,15.456f,11.682f,19.514f,
                7.406f,19.236f,3.894f,17.19f,1.428f,18.636f,-9.548f,12.12f,-13.804f,6.816f,-15.646f,1.702f,
                -16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.576f,-14.99f,-14.85f,-17.002f,-10.584f,-20.872f,
                -3.058f,-25.33f,7.556f,-21.204f,10.132f,-19.548f,9.196f,12.732f,14.448f,4.692f,15.314f,-0.678f,
                12.648f,8.528f,12.014f,-15.7f,11.994f,-11.642f,14.8f,-10.542f,15.202f,-7.494f,15.314f,-0.678f,
                14.448f,4.692f,12.648f,8.528f,9.196f,12.732f,1.428f,18.636f,-9.548f,12.12f,-13.804f,6.816f,
                -15.646f,1.702f,-16.752f,-5.126f,-16.874f,-7.784f,-15.042f,-9.106f,-15.576f,-14.99f,-14.85f,-17.002f,
                -10.584f,-20.872f,-3.058f,-25.33f,7.556f,-21.204f,10.132f,-19.548f,-2.102f,-14.956f,-6.57f,-13.788f,
                2.706f,-14.644f,-8.644f,12.656f,-10.086f,11.448f,13.094f,7.576f,14.016f,5.612f,-6.57f,-13.788f,
                -2.102f,-14.956f,2.706f,-14.644f,14.8f,-10.542f,15.314f,-0.678f,13.804f,6.638f,9.196f,12.732f,
                1.428f,18.636f,-7.254f,13.822f,-11.42f,10.33f,-13.804f,6.816f,-15.646f,1.702f,-16.874f,-7.784f,
                -13.214f,7.684f,5.966f,10.652f,-3.884f,11.498f,-12.39f,8.9f,0.764f,11.586f,-6.57f,-13.788f,
                -2.102f,-14.956f,2.706f,-14.644f,14.8f,-10.542f,15.314f,-0.678f,13.804f,6.638f,5.966f,10.652f,
                0.764f,11.586f,-3.884f,11.498f,-12.768f,8.784f,-15.646f,1.702f,-16.874f,-7.784f,-1.188f,-14.656f,
                11.53f,-2.224f,6.5f,-9.384f,-6.57f,-13.788f,-1.188f,-14.656f,6.5f,-9.384f,11.53f,-2.224f,
                13.804f,6.638f,5.966f,10.652f,0.764f,11.586f,-3.884f,11.498f,-12.768f,8.784f,-15.646f,1.702f,
                -16.874f,-7.784f,-12.628f,1.534f,-7.154f,-10.442f,-2.714f,-14.41f,-11.56f,-2.624f,4.884f,-10.492f,
                7.522f,-7.928f,-1.446f,-14.614f,-0.128f,-13.928f,-7.154f,-10.442f,-2.102f,-14.956f,3.048f,-12.276f,
                8.964f,-6.528f,11.53f,-2.224f,13.804f,6.638f,5.966f,10.652f,0.764f,11.586f,-3.884f,11.498f,
                -12.768f,8.784f,-12.628f,1.534f,-11.56f,-2.624f,7.958f,3.892f,4.578f,8.272f,-7.154f,-10.442f,
                -2.102f,-14.956f,3.048f,-12.276f,8.964f,-6.528f,7.958f,3.892f,4.578f,8.272f,0.764f,11.586f,
                -3.884f,11.498f,-12.768f,8.784f,-12.628f,1.534f,-11.56f,-2.624f,1.51f,-8.562f,-4.588f,-8.018f,
                -10.182f,-5.07f,-10.874f,-3.84f,5.208f,7.454f,1.51f,-8.562f,8.964f,-6.528f,8.684f,1.078f,
                7.958f,3.892f,6.098f,6.628f,0.764f,11.586f,-3.884f,11.498f,-12.768f,8.784f,-12.628f,1.534f,
                -10.534f,-4.882f,-4.588f,-8.018f,-7.788f,5.182f,-9.81f,0.088f,5.208f,7.454f,8.812f,-2.408f,
                1.51f,-8.562f,8.964f,-6.528f,9.006f,-3.836f,7.958f,3.892f,4.578f,8.272f,0.764f,11.586f,
                -7.788f,5.182f,-9.81f,0.088f,-10.534f,-4.882f,-4.588f,-8.018f,3.156f,-8.112f,-0.41f,-8.39f,
                -3.788f,-8.09f,0.342f,6.194f,3.682f,-8.072f,8.964f,-6.528f,7.958f,3.892f,0.342f,6.194f,
                -7.788f,5.182f,-9.81f,0.088f,-10.534f,-4.882f,-2.766f,-8.574f,6.63f,0.1f,2.706f,-5.516f,
                -0.954f,-8.432f,4.688f,-3.224f,-3.186f,-8.374f,-2.484f,-8.552f,-9.538f,0.772f,-9.94f,-0.804f,
                -10.354f,-2.436f,-10.534f,-4.882f,-4.588f,-8.018f,-1.438f,-8.818f,2.706f,-5.516f,4.688f,-3.224f,
                6.63f,0.1f,7.958f,3.892f,4.438f,5.438f,0.342f,6.194f,-3.27f,6.104f,-7.788f,5.182f,
                -9.166f,2.236f,-4.81f,-4.37f,-6.45f,-0.822f,-4.81f,-4.37f,-1.438f,-8.818f,2.706f,-5.516f,
                4.688f,-3.224f,6.63f,0.1f,7.958f,3.892f,4.438f,5.438f,0.342f,6.194f,-3.27f,6.104f,
                -7.788f,5.182f,-6.45f,-0.822f,0.11f,4.87f,3.078f,-0.578f,0.664f,-3.214f,-4.9f,-2.212f,
                -1.49f,-2.524f,-0.634f,-1.49f,-0.282f,-2.446f,2.154f,0.334f,1.148f,0.644f,1.74f,2.368f,
                -2.032f,2.636f,-1.852f,1.022f,-3.108f,0.9f,-4.176f,0.078f,-1.79f,3.224f,-2.082f,-2.78f,
                1.56f,3.024f,3.774f,-2.992f,3.774f,-2.992f,3.078f,-0.578f,2.154f,0.334f,1.148f,0.644f,
                1.74f,2.368f,1.56f,3.024f,0.11f,4.87f,-1.79f,3.224f,-2.032f,2.636f,-1.852f,1.022f,
                -3.108f,0.9f,-4.176f,0.078f,-4.9f,-2.212f,-2.082f,-2.78f,-1.49f,-2.524f,-0.634f,-1.49f,
                -0.282f,-2.446f,0.664f,-3.214f,0.376f,-2.98f,1.308f,-3.168f,0.03f,-2.698f,-2.54f,0.956f,
                -3.372f,0.696f,-0.232f,0.522f,0.09f,0.134f,-0.916f,0.312f,3.078f,-0.578f,2.154f,0.334f,
                1.148f,0.644f,0.09f,0.134f,-0.232f,0.522f,-0.916f,0.312f,-1.852f,1.022f,-2.466f,0.978f,
                -3.712f,0.59f,-4.176f,0.078f,-4.9f,-2.212f,-2.082f,-2.78f,-1.49f,-2.524f,-0.634f,-1.49f,
                0.16f,-2.936f,1.812f,-3.27f,3.774f,-2.992f,0f,-0.3f,-0.534f,-0.534f,-1.222f,-2.2f,
                -3.376f,0.694f,-0.332f,0.492f,-2.082f,-2.78f,-1.026f,-2.068f,-0.634f,-1.49f,-0.534f,-0.534f,
                0f,-0.3f,0.09f,0.134f,-0.422f,0.568f,-0.916f,0.312f,-1.852f,1.022f,-3.108f,0.9f,
                -4.176f,0.078f,-4.9f,-2.212f,151.148f,32.836f,139.218f,54.096f,127.056f,65.706f,109.586f,76.424f,
                99.626f,78.894f,89.146f,78.49f,91.594f,66.45f,48.62f,68.958f,47.43f,66.63f,44.83f,65.468f,
                42.17f,66.482f,41.062f,69.398f,33.228f,69.852f,17.534f,74.812f,4.878f,82.128f,2.706f,80.76f,
                -18.098f,93.348f,-21.538f,98.118f,-45.31f,89.79f,-63.336f,80.072f,-84.954f,71.076f,-93.66f,66.748f,
                -93.468f,63.882f,-95.356f,61.75f,-98.198f,61.576f,-100.578f,63.304f,-101.424f,62.884f,-101.29f,59.79f,
                -103.322f,57.796f,-106.168f,57.824f,-108.592f,59.89f,-115.848f,57.354f,-119.772f,59.968f,-127.106f,59.678f,
                -132.468f,57.276f,-148.834f,33.614f,-155.222f,36.972f,-163.602f,25.008f,-157.044f,22.34f,-164.87f,4.66f,
                -167.888f,-4.848f,-170.212f,-24.13f,-167.656f,-43.288f,-164.396f,-52.55f,-157.074f,-67.974f,-148.412f,-83.084f,
                -134.076f,-95.738f,-121.482f,-102.266f,-129.51f,-81.95f,-132.176f,-72.466f,-135.646f,-50.56f,-136.74f,-31.986f,
                -133.43f,-8.172f,-130.906f,1.97f,-126.07f,17.846f,-125.116f,17.744f,-120.208f,27.884f,-130.642f,35.218f,
                -133.016f,37.924f,-134.418f,41.684f,-134.264f,45.706f,-132.59f,49.346f,-129.616f,52.076f,-125.86f,53.446f,
                -121.842f,53.266f,-117.826f,51.316f,-102.596f,40.174f,-100.104f,37.376f,-98.63f,33.17f,-99.72f,27.252f,
                -104.382f,22.864f,-109.326f,16.026f,-101.02f,15.122f,-113.242f,-18.38f,-97.892f,-19.96f,-112.67f,-43.988f,
                -94.894f,-44.512f,-98.818f,-48.07f,-98.174f,-49.804f,-87.982f,-44.544f,-76.586f,-43.166f,-60.006f,-44.478f,
                -46.556f,-51.494f,-41.416f,-64.95f,-34.194f,-52.774f,-13.54f,-66.85f,-5.362f,-73.89f,0.744f,-83.574f,
                8.35f,-68.718f,-7.676f,-57.676f,17.052f,-16.758f,43.448f,-15.444f,65.53f,-62.714f,81.866f,-34.604f,
                91.404f,-34.084f,95.316f,-31.334f,98.078f,-30.654f,97.892f,-28.666f,88.324f,-22.906f,90.77f,-18.392f,
                100.24f,-17.518f,102.488f,-15.336f,96.954f,-1.23f,97.778f,2.82f,100.414f,3.898f,103.038f,2.796f,
                104.026f,1.132f,112.116f,0.912f,112.218f,-16.726f,113.92f,-20.162f,113.97f,-22.888f,111.104f,-37.07f,
                102.106f,-64.116f,92.962f,-81.594f,75.308f,-104.09f,92.178f,-102.578f,108.586f,-98.742f,124.892f,-89.634f,
                134.848f,-81.716f,138.71f,-76.738f,143.34f,-74.124f,158.15f,-53.53f,165.564f,-29.778f,163.502f,-7.584f,
                159.478f,11.694f,156.048f,12.692f,155.014f,15.344f,155.456f,16.946f,153.052f,19.04f,153.054f,21.888f,
                155.02f,23.864f,70.002f,-24.458f,41.954f,23.31f,97.348f,23.732f,-85.116f,-11.24f,-55.342f,35.466f,
                -29.782f,-13.696f,
            };

        }
    }
}
