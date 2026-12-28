using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // A vehicle's own part bounds are sampled in the district frame. Road users
    // stay in the instanced draw stream; no rigidbodies or impulses on vessels.
    internal sealed class RoadContacts {
        public int Count{get;private set;}
        bool failed;
        public void Reset(List<Area> areas){
            Count=0;failed=false;
            foreach(var a in areas){a.Flow.ResetImpacts();a.Walkers?.Reset();}
        }
        void Trace(Area area,bool walk,Vector3 position,Vector3 speed,Vector3 delta,float radius){
            Vector3 a=position-delta*.37f,b=position+delta*.73f;
            Count+=area.Flow.Sweep(a,b,radius,speed);
            if(walk && area.WalkingActive)Count+=area.Walkers.Sweep(a,b,radius,speed);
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
                    float dt=Math.Min(.1f,Time.fixedDeltaTime),pad=80+velocity.magnitude*dt;
                    bool checkedVessel=false;
                    foreach(var area in areas){
                        if(!area.TrafficActive || (area.Flow.Drivers.Count==0 &&
                            (!walk || !area.WalkingActive || area.Walkers.People.Count==0)))continue;
                        Matrix4x4 local=area.Root.transform.worldToLocalMatrix;
                        Vector3 at=local.MultiplyPoint3x4(centre);
                        if(Mathf.Max(Mathf.Abs(at.x),Mathf.Abs(at.z))>area.G.Size*.5f+pad)continue;
                        if(!checkedVessel && --budget<0)return;
                        checkedVessel=true;
                        Vector3 speed=local.MultiplyVector(velocity),delta=speed*dt;
                        int stride=Math.Max(1,(vessel.parts.Count+47)/48);
                        bool any=false;
                        for(int j=0;j<vessel.parts.Count;j+=stride){
                            var part=vessel.parts[j];if(!part)continue;
                            var c=part.collider;
                            if(!c || !c.enabled || c.isTrigger){
                                Trace(area,walk,local.MultiplyPoint3x4(part.transform.position),speed,delta,.19f);
                                any=true;continue;
                            }
                            Bounds b=c.bounds;
                            Vector3 e=b.extents,p=local.MultiplyPoint3x4(b.center);
                            int axis=e.x>=e.y && e.x>=e.z?0:e.y>=e.z?1:2;
                            float longAxis=e[axis],width=Mathf.Max(e[(axis+1)%3],e[(axis+2)%3]);
                            float r=Mathf.Clamp((width+Mathf.Min(e.x,e.y,e.z))*.5f,.12f,2.5f);
                            int samples=Mathf.Clamp(Mathf.CeilToInt(longAxis/r),1,5);
                            Vector3 step=local.GetColumn(axis);
                            for(int k=0;k<samples;k++){
                                float offset=samples==1?0:Mathf.Lerp(r-longAxis,longAxis-r,k/(samples-1f));
                                Trace(area,walk,p+step*offset,speed,delta,r);
                            }
                            any=true;
                        }
                        if(!any)Trace(area,walk,at,speed,delta,.35f);
                    }
                }
            }catch(Exception ex){failed=true;Debug.LogWarning("[ReCivil] Traffic contacts paused: "+ex);}
        }
    }
}
