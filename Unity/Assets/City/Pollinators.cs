using System;
using UnityEngine;

namespace ReCivil {
    // Shared local-space parts. A single matrix describes each wing pose, with
    // all insects using the same instanced foliage material as their host plant.
    public sealed class Pollinators : Form {
        public const int Bloom=38,Bee=39,BeeWing=40,Butterfly=41,ButterflyWing=42;
        public Pollinators(Batch batch):base(batch,Vector3.zero){}
        public static Vector3 Nectar(int branch){
            float a=branch*2.3999632f;
            return Polar(.21f+.049f*(branch%4),.54f+.053f*((branch*3)%5),a);
        }
        public static Vector3 Destination(int id,int branch){
            if(id==Bloom)return Nectar(branch);
            if(id==22 || id==23){
                int i=branch%7;
                return Polar(.22f+i*.11f,.39f+.055f*(i%4),2.4f*i);
            }
            return Polar(.24f,.51f,branch*2.4f);
        }
        public void Model(int id){
            if(id==Bloom){
                for(int i=0;i<9;i++){
                    var tip=Nectar(i);
                    var radial=V(tip.x,0,tip.z).normalized;
                    var side=Vector3.Cross(radial,Vector3.up);
                    var joint=tip*.47f-radial*.084f;
                    Beam(Vector3.zero,joint,.014f,0x72513b,12,4);
                    Beam(joint,tip,.0075f,0x567333,12,4);
                    for(int j=0;j<6;j++){
                        var p=Vector3.Lerp(joint,tip,j*.148f);
                        var u=(radial+side*(j%2==0?1.4f:-1.4f)).normalized;
                        var v=Vector3.Cross(u,Vector3.up);
                        var mid=p+u*.097f+Vector3.up*.047f;
                        var apex=p+u*.202f+Vector3.up*(.081f-j*.013f);
                        Quad(p,mid+v*.057f,apex,mid-v*.057f,(j&1)==0?0x426837:0x577b40,12);
                    }
                    for(int j=0;j<6;j++){
                        var a=j*1.04719755f;
                        var wing=Polar(.017f,0,a+Mathf.PI*.5f);
                        var mid=tip+Polar(.025f,.011f,a);
                        Quad(tip,mid+wing,tip+Polar(.051f,.016f,a),mid-wing,i%2==0?0xe2c8cc:0xf7efdc,12);
                    }
                    Drum(5,.013f,.010f,tip.y,tip.y+.017f,0xeab344,12,tip.x,tip.z);
                }
                return;
            }
            // Dimensions in metres. Long axes point along local Z.
            const int black=0x312a22,amber=0xe3aa31;
            if(id==Bee){
                for(int i=0;i<5;i++){
                    float z=-.0105f+.0026f*i;
                    Beam(V(0,0,z),V(0,0,z+.00264f),.00345f-.00024f*Math.Abs(2-i),
                        i%2==0?black:amber,0,7);
                }
                Beam(V(0,0,.001f),V(0,0,.0069f),.00382f,0xb88329,0,8);
                Beam(V(0,0,.0068f),V(0,0,.0108f),.00288f,black,0,7);
                for(int s=-1;s<=1;s+=2){
                    Beam(V(s*.001f,.001f,.009f),V(s*.003f,.0035f,.013f),.00029f,black,0,3);
                    for(int k=0;k<3;k++)Beam(V(s*.001f,-.0006f,.004f-k*.0028f),
                        V(s*.0045f,-.0048f,.005f-k*.0045f),.00042f,black,0,3);
                }
            }else if(id==Butterfly){
                Beam(V(0,0,-.013f),V(0,0,.012f),.0021f,black,0,7);
                for(int s=-1;s<=1;s+=2)
                    Beam(V(0,0,.01f),V(.006f*s,.007f,.021f),.00028f,black,0,3);
            }else if(id==BeeWing){
                Quad(Vector3.zero,V(.011f,0,-.006f),V(.016f,.0006f,-.0018f),V(.009f,0,.0027f),0xb4c7cc);
                Quad(Vector3.zero,V(.005f,0,-.0076f),V(.009f,0,-.005f),V(.006f,0,-.001f),0x8eabb3);
            }else if(id==ButterflyWing){
                var tips=new[]{V(.006f,0,-.021f),V(.021f,0,-.019f),V(.027f,0,-.009f),
                               V(.022f,0,.001f),V(.035f,0,.012f),V(.037f,0,.029f),V(.024f,0,.024f),V(.006f,0,.01f)};
                for(int i=1;i<tips.Length;i++){
                    var a=tips[i-1];var b=tips[i];
                    m.Tri(Vector3.zero,a,b,black);
                    m.Tri(V(.002f,.00019f,0),a*.83f+V(0,.00019f,0),b*.79f+V(0,.00019f,0),i<4?0xc67b32:0xe09239);
                }
            }else throw new ArgumentOutOfRangeException("id");
        }
        public static void Check(){
            for(int i=Bloom;i<=ButterflyWing;i++){
                var b=new Batch();new Pollinators(b).Model(i);
                if(b.Triangles<2 || b.Triangles>(i==Bloom?600:224))throw new Exception("Pollinator mesh "+i+" "+b.Triangles);
                foreach(var v in b.V)if(!(v.sqrMagnitude<(i==Bloom?2:.004f)))throw new Exception("Pollinator extent");
            }
        }
    }
}
