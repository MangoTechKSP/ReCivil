using UnityEngine;

namespace ReCivil {
    // Park patches are separated by more than a map tile. Convert the single
    // intersecting patch to local metres once for drawing and physics alike.
    internal readonly struct SurfaceExclusions {
        readonly int park;
        readonly Vector2 offset;
        public SurfaceExclusions(Grid grid,GeologyScene scene){
            park=-1;
            offset=default;
            if(scene==null)return;
            for(int i=0;i<Geology.Parks.Length;i++){
                if(!scene.Masks(i))continue;
                var site=Geology.Parks[i];
                var p=grid.Local(site.Lat,site.Lon);
                if(Mathf.Max(Mathf.Abs(p.x),Mathf.Abs(p.y))>grid.Size*.5f+site.Radius)continue;
                park=i;
                offset=p;
                break;
            }
        }
        public bool Hides(Vector3 p)=>park>=0 && Geology.MaskAt(park,p.x-offset.x,p.z-offset.y);
    }
}
