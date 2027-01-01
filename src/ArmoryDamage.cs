using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        ArmoryBridge armory;
        bool ArmoryActive()=>this && isActiveAndEnabled && active && damage && bdaDamage && destruction!=null && (destruction.AreaCount!=0 || animals) &&
            !transfer.Busy && !FlightDriver.Pause && !mapSleeping && !MapView.MapIsEnabled && TimeWarp.CurrentRate<=4;

        // Compare the fractions across *all* districts before spending the
        // shot. Tiles stream in arbitrary order and landmarks span tile edges.
        bool ArmoryTrace(Vector3 start,Vector3 end,Vector3 velocity,float hp){
            if(!(start.sqrMagnitude<float.PositiveInfinity && end.sqrMagnitude<float.PositiveInfinity &&
                velocity.sqrMagnitude<float.PositiveInfinity && hp>0 && hp<float.PositiveInfinity))return false;
            float fraction=2,now=Time.fixedTime;
            int frame=Time.frameCount;
            Area target=null;Lot building=null;int road=0;
            Vector3 contact=default,localVelocity=default;
            for(int ai=0;ai<destruction.AreaCount;ai++){
                var area=destruction.At(ai);
                if(!area.Root || !area.Root.activeInHierarchy)continue;
                var local=area.WeaponFrame(frame,now);
                var a=local.MultiplyPoint3x4(start);
                var b=local.MultiplyPoint3x4(end);
                if(roads && destruction.TryRoadTrace(area,a,b,out float u,out int span) && u<fraction){
                    fraction=u;target=area;road=span;contact=Vector3.Lerp(a,b,u);
                }
                if(area.Housing.All.Count==0)continue;
                float r=area.Housing.Reach;
                if(Mathf.Min(a.x,b.x)>r || Mathf.Max(a.x,b.x)<-r ||
                   Mathf.Min(a.z,b.z)>r || Mathf.Max(a.z,b.z)<-r ||
                   Mathf.Min(a.y,b.y)>area.Highest || Mathf.Max(a.y,b.y)<area.Lowest)continue;
                var lot=area.Housing.First(a,b,area.Destroyed,out float t,blocks);
                if(lot==null || t>=fraction)continue;
                fraction=t;target=area;building=lot;road=0;
                contact=Vector3.Lerp(a,b,t);localVelocity=local.MultiplyVector(velocity);
            }
            // Nothing is mutated until the closest visible contact wins.
            bool actor=TryActorTrace(start,end,fraction,out var person);
            if(actor)fraction=person.Fraction;
            if(TryFloraTrace(start,end,fraction,out _)){
                CommitFloraTrace(velocity,hp);
                return true;
            }
            if(actor)return CommitActorHit(person,velocity,hp);
            if(target==null)return false;
            if(road!=0)return destruction.StrikeRoad(target,road,contact,hp);
            destruction.Strike(target,building,contact,localVelocity,hp,lite,true);
            return true;
        }
        void ArmoryBlast(Vector3 centre,float radius,float hp)=>BlastScene(centre,radius,hp,0);
        void ArmoryNuclearBlast(Vector3 centre,float radius,float scale){
            // Roads and vegetation use the ordinary fixed HP scale. Building
            // damage is relative to each structure's own collapse threshold.
            BlastScene(centre,radius,11000f*6*scale,scale);
        }
        void BlastScene(Vector3 centre,float radius,float hp,float nuclearScale){
            if(!(centre.sqrMagnitude<float.PositiveInfinity && radius>0 && radius<float.PositiveInfinity &&
                hp>0 && hp<float.PositiveInfinity))return;
            float now=Time.fixedTime;int frame=Time.frameCount;
            int start=destruction.QueuedBuildings;
            for(int ai=0;ai<destruction.AreaCount;ai++){
                var area=destruction.At(ai);
                if(!area.Root || !area.Root.activeInHierarchy)continue;
                var p=area.WeaponFrame(frame,now).MultiplyPoint3x4(centre);
                if(area.Housing.All.Count==0)continue;
                if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.z))>area.Housing.Reach+radius ||
                    p.y>area.Highest+radius || p.y<area.Lowest-radius)continue;
                destruction.BlastBuildings(area,p,radius,hp,nuclearScale,blocks,lite);
            }
            if(nuclearScale>0)destruction.OrderBurst(start);
            if(roads)for(int ai=0;ai<destruction.AreaCount;ai++){
                var area=destruction.At(ai);
                if(area.RoadIndex==null || !area.Root || !area.Root.activeInHierarchy)continue;
                destruction.RoadBlast(area,area.WeaponFrame(frame,now).MultiplyPoint3x4(centre),radius,hp);
            }
            ActorBlast(centre,radius,hp);
            FloraBlast(centre,radius,hp);
        }
    }

    internal sealed partial class Destruction {
        readonly List<Lot> blastLots=new List<Lot>(32);
        internal int QueuedBuildings=>pending.Count;
        internal void BlastBuildings(Area area,Vector3 p,float radius,float hp,float nuclearScale,bool blocks,bool lite){
            try{
                blastLots.Clear();
                area.Housing.Nearby(p,radius,blocks,blastLots);
                foreach(var lot in blastLots){
                    if(area.Destroyed.Contains(lot.Stamp))continue;
                    float gain=StructureHealth.Exposure(lot,p,radius,out var hit);
                    if(!(gain>0))continue;
                    Vector3 direction=hit-p;
                    if(direction.sqrMagnitude<.0001f)direction=Vector3.up;
                    // BDA already supplies the game radius. Scale the existing
                    // six-capacity HP ceiling by surface exposure, not distance
                    // to a tower's pivot. Strike applies resistance exactly once.
                    float work=nuclearScale>0?StructureHealth.Capacity(lot)*6*nuclearScale*gain*gain:hp*gain;
                    Strike(area,lot,hit,direction.normalized*(12+42*gain),work,lite,true);
                }
            }finally{blastLots.Clear();}
        }
        // The first few collapses get animated. Give landmarks a turn before
        // road-side blocks regardless of district load order. Keep older work
        // in front and retain the normal frame budget for mesh replacement.
        internal void OrderBurst(int start){
            if(pending.Count-start>1)pending.Sort(start,pending.Count-start,BurstOrder);
        }
        static readonly IComparer<Hit> BurstOrder=Comparer<Hit>.Create((a,b)=>{
            int rank=Tier(b).CompareTo(Tier(a));
            if(rank!=0)return rank;
            // Blast velocity increases monotonically with surface exposure.
            return b.Velocity.sqrMagnitude.CompareTo(a.Velocity.sqrMagnitude);
        });
        static int Tier(Hit h){
            if(h.Health.Spent<h.Capacity)return 0;
            if(!h.Pending.IsFacility && h.Building.Shell!=null)return 3;
            return h.Building.Top-h.Building.Base>=55?2:1;
        }
    }
}
