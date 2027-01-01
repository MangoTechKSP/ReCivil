using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // Translating part against an actor OBB. Keep a continuous extent along
    // the part's full length instead of leaving gaps between sphere samples.
    internal struct ActorPart {
        internal Vector3 Centre,Step,Velocity;
        Vector3 x,y,z;
        float reach;
        internal static ActorPart From(Part part,Matrix4x4 frame,Vector3 baseVelocity,Rigidbody core,Vector3 com,float dt){
            var col=part.collider;
            bool present=col && col.enabled && !col.isTrigger;
            var bounds=present?col.bounds:new Bounds(part.transform.position,Vector3.one*.38f);
            var centre=bounds.center;
            var basis=Matrix4x4.identity;
            var h=bounds.extents;
            if(present && col is BoxCollider box){
                centre=box.transform.TransformPoint(box.center);
                basis=box.transform.localToWorldMatrix;
                h=box.size*.5f;
            }else if(present && col is MeshCollider mesh && mesh.sharedMesh){
                var local=mesh.sharedMesh.bounds;
                centre=mesh.transform.TransformPoint(local.center);
                basis=mesh.transform.localToWorldMatrix;
                h=local.extents;
            }
            var speed=baseVelocity;
            if(core && part.rb)speed+=part.rb.GetPointVelocity(centre)-core.GetPointVelocity(com);
            return Make(frame.MultiplyPoint3x4(centre),frame.MultiplyVector(speed),dt,frame*basis,h);
        }
        internal static ActorPart Make(Vector3 p,Vector3 v,float dt,Matrix4x4 basis,Vector3 h){
            var step=v*dt;
            var a=basis.MultiplyVector(Vector3.right*h.x);
            var b=basis.MultiplyVector(Vector3.up*h.y);
            var c=basis.MultiplyVector(Vector3.forward*h.z);
            return new ActorPart{Centre=p,Velocity=v,Step=step,x=a,y=b,z=c,
                reach=a.magnitude+b.magnitude+c.magnitude+step.magnitude};
        }
        bool Axis(Vector3 n,Vector3 a,Vector3 b,Vector3 c,Vector3 p,Vector3 d,ref float lo,ref float hi){
            if(n.sqrMagnitude<1e-12f)return true;
            float r=Mathf.Abs(Vector3.Dot(x,n))+Mathf.Abs(Vector3.Dot(y,n))+Mathf.Abs(Vector3.Dot(z,n))+
                    Mathf.Abs(Vector3.Dot(a,n))+Mathf.Abs(Vector3.Dot(b,n))+Mathf.Abs(Vector3.Dot(c,n));
            return ActorGeometry.Slab(Vector3.Dot(p,n),Vector3.Dot(d,n),r,ref lo,ref hi);
        }
        internal bool Hits(Vector3 centre,Quaternion rotation,Vector3 half,Vector3 drift){
            float pad=reach+half.magnitude+drift.magnitude;
            if(!((Centre-centre).sqrMagnitude<=pad*pad))return false;
            var a=rotation*Vector3.right*half.x;
            var b=rotation*Vector3.up*half.y;
            var c=rotation*Vector3.forward*half.z;
            var p=Centre-centre;
            var d=Step-drift;
            float lo=-.40f,hi=.73f;
            if(!Axis(x,a,b,c,p,d,ref lo,ref hi) || !Axis(y,a,b,c,p,d,ref lo,ref hi) ||
               !Axis(z,a,b,c,p,d,ref lo,ref hi) || !Axis(a,a,b,c,p,d,ref lo,ref hi) ||
               !Axis(b,a,b,c,p,d,ref lo,ref hi) || !Axis(c,a,b,c,p,d,ref lo,ref hi))return false;
            for(int k=0;k<3;k++){
                var edge=k==0?x:k==1?y:z;
                if(!Axis(Vector3.Cross(edge,a),a,b,c,p,d,ref lo,ref hi) ||
                   !Axis(Vector3.Cross(edge,b),a,b,c,p,d,ref lo,ref hi) ||
                   !Axis(Vector3.Cross(edge,c),a,b,c,p,d,ref lo,ref hi))return false;
            }
            return true;
        }
        // Share a conservative swept box across all parts. Reject distant
        // drivers and pedestrians once, then retain the full 15-axis test
        // for candidates. The scratch list is reused across physics ticks.
        internal sealed class RoadSweep {
            readonly List<ActorPart> parts=new List<ActorPart>(64);
            Vector3 low,high;
            internal void Reset(){parts.Clear();}
            static Vector3 Abs(Vector3 v)=>new Vector3(Mathf.Abs(v.x),Mathf.Abs(v.y),Mathf.Abs(v.z));
            internal void Add(ActorPart part){
                var half=Abs(part.x)+Abs(part.y)+Abs(part.z)+Abs(part.Step);
                var a=part.Centre-half;var b=part.Centre+half;
                low=parts.Count==0?a:Vector3.Min(low,a);
                high=parts.Count==0?b:Vector3.Max(high,b);
                parts.Add(part);
            }
            internal bool Near(Vector3 p,float radius){
                return parts.Count!=0 && p.x>=low.x-radius && p.x<=high.x+radius &&
                    p.z>=low.z-radius && p.z<=high.z+radius &&
                    p.y>=low.y-radius && p.y<=high.y+radius;
            }
            internal int Apply(Area area,bool walk,float dt){
                int count=0;
                foreach(var d in area.Flow.Drivers){
                    // Includes the offset from road level to the box centre.
                    if(d.Fallen || !Near(d.Position,4.5f+dt*Mathf.Abs(d.Speed)))continue;
                    var road=d.Rotation*Vector3.forward*d.Speed;
                    float threshold=ActorGeometry.Resistant(d.Kind,ContactOptions.StrongVehicles)?144:.09f;
                    ActorGeometry.Shape(d,out var p,out var half,out var rotation);
                    foreach(var body in parts){
                        var relative=body.Velocity-road;
                        if(relative.sqrMagnitude<threshold || !body.Hits(p,rotation,half,road*dt))continue;
                        Traffic.Topple(d,relative,half,rotation,p,road);count++;break;
                    }
                }
                if(walk && area.WalkingActive && area.Walkers!=null)
                    foreach(var p in area.Walkers.People){
                        if(p.Down || !Near(p.Position,p.Scale))continue;
                        var half=new Vector3(.235f,.915f,.235f)*p.Scale;
                        foreach(var body in parts){
                            if(body.Velocity.sqrMagnitude<1 || !body.Hits(p.Position,p.Rotation,half,Vector3.zero))continue;
                            Walkers.Topple(p,body.Velocity);count++;break;
                        }
                    }
                return count;
            }
        }
    }
}
