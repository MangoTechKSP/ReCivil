using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ReCivil {
    // Codes are stable across language changes and runway reordering. Migrate the
    // former global preferences to independent airport and pad selections.
    internal static class LaunchSettings {
        internal const string Prefix="ReCivil-0.1-",Starbase="StarbaseEast";
        static HashSet<string> Read(string key,string fallback){
            return new HashSet<string>(PlayerPrefs.GetString(Prefix+key,fallback)
                .Split(new[]{','},StringSplitOptions.RemoveEmptyEntries),StringComparer.Ordinal);
        }
        internal static HashSet<string> Airports(){
            bool legacy=!PlayerPrefs.HasKey(Prefix+"sphCodes") && PlayerPrefs.GetInt(Prefix+"sph",0)!=0;
            var codes=Read("sphCodes",legacy?PlayerPrefs.GetString(Prefix+"departures",""):"");
            if(legacy)Save(codes,false); // Freeze the old selection before favorites can change.
            return codes;
        }
        internal static HashSet<string> Pads()=>Read("vabCodes",
            PlayerPrefs.GetInt(Prefix+"starbaseVab",0)!=0?Starbase:"");
        internal static string End(string airport)=>PlayerPrefs.GetString(Prefix+"end."+airport,"");
        internal static void Save(HashSet<string> codes,bool pads){
            PlayerPrefs.SetString(Prefix+(pads?"vabCodes":"sphCodes"),string.Join(",",codes.OrderBy(x=>x,StringComparer.Ordinal)));
            if(pads)PlayerPrefs.SetInt(Prefix+"starbaseVab",codes.Contains(Starbase)?1:0);
            PlayerPrefs.Save();
        }
    }

    // Reconcile only our own sites between flights. Never substitute a stock site's city or spawn.
    [KSPAddon(KSPAddon.Startup.SpaceCentre,false)]
    public sealed class AirportSites : MonoBehaviour {
        const string Pref=LaunchSettings.Prefix;
        static string PadKey(RocketPad pad)=>pad.Id==LaunchSettings.Starbase?"ReCivil Starbase East":"ReCivil VAB "+pad.Id;
        static readonly Dictionary<string,string> rejected=new Dictionary<string,string>();
        internal static bool Unavailable(string code)=>rejected.TryGetValue("ReCivil "+code,out var choice)
            && choice==Signature(LaunchSettings.End(code));
        internal static bool Unavailable(RocketPad pad)=>rejected.ContainsKey(PadKey(pad));
        static readonly Dictionary<string,string> registered=new Dictionary<string,string>();
        static readonly Dictionary<string,LaunchSite> owned=new Dictionary<string,LaunchSite>();
        static bool DeckEnabled=>PlayerPrefs.GetInt(Pref+"runwayContact",0)!=0 &&
            PlayerPrefs.GetInt(Pref+"airfields",1)!=0 && PlayerPrefs.GetInt(Pref+"enabled",1)!=0;
        static bool TaxiEnabled=>DeckEnabled && PlayerPrefs.GetInt(Pref+"taxiContact",0)!=0;
        static string Signature(string choice)=>choice+(DeckEnabled?"|deck":"|terrain");
        IEnumerator Start(){
            for(int i=0;i<120 && (PSystemSetup.Instance==null || !FlightGlobals.ready);i++)yield return null;
            var setup=PSystemSetup.Instance;
            var earth=FlightGlobals.GetBodyByName("Earth");
            if(setup==null || !earth || !earth.pqsController || Math.Abs(earth.Radius-Grid.R)>2000 ||
                !GameDatabase.Instance.GetConfigNodes("Sol_Configuration").Any(n=>n.HasValue("SystemScale")))yield break;
            rejected.Clear();
            var wanted=new Dictionary<string,string>(StringComparer.Ordinal);
            var selectedPads=LaunchSettings.Pads();
            foreach(var pad in RocketPad.All)
                if(selectedPads.Contains(pad.Id))wanted[PadKey(pad)]="";
            foreach(var code in LaunchSettings.Airports()){
                string choice=LaunchSettings.End(code);
                if(Runway.Eligible(choice,TaxiEnabled))wanted["ReCivil "+code]=Signature(choice);
            }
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
                if(setup.GetLaunchSite(key)==null){
                    try{RegisterPad(setup,earth,key,pad);}
                    catch(Exception e){Debug.LogWarning("[ReCivil] Unable to register "+key+": "+e.Message);}
                }
                if(!owned.ContainsKey(key))rejected[key]="";
            }
            if(wanted.Count==0)yield break;
            Airfields layout=null;
            List<Runway> catalog;
            try{
                string folder=Path.Combine(KSPUtil.ApplicationRootPath,"GameData","ReCivil","PluginData");
                if(TaxiEnabled && wanted.ContainsValue(Signature(Runway.ApronChoice))){
                    layout=new Airfields(folder);catalog=layout.Rows;
                }else catalog=Runway.Read(Path.Combine(folder,"airports.tsv"));
            }
            catch(Exception e){Debug.LogWarning("[ReCivil] No launch catalog: "+e.Message);yield break;}
            int batch=0;
            foreach(var r in catalog){
                string key="ReCivil "+r.Code;
                if(!wanted.ContainsKey(key) || setup.GetLaunchSite(key)!=null)continue;
                string choice=LaunchSettings.End(r.Code);
                bool reverse=false;
                int apronSide=0;
                if(choice==Runway.ApronChoice){
                    if(layout==null || !layout.Terminal(r,out apronSide))continue;
                }else if(choice.Length==0?!r.Primary:!r.IsChoice(choice,out reverse))continue;
                try{Register(setup,earth,r,key,reverse,Signature(choice),apronSide);}
                catch(Exception e){Debug.LogWarning("[ReCivil] Unable to register "+key+": "+e.Message);}
                if(owned.ContainsKey(key))wanted.Remove(key);
                if(++batch%12==0)yield return null;
            }
            foreach(var pair in wanted)rejected[pair.Key]=pair.Value;
            layout?.Dispose();
        }
        static void RegisterPad(PSystemSetup setup,CelestialBody earth,string key,RocketPad pad){
            // These are independent terrain starts. No flight-scene mesh is
            // required to keep the craft supported when the editor launches it.
            double lat=pad.Lat,lon=pad.Lon;
            if(!(Math.Abs(lat)<89 && Math.Abs(lon)<=180 && pad.Heading>=0 && pad.Heading<360))return;
            double terrain=earth.TerrainAltitude(lat,lon,true);
            if(!(terrain>.05 && terrain<15000))return;
            double scale=111195*Math.Cos(lat*Math.PI/180);
            for(int i=0;i<8;i++){
                double a=Math.PI*i/4;
                double edge=earth.TerrainAltitude(lat+Math.Sin(a)*16/111195,Runway.Delta(lon+Math.Cos(a)*16/scale),true);
                if(!(edge>0 && Math.Abs(edge-terrain)<=.8))return;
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
            double datum=useDeck?Airfields.Datum(earth,r):Math.Max(0,terrain);
            double deck=useDeck?r.DeckAltitude(earth.Radius,datum,lat,lon):datum;
            if(deck-terrain>3 || deck<terrain)return;
            if(apronSide!=0){
                // Refuse an intersecting or elevated apron at the point and a small ring.
                if(!TaxiEnabled)return;
                for(int i=0;i<8;i++){
                    double a=i*Math.PI/4;
                    double edgeLat=lat+Math.Sin(a)*12/111195;
                    double edgeLon=Runway.Delta(lon+Math.Cos(a)*12/(111195*Math.Cos(lat*Math.PI/180)));
                    double h=earth.TerrainAltitude(edgeLat,edgeLon,true);
                    double edgeDeck=r.DeckAltitude(earth.Radius,datum,edgeLat,edgeLon);
                    if(!(h>=edgeDeck-3 && h<=edgeDeck))return;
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
