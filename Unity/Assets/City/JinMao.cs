using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Landmark {
        const int JmSilver=0xc1c7c8, JmLight=0xf9eacd;
        // One quadrant from the NW to NE corner. Projecting piers stay on
        // the same grid through the offices. Only the four corner returns
        // retreat at first; the central folds emerge between the returns.
        Vector3[] JinSection(float y,float r,float nose,float bay,float flare,int folds) {
            var edge=new List<Vector3>();
            float shoulder=bay+Mathf.Min(1.15f,(r-bay)*.4f);
            float rim=r+flare;
            float depth=nose+flare*.42f;
            float valley=r-.62f;
            edge.Add(V(-rim,y,rim));
            edge.Add(V(-shoulder,y,rim));
            edge.Add(V(-bay,y,valley));
            edge.Add(V(-bay,y,depth));
            float inner=bay*.77f;
            if(far)edge.Add(V(0,y,depth-.39f));
            else {
                for(int n=0;n<=folds*2;n++) {
                    float x=inner*(n/(float)folds-1);
                    float d=(n%2==0?.12f:.93f)+.3f*(1-Mathf.Abs(x)/inner);
                    edge.Add(V(x,y,depth-d));
                }
            }
            edge.Add(V(bay,y,depth));
            edge.Add(V(bay,y,valley));
            edge.Add(V(shoulder,y,rim));
            var ring=new Vector3[edge.Count*4];
            for(int k=0;k<4;k++)for(int j=0;j<edge.Count;j++)ring[k*edge.Count+j]=Rotate(edge[j],-k*Mathf.PI/2);
            return ring;
        }
        void JinMao() {
            // Heights are fitted to the elevation, not a geometric series.
            // End of the straight shaft, hotel, observation gallery, then the
            // four short setbacks under the steel lantern have different profiles.
            float[] y={-3,67,119,164,203,235,262,286,305,320,332,341,348.4f,355,361.5f,368,379};
            float[] half={27,27,27,26.93f,26.7f,26.1f,25.3f,24.4f,23.6f,22.8f,22,21.1f,18.5f,15.3f,12.1f,8};
            float[] nose={31,31,31,31,31,30.9f,30.6f,30.3f,30,29.6f,29.1f,28.6f,23,18,13.2f,9.15f};
            for(int n=0;n<half.Length;n++){
                float r=half[n],d=nose[n],h=y[n+1],low=y[n];
                float bay=n<12?9:n==12?7:n==13?5.4f:n==14?3.85f:2.25f;
                int teeth=n<8?3:n<13?6:n<14?5:n<15?3:2;
                float lip=n<5?.53f:n<12?.76f:.92f;
                float taper=n==15?1.4f:0;
                var foot=JinSection(low,r,d,bay,n<12?-.24f:0,teeth);
                var brow=JinSection(h-.32f,r-taper,d-taper,bay,lip,teeth);
                var roof=JinSection(h,r-taper,d-taper,bay,lip,teeth);
                int count=foot.Length/4;
                for(int j=0;j<foot.Length;j++){
                    int k=(j+1)%foot.Length;
                    int slot=j%count;
                    bool pier=slot==3 || slot==count-4;
                    bool reveal=slot==1 || slot==count-2;
                    int colour=pier?JmSilver:reveal?0x495866:n>=12?0x748794:0x526679;
                    int kind=pier?30:28;
                    float width=(foot[j]-foot[k]).magnitude;
                    m.Face(World(foot[j]),World(foot[k]),World(brow[k]),World(brow[j]),colour,kind,width,h-low-.32f,low);
                }
                PdSkin(brow,roof,0xebe8dd,16);
                if(n>=10 && !far){
                    // Stainless coping, walking surface, maintenance rail and
                    // steel balustrades at the upper galleries.
                    Vector3 centre=V(0,h,0);
                    for(int j=0;j<roof.Length;j++) {
                        var a=roof[j];var b=roof[(j+1)%roof.Length];
                        m.Tri(World(centre),World(a),World(b),0x808284,6);
                    }
                    if(n<15)JinTerrace(roof,count,n,h);
                }else PdRoof(roof,0x8d999d);
                if(far)continue;
                for(int k=0;k<4;k++){
                    int i=k*count;
                    // Finned stanchions; leave the steel fascia visible in shadow.
                    foreach(int index in new[]{0,1,3,count-3,count-1}) {
                        int a=i+index;bool main=index==3 || index==count-3;
                        Beam(foot[a],brow[a],main?.25f:.19f,main?JmLight:JmSilver,main?30:16,main?4:3);
                    }
                    for(int sign=-1;sign<=1;sign+=2) {
                        float x=sign*(bay+(r-bay)*.56f);
                        float turn=-k*Mathf.PI/2;
                        var p=Rotate(V(x,low,r+.09f),turn);
                        var q=Rotate(V(x*(r-taper)/r,h,r+lip-taper+.1f),turn);
                        Beam(p,q,.18f,0xc9c9c2,n<12?30:5,4);
                        if(n>=11 && n<=14){
                            Beam(q,q+Vector3.up*1.35f,.074f,JmSilver,0,3);
                            if(sign==1)Beam(roof[i],roof[i+1],.115f,JmLight,5,3);
                        }
                    }
                    if(n>=10){
                        for(int f=4;f<count-3;f+=2)Beam(foot[i+f],brow[i+f],.09f,JmSilver,16,3);
                    }
                }
            }
            JinLantern();
            if(far)return;
            // Four glazed porte-cocheres; western one is shallower.
            for(int s=0;s<4;s++){
                float a=s*Mathf.PI/2;
                float end=s==2?42.6f:46.8f;
                var c=Polar((end+30)/2,0,a);
                Box(end-30,18,8.35f,9.95f,0x777f83,16,c.x,c.z,a);
                Box(end-29,18.8f,9.96f,10.26f,JmSilver,16,c.x,c.z,a);
                for(int side=-1;side<=1;side+=2){
                    for(int i=0;i<3;i++){
                        var p=Rotate(V(end-1-i*4.8f,-.4f,side*8.35f),a);
                        Beam(p,p+Vector3.up*9,.32f,JmSilver,16,6);
                    }
                }
                var u=Rotate(V(31.55f,0,-8),a);
                var v=Rotate(V(31.55f,0,8),a);
                Quad(v,u,u+Vector3.up*8.4f,v+Vector3.up*8.4f,0x446177,9);
            }
        }

        void JinTerrace(Vector3[] ring,int count,int level,float h) {
            for(int side=0;side<4;side++){
                int j=side*count;
                var a=ring[j];
                var up=Vector3.up;
                var corner=a*.967f+up*(1.04f+a.y*.033f);
                foreach(int end in new[]{j+1,(j-1+ring.Length)%ring.Length}){
                    var p=ring[end]*.967f+up*(1.04f+a.y*.033f);
                    Beam(corner,p,.095f,JmSilver,16,3);
                    Beam(corner-up*.52f,p-up*.52f,.064f,Steel,0,3);
                    for(int z=0;z<=3;z++){
                        var b=Vector3.Lerp(corner,p,z/3f);
                        Beam(b-up*1.05f,b,.074f,Steel,0,3);
                    }
                }
                if(level!=11)continue;
                // Exposed roof walk, davits, suspended cleaning rail and
                // counterweight housings along the observation gallery.
                float turn=-side*Mathf.PI/2;
                var basePoint=Rotate(V(0,h,27.8f),turn);
                var outward=Rotate(Vector3.forward,turn);
                var across=Rotate(Vector3.right,turn);
                for(int s=-1;s<=1;s+=2){
                    var anchor=basePoint+across*s*7;
                    Beam(anchor,anchor+up*1.97f,.18f,Steel,16,4);
                    Beam(anchor+up*1.97f,anchor+outward*1.55f+up*1.04f,.13f,JmSilver,16,4);
                    Beam(anchor,anchor+outward*1.55f+up*1.04f,.094f,Steel,16,3);
                }
                Beam(basePoint-across*8+up,basePoint+across*8+up,.12f,JmSilver,16,4);
                Beam(basePoint-across*8+up*.5f,basePoint+across*8+up*.5f,.073f,Steel,0,3);
                if(side!=1)continue;
                var pivot=basePoint+across*7.5f-outward*1.18f;
                Box(3.3f,1.94f,h,h+1.82f,0x777e80,16,pivot.x,pivot.z,turn);
                var start=pivot+up*2.24f;
                var tip=start-across*13-outward*1.7f;
                Beam(pivot,start,.6f,0x9ea4a1,16,6);
                Beam(start,tip,.34f,JmSilver,16,4);
                Beam(start+up*1.2f,tip+up*.55f,.125f,JmSilver,16,4);
                for(int k=0;k<=6;k++){
                    var p=Vector3.Lerp(start,tip,k/6f);
                    Beam(p,p+up*(1.2f-.1f*k),.11f,Steel,16,3);
                }
            }
        }

        // The spire is a square needle behind two open ranks of folded,
        // outward-splayed stainless blades. Beads are low-poly octahedra.
        void JinPearl(Vector3 p,float size) {
            var ring=Ring(4,size,p.y,0,1,p.x,p.z);
            for(int n=0;n<4;n++){
                Vector3 a=ring[n],b=ring[(n+1)%4];
                m.Tri(World(p+Vector3.up*size),World(a),World(b),0xf6eed9,5);
                m.Tri(World(p-Vector3.up*size),World(b),World(a),JmSilver,16);
            }
        }
        void JinLantern() {
            Drum(8,6.3f,4.85f,377.8f,385.2f,0x58636b,16);
            Drum(8,4.3f,2.52f,385.2f,393.4f,0x3a4854,16);
            for(int k=0;k<8;k++){
                float a=k*Mathf.PI/4;
                bool upper=k%2==0;
                var wing=Polar(1,0,a+Mathf.PI/2);
                float h=upper?397.6f:390.8f;
                float low=upper?378:376.8f;
                var start=Polar(upper?4.35f:6.16f,low,a);
                var point=Polar(upper?6.55f:8.06f,h,a);
                for(int s=-1;s<=1;s+=2){
                    var adj=wing*s;
                    var foot=start+adj*2.15f-Polar(1.1f,0,a);
                    var back=point+adj*(upper?2.2f:2.72f)-Polar(upper?3.65f:3.05f,upper?2.85f:2.1f,a);
                    if(s<0)Quad(start,foot,back,point,JmSilver,29,low);
                    else Quad(foot,start,point,back,JmSilver,29,low);
                    // The city pass is two-sided, including the inside of each fold.
                    if(far)continue;
                    Beam(foot,back,.103f,Steel,16,3);
                    Beam(point,back,.104f,JmLight,5,3);
                    int rows=upper?17:12;
                    for(int n=1;n<rows;n++){
                        float t=n/(float)rows;
                        var edge=Vector3.Lerp(start,point,t);
                        if(n%2==0)Beam(edge,Vector3.Lerp(foot,back,t),.059f,0x69767c,16,3);
                        if(s==1)JinPearl(edge+Polar(.115f,0,a),.197f);
                    }
                }
                Beam(start,point,.112f,JmSilver,16,4);
                if(!far){
                    JinPearl(point,.38f);
                    Beam(point,point+Vector3.up*1.12f,.065f,Steel,0,3);
                }
            }
            Drum(4,2.29f,.49f,390,419.8f,0xaab6bc,29);
            for(int k=0;k<4;k++){
                float a=k*Mathf.PI/2;
                var basePoint=Polar(2.3f,390,a);
                var top=Polar(.51f,419.8f,a);
                Beam(basePoint,top,.1f,JmSilver,16,4);
                if(!far)for(int b=1;b<=31;b++)JinPearl(Vector3.Lerp(basePoint,top,b/32f),.155f);
            }
            Drum(4,.48f,.14f,419.8f,420.5f,0xf48359,5);
            // Keep the pulse on the tapered cap. Clear the wider shaft at low views.
            m.ObstructionHead(World(V(0,420.15f,0)),3);
        }
    }
}
