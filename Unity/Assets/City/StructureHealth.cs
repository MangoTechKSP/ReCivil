using UnityEngine;

namespace ReCivil {
    // Structural HP and the fracture solver share the same threshold. Tiny hits
    // accumulate even while the mesh is busy animating a previous breach.
    public struct StructureHealth {
        public float Spent{get;private set;}
        public float Drawn{get;private set;}
        public static float Capacity(Lot lot){
            float height=lot.Top-lot.Base;
            float hp=130+Mathf.Sqrt(lot.LoadArea>0?lot.LoadArea:lot.Area)*Mathf.Sqrt(Mathf.Max(height,2))*12;
            if(height>=55)hp=Mathf.Max(11000,hp*Mathf.Lerp(2.2f,3.1f,Mathf.InverseLerp(55,400,height)));
            return hp;
        }
        public bool Apply(float value,float hp){
            if(!(value>0 && value<float.PositiveInfinity && hp>0 && hp<float.PositiveInfinity) || Spent>=hp)return false;
            Spent=Mathf.Min(Spent+value,hp*6);
            return true;
        }
        public void Commit(){Drawn=Spent;}
        // A broken bay should be visible even when it accounts for only a
        // small fraction of a tower. Keep light repeated contacts inexpensive.
        public bool NeedsMesh(float hp)=>Spent>Drawn && (Spent>=hp ||
            (Drawn==0?Spent>=Mathf.Min(hp*.04f,240):Spent-Drawn>=Mathf.Min(hp*.15f,1600)));
        internal void Rescale(float oldHp,float newHp){
            if(oldHp<=0 || oldHp==newHp)return;
            Spent=Spent/oldHp*newHp;Drawn=Drawn/oldHp*newHp;
        }

        // One aircraft may touch a railing, glass and the main facade during a
        // single pass. Credit the strongest contact once, including a later
        // fuselage strike, without counting the same energy every physics tick.
        public struct ContactBurst {
            float peak,last;
            public float Increment(float time,float work){
                if(!(work>0 && work<float.PositiveInfinity))return 0;
                if(time<last || time-last>.75f)peak=0;
                last=time;
                float extra=Mathf.Max(0,work-peak);
                peak=Mathf.Max(peak,work);
                return extra;
            }
        }

        // Flight gameplay weights, in the tile's local frame. Keep the weapon
        // damage API in HP and the vessel contact model entirely separate.
        public struct Impact {
            public Vector3 Normal,Tangent,Velocity;
            public float Alignment,Elevation,Bearing,Damage;
            public bool Valid=>Normal.sqrMagnitude>.5f;
        }
        // Managed bounds math also runs in a stand-alone CPU geometry check.
        internal static float Distance2(Bounds box,Vector3 point){
            return (point-Vector3.Max(box.min,Vector3.Min(point,box.max))).sqrMagnitude;
        }
        static Vector3 ContactNormal(Lot lot,Vector3 point,Vector3 direction){
            if(lot.Fittings!=null && lot.Fittings.NearestFace(point,.01f,out var fitting))
                return Vector3.Dot(fitting,direction)>0?-fitting:fitting;
            if(lot.Shell!=null){
                if(lot.Shell.NearestFace(point,.3f,out var normal))
                    return Vector3.Dot(normal,direction)>0?-normal:normal;
                return -direction;
            }
            float bottom=lot.Floor;
            float d=Mathf.Min(Mathf.Abs(point.y-lot.Top),Mathf.Abs(point.y-bottom));
            float closest=d*d;
            Vector3 n=Vector3.up;
            Vector2 p=new Vector2(point.x,point.z);
            foreach(var loop in lot.Rings){
                var a=loop[loop.Length-1];
                foreach(var b in loop){
                    var e=b-a;
                    if(e.sqrMagnitude>.000001f){
                        var q=a+e*Mathf.Clamp01(Vector2.Dot(p-a,e)/e.sqrMagnitude);
                        float dist=(p-q).sqrMagnitude;
                        if(dist<=closest+.00001f){
                            var candidate=new Vector3(-e.y,0,e.x).normalized;
                            if(dist<closest-.00001f || Mathf.Abs(Vector3.Dot(candidate,direction))>Mathf.Abs(Vector3.Dot(n,direction))){
                                closest=dist;n=candidate;
                            }
                        }
                    }
                    a=b;
                }
            }
            return Vector3.Dot(n,direction)>0?-n:n;
        }
        public static Impact Resolve(Lot lot,Vector3 point,Vector3 velocity,float energy){
            float speed=velocity.magnitude;
            if(!(speed>.001f && speed<float.PositiveInfinity && energy>0 && energy<float.PositiveInfinity))return default(Impact);
            var normal=ContactNormal(lot,point,velocity/speed);
            float closing=Mathf.Max(0,-Vector3.Dot(velocity,normal));
            float incidence=Mathf.Clamp01(closing/speed);
            var slip=velocity+normal*closing;
            var relative=new Vector2(point.x,point.z)-lot.Centre;
            var extent=(lot.Max-lot.Min)*.5f;
            var axis=new Vector2(normal.z,-normal.x);
            float lever=axis.sqrMagnitude>.05f
                ?Mathf.Abs(Vector2.Dot(relative,axis))/Mathf.Max(.25f,Mathf.Abs(axis.x)*extent.x+Mathf.Abs(axis.y)*extent.y)
                :relative.magnitude/Mathf.Max(.25f,extent.magnitude);
            float level=Mathf.InverseLerp(lot.Base,lot.Top,point.y);
            float central=1-Mathf.Clamp01(lever);
            float density=Mathf.Clamp01(lot.Area/Mathf.Max(1,4*extent.x*extent.y));
            float spread=Mathf.InverseLerp(55,3200,lot.Area);
            float bearing=(.53f+.47f*central)*(.55f+.45f*(1-level))*(.62f+.38f*density)*(1-.28f*spread);
            float coupled=energy*(.009f+.991f*incidence*incidence)*bearing;
            // A grazing swipe can peel a local strip. Its tangential motion
            // must not credit the building with all of the vessel's energy.
            float cap=Capacity(lot)*Mathf.Lerp(.18f,6,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.82f,incidence)));
            return new Impact{
                Normal=normal,Tangent=slip.normalized,Alignment=incidence,Elevation=level,Bearing=bearing,
                Velocity=-normal*closing+slip*.18f,Damage=Mathf.Min(coupled,cap)
            };
        }
        public static void CheckImpacts(){
            var lot=new Lot{Id=1,Base=0,Floor=-1,Top=32,Area=600,Min=new Vector2(-15,-10),Max=new Vector2(15,10),
                Rings=new[]{new[]{new Vector2(-15,-10),new Vector2(-15,10),new Vector2(15,10),new Vector2(15,-10)}}};
            var p=new Vector3(0,6,-10);
            var v=Vector3.forward*38;
            float hp=Capacity(lot);
            var frontal=Resolve(lot,p,v,hp*2);
            var scrape=Resolve(lot,p,new Vector3(37,0,3),hp*2);
            var upper=Resolve(lot,new Vector3(0,29,-10),v,hp*2);
            var corner=Resolve(lot,new Vector3(14.7f,6,-10),v,hp*2);
            var roof=Resolve(lot,new Vector3(0,32,0),Vector3.down*36,hp);
            if(frontal.Normal.z>-.99f || roof.Normal.y<.99f || !(frontal.Damage>=hp && scrape.Damage<hp*.1f &&
               upper.Damage<frontal.Damage && corner.Damage<frontal.Damage && scrape.Tangent.x>.99f))
                throw new System.Exception("Contact geometry");
            if(Resolve(lot,p,Vector3.zero,hp).Valid || Resolve(lot,p,v,float.NaN).Valid)
                throw new System.Exception("Non-finite contact");
            var grid=new Grid(4900,6160);
            var partial=Resolve(lot,p,v,hp*.61f);
            var local=new Collapse(grid,lot,p,v,partial.Damage,2,partial);
            var total=new Collapse(grid,lot,p,v,frontal.Damage,2,frontal);
            if(local.Total || !total.Total || local.Pieces>=total.Pieces || local.Pieces<=32 ||
               total.DelayAt(p)>=total.DelayAt(new Vector3(0,6,10)))
                throw new System.Exception("Fracture propagation");
            var tri=new Batch();
            tri.Tri(new Vector3(-1,0,-1),new Vector3(1,0,-1),new Vector3(0,2,1),0);
            lot.Shell=new LandmarkShell("Tilted face",tri,tri,new Batch());
            var slope=Resolve(lot,new Vector3(0,1,0),Vector3.down*30,hp);
            if(Mathf.Abs(slope.Alignment-.707107f)>.002f)throw new System.Exception("Triangle contact normal");
        }


        // Find the surface reached by a game explosion, including inner courts
        // and concave blocks. A pure bounding-box distance damages empty space.
        public static float Exposure(Lot lot,Vector3 origin,float range,out Vector3 contact){
            contact=origin;
            if(!(range>0 && range<float.PositiveInfinity))return 0;
            float gain=BodyExposure(lot,origin,range,out contact);
            if(lot.Fittings!=null && lot.Fittings.Closest(origin,range*(1-gain),out var fitting)){
                contact=fitting;
                return Mathf.Clamp01(1-(fitting-origin).magnitude/range);
            }
            return gain;
        }
        static float BodyExposure(Lot lot,Vector3 origin,float range,out Vector3 contact){
            contact=origin;
            if(lot.Shell!=null){
                if(!lot.Shell.Closest(origin,range,out contact))return 0;
            }else{
                float low=lot.Floor;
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
