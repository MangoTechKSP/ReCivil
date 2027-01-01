using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Upgradeables;
using UnityEngine;
using static ReCivil.KscDeckMath;

namespace ReCivil
{
    // One persistent survey per active KSC. All measurements and Unity calls
    // run here on the main thread. The height hooks read immutable snapshots.
    [KSPAddon(KSPAddon.Startup.MainMenu,true)]
    public sealed partial class KscDeckGuard : MonoBehaviour
    {
        const string Owner="ReCivil.KscDeckGuard";
        static volatile Snapshot current;
        static int revision;
        int seen=-1,tries,missingChecks;
        PQS surveyedSphere;
        float nextLookup;
        float next,nextPartial;
        Harmony hooks;
        CelestialBody earth;
        PQSCity city;
        bool supported;
        static void ResetSurvey(){
            current=null;
            unchecked{revision++;}
        }

        sealed class Snapshot
        {
            internal readonly CelestialBody Body;
            internal readonly PQS Sphere;
            internal readonly PQSCity Site;
            internal readonly Vector3 Radial;
            internal readonly double Offset;
            internal readonly float Angle;
            internal readonly Survey Data;
            internal Snapshot(CelestialBody body,PQSCity city,Survey survey){
                Body=body;Sphere=body.pqsController;Site=city;
                Radial=city.repositionRadial;Offset=city.repositionRadiusOffset;
                Angle=city.reorientFinalAngle;Data=survey;
            }
            internal bool Matches(CelestialBody body,PQSCity city){
                return Body==body && Site==city && city && Sphere==body.pqsController &&
                    (Radial-city.repositionRadial).sqrMagnitude<.25f &&
                    Math.Abs(Offset-city.repositionRadiusOffset)<.02 &&
                    Math.Abs(Angle-city.reorientFinalAngle)<.005f;
            }
        }

        internal static bool TryGetFootprints(CelestialBody body,double latitude,double longitude,
            out Grid.Clearance runway,out Grid.Clearance pad){
            runway=pad=default;
            var snapshot=current;
            return body && snapshot!=null && snapshot.Matches(body,snapshot.Site) &&
                Math.Abs(latitude)<=90 && Math.Abs(longitude)<=360 &&
                snapshot.Data.Footprints(body.GetRelSurfaceNVector(latitude,longitude),out runway,out pad);
        }

        void Awake(){
            instance=this;
            DontDestroyOnLoad(gameObject);
            GameEvents.onLevelWasLoaded.Add(Loaded);
            GameEvents.OnKSCFacilityUpgrading.Add(Changed);
            GameEvents.OnKSCFacilityUpgraded.Add(Changed);
            GameEvents.OnKSCStructureCollapsing.Add(Damaged);
            GameEvents.OnKSCStructureCollapsed.Add(Damaged);
            GameEvents.OnKSCStructureRepaired.Add(Damaged);
        }
        void OnDestroy(){
            if(instance==this)instance=null;
            GameEvents.onLevelWasLoaded.Remove(Loaded);
            GameEvents.OnKSCFacilityUpgrading.Remove(Changed);
            GameEvents.OnKSCFacilityUpgraded.Remove(Changed);
            GameEvents.OnKSCStructureCollapsing.Remove(Damaged);
            GameEvents.OnKSCStructureCollapsed.Remove(Damaged);
            GameEvents.OnKSCStructureRepaired.Remove(Damaged);
            ResetSurvey();
            if(hooks!=null)hooks.UnpatchAll(Owner);
            ReleaseRunway();
        }
        void Loaded(GameScenes scene){
            if(scene==GameScenes.MAINMENU){
                ReleaseRunway();
                ResetSurvey();earth=null;city=null;supported=false;
            }
            tries=0;next=nextPartial=0;
            // FlightDriver can request a spawn before the first polling tick.
            if(scene==GameScenes.SPACECENTER || scene==GameScenes.FLIGHT || scene==GameScenes.EDITOR)
                Refresh(scene);
        }
        static void Changed(UpgradeableFacility facility,int level)=>ResetSurvey();
        static void Damaged(DestructibleBuilding building)=>ResetSurvey();
        static void Moved(bool __result){if(__result)ResetSurvey();}

        void Install(){
            hooks=new Harmony(Owner);
            try{
                var spawn=AccessTools.Method(typeof(PSystemSetup.SpaceCenterFacility.SpawnPoint),"GetSpawnPointTransform");
                if(spawn!=null)hooks.Patch(spawn,prefix:new HarmonyMethod(typeof(KscDeckGuard),nameof(BeforeSpawn)));
            }catch(Exception ex){Debug.LogWarning("[ReCivil] KSC runway spawn notification unavailable. "+ex.Message);}
            try{
                var switcher=AccessTools.TypeByName("regexKSP.KSCSwitcher");
                var move=switcher==null?null:AccessTools.Method(switcher,"SetSite",new[]{typeof(ConfigNode)});
                if(move!=null && move.IsStatic && move.ReturnType==typeof(bool))
                    hooks.Patch(move,postfix:new HarmonyMethod(typeof(KscDeckGuard),nameof(Moved)));
            }catch(Exception ex){Debug.LogWarning("[ReCivil] KSC switch notification unavailable. "+ex.Message);}
            try{
                var height=AccessTools.Method(typeof(PQS),"Mod_OnVertexBuildHeight",
                    new[]{typeof(PQS.VertexBuildData),typeof(bool)});
                if(height!=null)hooks.Patch(height,postfix:new HarmonyMethod(typeof(KscDeckGuard),nameof(AfterHeight)));
            }catch(Exception ex){Debug.LogWarning("[ReCivil] KSC scalar height guard unavailable. "+ex.Message);}
            InstallBatch(hooks);
        }

        // PQSCity.Orientate passes overrideQuadBuildCheck=true. Such layout
        // queries must keep their original datum, independent of this guard.
        static void AfterHeight(PQS __instance,PQS.VertexBuildData __0,bool __1){
            var s=current;
            if(s==null || __1 || !ReferenceEquals(s.Sphere,__instance) || __instance.isBuildingMaps)return;
            __0.vertHeight=s.Data.Limit(__0.directionFromCenter,__0.vertHeight);
        }

        void Update(){
            if(Time.unscaledTime<next && seen==revision)return;
            next=Time.unscaledTime+.55f;
            var scene=HighLogic.LoadedScene;
            if(scene!=GameScenes.SPACECENTER && scene!=GameScenes.FLIGHT &&
                scene!=GameScenes.TRACKSTATION && scene!=GameScenes.EDITOR)return;
            Refresh(scene);
        }

        void Refresh(GameScenes scene){
            if(seen!=revision){seen=revision;tries=missingChecks=0;nextLookup=0;}
            try{
                if(!earth){
                    if(FlightGlobals.Bodies==null || GameDatabase.Instance==null)return;
                    earth=FlightGlobals.GetBodyByName("Earth");
                    if(!earth)return;
                    supported=Math.Abs(earth.Radius-Grid.R)<2000 &&
                        GameDatabase.Instance.GetConfigNodes("Sol_Configuration").Any(n=>n.HasValue("SystemScale"));
                }
                if(!supported || !earth.pqsController || PSystemSetup.Instance==null)return;
                if(hooks==null)Install();
                if(!city || city.sphere!=earth.pqsController){
                    if(surveyedSphere!=earth.pqsController){
                        surveyedSphere=earth.pqsController;missingChecks=0;nextLookup=0;
                    }
                    if(Time.unscaledTime<nextLookup)return;
                    var root=earth.pqsController.transform.Find("KSC");
                    city=root?root.GetComponent<PQSCity>():null;
                    if(!city)city=earth.pqsController.GetComponentsInChildren<PQSCity>(true)
                        .FirstOrDefault(c=>c.name=="KSC");
                }
                if(!city || city.sphere!=earth.pqsController){
                    current=null;
                    if(++missingChecks>=5)nextLookup=Time.unscaledTime+12;
                    return;
                }
                missingChecks=0;nextLookup=0;
                PrepareRunway();
                if(scene==GameScenes.EDITOR)return;
                var old=current;
                if(old!=null){
                    if(!old.Matches(earth,city)){ResetSurvey();return;}
                    if(old.Data.Runway.Valid && old.Data.Pad.Valid)return;
                    if(Time.unscaledTime<nextPartial)return;
                    nextPartial=Time.unscaledTime+20;
                }
                // A site switch may need a few frames before its solids become
                // active. Never use a remote floating-origin frame as a tape.
                if(!city.gameObject.activeInHierarchy || city.transform.position.sqrMagnitude>15000f*15000f)return;
                if(!SpaceCenter.Instance || SpaceCenter.Instance.cb!=earth)return;
                if((SpaceCenter.Instance.transform.position-city.transform.position).sqrMagnitude>25)return;
                if(old!=null){Measure();return;}
                if(tries>=5){next=Time.unscaledTime+12;tries=0;return;}
                tries++;
                Measure();
            }catch(Exception ex){
                current=null;next=Time.unscaledTime+30;
                Debug.LogWarning("[ReCivil] KSC survey skipped. "+ex.Message);
            }
        }

        void Measure(){
            var pos=(Vector3d)city.transform.position;
            double lat=earth.GetLatitude(pos),lon=earth.GetLongitude(pos);
            if(!(Math.Abs(lat)<89.98 && Math.Abs(lon)<=360))return;
            var up=earth.GetRelSurfaceNVector(lat,lon);
            var east=earth.GetRelSurfaceNVector(0,lon+90);
            var north=Vector3d.Cross(east,up).normalized;
            var nominal=(Vector3d)city.repositionRadial;
            if(nominal.sqrMagnitude<.1 || (nominal.normalized-up).magnitude*earth.Radius>6)return;
            var localUp=earth.GetSurfaceNVector(lat,lon);
            var localEast=earth.GetSurfaceNVector(0,lon+90);
            var localNorth=Vector3d.Cross(localEast,localUp).normalized;
            var relative=pos-earth.position;
            double plane=Dot(relative,localUp);
            if(!(Math.Abs(plane-earth.Radius)<6000))return;
            if(city.repositionToSphere && !city.repositionToSphereSurface &&
                Math.Abs(plane-earth.Radius-city.repositionRadiusOffset)>3)return;
            var runway=MeasureDeck(true,plane,localUp,localEast,localNorth);
            var pad=MeasureDeck(false,plane,localUp,localEast,localNorth);
            if(!runway.Valid && !pad.Valid)return;
            if(runway.Valid && pad.Valid && (runway.Centre-pad.Centre).sqrMagnitude<100*100)return;
            // Protect a valid runway immediately even while the pad loads.
            if(tries<5 && !runway.Valid)return;
            var data=new Survey(runway,pad,up,east,north,earth.Radius);
            nextPartial=Time.unscaledTime+(pad.Valid?20:2);
            current=new Snapshot(earth,city,data);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "[ReCivil] Measured KSC {0:F6},{1:F6} runway {2:F1} x {3:F1} m, pad {4:F1} x {5:F1} m",
                lat,lon,2*runway.HalfLength,2*runway.HalfWidth,2*pad.HalfLength,2*pad.HalfWidth));
        }

        struct Solid {
            internal Collider Collider;
            internal Bounds Bounds;
        }

        // Scope probes to the stock facility hierarchy. Never take the first
        // world hit, which could be the terrain burying the deck or a vessel.
        Deck MeasureDeck(bool runway,double plane,Vector3d up,Vector3d east,Vector3d north){
            string label=runway?"Runway":"LaunchPad";
            var facility=PSystemSetup.Instance.GetSpaceCenterFacility(label);
            if(facility==null || facility.hostBody!=earth || facility.facilityPQS!=earth.pqsController ||
                !facility.facilityTransform || facility.spawnPoints==null)return default;
            var root=facility.facilityTransform;
            if(root!=city.transform && !root.IsChildOf(city.transform))return default;
            Transform spawn=null;
            foreach(var sp in facility.spawnPoints){
                if(sp==null || string.IsNullOrEmpty(sp.spawnTransformURL))continue;
                var point=root.Find(sp.spawnTransformURL);
                if(!point || !point.gameObject.activeInHierarchy)continue;
                if(spawn==null || string.Equals(sp.name,label,StringComparison.OrdinalIgnoreCase))spawn=point;
            }
            if(!spawn)return default;
            Vector2 Horizontal(Vector3d d)=>new Vector2((float)Dot(d,east),(float)Dot(d,north));
            var relative=(Vector3d)(spawn.position-city.transform.position);
            var origin=Horizontal(relative);
            if(!(origin.sqrMagnitude<3300*3300 && Math.Abs(Dot(relative,up))<100))return default;
            var heading=Horizontal(spawn.forward);
            if(heading.sqrMagnitude<.8f)heading=Horizontal(spawn.right);
            if(heading.sqrMagnitude<.8f)return default;
            heading.Normalize();
            var solids=new List<Solid>();
            foreach(var c in root.GetComponentsInChildren<Collider>(false)){
                if(!c || !c.enabled || c.isTrigger || c.attachedRigidbody ||
                    !(c is MeshCollider || c is BoxCollider))continue;
                bool owned=false;
                for(var t=c.transform;t && t!=city.transform;t=t.parent){
                    if(t.name.Replace(" ","").Replace("_","").Replace("-","")
                        .IndexOf(label,StringComparison.OrdinalIgnoreCase)>=0){owned=true;break;}
                }
                if(!owned)continue;
                var bounds=c.bounds;
                if(bounds.size.sqrMagnitude<4 || bounds.size.sqrMagnitude>3700*3700)continue;
                solids.Add(new Solid{Collider=c,Bounds=bounds});
                if(solids.Count>192)return default;
            }
            if(solids.Count==0)return default;
            var start=spawn.position;
            bool Sample(Vector2 p,out double h){
                var ray=new Ray(start+(Vector3)(east*p.x+north*p.y+up*6),-(Vector3)up);
                h=double.NegativeInfinity;
                foreach(var solid in solids){
                    if(!solid.Bounds.IntersectRay(ray,out float bound) || bound>38)continue;
                    if(!solid.Collider.Raycast(ray,out RaycastHit hit,38) || Dot(hit.normal,up)<.997)continue;
                    double z=6-hit.distance;
                    if(z>h)h=z;
                }
                return h>double.NegativeInfinity;
            }
            double at=plane+Dot(relative,up);
            if(!runway)return KscDeckMath.Pad(Sample,origin,heading,at);
            var strip=KscDeckMath.Runway(Sample,origin,heading,at);
            if(strip.Valid)return strip;
            foreach(var solid in solids){
                if(!(solid.Collider is MeshCollider mesh) || !mesh.sharedMesh ||
                    !mesh.sharedMesh.isReadable || mesh.sharedMesh.bounds.size.z<2200 ||
                    (mesh.name!="runway_lev1_v2" && mesh.name!="runway_collider"))continue;
                var tr=mesh.transform;
                if(Dot(tr.up,up)<.99999 ||
                    !Crown(mesh.sharedMesh.vertices,mesh.sharedMesh.bounds.max.y,out var crown))continue;
                var point=tr.InverseTransformPoint(start);
                if(Math.Abs(point.x-crown.center.x)>10 || Math.Abs(point.z-crown.center.z)>crown.extents.z ||
                    Math.Abs(point.y-crown.max.y)>2)continue;
                var centre=tr.TransformPoint(new Vector3(crown.center.x,crown.min.y,crown.center.z))-city.transform.position;
                var along=Horizontal(tr.TransformVector(Vector3.forward*crown.extents.z));
                var across=Horizontal(tr.TransformVector(Vector3.right*crown.extents.x));
                return new Deck{Centre=Horizontal(centre),Along=along.normalized,HalfLength=along.magnitude,
                    HalfWidth=across.magnitude,Plane=plane+Dot(centre,up)};
            }
            return default;
        }
    }
}
