using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Globalization;
using UnityEngine;
using Debug=UnityEngine.Debug;
using Object=UnityEngine.Object;

[assembly: KSPAssembly("ReCivil", 1, 4)]
namespace ReCivil
{
    [KSPAddon(KSPAddon.Startup.Flight,false)]
    [DefaultExecutionOrder(31000)]
    public sealed partial class Flight:MonoBehaviour
    {
        sealed class Job {
            public Grid G;
            public int Sample,DeckSample;
            public Task<List<Feature>> Input;
            public Task<District> Build;
            public SiteUpload Pages;
            public void Release(){
                // A running worker has only managed buffers. Never touch its
                // queue until its Task publishes the completed district.
                if(Build!=null && Build.IsCompleted)Pages?.Dispose();
            }
            public Area Replace;
        }
        static string Folder=>Path.Combine(KSPUtil.ApplicationRootPath,"GameData","ReCivil","PluginData");
        readonly List<Area> areas=new List<Area>();
        readonly List<Job> jobs=new List<Job>();
        readonly Dictionary<int,float> failed=new Dictionary<int,float>();
        readonly Dictionary<int,Area> resident=new Dictionary<int,Area>();
        readonly Dictionary<int,Grid> pending=new Dictionary<int,Grid>();
        readonly List<TileChoice> choices=new List<TileChoice>();
        readonly List<int> stale=new List<int>();
        struct TileChoice : IComparable<TileChoice> {
            public int X,Y;
            public float Distance2;
            public bool Far;
            public int CompareTo(TileChoice other)=>Distance2.CompareTo(other.Distance2);
        }
        static int Key(int x,int y)=>y*Grid.N+x;
        static int Key(Grid g)=>Key(g.X,g.Y);
        readonly List<Grid> wanted=new List<Grid>();
        readonly HashSet<int> desired=new HashSet<int>();
        Material material,glass,leaf,fleet;
        AssetBundle bundle;
        Grove grove;
        readonly RoofLightsPool roofLights=new RoofLightsPool();
        readonly StreetLampPool streetLamps=new StreetLampPool();
        readonly TreeContacts treeContacts=new TreeContacts();
        MotorPool cars;
        WalkerPool pedestrians;
        readonly RoadContacts roadContacts=new RoadContacts();
        Wildlife wildlife;
        Flyways flyways;
        double flightLat,flightLon;
        readonly ViewCone view=new ViewCone();
        ReCamLink lens;
        bool traffic=true,direct=true,aimed,lite;
        VegetationBridge bridge;
        MirageLights cityLights;
        double coverageLat,coverageLon;
        Source source;
        Lazy<ClimateMap> climate;
        bool wilderness,insects;
        CelestialBody earth;
        Rect rect=new Rect(36,84,618,542);
        bool panel,show=true,roads=true,blocks=true,online=true,active,osm,hidden,showButton=true;
        int mode=1,buildingRange;
        Vector2 scroll;
        string status=Texts.T("Waiting for Sol Earth"),lastError="";
        float refresh,level=1,nightLight=-1,gain=-1;
        int plazaQuarter=-1,taipeiEvening=-2;
        Vector3 lightDirection;
        bool checkStream,towerFault;
        Task<int> roofsJob;
        Area roofsTarget;
        float nextRoofRequest;
        readonly Stopwatch sampleWatch=new Stopwatch();
        const string Preference="ReCivil-0.1-";
        int Read(string key,int fallback)=>PlayerPrefs.GetInt(Preference+key,fallback);
        // Editor starts can be registered immediately on a scene change.
        // Keep their surface settings in sync even when the panel stays open.
        void StoreNature(){
            PlayerPrefs.SetInt(Preference+"airfields",airVisible?1:0);
            PlayerPrefs.SetInt(Preference+"wilderness",wilderness?1:0);
            PlayerPrefs.SetInt(Preference+"insects",insects?1:0);
            PlayerPrefs.SetInt(LaunchSettings.RunwayContactKey,airDeck?1:0);
            PlayerPrefs.SetInt(Preference+"taxiContact",taxiDeck?1:0);
            PlayerPrefs.SetInt(Preference+"vegetation",mode);
        }
        void Save() {
            SavePanel();SaveGeology();StoreNature();
            PlayerPrefs.SetInt(Preference+"online",online?1:0);
            PlayerPrefs.SetInt(Preference+"enabled",show?1:0);PlayerPrefs.SetInt(Preference+"roads",roads?1:0);
            PlayerPrefs.SetInt(Preference+"buildings",blocks?1:0);PlayerPrefs.SetInt(Preference+"button",showButton?1:0);
            PlayerPrefs.SetInt(Preference+"traffic",traffic?1:0);PlayerPrefs.SetInt(Preference+"camera",direct?1:0);
            PlayerPrefs.SetInt(Preference+"buildingRange",buildingRange);
            PlayerPrefs.SetInt(Preference+"lite",lite?1:0);
            PlayerPrefs.SetFloat(Preference+"light",level);PlayerPrefs.Save();
        }
        void Start() {
            bool sol=GameDatabase.Instance.GetConfigNodes("Sol_Configuration").Any(n=>n.HasValue("SystemScale"));
            if(!sol) {Debug.Log("[ReCivil] Sol_Configuration absent, idle");enabled=false;return;}
            earth=FlightGlobals.GetBodyByName("Earth");
            if(!earth || Math.Abs(earth.Radius-Grid.R)>2000) {
                Debug.Log("[ReCivil] Only full-scale Sol Earth is supported. No scenery loaded.");enabled=false;return;
            }
            try {
                mode=Read("vegetation",1)==0?0:1;online=Read("online",1)==1;show=Read("enabled",1)==1;
                roads=Read("roads",1)==1;blocks=Read("buildings",1)==1;showButton=Read("button",1)==1;
                traffic=Read("traffic",1)==1;direct=Read("camera",1)==1;
                lite=Read("lite",0)==1;
                lens=new ReCamLink();
                buildingRange=BuildingRange.Setting(Read("buildingRange",0));
                if(buildingRange==0)buildingRange=BuildingRange.Default;
                level=Mathf.Clamp(PlayerPrefs.GetFloat(Preference+"light",1),0,3);
                osm=AssemblyLoader.loadedAssemblies.Any(a=>a.name=="OSMRoads");
                LoadPanel();StartFields();
                wilderness=Read("wilderness",1)!=0;
                insects=Read("insects",1)!=0;
                var climateFile=Path.Combine(Folder,"climate.rcc");
                climate=new Lazy<ClimateMap>(()=>File.Exists(climateFile)?new ClimateMap(climateFile):null);
                source=new Source(Folder){CapacityMiB=cap,Online=online,EnableRoofs=satellite && imagery};
                LoadSites();
                bundle=AssetBundle.LoadFromFile(Path.Combine(Folder,DesktopBundle.Name));
                if(!bundle)throw new InvalidDataException("Missing "+DesktopBundle.Name);
                var shaders=bundle.LoadAllAssets<Shader>();
                var shader=shaders.First(s=>s.name=="ReCivil/City");
                if(!shader.isSupported)throw new InvalidDataException("Unsupported shader");
                material=new Material(shader){enableInstancing=SystemInfo.supportsInstancing,hideFlags=HideFlags.HideAndDontSave};
                glass=new Material(shaders.First(s=>s.name=="ReCivil/Glass")){hideFlags=HideFlags.HideAndDontSave};
                leaf=new Material(shaders.First(s=>s.name=="ReCivil/Foliage")){enableInstancing=SystemInfo.supportsInstancing,hideFlags=HideFlags.HideAndDontSave};
                fleet=new Material(shaders.First(s=>s.name=="ReCivil/Transport")){enableInstancing=SystemInfo.supportsInstancing,hideFlags=HideFlags.HideAndDontSave};
                if(material.GetTag("ReCivilShader",false)!="City" || fleet.GetTag("ReCivilShader",false)!="Fleet")throw new InvalidDataException("Unexpected shader fallback");
                foreach(var texture in bundle.LoadAllAssets<Texture2D>()){
                    string slot="_"+texture.name;
                    if(material.HasProperty(slot))material.SetTexture(slot,texture);
                    if(glass.HasProperty(slot))glass.SetTexture(slot,texture);
                    if(leaf.HasProperty(slot))leaf.SetTexture(slot,texture);
                    if(fleet.HasProperty(slot))fleet.SetTexture(slot,texture);
                }
                snow=new AtmoSnow();
                falls=new AtmoFalls(shaders.First(s=>s.name=="ReCivil/Cascade"));
                StartGeology(shaders.FirstOrDefault(s=>s.name=="ReCivil/Geology"));
                try{wall.Load(Folder);}catch(Exception ex){wallFault=true;Debug.LogWarning("[ReCivil] Wall: "+ex.Message);}
                destruction=new Destruction(shaders.First(s=>s.name=="ReCivil/Dust"),material,earth,areas);
                scene=new SceneReader();
                cloudMirror=new SkyHistory(shaders.First(s=>s.name=="ReCivil/SkyHistory"),material,glass);
                mirror=new StreetProbe(shaders.First(s=>s.name=="ReCivil/Probe"),material,glass);
                grove=new Grove(leaf);cars=new MotorPool(fleet);pedestrians=new WalkerPool(fleet);
                wildlife=new Wildlife(fleet);flyways=new Flyways(fleet);
                if(fields!=null)fields.Damage=destruction;
                spaceports.Damage=destruction;starbase.Damage=destruction;
                destruction.Disturbance=(point,total)=>{if(animals)wildlife.Disturb(point,total);};
                bridge=new VegetationBridge();
                GameEvents.onHideUI.Add(Hide);GameEvents.onShowUI.Add(Unhide);
                if(AssemblyLoader.loadedAssemblies.Any(a=>string.Equals(a.name,"Mirage",StringComparison.OrdinalIgnoreCase))
                    && SystemInfo.SupportsTextureFormat(TextureFormat.R8)){
                    cityLights=new MirageLights();
                    Debug.Log("[ReCivil] Mirage found, providing building coverage for compatible night shaders.");
                }
                StartToolbar();
                PositionApi.Bind(this);
                armory=new ArmoryBridge(ArmoryActive,ArmoryTrace,ArmoryBlast,ArmoryNuclearBlast);
                Debug.Log("[ReCivil] Sol Earth ready | Alt+Y | OSMRoads="+osm+" | network="+online+" | mode="+mode);
            } catch(Exception e) {Debug.LogError("[ReCivil] Could not start: "+e);enabled=false;}
        }
        void Hide(){hidden=true;LeaveLaunchSites();}
        void Unhide(){hidden=false;}
        void OnDisable(){solids.Clear();treeContacts.ClearSolids();siteValidation.Cancel();LeaveLaunchSites();starbase.ReleaseSupport();ClosePosition();RangeLock(false);cityLights?.Clear();if(destruction!=null)destruction.Burns.Enabled=false;}
        void OnDestroy() {
            treeContacts.ClearSolids();
            ClearJobs();
            armory?.Dispose();
            PositionApi.Unbind(this);
            cityLights?.Dispose();
            solids.Clear();
            StopToolbar();
            GameEvents.onHideUI.Remove(Hide);GameEvents.onShowUI.Remove(Unhide);
            fields?.Dispose();starbase.Dispose();flyways?.Dispose();wildlife?.Dispose();
            source?.Dispose();falls?.Dispose();scene?.Dispose();geology?.Dispose();wall.Dispose();spaceports.Dispose();
            cloudMirror?.Dispose();mirror?.Dispose();destruction?.Dispose();
            foreach(var a in areas)a.Dispose();
            roofLights.Dispose();
            streetLamps.Dispose();
            grove?.Dispose();if(material)Object.Destroy(material);
            pedestrians?.Dispose();cars?.Dispose();if(leaf)Object.Destroy(leaf);
            if(fleet)Object.Destroy(fleet);
            if(glass)Object.Destroy(glass);
            if(bundle)bundle.Unload(true);
        }
        void Remove(int i) {
            Area a=areas[i];resident.Remove(Key(a.G));areas.RemoveAt(i);if(a.HasPlatform)platforms.Remove(a);treeContacts.Detach(a);solids.Detach(a);destruction.Detach(a);a.Dispose();
        }
        Destruction destruction;
        readonly GreatWallScene wall=new GreatWallScene();
        readonly SpaceportScene spaceports=new SpaceportScene();
        bool wallFault,padFault;
        AtmoFalls falls;
        AtmoSnow snow;
        SceneReader scene;
        StreetProbe mirror;
        SkyHistory cloudMirror;
        Area originArea;
        Vector3 localProbe;
        int reflectedState,facilityProbeStamp,facilityRevision=-1;
        readonly List<StreetProbe.FacilityPage> reflectedFacilities=new List<StreetProbe.FacilityPage>();
        Vector3 facilityEye;
        float nextFacilityScan;
        bool reflecting;
        void Reflect(bool render,float night){
            if(!reflections || lite || !render || areas.Count==0 || !active){
                if(reflecting){mirror.Stop();reflectedFacilities.Clear();reflecting=false;originArea=null;}
                return;
            }
            try{
                reflecting=true;
                if(originArea!=areas[0]){
                    if(mirror.Busy)mirror.Stop();
                    originArea=areas[0];reflectedState=-1;nextFacilityScan=0;
                }
                var t=originArea.Root.transform;
                var frame=t.worldToLocalMatrix;
                float now=Time.unscaledTime;
                if(!mirror.Due(now,night,gain,destruction.MeshRevision))return;
                Vector3 offset=t.InverseTransformPoint(view.Focus);
                float ground=originArea.G.H(new Vector2(offset.x,offset.z));
                offset.y=Mathf.Clamp(offset.y,ground+34,ground+240);
                int stamp=unchecked((blocks?1:0)+destruction.MeshRevision*2);
                foreach(var a in areas)if(!a.G.Distant)stamp=unchecked(stamp*31+a.G.X*16384+a.G.Y);
                // Snapshot one set of transforms for all six faces. A distant
                // facility requires one group test only, at most twice a second
                // while stationary. No registry scan during cooldown or capture.
                if(!mirror.Busy && (facilityRevision!=destruction.MeshRevision || now>=nextFacilityScan || (offset-facilityEye).sqrMagnitude>140*140)){
                    facilityEye=offset;nextFacilityScan=now+.5f;facilityRevision=destruction.MeshRevision;
                    facilityProbeStamp=destruction.GatherFacilities(reflectedFacilities,frame,offset);
                }
                stamp=unchecked(stamp*31+facilityProbeStamp);
                bool changed=stamp!=reflectedState || (offset-localProbe).sqrMagnitude>140*140;
                if(!mirror.Begin(offset,night,now,changed))return;
                if(!mirror.Busy){localProbe=offset;reflectedState=stamp;}
                foreach(var a in areas)if(!a.G.Distant)a.Reflect(mirror,t.InverseTransformPoint(a.Root.transform.position));
                foreach(var page in reflectedFacilities)mirror.AddFacility(page);
                mirror.End(now);
            }catch(Exception e){reflections=false;Debug.LogWarning("[ReCivil] Probe disabled: "+e.Message);}
        }
        readonly BuildingContacts solids=new BuildingContacts();
        void FixedUpdate(){
            UpdateTreeSolids();
            if(!FlightDriver.Pause && starbase.SupportRequested){
                try{starbase.Physics(earth,transfer.Busy);}
                catch(Exception ex){
                    starbase.ReleaseSupport();
                    Debug.LogWarning("[ReCivil] Rail support released: "+ex.Message);
                }
            }
            bool relocating=transfer.Busy;
            if(relocating){
                // Do not use the departure district or its swept contacts at the destination.
                bool placing=!transfer.Landing;
                if(placing && solids.Count>0)solids.Clear();
                transfer.Physics(MoveAllowed);
                if(placing)return;
            }
            if(!active || TimeWarp.CurrentRate>4 || destruction==null){
                if(solids.Count>0)solids.Clear();
                return;
            }
            if(FlightDriver.Pause)return;
            destruction.Quality=damageQuality;
            // Native contact is a separate, explicit choice. The visual
            // damage sweep stays active even with physical response enabled.
            solids.Damage=damage && !mapSleeping && !MapView.MapIsEnabled && !relocating;
            if(!solidBuildings){
                if(solids.Count>0)solids.Clear();
            }else{
                try{solids.Tick(destruction,FlightGlobals.ActiveVessel,blocks,lite,mapSleeping || MapView.MapIsEnabled?earth:null);}
                catch(Exception ex){
                    StoreContacts(ContactOptions.Flags & ~ContactOptions.Buildings);lastError=ex.Message;
                    Debug.LogError("[ReCivil] Building contacts disabled: "+ex);
                }
            }
            // On return the first LateUpdate must restore district frames before any sweep.
            // The final relocation step can clear Busy before the old velocity
            // has expired. Exclude that whole step from every damage sweep.
            if(mapSleeping || MapView.MapIsEnabled || relocating || !damage)return;
            if(FloraVisible)treeContacts.Sweep(areas,earth,bridge.Ksc,lite,mode==0,geology);
            if(animals){wildlife.Sweep(areas,earth);flyways?.SweepBirds(earth);}
            if(roads && traffic)roadContacts.Sweep(areas,earth,walk,lite);
            destruction.Ordinary=blocks;destruction.RoadsEnabled=roads;
            try{destruction.Sweep(areas,earth,lite);}
            catch(Exception ex){damage=false;lastError=ex.Message;Debug.LogError("[ReCivil] Damage paused: "+ex);}
        }
        void ClearJobs(){
            foreach(var job in jobs)job.Release();
            jobs.Clear();
        }
        void Reload(){
            for(int i=areas.Count-1;i>=0;i--)Remove(i);
            ClearJobs();failed.Clear();wanted.Clear();desired.Clear();pending.Clear();lastError="";refresh=0;
        }
        void Update() {
            bool cabin=PositionApi.CabinActive;
            if(cabin && ShowingPosition)HidePosition();
            PositionTick();
            if(!navigation.UsesDirectory || !ShowingPosition || !Application.isFocused || !material)LeaveLaunchSites();
            if(rangeLocked && (!panel || hidden || (page!=0 && page<6) || languages || MapView.MapIsEnabled || !Application.isFocused))RangeLock(false);
            bool map=MapView.MapIsEnabled;
            if(!map)UpdateStreaming();
            if(!cabin && !placeTyping && !deskTyping && Application.isFocused &&
               (Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt)) && Input.GetKeyDown(KeyCode.Y) &&
               !InputLockManager.IsLocked(ControlTypes.KEYBOARDINPUT)){
                if(panel)SetPanel(false);else OpenBrowser();
            }
            TickSiteEditor();
            var v=FlightGlobals.ActiveVessel;
            bool flight=show && v && v.mainBody==earth && earth.pqsController && FlightGlobals.ready;
            bool contacts=solidBuildings;
            if((!map || contacts || airDeck) && bridge.Tick(earth,show && FlightGlobals.ready))Reload();
            if(map || !flight || !ContactOptions.SolidTrees)treeContacts.ClearSolids();
            if(!map && mapSleeping)refresh=0;
            bool focused=flight && lens.Aiming && direct && !MapView.MapIsEnabled;
            destruction.Burns.Enabled=flight && damage && !map && !mapSleeping;
            if(focused!=aimed){refresh=0;aimed=focused;}
            active=flight && (focused || (Math.Abs(v.latitude)<84.9 && v.altitude<24000 && v.heightFromTerrain<14000));
            bool localScene=active && !MapView.MapIsEnabled;
            double centreLat=localScene?(focused?lens.Lat:v.latitude):0;
            double centreLon=localScene?(focused?lens.Lon:v.longitude):0;
            flightLat=centreLat;flightLon=centreLon;
            try{
                // A remote camera or map view must not remove physical ground under the craft.
                // KSP reports -1 when ground height is unavailable, including
                // packed orbits. Keep the low-flight ceiling even on a ray miss.
                bool localDeck=airDeck && flight && Math.Abs(v.latitude)<85 && v.altitude<24000 && v.heightFromTerrain<14000;
                // Keep the airport resident through a map round trip. Never
                // use the hidden camera's (0, 0) sentinel for a local scan.
                bool followVessel=localDeck || !localScene && active;
                fields?.Tick(earth,material,followVessel?v.latitude:centreLat,followVessel?v.longitude:centreLon,
                    (active || localDeck) && airVisible,lite,localDeck,taxiDeck,bridge.Ksc,DetailFraction,localScene,contacts);
            }catch(Exception ex){
                fields?.Dispose();airVisible=false;lastError=ex.Message;
                Debug.LogWarning("[ReCivil] Airfields suspended: "+ex.Message);
            }
            // Suspend only scenery while the local flight remains eligible.
            // Airfield wheel surfaces and active Starbase support stay independent.
            bool park=map && active && material;
            if(!padFault)try{
                if(park)spaceports.Park(contacts && !solids.Paused && TimeWarp.CurrentRate<=4?earth:null);
                else spaceports.Tick(earth,material,centreLat,centreLon,localScene,lite,bridge.Ksc,airVisible,DetailFraction);
            }
            catch(Exception ex){padFault=true;spaceports.Dispose();lastError=ex.Message;Debug.LogWarning("[ReCivil] Launch pads suspended: "+ex.Message);}
            if(!wallFault)try{
                if(park)wall.Park();
                else wall.Tick(earth,material,centreLat,centreLon,localScene,lite,DetailFraction);
            }
            catch(Exception ex){wallFault=true;wall.Dispose();lastError=ex.Message;Debug.LogWarning("[ReCivil] Wall suspended: "+ex.Message);}
            if(!towerFault)try{starbase.Tick(earth,material,centreLat,centreLon,localScene,lite,park && !contacts);}
            catch(Exception ex){
                towerFault=true;starbase.Dispose();lastError=ex.Message;
                Debug.LogWarning("[ReCivil] Tower suspended: "+ex.Message);
            }
            try {
                if(!active) {
                    if(map && mapSleeping){
                        if(areas.Count==0 && jobs.Count==0)return;
                        cityLights?.Clear();
                    }
                    for(int i=areas.Count-1;i>=0;i--)Remove(i);
                    ClearJobs();wanted.Clear();desired.Clear();pending.Clear();refresh=0;
                    status=show?Texts.T("Awaiting low flight · Sol Earth"):Texts.T("Paused");
                } else if(!MapView.MapIsEnabled) {
                    double lat=focused?lens.Lat:v.latitude,lon=focused?lens.Lon:(v.longitude%360+540)%360-180;
                    if(Time.realtimeSinceStartup>=refresh) {
                        Select(lat,lon);checkStream=true;refresh=Time.realtimeSinceStartup+(focused?.28f:.6f);
                    }
                    if(checkStream || jobs.Count>0)Stream();
                    StreamRoofs();
                    var sun=Planetarium.fetch.Sun;
                    lightDirection=(Vector3)(sun.position-earth.position).normalized;
                    float dot=Vector3.Dot((Vector3)earth.GetSurfaceNVector(lat,lon),lightDirection);
                    float night=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.09f,-.11f,dot));
                    if(Mathf.Abs(nightLight-night)>.0005f){
                        nightLight=night;
                        material.SetFloat("_Night",night);glass.SetFloat("_Night",night);
                        leaf.SetFloat("_Night",night);fleet.SetFloat("_Night",night);
                    }
                    double utc=Planetarium.GetUniversalTime();
                    int evening=Landmark.TaipeiEvening(utc);
                    if(taipeiEvening!=evening){
                        material.SetVector("_TaipeiGlow",Landmark.TaipeiTint(evening));
                        taipeiEvening=evening;
                    }
                    int quarter=Landmark.PlazaQuarter(utc);
                    if(quarter!=plazaQuarter){
                        material.SetFloat("_PlazaQuarter",quarter);
                        plazaQuarter=quarter;
                    }
                    if(gain!=level){gain=level;material.SetFloat("_Intensity",level);}
                    status=jobs.Count>0?Texts.T("Generating blocks"):Texts.T("Low-altitude cities on");
                }
            } catch(Exception e) {
                Debug.LogError("[ReCivil] Pausing scenery: "+e);show=false;lastError=e.Message;
            }
        }
        void LateUpdate() {
            if(!material)return;
            bool map=MapView.MapIsEnabled;
            if(map && !mapSleeping)flyways?.ClearBirds();
            SyncPanelLayout(map);
            if(map){MapFrame();return;}
            bool waking=mapSleeping;
            if(waking){
                solids.ForgetWindow();
                foreach(var area in areas)area.Rebase(earth);
            }
            mapSleeping=false;
            bool render=FlightCamera.fetch!=null;
            var v=FlightGlobals.ActiveVessel;
            if(render)lens.Read(earth,view,direct && show && v && v.mainBody==earth && FlightGlobals.ready && v.altitude<60000,FlightCamera.fetch.transform);
            scene.Tick(earth,view,render?FlightCamera.fetch.mainCamera:null,active && render && recognise);
            float light=Mathf.Max(0,nightLight);
            snow.Tick(earth,active && render && areas.Count!=0,material,leaf);
            falls.Draw(earth,view,active && render && waterfalls,lite,light);
            geology?.Draw(earth,view,active && render,lite || modelDetail<48,light);
            cityLights?.Tick(areas,active && render && show,blocks,coverageLat,coverageLon);
            if(!active){
                cloudMirror.Tick(null,Quaternion.identity,false,light);
                Reflect(false,light);return;
            }
            // The first flush after rebase can commit a queued ground ignition.
            if(waking)destruction.Burns.Enabled=damage;
            if(!FlightDriver.Pause && !transfer.Busy){
                try{destruction.Flush(lite);}
                catch(Exception ex){bdaDamage=false;Debug.LogError("[ReCivil] Weapon damage paused: "+ex);}
            }
            destruction.Animate(FlightDriver.Pause?0:Time.deltaTime,light);
            bool moving=render && roads && traffic && SystemInfo.supportsInstancing && TimeWarp.CurrentRate<=4 && view.Near(view.Focus,1450);
            cars.Clear();pedestrians.Clear();
            int parkedBudget=lite?64:200;
            foreach(var a in areas){
                if(!waking)a.Rebase(earth);
                a.Visible(render,roads,blocks,view,lite,DetailFraction);
                a.TrafficActive=a.WalkingActive=false;
                if(!moving || a.G.Distant)continue;
                var tr=a.Root.transform;
                var local=tr.InverseTransformPoint(view.Focus);
                if(Mathf.Max(Mathf.Abs(local.x),Mathf.Abs(local.z))>a.G.Size*.5f+1100 ||
                    Mathf.Abs(local.y-a.G.H(new Vector2(local.x,local.z)))>1100)continue;
                float dt=FlightDriver.Pause?0:Time.deltaTime;
                a.TrafficActive=true;
                var world=tr.localToWorldMatrix;
                cars.Submit(a.Flow,dt,world,local,view);
                if(a.ParkedCars!=null && parkedBudget>0){
                    foreach(var car in a.ParkedCars){
                        float d=(local-car.Position).sqrMagnitude;
                        if(d>980*980 || !view.Contains(world.MultiplyPoint3x4(car.Position),3.5f))continue;
                        cars.Pose(car,world,d<195*195);
                        if(--parkedBudget==0)break;
                    }
                }
                if(walk && a.Walkers!=null && Mathf.Max(Mathf.Abs(local.x),Mathf.Abs(local.z))<a.G.Size*.5f+300 &&
                    Mathf.Abs(local.y-a.G.H(new Vector2(local.x,local.z)))<300){
                    a.WalkingActive=true;
                    pedestrians.Submit(a.Walkers,dt,tr.localToWorldMatrix,local,view);
                }
            }
            if(render && blocks)roofLights.Draw(areas,material,view,lite,DetailFraction);
            if(render && roads)streetLamps.Draw(areas,material,view,lite,DetailFraction);
            if(render)destruction.Burns.Draw(view,light);
            // The cloud panorama and the street cube use the same tangent
            // frame even if the local cube had to stop after a device error.
            if(render && areas.Count>0 && !lite && reflections)
                mirror.SetFrame(areas[0].Root.transform.worldToLocalMatrix);
            cloudMirror.Tick(render?FlightCamera.fetch.mainCamera:null,areas.Count==0?Quaternion.identity:areas[0].Root.transform.rotation,
                render && reflections && !lite && areas.Count!=0,light);
            Reflect(render,light);
            if(moving){cars.Finish();if(walk)pedestrians.Finish();}
            if(render && animals){
                wildlife.Draw(areas,view,lite,FlightDriver.Pause?0:Time.deltaTime,light,bridge.Ksc,earth);
                flyways?.Draw(earth,view,lite,flightLat,flightLon,v);
            }else flyways?.ClearBirds();
            if(render && (mode>0 || savedSites.Count>0 || previewSite!=null))grove.Draw(areas,view,lite,lightDirection,bridge.Ksc,earth,mode==0,DetailFraction,insects,geology);
        }
        Grid Candidate(int x,int y,bool far=false){
            x=(x%Grid.N+Grid.N)%Grid.N;
            int k=Key(x,y);
            if(resident.TryGetValue(k,out var area) && (!area.G.Distant || far))return area.G;
            if(pending.TryGetValue(k,out var old) && old.Distant==far)return old;
            return pending[k]=NewGrid(x,y,far);
        }
        Grid NewGrid(int x,int y,bool far=false){
            var grid=new Grid(x,y){Historic=classic,Imagery=imagery,Complexity=complexity,Distant=far,
                ForestBackdrop=mode>0 && wilderness,Parking=!far,ModelDirectory=far?null:Path.Combine(Folder,"Models")};
            grid.Sites=SitesFor(grid);
            bridge.Ksc.Protect(grid);
            Gardens.Collect(grid,airVisible && fields!=null);
            fields?.Protect(grid,airVisible?null:enabledAirports);
            Starbase.Reserve(grid,starbaseVab);
            SpaceportScene.ProtectTraffic(grid);
            if(!padFault)SpaceportScene.Protect(grid,enabledPads,airVisible);
            if(!wallFault)wall.Protect(grid);
            return grid;
        }
        // Fetch imagery independently so a slow orthophoto never delays the first city mesh.
        // Replace the live district only when the enhanced mesh is ready for display.
        void StreamRoofs(){
            if(roofsJob!=null){
                if(!roofsJob.IsCompleted || jobs.Count>=2)return;
                var target=roofsTarget;
                var task=roofsJob;
                roofsJob=null;
                roofsTarget=null;
                if(task.IsFaulted){
                    lastError=task.Exception.GetBaseException().Message;
                    nextRoofRequest=Time.realtimeSinceStartup+5;
                }else if(task.Result>0 && satellite && imagery && areas.Contains(target) && InWanted(target.G)){
                    var grid=NewGrid(target.G.X,target.G.Y);
                    var data=source;
                    jobs.Add(new Job{G=grid,Replace=target,Input=Task.Run(()=>data.Read(grid,false))});
                }
            }
            if(!online || !source.Online || !satellite || !imagery || source.Prefetching || Time.realtimeSinceStartup<nextRoofRequest)return;
            foreach(var g in wanted){
                if(g.Distant || g.SatelliteChecked || !resident.TryGetValue(Key(g),out var owner) || owner.G!=g)continue;
                roofsTarget=owner;
                g.SatelliteChecked=true;
                var data=source;
                roofsJob=Task.Run(()=>data.DownloadRoofs(g));
                nextRoofRequest=Time.realtimeSinceStartup+2;
                break;
            }
        }
        void Select(double lat,double lon) {
            double cameraLat=lat,cameraLon=lon;
            var cam=FlightCamera.fetch!=null?FlightCamera.fetch.mainCamera:null;
            if(cam) {
                Vector3d p=cam.transform.position;
                double a=earth.GetLatitude(p),b=earth.GetLongitude(p);
                if(Math.Abs(a)<84.9 && Math.Abs(b)<=360){
                    cameraLat=a;cameraLon=(b%360+540)%360-180;
                    if(!aimed){lat=cameraLat;lon=cameraLon;}
                }
            }
            if(!(Math.Abs(lat)<=84.9 && Math.Abs(lon)<=360))return;
            coverageLat=lat;coverageLon=lon;
            var region=new BuildingRange(lat,lon,buildingRange);
            var cameraRegion=aimed?new BuildingRange(cameraLat,cameraLon,buildingRange):region;
            double cx=Grid.TileX(lon),cy=Grid.TileY(lat);
            int u=(int)cx,v=(int)cy;
            double side=2*Math.PI*Grid.R/Grid.N*Math.Cos(lat*Grid.Rad);
            double detail=Math.Max(1500,Math.Min(5100,side*2.7));
            var origin=(Vector3)earth.GetWorldSurfacePosition(lat,lon,(aimed?lens.Altitude:earth.TerrainAltitude(lat,lon,true))+220);
            var up=earth.GetSurfaceNVector(lat,lon);
            var north=(Vector3)(earth.GetSurfaceNVector(lat+.001,lon)-up).normalized;
            var east=Vector3.Cross((Vector3)up,north).normalized;
            // Determine the sign from the body's longitude convention.
            if(Vector3.Dot(east,(Vector3)(earth.GetSurfaceNVector(lat,lon+.001)-up))<0)east=-east;
            pending.Clear();
            foreach(var g in wanted)if(!resident.ContainsKey(Key(g)))pending[Key(g)]=g;
            foreach(var j in jobs)pending[Key(j.G)]=j.G;
            wanted.Clear();desired.Clear();choices.Clear();
            float now=Time.realtimeSinceStartup;
            for(int j=-region.Reach;j<=region.Reach;j++)for(int i=-region.Reach;i<=region.Reach;i++) {
                if(!region.Includes(u+i,v+j,false))continue;
                int x=(u+i+Grid.N)%Grid.N,y=v+j,k=Key(x,y);
                double dx=(u+i+.5-cx)*side,dz=(cy-y-.5)*side;
                float d2=(float)(dx*dx+dz*dz);
                bool far=region.Radius>0 && d2>detail*detail && (Math.Abs(i)>1 || Math.Abs(j)>1);
                if(far && ((failed.TryGetValue(k,out var retry) && retry>now) ||
                    (failed.TryGetValue(~k,out var empty) && empty>now)))continue;
                // Clip only new work. Existing districts survive camera turns.
                if(far && !view.Contains(origin+east*(float)dx+north*(float)dz,(float)side*.8f+950+Mathf.Sqrt(d2)*.034f))continue;
                if(!far && aimed && (i!=0 || j!=0) && view.Zoom>1.6f &&
                    !view.Contains((Vector3)earth.GetWorldSurfacePosition(Grid.Latitude(y+.5),(x+.5)*360/Grid.N-180,lens.Altitude+100),(float)side*.73f+350))continue;
                choices.Add(new TileChoice{X=x,Y=y,Distance2=d2,Far=far});
            }
            choices.Sort();
            // A 25 km circle at high latitude can span tens of thousands of tiles.
            // Build height buffers only for the next batch and reuse queued work.
            int budget=18;
            foreach(var item in choices){
                int k=Key(item.X,item.Y);
                if(item.Far && !resident.ContainsKey(k) && --budget<0 && !InFlight(k))continue;
                if(desired.Add(k))wanted.Add(Candidate(item.X,item.Y,item.Far));
            }
            if(wanted.Count==0)return;
            var centre=wanted[0];
            if(recognise && scene.Valid && Math.Abs(scene.Lat)<84.9 && Math.Abs(scene.Lon)<=180) {
                var extra=Candidate((int)Grid.TileX(scene.Lon),(int)Grid.TileY(scene.Lat));
                if(desired.Add(Key(extra)))wanted.Insert(1,extra);
                else {
                    int index=wanted.FindIndex(g=>g.Id==extra.Id);
                    if(index>=1){wanted.RemoveAt(index);wanted.Insert(1,extra);}
                }
            }
            int landmarkLimit=wanted.Count+4;
            foreach(var l in lens.Targets) {
                // Distant landmarks can be seen earlier than standard streets.
                if(wanted.Count>=landmarkLimit)break;
                if(Math.Abs(l.Lat-lat)>.093 || centre.Local(l.Lat,l.Lon).sqrMagnitude>8500*8500)continue;
                if(aimed && !view.Contains((Vector3)earth.GetWorldSurfacePosition(l.Lat,l.Lon,lens.Altitude+l.Height*.5),l.Radius+l.Height*.5f+125))continue;
                int x=((int)Grid.TileX(l.Lon)+Grid.N)%Grid.N,y=(int)Grid.TileY(l.Lat);
                if(region.Radius>0 && !region.Includes(x,y,false))continue;
                if(desired.Add(Key(x,y)))wanted.Add(Candidate(x,y,region.Radius>0 && centre.Local(l.Lat,l.Lon).sqrMagnitude>detail*detail));
            }
            // The frustum only limits new work. Never evict nearby districts
            // just because a zoom lens turned away, or a tile boundary crossed.
            for(int i=areas.Count-1;i>=0;i--){
                var g=areas[i].G;
                if(!desired.Contains(Key(g)) && !region.Includes(g.X,g.Y,true) &&
                    !cameraRegion.Includes(g.X,g.Y,true))Remove(i);
            }
            if(failed.Count>160){
                stale.Clear();
                foreach(var e in failed)if(e.Value<=now)stale.Add(e.Key);
                foreach(var k in stale)failed.Remove(k);
            }
        }
        void Failed(Job j,Exception e) {
            failed[Key(j.G)]=Time.realtimeSinceStartup+65;
            if(e==null)return;
            lastError=j.G.Id+" "+e.GetBaseException().Message;
            Debug.LogWarning("[ReCivil] Tile "+lastError);
        }
        bool InFlight(int key){
            foreach(var j in jobs)if(Key(j.G)==key)return true;
            return false;
        }
        bool InWanted(Grid g)=>desired.Contains(Key(g));
        // A protected-area boundary or a track is often the only feature in
        // a rural vector tile. Neither describes the ground below the route.
        static bool CorridorBackground(Grid g,List<Feature> map){
            if(g.Cover!=null || g.Ortho!=null)return false;
            foreach(var feature in map){
                if(feature.Layer=="landcover" || feature.Layer=="landuse" || feature.Layer=="building")return false;
                if(feature.Layer!="park" && feature.Layer!="transportation" && feature.Layer!="water")return false;
            }
            return true;
        }
        void Request(Grid g,Area replace){
            bool live=online && source.Online;var data=source;
            g.SparseHabitat=lite;
            bool corridor=wilderness && !g.Distant && mode>0 && MigrationRoute.Covers(g.Lat,g.Lon,g.Size);
            bool promote=replace!=null && replace.G.Distant && !g.Distant;
            bool siteOnly=promote && replace.Buildings==0 && (replace.G.Sites!=null || replace.Landmarks>0);
            bool fill=wilderness && !g.Distant && (replace==null || corridor || promote) && mode>0;
            if(g.Distant && g.ForestBackdrop){
                var canopyData=climate;
                jobs.Add(new Job{G=g,Input=Task.Run(()=>{
                    List<Feature> map;
                    try{map=data.Read(g,live);}
                    catch(IOException){map=null;}
                    catch(System.Net.WebException ex) when(ex.Status!=System.Net.WebExceptionStatus.RequestCanceled){map=null;}
                    if(g.Cover==null){
                        // Reuse satellite-derived cover independently of the
                        // vector service. Missing cover never seeds a forest.
                        try{
                            g.DensityWindow=canopyData.Value?.TreeCover.Value?.ForTile(g.X,g.Y,Grid.N)??default;
                        }catch(IOException){}
                        catch(InvalidDataException){}
                        if(map==null && g.DensityWindow.Codes!=null)map=new List<Feature>();
                    }
                    return map;
                })});
                return;
            }
            if(!fill){
                jobs.Add(new Job{G=g,Replace=replace,Input=Task.Run(()=>data.Read(g,live))});
                return;
            }
            var lookup=climate;
            jobs.Add(new Job{G=g,Replace=replace,Input=Task.Run(async ()=>{
                List<Feature> map;
                try{map=data.Read(g,live);}
                catch(System.Net.WebException ex) when(ex.Status!=System.Net.WebExceptionStatus.RequestCanceled){map=null;}
                catch(System.IO.IOException){map=null;}
                // Source can also return an empty local-site fallback on a failed read.
                // A missing replacement must leave the existing distant area in place.
                if(promote && !corridor && (map==null || map.Count==0))return siteOnly?map:null;
                if(map!=null && map.Count>0){
                    if(!corridor){
                        if(RuralForest.Background(g,map))await RuralForest.TryFill(g,lookup).ConfigureAwait(false);
                        return map;
                    }
                    if(!CorridorBackground(g,map))return map;
                }
                var code=lookup.Value?.Zone(g.X,g.Y)??0;
                if(code==0 || code==30)return map;
                // Reserve the centers of known towns even outside the offline map coverage.
                // This is deliberately approximate, not an urban boundary database.
                var book=await PlaceBook.Offline.Value.ConfigureAwait(false);
                if(!Habitats.Rural(g,book))return map;
                g.Climate=code;
                g.TreeCover=lookup.Value.TreeCover;
                return map??new List<Feature>();
            })});
        }
        void Stream() {
            checkStream=false;
            // Let a visible low-detail tile start alongside close scenery.
            // Both sides can borrow the other slot when no work is waiting.
            bool hasFar=false,hasNear=false;
            foreach(var job in jobs){hasFar|=job.G.Distant;hasNear|=!job.G.Distant;}
            QueueTiles(!hasFar,!hasNear);
            QueueTiles(true,true);
            AdvanceTiles();
        }
        void QueueTiles(bool far,bool near){
            foreach(var g in wanted){
                if(jobs.Count>=2)break;
                if(g.Distant?!far:!near)continue;
                int key=Key(g);
                if(resident.TryGetValue(key,out var loaded) && (!loaded.G.Distant || g.Distant))continue;
                if(InFlight(key))continue;
                if(failed.TryGetValue(key,out var t) && t>Time.realtimeSinceStartup)continue;
                if(g.Distant && failed.TryGetValue(~key,out var empty) && empty>Time.realtimeSinceStartup)continue;
                Request(g,loaded);
                if(g.Distant)far=false;else near=false;
            }
        }
        void AdvanceTiles(){
            var timer=sampleWatch;timer.Restart();
            for(int i=jobs.Count-1;i>=0;i--) {
                Job j=jobs[i];
                if(!j.Input.IsCompleted)continue;
                if(!InWanted(j.G)){j.Release();jobs.RemoveAt(i);continue;}
                if(j.Input.IsFaulted || j.Input.IsCanceled || j.Input.Result==null){
                    Failed(j,j.Input.Exception);
                    if(j.Replace!=null || j.G.Sites==null && j.G.Beds==null){jobs.RemoveAt(i);continue;}
                    j.Input=Task.FromResult(new List<Feature>());
                }
                if(j.Build!=null) {
                    if(!j.Build.IsCompleted)continue;
                    if(j.Build.IsFaulted){Failed(j,j.Build.Exception);jobs.RemoveAt(i);continue;}
                    // Preserve traffic, fallen trees and physical contacts when all proposals
                    // were excluded. The original district already contains every building.
                    if(j.Replace!=null && (!areas.Contains(j.Replace) || (!j.Replace.G.Distant &&
                        (!j.G.SatelliteChecked || j.Build.Result.StreamedBuildings==0)))){
                        j.Release();jobs.RemoveAt(i);continue;
                    }
                    var result=j.Build.Result;
                    if(j.G.Distant && result.Count==0 && result.Special==0 && result.Backdrop==null && j.G.Sites==null){
                        // Suppress repeated empty ocean builds, without blocking a near request.
                        failed[~Key(j.G)]=Time.realtimeSinceStartup+300;
                        j.Release();jobs.RemoveAt(i);
                        continue;
                    }
                    try {
                        if(j.Pages!=null && !j.Pages.Advance(timer))continue;
                    }catch(Exception e){
                        j.Release();jobs.RemoveAt(i);Failed(j,e);continue;
                    }
                    jobs.RemoveAt(i);
                    try {
                        Area a=new Area(result,material,glass,earth,j.Pages);
                        if(j.Replace!=null){
                            destruction.Handoff(j.Replace,a);
                            Remove(areas.IndexOf(j.Replace));
                            refresh=0;
                        }
                        areas.Add(a);if(a.HasPlatform)platforms.Add(a);resident[Key(a.G)]=a;destruction.Attach(a);treeContacts.Restore(a);
                        if(!string.IsNullOrEmpty(j.Build.Result.SiteError))siteNote=j.Build.Result.SiteError;
                        Debug.Log("[ReCivil] "+a.G.Id+" buildings="+a.Buildings+" roads="+a.Routes+" landmarks="+a.Landmarks+" trees="+a.Canopy.Count);
                    } catch(Exception e){Failed(j,e);}
                    finally{j.Release();}
                    return;
                }
                // PQS and Unity Physics must only run on the main thread. Bound their time per frame.
                try {
                    var decks=j.G.DeckDatums;
                    if(decks!=null){
                        while(j.DeckSample<decks.Count && timer.Elapsed.TotalMilliseconds<1.65){
                            var probe=decks[j.DeckSample++];
                            probe.SetHeight(earth.TerrainAltitude(probe.Lat,probe.Lon,true),earth.Radius);
                        }
                        if(j.DeckSample<decks.Count)continue;
                    }
                    int total=j.G.Distant?BuildingRange.CoarseCount:j.G.Heights.Length;
                    while(j.Sample<total && timer.Elapsed.TotalMilliseconds<1.65){
                        Sample(j.G,j.G.Distant?BuildingRange.CoarseIndex(j.Sample):j.Sample);
                        j.Sample++;
                    }
                    var stock=bridge.Ksc;
                    bool instanceLamps=material && material.enableInstancing && SystemInfo.supportsInstancing;
                    if(j.Sample==total)j.Build=Task.Run(()=>{
                        if(j.G.Distant)BuildingRange.Interpolate(j.G.Heights);
                        var d=new District(j.G){InstanceLamps=instanceLamps};
                        d.Build(stock.Clip(j.G,j.Input.Result));
                        j.Pages=SiteUpload.Prepare(d);
                        return d;
                    });
                }catch(Exception e){Failed(j,e);jobs.RemoveAt(i);}
            }
        }
        void Sample(Grid g,int n) {
            int x=n%(Grid.Steps+1),z=n/(Grid.Steps+1);
            double dx=x/(double)Grid.Steps-.5,dz=z/(double)Grid.Steps-.5;
            double lat=Grid.Latitude(g.Y+.5-dz),lon=g.Lon+dx*360/Grid.N;
            double h=earth.TerrainAltitude(lat,lon,true);
            if(double.IsNaN(h) || Math.Abs(h)>30000)throw new InvalidDataException("Invalid PQS height");
            if(!g.Distant){
                Vector3 origin=(Vector3)earth.GetWorldSurfacePosition(lat,lon,h+90);
                Vector3 up=(Vector3)earth.GetSurfaceNVector(lat,lon);
                if(origin.sqrMagnitude<3200*3200 && Physics.Raycast(origin,-up,out var hit,185,1<<15,QueryTriggerInteraction.Ignore) && !hit.collider.GetComponent<BuildingSurface>())
                    h+=90-hit.distance;
            }
            g.Heights[n]=(float)(Math.Max(0,h)-(dx*dx+dz*dz)*g.Size*g.Size/(2*earth.Radius));
        }
        // Unity starts GUILayout before entering OnGUI, even for an empty
        // callback. Change its mode outside GUI events and only on transitions.
        bool panelLayout=true,layoutReady;
        void SyncPanelLayout(bool map){
            bool next=panel && !hidden && !map;
            if(next==panelLayout)return;
            useGUILayout=next;
            panelLayout=next;
            layoutReady=false;
        }
        void OnGUI() {
            if(!panelLayout)return;
            if(!panel || hidden || !enabled || !material || MapView.MapIsEnabled || (page>=6 && !Application.isFocused)){
                layoutReady=false;return;
            }
            // A toolbar callback or map switch can arrive after LateUpdate.
            // Never reopen a window in the middle of an old layout pass.
            if(Event.current.type==EventType.Layout){
                ApplyNavigation();layoutReady=true;
            }else if(!layoutReady)return;
            rect=GUILayout.Window(GetInstanceID(),rect,Window,"ReCivil   /   Sol Earth   ·   Alt + Y",GUILayout.Width(Mathf.Min(navigation.Width,Screen.width)),GUILayout.Height(Mathf.Min(navigation.Height,Screen.height)));
            rect.x=Mathf.Clamp(rect.x,0,Mathf.Max(0,Screen.width-rect.width));
            rect.y=Mathf.Clamp(rect.y,0,Mathf.Max(0,Screen.height-rect.height));
            if(page>=6 && Event.current.type==EventType.Repaint)
                RangeLock(ShowingPosition && Application.isFocused && (deskTyping || placeTyping || rect.Contains(Event.current.mousePosition)));
        }
    }
}
