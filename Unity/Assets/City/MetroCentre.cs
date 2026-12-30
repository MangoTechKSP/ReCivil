using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void MetroCentre(){
            var model=new XujiahuiMetro(m,origin,yaw,glass,far);
            if(l.Id=="SHMetroTower")model.Tower();
            else model.Mall();
        }
        // Reuse the outline for road clipping, scatter and stock-building
        // replacement. Centimetres east/north, clockwise, including the canopy
        // supports. The separate office block has its own rotated reservation.
        internal static SurveyMark MetroStreet(Mark mark){
            if(mark.Id=="SHMetroCity")return XujiahuiMetro.Plot;
            return mark.Id=="SHMetroTower"?XujiahuiMetro.OfficePlot:null;
        }
        // Local XY in the site plan means east and north after rotation.
        // The arcade behind the crystal and the separate office court are
        // left open. Do not clear the entire district under a bounding disk.
        sealed class XujiahuiMetro:Form {
            const int Garnet=0x9c473d,Terracotta=0xc26854,Tile=0x923d35,Vein=0x653739,
                      Frame=0x314654,Shadow=0x242d3b,Mirror=0x305578,Nickel=0xa0aaad,
                      Cream=0xe0dbc8,Brass=0xe0ae65,Slate=0x4d5d65;
            const float Pi=Mathf.PI;
            static readonly Vector3 Up=Vector3.up;
            static readonly Vector2[] Boundary={
                new Vector2(-9,42),new Vector2(-9,-2),new Vector2(-19,-11),new Vector2(-62,-4),
                new Vector2(-75,7),new Vector2(-85,9),new Vector2(-112,-16),new Vector2(-103,-25),
                new Vector2(-31,-39),new Vector2(1,-43),new Vector2(5,-49),new Vector2(28,-52),
                new Vector2(33,-59),new Vector2(41,-61),new Vector2(42,-19),new Vector2(45,42),
                new Vector2(39,42),new Vector2(39,26),new Vector2(-3,26),new Vector2(-3,42)
            };
            static readonly int[] Cap={
                0,19,18,17,16,15,17,15,14,18,17,14,18,14,13,18,13,12,
                18,12,11,18,11,10,0,18,10,0,10,9,9,8,7,9,7,6,
                9,6,5,5,4,3,9,5,3,9,3,2,9,2,1,0,9,1
            };
            internal static readonly SurveyMark Plot=new SurveyMark(
                "SHMetroCity","Metro City, Xujiahui","Shanghai",31.194920,121.435120,116,46.95f,
                7,Skin.Brick,Garnet,0,0,8,new short[]{
                    847,7533,4587,455,6601,-3233,5808,-3460,
                    5025,-3103,2883,-3994,2237,-3674,-735,-4927,
                    -7670,-7315,-8899,-6986,-7811,-3471,-6845,-3144,
                    -5169,-3446,-1095,-1903,-679,-623,-3829,4833
                },new int[]{
                    15,0,1,15,1,2,15,2,3,15,3,4,15,4,5,
                    15,5,6,6,7,8,6,8,9,6,9,10,10,11,12,
                    6,10,12,6,12,13,6,13,14,15,6,14
                });
            // The separate office frontage clips the unbridged west footway.
            // Keep the narrow court between these two reservations open.
            internal static readonly SurveyMark OfficePlot=new SurveyMark(
                "SHMetroTower","Metro Tower, Xujiahui","Shanghai",31.194863891,121.435909732,28,104.5f,
                26,Skin.Office,Garnet,0,0,8,new short[]{
                    -580,-2432,-2401,710,-1542,1500,-525,2087,
                    580,2432,2401,-710,1542,-1500,525,-2087
                },new int[]{0,1,2,0,2,3,0,3,4,0,4,5,0,5,6,0,6,7});
            readonly Batch clear;
            readonly bool detail;
            public XujiahuiMetro(Batch b,Vector3 pos,float a,Batch glass,bool far):base(b,pos,a){
                clear=glass;detail=!far;
            }

            void Glow(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,byte gain){
                Quad(a,b,c,d,tint,5);
                for(int j=m.V.Count-4;j<m.V.Count;j++)m.SetLamp(j,gain);
            }
            void Suite(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int kind,int offset,int count,int floor){
                m.Face(World(a),World(b),World(c),World(d),tint,kind,1.65f*count,3.9f,3.9f*floor,1.65f*offset);
            }
            static Vector3 Point(Vector2 p,float y){return V(p.x,y,p.y);}

            // Staggered triangular glass courses. One upper and one lower fan
            // close the poles without stacked zero-area quads. The LED backplane
            // and the weather skin are separate so a blackout leaves dark glass.
            static readonly Vector3 Centre=V(18,26.35f,47);
            const float R=20.6f;
            static Vector3 Crystal(float polar,float a){
                float c=Mathf.Cos(polar);
                return V(c*Mathf.Sin(a),Mathf.Sin(polar),c*Mathf.Cos(a));
            }
            void Pixel(Vector3 a,Vector3 b,Vector3 c){
                var mid=(a+b+c).normalized;
                float u=Mathf.Atan2(mid.x,mid.z);
                float v=mid.y-.15f*Mathf.Sin(3*u+mid.y*2)-.095f*Mathf.Cos(5*u-mid.y);
                // A static, original blue-hour ribbon. No movie, second atlas
                // or per-frame LED draw calls. Daylight uses the outer glass.
                int tone=v<-.63f?0x224859:v<-.36f?0x286878:v<-.29f?0x5da49e:
                         v<-.15f?0x336d84:v<.13f?0x34569a:v<.24f?0x596297:
                         v<.38f?0x9f688a:v<.46f?0xc79983:v<.49f?0xf4d2a2:
                         v<.62f?0x8d738c:0x526895;
                byte gain=(byte)(141+36*Mathf.Sin(u*4+mid.y*5)+29*Mathf.Cos(u*2-mid.y*6));
                // Match the transmission of the separate near glass and frame.
                // Six simulated gains at equal exposure gave the closest fit at 70%.
                if(!detail)gain=(byte)Mathf.RoundToInt(gain*.70f);
                Vector3 p=Centre+a*(R-.095f),q=Centre+b*(R-.095f),r=Centre+c*(R-.095f);
                if(detail){
                    var center=(p+q+r)/3;
                    var f=Vector3.Lerp(p,center,.048f);var g=Vector3.Lerp(q,center,.048f);var h=Vector3.Lerp(r,center,.048f);
                    Quad(p,q,g,f,Frame,41);Quad(q,r,h,g,Frame,41);Quad(r,p,f,h,Frame,41);
                    p=f;q=g;r=h;
                    if(clear!=null)clear.Tri(World(Centre+R*a),World(Centre+R*b),World(Centre+R*c),0x6f9eaa,18);
                }
                m.Tri(World(p),World(q),World(r),tone,5);
                for(int i=m.V.Count-3;i<m.V.Count;i++)m.SetLamp(i,gain);
            }
            void Globe(){
                int slices=detail?72:48,rows=detail?28:18;
                float da=2*Pi/slices;
                for(int j=0;j<rows;j++)for(int i=0;i<slices;i++){
                    float lo=Pi*(j/(float)rows-.5f),hi=Pi*((j+1f)/rows-.5f);
                    float s=da*(i+.5f*(j&1)),t=da*(i+.5f*((j+1)&1));
                    var a=Crystal(lo,s);var b=Crystal(lo,s+da);
                    var c=Crystal(hi,t+da);var d=Crystal(hi,t);
                    if(j==0)Pixel(-Up,c,d);
                    else if(j==rows-1)Pixel(a,b,Up);
                    else if((j&1)==0){Pixel(a,b,d);Pixel(b,c,d);}
                    else{Pixel(a,b,c);Pixel(a,c,d);}
                    if(detail && (j==10 || j==14 || j==19)){
                        // Stainless maintenance seams, distinct from pixel gaps.
                        var p=Centre+a*(R+.045f);var q=Centre+b*(R+.045f);
                        Quad(p-Up*.061f,q-Up*.061f,q+Up*.061f,p+Up*.061f,Nickel,41);
                    }
                }
                Drum(8,.093f,.088f,46.82f,46.95f,Nickel,41,18,47);
                // This joint is covered by the next course and the apron slab.
                Loft(Ring(48,13.56f,5.68f,0,1,18,47),Ring(48,13.2f,7.35f,0,1,18,47),Shadow,41,false);
                Drum(48,13.2f,12.8f,7.35f,8.12f,Slate,41,18,47);
                Drum(48,12.78f,12.66f,8.12f,8.28f,Brass,5,18,47);
                Drum(48,12.65f,11.52f,8.28f,9.34f,Shadow,41,18,47);
            }

            const float Roof=35.75f;
            void Elevation(int edge){
                // Boundary is counter-clockwise on the map. Reverse each
                // walking edge to put the glass normal on the public side.
                var a=Point(Boundary[(edge+1)%Boundary.Length],0);
                var b=Point(Boundary[edge],0);
                var n=Vector3.Cross(b-a,Up).normalized;
                float width=(b-a).magnitude;
                int count=Mathf.Max(1,Mathf.RoundToInt(width/3.92f));
                bool service=edge>=7 && edge<=13;
                Quad(a-Up*4,b-Up*4,b,a,Slate);
                for(int k=0;k<7;k++){
                    float y=k*5.05f,h=y+5.05f;
                    bool view=k==0 || k==1 || k==4 || (edge<7 && k==5);
                    bool plant=service && (k==5 || k==6);
                    int tone=service?0x925049:k==6?Cream:Garnet;
                    int pieces=detail?count:1;
                    for(int j=0;j<pieces;j++){
                        var p=Vector3.Lerp(a,b,(float)j/pieces);
                        var q=Vector3.Lerp(a,b,(float)(j+1)/pieces);
                        var l=p+Up*y;var r=q+Up*y;
                        if(view){
                            float span=k==0?4.15f:3.26f;
                            Suite(l,r,r+Up*span,l+Up*span,Mirror,47,edge*72+(detail?j*2:0),detail?2:count*2,k);
                            Quad(l+Up*span,r+Up*span,q+Up*h,p+Up*h,k==0?Shadow:tone,41);
                            if(detail){
                                var t=(q-p).normalized*.052f;
                                var w=(l+r)*.5f+n*.052f;
                                Quad(w-t,w+t,w+t+Up*span,w-t+Up*span,Nickel,41);
                                if(k==0){
                                    var u=l+n*.07f+Up*3.17f;var v=r+n*.07f+Up*3.17f;
                                    Glow(u,v,v+Up*.084f,u+Up*.084f,Brass,141);
                                }
                            }
                        }else{
                            Quad(l,r,q+Up*h,p+Up*h,plant?Frame:tone,plant?40:41);
                            if(detail && !plant){
                                var u=l+n*.039f;var v=r+n*.039f;
                                for(int band=1;band<3;band++){
                                    var rise=Up*(band*1.682f);
                                    Quad(u+rise,v+rise,v+rise+Up*.032f,u+rise+Up*.032f,Vein,41);
                                }
                            }
                        }
                        if(detail){
                            var t=(q-p).normalized*.055f;
                            Quad(l+n*.08f,l+n*.08f+t,p+n*.08f+t+Up*h,p+n*.08f+Up*h,view?Nickel:Vein,41);
                        }
                    }
                    var e=a+Up*(h-.15f);var f=b+Up*(h-.15f);
                    var reach=n*(k<2?.36f:.114f);
                    Quad(e+reach,f+reach,f+reach+Up*.15f,e+reach+Up*.15f,k<2?Nickel:Vein,41);
                    if(detail){
                        Quad(e+Up*.15f+reach,f+Up*.15f+reach,f+Up*.15f,e+Up*.15f,Terracotta,41);
                        Quad(e,f,f+reach,e+reach,Shadow,41);
                    }
                }
                Quad(a+Up*35.35f,b+Up*35.35f,b+Up*Roof,a+Up*Roof,Nickel,41);
                Beam(a+Up*Roof,b+Up*Roof,.146f,Nickel,41,4);
            }
            void Forecourt(){
                // The lower retail apron supports the globe. Split the two
                // stepped flanks at the open service court behind the mall.
                Box(54,24,-3.5f,6.8f,Shadow,41,18,38);
                Box(54.8f,24.4f,6.8f,7.35f,Cream,41,18,38);
                for(int i=0;i<16;i++){
                    float x=-9+i*3.375f;
                    var a=V(x,.16f,50.04f);var b=a+Vector3.right*3.375f;
                    Suite(a,b,b+Up*6.29f,a+Up*6.29f,Mirror,47,2*i,2,0);
                    Box(.135f,.2f,0,6.67f,Nickel,41,x,50.11f);
                    if(detail){
                        Box(3.365f,.11f,3.1f,3.24f,Frame,41,x+1.68f,50.14f);
                        Box(.066f,.12f,.15f,6.45f,Frame,41,x+1.69f,50.11f);
                    }
                }
                // Triangular soffit and hovering canopy, an alternating brass
                // and pale-metal folded plate beside the passenger drop-off.
                // Keep the complete folded edge behind the mapped footbridge.
                // Its western approach passes 63.19 m north in this local frame.
                const float lip=62.36f;
                Box(58.4f,lip-.06f-49.8f,5.34f,5.76f,Slate,41,18,(lip-.06f+49.8f)*.5f);
                Box(58.46f,.22f,5.65f,5.95f,0x768351,41,18,lip-.11f);
                int bays=detail?18:6;
                for(int j=0;j<bays;j++){
                    float x=-11.2f+j*58.4f/bays;
                    float width=58.4f/bays;
                    var p=V(x,4.92f,lip);var q=p+Vector3.right*width;
                    var r=q+Up*.72f;var t=p+Up*.72f;
                    m.Tri(World(p),World(q),World(j%2==0?r:t),j%2==0?Brass:Cream,41);
                    m.Tri(World(r),World(t),World(j%2==0?p:q),j%2==0?Nickel:0xb39065,41);
                    if(detail){
                        var a=p-Vector3.forward*.06f;var b=q-Vector3.forward*.06f;
                        Quad(b,a,a-Vector3.forward*12.15f,b-Vector3.forward*12.15f,j%2==0?Cream:Nickel,41);
                        Box(width-.055f,.1f,4.87f,4.92f,0xf6d9a7,5,x+width*.5f,lip-.22f);
                    }
                }
                for(int k=0;k<18;k++){
                    float x=-9.2f+k*3.18f;
                    Box(2.72f,.19f,4.76f,4.83f,0xffe8b7,5,x,lip-.51f);
                    if(detail)for(int row=0;row<3;row++){
                        float z=52.6f+4.1f*row;
                        Drum(8,.136f,.136f,4.79f,4.91f,0xffecc7,5,x,z);
                    }
                }
                for(int col=0;col<=6;col++)Drum(detail?12:6,.23f,.29f,-1,4.98f,Nickel,41,-9+9*col,60.74f);
                for(int dir=-1;dir<=1;dir+=2){
                    float x=18+24*dir;
                    for(int k=0;k<3;k++){
                        float y=7.36f+k*3.65f;
                        float end=56-4.2f*k;
                        Box(6.35f,end-41.8f,y,y+3.31f,k==1?Mirror:Garnet,41,x,(41.8f+end)*.5f);
                        Box(6.78f,end-41.4f,y+3.31f,y+3.64f,Cream,41,x,(42+end)*.5f);
                        Box(6.54f,.1f,y+3.195f,y+3.29f,0xf5bf84,5,x,end+.05f);
                        if(detail)for(int rib=0;rib<6;rib++){
                            Box(.037f,.067f,y+.08f,y+3.17f,Frame,41,x-2.54f+1.016f*rib,end+.024f);
                        }
                    }
                    Box(6.65f,1.21f,18.34f,39.3f,Terracotta,41,x,41.74f);
                    Box(4.41f,.28f,20,38.65f,Cream,41,x,42.48f);
                    // The angular enamel crest is mounted on a cream sign box.
                    for(int side=-1;side<=1;side+=2){
                        var a=V(x,38.11f,42.86f);var b=V(x+side*1.75f,36.37f,42.86f);
                        Beam(a,b,.186f,0xb82e29,5,4);
                        Beam(b,a-Up*3.48f,.186f,0xb82e29,5,4);
                    }
                    Beam(V(x-1.25f,35.66f,42.95f),V(x-.64f,36.86f,42.95f),.111f,0xb82e29,5,4);
                    Beam(V(x-.64f,36.86f,42.95f),V(x,36.04f,42.95f),.111f,0xb82e29,5,4);
                    Beam(V(x,36.04f,42.95f),V(x+.64f,36.86f,42.95f),.111f,0xb82e29,5,4);
                    Beam(V(x+.64f,36.86f,42.95f),V(x+1.25f,35.66f,42.95f),.111f,0xb82e29,5,4);
                    Lettering(x,dir>0);
                }
            }
            void Lettering(float x,bool han){
                // Inlaid vertical signs. Coordinates run across the enamel
                // face and down from the top edge, in local design units.
                float y=33.7f;
                float scale=han?.303f:.248f;
                void Stroke(params int[] line){
                    for(int k=2;k<line.Length;k+=2){
                        Vector3 At(int j)=>V(x+(5-line[j])*scale,y-line[j+1]*scale,42.79f);
                        var a=At(k-2);var b=At(k);
                        if(detail)Beam(a,b,han?.112f:.132f,0xc8362c,5,5);
                        else{
                            var t=Vector3.Cross(Vector3.forward,b-a).normalized*.145f;
                            Glow(a-t,b-t,b+t,a+t,0xc8362c,171);
                        }
                    }
                }
                if(han){
                    Stroke(2,0,3,2);Stroke(8,0,7,2);
                    Stroke(1,2,9,2);Stroke(2,4,8,4);Stroke(0,6,10,6);
                    Stroke(5,2,5,6,4,8,1,10);Stroke(6,6,7,8,10,10);
                    y-=4.19f;
                    Stroke(1,0,9,0,9,4,1,4,1,0);Stroke(4,0,4,4);Stroke(6,0,6,4);
                    Stroke(4,4,3,6,0,8);Stroke(3,6,9,6,7,8,3,10);
                    Stroke(3,7,5,9);
                    y-=4.19f;
                    Stroke(2,2,2,8);Stroke(0,4,3,4);Stroke(0,9,3,8);
                    Stroke(3,10,4,7,4,3,10,3);Stroke(4,5,6,5,6,8,5,8);
                    Stroke(7,0,7,4,8,8,9,10,10,9);Stroke(10,5,9,7,6,10);
                    Stroke(9,0,10,1);
                }else{
                    // METRO runs up the side of the office court.
                    Stroke(1,8,1,0,5,5,9,0,9,8);y-=2.62f;
                    Stroke(9,0,1,0,1,8,9,8);Stroke(1,4,7,4);y-=2.62f;
                    Stroke(1,0,9,0);Stroke(5,0,5,8);y-=2.62f;
                    Stroke(1,8,1,0,7,0,9,2,7,4,1,4);Stroke(5,4,9,8);y-=2.62f;
                    Stroke(3,0,7,0,9,2,9,6,7,8,3,8,1,6,1,2,3,0);
                }
            }
            void Pitch(){
                // Recess the roof court behind the west return. The parapet,
                // four light masts and net posts remain visible from above.
                var saved=origin;float angle=yaw;
                origin=World(V(-50,Roof+.018f,-21.48f));
                yaw=angle-10*Mathf.Deg2Rad;
                Box(48,22,0,.16f,0x3d7453,41);
                Box(.103f,20,.16f,.19f,Cream,41);
                for(int s=-1;s<=1;s+=2){
                    Box(46,.13f,.16f,.19f,Cream,41,0,10*s);
                    Box(.13f,20,.16f,.19f,Cream,41,s*23);
                    Box(48,.12f,0,.88f,Frame,41,0,11*s);
                    Box(.12f,22,0,.88f,Frame,41,s*24);
                    if(!detail)continue;
                    for(int j=0;j<=12;j++){
                        float x=-24+4*j;
                        Box(.076f,.076f,.86f,4.24f,Nickel,41,x,10.97f*s);
                    }
                    Box(48,.058f,4.2f,4.26f,Nickel,41,0,s*10.97f);
                    Box(.11f,11.6f,.16f,.19f,Cream,41,s*17);
                    for(int end=-1;end<=1;end+=2){
                        Box(6,.12f,.16f,.19f,Cream,41,end*20,5.8f*s);
                        Box(.09f,.09f,.16f,2.44f,Cream,41,end*23,2.16f*s);
                        Box(.12f,.12f,.16f,7.7f,Nickel,41,end*19,s*10.95f);
                        Box(1.04f,.34f,7.18f,7.79f,Slate,41,end*19,s*10.95f);
                    }
                    Box(.09f,4.42f,2.37f,2.46f,Cream,41,s*23);
                }
                if(detail)for(int j=0;j<32;j++){
                    float a=j*Pi/16,b=(j+1)*Pi/16;
                    Beam(V(3.6f*Mathf.Sin(a),.18f,3.6f*Mathf.Cos(a)),V(3.6f*Mathf.Sin(b),.18f,3.6f*Mathf.Cos(b)),.059f,Cream,41,4);
                }
                origin=saved;yaw=angle;
            }
            public void Mall(){
                for(int i=0;i<Boundary.Length;i++)Elevation(i);
                for(int j=0;j<Cap.Length;j+=3)
                    m.Tri(World(Point(Boundary[Cap[j]],Roof)),World(Point(Boundary[Cap[j+1]],Roof)),
                          World(Point(Boundary[Cap[j+2]],Roof)),Slate,41);
                Pitch();
                Box(13,11,Roof,39.6f,Tile,41,2,-21);
                for(int k=0;k<4;k++){
                    Box(5.4f,7.8f,Roof,37.55f,Nickel,41,10+k*7,-7);
                    for(int j=0;j<2;j++)
                        Drum(detail?16:6,1.48f,1.48f,37.56f,37.82f,Frame,41,10+7*k,-9+4*j);
                }
                Forecourt();Globe();
            }

            static float Bow(float x){
                float a=x/5.52f;
                return Mathf.Max(0,1-a*a)*1.73f;
            }
            // The jambs step inward above the uppermost complete rental
            // floors. The convex middle column and arched lobby stay glazed.
            void Head(int side){
                const float front=18.43f;
                for(int level=0;level<26;level++){
                    float y=level*3.8f,z=y+3.8f;
                    int step=level<21?0:level<22?1:level<23?2:3;
                    float band=level<22?5.52f:level<23?4.1f:level<24?2.1f:.67f;
                    for(int s=-1;s<=1;s+=2){
                        for(int bay=0;bay<4;bay++){
                            float x0=5.52f+bay*2.89f,x1=x0+2.89f;
                            if(bay==0)x0=band;
                            bool blade=bay==0 || bay<3-step;
                            int tint=bay==3?Shadow:blade?0xc36150:0x908a88;
                            float depth=blade?front:17.41f;
                            float a=s>0?x0:-x1,b=s>0?x1:-x0;
                            var p=V(a*side,y,depth*side);var q=V(b*side,y,depth*side);
                            var t=Vector3.right*(side*.58f);
                            // The red rainscreen is washed from the podium
                            // and from the top. Keep the glass independent.
                            void Cladding(Vector3 u,Vector3 v,float high){
                                if(!blade)Quad(u,v,v+Up*high,u+Up*high,tint,41);
                                else{
                                    byte gain=(byte)(18+72*Mathf.Exp(-.35f*level)+66*Mathf.Exp(-.22f*(25-level)));
                                    Glow(u,v,v+Up*high,u+Up*high,tint,gain);
                                }
                            }
                            Cladding(p,q,1.42f);
                            Cladding(p+Up*2.81f,q+Up*2.81f,.99f);
                            var l=p+Up*1.42f;var r=q+Up*1.42f;
                            Cladding(l,l+t,1.39f);
                            Cladding(r-t,r,1.39f);
                            if(bay==3 || (step==3 && bay==0 && level>=24))Quad(l+t,r-t,r-t+Up*1.39f,l+t+Up*1.39f,Mirror,18);
                            else Suite(l+t,r-t,r-t+Up*1.39f,l+t+Up*1.39f,Mirror,3,
                                (side>0?1:63)+(s>0?16+bay:8-bay),1,level);
                            if(detail){
                                var n=Vector3.forward*.036f*side;
                                Quad(p+n,q+n,q+n+Up*.041f,p+n+Up*.041f,Vein,41);
                                Quad(p+n,p+n+t*.071f,p+n+t*.071f+Up*3.8f,p+n+Up*3.8f,Vein,41);
                            }
                            if(bay==Mathf.Max(0,2-step)){
                                var v=V(x1*side*s,y,front*side);
                                var back=v-Vector3.forward*side*1.02f;
                                if(s>0)Quad(v,back,back+Up*3.8f,v+Up*3.8f,Tile,41);
                                else Quad(back,v,v+Up*3.8f,back+Up*3.8f,Tile,41);
                            }
                        }
                    }
                    int panels=detail?12:6;
                    for(int i=0;i<panels;i++){
                        float x=-band+2*band*i/panels,x1=x+2*band/panels;
                        float depth=level>=24?17.41f:front;
                        float lift=level>=22?.65f:1;
                        var a=V(x*side,y,side*(depth+lift*Bow(x*5.52f/band)));
                        var b=V(x1*side,y,side*(depth+lift*Bow(x1*5.52f/band)));
                        var t=Up*(z-y);
                        if(level<6){
                            float crown=15+Mathf.Sqrt(Mathf.Max(0,30.4704f-x*x));
                            float crown1=15+Mathf.Sqrt(Mathf.Max(0,30.4704f-x1*x1));
                            if(y>=Mathf.Max(crown,crown1))Quad(a,b,b+t,a+t,Garnet,41);
                            else Quad(a,b,b+t,a+t,level<3?0x415267:Mirror,18);
                        }else if(level<22){
                            Quad(a,b,b+Up*1.42f,a+Up*1.42f,0x203855,18);
                            Quad(a+Up*2.81f,b+Up*2.81f,b+t,a+t,0x203855,18);
                            Suite(a+Up*1.42f,b+Up*1.42f,b+Up*2.81f,a+Up*2.81f,Mirror,3,28+i*(12/panels),12/panels,level);
                        }else Quad(a,b,b+t,a+t,Mirror,18);
                        if(level==20 || level==21 || level==22 || level==23){
                            var n=Vector3.forward*side*.048f;
                            Glow(a+n,b+n,b+n+Up*.094f,a+n+Up*.094f,0xffce8f,137);
                        }
                    }
                }
                if(detail){
                    for(int i=0;i<24;i++){
                        float a=i*Pi/24,b=(i+1)*Pi/24;
                        var p=V(5.6f*Mathf.Cos(a),15+5.6f*Mathf.Sin(a),side*20.31f);
                        var q=V(5.6f*Mathf.Cos(b),15+5.6f*Mathf.Sin(b),side*20.31f);
                        Beam(p,q,.24f,Frame,41,6);
                        Beam(p+Vector3.forward*.26f*side,q+Vector3.forward*.26f*side,.064f,Brass,5,4);
                    }
                    for(int dir=-1;dir<=1;dir+=2)
                        Box(.49f,.48f,0,15.05f,Slate,41,dir*5.6f,20.28f*side);
                    Box(12.5f,2.23f,5.75f,6.1f,Nickel,41,0,20.65f*side);
                    for(int i=0;i<5;i++)
                        Box(.1f,.15f,0,5.81f,Nickel,41,i*2.15f-4.3f,20.45f*side);
                }
            }
            void LongSide(int side){
                int panels=detail?24:12;
                for(int j=0;j<panels;j++){
                    float a=1-2f*j/panels,b=1-2f*(j+1)/panels;
                    for(int k=0;k<26;k++){
                        float y=3.8f*k;
                        float swell=k>=5 && k<23?1.67f:0;
                        var p=V((17.08f+swell*(1-a*a))*side,y,a*17.41f*side);
                        var q=V((17.08f+swell*(1-b*b))*side,y,b*17.41f*side);
                        int tint=k>=23?0x8293a1:k<5?Tile:0xb59d8d;
                        Quad(p,q,q+Up*1.18f,p+Up*1.18f,tint,41);
                        Quad(p+Up*2.98f,q+Up*2.98f,q+Up*3.8f,p+Up*3.8f,tint,41);
                        if(Mathf.Abs((a+b)/2)>.82f){
                            Quad(p+Up*1.18f,q+Up*1.18f,q+Up*2.98f,p+Up*2.98f,Garnet,41);
                        }else Suite(p+Up*1.18f,q+Up*1.18f,q+Up*2.98f,p+Up*2.98f,Mirror,3,
                                      (side>0?97:131)+j*(24/panels),24/panels,k);
                        if(swell>0 && (k==5 || k==22)){
                            var e=p+Up*(k==5?0:3.8f);var f=q+Up*(k==5?0:3.8f);
                            var r=V(17.04f*side,f.y,f.z);var l=V(17.04f*side,e.y,e.z);
                            if(k==22)Quad(e,f,r,l,Nickel,41);
                            else Quad(l,r,f,e,Slate,41);
                        }
                    }
                }
            }
            public void Tower(){
                Box(34.16f,36,-3.4f,.02f,Slate,41);
                // A recessed backing behind the independent red blades closes
                // narrow stepped returns without interrupting the outer glazing.
                Box(34.04f,34.71f,.02f,98.76f,Frame,41);
                Head(1);Head(-1);
                LongSide(1);LongSide(-1);
                Box(34.24f,34.95f,98.8f,99.17f,Nickel,41);
                for(int side=-1;side<=1;side+=2){
                    Box(5.1f,9,99.17f,101.22f,Slate,41,side*6.77f);
                    Box(1.48f,34,99.17f,100.78f,Terracotta,41,1.07f*side);
                    for(int k=-1;k<=1;k+=2){
                        float x=k*4.23f;
                        Box(6.88f,2.19f,98.78f,101.65f,Terracotta,41,x,17.37f*side);
                        Box(6.96f,2.31f,101.65f,101.78f,Nickel,41,x,17.37f*side);
                    }
                    Drum(detail?12:5,.18f,.064f,99.18f,104.32f,Nickel,41,0,side*14.6f);
                    Drum(detail?8:4,.124f,.124f,104.32f,104.5f,0x71221d,0,0,side*14.6f);
                    m.ObstructionHead(World(V(0,104.41f,side*14.6f)));
                    if(detail)for(int j=-1;j<=1;j++){
                        Drum(16,1.18f,1.18f,101.22f,101.53f,Shadow,41,side*6.77f,j*2.62f);
                        Drum(10,.26f,.26f,101.53f,101.62f,Nickel,41,side*6.77f,j*2.62f);
                    }
                }
            }
        }
    }
}
