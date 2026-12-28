using UnityEngine;

namespace ReCivil {
    // A primary collapse throws debris into the adjoining street. A hit
    // accepted from that debris is terminal for propagation, even when its
    // fracture mesh is built several frames later or in a different tile.
    public static class CollapseReach {
        public static bool Emits(bool live,bool total,bool secondary)=>live && total && !secondary;
        public static float Radius(float height)=>Mathf.Clamp(5+.37f*Mathf.Max(0,height),7,285);
        public static float Drift(float height)=>1+1.55f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(32,560,height));
        public static float Foot(Lot lot)=>Mathf.Clamp(.48f*Mathf.Sqrt(lot.LoadArea>0?lot.LoadArea:lot.Area),1.25f,42);
        public static float Work(float height,float foot,float distance,float alignment){
            float edge=Radius(height);
            if(!(distance<edge && distance>=0 && height>0))return 0;
            float facing=.76f+.24f*Mathf.Clamp(alignment,-1,1);
            float remaining=1-distance/edge;
            // At equal distance, a wider, taller building releases more mass.
            return (205+Mathf.Min(41000,Mathf.Max(1,foot)*height*3.6f))*facing*remaining*remaining;
        }
        // AABB is only the broad phase. Confirm a real frontage (including
        // courtyard walls) or a triangle from the actual landmark shell.
        public static bool Front(Lot lot,Vector3 p,float reach,out Vector3 hit){
            if(lot.Shell!=null)return lot.Shell.Closest(p,reach,out hit);
            hit=p;
            float y=Mathf.Clamp(p.y,Mathf.Max(lot.Base,lot.Floor),lot.Top);
            float best=reach*reach-(y-p.y)*(y-p.y);
            if(best<=0)return false;
            bool found=false;
            var origin=new Vector2(p.x,p.z);
            foreach(var path in lot.Rings){
                if(path.Length<2)continue;
                var a=path[path.Length-1];
                foreach(var b in path){
                    var d=b-a;
                    float t=Mathf.Clamp01(Vector2.Dot(origin-a,d)/Mathf.Max(.00001f,d.sqrMagnitude));
                    var point=a+d*t;
                    float distance=(point-origin).sqrMagnitude;
                    if(distance<best){
                        best=distance;hit=new Vector3(point.x,y,point.y);found=true;
                    }
                    a=b;
                }
            }
            return found;
        }
    }
}
