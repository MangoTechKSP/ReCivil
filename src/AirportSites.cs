using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ReCivil {
    // Reconcile only our own sites between flights. Never substitute a stock site's city or spawn.
    [KSPAddon(KSPAddon.Startup.SpaceCentre,false)]
    public sealed class AirportSites : MonoBehaviour {
        const string Pref="ReCivil-0.1-";
        static readonly Dictionary<string,LaunchSite> owned=new Dictionary<string,LaunchSite>();
        IEnumerator Start(){
            for(int i=0;i<120 && (PSystemSetup.Instance==null || !FlightGlobals.ready);i++)yield return null;
            var setup=PSystemSetup.Instance;
            var earth=FlightGlobals.GetBodyByName("Earth");
            if(setup==null || !earth || !earth.pqsController || Math.Abs(earth.Radius-Grid.R)>2000 ||
                !GameDatabase.Instance.GetConfigNodes("Sol_Configuration").Any(n=>n.HasValue("SystemScale")))yield break;
            var wanted=new HashSet<string>(StringComparer.Ordinal);
            if(PlayerPrefs.GetInt(Pref+"sph",0)!=0){
                foreach(var code in PlayerPrefs.GetString(Pref+"departures","").Split(','))
                    if(code.Length>0)wanted.Add("ReCivil "+code);
            }
            foreach(string key in owned.Keys.ToArray()){
                var site=owned[key];
                if(setup.GetLaunchSite(key)==site){
                    if(wanted.Contains(key) && site.pqsCity && site.Body==earth)continue;
                    setup.RemoveLaunchSite(key);
                }
                owned.Remove(key);
            }
            if(wanted.Count==0)yield break;
            List<Runway> catalog;
            try{catalog=Runway.Read(Path.Combine(KSPUtil.ApplicationRootPath,"GameData","ReCivil","PluginData","airports.tsv"));}
            catch(Exception e){Debug.LogWarning("[ReCivil] No launch catalog: "+e.Message);yield break;}
            foreach(var r in catalog){
                if(!r.Primary)continue;
                string key="ReCivil "+r.Code;
                if(!wanted.Contains(key) || setup.GetLaunchSite(key)!=null)continue;
                try{Register(setup,earth,r,key);}
                catch(Exception e){Debug.LogWarning("[ReCivil] Unable to register "+key+": "+e.Message);}
                yield return null;
            }
        }
        static void Register(PSystemSetup setup,CelestialBody earth,Runway r,string key){
            var pqs=earth.pqsController;
            r.At(Math.Min(.25,105/r.Length),out double lat,out double lon);
            double terrain=earth.TerrainAltitude(lat,lon,true);
            if(!(terrain>=-5 && terrain<15000))return;
            double deck=PlayerPrefs.GetInt(Pref+"runwayContact",0)!=0 && PlayerPrefs.GetInt(Pref+"airfields",1)!=0
                && PlayerPrefs.GetInt(Pref+"enabled",1)!=0?Airfields.Datum(earth,r):Math.Max(0,terrain);
            if(deck-terrain>3)return; // Never spawn high above rough or mismatched terrain.
            var root=new GameObject(key);
            try{
                root.transform.SetParent(pqs.transform,false);
                Vector3 up=earth.GetSurfaceNVector(lat,lon);
                Vector3 east=earth.GetSurfaceNVector(0,lon+90);
                var rotation=Quaternion.LookRotation(Vector3.Cross(east,up).normalized,up)*Quaternion.Euler(0,(float)r.Heading,0);
                root.transform.SetPositionAndRotation(earth.GetWorldSurfacePosition(lat,lon,deck+.35),rotation);
                var city=root.AddComponent<PQSCity>();
                city.enabled=false;city.modEnabled=false;city.sphere=pqs;city.lod=new PQSCity.LODRange[0];
                city.lat=lat;city.lon=lon;city.alt=deck+.35;city.ResetCelestialBody();
                if(city.celestialBody!=earth)throw new InvalidOperationException("Missing Earth anchor");
                var spawn=new GameObject("Runway");
                spawn.transform.SetParent(root.transform,false);
                var point=new LaunchSite.SpawnPoint{name="Runway",spawnTransformURL="Runway",latitude=lat,longitude=lon,altitude=deck+.35,latlonaltSet=true};
                var site=new LaunchSite(key,pqs.gameObject.name,key,new[]{point},key,EditorFacility.SPH);
                city.launchSite=site;
                if(!site.Setup(city,new[]{pqs}) || site.Body!=earth || point.GetSpawnPointTransform()!=spawn.transform ||
                    !setup.AddLaunchSite(site))throw new InvalidOperationException("Runway setup failed");
                owned.Add(key,site);
            }catch{Destroy(root);throw;}
        }
    }
}
