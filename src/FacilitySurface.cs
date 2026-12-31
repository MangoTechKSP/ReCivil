using System;
using UnityEngine;

namespace ReCivil {
    // A streamed facility owns its root, render mesh and terrain frame.
    // Only damage resources and contact registration are released here.
    internal sealed class FacilitySurface : IDisposable {
        Destruction owner;
        Area area;
        internal void Bind(Destruction next,string key,GameObject root,FacilitySections data,bool solid=true,MeshRenderer[] parts=null){
            Dispose();
            if(next==null || data?.Buildings==null || !root)return;
            owner=next;
            area=new Area(key,root,data.Buildings,parts){Solid=solid};
            owner.Register(area);
        }
        internal bool Registered=>area!=null;
        internal bool Busy=>area!=null && owner.Busy(area);
        internal bool Collapsed=>area!=null && area.Destroyed.Count!=0;
        internal void SetFloor(float ground){
            if(area==null)return;
            foreach(var lot in area.Housing.All)lot.LocalFloor=ground;
        }
        internal bool Damaged=>area!=null && area.Rubble.Count!=0;
        internal bool LostSupport(Vector3 pivot){
            if(area==null || area.Destroyed.Count==0)return false;
            foreach(var lot in area.Housing.All)
                if(area.Destroyed.Contains(lot.Stamp) && lot.DistanceSquared(pivot)<16)return true;
            return false;
        }
        public void Dispose(){
            if(area==null)return;
            area.Solid=false;
            owner.Unregister(area);area=null;owner=null;
        }
    }
}
