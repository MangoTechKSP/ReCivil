using System;
using UnityEngine;

namespace ReCivil {
    public static partial class WildlifeArt {
        // Adult metres, feet at the mid-point between the two pairs of legs.
        // The ipsilateral hind foot lands before the forefoot. Stance occupies
        // more than half the cycle so there is no aerial phase at speed.
        static void ElephantPose(PoseState a,Matrix4x4 map,Matrix4x4[] pose){
            float fall=Mathf.SmoothStep(0,1,a.Roll),still=1-fall;
            float move=a.Brace>0?0:(1-a.Rest)*still;
            float alert=Mathf.Clamp01(a.Alert)*still;
            float lift=.024f*move*Mathf.Cos(2*a.Stride);
            var orientation=Quaternion.LookRotation(a.Forward,Vector3.up)*
                Quaternion.AngleAxis(a.Side*fall*90,Vector3.forward);
            // Pivot on the loaded sole before the flank takes the weight.
            float angle=fall*Mathf.PI*.5f;
            float support=(1.95f+lift)*Mathf.Cos(angle)+(.68f+.18f*fall)*Mathf.Sin(angle);
            var centre=a.Feet+Vector3.up*(support*a.Size);
            var body=pose[0]=map*Matrix4x4.TRS(centre,orientation,Vector3.one*a.Size);
            float scan=Mathf.Lerp(4*Mathf.Sin(.56f*a.Clock),a.Attention*.56f,alert)*still;
            float nod=still*(1.3f*Mathf.Sin(a.Clock*1.38f)+1.1f*move*Mathf.Sin(a.Stride)+2*a.Rest-7*alert);
            var head=pose[1]=body*Matrix4x4.TRS(new Vector3(0,.33f,1.08f),
                Quaternion.Euler(nod,scan,0),Vector3.one);
            for(int k=0;k<2;k++){
                int side=2*k-1;
                float fan=45-32*alert+12*Mathf.Sin(a.Clock*1.83f+k*.58f)+4*move*Mathf.Cos(a.Stride);
                pose[2+k]=head*Matrix4x4.TRS(new Vector3(.416f*side,.37f,.435f),
                    Quaternion.Euler(0,side*Mathf.Lerp(fan,86,fall),-side*4*alert),Vector3.one);
            }
            for(int k=0;k<4;k++){
                bool fore=k<2;
                int side=k%2*2-1;
                float span=fore?1.95f:1.86f;
                float phase=a.Stride/(2*Mathf.PI)-(side>0?.5f:0)-(fore?.20f+.05f*alert:0);
                phase-=Mathf.Floor(phase);
                float stance=(fore?.68f:.63f)-.087f*alert;
                float swing=Mathf.Clamp01((phase-stance)/(1-stance));
                float reach=phase<stance?.5f*stance-phase:stance*(Mathf.SmoothStep(0,1,swing)-.5f);
                float rise=(fore?.185f:.151f)*Mathf.Sin(Mathf.PI*swing)*move;
                // Keep the sole horizontal through load transfer. The shear
                // displaces the foot while retaining the buried shoulder joint.
                var leg=Matrix4x4.identity;
                leg.m03=side*(fore?.446f:.462f);
                leg.m13=span-1.95f;
                leg.m23=fore?.976f:-1.04f;
                leg.m11=1+(lift-rise)/span;
                leg.m21=-(2.1f*reach*move+(fore?.28f:-.22f)*fall)/span;
                leg.m01=-side*.18f*fall/span;
                pose[4+k]=body*leg;
            }
            float sway=move*8*Mathf.Sin(a.Stride-.48f)+3*Mathf.Sin(a.Clock*.83f);
            float raise=alert*24+fall*19;
            var baseJoint=pose[8]=head*Matrix4x4.TRS(new Vector3(0,-.022f,1.004f),
                Quaternion.Euler(-raise-2*a.Rest,0,sway*still),Vector3.one);
            pose[9]=baseJoint*Matrix4x4.TRS(new Vector3(0,-1.036f,.158f),
                Quaternion.Euler(-raise*1.55f-11*Mathf.Sin(.77f*a.Clock)-9*move*Mathf.Sin(a.Stride+.4f),
                    0,still*(4*Mathf.Sin(a.Clock)+sway*.65f)),Vector3.one);
        }

        public sealed partial class Sculpt {
            const int Hide=0x857d73,Shade=0x716a65,Dusty=0x938776,Crease=0x615b57;
            void ElephantPart(int slot){
                if(slot==0)ElephantBody();
                else if(slot==1)ElephantHead();
                else if(slot<4)ElephantEar(slot==2?-1:1);
                else if(slot<8)ElephantLeg(slot<6);
                else ElephantTrunk(slot==8);
                ElephantNormals();
            }
            // This runs once per shared part, never during articulation. The
            // flat-batched renderer stores a separate normal for every corner.
            void ElephantNormals(){
                var sum=new System.Collections.Generic.Dictionary<Vector3,Vector3>();
                for(int i=0;i<m.V.Count;i++){
                    var v=m.V[i];
                    sum.TryGetValue(v,out var total);
                    sum[v]=total+m.Normals[i];
                }
                for(int i=0;i<m.V.Count;i++){
                    var normal=m.Normals[i];
                    var average=sum[m.V[i]].normalized;
                    if(Vector3.Dot(normal,average)>.66f)
                        m.Normals[i]=(normal*.12f+average*.88f).normalized;
                }
            }

            // Section values are station, centre height, half breadth and
            // half depth. The low point of the back lies behind the shoulders.
            void ElephantSections(Vector4[] rows,int sides){
                Vector3 Point(Vector4 row,int j){
                    float a=(j%sides)*(Mathf.PI*2/sides);
                    float c=Mathf.Cos(a);
                    return V(Mathf.Sin(a)*row.z*(1-.074f*c),row.y+c*row.w,row.x);
                }
                int last=rows.Length-1;
                for(int j=0;j<sides;j++){
                    int band=Math.Min(j,sides-1-j);
                    for(int i=0;i<last;i++){
                        int colour=band==0?0x8d8378:band>=sides*3/8?0x7a736b:Hide;
                        m.Face(Point(rows[i],j),Point(rows[i+1],j),Point(rows[i+1],j+1),Point(rows[i],j+1),colour);
                    }
                    m.Tri(V(0,rows[0].y,rows[0].x),Point(rows[0],j),Point(rows[0],j+1),Hide);
                    m.Tri(V(0,rows[last].y,rows[last].x),Point(rows[last],j+1),Point(rows[last],j),Hide);
                }
            }
            // Parallel sections perpendicular to a curved spine. All these
            // curves run predominantly in the sagittal plane.
            void ElephantCurve(Vector3[] p,float[] radii,int sides,int colour,int accent=0){
                var ring=new Vector3[sides];var next=new Vector3[sides];
                for(int i=0;i<p.Length;i++){
                    var axis=(p[Math.Min(i+1,p.Length-1)]-p[Math.Max(0,i-1)]).normalized;
                    var u=Vector3.Cross(Vector3.right,axis).normalized;
                    var v=Vector3.Cross(axis,u);
                    for(int j=0;j<sides;j++){
                        float a=j*(2*Mathf.PI/sides);
                        next[j]=p[i]+(u*Mathf.Cos(a)+v*Mathf.Sin(a))*radii[i];
                    }
                    int tint=accent!=0 && radii[i]>radii[Math.Max(i-1,0)]?accent:colour;
                    for(int j=0;j<sides;j++){
                        int k=(j+1)%sides;
                        if(i==0)m.Tri(p[i],next[k],next[j],colour);
                        else m.Face(ring[j],ring[k],next[k],next[j],tint);
                        if(i+1==p.Length)m.Tri(p[i],next[j],next[k],colour);
                    }
                    var old=ring;ring=next;next=old;
                }
            }
            void ElephantBody(){
                ElephantSections(new[]{
                    new Vector4(-1.929f,.093f,.108f,.155f),
                    new Vector4(-1.815f,.097f,.417f,.497f),
                    new Vector4(-1.55f,.109f,.658f,.777f),
                    new Vector4(-1.23f,.113f,.751f,.896f),
                    new Vector4(-.82f,.045f,.801f,.899f),
                    new Vector4(-.29f,-.048f,.841f,.907f),
                    new Vector4(.22f,-.039f,.839f,.923f),
                    new Vector4(.428f,-.002f,.822f,.921f),
                    new Vector4(.513f,.017f,.793f,.919f),
                    new Vector4(.561f,.025f,.801f,.922f),
                    new Vector4(.69f,.053f,.782f,.927f),
                    new Vector4(.77f,.068f,.754f,.934f),
                    new Vector4(.817f,.077f,.763f,.946f),
                    new Vector4(1.01f,.115f,.737f,.957f),
                    new Vector4(1.265f,.152f,.655f,.793f),
                    new Vector4(1.52f,.178f,.438f,.467f)
                },20);
                ElephantCurve(new[]{V(0,.45f,-1.72f),V(.035f,.133f,-1.947f),V(.109f,-.45f,-2.011f),
                    V(.176f,-.93f,-1.97f),V(.251f,-1.296f,-1.913f)},
                    new[]{.123f,.074f,.044f,.027f,.017f},7,Shade);
                ElephantCurve(new[]{V(.232f,-1.21f,-1.924f),V(.256f,-1.376f,-1.923f),V(.292f,-1.55f,-1.903f)},
                    new[]{.022f,.057f,.009f},7,0x38332f);
            }
            void ElephantHead(){
                ElephantSections(new[]{
                    new Vector4(-.23f,.028f,.39f,.523f),
                    new Vector4(.09f,.005f,.596f,.649f),
                    new Vector4(.353f,.017f,.64f,.71f),
                    new Vector4(.63f,.023f,.557f,.633f),
                    new Vector4(.785f,.011f,.474f,.553f),
                    new Vector4(.927f,-.038f,.34f,.394f),
                    new Vector4(1.06f,-.083f,.203f,.237f)
                },20);
                Ball(0,-.43f,.642f,.342f,.258f,Shade,0,6,1.18f);
                for(int side=-1;side<=1;side+=2){
                    Ball(.338f*side,-.315f,.768f,.176f,.181f,Hide,0,6,1.39f);
                    var eye=V(.49f*side,.051f,.775f);
                    Ball(eye.x,eye.y,eye.z,.061f,.054f,Crease,0,4,1.14f);
                    Ball(.53f*side,.056f,.797f,.027f,.031f,0x261e16,0,4,1.28f);
                    Ball(.549f*side,.065f,.811f,.007f,.007f,0xe7d9c4,0,4);
                    ElephantCurve(new[]{V(.54f*side,.117f,.643f),V(.524f*side,.132f,.722f),
                        V(.47f*side,.112f,.793f),V(.412f*side,.075f,.856f)},
                        new[]{.013f,.031f,.027f,.009f},7,0x796f64);
                    ElephantCurve(new[]{V(side*.325f,-.31f,.756f),V(side*.353f,-.382f,.88f),V(side*.37f,-.425f,.953f)},
                        new[]{.163f,.144f,.119f},10,0x908274);
                    float tip=side==1?2.133f:2.215f;
                    ElephantCurve(new[]{V(side*.336f,-.338f,.784f),V(side*.381f,-.463f,1.018f),
                        V(side*.445f,-.57f,1.308f),V(side*.498f,-.612f,1.596f),
                        V(side*.512f,-.568f,1.863f),V(side*.508f,-.512f,tip-.193f),V(side*.5f,-.454f,tip-.119f),
                        V(side*.464f,-.313f,tip)},
                        new[]{.121f,.103f,.086f,.067f,.048f,.039f,.029f,.004f},10,0xdacead);
                }
            }
            void ElephantEar(int side){
                // Horizontal courses carry the folds all the way to the rim.
                // Keep front and back separate where the margin rolls over.
                // Each row gives elevation, inner edge, outer edge and sweep.
                var rows=new[]{
                    new Vector4(-1.263f,.386f,.465f,.059f),
                    new Vector4(-1.226f,.319f,.55f,.041f),
                    new Vector4(-1.121f,.279f,.68f,.002f),
                    new Vector4(-.966f,.246f,.813f,-.021f),
                    new Vector4(-.82f,.142f,.92f,-.046f),
                    new Vector4(-.655f,.074f,1.094f,-.11f),
                    new Vector4(-.453f,.006f,1.216f,-.159f),
                    new Vector4(-.328f,-.024f,1.22f,-.198f),
                    new Vector4(-.205f,-.047f,1.274f,-.209f),
                    new Vector4(-.044f,-.062f,1.311f,-.221f),
                    new Vector4(.123f,.041f,1.265f,-.19f),
                    new Vector4(.252f,.137f,1.151f,-.168f),
                    new Vector4(.335f,.29f,1.002f,-.152f),
                    new Vector4(.383f,.493f,.865f,-.127f),
                    new Vector4(.395f,.65f,.753f,-.121f)
                };
                const int n=8;
                int top=rows.Length-1;
                Vector3 Pinna(int i,int j,bool back){
                    var r=rows[i];
                    float t=(float)j/n;
                    float x=Mathf.Lerp(r.y,r.z,t);
                    float width=r.z-r.y;
                    float edge=Mathf.Sin(Mathf.PI*t);
                    float ripple=.034f*Mathf.Sin(12*x-3*r.x)+.017f*Mathf.Sin(19*x+4.6f*r.x);
                    float root=Mathf.Lerp(r.w,.08f-.161f*r.x,Mathf.Clamp01(width/.59f));
                    float z=Mathf.Lerp(root,r.w,t)+width*edge*(ripple-.088f);
                    float y=r.x+.012f*Mathf.Sin(x*9+side)*edge*width;
                    if(back)z-=.037f+.042f*edge*width;
                    return V(x*side,y,z);
                }
                for(int i=0;i<top;i++)for(int j=0;j<n;j++){
                    int a=side>0?j:j+1,b=side>0?j+1:j;
                    var q=Pinna(i,a,false);var r=Pinna(i,b,false);
                    var s=Pinna(i+1,b,false);var t=Pinna(i+1,a,false);
                    var u=Pinna(i,a,true);var v=Pinna(i,b,true);
                    var w=Pinna(i+1,b,true);var x=Pinna(i+1,a,true);
                    int shade=i>=12?0x908479:j==n-1?0x7a7069:j==0?Shade:0x83776e;
                    m.Face(q,r,s,t,shade);
                    m.Face(v,u,x,w,Shade);
                    if(i==0)m.Face(r,q,u,v,Crease);
                    if(i==top-1)m.Face(t,s,w,x,Dusty);
                    if(a==0 || a==n)m.Face(q,t,x,u,Shade);
                    if(b==0 || b==n)m.Face(s,r,v,w,Shade);
                }
            }

            void ElephantLeg(bool fore){
                float length=fore?1.95f:1.86f;
                float sign=fore?-1:1;
                float[] h={0,.063f,.156f,.27f,.408f,.444f,.703f,.848f,.91f,1.008f,1.243f,1.58f,length,length+.16f};
                float[] w={.218f,.237f,.228f,.206f,.183f,.19f,.187f,.211f,.204f,.215f,.237f,.304f,.321f,.256f};
                float[] z={0,0,.008f,.027f,.055f,.051f,.006f,-.032f,-.027f,-.019f,.047f,.073f,.021f,0};
                Vector3[] lower=null;
                for(int i=0;i<h.Length;i++){
                    float r=w[i]*(fore?1:i>=10?1.13f:.935f);
                    var upper=Ring(12,r,h[i]-length,0,i<3?1.17f:i>=10?1.31f:1.05f,0,z[i]*sign);
                    if(i>0)Loft(lower,upper,i==1?Crease:i==5 || i==8?Shade:Hide,0,i+1==h.Length);
                    else for(int j=0;j<12;j++)m.Tri(V(0,-length,0),upper[(j+1)%12],upper[j],Shade);
                    lower=upper;
                }
                // Four broad front nails, three on each slightly smaller rear foot.
                int count=fore?4:3;
                for(int i=0;i<count;i++){
                    float a=(i-(count-1)*.5f)*.56f;
                    float r=fore?.226f:.211f;
                    Ball(r*Mathf.Sin(a),.065f-length,1.17f*r*Mathf.Cos(a),.052f,.052f,0xb1a28d,0,4,.71f);
                }
            }
            void ElephantTrunk(bool upper){
                if(upper){
                    ElephantCurve(new[]{V(0,.262f,-.117f),V(0,.063f,-.026f),V(0,-.112f,.024f),
                        V(0,-.173f,.036f),V(0,-.314f,.067f),V(0,-.36f,.073f),V(0,-.49f,.092f),
                        V(0,-.546f,.1f),V(0,-.71f,.121f),V(0,-.747f,.126f),V(0,-.905f,.144f),V(0,-1.061f,.161f)},
                        new[]{.219f,.251f,.225f,.235f,.197f,.208f,.18f,.191f,.157f,.168f,.14f,.124f},14,Hide,0x79726a);
                }else{
                    ElephantCurve(new[]{V(0,.11f,-.012f),V(0,-.058f,.007f),V(0,-.098f,.012f),
                        V(0,-.264f,.026f),V(0,-.299f,.029f),V(0,-.489f,.029f),V(0,-.53f,.03f),
                        V(0,-.714f,.013f),V(0,-.835f,-.046f),V(0,-.895f,-.151f),V(0,-.894f,-.248f)},
                        new[]{.119f,.114f,.122f,.101f,.109f,.09f,.096f,.08f,.079f,.071f,.064f},12,Hide,0x79726a);
                    for(int side=-1;side<=1;side+=2)
                        ElephantCurve(new[]{V(0,-.893f+.038f*side,-.219f),V(0,-.886f+.046f*side,-.291f),V(0,-.844f+.045f*side,-.343f)},
                            new[]{.035f,.029f,.013f},6,Shade);
                }
            }
        }
    }
}
