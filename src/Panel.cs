using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace ReCity {
    public sealed partial class Flight {
        string languageChoice;
        bool languages;
        string[] tabs,modeNames,groups;
        static string LocalName(Mark m)=>Texts.Name(m.Id,m.Name);
        void Localize(string code){
            languageChoice=code;
            string language=code=="auto"?KSP.Localization.Localizer.CurrentLanguage:code;
            Texts.Load(Folder,language);
            tabs=new[]{Texts.T("城市"),Texts.T("景观"),Texts.T("离线缓存"),Texts.T("地标"),Texts.T("识图"),Texts.T("场地编辑")};
            modeNames=new[]{Texts.T("建筑避让"),Texts.T("城区接管"),Texts.T("全区接管")};
            qualityLabels=new[]{Texts.T("简化"),Texts.T("标准"),Texts.T("最高")};
            groups=new[]{Texts.T("建筑"),Texts.T("瀑布")};
            photoNote=Texts.T("选择本地照片或游戏截图，图像不会上传。");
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
                if(!streamPaused)UnityEngine.Debug.LogWarning("[ReCity] Five failed requests. Retrying every 30 s.");
                streamPaused=true;
                source.PollRetry();
            }else if(streamPaused){
                streamPaused=false;
                RefreshStreaming();
                UnityEngine.Debug.Log("[ReCity] Streaming resumed");
            }
        }
        void PersistStreaming(){
            PlayerPrefs.SetInt(Preference+"online",online?1:0);
            PlayerPrefs.DeleteKey(Preference+"streamPaused");
            PlayerPrefs.Save();
        }
        void StreamingToggle(){
            bool next=GUILayout.Toggle(online,Texts.T("允许串流"));
            if(next!=online){
                source.Online=next;
                online=next;
                streamPaused=false;
                if(next)RefreshStreaming();
                PersistStreaming();
            }
            if(streamPaused)GUILayout.Label(Texts.T("连续五次串流失败，每 30 秒自动重试一次。"));
        }
        long cap;
        string input,quotaNote="",filter="";
        int page,group;
        Mark picked=Landmark.All[0];
        Process photo;
        DateTime previousResult;
        string photoNote=Texts.T("选择本地照片或游戏截图，图像不会上传。");
        static string ResultFile=>Path.Combine(Folder,"PhotoResult.txt");
        readonly List<KeyValuePair<Mark,string>> results=new List<KeyValuePair<Mark,string>>();
        void LoadPanel(){
            Localize(PlayerPrefs.GetString(Preference+"language","auto"));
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
                string dir=Path.Combine(KSPUtil.ApplicationRootPath,"ReCityPhoto"),exe=Path.Combine(dir,"ReCityPhoto.exe");
                if(!File.Exists(exe)){photoNote=Texts.T("未找到 KSP 根目录下的 ReCityPhoto 工具。");return;}
                previousResult=File.GetLastWriteTimeUtc(ResultFile);
                photo=Process.Start(new ProcessStartInfo(exe,"--language "+Texts.Language+" --quiet --output \""+ResultFile+"\""){WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true});
                results.Clear();photoNote=Texts.T("等待选图或本地识别…");
            } catch(Exception e){photoNote=e.Message;}
        }
        void CheckPhoto(){
            if(photo==null)return;
            try{
                if(!photo.HasExited)return;
                int exit=photo.ExitCode;photo.Dispose();photo=null;
                if(exit!=0)photoNote=Texts.T("识别失败，请更换照片再试。");
                else if(previousResult==File.GetLastWriteTimeUtc(ResultFile))photoNote=Texts.T("已取消，保留上次结果。");
                else LoadResult();
            }catch(Exception e){photo?.Dispose();photo=null;photoNote=e.Message;}
        }
        void LoadResult(){
            results.Clear();
            try{
                if(!File.Exists(ResultFile)){photoNote=Texts.T("暂无本地识别记录。");return;}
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
                photoNote=results.Count==0?Texts.T("没有已收录的候选。"):(weak?Texts.T("匹配偏弱，请仔细核对。"):"")+Texts.T("分数仅表示相对匹配度，点击确认目标。");
            }catch(Exception e){photoNote=e.Message;}
        }
        void Window(int id){
            GUILayout.BeginHorizontal();
            GUILayout.Label(status+"     "+areas.Count+Texts.T(" 块    ")+jobs.Count+Texts.T(" 加载中    ")+areas.Sum(a=>a.Buildings)+Texts.T(" 栋"));
            GUILayout.FlexibleSpace();
            if(GUILayout.Button(Texts.T("定位"))){languages=false;groundPick=false;page=6;scroll=Vector2.zero;RangeLock(false);}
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
            SetToolbarVisible(GUILayout.Toggle(showButton,Texts.T("工具栏按钮")));
            if(GUILayout.Button(Texts.T("重新贴地")))Reload();
            if(GUILayout.Button(Texts.T("保存并关闭"))){Save();SetPanel(false);}
            GUILayout.EndHorizontal();
            GUI.DragWindow(new Rect(0,0,640,25));
        }
        string rangeEntry;
        bool invalidRange,rangeLocked;
        const string RangeControl="ReCity.BuildingRange";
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
            GUILayout.Label(Texts.T("建筑渲染范围")+"    "+(buildingRange==0?"3 × 3":buildingRange+" m"));
            GUILayout.FlexibleSpace();
            bool enter=Event.current.type==EventType.KeyDown && GUI.GetNameOfFocusedControl()==RangeControl &&
                (Event.current.keyCode==KeyCode.Return || Event.current.keyCode==KeyCode.KeypadEnter);
            if(enter)Event.current.Use();
            GUI.SetNextControlName(RangeControl);
            var next=GUILayout.TextField(rangeEntry,20,GUILayout.Width(112));
            if(next!=rangeEntry){rangeEntry=next;invalidRange=false;}
            if(GUILayout.Button(Texts.T("应用")) || enter){
                if(BuildingRange.TryMetres(rangeEntry,out int value))SetBuildingRange(value,true);
                else invalidRange=true;
            }
            if(GUILayout.Button(Texts.T("默认范围")))SetBuildingRange(0,true);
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
            GUILayout.Label(Texts.T("地标 ")+areas.Sum(a=>a.Landmarks)+Texts.T("    路段 ")+areas.Sum(a=>a.Routes)+Texts.T("    影像补楼 ")+areas.Sum(a=>a.Inferred));
            GUILayout.Label(Texts.T("市政测高 ")+areas.Sum(a=>a.Survey)+Texts.T("    激光雷达 ")+areas.Sum(a=>a.Laser)+Texts.T("    估高 ")+areas.Sum(a=>a.Estimated));
            GUILayout.BeginHorizontal();
            show=GUILayout.Toggle(show,Texts.T("启用"));blocks=GUILayout.Toggle(blocks,Texts.T("普通建筑"));roads=GUILayout.Toggle(roads,Texts.T("道路"));
            GUILayout.EndHorizontal();
            DistanceControls();
            GUILayout.BeginHorizontal();
            GUILayout.Label(Texts.T("建筑结构复杂度"));
            int selectedDetail=GUILayout.Toolbar(complexity,qualityLabels);
            GUILayout.EndHorizontal();
            if(selectedDetail!=complexity){
                complexity=selectedDetail;
                PlayerPrefs.SetInt(Preference+"complexity",complexity);
                PlayerPrefs.Save();
                Reload();
            }
            GUILayout.Label(Texts.T("模型细节不影响建筑加载范围。"));
            StreamingToggle();
            GUILayout.BeginHorizontal();
            animals=GUILayout.Toggle(animals,Texts.T("区域动物"));
            if(animals)GUILayout.Label(Texts.T("可见动物")+" "+wildlife.Visible+"    "+Texts.T("死亡")+" "+wildlife.Killed);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();traffic=GUILayout.Toggle(traffic,Texts.T("动态交通"));
            GUILayout.Label(Texts.T("汽车 ")+cars.Cars+Texts.T("    自行车 ")+cars.Bikes+Texts.T("    批次 ")+(cars.Calls+pedestrians.Calls));GUILayout.EndHorizontal();
            if(traffic){
                GUILayout.BeginHorizontal();
                walk=GUILayout.Toggle(walk,Texts.T("行人")+"  "+(walk?pedestrians.Count:0));
                GUILayout.Label(Texts.T("撞倒")+"  "+roadContacts.Count);GUILayout.EndHorizontal();
            }
            GUILayout.Label(Texts.T("路灯")+"  "+areas.Sum(area=>area.Lamps));
            GUILayout.BeginHorizontal();lite=GUILayout.Toggle(lite,Texts.T("性能优先"));
            GUILayout.Label(Texts.T("草木及车辆 ")+(cars.Triangles+pedestrians.Triangles+(mode>0 && bridge.Ready && active?grove.Faces:0))+Texts.T(" 三角面"));GUILayout.EndHorizontal();
            if(lens.Installed){
                direct=GUILayout.Toggle(direct,Texts.T("跟随 ReCam 镜头   ")+(aimed?Texts.T("目标 ")+(lens.Range/1000).ToString("0.00")+" km":Texts.T("镜头周边")));
                if(aimed)GUILayout.Label(lens.Millimetres.ToString("0.#")+" mm    "+lens.Lat.ToString("F5")+"    "+lens.Lon.ToString("F5")+Texts.T("    细节 ×")+view.Zoom.ToString("0.0"));
            }
            GUILayout.BeginHorizontal();
            bool oldGui=GUI.enabled;
            GUI.enabled=oldGui && !damage;
            bool solid=GUILayout.Toggle(solidBuildings,Texts.T("低速实体碰撞"));
            GUI.enabled=oldGui;
            if(solid!=solidBuildings){
                solidBuildings=solid;
                if(!solid)solids.Clear();
                PlayerPrefs.SetInt(Preference+"solidBuildings",solid?1:0);
                PlayerPrefs.Save();
            }
            if(solidBuildings)GUILayout.Label(damage || solids.Paused?Texts.T("实体碰撞已自动暂停"):Texts.T("碰撞体")+"  "+solids.Count);
            GUILayout.EndHorizontal();
            if(damage)GUILayout.Label(Texts.T("损毁模式下建筑不会撞坏载具。关闭损毁后可启用实体碰撞。"));
            else if(solidBuildings)GUILayout.Label(Texts.T("低速时启用附近建筑的实体碰撞。")+"  ≤ 50 m/s");
            GUILayout.BeginHorizontal();damage=GUILayout.Toggle(damage,Texts.T("建筑受撞破坏")+"  ·  "+destruction.Total+Texts.T(" 栋"));
            if(damage && solids.Count>0)solids.Clear();
            if(GUILayout.Button(Texts.T("修复全部"))){destruction.Reset(areas);TreeContacts.Reset(areas);wildlife.Reset();roadContacts.Reset(areas);}GUILayout.EndHorizontal();
            if(damage){
                GUILayout.BeginHorizontal();
                GUILayout.Label(Texts.T("损毁真实程度"));
                int quality=GUILayout.Toolbar(damageQuality,qualityLabels);
                if(quality!=damageQuality){
                    damageQuality=quality;
                    PlayerPrefs.SetInt(Preference+"damageQuality",quality);
                    PlayerPrefs.Save();
                }
                GUILayout.EndHorizontal();
                GUILayout.Label(Texts.T("所有建筑可损毁，高楼从顶部依次坍塌。"));
                if(armory!=null && armory.Available){
                    GUILayout.BeginHorizontal();
                    bdaDamage=GUILayout.Toggle(bdaDamage,Texts.T("BDArmory 建筑伤害"));
                    if(bdaDamage && destruction.Maximum>0){
                        string target=destruction.Target;
                        GUILayout.Label((string.IsNullOrEmpty(target)?"":Texts.Name(target,target)+" · ")+Texts.T("最近命中剩余耐久")+
                            "  "+Mathf.CeilToInt(destruction.Remaining)+" / "+Mathf.CeilToInt(destruction.Maximum));
                    }
                    GUILayout.EndHorizontal();
                }
            }
            bool old=GUILayout.Toggle(classic,Texts.T("纽约旧世贸双塔   ·   替换现代世贸一号楼"));
            if(old!=classic){
                classic=old;lens.Targets=classic?history:Landmark.All;
                if(picked.ModernPlaza || Classic.Towers.Contains(picked))picked=classic?Classic.Towers[0]:Landmark.All.First(l=>l.Id=="WTC");
                Reload();
            }
            if(osm)GUILayout.Label(Texts.T("检测到 OSMRoads，重影时可用 Alt+O 关闭其楼和路。"));
        }
        void NaturePanel(){
            GUILayout.Label(bridge.Ready?Texts.T("Parallax 地形保留     GPU 过滤 ")+bridge.Passes+Texts.T("   待刷新 ")+bridge.Waiting:Texts.T("未接入 Parallax 散布 · 接管关闭"));
            GUI.enabled=bridge.Ready;
            int next=GUILayout.Toolbar(mode,modeNames);GUI.enabled=true;
            if(next!=mode){mode=next;bridge.Mode=mode;foreach(var a in areas)bridge.Changed(a);}
            GUILayout.Label(mode==0?Texts.T("保留原生植被，避开楼体和道路。"):mode==1?Texts.T("接管已标记的城区、林地及草地。"):Texts.T("接管已加载地块内的草木和小石头。"));
            if(mode>0 && bridge.Ready && active)GUILayout.Label(Texts.T("树 ")+grove.Trees+Texts.T("    近景 ")+grove.Near+Texts.T("    草石 ")+grove.Grass+Texts.T("    批次 ")+grove.DrawCalls);
            GUILayout.Space(8);
            waterfalls=GUILayout.Toggle(waterfalls,Texts.T("瀑布和水雾   ·   ")+falls.Status);
            GUILayout.Label(Texts.T("status.snowTitle")+"   ·   "+Texts.T(snow.Status));
            reflections=GUILayout.Toggle(reflections,Texts.T("近景街区反射")+(lite?Texts.T("   ·   性能模式下暂停"):""));
            if(reflections && !lite)GUILayout.Label(cloudMirror.Live?Texts.T("已采集天空")+(falls.Ready?Texts.T(" · ReAtmo 已启用"):""):Texts.T("天空使用环境贴图"));
            GUILayout.BeginHorizontal();GUILayout.Label(Texts.T("夜灯  ")+level.ToString("0.0")+"×",GUILayout.Width(130));
            level=GUILayout.HorizontalSlider(level,0,3);GUILayout.EndHorizontal();
        }
        void ApplyQuota(string value){
            if(!long.TryParse(value.Trim(),NumberStyles.None,Inv,out long mib)){
                quotaNote=Texts.T("请输入非负整数。原设置未改变。");return;
            }
            cap=mib;input=cap.ToString(Inv);source.CapacityMiB=cap;
            PlayerPrefs.SetString(Preference+"quotaMiB",input);PlayerPrefs.Save();
            quotaNote=cap==0?Texts.T("已保存，不限容量。"):Texts.T("已保存 ")+input+" MiB";
        }
        void CachePanel(){
            StreamingToggle();
            GUILayout.Label(Texts.T("缓存 ")+source.CachedTiles+Texts.T(" 块    ")+(source.CachedBytes/1048576d).ToString("N1")+" MiB   /   "+(cap==0?Texts.T("不限"):cap+" MiB"));
            GUILayout.BeginHorizontal();GUILayout.Label(Texts.T("容量 MiB"),GUILayout.Width(115));input=GUILayout.TextField(input,GUILayout.MinWidth(74));
            if(GUILayout.Button(Texts.T("应用")))ApplyQuota(input);
            if(GUILayout.Button(Texts.T("不限")))ApplyQuota("0");
            if(GUILayout.Button(Texts.T("默认")))ApplyQuota("8192");
            GUILayout.EndHorizontal();
            GUILayout.Label(Texts.T("默认 8192 MiB。0 表示不限。缩小容量将优先淘汰久未使用的地图，随包数据独立保留。"));
            if(quotaNote!="")GUILayout.Label(quotaNote);
            var v=FlightGlobals.ActiveVessel;
            if(aimed)Prefetch(Texts.T("镜头周边"),lens.Lat,lens.Lon);
            else if(v && v.mainBody==earth)Prefetch(Texts.T("载具周边"),v.latitude,(v.longitude%360+540)%360-180);
            Prefetch(LocalName(picked),picked.Lat,picked.Lon);
            Progress();
            if(!string.IsNullOrEmpty(source.CacheError))GUILayout.Label(source.CacheError);
        }
        void Prefetch(string label,double lat,double lon){
            GUILayout.BeginHorizontal();GUILayout.Label(label);
            GUI.enabled=online && source.Online && !source.Prefetching;
            if(GUILayout.Button(Texts.T("缓存 3×3"),GUILayout.Width(130)))source.Prefetch(lat,lon,1);
            if(GUILayout.Button(Texts.T("缓存 5×5"),GUILayout.Width(130)))source.Prefetch(lat,lon,2);
            GUI.enabled=true;GUILayout.EndHorizontal();
        }
        void Progress(){
            if(!online)GUILayout.Label(Texts.T("已禁止串流，仅使用本地数据。"));
            if(source.PrefetchStatus!="")GUILayout.Label(source.PrefetchStatus);
            if(source.Prefetching && GUILayout.Button(Texts.T("停止预缓存")))source.CancelPrefetch();
        }
        void Guide(){
            string lat=picked.Lat.ToString("F6",Inv),lon=picked.Lon.ToString("F6",Inv);
            Prefetch(LocalName(picked),picked.Lat,picked.Lon);
            GUILayout.BeginHorizontal();
            if(GUILayout.Button(Texts.T("复制纬度   ")+lat))GUIUtility.systemCopyBuffer=lat;
            if(GUILayout.Button(Texts.T("复制经度   ")+lon))GUIUtility.systemCopyBuffer=lon;
            GUILayout.EndHorizontal();
            if(Classic.Towers.Contains(picked) && !classic)GUILayout.Label(Texts.T("双塔未启用。可在城市页开启。"));
            if(picked.ModernPlaza && classic)GUILayout.Label(Texts.T("当前为旧世贸双塔模式。"));
            if(waterSites.Contains(picked))GUILayout.Label(Texts.T("瀑布   ·   ")+(waterfalls?falls.Status:Texts.T("已关闭")));
            Progress();
            group=GUILayout.Toolbar(group,groups);
            GUILayout.BeginHorizontal();GUILayout.Label(Texts.T("筛选"),GUILayout.Width(75));filter=GUILayout.TextField(filter);
            if(GUILayout.Button(Texts.T("清除"),GUILayout.Width(88)))filter="";GUILayout.EndHorizontal();
            foreach(var l in group==0?lens.Targets:waterSites){
                if(filter!="" && LocalName(l).IndexOf(filter,StringComparison.OrdinalIgnoreCase)<0 && l.Id.IndexOf(filter,StringComparison.OrdinalIgnoreCase)<0)continue;
                if(GUILayout.Button(LocalName(l)+"     "+l.Height.ToString("0.#")+" m")){picked=l;scroll=Vector2.zero;}
            }
        }
        void VisionPanel(){
            recognise=GUILayout.Toggle(recognise,Texts.T("按镜头画面优先加载地面   ·   ")+(recognise?scene.Status:Texts.T("关闭")));
            bool use=GUILayout.Toggle(imagery,Texts.T("从本地影像识别数据补充楼体和植被"));
            if(use!=imagery){imagery=use;source.EnableRoofs=imagery && satellite;Reload();}
            GUI.enabled=imagery;
            bool useSatellite=GUILayout.Toggle(satellite,Texts.T("卫星影像补楼"));
            GUI.enabled=true;
            if(useSatellite!=satellite){
                satellite=useSatellite;
                source.EnableRoofs=satellite && imagery;
                PlayerPrefs.SetInt(Preference+"satellite",satellite?1:0);
                PlayerPrefs.Save();
                Reload();
            }
            if(satellite && imagery){
                GUILayout.Label(Texts.T("已识别建筑")+"  "+areas.Sum(area=>area.StreamedBuildings)+
                    (roofsJob==null?"":"    "+Texts.T("正在读取影像")));
                if(source.ImageryService.Length>0)GUILayout.Label(Texts.T("影像来源")+"   "+source.ImageryService);
            }
            GUILayout.Label(Texts.T("覆盖区内优先使用测绘轮廓。照片仅在本机搜索地标，确认后可预缓存周边地图。"));
            GUILayout.BeginHorizontal();GUI.enabled=photo==null;
            if(GUILayout.Button(Texts.T("选择照片或截图")))StartPhoto();
            if(GUILayout.Button(Texts.T("读取上次结果")))LoadResult();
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
