using System;
using UnityEngine;

namespace ReCivil {
    // Independent Cape support campuses, each with its own terrain anchor.
    // Building footprints and bearings © OpenStreetMap contributors, ODbL 1.0.
    public sealed class CapeWorks : Form {
        public sealed class Site {
            public readonly string Id,Parent;
            public readonly double Lat,Lon;
            public readonly float HalfEast,HalfNorth;
            public Site(string id,string parent,double lat,double lon,float halfEast,float halfNorth) {
                Id=id;Parent=parent;Lat=lat;Lon=lon;HalfEast=halfEast;HalfNorth=halfNorth;
            }
        }
        public static readonly Site[] Sites={
            new Site("KSCControl","VAB",28.585315604,-80.649302639,91,74),
            new Site("KSCSupport","VAB",28.585108760,-80.652149827,69,44),
            new Site("KSCPress","VAB",28.581628388,-80.646455452,67,55),
            new Site("KSC39AFactory","KSC39A",28.604099239,-80.603943734,84,75),
            new Site("KSC39AStar","KSC39A",28.608246907,-80.601132820,64,64),
            new Site("CCS40Factory","CCS40",28.560025666,-80.577572386,56,70),
            new Site("CCS41VIF","CCS41",28.578266134,-80.583497304,60,97)
        };
        const int Shell=0xe2e3df,Frame=0x9da6ac,Sill=0x697580,Edge=0xbec5cc,Aluminium=0xaeb7bc;
        const int Glazing=0x354c5a,Smoke=0x36434e,Asphalt=0x747878,Paving=0xb6b5af,Stripe=0xe5bd68;
        const float Rad=.01745329252f;
        readonly bool far;
        CapeWorks(Batch b,bool distant):base(b,Vector3.zero) {far=distant;}
        public static Batch Build(string id,bool far) {
            var result=new Batch();
            var work=new CapeWorks(result,far);
            switch(id) {
                case "KSCControl":work.Control();break;
                case "KSCSupport":work.Support();break;
                case "KSCPress":work.Media();break;
                case "KSC39AFactory":work.FalconHall(true);break;
                case "KSC39AStar":work.Orbital();break;
                case "CCS40Factory":work.FalconHall(false);break;
                case "CCS41VIF":work.Integration();break;
                default:throw new ArgumentException("Unknown Cape campus",nameof(id));
            }
            return result;
        }
        void Side(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 toward,int colour,int style=42) {
            if(Vector3.Dot(Vector3.Cross(b-a,c-a),toward)>0)Quad(a,b,c,d,colour,style);
            else Quad(a,d,c,b,colour,style);
        }
        void Pane(float x,float z,float width,float low,float high,int rgb,int style=42,int side=1) {
            float l=x-side*width*.5f,r=x+side*width*.5f;
            Quad(V(l,low,z),V(r,low,z),V(r,high,z),V(l,high,z),rgb,style);
        }
        void Paint(float x,float z,float width,float length,float y,int rgb) {
            var r=Rect(width,length,y,x,z);
            Quad(r[0],r[1],r[2],r[3],rgb,43);
        }
        void Utility(float x,float z,float length,float width,float baseY,float height) {
            Box(length,width,baseY,height,0xb9bcb9,40,x,z);
            Box(length+.31f,width+.32f,height-.21f,height+.14f,Frame,41,x,z);
            if(far)return;
            for(int k=-1;k<=1;k+=2) {
                float edge=z+k*(width*.5f+.05f);
                Pane(x,edge,length*.77f,baseY+.28f,height-.41f,Smoke,41,k);
                int n=Math.Max(2,(int)((height-baseY)/.45f));
                for(int i=1;i<n;i++) {
                    float y=baseY+.28f+(height-baseY-.69f)*i/n;
                    Pane(x,edge+k*.068f,length*.77f,y,y+.113f,Aluminium,41,k);
                }
            }
        }
        void Pipe(Vector3 a,Vector3 b,float radius,int col,int sides=5) {Beam(a,b,radius,col,41,far?4:sides);}
        void Railing(Vector3 a,Vector3 b,int rgb=0xb6b9b8) {
            if(far)return;
            int count=Math.Max(1,(int)Math.Ceiling((b-a).magnitude/3.33f));
            for(int j=0;j<=count;j++) {
                var p=Vector3.Lerp(a,b,j/(float)count);
                Pipe(p,p+Vector3.up*1.1f,.051f,rgb,4);
            }
            Pipe(a+Vector3.up*1.08f,b+Vector3.up*1.08f,.054f,rgb,4);
            Pipe(a+Vector3.up*.57f,b+Vector3.up*.57f,.045f,rgb,4);
        }
        void Post(float x,float z,float height,float size=.123f) {
            Drum(far?5:7,size*1.36f,size,-.44f,height,Frame,41,x,z);
            Box(.84f,.36f,height-.18f,height+.25f,0xf2d399,5,x,z);
        }


        // The LCC is oblique to the assembly building. Looking from the launch
        // complexes its firing room glass is tilted forward under deep vertical fins.
        void Control() {
            origin=V(8.82f,0,-1.4f);yaw=-35.6f*Rad;
            const float w=115.2f,d=55.12f;
            Box(w+4.17f,d+5.27f,-4.58f,.17f,Paving,43);
            Box(w,d,.16f,6.86f,0xc2c3c0,43);
            Box(w,d-1.48f,6.8f,22.14f,Shell,42,0,-.74f);
            Box(w+1.34f,d+.78f,6.4f,7.37f,0xc1c3c6,43);
            Box(w+1.07f,d+.47f,21.86f,23.16f,0xdfe1df,42);
            Paint(0,0,113.9f,54.04f,23.23f,0x989e9f);
            // Four broad firing rooms and two viewing galleries separated by inset glazed returns.
            float left=-56.34f;
            for(int i=0;i<6;i++) {
                float size=i==0 || i==5?8.46f:21.23f;
                float right=left+size;
                bool narrow=i==0 || i==5;
                float high=22.15f,baseY=narrow?11.31f:10.54f;
                float z=narrow?29.38f:30.6f;
                var a=V(left,baseY,z);var b=V(right,baseY,z);
                var c=V(right,high,27.56f);var e=V(left,high,27.56f);
                var f=V(left,7.17f,26.34f);var g=V(right,7.17f,26.34f);
                Side(a,b,c,e,Vector3.forward,0x243b49,18);
                Side(a,f,g,b,Vector3.forward,0xd1d3d3,42);
                for(int k=0;k<2;k++) {
                    float x=k==0?left:right;var sign=k==0?-Vector3.right:Vector3.right;
                    var foot=V(x,7.17f,26.17f);var nose=V(x,baseY,z+.66f);var head=V(x,high,28.31f);
                    Side(foot,nose,head,V(x,high,26.02f),sign,Shell,42);
                    Pipe(nose,head,narrow?.234f:.39f,Shell,6);
                    Pipe(foot,nose,.36f,0xcfd1ce);
                }
                Box(size+.46f,2.97f,high-.2f,23.24f,Shell,42,(left+right)*.5f,27.2f);
                Pipe(a+Vector3.forward*.42f,b+Vector3.forward*.42f,.29f,Shell,7);
                if(i<5)Pane(right+1.08f,26.12f,2.15f,10.06f,20.13f,Glazing,18);
                if(!far) {
                    int count=narrow?6:14;
                    for(int j=1;j<count;j++) {
                        float h=j/(float)count;
                        var p=Vector3.Lerp(a,b,h);var q=Vector3.Lerp(e,c,h);
                        var r=p+V(.21f,0,.82f);var t=q+V(.21f,0,.82f);
                        Side(p,r,t,q,Vector3.right,0x7b858b,41);
                        Side(p,r,t,q,-Vector3.right,0x969ca0,41);
                        Pipe(r,t,.079f,0xadb4b7,4);
                    }
                    for(int j=1;j<6;j++) {
                        var p=Vector3.Lerp(a,e,j/6f)+Vector3.forward*.071f;
                        Pipe(p,p+Vector3.right*size,.089f,0x818c95,4);
                    }
                }
                left=right+2.16f;
            }
            if(!far) {
                for(int side=-1;side<=1;side+=2) {
                    int bays=31;
                    for(int j=0;j<bays;j++) {
                        float x=-55.17f+j*3.68f;
                        Pane(x,27.61f*side,3.12f,.78f,3.37f,j%7==0?WindowWarm:Glazing,18,side);
                        Pane(x,27.64f*side,2.64f,4.36f,5.77f,0x69787e,18,side);
                        if(side<0)for(int k=0;k<3;k++)Pane(x,-27.64f,2.89f,8.65f+k*4.31f,11.31f+k*4.31f,0x526572,18,-1);
                        Box(.31f,.46f,.24f,side<0?21.97f:6.76f,0xcccfce,43,x-1.79f,side*27.61f);
                    }
                    var a=V(-57,23.17f,side*26.93f);var b=V(57,23.17f,side*26.93f);
                    Railing(a,b);
                    Railing(b,V(57,23.17f,0));Railing(a,V(-57,23.17f,0));
                    for(int i=0;i<8;i++) {
                        float z=-24.44f+6.53f*i;
                        float x=side*57.66f;
                        Box(.19f,5.48f,3.47f,4.96f,0x64747b,18,x,z);
                        if(i%2==1)Box(.23f,2.19f,7.98f,19.41f,0x9ca1a1,41,x,z);
                    }
                }
                for(int j=0;j<5;j++) {
                    float x=-45.7f+22.1f*j;
                    Utility(x,-12.23f,11.73f,6.67f,23.2f,25.15f);
                    Box(8.4f,4.32f,23.1f,24.04f,Frame,41,x+2.14f,8.47f);
                    for(int k=0;k<3;k++)Drum(14,.97f,.97f,24.03f,24.36f,0x4e555a,41,x-.4f+k*2.53f,8.49f);
                    Pipe(V(x,23.82f,-9),V(x,23.82f,6.35f),.285f,Edge,7);
                }
                for(int k=0;k<3;k++) {
                    float x=25.41f+k*9.57f;
                    Pipe(V(x,23.19f,15.14f),V(x,26.22f,15.14f),.163f,Frame,6);
                    // Thin parabolic antennae above the control room parapet.
                    Dish(x,26.24f,15.14f,1.69f+k*.24f);
                }
                for(int j=0;j<2;j++) {
                    float x=j==0?-51.82f:50.02f;
                    Pipe(V(x,23.2f,-18.2f),V(x,29.93f,-18.2f),.101f,Frame,6);
                    Drum(6,.19f,.18f,29.91f,30.04f,0xe05246,5,x,-18.2f);
                }
                Box(24.1f,4.76f,3.84f,4.33f,Edge,41,-5.8f,29.78f);
                for(int j=0;j<5;j++)Box(.2f,.19f,-.41f,3.91f,Frame,41,-16.8f+5.45f*j,31.47f);
            }
            origin=Vector3.zero;yaw=0;
            // w37428244 joins the western LCC corner to the VAB high/low bay junction.
            Vector3 start=V(-81.1f,0,41.08f),end=V(-51.5f,0,10.21f);
            origin=(start+end)*.5f;yaw=Mathf.Atan2(end.z-start.z,end.x-start.x);
            float run=(end-start).magnitude;
            Box(run,4.07f,8.72f,9.45f,Sill,41);
            Box(run,3.97f,9.42f,12.68f,0x789098,18);
            Box(run+.37f,4.46f,12.63f,13.12f,Shell,41);
            for(int k=-1;k<=1;k+=2) {
                Box(1.24f,3.92f,-3.65f,8.76f,0xc6c4c0,43,9.96f*k);
                if(far)continue;
                for(int j=0;j<14;j++) {
                    float x=run*(j/14f-.5f);
                    Box(.19f,.25f,9.34f,12.73f,Shell,41,x,2.02f*k);
                    Pipe(V(x,j%2==0?9.42f:12.63f,2.06f*k),V(x+run/14,j%2==0?12.63f:9.42f,2.06f*k),.093f,Edge,4);
                }
            }
        }
        const int WindowWarm=0x8b938d;
        void Dish(float x,float y,float z,float r) {
            var p=V(x,y,z);var axis=V(.24f,.65f,.72f).normalized;
            var t=Vector3.Cross(Vector3.up,axis).normalized;var n=Vector3.Cross(axis,t);
            Vector3 Rim(int i,float u) {
                float a=i*Mathf.PI/9;
                return p+(t*Mathf.Cos(a)+n*Mathf.Sin(a))*r*u+axis*(r*u*u*.32f);
            }
            for(int j=0;j<18;j++) {
                var a=Rim(j,.42f);var b=Rim(j+1,.42f);
                m.Tri(World(p),World(a),World(b),Shell,41);
                m.Tri(World(p),World(b),World(a),Edge,41);
                Side(a,b,Rim(j+1,1),Rim(j,1),axis,Shell,41);
                Side(a,b,Rim(j+1,1),Rim(j,1),-axis,Edge,41);
                if(j%6==0)Pipe(Rim(j,1),p+axis*(r*.88f),.044f,Edge,4);
            }
        }


        // Shallow roof trusses, paired outward opening doors and projecting seals.
        // The 39A and SLC-40 structures differ in width, roof finish, doors and bearing.
        void FalconHall(bool kennedy) {
            float h=kennedy?24.4f:18.94f;
            float w=kennedy?44.68f:39.21f;
            float d=kennedy?91.84f:100.65f;
            float front=d*.5f,side=w*.5f;
            origin=kennedy?V(-23.56f,0,-2.6f):V(-.87f,0,.71f);
            yaw=kennedy?0:-9.32f*Rad;
            Box(w+12,d+9.88f,-4.48f,.19f,Paving,43);
            Box(w,d,.12f,1.62f,0xbfbfba,43);
            Box(w,d,1.58f,h-.38f,kennedy?Shell:0xc8cdca,40);
            for(int sign=-1;sign<=1;sign+=2) {
                var a=V(sign*(side+.68f),h,-front-.65f);
                var b=V(sign*(side+.68f),h,front+.65f);
                var c=V(0,h+2.33f,front+.65f);
                var e=V(0,h+2.33f,-front-.65f);
                Side(a,b,c,e,Vector3.up,kennedy?0x9caab8:0x878f94,40);
                Side(a,b,b-Vector3.up*.93f,a-Vector3.up*.93f,Vector3.right*sign,Edge,41);
                Box(.95f,d+.83f,h-.64f,h+.12f,Edge,41,sign*(side+.35f),0);
                if(!far) {
                    int seams=(int)Math.Round(d/2.61f);
                    for(int j=1;j<seams;j++) {
                        float f=j/(float)seams;
                        Pipe(Vector3.Lerp(a,b,f)+Vector3.up*.049f,Vector3.Lerp(e,c,f)+Vector3.up*.049f,.053f,0xb2bbc2,4);
                    }
                    for(int j=0;j<11;j++) {
                        float z=-d*.45f+d*.09f*j;
                        Box(.185f,.281f,1.58f,h-.34f,0xa5abb0,41,sign*(side+.085f),z);
                        if(j%3==0) {
                            Box(.113f,2.57f,.22f,3.46f,Frame,42,sign*(side+.09f),z+2.46f);
                            Box(.17f,.75f,1.59f,2.94f,Glazing,18,sign*(side+.16f),z+2.46f);
                            Box(1.22f,3.11f,3.34f,3.65f,Smoke,41,sign*(side+.54f),z+2.46f);
                        }
                        if(!kennedy || sign<0)Box(.24f,4.49f,h-5.54f,h-4.72f,0x83949c,18,sign*(side+.054f),z+3.12f);
                    }
                    for(int j=0;j<3;j++) {
                        float z=(j-1)*d*.3f;
                        Box(2.32f,6.13f,h+1.88f,h+2.81f,Frame,40,sign*3.6f,z);
                        Box(2.62f,6.47f,h+2.74f,h+3.03f,Edge,41,sign*3.6f,z);
                    }
                }
                float face=front*sign;
                var l=V(-side,h-.42f,face);var r=V(side,h-.42f,face);var peak=V(0,h+2.33f,face);
                if(sign==1)m.Tri(World(l),World(r),World(peak),Shell,40);
                else m.Tri(World(r),World(l),World(peak),Shell,40);
                for(int k=-1;k<=1;k+=2) {
                    var from=V(k*(side+.65f),h,sign*(front+.63f));var to=V(0,h+2.33f,sign*(front+.63f));
                    Side(from,to,to-Vector3.up*.84f,from-Vector3.up*.84f,sign*Vector3.forward,Edge,41);
                }
                float z0=face+.13f*sign;
                float gate=kennedy?(sign>0?17.22f:25.31f):(sign>0?18.31f:11.16f);
                float door=h-(sign>0?2.34f:5.91f);
                Pane(0,z0,gate+1.86f,.21f,door+.74f,0x626e77,41,sign);
                Pane(0,z0+.052f*sign,gate,.24f,door,0xbcc4c9,40,sign);
                Box(gate+2.71f,1.27f,door+.47f,door+1.08f,0x89939b,41,0,face+.42f*sign);
                if(far)continue;
                for(int k=-1;k<=1;k+=2) {
                    Box(.45f,.92f,.31f,door+.72f,0x939ea5,41,k*(gate*.5f+.55f),face+.35f*sign);
                    float x=k*(side+gate*.5f)*.5f;
                    Pane(x,z0,2.51f,.18f,3.62f,0x929da4,41,sign);
                    Pane(x,z0+sign*.062f,1.89f,1.32f,2.81f,Glazing,18,sign);
                    Box(.25f,.25f,.14f,1.35f,Stripe,42,x+1.67f,face+1.74f*sign);
                }
                for(int j=1;j<12;j++) {
                    float y=j*door/12;
                    Pane(0,z0+.134f*sign,gate,y,y+.096f,0x8d999f,41,sign);
                    if(j==4 || j==7)for(int u=-3;u<=3;u++)Pane(u*gate/7,z0+.15f*sign,gate/8.6f,y+.25f,y+.87f,Glazing,18,sign);
                }
            }
            if(kennedy) {
                // East-wall flag assembled from architectural paint bands.
                if(!far) {
                    for(int i=0;i<13;i++)
                        Box(.117f,9.58f,12.67f+i*.39f,13.06f+i*.39f,i%2==0?0xbd4a4c:SnowPaint,42,side+.2f,-29.4f);
                    Box(.16f,4.41f,15.01f,17.75f,0x334c73,42,side+.27f,-31.93f);
                    for(int j=0;j<5;j++)for(int k=0;k<7;k++)
                        Box(.091f,.21f,15.25f+j*.51f,15.44f+j*.51f,SnowPaint,42,side+.396f,-33.67f+k*.58f);
                    FacadeLetters(side+.26f,15.43f,-11.04f,1.58f,"SPACEX",0x244e74);
                }
                origin=Vector3.zero;yaw=0;
                Box(40,20,-3.1f,.23f,Paving,43,51.81f,35.22f);
                Box(37.93f,16.97f,.18f,6.71f,0xcac8bc,42,51.81f,35.22f);
                Box(38.73f,17.78f,6.68f,7.07f,0x979f9f,41,51.81f,35.22f);
                if(!far) {
                    for(int j=0;j<10;j++)Pane(35.53f+3.47f*j,43.81f,2.93f,1.34f,4.87f,Glazing,18);
                    Utility(47,36,8.53f,4.38f,7.05f,8.64f);
                    Utility(58,36,7.58f,4.26f,7.05f,8.37f);
                    Post(74,46,9.2f);Post(30,46,9.2f);
                }
                Box(37.8f,132,-3.81f,.09f,Asphalt,43,19.66f,-4.5f);
                if(!far)for(int i=0;i<16;i++) {
                    float z=-64.92f+5.08f*i;
                    Paint(30.03f,z,10.61f,.17f,.14f,0xebe9dd);
                }
            } else {
                Utility(23.25f,-22.36f,6.57f,18.3f,-3.17f,6.32f);
                if(!far) {
                    Post(21,42,7.66f);Post(-22,-47,8.72f);
                }
            }
        }
        const int SnowPaint=0xecebe6;
        // Simple sans-serif painted wall lettering, expressed in the physical facade plane.
        void FacadeLetters(float face,float y,float z,float unit,string text,int ink) {
            void Stroke(float x0,float y0,float x1,float y1) {
                var a=V(face,y+y0*unit,z+x0*unit);var b=V(face,y+y1*unit,z+x1*unit);
                var n=Vector3.Cross(Vector3.right,b-a).normalized*(unit*.135f);
                Side(a-n,b-n,b+n,a+n,Vector3.right,ink,42);
            }
            for(int i=0;i<text.Length;i++) {
                float x=i*3.87f,r=x+3.05f,c=x+1.54f;
                switch(text[i]) {
                    case 'S':Stroke(x,0,r,0);Stroke(r,0,r,1.53f);Stroke(r,1.53f,x,1.53f);Stroke(x,1.53f,x,3);Stroke(x,3,r,3);break;
                    case 'P':Stroke(x,0,x,3);Stroke(x,3,r,3);Stroke(r,3,r,1.51f);Stroke(r,1.51f,x,1.51f);break;
                    case 'A':Stroke(x,0,c,3);Stroke(c,3,r,0);Stroke(x+.75f,1.22f,r-.75f,1.22f);break;
                    case 'C':Stroke(x,0,x,3);Stroke(x,3,r,3);Stroke(x,0,r,0);break;
                    case 'E':Stroke(x,0,x,3);Stroke(x,3,r,3);Stroke(x,0,r,0);Stroke(x,1.5f,r-.51f,1.5f);break;
                    case 'X':Stroke(x,0,r,3);Stroke(x,3,r,0);break;
                }
            }
        }
        void Integration() {
            // The tall Atlas/Vulcan VIF is set approximately 570 m behind the mount.
            origin=V(.23f,0,.12f);yaw=2.1f*Rad;
            const float h=86.2f,w=29.71f,d=25.86f;
            Box(72.42f,104.3f,-4.16f,.21f,Paving,43,0,-7);
            Box(w,d,.18f,h,0xe4e2d9,40);
            Box(w+1.09f,d+1.11f,h-.41f,h+.51f,0xb4bbbf,41);
            for(int side=-1;side<=1;side+=2) {
                float z=side*(d*.5f+.113f);
                Pane(0,z,21.69f,.21f,h-6.33f,0x8c9599,40,side);
                Pane(0,z+side*.11f,18.84f,.25f,h-8.8f,0xb8bdc0,40,side);
                Box(22.6f,2.16f,h-8.19f,h-6.46f,Frame,41,0,z+.59f*side);
                for(int t=-1;t<=1;t+=2) {
                    Box(.84f,1.19f,.18f,h-6.77f,Shell,41,t*9.73f,z+.53f*side);
                    Box(3.32f,3.15f,.18f,h-2.93f,0xcececa,40,t*13.28f,z+1.09f*side);
                }
                if(far)continue;
                for(int j=1;j<20;j++) {
                    float y=j*3.76f;
                    Pane(0,z+side*.22f,18.82f,y,y+.171f,0x848f98,41,side);
                    for(int k=-1;k<=1;k+=2)Box(3.38f,.22f,y-.76f,y+.08f,0x52676f,18,k*13.28f,z+2.69f*side);
                }
                Railing(V(-14.85f,h+.53f,z),V(14.85f,h+.53f,z));
                for(int j=0;j<6;j++) {
                    float x=side*(w*.5f+.07f),u=-10+j*4.02f;
                    Box(.24f,.19f,.26f,h-.43f,0xbbbcb6,41,x,u);
                    if(j%2==1)for(int k=0;k<10;k++)Box(.16f,2.61f,6.89f+k*7.32f,8.06f+k*7.32f,0x788b95,18,x,u+1.62f);
                }
            }
            Utility(2,3,12.89f,8.24f,h+.48f,h+3.26f);
            if(!far) {
                // External transfer stair, perforated landings and contrasting diagonal braces.
                for(int j=0;j<15;j++) {
                    float y=23.68f+j*3.93f;
                    Box(3.36f,7.36f,y-.21f,y,Frame,41,-16.94f,-1.31f);
                    float lo=y-3.93f;
                    for(int k=0;k<2;k++) {
                        var p=V(-16.71f+k*.87f,lo+k*1.965f,k==0?-4.52f:1.72f);
                        var q=p+V(0,1.965f,k==0?6.24f:-6.24f);
                        var dx=Vector3.right*.42f;
                        Side(p-dx,p+dx,q+dx,q-dx,Vector3.up,Sill,41);
                        Pipe(p+Vector3.up*.92f,q+Vector3.up*.92f,.074f,Stripe,4);
                    }
                    Pipe(V(-18.43f,y,-4.69f),V(-18.43f,lo,2.21f),.13f,Aluminium,5);
                    Railing(V(-18.56f,y,-4.82f),V(-18.56f,y,2.16f));
                }
                for(int s=-1;s<=1;s+=2)Box(.32f,.31f,22.5f,79.02f,Frame,41,-18.51f,-1.31f+s*3.46f);
            }
            // Access galleries step down to the west transfer and support building.
            Box(12.61f,18.3f,-3.27f,23.25f,0xd8d8d2,40,-20.35f,-.55f);
            Box(13.47f,18.72f,23.15f,23.74f,Frame,41,-20.35f,-.55f);
            Box(11.84f,13.45f,-3.27f,12.33f,0xd0d0c9,40,20.41f,-2.64f);
            if(far)return;
            Box(23.18f,69.94f,-3.14f,.126f,0x929394,43,2.57f,49.36f,-.189f);
            for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2) {
                var p=V(5.64f*j+1.07f*k,.286f,13.8f);
                Pipe(p,p+V(11.9f,0,69.5f),.112f,Smoke,5);
            }
            for(int j=-1;j<=1;j+=2) {
                for(int k=0;k<14;k++) {
                    float y=5.13f+k*5.47f;
                    Box(.52f,.52f,y,y+5.15f,Frame,41,j*15.24f,-.66f);
                    Box(1.05f,2.7f,y-.51f,y,Frame,41,j*15.12f,-.66f);
                }
                Post(j*31,36,16.01f,.27f);Post(j*31,-45,16.01f,.27f);
            }
        }


        void Support() {
            // West VAB annex and the short roof that enters the low bay.
            origin=V(-.64f,-.01f,-4.71f);yaw=13.33f*Rad;
            Box(83,36.34f,-3.64f,.23f,Paving,43);
            Box(77.64f,31.77f,.21f,12.49f,0xcccfcf,40);
            Box(78.31f,32.46f,12.46f,12.84f,Edge,41);
            Box(18.79f,20.87f,-3.92f,8.67f,Shell,40,-31.49f,25.98f);
            Box(19.39f,21.55f,8.62f,9.06f,Sill,41,-31.49f,25.98f);
            Box(22.81f,6.15f,4.12f,7.83f,Shell,40,49.19f,13.28f);
            Box(22.98f,6.46f,7.78f,8.34f,Frame,41,49.22f,13.28f);
            if(far)return;
            for(int i=0;i<14;i++) {
                float x=-35.87f+5.48f*i;
                Pane(x,-15.99f,4.52f,1.12f,4.11f,Glazing,18,-1);
                Pane(x,-15.99f,4.52f,7.08f,9.86f,Glazing,18,-1);
                Box(.21f,.4f,.17f,12.58f,Frame,41,x-2.71f,-15.92f);
            }
            for(int k=0;k<4;k++) {
                Utility(-25+17.22f*k,2,9.3f,5.32f,12.82f,14.46f);
                if(k<3)Pipe(V(-25+17.22f*k,13.33f,2),V(-7.78f+17.22f*k,13.33f,2),.24f,Frame);
                Box(.47f,3.77f,-2.17f,4.26f,Paving,43,41.25f+k*5.97f,13.28f);
            }
        }
        void Media() {
            // Waterside press-site buildings and a freestanding clock enclosure.
            Box(99.67f,44.33f,-3.78f,.07f,Paving,43,0,-.41f);
            for(int k=-1;k<=1;k+=2) {
                origin=V(k*21.52f,0,k*.68f);yaw=k*.35f;
                Box(35.81f,23.4f,.068f,7.01f,0xc8c7bf,42);
                Loft(Rect(37.27f,24.77f,6.94f),Rect(34.76f,2.42f,9.66f),0x8c9b9d,40);
                Box(35.08f,2.67f,9.61f,9.94f,Frame,41);
                for(int s=-1;s<=1;s+=2) {
                    Pane(0,11.76f*s,34.73f,2.13f,5.58f,Glazing,18,s);
                    Box(36.64f,3.53f,5.91f,6.41f,Shell,42,0,13.02f*s);
                    if(far)continue;
                    for(int i=-6;i<=6;i++) {
                        Box(.17f,.29f,.08f,6.23f,Edge,41,2.72f*i,s*11.88f);
                        if(i%2==0)Box(.26f,.28f,-.2f,6.09f,Shell,43,2.72f*i,s*14.27f);
                    }
                }
            }
            origin=V(10.34f,0,33.89f);yaw=-.43f;
            Box(13.1f,3.66f,-3.43f,.27f,Paving,43);
            Box(9.09f,1.73f,.26f,1.42f,Smoke,41);
            Box(9.48f,2.03f,1.41f,4.57f,Frame,41);
            Pane(0,-1.04f,9.21f,1.63f,4.37f,0x27383d,18,-1);
            if(far)return;
            for(int k=0;k<6;k++) {
                float x=(k-2.5f)*1.23f;
                for(int j=-1;j<=1;j+=2) {
                    Pane(x+j*.38f,-1.088f,.113f,2.31f,3.66f,0xe4c390,42,-1);
                    Pane(x,-1.088f,.76f,2.94f+.67f*j,3.06f+.67f*j,0xe4c390,42,-1);
                }
            }
            Post(-12.4f,2.11f,13.48f);Post(10.27f,-1.88f,9.56f);
        }
        void Orbital() {
            // The separate Florida orbital integration structure is represented as
            // the open, unfinished lattice in the 2025 construction photographs.
            yaw=-32.7f*Rad;
            const float h=144.5f,w=11.27f;
            Box(59,51,-3.97f,.21f,0xb9b6ae,43,0,0);
            Loft(Rect(19.41f,19.4f,.17f),Rect(13.8f,13.8f,4.54f),0xaaa9a4,43);
            Box(w+1.68f,w+1.67f,4.51f,5.32f,0x646c6e,41);
            Box(3.37f,3.79f,5.19f,h-.67f,0x5f686d,40,-2.55f,-2.41f);
            const int lifts=9;
            for(int i=0;i<4;i++) {
                float a=i*Mathf.PI*.5f;
                var u=Rotate(Vector3.right,a);var n=Rotate(Vector3.forward,a);
                var p=(n-u)*w*.5f;var q=(n+u)*w*.5f;
                Box(.82f,.82f,5.29f,h-.36f,0x526068,41,p.x,p.z);
                for(int j=0;j<lifts;j++) {
                    float lo=5.27f+j*(h-6.48f)/lifts,hi=5.27f+(j+1)*(h-6.48f)/lifts;
                    var b=p+lo*Vector3.up;var c=q+hi*Vector3.up;
                    Pipe(b,c,.283f,0x62686a,7);Pipe(q+lo*Vector3.up,p+hi*Vector3.up,.263f,0x5d6466,7);
                    Pipe(p+hi*Vector3.up,c,.36f,0x545b5e,6);
                    if(!far) {
                        var y=(hi+lo)*.5f*Vector3.up;
                        Pipe(p+y,q+y,.152f,Frame,5);
                        Pipe(n*(w*.5f)+lo*Vector3.up,n*(w*.5f)+hi*Vector3.up,.117f,Sill,5);
                    }
                }
            }
            for(int j=1;j<=18;j++) {
                float y=5.27f+j*(h-6.48f)/18;
                Box(w-.54f,w-.56f,y-.27f,y,0x757c7e,41);
                if(far)continue;
                Box(2.74f,.44f,y-.75f,y-.26f,0xa6a7a1,41,-2.32f,-4.98f);
                var l=V(-4.88f,y,-5.04f);var r=V(4.88f,y,-5.04f);
                Railing(l,r,0xa3a196);
                for(int k=0;k<2;k++) {
                    int t=k==0?-1:1;
                    var p=V(t*3.7f,y-7.56f+3.78f*k,2.1f+k*1.64f);
                    var q=V(-t*3.7f,p.y+3.78f,p.z);
                    var v=V(0,0,.72f);
                    Side(p-v,q-v,q+v,p+v,Vector3.up,0x8d8e89,41);
                    Pipe(p-v+Vector3.up,q-v+Vector3.up,.077f,Stripe);
                }
            }
            Box(13.18f,13.31f,h-1.3f,h,Smoke,41);
            for(int k=-1;k<=1;k+=2) {
                Box(1.32f,17.01f,h-.82f,h+.08f,0x565d61,41,k*4.67f,.2f);
                Drum(7,.18f,.15f,h,h+.49f,0xdc4635,5,k*4.67f,6.16f);
            }
            Utility(16,7,11.42f,8.1f,-3.87f,5.24f);
            Utility(15,-7,12.46f,4.1f,-3.87f,4.91f);
            if(far)return;
            for(int j=0;j<3;j++) {
                float x=-22.69f+j*4.2f;
                Drum(14,1.63f,1.63f,.17f,8.72f,Shell,42,x,-13.8f);
                Drum(14,1.63f,.57f,8.71f,9.43f,Shell,42,x,-13.8f);
            }
            Post(27,-21,12.31f);Post(-27,21,12.31f);
        }
    }
}
