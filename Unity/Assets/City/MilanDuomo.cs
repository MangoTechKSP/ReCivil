using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void MilanDuomo(){
            new Candoglia(m,origin,yaw,far).Build();
        }

        // Local X follows the nave from the piazza to the choir. Positive Z is north.
        // The lantern sits on the crossing, east of the centre of the reserved plot.
        sealed class Candoglia:Form {
            const float C=22.5f,Pi=Mathf.PI;
            const int Marble=0xd8d2cd,Light=0xeae7dc,Vein=0xb3a9a7,Shell=0xc8c0bc;
            const int Recess=0x80716b,Patina=0x303a38,Bronze=0x515348,Rose=0x928785;
            const int Slab=0xcfc8be,DarkPane=0x2c323d,Gilt=0xf8ba41;
            static readonly Vector3 U=Vector3.up,X=Vector3.right,Z=Vector3.forward;
            readonly bool far;
            public Candoglia(Batch target,Vector3 offset,float yaw,bool distant):base(target,offset,yaw){far=distant;}
            static Vector3 P(float x,float z)=>V(x,0,z);
            static Vector3 H(Vector3 p,float h){p.y=h;return p;}
            static Vector3 Out(Vector3 t)=>Vector3.Cross(t,U);
            static int Finish(int tint,int gain){
                if(tint==Marble || tint==Shell || tint==Vein || tint==Light || tint==Slab)
                    return gain==0?34:31;
                return gain==0?0:5;
            }
            void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int gain=0){
                int k=m.V.Count;
                Quad(a,b,c,d,tint,Finish(tint,gain));
                if(gain!=0)for(int i=k;i<k+4;i++)m.SetLamp(i,(byte)Mathf.Min(196,gain*2));
            }
            void Tri(Vector3 a,Vector3 b,Vector3 c,int tint,int gain=0){
                int k=m.V.Count;
                m.Tri(World(a),World(b),World(c),tint,Finish(tint,gain));
                if(gain!=0)for(int i=k;i<k+3;i++)m.SetLamp(i,(byte)Mathf.Min(196,gain*2));
            }
            void Wall(Vector3 a,Vector3 b,float bottom,float top,int col,int power=0){
                Face(H(a,bottom),H(b,bottom),H(b,top),H(a,top),col,power);
            }
            void Board(Vector3 p,Vector3 t,float width,float bottom,float top,int col,int power=0){
                Wall(p-t*(width*.5f),p+t*(width*.5f),bottom,top,col,power);
            }
            // Solid ledges, string courses and projecting jambs with returned sides and soffits.
            void Block(Vector3 p,Vector3 t,float width,float depth,float low,float high,int tint,int power=0){
                var n=Out(t)*depth;var a=p-t*(width*.5f);var b=p+t*(width*.5f);
                Wall(a+n,b+n,low,high,tint,power);
                Wall(a,a+n,low,high,Vein);Wall(b+n,b,low,high,Vein);
                Face(H(a,high),H(a+n,high),H(b+n,high),H(b,high),Light);
                if(!far)Face(H(a,low),H(b,low),H(b+n,low),H(a+n,low),Rose);
            }
            // A small stone moulding lying in the wall plane. The cross section faces outward.
            void Band(Vector3 a,Vector3 b,Vector3 n,float w,int col,int power=0){
                var d=Vector3.Cross(n,b-a).normalized*w*.5f;
                Face(a-d,b-d,b+d,a+d,col,power);
            }
            void Rib(Vector3 p,Vector3 t,float span,float rise,float w,int col,int gain=0,bool round=false){
                int count=far?2:span<.67f?2:5;
                for(int s=-1;s<=1;s+=2){
                    var a=p+t*(span*s);
                    for(int j=1;j<=count;j++){
                        float u=j/(float)count;
                        float dx=round?Mathf.Cos(u*Pi*.5f):1-u*u;
                        float dy=round?Mathf.Sin(u*Pi*.5f):u*(1.24f-.24f*u);
                        var b=p+t*(s*span*dx)+U*(dy*rise);
                        Band(a,b,Out(t),w,col,gain);a=b;
                    }
                }
            }
            void Roundel(Vector3 p,Vector3 t,float r,int col,int gain=0){
                int count=far?7:r<.51f?7:13;
                var a=p+t*r;
                for(int i=1;i<=count;i++){
                    float th=i*Pi*2/count;
                    var b=p+(t*Mathf.Cos(th)+U*Mathf.Sin(th))*r;
                    Band(a,b,Out(t),r*.16f,col,gain);a=b;
                }
            }
            // A pointed aperture with a separate outer archivolt, nested lancets and central rose.
            void Window(Vector3 p,Vector3 t,float w,float sill,float crown,int lanes,bool round=false){
                var n=Out(t);float r=w*.5f,h=(round?.93f:1.38f)*r,b=crown-h;
                var spring=H(p,b)+n*.095f;
                Board(p+n*.095f,t,w,sill,b,DarkPane,36);
                int count=far?2:5;
                for(int s=-1;s<=1;s+=2){
                    var a=spring+t*(s*r);
                    for(int j=1;j<=count;j++){
                        float u=j/(float)count;
                        float dx=round?Mathf.Cos(u*Pi*.5f):1-u*u;
                        float dy=round?Mathf.Sin(u*Pi*.5f):u*(1.24f-.24f*u);
                        var q=spring+t*(r*s*dx)+U*(dy*h);
                        if(s>0)Tri(spring,a,q,DarkPane,36);else Tri(spring,q,a,DarkPane,36);
                        a=q;
                    }
                    if(!far)Block(p+t*(s*(r+.13f)),t,.39f,.3f,sill-.17f,b+.06f,Light,17);
                    else Board(p+t*(s*r)+n*.17f,t,.24f,sill,b,Light);
                }
                Rib(spring+n*.11f,t,r+.08f,h+.14f,.33f,Light,0,round);
                if(!far)Rib(spring+n*.13f,t,r+.32f,h+.47f,.16f,Rose,0,round);
                if(far){
                    float span=w/lanes;
                    for(int i=0;i<lanes;i++)
                        Board(p+n*.112f+t*((i-(lanes-1)*.5f)*span),t,span*.7f,sill+.13f,b-.14f,i%2==0?0x654e42:0x445370,54);
                    if(lanes>=3){
                        for(int s=-1;s<=1;s+=2)Board(p+n*.19f+t*(w*s*.16f),t,.19f,sill,b+.35f,Marble);
                        Roundel(H(p,b+h*.57f)+n*.22f,t,r*.31f,Light);
                    }else Board(p+n*.17f,t,.18f,sill,b+.45f,Marble);
                    Board(p+n*.14f,t,w+.72f,sill-.28f,sill,Light);
                    return;
                }
                Block(p,t,w+.91f,.51f,sill-.35f,sill+.02f,Light);
                float lane=w/lanes;
                for(int j=0;j<lanes;j++){
                    var q=p+t*(-r+(j+.5f)*lane);
                    int col=(j%3==0?0x845447:j%3==1?0x514b61:0x495a6e);
                    Board(q+n*.124f,t,lane*.73f,sill+.12f,b-.13f,col,round?48:84);
                    if(!round){
                        Rib(H(q,b-.24f)+n*.19f,t,lane*.5f,lane*.65f,.149f,Marble);
                        for(int side=-1;side<=1;side+=2)
                            Rib(H(q+t*(side*lane*.25f),b-1.26f)+n*.19f,t,lane*.25f,lane*.34f,.087f,Light);
                        Board(q+n*.2f,t,.078f,b-1.61f,b-1.04f,Light);
                    }
                    if(j>0)Board(q+n*.185f-t*(lane*.5f),t,.15f,sill,b-.12f,Light);
                }
                for(float y=sill+2.1f;y<b-.28f;y+=2.12f)
                    Board(p+n*.163f,t,w-.09f,y,y+.08f,Bronze);
                if(!round && lanes>=3){
                    float rr=r*.366f;
                    var centre=H(p,b+h*.59f)+n*.22f;
                    Roundel(centre,t,rr,Light);
                    for(int j=0;j<5;j++){
                        float a=j*Pi*.4f;
                        var dir=t*Mathf.Cos(a)+U*Mathf.Sin(a);
                        Band(centre,centre+dir*rr,n,.116f,Marble);
                        if(w>4.38f)Roundel(centre+dir*(rr*.63f)+n*.025f,t,rr*.281f,Light,21);
                    }
                }
            }
            // Octagonal shafts, four corner crockets and a final statue silhouette.
            void Needle(Vector3 p,float bottom,float height,float r,int col=Marble){
                int sides=far?4:6;
                var a=Ring(sides,r,bottom,Pi*.25f,1,p.x,p.z);
                var b=Ring(sides,r*.78f,bottom+.48f*height,Pi*.25f,1,p.x,p.z);
                Loft(a,b,col,0,false);
                var tip=H(p,bottom+height);
                for(int j=0;j<sides;j++){
                    int k=(j+1)%sides;
                    Tri(b[j],b[k],tip,j%2==0?0xe9d6be:0xcdbba7,j%2==0?54:29);
                }
                if(far)return;
                float h=bottom+height*.43f;
                Drum(6,r*1.11f,r*1.17f,h,h+.33f,Vein,34,p.x,p.z);
                for(int j=0;j<4;j++){
                    float angle=j*Pi*.5f;
                    var n=Polar(1,0,angle);var q=p+n*(r*.95f);
                    var t=V(n.z,0,-n.x);
                    Board(q,t,r*.39f,bottom+.16f,h-.07f,0xe3c4a0,43);
                    if(height>12){
                        var ledge=H(q,h+.32f);
                        Band(ledge,ledge+U*(height*.167f),n,r*.19f,Light);
                        var tab=H(q,h-1.25f)+n*.018f;
                        Band(tab,tab+U*.86f,n,.16f,Recess);
                    }
                    Tri(H(q-t*(r*.24f),h+.33f),H(q+t*(r*.24f),h+.33f),H(q,h+height*.21f),Light);
                }
                if(height>10){
                    // Collars break the uninterrupted taper. Tips stand above their stone seats.
                    Loft(Ring(4,r*.52f,bottom+height*.718f,0,1,p.x,p.z),Ring(4,r*.48f,bottom+height*.745f,0,1,p.x,p.z),Vein,34,false);
                    Loft(Ring(4,r*.28f,bottom+height*.847f,0,1,p.x,p.z),Ring(4,r*.32f,bottom+height*.859f,0,1,p.x,p.z),Light,0,false);
                    Drum(4,.18f,.18f,bottom+height-.76f,bottom+height+.12f,Marble,34,p.x,p.z);
                    Drum(4,.13f,.09f,bottom+height+.12f,bottom+height+.42f,Light,0,p.x,p.z);
                }
            }
            void Lace(Vector3 a,Vector3 b,float height,float rise,float pitch){
                var t=(b-a).normalized;var n=Out(t);
                int count=Mathf.Max(1,Mathf.RoundToInt((b-a).magnitude/pitch));
                var step=(b-a)/count;
                Wall(a,b,height,height+.42f,Light,22);
                if(far)return;
                for(int i=0;i<count;i++){
                    var l=H(a+step*i,height+.39f);var r=l+step;var peak=(l+r)*.5f+U*rise;
                    Band(l,peak,n,.135f,Light);Band(peak,r,n,.135f,Light);
                    Band(peak-U*(rise*.35f),peak+U*.38f,n,.137f,Marble);
                    Band(l,l+U*(rise*.56f),n,.145f,Shell);
                    if(i%2==0)Band(l+U*(rise*.48f),r+U*(rise*.48f),n,.12f,Marble);
                }
            }
            void Portal(float x,float z,bool centre){
                var p=P(x,z);var n=-X;
                float w=centre?5.4f:3.43f,h=centre?11.33f:7.93f;
                Board(p+n*.112f,Z,w+1.25f,.52f,h+1.19f,Recess);
                Board(p+n*.138f,Z,w+.49f,.55f,h+.36f,0x222527);
                for(int s=-1;s<=1;s+=2){
                    var pier=p+Z*(s*(w*.5f+.58f));
                    Block(pier,Z,.83f,1.18f,.51f,h+.53f,Shell,19);
                    Block(pier,Z,1.13f,1.31f,h-.25f,h+.52f,Light,17);
                    if(!far){
                        Block(pier,Z,1.12f,1.32f,.53f,1.81f,Vein);
                        Block(pier+n*1.14f,Z,.51f,.24f,1.8f,h-.27f,Light,21);
                        Block(pier+n*1.37f,Z,.21f,.07f,1.92f,h-.36f,Vein);
                        Board(p+n*.16f+Z*(s*w*.25f),Z,w*.486f,.59f,h-.08f,Patina);
                        for(int j=0;j<5;j++){
                            float y=.65f+j*(h-.76f)*.20f;
                            Board(p+n*.194f+Z*(s*w*.25f),Z,w*.394f,y+.16f,y+(h-.76f)*.20f-.12f,Bronze);
                            Board(p+n*.23f+Z*(s*w*.25f),Z,w*.346f,y+.24f,y+(h-.76f)*.20f-.21f,Patina);
                        }
                    }
                }
                Block(p,Z,w+2.25f,1.29f,h+.52f,h+.86f,Light);
                Block(p,Z,w+1.94f,.89f,h+.86f,h+2.12f,Vein);
                Block(p,Z,w+2.74f,1.3f,h+2.12f,h+2.42f,Marble);
                float r=(w+2.7f)*.5f;
                var q=H(p,h+2.38f)+n*.74f;
                int num=far?4:10;
                for(int j=0;j<num;j++){
                    float t=j*Pi/num,u=(j+1)*Pi/num;
                    var a=q+Z*(r*Mathf.Cos(t))+U*(1.45f*Mathf.Sin(t));
                    var b=q+Z*(r*Mathf.Cos(u))+U*(1.45f*Mathf.Sin(u));
                    Tri(q,a,b,Recess);
                    Band(a+n*.64f,b+n*.64f,n,.36f,Light,22);
                    Face(a,b,b+n*.63f,a+n*.63f,Vein);
                }
                if(!far){
                    // Individual double-leaf bronze door panels, raised bosses and field ornaments.
                    for(int j=0;j<5;j++)for(int s=-1;s<=1;s+=2){
                        float y=.65f+(j+.5f)*(h-.76f)*.20f;
                        var boss=p+n*.282f+Z*(s*w*.25f)+U*y;
                        float r1=w*.084f;
                        var up=U*r1;var side=Z*r1;
                        var peak=boss+n*.26f;
                        Tri(boss-side,boss-up,peak,0x616450);
                        Tri(boss-up,boss+side,peak,0x373c31);
                        Tri(boss+side,boss+up,peak,0x817559);
                        Tri(boss+up,boss-side,peak,0x57533e);
                        for(int k=-1;k<=1;k+=2){
                            var rivet=boss+Z*(k*w*.158f);
                            Board(rivet,Z,.076f,y-.09f,y+.09f,0xba9358);
                        }
                    }
                    for(int j=-5;j<=5;j++){
                        var post=p+n*.84f+Z*(j*(w+.74f)/11);
                        Block(post,Z,.114f,.082f,h+.84f,h+1.99f,Marble);
                    }
                    for(int j=-2;j<=2;j++)
                        Block(p+n*.89f+Z*(j*(w+.84f)*.2f),Z,(w+.68f)*.17f,.1f,h+1.01f,h+1.86f,Rose);
                    for(int j=-1;j<=1;j++)Board(p+n*1.39f+Z*(j*.65f),Z,.44f,h+2.44f,h+3.34f,Vein,23);
                }
                if(!far && centre){
                    Block(p+n*.31f,Z,4.74f,.26f,28.92f,30.29f,Light);
                    Block(p+n*.49f,Z,4.21f,.19f,29.08f,30.05f,Vein);
                    Dedication(H(p+n*.705f,29.60f),"MARIAE");
                    Dedication(H(p+n*.705f,29.14f),"NASCENTI");
                }
                float head=centre?27.46f:18.89f,rim=centre?20.69f:13.93f;
                Window(p,Z,centre?3.75f:2.83f,rim,head,2,true);
                Block(p,Z,w+1.23f,.92f,rim-.93f,rim-.57f,Light);
                for(int s=-1;s<=1;s+=2){
                    float r2=centre?3.59f:2.72f;
                    var foot=H(p,head+.21f)+Z*(s*r2)+n*.52f;
                    var peak=H(p,head+1.54f)+n*.52f;
                    Band(peak,foot,n,.34f,Light,28);
                    if(!far){
                        Block(p+Z*(s*r2*.76f),Z,.37f,.48f,rim-.31f,head+.31f,Light);
                        var a=foot-n*.31f;var b=peak-n*.31f;
                        var c=H(a-Z*(s*r2),head+.21f);
                        if(s>0)Tri(a,b,c,Vein);else Tri(b,a,c,Vein);
                    }
                }
                if(centre)Window(p,Z,4.87f,33.15f,43.04f,3);
                else if(Mathf.Abs(z)<19)Window(p,Z,3.36f,22.93f,29.64f,3);
            }
            void FrontPier(float z,float height,float top){
                float shift=Mathf.Abs(z)>31?.28f:Mathf.Abs(z)>30?.13f:0;
                var p=P(-76.67f+shift,z);
                Block(p,Z,2.47f,1.98f,.5f,height,Vein,13);
                Block(p,Z,2.81f,2.23f,.5f,1.53f,Shell);
                if(!far){
                    Block(p,Z,2.53f,2.25f,1.57f,5.3f,Marble,26);
                    Block(p-X*2.23f,Z,1.46f,.15f,2.18f,4.28f,Vein);
                    for(int s=-1;s<=1;s+=2)
                        Block(p+Z*(s*.98f)-X*1.94f,Z,.29f,.34f,5.47f,height,Light,22);
                    for(float y=5.66f;y<height-3;y+=9.95f){
                        Block(p,Z,2.76f,2.32f,y-.35f,y+.14f,Light,19);
                        var q=p-X*2.03f;
                        Board(q,Z,1.34f,y+.21f,y+4.22f,Rose);
                        Rib(H(q-X*.28f,y+4.12f),Z,.81f,1.46f,.21f,Light);
                        var v=q-X*.27f;
                        Drum(5,.45f,.26f,y+.29f,y+2.1f,Marble,34,v.x,v.z);
                        Drum(5,.26f,.17f,y+2.1f,y+2.56f,Light,0,v.x,v.z);
                        for(int k=-1;k<=1;k++)
                            Tri(H(q-X*.4f+Z*(k*.61f-.27f),y+4.13f),H(q-X*.4f+Z*(k*.61f+.27f),y+4.13f),H(q-X*.4f+Z*(k*.61f),y+6.99f),Light);
                    }
                }
                Needle(p-X*1.08f,height-.84f,top-height+.84f,1.1f);
            }
            void Facade(){
                for(int i=0;i<5;i++){
                    float x=-79.87f+i*.6f;
                    Box(-75.7f-x,67.74f-i*.24f,-.84f,.123f+i*.108f,i%2==0?Vein:Shell,0,(x-75.7f)*.5f);
                }
                // Five bronze doors and four orders of openings beneath perforated marble gables.
                for(int i=-2;i<=2;i++){
                    int j=Mathf.Abs(i);
                    float z=i==0?0:Mathf.Sign(i)*(j==1?13.85f:23.37f);
                    float width=j==0?16.9f:9.65f;
                    float y=j==0?45.7f:j==1?32.12f:24.13f;
                    var p=P(-76.88f,z);
                    Block(P(-74.6f,z),Z,width,2.24f,.46f,y,Shell,j==0?29:24);
                    Block(p,Z,width+.29f,.55f,y-.55f,y,Light,34);
                    if(!far){
                        for(int k=0;k<9;k++){
                            float v=(k-4)*width/9;
                            Block(p-X*.52f+Z*v,Z,.26f,.34f,y-.86f,y-.27f,Vein);
                        }
                    }
                    Portal(-76.92f,z,j==0);
                    int teeth=j==0?11:7;
                    for(int k=0;k<teeth;k++){
                        float t=(k+.5f)/teeth;
                        float span=width/teeth;
                        float h=2.31f+6.04f*(i==0?1-Mathf.Abs(2*t-1):i>0?1-t:t);
                        var foot=p+Z*((t-.5f)*width)-X*.23f;
                        var top=H(foot,h+y);
                        for(int side=-1;side<=1;side+=2){
                            var edge=foot+Z*(side*span*.48f);
                            var shoulder=H(edge,h+y-1.74f);
                            Band(H(edge,y),shoulder,-X,.2f,Marble,28);
                            Band(shoulder,top,-X,.23f,Light,22);
                        }
                        if(!far){
                            Roundel(H(foot,h+y-1.43f),Z,span*.28f,Marble,22);
                            Band(top,top+U*.72f,-X,.17f,Light);
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    FrontPier(6.38f*s,46.02f,62.31f);FrontPier(9.55f*s,46.02f,62.31f);
                    FrontPier(18.93f*s,32.64f,52.92f);
                    FrontPier(28.57f*s,25.14f,44.91f);
                    FrontPier(30.72f*s,25.14f,43.41f);FrontPier(32.68f*s,25.14f,45.35f);
                    Box(6.2f,5.57f,.36f,25.23f,Shell,34,-73.79f,s*30.63f);
                    for(int k=0;k<6;k++){
                        float z=k<2?6.38f+k*3.17f:k<4?18.93f:30.65f;
                        float y=k<2?45.8f:k<4?33.06f:25.12f;
                        Needle(P(k%2==0?-74.75f:-72.46f,z*s),y-1,y<26?14:11.17f,.74f);
                    }
                }
            }
            void Flyer(Vector3 lower,Vector3 higher){
                var axis=(higher-lower).normalized;
                var d=Vector3.Cross(U,axis).normalized*.41f;
                // Spandrels remain open. A tilted cap links the two pierced arches and the rail.
                Face(lower+d,lower-d,higher-d,higher+d,Light,31);
                for(int s=-1;s<=1;s+=2){
                    var a=lower+d*s;var b=higher+d*s;
                    if(s>0)Face(a,b,b-U*.82f,a-U*.82f,Shell,26);
                    else Face(b,a,a-U*.82f,b-U*.82f,Shell,26);
                }
                if(far)return;
                for(int j=0;j<2;j++){
                    var p=Vector3.Lerp(lower,higher,j*.5f);
                    var q=Vector3.Lerp(lower,higher,(j+1)*.5f);
                    var a=p-U*3.12f;
                    for(int k=1;k<=5;k++){
                        float u=k*.2f;
                        var b=Vector3.Lerp(p,q,u)-U*(.79f+2.33f*(2*u-1)*(2*u-1));
                        Face(a-d,b-d,b+d,a+d,Vein);
                        for(int s=-1;s<=1;s+=2){
                            var n=d*s;
                            if(s<0)Face(a+n,b+n,b+n+U*.39f,a+n+U*.39f,Light,23);
                            else Face(b+n,a+n,a+n+U*.39f,b+n+U*.39f,Light,23);
                        }
                        a=b;
                    }
                }
                var mid=(lower+higher)*.5f;
                Beam(mid-U*.48f,mid-U*3.37f,.27f,Vein,34,5);
                for(int i=0;i<8;i++){
                    var a=Vector3.Lerp(lower,higher,i/8f);var b=Vector3.Lerp(lower,higher,(i+1)/8f);
                    var peak=(a+b)*.5f+U*.92f;
                    for(int s=-1;s<=1;s+=2){
                        var n=d*s*.87f;
                        Band(a+n,peak+n,n,.12f,Light);Band(peak+n,b+n,n,.12f,Light);
                    }
                }
            }
            void Aisle(float start,int count,int s){
                var t=X*s;
                for(int i=0;i<count;i++){
                    float x=start+i*9.6f,mid=x+4.8f;
                    var p=P(mid,s*29.1f);
                    Window(p,t,4.69f,5.56f,23.37f,3);
                    if(!far){
                        Block(p,t,9.57f,.33f,1.22f,1.67f,Rose);
                        Block(p,t,9.57f,.56f,3.94f,4.39f,Marble);
                        Block(p,t,9.57f,.36f,25.54f,26.06f,Light);
                        Window(P(mid,s*19.32f),t,2.84f,31.61f,35.36f,2);
                        Window(P(mid,s*9.67f),t,2.91f,39.43f,43.75f,2);
                    }
                    if(!far){
                        // Recessed base courses and a projecting water table below the windows.
                        for(int j=0;j<4;j++){
                            var q=p+t*((j-1.5f)*1.54f)+Z*(s*.052f);
                            Board(q,t,1.42f,1.87f,3.62f,j%2==0?Vein:Slab);
                        }
                    }
                    float edge=x+9.6f;var foot=P(edge,s*29.09f);
                    Block(foot,t,2.36f,3.33f,-1.3f,27.75f,Vein,16);
                    Block(foot,t,2.74f,3.82f,-1.3f,3.96f,Shell);
                    Block(foot,t,2.62f,3.65f,25.03f,26.28f,Light,26);
                    for(int d=-1;d<=1;d+=2)
                        if(!far)Block(foot+t*(d*.83f)+Z*(3.32f*s),t,.39f,.37f,3.96f,24.69f,Light,22);
                    var outer=P(edge,s*30.23f);var middle=P(edge,s*19.93f);var inner=P(edge,9.87f*s);
                    Box(1.82f,2.38f,27.69f,31.21f,Shell,34,edge,30.23f*s);
                    Box(1.77f,2.16f,30,38.72f,Marble,34,edge,19.93f*s);
                    Box(1.48f,1.84f,38,45.84f,Vein,34,edge,9.87f*s);
                    Needle(outer,30.26f,14.03f,1.04f);
                    Needle(middle,38.24f,15.18f,.98f);
                    Needle(inner,45.19f,16.44f,.87f);
                    Flyer(H(outer,31.13f),H(middle,38.61f));
                    Flyer(H(middle,38.64f),H(inner,45.74f));
                    if(!far){
                        for(int k=0;k<3;k++){
                            float a=30.19f-k*10,b=a-9.86f,y=k==0?28.08f:k==1?36.75f:45.33f;
                            float h=y+(k==0?3.34f:k==1?2.5f:2.27f);
                            Beam(V(edge,y,s*a),V(edge,h,s*b),.14f,Vein,34,4);
                        }
                        Lace(P(mid-s*4.8f,29.38f*s),P(mid+s*4.8f,29.38f*s),27.82f,1.54f,1.19f);
                        if(start>0 || i!=0)Lace(P(mid-s*4.8f,19.32f*s),P(mid+s*4.8f,19.32f*s),36.66f,1.76f,1.29f);
                    }
                    if(i==0 && start<0){
                        Lace(P(start,9.62f*s),P(-71.54f,9.62f*s),45.48f,1.44f,1.22f);
                        Lace(P(-69.67f,9.62f*s),P(start+9.6f,9.62f*s),45.48f,1.44f,1.22f);
                    }else Lace(P(mid-s*4.8f,9.62f*s),P(mid+s*4.8f,9.62f*s),45.48f,1.44f,1.22f);
                }
            }
            void Flight(Vector3 first,Vector3 last,int steps){
                var run=last-first;run.y=0;
                var side=Vector3.Cross(run.normalized,U)*.73f;
                if(!far){
                    for(int i=0;i<steps;i++){
                        var p=Vector3.Lerp(first,last,i/(float)steps);
                        var q=Vector3.Lerp(first,last,(i+1)/(float)steps);
                        var lip=H(p,q.y);
                        Face(lip-side,lip+side,q+side,q-side,Light);
                        Face(p-side,p+side,lip+side,lip-side,Rose);
                    }
                }else Face(first-side,first+side,last+side,last-side,Slab);
                for(int s=-1;s<=1;s+=2){
                    var a=first+s*side;var b=last+s*side;
                    Beam(a,b,.174f,Vein,34,4);
                    if(far)continue;
                    Beam(a+U,b+U,.056f,Bronze,41,4);
                    for(int j=0;j<=steps;j+=5){
                        var foot=Vector3.Lerp(a,b,j/(float)steps);
                        Beam(foot,foot+U,.046f,Bronze,41,4);
                    }
                }
            }
            void TerraceAccess(int side){
                // The lower walk runs under the flying arches. At the counter-fa莽ade a
                // return landing aligns each climb with a gap in the upper stone screen.
                float z=side*22.18f;
                Box(68.23f,1.86f,30.82f,31.21f,Slab,34,-31.55f,z);
                Box(1.68f,1.86f,37.04f,37.38f,Marble,34,-70.62f,z);
                Flight(V(-65.66f,31.21f,z),V(-69.84f,37.38f,z),30);
                Flight(V(-70.62f,37.38f,21.29f*side),V(-70.62f,45.98f,9.59f*side),42);
                Box(1.47f,1.17f,45.72f,45.98f,Slab,34,-70.62f,9.04f*side);
                if(far)return;
                for(int s=-1;s<=1;s+=2){
                    float rail=z+s*.85f;
                    Beam(V(-65.64f,32.13f,rail),V(2.51f,32.13f,rail),.064f,Bronze,41,4);
                    for(int j=0;j<=32;j++){
                        float x=-65.6f+j*2.125f;
                        Beam(V(x,31.15f,rail),V(x,32.13f,rail),.051f,Recess,41,4);
                    }
                }
                for(int k=-1;k<=1;k+=2){
                    float px=-70.62f+k*.68f;
                    Beam(V(px,30.44f,z+.57f),V(px,37.27f,z+.57f),.21f,Marble,34,4);
                    Beam(V(px,30.44f,z-.57f),V(px,37.27f,z-.57f),.21f,Marble,34,4);
                }
            }
            // Small stone dedication above the centre opening, in two lines of Roman capitals.
            void Dedication(Vector3 basePoint,string word){
                for(int i=0;i<word.Length;i++){
                    string lines;
                    switch(word[i]){
                        case 'M':lines="06644882";break;
                        case 'A':lines="077235";break;
                        case 'R':lines="0668855342";break;
                        case 'I':lines="176802";break;
                        case 'E':lines="06683502";break;
                        case 'N':lines="066228";break;
                        case 'S':lines="8663355202";break;
                        case 'C':lines="86633002";break;
                        default:lines="6817";break;
                    }
                    var p=basePoint+Z*((i-(word.Length-1)*.5f)*.393f);
                    for(int k=0;k<lines.Length;k+=2){
                        int j=lines[k]-'0',l=lines[k+1]-'0';
                        var a=p+Z*((j%3-1)*.13f)+U*(j/3*.172f);
                        var b=p+Z*((l%3-1)*.13f)+U*(l/3*.172f);
                        Band(a,b,-X,.039f,Recess);
                    }
                }
            }
            void Nave(){
                Box(136.57f,58.1f,-2,27.88f,Shell,34,-6.26f,0);
                Box(136.57f,38.57f,27.87f,36.62f,Marble,34,-6.26f,0);
                Box(136.57f,19.24f,36.59f,45.42f,Shell,34,-6.26f,0);
                for(int side=-1;side<=1;side+=2){
                    var end=V(62.02f,45.42f,9.61f*side);
                    var ridge=V(65.42f,47.79f,0);
                    var knee=V(62.02f,36.61f,9.61f*side);
                    Tri(end,knee,ridge,Marble);
                }
                for(int s=-1;s<=1;s+=2){
                    Aisle(-74.55f,8,s);
                    TerraceAccess(s);
                    Aisle(42.35f,2,s);
                    for(int k=0;k<3;k++){
                        float edge=k==0?29.39f:k==1?19.33f:9.67f;
                        float inner=k==0?19.17f:k==1?9.57f:0;
                        float bottom=k==0?27.97f:k==1?36.73f:45.57f;
                        float top=bottom+(k==0?3.26f:k==1?2.48f:2.22f);
                        float end=k<2?62.11f:65.42f;
                        var a=V(-74.61f,bottom,edge*s);var b=V(end,bottom,edge*s);
                        var c=V(end,top,inner*s);var d=V(-74.61f,top,inner*s);
                        if(s>0)Face(a,b,c,d,Slab);else Face(d,c,b,a,Marble);
                        Wall(P(-74.61f,edge*s),P(end,edge*s),bottom-.25f,bottom+.025f,Light);
                        if(!far){
                            for(int j=1;j<7;j++){
                                var u=Vector3.Lerp(a,d,j/7f)+U*.047f;
                                var v=Vector3.Lerp(b,c,j/7f)+U*.047f;
                                Band(u,v,U,.058f,Vein);
                            }
                        }
                    }
                    if(!far){
                        for(int j=0;j<8;j++){
                            float x=-74.55f+j*9.6f;
                            for(int k=1;k<=3;k++){
                                float p=x+k*2.4f;
                                Band(V(p,45.62f,s*9.6f),V(p,47.84f,0),U,.073f,Vein);
                            }
                        }
                    }
                }
            }
            void CrossingAisles(){
                Box(40.06f,74.52f,-2,32.31f,Shell,34,C,0);
                Box(19.72f,80.93f,30,45.41f,Marble,34,C,0);
                for(int s=-1;s<=1;s+=2){
                    var t=X*s;
                    // Each shortened transept arm terminates in a shallow polygonal chapel.
                    var a=P(C-9.78f*s,40.58f*s);var b=P(C+9.78f*s,40.58f*s);
                    var centre=P(C,s*40.59f);
                    Wall(a,b,-1.95f,45.47f,Shell,22);
                    Window(centre,t,13.83f,18.61f,40.86f,7);
                    Lace(a,b,45.45f,2.37f,1.42f);
                    var p=centre-t*7.5f;var q=centre-t*4.23f+Z*(4.63f*s);
                    var r=centre+t*4.23f+Z*(4.63f*s);var h=centre+t*7.5f;
                    var rim=new[]{p,q,r,h};
                    for(int j=0;j<3;j++){
                        var u=rim[j];var v=rim[j+1];var axis=(v-u).normalized;
                        var mid=(u+v)*.5f;
                        Wall(u,v,-2,21,Marble,18);
                        Window(mid,axis,j==1?4.37f:2.74f,3.23f,18.42f,3);
                        Tri(H(u,21),H(v,21),H(centre,22.51f),Slab);
                        Lace(u,v,21,1.4f,1.16f);
                    }
                    for(int k=-1;k<=1;k+=2){
                        float end=C+k*19.98f,inner=C+k*9.87f;
                        var corner=P(end,37.26f*s);var root=P(inner,37.26f*s);
                        if(k==s)Wall(root,corner,-1.99f,32.38f,Marble,18);
                        else Wall(corner,root,-1.99f,32.38f,Marble,18);
                        Window(P(C+k*14.92f,s*37.32f),t,5.83f,4.46f,28.97f,3);
                        for(int j=0;j<2;j++){
                            var pt=P(C+k*(j==0?21.39f:9.8f),s*(j==0?37.38f:40.48f));
                            float roof=j==0?33.58f:45.67f;
                            Box(3.52f,3.44f,-2,roof,Vein,34,pt.x,pt.z);
                            Block(pt+Z*(s*1.68f),t,1.73f,.47f,.3f,roof-.64f,Light,24);
                            Needle(pt,roof-.18f,j==0?15.24f:16.52f,1.28f);
                        }
                        Needle(P(C+k*18.13f,s*37.75f),31.56f,11.72f,.84f);
                        Needle(P(C+k*9.54f,s*28.76f),44.98f,15.66f,.9f);
                        var side=P(C+k*20.07f,33.12f*s);
                        Window(side,-Z*k,4.37f,3.97f,27.42f,3);
                        var outer=V(end,32.53f,s*37.45f);var upper=V(inner,37.77f,s*37.45f);
                        var innerLow=V(inner,45.63f,40.66f*s);
                        var tip=V(C,47.96f,40.66f*s);
                        if(k==s){
                            Face(upper,outer,outer-Z*(s*10),upper-Z*(s*10),Slab);
                            Face(tip,innerLow,innerLow-Z*(s*31.01f),tip-Z*(s*31.01f),Marble);
                        }else{
                            Face(outer,upper,upper-Z*(s*10),outer-Z*(s*10),Slab);
                            Face(innerLow,tip,tip-Z*(s*31.01f),innerLow-Z*(s*31.01f),Marble);
                        }
                        var f=H(tip,45.36f);
                        if(k==s)Tri(innerLow,tip,f,Marble,31);
                        else Tri(tip,innerLow,f,Marble,31);
                        if(!far){
                            for(int j=0;j<4;j++){
                                var endTop=Z*(s*j*9.6f);
                                Beam(innerLow-endTop,tip-endTop,.146f,Vein,34,4);
                                if(j<3){
                                    var o=H(innerLow-endTop,45.45f);
                                    var back=o-Z*(s*9.52f);
                                    Lace(back,o,45.48f,1.54f,1.29f);
                                    Window(P(C+k*9.92f,s*(35.32f-j*9.6f)), -Z*k,3.76f,38.48f,43.85f,3);
                                }
                            }
                            Lace(H(outer,0),H(upper,0),32.54f,1.46f,1.43f);
                        }
                        Flyer(outer+U*1.77f,upper+U*6.31f);
                        var e=P(C+k*9.76f,s*19.14f);
                        Needle(e,45.11f,15.46f,.9f);
                        Needle(P(C+k*9.78f,s*12.64f),45.11f,12.59f,.88f);
                    }
                }
            }
            void Apse(){
                // Three very tall choir windows return around the eastern polygon.
                var rim=new[]{P(61.55f,25.02f),P(76.61f,9.46f),P(76.61f,-9.46f),P(61.55f,-25.02f)};
                var centre=P(61.54f,0);
                for(int i=0;i<3;i++){
                    var a=rim[i];var b=rim[i+1];var t=(b-a).normalized;var n=Out(t);
                    var mid=(a+b)*.5f;
                    Wall(a,b,-2,30.18f,Shell,24);
                    Block(mid,t,(b-a).magnitude,.58f,.48f,2.46f,Vein);
                    Window(mid,t,i==1?12.7f:12.26f,5.12f,28.92f,6);
                    Tri(H(a,30.18f),H(b,30.18f),H(centre,46.59f),Slab);
                    Lace(a,b,30.18f,2.31f,1.35f);
                    for(int k=-1;k<=1;k+=2){
                        var wing=mid+t*(k*(i==1?7.74f:7.39f));
                        Block(wing,t,1.75f,1.3f,-1.98f,30.78f,Marble,17);
                        Needle(wing+n*.42f,30.42f,14.48f,.81f);
                        Flyer(H(wing,30.37f),H(Vector3.Lerp(wing,centre,.68f),42.23f));
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    var q=P(76.27f,s*8.97f);
                    Box(2.47f,2.86f,-1.99f,33.88f,Shell,34,q.x,q.z);
                    Needle(q,33.38f,15.11f,1.12f);
                    Needle(P(64.16f,8.41f*s),44.38f,14.71f,.86f);
                }
            }
            void Lantern(){
                // The octagonal tiburio leads to four flying stages around the lantern.
                var centre=P(C,0);
                var ring=Ring(8,11.85f,0,Pi/8,1,C);
                Drum(8,12.73f,11.84f,46.27f,50.31f,Vein,34,C);
                for(int i=0;i<8;i++){
                    var a=ring[i];var b=ring[(i+1)%8];var mid=(a+b)*.5f;
                    var t=(b-a).normalized;
                    Wall(a,b,49.15f,65.51f,Marble,35);
                    Window(mid,t,3.6f,53.27f,62.34f,2);
                    Block(mid,t,(b-a).magnitude,.48f,63.86f,64.42f,Light,37);
                    Needle(a,62.41f,13.67f,1.04f);
                    Beam(H(a,49.34f),H(a,64.87f),.79f,Shell,34,6);
                    Lace(a,b,65.5f,2.27f,1.18f);
                    var inner=Vector3.Lerp(a,centre,.59f);
                    Flyer(H(a,66.47f),H(inner,74.1f));
                }
                Loft(Ring(8,11.91f,65.5f,Pi/8,1,C),Ring(8,4.62f,73.94f,Pi/8,1,C),Vein);
                for(int x=-1;x<=1;x+=2)for(int s=-1;s<=1;s+=2){
                    var q=P(C+x*8.74f,s*8.67f);
                    Drum(6,1.81f,1.39f,46,65.16f,Shell,34,q.x,q.z);
                    Needle(q,64.87f,15.31f,1.39f);
                }
                var tip=Ring(8,4.76f,0,Pi/8,1,C);
                for(int j=0;j<8;j++){
                    var a=tip[j];var b=tip[(j+1)%8];
                    var mid=(a+b)*.5f;var t=(b-a).normalized;
                    Wall(a,b,73.66f,83.94f,Shell,48);
                    Window(mid,t,1.78f,74.92f,82.64f,2);
                    Beam(H(a,73.12f),H(a,84.44f),.41f,Light,0,5);
                    var peak=H(Vector3.Lerp(a,centre,.76f),98.7f);
                    Beam(H(a,84.26f),peak,.32f,Marble,34,5);
                    if(j%2==0)Needle(a,82.93f,9.55f,.56f);
                }
                Drum(8,5.27f,5.46f,83.12f,84,Light,0,C);
                Drum(8,4.12f,1.15f,83.97f,98.79f,Marble,34,C);
                Drum(8,1.62f,1.25f,98.75f,101.63f,Light,0,C);
                Drum(8,1.27f,.61f,101.62f,103.74f,Vein,34,C);
                // Small gilded silhouette, including the raised arm and the slender staff.
                int first=m.V.Count;
                Drum(8,.79f,.83f,103.63f,104.34f,Gilt,5,C);
                Loft(Ring(8,.94f,104.34f,0,.86f,C+.17f),Ring(8,.39f,106.24f,0,1,C-.12f),Gilt,5);
                Drum(8,.39f,.51f,106.21f,107.44f,Gilt,5,C-.12f);
                Beam(V(C-.21f,107.17f,.14f),V(C-.92f,107.91f,1.11f),.17f,Gilt,5,6);
                Beam(V(C-.15f,107.16f,-.17f),V(C-.67f,106.91f,-1.03f),.18f,Gilt,5,6);
                Drum(8,.34f,.28f,107.43f,108.17f,Gilt,5,C-.21f);
                Drum(8,.39f,.125f,108.13f,108.5f,Gilt,5,C-.21f);
                Beam(V(C-.68f,104.43f,-1.02f),V(C-.68f,108.48f,-1.02f),.052f,Gilt,5,5);
                for(int i=first;i<m.V.Count;i++)m.SetLamp(i,187);
            }
            public void Build(){
                Nave();CrossingAisles();Apse();Facade();Lantern();
            }
        }
    }
}
