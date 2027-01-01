using System;
using UnityEngine;

namespace ReCivil {
    public sealed partial class AirfieldArt {
        internal static void CheckTaxiGuidance(){
            int layouts=0;
            foreach(float length in new[]{750,1800,4100})
            foreach(float width in new[]{24,45,60})
            foreach(bool detail in new[]{false,true})
            foreach(bool lit in new[]{false,true})
            foreach(int side in new[]{-1,1})
            foreach(bool apron in new[]{false,true}){
                var plan=new TaxiPlan(length,width,side,apron,lit,42);
                float gateZ=0,gateLength=0;
                if(apron)plan.Rectangle(3,out _,out gateZ,out _,out gateLength);
                var batch=new Batch();
                new AirfieldArt(batch,detail).TaxiGuidance(plan);
                int greens=0,blues=0,solid=0,dashed=0;
                float stop=plan.Edge+Mathf.Min(22,(Mathf.Abs(plan.Spine)-plan.Edge-11)*.52f);
                for(int i=0;i<batch.V.Count;i+=4){
                    var a=batch.V[i];var b=batch.V[i+1];var c=batch.V[i+2];var d=batch.V[i+3];
                    var mid=(a+b+c+d)*.25f;
                    var normal=batch.Normals[i];
                    int col=batch.Tint(i);
                    if(normal.sqrMagnitude<.99f || Vector3.Dot(normal,Vector3.Cross(c-a,d-a))<=0 ||
                       mid.x*side<plan.Edge || Mathf.Abs(mid.z)>length*.5f)
                        throw new Exception("Taxiway mesh direction, dimensions or offset");
                    if(col==Yellow){
                        if(normal.y<.99f)throw new Exception("Downward marking");
                        if(Mathf.Abs(mid.y-.054f)<.0001f){
                            bool incoming=side*mid.x>stop;
                            if((Mathf.Abs(b.z-a.z)>15)!=incoming)throw new Exception("Reversed hold line");
                            if(incoming)solid++;else dashed++;
                        }
                    }
                    if(col==TaxiGreen || col==TaxiBlue){
                        if(!lit || batch.Surface(i)!=5)throw new Exception("Light circuit");
                        if(col==TaxiGreen){
                            if(mid.y<=.054f || mid.y>.08f)throw new Exception("Inset height");
                            greens++;
                        }else{
                            if(apron && side*mid.x>Mathf.Abs(plan.Spine) && (Math.Abs(mid.z-gateZ)<=gateLength*.5f || Math.Abs(mid.z-plan.ApronZ)<=42))
                                throw new Exception("Fixture in apron entry");
                            blues++;
                        }
                    }
                }
                if(solid!=4 || dashed!=(detail?52:0) || lit && (greens<20 || blues<12))
                    throw new Exception("Missing guidance "+length+" / "+width+" / "+side);
                layouts++;
            }
            Console.WriteLine("PASS taxiway guidance, "+layouts+" plans including mirrored, apron, dark and distant variants");
        }
    }
}
