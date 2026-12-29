using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Fifth Avenue between East 58th and East 59th. The two structures
        // share the same street frame and datum but have separate damage lots.
        // Survey control from OpenStreetMap ways 156958129, 1262390676,
        // 86216907, 146117223 and 1151271837. ODbL 1.0.
        sealed class FifthAvenue:Form {
            internal static readonly SurveyMark Cube=new SurveyMark(
                "NYApple","Apple Fifth Avenue","New York",40.763842559,-73.972964062,39,10,1,
                Skin.Curtain,0x8cb7be,0,0,6,new short[]{
                    382,3239,3431,1549,2702,234,2177,526,682,-2171,1208,-2462,
                    478,-3779,-2571,-2089
                },new int[]{
                    3,1,2,4,5,6,4,7,0,1,3,0,7,4,6,
                    0,3,4
                });
            internal static readonly SurveyMark Offices=new SurveyMark(
                "NYGM","General Motors Building","New York",40.763571581,-73.972324751,64,215,50,
                Skin.Curtain,0xdbd8cf,0,0,14,new short[]{
                    -3201,3532,-2676,3241,-1949,4553,1005,2915,670,2310,1333,1942,
                    1668,2548,6145,66,3191,-5263,-4903,-776,-4168,550,-4693,841
                },new int[]{
                    4,2,3,5,6,7,5,8,9,10,11,0,2,4,1,
                    8,5,7,10,0,1,10,4,5,5,9,10,4,10,1
                });

            const float Angle=-29*Mathf.Deg2Rad,Deck=.815f,Floor=-6.28f;
            const float Unit=3.048f,Half=Unit*1.5f,Top=9.959f;
            const int Onyx=0x202934,Shadow=0x34404b,Zinc=0x687783,Chrome=0xacbdc6,
                Frost=0xa8d3dc,Polish=0x768997,Edge=0x458992,Brass=0xc9a06a,
                Paving=0xa7a9a8,Travertine=0xdfd6c8,Marble=0xdad8d1,Vein=0xbab8b4,
                Warm=0xffdb9e,Porcelain=0xefefed,Oak=0xcb965d,Sky=0xecfaff;
            static readonly Vector3 Up=Vector3.up;
            readonly bool store,detail;
            readonly Batch clear;
            internal FifthAvenue(Batch target,Vector3 position,Batch glazing,bool far,SurveyMark site)
                :base(target,position,Angle){
                store=site==Cube;detail=!far;clear=glazing;
                // X runs east, away from Fifth Avenue. Z runs up the avenue.
                if(!store)origin-=Rotate(V(61.7f,0,-.25f),Angle);
            }
            internal void Build(){
                float saved=m.Seed;
                try{
                    if(store){
                        m.Seed=767;
                        Square();
                        Pavilion();
                        if(detail)Showroom();
                    }else Tower();
                }finally{m.Seed=saved;}
            }
            static Vector3 P(float x,float z)=>V(x,0,z);
            static Vector3 At(Vector3 p,float y)=>V(p.x,y,p.z);
            void Tint(int first,byte gain){
                for(int i=first;i<m.V.Count;i++)m.SetLamp(i,gain);
            }
            void Lamp(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tone,byte gain){
                int first=m.V.Count;
                Quad(a,b,c,d,tone,5);
                Tint(first,gain);
            }
            // Interpolate the spill on the actual receiving surface. This uses
            // the same circuit as the lights, including after a power failure.
            void Wash(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tone,byte start,byte end){
                int first=m.V.Count;
                Quad(a,b,c,d,tone,5);
                m.SetLamp(first,start);m.SetLamp(first+1,start);
                m.SetLamp(first+2,end);m.SetLamp(first+3,end);
            }
            void Ground(float x0,float x1,float z0,float z1,float y,int tone,byte gain){
                Lamp(V(x0,y,z0),V(x0,y,z1),V(x1,y,z1),V(x1,y,z0),tone,gain);
            }
            void Band(Vector3 a,Vector3 b,float lo,float hi,int tone,int kind=0){
                Quad(At(a,lo),At(b,lo),At(b,hi),At(a,hi),tone,kind);
            }
            void Light(Vector3 a,Vector3 b,float lo,float hi,int tone,byte gain){
                Lamp(At(a,lo),At(b,lo),At(b,hi),At(a,hi),tone,gain);
            }
            void Flat(float x0,float x1,float z0,float z1,float y,int colour,int kind=0){
                Quad(V(x0,y,z0),V(x0,y,z1),V(x1,y,z1),V(x1,y,z0),colour,kind);
            }
            // Use a single reflection sample across each small machined facet.
            // Default mullion coordinates would draw a grid across the recliners.
            void Reflect(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tone){
                m.Face(World(a),World(b),World(c),World(d),tone,18,.44f,.44f,.36f,.36f);
            }
            void Pane(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tone,bool inside=false){
                if(clear==null){Reflect(a,b,c,d,tone);return;}
                clear.Face(World(a),World(b),World(c),World(d),tone,18,3);
                if(inside)clear.Face(World(b),World(a),World(d),World(c),tone,18,3);
            }
            void Sheet(Vector3 a,Vector3 b,float lo,float hi,int tone,bool inside=false){
                Pane(At(a,lo),At(b,lo),At(b,hi),At(a,hi),tone,inside);
            }
            void Disc(float x,float z,float y,float radius,int count,int tint,byte light=0){
                var p=V(x,y,z);
                int first=m.V.Count;
                for(int j=0;j<count;j++){
                    float a=-2*Mathf.PI*j/count,b=-2*Mathf.PI*(j+1)/count;
                    m.Tri(World(p),World(p+Polar(radius,0,a)),World(p+Polar(radius,0,b)),tint,light>0?5:0);
                }
                if(light>0)Tint(first,light);
            }
            // A closed lathe profile, ordered from the underside to the crown.
            void Turn(float x,float z,float r0,float y0,float r1,float y1,int count,int tint,int kind=0,byte gain=0){
                var p=P(x,z);
                float step=-2*Mathf.PI/count;int first=m.V.Count;
                for(int j=0;j<count;j++){
                    float a=step*j,b=step*(j+1);
                    var v=p+Polar(r0,y0,a);var w=p+Polar(r0,y0,b);
                    var q=p+Polar(r1,y1,b);var t=p+Polar(r1,y1,a);
                    if(kind==18)Reflect(v,w,q,t,tint);
                    else Quad(v,w,q,t,tint,kind);
                }
                if(gain>0)Tint(first,gain);
            }

            // Fifteen main panels, three per elevation and three over the roof.
            // The west centre panel stops at the two pivoting entrance leaves.
            void Pavilion(){
                var rim=Rect(Half*2,Half*2,0);
                const float door=Deck+3.04f;
                for(int i=0;i<4;i++){
                    var a=rim[i];var b=rim[(i+1)%4];
                    var axis=(b-a).normalized;
                    var n=Vector3.Cross(axis,Up);
                    for(int j=0;j<3;j++){
                        var p=a+axis*(Unit*j);var q=a+axis*(Unit*(j+1));
                        bool entry=i==3 && j==1;
                        Sheet(p,q,entry?door:Deck,Top,detail?Frost:0x779499,true);
                        if(!entry)Band(p+n*.013f,q+n*.013f,Deck,Deck+.047f,Shadow);
                        if(j!=0){
                            var t=p-n*.35f;
                            if(detail){
                                Sheet(t,p,Deck+.04f,Top-.01f,0x9fcfd6,true);
                                Beam(At(t,Deck),At(t,Top),.012f,Edge,0,4);
                                for(int k=0;k<4;k++){
                                    var y=Deck+1.46f+2.1f*k;
                                    Beam(At(p+n*.029f,y),At(p-n*.066f,y),.039f,Zinc,41,6);
                                    Beam(At(t,y-.064f),At(t,y+.064f),.023f,Chrome,41,4);
                                }
                            }
                            Beam(At(p,Deck),At(p,Top),.015f,Shadow,0,4);
                        }
                    }
                    Beam(At(a,Deck),At(a,Top),.023f,Shadow,0,4);
                    Band(a+n*.01f,b+n*.01f,Top-.035f,10,Onyx);
                    if(detail){
                        Beam(At(a,Top-.09f),At(b,Top-.09f),.025f,Edge,0,4);
                        // The stainless sill picks up a narrow line of light
                        // above the atrium. Keep the two entrance leaves clear.
                        for(int j=0;j<3;j++){
                            if(i==3 && j==1)continue;
                            var p=a+axis*(Unit*j+.063f);var q=a+axis*(Unit*(j+1)-.063f);
                            Light(p+n*.022f,q+n*.022f,Deck+.013f,Deck+.037f,Sky,115);
                        }
                    }
                }
                for(int j=-1;j<=1;j++){
                    float z=Unit*j,h=Unit*.5f;
                    Pane(V(-Half,Top,z-h),V(-Half,Top,z+h),V(Half,Top,z+h),V(Half,Top,z-h),detail?Frost:0x83a6af,true);
                    if(!detail || j==1)continue;
                    float edge=z+h;
                    Sheet(P(-Half,edge),P(Half,edge),Top-.38f,Top,0x99c8d4,true);
                    Beam(V(-Half,Top-.38f,edge),V(Half,Top-.38f,edge),.016f,Edge,0,4);
                }
                for(int sign=-1;sign<=1;sign+=2){
                    var inner=P(-Half-.075f,sign*.01f);var outer=P(-Half,sign*1.51f);
                    if(sign<0)Sheet(outer,inner,Deck,door,Frost,true);
                    else Sheet(inner,outer,Deck,door,Frost,true);
                    var strike=inner+P(-.02f,.14f*sign);
                    Beam(At(inner,Deck+.015f),At(inner,door),.017f,Zinc,41,4);
                    if(!detail)continue;
                    Beam(At(strike,Deck+.67f),At(strike,Deck+1.64f),.022f,Chrome,41,6);
                    for(int i=0;i<2;i++){
                        float y=Deck+.72f+.87f*i;
                        Beam(At(strike,y),At(strike+Vector3.right*.115f,y),.019f,Zinc,41,5);
                    }
                    for(int i=0;i<3;i++)Box(.103f,.069f,Deck+.3f+1.16f*i,Deck+.49f+1.16f*i,Zinc,41,-Half,1.49f*sign);
                }
                Box(.14f,3.13f,door-.042f,door+.041f,Edge,41,-Half);
                // Fine tension rods hold the illuminated emblem well inside the west glass.
                if(detail){
                    for(int i=-1;i<=1;i+=2)
                        Beam(V(-.56f,6.88f,.36f*i),V(-.56f,Top,.36f*i),.008f,Shadow,0,4);
                    Stair();
                }else{
                    // Retain a hint of the mirrored lift and the lit opening
                    // when the distant pass has no separate clear batch.
                    var a=P(-Half-.086f,-1.48f);var b=P(-Half-.086f,1.48f);
                    Wash(At(a,Deck),At(b,Deck),At(b,door),At(a,door),Chrome,107,24);
                    Light(P(-Half-.091f,-1.38f),P(-Half-.091f,1.38f),door-.14f,door-.116f,Warm,126);
                }
                Badge();
            }
            void Badge(){
                BadgePart(new float[]{
                    -0.0062f,0.5104f,0.0373f,0.5277f,0.0839f,0.5493f,0.137f,0.5726f,0.2f,0.595f,
                    0.3073f,0.6187f,0.4222f,0.6145f,0.5406f,0.5771f,0.6579f,0.5013f,0.77f,0.382f,
                    0.6152f,0.1975f,0.554f,0.0135f,0.5792f,-0.1574f,0.6836f,-0.3028f,0.86f,-0.41f,
                    0.7678f,-0.6027f,0.6723f,-0.7585f,0.5749f,-0.8743f,0.477f,-0.9469f,0.38f,-0.973f,
                    0.3089f,-0.966f,0.2458f,-0.9433f,0.1816f,-0.9148f,0.1077f,-0.8903f,0.015f,-0.88f,
                    -0.073f,-0.8914f,-0.1529f,-0.9185f,-0.2273f,-0.9506f,-0.2988f,-0.977f,-0.37f,-0.987f,
                    -0.4886f,-0.9513f,-0.6177f,-0.8358f,-0.7415f,-0.6694f,-0.8442f,-0.4812f,-0.91f,-0.3f,
                    -0.945f,-0.0674f,-0.9311f,0.1445f,-0.8697f,0.3271f,-0.7622f,0.4718f,-0.61f,0.57f,
                    -0.4865f,0.6098f,-0.3754f,0.6073f,-0.2702f,0.5779f,-0.1639f,0.537f,-0.05f,0.5f
                },new byte[]{
                    4,10,3,10,4,5,10,6,7,10,8,9,13,14,15,
                    18,21,17,20,18,19,18,20,21,30,27,28,28,29,30,
                    26,31,32,44,34,35,42,36,37,42,37,38,41,39,40,
                    39,41,42,3,10,2,10,7,8,16,13,15,22,17,21,
                    23,13,22,31,27,30,25,32,33,36,43,35,39,42,38,
                    11,2,10,6,10,5,17,22,16,24,12,23,31,26,27,
                    33,44,25,36,42,43,2,11,1,16,22,13,32,25,26,
                    35,43,44,1,11,0,13,23,12,44,33,34,0,11,44,
                    12,44,11,25,44,24,12,24,44
                });
                BadgePart(new float[]{
                    -0.018f,0.625f,-0.0062f,0.7451f,0.037f,0.8603f,0.1085f,0.9641f,0.205f,1.0504f,
                    0.3232f,1.1128f,0.46f,1.145f,0.4477f,1.0179f,0.4041f,0.8955f,0.3324f,0.7864f,
                    0.2359f,0.6991f,0.118f,0.6425f
                },new byte[]{
                    11,1,2,9,3,4,7,5,6,5,7,8,2,10,11,
                    1,11,0,10,2,3,5,8,4,10,3,9,9,4,8
                });
            }
            void BadgePart(float[] profile,byte[] faces){
                // Negative local Z is screen-right when facing the entrance from Fifth Avenue.
                float x=detail?-.59f:-Half-.042f;
                Vector3 Point(int i)=>V(x,6.45f+profile[i*2+1]*1.076f,-profile[i*2]*1.076f);
                var depth=Vector3.right*(detail?.084f:.027f);
                int first=m.V.Count;
                for(int i=0;i<faces.Length;i+=3){
                    var a=Point(faces[i]);var b=Point(faces[i+1]);var c=Point(faces[i+2]);
                    m.Tri(World(a),World(b),World(c),0xfffef9,5);
                    if(detail)m.Tri(World(a+depth),World(c+depth),World(b+depth),0xf7f9ff,5);
                }
                Tint(first,242);
                if(!detail)return;
                for(int i=0;i<profile.Length/2;i++){
                    var a=Point(i);var b=Point((i+1)%(profile.Length/2));
                    Reflect(a,a+depth,b+depth,b,Chrome);
                }
            }

            void Stair(){
                const int count=43;
                const float start=2.6822f,turn=5.92f,outer=3.27f,inner=1.355f;
                float rise=(Deck-Floor)/(count+1);
                // Polished lift drum and circular door surround.
                Turn(0,0,inner-.026f,Floor,inner-.026f,Deck+2.61f,40,Polish,18);
                Disc(0,0,Deck+2.612f,inner-.026f,40,Shadow);
                Turn(0,0,inner-.01f,Deck+2.58f,inner-.01f,Deck+2.65f,40,Chrome,5,68);
                for(int level=0;level<2;level++){
                    float y=level==0?Deck:Floor;
                    for(int k=0;k<12;k++){
                        float a=Mathf.PI+.585f-k*.0975f,b=a-.0975f;
                        var u=Polar(inner-.001f,y,a);var v=Polar(inner-.001f,y,b);
                        if(k==0 || k==5 || k==8 || k==11)
                            Wash(u,v,v+Up*2.36f,u+Up*2.36f,k==5?0x6f777e:0xabb7be,
                                (byte)(k==5?56:127),(byte)(k==5?27:77));
                        else Reflect(u,v,v+Up*2.36f,u+Up*2.36f,0x8997a3);
                        Light(u-Vector3.right*.01f,v-Vector3.right*.01f,y+2.26f,y+2.30f,Warm,120);
                        if(k==0 || k==6 || k==11)Beam(u,u+Up*2.39f,.024f,Shadow,0,4);
                    }
                }
                for(int j=0;j<count;j++){
                    float a=start-turn*j/count,b=start-turn*(j+1)/count;
                    float y=Deck-(j+1)*rise;
                    var p=Polar(inner,y,a);var q=Polar(outer,y,a);
                    var r=Polar(outer,y,b);var t=Polar(inner,y,b);
                    var low=Up*.093f;
                    // The underside and rolled nosing remain visible from the hall.
                    Lamp(p,q,r,t,0xd0d4d5,66);
                    Reflect(t-low,r-low,q-low,p-low,Chrome);
                    Lamp(q-low,r-low,r,q,Chrome,62);
                    Reflect(r-low,t-low,t,r,Chrome);
                    Reflect(p-low,q-low,q,p,Chrome);
                    var lip=(r-q)*.12f;
                    Lamp(q+Up*.004f,r+Up*.004f,r+Up*.004f-(r-t)*.054f,q+Up*.004f-(q-p)*.054f,Porcelain,95);
                    Quad(r+Up*.006f,t+Up*.006f,t+Up*.006f-lip*.35f,r+Up*.006f-lip*.35f,Shadow);
                    var e=q+Up*rise;var f=r;
                    Pane(e-Up*.15f,f-Up*.15f,f+Up*1.07f,e+Up*1.07f,Frost,true);
                    Beam(e+Up*1.07f,f+Up*1.07f,.019f,Edge,0,4);
                    Beam(e-Up*.15f,f-Up*.15f,.014f,Edge,0,4);
                    var h=Polar(outer-.11f,e.y+.873f,a);var k=Polar(outer-.11f,f.y+.873f,b);
                    Beam(h,k,.034f,Chrome,41,6);
                    if(j%3==0)Beam(h,e+Up*.81f,.024f,Polish,41,4);
                }
                // One level landing connects the doors and the elevator. The
                // remaining perimeter is a glazed guard above the opening.
                var first=Polar(outer,Deck,start);var last=Polar(inner-.03f,Deck,start);
                Ground(-4.12f,first.x,-1.45f,first.z,Deck,0xcbd0d0,78);
                Lamp(first,last,V(last.x,Deck,-1.45f),V(first.x,Deck,-1.45f),0xcbd0d0,78);
                for(int i=0;i<3;i++){
                    var ring=Rect(8.24f,8.24f,Deck);
                    var p=ring[i];var q=ring[i+1];
                    Pane(p,q,q+Up*1.048f,p+Up*1.048f,Frost,true);
                    Beam(p+Up*1.05f,q+Up*1.05f,.023f,Edge,0,4);
                }
                for(int k=-1;k<=1;k+=2){
                    var p=V(-4.12f,Deck,4.12f*k);var q=V(-4.12f,Deck,1.45f*k);var r=V(-2.93f,Deck,1.45f*k);
                    Pane(p,q,q+Up*1.048f,p+Up*1.048f,Frost,true);
                    Pane(q,r,r+Up*1.048f,q+Up*1.048f,Frost,true);
                    Beam(p+Up*1.05f,q+Up*1.05f,.023f,Edge,0,4);
                    Beam(q+Up*1.05f,r+Up*1.05f,.023f,Edge,0,4);
                }
            }

            // The hall is genuine geometry below the plaza. A stock terrain
            // surface intersecting it remains opaque, as elsewhere in the city.
            void Showroom(){
                const float ceiling=-.46f;
                // Broad diffuse return from the ceiling remains tied to the hall circuit.
                Ground(-11.46f,14.85f,-24.22f,24.22f,Floor,0xe2e1db,67);
                var shell=Rect(26.31f,48.44f,0,1.695f);
                for(int i=0;i<4;i++){
                    var a=shell[i];var b=shell[(i+1)%4];
                    Wash(At(b,Floor),At(a,Floor),At(a,ceiling),At(b,ceiling),Travertine,53,87);
                    var delta=Vector3.Cross((a-b).normalized,Up)*.06f;
                    Light(b+delta,a+delta,ceiling-.32f,ceiling-.235f,Warm,148);
                }
                for(int side=-1;side<=1;side+=2){
                    float x=side<0?-11.2f:14.56f;
                    for(int k=-3;k<=3;k++){
                        float z=k*6.55f;
                        var a=P(x,z-2.94f*side);var b=P(x,z+2.94f*side);
                        bool garden=k%2==0;
                        Wash(At(a,Floor+.29f),At(b,Floor+.29f),At(b,Floor+2.92f),At(a,Floor+2.92f),
                            garden?0x47743a:0xe1c3a0,70,127);
                        Box(.63f,6.12f,Floor+.14f,Floor+.41f,Oak,0,x-.13f*side,z);
                        Light(a-P(.11f*side,0),b-P(.11f*side,0),Floor+2.77f,Floor+2.87f,Warm,185);
                        if(garden)continue;
                        for(int j=0;j<4;j++){
                            float y=Floor+.72f+.47f*j;
                            Box(.31f,5.81f,y,y+.035f,0xb68d64,0,x-.14f*side,z);
                            for(int t=0;t<12;t++){
                                float start=z-2.75f+.472f*t;
                                int tone=(j*7+t*5)%3;
                                Light(P(x-.105f*side,start),P(x-.105f*side,start+.31f*side),y+.047f,y+.33f,
                                    tone==0?0xdb6f4e:tone==1?0x608a9d:0xe7dcc8,74);
                            }
                        }
                    }
                    for(int i=-2;i<=2;i++){
                        float z=9.15f*i;
                        Drum(12,.304f,.304f,Floor,ceiling+.1f,0xbec2bd,41,10.45f*side,z);
                        if(i!=0)IndoorTree(8.23f*side,z);
                    }
                    for(int i=-1;i<=1;i++){
                        Table(i*4.55f,10.13f*side);
                        Table(i*4.55f,17.47f*side);
                    }
                }
                // Rings and dished ceiling panels echo the circular light wells above.
                for(int i=-3;i<=3;i++)for(int j=-7;j<=7;j++){
                    if(Math.Abs(i)<=1 && Math.Abs(j)<=1)continue;
                    float x=i*Unit,z=j*Unit;
                    float r=Math.Abs(i)==3 || Math.Abs(j)>=3?.49f:.18f;
                    for(int k=0;k<8;k++){
                        var p=P(x,z);
                        float a=k*Mathf.PI*.25f,b=(k+1)*Mathf.PI*.25f;
                        Vector3 Corner(float turn){
                            float c=Mathf.Cos(turn),s=Mathf.Sin(turn);
                            float ray=Unit*.5f/Mathf.Max(Mathf.Abs(c),Mathf.Abs(s));
                            return p+V(c*ray,ceiling,s*ray);
                        }
                        var y=p+Polar(r,ceiling+.31f,a);var w=p+Polar(r,ceiling+.31f,b);
                        Wash(Corner(a),Corner(b),w,y,0xfff6e9,125,201);
                        Reflect(y,w,w+Up*.34f,y+Up*.34f,Chrome);
                        m.Tri(World(p+Up*(ceiling+.65f)),World(y+Up*.34f),World(w+Up*.34f),Sky,5);
                    }
                }
                // Fill the margins beyond the daylight grid and provide a reveal into the stair void.
                for(int side=-1;side<=1;side+=2){
                    float x=side<0?-11.46f:14.85f;
                    float edge=Unit*3.5f*side,z=Unit*7.5f*side;
                    Ground(x,edge,-24.22f*side,24.22f*side,ceiling,Porcelain,125);
                    Ground(Unit*3.5f*side,-Unit*3.5f*side,z,24.22f*side,ceiling,Porcelain,125);
                    Ground(Half*side,4.12f*side,-Half*side,Half*side,ceiling,Porcelain,125);
                    Ground(4.12f*side,-4.12f*side,4.12f*side,Half*side,ceiling,Porcelain,125);
                }
                var ledge=Rect(8.24f,8.24f,0);
                for(int i=0;i<4;i++){
                    var a=ledge[i];var b=ledge[(i+1)%4];
                    Wash(At(b,ceiling),At(a,ceiling),At(a,Deck),At(b,Deck),Chrome,114,58);
                    var n=Vector3.Cross((b-a).normalized,Up);
                    Band(b-n*.033f,a-n*.033f,ceiling-.055f,ceiling+.03f,Onyx);
                    for(int j=0;j<8;j++){
                        var p=Vector3.Lerp(a,b,(j+.5f)/8)-n*.055f;
                        Drum(6,.059f,.059f,ceiling-.092f,ceiling-.026f,Warm,5,p.x,p.z);
                    }
                }
            }

            void Table(float x,float z){
                float y=Floor+.81f;
                int first=m.V.Count;
                Box(1.25f,5.74f,y-.081f,y,0xdcb681,5,x,z);
                Tint(first,68);
                for(int j=-1;j<=1;j+=2){
                    first=m.V.Count;
                    Box(1.23f,.082f,Floor,y-.081f,Oak,5,x,z+j*2.78f);
                    Tint(first,59);
                    for(int i=0;i<6;i++){
                        var q=V(x+.414f*j,y+.038f,z-2.16f+.864f*i);
                        var a=q+P(0,.072f*j);var b=q-P(0,.072f*j);
                        var tilt=V(-.059f*j,.166f,0);
                        Ground(q.x-.105f,q.x+.105f,q.z-.0925f,q.z+.0925f,y+.014f,Porcelain,67);
                        Band(a,b,y+.014f,y+.038f,Onyx);
                        Quad(a,b,b+tilt,a+tilt,Onyx);
                        var l=Vector3.Lerp(a,b,.07f)+P(.004f*j,0)+tilt*.06f;
                        var r=Vector3.Lerp(a,b,.93f)+P(.004f*j,0)+tilt*.06f;
                        Lamp(l,r,r+tilt*.88f,l+tilt*.88f,(i+j)%2==0?0x92d4e8:0xe28b70,138);
                    }
                }
            }

            void IndoorTree(float x,float z){
                Drum(14,.79f,.79f,Floor,Floor+.41f,Porcelain,0,x,z);
                Turn(x,z,.798f,Floor+.41f,.79f,Floor+.5f,14,Oak);
                Turn(x,z,.79f,Floor+.5f,.42f,Floor+.5f,14,Oak);
                Disc(x,z,Floor+.463f,.43f,14,0x384832);
                Tree(x,Floor+.46f,z,3.17f,Math.Abs(Mathf.RoundToInt(z+x)));
            }

            void Square(){
                // Seven by fifteen bays of ten-foot stone. The central five
                // by five are clear. Eighteen of the 80 light wells are seats.
                const float farEdge=Unit*3.5f,sideEdge=Unit*7.5f;
                for(int i=-3;i<=3;i++)for(int j=-7;j<=7;j++){
                    float x=i*Unit,z=j*Unit;
                    if(Math.Abs(i)<=1 && Math.Abs(j)<=1)continue;
                    int tone=(i*7+j*11+105)%4;
                    int stone=tone==0?0xb2b4b4:tone==1?0xacadae:tone==2?0xa7aaa9:0xafafae;
                    bool well=Math.Abs(i)==3 || Math.Abs(j)>2;
                    if(!well || !detail)Ground(x-Unit/2,x+Unit/2,z-Unit/2,z+Unit/2,Deck,stone,
                        (byte)(well?14:23));
                    if(well)Lens(x,z,Math.Abs(i)<2 && Math.Abs(j)>=4 && Math.Abs(j)<=6,stone);
                }
                if(detail){
                    for(int side=-1;side<=1;side+=2){
                        Ground(4.12f*side,Half*side,-Half*side,Half*side,Deck,Vein,51);
                        Ground(-4.12f*side,4.12f*side,4.12f*side,Half*side,Deck,Vein,51);
                    }
                }else Flat(-Half,Half,-Half,Half,Deck,Shadow);
                Ground(-11.15f,-farEdge,-sideEdge,sideEdge,Deck,Paving,12);
                Ground(farEdge,16.49f,-sideEdge,sideEdge,Deck,Paving,16);
                Ground(16.49f,22.5f,15.15f,sideEdge,Deck,Paving,16);
                Ground(16.49f,22.5f,-sideEdge,-15.68f,Deck,Paving,16);
                Band(P(16.49f,15.15f),P(16.49f,-15.68f),-1,Deck,Vein);
                Band(P(22.5f,15.15f),P(16.49f,15.15f),-1,Deck,Vein);
                Band(P(16.49f,-15.68f),P(22.5f,-15.68f),-1,Deck,Vein);
                for(int i=0;i<5;i++){
                    float x=-12.36f+.242f*i,y=(i+1)*Deck/5;
                    Band(P(x,-sideEdge),P(x,sideEdge),i==0?-1:y-Deck/5,y,Vein);
                    Ground(x,x+.242f,-sideEdge,sideEdge,y,Paving,12);
                    if(detail)Flat(x,x+.031f,-sideEdge,sideEdge,y+.003f,Marble);
                }
                for(int sign=-1;sign<=1;sign+=2){
                    float edge=sign>0?30.18f:30.74f;
                    float end=sign>0?15.15f:15.68f;
                    float side=sign>0?26.46f:27.01f;
                    // Leave the two side stairwells open through the paving.
                    void Apron(float x,float x1,float z,float z1){
                        Flat(x,x1,sign>0?z:-z1,sign>0?z1:-z,Deck,Paving,42);
                    }
                    Apron(-12.36f,22.5f,sideEdge,side-.986f);
                    Apron(-12.36f,22.5f,side+.986f,edge);
                    Apron(-12.36f,6.1f,side-.986f,side+.986f);
                    Apron(12.1f,22.5f,side-.986f,side+.986f);
                    SideEntry(side*sign);
                    Band(P((sign>0?-12.36f:22.5f),edge*sign),P((sign>0?22.5f:-12.36f),edge*sign),-1,Deck,Vein);
                    Band(P(22.5f,sign>0?edge:-end),P(22.5f,sign>0?end:-edge),-1,Deck,Vein);
                    Band(P(-12.36f,sign>0?sideEdge:-edge),P(-12.36f,sign>0?edge:-sideEdge),-1,Deck,Vein);
                    Band(P(sign>0?-11.15f:-12.36f,sign*sideEdge),P(sign>0?-12.36f:-11.15f,sign*sideEdge),-1,Deck,Vein);
                    float bench=14.84f*sign;
                    Box(.81f,8.49f,Deck,Deck+.405f,Porcelain,0,12.18f,bench);
                    if(detail){
                        Light(P(11.765f,bench-4.19f),P(11.765f,bench+4.19f),Deck+.034f,Deck+.097f,Warm,163);
                        for(int k=-1;k<=1;k++)
                            Flat(11.764f,12.596f,bench+2.8f*k-1.39f,bench+2.8f*k+1.39f,Deck+.417f,Vein);
                    }
                    Fountain(23.58f*sign);
                    for(int i=0;i<7;i++)for(int j=0;j<2;j++){
                        int seed=i+7*j+(sign+1)*7;
                        float x=-9.96f+3.19f*i;
                        float z=(side+(j==0?-1.65f:1.69f))*sign;
                        Flat(x-.51f,x+.51f,z-.51f,z+.51f,Deck+.01f,0x525248);
                        Tree(x,Deck+.011f,z,4.48f+.17f*((seed*7)%5),seed);
                    }
                }
            }

            void Lens(float x,float z,bool raised,int stone){
                int count=detail?(raised?24:16):(raised?10:8);
                if(detail){
                    // Cut an actual circular recess in the stone and graduate
                    // the light from the rim to each corner of the stone bay.
                    var p=P(x,z);
                    float r=raised?.743f:.566f;
                    Vector3 SquareCorner(float angle){
                        var v=Polar(1,0,angle);
                        return p+v*(Unit*.5f/Mathf.Max(Math.Abs(v.x),Math.Abs(v.z)))+Up*Deck;
                    }
                    for(int j=0;j<count;j++){
                        float a=-2*Mathf.PI*j/count,b=-2*Mathf.PI*(j+1)/count;
                        var rim=p+Polar(r,Deck,a);var end=p+Polar(r,Deck,b);
                        Wash(SquareCorner(a),SquareCorner(b),end,rim,stone,13,(byte)(raised?108:37));
                    }
                }
                if(!raised){
                    if(detail){
                        Turn(x,z,.566f,Deck,.497f,Deck+.014f,count,Brass,41);
                        Turn(x,z,.497f,Deck+.014f,.472f,Deck+.014f,count,Shadow);
                    }
                    Disc(x,z,Deck+.014f,.472f,count,0xffe1b4,138);
                    return;
                }
                Turn(x,z,.743f,Deck,1.026f,Deck+.297f,count,0xffdf9c,5,166);
                Turn(x,z,1.026f,Deck+.297f,1.037f,Deck+.407f,count,Brass,5,74);
                if(detail){
                    Turn(x,z,1.037f,Deck+.407f,1.011f,Deck+.453f,count,0xf0cb92,5,77);
                    Turn(x,z,1.011f,Deck+.453f,.913f,Deck+.478f,count,Chrome,18);
                    Turn(x,z,.913f,Deck+.478f,.617f,Deck+.424f,count,Polish,18);
                    Turn(x,z,.617f,Deck+.424f,.226f,Deck+.397f,count,Chrome,18);
                    Disc(x,z,Deck+.397f,.226f,count,Chrome);
                }else Disc(x,z,Deck+.407f,1.037f,count,Chrome);
            }

            void Fountain(float z){
                Box(20.56f,1.12f,Deck,Deck+.114f,0x555b63,0,-.33f,z);
                Reflect(V(-10.48f,Deck+.123f,z-.45f),V(-10.48f,Deck+.123f,z+.45f),
                    V(9.82f,Deck+.123f,z+.45f),V(9.82f,Deck+.123f,z-.45f),0x587879);
                if(!detail)return;
                for(int k=-1;k<=1;k+=2)Box(20.58f,.109f,Deck+.1f,Deck+.161f,Vein,0,-.33f,z+k*.511f);
                for(int k=0;k<22;k++){
                    float x=-9.92f+.914f*k;
                    Disc(x,z,Deck+.131f,.114f,8,0xd6efef,93);
                    Turn(x,z,.045f,Deck+.13f,.019f,Deck+.352f,5,0x9dc1c8,18);
                }
            }

            void SideEntry(float z){
                for(int s=-1;s<=1;s+=2){
                    float side=z+s*.986f;
                    var a=P(s>0?12.1f:6.1f,side);var b=P(s>0?6.1f:12.1f,side);
                    Band(a,b,Deck-3.51f,Deck+.113f,Travertine);
                    Box(6.13f,.084f,Deck,Deck+.126f,Vein,0,9.1f,side+s*.042f);
                    Sheet(a,b,Deck+.128f,Deck+1.04f,Frost,true);
                    Beam(At(a,Deck+1.04f),At(b,Deck+1.04f),.028f,Chrome,41,4);
                    if(detail)Beam(V(6.1f,Deck-2.42f,side-s*.08f),V(12.1f,Deck+.897f,side-s*.08f),.032f,Chrome,41);
                }
                Sheet(P(6.1f,z-.986f),P(6.1f,z+.986f),Deck,Deck+1.04f,Frost,true);
                Band(P(6.1f,z+.986f),P(6.1f,z-.986f),Deck-3.51f,Deck,Onyx);
                if(!detail){
                    Flat(6.1f,12.1f,z-.986f,z+.986f,Deck-.136f,Onyx);
                    return;
                }
                for(int j=0;j<20;j++){
                    float y=Deck-.172f*(j+1),x=12.1f-j*.30f;
                    Flat(x-.30f,x,z-.986f,z+.986f,y,Vein);
                    Band(P(x,z-.986f),P(x,z+.986f),y,y+.172f,Paving);
                }
            }

            void Tree(float x,float y,float z,float h,int seed){
                var root=V(x,y,z);var joint=root+Up*((detail?.375f:.67f)*h);
                int count=detail?6:4;
                Beam(root,joint,.103f,0x655647,0,count);
                int sprays=detail?4:1;
                for(int j=0;j<sprays;j++){
                    float a=seed*1.734f+j*2.0944f;
                    var reach=Polar(j==0?0:h*.163f,h*(j==0?.82f:.625f+.022f*((j+seed)%3)),a);
                    var crown=root+reach;
                    float r=(detail?.188f:.31f)*h,u=(detail?.168f:.29f)*h;
                    int shade=(seed*5+j*7)%4;
                    int tone=shade==0?0x6c8738:shade==1?0x607a37:shade==2?0x758c42:0x537037;
                    if(detail)Beam(joint,crown,.058f,0x756350,0,4);
                    var middle=Ring(count,r,crown.y,a,.91f,crown.x,crown.z);
                    var lower=Ring(count,.62f*r,crown.y-u*.81f,a,.86f,crown.x+.08f,crown.z-.09f);
                    Loft(lower,middle,tone,0,false);
                    for(int k=0;k<count;k++){
                        int next=(k+1)%count;
                        m.Tri(World(crown+Up*u),World(middle[k]),World(middle[next]),tone);
                        m.Tri(World(crown-Up*u),World(lower[next]),World(lower[k]),0x485e30);
                    }
                }
            }

            // The neighbouring 767 Fifth Avenue is part of the same surveyed
            // block. Replacing only one tile's extrusion leaves a tall duplicate
            // across the plaza. Its own survey and shell retain the delivery bay.
            void Tower(){
                const float sill=12.4f,lights=208.4f,coping=213.25f;
                m.Seed=1968;
                var edge=new[]{
                    P(16.58f,15.12f),P(46.24f,15.12f),P(46.24f,18),P(82.74f,18),
                    P(82.74f,15.12f),P(106.43f,15.12f),P(106.43f,-15.65f),P(82.74f,-15.65f),
                    P(82.74f,-19.01f),P(46.24f,-19.01f),P(46.24f,-15.65f),P(16.58f,-15.65f)
                };
                int[] bays={10,1,12,1,8,10,8,1,12,1,10,10};
                int circuit=0;
                for(int i=0;i<edge.Length;i++){
                    var a=edge[i];var b=edge[(i+1)%edge.Length];
                    var axis=(b-a).normalized;
                    var n=Vector3.Cross(axis,Up);
                    bool front=i==11;
                    bool returnWall=i==0 || i==10;
                    float lower=front?sill:15;
                    float pitch=(b-a).magnitude/bays[i];
                    // Wrap white piers round each corner. The bronze windows
                    // sit behind both reveals and share a continuous floor grid.
                    float inset=detail?.365f:0;
                    for(int j=0;j<bays[i];j++,circuit++){
                        bool early=returnWall && ((i==0 && j<2) || (i==10 && j>=8));
                        float offset=j*pitch;
                        if(returnWall){
                            // Exactly two bays span the six-metre colonnade.
                            pitch=early?3:(46.24f-22.58f)/8;
                            offset=early?(i==0?j*3:23.66f+(j-8)*3):
                                (i==0?6+(j-2)*pitch:j*pitch);
                        }
                        var start=a+axis*offset;
                        var p=start+axis*(pitch*.238f+(j==0?.106f:0));
                        var q=start+axis*(pitch*.762f-(j==bays[i]-1?.106f:0));
                        float lo=early?sill:lower;
                        float frame=(lo-sill)*48*3.9f/(lights-sill);
                        Band(start,p,lo,coping,Marble,42);
                        Band(q,start+axis*pitch,lo,coping,Marble,42);
                        var u=p-n*inset;var v=q-n*inset;
                        if(detail){
                            Band(p,u,lo,coping,Vein,42);Band(v,q,lo,coping,Vein,42);
                            Quad(At(p,lo),At(q,lo),At(v,lo),At(u,lo),Shadow);
                            Quad(At(u,coping),At(v,coping),At(q,coping),At(p,coping),Vein);
                        }
                        int first=m.V.Count;
                        m.Face(World(At(u,lo)),World(At(v,lo)),World(At(v,lights)),World(At(u,lights)),
                            0x3b4752,3,1.65f,48*3.9f-frame,frame,circuit*1.65f);
                        Tint(first,183);
                        Band(u,v,lights,coping,Onyx,17);
                        if(detail){
                            var w=u+n*.132f;var t=v+n*.132f;
                            Light(w,t,coping-1.03f,coping-.941f,0xffe4b4,115);
                            for(int k=0;k<3;k++)
                                Band(w,t,lights+.18f+k*1.43f,lights+.25f+k*1.43f,Zinc,41);
                        }
                    }
                    Band(a,b,coping,215,Marble,42);
                }
                // Roof fills the stepped plan without a single oversized box.
                Flat(16.58f,106.43f,-15.65f,15.12f,215,0x757d84,43);
                Flat(46.24f,82.74f,15.12f,18,215,0x757d84,43);
                Flat(46.24f,82.74f,-19.01f,-15.65f,215,0x757d84,43);
                Podium();
            }

            void Podium(){
                // Low retail wings. The notch on 59th Street is open at grade
                // to the mapped service lane beneath a five-metre-high soffit.
                const float front=22.58f,end=115.12f,north=30.12f,south=-30.81f;
                const float left=56.36f,right=63.94f,depth=23.2f,head=5.16f;
                void Retail(Vector3 a,Vector3 b,float low){
                    float width=(b-a).magnitude;
                    int bays=Mathf.Max(1,Mathf.RoundToInt(width/2.37f));
                    var n=Vector3.Cross((b-a).normalized,Up);
                    float baseLine=low<0?.21f:low+.227f;
                    Band(a,b,low,baseLine,Onyx,41);
                    int first=m.V.Count;
                    m.Face(World(At(a,baseLine)),World(At(b,baseLine)),World(At(b,13.61f)),World(At(a,13.61f)),
                        0x84989c,47,bays*2.1f,low<0?20.4f:13.6f);
                    Tint(first,182);
                    Band(a,b,13.61f,14.82f,0xa4a7a8,41);
                    Band(a,b,14.82f,15,Onyx);
                    if(!detail)return;
                    for(int j=0;j<=bays;j++){
                        var q=Vector3.Lerp(a,b,(float)j/bays)+n*.03f;
                        Beam(At(q,low+.182f),At(q,14.82f),.045f,Chrome,41,4);
                    }
                    for(int j=0;j<3;j++){
                        float y=13.45f-j*4.52f;
                        if(y>low)Band(a+n*.035f,b+n*.035f,y,y+.078f,Chrome,41);
                    }
                }
                Retail(P(front,north),P(left,north),-1);
                Retail(P(left,north),P(right,north),head);
                Retail(P(right,north),P(end,north),-1);
                Retail(P(end,north),P(end,south),-1);
                Retail(P(end,south),P(front,south),-1);
                Retail(P(front,south),P(front,-15.65f),-1);
                Retail(P(front,15.12f),P(front,north),-1);
                Band(P(left,north),P(left,depth),-1,head,Shadow,43);
                Band(P(left,depth),P(right,depth),-1,head,Onyx,17);
                Band(P(right,depth),P(right,north),-1,head,Shadow,43);
                Flat(right,left,depth,north,head,Shadow);
                if(detail){
                    for(int j=0;j<3;j++){
                        float z=depth+1.32f+j*2.07f;
                        Lamp(V(left+1,head-.04f,z),V(right-1,head-.04f,z),
                            V(right-1,head-.04f,z+.097f),V(left+1,head-.04f,z+.097f),Warm,153);
                    }
                }
                Flat(front,46.24f,15.12f,north,15,0x7c8183,43);
                Flat(46.24f,82.74f,18,north,15,0x7c8183,43);
                Flat(82.74f,end,15.12f,north,15,0x7c8183,43);
                Flat(front,46.24f,south,-15.65f,15,0x7c8183,43);
                Flat(46.24f,82.74f,south,-19.01f,15,0x7c8183,43);
                Flat(82.74f,end,south,-15.65f,15,0x7c8183,43);
                Flat(106.43f,end,-15.65f,15.12f,15,0x7c8183,43);
                for(int j=-1;j<=1;j+=2){
                    float z=j>0?25.3f:-25.97f;
                    Box(2.41f,4.68f,15,15.74f,Zinc,17,78.15f,z);
                    Box(5.9f,2.7f,15,15.59f,Vein,17,37.22f,z);
                    float portal=j>0?22.98f:-23.42f;
                    Box(1.368f,4.87f,4.18f,4.38f,Onyx,41,21.89f,portal);
                    var p=P(22.5f,portal-2.29f);var q=P(22.5f,portal+2.29f);
                    Band(p,q,Deck,4.18f,Onyx);
                    for(int k=-1;k<=1;k++){
                        float a=portal+k*1.49f;
                        Light(P(22.464f,a-.639f),P(22.464f,a+.639f),Deck+.07f,4.025f,0xe6d9bf,98);
                        if(detail)Sheet(P(22.432f,a-.639f),P(22.432f,a+.639f),Deck+.07f,4.025f,Frost);
                    }
                }
                Lobby();
            }

            void Lobby(){
                const float west=16.58f,east=22.58f,south=-15.65f,north=15.12f;
                const float pitch=(north-south)/10,ceiling=11.31f;
                Ground(west,east,south,north,Deck,Travertine,27);
                Flat(west-.117f,west,south,north,Deck-.009f,Zinc,41);
                Band(P(west,south),P(west,north),-1,Deck,Vein);
                Band(P(west,north),P(east,north),-1,Deck,Vein);
                Band(P(east,south),P(west,south),-1,Deck,Vein);
                Band(P(west,south),P(west,north),ceiling,12.4f,Marble,42);
                Band(P(west,north),P(east,north),ceiling,12.4f,Marble,42);
                Band(P(east,south),P(west,south),ceiling,12.4f,Marble,42);
                Ground(east,west,south,north,ceiling,Travertine,57);
                // The pier axes align with the continuous marble strips above.
                for(int j=0;j<=10;j++){
                    float z=south+j*pitch;
                    float w=pitch*.476f;
                    if(j==0 || j==10){w=w*.5f+.106f;z+=(j==0?1:-1)*w/2;}
                    int stone=m.V.Count;
                    Box(1.451f,w,Deck,ceiling,Marble,5,west+.7255f,z);
                    Tint(stone,31);
                    if(detail)for(int k=1;k<=6;k++){
                        float h=Deck+1.533f*k;
                        Band(P(west-.009f,z-w/2),P(west-.009f,z+w/2),h,h+.016f,Vein);
                    }
                    if(j==10)continue;
                    float a=south+j*pitch,b=a+pitch;
                    var p=P(east,a);var q=P(east,b);
                    Band(p,q,-1,Deck,Vein);
                    Wash(At(p,Deck),At(q,Deck),At(q,ceiling),At(p,ceiling),0xe5dcca,94,53);
                    if(!detail)continue;
                    Sheet(p-P(.056f,0),q-P(.056f,0),Deck,ceiling,Frost);
                    Box(.098f,.092f,Deck,4.16f,Chrome,41,east-.089f,a+pitch*.5f);
                    Box(.104f,.115f,Deck,ceiling,Shadow,41,east-.085f,a+.058f);
                    Band(P(east-.136f,a),P(east-.136f,b),4.12f,4.26f,Onyx,41);
                    float center=(a+b)*.5f;
                    Lamp(V(18.39f,ceiling-.041f,center-.07f),V(21.4f,ceiling-.041f,center-.07f),
                        V(21.4f,ceiling-.041f,center+.07f),V(18.39f,ceiling-.041f,center+.07f),Warm,190);
                    if(j!=2 && j!=7)continue;
                    Drum(20,1.226f,1.226f,3.928f,4.116f,Onyx,41,21.36f,center);
                    Drum(8,.068f,.068f,Deck,3.93f,Chrome,41,21.36f,center);
                    for(int k=0;k<3;k++){
                        var u=P(21.36f,center);var v=u+Polar(1.212f,0,.51f+k*2*Mathf.PI/3);
                        Sheet(u,v,Deck+.01f,3.928f,Frost,true);
                        Beam(At(v,Deck),At(v,3.93f),.026f,Chrome,41);
                    }
                }
            }
        }
    }
}
