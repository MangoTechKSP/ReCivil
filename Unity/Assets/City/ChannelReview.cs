using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Survey coordinates are already oriented east/north. Only the tower
        // above a surveyed podium is drawn in its own structural grid.
        private bool BuildChannelReview(SurveyMark b){
            switch(b.Id){
                case "Battersea":BatterseaWorks();break;
                case "OSM96937598":ChannelHeron(b);break;
                case "OSM166431059":ChannelNatWest(b);break;
                case "OSM389881291":ChannelBlackfriars(b);break;
                case "OSM34038684":case "OSM34038685":ChannelBarbican(b);break;
                case "OSM556686921":ChannelAxe(b);break;
                case "OSM82466977":ChannelFirst(b);break;
                case "OSM82467015":ChannelD2(b);break;
                case "OSM67865482":case "OSM67865771":case "OSM67865438":ChannelNuages(b);break;
                default:return false;
            }
            return true;
        }

        const int ChMetal=0xc0cbce,ChShadow=0x37474f,ChBlue=0x668696;
        void ChannelCap(SurveyMark b,float h,int paint){
            for(int i=0;i<b.Cap.Length;i+=3){
                m.Tri(World(Batch.P(b.Plan[b.Cap[i]],h)),World(Batch.P(b.Plan[b.Cap[i+1]],h)),
                      World(Batch.P(b.Plan[b.Cap[i+2]],h)),paint);
            }
        }
        void ChannelBase(SurveyMark b,float h){
            for(int i=0;i<b.Plan.Length;i++){
                var a=Batch.P(b.Plan[i],0);var c=Batch.P(b.Plan[(i+1)%b.Plan.Length],0);
                var up=Vector3.up*(h-.32f);
                Quad(a-Vector3.up*2,c-Vector3.up*2,c+up,a+up,ChShadow,4);
                Quad(a+up,c+up,c+Vector3.up*h,a+Vector3.up*h,ChMetal);
                if(far)continue;
                int n=Mathf.FloorToInt((c-a).magnitude/3.7f);
                for(int j=0;j<n;j++){
                    var p=Vector3.Lerp(a,c,(j+.5f)/n);
                    Beam(p,p+up,.18f,ChMetal,0,4);
                }
            }
            ChannelCap(b,h,0x8b9090);
        }

        void ChannelHeron(SurveyMark b){
            ChannelBase(b,6);
            float save=yaw;yaw-=27.7f*Mathf.Deg2Rad;
            // Office villages sit forward of the south-facing service spine.
            // Keep the mast inside the surveyed total height.
            const float mastX=-13,mastZ=-13;
            float roof=b.Height-28,office=roof-34,rise=(office-6)/11;
            Box(44,24,6,office,ChBlue,3,0,4.1f);
            Box(39,10.7f,6,roof-10,0x465966,4,0,-13);
            Box(12.4f,10,6,roof,0x839699,3,mastX,mastZ);
            for(int s=-1;s<=1;s+=2){
                float x=s*22.25f;
                Box(.72f,25,6,office+2,0x87a4af,3,x,4.1f);
                for(int side=-1;side<=1;side+=2)
                    Box(.88f,.95f,6,office+3,ChMetal,0,x,4.1f+side*12.3f);
                // North-facing cross braces flank the central daylight slot.
                // The east and west elevations have regular ladder frames.
                for(int k=0;k<11;k++){
                    float y=6+k*rise;
                    Beam(V(s*6.3f,y,16.87f),V(s*22.1f,y+rise,16.87f),.38f,ChMetal,0,4);
                    Beam(V(s*22.1f,y,16.87f),V(s*6.3f,y+rise,16.87f),.38f,ChMetal,0,4);
                    Box(.99f,24.7f,y,y+.52f,ChMetal,0,x,4.1f);
                    if(!far)for(int j=1;j<3;j++){
                        float h=y+j*rise/3;
                        Box(.86f,24.7f,h,h+.18f,Steel,0,x,4.1f);
                    }
                }
                for(int j=1;j<8;j++)
                    Box(.96f,.24f,6,office,ChMetal,0,x,-8.15f+j*3.07f);
                // Projecting lift tracks and vertical solar screens.
                for(int j=0;j<5;j++){
                    float u=s*(2.1f+3.75f*j);
                    Box(3.42f,1.7f,6,roof-10,0x385365,3,u,-18.6f);
                    Box(.24f,2.2f,6,roof-9,ChMetal,0,u-1.72f,-18.7f);
                    if(!far)for(int k=1;k<43;k++){
                        float y=6+k*(roof-16)/43;
                        Box(3.4f,.24f,y,y+.14f,Steel,0,u,-19.5f);
                    }
                }
                Box(.54f,1.3f,6,office+1,ChMetal,0,s*6.3f,16.2f);
                if(!far)for(int j=1;j<10;j++)
                    Box(.13f,.46f,6,office,ChMetal,0,s*(6.4f+j*1.54f),16.27f);
            }
            for(int k=0;k<10;k++){
                float y=6+k*rise,h=k==9?2*rise:rise;
                Box(12.2f,.46f,y,y+h-.42f,0x436776,3,0,16.45f);
                Box(44.9f,1.22f,y+h-.48f,y+h,ChMetal,0,0,16.39f);
                if(!far)for(int j=-2;j<=2;j++)
                    Box(.15f,.25f,y,y+h,Steel,0,j*2.07f,16.79f);
            }
            // Restaurant terraces recede towards the south-west mast.
            for(int k=0;k<3;k++){
                float w=39-9*k,d=21-4*k,x=-1.7f-4*k,z=3-4*k,y=office+10*k;
                Box(w,d,y,y+9.55f,0x557586,3,x,z);
                Box(w+.6f,d+.7f,y+9.55f,y+10,ChMetal,0,x,z);
                if(!far)for(int j=0;j<=6;j++)
                    Box(.23f,.34f,y,y+9.55f,ChMetal,0,x+w*(j/6f-.5f),z+d*.5f);
            }
            for(int s=-1;s<=1;s+=2){
                Beam(V(mastX+s*6,roof-1,mastZ),V(mastX,roof+6,mastZ),.38f,ChMetal);
                Beam(V(mastX,roof-1,mastZ+s*4),V(mastX,roof+6,mastZ),.38f,ChMetal);
            }
            Drum(8,1.19f,.51f,roof-.2f,b.Height-6,ChMetal,0,mastX,mastZ);
            Drum(6,.54f,.21f,b.Height-6,b.Height,Steel,0,mastX,mastZ);
            Drum(6,.3f,.25f,b.Height-.64f,b.Height,0x71221d,0,mastX,mastZ);
            m.ObstructionHead(World(V(mastX,b.Height-.32f,mastZ)));
            yaw=save;
        }

        void ChannelNatWest(SurveyMark b){
            ChannelBase(b,4.8f);
            float save=yaw;
            // Three folded office leaves are carried on independent haunches
            // around a concrete core. Each leaf loses two floors at either end.
            Drum(12,11,11,4.8f,b.Height-1.1f,0x787b79);
            for(int i=0;i<12;i++){
                var p=Polar(11.05f,4.8f,i*Mathf.PI/6);
                Beam(p,V(p.x,b.Height-1.1f,p.z),.24f,ChMetal,0,4);
            }
            if(!far)for(int i=0;i<8;i++){
                float y=b.Height-2-i*1.19f;
                Drum(12,11.13f,11.13f,y,y+.25f,Steel);
            }
            const float floor=3.85f;
            for(int j=0;j<3;j++){
                yaw=save+(10+j*120)*Mathf.Deg2Rad;
                float bottom=11+2*j*floor,top=bottom+(42-4*j)*floor;
                var lower=ChannelLeaf(bottom);
                var upper=ChannelLeaf(top);
                var root=ChannelLeaf(bottom-6);
                for(int i=0;i<root.Length;i++){root[i].x*=.46f;root[i].z*=.46f;}
                Loft(root,lower,0x878987,0,false);
                Loft(lower,upper,0x485969,3);
                for(int i=0;i<lower.Length;i++){
                    var a=lower[i];var c=lower[(i+1)%lower.Length];
                    var n=Vector3.Cross((c-a).normalized,Vector3.up);
                    Beam(a,upper[i],.26f,ChMetal,0,4);
                    int bays=far?2:Mathf.CeilToInt((c-a).magnitude/1.65f);
                    for(int k=1;k<bays;k++){
                        var v=Vector3.Lerp(a,c,(float)k/bays)+n*.13f;
                        Beam(v,v+Vector3.up*(top-bottom),.14f,0xa5b1b5,0,4);
                    }
                    for(int k=0;k<=42-j*4;k+=far?2:1){
                        var d=n*.085f+Vector3.up*(k*floor-.28f);
                        Quad(a+d,c+d,c+d+Vector3.up*.32f,a+d+Vector3.up*.32f,ChShadow);
                    }
                    Beam(upper[i],upper[(i+1)%upper.Length],.39f,ChMetal,0,4);
                }
                Box(9,11,top,top+2.4f,0x68757b,0,14,0);
            }
            yaw=save;
            Drum(12,11.22f,11.22f,b.Height-1.1f,b.Height,ChMetal);
        }
        static Vector3[] ChannelLeaf(float y){
            return new[]{V(5,y,7),V(13,y,14),V(22,y,10),V(22,y,-9),
                         V(14,y,-14),V(6,y,-7),V(10,y,0)};
        }

        static Vector3[] ChannelVase(float t,float h,int count){
            // Offset the shoulders and sweep the cut of the lip into the last
            // few rings so that the whole top glazing meets the sloping roof.
            float belly=Mathf.Sin(Mathf.PI*.84f*t);
            float s=.654f+.359f*belly+.076f*t;
            float lip=Mathf.Pow(t,8),shift=2.2f*belly;
            var p=new Vector3[count];
            for(int i=0;i<count;i++){
                float a=-2*Mathf.PI*i/count,x=Mathf.Cos(a),z=Mathf.Sin(a);
                p[i]=V(16.3f*s*x*(1-.15f*z)+shift,h*t-6.2f*lip*(1+x),24.9f*s*z+1.1f*t);
            }
            return p;
        }
        void ChannelBlackfriars(SurveyMark b){
            ChannelBase(b,.62f);
            float save=yaw;yaw-=16*Mathf.Deg2Rad;
            int count=far?20:40,steps=far?13:52;
            var a=ChannelVase(0,b.Height,count);
            for(int k=1;k<=steps;k++){
                float t=(float)k/steps;
                var c=ChannelVase(t,b.Height,count);
                int red=Mathf.RoundToInt(128-18*Mathf.Sin(Mathf.PI*t)+32*t*t);
                int green=Mathf.RoundToInt(128+53*t);
                int blue=Mathf.RoundToInt(119+70*t+13*Mathf.Sin(Mathf.PI*t));
                int tint=red<<16|green<<8|blue;
                for(int i=0;i<count;i++){
                    int j=(i+1)%count;
                    m.Face(World(a[i]),World(a[j]),World(c[j]),World(c[i]),tint,3,
                           3.3f*(40/count),3.9f*(52/steps),3.9f*(k-1)*(52/steps),i*3.3f*(40/count));
                    if(far)continue;
                    var d=Vector3.Cross((c[j]-c[i]).normalized,Vector3.up).normalized*.058f;
                    Quad(c[i]+d-Vector3.up*.11f,c[j]+d-Vector3.up*.11f,c[j]+d,c[i]+d,ChMetal);
                    if(i%4==0)Beam(a[i],c[i],.082f,ChMetal,0,4);
                }
                a=c;
            }
            // The high point is the west joint of the inclined rim.
            CrestBeacon(a[count/2]+Vector3.up*.13f,.43f,2);
            var center=V(2.2f*Mathf.Sin(.84f*Mathf.PI),b.Height-6.2f,1.1f);
            for(int i=0;i<count;i++){
                int j=(i+1)%count;
                m.Tri(World(center),World(a[i]),World(a[j]),0x829095);
                Beam(a[i],a[j],.17f,ChMetal,0,4);
            }
            yaw=save;
        }

        void ChannelBarbican(SurveyMark b){
            const int concrete=0xa19d91;
            const float lobby=5.1f;
            ChannelBase(b,lobby);
            float top=b.Height-6.6f,storey=(top-lobby)/39;
            for(int i=0;i<b.Plan.Length;i++){
                var a=Batch.P(b.Plan[i],lobby);var c=Batch.P(b.Plan[(i+1)%b.Plan.Length],lobby);
                float w=(c-a).magnitude;
                var n=Vector3.Cross((c-a).normalized,Vector3.up);
                var up=Vector3.up*(top-lobby);
                m.Face(World(a),World(c),World(c+up),World(a+up),w>7?0x565858:0x8f897d,
                       w>7?4:0,w,39*3.9f);
                if(w<6.5f)continue;
                int bays=w>15?5:2;
                for(int j=0;j<=bays;j++){
                    var p=Vector3.Lerp(a,c,(float)j/bays)+n*.14f;
                    Beam(p,p+up,j==0||j==bays?.42f:.19f,concrete,0,4);
                }
                for(int k=0;k<39;k++){
                    var dy=Vector3.up*(k*storey);
                    int pieces=w>15?3:1;
                    // Bush-hammered upstands rise into the wind shields at
                    // each end of the main balcony runs.
                    var start=a+n*1.16f+dy;
                    var last=start;
                    float prev=pieces==1?.53f:1.13f;
                    for(int j=1;j<=pieces;j++){
                        float t=j==pieces?1:j==1?.16f:.84f;
                        var next=Vector3.Lerp(a,c,t)+n*1.16f+dy;
                        float rise=j==pieces && pieces>1?1.13f:.53f;
                        Quad(last,next,next+Vector3.up*rise,last+Vector3.up*prev,concrete);
                        if(!far){
                            Quad(last,next,next-n*1.18f,last-n*1.18f,0x868277);
                            var edge=Vector3.up*.99f+n*.045f;
                            Quad(last+edge,next+edge,next+edge+Vector3.up*.085f,last+edge+Vector3.up*.085f,ChShadow);
                        }
                        last=next;prev=rise;
                    }
                    if(!far){
                        Quad(a+dy,start,start+Vector3.up*prev,a+dy+Vector3.up*.47f,concrete);
                        Quad(last,c+dy,c+dy+Vector3.up*.47f,last+Vector3.up*prev,concrete);
                    }
                }
            }
            ChannelCap(b,top,0x898478);
            // Recessed penthouses, lift overrun and three exposed roof decks.
            var p0=new Vector3[b.Plan.Length];var p1=new Vector3[p0.Length];
            for(int i=0;i<p0.Length;i++){
                p0[i]=Batch.P(b.Plan[i]*.75f,top);
                p1[i]=Batch.P(b.Plan[i]*.75f,b.Height-1.3f);
            }
            Loft(p0,p1,0x656868,4,false);
            for(int i=0;i<b.Cap.Length;i+=3)
                m.Tri(World(p1[b.Cap[i]]),World(p1[b.Cap[i+1]]),World(p1[b.Cap[i+2]]),concrete);
            for(int i=0;i<p0.Length;i++)
                Beam(p1[i],p1[(i+1)%p0.Length],.28f,concrete,0,4);
            Box(7.1f,6.9f,b.Height-1.3f,b.Height,concrete,0,0,0,b.Id=="OSM34038684"?.29f:-.36f);
        }

        void ChannelAxe(SurveyMark b){
            ChannelBase(b,3.7f);
            float save=yaw;yaw+=47.53f*Mathf.Deg2Rad;
            const float half=20.37f,depth=24.1f,baseY=3.7f;
            float rise=b.Height-baseY-.4f;
            int steps=far?20:42,ribs=far?12:32;
            // A single continuous elliptical shell spans between flat gables.
            for(int k=0;k<steps;k++){
                float a=k*Mathf.PI/steps,c=(k+1)*Mathf.PI/steps;
                var p=V(-half*Mathf.Cos(a),baseY+rise*Mathf.Sin(a),0);
                var q=V(-half*Mathf.Cos(c),baseY+rise*Mathf.Sin(c),0);
                var dz=Vector3.forward*depth;
                Quad(p+dz,q+dz,q-dz,p-dz,p.y>81?0x4e5c63:0x507181,p.y>81?0:3);
                for(int j=0;j<=ribs;j++){
                    float z=depth*(2f*j/ribs-1);
                    var v=p+V(-.24f*Mathf.Cos(a),.24f*Mathf.Sin(a),z);
                    var w=q+V(-.24f*Mathf.Cos(c),.24f*Mathf.Sin(c),z);
                    Beam(v,w,j==0||j==ribs?.28f:.145f,ChMetal,0,4);
                }
            }
            for(int side=-1;side<=1;side+=2){
                float z=side*depth;
                for(int i=0;i<steps/2;i++){
                    float a=i*Mathf.PI/steps,c=(i+1)*Mathf.PI/steps;
                    float x=side*half*Mathf.Cos(a),u=side*half*Mathf.Cos(c);
                    float y=baseY+rise*Mathf.Sin(a),v=baseY+rise*Mathf.Sin(c);
                    if(i==steps/2-1)m.Tri(World(V(-x,y,z)),World(V(x,y,z)),World(V(0,v,z)),ChBlue);
                    else Quad(V(-x,y,z),V(x,y,z),V(u,v,z),V(-u,v,z),ChBlue,3,y);
                }
                if(!far)for(int i=1;i<=21;i++){
                    float dy=rise*i/22,x=half*Mathf.Sqrt(1-dy*dy/(rise*rise));
                    Box(2*x,.23f,baseY+dy-.13f,baseY+dy+.04f,ChShadow,0,0,z);
                }
            }
            yaw=save;
        }

        void ChannelFirst(SurveyMark b){
            ChannelBase(b,7.5f);
            float save=yaw;
            Drum(12,14.3f,14.3f,7.5f,154,0x6e8c97,3);
            // Original Y tower. The Courbevoie wing was extended while the
            // Puteaux and Neuilly ends were cut down by seven and three storeys.
            for(int wing=0;wing<3;wing++){
                yaw=save+Mathf.Deg2Rad*(wing==0?134:wing==1?-93:11);
                float length=wing==0?40:wing==1?39:38;
                float half=wing==0?10.75f:9.85f;
                float low=wing==0?b.Height-40:155;
                int cut=wing==0?0:wing==1?7:3;
                int runs=cut+1;
                for(int i=0;i<runs;i++){
                    float end=length-i*(length-10)/runs;
                    float h0=i==0?7.5f:low-(cut-i+1)*3.8f;
                    float h1=low-(cut-i)*3.8f;
                    Box(end+3,half*2,h0,h1-.45f,wing==1?0x587b8b:0x7295a1,3,(end-3)*.5f,0);
                    Box(end+3.2f,half*2+.55f,h1-.45f,h1,ChMetal,0,(end-3)*.5f,0);
                }
                for(int side=-1;side<=1;side+=2){
                    float z=half*side;
                    for(int j=0;j<=18;j++){
                        float x=length*j/18;
                        int level=Mathf.Clamp(Mathf.FloorToInt((length-x)*runs/(length-10)),0,cut);
                        float h=low-(cut-level)*3.8f;
                        if(!far||j%3==0)Box(.19f,.56f,7.5f,h,ChMetal,0,x,z);
                    }
                    for(int j=1;j<=10;j++){
                        float y=7.5f+j*12.7f;
                        if(y<low-cut*3.8f)Box(length,.34f,y,y+.23f,0x57696e,0,length*.5f,z);
                    }
                }
                if(wing!=0)continue;
                // A raked, louvred screen continues above the occupied roof.
                var bottom=Rect(length+3,half*2,low,(length-3)*.5f);
                var top=Rect(length+3,half*2,b.Height,(length-3)*.5f);
                top[0].y-=33;top[3].y-=37;top[2].y-=7;
                Loft(bottom,top,0x516c7b,0);
                for(int i=0;i<4;i++){
                    int k=(i+1)%4;
                    Beam(top[i],top[k],.42f,ChMetal,0,4);
                    int n=far?5:16;
                    for(int j=0;j<n;j++){
                        float t=(float)j/n;
                        Beam(Vector3.Lerp(bottom[i],bottom[k],t),Vector3.Lerp(top[i],top[k],t),.19f,ChMetal,0,4);
                    }
                    if(far)continue;
                    for(int j=1;j<14;j++){
                        float t=j/14f;
                        Beam(Vector3.Lerp(bottom[i],top[i],t),Vector3.Lerp(bottom[k],top[k],t),.14f,Steel,0,4);
                    }
                }
            }
            yaw=save;
        }

        static Vector2[] ChannelPerimeter(SurveyMark b,int count){
            var p=b.Plan;float total=0;
            for(int j=0;j<p.Length;j++)total+=Vector2.Distance(p[j],p[(j+1)%p.Length]);
            var ring=new Vector2[count];
            int edge=0;float at=0,span=Vector2.Distance(p[0],p[1]);
            for(int i=0;i<count;i++){
                float d=total*i/count;
                while(d>at+span && edge<p.Length-1){
                    at+=span;edge++;span=Vector2.Distance(p[edge],p[(edge+1)%p.Length]);
                }
                ring[i]=Vector2.Lerp(p[edge],p[(edge+1)%p.Length],(d-at)/span);
            }
            return ring;
        }

        void ChannelD2(SurveyMark b){
            ChannelBase(b,5);
            const int count=28;
            var plan=ChannelPerimeter(b,count);
            var last=new Vector3[count];
            float garden=b.Height-13;
            // The steel nodes alternate every three floors. One complete
            // diamond spans six. Both meshes retain the load-bearing network.
            for(int k=0;k<=12;k++){
                float t=k/12f,y=Mathf.Lerp(5,garden,t);
                float s=.989f-.055f*t-.15f*Mathf.Pow(t,6);
                var ring=new Vector3[count];
                for(int j=0;j<count;j++)ring[j]=Batch.P(plan[j]*s,y);
                if(k>0){
                    Loft(last,ring,0x52798b,3,k==12,last[0].y);
                    for(int j=0;j<count;j++){
                        int next=(j+1)%count;
                        bool right=((k+j)&1)==0;
                        var a=last[right?j:next];var c=ring[right?next:j];
                        var n=Vector3.Cross((ring[next]-ring[j]).normalized,Vector3.up);
                        Beam(a+n*.21f,c+n*.21f,.49f,ChMetal,0,far?4:6);
                        if(!far){
                            Beam(last[j],ring[j],.12f,Steel,0,4);
                            for(int f=1;f<=3;f++){
                                var p=Vector3.Lerp(last[j],ring[j],f/3f)+n*.08f;
                                var q=Vector3.Lerp(last[next],ring[next],f/3f)+n*.08f;
                                Quad(p-Vector3.up*.17f,q-Vector3.up*.17f,q,p,0x82a0ab);
                            }
                        }
                    }
                }
                last=ring;
            }
            // A recessed roof garden is visible through the open crown.
            Drum(14,6,5.3f,garden,garden+4,0x6f8784,3);
            var peak=V(0,b.Height-.35f,0);
            for(int j=0;j<count;j++){
                int next=(j+1)%count;
                Beam(last[j],last[next],.43f,ChMetal,0,4);
                var shoulder=Batch.P(plan[j]*.52f,garden+8);
                var other=Batch.P(plan[next]*.52f,garden+8);
                Beam(shoulder,other,.28f,ChMetal,0,4);
                Beam(last[j],other,.39f,ChMetal,0,4);
                if(j%2==0)Beam(shoulder,peak,.32f,ChMetal,0,4);
                if(!far){
                    Beam(last[next],shoulder,.25f,Steel,0,4);
                    var p=last[j]*.7f;
                    Drum(6,1.12f,.85f,garden,garden+1.32f,0x627461,0,p.x,p.z);
                }
            }
            Drum(8,1.22f,1.16f,b.Height-.72f,b.Height,ChMetal);
        }

        static readonly int[] ChCloud={0x788b96,0x859cae,0x99afbf,0xb4c0c1,0xcbcec3,0xd8d6c6};
        void ChannelNuages(SurveyMark b){
            ChannelBase(b,2.9f);
            float roof=b.Height-1.6f,step=(roof-2.9f)/(b.Floors-1);
            // Keep the lobed survey ring, including every narrow concave
            // return. The cloud mosaic continues around the corners.
            for(int i=0;i<b.Plan.Length;i++){
                var a=Batch.P(b.Plan[i],0);var c=Batch.P(b.Plan[(i+1)%b.Plan.Length],0);
                float width=(c-a).magnitude;
                var u=(c-a)/width;var n=Vector3.Cross(u,Vector3.up);
                int span=far?3:1;
                for(int j=0;j<b.Floors-1;j+=span){
                    float y=2.9f+j*step,h=Mathf.Min(roof,y+step*span);
                    float field=Mathf.Sin(a.x*.25f+a.z*.16f+y*.126f)+.68f*Mathf.Cos(a.z*.37f-y*.23f)
                               +.31f*Mathf.Cos(a.x*.51f+y*.46f);
                    int index=Mathf.Clamp(Mathf.RoundToInt(2.5f+field*1.42f),0,5);
                    var lo=Vector3.up*y;var hi=Vector3.up*h;
                    Quad(a+lo,c+lo,c+hi,a+hi,ChCloud[index]);
                }
                int bays=width<1.28f?0:Mathf.Max(1,Mathf.FloorToInt(width/2.17f));
                for(int k=0;k<bays;k++)for(int j=0;j<b.Floors-1;j++){
                    int code=17*i+31*k+7*j+i*j;
                    if(code%11==1)continue;
                    var center=a+u*((k+.43f+.035f*(code%5))*width/bays)+n*.065f+
                               Vector3.up*(2.9f+(j+.52f)*step);
                    float r=Mathf.Min(.68f,.375f*width/bays);
                    int style=(code/3)%3;
                    if(far){
                        var dx=u*r;var dy=Vector3.up*(r*1.12f);
                        Quad(center-dx-dy,center+dx-dy,center+dx+dy,center-dx+dy,ChShadow);
                        continue;
                    }
                    // Round, round-cornered square and pointed drop openings.
                    var start=Vector3.zero;var last=Vector3.zero;
                    for(int v=0;v<8;v++){
                        float angle=(v+.5f)*Mathf.PI*.25f;
                        float x=Mathf.Cos(angle),y=Mathf.Sin(angle);
                        if(style==1){x=Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.66f);y=Mathf.Sign(y)*Mathf.Pow(Mathf.Abs(y),.66f);}
                        if(style==2){x*=1-.39f*y;y+=.24f*y*y;}
                        var p=center+u*(r*x)+Vector3.up*(r*1.13f*y);
                        if(v==0)start=p;
                        if(v>=2)m.Tri(World(start),World(last),World(p),code%7==0?0x587280:ChShadow);
                        last=p;
                    }
                }
                var eave=Vector3.up*roof;
                Quad(a+eave,c+eave,c+eave+Vector3.up*.37f,a+eave+Vector3.up*.37f,0xdee0d6);
            }
            ChannelCap(b,roof+.37f,0x9d9e95);
            Drum(12,4.2f,4.2f,roof+.37f,b.Height,0xb1b8b4,0,b.Service.x,b.Service.y);
        }
    }
}
