using System;
using UnityEngine;

namespace ReCivil {
    // Shared damage shapes in tile coordinates. Rendering, random streams and
    // the pool are never changed by contact queries.
    internal static class ActorGeometry {
        internal static bool Finite(Vector3 v)=>v.sqrMagnitude<float.PositiveInfinity;
        internal static bool Slab(float a,float d,float extent,ref float lo,ref float hi){
            if(Mathf.Abs(d)<1e-8f)return Mathf.Abs(a)<=extent;
            float t=-a/d,s=extent/Mathf.Abs(d);
            lo=Mathf.Max(lo,t-s);hi=Mathf.Min(hi,t+s);
            return lo<=hi;
        }
        // All actor headings are unit rotations. Their conjugate maps
        // both the segment and the blast origin into vehicle coordinates.
        static Quaternion InverseRotation(Quaternion q)=>new Quaternion(-q.x,-q.y,-q.z,q.w);
        internal static bool Box(Vector3 a,Vector3 b,Vector3 centre,Vector3 half,Quaternion rotation,out float t){
            var inverse=InverseRotation(rotation);
            var start=inverse*(a-centre);var path=inverse*(b-a);
            float hi=1;t=0;
            return Slab(start.x,path.x,half.x,ref t,ref hi) &&
                   Slab(start.y,path.y,half.y,ref t,ref hi) &&
                   Slab(start.z,path.z,half.z,ref t,ref hi);
        }
        internal static float Distance(Vector3 point,Vector3 centre,Vector3 half,Quaternion rotation){
            var p=InverseRotation(rotation)*(point-centre);
            return (p-Vector3.Max(-half,Vector3.Min(half,p))).magnitude;
        }
        static float Ball(Vector3 p,Vector3 d,float r){
            float gap=p.sqrMagnitude-r*r;
            if(gap<=0)return 0;
            float q=d.sqrMagnitude,t=-Vector3.Dot(p,d);
            if(q<=1e-12f || t<=0)return 2;
            // Use perpendicular distance at closest approach. This avoids
            // subtracting two large squared distances on long traces.
            float closest=t/q;
            float h=r*r-(p+d*closest).sqrMagnitude;
            return h<0?2:Mathf.Max(0,closest-Mathf.Sqrt(h/q));
        }
        internal static bool Capsule(Vector3 a,Vector3 b,float height,float radius,out float t){
            var d=b-a;
            t=Mathf.Min(Ball(a-Vector3.up*height,d,radius),Ball(a+Vector3.up*height,d,radius));
            float u=Ball(new Vector3(a.x,0,a.z),new Vector3(d.x,0,d.z),radius);
            if(u<t && Mathf.Abs(a.y+d.y*u)<=height)t=u;
            return t<=1;
        }
        internal static void Shape(Driver d,out Vector3 centre,out Vector3 half,out Quaternion rotation){
            half=Traffic.BodySize(d.Kind);
            rotation=d.Rotation;
            if(d.Lean!=0){
                float angle=d.Lean*(.5f*Mathf.Deg2Rad);
                rotation*=new Quaternion(0,0,Mathf.Sin(angle),Mathf.Cos(angle));
            }
            centre=d.Position+rotation*Vector3.up*half.y;
        }
        internal static bool Resistant(int kind,bool tough)=>tough && kind!=4;
        internal static bool Drop(Driver d,Vector3 velocity,bool strong,float hp){
            if(d.Fallen || !(hp>0) || (Resistant(d.Kind,strong) && hp<25))return false;
            Shape(d,out var pos,out var half,out var rotation);
            Vector3 road=d.Rotation*Vector3.forward*d.Speed;
            Traffic.Topple(d,velocity-road,half,rotation,pos,road);
            return true;
        }
        internal static Vector3 Push(Vector3 origin,Vector3 centre,float gain){
            var d=centre-origin;
            return (d.sqrMagnitude<.0001f?Vector3.up:d.normalized)*(12+42*gain);
        }
    }
}
