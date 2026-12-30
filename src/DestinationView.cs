using System;
using System.Threading.Tasks;
using UnityEngine;

namespace ReCivil {
    // Both scene hosts pass the same desk and persistence callbacks used by
    // the dedicated two-column launch page. All layout changes are deferred.
    internal sealed class DestinationView {
        internal readonly DestinationBrowser Browser=new DestinationBrowser();
        int width=DestinationBrowser.Width;
        internal void Paint(DeskGui gui,LaunchDesk desk,bool flight,float available){
            if(Event.current.type==EventType.Layout){
                width=Math.Min(DestinationBrowser.Width,Math.Max(510,(int)available-52));
                var job=DestinationIndex.Read();
                Browser.Failed=job.IsFaulted || job.IsCanceled;
                if(job.Status==TaskStatus.RanToCompletion)Browser.Source(job.Result);
                else if(Browser.Failed)Browser.Source(null);
            }
            Rect area=GUILayoutUtility.GetRect(width,width<775?616:DestinationBrowser.Height,GUILayout.ExpandWidth(false));
            GUI.BeginGroup(area);
            try{
                Navigate();
                Browser.Draw(gui,desk,flight,Planetarium.GetUniversalTime(),width);
            }finally{GUI.EndGroup();}
        }
        void Navigate(){
            var e=Event.current;
            if(e.type!=EventType.KeyDown && e.type!=EventType.ScrollWheel)return;
            if(!string.IsNullOrEmpty(Input.compositionString))return;
            bool focus=GUI.GetNameOfFocusedControl()==DestinationBrowser.Field;
            bool over=new Rect(width<775?149:166,68,width<775?width-161:width-437,341).Contains(e.mousePosition);
            if(e.type==EventType.ScrollWheel){
                if(over && e.delta.y!=0 && (e.shift || width>=775) &&
                   Browser.Jump(Browser.Page+(e.delta.y>0?1:-1)))e.Use();
                return;
            }
            if(e.control || e.alt || (!focus && !over))return;
            switch(e.keyCode){
                case KeyCode.Escape:
                case KeyCode.KeypadEnter:
                case KeyCode.Return:
                    if(!focus)return;
                    GUI.FocusControl(null);break;
                case KeyCode.PageDown:Browser.Jump(Browser.Page+1);break;
                case KeyCode.PageUp:Browser.Jump(Browser.Page-1);break;
                case KeyCode.DownArrow:Browser.Step(1);break;
                case KeyCode.UpArrow:Browser.Step(-1);break;
                case KeyCode.Home:if(focus)return;Browser.Jump(0);break;
                case KeyCode.End:if(focus)return;Browser.Jump(Browser.Pages-1);break;
                default:return;
            }
            e.Use();
        }
    }

    public sealed partial class Flight {
        readonly DestinationView destinations=new DestinationView();
        void OpenBrowser(){
            LeaveLaunchSites();ReleasePositionLock();RangeLock(false);
            pendingSite=null;confirmation=null;
            navigation.Open(6);groundPick=false;resetPanelFocus=true;scroll=Vector2.zero;
            SetPanel(true);
        }
        void ShowCoordinateForm(){
            navigation.EditCoordinates();
        }
        void BackToDestinations(){
            if(GUILayout.Button("‹   "+Texts.T("browse.back"))){
                navigation.Select(6);
            }
        }
        void DestinationPanel(float width){
            if(navigation.Coordinates){
                BackToDestinations();PositionPanel();return;
            }
            PrepareDesk();
            if(deskGui==null)deskGui=new DeskGui();
            destinations.Paint(deskGui,departureDesk,true,width);
            if(Event.current.type==EventType.Repaint)
                placeTyping=GUI.GetNameOfFocusedControl()==DestinationBrowser.Field;
            var browser=destinations.Browser;
            if(browser.DirectoryRequest)ShowLaunchSites();
            else if(browser.LaunchRequest!=null){
                var p=browser.LaunchRequest;
                ShowLaunchSites(p.LaunchCode,p.Rocket);
            }else if(browser.PositionRequest!=null || browser.CoordinatesRequest){
                var p=browser.PositionRequest;
                confirmation=null;
                if(p!=null){
                    p.CoordinatesAt(Planetarium.GetUniversalTime(),out double lat,out double lon);
                    SetCoords(lat,lon,p);
                    double roof=modelHeights.Near(lat,lon);
                    foreach(var mark in Classic.Towers)
                        if(p.DestinationId==mark.Id)roof=Math.Max(roof,mark.Height);
                    heightText=Math.Ceiling(Math.Max(p.Rocket?260:150,roof+50)).ToString(Inv);
                    headingText=pitchText="0";orientation=easeDown=false;
                    positionInitialized=true;
                }
                ShowCoordinateForm();
            }
            browser.Cancel();
        }
    }
}
