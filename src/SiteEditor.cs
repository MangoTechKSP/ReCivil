using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ReCity {
    public sealed partial class Flight {
        [Serializable] sealed class SiteFile {
            public List<PlacedSite> Sites=new List<PlacedSite>();
        }
        static string SitePath=>Path.Combine(KSPUtil.ApplicationRootPath,"ReCityUser","sites.json");
        readonly List<PlacedSite> savedSites=new List<PlacedSite>();
        List<PlacedSite> undoSites;
        PlacedSite previewSite;
        string editId,deleteId,siteNote="",siteName="",siteLat="",siteLon="",siteAsset="",modelPath="",assetFilter="";
        float siteRadius=55,siteScale=1,siteAngle;
        bool groundPick,siteLevel,libraryOpen,siteReadError,siteStarted;
        int libraryPage;
        static readonly string[] GeneralAssets={"","oak","pine","palm"};
        static readonly string[] AssetKeys={"仅清场","阔叶树","松树","棕榈树"};

        void LoadSites(){
            try{
                if(!File.Exists(SitePath))return;
                var saved=JsonUtility.FromJson<SiteFile>(File.ReadAllText(SitePath));
                if(saved?.Sites==null)throw new InvalidDataException(SitePath);
                var ids=new HashSet<string>();
                foreach(var site in saved.Sites){
                    if(site==null || string.IsNullOrEmpty(site.Id) || !ids.Add(site.Id) ||
                       !ValidSite(site) || site.Asset==null)throw new InvalidDataException(SitePath);
                }
                savedSites.AddRange(saved.Sites);
            }catch(Exception ex){
                siteReadError=true;
                siteNote=ex.Message;
            }
        }
        static bool ValidSite(PlacedSite site){
            return Math.Abs(site.Lat)<84.9 && Math.Abs(site.Lon)<=180 &&
                site.Scale>=.05f && site.Scale<=10 && site.Radius>=0 && site.Radius<=800 &&
                Math.Abs(site.Angle)<=360 && Math.Abs(site.Elevation)<20000;
        }
        PlacedSite[] SitesFor(Grid grid){
            if(savedSites.Count==0 && previewSite==null)return null;
            var sites=new List<PlacedSite>();
            void include(PlacedSite site){
                var p=grid.Local(site.Lat,site.Lon);
                if(Math.Max(Math.Abs(p.x),Math.Abs(p.y))<=grid.Size*.5f+site.Radius+20)sites.Add(site);
            }
            foreach(var site in savedSites)if(site.Id!=previewSite?.Id)include(site);
            if(previewSite!=null)include(previewSite);
            return sites.Count>0?sites.ToArray():null;
        }
        void StoreSites(List<PlacedSite> sites,bool undo=false){
            if(siteReadError)return;
            string path=SitePath;
            string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(temp,JsonUtility.ToJson(new SiteFile{Sites=sites},true));
                if(File.Exists(path))File.Replace(temp,path,path+".bak");
                else File.Move(temp,path);
            }catch(Exception ex){
                siteNote=ex.Message;
                return;
            }finally{
                try{if(File.Exists(temp))File.Delete(temp);}catch(IOException){}
            }
            undoSites=undo?null:new List<PlacedSite>(savedSites);
            savedSites.Clear();
            savedSites.AddRange(sites);
            deleteId=null;
            previewSite=null;
            if(undo || !savedSites.Any(s=>s.Id==editId))editId=null;
            siteNote=Texts.T(undo?"已撤销":"已保存");
            Reload();
        }
        void LocateSite(double latitude,double longitude){
            siteLat=latitude.ToString("F6",Inv);
            siteLon=((longitude%360+540)%360-180).ToString("F6",Inv);
            groundPick=false;
            siteNote="";
        }
        bool AimSite(Vector3 screen){
            var camera=FlightCamera.fetch?.mainCamera;
            if(!camera)return false;
            var ray=camera.ScreenPointToRay(screen);
            if(!Physics.Raycast(ray,out var hit,50000,1<<15,QueryTriggerInteraction.Ignore))return false;
            LocateSite(earth.GetLatitude(hit.point),earth.GetLongitude(hit.point));
            return true;
        }
        void PickSitePoint(){
            if(!groundPick)return;
            if(Input.GetKeyDown(KeyCode.Escape)){groundPick=false;siteNote=Texts.T("已取消");return;}
            Vector3 mouse=Input.mousePosition;
            if(Input.GetMouseButtonDown(0) && !rect.Contains(new Vector2(mouse.x,Screen.height-mouse.y))){
                if(!AimSite(mouse))siteNote=Texts.T("请先选择地面");
            }
        }
        void BeginSite(PlacedSite site=null){
            if(previewSite!=null){previewSite=null;Reload();}
            editId=site?.Id;
            siteName=site?.Label??(Texts.T("场地")+" "+(savedSites.Count+1));
            siteAsset=site?.Asset??"";
            siteRadius=site?.Radius??55;
            siteLevel=site?.Level??false;
            siteScale=site?.Scale??1;
            siteAngle=site?.Angle??0;
            modelPath=site?.Path??"";
            libraryOpen=groundPick=false;
            deleteId=null;
            var vessel=FlightGlobals.ActiveVessel;
            if(site!=null)LocateSite(site.Lat,site.Lon);
            else if(vessel)LocateSite(vessel.latitude,vessel.longitude);
            scroll=Vector2.zero;
            siteStarted=true;
        }
        float SamplePad(double lat,double lon,float radius){
            // Sample the real terrain at the centre and along concentric rings.
            double high=earth.TerrainAltitude(lat,lon,true),low=high;
            int rings=Mathf.Clamp(Mathf.CeilToInt(radius/30),2,12);
            double east=Grid.Rad*Grid.R*Math.Cos(lat*Grid.Rad);
            for(int ring=1;ring<=rings;ring++){
                int samples=ring*6;
                double distance=radius*ring/rings;
                for(int i=0;i<samples;i++){
                    double angle=2*Math.PI*i/samples;
                    double y=lat+Math.Sin(angle)*distance/(Grid.R*Grid.Rad);
                    double x=lon+Math.Cos(angle)*distance/east;
                    double height=earth.TerrainAltitude(y,(x+540)%360-180,true);
                    low=Math.Min(low,height);high=Math.Max(high,height);
                }
            }
            if(high-low>Math.Max(12,radius*.55f))throw new InvalidDataException(Texts.T("地面过陡，请缩小半径"));
            return (float)Math.Max(0,high)+1.5f;
        }
        void ApplySite(bool preview){
            try{
                if(!double.TryParse(siteLat,System.Globalization.NumberStyles.Float,Inv,out double lat) ||
                   !double.TryParse(siteLon,System.Globalization.NumberStyles.Float,Inv,out double lon))
                    throw new ArgumentException(Texts.T("坐标或参数无效"));
                if(string.IsNullOrWhiteSpace(siteName))throw new ArgumentException(Texts.T("请输入名称"));
                var record=new PlacedSite{Id=editId??Guid.NewGuid().ToString("N"),Label=siteName.Trim(),Asset=siteAsset,
                    Path=siteAsset=="obj"?modelPath.Trim().Trim('"'):"",Lat=lat,Lon=lon,
                    Radius=siteRadius,Level=siteLevel,Angle=siteAngle,Scale=siteScale};
                if(!ValidSite(record) || ((siteLevel || siteAsset=="") && siteRadius<1))
                    throw new ArgumentException(Texts.T("坐标或参数无效"));
                if(record.Asset=="obj"){
                    if(!File.Exists(record.Path) || !string.Equals(Path.GetExtension(record.Path),".obj",StringComparison.OrdinalIgnoreCase))
                        throw new FileNotFoundException(Texts.T("请先选择模型"));
                    record.Path=Path.GetFullPath(record.Path);
                    ModelImport.Load(record.Path,new Batch(),new Batch(),siteScale,Vector3.zero,0);
                }
                if(record.Level)record.Elevation=SamplePad(lat,lon,siteRadius);
                if(!ValidSite(record))throw new ArgumentException(Texts.T("坐标或参数无效"));
                editId=record.Id;
                if(preview){
                    previewSite=record;
                    siteNote=Texts.T("预览仅在场地附近可见");
                    Reload();
                }else{
                    var next=savedSites.Where(s=>s.Id!=record.Id).ToList();
                    next.Add(record);
                    StoreSites(next);
                }
            }catch(Exception ex){siteNote=ex.GetBaseException().Message;}
        }
        string AssetName(string id){
            if(id=="obj")return "OBJ";
            int index=Array.IndexOf(GeneralAssets,id);
            if(index>=0)return Texts.T(AssetKeys[index]);
            var mark=Landmark.All.Concat(Classic.Towers).FirstOrDefault(m=>m.Id==id);
            return mark==null?id:LocalName(mark);
        }
        void AssetLibrary(){
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.BeginHorizontal();
            string search=GUILayout.TextField(assetFilter,48);
            if(search!=assetFilter){assetFilter=search;libraryPage=0;}
            if(GUILayout.Button(Texts.T("清除"),GUILayout.Width(86))){assetFilter="";libraryPage=0;}
            GUILayout.EndHorizontal();
            var choices=Landmark.All.Concat(Classic.Towers).Where(m=>
                LocalName(m).IndexOf(assetFilter,StringComparison.OrdinalIgnoreCase)>=0 ||
                m.Id.IndexOf(assetFilter,StringComparison.OrdinalIgnoreCase)>=0).ToArray();
            int pages=Math.Max(1,(choices.Length+7)/8);
            libraryPage=Math.Min(libraryPage,pages-1);
            var slice=choices.Skip(libraryPage*8).Take(8).ToArray();
            if(slice.Length>0){
                int chosen=GUILayout.SelectionGrid(-1,slice.Select(LocalName).ToArray(),2);
                if(chosen>=0){
                    siteAsset=slice[chosen].Id;
                    libraryOpen=false;
                }
            }
            GUILayout.BeginHorizontal();
            if(GUILayout.Button("‹",GUILayout.Width(55)))libraryPage=(libraryPage+pages-1)%pages;
            GUILayout.FlexibleSpace();GUILayout.Label((libraryPage+1)+" / "+pages);GUILayout.FlexibleSpace();
            if(GUILayout.Button("›",GUILayout.Width(55)))libraryPage=(libraryPage+1)%pages;
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }
        static float SiteSlider(string label,float value,float min,float max,float step,string suffix){
            GUILayout.BeginHorizontal();
            GUILayout.Label(Texts.T(label),GUILayout.Width(145));
            float next=GUILayout.HorizontalSlider(value,min,max,GUILayout.MinWidth(112));
            GUILayout.Label(value.ToString("0.##",Inv)+suffix,GUILayout.Width(84));
            GUILayout.EndHorizontal();
            return Mathf.Clamp(Mathf.Round(next/step)*step,min,max);
        }
        void SitePanel(){
            if(siteReadError){GUILayout.Label(siteNote);return;}
            if(!siteStarted)BeginSite();
            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.BeginHorizontal();
            GUILayout.Label(Texts.T("场地名称"),GUILayout.Width(120));
            siteName=GUILayout.TextField(siteName,60);
            if(GUILayout.Button(Texts.T("新建场地")))BeginSite();
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            var vessel=FlightGlobals.ActiveVessel;
            if(GUILayout.Button(Texts.T("载具位置")) && vessel)LocateSite(vessel.latitude,vessel.longitude);
            if(GUILayout.Button(Texts.T("镜头目标"))){
                if(aimed)LocateSite(lens.Lat,lens.Lon);
                else if(!AimSite(new Vector3(Screen.width*.5f,Screen.height*.5f,0)))siteNote=Texts.T("请先选择地面");
            }
            if(GUILayout.Button(Texts.T("地标位置")))LocateSite(picked.Lat,picked.Lon);
            if(GUILayout.Button(Texts.T("点选地面")))groundPick=!groundPick;
            GUILayout.EndHorizontal();
            if(groundPick)GUILayout.Label(Texts.T("单击地面选址，Esc 取消"));
            GUILayout.BeginHorizontal();
            GUILayout.Label(Texts.T("纬度"));siteLat=GUILayout.TextField(siteLat,20,GUILayout.MinWidth(104));
            GUILayout.Label(Texts.T("经度"));siteLon=GUILayout.TextField(siteLon,20,GUILayout.MinWidth(104));
            GUILayout.EndHorizontal();
            siteRadius=SiteSlider("清场半径",siteRadius,0,800,1," m");
            siteLevel=GUILayout.Toggle(siteLevel,Texts.T("整平地面"));
            GUILayout.EndVertical();

            GUILayout.BeginVertical(GUI.skin.box);
            GUILayout.Label(Texts.T("当前资源")+"    "+AssetName(siteAsset));
            GUILayout.BeginHorizontal();
            if(GUILayout.Button(Texts.T("内置资源")))libraryOpen=!libraryOpen;
            if(GUILayout.Button(Texts.T("导入模型")+" · OBJ")){siteAsset="obj";libraryOpen=false;}
            GUILayout.EndHorizontal();
            int general=GUILayout.Toolbar(Array.IndexOf(GeneralAssets,siteAsset),AssetKeys.Select(key=>Texts.T(key)).ToArray());
            if(general>=0 && general<GeneralAssets.Length)siteAsset=GeneralAssets[general];
            if(libraryOpen)AssetLibrary();
            if(siteAsset=="obj"){
                modelPath=GUILayout.TextField(modelPath,2048);
                GUILayout.BeginHorizontal();
                if(GUILayout.Button(Texts.T("选择文件"))){
                    try{
                        string selected=ModelDialog.Open(Texts.T("选择文件"));
                        if(selected!=null)modelPath=selected;
                    }catch(Exception ex){siteNote=ex.Message;}
                }
                if(GUILayout.Button(Texts.T("从剪贴板粘贴")))modelPath=GUIUtility.systemCopyBuffer;
                GUILayout.EndHorizontal();
                GUILayout.Label(Texts.T("支持同目录的 MTL 材质。"));
            }
            if(siteAsset!=""){
                siteScale=SiteSlider("缩放",siteScale,.05f,10,.05f,"×");
                siteAngle=SiteSlider("旋转",siteAngle,-180,180,1,"°");
            }
            GUILayout.EndVertical();
            if(previewSite!=null)GUILayout.Label(Texts.T("当前预览")+"   "+previewSite.Label);
            if(!string.IsNullOrEmpty(siteNote))GUILayout.Label(siteNote);
            GUILayout.BeginHorizontal();
            if(GUILayout.Button(Texts.T("预览")))ApplySite(true);
            if(previewSite!=null && GUILayout.Button(Texts.T("取消预览"))){previewSite=null;siteNote="";Reload();}
            if(GUILayout.Button(Texts.T("保存场地")))ApplySite(false);
            if(undoSites!=null && GUILayout.Button(Texts.T("撤销")))StoreSites(undoSites,true);
            GUILayout.EndHorizontal();
            GUILayout.Space(5);
            GUILayout.Label(Texts.T("已保存场地")+"   "+savedSites.Count);
            for(int i=0;i<savedSites.Count;i++){
                var site=savedSites[i];
                GUILayout.BeginHorizontal();
                if(GUILayout.Button(site.Label+"  ·  "+AssetName(site.Asset)))BeginSite(site);
                bool confirm=deleteId==site.Id;
                if(GUILayout.Button(Texts.T(confirm?"确认删除":"删除场地"),GUILayout.Width(134))){
                    if(confirm)StoreSites(savedSites.Where(item=>item.Id!=site.Id).ToList());
                    else deleteId=site.Id;
                }
                GUILayout.EndHorizontal();
            }
        }
    }
}
