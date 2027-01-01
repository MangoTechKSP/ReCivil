using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Batch {
        // The two top corners of a swept curtain have independent bay addresses.
        internal void CurtainFace(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,int style,
            float u0,float u1,float u2,float u3,float v0,float v1){
            Face(a,b,c,d,tint,style,u1-u0,v1-v0,v0,u0);
            uv[uv.Count-2]=new Vector2(u2,v1);
            uv[uv.Count-1]=new Vector2(u3,v1);
        }
    }

    // Hongqiao Road parcel of Shanghai ITC. X follows the two office
    // centres, Z points into the pedestrian court. All lengths in metres.
    public sealed partial class Landmark {
        void ThreeITC() {
            var model=new ITCForm(m,origin,yaw,glass,far);
            switch(l.Id) {
                case "SHITCB":model.Office(true);return;
                case "SHITCA":model.Office(false);return;
                case "SHITCAndaz":model.Hotel();return;
                case "SHITCMall":model.Maison();return;
            }
        }

        sealed class ITCForm : Form {
            readonly Batch windows;
            readonly bool near;
            const float Pi=Mathf.PI,Q=Pi*.5f;
            const int Alu=0xc3ced1,Nickel=0x83949f,Rail=0x455964,Stone=0xddd8c8;
            const int Granite=0xa7a59c,Tin=0x607482,Shadow=0x263944,Deck=0x79868c;
            const int Amber=0xd4b182,Copper=0xac8059,Ice=0xb4d7de;
            static readonly Vector3 Up=Vector3.up;
            public ITCForm(Batch batch,Vector3 at,float angle,Batch glass,bool distant):base(batch,at,angle){
                windows=glass;near=!distant;
            }
            static Vector3 H(Vector3 p,float y){p.y=y;return p;}
            static Vector3 Side(Vector3 p,int k){
                switch(k&3){
                    case 1:return V(p.z,p.y,-p.x);
                    case 2:return V(-p.x,p.y,-p.z);
                    case 3:return V(-p.z,p.y,p.x);
                    default:return p;
                }
            }
            void Glaze(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint){
                if(windows!=null && near)windows.Face(World(a),World(b),World(c),World(d),tint,18);
                else Quad(a,b,c,d,tint,18);
            }
            void Skin(Vector3[] a,Vector3[] b,int col,int style,bool clear=false,int start=0){
                for(int i=0;i<a.Length;i++){
                    int j=(i+1)%a.Length;
                    if(clear)Glaze(a[i],a[j],b[j],b[i],col);
                    else Quad(a[i],a[j],b[j],b[i],col,style,start);
                }
            }
            void Lid(Vector3[] points,int col,int style,bool reverse=false){
                var ctr=Vector3.zero;foreach(var p in points)ctr+=p;ctr/=points.Length;
                for(int i=0;i<points.Length;i++){
                    int j=(i+1)%points.Length;
                    m.Tri(World(ctr),World(points[reverse?j:i]),World(points[reverse?i:j]),col,style);
                }
            }
            void Lip(Vector3[] path,float radius,int col,int sides=4){
                for(int i=0;i<path.Length;i++)Beam(path[i],path[(i+1)%path.Length],radius,col,41,sides);
            }
            static Vector3[] At(Vector3[] a,float y){
                var r=new Vector3[a.Length];for(int i=0;i<a.Length;i++)r[i]=H(a[i],y);return r;
            }
            // Rounded rectangles follow a clockwise walk. The straight portions
            // and quarter circles meet at their tangencies, never at bevels.
            Vector3[] Round(float x,float z,float w,float d,float r,float y,float extra=0,float angle=0){
                int n=near?8:3;
                var result=new Vector3[(n+1)*4];
                for(int k=0;k<4;k++)for(int j=0;j<=n;j++){
                    float a=Q*j/n;
                    float u=((k&1)==0?w:d)*.5f-r;
                    float v=((k&1)==0?d:w)*.5f-r;
                    var p=V(u+(r+extra)*Mathf.Sin(a),y,v+(r+extra)*Mathf.Cos(a));
                    result[k*(n+1)+j]=V(x,0,z)+Rotate(Side(p,k),angle);
                }
                return result;
            }
            void Band(Vector3[] ring,float lo,float hi,int col,int style,bool cap=false,bool bottom=false){
                var lower=At(ring,lo);var upper=At(ring,hi);
                Skin(lower,upper,col,style);
                if(cap)Lid(upper,col,style);
                if(bottom)Lid(lower,col,style,true);
            }

            // Four independent structural petals meet at the face valleys.
            // The silver return curves across the full height of each face.
            float half,corner,peak,shoulder,lobby,depth;
            float Sweep(float height){
                float t=height/shoulder;
                return 1-Mathf.Clamp(.148f+.82f*(t-.345f)*(t-.345f),.145f,.5f);
            }
            float Taper(float height){
                float t=Mathf.Clamp01(height/peak);
                return .81f-1.55f*t+.36f*Mathf.Sin(t*Pi);
            }
            Vector3 Face(int k,float t,float h,float off){
                float s=Taper(h);
                float x=(half-corner)*(t*2-1);
                float z=half+s+off+1.08f*Mathf.Sin(Pi*t);
                return Side(V(x,h,z),k);
            }
            Vector3[] Wall(float height,float off,bool cap=false){
                int left=near?11:4,right=near?6:3,arc=near?7:3;
                var path=new List<Vector3>(4*(left+right+arc+3));
                float s=Sweep(height);
                float gap=(near?.40f:.34f)/(2*(half-corner));
                for(int k=0;k<4;k++){
                    for(int j=0;j<=left;j++)path.Add(Face(k,(s-gap)*j/left,height,off));
                    path.Add(Face(k,s-gap*.72f,height,off-.48f));
                    path.Add(Face(k,s+gap*.72f,height,off-.48f));
                    for(int j=0;j<=right;j++)path.Add(Face(k,Mathf.Lerp(s+gap,1,(float)j/right),height,off));
                    float r=corner+Taper(height)+off;
                    for(int j=1;j<arc;j++){
                        float a=Q*j/arc;
                        path.Add(Side(V(half-corner+r*Mathf.Sin(a),height,half-corner+r*Mathf.Cos(a)),k));
                    }
                }
                return path.ToArray();
            }
            void Course(float lo,float hi,float inset,float topInset,int tint,int style){
                Skin(Wall(lo,inset),Wall(hi,topInset),tint,style,false,(int)lo);
            }
            // Surface gradients follow the glass, independently of the moving
            // panel cuts. Hard normals remain on the three recessed returns.
            Vector3 PaneNormal(int k,float t,float h,int arcIndex,int arcs){
                float up=(1.55f-.36f*Pi*Mathf.Cos(Pi*h/peak))/peak;
                float bow=1.08f*Pi/(2*(half-corner));
                Vector3 n;
                if(arcIndex>=0){
                    // Share a half-angle normal at both tangencies. The
                    // opposite end of this arc starts the next face.
                    float a=Mathf.Lerp(Mathf.Atan(bow)*.5f,Q-Mathf.Atan(bow)*.5f,(float)arcIndex/arcs);
                    n=V(Mathf.Sin(a),up,Mathf.Cos(a));
                }else n=V(-bow*Mathf.Cos(Pi*t)*(t==0?.5f:1),up,1);
                return Rotate(Side(n.normalized,k),yaw);
            }
            // Each occupied floor maps to one row of the lit curtain wall.
            // Measure the bays on each face, so the moving seam cannot restart
            // the interior pattern and the corners keep their own pane count.
            void OfficeWindows(float lo,float hi,int row,float pitch,int tint,bool large){
                // A close bay spans the vision panel alone. A distant sheet also
                // contains the spandrels. Keep its row centres on the same datum
                // and use the narrower curtain aperture to account for the sill.
                float v0=3.9f*(near?row:row+.21f/pitch);
                float v1=near?3.9f*(row+1):v0+3.9f*(hi-lo)/pitch;
                var bottom=Wall(lo,near?.048f:0);
                var top=Wall(hi,near?.048f:0);
                int side=bottom.Length/4,arc=near?7:3;
                int straight=large?22:19,round=large?5:4;
                int reveal=near?11:4;
                float width=2*(half-corner);
                for(int k=0;k<4;k++){
                    var axis=Side(Vector3.right,k);
                    float first=(large?0:33)+k*(straight+round);
                    float Column(Vector3[] ring,int i){
                        float bay=i>=side-arc?straight+round*(i-side+arc)/(float)arc:
                            straight*(.5f+Vector3.Dot(axis,ring[k*side+i])/width);
                        return (first+bay)*1.65f;
                    }
                    Vector3 Normal(Vector3[] ring,int i){
                        int index=(k*side+i)%ring.Length;
                        var point=ring[index];
                        float t=.5f+Vector3.Dot(axis,point)/width;
                        // Use exactly the same value on the shared vertex.
                        if(i==side)return PaneNormal((k+1)&3,0,point.y,-1,arc);
                        return PaneNormal(k,i==0?0:t,point.y,i-side+arc,arc);
                    }
                    var low=Normal(bottom,0);var high=Normal(top,0);
                    for(int i=0;i<side;i++){
                        int j=k*side+i,next=(j+1)%bottom.Length;
                        m.CurtainFace(World(bottom[j]),World(bottom[next]),World(top[next]),World(top[j]),
                            tint,near?3:4,Column(bottom,i),Column(bottom,i+1),Column(top,i+1),Column(top,i),v0,v1);
                        var endLow=Normal(bottom,i+1);var endHigh=Normal(top,i+1);
                        if(i<reveal || i>=reveal+3){
                            int v=m.Normals.Count-4;
                            m.Normals[v]=low;m.Normals[v+1]=endLow;
                            m.Normals[v+2]=endHigh;m.Normals[v+3]=high;
                        }
                        low=endLow;high=endHigh;
                    }
                }
            }
            void Tenancies(Vector3[] lower,Vector3[] upper,int row,int levels,float pitch,int colour,int firstBay=0){
                float along=firstBay*1.65f;
                for(int i=0;i<lower.Length;i++){
                    int j=(i+1)%lower.Length;
                    float d=(lower[i]-lower[j]).magnitude;
                    float bays=d<pitch ? d/pitch : Mathf.RoundToInt(d/pitch);
                    m.Face(World(lower[i]),World(lower[j]),World(upper[j]),World(upper[i]),
                        colour,3,bays*1.65f,3.9f*levels,3.9f*row,along);
                    along+=bays*1.65f;
                }
            }
            void Curve(int k,float a,float b){
                float u=Sweep(a),v=Sweep(b),gap=.395f/(half-corner)*.5f;
                var p=Face(k,u-gap,a,.09f);var r=Face(k,v-gap,b,.09f);
                var q=Face(k,u+gap,a,.27f);var s=Face(k,v+gap,b,.27f);
                // A projecting diffuser with two lit returns keeps the four
                // reveals visible past the metal jambs at grazing angles.
                // Carry it across plant floors with the same joints as the glass.
                const int lens=0x96b3c4,cheek=0x859fac;
                float face=near?.51f:.56f;
                Vector3 Edge(float t,float level,float side,float projection){
                    float g=(near?.26f:.36f)/(2*(half-corner));
                    return Face(k,t+g*side,level,projection);
                }
                var l=Edge(u,a,-1,face);var h=Edge(u,a,1,face);
                var x=Edge(v,b,-1,face);var y=Edge(v,b,1,face);
                var c=Edge(u,a,-1,.128f);var d=Edge(v,b,-1,.128f);
                var e=Edge(u,a,1,.255f);var f=Edge(v,b,1,.255f);
                Quad(c,l,x,d,cheek,5);
                Quad(l,h,y,x,lens,5);
                Quad(h,e,f,y,cheek,5);
                if(Mathf.Abs(b-shoulder)<.001f){
                    // The crown valleys sit above the roof. Turn the lens
                    // inward across the sill so the petal lights meet it
                    // even when seen from the street.
                    var lift=Up*.39f;
                    var back=Side(Vector3.forward,k)*.34f;
                    var toLeft=x+lift-back;var toRight=y+lift-back;
                    Quad(x,y,toRight,toLeft,0x9ab7ca,5);
                    Quad(d,x,toLeft,d+lift,cheek,5);
                    // Recess the rear corner too. The right jamb projects
                    // farther out than the left and would fold over the lid.
                    Quad(y,f,f+lift-back*.5f,toRight,cheek,5);
                }
                if(!near)return;
                Quad(p,c,d,r,Rail,41);
                Quad(e,q,s,f,Nickel,41);
                Beam(q,s,.109f,Alu,41,5);
                Beam(p,r,.069f,Nickel,41,4);
            }
            void Pedestal(){
                float r=half+4.22f;
                var plinth=Round(0,0,2*r,2*r,corner+3,.22f);
                Band(plinth,-1.3f,.22f,Granite,34,true);
                var heel=Wall(.22f,-2.02f);
                Band(heel,.22f,1.16f,Rail,34);
                var glazing=Wall(1.16f,-2.02f);
                var crown=Wall(lobby,-1.8f);
                Skin(glazing,crown,0x476577,18,true);
                Skin(crown,Wall(lobby,0),Tin,41);
                Porch(2);Porch(0);
                if(!near)return;
                var service=Round(0,0,half*1.07f,half*.98f,2.9f,0);
                Band(service,.23f,lobby,0x826f62,34);
                // Recessed strips on the lobby ceiling, visible through glass.
                var soffit=Wall(lobby-.11f,-1.98f);
                Lid(soffit,Stone,41,true);
                for(int k=0;k<4;k++)for(int i=0;i<3;i++){
                    float reach=half-4.18f-i*2.11f;
                    var a=Side(V(-reach+.22f,lobby-.17f,reach),k);
                    var b=Side(V(reach-.22f,lobby-.17f,reach),k);
                    Beam(a,b,.072f,0xffdc95,5,4);
                }
                for(int k=0;k<4;k++){
                    float a=half-corner;
                    int count=(int)(2*a/2.45f);
                    for(int j=0;j<=count;j++){
                        float t=(float)j/count;
                        var p=Face(k,t,.25f,-2.01f);var q=Face(k,t,lobby,-1.765f);
                        Beam(p,q,j%5==0?.177f:.073f,Alu,41,5);
                    }
                    for(int j=-2;j<=2;j++){
                        var p=Side(V(j*a*.43f,1.16f,half-5.47f),k);
                        Drum(10,.67f,.78f,.23f,lobby,0xd2d2c8,42,p.x,p.z);
                    }
                    var line=Face(k,.5f,.24f,-.86f);
                    RevolvingDoor(line,Side(Vector3.forward,k),2.17f,4.93f,Alu);
                    for(int j=-2;j<=2;j++)if(j!=0){
                        var s=Side(V(j*3.87f,.22f,half+2.24f),k);
                        Drum(8,.138f,.113f,s.y,1.08f,Tin,41,s.x,s.z);
                        Drum(8,.122f,.122f,1.07f,1.16f,Alu,41,s.x,s.z);
                    }
                    for(int j=0;j<count;j++){
                        var u=Face(k,(float)j/count,5.26f,-1.77f);
                        var v=Face(k,(float)(j+1)/count,5.26f,-1.77f);
                        Quad(u,v,v+Up*.21f,u+Up*.21f,Nickel,41);
                    }
                }
            }
            // Leave both openings clear and turn four framed leaves about
            // the spindle. Side screens occupy just the two fixed arcs.
            void RevolvingDoor(Vector3 centre,Vector3 outward,float radius,float head,int trim){
                float y=centre.y;
                if(!near){
                    Drum(8,radius,radius,y,head,0x516b77,18,centre.x,centre.z);
                    Drum(8,radius+.09f,radius+.09f,head,head+.28f,trim,41,centre.x,centre.z);
                    return;
                }
                var tangent=Vector3.Cross(Up,outward);
                Vector3 Point(float r,float a,float h){
                    return H(centre+r*(outward*Mathf.Cos(a)+tangent*Mathf.Sin(a)),h);
                }
                Drum(24,radius+.07f,radius+.07f,y,y+.066f,Nickel,41,centre.x,centre.z);
                Drum(24,radius+.11f,radius+.11f,head,head+.32f,trim,41,centre.x,centre.z);
                Drum(24,radius+.124f,radius+.124f,head+.038f,head+.088f,0xffdfa4,5,centre.x,centre.z);
                Drum(10,.09f,.09f,y+.066f,head,trim,41,centre.x,centre.z);
                for(int k=0;k<4;k++){
                    float t=k*Q+.41f;
                    var a=Point(.086f,t,y+.088f);var b=Point(radius-.105f,t,y+.088f);
                    Glaze(a,b,H(b,head),H(a,head),0x93b0bd);
                    Beam(b,H(b,head),.054f,trim,41,5);
                    Beam(H(a,y+1.04f),H(b,y+1.04f),.042f,trim,41,5);
                    Beam(a,b,.054f,trim,41,4);
                }
                for(int k=0;k<2;k++)for(int j=0;j<10;j++){
                    float a=k*Pi+.711f+j*(Pi-1.422f)/10;
                    var u=Point(radius,a,y+.067f);var v=Point(radius,a+(Pi-1.422f)/10,y+.067f);
                    Glaze(u,v,H(v,head),H(u,head),0x8daab2);
                    if(j==0 || j==5)Beam(u,H(u,head),.052f,trim,41,5);
                    if(j==9)Beam(v,H(v,head),.052f,trim,41,5);
                    Beam(H(u,y+1.12f),H(v,y+1.12f),.027f,Alu,41,4);
                }
            }
            void Porch(int side){
                // Subdivide the swept glass in both directions. The steep
                // springing at the jambs rolls out into a shallow leading edge.
                int across=near?28:10,rows=near?6:2;
                Vector3 Point(int j,int r){
                    float t=j*2f/across-1,q=r/(float)rows;
                    float z=half-1.45f+q*(5.25f+2.48f*(1-t*t));
                    float curl=(1-q)*(1-q)*(1-q);
                    return Side(V(t*(half-8.2f)*(1+.083f*q),
                        7.03f+(lobby-6.08f)*t*t*(.13f+.87f*curl)+.36f*q*q,z),side);
                }
                for(int j=0;j<across;j++)for(int r=0;r<rows;r++){
                    var a=Point(j,r);var b=Point(j+1,r);
                    var c=Point(j+1,r+1);var d=Point(j,r+1);
                    var drop=Up*.087f;
                    Glaze(a,d,c,b,0xbad5dc);
                    Glaze(a-drop,b-drop,c-drop,d-drop,0x819fa7);
                    if(j==0)Quad(a-drop,d-drop,d,a,Nickel,41);
                    if(j==across-1)Quad(c-drop,b-drop,b,c,Nickel,41);
                    if(near){
                        if(j%2==0)Beam(a,d,j%4==0?.13f:.081f,Nickel,41,5);
                        if(j==across-1)Beam(b,c,.13f,Nickel,41,5);
                        Beam(a,b,r%2==0?.078f:.046f,Alu,41,4);
                    }
                    if(r!=rows-1)continue;
                    Quad(d-drop,c-drop,c,d,Alu,41);
                    Beam(d,c,.148f,Alu,41,near?6:4);
                    if(near){
                        Beam(d-.153f*Up,c-.153f*Up,.046f,0xffe0aa,5,4);
                        if(j==4 || j==24)Beam(H(d,.22f),d,.177f,Alu,41,6);
                    }
                }
            }
            public void Office(bool large){
                peak=large?369.7f:220f;
                half=large?28.62f:24.62f;
                corner=large?6.31f:5.38f;
                depth=large?15.9f:10.9f;
                shoulder=peak-depth;lobby=large?13.96f:11.4f;
                Pedestal();
                int bays=large?69:42;
                float pitch=(shoulder-lobby)/bays;
                for(int i=0;i<bays;){
                    bool plant=large?(i==15 || i==33 || i==51 || i==65):(i==12 || i==27 || i==39);
                    int count=1;
                    if(!near && !plant)while(i+count<bays && count<5){
                        int j=i+count;
                        if(large?(j==15 || j==33 || j==51 || j==65):(j==12 || j==27 || j==39))break;
                        count++;
                    }
                    float y=lobby+pitch*i,top=lobby+pitch*(i+count);
                    int tint=plant?0x7a969f:(i/6)%3==0?0x47728c:(i/6)%3==1?0x4c7890:0x507992;
                    if(near){
                        Course(y,y+.24f,0,.048f,0x364f64,41);
                        if(plant)Course(y+.24f,top-.66f,.048f,.048f,tint,40);
                        else OfficeWindows(y+.24f,top-.66f,i,pitch,tint,large);
                        Course(top-.66f,top-.23f,.048f,.067f,plant?0x455d70:0x385773,41);
                        Course(top-.23f,top,.067f,0,plant?Nickel:Alu,41);
                    }else{
                        if(plant)Course(y,top-.37f,0,0,tint,40);
                        else OfficeWindows(y,top-.37f,i,pitch,tint,large);
                        Course(top-.37f,top,0,0,plant?Nickel:0x99b6bf,41);
                    }
                    for(int k=0;k<4;k++){
                        Curve(k,y,top);
                        if(near)Mullions(k,y,top,large?22:19);
                    }
                    i+=count;
                }
                Petals();
            }
            void Mullions(int k,float lo,float hi,int n){
                float g=.046f/(2*(half-corner));
                for(int i=0;i<=n;i++){
                    float t=(float)i/n;
                    if(Mathf.Abs(t-Sweep((lo+hi)*.5f))<1.34f/(half-corner))continue;
                    float a=lo+.235f,b=hi-.66f;
                    Quad(Face(k,t-g,a,.083f),Face(k,t+g,a,.083f),Face(k,t+g,b,.083f),Face(k,t-g,b,.083f),
                        i%4==0?0x9aaeb9:0x3d586d,41);
                }
            }
            void Petals(){
                var rim=Wall(shoulder,0);
                int each=rim.Length/4;
                int left=near?11:4,right=near?6:3;
                // Parameterise the quarter-ellipse by angle at the valley.
                // Uniform horizontal samples leave a straight six-metre cut
                // at the springing point. Split within each existing chord so
                // the deck still meets the exact outline of the office below.
                var foot=new List<Vector3>();var profile=new List<float>();
                var upright=new List<int>();
                for(int j=0;j<rim.Length;j++){
                    int i=j%each;
                    int run=i<left?left:i>=left+3 && i<left+3+right?right:0;
                    int step=i<left?left-i:i-left-3;
                    bool valley=step==0 || i==left-1;
                    int splits=run==0?1:valley?(near?8:5):3;
                    float a=run==0?0:Mathf.Acos(1-(float)step/run);
                    float b=run==0?0:Mathf.Acos(1-(float)(step+(i<left?-1:1))/run);
                    for(int s=0;s<splits;s++){
                        float angle=Mathf.Lerp(a,b,(float)s/splits);
                        float t=s==0?0:Mathf.Abs((1-Mathf.Cos(angle))*run-step);
                        foot.Add(Vector3.Lerp(rim[j],rim[(j+1)%rim.Length],t));
                        profile.Add(run==0?(i>=left+3?1:0):Mathf.Sin(angle));
                        upright.Add(s==0?j:-1);
                    }
                }
                var baseRing=foot.ToArray();
                int n=baseRing.Length;
                var edge=new Vector3[n];var inner=new Vector3[n];
                for(int j=0;j<n;j++){
                    float y=shoulder+.22f+(depth-.39f)*profile[j];
                    // Each mullion aims at a common point above the roof.
                    // The inset vanishes at the sill, so the triangles of
                    // every curved-valley pane share one plane and facing.
                    float inset=.012f*(y-shoulder)/(depth-.17f);
                    edge[j]=H(baseRing[j]*(1-inset),y);
                    inner[j]=H(edge[j]*.974f,y-.08f);
                }
                Lid(baseRing,Deck,41);
                Skin(baseRing,edge,0x7297a9,18,near);
                Skin(edge,inner,Alu,41);
                if(near)Skin(inner,At(inner,shoulder),0x4b6a79,16,true);
                Lip(edge,near?.153f:.164f,Alu);
                // Each quarter starts at a petal crest, independent of the valley tessellation.
                for(int k=0;k<4;k++)m.ObstructionHead(World(H(edge[k*n/4],peak+.08f)));
                // A second rolled edge and its recessed lighting follow each
                // petal all the way down to the valley between adjacent faces.
                float lensHeight=near?.34f:.42f;
                var across=new Vector3[n];
                for(int j=0;j<n;j++){
                    // A vertical offset alone pinches the lens to a hairline
                    // on the steep sides of the valley. Offset across the
                    // local tangent, keeping the upper edge below the lip.
                    var next=edge[(j+1)%n];var previous=edge[(j+n-1)%n];
                    if(Mathf.Min(edge[j].y,Mathf.Min(previous.y,next.y))<shoulder+.41f)continue;
                    var tangent=next-previous;
                    // The first ellipse chords above a valley can be only
                    // centimetres long in plan. Never offset across a joint.
                    float chord=Mathf.Min(H(edge[j]-previous,0).magnitude,H(next-edge[j],0).magnitude);
                    float spread=Mathf.Min(.5f*lensHeight,.32f*chord);
                    across[j]=H(tangent,0).normalized*(spread*tangent.normalized.y);
                }
                for(int i=0;i<n;i++){
                    int j=(i+1)%n;
                    // The 153 mm rolled lip used to obscure the lamp on the
                    // steep sides of the petal. Mount a continuous diffuser in
                    // front of the lip. Preserve clearance at the deck valleys.
                    Vector3 StripPoint(int k,float projection){
                        var p=edge[k];var axis=H(p,0);
                        return H(p+axis.normalized*projection,Mathf.Max(shoulder+.055f,p.y-(near?.436f:.51f)));
                    }
                    var a=StripPoint(i,.294f)+across[i];var b=StripPoint(j,.294f)+across[j];
                    var topA=a+Up*lensHeight-2*across[i];var topB=b+Up*lensHeight-2*across[j];
                    Quad(a,b,topB,topA,0xcde5ea,5);
                    if(!near)continue;
                    // Thin cap, sill and rear wall tie each strip to the rib.
                    var c=StripPoint(i,.081f)+across[i];var d=StripPoint(j,.081f)+across[j];
                    var backA=c+Up*lensHeight-2*across[i];var backB=d+Up*lensHeight-2*across[j];
                    Quad(c,a,b,d,Nickel,41);
                    Quad(topA,backA,backB,topB,Alu,41);
                    Quad(d,c,backA,backB,Shadow,41);
                    Beam(inner[i],inner[j],.103f,Rail,41,4);
                    float h0=edge[i].y-shoulder,h1=edge[j].y-shoulder;
                    if(upright[i]>=0 && h0>.4f){
                        Beam(baseRing[i],edge[i],.112f,Nickel,41,5);
                        if(upright[i]%2==0){
                            var heel=H(inner[i]*.961f,shoulder+.065f);
                            Beam(heel,inner[i],.128f,Rail,41,5);
                            Beam(heel,baseRing[i]+Up*.065f,.124f,Alu,41,4);
                        }
                    }
                    // Clip the end of every horizontal rail to the sloping
                    // profile. This avoids the empty wedge beside each valley.
                    for(float y=1.97f;y<Mathf.Max(h0,h1)-.09f;y+=1.97f){
                        Vector3 RailPoint(int k,float h){
                            if(y<=h)return Vector3.Lerp(baseRing[k],edge[k],y/h);
                            return Vector3.Lerp(edge[i],edge[j],(y-h0)/(h1-h0));
                        }
                        var x=RailPoint(i,h0);var z=RailPoint(j,h1);
                        if((x-z).sqrMagnitude<.001f)continue;
                        Beam(x,z,.09f,Rail,41,4);
                        if(upright[i]>=0 && upright[i]%2==0 && Mathf.Min(h0,h1)>y+.4f){
                            var back=H(x*.972f,x.y);
                            Beam(x,back,.068f,Alu,41,4);
                        }
                    }
                }
                RoofPlant();
            }
            // The crown is open to views from above. Keep the service routes
            // clear of the plant inlets and the low points of the petal trim.
            // The service equipment layout is interpretive.
            void RoofAccess(float y){
                float slab=half*.615f,stop=half*.51f;
                // Access stair from the maintenance rail to the fan deck.
                float sign=half>27?1:-1;
                float head=slab*sign;
                for(int j=0;j<9;j++){
                    float step=(9-j)*.17f;
                    Box(.275f,1.67f,y+step-.094f,y+step,Nickel,41,head+sign*(.14f+.272f*j),0);
                }
                for(int k=-1;k<=1;k+=2){
                    float z=k*.81f;
                    var a=V(head,y+1.53f,z);var b=V(head+2.45f*sign,y+.08f,z);
                    Beam(a-Up*.14f,b-Up*.07f,.114f,Rail,41,5);
                    for(int j=0;j<3;j++){
                        var p=Vector3.Lerp(a,b,j*.5f);
                        Beam(p-Up*.17f,p+Up*.97f,.049f,Nickel,41,5);
                    }
                    for(int j=1;j<=2;j++)
                        Beam(a+Up*(j*.485f),b+Up*(j*.485f),.046f,j==1?Nickel:Alu,41,5);
                }
                // The opposite end meets a small stair-head with a recessed
                // door, a shallow canopy and a louvred return.
                float back=-sign*(slab-1.9f);
                Box(3.56f,5.12f,y+1.53f,y+4.28f,Tin,40,back,0);
                Box(3.81f,5.37f,y+4.28f,y+4.52f,Nickel,41,back,0);
                Box(3.52f,5.07f,y+4.52f,y+4.58f,Deck,41,back,0);
                float face=back+sign*1.816f;
                Box(.098f,1.73f,y+1.53f,y+3.84f,Shadow,41,face,0);
                for(int k=-1;k<=1;k+=2){
                    Box(.04f,.77f,y+1.54f,y+3.79f,Nickel,41,face+sign*.058f,.402f*k);
                    Box(.047f,.42f,y+2.97f,y+3.49f,0x315367,18,face+sign*.088f,.402f*k);
                    Box(.093f,.04f,y+2.35f,y+2.76f,Alu,41,face+sign*.103f,.14f*k);
                }
                Box(.92f,2.13f,y+3.89f,y+4.03f,Alu,41,face+sign*.37f,0);
                // The two pipe headers lie on low sleepers. Each cooling
                // tower has a short branch, isolation flange and elbow.
                for(int k=-1;k<=1;k+=2){
                    float z=k*9.54f;
                    for(int j=0;j<2;j++){
                        float r=z+k*.52f*j;
                        float h=y+1.98f;
                        Beam(V(-10.9f,h,r),V(10.9f,h,r),.174f,j==0?Alu:Tin,41,8);
                        for(int u=-1;u<=1;u+=2){
                            float x=u*10.9f;
                            Beam(V(x,h,r),V(x+u*.26f,h-.24f,r),.178f,Nickel,41,7);
                            Beam(V(x+u*.26f,h-.24f,r),V(x+u*.26f,y+1.54f,r),.166f,Tin,41,7);
                        }
                    }
                    for(int j=-3;j<=3;j++)
                        Box(.22f,1.19f,y+1.53f,y+1.82f,Rail,41,j*3.43f,z+k*.26f);
                    for(int j=-1;j<=1;j++){
                        float x=j*7.93f;
                        var a=V(x,y+1.98f,z);
                        Beam(a,a-V(0,0,k*1.11f),.153f,Nickel,41,8);
                        Beam(a-V(0,0,k*.46f),a-V(0,0,k*.55f),.23f,Alu,41,8);
                    }
                    // A raised edge with toe board and two upper rails.
                    float edge=k*(stop-.32f),width=slab-2.6f;
                    Box(width*2,.09f,y+1.53f,y+1.68f,Tin,41,0,edge);
                    for(int j=-5;j<=5;j++){
                        float x=j*.2f*width;
                        Beam(V(x,y+1.61f,edge),V(x,y+2.61f,edge),.046f,Nickel,41,4);
                    }
                    for(int j=0;j<=1;j++){
                        float h=y+2.10f+j*.51f;
                        Beam(V(-width,h,edge),V(width,h,edge),.042f,Alu,41,5);
                    }
                }
                // A single raised service walk links the two ends. Expansion
                // breaks separate the removable panels and the darker border.
                float length=slab*2-4.05f;
                Box(length,1.62f,y+1.534f,y+1.58f,Rail,41,sign*1.93f,0);
                int count=Mathf.CeilToInt(length/1.45f);
                float pitch=length/count;
                for(int j=0;j<count;j++){
                    float x=sign*(slab-.1f-(j+.5f)*pitch);
                    Box(pitch-.036f,1.45f,y+1.58f,y+1.605f,j%5==0?0x899799:0x98a5a7,41,x,0);
                }
                // Paired cabinets have a weather hood and a row of isolators.
                for(int k=-1;k<=1;k+=2){
                    float x=sign*(slab-1.19f),z=k*4.87f;
                    Box(1.11f,3.7f,y+1.53f,y+1.72f,Rail,41,x,z);
                    for(int j=-1;j<=1;j++){
                        float w=z+1.16f*j;
                        Box(.86f,1.118f,y+1.72f,y+3.22f,Nickel,41,x,w);
                        Box(.057f,1.02f,y+1.81f,y+3.13f,Alu,41,x-sign*.447f,w);
                        Box(.078f,.23f,y+2.68f,y+2.84f,Shadow,41,x-sign*.49f,w+.24f);
                        Box(.064f,.157f,y+2.36f,y+2.48f,j==0?0xb55837:0xdba345,41,x-sign*.49f,w-.31f);
                    }
                    Box(1.1f,3.63f,y+3.22f,y+3.29f,Alu,41,x,z);
                }
                // Expansion joints in the pavers stop short of the parapet.
                for(int k=-1;k<=1;k+=2){
                    float r=half-5.35f;
                    for(int j=-5;j<=5;j++){
                        float line=(r-2.8f)*j*.18f;
                        Box(r-slab-.17f,.048f,y+.008f,y+.022f,Tin,41,k*(r+slab)*.5f,line);
                        Box(.046f,r-stop-.27f,y+.008f,y+.022f,Tin,41,line,k*(r+stop)*.5f);
                    }
                }
            }

            void RoofPlant(){
                float y=shoulder;
                var curb=Round(0,0,half*1.23f,half*1.02f,2.49f,y);
                Band(curb,y,y+1.53f,0x728187,40);
                Lid(At(curb,y+1.53f),0x77848a,41);
                if(!near){
                    for(int j=-1;j<=1;j+=2)Box(23,7.33f,y+1.53f,y+2.73f,Rail,41,0,j*4.81f);
                    return;
                }
                RoofAccess(y);
                // Maintenance track and safety rail, set in from the outer
                // curtain so the shadowed gap is visible from below and above.
                for(int r=0;r<2;r++){
                    var rail=Round(0,0,2*half-8-r*1.26f,2*half-8-r*1.26f,corner-.96f,y+.29f);
                    Lip(rail,.094f,Alu);
                    if(r>0)continue;
                    Lip(At(rail,y+1.27f),.054f,Tin);
                    Lip(At(rail,y+.814f),.042f,Tin);
                    for(int i=0;i<rail.Length;i++){
                        var p=rail[i];var q=rail[(i+1)%rail.Length];
                        int count=Mathf.Max(1,Mathf.CeilToInt((q-p).magnitude/3.57f));
                        for(int t=0;t<count;t++){
                            var post=Vector3.Lerp(p,q,(float)t/count);
                            Beam(H(post,y),H(post,y+1.27f),.06f,Tin,41,4);
                        }
                    }
                }
                for(int k=-1;k<=1;k++)for(int j=-1;j<=1;j+=2){
                    float x=k*7.93f,z=j*4.82f;
                    Box(7.12f,7.38f,y+1.53f,y+2.19f,0x536267,40,x,z);
                    Box(7.19f,7.42f,y+2.19f,y+2.29f,0x93a0a3,41,x,z);
                    Drum(20,2.79f,2.63f,y+2.29f,y+2.92f,Tin,41,x,z);
                    Drum(20,2.48f,2.48f,y+2.918f,y+2.94f,Shadow,41,x,z);
                    Drum(12,.64f,.51f,y+2.94f,y+3.19f,Alu,41,x,z);
                    var hub=V(x,y+3.04f,z);
                    for(int t=0;t<8;t++){
                        float a=t*Pi*.25f+k*.231f+j*.119f;
                        Quad(hub+Polar(.48f,0,a),hub+Polar(2.31f,0,a+.08f),
                            hub+Polar(2.28f,.084f,a-.23f),hub+Polar(.48f,.084f,a-.36f),Nickel,41);
                    }
                    for(int t=-3;t<=3;t++){
                        float w=Mathf.Sqrt(6.55f-t*t*.4225f);
                        Beam(V(x-w,y+3.23f,z+.65f*t),V(x+w,y+3.23f,z+.65f*t),.041f,Rail,41,4);
                    }
                    Lip(Ring(20,2.61f,y+3.21f,0,1,x,z),.059f,Alu);
                }
                for(int side=-1;side<=1;side+=2){
                    float z=side*(half*.51f+2.02f);
                    Box(13.51f,3.51f,y,y+2.74f,Rail,40,0,z);
                    Box(13.82f,3.78f,y+2.74f,y+3.01f,Nickel,41,0,z);
                    for(int h=0;h<7;h++)Box(13.37f,.21f,y+.37f+h*.33f,y+.48f+h*.33f,Alu,41,0,z+side*1.78f);
                    for(int j=-1;j<=1;j+=2){
                        var p=V(j*6.32f,y+3.02f,z);
                        Drum(8,.131f,.11f,p.y,p.y+.54f,Rail,41,p.x,z);
                        Drum(8,.132f,.117f,p.y+.54f,p.y+.71f,0xcf4532,5,p.x,z);
                    }
                }
            }

            // The west wing faces Hongqiao Road. A tall return stands back from
            // the terrace and shares the lower wing's bronze horizontal edges.
            public void Hotel(){
                var plaza=Round(0,-5,55,52,10,0);
                Band(plaza,-1.7f,.23f,Granite,34,true);
                Rooms(3.07f,11.14f,42.34f,21.64f,5.12f,75.77f,15,true);
                Rooms(-2.71f,-10.15f,44.08f,20.19f,5.98f,55.54f,11,false);
                Box(24.18f,.375f,.23f,55.16f,Tin,41,0,.1325f);
                var parapet=Round(3.07f,11.14f,42.34f,21.64f,5.12f,75.77f);
                Band(parapet,75.77f,76.2f,Nickel,41);
                var link=Round(36.81f,5.4f,24.85f,20.27f,4.61f,0,0,-.075f);
                Band(link,-.94f,.47f,Granite,34,true);
                Band(link,.47f,11.56f,0x60868b,18);
                // The low entrance gallery bows down at midspan and carries
                // sweeping bronze ribbons on the Hongqiao Road elevation.
                var cap=At(link,13.53f);
                for(int i=0;i<cap.Length;i++)cap[i].y+=1.24f*Mathf.Pow((cap[i].x-36.81f)/12.43f,2);
                Skin(At(link,11.56f),cap,0xbfc4ba,41);Lid(cap,Nickel,41);
                Band(Round(36.81f,5.4f,24.85f,20.27f,4.61f,0,.21f,-.075f),11.18f,11.52f,Amber,41);
                Vector3 Front(float x,float y,float off){
                    return V(36.81f,0,5.4f)+Rotate(V(x,y,-10.135f-off),-.075f);
                }
                var porte=Front(.61f,0,1.63f);
                var landing=Round(porte.x,porte.z,11.8f,5.07f,1.55f,0,0,-.075f);
                Band(landing,-.84f,.469f,Granite,34,true);
                Box(10.8f,3.79f,4.59f,4.93f,Stone,41,porte.x,porte.z,-.075f);
                for(int i=-1;i<=1;i+=2){
                    var p=Front(.61f+i*2.13f,.473f,.92f);
                    RevolvingDoor(p,Rotate(Vector3.back,-.075f),1.64f,3.86f,Amber);
                }
                if(near){
                    for(int j=-5;j<=5;j++){
                        var p=Front(j*1.52f,.48f,.043f);
                        Beam(p,H(p,11.24f),.061f,Alu,41,4);
                    }
                    for(int i=0;i<8;i++){
                        Vector3 Ribbon(float t){
                            float y=7.64f+.33f*i+1.31f*Mathf.Sin(t*Pi*2.12f+i*.27f)+.51f*Mathf.Sin(t*Pi*4+i*.32f);
                            return Front(15.62f*(t-.5f),y,.136f+.013f*i);
                        }
                        for(int j=0;j<22;j++){
                            var a=Ribbon(j/22f);var b=Ribbon((j+1)/22f);
                            Quad(b,a,a+.122f*Up,b+.122f*Up,i%4==0?0xecce98:Amber,i%4==0?5:41);
                        }
                    }
                    for(int j=-1;j<=1;j+=2){
                        var p=Front(.61f+j*4.68f,-.17f,2.86f);
                        Drum(12,.148f,.148f,p.y,4.59f,Nickel,41,p.x,p.z);
                    }
                    var lip=Front(.61f,0,3.54f);
                    Box(10.42f,.052f,4.66f,4.77f,0xffdfad,5,lip.x,lip.z,-.075f);
                    for(int j=0;j<5;j++)Box(3.67f,5.24f,55.54f,56.11f,Deck,40,-12.18f+j*4.58f,-8.72f);
                    Lettering("ANDAZ",V(3.12f,68.63f,-.32f),3.52f,0xf8e9c6);
                    for(int k=-1;k<=1;k++)for(int j=-1;j<=1;j+=2){
                        Box(6.87f,4.97f,75.77f,76.02f,Nickel,40,3.52f+k*9.08f,10.54f+j*3.84f);
                        for(int i=-1;i<=1;i+=2)
                            Drum(12,1.42f,1.45f,76.02f,76.2f,Rail,41,3.52f+k*9.08f+i*1.85f,10.54f+j*3.84f);
                    }
                }
                GoldScreen();
            }
            void Rooms(float x,float z,float w,float d,float r,float height,int count,bool rear){
                float top=height-.29f,low=8.53f;
                var contour=Round(x,z,w,d,r,0);
                var line=Round(x,z,w,d,r,0,.147f);
                Band(contour,.23f,low,0x374958,18);
                float pitch=(top-low)/count;
                for(int row=0;row<count;row++){
                    float a=low+pitch*row,b=low+pitch*(row+1);
                    int col=row>=11?0x35485b:row%3==0?0x495b6a:0x405465;
                    Tenancies(At(contour,a),At(contour,b-.73f),row,1,1.74f,col,rear?0:30);
                    Band(contour,b-.73f,b,0x343f49,41);
                    if(near)Band(line,b-.29f,b-.08f,Amber,41);
                    if(row%2==0 || near){
                        var strip=Round(x,z,w,d,r,0,.165f);
                        Band(strip,b-.16f,b-.095f,0xd5ad76,5);
                    }
                    if(near){
                        var edge=At(line,b-.08f);
                        Skin(edge,At(contour,b-.08f),Copper,41);
                        Skin(At(contour,b-.29f),At(line,b-.29f),Copper,41);
                        if(row<10)for(int i=-4;i<=4;i++){
                            float px=x+i*3.34f;
                            if(!rear && (i< -2 || i==3 || row<2 || (19*i+row*7+100)%5==0))continue;
                            if(rear && (i+row+14)%4==0)continue;
                            float side=rear?1:-1;
                            float pz=z+side*(d*.5f+.071f);
                            var u=V(px-1.41f,a+.41f,pz);var v=V(px+1.41f,a+.41f,pz);
                            if(side<0){var swap=u;u=v;v=swap;}
                            Glaze(u,v,H(v,b-1.13f),H(u,b-1.13f),0x8a9d9f);
                            Beam(u,v,.042f,Copper,41,4);
                        }
                    }
                }
                Band(line,top,height,Alu,41,true);
                if(!near)return;
                for(int s=-1;s<=1;s+=2)for(int j=-9;j<=9;j++){
                    float px=x+j*(w-2*r)/18;
                    float pz=z+s*(d*.5f+.127f);
                    Beam(V(px,.31f,pz),V(px,top,pz),j%3==0?.084f:.041f,j%3==0?Copper:Tin,41,4);
                }
                for(int s=-1;s<=1;s+=2)for(int j=-3;j<=3;j++){
                    float pz=z+j*(d-2*r)/6,px=x+s*(w*.5f+.127f);
                    Beam(V(px,.31f,pz),V(px,top, pz),.066f,Copper,41,4);
                }
                float tx=x+w*.5f-r;
                Beam(V(tx,.39f,z-d*.5f-.26f),V(tx,height-.23f,z-d*.5f-.26f),.176f,0xe6d8b9,41,6);
                Lip(At(line,height-.12f),.114f,Amber,5);
            }
            void GoldScreen(){
                // A folded perforated bronze veil wraps the independent entry.
                var canopy=Round(-4.9f,-22.77f,29.77f,5.16f,1.64f,0);
                Band(canopy,.25f,6.29f,0x4b6269,18);
                Band(canopy,6.29f,6.77f,Copper,41,true);
                Vector3 Veil(float u,float v){
                    float x=-21.58f+33.85f*u-3.14f*v;
                    float y=1.21f+17.62f*v-1.46f*Mathf.Pow(Mathf.Abs(2*u-1),5)*v;
                    float z=-25.67f-1.9f*Mathf.Sin(Pi*u)+.54f*v;
                    return V(x,y,z);
                }
                int count=near?36:12,rows=near?16:8;
                for(int i=0;i<count;i++)for(int j=0;j<rows;j++){
                    float u=(i+.5f)/count,v=(j+.5f)/rows;
                    bool opening=u<.42f && v<.32f+.07f*Mathf.Sin(2*Pi*u);
                    bool slot=u>.53f && u<.94f && v>.54f && v<.7f;
                    if(opening)continue;
                    var a=Veil((float)i/count,(float)j/rows);var b=Veil((float)(i+1)/count,(float)j/rows);
                    var c=Veil((float)(i+1)/count,(float)(j+1)/rows);var d=Veil((float)i/count,(float)(j+1)/rows);
                    Quad(b,a,d,c,slot?0x4e4a43:(i+j)%3==0?0xc7a06a:0xc19966,slot?18:39);
                    if(!near)continue;
                    if(!slot){
                        var f=Vector3.forward*.046f;
                        Beam(a-f,c-f,.058f,0xe0bc80,41,4);
                        Beam(b-f,d-f,.044f,0xa78153,41,4);
                    }else Beam(a,d,.061f,Amber,41,4);
                    if(i==0 || i==count-1){
                        var edge=i==0?a:b;var high=i==0?d:c;
                        Quad(edge,high,H(V(high.x,0,-20.18f),high.y),H(V(edge.x,0,-20.18f),edge.y),Copper,39);
                    }
                }
                for(int i=0;i<count;i++){
                    var a=Veil((float)i/count,1);var b=Veil((float)(i+1)/count,1);
                    Quad(a,V(a.x,a.y,-20.18f),V(b.x,b.y,-20.18f),b,Amber,41);
                }
                for(int j=0;j<3;j++){
                    float x=-18.08f+3.99f*j;
                    RevolvingDoor(V(x,.24f,-26.03f),Vector3.back,1.84f,4.46f,Copper);
                }
                if(near)for(int j=0;j<11;j++)Drum(7,.092f,.092f,.22f,1.11f,Alu,41,-18.13f+2.54f*j,-29.35f);
            }
            void Lettering(string text,Vector3 centre,float h,int color){
                for(int i=0;i<text.Length;i++){
                    float x=centre.x+(i-(text.Length-1)*.5f)*h*.94f;
                    Vector3 P(float u,float v){return V(x+h*u,centre.y+h*v,centre.z);}
                    void Edge(float a,float b,float c,float d){Beam(P(a,b),P(c,d),h*.042f,color,5,5);}
                    switch(text[i]){
                        case 'A':Edge(-.37f,0,0,1);Edge(0,1,.37f,0);Edge(-.23f,.39f,.23f,.39f);break;
                        case 'N':Edge(-.33f,0,-.33f,1);Edge(-.33f,1,.33f,0);Edge(.33f,0,.33f,1);break;
                        case 'D':Edge(-.3f,0,-.3f,1);Edge(-.3f,1,.1f,1);Edge(.1f,1,.33f,.76f);Edge(.33f,.76f,.33f,.24f);Edge(.33f,.24f,.1f,0);Edge(.1f,0,-.3f,0);break;
                        case 'Z':Edge(-.34f,1,.34f,1);Edge(.34f,1,-.34f,0);Edge(-.34f,0,.34f,0);break;
                        case 'I':Edge(0,0,0,1);break;
                        case 'T':Edge(-.37f,1,.37f,1);Edge(0,1,0,0);break;
                        case 'C':Edge(.33f,1,-.16f,1);Edge(-.16f,1,-.33f,.78f);Edge(-.33f,.78f,-.33f,.22f);Edge(-.33f,.22f,-.16f,0);Edge(-.16f,0,.33f,0);break;
                    }
                }
            }

            // Maison is placed on the B-to-A survey grid. West and east wings
            // leave the tower entrances open and frame a common covered court.
            public void Maison(){
                origin=World(V(-130,0,-90));
                Wing(180.4f,10.2f,68,91.5f,16.84f,39.7f,0);
                Wing(31.5f,82.9f,70.4f,72.7f,19.29f,33.4f,1);
                Wing(133.1f,145.5f,150,39.8f,14.3f,43.8f,2);
                Wing(167.5f,92.2f,90.8f,63.4f,17.7f,29.19f,3);
                Wing(96.5f,75.75f,48.5f,60.7f,12.28f,27.13f,4);
                Atrium();
                Court();
                Passage(V(59,0,77),V(78,0,77),7.23f,8.35f);
                Passage(V(114,0,87),V(128,0,87),10.74f,7.21f);
                Passage(V(174,0,52),V(174,0,69),8.19f,16.3f);
                Passage(V(47,0,114),V(74,0,139),6.97f,8.33f);
                Passage(V(160,0,118),V(160,0,133),7.42f,10.89f);
                Passage(V(89,0,102),V(89,0,134),7.42f,7.4f);
                Shopfront();
                OfficesCourt();
            }
            void Wing(float x,float z,float w,float d,float r,float roof,int type){
                // The two levels of open shopfront sit below a rolled white
                // fascia. Each setback reveals a usable terrace and balustrade.
                Vector3[] Path(float y,float outwards=0){
                    return Round(x,z,w,d,r,y,outwards);
                }
                var foot=Path(.22f,1.54f);
                Band(foot,-1.61f,.22f,Granite,34,true);
                var lower=Path(.22f,-1.3f);
                var shoulder=Path(13.44f,-.88f);
                Tenancies(lower,shoulder,0,2,2.53f,type==0?0x7f9ca1:0x64818a,36*type);
                if(near){
                    var run=Path(0,-1.12f);
                    for(int i=0;i<run.Length;i++){
                        int next=(i+1)%run.Length;
                        int posts=Math.Max(1,(int)((run[next]-run[i]).magnitude/2.53f));
                        for(int j=0;j<posts;j++){
                            var a=Vector3.Lerp(lower[i],lower[next],(float)j/posts);
                            var b=Vector3.Lerp(shoulder[i],shoulder[next],(float)j/posts);
                            Beam(a,b,j%4==0?.17f:.081f,j%4==0?Stone:Nickel,41,4);
                        }
                    }
                }
                Band(Path(0,-.68f),6.43f,6.97f,type==0?Amber:Stone,41);
                var fascia=Path(13.44f,.27f);
                Skin(shoulder,fascia,Nickel,41);
                float mid=type==2?25.68f:21.79f;
                var landing=Path(mid,.27f);
                Skin(fascia,landing,type==0?0xd2c4a9:0xd1d4d1,42);
                if(near)for(float q=14.07f;q<mid-.31f;q+=1.16f)Band(Path(0,.34f),q,q+.13f,Nickel,41);
                float step=type==3?5.91f:type==4?3.17f:1.46f;
                var upper=Path(mid,-step);
                Skin(landing,upper,0x9facae,34);
                var eave=Path(roof-.64f,-step);
                Tenancies(upper,eave,3,Mathf.Max(1,Mathf.RoundToInt((roof-mid)/4.7f)),type==2?1.27f:1.74f,type==0?0x758493:type==2?0x6f8392:0x617987,36*type);
                if(near){
                    for(int i=0;i<upper.Length;i++){
                        int k=(i+1)%upper.Length;
                        var a=upper[i];var b=upper[k];var along=(b-a).normalized;
                        var outwards=Vector3.Cross(along,Up);
                        int n=Mathf.Max(1,(int)((b-a).magnitude/(type==2?1.27f:1.74f)));
                        for(int j=0;j<n;j++){
                            var p=Vector3.Lerp(a,b,(float)j/n);
                            var q=H(p,roof-.63f);
                            float span=type==2?.34f:.23f;
                            Quad(p,p+outwards*span,q+outwards*span,q,Nickel,41);
                            Quad(q+along*.1f,q+outwards*span+along*.1f,p+outwards*span+along*.1f,p+along*.1f,Alu,41);
                            Quad(p+outwards*span,p+outwards*span+along*.1f,q+outwards*span+along*.1f,q+outwards*span,Alu,41);
                        }
                    }
                    if(type==3 || type==4){
                        var railing=Path(mid,.12f);
                        Skin(railing,At(railing,mid+1.17f),0x89a9b6,16,true);
                        Lip(At(railing,mid+1.17f),.051f,Alu);
                    }
                }
                Band(Path(0,-step+.18f),roof-.64f,roof,Stone,41,true);
                if(type==0 || type==2){
                    // The two long rounded rims do not share a constant roof line.
                    var top=Path(0,-step+.16f);
                    var lip=Path(0,-step-.32f);
                    for(int i=0;i<top.Length;i++){
                        float t=(top[i].x-x)/w+.5f,v=(top[i].z-z)/d+.5f;
                        float h=type==0?roof+1.44f+5.08f*(.5f+.5f*Mathf.Cos(Pi*(t+.26f*v))):
                            roof+1.63f+4.45f*(.5f+.5f*Mathf.Sin((.83f*t+.17f*v)*Pi));
                        top[i]=H(top[i],h);lip[i]=H(lip[i],h-.05f);
                    }
                    var baseRing=At(top,roof);
                    Skin(baseRing,top,0xb1bcc4,40);
                    Skin(top,lip,Alu,41);
                    Skin(lip,At(lip,roof),Nickel,41);
                    if(near)Lip(top,.121f,Alu);
                }
                if(type==0)Skylight(x+.54f,z-.78f,18.7f,29.46f,roof,5.37f);
                if(type==1)Skylight(x-3.78f,z+5.74f,21.08f,14.65f,roof,4.12f);
                if(type==2 && near){
                    for(int j=0;j<6;j++){
                        float a=82.33f+j*19.72f;
                        Box(12.96f,10.23f,roof,roof+1.67f,0x87929a,40,a,147.21f);
                        for(int v=-1;v<=1;v+=2)Drum(12,2.2f,2.41f,roof+1.68f,roof+2.06f,Rail,41,a+v*3.24f,147.21f);
                    }
                }
            }
            void Skylight(float x,float z,float rx,float rz,float y,float rise){
                int count=near?36:16,layers=near?6:3;
                var last=Ring(count,rx,y,0,rz/rx,x,z);
                for(int i=1;i<=layers;i++){
                    float t=(float)i/layers;
                    var next=Ring(count,rx*(1-.87f*t),y+rise*(1-(1-t)*(1-t)),0,rz/rx,x,z);
                    Skin(last,next,0x89afbe,16);
                    if(near){
                        for(int j=0;j<count;j+=2)Beam(last[j],next[j],.10f,Alu,41,4);
                        Lip(next,.075f,Alu);
                    }
                    last=next;
                }
                Lid(last,0xabc6cb,16);
            }
            void Passage(Vector3 a,Vector3 b,float floor,float width){
                var outwards=Vector3.Cross((b-a).normalized,Up);
                var u=a+outwards*(width*.5f);var v=a-outwards*(width*.5f);
                var q=b+outwards*(width*.5f);var r=b-outwards*(width*.5f);
                // A cantilevered enclosed link has a visible lower soffit.
                Quad(H(u,floor),H(q,floor),H(r,floor),H(v,floor),Tin,41);
                Quad(H(u,floor+5.42f),H(v,floor+5.42f),H(r,floor+5.42f),H(q,floor+5.42f),Alu,41);
                for(int k=-1;k<=1;k+=2){
                    var left=k==1?u:r;var right=k==1?q:v;
                    void Span(float low,float high,int col,int kind){
                        Quad(H(left,floor+low),H(right,floor+low),H(right,floor+high),H(left,floor+high),col,kind);
                    }
                    Span(0,.64f,Stone,41);Span(.64f,4.96f,0x688fa3,18);Span(4.96f,5.42f,Stone,41);
                    if(!near)continue;
                    int n=(int)((a-b).magnitude/2.4f);
                    for(int j=1;j<n;j++){
                        var p=Vector3.Lerp(left,right,(float)j/n);
                        Beam(H(p,floor+.63f),H(p,floor+5.03f),.086f,Nickel,41,4);
                    }
                }
            }
            void Atrium(){
                // The ETFE canopy fans from the high west shoulder toward the
                // splayed eastern entrance. Its section has two rolling ridges.
                Vector3 Net(float u,float v){
                    float x=47.2f+159.5f*u+7.87f*Mathf.Sin(v*Pi)*u;
                    float z=64.4f+59.48f*v-13.9f*Mathf.Sin(Pi*u)*(1-v)+5.91f*u*(1-v);
                    float h=40.54f+5.9f*v+7.9f*Mathf.Sin(Pi*v)+
                        3.94f*Mathf.Sin(Pi*u)+1.51f*Mathf.Sin((u*3.1f+v*.47f)*Pi)*Mathf.Sin(Pi*v);
                    return V(x,h,z);
                }
                int n=near?48:18,mx=near?20:9;
                for(int i=0;i<n;i++)for(int j=0;j<mx;j++){
                    var a=Net((float)i/n,(float)j/mx);var b=Net((i+1f)/n,(float)j/mx);
                    var c=Net((i+1f)/n,(j+1f)/mx);var d=Net((float)i/n,(j+1f)/mx);
                    int tint=(i+j)%2==0?0xb8d6d9:0xb4d2d9;
                    if(near){
                        var e=(a+b+c+d)*.25f+Up*.228f;
                        void Cushion(Vector3 p,Vector3 q){this.m.Tri(World(p),World(q),World(e),tint,16);}
                        Cushion(a,d);Cushion(d,c);Cushion(c,b);Cushion(b,a);
                        Beam(a,d,(i%4==0)?.21f:.083f,Alu,41,4);
                        Beam(a,b,(j%5==0)?.138f:.076f,Alu,41,4);
                    }else Quad(a,d,c,b,tint,16);
                    var drop=Up*.19f;Quad(a-drop,b-drop,c-drop,d-drop,Ice,16);
                    if(j==0)Quad(b-drop,a-drop,a,b,Alu,41);
                    if(i==n-1)Quad(c-drop,b-drop,b,c,Alu,41);
                    if(i==0)Quad(a-drop,d-drop,d,a,Alu,41);
                    if(j==mx-1)Quad(d-drop,c-drop,c,d,Alu,41);
                }
                for(int i=0;i<=8;i++){
                    float u=i/8f;
                    for(int s=0;s<=1;s++){
                        var a=Net(u,s);
                        float level=s==1?38.82f:i==0?33.4f:i==1?0:i==2 || i==3?27.13f:i==4?0:i>5?29.19f:0;
                        var t=H(a,level);
                        if(s==1)t=V(Mathf.Clamp(a.x,73,193),38.82f,127.28f);
                        if(s==0 && (i==2 || i==3))t.z=59.07f;
                        if(s==0 && i>=6)t=V(Mathf.Clamp(a.x,138,195),29.19f,73.44f);
                        if(s==0 && (i==1 || i==4 || i==5))t=V(a.x,-.7f,a.z);
                        var u0=t*.62f+a*.38f;
                        Beam(t,u0,.46f,Alu,41,near?8:4);
                        for(int k=-1;k<=1;k+=2)Beam(u0,Net(Mathf.Clamp01(u+.032f*k),s),.197f,Alu,41,near?6:4);
                    }
                }
            }
            void Court(){
                // The drop-off stays outside the mall. The small court elements
                // are inside the parcel and clear of all mapped road centre lines.
                var square=Round(226.1f,102,39.46f,120.2f,15.88f,0,0,-.098f);
                Band(square,-1.33f,.124f,0xb8afa2,34,true);
                var stage=Round(228.55f,101.7f,22.79f,30.81f,10.53f,0);
                Band(stage,.124f,.57f,0xd5ceb8,34,true);
                Band(Round(228.55f,101.7f,19.03f,27.7f,9.33f,0),.57f,.76f,0x568d9e,16,true);
                if(!near)return;
                for(int i=0;i<9;i++){
                    float x=239.6f+i*.64f,z=62.32f+i*10.91f;
                    var rim=Round(x,z,3.02f,6.76f,1.26f,0);
                    Band(rim,.12f,.69f,Stone,34,true);
                    Band(Round(x,z,2.52f,6.11f,1.18f,0),.69f,1.14f,0x5c7858,38,true);
                    if((i%2)==0){
                        Beam(V(x-2.92f,.12f,z+2.42f),V(x-2.92f,5.86f,z+2.42f),.085f,Nickel,41,5);
                        Drum(8,.26f,.23f,5.6f,5.93f,0xffeacc,5,x-2.92f,z+2.42f);
                    }
                }
                for(int i=0;i<22;i++)Drum(6,.097f,.085f,.11f,1.03f,Nickel,41,221.67f+.34f*i,45.34f+i*1.15f);
            }

            void Shopfront(){
                // Curved shop fronts, a warm perforated veil and two rolled
                // returns at the Hongqiao Road entrance to Maison.
                var skirt=Round(185.21f,-35.92f,49.73f,11.32f,5.39f,0);
                Band(skirt,-1.28f,.21f,Granite,34,true);
                var curtain=Round(180.11f,-36.23f,32.14f,8.66f,4.08f,0);
                Band(curtain,.21f,12.78f,0x92acac,18);
                Band(curtain,12.78f,13.61f,Stone,41,true);
                var voile=Round(179.97f,-34.87f,33.37f,12.48f,5.81f,13.61f);
                var crest=Round(178.29f,-34.62f,27.86f,9.93f,4.52f,35.6f);
                Skin(voile,crest,0xc2a575,39);Lid(crest,Nickel,41);
                Skin(At(curtain,13.61f),voile,Amber,41);
                var drum=Round(201.05f,-31.55f,15.26f,13.99f,6.02f,.22f);
                Band(drum,.22f,14.74f,0x82a0a8,18,true);
                var sign=Round(201.05f,-31.55f,15.98f,14.76f,6.74f,0);
                Band(sign,14.74f,24.87f,Stone,42,true,true);
                var step=Round(180.11f,-41.57f,18.22f,6.01f,2.74f,0);
                Band(step,-1.3f,.219f,Granite,34,true);
                for(int k=-1;k<=1;k++)
                    RevolvingDoor(V(180.11f+4.39f*k,.22f,-41.63f),Vector3.back,1.94f,4.19f,Amber);
                if(!near)return;
                for(int i=0;i<voile.Length;i++){
                    int j=(i+1)%voile.Length;
                    int n=Math.Max(1,(int)((voile[j]-voile[i]).magnitude/.92f));
                    for(int v=0;v<n;v++){
                        float b=(float)v/n,c=(v+1f)/n;
                        var a0=Vector3.Lerp(voile[i],voile[j],b);
                        var a1=Vector3.Lerp(voile[i],voile[j],c);
                        var b0=Vector3.Lerp(crest[i],crest[j],b);
                        var b1=Vector3.Lerp(crest[i],crest[j],c);
                        var normal=Vector3.Cross(a1-a0,b0-a0).normalized;
                        for(int band=0;band<8;band++){
                            float lo=band/8f,hi=(band+1)/8f;
                            var e=Vector3.Lerp(a0,b0,lo)+normal*.031f;
                            var f=Vector3.Lerp(a1,b1,lo)+normal*.031f;
                            var g=Vector3.Lerp(a1,b1,hi)+normal*.031f;
                            var h=Vector3.Lerp(a0,b0,hi)+normal*.031f;
                            var p=(e+f+g+h)*.25f+normal*.092f;
                            this.m.Tri(World(e),World(f),World(p),0xd4b684,39);
                            this.m.Tri(World(f),World(g),World(p),0xc1a56e,39);
                            this.m.Tri(World(g),World(h),World(p),0xb99c68,39);
                            this.m.Tri(World(h),World(e),World(p),0xcbaa71,39);
                        }
                    }
                }
                Lettering("ITC",V(201.05f,18.39f,-39.27f),2.94f,0xb48648);
                for(int k=-5;k<=5;k++){
                    var p=V(180.11f+2.16f*k,.22f,-40.64f);
                    Beam(p,H(p,12.78f),.114f,k%2==0?Stone:Amber,41,5);
                }
                for(int i=-3;i<=3;i++){
                    var p=V(180.11f+i*2.18f,4.97f,-40.69f);
                    var q=V(p.x,4.79f,-44.11f+.41f*Mathf.Pow(i/3f,2));
                    Beam(p,q,.074f,Amber,41,5);
                    if(i==3)break;
                    var r=V(q.x+2.18f,4.79f,-44.11f+.41f*Mathf.Pow((i+1)/3f,2));
                    Glaze(p,p+Vector3.right*2.18f,r,q,Ice);
                    Beam(q,r,.092f,Amber,41,5);
                    Beam(q-Up*.11f,r-Up*.11f,.042f,0xfde4b4,5,4);
                }
                // The glazed galleries open onto the interior pedestrian trail.
                for(int k=0;k<7;k++){
                    var a=V(215.74f,.13f,68.48f+6.91f*k);
                    var b=a+V(4.93f,0,0);
                    var p=H(a,6.01f);var q=H(b,5.11f);
                    Beam(a,p,.148f,Nickel,41,6);Beam(p,q,.137f,Alu,41,5);
                    if(k==6)break;
                    var n=V(0,0,6.91f);
                    Quad(p,p+n,q+n,q,0xa3bcc5,16);
                    Beam(q,q+n,.141f,Stone,41,5);
                }
            }
            void OfficesCourt(){
                var court=Round(57.18f,1.13f,46.88f,84.18f,8.12f,0);
                Band(court,-1.63f,.138f,0xb1ada5,34,true);
                var steps=Round(57.21f,28.71f,38.4f,25.29f,9.38f,0);
                Band(steps,.138f,.54f,Stone,34,true);
                var pavilion=Round(57.21f,33.61f,31.08f,13.93f,6.12f,0);
                Band(pavilion,.54f,9.39f,0x6d8e95,18);
                var cornice=Round(57.21f,33.61f,33.24f,15.31f,6.79f,0);
                Band(cornice,9.39f,10.48f,Stone,41,true,true);
                Skylight(57.21f,33.61f,11.99f,5.69f,10.48f,2.88f);
                Passage(V(53.19f,0,37.32f),V(47.19f,0,53.77f),3.74f,8.34f);
                var pool=Round(57.15f,-11.41f,8.82f,39.46f,4.29f,0);
                Band(pool,.138f,.47f,Stone,34,true);
                Band(Round(57.15f,-11.41f,7.96f,38.41f,3.86f,0),.47f,.54f,0x548687,16,true);
                if(!near)return;
                for(int j=0;j<5;j++){
                    float z=-29.8f+j*8.74f;
                    for(int side=-1;side<=1;side+=2){
                        float x=57.2f+side*15.14f;
                        var planter=Round(x,z,3.94f,7.05f,1.83f,0);
                        Band(planter,.138f,.66f,0xc9c5b9,34,true);
                        Band(Round(x,z,3.44f,6.61f,1.51f,0),.66f,1.12f,0x5a734e,38,true);
                        Box(.62f,4.82f,.14f,.55f,0xa68b6a,42,x-side*2.83f,z);
                    }
                    for(int k=-1;k<=1;k+=2){
                        float x=57.2f+k*9.32f;
                        Drum(7,.14f,.086f,.13f,4.41f,Tin,41,x,z+2.17f);
                        Drum(8,.31f,.28f,4.41f,4.73f,0xffedc1,5,x,z+2.17f);
                    }
                }
            }
        }
    }
}
