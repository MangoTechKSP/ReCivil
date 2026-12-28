using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    internal sealed partial class Destruction {
        const float regionRange=250;
        readonly List<Lot> regional=new List<Lot>();
        readonly Dictionary<System.Guid,float> regionTime=new Dictionary<System.Guid,float>();
        float fireTime;
        // The trigger is attached to an airborne vessel. It targets local
        // scenery only, with no forces or damage applied to a vessel or crew.
        void RegionPass(Vessel plane,bool lite){
            if(!JapanRegion.Covers(plane.latitude,plane.longitude))return;
            float now=Time.fixedTime;
            if(regionTime.TryGetValue(plane.id,out var next) && now<next && next-now<.25f)return;
            if(regionTime.Count>128)regionTime.Clear();
            regionTime[plane.id]=now+Mathf.Clamp(18/Mathf.Max(1,(float)plane.srfSpeed),.02f,.125f);
            var centre=(Vector3)plane.CoM;
            var velocity=(Vector3)plane.srf_velocity;
            for(int i=0;i<AreaCount;i++){
                var area=At(i);
                if(!area.Root || !area.Root.activeInHierarchy)continue;
                var map=area.Root.transform.worldToLocalMatrix;
                var p=map.MultiplyPoint3x4(centre);
                if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.z))>area.Housing.Reach+regionRange+28)continue;
                var v=map.MultiplyVector(velocity);
                var push=Vector3.ClampMagnitude(v,47);
                if(push.sqrMagnitude<64)push=Vector3.forward*15;
                regional.Clear();
                area.Housing.Nearby(p,regionRange,true,regional);
                foreach(var lot in regional){
                    if(area.Destroyed.Contains(lot.Stamp) || lot==area.Housing.ProximitySite)continue;
                    if(!lot.InRange(p,regionRange,out var face))continue;
                    // A scripted event cannot relay past the edge of the
                    // sphere. Direct structural impacts still use one hop.
                    Strike(area,lot,face,push,StructureHealth.Capacity(lot),lite,true,secondary:true);
                }
                if(area.Flags==null)continue;
                int hits=0;
                if(area.Flow!=null)hits+=area.Flow.Sweep(p,p,regionRange,push);
                if(area.Walkers!=null)area.Walkers.Sweep(p,p,regionRange,push);
                Vector3 firePoint=p;
                if(area.Canopy!=null){
                    foreach(var cell in area.Canopy.Groups){
                        if(cell.Bounds.SqrDistance(p)>(regionRange+24)*(regionRange+24))continue;
                        foreach(var tree in cell.Items){
                            if(cell.Broken!=null && cell.Broken.ContainsKey(tree.Centre))continue;
                            float radius=tree.Local.m11*3.5f;
                            if((tree.Centre-p).sqrMagnitude>(regionRange+radius)*(regionRange+radius))continue;
                            if(cell.Broken==null)cell.Broken=new Dictionary<Vector3,Timber>();
                            var root=new Vector2(tree.Centre.x,tree.Centre.z);
                            var travel=new Vector2(push.x,push.z).normalized;
                            float length=Mathf.Max(1,tree.Local.m11*8);
                            float slope=Mathf.Atan2(area.G.H(root+travel*length)-area.G.H(root),length)*Mathf.Rad2Deg;
                            cell.Broken.Add(tree.Centre,Timber.Snap(tree,now,push,slope));
                            if(hits++==0)firePoint=tree.Centre;
                        }
                    }
                }
                if(hits==0 || now<fireTime)continue;
                var flat=new Vector2(firePoint.x,firePoint.z);
                firePoint.y=area.G.H(flat);
                if((firePoint-p).sqrMagnitude<=regionRange*regionRange && Mathf.Max(Mathf.Abs(flat.x),Mathf.Abs(flat.y))<area.G.Size*.5f){
                    Burns.Ignite(area,firePoint,Mathf.Min(15,5+hits*.4f),0);
                    fireTime=now+.48f;
                }
            }
            regional.Clear();
        }
    }
}
