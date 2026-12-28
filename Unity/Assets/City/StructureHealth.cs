using UnityEngine;

namespace ReCivil {
    // Structural HP and the fracture solver share the same threshold. Tiny hits
    // accumulate even while the mesh is busy animating a previous breach.
    public struct StructureHealth {
        public float Spent{get;private set;}
        public float Drawn{get;private set;}
        public static float Capacity(Lot lot){
            float height=lot.Top-lot.Base;
            float hp=130+Mathf.Sqrt(lot.Area)*Mathf.Sqrt(Mathf.Max(height,2))*12;
            if(height>=55)hp=Mathf.Max(11000,hp*Mathf.Lerp(2.2f,3.1f,Mathf.InverseLerp(55,400,height)));
            return hp;
        }
        public bool Apply(float value,float hp){
            if(!(value>0 && value<float.PositiveInfinity && hp>0 && hp<float.PositiveInfinity) || Spent>=hp)return false;
            Spent=Mathf.Min(Spent+value,hp*6);
            return true;
        }
        public void Commit(){Drawn=Spent;}
        public bool NeedsMesh(float hp)=>Spent>Drawn && (Spent>=hp ||
            (Drawn==0?Spent>=hp*.04f:Spent-Drawn>=hp*.15f));

        // Find the surface reached by a game explosion, including inner courts
        // and concave blocks. A pure bounding-box distance damages empty space.
        public static float Exposure(Lot lot,Vector3 origin,float range,out Vector3 contact){
            contact=origin;
            if(!(range>0 && range<float.PositiveInfinity))return 0;
            if(lot.Shell!=null){
                if(!lot.Shell.Closest(origin,range,out contact))return 0;
            }else{
                float low=Mathf.Max(lot.Floor,lot.Base-.25f);
                contact.y=Mathf.Clamp(origin.y,low,lot.Top);
                var p=new Vector2(origin.x,origin.z);
                if(!lot.Contains(p)){
                    float best=range*range;
                    bool found=false;
                    foreach(var ring in lot.Rings){
                        var a=ring[ring.Length-1];
                        foreach(var b in ring){
                            var edge=b-a;
                            var q=a+edge*Mathf.Clamp01(Vector2.Dot(p-a,edge)/Mathf.Max(.000001f,edge.sqrMagnitude));
                            float d=(q-p).sqrMagnitude;
                            if(d<best){best=d;contact.x=q.x;contact.z=q.y;found=true;}
                            a=b;
                        }
                    }
                    if(!found)return 0;
                }
            }
            return Mathf.Clamp01(1-(contact-origin).magnitude/range);
        }
    }
}
