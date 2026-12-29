using System;
using UnityEngine;

namespace ReCivil {
    public static partial class WildlifeArt {
        // Full-sized common hippo. Slots 4/5, 6/7 and 8/9 are instanced pairs.
        // A diagonal couple stays in contact while its opposite recovers.
        static void HippoPose(PoseState a,Matrix4x4 map,Matrix4x4[] pose){
            float fall=Mathf.SmoothStep(0,1,a.Roll);
            float alarm=Mathf.Clamp01(a.Alert);
            float move=(a.Brace>0?0:1-a.Rest)*(1-fall);
            float breath=Mathf.Sin(1.38f*a.Clock);
            float lift=.943f+.009f*breath+.022f*move*Mathf.Sin(2*a.Stride);
            float legHeight=Mathf.Lerp(lift,.87f,fall);
            if(fall>0){
                float roll=fall*(.5f*Mathf.PI);
                // As load moves from the outside toes onto the rib cage,
                // allow for the rounded haunch between the two contacts.
                lift=Mathf.Max(.607f+.049f*Mathf.Sin(2*roll),legHeight*Mathf.Cos(roll)+.5f*Mathf.Sin(roll));
            }
            var orientation=Quaternion.LookRotation(a.Forward,Vector3.up)*Quaternion.AngleAxis(a.Side*90*fall,Vector3.forward);
            var root=map*Matrix4x4.TRS(a.Feet+Vector3.up*(lift*a.Size),orientation,Vector3.one*a.Size);
            pose[0]=root;
            // The gape lifts the upper jaw and the eyes with it. Both jaws
            // pivot at the cheek, with only a modest drop of the mandible.
            float display=Mathf.Clamp01((Mathf.Sin(.346f*a.Clock)-.89f)*9.1f);
            float gape=Mathf.SmoothStep(0,1,display)*Mathf.Max(a.Rest,alarm)*(1-fall);
            float browse=a.Rest*(1-alarm)*(1-fall);
            float pitch=5+49*browse-10*alarm+1.6f*breath+move*2*Mathf.Sin(2*a.Stride);
            pitch=Mathf.Lerp(pitch,0,gape);
            float scan=Mathf.Lerp(5*Mathf.Sin(a.Clock*.62f),a.Attention*.53f,alarm);
            var joint=root*Matrix4x4.TRS(new Vector3(0,.054f,.807f),
                Quaternion.Euler(Mathf.Lerp(pitch,12,fall),scan*(1-fall),0),new Vector3(1.06f,1.065f,.954f));
            pose[1]=joint*Matrix4x4.Rotate(Quaternion.Euler(-64*gape,0,0));
            pose[2]=joint*Matrix4x4.Rotate(Quaternion.Euler(26*gape,0,0));
            float swish=(1-fall)*(11+18*alarm)*Mathf.Sin(a.Clock*3.4f);
            pose[3]=root*Matrix4x4.TRS(new Vector3(0,.227f,-1.435f),
                Quaternion.Euler(13+8*move,0,swish),Vector3.one);
            for(int side=0;side<2;side++){
                float sign=side*2-1;
                float twitch=Mathf.Max(0,Mathf.Sin(a.Clock*3.3f+side*1.8f));
                twitch=twitch*twitch*twitch*twitch*(1-fall);
                pose[4+side]=pose[1]*Matrix4x4.TRS(new Vector3(.257f*sign,.299f,.017f),
                    Quaternion.Euler(-18+25*twitch,sign*(30+24*twitch),-sign*(35-17*alarm+18*twitch)),Vector3.one);
                for(int limb=0;limb<2;limb++){
                    float phase=a.Stride+((side^limb)==0?0:Mathf.PI);
                    float cycle=phase/(2*Mathf.PI);
                    cycle-=Mathf.Floor(cycle);
                    const float duty=.59f;
                    float t=Mathf.Clamp01((cycle-duty)/(1-duty));
                    // Heel stays fixed in the world during stance at 1.24 m
                    // per stride. Recover through a smooth arc during swing.
                    float advance=(.5f*duty-cycle+Mathf.SmoothStep(0,1,t))*1.24f*move;
                    float hop=Mathf.Sin(t*Mathf.PI);
                    float height=(.104f+.068f*alarm)*hop*hop*move;
                    float foot=(limb==0?.51f:-.897f);
                    var leg=Matrix4x4.identity;
                    leg.m03=sign*(limb==0?.314f:.348f);
                    leg.m13=-legHeight+height;
                    leg.m23=foot+advance+(limb==0?.14f:-.18f)*fall;
                    // The shoulders remain embedded in the trunk as the soles
                    // travel. Keep the four toes level on the contact plane.
                    leg.m11=-leg.m13/.94f;
                    leg.m21=-advance/.94f;
                    pose[6+limb*2+side]=root*leg;
                }
            }
        }

        public sealed partial class Sculpt {
            const int HipBack=0x554c50,HipHide=0x6c5958,HipShade=0x564749,HipFold=0x44383b,
                HipBelly=0x946d61,HipRose=0x9d6a60,HipLip=0x443234,HipGum=0xc17a70,HipTooth=0xdfc897;

            void HippoPart(int slot){
                if(slot==0)HipBarrel();
                else if(slot==1)HipSkull();
                else if(slot==2)HipMouth(true);
                else if(slot==3)HipBrush();
                else if(slot<6)HipEar();
                else HipLeg(slot>=8);
            }

            // Densify only the major contours. Shared derivatives on the
            // original sections preserve the lip split and moving jaw seams.
            static Vector3 HipMid(Vector3 a,Vector3 b,Vector3 c,Vector3 d)=>
                (b+c)*.5625f-(a+d)*.0625f;
            static int HipMix(int a,int b)=>((a&0xfefefe)+(b&0xfefefe))/2+(a&b&0x010101);
            void HipSurface(int rows,int sides,Func<int,int,Vector3> point,Func<int,int,int> paint,
                            int cap=-1,bool round=false,bool blend=false,int tip=-1){
                int steps=round?2:1,cols=sides*steps,last=(rows-1)*steps;
                var vertices=new Vector3[(last+1)*cols];
                var normals=new Vector3[vertices.Length];
                var colours=blend?new int[vertices.Length]:null;
                for(int i=0;i<rows;i++)for(int j=0;j<sides;j++)vertices[(i*cols+j)*steps]=point(i,j);
                if(round){
                    for(int i=0;i<=last;i+=2)for(int j=0;j<cols;j+=2){
                        int start=i*cols;
                        vertices[start+j+1]=HipMid(vertices[start+(j+cols-2)%cols],vertices[start+j],
                            vertices[start+(j+2)%cols],vertices[start+(j+4)%cols]);
                    }
                    for(int i=1;i<last;i+=2)for(int j=0;j<cols;j++)
                        vertices[i*cols+j]=HipMid(vertices[Math.Max(0,i-3)*cols+j],vertices[(i-1)*cols+j],
                            vertices[(i+1)*cols+j],vertices[Math.Min(last,i+3)*cols+j]);
                }
                for(int i=0;i<=last;i++)for(int j=0;j<cols;j++){
                    var along=vertices[Math.Min(i+1,last)*cols+j]-vertices[Math.Max(0,i-1)*cols+j];
                    var across=vertices[i*cols+(j+1)%cols]-vertices[i*cols+(j+cols-1)%cols];
                    normals[i*cols+j]=(Vector3.Cross(along,across)*10000).normalized;
                    if(!blend)continue;
                    int lo=Math.Max(0,i-1)/steps,hi=Math.Min(rows-2,i/steps);
                    int a=(j+cols-1)%cols/steps,b=j/steps;
                    colours[i*cols+j]=HipMix(HipMix(paint(lo,a),paint(lo,b)),HipMix(paint(hi,a),paint(hi,b)));
                }
                void Wall(int a,int b,int c,int tint){
                    int start=m.V.Count;
                    m.Tri(vertices[a],vertices[b],vertices[c],tint);
                    m.Normals[start]=normals[a];m.Normals[start+1]=normals[b];m.Normals[start+2]=normals[c];
                    if(!blend || tint==HipLip)return;
                    m.SetTint(start,colours[a]);m.SetTint(start+1,colours[b]);m.SetTint(start+2,colours[c]);
                }
                for(int i=0;i<last;i++)for(int j=0;j<cols;j++){
                    int a=i*cols+j,b=i*cols+(j+1)%cols;
                    int c=paint(i/steps,j/steps);
                    Wall(a,a+cols,b+cols,c);Wall(a,b+cols,b,c);
                }
                for(int end=0;end<2;end++){
                    int start=end*last*cols;
                    var centre=Vector3.zero;
                    for(int j=0;j<cols;j++)centre+=vertices[start+j];
                    centre/=cols;
                    for(int j=0;j<cols;j++){
                        var a=vertices[start+j];var b=vertices[start+(j+1)%cols];
                        m.Tri(centre,end==0?a:b,end==0?b:a,end==1 && tip>=0?tip:cap>=0?cap:paint(end*(rows-2),j/steps));
                    }
                }
            }


            void HipBarrel(){
                // Outside of rump, low slung rib cage, withers, two raised
                // collars of hide at the neck and the underside of the throat.
                float[] z={-1.49f,-1.435f,-1.29f,-1.06f,-.75f,-.41f,-.02f,.281f,.448f,.546f,.60f,.68f,.724f,.798f,.94f};
                float[] w={.132f,.286f,.466f,.548f,.578f,.605f,.596f,.55f,.515f,.457f,.482f,.436f,.45f,.4f,.294f};
                float[] high={.185f,.296f,.433f,.513f,.561f,.578f,.557f,.585f,.574f,.513f,.557f,.488f,.513f,.441f,.323f};
                float[] low={-.113f,-.276f,-.385f,-.472f,-.553f,-.608f,-.614f,-.555f,-.501f,-.434f,-.456f,-.377f,-.394f,-.342f,-.248f};
                Vector3 Point(int i,int j){
                    float a=j*(Mathf.PI/8),x=Mathf.Sin(a),y=Mathf.Cos(a);
                    float h=.5f*(high[i]+low[i]+(high[i]-low[i])*y);
                    float reach=i>=8?.146f*y+.058f*x*x*y:i<=3?-.066f*y:0;
                    return V(w[i]*x*(1-.086f*y),h,z[i]+reach);
                }
                int Hide(int i,int j){
                    int band=Math.Min(j,15-j);
                    if(i==9 || i==11)return band<5?0x524348:0x78534a;
                    if(i==10 || i==12)return band<5?0x695656:0x876259;
                    if(band>=6)return HipBelly;
                    if(band==5)return 0x815f57;
                    if(band>2)return HipHide;
                    return band==2?0x625455:HipBack;
                }
                HipSurface(z.Length,16,Point,Hide,0x5a4746,true,true);
            }

            // Ellipsoidal pads use analytic normals, including at the poles.
            // Use tighter spacing on the orbital and muzzle surfaces.
            void HipPad(float x,float y,float z,float w,float h,float d,int tint,int n=6){
                var centre=V(x,y,z);
                int rings=n>=10?8:n>=8?6:n>=6?4:3;
                int count=n>=10?18:n>=8?n+6:n+2;
                var vertices=new Vector3[rings*count+2];
                var normals=new Vector3[vertices.Length];
                for(int i=0;i<rings;i++){
                    float latitude=Mathf.PI*((i+1f)/(rings+1)-.5f);
                    for(int j=0;j<count;j++){
                        float a=j*(2*Mathf.PI/count);
                        var q=V(Mathf.Sin(a)*Mathf.Cos(latitude),Mathf.Sin(latitude),Mathf.Cos(a)*Mathf.Cos(latitude));
                        vertices[i*count+j]=centre+V(w*q.x,h*q.y,d*q.z);
                        normals[i*count+j]=V(q.x/w,q.y/h,q.z/d).normalized;
                    }
                }
                int south=rings*count,north=south+1;
                vertices[south]=centre-Vector3.up*h;vertices[north]=centre+Vector3.up*h;
                normals[south]=-Vector3.up;normals[north]=Vector3.up;
                void Face(int a,int b,int c){
                    int k=m.V.Count;
                    m.Tri(vertices[a],vertices[b],vertices[c],tint);
                    m.Normals[k]=normals[a];m.Normals[k+1]=normals[b];m.Normals[k+2]=normals[c];
                }
                for(int j=0;j<count;j++){
                    int other=(j+1)%count;
                    Face(south,other,j);
                    for(int i=0;i<rings-1;i++){
                        int a=i*count+j,b=i*count+other;
                        Face(a,b,b+count);Face(a,b+count,a+count);
                    }
                    Face(north,south-count+j,south-count+other);
                }
            }

            void HipSkull(){
                HipMouth(false);
                for(int side=-1;side<=1;side+=2){
                    // A hooded eye sits above the waterline. A narrow band of
                    // warm skin separates the pigmented lid from the brow.
                    HipPad(.176f*side,.265f,.255f,.146f,.133f,.182f,0x685758,10);
                    HipPad(.274f*side,.304f,.313f,.066f,.058f,.081f,0x885e55,9);
                    HipPad(.307f*side,.31f,.332f,.037f,.033f,.049f,0x493332,8);
                    HipPad(.319f*side,.311f,.339f,.03f,.023f,.038f,0x211b19,8);
                    HipPad(.34f*side,.32f,.36f,.005f,.005f,.006f,0xe5d5c2,4);
                    HipPad(.276f*side,.337f,.315f,.047f,.018f,.066f,0x714e48,8);
                    // Raised, slightly flared nostrils with a recessed centre.
                    float[] radius={.114f,.098f,.079f,.06f,.046f,.038f,.03f};
                    float[] height={.155f,.214f,.252f,.277f,.279f,.272f,.267f};
                    Vector3 Nostril(int i,int j){
                        float a=j*Mathf.PI/8;
                        float dz=radius[i]*Mathf.Cos(a)*1.24f;
                        return V(.154f*side-radius[i]*Mathf.Sin(a),height[i]-.32f*dz,.88f+dz);
                    }
                    HipSurface(7,16,Nostril,(i,j)=>i>=4?0x2d2122:i>=2?0x93635a:HipHide,-1,false,true);
                }
            }

            void HipMouth(bool lower){
                // A flared shovel-shaped muzzle and a narrower bridge. The lip
                // curves down at the corners. The internal rows form the palate.
                float[] z={-.164f,-.049f,.136f,.281f,.445f,.599f,.763f,.905f,1.008f,1.065f,1.094f};
                float[] width={.276f,.376f,.373f,.329f,.277f,.297f,.37f,.36f,.286f,.168f,.017f};
                float[] seam={-.115f,-.094f,-.082f,-.067f,-.079f,-.084f,-.042f,-.008f,.005f,.019f,.012f};
                float[] roof={.251f,.346f,.393f,.364f,.267f,.197f,.251f,.255f,.204f,.114f,.018f};
                float[] chin={-.278f,-.351f,-.387f,-.38f,-.335f,-.296f,-.273f,-.24f,-.187f,-.096f,.007f};
                Vector3 Mouth(int i,int j){
                    int k=lower?(16-j)%16:j;
                    float w=width[i]*(lower?.978f:1);
                    float baseY=seam[i]+(lower && i<9?.003f:0);
                    float x,y;
                    if(k<=10){
                        float a=k*(Mathf.PI/10);
                        x=-Mathf.Cos(a);
                        float rise=k==1 || k==9?.104f:Mathf.Pow(Mathf.Max(0,Mathf.Sin(a)),.82f);
                        y=Mathf.Lerp(baseY,lower?chin[i]:roof[i],rise);
                        x*=1+.045f*rise;
                    }else{
                        x=(13-k)/3f;
                        // Bring the floor and roof together behind the tongue.
                        // Their overlapping folds hide the neck through a full gape.
                        float arch=i==2?.272f:i==3?.236f:i==4?.093f:i>=9?.002f:.014f;
                        y=baseY+(1-x*x)*(lower?arch:-.81f*arch);
                    }
                    if(!lower && i>=1 && i<=4 && k<=10){
                        float orbit=Mathf.Clamp01(1-Mathf.Abs(Mathf.Abs(x)-.59f)*3.3f);
                        float socket=Mathf.Clamp01(1-Mathf.Abs(Mathf.Abs(x)-.795f)*6f);
                        float crown=i==2 || i==3?1:.32f;
                        y+=crown*(.094f*orbit+.073f*socket);
                        x*=1+.084f*socket*crown;
                    }
                    return V(w*x,y,z[i]-(lower && i>6 && i<9?.011f:0));
                }
                int Colour(int i,int j){
                    int k=lower?15-j:j;
                    if(k>=10)return k==10 || k==15?HipGum:i<4?0x50282b:i==4?0x783739:0x984c4e;
                    int band=Math.Min(k,9-k);
                    if(band==0)return HipLip;
                    if(lower)return band>2?0x845f57:0x755650;
                    return i>=6?band==1?0x895f53:0x725956:band>=3?HipBack:HipHide;
                }
                HipSurface(z.Length,16,Mouth,Colour,lower?0x79584f:0x725751,true,true,HipLip);
                // Root each small cheek follicle in a sampled muzzle section.
                if(!lower)for(int side=-1;side<=1;side+=2)for(int i=6;i<=8;i++){
                    int j=side==1?9:1;
                    var a=Mouth(i,j);
                    var b=HipMid(Mouth(i,j+side),a,Mouth(i,j-side),Mouth(i,j-2*side));
                    var p=Vector3.Lerp(a,b,.37f+.18f*(i%2));
                    HipPad(p.x,p.y,p.z,.008f,.007f,.009f,0x503c39,4);
                    p=Vector3.Lerp(a,b,.88f);
                    HipPad(p.x,p.y,p.z,.005f,.005f,.007f,0x6a4943,4);
                }
                if(lower)HipPad(0,-.076f,.532f,.208f,.089f,.374f,0xaf5e5d,10);
                for(int sign=-1;sign<=1;sign+=2){
                    // Opposed canines describe short arcs. Smaller incisors
                    // are set into the gum behind the front of each lip.
                    Vector3 Tusk(int i,int j){
                        float f=i/5f,a=j*Mathf.PI/5;
                        float r=.047f-.04f*f*f;
                        float y=lower?-.078f+.219f*f:.006f-.15f*f;
                        float x=(lower?.226f:.171f)+.013f*f;
                        float depth=lower?.756f+.194f*f-.133f*f*f:.852f-.067f*f;
                        return V(sign*x+(lower?-1:1)*r*Mathf.Sin(a),y,depth+r*Mathf.Cos(a));
                    }
                    HipSurface(6,10,Tusk,(i,j)=>i==0?0xc4a474:HipTooth);
                    HipPad(.092f*sign,lower?.002f:-.009f,.94f,.035f,.049f,.058f,HipTooth,5);
                }
            }

            void HipEar(){
                // Concave, forward-facing pinna with a rolled dark edge.
                Vector3 P(int i,int j){
                    float a=j*Mathf.PI/7;
                    float r=i==0?.38f:i==1?1:i==2?.76f:.34f;
                    float y=.091f+.112f*r*Mathf.Cos(a);
                    float z=i==0?-.043f:i==1?.008f:i==2?.022f:-.013f;
                    return V(.077f*r*Mathf.Sin(a)*(.82f+1.65f*y),y,z);
                }
                HipSurface(4,14,P,(i,j)=>i==2?HipRose:i==1?HipFold:HipBack);
            }

            void HipLeg(bool rear){
                float[] h={0,.072f,.137f,.222f,.314f,.41f,.57f,.774f,.948f};
                float[] r={.117f,.131f,.124f,.107f,.121f,.149f,.192f,.224f,.173f};
                float[] d={.155f,.167f,.15f,.118f,.123f,.151f,.206f,.26f,.208f};
                Vector3 P(int i,int j){
                    float a=j*Mathf.PI/7;
                    float bend=i<=2?.058f-.021f*i:i<=5?-.048f:i==6?.012f:.062f;
                    return V(-r[i]*Mathf.Sin(a)*(rear?1.055f:1),h[i],d[i]*Mathf.Cos(a)+bend*(rear?1:.56f));
                }
                HipSurface(h.Length,14,P,(i,j)=>i==0?HipFold:i==2?HipShade:i<5?0x725854:HipHide,-1,false,true);
                for(int k=0;k<4;k++){
                    float side=k-1.5f;
                    float z=(rear?.202f:.176f)-.024f*side*side;
                    HipPad(.063f*side,.056f,z,.044f,.056f,.056f,0x47393a,5);
                }
            }

            void HipBrush(){
                Vector3 P(int i,int j){
                    float a=j*Mathf.PI/5;
                    float r=i==0?.047f:i==1?.025f:i==2?.067f:.029f;
                    return V(r*Mathf.Sin(a),-.134f*i,-.055f*i+r*Mathf.Cos(a)*.75f);
                }
                HipSurface(4,10,P,(i,j)=>i==2?HipFold:HipShade);
            }
        }
    }
}
