using System.Collections.Generic;
using UnityEngine;

namespace ReCivil
{
    public sealed partial class Traffic
    {
        // One-way contacts in district metres. Keep the pose in the existing
        // instance stream; never attach colliders or apply forces to KSP parts.
        public Housing Walls;
        public HashSet<int> Destroyed;
        internal struct Impact
        {
            internal bool Active;
            internal Vector3 Centre,Velocity,Half;
            internal Quaternion Initial;
            internal float Age,Rest,Roll,Pitch,Yaw,Duration;
        }

        // Include the rider and side mirrors (0.936 + 0.211 / 2 metres).
        internal static Vector3 BodySize(int kind){
            switch(kind){
                case 4:return new Vector3(.30f,.86f,.93f);
                case 1:return new Vector3(1.045f,.83f,2.16f);
                case 2:return new Vector3(1.045f,.67f,2.37f);
                case 3:return new Vector3(1.045f,.77f,2.42f);
                case 11:return new Vector3(1.045f,.74f,2.05f);
                case 12:return new Vector3(1.045f,.80f,2.47f);
                case 13:return new Vector3(1.045f,.90f,2.52f);
                case 14:return new Vector3(1.045f,1f,2.52f);
                case 15:return new Vector3(1.045f,1.19f,2.58f);
                case 16:return new Vector3(1.045f,.83f,2.28f);
                default:return new Vector3(1.045f,.74f,2.30f);
            }
        }
        static bool Clip(float a,float v,float limit,ref float lo,ref float hi){
            if(Mathf.Abs(v)<1e-7f)return Mathf.Abs(a)<=limit;
            float t=-a/v,delta=limit/Mathf.Abs(v);
            lo=Mathf.Max(lo,t-delta);hi=Mathf.Min(hi,t+delta);
            return lo<=hi;
        }
        static bool Touches(Vector3 a,Vector3 v,Vector3 half,float r){
            float lo=0,hi=1;
            if(!Clip(a.x,v.x,half.x+r,ref lo,ref hi) ||
               !Clip(a.y,v.y,half.y+r,ref lo,ref hi) ||
               !Clip(a.z,v.z,half.z+r,ref lo,ref hi))return false;
            if(r==0)return true;
            // Slabs overestimate the rounded corners. Minimise the convex
            // squared separation on the clipped time interval, even for a
            // segment that crosses the entire car between physics updates.
            for(int i=0;i<18;i++){
                float t=.5f*(lo+hi);
                Vector3 p=a+v*t;
                Vector3 gap=p-Vector3.Max(-half,Vector3.Min(half,p));
                if(gap.sqrMagnitude<=(r+.0001f)*(r+.0001f))return true;
                if(Vector3.Dot(gap,v)>0)hi=t;else lo=t;
            }
            return false;
        }
        public int Sweep(Vector3 start,Vector3 end,float radius,Vector3 velocity){
            float speed2=velocity.sqrMagnitude;
            if(Drivers.Count==0 || !(radius>=0) || float.IsInfinity(radius) ||
                !(speed2<float.PositiveInfinity && start.sqrMagnitude<float.PositiveInfinity &&
                    end.sqrMagnitude<float.PositiveInfinity))return 0;
            Vector3 path=end-start;
            float dt=speed2>.01f?Mathf.Clamp(Vector3.Dot(path,velocity)/speed2,0,.15f):0;
            Vector3 low=Vector3.Min(start,end),high=Vector3.Max(start,end);
            int count=0;
            for(int i=0;i<Drivers.Count;i++){
                Driver d=Drivers[i];if(d.Fallen)continue;
                float pad=radius+4+dt*d.Speed;
                Vector3 p=d.Position;
                if(p.x<low.x-pad || p.x>high.x+pad || p.z<low.z-pad || p.z>high.z+pad ||
                    p.y<low.y-pad || p.y>high.y+pad)continue;
                Vector3 roadVelocity=d.Rotation*Vector3.forward*d.Speed;
                Vector3 relative=velocity-roadVelocity;
                if(relative.sqrMagnitude<.09f)continue;
                Vector3 halfSize=BodySize(d.Kind);
                Quaternion q=d.Rotation*Quaternion.AngleAxis(d.Lean,Vector3.forward);
                Vector3 centre=p+q*Vector3.up*halfSize.y;
                Quaternion inv=Quaternion.Inverse(q);
                Vector3 drift=roadVelocity*dt;
                if(!Touches(inv*(start-centre+drift),inv*(path-drift),halfSize,radius))continue;
                Topple(d,relative,halfSize,q,centre,roadVelocity);
                count++;
            }
            return count;
        }

        internal static void Topple(Driver d,Vector3 relative,Vector3 halfSize,Quaternion q,Vector3 centre,Vector3 roadVelocity){
            var inv=new Quaternion(-q.x,-q.y,-q.z,q.w);
            bool bike=d.Kind==4;
            float gain=bike?.82f:d.Kind==14 || d.Kind==15?.34f:.49f;
            float kick=Mathf.Min(bike?20:25,relative.magnitude*gain);
            Vector3 impulse=relative.normalized*kick;
            Vector3 local=inv*impulse;
            float side=Mathf.Abs(local.x)>.1f?Mathf.Sign(local.x):(d.Serial%2==0?1:-1);
            Vector3 motion=Vector3.ClampMagnitude(roadVelocity*.65f+impulse,28);
            motion.y=Mathf.Clamp((bike?.55f:.27f)+kick*.29f+impulse.y*.32f,.2f,bike?6:7);
            d.Hit=new Impact{
                Active=true,Centre=centre,Half=halfSize,Initial=q,Velocity=motion,
                Roll=-side*(kick>14?450:90)-d.Lean,
                Pitch=Mathf.Clamp(local.z*3,-40,40),
                Yaw=side*(12+kick*3)*(d.Serial%3==0?-1:1),
                Duration=kick>14?1.42f:bike?.48f:.78f
            };
            // Freeze wheel and crank phase. Preserve the rendered lean in q.
            d.Rotation=q;d.Speed=d.Desired=d.Lean=0;
        }

        float ImpactFloor(Edge e,Vector3 position){
            Vector2 p=new Vector2(position.x,position.z);
            if(e.Brooklyn && grid.BrooklynPoint(p,out _,out float across) && Mathf.Abs(across)<16)
                return BridgeGround(e,p);
            Vector2 offset=p-e.A.Position;
            float along=Mathf.Clamp(Vector2.Dot(offset,e.Dir),0,e.Length);
            float span=e.Width*.5f+1;
            return (offset-e.Dir*along).sqrMagnitude<=span*span?Ground(e,p):grid.H(p);
        }
        bool AdvanceImpact(Driver d,float dt){
            ref Impact h=ref d.Hit;
            if(h.Rest>0){h.Rest+=dt;return h.Rest<9;}
            int steps=Mathf.CeilToInt(dt*60);
            float tick=dt/steps;
            for(int j=0;j<steps;j++){
                h.Age+=tick;
                float f=Mathf.Min(1,h.Age/h.Duration);
                float u=f*(2-f);
                d.Rotation=h.Initial*Quaternion.Euler(h.Pitch*Mathf.Sin(f*Mathf.PI),h.Yaw*u,h.Roll*u);
                h.Velocity.y-=9.81f*tick;
                Vector3 delta=h.Velocity*tick;
                if(Walls!=null && h.Velocity.sqrMagnitude>.04f){
                    var axis=new Vector3(h.Velocity.x,0,h.Velocity.z).normalized;
                    if(axis!=Vector3.zero){
                        var a=Quaternion.Inverse(d.Rotation)*axis;
                        float reach=Mathf.Abs(a.x)*h.Half.x+Mathf.Abs(a.y)*h.Half.y+Mathf.Abs(a.z)*h.Half.z;
                        var probe=delta+axis*reach;
                        if(Walls.First(h.Centre,h.Centre+probe,Destroyed,out float t)!=null){
                            float available=Mathf.Max(0,t*Vector3.Dot(probe,axis)-reach-.02f);
                            delta=axis*available+Vector3.up*delta.y;
                            h.Velocity.x*=-.16f;h.Velocity.z*=-.16f;
                        }
                    }
                }
                h.Centre+=delta;
                // Rotated support point keeps the lowest corner on the deck,
                // while the wheel origin travels around the centre of mass.
                Vector3 n=Quaternion.Inverse(d.Rotation)*Vector3.up;
                float bottom=ImpactFloor(d.On,h.Centre)+.012f+
                    Mathf.Abs(n.x)*h.Half.x+Mathf.Abs(n.y)*h.Half.y+Mathf.Abs(n.z)*h.Half.z;
                if(h.Centre.y<=bottom){
                    h.Centre.y=bottom;
                    float bounce=h.Velocity.y<-1.6f?-h.Velocity.y*.19f:Mathf.Max(0,h.Velocity.y);
                    h.Velocity.y=0;
                    h.Velocity=Vector3.MoveTowards(h.Velocity,Vector3.zero,tick*(d.Kind==4?6:8));
                    h.Velocity.y=bounce;
                    if(f>=1 && h.Velocity.sqrMagnitude<.001f){h.Rest=tick;break;}
                }
            }
            d.Position=h.Centre-d.Rotation*Vector3.up*h.Half.y;
            return h.Age<22;
        }
        void RecycleImpact(int index){
            Driver d=Drivers[index];
            d.Hit=default(Impact);
            Drivers.RemoveAt(index);pool.Push(d);
        }
        public void ResetImpacts(){
            for(int i=Drivers.Count-1;i>=0;i--)if(Drivers[i].Fallen)RecycleImpact(i);
        }
    }
}
