using System;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    // The broad phase visits only cells near loaded craft. Collider bounds
    // are cached once per physics step, never per tree. No PhysX tree bodies.
    internal sealed class TreeContacts {
        struct Path {public Vector3 A,B,Half;}
        readonly List<Path> paths=new List<Path>(64);
        bool failed;
        public static float Range(bool lite)=>lite?45:85;
        public static void Reset(List<Area> areas){
            foreach(var area in areas)foreach(var cell in area.Canopy.Groups)cell.Broken=null;
        }
        static Vector3 LocalHalf(Matrix4x4 m,Vector3 v){
            return new Vector3(Math.Abs(m.m00)*v.x+Math.Abs(m.m01)*v.y+Math.Abs(m.m02)*v.z,
                Math.Abs(m.m10)*v.x+Math.Abs(m.m11)*v.y+Math.Abs(m.m12)*v.z,
                Math.Abs(m.m20)*v.x+Math.Abs(m.m21)*v.y+Math.Abs(m.m22)*v.z);
        }
        void Gather(Vessel vessel,Matrix4x4 local,Vector3 delta,Vector3 centre){
            paths.Clear();
            foreach(var part in vessel.parts){
                if(!part)continue;
                var collider=part.collider;
                Vector3 at,half;
                if(collider && collider.enabled && !collider.isTrigger){
                    var bounds=collider.bounds;
                    at=local.MultiplyPoint3x4(bounds.center);half=LocalHalf(local,bounds.extents);
                }else {
                    at=local.MultiplyPoint3x4(part.transform.position);half=Vector3.one*.16f;
                }
                paths.Add(new Path{A=at-delta*.37f,B=at+delta*.63f,Half=half});
            }
            if(paths.Count==0)paths.Add(new Path{A=centre,B=centre+delta,Half=Vector3.one*.18f});
        }
        public void Sweep(List<Area> areas,CelestialBody earth,VegetationBridge.Site site,bool lite,bool placedOnly=false,GeologyScene geology=null){
            if(failed || areas.Count==0)return;
            try{
                var primary=FlightGlobals.ActiveVessel;
                if(!primary || primary.mainBody!=earth)return;
                float range=Range(lite);
                var eye=(Vector3)primary.CoM;
                var ksc=site.Enabled?site.Centre(earth):Vector3.zero;
                foreach(var v in FlightGlobals.VesselsLoaded){
                    if(!v || !v.loaded || v.packed || v.mainBody!=earth || v.heightFromTerrain>range+45)continue;
                    Vector3 position=(Vector3)v.CoM;
                    if((eye-position).sqrMagnitude>range*range)continue;
                    var delta=(Vector3)v.srf_velocity*Mathf.Min(Time.fixedDeltaTime,.1f);
                    float extent=Mathf.Min(range,v.vesselSize.magnitude+delta.magnitude+6);
                    foreach(var a in areas){
                        var local=a.Root.transform.worldToLocalMatrix;
                        var centre=local.MultiplyPoint3x4(position);
                        if(Mathf.Max(Mathf.Abs(centre.x),Mathf.Abs(centre.z))>a.G.Size*.5f+extent)continue;
                        var anchor=local.MultiplyPoint3x4(eye);
                        var siteLocal=site.Enabled?local.MultiplyPoint3x4(ksc):Vector3.zero;
                        bool check=site.Enabled && Mathf.Abs(siteLocal.y)<12000;
                        var direction=local.MultiplyVector(delta);
                        bool prepared=false;
                        var exclusions=new SurfaceExclusions(a.G,geology);
                        foreach(var cell in a.Canopy.Groups){
                            if(cell.Bounds.SqrDistance(centre)>(extent+34)*(extent+34))continue;
                            foreach(var tree in cell.Items){
                                if(!tree.Placed && (placedOnly || exclusions.Hides(tree.Centre)))continue;
                                float span=extent+tree.Local.m11*10;
                                if((tree.Centre-centre).sqrMagnitude>span*span || (tree.Centre-anchor).sqrMagnitude>range*range)continue;
                                if(cell.Broken!=null && cell.Broken.ContainsKey(tree.Centre))continue;
                                if(check && site.Excludes(siteLocal,tree.Centre,tree.Local.m11*(tree.Type==0?10:6)))continue;
                                if(!prepared){Gather(v,local,direction,centre);prepared=true;}
                                for(int j=0;j<paths.Count;j++){
                                    var path=paths[j];
                                    if(!Timber.Contact(tree,path.A,path.B,path.Half))continue;
                                    Vector3 push=Vector3.ProjectOnPlane(direction,Vector3.up);
                                    if(push.sqrMagnitude<.00001f)push=Vector3.ProjectOnPlane(tree.Centre-path.A,Vector3.up);
                                    if(push.sqrMagnitude<.00001f)push=tree.Local.MultiplyVector(Vector3.forward);
                                    var p=new Vector2(tree.Centre.x,tree.Centre.z);
                                    float length=Mathf.Max(1,tree.Local.m11*8);
                                    var end=p+new Vector2(push.x,push.z).normalized*length;
                                    float slope=Mathf.Atan2(a.G.H(end)-a.G.H(p),length)*Mathf.Rad2Deg;
                                    if(cell.Broken==null)cell.Broken=new Dictionary<Vector3,Timber>();
                                    cell.Broken.Add(tree.Centre,Timber.Snap(tree,Time.time,push,slope));
                                    break;
                                }
                            }
                        }
                    }
                }
            }catch(Exception e){failed=true;Debug.LogWarning("[ReCivil] Tree contacts disabled: "+e);}
        }
    }
}
