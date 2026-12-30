using UnityEngine;
using System.Collections.Generic;

namespace ReCivil {
    public sealed partial class Landmark {
        void CausewayTimes(){
            new RussellForm(m,glass,origin,far).Build();
        }
        sealed class RussellForm:Form {
            const float Pi=Mathf.PI;
            const int Stone=0xd4b79f,Peach=0xbf9b86,Pearl=0xe7d4bd,Brown=0x836656;
            const int Sea=0x527483,Midnight=0x253741,Frame=0x435561,Amber=0xffd491;
            readonly Batch panes;readonly bool far;
            static readonly Vector3 U=Vector3.up,X=Vector3.right,Z=Vector3.forward;
            public RussellForm(Batch b,Batch g,Vector3 o,bool distant):base(b,o,22.65f*Mathf.Deg2Rad){panes=g;far=distant;}
            static Vector3 P(float x,float z)=>V(x,0,z);
            static Vector3 H(Vector3 p,float y){p.y=y;return p;}
            static Vector3 N(Vector3 a,Vector3 b)=>Vector3.Cross(b-a,U).normalized;
            void Power(int first,int gain){for(int i=first;i<m.V.Count;i++)m.SetLamp(i,(byte)gain);}
            void Line(Vector3 a,Vector3 b,float r,int tint,int gain){
                int first=m.V.Count;Beam(a,b,r,tint,5,3);Power(first,gain);
            }
            void Side(Vector3 a,Vector3 b,float y,float h,int c,int kind=42,int gain=255){
                int first=m.V.Count;Quad(H(a,y),H(b,y),H(b,h),H(a,h),c,kind);
                if(gain!=255)Power(first,gain);
            }
            void Edge(Vector3 a,Vector3 b,float y,float top,float depth,int c,int kind=41){
                var p=(a+b)*.5f;Box((a-b).magnitude,depth,y,top,c,kind,p.x,p.z,Mathf.Atan2(b.z-a.z,b.x-a.x));
            }
            void Window(Vector3 a,Vector3 b,float y,float top,int bays,int floors,float bay,float row,int c,int gain){
                int start=m.V.Count;
                m.Face(World(H(a,y)),World(H(b,y)),World(H(b,top)),World(H(a,top)),c,3,1.65f*bays,3.9f*floors,3.9f*row,1.65f*bay);
                Power(start,gain);
            }
            void Pane(Vector3 a,Vector3 b,float y,float top){
                if(!far && panes!=null)panes.Face(World(H(a,y)),World(H(b,y)),World(H(b,top)),World(H(a,top)),0x88aabb,18);
            }
            static float Turn(Vector3 a,Vector3 b,Vector3 c)=>Vector3.Cross(b-a,c-a).y;
            static Vector3[] Clockwise(params Vector3[] p){
                float area=0;for(int i=0;i<p.Length;i++)area+=Vector3.Cross(p[i],p[(i+1)%p.Length]).y;
                if(area<0)System.Array.Reverse(p);return p;
            }
            // Concave plans leave the office elbow, atrium walls and service ramp free of fan caps.
            void Deck(Vector3[] p,float y,int tint,bool down=false){
                var rem=new List<Vector3>(p);
                while(rem.Count>2){
                    bool cut=false;
                    for(int i=0;i<rem.Count;i++){
                        var a=rem[(i+rem.Count-1)%rem.Count];var b=rem[i];var c=rem[(i+1)%rem.Count];
                        if(Turn(a,b,c)<.0001f)continue;
                        bool inside=false;
                        foreach(var u in rem){
                            if(u==a || u==b || u==c)continue;
                            if(Turn(a,b,u)>=0 && Turn(b,c,u)>=0 && Turn(c,a,u)>=0){inside=true;break;}
                        }
                        if(inside)continue;
                        m.Tri(World(H(a,y)),World(H(down?c:b,y)),World(H(down?b:c,y)),tint,41);
                        rem.RemoveAt(i);cut=true;break;
                    }
                    if(!cut)throw new System.InvalidOperationException("Russell Street terrace");
                }
            }
            void RingWall(Vector3[] p,float y,float top,int c,int kind=42){
                for(int j=0;j<p.Length;j++)Side(p[j],p[(j+1)%p.Length],y,top,c,kind);
            }
            // Display typefaces drawn with small metal strokes. Positive u reads to the right
            // from a viewer outside the oriented side. All strokes share the sign's supply.
            void Word(Vector3 a,Vector3 b,float y,float high,string word,int c,int gain){
                var n=N(a,b);var d=(a-b).normalized;float pitch=(b-a).magnitude/word.Length;
                bool large=word[0]>127;
                float weight=large?.033f:.062f;
                for(int i=0;i<word.Length;i++){
                    var left=H(b,y)+d*pitch*(i+.1f);
                    void Draw(params int[] seq){
                        Vector3 At(int k)=>left+d*(pitch*.08f*seq[k])+U*(high*.1f*seq[k+1]);
                        for(int j=2;j<seq.Length;j+=2){
                            var p=At(j-2);var q=At(j);var w=(q-p).normalized;
                            var s=Vector3.Cross(n,w)*Mathf.Min(high,pitch)*weight;
                            int k=m.V.Count;Quad(p-s,q-s,q+s,p+s,c,5);Power(k,gain);
                        }
                    }
                    switch(word[i]){
                        case 'T':Draw(0,10,10,10);Draw(5,10,5,0);break;
                        case 'I':Draw(2,10,8,10);Draw(5,10,5,0);Draw(2,0,8,0);break;
                        case 'M':Draw(0,0,0,10,5,4,10,10,10,0);break;
                        case 'E':Draw(10,10,0,10,0,0,10,0);Draw(0,5,8,5);break;
                        case 'S':Draw(10,9,8,10,2,10,0,8,1,6,9,4,10,2,8,0,2,0,0,1);break;
                        case 'Q':Draw(3,0,0,3,0,7,3,10,7,10,10,7,10,3,7,0,3,0);Draw(6,3,10,-1);break;
                        case 'U':Draw(0,10,0,2,2,0,8,0,10,2,10,10);break;
                        case 'A':Draw(0,0,5,10,10,0);Draw(2,4,8,4);break;
                        case 'R':Draw(0,0,0,10,8,10,10,8,8,5,0,5);Draw(5,5,10,0);break;
                        case '時':
                            Draw(0,1,0,9,3,9,3,1,0,1);Draw(0,5,3,5);Draw(4,8,10,8);Draw(7,10,7,6);
                            Draw(4,6,10,6);Draw(4,4,10,4);Draw(9,6,9,0,7,0);Draw(5,3,6,2);break;
                        case '代':
                            Draw(4,10,0,5);Draw(2,7,2,0);Draw(3,5,10,7);Draw(5,10,6,5,7,2,9,0,10,2);Draw(8,10,9,9);break;
                        case '廣':
                            Draw(5,10,6,9);Draw(10,9,2,9,2,3,0,0);Draw(3,7,10,7);Draw(5,8,5,6,8,6,8,8);
                            Draw(3,5,10,5);Draw(4,2,4,4,9,4,9,2,4,2);Draw(6,5,6,2);Draw(4,3,9,3);Draw(5,1,3,0);Draw(8,1,10,0);break;
                        case '場':
                            Draw(0,7,3,7);Draw(1,9,1,2);Draw(0,2,3,3);Draw(4,6,4,10,9,10,9,6,4,6);
                            Draw(4,8,9,8);Draw(3,5,10,5);Draw(6,5,3,2);Draw(5,4,10,4,9,0,8,0);Draw(7,4,4,0);Draw(9,4,6,0);break;
                    }
                }
            }

            // The east and west shafts have different dog legs and office cores.
            // Upper offices keep the same numbered panes in both distance variants.
            void Offices(bool east){
                var p=east?Clockwise(P(83,6.6f),P(80.3f,10.7f),P(64,10.6f),P(60.7f,6.4f),P(60.4f,-3.9f),
                    P(52.5f,-14),P(30.2f,-13.9f),P(26.8f,-17),P(26.9f,-32.6f),P(30.2f,-35.7f),P(62,-35.6f),P(83,-9.2f)):
                    Clockwise(P(-45.8f,15.4f),P(-46,-8.2f),P(-17.6f,-35.7f),P(15.7f,-35.7f),P(19.6f,-32.1f),P(19.5f,-16.6f),
                    P(15.7f,-13.8f),P(-8,-13.7f),P(-22.7f,1),P(-22.4f,14.9f),P(-25.4f,18.7f),P(-42.6f,18.7f));
                float max=east?193.9f:168.8f,baseY=east?68:71.525f;
                int count=east?33:25,plant=east?15:12,bay=east?0:102;
                if(!east)RingWall(p,68,baseY,Peach);
                float rim=baseY+count*3.525f+2.325f;
                for(int j=0;j<p.Length;j++){
                    var a=p[j];var b=p[(j+1)%p.Length];var n=N(a,b);
                    var along=(b-a).normalized;float length=(b-a).magnitude;
                    bool front=n.z>.95f && (east?a.x>59:a.x< -20);
                    bool blind=Mathf.Abs(n.x)>.97f && (east?a.x>80:a.x< -43);
                    bool chamfer=length<6;
                    float close=blind?length*.51f:front?length*.45f:0;
                    var l=a+along*(east?0:close);var r=b-along*(east?close:0);
                    int bays=Mathf.Max(1,Mathf.RoundToInt((r-l).magnitude/1.65f));
                    float y=baseY;
                    for(int f=0;f<count;f++){
                        bool services=f==plant;
                        float pitch=services || f==0 || f==count-1?4.30f:3.525f;
                        float low=y+.14f,high=y+(services?3.33f:2.025f);
                        if(chamfer && !front && !blind && length<4.25f)Side(a,b,y,y+pitch,Stone);
                        else{
                            if(f==0)Side(a,b,y,low,Peach);
                            if(close>0)Side(east?r:a,east?b:l,low,high,Stone);
                            if(services){
                                Side(l,r,low,high,Midnight,41);
                                if(!far)for(int k=1;k<8;k++){
                                    float yy=low+k*.392f;Side(l+n*.075f,r+n*.075f,yy,yy+.082f,Frame,41);
                                }
                            }else{
                                Window(l,r,low,high,bays,1,bay,f+(east?14:15),front?0x496879:Sea,175);
                                if(!far)for(int q=2;q<bays;q+=2){
                                    var u=Vector3.Lerp(l,r,(float)q/bays)+n*.035f;
                                    Side(u-along*.03f,u+along*.03f,low,high,Frame,41);
                                }
                            }
                            Side(a,b,high,y+pitch+(f==count-1?0:.14f),f%5==3?0xd1b49c:Stone);
                            if(!far){
                                Side(a+n*.045f,b+n*.045f,high,high+.088f,Pearl);
                                if(f%3==0)Side(a+n*.023f,b+n*.023f,y+pitch-.061f,y+pitch,Brown);
                            }
                        }
                        y+=pitch;
                    }
                    bay+=bays;
                    Side(a,b,rim,max-1.52f,front || blind?Stone:Midnight,41);
                    if(!far && !front && !blind)for(int i=0;i<6;i++){
                        float yy=rim+.34f+i*.54f;
                        if(yy<max-1.66f)Side(a+n*.09f,b+n*.09f,yy,yy+.1f,Frame,41);
                    }
                    Side(a,b,max-1.52f,max-.77f,Peach);
                    Edge(a,b,max-.77f,max-.61f,.34f,Pearl);
                }
                Deck(p,max-.79f,0x736d65);
                // Recessed mechanical roof with an access penthouse and paired fan banks.
                float x=east?44:0;
                Box(14,7,max-.81f,max-.21f,Frame,41,x,-24);
                for(int i=0;i<4;i++){
                    float xx=x+(i-1.5f)*3.35f;
                    Box(2.95f,5.9f,max-.21f,max-.13f,0x899293,41,xx,-24);
                    if(!far)for(int k=-1;k<=1;k+=2)for(int q=-4;q<=4;q++)
                        Box(.15f,2.26f,max-.13f,max-.07f,Frame,41,xx+q*.29f,-24+k*1.35f);
                }
                Box(6,10,max-.81f,max-.18f,0xae9f91,41,east?72:-34,3);
                foreach(var edge in new[]{P(east?71:-34,5),P(x,-27)}){
                    Box(.58f,.58f,max-.82f,max-.17f,Frame,41,edge.x,edge.z);
                    Box(.31f,.31f,max-.17f,max,0x71221d,0,edge.x,edge.z);
                    m.ObstructionHead(World(V(edge.x,max-.085f,edge.z)));
                }
            }

            void Podium(){
                var plaza=Clockwise(P(-46,-8.2f),P(-17.6f,-35.7f),P(62,-35.6f),P(83,-9.2f),P(83,6.6f),P(80.3f,10.7f),
                    P(64,10.6f),P(60.7f,6.4f),P(32.4f,6.4f),P(27.4f,12.4f),P(26.5f,15.6f),P(24.8f,18.4f),
                    P(22.3f,20.5f),P(19.6f,21.8f),P(15.6f,27.4f),P(2.6f,27.6f),P(.2f,30.4f),P(-34.6f,30.2f),P(-46,15.3f));
                Deck(plaza,68,0x8c857a);Deck(plaza,6.6f,Brown,true);
                for(int j=0;j<plaza.Length;j++){
                    var a=plaza[j];var b=plaza[(j+1)%plaza.Length];
                    var n=N(a,b);var d=(b-a).normalized;
                    float len=(b-a).magnitude;
                    if(a==P(32.4f,6.4f)){Arch();continue;}
                    bool display=a.x>63 && n.z>.95f;
                    bool rear=n.z<-.96f;
                    int bays=Mathf.Max(1,Mathf.RoundToInt(len/1.66f));
                    for(int f=0;f<12;f++){
                        float y=6.6f+f*5.116667f,top=6.6f+(f+1)*5.116667f;
                        bool lights=(a.x<0 && n.z>.9f && f>=5) || (rear && f>6) || (n.x>.95f && f>4);
                        if(lights){
                            float across=len*.23f;
                            var l=a+across*d;var r=b-across*d;
                            Side(a,l,y,top,Stone);Side(r,b,y,top,Stone);
                            Window(l,r,y,y+3.83f,Mathf.Max(1,bays/2),1,j*13,f+1,0x405b68,140);
                            Side(l,r,y+3.83f,top,Stone);
                        }else{
                            Side(a,b,y,top-.49f,f%3==0?0xc6a18e:0xcdaa91);
                            Side(a,b,top-.49f,top,Pearl);
                            if(!display && len>13 && (n.z<-.1f || n.x<-.6f)){
                                for(int k=1;k<=3;k++){
                                    var l=Vector3.Lerp(a,b,k*.25f)+n*.046f;
                                    Side(l-d*.49f,l+d*.49f,y+.74f,y+3.92f,Frame,41);
                                }
                            }
                        }
                        if(!far){
                            for(int k=1;k<=3 && !lights;k++)
                                Side(a+n*.02f,b+n*.02f,y+k*1.18f,y+k*1.18f+.036f,0x947665);
                            if(len>6 && !lights)for(int k=2;k<bays;k+=2){
                                var mid=a+d*(len*k/bays)+n*.031f;
                                Side(mid-d*.014f,mid+d*.014f,y,top,0xa38068);
                            }
                        }
                    }
                }
                // Lower service storey follows the through drive under the west wing.
                var ground=Clockwise(P(-34,-19.6f),P(-17,-35),P(61.7f,-34.9f),P(82.1f,-8.9f),P(82.1f,6.2f),P(79.9f,9.9f),
                    P(64.5f,9.9f),P(60.7f,6.4f),P(60.7f,-2.4f),P(32.4f,-2.4f),P(32.4f,6.4f),P(26.8f,12.1f),
                    P(24.2f,17.8f),P(19.1f,21.2f),P(15.3f,26.6f),P(2.3f,26.6f),P(-.1f,29.6f),P(-31,29.4f),P(-34,17));
                for(int j=0;j<ground.Length;j++){
                    var a=ground[j];var b=ground[(j+1)%ground.Length];
                    var n=N(a,b);var d=(b-a).normalized;float length=(b-a).magnitude;
                    bool dock=n.x<-.97f && a.x< -33;
                    if(dock){
                        Side(a,b,-1,6.6f,Brown);
                        for(int k=0;k<4;k++){
                            float z=-14+k*8;
                            var s=P(-34.12f,z-2.8f);var t=P(-34.12f,z+2.8f);
                            Side(s,t,0,4.73f,Frame,41);
                            if(!far)for(int g=1;g<19;g++)Side(s+n*.036f,t+n*.036f,g*.24f,g*.24f+.04f,Steel,41);
                            Edge(s+n*.16f,t+n*.16f,4.82f,5.18f,.65f,Midnight);
                            Side(s+n*.5f,t+n*.5f,4.83f,4.92f,Amber,5,118);
                            foreach(var p in new[]{s,t})Box(.54f,.54f,-.13f,1.24f,Gold,41,p.x-.55f,p.z);
                        }
                        continue;
                    }
                    int bays=Mathf.Max(1,Mathf.RoundToInt(length/1.64f));
                    Side(a,b,-1,.34f,Brown);
                    Window(a,b,.34f,5.63f,bays,1,j*24,0,0x425665,207);
                    Side(a,b,5.63f,6.6f,Frame,41);
                    Side(a+n*.09f,b+n*.09f,5.68f,5.79f,Amber,5,162);
                    if(!far){
                        Pane(a+n*.24f,b+n*.24f,.36f,5.62f);
                        for(int k=0;k<bays;k++){
                            var p=a+d*(length*k/bays)+n*.25f;
                            Box(.14f,.14f,.26f,5.68f,0x67564c,41,p.x,p.z);
                        }
                        Side(a+n*.27f,b+n*.27f,3.6f,3.71f,Gold,41);
                    }
                }
                foreach(float x in new[]{34,40,53,59}){
                    Drum(far?6:12,.69f,.69f,-.4f,6.6f,Stone,42,x,5.11f);
                    Drum(8,.88f,.88f,.1f,.41f,Brown,41,x,5.11f);
                    Drum(8,.98f,.98f,5.97f,6.58f,Gold,41,x,5.11f);
                }
                var wing=Clockwise(P(-17.6f,-35.7f),P(-46,-8.2f),P(-46,-3),P(-51.4f,-2.8f),P(-56.8f,-7.6f),P(-57.7f,-13.9f),
                    P(-62.2f,-18.5f),P(-62.4f,-27.4f),P(-54.8f,-35.8f));
                Deck(wing,18.4f,0x968574);Deck(wing,6.63f,Brown,true);
                for(int j=0;j<wing.Length;j++){
                    var a=wing[j];var b=wing[(j+1)%wing.Length];var n=N(a,b);
                    if(n.x>.6f && n.z>.6f)continue;
                    Side(a,b,6.63f,7.1f,Brown);Side(a,b,7.1f,14.4f,Stone);
                    Side(a,b,14.4f,17,Peach);Side(a,b,17,18.4f,Stone);
                    var c=(a+b)*.5f+n*.04f;var d=(b-a).normalized;
                    Side(c-d,c+d,14.78f,16.56f,Midnight,41);
                }
                Box(7,14,-.4f,6.64f,Brown,42,-53,-22);
                foreach(var p in new[]{P(-51,-5.3f),P(-54,-13),P(-28,-31),P(-29,-27),P(-54,-32),P(-44,12),P(-44,-4)})
                    Drum(8,.62f,.62f,-.3f,6.66f,Stone,42,p.x,p.z);
                Word(P(-23,-35.95f),P(-37,-35.95f),10.3f,1.68f,"TIMES SQUARE",Midnight,70);
                Word(P(-26,-36.02f),P(-34,-36.02f),8.02f,1.47f,"時代廣場",Midnight,68);
                Box(19,9,67.93f,69.45f,0x88766c,41,2,10);
                for(int i=-1;i<2;i++)Box(4.9f,6,69.44f,69.84f,Frame,41,2+i*5.8f,10);
            }

            void Arch(){
                const float cx=46.55f,rad=10.45f,spring=34.18f;
                int seg=far?14:28;
                Vector3 Arc(int j,float r,float z){
                    float a=Pi*(1-(float)j/seg);return V(cx+r*Mathf.Cos(a),spring+r*Mathf.Sin(a),z);
                }
                Side(P(32.4f,6.4f),P(cx-rad,6.4f),6.6f,48,Stone);
                Side(P(cx+rad,6.4f),P(60.7f,6.4f),6.6f,48,Stone);
                Side(P(32.4f,6.4f),P(60.7f,6.4f),48,68,Peach);
                for(int q=0;q<4;q++)Side(P(32.4f,6.45f),P(60.7f,6.45f),48.05f+q*5,48.51f+q*5,Pearl);
                // Recessed arched curtain, radial transoms and warm ledges behind the outer skin.
                Side(P(cx-rad,5.28f),P(cx+rad,5.28f),6.6f,11.32f,Midnight,41);
                Window(P(cx-rad,5.28f),P(cx+rad,5.28f),11.32f,spring,14,6,68,2,0x304859,168);
                var center=V(cx,spring,5.28f);
                for(int i=0;i<seg;i++){
                    var p=Arc(i,rad,6.4f);var q=Arc(i+1,rad,6.4f);
                    Quad(p,q,H(q,48),H(p,48),Stone,42);
                    var a=Arc(i,rad,5.28f);var b=Arc(i+1,rad,5.28f);
                    m.Tri(World(center),World(b),World(a),0x344e61,41);
                    Quad(q,p,a,b,Brown,41);
                    for(int k=0;k<3;k++){
                        float r=rad-.16f+k*.38f,z=6.91f-k*.16f;
                        Quad(Arc(i,r,z),Arc(i+1,r,z),Arc(i+1,r+.38f,z),Arc(i,r+.38f,z),k==0?Brown:k==1?Pearl:Peach,42);
                    }
                    if(!far){
                        Beam(center+Z*.24f,a+Z*.24f,.061f,Steel,41,3);
                        for(int k=1;k<6;k++)Beam(Arc(i,rad*k/6,5.52f),Arc(i+1,rad*k/6,5.52f),.052f,Steel,41,3);
                        Line(Arc(i,rad-.3f,6.73f),Arc(i+1,rad-.3f,6.73f),.068f,Amber,115);
                    }
                }
                foreach(int sign in new[]{-1,1}){
                    float x=cx+sign*rad;
                    var l=P(x,5.28f);var r=P(x,6.4f);
                    Side(sign<0?r:l,sign<0?l:r,6.6f,spring,Brown);
                    for(int k=0;k<3;k++)Box(.38f,1.54f-k*.32f,6.6f,spring,k==0?Brown:k==1?Pearl:Peach,42,x+sign*(.03f+k*.38f),6.14f);
                }
                for(int i=0;i<=14;i++)Box(.109f,.25f,6.6f,spring,Frame,41,cx+rad*(i/7f-1),5.61f);
                for(int i=0;i<=12;i++){
                    float yy=11.32f+i*(spring-11.32f)/12;
                    Box(2*rad,.23f,yy,yy+.12f,Steel,41,cx,5.59f);
                }
                Pane(P(cx-rad,5.75f),P(cx+rad,5.75f),6.6f,spring);
                Box(27.7f,5.4f,6.18f,6.97f,Brown,41,cx,7.41f);
                Side(P(32.7f,10.13f),P(60.4f,10.13f),6.32f,6.53f,Amber,5,161);
                for(int k=-6;k<=6;k++)Box(.132f,5.1f,6.05f,6.23f,Gold,41,cx+k*2.04f,7.46f);
                foreach(int sign in new[]{-1,1}){
                    float x=cx+sign*9;
                    Word(P(x-4.32f,10.16f),P(x+4.32f,10.16f),6.54f,.62f,"TIMES SQUARE",Gold,187);
                }
                DrumSign(V(cx,8.9f,10.32f),4.1f,0x654735);
                Word(P(cx-3.33f,10.39f),P(cx+3.33f,10.39f),8.1f,1.45f,"時代廣場",Amber,182);
                // Stone corner, visitor sign and the return-facing street display.
                string title="時代廣場";
                for(int j=0;j<4;j++)
                    Word(P(70.21f,10.86f),P(74.16f,10.86f),38.5f-4.3f*j,3.45f,title[j].ToString(),0xf3eed4,190);
                Word(P(64.62f,10.88f),P(79.85f,10.88f),20.84f,1.79f,"TIMES SQUARE",0xe2e7dc,184);

            }
            void DrumSign(Vector3 p,float r,int c){
                int seg=far?16:36;
                Vector3 At(int i,float radius)=>p+X*(Mathf.Cos(2*Pi*i/seg)*radius)+U*(Mathf.Sin(2*Pi*i/seg)*radius);
                for(int i=0;i<seg;i++){
                    var a=At(i,r);var b=At(i+1,r);
                    m.Tri(World(p),World(a),World(b),c,41);
                    Quad(a,b,b-Z*.55f,a-Z*.55f,Brown,41);
                    Quad(a,At(i,r+.29f),At(i+1,r+.29f),b,Pearl,41);
                }
            }

            // The former bronze installation has given way to a chamfered LED case with
            // interlocking blue hoops. The dial is a static graphic on the display.
            void Clock(){
                const float x=94,z=21.4f;
                var p=Clockwise(P(x-5.3f,z-2.1f),P(x-3,z-4.4f),P(x+3,z-4.4f),P(x+5.3f,z-2.1f),
                    P(x+5.3f,z+2.1f),P(x+3,z+4.4f),P(x-3,z+4.4f),P(x-5.3f,z+2.1f));
                RingWall(p,-.3f,.54f,Frame,41);
                int first=m.V.Count;RingWall(p,.54f,8.55f,0x2eabdb,5);Power(first,143);
                RingWall(p,8.55f,8.86f,Midnight,41);Deck(p,8.86f,Midnight);
                for(int j=0;j<p.Length;j++){
                    var a=p[j];var b=p[(j+1)%p.Length];var n=N(a,b);var d=(a-b).normalized;
                    float len=(a-b).magnitude;
                    if(len<4)continue;
                    var center=H((a+b)*.5f+n*.069f,5.26f);
                    float radius=len*.37f;
                    void Tick(Vector3 u,Vector3 v,float w,int tint){
                        var s=Vector3.Cross(n,(v-u).normalized)*w;
                        Quad(u-s,v-s,v+s,u+s,tint,41);
                    }
                    for(int t=0;t<60;t++){
                        float phi=2*Pi*t/60;
                        var v=d*Mathf.Sin(phi)+U*Mathf.Cos(phi);
                        var h=d*Mathf.Cos(phi)-U*Mathf.Sin(phi);
                        if(t%5!=0){
                            if(!far)Tick(center+v*radius*.951f,center+v*radius,.014f,0x297aa2);
                            continue;
                        }
                        var line=center+v*radius*.78f;
                        string glyph=new[]{"XII","I","II","III","IV","V","VI","VII","VIII","IX","X","XI"}[t/5];
                        for(int q=0;q<glyph.Length;q++){
                            var c=line+h*((q-.5f*(glyph.Length-1))*.17f);
                            var l=c+v*.191f;var r=c-v*.191f;
                            if(glyph[q]=='I')Tick(l,r,.026f,Midnight);
                            else{
                                Tick(l-h*.074f,glyph[q]=='V'?r:r+h*.076f,.026f,Midnight);
                                Tick(l+h*.074f,glyph[q]=='V'?r:r-h*.076f,.026f,Midnight);
                            }
                        }
                    }
                    Tick(center,center+(U*.422f-d*.76f)*radius,.055f,Midnight);
                    Tick(center,center+(U*.48f+d*.367f)*radius,.079f,Midnight);
                    var f=H((a+b)*.5f+n*.051f,1.24f);
                    Word(f+d*(len*.45f),f-d*(len*.45f),1.24f,.56f,"TIMES SQUARE",White,160);
                }
                Vector3 originDial=V(x,10.85f,z);
                for(int j=0;j<4;j++){
                    var axis=j==0?X:j==1?Z:j==2?(X+Z).normalized:(X-Z).normalized;
                    float r=j==0?2.29f:j==1?2.08f:j==2?1.6f:.95f;
                    int seg=far?16:30;
                    Vector3 At(int i)=>originDial+(axis*Mathf.Cos(2*Pi*i/seg)+U*Mathf.Sin(2*Pi*i/seg))*r;
                    for(int i=0;i<seg;i++)Line(At(i),At(i+1),.15f,0x164daf,68);
                }
                Box(.19f,.19f,8.86f,13,0x1b4591,41,x,z);
            }

            void Court(){
                // Paving remains below the pedestrian sweeps. Keep the entire west
                // vehicular passage free of horizontal mesh at street level.
                var court=Clockwise(P(15.8f,26.93f),P(19.24f,21.24f),P(24.34f,17.96f),P(26.93f,12.25f),
                    P(32.51f,6.31f),P(32.53f,-2.35f),P(60.54f,-2.35f),P(60.55f,6.27f),
                    P(64.68f,10.03f),P(80,10.01f),P(82.24f,6.3f),P(82.26f,-6.8f),
                    P(99.31f,14.39f),P(100.1f,17.32f),P(102.2f,19.7f),P(102.35f,24.6f),
                    P(99,28.48f),P(92.4f,28.46f),P(89.45f,25.97f));
                Deck(court,.035f,0xafa297);RingWall(court,-.22f,.035f,0x867a72);
                if(!far)for(int i=0;i<10;i++){
                    float z=7.26f+i*1.92f;
                    float x=i<3?32.65f:28.2f-(i-3)*1.23f;
                    float stop=i<2?60.38f:81.8f+(i-2)*1.1f;
                    Quad(V(x,.043f,z),V(stop,.043f,z),V(stop,.043f,z-.072f),V(x,.043f,z-.072f),0x86796e,41);
                }
                // Central vestibule, glazed revolving door surrounds and suspended cornice.
                for(int k=-1;k<=1;k++){
                    float x=46.55f+k*5.1f;
                    Drum(12,2.08f,2.08f,3.65f,4.08f,0x836747,41,x,.15f);
                    Drum(10,.136f,.136f,.04f,3.72f,Gold,41,x,.15f);
                    for(int i=0;i<4;i++){
                        var v=Polar(1.91f,0,i*Pi*.5f+.55f);var a=P(x,.15f);var b=a+v;
                        Pane(a,b,.13f,3.63f);Edge(a,b,.05f,.16f,.09f,Gold);
                        Edge(a,b,3.54f,3.66f,.09f,Gold);
                        Box(.092f,.092f,.12f,3.62f,Steel,41,b.x,b.z);
                    }
                }
                // Double-height screen on the splayed retail corner.
                var l=P(60.1f,6.86f);var r=P(63.63f,11.04f);var n=N(l,r);
                Edge(l,r,9.12f,23.78f,.95f,Frame);
                Side(l+n*.51f,r+n*.51f,9.62f,23.26f,0x8a83a7,5,106);
                Side(l+n*.55f,r+n*.55f,13.07f,13.38f,0xffd7ce,5,112);
                Word(l+n*.58f,r+n*.58f,13.74f,1.05f,"TIMES",0xf5e5d1,150);
                Word(l+n*.58f,r+n*.58f,12.02f,.77f,"SQUARE",0xf5e5d1,150);
                // Exposed stone courses trace the half-round dining-room bay.
                for(int k=0;k<6;k++){
                    float y=37.2f+k*5.12f;
                    for(int i=0;i<10;i++){
                        Vector3 At(int q){
                            float theta=1.23f-.151f*q;return P(17.78f+9.91f*Mathf.Cos(theta),12.32f+9.91f*Mathf.Sin(theta));
                        }
                        var a=At(i);var b=At(i+1);var outward=N(a,b);
                        if(k!=5)Window(a,b,y,y+4.33f,1,1,51+i,8+k,0x304e5e,156);
                        Edge(a+outward*.14f,b+outward*.14f,y-.18f,y+.12f,.62f,Pearl);
                        if(k==5)continue;
                        Side(a,b,y+4.33f,y+4.96f,Brown);
                        Side(a+outward*.47f,b+outward*.47f,y-.11f,y+.035f,Amber,5,142);
                    }
                }
                foreach(float x in new[]{34,59}){
                    Box(1.45f,1.45f,.04f,.56f,Peach,42,x,13);
                    Drum(9,.51f,.43f,.53f,1.13f,0x49613e,42,x,13);
                }
            }

            public void Build(){
                Podium();Offices(true);Offices(false);Clock();Court();
            }
        }
    }
}
