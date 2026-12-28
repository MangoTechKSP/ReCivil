using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using KSP.UI.Screens;
using UnityEngine;

namespace ReCivil {
    internal sealed class DeskGui : ILaunchCanvas {
        readonly GUIStyle label=new GUIStyle(GUI.skin.label){
            alignment=TextAnchor.MiddleLeft,clipping=TextClipping.Clip,wordWrap=false,richText=false,
            padding=new RectOffset(0,0,0,0)
        };
        readonly GUIStyle input=new GUIStyle(GUI.skin.textField){
            alignment=TextAnchor.MiddleLeft,fontSize=14,padding=new RectOffset(9,9,1,1)
        };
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
            GUI.Label(new Rect(x,y,w,h),text,label);
        }
        public bool Button(int x,int y,int w,int h,string text,int background,int colour){
            var r=new Rect(x,y,w,h);
            bool over=r.Contains(Event.current.mousePosition);
            Fill(x,y,w,h,over?background+0x080808:background);
            bool click=GUI.Button(r,GUIContent.none,GUIStyle.none);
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
        internal static bool Typing=>GUI.GetNameOfFocusedControl()=="ReCivil.PadQuery" || GUI.GetNameOfFocusedControl()=="ReCivil.AirQuery";
        internal void Paint(LaunchDesk desk){
            Rect area=GUILayoutUtility.GetRect(LaunchDesk.Width,LaunchDesk.Height,GUILayout.ExpandWidth(false));
            GUI.BeginGroup(area);
            try{desk.Draw(this);}finally{GUI.EndGroup();}
        }
    }

    internal static class LaunchCatalog {
        static Task<LaunchDirectory> airports;
        internal static Task<LaunchDirectory> Read(){
            if(airports!=null && !airports.IsFaulted)return airports;
            string root=AirportSites.DataFolder;
            return airports=Task.Run(()=>{
                var rows=Runway.Read(Path.Combine(root,"airports.tsv"));
                try{return new LaunchDirectory(rows,Path.Combine(root,"airport-names.tsv"));}
                catch(IOException){return new LaunchDirectory(rows,null);}
                catch(UnauthorizedAccessException){return new LaunchDirectory(rows,null);}
            });
        }
        internal static LaunchDesk Create(LaunchDirectory directory,HashSet<string> air,HashSet<string> pads){
            return new LaunchDesk(directory,new LaunchDirectory(RocketPad.All),air,pads,
                LaunchSettings.Read("departures"),LaunchSettings.Aprons()){Changed=LaunchSettings.Save};
        }
    }

    public sealed partial class AirportSites {
        ApplicationLauncherButton deskButton;
        Texture2D icon;
        bool installed,visible,blocked,hidden;
        Rect rect=new Rect(65,55,894,618);
        Vector2 scroll;
        LaunchDesk desk;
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
        void HideUI(){hidden=true;SetBlock(false);}
        void ShowUI(){hidden=false;}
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
            directory=LaunchCatalog.Read();visible=true;
        }
        void CloseDesk(){visible=false;SetBlock(false);}
        void SetBlock(bool on){
            if(blocked==on)return;
            blocked=on;
            if(on)InputLockManager.SetControlLock(ControlTypes.ALLBUTCAMERAS,Lock);
            else InputLockManager.RemoveControlLock(Lock);
        }
        void OnDisable(){SetBlock(false);}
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
            if(!visible || hidden || !Application.isFocused){SetBlock(false);return;}
            rect=GUILayout.Window(GetInstanceID(),rect,DeskWindow,"ReCivil   /   "+Texts.T("launch.title"),
                GUILayout.Width(Mathf.Min(Screen.width,894)),GUILayout.Height(Mathf.Min(Screen.height,618)));
            rect.x=Mathf.Clamp(rect.x,0,Mathf.Max(0,Screen.width-rect.width));
            rect.y=Mathf.Clamp(rect.y,0,Mathf.Max(0,Screen.height-rect.height));
            if(Event.current.type==EventType.Repaint)SetBlock(visible && (rect.Contains(Event.current.mousePosition)||DeskGui.Typing));
        }
        void DeskWindow(int id){
            scroll=GUILayout.BeginScrollView(scroll,GUILayout.ExpandHeight(true));
            if(directory==null || !directory.IsCompleted)GUILayout.Label(Texts.T("Searching…"));
            else if(directory.IsFaulted)GUILayout.Label(directory.Exception.GetBaseException().Message);
            else{
                if(desk==null)desk=LaunchCatalog.Create(directory.Result,LaunchSettings.Airports(),LaunchSettings.Pads());
                if(painter==null)painter=new DeskGui();
                painter.Paint(desk);
                var site=desk.Detail;
                if(site!=null){
                    string details=site.Label(Texts.Language)+"   ·   "+site.Codes;
                    if(site.Pad==null)foreach(var r in site.Strips)details+="    "+r.Low+" / "+r.High;
                    GUILayout.Label(details);
                    if(Unavailable(site.Id))GUILayout.Label(Texts.T("launch.unsafe"));
                }
            }
            GUILayout.EndScrollView();
            if(GUILayout.Button(Texts.T("Save & close"))){
                CloseDesk();if(deskButton)deskButton.SetFalse(false);
            }
            GUI.DragWindow(new Rect(0,0,900,24));
        }
    }
}
