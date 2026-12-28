using System;
using UnityEngine;

namespace ReCivil {
    public static class WildlifeArt {
        public const int Doe=0, Buck=1, Impala=2, Zebra=3, Caribou=4, Pronghorn=5, Bison=6, Moose=7, Oryx=8,
            SpeciesCount=9, Shin=2*SpeciesCount, Thigh=Shin+1;
        public class PoseState {
            public int Kind;
            public float Size,Stride,Clock,Rest,Roll,Side,Alert,Brace,Attention;
            public Vector3 Feet,Forward;
        }
        public static int Segment(int kind,int i)=>i==0?kind:i==1?kind+SpeciesCount:(i&1)==0?Thigh:Shin;
        static Matrix4x4 Limb(Matrix4x4 world,Vector3 start,Vector3 end,float width){
            Vector3 axis=end-start;
            return world*Matrix4x4.TRS(start,Quaternion.FromToRotation(Vector3.up,axis),new Vector3(width,axis.magnitude,width));
        }
        public static void Articulate(PoseState a,Matrix4x4 map,Matrix4x4[] pose){
            float fall=Mathf.SmoothStep(0,1,a.Roll);
            float bounce=a.Roll>.8f?Mathf.Sin((a.Roll-.8f)*Mathf.PI*5)*.04f:0;
            bool bull=a.Kind==Bison,moose=a.Kind==Moose,oryx=a.Kind==Oryx;
            float gait=a.Brace>0?0:(1-fall)*(1-a.Rest);
            float alert=Mathf.Clamp01(a.Alert);
            float width=bull?1.55f:moose?1.12f:oryx?.84f:1;
            float stance=bull?.195f:moose?.143f:.117f;
            float lift=(bull?.748f:moose?1.02f:.865f)+
                ((oryx?.088f:.023f)*Mathf.Sin(2*a.Stride)*gait)*(oryx?.3f+.7f*alert:1);
            var anchor=a.Feet+Vector3.up*(Mathf.Lerp(lift,bull?.34f:.232f,fall)+bounce)*a.Size;
            var attitude=Quaternion.LookRotation(a.Forward,Vector3.up)*Quaternion.AngleAxis(a.Side*fall*90,Vector3.forward);
            var world=map*Matrix4x4.TRS(anchor,attitude,Vector3.one*a.Size);
            pose[0]=world;
            float feed=bull?49:moose?63:oryx?103:114;
            float bow=Mathf.Lerp((bull?-6:-13)*alert+feed*a.Rest+
                3*Mathf.Sin(a.Clock*1.8f)+(bull?6*Mathf.Sin(a.Stride)*gait:0),42,fall);
            float scan=Mathf.Lerp(10*Mathf.Sin(a.Clock*.79f),a.Attention,a.Brace>0?1:.35f*alert);
            var neck=Quaternion.Euler(bow,scan*(1-fall),0);
            pose[1]=world*Matrix4x4.TRS(new Vector3(0,.055f,.387f),neck,Vector3.one);
            int index=2;
            for(int side=-1;side<=1;side+=2){
                for(int front=-1;front<=1;front+=2){
                    float pair=oryx?Mathf.Lerp(2.13f,Mathf.PI,alert):moose?1.84f:bull?2.35f:2.13f;
                    float phase=a.Stride+(side<0?Mathf.PI:0)+(front<0?pair:0);
                    float swing=Mathf.Sin(phase)*gait;
                    var hip=new Vector3(stance*side,-.028f,front*.395f);
                    var foot=new Vector3((stance+.01f)*side,-lift+(moose?.19f:.118f)*Mathf.Max(0,Mathf.Cos(phase))*gait,
                        front*.414f-(moose?.29f:bull?.186f:.233f)*swing+.16f*front*fall);
                    var joint=(hip+foot)*.5f;
                    joint.z+=front*(.062f+.134f*Mathf.Max(0,Mathf.Cos(phase))*gait+.11f*fall);
                    pose[index++]=Limb(world,hip,joint,width);
                    pose[index++]=Limb(world,joint,foot,width);
                }
            }
        }

        // Coat markings and the head move with their own mesh. All four
        // articulated legs share one upper and one lower mesh per herd.
        public sealed class Sculpt : Form {
            const int Fur=0x95603b,Light=0xe7d2ad,DarkCoat=0x593824,Hoof=0x251d1b;
            Sculpt(Batch batch):base(batch,Vector3.zero){}
            public static Batch Build(int id){
                var batch=new Batch();
                var art=new Sculpt(batch);
                if(id<SpeciesCount)art.Body(id);
                else if(id<Shin)art.Head(id-SpeciesCount);
                else if(id==Thigh)art.Drum(6,.094f,.042f,-.09f,1.06f,Fur);
                else{
                    art.Drum(5,.042f,.024f,-.04f,.91f,DarkCoat);
                    art.Drum(5,.032f,.047f,.87f,1,Hoof);
                }
                return batch;
            }
            const int Ivory=0xeee9db, Ink=0x282422;
            // The stripe edges are shared boundaries in the coat itself.
            // Warp paired rings together at the hip and taper at the belly.
            void Coat(bool horse){
                const int sides=24;
                int n=horse?30:12;
                Vector3 Point(int i,int j){
                    float a=(j%sides)*(2*Mathf.PI/sides);
                    float x=Mathf.Sin(a),y=Mathf.Cos(a),t=(float)i/n;
                    if(horse){
                        float sweep=(.044f-.099f*t)*y+.012f*Mathf.Sin(4.3f*y+i*.47f)*x*x;
                        float tip=(i%2==0?1:-1)*.014f*Mathf.Clamp01((-y-.15f)*1.78f+.15f*Mathf.Sin(i*2.5f));
                        t+=Mathf.Sin(Mathf.PI*t)*(sweep+tip);
                    }
                    float z=(t-.5f)*1.34f;
                    float end=Mathf.Clamp01((Mathf.Abs(z)-.375f)/.295f);
                    float arc=i==0 || i==n?0:Mathf.Sqrt(1-end*end);
                    float hip=Mathf.Exp(-66*(z+.397f)*(z+.397f));
                    float shoulder=Mathf.Exp(-54*(z-.373f)*(z-.373f));
                    float w=(horse?.24f:.211f)+.024f*hip-.021f*shoulder;
                    float h=(horse?.274f:.235f)+.021f*shoulder;
                    return V(w*x*arc,h*y*arc+.063f*hip+.055f*shoulder,z);
                }
                var ring=new Vector3[sides];
                for(int i=0;i<n;i++){
                    var first=Point(i+1,0);
                    var p=first;
                    for(int j=0;j<sides;j++){
                        int k=(j+1)%sides;
                        var q=k==0?first:Point(i+1,k);
                        int band=Math.Min(j,sides-j-1);
                        int c=horse?(band<10 && i%2==0?Ink:Ivory):
                            band>=8?Ivory:band==7?Hoof:band<2?0xa38161:0xc4a586;
                        if(i==0)m.Tri(Point(0,0),p,q,c);
                        else if(i+1==n)m.Tri(ring[j],p,ring[k],c);
                        else m.Face(ring[j],p,q,ring[k],c);
                        if(j>0)ring[j]=p;
                        p=q;
                    }
                    ring[0]=first;
                }
                Beam(V(0,.113f,-.579f),V(0,-.26f,-.753f),.029f,horse?Ivory:Ink);
                Loft(Ring(7,.014f,-.589f,0,1,0,-.79f),Ring(7,.052f,-.365f,0,1,0,-.773f),Ink);
                Loft(Ring(7,.052f,-.365f,0,1,0,-.773f),Ring(7,.024f,-.239f,0,1,0,-.752f),Ink);
            }
            void ZebraNeck(){
                Vector3 Section(int i,int j){
                    float a=(j%16)*Mathf.PI/8;
                    float t=i/16f,f=-Mathf.Cos(a),x=Mathf.Sin(a);
                    return V((.182f-.083f*t)*x,
                        -.087f+.625f*t+.056f*f+.008f*x*x*Mathf.Sin(i*.8f+a),
                        .018f+.211f*t+(.191f-.098f*t)*f);
                }
                for(int i=0;i<16;i++){
                    int color=i%2==0?Ink:Ivory;
                    for(int j=0;j<16;j++)
                        m.Face(Section(i,j),Section(i+1,j),Section(i+1,j+1),Section(i,j+1),color);
                    // A bristled crest grows out of the dorsal seam.
                    var tip=Section(i,0)+V(0,.068f,-.099f-.016f*Mathf.Cos(i*2));
                    var next=Section(i+1,0)+V(0,.068f,-.099f-.016f*Mathf.Cos((i+1)*2));
                    var lip=Vector3.right*.016f;
                    for(int s=-1;s<=1;s+=2)
                        m.Face(Section(i,s+16),Section(i+1,s+16),next+lip*s,tip+lip*s,color);
                    m.Face(tip-lip,tip+lip,next+lip,next-lip,Ink);
                }
                Ball(0,.508f,.273f,.117f,.132f,Ivory,0,6,1.43f);
                Loft(Ring(10,.093f,.322f,0,1.14f,0,.54f),Ring(10,.102f,.535f,0,1.15f,0,.323f),Ivory);
                Ball(0,.333f,.535f,.096f,.084f,Ink,0,6,1.23f);
                for(int s=-1;s<=1;s+=2){
                    var root=V(.052f*s,.568f,.231f);
                    var tip=V(.153f*s,.798f,.198f);
                    var side=V(.045f*s,-.018f,0);
                    var mid=(tip+root)*.5f;
                    m.Face(root,mid+side,tip,mid-side,Ink);
                    m.Tri(root,mid+side*.64f,tip+Vector3.forward*.012f,Ivory);
                    Ball(.103f*s,.529f,.34f,.022f,.017f,Hoof,0,4);
                    Ball(.051f*s,.356f,.626f,.018f,.012f,0x100e0d,0,4,.47f);
                    Beam(V(.081f*s,.558f,.367f),V(.058f*s,.392f,.51f),.014f,Ink);
                }
            }
            void Body(int kind){
                if(kind==Bison){
                    Ball(0,0,-.13f,.323f,.32f,0x754a31,0,6,1.96f);
                    Ball(0,.054f,.285f,.363f,.407f,0x4f3324,0,6,1.23f);
                    Ball(0,.31f,.204f,.259f,.244f,0x563625,0,4,1.22f);
                    Beam(V(0,.081f,-.687f),V(0,-.33f,-.81f),.029f,DarkCoat);
                    for(int i=-3;i<=3;i++)
                        Drum(5,.027f,.067f,-.403f+Math.Abs(i)*.034f,-.21f,Hoof,0,.068f*i,.417f);
                    return;
                }
                if(kind==Moose){
                    Ball(0,-.03f,-.06f,.231f,.27f,0x674733,0,6,2.91f);
                    Ball(0,.093f,.282f,.263f,.301f,0x483428,0,6,1.31f);
                    Ball(0,0,-.464f,.197f,.239f,0x765743,0,4,1.11f);
                    return;
                }
                if(kind==Oryx || kind==Zebra){
                    Coat(kind==Zebra);
                    return;
                }
                int coat=kind==Impala?0xbc7638:kind==Caribou?0x716354:kind==Pronghorn?0xbf8754:Fur;
                Ball(0,0,0,.223f,.236f,coat,0,6,2.85f);
                Ball(0,-.111f,.045f,.175f,.145f,Light,0,4,2.75f);
                Ball(0,.01f,-.446f,.184f,.21f,coat,0,4,1.2f);
                Ball(0,.02f,-.584f,.128f,.133f,Light,0,4,.92f);
                Beam(V(0,.13f,-.583f),V(0,-.049f,-.72f),.039f,DarkCoat);
                for(int side=-1;side<=1;side+=2){
                    if(kind==Caribou){
                        if(side>0)Ball(0,.056f,.351f,.237f,.252f,0xb1a28a,0,5,1.15f);
                    }else if(kind==Pronghorn){
                        Ball(side*.095f,.014f,-.513f,.114f,.173f,0xf0e7d6,0,4,.89f);
                    }else if(kind==Impala){
                        Beam(V(.124f*side,.12f,-.561f),V(.123f*side,-.121f,-.581f),.017f,DarkCoat);
                    }else if(kind==Doe){
                        for(int i=0;i<9;i++){
                            float z=i*.084f-.335f;
                            float x=(.211f-.064f*Mathf.Abs(z))*side;
                            float y=.04f+.036f*(i%2);
                            m.Tri(V(x,y,z-.016f),V(x,y,z+.016f),V(x-side*.016f,y+.027f,z),Light);
                        }
                    }
                }
            }
            void Head(int kind){
                if(kind==Zebra){ZebraNeck();return;}
                if(kind==Bison){
                    Ball(0,.03f,.305f,.255f,.283f,0x3e2c23,0,6,1.35f);
                    Ball(0,-.098f,.569f,.164f,.143f,0x5e4330,0,4,1.17f);
                    Ball(0,-.143f,.701f,.128f,.072f,Hoof,0,4,.66f);
                    Drum(7,.024f,.113f,-.441f,-.165f,0x39251c,0,0,.482f);
                    for(int s=-1;s<=1;s+=2){
                        Ball(s*.059f,-.12f,.784f,.025f,.015f,0x160e0a,0,4,.52f);
                        Ball(s*.237f,.054f,.24f,.099f,.042f,DarkCoat,0,4,.61f);
                        var elbow=V(s*.338f,.155f,.374f);
                        Beam(V(s*.174f,.167f,.333f),elbow,.051f,Light);
                        Loft(Ring(7,.041f,.155f,0,1,elbow.x,elbow.z),
                            Ring(7,.004f,.324f,0,1,s*.359f,.393f),Light);
                        Ball(s*.181f,.057f,.528f,.03f,.024f,Hoof,0,4);
                    }
                    return;
                }
                if(kind==Moose){
                    Loft(Ring(8,.184f,-.14f),Ring(8,.138f,.38f,0,1.16f,0,.303f),DarkCoat);
                    Ball(0,.39f,.405f,.128f,.151f,0x704834,0,6,1.55f);
                    Ball(0,.294f,.628f,.119f,.139f,0x896349,0,4,1.42f);
                    Ball(0,.281f,.74f,.103f,.076f,Hoof,0,4,.54f);
                    Drum(6,.022f,.079f,-.151f,.224f,Hoof,0,0,.383f);
                    for(int s=-1;s<=1;s+=2){
                        Ball(s*.116f,.412f,.464f,.018f,.019f,Hoof,0,4);
                        Beam(V(.058f*s,.48f,.291f),V(.23f*s,.661f,.163f),.052f,DarkCoat);
                        Ball(s*.055f,.303f,.795f,.022f,.014f,0x120f0d,0,4,.6f);
                        Beam(V(s*.054f,.419f,.528f),V(s*.101f,.401f,.489f),.015f,0x996f4b);
                        var stem=V(.286f*s,.588f,.295f);
                        Beam(V(s*.06f,.49f,.389f),stem,.026f,Light);
                        Vector3 Palm(int j)=>V((.47f-.012f*j*j)*s,.75f-.012f*j*j,.29f+j*.079f);
                        for(int j=-3;j<=3;j++){
                            var edge=Palm(j);
                            if(j<3){
                                m.Tri(stem,edge,Palm(j+1),Light);
                                m.Tri(stem,Palm(j+1),edge,Light);
                            }
                            Beam(edge,edge+V(.073f*s,.12f+.025f*(j%2),j*.018f),.016f,Light);
                        }
                    }
                    return;
                }
                if(kind==Oryx){
                    Loft(Ring(8,.136f,-.088f),Ring(8,.103f,.535f,0,1.15f,0,.21f),0xbd9b72);
                    Ball(0,.533f,.272f,.113f,.131f,0xf2e6d3,0,4,1.43f);
                    Beam(V(0,.514f,.32f),V(0,.388f,.542f),.079f,Light);
                    Ball(0,.39f,.539f,.079f,.054f,Hoof,0,4);
                    for(int s=-1;s<=1;s+=2){
                        Beam(V(.095f*s,.566f,.253f),V(.044f*s,.394f,.51f),.029f,Hoof);
                        Beam(V(.04f*s,.562f,.219f),V(.215f*s,.657f,.142f),.041f,Light);
                        Ball(s*.105f,.549f,.299f,.018f,.017f,0x151615,0,4);
                        var horn=V(.066f*s,.604f,.25f);
                        var mid=V(.113f*s,.956f,.005f);
                        Beam(horn,mid,.024f,Hoof);
                        for(int j=0;j<9;j++){
                            float t=.1f+j*.084f;
                            Beam(Vector3.Lerp(horn,mid,t),Vector3.Lerp(horn,mid,t+.024f),.029f,0x52423a);
                        }
                        Loft(Ring(6,.022f,mid.y,0,1,mid.x,mid.z),
                            Ring(6,.002f,1.377f,0,1,.16f*s,-.299f),Hoof);
                    }
                    return;
                }
                int coat=kind==Impala?0xbc7638:kind==Caribou?0x716354:kind==Pronghorn?0xbf8754:Fur;
                Loft(Ring(7,.16f,-.08f,0,1.13f),Ring(7,.09f,.47f,0,1.23f,0,.235f),coat);
                Ball(0,.487f,.279f,.114f,.127f,coat,0,4,1.47f);
                Beam(V(0,.48f,.326f),V(0,.385f,.56f),.073f,coat,0,7);
                Ball(0,.394f,.556f,.071f,.045f,Hoof,0,4,.68f);
                Beam(V(0,.409f,.297f),V(0,.337f,.527f),.035f,Light);
                for(int side=-1;side<=1;side+=2){
                    Ball(.104f*side,.508f,.316f,.021f,.023f,Hoof,0,4,1.1f);
                    var ear=V(.064f*side,.555f,.204f);
                    var tip=V(.23f*side,.736f,.115f);
                    var mid=(ear+tip)*.5f;
                    var right=V(.042f*side,-.044f,0);
                    m.Face(ear,mid+right,tip,mid-right,coat);
                    m.Tri(ear,mid+.7f*right,tip+Vector3.forward*.004f,Light);
                    if(kind==Doe)continue;
                    if(kind==Pronghorn){
                        var fork=V(side*.132f,.707f,.256f);
                        Beam(ear,fork,.026f,Hoof);
                        Beam(fork,V(side*.115f,.795f,.214f),.016f,Hoof);
                        Beam(fork,V(side*.14f,.738f,.32f),.009f,Hoof);
                        continue;
                    }
                    if(kind==Caribou){
                        var crown=V(side*.29f,.89f,-.04f);
                        Beam(ear,crown,.027f,Light);
                        for(int i=0;i<5;i++)Beam(crown,V(side*(.31f+.04f*i),1.04f+.048f*i,.1f*i-.14f),.014f,Light);
                        continue;
                    }
                    var root=V(.065f*side,.56f,.26f);
                    var bend=V(.183f*side,.799f,.144f);
                    var peak=V(.244f*side,.983f,.246f);
                    int horn=kind==Impala?Hoof:0xc3a478;
                    Beam(root,bend,.022f,horn);
                    Beam(bend,peak,.014f,horn);
                    Beam(peak,V(.181f*side,1.06f,.333f),.008f,horn);
                    if(kind==Buck){
                        Beam(bend,V(.164f*side,.929f,.393f),.012f,horn);
                        Beam(peak,V(.303f*side,1.09f,.205f),.011f,horn);
                    }
                }
            }
        }
    }
}
