using System.Collections.Generic;
using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        bool BuildManhattanWest(SurveyMark site){
            bool south=site.Id=="OSM413056165";
            if(!south && site.Id!="OSM636861359")return false;
            m.Seed=south?71.4f:39.8f;
            new WestGateway(m,origin,glass,!far,south,site.Height).Build();
            return true;
        }

        // SOM's matching towers frame the east end of the court. Both have a
        // slightly bowed curtain wall, but the bows face different streets.
        internal sealed class WestGateway:Form
        {
            const int Satin=0xc3cbd0, Inox=0x8b9ba3, Onyx=0x273544, Light=0xffdb9c;
            readonly Batch clear;
            readonly bool near,two;
            readonly float top,level,soffit;
            readonly List<Vector3> rim=new List<Vector3>(40);
            internal WestGateway(Batch body,Vector3 at,Batch panes,bool close,bool south,float high)
                :base(body,at,-28.842f*Mathf.Deg2Rad){
                clear=panes;near=close;two=south;top=high;
                level=two?.74f:.28f;
                soffit=two?14.2f:13.85f;
            }

            void Corner(float x,float z){rim.Add(V(x,0,z));}
            void Bow(float cx,float cz,float x,float z,int n){
                var a=rim[rim.Count-1];var b=V(cx,0,cz);var c=V(x,0,z);
                for(int i=1;i<=n;i++){
                    float t=i/(float)n,s=1-t;
                    rim.Add(a*(s*s)+b*(2*s*t)+c*(t*t));
                }
            }
            void Plan(){
                // Align the two rear party walls with the mapped adjoining
                // buildings. Uncorrected survey edges cross them by up to 1.53 m.
                int r=near?5:2;
                if(two){
                    Corner(-29.1f,-18.5f);Corner(-28.95f,18.65f);
                    Bow(-28.96f,21.71f,-27,22.15f,r);
                    Bow(1.3f,25.12f,27.65f,21.46f,near?14:6);
                    Bow(30.19f,21.1f,30.22f,18.58f,r);
                    Corner(31.2f,-19.2f);
                    Bow(31.32f,-22.65f,27.1f,-22.67f,r);
                    Corner(-26.7f,-22.76f);
                    Bow(-29.09f,-22.78f,-29.1f,-18.5f,r);
                    rim.RemoveAt(rim.Count-1);
                }else{
                    Corner(-29.16f,22.54f);Corner(26.67f,22.52f);
                    Bow(29.03f,22.52f,29.39f,20.21f,r);
                    Bow(32.29f,.03f,29.45f,-20.1f,near?12:6);
                    Bow(29.01f,-22.56f,26.67f,-22.56f,r);
                    Corner(-29.98f,-22.5f);
                }
            }
            static Vector3 Lift(Vector3 p,float y,float scale=1)=>V(p.x*scale,y,p.z*scale);
            static Vector3 Out(Vector3 a,Vector3 b)=>Vector3.Cross(b-a,Vector3.up).normalized;
            void Band(float lo,float hi,float s,float t,int colour,int style=0){
                for(int i=0;i<rim.Count;i++){
                    var a=rim[i];var b=rim[(i+1)%rim.Count];
                    Quad(Lift(a,lo,s),Lift(b,lo,s),Lift(b,hi,t),Lift(a,hi,t),colour,style);
                }
            }
            void Cap(float y,float s,int colour,bool underside=false){
                var mid=World(V(0,y,0));
                for(int i=0;i<rim.Count;i++){
                    var a=World(Lift(rim[i],y,s));var b=World(Lift(rim[(i+1)%rim.Count],y,s));
                    m.Tri(mid,underside?b:a,underside?a:b,colour,43);
                }
            }

            // Continuous UV distance along fascias, including the short corner
            // facets. Only the curved edges share a normal across panel joints.
            void Skin(float lo,float hi,int floors,int tint,int first){
                float run=0;
                int n=rim.Count;
                for(int i=0;i<n;i++){
                    var a=rim[i];var b=rim[(i+1)%n];
                    float width=(b-a).magnitude/(two?1.51f:1.47f);
                    int start=m.V.Count;
                    m.Face(World(Lift(a,lo)),World(Lift(b,lo)),World(Lift(b,hi)),
                        World(Lift(a,hi)),tint,48,width,3*floors,3*first,run);
                    var normal=Out(a,b);var left=Out(rim[(i+n-1)%n],a);var right=Out(b,rim[(i+2)%n]);
                    if(Vector3.Dot(normal,left)>.68f)
                        m.Normals[start]=m.Normals[start+3]=Rotate((normal+left).normalized,yaw);
                    if(Vector3.Dot(normal,right)>.68f)
                        m.Normals[start+1]=m.Normals[start+2]=Rotate((normal+right).normalized,yaw);
                    run+=width;
                }
            }
            void Shaft(){
                int floors=two?57:66;
                float lip=two?1.58f:.27f, inset=two?.94f:.983f;
                float sill=soffit+lip+.23f, pitch=(top-.52f-sill)/floors;
                Cap(soffit,inset,0xdacab4,true);
                Band(soffit,soffit+lip,inset,1,two?0xd7c8b7:0xb9b4a9,41);
                Band(soffit+lip,sill,1,1,0x485059,41);
                Skin(sill,sill+pitch*3,3,0x30445b,0);
                Skin(sill+pitch*3,sill+pitch*(floors-3),floors-6,two?0x718e9f:0x65869d,3);
                Skin(sill+pitch*(floors-3),top-.52f,3,0x455d72,floors-3);
                Band(top-.52f,top,1,1,Satin,41);
                if(!near)return;
                for(int k=1;k<floors;k++){
                    float y=sill+k*pitch;
                    Band(y-.066f,y+.055f,1.0018f,1.0018f,k<4?0x8193a1:0xb5c5cd,41);
                }
                // Silver fins in the ventilated uppermost screen.
                for(int i=0;i<rim.Count;i++){
                    var a=rim[i];var b=rim[(i+1)%rim.Count];
                    int count=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/.81f));
                    var along=(b-a).normalized*.044f;
                    for(int j=0;j<count;j++){
                        var c=Vector3.Lerp(a,b,(j+.5f)/count)*1.003f;
                        float y=top-.52f-pitch;
                        Quad(Lift(c-along,y),Lift(c+along,y),Lift(c+along,top-.52f),Lift(c-along,top-.52f),Inox,41);
                    }
                }
            }

            // A brace lands on the inside face of the actual curved parapet.
            Vector3 Bearing(float along,int side,bool east){
                float outer=0;
                for(int i=0;i<rim.Count;i++){
                    var a=rim[i]*.989f;var b=rim[(i+1)%rim.Count]*.989f;
                    float u=east?a.z:a.x,v=east?b.z:b.x;
                    if((u<=along)==(v<=along))continue;
                    var p=Vector3.Lerp(a,b,(along-u)/(v-u));
                    outer=Mathf.Max(outer,(east?p.x:p.z)*side);
                }
                return east?V(outer*side,top-.3f,along):V(along,top-.3f,outer*side);
            }
            void Plant(){
                float h=top-6.1f;
                Cap(h,.987f,0x737d82);
                Band(top,h,.987f,.987f,0x485458);
                Band(top,top,1,.987f,Satin,41);
                Box(31,15,h,top-1.42f,0x939899,43,-2,-3.2f);
                Box(two?14:17,10,top-1.42f,top-.7f,0xbfc2bf,41,two?-.5f:-4,-3.2f);
                int cells=two?4:5;
                for(int i=0;i<cells;i++){
                    float x=(i-(cells-1)*.5f)*(two?10.6f:9.45f),z=13.5f;
                    Box(8.3f,8,h,h+3.55f,0x9aa5a8,41,x,z);
                    Drum(near?16:8,3.35f,3.35f,h+3.55f,h+3.84f,Onyx,0,x,z);
                    if(!near)continue;
                    Drum(12,.51f,.51f,h+3.84f,h+4.09f,Inox,41,x,z);
                    for(int k=0;k<9;k++){
                        float a=k*Mathf.PI*2/9;
                        var p=Polar(1.74f,0,a);
                        Box(2.69f,.42f,h+3.85f,h+3.93f,Steel,41,x+p.x,z+p.z,a-.16f);
                    }
                    for(int j=0;j<9;j++)Box(7.55f,.14f,h+.6f+j*.29f,h+.7f+j*.29f,Dark,0,x,z+4.01f);
                    for(int side=-1;side<=1;side+=2){
                        var head=V(x+side*2,h+1,z-4);
                        Beam(head,head+V(0,0,-2.6f),.27f,Steel,41,8);
                    }
                }
                if(!near)return;
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<7;j++)Box(5.1f,2.15f,h,h+2.6f,0x939b9c,41,s*22.3f,-15+j*3.45f);
                    for(int j=0;j<12;j++)Box(.14f,14.7f,top-1.42f,top-1.17f,Satin,41,s*(10.8f+j*.29f)-2,-3.2f);
                    for(int j=0;j<9;j++){
                        float x=j*5.6f-22.4f;
                        var head=Bearing(x+2.32f,s,false);
                        Beam(V(x,h,s*18.4f),head,.14f,Inox,41);
                        Beam(V(x+4.64f,h,s*18.4f),head,.14f,Inox,41);
                    }
                    var pos=V(14*s,h,-15.7f);
                    Drum(10,.95f,.85f,h,h+3.35f,0x778b99,41,pos.x,pos.z);
                    Beam(pos+V(0,3.3f,0),pos+V(7*s,5.7f,0),.26f,Satin,41,6);
                    Beam(pos+V(0,4.3f,0),pos+V(7*s,5.7f,0),.078f,Dark);
                    Beam(pos+V(0,3.2f,0),pos+V(0,4.4f,0),.14f,Steel);
                }
                // Filter frames, return ducts, two service stairs and the
                // horizontal rail on the maintenance walk alongside the fans.
                for(int i=0;i<6;i++){
                    float x=-13.8f+i*4.62f;
                    Box(3.88f,2.6f,h+2.9f,h+3.47f,Inox,41,x,-11.5f);
                    Box(3.88f,1.1f,h,h+3.2f,Steel,41,x,-12.34f);
                    for(int j=0;j<5;j++)
                        Box(3.5f,.105f,h+.4f+j*.45f,h+.6f+j*.45f,Dark,41,x,-12.92f);
                }
                for(int s=-1;s<=1;s+=2){
                    float x=s*18.62f;
                    for(int j=0;j<9;j++)Box(1.15f,.38f,h,h+.19f*(j+1),Satin,41,x,-7.42f+j*.38f);
                    Box(1.15f,7.49f,h+1.42f,h+1.71f,Satin,41,x,-.45f);
                    for(int j=0;j<3;j++)Box(.42f,.42f,h,h+1.45f,Inox,41,x,-3.8f+j*3.44f);
                    for(int j=0;j<5;j++)Beam(V(x+.52f*s,h+1.69f,-4+j*1.78f),
                        V(x+.52f*s,h+2.69f,-4+j*1.78f),.045f,Steel,41,4);
                    Beam(V(x+.52f*s,h+2.69f,-4),V(x+.52f*s,h+2.69f,3.15f),.052f,Steel,41,4);
                    if(two)Box(1.72f,7.65f,h,h+2.78f,0x73828a,41,s*24.38f,13.5f);
                    if(two)Box(.28f,7.66f,h+2.77f,h+3.18f,0xb7bdbd,41,s*24.38f,13.5f);
                    // The steel truss returns along the short sides.
                    for(int i=0;i<6;i++){
                        float z=-16.9f+i*5.5f;
                        var head=Bearing(z+2.7f,s,true);
                        Beam(V(s*26.1f,h,z),head,.145f,Steel,41,5);
                        Beam(V(s*26.1f,h,z+5.4f),head,.145f,Steel,41,5);
                    }
                }
                Box(48,.62f,h,h+.62f,Steel,41,0,7);
                Box(31,.81f,h,h+.85f,Inox,41,-2,-12.8f);
            }

            // The north tower carries its overhang from the travertine core.
            // A series of tangent sections turns the stone up into the soffit.
            void Travertine(){
                const int stone=0xe0d4bc;
                Box(28,19,level,8.4f,stone,42,-4);
                int div=near?9:3;
                var lower=Rect(28,19,8.4f,-4);
                for(int i=1;i<=div;i++){
                    float a=i*Mathf.PI/(2*div),e=1-Mathf.Cos(a);
                    var upper=Rect(28+17*e,19+17*e,8.4f+(soffit-8.4f)*Mathf.Sin(a),-4);
                    Loft(lower,upper,stone,42,false);
                    lower=upper;
                }
                if(!near)return;
                for(int i=1;i<13;i++)Box(.06f,.025f,level,8.4f,0xb6ac97,0,10,-9.5f+19*i/13f);
                for(int i=1;i<=6;i++)Box(.065f,18.98f,level+1.15f*i,level+1.15f*i+.019f,0xbfb6a3,0,10);
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<3;i++){
                        float x=-13+5.4f*i;
                        Box(2.92f,.12f,level,level+4.36f,0x897962,41,x,9.51f*s);
                        Box(2.59f,.15f,level,level+4.12f,Onyx,0,x,9.56f*s);
                        Box(.055f,.21f,level,level+4.12f,Steel,41,x,9.58f*s);
                        Box(.65f,.2f,level+4.18f,level+4.25f,Light,5,x,9.56f*s);
                    }
                    Box(1.53f,5.85f,level,level+1.08f,0xc7b69d,42,14.25f,5.35f*s);
                    Box(1.59f,5.95f,level+1.08f,level+1.16f,White,42,14.25f,5.35f*s);
                    Box(.62f,5.6f,level+.22f,level+.28f,Light,5,14.79f,5.35f*s);
                }
                Box(.22f,18.8f,level+.07f,level+.23f,Light,5,10.07f);
            }
            // Two's flared pier heads frame the open frontage. An elliptical
            // section avoids hard seams at the shoulders of the columns.
            void Pier(float x,float z,bool across){
                int sides=near?14:8,steps=near?7:3;
                var baseRing=Ring(sides,across?.94f:.71f,level,0,across?.71f/.94f:.94f/.71f,x,z);
                var last=Ring(sides,across?.94f:.71f,8.72f,0,across?.71f/.94f:.94f/.71f,x,z);
                Loft(baseRing,last,0xdcd4c5,41,false);
                for(int i=1;i<=steps;i++){
                    float a=Mathf.PI*i/(2*steps),f=1-Mathf.Cos(a);
                    float r=.94f+4.7f*f,w=.71f+.72f*f;
                    float y=8.72f+(soffit+1.47f-8.72f)*Mathf.Sin(a);
                    var next=Ring(sides,across?r:w,y,0,across?w/r:r/w,x,z);
                    Loft(last,next,0xdcd4c5,41,false);
                    last=next;
                }
                if(near)Drum(sides,1.02f,.98f,level,level+.2f,Steel,41,x,z);
            }
            void Oak(){
                Box(25,22,level,soffit,0xac7048,42,-5.5f);
                for(int s=-1;s<=1;s+=2){
                    Pier(28.45f,9.5f*s,false);Pier(-27.2f,9.5f*s,false);
                    for(int i=-1;i<=1;i++)Pier(17.45f*i,20.5f*s,true);
                }
                if(!near)return;
                for(int i=-30;i<=30;i++){
                    float z=i*.35f;
                    Box(.13f,.046f,level+.36f,soffit-.24f,0x70492e,0,7.02f,z);
                }
                for(int i=1;i<=6;i++)Box(.16f,21.9f,level+1.86f*i,level+1.86f*i+.034f,0xe1b884,41,7.04f);
                Box(.2f,21.92f,level+.18f,level+.39f,Light,5,7.08f);
                // Framed lobby relief with dark brass battens.
                Box(.23f,8.54f,level+3.02f,level+10.43f,0xd4ac78,41,7.14f);
                Box(.13f,8.16f,level+3.23f,level+10.22f,0x655c52,42,7.25f);
                for(int i=-11;i<=11;i++){
                    float z=.332f*i,offset=1.28f*Mathf.Sin(z*1.25f);
                    Box(.119f,.13f,level+5.45f+offset,level+8.01f+offset,
                        i%3==0?0x96694a:0xb19366,41,7.36f,z);
                }
                for(int s=-1;s<=1;s+=2){
                    for(int i=0;i<4;i++){
                        float x=-14+5*i;
                        Box(2.83f,.3f,level,level+4.38f,Onyx,0,x,11*s);
                        Box(2.36f,.32f,level,level+4.14f,0x887262,41,x,11.03f*s);
                        Box(.08f,.39f,level,level+4.14f,Onyx,41,x,11.04f*s);
                    }
                    Box(2.2f,5.6f,level,level+1.02f,0x805439,42,13.5f,5*s);
                    Box(2.31f,5.71f,level+1.02f,level+1.13f,0xdcb994,42,13.5f,5*s);
                }
            }
            void Window(Vector3 a,Vector3 b,float lo,float hi){
                if(clear!=null && near)
                    clear.Face(World(Lift(a,lo)),World(Lift(b,lo)),World(Lift(b,hi)),World(Lift(a,hi)),0x91aeb1,0);
            }
            void LobbyWall(Vector3 a,Vector3 b,bool doors=false){
                int n=Mathf.Max(1,Mathf.RoundToInt((a-b).magnitude/2.7f));
                if(doors)n=14;
                Vector3 dx=(b-a)/n,normal=Out(a,b);
                for(int i=0;i<n;i++){
                    var p=a+dx*i;var q=p+dx;
                    float lo=doors&&i>=4&&i<10?level+3.74f:level;
                    Window(p,q,lo,soffit);
                    if(!near)continue;
                    float bottom=doors&&i>4&&i<10?level+3.74f:level;
                    var t=dx.normalized*.035f;
                    Quad(Lift(p-t,bottom),Lift(p+t,bottom),Lift(p+t,soffit),Lift(p-t,soffit),Onyx,41);
                    var back=p-normal*.33f;
                    var low=Lift(back,bottom);var high=Lift(back,soffit);
                    Quad(Lift(p,bottom),low,high,Lift(p,soffit),0x5d787a,41);
                    Quad(low,Lift(p,bottom),Lift(p,soffit),high,0x5d787a,41);
                    if(n>1 && i%2==0){
                        var c=p+dx*.5f-normal*1.05f;
                        Drum(8,.15f,.15f,soffit-.16f,soffit,0x4e5358,41,c.x,c.z);
                        var lens=Ring(8,.127f,soffit-.17f,0,1,c.x,c.z);
                        for(int k=0;k<8;k++)m.Tri(World(Lift(c,soffit-.17f)),World(lens[(k+1)%8]),World(lens[k]),Light,5);
                    }
                }
                if(!near)return;
                var d=normal*.05f;
                Quad(Lift(a+d,level),Lift(b+d,level),Lift(b+d,level+.16f),Lift(a+d,level+.16f),Inox,41);
                Quad(Lift(a+d,soffit-.22f),Lift(b+d,soffit-.22f),Lift(b+d,soffit),Lift(a+d,soffit),0x978475,41);
            }
            void ReturnGlass(float x,float z,int corner){
                if(!near)return;
                for(int i=0;i<5;i++){
                    float a=Mathf.PI*(corner*.5f-i*.1f);
                    var mid=V(x,0,z);
                    LobbyWall(mid+Polar(2,0,a),mid+Polar(2,0,a-.1f*Mathf.PI));
                }
            }
            void Turnstile(float x,float z){
                const float r=1.48f;
                float y=level+3.25f;
                Drum(20,r,r,level,level+.055f,Dark,41,x,z);
                Drum(20,r+.09f,r+.09f,y,y+.28f,Inox,41,x,z);
                Drum(16,.088f,.088f,level,y,Satin,41,x,z);
                for(int i=0;i<4;i++){
                    float a=.36f+i*Mathf.PI*.5f;
                    var p=V(x,0,z);var q=p+Polar(r-.14f,0,a);
                    Window(p,q,level+.14f,y);
                    Beam(Lift(q,level),Lift(q,y),.036f,Satin,41,5);
                    Beam(Lift(p,level+1.04f),Lift(q,level+1.04f),.042f,Inox,41,5);
                }
                for(int s=-1;s<=1;s+=2){
                    var p=V(x,0,z+s*r);
                    for(int j=-3;j<=3;j++){
                        var q=V(x+r*Mathf.Sin(j*.27f),0,z+s*r*Mathf.Cos(j*.27f));
                        if(j>-3)Window(p,q,level+.03f,y);
                        if(j%3==0)Beam(Lift(q,level),Lift(q,y),.047f,Inox,41,5);
                        p=q;
                    }
                }
            }
            void Address(float x){
                // Steel channel letters, viewed looking west from Ninth Avenue.
                void Line(float z,float y,float u,float v){
                    Beam(V(x,level+5.06f+y,z),V(x,level+5.06f+v,u),.085f,0xf6dea8,5,6);
                }
                void O(float z){
                    for(int i=0;i<16;i++){
                        float a=i*Mathf.PI/8,b=(i+1)*Mathf.PI/8;
                        Line(z+.72f*Mathf.Cos(a),.91f+.91f*Mathf.Sin(a),
                            z+.72f*Mathf.Cos(b),.91f+.91f*Mathf.Sin(b));
                    }
                }
                if(two){
                    Line(-3,1.82f,-1.44f,1.82f);Line(-2.22f,0,-2.22f,1.82f);
                    Line(-1.12f,1.82f,-.52f,0);Line(-.52f,0,0,1.22f);
                    Line(0,1.22f,.52f,0);Line(.52f,0,1.12f,1.82f);O(2.29f);
                }else{
                    O(-2.1f);Line(-.66f,0,-.66f,1.82f);Line(-.66f,1.82f,.66f,0);Line(.66f,0,.66f,1.82f);
                    Line(1.45f,0,1.45f,1.82f);Line(1.45f,1.82f,2.76f,1.82f);
                    Line(1.45f,.92f,2.53f,.92f);Line(1.45f,0,2.76f,0);
                }
                Beam(V(x-.08f,level+6.88f,-2.74f),V(x-.08f,level+6.88f,2.74f),.034f,Inox,41);
                for(int s=-1;s<=1;s+=2)Beam(V(x-.08f,level+6.88f,2.25f*s),
                    V(x-.08f,soffit,2.25f*s),.023f,Inox,41);
            }
            void Lobby(){
                if(two)Oak();else Travertine();
                const float e=26.1f,w=-25.85f,d=18.7f;
                LobbyWall(V(w+2,0,d),V(e-2,0,d));
                ReturnGlass(e-2,d-2,1);
                LobbyWall(V(e,0,d-2),V(e,0,2-d),true);
                ReturnGlass(e-2,2-d,0);
                LobbyWall(V(e-2,0,-d),V(w+2,0,-d));
                ReturnGlass(w+2,2-d,-1);
                LobbyWall(V(w,0,2-d),V(w,0,d-2));
                ReturnGlass(w+2,d-2,2);
                Box(3.61f,16.25f,level+3.54f,level+3.84f,Inox,41,e);
                if(!near)return;
                for(int i=0;i<4;i++)Turnstile(e,(i-1.5f)*3.66f);
                Box(.09f,15.85f,level+3.61f,level+3.72f,Light,5,e+1.82f);
                for(int i=0;i<5;i++)Box(.14f,33.3f,soffit-.13f,soffit-.06f,0x9d978b,41,-10+i*4.5f);
                for(int s=-1;s<=1;s+=2){
                    Box(.25f,.28f,level,level+3.64f,Inox,41,e,7.9f*s);
                    Box(36,.24f,soffit-.21f,soffit-.13f,Light,5,-2,14.21f*s);
                }
                Address(e+.2f);
            }

            void StreetTree(float z,int side){
                const float x=31.85f;
                Box(1.73f,2.36f,-.54f,.21f,0xaaa79f,43,x,z);
                Box(1.48f,2.11f,.21f,.24f,0x4a4b40,0,x,z);
                Drum(8,.118f,.077f,.24f,3.88f,0x5d5142,0,x,z);
                for(int j=0;j<5;j++){
                    float a=j*2.4f+.32f*side;
                    var crown=V(x,0,z)+Polar(.84f,0,a);
                    float y=3.09f+j*.41f;
                    Beam(V(x,y-1.15f,z),Lift(crown,y+.31f),.041f,0x665745,0,5);
                    int leaf=j%2==0?0x708148:0x829454;
                    var waist=Ring(7,.78f,y+.58f,a,.91f,crown.x,crown.z);
                    Loft(Ring(7,.16f,y-.19f,a,.85f,crown.x,crown.z),waist,leaf,0,false);
                    Loft(waist,Ring(7,.19f,y+1.55f,a,.89f,crown.x,crown.z),leaf,0);
                }
                Drum(8,.97f,.27f,4.07f,6.61f,0x788e4c,0,x,z);
            }
            void Forecourt(){
                int count=two?4:2;
                float riser=(level-.06f)/count;
                Band(-1.28f,level,1,1,0xa2a19a,43);Cap(level,1,0xd5d1c6);
                for(int i=0;i<count;i++){
                    float y=level-i*riser;
                    Box(i==0?2.33f:.63f,16,-.52f,y+.015f,0xc0bdb8,43,i==0?30.25f:31.1f+i*.57f);
                    if(near)Box(.08f,15.98f,y-.06f,y+.022f,0x838782,41,31.425f+i*.57f);
                }
                if(!near)return;
                // Paved apron, stainless handrails, barrier posts and two
                // slatted seats. Confine all street work to the forecourt.
                for(int s=-1;s<=1;s+=2){
                    float last=31.24f+(count-1)*.57f;
                    var a=V(30.46f,level,7.72f*s);
                    var b=V(last,level-(count-1)*riser,7.72f*s);
                    Beam(a,a+Vector3.up,.038f,Inox,41,6);
                    Beam(b,b+Vector3.up,.038f,Inox,41,6);
                    Beam(a+Vector3.up,b+Vector3.up,.045f,Inox,41,6);
                    for(int j=0;j<5;j++){
                        float x=33.38f,z=s*(9.8f+2.02f*j);
                        Drum(10,.133f,.133f,-.35f,.91f,Inox,41,x,z);
                        Drum(10,.138f,.138f,.91f,.98f,Satin,41,x,z);
                    }
                    float side=(two?14.42f:13.08f)*s, edge=two?29.12f:28.25f;
                    StreetTree(side,s);
                    Box(1.42f,7.5f,level,level+.5f,0x8f9186,43,edge,side);
                    Box(1.34f,7.28f,level+.5f,level+.55f,0x475b3b,0,edge,side);
                    for(int j=0;j<11;j++){
                        float z=side-3.24f+j*.649f;
                        Drum(6,.43f,.23f,level+.55f,level+.91f+.07f*(j%3),j%2==0?0x5e743b:0x647f49,0,edge-.08f,z);
                    }
                    Box(.58f,6.3f,level,level+.4f,0x756455,0,edge+.94f,side);
                    for(int j=0;j<5;j++)Box(.11f,6.48f,level+.4f,level+.47f,0xbf8e5f,0,edge+.67f+j*.132f,side);
                }
            }

            internal void Build(){
                Plan();
                Shaft();
                Plant();
                Forecourt();
                Lobby();
            }
        }
    }
}
