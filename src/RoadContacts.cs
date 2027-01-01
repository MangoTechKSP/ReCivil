using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // A vehicle's own part bounds are sampled in the district frame. Road users
    // stay in the instanced draw stream; no rigidbodies or impulses on vessels.
    internal sealed class RoadContacts {
        public int Count{get;private set;}
        bool failed;
        readonly ActorPart.RoadSweep sweep=new ActorPart.RoadSweep();
        public void Reset(List<Area> areas){
            Count=0;failed=false;
            foreach(var a in areas){a.Flow.ResetImpacts();a.Walkers?.Reset();}
        }
        public void Sweep(List<Area> areas,CelestialBody earth,bool walk,bool lite){
            if(failed || areas.Count==0)return;
            try{
                var loaded=FlightGlobals.VesselsLoaded;
                if(loaded==null)return;
                var main=FlightGlobals.ActiveVessel;
                int budget=lite?10:20;
                for(int i=-1;i<loaded.Count;i++){
                    var vessel=i<0?main:loaded[i];
                    if(!vessel || (i>=0 && vessel==main) || vessel.mainBody!=earth || vessel.packed ||
                       !vessel.loaded || vessel.heightFromTerrain>180 || vessel.srfSpeed>4000)continue;
                    Vector3 centre=(Vector3)vessel.CoM,velocity=(Vector3)vessel.srf_velocity;
                    float dt=Math.Min(.1f,Time.fixedDeltaTime),pad=Mathf.Max(80,vessel.vesselSize.magnitude+4)+velocity.magnitude*dt;
                    bool checkedVessel=false;
                    foreach(var area in areas){
                        if(!area.TrafficActive || !area.Root || !area.Root.activeInHierarchy || area.Flow==null || (area.Flow.Drivers.Count==0 &&
                            (!walk || !area.WalkingActive || area.Walkers==null || area.Walkers.People.Count==0)))continue;
                        Matrix4x4 local=area.Root.transform.worldToLocalMatrix;
                        Vector3 at=local.MultiplyPoint3x4(centre);
                        if(Mathf.Max(Mathf.Abs(at.x),Mathf.Abs(at.z))>area.G.Size*.5f+pad)continue;
                        if(!checkedVessel && --budget<0)return;
                        checkedVessel=true;
                        var core=vessel.rootPart?vessel.rootPart.rb:null;
                        sweep.Reset();bool any=false;
                        foreach(var part in vessel.parts){
                            if(!part || !part.transform)continue;
                            var body=ActorPart.From(part,local,velocity,core,centre,dt);
                            sweep.Add(body);
                            any=true;
                        }
                        if(!any)sweep.Add(ActorPart.Make(at,local.MultiplyVector(velocity),dt,Matrix4x4.identity,
                            Vector3.one*.35f));
                        Count+=sweep.Apply(area,walk,dt);
                    }
                }
            }catch(Exception ex){failed=true;Debug.LogWarning("[ReCivil] Traffic contacts paused: "+ex);}
        }
    }
}
