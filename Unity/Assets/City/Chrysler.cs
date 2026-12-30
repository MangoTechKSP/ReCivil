using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        const int ChBrick=0xe3dfd2,ChBand=0x434750,ChChrome=0xc8c6bd;
        const float ChQuarter=Mathf.PI*.5f;

        void ChryslerTower(){
            Box(58,60,-4,6,0x464849,3);
            Box(58,60,6,58,ChBrick,2);
            Box(52,54,58,75,ChBrick,2);
            Box(48,50,75,86,ChBrick,2);
            Box(44,44,86,96,ChBrick,2);
            Box(40,40,96,107,ChBrick,2);
            Box(40,40,107,110.2f,0xa5a39a,15);
            Box(40.5f,40.5f,110.2f,110.6f,ChChrome,16);
            Box(34,34,110.6f,212,ChBrick,2);
            Box(34.5f,34.5f,212,212.8f,0x948273);
            Box(28,28,212.8f,225.5f,ChBrick,2);
            for(int side=0;side<4;side++){
                float angle=side*ChQuarter;
                ChryslerStreet(angle);
                ChryslerBird(angle+Mathf.PI*.25f);
                ChryslerFan(angle);
            }
            Drum(8,1.66f,.92f,281.9f,292,ChChrome,16);
            Drum(8,.92f,.21f,292,318.65f,ChChrome,16);
            Drum(8,.24f,.12f,318.65f,319,0x71221d,0);
            m.ObstructionHead(World(V(0,318.825f,0)));
        }
        void ChPanel(float angle,float x,float z,float y,float w,float h,int tint,int style=0){
            var a=Rotate(V(x-.5f*w,y,z),angle);
            var b=Rotate(V(x+.5f*w,y,z),angle);
            Quad(a,b,b+V(0,h,0),a+V(0,h,0),tint,style);
        }
        void ChryslerStreet(float a){
            // Three paired window bays run vertically between pale piers.
            for(int j=-1;j<=1;j++){
                var p=Rotate(V(j*5.5f,0,17),a);
                Box(5.15f,1.2f,110.6f,212.35f,ChBrick,15,p.x,p.z,a);
                var b=p+Rotate(V(-1.78f,110.8f,.67f),a);
                var c=b+Rotate(V(3.56f,0,0),a);
                var up=V(0,100.8f,0);
                m.Face(World(b),World(c),World(c+up),World(b+up),0x797875,4,3.3f,29*3.9f,0,(j+2)*3.3f);
            }
            if(!far){
                for(int j=0;j<29;j++)
                    for(int k=-1;k<=1;k+=2)
                        ChPanel(a,k*12.62f,17.09f,111.3f+3.48f*j,8.64f,.58f,ChBand);
                for(int j=0;j<3;j++)ChPanel(a,0,22.1f,87+3.4f*j,44,.57f,ChBand);
                for(int j=-5;j<=5;j++){
                    var p=Rotate(V(j*3.8f,93.7f,22.18f),a);
                    var u=Rotate(V(1.9f,1.35f,0),a);
                    var v=Rotate(V(-1.9f,1.35f,0),a);
                    Quad(p+v,p,p+V(0,.72f,0),p+v+V(0,.72f,0),ChBand);
                    Quad(p,p+u,p+u+V(0,.72f,0),p+V(0,.72f,0),ChBand);
                }
            }
            for(int j=-3;j<=3;j++){
                var p=Rotate(V(j*5.3f,108.45f,20.07f),a);
                Vector3 outwards=Rotate(V(0,0,1),a);
                int n=far?6:14;
                for(int k=0;k<n;k++){
                    float t=2*Mathf.PI*k/n,s=2*Mathf.PI*(k+1)/n;
                    var u=Rotate(V(Mathf.Cos(t),Mathf.Sin(t),0),a);
                    var v=Rotate(V(Mathf.Cos(s),Mathf.Sin(s),0),a);
                    ChTri(p,p+u*1.12f,p+v*1.12f,ChBand);
                    if(!far){
                        Quad(p+u*.55f+outwards*.05f,p+u*.92f+outwards*.05f,
                             p+v*.92f+outwards*.05f,p+v*.55f+outwards*.05f,ChBrick);
                        ChTri(p+outwards*.28f,p+u*.41f+outwards*.06f,p+v*.41f+outwards*.06f,ChChrome,18);
                    }
                }
                if(j<3)ChPanel(a,j*5.3f+2.65f,20.1f,108.86f,3.55f,.42f,0x656667);
            }
        }
        void ChryslerBird(float a){
            // Mercury's winged helmet on the 31st-floor radiator cap.
            Vector3 p=Polar(28,0,a);
            Drum(8,.69f,1.62f,106,110.4f,ChChrome,18,p.x,p.z);
            Drum(8,1.92f,1.63f,110.4f,111.1f,ChChrome,18,p.x,p.z);
            Ball(p.x,111.92f,p.z,1.14f,.96f,ChChrome,18,far?4:8);
            for(int k=0;k<3;k++){
                Vector3 c=Polar(26.74f-k*.38f,0,a);
                Box(3.4f+k*.77f,.66f,111.28f+k*.52f,111.79f+k*.52f,ChChrome,18,c.x,c.z,a);
            }
            // Projecting steel head with rolled collar, recessed eye and hook.
            Vector3 root=Polar(23.5f,212.8f,a);
            Vector3 outwards=Polar(1,0,a),across=Polar(1,0,a+ChQuarter);
            Beam(root-outwards*1.8f,root+outwards*2.65f,1.07f,ChChrome,18,8);
            for(int i=0;i<(far?1:3);i++){
                var c=root+outwards*(i*.42f);
                Beam(c,c+outwards*.39f,1.63f-.13f*i,ChChrome,18,8);
            }
            var beak=root+outwards*3.18f;
            Ball(beak.x,beak.y,beak.z,.86f,.79f,0xd9d7cc,18,far?4:8);
            Loft(Rect(1.17f,1,213,beak.x,beak.z,a),
                Rect(.32f,.41f,211.54f,beak.x+.6f*outwards.x,beak.z+.6f*outwards.z,a),ChChrome,18);
            if(far)return;
            for(int k=-1;k<=1;k+=2){
                var eye=root+outwards*2.13f+across*(k*1.02f);
                var brow=eye+V(0,.49f,0);
                Beam(brow-outwards*.92f,brow+outwards*.71f,.22f,ChChrome,18,6);
                Ball(eye.x,eye.y,eye.z,.27f,.19f,0x393839,0,6);
            }
        }
        void ChTri(Vector3 a,Vector3 b,Vector3 c,int tint,int style=0){
            m.Tri(World(a),World(b),World(c),tint,style);
        }

        // Connect two arch profiles even where the number of windows has
        // changed. Shared edge coordinates keep every steel sill watertight.
        void ChReturn(Vector3[] lower,Vector3[] upper){
            int i=0,j=0,n=lower.Length-1,k=upper.Length-1;
            while(i<n||j<k){
                if(j==k||(i<n&&(i+1)*k<=(j+1)*n)){
                    ChTri(lower[i],lower[i+1],upper[j],0xdad5c9,16);
                    i++;
                } else {
                    ChTri(lower[i],upper[j+1],upper[j],0xb6b7b5,16);
                    j++;
                }
            }
        }
        static Vector3[] ChCurve(float a,float r,float baseY,float rise,int halfBays){
            var points=new Vector3[2*halfBays+1];
            for(int i=-halfBays;i<=halfBays;i++){
                float t=i/(float)halfBays;
                float u=Mathf.Sin(1.22f*t)/Mathf.Sin(1.22f);
                points[i+halfBays]=Rotate(V(r*u,baseY+rise*Mathf.Sqrt(Mathf.Max(0,1-u*u)),r),a);
            }
            return points;
        }
        void ChryslerFan(float a){
            float[] depth={14,12.6f,11.1f,9.4f,7.5f,5.6f,3.6f,1.15f};
            float[] levels={225.5f,233,240.6f,248.1f,255.9f,264.6f,273,281.4f};
            int[] openings={7,7,5,5,3,2,1};
            var sill=ChCurve(a,depth[0],levels[0],8.4f,openings[0]);
            for(int k=0;k<sill.Length-1;k++){
                var p=sill[k];var q=sill[k+1];
                var b=V(p.x,225.5f,p.z);
                var c=V(q.x,225.5f,q.z);
                if(k==0)ChTri(b,c,q,ChBrick);
                else if(k==sill.Length-2)ChTri(b,c,p,ChBrick);
                else Quad(b,c,q,p,ChBrick,2);
            }
            for(int j=0;j<7;j++){
                int count=openings[j];
                float rise=depth[j+1]*.6f;
                var top=ChCurve(a,depth[j],levels[j+1],rise,count);
                for(int k=0;k<count;k++){
                    int i=k*2;
                    var l=sill[i];var m0=sill[i+1];var r=sill[i+2];
                    var tl=top[i];var tm=top[i+1];var tr=top[i+2];
                    // Split the spandrel into radial metal panels, around a
                    // dark pointed opening with a pair of V-shaped lamps.
                    var p=l+(m0-l)*.24f;var q=r+(m0-r)*.24f;
                    var apex=tm+(m0-tm)*.12f;
                    ChTri(l,p,tl,0xacacaa,16);
                    ChTri(p,apex,tl,0xd3d0c7,18);
                    ChTri(tl,apex,tm,ChChrome,16);
                    ChTri(apex,tr,tm,0xe2ddd1,16);
                    ChTri(apex,q,tr,0xa7a6a5,18);
                    ChTri(q,r,tr,0xd0cec6,16);
                    var innerP=p+(m0-p)*.145f;
                    var innerQ=q+(m0-q)*.145f;
                    var innerTip=apex+(m0-apex)*.14f;
                    Quad(p,innerP,innerTip,apex,0xffecd0,5);
                    Quad(innerQ,q,apex,innerTip,0xffecd0,5);
                    ChTri(innerP,m0,innerTip,0x293438,16);
                    ChTri(m0,innerQ,innerTip,0x303b40,16);
                    if(!far){
                        Vector3 front=Rotate(V(0,0,.06f),a);
                        Beam(m0+front,innerTip+front,.052f,ChChrome,16,4);
                        var u=innerP+(innerTip-innerP)*.42f;
                        var v=innerQ+(innerTip-innerQ)*.42f;
                        Beam(u+front,v+front,.049f,ChChrome,16,4);
                    }
                }
                int next=j==6?1:openings[j+1];
                sill=ChCurve(a,depth[j+1],levels[j+1]+.38f,rise,next);
                ChReturn(top,sill);
            }
            for(int i=0;i<sill.Length-1;i++)
                ChTri(sill[i],sill[i+1],V(0,282.52f,0),ChChrome,16);
        }
    }
}
