using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        void KowloonMusea(){
            // Drawing datum 22.2945 N, 114.1745 E. The site anchor sits inside the podium.
            new DocksideForm(m,glass,origin+V(-30.865f,0,11.1195f),far).Build();
        }
        sealed class DocksideForm:Form {
            const int Stone=0xd6c8b2,Champagne=0xb59b7e,Rail=0x8ba5b1,Shadow=0x57453b;
            const int Warm=0xffdeb0,Blue=0x547083,DarkGlass=0x2c424b,Bronze=0x947454;
            readonly Batch panes;
            readonly bool far;
            static readonly Vector3 U=Vector3.up;
            public DocksideForm(Batch target,Batch glazing,Vector3 centre,bool distant):base(target,centre){
                panes=glazing;far=distant;
            }
            static Vector3 P(float x,float z)=>V(x,0,z);
            static Vector3 H(Vector3 p,float y){p.y=y;return p;}
            static Vector3 N(Vector3 a,Vector3 b)=>Vector3.Cross(b-a,U).normalized;
            void Gain(int first,int gain){
                for(int i=first;i<m.V.Count;i++)m.SetLamp(i,(byte)gain);
            }
            void Wall(Vector3 a,Vector3 b,float y,float top,int tint,int kind=0,int gain=255,float row=0,float bay=0){
                int start=m.V.Count;
                if(kind==3 || kind==4){
                    float w=(b-a).magnitude;
                    m.Face(World(H(a,y)),World(H(b,y)),World(H(b,top)),World(H(a,top)),tint,kind,w,3.9f,3.9f*row,1.65f*bay);
                }else Quad(H(a,y),H(b,y),H(b,top),H(a,top),tint,kind);
                if(gain<255)Gain(start,gain);
            }
            void Pane(Vector3 a,Vector3 b,float y,float top){
                if(!far && panes!=null)panes.Face(World(H(a,y)),World(H(b,y)),World(H(b,top)),World(H(a,top)),0x91b6c4,18);
            }
            void Edge(Vector3 a,Vector3 b,float y,float thick,float d,int tone,int kind=41){
                var mid=(a+b)*.5f;
                Box((b-a).magnitude,d,y,y+thick,tone,kind,mid.x,mid.z,Mathf.Atan2(b.z-a.z,b.x-a.x));
            }
            // Smooth only the bends. Retain the original straight shopfronts between tangencies.
            Vector3[] Bend(float r,params Vector3[] p){
                var v=new List<Vector3>();
                for(int i=0;i<p.Length;i++){
                    Vector3 a=p[(i+p.Length-1)%p.Length],b=p[i],c=p[(i+1)%p.Length];
                    float span=Mathf.Min(r,.34f*Mathf.Min((a-b).magnitude,(c-b).magnitude));
                    var x=b+(a-b).normalized*span;var z=b+(c-b).normalized*span;
                    int count=r==2.5f || r<1.9f?1:2;
                    if(Vector3.Dot((b-a).normalized,(c-b).normalized)>.974f){v.Add(b);continue;}
                    for(int j=0;j<=count;j++){
                        float t=(float)j/count,q=1-t;v.Add(q*q*x+2*q*t*b+t*t*z);
                    }
                }
                return v.ToArray();
            }
            static Vector3[] Move(Vector3[] p,float delta){
                var a=new Vector3[p.Length];
                for(int i=0;i<p.Length;i++){
                    var u=N(p[(i+p.Length-1)%p.Length],p[i]);var v=N(p[i],p[(i+1)%p.Length]);
                    a[i]=p[i]+(u+v)*(delta/Mathf.Max(.5f,1+Vector3.Dot(u,v)));
                }
                return a;
            }
            // Ear clipping keeps the court and the concave ARTUS elbow clear of roof triangles.
            static float Cross(Vector3 a,Vector3 b,Vector3 c)=>Vector3.Cross(b-a,c-a).y;
            void Cap(Vector3[] p,float y,int colour,bool down=false){
                var rem=new List<Vector3>(p);
                while(rem.Count>2){
                    bool cut=false;
                    for(int i=0;i<rem.Count;i++){
                        var a=rem[(i+rem.Count-1)%rem.Count];var b=rem[i];var c=rem[(i+1)%rem.Count];
                        if(Cross(a,b,c)<=.00001f)continue;
                        bool inside=false;
                        foreach(var s in rem){
                            if(s==a || s==b || s==c)continue;
                            if(Cross(a,b,s)>=0 && Cross(b,c,s)>=0 && Cross(c,a,s)>=0){inside=true;break;}
                        }
                        if(inside)continue;
                        m.Tri(World(H(a,y)),World(H(down?c:b,y)),World(H(down?b:c,y)),colour,41);
                        rem.RemoveAt(i);cut=true;break;
                    }
                    if(!cut)throw new System.InvalidOperationException("MUSEA deck outline "+y+" m");
                }
            }
            void Band(Vector3[] p,float y,float top,int colour,int kind=41,int gain=255,int row=0){
                float bay=0;
                for(int i=0;i<p.Length;i++){
                    var a=p[i];var b=p[(i+1)%p.Length];
                    Wall(a,b,y,top,colour,kind,gain,row,bay);
                    bay+=(b-a).magnitude/1.65f;
                }
            }
            void Shelf(Vector3[] inner,Vector3[] outer,float y,int colour,bool down=false){
                for(int i=0;i<inner.Length;i++){
                    int j=(i+1)%inner.Length;
                    var a=H(inner[i],y);var b=H(inner[j],y);var c=H(outer[j],y);var d=H(outer[i],y);
                    if(down)Quad(a,b,c,d,colour,41);else Quad(d,c,b,a,colour,41);
                }
            }
            // Dot lettering set in front of the curved display boxes. Each disc faces the street.
            void Sign(Vector3 a,Vector3 b,float y,float width){
                var d=(b-a).normalized;var n=N(a,b);var o=H((a+b)*.5f,y);
                float scale=width/15;
                Vector3 At(float x,float h)=>o+(-x*d+h*U)*scale;
                void Dot(float x,float h){
                    var p=At(x,h);float r=.365f*scale;
                    int start=m.V.Count;
                    if(far)Quad(p-r*(d+U),p+r*(d-U),p+r*(d+U),p+r*(U-d),Warm,5);
                    else for(int k=0;k<8;k++){
                        float q=k*Mathf.PI/4,w=(k+1)*Mathf.PI/4;
                        m.Tri(World(p),World(p+r*(d*Mathf.Cos(q)+U*Mathf.Sin(q))),World(p+r*(d*Mathf.Cos(w)+U*Mathf.Sin(w))),Warm,5);
                    }
                    Gain(start,far?160:201);
                }
                for(int j=0;j<=6;j++){
                    Dot(-6,j);Dot(.7f,j);Dot(5.5f,j);
                    if(j!=3)Dot(-5.25f+Mathf.Abs(j-3)*1.03f,j);
                }
                Dot(-5.25f,3);
                foreach(float x in new[]{.7f,5.5f}){Dot(x-1,5.25f);Dot(x-1,0);Dot(x+1,0);}
                void Stroke(float x,float h,float xx,float hh){
                    var p=At(x,h-2.8f);var q=At(xx,hh-2.8f);var r=Vector3.Cross(q-p,n).normalized*(far?.095f:.071f)*scale;
                    int first=m.V.Count;Quad(p-r,p+r,q+r,q-r,0xffdda5,5);Gain(first,162);
                }
                void Letter(float x,params float[] seq){
                    for(int j=2;j<seq.Length;j+=2)Stroke(seq[j-2]+x,seq[j-1],seq[j]+x,seq[j+1]);
                }
                Letter(-6.65f,0,0,0,1.65f,.78f,.67f,1.56f,1.65f,1.56f,0);
                Letter(-3.6f,0,1.65f,0,.3f,.25f,0,1.07f,0,1.35f,.3f,1.35f,1.65f);
                Letter(-.7f,1.35f,1.6f,.28f,1.6f,0,1.3f,.22f,.92f,1.15f,.71f,1.34f,.37f,1.05f,0,0,0);
                Letter(2.16f,1.32f,1.65f,0,1.65f,0,0,1.32f,0);Letter(2.16f,0,.78f,1.06f,.78f);
                Letter(5.04f,0,0,.74f,1.65f,1.5f,0);Letter(5.04f,.32f,.58f,1.21f,.58f);
            }
            void Garden(Vector3 a,Vector3 b,float y,float high,int key,bool tall=false){
                var n=N(a,b);float length=(b-a).magnitude;
                Wall(a,b,y,high,0x405729);
                int count=Mathf.Max(1,Mathf.RoundToInt(length/(far?4.6f:1.07f)));
                int rows=tall?(far?2:10):1;
                for(int j=0;j<rows;j++)for(int k=0;k<count;k++){
                    int t=(k*67+key*79+j*17)%97;
                    float low=y+(high-y)*j/rows,top=y+(high-y)*(j+1)/rows;
                    float h=tall?.09f:.21f+.0079f*t;
                    float r=Mathf.Sin(k*.76f+j*.64f)+Mathf.Sin(k*.44f-j*.9f)+t*.009f;
                    int tint=r<-.3f?0x254427:r<.65f?0x47642e:r<1.3f?0x667f37:0x809244;
                    var p=Vector3.Lerp(a,b,(float)k/count)+n*(.045f+.0013f*t);
                    var q=Vector3.Lerp(a,b,(float)(k+1)/count)+n*(.045f+.0013f*t);
                    if(!tall)Quad(H(p,low-h),H(q,low-h*.49f),H(q,top),H(p,top),tint);
                    if(tall){
                        Wall(p+n*.012f,q+n*.012f,low,top,tint,5,61+(int)(29*Mathf.Cos(j*.71f)));
                    }
                    if(!far && t%3==0){
                        var tip=H((p+q)*.5f+n*.28f,low-h-.31f);
                        m.Tri(World(H(p,top-.2f)),World(tip),World(H(q,top)),tint);
                    }
                }
            }

            void Display(Vector3 a,Vector3 b,float y,float h,int key){
                var n=N(a,b);var d=(b-a).normalized;float len=(b-a).magnitude;
                int count=Mathf.Max(1,Mathf.RoundToInt(len/2.3f));
                int tint=key%3==0?0xb49469:key%3==1?0xa4c2c8:0xdcc9a5;
                Wall(a,b,y,h,DarkGlass,18);
                for(int j=0;j<count;j++){
                    var x=Vector3.Lerp(a,b,(float)j/count)+n*.06f;
                    var z=Vector3.Lerp(a,b,(float)(j+1)/count)+n*.06f;
                    int gain=108+(key*59+j*33)%69;
                    Wall(x+d*.08f,z-d*.08f,y+.25f,h-.27f,tint,5,far?gain*67/100:gain);
                    if(far)continue;
                    Edge(x+n*.25f-d*.082f,x+n*.25f+d*.082f,y,h-y,.53f,Shadow);
                    if(j%3==1)Wall(x+n*.1f,z+n*.1f,y+1.7f,y+4.65f,0x786451,41);
                }
                Pane(a+n*.52f,b+n*.52f,y,h);
                if(!far){
                    Edge(a+n*.49f,b+n*.49f,y+4.6f,.16f,.42f,Champagne);
                    Edge(a+n*.49f,b+n*.49f,y+.08f,.23f,.64f,Bronze);
                    Wall(a+n*.56f,b+n*.56f,h-.47f,h-.31f,Warm,5,126);
                }
            }

            void Podium(){
                // Keep the centre of the north-east porte-cochere clear up to the soffit.
                var p=Bend(2.5f,P(-56,-13),P(-29,6),P(-5,15),P(23,19),P(38,18.5f),P(53,14),P(66,24),
                    P(64,43),P(84,49),P(101,47.4f),P(103,17.5f),P(110,9),P(115,-38),P(89,-53),
                    P(69,-62),P(56,-66.5f),P(18,-68),P(-18,-70),P(-28,-63),P(-52,-64.6f));
                var ground=Bend(1.85f,P(-54,-14),P(-28,4.5f),P(-4,13.5f),P(22,17.5f),P(38,17),P(53,12),
                    P(66,22),P(68,40),P(71,40),P(73,13),P(89,9),P(104,11),P(109,7),P(113,-37),
                    P(88,-51.5f),P(55,-65),P(17,-66.5f),P(-17,-68.5f),P(-27,-61.5f),P(-50,-62.8f));
                Band(ground,-2.4f,.15f,Shadow);
                for(int i=0;i<ground.Length;i++){
                    var a=ground[i];var b=ground[(i+1)%ground.Length];var n=N(a,b);
                    float len=(b-a).magnitude;
                    if(len<4 || (a.x>66 && b.x>66 && b.z>9)){
                        if(len>5 && a.x>66 && b.x>66){
                            Wall(a,b,.15f,13,DarkGlass,18);
                            Wall(a+n*.07f,b+n*.07f,1,5.7f,0xb49b77,5,73);
                            Wall(a+n*.09f,b+n*.09f,7,7.24f,Warm,5,131);
                        }else Wall(a,b,.15f,13,Stone,41);
                        continue;
                    }
                    int count=Mathf.CeilToInt(len/16);
                    for(int j=0;j<count;j++){
                        var x=Vector3.Lerp(a,b,(float)j/count);var z=Vector3.Lerp(a,b,(float)(j+1)/count);
                        var d=(z-x).normalized;
                        if(a.z>7 && b.z>8 && (x+z).x<87){
                            Wall(x,z,.15f,13,0x293237,18);Garden(x+n*.12f,z+n*.12f,5.7f,12.8f,i);
                            Wall(x+n*.14f,z+n*.14f,1,4.8f,0x846d55,5,44);
                        }else Display(x,z,.15f,13,i+j);
                        Edge(x-d*.35f+n*.43f,x+d*.35f+n*.43f,.08f,12.92f,1.22f,Stone,34);
                    }
                }
                Cap(p,13,Shadow,true);
                var prev=p;
                for(int tier=0;tier<6;tier++){
                    float y=13+4*tier;
                    float pull=new[]{0f,-.12f,.45f,1.48f,1.76f,3.1f}[tier];
                    var ring=new Vector3[p.Length];
                    for(int k=0;k<p.Length;k++){
                        var q=p[k]-P(29,-14);
                        ring[k]=p[k]-P(q.x/84,q.z/55)*pull;
                    }
                    if(tier>0)Shelf(prev,ring,y,Champagne,tier!=1);
                    if(far)Band(ring,y,y+.63f,0x968573);
                    else{
                        Band(ring,y,y+.41f,Champagne);
                        Band(ring,y+.41f,y+.63f,Shadow);
                    }
                    for(int i=0;i<ring.Length;i++){
                        var a=ring[i];var b=ring[(i+1)%ring.Length];var n=N(a,b);
                        var q=(a+b)*.5f;float len=(a-b).magnitude;
                        bool window=(tier>3 && ((q.x<-22 && q.z>-31) || (q.x>55 && q.z<-22) || q.z>11))
                            || (tier==3 && q.z<-59 && q.x<14) || (tier==2 && q.z>7 && q.x<0);
                        if(window){
                            Wall(a,b,y+.63f,y+4,Blue,4,154,tier+2,i*13);
                            if(!far && len>4){
                                int cnt=Mathf.CeilToInt(len/1.8f);
                                for(int j=0;j<cnt;j++){
                                    var x=Vector3.Lerp(a,b,(float)j/cnt)+n*.07f;
                                    Box(.09f,.13f,y+.63f,y+4,Champagne,41,x.x,x.z);
                                }
                            }
                        }else{
                            Wall(a,b,y+.63f,y+4,Stone,41);
                            if(!far && len>1)Wall(a+n*.044f,b+n*.044f,y+1.92f,y+1.973f,0xab9780,41);
                        }
                        if(len>4 && ((q.z>0 && q.x<67 && tier>0 && tier<=4) || (q.z<-28 && tier==2) || (q.x<-49 && tier>1)))
                            Garden(a+n*.19f,b+n*.19f,y+3.4f,y+4.09f,i+tier);
                        if(len>5 && (tier==0 || tier==2 || tier==3 || tier==5)){
                            for(int j=0;j<2;j++){
                                var x=Vector3.Lerp(a,b,j*.54f);var z=Vector3.Lerp(a,b,j*.54f+.36f);
                                Wall(x+n*.05f,z+n*.05f,y+.22f,y+.407f,Warm,5,118);
                            }
                        }
                    }
                    prev=ring;
                }
                Cap(prev,37,0xb4aa97);
                // Green walls at the Regent end and at the hotel drop-off.
                Garden(P(-54.35f,-50),P(-56.8f,-15),7.4f,22.3f,31,true);
                Garden(P(64.8f,44.6f),P(84,50.55f),12.96f,29,4,true);
                Garden(P(84,50.55f),P(101,48.8f),12.96f,29,9,true);
                Sign(P(65,45.12f),P(84,51.07f),18.9f,14);
                // Projecting, double-height glass bays with gold dot letters.
                void Portal(Vector3 a,Vector3 b,float w){
                    var n=N(a,b);float y=13,h=22.9f;
                    Wall(a,b,y,h,0x365963,18);
                    Wall(a-n*3,a,y,h,0x648286,18);Wall(b,b-n*3,y,h,0x648286,18);
                    Edge(a-n*1.45f,b-n*1.45f,y-.04f,.39f,3.22f,Bronze);
                    Edge(a-n*1.45f,b-n*1.45f,h-.28f,.32f,3.22f,Champagne);
                    if(!far)for(int j=0;j<12;j++){
                        var q=Vector3.Lerp(a,b,j/12f)+n*.08f;
                        Box(.091f,.092f,y,h,0x9b9079,41,q.x,q.z);
                        Wall(q+n*.05f,q+n*.05f+(b-a)*.004f,y+.55f,h-.5f,Warm,5,53);
                    }
                    Sign(a+n*.32f,b+n*.32f,16.58f,w);
                }
                Portal(P(-50,-6),P(-32,6),13.8f);
                Portal(P(96,-51.6f),P(78,-60.8f),13.5f);
                Portal(P(38,21.3f),P(55,16.15f),12.7f);
                Portal(P(39,-69.73f),P(27,-70.4f),10);
                // A paved return and deep bronze porte-cochere over the marked drive.
                Edge(P(65,43),P(84,49),12.46f,.61f,2.25f,Bronze);
                Edge(P(84,49),P(100,47.9f),12.46f,.61f,2.25f,Bronze);
                for(int j=0;j<4;j++){
                    float z=14+8*j;
                    Box(1.3f,1.3f,-.6f,13,Champagne,41,98.8f,z);
                    Box(3.3f,3.3f,11.91f,13,Champagne,41,98.8f,z);
                    if(!far)for(int i=0;i<5;i++){
                        int first=m.V.Count;Drum(8,.28f,.28f,12.82f,12.96f,Warm,5,74+i*5,z);Gain(first,129);
                    }
                }
                Box(33,20,12.69f,12.85f,Bronze,41,83,33,.081f);
                for(int i=0;i<5;i++)Wall(P(66+i*6.5f,41.8f+i*.52f),P(72+i*6.5f,42.28f+i*.52f),12.55f,12.7f,Warm,5,114);
            }
            // The stepped harbour frontage has a single low bridge below a taller inhabited span.
            void Homes(Vector3[] p,int count,float baseY,float pitch,int first,bool wave){
                var wall=Move(p,-1.16f);
                Cap(p,baseY,Shadow,true);
                for(int k=0;k<count;k++){
                    float y=baseY+k*pitch;
                    var edge=(Vector3[])p.Clone();
                    if(wave){
                        for(int j=0;j<edge.Length;j++){
                            var v=p[j];var n=N(p[(j+p.Length-1)%p.Length],p[(j+1)%p.Length]);
                            if(n.z<-.24f){
                                float t=Mathf.Sin(v.x*.34f+k*.66f+.55f*Mathf.Sin(k*1.72f));
                                float pull=Mathf.Clamp01((t+.41f)*1.86f);
                                if(v.x>51 && v.x<112)edge[j]+=P(.426f,-.905f)*(pull*2.24f);
                                else edge[j]+=n*(pull*1.61f);
                            }
                        }
                    }
                    Band(wall,y,y+pitch,0x425361,3,192,k+first);
                    var inset=far?edge:Move(edge,-.17f);
                    Shelf(wall,edge,y,0x786553,true);
                    if(!far)Band(edge,y,y+.53f,0xc6afa0);
                    else Band(edge,y,y+.78f,0xb3a292);
                    if(!far){
                        Shelf(inset,edge,y+.53f,Bronze);
                        Shelf(wall,inset,y+.55f,0x9a8978);
                    }
                    if(!far)Band(inset,y+.53f,y+1.38f,0x526877,18);
                    if(!far)Band(inset,y+1.38f,y+1.47f,Champagne);
                    for(int j=0;j<edge.Length;j++){
                        var a=edge[j];var b=edge[(j+1)%edge.Length];float len=(b-a).magnitude;
                        var n=N(a,b);
                        if(n.z<-.2f && len>3.5f && (k+j)%4!=0)
                            Wall(a+n*.033f,b+n*.033f,y+.377f,y+.511f,Warm,5,96);
                        if(far || len<4)continue;
                        int bays=Mathf.RoundToInt(len/4.55f);
                        for(int i=0;i<bays;i++){
                            var q=Vector3.Lerp(wall[j],wall[(j+1)%wall.Length],(float)i/bays);
                            Edge(q,q+n*.69f,y+1.44f,pitch-1.44f,.116f,Shadow);
                        }
                    }
                }
                float top=baseY+count*pitch;
                Cap(wall,top,0xb8aa99);Band(wall,top,top+.57f,Champagne);
            }
            void Artus(){
                var west=Bend(2.3f,P(-48,-16),P(-31,-3),P(-25,-3.1f),P(-21,-42),P(-15,-46),P(26,-43.15f),P(27.5f,-65),P(-17,-68),P(-30,-59),P(-45,-60));
                var middle=Bend(2.3f,P(-9,-45.35f),P(26,-43),P(27.5f,-65),P(-7.55f,-67.3f));
                var east=Bend(3,P(43.8f,-41.9f),P(105,-13),P(114.5f,-33),P(110,-35.14f),P(106,-37.02f),P(102,-38.91f),P(98,-40.79f),P(94,-42.67f),P(90,-44.55f),P(86,-46.43f),P(82,-48.31f),P(78,-50.19f),P(74,-52.07f),P(70,-53.95f),P(66,-55.83f),P(62,-57.71f),P(58,-59.59f),P(54,-61.47f),P(49.8f,-63.35f));
                var bridge=Bend(1.95f,P(-9,-45.35f),P(43.84f,-41.73f),P(49.7f,-63.45f),P(39,-64.18f),P(27.5f,-65),P(18,-65.9f),P(6,-66.15f),P(-7.55f,-67.3f));
                void Flutes(Vector3[] shell,float y,float top){
                    Band(shell,y,top,0x718b98,4,168,8);
                    Cap(shell,top,Shadow);
                    for(int i=0;i<shell.Length;i++){
                        var a=shell[i];var b=shell[(i+1)%shell.Length];var n=N(a,b);
                        int count=Mathf.RoundToInt((b-a).magnitude/(far?2.8f:1.35f));
                        for(int j=0;j<count;j++){
                            var q=Vector3.Lerp(a,b,(float)j/count)+n*.13f;
                            if(far)Wall(q-(b-a).normalized*.122f,q+(b-a).normalized*.122f,y,top,Stone);
                            else Edge(q-n*.23f,q+n*.23f,y,top-y,.184f,Stone);
                        }
                    }
                }
                Flutes(west,37,44);Flutes(east,37,45.25f);
                Homes(west,2,44,4,10,false);
                Homes(middle,3,52,10f/3,12,false);
                Homes(bridge,4,62,3.65f,15,true);
                Homes(east,12,45.25f,3.92f,10,true);
                var link=Bend(1.4f,P(24,-46),P(46,-45),P(49,-61),P(26,-62));
                Cap(link,50,Shadow,true);Band(link,50,50.69f,Champagne);
                Cap(link,50.69f,Rail);Band(link,50.69f,53.6f,0x91afbb,18);Band(link,53.6f,53.96f,Stone);
                Cap(link,53.96f,0x74999f);
                if(!far)for(int i=0;i<8;i++)for(int j=0;j<8;j++){
                    var a=P(27.2f+2*i,-62+j*2.12f);var v=P(0,2.09f);var u=P(1.97f,0);
                    int k=(i*7+j*3)%11;float y=61.91f-k*.031f;
                    Quad(H(a,y),H(a+u,y+.06f),H(a+u+v,y+.04f),H(a+v,y-.02f),k<4?0x877666:k<7?0xa5a599:0x484d4c,41);
                }
                // At the high end the pale screen wraps three staggered plant enclosures.
                for(int j=0;j<3;j++){
                    float x=56+j*18,z=-49+j*8.5f;
                    Box(17.4f,13,92.27f,96-j*.39f,Stone,34,x,z,.441f);
                    if(!far)for(int i=0;i<8;i++){
                        float y=92.59f+i*.31f;
                        Edge(P(x-4.7f,z-9.55f),P(x+10.17f,z-2.54f),y,.075f,.18f,Bronze);
                    }
                }
            }

            void Roof(){
                // Garden terraces, oval skylight, service canopies and planted pergolas.
                var west=Bend(3,P(-50,-14),P(-28,1),P(-5,10),P(2,5),P(-11,-11),P(-30,-19),P(-46,-26));
                Band(west,36.95f,39.95f,Blue,4,167,7);Band(west,39.95f,40.6f,Stone);Cap(west,40.6f,0x879457);
                var garden=Bend(2.8f,P(67,39),P(82,44),P(97,43),P(98,18),P(72,11));
                Band(garden,36.91f,37.65f,Champagne);Cap(garden,37.65f,0x728148);
                Box(37,24,36.98f,37.34f,0x657844,0,12,-21,.07f);
                Box(31,8,37.33f,37.55f,0x86aeb4,18,13,-27,.07f);
                for(int i=0;i<5;i++){
                    float x=41+i*10,z=-26+i*4.78f;
                    Box(9.5f,8,36.97f,39.5f,Champagne,41,x,z,.44f);
                    Box(9.69f,8.21f,39.5f,39.82f,Stone,41,x,z,.44f);
                    if(!far)for(int j=-1;j<=1;j++)Drum(10,1.36f,1.32f,39.8f,40.38f,DarkGlass,41,x+2.88f*j,z+1.36f*j);
                }
                // Planters, terrace pavilions and repeated slatted sunshades on the inhabited roof.
                void Terrace(float x,float z,float w,float d,float y,float angle){
                    Box(w,d,y,y+.43f,Rail,41,x,z,angle);
                    Box(w-.5f,d-.5f,y+.42f,y+.59f,0x6e8348,0,x,z,angle);
                    var mid=P(x,z);
                    for(int side=-1;side<=1;side+=2){
                        var a=mid+Rotate(P(-w*.46f,d*.39f*side),angle);
                        var b=mid+Rotate(P(w*.46f,d*.39f*side),angle);
                        Edge(a,b,y+.59f,.54f,1.55f,side<0?0x416135:0x4d6c39,0);
                        if(far)continue;
                        for(int k=0;k<6;k++){
                            var q=Vector3.Lerp(a,b,k/5f);
                            Drum(7,1.15f,.49f,y+.97f,y+2.6f+k%3*.27f,k%2==0?0x416137:0x69914b,0,q.x,q.z);
                        }
                    }
                }
                Terrace(12,-55,31,12,76.6f,.065f);
                Terrace(-34,-36,13,35,52,.071f);
                Terrace(-13,-55,9,12,52,.071f);
                Terrace(79,-2,22,8,37,.43f);
                Terrace(51,-9,21,6,37,.43f);
                Terrace(-7,-38,20,6,37,.08f);
                Terrace(-13,-21,9,21,37,.08f);
                Terrace(13,6,18,10,37,.12f);
                for(int k=0;k<3;k++){
                    float x=5+9*k;
                    Box(8.6f,8,37.01f,40.44f,0x5f7c82,4,x,-4,.072f);
                    Box(8.99f,8.7f,40.44f,40.82f,Stone,41,x,-4,.072f);
                    if(!far)for(int j=0;j<8;j++)
                        Box(.28f,8,40.82f,41.02f,Champagne,41,x-3.7f+1.05f*j,-4,.072f);
                }
                int n=far?12:32;
                for(int j=0;j<3;j++){
                    float y=37+j*1.55f;
                    int first=m.V.Count;
                    Drum(n,10-j*1.8f,8.2f-j*1.8f,y,y+1.55f,0x91a9ae,5,32,3,.65f);Gain(first,54+j*13);
                    Drum(n,8.37f-j*1.8f,8.37f-j*1.8f,y+1.53f,y+1.71f,Champagne,41,32,3,.65f);
                }
                for(int i=0;i<n;i++){
                    float q=i*2*Mathf.PI/n;
                    Vector3 Rim(float r,float y)=>V(32+r*Mathf.Cos(q),y,3+.65f*r*Mathf.Sin(q));
                    Beam(Rim(10.21f,37),Rim(4.7f,41.89f),.099f,Champagne,41,3);
                }
                for(int i=0;i<34;i++){
                    float x=i<11?-44+i*3.1f:i<22?71+(i%5)*5:-4+(i-22)*2.72f;
                    float z=i<11?-13+i*1.47f:i<22?20+(i%3)*8:-15+(i%3)*2.6f;
                    float y=i<11?40.6f:i<22?37.65f:37.34f;
                    float h=1.4f+i%4*.26f;
                    if(!far)Drum(5,.12f,.12f,y,y+h,Shadow,0,x,z);
                    Drum(far?3:6,1.87f,1.12f,far?y:y+h-.38f,y+h+1.57f,i%3==1?0x59753d:0x395c35,0,x,z);
                }
            }
            public void Build(){Podium();Artus();Roof();}
        }
    }
}
