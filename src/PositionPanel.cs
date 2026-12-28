using System;
using System.Globalization;
using UnityEngine;

namespace ReCivil
{
    public sealed partial class Flight
    {
        readonly EarthTransfer transfer=new EarthTransfer();
        readonly PlaceSearch places=new PlaceSearch();
        static readonly string[] CoordinateFormats={"Decimal degrees","Degrees, minutes, seconds"};
        const int PageSize=6;
        string latText="",lonText="",heightText="100",headingText="0",pitchText="0",placeQuery="";
        int placePage;
        bool useDms,orientation,easeDown,placeTyping,formatError,positionInitialized;
        EarthTransfer.Target confirmation;
        Place selection,cityFilter;
        string previousQuery;
        GUIStyle placeRow,placeDetail;
        string placeLocale;
        bool EarthScene => HighLogic.LoadedSceneIsFlight && !MapView.MapIsEnabled &&
            CameraManager.Instance!=null && CameraManager.Instance.currentCameraMode!=CameraManager.CameraMode.IVA &&
            CameraManager.Instance.currentCameraMode!=CameraManager.CameraMode.Internal &&
            EarthTransfer.OnEarth(FlightGlobals.ActiveVessel) && !HighLogic.LoadedSceneIsEditor;
        bool MoveAllowed => EarthScene && !starbase.Supporting && !PositionApi.CameraBusy();
        GUIStyle dim,caption,title;
        string[] positionFormats;
        bool positionLock,wasPosition;
        const string PositionLock="ReCivil.PlaceInput";

        internal bool OpenPosition(){
            if(!isActiveAndEnabled || hidden || !EarthScene || PositionApi.CameraBusy())return false;
            LeaveLaunchSites();pendingSite=null;
            navigation.Open(6);scroll=Vector2.zero;groundPick=false;resetPanelFocus=true;
            RangeLock(false);SetPanel(true);return true;
        }
        internal bool HidePosition(){
            if(!ShowingPosition)return false;
            LeaveLaunchSites();pendingSite=null;
            SetPanel(false);
            ResetPositionPanel();
            wasPosition=false;
            ReleasePositionLock();
            return true;
        }
        // The ReCam pin owns both the Position form and its launch-site picker.
        internal bool ShowingPosition=>isActiveAndEnabled && panel && (page==6 || page==7) &&
            !languages && !hidden && !MapView.MapIsEnabled;
        void PositionTick(){
            if(places.Busy)places.Tick();
            bool showing=ShowingPosition && page==6;
            if(wasPosition && !showing)ResetPositionPanel();
            wasPosition=showing;
            bool locked=showing && placeTyping && Application.isFocused;
            if(locked==positionLock)return;
            if(locked)InputLockManager.SetControlLock(ControlTypes.KEYBOARDINPUT|ControlTypes.ALL_SHIP_CONTROLS|ControlTypes.TIMEWARP,PositionLock);
            else InputLockManager.RemoveControlLock(PositionLock);
            positionLock=locked;
        }
        void ReleasePositionLock(){
            if(positionLock)InputLockManager.RemoveControlLock(PositionLock);
            positionLock=placeTyping=false;
        }
        void ClosePosition(){
            ReleasePositionLock();transfer.Stop();places.Dispose();
        }
        void ResetPositionPanel()
        {
            placeTyping=false;
            confirmation=null;
            if(places.Busy){places.Dispose();places.Offline(placeQuery,cityFilter);}
        }
        void SetCoords(double lat,double lon,Place row=null)
        {
            latText=Coordinates.Format(lat,true,useDms);
            lonText=Coordinates.Format(lon,false,useDms);
            confirmation=null;selection=row;formatError=false;
            transfer.ClearMessage();
            GUI.FocusControl(null);
        }
        void UseVessel(Vessel v)
        {
            SetCoords(v.latitude,v.longitude);
            heightText=Math.Max(0,v.radarAltitude).ToString("0.##",CultureInfo.InvariantCulture);
        }
        string PositionField(string label,string text,string id)
        {
            GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
            GUILayout.Label(Texts.T(label),dim);
            GUI.SetNextControlName("recivil-place-"+id);
            string result=GUILayout.TextField(text,48,GUILayout.MinWidth(54),GUILayout.ExpandWidth(true),GUILayout.Height(30));
            GUILayout.EndVertical();
            if(result!=text){confirmation=null;transfer.ClearMessage();formatError=false;}
            return result;
        }
        bool ReadCoordinates(out double lat,out double lon)
        {
            lon=0;
            return Coordinates.Parse(latText,true,useDms,out lat) && Coordinates.Parse(lonText,false,useDms,out lon);
        }
        string ValidatePosition(Vessel v,out EarthTransfer.Target dest)
        {
            dest=null;
            if(!EarthScene)return Texts.T("Use the external flight view on Earth");
            if(!MoveAllowed || !EarthTransfer.Ready(v))return Texts.T("Resume normal flight first");
            if(!ReadCoordinates(out double lat,out double lon))return Texts.T("Invalid coordinates");
            if(!Coordinates.Number(heightText,out double height) || height<0 || height>1000000)return Texts.T("Height must be 0–1,000,000 m");
            if(!Coordinates.Number(headingText,out double heading) || heading<0 || heading>360)return Texts.T("Heading must be between 0° and 360°");
            if(!Coordinates.Number(pitchText,out double pitch) || pitch< -90 || pitch>90)return Texts.T("Pitch must be between −90° and 90°");
            dest=new EarthTransfer.Target{Craft=v,Lat=lat,Lon=lon,Height=height,Heading=heading,Pitch=pitch,Descend=easeDown};
            return null;
        }

        GUISkin panelSkin;
        void EnsurePanelStyles(){
            if(panelSkin!=GUI.skin || placeLocale!=Texts.Language || placeRow==null)
            {
                panelSkin=GUI.skin;placeLocale=Texts.Language;
                title=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,fontSize=15,wordWrap=true};
                dim=new GUIStyle(GUI.skin.label){fontSize=12,wordWrap=true};
                caption=new GUIStyle(GUI.skin.label){fontSize=13,wordWrap=true};
                positionFormats=Array.ConvertAll(CoordinateFormats,x=>Texts.T(x));
                placeRow=new GUIStyle(GUI.skin.button) { alignment=TextAnchor.MiddleLeft,clipping=TextClipping.Clip,
                    wordWrap=false,richText=false,padding=new RectOffset(12,10,0,0) };
                placeName=new GUIStyle(caption){alignment=TextAnchor.MiddleLeft,wordWrap=false,richText=false,clipping=TextClipping.Clip};
                placeDetail=new GUIStyle(dim){alignment=TextAnchor.MiddleRight,wordWrap=false,richText=false,clipping=TextClipping.Clip};
            }
        }

        void PositionPanel()
        {
            var v=HighLogic.LoadedSceneIsFlight?FlightGlobals.ActiveVessel:null;
            bool prev=GUI.enabled;
            if(!positionInitialized && EarthScene && v)
            {
                positionInitialized=true;
                if(latText=="" && lonText=="")SetCoords(v.latitude,v.longitude);
            }
            GUILayout.BeginHorizontal();
            GUILayout.Label(Texts.T("Quick positioning"),title);
            GUILayout.FlexibleSpace();
            GUI.enabled=prev && EarthScene && !transfer.Busy;
            if(GUILayout.Button(Texts.T("Current position")))UseVessel(v);
            GUI.enabled=prev;
            GUILayout.EndHorizontal();
            int mode=GUILayout.Toolbar(useDms?1:0,positionFormats);
            if(mode>=0 && mode!=(useDms?1:0))
            {
                if(ReadCoordinates(out double lat,out double lon))
                {
                    useDms=!useDms;
                    SetCoords(lat,lon,selection);
                }
                else if(latText=="" && lonText==""){useDms=!useDms;formatError=false;}
                else formatError=true;
            }
            string oldLat=latText,oldLon=lonText;
            GUILayout.BeginHorizontal();
            latText=PositionField("Latitude",latText,"lat");
            lonText=PositionField("Longitude",lonText,"lon");
            GUILayout.EndHorizontal();
            if(oldLat!=latText || oldLon!=lonText)selection=null;
            if(useDms)GUILayout.Label("31° 14′ 08.34″ N      ·      121° 30′ 04.514″ E",dim);
            GUILayout.BeginHorizontal();
            heightText=PositionField("Height above ground (m)",heightText,"alt");
            GUILayout.BeginVertical(GUILayout.ExpandWidth(true));
            GUILayout.Space(16);
            bool ease=GUILayout.Toggle(easeDown,Texts.T("Descend gently to the ground"));
            if(ease!=easeDown){easeDown=ease;confirmation=null;}
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();
            if(GUILayout.Button((orientation?"−   ":"+   ")+Texts.T("Adjust orientation")+"     "+headingText+"°   /   "+pitchText+"°",placeRow,GUILayout.Height(28)))
                orientation=!orientation;
            if(orientation)
            {
                GUILayout.BeginHorizontal();
                headingText=PositionField("Heading (°)",headingText,"heading");
                pitchText=PositionField("Pitch (°)",pitchText,"pitch");
                GUILayout.EndHorizontal();
            }

            string error=ValidatePosition(v,out var target);
            if(confirmation!=null && (error!=null || confirmation.Craft!=v))confirmation=null;
            if(selection!=null)GUILayout.Label(selection.Description(Texts.Language),caption);
            if(transfer.Busy)
            {
                GUILayout.Label(Texts.T("Moving…"),caption);
                if(GUILayout.Button(Texts.T(transfer.Landing?"Stop descent":"Cancel")))transfer.Stop();
            }
            else if(confirmation!=null)
            {
                var t=confirmation;
                GUILayout.Label(Texts.T("Destination coordinates")+"    "+Coordinates.Format(t.Lat,true,false)+"    "+Coordinates.Format(t.Lon,false,false),caption);
                GUILayout.Label(Texts.T("A building may occupy the landmark’s center. Allow enough height."),dim);
                double roof=modelHeights.Near(t.Lat,t.Lon);
                if(roof>0 && t.Height<roof+30)
                {
                    double suggested=Math.Ceiling((roof+30)/10)*10;
                    if(GUILayout.Button("ReCivil   ·   "+Texts.T("Building height")+"  "+roof.ToString("0.#")+" m      ↑ "+suggested+" m"))
                    {
                        t.Height=suggested;
                        heightText=suggested.ToString("0",CultureInfo.InvariantCulture);
                        minimumNotice=false;
                        GUI.FocusControl(null);
                    }
                }
                GUILayout.BeginHorizontal();
                if(GUILayout.Button(Texts.T("Cancel")))confirmation=null;
                if(GUILayout.Button(Texts.T("Confirm move")))
                {
                    transfer.Queue(t);confirmation=null;GUI.FocusControl(null);
                }
                GUILayout.EndHorizontal();
            }
            else
            {
                if(formatError || error!=null)GUILayout.Label(formatError?Texts.T("Invalid coordinates"):error,dim);
                else if(!string.IsNullOrEmpty(transfer.Message))GUILayout.Label(Texts.T(transfer.Message),caption);
                GUI.enabled=prev && error==null;
                if(GUILayout.Button(Texts.T("Move here"),GUILayout.Height(34)))
                {
                    confirmation=target;
                    double min=EarthTransfer.Clearance(target,EarthTransfer.Attitude(v,target));
                    if(target.Height<min)
                    {
                        target.Height=Math.Ceiling(min*10)/10;
                        heightText=target.Height.ToString("0.#",CultureInfo.InvariantCulture);
                        minimumNotice=true;
                    }
                    else minimumNotice=false;
                    GUI.FocusControl(null);
                }
                GUI.enabled=prev;
            }
            if(confirmation!=null && minimumNotice)GUILayout.Label(Texts.T("Minimum safe height")+"   "+heightText+" m",caption);
            GUILayout.Space(9);
            if(!transfer.Busy && confirmation==null){Departures();NatureViews();}
            if(!airMenu)PlaceList();
            if(Event.current.type==EventType.Repaint)
                placeTyping=(GUI.GetNameOfFocusedControl()??"").StartsWith("recivil-place-",StringComparison.Ordinal);
        }
        bool minimumNotice;
        readonly ModelHeights modelHeights=new ModelHeights();
        void PlaceList()
        {
            bool prev=GUI.enabled;
            GUILayout.Label(Texts.T("Search cities or landmarks"),title);
            GUILayout.BeginHorizontal();
            if(cityFilter!=null && GUILayout.Button("‹",GUILayout.Width(32),GUILayout.Height(30)))
            {
                placeQuery=previousQuery;cityFilter=null;placePage=0;GUI.FocusControl(null);
            }
            GUI.SetNextControlName("recivil-place-query");
            string typed=GUILayout.TextField(placeQuery,96,GUILayout.MinWidth(68),GUILayout.ExpandWidth(true),GUILayout.Height(30));
            if(GUILayout.Button("×",GUILayout.Width(30),GUILayout.Height(30))){typed="";GUI.FocusControl(null);}
            if(typed!=placeQuery){cityFilter=null;placeQuery=typed;placePage=0;places.Offline(typed);}
            GUI.enabled=prev && (places.Online || places.CanSend(placeQuery));
            if(GUILayout.Button(Texts.T(places.Online?"Offline places":"Search online"),GUILayout.Height(30)))
            {
                placePage=0;
                if(places.Online)places.Offline(placeQuery,cityFilter);else places.Begin(placeQuery);
            }
            GUI.enabled=prev;
            GUILayout.EndHorizontal();
            if(!places.Online && Event.current.type==EventType.Layout)places.Offline(placeQuery,cityFilter);
            var rows=places.Results;
            int count=rows.Count;
            int pages=Math.Max(1,(count+PageSize-1)/PageSize);
            placePage=Mathf.Clamp(placePage,0,pages-1);
            GUILayout.BeginHorizontal();
            GUILayout.Label(Texts.T(places.Online?"Online results":"Offline places")+"  ·  "+count,dim);
            GUILayout.FlexibleSpace();
            GUI.enabled=prev && placePage>0;
            if(GUILayout.Button("‹",GUILayout.Width(33)))placePage--;
            GUILayout.Label((placePage+1)+" / "+pages,dim);
            GUI.enabled=prev && placePage+1<pages;
            if(GUILayout.Button("›",GUILayout.Width(33)))placePage++;
            GUI.enabled=prev;
            GUILayout.EndHorizontal();
            if(places.Online)GUILayout.Label("Photon   ·   © OpenStreetMap contributors (ODbL)",dim);
            else GUILayout.Label(Texts.T("Selecting a place only fills in the coordinates.")+"   ·   "+Texts.T("Your search terms will be sent to Photon.")+" ("+Texts.T("Search online")+")",dim);
            if(places.Busy || (!places.Online && !PlaceBook.Offline.Value.IsCompleted))GUILayout.Label(Texts.T("Searching…"),dim);
            else if(places.Failed && places.Online)GUILayout.Label(Texts.T("Online search failed"),caption);
            else if(count==0)GUILayout.Label(Texts.T("No places found"),dim);
            int end=Math.Min(count,(placePage+1)*PageSize);
            for(int i=placePage*PageSize;i<end;i++)
            {
                var row=rows[i];
                string name=row.Display(Texts.Language);
                string description=row.Description(Texts.Language);
                Rect slot=GUILayoutUtility.GetRect(1,36,GUILayout.ExpandWidth(true));
                if(row.LaunchCode!=null){
                    var choose=new Rect(slot.xMax-72,slot.y,72,slot.height);
                    slot.width-=76;
                    if(GUI.Button(choose,row.Rocket?"VAB >":"SPH >")){
                        ShowLaunchSites(row.LaunchCode,row.Rocket);GUI.FocusControl(null);
                    }
                }
                else if(row.Landmarks>0)
                {
                    var browse=new Rect(slot.xMax-61,slot.y,61,slot.height);
                    slot.width-=65;
                    if(GUI.Button(browse,new GUIContent(row.Landmarks+"  ›",Texts.T("Sites"))))
                    {
                        cityFilter=row;previousQuery=placeQuery;placeQuery=name;placePage=0;GUI.FocusControl(null);
                        // Replace the list on the next layout pass, never while iterating it.
                    }
                }
                if(GUI.Button(slot,GUIContent.none,placeRow))
                {
                    SetCoords(row.Lat,row.Lon,row);
                    scroll=Vector2.zero;
                }
                if(Event.current.type!=EventType.Repaint)continue;
                float w=Mathf.Min(167,slot.width*.43f);
                var tint=GUI.color;
                if(selection==row)GUI.color=new Color(.53f,.95f,1);
                GUI.Label(new Rect(slot.x+9,slot.y,slot.width-w-14,slot.height),description,placeName);
                GUI.color=tint;
                GUI.Label(new Rect(slot.xMax-w-7,slot.y,w,slot.height),row.CoordinatesText,placeDetail);
            }
        }
        GUIStyle placeName;
    }
}
