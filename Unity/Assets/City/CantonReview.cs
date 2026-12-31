using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        // Preserve the surveyed parcel and height, replacing the uniform
        // extrusion only where it loses the load path or the actual silhouette.
        bool BuildCantonReview(SurveyMark b){
            switch(b.Id){
                case "OSM42293714":new Connaught(m,origin,yaw,!far).Build();break;
                case "OSM27087018":new HarbourPlaza(m,origin,yaw,!far).Build();break;
                case "OSM148554945":new Exchange(m,origin,yaw,!far).Build();break;
                case "OSM295407347":QueensRoad(b);break;
                case "OSM107336263":case "OSM107336260":RudolphBays(b);break;
                case "OSM25589595":HarbourBeacon(b);break;
                case "OSM612997286":Bougainvillea(b);break;
                case "OSM64896107":SegPlaza(b);break;
                case "OSM295928085":WindPortals(b);break;
                case "OSM312888942":GranitePinnacle(b);break;
                default:return false;
            }
            return true;
        }
        const int DeltaShadow=0x384955,DeltaSilver=0xbec9cb,DeltaGlass=0x597c8e;
        static Vector3[] DeltaPlan(SurveyMark b,float y,float scale=1){
            var p=new Vector3[b.Plan.Length];
            for(int i=0;i<p.Length;i++)p[i]=Batch.P(b.Plan[i]*scale,y);
            return p;
        }
        void DeltaBase(SurveyMark b,float h){
            Loft(DeltaPlan(b,-3),DeltaPlan(b,h-.72f),DeltaShadow,4,false);
            Loft(DeltaPlan(b,h-.72f),DeltaPlan(b,h),DeltaSilver,0,false);
            var roof=DeltaPlan(b,h);
            for(int i=0;i<b.Cap.Length;i+=3)
                m.Tri(World(roof[b.Cap[i]]),World(roof[b.Cap[i+1]]),World(roof[b.Cap[i+2]]),Steel);
            if(!far)for(int i=0;i<roof.Length;i++){
                var a=roof[i];var z=roof[(i+1)%roof.Length];
                int n=Mathf.FloorToInt((z-a).magnitude/4);
                for(int j=0;j<n;j++){
                    var p=Vector3.Lerp(a,z,(j+.5f)/n);
                    Beam(V(p.x,0,p.z),p,.21f,DeltaSilver,0,4);
                }
            }
        }
        void QueensRoad(SurveyMark b){
            // Three unequal bays are suspended between paired mast rows.
            // Leave the ground-level atrium open under the central volume.
            DeltaBase(b,.61f);
            float initial=yaw;yaw-=14.7f*Mathf.Deg2Rad;
            for(int i=0;i<3;i++){
                float z=(i-1)*18,h=i==0?125:i==1?174:148;
                Box(43,17.8f,12,h,0x677a82,3,0,z);
                Box(44,18,h,h+1,DeltaSilver,0,0,z);
                for(int s=-1;s<=1;s+=2){
                    Box(6,13,1,h-3,0xc2c6c1,0,s*25,z);
                    if(!far)for(float y=15;y<h-3;y+=4.1f)
                        Box(6.4f,13.36f,y,y+.28f,0x838e90,0,s*25,z);
                    if(!far)for(int j=0;j<8;j++){
                        float x=s*(2+j*2.58f);
                        Box(.19f,18.3f,12,h,Steel,0,x,z);
                    }
                }
            }
            for(int k=0;k<4;k++){
                float z=k*18-27,h=k==0?130:k==3?153:b.Height;
                for(int s=-1;s<=1;s+=2){
                    float x=s*22.4f;
                    for(int j=-1;j<=1;j+=2)for(int t=-1;t<=1;t+=2)
                        Drum(far?5:9,.76f,.76f,.6f,h,DeltaSilver,0,x+j*1.41f,z+t*1.41f);
                    // One lantern on the outer pipe of each taller bundle.
                    if(k==1 || k==2)CrestBeacon(V(x+s*1.41f,h,z+(k==1?-1.41f:1.41f)),.86f,3);
                    if(!far)for(float y=14;y<h-1;y+=8.2f)
                        Box(4.45f,4.45f,y,y+.54f,Steel,0,x,z);
                }
                for(int j=0;j<5;j++){
                    float y=37+j*32.5f;
                    if(y+9>=h)break;
                    Beam(V(-22,y,z),V(22,y,z),.71f,DeltaSilver,0,6);
                    for(int s=-1;s<=1;s+=2){
                        Beam(V(0,y,z),V(22*s,y+8,z),.76f,DeltaSilver,0,6);
                        if(far)continue;
                        for(int t=1;t<=3;t++){
                            float x=5.5f*t*s;
                            Beam(V(x,y-22,z),V(x,y+2*t,z),.22f,DeltaSilver,0,4);
                        }
                    }
                }
            }
            for(int t=-1;t<=1;t+=2){
                Beam(V(4*t,.8f,15),V(4*t,12,-3),1.39f,DeltaSilver,0,4);
                if(!far)for(int i=0;i<10;i++)Box(3.2f,1.7f,1+i,1.44f+i,DeltaShadow,0,t*4,15-i*1.71f);
            }
            yaw=initial;
        }
        void RudolphBays(SurveyMark b){
            // The projecting bays rotate in staggered groups up the blue core.
            DeltaBase(b,14);
            float h=b.Height;
            Loft(DeltaPlan(b,14,.82f),DeltaPlan(b,h-4,.82f),0x325667,3);
            Loft(DeltaPlan(b,h-5,.85f),DeltaPlan(b,h,.76f),0x4c7783,3);
            var rim=DeltaPlan(b,0);
            int shift=b.Id=="OSM107336263"?0:1;
            for(int i=0;i<8;i++){
                var a=rim[i];var d=rim[(i+1)%8]-a;
                for(int j=0;j<3;j++){
                    float step=(h-39)/3;
                    float low=17+j*step+((i+shift)%4)*2.82f;
                    float high=low+step*.81f;
                    var p=a+d*.024f;var q=a+d*.976f;
                    Vector3[] Bay(float y,float f){
                        var up=Vector3.up*y;
                        return new[]{p*f+up,q*f+up,q*.79f+up,p*.79f+up};
                    }
                    var bottom=Bay(low,.82f);var face=Bay(low+4,.996f);
                    Loft(bottom,face,DeltaShadow,0,false);
                    Loft(face,Bay(high,.996f),i%2==0?0x417c90:0x346b80,3);
                    if(far)continue;
                    for(int t=1;t<5;t++){
                        var x=Vector3.Lerp(p,q,t*.2f);
                        Beam(x+Vector3.up*(low+4),x+Vector3.up*high,.103f,Steel,0,4);
                    }
                    for(float y=low+5;y<high;y+=3.5f)
                        Beam(p+Vector3.up*y,q+Vector3.up*y,.12f,0x205065,0,4);
                }
            }
        }
        void HarbourBeacon(SurveyMark b){
            DeltaBase(b,14);
            float[] levels={14,113,119,225,231,325,331,384,394};
            float[] scale={.998f,.998f,.966f,.966f,.921f,.921f,.855f,.823f,.75f};
            for(int j=1;j<levels.Length;j++){
                var p=DeltaPlan(b,levels[j-1],scale[j-1]);var q=DeltaPlan(b,levels[j],scale[j]);
                Loft(p,q,j%2==0?0x718794:0x7999ac,3,j==levels.Length-1);
                for(int i=0;i<p.Length;i++){
                    int t=(i+1)%p.Length;
                    if(i%6==0 || !far)Beam(p[i],q[i],i%6==0?.53f:.26f,DeltaSilver,0,4);
                    if(far)continue;
                    int n=(int)((p[i]-p[t]).magnitude/2);
                    for(int k=1;k<n;k++)
                        Beam(Vector3.Lerp(p[i],p[t],(float)k/n),Vector3.Lerp(q[i],q[t],(float)k/n),.132f,DeltaSilver,0,4);
                }
            }
            Drum(16,17,14,394,401,DeltaShadow);
            var rim=DeltaPlan(b,383,.822f);
            for(int i=0;i<rim.Length;i++){
                float h=i%6==0?b.Height:i%3==0?408:410;
                var p=rim[i];var q=rim[(i+1)%rim.Length];
                float next=(i+1)%6==0?b.Height:(i+1)%3==0?408:410;
                Vector3 Tip(Vector3 u,float y)=>V(u.x*.92f,y,u.z*.92f);
                var a=Tip(p,h);var c=Tip(q,next);
                Quad(p,q,c,a,0x95b1bb,3);Quad(q,p,a,c,DeltaShadow);
                Beam(p,a,.31f,White,0,4);
                if(!far)for(int k=1;k<4;k++){
                    Beam(Vector3.Lerp(p,q,k*.25f),Vector3.Lerp(a,c,k*.25f),.18f,DeltaSilver,0,4);
                }
            }
        }
        void SegPlaza(SurveyMark b){
            // The wide survey ring is the electronics-market podium. The tower
            // above uses the published 43.2 m square with clipped corners.
            DeltaBase(b,41);
            int brass=0xc2a06c;
            Vector3[] RingAt(float y,float half){
                float t=half*.59f;
                return new[]{V(-t,y,half),V(t,y,half),V(half,y,t),V(half,y,-t),
                    V(t,y,-half),V(-t,y,-half),V(-half,y,-t),V(-half,y,t)};
            }
            var p=RingAt(41,21.6f);var q=RingAt(281,21.6f);
            Loft(p,q,0x516677,3);
            Loft(q,RingAt(287,18),Steel,3);
            Drum(16,12,12,287,290,DeltaShadow);
            Drum(far?16:36,14,14,290,b.Height,Steel);
            for(int i=0;i<8;i++){
                Beam(p[i],q[i],.49f,DeltaSilver,0,5);
                if(far)continue;
                for(int k=1;k<6;k++)Beam(Vector3.Lerp(p[i],p[(i+1)%8],k/6f),
                    Vector3.Lerp(q[i],q[(i+1)%8],k/6f),.13f,Steel,0,4);
            }
            for(int i=1;i<62;i++){
                if(far && i%15!=0)continue;
                float y=41+240*i/62f;
                Loft(RingAt(y,21.8f),RingAt(y+(i%15==0?1.39f:.32f),21.8f),brass,0,false);
            }
            Box(5,3.1f,41,276,DeltaShadow,3,0,-22.1f);
            if(!far)for(int j=-1;j<=1;j++)Box(.33f,.31f,41,276,DeltaSilver,0,j*2.15f,-23.7f);
        }
        void Bougainvillea(SurveyMark b){
            // Four curved, overlapping screens sweep above the occupied dome.
            DeltaBase(b,11);
            float[] y={11,80,160,235,304,332};
            float[] f={.97f,.99f,.975f,.93f,.884f,.835f};
            for(int j=1;j<y.Length;j++){
                var a=DeltaPlan(b,y[j-1],f[j-1]);var d=DeltaPlan(b,y[j],f[j]);
                Loft(a,d,0x688896,3,j==y.Length-1);
                for(int i=0;i<a.Length;i++){
                    int k=(i+1)%a.Length;
                    if(!far || i%4==0)Beam(a[i],d[i],.28f,DeltaSilver,0,5);
                    if(far)continue;
                    int n=(int)((a[k]-a[i]).magnitude/1.67f);
                    for(int t=1;t<n;t++)
                        Beam(Vector3.Lerp(a[i],a[k],(float)t/n),Vector3.Lerp(d[i],d[k],(float)t/n),.114f,Steel,0,4);
                }
            }
            Drum(20,17,17,332,346,DeltaShadow,3);
            Ball(0,346,0,16.5f,17,0xabc6ca,3,far?8:14);
            float start=yaw;
            int cols=far?8:20;
            for(int i=0;i<4;i++){
                yaw=start+i*Mathf.PI*.5f;
                Vector3 Petal(int k,float v){
                    float u=(float)k/cols;
                    float a=Mathf.Lerp(2.44f,.52f,u)+v*.18f;
                    float r=(21.1f+3.7f*Mathf.Pow(Mathf.Cos(a*2),4))*(1-.16f*v);
                    float h=b.Height-31*u*u-(i%2)*4;
                    return Polar(r,Mathf.Lerp(328,h,v),a);
                }
                for(int j=0;j<cols;j++){
                    if(j==0){
                        var tip=Petal(0,1);
                        Drum(far?6:12,.31f,.21f,tip.y-.08f,tip.y+.37f,DeltaSilver,0,tip.x,tip.z);
                        CrestBeacon(tip+Vector3.up*.37f,.48f,2);
                    }
                    var p=Petal(j,0);var q=Petal(j+1,0);
                    var t=Petal(j,1);var u=Petal(j+1,1);
                    Quad(p,q,u,t,0x829eac,3);Quad(q,p,t,u,DeltaShadow);
                    Beam(t,u,.31f,White,0,4);
                    if(!far)Beam(p,t,j==0?.48f:.16f,DeltaSilver,0,4);
                }
            }
            yaw=start;
        }
        void WindPortals(SurveyMark b){
            // The two mechanical belts each contain two through-openings. The
            // glazing bows back into the portal mouths from above and below.
            DeltaBase(b,8);
            float[] y={8,67,93,107,131,171,198,212,237,291,b.Height};
            float[] bend={0,1.9f,-3.6f,-3.6f,1.1f,2.5f,-3.6f,-3.6f,1.4f,.4f,-3};
            float[] stops={-33,-21,-10,0,10,21,33};
            Vector3 P(float x,int k,int side){
                float u=x/33;
                float z=side*(22.3f-7*u*u+bend[k]*(1-.55f*u*u))-.177f*x;
                return V(x,y[k],z);
            }
            for(int k=0;k<y.Length-1;k++){
                bool belt=k==2 || k==6;
                for(int j=0;j<6;j++){
                    float x=stops[j],u=stops[j+1];
                    if(belt && (j==1 || j==4)){
                        Quad(P(x,k,1),P(x,k,-1),P(x,k+1,-1),P(x,k+1,1),DeltaShadow);
                        Quad(P(u,k,-1),P(u,k,1),P(u,k+1,1),P(u,k+1,-1),DeltaShadow);
                        Quad(P(x,k,-1),P(x,k,1),P(u,k,1),P(u,k,-1),Steel);
                        Quad(P(x,k+1,1),P(x,k+1,-1),P(u,k+1,-1),P(u,k+1,1),DeltaShadow);
                        if(!far){
                            float centre=(x+u)*.5f;
                            Drum(8,.42f,.42f,y[k],y[k+1],Steel,0,centre,0);
                            for(int i=0;i<3;i++){
                                float a=i*Mathf.PI*2/3;
                                var axis=V(centre,0,0);
                                Beam(axis+Polar(3.6f,y[k],a),axis+Polar(3.6f,y[k+1],a+.65f),.52f,DeltaSilver,0,5);
                                for(int t=0;t<2;t++)Beam(V(centre,y[k]+2+t*10,0),
                                    axis+Polar(3.6f,y[k]+2+t*10,a+.65f*t),.15f,Steel);
                            }
                        }
                        continue;
                    }
                    for(int s=-1;s<=1;s+=2){
                        float l=s>0?x:u,r=s>0?u:x;
                        Quad(P(l,k,s),P(r,k,s),P(r,k+1,s),P(l,k+1,s),belt?DeltaShadow:0x386178,3);
                        if(!far)for(int t=0;t<6;t++){
                            var a=Vector3.Lerp(P(l,k,s),P(r,k,s),t/6f);
                            var c=Vector3.Lerp(P(l,k+1,s),P(r,k+1,s),t/6f);
                            Beam(a,c,t==0?.22f:.116f,DeltaSilver,0,4);
                        }
                    }
                    if(k+2==y.Length)
                        Quad(P(x,k+1,-1),P(x,k+1,1),P(u,k+1,1),P(u,k+1,-1),Steel);
                }
                for(int s=-1;s<=1;s+=2){
                    float x=s*33;
                    var a=P(x,k,s);var c=P(x,k,-s);
                    var d=P(x,k+1,-s);var e=P(x,k+1,s);
                    Quad(a,c,d,e,0x748993,3);
                    Beam(a,e,.48f,DeltaSilver,0,5);
                    Beam(c,d,.48f,DeltaSilver,0,5);
                    if(!far)for(int j=1;j<8;j++)
                        Beam(Vector3.Lerp(a,c,j*.125f),Vector3.Lerp(e,d,j*.125f),.26f,Steel);
                }
            }
        }
        void GranitePinnacle(SurveyMark b){
            const int granite=0xc5b295;
            DeltaBase(b,10);
            float[] h={10,145,212,252,281,304,320,331,342,348};
            float[] size={.953f,.922f,.885f,.836f,.73f,.61f,.46f,.31f,.2f,.09f};
            for(int j=0;j<h.Length-1;j++){
                var a=DeltaPlan(b,h[j],size[j]);var q=DeltaPlan(b,h[j+1]-2,size[j]);
                var r=DeltaPlan(b,h[j+1],size[j+1]);
                Loft(a,q,0x616968,3,false);Loft(q,r,granite,0,j==h.Length-2);
                for(int i=0;i<8;i++){
                    int k=(i+1)%8;
                    Beam(a[i],q[i],j<6?.83f:.42f,granite,0,5);
                    Beam(q[i],r[i],.49f,granite,0,4);
                    if(far)continue;
                    for(int t=1;t<=5;t++){
                        float f=t/6f;
                        Beam(Vector3.Lerp(a[i],a[k],f),Vector3.Lerp(q[i],q[k],f),
                            t==3?.54f:.19f,granite,0,4);
                    }
                    if(j>=3 && j<7){
                        var peak=DeltaPlan(b,h[j+2]-4,size[j+1])[i];
                        Beam(q[i],peak,.46f,Pale,0,5);
                    }
                }
            }
            Drum(10,1.76f,.62f,348,352,granite);
            Drum(8,.59f,.2f,352,b.Height,Gold);
        }
    }
}
