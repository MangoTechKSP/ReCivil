using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        string languageChoice;
        bool languages;
        string[] tabs,modeNames,groups;
        static string LocalName(Mark m)=>Texts.Name(m.Id,m.Name);
        void Localize(string code){
            languageChoice=code;
            string language=code=="auto"?KSP.Localization.Localizer.CurrentLanguage:code;
            Texts.Load(Folder,language);
            tabs=new[]{Texts.T("City"),Texts.T("Nature"),Texts.T("Cache"),Texts.T("Sites"),Texts.T("Vision"),Texts.T("Site editor")};
            modeNames=new[]{Texts.T("Avoid buildings"),Texts.T("Urban areas"),Texts.T("All areas")};
            qualityLabels=new[]{Texts.T("Simple"),Texts.T("Standard"),Texts.T("Maximum")};
            groups=new[]{Texts.T("Buildings"),Texts.T("Waterfalls")};
            photoNote=Texts.T("Pick a photo or screenshot. It stays on this device.");
            results.Clear();quotaNote="";lastError="";
        }
        void LanguagePanel(){
            if(GUILayout.Button("KSP   ·   Auto"))ChangeLanguage("auto");
            int index=Array.IndexOf(Texts.Codes,languageChoice);
            int next=GUILayout.SelectionGrid(index,Texts.Labels,2,GUILayout.Height(205));
            if(next!=index && next>=0)ChangeLanguage(Texts.Codes[next]);
            GUILayout.FlexibleSpace();
        }
        void ChangeLanguage(string next){
            Localize(next);
            PlayerPrefs.SetString(Preference+"language",next);PlayerPrefs.Save();
            languages=false;
        }
        static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
        static readonly Mark[] history=Landmark.All.Where(l=>!l.ModernPlaza).Concat(Classic.Towers).ToArray();
        static readonly Mark[] waterSites=Cascades.All.Select(s=>new Mark(s.Id,s.Name,s.Lat,s.Lon,s.Width/2,s.Height)).ToArray();
        bool walk,bdaDamage;
        bool classic,damage,waterfalls,imagery,recognise,reflections,animals,streamPaused;
        int damageQuality,complexity;
        bool solidBuildings;
        bool satellite;
        string[] qualityLabels;
        void RefreshStreaming(){
            foreach(var area in areas)area.G.SatelliteChecked=false;
            failed.Clear();lastError="";refresh=nextRoofRequest=0;
        }
        void UpdateStreaming(){
            if(source==null || !online)return;
            if(source.Paused){
                if(!streamPaused)UnityEngine.Debug.LogWarning("[ReCivil] Five failed requests. Retrying every 30 s.");
                streamPaused=true;
                source.PollRetry();
            }else if(streamPaused){
                streamPaused=false;
                RefreshStreaming();
                UnityEngine.Debug.Log("[ReCivil] Streaming resumed");
            }
        }
        void PersistStreaming(){
            PlayerPrefs.SetInt(Preference+"online",online?1:0);
            PlayerPrefs.DeleteKey(Preference+"streamPaused");
            PlayerPrefs.Save();
        }
        void StreamingToggle(){
            bool next=GUILayout.Toggle(online,Texts.T("Allow streaming"));
            if(next!=online){
                source.Online=next;
                online=next;
                streamPaused=false;
                if(wilderness)Reload();
                if(next)RefreshStreaming();
                PersistStreaming();
            }
            if(streamPaused)GUILayout.Label(Texts.T("Five requests failed in a row. Retrying every 30 seconds."));
        }
        long cap;
        string input,quotaNote="",filter="";
        int page,group;
        Mark picked=Landmark.All[0];
        Process photo;
        DateTime previousResult;
        string photoNote=Texts.T("Pick a photo or screenshot. It stays on this device.");
        static string ResultFile=>Path.Combine(Folder,"PhotoResult.txt");
        readonly List<KeyValuePair<Mark,string>> results=new List<KeyValuePair<Mark,string>>();
        void LoadPanel(){
            Localize(PlayerPrefs.GetString(Preference+"language","en-us"));
            satellite=Read("satellite",1)==1;
            complexity=Mathf.Clamp(Read("complexity",2),0,2);
            solidBuildings=Read("solidBuildings",0)==1;
            damageQuality=Mathf.Clamp(Read("damageQuality",2),0,2);
            animals=Read("animals",1)==1;
            // Previous versions saved automatic pauses as offline. Preserve deliberate opt-outs.
            if(Read("streamPaused",0)==1){online=true;PersistStreaming();}
            walk=Read("walk",1)==1;bdaDamage=Read("bdaDamage",1)==1;
            classic=Read("classic",0)==1;damage=Read("damage",1)==1;
            waterfalls=Read("falls",1)==1;recognise=Read("scene",1)==1;imagery=Read("vision",1)==1;
            reflections=Read("reflections",1)==1;
            lens.Targets=classic?history:Landmark.All;
            input=PlayerPrefs.GetString(Preference+"quotaMiB","8192");
            if(!long.TryParse(input,NumberStyles.None,Inv,out cap)){cap=8192;input="8192";}
        }
        void SavePanel(){
            PlayerPrefs.SetInt(Preference+"solidBuildings",solidBuildings?1:0);
            PlayerPrefs.SetInt(Preference+"complexity",complexity);
            PlayerPrefs.SetInt(Preference+"satellite",satellite?1:0);
            PlayerPrefs.SetInt(Preference+"damageQuality",damageQuality);
            PlayerPrefs.SetInt(Preference+"animals",animals?1:0);
            PlayerPrefs.SetInt(Preference+"walk",walk?1:0);PlayerPrefs.SetInt(Preference+"bdaDamage",bdaDamage?1:0);
            PlayerPrefs.SetInt(Preference+"classic",classic?1:0);PlayerPrefs.SetInt(Preference+"damage",damage?1:0);
            PlayerPrefs.SetInt(Preference+"falls",waterfalls?1:0);PlayerPrefs.SetInt(Preference+"scene",recognise?1:0);
            PlayerPrefs.SetInt(Preference+"vision",imagery?1:0);PlayerPrefs.SetInt(Preference+"reflections",reflections?1:0);
            PlayerPrefs.SetString(Preference+"quotaMiB",cap.ToString(Inv));
        }
        void StartPhoto(){
            try {
                string dir=Path.Combine(KSPUtil.ApplicationRootPath,"ReCivilPhoto"),exe=Path.Combine(dir,"ReCivilPhoto.exe");
                if(!File.Exists(exe)){photoNote=Texts.T("ReCivilPhoto missing from KSP root folder.");return;}
                previousResult=File.GetLastWriteTimeUtc(ResultFile);
                photo=Process.Start(new ProcessStartInfo(exe,"--language "+Texts.Language+" --quiet --output \""+ResultFile+"\""){WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true});
                results.Clear();photoNote=Texts.T("Waiting for image or local match…");
            } catch(Exception e){photoNote=e.Message;}
        }
        void CheckPhoto(){
            if(photo==null)return;
            try{
                if(!photo.HasExited)return;
                int exit=photo.ExitCode;photo.Dispose();photo=null;
                if(exit!=0)photoNote=Texts.T("No match. Try another photo.");
                else if(previousResult==File.GetLastWriteTimeUtc(ResultFile))photoNote=Texts.T("Canceled. Previous results kept.");
                else LoadResult();
            }catch(Exception e){photo?.Dispose();photo=null;photoNote=e.Message;}
        }
        void LoadResult(){
            results.Clear();
            try{
                if(!File.Exists(ResultFile)){photoNote=Texts.T("No local results yet.");return;}
                bool weak=false;
                foreach(var row in File.ReadLines(ResultFile).Take(128)){
                    var fields=row.Split('\t');
                    if(fields.Length<3 || !double.TryParse(fields[1],NumberStyles.Float,Inv,out var score) || !(score>=0 && score<=1))continue;
                    var m=fields[0]=="WTCClassic"?Classic.Towers[0]:Landmark.All.Concat(waterSites).FirstOrDefault(l=>l.Id==fields[0]);
                    if(m==null)continue;
                    if(results.Count==0)weak=fields[2].StartsWith("weak");
                    results.Add(new KeyValuePair<Mark,string>(m,score.ToString("0.000",Inv)));
                    if(results.Count==5)break;
                }
                photoNote=results.Count==0?Texts.T("No candidates in the index."):(weak?Texts.T("Weak match. Check carefully. "):"")+Texts.T("Scores are relative. Click to confirm.");
            }catch(Exception e){photoNote=e.Message;}
        }
        void Window(int id){
            GUILayout.BeginHorizontal();
            GUILayout.Label(status+"     "+areas.Count+Texts.T(" tiles    ")+jobs.Count+Texts.T(" loading    ")+areas.Sum(a=>a.Buildings)+Texts.T(" buildings"));
            GUILayout.FlexibleSpace();
            if(GUILayout.Button(Texts.T("Position"))){languages=false;groundPick=false;page=6;scroll=Vector2.zero;RangeLock(false);}
            if(GUILayout.Button((languages?"×  ":"")+Texts.Labels[Array.IndexOf(Texts.Codes,Texts.Language)]))languages=!languages;
            GUILayout.EndHorizontal();
            if(languages){LanguagePanel();GUI.DragWindow(new Rect(0,0,640,25));return;}
            int next=GUILayout.SelectionGrid(page==6?-1:page,tabs,3,GUILayout.Height(56));
            if(next>=0 && next!=page){groundPick=false;page=next;scroll=Vector2.zero;}
            scroll=GUILayout.BeginScrollView(scroll,GUILayout.ExpandHeight(true));
            if(page==0)CityPanel();
            if(page==1)NaturePanel();
            if(page==2)CachePanel();
            if(page==3)Guide();
            if(page==4)VisionPanel();
            if(page==5)SitePanel();
            if(page==6)PositionPanel();
            if(!string.IsNullOrEmpty(lastError))GUILayout.Label(lastError.Substring(0,Math.Min(lastError.Length,92)));
            GUILayout.EndScrollView();
            GUILayout.Label("OpenFreeMap · © OpenMapTiles · © OpenStreetMap contributors");
            GUILayout.BeginHorizontal();
            SetToolbarVisible(GUILayout.Toggle(showButton,Texts.T("Toolbar button")));
            if(GUILayout.Button(Texts.T("Realign terrain")))Reload();
            if(GUILayout.Button(Texts.T("Save & close"))){Save();SetPanel(false);}
            GUILayout.EndHorizontal();
            GUI.DragWindow(new Rect(0,0,640,25));
        }
        string rangeEntry;
        bool invalidRange,rangeLocked;
        const string RangeControl="ReCivil.BuildingRange";
        void RangeLock(bool on){
            if(rangeLocked==on)return;
            if(on)InputLockManager.SetControlLock(ControlTypes.KEYBOARDINPUT|ControlTypes.ALL_SHIP_CONTROLS|ControlTypes.TIMEWARP,RangeControl);
            else InputLockManager.RemoveControlLock(RangeControl);
            rangeLocked=on;
        }
        void SetBuildingRange(int metres,bool save){
            buildingRange=BuildingRange.Setting(metres);
            rangeEntry=buildingRange==0?"":buildingRange.ToString(Inv);
            invalidRange=false;refresh=0;
            PlayerPrefs.SetInt(Preference+"buildingRange",buildingRange);
            if(save){GUI.FocusControl(null);RangeLock(false);PlayerPrefs.Save();}
        }
        void DistanceControls(){
            if(rangeEntry==null)rangeEntry=buildingRange==0?"":buildingRange.ToString(Inv);
            GUILayout.BeginHorizontal();
            GUILayout.Label(Texts.T("Building range")+"    "+(buildingRange==0?"3 × 3":buildingRange+" m"));
            GUILayout.FlexibleSpace();
            bool enter=Event.current.type==EventType.KeyDown && GUI.GetNameOfFocusedControl()==RangeControl &&
                (Event.current.keyCode==KeyCode.Return || Event.current.keyCode==KeyCode.KeypadEnter);
            if(enter)Event.current.Use();
            GUI.SetNextControlName(RangeControl);
            var next=GUILayout.TextField(rangeEntry,20,GUILayout.Width(112));
            if(next!=rangeEntry){rangeEntry=next;invalidRange=false;}
            if(GUILayout.Button(Texts.T("Apply")) || enter){
                if(BuildingRange.TryMetres(rangeEntry,out int value))SetBuildingRange(value,true);
                else invalidRange=true;
            }
            if(GUILayout.Button(Texts.T("Default range")))SetBuildingRange(0,true);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            GUILayout.Label("500 m",GUILayout.Width(56));
            int start=buildingRange==0?2500:buildingRange;
            float metres=GUILayout.HorizontalSlider(start,BuildingRange.Minimum,BuildingRange.Maximum,GUILayout.MinWidth(112));
            // Merely repainting the slider must never quantize a typed value.
            if(Mathf.Abs(metres-start)>.5f){
                int snapped=Mathf.RoundToInt(metres/BuildingRange.Step)*BuildingRange.Step;
                if(snapped!=start)SetBuildingRange(snapped,false);
            }
            GUILayout.Label("25 km",GUILayout.Width(55));
            GUILayout.EndHorizontal();
            if(invalidRange)GUILayout.Label("500–25000 m    /    0.5–25 km");
            if(Event.current.type==EventType.Repaint)RangeLock(Application.isFocused && GUI.GetNameOfFocusedControl()==RangeControl);
        }
        void CityPanel(){
            GUILayout.Label(Texts.T("Landmarks ")+areas.Sum(a=>a.Landmarks)+Texts.T("    Road segments ")+areas.Sum(a=>a.Routes)+Texts.T("    From images ")+areas.Sum(a=>a.Inferred));
            GUILayout.Label(Texts.T("Survey ")+areas.Sum(a=>a.Survey)+Texts.T("    LiDAR ")+areas.Sum(a=>a.Laser)+Texts.T("    Estimated ")+areas.Sum(a=>a.Estimated));
            GUILayout.BeginHorizontal();
            show=GUILayout.Toggle(show,Texts.T("Enable"));blocks=GUILayout.Toggle(blocks,Texts.T("Ordinary buildings"));roads=GUILayout.Toggle(roads,Texts.T("Roads"));
            GUILayout.EndHorizontal();
            DistanceControls();
            GUILayout.BeginHorizontal();
            GUILayout.Label(Texts.T("Building complexity"));
            int selectedDetail=GUILayout.Toolbar(complexity,qualityLabels);
            GUILayout.EndHorizontal();
            if(selectedDetail!=complexity){
                complexity=selectedDetail;
                PlayerPrefs.SetInt(Preference+"complexity",complexity);
                PlayerPrefs.Save();
                Reload();
            }
            GUILayout.Label(Texts.T("Model detail does not affect building loading distance."));
            StreamingToggle();
            GUILayout.BeginHorizontal();
            animals=GUILayout.Toggle(animals,Texts.T("Local wildlife"));
            if(animals)GUILayout.Label(Texts.T("Animals in view")+" "+wildlife.Visible+"    "+Texts.T("Dead")+" "+wildlife.Killed);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();traffic=GUILayout.Toggle(traffic,Texts.T("Traffic"));
            GUILayout.Label(Texts.T("Cars ")+cars.Cars+Texts.T("    Bikes ")+cars.Bikes+Texts.T("    Batches ")+(cars.Calls+pedestrians.Calls));GUILayout.EndHorizontal();
            if(traffic){
                GUILayout.BeginHorizontal();
                walk=GUILayout.Toggle(walk,Texts.T("Pedestrians")+"  "+(walk?pedestrians.Count:0));
                GUILayout.Label(Texts.T("Knocked down")+"  "+roadContacts.Count);GUILayout.EndHorizontal();
            }
            GUILayout.Label(Texts.T("Streetlights")+"  "+areas.Sum(area=>area.Lamps));
            GUILayout.BeginHorizontal();
            bool reduce=GUILayout.Toggle(lite,Texts.T("Performance mode"));
            if(lite!=reduce){lite=reduce;if(wilderness && !online)Reload();}
            GUILayout.Label(Texts.T("Plants & traffic ")+(cars.Triangles+pedestrians.Triangles+(mode>0 && bridge.CanPlant && active?grove.Faces:0))+Texts.T(" triangles"));GUILayout.EndHorizontal();
            if(lens.Installed){
                direct=GUILayout.Toggle(direct,Texts.T("Follow ReCam   ")+(aimed?Texts.T("Target ")+(lens.Range/1000).ToString("0.00")+" km":Texts.T("Near camera")));
                if(aimed)GUILayout.Label(lens.Millimetres.ToString("0.#")+" mm    "+lens.Lat.ToString("F5")+"    "+lens.Lon.ToString("F5")+Texts.T("    Detail ×")+view.Zoom.ToString("0.0"));
            }
            GUILayout.BeginHorizontal();
            bool oldGui=GUI.enabled;
            GUI.enabled=oldGui && !damage;
            bool solid=GUILayout.Toggle(solidBuildings,Texts.T("Low-speed collisions"));
            GUI.enabled=oldGui;
            if(solid!=solidBuildings){
                solidBuildings=solid;
                if(!solid)solids.Clear();
                PlayerPrefs.SetInt(Preference+"solidBuildings",solid?1:0);
                PlayerPrefs.Save();
            }
            if(solidBuildings)GUILayout.Label(damage || solids.Paused?Texts.T("Physical collisions paused automatically"):Texts.T("Colliders")+"  "+solids.Count);
            GUILayout.EndHorizontal();
            if(damage)GUILayout.Label(Texts.T("Destructible buildings do not damage vessels. Disable destruction to enable solid collisions."));
            else if(solidBuildings)GUILayout.Label(Texts.T("Solid surfaces near the vessel at low speed.")+"  ≤ 50 m/s");
            GUILayout.BeginHorizontal();damage=GUILayout.Toggle(damage,Texts.T("Impact damage")+"  ·  "+destruction.Total+Texts.T(" buildings"));
            if(damage && solids.Count>0)solids.Clear();
            if(GUILayout.Button(Texts.T("Repair all"))){destruction.Reset(areas);TreeContacts.Reset(areas);wildlife.Reset();roadContacts.Reset(areas);}GUILayout.EndHorizontal();
            if(damage){
                GUILayout.BeginHorizontal();
                GUILayout.Label(Texts.T("Damage realism"));
                int quality=GUILayout.Toolbar(damageQuality,qualityLabels);
                if(quality!=damageQuality){
                    damageQuality=quality;
                    PlayerPrefs.SetInt(Preference+"damageQuality",quality);
                    PlayerPrefs.Save();
                }
                GUILayout.EndHorizontal();
                GUILayout.Label(Texts.T("All buildings can take damage. Tall buildings collapse from the top down."));
                if(armory!=null && armory.Available){
                    GUILayout.BeginHorizontal();
                    bdaDamage=GUILayout.Toggle(bdaDamage,Texts.T("BDArmory building damage"));
                    if(bdaDamage && destruction.Maximum>0){
                        string target=destruction.Target;
                        GUILayout.Label((string.IsNullOrEmpty(target)?"":Texts.Name(target,target)+" · ")+Texts.T("Last target HP")+
                            "  "+Mathf.CeilToInt(destruction.Remaining)+" / "+Mathf.CeilToInt(destruction.Maximum));
                    }
                    GUILayout.EndHorizontal();
                }
            }
            bool old=GUILayout.Toggle(classic,Texts.T("NYC Twin Towers · Replace the modern WTC complex"));
            if(old!=classic){
                classic=old;lens.Targets=classic?history:Landmark.All;
                if(picked.ModernPlaza || Classic.Towers.Contains(picked))picked=classic?Classic.Towers[0]:Landmark.All.First(l=>l.Id=="WTC");
                Reload();
            }
            if(osm)GUILayout.Label(Texts.T("OSMRoads detected. Alt+O hides its buildings and roads if duplicated."));
        }
        void NaturePanel(){
            bool airports=GUILayout.Toggle(airVisible,Texts.T("air.scenery"));
            if(airVisible!=airports){airVisible=airports;Reload();}
            if(airVisible)airDeck=GUILayout.Toggle(airDeck,Texts.T("air.contact"));
            if(airVisible && airDeck)taxiDeck=GUILayout.Toggle(taxiDeck,Texts.T("air.taxi"));
            starbase.Panel();
            GUILayout.Space(8);
            if(bridge.Ready || !bridge.CanPlant)GUILayout.Label(bridge.Ready?Texts.T("Parallax terrain · GPU filters ")+bridge.Passes+Texts.T("   Pending ")+bridge.Waiting:Texts.T("No Parallax scatter · Override off"));
            GUI.enabled=bridge.CanPlant;
            int next=bridge.Ready?GUILayout.Toolbar(mode,modeNames):(GUILayout.Toggle(mode>0,Texts.T("nature.solo"))?1:0);GUI.enabled=true;
            if(next!=mode){
                mode=next;bridge.Mode=mode;
                if(!online && wilderness)Reload();
                else foreach(var a in areas)bridge.Changed(a);
            }
            if(mode>0 && bridge.CanPlant){
                bool fill=GUILayout.Toggle(wilderness,Texts.T("nature.offline"));
                if(fill!=wilderness){wilderness=fill;if(!online)Reload();}
                if(wilderness && !online)GUILayout.Label(Texts.T("nature.local")+" "+areas.Count(a=>a.G.Climate!=0),dim);
            }
            if(bridge.Ready)GUILayout.Label(mode==0?Texts.T("Keep native plants clear of buildings and roads."):mode==1?Texts.T("Replace vegetation in mapped towns, woods and grasslands."):Texts.T("Replace plants and small rocks in loaded tiles."));
            if(mode>0 && bridge.CanPlant && active)GUILayout.Label(Texts.T("Trees ")+grove.Trees+Texts.T("    Near ")+grove.Near+Texts.T("    Grass & rocks ")+grove.Grass+Texts.T("    Batches ")+grove.DrawCalls);
            GUILayout.Space(8);
            waterfalls=GUILayout.Toggle(waterfalls,Texts.T("Waterfalls & mist ·   ")+falls.Status);
            GUILayout.Label(Texts.T("status.snowTitle")+"   ·   "+Texts.T(snow.Status));
            reflections=GUILayout.Toggle(reflections,Texts.T("Nearby reflections")+(lite?Texts.T("   · Paused in performance mode"):""));
            if(reflections && !lite)GUILayout.Label(cloudMirror.Live?Texts.T("Sky captured")+(falls.Ready?Texts.T(" · ReAtmo on"):""):Texts.T("Sky uses environment map"));
            GUILayout.BeginHorizontal();GUILayout.Label(Texts.T("Lights  ")+level.ToString("0.0")+"×",GUILayout.Width(130));
            level=GUILayout.HorizontalSlider(level,0,3);GUILayout.EndHorizontal();
        }
        void ApplyQuota(string value){
            if(!long.TryParse(value.Trim(),NumberStyles.None,Inv,out long mib)){
                quotaNote=Texts.T("Enter a whole number ≥ 0. Limit unchanged.");return;
            }
            cap=mib;input=cap.ToString(Inv);source.CapacityMiB=cap;
            PlayerPrefs.SetString(Preference+"quotaMiB",input);PlayerPrefs.Save();
            quotaNote=cap==0?Texts.T("Saved. Unlimited."):Texts.T("Saved ")+input+" MiB";
        }
        void CachePanel(){
            StreamingToggle();
            GUILayout.Label(Texts.T("Cache ")+source.CachedTiles+Texts.T(" tiles    ")+(source.CachedBytes/1048576d).ToString("N1")+" MiB   /   "+(cap==0?Texts.T("Unlimited"):cap+" MiB"));
            GUILayout.BeginHorizontal();GUILayout.Label(Texts.T("MiB cap"),GUILayout.Width(115));input=GUILayout.TextField(input,GUILayout.MinWidth(74));
            if(GUILayout.Button(Texts.T("Apply")))ApplyQuota(input);
            if(GUILayout.Button(Texts.T("Unlimited")))ApplyQuota("0");
            if(GUILayout.Button(Texts.T("Default")))ApplyQuota("8192");
            GUILayout.EndHorizontal();
            GUILayout.Label(Texts.T("Default 8192 MiB. 0 = unlimited. Oldest unused maps go first. Bundled maps stay."));
            if(quotaNote!="")GUILayout.Label(quotaNote);
            var v=FlightGlobals.ActiveVessel;
            if(aimed)Prefetch(Texts.T("Near camera"),lens.Lat,lens.Lon);
            else if(v && v.mainBody==earth)Prefetch(Texts.T("Near vessel"),v.latitude,(v.longitude%360+540)%360-180);
            Prefetch(LocalName(picked),picked.Lat,picked.Lon);
            Progress();
            if(!string.IsNullOrEmpty(source.CacheError))GUILayout.Label(source.CacheError);
        }
        void Prefetch(string label,double lat,double lon){
            GUILayout.BeginHorizontal();GUILayout.Label(label);
            GUI.enabled=online && source.Online && !source.Prefetching;
            if(GUILayout.Button(Texts.T("Cache 3×3"),GUILayout.Width(130)))source.Prefetch(lat,lon,1);
            if(GUILayout.Button(Texts.T("Cache 5×5"),GUILayout.Width(130)))source.Prefetch(lat,lon,2);
            GUI.enabled=true;GUILayout.EndHorizontal();
        }
        void Progress(){
            if(!online)GUILayout.Label(Texts.T("Streaming off. Using local data only."));
            if(source.PrefetchStatus!="")GUILayout.Label(source.PrefetchStatus);
            if(source.Prefetching && GUILayout.Button(Texts.T("Stop prefetch")))source.CancelPrefetch();
        }
        void Guide(){
            string lat=picked.Lat.ToString("F6",Inv),lon=picked.Lon.ToString("F6",Inv);
            Prefetch(LocalName(picked),picked.Lat,picked.Lon);
            GUILayout.BeginHorizontal();
            if(GUILayout.Button(Texts.T("Copy latitude   ")+lat))GUIUtility.systemCopyBuffer=lat;
            if(GUILayout.Button(Texts.T("Copy longitude   ")+lon))GUIUtility.systemCopyBuffer=lon;
            GUILayout.EndHorizontal();
            if(Classic.Towers.Contains(picked) && !classic)GUILayout.Label(Texts.T("Twin Towers off. Enable under City."));
            if(picked.ModernPlaza && classic)GUILayout.Label(Texts.T("Twin Towers mode active."));
            if(waterSites.Contains(picked))GUILayout.Label(Texts.T("Waterfall ·   ")+(waterfalls?falls.Status:Texts.T("Disabled")));
            Progress();
            group=GUILayout.Toolbar(group,groups);
            GUILayout.BeginHorizontal();GUILayout.Label(Texts.T("Filter"),GUILayout.Width(75));filter=GUILayout.TextField(filter);
            if(GUILayout.Button(Texts.T("Clear"),GUILayout.Width(88)))filter="";GUILayout.EndHorizontal();
            foreach(var l in group==0?lens.Targets:waterSites){
                if(filter!="" && LocalName(l).IndexOf(filter,StringComparison.OrdinalIgnoreCase)<0 && l.Id.IndexOf(filter,StringComparison.OrdinalIgnoreCase)<0)continue;
                if(GUILayout.Button(LocalName(l)+"     "+l.Height.ToString("0.#")+" m")){picked=l;scroll=Vector2.zero;}
            }
        }
        void VisionPanel(){
            recognise=GUILayout.Toggle(recognise,Texts.T("Load visible terrain first ·   ")+(recognise?scene.Status:Texts.T("Off")));
            bool use=GUILayout.Toggle(imagery,Texts.T("Add buildings and plants from local imagery"));
            if(use!=imagery){imagery=use;source.EnableRoofs=imagery && satellite;Reload();}
            GUI.enabled=imagery;
            bool useSatellite=GUILayout.Toggle(satellite,Texts.T("Fill buildings from satellite imagery"));
            GUI.enabled=true;
            if(useSatellite!=satellite){
                satellite=useSatellite;
                source.EnableRoofs=satellite && imagery;
                PlayerPrefs.SetInt(Preference+"satellite",satellite?1:0);
                PlayerPrefs.Save();
                Reload();
            }
            if(satellite && imagery){
                GUILayout.Label(Texts.T("Detected buildings")+"  "+areas.Sum(area=>area.StreamedBuildings)+
                    (roofsJob==null?"":"    "+Texts.T("Loading imagery")));
                if(source.ImageryService.Length>0)GUILayout.Label(Texts.T("Imagery source")+"   "+source.ImageryService);
            }
            GUILayout.Label(Texts.T("Survey outlines take priority. Photo matching stays on this device. Confirm a site to cache nearby maps."));
            GUILayout.BeginHorizontal();GUI.enabled=photo==null;
            if(GUILayout.Button(Texts.T("Pick photo or screenshot")))StartPhoto();
            if(GUILayout.Button(Texts.T("Last results")))LoadResult();
            GUI.enabled=true;GUILayout.EndHorizontal();
            GUILayout.Label(photoNote);
            foreach(var result in results){
                if(GUILayout.Button(LocalName(result.Key)+"      "+result.Value)){
                    picked=result.Key;page=3;group=waterSites.Contains(picked)?1:0;scroll=Vector2.zero;filter="";
                }
            }
        }
    }
}
