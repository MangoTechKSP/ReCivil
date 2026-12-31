using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KSP.UI.Screens;
using UnityEngine;

namespace ReCivil {
    internal static class WindowChrome {
        static GUIStyle close;
        static GUISkin skin;
        internal static bool Close(float width){
            if(close==null || skin!=GUI.skin){
                skin=GUI.skin;
                close=new GUIStyle(skin.button){fontSize=17,fontStyle=FontStyle.Bold,
                    alignment=TextAnchor.MiddleCenter,padding=new RectOffset(),fixedWidth=0,fixedHeight=0};
            }
            return GUI.Button(new Rect(Mathf.Max(0,width-33),2,28,20),new GUIContent("×",Texts.T("Save & close")),close);
        }
        internal static void Drag(float width){GUI.DragWindow(new Rect(0,0,Mathf.Max(0,width-38),23));}
    }
    internal sealed class DeskGui : ILaunchCanvas {
        readonly GUIStyle label=new GUIStyle(GUI.skin.label){
            alignment=TextAnchor.MiddleLeft,clipping=TextClipping.Clip,wordWrap=false,richText=false,
            padding=new RectOffset(0,0,0,0)
        };
        readonly GUIStyle input=new GUIStyle(GUI.skin.textField){
            alignment=TextAnchor.MiddleLeft,fontSize=14,padding=new RectOffset(9,9,1,1)
        };
        // The browser and the departure columns share the same painter.
        readonly Dictionary<string,string> captions=new Dictionary<string,string>(StringComparer.Ordinal);
        readonly GUIContent measure=new GUIContent();
        int captionWidth;
        string SiteCaption(string name,int width){
            if(width!=captionWidth){captionWidth=width;captions.Clear();}
            if(captions.TryGetValue(name,out var cached))return cached;
            if(captions.Count>=96)captions.Clear();
            measure.text=name;
            if(label.CalcSize(measure).x<=width)return captions[name]=name;
            int low=0,high=name.Length;
            while(low+1<high){
                int mid=(low+high)/2;
                measure.text=name.Substring(0,mid)+"…";
                if(label.CalcSize(measure).x<=width)low=mid;
                else high=mid;
            }
            if(low>0 && char.IsHighSurrogate(name[low-1]))low--;
            return captions[name]=name.Substring(0,low).TrimEnd()+"…";
        }
        static Color Tint(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        public void Fill(int x,int y,int w,int h,int colour){
            if(Event.current.type!=EventType.Repaint)return;
            var old=GUI.color;GUI.color=Tint(colour);
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
            GUI.color=old;
        }
        public void Label(int x,int y,int w,int h,string text,int colour,int size,bool bold=false){
            if(Event.current.type!=EventType.Repaint)return;
            label.normal.textColor=Tint(colour);label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            label.fontSize=size;label.wordWrap=h>40;
            if(bold && size==13 && h==24)text=SiteCaption(text,w);
            GUI.Label(new Rect(x,y,w,h),text,label);
        }
        static int Hover(int colour){
            int r=Math.Min(255,(colour>>16)+8),g=Math.Min(255,((colour>>8)&255)+8),b=Math.Min(255,(colour&255)+8);
            return (r<<16)|(g<<8)|b;
        }
        public bool Button(int x,int y,int w,int h,string text,int background,int colour){
            var r=new Rect(x,y,w,h);
            bool over=r.Contains(Event.current.mousePosition);
            Fill(x,y,w,h,over?Hover(background):background);
            bool click=GUI.Button(r,GUIContent.none,GUIStyle.none);
            if(click)GUI.FocusControl(null);
            if(text.Length!=0){
                label.alignment=TextAnchor.MiddleCenter;
                Label(x+2,y,w-4,h,text,colour,text.Length==1?19:13,true);
                label.alignment=TextAnchor.MiddleLeft;
            }
            return click;
        }
        public string Input(int x,int y,int w,string key,string value,string hint){
            GUI.SetNextControlName(key);
            string result=GUI.TextField(new Rect(x,y,w,32),value,80,input);
            if(result.Length==0 && GUI.GetNameOfFocusedControl()!=key)Label(x+10,y,w-20,32,hint,0x98adbf,13);
            return result;
        }
        internal static bool Typing=>GUI.GetNameOfFocusedControl()==DestinationBrowser.Field || GUI.GetNameOfFocusedControl()=="ReCivil.PadQuery" || GUI.GetNameOfFocusedControl()=="ReCivil.AirQuery";
        void HandleNavigation(LaunchDesk desk){
            var e=Event.current;
            if(e.type==EventType.KeyDown && Typing && string.IsNullOrEmpty(UnityEngine.Input.compositionString) &&
               (e.keyCode==KeyCode.Escape || e.keyCode==KeyCode.Return || e.keyCode==KeyCode.KeypadEnter)){
                if(e.keyCode!=KeyCode.Escape)
                    desk.Inspect(GUI.GetNameOfFocusedControl()=="ReCivil.PadQuery"?desk.Pads:desk.Airports);
                GUI.FocusControl(null);e.Use();return;
            }
            var point=e.mousePosition;
            if(point.y<136 || point.y>=406 || !string.IsNullOrEmpty(UnityEngine.Input.compositionString))return;
            var col=point.x>=10 && point.x<416?desk.Airports:point.x>=426 && point.x<832?desk.Pads:null;
            if(col==null)return;
            int page=col.Page;
            // Allow the parent scroll view to reach long runway lists, even
            // over the results. Shift+wheel is reserved for the hovered list.
            if(e.type==EventType.ScrollWheel && e.shift && e.delta.y!=0)
                page+=e.delta.y>0?1:-1;
            else if(e.type==EventType.KeyDown && !Typing && !e.alt && !e.control){
                if(e.keyCode==KeyCode.PageDown)page++;
                else if(e.keyCode==KeyCode.PageUp)page--;
                else if(e.keyCode==KeyCode.Home)page=0;
                else if(e.keyCode==KeyCode.End)page=col.Pages-1;
                else return;
            }else return;
            if(desk.Navigate(col,page))e.Use();
        }
        internal LaunchEntry LayoutDetail{get;private set;}
        internal bool LayoutEnabled{get;private set;}
        internal void Paint(LaunchDesk desk){
            // Detail rows are GUILayout controls. A click can change the
            // selection or its enabled state while the old tree is drawing.
            if(Event.current.type==EventType.Layout){
                LayoutDetail=desk.Detail;
                LayoutEnabled=LayoutDetail!=null &&
                    (LayoutDetail.Pad==null?desk.Airports:desk.Pads).Enabled.Contains(LayoutDetail.Id);
            }
            Rect area=GUILayoutUtility.GetRect(LaunchDesk.Width,LaunchDesk.Height,GUILayout.ExpandWidth(false));
            GUI.BeginGroup(area);
            try{HandleNavigation(desk);desk.Draw(this);}finally{GUI.EndGroup();}
        }
    }

    internal static class LaunchCatalog {
        static Task<LaunchDirectory> airports;
        internal static Task<LaunchDirectory> Read(bool retry=false){
            if(airports!=null && (!retry || !airports.IsCompleted ||
                airports.Status==TaskStatus.RanToCompletion && airports.Result.Error==null))return airports;
            // A repaired file also needs to re-register previous opt-ins.
            if(airports!=null)LaunchSettings.Invalidate();
            string root=AirportSites.DataFolder;
            return airports=Task.Run(()=>LaunchDirectory.ReadAirports(root));
        }
        internal static LaunchDesk Create(LaunchDirectory directory,HashSet<string> air,HashSet<string> pads){
            return new LaunchDesk(directory,new LaunchDirectory(RocketPad.All),air,pads,
                LaunchSettings.Read("departures"),LaunchSettings.Aprons(),LaunchSettings.Read("padFavorites")){Changed=LaunchSettings.Save,Issue=AirportSites.Issue};
        }
    }

    public sealed partial class AirportSites {
        ApplicationLauncherButton deskButton;
        Texture2D icon;
        bool installed,visible,blocked,hidden,typing,resetFocus;
        Rect rect=new Rect(65,55,894,618);
        Vector2 scroll;
        LaunchDesk desk;
        readonly DestinationView destinations=new DestinationView();
        bool showDepartures;
        Place launchSelection;
        bool exitDepartures,openDepartures;
        DeskGui painter;
        Task<LaunchDirectory> directory;
        const string Lock="ReCivil.LaunchDesk";
        void InstallDesk(){
            installed=true;
            GameEvents.onGUIApplicationLauncherReady.Add(ShowIcon);
            GameEvents.onGUIApplicationLauncherDestroyed.Add(Forget);
            GameEvents.onHideUI.Add(HideUI);
            GameEvents.onShowUI.Add(ShowUI);
            if(ApplicationLauncher.Ready)ShowIcon();
        }
        // BeginGUI allocates layout groups even if OnGUI returns immediately.
        // The non-flight desk owns layout only while it can draw its window.
        bool deskLayout=true,deskReady;
        void DeskLayout(bool next){
            if(next==deskLayout)return;
            useGUILayout=next;
            deskLayout=next;deskReady=false;
        }
        void ResumeDesk(){
            if(installed && visible && !hidden && Application.isFocused)DeskLayout(true);
        }
        void HideUI(){hidden=true;ReleaseDesk();}
        void ShowUI(){hidden=false;ResumeDesk();}
        void Forget(){deskButton=null;CloseDesk();}
        void ShowIcon(){
            if(!installed || deskButton || !ApplicationLauncher.Instance)return;
            if(!icon)icon=Flight.MakeCityIcon();
            deskButton=ApplicationLauncher.Instance.AddModApplication(OpenDesk,CloseDesk,null,null,null,null,
                ApplicationLauncher.AppScenes.SPACECENTER|ApplicationLauncher.AppScenes.SPH|
                ApplicationLauncher.AppScenes.VAB|ApplicationLauncher.AppScenes.TRACKSTATION,icon);
        }
        void OpenDesk(){
            var code=PlayerPrefs.GetString(Pref+"language","en-us");
            Texts.Load(DataFolder,code=="auto"?KSP.Localization.Localizer.CurrentLanguage:code);
            var source=LaunchCatalog.Read(true);
            if(source!=directory)desk=null;
            directory=source;visible=true;resetFocus=true;
            showDepartures=exitDepartures=openDepartures=false;launchSelection=null;scroll=Vector2.zero;
            ResumeDesk();
        }
        void ReleaseDesk(){typing=false;resetFocus=true;SetBlock(false);DeskLayout(false);}
        void CloseDesk(){visible=false;ReleaseDesk();}
        void SetBlock(bool on){
            if(blocked==on)return;
            blocked=on;
            if(on)InputLockManager.SetControlLock(ControlTypes.ALLBUTCAMERAS,Lock);
            else InputLockManager.RemoveControlLock(Lock);
        }
        void OnEnable(){ResumeDesk();}
        void OnDisable(){ReleaseDesk();}
        void OnApplicationFocus(bool focused){if(focused)ResumeDesk();else ReleaseDesk();}
        void OnDestroy(){
            SetBlock(false);
            if(!installed)return;
            installed=false;
            GameEvents.onGUIApplicationLauncherReady.Remove(ShowIcon);
            GameEvents.onGUIApplicationLauncherDestroyed.Remove(Forget);
            GameEvents.onHideUI.Remove(HideUI);GameEvents.onShowUI.Remove(ShowUI);
            if(deskButton && ApplicationLauncher.Instance)ApplicationLauncher.Instance.RemoveModApplication(deskButton);
            if(icon)Destroy(icon);
        }
        void OnGUI(){
            if(!installed || !deskLayout)return;
            if(!visible || hidden || !Application.isFocused){ReleaseDesk();return;}
            // Reopening after Layout must wait for its own control tree.
            if(Event.current.type==EventType.Layout)deskReady=true;
            else if(!deskReady)return;
            rect=GUILayout.Window(GetInstanceID(),rect,DeskWindow,"ReCivil   /   "+Texts.T(showDepartures?"launch.title":"browse.title"),
                GUILayout.Width(Mathf.Min(Screen.width,894)),GUILayout.Height(Mathf.Min(Screen.height,618)));
            rect.x=Mathf.Clamp(rect.x,0,Mathf.Max(0,Screen.width-rect.width));
            rect.y=Mathf.Clamp(rect.y,0,Mathf.Max(0,Screen.height-rect.height));
            if(Event.current.type==EventType.Repaint)SetBlock(visible && (rect.Contains(Event.current.mousePosition)||typing));
        }
        void DeskWindow(int id){
            if(resetFocus){GUI.FocusControl(null);resetFocus=false;}
            float width=Mathf.Min(Screen.width,894);
            bool close=WindowChrome.Close(width);
            // Only swap the loading placeholder for controls at a layout boundary.
            if(desk==null && Event.current.type==EventType.Layout && directory!=null &&
               directory.Status==TaskStatus.RanToCompletion)
                desk=LaunchCatalog.Create(directory.Result,LaunchSettings.Airports(),LaunchSettings.Pads());
            if(Event.current.type==EventType.Layout){
                if(exitDepartures || !showDepartures && (openDepartures || launchSelection!=null)){
                    showDepartures=!exitDepartures;
                    if(exitDepartures){openDepartures=false;launchSelection=null;}
                    exitDepartures=false;
                    scroll=Vector2.zero;GUI.FocusControl(null);
                }
                if(showDepartures && desk!=null){
                    if(launchSelection!=null)desk.Select(launchSelection.Rocket,launchSelection.LaunchCode);
                    else if(openDepartures)desk.ShowAll();
                    launchSelection=null;openDepartures=false;
                }
            }
            if(painter==null)painter=new DeskGui();
            scroll=GUILayout.BeginScrollView(scroll,GUILayout.ExpandHeight(true));
            if(!showDepartures){
                destinations.Paint(painter,desk,false,width);
                if(destinations.Browser.DirectoryRequest)openDepartures=true;
                else if(destinations.Browser.LaunchRequest!=null)launchSelection=destinations.Browser.LaunchRequest;
                destinations.Browser.Cancel();
            }else{
                if(GUILayout.Button("‹   "+Texts.T("browse.back")))exitDepartures=true;
                if(desk==null)GUILayout.Label(directory!=null && directory.IsFaulted?
                    directory.Exception.GetBaseException().Message:Texts.T("Searching…"));
                else PaintDepartures();
            }
            GUILayout.EndScrollView();
            if(GUILayout.Button(Texts.T("Save & close")) || close){
                GUI.FocusControl(null);CloseDesk();if(deskButton)deskButton.SetFalse(false);
            }
            if(Event.current.type==EventType.Repaint)typing=visible && DeskGui.Typing;
            WindowChrome.Drag(width);
        }
        void PaintDepartures(){
            painter.Paint(desk);
            var site=painter.LayoutDetail;
            if(site!=null){
                string details=site.Label(Texts.Language)+"   ·   "+site.Codes;
                if(site.Pad==null)foreach(var r in site.Strips)details+="    "+r.Low+" / "+r.High;
                GUILayout.Label(details);
            }
        }
    }
}
