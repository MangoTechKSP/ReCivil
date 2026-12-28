using UnityEngine;

namespace ReCivil {
    // The pool surface spans the existing PQS mesh. A ray intersection in
    // the material supplies the recessed waterfall walls without terrain cuts.
    internal sealed class ReflectingPool:Form {
        public ReflectingPool(Batch target,Vector3 pos,float angle,bool distant):base(target,pos,angle){
            Box(65,65,-2,.28f,0x625f5c,15);
            var corners=Rect(61,61,.32f);
            m.Face(World(corners[0]),World(corners[1]),World(corners[2]),World(corners[3]),0x243a3d,27,61,61,-30.5f,-30.5f);
            if(distant)return;
            for(int i=0;i<4;i++){
                yaw=angle+i*Mathf.PI*.5f;
                Box(62.2f,.67f,.29f,1.06f,0x313032,0,0,30.84f);
                Box(61.4f,.05f,.52f,.6f,0xf4ca8f,5,0,30.47f);
                for(int j=0;j<19;j++){
                    float x=61.8f*(j/19f-.5f);
                    Quad(V(x,1.18f,30.37f),V(x+3.22f,1.18f,30.37f),V(x+3.22f,.89f,31.39f),V(x,.89f,31.39f),0x443f3a,0);
                }
            }
        }
    }
}
