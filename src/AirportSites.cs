using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ReCivil {
    // Never convert favorites or previous single-runway settings into consent
    // to register an entire airport. The new selection starts empty.
    internal static class LaunchSettings {
        internal const string Prefix="ReCivil-0.1-",Starbase="StarbaseEast";
        internal static HashSet<string> Read(string key){
            return new HashSet<string>(PlayerPrefs.GetString(Prefix+key,"")
                .Split(new[]{','},StringSplitOptions.RemoveEmptyEntries),StringComparer.Ordinal);
        }
        internal static HashSet<string> Airports()=>Read("allRunways.v2");
        internal static HashSet<string> Pads()=>Read("padStarts.v2");
        internal static HashSet<string> Aprons()=>Read("apronStarts.v2");
        // Older builds saved the disabled default alongside explicit choices.
        // Start with solid runways on upgrade and save subsequent choices here.
        internal const string RunwayContactKey=Prefix+"runwayContact.v2";
        internal static bool RunwayContact=>PlayerPrefs.GetInt(RunwayContactKey,1)!=0;
        internal static int Revision{get;private set;}
        internal static void Invalidate(){Revision++;}
        internal static void Save(HashSet<string> values,string key){
            PlayerPrefs.SetString(Prefix+key,string.Join(",",values.OrderBy(x=>x,StringComparer.Ordinal)));
            PlayerPrefs.Save();
            if(key=="allRunways.v2" || key=="padStarts.v2" || key=="apronStarts.v2")Invalidate();
        }
    }

    [KSPAddon(KSPAddon.Startup.EveryScene,false)]
    public sealed partial class AirportSites : MonoBehaviour {
        const string Pref=LaunchSettings.Prefix;
        static string PadKey(RocketPad pad)=>pad.Id==LaunchSettings.Starbase?"ReCivil Starbase East":"ReCivil VAB "+pad.Id;
        static readonly HashSet<string> rejected=new HashSet<string>(StringComparer.Ordinal);
        static readonly Dictionary<string,string> padIssues=new Dictionary<string,string>(StringComparer.Ordinal);
        internal static bool Unavailable(string id)=>rejected.Contains(id);
        internal static string Issue(string id){
            if(!Unavailable(id))return null;
            return padIssues.TryGetValue(id,out var reason)?reason:"launch.unsafe";
        }
        static readonly Dictionary<string,string> registered=new Dictionary<string,string>();
        static readonly Dictionary<string,LaunchSite> owned=new Dictionary<string,LaunchSite>();
        static bool DeckEnabled=>LaunchSettings.RunwayContact &&
            PlayerPrefs.GetInt(Pref+"airfields",1)!=0 && PlayerPrefs.GetInt(Pref+"enabled",1)!=0;
        static bool TaxiEnabled=>DeckEnabled && PlayerPrefs.GetInt(Pref+"taxiContact",0)!=0;
        static string Signature(string choice)=>choice+(DeckEnabled?"|deck":"|terrain");
        internal static string DataFolder=>Path.Combine(KSPUtil.ApplicationRootPath,"GameData","ReCivil","PluginData");
        static bool Supported=>HighLogic.LoadedSceneIsEditor || HighLogic.LoadedScene==GameScenes.SPACECENTER ||
            HighLogic.LoadedScene==GameScenes.TRACKSTATION || HighLogic.LoadedSceneIsFlight;
        // Mirage can use a coarse height tile during on-rails warp. Keep
        // existing sites and removals live. Retry probes when full sampling resumes.
        static bool CoarseTerrain=>TimeWarp.CurrentRate>1f && TimeWarp.WarpMode==TimeWarp.Modes.HIGH;
        bool waitingForTerrain;
        IEnumerator Start(){
            DeskLayout(false);
            if(!Supported)yield break;
            if(!HighLogic.LoadedSceneIsFlight)InstallDesk();
            int seen=-1;
            while(Supported){
                if((seen!=LaunchSettings.Revision || waitingForTerrain && !CoarseTerrain) &&
                   PSystemSetup.Instance!=null && FlightGlobals.Bodies!=null){
                    var earth=FlightGlobals.GetBodyByName("Earth");
                    if(earth && earth.pqsController){
                        if(Math.Abs(earth.Radius-Grid.R)>2000 ||
                           !GameDatabase.Instance.GetConfigNodes("Sol_Configuration").Any(n=>n.HasValue("SystemScale")))yield break;
                        seen=LaunchSettings.Revision;waitingForTerrain=false;
                        yield return Reconcile(PSystemSetup.Instance,earth,seen);
                    }
                }
                yield return null;
            }
        }
        IEnumerator Reconcile(PSystemSetup setup,CelestialBody earth,int revision){
            rejected.Clear();padIssues.Clear();
            var wanted=new Dictionary<string,string>(StringComparer.Ordinal);
            var selectedPads=LaunchSettings.Pads();
            foreach(var pad in RocketPad.All)
                if(selectedPads.Contains(pad.Id))wanted[PadKey(pad)]="";
            var enabled=LaunchSettings.Airports();
            var aprons=LaunchSettings.Aprons();
            List<DepartureStart> starts;
            Airfields layout=null;
            try{
                IEnumerable<Runway> catalog=Array.Empty<Runway>();
                if(enabled.Count!=0){
                    if(TaxiEnabled && aprons.Overlaps(enabled)){layout=new Airfields(DataFolder);catalog=layout.Rows;}
                    else catalog=Runway.Read(Path.Combine(DataFolder,"airports.tsv"));
                }
                starts=DepartureStart.Selected(catalog,enabled,aprons,TaxiEnabled);
                foreach(var item in starts)wanted.Add(item.Key,Signature(item.Key));
            }catch(Exception e){
                layout?.Dispose();layout=null;starts=new List<DepartureStart>();
                foreach(var code in enabled)rejected.Add(code);
                Debug.LogWarning("[ReCivil] Cannot read departure data: "+e.Message);
            }
            using(layout){
            foreach(string key in owned.Keys.ToArray()){
                var site=owned[key];
                if(setup.GetLaunchSite(key)==site){
                    if(wanted.TryGetValue(key,out string desired) && site.pqsCity && site.Body==earth &&
                        registered.TryGetValue(key,out var previous) && previous==desired){
                        wanted.Remove(key);
                        continue;
                    }
                    setup.RemoveLaunchSite(key);
                }
                if(site.pqsCity && site.pqsCity.gameObject.name==key)Destroy(site.pqsCity.gameObject);
                owned.Remove(key);registered.Remove(key);
            }
            foreach(var pad in RocketPad.All){
                string key=PadKey(pad);
                if(!wanted.Remove(key))continue;
                if(CoarseTerrain){waitingForTerrain=true;yield break;}
                if(setup.GetLaunchSite(key)==null){
                    try{RegisterPad(setup,earth,key,pad);}
                    catch(Exception e){Debug.LogWarning("[ReCivil] Unable to register "+key+": "+e.Message);}
                }
                else padIssues[pad.Id]="launch.conflict";
                if(!owned.ContainsKey(key))rejected.Add(pad.Id);
            }
            // A deck fit now surveys the full width and centre gaps. Keep
            // roughly the same number of terrain queries per frame.
            int batch=0,limit=DeckEnabled?3:12;
            foreach(var item in starts){
                if(revision!=LaunchSettings.Revision)yield break;
                if(!wanted.TryGetValue(item.Key,out string signature))continue;
                // A long registration batch can cross a warp transition.
                if(CoarseTerrain){waitingForTerrain=true;yield break;}
                int side=0;
                try{
                    if(setup.GetLaunchSite(item.Key)==null && (!item.Apron || layout!=null && layout.Terminal(item.Strip,out side)))
                        Register(setup,earth,item.Strip,item.Key,item.Reverse,signature,side);
                }catch(Exception e){Debug.LogWarning("[ReCivil] Unable to register "+item.Key+": "+e.Message);}
                if(!owned.ContainsKey(item.Key))rejected.Add(item.Strip.Code);
                if(++batch%limit==0)yield return null;
            }
            }
        }
        static void RegisterPad(PSystemSetup setup,CelestialBody earth,string key,RocketPad pad){
            // These are independent terrain starts. No flight-scene mesh is
            // required to keep the craft supported when the editor launches it.
            double lat=pad.Lat,lon=pad.Lon;
            if(!(Math.Abs(lat)<89 && Math.Abs(lon)<=180 && pad.Heading>=0 && pad.Heading<360))return;
            double terrain=earth.TerrainAltitude(lat,lon,true);
            if(!(terrain>.05 && terrain<15000)){
                padIssues[pad.Id]="launch.ground";return;
            }
            double scale=111195*Math.Cos(lat*Math.PI/180);
            for(int i=0;i<8;i++){
                double a=Math.PI*i/4;
                double edge=earth.TerrainAltitude(lat+Math.Sin(a)*16/111195,Runway.Delta(lon+Math.Cos(a)*16/scale),true);
                if(!(edge>0)){padIssues[pad.Id]="launch.ground";return;}
                if(Math.Abs(edge-terrain)>.8){padIssues[pad.Id]="launch.slope";return;}
            }
            Create(setup,earth,key,lat,lon,terrain,pad.Heading,EditorFacility.VAB,"LaunchPad","");
        }
        static void Register(PSystemSetup setup,CelestialBody earth,Runway r,string key,bool reverse,string choice,int apronSide){
            double lat,lon,heading;
            if(apronSide==0){r.Spawn(reverse,out lat,out lon);heading=r.Bearing(reverse);}
            else heading=r.ApronSpawn(apronSide,out lat,out lon);
            double terrain=earth.TerrainAltitude(lat,lon,true);
            if(!(terrain>=-5 && terrain<15000))return;
            bool useDeck=DeckEnabled;
            // Without a runway collider, sea level cannot support a wheeled start.
            if(!useDeck && terrain<=0)return;
            var datum=useDeck?Airfields.Datum(earth,r):new Runway.Profile(terrain);
            double deck=useDeck?r.DeckAltitude(earth.Radius,datum,lat,lon):datum.Height;
            if(deck-terrain>3 || deck<terrain)return;
            // Sydney 07/25 can pass the centre check beside a steep terrain spike.
            // Probe the immediate wheel area only for the matching physical strip.
            bool crossStrip=useDeck && apronSide==0 && r.Code=="YSSY" && (r.Low=="07" || r.High=="07") &&
                AirfieldArt.LayoutFor(r.Code,r.Low,r.High,(float)r.Length,r.Width,r.LowOffset,r.HighOffset,r.Concrete)==AirfieldArt.Layout.Sydney;
            if(apronSide!=0 || crossStrip){
                if(apronSide!=0 && !TaxiEnabled)return;
                double radius=crossStrip?4:12;
                for(int i=0;i<8;i++){
                    double a=i*Math.PI/4;
                    double edgeLat=lat+Math.Sin(a)*radius/111195;
                    double edgeLon=Runway.Delta(lon+Math.Cos(a)*radius/(111195*Math.Cos(lat*Math.PI/180)));
                    double h=earth.TerrainAltitude(edgeLat,edgeLon,true);
                    double edgeDeck=r.DeckAltitude(earth.Radius,datum,edgeLat,edgeLon);
                    // Apply the same sample bounds as Runway.Fit. Only aprons limit the gap below the ring.
                    if(!(h<=edgeDeck && (crossStrip?Runway.ValidTerrain(h):h>=edgeDeck-3)))return;
                }
            }
            Create(setup,earth,key,lat,lon,deck,heading,EditorFacility.SPH,"Runway",choice);
        }
        static void Create(PSystemSetup setup,CelestialBody earth,string key,double lat,double lon,double deck,
                           double heading,EditorFacility facility,string label,string choice){
            var pqs=earth.pqsController;
            var root=new GameObject(key);
            try{
                root.transform.SetParent(pqs.transform,false);
                Vector3 up=earth.GetSurfaceNVector(lat,lon);
                Vector3 east=earth.GetSurfaceNVector(0,lon+90);
                var rotation=Quaternion.LookRotation(Vector3.Cross(east,up).normalized,up)*Quaternion.Euler(0,(float)heading,0);
                root.transform.SetPositionAndRotation(earth.GetWorldSurfacePosition(lat,lon,deck+.35),rotation);
                var city=root.AddComponent<PQSCity>();
                city.enabled=false;city.modEnabled=false;city.sphere=pqs;city.lod=new PQSCity.LODRange[0];
                city.lat=lat;city.lon=lon;city.alt=deck+.35;city.ResetCelestialBody();
                if(city.celestialBody!=earth)throw new InvalidOperationException("Missing Earth anchor");
                var spawn=new GameObject(label);
                spawn.transform.SetParent(root.transform,false);
                var point=new LaunchSite.SpawnPoint{name=label,spawnTransformURL=label,latitude=lat,longitude=lon,altitude=deck+.35,latlonaltSet=true};
                var site=new LaunchSite(key,pqs.gameObject.name,key,new[]{point},key,facility);
                city.launchSite=site;
                if(!site.Setup(city,new[]{pqs}) || site.Body!=earth || point.GetSpawnPointTransform()!=spawn.transform ||
                    !setup.AddLaunchSite(site))throw new InvalidOperationException("Launch site setup failed");
                owned.Add(key,site);registered[key]=choice;
            }catch{Destroy(root);throw;}
        }
    }
}
