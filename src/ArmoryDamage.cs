using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        ArmoryBridge armory;
        readonly List<Lot> blastLots=new List<Lot>(32);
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
        void ArmoryBlast(Vector3 centre,float radius,float hp){
            if(!(centre.sqrMagnitude<float.PositiveInfinity && radius>0 && radius<float.PositiveInfinity &&
                hp>0 && hp<float.PositiveInfinity))return;
            ActorBlast(centre,radius,hp);
            FloraBlast(centre,radius,hp);
            float now=Time.fixedTime;int frame=Time.frameCount;
            for(int ai=0;ai<destruction.AreaCount;ai++){
                var area=destruction.At(ai);
                if(!area.Root || !area.Root.activeInHierarchy)continue;
                var p=area.WeaponFrame(frame,now).MultiplyPoint3x4(centre);
                if(roads)destruction.RoadBlast(area,p,radius,hp);
                if(area.Housing.All.Count==0)continue;
                if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.z))>area.Housing.Reach+radius ||
                    p.y>area.Highest+radius || p.y<area.Lowest-radius)continue;
                blastLots.Clear();
                area.Housing.Nearby(p,radius,blocks,blastLots);
                foreach(var lot in blastLots){
                    if(area.Destroyed.Contains(lot.Stamp))continue;
                    float gain=StructureHealth.Exposure(lot,p,radius,out var hit);
                    if(!(gain>0))continue;
                    Vector3 direction=hit-p;
                    if(direction.sqrMagnitude<.0001f)direction=Vector3.up;
                    destruction.Strike(area,lot,hit,direction.normalized*(12+42*gain),hp*gain,lite,true);
                }
            }
            blastLots.Clear();
        }
    }
}
