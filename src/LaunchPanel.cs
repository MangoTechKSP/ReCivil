using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace ReCivil {
    public sealed partial class Flight {
        const int LaunchPageSize=6;
        const string LaunchControl="ReCivil.LaunchQuery";
        HashSet<string> enabledAirports,enabledPads;
        readonly HashSet<string> favorites=new HashSet<string>(StringComparer.Ordinal);
        readonly List<LaunchEntry> launchResults=new List<LaunchEntry>();
        Task<LaunchDirectory> airportDirectory;
        LaunchDirectory rocketDirectory;
        LaunchEntry launchSelection;
        bool rocketMode,onlyEnabled,onlyStars;
        string launchQuery="",directoryLanguage;
        int launchPage;
        GUIStyle launchRow,launchNote;
        HashSet<string> SelectedLaunches=>rocketMode?enabledPads:enabledAirports;

        void PrepareDirectory(){
            if(airportDirectory!=null)return;
            foreach(var code in PlayerPrefs.GetString(Preference+"departures","").Split(','))
                if(code.Length>0)favorites.Add(code);
            var rows=fields==null?new List<Runway>():fields.Rows;
            string path=Path.Combine(Folder,"airport-names.tsv");
            airportDirectory=Task.Run(()=>{
                try{return new LaunchDirectory(rows,path);}
                catch(IOException){return new LaunchDirectory(rows,null);}
                catch(UnauthorizedAccessException){return new LaunchDirectory(rows,null);}
            });
        }

        void FilterLaunches(bool reset=true){
            var directory=rocketMode?rocketDirectory:airportDirectory.Result;
            directory.Find(launchQuery,onlyEnabled?SelectedLaunches:onlyStars?favorites:null,launchResults);
            if(reset)launchPage=0;
            launchPage=Math.Min(launchPage,Math.Max(0,launchResults.Count-1)/LaunchPageSize);
            if(reset || !launchResults.Contains(launchSelection))
                launchSelection=launchResults.Count==1?launchResults[0]:null;
        }

        void LaunchPanel(){
            PrepareDirectory();
            if(!airportDirectory.IsCompleted){GUILayout.Label(Texts.T("Searching…"));return;}
            if(airportDirectory.IsFaulted){
                GUILayout.Label(airportDirectory.Exception.GetBaseException().Message);
                return;
            }
            if(directoryLanguage!=Texts.Language){
                directoryLanguage=Texts.Language;
                launchRow=new GUIStyle(GUI.skin.button){alignment=TextAnchor.MiddleLeft,wordWrap=true,richText=false};
                launchNote=new GUIStyle(GUI.skin.label){wordWrap=true,richText=false,fontSize=12};
                rocketDirectory=new LaunchDirectory(RocketPad.All);
                FilterLaunches();
            }
            GUILayout.BeginHorizontal();
            bool changeMode=GUILayout.Toggle(!rocketMode,Texts.T("launch.airports")+"  ·  "+enabledAirports.Count,
                GUI.skin.button) && rocketMode;
            changeMode|=GUILayout.Toggle(rocketMode,Texts.T("launch.pads")+"  ·  "+enabledPads.Count,
                GUI.skin.button) && !rocketMode;
            GUILayout.EndHorizontal();
            if(changeMode){
                rocketMode=!rocketMode;launchQuery="";onlyEnabled=onlyStars=false;
                GUI.FocusControl(null);scroll=Vector2.zero;FilterLaunches();
            }
            GUILayout.Label(Texts.T("launch.help"),launchNote);
            GUILayout.BeginHorizontal();
            GUI.SetNextControlName(LaunchControl);
            string inputText=GUILayout.TextField(launchQuery,80,GUILayout.ExpandWidth(true),GUILayout.Height(28));
            if(GUILayout.Button(Texts.T("Clear"),GUILayout.Height(28)))inputText="";
            GUILayout.EndHorizontal();
            if(inputText!=launchQuery){launchQuery=inputText;FilterLaunches();}
            GUILayout.BeginHorizontal();
            bool filterEnabled=GUILayout.Toggle(onlyEnabled,Texts.T("launch.enabled"));
            if(filterEnabled!=onlyEnabled){onlyEnabled=filterEnabled;onlyStars=false;FilterLaunches();}
            if(!rocketMode){
                bool star=GUILayout.Toggle(onlyStars,"★  "+favorites.Count);
                if(star!=onlyStars){onlyStars=star;onlyEnabled=false;FilterLaunches();}
            }
            GUILayout.FlexibleSpace();
            int pages=Math.Max(1,(launchResults.Count+LaunchPageSize-1)/LaunchPageSize);
            if(pages>1 && GUILayout.Button("◀",GUILayout.Width(39))){
                launchPage=(launchPage+pages-1)%pages;launchSelection=null;
            }
            GUILayout.Label(launchResults.Count+"    ·    "+(launchPage+1)+" / "+pages);
            if(pages>1 && GUILayout.Button("▶",GUILayout.Width(39))){
                launchPage=(launchPage+1)%pages;launchSelection=null;
            }
            GUILayout.EndHorizontal();
            if(launchResults.Count==0)GUILayout.Label(Texts.T("launch.empty"),launchNote);
            bool refreshList=false;
            for(int i=launchPage*LaunchPageSize;i<Math.Min(launchResults.Count,(launchPage+1)*LaunchPageSize);i++){
                var item=launchResults[i];
                GUILayout.BeginHorizontal();
                bool on=SelectedLaunches.Contains(item.Id);
                if(GUILayout.Toggle(on,rocketMode?"VAB":"SPH",GUILayout.Width(63))!=on){
                    if(on)SelectedLaunches.Remove(item.Id);else SelectedLaunches.Add(item.Id);
                    LaunchSettings.Save(SelectedLaunches,rocketMode);
                    if(rocketMode){starbaseVab=enabledPads.Contains(LaunchSettings.Starbase);Reload();}
                    launchSelection=item;
                    refreshList=onlyEnabled;
                }
                string label=(rocketMode?"":item.Codes+"   ·   ")+item.Label(Texts.Language);
                if(GUILayout.Button((launchSelection==item?"▾   ":"▸   ")+label,launchRow,GUILayout.ExpandWidth(true)))
                    launchSelection=launchSelection==item?null:item;
                if(!rocketMode && GUILayout.Button(favorites.Contains(item.Id)?"★":"☆",GUILayout.Width(34))){
                    if(!favorites.Remove(item.Id))favorites.Add(item.Id);
                    PlayerPrefs.SetString(Preference+"departures",string.Join(",",favorites.OrderBy(x=>x,StringComparer.Ordinal)));
                    PlayerPrefs.Save();refreshList=onlyStars;
                }
                GUILayout.EndHorizontal();
            }
            if(refreshList)FilterLaunches(false);
            if(launchSelection!=null)LaunchDetail(launchSelection);
            if(Event.current.type==EventType.Repaint)
                RangeLock(Application.isFocused && page==7 && GUI.GetNameOfFocusedControl()==LaunchControl);
        }

        void LaunchDetail(LaunchEntry item){
            GUILayout.Space(5);
            string label=item.Label(Texts.Language);
            GUILayout.Label(item.Id+"   ·   "+label+(label!=item.Name?"   ·   "+item.Name:""),launchNote);
            if(item.Pad!=null){
                var pad=item.Pad;
                GUILayout.Label(pad.Lat.ToString("F5",Inv)+"   "+pad.Lon.ToString("F5",Inv)+"   ·   "+pad.Heading.ToString("0.#",Inv)+"°");
                if(enabledPads.Contains(item.Id) && AirportSites.Unavailable(pad))GUILayout.Label(Texts.T("launch.unsafe"),launchNote);
                if(!transfer.Busy && GUILayout.Button(Texts.T("launch.preview")))
                    OpenDeparture(pad.Lat,pad.Lon,pad.Heading,220,false);
                return;
            }
            string choice=LaunchSettings.End(item.Id);
            Runway primary=item.Strips[0];
            bool apron=fields.Terminal(primary,out int side) && airVisible && show && airDeck && taxiDeck;
            if(enabledAirports.Contains(item.Id) && AirportSites.Unavailable(item.Id))
                GUILayout.Label(Texts.T("launch.unsafe"),launchNote);
            string selected=choice;
            GUILayout.Label(Texts.T("air.end")+"   ·   "+primary.Municipality,launchNote);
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
            if(apron && GUILayout.Button((choice==Runway.ApronChoice?"●  ":"○  ")+Texts.T("air.apronShort")))
                selected=Runway.ApronChoice;
            if(selected!=choice){
                PlayerPrefs.SetString(Preference+"end."+item.Id,selected);PlayerPrefs.Save();
            }
            var departure=item.Resolve(selected,out bool reversed);
            if(selected==Runway.ApronChoice && !apron)GUILayout.Label(Texts.T("air.apronOff"),launchNote);
            else if(departure==null)GUILayout.Label(Texts.T("launch.unsafe"),launchNote);
            else if(!transfer.Busy && GUILayout.Button(Texts.T("launch.preview")))
                Departure(departure,reversed,selected==Runway.ApronChoice?side:0);
        }
    }
}
