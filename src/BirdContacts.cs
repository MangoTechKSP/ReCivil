using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    internal sealed partial class Flyways {
        // Formation slot identity is stable across lod switches, time warp and
        // streaming. The frame-specific token prevents a late pooled-slot hit.
        struct BirdContact {
            internal Flyway Route;
            internal int Slot;
            internal Vector3 Centre,Travel;
            internal Quaternion Basis;
        }
        readonly BirdContact[] activeBirds=new BirdContact[26];
        readonly Dictionary<Flyway,HashSet<int>> missingBirds=new Dictionary<Flyway,HashSet<int>>();
        int birdCount,birdFrame;
        Vector3d drawOrigin;
        static readonly Vector3 birdExtent=new Vector3(.64f,.166f,.48f);
        internal void ClearBirds(){
            birdCount=0;birdFrame=unchecked(birdFrame+1);
        }
        internal void ResetBirds(){
            ClearBirds();missingBirds.Clear();
        }
        bool Gone(Flyway route,int id)=>missingBirds.TryGetValue(route,out var set) && set.Contains(id);
        internal bool MarkBird(int token,int frame){
            if(frame!=birdFrame || token<=0 || token>birdCount)return false;
            var bird=activeBirds[token-1];
            if(!missingBirds.TryGetValue(bird.Route,out var set))
                missingBirds.Add(bird.Route,set=new HashSet<int>());
            return set.Add(bird.Slot);
        }
        internal void FindBird(CelestialBody earth,Vector3 start,Vector3 end,ref Flight.ActorContact hit){
            if(birdCount==0 || !earth)return;
            var shift=(Vector3)(earth.position-drawOrigin);
            for(int i=0;i<birdCount;i++){
                var bird=activeBirds[i];
                if(Gone(bird.Route,bird.Slot))continue;
                if(ActorGeometry.Box(start,end,bird.Centre+shift,birdExtent,bird.Basis,out float t) && t<hit.Fraction)
                    hit=new Flight.ActorContact{Bird=i+1,Serial=birdFrame,Fraction=t};
            }
        }
        internal void BirdBlast(CelestialBody earth,Vector3 centre,float radius){
            if(birdCount==0 || !earth)return;
            var p=centre-(Vector3)(earth.position-drawOrigin);
            for(int i=0;i<birdCount;i++){
                var bird=activeBirds[i];
                if(!Gone(bird.Route,bird.Slot) && ActorGeometry.Distance(p,bird.Centre,birdExtent,bird.Basis)<radius)
                    MarkBird(i+1,birdFrame);
            }
        }
        internal void SweepBirds(CelestialBody earth){
            if(birdCount==0 || !earth)return;
            var vessels=FlightGlobals.VesselsLoaded;
            if(vessels==null)return;
            float dt=Mathf.Min(Time.fixedDeltaTime,.1f);
            var shift=(Vector3)(earth.position-drawOrigin);
            var main=FlightGlobals.ActiveVessel;
            for(int k=-1;k<vessels.Count;k++){
                var v=k<0?main:vessels[k];
                if(!v || (k>=0 && v==main) || !v.loaded || v.packed || v.isEVA || v.mainBody!=earth || v.srfSpeed>4000)continue;
                var com=(Vector3)v.CoM;var velocity=(Vector3)v.srf_velocity;
                float limit=v.vesselSize.magnitude+velocity.magnitude*dt+5;
                for(int i=0;i<birdCount;i++){
                    var bird=activeBirds[i];
                    var centre=bird.Centre+shift;
                    if((com-centre).sqrMagnitude>limit*limit || Gone(bird.Route,bird.Slot))continue;
                    foreach(var part in v.parts){
                        if(!part || !part.transform || !part.collider || !part.collider.enabled || part.collider.isTrigger)continue;
                        var body=ActorPart.From(part,Matrix4x4.identity,velocity,v.rootPart?v.rootPart.rb:null,com,dt);
                        if((body.Velocity-bird.Travel).sqrMagnitude<9 || !body.Hits(centre,bird.Basis,birdExtent,bird.Travel*dt))continue;
                        MarkBird(i+1,birdFrame);break;
                    }
                }
            }
        }
    }
}
