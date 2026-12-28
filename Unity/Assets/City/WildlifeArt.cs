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
                if(kind==Oryx){
                    Ball(0,0,0,.245f,.244f,0xbfa183,0,6,2.89f);
                    Ball(0,-.114f,0,.199f,.152f,0xefe4d1,0,4,2.77f);
                    for(int s=-1;s<=1;s+=2)
                        Beam(V(s*.201f,-.081f,-.416f),V(s*.201f,-.081f,.416f),.048f,Hoof);
                    Beam(V(0,.052f,-.626f),V(0,-.48f,-.802f),.036f,Hoof);
                    return;
                }
                int coat=kind==Impala?0xbc7638:kind==Zebra?0xe3ddca:kind==Caribou?0x716354:kind==Pronghorn?0xbf8754:Fur;
                Ball(0,0,0,.223f,.236f,coat,0,6,2.85f);
                Ball(0,-.111f,.045f,.175f,.145f,Light,0,4,2.75f);
                Ball(0,.01f,-.446f,.184f,.21f,coat,0,4,1.2f);
                Ball(0,.02f,-.584f,.128f,.133f,Light,0,4,.92f);
                Beam(V(0,.13f,-.583f),V(0,-.049f,-.72f),.039f,DarkCoat);
                for(int side=-1;side<=1;side+=2){
                    if(kind==Zebra){
                        // A broken series of transverse black bands around the flank.
                        for(int i=-4;i<=4;i++){
                            float z=i*.105f,span=Mathf.Sqrt(1-z*z/.4f);
                            for(int k=-3;k<4;k++){
                                float a=k*.39f,b=a+.39f;
                                Vector3 u=V(side*.23f*span*Mathf.Cos(a),.244f*span*Mathf.Sin(a),z+.027f*Mathf.Sin(a+i));
                                Vector3 v=V(side*.23f*span*Mathf.Cos(b),.244f*span*Mathf.Sin(b),z+.027f*Mathf.Sin(b+i));
                                Beam(u,v,.024f,Hoof);
                            }
                        }
                    }else if(kind==Caribou){
                        Ball(0,.056f,.351f,.237f,.252f,0xb1a28a,0,5,1.15f);
                    }else if(kind==Pronghorn){
                        Ball(side*.095f,.014f,-.513f,.114f,.173f,0xf0e7d6,0,4,.89f);
                    }else if(kind==Impala){
                        Beam(V(.124f,.12f,-.561f),V(.123f,-.121f,-.581f),.017f,DarkCoat);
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
                if(kind==Bison){
                    Ball(0,.03f,.305f,.255f,.283f,0x3e2c23,0,6,1.35f);
                    Ball(0,-.098f,.569f,.164f,.143f,0x5e4330,0,4,1.17f);
                    Ball(0,-.143f,.701f,.128f,.072f,Hoof,0,4,.66f);
                    Drum(7,.024f,.113f,-.441f,-.165f,0x39251c,0,0,.482f);
                    for(int s=-1;s<=1;s+=2){
                        var elbow=V(s*.338f,.155f,.374f);
                        Beam(V(s*.174f,.167f,.333f),elbow,.051f,Light);
                        Beam(elbow,V(s*.368f,.316f,.37f),.029f,Light);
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
                        var horn=V(.066f*s,.604f,.25f);
                        var mid=V(.113f*s,.956f,.005f);
                        Beam(horn,mid,.024f,Hoof);
                        Beam(mid,V(.16f*s,1.377f,-.299f),.012f,Hoof);
                    }
                    return;
                }
                int coat=kind==Impala?0xbc7638:kind==Zebra?0xe3ddca:kind==Caribou?0x716354:kind==Pronghorn?0xbf8754:Fur;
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
                    if(kind==Zebra){
                        if(side>0)for(int j=0;j<8;j++)Beam(V(0,.055f*j,-.11f+.036f*j),V(0,.055f*j+.08f,-.19f+.036f*j),.034f,Hoof);
                        continue;
                    }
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
