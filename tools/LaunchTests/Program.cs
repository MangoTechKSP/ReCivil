using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ReCivil {
    // Keep the directory test independent of KSP and the Unity preferences store.
    internal static class Starbase {
        internal const double EastPadLongitude=-97.156+65/100120.0;
    }
    static class Program {
        static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
        static int Main(string[] args){
            try { RunSuite(args); return 0; }
            catch(Exception ex){
                Console.Error.WriteLine("Launch checks failed. "+ex.GetType().FullName+" "+ex.Message);
                if(ex.InnerException!=null)Console.Error.WriteLine(ex.InnerException.Message);
                return 1;
            }
        }
        static void RunSuite(string[] args){
            var root=args.Length==0?"GameData/ReCivil/PluginData":args[0];
            var strips=Runway.Read(Path.Combine(root,"airports.tsv"));
            var directory=new LaunchDirectory(strips,Path.Combine(root,"airport-names.tsv"));
            var hits=new List<LaunchEntry>();
            directory.Find("",null,hits);
            Check(hits.Count==2766 && hits.Sum(h=>h.Strips.Count)==strips.Count,"Runway grouping");
            var catalog=File.ReadLines(Path.Combine(root,"airport-names.tsv")).Select(row=>row.Split('\t')).ToDictionary(row=>row[0]);
            Check(catalog.Count==hits.Count,"Airport translations keyed by identifier");
            foreach(var h in hits){
                Check(h.Strips[0].Primary,"Primary strip: "+h.Id);
                foreach(var r in h.Strips)foreach(var reverse in new[]{true,false})
                    Check(h.Resolve(r.Choice(reverse),out bool hit)==r && hit==reverse,"End: "+h.Id);
                Check(h.Resolve("invalid",out _)==null,"Unsafe fallback: "+h.Id);
                var apron=h.Strips[0].ApronObstructed?null:h.Strips[0];
                Check(h.Resolve(Runway.ApronChoice,out _)==apron,"Apron: "+h.Id);
                Check(h.Resolve("",out _)==h.Strips[0],"Default runway: "+h.Id);
                Check(catalog.TryGetValue(h.Id,out var labels) && labels.Length>=13,"Label row "+h.Id);
                for(int i=0;i<Texts.Codes.Length;i++){
                    string expected=labels[3+i];
                    if(expected.Length==0)expected=h.Name;
                    Check(!string.IsNullOrWhiteSpace(expected) && h.Label(Texts.Codes[i])==expected,
                          "Airport label "+h.Id+" "+Texts.Codes[i]);
                }
            }
            void Require(string query,params string[] codes){
                directory.Find(query,null,hits);
                foreach(var code in codes)Check(hits.Count(h=>h.Id==code)==1,"Search: "+query+" -> "+code);
            }
            foreach(var id in new[]{"KTTS","KXMR","KVBG"}){
                for(int i=0;i<Texts.Codes.Length;i++){
                    var label=catalog[id][3+i];
                    Check(!string.IsNullOrWhiteSpace(label),"Missing local airfield name "+id+" "+Texts.Codes[i]);
                    directory.Find(label,null,hits);
                    Check(hits.Count>0 && hits[0].Id==id,"Translated airfield lookup "+id+" "+Texts.Codes[i]);
                }
            }
            Require("航天飞机跑道","KTTS");
            Require("Skid Strip","KXMR");
            Require("范登堡空军基地","KVBG");
            Require("TTS","KTTS");
            Require("Space Shuttle","KTTS");
            Require("VBG","KVBG");
            Require("XMR","KXMR");
            // Unspaced Chinese city plus airport. Only a whole city alias may split.
            var compound=new LaunchDirectory(new[]{
                new Runway{Code="T01",Name="虹桥机场",Municipality="上海"},
                new Runway{Code="T02",Name="虹桥机场",Municipality="上海市"},
                new Runway{Code="T03",Name="虹桥机场",Municipality="大上海"},
                new Runway{Code="T04",Name="上海虹桥机场",Municipality="上海"}
            },null);
            compound.Find("上海虹桥",null,hits);
            Check(hits.Select(x=>x.Id).SequenceEqual(new[]{"T04","T01"}),"Joined alias rank and boundary");
            compound.Find("上海虹桥",new HashSet<string>{"T01"},hits);
            Check(hits.Count==1 && hits[0].Id=="T01","Joined alias filter");
            Require("北京","ZBAA","ZBAD");
            Require("上海","ZSPD","ZSSS");
            Require("浦東機場","ZSPD");
            Require("伦敦希思罗","EGLL");
            Require("纽约肯尼迪","KJFK");
            Require("羽田空港","RJTT");
            Require("Москва","UUEE");
            Require("Paris CDG","LFPG");
            Require("München","EDDM");
            Require("sao paulo","SBGR");
            Require("SPJC","SPIM");
            Require("ZbAa","ZBAA");
            Require("ＰＶＧ","ZSPD");
            Check(hits[0].Id=="ZSPD" && hits[0].Label("zh-cn").Contains("浦东"),"Localized airport");
            directory.Find("上海",new HashSet<string>{"ZSSS"},hits);
            Check(hits.Count==1 && hits[0].Id=="ZSSS","Selection filter");
            var allCodes=new HashSet<string>(strips.Select(s=>s.Code));
            var empty=new HashSet<string>();
            var allStarts=DepartureStart.Selected(strips,allCodes,empty,false);
            Check(allStarts.Count==7564 && allStarts.Select(s=>s.Key).Distinct().Count()==7564,"Unique ends");
            Check(DepartureStart.Selected(strips,empty,empty,true).Count==0,"Default disabled");
            var saved=new HashSet<string>(new[]{"KHHR","MYCA","PHHN","RJKI","RPUY","VTCH","KTTS","EGLL"});
            var requested=DepartureStart.Selected(strips,allCodes,saved,true);
            Check(requested.Where(s=>!s.Apron).Select(s=>s.Key).SequenceEqual(allStarts.Select(s=>s.Key)),
                  "A blocked apron changed runway registration");
            Check(requested.Where(s=>s.Apron).Select(s=>s.Strip.Code).OrderBy(x=>x).SequenceEqual(new[]{"EGLL","KTTS"})
                  && saved.Count==8,"Persisted apron selections or control sites");
            var rawPads=new LaunchDirectory(RocketPad.All);
            rawPads.Find("KSC39A",null,hits);
            Check(hits[0].Label("ja")=="Kennedy LC-39A","Pad fallback without localization");
            Texts.Load(root,"en-us");
            var pads=new LaunchDirectory(RocketPad.All);
            var ui=new LaunchDesk(directory,pads,new HashSet<string>(),new HashSet<string>(),
                new HashSet<string>{"ZSPD"},new HashSet<string>());
            ui.Select(false,"ZBA");
            Check(ui.Detail==null && ui.Airports.Matches.Any(h=>h.Id=="ZBAA") &&
                  ui.Airports.Matches.Any(h=>h.Id=="ZBAD"),"Partial airport code picked a departure");
            ui.Inspect(ui.Airports);
            Check(ui.Detail==ui.Airports.Matches[0],"Explicit airport selection");
            ui.Select(false," zsp ");
            Check(ui.Detail==null && ui.Airports.Matches.Any(h=>h.Id=="ZSPD"),"Single suggestion picked a departure");
            ui.Select(false,"  lax ");
            Check(ui.Detail?.Id=="KLAX","Exact code with other suggestions");
            ui.Select(false,"ZBHH");
            Check(ui.Detail?.Id=="CN-0418","ICAO alias of stable ID");
            ui.Select(false,"Shanghai");
            Check(ui.Detail!=null,"Airport name lookup");
            var duplicate=new LaunchDirectory(new[]{
                new Runway{Code="TEST1",Name="North",Iata="XYZ"},
                new Runway{Code="TEST2",Name="South",Iata="XYZ"}},null);
            var ambiguous=new LaunchDesk(duplicate,pads,empty,empty,empty,empty);
            ambiguous.Select(false,"xyz");
            Check(ambiguous.Detail==null && ambiguous.Airports.Matches.Count==2,"Ambiguous exact code");
            ui.Select(false,"PVG");
            var selected=ui.Detail;
            Check(selected.Id=="ZSPD" && ui.Airports.Enabled.Count==0,"No implicit registration");
            ui.Toggle(ui.Airports,selected);
            var subset=DepartureStart.Selected(strips,ui.Airports.Enabled,empty,false);
            Check(subset.Count==2*selected.Strips.Count && subset.All(d=>d.Strip.Code=="ZSPD"),"All runways");
            ui.Select(true,"KSC39A");
            ui.Toggle(ui.Pads,ui.Detail);
            Check(ui.Airports.Query=="PVG" && ui.Pads.Query=="KSC39A" && ui.Pads.Enabled.Count==1,"Independent columns");
            ui.Toggle(ui.Airports,selected);
            Check(ui.Airports.Enabled.Count==0 && ui.Pads.Enabled.Count==1 && ui.Favorites.Contains("ZSPD"),"Independent removal");
            Console.WriteLine("PASS defaults, favorites, independent toggles and 7564 unique runway ends");
            var options=File.ReadLines(Path.Combine(root,"Names.tsv")).Select(line=>line.Split('\t'))
                .Where(row=>RocketPad.All.Any(p=>p.Id==row[0])).ToDictionary(row=>row[0]);
            Check(options.Count==18 && options.Count==RocketPad.All.Length,"Pad locales");
            int combinations=0;
            foreach(var pad in RocketPad.All){
                pads.Find(pad.Id,null,hits);
                Check(hits.Count>0 && hits[0].Id==pad.Id,"Pad ID "+pad.Id);
                var entry=hits[0];var row=options[pad.Id];
                Check(row.Length==Texts.Codes.Length+1 && row[2]==pad.Name,"Pad name "+pad.Id);
                for(int i=0;i<Texts.Codes.Length;i++){
                    string expected=row[i+1];
                    Check(!string.IsNullOrWhiteSpace(expected) && entry.Label(Texts.Codes[i])==expected,"Pad label "+pad.Id+" "+Texts.Codes[i]);
                    pads.Find(expected,null,hits);
                    Check(hits.Count>0 && hits[0].Id==pad.Id,"Cross-language search "+expected);
                    combinations++;
                }
                Check(entry.Label("zh_Hant")==row[3] && entry.Label("fr")==row[7] && entry.Label("xx")==row[2],"Language fallback "+pad.Id);
            }
            Texts.Load(root,"ja");
            pads.Find("Старбейс восточная",null,hits);
            Check(hits.Count==1 && hits[0].Id=="StarbaseEast" && hits[0].Label("ja")=="スターベース東地区","Pad language change");
            pads.Find("Wenchang plataforma",new HashSet<string>{"WSLC201"},hits);
            Check(hits.Count==1 && hits[0].Id=="WSLC201","Filtered foreign-language option");
            pads.Find("文昌",null,hits);
            Check(hits.Any(h=>h.Id=="WSLC101") && hits.Any(h=>h.Id=="WSLC201"),"Pad city");
            pads.Find("Kennedy 39a",null,hits);
            Check(hits.Count==1 && hits[0].Id=="KSC39A","Pad alias");
            var fallback=new LaunchDirectory(strips,null);
            fallback.Find("JFK",null,hits);
            Check(hits[0].Id=="KJFK","Missing alias file");
            foreach(var language in Texts.Codes){
                Texts.Load(root,language);
                var jet=new AircraftGeometry.Envelope("747-400",70.67f,64.92f,19.51f);
                foreach(int radius in new[]{0,33,55}){
                    string message=jet.Advisory(radius);
                    Check(!message.Contains("air.") && !message.Contains("{") &&
                          (radius==0 || message.Contains(radius.ToString())),"Apron warning "+language);
                }
            }
            Texts.Load(root,"ja");
            PanelChecks.Run(root);
            DeskChecks.Run(root,directory,pads);
            DestinationChecks.Run(root,directory,pads);
            Console.WriteLine("Launch search passed: 2,766 airports, both directions on every strip, "+combinations+" localized pad labels and aliases.");
        }
    }
}
