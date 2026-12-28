using UnityEngine;

namespace ReCivil
{
    // Local space: +z forward, +y up, x through the axles. The tyre meshes are independent
    // instances centred on their axes. The rider's moving legs and cranks belong to the animator.
    public sealed class VehicleArt:Form
    {
        const int Rubber=0x1e2022,Chrome=0xbac1c4,Window=0x344658;
        public static readonly int[] Paints={
            0xe6e7df,0xd7d7d2,0xb0b8c0,0x767d84,0x42494e,0x222831,0x15171b,0x484338,
            0x18304d,0x24548b,0x497a96,0x709fba,0x23564e,0x657c5d,0x80b4a6,0x254034,
            0x7b1823,0xb92a24,0xdf5730,0xd8922b,0xe6b34a,0x68334b,0x704d3b,0xbeae90
        };
        VehicleArt(Batch batch):base(batch,Vector3.zero){}
        public static Batch Make(int kind) {
            var mesh=new Batch();
            var model=new VehicleArt(mesh);
            switch(kind) {
                case 0:model.Car(0xdddeda,2.29f,2.25f,.92f,1.47f,-1.74f,-1.04f,.38f,1.18f);break;
                case 1:model.Car(0x385775,2.09f,2.15f,1.01f,1.65f,-1.94f,-1.63f,.44f,1.21f);break;
                case 2:model.Car(0xae3832,2.25f,2.36f,.88f,1.34f,-1.98f,-.91f,.26f,1.06f);break;
                case 3:model.Car(0x4b5155,2.41f,2.27f,.98f,1.54f,-2.19f,-1.74f,.35f,1.22f);break;
                case 4:model.Cyclist();break;
                case 5:model.Wheel(false);break;
                case 6:model.Wheel(true);break;
                case 7:model.DistantCar();break;
                case 11: // Compact hatch
                    model.Car(Pale,1.91f,2.04f,.93f,1.45f,-1.87f,-1.58f,.41f,1.19f);
                    model.Box(1.47f,.18f,1.405f,1.47f,Dark,0,0,-1.67f);break;
                case 12: // Estate with roof rails
                    model.Car(Pale,2.46f,2.23f,.96f,1.53f,-2.4f,-2.14f,.31f,1.14f);
                    for(int s=-1;s<=1;s+=2)model.Box(.062f,2.31f,1.506f,1.592f,Dark,0,s*.55f,-.9f);
                    break;
                case 13: // Light utility pickup
                    model.Car(Pale,2.51f,2.34f,1.095f,1.79f,-.48f,-.41f,.63f,1.29f);
                    model.Box(1.59f,1.94f,1.085f,1.12f,Rubber,0,0,-1.48f);
                    for(int s=-1;s<=1;s+=2)model.Box(.11f,2.02f,1.02f,1.28f,Pale,22,s*.78f,-1.47f);
                    model.Box(1.6f,.09f,1.05f,1.28f,Pale,22,0,-2.446f);
                    break;
                case 14:model.Van(false);break;
                case 15:model.Van(true);break;
                case 16: // Taxi
                    model.Car(Pale,2.17f,2.27f,.94f,1.53f,-1.78f,-1.22f,.34f,1.23f);
                    model.Box(.54f,.18f,1.53f,1.65f,0xffdb88,5,0,-.47f);
                    for(int s=-1;s<=1;s+=2)model.Box(.011f,1.83f,.71f,.816f,0x272629,0,s*.91f);
                    break;
                case 17:model.DistantCar();model.Box(1.82f,3.18f,.8f,2.27f,Pale,22,0,-.97f);break;
                default:throw new System.ArgumentOutOfRangeException(nameof(kind));
            }
            return mesh;
        }

        // A common 2.66 m chassis. The sill follows the semicircular clearances around
        // both tyres. The small bevel at the belt line and inward window rake catch highlights.
        void Car(int paint,float tail,float nose,float belt,float peak,
                 float rearFoot,float rearTop,float frontTop,float frontFoot) {
            const float flank=.901f;
            float[] zs={-tail,-1.72f,-1.70f,-1.59f,-1.33f,-1.07f,-.96f,-.94f,.94f,.96f,1.07f,1.33f,1.59f,1.70f,1.72f,nose};
            float[] ys={.25f,.215f,.414f,.597f,.704f,.597f,.414f,.215f,.215f,.414f,.597f,.704f,.597f,.414f,.215f,.24f};
            float rearDeck=belt-.025f,frontDeck=belt-.125f;
            for(int side=-1;side<=1;side+=2) {
                Vector3 prev=Vector3.zero,ridge=Vector3.zero,bevel=Vector3.zero,shoulder=Vector3.zero;
                for(int i=0;i<zs.Length;i++){
                    float z=zs[i],s=i==0 || i==zs.Length-1?.825f:flank;
                    float top=Mathf.Lerp(belt,frontDeck,Mathf.InverseLerp(1.1f,nose,z))+
                              Mathf.Lerp(0,rearDeck-belt,Mathf.InverseLerp(-1.72f,-tail,z));
                    var p=V(side*s,ys[i],z);
                    var r=V(side*(s+.005f),top-.089f,z);
                    var u=V(side*(s-.088f),top,z);
                    if(i>0){
                        var a=side<0?prev:p;var b=side<0?p:prev;
                        var c=side<0?r:ridge;var d=side<0?ridge:r;
                        Quad(a,b,c,d,paint,22);
                    }
                    // The belt is straight across each wheel cutout. A single bevel spans
                    // each arc even though the rocker underneath has six separate facets.
                    if(i<=1 || i==7 || i==8 || i>=14) {
                        if(i!=0) {
                            if(side<0)Quad(bevel,r,u,shoulder,paint,22);
                            else Quad(r,bevel,shoulder,u,paint,22);
                        }
                        bevel=r;shoulder=u;
                    }
                    prev=p;ridge=r;
                }
                for(int axle=-1;axle<=1;axle+=2) {
                    var p=V(side*.65f,.226f,axle*1.33f);
                    Quad(p-Vector3.forward*.404f,p+Vector3.forward*.404f,
                        p+V(0,.5f,.404f),p+V(0,.5f,-.404f),Rubber);
                }
                // Exterior mirror, door handles, black window surrounds and B pillar.
                Box(.211f,.144f,belt+.032f,belt+.127f,Dark,0,.936f*side,.787f);
                Quad(V(side*.85f,belt+.049f,.71f),V(side*1.024f,belt+.049f,.71f),
                    V(side*1.024f,belt+.111f,.71f),V(side*.85f,belt+.111f,.71f),Chrome);
                for(int j=0;j<2;j++){
                    float z=j==0?-.822f:.036f,y=belt-.164f;
                    var p=V(side*.911f,y,z);
                    Quad(p,p+Vector3.forward*.185f,p+V(0,.035f,.185f),p+Vector3.up*.035f,Chrome);
                }
                Vector3 back=V(.81f*side,belt,rearFoot),crown=V(.665f*side,peak-.056f,rearTop);
                Vector3 front=V(.81f*side,belt,frontFoot),screen=V(.665f*side,peak-.056f,frontTop);
                var offset=Vector3.right*(side*.005f);
                if(side<0)Quad(back,front,screen,crown,Window,24);
                else Quad(front,back,crown,screen,Window,24);
                Quad(back+offset,back+offset+Vector3.forward*.175f,crown+offset+Vector3.forward*.074f,crown+offset,paint,22);
                Quad(front+offset,front+offset-Vector3.forward*.077f,screen+offset-Vector3.forward*.058f,screen+offset,paint,22);
                Quad(V(side*.82f,belt,-.135f),V(side*.82f,belt,-.026f),
                    V(side*.675f,peak-.055f,-.116f),V(side*.675f,peak-.055f,-.22f),Rubber);
                Quad(back,front,front+V(0,.023f,0),back+V(0,.023f,0),Chrome);
                Quad(crown,screen,V(.55f*side,peak,frontTop),V(.55f*side,peak,rearTop),paint,22);
            }
            Quad(V(-.55f,peak,frontTop),V(.55f,peak,frontTop),V(.55f,peak,rearTop),V(-.55f,peak,rearTop),paint,22);
            for(int end=-1;end<=1;end+=2) {
                float edge=end>0?nose:-tail;
                float glassEnd=end>0?frontFoot:rearFoot;
                float roofEnd=end>0?frontTop:rearTop;
                float deck=end>0?frontDeck:rearDeck;
                float w=.825f*end;
                Quad(V(-.81f*end,belt,glassEnd),V(.81f*end,belt,glassEnd),
                     V(.665f*end,peak-.056f,roofEnd),V(-.665f*end,peak-.056f,roofEnd),Window,24);
                Quad(V(-.665f*end,peak-.056f,roofEnd),V(.665f*end,peak-.056f,roofEnd),
                    V(.55f*end,peak,roofEnd),V(-.55f*end,peak,roofEnd),paint,22);
                Quad(V(-.737f*end,deck,edge),V(.737f*end,deck,edge),
                    V(.818f*end,belt,glassEnd),V(-.818f*end,belt,glassEnd),paint,22);
                Quad(V(-w,.24f,edge),V(w,.24f,edge),V(w,deck-.089f,edge),V(-w,deck-.089f,edge),paint,22);
                Quad(V(-w,deck-.089f,edge),V(w,deck-.089f,edge),
                    V(.737f*end,deck,edge),V(-.737f*end,deck,edge),paint,22);
                float z=edge+end*.006f;
                Quad(V(-.65f*end,.27f,z),V(.65f*end,.27f,z),V(.54f*end,.41f,z),V(-.54f*end,.41f,z),Rubber);
                Quad(V(-.22f*end,.39f,z),V(.22f*end,.39f,z),V(.22f*end,.49f,z),V(-.22f*end,.49f,z),Pale);
                if(end>0)Quad(V(-.39f,deck-.184f,z),V(.39f,deck-.184f,z),V(.47f,deck-.072f,z),V(-.47f,deck-.072f,z),Rubber);
                Lamps(end,z,deck-.122f);
            }
            Quad(V(-.647f,.228f,-tail),V(.647f,.228f,-tail),V(.647f,.228f,nose),V(-.647f,.228f,nose),Rubber);
        }
        void Van(bool cargo){
            Car(Pale,2.51f,2.23f,1.07f,1.99f,-2.44f,-2.38f,.72f,1.55f);
            if(cargo){
                Box(1.94f,2.98f,.73f,2.37f,Pale,22,0,-1.05f);
                Box(.038f,.03f,.8f,2.33f,Rubber,0,0,-2.55f);
                Box(1.89f,.04f,.74f,.85f,Dark,0,0,-2.56f);
            }
            for(int s=-1;s<=1;s+=2){
                if(cargo) {
                    Box(.035f,.12f,.44f,1.13f,0xb71d20,5,.923f*s,-2.56f);
                    Box(.009f,2.94f,1.04f,1.24f,0x267580,0,.974f*s,-1.05f);
                }else{
                    for(int j=0;j<2;j++)Quad(V(.823f*s,1.06f,-1.98f+j),V(.823f*s,1.06f,-1.88f+j),
                        V(.674f*s,1.953f,-1.88f+j),V(.674f*s,1.953f,-1.98f+j),Rubber);
                    Box(.036f,3.51f,.86f,.91f,Dark,0,s*.896f,-.33f);
                }
            }
        }
        void Lamps(int end,float z,float y) {
            for(int side=-1;side<=1;side+=2) {
                float x=side*.635f;
                Quad(V(x-.165f*end,y-.074f,z),V(x+.165f*end,y-.074f,z),V(x+.175f*end,y+.041f,z),
                    V(x-.175f*end,y+.041f,z),end>0?0xe2f1ff:0xe1221d,5);
            }
        }
        void DistantCar() {
            Box(1.79f,4.5f,.225f,.89f,0x90999e,22);
            Loft(Rect(1.67f,2.87f,.89f,0,-.28f),Rect(1.29f,1.54f,1.47f,0,-.34f),Window,24,false);
            Quad(V(-.65f,1.47f,.43f),V(.65f,1.47f,.43f),V(.65f,1.47f,-1.11f),V(-.65f,1.47f,-1.11f),0xaab0b4,22);
            for(int end=-1;end<=1;end+=2) {
                Lamps(end,end*2.26f,.67f);
                for(int side=-1;side<=1;side+=2){
                    var p=V(side*.90f,.33f,end*1.33f);
                    for(int i=0;i<8;i++)m.Tri(p,p+Rim(0,.33f,i*Mathf.PI/4),p+Rim(0,.33f,(i+1)*Mathf.PI/4),Rubber);
                }
            }
        }
        static Vector3 Rim(float x,float r,float a)=>V(x,r*Mathf.Cos(a),r*Mathf.Sin(a));
        void Wheel(bool bike) {
            float r=bike?.34f:.33f,w=bike?.019f:.106f;
            float inner=bike?.305f:.218f;
            int count=bike?16:14;
            for(int i=0;i<count;i++) {
                float a=i*2*Mathf.PI/count,b=(i+1)*2*Mathf.PI/count;
                Quad(Rim(-w,r,a),Rim(-w,r,b),Rim(w,r,b),Rim(w,r,a),0x27282a);
                for(int s=-1;s<=1;s+=2) {
                    float x=s*w;
                    float u=s>0?a:b,v=s>0?b:a;
                    if(bike)Quad(Rim(x,r,u),Rim(x,r,v),Rim(x,inner,v),Rim(x,inner,u),Rubber);
                    else m.Tri(V(x,0,0),Rim(x,r,u),Rim(x,r,v),Rubber,23);
                }
                if(bike) {
                    Vector3 end=Rim(0,inner,a),unit=Rim(0,.003f,a+Mathf.PI*.5f);
                    Quad(-unit,end-unit,end+unit,unit,Chrome);
                }
            }
        }
        void Cyclist() {
            const int red=0xa03b22,skin=0xbc8666,jersey=0x247788;
            Vector3 bottom=V(0,.32f,.033f),steer=V(0,.82f,.446f),seat=V(0,.79f,-.10f);
            Vector3 rear=V(0,.34f,-.55f),front=V(0,.34f,.55f),saddle=V(0,.923f,-.13f);
            Vector3 stem=V(0,.975f,.51f);
            Beam(bottom,steer,.029f,red,0,5);Beam(bottom,seat,.023f,red,0,5);
            Beam(seat,steer,.022f,red,0,5);Beam(seat,saddle,.019f,Steel,0,4);
            Beam(steer,stem,.021f,Steel,0,4);Beam(stem-Vector3.right*.26f,stem+Vector3.right*.26f,.018f,Rubber,0,5);
            Box(.164f,.229f,.91f,.96f,Rubber,0,0,-.135f);
            for(int s=-1;s<=1;s+=2) {
                var off=Vector3.right*(s*.043f);
                Beam(rear+off,bottom,.016f,red,0,4);
                Beam(rear+off,seat,.014f,red,0,4);
                Beam(front+off,steer,.022f,Dark,0,4);
                var shoulder=V(.193f*s,1.418f,.18f);
                var elbow=V(.246f*s,1.17f,.284f);
                var hand=stem+Vector3.right*(s*.223f);
                Beam(shoulder,Vector3.Lerp(shoulder,elbow,.56f),.063f,jersey,0,6);
                Beam(Vector3.Lerp(shoulder,elbow,.53f),elbow,.046f,skin,0,5);
                Beam(elbow,hand,.041f,skin,0,5);
                Beam(Vector3.Lerp(hand,elbow,.185f),hand+V(0,-.036f,.032f),.049f,Rubber,0,4);
            }
            // Pelvis and tilted jersey share the same hip origin as the animated femurs.
            Loft(Ring(8,.154f,.964f,0,.78f,0,-.135f),Ring(8,.168f,1.109f,0,.79f,0,-.087f),0x232935);
            Loft(Ring(8,.163f,1.075f,0,.81f,0,-.109f),Ring(8,.187f,1.275f,0,.79f,0,.068f),jersey);
            Loft(Ring(8,.187f,1.275f,0,.79f,0,.068f),Ring(8,.23f,1.414f,0,.65f,0,.176f),jersey);
            Loft(Ring(8,.23f,1.414f,0,.65f,0,.176f),Ring(8,.09f,1.453f,0,.89f,0,.196f),jersey);
            Beam(V(0,1.39f,.176f),V(0,1.54f,.25f),.072f,skin,0,6);
            Ball(0,1.563f,.278f,.096f,.131f,skin,0,4,1.19f);
            Loft(Ring(10,.117f,1.586f,0,1.29f,0,.265f),Ring(10,.108f,1.657f,0,1.29f,0,.263f),0xe5ac36);
            Loft(Ring(10,.108f,1.657f,0,1.29f,0,.263f),Ring(10,.049f,1.716f,0,1.28f,0,.259f),0xe5ac36);
            Box(.174f,.052f,1.546f,1.583f,Rubber,0,0,.368f);
        }
    }
}
