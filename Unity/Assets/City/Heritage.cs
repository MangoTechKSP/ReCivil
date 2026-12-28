using UnityEngine;

namespace ReCivil
{
    public sealed partial class Landmark
    {
        void Heritage() {
            switch(l.Id) {
                case "White": WhiteHouse();break;
                case "Khufu":case "Khafre":case "Menkaure": Pyramid();break;
                case "ESB": EmpireState();break;
                case "Chrysler": Deco();break;
                case "WTC": FreedomTower();break;
                case "VAB": Hangar();break;
                case "Obelisk":
                    Loft(Rect(16.8f,16.8f,-5),Rect(10.5f,10.5f,152),Pale);
                    Loft(Rect(10.5f,10.5f,152),Rect(.1f,.1f,169.3f),White);break;
                case "Clock": Clock();break;
                case "Taj": Taj();break;
                case "Colosseum": Arena();break;
                case "Opera": Shells();break;
                case "Basil": Basil();break;
                default:throw new System.InvalidOperationException(l.Id);
            }
        }
        void Lattice(bool tokyo) {
            float[] ys={-4,14,31,54,70,91,115,150,192,233,273,287};
            float[] rs={54,48,40,32,27,22,17,13,9,6,4,3};
            int brown=tokyo?0xca4d32:0x896344;
            for(int s=0;s<4;s++) {
                float angle=s*1.570796f;
                if(tokyo){
                    // Independent concrete pedestals keep the open space between legs.
                    var foot=Rotate(V(40,0,40),angle);
                    Box(15.4f,15.4f,-6.5f,.75f,0x85827b,0,foot.x,foot.z);
                    Box(14.9f,14.9f,.75f,1.04f,0xb2aca2,0,foot.x,foot.z);
                    if(!far)Box(13.9f,13.9f,1.04f,1.32f,0x8c4336,0,foot.x,foot.z);
                }
                for(int k=1;k<ys.Length;k++) {
                    float a=rs[k-1]*(tokyo?.76f:1),b=rs[k]*(tokyo?.76f:1);
                    float y=ys[k-1],z=ys[k],ra=.14f*a+.35f,rb=.14f*b+.35f;
                    int colour=tokyo && k%3==0?White:brown;
                    for(int j=0;j<4;j++) {
                        float phi=j*1.570796f;
                        var o=V(a,y,a);var p=V(b,z,b);
                        var u=Rotate(o+Rotate(V(ra,0,ra),phi),angle);
                        var v=Rotate(o+Rotate(V(-ra,0,ra),phi),angle);
                        var w=Rotate(p+Rotate(V(rb,0,rb),phi),angle);
                        var t=Rotate(p+Rotate(V(-rb,0,rb),phi),angle);
                        Beam(u,w,ra*.115f+.24f,colour,j==0?5:0);
                        Beam(u,v,.34f,colour);
                        int divisions=far?1:k>5?5:3;
                        for(int n=0;n<divisions;n++) {
                            float lo=(float)n/divisions,hi=(n+1f)/divisions;
                            Beam(Vector3.Lerp(u,w,lo),Vector3.Lerp(v,t,hi),.2f,colour,0,3);
                            Beam(Vector3.Lerp(v,t,lo),Vector3.Lerp(u,w,hi),.2f,colour,0,3);
                        }
                    }
                    if(k>5 || tokyo) {
                        Beam(Rotate(V(a,y,a),angle),Rotate(V(-b,z,b),angle),.44f,colour);
                        Beam(Rotate(V(-a,y,a),angle),Rotate(V(b,z,b),angle),.44f,colour);
                        Beam(Rotate(V(-b,z,b),angle),Rotate(V(b,z,b),angle),.55f,colour);
                    }
                }
                if(!tokyo)for(int j=0;j<20;j++) {
                    float a=j*Mathf.PI/20,b=(j+1)*Mathf.PI/20;
                    var p=V(41*Mathf.Cos(a),8+41*Mathf.Sin(a),44-11*Mathf.Sin(a));
                    var q=V(41*Mathf.Cos(b),8+41*Mathf.Sin(b),44-11*Mathf.Sin(b));
                    Beam(Rotate(p,angle),Rotate(q,angle),1.3f,brown,5);
                    if(j>2 && j<18)Beam(Rotate(p,angle),Rotate(V(p.x,55,32),angle),.45f,brown);
                }
            }
            if(tokyo) {
                Box(39,39,141,154,White,3);Drum(12,9,9,245,254,White,3);
                for(int i=0;i<7;i++)Drum(8,2.5f-i*.3f,2.2f-i*.3f,277+8*i,285+8*i,i%2==0?brown:White,5);
            } else {
                Box(71,71,53,58,brown,2);Box(42,42,111,116,brown,2);Box(17,17,273,280,Gold,2);
                Box(72,72,57,58,Gold,5);Box(43,43,115,116,Gold,5);Spire(285,330,2);
            }
        }
        void Pyramid() {
            float w=l.Id=="Khufu"?230.3f:l.Id=="Khafre"?215.3f:104.6f;
            float cap=l.Id=="Khufu"?10:2;
            int steps=(int)(l.Height/1.5f);
            for(int i=0;i<steps;i++) {
                float a=(float)i/steps,b=(i+1f)/steps;
                float size=Mathf.Lerp(w,cap,a),top=Mathf.Lerp(w,cap,b);
                bool casing=l.Id=="Khafre" && a>.79f;
                int sand=casing?0xe2cf9e:(i%5==0?0xb79465:0xc7a575);
                var low=Rect(size,size,i==0?-10:a*l.Height);
                var high=Rect(casing?top:size,casing?top:size,b*l.Height);
                Loft(low,high,sand,8,false);
                Loft(high,Rect(top,top,b*l.Height),sand,0,i==steps-1);
            }
        }
        void Deco() {
            ChryslerTower();
        }
        void Hangar() {
            Box(158,135,-4,160,0xc5c6c3);
            Box(132,76,-4,64,0xbcbdbc,0,0,-103);
            for(int s=-1;s<=1;s+=2) {
                for(int j=-1;j<=1;j+=2) {
                    Box(1,43,0,42,Dark,0,s*79,j*34);
                    Box(1,24,42,143,0x7e858b,0,s*79,j*34);
                    for(int y=45;y<143;y+=14)Box(1.6f,24,y,y+1,White,0,s*79,j*34);
                }
                for(int y=15;y<155;y+=15)Box(156,1,y,y+.7f,Steel,0,0,s*67.6f);
            }
            for(int i=0;i<13;i++)Box(61,1,74+2.5f*i,76.5f+2.5f*i,i%2==0?0x9f3a38:White,0,-26,68);
            Box(25,1,89,106.5f,0x314771,0,-44,68.6f);
        }
        void Clock() {
            Box(12,12,-3,55,0xb59165,2);Box(13,13,55,69,0xc4a479);
            for(int s=0;s<4;s++){
                yaw+=Mathf.PI/2;
                Beam(V(0,62,6.5f),V(0,62,6.7f),3.55f,White,5,32);
                Beam(V(0,62,6.8f),V(0,64.8f,6.8f),.15f,Dark);
                Beam(V(0,62,6.8f),V(2,61,6.8f),.17f,Dark);
                if(!far)WestminsterDial();
                SpireCorner(6,6);
            }
            Loft(Rect(14,14,69),Rect(6,6,81),Dark);
            Box(6,6,81,85,Gold,2);Loft(Rect(7,7,85),Rect(.2f,.2f,96),Dark);
        }
        // All dial elements sit in front of the open cylindrical surround.
        // Winding faces away from the shaft, including the inset opal glass.
        void WestminsterDial(){
            const int ink=0x183452;
            Vector3 Dial(float angle,float r,float depth)=>
                V(r*Mathf.Sin(angle),62+r*Mathf.Cos(angle),depth);
            for(int i=0;i<60;i++){
                float a=i*Mathf.PI/30,b=(i+1)*Mathf.PI/30;
                m.Tri(World(V(0,62,6.69f)),World(Dial(b,3.54f,6.69f)),World(Dial(a,3.54f,6.69f)),0xf2edcf,5);
                Quad(Dial(a,3.38f,6.71f),Dial(b,3.38f,6.71f),Dial(b,3.62f,6.71f),Dial(a,3.62f,6.71f),Gold);
                Quad(Dial(a,2.34f,6.71f),Dial(b,2.34f,6.71f),Dial(b,2.4f,6.71f),Dial(a,2.4f,6.71f),ink);
                float wide=i%5==0?.022f:.011f,inner=i%5==0?3.14f:3.22f;
                Quad(Dial(a-wide,inner,6.73f),Dial(a+wide,inner,6.73f),
                    Dial(a+wide,3.38f,6.73f),Dial(a-wide,3.38f,6.73f),ink);
                if(i%5==0)Beam(Dial(a,.28f,6.72f),Dial(a,2.34f,6.72f),.027f,ink,0,4);
            }
            string[] hours={"XII","I","II","III","IV","V","VI","VII","VIII","IX","X","XI"};
            for(int i=0;i<12;i++){
                float a=i*Mathf.PI/6;
                Vector3 tangent=V(Mathf.Cos(a),-Mathf.Sin(a),0);
                for(int j=0;j<hours[i].Length;j++){
                    char c=hours[i][j];
                    var offset=tangent*((j-(hours[i].Length-1)*.5f)*.264f);
                    var lo=Dial(a,2.5f,6.74f)+offset;
                    var hi=Dial(a,3.08f,6.74f)+offset;
                    if(c=='I')Beam(lo,hi,.046f,ink,0,4);
                    else for(int sign=-1;sign<=1;sign+=2)
                        Beam(lo-tangent*(c=='V'?0:sign*.102f),hi+tangent*(sign*.102f),.041f,ink,0,4);
                }
            }
            for(int side=-1;side<=1;side+=2){
                Box(.63f,.57f,54.6f,69.15f,Pale,0,side*5.93f,6.53f);
                for(int j=0;j<4;j++)Box(.27f,.38f,3,54.85f,0xd6bb89,0,side*(1.35f+j*1.36f),6.04f);
                Beam(V(side*5.5f,69,5.51f),V(side*2.45f,81,2.46f),.13f,Gold);
            }
            Box(13.54f,.68f,54.52f,55.17f,Pale,0,0,6.42f);
            Box(13.54f,.56f,67.91f,68.26f,Gold,0,0,6.47f);
        }
        void SpireCorner(float x,float z) {Drum(6,.9f,.05f,68,77,Gold,0,x,z);}
        void Taj() {
            Box(95,95,-4,6.7f,Pale);Box(54,54,6.7f,33,White);
            for(int i=0;i<4;i++) {
                yaw+=Mathf.PI/2;
                Box(20,3,7,37,White,0,0,27);Box(12,1,7,23,Dark,0,0,28.2f);
                Beam(V(0,23,28.5f),V(0,23,28.8f),6,Dark,0,24);
                Drum(16,2.35f,1.5f,6,46,White,0,42,42);
                foreach(int h in new[]{19,33,45})Drum(16,2.6f,2.6f,h,h+1,White,0,42,42);
                Ball(42,47,42,2.3f,2,White);Drum(12,5,5,33,39,Pale,2,17,17);
                Ball(17,40,17,5,5,White);
            }
            Drum(28,13,13,33,44,White);Ball(0,49,0,15,14,White,0,18);Drum(20,7,.2f,61,68,White);Spire(68,73,1);
        }
        void Arena() {
            // Long axis east-southeast. Only the north arc retains the outer envelope.
            const int stone=0xc5ad91,brick=0x997963,shade=0x665143,edge=0xd6c4ac;
            Vector3 E(float j,float r,float h){
                float a=j*Mathf.PI/40;
                return V(r*Mathf.Cos(a),h,(r-16.25f)*Mathf.Sin(a));
            }
            void Rim(int j,float r,float from,float to,float rise,int tint){
                Quad(E(j,r,from),E(j,r,rise),E(j+1,r,rise),E(j+1,r,from),tint);
                Quad(E(j,r,rise),E(j,r-to,rise),E(j+1,r-to,rise),E(j+1,r,rise),edge);
            }
            Drum(far?40:80,94.5f,94.5f,-5,.19f,0xb3a08c,0,0,0,.827f);
            Drum(far?28:56,43.5f,43.5f,.18f,.5f,0x675041,0,0,0,.63f);
            for(int j=0;j<80;j++){
                bool tall=j>=5 && j<44;
                float r=tall?94.5f:81;
                for(int tier=0;tier<(tall?3:2);tier++){
                    float h=tier*11.5f;
                    int tint=(j+3*tier)%7==1?0xb9a187:stone;
                    Vector3 Bay(float f,float y,float back=0)=>E(j+f,r-back,h+y);
                    // Recessed gallery and transverse piers, arch intrados left open.
                    if(!far){
                        Quad(Bay(0,0,5),Bay(0,10,5),Bay(1,10,5),Bay(1,0,5),shade);
                        Quad(Bay(.2f,0,5),Bay(.2f,8,5),Bay(.2f,8),Bay(.2f,0),brick);
                        Quad(Bay(.8f,0),Bay(.8f,8),Bay(.8f,8,5),Bay(.8f,0,5),shade);
                    }
                    Quad(Bay(0,0),Bay(0,11.5f),Bay(.2f,11.5f),Bay(.2f,0),tint);
                    Quad(Bay(.8f,0),Bay(.8f,11.5f),Bay(1,11.5f),Bay(1,0),tint);
                    int n=far?2:5;
                    for(int arc=0;arc<n;arc++){
                        float a=Mathf.PI*arc/n,b=Mathf.PI*(arc+1)/n;
                        float u=.5f-.3f*Mathf.Cos(a),v=.5f-.3f*Mathf.Cos(b);
                        float y=6.25f+2.45f*Mathf.Sin(a),z=6.25f+2.45f*Mathf.Sin(b);
                        Quad(Bay(u,y),Bay(u,11.5f),Bay(v,11.5f),Bay(v,z),tint);
                        if(!far)Quad(Bay(u,y),Bay(v,z),Bay(v,z,4.96f),Bay(u,y,4.96f),shade);
                    }
                    if(!far)Rim(j,r+.42f,h+10.83f,4.8f,h+11.55f,edge);
                }
                if(tall){
                    float h=47.45f+.55f*Mathf.Cos(j*5);
                    Rim(j,r,34.5f,4,h,stone);
                    Quad(E(j,r-4,34),E(j+1,r-4,34),E(j+1,r-4,h),E(j,r-4,h),brick);
                    if(!far){
                        // Back of the surviving arc, including the open upper galleries.
                        for(int level=0;level<3;level++){
                            float y=level*11.5f;
                            Quad(E(j,r-5.12f,y),E(j+.21f,r-5.12f,y),E(j+.21f,r-5.12f,y+11.5f),E(j,r-5.12f,y+11.5f),brick);
                            Quad(E(j,r-5.12f,y+8.72f),E(j+1,r-5.12f,y+8.72f),E(j+1,r-5.12f,y+11.5f),E(j,r-5.12f,y+11.5f),stone);
                        }
                        if((j&1)==0)Quad(E(j+.31f,r-4.1f,38),E(j+.69f,r-4.1f,38),E(j+.69f,r-4.1f,41),E(j+.31f,r-4.1f,41),shade);
                    }
                    if(!far && j%2==0)Quad(E(j+.31f,r+.075f,38),E(j+.31f,r+.075f,41),E(j+.69f,r+.075f,41),E(j+.69f,r+.075f,38),shade);
                }
                // Broken concentric walls, radial foundations and fragments of seating.
                for(int t=0;t<3;t++){
                    float outer=55+t*11;
                    float y=11+6*t+.7f*Mathf.Sin(j*1.35f+t);
                    Quad(E(j,outer,1),E(j+1,outer,1),E(j+1,outer,y),E(j,outer,y),brick);
                    Quad(E(j,outer,y),E(j,outer+2,y),E(j+1,outer+2,y),E(j+1,outer,y),stone);
                    if(far)continue;
                    if((j+4*t)%23<7){
                        Quad(E(j,outer-9,y-6),E(j+1,outer-9,y-6),E(j+1,outer,y),E(j,outer,y),0xb29c86);
                    }else{
                        var a=E(j,outer-9,y-6);var b=E(j,outer,y);
                        Beam(a,b,.85f,brick,0,4);
                        Quad(E(j,outer-9,0),E(j,outer,0),b,a,shade);
                    }
                }
            }
            for(int i=-5;i<=5;i++){
                float z=i*4.3f;
                float span=41*Mathf.Sqrt(1-z*z/730);
                Box(span*2,1.15f,.25f,4.4f+.42f*Mathf.Sin(i*7),brick,0,0,z);
                if(!far)for(int k=0;k<6;k++)Box(.8f,3.4f,.3f,4.1f,stone,0,span*(k-3)/3.6f,z+2);
            }
            // Partial timber reconstruction above the eastern end of the hypogeum.
            for(int i=-13;i<13;i++){
                float a=i*Mathf.PI/40,b=(i+1)*Mathf.PI/40;
                Quad(V(22,5,27*Mathf.Sin(a)),V(22,5,27*Mathf.Sin(b)),E(i+1,43.5f,5),E(i,43.5f,5),0xd8bf9f);
            }
        }
        void Shells() {SydneyOpera();}
        void Basil() {
            Box(44,44,-4,10,0xad553d,1);
            for(int i=0;i<=8;i++) {
                var p=Polar(i==8?0:19,0,i*.785398f);float h=i==8?34:i%2==0?25:19;
                Drum(8,7,5,10,h,0xc87656,1,p.x,p.z);
                Ball(p.x,h+4,p.z,6,6,i==8?Gold:i%2==0?0x478c73:0xc74c36);
                Drum(12,4,.1f,h+8,h+13.5f,Gold,5,p.x,p.z);
            }
        }
    }
}
