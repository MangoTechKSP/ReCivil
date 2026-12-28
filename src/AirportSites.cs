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
        const string Pad="ReCivil Starbase East";
        static readonly Dictionary<string,string> registered=new Dictionary<string,string>();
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
            if(PlayerPrefs.GetInt(Pref+"starbaseVab",0)!=0)wanted.Add(Pad);
            foreach(string key in owned.Keys.ToArray()){
                var site=owned[key];
                if(setup.GetLaunchSite(key)==site){
                    string desired=key==Pad?"":PlayerPrefs.GetString(Pref+"end."+key.Substring(8),"");
                    if(wanted.Contains(key) && site.pqsCity && site.Body==earth &&
                        registered.TryGetValue(key,out var previous) && previous==desired)continue;
                    setup.RemoveLaunchSite(key);
                }
                if(site.pqsCity && site.pqsCity.gameObject.name==key)Destroy(site.pqsCity.gameObject);
                owned.Remove(key);registered.Remove(key);
            }
            if(wanted.Remove(Pad) && setup.GetLaunchSite(Pad)==null){
                try{RegisterPad(setup,earth);}
                catch(Exception e){Debug.LogWarning("[ReCivil] Unable to register Starbase East: "+e.Message);}
            }
            if(wanted.Count==0)yield break;
            List<Runway> catalog;
            try{catalog=Runway.Read(Path.Combine(KSPUtil.ApplicationRootPath,"GameData","ReCivil","PluginData","airports.tsv"));}
            catch(Exception e){Debug.LogWarning("[ReCivil] No launch catalog: "+e.Message);yield break;}
            foreach(var r in catalog){
                string key="ReCivil "+r.Code;
                if(!wanted.Contains(key) || setup.GetLaunchSite(key)!=null)continue;
                string choice=PlayerPrefs.GetString(Pref+"end."+r.Code,"");
                bool reverse=false;
                if(choice.Length==0?!r.Primary:!r.IsChoice(choice,out reverse))continue;
                try{Register(setup,earth,r,key,reverse,choice);}
                catch(Exception e){Debug.LogWarning("[ReCivil] Unable to register "+key+": "+e.Message);}
                yield return null;
            }
        }
        static void RegisterPad(PSystemSetup setup,CelestialBody earth){
            // The tower mount is decorative and has no support collider. Use an adjacent
            // terrain patch so the launch does not depend on flight-scene scenery loading.
            double lat=Starbase.Lat,lon=Starbase.EastPadLongitude;
            double terrain=earth.TerrainAltitude(lat,lon,true);
            if(!(terrain>.05 && terrain<15000))return;
            for(int i=0;i<8;i++){
                double a=Math.PI*i/4;
                double edge=earth.TerrainAltitude(lat+Math.Sin(a)*16/111195,lon+Math.Cos(a)*16/100120,true);
                if(!(edge>0 && Math.Abs(edge-terrain)<=.8))return;
            }
            Create(setup,earth,Pad,lat,lon,terrain,90,EditorFacility.VAB,"LaunchPad","");
        }
        static void Register(PSystemSetup setup,CelestialBody earth,Runway r,string key,bool reverse,string choice){
            r.Spawn(reverse,out double lat,out double lon);
            double terrain=earth.TerrainAltitude(lat,lon,true);
            if(!(terrain>=-5 && terrain<15000))return;
            double deck=PlayerPrefs.GetInt(Pref+"runwayContact",0)!=0 && PlayerPrefs.GetInt(Pref+"airfields",1)!=0
                && PlayerPrefs.GetInt(Pref+"enabled",1)!=0?Airfields.Datum(earth,r):Math.Max(0,terrain);
            if(deck-terrain>3)return; // Never spawn high above rough or mismatched terrain.
            Create(setup,earth,key,lat,lon,deck,r.Bearing(reverse),EditorFacility.SPH,"Runway",choice);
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
