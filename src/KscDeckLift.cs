using System;
using System.Collections.Generic;
using UnityEngine;
using static ReCivil.KscDeckMath;

namespace ReCivil
{
    public sealed partial class KscDeckGuard
    {
        static KscDeckGuard instance;
        PSystemSetup.SpaceCenterFacility stock;
        Transform runwayRoot,level;
        float originalY,raisedY;
        int inspected=-1;
        bool pendingCache;

        // KSP keeps the parent across upgrades and instantiates a new Facility
        // underneath it. Moving the parent carries both spawn points, section
        // meshes, damage states, lights and the continuous wheel collider.
        static void BeforeSpawn(PSystemSetup.SpaceCenterFacility ___host){
            var guard=instance;
            if(!guard || ___host==null || ___host.facilityName!="Runway" ||
                HighLogic.LoadedScene==GameScenes.MAINMENU)return;
            try{
                if(guard.city && guard.supported && ___host.hostBody==guard.earth)
                    guard.PrepareRunway();
            }catch(Exception ex){Debug.LogWarning("[ReCivil] KSC runway spawn check skipped. "+ex.Message);}
        }

        void PrepareRunway(){
            var facility=PSystemSetup.Instance.GetSpaceCenterFacility("Runway");
            if(facility==null || facility.hostBody!=earth || facility.facilityPQS!=earth.pqsController)return;
            var root=facility.facilityTransform;
            if(!root || root.name!="Runway" || !root.IsChildOf(city.transform) || !root.parent)return;
            float units=root.parent.TransformVector(Vector3.up).magnitude;
            if(!(units>.01f && units<100))return;
            if(root!=runwayRoot){
                ReleaseRunway();
                runwayRoot=root;
                originalY=root.localPosition.y;
            }
            stock=facility;
            float target=Raised(originalY,units);
            var p=root.localPosition;
            bool moved=Math.Abs(p.y-target)>.0001f;
            if(moved){
                p.y=target;
                root.localPosition=p;
                Debug.Log("[ReCivil] Raised stock KSC runway 3 m");
            }
            raisedY=target;
            // Unity delays destruction until the end of the frame. During an
            // upgrade Find can still resolve the old, identically named child.
            var building=facility.upgradeableObject;
            var active=building?building.CurrentLevel?.facilityInstance:null;
            var model=active && active.transform.parent==root?active.transform:root.Find("Facility");
            bool rebuilt=!ReferenceEquals(level,model);
            if(moved || rebuilt)ResetSurvey();
            if(inspected==revision && !rebuilt && !moved){
                if(pendingCache)RefreshSpawnCache();
                return;
            }
            if(rebuilt){ReleaseBases();level=model;}
            if(model){
                foreach(var filter in model.GetComponentsInChildren<MeshFilter>(true))
                    Extend(filter,null,filter.sharedMesh);
                foreach(var solid in model.GetComponentsInChildren<MeshCollider>(true))
                    Extend(null,solid,solid.sharedMesh);
            }
            if(moved || rebuilt)Physics.SyncTransforms();
            RefreshSpawnCache();
            inspected=revision;
        }

        void RefreshSpawnCache(){
            if(!runwayRoot || stock?.spawnPoints==null || stock.facilityTransform!=runwayRoot ||
                !stock.hostBody)return;
            // The local lift is safe even from orbit. A remote world-space
            // position is too imprecise for a cached launch altitude.
            pendingCache=runwayRoot.position.sqrMagnitude>15000f*15000f;
            if(pendingCache)return;
            const string prefix="Facility/";
            foreach(var point in stock.spawnPoints){
                if(point==null || string.IsNullOrEmpty(point.spawnTransformURL))continue;
                string path=point.spawnTransformURL;
                var spawn=level && path.StartsWith(prefix,StringComparison.Ordinal)?
                    level.Find(path.Substring(prefix.Length)):runwayRoot.Find(path);
                if(!spawn){pendingCache=true;continue;}
                stock.hostBody.GetLatLonAlt(spawn.position,out point.latitude,out point.longitude,out point.altitude);
                point.latlonaltSet=true;
            }
        }

        // Each filter and collider gets a reference to a private copy. A
        // filter and collider on the same object can share that copy. Never
        // modify the prefab's mesh or add another overlapping contact surface.
        sealed class BaseMesh
        {
            internal Mesh Source,Copy;
            internal MeshFilter Filter;
            internal MeshCollider Collider;
        }
        readonly List<BaseMesh> bases=new List<BaseMesh>();

        void Extend(MeshFilter filter,MeshCollider solid,Mesh source){
            if(!source || !source.isReadable || source.bounds.size.z<300 || source.bounds.size.x<120)return;
            var tr=filter?filter.transform:solid.transform;
            if(Vector3.Dot(tr.up,runwayRoot.parent.up)<.99999f)return;
            foreach(var item in bases){
                if(item.Copy==source)return;
                if(solid && item.Filter && item.Filter.transform==tr && item.Source==source && !item.Collider){
                    item.Collider=solid;
                    solid.sharedMesh=item.Copy;
                    return;
                }
            }
            var vertices=source.vertices;
            if(!ExtendBase(vertices,source.bounds,tr.TransformVector(Vector3.up).magnitude))return;
            var copy=Instantiate(source);
            bases.Add(new BaseMesh{Source=source,Copy=copy,Filter=filter,Collider=solid});
            copy.vertices=vertices;
            copy.RecalculateBounds();
            if(filter)filter.sharedMesh=copy;
            else solid.sharedMesh=copy;
        }

        void ReleaseBases(){
            foreach(var item in bases){
                if(item.Filter && item.Filter.sharedMesh==item.Copy)item.Filter.sharedMesh=item.Source;
                if(item.Collider && item.Collider.sharedMesh==item.Copy)item.Collider.sharedMesh=item.Source;
                if(item.Copy)Destroy(item.Copy);
            }
            bases.Clear();
        }

        void ReleaseRunway(){
            ReleaseBases();
            if(runwayRoot){
                var p=runwayRoot.localPosition;
                if(Math.Abs(p.y-raisedY)<.0001f){
                    p.y=originalY;
                    runwayRoot.localPosition=p;
                    RefreshSpawnCache();
                }
            }
            stock=null;runwayRoot=level=null;inspected=-1;
        }
    }
}
