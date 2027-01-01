using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        HashSet<string> enabledAirports,enabledPads;
        Task<LaunchDirectory> airportDirectory;
        LaunchDesk departureDesk;
        DeskGui deskGui;
        string pendingSite,previewDepartureId,previewEnd="";
        bool pendingPad,deskTyping,deskActive;
        void ShowLaunchSites(string query="",bool pads=false){
            ReleasePositionLock();RangeLock(false);
            navigation.Select(7);pendingSite=query??"";pendingPad=pads;
            previewDepartureId=null;previewEnd="";
        }
        void LeaveLaunchSites(){
            if(!deskActive)return;
            deskActive=deskTyping=false;RangeLock(false);
        }

        internal bool OpenLaunchSites(string query="",bool pads=false){
            if(!OpenPosition())return false;
            ShowLaunchSites(query,pads);navigation.Open(7);return true;
        }
        void PrepareDesk(){
            // Install an asynchronous result on Layout, never midway through
            // an IMGUI frame that still has only the loading label allocated.
            if(!deskActive && Event.current.type==EventType.Layout){
                deskActive=true;GUI.FocusControl(null);
                var source=LaunchCatalog.Read(true);
                if(source!=airportDirectory)departureDesk=null;
                airportDirectory=source;
            }
            if(departureDesk==null && Event.current.type==EventType.Layout && airportDirectory!=null &&
               airportDirectory.Status==TaskStatus.RanToCompletion){
                departureDesk=LaunchCatalog.Create(airportDirectory.Result,enabledAirports,enabledPads);
                departureDesk.Changed=(values,key)=>{
                    LaunchSettings.Save(values,key);
                    if(values==enabledPads){starbaseVab=enabledPads.Contains(LaunchSettings.Starbase);Reload();}
                    else if(!airVisible && values==enabledAirports)Reload();
                };
            }
        }
        void LaunchPanel(){
            BackToDestinations();
            PrepareDesk();
            if(departureDesk==null){
                GUILayout.Label(airportDirectory!=null && airportDirectory.IsFaulted?
                    airportDirectory.Exception.GetBaseException().Message:Texts.T("Searching…"));
                return;
            }
            if(pendingSite!=null && Event.current.type==EventType.Layout){
                GUI.FocusControl(null);
                if(pendingSite.Length==0)departureDesk.ShowAll();
                else departureDesk.Select(pendingPad,pendingSite);
                pendingSite=null;
            }
            if(deskGui==null)deskGui=new DeskGui();
            deskGui.Paint(departureDesk);
            var detail=deskGui.LayoutDetail;
            if(detail!=null){
                bool wasEnabled=GUI.enabled;
                GUI.enabled=wasEnabled && detail==departureDesk.Detail;
                try{LaunchDetail(detail);}finally{GUI.enabled=wasEnabled;}
            }
            if(Event.current.type==EventType.Repaint)deskTyping=DeskGui.Typing;
        }
        GUIStyle launchNote;
        GUIStyle apronWarning;
        bool apronTight;
        string apronInfo="",apronLocale;
        uint apronFlight;
        Runway apronSite;
        int apronRange;
        float nextEnvelope;
        Runway apronLabelSite;
        int apronLabelSide,layoutApronSide;
        bool layoutApronSwitch;
        string apronLabelLocale,apronLabel;
        string ApronLabel(Runway row,int side){
            if(row!=apronLabelSite || side!=apronLabelSide || apronLabelLocale!=Texts.Language){
                // Describe the existing outbound pose, never a stand or a bridge ID.
                double heading=row.ApronSpawn(side,out _,out _);
                apronLabel=Texts.T("air.apronShort")+"   ·   "+row.Low+"/"+row.High+"   ·   "+heading.ToString("0.##",Inv)+"°";
                apronLabelSite=row;apronLabelSide=side;apronLabelLocale=Texts.Language;
            }
            return apronLabel;
        }
        string ApronInfo(Runway row){
            // Never add or remove a control on a mouse event. Refresh dimensions
            // only while the player is looking at an apron in flight.
            if(Event.current.type!=EventType.Layout)return apronInfo;
            var api=PositionApi.Aircraft;
            var craft=FlightGlobals.ActiveVessel;
            if(api==null || !craft || !craft.rootPart){
                apronSite=null;apronTight=false;
                return apronInfo=Texts.T("air.apronUnknown");
            }
            int radius=fields.SurveyRadius(row);
            var id=craft.rootPart.flightID;
            float now=Time.unscaledTime;
            if(row==apronSite && id==apronFlight && radius==apronRange && apronLocale==Texts.Language &&
               now<nextEnvelope)return apronInfo;
            apronSite=row;apronFlight=id;apronRange=radius;apronLocale=Texts.Language;
            nextEnvelope=now+1;
            bool known=api.TryEnvelope(craft,out var e);
            apronTight=known && e.Exceeds(radius);
            return apronInfo=known?e.Advisory(radius):Texts.T("air.apronUnknown");
        }
        void LaunchDetail(LaunchEntry item){
            if(launchNote==null)launchNote=new GUIStyle(GUI.skin.label){wordWrap=true,richText=false,fontSize=13};
            GUILayout.Space(5);
            string label=item.Label(Texts.Language);
            GUILayout.Label(item.Id+"   ·   "+label+(label!=item.Name?"   ·   "+item.Name:""),launchNote);
            if(item.Pad!=null){
                var pad=item.Pad;
                GUILayout.Label(Texts.T("browse.vab")+"   ·   "+pad.Lat.ToString("F5",Inv)+"   "+pad.Lon.ToString("F5",Inv)+"   ·   "+pad.Heading.ToString("0.#",Inv)+"°");
                if(destruction!=null && destruction.PadFailed(pad))GUILayout.Label(Texts.T("launch.unsafe"),launchNote);
                else if(!transfer.Busy && GUILayout.Button(Texts.T("launch.preview")))
                    OpenDeparture(pad.Lat,pad.Lon,pad.Heading,220,false);
                return;
            }
            if(previewDepartureId!=item.Id){previewDepartureId=item.Id;previewEnd="";}
            string choice=previewEnd;
            Runway primary=item.Strips[0];
            var local=fields?.PrimaryFor(item.Id);
            int side=0;
            bool available=!primary.ApronObstructed && local!=null && !fields.Closed(local,true) && fields.Terminal(local,out side) && airVisible && show && airDeck && taxiDeck;
            bool ramp=!primary.ApronObstructed && departureDesk.Aprons.Contains(item.Id);
            // Keep the same controls through Repaint. Require live support
            // on the displayed side before accepting a new apron action.
            if(Event.current.type==EventType.Layout){
                layoutApronSide=available?side:0;
                layoutApronSwitch=ramp || available && deskGui.LayoutEnabled;
            }
            bool apron=layoutApronSide!=0,ready=available && side==layoutApronSide;
            if(layoutApronSwitch && GUILayout.Toggle(ramp,Texts.T("launch.addApron"))!=ramp && (ramp || ready)){
                if(ramp)departureDesk.Aprons.Remove(item.Id);else departureDesk.Aprons.Add(item.Id);
                LaunchSettings.Save(departureDesk.Aprons,"apronStarts.v2");
            }
            string selected=choice;
            string aircraft=choice==Runway.ApronChoice && apron?ApronInfo(local):"";
            bool warn=aircraft.Length>0 && apronTight;
            if(warn && apronWarning==null){
                apronWarning=new GUIStyle(launchNote);
                apronWarning.normal.textColor=new Color(1f,.68f,.56f);
            }
            GUILayout.Label(aircraft.Length>0?aircraft:Texts.T("air.end")+"   ·   "+primary.Municipality,warn?apronWarning:launchNote);
            foreach(var r in item.Strips){
                bool matches=r.IsChoice(choice,out bool reverse) || (choice.Length==0 && r.Primary);
                GUILayout.BeginHorizontal();
                GUILayout.Label(Math.Round(r.Length)+" × "+r.Width.ToString("0.#",Inv)+" m",GUILayout.Width(138));
                for(int k=0;k<2;k++){
                    bool high=k==1;
                    string end=(high?r.High:r.Low)+"   ·   "+r.Bearing(high).ToString("0.#",Inv)+"°";
                    if(GUILayout.Button((matches && high==reverse?"●  ":"○  ")+end))selected=r.Choice(high);
                }
                GUILayout.EndHorizontal();
            }
            if(apron && GUILayout.Button((choice==Runway.ApronChoice?"●  ":"○  ")+ApronLabel(primary,layoutApronSide)) && ready)
                selected=Runway.ApronChoice;
            if(selected!=choice){
                previewEnd=selected;
            }
            var departure=item.Resolve(selected,out bool reversed);
            if(selected==Runway.ApronChoice && !apron)GUILayout.Label(Texts.T("air.apronOff"),launchNote);
            else if(departure==null || fields!=null && fields.Closed(departure,selected==Runway.ApronChoice))GUILayout.Label(Texts.T("launch.unsafe"),launchNote);
            else if(!transfer.Busy && GUILayout.Button(Texts.T("launch.preview")) &&
                    (selected!=Runway.ApronChoice || ready))
                Departure(departure,reversed,selected==Runway.ApronChoice?side:0);
        }
    }
}
